namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Lot 64 « le coup franc proche : les attaquants se tiennent derrière le cercle du mur (R298) et la défense a le temps de se placer (R299) » (2027-01-02) : les interrupteurs du lot, hors du fichier de réglages. Faux dans le jeu : le moteur redonne alors ses empreintes
/// d'avant le lot, au bit près. Aucune valeur de réglage nouvelle : la règle lit les 9,15 m de la loi 13, la distance de marquage de R205 (1 m côté but) et la surface de but de R209.
/// Le constat qui la fait naître (jeu/LISEZMOI.md, « Le lot 64 » ; sorties qualite/balayage/2026-12-23/lot-64-*) : jugement de Raphaël (2/1, graine 1, K15) « le marquage ne va pas : sûrement trop de joueurs dans le mur,
/// et il ne peut pas y avoir d'attaquants seuls dans la surface » ; le lot 63 (R297) ramène les attaquants seuls de 59,8 % à 31,9 % mais, à moins de 25 m, 8 à 9 défenseurs se retrouvent sur la couronne de 9,15 m autour du
/// ballon : les cinq attaquants de R209 se rangent à un mètre devant le dernier défenseur, donc sur la ligne du mur, leurs marqueurs à un mètre côté but y sont ramenés par la loi 13 (<see cref="Jeu.Match.Agents.Decision.DecisionDesJoueurs.HorsDuRondDuBallon"/>),
/// et le tireur n'a alors devant lui que des passes de 8 à 16 m vers un attaquant posé DEVANT le mur (100 % des coups francs proches du lot 63 : passe, aucun tir, aucun centre).
/// R299 (<see cref="LeCoupFrancAttendSesMarqueurs"/>) : le coup franc est frappé 9,1 s (médiane ; quartiles 8,8 à 9,5 s) après la faute, quand les attaquants sont en place ; la remise n'attend pas les marqueurs de R297, qui ont 10 à 30 m à courir :
/// sur 70 coups francs de faute à 30 m ou moins, 58,6 % ont un attaquant seul (le seul dont le marqueur court encore) ; dans le réel (Wyscout, 2017-18) le coup franc à moins de 25 m est joué 63,8 s (médiane) après la faute.
/// </summary>
public sealed record InterrupteursDuLot64(bool LesAppelsDuCoupFrancSeTiennentDerriereLeCercleDuMur = false, bool LeCoupFrancAttendSesMarqueurs = false)
{
    public static readonly InterrupteursDuLot64 Eteints = new();

    /// <summary>Vrai si une des deux règles est allumée.</summary>
    public bool UneRegleAllumee => LesAppelsDuCoupFrancSeTiennentDerriereLeCercleDuMur || LeCoupFrancAttendSesMarqueurs;
}
