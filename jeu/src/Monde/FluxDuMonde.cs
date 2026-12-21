using System.Text;
using Jeu.Noyau;

namespace Jeu.Monde;

/// <summary>
/// M2 : un flux de hasard par système et par clé (« pays:AUR », « joueurs:AUR-D1-03 », « noms-clubs:AUR »).
/// La spécification du monde fixe un algorithme plus simple que celui des matchs, pour qu'un programme de
/// contrôle écrit à part (specs/monde/calculs/generation_controle.py) retrouve les mêmes tirages :
/// état = graine XOR FNV-1a 64 bits de la clé, puis SplitMix64 directement comme générateur.
/// Le logarithme, la racine et le cosinus sont ceux du Noyau : même monde sur toute machine.
/// </summary>
public sealed class FluxDuMonde
{
    private ulong _etat;

    public FluxDuMonde(long graine, string cle)
    {
        _etat = (ulong)graine ^ Hasard.Fnv1a64(Encoding.UTF8.GetBytes(cle));
    }

    /// <summary>Un nombre dans [0, 1[ : les 53 bits de poids fort de SplitMix64, divisés par 2^53 (exact).</summary>
    public double Uniforme() => (SplitMix64.Suivant(ref _etat) >> 11) * (1.0 / 9007199254740992.0);

    /// <summary>
    /// Box-Muller, cosinus seulement, coupé à ±3 (la constante du moteur). Deux tirages par appel, toujours.
    /// Le premier tirage pris comme 1 − u, pour que le logarithme existe.
    /// </summary>
    public double Normale()
    {
        double a = 1.0 - Uniforme();
        double b = Uniforme();
        double z = Maths.Racine(-2.0 * Maths.Logarithme(a)) * Maths.Cosinus(Maths.DeuxPi * b);
        return Maths.Borner(z, -Hasard.CoupureDeLaLoiNormale, Hasard.CoupureDeLaLoiNormale);
    }

    /// <summary>moyenne + sigma × z, puis coupé à [min, max].</summary>
    public double Normale(double moyenne, double sigma, double min = double.NegativeInfinity, double max = double.PositiveInfinity)
        => Maths.Borner(moyenne + sigma * Normale(), min, max);

    /// <summary>Un entier dans [0, n[ : partie entière de u × n (un seul tirage, comme le programme de contrôle).</summary>
    public int Entier(int n)
    {
        if (n <= 0) throw new ArgumentOutOfRangeException(nameof(n), "Le tirage d'un entier demande au moins une possibilité.");
        return (int)(Uniforme() * n) % n;
    }

    public T Choisir<T>(IReadOnlyList<T> liste) => liste[Entier(liste.Count)];
}
