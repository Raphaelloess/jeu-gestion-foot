using Jeu.Noyau;

namespace Jeu.Match.Agents.Etat;

/// <summary>
/// R57 : la durée de course d'un joueur sur une distance, départ arrêté. Un seul exemplaire, ici, parce
/// que deux modules la lisent : la Physique (course au ballon, R57) et la Décision (temps d'accès au
/// porteur du défenseur désigné, R75, tâche 2.2a2). Ni l'un ni l'autre n'a le droit d'appeler l'autre.
/// </summary>
public static class DureeDeCourse
{
    /// <summary>
    /// racine(2x / a) si x ≤ m² / (2a), sinon m / a + (x − m² / (2a)) / m. Infinie pour un joueur qui ne
    /// peut pas accélérer ; nulle pour une distance nulle.
    /// </summary>
    public static double DepartArrete(double metres, double accelerationMax, double vitesseMax)
    {
        if (!(metres > 0.0)) return 0.0;
        if (!(accelerationMax > 0.0) || !(vitesseMax > 0.0)) return double.PositiveInfinity;
        double lancement = vitesseMax * vitesseMax / (2.0 * accelerationMax);
        return metres <= lancement
            ? Maths.Racine(2.0 * metres / accelerationMax)
            : vitesseMax / accelerationMax + (metres - lancement) / vitesseMax;
    }

    /// <summary>
    /// Lot 39 (R249) : la durée de course sur « metres » d'un joueur déjà lancé, qui part avec la vitesse « vitesseInitiale » (m/s, vers la
    /// cible, 0 au moins), accélère de « accelerationMax » jusqu'à « vitesseMax ». Le pendant de <see cref="DepartArrete"/> : à vitesse
    /// initiale nulle, la même durée. Nulle pour une distance nulle ; infinie pour un joueur qui ne peut pas accélérer et qui n'est pas lancé.
    /// </summary>
    public static double Lancee(double metres, double vitesseInitiale, double accelerationMax, double vitesseMax)
    {
        if (!(metres > 0.0)) return 0.0;
        double v0 = vitesseInitiale > 0.0 ? vitesseInitiale : 0.0;
        if (v0 >= vitesseMax) return vitesseMax > 0.0 ? metres / vitesseMax : double.PositiveInfinity;
        if (!(accelerationMax > 0.0) || !(vitesseMax > 0.0)) return v0 > 0.0 ? metres / v0 : double.PositiveInfinity;
        double jusquaLaPointe = (vitesseMax * vitesseMax - v0 * v0) / (2.0 * accelerationMax);
        return metres <= jusquaLaPointe
            ? (-v0 + Maths.Racine(v0 * v0 + 2.0 * accelerationMax * metres)) / accelerationMax
            : (vitesseMax - v0) / accelerationMax + (metres - jusquaLaPointe) / vitesseMax;
    }
}
