using Jeu.Noyau;

namespace Jeu.Match.Agents.Etat;

/// <summary>
/// R8 puis R9, LE PAS D'UN JOUEUR, et la géométrie de R155 (« le porteur ne traverse plus un défenseur ») : UN SEUL
/// EXEMPLAIRE de chacun des deux calculs, appelé par la Physique (PhysiqueDuPas.DeplacerLeJoueur, CorpsQuiBloque.cs) et par
/// la Décision (le duel prévu « comme le moteur », LeDuelPrevu.cs : reprise du 2026-12-21 du lot « valeur de la possession »,
/// point DP3 de specs/moteur-de-match/09-lot-valeur-de-la-possession.md).
///
/// POURQUOI ICI (module de l'état) : pour prévoir ce que le moteur fera, le porteur déroule dans sa tête les mêmes pas que
/// lui ; or la Décision n'a pas le droit d'appeler la Physique. Comme ChanceDuDuelAuSol (R83), le calcul est rangé dans le
/// module que les deux lisent. Rien n'a changé pour la Physique : les opérations et leur ordre sont ceux qu'elle faisait,
/// les empreintes de toutes les graines sont les mêmes au bit près.
///
/// LES AUTRES EXEMPLAIRES DE R8 (inchangés) : CourseAuBallon.PasDeLaCopie (copie rapide de R57) et CopieQuiSePose.Pas (R115),
/// tenus identiques à celui-ci par leurs tests (P14, « la copie de la Décision est R8 au dernier chiffre »). Toute retouche
/// de R8 se fait ICI, puis se reporte dans ces deux copies.
/// Aucun tirage, aucune valeur de réglage écrite ici : tout arrive par les paramètres.
/// </summary>
public static class PasDuJoueur
{
    /// <summary>La durée d'un pas (R1) : la même constante que PhysiqueDuPas.DureeDuPas.</summary>
    public const double DureeDuPas = 0.1;

    /// <summary>La marge de calcul de R8 et de R155 (un milliardième) : la même constante que PhysiqueDuPas.MargeDeCalcul. Pas un réglage.</summary>
    public const double MargeDeCalcul = 1e-9;

    /// <summary>
    /// R8, « vitesse d'approche » : la plus grande vitesse, au plus égale à « plafond », telle qu'en avançant à cette vitesse
    /// pendant ce pas, puis en freinant au plus fort (« baisse » de moins à chaque pas, et arrêt en un pas dès que la vitesse
    /// est à « arretNet » ou moins), le joueur s'arrête sans avoir parcouru plus que « distance ». Calculée en pas entiers,
    /// sans racine. « Arrive » : la vitesse vaut distance / durée du pas, le joueur atteint sa cible à ce pas.
    /// Même ordre de calcul que specs/moteur-de-match/calculs/course.py, « vitesse_d_approche ».
    /// </summary>
    public static (double Vitesse, bool Arrive) VitesseDApproche(double distance, double baisse, double arretNet, double plafond)
    {
        // Sans freinage possible (accélération nulle), il ne pourrait pas s'arrêter : il ne part pas.
        if (!(baisse > 0.0)) return (0.0, false);
        double besoin = distance / DureeDuPas;
        double bas = 0.0;
        for (int n = 0; ; n++)
        {
            double haut = arretNet + n * baisse;
            double candidat = (besoin + baisse * n * (n + 1) / 2.0) / (n + 1);
            if (candidat <= haut)
            {
                double v = candidat > bas ? candidat : bas;
                return v > plafond ? (plafond, false) : (v, n == 0);
            }
            if (haut >= plafond) return (plafond, false);
            bas = haut;
        }
    }

    /// <summary>
    /// R8 puis R9 pour un joueur, sur ses quatre nombres (place et vitesse), dans l'ordre de la règle :
    /// 1. ses limites (« vitesseMax » : sa vitesse maximale de R7, déjà multipliée par « conduite.part_vitesse » s'il conduit ;
    ///    « accelerationMax » ; ce qu'il peut perdre en un pas ; la vitesse sous laquelle il s'arrête en un pas) ;
    /// 2. sa vitesse voulue : vers la cible, de la grandeur de la « vitesse d'approche » (ou, « sansFreinage », le plus petit
    ///    du plafond et de distance / durée du pas) ; « vise » faux, ou allure nulle : il ne vise aucune vitesse ;
    /// 3. son changement de vitesse : arrêt net s'il est assez lent et ne veut pas aller plus vite ; sinon limité par le
    ///    freinage s'il ralentit ou tourne, par une accélération plus forte au démarrage et plus faible près de sa vitesse
    ///    maximale s'il accélère ;
    /// 4. sa position : posé exactement sur la cible s'il l'atteint à ce pas, sinon vitesse × durée du pas ;
    /// puis R9 : une position hors de la limite permise (« demiLongueurPermise », « demiLargeurPermise » : le terrain, plus
    /// la marge des abords pour celui qui va chercher un ballon mort) est ramenée sur cette limite, et sa vitesse dans ce
    /// sens devient ce qu'il a réellement parcouru ; un joueur déjà au-delà n'est pas ramené d'un coup, il ne peut plus s'éloigner.
    /// </summary>
    public static void Deplacer(double vitesseMax, double accelerationMax, double partFreinage, double vitesseArretNet, double partDemarrage,
        bool vise, double cibleX, double cibleY, double allure, bool sansFreinage, double demiLongueurPermise, double demiLargeurPermise,
        ref double x, ref double y, ref double vx, ref double vy) =>
        Deplacer(vitesseMax, accelerationMax, partFreinage, vitesseArretNet, partDemarrage, 1.0, vise, cibleX, cibleY, allure, sansFreinage,
            demiLongueurPermise, demiLargeurPermise, ref x, ref y, ref vx, ref vy);

    /// <summary>
    /// Lot 54 (R278, éteinte dans le jeu) : le même calcul, avec « partAcceleration » : la part de son accélération que le joueur garde quand il ACCÉLÈRE (étape 3, le cas « il accélère »). Le freinage et le
    /// virage, qui ne sont pas une accélération, ne changent pas. 1,0 : l'exemplaire d'avant, au dernier chiffre (un produit par 1,0 est exact). Le porteur qui conduit le ballon, avec R278, y passe
    /// « course_ballon.part_acceleration » ; tout autre joueur, 1,0.
    /// </summary>
    public static void Deplacer(double vitesseMax, double accelerationMax, double partFreinage, double vitesseArretNet, double partDemarrage, double partAcceleration,
        bool vise, double cibleX, double cibleY, double allure, bool sansFreinage, double demiLongueurPermise, double demiLargeurPermise,
        ref double x, ref double y, ref double vx, ref double vy)
    {
        // 1. Les limites.
        double baisse = accelerationMax * partFreinage * DureeDuPas;
        double arretNet = vitesseArretNet > baisse ? vitesseArretNet : baisse;
        double w = Maths.Racine(vx * vx + vy * vy);

        // 2. La vitesse voulue.
        double voulue = 0.0, voulueX = 0.0, voulueY = 0.0;
        bool arrive = false;
        if (vise && allure > 0.0)
        {
            double dx = cibleX - x, dy = cibleY - y;
            double distance = Maths.Racine(dx * dx + dy * dy);
            if (distance > 0.0)
            {
                double plafond = allure * vitesseMax;
                if (sansFreinage)
                {
                    // R8, « course sans freinage » (R57) : le plus petit du plafond et de distance / durée du pas ;
                    // « d'arrivée » dans le second cas. Le joueur arrive lancé.
                    double besoin = distance / DureeDuPas;
                    arrive = besoin <= plafond;
                    voulue = arrive ? besoin : plafond;
                }
                else
                {
                    (voulue, arrive) = VitesseDApproche(distance, baisse, arretNet, plafond);
                }
                voulueX = voulue * dx / distance;
                voulueY = voulue * dy / distance;
            }
        }

        // 3. Le changement de vitesse.
        double ecartX = voulueX - vx, ecartY = voulueY - vy;
        double ecart = Maths.Racine(ecartX * ecartX + ecartY * ecartY);
        double limite = 0.0;
        bool atteinte;
        if (w <= arretNet * (1.0 + MargeDeCalcul) && voulue <= w)
        {
            // Arrêt net : il s'arrête, ou finit son dernier pas, d'un coup.
            atteinte = true;
        }
        else
        {
            if (ecartX * vx + ecartY * vy < 0.0)
            {
                // Il ralentit ou il tourne : freinage.
                limite = baisse;
            }
            else
            {
                // Il accélère : plus fort à l'arrêt, moins fort près de sa vitesse maximale.
                double part = 1.0;
                if (vitesseMax > 0.0) part = w / vitesseMax < 1.0 ? w / vitesseMax : 1.0;
                limite = accelerationMax * (1.0 + partDemarrage * (1.0 - 2.0 * part)) * DureeDuPas * partAcceleration;
            }
            atteinte = ecart <= limite * (1.0 + MargeDeCalcul);
        }
        if (atteinte)
        {
            vx = voulueX;
            vy = voulueY;
        }
        else
        {
            vx += ecartX * limite / ecart;
            vy += ecartY * limite / ecart;
        }
        if (vx == 0.0 && vy == 0.0) return;

        // 4. La position. Arrivé à ce pas, il est POSÉ sur la cible : « position + vitesse × durée » en serait à un dernier
        // chiffre près, et il repartirait au pas suivant pour le rattraper.
        double nx, ny;
        if (atteinte && arrive)
        {
            nx = cibleX;
            ny = cibleY;
        }
        else
        {
            nx = x + vx * DureeDuPas;
            ny = y + vy * DureeDuPas;
        }
        // R9. Le joueur arrêté par une ligne n'a pas la vitesse qu'il visait : sa vitesse, dans ce sens, est ce qu'il a
        // réellement parcouru. Un joueur resté dehors n'est pas ramené d'un coup sur la ligne : il ne peut plus s'éloigner.
        double demiLongueur = demiLongueurPermise > Maths.Absolu(x) ? demiLongueurPermise : Maths.Absolu(x);
        double demiLargeur = demiLargeurPermise > Maths.Absolu(y) ? demiLargeurPermise : Maths.Absolu(y);
        double xBorne = Maths.Borner(nx, -demiLongueur, demiLongueur), yBorne = Maths.Borner(ny, -demiLargeur, demiLargeur);
        if (xBorne != nx) vx = (xBorne - x) / DureeDuPas;
        if (yBorne != ny) vy = (yBorne - y) / DureeDuPas;
        x = xBorne;
        y = yBorne;
    }

    /// <summary>
    /// R155, pour UN adversaire : le porteur va de S (sa place au début du pas) à F (sa place après R8), (dx ; dy) = F − S,
    /// de longueur « longueur » (plus grande que 0). L'adversaire est en A (sa place de fin de pas). Rend vrai, et « t », si
    /// cet adversaire arrête le porteur au point S + t × (F − S) : il est « devant » (l'angle entre S→A et S→F est d'au plus
    /// « dribble.angle_devant », lu par son cosinus « cosDevant » ; un adversaire posé sur S est devant), et le segment [S, F]
    /// passe à « rayon » (« corps.rayon ») ou moins de lui : t est la plus petite racine de |S + t (F − S) − A| = rayon,
    /// gardée si elle est entre 0 et 1. S'il était déjà à « rayon » ou moins en S, seul un déplacement qui l'en rapproche est
    /// annulé (t = 0) ; s'en écarter reste permis. Celui qui appelle garde le plus petit t (à égalité, le premier adversaire).
    /// </summary>
    public static bool CorpsQuiArrete(double sx, double sy, double fx, double fy, double dx, double dy, double longueur,
        double ax, double ay, double rayon, double cosDevant, out double t)
    {
        t = 0.0;
        double versX = ax - sx, versY = ay - sy;
        double na = Maths.Racine(versX * versX + versY * versY);
        // Devant : l'angle entre S→A et S→F est d'au plus « dribble.angle_devant ». Un adversaire posé sur S est devant.
        if (na > 0.0 && (versX * dx + versY * dy) / (na * longueur) < cosDevant - MargeDeCalcul) return false;
        if (na <= rayon)
        {
            // Déjà au contact : seul un déplacement qui rapproche est annulé.
            double finX = fx - ax, finY = fy - ay;
            return Maths.Racine(finX * finX + finY * finY) < na;
        }
        double qa = longueur * longueur;
        double qb = -2.0 * (versX * dx + versY * dy);
        double qc = na * na - rayon * rayon;
        double discriminant = qb * qb - 4.0 * qa * qc;
        if (discriminant < 0.0) return false;
        t = (-qb - Maths.Racine(discriminant)) / (2.0 * qa);
        return !(t < 0.0 || t > 1.0);
    }
}
