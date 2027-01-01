using Jeu.Match.Agents.Etat;
using Jeu.Match.Contrat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Physique;

/// <summary>
/// Tâche 1.4a, « le ballon joué » : le pas complet (R1), les gestes du porteur (R51 à R53, R61), le
/// ballon libre avec ses contacts (R10, R15, R58 à R60) et ce que la Physique retient d'un pas à l'autre.
///
/// Ce que la Physique RETIENT (c'est l'histoire du ballon, que l'état du match ne porte pas encore) :
/// le dernier joueur à l'avoir touché et à quel pas, la frappe dont l'issue n'est pas connue, les
/// joueurs signalés hors-jeu, les contrôles ratés récents, la conduite ou la temporisation en cours,
/// le ballon mort et sa remise, le temps de ballon en jeu de la période.
///
/// Qui « décide » : un joueur dont le déplacement porte un motif de la Décision (ni vide, ni « impose »).
/// Lui seul court au ballon (R57), marche vers une remise (R66) et tente un contrôle (R58). Un joueur
/// figé, ou dont le mouvement est dicté par une situation de test, ne le fait pas ; il peut tenter un
/// contrôle si son intention porte le geste CONTROLER.
/// </summary>
public sealed partial class PhysiqueDuPas
{
    // Données fixes du terrain (spécification, « Le terrain ») : pas des valeurs de réglage.
    public const double DemiLargeurDuBut = 3.66;
    public const double HauteurDuBut = 2.44;
    public const double PointDuSixMetres = 5.5;

    public const string SansErreur = "sans_erreur";
    public const string ErreurImposee = "imposee";

    private const double DegresEnRadians = Maths.Pi / 180.0;

    private double _probabiliteMin, _hauteurPied, _pressionRayon;
    private double _passeErreurAngle, _passeErreurVitesse, _passeVitesseArrivee, _passeVitesseMax;
    private double _lobeeFacteurErreur, _lobeeErreurDistance, _lobeeVitesse;
    private double _partPression, _partCourse, _baseTechnique;
    private double _conduiteDistance, _conduitePartVitesse, _degagementDistance, _degagementErreurAngle;
    private double _controleRayon, _controleVitesseFacile, _controleHauteurRebond;
    private double _reactionMoyenne, _reactionEcart, _margeLobee, _margeAttente, _remiseDistanceAdverse, _remiseAllure;
    private double _margeHorsTerrain, _profondeurDuFilet, _rayonDuRond;
    private long _jeuEffectifParPeriode, _delaiApresEchec, _delaiPasseur, _remiseDelai;

    private void DemanderLesReglagesDuBallonJoue(LecteurDeReglages r)
    {
        _jeuEffectifParPeriode = EnPas(r, "match.jeu_effectif_par_periode", 1);
        _probabiliteMin = PositifOuNul(r, "bornes.probabilite_min");
        _hauteurPied = PositifOuNul(r, "ballon.hauteur_pied");
        _pressionRayon = Positif(r, "pression.rayon", "la pression se mesure par une distance divisée par ce rayon");
        _passeErreurAngle = PositifOuNul(r, "passe.erreur_angle");
        _passeErreurVitesse = PositifOuNul(r, "passe.erreur_vitesse");
        _passeVitesseArrivee = PositifOuNul(r, "passe.vitesse_arrivee");
        _passeVitesseMax = PositifOuNul(r, "passe.vitesse_max");
        _lobeeFacteurErreur = PositifOuNul(r, "passe.lobee_facteur_erreur");
        _lobeeErreurDistance = PositifOuNul(r, "passe.lobee_erreur_distance");
        _lobeeVitesse = Positif(r, "passe.lobee_vitesse", "la durée du vol d'un ballon lobé est sa distance divisée par cette vitesse");
        _partPression = PositifOuNul(r, "execution.part_pression");
        _partCourse = PositifOuNul(r, "execution.part_course");
        _baseTechnique = PositifOuNul(r, "execution.base_technique");
        _conduiteDistance = PositifOuNul(r, "conduite.distance");
        _conduitePartVitesse = PositifOuNul(r, "conduite.part_vitesse");
        _degagementDistance = PositifOuNul(r, "degagement.distance");
        _degagementErreurAngle = PositifOuNul(r, "degagement.erreur_angle");
        _controleRayon = PositifOuNul(r, "controle.rayon");
        // La surprise de R59 divise la vitesse du ballon par cette valeur : elle ne peut pas être nulle.
        _controleVitesseFacile = Positif(r, "controle.vitesse_facile", "la surprise d'un contrôle (R59) divise la vitesse du ballon par cette vitesse");
        _controleHauteurRebond = PositifOuNul(r, "controle.hauteur_rebond");
        DemanderLesReglagesDuControle(r);
        _delaiApresEchec = EnPas(r, "controle.delai_apres_echec", 0);
        _delaiPasseur = EnPas(r, "controle.delai_passeur", 0);
        // Tâche 2.2e (R57, « Le temps de réaction ») : la moyenne est sourcée (0,65 à 0,75 s), l'écart ne l'est pas (point 44).
        _reactionMoyenne = r.Demander("anticipation.reaction_moyenne");
        _reactionEcart = r.Demander("anticipation.reaction_ecart");
        // Les plages sont contrôlées par TempsDeReaction, le seul exemplaire de la formule (retouche (b) du CTO).
        if (TempsDeReaction.PlageRefusee(_reactionMoyenne, _reactionEcart) is (string nom, double valeur, string attendu))
            throw MauvaisReglage(nom, valeur, attendu);
        _margeLobee = PositifOuNul(r, "chasse.marge_lobee");
        _remiseDistanceAdverse = PositifOuNul(r, "remise.distance_adverse");
        _remiseDelai = EnPas(r, "remise.delai", 0);
        _remiseAllure = PositifOuNul(r, "remise.allure");
        if (_remiseAllure > 1.0)
            throw MauvaisReglage("remise.allure", _remiseAllure, "une part entre 0 et 1 : c'est une allure");
        DemanderLesReglagesDuTir(r);
        // Mission « ballon naturel » (2026-12-11) : les abords (R91), le filet (R92), le rond central (R95).
        _margeHorsTerrain = PositifOuNul(r, "hors_terrain.marge");
        _profondeurDuFilet = PositifOuNul(r, "hors_terrain.profondeur_filet");
        _rayonDuRond = PositifOuNul(r, "engagement.rayon_rond");
    }

    private static double PositifOuNul(LecteurDeReglages r, string nom)
    {
        double v = r.Demander(nom);
        if (!(v >= 0.0)) throw MauvaisReglage(nom, v, "un nombre positif ou nul");
        return v;
    }

    private static double Positif(LecteurDeReglages r, string nom, string pourquoi)
    {
        double v = r.Demander(nom);
        if (!(v > 0.0)) throw MauvaisReglage(nom, v, "un nombre plus grand que zéro : " + pourquoi);
        return v;
    }

    private static long EnPas(LecteurDeReglages r, string nom, long min)
    {
        double v = r.Demander(nom);
        if (!(v >= min && v <= 1000000000.0 && v == (long)v))
            throw MauvaisReglage(nom, v, $"un nombre entier de pas, au moins {min}");
        return (long)v;
    }

    // ------------------------------------------------------------------ ce que la Physique retient

    /// <summary>
    /// Une passe, un centre, un dégagement (R60) ou un tir (R54 à R56) dont l'issue n'est pas encore connue.
    /// « Tir » : ce que la règle fixe au pas de la frappe d'un tir (TirEtGardien.cs) ; rien pour les autres.
    /// Ce que la Décision en voit est porté par <see cref="FrappeEnCours"/>, dans l'état du match.
    /// </summary>
    private sealed record Frappe(
        string Genre, JoueurSurLeTerrain Passeur, long Pas, double X0, double Y0, JoueurSurLeTerrain? Vise,
        double PointX, double PointY, string Trajectoire, string Remise, IReadOnlyList<(JoueurSurLeTerrain Joueur, double X, double Y)> Signales,
        Tir? Tir = null) : FrappeEnCours(Genre, Passeur, Pas, X0, Y0, Vise, PointX, PointY, Trajectoire)
    {
        /// <summary>Lot 46 (R265, éteinte dans le jeu) : l'adversaire qui presse le passeur à la frappe ; personne règle éteinte, ni pour autre chose qu'une passe.</summary>
        public JoueurSurLeTerrain? Presseur { get; init; }
    }

    private sealed record Conduite(JoueurSurLeTerrain Porteur, long Pas, double X0, double Y0)
    {
        public double CibleX { get; set; }
        public double CibleY { get; set; }
    }

    private bool _initialise;
    // Plan technique, « Ce que la Décision voit de ce que la Physique retient » : le sens, la période, la
    // frappe en cours et la remise vivent dans l'état du match, en un seul exemplaire. La Physique les y
    // lit et les y écrit ; elle n'en garde aucune copie.
    private EtatDuMatch? _etat;
    private int _sensDeA { get => _etat?.SensDeA ?? +1; set => _etat!.SensDeA = value; }
    private JoueurSurLeTerrain? _dernierToucheur;
    private long _pasDuDernierContact;
    private long _pasDeLaTrajectoire;
    private Frappe? _frappe { get => (Frappe?)_etat?.Frappe; set => _etat!.Frappe = value; }
    private Conduite? _conduite;
    private (JoueurSurLeTerrain Porteur, double X, double Y)? _temporisation;
    // Par rang de joueur (l'ordre de l'état du match), jamais par dictionnaire : aucun ordre de parcours caché.
    private long[] _controlesRates = Array.Empty<long>();
    private JoueurSurLeTerrain? _dernierPorteurDeA, _dernierPorteurDeB;
    private RemiseAttendue? _attente { get => _etat?.RemiseAttendue; set => _etat!.RemiseAttendue = value; }
    private RemiseAJouer? _remiseAJouer { get => _etat?.RemiseAJouer; set => _etat!.RemiseAJouer = value; }
    private long _jeuEffectif;
    private int _periode { get => _etat?.Periode ?? 1; set => _etat!.Periode = value; }

    /// <summary>Le nombre de pas de ballon en jeu de la période en cours (R4).</summary>
    public long JeuEffectif => _jeuEffectif;

    /// <summary>Vrai quand la période s'est terminée (R4) : la boucle ouvre alors la suivante, ou arrête le match.</summary>
    public bool PeriodeFinie { get => _etat?.PeriodeFinie ?? false; private set => _etat!.PeriodeFinie = value; }

    /// <summary>Le sens d'attaque d'une équipe : +1 vers les x croissants, −1 vers les x décroissants (Notations).</summary>
    public int SensDe(string equipe) => equipe == Evenement.EquipeA ? _sensDeA : -_sensDeA;

    private static string Autre(string equipe) => equipe == Evenement.EquipeA ? Evenement.EquipeB : Evenement.EquipeA;

    /// <summary>u : la distance d'un point à la ligne de but de cette équipe (Notations).</summary>
    private double U(EtatDuMatch etat, string equipe, double x) => etat.Longueur / 2.0 + SensDe(equipe) * x;

    private void Initialiser(EtatDuMatch etat)
    {
        _etat = etat;
        if (_initialise) return;
        _initialise = true;
        _controlesRates = new long[etat.Joueurs.Count];
        PreparerLesControlesDifficiles(etat.Joueurs.Count);
        _pointsDAcces = new (long, double, double, double)?[etat.Joueurs.Count];
        OublierLesControlesRates();
        BallonSurLeTerrain b = etat.Ballon;
        if (b.Etat == BallonSurLeTerrain.Tenu && b.Porteur != null)
        {
            _dernierToucheur = b.Porteur;
            NoterLePorteur(b.Porteur);
        }
    }

    private void OublierLesControlesRates()
    {
        for (int i = 0; i < _controlesRates.Length; i++) _controlesRates[i] = long.MinValue / 2;
    }

    private void NoterLePorteur(JoueurSurLeTerrain j)
    {
        if (j.Equipe == Evenement.EquipeA) _dernierPorteurDeA = j;
        else _dernierPorteurDeB = j;
    }

    private static bool Decide(Intention intention) =>
        intention.Deplacement.Motif is string motif && motif != ListeDActions.MotifImpose;

    private static int RangDe(EtatDuMatch etat, JoueurSurLeTerrain joueur)
    {
        for (int i = 0; i < etat.Joueurs.Count; i++)
            if (ReferenceEquals(etat.Joueurs[i], joueur)) return i;
        throw new InvalidOperationException($"Le joueur {joueur.Equipe}{joueur.Numero} n'est pas dans l'état du match.");
    }

    // ------------------------------------------------------------------ le pas (R1)

    /// <summary>
    /// Applique les intentions d'un pas (une par joueur, dans l'ordre de <see cref="EtatDuMatch.Joueurs"/>,
    /// décidées sur « photo ») et rend les événements du pas, dans l'ordre où ils arrivent. Ordre des
    /// opérations (R1) : 2. les duels au sol (tâches 2.3a, 2.3b) ; 3. les frappes ; 4. les joueurs ; 5. le ballon libre ;
    /// 6. ses contacts ; 7. sorties, hors-jeu, remise jouée, fin de période.
    /// « dernierPasDeLaSituation » : vrai au dernier pas de la durée d'une situation de test ; elle se
    /// ferme alors comme une période, après tout le reste du pas (Conventions communes de la spécification).
    /// </summary>
    public IReadOnlyList<Evenement> Appliquer(EtatDuMatch etat, PhotoDeLInstant photo, IReadOnlyList<Intention> intentions, Hasard physique, Hasard arbitre,
        bool dernierPasDeLaSituation = false)
    {
        if (intentions.Count != etat.Joueurs.Count)
            throw new InvalidOperationException("La Physique attend une intention par joueur présent.");
        Initialiser(etat);
        var evenements = new List<Evenement>();
        int n = intentions.Count;
        var deplacements = new Deplacement?[n];
        var gestes = new Geste?[n];
        var partsDeVitesse = new double[n];
        var partsDAcceleration = new double[n];
        var vontChercherLeBallon = new bool[n];
        BallonSurLeTerrain ballon = etat.Ballon;

        // R4 : ce pas compte dans le ballon en jeu si l'état sur lequel il a décidé est « tenu » ou « libre ».
        if (!PeriodeFinie && photo.Ballon.Etat is BallonSurLeTerrain.Tenu or BallonSurLeTerrain.Libre) _jeuEffectif++;

        for (int i = 0; i < n; i++)
        {
            JoueurSurLeTerrain joueur = etat.Joueurs[i];
            Intention intention = intentions[i];
            // La trame dit ce que le joueur a TENTÉ, même refusé : l'anomalie dit pourquoi rien ne s'est passé.
            joueur.DernierMotif = intention.Deplacement.Motif;
            joueur.DerniereLigneFermeeDe = intention.Deplacement.LigneFermeeDe;
            joueur.DernierGeste = intention.Geste?.Nom;
            partsDeVitesse[i] = 1.0;
            partsDAcceleration[i] = 1.0;

            ControleDesActions.Refus refus = ControleDesActions.Controler(photo, photo.Joueurs[i], intention);
            if (refus.RaisonDuDeplacement != null)
                evenements.Add(Anomalie(etat.Pas, joueur, "deplacement", refus.RaisonDuDeplacement));
            if (refus.RaisonDuGeste != null)
                evenements.Add(Anomalie(etat.Pas, joueur, intention.Geste!.Nom, refus.RaisonDuGeste));

            gestes[i] = refus.RaisonDuGeste == null ? intention.Geste : null;

            // Un déplacement refusé n'a aucun effet : il n'est jamais « corrigé » en un autre. Le joueur
            // ne tente alors rien : il ne vise aucune vitesse, et s'arrête s'il courait.
            deplacements[i] = refus.RaisonDuDeplacement == null ? intention.Deplacement : null;
        }

        // Opération 2 (tâches 2.3a, 2.3b) : les duels au sol, sur l'état du pas (R81 à R84), puis les joueurs éliminés, qui
        // ne bougent plus et ne tentent rien. Pour la suite du pas, un joueur éliminé ne décide rien : « intentions » est
        // remplacée par la liste rendue, la même s'il n'y a aucun joueur éliminé. Interrupteur éteint (tests seulement) :
        // rien de tout cela, TACLER et DRIBBLER sont acceptés et sans effet, comme à la tâche 2.1.
        // Chantier 4, compteur (e), hors journal : ce que fait le porteur arrêté par R155 à sa décision suivante.
        CompterApresLArret(etat, gestes);
        if (DuelsAuSol)
        {
            JouerLesDuelsAuSol(etat, photo, gestes, physique, arbitre, evenements);
            intentions = AppliquerLesEliminations(etat, intentions, gestes, deplacements, evenements);
            // R241 (lot 32, éteinte dans le jeu) : le défenseur à portée de bras retient le porteur ; si l'arbitre siffle, le ballon est mort.
            JouerLaRetenue(etat, photo, gestes, arbitre, evenements);
        }

        // Opération 3 : le porteur. Une frappe rend le ballon libre ; il part de la position du porteur dans l'état du pas.
        if (ballon.Etat == BallonSurLeTerrain.Tenu && ballon.Porteur != null)
            LePorteurAgit(etat, photo, RangDe(etat, ballon.Porteur), intentions, gestes, deplacements, partsDeVitesse, partsDAcceleration, physique, evenements);
        // R221 (lot 20, éteinte dans le jeu) : une passe vient de partir vers un attaquant de la surface : qui disputera sa réception.
        ChoisirLeDisputeurALaFrappe(etat, photo, intentions, deplacements);

        // Qui va vers le ballon : sur l'état du pas (la photo), comme toute décision.
        bool[]? avecChoix = null;
        bool enLAir = false;
        // R108, R112 (tâche 2.4) : le ballon disputé du pas d'avant sert à garder les points de tête ; R57 le réécrit à ce
        // pas s'il l'est encore. Rien n'en passe dans la trame ni dans le journal.
        BallonDispute? disputeAvant = etat.BallonDispute;
        etat.BallonDispute = null;
        if (photo.Ballon.Etat == BallonSurLeTerrain.Mort)
            OrganiserLaRemise(etat, photo, intentions, deplacements, vontChercherLeBallon, evenements);
        else if (photo.Ballon.Etat == BallonSurLeTerrain.Libre && !ballon.PorteParLaSituation && _frappe?.Tir == null)
            // Un tir en vol ne se contrôle pas (R58) et R57 n'en dit rien : personne ne court vers lui, chacun
            // garde la cible de sa Décision. (À VALIDER : la spécification ne dit pas ce que font les joueurs pendant un tir.)
        {
            (avecChoix, enLAir) = CourirAuBallon(etat, photo, intentions, deplacements, disputeAvant);
            // R138, 2 (chantier 2, éteinte dans le jeu) : le gardien qui atteint le ballon le premier dans sa surface sort.
            SortirLeGardien(etat, photo, intentions, deplacements);
        }
        OublierLesChoixDeCourse(etat, avecChoix, enLAir);

        // R155 (chantier 4, éteinte dans le jeu) : la place du porteur au début du pas, avant que R8 le déplace.
        JoueurSurLeTerrain? porteurDuPas = ballon.Etat == BallonSurLeTerrain.Tenu ? ballon.Porteur : null;
        double departX = porteurDuPas?.X ?? 0.0, departY = porteurDuPas?.Y ?? 0.0;

        // Opération 4 : les joueurs. Les qualités se lisent sur la photo (écart de la situation compris).
        for (int i = 0; i < n; i++)
        {
            if (deplacements[i] != null)
            {
                etat.Joueurs[i].DernierMotif = deplacements[i]!.Motif;
                // Chantier 2, compteur (e), hors journal : les pas d'un gardien qui ferme ou qui sort (R138).
                if (deplacements[i]!.Motif == ModeleDuTir.MotifFermetureDuGardien) CompteursDuTirEtDuGardien.PasEnFermeture++;
                else if (deplacements[i]!.Motif == ModeleDuTir.MotifSortieDuGardien) CompteursDuTirEtDuGardien.PasEnSortie++;
                etat.Joueurs[i].DerniereLigneFermeeDe = deplacements[i]!.LigneFermeeDe;
            }
            // Un joueur porté par une situation de test (statut « deplace ») n'est pas déplacé par la Physique :
            // le fichier le pose à chaque pas et lui donne la vitesse de son déplacement (tâche 2.1).
            if (etat.Joueurs[i].DeplaceParLaSituation) continue;
            DeplacerLeJoueur(etat, etat.Joueurs[i], photo.Joueurs[i], deplacements[i], partsDeVitesse[i], vontChercherLeBallon[i], partsDAcceleration[i]);
        }

        // R155 : après le déplacement de tous les joueurs, avant le ballon, le porteur ne traverse pas un adversaire devant lui.
        if (CorpsQuiBloque && porteurDuPas != null && !porteurDuPas.EstGardien && !porteurDuPas.DeplaceParLaSituation
            && ballon.Etat == BallonSurLeTerrain.Tenu && ReferenceEquals(ballon.Porteur, porteurDuPas))
            ArreterLePorteurDevantUnCorps(etat, porteurDuPas, departX, departY, evenements);

        // Opérations 5 à 7 : le ballon.
        var servis = new bool[n];
        if (ballon.Etat == BallonSurLeTerrain.Tenu && ballon.Porteur != null)
        {
            ballon.X = ballon.Porteur.X;
            ballon.Y = ballon.Porteur.Y;
        }
        else if (ballon.Etat == BallonSurLeTerrain.Libre)
        {
            if (_frappe?.Tir != null) JouerLeTir(etat, intentions, gestes, servis, physique, evenements);
            else JouerLeBallonLibre(etat, photo, intentions, gestes, servis, physique, arbitre, evenements);
        }
        else if (ballon.Etat == BallonSurLeTerrain.Mort)
        {
            // R11, R91 à R94 : un ballon mort n'est plus figé. Il finit sa course, ou suit celui qui le porte ;
            // puis le ramassage, puis la remise si ses conditions sont réunies (R67).
            AvancerLeBallonMort(etat);
            RamasserLeBallonMort(etat);
            JouerLaRemise(etat, intentions, evenements);
        }

        // Règle 5 du contrat : un CONTROLER demandé alors que le ballon n'est pas passé à portée est refusé et compté.
        for (int i = 0; i < n; i++)
            if (gestes[i]?.Nom == ListeDActions.Controler && !servis[i])
                evenements.Add(Anomalie(etat.Pas, etat.Joueurs[i], ListeDActions.Controler,
                    "le ballon n'est pas passé à sa portée à ce pas, ou ce joueur vient de le toucher (R58)"));
            else if (gestes[i]?.Nom == ListeDActions.Arreter && !servis[i])
                evenements.Add(Anomalie(etat.Pas, etat.Joueurs[i], ListeDActions.Arreter,
                    "aucun tir cadré n'a atteint sa ligne de but à ce pas (R69)"));

        // R112, modèle de données 5.2 : le ballon disputé est vidé au pas où il est joué, contrôlé, mort, ou retombe.
        if (etat.BallonDispute is { } dispute && (ballon.Etat != BallonSurLeTerrain.Libre || _pasDeLaTrajectoire != dispute.Trajectoire || ballon.Retombees != dispute.Retombees))
            etat.BallonDispute = null;
        FinirLaPeriodeSIlLeFaut(etat, evenements, dernierPasDeLaSituation);
        NoterLeControleRate(etat);
        // Chantier 4, compteur (a), hors journal : qui tient le ballon à la fin de ce pas.
        NoterLePorteurDuPas(etat);
        // Lot 15 : le plan de remise qui s'efface, les compteurs hors journal, puis, en tout dernier, l'exclu qui sort (R211).
        FinirLePasDuLot15(etat, evenements);
        return evenements;
    }

    /// <summary>
    /// Tâche 2.1 (demande de R75 à la Technique) : l'état dit qui a raté le dernier contrôle, tant que
    /// personne n'a touché le ballon depuis. Écrit une fois par pas, après tout le reste, à partir de ce que
    /// la Physique retient déjà : le ballon est libre, et son dernier contact est ce contrôle raté. Une
    /// frappe, un contrôle, une prise du gardien, un ballon mort l'effacent donc sans autre code.
    /// Aucune règle ne lit encore ce fait ; il n'entre ni dans la trame ni dans le journal.
    /// </summary>
    private void NoterLeControleRate(EtatDuMatch etat)
    {
        JoueurSurLeTerrain? j = _dernierToucheur;
        etat.ControleRatePar = j != null && etat.Ballon.Etat == BallonSurLeTerrain.Libre
            && _controlesRates[RangDe(etat, j)] == _pasDuDernierContact
            ? j : null;
    }

    // ------------------------------------------------------------------ le porteur (R51 à R53, R61)

    /// <summary>
    /// Opération 3. Le porteur frappe (PASSER, CENTRER, DEGAGER), tire (TIRER), conduit ou temporise. CONDUIRE et
    /// TEMPORISER se donnent au pas de la décision ; entre deux décisions, tant qu'il tient le ballon,
    /// qu'il décide et qu'il ne tente rien d'autre, la Physique poursuit sa conduite ou sa temporisation
    /// (R31, R61). Un porteur qui ne décide plus (figé) termine sa conduite.
    /// </summary>
    private void LePorteurAgit(EtatDuMatch etat, PhotoDeLInstant photo, int rang, IReadOnlyList<Intention> intentions, Geste?[] gestes,
        Deplacement?[] deplacements, double[] partsDeVitesse, double[] partsDAcceleration, Hasard physique, List<Evenement> evenements)
    {
        JoueurSurLeTerrain porteur = etat.Joueurs[rang];
        JoueurVu vu = photo.Joueurs[rang];
        Geste? geste = gestes[rang];
        if (geste == null)
        {
            if (!Decide(intentions[rang]))
            {
                FinirLaConduite(etat, vu.X, vu.Y, evenements);
                _temporisation = null;
            }
        }
        else if (porteur.EstGardien && geste.Nom is "CONDUIRE" or "TIRER" or "CENTRER")
        {
            // R72 : refusé et compté, sans effet (règle 5 du contrat) ; il garde le ballon.
            evenements.Add(Anomalie(etat.Pas, porteur, geste.Nom, "le gardien provisoire ne conduit pas, ne tire pas et ne centre pas (R72)"));
        }
        else if (geste.Nom == "CONDUIRE")
        {
            if (LirePoint(geste, "direction") is not (double dx, double dy) || (dx == 0.0 && dy == 0.0))
            {
                evenements.Add(Anomalie(etat.Pas, porteur, geste.Nom, "le geste ne précise pas sa « direction » (deux nombres, pas tous les deux nuls)"));
            }
            else
            {
                double longueur = Maths.Racine(dx * dx + dy * dy);
                _temporisation = null;
                // Lot 56 (R283, éteinte dans le jeu) : la première conduite qui suit le contrôle part déjà vers l'avant (LeLot56.cs).
                if (_conduite == null || !ReferenceEquals(_conduite.Porteur, porteur)) OrienterLaReprise(photo, porteur, dx, dy);
                _conduite ??= new Conduite(porteur, etat.Pas, vu.X, vu.Y);
                // R61 : il vise D (R44), le point à « conduite.distance » dans la direction choisie.
                _conduite.CibleX = vu.X + _conduiteDistance * dx / longueur;
                _conduite.CibleY = vu.Y + _conduiteDistance * dy / longueur;
            }
        }
        else if (geste.Nom == "TEMPORISER")
        {
            FinirLaConduite(etat, vu.X, vu.Y, evenements);
            _temporisation = (porteur, vu.X, vu.Y);
        }
        else if (geste.Nom is "PASSER" or "CENTRER" or "DEGAGER" or "TIRER")
        {
            if (geste.Nom == "TIRER" ? Tirer(etat, photo, rang, geste, physique, evenements) : Frapper(etat, photo, rang, geste, physique, evenements))
            {
                // Chantier 4, compteurs (a) et (g), hors journal : le tir accepté, sur la photo du pas.
                if (geste.Nom == "TIRER") CompterLeTir(etat, photo, rang, deplacements);
                FinirLaConduite(etat, vu.X, vu.Y, evenements);
                _temporisation = null;
            }
        }

        if (etat.Ballon.Etat != BallonSurLeTerrain.Tenu) return;
        if (_conduite != null && ReferenceEquals(_conduite.Porteur, porteur))
        {
            // Lot 60 (R291, éteinte dans le jeu) : libre de tout adversaire de champ, le porteur court à sa vitesse réelle avec le ballon, sans freiner pour son point visé (LeLot60.cs).
            bool libre = LePorteurConduitLibre(photo, vu);
            deplacements[rang] = new Deplacement(_conduite.CibleX, _conduite.CibleY, 1.0, "conduite", SansFreinage: ConduiteSansFreinage || libre);
            // Lot 54 (R278, éteinte dans le jeu) : sans elle, « conduite.part_vitesse » et aucune perte d'accélération (LeLot54.cs).
            partsDeVitesse[rang] = PartVitesseDuPorteurQuiConduit(libre);
            partsDAcceleration[rang] = PartAccelerationEnConduite;
        }
        else if (_temporisation is (JoueurSurLeTerrain qui, double x, double y) && ReferenceEquals(qui, porteur))
        {
            // Lot 56 (R282, éteinte dans le jeu) : pendant son contrôle, le receveur lancé continue sa course au lieu de freiner sur place (LeLot56.cs).
            // Lot 60 (R290, éteinte dans le jeu) : le porteur qui attend en courant ralentit jusqu'à un trot au lieu de s'arrêter net (LeLot60.cs).
            deplacements[rang] = LeControleSansFreiner(photo, porteur, vu) ?? LAttenteEnCourse(photo, porteur, vu) ?? new Deplacement(x, y, 1.0, "temporisation");
        }
    }

    /// <summary>R61 : une conduite écrit sa ligne quand elle se termine ; « arrivee » est le lieu de la fin.</summary>
    private void FinirLaConduite(EtatDuMatch etat, double x, double y, List<Evenement> evenements, int? bloqueePar = null)
    {
        if (_conduite == null) return;
        var champs = new List<Champ>
        {
            new Champ("arrivee", Valeur.Point(Geometrie.EnCentimetres(x, y))),
            new Champ("pas_fin", Valeur.De(etat.Pas)),
        };
        // R155 (éteinte dans le jeu) : la conduite arrêtée par un corps dit par qui. Sans arrêt, pas de champ : le journal d'avant.
        if (bloqueePar is int numero) champs.Add(new Champ(ChampBloqueePar, Valeur.De(numero)));
        evenements.Add(new Evenement
        {
            Pas = _conduite.Pas,
            Genre = "conduite",
            Joueur = _conduite.Porteur.Numero,
            Equipe = _conduite.Porteur.Equipe,
            Position = Geometrie.EnCentimetres(_conduite.X0, _conduite.Y0),
            Issue = "terminee",
            ChampsPropres = champs,
        });
        _conduite = null;
    }

    /// <summary>Un paramètre « deux nombres » d'un geste, ou rien s'il manque ou n'a pas cette forme.</summary>
    private static (double, double)? LirePoint(Geste geste, string nom)
    {
        Valeur? v = geste.Parametres.Sorte == SorteDeValeur.Objet ? geste.Parametres.Chercher(nom) : null;
        if (v == null || v.Sorte != SorteDeValeur.Liste || v.Elements.Count != 2) return null;
        foreach (Valeur e in v.Elements)
            // « Fixe » : un nombre à virgule lu tel quel dans un fichier de situation (« vise_but »: [-2.66, 1.0]).
            if (e.Sorte != SorteDeValeur.Reel && e.Sorte != SorteDeValeur.Entier && e.Sorte != SorteDeValeur.Fixe) return null;
        return (v.Elements[0].EnReel(), v.Elements[1].EnReel());
    }

    private static Valeur? LireParametre(Geste geste, string nom)
    {
        Valeur? v = geste.Parametres.Sorte == SorteDeValeur.Objet ? geste.Parametres.Chercher(nom) : null;
        return v == null || v.EstNul ? null : v;
    }

    /// <summary>R35 : la pression subie en (x ; y) par un joueur de « equipe » : somme, sur les adversaires de champ, de (1 − distance / rayon), plafonnée à 1.</summary>
    private double Pression(string equipe, double x, double y, Func<int, (string Equipe, bool Gardien, double X, double Y)> joueur, int nombre)
    {
        // R135, 8 (chantier 2) : un seul exemplaire de la pression, celui du modèle du tir, que la Décision lit aussi.
        ReadOnlySpan<(double, double)> point = stackalloc (double, double)[] { (x, y) };
        return ModeleDuTir.Pression(_pressionRayon, point, nombre, i =>
        {
            (string e, bool gardien, double jx, double jy) = joueur(i);
            return (e != equipe && !gardien, jx, jy);
        });
    }

    /// <summary>
    /// R51 à R53 : la frappe. Rend faux, avec une anomalie, si le geste ne peut pas s'exécuter (paramètre
    /// manquant, point visé sous les pieds du porteur, partenaire absent) : il n'a alors aucun effet.
    /// Tirages : z1 puis z2, dans le flux « physique » ; aucun quand l'erreur est « sans_erreur » ou imposée.
    /// </summary>
    private bool Frapper(EtatDuMatch etat, PhotoDeLInstant photo, int rang, Geste geste, Hasard physique, List<Evenement> evenements)
    {
        JoueurSurLeTerrain porteur = etat.Joueurs[rang];
        JoueurVu vu = photo.Joueurs[rang];
        string genre;
        bool lobee = true;
        double pointX, pointY, angleDeBase = _passeErreurAngle;
        JoueurSurLeTerrain? vise = null;
        if (geste.Nom == "DEGAGER")
        {
            genre = "degagement";
            if (LirePoint(geste, "direction") is not (double dx, double dy) || (dx == 0.0 && dy == 0.0))
            {
                evenements.Add(Anomalie(etat.Pas, porteur, geste.Nom, "le geste ne précise pas sa « direction » (deux nombres, pas tous les deux nuls)"));
                return false;
            }
            double longueur = Maths.Racine(dx * dx + dy * dy);
            // R53 : D est à « degagement.distance » du porteur ; l'angle d'erreur de base est celui du dégagement.
            pointX = vu.X + _degagementDistance * dx / longueur;
            pointY = vu.Y + _degagementDistance * dy / longueur;
            angleDeBase = _degagementErreurAngle;
        }
        else
        {
            genre = geste.Nom == "CENTRER" ? "centre" : "passe";
            if (LirePoint(geste, "point_vise") is not (double px, double py))
            {
                evenements.Add(Anomalie(etat.Pas, porteur, geste.Nom, "le geste ne précise pas son « point_vise » (deux nombres)"));
                return false;
            }
            pointX = px;
            pointY = py;
            if (geste.Nom == "PASSER")
            {
                lobee = LireParametre(geste, "trajectoire")?.EnTexte() == "lobee";
                if (LireParametre(geste, "partenaire") is Valeur partenaire)
                {
                    long numero = partenaire.EnEntier();
                    vise = etat.Joueurs.FirstOrDefault(j => j.Equipe == porteur.Equipe && j.Numero == numero && !ReferenceEquals(j, porteur));
                    if (vise == null)
                    {
                        evenements.Add(Anomalie(etat.Pas, porteur, geste.Nom, $"le partenaire visé, le numéro {numero}, n'est pas un autre joueur de son équipe présent sur le terrain"));
                        return false;
                    }
                }
            }
            // R223 (lot 22, éteinte dans le jeu) : le centre de l'ailier dit sa trajectoire ; « sol » : un centre à ras de terre,
            // frappé comme une passe au sol (R52). Sans ce paramètre (tous les centres d'avant le lot), le centre est lobé (R53).
            // Il ne porte jamais de partenaire : personne n'est désigné pour un centre.
            else if (LireParametre(geste, "trajectoire")?.EnTexte() == "sol") lobee = false;
        }
        double versX = pointX - vu.X, versY = pointY - vu.Y;
        double d = Maths.Racine(versX * versX + versY * versY);
        if (!(d > 0.0))
        {
            evenements.Add(Anomalie(etat.Pas, porteur, geste.Nom, "le point visé est la position du porteur : la frappe n'a pas de direction"));
            return false;
        }

        // R51 : le facteur d'erreur, sur l'état du pas (R71 pour le gardien provisoire).
        double e = FacteurDErreur(photo, vu, "passe");

        double z1 = 0.0, z2 = 0.0;
        if (geste.Erreur == ErreurImposee && geste.Tirages is { Count: 2 } imposes)
        {
            z1 = imposes[0];
            z2 = imposes[1];
        }
        else if (geste.Erreur != SansErreur)
        {
            z1 = physique.NormalePlafonnee();
            z2 = physique.NormalePlafonnee();
        }

        double? vitesseVoulue = LireParametre(geste, "vitesse")?.EnReel();
        // Lot 46 (R264, éteinte dans le jeu) : l'angle d'erreur d'une passe ou d'un centre suit la vitesse voulue du ballon (LeLot46.cs). Aucun tirage.
        double facteurDeVitesse = 1.0;
        if (Lot46.DispersionSelonLaVitesse && genre != "degagement")
            facteurDeVitesse = FacteurDeVitesseDeLaPasse(lobee ? (vitesseVoulue ?? _lobeeVitesse) : (vitesseVoulue ?? VitesseDeFrappe(d)));
        // Un angle positif tourne dans le sens inverse des aiguilles d'une montre du repère du terrain (Notations).
        double angle = z1 * angleDeBase * facteurDeVitesse * (lobee ? _lobeeFacteurErreur : 1.0) * e * DegresEnRadians;
        double cos = Maths.Cosinus(angle), sin = Maths.Sinus(angle);
        double dirX = (versX * cos - versY * sin) / d, dirY = (versX * sin + versY * cos) / d;

        BallonSurLeTerrain b = etat.Ballon;
        b.Etat = BallonSurLeTerrain.Libre;
        b.Porteur = null;
        b.X = vu.X;
        b.Y = vu.Y;
        b.Hauteur = 0.0;
        b.Retombees = 0;
        if (lobee)
        {
            // R53 : le point de chute, puis R13 : la vitesse verticale qui y fait retomber le ballon.
            double distance = PlusGrand(0.0, d * (1.0 + z2 * _lobeeErreurDistance * e));
            double horizontale = vitesseVoulue ?? _lobeeVitesse;
            b.Vx = horizontale * dirX;
            b.Vy = horizontale * dirY;
            b.Vz = _gravite * (distance / horizontale) / 2.0;
        }
        else
        {
            // R52 : la vitesse qui fait arriver le ballon à « passe.vitesse_arrivee », plafonnée.
            double voulue = vitesseVoulue ?? VitesseDeFrappe(d);
            double depart = PlusGrand(0.0, voulue * (1.0 + z2 * _passeErreurVitesse * e));
            b.Vx = depart * dirX;
            b.Vy = depart * dirY;
            b.Vz = 0.0;
        }

        string remise = "non";
        if (_remiseAJouer != null && ReferenceEquals(_remiseAJouer.Tireur, porteur) && genre == "passe") remise = _remiseAJouer.Sorte;
        // Lot 15 (R205, R209) : le centre d'un corner ou d'un coup franc porte aussi la sorte de la remise (pas de hors-jeu sur corner, R203, 3).
        else if (_remiseAJouer != null && ReferenceEquals(_remiseAJouer.Tireur, porteur) && genre == "centre" && (Lot15.PlacementSurCornerJoue || Lot15.CoupFrancDansLaSurface))
            remise = _remiseAJouer.Sorte;
        NoterLaFrappeDeLaRemise(etat, porteur, genre);
        _remiseAJouer = null;

        _frappe = new Frappe(genre, porteur, etat.Pas, vu.X, vu.Y, vise, pointX, pointY, lobee ? "lobee" : "sol", remise,
            Signaler(etat, photo, rang, genre, remise))
        {
            // Lot 46 (R265, éteinte dans le jeu) : celui qui presse le passeur lit sa passe au sol (LeLot46.cs).
            Presseur = genre == "passe" && !lobee ? LePresseurDuPasseur(etat, porteur.Equipe, vu.X, vu.Y) : null,
        };
        JugerLesAnticipations(etat, _frappe);
        _dernierToucheur = porteur;
        _contactDuDernierToucheur = CompteursDuLot15.ContactFrappe;
        _pasDuDernierContact = etat.Pas;
        _pasDeLaTrajectoire = etat.Pas;
        return true;
    }

    /// <summary>
    /// R62 : au pas de la frappe d'une passe ou d'un centre, chaque partenaire dont le u dépasse
    /// strictement celui du ballon, celui de l'avant-dernier adversaire (gardien compris) et la ligne
    /// médiane est signalé, avec sa position à ce pas. Pas de hors-jeu sur une touche, un six mètres ni
    /// un dégagement. Avec moins de deux adversaires sur le terrain (situation à effectif réduit), il n'y
    /// a pas d'avant-dernier adversaire : personne n'est signalé, comme le placement le lit déjà (R26).
    /// </summary>
    private IReadOnlyList<(JoueurSurLeTerrain, double, double)> Signaler(EtatDuMatch etat, PhotoDeLInstant photo, int rangDuPasseur, string genre, string remise)
    {
        var signales = new List<(JoueurSurLeTerrain, double, double)>();
        if (genre == "degagement" || SortesDeRemise.SansHorsJeu(remise)) return signales;
        string equipe = photo.Joueurs[rangDuPasseur].Equipe;
        double dernier = double.NegativeInfinity, avantDernier = double.NegativeInfinity;
        int adversaires = 0;
        foreach (JoueurVu j in photo.Joueurs)
        {
            if (j.Equipe == equipe) continue;
            adversaires++;
            double u = U(etat, equipe, j.X);
            if (u > dernier) { avantDernier = dernier; dernier = u; }
            else if (u > avantDernier) avantDernier = u;
        }
        if (adversaires < 2) return signales;
        double limite = PlusGrand(PlusGrand(U(etat, equipe, photo.Joueurs[rangDuPasseur].X), avantDernier), etat.Longueur / 2.0);
        for (int i = 0; i < photo.Joueurs.Count; i++)
        {
            JoueurVu j = photo.Joueurs[i];
            if (i == rangDuPasseur || j.Equipe != equipe) continue;
            if (U(etat, equipe, j.X) > limite) signales.Add((etat.Joueurs[i], j.X, j.Y));
        }
        return signales;
    }

    // ------------------------------------------------------------------ le ballon libre et ses contacts (R10, R15, R58 à R60)

    /// <summary>
    /// Opérations 5 à 7 pour un ballon libre : il avance d'un pas ; le long de son chemin, le premier fait
    /// rencontré a lieu, les suivants non : un joueur à « controle.rayon » ou moins, ballon jouable du pied
    /// (R15, R58), ou une ligne franchie (R63). Les positions des joueurs sont celles d'après l'opération 4.
    /// Au-dessus de « ballon.hauteur_pied », un joueur de champ ne touche le ballon que de la tête (tâche 2.4 : R85, R109 ;
    /// JeuDeTete.cs) ; sans tête, il le laisse descendre.
    /// R70 (tâche 1.4b) : le gardien provisoire prend, sans tirage, un ballon qui passe à
    /// « gardien_provisoire.portee » ou moins de lui, à 2,44 m de haut ou moins. Au même point qu'un autre
    /// contact, il passe avant (R1, opération 6). Comme tout joueur, il ne le prend que s'il décide (ou si son
    /// intention porte CONTROLER), et pas pendant « controle.delai_passeur » après l'avoir lui-même frappé :
    /// sans cela, il reprendrait sa propre relance au pas où elle part. (À VALIDER : R70 ne le dit pas.)
    /// </summary>
    private void JouerLeBallonLibre(EtatDuMatch etat, PhotoDeLInstant photo, IReadOnlyList<Intention> intentions, Geste?[] gestes, bool[] servis, Hasard physique, Hasard arbitre, List<Evenement> evenements)
    {
        BallonSurLeTerrain b = etat.Ballon;
        int n = etat.Joueurs.Count;
        var peut = new bool[n];
        for (int i = 0; i < n; i++)
        {
            JoueurSurLeTerrain j = etat.Joueurs[i];
            peut[i] = !b.PorteParLaSituation
                && (Decide(intentions[i]) || gestes[i]?.Nom == ListeDActions.Controler)
                // R58 : ni le dernier joueur à avoir touché le ballon, ni celui qui vient de rater un contrôle, pendant leur délai.
                && !(ReferenceEquals(j, _dernierToucheur) && etat.Pas - _pasDuDernierContact <= _delaiPasseur)
                && !(etat.Pas - _controlesRates[i] <= _delaiApresEchec);
        }

        var troncons = new List<Troncon>();
        Vol fin = Avancer(VolDe(b), DureeDuPas, troncons);
        if (troncons.Count == 0)
        {
            // R58, ballon à l'arrêt : son segment est un point ; seul tente le joueur le plus proche.
            var plusProches = new List<int>();
            double distanceMin = double.PositiveInfinity;
            for (int i = 0; i < n; i++)
            {
                if (!peut[i]) continue;
                double distance = Distance(etat.Joueurs[i].X, etat.Joueurs[i].Y, b.X, b.Y);
                if (distance > (etat.Joueurs[i].EstGardien ? _gardienPortee : RayonDeContact(etat, photo, i))) continue;
                if (distance < distanceMin) { plusProches.Clear(); distanceMin = distance; }
                if (distance == distanceMin) plusProches.Add(i);
            }
            // L'égalité se tranche une fois tous les joueurs vus : un joueur plus proche, trouvé après, la fait disparaître sans tirage.
            if (plusProches.Count > 0) Toucher(etat, photo, Departager(etat, GardiensDAbord(etat, plusProches), physique), 0.0, 0.0, 0.0, false, servis, physique, evenements);
            return;
        }

        for (int numero = 0; numero < troncons.Count; numero++)
        {
            Troncon t = troncons[numero];
            double partDeSortie = double.PositiveInfinity;
            (string Ligne, double X, double Y, double Part)? sortie = ChercherLaSortie(etat.Longueur, etat.Largeur, t.X0, t.Y0, t.X1, t.Y1);
            if (sortie != null) partDeSortie = sortie.Value.Part;

            var premiers = new List<int>();
            double partMin = double.PositiveInfinity;
            // Lot 36 (R246) : un défenseur qui a eu sa chance sur cette passe et l'a manquée ne l'a plus (LesInterceptionsManquees.cs).
            if (Lot36.InterceptionsManquees) RetirerLesManques(peut);
            void ChercherLesPremiers()
            {
                premiers.Clear();
                partMin = double.PositiveInfinity;
                for (int i = 0; i < n; i++)
                {
                    JoueurSurLeTerrain j = etat.Joueurs[i];
                    if (!peut[i]) continue;
                    double? contact = j.EstGardien
                        ? PremierContact(t, j.X, j.Y, _gardienPortee, HauteurDuBut)
                        : PremierContact(t, j.X, j.Y, RayonDeContact(etat, photo, i), _hauteurPied);
                    if (contact is not double part) continue;
                    if (part < partMin) { premiers.Clear(); partMin = part; }
                    if (part == partMin) premiers.Add(i);
                }
            }
            ChercherLesPremiers();

            // R85, R109 (tâche 2.4) : une tête rencontrée avant tout autre contact a lieu. À égalité, le gardien provisoire passe
            // avant (R70) ; un contact du pied au même point est impossible (la tête est au-dessus de la hauteur du pied).
            ContactDeTete? tete = ChercherLaTete(etat, photo, t, peut, numero == 0);
            bool laTeteALieu = tete != null && tete.Part < partMin && tete.Part <= partDeSortie;
            // Chantier 5, compteur (a), hors journal, R170 allumée : la tête qui aurait eu lieu sous « ballon.hauteur_tete » pour tous.
            if (ContactsEtDuels.TeteASaPortee
                && ChercherLaTete(etat, photo, t, peut, numero == 0, memePlafondPourTous: true) is { } sansPortee && sansPortee.Part < partMin && sansPortee.Part <= partDeSortie)
                CompterLeRefusParLaPortee(etat, sansPortee, laTeteALieu ? tete : null);
            if (laTeteALieu)
            {
                JouerLaTete(etat, photo, tete!, t, servis, physique, arbitre, evenements);
                return;
            }
            while (premiers.Count > 0 && partMin <= partDeSortie)
            {
                // L'égalité se tranche ici seulement : ni un joueur rencontré plus tôt, ni une sortie qui passe devant,
                // ne doivent coûter un tirage au flux « physique » (défaut relevé par le CTO à la relecture de 1.4a).
                int premier = Departager(etat, GardiensDAbord(etat, premiers), physique);
                double instant = partMin * t.Duree;
                double longueur = Distance(t.X0, t.Y0, t.X1, t.Y1);
                // Lot 36 (R246), éteinte dans le jeu : le défenseur qui voit passer une passe au sol ne la touche pas à coup sûr. Manquée, la
                // passe continue : on cherche le contact suivant sur le même tronçon (un autre joueur, ou le même plus tard : jamais, il est écarté).
                if (Lot36.InterceptionsManquees && LeDefenseurLaisseFiler(etat, photo, premier, t, partMin, physique))
                {
                    peut[premier] = false;
                    ChercherLesPremiers();
                    continue;
                }
                b.X = t.X0 + partMin * (t.X1 - t.X0);
                b.Y = t.Y0 + partMin * (t.Y1 - t.Y0);
                b.Hauteur = t.EnLAir ? PlusGrand(0.0, t.H0 + t.Vz0 * instant - _gravite * instant * instant / 2.0) : 0.0;
                // La « vitesse du ballon » de R59 est sa vitesse horizontale au point du contact (R12, « à l'intérieur d'un pas »).
                double vitesse = t.EnLAir
                    ? (t.Duree > 0.0 ? longueur / t.Duree : 0.0)
                    : t.VitesseA(partMin * longueur);
                // Sa direction est celle du tronçon : le ballon raté la garde (R59, « Le raté physique »).
                double dirX = longueur > 0.0 ? (t.X1 - t.X0) / longueur : 0.0, dirY = longueur > 0.0 ? (t.Y1 - t.Y0) / longueur : 0.0;
                Toucher(etat, photo, premier, vitesse, dirX, dirY, true, servis, physique, evenements);
                return;
            }
            if (sortie is (string ligne, double x, double y, double partie))
            {
                double instant = partie * t.Duree;
                double hauteur = t.EnLAir ? PlusGrand(0.0, t.H0 + t.Vz0 * instant - _gravite * instant * instant / 2.0) : 0.0;
                // R63, R91 : le ballon mort est déclaré au point de la ligne franchi, mais il ne s'y fige plus : il
                // garde la position et la vitesse de la fin de ce pas, et continue sa course hors du terrain.
                Sortir(etat, ligne, x, y, hauteur, evenements, fin);
                return;
            }
        }
        Poser(b, fin);
    }

    /// <summary>
    /// R58, « Contact d'un joueur surpris par la frappe » (tâche 2.2, étape 3, point 43) : le rayon de contact d'un joueur de
    /// champ. Après une frappe (passe, centre, dégagement ; pas un tir), un joueur est surpris tant que R57 ne le laisse pas
    /// encore changer de cible pour cette frappe : même test, même réaction (tâche 2.2e : reaction_moyenne + reaction_ecart
    /// × (1 − 2 n(anticipation)), 7 pas à 50), le pas de la frappe comptant pour le premier. Surpris, il ne touche que le ballon passé à « controle.rayon_surpris » de
    /// lui (dans ses jambes) ; sinon, « controle.rayon ». Jamais surpris : le partenaire visé, le passeur. Le gardien
    /// provisoire n'y passe pas : il prend le ballon par R70, à sa portée.
    /// Pourquoi : la passe part du pied du porteur, et un joueur collé à lui (à moins d'1 m) avait le ballon « à portée » au
    /// premier pas, même joué dans son dos. Un vrai défenseur n'a pas le temps de réagir à une passe qui part à côté de lui.
    /// </summary>
    private double RayonDeContact(EtatDuMatch etat, PhotoDeLInstant photo, int rang)
    {
        if (_frappe is not { } frappe || frappe.Tir != null || frappe.Genre == "tir") return _controleRayon;
        JoueurSurLeTerrain j = etat.Joueurs[rang];
        if (ReferenceEquals(j, frappe.Vise) || ReferenceEquals(j, frappe.Passeur)) return _controleRayon;
        // R105 : celui qui a anticipé juste attendait cette passe ; il n'est pas surpris.
        if (AnticipeJuste(etat, j)) return _controleRayon;
        // R221, 4 (lot 20, éteinte dans le jeu) : celui qui dispute la réception est parti avec la passe ; il n'est pas surpris.
        if (EstLeDisputeur(etat, j)) return _controleRayon;
        // R265 (lot 46, éteinte dans le jeu) : celui qui presse le passeur lit sa passe au sol ; il n'est pas surpris.
        if (Lot46.PresseurNonSurpris && ReferenceEquals(j, frappe.Presseur)) return _controleRayon;
        return ResteDeReaction(photo.Joueurs[rang], PasEcoulesDepuis(etat.Pas, frappe.Pas)) > 0.0 ? _controleRayonSurpris : _controleRayon;
    }

    /// <summary>
    /// R105, « juste », au pas de la frappe (tâche 2.2i) : c'est la Physique qui dit si un défenseur « en anticipation »
    /// a eu raison. Si la frappe est la passe qu'il attendait (une passe au sol de P dont le partenaire visé est X :
    /// MarqueDAnticipation.EstLaPasseAttendue), elle écrit dans sa marque le pas de cette frappe. Rien n'est tiré.
    /// La marque est posée et levée par la Décision ; la Physique n'y écrit que ce fait.
    /// </summary>
    private static void JugerLesAnticipations(EtatDuMatch etat, FrappeEnCours frappe)
    {
        if (etat.AnticipationDeA is { PasDeLaFrappe: null } a && a.EstLaPasseAttendue(frappe)) etat.AnticipationDeA = a with { PasDeLaFrappe = frappe.Pas };
        if (etat.AnticipationDeB is { PasDeLaFrappe: null } b && b.EstLaPasseAttendue(frappe)) etat.AnticipationDeB = b with { PasDeLaFrappe = frappe.Pas };
    }

    /// <summary>
    /// R105, « juste » : vrai si ce joueur porte la marque « en anticipation » et que la frappe EN COURS est la passe
    /// qu'il attendait. Pour cette trajectoire et pour elle seule (au premier contact la frappe est close), il reçoit le
    /// traitement du partenaire visé (tâche 2.2h) : reste de réaction nul (R57), pas surpris (R58), manque de
    /// préparation nul (R59, cause 4). Tout le reste de R57 à R59 s'applique à lui sans retouche : il TENTE l'interception.
    /// </summary>
    private bool AnticipeJuste(EtatDuMatch etat, JoueurSurLeTerrain j) =>
        _frappe is { } frappe && etat.AnticipationDe(j.Equipe) is { } m && ReferenceEquals(m.Joueur, j) && m.PasDeLaFrappe == frappe.Pas
        && m.EstLaPasseAttendue(frappe);

    /// <summary>
    /// R57 et R58, tâche 2.2e : ce qu'il reste de la réaction d'un joueur « pasEcoules » pas après la frappe, la déviation
    /// ou le début de la trajectoire en cours (zéro dès le pas P0 + N). Un seul calcul pour la course au ballon et pour
    /// le joueur surpris : R58 dit « même test, même réaction ».
    /// </summary>
    internal double ResteDeReaction(JoueurVu j, long pasEcoules) =>
        TempsDeReaction.Reste(ReactionDe(j), pasEcoules, DureeDuPas);

    /// <summary>
    /// R57, « Le temps de réaction », en secondes. R71, R73 (« Réaction du gardien provisoire dans R57 ») : le gardien
    /// provisoire ne lit pas son attribut, son anticipation vaut « gardien_provisoire.niveau », comme tous ses attributs
    /// et comme le passeur le lit déjà côté Décision (retouche (b) du CTO sur la tâche 2.2f).
    /// </summary>
    internal double ReactionDe(JoueurVu j) =>
        TempsDeReaction.EnSecondes(_reactionMoyenne, _reactionEcart, _modele.AnticipationLue(j));

    /// <summary>
    /// R58 (test 4 de la tâche 2.2e) : le rayon de contact d'un joueur de champ, la frappe ayant eu lieu « pasEcoules » pas
    /// plus tôt, pour la fonction du rayon seule.
    /// </summary>
    public double RayonDeContactApres(JoueurVu j, long pasEcoules) =>
        ResteDeReaction(j, pasEcoules) > 0.0 ? _controleRayonSurpris : _controleRayon;

    private static double Distance(double x0, double y0, double x1, double y1) =>
        Maths.Racine((x1 - x0) * (x1 - x0) + (y1 - y0) * (y1 - y0));

    /// <summary>
    /// La part du tronçon (de 0 à 1) où le ballon arrive pour la première fois à « rayon » ou moins du
    /// point (px ; py) en étant à « hauteurMax » ou moins : « controle.rayon » et la hauteur du pied pour un
    /// joueur de champ (R15, R58), « gardien_provisoire.portee » et 2,44 m pour le gardien provisoire (R70) ;
    /// rien s'il n'y passe pas. En l'air, la hauteur suit la gravité : trop haut à l'entrée du cercle, le
    /// ballon peut encore y redescendre.
    /// </summary>
    internal double? PremierContact(Troncon t, double px, double py, double rayon, double hauteurMax) =>
        // Lot 18 (R219) : le calcul vit dans l'état commun, un seul exemplaire que le centreur lit aussi ; mêmes opérations, au bit près.
        ContactsDuVol.PremierContact(PourLesContacts(t), _gravite, px, py, rayon, hauteurMax);

    /// <summary>
    /// Égalité stricte entre les joueurs « exAequo » (au moins un), tous aussi près ou aussi tôt les uns que les
    /// autres (Notations). Dans chaque équipe, le plus petit numéro ; puis, s'il reste un joueur de chaque
    /// équipe, UN tirage U du flux « physique » (moins de 0,5 : équipe A). Sans égalité entre équipes, aucun tirage.
    /// À n'appeler que lorsque le contact a vraiment lieu.
    /// </summary>
    private static int Departager(EtatDuMatch etat, IReadOnlyList<int> exAequo, Hasard physique)
    {
        int deA = -1, deB = -1;
        foreach (int i in exAequo)
        {
            JoueurSurLeTerrain j = etat.Joueurs[i];
            if (j.Equipe == Evenement.EquipeA) { if (deA < 0 || j.Numero < etat.Joueurs[deA].Numero) deA = i; }
            else if (deB < 0 || j.Numero < etat.Joueurs[deB].Numero) deB = i;
        }
        if (deA < 0) return deB;
        if (deB < 0) return deA;
        return physique.Unite() < 0.5 ? deA : deB;
    }

    /// <summary>R1, opération 6 : quand la prise du gardien provisoire et un autre contact tombent au même point, le gardien passe avant.</summary>
    private static IReadOnlyList<int> GardiensDAbord(EtatDuMatch etat, List<int> exAequo)
    {
        if (exAequo.Count < 2) return exAequo;
        List<int> gardiens = exAequo.Where(i => etat.Joueurs[i].EstGardien).ToList();
        return gardiens.Count > 0 ? gardiens : exAequo;
    }

    /// <summary>
    /// Le joueur « rang » touche le ballon, posé au point du contact : hors-jeu s'il était signalé (R62),
    /// sinon tentative de contrôle (R58, R59), issue de la frappe en cours (R60), possession (R17).
    /// « vitesse » : la vitesse horizontale du ballon au point du contact, dans la direction (dirX ; dirY), de longueur 1 ;
    /// « enMouvement » faux : ballon à l'arrêt.
    /// R59, tâche 2.2g : la chance de rater se calcule dans LeControle.cs. Tirages du flux « physique » : U (réussi si
    /// U &lt; 1 − q), puis z (déviation du ballon) seulement si le contrôle est raté. Aucun tirage pour un ballon à
    /// l'arrêt (toujours pris, point 46 d) ni pour le gardien provisoire, qui prend le ballon par R70 : ligne
    /// « controle » (reussi), issue de la frappe comme un contrôle réussi (R60), possession de cause « gardien ».
    /// </summary>
    private void Toucher(EtatDuMatch etat, PhotoDeLInstant photo, int rang, double vitesse, double dirX, double dirY, bool enMouvement, bool[] servis, Hasard physique, List<Evenement> evenements)
    {
        if (ControleALAncienne != null)
        {
            ToucherALAncienne(ControleALAncienne, etat, photo, rang, vitesse, enMouvement, servis, physique, evenements);
            return;
        }
        JoueurSurLeTerrain j = etat.Joueurs[rang];
        BallonSurLeTerrain b = etat.Ballon;
        Frappe? frappe = _frappe;
        if (frappe != null)
            foreach ((JoueurSurLeTerrain signale, double x, double y) in frappe.Signales)
                if (ReferenceEquals(signale, j))
                {
                    HorsJeu(etat, frappe, j, x, y, evenements);
                    return;
                }

        servis[rang] = true;
        j.DernierGeste = ListeDActions.Controler;
        bool adverse = enMouvement && _dernierToucheur != null && _dernierToucheur.Equipe != j.Equipe;
        bool vise = frappe != null && ReferenceEquals(j, frappe.Vise);
        // R35, positions d'après l'opération 4 (inchangé).
        double pression = Pression(j.Equipe, j.X, j.Y, i => (etat.Joueurs[i].Equipe, etat.Joueurs[i].EstGardien, etat.Joueurs[i].X, etat.Joueurs[i].Y), etat.Joueurs.Count);
        bool reussi = true;
        double z = 0.0;
        ChanceDeRater chance = ChanceDeRater.SansTirage;
        double difficulteDuBallon = 0.0;
        if (!j.EstGardien && enMouvement)
        {
            // P0 : le pas de la frappe ou du début de la trajectoire en cours (le même que R57).
            // R105 : le manque de celui qui a anticipé juste vaut 0, comme pour le partenaire visé.
            // R221, 4 (lot 20, éteinte dans le jeu) : de même pour celui qui dispute la réception.
            double manque = ManqueDePreparation(photo.Joueurs[rang], PasEcoulesDepuis(etat.Pas, _pasDeLaTrajectoire), vise || AnticipeJuste(etat, j) || EstLeDisputeur(etat, j));
            chance = ChanceDeRaterUnControle(vitesse, b.Hauteur, pression, manque, photo.Joueurs[rang].Attribut("controle"));
            // R221, 5 : le visé qui contrôle avec le disputeur à « tacle.distance » de lui : une chance de rater de plus.
            if (vise && ChanceDeLaDispute(etat, photo, rang) is double dispute) chance = AvecLaDispute(chance, dispute);
            // Lot 58 (R286, R287, éteintes dans le jeu) : la difficulté du ballon (vitesse, hauteur, pression ; corner centré : entière) relève la chance de rater (LeLot58.cs). Aucun tirage de plus.
            if (Lot58.LeBallonViteEtHautNeSeControlePas || Lot58.LeGesteSuivantNEstPasParfait)
            {
                bool corner = frappe is { Genre: "centre" } && frappe.Remise == SortesDeRemise.Corner;
                difficulteDuBallon = DifficulteDuBallon(vitesse, b.Hauteur, _controleHauteurRebond, pression, corner, _controleDurVitesseMin, _controleDurVitessePleine);
                chance = AvecLeBallonDurSiLaRegleJoue(chance, difficulteDuBallon);
            }
            // Situations de test et tests seulement : U et z imposés au premier contrôle avec tirage ; le flux n'est alors pas lu.
            if (TiragesDuPremierControle is (double uImpose, double zImpose))
            {
                TiragesDuPremierControle = null;
                reussi = uImpose < 1.0 - chance.Q;
                z = zImpose;
            }
            else
            {
                reussi = physique.Unite() < 1.0 - chance.Q;
                if (!reussi) z = physique.NormalePlafonnee();
            }
        }

        evenements.Add(new Evenement
        {
            Pas = etat.Pas,
            Genre = "controle",
            Joueur = j.Numero,
            Equipe = j.Equipe,
            Position = Geometrie.EnCentimetres(j.X, j.Y),
            Issue = reussi ? "reussi" : "rate",
            ChampsPropres = new[]
            {
                new Champ("nature", Valeur.De(!enMouvement || _dernierToucheur == null ? "ballon_libre" : adverse ? "interception" : "reception")),
                // Tâche 2.2g : ce que le moteur a lu au point du contact (modèle de données, 6.4). Vitesse et hauteur au
                // centième, comme les longueurs du journal ; les trois parts au dix-millième (0,005 doit se lire).
                new Champ("vise", Valeur.De(vise)),
                new Champ("vitesse", Valeur.Fixe(Maths.Arrondir(vitesse * 100.0), 2)),
                new Champ("hauteur", Valeur.Fixe(Maths.Arrondir(b.Hauteur * 100.0), 2)),
                new Champ("pression", Valeur.Fixe(Maths.Arrondir(pression * 10000.0), 4)),
                new Champ("surprise", Valeur.Fixe(Maths.Arrondir(chance.Surprise * 10000.0), 4)),
                new Champ("chance_rate", Valeur.Fixe(Maths.Arrondir(chance.Q * 10000.0), 4)),
                new Champ("cause", Valeur.De(chance.Cause)),
            },
        });

        bool passeAdverse = frappe != null && frappe.Passeur.Equipe != j.Equipe;
        if (frappe != null)
        {
            // R60 : l'issue est fixée par le premier joueur qui touche le ballon après la frappe.
            evenements.Add(LigneDeLaFrappe(etat, frappe, passeAdverse ? (reussi ? "interceptee" : "contree") : "recue", b.X, b.Y, j));
            _frappe = null;
        }

        _dernierToucheur = j;
        _contactDuDernierToucheur = reussi ? CompteursDuLot15.ContactAutre : CompteursDuLot15.ContactControleRate;
        _pasDuDernierContact = etat.Pas;
        if (reussi)
        {
            // Lot 58 (R287, éteinte dans le jeu) : ce que le receveur garde de la difficulté de son contrôle pour son geste suivant (LeLot58.cs).
            if (!j.EstGardien && enMouvement) NoterLeControleDifficile(etat, rang, difficulteDuBallon, frappe is { Trajectoire: "lobee" }, pression);
            Obtenir(etat, j, j.EstGardien ? "gardien" : passeAdverse ? "interception" : "ballon_libre", evenements);
            return;
        }

        // R59, « Le raté physique » : le ballon reste libre au point du contact, au sol, et roule dans sa direction,
        // ralenti et dévié. Il parcourt son premier segment au pas suivant. C'est une nouvelle trajectoire (P0 de R57).
        _controlesRates[rang] = etat.Pas;
        _pasDeLaTrajectoire = etat.Pas;
        // R242 (lot 33, éteinte dans le jeu) : un centre que l'adversaire rate au contrôle est contré, pas posé : le ballon touche son corps au bord
        // de son cercle de jeu et repart par la collision (LeBallonContre.cs) au lieu de « controle.vitesse_gardee » et de la déviation z.
        // R273 (lot 51, éteinte dans le jeu) : un défenseur dans sa surface qui rate le contrôle d'une passe ou d'un centre de l'adversaire dévie le ballon comme un corps en mouvement, avec sa vitesse (LeLot51.cs).
        if (passeAdverse && CorpsEnMouvementDansSaSurface(etat, j))
            (b.Vx, b.Vy) = VitesseApresUnCorpsEnMouvement(vitesse * dirX, vitesse * dirY, j.Vx, j.Vy, b.X - j.X, b.Y - j.Y, _restitutionDuCorps);
        else if (Lot33.BallonContreDevie && passeAdverse && frappe!.Genre == "centre")
            (b.Vx, b.Vy) = VitesseApresLeCorps(vitesse * dirX, vitesse * dirY, b.X - j.X, b.Y - j.Y, _restitutionDuCorps);
        else
            (b.Vx, b.Vy) = VitesseApresUnControleRate(vitesse * dirX, vitesse * dirY, z);
        b.Hauteur = 0.0;
        b.Vz = 0.0;
    }

    /// <summary>Le ballon devient « tenu » par ce joueur ; R17 : un événement « possession » si l'équipe en possession change.</summary>
    private void Obtenir(EtatDuMatch etat, JoueurSurLeTerrain j, string cause, List<Evenement> evenements)
    {
        // Chantier 2, compteur (e), hors journal : un ballon pris par un gardien sorti le chercher (R138, R70).
        if (j.EstGardien && j.DernierMotif == ModeleDuTir.MotifSortieDuGardien) CompteursDuTirEtDuGardien.BallonsPrisEnSortie++;
        BallonSurLeTerrain b = etat.Ballon;
        b.Etat = BallonSurLeTerrain.Tenu;
        b.Porteur = j;
        b.X = j.X;
        b.Y = j.Y;
        b.Hauteur = 0.0;
        b.Vx = 0.0;
        b.Vy = 0.0;
        b.Vz = 0.0;
        b.Retombees = 0;
        _dernierToucheur = j;
        _contactDuDernierToucheur = CompteursDuLot15.ContactAutre;
        _pasDuDernierContact = etat.Pas;
        etat.Obtention = new ObtentionDuBallon(j, etat.Pas, j.X, j.Y);
        if (etat.Possession != j.Equipe)
        {
            evenements.Add(LigneDePossession(etat, j, cause));
            etat.Possession = j.Equipe;
        }
        NoterLePorteur(j);
    }

    private Evenement LigneDePossession(EtatDuMatch etat, JoueurSurLeTerrain? joueur, string cause, string? equipe = null, (double X, double Y)? lieu = null)
    {
        (double x, double y) = lieu ?? (etat.Ballon.X, etat.Ballon.Y);
        string gagnante = joueur?.Equipe ?? equipe!;
        JoueurSurLeTerrain? perdant = gagnante == Evenement.EquipeA ? _dernierPorteurDeB : _dernierPorteurDeA;
        return new Evenement
        {
            Pas = etat.Pas,
            Genre = "possession",
            Joueur = joueur?.Numero,
            Equipe = gagnante,
            Position = Geometrie.EnCentimetres(x, y),
            Issue = cause,
            ChampsPropres = new[]
            {
                new Champ("perdue_par", Valeur.EntierOuNul(perdant?.Numero)),
            },
        };
    }

    /// <summary>La ligne « passe », « centre » ou « degagement », écrite quand son issue est connue (R60).</summary>
    private static Evenement LigneDeLaFrappe(EtatDuMatch etat, Frappe f, string issue, double arriveeX, double arriveeY, JoueurSurLeTerrain? touchePar)
    {
        var champs = new List<Champ>();
        if (f.Genre == "passe") champs.Add(new Champ("vise", Valeur.EntierOuNul(f.Vise?.Numero)));
        champs.Add(new Champ("point_vise", Valeur.Point(Geometrie.EnCentimetres(f.PointX, f.PointY))));
        champs.Add(new Champ("trajectoire", Valeur.De(f.Trajectoire)));
        champs.Add(new Champ("remise", Valeur.De(f.Remise)));
        champs.Add(new Champ("arrivee", Valeur.Point(Geometrie.EnCentimetres(arriveeX, arriveeY))));
        champs.Add(new Champ("touche_par", touchePar == null
            ? Valeur.Nul
            : Valeur.Objet(new[] { new Champ("equipe", Valeur.De(touchePar.Equipe)), new Champ("numero", Valeur.De(touchePar.Numero)) })));
        champs.Add(new Champ("pas_fin", Valeur.De(etat.Pas)));
        return new Evenement
        {
            Pas = f.Pas,
            Genre = f.Genre,
            Joueur = f.Passeur.Numero,
            Equipe = f.Passeur.Equipe,
            Position = Geometrie.EnCentimetres(f.X0, f.Y0),
            Issue = issue,
            ChampsPropres = champs,
        };
    }
}
