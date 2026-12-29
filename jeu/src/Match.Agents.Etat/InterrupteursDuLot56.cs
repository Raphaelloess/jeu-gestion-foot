namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Lot 56 « la réception et la reprise de course » (R282 et R283, 2026-12-29) : les interrupteurs du lot, hors du fichier de réglages. Faux dans le jeu : le moteur redonne alors ses empreintes
/// d'avant le lot, au bit près. Un interrupteur n'éteint que sa règle.
/// Le constat qui les fait naître (jeu/LISEZMOI.md, « Le lot 56 » ; sorties qualite/balayage/2026-12-23/lot-56-*) : le jugement de Raphaël (27 et 29/12) « les joueurs s'arrêtent toujours ou
/// avancent très très lentement avec le ballon ». Le lot 55 a montré que la lenteur est dans la première seconde après la réception (2,8 m/s dans la première demi-seconde, 5,2 m/s après 2 s, sans
/// adversaire à 5 m). Le lot 56 la mesure pas à pas sur les réceptions : le receveur arrive à 4,85 m/s en moyenne (s'il court à 3 m/s ou plus), il en a 4,06 au deuxième pas, 2,91 une demi-seconde après.
/// R282 (<see cref="LeReceveurLanceGardeSaVitesse"/>) : au pas qui suit l'obtention, la Décision donne TEMPORISER (R31, « il temporise là où il a obtenu le ballon ») et R8 le fait freiner pour s'arrêter
/// sur place ; le receveur lancé, lui, continue sa course pendant ce pas. R283 (<see cref="LaReprisePartDejaVersLAvant"/>) : à la première conduite après une réception, le premier contact oriente la
/// course : la vitesse du receveur est tournée vers la direction demandée, d'au plus « reception.angle_max » degrés, en perdant un peu de vitesse. Lues par la Physique seule (LeLot56.cs).
/// </summary>
public sealed record InterrupteursDuLot56(bool LeReceveurLanceGardeSaVitesse = false, bool LaReprisePartDejaVersLAvant = false)
{
    public static readonly InterrupteursDuLot56 Eteints = new();

    /// <summary>Les réglages du lot, demandés au fichier par la Physique, règle allumée ou non.</summary>
    public static readonly IReadOnlyList<string> ReglagesLusParLaPhysique = new[] { "reception.vitesse_min", "reception.angle_max", "reception.vitesse_gardee" };
}
