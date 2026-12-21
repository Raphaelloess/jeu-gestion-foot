using Jeu.Noyau;

namespace Jeu.Progression;

/// <summary>Le style de jeu lu dans la tactique (P25) : pressing, tempo, rotation, de 0 à 1 (noms de la spec tactique).</summary>
public sealed record StyleDeJeu(double Pressing, double Tempo, double Rotation)
{
    public static readonly StyleDeJeu Neutre = new(0.0, 0.0, 0.0);
}

/// <summary>Fatigue aiguë, fatigue de fond, forme et attributs effectifs du match (section 3 : P24 à P28). État caché.</summary>
public static class FatigueEtForme
{
    /// <summary>Charge d'un match (P25) : 4,0 × minutes / 90 × (1 + 0,15 pressing + 0,10 tempo + 0,05 rotation).</summary>
    public static double ChargeDUnMatch(ReglagesDeProgression r, double minutes, StyleDeJeu style) =>
        r.ChargeMatchBase * minutes / r.MinutesParMatch
        * (1.0 + r.ChargeMatchPressing * style.Pressing + r.ChargeMatchTempo * style.Tempo + r.ChargeMatchRotation * style.Rotation);

    /// <summary>
    /// Le pas « jour » de la fatigue (P24, P26), après les tirages de blessure (P2 (c)). Bloc p_fatigue éteint : rien.
    /// « recuperation » : la séance du jour est une récupération ou un repos (ou le joueur n'a rien fait).
    /// </summary>
    public static void Jour(ReglagesDeProgression r, Joueur j, double chargeDuJour, bool recuperation)
    {
        if (!r.Interrupteurs.Fatigue) return;
        double rec = (r.FatigueRecup + (recuperation ? r.FatigueRecupRepos : 0.0))
                     * (r.FatigueProBase + r.FatigueProPente * j.ProfessionnalismeLu(r) / 100.0);
        j.Fatigue = Maths.Borner(j.Fatigue * (1.0 - rec) + r.FatigueGainParUa * chargeDuJour, 0.0, 100.0);
        double baisse = r.FondBaisse + (recuperation ? r.FondBaisseRepos : 0.0);
        j.FatigueFond = Maths.Borner(j.FatigueFond * (1.0 - baisse) + r.FondGainParUa * chargeDuJour, 0.0, 100.0);
    }

    /// <summary>Fatigue effective (P26) : min(100, fatigue + 0,5 × fatigue_fond). Dérivée, jamais stockée.</summary>
    public static double Fe(ReglagesDeProgression r, Joueur j) => Maths.Borner(j.Fatigue + r.FondPartDansFe * j.FatigueFond, double.MinValue, 100.0);

    /// <summary>x_F (P27) : clamp((Fe - 40) / 60, 0, 1). Bloc p_fatigue éteint : 0, la fatigue ne compte pas.</summary>
    public static double XF(ReglagesDeProgression r, Joueur j) =>
        r.Interrupteurs.Fatigue ? Maths.Borner((Fe(r, j) - r.SeuilFe) / r.EtendueFe, 0.0, 1.0) : 0.0;

    /// <summary>
    /// Les attributs effectifs donnés au match (P27), seul pont vers le moteur : fatigue sur VIT, ENDU, sang_froid et
    /// qualite_decision ; forme sur les quatre familles ; bornes 0 à 100 ; puis malus VIT du retour anticipé (P41).
    /// Rend les 22 attributs des familles, rien d'autre (ni taille, ni pied, ni pied_faible, ni gardien, ni numéro).
    /// Le moteur ne change pas : seules ses valeurs d'entrée changent.
    /// </summary>
    public static SortedDictionary<string, double> AttributsEffectifs(ReglagesDeProgression r, Joueur j)
    {
        var effectifs = new SortedDictionary<string, double>(StringComparer.Ordinal);
        double xf = XF(r, j);
        double forme = r.Interrupteurs.Forme ? j.Forme : 0.0;
        bool sousGueri = r.Interrupteurs.RetourAnticipe && j.Blessure is { Absent: false };
        double f = sousGueri ? j.Blessure!.F : 1.0;
        for (int a = 0; a < Attributs.Nombre; a++)
        {
            Famille fam = Attributs.FamilleDe(a);
            string nom = Attributs.Tous[a];
            double v = j.Valeurs[a];
            if (fam is Famille.Vit or Famille.Endu) v *= 1.0 - r.MalusPhysique * xf;
            if (Attributs.MentauxSensiblesALaFatigue.Contains(nom)) v *= 1.0 - r.MalusMental * xf;
            v = Maths.Borner(v * (1.0 + forme / r.FormeDiviseur), 0.0, 100.0);
            if (fam == Famille.Vit && sousGueri) v *= 1.0 - r.MalusVitesseRetour * (1.0 - f);
            effectifs[nom] = v;
        }
        return effectifs;
    }

    /// <summary>
    /// La forme de la semaine (P28, P2 (f)) : rythme = min(1, minutes des 28 derniers jours / 360) ;
    /// forme ← clamp(0,8 forme + 0,2 × 4 × (rythme - 0,5) + N(0 ; 1), -10, +10). Aucun résultat de match n'y entre.
    /// Bloc p_forme éteint : aucun tirage, rien ne change.
    /// </summary>
    public static void Forme(ReglagesDeProgression r, Joueur j, Hasard hasard)
    {
        if (!r.Interrupteurs.Forme) return;
        double rythme = Maths.Borner(j.Minutes28j / r.FormeMinutesPleines, double.MinValue, 1.0);
        double bruit = r.FormeEcartType * hasard.NormalePlafonnee();
        j.Forme = Maths.Borner(r.FormeMemoire * j.Forme + r.FormePoidsRythme * r.FormeAmpleur * (rythme - r.FormeCentre) + bruit,
            -r.FormeBorne, r.FormeBorne);
    }
}
