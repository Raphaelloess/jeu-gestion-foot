using Jeu.Match.Agents.Etat;
using Jeu.Match.Contrat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Physique;

/// <summary>
/// Ce qui se passe réellement pendant un pas : la Physique reçoit les intentions et décide de leur
/// effet (tâches 1.1, 1.2a et 1.4a). Elle sait :
/// 1. Refuser et compter une action impossible (règle 5 du contrat) : un événement
///    « anomalie_technique » par action refusée ; l'action n'a aucun effet, rien n'est corrigé.
/// 2. Déplacer les joueurs (R7, R8 : freinage en pas entiers, arrêt net ; course sans freinage ; R9).
/// 3. Déplacer un ballon libre : au sol (R12), lobé (R13), avec ses rebonds (R14), en ligne droite (R16),
///    une position par pas (R10). Un ballon tenu suit son porteur.
/// 4. Tâche 1.4a, « le ballon joué » : les gestes PASSER, CENTRER, DEGAGER, CONDUIRE, TEMPORISER et
///    CONTROLER avec leurs erreurs (Gestes.cs, Contacts.cs) ; la course au ballon (CourseAuBallon.cs) ;
///    le hors-jeu, les sorties, le ballon mort, les remises, le jeu effectif et la fin de période
///    (BallonMort.cs).
/// 5. Tâche 1.4b : le geste TIRER, le tir contré pendant le vol, l'arrêt (ARRETER) et la prise du ballon
///    par le gardien provisoire (TirEtGardien.cs ; R54 à R56, R69 à R72).
/// Tous les gestes de l'étape 1 s'exécutent. Rien n'est simulé à moitié.
///
/// Ordre des opérations d'un pas (R1) : les frappes, le déplacement des joueurs, le ballon libre et ses
/// contacts, les sorties, la fin de période. Hasard : flux « physique » (erreurs d'exécution, contrôles,
/// égalités, rebond d'un tir contré, issue d'un duel au sol) ; le flux « arbitre » ne sert qu'aux fautes (R82,
/// tâche 2.3b). Dans un pas, les tirages suivent l'ordre des faits : le duel au sol (U arbitre, puis U physique),
/// la frappe du porteur, puis le premier contact.
/// </summary>
public sealed partial class PhysiqueDuPas
{
    public const string GenreAnomalie = "anomalie_technique";
    public const string IssueRefusee = "refusee";

    /// <summary>La durée d'un pas, en secondes : un dixième (R1). Une constante du moteur, pas une valeur d'équilibrage.</summary>
    public const double DureeDuPas = 0.1;

    /// <summary>
    /// La marge de calcul de R8 : un milliardième. Elle évite qu'une égalité (« au plus la limite ») dépende
    /// du dernier chiffre d'un nombre à virgule. Une constante de calcul, pas une valeur d'équilibrage.
    /// </summary>
    public const double MargeDeCalcul = 1e-9;

    /// <summary>Les valeurs de réglage que cette version lit, dans l'ordre où elle les demande.</summary>
    public static readonly IReadOnlyList<string> ReglagesLus = new[]
    {
        "deplacement.vitesse_plancher", "deplacement.vitesse_etendue",
        "deplacement.acceleration_plancher", "deplacement.acceleration_etendue",
        "deplacement.part_demarrage", "deplacement.part_freinage", "deplacement.vitesse_arret_net",
        "ballon.roulement_base", "ballon.roulement_par_vitesse", "ballon.air", "ballon.gravite", "ballon.rebond", "ballon.conservation_rebond", "ballon.rebonds_max",
        // Tâche 1.4a.
        "match.jeu_effectif_par_periode", "bornes.probabilite_min", "ballon.hauteur_pied",
        "pression.rayon",
        "passe.erreur_angle", "passe.erreur_vitesse", "passe.vitesse_arrivee", "passe.vitesse_max",
        "passe.lobee_facteur_erreur", "passe.lobee_erreur_distance", "passe.lobee_vitesse",
        "execution.part_pression", "execution.part_course", "execution.base_technique",
        "conduite.distance", "conduite.part_vitesse", "degagement.distance", "degagement.erreur_angle",
        // Tâche 2.2g (R59) : la chance de rater et la course du ballon raté ; « bornes.probabilite_max » n'est plus lue ici
        // (le contrôle ne passe plus par bornerP : son plafond de 0,95 imposait 5 % de ratés au mieux).
        "controle.rayon", "controle.vitesse_facile", "controle.hauteur_rebond",
        "controle.rate_base", "controle.facteur_aerien", "controle.hausse_vitesse", "controle.hausse_pression",
        "controle.rate_surpris", "controle.part_technique", "controle.vitesse_gardee", "controle.deviation",
        "controle.delai_apres_echec", "controle.delai_passeur",
        "anticipation.reaction_moyenne", "anticipation.reaction_ecart", "chasse.marge_lobee",
        "remise.distance_adverse", "remise.delai", "remise.allure",
        // Tâche 1.4b.
        "ballon.hauteur_tete",
        "tir.vitesse_plancher", "tir.vitesse_etendue", "tir.erreur_angle", "tir.erreur_hauteur",
        "tir.rayon_contre", "tir.rebond_contre", "tir.eventail_contre",
        "gardien_provisoire.portee", "gardien_provisoire.vitesse_plongeon", "gardien_provisoire.reaction", "gardien_provisoire.niveau",
        // Mission « ballon naturel » (2026-12-11).
        "hors_terrain.marge", "hors_terrain.profondeur_filet", "engagement.rayon_rond",
        // Tâche 2.1b (R68).
        "gardien_provisoire.vitesse", "gardien_provisoire.acceleration",
        // Tâche 2.1e (R57, variante du 2026-12-12).
        "chasse.marge_attente",
        // Tâche 2.2, étape 3 : au plus k adversaires vers une passe au sol (R57), contact d'un joueur surpris (R58).
        "chasse.k_interception", "controle.rayon_surpris",
    }
    // Tâches 2.3a et 2.3b (R81 à R84, R82) : la formule commune de R83 (ChanceDuDuelAuSol, dans l'état), puis ce que la
    // Physique lit seule pour les duels et la faute. « bornes.probabilite_max », retirée de la Physique à la tâche 2.2g, y
    // revient : bornerP de R83 la lit. « bornes.probabilite_min », que la Physique lisait déjà, n'est pas comptée deux fois.
    .Concat(ChanceDuDuelAuSol.ReglagesLus.Where(n => n != "bornes.probabilite_min")).Concat(ReglagesDesDuels)
    // Tâche 2.4 (R85, R86, R108 à R111) : les neuf duel_aerien.* et la zone de danger de R110 (JeuDeTete.cs).
    .Concat(ReglagesDuJeuDeTete).ToArray();

    private readonly double _vitessePlancher, _vitesseEtendue, _accelerationPlancher, _accelerationEtendue;
    private readonly double _partDemarrage, _partFreinage, _vitesseArretNet;
    private readonly double _gardienVitesse, _gardienAcceleration;
    private readonly double _roulementBase, _roulementParVitesse, _air, _gravite, _rebond, _conservationRebond;
    private readonly int _rebondsMax;
    private readonly int _kInterception;
    private readonly double _controleRayonSurpris;

    /// <summary>
    /// Tests seulement (tâche 2.2, étape 3, test de non-régression) : faux, R57 n'applique pas le filtre « avant le receveur ».
    /// La spécification veut pouvoir l'éteindre sans toucher au fichier de réglages : le filtre est une règle, pas un réglage.
    /// Le jeu ne le change jamais ; seul le moteur le règle, à la demande d'un test (MoteurAgents.SansFiltreAvantLeReceveur).
    /// </summary>
    public bool FiltreAvantLeReceveur { get; set; } = true;

    /// <summary>
    /// Tests seulement (tâche 2.2h, test de non-régression) : vrai, le partenaire visé par une passe attend sa réaction
    /// avant de changer de cible, comme tous les autres (R57 d'avant la tâche 2.2h). La règle n'a pas de réglage : ce
    /// moyen-ci vit hors du fichier de réglages, comme FiltreAvantLeReceveur. Le jeu ne le change jamais ; seul le moteur
    /// le règle, à la demande d'un test (MoteurAgents.ReceveurViseALAncienne).
    /// </summary>
    public bool ViseAttendALAncienne { get; set; }

    /// <summary>
    /// « reglages » : le passage vers les valeurs de réglage. Chaque valeur lue par la Physique se demande
    /// ICI, à la mise en place, avant l'en-tête du journal : la liste « reglages_moteur_non_lus » est donc juste.
    /// </summary>
    public PhysiqueDuPas(LecteurDeReglages reglages)
    {
        _vitessePlancher = reglages.Demander("deplacement.vitesse_plancher");
        _vitesseEtendue = reglages.Demander("deplacement.vitesse_etendue");
        _accelerationPlancher = reglages.Demander("deplacement.acceleration_plancher");
        _accelerationEtendue = reglages.Demander("deplacement.acceleration_etendue");
        _partDemarrage = reglages.Demander("deplacement.part_demarrage");
        _partFreinage = reglages.Demander("deplacement.part_freinage");
        _vitesseArretNet = reglages.Demander("deplacement.vitesse_arret_net");
        _roulementBase = reglages.Demander("ballon.roulement_base");
        _roulementParVitesse = reglages.Demander("ballon.roulement_par_vitesse");
        _air = reglages.Demander("ballon.air");
        _gravite = reglages.Demander("ballon.gravite");
        _rebond = reglages.Demander("ballon.rebond");
        _conservationRebond = reglages.Demander("ballon.conservation_rebond");
        double rebondsMax = reglages.Demander("ballon.rebonds_max");
        _roulement = new RoulementDuBallon(_roulementBase, _roulementParVitesse, _air, DureeDuPas);
        DemanderLesReglagesDuBallonJoue(reglages);
        // R68 : demandées en dernier, pour garder l'ordre de « ReglagesLus ». Même contrôle que les quatre
        // valeurs de « deplacement » qu'elles remplacent pour le gardien provisoire.
        _gardienVitesse = reglages.Demander("gardien_provisoire.vitesse");
        _gardienAcceleration = reglages.Demander("gardien_provisoire.acceleration");
        // Tâche 2.1e (R57, variante du 2026-12-12) : demandée en dernier, pour garder l'ordre de « ReglagesLus ».
        _margeAttente = reglages.Demander("chasse.marge_attente");
        if (!(_margeAttente >= 0.0 && _margeAttente <= 1.0))
            throw MauvaisReglage("chasse.marge_attente", _margeAttente, "un nombre de secondes entre 0 et 1 : c'est l'avance minimale pour qu'un joueur attende le ballon");
        // Tâche 2.2, étape 3 (R57, « Au plus k adversaires » ; R58, « Contact d'un joueur surpris ») : demandées en dernier.
        double k = reglages.Demander("chasse.k_interception");
        if (!(k >= 1.0 && k <= 10.0 && k == (int)k))
            throw MauvaisReglage("chasse.k_interception", k, "un nombre entier de joueurs de 1 à 10 : c'est le nombre maximal d'adversaires envoyés vers une passe au sol");
        _kInterception = (int)k;
        _controleRayonSurpris = reglages.Demander("controle.rayon_surpris");
        if (!(_controleRayonSurpris >= 0.0 && _controleRayonSurpris <= _controleRayon))
            throw MauvaisReglage("controle.rayon_surpris", _controleRayonSurpris, "un nombre de mètres de 0 à la valeur de controle.rayon : un joueur surpris ne touche pas plus loin qu'un joueur prêt");
        // Tâches 2.3a et 2.3b (R81 à R84) : demandées en dernier, pour garder l'ordre de « ReglagesLus ».
        DemanderLesReglagesDesDuels(reglages);
        // Tâche 2.4 (le jeu de tête) : demandées en dernier, pour garder l'ordre de « ReglagesLus ».
        DemanderLesReglagesDuJeuDeTete(reglages);
        // Chantier 2 (R131 à R139) : le modèle du tir demande ses valeurs (ModeleDuTir.ReglagesLus) et relit celles qu'il partage.
        _modele = new ModeleDuTir(reglages);
        // Chantier 4 (R155) : demandée en dernier, règle allumée ou non ; « dribble.angle_devant » est relue.
        DemanderLesReglagesDuCorps(reglages);

        // Des valeurs avec lesquelles les formules n'ont pas de sens arrêtent le match avant de jouer.
        foreach ((string nom, double valeur) in new[]
        {
            ("deplacement.vitesse_plancher", _vitessePlancher), ("deplacement.vitesse_etendue", _vitesseEtendue),
            ("deplacement.acceleration_plancher", _accelerationPlancher), ("deplacement.acceleration_etendue", _accelerationEtendue),
            ("gardien_provisoire.vitesse", _gardienVitesse), ("gardien_provisoire.acceleration", _gardienAcceleration),
        })
            if (!(valeur >= 0.0)) throw MauvaisReglage(nom, valeur, "un nombre positif ou nul : une vitesse ou une accélération maximale ne peut pas être négative");
        // R8, « réglages impossibles, refusés avant le match ».
        if (!(_partDemarrage >= 0.0 && _partDemarrage < 1.0))
            throw MauvaisReglage("deplacement.part_demarrage", _partDemarrage, "un nombre de 0 inclus à 1 exclu : à 1 ou plus, un joueur à pleine vitesse n'accélérerait plus, ou reculerait");
        if (!(_partFreinage > 0.0))
            throw MauvaisReglage("deplacement.part_freinage", _partFreinage, "un nombre plus grand que zéro : un joueur doit pouvoir freiner");
        if (!(_vitesseArretNet >= 0.0))
            throw MauvaisReglage("deplacement.vitesse_arret_net", _vitesseArretNet, "un nombre positif ou nul : c'est une vitesse");
        // R12, « réglages refusés avant le match ».
        if (!(_roulementBase > 0.0)) throw MauvaisReglage("ballon.roulement_base", _roulementBase, "un nombre plus grand que zéro : le ballon qui roule doit finir par s'arrêter");
        if (!(_roulementParVitesse >= 0.0)) throw MauvaisReglage("ballon.roulement_par_vitesse", _roulementParVitesse, "un nombre positif ou nul : la vitesse ne peut pas faire accélérer le ballon qui roule");
        if (!(_air >= 0.0)) throw MauvaisReglage("ballon.air", _air, "un nombre positif ou nul : l'air ne peut pas faire accélérer le ballon");
        if (!(_gravite > 0.0)) throw MauvaisReglage("ballon.gravite", _gravite, "un nombre plus grand que zéro : le ballon lobé doit retomber");
        if (!(rebondsMax >= 0.0 && rebondsMax <= 100.0 && rebondsMax == (int)rebondsMax))
            throw MauvaisReglage("ballon.rebonds_max", rebondsMax, "un nombre entier entre 0 et 100");
        _rebondsMax = (int)rebondsMax;
        if (!(_rebond >= 0.0)) throw MauvaisReglage("ballon.rebond", _rebond, "un nombre positif ou nul");
        if (!(_conservationRebond >= 0.0)) throw MauvaisReglage("ballon.conservation_rebond", _conservationRebond, "un nombre positif ou nul");
    }

    /// <summary>
    /// Ce que cette version refuserait dès la mise en place. Depuis la tâche 1.4a, un ballon mort au
    /// pas 0 se joue (R66, R67), et depuis la tâche 1.4b tous les gestes de l'étape 1 s'exécutent : il ne
    /// reste rien à refuser ici.
    /// </summary>
    public static void VerifierLeDepart(EtatDuMatch etat)
    {
    }

    // ------------------------------------------------------------------ les joueurs (R7, R8, R9)

    /// <summary>
    /// R7 : la vitesse maximale d'un joueur, en mètres par seconde, d'après son attribut « vitesse ».
    /// R68, R73 (tâche 2.1b) : le gardien provisoire ne lit pas son attribut, sa vitesse maximale est la
    /// valeur « gardien_provisoire.vitesse ». Tout ce qui, dans la Physique, a besoin de la vitesse maximale
    /// d'un joueur passe par ici (R8, R57, R51) : le gardien y est donc traité partout de la même façon.
    /// </summary>
    // R139 (chantier 2) : allumée, le gardien lit son attribut. Un seul exemplaire du calcul, dans le modèle du tir.
    public double VitesseMaximale(JoueurVu joueur) => _modele.VitesseMaximale(joueur);

    /// <summary>
    /// R7 : son accélération maximale, en mètres par seconde par seconde, d'après son attribut « acceleration ».
    /// R68, R73 (tâche 2.1b) : pour le gardien provisoire, la valeur « gardien_provisoire.acceleration ».
    /// Son freinage (ci-dessous) en découle comme pour tout joueur.
    /// </summary>
    // R139 (chantier 2) : allumée, le gardien lit son attribut.
    public double AccelerationMaximale(JoueurVu joueur) => _modele.AccelerationMaximale(joueur);

    /// <summary>R7 (ajout du 2026-12-10) : son freinage maximal, en mètres par seconde par seconde : son accélération maximale × « deplacement.part_freinage ».</summary>
    public double FreinageMaximal(JoueurVu joueur) => AccelerationMaximale(joueur) * _partFreinage;

    /// <summary>
    /// R8, « vitesse d'approche » : la plus grande vitesse, au plus égale à « plafond », telle qu'en
    /// avançant à cette vitesse pendant ce pas, puis en freinant au plus fort (« baisse » de moins à
    /// chaque pas, et arrêt en un pas dès que la vitesse est à « arretNet » ou moins), le joueur s'arrête
    /// sans avoir parcouru plus que « distance ». Calculée en pas entiers, sans racine : c'est ce qui
    /// garantit qu'il ne dépasse pas sa cible (l'ancienne formule de temps continu la dépassait de 34 cm).
    /// « Arrive » : la vitesse vaut distance / durée du pas, le joueur atteint sa cible à ce pas.
    /// Même ordre de calcul que specs/moteur-de-match/calculs/course.py, « vitesse_d_approche ».
    /// La boucle se termine : « haut » grandit de « baisse » à chaque tour et finit par atteindre le plafond.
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
    /// R8, récrite le 2026-12-10 (demande 18), dans l'ordre de la règle :
    /// 1. les limites du joueur (vitesse, accélération, freinage maximaux ; ce qu'il peut perdre en un pas ;
    ///    la vitesse sous laquelle il s'arrête en un pas) ;
    /// 2. sa vitesse voulue : vers la cible, de la grandeur de la « vitesse d'approche » ;
    /// 3. son changement de vitesse : arrêt net s'il est assez lent et ne veut pas aller plus vite ; sinon
    ///    limité par le freinage s'il ralentit ou tourne, par une accélération plus forte au démarrage et
    ///    plus faible près de sa vitesse maximale s'il accélère ;
    /// 4. sa position : posé exactement sur la cible s'il l'atteint à ce pas, sinon vitesse × durée du pas.
    /// Puis R9 : une position hors du terrain est ramenée sur la ligne.
    /// « deplacement » vaut null quand il a été refusé : le joueur ne vise alors aucune vitesse.
    /// La « course sans freinage » de R8 se demande par « SansFreinage » dans le déplacement (tâche 1.4a) :
    /// seule la vitesse voulue change, tout le reste de la règle s'applique. La course au ballon (R57) la
    /// demande vers un ballon au sol, et vers un ballon en l'air quand le joueur estime arriver après lui ;
    /// vers un ballon en l'air qu'il estime atteindre avant, il court avec le freinage (tâches 2.1c et 2.1d).
    /// « vaChercherLeBallon » (exception de R9, 2026-12-11) : le joueur qui va chercher ou rapporte un ballon
    /// mort peut sortir du terrain ; il est alors ramené sur la limite de R91 et non sur la ligne.
    /// ATTENTION : la course rejouée par R57 (CourseAuBallon.cs, PasDeLaCopie) recopie les étapes 1 à 4 et R9 sur quatre
    /// nombres, pour aller vite. Toute retouche de cette méthode se reporte dans PasDeLaCopie ; le test P14 (TestsDeLaVitesseDesCopies)
    /// échoue si les deux divergent.
    /// </summary>
    private void DeplacerLeJoueur(EtatDuMatch etat, JoueurSurLeTerrain j, JoueurVu vu, Deplacement? deplacement, double partDeVitesse = 1.0, bool vaChercherLeBallon = false)
    {
        // 1. Les limites. En conduite (R61), m est la vitesse maximale déjà multipliée par « conduite.part_vitesse ».
        double vitesseMax = VitesseMaximale(vu) * partDeVitesse;
        double accelerationMax = AccelerationMaximale(vu);
        double baisse = accelerationMax * _partFreinage * DureeDuPas;
        double arretNet = PlusGrand(_vitesseArretNet, baisse);
        double w = Maths.Racine(j.Vx * j.Vx + j.Vy * j.Vy);

        // 2. La vitesse voulue.
        double voulue = 0.0, voulueX = 0.0, voulueY = 0.0;
        bool arrive = false;
        if (deplacement != null && deplacement.Allure > 0.0)
        {
            double dx = deplacement.CibleX - j.X, dy = deplacement.CibleY - j.Y;
            double distance = Maths.Racine(dx * dx + dy * dy);
            if (distance > 0.0)
            {
                double plafond = deplacement.Allure * vitesseMax;
                if (deplacement.SansFreinage)
                {
                    // R8, « course sans freinage » (R57) : le plus petit du plafond et de distance / durée
                    // du pas ; « d'arrivée » dans le second cas. Le joueur arrive lancé.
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
        double ecartX = voulueX - j.Vx, ecartY = voulueY - j.Vy;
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
            if (ecartX * j.Vx + ecartY * j.Vy < 0.0)
            {
                // Il ralentit ou il tourne : freinage.
                limite = baisse;
            }
            else
            {
                // Il accélère : plus fort à l'arrêt, moins fort près de sa vitesse maximale.
                double part = 1.0;
                if (vitesseMax > 0.0) part = PlusPetit(w / vitesseMax, 1.0);
                limite = accelerationMax * (1.0 + _partDemarrage * (1.0 - 2.0 * part)) * DureeDuPas;
            }
            atteinte = ecart <= limite * (1.0 + MargeDeCalcul);
        }
        if (atteinte)
        {
            j.Vx = voulueX;
            j.Vy = voulueY;
        }
        else
        {
            j.Vx += ecartX * limite / ecart;
            j.Vy += ecartY * limite / ecart;
        }
        if (j.Vx == 0.0 && j.Vy == 0.0) return;

        // 4. La position. Arrivé à ce pas, il est POSÉ sur la cible : « position + vitesse × durée » en
        // serait à un dernier chiffre près, et il repartirait au pas suivant pour le rattraper.
        double x, y;
        if (atteinte && arrive)
        {
            x = deplacement!.CibleX;
            y = deplacement.CibleY;
        }
        else
        {
            x = j.X + j.Vx * DureeDuPas;
            y = j.Y + j.Vy * DureeDuPas;
        }
        // R9. Le joueur arrêté par une ligne n'a pas la vitesse qu'il visait : sa vitesse, dans ce sens,
        // est ce qu'il a réellement parcouru. Sans cela il garderait une vitesse « fantôme » vers le dehors.
        // Exception du 2026-12-11 : celui qui va chercher le ballon mort s'arrête à la limite des abords (R91).
        // Un joueur resté dehors après avoir rendu le ballon (le gardien sorti du filet, R94) n'est PAS ramené
        // d'un coup sur la ligne : il ne peut plus s'éloigner, et rentre en courant. (À VALIDER : R9 ne dit
        // rien de ce retour ; le ramener sur la ligne le ferait sauter de deux mètres en un pas.)
        double marge = vaChercherLeBallon ? _margeHorsTerrain : 0.0;
        double demiLongueur = PlusGrand(etat.Longueur / 2.0 + marge, Maths.Absolu(j.X));
        double demiLargeur = PlusGrand(etat.Largeur / 2.0 + marge, Maths.Absolu(j.Y));
        double xBorne = Maths.Borner(x, -demiLongueur, demiLongueur), yBorne = Maths.Borner(y, -demiLargeur, demiLargeur);
        if (xBorne != x) j.Vx = (xBorne - j.X) / DureeDuPas;
        if (yBorne != y) j.Vy = (yBorne - j.Y) / DureeDuPas;
        j.X = xBorne;
        j.Y = yBorne;
    }

    // ------------------------------------------------------------------ le ballon libre (R10, R12 à R16)

    /// <summary>L'état d'un ballon libre, pour le calcul : position, hauteur, vitesse, retombées déjà comptées.</summary>
    internal readonly record struct Vol(double X, double Y, double Hauteur, double Vx, double Vy, double Vz, int Retombees)
    {
        public bool EnLAir => Hauteur > 0.0 || Vz != 0.0;
        public bool ALArret => !EnLAir && Vx == 0.0 && Vy == 0.0;
    }

    /// <summary>
    /// Un tronçon droit du chemin du ballon pendant un pas : du point 0 au point 1, en « Duree » secondes.
    /// En l'air, la vitesse horizontale est constante et la hauteur part de « H0 » avec la vitesse
    /// verticale « Vz0 » ; au sol, « Vitesse0 » est sa vitesse au début du tronçon et « Ralentissement » ce
    /// qu'elle perd par seconde pendant ce tronçon (R12 : constant à l'intérieur d'un pas).
    /// </summary>
    internal readonly record struct Troncon(double X0, double Y0, double X1, double Y1, double H0, double Vz0, double Duree, bool EnLAir, double Vitesse0, double Ralentissement = 0.0)
    {
        /// <summary>R12, « à l'intérieur d'un pas » : la vitesse du ballon qui roule, à la distance « s » du début du tronçon.</summary>
        public double VitesseA(double s) => Maths.Racine(Vitesse0 * Vitesse0 - 2.0 * Ralentissement * s > 0.0 ? Vitesse0 * Vitesse0 - 2.0 * Ralentissement * s : 0.0);
    }

    /// <summary>
    /// R12, R52 : le calcul du ballon qui roule et de la vitesse de frappe vit dans l'État (RoulementDuBallon), en un
    /// seul exemplaire, parce que la Décision en a besoin aussi depuis la tâche 2.2f (la ligne lue au temps) et
    /// n'a pas le droit d'appeler la Physique. Les méthodes ci-dessous ne font que le relayer.
    /// </summary>
    private readonly RoulementDuBallon _roulement;

    /// <summary>R12 : le ralentissement d'un ballon qui roule à la vitesse « w » : part fixe + part par m/s + air × w².</summary>
    public double Ralentissement(double w) => _roulement.Ralentissement(w);

    /// <summary>R12, un pas (ou un reste de pas) de roulement (RoulementDuBallon.PasDeRoulement).</summary>
    public (double Distance, double Apres, double Ralentissement) PasDeRoulement(double w, double duree) => _roulement.PasDeRoulement(w, duree);

    /// <summary>R52, « vitesse à d pour un départ w0 » (RoulementDuBallon.VitesseALaDistance).</summary>
    public double VitesseALaDistance(double d, double w0) => _roulement.VitesseALaDistance(d, w0);

    /// <summary>
    /// R52, récrite le 2026-12-11 : la vitesse de frappe d'une passe au sol de « d » mètres, sans erreur, avec
    /// « passe.vitesse_arrivee » et « passe.vitesse_max ». Sert aussi au renvoi du gardien après un but (R94).
    /// </summary>
    public double VitesseDeFrappe(double d) => _roulement.VitesseDeFrappe(d, _passeVitesseArrivee, _passeVitesseMax);

    /// <summary>
    /// Avance un ballon libre de « duree » secondes et rend son nouvel état ; « troncons », s'il est donné,
    /// reçoit le chemin parcouru. Calcul pur : il sert au pas joué comme à la trajectoire prévue de R57.
    /// La trajectoire au sol est une ligne droite (R16) : le pas est une suite de tronçons droits, même
    /// quand le ballon retombe et rebondit pendant ce pas. La retombée est cherchée à son instant exact
    /// dans le pas : le lieu d'un rebond ne dépend donc pas du découpage.
    /// « sansRebond » : un ballon mort qui a buté contre la limite ou le filet tombe sans rebondir (R91).
    /// </summary>
    internal Vol Avancer(Vol b, double duree, List<Troncon>? troncons, bool sansRebond = false)
    {
        double x = b.X, y = b.Y, h = b.Hauteur, vx = b.Vx, vy = b.Vy, vz = b.Vz;
        int retombees = b.Retombees;
        double reste = duree;
        // Au plus une retombée de plus que le nombre de rebonds, puis le ballon roule : la boucle se termine.
        for (int tour = 0; tour <= _rebondsMax + 2 && reste > 0.0; tour++)
        {
            double x0 = x, y0 = y, h0 = h, vz0 = vz;
            if (h > 0.0 || vz != 0.0)
            {
                // R13 : en l'air. Vitesse horizontale constante, hauteur soumise à la gravité.
                double hauteurALaFin = h + vz * reste - _gravite * reste * reste / 2.0;
                if (hauteurALaFin > 0.0)
                {
                    x += vx * reste;
                    y += vy * reste;
                    h = hauteurALaFin;
                    vz -= _gravite * reste;
                    troncons?.Add(new Troncon(x0, y0, x, y, h0, vz0, reste, true, 0.0));
                    break;
                }
                // R14 : il retombe pendant ce pas, à l'instant où sa hauteur revient à zéro.
                double vol = Maths.Borner((vz + Maths.Racine(vz * vz + 2.0 * _gravite * PlusGrand(h, 0.0))) / _gravite, 0.0, reste);
                double vitesseDArrivee = vz - _gravite * vol;
                x += vx * vol;
                y += vy * vol;
                h = 0.0;
                retombees++;
                vx *= _conservationRebond;
                vy *= _conservationRebond;
                // Il rebondit à ses « rebonds_max » premières retombées ; à la suivante il ne remonte plus et roule.
                vz = retombees <= _rebondsMax && !sansRebond ? PlusGrand(0.0, -_rebond * vitesseDArrivee) : 0.0;
                troncons?.Add(new Troncon(x0, y0, x, y, h0, vz0, vol, true, 0.0));
                reste -= vol;
            }
            else
            {
                // R12 : au sol. Le ralentissement dépend de la vitesse du début du pas ; le ballon avance de la
                // moyenne de sa vitesse avant et après la baisse, ou finit sa course et s'arrête.
                double vitesse = Maths.Racine(vx * vx + vy * vy);
                if (vitesse == 0.0) break;
                (double distance, double apres, double ralentissement) = PasDeRoulement(vitesse, reste);
                x += distance * vx / vitesse;
                y += distance * vy / vitesse;
                if (apres == 0.0) { vx = 0.0; vy = 0.0; }
                else { vx *= apres / vitesse; vy *= apres / vitesse; }
                troncons?.Add(new Troncon(x0, y0, x, y, 0.0, 0.0, reste, false, vitesse, ralentissement));
                break;
            }
        }
        return new Vol(x, y, h, vx, vy, vz, retombees);
    }

    private static Vol VolDe(BallonSurLeTerrain b) => new(b.X, b.Y, b.Hauteur, b.Vx, b.Vy, b.Vz, b.Retombees);
    private static Vol VolDe(BallonVu b, int retombees) => new(b.X, b.Y, b.Hauteur, b.Vx, b.Vy, b.Vz, retombees);

    private static void Poser(BallonSurLeTerrain b, Vol v)
    {
        b.X = v.X; b.Y = v.Y; b.Hauteur = v.Hauteur;
        b.Vx = v.Vx; b.Vy = v.Vy; b.Vz = v.Vz;
        b.Retombees = v.Retombees;
    }

    /// <summary>Où et par quelle ligne un ballon quitte le terrain. « Hauteur » : celle du ballon à cet instant.</summary>
    public sealed record Sortie(string Ligne, double X, double Y, double Hauteur);

    public const string LigneDeTouche = "ligne de touche";
    public const string LigneDeBut = "ligne de but";

    /// <summary>
    /// Le point où la position au sol du ballon franchit une ligne, sur le segment qui va de (x0 ; y0) à
    /// (x1 ; y1) ; rien s'il reste sur le terrain. Être sur la ligne n'est pas être sorti. Si le segment
    /// franchit deux lignes (près d'un coin), la première rencontrée compte.
    /// « part » : la part du segment parcourue avant la ligne, de 0 à 1.
    /// </summary>
    public static (string Ligne, double X, double Y, double Part)? ChercherLaSortie(double longueur, double largeur, double x0, double y0, double x1, double y1)
    {
        double demiLongueur = longueur / 2.0, demiLargeur = largeur / 2.0;
        double partBut = double.PositiveInfinity, partTouche = double.PositiveInfinity;
        if (Maths.Absolu(x1) > demiLongueur && x1 != x0)
            partBut = Maths.Borner(((x1 > 0.0 ? demiLongueur : -demiLongueur) - x0) / (x1 - x0), 0.0, 1.0);
        if (Maths.Absolu(y1) > demiLargeur && y1 != y0)
            partTouche = Maths.Borner(((y1 > 0.0 ? demiLargeur : -demiLargeur) - y0) / (y1 - y0), 0.0, 1.0);
        if (double.IsInfinity(partBut) && double.IsInfinity(partTouche)) return null;
        // À égalité (le coin exact), la ligne de touche : les deux lignes s'y rejoignent, il en faut une.
        return partBut < partTouche
            ? (LigneDeBut, x1 > 0.0 ? demiLongueur : -demiLongueur, y0 + partBut * (y1 - y0), partBut)
            : (LigneDeTouche, x0 + partTouche * (x1 - x0), y1 > 0.0 ? demiLargeur : -demiLargeur, partTouche);
    }

    private static double PlusPetit(double a, double b) => a < b ? a : b;
    private static double PlusGrand(double a, double b) => a > b ? a : b;

    /// <summary>Une longueur pour un message, au centimètre, écrite comme dans le journal (jamais selon la langue de la machine).</summary>
    private static string EnTexte(double metres) => Geometrie.TexteEnMetres(Geometrie.EnCentimetres(metres));

    // ------------------------------------------------------------------ anomalies et refus

    private static Evenement Anomalie(long pas, JoueurSurLeTerrain joueur, string action, string raison) => new()
    {
        Pas = pas,
        Genre = GenreAnomalie,
        Joueur = joueur.Numero,
        Equipe = joueur.Equipe,
        Position = Geometrie.EnCentimetres(joueur.X, joueur.Y),
        Issue = IssueRefusee,
        ChampsPropres = new[]
        {
            new Champ("action", Valeur.De(action)),
            new Champ("raison", Valeur.De(raison)),
        },
    };

    private static ErreurDEntree MauvaisReglage(string nom, double valeur, string attendu) =>
        new($"Le réglage « {nom} » du moteur agents a une valeur avec laquelle la physique ne peut pas calculer" +
            (valeur != valeur ? " (ce n'est pas un nombre)" : valeur < 0.0 ? " (elle est négative)" : valeur == 0.0 ? " (elle vaut zéro)" : "") + ". " +
            $"Attendu : {attendu}. Corrige la valeur dans donnees/reglages/agents.json, puis relance.");
}
