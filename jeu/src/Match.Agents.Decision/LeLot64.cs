using Jeu.Match.Agents.Etat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// Lot 64, R298 « les attaquants du coup franc se tiennent derrière le cercle du mur » (2027-01-02), ÉTEINTE PAR DÉFAUT (<see cref="InterrupteursDuLot64"/>) : éteinte, le moteur redonne ses empreintes d'avant, au bit près.
/// Aucun tirage, aucun réglage nouveau : elle emploie les 9,15 m de la loi 13 (<see cref="LoisDuJeu.DistanceATenir"/>), le marquage de R205 (1 m côté but : <see cref="MarquageCoteBut"/>) et la surface de but (5,5 m) de R209.
///
/// LE CONSTAT (jeu/LISEZMOI.md, « Le lot 64 » ; programme specs/moteur-de-match/calculs/coups_francs_dispo_lot_64.py ; qualite/balayage/2026-12-23/lot-64-*). R209 range les cinq attaquants d'un coup franc à 45 m ou moins « à la hauteur
/// de la ligne défensive adverse », un mètre devant le dernier défenseur. Avec R297 (un marqueur par attaquant, côté but), le dernier défenseur est un marqueur que la loi 13 ramène sur le cercle de 9,15 m du ballon : les attaquants se
/// rangent donc sur le cercle du mur, avec lui, et la défense forme une ligne de 7 à 9 hommes. Le tireur, lui, a devant lui cinq attaquants à 8 m du ballon, entre le ballon et le mur : il leur passe le ballon (24 coups francs sur 25
/// du lot 63 à 30 m ou moins, une passe de 8 à 24 m ; aucun tir, aucun centre).
///
/// R298. COMPORTEMENT : au coup franc proche, les attaquants qui vont dans la surface se tiennent derrière le mur, côté but, et non entre le ballon et lui ou à côté de lui. SOURCE : la pratique du football (un mur à 9,15 m du ballon ;
/// les attaquants se placent dans la surface, derrière le mur, pour gêner le gardien et attaquer le centre) ; aucune source chiffrée de la profondeur (HYPOTHÈSE, point L64-1). LOI : le point de départ d'un attaquant du plan de R209
/// (même largeur v, profondeur d = la ligne défensive, relue à chaque pas) est ramené, s'il est à moins de 9,15 m + 1 m (la distance de marquage : son marqueur, un mètre côté but, restera hors du cercle de la loi 13) du ballon, au point
/// de même largeur v qui est à 9,15 m + 1 m du ballon, côté but (d = d_ballon − √(10,15² − (v − v_ballon)²)), sans aller en deçà de la surface de but (d = 5,5 m, le plancher de R209). Un point qui est déjà à 10,15 m ou plus du ballon,
/// ou dont la profondeur est déjà plus petite, ne bouge pas. Sans R209, rien. Sans R297, les défenseurs n'ont pas de marqueur : seule la place des attaquants change.
/// </summary>
public sealed partial class DecisionDesJoueurs
{
    /// <summary>Les interrupteurs du lot 64, tels que le moteur les règle. Éteints dans le jeu.</summary>
    public InterrupteursDuLot64 Lot64 { get; init; } = InterrupteursDuLot64.Eteints;

    /// <summary>
    /// R298 : la profondeur d (distance à la ligne de but adverse) de départ d'un attaquant du coup franc, de largeur v (repère de l'équipe qui attaque), le ballon étant à (bx ; by), quand la ligne défensive lui donne « profondeurDeLaLigne » :
    /// la plus petite (la plus proche du but) de cette ligne et de la profondeur où il est à 9,15 m + 1 m du ballon. Éteinte : la ligne telle quelle.
    /// </summary>
    private double ProfondeurDeDepartDeLAppel(int sens, double bx, double by, double v, double profondeurDeLaLigne)
    {
        if (!Lot64.LesAppelsDuCoupFrancSeTiennentDerriereLeCercleDuMur) return profondeurDeLaLigne;
        double d = DepartDerriereLeCercle(_longueur - U(sens, bx), V(sens, by), v);
        return d < profondeurDeLaLigne ? d : profondeurDeLaLigne;
    }

    /// <summary>
    /// R298, la loi seule : la profondeur, côté but, du point de largeur v qui est à 9,15 m + « marquage » du ballon posé à la profondeur « dBallon » et à la largeur « vBallon » ; le plancher est la surface de but (5,5 m) ;
    /// +∞ (aucune contrainte) si la largeur l'écarte de 10,15 m ou plus du ballon.
    /// </summary>
    public static double DepartDerriereLeCercle(double dBallon, double vBallon, double v)
    {
        double rayon = LoisDuJeu.DistanceATenir + MarquageCoteBut;
        double dv = v - vBallon;
        if (Maths.Absolu(dv) >= rayon) return double.PositiveInfinity;
        double d = dBallon - Maths.Racine(rayon * rayon - dv * dv);
        return d < LoisDuJeu.SurfaceDeBut ? LoisDuJeu.SurfaceDeBut : d;
    }
}
