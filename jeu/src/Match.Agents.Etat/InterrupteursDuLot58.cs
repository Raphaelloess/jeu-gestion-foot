namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Lot 58 « le ballon vite et haut ne se contrôle pas, et le geste qui suit n'est pas parfait » (R286 et R287, 2026-12-31) : les interrupteurs du lot, hors du fichier de réglages. Faux dans le jeu :
/// le moteur redonne alors ses empreintes d'avant le lot, au bit près. Un interrupteur n'éteint que sa règle.
/// Le constat qui les fait naître (jeu/LISEZMOI.md, « Le lot 58 » ; sorties qualite/balayage/2026-12-23/lot-58-*) : le jugement de Raphaël (31/12) sur trois buts de la configuration G. Au corner, « il n'y a ni
/// l'espace ni le temps de contrôler un ballon, frappé très fort » ; sur le but de la 45e minute (graine 1), « dribbler à une telle vitesse dans un si petit espace, après un centre qui semble compliqué
/// à reprendre : tous les gestes étaient parfaits, du contrôle au tir ». Mesuré sur G, graines 1 à 4 : le premier attaquant qui touche un corner centré contrôle du pied dans 4 cas sur 7, le ballon arrive à 15 m/s
/// avec un adversaire à moins de 2 m dans 6 cas sur 7, et le contrôle réussit à 91 %.
/// R286 (<see cref="LeBallonViteEtHautNeSeControlePas"/>) : la chance de rater un contrôle monte avec la difficulté du ballon (vitesse, hauteur, pression ; corner : toujours à fond) ; un seul tirage, celui du contrôle.
/// R287 (<see cref="LeGesteSuivantNEstPasParfait"/>) : le receveur qui a contrôlé un ballon difficile dribble moins sûrement et tire moins juste pendant « controle_suite.duree » pas. Lues par la Physique seule (LeLot58.cs).
/// </summary>
public sealed record InterrupteursDuLot58(bool LeBallonViteEtHautNeSeControlePas = false, bool LeGesteSuivantNEstPasParfait = false)
{
    public static readonly InterrupteursDuLot58 Eteints = new();

    /// <summary>Les réglages du lot, demandés au fichier par la Physique, règle allumée ou non.</summary>
    public static readonly IReadOnlyList<string> ReglagesLusParLaPhysique = new[]
    {
        "controle_dur.vitesse_min", "controle_dur.vitesse_pleine", "controle_dur.part_max",
        "controle_suite.duree", "controle_suite.part_dribble", "controle_suite.part_tir", "controle_suite.part_lobee",
    };
}
