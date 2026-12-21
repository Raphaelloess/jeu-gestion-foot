using Jeu.Noyau;

namespace Jeu.Progression;

/// <summary>Une exposition au risque (P32) : un match (minutes jouées) ou une séance (un créneau).</summary>
public sealed record Exposition(bool EstUnMatch, double Minutes, Creneau? Creneau)
{
    public static Exposition DeMatch(double minutes) => new(true, minutes, null);
    public static Exposition DeSeance(Creneau c) => new(false, 0.0, c);
}

/// <summary>Ce qu'une blessure tirée a donné : le type, et si c'est une récidive (même type, dans la fenêtre ou sous-guéri).</summary>
public sealed record BlessureSurvenue(TypeDeBlessure Type, bool Recidive, bool SousGueri, int D, Exposition Exposition);

/// <summary>Le choix du manager pour une blessure grave au diagnostic précis (P43).</summary>
public enum ChoixDuTraitement { Operation, Repos }

/// <summary>Un point de la spec que le contrat ne permet pas de coder. Le message dit ce qui manque.</summary>
public sealed class NonCodable : Exception
{
    public NonCodable(string message) : base(message) { }
}

/// <summary>Les blessures (section 4 : P32 à P44).</summary>
public static class Blessures
{
    /// <summary>
    /// p_base (P33) : 26 × 1,5 / 1000 × minutes / 90 en match ; 3,5 × 1,5 / 1000 × coefficient de la séance (P23) en
    /// séance : intensité 0,7 / 1,0 / 1,4, et × 1,5 pour l'opposition. Un repos n'est pas une exposition.
    /// </summary>
    public static double PBase(ReglagesDeProgression r, Exposition x)
    {
        if (x.EstUnMatch) return r.TauxMatch * r.DureeSeance / 1000.0 * x.Minutes / r.MinutesParMatch;
        Creneau c = x.Creneau!;
        if (!c.EstUneSeance) return 0.0;
        double coef = r.BlessureIntensite[(int)c.Intensite] * (c.Theme == Theme.Opposition ? r.BlessureOpposition : 1.0);
        return r.TauxEntrainement * r.DureeSeance / 1000.0 * coef;
    }

    /// <summary>m_récidive_T (P37) : 1 + (k - 1) × (1 - jours depuis le retour / 60) pour le dernier type soigné. Bloc p_recidive.</summary>
    public static double MRecidive(ReglagesDeProgression r, Joueur j, TypeDeBlessure t, int jour)
    {
        if (!r.Interrupteurs.Recidive || !DansLaFenetre(r, j, t, jour, out double ecoules)) return 1.0;
        return 1.0 + (t.KRecidive - 1.0) * (1.0 - ecoules / r.FenetreRecidive);
    }

    /// <summary>Vrai si le dernier antécédent est de ce type et que son retour date de moins de 60 jours (P37).</summary>
    public static bool DansLaFenetre(ReglagesDeProgression r, Joueur j, TypeDeBlessure t, int jour, out double ecoules)
    {
        ecoules = 0.0;
        if (j.Historique.Count == 0) return false;
        AntecedentDeBlessure dernier = j.Historique[^1];
        ecoules = jour - dernier.DateRetour;
        return dernier.Type == t.Id && ecoules >= 0.0 && ecoules < r.FenetreRecidive;
    }

    /// <summary>m_retour_T (P41) : 1 + 8 × (1 - f) pour le type d'un joueur sous-guéri. Bloc p_retour_anticipe.</summary>
    public static double MRetour(ReglagesDeProgression r, Joueur j, TypeDeBlessure t) =>
        r.Interrupteurs.RetourAnticipe && j.Blessure is { Absent: false } b && b.Type == t.Id ? 1.0 + r.RetourCoef * (1.0 - b.F) : 1.0;

    /// <summary>m_âge_T (P34) : min(2 ; 1,10^(âge - 25)) pour les types marqués (ischio-jambiers, mollet) au-delà de 25 ans.</summary>
    public static double MAge(ReglagesDeProgression r, Joueur j, TypeDeBlessure t) =>
        t.MalusAge && j.Age > r.AgeDebut ? PlusPetit(r.AgePlafond, Maths.Puissance(r.AgeBase, j.Age - r.AgeDebut)) : 1.0;

    private static double PlusPetit(double a, double b) => a < b ? a : b;

    /// <summary>M_T (P34) = fragilité × m_fatigue × m_densité × m_âge × m_récidive × m_retour.</summary>
    public static double M(ReglagesDeProgression r, Joueur j, TypeDeBlessure t, int jour, int? joursDepuisDernierMatch)
    {
        double mFatigue = 1.0 + r.MalusFatigue * FatigueEtForme.XF(r, j);
        double mDensite = t.Muscle && joursDepuisDernierMatch is int d && d <= r.DensiteJours ? r.DensiteCoef : 1.0;
        return j.FragiliteLue(r) * mFatigue * mDensite * MAge(r, j, t) * MRecidive(r, j, t, jour) * MRetour(r, j, t);
    }

    /// <summary>p_total (P33) = p_base × Σ_T s_T × M_T, et les poids s_T × M_T du tirage du type.</summary>
    public static double PTotal(ReglagesDeProgression r, Joueur j, Exposition x, int jour, int? joursDepuisDernierMatch, double[] poids)
    {
        // Les facteurs communs à tous les types sont calculés une fois : même produit que M_T, dans le même ordre.
        double commun = j.FragiliteLue(r) * (1.0 + r.MalusFatigue * FatigueEtForme.XF(r, j));
        bool dense = joursDepuisDernierMatch is int d && d <= r.DensiteJours;
        double mAge = j.Age > r.AgeDebut ? PlusPetit(r.AgePlafond, Maths.Puissance(r.AgeBase, j.Age - r.AgeDebut)) : 1.0;
        double somme = 0.0;
        foreach (TypeDeBlessure t in r.Catalogue)
        {
            double m = commun * (t.Muscle && dense ? r.DensiteCoef : 1.0) * (t.MalusAge ? mAge : 1.0)
                       * MRecidive(r, j, t, jour) * MRetour(r, j, t);
            poids[t.Indice] = t.Part / 100.0 * m;
            somme += poids[t.Indice];
        }
        return PBase(r, x) * somme;
    }

    /// <summary>
    /// Le tirage d'une exposition (P33), pas P2 (b). Bloc p_blessures éteint, ou joueur absent : aucun tirage.
    /// Toujours deux tirages du flux quand il y a tirage (le risque, puis le type), pour que leur nombre ne dépende
    /// jamais du résultat ; la durée et le diagnostic suivent seulement si le joueur se blesse.
    /// </summary>
    public static BlessureSurvenue? Tirer(ReglagesDeProgression r, Joueur j, Exposition x, int jour, int? joursDepuisDernierMatch,
        int niveauSoigneur, Hasard hasard)
    {
        if (!r.Interrupteurs.Blessures || !j.Disponible) return null;
        var poids = new double[r.Catalogue.Count];
        double p = PTotal(r, j, x, jour, joursDepuisDernierMatch, poids);
        double u = hasard.Unite();
        double v = hasard.Unite();
        if (u >= p) return null;
        double total = poids.Sum();
        double cible = v * total, cumul = 0.0;
        TypeDeBlessure type = r.Catalogue[^1];
        foreach (TypeDeBlessure t in r.Catalogue)
        {
            cumul += poids[t.Indice];
            if (cible < cumul) { type = t; break; }
        }
        return Survenir(r, j, type, x, jour, niveauSoigneur, hasard);
    }

    /// <summary>Le joueur se blesse : durée vraie (P36, P37, P41), diagnostic (P39), et la blessure remplace la précédente.</summary>
    public static BlessureSurvenue Survenir(ReglagesDeProgression r, Joueur j, TypeDeBlessure type, Exposition x, int jour, int niveauSoigneur, Hasard hasard)
    {
        bool sousGueri = j.Blessure is { Absent: false } b0 && b0.Type == type.Id;
        bool recidive = sousGueri || DansLaFenetre(r, j, type, jour, out _);
        int d;
        if (sousGueri && r.Interrupteurs.RetourAnticipe)
        {
            // P41 : une récidive tirée sous-guéri dure D restant + « + jours » × 1,5, sans nouveau tirage de durée.
            d = (int)Maths.Arrondir(j.Blessure!.JoursRestants + type.JoursEnPlusSiRecidive * r.RetourCoefJours);
        }
        else
        {
            d = DureeVraie(r, j, type, hasard);
            if (recidive && r.Interrupteurs.Recidive) d = (int)Maths.Arrondir(d + type.JoursEnPlusSiRecidive);
        }
        if (d < 1) d = 1;
        double e = Estimation(r, d, niveauSoigneur, hasard);
        j.Blessure = new Blessure { Type = type.Id, D = d, E = e, JoursRestants = d, FRetour = 0.0 };
        return new BlessureSurvenue(type, recidive, sousGueri, d, x);
    }

    /// <summary>
    /// Durée vraie D (P36) : médiane × exp(0,8 z) × (1,05 - 0,10 × professionnalisme / 100), z coupé à ± 2, bornée à
    /// [min ; max], arrondie au jour. Cachée.
    /// </summary>
    public static int DureeVraie(ReglagesDeProgression r, Joueur j, TypeDeBlessure t, Hasard hasard)
    {
        double z = Maths.Borner(hasard.NormalePlafonnee(), -r.DureeTroncature, r.DureeTroncature);
        double d = t.Mediane * Maths.Exponentielle(r.DureeSigma * z) * (r.DureeProBase - r.DureeProPente * j.ProfessionnalismeLu(r) / 100.0);
        return (int)Maths.Arrondir(Maths.Borner(d, t.Min, t.Max));
    }

    /// <summary>E = D × exp(ε), ε ~ N(0 ; 0,45 - 0,30 × n / 100) (P39) : tiré une seule fois, à l'annonce.</summary>
    public static double Estimation(ReglagesDeProgression r, double d, int niveauSoigneur, Hasard hasard)
    {
        double sigma = r.DiagSigmaBase - r.DiagSigmaPente * niveauSoigneur / 100.0;
        return d * Maths.Exponentielle(sigma * hasard.NormalePlafonnee());
    }

    /// <summary>La fourchette annoncée en jours (P39) : [E (1 - w) ; E (1 + w)], w = 0,8 - 0,6 n / 100, borne basse d'au moins 1 jour.</summary>
    public static (double Bas, double Haut) Fourchette(ReglagesDeProgression r, double e, int niveauSoigneur)
    {
        double w = r.DiagLargeurBase - r.DiagLargeurPente * niveauSoigneur / 100.0;
        double bas = e * (1.0 - w);
        if (bas < r.DiagMinimumJours) bas = r.DiagMinimumJours;
        return (bas, e * (1.0 + w));
    }

    /// <summary>
    /// Le décompte du jour (P40, P2 (d)) : jours_restants - 1. À zéro, un joueur encore absent rentre (antécédent écrit,
    /// P37) ; un joueur sous-guéri est guéri. Rend vrai si le joueur vient de rentrer.
    /// </summary>
    public static bool Decompter(ReglagesDeProgression r, Joueur j, int jour)
    {
        if (j.Blessure == null) return false;
        Blessure b = j.Blessure;
        b.JoursRestants--;
        if (b.JoursRestants > 0) return false;
        if (b.Absent) j.Historique.Add(new AntecedentDeBlessure(b.Type, jour + 1, r.Type(b.Type).Gravite == Gravite.Grave));
        bool rentre = b.Absent;
        j.Blessure = null;
        return rentre;
    }

    /// <summary>
    /// Retour anticipé (P41), bloc p_retour_anticipe : possible dès f = jours écoulés / D ≥ 0,5. Le joueur rejoue,
    /// « sous-guéri » jusqu'à D ; son retour compte pour la fenêtre de récidive (P37). Rend faux si c'est impossible.
    /// </summary>
    public static bool RetourAnticipe(ReglagesDeProgression r, Joueur j, int jour)
    {
        if (!r.Interrupteurs.RetourAnticipe || j.Blessure is not { Absent: true } b || b.F < r.RetourFMin) return false;
        b.FRetour = b.F;
        j.Historique.Add(new AntecedentDeBlessure(b.Type, jour, r.Type(b.Type).Gravite == Gravite.Grave));
        return true;
    }

    /// <summary>f' = jours écoulés / E (P42) : ce que le soigneur croit, sans jamais connaître D.</summary>
    public static double FPrime(Blessure b) => b.E <= 0.0 ? 1.0 : (b.D - b.JoursRestants) / b.E;

    /// <summary>
    /// Les clubs de l'ordinateur (section « Ce que font les clubs adverses ») ne tentent un retour anticipé que si
    /// f' ≥ 0,85 ; le retour lui-même reste soumis à P41.
    /// </summary>
    public static bool RetourParLOrdinateur(ReglagesDeProgression r, Joueur j, int jour) =>
        j.Blessure is { Absent: true } b && FPrime(b) >= r.IaSeuilRetour && RetourAnticipe(r, j, jour);

    /// <summary>
    /// P43, bloc p_operation (éteint par défaut) : pour une blessure « opération ou repos » (ménisque externe, syndesmose),
    /// le repos donne D × 0,7 et k × 2. Le croisé : opération seule. L'opération laisse le tableau tel quel.
    /// Le « k × 2 » du repos doit durer jusqu'à la récidive possible : le contrat joueur n'a aucun champ pour s'en
    /// souvenir (ni dans « blessure », ni dans « historique_blessures »). Le repos est donc refusé tant que ce champ
    /// n'est pas ajouté au contrat : voir le rapport de la tâche.
    /// </summary>
    public static void ChoisirLeTraitement(ReglagesDeProgression r, Joueur j, ChoixDuTraitement choix)
    {
        if (!r.Interrupteurs.Operation || j.Blessure == null || choix == ChoixDuTraitement.Operation) return;
        TypeDeBlessure t = r.Type(j.Blessure.Type);
        if (t.Traitement != Traitement.OperationOuRepos)
            throw new ArgumentException($"La blessure « {t.Nom} » n'offre pas le choix du repos (P43).");
        throw new NonCodable(
            "P43 : le repos multiplie le risque de récidive (k × 2) jusqu'au retour, mais le contrat joueur n'a aucun champ " +
            "pour garder ce choix (« blessure » : type, D, E, jours_restants, f_retour). À trancher avant de coder le repos.");
    }
}
