using Jeu.Match.Agents.Etat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Decision;

/// <summary>Une option du porteur et sa note (R32, R36) : pour les tests, et pour expliquer un choix.
/// « Partenaire » : le numéro visé par une passe ; (U ; V) : le point D dans le repère de l'équipe.</summary>
public sealed record NoteDOption(string Option, int? Partenaire, double U, double V, double Reussite, double Note);

/// <summary>
/// LA DÉCISION DU PORTEUR, tâche 1.4c1 (spécification, section F, R31 à R50 ; R68 et R71 pour le gardien
/// provisoire). Le porteur ne rend qu'une intention : un geste de la liste d'actions. Ce que le geste
/// devient (erreur, vitesse, contrôle, issue) est l'affaire de la Physique.
///
/// QUAND il décide (R31) : « controle.delai » pas après avoir obtenu le ballon, puis tous les
/// « decision.periode » pas. Au pas qui suit l'obtention, il rend TEMPORISER (trou signalé par
/// `design-technique`, proposition appliquée) : la Physique le fait alors temporiser là où il a obtenu le
/// ballon, motif « temporisation ». Sur une remise en jeu, le tireur décide aussitôt (R50, R67). Le gardien
/// provisoire décide « gardien_provisoire.delai_relance » pas après l'obtention (R71).
///
/// LE HASARD : seul le flux « decision » est lu, et seulement par le porteur, au pas d'une vraie décision.
/// Pour chaque option ÉVALUÉE, dans l'ordre de R32, deux tirages U : Ua puis Ub (R48), même quand la
/// pression est nulle. Ordre des options : passes au sol vers les partenaires vus (numéros croissants) ;
/// passes lobées vers les mêmes (si d ≥ « passe.lobee_distance_min ») ; tir ; centre ; conduite vers le but,
/// à droite, à gauche ; dégagement ; temporisation. Une option écartée par sa condition ne tire rien. Le
/// TEMPORISER de l'attente, la passe au partenaire le plus proche (R50) et le dégagement du gardien sans
/// partenaire vu (R71) ne tirent rien non plus. Depuis la tâche 2.3c, le dribble (R47) s'évalue entre les conduites et
/// le dégagement ; « Partenaire » de sa note porte alors le numéro de l'adversaire X.
///
/// Quel réglage tactique change quel comportement (un test par ligne, tests/Match.Agents.Decision) :
/// - curseur « risque_passe » → le poids du risque d'une passe (R36, S13) ;
/// - curseur « longueur_passe » et consigne « relance.type » → le bonus des passes longues ou courtes (R39, S14) ;
/// - consigne « dernier_tiers.tirs_de_loin » → ce que le tireur croit possible de loin (R41, S18), et jusqu'où il tire
///   faute de mieux (R113 (d), S59 variante « cran-1 », TirerDeLoin.cs) ;
/// - curseurs « tir », « centre », « conduite » → le bonus de l'option du même nom (R41, R43, R44 ; S19).
/// Les curseurs sont lus dans le rôle de la phase (R19) : « relance » ou « attaque_placee ».
///
/// Lot 15 (2026-12-23, éteint par défaut ; le code est dans Lot15.cs) : au cas « remise », R202 : le penalty n'a qu'une
/// option, TIRER, colonne tirée dans le flux « decision » ; R205 : sur corner, un centre vers chaque point d'arrivée ;
/// R207 : sur un coup franc de faute proche, le tir direct est noté en plus des passes ; R209 : un centre par point
/// d'arrivée, hors-jeu appliqué. Le tireur prend la meilleure note : aucune part de tirs ou de centres n'est imposée.
/// </summary>
public sealed partial class DecisionDesJoueurs
{
    /// <summary>Demi-largeur du but (spécification, « Le terrain ») : une donnée fixe du terrain, pas une valeur de réglage.</summary>
    public const double DemiLargeurDuBut = 3.66;

    /// <summary>
    /// La durée d'un pas, en secondes : dix pas par seconde, une constante du moteur et non un réglage (comme
    /// « PhysiqueDuPas.DureeDuPas », que la Décision n'a pas le droit de lire ; un test compare les deux).
    /// L'usure de la temporisation (sous R45) s'en sert pour passer des pas aux secondes.
    /// </summary>
    public const double DureeDuPas = 0.1;

    public const string OptionPasseAuSol = "passe_sol", OptionPasseLobee = "passe_lobee", OptionTir = "tir", OptionCentre = "centre",
        OptionConduiteBut = "conduite_but", OptionConduiteDroite = "conduite_droite", OptionConduiteGauche = "conduite_gauche",
        OptionDegagement = "degagement", OptionTemporisation = "temporisation";

    private const string RemiseTouche = "touche", RemiseSixMetres = "six_metres";
    private const double DegresEnRadians = Maths.Pi / 180.0;

    /// <summary>Ce que le porteur sait de la scène, dans le repère de son équipe (u ; v).</summary>
    private sealed class Scene
    {
        public required Equipe Equipe { get; init; }
        /// <summary>La photo du pas : R47 y lit les adversaires (attributs, délai de R84).</summary>
        public required PhotoDeLInstant Photo { get; init; }
        public required int Sens { get; init; }
        public required JoueurVu Porteur { get; init; }
        public required double U { get; init; }
        public required double V { get; init; }
        public required string Phase { get; init; }
        public required bool Gardien { get; init; }
        public required double Pression { get; init; }
        public required List<(JoueurVu Joueur, double U, double V)> Partenaires { get; init; }
        public required List<(double U, double V, bool Gardien)> Adversaires { get; init; }
        /// <summary>Tâche 2.2f : les mêmes adversaires, tels que le passeur les juge pour une ligne de passe (réaction, course).</summary>
        public required List<AdversaireDeLaLigne> AdversairesDeLaLigne { get; init; }
        public required string? Remise { get; init; }
        /// <summary>R42, lu sur la photo du pas : la largeur v du point qu'il viserait s'il tirait.</summary>
        public required double VDuTir { get; init; }
        /// <summary>Chantier 3 (Π) : ce que la défense projetée lit de cette scène, calculé au premier besoin (ValeurDuJeu.cs).</summary>
        public Projection? Projection { get; set; }
        /// <summary>Chantier 3, réduction (c) : la valeur de la perte là où est le porteur, calculée au premier besoin.</summary>
        public double? PerteAuPorteur { get; set; }
        /// <summary>
        /// R164 (lot « valeur de la possession »), réduction (a) : les valeurs V_k déjà calculées sur cette scène, par joueur,
        /// lieu, temps, k, et ce qui change Π (le porteur garde, l'adversaire exclu). Un dictionnaire trié : jamais parcouru.
        /// </summary>
        public SortedDictionary<(int Numero, double U, double V, double T, int K, bool Garde, int Exclu), ValeurGardee>? Valeurs { get; set; }
        /// <summary>Reprise du 2026-12-21 (DP1) : le défenseur du duel prévu « comme le moteur », cherché au premier besoin (LeDuelPrevu.cs).</summary>
        public DefenseurDuDuel? DefenseurDuDuel { get; set; }
        public bool DefenseurDuDuelCherche { get; set; }
        /// <summary>Lot 18 (R219) : les joueurs tels que la partie A les lit, calculés au premier centre évalué (LaValeurDuCentre.cs).</summary>
        public JoueurDuVol[]? JoueursDuVol { get; set; }
    }

    // ------------------------------------------------------------------ ce qui s'offre aux tests

    /// <summary>
    /// Les notes des options du porteur sur cette photo, dans l'ordre de R32. Sans « flux », aucune note ne
    /// porte de bruit (R48) et rien n'est tiré : c'est ce que les tests comparent aux calculs de la
    /// spécification. Ne change rien à l'état de la Décision, sauf la préparation du pas.
    /// </summary>
    public IReadOnlyList<NoteDOption> NotesDuPorteur(PhotoDeLInstant photo, JoueurVu porteur, Hasard? flux = null)
    {
        Preparer(photo);
        Scene s = Regarder(photo, porteur);
        return Evaluer(s, seulementLesPasses: s.Gardien || s.Remise != null && s.Partenaires.Count > 0, flux, PasDePossession(photo));
    }

    /// <summary>R42 : le point visé d'un tir de ce joueur sur cette photo, [y ; h] comme dans le journal (y du repère du terrain).</summary>
    public (double Y, double H) PointViseDuTir(PhotoDeLInstant photo, JoueurVu tireur)
    {
        int sens = photo.SensDe(tireur.Equipe);
        return (Y(sens, VDuPointVise(photo, tireur.Equipe, sens)), _p.TirHauteurVisee);
    }

    // ------------------------------------------------------------------ R31 : quand le porteur décide

    /// <summary>Le geste du porteur à ce pas, ou rien : entre deux décisions, la Physique poursuit sa conduite ou sa temporisation (R31, R61).</summary>
    private Geste? GesteDuPorteur(PhotoDeLInstant photo, JoueurVu porteur, Hasard flux)
    {
        int avant = Chrono(CompteursDeLaValeurDeLaPossession.TempsDeLaDecision);
        _viseesGagnantes.Clear();   // C3 : la mémoire des visées gagnantes ne vit que le temps d'une décision.
        Geste? geste = LeGesteDuPorteur(photo, porteur, flux);
        Chrono(avant);
        return geste;
    }

    private Geste? LeGesteDuPorteur(PhotoDeLInstant photo, JoueurVu porteur, Hasard flux)
    {
        long attente = PasDePossession(photo);
        Scene s = Regarder(photo, porteur);

        // Lot 15 (éteint dans le jeu) : le penalty se tire (R202), le corner se centre vers un point d'arrivée (R205).
        if (s.Remise != null && GesteDeRemiseDuLot15(s, flux) is Geste fixe) return fixe;
        if (s.Remise != null && s.Partenaires.Count > 0)
        {
            // R50, R67 : le tireur décide aussitôt ; il n'évalue que les passes. R71 : le gardien fait de même sur un six mètres.
            return Decider(s, seulementLesPasses: true, flux, attente, CasRemise, () => PasseAuPlusProche(s, photo), RepliPasseAuPlusProche);
        }
        if (s.Gardien)
        {
            // R71 : une seule décision, « gardien_provisoire.delai_relance » pas après l'obtention ; elle aboutit
            // toujours à une frappe. Si la Physique la refusait, il réessaierait à la période suivante plutôt que de garder le ballon sans fin.
            if (attente < _p.GardienDelaiRelance || (attente - _p.GardienDelaiRelance) % _p.Periode != 0) return null;
            return Decider(s, seulementLesPasses: true, flux, attente, CasGardien, () => Degager(s), OptionDegagement);
        }
        // R227 (lot 25, éteinte dans le jeu) : dans sa surface, pressé, le joueur qui vient de contrôler un centre ou un ballon
        // en l'air le dégage au pas qui suit, au lieu de temporiser (LeDegagementDePremiere.cs).
        if (DegagerDePremiere(s, photo, attente) is Geste dePremiere) return dePremiere;
        // Retouche (d) du 2026-12-15 (CTO) : un geste imposé par une situation de test compte comme la décision de son pas ;
        // le calendrier repart de lui (R31), et rien ne remplace avant « decision.periode » pas ce que ce geste a lancé
        // (R84 : la conduite vers D dure « jusqu'à sa décision suivante »). Jamais dans un match : la photo n'en dit rien.
        // R155 (chantier 4, éteinte dans le jeu : la photo n'en dit alors rien) : le porteur dont la conduite a été arrêtée
        // par un corps décide au pas suivant, sans « controle.delai », puis à chaque période ; le calendrier repart de là.
        if (photo.PasDeLaConduiteBloquee is long bloquee && !(photo.PasDuGesteImpose is long plusRecent && plusRecent > bloquee))
        {
            long depuis = photo.Pas - bloquee;
            if (depuis < 0 || depuis % _p.Periode != 0) return null;
            return Decider(s, seulementLesPasses: false, flux, attente, CasJeu);
        }
        if (photo.PasDuGesteImpose is long impose)
        {
            long ecoules = photo.Pas + 1 - impose;
            if (ecoules <= 0 || ecoules % _p.Periode != 0) return null;
            return Decider(s, seulementLesPasses: false, flux, attente, CasGesteImpose);
        }
        // R31 : pendant « controle.delai », il temporise là où il a obtenu le ballon ; TEMPORISER se donne une
        // fois, au pas qui suit l'obtention, et la Physique poursuit (R87, trou signalé par `design-technique`).
        if (attente < _p.ControleDelai) return attente == 1 ? new Geste("TEMPORISER", Valeur.ObjetVide) : null;
        if ((attente - _p.ControleDelai) % _p.Periode != 0) return null;
        // Chantier 1, compteur (c), hors journal : la pression à la première décision du receveur d'une passe au sol.
        if (attente == _p.ControleDelai) CompterLaPremiereDecision(photo, porteur, s.Pression);
        return Decider(s, seulementLesPasses: false, flux, attente, CasJeu);
    }

    /// <summary>
    /// Précision sous R31 (2026-12-12) : le nombre de pas écoulés, au pas de la décision, depuis le pas où le
    /// porteur a obtenu le ballon. L'État ne garde ce pas que tant qu'il tient le ballon sans interruption ; il
    /// le remplace dès qu'un autre joueur l'obtient, ou que le ballon cesse d'être tenu. Sans obtention connue
    /// (photo fabriquée à la main), le porteur est compté comme venant d'obtenir le ballon.
    /// </summary>
    private static long PasDePossession(PhotoDeLInstant photo) => photo.Pas + 1 - (photo.Obtention?.Pas ?? photo.Pas);

    // ------------------------------------------------------------------ la scène (R33, R35, R62)

    private Scene Regarder(PhotoDeLInstant photo, JoueurVu porteur)
    {
        Equipe e = Trouver(porteur.Equipe);
        int sens = photo.SensDe(e.Nom);
        double pu = U(sens, porteur.X), pv = V(sens, porteur.Y);
        var partenaires = new List<(JoueurVu, double, double)>();
        var adversaires = new List<(double, double, bool)>();
        var adversairesDeLaLigne = new List<AdversaireDeLaLigne>();
        foreach (JoueurVu j in photo.Joueurs)
        {
            if (j.Equipe != e.Nom)
            {
                adversaires.Add((U(sens, j.X), V(sens, j.Y), j.EstGardien));
                adversairesDeLaLigne.Add(AdversaireLuAvecSonElan(j, U(sens, j.X), V(sens, j.Y), sens));
            }
            else if (j.Numero != porteur.Numero) partenaires.Add((j, U(sens, j.X), V(sens, j.Y)));
        }
        // R71 : ballon en main, le gardien provisoire ne subit aucune pression.
        double pression = porteur.EstGardien ? 0.0 : Pression(new[] { (pu, pv) }, adversaires);
        string phase = _equipeEnPossession == e.Nom && _phase != null ? _phase : PhaseAuDebut(pu);
        string? remise = photo.RemiseAJouer is RemiseAJouerVue r && r.Equipe == porteur.Equipe && r.NumeroDuTireur == porteur.Numero ? r.Sorte : null;
        return new Scene
        {
            Equipe = e, Photo = photo, Sens = sens, Porteur = porteur, U = pu, V = pv, Phase = phase, Gardien = porteur.EstGardien,
            Pression = pression, Partenaires = partenaires, Adversaires = adversaires, AdversairesDeLaLigne = adversairesDeLaLigne, Remise = remise,
            VDuTir = VDuPointVise(photo, e.Nom, sens),
        };
    }

    /// <summary>
    /// R35 : la pression : la somme, sur les adversaires de champ, de (1 − distance / « pression.rayon ») quand ce nombre
    /// est positif ; plafonnée à 1. La distance d'un adversaire est la plus petite de ses distances aux « points » : le
    /// porteur seul pour R35 ; la rencontre W_X et le receveur X pour le terme de réception de R37 (point 98, correction du
    /// 2026-12-15 : un seul exemplaire de la pression dans la Décision ; la Physique garde la sienne pour le contrôle).
    /// </summary>
    private double Pression(IReadOnlyList<(double U, double V)> points, List<(double U, double V, bool Gardien)> adversaires)
    {
        // R135, 8 (chantier 2) : un seul exemplaire de la pression pour la Décision et la Physique, dans le modèle du tir.
        Span<(double, double)> lesPoints = stackalloc (double, double)[points.Count];
        for (int i = 0; i < points.Count; i++) lesPoints[i] = points[i];
        return ModeleDuTir.Pression(_p.PressionRayon, lesPoints, adversaires.Count, i => (!adversaires[i].Gardien, adversaires[i].U, adversaires[i].V));
    }

    /// <summary>R71, R73 : le gardien provisoire a le niveau « gardien_provisoire.niveau » pour tous ses attributs.</summary>
    private double N(Scene s, string attribut) => (s.Gardien ? _p.GardienNiveau : s.Porteur.Attribut(attribut)) / 100.0;

    /// <summary>R19, R71 : le cran d'un curseur dans le rôle de la phase ; le gardien provisoire ne lit pas son rôle (cran 3).</summary>
    private long Cran(Scene s, string curseur)
    {
        if (s.Gardien || !EstDeChamp(s.Porteur)) return 3;
        string role = s.Phase == PhaseRelance ? TactiqueDeLEquipe.RoleRelance : TactiqueDeLEquipe.RoleAttaquePlacee;
        return s.Equipe.Tactique.Curseur(s.Porteur.Emplacement!.Value, role, curseur);
    }

    /// <summary>
    /// R33 : les partenaires vus : les N plus proches (gardien compris) à moins de la portée, rendus par
    /// numéros croissants. À égale distance, le plus petit numéro (Notations). R222 (lot 21, éteinte dans le jeu) :
    /// et, dans le jeu, les partenaires larges et libres à moins de la portée (LeJeuSurLesAiles.cs).
    /// </summary>
    private List<(JoueurVu Joueur, double U, double V)> PartenairesVus(Scene s)
    {
        double vision = N(s, "vision");
        double portee = _p.VisionPorteePlancher + vision * _p.VisionPorteeEtendue;
        int nombre = (int)(_p.VisionOptionsPlancher + (long)(vision * _p.VisionOptionsEtendue));
        List<(JoueurVu Joueur, double U, double V)> vus = s.Partenaires
            .Where(p => Distance(p.U, p.V, s.U, s.V) < portee)
            .OrderBy(p => Distance(p.U, p.V, s.U, s.V)).ThenBy(p => p.Joueur.Numero)
            .Take(nombre < 0 ? 0 : nombre)
            .OrderBy(p => p.Joueur.Numero)
            .ToList();
        // R222, 2 (lot 21, éteinte dans le jeu) : le partenaire large et libre à portée de vue est vu en plus des N plus proches.
        if (!JeuSurLesAilesLu(s)) return vus;
        VoirLesPartenairesLargesEtLibres(s, portee, vus);
        return vus.OrderBy(p => p.Joueur.Numero).ToList();
    }

    /// <summary>R62 pour le porteur de la scène : la limite du hors-jeu d'une passe qui partirait de lui à ce pas.</summary>
    private double LimiteDuHorsJeuDeLaPasse(Scene s) =>
        LimiteDuHorsJeuDeLaPasse(s.U, SortesDeRemise.SansHorsJeu(s.Remise), s.Adversaires.Select(a => a.U));

    /// <summary>
    /// R62, fait par la Décision avec le même test que la Physique, sur le même état (trou signalé par
    /// `design-technique`, proposition appliquée) : la limite au-delà de laquelle un partenaire serait
    /// signalé si la passe partait de « uDepart » à ce pas (repère de l'équipe du passeur ; « usAdversaires » : le u de
    /// chaque adversaire, gardien compris). Infinie s'il n'y a pas de hors-jeu : sur une touche ou un six mètres
    /// (« sansHorsJeu » : R37 n'y écarte personne), ou avec moins de deux adversaires sur le terrain.
    /// Une seule lecture du hors-jeu : le passeur (R37, R50) et le lot de la fermeture des lignes (cycle 2.6, ses menaces)
    /// l'appellent tous les deux (retouche R1 du CTO, 2026-12-16).
    /// </summary>
    private double LimiteDuHorsJeuDeLaPasse(double uDepart, bool sansHorsJeu, IEnumerable<double> usAdversaires)
    {
        if (sansHorsJeu) return double.PositiveInfinity;
        int adversaires = 0;
        double dernier = double.NegativeInfinity, avantDernier = double.NegativeInfinity;
        foreach (double u in usAdversaires)
        {
            adversaires++;
            if (u > dernier) { avantDernier = dernier; dernier = u; }
            else if (u > avantDernier) avantDernier = u;
        }
        if (adversaires < 2) return double.PositiveInfinity;
        double limite = _longueur / 2.0;
        if (uDepart > limite) limite = uDepart;
        if (avantDernier > limite) limite = avantDernier;
        return limite;
    }

    // ------------------------------------------------------------------ R34, R36 : valeur d'un lieu, note

    /// <summary>R34 : V(P), la valeur du point pour l'équipe qui attaque : « valeur.max » × (1 − d / « valeur.portee »)², d étant la distance au centre du but adverse ; jamais sous « valeur.plancher ».</summary>
    private double ValeurDuLieu(double u, double v) => ValeurALaDistance(Distance(u, v, _longueur, 0.0));

    /// <summary>R34 : Vadv(P), la même formule avec la distance au centre de son propre but.</summary>
    private double ValeurAdverse(double u, double v) => ValeurALaDistance(Distance(u, v, 0.0, 0.0));

    private double ValeurALaDistance(double d)
    {
        double part = d > _p.ValeurPortee ? 0.0 : 1.0 - d / _p.ValeurPortee;
        double valeur = _p.ValeurMax * part * part;
        return valeur < _p.ValeurPlancher ? _p.ValeurPlancher : valeur;
    }

    private double BornerP(double p) => Maths.Borner(p, _p.ProbabiliteMin, _p.ProbabiliteMax);

    private static double Borner01(double x) => Maths.Borner(x, 0.0, 1.0);

    private static double Distance(double u0, double v0, double u1, double v1) =>
        Maths.Racine((u1 - u0) * (u1 - u0) + (v1 - v0) * (v1 - v0));

    /// <summary>R36 : V(D) × p − w × (1 − p) × Vadv(E) + bonus.</summary>
    private double Note(double du, double dv, double p, double w, double eu, double ev, double bonus) =>
        ValeurDuLieu(du, dv) * p - w * (1.0 - p) * ValeurAdverse(eu, ev) + bonus;

    // ------------------------------------------------------------------ R32 : les options, dans l'ordre

    /// <summary>
    /// R32 : les options du porteur et leurs notes, dans l'ordre. « prevues », s'il est donné, reçoit pour chaque option,
    /// au même rang, la passe prévue d'une passe au sol (trajectoire et rencontre W, calculées une fois : R104 les relit),
    /// rien pour les autres options.
    /// </summary>
    private List<NoteDOption> Evaluer(Scene s, bool seulementLesPasses, Hasard? flux, long possession, List<PassePrevue?>? prevues = null,
        List<DetailDOption>? details = null)
    {
        var options = new List<NoteDOption>();
        double qualite = N(s, "qualite_decision"), sangFroid = N(s, "sang_froid");
        // R140 (chantier 3, éteinte dans le jeu) : toutes les notes en probabilité de but. Éteinte : R36 à R47, au bit près.
        bool enBut = ValeurDuJeu.UniteDeBut;
        // « details », s'il est donné (notes du porteur, outil de mesure) : au même rang que chaque option, sa note avant le
        // bruit de R48 et la gêne que le porteur a lue. Rien n'en dépend : ni la note, ni le hasard, ni le choix.
        void Ajouter(string option, int? partenaire, double u, double v, double p, double note, PassePrevue? prevue = null,
            double? fermeture = null, double? reception = null, ValeurNotee? valeur = null)
        {
            prevues?.Add(prevue);
            details?.Add(new DetailDOption(note, fermeture, reception, valeur));
            if (flux != null)
            {
                // R48 : Ua puis Ub, deux tirages par option évaluée, dans l'ordre des options. R140 : les deux bruits × e.
                double ua = 2.0 * flux.Unite() - 1.0, ub = 2.0 * flux.Unite() - 1.0;
                note += ua * _note.Bruit * (1.0 - qualite) + ub * _note.BruitPression * s.Pression * (1.0 - sangFroid);
            }
            options.Add(new NoteDOption(option, partenaire, u, v, p, note));
        }

        // --- R37 à R39 : les passes vers les partenaires vus.
        double technique = _p.PasseGainTechnique * (N(s, "passe") - 0.5);
        double w = _p.PoidsRisque * (1.0 - TactiqueDeLEquipe.S(Cran(s, "risque_passe")) * _p.PartRisque);
        // R39 : en phase de relance, la consigne « relance.type » s'ajoute au curseur (R71 : elle vaut aussi pour le gardien provisoire).
        double r = 0.0;
        if (s.Phase == PhaseRelance)
            r = s.Equipe.Tactique.ConsigneEnTexte("relance", "type") switch { "courte" => -1.0, "longue" => 1.0, _ => 0.0 };
        double lg = Maths.Borner(TactiqueDeLEquipe.S(Cran(s, "longueur_passe")) + r, -1.0, 1.0);
        List<(JoueurVu Joueur, double JU, double JV, double U, double V, double D)> cibles = CiblesDesPasses(s);
        // R222 (lot 21, éteinte dans le jeu) : la préférence d'écarter de cette scène ; 0, règle éteinte : les notes d'avant, au bit près.
        double ecarter = PreferenceDEcarter(s, enBut);
        // R236 (lot 29, éteinte dans le jeu) : la fermeture de la ligne au sol vers chaque cible, pour savoir si le ballon doit passer par-dessus.
        double[]? fermetures = Lot29.ChoixDuLob ? new double[cibles.Count] : null;
        int rangDeLaCible = -1;
        foreach ((JoueurVu j, double ju, double jv, double du, double dv, double d) in cibles)
        {
            rangDeLaCible++;
            double p = ReussiteDeLaPasseAuSol(s, j, ju, jv, du, dv, d, technique, out PassePrevue? prevue, out double f, out double recue);
            // R253 (lot 41, éteinte dans le jeu) : la passe au sol que R223 jouera en centre s'estime comme un centre (au plus la réussite des centres réels à ras de terre) ; aucun tirage.
            if (Lot41.CentreEstimeCommeUnCentre && EstUnCentreDeLAilier(s, du, dv)) p = ReussiteDuCentre(p, lobee: false);
            if (fermetures != null) fermetures[rangDeLaCible] = f;
            double aile = PreferenceDuJeuSurLesAiles(s, j, ju, jv, p, ecarter);
            if (!enBut)
            {
                double ancienne = Note(du, dv, p, w, du, dv, BonusDeLongueur(lg, d));
                Ajouter(OptionPasseAuSol, j.Numero, du, dv, p, aile > 0.0 ? ancienne + aile : ancienne, prevue, f, recue);
                continue;
            }
            // R140, 2 ; R141, 2 : le lieu est la rencontre W, E = W.
            double note = NoteEnButDeLaPasseAuSol(s, j, ju, jv, du, dv, p, w, ref prevue, out ValeurNotee valeur) + BonusDeLongueur(lg, d);
            if (aile > 0.0) { note += aile; valeur = valeur with { PreferenceDAile = aile }; }
            Ajouter(OptionPasseAuSol, j.Numero, du, dv, p, note, prevue, f, recue, valeur);
        }
        rangDeLaCible = -1;
        foreach ((JoueurVu j, double ju, double jv, double du, double dv, double d) in cibles)
        {
            rangDeLaCible++;
            if (d < _p.LobeeDistanceMin) continue;
            // R236 (lot 29, éteinte dans le jeu) : une passe courte dont la ligne au sol est ouverte ne se joue pas lobée ; aucun tirage.
            if (fermetures != null && LobeEcartee(d, fermetures[rangDeLaCible])) continue;
            double p = ReussiteDeLaPasseLobee(s, du, dv, d, technique, out double fr);
            // R253 (lot 41, éteinte dans le jeu) : la lobée que R223 jouera en centre s'estime comme un centre (au plus la réussite des centres réels hauts) ; aucun tirage.
            if (Lot41.CentreEstimeCommeUnCentre && EstUnCentreDeLAilier(s, du, dv)) p = ReussiteDuCentre(p, lobee: true);
            double aile = PreferenceDuJeuSurLesAiles(s, j, ju, jv, p, ecarter);
            if (!enBut)
            {
                double ancienne = Note(du, dv, p, w, du, dv, BonusDeLongueur(lg, d));
                Ajouter(OptionPasseLobee, j.Numero, du, dv, p, aile > 0.0 ? ancienne + aile : ancienne, reception: fr);
                continue;
            }
            double note = NoteEnButDeLaPasseLobee(s, j, du, dv, d, p, w, out ValeurNotee valeur) + BonusDeLongueur(lg, d);
            if (aile > 0.0) { note += aile; valeur = valeur with { PreferenceDAile = aile }; }
            Ajouter(OptionPasseLobee, j.Numero, du, dv, p, note, reception: fr, valeur: valeur);
        }
        // Lot 15 (R207, R209 ; éteintes dans le jeu) : le tireur d'un coup franc note en plus le tir direct et un centre par point.
        if (seulementLesPasses && s.Remise == SortesDeRemise.CoupFranc && (Lot15.CoupFrancDirect || Lot15.CoupFrancDansLaSurface))
            NoterLesOptionsDuCoupFranc(s, w, technique, enBut, (option, partenaire, u, v, p, note, valeur) => Ajouter(option, partenaire, u, v, p, note, valeur: valeur));
        if (seulementLesPasses) return options;

        // --- R40, R41 : le tir.
        double dbut = Distance(s.U, s.V, _longueur, 0.0);
        if (dbut <= _p.TirDistanceMax)
        {
            double k = _p.TirPerteParMetre * (1.0 - TactiqueDeLEquipe.S(s.Equipe.Tactique.Consigne("dernier_tiers", "tirs_de_loin")) * _p.TirPartTirsDeLoin);
            double theta = AngleDuBut(s.U, s.V);
            if (theta > _p.TirAnglePlein) theta = _p.TirAnglePlein;
            int dansLeCone = 0;
            foreach ((double au, double av, bool gardien) in s.Adversaires)
                if (!gardien && DansLeTriangle(au, av, s.U, s.V, _longueur, -DemiLargeurDuBut, _longueur, DemiLargeurDuBut)) dansLeCone++;
            double fc = dansLeCone / _p.TirConePlein;
            if (fc > 1.0) fc = 1.0;
            if (enBut)
            {
                // R140, 1 : le tir vaut sa chance BRUTE c (la plus grande somme de R134 ; R134 éteinte, le point de R42 à pleine
                // force), sans bornage : c − (1 − c) × « valeur.plancher », plus les préférences à l'échelle.
                double c = ChanceDuTir(s);
                // R168 (lot « valeur de la possession », éteinte dans le jeu) : la branche d'échec du tir, c + (1 − c) × (r × B(P0)
                // − (1 − r) × « valeur.plancher ») ; éteinte, ou r = 0 : c − (1 − c) × « valeur.plancher », au bit près.
                double valeurDuTir = TirConsommeLaPossession ? ValeurDUnTir(c, CarteDeFond(dbut)) : c - (1.0 - c) * _p.ValeurPlancher;
                valeurDuTir *= _p.TirPartDecision;
                Ajouter(OptionTir, null, _longueur, 0.0, c,
                    valeurDuTir + TactiqueDeLEquipe.S(Cran(s, "tir")) * _note.TirBonusRole + PreferenceDesTirsDeLoin(s, dbut), fermeture: fc);
            }
            else
            {
                // R133 (chantier 2, éteinte dans le jeu) : la chance du tir est celle du modèle du tir, le calcul même de la
                // Physique, pour le point et la vitesse de R134 (sinon le point de R42, à pleine force). Éteinte : R40, R41.
                double p = TirEtGardien.ChanceDuTirUnique
                    ? BornerP(ChanceDuTir(s))
                    : BornerP(_p.TirReussiteBase - k * dbut - _p.TirPerteAngle * (1.0 - theta / _p.TirAnglePlein)
                        - _p.TirPertePression * s.Pression - _p.TirPerteCone * fc + _p.TirGainTechnique * (N(s, "tir") - 0.5));
                double note = _p.TirValeur * p - _p.TirCoutEchec * (1.0 - p) + TactiqueDeLEquipe.S(Cran(s, "tir")) * _note.TirBonusRole;
                // R133, 7 : la consigne « tirs_de_loin » ne change plus ce que le tireur croit ; elle devient une préférence.
                if (TirEtGardien.ChanceDuTirUnique) note += PreferenceDesTirsDeLoin(s, dbut);
                Ajouter(OptionTir, null, _longueur, 0.0, p, note, fermeture: fc);
            }
        }

        // --- R43 : le centre. R146 (chantier 3) : évalué sur l'aile dans le dernier tiers, à la place de « centre.hauteur_min ».
        bool aileLibre = ValeurDuJeu.CentreSurAileLibre;
        if (Maths.Absolu(s.V) >= _p.CentreLargeurMin && (aileLibre ? _longueur - s.U <= _longueur / 3.0 : s.U >= _p.CentreHauteurMin))
        {
            double zu = _longueur - _p.CentreDistanceBut, zv = 0.0;
            int np = 0, na = 0;
            foreach ((_, double ju, double jv) in s.Partenaires)
                if (Distance(ju, jv, zu, zv) < _p.CentreRayonZone) np++;
            foreach ((double au, double av, bool gardien) in s.Adversaires)
                if (!gardien && Distance(au, av, zu, zv) < _p.CentreRayonZone) na++;
            double bonus = TactiqueDeLEquipe.S(Cran(s, "centre")) * _note.CentreBonusRole;
            if (JeuOuvert.CentreVersUnPartenaire && aileLibre && enBut)
            {
                // R177 (lot « jeu ouvert », éteinte dans le jeu) : le centre vise un partenaire dans la surface ; sans
                // candidat, pas d'option centre (aucun tirage). Le point de l'option est Z_J : le geste le porte.
                if (CentreVersUnPartenaire(s, w, technique, compter: true) is CentreEvalue centre)
                    Ajouter(OptionCentre, null, centre.U, centre.V, centre.P, centre.Note + bonus, valeur: centre.Valeur);
            }
            else if (!enBut)
            {
                double p = BornerP(_p.CentreReussiteBase + _p.CentreGainPartenaire * np - _p.CentrePerteAdversaire * na);
                Ajouter(OptionCentre, null, zu, zv, p, Note(zu, zv, p, _p.PoidsRisque, zu, zv, bonus));
            }
            else
            {
                // R146, 2 : un centreur pressé centre moins bien (un seul bornage). R146, 3 : le centre vaut la remise de la tête.
                double p = aileLibre
                    ? BornerP(_p.CentreReussiteBase + _p.CentreGainPartenaire * np - _p.CentrePerteAdversaire * na - _p.PassePertePression * s.Pression)
                    : BornerP(_p.CentreReussiteBase + _p.CentreGainPartenaire * np - _p.CentrePerteAdversaire * na);
                double qadv = ValeurDeLaPerte(s, zu, zv);
                ValeurNotee valeur = aileLibre
                    ? ValeurDuCentre(s, zu, zv, qadv)
                    : new ValeurNotee(CarteDeFond(Distance(zu, zv, _longueur, 0.0)), null, ComposanteFond, 0, null, qadv);
                Ajouter(OptionCentre, null, zu, zv, p, p * valeur.Q - _p.PoidsRisque * (1.0 - p) * qadv + bonus, valeur: valeur);
            }
        }

        // --- R44 : la conduite, vers le centre du but adverse, puis à droite (angle négatif), puis à gauche. R147 (chantier
        // 3) : sur l'aile, une quatrième, le long de la touche (direction (1 ; 0)), après les trois autres.
        (double bu, double bv) = VersLeBut(s.U, s.V);
        foreach ((string option, double cu, double cv) in DirectionsDeConduite(s))
        {
            double du = s.U + _p.ConduiteDistance * cu, dv = s.V + _p.ConduiteDistance * cv;
            // Une direction qui sort du terrain est écartée.
            if (du < 0.0 || du > _longueur || dv < -_largeur / 2.0 || dv > _largeur / 2.0) continue;
            double plusProche = double.PositiveInfinity;
            foreach ((double au, double av, bool gardien) in s.Adversaires)
            {
                if (gardien) continue;
                double distance = Placement.DistanceAuSegment(au, av, s.U, s.V, du, dv);
                if (distance < plusProche) plusProche = distance;
            }
            double fd = double.IsInfinity(plusProche) ? 0.0 : Borner01(1.0 - plusProche / _p.ConduiteEspaceLibre);
            double p = BornerP(1.0 - _p.ConduitePerteFermeture * fd - _p.ConduitePertePression * s.Pression);
            double bonus = TactiqueDeLEquipe.S(Cran(s, "conduite")) * _note.ConduiteBonusRole;
            if (!enBut)
            {
                Ajouter(option, null, du, dv, p, Note(du, dv, p, _p.PoidsRisque, s.U, s.V, bonus), fermeture: fd);
                continue;
            }
            // R166 (lot « valeur de la possession », éteinte dans le jeu) : la réussite de la conduite se lit dans le duel prévu
            // (le défenseur peut-il l'atteindre, tacle-t-il, gagne-t-il) ; « conduite.perte_fermeture » et
            // « conduite.perte_pression » n'entrent plus dans la note.
            DuelPrevu? duel = null;
            // R141, 2 : le ballon est joué en D après « conduite.distance » / v_c ; le porteur garde le ballon.
            double lu = du, lv = dv;
            double t = _p.ConduiteDistance / (_valeur.PartVitesseDeConduite * _modeleDuTir.VitesseMaximale(s.Porteur));
            if (ConduiteLueDansLeDuel)
            {
                // Reprise du 2026-12-21 (R166 réécrite, éteinte dans le jeu) : le duel prévu fait les mêmes pas que le
                // moteur, et le lieu de la conduite le suit : le point d'arrêt par un corps au temps 0,1 j_b, sinon D au
                // temps 0,1 m, m le pas où R8 pose le porteur en D (au lieu de la pleine vitesse dès le départ : E2, PV-12).
                duel = DuelCommeLeMoteur ? DuelDeLaConduiteCommeLeMoteur(s, du, dv, out lu, out lv, out t) : DuelDeLaConduite(s, cu, cv);
                p = duel.Value.PGarde;
            }
            double note = NoteEnBut(s, p, _p.PoidsRisque, lu, lv, t, s.Porteur, garde: true, ValeurDeLaPerteAuPorteur(s), out ValeurNotee valeur, wDesPasses: w) + bonus;
            if (duel != null) valeur = valeur with { Duel = duel };
            Ajouter(option, null, du, dv, p, note, fermeture: fd, valeur: valeur);
        }

        // --- R47 (tâche 2.3c) : le dribble, si un adversaire de champ est à moins de « dribble.distance », devant lui. D : à
        // « dribble.distance_gagnee » au-delà de X, sur la droite porteur – X ; E : la position du porteur (R36) ; w de base.
        if (!SansTacleNiDribble && AdversaireADribbler(s.Photo, s.Porteur, s.U, s.V, s.Sens) is JoueurVu x)
        {
            double xu = U(s.Sens, x.X), xv = V(s.Sens, x.Y);
            double l = Distance(s.U, s.V, xu, xv);
            double du = xu + _duels.DribbleDistanceGagnee * (xu - s.U) / l, dv = xv + _duels.DribbleDistanceGagnee * (xv - s.V) / l;
            double bonus = TactiqueDeLEquipe.S(Cran(s, CurseurDribble)) * _note.DribbleBonusRole;
            if (!enBut)
            {
                double p = BornerP(_duels.DribbleReussiteBase + _duels.DribblePoidsAttributs * (N(s, "dribble") - x.Attribut("tacle") / 100.0));
                Ajouter(OptionDribble, x.Numero, du, dv, p, Note(du, dv, p, _p.PoidsRisque, s.U, s.V, bonus));
            }
            else
            {
                // R145 : la réussite est celle du duel même (R83, la formule de la Physique), et Q(D) se lit sans X, éliminé.
                bool commeLeDuel = ValeurDuJeu.DribbleEstimeParLeDuel;
                double p = commeLeDuel
                    ? 1.0 - _duels.Chance.Estimer(s.Photo, s.Porteur, x).ChanceDuDefenseur
                    : BornerP(_duels.DribbleReussiteBase + _duels.DribblePoidsAttributs * (N(s, "dribble") - x.Attribut("tacle") / 100.0));
                double t = (l + _duels.DribbleDistanceGagnee) / (_valeur.PartVitesseDeConduite * _modeleDuTir.VitesseMaximale(s.Porteur));
                double note = NoteEnBut(s, p, _p.PoidsRisque, du, dv, t, s.Porteur, garde: true, ValeurDeLaPerteAuPorteur(s), out ValeurNotee valeur,
                    exclu: commeLeDuel ? x : null, wDesPasses: w) + bonus;
                Ajouter(OptionDribble, x.Numero, du, dv, p, note, valeur: valeur);
            }
        }

        // --- R46 : le dégagement, en phase de relance et sous pression. R140 : sa note × e.
        if (s.Phase == PhaseRelance && s.Pression >= _p.DegagementPressionMin)
            Ajouter(OptionDegagement, null, s.U + bu, s.V + bv, 0.0, _note.DegagementNote);

        // --- R45 : la temporisation.
        // Usure (sous R45, blocage de la graine 18) : sans elle, rien ne lit le temps, et un porteur dont toutes les
        // autres options sont pires temporise jusqu'à la fin de la période (point fixe). Au-delà du délai, attendre
        // perd « temporisation.usure » par seconde de possession, avant le bruit de R48. La possession compte depuis
        // l'obtention, pas depuis la dernière temporisation : une conduite ne remet pas le compteur à zéro.
        long auDela = possession - _p.TemporisationDelaiUsure;
        double usure = auDela > 0 ? _note.TemporisationUsure * auDela * DureeDuPas : 0.0;
        if (!enBut)
        {
            double pt = BornerP(1.0 - _p.TemporisationPertePression * s.Pression);
            Ajouter(OptionTemporisation, null, s.U, s.V, pt, Note(s.U, s.V, pt, _p.PoidsRisque, s.U, s.V, 0.0) - usure);
        }
        else if (!ValeurDuJeu.LitLaDefense)
        {
            // R140 sans R141 : la pression d'aujourd'hui, Q = B.
            double pt = BornerP(1.0 - _p.TemporisationPertePression * s.Pression);
            double note = NoteEnBut(s, pt, _p.PoidsRisque, s.U, s.V, 0.0, s.Porteur, garde: true, ValeurDeLaPerteAuPorteur(s), out ValeurNotee valeur);
            Ajouter(OptionTemporisation, null, s.U, s.V, pt, note - usure, valeur: valeur);
        }
        else
        {
            // R141, 3 : la pression qui vient ; R144 : la meilleure passe dans une demi-seconde.
            double note = NoteEnButDeLaTemporisation(s, w, technique, out double pt, out ValeurNotee valeur);
            Ajouter(OptionTemporisation, null, s.U, s.V, pt, note - usure, valeur: valeur);
        }
        return options;
    }

    /// <summary>
    /// R33, R37 : les passes que le porteur de la scène peut évaluer : ses partenaires vus, hors ceux en position de
    /// hors-jeu, avec le point visé D et la longueur d. Un seul exemplaire, pour les options (R32), pour la photo avancée
    /// de R144 et pour le tri des candidats de R104.
    /// </summary>
    private List<(JoueurVu Joueur, double JU, double JV, double U, double V, double D)> CiblesDesPasses(Scene s)
    {
        List<(JoueurVu Joueur, double U, double V)> vus = PartenairesVus(s);
        double limite = LimiteDuHorsJeuDeLaPasse(s);
        var cibles = new List<(JoueurVu Joueur, double JU, double JV, double U, double V, double D)>();
        foreach ((JoueurVu j, double ju, double jv) in vus)
        {
            // R37 : un partenaire en position de hors-jeu n'est pas une option.
            // R225, 2 (lot 24, éteinte dans le jeu) : allumée, le passeur ne voit pas un hors-jeu de peu, d'autant moins que son partenaire est loin.
            if (EcartePourHorsJeu(s.U, s.V, ju, jv, limite)) continue;
            (double du, double dv) = PointDeLaPasse(s, j, ju, jv);
            double d = Distance(s.U, s.V, du, dv);
            // Une passe de longueur nulle n'a pas de direction : la Physique la refuserait.
            if (d > 0.0) cibles.Add((j, ju, jv, du, dv, d));
        }
        return cibles;
    }

    /// <summary>
    /// R37 : p d'une passe au sol vers D. « f » : la fermeture de la ligne, le plus grand sur tous les adversaires (gardien
    /// compris : R72). Depuis la tâche 2.2f, elle se lit au temps (LaLigneDePasse) ; depuis le 2026-12-15, jusqu'à la
    /// rencontre W du receveur, aux points lus. Les lectures d'avant (en mètres ; jusqu'à D) ne servent qu'aux tests de
    /// non-régression. « prevue » : la passe prévue (W_X : une fois par passe évaluée, gardée avec la trajectoire, R104 la relit).
    /// </summary>
    private double ReussiteDeLaPasseAuSol(Scene s, JoueurVu j, double ju, double jv, double du, double dv, double d, double technique,
        out PassePrevue? prevue, out double f, out double recue)
    {
        prevue = null;
        recue = 0.0;
        if (LigneLueALAncienne) f = FermetureALAncienne(s, du, dv);
        else if (LectureDuPasseurJusquaD) f = LaLigneDePasse.FermetureJusquaD(_ligne, s.U, s.V, du, dv, ju, jv, s.AdversairesDeLaLigne);
        else
        {
            prevue = LaLigneDePasse.Prevoir(_ligne, s.U, s.V, du, dv, AdversaireDeLaLigne(j, ju, jv));
            f = LaLigneDePasse.Fermeture(_ligne, prevue, s.AdversairesDeLaLigne);
            // Point 98 (À VALIDER PAR RAPHAËL) : le terme de réception pr_X, la pression de R35 lue au receveur, chaque
            // adversaire de champ mesuré par la plus petite de ses distances à W_X et à X : un marqueur collé au receveur
            // ne coupe pas la passe, il conteste la réception (fiche 04 statistiques, définition C ; P2).
            recue = Pression(new[] { (prevue.Rencontre.U, prevue.Rencontre.V), (ju, jv) }, s.Adversaires);
        }
        // R37 corrigée le 2026-12-15 : « − passe.perte_pression × (pression du porteur + pr_X) » ; la somme n'est pas
        // plafonnée, seule p l'est (bornerP).
        return BornerP(_p.PasseReussiteBase - _p.PassePerteParMetre * d - _p.PassePerteLigne * f - _p.PassePertePression * (s.Pression + recue) + technique);
    }

    /// <summary>R38 : p d'une passe lobée vers D. « fr » : la gêne à la réception ; les adversaires placés entre le porteur et D ne comptent pas.</summary>
    private double ReussiteDeLaPasseLobee(Scene s, double du, double dv, double d, double technique, out double fr)
    {
        double plusProche = double.PositiveInfinity;
        foreach ((double au, double av, _) in s.Adversaires)
        {
            double distance = Distance(au, av, du, dv);
            if (distance < plusProche) plusProche = distance;
        }
        fr = double.IsInfinity(plusProche) ? 0.0 : Borner01(1.0 - plusProche / _p.RayonReception);
        double p = _p.LobeeReussiteBase - _p.LobeePerteParMetre * d - _p.LobeePerteReception * fr - _p.PassePertePression * s.Pression + technique;
        // R250 (lot 39, éteinte dans le jeu) : un adversaire planté sur la ligne, tout près du passeur, gêne la passe lobée.
        if (Lot39.EcranSurLaLobee) p -= PerteDeLEcran(s, du, dv);
        return BornerP(p);
    }

    /// <summary>
    /// Tâche 2.2f : ce que le passeur sait d'un adversaire. Réaction : TempsDeReaction (R57), avec son anticipation ;
    /// course : R7. Le gardien provisoire a « gardien_provisoire.niveau » pour anticipation et court à
    /// « gardien_provisoire.vitesse » et « gardien_provisoire.acceleration » (R68, R73), comme dans la Physique.
    /// Proposition de la spécification (point 45 (b), à valider) : le passeur lit les vrais attributs de l'adversaire.
    /// </summary>
    private AdversaireDeLaLigne AdversaireDeLaLigne(JoueurVu j, double u, double v)
    {
        // R139 (chantier 2) : allumée, le passeur lit le gardien comme la Physique le fait courir, avec ses attributs.
        // Le calcul est celui du modèle du tir, le même exemplaire que la Physique (R7, R73).
        double anticipation = _modeleDuTir.AnticipationLue(j);
        double reaction = TempsDeReaction.EnSecondes(_d.ReactionMoyenne, _d.ReactionEcart, anticipation);
        double acceleration = _modeleDuTir.AccelerationMaximale(j);
        double vitesse = _modeleDuTir.VitesseMaximale(j);
        return new AdversaireDeLaLigne(u, v, reaction, acceleration, vitesse);
    }

    /// <summary>
    /// R37 avant la tâche 2.2f (barrée dans la spécification) : le plus grand, sur tous les adversaires, de
    /// borner01(1 − dseg(adversaire, [ballon, D]) / « passe.couloir_ouvert »). Gardée pour le seul test de non-régression
    /// (LigneLueALAncienne) ; le jeu ne s'en sert jamais.
    /// </summary>
    private double FermetureALAncienne(Scene s, double du, double dv)
    {
        double f = 0.0;
        foreach ((double au, double av, _) in s.Adversaires)
        {
            double part = Borner01(1.0 - Placement.DistanceAuSegment(au, av, s.U, s.V, du, dv) / _r.CouloirOuvert);
            if (part > f) f = part;
        }
        return f;
    }

    /// <summary>R37 : le point visé D d'une passe du porteur de la scène vers le partenaire « j ».</summary>
    private (double U, double V) PointDeLaPasse(Scene s, JoueurVu j, double ju, double jv) => PointDeLaPasse(s.U, s.V, s.Sens, j, ju, jv);

    /// <summary>
    /// R37 : D = la position du receveur « j » (ju ; jv) + sa vitesse × (distance de (ou ; ov) au receveur / « passe.vitesse_estimee »),
    /// dans le repère de sens « sens ». Partagé par le passeur et par le lot de la fermeture des lignes (ses menaces, dans le
    /// repère du passeur et dans celui de l'équipe qui défend) : un seul point visé (retouche R1 du CTO, 2026-12-16).
    /// </summary>
    private (double U, double V) PointDeLaPasse(double ou, double ov, int sens, JoueurVu j, double ju, double jv)
    {
        double duree = Distance(ou, ov, ju, jv) / _p.PasseVitesseEstimee;
        // Une vitesse change de repère comme une direction : (sens × vx ; −sens × vy).
        return (ju + sens * j.Vx * duree, jv - sens * j.Vy * duree);
    }

    /// <summary>R39 : Lg × « decision.bonus_longueur » × borner((d − pivot) / pivot, −1, 1).</summary>
    private double BonusDeLongueur(double lg, double d) =>
        lg * _note.BonusLongueur * Maths.Borner((d - _p.DistancePivot) / _p.DistancePivot, -1.0, 1.0);

    /// <summary>La direction du but adverse (Notations) : du point au centre du but adverse (u = longueur, v = 0), de longueur 1. Sur ce centre même : l'axe u.</summary>
    /// <summary>
    /// R44 : les directions de conduite du porteur, de longueur 1, dans l'ordre de R32 : vers le centre du but adverse, puis à
    /// droite (angle négatif), puis à gauche ; R147 (chantier 3) : sur l'aile, une quatrième, le long de la touche (1 ; 0).
    /// Un seul exemplaire, pour les options du porteur et pour le test « prévision = journal du moteur » (LeDuelPrevu.cs).
    /// </summary>
    private List<(string Option, double U, double V)> DirectionsDeConduite(Scene s)
    {
        (double bu, double bv) = VersLeBut(s.U, s.V);
        double lateral = _p.ConduiteAngleLateral * DegresEnRadians;
        var directions = new List<(string Option, double U, double V)>(4);
        foreach ((string option, double angle) in new[] { (OptionConduiteBut, 0.0), (OptionConduiteDroite, -lateral), (OptionConduiteGauche, lateral) })
        {
            (double cu, double cv) = Tourner(bu, bv, angle);
            directions.Add((option, cu, cv));
        }
        if (ValeurDuJeu.ConduiteLeLongDeLAile && Maths.Absolu(s.V) >= _p.CentreLargeurMin) directions.Add((OptionConduiteAile, 1.0, 0.0));
        return directions;
    }

    private (double U, double V) VersLeBut(double u, double v)
    {
        double du = _longueur - u, dv = -v;
        double d = Maths.Racine(du * du + dv * dv);
        return d > 0.0 ? (du / d, dv / d) : (1.0, 0.0);
    }

    /// <summary>Notations : dans le repère d'équipe, tourner (du ; dv) d'un angle a donne (du cos a + dv sin a ; −du sin a + dv cos a). Positif : vers la gauche du joueur.</summary>
    private static (double U, double V) Tourner(double du, double dv, double angle)
    {
        double cos = Maths.Cosinus(angle), sin = Maths.Sinus(angle);
        return (du * cos + dv * sin, -du * sin + dv * cos);
    }

    /// <summary>
    /// R40 : l'angle, en degrés, sous lequel un point voit l'ouverture du but adverse entre ses deux poteaux.
    /// Le Noyau n'a pas d'arc cosinus : l'angle est cherché par dichotomie sur son cosinus (qui décroît de 0
    /// à 180 degrés), avec le cosinus du Noyau. Soixante tours : le même résultat sur toute machine.
    /// </summary>
    private double AngleDuBut(double u, double v)
    {
        double au = _longueur - u, av = -DemiLargeurDuBut - v, bu = _longueur - u, bv = DemiLargeurDuBut - v;
        double produit = Maths.Racine(au * au + av * av) * Maths.Racine(bu * bu + bv * bv);
        if (!(produit > 0.0)) return 0.0;
        double cosinus = Maths.Borner((au * bu + av * bv) / produit, -1.0, 1.0);
        double bas = 0.0, haut = 180.0;
        for (int tour = 0; tour < 60; tour++)
        {
            double milieu = (bas + haut) / 2.0;
            if (Maths.Cosinus(milieu * DegresEnRadians) > cosinus) bas = milieu;
            else haut = milieu;
        }
        return (bas + haut) / 2.0;
    }

    /// <summary>Vrai si le point P est dans le triangle ABC, bords compris.</summary>
    private static bool DansLeTriangle(double pu, double pv, double au, double av, double bu, double bv, double cu, double cv)
    {
        double d1 = (pu - bu) * (av - bv) - (au - bu) * (pv - bv);
        double d2 = (pu - cu) * (bv - cv) - (bu - cu) * (pv - cv);
        double d3 = (pu - au) * (cv - av) - (cu - au) * (pv - av);
        bool negatif = d1 < 0.0 || d2 < 0.0 || d3 < 0.0, positif = d1 > 0.0 || d2 > 0.0 || d3 > 0.0;
        return !(negatif && positif);
    }

    // ------------------------------------------------------------------ R42 : le point visé d'un tir

    /// <summary>
    /// R42 : la largeur v du point visé, sur la ligne de but adverse : à « tir.marge_poteau » à l'intérieur
    /// du poteau le plus éloigné du gardien adverse, mesuré sur l'état du pas ; à égalité, ou sans gardien,
    /// le poteau de droite (v = +3,66).
    /// </summary>
    private double VDuPointVise(PhotoDeLInstant photo, string equipe, int sens)
    {
        double droite = DemiLargeurDuBut - _p.TirMargePoteau, gauche = -DemiLargeurDuBut + _p.TirMargePoteau;
        foreach (JoueurVu j in photo.Joueurs)
        {
            if (j.Equipe == equipe || !j.EstGardien) continue;
            double gu = U(sens, j.X), gv = V(sens, j.Y);
            return Distance(gu, gv, _longueur, -DemiLargeurDuBut) > Distance(gu, gv, _longueur, DemiLargeurDuBut) ? gauche : droite;
        }
        return droite;
    }

    // ------------------------------------------------------------------ R49, R87 : de l'option au geste

    /// <summary>R49 : l'option à la plus haute note ; à égalité, la première dans l'ordre de R32. Rien si aucune option n'est évaluée.</summary>
    private Geste? Choisir(List<NoteDOption> options, Scene s, Hasard flux, NoteDOption? imposee = null)
    {
        // R234 (lot 28) : « imposee » remplace l'option de R49 ; sans elle, R49.
        NoteDOption? meilleure = imposee ?? Meilleure(options);
        if (meilleure == null) return null;
        switch (meilleure.Option)
        {
            case OptionPasseAuSol:
            case OptionPasseLobee:
                CompterLaPassePourLeLot15(s, meilleure.Partenaire!.Value);
                // R223 (lot 22, éteinte dans le jeu) : le ballon que le joueur large envoie dans la surface est un centre, au
                // sol ou lobé, sans partenaire désigné (LesCentresDeLAilier.cs).
                if (EstUnCentreDeLAilier(s, meilleure.U, meilleure.V))
                    return GesteDuCentreDeLAilier(s, meilleure.U, meilleure.V, meilleure.Option == OptionPasseLobee);
                return Passe(s, meilleure.Partenaire!.Value, meilleure.U, meilleure.V, meilleure.Option == OptionPasseLobee);
            case OptionTir:
                // R207 (lot 15) : le tir retenu par le tireur d'un coup franc est le coup franc direct qu'il a noté.
                if (s.Remise == SortesDeRemise.CoupFranc && GesteDuCoupFrancDirect(s) is Geste direct) return direct;
                // R42 ; R113 allumée : « repli » vaut « non », le tir est retenu par sa note.
                return GesteTirer(s, repli: false, flux);
            case OptionCentre:
                if (JeuOuvert.CentreVersUnPartenaire)
                {
                    // Compteur (e) du lot « jeu ouvert », hors journal.
                    CompteursDuJeuOuvert.CentresChoisis++;
                    CompteursDuJeuOuvert.ReussitePrevueDesCentresChoisis += Maths.Arrondir(meilleure.Reussite * 1000.0);
                }
                return new Geste("CENTRER", Valeur.Objet(new[] { new Champ("point_vise", Point(X(s.Sens, meilleure.U), Y(s.Sens, meilleure.V))) }));
            case OptionDegagement:
                return Degager(s);
            case OptionTemporisation:
                return new Geste("TEMPORISER", Valeur.ObjetVide);
            case OptionDribble:
                // R47, R87 : le geste DRIBBLER vise l'adversaire X ; la Physique le résout (R81, R83, R84).
                return new Geste(ListeDActions.Dribbler, Valeur.Objet(new[] { new Champ(ListeDActions.ParametreAdversaire, Valeur.De(meilleure.Partenaire!.Value)) }));
            default:
                // Les trois conduites : la direction, du porteur vers D, passée dans le repère du terrain.
                return new Geste("CONDUIRE", Valeur.Objet(new[] { new Champ("direction", Point(s.Sens * (meilleure.U - s.U), -s.Sens * (meilleure.V - s.V))) }));
        }
    }

    /// <summary>R49 : la plus haute note ; à égalité, la première dans l'ordre de R32. Rien si la liste est vide.</summary>
    private static NoteDOption? Meilleure(List<NoteDOption> options)
    {
        NoteDOption? meilleure = null;
        foreach (NoteDOption o in options)
            if (meilleure == null || o.Note > meilleure.Note) meilleure = o;
        return meilleure;
    }

    private Geste Passe(Scene s, int numero, double du, double dv, bool lobee) =>
        new("PASSER", Valeur.Objet(new[]
        {
            new Champ("point_vise", Point(X(s.Sens, du), Y(s.Sens, dv))),
            new Champ("partenaire", Valeur.De(numero)),
            new Champ("trajectoire", Valeur.De(lobee ? "lobee" : "sol")),
        }));

    /// <summary>R53 : le dégagement part vers le centre du but adverse (R262, éteinte dans le jeu : vers la touche) ; la Physique en fixe la distance et l'erreur.</summary>
    private Geste Degager(Scene s)
    {
        (double bu, double bv) = VersLeBut(s.U, s.V);
        // R262 (lot 45, éteinte dans le jeu) : le dégagement d'un joueur de champ part vers la touche, loin de l'adversaire le plus proche (LeLot45.cs).
        if (Lot45.DegagementVersLaTouche && !s.Gardien) (bu, bv) = DirectionDuDegagementVersLaTouche(s);
        return new Geste("DEGAGER", Valeur.Objet(new[] { new Champ("direction", Point(s.Sens * bu, -s.Sens * bv)) }));
    }

    /// <summary>
    /// R50 : sans partenaire vu, le tireur d'une remise passe au sol au partenaire le plus proche (à égale
    /// distance, le plus petit numéro). Un partenaire que la Physique signalerait hors-jeu n'est pris que
    /// s'il n'y en a pas d'autre. Rien si aucun partenaire n'est sur le terrain.
    /// </summary>
    private Geste? PasseAuPlusProche(Scene s, PhotoDeLInstant photo)
    {
        double limite = LimiteDuHorsJeuDeLaPasse(s);
        (JoueurVu Joueur, double U, double V)? choisi = null;
        foreach (bool enJeu in new[] { true, false })
        {
            double distanceMin = double.PositiveInfinity;
            foreach ((JoueurVu j, double ju, double jv) in s.Partenaires.OrderBy(p => p.Joueur.Numero))
            {
                if (enJeu && ju > limite) continue;
                double distance = Distance(ju, jv, s.U, s.V);
                if (distance > 0.0 && distance < distanceMin) { distanceMin = distance; choisi = (j, ju, jv); }
            }
            if (choisi != null) break;
        }
        if (choisi is not (JoueurVu partenaire, double pu, double pv)) return null;
        (double du, double dv) = PointDeLaPasse(s, partenaire, pu, pv);
        if (!(Distance(s.U, s.V, du, dv) > 0.0)) { du = pu; dv = pv; }
        return Passe(s, partenaire.Numero, du, dv, lobee: false);
    }

    private static Valeur Point(double a, double b) => Valeur.Liste(new[] { Valeur.Reel(a), Valeur.Reel(b) });
}
