using Jeu.Match.Agents.Etat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Physique;

/// <summary>
/// Lot 54, R278 « la course du porteur avec le ballon » (2026-12-29), ÉTEINTE PAR DÉFAUT (<see cref="InterrupteursDuLot54"/>) : éteinte, le moteur redonne ses empreintes d'avant, au bit près.
///
/// LE CONSTAT (jeu/LISEZMOI.md, « Le lot 54 » ; programme specs/moteur-de-match/calculs/course_du_porteur_lot_54.py ; sorties qualite/balayage/2026-12-23/lot-54-*). Raphaël (27 et 29/12) : « les joueurs
/// s'arrêtent toujours ou au moins avancent très très lentement avec le ballon ». La loi de course du moteur (R7, R8) rejouée de l'arrêt, joueur d'attributs 50 : 20 m en 3,61 s sans ballon et 4,16 s avec
/// (rapport des vitesses 0,87), 5 m en 1,46 s sans et 1,49 s avec (rapport 0,98 : aucune perte au démarrage, le plafond de 0,8 n'est pas atteint).
///
/// LE RÉEL. Sprint de 30 m de l'arrêt sur herbe, 52 joueurs professionnels (première division tunisienne ; PMC13551331, tableau 1) : T5 1,253 s sans ballon, 1,451 s avec (rapport des vitesses 0,864) ; T20
/// 3,291 s sans, 3,638 s avec (0,905) ; profil force-vitesse : vitesse maximale théorique V0 8,48 m/s sans, 7,99 avec (0,942) ; force horizontale de départ F0 9,47 N/kg sans, 7,20 avec (0,761).
/// 33 joueuses professionnelles, 20 m (PMC9807573) : 22,39 km/h sans, 20,37 avec (0,910). Le ballon se joue en 5 à 8 touches sur 20 m (l'extérieur du pied) : la perte de ces touches est dans ces mesures.
///
/// R278. COMPORTEMENT. Un joueur qui conduit le ballon court presque aussi vite au plus fort de sa course (0,94 de sa vitesse maximale) mais accélère nettement moins fort (0,76 de son accélération) : il
/// pousse le ballon devant lui à chaque foulée. LOI : le porteur qui conduit (le déplacement « conduite » de R61) a pour vitesse maximale « course_ballon.part_vitesse » × sa vitesse maximale de R7 (au
/// lieu de « conduite.part_vitesse », 0,8) et, quand il ACCÉLÈRE (R8, étape 3), la limite de son changement de vitesse est multipliée par « course_ballon.part_acceleration » ; son freinage, son virage et
/// sa vitesse d'arrêt net ne changent pas (aucune mesure réelle ne les sépare de la course sans ballon, hors du zigzag de 20 m de Preissler : le virage du moteur le reproduit, rapport au 20 m droit de
/// 0,55 à 0,66 pour 0,62 dans le réel). Aucun tirage. Le gardien ne conduit pas (R72). VÉRIFICATION par la loi, sans réglage de ce lot sur le résultat : avec 0,94 et 0,76 (deux mesures qui ne
/// sont pas celles de T5 et T20), le moteur donne T5 1,67 s et T20 3,99 s avec ballon (rapports 0,871 et 0,906 contre 0,864 et 0,905 dans le réel).
///
/// R279. COMPORTEMENT. Un joueur qui conduit le ballon dans une direction ne freine pas pour s'arrêter sur le point qu'il a devant lui : ce point (D de R44, à « conduite.distance » = 5 m) n'est qu'un cap,
/// redonné à chaque décision (toutes les 0,5 s). LE DÉFAUT MESURÉ (Python, `course_du_porteur_lot_54.py`, mode « decisions ») : avec le freinage de R8 vers D, le porteur ralentit à la fin de chaque période
/// pour pouvoir s'arrêter sur D (6 m/s² de freinage) ; plafond de 5,6 m/s : vitesse tenue 5,57 m/s (au plus bas 5,47) ; plafond de 6,58 m/s (R278 seule) : 5,81 m/s au lieu de 6,58 (au plus bas 5,39). LOI : le déplacement « conduite » du porteur se fait « sans freinage »
/// (R8, la course de R57 vers un ballon au sol) : la vitesse voulue est le plafond, ou celle qui atteint D en un pas. SOURCE : Preissler et coll. posent un cône 5 m après l'arrivée « pour que les joueuses courent
/// sans ralentir » (PMC9807573) : la course mesurée n'a aucun arrêt devant elle. Que le point visé ne soit pas un arrêt est une HYPOTHÈSE de modèle (point L54-1) ; le freinage à l'approche d'un adversaire
/// ou d'un but vient de la décision (temporisation, passe, tir) et de R155 (le corps qui barre la route), pas de ce point.
///
/// SOURCES. « course_ballon.part_vitesse » 0,94 et « course_ballon.part_acceleration » 0,76 : le rapport des V0 et celui des F0 de la mesure de 52 professionnels (recherche/statistiques/12-vitesse-avec-ballon-
/// professionnels-2026.md). ATTENTION : ces rapports sont mesurés, pas les valeurs absolues : un joueur d'attributs 50 reste plus lent que le professionnel mesuré (20 m en 3,61 s contre 3,29 s) ; c'est
/// l'échelle des attributs, hors de ce lot (point L54-3).
/// </summary>
public sealed partial class PhysiqueDuPas
{
    /// <summary>Les interrupteurs du lot 54, tels que le moteur les règle. Éteints dans le jeu.</summary>
    public InterrupteursDuLot54 Lot54 { get; init; } = InterrupteursDuLot54.Eteints;

    // Les valeurs de donnees/reglages/agents.json, demandées règle allumée ou non.
    private double _courseBallonPartVitesse, _courseBallonPartAcceleration;

    private void DemanderLesReglagesDuLot54(LecteurDeReglages r)
    {
        _courseBallonPartVitesse = r.Demander("course_ballon.part_vitesse");
        if (!(_courseBallonPartVitesse > 0.0 && _courseBallonPartVitesse <= 1.0))
            throw MauvaisReglage("course_ballon.part_vitesse", _courseBallonPartVitesse, "une part de la vitesse maximale, de plus de 0 à 1 : R278, le plafond du porteur qui conduit le ballon");
        _courseBallonPartAcceleration = r.Demander("course_ballon.part_acceleration");
        if (!(_courseBallonPartAcceleration > 0.0 && _courseBallonPartAcceleration <= 1.0))
            throw MauvaisReglage("course_ballon.part_acceleration", _courseBallonPartAcceleration, "une part de l'accélération maximale, de plus de 0 à 1 : R278, ce que le porteur qui conduit le ballon garde de son accélération");
    }

    /// <summary>La part de sa vitesse maximale que le porteur garde en conduite : « conduite.part_vitesse » (R61), ou, avec R278, « course_ballon.part_vitesse ».</summary>
    internal double PartVitesseEnConduite => Lot54.LaCourseAvecLeBallon ? _courseBallonPartVitesse : _conduitePartVitesse;

    /// <summary>La part de son accélération que le porteur garde en conduite : 1 (rien ne change), ou, avec R278, « course_ballon.part_acceleration ».</summary>
    internal double PartAccelerationEnConduite => Lot54.LaCourseAvecLeBallon ? _courseBallonPartAcceleration : 1.0;

    /// <summary>R279 : le déplacement « conduite » se fait sans freinage (la vitesse voulue ne dépend pas de la distance à D).</summary>
    internal bool ConduiteSansFreinage => Lot54.LePorteurNeFreinePasPourSonPointVise;
}
