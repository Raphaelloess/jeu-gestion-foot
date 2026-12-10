namespace Jeu.Noyau;

/// <summary>
/// Les mathématiques du jeu. Tout sinus, tout cosinus, toute racine passe par ici.
/// Les fonctions du langage peuvent rendre un dernier chiffre différent d'un système à l'autre ;
/// celles-ci n'utilisent que + − × ÷ et la racine carrée, que la norme des nombres à virgule
/// impose exactes au dernier bit. Le résultat est donc le même partout.
/// D'autres fonctions s'ajouteront dans d'autres fichiers (classe partielle), sans toucher à celles-ci.
/// </summary>
public static partial class Maths
{
    public const double Pi = 3.141592653589793;
    public const double DeuxPi = 6.283185307179586;

    /// <summary>Au-delà, la réduction de l'angle perd sa précision : on refuse plutôt que de rendre un résultat douteux.</summary>
    public const double AngleMax = 1000000.0;

    // π/2 coupé en deux morceaux (méthode de Cody et Waite, constantes de la bibliothèque publique fdlibm) :
    // le premier n'a que 33 bits utiles, donc « k × premier morceau » est exact tant que k tient sur 20 bits.
    private const double DemiPiHaut = 1.57079632673412561417e+00;
    private const double DemiPiBas = 6.07710050650619224932e-11;
    private const double DeuxSurPi = 0.6366197723675814;

    // Coefficients des séries de Taylor, écrits comme des divisions exactes d'entiers.
    private const double S3 = -1.0 / 6.0;
    private const double S5 = 1.0 / 120.0;
    private const double S7 = -1.0 / 5040.0;
    private const double S9 = 1.0 / 362880.0;
    private const double S11 = -1.0 / 39916800.0;
    private const double S13 = 1.0 / 6227020800.0;
    private const double S15 = -1.0 / 1307674368000.0;
    private const double S17 = 1.0 / 355687428096000.0;

    private const double C2 = -1.0 / 2.0;
    private const double C4 = 1.0 / 24.0;
    private const double C6 = -1.0 / 720.0;
    private const double C8 = 1.0 / 40320.0;
    private const double C10 = -1.0 / 3628800.0;
    private const double C12 = 1.0 / 479001600.0;
    private const double C14 = -1.0 / 87178291200.0;
    private const double C16 = 1.0 / 20922789888000.0;
    private const double C18 = -1.0 / 6402373705728000.0;

    public static double Racine(double x)
    {
        if (!(x >= 0.0))
            throw new ArgumentOutOfRangeException(nameof(x), "La racine d'un nombre négatif n'existe pas.");
        return Math.Sqrt(x);
    }

    /// <summary>L'entier le plus proche (le demi s'éloigne de zéro). Refuse ce qui ne tient pas dans un entier.</summary>
    public static long Arrondir(double x)
    {
        if (!(x >= -1000000000000000.0 && x <= 1000000000000000.0))
            throw new ArgumentOutOfRangeException(nameof(x), "Nombre hors bornes ou non numérique : il ne peut pas être arrondi à un entier.");
        return x >= 0.0 ? (long)(x + 0.5) : -(long)(-x + 0.5);
    }

    public static double Absolu(double x) => x < 0.0 ? -x : x;

    public static double Borner(double x, double min, double max) => x < min ? min : (x > max ? max : x);

    public static double Sinus(double angle)
    {
        long quart = Reduire(angle, out double r);
        return SelonLeQuart(quart, r);
    }

    public static double Cosinus(double angle)
    {
        long quart = Reduire(angle, out double r);
        return SelonLeQuart(quart + 1, r);
    }

    /// <summary>Ramène l'angle dans [−π/4, +π/4] et rend le nombre de quarts de tour retirés.</summary>
    private static long Reduire(double angle, out double r)
    {
        if (!(angle >= -AngleMax && angle <= AngleMax))
            throw new ArgumentOutOfRangeException(nameof(angle),
                "Angle hors des bornes admises par les mathématiques du Noyau (ou valeur non numérique).");
        double q = angle * DeuxSurPi;
        long k = Arrondir(q);
        double kd = k;
        r = (angle - kd * DemiPiHaut) - kd * DemiPiBas;
        return k;
    }

    private static double SelonLeQuart(long quart, double r)
    {
        // « & 3 » donne bien le reste par 4, y compris pour un nombre négatif.
        switch (quart & 3)
        {
            case 0: return SinusReduit(r);
            case 1: return CosinusReduit(r);
            case 2: return -SinusReduit(r);
            default: return -CosinusReduit(r);
        }
    }

    private static double SinusReduit(double r)
    {
        double z = r * r;
        double p = S3 + z * (S5 + z * (S7 + z * (S9 + z * (S11 + z * (S13 + z * (S15 + z * S17))))));
        return r + r * (z * p);
    }

    private static double CosinusReduit(double r)
    {
        double z = r * r;
        double p = C2 + z * (C4 + z * (C6 + z * (C8 + z * (C10 + z * (C12 + z * (C14 + z * (C16 + z * C18)))))));
        return 1.0 + z * p;
    }
}
