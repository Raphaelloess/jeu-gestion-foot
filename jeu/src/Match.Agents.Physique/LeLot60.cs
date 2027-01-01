using Jeu.Match.Agents.Etat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Physique;

/// <summary>
/// Lot 60, R290 « l'attente en course ne s'arrête pas net » et R291 « le porteur libre court à sa vitesse réelle avec le ballon » (2027-01-01), ÉTEINTES PAR DÉFAUT (<see cref="InterrupteursDuLot60"/>) :
/// éteintes, le moteur redonne ses empreintes d'avant, au bit près.
///
/// LE CONSTAT (jeu/LISEZMOI.md, « Le lot 60 » ; programme specs/moteur-de-match/calculs/conduite_avec_ballon_lot_60.py ; sorties qualite/balayage/2026-12-23/lot-60-*). Raphaël (27 et 29/12, 31/12) : « les joueurs
/// s'arrêtent toujours ou au moins avancent très très lentement avec le ballon ». Mesuré sur K14, graines 1 à 4 : (1) la Physique fait exactement ce que la Décision demande (le rejeu de R8 sur chaque
/// période de conduite redonne la vitesse réelle à 0,05 m/s près dans 88 à 93 % des cas, écart moyen 0,02 à 0,07 m/s) ; (2) le porteur s'arrête (3 m/s ou plus, puis moins de 1 m/s en une seconde)
/// 182 fois par match, dont 148 sur une temporisation (R61 : « en temporisation, il reste sur place ») ; (3) libre (aucun adversaire à 5 m, 2 s après l'obtention) il conduit à 5,2 m/s pour un plafond de 5,6.
///
/// R290. COMPORTEMENT (HYPOTHÈSE, point L60-1) : un joueur qui court avec le ballon et qui attend une option ralentit, ballon au pied, jusqu'à un trot ; il ne s'immobilise pas net au milieu du terrain, sauf
/// s'il protège le ballon d'un adversaire tout proche. LOI : quand le porteur temporise (R31, R61) en courant à « attente_course.trot » ou plus, et qu'aucun adversaire de champ n'est à moins de
/// « attente_course.protection », il poursuit dans le sens de sa vitesse, à l'allure qui donne « attente_course.trot » (une course sans freinage de R8 vers un point à « conduite.distance » devant lui) ;
/// R8 le fait ralentir de son freinage maximal jusqu'à cette allure, pas plus bas. Il reprend ainsi sa conduite à 2 m/s et non à l'arrêt. Éteinte, ou plus lent que le trot, ou adversaire proche : il freine sur
/// place comme avant. Aucun tirage. Le gardien n'attend pas ainsi. La Décision prévoit l'attente sur place (duel prévu) : elle prévoit le porteur un peu en retrait de ce que le moteur joue.
///
/// R291. COMPORTEMENT : un joueur qui a de l'espace devant lui court avec le ballon presque aussi vite que sans ballon. LOI : le porteur qui conduit, quand aucun adversaire de champ n'est à moins de
/// « course_libre.rayon », plafonne à « course_ballon.part_vitesse » de sa vitesse maximale (0,94, le rapport des vitesses maximales théoriques avec et sans ballon de 52 professionnels : J Hum Kinet 2026, PMC13551331,
/// fiche recherche/statistiques/12) au lieu de « conduite.part_vitesse » (0,8), et il ne freine pas pour s'arrêter sur son point visé (D est un cap, R279). Son accélération ne change pas (1,0) : la loi de
/// R8 donne déjà 5 m en 1,49 s pour 1,45 s mesurés ; le « 0,76 » de R278 la ralentissait et rendait le porteur plus lent dans le match. Le rayon est une HYPOTHÈSE (point L60-2). Aucun tirage.
///
/// POURQUOI LA PHYSIQUE SEULE. R278 et R279 changeaient aussi le duel que la Décision prévoit : avec elles la Décision prévoit un tacle sur 21,0 % des conduites (12,8 % avant) et temporise plus (14,8 % des
/// décisions contre 10,7 %) : le porteur est alors PLUS lent (3,33 contre 3,77 m/s, graines 1 à 3). R290 et R291 ne touchent pas la Décision, qui voit le porteur comme avant (point L60-3 : à signaler à tech-moteur-ia).
/// </summary>
public sealed partial class PhysiqueDuPas
{
    /// <summary>Les interrupteurs du lot 60, tels que le moteur les règle. Éteints dans le jeu.</summary>
    public InterrupteursDuLot60 Lot60 { get; init; } = InterrupteursDuLot60.Eteints;

    // Les valeurs de donnees/reglages/agents.json, demandées règle allumée ou non.
    private double _attenteTrot, _attenteProtection, _courseLibreRayon;

    private void DemanderLesReglagesDuLot60(LecteurDeReglages r)
    {
        _attenteTrot = r.Demander("attente_course.trot");
        if (!(_attenteTrot > 0.0))
            throw MauvaisReglage("attente_course.trot", _attenteTrot, "une vitesse en m/s, de plus de 0 : R290, l'allure à laquelle le porteur qui court et attend ralentit sans s'arrêter");
        _attenteProtection = r.Demander("attente_course.protection");
        if (!(_attenteProtection >= 0.0))
            throw MauvaisReglage("attente_course.protection", _attenteProtection, "une distance en mètres, positive ou nulle : R290, sous cette distance à un adversaire de champ le porteur qui attend protège le ballon et freine sur place (0 : jamais)");
        _courseLibreRayon = r.Demander("course_libre.rayon");
        if (!(_courseLibreRayon >= 0.0))
            throw MauvaisReglage("course_libre.rayon", _courseLibreRayon, "une distance en mètres, positive ou nulle : R291, le porteur est « libre » quand aucun adversaire de champ n'est plus près que cela (0 : toujours libre)");
    }

    /// <summary>Vrai si un adversaire de champ du joueur « vu » est à moins de « rayon » mètres de lui, sur la photo (le gardien n'est pas un adversaire de champ).</summary>
    private static bool UnAdversaireDeChampAMoinsDe(PhotoDeLInstant photo, JoueurVu vu, double rayon)
    {
        foreach (JoueurVu autre in photo.Joueurs)
        {
            if (autre.Equipe == vu.Equipe || autre.EstGardien) continue;
            double dx = autre.X - vu.X, dy = autre.Y - vu.Y;
            if (dx * dx + dy * dy < rayon * rayon) return true;
        }
        return false;
    }

    /// <summary>
    /// R290 : le déplacement du porteur qui temporise en courant, ou rien si la règle ne s'applique pas (éteinte, gardien, plus lent que le trot, adversaire proche, ou pas de contrôle en cours qui relève de R282).
    /// Une course sans freinage (R8) vers un point à « conduite.distance » devant lui, dans le sens de sa vitesse, à l'allure qui donne « attente_course.trot ».
    /// </summary>
    private Deplacement? LAttenteEnCourse(PhotoDeLInstant photo, JoueurSurLeTerrain porteur, JoueurVu vu)
    {
        if (!Lot60.LAttenteEnCourseNeSArretePas || porteur.EstGardien) return null;
        double w = Maths.Racine(porteur.Vx * porteur.Vx + porteur.Vy * porteur.Vy);
        double maximale = VitesseMaximale(vu);
        // La marge de calcul de R8 : arrivé sur le trot, un cap qui n'est pas sur un axe laisse la vitesse un dernier chiffre sous le trot, et sans elle la règle lâcherait le porteur (mesuré : 34 % des attentes tombaient à moins de 1,8 m/s).
        if (!(w > 0.0 && w >= _attenteTrot * (1.0 - MargeDeCalcul) && maximale > 0.0)) return null;
        if (UnAdversaireDeChampAMoinsDe(photo, vu, _attenteProtection)) return null;
        double allure = _attenteTrot < maximale ? _attenteTrot / maximale : 1.0;
        return new Deplacement(vu.X + _conduiteDistance * porteur.Vx / w, vu.Y + _conduiteDistance * porteur.Vy / w, allure, "temporisation", SansFreinage: true);
    }

    /// <summary>R291 : vrai si le porteur qui conduit est « libre » : la règle est allumée et aucun adversaire de champ n'est à moins de « course_libre.rayon ». Le gardien ne conduit pas (R72) : il n'arrive jamais ici.</summary>
    private bool LePorteurConduitLibre(PhotoDeLInstant photo, JoueurVu vu) =>
        Lot60.LePorteurLibreCourtAVitesseReelle && !UnAdversaireDeChampAMoinsDe(photo, vu, _courseLibreRayon);

    /// <summary>La part de sa vitesse maximale du porteur qui conduit : celle de R61 (ou de R278), et, libre avec R291, au moins « course_ballon.part_vitesse ».</summary>
    private double PartVitesseDuPorteurQuiConduit(bool libre) => libre && _courseBallonPartVitesse > PartVitesseEnConduite ? _courseBallonPartVitesse : PartVitesseEnConduite;
}
