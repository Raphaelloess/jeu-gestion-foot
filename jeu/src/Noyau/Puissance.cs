namespace Jeu.Noyau;

/// <summary>
/// L'exponentielle et la puissance du Noyau (chantier 2, 2026-12-20 : la loi vitesse-précision du tir, R131, élève un
/// rapport de vitesses à une puissance non entière). Comme le sinus, le cosinus et le logarithme, elles n'utilisent que
/// + − × ÷ et des opérations exactes sur les bits du nombre : le résultat est le même au dernier bit sur toute machine.
/// </summary>
public static partial class Maths
{
    /// <summary>Au-delà, l'exponentielle sort de la plage des nombres à virgule : on refuse plutôt que de rendre l'infini.</summary>
    public const double ExposantMax = 700.0;

    private const double UnSurLn2 = 1.4426950408889634;

    /// <summary>
    /// e^x, pour x de −700 à +700. On écrit x = k × ln 2 + r, avec |r| ≤ ln 2 / 2 ; e^r par sa série (vingt termes, bien
    /// au-delà de la précision d'un nombre à virgule), puis × 2^k, qui est exact. Le nombre de termes est fixe.
    /// </summary>
    public static double Exponentielle(double x)
    {
        if (!(x >= -ExposantMax && x <= ExposantMax))
            throw new ArgumentOutOfRangeException(nameof(x),
                "Exposant hors des bornes admises par les mathématiques du Noyau (de −700 à +700), ou valeur non numérique.");
        long k = Arrondir(x * UnSurLn2);
        double kd = k;
        double r = (x - kd * Ln2Haut) - kd * Ln2Bas;
        // Série de Horner, du dernier terme au premier : 1 + r (1 + r/2 (1 + r/3 (… (1 + r/20)))).
        double serie = 1.0;
        for (int n = 20; n >= 1; n--)
            serie = 1.0 + r / n * serie;
        // 2^k, écrit directement dans les bits : aucun arrondi (k est entre −1010 et +1010).
        double deuxPuissanceK = BitConverter.Int64BitsToDouble((k + 1023L) << 52);
        return serie * deuxPuissanceK;
    }

    /// <summary>
    /// x^e pour x positif ou nul : e^(e × ln x). 0^e vaut 0 pour e plus grand que zéro, 1 pour e nul ; x^0 vaut 1.
    /// Refuse un x négatif (une puissance non entière n'y existe pas) et 0 à une puissance négative.
    /// </summary>
    public static double Puissance(double x, double exposant)
    {
        if (!(x >= 0.0) || double.IsPositiveInfinity(x))
            throw new ArgumentOutOfRangeException(nameof(x), "La puissance du Noyau n'existe que pour un nombre positif ou nul, et fini.");
        if (exposant == 0.0) return 1.0;
        if (x == 0.0)
            return exposant > 0.0 ? 0.0 : throw new ArgumentOutOfRangeException(nameof(exposant), "Zéro à une puissance négative n'existe pas.");
        return Exponentielle(exposant * Logarithme(x));
    }
}
