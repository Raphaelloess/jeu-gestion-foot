namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Lot 63 « le ballon qui entre dans le but et le coup franc que personne ne marque » (R296 et R297, 2027-01-02) : les interrupteurs du lot, hors du fichier de réglages. Faux dans le jeu : le moteur redonne alors
/// ses empreintes d'avant le lot, au bit près. Un interrupteur n'éteint que sa règle. Aucune valeur de réglage nouvelle : R296 lit la vitesse, la réaction et l'accélération du gardien (R57, R68), R297 la distance
/// de marquage de R205 et les 9,15 m de la loi 13.
/// Le constat qui les fait naître (jeu/LISEZMOI.md, « Le lot 63 » ; sorties qualite/balayage/2026-12-23/lot-63-*) : le jugement de Raphaël (2/1) sur K15, graine 1. Le but de B n° 2 (pas 28600, 47:40) n'est pas un tir :
/// c'est un centre lobé à 33,7 m qui entre dans le but sans que personne le touche, le gardien ne bouge pas (2,2 s de vol). Mesuré sur K15, graines 1 à 4 : 3 buts sur 19 sont de ce genre. Et au coup franc,
/// 57,7 % des coups francs à 45 m ou moins ont un attaquant sans défenseur de champ à moins de 3 m dans la surface au moment où ils sont joués (mur moyen : 3,28 hommes, dans le réel 3 à 5).
/// R296 (<see cref="LeGardienVaSurLeBallonQuiEntre"/>) : le gardien qui voit un ballon en l'air, qui n'est pas un tir, passer la ligne de SON but dans le cadre (largeur et hauteur) court à ce point de la ligne
/// (Physique, SortieDuGardien.cs). R297 (<see cref="ChaqueAppelDuCoupFrancASonMarqueur"/>) : chaque attaquant que le plan d'un coup franc envoie dans la surface (R209) reçoit un marqueur parmi les défenseurs
/// qui ne sont pas dans le mur (Décision, plan de remise, Lot15.cs).
/// </summary>
public sealed record InterrupteursDuLot63(bool LeGardienVaSurLeBallonQuiEntre = false, bool ChaqueAppelDuCoupFrancASonMarqueur = false)
{
    public static readonly InterrupteursDuLot63 Eteints = new();

    /// <summary>Vrai si une des deux règles est allumée.</summary>
    public bool UneRegleAllumee => LeGardienVaSurLeBallonQuiEntre || ChaqueAppelDuCoupFrancASonMarqueur;
}
