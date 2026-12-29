namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Lot 51 « le ballon dévié par un corps » (R272 et R273, 2026-12-29) : les interrupteurs du lot, hors du fichier de réglages. Faux dans le jeu : le moteur redonne alors ses empreintes
/// d'avant le lot, au bit près. Un interrupteur n'éteint que sa règle.
/// Le constat qui les fait naître (jeu/LISEZMOI.md, « Le lot 51 », graines 1 à 4 puis 1 à 8 de la configuration d'ensemble n°2, F ; sorties qualite/balayage/2026-12-23/lot-51-*) : les corners
/// sont à 2,5 par équipe et par match pour 4,98 dans le réel ; le gardien donne 0,88 corner (14 des 22 ballons repoussés finissent derrière la ligne : 64 %) pour 0,23 dans le réel (13,2 % des contacts
/// du gardien près de sa ligne), parce que le ballon repoussé est toujours visé vers le côté de sa ligne de but (R204, R224) ; et les défenseurs qui reculent vers leur but dévient un ballon qui
/// part, dans le moteur, comme s'ils étaient immobiles (R242).
/// R272 (<c>DirectionDeLArretDevie</c> dans LeLot51.cs) : le ballon repoussé est la réflexion du tir sur une main inclinée. R273 : le choc d'un défenseur en course est une collision avec un corps qui
/// bouge. Lues par la Physique seule (LeLot51.cs).
/// </summary>
public sealed record InterrupteursDuLot51(bool ArretDevieParLaMain = false, bool CorpsEnMouvement = false)
{
    public static readonly InterrupteursDuLot51 Eteints = new();

    /// <summary>Le réglage de R272, demandé au fichier par la Physique, règle allumée ou non (R273 ne lit que « ballon_contre.restitution », déjà lu).</summary>
    public static readonly IReadOnlyList<string> ReglagesLusParLaPhysique = new[] { "arret.angle_main_max" };
}
