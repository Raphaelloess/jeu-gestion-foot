namespace Jeu.Lot;

/// <summary>
/// Les petits calculs statistiques du tableau de bord de mesure (chantier 0 de l'audit du 2026-12-20) : moyenne, écart-type,
/// médiane, centile, et intervalle de Wilson. Rien ici ne touche au jeu : ce sont des outils de lecture.
/// </summary>
public static class Statistiques
{
    /// <summary>
    /// Le z de l'intervalle à 95 %, le même que « Z » de specs/equilibrage/wilson.py (la formule est celle de sa fonction « wilson »).
    /// C'est une convention de lecture, pas un réglage du jeu.
    /// </summary>
    public const double ZDe95Pourcent = 1.96;

    /// <summary>
    /// L'intervalle de Wilson d'une fréquence : (bas, haut), entre 0 et 1 ; rien sans essai. Wilson suppose des essais
    /// indépendants : les passes ou les tirs d'un même match ne le sont pas, l'intervalle est donc plus étroit que l'incertitude
    /// réelle (même réserve que wilson.py). L'écart entre matchs (écart-type) dit l'autre moitié.
    /// </summary>
    public static (double Bas, double Haut)? Wilson(long succes, long essais)
    {
        if (essais <= 0) return null;
        double z = ZDe95Pourcent;
        double p = (double)succes / essais;
        double d = 1 + z * z / essais;
        double centre = (p + z * z / (2.0 * essais)) / d;
        double marge = z * Math.Sqrt(p * (1 - p) / essais + z * z / (4.0 * essais * essais)) / d;
        // Bornés à [0 ; 1] : à zéro succès, la formule rend -2,8e-17 (erreur d'arrondi), qui s'écrirait « -0,0 ».
        return (Math.Max(0.0, centre - marge), Math.Min(1.0, centre + marge));
    }

    public static double? Moyenne(IReadOnlyList<double> valeurs) =>
        valeurs.Count == 0 ? null : valeurs.Sum() / valeurs.Count;

    /// <summary>L'écart-type de l'échantillon (division par n − 1) : celui qui dit quand un écart entre deux lots est du bruit. Rien sous deux valeurs.</summary>
    public static double? EcartType(IReadOnlyList<double> valeurs)
    {
        if (valeurs.Count < 2) return null;
        double m = valeurs.Sum() / valeurs.Count;
        double somme = 0;
        foreach (double v in valeurs) somme += (v - m) * (v - m);
        return Math.Sqrt(somme / (valeurs.Count - 1));
    }

    /// <summary>Le centile (0 à 1) par interpolation linéaire entre les deux valeurs voisines ; 0,5 donne la médiane.</summary>
    public static double? Centile(IReadOnlyList<double> valeurs, double rang)
    {
        if (valeurs.Count == 0) return null;
        double[] t = valeurs.OrderBy(v => v).ToArray();
        double position = rang * (t.Length - 1);
        int bas = (int)Math.Floor(position);
        int haut = (int)Math.Ceiling(position);
        return t[bas] + (t[haut] - t[bas]) * (position - bas);
    }

    public static double? Mediane(IReadOnlyList<double> valeurs) => Centile(valeurs, 0.5);
}
