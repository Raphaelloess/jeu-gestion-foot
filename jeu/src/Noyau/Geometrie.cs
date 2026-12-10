using System.Text;

namespace Jeu.Noyau;

/// <summary>Un point du terrain en centimètres entiers. Origine : le centre du terrain ; X suit la longueur, Y la largeur.</summary>
public readonly record struct PointCm(long X, long Y);

/// <summary>
/// La frontière entre les calculs (nombres à virgule, en mètres) et le journal (centimètres entiers).
/// Toute longueur écrite dans un journal passe par ces deux fonctions, et par aucune autre.
/// </summary>
public static class Geometrie
{
    private const double LongueurMaxEnMetres = 1000000000.0;

    /// <summary>Mètres vers centimètres entiers, arrondi au plus proche (le demi s'éloigne de zéro).</summary>
    public static long EnCentimetres(double metres)
    {
        if (!(metres >= -LongueurMaxEnMetres && metres <= LongueurMaxEnMetres))
            throw new ArgumentOutOfRangeException(nameof(metres),
                "Longueur hors bornes ou non numérique : elle ne peut pas être écrite dans un journal.");
        return Maths.Arrondir(metres * 100.0);
    }

    public static PointCm EnCentimetres(double xMetres, double yMetres) =>
        new(EnCentimetres(xMetres), EnCentimetres(yMetres));

    /// <summary>
    /// Écrit des centimètres en mètres avec deux décimales et un point, à partir de l'entier :
    /// aucun arrondi, aucune dépendance à la langue de la machine.
    /// </summary>
    public static void EcrireEnMetres(StringBuilder sortie, long centimetres) =>
        Valeur.EcrireFixe(sortie, centimetres, 2);

    public static string TexteEnMetres(long centimetres)
    {
        var sb = new StringBuilder();
        EcrireEnMetres(sb, centimetres);
        return sb.ToString();
    }
}
