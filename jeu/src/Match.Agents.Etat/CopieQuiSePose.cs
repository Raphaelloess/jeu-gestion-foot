using Jeu.Noyau;

namespace Jeu.Match.Agents.Etat;

/// <summary>
/// R115, retouche du tour 2 (2026-12-15, design-tactique), point (1) : « le temps d'accès compte l'élan du joueur ». Une
/// COPIE du joueur, prise dans l'état du pas (position ET vitesse), court vers un point fixe selon R8 puis R9, à l'allure 1,
/// AVEC le freinage de R8, et avec les vitesse et accélération maximales du joueur (R7). Aucune autre règle ne joue dans la
/// copie. R8 la pose exactement sur le point : on rend le pas de cette pose et la longueur du trajet (la somme des
/// déplacements, demi-tour compris).
///
/// POURQUOI ICI (module de l'état) : la Décision (R115) en a besoin, et elle n'a pas le droit d'appeler la Physique. Comme
/// DureeDeCourse, le calcul est rangé dans le module que les deux lisent.
///
/// ATTENTION, TROIS EXEMPLAIRES DE R8 : PhysiqueDuPas.DeplacerLeJoueur (la règle), CourseAuBallon.PasDeLaCopie (sa copie
/// rapide pour R57) et <see cref="Pas"/> ci-dessous (la même copie rapide, avec freinage seulement). Les opérations et leur
/// ordre sont ceux de DeplacerLeJoueur : le résultat est le même au dernier chiffre. Toute retouche de R8 se reporte ici ;
/// le test « R115, retouche (1) : la copie de la Décision est R8 au dernier chiffre » (TestsDeLaRetoucheDuVaEtVient)
/// échoue si elles divergent. Module de tech-moteur-physique : signalé à son agent.
/// </summary>
public static class CopieQuiSePose
{
    /// <summary>La durée d'un pas (R1) : la même constante que PhysiqueDuPas.DureeDuPas.</summary>
    public const double DureeDuPas = 0.1;

    /// <summary>La marge de calcul de R8 (un milliardième) : la même constante que PhysiqueDuPas.MargeDeCalcul. Pas un réglage.</summary>
    public const double MargeDeCalcul = 1e-9;

    /// <summary>
    /// Garde-fou de calcul : vers un point fixe, R8 pose toujours la copie (S01, « départ lancé » de calculs/course.py) ;
    /// au-delà de ce nombre de pas (10 minutes de course), on rend « jamais ». Le même que le programme
    /// (designation_cadrage.py, « limite »). Pas un réglage.
    /// </summary>
    public const long PasMax = 6000;

    /// <summary>Les limites de la copie (R7, R8), lues une fois : vitesse et accélération maximales, baisse par pas, arrêt net, part de démarrage, et la plus grande vitesse qu'elle peut avoir.</summary>
    public readonly struct Limites
    {
        public readonly double VitesseMax, AccelerationMax, Baisse, ArretNet, PartDemarrage, PlusVite;

        public Limites(double vitesseMax, double accelerationMax, double partFreinage, double vitesseArretNet, double partDemarrage, double vitesseDeDepart)
        {
            VitesseMax = vitesseMax;
            AccelerationMax = accelerationMax;
            Baisse = accelerationMax * partFreinage * DureeDuPas;
            ArretNet = Baisse > vitesseArretNet ? Baisse : vitesseArretNet;
            PartDemarrage = partDemarrage;
            PlusVite = vitesseDeDepart > vitesseMax ? vitesseDeDepart : vitesseMax;
        }

        /// <summary>
        /// La plus grande distance que la copie peut couvrir en « pas » pas : sa vitesse ne dépasse jamais le plus grand de sa
        /// vitesse de départ et de sa vitesse maximale (R8 la mène vers une vitesse voulue au plus égale au plafond, R9 ne fait
        /// que raccourcir le pas). Avec la marge de calcul : un raccourci exact, qui ne change aucun résultat.
        /// </summary>
        public double Portee(long pas) => PlusVite * DureeDuPas * pas * (1.0 + MargeDeCalcul);
    }

    /// <summary>
    /// La copie part de (x ; y) à la vitesse (vx ; vy) vers le point fixe (cx ; cy). Rend le pas où R8 la pose sur le point
    /// (0 si elle y est déjà, à l'arrêt) et la longueur de son trajet jusque-là ; rien si elle n'y est pas posée au pas
    /// « pasMax » (« jamais »). Le raccourci exact : dès que le point est trop loin pour être atteint dans les pas qui
    /// restent, même au plus vite, c'est « jamais » (même réponse qu'en jouant les pas).
    /// </summary>
    public static (long Pas, double Longueur)? PoseSur(in Limites l, double x, double y, double vx, double vy, double cx, double cy,
        double demiLongueurDuTerrain, double demiLargeurDuTerrain, long pasMax)
    {
        if (x == cx && y == cy && vx == 0.0 && vy == 0.0) return (0, 0.0);
        if (pasMax > PasMax) pasMax = PasMax;
        double longueur = 0.0;
        for (long n = 1; n <= pasMax; n++)
        {
            double x0 = x, y0 = y;
            Pas(l, demiLongueurDuTerrain, demiLargeurDuTerrain, ref x, ref y, ref vx, ref vy, cx, cy);
            double dx = x - x0, dy = y - y0;
            longueur += Maths.Racine(dx * dx + dy * dy);
            if (x == cx && y == cy) return (n, longueur);
            double reste = Maths.Racine((cx - x) * (cx - x) + (cy - y) * (cy - y));
            if (reste > l.Portee(pasMax - n)) return null;
        }
        return null;
    }

    /// <summary>
    /// Un pas de la copie, avec le freinage de R8 : exactement ce que PhysiqueDuPas.DeplacerLeJoueur calcule pour un
    /// déplacement d'allure 1 avec freinage, sans partie de vitesse ni sortie de terrain permise (R9), sur quatre nombres.
    /// Mêmes opérations, même ordre que CourseAuBallon.PasDeLaCopie (sansFreinage faux).
    /// </summary>
    public static void Pas(in Limites l, double demiLongueurDuTerrain, double demiLargeurDuTerrain,
        ref double x, ref double y, ref double vx, ref double vy, double cibleX, double cibleY)
    {
        double w = Maths.Racine(vx * vx + vy * vy);
        double voulue = 0.0, voulueX = 0.0, voulueY = 0.0;
        bool arrive = false;
        double dx = cibleX - x, dy = cibleY - y;
        double distance = Maths.Racine(dx * dx + dy * dy);
        if (distance > 0.0)
        {
            (voulue, arrive) = VitesseDApproche(distance, l.Baisse, l.ArretNet, l.VitesseMax);
            voulueX = voulue * dx / distance;
            voulueY = voulue * dy / distance;
        }

        double ecartX = voulueX - vx, ecartY = voulueY - vy;
        double ecart = Maths.Racine(ecartX * ecartX + ecartY * ecartY);
        double limite = 0.0;
        bool atteinte;
        if (w <= l.ArretNet * (1.0 + MargeDeCalcul) && voulue <= w)
        {
            atteinte = true;
        }
        else
        {
            if (ecartX * vx + ecartY * vy < 0.0)
            {
                limite = l.Baisse;
            }
            else
            {
                double part = 1.0;
                if (l.VitesseMax > 0.0) part = w / l.VitesseMax < 1.0 ? w / l.VitesseMax : 1.0;
                limite = l.AccelerationMax * (1.0 + l.PartDemarrage * (1.0 - 2.0 * part)) * DureeDuPas;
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
        double demiLongueur = demiLongueurDuTerrain > Maths.Absolu(x) ? demiLongueurDuTerrain : Maths.Absolu(x);
        double demiLargeur = demiLargeurDuTerrain > Maths.Absolu(y) ? demiLargeurDuTerrain : Maths.Absolu(y);
        double xBorne = Maths.Borner(nx, -demiLongueur, demiLongueur), yBorne = Maths.Borner(ny, -demiLargeur, demiLargeur);
        if (xBorne != nx) vx = (xBorne - x) / DureeDuPas;
        if (yBorne != ny) vy = (yBorne - y) / DureeDuPas;
        x = xBorne;
        y = yBorne;
    }

    /// <summary>R8, « vitesse d'approche » : la même que PhysiqueDuPas.VitesseDApproche, même ordre de calcul.</summary>
    public static (double Vitesse, bool Arrive) VitesseDApproche(double distance, double baisse, double arretNet, double plafond)
    {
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
}
