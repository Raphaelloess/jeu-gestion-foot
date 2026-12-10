using System.Text;

namespace Jeu.Noyau;

/// <summary>
/// Le hasard du jeu. Algorithme public : xoshiro256** (David Blackman et Sebastiano Vigna, 2018),
/// amorcé par SplitMix64 (Sebastiano Vigna, 2015). Il ne calcule qu'avec des nombres entiers :
/// même graine, même suite, sur toute machine et avec toute version de .NET.
/// Le générateur fourni par le langage n'est jamais utilisé : sa suite peut changer d'une version à l'autre.
/// </summary>
public sealed class Hasard
{
    /// <summary>
    /// Plus grande graine admise : 2 puissance 53, moins 1. Au-delà, un navigateur ne relit plus
    /// le nombre exactement dans l'en-tête du journal. C'est une limite de format, pas un réglage du jeu.
    /// </summary>
    public const long GraineMax = 9007199254740991;

    private ulong _s0, _s1, _s2, _s3;

    private Hasard(ulong s0, ulong s1, ulong s2, ulong s3)
    {
        // Un état entièrement nul bloquerait le générateur sur zéro pour toujours.
        if ((s0 | s1 | s2 | s3) == 0)
            throw new ArgumentException("L'état du hasard ne peut pas être entièrement nul.");
        _s0 = s0; _s1 = s1; _s2 = s2; _s3 = s3;
    }

    /// <summary>Sert au test contre les valeurs de référence publiées, qui partent d'un état donné.</summary>
    public static Hasard DepuisEtat(ulong s0, ulong s1, ulong s2, ulong s3) => new(s0, s1, s2, s3);

    /// <summary>Le flux principal d'une graine. Les matchs utilisent plutôt des flux nommés.</summary>
    public static Hasard DepuisGraine(long graine)
    {
        VerifierGraine(graine);
        ulong etat = (ulong)graine;
        return Amorcer(ref etat);
    }

    /// <summary>
    /// Un flux nommé (« decision », « physique », « arbitre »…), tiré de la graine et du nom.
    /// Chaque flux a son propre état : un tirage de plus dans l'un ne décale pas les autres.
    /// Le nom est mêlé à la graine par un calcul à nous (FNV-1a sur 64 bits), jamais par
    /// l'empreinte de chaîne du langage, qui change à chaque lancement du programme.
    /// </summary>
    public static Hasard Flux(long graine, string nom)
    {
        VerifierGraine(graine);
        if (string.IsNullOrEmpty(nom))
            throw new ArgumentException("Un flux de hasard doit avoir un nom.");
        ulong etat = (ulong)graine;
        ulong melange = SplitMix64.Suivant(ref etat);
        ulong etatDuFlux = melange ^ Fnv1a64(Encoding.UTF8.GetBytes(nom));
        return Amorcer(ref etatDuFlux);
    }

    private static Hasard Amorcer(ref ulong etat)
    {
        ulong a = SplitMix64.Suivant(ref etat);
        ulong b = SplitMix64.Suivant(ref etat);
        ulong c = SplitMix64.Suivant(ref etat);
        ulong d = SplitMix64.Suivant(ref etat);
        return new Hasard(a, b, c, d);
    }

    private static void VerifierGraine(long graine)
    {
        if (graine < 0 || graine > GraineMax)
            throw new ArgumentOutOfRangeException(nameof(graine),
                $"Une graine est un nombre entier entre 0 et {GraineMax}.");
    }

    /// <summary>FNV-1a sur 64 bits (Fowler, Noll, Vo) : algorithme public, en nombres entiers.</summary>
    public static ulong Fnv1a64(byte[] octets)
    {
        ulong h = 14695981039346656037UL;
        foreach (byte o in octets)
        {
            h ^= o;
            h *= 1099511628211UL;
        }
        return h;
    }

    /// <summary>Le tirage brut : 64 bits.</summary>
    public ulong Suivant()
    {
        ulong resultat = RotationGauche(_s1 * 5, 7) * 9;
        ulong t = _s1 << 17;
        _s2 ^= _s0;
        _s3 ^= _s1;
        _s1 ^= _s2;
        _s0 ^= _s3;
        _s2 ^= t;
        _s3 = RotationGauche(_s3, 45);
        return resultat;
    }

    private static ulong RotationGauche(ulong x, int k) => (x << k) | (x >> (64 - k));

    /// <summary>
    /// Un nombre dans [0, 1[. On garde les 53 bits de poids fort : la conversion et la
    /// multiplication par une puissance de deux sont exactes, donc identiques partout.
    /// </summary>
    public double Unite() => (Suivant() >> 11) * (1.0 / 9007199254740992.0);

    /// <summary>Un nombre dans [min, max[.</summary>
    public double Entre(double min, double max) => min + (max - min) * Unite();

    /// <summary>
    /// La coupure de la loi normale : un tirage z est ramené entre −3 et +3. Constante fixe du Noyau,
    /// pas une valeur de réglage (spécification des étapes 1 et 2, « Notations »).
    /// </summary>
    public const double CoupureDeLaLoiNormale = 3.0;

    /// <summary>
    /// « z plafonné » : un tirage de loi normale centrée réduite, ramené à −3 ou à +3 s'il dépasse.
    /// Méthode de Box et Muller : z = √(−2 ln U1) × cos(2π U2). On ne garde que le cosinus et on jette
    /// le sinus, pour que chaque z consomme toujours exactement deux tirages du flux, quelles que soient
    /// les valeurs tirées : le nombre de tirages ne dépend jamais de ce qui a été tiré.
    /// U1 est pris dans ]0, 1] (1 − Unite()) pour que le logarithme existe toujours.
    /// Le logarithme, la racine et le cosinus sont ceux du Noyau : même résultat sur toute machine.
    /// </summary>
    public double NormalePlafonnee()
    {
        double u1 = 1.0 - Unite();
        double u2 = Unite();
        double rayon = Maths.Racine(-2.0 * Maths.Logarithme(u1));
        double z = rayon * Maths.Cosinus(Maths.DeuxPi * u2);
        return Maths.Borner(z, -CoupureDeLaLoiNormale, CoupureDeLaLoiNormale);
    }

    /// <summary>Un entier dans [0, borneExclue[, sans biais (on rejette la queue incomplète).</summary>
    public int Entier(int borneExclue)
    {
        if (borneExclue <= 0)
            throw new ArgumentOutOfRangeException(nameof(borneExclue), "La borne doit être au moins 1.");
        ulong n = (ulong)borneExclue;
        ulong limite = ulong.MaxValue - ((ulong.MaxValue % n) + 1) % n;
        while (true)
        {
            ulong x = Suivant();
            if (x <= limite) return (int)(x % n);
        }
    }
}

/// <summary>SplitMix64 : sert seulement à fabriquer l'état de départ du générateur.</summary>
public static class SplitMix64
{
    public static ulong Suivant(ref ulong etat)
    {
        etat += 0x9E3779B97F4A7C15UL;
        ulong z = etat;
        z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
        z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
        return z ^ (z >> 31);
    }
}
