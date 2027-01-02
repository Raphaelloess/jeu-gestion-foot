using Jeu.Match.Agents.Etat;

namespace Jeu.Match.Agents.Physique;

/// <summary>
/// Lot 64, R299 « le coup franc proche attend ses marqueurs » (2027-01-02), ÉTEINTE PAR DÉFAUT (<see cref="InterrupteursDuLot64"/>) : éteinte, le moteur redonne ses empreintes d'avant, au bit près. Aucun tirage,
/// aucun réglage nouveau : elle emploie la tolérance de place mobile de R209 (<see cref="ToleranceDePlaceMobile"/>, 1 m) et « remise.attente_max » (30 s), déjà dans le fichier de réglages.
///
/// LE CONSTAT (jeu/LISEZMOI.md, « Le lot 64 » ; programmes specs/moteur-de-match/calculs/coups_francs_dispo_lot_64.py, delai_du_coup_franc_wyscout_lot_64.py ; qualite/balayage/2026-12-23/lot-64-*). Jugement de Raphaël (2/1) :
/// « il ne peut pas y avoir d'attaquants seuls dans la surface ». R297 (lot 63) donne un marqueur à chacun des cinq attaquants de R209, mais la remise ne l'attend pas : la règle de R208 et R209 (« chaque joueur du plan est à sa place,
/// marqueurs exceptés, leur cible bouge ») ne regarde que le mur et les attaquants. Sur les 16 graines du lot 63 (70 coups francs de faute à 30 m ou moins) le coup franc est frappé 9,1 s après la faute (médiane, quartiles 8,8 à 9,5 s) et
/// 58,6 % ont un attaquant seul : chaque fois le seul dont le marqueur est encore en route (à 4,5 à 5,0 m de lui à la frappe). Dans le réel (Wyscout ouvert 2017-18, 5 championnats, 540 coups francs de faute à moins de 25 m) le coup franc
/// est joué 63,8 s après la faute (médiane, quartiles 54,7 à 74,9 s ; 10 % sous 46,3 s) ; de 25 à 35 m, 48,3 s (4864 coups francs).
///
/// R299. COMPORTEMENT RÉEL : au coup franc dangereux, l'arbitre laisse la défense s'organiser (mur, marquage) avant le coup de sifflet, et le tireur ne frappe pas avant que les défenseurs soient à leur homme. SOURCE : le délai du réel ci-dessus (la durée
/// écoulée est une mesure ; ce que les défenseurs font pendant ce temps ne se lit pas dans Wyscout : HYPOTHÈSE, point L64-2). LOI : au coup franc dont le plan a des marqueurs (R297), la remise n'est permise que quand, en plus de ce que R208 et R209
/// demandent déjà, chaque marqueur qui décide est à ToleranceDePlaceMobile (1 m) ou moins de sa cible du pas (1 m de son homme, côté but, hors du cercle de 9,15 m), ou que « remise.attente_max » pas se sont écoulés depuis le ballon mort (règle
/// existante, inchangée). Le corner, le penalty et les coups francs sans marqueurs ne sont pas touchés.
/// </summary>
public sealed partial class PhysiqueDuPas
{
    /// <summary>Les interrupteurs du lot 64, tels que le moteur les règle. Éteints dans le jeu.</summary>
    public InterrupteursDuLot64 Lot64 { get; init; } = InterrupteursDuLot64.Eteints;

    /// <summary>
    /// R299, la loi seule : un marqueur de la remise retient la frappe quand la règle est allumée, que la remise est un coup franc (ni corner ni penalty) et qu'il est à plus de ToleranceDePlaceMobile (1 m) de sa cible du pas.
    /// Un joueur qui ne décide pas a pour cible sa propre place : il ne retient rien.
    /// </summary>
    public static bool LeMarqueurRetientLaFrappe(bool regleAllumee, string sorteDeRemise, double distanceALaCible) =>
        regleAllumee && sorteDeRemise == SortesDeRemise.CoupFranc && distanceALaCible > ToleranceDePlaceMobile;
}
