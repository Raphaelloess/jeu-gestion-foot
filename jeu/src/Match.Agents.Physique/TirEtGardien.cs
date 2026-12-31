using Jeu.Match.Agents.Etat;
using Jeu.Match.Contrat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Physique;

/// <summary>
/// Tâche 1.4b : le tir (R54 à R56), son contre pendant le vol (R55), l'arrêt du gardien provisoire (R69)
/// et ce que R71 et R72 demandent à la Physique. La prise du ballon par le gardien (R70) est un contact du
/// ballon libre : elle est dans LeBallonJoue.cs.
///
/// Un tir est une « frappe en cours » comme une passe (même mémoire, mêmes sorties), avec en plus ce que
/// la règle fixe au pas de la frappe : sa vitesse dans les trois directions, le point « franchit », la
/// durée du vol et la position du gardien adverse à ce pas.
///
/// Ordre des tirages, tous dans le flux « physique » :
/// - TIRER : z1 (direction) puis z2 (élévation), au pas de la frappe ; aucun si l'erreur est
///   « sans_erreur » ou imposée par une situation ; puis, R162 allumée (lot de corrections du diagnostic), un tirage U
///   pour la lecture du gardien, à CHAQUE geste TIRER (cadré ou non, contré ou non, gardien ou non, erreur tirée ou
///   non) : le flux ne dépend pas de l'issue ; R186 allumée (lot 12 : en jeu, le gardien réagit au ballon), ce tirage
///   n'est plus fait : R162 est réservée au penalty, qui n'existe pas encore ;
/// - contre : un tirage U seulement si deux joueurs d'équipes différentes sont rencontrés exactement au
///   même point (Notations), puis un tirage U pour l'éventail du rebond ;
/// - ARRETER : aucun (R69) ; prise du gardien : aucun (R70).
///
/// Lot 15 (2026-12-23, éteint par défaut ; le code est dans Lot15.cs et dans ModeleDuTirLot15.cs) : R202, le penalty (pas
/// de pression, pied fort, le gardien choisit un côté avant la frappe : un tirage « physique » de plus) ; R204, l'arrêt
/// au-delà des bras repousse le ballon (issue « repousse ») au lieu de le capter ; R206, la tête au but passe par ici
/// (ligne « tir », champ « partie » = « tete ») ; R207, le coup franc direct vole avec la gravité (hauteur et temps lus
/// sur la courbe, pour le contre du mur, le cadre et l'arrêt). Les champs « remise » et « partie » de la ligne « tir »
/// ne sont écrits que pour ces tirs.
/// </summary>
public sealed partial class PhysiqueDuPas
{
    private double _tirRayonContre, _tirRebondContre, _tirEventailContre, _hauteurTete;

    // R217 (lot 16) : la part de sa vitesse que garde un tir qui effleure le contreur. Sortie du code le 2026-12-25 (lot 25) ;
    // demandée au fichier règle allumée ou non.
    private double _tirDeviePartVitesse;

    private void DemanderLeReglageDuTirDevie(LecteurDeReglages r)
    {
        _tirDeviePartVitesse = r.Demander("tir_devie.part_vitesse");
        if (!(_tirDeviePartVitesse >= 0.0 && _tirDeviePartVitesse <= 1.0))
            throw MauvaisReglage("tir_devie.part_vitesse", _tirDeviePartVitesse, "une part de 0 à 1 : ce qu'un tir qui effleure le contreur garde de sa vitesse (R217)");
    }
    private double _gardienPortee, _gardienNiveau;

    private void DemanderLesReglagesDuTir(LecteurDeReglages r)
    {
        _hauteurTete = PositifOuNul(r, "ballon.hauteur_tete");
        // Depuis le chantier 2, la vitesse, la dispersion et l'arrêt se calculent dans le modèle du tir, qui relit ces
        // valeurs ; la Physique les demande toujours ici, dans le même ordre, pour les contrôler avant le match.
        PositifOuNul(r, "tir.vitesse_plancher");
        PositifOuNul(r, "tir.vitesse_etendue");
        PositifOuNul(r, "tir.erreur_angle");
        PositifOuNul(r, "tir.erreur_hauteur");
        _tirRayonContre = PositifOuNul(r, "tir.rayon_contre");
        _tirRebondContre = PositifOuNul(r, "tir.rebond_contre");
        _tirEventailContre = PositifOuNul(r, "tir.eventail_contre");
        _gardienPortee = PositifOuNul(r, "gardien_provisoire.portee");
        PositifOuNul(r, "gardien_provisoire.vitesse_plongeon");
        PositifOuNul(r, "gardien_provisoire.reaction");
        _gardienNiveau = PositifOuNul(r, "gardien_provisoire.niveau");
        if (_gardienNiveau > 100.0)
            throw MauvaisReglage("gardien_provisoire.niveau", _gardienNiveau, "un niveau de 0 à 100, comme un attribut de joueur");
        if (_tirEventailContre > 360.0)
            throw MauvaisReglage("tir.eventail_contre", _tirEventailContre, "une ouverture de 0 à 360 degrés");
    }

    /// <summary>
    /// Ce que R54 fixe au pas de la frappe d'un tir. Vitesses en mètres par seconde dans le repère du terrain ;
    /// « Franchit » : [y, h] au plan de la ligne de but visée, ou rien si la trajectoire ne le coupe jamais ;
    /// « DureeDuVol » : jusqu'à ce plan, en secondes ; « Gardien » : le gardien adverse et sa largeur (y) au
    /// pas de la frappe (R69), ou rien s'il n'y en a pas sur le terrain.
    /// </summary>
    private sealed record Tir(double ViseY, double ViseH, (double Y, double H)? Franchit, double Vx, double Vy, double Vz,
        double DureeDuVol, double XDuBut, JoueurSurLeTerrain? Gardien, double GardienY, string? Repli)
    {
        /// <summary>Chantier 2 : la trajectoire du modèle du tir (R54) et le gardien adverse lu sur la photo du pas de la frappe (R69, R135) : ce que l'arrêt relit quand le ballon atteint la ligne.</summary>
        public TrajectoireDeTir Trajectoire { get; init; }
        public GardienAuTir? GardienVu { get; init; }
        /// <summary>R131, R132, R133 : la vitesse de la frappe, sa surface, son pied et le p estimé par le tireur ; écrits dans la ligne « tir » quand leur règle est allumée.</summary>
        public double Vitesse { get; init; }
        public string? Surface { get; init; }
        public string? Pied { get; init; }
        public double? PEstime { get; init; }
        /// <summary>R162 : le côté que le gardien adverse a lu avant la frappe (vrai : le bon), fixé au pas de la frappe ; rien quand la règle est éteinte.</summary>
        public bool? BonneLecture { get; init; }
        /// <summary>Lot 12, compteurs (a) et (b) : la distance du tireur au centre du but visé, au pas de la frappe.</summary>
        public double DistanceAuBut { get; init; }
        /// <summary>R162, 4 : vrai une fois que l'arrêt a vraiment employé la lecture (tir cadré, gardien qui décide, ballon hors de ses bras) : la ligne « tir » porte alors le champ « lecture ».</summary>
        public bool LectureEmployee { get; set; }
        /// <summary>Lot 13, compteurs (b) et (e), lus au pas de la frappe : le gardien adverse est-il prêt (x = 0) ? à 0,5 m ou moins de la ligne tireur–centre du but ? pris à contre-pied (R196) ? « Mesure » : faux sans gardien devant le tireur.</summary>
        public bool GardienMesure { get; init; }
        public bool GardienPret { get; init; }
        public bool GardienPresDeLaLigne { get; init; }
        public bool GardienAContrePied { get; init; }
        /// <summary>Lot 14, compteur (b) : le rang (bande de distance × cas de corps) des défenseurs de champ dans le triangle tireur–poteaux, lu au pas de la frappe.</summary>
        public int RangDesCorps { get; init; }
        /// <summary>Lot 15 : la sorte de la remise dont ce tir est la frappe (« penalty », R202 ; « coup_franc », R207), écrite dans la ligne « tir » (champ « remise ») ; rien pour un tir du jeu.</summary>
        public string? Remise { get; init; }
        /// <summary>Lot 15 (R206, R178) : « tete » pour une tête au but (champ « partie » de la ligne « tir ») ; rien pour un tir du pied.</summary>
        public string? Partie { get; init; }
        /// <summary>Lot 15 (R206) : le nombre de pas entre la ligne et le départ du vol : 1 pour une tête (le ballon part au pas suivant, comme après toute tête), 0 pour un tir du pied.</summary>
        public int Retard { get; init; }
        /// <summary>Lot 15 (R202, 6) : le tirage du côté du gardien d'un penalty (flux « physique », au pas de la frappe) et le côté qu'une situation impose (vrai : le bon) ; rien hors d'un penalty.</summary>
        public double? TirageDuPenalty { get; init; }
        public bool? CoteImposeDuPenalty { get; init; }
        /// <summary>Lot 15, compteur (g) : pour un coup franc direct, 0 contré par le mur d'après le modèle, 1 par-dessus, 2 à côté ; −1 hors de ce cas.</summary>
        public int PassageDuMur { get; init; } = -1;
    }

    /// <summary>
    /// LE MODÈLE DU TIR (chantier 2, R131 à R135), le même que celui de la Décision : pression, facteur E, dispersion,
    /// trajectoire, arrêt. La Physique ne garde aucun calcul de tir à elle. Ses interrupteurs sont réglés par le moteur.
    /// </summary>
    public ModeleDuTir ModeleDuTir => _modele;
    private readonly ModeleDuTir _modele;

    /// <summary>
    /// Chantier 2 : les neuf interrupteurs de R131 à R139 (hors du fichier de réglages ; le moteur les règle). Tous éteints
    /// dans le jeu. La Physique lit elle-même R138 (la sortie du gardien) ; R131, R132, R135 et R139 règlent son modèle du
    /// tir ; les autres sont des règles de la Décision.
    /// </summary>
    public InterrupteursDuTirEtDuGardien TirEtGardien
    {
        get => _tirEtGardien;
        init
        {
            _tirEtGardien = value;
            value.Regler(_modele);
            AvecGardienSortOuTient = value.GardienSortOuTient;
        }
    }
    private readonly InterrupteursDuTirEtDuGardien _tirEtGardien = InterrupteursDuTirEtDuGardien.Eteints;

    /// <summary>Chantier 2 : les compteurs hors journal « Tir et gardien (R131 à R139) » de ce match. Ils ne changent rien au match.</summary>
    public CompteursDuTirEtDuGardien CompteursDuTirEtDuGardien { get; } = new();

    /// <summary>
    /// Lot de corrections du diagnostic (R158 à R163) : les six interrupteurs (hors du fichier de réglages ; le moteur les
    /// règle). Tous éteints dans le jeu. La Physique lit R162 (le tirage de la lecture du gardien et l'arrêt qui en
    /// dépend) ; R159 règle son modèle du tir (la frappe qui monte) ; R158 ne la concerne pas (son arrêt reste exact).
    /// </summary>
    public InterrupteursDesCorrectionsDuDiagnostic CorrectionsDuDiagnostic
    {
        get => _correctionsDuDiagnostic;
        init
        {
            _correctionsDuDiagnostic = value;
            value.Regler(_modele);
        }
    }
    private readonly InterrupteursDesCorrectionsDuDiagnostic _correctionsDuDiagnostic = InterrupteursDesCorrectionsDuDiagnostic.Eteints;

    /// <summary>Lot de corrections du diagnostic : les compteurs hors journal (b), (c), (d), les mêmes que ceux de la Décision. Ils ne changent rien au match.</summary>
    public CompteursDesCorrectionsDuDiagnostic CompteursDesCorrectionsDuDiagnostic { get; init; } = new();

    /// <summary>
    /// Lot 12 (R186 à R192) : les sept interrupteurs (hors du fichier de réglages ; le moteur les règle). Tous éteints dans
    /// le jeu. La Physique ne lit que R186 : allumée, le tirage de la lecture du gardien (R162) n'est plus fait et l'arrêt
    /// est celui de R135, 4 (le gardien réagit au ballon). Les six autres sont des règles de la Décision.
    /// </summary>
    public InterrupteursDuLot12 Lot12
    {
        get => _lot12;
        init
        {
            _lot12 = value;
            value.Regler(_modele);
        }
    }
    private readonly InterrupteursDuLot12 _lot12 = InterrupteursDuLot12.Eteints;

    /// <summary>Lot 12 : les compteurs hors journal (a), (b), (c), (d), les mêmes que ceux de la Décision. Ils ne changent rien au match.</summary>
    public CompteursDuLot12 CompteursDuLot12 { get; init; } = new();

    /// <summary>
    /// Lot 13 (R193 à R197) : les cinq interrupteurs (hors du fichier de réglages ; le moteur les règle). Tous éteints dans
    /// le jeu. La Physique ne lit que R196, par son modèle du tir : allumée, l'arrêt du gardien lit sa course en largeur au
    /// pas de la frappe (pris à contre-pied, il freine avant de plonger). R193 à R195 sont des règles de la Décision, R197
    /// une règle de la boucle du match.
    /// </summary>
    public InterrupteursDuLot13 Lot13
    {
        get => _lot13;
        init
        {
            _lot13 = value;
            value.Regler(_modele);
        }
    }
    private readonly InterrupteursDuLot13 _lot13 = InterrupteursDuLot13.Eteints;

    /// <summary>Lot 13 : les compteurs hors journal (a), (b), (e), dans le même objet que ceux de la Décision. Ils ne changent rien au match.</summary>
    public CompteursDuLot13 CompteursDuLot13 { get; init; } = new();

    /// <summary>
    /// Lot 14 (R198 à R201) : les quatre interrupteurs (hors du fichier de réglages ; le moteur les règle). Tous éteints
    /// dans le jeu. La Physique ne lit que R200, par son modèle du tir : allumée, la pression lue par le tir et son pied ne
    /// comptent que les adversaires placés devant le tireur. R198, R199 et R201 sont des règles de la Décision.
    /// </summary>
    public InterrupteursDuLot14 Lot14
    {
        get => _lot14;
        init
        {
            _lot14 = value;
            value.Regler(_modele);
        }
    }
    private readonly InterrupteursDuLot14 _lot14 = InterrupteursDuLot14.Eteints;

    /// <summary>Lot 14 : les compteurs hors journal (a), (b), (c), (d) et la part « au tir » de (g), dans le même objet que ceux de la Décision. Ils ne changent rien au match.</summary>
    public CompteursDuLot14 CompteursDuLot14 { get; init; } = new();


    /// <summary>
    /// Lot 26 (R229, 2026-12-25) : les deux interrupteurs du lot (hors du fichier de réglages ; le moteur les règle). Tous
    /// éteints dans le jeu. La Physique ne lit que R229, par son modèle du tir : allumée, le corps du gardien bloque tout ce
    /// qui le touche. R230 est une règle de la Décision.
    /// </summary>
    public InterrupteursDuLot26 Lot26
    {
        get => _lot26;
        init
        {
            _lot26 = value;
            value.Regler(_modele);
        }
    }
    private readonly InterrupteursDuLot26 _lot26 = InterrupteursDuLot26.Eteints;

    /// <summary>
    /// Lot 27 (R231, R232, 2026-12-25) : les interrupteurs du lot (hors du fichier de réglages ; le moteur les règle).
    /// Tous éteints dans le jeu. R231 (le gardien lit le tireur) et R232 (la dispersion par distance) règlent le modèle du tir.
    /// </summary>
    public InterrupteursDuLot27 Lot27
    {
        get => _lot27;
        init
        {
            _lot27 = value;
            value.Regler(_modele);
        }
    }
    private readonly InterrupteursDuLot27 _lot27 = InterrupteursDuLot27.Eteints;

    /// <summary>
    /// R113 (tests et situations seulement) : vrai, la ligne « tir » porte le champ « repli », recopié du paramètre du geste
    /// TIRER (« oui » ou « non ») ; « non » si le geste n'en porte pas (tir forcé par une situation). Faux, pas de champ :
    /// c'est le journal d'avant R113. La Physique ne tire de ce champ aucun effet : la règle est celle de la Décision.
    /// </summary>
    public bool RepliDuTir { get; set; } = true;

    /// <summary>
    /// R51 : le facteur d'erreur d'un geste, sur l'état du pas. R71, R73 : ballon en main, le gardien
    /// provisoire ne subit aucune pression, et tous ses attributs valent « gardien_provisoire.niveau ».
    /// </summary>
    private double FacteurDErreur(PhotoDeLInstant photo, JoueurVu vu, string attribut) => _modele.FacteurDErreur(photo, vu, attribut);

    /// <summary>
    /// R54 : le tir. Trajectoire droite, à vitesse constante, du ballon vers le point visé du but adverse,
    /// l'angle horizontal décalé de z1 × « tir.erreur_angle » × E degrés (positif : vers la gauche du tireur)
    /// et l'élévation de z2 × « tir.erreur_hauteur » × E degrés. Rend faux, avec une anomalie, si le geste ne
    /// peut pas s'exécuter : il n'a alors aucun effet.
    /// </summary>
    private bool Tirer(EtatDuMatch etat, PhotoDeLInstant photo, int rang, Geste geste, Hasard physique, List<Evenement> evenements)
    {
        JoueurSurLeTerrain porteur = etat.Joueurs[rang];
        JoueurVu vu = photo.Joueurs[rang];
        if (LirePoint(geste, "vise_but") is not (double viseY, double viseH))
        {
            evenements.Add(Anomalie(etat.Pas, porteur, geste.Nom, "le geste ne précise pas son « vise_but » (deux nombres : y et h, en mètres)"));
            return false;
        }
        if (!(viseH >= 0.0))
        {
            evenements.Add(Anomalie(etat.Pas, porteur, geste.Nom, "la hauteur visée est négative : le point visé serait sous le terrain"));
            return false;
        }
        double xDuBut = SensDe(porteur.Equipe) * etat.Longueur / 2.0;
        double versX = xDuBut - vu.X, versY = viseY - vu.Y;
        double auSol = Maths.Racine(versX * versX + versY * versY);
        if (!(auSol > 0.0))
        {
            evenements.Add(Anomalie(etat.Pas, porteur, geste.Nom, "le point visé est à la verticale du tireur : le tir n'a pas de direction"));
            return false;
        }

        double vitesse = LireParametre(geste, ListeDActions.ParametreVitesse)?.EnReel() ?? _modele.VitesseMaximaleDuTir(vu);
        if (!(vitesse > 0.0))
        {
            evenements.Add(Anomalie(etat.Pas, porteur, geste.Nom, "la vitesse du tir doit être plus grande que zéro : le ballon ne partirait pas"));
            return false;
        }
        // R132, 4 : le pied écrit par une situation de test passe avant celui que la photo donne.
        string? piedImpose = LireParametre(geste, ListeDActions.ParametrePiedDuTir)?.EnTexte();
        if (piedImpose != null && piedImpose != ModeleDuTir.PiedFort && piedImpose != ModeleDuTir.PiedFaible)
        {
            evenements.Add(Anomalie(etat.Pas, porteur, geste.Nom, $"le « pied_du_tir » du geste vaut « {piedImpose} » : on attend « fort » ou « faible »"));
            return false;
        }

        // Lot 15 : ce tir est-il la frappe d'un penalty (R202) ou d'un coup franc direct (R207) ? Règles éteintes : jamais.
        string? remiseDuTir = RemiseDuTir(porteur);
        double e = remiseDuTir != null ? _modele.FacteurDErreur(photo, vu, "tir", sansPression: true) : FacteurDErreur(photo, vu, "tir");
        // Lot 58 (R287, éteinte dans le jeu) : le tireur qui vient de contrôler un ballon difficile tire moins juste (LeLot58.cs) ; éteinte, le facteur vaut 1.
        e *= FacteurDErreurApresUnControleDifficile(etat, rang);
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
        // R162, 2 : la lecture du gardien, tirée juste après z1 et z2, pour chaque geste TIRER dès que la règle est
        // allumée ; elle ne sert que si l'arrêt la demande (R162, 1), mais le flux ne dépend pas de l'issue.
        // R162 est « sans effet sans R135 » (test de sens 2) : sans l'arrêt du gardien, aucun tirage de plus, le flux ne bouge pas.
        // R186 (lot 12) : en jeu, le gardien ne devine plus ; ce tirage n'est plus fait (R186, 4), et la « lecture_du_gardien »
        // qu'une situation imposerait est sans effet. R186 sans R162 : rien ne change (il n'y avait pas de tirage).
        // Lot 27 (R231) : un tir du jeu parti de près (ni penalty ni coup franc) tire la lecture du gardien aussi, même quand R186 met R162 en réserve ; la même chance q, le même départ.
        bool lectureDeProche = remiseDuTir == null && _modele.LitLeTireur(vu.X, vu.Y, xDuBut);
        double? tirageDeLecture = (_correctionsDuDiagnostic.GardienQuiAnticipe && _tirEtGardien.ArretDuGardien && !_lot12.GardienQuiReagit) || lectureDeProche ? physique.Unite() : null;
        string? lectureImposee = LireParametre(geste, ListeDActions.ParametreLectureDuGardien)?.EnTexte();
        if (lectureImposee != null && lectureImposee != ListeDActions.LectureBonne && lectureImposee != ListeDActions.LectureMauvaise)
        {
            evenements.Add(Anomalie(etat.Pas, porteur, geste.Nom, $"la « lecture_du_gardien » du geste vaut « {lectureImposee} » : on attend « bon » ou « mauvais »"));
            return false;
        }

        // R54, R131, R132 : la dispersion puis la trajectoire, par le modèle du tir (le même calcul que celui que le
        // porteur a fait pour estimer sa chance, R133). Les tirages ne changent pas : z1 puis z2.
        int sens = SensDe(porteur.Equipe);
        string pied = piedImpose ?? (remiseDuTir == null && _modele.AvecPiedDuTir ? _modele.PiedDuTir(photo, vu, viseY) : ModeleDuTir.PiedFort);
        // Lot 27 (R232) : un tir du jeu donne sa distance au centre du but ; un coup franc direct garde le coefficient seul.
        DispersionDuTir dispersion = _modele.Dispersion(vu, vitesse, pied, e, remiseDuTir == null ? ModeleDuTir.DistanceAuCentreDuBut(vu.X, vu.Y, xDuBut) : null);
        TrajectoireDeTir trajectoire;
        if (remiseDuTir == SortesDeRemise.CoupFranc)
        {
            // R207, 3 : vol avec gravité, pour ce tir seulement ; la dispersion s'applique à l'angle de départ.
            if (ModeleDuTir.TrajectoireCourbe(vu.X, vu.Y, 0.0, xDuBut, sens, viseY, viseH, vitesse, dispersion, z1, z2, _gravite) is not TrajectoireDeTir courbe)
            {
                evenements.Add(Anomalie(etat.Pas, porteur, geste.Nom, "à cette vitesse, un coup franc soumis à la gravité n'atteint pas le point visé (R207) : le tir n'a pas de trajectoire"));
                return false;
            }
            trajectoire = courbe;
        }
        else trajectoire = ModeleDuTir.Trajectoire(vu.X, vu.Y, xDuBut, sens, viseY, viseH, vitesse, dispersion, z1, z2);
        // R202, 6 : le gardien d'un penalty choisit son côté avant la frappe : un tirage du flux « physique », à ce pas.
        double? tirageDuPenalty = remiseDuTir == SortesDeRemise.Penalty ? physique.Unite() : null;
        double vx = trajectoire.Vx, vy = trajectoire.Vy, vz = trajectoire.Vz;

        // R54 : le point où la trajectoire coupe le plan de la ligne de but ; vide si elle ne le coupe jamais.
        (double, double)? franchit = trajectoire.Coupe ? (trajectoire.FranchitY, trajectoire.FranchitH) : null;
        double duree = trajectoire.Duree;

        // R69, R135 : le gardien adverse, à sa place de la photo du pas de la frappe.
        JoueurSurLeTerrain? gardien = null;
        double gardienY = 0.0;
        for (int i = 0; i < photo.Joueurs.Count && gardien == null; i++)
            if (photo.Joueurs[i].EstGardien && photo.Joueurs[i].Equipe != porteur.Equipe)
            {
                gardien = etat.Joueurs[i];
                gardienY = photo.Joueurs[i].Y;
            }
        GardienAuTir? gardienVu = remiseDuTir == SortesDeRemise.Penalty ? _modele.GardienDuPenalty(photo, porteur.Equipe) : _modele.GardienAdverse(photo, porteur.Equipe);
        double? pEstime = LireParametre(geste, ListeDActions.ParametrePEstime)?.EnReel();
        CompteursDuTirEtDuGardien.NoterLaFrappe(_modele, vu, sens, xDuBut, viseY, viseH, vitesse, dispersion.Surface, _modele.AvecPiedDuTir ? pied : null, gardienVu);
        // R162, 2 : bon côté si x < q (q du gardien de la photo ; sans gardien, la lecture ne servira pas).
        bool? bonneLecture = tirageDeLecture is double x
            ? lectureImposee != null ? lectureImposee == ListeDActions.LectureBonne : x < (gardienVu?.ChanceDeLecture ?? 0.0)
            : null;
        CompterLaFrappePourLesCorrections(photo, vu, xDuBut, viseY, viseH, vitesse, pEstime);
        double distanceAuBut = Maths.Racine((xDuBut - vu.X) * (xDuBut - vu.X) + vu.Y * vu.Y);
        CompterLaFrappePourLeLot12(photo, vu, sens, xDuBut, pEstime);
        (bool gardienMesure, bool gardienPret, bool gardienPres) = CompterLaFrappePourLeLot13(photo, vu, sens, xDuBut, distanceAuBut);
        int rangDesCorps = CompterLaFrappePourLeLot14(photo, vu, xDuBut, distanceAuBut);

        BallonSurLeTerrain b = etat.Ballon;
        b.Etat = BallonSurLeTerrain.Libre;
        b.Porteur = null;
        b.X = vu.X;
        b.Y = vu.Y;
        b.Hauteur = 0.0;
        b.Vx = vx;
        b.Vy = vy;
        b.Vz = vz;
        b.Retombees = 0;

        int passageDuMur = CompterLeTirDeRemise(etat, photo, vu, remiseDuTir, sens, xDuBut, viseY, distanceAuBut, trajectoire);
        NoterLaFrappeDeLaRemise(etat, porteur, "tir");
        _remiseAJouer = null;
        _frappe = new Frappe("tir", porteur, etat.Pas, vu.X, vu.Y, null, xDuBut, viseY, "tir", "non",
            Array.Empty<(JoueurSurLeTerrain, double, double)>(), new Tir(viseY, viseH, franchit, vx, vy, vz, duree, xDuBut, gardien, gardienY,
                RepliDuTir ? (LireParametre(geste, ListeDActions.ParametreRepli)?.EnTexte() == ListeDActions.RepliOui ? ListeDActions.RepliOui : ListeDActions.RepliNon) : null)
            {
                Trajectoire = trajectoire, GardienVu = gardienVu, Vitesse = vitesse, Surface = dispersion.Surface,
                // R132 sans R131 est sans effet : le champ ne s'écrit qu'avec les deux (la surface n'existe que R131 allumée).
                Pied = _modele.AvecPiedDuTir && dispersion.Surface != null ? pied : null, PEstime = pEstime,
                BonneLecture = bonneLecture, DistanceAuBut = distanceAuBut,
                GardienMesure = gardienMesure, GardienPret = gardienPret, GardienPresDeLaLigne = gardienPres,
                GardienAContrePied = _modele.AContrePied(gardienVu, vu.X, vu.Y, xDuBut, sens, trajectoire),
                RangDesCorps = rangDesCorps,
                // Lot 38 (R248) : le geste d'un tir du pied du jeu (ni penalty ni coup franc direct) : le ballon part « tir.geste » pas après la décision.
                Retard = Lot38.GesteDeFrappe && remiseDuTir == null ? _tirGeste : 0,
                Remise = remiseDuTir, TirageDuPenalty = tirageDuPenalty, PassageDuMur = passageDuMur,
                CoteImposeDuPenalty = tirageDuPenalty != null && lectureImposee != null ? lectureImposee == ListeDActions.LectureBonne : null,
            });
        _dernierToucheur = porteur;
        _contactDuDernierToucheur = CompteursDuLot15.ContactFrappe;
        _pasDuDernierContact = etat.Pas;
        _pasDeLaTrajectoire = etat.Pas;
        return true;
    }

    /// <summary>
    /// Opérations 5 à 7 pour un tir en vol. Le ballon avance d'un segment droit, à vitesse constante (R54) :
    /// sa position se calcule depuis le lieu du tir, sans cumul d'arrondis. Le long du segment, le premier
    /// fait rencontré a lieu : un joueur de champ à « tir.rayon_contre » ou moins, ballon à hauteur de tête
    /// ou moins (R55), avec les positions d'après l'opération 4 ; ou une ligne franchie. Un tir ne se
    /// contrôle pas (R58) et le gardien ne le « prend » pas (R70) : son seul geste est l'arrêt (R69).
    /// </summary>
    private void JouerLeTir(EtatDuMatch etat, IReadOnlyList<Intention> intentions, Geste?[] gestes, bool[] servis, Hasard physique, List<Evenement> evenements)
    {
        Frappe f = _frappe!;
        Tir t = f.Tir!;
        BallonSurLeTerrain b = etat.Ballon;
        // Lot 15 (R206) : une tête au but part au pas qui suit son contact (« Retard » : 1 ; 0 pour tout tir du pied).
        if (etat.Pas - f.Pas < t.Retard) return;
        double debut = (etat.Pas - f.Pas - t.Retard) * DureeDuPas, fin = debut + DureeDuPas;
        double x0 = f.X0 + t.Vx * debut, y0 = f.Y0 + t.Vy * debut;
        double x1 = f.X0 + t.Vx * fin, y1 = f.Y0 + t.Vy * fin;
        // Une élévation négative (erreur vers le bas) ne fait pas passer le ballon sous le terrain : il rase le sol.
        // Lot 15 (R206, R207) : une tête part de la hauteur du contact, un coup franc direct subit la gravité ; la hauteur se
        // lit alors sur la courbe du modèle du tir. Sinon, le calcul d'avant, au bit près.
        bool courbe = t.Trajectoire.H0 != 0.0 || t.Trajectoire.Gravite != 0.0;
        double Hauteur(double instant) => courbe ? ModeleDuTir.HauteurDuVol(t.Trajectoire, instant) : PlusGrand(0.0, t.Vz * instant);

        double partDeSortie = double.PositiveInfinity;
        (string Ligne, double X, double Y, double Part)? sortie = ChercherLaSortie(etat.Longueur, etat.Largeur, x0, y0, x1, y1);
        if (sortie != null) partDeSortie = sortie.Value.Part;

        var premiers = new List<int>();
        double partMin = double.PositiveInfinity;
        for (int i = 0; i < etat.Joueurs.Count; i++)
        {
            JoueurSurLeTerrain j = etat.Joueurs[i];
            // R55 : un joueur de champ autre que le tireur, de l'une ou l'autre équipe, figé ou non.
            if (j.EstGardien || ReferenceEquals(j, f.Passeur)) continue;
            if (EntreeDansLeCercle(x0, y0, x1, y1, j.X, j.Y, _tirRayonContre) is not double part) continue;
            // R242 (lot 33) : un ballon qui part déjà du cercle d'un joueur en s'en éloignant (ou le frôle : v · n = 0) ne le touche pas : aucune collision, donc aucun contre.
            if (Lot33.BallonContreDevie && part == 0.0 && (x1 - x0) * (x0 - j.X) + (y1 - y0) * (y0 - j.Y) >= 0.0) continue;
            // La hauteur ne fait que monter (ou rester au sol) : trop haut à l'entrée du cercle, il le reste.
            if (Hauteur(debut + part * DureeDuPas) > _hauteurTete) continue;
            if (part < partMin) { premiers.Clear(); partMin = part; }
            if (part == partMin) premiers.Add(i);
        }

        if (premiers.Count > 0 && partMin <= partDeSortie)
        {
            Contrer(etat, f, etat.Joueurs[Departager(etat, premiers, physique)], physique, evenements,
                (x0 + partMin * (x1 - x0), y0 + partMin * (y1 - y0), Hauteur(debut + partMin * DureeDuPas)));
            return;
        }
        if (sortie is (string ligne, double x, double y, double partie))
        {
            // R91 : au pas qui suit le franchissement, le tir devient un ballon en l'air ordinaire. Il part de
            // la fin de ce pas-ci : même position, même hauteur, les parts horizontale et verticale de sa
            // vitesse ; la gravité, les rebonds puis le roulement s'appliquent ensuite. Un tir qui rasait le
            // sol (erreur vers le bas) continue en roulant.
            double hauteurALaFin = Hauteur(fin);
            var suite = courbe
                ? new Vol(x1, y1, hauteurALaFin, t.Vx, t.Vy, hauteurALaFin > 0.0 ? ModeleDuTir.VitesseVerticaleDuVol(t.Trajectoire, fin) : 0.0, 0)
                : new Vol(x1, y1, hauteurALaFin, t.Vx, t.Vy, hauteurALaFin > 0.0 ? t.Vz : PlusGrand(0.0, t.Vz), 0);
            if (ligne == LigneDeBut && x * t.XDuBut > 0.0 && t.Franchit is (double fy, double fh))
                AtteindreLeBut(etat, f, t, fy, fh, intentions, gestes, servis, evenements, suite);
            else
                // Ligne de touche, ou ligne de but derrière le tireur : le tir n'a pas atteint le but visé (R54, R63).
                Sortir(etat, ligne, x, y, Hauteur(debut + partie * DureeDuPas), evenements, suite);
            return;
        }
        b.X = x1;
        b.Y = y1;
        b.Hauteur = Hauteur(fin);
    }

    /// <summary>
    /// La part du segment (de 0 à 1) où il entre à « rayon » ou moins du point (px ; py) ; rien s'il n'y
    /// passe pas. Un segment qui commence déjà dans le cercle y entre à la part 0.
    /// </summary>
    private static double? EntreeDansLeCercle(double x0, double y0, double x1, double y1, double px, double py, double rayon)
    {
        double dx = x1 - x0, dy = y1 - y0;
        double fx = x0 - px, fy = y0 - py;
        double a = dx * dx + dy * dy;
        double c = fx * fx + fy * fy - rayon * rayon;
        if (a == 0.0) return c > 0.0 ? null : 0.0;
        double demiB = fx * dx + fy * dy;
        double discriminant = demiB * demiB - a * c;
        if (discriminant < 0.0) return null;
        double racine = Maths.Racine(discriminant);
        double entree = (-demiB - racine) / a, sortie = (-demiB + racine) / a;
        if (sortie < 0.0 || entree > 1.0) return null;
        return entree < 0.0 ? 0.0 : entree;
    }

    /// <summary>
    /// R55 : le tir est contré. Ligne « tir », issue « contre » ; le ballon devient libre, à l'arrêt, à
    /// « tir.rebond_contre » du contreur, dans la direction du tireur tournée de (U − 0,5) ×
    /// « tir.eventail_contre » degrés. « franchit » reste le point que la trajectoire aurait atteint.
    /// Posé hors du terrain, le ballon est sorti (R63), et le dernier joueur à l'avoir touché est le contreur.
    /// </summary>
    private void Contrer(EtatDuMatch etat, Frappe f, JoueurSurLeTerrain contreur, Hasard physique, List<Evenement> evenements, (double X, double Y, double H) entree)
    {
        evenements.Add(LigneDuTir(etat, f, "contre", contreur));
        CompteursDuTirEtDuGardien.NoterLIssue(f.Tir!.Surface, "contre", null);
        CompteursDuLot14.ContresParCorps[f.Tir!.RangDesCorps]++;
        if (f.Tir!.Remise == SortesDeRemise.CoupFranc) CompteursDuLot15.TirsDeCoupFrancContres++;
        _frappe = null;
        _dernierToucheur = contreur;
        _contactDuDernierToucheur = CompteursDuLot15.ContactContre;
        _pasDuDernierContact = etat.Pas;
        _pasDeLaTrajectoire = etat.Pas;

        if (Lot33.BallonContreDevie)
        {
            // R242 (lot 33) : le ballon touche le corps du contreur au point où il entre dans son cercle ; la collision ne rend que la part normale
            // de sa vitesse, multipliée par « ballon_contre.restitution », et garde la part tangente (LeBallonContre.cs). Même géométrie que R217.
            // R273 (lot 51, éteinte dans le jeu) : le contreur est un corps en mouvement, il ajoute sa vitesse au ballon (LeLot51.cs) ; immobile, c'est la loi de R242.
            (double nvx, double nvy) = CorpsEnMouvementDansSaSurface(etat, contreur)
                ? VitesseApresUnCorpsEnMouvement(f.Tir!.Vx, f.Tir.Vy, contreur.Vx, contreur.Vy, entree.X - contreur.X, entree.Y - contreur.Y, _restitutionDuCorps)
                : VitesseApresLeCorps(f.Tir!.Vx, f.Tir.Vy, entree.X - contreur.X, entree.Y - contreur.Y, _restitutionDuCorps);
            BallonSurLeTerrain bc = etat.Ballon;
            bc.X = entree.X; bc.Y = entree.Y; bc.Hauteur = entree.H;
            bc.Vx = nvx; bc.Vy = nvy; bc.Vz = 0.0; bc.Retombees = 0;
            return;
        }
        if (Lot16.TirDevie)
        {
            // R217 : le tir dévié garde sa vitesse ; il repart selon l'endroit du corps qu'il touche (rebond au sol : parts « ballon.rebond » et « ballon.conservation_rebond »).
            double vx = f.Tir!.Vx, vy = f.Tir.Vy, vitesse = Maths.Racine(vx * vx + vy * vy);
            double nx = entree.X - contreur.X, ny = entree.Y - contreur.Y, dn = Maths.Racine(nx * nx + ny * ny);
            if (!(dn > 0.0)) { nx = vitesse > 0.0 ? -vx / vitesse : 0.0; ny = vitesse > 0.0 ? -vy / vitesse : 0.0; }
            else { nx /= dn; ny /= dn; }
            double vn = vx * nx + vy * ny;
            double nvx, nvy;
            // Le ballon entre dans le cercle du contreur en s'en éloignant déjà (il l'effleure) : il garde sa direction et « tir_devie.part_vitesse » de sa vitesse.
            if (vn >= 0.0) { nvx = _tirDeviePartVitesse * vx; nvy = _tirDeviePartVitesse * vy; }
            else
            {
                double vnx = vn * nx, vny = vn * ny, vtx = vx - vnx, vty = vy - vny;
                nvx = -_rebond * vnx + _conservationRebond * vtx;
                nvy = -_rebond * vny + _conservationRebond * vty;
            }
            BallonSurLeTerrain bd = etat.Ballon;
            bd.X = entree.X; bd.Y = entree.Y; bd.Hauteur = entree.H;
            bd.Vx = nvx; bd.Vy = nvy; bd.Vz = 0.0; bd.Retombees = 0;
            return;
        }
        // La direction du tireur, vue du contreur ; s'ils sont au même point, l'inverse de la direction du tir.
        double versX = f.Passeur.X - contreur.X, versY = f.Passeur.Y - contreur.Y;
        double distance = Maths.Racine(versX * versX + versY * versY);
        if (!(distance > 0.0))
        {
            versX = -f.Tir!.Vx;
            versY = -f.Tir.Vy;
            distance = Maths.Racine(versX * versX + versY * versY);
        }
        double angle = (physique.Unite() - 0.5) * _tirEventailContre * DegresEnRadians;
        double cos = Maths.Cosinus(angle), sin = Maths.Sinus(angle);
        double dirX = distance > 0.0 ? (versX * cos - versY * sin) / distance : 0.0;
        double dirY = distance > 0.0 ? (versX * sin + versY * cos) / distance : 0.0;
        double x1 = contreur.X + _tirRebondContre * dirX, y1 = contreur.Y + _tirRebondContre * dirY;

        BallonSurLeTerrain b = etat.Ballon;
        b.X = x1;
        b.Y = y1;
        b.Hauteur = 0.0;
        b.Vx = 0.0;
        b.Vy = 0.0;
        b.Vz = 0.0;
        b.Retombees = 0;
        if (ChercherLaSortie(etat.Longueur, etat.Largeur, contreur.X, contreur.Y, x1, y1) is (string ligne, double sx, double sy, _))
            Sortir(etat, ligne, sx, sy, 0.0, evenements);
    }

    /// <summary>
    /// R56, R69, R64 : le ballon atteint le plan de la ligne de but visée. La ligne « tir » est écrite à ce
    /// pas : « cadre » si |y| &lt; 3,66 et h &lt; 2,44, sinon « non_cadre », sans regarder aucun gardien.
    /// Tir cadré : le gardien tente ARRETER s'il décide (ou si son intention porte ce geste) ; sa portée est
    /// « gardien_provisoire.portee » + « vitesse_plongeon » × max(0, durée du vol − « reaction ») ; l'écart
    /// se mesure entre y et sa largeur AU PAS DE LA FRAPPE. Aucun tirage, aucun attribut. Arrêté : « arret »
    /// (capte), le gardien tient le ballon, là où il est à ce pas. Sinon le ballon sort : but, ou sortie de but.
    /// </summary>
    private void AtteindreLeBut(EtatDuMatch etat, Frappe f, Tir t, double y, double h, IReadOnlyList<Intention> intentions, Geste?[] gestes, bool[] servis, List<Evenement> evenements, Vol suite)
    {
        bool cadre = Maths.Absolu(y) < DemiLargeurDuBut && h < HauteurDuBut;
        // Le gardien juge-t-il ce tir ? (R69 : cadré, un gardien adverse sur le terrain, qui décide ou dont l'intention porte ARRETER.)
        int rangDuGardien = cadre && t.Gardien is JoueurSurLeTerrain g0 ? RangDe(etat, g0) : -1;
        bool juge = rangDuGardien >= 0 && (Decide(intentions[rangDuGardien]) || gestes[rangDuGardien]?.Nom == ListeDActions.Arreter);
        // R162, 4 : le champ « lecture » de la ligne « tir » ne s'écrit que si l'arrêt emploie la lecture (R162, 1).
        t.LectureEmployee = juge && t.BonneLecture != null && _modele.LectureUtile(t.GardienVu, f.X0, f.Y0, t.XDuBut, SensDe(f.Passeur.Equipe), t.Trajectoire);
        evenements.Add(LigneDuTir(etat, f, cadre ? "cadre" : "non_cadre", null));
        CompteursDuTirEtDuGardien.NoterLIssue(t.Surface, cadre ? "cadre" : "non_cadre", cadre ? h : null);
        CompterLeTirArrivePourLeLot15(t, cadre);
        if (!cadre)
        {
            CompteursDesCorrectionsDuDiagnostic.NonCadres++;
            if (Maths.Absolu(y) < DemiLargeurDuBut) CompteursDesCorrectionsDuDiagnostic.NonCadresAuDessus++;
            // Lot 12, compteur (b) : à côté (hors des poteaux), ou au-dessus (entre les poteaux).
            if (Maths.Absolu(y) < DemiLargeurDuBut) CompteursDuLot12.NonCadresAuDessus++;
            else CompteursDuLot12.NonCadresACote++;
        }
        _frappe = null;
        if (cadre && t.Gardien is JoueurSurLeTerrain gardien)
        {
            int rang = rangDuGardien;
            if (juge)
            {
                servis[rang] = true;
                gardien.DernierGeste = ListeDActions.Arreter;
                // R69, ou R135 allumée : le même test que celui que le porteur a compté dans sa chance (R133), sans tirage
                // ici. R162 allumée : le gardien couvre selon le côté lu au pas de la frappe (le tirage est déjà fait).
                bool arrete = _modele.Arrete(t.GardienVu, f.X0, f.Y0, t.XDuBut, SensDe(f.Passeur.Equipe), t.Trajectoire, t.BonneLecture);
                // R202, 6 (lot 15) : l'arrêt d'un penalty a sa règle (le côté choisi avant la frappe), à la place de R135.
                ModeleDuTir.ArretDePenalty? penalty = null;
                if (t.TirageDuPenalty is double tirage && _modele.AvecArretDuGardien)
                {
                    penalty = _modele.ArretDuPenalty(t.GardienVu, f.X0, f.Y0, t.XDuBut, SensDe(f.Passeur.Equipe), t.Trajectoire, tirage, t.CoteImposeDuPenalty);
                    arrete = penalty.Value.Arrete;
                    CompterLeCoteDuPenalty(penalty.Value);
                }
                CompterLArretPourLesCorrections(t, arrete);
                // Lot 12, compteur (a) : les tirs cadrés que le gardien juge, par bande de distance, et les cas sans temps de réaction.
                int bande = CompteursDuLot12.Bande(t.DistanceAuBut);
                CompteursDuLot12.CadresParBande[bande]++;
                bool sansReaction = _modele.SansTempsDeReagir(t.GardienVu, f.X0, f.Y0, t.XDuBut, SensDe(f.Passeur.Equipe), t.Trajectoire);
                if (sansReaction) CompteursDuLot12.CadresSansReaction++;
                // Lot 13, compteurs (b) et (e) : le même tir cadré, selon que le gardien était prêt et sur la ligne tireur–centre du but ; et les contre-pieds.
                if (t.GardienMesure)
                {
                    int rangDuLot13 = CompteursDuLot13.Rang(bande, t.GardienPret, t.GardienPresDeLaLigne);
                    CompteursDuLot13.CadresJuges[rangDuLot13]++;
                    if (!arrete) CompteursDuLot13.ButsJuges[rangDuLot13]++;
                }
                if (t.GardienAContrePied)
                {
                    CompteursDuLot13.TirsAContrePied++;
                    if (!arrete) CompteursDuLot13.ButsAContrePied++;
                }
                if (arrete)
                {
                    CompteursDuLot12.ArretsParBande[bande]++;
                    if (sansReaction) CompteursDuLot12.ArretsSansReaction++;
                    CompteursDuTirEtDuGardien.NoterLArret(h);
                    // R204 (lot 15, éteinte dans le jeu) : au bout des bras, le ballon est repoussé ; compté règle allumée ou non (d).
                    if (RepousserSIlLeFaut(etat, f, t, gardien, penalty, evenements)) return;
                    evenements.Add(new Evenement
                    {
                        Pas = etat.Pas,
                        Genre = "arret",
                        Joueur = gardien.Numero,
                        Equipe = gardien.Equipe,
                        Position = Geometrie.EnCentimetres(gardien.X, gardien.Y),
                        Issue = "capte",
                    });
                    Obtenir(etat, gardien, "gardien", evenements);
                    return;
                }
                CompteursDuLot12.ButsParBande[bande]++;
            }
        }
        // Lot 12, compteur (b) : un tir cadré que personne n'arrête est un but ; la chance que le tireur lui donnait, par tranche.
        if (cadre && t.PEstime is double p) CompteursDuLot12.ButsParTranche[CompteursDuLot12.Tranche(p)]++;
        // Lot 14, compteur (b) : le même but, selon les corps qu'il y avait dans le triangle tireur–poteaux à la frappe.
        if (cadre) CompteursDuLot14.ButsParCorps[t.RangDesCorps]++;
        if (cadre) CompterLeButPourLeLot15(t);
        Sortir(etat, LigneDeBut, t.XDuBut, y, h, evenements, suite);
    }

    /// <summary>La ligne « tir », écrite quand son issue est connue (R54 à R56) : au pas de la frappe, avec « pas_fin », puis « repli » (R113) quand RepliDuTir est vrai.</summary>
    private static Evenement LigneDuTir(EtatDuMatch etat, Frappe f, string issue, JoueurSurLeTerrain? contreur)
    {
        Tir t = f.Tir!;
        return new Evenement
        {
            Pas = f.Pas,
            Genre = "tir",
            Joueur = f.Passeur.Numero,
            Equipe = f.Passeur.Equipe,
            Position = Geometrie.EnCentimetres(f.X0, f.Y0),
            Issue = issue,
            ChampsPropres = new[]
            {
                new Champ("vise_but", Valeur.Point(Geometrie.EnCentimetres(t.ViseY, t.ViseH))),
                new Champ("franchit", t.Franchit is (double y, double h) ? Valeur.Point(Geometrie.EnCentimetres(y, h)) : Valeur.Nul),
                new Champ("contre_par", contreur == null
                    ? Valeur.Nul
                    : Valeur.Objet(new[] { new Champ("equipe", Valeur.De(contreur.Equipe)), new Champ("numero", Valeur.De(contreur.Numero)) })),
                new Champ("pas_fin", Valeur.De(etat.Pas)),
            }.Concat(t.Repli == null ? Array.Empty<Champ>() : new[] { new Champ(ListeDActions.ParametreRepli, Valeur.De(t.Repli)) })
                .Concat(ChampsDuChantier2(t))
                // R162, 4 (règle allumée seulement) : « lecture », « bon » ou « mauvais », quand l'arrêt l'a employée.
                .Concat(t.LectureEmployee && t.BonneLecture is bool bon ? new[] { new Champ("lecture", Valeur.De(bon ? ListeDActions.LectureBonne : ListeDActions.LectureMauvaise)) } : Array.Empty<Champ>())
                // Lot 15 (règles allumées seulement) : « remise » (« penalty », R202 ; « coup_franc », R207) ; « partie » = « tete » (R206).
                .Concat(t.Remise != null ? new[] { new Champ("remise", Valeur.De(t.Remise)) } : Array.Empty<Champ>())
                .Concat(t.Partie != null ? new[] { new Champ("partie", Valeur.De(t.Partie)) } : Array.Empty<Champ>())
                .ToArray(),
        };
    }

    /// <summary>
    /// Chantier 2, les champs ajoutés à la ligne « tir », après ceux d'avant, chacun seulement quand sa règle est allumée :
    /// « vitesse » (au centième) et « surface » (R131) ; « pied_du_tir » (R132 avec R131) ; « p_estime » (au millième, R133 :
    /// absent pour un tir forcé par une situation, qui n'a pas été décidé). Tout éteint : aucun champ, le journal d'avant.
    /// </summary>
    private static IEnumerable<Champ> ChampsDuChantier2(Tir t)
    {
        if (t.Surface != null)
        {
            yield return new Champ(ListeDActions.ParametreVitesse, Valeur.Metres(Geometrie.EnCentimetres(t.Vitesse)));
            yield return new Champ("surface", Valeur.De(t.Surface));
        }
        if (t.Pied != null) yield return new Champ(ListeDActions.ParametrePiedDuTir, Valeur.De(t.Pied));
        if (t.PEstime is double p) yield return new Champ(ListeDActions.ParametrePEstime, Valeur.Fixe(Maths.Arrondir(p * 1000.0), 3));
    }

    // ------------------------------------------------------------------ compteurs du lot de corrections du diagnostic (hors journal)

    /// <summary>
    /// Compteurs (b) et (c) au pas de la frappe : la distance du défenseur de champ le plus proche du tireur ; et, quand
    /// le porteur a estimé sa chance (R133), l'écart entre ce p estimé et le p exact (vrais attributs du gardien) du même
    /// tir, par bande de distance au but. Aucun tirage, rien n'est changé : le calcul exact est celui de R133, relu.
    /// </summary>
    private void CompterLaFrappePourLesCorrections(PhotoDeLInstant photo, JoueurVu tireur, double xDuBut, double viseY, double viseH, double vitesse, double? pEstime)
    {
        CompteursDesCorrectionsDuDiagnostic c = CompteursDesCorrectionsDuDiagnostic;
        c.Regles = _correctionsDuDiagnostic;
        c.Tirs++;
        double plusProche = double.PositiveInfinity;
        foreach (JoueurVu j in photo.Joueurs)
        {
            if (j.Equipe == tireur.Equipe || j.EstGardien) continue;
            double d = Maths.Racine((j.X - tireur.X) * (j.X - tireur.X) + (j.Y - tireur.Y) * (j.Y - tireur.Y));
            if (d < plusProche) plusProche = d;
        }
        c.DefenseurLePlusProcheAuTir[CompteursDesCorrectionsDuDiagnostic.Tranche(CompteursDesCorrectionsDuDiagnostic.TranchesDuDefenseur, plusProche)]++;
        if (plusProche <= CompteursDesCorrectionsDuDiagnostic.DistanceDuDefenseurProche) c.TirsAvecUnDefenseurProche++;
        if (pEstime is not double p) return;
        double versLeBut = Maths.Racine((xDuBut - tireur.X) * (xDuBut - tireur.X) + tireur.Y * tireur.Y);
        int bande = CompteursDesCorrectionsDuDiagnostic.Tranche(CompteursDesCorrectionsDuDiagnostic.BandesDeDistance, versLeBut);
        double exact = (double)_modele.SommeDeLaChance(photo, tireur, viseY, viseH, vitesse, estimee: false) / _modele.UniteDesSommes;
        c.TirsEstimesParBande[bande]++;
        c.SommeDesPEstimes[bande] += p;
        c.SommeDesPExacts[bande] += exact;
    }

    /// <summary>
    /// Lot 12, compteurs (b), (c) et (d) au pas de la frappe : la chance estimée par tranche ; les coéquipiers de champ du
    /// tireur dans la surface adverse ; le tir frappé hors de la surface. Aucun tirage, rien n'est changé.
    /// </summary>
    private void CompterLaFrappePourLeLot12(PhotoDeLInstant photo, JoueurVu tireur, int sens, double xDuBut, double? pEstime)
    {
        CompteursDuLot12 c = CompteursDuLot12;
        c.TirsComptes++;
        bool DansLaSurface(JoueurVu j) => sens * (xDuBut - j.X) <= ModeleDuTir.ProfondeurDeLaSurface && Maths.Absolu(j.Y) <= ModeleDuTir.DemiLargeurDeLaSurface;
        if (!DansLaSurface(tireur)) c.TirsHorsSurface++;
        int coequipiers = 0;
        foreach (JoueurVu j in photo.Joueurs)
            if (j.Equipe == tireur.Equipe && j.Numero != tireur.Numero && !j.EstGardien && DansLaSurface(j)) coequipiers++;
        c.CoequipiersDansLaSurfaceAuTir += coequipiers;
        if (coequipiers == 0) c.TirsSansCoequipierDansLaSurface++;
        if (pEstime is not double p) return;
        int tranche = CompteursDuLot12.Tranche(p);
        c.TirsParTranche[tranche]++;
        c.ChancesParTranche[tranche] += Maths.Arrondir(p * 1000.0);
    }

    /// <summary>
    /// Lot 13, compteur (a) au pas de la frappe, lot allumé ou non : où est le gardien adverse et comment il bouge. Son
    /// avancée devant sa ligne ; son écart à la ligne « tireur → centre du but », mesuré dans son plan ; son écart à la cible
    /// « tenir » que la Décision lui donne à ce pas (si elle l'a dit) ; sa vitesse, et s'il est à s ou moins. Rend ce que
    /// les compteurs (b) liront à l'issue du tir : mesuré, prêt (x = 0 : sa vitesse en largeur ne dépasse pas s), près de
    /// la ligne (0,5 m ou moins). Aucun tirage, rien n'est changé.
    /// </summary>
    private (bool Mesure, bool Pret, bool Pres) CompterLaFrappePourLeLot13(PhotoDeLInstant photo, JoueurVu tireur, int sens, double xDuBut, double distanceAuBut)
    {
        CompteursDuLot13 c = CompteursDuLot13;
        c.Regles = _lot13;
        JoueurVu? g = null;
        foreach (JoueurVu j in photo.Joueurs)
            if (j.EstGardien && j.Equipe != tireur.Equipe) { g = j; break; }
        // Sans gardien, ou tireur dans son plan ou derrière lui : rien à mesurer.
        if (g == null || !(sens * (g.X - tireur.X) > 0.0) || !(sens * (xDuBut - tireur.X) > 0.0)) return (false, false, false);
        int bande = CompteursDuLot12.Bande(distanceAuBut);
        double avancee = sens * (xDuBut - g.X);
        if (avancee < 0.0) avancee = 0.0;
        // La ligne tireur → centre du but, à la profondeur du gardien.
        double part = (g.X - tireur.X) / (xDuBut - tireur.X);
        double ecartALaLigne = Maths.Absolu(tireur.Y + part * (0.0 - tireur.Y) - g.Y);
        double vitesse = Maths.Racine(g.Vx * g.Vx + g.Vy * g.Vy);
        bool pret = !(_modele.ExcesDeVitesseEnLargeur(g) > 0.0), pres = ecartALaLigne <= CompteursDuLot13.PresDeLaLigne;
        c.Frappes[bande]++;
        c.SommeDesAvancees[bande] += Maths.Arrondir(avancee * 100.0);
        c.SommeDesEcartsALaLigne[bande] += Maths.Arrondir(ecartALaLigne * 100.0);
        c.SommeDesVitesses[bande] += Maths.Arrondir(vitesse * 100.0);
        if (vitesse <= _modele.VitesseDArretNet(g)) c.FrappesGardienArrete[bande]++;
        if (pret) c.FrappesGardienPret[bande]++;
        int rang = g.Equipe == Evenement.EquipeA ? 0 : 1;
        if (c.PasDeLEcartALaPlace[rang] == photo.Pas)
        {
            c.FrappesAvecUnePlace[bande]++;
            c.SommeDesEcartsALaPlace[bande] += Maths.Arrondir(c.EcartALaPlace[rang] * 100.0);
        }
        return (true, pret, pres);
    }

    /// <summary>
    /// Lot 14, compteurs (a), (b), (c), (d) et la part « au tir » de (g), au pas de la frappe, lot allumé ou non : la
    /// distance du défenseur de champ le plus proche du tireur, et du plus proche devant lui (le filtre de R200) ; les
    /// défenseurs de champ dans le triangle tireur–poteaux (le centre du joueur strictement dans le triangle) ; le délai
    /// entre l'obtention du ballon et le tir, et, pour un tir à 0,3 s ou moins qui suit l'arrivée d'une passe au sol attendue,
    /// ce que la Décision a noté de ce vol (un désigné ? sinon pourquoi ? un couvreur ?) ; la pression de R35 et celle de
    /// R200 ; les joueurs de champ hors de la ligne défensive plus près de leur but que le ballon. Rend le rang (bande, corps)
    /// que les compteurs (b) liront à l'issue du tir. Aucun tirage, rien n'est changé.
    /// </summary>
    private int CompterLaFrappePourLeLot14(PhotoDeLInstant photo, JoueurVu tireur, double xDuBut, double distanceAuBut)
    {
        CompteursDuLot14 c = CompteursDuLot14;
        c.Regles = _lot14;
        int bande = CompteursDuLot12.Bande(distanceAuBut);
        c.Frappes[bande]++;

        // (a) et (b).
        double plusProche = double.PositiveInfinity, devant = double.PositiveInfinity;
        int corps = 0;
        string equipeQuiDefend = tireur.Equipe == Evenement.EquipeA ? Evenement.EquipeB : Evenement.EquipeA;
        int rangDeLEquipe = equipeQuiDefend == Evenement.EquipeA ? 0 : 1;
        int sensDeLaDefense = photo.SensDe(equipeQuiDefend);
        double uDuBallon = (tireur.X + sensDeLaDefense * photo.Longueur / 2.0) * sensDeLaDefense;
        bool horsLigneConnu = c.PasDuHorsLigne[rangDeLEquipe] == photo.Pas;
        foreach (JoueurVu j in photo.Joueurs)
        {
            if (j.Equipe == tireur.Equipe || j.EstGardien) continue;
            double d = Maths.Racine((j.X - tireur.X) * (j.X - tireur.X) + (j.Y - tireur.Y) * (j.Y - tireur.Y));
            if (d < plusProche) plusProche = d;
            if (ModeleDuTir.CosinusDeFace(tireur.X, tireur.Y, xDuBut, j.X, j.Y) > 0.0 && d < devant) devant = d;
            if (DansLeTriangleDuTir(tireur.X, tireur.Y, xDuBut, j.X, j.Y)) corps++;
            // (g) : hors de la ligne défensive (dit par la Décision à ce pas), et plus près de sa ligne de but que le ballon.
            if (horsLigneConnu && j.Numero is >= 0 and < 64 && (c.HorsLigne[rangDeLEquipe] & (1L << j.Numero)) != 0)
            {
                c.HorsLigneAuTir[bande]++;
                double u = (j.X + sensDeLaDefense * photo.Longueur / 2.0) * sensDeLaDefense;
                if (u <= uDuBallon) c.HorsLigneDerriereLeBallon[bande]++;
            }
        }
        if (!double.IsPositiveInfinity(plusProche))
        {
            c.FrappesAvecUnDefenseur[bande]++;
            c.SommeDuPlusProche[bande] += Maths.Arrondir(plusProche * 100.0);
            if (plusProche <= CompteursDuLot14.TresPres) c.PlusProcheTresPres[bande]++;
            if (plusProche <= CompteursDuLot14.Pres) c.PlusProchePres[bande]++;
        }
        if (!double.IsPositiveInfinity(devant))
        {
            c.FrappesAvecUnDefenseurDevant[bande]++;
            c.SommeDuPlusProcheDevant[bande] += Maths.Arrondir(devant * 100.0);
            if (devant <= CompteursDuLot14.TresPres) c.DevantTresPres[bande]++;
            if (devant <= CompteursDuLot14.Pres) c.DevantPres[bande]++;
        }
        int rang = CompteursDuLot14.Rang(bande, corps);
        c.TirsParCorps[rang]++;

        // (d) : les deux pressions, calculées toutes deux quelle que soit la règle (un gardien qui tire n'en subit aucune).
        if (!tireur.EstGardien)
        {
            double pression = _modele.Pression(photo, tireur), deFace = _modele.PressionDeFace(photo, tireur);
            c.SommeDesPressions[bande] += Maths.Arrondir(pression * 1000.0);
            c.SommeDesPressionsDeFace[bande] += Maths.Arrondir(deFace * 1000.0);
            if (pression > 0.0) c.FrappesSousPression[bande]++;
            if (deFace > 0.0) c.FrappesSousPressionDeFace[bande]++;
        }

        // (c) : le délai depuis l'obtention (rien si le tireur ne tenait pas le ballon : tir forcé par une situation).
        if (photo.Obtention is not ObtentionVue obtention) return rang;
        long delai = photo.Pas - obtention.Pas;
        c.TirsAvecObtention++;
        c.SommeDesDelais += delai;
        if (delai > CompteursDuLot14.PasDUneSeconde) { c.TirsPlusTard++; return rang; }
        if (delai > CompteursDuLot14.PasDUnTirImmediat) { c.TirsDansLaSeconde++; return rang; }
        c.TirsImmediats++;
        var arrivee = c.ArriveeSuivie[rangDeLEquipe];
        if (arrivee.PasDeLObtention != obtention.Pas || arrivee.Numero != tireur.Numero) return rang;
        c.TirsImmediatsApresUnePasse++;
        if (arrivee.AvecUnCouvreur) c.TirsImmediatsAvecUnCouvreur++;
        if (arrivee.AvecUnDesigne) c.TirsImmediatsAvecUnDesigne++;
        else
        {
            if (arrivee.Raison is >= 0 and < CompteursDuLot14.Raisons) c.TirsImmediatsSansDesigne[arrivee.Raison]++;
            if (arrivee.SansNonDepasse) c.TirsImmediatsSansNonDepasse++;
        }
        return rang;
    }

    /// <summary>
    /// Lot 14, compteur (b) : le point (jx ; jy) est-il strictement dans le triangle « tireur – les deux poteaux du but
    /// visé » ? Le centre du joueur, sans son rayon de contre : une lecture de compteur, pas une règle du jeu.
    /// </summary>
    internal static bool DansLeTriangleDuTir(double tx, double ty, double xDuBut, double jx, double jy)
    {
        static double Croix(double ax, double ay, double bx, double by, double px, double py) => (bx - ax) * (py - ay) - (by - ay) * (px - ax);
        double c1 = Croix(tx, ty, xDuBut, -DemiLargeurDuBut, jx, jy);
        double c2 = Croix(xDuBut, -DemiLargeurDuBut, xDuBut, DemiLargeurDuBut, jx, jy);
        double c3 = Croix(xDuBut, DemiLargeurDuBut, tx, ty, jx, jy);
        return (c1 > 0.0 && c2 > 0.0 && c3 > 0.0) || (c1 < 0.0 && c2 < 0.0 && c3 < 0.0);
    }

    /// <summary>Compteur (d) : un tir cadré jugé par le gardien, selon la lecture employée (ou sans lecture), et son arrêt.</summary>
    private void CompterLArretPourLesCorrections(Tir t, bool arrete)
    {
        CompteursDesCorrectionsDuDiagnostic c = CompteursDesCorrectionsDuDiagnostic;
        if (!t.LectureEmployee || t.BonneLecture is not bool bon)
        {
            c.TirsJugesSansLecture++;
            if (arrete) c.ArretsSansLecture++;
        }
        else if (bon)
        {
            c.LecturesBonnes++;
            if (arrete) c.ArretsSurBonneLecture++;
        }
        else
        {
            c.LecturesMauvaises++;
            if (arrete) c.ArretsSurMauvaiseLecture++;
        }
    }

    /// <summary>La ligne d'une frappe en cours qui se termine sans contact : « sortie » ou « sans_suite » pour une passe, « non_cadre » ou « sans_suite » pour un tir.</summary>
    private static Evenement LigneDeFinDeFrappe(EtatDuMatch etat, Frappe f, bool finDePeriode, double x, double y) =>
        f.Tir != null
            ? LigneDuTir(etat, f, finDePeriode ? "sans_suite" : "non_cadre", null)
            : LigneDeLaFrappe(etat, f, finDePeriode ? "sans_suite" : "sortie", x, y, null);
}
