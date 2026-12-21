using Jeu.Noyau;

namespace Jeu.Progression;

/// <summary>La loi de variation d'un attribut (section 1 de la spec : P5 à P14, P20 à P22) et l'aléa annuel (P11).</summary>
public static class Variation
{
    /// <summary>Décalage du gardien (P8) : clamp(âge - 20, 0, 4) pour tous ses attributs.</summary>
    public static double DecalageGardien(ReglagesDeProgression r, Joueur j) =>
        j.Gardien ? Maths.Borner(j.Age - r.GardienAgeDebut, 0.0, r.GardienDecalageMax) : 0.0;

    /// <summary>Décalage de maturité (P9) : maturite × clamp((24 - âge) / 6, 0, 1). Bloc p_maturite.</summary>
    public static double DecalageMaturite(ReglagesDeProgression r, Joueur j) =>
        r.Interrupteurs.Maturite ? j.Maturite * Maths.Borner((r.MaturiteAgeFin - j.Age) / r.MaturiteDuree, 0.0, 1.0) : 0.0;

    /// <summary>Âge courbe (P6) : âge + maturité - gardien, à l'entier inférieur, au moins 16.</summary>
    public static int AgeCourbe(ReglagesDeProgression r, Joueur j)
    {
        double brut = j.Age + DecalageMaturite(r, j) - DecalageGardien(r, j);
        int entier = (int)brut;
        if (entier > brut) entier--; // à l'entier inférieur, même sous zéro
        return entier < (int)r.AgeCourbeMin ? (int)r.AgeCourbeMin : entier;
    }

    /// <summary>base(famille, âge courbe) du tableau P5, en points par an. Au-delà de la dernière tranche : la dernière ligne.</summary>
    public static double Base(ReglagesDeProgression r, Famille f, int ageCourbe)
    {
        int tranche = 0;
        for (int i = 0; i < r.AgesDeTranche.Length; i++)
            if (ageCourbe >= r.AgesDeTranche[i]) tranche = i;
        return r.Courbe[(int)f][tranche];
    }

    /// <summary>Le frein du plafond caché (P10) : clamp((plafond - a) / 15, 0, 1). Ne s'applique qu'aux gains.</summary>
    public static double Frein(ReglagesDeProgression r, double plafond, double a) => Maths.Borner((plafond - a) / r.LargeurFrein, 0.0, 1.0);

    /// <summary>coef_pro (P13) : 0,85 + 0,30 × professionnalisme / 100.</summary>
    public static double CoefPro(ReglagesDeProgression r, Joueur j) => r.ProBase + r.ProPente * j.ProfessionnalismeLu(r) / 100.0;

    /// <summary>
    /// m_minutes (P20) : 0,7 à part 0, 1,0 à 0,30, 1,15 à 0,60 et plus, linéaire entre ; 1 au-delà de 23 ans ou bloc
    /// p_temps_de_jeu éteint.
    /// </summary>
    public static double MMinutes(ReglagesDeProgression r, int age, double part)
    {
        if (!r.Interrupteurs.TempsDeJeu || age > r.MinutesAgeMax) return 1.0;
        part = Maths.Borner(part, 0.0, double.MaxValue);
        if (part >= r.Seuil2) return r.MSeuil2;
        if (part >= r.Seuil1) return r.MSeuil1 + (r.MSeuil2 - r.MSeuil1) * (part - r.Seuil1) / (r.Seuil2 - r.Seuil1);
        return r.MAZero + (r.MSeuil1 - r.MAZero) * part / r.Seuil1;
    }

    /// <summary>
    /// Part de minutes (P20) : minutes_52s / (90 × matchs officiels de l'équipe de première sur 52 semaines glissantes).
    /// Aucun match de l'équipe : part nulle.
    /// </summary>
    public static double PartDeMinutes(ReglagesDeProgression r, int minutes52s, int matchsDeLEquipe52s) =>
        matchsDeLEquipe52s <= 0 ? 0.0 : minutes52s / (r.MinutesParMatch * matchsDeLEquipe52s);

    /// <summary>Pondération d'une minute à l'écriture de minutes_52s (P20) : 1 en équipe première ou en prêt, 0,5 en réserve.</summary>
    public static double PoidsDUneMinute(ReglagesDeProgression r, bool enReserve) => enReserve ? r.PoidsReserve : 1.0;

    /// <summary>
    /// Δa d'une semaine (P13) pour l'attribut d'indice « a », sans l'appliquer. Bloc p_courbe_age éteint : 0.
    /// </summary>
    public static double DeltaHebdomadaire(ReglagesDeProgression r, Joueur j, int a, double e, double partDeMinutes)
    {
        if (!r.Interrupteurs.CourbeAge) return 0.0;
        double b = Base(r, Attributs.FamilleDe(a), AgeCourbe(r, j));
        if (b >= 0.0)
            return b / r.SemainesParAn * j.VitesseProgression * e * CoefPro(r, j) * MMinutes(r, j.Age, partDeMinutes)
                   * Frein(r, j.Plafond, j.Valeurs[a]);
        return b / r.SemainesParAn * (r.DeclinBase - r.DeclinPente * e);
    }

    /// <summary>
    /// La progression de la semaine (pas « semaine », P2 (e)) : tous les attributs des familles, puis l'axe individuel
    /// « pied faible » (P22) ou « nouveau poste » (P21). « e » : le taux d'entraînement de chaque attribut (P16).
    /// </summary>
    public static void Semaine(ReglagesDeProgression r, Joueur j, double[] e, double partDeMinutes)
    {
        var deltas = new double[Attributs.Nombre];
        for (int a = 0; a < deltas.Length; a++) deltas[a] = DeltaHebdomadaire(r, j, a, e[a], partDeMinutes);
        for (int a = 0; a < deltas.Length; a++) j.Valeurs[a] = Maths.Borner(j.Valeurs[a] + deltas[a], 0.0, 100.0);

        // L'axe individuel est un travail d'entraînement : il dépend du bloc p_entrainement. Un blessé absent ne le fait pas.
        if (!r.Interrupteurs.Entrainement || j.AxeIndividuel == null || !j.Disponible) return;
        if (j.AxeIndividuel == Attributs.PiedFaible)
        {
            if (j.Age <= r.PiedFaibleAgeMax)
                j.PiedFaible = Maths.Borner(j.PiedFaible + r.PiedFaibleGainParAn / r.SemainesParAn * Frein(r, j.Plafond, j.PiedFaible), 0.0, 100.0);
        }
        else if (ZoneDeLAxe(j.AxeIndividuel) is int zone && j.Aisance[zone] < r.AisancePlafond)
        {
            j.Aisance[zone] = Maths.Borner(j.Aisance[zone] + 1.0 / r.AisanceSemainesParPoint, 0.0, r.AisancePlafond);
        }
    }

    /// <summary>« zone_1 » à « zone_15 » : l'indice de la zone (0 à 14) ; sinon rien.</summary>
    public static int? ZoneDeLAxe(string? axe)
    {
        if (axe == null || !axe.StartsWith("zone_", StringComparison.Ordinal)) return null;
        return int.TryParse(axe.AsSpan(5), out int n) && n >= 1 && n <= 15 ? n - 1 : null;
    }

    /// <summary>
    /// L'aléa annuel (P11), au 1er juillet : z commun, ε par attribut ; bruit = alea × (0,6 z + 0,8 ε), coupé à ± 2,5 alea ;
    /// un bruit positif est freiné par le plafond. Bloc p_alea éteint : aucun tirage, rien ne change.
    /// Le nombre de tirages ne dépend jamais des valeurs tirées (1 + 22 lois normales).
    /// </summary>
    public static void AleaAnnuel(ReglagesDeProgression r, Joueur j, Hasard hasard)
    {
        if (!r.Interrupteurs.Alea) return;
        double z = hasard.NormalePlafonnee();
        double borne = r.AleaTroncature * j.AleaAnnuel;
        for (int a = 0; a < Attributs.Nombre; a++)
        {
            double eps = hasard.NormalePlafonnee();
            double bruit = Maths.Borner(j.AleaAnnuel * (r.AleaPoidsCommun * z + r.AleaPoidsPropre * eps), -borne, borne);
            if (bruit > 0.0) bruit *= Frein(r, j.Plafond, j.Valeurs[a]);
            j.Valeurs[a] = Maths.Borner(j.Valeurs[a] + bruit, 0.0, 100.0);
        }
    }

    /// <summary>Le pas « saison » au 1er juillet (P2 (g), (h)) : aléa annuel, puis âge + 1. Le passage des jeunes est hors spec.</summary>
    public static void PremierJuillet(ReglagesDeProgression r, Joueur j, Hasard hasard)
    {
        AleaAnnuel(r, j, hasard);
        // L'âge suit le calendrier (P1), pas un bloc : il avance même tout éteint (critère 6 : tout le reste est figé).
        j.Age++;
    }
}
