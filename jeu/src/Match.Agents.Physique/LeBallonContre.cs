using Jeu.Match.Agents.Etat;
using Jeu.Match.Contrat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Physique;

/// <summary>
/// Lot 33, R242 « le ballon contré garde sa vitesse et sa direction déviée » (2026-12-26), ÉTEINTE PAR DÉFAUT (<see cref="InterrupteursDuLot33"/>) :
/// éteinte, le moteur redonne ses empreintes d'avant, au bit près.
///
/// CE QUE LA RÈGLE REPRODUIT. Dans le vrai football, un ballon qui touche un défenseur (tir contré, centre dévié) ne s'arrête pas : il
/// change de direction et garde une grande part de sa vitesse ; s'il part vers la ligne de fond, c'est un corner. Le moteur faisait
/// autrement : un tir contré est posé à l'arrêt à « tir.rebond_contre » (3 m) du contreur (R55), un centre que l'adversaire rate au contrôle
/// repart à « controle.vitesse_gardee » (0,3) de sa vitesse dans sa direction à 30 degrés près, jamais en arrière (R59). Mesure (graines 1 à 4,
/// plus12 ; jeu/LISEZMOI.md, « Le lot 33 ») : 20 tirs contrés, 0,0 m/s après le contact pour 20,9 avant, aucune sortie derrière la ligne ;
/// 11 centres ratés par l'adversaire, 0,30 de la vitesse gardée.
///
/// LE MODÈLE : la collision du ballon contre un corps, restitution seule. Au point de contact le corps est une paroi de normale n (du centre
/// du corps vers le point de contact). La vitesse horizontale v du ballon se coupe en une part normale (v · n) et une part tangente. Si le
/// ballon va vers le corps (v · n &lt; 0), la part normale est renvoyée multipliée par e (« ballon_contre.restitution », le coefficient de
/// restitution, entre 0 : le ballon colle, et 1 : il rebondit sans perte) et la part tangente est gardée (le contact est bref, le frottement
/// d'une paroi lisse ne l'entame pas : un ballon qui effleure garde presque toute sa vitesse, un ballon de face est renvoyé à e fois sa
/// vitesse) : v' = v − (1 + e) (v · n) n. Si le ballon s'éloigne déjà du corps (v · n ≥ 0), aucune impulsion : v' = v. L'énergie ne peut que
/// baisser : |v'|² = |v|² − (1 − e²) (v · n)², donc |v'| ≤ |v|.
///
/// CE QUE LA RÈGLE TOUCHE. 1. Le tir contré (TirEtGardien.cs, « Contrer ») : le contact est au point où le tir entre dans le cercle de
/// « tir.rayon_contre » du contreur ; le ballon y reste, à la hauteur qu'il avait, avec la vitesse v' (R217, lot 16, faisait le même
/// découpage avec les parts « ballon.rebond » et « ballon.conservation_rebond » du sol et « tir_devie.part_vitesse » pour un ballon qui
/// s'éloigne : R242 la remplace quand elle est allumée, les deux ne se cumulent pas). 2. Le centre qu'un adversaire rate au contrôle
/// (LeBallonJoue.cs, « Toucher » : frappe de genre « centre », adversaire de l'équipe du frappeur, contrôle raté) : le contact est au
/// bord de son cercle de jeu (« controle.rayon »), le ballon repart avec la vitesse v' au lieu de « controle.vitesse_gardee » et de la
/// déviation tirée dans le flux « physique ». LE HASARD : aucun tirage de plus ; le tirage z du contrôle raté est pris quand même (même
/// flux, même ordre), mais il ne sert plus au centre contré. Les têtes (R85, R86, R110, R111) et les passes ne sont pas touchées.
/// </summary>
public sealed partial class PhysiqueDuPas
{
    /// <summary>Les interrupteurs du lot 33, tels que le moteur les règle. Éteints dans le jeu.</summary>
    public InterrupteursDuLot33 Lot33 { get; init; } = InterrupteursDuLot33.Eteints;

    // R242 : la valeur de donnees/reglages/agents.json, demandée règle allumée ou non.
    private double _restitutionDuCorps;

    private void DemanderLeReglageDuBallonContre(LecteurDeReglages r)
    {
        _restitutionDuCorps = r.Demander("ballon_contre.restitution");
        if (!(_restitutionDuCorps >= 0.0 && _restitutionDuCorps <= 1.0))
            throw MauvaisReglage("ballon_contre.restitution", _restitutionDuCorps, "un coefficient de 0 à 1 : la part de sa vitesse vers le corps qu'un ballon contré lui rend en repartant (0 : il colle, 1 : il rebondit sans perte) (R242)");
    }

    /// <summary>
    /// R242 : la vitesse horizontale (m/s) d'un ballon de vitesse (vx ; vy) qui touche un corps de normale (nx ; ny) (pointant du corps vers le
    /// ballon, pas forcément de longueur 1) avec le coefficient de restitution « e » : v − (1 + e) (v · n) n si le ballon va vers le corps,
    /// sa vitesse inchangée sinon. Une normale nulle ne donne aucune direction : le ballon est renvoyé sur lui-même (vitesse × −e).
    /// </summary>
    public static (double Vx, double Vy) VitesseApresLeCorps(double vx, double vy, double nx, double ny, double e)
    {
        double d = Maths.Racine(nx * nx + ny * ny);
        if (!(d > 0.0)) return (-e * vx, -e * vy);
        nx /= d;
        ny /= d;
        double vn = vx * nx + vy * ny;
        if (!(vn < 0.0)) return (vx, vy);
        return (vx - (1.0 + e) * vn * nx, vy - (1.0 + e) * vn * ny);
    }

    /// <summary>R242 : la restitution de la collision ballon-corps, la valeur lue au fichier.</summary>
    public double RestitutionDuCorps => _restitutionDuCorps;
}
