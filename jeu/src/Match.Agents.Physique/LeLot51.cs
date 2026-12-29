using Jeu.Match.Agents.Etat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Physique;

/// <summary>
/// Lot 51, R272 « le ballon repoussé est dévié par la main » et R273 « le choc d'un défenseur en course est une collision avec un corps qui bouge » (2026-12-29), ÉTEINTES PAR DÉFAUT
/// (<see cref="InterrupteursDuLot51"/>) : éteintes, le moteur redonne ses empreintes d'avant, au bit près.
///
/// LE CONSTAT (jeu/LISEZMOI.md, « Le lot 51 » ; qualite/balayage/2026-12-23/lot-51-*). Les corners du moteur (2,5 par équipe et par match, configuration F) sont à moitié du réel (4,98). Mesuré
/// sur les journaux des graines 1 à 8 : les contacts du gardien (arrêts) près de sa ligne donnent 0,88 corner par équipe et par match, 64 % des ballons repoussés finissent derrière la ligne
/// (14 sur 22), pour 13,2 % des contacts du gardien dans le réel (Wyscout ouvert 2017-18 : 844 sur 6 394 après un tir) ; le ballon repoussé était visé, par construction, vers le côté de la ligne de
/// but (R204, 5 ; R224, 3 : jamais vers le terrain). Et un défenseur qui recule vers son but à 2 m/s en médiane (15 des 25 tirs contrés, 16 des 38 contrôles ratés) dévie le ballon comme s'il était
/// immobile (R242).
///
/// R272. COMPORTEMENT. Un gardien qui repousse un tir ne vise pas un endroit : sa main renvoie le ballon comme une paroi inclinée, selon l'angle auquel elle le rencontre. Face au tir (le ballon dans les
/// bras, e = 0), le ballon revient vers le terrain ; au bout du plongeon (e = 1), la main est de côté et le ballon est dévié sur le côté, au-delà de la perpendiculaire (vers le poteau ou la ligne) si
/// l'inclinaison dépasse 45 degrés. LOI : la main est un plan de normale n, tournée de α = e × « arret.angle_main_max » degrés, du côté où le ballon passe, à partir de la direction opposée au tir ; la direction
/// du ballon repoussé est la réflexion du tir sur ce plan, u = v − 2 (v · n) n (la vitesse reste « arret.part_vitesse » × la vitesse du tir, R204). e est celui de R204 (0 près du corps, 1 au bout du bras). Une
/// direction qui irait vers la ligne de but en passant dans le cadre est visée au point du poteau comme avant (R204, 5 : le gardien ne marque jamais contre son camp). Aucun tirage. SOURCE : aucune
/// pour la loi ; la physique du rebond sur un plan est classique, et le réel donne seulement ce que le gardien fait de ses ballons (13,2 % des contacts du gardien près de sa ligne finissent en corner :
/// qualite/balayage/2026-12-23/lot-51-contacts-du-defenseur-wyscout.txt). « arret.angle_main_max » (60 degrés) est une HYPOTHÈSE (point L51-1), choisie parce que 2 × 60 = 120 degrés de déviation : au bout du
/// plongeon le ballon part en arrière du plan du but, comme un ballon détourné vers le poteau, et près du corps il revient devant.
///
/// R273. COMPORTEMENT. Un ballon qui touche un joueur en course ne rebondit pas comme sur un mur : le corps ajoute sa propre vitesse. Un défenseur qui recule vers son but et touche un ballon qu'il ne
/// contrôle pas (tir contré, passe ou centre mal contrôlé) l'envoie vers sa ligne de but, un défenseur qui avance l'en éloigne. LOI : collision avec un corps de vitesse w : la vitesse du ballon relativement
/// au corps est u = v − w ; si u · n &lt; 0 (n : du centre du corps vers le point de contact), u' = u − (1 + e) (u · n) n et v' = w + u' ; sinon v' = v. Le corps immobile (w = 0) redonne exactement la loi de R242.
/// La vitesse après ne dépasse jamais |v| + |w| (un corps ne frappe pas le ballon). Pour e, la valeur de R242 (« ballon_contre.restitution », 0,5 : SANS SOURCE, point L33-1). R273 s'applique aux contacts des
/// défenseurs de champ à « ProfondeurDeLaSurface » (16,5 m) ou moins de leur ligne de but : (1) le tir contré, quand R242 est allumée (R242 règle la loi du tir contré, R273 seulement la vitesse du corps) ;
/// (2) le contrôle raté d'une passe ou d'un centre de l'adversaire (R242 ne traitait que le centre, et avec un corps immobile). Aucun tirage de plus (le z du contrôle raté est tiré comme avant, il ne sert plus).
/// </summary>
public sealed partial class PhysiqueDuPas
{
    /// <summary>Les interrupteurs du lot 51, tels que le moteur les règle. Éteints dans le jeu.</summary>
    public InterrupteursDuLot51 Lot51 { get; init; } = InterrupteursDuLot51.Eteints;

    // R272 : la valeur de donnees/reglages/agents.json, demandée règle allumée ou non.
    private double _arretAngleMainMax;

    private void DemanderLeReglageDuLot51(LecteurDeReglages r)
    {
        _arretAngleMainMax = r.Demander("arret.angle_main_max");
        if (!(_arretAngleMainMax >= 0.0 && _arretAngleMainMax <= 90.0))
            throw MauvaisReglage("arret.angle_main_max", _arretAngleMainMax, "un angle de 0 à 90 degrés : l'inclinaison de la main du gardien au bout de son plongeon ; il renvoie le ballon sur son côté à 45 degrés et au-delà vers la ligne de but (R272)");
    }

    /// <summary>R272 : l'inclinaison de la main pour un arrêt à la place « e » (0 : dans les bras ; 1 : au bout du plongeon), en degrés.</summary>
    public double InclinaisonDeLaMain(double e) => e * _arretAngleMainMax;

    /// <summary>
    /// R272 : la direction du ballon repoussé, vecteur unité. (vx ; vy) : la vitesse horizontale du tir ; « cote » : +1 ou −1, le côté (signe de y) où le ballon est dévié ; « inclinaison » : α en degrés.
    /// n est la direction opposée au tir tournée de α vers « cote » ; le ballon repart en u = v − 2 (v · n) n, normalisé. α = 0 : le ballon revient d'où il vient ; α = 45 : il part à angle droit du tir ;
    /// α = 60 : il part à 120 degrés de la direction du retour (60 degrés de celle du tir). Un tir immobile ne donne aucune direction : (0 ; cote).
    /// </summary>
    public static (double X, double Y) DirectionDeLArretDevie(double vx, double vy, double cote, double inclinaison)
    {
        double norme = Maths.Racine(vx * vx + vy * vy);
        if (!(norme > 0.0)) return (0.0, cote);
        double n0x = -vx / norme, n0y = -vy / norme;
        // La tangente à n0 qui regarde du côté « cote » (si le tir va droit le long de y, le côté ne se lit pas sur y : celle de la rotation directe).
        double tx = -n0y, ty = n0x;
        if (ty * cote < 0.0) { tx = -tx; ty = -ty; }
        double a = inclinaison * Maths.Pi / 180.0;
        double c = Maths.Cosinus(a), s = Maths.Sinus(a);
        double nx = c * n0x + s * tx, ny = c * n0y + s * ty;
        double vn = (vx * nx + vy * ny) / norme;
        double ux = vx / norme - 2.0 * vn * nx, uy = vy / norme - 2.0 * vn * ny;
        double d = Maths.Racine(ux * ux + uy * uy);
        return d > 0.0 ? (ux / d, uy / d) : (0.0, cote);
    }

    /// <summary>
    /// R273 : la vitesse horizontale d'un ballon (vx ; vy) qui touche un corps de vitesse (wx ; wy), de normale (nx ; ny) (du corps vers le ballon, pas forcément de longueur 1), avec la restitution e :
    /// u = v − w ; si u · n &lt; 0, u' = u − (1 + e)(u · n) n et v' = w + u' ; sinon v inchangée. Le corps immobile redonne <see cref="VitesseApresLeCorps"/>. La vitesse après ne dépasse jamais |v| + |w|.
    /// Une normale nulle ne donne aucune direction : le ballon est renvoyé sur lui-même relativement au corps (u × −e).
    /// </summary>
    public static (double Vx, double Vy) VitesseApresUnCorpsEnMouvement(double vx, double vy, double wx, double wy, double nx, double ny, double e)
    {
        double ux = vx - wx, uy = vy - wy;
        double d = Maths.Racine(nx * nx + ny * ny);
        double rx, ry;
        if (!(d > 0.0)) { rx = -e * ux; ry = -e * uy; }
        else
        {
            nx /= d;
            ny /= d;
            double un = ux * nx + uy * ny;
            if (!(un < 0.0)) return (vx, vy);
            rx = ux - (1.0 + e) * un * nx;
            ry = uy - (1.0 + e) * un * ny;
        }
        double fx = wx + rx, fy = wy + ry;
        double plafond = Maths.Racine(vx * vx + vy * vy) + Maths.Racine(wx * wx + wy * wy);
        double v = Maths.Racine(fx * fx + fy * fy);
        if (v > plafond + 1e-9 && v > 0.0) { fx *= plafond / v; fy *= plafond / v; }
        return (fx, fy);
    }

    /// <summary>R273 : vrai si le joueur est un défenseur de champ à « ProfondeurDeLaSurface » ou moins de sa ligne de but, règle allumée.</summary>
    private bool CorpsEnMouvementDansSaSurface(EtatDuMatch etat, JoueurSurLeTerrain j) =>
        Lot51.CorpsEnMouvement && !j.EstGardien && U(etat, j.Equipe, j.X) <= ProfondeurDeLaSurface;
}
