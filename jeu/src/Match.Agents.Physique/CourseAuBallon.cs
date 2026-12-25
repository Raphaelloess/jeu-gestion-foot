using Jeu.Match.Agents.Etat;
using Jeu.Match.Contrat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Physique;

/// <summary>
/// Tâche 1.4a, R57 : la course au ballon libre. Calculée à chaque pas sur l'état du pas (la photo) :
/// la trajectoire prévue du ballon, pas par pas, avec le même calcul que le ballon joué ; le temps
/// d'accès de chaque joueur ; qui court, vers où. Toujours à l'allure 1. Aucun tirage.
/// Depuis la tâche 2.1e (variante du 2026-12-12, « même règle que le ballon long ») :
/// - Ballon au sol en mouvement : le point d'accès est le premier point de la trajectoire que le joueur
///   atteint à temps en « temps lancé » (R8 rejouée sur une copie de lui, sa vitesse du moment comprise).
///   Au pas où il prend ce point, il choisit une fois : il l'attend (freinage de R8, il se pose sur la
///   trajectoire) s'il peut y être au moins « chasse.marge_attente » avant le ballon, sinon il l'attaque
///   (sans freinage). S'il se voit en retard (déclencheur d), il cherche un nouveau point.
/// - Ballon en l'air (lobé, ou entre deux rebonds) : même choix, même estimation (tâche 2.1d, estimation
///   reprise en 2.1e) : attendre sinon il oscillerait autour du point, attaquer sinon il freinerait et
///   manquerait un ballon qu'il atteint juste.
/// - Ballon à l'arrêt, ou point d'arrêt d'une trajectoire : cible fixe, course avec freinage, pas de choix.
///   Vers le point où le ballon sort du terrain : sans freinage (le ballon mort arrête le jeu).
/// </summary>
public sealed partial class PhysiqueDuPas
{
    /// <summary>Garde-fou de calcul : aucune trajectoire prévue n'a plus de pas (un ballon à 25 m/s s'arrête en 167 pas). Pas une valeur de réglage.</summary>
    private const int PasPrevusMax = 10000;

    /// <summary>
    /// Le point d'accès gardé par un joueur pour une trajectoire au sol (repérée par le pas de sa frappe ou de sa
    /// déviation) : l'instant, en secondes, où il estimait y arriver avec la formule de R57 (il sert à choisir le
    /// joueur au plus petit temps d'accès). Le pas où le ballon doit l'atteindre (variante 2.1e, déclencheur d) est
    /// rangé dans l'état du joueur (JoueurSurLeTerrain.PasDuBallonAuPoint, modèle de données 5.1) ; les deux sont
    /// écrits et effacés ensemble (« GarderLePoint », « OublierLePoint »).
    /// Effacé dès que R57 ne l'envoie plus vers ce point : renvoyé, il en prend un nouveau (cas c).
    /// </summary>
    private (long Trajectoire, double X, double Y, double ArriveeDuJoueur)?[] _pointsDAcces = Array.Empty<(long, double, double, double)?>();

    private void GarderLePoint(EtatDuMatch etat, int i, double x, double y, double arriveeDuJoueur, long pasDuBallon, (double X, double Y) debut)
    {
        _pointsDAcces[i] = (_pasDeLaTrajectoire, x, y, arriveeDuJoueur);
        etat.Joueurs[i].PasDuBallonAuPoint = pasDuBallon;
        etat.Joueurs[i].DebutDuSegmentAuPoint = debut;
    }

    private void OublierLePoint(EtatDuMatch etat, int i)
    {
        _pointsDAcces[i] = null;
        etat.Joueurs[i].PasDuBallonAuPoint = null;
        etat.Joueurs[i].DebutDuSegmentAuPoint = null;
    }

    /// <summary>
    /// Variante 2.1e : le nombre de fois où le déclencheur « en retard » (d) a joué depuis le début du match.
    /// La spécification le garde comme filet et demande de le compter sur un lot ; il n'entre pas dans le journal.
    /// </summary>
    public long DeclenchementsEnRetard => Compteurs.Filet;

    /// <summary>
    /// Compteurs hors journal de la course au ballon (consigne du CTO, retouche de 2.1e) : les choix « attend » et
    /// « attaque » par motif, et les déclenchements du filet. Ils ne changent rien au match ni au journal.
    /// </summary>
    public CompteursDeLaCourseAuBallon Compteurs { get; } = new();

    /// <summary>
    /// Le vol du ballon en l'air pour lequel les choix « attend » ou « attaque » de l'état ont été faits : la
    /// trajectoire (pas de sa frappe ou de sa déviation) et le nombre de retombées. Quand il change (nouvelle
    /// trajectoire, ou rebond), chaque joueur prend un nouveau point d'accès et choisit de nouveau. On ne compare
    /// jamais des coordonnées : le point de chute recalculé change de dernier chiffre d'un pas à l'autre.
    /// </summary>
    private (long Trajectoire, int Retombees)? _volDesChoix;

    /// <summary>
    /// R57 : la durée de course sur la distance « metres », départ arrêté : racine(2x / a) si x ≤ m² / (2a),
    /// sinon m / a + (x − m² / (2a)) / m. Infinie pour un joueur qui ne peut pas accélérer. Le calcul est rangé
    /// dans Match.Agents.Etat (tâche 2.2a2) : la Décision le lit aussi (R75), sans le recopier.
    /// </summary>
    public static double DureeDeCourse(double metres, double accelerationMax, double vitesseMax) =>
        global::Jeu.Match.Agents.Etat.DureeDeCourse.DepartArrete(metres, accelerationMax, vitesseMax);

    /// <summary>
    /// R57, variante 2.1e (2026-12-12), pour un ballon au sol en mouvement comme pour un ballon en l'air : il attend
    /// si son temps lancé avec freinage (« pasEnAttente », rien s'il n'y arrive jamais) plus la marge
    /// « chasse.marge_attente » est au plus le temps du ballon, à un milliardième de seconde près (la marge de
    /// calcul de R8 : une égalité ne dépend pas du dernier chiffre) ; sinon il attaque.
    /// </summary>
    public static string ChoixDeCourse(int? pasEnAttente, double tempsDuBallon, double margeAttente) =>
        pasEnAttente is int n && n * DureeDuPas + margeAttente <= tempsDuBallon + MargeDeCalcul
            ? JoueurSurLeTerrain.Attend : JoueurSurLeTerrain.Attaque;

    /// <summary>
    /// R57, variante 2.1e retouchée le 2026-12-12 (« Le choix »), ballon au sol en mouvement, au pas du choix, k pas du
    /// ballon jusqu'au point : il attend si n_attente n'est pas « jamais » et si n_attente × 0,1 + marge ≤ k × 0,1 (à
    /// 10⁻⁹ près) ; sinon il attaque s'il est « là en attaque » ; sinon il attend (troisième cas : seule la course avec
    /// freinage le met là au pas k, sans avance). Un point n'est un point d'accès que si l'une des deux copies est là :
    /// le troisième cas suppose donc n_attente = k.
    /// </summary>
    public static string ChoixDeCourseAuSol(bool laEnAttaque, int? nAttente, long k, double margeAttente)
    {
        if (nAttente is int n && n * DureeDuPas + margeAttente <= k * DureeDuPas + MargeDeCalcul) return JoueurSurLeTerrain.Attend;
        return laEnAttaque ? JoueurSurLeTerrain.Attaque : JoueurSurLeTerrain.Attend;
    }

    /// <summary>
    /// R57, retouche du 2026-12-12 (« Le point d'accès ») : Q_k est un point d'accès si le joueur y est au pas k par l'une
    /// des deux courses : « là en attaque », ou n_attente pas « jamais ». Un point n'est plus rejeté parce que la copie en
    /// attaque tourne autour de lui (défaut 2) : la copie avec freinage, elle, s'y pose.
    /// </summary>
    public static bool EstUnPointDAcces(bool laEnAttaque, int? nAttente) => laEnAttaque || nAttente != null;

    /// <summary>Une copie du joueur, prise dans l'état du pas : la course rejouée par R57 ne touche jamais le vrai joueur.</summary>
    private static JoueurSurLeTerrain CopieDe(JoueurVu vu) => new()
    {
        Equipe = vu.Equipe, Numero = vu.Numero, Emplacement = vu.Emplacement, EstGardien = vu.EstGardien,
        Qualites = vu.Qualites, Ecarts = vu.Ecarts, X = vu.X, Y = vu.Y, Vx = vu.Vx, Vy = vu.Vy,
    };

    /// <summary>
    /// Ce qui ne change pas d'un pas à l'autre dans la course d'une copie (R8) : les limites du joueur, lues une fois dans ses
    /// attributs au lieu d'être relues à chaque pas rejoué (mesure du 2026-12-13, P14 : cette lecture pesait lourd).
    /// Mêmes opérations, dans le même ordre, que le début de DeplacerLeJoueur.
    /// </summary>
    private readonly struct LimitesDeCourse
    {
        public readonly double VitesseMax, AccelerationMax, Baisse, ArretNet;
        /// <summary>La plus grande vitesse que la copie peut avoir : le plus grand de sa vitesse de départ et de sa vitesse maximale.</summary>
        public readonly double PlusVite;
        /// <summary>Sa vitesse au départ de la course (celle de l'état du pas).</summary>
        public readonly double VitesseDeDepart;
        /// <summary>
        /// Ce que sa vitesse peut gagner en un pas, au plus : le plus grand de l'accélération la plus forte de R8 (à l'arrêt) et du
        /// freinage, avec la marge de calcul de R8. Un changement de vitesse de R8 ne dépasse jamais cette limite.
        /// HYPOTHÈSE : « deplacement.part_demarrage » est au moins 0 (contrôlé au chargement des réglages). Alors l'accélération
        /// d'un pas, qui vaut accélération × (1 + part_demarrage × (1 − 2 × part)) × durée avec part entre 0 et 1, est au plus
        /// accélération × (1 + part_demarrage) × durée (cas part = 0, à l'arrêt). Si cette valeur pouvait être négative, la
        /// limite serait fausse et le raccourci resserré écarterait des points à tort : le test P14 le surveille.
        /// </summary>
        public readonly double GainDeVitesseParPas;

        public LimitesDeCourse(double vitesseMax, double accelerationMax, double partFreinage, double vitesseArretNet, double partDemarrage, JoueurVu vu)
        {
            VitesseMax = vitesseMax;
            AccelerationMax = accelerationMax;
            Baisse = accelerationMax * partFreinage * DureeDuPas;
            ArretNet = Baisse > vitesseArretNet ? Baisse : vitesseArretNet;
            double depart = Maths.Racine(vu.Vx * vu.Vx + vu.Vy * vu.Vy);
            PlusVite = depart > vitesseMax ? depart : vitesseMax;
            VitesseDeDepart = depart;
            double accelerationDuPas = accelerationMax * (1.0 + partDemarrage) * DureeDuPas;
            GainDeVitesseParPas = (accelerationDuPas > Baisse ? accelerationDuPas : Baisse) * (1.0 + MargeDeCalcul);
        }

        /// <summary>
        /// La plus grande vitesse que la copie peut avoir après « pas » pas, sachant qu'elle ne gagne pas plus de
        /// GainDeVitesseParPas par pas et ne dépasse jamais PlusVite. Rend la vitesse du pas suivant.
        /// </summary>
        public double VitesseBorneAuPasSuivant(double vitesseBorne)
        {
            double suivante = vitesseBorne + GainDeVitesseParPas;
            return suivante < PlusVite ? suivante : PlusVite;
        }
    }

    private LimitesDeCourse LimitesDe(JoueurVu vu) =>
        new(VitesseMaximale(vu), AccelerationMaximale(vu), _partFreinage, _vitesseArretNet, _partDemarrage, vu);

    /// <summary>
    /// La plus grande distance qu'une copie peut couvrir en « pas » pas : sa vitesse ne dépasse jamais le plus grand de sa
    /// vitesse de départ et de sa vitesse maximale (R8 la mène vers une vitesse voulue au plus égale au plafond, R9 ne fait
    /// que raccourcir le pas). Sert de raccourci exact : au-delà, la réponse est connue sans jouer les pas.
    /// </summary>
    private static double PorteeDeLaCopie(in LimitesDeCourse limites, long pas) =>
        limites.PlusVite * DureeDuPas * pas * (1.0 + MargeDeCalcul);

    /// <summary>
    /// Un pas de la course d'une copie : exactement ce que DeplacerLeJoueur calcule pour un déplacement d'allure 1, sans
    /// partie de vitesse ni sortie de terrain permise, mais sur quatre nombres au lieu d'un joueur, avec des limites déjà
    /// lues. Les opérations et leur ordre sont ceux de DeplacerLeJoueur (R8 puis R9) : le résultat est le même au dernier
    /// chiffre. Toute retouche de l'une se reporte dans l'autre.
    /// </summary>
    private static void PasDeLaCopie(in LimitesDeCourse l, double partDemarrage, double demiLongueurDuTerrain, double demiLargeurDuTerrain,
        ref double x, ref double y, ref double vx, ref double vy, double cibleX, double cibleY, bool sansFreinage)
    {
        double w = Maths.Racine(vx * vx + vy * vy);
        double voulue = 0.0, voulueX = 0.0, voulueY = 0.0;
        bool arrive = false;
        double dx = cibleX - x, dy = cibleY - y;
        double distance = Maths.Racine(dx * dx + dy * dy);
        if (distance > 0.0)
        {
            double plafond = l.VitesseMax;
            if (sansFreinage)
            {
                double besoin = distance / DureeDuPas;
                arrive = besoin <= plafond;
                voulue = arrive ? besoin : plafond;
            }
            else
            {
                (voulue, arrive) = VitesseDApproche(distance, l.Baisse, l.ArretNet, plafond);
            }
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
                limite = l.AccelerationMax * (1.0 + partDemarrage * (1.0 - 2.0 * part)) * DureeDuPas;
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

    /// <summary>
    /// R57, retouche du 2026-12-12, « là en attaque » L(J, Q, k) : la copie du joueur court sans freinage vers Q (allure 1)
    /// pendant k pas ; vrai si, au pas k, elle a le contact de R58 avec le ballon, c'est-à-dire si sa position de fin de pas
    /// k est à « controle.rayon » ou moins du segment parcouru par le ballon pendant ce pas, de « debut » à Q. Le test est
    /// celui-là même du contact (PremierContact, ballon au sol). Faux si k &lt; 1.
    /// </summary>
    public bool LaEnAttaque(EtatDuMatch etat, JoueurVu vu, double qx, double qy, double debutX, double debutY, long k)
    {
        if (k < 1) return false;
        LimitesDeCourse limites = LimitesDe(vu);
        return LaEnAttaque(etat, vu, limites, PorteeDeLaCopie(limites, k), qx, qy, debutX, debutY, k);
    }

    private bool LaEnAttaque(EtatDuMatch etat, JoueurVu vu, in LimitesDeCourse limites, double portee, double qx, double qy, double debutX, double debutY, long k)
    {
        if (k < 1) return false;
        // Raccourci exact : trop loin du segment pour y arriver en k pas, même au plus vite.
        if (DistanceAuSegment(vu.X, vu.Y, debutX, debutY, qx, qy) - _controleRayon > portee) return false;
        var segment = new Troncon(debutX, debutY, qx, qy, 0.0, 0.0, DureeDuPas, false, 0.0);
        double x = vu.X, y = vu.Y, vx = vu.Vx, vy = vu.Vy;
        double demiLongueur = etat.Longueur / 2.0, demiLargeur = etat.Largeur / 2.0;
        for (long n = 1; n <= k; n++)
        {
            PasDeLaCopie(limites, _partDemarrage, demiLongueur, demiLargeur, ref x, ref y, ref vx, ref vy, qx, qy, sansFreinage: true);
            // Raccourci exact : trop loin du segment pour y être au pas k, même à la plus grande vitesse qu'elle puisse avoir
            // ensuite ; inutile de jouer les pas qui restent. Pas au dernier pas : là, c'est PremierContact qui tranche.
            if (n < k && DistanceAuSegment(x, y, debutX, debutY, qx, qy) - _controleRayon > PorteeDeLaCopie(limites, k - n)) return false;
        }
        return PremierContact(segment, x, y, _controleRayon, _hauteurPied) != null;
    }

    /// <summary>
    /// R57, retouche du 2026-12-12, n_attente(J, Q, k) : la copie du joueur court vers Q avec le freinage de R8 (allure 1)
    /// pendant k pas, sans s'arrêter à sa première entrée. Rend le plus petit n, de 0 à k, tel qu'elle est à
    /// « controle.rayon » ou moins de Q à chaque pas de n à k (le pas 0 est l'état du pas) ; rien (« jamais ») si elle
    /// n'y est pas au pas k. Un joueur dans le rayon mais emporté par son élan n'a donc plus n = 0 (défaut 1).
    /// </summary>
    public int? NAttente(EtatDuMatch etat, JoueurVu vu, double qx, double qy, long k)
    {
        if (k < 0) return null;
        LimitesDeCourse limites = LimitesDe(vu);
        return NAttente(etat, vu, limites, PorteeDeLaCopie(limites, k), qx, qy, k);
    }

    /// <summary>
    /// Le raccourci exact RESSERRÉ de la recherche du point d'accès (P14) : la distance que la copie peut couvrir au pas suivant,
    /// en tenant compte de ce qu'elle ne peut pas être à pleine vitesse dès le départ. On appelle cette fonction une fois par
    /// pas k = 1, 2, 3… en lui repassant les deux nombres qu'elle met à jour ; elle rend la portée du pas k. Toujours au plus
    /// égale à PorteeDeLaCopie : elle écarte plus de points, jamais à tort (le test P14 le vérifie contre la lecture lente).
    /// </summary>
    private static double PorteeResserree(in LimitesDeCourse limites, ref double vitesseBornee, ref double porteeBornee)
    {
        vitesseBornee = limites.VitesseBorneAuPasSuivant(vitesseBornee);
        porteeBornee += vitesseBornee * DureeDuPas;
        return porteeBornee * (1.0 + MargeDeCalcul);
    }

    /// <summary>TEST SEULEMENT : les portées resserrées des pas 1 à kMax, celles que la recherche du point d'accès emploie.</summary>
    public double[] PorteesResserreesPourUnTest(JoueurVu vu, int kMax)
    {
        LimitesDeCourse limites = LimitesDe(vu);
        double vitesseBornee = limites.VitesseDeDepart, porteeBornee = 0.0;
        var portees = new double[kMax];
        for (int k = 1; k <= kMax; k++) portees[k - 1] = PorteeResserree(limites, ref vitesseBornee, ref porteeBornee);
        return portees;
    }

    /// <summary>TEST SEULEMENT : « n_attente » avec le raccourci resserré au pas k, comme la recherche du point d'accès.</summary>
    public int? NAttenteResserreePourUnTest(EtatDuMatch etat, JoueurVu vu, double qx, double qy, int k)
    {
        double portee = PorteesResserreesPourUnTest(vu, k)[k - 1];
        return NAttente(etat, vu, LimitesDe(vu), portee, qx, qy, k);
    }

    /// <summary>TEST SEULEMENT : « là en attaque » avec le raccourci resserré au pas k, comme la recherche du point d'accès.</summary>
    public bool LaEnAttaqueResserreePourUnTest(EtatDuMatch etat, JoueurVu vu, double qx, double qy, double debutX, double debutY, int k)
    {
        double portee = PorteesResserreesPourUnTest(vu, k)[k - 1];
        return LaEnAttaque(etat, vu, LimitesDe(vu), portee, qx, qy, debutX, debutY, k);
    }

    /// <summary>
    /// TEST SEULEMENT : la distance, depuis le départ, de la copie jouée par la lecture lente (DeplacerLeJoueur à chaque pas),
    /// aux pas 1 à k. Sert à vérifier qu'aucune portée du raccourci n'est dépassée par la vraie course.
    /// </summary>
    public double[] DistancesParcouruesDeReference(EtatDuMatch etat, JoueurVu vu, double qx, double qy, int k, bool sansFreinage)
    {
        JoueurSurLeTerrain copie = CopieDe(vu);
        var course = new Deplacement(qx, qy, 1.0, null, SansFreinage: sansFreinage);
        var distances = new double[k];
        for (int n = 1; n <= k; n++)
        {
            DeplacerLeJoueur(etat, copie, vu, course);
            distances[n - 1] = Distance(vu.X, vu.Y, copie.X, copie.Y);
        }
        return distances;
    }

    private int? NAttente(EtatDuMatch etat, JoueurVu vu, in LimitesDeCourse limites, double portee, double qx, double qy, long k)
    {
        if (k < 0) return null;
        if (Distance(vu.X, vu.Y, qx, qy) - _controleRayon > portee) return null;
        // « dernierDehors » : le dernier pas où la copie est hors du rayon (−1 : jamais).
        long dernierDehors = Distance(vu.X, vu.Y, qx, qy) <= _controleRayon ? -1 : 0;
        double x = vu.X, y = vu.Y, vx = vu.Vx, vy = vu.Vy;
        double demiLongueur = etat.Longueur / 2.0, demiLargeur = etat.Largeur / 2.0;
        for (long n = 1; n <= k; n++)
        {
            PasDeLaCopie(limites, _partDemarrage, demiLongueur, demiLargeur, ref x, ref y, ref vx, ref vy, qx, qy, sansFreinage: false);
            double distanceAQ = Distance(x, y, qx, qy);
            if (distanceAQ > _controleRayon) dernierDehors = n;
            // Raccourci exact : trop loin de Q pour y être au pas k, même à la plus grande vitesse qu'elle puisse avoir
            // ensuite, c'est « jamais » ; inutile de jouer les pas qui restent.
            if (distanceAQ - _controleRayon > PorteeDeLaCopie(limites, k - n)) return null;
        }
        return dernierDehors == k ? null : (int)(dernierDehors + 1);
    }

    /// <summary>
    /// La LECTURE LENTE de « n_attente », telle qu'elle était avant la mesure du 2026-12-13 (P14) : la copie est un vrai joueur, chaque
    /// pas passe par DeplacerLeJoueur, aucun raccourci. TEST SEULEMENT : elle n'est plus employée par le moteur ; elle ne sert qu'à un test, qui
    /// prouve que NAttente (plus rapide) rend exactement le même résultat.
    /// </summary>
    public int? NAttenteDeReference(EtatDuMatch etat, JoueurVu vu, double qx, double qy, long k)
    {
        if (k < 0) return null;
        long dernierDehors = Distance(vu.X, vu.Y, qx, qy) <= _controleRayon ? -1 : 0;
        JoueurSurLeTerrain copie = CopieDe(vu);
        var course = new Deplacement(qx, qy, 1.0, null, SansFreinage: false);
        for (long n = 1; n <= k; n++)
        {
            DeplacerLeJoueur(etat, copie, vu, course);
            if (Distance(copie.X, copie.Y, qx, qy) > _controleRayon) dernierDehors = n;
        }
        return dernierDehors == k ? null : (int)(dernierDehors + 1);
    }

    /// <summary>TEST SEULEMENT : la lecture lente de « là en attaque » ; voir NAttenteDeReference. Même rôle, même usage.</summary>
    public bool LaEnAttaqueDeReference(EtatDuMatch etat, JoueurVu vu, double qx, double qy, double debutX, double debutY, long k)
    {
        if (k < 1) return false;
        var segment = new Troncon(debutX, debutY, qx, qy, 0.0, 0.0, DureeDuPas, false, 0.0);
        JoueurSurLeTerrain copie = CopieDe(vu);
        var course = new Deplacement(qx, qy, 1.0, null, SansFreinage: true);
        for (long n = 1; n <= k; n++) DeplacerLeJoueur(etat, copie, vu, course);
        return PremierContact(segment, copie.X, copie.Y, _controleRayon, _hauteurPied) != null;
    }

    /// <summary>La distance du point (px ; py) au segment de (ax ; ay) à (bx ; by) ; au point a si le segment est réduit à un point.</summary>
    private static double DistanceAuSegment(double px, double py, double ax, double ay, double bx, double by)
    {
        double dx = bx - ax, dy = by - ay, l2 = dx * dx + dy * dy;
        if (l2 == 0.0) return Distance(px, py, ax, ay);
        double t = ((px - ax) * dx + (py - ay) * dy) / l2;
        t = t < 0.0 ? 0.0 : t > 1.0 ? 1.0 : t;
        return Distance(px, py, ax + t * dx, ay + t * dy);
    }

    /// <summary>
    /// R57, variante 2.1e, première version : le « temps lancé », en pas (première entrée dans le rayon). Depuis la
    /// retouche du 2026-12-12, le moteur ne s'en sert plus (recherche du point, choix et filet passent par LaEnAttaque et
    /// NAttente) ; elle reste pour l'exemple 3 de la spécification (départ arrêté, ligne droite), testé par [1, 2].
    /// Le « temps lancé », en pas. On rejoue R8 puis R9, pas par pas, sur une COPIE du joueur
    /// prise dans l'état du pas (position et vitesse), cible fixe (x ; y), allure 1, avec ou sans le freinage de R8.
    /// Aucune autre règle ne joue dans la copie (ni contact, ni autre joueur). Rend le nombre de pas au bout
    /// duquel la copie est à « controle.rayon » ou moins du point : 0 s'il y est déjà ; rien (« jamais ») s'il
    /// n'y est pas après « limite » pas. Aucune formule continue (leçon du 2026-12-10).
    /// </summary>
    public int? PasLance(EtatDuMatch etat, JoueurVu vu, double x, double y, bool avecFreinage, long limite)
    {
        double d0 = Distance(vu.X, vu.Y, x, y);
        if (d0 <= _controleRayon) return 0;
        if (limite < 1) return null;
        // Raccourci exact : la vitesse de la copie ne dépasse jamais le plus grand de sa vitesse de départ et de sa
        // vitesse maximale (R8 la mène toujours vers une vitesse voulue au plus égale au plafond, R9 ne fait que
        // raccourcir le pas). S'il ne peut pas couvrir la distance en « limite » pas même ainsi, c'est « jamais » :
        // le résultat est le même qu'en jouant les pas, le calcul est seulement plus court.
        double plusVite = PlusGrand(Maths.Racine(vu.Vx * vu.Vx + vu.Vy * vu.Vy), VitesseMaximale(vu));
        if (d0 - _controleRayon > plusVite * DureeDuPas * limite * (1.0 + MargeDeCalcul)) return null;
        JoueurSurLeTerrain copie = CopieDe(vu);
        var course = new Deplacement(x, y, 1.0, null, SansFreinage: !avecFreinage);
        for (int n = 1; n <= limite; n++)
        {
            DeplacerLeJoueur(etat, copie, vu, course);
            if (Distance(copie.X, copie.Y, x, y) <= _controleRayon) return n;
        }
        return null;
    }

    /// <summary>
    /// R57. Remplace le déplacement des joueurs que la règle envoie vers le ballon, parmi ceux qui décident.
    /// Un joueur ne change de cible qu'une fois sa réaction écoulée depuis la frappe ou la déviation ; tant
    /// qu'elle ne l'est pas, ce qu'il en reste compte dans son temps d'accès.
    /// Rend, par rang, les joueurs envoyés à ce pas vers un point d'accès avec un choix de course (ballon en l'air,
    /// ou ballon au sol en mouvement) : ils gardent leur choix ; et si l'un d'eux court vers un ballon en l'air.
    /// </summary>
    private (bool[] AvecChoix, bool EnLAir) CourirAuBallon(EtatDuMatch etat, PhotoDeLInstant photo, IReadOnlyList<Intention> intentions, Deplacement?[] deplacements,
        BallonDispute? disputeAvant = null)
    {
        int n = photo.Joueurs.Count;
        var avecChoix = new bool[n];
        Vol ballon = VolDe(photo.Ballon, etat.Ballon.Retombees);
        long pasEcoules = PasEcoulesDepuis(etat.Pas, _pasDeLaTrajectoire);
        var candidat = new bool[n];
        var reaction = new double[n];
        for (int i = 0; i < n; i++)
        {
            candidat[i] = Decide(intentions[i]) && deplacements[i] != null;
            if (candidat[i])
                reaction[i] = ResteDeReaction(photo.Joueurs[i], pasEcoules);
        }
        // La formule de R57 (départ arrêté) : elle reste l'estimation qui choisit le joueur au plus petit temps
        // d'accès (ballon libre, ballon lobé) et celle de « chasse.marge_lobee » (variante 2.1e, « ce qui ne change pas »).
        double Acces(int i, double x, double y)
        {
            JoueurVu j = photo.Joueurs[i];
            return reaction[i] + DureeDeCourse(PlusGrand(0.0, Distance(j.X, j.Y, x, y) - _controleRayon), AccelerationMaximale(j), VitesseMaximale(j));
        }
        // « sansFreinage » n'a pas de valeur par défaut exprès : chaque cas de R57 dit lequel des deux il est.
        bool Envoyer(int i, double x, double y, string motif, bool sansFreinage)
        {
            if (reaction[i] > 0.0) return false;
            deplacements[i] = new Deplacement(x, y, 1.0, motif, SansFreinage: sansFreinage);
            return true;
        }
        // Vers un point d'accès, avec le choix gardé : attaquer, sans freinage ; attendre, avec le freinage de R8.
        void EnvoyerAvecChoix(int i, double x, double y, string motif)
        {
            if (Envoyer(i, x, y, motif, sansFreinage: etat.Joueurs[i].ChoixDeCourseAuBallon == JoueurSurLeTerrain.Attaque))
                avecChoix[i] = true;
        }
        // Le joueur de champ d'une équipe au plus petit temps d'accès (à égalité, le plus petit numéro : l'ordre des rangs).
        (int Rang, double Temps, double X, double Y) Meilleur(string equipe, Func<int, (double Temps, double X, double Y)> acces)
        {
            (int, double, double, double) meilleur = (-1, double.PositiveInfinity, 0.0, 0.0);
            for (int i = 0; i < n; i++)
            {
                JoueurVu j = photo.Joueurs[i];
                if (!candidat[i] || j.EstGardien || j.Equipe != equipe) continue;
                (double temps, double x, double y) = acces(i);
                if (temps < meilleur.Item2) meilleur = (i, temps, x, y);
            }
            return meilleur;
        }

        int rangDuVise = _frappe?.Vise == null ? -1 : RangDe(etat, _frappe.Vise);
        // R57, « Le receveur visé n'attend pas » (tâche 2.2h) : le partenaire visé sait que la passe est pour lui, il
        // vient au ballon sans attendre de l'avoir vu partir. Sa réaction ne compte pas pour cette passe : il peut
        // changer de cible dès le pas qui suit la frappe. « Cette passe » : tant que la frappe est en cours (au premier
        // contact elle est close et il n'y a plus de visé) ; tous les autres, partenaires compris, gardent leur réaction.
        // R58 l'exemptait déjà (jamais surpris), R59 aussi (manque de préparation nul).
        if (rangDuVise >= 0 && !ViseAttendALAncienne) reaction[rangDuVise] = 0.0;
        // R105, « anticipation juste » (tâche 2.2i), à côté du visé : le défenseur parti avant la frappe vers cette passe
        // n'a aucune réaction à attendre pour elle ; il peut changer de cible dès le pas qui suit la frappe. Recherche du
        // point d'accès, filtre « avant le receveur », « au plus k », attendre ou attaquer : R57 sans retouche.
        void SansReactionSIlAnticipeJuste(MarqueDAnticipation? m)
        {
            if (m == null || !AnticipeJuste(etat, m.Joueur)) return;
            int rang = RangDe(etat, m.Joueur);
            if (candidat[rang]) reaction[rang] = 0.0;
        }
        if (_frappe != null)
        {
            SansReactionSIlAnticipeJuste(etat.AnticipationDeA);
            SansReactionSIlAnticipeJuste(etat.AnticipationDeB);
        }
        // R221 (lot 20, éteinte dans le jeu), à côté du visé et de celui qui a anticipé juste : le défenseur qui dispute la
        // réception part dès la frappe ; pour cette passe, il n'a aucune réaction à attendre. −1 : règle éteinte ou personne.
        int rangDuDisputeur = RangDuDisputeur(etat, photo, intentions, candidat);
        if (rangDuDisputeur >= 0) reaction[rangDuDisputeur] = 0.0;
        string? reference = _frappe?.Passeur.Equipe ?? _dernierToucheur?.Equipe ?? photo.Possession;

        if (ballon.ALArret)
        {
            // Ballon libre à l'arrêt : dans chaque équipe, le joueur de champ au plus petit temps d'accès y court.
            // Variante 2.1e : c'est une cible fixe, il y court avec le freinage de R8 et se pose dessus ; pas de choix.
            foreach (string equipe in new[] { Evenement.EquipeA, Evenement.EquipeB })
            {
                var m = Meilleur(equipe, i => (Acces(i, ballon.X, ballon.Y), ballon.X, ballon.Y));
                if (m.Rang >= 0) Envoyer(m.Rang, ballon.X, ballon.Y, "ballon_libre", sansFreinage: false);
            }
            return (avecChoix, false);
        }

        if (ballon.EnLAir)
        {
            // Ballon lobé, ou entre deux rebonds : le point d'accès est sa prochaine retombée, ou le point où il sort.
            // Dès la dernière retombée le ballon roule (« EnLAir » est faux) : on passe aux cas du ballon au sol, plus bas.
            double vol = (ballon.Vz + Maths.Racine(ballon.Vz * ballon.Vz + 2.0 * _gravite * PlusGrand(ballon.Hauteur, 0.0))) / _gravite;
            double chuteX = ballon.X + ballon.Vx * vol, chuteY = ballon.Y + ballon.Vy * vol;
            if (ChercherLaSortie(etat.Longueur, etat.Largeur, ballon.X, ballon.Y, chuteX, chuteY) is (_, double sx, double sy, double part))
            {
                chuteX = sx;
                chuteY = sy;
                vol *= part;
            }
            // « Le même point d'accès » : ni nouvelle trajectoire ni rebond depuis le pas d'avant. Un joueur qui
            // n'était pas envoyé au pas d'avant n'a plus de choix (effacé par « OublierLesChoixDeCourse ») : il choisit.
            (long, int) cle = (_pasDeLaTrajectoire, etat.Ballon.Retombees);
            bool memeVol = _volDesChoix == cle;
            _volDesChoix = cle;
            // Le choix, une seule fois (tâche 2.1d) avec l'estimation de la variante 2.1e : son temps lancé avec
            // freinage vers le point, plus la marge, contre le vol restant. La copie n'a pas besoin de courir plus
            // de pas que le vol n'en compte (les pas entiers du vol, plus un pour l'égalité à 10⁻⁹ près) : au-delà, il
            // attaquerait de toute façon. Le vol est positif : la conversion en entier est l'arrondi par défaut.
            long pasDuVol = (long)(vol / DureeDuPas) + 1;
            if (_pointDuChoixEnLAir.Length != n) _pointDuChoixEnLAir = new (double, double)?[n];
            // Vers le point (x ; y) que le ballon atteint dans « tempsDuBallon » secondes (« pasDuBallon » pas entiers du vol au
            // plus) : le point de chute, ou, tâche 2.4, le point de tête (R108). « choixAuPoint » : le choix déjà fait ne vaut que
            // s'il a été fait pour ce point (R108 : le point de tête remplace le point de chute dans le même vol).
            void EnvoyerVers(int i, string motif, double x, double y, double tempsDuBallon, long pasDuBallon, bool choixAuPoint)
            {
                if (reaction[i] > 0.0) return;
                JoueurSurLeTerrain joueur = etat.Joueurs[i];
                // Un ballon en l'air n'a pas de « pas du ballon au point » (il sert au sol, déclencheur d).
                OublierLePoint(etat, i);
                // Retouche du 2026-12-12 : n_attente est jouée jusqu'au pas N du vol (« à controle.rayon du point à
                // chaque pas de n à N »), et non plus arrêtée à la première entrée.
                if (!memeVol || joueur.ChoixDeCourseAuBallon == null || (choixAuPoint && _pointDuChoixEnLAir[i] != (x, y)))
                {
                    joueur.ChoixDeCourseAuBallon = ChoixDeCourse(NAttente(etat, photo.Joueurs[i], x, y, pasDuBallon), tempsDuBallon, _margeAttente);
                    Compteurs.Noter(motif, enLAir: true, joueur.ChoixDeCourseAuBallon, troisiemeCas: false);
                    _pointDuChoixEnLAir[i] = (x, y);
                }
                EnvoyerAvecChoix(i, x, y, motif);
            }
            void EnvoyerEnLAir(int i, string motif) => EnvoyerVers(i, motif, chuteX, chuteY, vol, pasDuVol, choixAuPoint: false);

            // R57 telle qu'elle est écrite : qui elle envoie (point de chute), sans encore faire courir personne.
            string motifDeA, motifDeB;
            int choixDeA, choixDeB;
            if (reference == null)
            {
                choixDeA = Meilleur(Evenement.EquipeA, i => (Acces(i, chuteX, chuteY), chuteX, chuteY)).Rang;
                choixDeB = Meilleur(Evenement.EquipeB, i => (Acces(i, chuteX, chuteY), chuteX, chuteY)).Rang;
                motifDeA = motifDeB = "ballon_libre";
            }
            else
            {
                int partenaire = rangDuVise >= 0
                    ? (candidat[rangDuVise] ? rangDuVise : -1)
                    : Meilleur(reference, i => (Acces(i, chuteX, chuteY), chuteX, chuteY)).Rang;
                var adversaire = Meilleur(Autre(reference), i => (Acces(i, chuteX, chuteY), chuteX, chuteY));
                int choixAdverse = adversaire.Rang >= 0 && adversaire.Temps <= vol + _margeLobee ? adversaire.Rang : -1;
                // R221, 3 (lot 20, éteinte dans le jeu) : si R57 n'envoie personne de l'équipe qui défend, le disputeur y va.
                if (choixAdverse < 0 && rangDuDisputeur >= 0) choixAdverse = rangDuDisputeur;
                bool aEnPossession = reference == Evenement.EquipeA;
                choixDeA = aEnPossession ? partenaire : choixAdverse;
                choixDeB = aEnPossession ? choixAdverse : partenaire;
                motifDeA = aEnPossession ? "reception" : "interception";
                motifDeB = aEnPossession ? "interception" : "reception";
            }

            // R108 (tâche 2.4) : « ballon disputé » quand R57 telle qu'elle est écrite envoie un joueur de chaque équipe. Écrit
            // dans l'état à chaque pas où il l'est (R109 le lit à l'opération 6 ; R112, dans la Décision, au pas suivant).
            if (choixDeA >= 0 && choixDeB >= 0)
            {
                BallonDispute dispute = ChoisirPourLeBallonDispute(etat, photo, ballon, disputeAvant, candidat, reaction, rangDuVise,
                    choixDeA, choixDeB, chuteX, chuteY, Acces);
                etat.BallonDispute = dispute;
                if (PointDeTete)
                {
                    // Chacun vers son point d'accès : le point de tête s'il en a un, sinon le point de chute (motifs de R57).
                    foreach ((EnvoyeAuBallonDispute e, string motif) in new[] { (dispute.DeA, motifDeA), (dispute.DeB, motifDeB) }
                        .OrderBy(x => reference == null || x.Item2 != "reception" ? 1 : 0))
                    {
                        int i = RangDe(etat, e.Joueur);
                        if (e.PasDuBallon is long pasDuBallon)
                            EnvoyerVers(i, motif, e.X, e.Y, (pasDuBallon - photo.Pas) * DureeDuPas, pasDuBallon - photo.Pas, choixAuPoint: true);
                        else
                            EnvoyerEnLAir(i, motif);
                        if (motif == "interception" && avecChoix[i]) NoterLInterception(n, i);
                    }
                    return (avecChoix, true);
                }
            }

            // R57 sans retouche (ballon non disputé, ou R108 éteinte) : les mêmes envois, dans le même ordre, qu'avant la tâche 2.4.
            if (reference == null)
            {
                if (choixDeA >= 0) EnvoyerEnLAir(choixDeA, "ballon_libre");
                if (choixDeB >= 0) EnvoyerEnLAir(choixDeB, "ballon_libre");
                return (avecChoix, true);
            }
            int rangPartenaire = reference == Evenement.EquipeA ? choixDeA : choixDeB;
            int rangAdversaire = reference == Evenement.EquipeA ? choixDeB : choixDeA;
            if (rangPartenaire >= 0) EnvoyerEnLAir(rangPartenaire, "reception");
            if (rangAdversaire >= 0)
            {
                EnvoyerEnLAir(rangAdversaire, "interception");
                // Il court vers cette trajectoire : s'il retombe et roule, il « court déjà » pour le classement au sol.
                if (avecChoix[rangAdversaire]) NoterLInterception(n, rangAdversaire);
            }
            return (avecChoix, true);
        }

        // Ballon au sol en mouvement : la trajectoire prévue, pas par pas, jusqu'à l'arrêt ou la sortie.
        // points[k − 1] est le point où le ballon est k pas après l'état du pas.
        List<(double X, double Y)> points = PointsPrevusAuSol(etat, ballon, out bool versLaSortie);
        if (points.Count == 0) return (avecChoix, false);
        (double X, double Y) dernier = points[points.Count - 1];
        // Sans point d'accès, il court vers le point d'arrêt (cible fixe : avec freinage, variante 2.1e) ou vers le
        // point de sortie (sans freinage, comme avant : le ballon mort arrête le jeu).
        bool sansFreinageVersLaFin = versLaSortie;
        double maintenant = etat.Pas * DureeDuPas;

        // Le point d'accès (variante 2.1e, retouchée le 2026-12-12) : le premier point Q_k de la trajectoire (k ≥ 1) où le
        // joueur est là au pas k : « là en attaque » (sa copie sans freinage a le contact de R58 au pas k), ou n_attente pas
        // « jamais » (sa copie avec freinage est dans le rayon de Q_k au pas k). Le ballon y est à la fin du pas
        // « photo.Pas + k » : c'est le pas retenu dans l'état du joueur (S22 : choix au pas 2 sur la photo du pas 1, k = 8,
        // ballon au point au pas 9). Comparaison en pas entiers ; la réaction ne s'y ajoute pas.
        // Une fois trouvé, sa réaction écoulée, le joueur GARDE ce point tant que la trajectoire ne change pas (a) et que le
        // ballon n'y est pas passé (b). Il le quitte aussi s'il se voit en retard (d) : à chaque pas, on rejoue SA course
        // choisie sur les r pas qui restent au ballon (attente : n_attente(r) ; attaque : là en attaque au pas r, avec le
        // segment retenu au pas du choix) ; si elle ne l'y met plus, il en cherche un nouveau au même pas.
        // Calculé une fois par joueur et par pas (il note le point gardé et compte les déclenchements).
        var dejaCherche = new bool[n];
        var trouve = new PointAuSol?[n];
        PointAuSol? PointDAcces(int i)
        {
            if (dejaCherche[i]) return trouve[i];
            dejaCherche[i] = true;
            JoueurVu vu = photo.Joueurs[i];
            JoueurSurLeTerrain joueur = etat.Joueurs[i];
            // Ses limites de course, lues une fois pour tous les pas rejoués plus bas.
            LimitesDeCourse limites = LimitesDe(vu);
            if (_pointsDAcces[i] is { } garde && garde.Trajectoire == _pasDeLaTrajectoire
                && joueur.PasDuBallonAuPoint is long pasDuBallon && photo.Pas <= pasDuBallon
                && joueur.DebutDuSegmentAuPoint is (double debutX, double debutY))
            {
                // r : les pas qui restent au ballon depuis l'état du pas (la photo porte le numéro du dernier pas joué).
                long r = pasDuBallon - photo.Pas;
                bool encoreLa = r < 1 || (joueur.ChoixDeCourseAuBallon == JoueurSurLeTerrain.Attaque
                    ? LaEnAttaque(etat, vu, limites, PorteeDeLaCopie(limites, r), garde.X, garde.Y, debutX, debutY, r)
                    : NAttente(etat, vu, limites, PorteeDeLaCopie(limites, r), garde.X, garde.Y, r) != null);
                if (encoreLa)
                    return trouve[i] = new PointAuSol(PlusGrand(0.0, garde.ArriveeDuJoueur - maintenant), garde.X, garde.Y, r, false, null, null);
                Compteurs.Filet++;
            }
            OublierLePoint(etat, i);
            // Le raccourci exact, resserré (mesure du 2026-12-13, P14) : la distance que la copie peut couvrir en k pas, en tenant
            // compte de ce qu'elle ne peut pas être à pleine vitesse dès le départ (elle gagne au plus « GainDeVitesseParPas » par
            // pas). Toujours au plus égale à la portée à vitesse constante : le raccourci écarte plus de points, jamais à tort.
            double vitesseBornee = limites.VitesseDeDepart, porteeBornee = 0.0;
            for (int k = 1; k <= points.Count; k++)
            {
                double portee = PorteeResserree(limites, ref vitesseBornee, ref porteeBornee);
                (double x, double y) = points[k - 1];
                (double X, double Y) debut = k == 1 ? (ballon.X, ballon.Y) : points[k - 2];
                bool la = LaEnAttaque(etat, vu, limites, portee, x, y, debut.X, debut.Y, k);
                int? attente = NAttente(etat, vu, limites, portee, x, y, k);
                if (!EstUnPointDAcces(la, attente)) continue;
                double acces = Acces(i, x, y);
                if (reaction[i] <= 0.0) GarderLePoint(etat, i, x, y, maintenant + acces, photo.Pas + k, debut);
                return trouve[i] = new PointAuSol(acces, x, y, k, true, la, attente);
            }
            return trouve[i] = null;
        }
        // Vers son point d'accès au sol : le choix, au pas où il prend ce point (ou s'il n'en a pas encore).
        void EnvoyerAuPoint(int i, PointAuSol p, string motif)
        {
            if (reaction[i] > 0.0) return;
            JoueurSurLeTerrain joueur = etat.Joueurs[i];
            if (p.Nouveau || joueur.ChoixDeCourseAuBallon == null)
            {
                // Un point gardé sans choix ne se voit pas dans le moteur (le choix et le point s'effacent ensemble) :
                // les deux copies sont alors jouées sur les pas qui restent, avec le segment retenu.
                bool la = p.LaEnAttaque ?? (joueur.DebutDuSegmentAuPoint is (double dx, double dy) && LaEnAttaque(etat, photo.Joueurs[i], p.X, p.Y, dx, dy, p.K));
                int? attente = p.Nouveau ? p.NAttente : NAttente(etat, photo.Joueurs[i], p.X, p.Y, p.K);
                joueur.ChoixDeCourseAuBallon = ChoixDeCourseAuSol(la, attente, p.K, _margeAttente);
                bool troisieme = joueur.ChoixDeCourseAuBallon == JoueurSurLeTerrain.Attend && !(attente is int na && na * DureeDuPas + _margeAttente <= p.K * DureeDuPas + MargeDeCalcul);
                Compteurs.Noter(motif, enLAir: false, joueur.ChoixDeCourseAuBallon, troisieme);
            }
            EnvoyerAvecChoix(i, p.X, p.Y, motif);
        }

        if (rangDuVise >= 0)
        {
            // Passe vers un partenaire : il court à son point d'accès, sinon au point d'arrêt ou de sortie ;
            // tout adversaire de champ qui a un point d'accès y court.
            if (candidat[rangDuVise])
            {
                if (PointDAcces(rangDuVise) is PointAuSol p) EnvoyerAuPoint(rangDuVise, p, "reception");
                else Envoyer(rangDuVise, dernier.X, dernier.Y, "reception", sansFreinage: sansFreinageVersLaFin);
            }
            // Tâche 2.2, étape 3 (R57, « Au plus k adversaires », point 42) : parmi les adversaires de champ qui décident, dont
            // la réaction est écoulée et qui ont un point d'accès AVANT le contact prévu du visé, seuls les k premiers que le
            // ballon atteint y courent. Les autres gardent la cible de leur Décision (leur marquage, leur place dans le bloc) :
            // « un joueur attaque le ballon, les autres tiennent leur place ».
            foreach (int i in LesAdversairesEnvoyes(photo, candidat, reaction, rangDuVise, ballon, points, PointDAcces))
                EnvoyerAuPoint(i, PointDAcces(i)!.Value, "interception");
            // R221, 3 (lot 20, éteinte dans le jeu) : le disputeur que « au plus k » n'a pas envoyé y va quand même : à son
            // point d'interception si le ballon y passe avant le point du visé ; sinon au point de réception (celui du visé),
            // sans freinage (il attaque le ballon) ; visé sans point : au point d'arrêt ou de sortie, comme lui.
            if (rangDuDisputeur >= 0 && !avecChoix[rangDuDisputeur])
            {
                PointAuSol? duVise = candidat[rangDuVise] ? PointDAcces(rangDuVise) : null;
                if (PointDAcces(rangDuDisputeur) is PointAuSol sien && (duVise is not PointAuSol avant || sien.K < avant.K))
                {
                    EnvoyerAuPoint(rangDuDisputeur, sien, "interception");
                    NoterLInterception(n, rangDuDisputeur);
                }
                else if (duVise is PointAuSol reception) Envoyer(rangDuDisputeur, reception.X, reception.Y, "interception", sansFreinage: true);
                else Envoyer(rangDuDisputeur, dernier.X, dernier.Y, "interception", sansFreinage: sansFreinageVersLaFin);
            }
            return (avecChoix, false);
        }
        // En mouvement sans partenaire visé : dans chaque équipe, le joueur de champ au plus petit temps d'accès y court.
        foreach (string equipe in new[] { Evenement.EquipeA, Evenement.EquipeB })
        {
            var m = Meilleur(equipe, i => PointDAcces(i) is PointAuSol p ? (p.Temps, p.X, p.Y) : (Acces(i, dernier.X, dernier.Y), dernier.X, dernier.Y));
            if (m.Rang < 0) continue;
            if (PointDAcces(m.Rang) is PointAuSol p) EnvoyerAuPoint(m.Rang, p, "ballon_libre");
            else Envoyer(m.Rang, dernier.X, dernier.Y, "ballon_libre", sansFreinage: sansFreinageVersLaFin);
        }
        return (avecChoix, false);
    }

    /// <summary>
    /// Tâche 2.4 (R108) : le point vers lequel le choix « attend » ou « attaque » d'un joueur a été fait, ballon en l'air (le
    /// point de chute, ou son point de tête). Il ne sert qu'à refaire le choix quand un joueur passe, dans le même vol, du
    /// point de chute à son point de tête ; R57 sans R108 ne le lit pas. Effacé avec le choix.
    /// </summary>
    private (double X, double Y)?[] _pointDuChoixEnLAir = Array.Empty<(double, double)?>();

    /// <summary>
    /// R108 (tâche 2.4, texte du tour 5), au pas où le ballon est disputé : le joueur envoyé par chaque équipe et son point
    /// d'accès. « choixDeA », « choixDeB » : les joueurs que R57 telle qu'elle est écrite enverrait (point de chute).
    /// - R108 éteinte : ces deux joueurs, vers le point de chute.
    /// - Premier pas où ce vol est disputé : le partenaire visé reste envoyé, avec son point de tête s'il en a un. Pour tout
    ///   autre joueur à choisir, parmi les joueurs de champ de l'équipe que R57 peut envoyer (« candidat »), celui dont le point
    ///   de tête est le plus tôt sur la trajectoire ; à égalité, le plus petit temps d'accès à ce point ; puis le plus petit
    ///   numéro. Personne n'a de point de tête : le joueur de R57, vers le point de chute. Chacun part de sa position de l'état
    ///   du pas, avec la réaction qui lui reste (« acces », la formule de R57).
    /// - Pas suivants du même vol (même trajectoire, aucune retombée) : un envoyé qui a un point de tête le GARDE, avec son
    ///   point, tant qu'il peut encore être envoyé et que le ballon n'est pas passé par ce point (le pas où il y arrive n'est
    ///   pas dépassé ; lecture de la Technique, la spécification ne dit pas ce qui suit ce pas). Sinon, l'équipe suit R57,
    ///   vers le point de chute : les points de tête ne sont pris qu'une fois par vol (« le point de tête est pris une fois »).
    /// Chantier 5 (éteint dans le jeu ; ContactsEtDuels.cs) :
    /// - R170 : le point de tête d'un joueur se cherche sous SA hauteur de tête (PlafondDeTete), non sous
    ///   « ballon.hauteur_tete » : le grand a son point plus tôt sur la trajectoire.
    /// - R171, « on dispute le premier contact », au premier pas du vol disputé seulement, une fois les deux envoyés
    ///   choisis : le premier contact est le point de tête que le ballon atteint le plus tôt (pas K_c, t_c = K_c × 0,1 s
    ///   depuis la photo ; le seul point de tête s'il n'y en a qu'un). L'AUTRE envoyé, partenaire visé compris, prend ce
    ///   point si son temps d'accès (formule de R57) est au plus t_c + « duel_aerien.rayon » / sa vitesse maximale, à un
    ///   milliardième près : son entrée devient (lui, ce point, point de tête, pas du ballon = photo + K_c). Sinon il
    ///   garde le point de R108. Aucun point de tête, ou le même pas pour les deux : rien ne change. Aux pas suivants, la
    ///   règle « un envoyé qui a un point de tête le garde » s'applique à ce point ; il attend ou attaque par R57
    ///   (EnvoyerVers) : arrivé après le ballon, il attaque. R171 ne change ni qui est envoyé, ni le rayon, ni R85.
    /// </summary>
    private BallonDispute ChoisirPourLeBallonDispute(EtatDuMatch etat, PhotoDeLInstant photo, Vol ballon, BallonDispute? avant,
        bool[] candidat, double[] reaction, int rangDuVise, int choixDeA, int choixDeB, double chuteX, double chuteY,
        Func<int, double, double, double> acces)
    {
        long trajectoire = _pasDeLaTrajectoire;
        int retombees = etat.Ballon.Retombees;
        bool memeVol = avant != null && avant.Trajectoire == trajectoire && avant.Retombees == retombees;
        List<PointPrevu>? volPrevu = null;

        EnvoyeAuBallonDispute Choisir(string equipe, int choixDeR57)
        {
            var auPointDeChute = new EnvoyeAuBallonDispute(etat.Joueurs[choixDeR57], chuteX, chuteY, false, null);
            if (!PointDeTete) return auPointDeChute;
            if (memeVol)
            {
                EnvoyeAuBallonDispute garde = avant!.De(equipe);
                return garde.PasDuBallon is long pasDuBallon && candidat[RangDe(etat, garde.Joueur)] && photo.Pas < pasDuBallon ? garde : auPointDeChute;
            }
            volPrevu ??= VolPrevu(etat, ballon);
            if (choixDeR57 == rangDuVise)
                return PointDeTeteDe(volPrevu, (x, y) => acces(choixDeR57, x, y), PlafondDeTete(photo.Joueurs[choixDeR57])) is PointPrevu q
                    ? new EnvoyeAuBallonDispute(etat.Joueurs[choixDeR57], q.X, q.Y, true, photo.Pas + q.K)
                    : auPointDeChute;
            int meilleur = -1;
            PointPrevu meilleurPoint = default;
            double meilleurAcces = double.PositiveInfinity;
            // Les joueurs sont rangés par numéros croissants : à égalité de pas et de temps d'accès, le premier vu garde la place.
            for (int i = 0; i < photo.Joueurs.Count; i++)
            {
                JoueurVu j = photo.Joueurs[i];
                if (!candidat[i] || j.EstGardien || j.Equipe != equipe) continue;
                int rang = i;
                if (PointDeTeteDe(volPrevu, (x, y) => acces(rang, x, y), PlafondDeTete(j)) is not PointPrevu q) continue;
                double a = acces(i, q.X, q.Y);
                if (meilleur < 0 || q.K < meilleurPoint.K || (q.K == meilleurPoint.K && a < meilleurAcces))
                {
                    meilleur = i;
                    meilleurPoint = q;
                    meilleurAcces = a;
                }
            }
            return meilleur < 0 ? auPointDeChute
                : new EnvoyeAuBallonDispute(etat.Joueurs[meilleur], meilleurPoint.X, meilleurPoint.Y, true, photo.Pas + meilleurPoint.K);
        }

        EnvoyeAuBallonDispute deA = Choisir(Evenement.EquipeA, choixDeA), deB = Choisir(Evenement.EquipeB, choixDeB);
        if (!memeVol)
        {
            // Chantier 5, compteur (b), hors journal : un vol disputé de plus, compté à son premier pas.
            CompteursDesContactsEtDuels.VolsDisputes++;
            // R171 (éteinte dans le jeu) : l'envoyé qui arriverait après l'autre va disputer le premier contact.
            if (PointDeTete && ContactsEtDuels.PremierContactDispute) (deA, deB) = DisputerLePremierContact(etat, photo, deA, deB, acces);
        }
        return new BallonDispute(trajectoire, retombees, memeVol ? avant!.Depuis : etat.Pas, deA, deB);
    }

    /// <summary>
    /// La trajectoire (pas de sa frappe ou de sa déviation) pour laquelle chaque joueur a été envoyé au pas d'avant vers une
    /// passe avec le motif « interception » ; rien sinon. Sert au critère 2 du classement : « celui qui court déjà ».
    /// </summary>
    private long?[] _interceptionDe = Array.Empty<long?>();

    /// <summary>
    /// R57, « Au plus k adversaires » (2026-12-12, point 42), avec le filtre « avant le receveur ». Rend, dans l'ordre du
    /// classement, les rangs des adversaires envoyés à ce pas vers la passe au sol (au plus « chasse.k_interception »).
    /// - Candidats : les adversaires de champ du passeur qui décident, réaction écoulée, avec un point d'accès (gardé ou trouvé
    ///   à ce pas), et dont le point a une abscisse sur la trajectoire strictement inférieure à celle du point du visé. Si le
    ///   visé n'a pas de point (passe trop forte, visé dans sa réaction, ou qui ne décide pas), pas de filtre.
    /// - Classement : le pas où le ballon atteint leur point (le plus tôt d'abord) ; à égalité, celui qui court déjà vers cette
    ///   trajectoire ; puis la distance au point dans l'état du pas ; puis le plus petit numéro.
    /// L'abscisse est comptée depuis la position du ballon dans l'état du pas : elle diffère de celle comptée depuis le départ
    /// de la trajectoire d'une même longueur pour tous les points, la comparaison est donc la même.
    /// </summary>
    private List<int> LesAdversairesEnvoyes(PhotoDeLInstant photo, bool[] candidat, double[] reaction, int rangDuVise, Vol ballon,
        List<(double X, double Y)> points, Func<int, PointAuSol?> pointDAcces)
    {
        int n = photo.Joueurs.Count;
        if (_interceptionDe.Length != n) _interceptionDe = new long?[n];
        // abscisse[k] : le chemin du ballon, de sa position dans l'état du pas au point qu'il atteint k pas plus tard.
        var abscisse = new double[points.Count + 1];
        for (int k = 1; k <= points.Count; k++)
        {
            (double X, double Y) avant = k == 1 ? (ballon.X, ballon.Y) : points[k - 2];
            abscisse[k] = abscisse[k - 1] + Distance(avant.X, avant.Y, points[k - 1].X, points[k - 1].Y);
        }
        double Abscisse(long k) => abscisse[k < 0 ? 0 : k > points.Count ? points.Count : k];

        double? limite = null;
        if (FiltreAvantLeReceveur && rangDuVise >= 0 && candidat[rangDuVise] && reaction[rangDuVise] <= 0.0 && pointDAcces(rangDuVise) is PointAuSol duVise)
            limite = Abscisse(duVise.K);

        string adverse = Autre(_frappe!.Passeur.Equipe);
        var candidats = new List<(int Rang, long Pas, bool CourtDeja, double Distance, int Numero)>();
        for (int i = 0; i < n; i++)
        {
            JoueurVu j = photo.Joueurs[i];
            if (!candidat[i] || j.EstGardien || j.Equipe != adverse || reaction[i] > 0.0) continue;
            if (pointDAcces(i) is not PointAuSol p) continue;
            if (!FiltrePasse(Abscisse(p.K), limite)) continue;
            candidats.Add((i, photo.Pas + p.K, _interceptionDe[i] == _pasDeLaTrajectoire, Distance(j.X, j.Y, p.X, p.Y), j.Numero));
        }
        candidats.Sort((a, b) => ComparerLesCandidats((a.Pas, a.CourtDeja, a.Distance, a.Numero), (b.Pas, b.CourtDeja, b.Distance, b.Numero)));
        var envoyes = new List<int>();
        for (int c = 0; c < candidats.Count && c < _kInterception; c++) envoyes.Add(candidats[c].Rang);
        for (int i = 0; i < n; i++) _interceptionDe[i] = null;
        foreach (int i in envoyes) NoterLInterception(n, i);
        return envoyes;
    }

    private void NoterLInterception(int n, int rang)
    {
        if (_interceptionDe.Length != n) _interceptionDe = new long?[n];
        _interceptionDe[rang] = _pasDeLaTrajectoire;
    }

    /// <summary>
    /// Le filtre « avant le receveur » : vrai si le point d'abscisse « abscisse » est strictement avant le contact prévu du visé
    /// (« limite ») ; toujours vrai sans limite (le visé n'a pas de point d'accès, ou le filtre est éteint). Un point à la même
    /// abscisse que celui du visé est écarté : le visé y touche le premier (R58).
    /// </summary>
    public static bool FiltrePasse(double abscisse, double? limite) => limite is not double l || abscisse < l;

    /// <summary>
    /// Le classement de R57, « Au plus k adversaires » : le pas absolu où le ballon atteint le point, le plus petit d'abord ;
    /// à égalité, celui qui court déjà passe devant ; puis la plus petite distance au point ; puis le plus petit numéro.
    /// Un coureur n'est donc remplacé que par un candidat que le ballon atteint strictement plus tôt (pas d'aller-retour).
    /// </summary>
    public static int ComparerLesCandidats((long Pas, bool CourtDeja, double Distance, int Numero) a, (long Pas, bool CourtDeja, double Distance, int Numero) b)
    {
        if (a.Pas != b.Pas) return a.Pas.CompareTo(b.Pas);
        if (a.CourtDeja != b.CourtDeja) return a.CourtDeja ? -1 : 1;
        if (a.Distance != b.Distance) return a.Distance.CompareTo(b.Distance);
        return a.Numero.CompareTo(b.Numero);
    }

    /// <summary>
    /// R57, variantes 2.1d et 2.1e : efface le choix de course, et le point d'accès au sol gardé, de tout joueur que
    /// R57 n'a pas envoyé à ce pas vers un point d'accès avec un choix (ballon à l'arrêt, tenu, mort, tir en vol, ou
    /// un autre joueur envoyé à sa place). Renvoyé plus tard, il prendra un nouveau point et choisira de nouveau
    /// (cas c). « avecChoix » vaut null quand R57 n'a pas été calculée à ce pas.
    /// </summary>
    private void OublierLesChoixDeCourse(EtatDuMatch etat, bool[]? avecChoix, bool enLAir)
    {
        for (int i = 0; i < etat.Joueurs.Count; i++)
            if (avecChoix == null || !avecChoix[i])
            {
                etat.Joueurs[i].ChoixDeCourseAuBallon = null;
                OublierLePoint(etat, i);
                if (i < _pointDuChoixEnLAir.Length) _pointDuChoixEnLAir[i] = null;
                if (i < _interceptionDe.Length) _interceptionDe[i] = null;
            }
        if (avecChoix == null || !enLAir || Array.IndexOf(avecChoix, true) < 0) _volDesChoix = null;
    }

    /// <summary>
    /// Le point d'accès au sol d'un joueur à ce pas : son temps d'accès de la formule (pour choisir le joueur au plus petit
    /// temps), le point, le nombre de pas du ballon jusqu'à lui, s'il est nouveau, et, s'il est nouveau, ce que les deux
    /// copies ont rendu (pour le choix, sans les rejouer).
    /// </summary>
    private readonly record struct PointAuSol(double Temps, double X, double Y, long K, bool Nouveau, bool? LaEnAttaque, int? NAttente);
}

/// <summary>
/// Compteurs hors journal de la course au ballon (R57, variante 2.1e ; consigne du CTO pour la retouche du 2026-12-12) :
/// chaque choix « attend » ou « attaque », par motif (« reception », « interception », « ballon_libre ») et selon que le
/// ballon est au sol ou en l'air ; parmi les « attend » au sol, ceux du troisième cas ; et les déclenchements du filet
/// « en retard ». Ils ne servent qu'à mesurer : rien dans le match ne les lit.
/// </summary>
public sealed class CompteursDeLaCourseAuBallon
{
    /// <summary>Les motifs comptés, dans l'ordre d'affichage.</summary>
    public static readonly IReadOnlyList<string> Motifs = new[] { "reception", "interception", "ballon_libre" };

    // Rangés par [motif, au sol (0) ou en l'air (1), attend (0) ou attaque (1)] : un tableau, pas un dictionnaire, pour
    // que rien ne dépende d'un ordre de parcours.
    private readonly long[,,] _choix = new long[3, 2, 2];

    private static int RangDuMotif(string motif)
    {
        for (int i = 0; i < Motifs.Count; i++) if (Motifs[i] == motif) return i;
        throw new ArgumentException($"Motif de course au ballon inconnu des compteurs : « {motif} ».", nameof(motif));
    }

    private static int RangDuChoix(string choix) => choix == JoueurSurLeTerrain.Attend ? 0 : choix == JoueurSurLeTerrain.Attaque ? 1
        : throw new ArgumentException($"Choix de course inconnu des compteurs : « {choix} ».", nameof(choix));

    /// <summary>Le nombre de déclenchements du filet « en retard » (d).</summary>
    public long Filet { get; internal set; }

    /// <summary>Parmi les « attend » au sol, ceux du troisième cas (seule la copie avec freinage est là, sans avance).</summary>
    public long TroisiemeCas { get; private set; }

    internal void Noter(string motif, bool enLAir, string choix, bool troisiemeCas)
    {
        _choix[RangDuMotif(motif), enLAir ? 1 : 0, RangDuChoix(choix)]++;
        if (troisiemeCas) TroisiemeCas++;
    }

    /// <summary>Le nombre de choix « choix » (attend ou attaque) faits pour ce motif, ballon en l'air ou au sol.</summary>
    public long Choix(string motif, bool enLAir, string choix) => _choix[RangDuMotif(motif), enLAir ? 1 : 0, RangDuChoix(choix)];

    /// <summary>Ajoute les compteurs d'un autre match (pour un lot).</summary>
    public void Ajouter(CompteursDeLaCourseAuBallon autre)
    {
        for (int m = 0; m < 3; m++) for (int a = 0; a < 2; a++) for (int c = 0; c < 2; c++) _choix[m, a, c] += autre._choix[m, a, c];
        Filet += autre.Filet;
        TroisiemeCas += autre.TroisiemeCas;
    }
}
