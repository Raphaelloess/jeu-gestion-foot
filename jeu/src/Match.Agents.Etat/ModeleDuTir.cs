using Jeu.Noyau;

namespace Jeu.Match.Agents.Etat;

/// <summary>
/// R131, R132 : la dispersion d'un tir. « SigmaH » et « SigmaV » sont en degrés, HORS le facteur E de R51 ; l'écart-type réel est SigmaH × E et SigmaV × E. « Surface » : la surface de frappe (R131 allumée), sinon rien.
/// « Montee » (R159, lot de corrections du diagnostic) : le déplacement b(v) du centre de la dispersion en élévation, en degrés ; 0 quand la règle est éteinte (rien n'est alors ajouté à l'écart).
/// </summary>
public readonly record struct DispersionDuTir(double SigmaH, double SigmaV, double E, string? Surface, double Montee = 0.0);

/// <summary>
/// R54 : ce que la frappe d'un tir fixe. Vitesses en mètres par seconde dans le repère du terrain ; « Coupe » : la
/// trajectoire coupe le plan de la ligne de but visée ; alors « FranchitY », « FranchitH » sont le point où elle le coupe et
/// « Duree » le temps pour y arriver. « DirX », « DirY » : sa direction au sol ; « CosElevation », « SinElevation » : sa pente.
/// </summary>
public readonly record struct TrajectoireDeTir(double Vx, double Vy, double Vz, bool Coupe, double FranchitY, double FranchitH, double Duree,
    double DirX, double DirY, double CosElevation, double SinElevation);

/// <summary>
/// Le gardien adverse tel que la photo du pas de la frappe le montre (R69, R135) : sa place, son plan (R135, 1 : la
/// parallèle à sa ligne de but qui passe par lui, sa distance à la ligne bornée à 0), la hauteur de son centre (R135, 3)
/// et les valeurs de R135, 5 lues sur ses attributs. Les valeurs de R135 ne sont lues que règle allumée.
/// </summary>
public sealed record GardienAuTir(string Equipe, int Numero, double X, double Y, double PlanX, double Avancee, double HauteurDuCentre,
    double Reaction, double VitesseDePlongeon, double PorteeSansBouger, double PorteeDePlongeon, double DureeDuPlongeon)
{
    /// <summary>R162 : q, la chance que ce gardien lise le bon côté (son attribut « anticipation ») ; 0 quand la règle est éteinte.</summary>
    public double ChanceDeLecture { get; init; }
}

/// <summary>R134 : le point visé (repère du terrain : y, puis hauteur) et la vitesse retenus, avec la somme entière de R133 de ce candidat et la plus grande somme sans contre des candidats (le p0 de R113). Les sommes se rapportent à <see cref="ModeleDuTir.UniteDesSommes"/> (10¹⁰ ; 10¹⁵ avec R158 ou R162).</summary>
public readonly record struct ViseeDuTir(double ViseY, double ViseH, double Vitesse, long Somme, long SommeSansContre, int RangDuPoint, int RangDeLaHauteur, int RangDeLaVitesse);

/// <summary>
/// LE MODÈLE DU TIR (chantier 2 de l'audit du 2026-12-20, R131 à R135 ; spécification
/// specs/moteur-de-match/05-chantier-2-tir-et-gardien.md). Un seul exemplaire de ce qui calcule un tir, lu par la Décision
/// (ce que le porteur estime) et par la Physique (ce qui arrive) : la pression (R35) et le facteur d'erreur E (R51), la
/// dispersion (R131, R132), la trajectoire (R54), le contre lu sur la photo (R55), l'arrêt (R69, ou R135), la chance d'un
/// tir (R133) et le choix de la visée (R134). Rien d'autre ne calcule un tir.
///
/// COMPORTEMENT RÉEL REPRODUIT (fiche recherche/tactique/10) : la dispersion grandit avec la vitesse du ballon, peu en
/// largeur, beaucoup en hauteur, davantage au cou-de-pied et du pied faible ; un tireur choisit son coin selon le gardien et
/// ce qui bouche la ligne ; un gardien arrête après un délai de réaction, par un plongeon de portée et de vitesse bornées.
/// Aucun chiffre n'est visé. SANS SOURCE : les points C2-1 à C2-19 de la spécification.
///
/// REPÈRE : tout est calculé dans le repère du terrain (x, y), sur la photo du pas, pour que la Décision et la Physique
/// fassent les mêmes opérations dans le même ordre (test exact des 196 nœuds, S83). AUCUN TIRAGE ici.
///
/// LOT DE CORRECTIONS DU DIAGNOSTIC (2026-12-21, R158, R159, R162 ; spécification
/// specs/moteur-de-match/08-lot-de-corrections-du-diagnostic.md), trois interrupteurs éteints par défaut :
/// - R159, « la frappe forte monte » : le centre de la dispersion en élévation se déplace de b(v) degrés (les tirs rapides
///   visés au sol montent souvent à plus de 50 cm : J. Biomech. 72, 2018, fiche 10 §1). Décision et Physique, même calcul.
/// - R162, « le gardien part avant la frappe » : selon qu'il a lu le bon côté ou non (tirage de la Physique), il couvre
///   avec 0,22 s d'avance ou avec ce retard en plus de sa réaction (330 penaltys, Frontiers 2018, fiche 10 §2).
/// - R158, « le tireur ne connaît pas la portée du gardien » : CE QUI SÉPARE DÉSORMAIS LE PORTEUR DE LA PHYSIQUE (R133,
///   5). Le porteur voit la place, la taille et la posture du gardien, pas ses réflexes ni son anticipation : il lit la
///   même grille et les mêmes trajectoires avec un arrêt ESTIMÉ entre 0 et 1 (la part des gardiens possibles qui
///   arrêteraient ce ballon). La Physique, elle, garde l'arrêt EXACT (vrais attributs). Règle éteinte : même fonction.
/// SANS SOURCE : les points CD-1 à CD-4 et CD-10 à CD-13 de cette spécification.
///
/// INTERRUPTEURS (un par règle, éteints par défaut) : éteints, ce module rend ce que R54 et R69 rendaient, au bit près
/// (dispersion « tir.erreur_angle » et « tir.erreur_hauteur » ; arrêt par la portée en largeur).
/// </summary>
public sealed class ModeleDuTir
{
    public const double DemiLargeurDuBut = 3.66, HauteurDuBut = 2.44;
    /// <summary>La surface de réparation (Lois du jeu) : des données du terrain, pas des valeurs de réglage.</summary>
    public const double ProfondeurDeLaSurface = 16.5, DemiLargeurDeLaSurface = 20.16;
    private const double DegresEnRadians = Maths.Pi / 180.0;

    public const string PiedFort = "fort", PiedFaible = "faible";
    public const string SurfaceInterieur = "interieur", SurfaceCouDePied = "cou_de_pied";
    public const string PiedDroit = "droit", PiedGauche = "gauche";
    /// <summary>Les attributs du chantier 2 (modèle de données, 4.1) et leur valeur quand le fichier d'équipe ne les écrit pas.</summary>
    public const string AttributPied = "pied", AttributPiedFaible = "pied_faible", AttributReflexes = "reflexes";
    public const long AttributParDefaut = 50;

    /// <summary>Les valeurs de réglage du chantier 2 (section 3 de la spécification), dans l'ordre du fichier.</summary>
    public static readonly IReadOnlyList<string> ReglagesLus = new[]
    {
        "tir.vitesse_ref", "tir.sigma_h_ref", "tir.sigma_v_ref", "tir.exposant_h", "tir.exposant_v", "tir.facteur_cou_de_pied",
        "tir.part_vitesse_interieur", "tir.pied_faible_h", "tir.pied_faible_v", "tir.marge_min", "tir.nombre_de_points",
        "tir.part_vitesse_basse", "tir.part_vitesse_moyenne", "tir.part_vitesse_haute", "tir.bonus_tirs_de_loin",
        "gardien.reaction_lente", "gardien.reaction_vive", "gardien.plongeon_lent", "gardien.plongeon_vif", "gardien.part_envergure",
        "gardien.deplacement_plongeon", "gardien.part_extension", "gardien.hauteur_centre", "gardien.hauteur_centre_basse",
        "gardien.vitesse_laterale", "gardien.avancee_tir", "gardien.avancee_loin", "gardien.distance_loin", "gardien.distance_fermeture",
    };

    // --- R133 : la grille. 14 valeurs par axe (les centres des 12 tranches de 0,5 entre −3 et +3, plus ±3 pour la masse
    // au-delà, que NormalePlafonnee pose en ±3) et leurs poids ENTIERS, en cent-millièmes : la somme fait exactement
    // 100 000 par axe, et la somme des nœuds se fait en entiers. Sans cela, deux coins symétriques différeraient d'un
    // dernier bit selon l'ordre d'addition, et l'égalité de R134 serait tirée au sort par l'arrondi.
    public static readonly IReadOnlyList<double> Z = new[] { -3.0, -2.75, -2.25, -1.75, -1.25, -0.75, -0.25, 0.25, 0.75, 1.25, 1.75, 2.25, 2.75, 3.0 };
    public static readonly IReadOnlyList<long> Poids = new long[] { 135, 486, 1654, 4406, 9185, 14988, 19146, 19146, 14988, 9185, 4406, 1654, 486, 135 };
    /// <summary>La somme de tous les nœuds : 100 000 × 100 000. p = somme / Unite (R158 et R162 éteintes).</summary>
    public const long Unite = 10_000_000_000L;
    /// <summary>R158, 5 : l'arrêt d'un nœud en cent-millièmes (0 : jamais arrêté ; 100 000 : toujours).</summary>
    public const int ArretCertain = 100_000;
    /// <summary>R158, 5 et R162, 5 : la somme de tous les nœuds quand un nœud peut être arrêté « en partie » : 10¹⁵.</summary>
    public const long UniteAvecArretPartiel = Unite * ArretCertain;
    private const int Noeuds = 14;

    // --- Les interrupteurs (hors du fichier de réglages ; MoteurAgents les règle, mêmes noms).
    /// <summary>R131 : la dispersion suit la vitesse du ballon. Éteinte : « tir.erreur_angle » × E et « tir.erreur_hauteur » × E (R54).</summary>
    public bool AvecDispersionDuTir { get; set; }
    /// <summary>R132 : le pied du tir. Sans effet sans R131.</summary>
    public bool AvecPiedDuTir { get; set; }
    /// <summary>R135 : l'arrêt du gardien dans son plan. Éteinte : R69.</summary>
    public bool AvecArretDuGardien { get; set; }
    /// <summary>R139 : le gardien court avec ses attributs « vitesse » et « acceleration ». Éteinte : « gardien_provisoire.vitesse » et « .acceleration » (R73).</summary>
    public bool AvecGardienSelonSesAttributs { get; set; }

    // --- Lot de corrections du diagnostic (R158, R159, R162), éteintes par défaut.
    /// <summary>R158 : le porteur estime l'arrêt sans connaître les réflexes ni l'anticipation du gardien. Sans effet sans R135. Éteinte : la chance lit l'arrêt exact.</summary>
    public bool AvecPorteeEstimee { get; set; }
    /// <summary>R159 : la frappe monte de b(v) au-dessus du point visé. Sans effet sans R131. Éteinte : l'écart d'élévation est z2 × σ_v × E.</summary>
    public bool AvecFrappeQuiMonte { get; set; }
    /// <summary>R162 : le gardien couvre selon qu'il a lu le bon côté ou non. Sans effet sans R135. Éteinte : R135 tel quel.</summary>
    public bool AvecGardienQuiAnticipe { get; set; }

    /// <summary>
    /// Vrai quand un nœud de la grille peut être arrêté « en partie » (R158 ou R162 allumée, avec R135) : les sommes sont
    /// alors sur 10¹⁵ ; sinon sur 10¹⁰, au bit près celles d'avant le lot.
    /// </summary>
    public bool ArretPartiel => AvecArretDuGardien && (AvecPorteeEstimee || AvecGardienQuiAnticipe);

    /// <summary>Ce à quoi une somme de R133 de ce modèle se rapporte : p = somme / UniteDesSommes.</summary>
    public long UniteDesSommes => ArretPartiel ? UniteAvecArretPartiel : Unite;

    // --- Valeurs réemployées (déjà lues par la Physique et la Décision ; demandées ici une fois de plus, sans effet sur l'en-tête).
    private readonly double _pressionRayon, _partPression, _partCourse, _baseTechnique;
    private readonly double _vitessePlancher, _vitesseEtendue, _accelerationPlancher, _accelerationEtendue;
    private readonly double _gardienVitesse, _gardienAcceleration, _gardienNiveau, _gardienPortee, _gardienVitessePlongeon, _gardienReaction;
    private readonly double _tirVitessePlancher, _tirVitesseEtendue, _tirErreurAngle, _tirErreurHauteur, _tirRayonContre, _hauteurTete;

    // --- Valeurs du chantier 2.
    public double VitesseRef { get; }
    public double SigmaHRef { get; }
    public double SigmaVRef { get; }
    public double ExposantH { get; }
    public double ExposantV { get; }
    public double FacteurCouDePied { get; }
    public double PartVitesseInterieur { get; }
    public double PiedFaibleH { get; }
    public double PiedFaibleV { get; }
    public double MargeMin { get; }
    public int NombreDePoints { get; }
    public IReadOnlyList<double> PartsDeVitesse { get; }
    public double BonusTirsDeLoin { get; }
    public double ReactionLente { get; }
    public double ReactionVive { get; }
    public double PlongeonLent { get; }
    public double PlongeonVif { get; }
    public double PartEnvergure { get; }
    public double DeplacementPlongeon { get; }
    public double PartExtension { get; }
    public double HauteurCentre { get; }
    public double HauteurCentreBasse { get; }
    public double VitesseLaterale { get; }
    public double AvanceeTir { get; }
    public double AvanceeLoin { get; }
    public double DistanceLoin { get; }
    public double DistanceFermeture { get; }

    // --- Valeurs du lot de corrections du diagnostic (R159, R162, R163).
    public double MonteeRef { get; }
    public double DepartAnticipe { get; }
    public double LectureLente { get; }
    public double LectureVive { get; }
    public double AvanceeMaxTir { get; }

    /// <summary>
    /// Toutes les valeurs se demandent ici, avant l'en-tête du journal, que le chantier soit allumé ou non (une valeur du
    /// fichier jamais demandée serait listée « non lue »). Éteint, aucune des valeurs nouvelles ne sert.
    /// </summary>
    public ModeleDuTir(LecteurDeReglages r)
    {
        _pressionRayon = r.Demander("pression.rayon");
        _partPression = r.Demander("execution.part_pression");
        _partCourse = r.Demander("execution.part_course");
        _baseTechnique = r.Demander("execution.base_technique");
        _vitessePlancher = r.Demander("deplacement.vitesse_plancher");
        _vitesseEtendue = r.Demander("deplacement.vitesse_etendue");
        _accelerationPlancher = r.Demander("deplacement.acceleration_plancher");
        _accelerationEtendue = r.Demander("deplacement.acceleration_etendue");
        _gardienVitesse = r.Demander("gardien_provisoire.vitesse");
        _gardienAcceleration = r.Demander("gardien_provisoire.acceleration");
        _gardienNiveau = r.Demander("gardien_provisoire.niveau");
        _gardienPortee = r.Demander("gardien_provisoire.portee");
        _gardienVitessePlongeon = r.Demander("gardien_provisoire.vitesse_plongeon");
        _gardienReaction = r.Demander("gardien_provisoire.reaction");
        _tirVitessePlancher = r.Demander("tir.vitesse_plancher");
        _tirVitesseEtendue = r.Demander("tir.vitesse_etendue");
        _tirErreurAngle = r.Demander("tir.erreur_angle");
        _tirErreurHauteur = r.Demander("tir.erreur_hauteur");
        _tirRayonContre = r.Demander("tir.rayon_contre");
        _hauteurTete = r.Demander("ballon.hauteur_tete");
        double distanceMaxDuTir = r.Demander("tir.distance_max");

        VitesseRef = PlusGrandQueZero(r, "tir.vitesse_ref", "une vitesse en mètres par seconde, plus grande que 0");
        SigmaHRef = PlusGrandQueZero(r, "tir.sigma_h_ref", "un angle en degrés, plus grand que 0");
        SigmaVRef = PlusGrandQueZero(r, "tir.sigma_v_ref", "un angle en degrés, plus grand que 0");
        ExposantH = Positif(r, "tir.exposant_h", "un exposant positif ou nul (0 : la vitesse ne change pas la dispersion en largeur)");
        ExposantV = Positif(r, "tir.exposant_v", "un exposant positif ou nul (0 : la vitesse ne change pas la dispersion en hauteur)");
        FacteurCouDePied = AuMoinsUn(r, "tir.facteur_cou_de_pied", "un facteur d'au moins 1 (1 : le cou-de-pied aussi précis que l'intérieur)");
        PartVitesseInterieur = DeZeroAUn(r, "tir.part_vitesse_interieur", "une part de 0 à 1 de la vitesse maximale du tireur");
        PiedFaibleH = AuMoinsUn(r, "tir.pied_faible_h", "un facteur d'au moins 1 (1 : le pied faible aussi précis que le pied fort)");
        PiedFaibleV = AuMoinsUn(r, "tir.pied_faible_v", "un facteur d'au moins 1 (1 : le pied faible aussi précis que le pied fort)");
        MargeMin = r.Demander("tir.marge_min");
        if (!(MargeMin >= 0.0 && MargeMin < HauteurDuBut / 2.0))
            throw LecteurDeReglages.MauvaisReglage("tir.marge_min", "une distance en mètres, de 0 inclus à 1,22 exclu : à 1,22 ou plus, la hauteur visée « haut » passerait sous la mi-hauteur");
        double points = r.Demander("tir.nombre_de_points");
        if (!(points >= 2.0 && points <= 99.0 && points == (int)points))
            throw LecteurDeReglages.MauvaisReglage("tir.nombre_de_points", "un nombre entier de points visés par hauteur, de 2 à 99");
        NombreDePoints = (int)points;
        // « tir.parts_de_vitesse » de la spécification : trois valeurs nommées (le fichier ne porte pas de liste).
        string[] nomsDesParts = { "tir.part_vitesse_basse", "tir.part_vitesse_moyenne", "tir.part_vitesse_haute" };
        var parts = new double[nomsDesParts.Length];
        for (int i = 0; i < parts.Length; i++)
        {
            string nom = nomsDesParts[i];
            parts[i] = r.Demander(nom);
            if (!(parts[i] > 0.0 && parts[i] <= 1.0))
                throw LecteurDeReglages.MauvaisReglage(nom, "une part de la vitesse maximale du tireur, plus grande que 0 et d'au plus 1");
        }
        PartsDeVitesse = parts;
        BonusTirsDeLoin = Positif(r, "tir.bonus_tirs_de_loin", "un bonus de note positif ou nul");
        ReactionLente = PlusGrandQueZero(r, "gardien.reaction_lente", "un nombre de secondes plus grand que 0");
        ReactionVive = r.Demander("gardien.reaction_vive");
        if (!(ReactionVive >= 0.0 && ReactionVive <= ReactionLente))
            throw LecteurDeReglages.MauvaisReglage("gardien.reaction_vive", "un nombre de secondes de 0 à la valeur de gardien.reaction_lente");
        PlongeonLent = PlusGrandQueZero(r, "gardien.plongeon_lent", "une vitesse en mètres par seconde, plus grande que 0");
        PlongeonVif = r.Demander("gardien.plongeon_vif");
        if (!(PlongeonVif >= PlongeonLent))
            throw LecteurDeReglages.MauvaisReglage("gardien.plongeon_vif", "une vitesse en mètres par seconde, au moins égale à gardien.plongeon_lent");
        PartEnvergure = PlusGrandQueZero(r, "gardien.part_envergure", "une part de la taille, plus grande que 0");
        DeplacementPlongeon = Positif(r, "gardien.deplacement_plongeon", "une distance en mètres, positive ou nulle");
        PartExtension = PlusGrandQueZero(r, "gardien.part_extension", "une part de la taille, plus grande que 0");
        HauteurCentre = r.Demander("gardien.hauteur_centre");
        if (!(HauteurCentre >= 0.0 && HauteurCentre <= HauteurDuBut))
            throw LecteurDeReglages.MauvaisReglage("gardien.hauteur_centre", "une hauteur en mètres, de 0 à 2,44 (la barre)");
        HauteurCentreBasse = r.Demander("gardien.hauteur_centre_basse");
        if (!(HauteurCentreBasse >= 0.0 && HauteurCentreBasse <= HauteurCentre))
            throw LecteurDeReglages.MauvaisReglage("gardien.hauteur_centre_basse", "une hauteur en mètres, de 0 à la valeur de gardien.hauteur_centre");
        VitesseLaterale = PlusGrandQueZero(r, "gardien.vitesse_laterale", "une vitesse en mètres par seconde, plus grande que 0");
        AvanceeTir = Positif(r, "gardien.avancee_tir", "une distance en mètres, positive ou nulle");
        AvanceeLoin = r.Demander("gardien.avancee_loin");
        if (!(AvanceeLoin >= AvanceeTir))
            throw LecteurDeReglages.MauvaisReglage("gardien.avancee_loin", "une distance en mètres, au moins égale à gardien.avancee_tir");
        DistanceLoin = r.Demander("gardien.distance_loin");
        if (!(DistanceLoin > distanceMaxDuTir))
            throw LecteurDeReglages.MauvaisReglage("gardien.distance_loin", "une distance en mètres, plus grande que tir.distance_max");
        DistanceFermeture = Positif(r, "gardien.distance_fermeture", "une distance en mètres, positive ou nulle (0 : le gardien ne ferme jamais)");
        DistanceMaxDuTir = distanceMaxDuTir;
        // R135, 5 : τ_p = (r_p − r0) / v_p n'a de sens que si le plongeon porte plus loin que les bras, pour toute taille admise (150 à 210 cm).
        if (!(DeplacementPlongeon + (PartExtension - PartEnvergure) * 1.5 >= 0.0 && DeplacementPlongeon + (PartExtension - PartEnvergure) * 2.1 >= 0.0))
            throw LecteurDeReglages.MauvaisReglage("gardien.part_extension", "une part telle que le plongeon porte au moins aussi loin que les bras : gardien.deplacement_plongeon + (gardien.part_extension − gardien.part_envergure) × taille, positif ou nul pour une taille de 1,50 à 2,10 m");

        // Lot de corrections du diagnostic (R159, R162, R163) : demandées règles allumées ou non.
        MonteeRef = Positif(r, "tir.montee_ref", "un angle en degrés, positif ou nul (0 : la frappe ne monte pas)");
        DepartAnticipe = Positif(r, "gardien.depart_anticipe", "un nombre de secondes, positif ou nul");
        LectureLente = r.Demander("gardien.lecture_lente");
        if (!(LectureLente >= 0.5 && LectureLente <= 1.0))
            throw LecteurDeReglages.MauvaisReglage("gardien.lecture_lente", "une probabilité de 0,5 à 1 (0,5 : le gardien devine au hasard)");
        LectureVive = r.Demander("gardien.lecture_vive");
        if (!(LectureVive >= LectureLente && LectureVive <= 1.0))
            throw LecteurDeReglages.MauvaisReglage("gardien.lecture_vive", "une probabilité de la valeur de gardien.lecture_lente à 1");
        AvanceeMaxTir = r.Demander("gardien.avancee_max_tir");
        if (!(AvanceeMaxTir >= AvanceeTir))
            throw LecteurDeReglages.MauvaisReglage("gardien.avancee_max_tir", "une distance en mètres, au moins égale à gardien.avancee_tir");
    }

    /// <summary>« tir.distance_max » (R40), relue ici pour R137.</summary>
    public double DistanceMaxDuTir { get; }

    private static double PlusGrandQueZero(LecteurDeReglages r, string nom, string attendu)
    {
        double v = r.Demander(nom);
        return v > 0.0 ? v : throw LecteurDeReglages.MauvaisReglage(nom, attendu);
    }

    private static double Positif(LecteurDeReglages r, string nom, string attendu)
    {
        double v = r.Demander(nom);
        return v >= 0.0 ? v : throw LecteurDeReglages.MauvaisReglage(nom, attendu);
    }

    private static double AuMoinsUn(LecteurDeReglages r, string nom, string attendu)
    {
        double v = r.Demander(nom);
        return v >= 1.0 ? v : throw LecteurDeReglages.MauvaisReglage(nom, attendu);
    }

    private static double DeZeroAUn(LecteurDeReglages r, string nom, string attendu)
    {
        double v = r.Demander(nom);
        return v >= 0.0 && v <= 1.0 ? v : throw LecteurDeReglages.MauvaisReglage(nom, attendu);
    }

    // ------------------------------------------------------------------ les attributs du chantier 2

    /// <summary>Un attribut de 0 à 100 que le fichier d'équipe peut ne pas écrire (« pied_faible », « reflexes ») : l'écart de la situation, sinon le fichier, sinon 50.</summary>
    public static long AttributOuDefaut(JoueurVu j, string nom)
    {
        Valeur? v = (j.Ecarts.Sorte == SorteDeValeur.Objet ? j.Ecarts.Chercher(nom) : null) ?? (j.Qualites.Sorte == SorteDeValeur.Objet ? j.Qualites.Chercher(nom) : null);
        return v == null || v.EstNul ? AttributParDefaut : v.EnEntier();
    }

    /// <summary>Le pied fort d'un joueur (« droit » ou « gauche ») ; « droit » si le fichier ne l'écrit pas.</summary>
    public static string PiedFortDe(JoueurVu j)
    {
        Valeur? v = (j.Ecarts.Sorte == SorteDeValeur.Objet ? j.Ecarts.Chercher(AttributPied) : null) ?? (j.Qualites.Sorte == SorteDeValeur.Objet ? j.Qualites.Chercher(AttributPied) : null);
        return v == null || v.EstNul ? PiedDroit : v.EnTexte();
    }

    // ------------------------------------------------------------------ R7, R73, R139 : la course

    /// <summary>
    /// R7 : la vitesse maximale d'un joueur, d'après son attribut « vitesse ». R73 : le gardien lit
    /// « gardien_provisoire.vitesse » ; R139 allumée, il lit son attribut comme un joueur de champ.
    /// </summary>
    public double VitesseMaximale(JoueurVu joueur) => joueur.EstGardien && !AvecGardienSelonSesAttributs
        ? _gardienVitesse
        : CapaciteDeCourse.Maximale(_vitessePlancher, _vitesseEtendue, joueur.Attribut("vitesse"));

    /// <summary>R7 : son accélération maximale. R73 : « gardien_provisoire.acceleration » pour le gardien ; R139 allumée, son attribut.</summary>
    public double AccelerationMaximale(JoueurVu joueur) => joueur.EstGardien && !AvecGardienSelonSesAttributs
        ? _gardienAcceleration
        : CapaciteDeCourse.Maximale(_accelerationPlancher, _accelerationEtendue, joueur.Attribut("acceleration"));

    /// <summary>
    /// R57, la réaction : l'anticipation lue pour un joueur. Le gardien : « gardien_provisoire.niveau » (R73) ; R139
    /// allumée, son attribut « anticipation », comme un joueur de champ. LECTURE RETENUE (la spécification ne tranche pas,
    /// relecture, point 3) : un vrai gardien lit le jeu avec ses qualités propres, pas avec un niveau fixe ; le programme
    /// de calcul de S86 suppose d'ailleurs la même réaction pour le gardien et pour l'attaquant.
    /// </summary>
    public double AnticipationLue(JoueurVu joueur) => joueur.EstGardien && !AvecGardienSelonSesAttributs ? _gardienNiveau : joueur.Attribut("anticipation");

    // ------------------------------------------------------------------ R35, R51 : la pression et le facteur d'erreur

    /// <summary>
    /// R35, un seul exemplaire (R135, 8) : la somme, sur les adversaires de champ, de (1 − distance / rayon) quand ce
    /// nombre est positif ; plafonnée à 1. La distance d'un adversaire est la plus petite de ses distances aux « points »
    /// (le porteur seul pour R35 ; la rencontre et le receveur pour le terme de réception de R37). Celui qui appelle donne
    /// les coordonnées dans SON repère : la Décision en (u ; v), la Physique en (x ; y). « adversaire » rend, pour le rang
    /// i, s'il compte (adversaire de champ) et sa place.
    /// </summary>
    public static double Pression(double rayon, ReadOnlySpan<(double A, double B)> points, int nombre, Func<int, (bool Compte, double A, double B)> adversaire)
    {
        double somme = 0.0;
        for (int i = 0; i < nombre; i++)
        {
            (bool compte, double a, double b) = adversaire(i);
            if (!compte) continue;
            double distance = double.PositiveInfinity;
            foreach ((double pa, double pb) in points)
            {
                double d = Maths.Racine((pa - a) * (pa - a) + (pb - b) * (pb - b));
                if (d < distance) distance = d;
            }
            double part = 1.0 - distance / rayon;
            if (part > 0.0) somme += part;
        }
        return somme < 1.0 ? somme : 1.0;
    }

    /// <summary>R35 sur la photo, dans le repère du terrain : la pression subie par ce joueur là où il est.</summary>
    public double Pression(PhotoDeLInstant photo, JoueurVu vu)
    {
        ReadOnlySpan<(double, double)> point = stackalloc (double, double)[] { (vu.X, vu.Y) };
        IReadOnlyList<JoueurVu> joueurs = photo.Joueurs;
        string equipe = vu.Equipe;
        return Pression(_pressionRayon, point, joueurs.Count, i => (joueurs[i].Equipe != equipe && !joueurs[i].EstGardien, joueurs[i].X, joueurs[i].Y));
    }

    /// <summary>
    /// R51, un seul exemplaire (R135, 8) : (1 + part_pression × pression) × (1 + part_course × course) × (base_technique −
    /// niveau), sur la photo du pas. R71, R73 : ballon en main, le gardien ne subit aucune pression, et son niveau est
    /// « gardien_provisoire.niveau ». « sansPression » : E calculé à pression nulle (le p0 de R113, R133, 6).
    /// </summary>
    public double FacteurDErreur(PhotoDeLInstant photo, JoueurVu vu, string attribut, bool sansPression = false)
    {
        double pression = vu.EstGardien || sansPression ? 0.0 : Pression(photo, vu);
        double vitesseMax = VitesseMaximale(vu);
        double course = vitesseMax > 0.0 ? Maths.Racine(vu.Vx * vu.Vx + vu.Vy * vu.Vy) / vitesseMax : 0.0;
        double niveau = (vu.EstGardien ? _gardienNiveau : vu.Attribut(attribut)) / 100.0;
        return (1.0 + _partPression * pression) * (1.0 + _partCourse * course) * (_baseTechnique - niveau);
    }

    // ------------------------------------------------------------------ R54, R131, R132 : la vitesse, le pied, la dispersion

    /// <summary>R54 : v_max, la vitesse d'un tir à pleine force : « tir.vitesse_plancher » + n(tir) × « tir.vitesse_etendue ».</summary>
    public double VitesseMaximaleDuTir(JoueurVu tireur) => _tirVitessePlancher + tireur.Attribut("tir") / 100.0 * _tirVitesseEtendue;

    /// <summary>
    /// R132, 1 et 2 : « faible » si l'adversaire de champ le plus proche du tireur est à « pression.rayon » ou moins ET du
    /// côté de son pied fort (le demi-plan à droite, pour un droitier, de la droite tireur → point visé) : le défenseur
    /// ferme le bon pied (fiche 02, D8). Sinon « fort ». Plusieurs adversaires à la même distance : « faible » seulement
    /// s'ils sont tous strictement du côté fort. Exactement sur la droite : « fort ».
    /// </summary>
    public string PiedDuTir(PhotoDeLInstant photo, JoueurVu tireur, double viseY)
    {
        double xDuBut = photo.SensDe(tireur.Equipe) * photo.Longueur / 2.0;
        double dx = xDuBut - tireur.X, dy = viseY - tireur.Y;
        bool droitier = PiedFortDe(tireur) != PiedGauche;
        double distanceMin = double.PositiveInfinity;
        bool tousDuCoteFort = false;
        foreach (JoueurVu j in photo.Joueurs)
        {
            if (j.Equipe == tireur.Equipe || j.EstGardien) continue;
            double rx = j.X - tireur.X, ry = j.Y - tireur.Y;
            double d = Maths.Racine(rx * rx + ry * ry);
            if (d > distanceMin) continue;
            // Dans le repère du terrain, quel que soit le sens d'attaque : produit négatif, le joueur est à droite de la droite.
            double produit = dx * ry - dy * rx;
            bool coteFort = droitier ? produit < 0.0 : produit > 0.0;
            if (d < distanceMin) { distanceMin = d; tousDuCoteFort = coteFort; }
            else tousDuCoteFort &= coteFort;
        }
        return distanceMin <= _pressionRayon && tousDuCoteFort ? PiedFaible : PiedFort;
    }

    /// <summary>
    /// R131 (et R132) : la dispersion d'un tir frappé à « vitesse » par ce tireur, de ce pied, avec le facteur E de la
    /// photo. Éteinte : « tir.erreur_angle » et « tir.erreur_hauteur », comme R54. Allumée :
    /// σ = sigma_ref × (v / vitesse_ref)^exposant × T × F (× E), T = 1 à l'intérieur du pied (v ≤ part_vitesse_interieur ×
    /// v_max), « tir.facteur_cou_de_pied » au cou-de-pied ; F = 1 du pied fort, sinon 1 + (pied_faible − 1) × 2 × (1 − n).
    /// </summary>
    public DispersionDuTir Dispersion(JoueurVu tireur, double vitesse, string pied, double e)
    {
        if (!AvecDispersionDuTir) return new DispersionDuTir(_tirErreurAngle, _tirErreurHauteur, e, null);
        bool interieur = vitesse <= PartVitesseInterieur * VitesseMaximaleDuTir(tireur);
        double t = interieur ? 1.0 : FacteurCouDePied;
        double fh = 1.0, fv = 1.0;
        if (AvecPiedDuTir && pied == PiedFaible)
        {
            double q = 2.0 * (1.0 - AttributOuDefaut(tireur, AttributPiedFaible) / 100.0);
            fh = 1.0 + (PiedFaibleH - 1.0) * q;
            fv = 1.0 + (PiedFaibleV - 1.0) * q;
        }
        double rapport = vitesse / VitesseRef;
        return new DispersionDuTir(
            SigmaHRef * Maths.Puissance(rapport, ExposantH) * t * fh,
            SigmaVRef * Maths.Puissance(rapport, ExposantV) * t * fv,
            e, interieur ? SurfaceInterieur : SurfaceCouDePied,
            // R159 : b(v) ne dépend ni de la surface (T), ni du pied (F), ni de E : un déplacement du centre, pas une dispersion.
            AvecFrappeQuiMonte ? Montee(vitesse) : 0.0);
    }

    /// <summary>R159 : b(v) = « tir.montee_ref » × (v / « tir.vitesse_ref »)^« tir.exposant_v », en degrés (le même exposant que σ_v, point CD-4).</summary>
    public double Montee(double vitesse) => MonteeRef * Maths.Puissance(vitesse / VitesseRef, ExposantV);

    /// <summary>
    /// R54, R159 : l'écart d'élévation d'un tir, en radians, pour le tirage (ou le nœud) z2. Un seul exemplaire, pour la
    /// trajectoire jouée et pour la grille de R133. Sans montée (R159 éteinte, ou « tir.montee_ref » à 0) : z2 × σ_v × E,
    /// SANS addition d'un zéro (un « + 0,0 » changerait un zéro négatif, donc l'empreinte).
    /// </summary>
    private static double EcartDElevation(in DispersionDuTir d, double z2) =>
        d.Montee != 0.0 ? (z2 * d.SigmaV * d.E + d.Montee) * DegresEnRadians : z2 * d.SigmaV * d.E * DegresEnRadians;

    // ------------------------------------------------------------------ R54 : la trajectoire

    /// <summary>R54 : la direction au sol, celle du point visé tournée de l'erreur (son cosinus et son sinus), dans le sens inverse des aiguilles d'une montre du repère du terrain.</summary>
    public static (double X, double Y) Direction(double versX, double versY, double auSol, double cos, double sin) =>
        ((versX * cos - versY * sin) / auSol, (versX * sin + versY * cos) / auSol);

    /// <summary>R54 : l'élévation, celle du point visé (hauteur sur distance au sol) tournée de l'erreur, par son cosinus et son sinus (le Noyau n'a pas d'arc tangente).</summary>
    public static (double Cos, double Sin) Elevation(double auSol, double viseH, double enLigne, double cosEcart, double sinEcart) =>
        ((auSol * cosEcart - viseH * sinEcart) / enLigne, (viseH * cosEcart + auSol * sinEcart) / enLigne);

    /// <summary>
    /// R54 : le vol. Trajectoire droite, à vitesse constante ; le point où elle coupe le plan de la ligne de but visée
    /// (« versX » plus loin dans le sens d'attaque « sens »), s'il existe. Une élévation négative ne fait pas passer le
    /// ballon sous le terrain : il rase le sol.
    /// </summary>
    public static TrajectoireDeTir Vol(double y0, double versX, int sens, double vitesse, double dirX, double dirY, double cosElevation, double sinElevation)
    {
        double vx = vitesse * cosElevation * dirX, vy = vitesse * cosElevation * dirY, vz = vitesse * sinElevation;
        if (sens * vx > 0.0)
        {
            double duree = versX / vx;
            double h = vz * duree;
            // « 0 > h ? 0 : h », écrit comme le PlusGrand(0, h) de la Physique d'avant le chantier : même résultat au bit près, zéro négatif compris.
            return new TrajectoireDeTir(vx, vy, vz, true, y0 + vy * duree, 0.0 > h ? 0.0 : h, duree, dirX, dirY, cosElevation, sinElevation);
        }
        return new TrajectoireDeTir(vx, vy, vz, false, 0.0, 0.0, double.PositiveInfinity, dirX, dirY, cosElevation, sinElevation);
    }

    /// <summary>
    /// R54 tel qu'il est codé depuis la tâche 1.4b : du point (x0 ; y0) vers le point visé (viseY ; viseH) du but adverse
    /// (en x = xDuBut), à « vitesse », l'angle au sol décalé de z1 × σ_h × E degrés (positif : vers la gauche du tireur) et
    /// l'élévation de z2 × σ_v × E degrés (plus b(v), R159 allumée). La Décision (R133, chaque nœud de la grille) et la Physique (les deux tirages)
    /// passent par les mêmes trois calculs, dans le même ordre.
    /// </summary>
    public static TrajectoireDeTir Trajectoire(double x0, double y0, double xDuBut, int sens, double viseY, double viseH, double vitesse, DispersionDuTir d, double z1, double z2)
    {
        double versX = xDuBut - x0, versY = viseY - y0;
        double auSol = Maths.Racine(versX * versX + versY * versY);
        double angle = z1 * d.SigmaH * d.E * DegresEnRadians;
        (double dirX, double dirY) = Direction(versX, versY, auSol, Maths.Cosinus(angle), Maths.Sinus(angle));
        double enLigne = Maths.Racine(auSol * auSol + viseH * viseH);
        double ecart = EcartDElevation(d, z2);
        (double cosElevation, double sinElevation) = Elevation(auSol, viseH, enLigne, Maths.Cosinus(ecart), Maths.Sinus(ecart));
        return Vol(y0, versX, sens, vitesse, dirX, dirY, cosElevation, sinElevation);
    }

    /// <summary>R56 : cadré si la trajectoire coupe le plan du but avec |y| &lt; 3,66 et h &lt; 2,44.</summary>
    public static bool Cadre(in TrajectoireDeTir t) => t.Coupe && Maths.Absolu(t.FranchitY) < DemiLargeurDuBut && t.FranchitH < HauteurDuBut;

    // ------------------------------------------------------------------ R55 : le contre, lu sur la photo

    /// <summary>
    /// Le long de la direction au sol (dirX ; dirY) partie de (x0 ; y0), la distance où le ballon entre à « rayon » ou
    /// moins du point (px ; py) ; 0 s'il y est déjà ; l'infini s'il n'y passe pas.
    /// </summary>
    private static double EntreeDansLeRayon(double x0, double y0, double dirX, double dirY, double px, double py, double rayon)
    {
        double fx = x0 - px, fy = y0 - py;
        double c = fx * fx + fy * fy - rayon * rayon;
        if (c <= 0.0) return 0.0;
        double a = dirX * dirX + dirY * dirY;
        if (a == 0.0) return double.PositiveInfinity;
        double demiB = fx * dirX + fy * dirY;
        double discriminant = demiB * demiB - a * c;
        if (discriminant < 0.0) return double.PositiveInfinity;
        double s = (-demiB - Maths.Racine(discriminant)) / a;
        return s >= 0.0 ? s : double.PositiveInfinity;
    }

    /// <summary>
    /// R55 lu sur la photo, pour une direction au sol : la plus petite distance d'entrée dans le cercle d'un joueur de
    /// champ avant la ligne de but (à « jusqua » le long de la direction), ou l'infini. Le contre ne dépend de l'élévation
    /// que par la hauteur du ballon à cette entrée : elle se lit ensuite, nœud par nœud (<see cref="EstContre"/>).
    /// </summary>
    private double PremiereEntree(double x0, double y0, double dirX, double dirY, double jusqua, IReadOnlyList<(double X, double Y)> joueurs)
    {
        double premiere = double.PositiveInfinity;
        foreach ((double px, double py) in joueurs)
        {
            double s = EntreeDansLeRayon(x0, y0, dirX, dirY, px, py, _tirRayonContre);
            if (s <= jusqua && s < premiere) premiere = s;
        }
        return premiere;
    }

    /// <summary>
    /// R55 : à l'entrée dans le cercle du premier joueur rencontré, le ballon est-il à « ballon.hauteur_tete » ou moins ?
    /// La hauteur ne fait que monter (ou rester au sol) : si le premier joueur est trop bas, les suivants le sont aussi.
    /// </summary>
    private bool EstContre(double premiereEntree, double cosElevation, double sinElevation)
    {
        if (double.IsPositiveInfinity(premiereEntree)) return false;
        double hauteur = premiereEntree * sinElevation / cosElevation;
        return (hauteur > 0.0 ? hauteur : 0.0) <= _hauteurTete;
    }

    /// <summary>
    /// R55 lu sur la photo (R133, 3) : vrai si la trajectoire, partie du tireur, entre avant la ligne de but à
    /// « tir.rayon_contre » ou moins d'un joueur de champ autre que le tireur (de l'une ou l'autre équipe), le ballon à
    /// « ballon.hauteur_tete » ou moins à cette entrée. Les joueurs sont à leur place de la photo.
    /// </summary>
    public bool Contre(PhotoDeLInstant photo, JoueurVu tireur, in TrajectoireDeTir t)
    {
        if (!t.Coupe) return false;
        double xDuBut = photo.SensDe(tireur.Equipe) * photo.Longueur / 2.0;
        var joueurs = new List<(double, double)>();
        foreach (JoueurVu j in photo.Joueurs)
            if (!j.EstGardien && !(j.Equipe == tireur.Equipe && j.Numero == tireur.Numero)) joueurs.Add((j.X, j.Y));
        double jusqua = (xDuBut - tireur.X) / t.DirX;
        return EstContre(PremiereEntree(tireur.X, tireur.Y, t.DirX, t.DirY, jusqua, joueurs), t.CosElevation, t.SinElevation);
    }

    // ------------------------------------------------------------------ R69, R135 : l'arrêt

    /// <summary>
    /// Le gardien adverse du tireur sur cette photo (le premier de la liste), tel que R69 et R135 le lisent ; rien s'il n'y
    /// en a pas sur le terrain. R135, 1 : sa distance à sa ligne est bornée à 0 (un gardien derrière sa ligne arrête sur
    /// la ligne). R135, 3 : centre bas si son motif de la photo est « fermeture_gardien ».
    /// </summary>
    public GardienAuTir? GardienAdverse(PhotoDeLInstant photo, string equipeDuTireur)
    {
        foreach (JoueurVu g in photo.Joueurs)
        {
            if (!g.EstGardien || g.Equipe == equipeDuTireur) continue;
            if (!AvecArretDuGardien) return new GardienAuTir(g.Equipe, g.Numero, g.X, g.Y, g.X, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0);
            int sens = photo.SensDe(equipeDuTireur);
            double xDuBut = sens * photo.Longueur / 2.0;
            double avancee = sens * (xDuBut - g.X);
            double planX = g.X;
            if (avancee < 0.0) { avancee = 0.0; planX = xDuBut; }
            double n = AttributOuDefaut(g, AttributReflexes) / 100.0;
            double taille = g.Attribut("taille") / 100.0;
            double reaction = ReactionLente - n * (ReactionLente - ReactionVive);
            double plongeon = PlongeonLent + n * (PlongeonVif - PlongeonLent);
            double r0 = PartEnvergure * taille;
            double rp = DeplacementPlongeon + PartExtension * taille;
            return new GardienAuTir(g.Equipe, g.Numero, g.X, g.Y, planX, avancee,
                g.Motif == MotifFermetureDuGardien ? HauteurCentreBasse : HauteurCentre, reaction, plongeon, r0, rp, (rp - r0) / plongeon)
            {
                // R162, 2 : q se lit sur l'attribut « anticipation » du gardien, celui de son fichier (point CD-13).
                ChanceDeLecture = AvecGardienQuiAnticipe ? ChanceDeLecture(g.Attribut("anticipation") / 100.0) : 0.0,
            };
        }
        return null;
    }

    /// <summary>R138 : les deux motifs du gardien (liste d'actions) ; R135, 3 lit le premier sur la photo.</summary>
    public const string MotifFermetureDuGardien = "fermeture_gardien", MotifSortieDuGardien = "sortie_gardien";

    /// <summary>R135, 4 : ce que le gardien couvre, en mètres, quand le ballon met « tempsAuPlan » secondes à traverser son plan.</summary>
    public double Couverture(GardienAuTir g, double tempsAuPlan) =>
        CouvertureApres(tempsAuPlan - g.Reaction, g.PorteeSansBouger, g.PorteeDePlongeon, g.VitesseDePlongeon, g.DureeDuPlongeon);

    /// <summary>
    /// R135, 4, une fois τ connu (le temps dont il dispose pour bouger) : r0 s'il n'en a pas ; r0 + v_p × τ pendant le
    /// plongeon ; r_p + « gardien.vitesse_laterale » × (τ − τ_p) au-delà.
    /// </summary>
    private double CouvertureApres(double tau, double r0, double rp, double vitesseDePlongeon, double dureeDuPlongeon)
    {
        if (tau <= 0.0) return r0;
        if (tau <= dureeDuPlongeon) return r0 + vitesseDePlongeon * tau;
        return rp + VitesseLaterale * (tau - dureeDuPlongeon);
    }

    /// <summary>R162, 2 : q = « gardien.lecture_lente » + n(anticipation) × (« gardien.lecture_vive » − « gardien.lecture_lente »).</summary>
    public double ChanceDeLecture(double nAnticipation) => LectureLente + nAnticipation * (LectureVive - LectureLente);

    /// <summary>
    /// R162, 3 : ce que le gardien couvre selon sa lecture. Bon côté : τ = t_g + « gardien.depart_anticipe » (il est déjà
    /// parti, aucune réaction à retrancher). Mauvais côté : τ = t_g − t_r − « gardien.depart_anticipe » (il doit s'arrêter
    /// et repartir). τ ≤ 0 : r0.
    /// </summary>
    public double CouvertureLue(GardienAuTir g, double tempsAuPlan, bool bonCote) =>
        CouvertureApres(bonCote ? tempsAuPlan + DepartAnticipe : tempsAuPlan - g.Reaction - DepartAnticipe,
            g.PorteeSansBouger, g.PorteeDePlongeon, g.VitesseDePlongeon, g.DureeDuPlongeon);

    /// <summary>
    /// R135, 1 à 3 : la rencontre du ballon et du plan du gardien. Faux si le tireur est dans ce plan ou derrière (pas
    /// d'arrêt). Sinon « tempsAuPlan » (t_g), « ecartY » (v_b − v_G, en largeur) et « delta » (Δ, largeur et hauteur).
    /// </summary>
    private static bool AuPlanDuGardien(GardienAuTir g, double x0, double y0, double xDuBut, int sens, in TrajectoireDeTir t,
        out double tempsAuPlan, out double ecartY, out double delta)
    {
        tempsAuPlan = ecartY = delta = 0.0;
        if (sens * (xDuBut - x0) <= g.Avancee) return false;
        tempsAuPlan = (g.PlanX - x0) / t.Vx;
        double y = y0 + t.Vy * tempsAuPlan, h = t.Vz * tempsAuPlan;
        if (!(h > 0.0)) h = 0.0;
        ecartY = y - g.Y;
        double ecartH = h - g.HauteurDuCentre;
        delta = Maths.Racine(ecartY * ecartY + ecartH * ecartH);
        return true;
    }

    /// <summary>
    /// R162, 1 : la lecture du gardien joue-t-elle pour ce tir ? Oui si R162 et R135 sont allumées, qu'il y a un gardien,
    /// que le tireur est devant son plan et que le ballon ne vient pas sur lui (|v_b − v_G| &gt; r0). Sinon R135 tel quel.
    /// </summary>
    public bool LectureUtile(GardienAuTir? g, double x0, double y0, double xDuBut, int sens, in TrajectoireDeTir t) =>
        AvecGardienQuiAnticipe && AvecArretDuGardien && g != null && t.Coupe
        && AuPlanDuGardien(g, x0, y0, xDuBut, sens, t, out _, out double ecartY, out _) && Maths.Absolu(ecartY) > g.PorteeSansBouger;

    /// <summary>
    /// L'arrêt d'un tir cadré non contré, sans tirage, le gardien à sa place de la photo du pas de la frappe.
    /// R69 (R135 éteinte) : l'écart en largeur entre le point franchi et le gardien, contre « gardien_provisoire.portee »
    /// + « vitesse_plongeon » × max(0, durée du vol − « reaction »).
    /// R135 : dans le plan du gardien, l'écart Δ entre le ballon et son centre (largeur et hauteur), contre ce qu'il
    /// couvre dans le temps que le ballon met à y arriver. Tireur dans ce plan ou derrière : pas d'arrêt.
    /// R162 (allumée, avec R135) : « bonneLecture » dit de quel côté le gardien est parti avant la frappe (le tirage de la
    /// Physique) ; il couvre alors selon <see cref="CouvertureLue"/>, sauf si le ballon vient sur lui (R162, 1). Sans
    /// lecture donnée, ou règle éteinte : R135 tel quel.
    /// </summary>
    public bool Arrete(GardienAuTir? g, double x0, double y0, double xDuBut, int sens, in TrajectoireDeTir t, bool? bonneLecture = null)
    {
        if (g == null || !t.Coupe) return false;
        if (!AvecArretDuGardien)
        {
            double attente = t.Duree - _gardienReaction;
            double portee = _gardienPortee + _gardienVitessePlongeon * (0.0 > attente ? 0.0 : attente);
            return Maths.Absolu(t.FranchitY - g.Y) <= portee;
        }
        if (!AuPlanDuGardien(g, x0, y0, xDuBut, sens, t, out double tempsAuPlan, out double ecartY, out double delta)) return false;
        if (AvecGardienQuiAnticipe && bonneLecture is bool bon && Maths.Absolu(ecartY) > g.PorteeSansBouger)
            return delta <= CouvertureLue(g, tempsAuPlan, bon);
        return delta <= Couverture(g, tempsAuPlan);
    }

    /// <summary>R158, 3 : la part des gardiens possibles qui arrêtent un ballon à Δ, entre la couverture du plus lent (C_0) et celle du plus vif (C_1), prise linéaire entre les deux (point CD-2).</summary>
    public static double ArretEstime(double delta, double c0, double c1) =>
        delta <= c0 ? 1.0 : !(delta <= c1) ? 0.0 : (c1 - delta) / (c1 - c0);

    /// <summary>
    /// R158, 5 et R162, 5 : l'arrêt d'un nœud de la grille, en cent-millièmes (0 à 100 000), tel que la chance de R133 le
    /// compte. Trois lectures :
    /// - ni R158 ni R162 (ou R135 éteinte) : le test exact, 0 ou 100 000 ;
    /// - « estimee » fausse, R162 allumée : q × arrêt(bon côté) + (1 − q) × arrêt(mauvais côté), q du vrai gardien ;
    /// - « estimee » vraie (R158) : le tireur ne connaît ni les réflexes ni l'anticipation ; C_0 et C_1 se calculent avec
    ///   n(reflexes) = 0 et 1 (chacun son τ_p), et, R162 allumée, les deux branches se pèsent avec q̄ = q à anticipation 50.
    /// </summary>
    public int PartDArret(GardienAuTir? g, double x0, double y0, double xDuBut, int sens, in TrajectoireDeTir t, bool estimee)
    {
        if (g == null || !t.Coupe) return 0;
        if (!ArretPartiel) return Arrete(g, x0, y0, xDuBut, sens, t) ? ArretCertain : 0;
        if (!AuPlanDuGardien(g, x0, y0, xDuBut, sens, t, out double tg, out double ecartY, out double delta)) return 0;
        bool lue = AvecGardienQuiAnticipe && Maths.Absolu(ecartY) > g.PorteeSansBouger;
        if (!estimee)
        {
            if (!lue) return delta <= Couverture(g, tg) ? ArretCertain : 0;
            double bon = delta <= CouvertureLue(g, tg, true) ? 1.0 : 0.0, mauvais = delta <= CouvertureLue(g, tg, false) ? 1.0 : 0.0;
            return (int)Maths.Arrondir(ArretCertain * (g.ChanceDeLecture * bon + (1.0 - g.ChanceDeLecture) * mauvais));
        }
        double r0 = g.PorteeSansBouger, rp = g.PorteeDePlongeon;
        double duree0 = (rp - r0) / PlongeonLent, duree1 = (rp - r0) / PlongeonVif;
        if (!lue)
            return (int)Maths.Arrondir(ArretCertain * ArretEstime(delta,
                CouvertureApres(tg - ReactionLente, r0, rp, PlongeonLent, duree0), CouvertureApres(tg - ReactionVive, r0, rp, PlongeonVif, duree1)));
        double qMoyen = ChanceDeLecture(0.5);
        double duBonCote = ArretEstime(delta,
            CouvertureApres(tg + DepartAnticipe, r0, rp, PlongeonLent, duree0), CouvertureApres(tg + DepartAnticipe, r0, rp, PlongeonVif, duree1));
        double duMauvais = ArretEstime(delta,
            CouvertureApres(tg - ReactionLente - DepartAnticipe, r0, rp, PlongeonLent, duree0), CouvertureApres(tg - ReactionVive - DepartAnticipe, r0, rp, PlongeonVif, duree1));
        return (int)Maths.Arrondir(ArretCertain * (qMoyen * duBonCote + (1.0 - qMoyen) * duMauvais));
    }

    // ------------------------------------------------------------------ R133, R134 : la chance d'un tir, le choix de la visée

    /// <summary>
    /// Ce qui ne change pas d'un candidat à l'autre dans une évaluation : le tireur, le but, le gardien de la photo, le
    /// facteur E, et les joueurs de champ qui peuvent contrer un tir cadré (réduction exacte (c) : un tir cadré reste dans
    /// le triangle tireur – poteaux ; seul un joueur à « tir.rayon_contre » ou moins de ce triangle peut le toucher).
    /// </summary>
    private sealed class Scene
    {
        public required PhotoDeLInstant Photo;
        public required JoueurVu Tireur;
        public required int Sens;
        public required double XDuBut, X0, Y0, E, VitesseMax;
        public required GardienAuTir? Gardien;
        public required List<(double X, double Y)> Contreurs;
        /// <summary>R158 : vrai, l'arrêt de chaque nœud est celui que le tireur estime ; faux, l'arrêt exact (vrais attributs du gardien).</summary>
        public bool Estimee;
    }

    /// <summary>Marge de calcul du tri des contreurs possibles (un millionième de mètre) : elle ne fait que garder un joueur de plus, jamais en écarter un.</summary>
    private const double MargeDuTriangle = 1e-6;

    private Scene Regarder(PhotoDeLInstant photo, JoueurVu tireur, bool sansContre, bool sansPression, bool? estimee = null)
    {
        int sens = photo.SensDe(tireur.Equipe);
        double xDuBut = sens * photo.Longueur / 2.0;
        var contreurs = new List<(double, double)>();
        if (!sansContre)
            foreach (JoueurVu j in photo.Joueurs)
            {
                if (j.EstGardien || (j.Equipe == tireur.Equipe && j.Numero == tireur.Numero)) continue;
                if (DistanceAuTriangle(j.X, j.Y, tireur.X, tireur.Y, xDuBut, -DemiLargeurDuBut, xDuBut, DemiLargeurDuBut) <= _tirRayonContre + MargeDuTriangle)
                    contreurs.Add((j.X, j.Y));
            }
        return new Scene
        {
            Photo = photo, Tireur = tireur, Sens = sens, XDuBut = xDuBut, X0 = tireur.X, Y0 = tireur.Y,
            E = FacteurDErreur(photo, tireur, "tir", sansPression), VitesseMax = VitesseMaximaleDuTir(tireur),
            Gardien = GardienAdverse(photo, tireur.Equipe), Contreurs = contreurs,
            // R158 : la lecture du porteur (interrupteur du modèle), sauf demande expresse de l'une ou de l'autre.
            Estimee = estimee ?? AvecPorteeEstimee,
        };
    }

    private static double DistanceAuSegment(double px, double py, double ax, double ay, double bx, double by)
    {
        double dx = bx - ax, dy = by - ay, l2 = dx * dx + dy * dy;
        double t = l2 > 0.0 ? Maths.Borner(((px - ax) * dx + (py - ay) * dy) / l2, 0.0, 1.0) : 0.0;
        double qx = ax + t * dx - px, qy = ay + t * dy - py;
        return Maths.Racine(qx * qx + qy * qy);
    }

    /// <summary>La distance du point P au triangle ABC : 0 à l'intérieur ou sur un bord, sinon la distance au bord le plus proche.</summary>
    private static double DistanceAuTriangle(double px, double py, double ax, double ay, double bx, double by, double cx, double cy)
    {
        double d1 = (px - bx) * (ay - by) - (ax - bx) * (py - by);
        double d2 = (px - cx) * (by - cy) - (bx - cx) * (py - cy);
        double d3 = (px - ax) * (cy - ay) - (cx - ax) * (py - ay);
        bool negatif = d1 < 0.0 || d2 < 0.0 || d3 < 0.0, positif = d1 > 0.0 || d2 > 0.0 || d3 > 0.0;
        if (!(negatif && positif)) return 0.0;
        double d = DistanceAuSegment(px, py, ax, ay, bx, by);
        double e = DistanceAuSegment(px, py, bx, by, cx, cy);
        double f = DistanceAuSegment(px, py, cx, cy, ax, ay);
        return d < e ? (d < f ? d : f) : (e < f ? e : f);
    }

    /// <summary>
    /// Ce qui est commun aux candidats d'un même point en largeur et d'une même vitesse (toutes hauteurs) : le pied et la
    /// dispersion, les 14 directions au sol et, pour chacune, la première entrée dans le cercle d'un contreur possible
    /// (réduction exacte (b) : le contre au sol ne dépend que du point en largeur, de la vitesse et de z1).
    /// </summary>
    private sealed class Colonne
    {
        public double ViseY, Vitesse, VersX, VersY, AuSol;
        public DispersionDuTir Dispersion;
        public readonly double[] DirX = new double[Noeuds], DirY = new double[Noeuds], Entree = new double[Noeuds];
        public readonly double[] CosEcart = new double[Noeuds], SinEcart = new double[Noeuds];
        public bool Possible;
    }

    private Colonne Preparer(Scene s, double viseY, double vitesse, bool avecLeContre = true)
    {
        var c = new Colonne { ViseY = viseY, Vitesse = vitesse, VersX = s.XDuBut - s.X0, VersY = viseY - s.Y0 };
        c.AuSol = Maths.Racine(c.VersX * c.VersX + c.VersY * c.VersY);
        // Point visé à la verticale du tireur, ou vitesse nulle : le tir n'a pas de direction (R54 le refuse) ; sa chance est nulle.
        c.Possible = c.AuSol > 0.0 && vitesse > 0.0;
        if (!c.Possible) return c;
        string pied = AvecPiedDuTir ? PiedDuTir(s.Photo, s.Tireur, viseY) : PiedFort;
        c.Dispersion = Dispersion(s.Tireur, vitesse, pied, s.E);
        for (int i = 0; i < Noeuds; i++)
        {
            // Les mêmes opérations, dans le même ordre, que Trajectoire : z × σ × E × degrés-en-radians.
            double angle = Z[i] * c.Dispersion.SigmaH * c.Dispersion.E * DegresEnRadians;
            (c.DirX[i], c.DirY[i]) = Direction(c.VersX, c.VersY, c.AuSol, Maths.Cosinus(angle), Maths.Sinus(angle));
            double ecart = EcartDElevation(c.Dispersion, Z[i]);
            c.CosEcart[i] = Maths.Cosinus(ecart);
            c.SinEcart[i] = Maths.Sinus(ecart);
            // « avecLeContre » faux (R141, MeilleureSommeAuSol) : l'entrée dans le cercle d'un contreur se cherche plus tard, et seulement s'il le faut.
            if (avecLeContre) c.Entree[i] = EntreeDuContre(s, c, i);
        }
        return c;
    }

    /// <summary>R55 pour la direction de rang i d'une colonne : la première entrée dans le cercle d'un contreur possible, ou l'infini.</summary>
    private double EntreeDuContre(Scene s, Colonne c, int i) =>
        s.Contreurs.Count == 0 || !(s.Sens * c.DirX[i] > 0.0)
            ? double.PositiveInfinity
            : PremiereEntree(s.X0, s.Y0, c.DirX[i], c.DirY[i], c.VersX / c.DirX[i], s.Contreurs);

    /// <summary>
    /// R133, 2 à 4 pour un candidat : la somme entière des poids des nœuds où B = 1 (cadré, pas arrêté, pas contré), et la
    /// même sans le contre. Réduction exacte (a) : les deux tests sans boucle d'abord ; B est un « et », l'ordre ne change pas la somme.
    /// </summary>
    private (long Somme, long SansContre) Sommer(Scene s, Colonne c, double viseH)
    {
        if (!c.Possible) return (0, 0);
        double enLigne = Maths.Racine(c.AuSol * c.AuSol + viseH * viseH);
        long somme = 0, sansContre = 0;
        // R158, 5 et R162, 5 : un nœud cadré compte pour w_i × w_k × (100 000 − a), a son arrêt en cent-millièmes ; la somme
        // se fait en entier long (au plus 10¹⁵). Sans arrêt partiel, a vaut 0 ou 100 000 : la somme d'avant, sur 10¹⁰.
        bool partiel = ArretPartiel;
        for (int k = 0; k < Noeuds; k++)
        {
            (double cosElevation, double sinElevation) = Elevation(c.AuSol, viseH, enLigne, c.CosEcart[k], c.SinEcart[k]);
            for (int i = 0; i < Noeuds; i++)
            {
                TrajectoireDeTir t = Vol(s.Y0, c.VersX, s.Sens, c.Vitesse, c.DirX[i], c.DirY[i], cosElevation, sinElevation);
                if (!Cadre(t)) continue;
                long poids = Poids[i] * Poids[k];
                if (partiel)
                {
                    int a = PartDArret(s.Gardien, s.X0, s.Y0, s.XDuBut, s.Sens, t, s.Estimee);
                    if (a >= ArretCertain) continue;
                    poids *= ArretCertain - a;
                }
                else if (Arrete(s.Gardien, s.X0, s.Y0, s.XDuBut, s.Sens, t)) continue;
                sansContre += poids;
                if (!EstContre(c.Entree[i], cosElevation, sinElevation)) somme += poids;
            }
        }
        return (somme, sansContre);
    }

    /// <summary>
    /// R133 : la somme entière (sur 10¹⁰) de la chance d'un tir de ce joueur, sur cette photo, vers le point (viseY ; viseH)
    /// du but adverse, frappé à « vitesse ». p = bornerP(somme / 10¹⁰), borné par celui qui appelle. « sansContre » et
    /// « sansPression » : le p0 de R113 (R133, 6). La somme se rapporte à <see cref="UniteDesSommes"/>. « estimee » (R158) :
    /// rien, la lecture que l'interrupteur du modèle donne (estimée s'il est allumé) ; vrai ou faux, celle-là (la Physique
    /// demande l'exacte pour ses compteurs ; les tests comparent les deux).
    /// </summary>
    public long SommeDeLaChance(PhotoDeLInstant photo, JoueurVu tireur, double viseY, double viseH, double vitesse, bool sansContre = false, bool sansPression = false,
        bool? estimee = null)
    {
        Scene s = Regarder(photo, tireur, sansContre, sansPression, estimee);
        return Sommer(s, Preparer(s, viseY, vitesse), viseH).Somme;
    }

    /// <summary>
    /// R141 (chantier 3, la valeur d'un lieu) : la plus grande somme entière de R133 de ce tireur sur cette photo, pour
    /// « nombreDePoints » points visés à ras de terre, à pleine vitesse, réguliers de −(3,66 − « tir.marge_min ») à
    /// +(3,66 − « tir.marge_min ») dans le repère du tireur (un seul point : le centre). Le même calcul que
    /// <see cref="SommeDeLaChance"/>, nœud par nœud (un test compare les deux).
    /// « acquis » : une valeur déjà acquise par celui qui appelle (il prendra le plus grand des deux), en probabilité.
    /// Réduction exacte : pour un point dont la somme SANS contre est strictement sous « acquis », le contre n'est pas
    /// cherché (sa vraie somme, plus petite encore, ne changerait pas ce plus grand) : ce point compte alors pour 0.
    /// Avec « acquis » à 0 ou moins, rien n'est sauté.
    /// </summary>
    public long MeilleureSommeAuSol(PhotoDeLInstant photo, JoueurVu tireur, int nombreDePoints, double acquis)
    {
        Scene s = Regarder(photo, tireur, sansContre: false, sansPression: false);
        double m = DemiLargeurDuBut - MargeMin;
        long meilleure = 0;
        Span<int> cadres = stackalloc int[Noeuds];
        // R158, 5 et R162, 5 : ce que chaque nœud gardé compte (100 000 − a), pour le second passage ; sans arrêt partiel, inutilisé.
        bool partiel = ArretPartiel;
        Span<int> restes = stackalloc int[Noeuds * Noeuds];
        long unite = UniteDesSommes;
        for (int rang = 0; rang < nombreDePoints; rang++)
        {
            double v = nombreDePoints > 1 ? m * (2.0 * rang / (nombreDePoints - 1) - 1.0) : 0.0;
            Colonne c = Preparer(s, -s.Sens * v, s.VitesseMax, avecLeContre: false);
            if (!c.Possible) continue;
            // La même opération que Sommer pour une hauteur visée nulle.
            double enLigne = Maths.Racine(c.AuSol * c.AuSol + 0.0 * 0.0);
            // 1. Sans le contre : les nœuds cadrés que le gardien n'arrête pas (un bit par direction au sol, pour chaque élévation).
            long sansContre = 0;
            int touches = 0;
            for (int k = 0; k < Noeuds; k++)
            {
                cadres[k] = 0;
                (double cosElevation, double sinElevation) = Elevation(c.AuSol, 0.0, enLigne, c.CosEcart[k], c.SinEcart[k]);
                for (int i = 0; i < Noeuds; i++)
                {
                    TrajectoireDeTir t = Vol(s.Y0, c.VersX, s.Sens, c.Vitesse, c.DirX[i], c.DirY[i], cosElevation, sinElevation);
                    if (!Cadre(t)) continue;
                    if (partiel)
                    {
                        int a = PartDArret(s.Gardien, s.X0, s.Y0, s.XDuBut, s.Sens, t, s.Estimee);
                        if (a >= ArretCertain) continue;
                        restes[k * Noeuds + i] = ArretCertain - a;
                        sansContre += Poids[i] * Poids[k] * (ArretCertain - a);
                    }
                    else
                    {
                        if (Arrete(s.Gardien, s.X0, s.Y0, s.XDuBut, s.Sens, t)) continue;
                        sansContre += Poids[i] * Poids[k];
                    }
                    cadres[k] |= 1 << i;
                }
                touches |= cadres[k];
            }
            long somme = sansContre;
            if (s.Contreurs.Count > 0 && sansContre > 0)
            {
                if ((double)sansContre / unite < acquis) continue;
                // 2. Le contre, pour les seules directions au sol qui portent un nœud gardé.
                for (int i = 0; i < Noeuds; i++)
                    if ((touches >> i & 1) != 0) c.Entree[i] = EntreeDuContre(s, c, i);
                somme = 0;
                for (int k = 0; k < Noeuds; k++)
                {
                    if (cadres[k] == 0) continue;
                    (double cosElevation, double sinElevation) = Elevation(c.AuSol, 0.0, enLigne, c.CosEcart[k], c.SinEcart[k]);
                    for (int i = 0; i < Noeuds; i++)
                        if ((cadres[k] >> i & 1) != 0 && !EstContre(c.Entree[i], cosElevation, sinElevation))
                            somme += partiel ? Poids[i] * Poids[k] * restes[k * Noeuds + i] : Poids[i] * Poids[k];
                }
            }
            if (somme > meilleure) meilleure = somme;
        }
        return meilleure;
    }

    /// <summary>R133 pour un point et une vitesse donnés (R134 éteinte : le point de R42, v_max) : la visée, sa somme, et sa somme sans contre.</summary>
    public ViseeDuTir ViseeImposee(PhotoDeLInstant photo, JoueurVu tireur, double viseY, double viseH, bool sansPression = false)
    {
        Scene s = Regarder(photo, tireur, sansContre: false, sansPression);
        (long somme, long sansContre) = Sommer(s, Preparer(s, viseY, s.VitesseMax), viseH);
        return new ViseeDuTir(viseY, viseH, s.VitesseMax, somme, sansContre, -1, -1, -1);
    }

    /// <summary>R134 : les largeurs visées, dans le repère de l'équipe du tireur (v, vers sa droite) : m × (2k / (N − 1) − 1), m = 3,66 − « tir.marge_min », écrites ainsi pour une symétrie exacte.</summary>
    public double LargeurVisee(int rang) => (DemiLargeurDuBut - MargeMin) * (2.0 * rang / (NombreDePoints - 1) - 1.0);

    /// <summary>R134 : les trois hauteurs visées : à ras de terre, à mi-hauteur, en haut (2,44 − « tir.marge_min »).</summary>
    public double HauteurVisee(int rang) => rang == 0 ? 0.0 : rang == 1 ? HauteurDuBut / 2.0 : HauteurDuBut - MargeMin;

    public const int NombreDeHauteurs = 3;

    // La dernière visée choisie : la même photo et le même tireur redonnent la même réponse sans recalcul (le porteur est
    // évalué plusieurs fois sur une photo : sa décision, R113, les lectures de R104, les notes). Ne change aucun résultat.
    private PhotoDeLInstant? _photoDuChoix;
    private (string Equipe, int Numero, bool SansPression) _cleDuChoix;
    private ViseeDuTir _choix;

    /// <summary>
    /// R134 : parmi « tir.nombre_de_points » largeurs × 3 hauteurs × 3 vitesses, le candidat de plus grande somme (la
    /// somme brute, pas le p borné : décision de design-technique, relecture, point 1). À égalité : la vitesse la plus
    /// forte, puis la hauteur la plus basse, puis la largeur la plus grande dans le repère du tireur (ordre fixe, aucun
    /// tirage). « SommeSansContre » : la plus grande somme sans contre des candidats (le p0 de R113).
    /// </summary>
    public ViseeDuTir ChoisirLaVisee(PhotoDeLInstant photo, JoueurVu tireur, bool sansPression = false)
    {
        var cle = (tireur.Equipe, tireur.Numero, sansPression);
        if (ReferenceEquals(photo, _photoDuChoix) && cle == _cleDuChoix) return _choix;
        Scene s = Regarder(photo, tireur, sansContre: false, sansPression);
        bool trouve = false;
        long meilleure = 0, meilleureSansContre = 0;
        int rangV = 0, rangH = 0, rangY = 0;
        // Les vitesses de la plus forte à la plus faible, les hauteurs de la plus basse à la plus haute, les largeurs de la
        // plus grande à la plus petite : dans cet ordre, « strictement plus grand » suffit à appliquer l'ordre fixe de R134.
        int[] vitesses = Enumerable.Range(0, PartsDeVitesse.Count).OrderByDescending(i => PartsDeVitesse[i]).ThenBy(i => i).ToArray();
        foreach (int iv in vitesses)
        {
            double vitesse = PartsDeVitesse[iv] * s.VitesseMax;
            var colonnes = new Colonne[NombreDePoints];
            for (int ih = 0; ih < NombreDeHauteurs; ih++)
                for (int iy = NombreDePoints - 1; iy >= 0; iy--)
                {
                    colonnes[iy] ??= Preparer(s, -s.Sens * LargeurVisee(iy), vitesse);
                    (long somme, long sansContre) = Sommer(s, colonnes[iy], HauteurVisee(ih));
                    if (sansContre > meilleureSansContre) meilleureSansContre = sansContre;
                    if (trouve && somme <= meilleure) continue;
                    trouve = true;
                    meilleure = somme;
                    rangV = iv; rangH = ih; rangY = iy;
                }
        }
        _photoDuChoix = photo;
        _cleDuChoix = cle;
        _choix = new ViseeDuTir(-s.Sens * LargeurVisee(rangY), HauteurVisee(rangH), PartsDeVitesse[rangV] * s.VitesseMax, meilleure, meilleureSansContre, rangY, rangH, rangV);
        return _choix;
    }

    /// <summary>
    /// TESTS SEULEMENT : R133 sans aucune réduction de coût, nœud par nœud, chaque trajectoire calculée d'un bloc et le
    /// contre cherché sur tous les joueurs de champ. Un test prouve qu'elle rend la même somme que <see cref="SommeDeLaChance"/>.
    /// </summary>
    public long SommeDeReference(PhotoDeLInstant photo, JoueurVu tireur, double viseY, double viseH, double vitesse, bool? estimee = null)
    {
        int sens = photo.SensDe(tireur.Equipe);
        double xDuBut = sens * photo.Longueur / 2.0;
        string pied = AvecPiedDuTir ? PiedDuTir(photo, tireur, viseY) : PiedFort;
        DispersionDuTir d = Dispersion(tireur, vitesse, pied, FacteurDErreur(photo, tireur, "tir"));
        GardienAuTir? g = GardienAdverse(photo, tireur.Equipe);
        long somme = 0;
        for (int i = 0; i < Noeuds; i++)
            for (int k = 0; k < Noeuds; k++)
            {
                TrajectoireDeTir t = Trajectoire(tireur.X, tireur.Y, xDuBut, sens, viseY, viseH, vitesse, d, Z[i], Z[k]);
                if (Contre(photo, tireur, t)) continue;
                if (!Cadre(t)) continue;
                if (ArretPartiel)
                {
                    somme += Poids[i] * Poids[k] * (ArretCertain - PartDArret(g, tireur.X, tireur.Y, xDuBut, sens, t, estimee ?? AvecPorteeEstimee));
                    continue;
                }
                if (Arrete(g, tireur.X, tireur.Y, xDuBut, sens, t)) continue;
                somme += Poids[i] * Poids[k];
            }
        return somme;
    }
}
