namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Lot 54 « la course du porteur avec le ballon » (R278, 2026-12-29) : l'interrupteur du lot, hors du fichier de réglages. Faux dans le jeu : le moteur redonne alors ses empreintes
/// d'avant le lot, au bit près.
/// Le constat qui le fait naître (jeu/LISEZMOI.md, « Le lot 54 » ; sorties qualite/balayage/2026-12-23/lot-54-*) : le jugement de Raphaël (27 et 29/12) « les joueurs s'arrêtent avec le ballon ou
/// avancent très très lentement ». Le lot 53 a mesuré 3,45 m/s pour le porteur de champ et 4,80 m/s en ligne droite avec ballon contre 5,53 m/s sans ballon (rapport 0,87). Les mesures réelles de
/// 52 joueurs professionnels (sprint de 30 m de l'arrêt, avec et sans ballon, profil force-vitesse) donnent, avec ballon : une vitesse maximale à 0,94 de celle sans ballon, une force de départ à 0,76,
/// et sur 20 m un rapport de 0,905 (0,91 chez 33 joueuses professionnelles). Le moteur avait un plafond à 0,8 et aucune perte à l'accélération : trop lent en croisière, trop vif au démarrage.
/// R278 (<see cref="LaCourseAvecLeBallon"/>) : le porteur qui conduit le ballon plafonne à « course_ballon.part_vitesse » de sa vitesse maximale et garde « course_ballon.part_acceleration » de son
/// accélération. Lue par la Physique (LeLot54.cs, LeBallonJoue.cs) et par la Décision, qui prévoit « comme le moteur » (LeDuelPrevu.cs, ValeurDuJeu.cs).
/// R279 (<see cref="LePorteurNeFreinePasPourSonPointVise"/>) : le porteur qui conduit le ballon ne freine pas pour s'arrêter sur le point D (R44) qu'il vise : D est une direction, à « conduite.distance » devant
/// lui, redonnée à chaque décision (0,5 s) ; or le freinage de R8 vers D le fait ralentir à chaque fin de période (mesuré en Python : plafond de 5,6 m/s, vitesse tenue 5,57 ; plafond de 6,58 m/s, vitesse tenue
/// 5,81 seulement : le plafond plus haut de R278 ne rendrait que 0,24 des 0,98 m/s gagnés). Il court donc « sans freinage » (R8, la course de R57 vers un ballon au sol). Lue par la Physique et par la Décision (même raison que R278).
/// </summary>
public sealed record InterrupteursDuLot54(bool LaCourseAvecLeBallon = false, bool LePorteurNeFreinePasPourSonPointVise = false)
{
    public static readonly InterrupteursDuLot54 Eteints = new();

    /// <summary>Les réglages du lot demandés au fichier par la Physique et par la Décision, règle allumée ou non.</summary>
    public static readonly IReadOnlyList<string> ReglagesLus = new[] { "course_ballon.part_vitesse", "course_ballon.part_acceleration" };
}
