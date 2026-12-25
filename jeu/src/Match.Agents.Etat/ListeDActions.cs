using Jeu.Noyau;

namespace Jeu.Match.Agents.Etat;

/// <summary>
/// La liste d'actions entre la Décision et la Physique (plan technique, « La liste d'actions entre la
/// décision et la physique » ; spécification, R87). La Décision écrit ce que le joueur TENTE ; la
/// Physique écrit ce qui se passe. Elles ne se parlent que par ces types.
///
/// Toutes les positions sont dans le repère du terrain du journal, en mètres : origine au centre,
/// x suit la longueur, y la largeur.
/// </summary>
public static class ListeDActions
{
    /// <summary>Les motifs de déplacement de l'étape 1 (R87). Liste fermée, tenue par la spécification.</summary>
    public static readonly IReadOnlyList<string> MotifsEtape1 = new[]
    {
        "placement", "demarquage", "reception", "interception", "ballon_libre", "remise", "gardien", "conduite", "temporisation",
    };

    /// <summary>
    /// Le motif d'un joueur dont le mouvement est dicté par le fichier d'une situation de test (R87, ajout
    /// du 2026-12-10) : une cible et une allure imposées (S01). Il n'est PAS écrit par la Décision : la
    /// boucle le pose en appliquant les impositions. Il n'apparaît jamais dans un match.
    /// </summary>
    public const string MotifImpose = "impose";

    /// <summary>R179 (lot « jeu ouvert ») : le motif du joueur qui attaque la surface adverse (premier poteau, retrait, second poteau).</summary>
    public const string MotifAppelDeSurface = "appel_surface";

    /// <summary>R190 (lot 12) : le motif du joueur qui se montre entre la ligne défensive et la ligne du milieu adverses. R189 (arriver de la deuxième ligne) écrit « appel_surface », comme R179.</summary>
    public const string MotifEntreLesLignes = "entre_les_lignes";

    /// <summary>Les motifs ajoutés par l'étape 2 (R87). Ils n'existent pas tant que l'étape 2 n'est pas construite (R89).</summary>
    public static readonly IReadOnlyList<string> MotifsEtape2 = new[]
    {
        "cadrage", "coupe_ligne", "pressing", "alignement", "marquage", "couverture", "elimine", "fermeture_axe", "anticipation", "retour",
        // Cycle 2.6, lot 1 (R116, 2026-12-16) : le joueur posé sur une ligne de passe (ombre de couverture).
        "ombre",
        // Cycle 2.6, lot 2 (R125, 2026-12-16) : le membre de la ligne ramené près de son voisin pendant une sortie.
        "resserrement",
        // Chantier 2 (R138, 2026-12-20) : le gardien qui ferme sur le porteur, le gardien qui sort sur un ballon libre.
        ModeleDuTir.MotifFermetureDuGardien, ModeleDuTir.MotifSortieDuGardien,
        // Chantier 4 (R152, 2026-12-21) : le défenseur désigné qui, couvert ou dernier, va au contact en zone de danger.
        "engagement",
        // Lot « jeu ouvert » (R179, 2026-12-22) : le joueur qui attaque la surface quand un partenaire tient le ballon sur l'aile.
        MotifAppelDeSurface,
        // Lot 12 (R190, 2026-12-22) : le joueur qui se montre entre les lignes adverses.
        MotifEntreLesLignes,
    };

    /// <summary>
    /// Ceux des motifs de l'étape 2 dont la règle est construite, et que la Physique accepte donc : les trois
    /// options du défenseur désigné (R75, R76), depuis la tâche 2.2a2 ; l'alignement, le marquage et la
    /// couverture (R77, R78, R79), depuis la tâche 2.2b ; la fermeture de l'axe (R100), depuis le 2026-12-13 ; l'anticipation d'une passe (R104), depuis la tâche 2.2i (2026-12-14) ; l'élimination (R84), depuis la tâche 2.3a ; le retour du défenseur battu (R103), depuis la tâche 2.3c ; l'ombre de couverture (R116), depuis le cycle 2.6, lot 1 ; le resserrement de la ligne (R125), depuis le cycle 2.6, lot 2. Les autres restent refusés (R89).
    /// </summary>
    public static readonly IReadOnlyList<string> MotifsEtape2Construits = new[]
    {
        "cadrage", "coupe_ligne", "pressing", "alignement", "marquage", "couverture", "fermeture_axe", "anticipation", MotifElimine, MotifRetour,
        // Cycle 2.6, lot 1 : R116 construite (éteinte par défaut : le motif n'apparaît que lot allumé).
        "ombre",
        // Cycle 2.6, lot 2 : R125 construite (éteinte par défaut : le motif n'apparaît que règle allumée).
        "resserrement",
        // Chantier 2 : R138 construite (éteinte par défaut : les deux motifs n'apparaissent que règle allumée).
        ModeleDuTir.MotifFermetureDuGardien, ModeleDuTir.MotifSortieDuGardien,
        // Chantier 4 : R152 construite (éteinte par défaut : le motif n'apparaît que règle allumée).
        "engagement",
        // Lot « jeu ouvert » : R179 construite (éteinte par défaut : le motif n'apparaît que règle allumée).
        MotifAppelDeSurface,
        // Lot 12 : R190 construite (éteinte par défaut : le motif n'apparaît que règle allumée).
        MotifEntreLesLignes,
    };

    /// <summary>Le motif du défenseur battu qui revient côté but (R103, tâche 2.3c), écrit par la Décision.</summary>
    public const string MotifRetour = "retour";

    /// <summary>
    /// Le motif d'un joueur éliminé par un duel au sol (R84, tâche 2.3a) : c'est la Physique qui l'écrit, du pas du duel
    /// au dernier pas de l'élimination ; la Décision ne l'écrit pas. Sa règle est construite (R89), mais écrit par une
    /// Décision il est refusé et compté (ControleDesActions, retouche du 2026-12-15 demandée par le CTO).
    /// </summary>
    public const string MotifElimine = "elimine";

    /// <summary>Les gestes que seul le porteur du ballon peut tenter (R87).</summary>
    public static readonly IReadOnlyList<string> GestesDuPorteur = new[]
    {
        "PASSER", "TIRER", "CONDUIRE", "TEMPORISER", "DEGAGER", "CENTRER",
    };

    public const string Controler = "CONTROLER";
    public const string Arreter = "ARRETER";

    public const string Dribbler = "DRIBBLER";
    public const string Tacler = "TACLER";
    public const string DisputerDeLaTete = "DISPUTER_DE_LA_TETE";

    /// <summary>
    /// Les gestes de l'étape 2 (R87). Depuis la tâche 2.1 ils sont acceptés par le contrôle des actions. Depuis les
    /// tâches 2.3a et 2.3b, la Physique résout TACLER et DRIBBLER (duel au sol, faute) ; depuis la tâche 2.3c, la Décision les écrit (R80, R47) ; DISPUTER_DE_LA_TETE reste sans
    /// effet jusqu'à la tâche 2.4 (duel aérien).
    /// </summary>
    public static readonly IReadOnlyList<string> GestesEtape2 = new[] { Dribbler, Tacler, DisputerDeLaTete };

    /// <summary>Le paramètre « adversaire » de DRIBBLER et de TACLER (R87) : le numéro de l'adversaire visé.</summary>
    public const string ParametreAdversaire = "adversaire";

    /// <summary>
    /// Le paramètre « repli » de TIRER (R113, 2026-12-15) : « oui » si la Décision a retenu le tir par R113 (tir de loin,
    /// faute de mieux), « non » s'il est retenu par sa note (R49). La Physique le recopie dans le champ « repli » de la ligne
    /// « tir » ; elle n'en tire aucun effet. Absent quand R113 est éteinte.
    /// </summary>
    public const string ParametreRepli = "repli", RepliOui = "oui", RepliNon = "non";

    /// <summary>
    /// Les paramètres de TIRER du chantier 2 (R134, R133, R132 ; 2026-12-20). « vise_but » existait : [y ; hauteur] du
    /// point visé. « vitesse » : la vitesse de la frappe, en mètres par seconde, non arrondie (R134 ; une situation de test
    /// l'impose aussi). « p_estime » : la chance que le porteur donne à son tir (R133), que la Physique recopie dans la
    /// ligne « tir » sans en tirer aucun effet. « pied_du_tir » : « fort » ou « faible », écrit seulement par une
    /// situation de test ; il passe alors avant le pied que R132 déduit de la photo.
    /// </summary>
    public const string ParametreViseBut = "vise_but", ParametreVitesse = "vitesse", ParametrePEstime = "p_estime", ParametrePiedDuTir = "pied_du_tir";

    /// <summary>
    /// R162 (lot de corrections du diagnostic, 2026-12-21), situations de test seulement (S107) : le paramètre facultatif
    /// « lecture_du_gardien » d'un TIRER forcé, « bon » ou « mauvais », impose le côté que le gardien adverse lit avant la
    /// frappe. Le tirage de la lecture est fait quand même (le flux « physique » ne dépend de rien) ; seul son effet est
    /// remplacé. Les mêmes mots que le champ « lecture » de la ligne « tir ».
    /// </summary>
    public const string ParametreLectureDuGardien = "lecture_du_gardien", LectureBonne = "bon", LectureMauvaise = "mauvais";

    /// <summary>
    /// R187 (lot 12, 2026-12-22), situations de test seulement : le paramètre facultatif « point_de_zone » d'un TIRER forcé
    /// dont la visée est laissée au tireur (« vise_but » null) : 0, 1 ou 2, le point de la zone choisie (par v croissant
    /// dans le repère du tireur). Absent : <see cref="PointDeZoneParDefaut"/>, le milieu de la zone. Aucun tirage : dans
    /// un match, c'est le flux « decision » qui tire ce point.
    /// </summary>
    public const string ParametrePointDeZone = "point_de_zone";
    public const int PointDeZoneParDefaut = 1;

    /// <summary>
    /// Le paramètre « agressivite » de TACLER (R80, R87, ajout du 2026-12-11) : un cran entier, de
    /// <see cref="AgressiviteMin"/> à <see cref="AgressiviteMax"/>. La Physique ne lit pas la tactique :
    /// c'est le geste qui lui porte l'agressivité, cran = 3 + 2 × A. Les bornes sont celles de l'échelle
    /// des crans de l'éditeur de tactiques, pas des valeurs d'équilibrage.
    /// </summary>
    public const string ParametreAgressivite = "agressivite";
    public const int AgressiviteMin = 1;
    public const int AgressiviteMax = 5;

    /// <summary>
    /// Le nombre de tirages imposés qu'un geste de duel au sol peut porter dans une situation de test
    /// (« Vocabulaire ajouté pour les gestes forcés de l'étape 2 ») : deux pour TACLER (U du flux
    /// « arbitre », R82, puis U du flux « physique », R83), un pour DRIBBLER (U du flux « physique », R83).
    /// Ce sont des tirages uniformes entre 0 et 1, pas des z. Rien pour les autres gestes : leurs tirages
    /// imposés restent z1 et z2 (S42).
    /// </summary>
    public static int? TiragesDUnDuel(string geste) => geste == Tacler ? 2 : geste == Dribbler ? 1 : null;

    /// <summary>Tous les gestes de l'étape 1, dans l'ordre du tableau de R87.</summary>
    public static IReadOnlyList<string> GestesEtape1 { get; } = GestesDuPorteur.Append(Controler).Append(Arreter).ToArray();
}

/// <summary>
/// Le déplacement voulu, toujours présent dans une intention : la cible, l'allure (part de la vitesse
/// maximale, de 0 à 1) et le motif. Le motif ne change rien à la physique : il est écrit dans la trame.
/// « Motif » ne vaut « null » que pour un joueur qui ne décide rien (figé par une situation), et
/// alors l'allure vaut 0.
/// « SansFreinage » (ajouté à la tâche 1.4a, reprise 1 du CTO) : la « course sans freinage » de R8,
/// demandée par la course au ballon (R57) vers un ballon au sol, et vers un ballon en l'air quand le joueur
/// estime arriver après lui (il l'« attaque », tâche 2.1d) ; s'il estime arriver avant, il l'« attend » et
/// court avec le freinage (tâche 2.1c). Le joueur ne prépare pas son arrêt : sa vitesse voulue est
/// le plus petit de son plafond et de distance / durée du pas ; il arrive lancé. Faux par défaut :
/// tout déplacement écrit avant cette option garde son freinage.
/// « LigneFermeeDe » (cycle 2.6, lot 1, R116, 2026-12-16) : pour le motif « ombre » seulement, le numéro de l'adversaire
/// dont le joueur ferme la ligne de passe ; rien sinon. La Physique ne le lit pas : il ne sert qu'à la trame (champ
/// « ferme_la_ligne_de », absent hors du motif « ombre », pour que l'empreinte ne change pas quand le lot est éteint).
/// « Garde » (lot 20, R221, 2026-12-25) : pour le garde de R220 seulement (motif « marquage »), le numéro de l'attaquant
/// qu'il garde ; rien sinon. La Physique ne le lit que pour R221 (qui dispute la réception) ; il n'entre ni dans la
/// trame ni dans le journal : les empreintes de R220 ne changent pas.
/// </summary>
public sealed record Deplacement(double CibleX, double CibleY, double Allure, string? Motif, bool SansFreinage = false, int? LigneFermeeDe = null, int? Garde = null);

/// <summary>
/// Un geste tenté (au plus un par intention). « Parametres » : ce que le geste précise (R87), un objet
/// dont les points sont dans le repère du terrain. « Erreur » : « tiree » (cas normal), « sans_erreur »
/// ou « imposee » (situations de test seulement) ; « Tirages » : z1 et z2 quand l'erreur est imposée.
/// Les tirages imposés voyagent avec le geste : la Physique les emploiera au lieu de tirer.
/// Pour un duel au sol (tâche 2.1), « Tirages » porte des tirages uniformes entre 0 et 1 et non des z :
/// deux pour TACLER, un pour DRIBBLER (<see cref="ListeDActions.TiragesDUnDuel"/>). Depuis les tâches 2.3a et 2.3b,
/// la Physique les emploie au lieu de tirer (DuelsAuSol.cs), et ne prend alors rien dans le flux.
/// </summary>
public sealed record Geste(string Nom, Valeur Parametres, string Erreur = Geste.ErreurTiree, IReadOnlyList<double>? Tirages = null)
{
    public const string ErreurTiree = "tiree";
}

/// <summary>Ce qu'un joueur tente à un pas : un déplacement (toujours) et un geste (au plus un). Une tentative, jamais un résultat.</summary>
public sealed record Intention(Deplacement Deplacement, Geste? Geste)
{
    /// <summary>
    /// L'intention d'un joueur qui ne décide rien : rester où il est, à l'allure 0, sans motif ni geste.
    /// C'est celle d'un joueur figé (spécification, « Conventions communes »).
    /// </summary>
    public static Intention NeRienFaire(JoueurVu joueur) => new(new Deplacement(joueur.X, joueur.Y, 0.0, null), null);
}
