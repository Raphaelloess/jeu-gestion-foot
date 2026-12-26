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
    double DirX, double DirY, double CosElevation, double SinElevation)
{
    /// <summary>Lot 15 (R206) : la hauteur de départ du ballon, en mètres (une tête part de la hauteur du contact). 0 pour tout tir d'avant le lot.</summary>
    public double H0 { get; init; }

    /// <summary>Lot 15 (R207) : la gravité que subit ce vol, en m/s² (le coup franc direct). 0 pour tout tir d'avant le lot : trajectoire droite.</summary>
    public double Gravite { get; init; }
}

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

    /// <summary>R196 (lot 13) : w_v, la composante en largeur de sa vitesse sur la photo de la frappe (repère du terrain, m/s) ; 0 quand la règle ne joue pas.</summary>
    public double VitesseEnLargeur { get; init; }

    /// <summary>R196 : x = max(0 ; |w_v| − s), ce dont sa course en largeur dépasse la vitesse d'où il s'arrête en un pas. 0 : il est prêt (R135 tel quel), et toujours 0 quand la règle ne joue pas.</summary>
    public double ExcesDeVitesse { get; init; }

    /// <summary>R196 : f, son freinage maximal (R7), en m/s² ; lu seulement quand <see cref="ExcesDeVitesse"/> est plus grand que 0.</summary>
    public double Freinage { get; init; }

    /// <summary>Lot 15 (R202, 6) : n(anticipation) du gardien d'un penalty, pour la chance q de R162 « rallumée pour cette seule sorte » ; 0,5 hors de ce cas (jamais lu).</summary>
    public double AnticipationPourLePenalty { get; init; } = 0.5;

    /// <summary>Lot 26 (R229) : la demi-largeur du corps qui bloque (« gardien.part_bloc » × sa taille) ; 0 quand la règle ne joue pas : aucun bloc.</summary>
    public double DemiLargeurDuBloc { get; init; }

    /// <summary>Lot 26 (R229) : sa taille en mètres, la hauteur jusqu'où son corps bloque ; lue seulement quand <see cref="DemiLargeurDuBloc"/> est plus grand que 0.</summary>
    public double HauteurDuCorps { get; init; }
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
/// LOT 12 (2026-12-22, R186 et R187 ; spécification specs/moteur-de-match/12-lot-gardien-soutien-visee.md), deux
/// interrupteurs éteints par défaut, qui RÉCRIVENT ce que R162 et R134 disent plus haut :
/// - R186, « en jeu, le gardien réagit au ballon » : allumée, R162 ne joue plus nulle part (<see cref="GardienQuiDevine"/>
///   est faux) : ni tirage de lecture dans la Physique, ni branches « bon côté, mauvais côté » dans la chance du tireur.
///   Le gardien couvre selon R135 (réaction puis plongeon), le tireur l'estime selon R158. Le départ avant la frappe est
///   mesuré sur des penaltys (fiche 10 §2) : il est réservé au penalty, qui n'est pas codé. Sans effet sans R135 et R162.
/// - R187, « le tireur vise un tiers du but » : allumée (avec R133 et R134), les 81 candidats de R134 (neuf largeurs
///   jusqu'aux poteaux, trois hauteurs dont le ras du sol) sont remplacés par 27 zones : 3 colonnes × 3 bandes × les 3
///   vitesses de R134. Une zone vaut la MOYENNE de ses trois points (<see cref="ChoisirLaZone"/>,
///   <see cref="MeilleureSommeDesZones"/>), chacun par la fonction même de R133 ; le point tiré est un des trois, au
///   sort (tirage de la Décision). Un tireur vise un côté, pas un point au centimètre (fiche 10 §1). R134 éteinte ou
///   R187 éteinte : les candidats de R134, au bit près.
/// SANS SOURCE : L12-1 (le gardien de jeu ne part jamais avant la frappe) et L12-2 (le tiers, ses trois points).
///
/// LOT 13 (2026-12-22, R196 ; spécification specs/moteur-de-match/13-lot-gardien-au-tir.md), un interrupteur éteint par
/// défaut, qui AJOUTE à R135 ce que coûte une course au moment de la frappe :
/// - R196, « pris à contre-pied » : un corps lancé ne repart pas dans l'autre sens sans freiner (R8 l'admet déjà pour
///   toute course). Le modèle lit la vitesse EN LARGEUR du gardien sur la photo de la frappe (w_v) ; tant qu'elle ne
///   dépasse pas s, la vitesse d'où il s'arrête en un pas, il est « prêt » et R135 ne change pas d'un bit. Au-delà, de
///   x = |w_v| − s : il continue sur sa lancée pendant sa réaction (son centre se déplace de x × min(t_g ; t_r)), et si
///   le ballon passe de l'autre côté, hors de ses bras, il freine d'abord (x / f secondes de moins pour plonger). Pour
///   l'arrêt réel ET pour la chance qu'estime le tireur (il voit la course, pas les réflexes : deux marges, réflexes 0
///   et 1). La réduction de coût (e) suppose un gardien prêt : elle est coupée dès que x > 0. Sans effet sans R135 et
///   R186. SANS SOURCE : L13-4 (la dérive pendant la réaction, le freinage de R8 avant un plongeon).
///
/// LOT 14 (2026-12-22, R200 ; spécification specs/moteur-de-match/14-lot-fermer-le-tireur.md), un interrupteur éteint par
/// défaut, qui RÉCRIT pour le tir seulement la pression de R35 et le pied de R132 :
/// - R200, « on gêne le tireur de face » : la pression de face réduit le but, la pression de dos presque pas
///   (recherche/tactique/08, A21, A22 : le sens est sourcé, l'ampleur ne l'est pas). Allumée, pour l'attribut « tir »
///   seulement, chaque adversaire de champ à « pression.rayon » ou moins du tireur compte pour (1 − d / rayon) × max(0 ;
///   cos φ), φ étant l'angle entre « tireur → centre du but visé » et « tireur → adversaire » ; somme plafonnée à 1, comme
///   R35. Le pied (R132) cherche l'adversaire le plus proche parmi ceux qui sont devant (cos φ > 0). Un seul filtre
///   (<see cref="CosinusDeFace"/>) pour <see cref="FacteurDErreur"/>, <see cref="PiedDuTir"/> et le pied d'une scène : la
///   frappe réelle et la chance qu'estime le porteur lisent la même chose. Les passes, les contrôles et la pression que
///   lit le porteur pour décider (R35) ne changent pas. SANS SOURCE : L14-3 (la forme en cosinus : 1 de face, 0 de côté et de dos).
///
/// INTERRUPTEURS (un par règle, éteints par défaut) : éteints, ce module rend ce que R54 et R69 rendaient, au bit près
/// (dispersion « tir.erreur_angle » et « tir.erreur_hauteur » ; arrêt par la portée en largeur).
/// </summary>
public sealed partial class ModeleDuTir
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

    // --- Lot 12 (R186), éteinte par défaut.
    /// <summary>
    /// R186 : en jeu, le gardien réagit au ballon. Allumée, R162 ne joue plus nulle part (elle est réservée au penalty,
    /// qui n'existe pas encore) : ni côté deviné, ni départ avant la frappe ; la couverture est celle de R135, 4. Sans
    /// effet sans R135 et R162 (elle ne fait que retirer R162). Éteinte : R162 telle quelle.
    /// </summary>
    public bool AvecGardienQuiReagit { get; set; }

    /// <summary>R162 joue-t-elle ? Oui si elle est allumée et que R186 ne l'a pas mise en réserve. Tout ce qui lisait l'interrupteur de R162 lit ceci.</summary>
    public bool GardienQuiDevine => AvecGardienQuiAnticipe && !AvecGardienQuiReagit;

    // --- Lot 13 (R196), éteinte par défaut.
    /// <summary>
    /// R196 : pris à contre-pied, le gardien freine avant de plonger. Allumée, sa couverture lit la composante en largeur
    /// de sa vitesse sur la photo de la frappe. Sans effet sans R135 et R186. Éteinte : sa vitesse n'est pas lue.
    /// </summary>
    public bool AvecContrePiedDuGardien { get; set; }

    /// <summary>R196 joue-t-elle ? Oui si elle est allumée avec R135 (l'arrêt dans le plan) et R186 (le gardien réagit au ballon : sans elle, R162 fixe déjà ce que coûte un mauvais départ).</summary>
    public bool ContrePiedDuGardien => AvecContrePiedDuGardien && AvecArretDuGardien && AvecGardienQuiReagit;

    // --- Lot 26 (R229), éteinte par défaut.
    /// <summary>
    /// R229 : le gardien de près bloque. Allumée, tout ballon qui traverse le plan du gardien à « gardien.part_bloc » × sa
    /// taille ou moins de son axe, entre le sol et sa taille, est arrêté : le corps (les jambes, le tronc, les bras le long
    /// du corps) est un mur, que le ballon passe à ras de terre ou à hauteur de poitrine. S'ajoute à R135 : ce que R135
    /// arrête, elle l'arrête encore. Sans effet sans R135. Éteinte : R135 telle quelle, au bit près.
    /// </summary>
    public bool AvecBlocDuGardien { get; set; }

    /// <summary>R229 joue-t-elle ? Oui si elle est allumée avec R135 (l'arrêt dans le plan du gardien).</summary>
    public bool BlocDuGardien => AvecBlocDuGardien && AvecArretDuGardien;

    /// <summary>R229 : le réglage de la règle, demandé interrupteur allumé ou non.</summary>
    public const string ReglageDuBloc = "gardien.part_bloc";

    /// <summary>R229 : la demi-largeur du corps qui bloque, en part de la taille du gardien.</summary>
    public double PartDuBloc { get; }

    // --- Lot 27 (R231, R232), éteintes par défaut.
    /// <summary>
    /// R231 : le gardien lit le tireur. Allumée, un tir du jeu (ni penalty ni coup franc ni tête) parti à
    /// « gardien_lit.distance_max » ou moins du centre du but, et dont le ballon passe hors de ses bras, est arrêté comme
    /// R162 l'arrête : le gardien a lu le bon côté (chance q de R162, lue sur son « anticipation ») et part
    /// « gardien.depart_anticipe » avant la frappe, ou le mauvais et perd ce temps en plus de sa réaction. R162 est
    /// jouée au jeu pour ces tirs seulement, même quand R186 la met en réserve. Sans effet sans R135. Éteinte : R135 telle
    /// quelle, au bit près.
    /// </summary>
    public bool AvecLectureDuTireur { get; set; }

    /// <summary>
    /// R232 : la dispersion dépend de la distance. Allumée, le coefficient du lot 14b est multiplié, pour un tir du jeu, par
    /// <see cref="FacteurDeDistance"/> : 1 à « tir_distance.proche » ou moins du centre du but, « tir_distance.facteur_lointain »
    /// à « tir_distance.lointaine » ou plus, entre les deux une droite. Sans effet sans R131 et le lot 14b. Éteinte : le
    /// coefficient seul, au bit près.
    /// </summary>
    public bool AvecDispersionParDistance { get; set; }

    /// <summary>R231 : « gardien_lit.distance_max », la distance du tireur au centre du but jusqu'où le gardien lit son geste.</summary>
    public const string ReglageDeLaDistanceDeLecture = "gardien_lit.distance_max";
    /// <summary>R232 : les trois réglages de la distance et du facteur.</summary>
    public const string ReglageDeLaDistanceProche = "tir_distance.proche", ReglageDeLaDistanceLointaine = "tir_distance.lointaine", ReglageDuFacteurLointain = "tir_distance.facteur_lointain";

    public double DistanceDeLecture { get; }
    public double DistanceProche { get; }
    public double DistanceLointaine { get; }
    public double FacteurLointain { get; }

    /// <summary>
    /// R231 : le gardien lit-il le geste d'un tireur parti de (x0 ; y0) vers le but en x = xDuBut ? Oui si la règle est
    /// allumée avec R135 et que le tireur est à « gardien_lit.distance_max » ou moins du centre du but. Calculé comme la
    /// distance que la Physique écrit au journal (<c>DistanceAuBut</c>).
    /// </summary>
    public bool LitLeTireur(double x0, double y0, double xDuBut) =>
        AvecLectureDuTireur && AvecArretDuGardien && DistanceAuCentreDuBut(x0, y0, xDuBut) <= DistanceDeLecture;

    /// <summary>La distance du point (x0 ; y0) au centre de la ligne de but en x = xDuBut : celle que la Physique écrit au journal.</summary>
    public static double DistanceAuCentreDuBut(double x0, double y0, double xDuBut) => Maths.Racine((xDuBut - x0) * (xDuBut - x0) + y0 * y0);

    /// <summary>
    /// R232 : le facteur de la dispersion à cette distance du centre du but : 1 jusqu'à « tir_distance.proche », le facteur
    /// lointain à partir de « tir_distance.lointaine », une droite entre les deux.
    /// </summary>
    public double FacteurDeDistance(double distance)
    {
        if (distance <= DistanceProche) return 1.0;
        if (distance >= DistanceLointaine) return FacteurLointain;
        return 1.0 + (FacteurLointain - 1.0) * (distance - DistanceProche) / (DistanceLointaine - DistanceProche);
    }

    // --- Lot 14 (R200), éteinte par défaut.
    /// <summary>
    /// R200 : on gêne le tireur de face. Allumée, la pression lue par un tir (attribut « tir ») et son pied (R132) ne
    /// comptent que les adversaires placés devant le tireur, pondérés par le cosinus de leur angle avec la direction du
    /// but. Éteinte : R35 et R132 telles quelles.
    /// </summary>
    public bool AvecPressionDeFace { get; set; }

    // --- Lot 14b (étalonnage de la précision), éteint par défaut.
    /// <summary>
    /// Lot 14b, « étalonnage de la précision » (décision de Raphaël du 2026-12-23) : en match, les deux écarts-types de
    /// R131 sont multipliés par UN coefficient, « tir.coefficient_dispersion_match », le même pour toutes les situations
    /// (largeur et hauteur, tout pied, toute surface, toute pression). La loi mesurée ballon posé (v^0,505 en largeur,
    /// v^2,06 en hauteur, cou-de-pied, pied faible) ne change pas : seul le niveau bouge. Ce coefficient est ÉTALONNÉ sur
    /// la part de tirs cadrés réelle (35 à 41 %, table 05, ligne 2), jamais sur les buts : aucune dispersion n'est
    /// publiée pour un ballon qui roule, un tireur en course ou pressé (fiche tactique 10, ligne « SS »). Il passe par
    /// <see cref="Dispersion"/>, la seule fonction qui calcule une dispersion : la frappe réelle (Physique) et la chance
    /// qu'estime le porteur (R133) lisent donc la même. La montée de R159 (un déplacement du centre) n'est pas touchée.
    /// Sans effet sans R131. Éteint : R131 telle quelle, au bit près.
    /// </summary>
    public bool AvecPrecisionEtalonnee { get; set; }

    /// <summary>Le seul réglage du lot 14b, demandé au fichier interrupteur allumé ou non.</summary>
    public const string ReglageDuCoefficientDeDispersion = "tir.coefficient_dispersion_match";

    /// <summary>L'attribut du tir : R200 ne joue que pour lui (les passes et les contrôles gardent R35).</summary>
    public const string AttributDuTir = "tir";

    /// <summary>
    /// Vrai quand un nœud de la grille peut être arrêté « en partie » (R158 ou R162 allumée, avec R135) : les sommes sont
    /// alors sur 10¹⁵ ; sinon sur 10¹⁰, au bit près celles d'avant le lot. R186 allumée, R162 ne compte plus : sans R158
    /// l'arrêt d'un nœud vaut de nouveau 0 ou 1 (R186, 5).
    /// </summary>
    public bool ArretPartiel => AvecArretDuGardien && (AvecPorteeEstimee || GardienQuiDevine || AvecLectureDuTireur);

    /// <summary>Ce à quoi une somme de R133 de ce modèle se rapporte : p = somme / UniteDesSommes.</summary>
    public long UniteDesSommes => ArretPartiel ? UniteAvecArretPartiel : Unite;

    // --- Valeurs réemployées (déjà lues par la Physique et la Décision ; demandées ici une fois de plus, sans effet sur l'en-tête).
    private readonly double _pressionRayon, _partPression, _partCourse, _baseTechnique;
    private readonly double _vitessePlancher, _vitesseEtendue, _accelerationPlancher, _accelerationEtendue;
    private readonly double _gardienVitesse, _gardienAcceleration, _gardienNiveau, _gardienPortee, _gardienVitessePlongeon, _gardienReaction;
    private readonly double _tirVitessePlancher, _tirVitesseEtendue, _tirErreurAngle, _tirErreurHauteur, _tirRayonContre, _hauteurTete;
    // Lot 13 (R194, R195, R196) : des valeurs de R8 et du passeur, réemployées (aucune valeur nouvelle).
    private readonly double _partFreinage, _vitesseArretNet, _partDemarrage, _passeVitesseEstimee;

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

    // --- Valeur du lot 14b (étalonnage de la précision).
    public double CoefficientDeDispersionEnMatch { get; }

    /// <summary>Lot 15 (R202 à R211) : les huit valeurs du lot, lues et contrôlées une fois, pour la Décision et la Physique.</summary>
    public ReglagesDuLot15 ReglagesDuLot15 { get; }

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

        // Lot 14b (étalonnage de la précision) : demandée interrupteur allumé ou non.
        CoefficientDeDispersionEnMatch = PlusGrandQueZero(r, ReglageDuCoefficientDeDispersion, "un facteur plus grand que 0 (1 : la dispersion mesurée ballon posé, telle quelle)");

        // Lot 26 (R229) : demandée règle allumée ou non. Le corps d'un gardien ne bloque pas plus que ses bras couvrent (« gardien.part_envergure »).
        PartDuBloc = r.Demander(ReglageDuBloc);
        if (!(PartDuBloc >= 0.0 && PartDuBloc <= PartEnvergure))
            throw LecteurDeReglages.MauvaisReglage(ReglageDuBloc, "une part de la taille du gardien, de 0 (aucun bloc) à la valeur de gardien.part_envergure (ce que ses bras couvrent sans bouger)");

        // Lot 27 (R231, R232) : demandées règles allumées ou non.
        DistanceDeLecture = r.Demander(ReglageDeLaDistanceDeLecture);
        if (!(DistanceDeLecture >= 0.0))
            throw LecteurDeReglages.MauvaisReglage(ReglageDeLaDistanceDeLecture, "une distance en mètres, positive ou nulle : le gardien lit le geste d'un tireur à cette distance du centre du but ou moins (R231)");
        DistanceProche = r.Demander(ReglageDeLaDistanceProche);
        if (!(DistanceProche >= 0.0))
            throw LecteurDeReglages.MauvaisReglage(ReglageDeLaDistanceProche, "une distance en mètres, positive ou nulle : jusqu'à elle, la dispersion d'un tir du jeu ne dépend pas de la distance (R232)");
        DistanceLointaine = r.Demander(ReglageDeLaDistanceLointaine);
        if (!(DistanceLointaine > DistanceProche))
            throw LecteurDeReglages.MauvaisReglage(ReglageDeLaDistanceLointaine, "une distance en mètres, plus grande que tir_distance.proche (qui est positive ou nulle) : la dispersion baisse entre les deux (R232)");
        FacteurLointain = r.Demander(ReglageDuFacteurLointain);
        if (!(FacteurLointain > 0.0 && FacteurLointain <= 1.0))
            throw LecteurDeReglages.MauvaisReglage(ReglageDuFacteurLointain, "un facteur plus grand que 0 et d'au plus 1 : la part de la dispersion qui reste à « tir_distance.lointaine » et au-delà (R232) ; 1 : la dispersion ne dépend pas de la distance");

        // Lot 15 (R202 à R211) : demandées règles allumées ou non. La gravité (R207) est celle du ballon, déjà lue par la Physique.
        ReglagesDuLot15 = new ReglagesDuLot15(r);
        GraviteDuBallon = r.Demander("ballon.gravite");

        // Lot 13 (R193 à R196) : aucune valeur nouvelle ; celles de R8 et du passeur, déjà lues et contrôlées par la Physique et la Décision.
        _partFreinage = r.Demander("deplacement.part_freinage");
        _vitesseArretNet = r.Demander("deplacement.vitesse_arret_net");
        _partDemarrage = r.Demander("deplacement.part_demarrage");
        _passeVitesseEstimee = r.Demander("passe.vitesse_estimee");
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

    /// <summary>R7 : son freinage maximal, en m/s² : son accélération maximale × « deplacement.part_freinage » (le même calcul que la Physique).</summary>
    public double FreinageMaximal(JoueurVu joueur) => AccelerationMaximale(joueur) * _partFreinage;

    /// <summary>
    /// R8 : s, la vitesse d'où ce joueur s'arrête en un pas : le plus grand de « deplacement.vitesse_arret_net » et de ce
    /// qu'il perd en un pas de freinage (b = f × 0,1 s). Le même calcul que <see cref="PasDuJoueur.Deplacer"/>.
    /// </summary>
    public double VitesseDArretNet(JoueurVu joueur)
    {
        double baisse = FreinageMaximal(joueur) * PasDuJoueur.DureeDuPas;
        return _vitesseArretNet > baisse ? _vitesseArretNet : baisse;
    }

    /// <summary>R8 : « deplacement.part_demarrage », le surcroît d'accélération à l'arrêt (R195 le lit pour prévoir un pas de course).</summary>
    public double PartDemarrage => _partDemarrage;

    /// <summary>« passe.vitesse_estimee » (R194 : le temps d'une passe suivante).</summary>
    public double VitesseEstimeeDeLaPasse => _passeVitesseEstimee;

    /// <summary>R194 : v_réf, la vitesse du tir que le gardien suppose (il ne connaît pas la frappe du tireur) : « tir.vitesse_plancher » + 0,5 × « tir.vitesse_etendue ».</summary>
    public double VitesseDeReferenceDuTir => _tirVitessePlancher + 0.5 * _tirVitesseEtendue;

    /// <summary>
    /// R196 : x = max(0 ; |w_v| − s) pour ce gardien sur cette photo, w_v la composante en largeur de sa vitesse. Se
    /// calcule règle allumée ou non (les compteurs du lot 13 disent « prêt » ou non même lot éteint).
    /// </summary>
    public double ExcesDeVitesseEnLargeur(JoueurVu gardien)
    {
        double x = Maths.Absolu(gardien.Vy) - VitesseDArretNet(gardien);
        return x > 0.0 ? x : 0.0;
    }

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
    /// R200, 3, LE filtre « de face » : cos φ, φ étant l'angle entre « tireur → centre du but visé » (xDuBut ; 0) et
    /// « tireur → adversaire », dans le repère du terrain. Adversaire sur le tireur (d = 0) : 1 (R200, 1). Tireur sur le
    /// centre du but (aucune direction) : 1, tout adversaire compte comme avec R35. Jamais plus de 1 (l'arrondi est rogné :
    /// la pression de face ne dépasse jamais celle de R35).
    /// </summary>
    public static double CosinusDeFace(double tx, double ty, double xDuBut, double jx, double jy)
    {
        double gx = xDuBut - tx, gy = 0.0 - ty, rx = jx - tx, ry = jy - ty;
        double ng = Maths.Racine(gx * gx + gy * gy), d = Maths.Racine(rx * rx + ry * ry);
        if (!(d > 0.0) || !(ng > 0.0)) return 1.0;
        double cos = (gx * rx + gy * ry) / (ng * d);
        return cos < 1.0 ? cos : 1.0;
    }

    /// <summary>
    /// R200, 1 : la pression de face subie par ce tireur là où il est : la somme, sur les adversaires de champ à
    /// « pression.rayon » ou moins, de (1 − d / rayon) × max(0 ; cos φ) ; plafonnée à 1, comme R35. Se calcule règle
    /// allumée ou non (compteur (d) du lot 14) ; <see cref="FacteurDErreur"/> ne la lit que règle allumée.
    /// </summary>
    public double PressionDeFace(PhotoDeLInstant photo, JoueurVu tireur)
    {
        double xDuBut = photo.SensDe(tireur.Equipe) * photo.Longueur / 2.0;
        double somme = 0.0;
        IReadOnlyList<JoueurVu> joueurs = photo.Joueurs;
        for (int i = 0; i < joueurs.Count; i++)
        {
            JoueurVu j = joueurs[i];
            if (j.Equipe == tireur.Equipe || j.EstGardien) continue;
            double distance = Maths.Racine((tireur.X - j.X) * (tireur.X - j.X) + (tireur.Y - j.Y) * (tireur.Y - j.Y));
            double part = 1.0 - distance / _pressionRayon;
            if (!(part > 0.0)) continue;
            double cos = CosinusDeFace(tireur.X, tireur.Y, xDuBut, j.X, j.Y);
            if (cos > 0.0) somme += part * cos;
        }
        return somme < 1.0 ? somme : 1.0;
    }

    /// <summary>
    /// R51, un seul exemplaire (R135, 8) : (1 + part_pression × pression) × (1 + part_course × course) × (base_technique −
    /// niveau), sur la photo du pas. R71, R73 : ballon en main, le gardien ne subit aucune pression, et son niveau est
    /// « gardien_provisoire.niveau ». « sansPression » : E calculé à pression nulle (le p0 de R113, R133, 6).
    /// R200 (lot 14, éteinte dans le jeu) : pour l'attribut « tir » seulement, la pression est celle de face ; pour tout
    /// autre geste (passe, centre, contrôle), R35 telle quelle.
    /// </summary>
    public double FacteurDErreur(PhotoDeLInstant photo, JoueurVu vu, string attribut, bool sansPression = false)
    {
        double pression = vu.EstGardien || sansPression ? 0.0
            : AvecPressionDeFace && attribut == AttributDuTir ? PressionDeFace(photo, vu) : Pression(photo, vu);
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
    /// R200, 2 (lot 14, éteinte dans le jeu) : l'adversaire le plus proche se cherche seulement parmi ceux qui sont devant
    /// le tireur (cos φ > 0, <see cref="CosinusDeFace"/>) : un défenseur dans le dos ne ferme pas le bon pied.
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
            if (AvecPressionDeFace && !(CosinusDeFace(tireur.X, tireur.Y, xDuBut, j.X, j.Y) > 0.0)) continue;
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
    /// Lot 14b allumé (<see cref="AvecPrecisionEtalonnee"/>) : les deux σ × « tir.coefficient_dispersion_match ».
    /// </summary>
    public DispersionDuTir Dispersion(JoueurVu tireur, double vitesse, string pied, double e, double? distanceAuBut = null)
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
        double sigmaH = SigmaHRef * Maths.Puissance(rapport, ExposantH) * t * fh;
        double sigmaV = SigmaVRef * Maths.Puissance(rapport, ExposantV) * t * fv;
        // Lot 14b : un seul coefficient, sur les deux écarts-types. Éteint : aucune multiplication (pas même par 1), au bit près.
        if (AvecPrecisionEtalonnee)
        {
            sigmaH *= CoefficientDeDispersionEnMatch;
            sigmaV *= CoefficientDeDispersionEnMatch;
            // Lot 27 (R232) : un tir du jeu dont on donne la distance au centre du but. Éteint, ou sans distance : aucune multiplication, au bit près.
            if (AvecDispersionParDistance && distanceAuBut is double distance)
            {
                double facteur = FacteurDeDistance(distance);
                sigmaH *= facteur;
                sigmaV *= facteur;
            }
        }
        return new DispersionDuTir(
            sigmaH,
            sigmaV,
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
            // R196 (lot 13) : sa course en largeur sur la photo de la frappe. x = 0 (ou règle éteinte) : il est prêt, R135 tel quel.
            double exces = ContrePiedDuGardien ? ExcesDeVitesseEnLargeur(g) : 0.0;
            return new GardienAuTir(g.Equipe, g.Numero, g.X, g.Y, planX, avancee,
                g.Motif == MotifFermetureDuGardien ? HauteurCentreBasse : HauteurCentre, reaction, plongeon, r0, rp, (rp - r0) / plongeon)
            {
                // R162, 2 : q se lit sur l'attribut « anticipation » du gardien, celui de son fichier (point CD-13).
                ChanceDeLecture = GardienQuiDevine || AvecLectureDuTireur ? ChanceDeLecture(g.Attribut("anticipation") / 100.0) : 0.0,
                VitesseEnLargeur = exces > 0.0 ? g.Vy : 0.0, ExcesDeVitesse = exces, Freinage = exces > 0.0 ? FreinageMaximal(g) : 0.0,
                // R229 (lot 26) : le corps qui bloque, lu sur sa taille, comme ses bras (R135, 5). Éteinte ou sans bloc : 0, aucun bloc.
                DemiLargeurDuBloc = BlocDuGardien ? PartDuBloc * taille : 0.0, HauteurDuCorps = BlocDuGardien ? taille : 0.0,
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
        out double tempsAuPlan, out double ecartY, out double delta) =>
        AuPlanDuGardien(g, x0, y0, xDuBut, sens, t, out tempsAuPlan, out ecartY, out delta, out _);

    /// <summary>La même rencontre, qui rend aussi « ecartH », l'écart en hauteur entre le ballon et le centre du gardien (R196 refait Δ avec un gardien déplacé en largeur). Publique pour les tests du lot 13.</summary>
    public static bool AuPlanDuGardien(GardienAuTir g, double x0, double y0, double xDuBut, int sens, in TrajectoireDeTir t,
        out double tempsAuPlan, out double ecartY, out double delta, out double ecartH)
    {
        tempsAuPlan = ecartY = delta = ecartH = 0.0;
        if (sens * (xDuBut - x0) <= g.Avancee) return false;
        tempsAuPlan = (g.PlanX - x0) / t.Vx;
        // Lot 15 (R206, R207) : la hauteur se lit sur la courbe du vol ; sans hauteur de départ ni gravité, le calcul d'avant, au bit près.
        double y = y0 + t.Vy * tempsAuPlan, h = t.H0 == 0.0 && t.Gravite == 0.0 ? t.Vz * tempsAuPlan : t.H0 + t.Vz * tempsAuPlan - 0.5 * t.Gravite * tempsAuPlan * tempsAuPlan;
        if (!(h > 0.0)) h = 0.0;
        ecartY = y - g.Y;
        ecartH = h - g.HauteurDuCentre;
        delta = Maths.Racine(ecartY * ecartY + ecartH * ecartH);
        return true;
    }

    /// <summary>
    /// R196, 2 et 3, pour un gardien qui n'est pas prêt (x &gt; 0) et une réaction « reaction » (t_r) donnée :
    /// 2. il continue pendant sa réaction : son centre se déplace en largeur de signe(w_v) × x × min(t_g ; t_r) ; « delta »
    ///    (Δ) se calcule de là ;
    /// 3. « tau » (τ), le temps dont il dispose pour bouger : t_g − t_r ; moins x / f s'il doit d'abord freiner, c'est-à-dire
    ///    si le ballon passe du côté opposé à sa course (le signe de v_b − v_G, v_G déplacé, est contraire à celui de w_v) ET
    ///    hors de ses bras (|v_b − v_G| &gt; r0). « contrePied » : vrai dans ce cas. Sans freinage possible (f nul) : τ sans fin
    ///    négatif, il ne couvre que ses bras.
    /// « ecartY » et « ecartH » : les écarts de <see cref="AuPlanDuGardien"/>, gardien à sa place de la photo.
    /// </summary>
    public static void CourseAuMomentDuTir(GardienAuTir g, double tempsAuPlan, double ecartY, double ecartH, double reaction,
        out double delta, out double tau, out bool contrePied)
    {
        double x = g.ExcesDeVitesse;
        bool versLesYCroissants = g.VitesseEnLargeur > 0.0;
        double derive = x * (tempsAuPlan < reaction ? tempsAuPlan : reaction);
        double ecart = versLesYCroissants ? ecartY - derive : ecartY + derive;
        delta = Maths.Racine(ecart * ecart + ecartH * ecartH);
        tau = tempsAuPlan - reaction;
        contrePied = (versLesYCroissants ? ecart < 0.0 : ecart > 0.0) && Maths.Absolu(ecart) > g.PorteeSansBouger;
        if (contrePied) tau = g.Freinage > 0.0 ? tau - x / g.Freinage : double.NegativeInfinity;
    }

    /// <summary>R196 : l'arrêt exact (vrais attributs) d'un gardien qui n'est pas prêt : Δ et τ de <see cref="CourseAuMomentDuTir"/>, puis la couverture de R135, 4.</summary>
    private bool ArreteEnCourse(GardienAuTir g, double tempsAuPlan, double ecartY, double ecartH)
    {
        CourseAuMomentDuTir(g, tempsAuPlan, ecartY, ecartH, g.Reaction, out double delta, out double tau, out _);
        return delta <= CouvertureApres(tau, g.PorteeSansBouger, g.PorteeDePlongeon, g.VitesseDePlongeon, g.DureeDuPlongeon);
    }

    /// <summary>
    /// R196, compteur (e) du lot 13 : vrai si, pour ce tir, le gardien est pris à contre-pied (il n'est pas prêt, le ballon
    /// passe du côté opposé à sa course, hors de ses bras : il freine avant de plonger). Faux sans gardien, règle éteinte
    /// (x = 0), ou tireur dans son plan ou derrière.
    /// </summary>
    public bool AContrePied(GardienAuTir? g, double x0, double y0, double xDuBut, int sens, in TrajectoireDeTir t)
    {
        if (g == null || !t.Coupe || !(g.ExcesDeVitesse > 0.0)) return false;
        if (!AuPlanDuGardien(g, x0, y0, xDuBut, sens, t, out double tempsAuPlan, out double ecartY, out _, out double ecartH)) return false;
        CourseAuMomentDuTir(g, tempsAuPlan, ecartY, ecartH, g.Reaction, out _, out _, out bool contrePied);
        return contrePied;
    }

    /// <summary>
    /// R194 (lot 13) : ce que ce gardien couvre en « temps » secondes, par R135, 4, avec ses propres attributs (réflexes,
    /// taille), départ arrêté. Un seul exemplaire de la couverture : la Décision la demande ici, elle ne la recopie pas.
    /// Se calcule que R135 soit allumée ou non (c'est ce que le gardien sait de lui-même).
    /// </summary>
    public double CouvertureDe(JoueurVu gardien, double temps)
    {
        double n = AttributOuDefaut(gardien, AttributReflexes) / 100.0;
        double taille = gardien.Attribut("taille") / 100.0;
        double plongeon = PlongeonLent + n * (PlongeonVif - PlongeonLent);
        double r0 = PartEnvergure * taille, rp = DeplacementPlongeon + PartExtension * taille;
        return CouvertureApres(temps - (ReactionLente - n * (ReactionLente - ReactionVive)), r0, rp, plongeon, (rp - r0) / plongeon);
    }

    /// <summary>
    /// R162, 1 : la lecture du gardien joue-t-elle pour ce tir ? Oui si R162 et R135 sont allumées, qu'il y a un gardien,
    /// que le tireur est devant son plan et que le ballon ne vient pas sur lui (|v_b − v_G| &gt; r0). Sinon R135 tel quel.
    /// </summary>
    public bool LectureUtile(GardienAuTir? g, double x0, double y0, double xDuBut, int sens, in TrajectoireDeTir t) =>
        (GardienQuiDevine || AvecLectureDuTireur) && AvecArretDuGardien && g != null && t.Coupe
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
        if (!AuPlanDuGardien(g, x0, y0, xDuBut, sens, t, out double tempsAuPlan, out double ecartY, out double delta, out double ecartH)) return false;
        // R229 (lot 26, éteinte dans le jeu) : le corps du gardien est un mur, quel que soit le temps dont il dispose.
        if (BlocheLeBallon(g, ecartY, ecartH)) return true;
        // Lot 27 (R231) : la lecture n'est tirée (donc donnée) que pour un tir proche du jeu ; la distance est déjà jugée par la Physique.
        if ((GardienQuiDevine || AvecLectureDuTireur) && bonneLecture is bool bon && Maths.Absolu(ecartY) > g.PorteeSansBouger)
            return delta <= CouvertureLue(g, tempsAuPlan, bon);
        // R196 (lot 13) : un gardien qui court en largeur (x > 0) continue pendant sa réaction et freine s'il est pris à contre-pied.
        if (g.ExcesDeVitesse > 0.0) return ArreteEnCourse(g, tempsAuPlan, ecartY, ecartH);
        return delta <= Couverture(g, tempsAuPlan);
    }

    /// <summary>
    /// R229 (lot 26) : le ballon qui traverse le plan du gardien à « gardien.part_bloc » × sa taille ou moins de son axe, et
    /// entre le sol et sa taille, touche son corps : les jambes pour un ballon à ras de terre, le tronc plus haut. « ecartH »
    /// est l'écart à la hauteur de son centre (R135, 3) : la hauteur du ballon est celle du centre plus cet écart. Règle
    /// éteinte, ou sans bloc : jamais.
    /// </summary>
    private static bool BlocheLeBallon(GardienAuTir g, double ecartY, double ecartH) =>
        g.DemiLargeurDuBloc > 0.0 && Maths.Absolu(ecartY) <= g.DemiLargeurDuBloc && g.HauteurDuCentre + ecartH <= g.HauteurDuCorps;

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
    public int PartDArret(GardienAuTir? g, double x0, double y0, double xDuBut, int sens, in TrajectoireDeTir t, bool estimee, bool tirDuJeu = false)
    {
        if (g == null || !t.Coupe) return 0;
        if (!ArretPartiel) return Arrete(g, x0, y0, xDuBut, sens, t) ? ArretCertain : 0;
        if (!AuPlanDuGardien(g, x0, y0, xDuBut, sens, t, out double tg, out double ecartY, out double delta, out double ecartH)) return 0;
        // R229 (lot 26, éteinte dans le jeu) : le corps du gardien est un mur ; le tireur le voit, il le compte comme l'arrêt réel.
        if (BlocheLeBallon(g, ecartY, ecartH)) return ArretCertain;
        // Lot 27 (R231) : « tirDuJeu » dit que ce tir est un tir ordinaire (la lecture de la Physique n'est tirée que pour lui) ; les têtes et les coups francs n'ont pas de lecture.
        bool lue = (GardienQuiDevine || (tirDuJeu && LitLeTireur(x0, y0, xDuBut))) && Maths.Absolu(ecartY) > g.PorteeSansBouger;
        // R196 (lot 13) : le gardien court en largeur (x > 0 ; jamais avec R162, que R186 a mise en réserve).
        bool enCourse = !lue && g.ExcesDeVitesse > 0.0;
        if (!estimee)
        {
            if (enCourse) return ArreteEnCourse(g, tg, ecartY, ecartH) ? ArretCertain : 0;
            if (!lue) return delta <= Couverture(g, tg) ? ArretCertain : 0;
            double bon = delta <= CouvertureLue(g, tg, true) ? 1.0 : 0.0, mauvais = delta <= CouvertureLue(g, tg, false) ? 1.0 : 0.0;
            return (int)Maths.Arrondir(ArretCertain * (g.ChanceDeLecture * bon + (1.0 - g.ChanceDeLecture) * mauvais));
        }
        double r0 = g.PorteeSansBouger, rp = g.PorteeDePlongeon;
        double duree0 = (rp - r0) / PlongeonLent, duree1 = (rp - r0) / PlongeonVif;
        if (enCourse)
        {
            // R196, 4 : la course du gardien se voit, pas ses réflexes. Deux marges, réflexes 0 puis 1, chacune avec son t_r
            // (la dérive et le freinage en dépendent) : M₀ = C₀ − Δ₀, M₁ = C₁ − Δ₁. Arrêt estimé : 1 si M₀ ≥ 0 ; sinon 0 si
            // M₁ < 0 ; sinon M₁ / (M₁ − M₀).
            CourseAuMomentDuTir(g, tg, ecartY, ecartH, ReactionLente, out double delta0, out double tau0, out _);
            CourseAuMomentDuTir(g, tg, ecartY, ecartH, ReactionVive, out double delta1, out double tau1, out _);
            double marge0 = CouvertureApres(tau0, r0, rp, PlongeonLent, duree0) - delta0, marge1 = CouvertureApres(tau1, r0, rp, PlongeonVif, duree1) - delta1;
            double part = marge0 >= 0.0 ? 1.0 : !(marge1 >= 0.0) ? 0.0 : marge1 / (marge1 - marge0);
            return (int)Maths.Arrondir(ArretCertain * part);
        }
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
        /// <summary>Mémoire de R132 pour cette scène : les adversaires de champ les plus proches du tireur (à égalité de distance), et cette distance. Lus à la première demande.</summary>
        public List<(double Rx, double Ry)>? PlusProches;
        public double DistanceDesPlusProches;
        /// <summary>Mémoire de R131 pour cette scène : la dispersion par (vitesse, pied) ; une scène n'en a que quelques-unes.</summary>
        public readonly List<(double Vitesse, string Pied, DispersionDuTir Dispersion)> Dispersions = new();
    }

    /// <summary>
    /// R132 pour le tireur d'une scène : la même réponse que <see cref="PiedDuTir"/> sur sa photo, au bit près. Les
    /// adversaires les plus proches ne dépendent pas du point visé : ils sont cherchés une fois par scène ; seul le côté
    /// (le produit en croix avec la droite tireur → point visé) se relit pour chaque point. R200 : seuls ceux de devant.
    /// </summary>
    private string PiedDuTirDeLaScene(Scene s, double viseY)
    {
        if (s.PlusProches == null)
        {
            var proches = new List<(double, double)>();
            double distanceMin = double.PositiveInfinity;
            foreach (JoueurVu j in s.Photo.Joueurs)
            {
                if (j.Equipe == s.Tireur.Equipe || j.EstGardien) continue;
                // R200, 2 et 3 : le même filtre que PiedDuTir et que la pression de face.
                if (AvecPressionDeFace && !(CosinusDeFace(s.Tireur.X, s.Tireur.Y, s.XDuBut, j.X, j.Y) > 0.0)) continue;
                double rx = j.X - s.Tireur.X, ry = j.Y - s.Tireur.Y;
                double d = Maths.Racine(rx * rx + ry * ry);
                if (d > distanceMin) continue;
                if (d < distanceMin) { distanceMin = d; proches.Clear(); }
                proches.Add((rx, ry));
            }
            s.PlusProches = proches;
            s.DistanceDesPlusProches = distanceMin;
        }
        if (!(s.DistanceDesPlusProches <= _pressionRayon) || s.PlusProches.Count == 0) return PiedFort;
        double dx = s.XDuBut - s.Tireur.X, dy = viseY - s.Tireur.Y;
        bool droitier = PiedFortDe(s.Tireur) != PiedGauche;
        foreach ((double rx, double ry) in s.PlusProches)
        {
            double produit = dx * ry - dy * rx;
            if (!(droitier ? produit < 0.0 : produit > 0.0)) return PiedFort;
        }
        return PiedFaible;
    }

    /// <summary>R131 pour le tireur d'une scène : la même réponse que <see cref="Dispersion"/>, relue en mémoire quand la vitesse et le pied ont déjà servi dans cette scène.</summary>
    private DispersionDuTir DispersionDeLaScene(Scene s, double vitesse, string pied)
    {
        foreach ((double v, string p, DispersionDuTir d) in s.Dispersions)
            if (BitConverter.DoubleToInt64Bits(v) == BitConverter.DoubleToInt64Bits(vitesse) && p == pied) return d;
        DispersionDuTir neuve = Dispersion(s.Tireur, vitesse, pied, s.E, DistanceAuCentreDuBut(s.X0, s.Y0, s.XDuBut));
        s.Dispersions.Add((vitesse, pied, neuve));
        return neuve;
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
        /// <summary>Le cosinus et le sinus de l'écart d'élévation de chaque nœud : des tableaux partagés (<see cref="Trigonometrie"/>), jamais modifiés.</summary>
        public double[] CosEcart = TableauVide, SinEcart = TableauVide;
        public bool Possible;
        /// <summary>
        /// R165, réduction exacte : les directions au sol (un bit par nœud) qui ne peuvent être cadrées à aucune élévation
        /// (elles ne vont pas vers la ligne de but, ou la coupent à plus de 3,66 m + la marge), la somme de leurs poids, et
        /// la plus courte distance au sol jusqu'à la ligne de but parmi les autres. Calculées à la première demande.
        /// </summary>
        public bool HorsCadrePret;
        public int HorsCadre;
        public long PoidsHorsCadre;
        public double PlusCourtCheminAuSol;
        /// <summary>
        /// R165, réduction exacte (e), quand le tireur est devant le plan du gardien : pour chaque direction gardée, le
        /// carré de l'écart en largeur entre le ballon et le gardien dans ce plan ; le plus court et le plus long chemin
        /// au sol jusqu'à ce plan.
        /// </summary>
        public readonly double[] EcartAuGardien2 = new double[Noeuds];
        public double PlusCourtCheminAuPlan, PlusLongCheminAuPlan;
        /// <summary>Les directions (un bit par nœud) où le ballon vient sur le gardien à coup sûr (écart en largeur sous r0 moins la marge) : R162 n'y joue pas (R162, 1).</summary>
        public int SurLeGardien;
    }

    private static readonly double[] TableauVide = new double[Noeuds];

    /// <summary>La somme des poids d'une rangée de la grille (100 000) : le carré est <see cref="Unite"/>.</summary>
    private static readonly long SommeDesPoidsDUneRangee = Poids.Sum();

    /// <summary>Marge de calcul des réductions exactes de R165 (un millionième de mètre) : elle ne fait que garder un nœud de plus, jamais en écarter un.</summary>
    private const double MargeDuCadre = 1e-6;

    /// <summary>
    /// Mémoire des cosinus et sinus des 14 nœuds pour une dispersion donnée : les mêmes opérations, dans le même ordre,
    /// que le calcul direct (z × σ × E × degrés-en-radians ; l'écart d'élévation de R54 et R159), donc les mêmes nombres
    /// au bit près. Une dispersion ne dépend que du tireur, de la vitesse, du pied et de E : les 27 colonnes d'un choix de
    /// visée n'en ont que quelques-unes. Les tableaux rendus ne sont jamais modifiés (une entrée remplacée laisse les siens intacts).
    /// </summary>
    private sealed class Trigonometrie
    {
        private const int Places = 16;
        private readonly (double A, double B, double C, double[]? Cos, double[]? Sin)[] _gardes = new (double, double, double, double[]?, double[]?)[Places];
        private int _prochaine;

        public bool Chercher(double a, double b, double c, out double[] cos, out double[] sin)
        {
            foreach ((double ga, double gb, double gc, double[]? gcos, double[]? gsin) in _gardes)
                // Égalité des bits (et non des valeurs) : un zéro négatif n'est pas un zéro.
                if (gcos != null && BitConverter.DoubleToInt64Bits(ga) == BitConverter.DoubleToInt64Bits(a)
                    && BitConverter.DoubleToInt64Bits(gb) == BitConverter.DoubleToInt64Bits(b) && BitConverter.DoubleToInt64Bits(gc) == BitConverter.DoubleToInt64Bits(c))
                {
                    cos = gcos;
                    sin = gsin!;
                    return true;
                }
            cos = new double[Noeuds];
            sin = new double[Noeuds];
            _gardes[_prochaine] = (a, b, c, cos, sin);
            _prochaine = (_prochaine + 1) % Places;
            return false;
        }
    }

    private readonly Trigonometrie _trigAuSol = new(), _trigEnHauteur = new();

    private Colonne Preparer(Scene s, double viseY, double vitesse, bool avecLeContre = true)
    {
        var c = new Colonne { ViseY = viseY, Vitesse = vitesse, VersX = s.XDuBut - s.X0, VersY = viseY - s.Y0 };
        c.AuSol = Maths.Racine(c.VersX * c.VersX + c.VersY * c.VersY);
        // Point visé à la verticale du tireur, ou vitesse nulle : le tir n'a pas de direction (R54 le refuse) ; sa chance est nulle.
        c.Possible = c.AuSol > 0.0 && vitesse > 0.0;
        if (!c.Possible) return c;
        string pied = AvecPiedDuTir ? PiedDuTirDeLaScene(s, viseY) : PiedFort;
        c.Dispersion = DispersionDeLaScene(s, vitesse, pied);
        // Les cosinus et sinus des nœuds, relus en mémoire quand la même dispersion a déjà servi (mêmes nombres au bit près).
        if (!_trigAuSol.Chercher(c.Dispersion.SigmaH, c.Dispersion.E, 0.0, out double[] cosAuSol, out double[] sinAuSol))
            for (int i = 0; i < Noeuds; i++)
            {
                // Les mêmes opérations, dans le même ordre, que Trajectoire : z × σ × E × degrés-en-radians.
                double angle = Z[i] * c.Dispersion.SigmaH * c.Dispersion.E * DegresEnRadians;
                cosAuSol[i] = Maths.Cosinus(angle);
                sinAuSol[i] = Maths.Sinus(angle);
            }
        if (!_trigEnHauteur.Chercher(c.Dispersion.SigmaV, c.Dispersion.E, c.Dispersion.Montee, out c.CosEcart, out c.SinEcart))
            for (int i = 0; i < Noeuds; i++)
            {
                double ecart = EcartDElevation(c.Dispersion, Z[i]);
                c.CosEcart[i] = Maths.Cosinus(ecart);
                c.SinEcart[i] = Maths.Sinus(ecart);
            }
        for (int i = 0; i < Noeuds; i++)
        {
            (c.DirX[i], c.DirY[i]) = Direction(c.VersX, c.VersY, c.AuSol, cosAuSol[i], sinAuSol[i]);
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
                    int a = PartDArret(s.Gardien, s.X0, s.Y0, s.XDuBut, s.Sens, t, s.Estimee, true);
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
    /// Depuis le lot « valeur de la possession » : cette fonction ne juge un lieu que R165 éteinte. R165 allumée, la
    /// Décision appelle <see cref="MeilleureSomme"/> (les 81 candidats de R134, la fonction même du tir du porteur).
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
                        int a = PartDArret(s.Gardien, s.X0, s.Y0, s.XDuBut, s.Sens, t, s.Estimee, true);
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

    /// <summary>
    /// R165 (lot « valeur de la possession », le même tir partout) : la plus grande somme entière de R133 de ce tireur sur
    /// cette photo, sur LES CANDIDATS DE R134 (« tir.nombre_de_points » largeurs × 3 hauteurs × 3 vitesses), ceux que
    /// <see cref="ChoisirLaVisee"/> parcourt ; « pointImpose » donné (R134 éteinte) : le seul point de R42, à pleine
    /// vitesse, celui de <see cref="ViseeImposee"/>. La lecture de l'arrêt est celle du porteur (estimée avec R158).
    /// C'est exactement la fonction qui donne sa chance c au tir du porteur : avec « acquis » à 0 ou moins, le résultat
    /// est ChoisirLaVisee(...).Somme, au bit près (les sommes sont entières ; un test le compare sur trois photos).
    /// « acquis » : une valeur déjà acquise par celui qui appelle (il prendra le plus grand des deux), en probabilité.
    /// Réductions exactes : un candidat dont la somme SANS contre est strictement sous « acquis », ou ne dépasse pas la
    /// meilleure somme déjà trouvée, ne peut pas donner le plus grand : son contre n'est pas cherché, il compte pour 0 ;
    /// et l'addition d'un candidat s'arrête dès que ce qui reste à additionner ne peut plus l'amener au seuil.
    /// Le cache de ChoisirLaVisee n'est ni lu ni touché. « sautes » : le nombre de candidats écourtés (compteur de coût).
    /// </summary>
    public long MeilleureSomme(PhotoDeLInstant photo, JoueurVu tireur, double acquis, (double Y, double H)? pointImpose, out int sautes, bool sansReductions = false)
        => MeilleureSomme(photo, tireur, acquis, pointImpose, out sautes, out _, -1, sansReductions);

    /// <summary>
    /// La même somme, avec la réduction exacte C3 (reprise du 2026-12-21) : « enPremier », le rang d'un candidat à lire
    /// avant les autres (celui qui a gagné sur un lieu voisin ; −1 : aucun). La meilleure somme monte plus tôt, les autres
    /// candidats sont écourtés plus tôt ; la somme rendue, la plus grande, ne dépend pas de l'ordre. « gagnante » : le
    /// rang du candidat qui donne la somme rendue (−1 si aucun ne compte, ou avec un point imposé). Le rang d'un candidat :
    /// (rang de sa vitesse × 3 hauteurs + rang de sa hauteur) × « tir.nombre_de_points » + rang de sa largeur.
    /// </summary>
    public long MeilleureSomme(PhotoDeLInstant photo, JoueurVu tireur, double acquis, (double Y, double H)? pointImpose, out int sautes, out int gagnante, int enPremier, bool sansReductions = false)
    {
        sautes = 0;
        gagnante = -1;
        long unite = UniteDesSommes;
        if (sansReductions) acquis = 0.0;
        // Rien ne vaut plus que l'unité : au-dessus, aucun candidat ne peut compter (la marge du seuil entier, plus bas, est la même).
        if (acquis * (1.0 - 1e-12) > 1.0) { sautes = pointImpose != null ? 1 : NombreDePoints * NombreDeHauteurs * PartsDeVitesse.Count; return 0; }
        Scene s = Regarder(photo, tireur, sansContre: false, sansPression: false);
        // Le seuil entier : une somme strictement sous lui est strictement sous « acquis » (arrondi vers le bas : on ne saute jamais à tort).
        long seuil = acquis > 0.0 ? (long)(acquis * unite * (1.0 - 1e-12)) : 0;
        if (seuil < 0) seuil = 0;
        Span<long> gardes = stackalloc long[Noeuds * Noeuds];
        long meilleure = 0;
        if (pointImpose is (double y, double h))
        {
            Colonne c = Preparer(s, y, s.VitesseMax, avecLeContre: false);
            bool pretes = false;
            return SommeSiElleCompte(s, c, h, seuil, 0, gardes, ref pretes, ref sautes, sansReductions);
        }
        // L'ordre de ChoisirLaVisee (vitesses de la plus forte à la plus faible, hauteurs de la plus basse à la plus haute,
        // largeurs de la plus grande à la plus petite) : il ne change pas le plus grand, seulement ce qu'on peut sauter.
        int[] vitesses = OrdreDesVitesses();
        var colonnes = new Colonne[NombreDePoints];
        Span<bool> entreesPretes = stackalloc bool[NombreDePoints];
        int parVitesse = NombreDeHauteurs * NombreDePoints;
        // C3 : le candidat donné est lu le premier ; sa colonne, déjà préparée, resservira à son tour dans l'ordre.
        int ivPremier = -1, ihPremier = -1, iyPremier = -1;
        Colonne? colonneDuPremier = null;
        bool entreesDuPremier = false;
        if (!sansReductions && enPremier >= 0 && enPremier < PartsDeVitesse.Count * parVitesse)
        {
            ivPremier = enPremier / parVitesse;
            ihPremier = enPremier % parVitesse / NombreDePoints;
            iyPremier = enPremier % NombreDePoints;
            colonneDuPremier = Preparer(s, -s.Sens * LargeurVisee(iyPremier), PartsDeVitesse[ivPremier] * s.VitesseMax, avecLeContre: false);
            long somme = SommeSiElleCompte(s, colonneDuPremier, HauteurVisee(ihPremier), seuil, meilleure, gardes, ref entreesDuPremier, ref sautes, sansReductions);
            if (somme > meilleure) { meilleure = somme; gagnante = enPremier; }
        }
        foreach (int iv in vitesses)
        {
            double vitesse = PartsDeVitesse[iv] * s.VitesseMax;
            for (int iy = 0; iy < NombreDePoints; iy++) { colonnes[iy] = null!; entreesPretes[iy] = false; }
            if (iv == ivPremier) { colonnes[iyPremier] = colonneDuPremier!; entreesPretes[iyPremier] = entreesDuPremier; }
            for (int ih = 0; ih < NombreDeHauteurs; ih++)
                for (int iy = NombreDePoints - 1; iy >= 0; iy--)
                {
                    if (iv == ivPremier && ih == ihPremier && iy == iyPremier) continue;
                    colonnes[iy] ??= Preparer(s, -s.Sens * LargeurVisee(iy), vitesse, avecLeContre: false);
                    long somme = SommeSiElleCompte(s, colonnes[iy], HauteurVisee(ih), seuil, meilleure, gardes, ref entreesPretes[iy], ref sautes, sansReductions);
                    if (somme > meilleure) { meilleure = somme; gagnante = iv * parVitesse + ih * NombreDePoints + iy; }
                }
        }
        return meilleure;
    }

    // L'ordre des vitesses de R134, de la plus forte à la plus faible : calculé une fois (les parts ne changent pas).
    private int[]? _ordreDesVitesses;
    private int[] OrdreDesVitesses() =>
        _ordreDesVitesses ??= Enumerable.Range(0, PartsDeVitesse.Count).OrderByDescending(i => PartsDeVitesse[i]).ThenBy(i => i).ToArray();

    // Les nœuds de la grille du plus lourd au plus léger (poids w_i × w_k), calculés une fois : l'addition d'un candidat
    // peut ainsi s'arrêter au plus tôt quand il ne peut plus atteindre le seuil (R165, réduction exacte).
    private static readonly (int I, int K)[] NoeudsParPoids = Enumerable.Range(0, Noeuds * Noeuds)
        .Select(n => (I: n % Noeuds, K: n / Noeuds))
        .OrderByDescending(n => Poids[n.I] * Poids[n.K]).ThenBy(n => n.K).ThenBy(n => n.I).ToArray();

    // Le poids w_i × w_k de chaque nœud, dans l'ordre de NoeudsParPoids (lu sans repasser par la liste des poids).
    private static readonly long[] PoidsDesNoeudsParPoids = NoeudsParPoids.Select(n => Poids[n.I] * Poids[n.K]).ToArray();
    private static readonly long[] PoidsEnTableau = Poids.ToArray();

    /// <summary>
    /// R165 : la somme d'un candidat (R133, 2 à 4, les mêmes tests nœud par nœud que <see cref="Sommer"/>), ou 0 s'il ne
    /// peut pas dépasser « meilleure » ni atteindre « seuil » (sommes entières). D'abord sans le contre ; le contre n'est
    /// cherché que si la somme sans contre peut compter. « gardes » : par nœud, ce qu'il compte s'il n'est pas contré.
    /// </summary>
    private long SommeSiElleCompte(Scene s, Colonne c, double viseH, long seuil, long meilleure, Span<long> gardes, ref bool entreesPretes, ref int sautes, bool sansReductions)
    {
        // Ce qu'il faut atteindre pour compter : au moins le seuil, et strictement plus que la meilleure somme.
        // Sans réductions (preuve par les tests) : rien n'arrête l'addition, aucun nœud n'est écarté d'avance.
        long aAtteindre = sansReductions ? long.MinValue : seuil > meilleure + 1 ? seuil : meilleure + 1;
        long somme = SommeAuMoins(s, c, viseH, aAtteindre, gardes, ref entreesPretes, out bool ecourtee, sansReductions);
        if (ecourtee) sautes++;
        return somme;
    }

    /// <summary>
    /// Le cœur de <see cref="SommeSiElleCompte"/> : la somme d'un point visé (R133, 2 à 4), ou 0 avec « ecourtee » vrai dès
    /// qu'il est sûr qu'elle resterait strictement sous « aAtteindre » (sommes entières). R187 (lot 12) s'en sert pour
    /// chacun des trois points d'une zone, avec ce qui manque encore à la zone pour compter.
    /// </summary>
    private long SommeAuMoins(Scene s, Colonne c, double viseH, long aAtteindre, Span<long> gardes, ref bool entreesPretes, out bool ecourtee, bool sansReductions)
    {
        ecourtee = false;
        if (!c.Possible) return 0;
        double enLigne = Maths.Racine(c.AuSol * c.AuSol + viseH * viseH);
        bool partiel = ArretPartiel;
        long plein = partiel ? ArretCertain : 1;
        // Ce que le candidat peut encore valoir : tous les nœuds non encore lus comptés pleins.
        long possible = UniteDesSommes;
        long sansContre = 0;
        Span<double> cosElevation = stackalloc double[Noeuds], sinElevation = stackalloc double[Noeuds];
        bool monteToujours = true;
        for (int k = 0; k < Noeuds; k++)
        {
            (cosElevation[k], sinElevation[k]) = Elevation(c.AuSol, viseH, enLigne, c.CosEcart[k], c.SinEcart[k]);
            if (!(cosElevation[k] > 0.0)) monteToujours = false;
        }
        // Réduction exacte (d) : des nœuds écartés d'avance, par rangée entière, sans calculer leur vol.
        // - Une direction au sol qui ne va pas vers la ligne de but, ou qui la coupe à plus de 3,66 m (plus la marge) :
        //   aucune élévation ne la cadre (le point franchi en largeur ne dépend de l'élévation que par l'arrondi).
        // - Une élévation qui passe au-dessus de la barre (plus la marge) même par le plus court chemin au sol : aucune
        //   des directions restantes ne la cadre (la hauteur franchie croît avec le chemin).
        // Valable quand toutes les élévations ont un cosinus positif (toujours, sauf dispersion démesurée).
        int horsCadre = 0, tropHaut = 0;
        if (!sansReductions && monteToujours)
        {
            if (!c.HorsCadrePret) LireLesDirectionsHorsCadre(s, c);
            horsCadre = c.HorsCadre;
            long poidsDesAutres = SommeDesPoidsDUneRangee - c.PoidsHorsCadre;
            possible -= c.PoidsHorsCadre * SommeDesPoidsDUneRangee * plein;
            if (poidsDesAutres > 0)
                for (int k = 0; k < Noeuds; k++)
                    if (sinElevation[k] > 0.0 && sinElevation[k] / cosElevation[k] * c.PlusCourtCheminAuSol > HauteurDuBut + MargeDuCadre)
                    {
                        tropHaut |= 1 << k;
                        possible -= PoidsEnTableau[k] * poidsDesAutres * plein;
                    }
            if (possible < aAtteindre) { ecourtee = true; return 0; }
        }
        // Réduction exacte (e) : le disque du gardien. Avec la lecture estimée de R158, un nœud dont le ballon traverse
        // le plan du gardien à moins que ce que couvre le gardien le plus lent, parti du mauvais côté, dans le temps le
        // plus court de ce candidat (la couverture croît avec le temps) est arrêté à coup sûr (a = 100 000) : il compte
        // pour 0 sans calculer son vol. L'écart en largeur ne dépend que de la direction au sol ; l'écart en hauteur
        // est borné, pour chaque élévation, par le plus court et le plus long chemin au sol jusqu'au plan.
        bool disque = false;
        double rayon2 = 0.0, rayonSurLui2 = 0.0;
        Span<double> ecartEnHauteur2 = stackalloc double[Noeuds];
        // R196, 5 (lot 13) : cette réduction suppose un gardien prêt, à sa place de la photo ; un gardien qui court en largeur
        // (x > 0) dérive et peut devoir freiner : elle est coupée, chaque nœud est alors calculé.
        if (!sansReductions && monteToujours && partiel && s.Estimee && s.Gardien is GardienAuTir g && !(g.ExcesDeVitesse > 0.0)
            && s.Sens * (s.XDuBut - s.X0) > g.Avancee && c.PoidsHorsCadre < SommeDesPoidsDUneRangee
            && g.PorteeDePlongeon >= g.PorteeSansBouger && PlongeonLent > 0.0 && VitesseLaterale >= 0.0)
        {
            double cosMax = 0.0;
            for (int k = 0; k < Noeuds; k++)
                if (cosElevation[k] > cosMax) cosMax = cosElevation[k];
            // Le temps le plus court jusqu'au plan, pris un rien plus court encore (l'arrondi ne peut pas le dépasser).
            double tempsMin = c.PlusCourtCheminAuPlan / (c.Vitesse * cosMax) * (1.0 - 1e-12);
            double r0 = g.PorteeSansBouger, rp = g.PorteeDePlongeon, duree0 = (rp - r0) / PlongeonLent;
            // Ballon qui vient sur lui (R162, 1) : R135 tel quel. Ailleurs, ou dans le doute : la plus petite des trois couvertures.
            double surLui = CouvertureApres(tempsMin - ReactionLente, r0, rp, PlongeonLent, duree0);
            double couvert = surLui;
            // R186 allumée : R162 ne joue plus, la réduction ne lit que la couverture « sur lui » (R186, 5).
            if (GardienQuiDevine)
            {
                double bon = CouvertureApres(tempsMin + DepartAnticipe, r0, rp, PlongeonLent, duree0);
                double mauvais = CouvertureApres(tempsMin - ReactionLente - DepartAnticipe, r0, rp, PlongeonLent, duree0);
                if (bon < couvert) couvert = bon;
                if (mauvais < couvert) couvert = mauvais;
            }
            double rayon = couvert - MargeDuCadre, rayonSurLui = surLui - MargeDuCadre;
            if (rayon > 0.0)
            {
                disque = true;
                rayon2 = rayon * rayon;
                rayonSurLui2 = rayonSurLui * rayonSurLui;
                for (int k = 0; k < Noeuds; k++)
                {
                    double bas = 0.0, haut = 0.0;
                    if (sinElevation[k] > 0.0)
                    {
                        double pente = sinElevation[k] / cosElevation[k];
                        bas = pente * c.PlusCourtCheminAuPlan;
                        haut = pente * c.PlusLongCheminAuPlan;
                    }
                    double e1 = Maths.Absolu(bas - g.HauteurDuCentre), e2 = Maths.Absolu(haut - g.HauteurDuCentre);
                    double e = e1 > e2 ? e1 : e2;
                    ecartEnHauteur2[k] = e * e;
                }
            }
        }
        for (int n = 0; n < NoeudsParPoids.Length; n++)
        {
            (int i, int k) = NoeudsParPoids[n];
            if ((horsCadre >> i & 1) != 0 || (tropHaut >> k & 1) != 0) { gardes[k * Noeuds + i] = 0; continue; }
            long poids = PoidsDesNoeudsParPoids[n];
            if (disque && c.EcartAuGardien2[i] + ecartEnHauteur2[k] <= ((c.SurLeGardien >> i & 1) != 0 ? rayonSurLui2 : rayon2))
            {
                gardes[k * Noeuds + i] = 0;
                possible -= poids * plein;
                if (possible < aAtteindre) { ecourtee = true; return 0; }
                continue;
            }
            long garde = 0;
            TrajectoireDeTir t = Vol(s.Y0, c.VersX, s.Sens, c.Vitesse, c.DirX[i], c.DirY[i], cosElevation[k], sinElevation[k]);
            if (Cadre(t))
            {
                if (partiel)
                {
                    int a = PartDArret(s.Gardien, s.X0, s.Y0, s.XDuBut, s.Sens, t, s.Estimee, true);
                    if (a < ArretCertain) garde = poids * (ArretCertain - a);
                }
                else if (!Arrete(s.Gardien, s.X0, s.Y0, s.XDuBut, s.Sens, t)) garde = poids;
            }
            gardes[k * Noeuds + i] = garde;
            sansContre += garde;
            possible -= poids * plein - garde;
            if (possible < aAtteindre) { ecourtee = true; return 0; }
        }
        if (sansContre == 0 || s.Contreurs.Count == 0) return sansContre;
        if (!entreesPretes)
        {
            for (int i = 0; i < Noeuds; i++) c.Entree[i] = EntreeDuContre(s, c, i);
            entreesPretes = true;
        }
        long somme = 0;
        for (int k = 0; k < Noeuds; k++)
            for (int i = 0; i < Noeuds; i++)
            {
                long garde = gardes[k * Noeuds + i];
                if (garde != 0 && !EstContre(c.Entree[i], cosElevation[k], sinElevation[k])) somme += garde;
            }
        return somme;
    }

    /// <summary>
    /// R165, réduction exacte (d) : les directions au sol d'une colonne qu'aucune élévation ne cadre. Le point franchi en
    /// largeur vaut y0 + (dirY / dirX) × versX, à l'arrondi près (de l'ordre de 10⁻¹⁵ en relatif, quelle que soit
    /// l'élévation) : au-delà de 3,66 m plus un millionième, le test « cadré » de R56 est faux à coup sûr.
    /// </summary>
    private static void LireLesDirectionsHorsCadre(Scene s, Colonne c)
    {
        int hors = 0;
        long poids = 0;
        double plusCourt = double.PositiveInfinity, plusCourtAuPlan = double.PositiveInfinity, plusLongAuPlan = 0.0;
        // Le plan du gardien, s'il y en a un devant le tireur (R135, 1) : pour la réduction (e).
        bool plan = s.Gardien != null && s.Sens * (s.XDuBut - s.X0) > s.Gardien.Avancee;
        for (int i = 0; i < Noeuds; i++)
        {
            bool dehors = !(s.Sens * c.DirX[i] > 0.0);
            double chemin = 0.0;
            if (!dehors)
            {
                chemin = c.VersX / c.DirX[i];
                dehors = !(Maths.Absolu(s.Y0 + c.DirY[i] * chemin) <= DemiLargeurDuBut + MargeDuCadre);
            }
            if (dehors) { hors |= 1 << i; poids += Poids[i]; continue; }
            if (chemin < plusCourt) plusCourt = chemin;
            if (!plan) continue;
            double auPlan = (s.Gardien!.PlanX - s.X0) / c.DirX[i];
            double ecart = s.Y0 + c.DirY[i] * auPlan - s.Gardien.Y;
            c.EcartAuGardien2[i] = ecart * ecart;
            if (Maths.Absolu(ecart) <= s.Gardien.PorteeSansBouger - MargeDuCadre) c.SurLeGardien |= 1 << i;
            if (auPlan < plusCourtAuPlan) plusCourtAuPlan = auPlan;
            if (auPlan > plusLongAuPlan) plusLongAuPlan = auPlan;
        }
        c.HorsCadre = hors;
        c.PoidsHorsCadre = poids;
        c.PlusCourtCheminAuSol = plusCourt;
        c.PlusCourtCheminAuPlan = plusCourtAuPlan;
        c.PlusLongCheminAuPlan = plusLongAuPlan;
        c.HorsCadrePret = true;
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

    // ------------------------------------------------------------------ R187 (lot 12) : le tireur vise un tiers du but

    /// <summary>
    /// R187 : le but partagé en tiers (des données des Lois du jeu, pas des réglages) : trois colonnes de 2,44 m, trois
    /// bandes de 0,813 m ; dans une colonne, trois largeurs ; neuf largeurs en tout, une hauteur par bande.
    /// </summary>
    public const int ColonnesDeZone = 3, BandesDeZone = 3, PointsParZone = 3, LargeursDeZone = ColonnesDeZone * PointsParZone;

    /// <summary>R187, 2 : la largeur de rang k (0 à 8), dans le repère de l'équipe du tireur (v, vers sa droite) : (7,32 / 9) × (k − 4), écrite ainsi pour une symétrie exacte. La colonne c contient k = 3c, 3c + 1, 3c + 2.</summary>
    public static double LargeurDeZone(int k) => 2.0 * DemiLargeurDuBut / LargeursDeZone * (k - LargeursDeZone / 2);

    /// <summary>R187, 2 : la hauteur visée d'une bande (0 : basse), le milieu de son tiers : 0,407 ; 1,220 ; 2,033.</summary>
    public static double HauteurDeZone(int bande) => HauteurDuBut * (2 * bande + 1) / (2 * BandesDeZone);

    /// <summary>R187, 3 : ce à quoi la somme d'une zone se rapporte : c = somme / (3 × <see cref="UniteDesSommes"/>), la moyenne des chances de ses trois points.</summary>
    public long UniteDesZones => PointsParZone * UniteDesSommes;

    /// <summary>
    /// R187 : la zone choisie et la vitesse, avec la somme entière de ses trois points (sur <see cref="UniteDesZones"/>) et
    /// la plus grande somme sans contre des zones (le p0 de R113). « ViseH » : la hauteur de la bande ; ViseY(n) : la
    /// largeur du point n (0 à 2, par v croissant dans le repère du tireur), dans le repère du terrain.
    /// </summary>
    public readonly record struct ZoneDuTir(int Colonne, int Bande, int RangDeLaVitesse, double Vitesse, double ViseH, int Sens, long Somme, long SommeSansContre)
    {
        public double ViseY(int point) => -Sens * LargeurDeZone(PointsParZone * Colonne + point);
    }

    private PhotoDeLInstant? _photoDeLaZone;
    private (string Equipe, int Numero, bool SansPression) _cleDeLaZone;
    private ZoneDuTir _zone;

    /// <summary>
    /// R187, 1 à 3 : parmi 3 colonnes × 3 bandes × 3 vitesses (celles de R134), la zone de plus grande somme S = S₀ + S₁ +
    /// S₂ (les sommes de R133 de ses trois points, <see cref="Sommer"/>, la fonction même de R134). À égalité : la vitesse
    /// la plus forte, la bande la plus basse, la colonne de plus grand v (ordre fixe, aucun tirage). Une vitesse ou un
    /// point sans direction compte 0. Les 81 trajectoires de référence sont celles d'aujourd'hui, à d'autres points.
    /// La même photo et le même tireur redonnent la même réponse sans recalcul (comme <see cref="ChoisirLaVisee"/>).
    /// </summary>
    public ZoneDuTir ChoisirLaZone(PhotoDeLInstant photo, JoueurVu tireur, bool sansPression = false)
    {
        var cle = (tireur.Equipe, tireur.Numero, sansPression);
        if (ReferenceEquals(photo, _photoDeLaZone) && cle == _cleDeLaZone) return _zone;
        Scene s = Regarder(photo, tireur, sansContre: false, sansPression);
        bool trouve = false;
        long meilleure = 0, meilleureSansContre = 0;
        int rangV = 0, rangB = 0, rangC = 0;
        foreach (int iv in OrdreDesVitesses())
        {
            double vitesse = PartsDeVitesse[iv] * s.VitesseMax;
            var colonnes = new Colonne[LargeursDeZone];
            for (int bande = 0; bande < BandesDeZone; bande++)
                for (int c = ColonnesDeZone - 1; c >= 0; c--)
                {
                    long somme = 0, sansContre = 0;
                    for (int n = 0; n < PointsParZone; n++)
                    {
                        int k = PointsParZone * c + n;
                        colonnes[k] ??= Preparer(s, -s.Sens * LargeurDeZone(k), vitesse);
                        (long a, long b) = Sommer(s, colonnes[k], HauteurDeZone(bande));
                        somme += a;
                        sansContre += b;
                    }
                    if (sansContre > meilleureSansContre) meilleureSansContre = sansContre;
                    if (trouve && somme <= meilleure) continue;
                    trouve = true;
                    meilleure = somme;
                    rangV = iv; rangB = bande; rangC = c;
                }
        }
        _photoDeLaZone = photo;
        _cleDeLaZone = cle;
        _zone = new ZoneDuTir(rangC, rangB, rangV, PartsDeVitesse[rangV] * s.VitesseMax, HauteurDeZone(rangB), s.Sens, meilleure, meilleureSansContre);
        return _zone;
    }

    /// <summary>
    /// R187, 6 (avec R165, le même tir partout) : la plus grande somme de zone de ce tireur sur cette photo, celle que
    /// <see cref="ChoisirLaZone"/> rend (avec « acquis » à 0 ou moins : la même, au bit près ; un test les compare), sur
    /// <see cref="UniteDesZones"/>. Les réductions exactes de <see cref="MeilleureSomme"/> s'appliquent point par point : la
    /// somme des trois points se compare à 3 × le seuil ; un point est écourté dès que la zone, ses points restants
    /// comptés pleins, ne peut plus atteindre ce qu'il faut. « gagnante » et « enPremier » : le rang d'une zone,
    /// (rang de sa vitesse × 3 bandes + sa bande) × 3 colonnes + sa colonne. « sautes » : les zones écourtées.
    /// </summary>
    public long MeilleureSommeDesZones(PhotoDeLInstant photo, JoueurVu tireur, double acquis, out int sautes, out int gagnante, int enPremier, bool sansReductions = false)
    {
        sautes = 0;
        gagnante = -1;
        long unite = UniteDesZones;
        int zonesParVitesse = BandesDeZone * ColonnesDeZone, zones = PartsDeVitesse.Count * zonesParVitesse;
        if (sansReductions) acquis = 0.0;
        if (acquis * (1.0 - 1e-12) > 1.0) { sautes = zones; return 0; }
        Scene s = Regarder(photo, tireur, sansContre: false, sansPression: false);
        // Le seuil entier, sur l'unité des zones : une somme strictement sous lui est strictement sous « acquis ».
        long seuil = acquis > 0.0 ? (long)(acquis * unite * (1.0 - 1e-12)) : 0;
        if (seuil < 0) seuil = 0;
        Span<long> gardes = stackalloc long[Noeuds * Noeuds];
        var colonnes = new Colonne?[PartsDeVitesse.Count * LargeursDeZone];
        Span<bool> entreesPretes = stackalloc bool[PartsDeVitesse.Count * LargeursDeZone];
        long meilleure = 0;
        int premier = !sansReductions && enPremier >= 0 && enPremier < zones ? enPremier : -1;
        if (premier >= 0)
        {
            long somme = SommeDeLaZone(s, colonnes, entreesPretes, premier, seuil, meilleure, gardes, ref sautes, sansReductions);
            if (somme > meilleure) { meilleure = somme; gagnante = premier; }
        }
        // L'ordre de ChoisirLaZone : il ne change pas le plus grand, seulement ce qu'on peut sauter.
        foreach (int iv in OrdreDesVitesses())
            for (int bande = 0; bande < BandesDeZone; bande++)
                for (int c = ColonnesDeZone - 1; c >= 0; c--)
                {
                    int zone = (iv * BandesDeZone + bande) * ColonnesDeZone + c;
                    if (zone == premier) continue;
                    long somme = SommeDeLaZone(s, colonnes, entreesPretes, zone, seuil, meilleure, gardes, ref sautes, sansReductions);
                    if (somme > meilleure) { meilleure = somme; gagnante = zone; }
                }
        return meilleure;
    }

    /// <summary>
    /// R187 : la somme des trois points d'une zone, ou 0 dès qu'elle ne peut plus ni dépasser « meilleure » ni atteindre
    /// « seuil » (les points non encore lus comptés pleins : <see cref="UniteDesSommes"/> chacun). Les colonnes préparées
    /// et leurs entrées de contre sont gardées d'une bande à l'autre (rang : vitesse × 9 + largeur).
    /// </summary>
    private long SommeDeLaZone(Scene s, Colonne?[] colonnes, Span<bool> entreesPretes, int zone, long seuil, long meilleure, Span<long> gardes, ref int sautes, bool sansReductions)
    {
        int c = zone % ColonnesDeZone, bande = zone / ColonnesDeZone % BandesDeZone, iv = zone / (ColonnesDeZone * BandesDeZone);
        double vitesse = PartsDeVitesse[iv] * s.VitesseMax, hauteur = HauteurDeZone(bande);
        long ilFaut = seuil > meilleure + 1 ? seuil : meilleure + 1;
        long plein = UniteDesSommes, somme = 0;
        for (int n = PointsParZone - 1; n >= 0; n--)
        {
            int k = PointsParZone * c + n, rang = iv * LargeursDeZone + k;
            Colonne colonne = colonnes[rang] ??= Preparer(s, -s.Sens * LargeurDeZone(k), vitesse, avecLeContre: false);
            // Il reste n points après celui-ci : il lui faut au moins ce qui manque à la zone une fois ceux-là comptés pleins.
            long aAtteindre = sansReductions ? long.MinValue : ilFaut - somme - n * plein;
            long duPoint = SommeAuMoins(s, colonne, hauteur, aAtteindre, gardes, ref entreesPretes[rang], out bool ecourtee, sansReductions);
            if (ecourtee) { sautes++; return 0; }
            somme += duPoint;
        }
        return somme;
    }

    /// <summary>
    /// R186, compteur (a) du lot 12 : vrai si, pour ce tir, le ballon traverse le plan du gardien avant la fin de sa
    /// réaction (t_g ≤ t_r) : il n'arrête alors que ce qui touche son corps (C = r0). Faux sans gardien, sans R135, ou
    /// tireur dans son plan ou derrière.
    /// </summary>
    public bool SansTempsDeReagir(GardienAuTir? g, double x0, double y0, double xDuBut, int sens, in TrajectoireDeTir t) =>
        AvecArretDuGardien && g != null && t.Coupe && AuPlanDuGardien(g, x0, y0, xDuBut, sens, t, out double tempsAuPlan, out _, out _)
        && tempsAuPlan <= g.Reaction;

    /// <summary>
    /// TESTS SEULEMENT : R133 sans aucune réduction de coût, nœud par nœud, chaque trajectoire calculée d'un bloc et le
    /// contre cherché sur tous les joueurs de champ. Un test prouve qu'elle rend la même somme que <see cref="SommeDeLaChance"/>.
    /// </summary>
    public long SommeDeReference(PhotoDeLInstant photo, JoueurVu tireur, double viseY, double viseH, double vitesse, bool? estimee = null)
    {
        int sens = photo.SensDe(tireur.Equipe);
        double xDuBut = sens * photo.Longueur / 2.0;
        string pied = AvecPiedDuTir ? PiedDuTir(photo, tireur, viseY) : PiedFort;
        DispersionDuTir d = Dispersion(tireur, vitesse, pied, FacteurDErreur(photo, tireur, "tir"), DistanceAuCentreDuBut(tireur.X, tireur.Y, xDuBut));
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
                    somme += Poids[i] * Poids[k] * (ArretCertain - PartDArret(g, tireur.X, tireur.Y, xDuBut, sens, t, estimee ?? AvecPorteeEstimee, true));
                    continue;
                }
                if (Arrete(g, tireur.X, tireur.Y, xDuBut, sens, t)) continue;
                somme += Poids[i] * Poids[k];
            }
        return somme;
    }
}
