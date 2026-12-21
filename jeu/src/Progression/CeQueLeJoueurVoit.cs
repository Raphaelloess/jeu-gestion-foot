using Jeu.Noyau;

namespace Jeu.Progression;

/// <summary>
/// Ce que le joueur humain voit (section « Ce que le joueur voit ») : des mots, jamais un chiffre de l'état caché.
/// L'adjoint et le soigneur se trompent : chaque mot passe par un bruit tiré de la graine.
/// </summary>
public static class CeQueLeJoueurVoit
{
    public static readonly string[] MotsDeFatigue = { "frais", "correct", "fatigué", "à bout" };
    public static readonly string[] MotsDeProgression = { "progresse nettement", "progresse", "stable", "décline" };
    public static readonly string[] MotsDuRisque = { "risque faible", "risque net", "risque élevé" };

    /// <summary>Le mot de l'adjoint pour une Fe donnée, sans bruit : « frais » sous 40, « correct » de 40 à 60, etc.</summary>
    public static string MotDeFatigueSansBruit(ReglagesDeProgression r, double fe) =>
        fe < r.MotFatigueCorrect ? "frais" : fe < r.MotFatigueFatigue ? "correct" : fe <= r.MotFatigueABout ? "fatigué" : "à bout";

    /// <summary>Le mot de l'adjoint sur la fatigue, avec sa marge d'erreur N(0 ; 5).</summary>
    public static string MotDeFatigue(ReglagesDeProgression r, Joueur j, Hasard hasard) =>
        MotDeFatigueSansBruit(r, FatigueEtForme.Fe(r, j) + r.MotFatigueBruit * hasard.NormalePlafonnee());

    /// <summary>Le mot de la variation annuelle moyenne d'une famille, sans bruit (seuils V38).</summary>
    public static string MotDeProgressionSansBruit(ReglagesDeProgression r, double variation) =>
        variation >= r.MotProgNettement ? "progresse nettement"
        : variation >= r.MotProgProgresse ? "progresse"
        : variation >= r.MotProgDecline ? "stable" : "décline";

    /// <summary>Le résumé annuel de l'adjoint pour une famille : moyenne des variations de l'année + N(0 ; 0,5).</summary>
    public static string MotDeProgression(ReglagesDeProgression r, double variationMoyenne, Hasard hasard) =>
        MotDeProgressionSansBruit(r, variationMoyenne + r.MotProgBruit * hasard.NormalePlafonnee());

    /// <summary>
    /// Ce que dit le soigneur (P39) : le type en mots et une fourchette arrondie à la semaine (« 1 à 3 semaines »).
    /// Il ne dit jamais D.
    /// </summary>
    public static string AnnonceDuSoigneur(ReglagesDeProgression r, Blessure b, int niveauSoigneur)
    {
        (double bas, double haut) = Blessures.Fourchette(r, b.E, niveauSoigneur);
        long sBas = Maths.Arrondir(bas / r.JoursParSemaine);
        long sHaut = Maths.Arrondir(haut / r.JoursParSemaine);
        if (sHaut < 1) sHaut = 1;
        string duree = sBas < 1 ? $"moins d'une semaine à {Semaines(sHaut)}"
                     : sBas == sHaut ? $"environ {Semaines(sHaut)}"
                     : $"{sBas} à {sHaut} semaines";
        return $"{r.Type(b.Type).Nom} : {duree}";
    }

    private static string Semaines(long n) => n == 1 ? "une semaine" : $"{n} semaines";

    /// <summary>Le mot du soigneur sur un retour anticipé (P42), d'après f' = jours écoulés / E : il ne connaît pas D.</summary>
    public static string MotDuRisqueDeRetour(ReglagesDeProgression r, Blessure b)
    {
        double fp = Blessures.FPrime(b);
        return fp >= r.MotRetourFaible ? "risque faible" : fp >= r.MotRetourNet ? "risque net" : "risque élevé";
    }

    /// <summary>
    /// L'adjoint prévient quand la semaine prévue vise « à bout » à 3 jours d'un match : on rejoue la fatigue du planning
    /// (sans blessure, sans bruit) sur une copie du joueur, et on lit Fe le soir du jour situé 3 jours avant chaque match.
    /// </summary>
    public static bool AlerteDeFatigue(ReglagesDeProgression r, Joueur j, Planning planning, double minutesParMatch, StyleDeJeu style)
    {
        Joueur copie = j.Copie();
        int ecart = (int)r.MotFatigueJoursAvantMatch;
        for (int jour = 0; jour < 7; jour++)
        {
            JourDePlanning p = planning.Jours[jour];
            double charge = p.Creneaux.Sum(c => TauxDEntrainement.Charge(r, c)) + (p.Match ? FatigueEtForme.ChargeDUnMatch(r, minutesParMatch, style) : 0.0);
            FatigueEtForme.Jour(r, copie, charge, p.EstUnJourDeRecuperation);
            if (jour + ecart < 7 && planning.Jours[jour + ecart].Match && FatigueEtForme.Fe(r, copie) > r.MotFatigueABout) return true;
        }
        return false;
    }
}
