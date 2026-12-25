namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Lot 25 « le dégagement de première et les tacles mesurés » (R227 et R228, 2026-12-25) : les deux interrupteurs du lot,
/// hors du fichier de réglages. Faux tous les deux dans le jeu : le moteur redonne alors ses empreintes d'avant le lot, au
/// bit près. Les constats qui les font naître (jeu/LISEZMOI.md, « Le lot 25 », le diagnostic) : 38 centres sur 100
/// finissent dans les pieds d'un défenseur qui contrôle au lieu de dégager, et une équipe obtient 0,1 à 0,25 corner par
/// match (réel : 5) ; une équipe tente 44 tacles par match (réel : 15 à 18) et en gagne la moitié (réel : 60 %).
/// Les deux règles sont lues par la Décision seule : R227 dans LeDegagementDePremiere.cs, R228 dans LesTaclesMesures.cs.
/// Le lot sort aussi en réglage le nombre que R217 (lot 16, le tir dévié) portait en dur dans la Physique.
/// </summary>
public sealed record InterrupteursDuLot25(bool DegagementDePremiere = false, bool TaclesMesures = false)
{
    public static readonly InterrupteursDuLot25 Eteints = new();

    /// <summary>Les deux réglages du lot demandés au fichier par la Décision, règles allumées ou non : R227 puis R228.</summary>
    public static readonly IReadOnlyList<string> ReglagesLusParLaDecision = new[] { "premiere.distance_adversaire", "tacle_mesure.seuil" };

    /// <summary>Le réglage de R217 (lot 16) sorti du code par ce lot, demandé au fichier par la Physique, règle allumée ou non.</summary>
    public static readonly IReadOnlyList<string> ReglagesLusParLaPhysique = new[] { "tir_devie.part_vitesse" };
}
