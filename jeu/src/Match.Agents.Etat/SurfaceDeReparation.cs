using Jeu.Noyau;

namespace Jeu.Match.Agents.Etat;

/// <summary>
/// La surface de réparation d'une équipe, dans SON repère (son but au centre (0 ; 0), u vers le but adverse) : le rectangle
/// u de 0 à 16,5, |v| au plus 20,16 (des constantes du terrain, pas des réglages). Un seul exemplaire du calcul de la
/// distance, pour R220 (la Décision : qui est à garder) et R221 (la Physique : quelle réception est disputée).
/// </summary>
public static class SurfaceDeReparation
{
    /// <summary>La distance du point (u ; v) à la surface ; 0 dedans.</summary>
    public static double Distance(double u, double v)
    {
        double horsU = u > ModeleDuTir.ProfondeurDeLaSurface ? u - ModeleDuTir.ProfondeurDeLaSurface : 0.0;
        double cote = Maths.Absolu(v);
        double horsV = cote > ModeleDuTir.DemiLargeurDeLaSurface ? cote - ModeleDuTir.DemiLargeurDeLaSurface : 0.0;
        return Maths.Racine(horsU * horsU + horsV * horsV);
    }
}
