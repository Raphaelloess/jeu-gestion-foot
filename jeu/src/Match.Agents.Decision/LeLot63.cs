using Jeu.Match.Agents.Etat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// Lot 63, R297 « chaque attaquant du coup franc a son marqueur » (2027-01-02), ÉTEINTE PAR DÉFAUT (<see cref="InterrupteursDuLot63"/>) : éteinte, le moteur redonne ses empreintes d'avant, au bit près. Aucun tirage,
/// aucun réglage nouveau : elle emploie le marquage de R205 (1 m, côté but : <see cref="MarquageCoteBut"/>) et les 9,15 m de la loi 13.
///
/// LE CONSTAT (jeu/LISEZMOI.md, « Le lot 63 » ; programme specs/moteur-de-match/calculs/coups_francs_et_buts_directs_lot_63.py ; graines 1 à 16 de K15, qualite/balayage/2026-12-23/lot-63-*). Jugement de Raphaël (2/1),
/// graine 1, pas 26081 (le but du n° 6 de A sur coup franc) : « tout va bien, sauf le marquage : sûrement trop de joueurs dans le mur, et il ne peut pas y avoir d'attaquants seuls dans la surface ». Mesuré sur K15 :
/// (1) le mur n'est pas trop grand : 3,19 hommes en moyenne sur 88 coups francs de faute à 35 m ou moins (3,86 à moins de 20 m, 3,35 de 20 à 25 m, 2,67 de 25 à 30 m, 2,57 de 30 à 35 m), jamais plus de 5 (2 cas) ; le réel : 3 à 5 (hypothèse : aucune source chiffrée dans le dépôt,
/// point L63-2) ; (2) les attaquants sont seuls : quand le coup franc à 45 m ou moins est joué, 1,82 des 2,98 attaquants de la surface n'ont aucun défenseur de champ à 3 m ou moins, et 70 coups francs sur 117 (59,8 %) ont
/// au moins un attaquant seul ; à la frappe (tir, centre ou tête), 51 sur 66 (77,3 %). Cause dans le code : R208 place le mur, R209 place cinq attaquants, mais le plan de coup franc ne dit rien des autres défenseurs, qui
/// gardent leur comportement d'avant la remise (« placement », « marquage » de zone) pendant que les attaquants se rangent : le plan du corner (R205) a, lui, ses quatre marqueurs.
///
/// R297. COMPORTEMENT : au coup franc dans la zone de danger, chaque attaquant qui se place dans la surface a un défenseur collé à lui, côté but ; les défenseurs qui font le mur n'en marquent pas. SOURCE : le marquage d'un
/// corner (R205) ; le nombre de marqueurs par attaquant (un) est celui de la consigne du CEO (« un défenseur par attaquant dans la surface ») : HYPOTHÈSE, point L63-3 (aucune source chiffrée). LOI : pour un coup franc
/// où le plan place les attaquants de R209 (à 45 m ou moins), après le mur (R208), les cinq attaquants de R209, rangés du plus proche de l'axe du but au plus écarté (|v| croissant, puis numéro), prennent chacun, dans
/// cet ordre, le défenseur de champ le plus vite rendu (méthode de R179) parmi ceux qui ne sont ni gardien ni dans le mur ; son rôle est celui du marquage de R205 (RoleMarquage : à chaque pas, à 1 m de l'homme, côté but,
/// allure 1, jusqu'au premier contact). Les adversaires restent à 9,15 m du ballon jusqu'à la frappe (loi 13) : un point de marquage à moins de 9,15 m du ballon est reporté, à chaque pas, sur le cercle de 9,15 m
/// autour du ballon, sur la droite qui va du ballon à ce point (<see cref="HorsDuRondDuBallon"/>) ; le marqueur garde son homme mais ne passe pas le cercle avant la frappe. Plus d'attaquants que de défenseurs libres :
/// les derniers rangés restent seuls. CORRECTION DU MÊME JOUR (diagnostic sur la graine 1, pas 25713, 42:51) : la première version écartait à la pose du plan les attaquants dont le point de marquage était à moins de 9,15 m du
/// ballon ; or R209 relit à chaque pas la ligne adverse et les attaquants se rangent plus loin du but que là où ils sont à la pose (les défenseurs reculent vers le mur) : presque tous étaient écartés et un seul marqueur se mettait en route (relevé dans le journal de la graine 1, pas 25713, 42:51, version d'avant la correction : quatre défenseurs immobiles à 13 m de leur homme). Le plan a maintenant cinq marqueurs, l'écartement à 9,15 m se fait à chaque pas sur la cible.
/// </summary>
public sealed partial class DecisionDesJoueurs
{
    /// <summary>Les interrupteurs du lot 63, tels que le moteur les règle. Éteints dans le jeu.</summary>
    public InterrupteursDuLot63 Lot63 { get; init; } = InterrupteursDuLot63.Eteints;

    /// <summary>R297 : un marqueur pour chaque attaquant que R209 a placé dans ce plan de coup franc ; les défenseurs du mur (R208) n'en sont pas.</summary>
    private void PlacerLesMarqueursDuCoupFranc(PhotoDeLInstant photo, RemiseVue r, int sens, List<PlaceVue> places)
    {
        string attaque = r.Equipe!, defense = attaque == "A" ? "B" : "A";
        // Les attaquants du plan, du plus proche de l'axe du but au plus écarté ; à égalité, le plus petit numéro.
        List<PlaceVue> appels = places.Where(p => p.Role == PlanDeRemise.RoleAppel && p.Equipe == attaque)
            .OrderBy(p => Maths.Absolu(V(sens, p.Y))).ThenBy(p => p.Numero).ToList();
        var points = new List<(double X, double Y)>();
        var hommes = new List<PlaceVue>();
        foreach (PlaceVue a in appels)
        {
            points.Add(CoteBut(sens, a.X, a.Y));
            hommes.Add(a);
        }
        List<JoueurVu> libres = photo.Joueurs.Where(j => j.Equipe == defense && !j.EstGardien && !places.Any(p => p.Equipe == defense && p.Numero == j.Numero)).ToList();
        List<JoueurVu> marqueurs = LesPlusViteRendus(libres, points);
        for (int k = 0; k < marqueurs.Count; k++)
            places.Add(new PlaceVue(defense, marqueurs[k].Numero, PlanDeRemise.RoleMarquage, points[k].X, points[k].Y, null, null, hommes[k].Numero));
    }

    /// <summary>
    /// R297, loi 13 : un point (x ; y) à moins de 9,15 m du ballon (bx ; by) est reporté sur le cercle de 9,15 m autour du ballon, sur la droite qui va du ballon à ce point ; à 9,15 m ou plus, il ne bouge pas.
    /// Point confondu avec le ballon : on le pousse dans le sens de l'attaque (« sens » : +1 vers x croissant, −1 sinon).
    /// </summary>
    public static (double X, double Y) HorsDuRondDuBallon(double bx, double by, double x, double y, int sens)
    {
        double d = Distance(bx, by, x, y);
        if (d >= LoisDuJeu.DistanceATenir) return (x, y);
        double ex = d > 1e-9 ? (x - bx) / d : sens, ey = d > 1e-9 ? (y - by) / d : 0.0;
        return (bx + LoisDuJeu.DistanceATenir * ex, by + LoisDuJeu.DistanceATenir * ey);
    }
}
