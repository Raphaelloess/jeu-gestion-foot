namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Lot 60 « la course du porteur avec le ballon, suite » (R290 et R291, 2027-01-01) : les interrupteurs du lot, hors du fichier de réglages. Faux dans le jeu : le moteur redonne alors ses empreintes
/// d'avant le lot, au bit près. Un interrupteur n'éteint que sa règle.
/// Le constat qui les fait naître (jeu/LISEZMOI.md, « Le lot 60 » ; sorties qualite/balayage/2026-12-23/lot-60-*) : le jugement de Raphaël (27 et 29/12, 31/12) « les joueurs s'arrêtent toujours ou
/// avancent très très lentement avec le ballon ». Mesuré pas à pas sur la configuration retenue K14 (graines 1 à 4) : la Physique rejoue exactement ce que la Décision demande (le rejeu de R8 redonne la
/// vitesse réelle à 0,05 m/s près dans 88 à 93 % des périodes de conduite) ; 182 arrêts du porteur par match (3 m/s ou plus, puis moins de 1 m/s en une seconde), dont 148 sur une temporisation ; et une
/// loi de course plus rapide (R278 et R279) rend le porteur plus LENT dans le match, parce que la Décision prévoit alors plus de tacles (12,8 % des conduites, puis 21,0 %) et attend plus (10,7 %, puis 14,8 %).
/// R290 (<see cref="LAttenteEnCourseNeSArretePas"/>) : le porteur qui court et attend (TEMPORISER) ralentit jusqu'à un trot sans s'arrêter net (sauf un adversaire à moins de « attente_course.protection »).
/// R291 (<see cref="LePorteurLibreCourtAVitesseReelle"/>) : le porteur qui conduit avec de l'espace (aucun adversaire de champ à moins de « course_libre.rayon ») plafonne à « course_ballon.part_vitesse »
/// de sa vitesse maximale, sans freiner pour son point visé, sans perdre d'accélération. Lues par la Physique seule (LeLot60.cs) : la Décision ne prévoit pas ces deux mouvements.
/// </summary>
public sealed record InterrupteursDuLot60(bool LAttenteEnCourseNeSArretePas = false, bool LePorteurLibreCourtAVitesseReelle = false)
{
    public static readonly InterrupteursDuLot60 Eteints = new();

    /// <summary>Les réglages du lot, demandés au fichier par la Physique, règle allumée ou non. (« course_ballon.part_vitesse », du lot 54, est aussi lue par R291.)</summary>
    public static readonly IReadOnlyList<string> ReglagesLusParLaPhysique = new[] { "attente_course.trot", "attente_course.protection", "course_libre.rayon" };
}
