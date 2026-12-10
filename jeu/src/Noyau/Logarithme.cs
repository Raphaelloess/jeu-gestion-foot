namespace Jeu.Noyau;

/// <summary>
/// Le logarithme népérien du Noyau (tâche 1.0a). Comme le sinus et le cosinus, il n'utilise que
/// + − × ÷ et des opérations exactes sur les bits du nombre : le résultat est le même au dernier bit
/// sur toute machine. Il sert à la loi normale (méthode de Box et Muller), donc aux erreurs d'exécution.
/// </summary>
public static partial class Maths
{
    // ln 2 coupé en deux morceaux (constantes de la bibliothèque publique fdlibm) : « e × premier morceau »
    // est exact pour tout exposant e d'un nombre à virgule, ce qui évite de perdre des bits sur les grands nombres.
    private const double Ln2Haut = 6.93147180369123816490e-01;
    private const double Ln2Bas = 1.90821492927058770002e-10;

    // Racine de 2, écrite en entier : la mantisse est ramenée entre √2/2 et √2 pour que la série converge vite.
    private const double RacineDeDeux = 1.4142135623730951;

    // 2 puissance 54, exact : sert à remonter un nombre trop petit (sous-normal) dans la plage ordinaire.
    private const double DeuxPuissance54 = 18014398509481984.0;

    /// <summary>
    /// ln(x), pour x strictement positif et fini. On écrit x = m × 2^e, avec m entre √2/2 et √2 ;
    /// ln(m) = 2 × (s + s³/3 + s⁵/5 + …) avec s = (m − 1)/(m + 1), donc |s| ≤ 0,172 et vingt termes
    /// suffisent bien au-delà de la précision d'un nombre à virgule. Le nombre de termes est fixe :
    /// le calcul ne dépend jamais d'un test d'arrêt sur une valeur.
    /// </summary>
    public static double Logarithme(double x)
    {
        if (!(x > 0.0) || double.IsPositiveInfinity(x))
            throw new ArgumentOutOfRangeException(nameof(x),
                "Le logarithme n'existe que pour un nombre strictement positif et fini.");

        int correction = 0;
        if (x < 2.2250738585072014e-308)
        {
            // Nombre sous-normal : multiplier par une puissance de deux est exact.
            x *= DeuxPuissance54;
            correction = -54;
        }

        long bits = BitConverter.DoubleToInt64Bits(x);
        int exposant = (int)((bits >> 52) & 0x7FF) - 1023;
        // La même mantisse, avec l'exposant zéro : un nombre entre 1 et 2, obtenu sans aucun arrondi.
        double m = BitConverter.Int64BitsToDouble((bits & 0x000FFFFFFFFFFFFFL) | 0x3FF0000000000000L);
        if (m > RacineDeDeux)
        {
            m *= 0.5;
            exposant++;
        }
        exposant += correction;

        double s = (m - 1.0) / (m + 1.0);
        double z = s * s;
        // Série de Horner, du dernier terme au premier : 1 + z/3 + z²/5 + … + z^19/39.
        double serie = 1.0 / 39.0;
        for (int k = 18; k >= 0; k--)
            serie = 1.0 / (2 * k + 1) + z * serie;
        double lnM = 2.0 * s * serie;

        double e = exposant;
        return e * Ln2Haut + (lnM + e * Ln2Bas);
    }
}
