namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Lot 38 « le tireur a un geste » (R248, 2026-12-26) : l'interrupteur du lot, hors du fichier de réglages. Faux dans le jeu : le moteur redonne
/// alors ses empreintes d'avant le lot, au bit près. Un interrupteur n'éteint que sa règle.
/// Le constat (jeu/LISEZMOI.md, « Le lot 38 », graines 1 à 4 de la référence plus16 = plus15 + R246) : le ballon quitte le pied au pas même de la
/// décision de tirer (aucun geste), 60 % des tirs de 11 à 18 m sont pris au premier pas de décision après la réception (0,2 s), et 75 % des tirs
/// de 11 à 18 m ont un adversaire de champ qui, à 7 m/s, atteindrait en 0,3 s le cercle d'un mètre autour du tireur. Un défenseur qui ferme
/// le tireur pendant son geste le contre : la Physique ne le laissait jamais faire. R248 (<see cref="GesteDeFrappe"/>) : un tir du pied, du jeu
/// (ni penalty ni coup franc), part « tir.geste » pas après la décision ; le ballon reste à ses pieds, hors de portée de tout contrôle (R58), et les
/// joueurs continuent de courir : à la sortie du ballon, le contre se juge sur leurs places d'alors (le même contre qu'avant, « tir.rayon_contre »).
/// R248 est lue par la Physique seule (LeGesteDeFrappe.cs).
/// </summary>
public sealed record InterrupteursDuLot38(bool GesteDeFrappe = false)
{
    public static readonly InterrupteursDuLot38 Eteints = new();

    /// <summary>Le réglage de R248, demandé au fichier par la Physique, règle allumée ou non.</summary>
    public static readonly IReadOnlyList<string> ReglagesLusParLaPhysique = new[] { "tir.geste" };
}
