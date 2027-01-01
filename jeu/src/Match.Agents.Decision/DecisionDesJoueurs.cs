using Jeu.Match.Agents.Etat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// Une équipe, telle que la Décision la reçoit : son nom (« A » ou « B ») et les réglages de sa tactique.
/// Son sens d'attaque n'est pas ici : il change à la mi-temps, et se lit à chaque pas dans la photo
/// (<see cref="PhotoDeLInstant.SensDe"/> ; plan technique, tâche 1.4c1, point 2).
/// </summary>
public sealed record EquipeDeDecision(string Nom, Valeur ReglagesTactiques);

/// <summary>
/// Un joueur « posté en P » par une situation de test (« Conventions communes ») : sa position de photo
/// (le résultat de R21) est remplacée par le point P, donné ici dans le repère du terrain. Toutes les
/// autres règles s'appliquent à lui.
/// </summary>
public sealed record PosteImpose(string Equipe, int Numero, double X, double Y);

/// <summary>
/// La ligne défensive qu'une situation de test impose à une équipe (clé « lignes_defensives », retouche de l'axe du
/// 2026-12-14) : les emplacements de ses membres, à la place de ceux que la tactique donnerait (R22), et celui de son
/// meneur (R77). Sans membre : l'équipe n'a pas de ligne défensive dans cette situation. Jamais dans un match.
/// </summary>
public sealed record LigneImposee(string Equipe, IReadOnlyList<int> Emplacements, int? EmplacementDuMeneur);

/// <summary>R18 : la phase annoncée d'une équipe en possession (« relance » ou « attaque_placee ») ; l'autre équipe est en bloc défensif.</summary>
public sealed record AnnonceDePhase(string Equipe, string Phase);

/// <summary>
/// R75, R76 (plan technique, détail de 2.2a, point 6) : ce que la Décision annonce pour la désignation du
/// défenseur d'une équipe SANS ballon. « Equipe » : l'équipe qui défend. « Designation » : la nouvelle
/// désignation, en numéros (la Décision ne connaît que la photo), ou rien pour « plus de désignation ».
/// La Décision calcule, la boucle écrit dans l'état ; c'est là qu'une annonce incohérente est refusée.
/// </summary>
public sealed record AnnonceDeDesignation(string Equipe, DesignationVue? Designation);

/// <summary>R22, R90 : les numéros de la ligne défensive, son meneur et les numéros de la ligne du milieu d'une équipe.</summary>
public sealed record LignesDUneEquipe(IReadOnlyList<int> Defensive, int? Meneur, IReadOnlyList<int> Milieu);

/// <summary>
/// LA DÉCISION DES JOUEURS, tâche 1.3 : le placement sans ballon (spécification, sections D et E).
/// À chaque pas, pour chaque joueur : où il veut aller, à quelle allure, pour quel motif. Rien d'autre
/// encore : la décision du porteur, la course au ballon et la cible du gardien provisoire arrivent avec
/// les tâches 1.4a à 1.4c. Un joueur que cette version ne sait pas faire décider reste où il est.
///
/// Elle ne lit que la photo de l'instant, ne change rien à l'état, ne tire aucun hasard (le placement
/// n'en a pas) et n'écrit aucun événement : elle ANNONCE la phase, et la boucle l'écrit dans le journal.
///
/// Quel réglage tactique change quel comportement (un test par ligne, tests/Match.Agents.Decision) :
/// - les quarante photos → la position visée selon la zone du ballon et la possession (R21, S04) ;
/// - consigne « bloc.hauteur » → la hauteur de tout le bloc sans ballon (R23, S05) ;
/// - consigne « bloc.hauteur_ligne » → la hauteur de la seule ligne défensive (R23, S05) ;
/// - consigne « bloc.compacite » → la longueur du bloc sans ballon (R24, S06) ;
/// - consigne « progression.largeur » → l'écartement en attaque placée (R25, S07) ;
/// - curseur « rayon_liberte » (rôles relance et attaque placée) → la distance dont un partenaire
///   s'écarte pour ouvrir une ligne de passe (R27, S09) ;
/// - curseur « rigueur_replacement » (rôle défense) → l'allure du retour à sa position (R28, S10) ;
/// - curseur « serrage_marquage » (rôle défense) → la part du chemin vers l'adversaire marqué (R78, S37 ;
///   voir LaLigneLeMarquageLaCouverture.cs, avec l'alignement R77 et la couverture R79) ;
/// - curseur « agressivite_duel » (rôle défense) et consigne « bloc.agressivite_tacles » → le seuil du tacle (R80, S32) ;
///   curseur « dribble » (rôles relance et attaque placée) → le bonus de l'option dribble (R47, S33) : voir TaclerEtDribbler.cs.
/// Lot 12 (2026-12-22, règles éteintes par défaut ; code dans Lot12.cs), un curseur par règle, lu seulement règle allumée :
/// - curseur « soutien » (rôles relance et attaque placée) → la distance à partir de laquelle un joueur court à l'allure 1
///   vers sa place quand elle est devant lui (R188, S135) ;
/// - curseur « entree_surface » (rôle attaque placée) → la course la plus longue d'un joueur de la deuxième ligne vers la
///   surface, de 0 au cran 1 à « appel.course_max » au cran 5 (R189, S136) ;
/// - curseur « entre_les_lignes » (rôle attaque placée) → la même distance, vers un point entre la défense et le milieu
///   adverses (R190, S137) ;
/// - curseur « decrochage_profondeur » (rôles relance et attaque placée) → la place de photo 8 m plus bas (cran 1) à 8 m
///   plus haut (cran 5) (R191, S138) ;
/// - curseur « interieur_largeur » (rôles relance et attaque placée) → la place de photo 8 m vers l'axe (cran 1) à 8 m
///   vers la touche (cran 5) (R192, S138).
/// </summary>
public sealed partial class DecisionDesJoueurs : IDecision
{
    public const string PhaseRelance = "relance", PhaseAttaquePlacee = "attaque_placee", PhaseArretee = "phase_arretee";

    /// <summary>Le terrain pour lequel les photos d'une tactique sont écrites (spécification, « Le terrain » : données fixes, pas des valeurs de réglage).</summary>
    public const double LongueurDesPhotos = 105.0, LargeurDesPhotos = 68.0;

    /// <summary>Les curseurs de rôle et les consignes lus (R88) : ceux du placement (tâche 1.3), puis ceux de la décision du porteur (tâche 1.4c1), puis celui du défenseur désigné (tâche 2.2a2), puis celui du marquage (tâche 2.2b), puis ceux du tacle et du dribble (tâche 2.3c : agressivite_duel, bloc.agressivite_tacles, dribble) ; les photos sont lues aussi, sauf la position du gardien. Les cinq curseurs du lot 12 (soutien, entree_surface, entre_les_lignes, decrochage_profondeur, interieur_largeur) ne sont PAS dans cette liste : ils ne sont lus que règle allumée, et c'est <see cref="Jeu.Match.Agents.Etat.InterrupteursDuLot12.CurseursLus"/> qui les dit, avec les rôles où chacun est lu (le moteur les retire alors des « non lus » de l'en-tête).</summary>
    public static readonly IReadOnlyList<string> CurseursLus = new[] { "rayon_liberte", "rigueur_replacement", "risque_passe", "longueur_passe", "tir", "centre", "conduite", CurseurEffortPressing, CurseurSerrageMarquage, CurseurAgressiviteDuel, CurseurDribble };
    public static readonly IReadOnlyList<string> ConsignesLues = new[] { "progression.largeur", "bloc.hauteur", "bloc.hauteur_ligne", "bloc.compacite", "relance.type", "dernier_tiers.tirs_de_loin", ConsigneAgressiviteTacles };

    private const string MotifPlacement = "placement", MotifDemarquage = "demarquage", MotifGardien = "gardien";

    private sealed class Equipe
    {
        public required string Nom { get; init; }
        public required TactiqueDeLEquipe Tactique { get; init; }
        public required IReadOnlyList<int> LigneDefensive { get; init; }
        public required IReadOnlyList<int> LigneDuMilieu { get; init; }
        /// <summary>Vrai si une situation impose la ligne défensive ; « MeneurImpose » est alors l'emplacement de son meneur (rien : pas de ligne).</summary>
        public bool LigneImposee { get; init; }
        public int? MeneurImpose { get; init; }
    }

    /// <summary>
    /// Ce qu'un joueur veut à ce pas : la cible dans le repère du terrain, l'allure, le motif ; avec le motif « ombre »
    /// (R116), le numéro de l'adversaire dont il ferme la ligne ; pour le garde de R220 (motif « marquage »), le numéro de
    /// l'attaquant qu'il garde (lot 20 : la Physique le lit pour R221).
    /// </summary>
    private readonly record struct Cible(double X, double Y, double Allure, string Motif, int? Ferme = null, int? Garde = null);

    private readonly ReglagesDuPlacement _r;
    private readonly ReglagesDuPorteur _p;
    private readonly ReglagesDeLaDefense _d;
    private readonly ReglagesDeLAxe _axe;
    private readonly ReglagesDeLaLigne _ligne;
    private readonly ReglagesDeLaLecture _lecture;
    private readonly ReglagesDesDuels _duels;
    // Chantier 2 (R131 à R139) : le modèle du tir, le même calcul que celui de la Physique (pression, E, dispersion, trajectoire, arrêt).
    private readonly ModeleDuTir _modeleDuTir;
    private readonly InterrupteursDuTirEtDuGardien _tirEtGardien = InterrupteursDuTirEtDuGardien.Eteints;

    /// <summary>Le modèle du tir de la Décision (R133, R134), pour les tests : la chance d'un tir, la visée choisie.</summary>
    public ModeleDuTir ModeleDuTir => _modeleDuTir;

    /// <summary>
    /// Chantier 2 : les neuf interrupteurs de R131 à R139 (hors du fichier de réglages ; le moteur les règle). Tous éteints
    /// dans le jeu. La Décision lit elle-même R133 (la chance du tir), R134 (la visée), R136, R137 et R138 (le gardien) ;
    /// les quatre autres règlent son modèle du tir.
    /// </summary>
    public InterrupteursDuTirEtDuGardien TirEtGardien
    {
        get => _tirEtGardien;
        init
        {
            _tirEtGardien = value;
            value.Regler(_modeleDuTir);
        }
    }

    /// <summary>
    /// Tests seulement (tâche 2.2f, test de non-régression [10]) : vrai, f de R37 se lit à l'ancienne, en mètres
    /// (« passe.couloir_ouvert »), au lieu de se lire au temps. La spécification veut un moyen hors du fichier de
    /// réglages. Le jeu ne le change jamais ; seul le moteur le règle, à la demande d'un test (MoteurAgents.LigneDePasseALAncienne).
    /// </summary>
    public bool LigneLueALAncienne { get; init; }

    /// <summary>
    /// Tests seulement (correction du 2026-12-15 de 2.2f et R104, test de sens (a)) : vrai, le passeur lit la ligne comme
    /// avant le 15 (jusqu'au point visé D, aux seules fins de pas, avec la clause « à l'arrivée, le receveur », sans terme
    /// de réception) et R104 lit le retard à la coupe aux seuls Q_k, « dans ses jambes » sur [ballon, D], sans la condition
    /// « C existe » : c'est le moteur d'avant la correction, à l'empreinte près. Hors du fichier de réglages : la
    /// correction n'a pas de valeur qui l'éteigne. Le jeu ne le change jamais (MoteurAgents.LectureDuPasseurJusquaD).
    /// </summary>
    public bool LectureDuPasseurJusquaD { get; init; }
    private readonly double _longueur, _largeur;
    private readonly Equipe[] _equipes;
    private readonly IReadOnlyList<PosteImpose> _postes;
    private readonly List<(string Equipe, int Numero)> _sansDecision;
    private readonly List<(string Equipe, int Numero)> _gestesImposes;

    // L'état propre à la Décision : la phase en cours (R18 a une mémoire, la marge) et les cibles du pas.
    private string? _equipeEnPossession;
    private string? _phase;
    private bool _arretee;
    private bool _prepare;
    private long _pasPrepare;
    private Cible?[] _cibles = Array.Empty<Cible?>();

    /// <summary>
    /// Toutes les valeurs de réglage se demandent ici, avant l'en-tête du journal. « postes » : les joueurs
    /// « postés en P » d'une situation de test ; vide pour un match. « sansDecision » : les joueurs d'une
    /// situation qui ne décident pas eux-mêmes (figés, déplacés par la situation, à cible imposée) ; ils ne
    /// sont jamais désignés (R75). Rien pour un match. « gestesImposes » : les joueurs d'une situation dont le geste
    /// est écrit dans le fichier (statut « force ») : porteurs, ils n'ont pas de « prochain pas de décision », aucun
    /// défenseur ne les lit (R104, précision « Quand »). Rien pour un match.
    /// </summary>
    public DecisionDesJoueurs(LecteurDeReglages reglages, double longueur, double largeur,
        IReadOnlyList<EquipeDeDecision> equipes, IReadOnlyList<PosteImpose> postes,
        IReadOnlyCollection<(string Equipe, int Numero)>? sansDecision = null,
        IReadOnlyList<LigneImposee>? lignesImposees = null,
        IReadOnlyCollection<(string Equipe, int Numero)>? gestesImposes = null)
    {
        _r = new ReglagesDuPlacement(reglages);
        _p = new ReglagesDuPorteur(reglages);
        _d = new ReglagesDeLaDefense(reglages);
        _axe = new ReglagesDeLAxe(reglages);
        _ligne = new ReglagesDeLaLigne(_p.Roulement, _p.PasseVitesseArrivee, _p.PasseVitesseMax, _p.MargeLigne, _d.ControleRayon, _p.ControleRayonSurpris);
        // Demandées en dernier : l'ordre des demandes d'avant la tâche 2.2i ne change pas.
        _lecture = new ReglagesDeLaLecture(reglages);
        // Tâche 2.3c (R80, R102, R47, R103) : demandées après toutes les autres.
        _duels = new ReglagesDesDuels(reglages);
        // R106 (2026-12-15) : demandée après toutes les autres, l'ordre des demandes d'avant ne change pas.
        _compensation = new ReglagesDeLaCompensation(reglages);
        // Cycle 2.6, lot 1 (R116 à R118, 2026-12-16) : demandées après toutes les autres, que le lot soit allumé ou non.
        _ombre = new ReglagesDeLOmbre(reglages);
        // Cycle 2.6, lot 2 (R119 à R125, 2026-12-16) : demandées après toutes les autres, que le lot soit allumé ou non.
        _sortie = new ReglagesDeLaSortie(reglages);
        // Chantier 1, pressing sur la passe (R126 à R130, 2026-12-20) : demandées après toutes les autres, chantier allumé ou non.
        _pressing = new ReglagesDuPressingSurLaPasse(reglages);
        // Chantier 2, tir et gardien (R131 à R139, 2026-12-20) : demandées après toutes les autres, chantier allumé ou non.
        _modeleDuTir = new ModeleDuTir(reglages);
        // Chantier 3, la valeur du jeu (R140 à R148, 2026-12-21) : demandées après toutes les autres, chantier allumé ou non.
        _valeur = new ReglagesDeLaValeurDuJeu(reglages, _p.ValeurPlancher, _p.TirDistanceMax);
        // Chantier 4, la défense collective (R149 à R157, 2026-12-21) : demandée après toutes les autres, chantier allumé ou non.
        DemanderLesReglagesDeLaDefenseCollective(reglages);
        // Lot de corrections du diagnostic (R158 à R163, 2026-12-21) : demandée après toutes les autres, lot allumé ou non.
        DemanderLesReglagesDesCorrectionsDuDiagnostic(reglages);
        // Lot « valeur de la possession » (R164 à R169, 2026-12-21) : demandées après toutes les autres, lot allumé ou non.
        _possession = new ReglagesDeLaValeurDeLaPossession(reglages);
        // Lot « jeu ouvert » (R177, 2026-12-22) : la chance du duel aérien de l'état commun, demandée après toutes les autres, lot allumé ou non.
        _chanceDuDuelAerien = new ChanceDuDuelAerien(reglages);
        // Lot 12 (R189, R190, 2026-12-22) : « appel.course_max », demandée après toutes les autres, lot allumé ou non.
        DemanderLesReglagesDuLot12(reglages);
        // Lot 18 (R219, 2026-12-24) : les valeurs du vol d'un centre, toutes déjà lues par la Physique ; demandées après toutes les autres, lot allumé ou non.
        _volDuCentre = new ReglagesDuVolDuCentre(reglages);
        // Lot 19 (R220, 2026-12-25) : les trois valeurs « garde.* », demandées après toutes les autres, lot allumé ou non.
        DemanderLesReglagesDeLaGardeSerree(reglages);
        // Lot 21 (R222, 2026-12-25) : les trois valeurs « ailes.* », demandées après toutes les autres, lot allumé ou non.
        DemanderLesReglagesDuJeuSurLesAiles(reglages);
        // Lot 24 (R225, 2026-12-25) : les deux valeurs « hors_jeu.* », demandées après toutes les autres, lot allumé ou non.
        DemanderLesReglagesDuHorsJeu(reglages);
        // Lot 25 (R227, R228, 2026-12-25) : « premiere.distance_adversaire » et « tacle_mesure.seuil », demandées après toutes les autres, lot allumé ou non.
        DemanderLesReglagesDuLot25(reglages);
        // Lot 26 (R230, 2026-12-25) : « tir_loin.distance_min », « tir_loin.probabilite » et « tir_loin.part_reglage », demandées après toutes les autres, lot allumé ou non.
        DemanderLesReglagesDuLot26(reglages);
        // Lot 28 (R233, R234, 2026-12-26) : « pression_construction.facteur_rayon » et « debordement.zone », demandées après toutes les autres, lot allumé ou non.
        DemanderLesReglagesDuLot28(reglages);
        // Lot 29 (R235, R236, 2026-12-26) : cinq valeurs « passe_sure.* » et « lobee.* », demandées après toutes les autres, lot allumé ou non.
        DemanderLesReglagesDuLot29(reglages);
        // Lot 30 (R237, 2026-12-26) : « retrait.recul_min », demandée après toutes les autres, lot allumé ou non.
        DemanderLesReglagesDuLot30(reglages);
        // Lot 31 (R240, 2026-12-26) : « retrait.tiers_offensif_depuis », demandée après toutes les autres, lot allumé ou non.
        DemanderLesReglagesDuLot31(reglages);
        // Lot 35 (R244, R245, 2026-12-26) : quatre valeurs « occasion.* », demandées après toutes les autres, lot allumé ou non.
        DemanderLesReglagesDuLot35(reglages);
        // Lot 37 (R247, 2026-12-26) : « tir_loin.defenseurs_surface_min », demandée après toutes les autres, lot allumé ou non.
        DemanderLesReglagesDuLot37(reglages);
        // Lot 39 (R250, 2026-12-26) : trois valeurs « lobee.ecran_* » et « lobee.perte_ecran », demandées après toutes les autres, lot allumé ou non.
        DemanderLesReglagesDuLot39(reglages);
        // Lot 40 (R251, 2026-12-26) : quatre valeurs « risque.* », demandées après toutes les autres, lot allumé ou non.
        DemanderLesReglagesDuLot40(reglages);
        // Lot 41 (R254, 2026-12-27) : « relance.tiers_jusqu_a », demandée après toutes les autres, lot allumé ou non.
        DemanderLesReglagesDuLot41(reglages);
        // Lot 42 (R255, 2026-12-27) : « appel.avance_m », demandée après toutes les autres, lot allumé ou non.
        DemanderLesReglagesDuLot42(reglages);
        // Lot 43 (R256, 2026-12-27) : « repli.profondeur », demandée après toutes les autres, lot allumé ou non.
        DemanderLesReglagesDuLot43(reglages);
        // Lot 44 (R258 à R260, 2026-12-27) : sept valeurs, demandées après toutes les autres, lot allumé ou non.
        DemanderLesReglagesDuLot44(reglages);
        // Lot 45 (R261 à R263, 2026-12-27) : deux valeurs, demandées après toutes les autres, lot allumé ou non.
        DemanderLesReglagesDuLot45(reglages);
        // Lot 47 (R266, R267, 2026-12-28) : cinq valeurs « passe_inutile.* », demandées après toutes les autres, lot allumé ou non.
        DemanderLesReglagesDuLot47(reglages);
        // Lot 48 (R268, R269, 2026-12-28) : trois valeurs, demandées après toutes les autres, lot allumé ou non.
        DemanderLesReglagesDuLot48(reglages);
        // Lot 49 (R270, 2026-12-28) : deux valeurs « relance.* », demandées après toutes les autres, lot allumé ou non.
        DemanderLesReglagesDuLot49(reglages);
        // Lot 50 (R271, 2026-12-28) : trois valeurs « dribble.engage_* », demandées après toutes les autres, lot allumé ou non.
        DemanderLesReglagesDuLot50(reglages);
        // Lot 52 (R274 et R275, 2026-12-29) : une valeur « regard.duree_min », demandée après toutes les autres, lot allumé ou non.
        DemanderLesReglagesDuLot52(reglages);
        // Lot 53 (R276 et R277, 2026-12-29) : trois valeurs « attente.duree_max », « elan.vitesse_min » et « elan.virage_max », demandées après toutes les autres, lot allumé ou non.
        DemanderLesReglagesDuLot53(reglages);
        // Lot 54 (R278, 2026-12-29) : deux valeurs « course_ballon.* », demandées après toutes les autres, lot allumé ou non.
        DemanderLesReglagesDuLot54(reglages);
        // Lot 55 (R280 et R281, 2026-12-29) : cinq valeurs « axe.* » et « presse.* », demandées après toutes les autres, lot allumé ou non.
        DemanderLesReglagesDuLot55(reglages);
        // Lot 57 (R284 et R285, 2026-12-31) : deux valeurs « engage.seuil » et « trajectoire.angle_max », demandées après toutes les autres, lot allumé ou non.
        DemanderLesReglagesDuLot57(reglages);
        // Lot 59 (R288 et R289, 2026-12-31) : trois valeurs « transition.* », demandées après toutes les autres, lot allumé ou non.
        DemanderLesReglagesDuLot59(reglages);
        // Lot 61 (R292 et R293, 2027-01-01) : une valeur « protection.rayon », demandée après toutes les autres, lot allumé ou non.
        DemanderLesReglagesDuLot61(reglages);
        ReglerLEchelle();
        _sansDecision = new List<(string, int)>(sansDecision ?? Array.Empty<(string, int)>());
        _gestesImposes = new List<(string, int)>(gestesImposes ?? Array.Empty<(string, int)>());
        _longueur = longueur;
        _largeur = largeur;
        _postes = postes;
        _equipes = equipes.Select(e =>
        {
            var tactique = new TactiqueDeLEquipe(e.ReglagesTactiques);
            (IReadOnlyList<int> defensive, IReadOnlyList<int> milieu) = Placement.Lignes(tactique, _r.ToleranceDeLigne);
            // Une situation peut dire elle-même qui est membre de la ligne et qui la mène ; un joueur qu'elle y met
            // n'est plus compté dans la ligne du milieu.
            if (lignesImposees?.FirstOrDefault(l => l.Equipe == e.Nom) is LigneImposee imposee)
                return new Equipe
                {
                    Nom = e.Nom, Tactique = tactique, LigneDefensive = imposee.Emplacements.ToArray(),
                    LigneDuMilieu = milieu.Where(k => !imposee.Emplacements.Contains(k)).ToArray(),
                    LigneImposee = true, MeneurImpose = imposee.EmplacementDuMeneur,
                };
            return new Equipe { Nom = e.Nom, Tactique = tactique, LigneDefensive = defensive, LigneDuMilieu = milieu };
        }).ToArray();
    }

    /// <summary>
    /// T13 (précision sous R84), situations de test seulement : un joueur « déplacé par la situation » redevient un joueur
    /// ordinaire au pas d'un duel au sol auquel il prend part. La boucle le dit ici après la Physique de ce pas : dès le pas
    /// suivant, il peut être désigné (R75), compter dans la ligne et le marquage, et être lu comme porteur (R104).
    /// </summary>
    public void RedevientOrdinaire(string equipe, int numero) => _sansDecision.Remove((equipe, numero));

    /// <summary>Vrai si le terrain est celui pour lequel les photos sont écrites : le placement ne se joue que sur lui.</summary>
    public bool TerrainDesPhotos => _longueur == LongueurDesPhotos && _largeur == LargeurDesPhotos;

    // ------------------------------------------------------------------ R20 : les zones, pour l'en-tête

    /// <summary>R20 : les cinq limites des quatre hauteurs, en x, et les six limites des cinq couloirs, en y (repère du terrain, mètres).</summary>
    public (IReadOnlyList<double> X, IReadOnlyList<double> Y) LimitesDesZones()
    {
        var x = new double[TactiqueDeLEquipe.Hauteurs + 1];
        for (int i = 0; i < x.Length; i++) x[i] = -_longueur / 2.0 + i * Placement.LongueurDeHauteur(_longueur);
        var y = new double[TactiqueDeLEquipe.Couloirs + 1];
        for (int i = 0; i < y.Length; i++) y[i] = -_largeur / 2.0 + i * Placement.LargeurDeCouloir(_largeur);
        return (x, y);
    }

    /// <summary>R18 : « phase.limite_relance », la distance à son but en deçà de laquelle l'équipe en possession est en relance.</summary>
    public double LimiteDeRelance => _r.LimiteRelance;

    // ------------------------------------------------------------------ R22, R90 : les lignes, pour l'en-tête

    /// <summary>
    /// R22 et R90 : les lignes d'une équipe, en numéros de joueurs. Les emplacements viennent de la photo
    /// « sans ballon » de la zone (2, 3) ; seuls les joueurs présents sur le terrain sont nommés (dans une
    /// situation à effectif réduit, une ligne peut être vide). Le meneur est le membre de la ligne
    /// défensive qui a le plus haut « placement_defensif » ; à égalité, le plus petit numéro.
    /// </summary>
    public LignesDUneEquipe Lignes(string equipe, IReadOnlyList<JoueurVu> joueurs)
    {
        Equipe e = Trouver(equipe);
        JoueurVu[] presents = joueurs.Where(j => j.Equipe == equipe && !j.EstGardien && j.Emplacement != null).OrderBy(j => j.Numero).ToArray();
        JoueurVu[] defensive = presents.Where(j => e.LigneDefensive.Contains(j.Emplacement!.Value)).ToArray();
        JoueurVu[] milieu = presents.Where(j => e.LigneDuMilieu.Contains(j.Emplacement!.Value)).ToArray();
        int? meneur = null;
        long meilleur = long.MinValue;
        foreach (JoueurVu j in defensive)
        {
            if (e.LigneImposee)
            {
                if (j.Emplacement == e.MeneurImpose) meneur = j.Numero;
                continue;
            }
            long niveau = j.Attribut("placement_defensif");
            if (niveau > meilleur) { meilleur = niveau; meneur = j.Numero; }
        }
        return new LignesDUneEquipe(defensive.Select(j => j.Numero).ToArray(), meneur, milieu.Select(j => j.Numero).ToArray());
    }

    // ------------------------------------------------------------------ R17, R18 : possession et phase

    /// <summary>
    /// R18, au début d'une possession (réponse à P10) : la marge ne joue pas encore. L'équipe est en
    /// relance si le ballon est à moins de « phase.limite_relance » de sa ligne de but, en attaque placée
    /// à cette distance ou au-delà.
    /// </summary>
    public string PhaseAuDebut(double uDuBallon) => uDuBallon < _r.LimiteRelance ? PhaseRelance : PhaseAttaquePlacee;

    /// <summary>
    /// R18, tant que la même équipe garde la possession : elle passe en attaque placée au premier pas où le
    /// ballon est à « limite_relance » + « hysteresis » ou plus de sa ligne de but, et revient en relance au
    /// premier pas où il est à moins de « limite_relance » − « hysteresis ».
    /// </summary>
    public string PhaseSuivante(string phase, double uDuBallon)
    {
        if (phase == PhaseRelance && uDuBallon >= _r.LimiteRelance + _r.Hysteresis) return PhaseAttaquePlacee;
        if (phase == PhaseAttaquePlacee && uDuBallon < _r.LimiteRelance - _r.Hysteresis) return PhaseRelance;
        return phase;
    }

    /// <summary>La phase en cours de l'équipe en possession (R18), ou rien tant qu'aucune possession n'a été vue.</summary>
    public AnnonceDePhase? PhaseEnCours => _equipeEnPossession == null || _phase == null ? null : new AnnonceDePhase(_equipeEnPossession, _phase);

    /// <summary>
    /// Prépare le pas : la possession (R17, lue sur la photo : seule la Physique la change), la phase (R18)
    /// et la cible de chaque joueur. Tous les joueurs décident ainsi sur la même photo. Rend la phase à
    /// annoncer quand elle vient de changer, sinon rien. Trois cas d'annonce (R18) : un changement de
    /// possession ; un changement de nom pour l'équipe en possession ; un ballon mort (« phase_arretee »,
    /// l'équipe écrite est celle qui remet) puis la remise jouée (la phase qui suit). La boucle écrit la
    /// ligne : elle porte donc le pas qui suit « ballon_mort », puis le pas qui suit « remise_en_jeu »
    /// (tranché par le CEO, fiche de mission 1.4c1). Le ballon mort de fin de période n'annonce rien.
    /// Appelée une fois par pas par la boucle ; <see cref="Decider"/> l'appelle elle-même si ce n'est pas fait.
    /// </summary>
    public AnnonceDePhase? Preparer(PhotoDeLInstant photo) => Preparer(photo, out _);

    /// <summary>
    /// La même préparation, qui rend aussi, à côté de l'annonce de phase, les annonces de désignation du
    /// pas (R75, R76) : zéro, une ou deux, une par équipe au plus. La boucle les écrit dans l'état, juste
    /// après cet appel et avant les décisions des joueurs. Un pas déjà préparé n'annonce rien de plus.
    /// </summary>
    public AnnonceDePhase? Preparer(PhotoDeLInstant photo, out IReadOnlyList<AnnonceDeDesignation> designations) =>
        Preparer(photo, null, out designations, out _);

    /// <summary>
    /// La préparation complète, celle de la boucle : elle rend en plus les annonces d'anticipation du pas (R104, R105 :
    /// une marque qui tombe, une marque posée), que la boucle écrit dans l'état et dans le journal avant les décisions.
    /// « fluxDecision » : le flux « decision » du match, où les défenseurs candidats tirent leur lecture (R104) ; sans
    /// flux, personne ne lit (les marques de la photo, elles, sont toujours suivies).
    /// Ordre sur un même pas : les marques qui tombent ; la désignation (R75) ; les cibles ; la lecture (R104), avec les
    /// rôles de ces cibles ; si un joueur part, les cibles sont refaites avec sa marque (il laisse la couverture au suivant).
    /// </summary>
    public AnnonceDePhase? Preparer(PhotoDeLInstant photo, Hasard? fluxDecision, out IReadOnlyList<AnnonceDeDesignation> designations,
        out IReadOnlyList<AnnonceDAnticipation> anticipations)
    {
        designations = AucuneDesignation;
        anticipations = AucuneAnticipation;
        if (_prepare && _pasPrepare == photo.Pas) return null;
        _prepare = true;
        _pasPrepare = photo.Pas;
        // Lot 15 (éteint dans le jeu) : le plan de remise naît ici, une fois par ballon mort ; la boucle l'écrit dans l'état.
        PreparerLePlanDeRemise(photo);
        // Lot 12 (R189, 5 ; R190, 5) : les courses retenues au pas précédent deviennent la mémoire de ce pas.
        RetenirLesCoursesDuPasPrecedent();
        // Lot 25 (R227, éteinte dans le jeu) : le ballon qui n'est pas tenu est retenu un pas, pour le joueur qui le contrôlera.
        RetenirLeBallonEnRoute(photo);

        AnnonceDePhase? annonce = null;
        Equipe? enPossession = PossessionLisible(photo);
        // Lot 44 (R258, R259) : dater la perte du ballon et la prise du porteur ; de la comptabilité, rien n'en dépend règles éteintes.
        SuivreLeLot44(photo, enPossession);
        // Lot 47 (R266) : retenir la dernière passe de chaque équipe ; de la comptabilité, rien n'en dépend règles éteintes.
        SuivreLeLot47(photo);
        if (enPossession == null)
        {
            _equipeEnPossession = null;
            _phase = null;
            _arretee = false;
        }
        else
        {
            double ub = U(photo.SensDe(enPossession.Nom), BallonLu(photo).X);
            if (photo.Ballon.Etat == BallonSurLeTerrain.Mort)
            {
                // R19 : en phase arrêtée, les rôles lus sont ceux de la phase qui suivra la remise ; elle
                // commence une possession, la marge ne joue donc pas (réponse à P10).
                if (!photo.PeriodeFinie)
                {
                    if (!_arretee || _equipeEnPossession != enPossession.Nom) annonce = new AnnonceDePhase(enPossession.Nom, PhaseArretee);
                    _phase = PhaseAuDebut(ub);
                }
                else
                {
                    _phase ??= PhaseAuDebut(ub);
                }
                _arretee = true;
            }
            else
            {
                bool nouvellePossession = _equipeEnPossession != enPossession.Nom || _phase == null || _arretee;
                string phase = nouvellePossession ? PhaseAuDebut(ub) : PhaseSuivante(_phase!, ub);
                if (nouvellePossession || phase != _phase) annonce = new AnnonceDePhase(enPossession.Nom, phase);
                _phase = phase;
                _arretee = false;
            }
            _equipeEnPossession = enPossession.Nom;
        }
        List<AnnonceDAnticipation>? annonces = null;
        LeverLesMarques(photo, ref annonces);
        LeverLesRetours(photo);
        // Les gestes TACLER du pas sont recalculés avec les cibles (CiblerLesDefenseursDesignes) ; sans cible, aucun.
        _taclesDuPas[0] = null;
        _taclesDuPas[1] = null;
        // Compteur (c) du lot « valeur de la possession » (hors journal) : le TACLER donné au pas d'avant reste lisible un pas.
        _tacleDonneAvant[0] = _tacleDonne[0];
        _tacleDonneAvant[1] = _tacleDonne[1];
        _tacleDonne[0] = null;
        _tacleDonne[1] = null;
        designations = Designer(photo);
        _cibles = Cibles(photo, _phase);
        if (LireLesPasses(photo, fluxDecision, ref annonces)) _cibles = Cibles(photo, _phase);
        CompteursDeLaCompensation.JoueursPasDeRetourDeLigne += _retoursDeLigneDuPas;
        // R115 (2026-12-15) : les compteurs de la désignation, hors journal, sur la désignation et les cibles finales du pas.
        CompterLaDesignation(photo);
        // R116 à R118 (2026-12-16) : les compteurs de la fermeture des lignes, hors journal, sur les cibles finales ; lot allumé seulement.
        if (AvecOmbreDeCouverture) CompterLaFermeture(photo);
        // R119 à R125 (2026-12-16) : les compteurs de « sortir ou tenir », hors journal, sur les cibles finales.
        CompterLaSortie(photo);
        // R126 à R130 (2026-12-20) : les compteurs du pressing sur la passe, hors journal, sur la désignation du pas.
        CompterLePressingSurLaPasse(photo);
        CompterLaDefenseCollective(photo);
        // R158 à R163 (2026-12-21) : le compteur (b) du lot de corrections du diagnostic, hors journal.
        CompterLesCorrectionsDuDiagnostic(photo);
        // R164 à R169 (2026-12-21) : les compteurs (b) à (e) du lot « valeur de la possession », hors journal.
        CompterLaValeurDeLaPossession(photo);
        // R186 à R192 (2026-12-22) : les compteurs (c), (d) et (e) du lot 12, hors journal, sur les cibles finales.
        CompterLeLot12(photo);
        // R193 à R197 (2026-12-22) : les compteurs (c) et (d) du lot 13, hors journal, sur les cibles finales.
        CompterLeLot13(photo);
        // R198 à R201 (2026-12-22) : les compteurs (c), (e), (f), (g) du lot 14, hors journal, sur la désignation et les cibles finales.
        CompterLeLot14(photo);
        if (annonces != null) anticipations = annonces;
        return annonce;
    }

    private static readonly IReadOnlyList<AnnonceDeDesignation> AucuneDesignation = Array.Empty<AnnonceDeDesignation>();

    /// <summary>
    /// R5, R18 : l'ouverture d'une période (tâche 1.4c2). La Décision OUBLIE tout ce qu'elle retenait de la
    /// période précédente : équipe en possession, phase, phase arrêtée. Rien n'en passe à la suivante, où
    /// les équipes ont changé de côté et où l'autre équipe engage. Elle se prépare ensuite sur « photo »,
    /// celle du coup d'envoi (ballon mort au centre, l'équipe qui engage attendue à la remise, le sens de la
    /// nouvelle période, lu dans cette photo comme à tout autre pas), et rend la phase à écrire au pas
    /// d'ouverture : « phase_arretee », pour l'équipe qui engage. La phase qui suit la remise est annoncée,
    /// comme après toute remise, au premier pas joué.
    /// </summary>
    public AnnonceDePhase? OuvrirLaPeriode(PhotoDeLInstant photo)
    {
        _equipeEnPossession = null;
        _phase = null;
        _arretee = false;
        _prepare = false;
        // Lot 12 : la mémoire des courses de R189 et de R190 ne passe pas d'une période à l'autre.
        OublierLeLot12();
        // Lot 13 : de même pour ce que ses compteurs retiennent (la passe en vol du pas d'avant).
        OublierLeLot13();
        OublierLeLot14();
        // Lot 44 : la mémoire de la perte du ballon et de la prise du porteur ne passe pas d'une période à l'autre.
        OublierLeLot44();
        // Lot 47 : la dernière passe de chaque équipe ne passe pas d'une période à l'autre.
        OublierLeLot47();
        // Aucune désignation au coup d'envoi : le ballon est mort (précisions de R75, T4), la Décision n'en
        // calcule donc pas. La boucle remet de son côté les deux désignations de l'état à vide.
        AnnonceDePhase? annonce = Preparer(photo);
        // Le premier pas joué décide sur la photo de la fin du pas d'ouverture, qui porte le même numéro
        // de pas : sans cela, la Décision la croirait déjà préparée et garderait les cibles du coup d'envoi.
        _prepare = false;
        return annonce;
    }

    /// <summary>
    /// Les positions visées au tout début d'une situation, pour y poser les joueurs que le fichier dit
    /// « sur leur photo » : les mêmes règles que pendant le jeu, sur l'état du pas 0. Ne change rien à
    /// l'état de la Décision. Rend, pour chaque joueur de la photo, sa cible dans le repère du terrain,
    /// ou rien si cette version ne sait pas le placer (gardien, porteur, pas de possession).
    /// </summary>
    public IReadOnlyList<(double X, double Y)?> PositionsVisees(PhotoDeLInstant photo)
    {
        Equipe? enPossession = PossessionLisible(photo);
        string? phase = enPossession == null ? null : PhaseAuDebut(U(photo.SensDe(enPossession.Nom), BallonLu(photo).X));
        return Cibles(photo, phase, pourLaMiseEnPlace: true).Select(c => c == null ? ((double, double)?)null : (c.Value.X, c.Value.Y)).ToArray();
    }

    // ------------------------------------------------------------------ la décision d'un joueur

    public Intention Decider(PhotoDeLInstant photo, JoueurVu joueur, Hasard flux)
    {
        Preparer(photo);
        // Sans cible (porteur de champ, joueur sans emplacement, pas de ballon) : il reste où il est, allure 0.
        var deplacement = new Deplacement(joueur.X, joueur.Y, 0.0, joueur.EstGardien ? MotifGardien : MotifPlacement);
        for (int i = 0; i < photo.Joueurs.Count; i++)
        {
            JoueurVu j = photo.Joueurs[i];
            if (j.Equipe != joueur.Equipe || j.Numero != joueur.Numero) continue;
            if (_cibles[i] is Cible c) deplacement = new Deplacement(c.X, c.Y, c.Allure, c.Motif, LigneFermeeDe: c.Ferme, Garde: c.Garde);
            break;
        }
        // Le porteur (R31 à R50) : son geste. Lui seul tire dans le flux « decision ». Entre deux décisions,
        // la Physique remplace son déplacement par sa conduite ou sa temporisation (R61, R87).
        // Le défenseur désigné (R80, R102) : son geste TACLER, s'il en tente un, calculé avec sa cible au début du pas.
        Geste? geste = photo.EstPorteur(joueur) ? GesteDuPorteur(photo, joueur, flux) : TacleDuJoueur(joueur);
        return new Intention(deplacement, geste);
    }

    // ------------------------------------------------------------------ les cibles d'un pas (R21 à R29)

    /// <summary>
    /// L'équipe en possession, si la photo permet de placer : un ballon présent et une possession connue.
    /// Pendant un ballon mort, c'est l'équipe qui remet (R66) : la Physique lui donne la possession au pas
    /// du ballon mort ; pour un ballon mort écrit au pas 0 d'une situation, la remise attendue le dit avant elle.
    /// </summary>
    private Equipe? PossessionLisible(PhotoDeLInstant photo)
    {
        if (photo.Ballon.Etat == BallonSurLeTerrain.Absent) return null;
        string? nom = photo.Ballon.Etat == BallonSurLeTerrain.Mort && photo.RemiseAttendue?.Equipe is string remet ? remet : photo.Possession;
        if (nom == null) return null;
        foreach (Equipe e in _equipes)
            if (e.Nom == nom) return e;
        return null;
    }

    /// <summary>
    /// R66, modifiée le 2026-12-11 (ballon naturel) : où la Décision LIT le ballon. Pendant un ballon mort
    /// dont la remise est attendue, c'est le lieu de la remise, « comme si le ballon y était » : le ballon,
    /// lui, roule encore hors du terrain, repose dans le filet ou revient porté par le tireur. La phase
    /// (R18), les photos (R21) et la cible du gardien provisoire (R68) se calculent toutes de là. Hors de ce
    /// cas, c'est la position du ballon.
    /// </summary>
    public static (double X, double Y) BallonLu(PhotoDeLInstant photo) =>
        photo.Ballon.Etat == BallonSurLeTerrain.Mort && photo.RemiseAttendue is RemiseVue remise
            ? (remise.X, remise.Y)
            : (photo.Ballon.X, photo.Ballon.Y);

    /// <summary>
    /// R68 : le point à « gardien_provisoire.avancee » du centre du but gardé, sur le segment qui va de ce centre au ballon
    /// (repère du terrain ; « sens » : le sens d'attaque de l'équipe du gardien). Un seul exemplaire : la cible du gardien
    /// (Cibles) et la défense projetée du chantier 3 (ValeurDuJeu.cs).
    /// </summary>
    private (double X, double Y) CibleDeR68(int sens, double ballonX, double ballonY)
    {
        double butX = -sens * _longueur / 2.0;
        double versX = ballonX - butX, versY = ballonY;
        double distance = Maths.Racine(versX * versX + versY * versY);
        // Ballon sur le centre du but : il n'y a pas de segment ; le gardien avance dans l'axe.
        double gx = distance > 0.0 ? butX + _p.GardienAvancee * versX / distance : butX + sens * _p.GardienAvancee;
        double gy = distance > 0.0 ? _p.GardienAvancee * versY / distance : 0.0;
        return (gx, gy);
    }

    private Cible?[] Cibles(PhotoDeLInstant photo, string? phase, bool pourLaMiseEnPlace = false)
    {
        var cibles = new Cible?[photo.Joueurs.Count];
        // R107 : le compte du pas est celui du dernier calcul des cibles (elles peuvent être refaites après une lecture, R104).
        if (!pourLaMiseEnPlace) _retoursDeLigneDuPas = 0;
        // Lot 14 : de même pour le compteur (g) de R201.
        if (!pourLaMiseEnPlace) _retoursDefensifsDuPas = 0;
        // R116 à R118 : le bilan du pas est celui du dernier calcul des cibles, comme le compte de R107.
        if (!pourLaMiseEnPlace) { _bilansDuPas[0] = null; _bilansDuPas[1] = null; }
        // Chantier 4 : de même pour ce que les compteurs (b) et (c) lisent des cibles du pas.
        if (!pourLaMiseEnPlace) { _defenseDuPas[0] = null; _defenseDuPas[1] = null; }
        // Lot 12 : de même pour les courses de R189 et de R190 et pour ce que ses compteurs lisent des cibles du pas.
        if (!pourLaMiseEnPlace) OublierLesCoursesDuPas();
        // Lot 13 : de même pour ce que ses compteurs lisent de la cible du gardien.
        if (!pourLaMiseEnPlace) OublierLeGardienDuPas();
        // R104 : les rôles de la zone de danger, par rang, pour la lecture de ce pas. Pas à la mise en place.
        RoleEnZone[]? roles = pourLaMiseEnPlace ? null : new RoleEnZone[photo.Joueurs.Count];
        // R104, point 97 (2026-12-14) : pour un preneur, l'attaquant qu'il garde, lu avec les rôles.
        int?[]? gardes = pourLaMiseEnPlace ? null : new int?[photo.Joueurs.Count];
        (double ballonX, double ballonY) = BallonLu(photo);
        // R68 : le gardien provisoire vise le point à « gardien_provisoire.avancee » du centre de son but, sur
        // le segment qui va de ce centre au ballon. Il ne lit ni photo, ni rôle, ni possession (R73) ; ballon
        // en main, le ballon est sur lui : la règle le ramène vers ce point devant son but.
        if (photo.Ballon.Etat != BallonSurLeTerrain.Absent)
            for (int i = 0; i < photo.Joueurs.Count; i++)
            {
                JoueurVu g = photo.Joueurs[i];
                if (!g.EstGardien) continue;
                (double gx, double gy) = CibleDeR68(photo.SensDe(g.Equipe), ballonX, ballonY);
                cibles[i] = new Cible(gx, gy, pourLaMiseEnPlace ? 0.0 : _p.GardienAllure, MotifGardien);
                // Chantier 2 (éteint dans le jeu) : R138, 1 (fermer), puis R136 et R137 (la bissectrice), à la place de R68.
                if (TirEtGardien.GardienSurLaBissectrice || TirEtGardien.GardienSortOuTient)
                    cibles[i] = CibleDuGardien(photo, g, ballonX, ballonY, pourLaMiseEnPlace, cibles[i]!.Value);
            }
        Equipe? enPossession = PossessionLisible(photo);
        if (enPossession == null || phase == null) return AvecLePlan(photo, cibles, pourLaMiseEnPlace);

        foreach (Equipe e in _equipes)
        {
            bool aLeBallon = e == enPossession;
            int sens = photo.SensDe(e.Nom);
            double ub = U(sens, ballonX), vb = V(sens, ballonY);

            // R21 : la position de photo des dix emplacements de champ ; un joueur « posté en P » y met P.
            // R150 (chantier 4, éteinte dans le jeu) : sans ballon, face à un adversaire qui le tient, le décalage lit B*.
            (double ubDuBloc, double vbDuBloc) = BallonQuiGlisse(photo, e, sens, ub, vb, aLeBallon, pourLaMiseEnPlace);
            (double[] u, double[] v) = PositionsDePhoto(photo, e, aLeBallon, sens, ubDuBloc, vbDuBloc);
            // Chantier 4 : ce que les compteurs (b) et (c) liront de ce calcul (hors journal ; aucune règle ne le lit).
            DefenseDuPas? bilanDeLaDefense = aLeBallon || pourLaMiseEnPlace ? null : new DefenseDuPas();
            if (bilanDeLaDefense != null) _defenseDuPas[Rang(e.Nom)] = bilanDeLaDefense;

            double limite = _longueur;
            var adversairesDeChamp = new List<(double U, double V)>();
            double[] uAvantAlignement = u;
            // R77 : le u visé du meneur (uM) et celui de la ligne (uL ; le même hors zone de danger). Rien sans meneur.
            double? uDuMeneur = null, uDeLaLigne = null;
            // R151 : le u visé du meneur avant le recul (u_M) ; uDuMeneur porte ensuite u_M'.
            double? uAvantRecul = null;
            // R97 : la zone de danger de l'équipe sans ballon, retestée à chaque pas, sans mémoire. Jamais à la mise en place.
            ZoneDeDanger zone = aLeBallon || pourLaMiseEnPlace ? HorsDeLaZone : Zone(photo, sens);
            if (!aLeBallon)
            {
                // R29, équipe sans ballon : R21, R23, R24, puis R77 (l'alignement, ici), R78 et R79 (joueur par joueur,
                // plus bas) ; R75 est appliquée en dernier, après toutes les équipes.
                Placement.DecalerLeBloc(u, e.LigneDefensive, e.Tactique, _r);
                Placement.Compacter(u, e.Tactique, _r);
                // R99 : en zone de danger, après R24 et avant R77, le bloc se resserre autour de la ligne ballon-but.
                // R150 : le v de référence vL lit B* ; g reste lu sur le vrai ballon.
                if (zone.EnZone) Resserrer(u, v, DefenseCollective.BlocQuiGlisse ? zone with { Ub = ubDuBloc, Vb = vbDuBloc } : zone);
                uAvantAlignement = (double[])u.Clone();
                if (EmplacementDuMeneur(photo, e) is int meneur)
                {
                    uDuMeneur = u[meneur];
                    uAvantRecul = uDuMeneur;
                    // R151 (chantier 4, éteinte dans le jeu) : devant un porteur adverse, u_M devient u_M' (jamais plus haut).
                    // Éteinte : u_M tel quel, au bit près. Le meneur, que u_M' déplace, reçoit le motif « alignement ».
                    if (!pourLaMiseEnPlace) uDuMeneur = LigneQuiRecule(photo, e, sens, uDuMeneur.Value, bilanDeLaDefense);
                    uDeLaLigne = uDuMeneur;
                    // R99, retouche du 14 : en zone de danger, la ligne ne reste pas plus haut que le ballon (uL). Le
                    // meneur, que uL déplace, reçoit alors lui aussi le motif « alignement » (précision 8).
                    if (zone.EnZone && !SansLaRetoucheDu14) uDeLaLigne = UDeLaLigne(uDuMeneur.Value, zone);
                    Aligner(u, e, uDeLaLigne.Value);
                }
            }
            else
            {
                // R29, équipe en possession : R21, R25, R26, puis R27 joueur par joueur.
                if (phase == PhaseAttaquePlacee) Placement.Ecarter(v, e.Tactique, _r);
                // R191, R192 (lot 12, éteintes dans le jeu) : après R25, avant R26, la place de photo se décale selon deux curseurs.
                DecalerLesPlaces(photo, e, phase, u, v, compter: !pourLaMiseEnPlace);
                var uDesAdversaires = new List<double>();
                foreach (JoueurVu a in photo.Joueurs)
                {
                    if (a.Equipe == e.Nom) continue;
                    uDesAdversaires.Add(U(sens, a.X));
                    if (!a.EstGardien) adversairesDeChamp.Add((U(sens, a.X), V(sens, a.Y)));
                }
                limite = Placement.LimiteDuHorsJeu(ub, uDesAdversaires, _longueur);
                // RÉGLAGE VALIDÉ PAR RAPHAËL le 2026-12-10 (point 25 de la spécification), nouvelle écriture de
                // R26 et R27 : le joueur dont la position visée dépasse L − marge vise L − marge (il recule avant
                // que la ligne ne l'atteigne), et un candidat de R27 est écarté au-delà de cette même limite.
                // Pour revenir à l'ancienne écriture : remplacer la ligne suivante par « double recul = limite; »
                // et, deux lignes plus bas, écrire « u[k] = limite - _r.MargeHorsJeu ». Sans limite (moins de
                // deux adversaires), il n'y a pas de marge non plus.
                // R225, 1 (lot 24, éteinte dans le jeu) : allumée, la marge est « hors_jeu.marge_attaquant » : l'attaquant joue sur la ligne.
                double recul = limite < _longueur ? limite - MargeDeLAttaquant : limite;
                for (int k = TactiqueDeLEquipe.PremierEmplacementDeChamp; k <= TactiqueDeLEquipe.DernierEmplacement; k++)
                    if (u[k] > recul) u[k] = recul;
                limite = recul;
            }

            // R179 (lot « jeu ouvert », éteinte dans le jeu) : un partenaire tient le ballon sur l'aile, dans le dernier tiers :
            // trois joueurs attaquent la surface. Rien, règle éteinte ou condition fausse.
            (double U, double V)?[]? appels = aLeBallon && !pourLaMiseEnPlace && JeuOuvert.AppelsDansLaSurface
                ? AppelsDansLaSurface(photo, e, sens, ub, vb, limite)
                : null;
            // R189, R190 (lot 12, éteintes dans le jeu) : après R179, un milieu arrive dans la surface, un autre se montre
            // entre les lignes. Rien, règles éteintes ou conditions fausses.
            (double U, double V, string Motif)?[]? courses = aLeBallon && !pourLaMiseEnPlace
                ? CoursesDeSoutien(photo, e, phase, sens, ub, vb, limite, adversairesDeChamp, v, appels)
                : null;

            // Au plus un joueur de champ par emplacement : la taille est connue, la liste ne grandit jamais.
            var enCours = new List<CibleEnCours>(TactiqueDeLEquipe.DernierEmplacement);
            for (int i = 0; i < photo.Joueurs.Count; i++)
            {
                JoueurVu j = photo.Joueurs[i];
                if (j.Equipe != e.Nom || !EstDeChamp(j) || photo.EstPorteur(j)) continue;
                // R104, R105 : un joueur « en anticipation » court vers son point de coupe C, allure 1, avec le freinage de
                // R8 (C est un point fixe). Aucune correction de placement ne s'applique à lui (R77, R78, R99), et il
                // n'est ni preneur, ni couvreur, ni fermeur : il n'entre pas dans les cibles en cours.
                if (!aLeBallon && !pourLaMiseEnPlace && _anticipationsDuPas[Rang(e.Nom)] is AnticipationVue marque && marque.Numero == j.Numero)
                {
                    cibles[i] = new Cible(marque.X, marque.Y, 1.0, MotifAnticipation);
                    continue;
                }
                int k = j.Emplacement!.Value;
                double cu = u[k], cv = v[k];
                string motif = MotifPlacement, motifAvantMarquage = MotifPlacement;
                long? rigueur = null;
                bool membreDeLaLigne = false;
                if (appels != null && appels[i] is (double pu, double pv))
                {
                    // R179, 3 : ce point remplace R21 et R27 ; allure 1 (plus bas), motif « appel_surface ».
                    cu = pu;
                    cv = pv;
                    motif = ListeDActions.MotifAppelDeSurface;
                }
                else if (courses != null && courses[i] is (double qu, double qv, string motifDeLaCourse))
                {
                    // R189, 4 ; R190, 5 : ce point remplace R21 et R27 ; le motif dit la règle (« appel_surface » : allure 1, plus bas).
                    cu = qu;
                    cv = qv;
                    motif = motifDeLaCourse;
                }
                else if (aLeBallon)
                {
                    // R19 : le rôle lu est celui de la phase. R27 : se rendre disponible.
                    string role = phase == PhaseRelance ? TactiqueDeLEquipe.RoleRelance : TactiqueDeLEquipe.RoleAttaquePlacee;
                    (double du, double dv, bool demarque) = Placement.SeDemarquer(cu, cv, e.Tactique.Curseur(k, role, "rayon_liberte"),
                        ub, vb, limite, adversairesDeChamp, _longueur, _largeur, _r);
                    if (demarque) { cu = du; cv = dv; motif = MotifDemarquage; }
                }
                else
                {
                    rigueur = e.Tactique.Curseur(k, TactiqueDeLEquipe.RoleDefense, "rigueur_replacement");
                    membreDeLaLigne = e.LigneDefensive.Contains(k);
                    // R77 : le motif « alignement » seulement si l'alignement a réellement déplacé la cible (R29) :
                    // le meneur, que R77 ne déplace pas, garde « placement ».
                    if (u[k] != uAvantAlignement[k]) motif = MotifAlignement;
                    motifAvantMarquage = motif;
                    // R78 : pas pour le défenseur désigné, pas à la mise en place (voir LaLigneLeMarquageLaCouverture.cs).
                    if (!pourLaMiseEnPlace && !EstLeDefenseurDesigne(j))
                    {
                        (double mu, double mv) = Marquer(photo, e, j, sens, cu, cv, membreDeLaLigne);
                        if (mu != cu || mv != cv) { cu = mu; cv = mv; motif = MotifMarquage; }
                    }
                }
                // U0, V0 : la cible après R77, sans R78 ; c'est le T0 de R79 si ce joueur est le défenseur désigné.
                enCours.Add(new CibleEnCours(i, j, cu, cv, motif, rigueur, membreDeLaLigne, u[k], v[k], motifAvantMarquage));
            }

            // R79 : équipe sans ballon, hors mise en place et hors ballon mort (aucun défenseur désigné alors).
            // En zone de danger : R101 à la place de R79, puis R100 (les fermeurs, qui jouent aussi pendant un ballon mort).
            if (!aLeBallon && !pourLaMiseEnPlace)
            {
                bool enJeu = photo.Ballon.Etat != BallonSurLeTerrain.Mort;
                // R112 : tant que le ballon est disputé, la couverture suit le joueur de l'équipe envoyé au duel (CouvrirLeDuel.cs).
                EnvoyeVu? duel = EnvoyeAuDuel(photo, e.Nom);
                if (!zone.EnZone)
                {
                    if (enJeu)
                    {
                        // R79, ou (cycle 2.6, lot 2) R121, puis R122 et R125 : tout éteint, c'est Couvrir (R79) seule.
                        int couvreur = CouvrirPartagerResserrer(enCours, photo, e, sens, photo.Pas + 1, duel);
                        // R116 à R118 (cycle 2.6, lot 1) : après R78 pour tous et R79, les joueurs du lot ferment les lignes.
                        // Éteint (par défaut), rien ne se calcule.
                        if (AvecOmbreDeCouverture) FermerLesLignes(enCours, photo, e, sens, zone, couvreur, duel, photo.Pas + 1);
                        // R220 (lot 19, éteinte dans le jeu) : hors zone, après R79 et R116, ballon en jeu, les gardes se collent
                        // aux attaquants de la surface et de son bord ; leur cible remplace celle d'avant.
                        GarderDePres(enCours, photo, e, sens, ub, vb, photo.Pas + 1);
                    }
                }
                else
                {
                    // R117, en zone de danger, bande d'entrée (h < 1) : la cible de base des joueurs du lot glisse de celle du
                    // lot à celle de R78, avant les preneurs, le couvreur de R101 et les fermeurs de R100. À h = 1, rien.
                    if (enJeu && AvecOmbreDeCouverture && zone.H < 1.0) FermerLesLignes(enCours, photo, e, sens, zone, -1, duel, photo.Pas + 1);
                    // R220 (lot 19, éteinte dans le jeu) : en zone, ballon en jeu, AVANT les preneurs (marquer avant de couvrir) : ses gardes
                    // ont le rôle de preneur ; les preneurs de R101 ou de R149, le couvreur et les fermeurs se choisissent parmi les autres.
                    if (enJeu) GarderDePres(enCours, photo, e, sens, ub, vb, photo.Pas + 1);
                    // Retouche du 14 : les preneurs d'abord (marquer avant de couvrir), ballon mort compris.
                    // R149 (chantier 4, éteinte dans le jeu) : la menace sans ballon, à la place du choix des preneurs du 14.
                    if (!SansLaRetoucheDu14)
                    {
                        if (DefenseCollective.MenaceSansBallon) PrendreLesMenaces(enCours, photo, e, sens, zone, photo.Pas + 1, bilanDeLaDefense);
                        else Prendre(enCours, photo, e, sens, zone, photo.Pas + 1, bilanDeLaDefense);
                    }
                    int couvreurEnZone = enJeu ? CouvrirSurLaLigne(enCours, zone, photo.Pas + 1, duel, sens) : -1;
                    FermerLAxe(enCours, zone, couvreurEnZone, photo.Pas + 1, uDeLaLigne);
                    // R154 (chantier 4, éteinte dans le jeu) : après R100, la ligne se resserre derrière celui qui sort ou couvre.
                    if (enJeu && DefenseCollective.ResserrementEnZone) ResserrerEnZone(enCours, zone, couvreurEnZone);
                    if (bilanDeLaDefense != null)
                    {
                        bilanDeLaDefense.EnZone = true;
                        bilanDeLaDefense.EnJeu = enJeu;
                        bilanDeLaDefense.AvecUnDesigne = RangDuCouvert(enCours, null) >= 0;
                        bilanDeLaDefense.AvecUnCouvreur = couvreurEnZone >= 0;
                    }
                }
            }
            // R256, R257 (lot 43, éteintes dans le jeu) : un adversaire tient le ballon sur l'aile du dernier tiers : la ligne se replie dans la surface, les milieux suivent.
            bool[]? replies = !aLeBallon && !pourLaMiseEnPlace ? LeBlocSeReplie(enCours, e, photo, ub, vb) : null;
            // R258, R259 (lot 44, éteintes dans le jeu) : à la perte du ballon, les plus proches pressent ; un défenseur de devant cadre le porteur qui avance entouré.
            bool[]? pressent = !aLeBallon && !pourLaMiseEnPlace ? LesDefenseursPressent(enCours, e, photo, sens, zone) : null;
            // R97, retouche du 14 : en zone de danger, ballon en jeu, ceux qui ont un rôle et la ligne qui redescend courent.
            bool onCourt = zone.EnZone && !SansLaRetoucheDu14 && !pourLaMiseEnPlace && photo.Ballon.Etat != BallonSurLeTerrain.Mort;

            foreach (CibleEnCours c in enCours)
            {
                // R29 : enfin, toute cible est ramenée dans le terrain.
                double cu = Maths.Borner(c.U, 0.0, _longueur);
                double cv = Maths.Borner(c.V, -_largeur / 2.0, _largeur / 2.0);
                double x = X(sens, cu), y = Y(sens, cv);
                double ex = x - c.Joueur.X, ey = y - c.Joueur.Y;
                // R28 : l'allure. À la mise en place, personne ne court encore : seule la position compte.
                double allure = pourLaMiseEnPlace ? 0.0 : Placement.Allure(c.Rigueur, Maths.Racine(ex * ex + ey * ey), _r);
                double allureDeR28 = allure;
                if (onCourt)
                {
                    // C'est le rôle qui compte, pas le motif (précision 7). « La ligne qui redescend » : uL < uM à ce pas,
                    // et la position réelle du membre est plus haute que uL. a = aR28 + h × (1 − aR28) : un plafond, R8 freine à l'arrivée.
                    bool descend = c.MembreDeLaLigne && uDeLaLigne is double uL && uDuMeneur is double uM && uL < uM && U(sens, c.Joueur.X) > uL;
                    if (c.Role != RoleEnZone.Aucun || descend) allure += zone.H * (1.0 - allure);
                }
                // R151 : le membre de la ligne dont la cible a été baissée (u_M' < u_M) et qui est plus haut qu'elle y court (allure 1).
                if (!pourLaMiseEnPlace && c.MembreDeLaLigne && uDuMeneur is double uRecule && uAvantRecul is double uTenu && uRecule < uTenu
                    && U(sens, c.Joueur.X) > uRecule)
                    allure = 1.0;
                // R256, R257 (lot 43, éteintes dans le jeu) : celui dont la cible a été baissée et qui est plus haut qu'elle y court.
                if (replies != null && replies[c.Indice] && U(sens, c.Joueur.X) > cu) allure = 1.0;
                // R258, R259 (lot 44, éteintes dans le jeu) : celui qui presse ou cadre y court.
                if (pressent != null && pressent[c.Indice]) allure = 1.0;
                // R220 (lot 19, éteinte dans le jeu) : le garde court se coller à son attaquant, en zone de danger ou non.
                if (c.Serree) allure = 1.0;
                // R188 (lot 12, éteinte dans le jeu) : celui dont la place est devant lui la rejoint en courant, selon « soutien ».
                if (aLeBallon && !pourLaMiseEnPlace && Lot12.Soutien)
                    allure = AllureDeSoutien(photo, e, phase, sens, c.Joueur, cu, Maths.Racine(ex * ex + ey * ey), allure);
                // R179, 3 ; R189, 4 : celui qui attaque la surface y court.
                if (c.Motif == ListeDActions.MotifAppelDeSurface) allure = 1.0;
                string motif = c.Motif;
                // R103 : le défenseur battu en retour court et revient derrière le ballon ; après toutes les corrections de son
                // équipe, avant R75 (CiblerLesDefenseursDesignes, plus bas, remplace sa cible s'il est désigné).
                if (!aLeBallon && !pourLaMiseEnPlace)
                {
                    (double ru, double ra, string rm) = Revenir(photo, c, cu, ub, allure);
                    if (ru != cu) { x = X(sens, ru); y = Y(sens, cv); }
                    allure = ra;
                    motif = rm;
                    // R107 : le membre de la ligne passé par le ballon court vers sa place, derrière le ballon ; sa cible ne
                    // change pas. Ballon en jeu seulement ; uB est le point au sol du ballon (sa hauteur ne compte pas).
                    // Seule l'allure change (tour 2 du 2026-12-15) : le motif reste celui de sa cible finale, relu à chaque
                    // pas, parce qu'il dit pourquoi il court (« sprint back to mark, cover », C1). « retour » reste à R103.
                    if (photo.Ballon.Etat != BallonSurLeTerrain.Mort && CourtVersLaLigne(photo, c, sens, ru, U(sens, photo.Ballon.X)))
                    {
                        allure = 1.0;
                        _retoursDeLigneDuPas++;
                    }
                    // R201 (lot 14, éteinte dans le jeu), après R107 : le joueur de champ hors de la ligne, plus haut que le
                    // ballon dans sa moitié de terrain et dont la place est derrière le ballon, revient en courant. Seule
                    // l'allure change ; cible et motif inchangés. Éteinte : R28, et le compteur (g) dit où elle jouerait.
                    if (photo.Ballon.Etat != BallonSurLeTerrain.Mort && AllureDuRetourDefensif(photo, e, c, sens, ru, allureDeR28) is double retour && retour > allure)
                    {
                        _retoursDefensifsDuPas++;
                        if (_lot14.RetourDefensif) allure = retour;
                    }
                }
                // R116 : le numéro de l'adversaire ne suit que le motif « ombre » (une autre règle a pu prendre la main depuis).
                // R220 : le garde resté garde (R103 ne l'a pas repris) dit qui il garde ; la Physique le lit pour R221 (lot 20).
                cibles[c.Indice] = new Cible(x, y, allure, motif, motif == MotifOmbre ? c.Ferme : null, c.Serree && motif == MotifMarquage ? c.Garde : null);
                if (roles != null) roles[c.Indice] = c.Role;
                if (gardes != null) gardes[c.Indice] = c.Garde;
            }
        }
        if (roles != null) _rolesDuPas = roles;
        if (gardes != null) _gardesDuPas = gardes;
        // R29, équipe sans ballon, dernière correction : R75 (le défenseur désigné), à l'étape 2. Pas à la mise en
        // place : poser un joueur sur sa photo n'est pas une décision.
        if (!pourLaMiseEnPlace) CiblerLesDefenseursDesignes(photo, cibles);
        // Lot 15 (éteint dans le jeu) : les joueurs que le plan de remise nomme vont à leur place.
        return AvecLePlan(photo, cibles, pourLaMiseEnPlace);
    }

    /// <summary>
    /// R21 : la position de photo des dix emplacements de champ de l'équipe, dans son repère ; un joueur « posté en P » par une
    /// situation y met P. Pour les cibles du pas, et pour u_L de R119 et R123 (le même calcul).
    /// </summary>
    private (double[] U, double[] V) PositionsDePhoto(PhotoDeLInstant photo, Equipe e, bool aLeBallon, int sens, double ub, double vb)
    {
        var u = new double[TactiqueDeLEquipe.DernierEmplacement + 1];
        var v = new double[TactiqueDeLEquipe.DernierEmplacement + 1];
        for (int k = TactiqueDeLEquipe.PremierEmplacementDeChamp; k <= TactiqueDeLEquipe.DernierEmplacement; k++)
            (u[k], v[k]) = Placement.PositionDePhoto(e.Tactique, aLeBallon, k, ub, vb, _longueur, _largeur);
        foreach (JoueurVu j in photo.Joueurs)
        {
            if (j.Equipe != e.Nom || !EstDeChamp(j)) continue;
            foreach (PosteImpose p in _postes)
                if (p.Equipe == j.Equipe && p.Numero == j.Numero)
                {
                    u[j.Emplacement!.Value] = U(sens, p.X);
                    v[j.Emplacement!.Value] = V(sens, p.Y);
                }
        }
        return (u, v);
    }

    /// <summary>Un joueur de champ que le placement sait placer : pas le gardien, et un emplacement de 2 à 11 dans la tactique.</summary>
    private static bool EstDeChamp(JoueurVu j) =>
        !j.EstGardien && j.Emplacement is int k && k >= TactiqueDeLEquipe.PremierEmplacementDeChamp && k <= TactiqueDeLEquipe.DernierEmplacement;

    private Equipe Trouver(string nom)
    {
        foreach (Equipe e in _equipes)
            if (e.Nom == nom) return e;
        throw new InvalidOperationException($"La Décision ne connaît pas l'équipe « {nom} ».");
    }

    // Notations : u = longueur / 2 + sens × x ; v = −sens × y ; et dans l'autre sens x = sens × (u − longueur / 2) ; y = −sens × v.
    // Le sens est celui de l'équipe dans la photo du pas : il change à la mi-temps.
    private double U(int sens, double x) => _longueur / 2.0 + sens * x;
    private static double V(int sens, double y) => -sens * y;
    private double X(int sens, double u) => sens * (u - _longueur / 2.0);
    private static double Y(int sens, double v) => -sens * v;
}
