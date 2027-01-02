using Jeu.Match.Agents.Decision;
using Jeu.Match.Agents.Etat;
using Jeu.Match.Agents.Physique;
using Jeu.Match.Contrat;
using Jeu.Noyau;

namespace Jeu.Match.Agents;

/// <summary>
/// La règle R88 appliquée à une tactique : les chemins des réglages présents qu'un moteur ne lit pas,
/// triés, sans doublon. Elle vit dans le module Données (tâche 1.0c), que ce moteur n'a pas le droit
/// d'appeler (plan, « Modules ») : la commande, qui relie les modules, la lui passe à sa construction.
/// </summary>
public delegate IReadOnlyList<string> ReglesR88(Valeur reglagesTactiques, IReadOnlyCollection<string> curseursLus, IReadOnlyCollection<string> consignesLues);

/// <summary>
/// LE MOTEUR À AGENTS, VERSION 2 (version 1 : tâches 1.1 à 1.4c2 ; version 2 depuis la fin de la tâche 2.4, l'étape 2 construite). La boucle du match, et rien d'autre : à chaque
/// pas, les déplacements datés d'une situation de test, la décision des joueurs sur la même photo, les
/// impositions de la situation, puis la physique (plan technique, module Match.Agents ; spécification, R1).
///
/// Ce que le moteur fait. Il joue un match complet (entrée sans « depart », tâche 1.4c2) : deux périodes ;
/// à l'ouverture de chacune les vingt-deux joueurs sont posés d'office sur leur cible de coup d'envoi (R5),
/// puis la période dure jusqu'à ce que la Physique la dise finie (R4) ; le match s'arrête après le
/// « fin_de_periode » de la seconde. Il joue aussi les situations de test (entrée avec « depart »), pendant
/// la durée qu'elles écrivent. Dans les deux cas : les joueurs se placent selon la tactique, le ballon et
/// la possession (tâche 1.3) ; le ballon se joue : passes, contrôles, interceptions, hors-jeu, sorties,
/// ballon mort et remises (1.4a), tirs, contres, arrêts et prise du gardien provisoire (1.4b) ; le porteur
/// choisit lui-même son geste, le gardien provisoire suit le ballon devant son but et relance, le tireur
/// d'une remise la joue, et la phase arrêtée est annoncée (1.4c1, module Match.Agents.Decision).
///
/// Ce qu'il ne fait pas encore, et refuse en le disant : les interventions en cours de match. La défense
/// arrive par l'étape 2 : depuis les tâches 2.3a et 2.3b, la Physique résout un duel au sol et une faute ; depuis la tâche
/// 2.3c, la Décision écrit elle-même les gestes TACLER (R80, R102) et DRIBBLER (R47).
///
/// Aucun fichier, aucune horloge, aucun affichage : tout arrive par l'entrée, tout sort par le journal.
/// Le hasard passe par les trois flux de la graine (R3) : « decision » (le bruit des notes du porteur,
/// R48), « physique » (erreurs d'exécution, contrôles, égalités, rebonds), « arbitre » (étape 2).
/// </summary>
public sealed class MoteurAgents : IMoteurDeMatch
{
    public const string NomDuMoteur = "agents";

    /// <summary>
    /// Dix pas par seconde (spécification R1 ; doc, chapitre 7). Une constante du moteur, pas une valeur
    /// d'équilibrage : la changer change toutes les empreintes (décision du CTO, 2026-12-10). Elle n'est
    /// donc pas dans agents.json.
    /// </summary>
    public const int PasParSeconde = 10;

    public const string FluxDecision = "decision";
    public const string FluxPhysique = "physique";
    public const string FluxArbitre = "arbitre";
    /// <summary>Lot 50 (R271) : le flux du tirage du dribble, à part des trois autres : un tirage de plus ne décale aucun d'eux, et le match reste celui de la base jusqu'au premier dribble que R271 fait jouer.</summary>
    public const string FluxDuDribble = "dribble";

    private static readonly string[] Aucun = Array.Empty<string>();

    private readonly ReglesR88 _r88;
    private readonly IDecision? _decision;
    private readonly Func<PhotoDeLInstant, IReadOnlyList<AnnonceDeDesignation>>? _designationsDEssai;

    /// <summary>
    /// « r88 » : la règle R88 de Données, passée par la commande. « decision » : une Décision d'essai, pour
    /// les tests de la boucle ; elle prend alors la place de la vraie (module Match.Agents.Decision), qui
    /// est construite à chaque match et sert dans tous les cas à l'en-tête (zones, lignes).
    /// « designationsDEssai » : pour les tests de la boucle seulement ; à chaque pas où la vraie Décision se
    /// prépare, ses annonces de désignation sont remplacées par celles-ci (la fonction voit la photo du pas).
    /// </summary>
    public MoteurAgents(ReglesR88 r88, IDecision? decision = null, Func<PhotoDeLInstant, IReadOnlyList<AnnonceDeDesignation>>? designationsDEssai = null)
    {
        _r88 = r88;
        _decision = decision;
        _designationsDEssai = designationsDEssai;
    }

    public string Nom => NomDuMoteur;
    /// <summary>
    /// Plan technique, tâche 2.4 : à la fin de la tâche 2.4 (R112 codée), le numéro de version passe à 2. Il n'entre pas
    /// dans l'empreinte d'un match (elle ne porte que sur les trames et les événements) : seul l'en-tête change.
    /// </summary>
    public int Version => 2;

    /// <summary>
    /// Le moteur est à l'étape 2 du plan (défense, duels au sol et aériens, tacle, jeu de tête), déclarée à la fin de la tâche
    /// 2.4 (plan technique). La commande « lot » compte désormais les tests de l'étape 2 dans « N verts sur M ».
    /// </summary>
    public int? EtapeDuMoteur => 2;

    /// <summary>Les 193 valeurs du fichier : Données les exige toutes. Celles qu'aucun mécanisme ne demande sont déclarées non lues dans l'en-tête.</summary>
    public IReadOnlyList<string> ReglagesDemandes => NomsDesReglages.Tous;

    /// <summary>
    /// Les curseurs de rôle et les consignes que ce moteur lit vraiment : ceux du placement (tâche 1.3) et
    /// ceux de la décision du porteur (tâche 1.4c1), déclarés par la Décision. R88 déclare tous les autres non lus.
    /// </summary>
    public IReadOnlyCollection<string> CurseursLus => DecisionDesJoueurs.CurseursLus;
    public IReadOnlyCollection<string> ConsignesLues => DecisionDesJoueurs.ConsignesLues;

    /// <summary>Les chemins R88 lus : les photos, les consignes du bloc et de la largeur, et les deux curseurs du placement dans les rôles où ils ont un sens.</summary>
    public IReadOnlyList<string> ReglagesTactiquesLus { get; } = new[]
    {
        "photos",
        "consignes.bloc.compacite", "consignes.bloc.hauteur", "consignes.bloc.hauteur_ligne", "consignes.progression.largeur",
        "roles.attaque_placee.rayon_liberte", "roles.defense.rigueur_replacement", "roles.relance.rayon_liberte",
        // Tâche 1.4c1 : la décision du porteur, dans les deux rôles de l'équipe en possession (R19).
        "consignes.dernier_tiers.tirs_de_loin", "consignes.relance.type",
        "roles.attaque_placee.centre", "roles.attaque_placee.conduite", "roles.attaque_placee.longueur_passe",
        "roles.attaque_placee.risque_passe", "roles.attaque_placee.tir",
        "roles.relance.centre", "roles.relance.conduite", "roles.relance.longueur_passe",
        "roles.relance.risque_passe", "roles.relance.tir",
        // Tâche 2.2a2 : le défenseur désigné (R75, R76), dans le rôle de l'équipe sans ballon.
        "roles.defense.effort_pressing",
        // Tâche 2.3c : le tacle (R80 : agressivité du rôle défense et consigne du bloc) et le dribble (R47, rôles de l'équipe en possession).
        "consignes.bloc.agressivite_tacles", "roles.attaque_placee.dribble", "roles.defense.agressivite_duel", "roles.relance.dribble",
    };

    /// <summary>
    /// Vide : pour ce moteur, la tactique est lue entièrement par Données (format de la spécification),
    /// et les non-lus sont calculés sur la tactique reçue, par R88.
    /// </summary>
    public IReadOnlyList<string> ReglagesTactiquesConnusNonLus => Aucun;

    /// <summary>
    /// Les compteurs hors journal de la course au ballon (R57, variante 2.1e) du dernier match ou de la dernière situation
    /// joués par ce moteur ; rien avant le premier. Ils ne sont complets qu'une fois toutes les lignes du journal lues.
    /// Le journal ne les contient pas : ils servent à mesurer un lot (commande « lot »), rien d'autre.
    /// </summary>
    public CompteursDeLaCourseAuBallon? CompteursDeCourse { get; private set; }

    /// <summary>
    /// R114 (2026-12-15, point 102) : les compteurs hors journal des duels au sol (les tacles sans objet) du dernier match ou
    /// de la dernière situation joués par ce moteur ; rien avant le premier. Complets une fois toutes les lignes lues.
    /// </summary>
    public CompteursDesDuelsAuSol? CompteursDesDuels { get; private set; }

    /// <summary>
    /// Les notes du porteur (outil de mesure du 2026-12-15) : s'il est posé avant le match, il reçoit, à chaque décision du
    /// porteur, les notes de toutes les options évaluées et le choix (DecisionDesJoueurs.ObservateurDesNotes). Rien n'en
    /// passe dans le journal : l'empreinte est la même avec ou sans lui. Posé par la commande « match » avec l'option
    /// « --notes-du-porteur », qui écrit ces notes dans un fichier à part. Sans effet avec une Décision d'essai.
    /// </summary>
    public Action<DecisionNotee>? NotesDuPorteur { get; set; }

    /// <summary>
    /// Tests seulement (tâche 2.2, étape 3) : vrai, la course au ballon (R57) n'applique pas le filtre « avant le receveur ».
    /// Le test de non-régression rejoue ainsi la règle d'avant (avec chasse.k_interception = 10 et controle.rayon_surpris
    /// = 1,0) sans toucher au fichier de réglages : le filtre est une règle, pas un réglage. Le jeu ne s'en sert jamais.
    /// </summary>
    public bool SansFiltreAvantLeReceveur { get; init; }

    /// <summary>
    /// Tests seulement (tâche 2.2f, test de non-régression) : vrai, le porteur lit la fermeture d'une ligne de passe à
    /// l'ancienne, en mètres, au lieu de la lire au temps. Le jeu ne le règle jamais.
    /// </summary>
    public bool LigneDePasseALAncienne { get; init; }

    /// <summary>
    /// Tests seulement (correction du 2026-12-15, « lecture du passeur », test (a) de non-régression) : vrai, le porteur
    /// lit la fermeture d'une ligne jusqu'à l'arrivée D, sur les Q_k, sans terme de réception, et le défenseur de R104 lit
    /// son retard à la coupe sur les Q_k, comme avant la correction (DecisionDesJoueurs.LectureDuPasseurJusquaD). Hors du
    /// fichier de réglages. Le jeu ne le règle jamais.
    /// </summary>
    public bool LectureDuPasseurJusquaD { get; init; }

    /// <summary>
    /// Tests seulement (tâche 2.2g, tests 4 et 6 sous R59) : U et z imposés au premier contrôle avec tirage d'une
    /// situation ; ils passent devant ceux que la situation écrit elle-même. Le jeu ne s'en sert jamais, et un match
    /// complet ne les lit pas.
    /// </summary>
    public (double U, double Z)? TiragesDuPremierControle { get; init; }

    /// <summary>
    /// Tests seulement (tâche 2.2g, test de non-régression) : s'il est donné, le contrôle se joue comme avant la tâche
    /// 2.2g, avec les sept anciennes valeurs que le test fournit (PhysiqueDuPas.ControleALAncienne). Le jeu ne le règle jamais.
    /// </summary>
    public PhysiqueDuPas.ControleDAvant? ControleALAncienne { get; init; }

    /// <summary>
    /// Tests seulement (tâche 2.2h, test de non-régression) : vrai, le partenaire visé par une passe attend sa réaction
    /// comme les autres joueurs, comme avant la tâche 2.2h (PhysiqueDuPas.ViseAttendALAncienne). Le jeu ne le règle jamais.
    /// </summary>
    public bool ReceveurViseALAncienne { get; init; }

    /// <summary>
    /// Tests seulement (tâche « protéger l'axe », 2026-12-13, test de non-régression) : vrai, R97 à R101 ne jouent pas,
    /// comme avant la tâche (DecisionDesJoueurs.SansProtectionDeLAxe). Le jeu ne le règle jamais : pour comparer en
    /// match, c'est « axe.distance_danger » à 0 dans le fichier de réglages.
    /// </summary>
    public bool SansProtectionDeLAxe { get; init; }

    /// <summary>
    /// Tests seulement (retouche du 2026-12-14 de « protéger l'axe », précision 9) : vrai, tout ce qui est daté du 14
    /// est éteint (DecisionDesJoueurs.SansLaRetoucheDu14) : c'est le moteur du 13, à l'empreinte près. Le jeu ne le
    /// règle jamais. Une situation de test peut l'éteindre elle-même (clé « regles_eteintes », variantes « sans-prise »).
    /// </summary>
    public bool SansLaRetoucheDeLAxeDu14 { get; init; }

    /// <summary>
    /// Tests seulement (tâche 2.2i, « anticiper une passe », test de non-régression) : vrai, R104 et R105 ne jouent pas
    /// (DecisionDesJoueurs.SansAnticipation) : aucune lecture, aucun tirage, aucune marque ; c'est le moteur d'avant la
    /// tâche, à l'empreinte près. Hors du fichier de réglages. Le jeu ne le règle jamais. Une situation de test peut
    /// l'éteindre elle-même (clé « regles_eteintes », variantes « sans-anticipation »).
    /// </summary>
    public bool SansAnticipation { get; init; }

    /// <summary>
    /// Tests seulement (tâches 2.3a et 2.3b, interrupteur de non-régression) : vrai, les duels au sol et les fautes ne
    /// jouent pas (PhysiqueDuPas.DuelsAuSol) : TACLER et DRIBBLER sont acceptés et sans effet, comme à la tâche 2.1.
    /// Hors du fichier de réglages. Le jeu ne le règle jamais. Tant que la Décision n'écrit ni TACLER ni DRIBBLER (avant la
    /// tâche 2.3c), un match joue de même avec ou sans lui.
    /// </summary>
    public bool SansDuelsAuSol { get; init; }

    /// <summary>
    /// Tests seulement (tâche 2.3c, interrupteur de non-régression) : vrai, la Décision ne tacle ni ne dribble, ne retarde
    /// pas, et le défenseur battu ne revient pas (R80, R102, R47, R103 éteintes ; DecisionDesJoueurs.SansTacleNiDribble) :
    /// c'est le moteur d'avant la tâche, à l'empreinte près. Hors du fichier de réglages. Le jeu ne le règle jamais.
    /// </summary>
    public bool SansTacleNiDribble { get; init; }

    /// <summary>
    /// Tests seulement (R106 et R107, 2026-12-15, interrupteur de non-régression) : vrai, le défenseur désigné dépassé n'est
    /// plus remplacé (ni rang, ni cas (e), ni couvreur écarté) et la ligne passée par le ballon ne court pas
    /// (DecisionDesJoueurs.SansCompensation) : c'est le moteur d'avant, à l'empreinte près. Hors du fichier de réglages. Le
    /// jeu ne le règle jamais. SansTacleNiDribble les éteint aussi. Une situation de test peut l'éteindre elle-même (clé
    /// « regles_eteintes », variantes « sans-compensation »).
    /// </summary>
    public bool SansCompensation { get; init; }

    /// <summary>
    /// Tests seulement (R115, 2026-12-15, interrupteur de non-régression) : vrai, le défenseur qui sort sur le porteur se
    /// choisit comme avant R115 (R75 et R106 : rang « non dépassé », cas (e) de R106, couvreur écarté à la période)
    /// (DecisionDesJoueurs.SansAccesAuPointDeCadrage) : c'est le moteur d'avant, à l'empreinte près. Hors du fichier de
    /// réglages. Le jeu ne le règle jamais. SansTacleNiDribble ne l'éteint pas : un test qui veut le moteur d'avant la tâche
    /// 2.3c empile les deux. Une situation de test peut l'éteindre elle-même (clé « regles_eteintes », nom
    /// « acces_au_point_de_cadrage » : variantes « sans-regle », « s57-sans-compensation », « s62-sans-compensation »).
    /// </summary>
    public bool SansAccesAuPointDeCadrage { get; init; }

    /// <summary>
    /// Tests seulement (tâche 2.4, R85, interrupteur de non-régression) : vrai, pas de duel aérien (PhysiqueDuPas.DuelAerien).
    /// Hors du fichier de réglages ; le jeu ne le règle jamais. Une situation peut l'éteindre (clé « regles_eteintes », nom
    /// « duel_aerien »). Les cinq interrupteurs du jeu de tête (R85, R108 à R112) s'empilent ; tous vrais : le moteur d'avant la tâche 2.4.
    /// </summary>
    public bool SansDuelAerien { get; init; }

    /// <summary>
    /// Tests seulement (tâche 2.4, R108) : vrai, les joueurs envoyés à un ballon disputé vont au point de chute, choisis par
    /// R57 seule (PhysiqueDuPas.PointDeTete). Une situation peut l'éteindre (nom « point_de_tete »).
    /// </summary>
    public bool SansPointDeTete { get; init; }

    /// <summary>Tests seulement (tâche 2.4, R109) : vrai, pas de tête sans duel (PhysiqueDuPas.TeteSansDuel). Nom dans une situation : « tete_sans_duel ».</summary>
    public bool SansTeteSansDuel { get; init; }

    /// <summary>
    /// Tests seulement (tâche 2.4, R110 et R111) : vrai, toute tête est une remise (R86), même devant son but
    /// (PhysiqueDuPas.DegagementDeLaTete). Nom dans une situation : « degagement_de_la_tete ».
    /// </summary>
    public bool SansDegagementDeLaTete { get; init; }

    /// <summary>
    /// Tests seulement (tâche 2.4, R112, interrupteur de non-régression) : vrai, personne ne couvre le joueur envoyé au duel
    /// aérien (DecisionDesJoueurs.SansCouvertureDuDuel) : le moteur d'avant R112, R85 et R108 à R111 allumées, à l'empreinte
    /// près. Hors du fichier de réglages ; le jeu ne le règle jamais. Nom dans une situation : « couverture_du_duel ».
    /// </summary>
    public bool SansCouvertureDuDuel { get; init; }

    /// <summary>
    /// Tests seulement (R113, « tirer de loin, faute de mieux », interrupteur de non-régression) : vrai, le porteur ne retient
    /// jamais le tir par R113 et la ligne « tir » n'a pas de champ « repli » (DecisionDesJoueurs.SansTirDeRepli,
    /// PhysiqueDuPas.RepliDuTir) : le moteur d'avant R113, à l'empreinte près. Hors du fichier de réglages ; le jeu ne le règle
    /// jamais. Nom dans une situation : « tir_de_repli ». Il n'est pas dans SansJeuDeTete (une règle de l'attaque, pas du jeu
    /// de tête) : un test qui veut le moteur d'avant la tâche 2.4 empile les deux.
    /// </summary>
    public bool SansTirDeRepli { get; init; }

    /// <summary>
    /// Tests seulement (tâche 2.4) : vrai, les cinq interrupteurs du jeu de tête d'un coup (SansDuelAerien, SansPointDeTete,
    /// SansTeteSansDuel, SansDegagementDeLaTete, SansCouvertureDuDuel) : le moteur d'avant la tâche 2.4. Les tests de
    /// non-régression des tâches antérieures l'empilent sur leur propre interrupteur, comme SansAccesAuPointDeCadrage depuis
    /// R115. Il n'existe que pour l'écriture : chaque règle garde son interrupteur, qu'on peut toujours éteindre seule.
    /// </summary>
    public bool SansJeuDeTete
    {
        get => SansDuelAerien && SansPointDeTete && SansTeteSansDuel && SansDegagementDeLaTete && SansCouvertureDuDuel;
        init { SansDuelAerien = value; SansPointDeTete = value; SansTeteSansDuel = value; SansDegagementDeLaTete = value; SansCouvertureDuDuel = value; }
    }

    /// <summary>
    /// R115, retouche du tour 2 du 2026-12-15 (va-et-vient), ÉTEINTE PAR DÉFAUT (décision de Raphaël du 15 : sur un match
    /// elle fait monter les allers-retours, 84 → 136 pour la graine 42, et les cadreurs dépassés, 14,9 % → 25,9 %) : faux,
    /// R115 joue telle que codée le 15 ; vrai, la retouche joue (DecisionDesJoueurs.AvecRetoucheDuVaEtVient). Sans effet
    /// quand R115 est éteinte. Hors du fichier de réglages ; le jeu ne l'allume jamais. Qui l'allume : un test, l'option
    /// --avec-retouche-du-va-et-vient de « ./simu match » (réglable après la construction, comme NotesDuPorteur, d'où le
    /// « set »), ou une situation (clé « regles_allumees », nom « retouche_du_va_et_vient » : S64). Il remplace
    /// l'interrupteur SansRetoucheDuVaEtVient du tour 2, retiré.
    /// </summary>
    public bool AvecRetoucheDuVaEtVient { get; set; }

    /// <summary>
    /// Cycle 2.6, lot 1 (R116 à R118, fermeture des lignes, 2026-12-16), ÉTEINTES PAR DÉFAUT (point B de la spécification :
    /// Raphaël les allume pour le match après avoir regardé S65 à S70) : un interrupteur par règle. R116, l'ombre de
    /// couverture ; R117, le partage des menaces ; R118, pas de doublon. R117 sans R116, R118 sans R116 ou sans R117 n'ont aucun
    /// effet. Toutes éteintes : rien ne se calcule, les empreintes sont celles d'avant. Hors du fichier de réglages ; le jeu ne
    /// les allume pas. Qui les allume : un test, l'option --avec-fermeture-des-lignes de « ./simu match » (les trois, pour ce
    /// match seulement ; réglables après la construction, d'où le « set »), ou une situation (clé « regles_allumees », noms
    /// « ombre_de_couverture », « repartition_des_lignes », « lignes_deja_fermees »).
    /// </summary>
    public bool AvecOmbreDeCouverture { get; set; }

    /// <summary>R117 (cycle 2.6, lot 1), éteinte par défaut : voir <see cref="AvecOmbreDeCouverture"/>.</summary>
    public bool AvecRepartitionDesLignes { get; set; }

    /// <summary>R118 (cycle 2.6, lot 1), éteinte par défaut : voir <see cref="AvecOmbreDeCouverture"/>.</summary>
    public bool AvecLignesDejaFermees { get; set; }

    /// <summary>Les trois règles du lot 1 d'un coup (R116 à R118) : pour l'écriture seulement ; chacune garde son interrupteur.</summary>
    public bool AvecFermetureDesLignes
    {
        get => AvecOmbreDeCouverture && AvecRepartitionDesLignes && AvecLignesDejaFermees;
        set { AvecOmbreDeCouverture = value; AvecRepartitionDesLignes = value; AvecLignesDejaFermees = value; }
    }

    /// <summary>
    /// Cycle 2.6, lot 2 (R119 à R125, sortir ou tenir, 2026-12-16), ÉTEINTES PAR DÉFAUT (point G de la spécification : Raphaël
    /// les allume pour le match après avoir regardé S71 à S78) : un interrupteur par règle (DecisionDesJoueurs, mêmes noms).
    /// R119, sortir seulement couvert ; R120, l'angle de sortie ; R121, le couvreur au point ; R122, la ligne se partage les
    /// attaquants ; R123, la profondeur de sortie ; R124, l'approche freinée ; R125, la ligne se resserre. Les sept sont
    /// indépendantes. Toutes éteintes : aucune ne se calcule, les empreintes sont celles d'avant. Hors du fichier de réglages ; le
    /// jeu ne les allume pas. Qui les allume : un test, l'option --avec-sortir-ou-tenir de « ./simu match » (les sept, pour ce
    /// match seulement ; réglables après la construction, d'où le « set »), ou une situation (clé « regles_allumees », noms
    /// « sortie_couverte », « angle_de_sortie », « couvreur_au_point », « partage_de_la_ligne », « profondeur_de_sortie »,
    /// « approche_freinee », « resserrement_de_la_ligne »).
    /// </summary>
    public bool AvecSortieCouverte { get; set; }

    /// <summary>R120 (cycle 2.6, lot 2), éteinte par défaut : voir <see cref="AvecSortieCouverte"/>.</summary>
    public bool AvecAngleDeSortie { get; set; }

    /// <summary>R121 (cycle 2.6, lot 2), éteinte par défaut : voir <see cref="AvecSortieCouverte"/>.</summary>
    public bool AvecCouvreurAuPoint { get; set; }

    /// <summary>R122 (cycle 2.6, lot 2), éteinte par défaut : voir <see cref="AvecSortieCouverte"/>.</summary>
    public bool AvecPartageDeLaLigne { get; set; }

    /// <summary>R123 (cycle 2.6, lot 2), éteinte par défaut : voir <see cref="AvecSortieCouverte"/>.</summary>
    public bool AvecProfondeurDeSortie { get; set; }

    /// <summary>R124 (cycle 2.6, lot 2), éteinte par défaut : voir <see cref="AvecSortieCouverte"/>.</summary>
    public bool AvecApprocheFreinee { get; set; }

    /// <summary>R125 (cycle 2.6, lot 2), éteinte par défaut : voir <see cref="AvecSortieCouverte"/>.</summary>
    public bool AvecResserrementDeLaLigne { get; set; }

    /// <summary>Les sept règles du lot 2 d'un coup (R119 à R125) : pour l'écriture seulement ; chacune garde son interrupteur.</summary>
    public bool AvecSortirOuTenir
    {
        get => AvecSortieCouverte && AvecAngleDeSortie && AvecCouvreurAuPoint && AvecPartageDeLaLigne && AvecProfondeurDeSortie && AvecApprocheFreinee && AvecResserrementDeLaLigne;
        set
        {
            AvecSortieCouverte = value; AvecAngleDeSortie = value; AvecCouvreurAuPoint = value; AvecPartageDeLaLigne = value;
            AvecProfondeurDeSortie = value; AvecApprocheFreinee = value; AvecResserrementDeLaLigne = value;
        }
    }

    /// <summary>R119 à R125 : les compteurs hors journal du dernier match ou de la dernière situation.</summary>
    public CompteursDeSortirOuTenir? CompteursDeSortirOuTenir { get; private set; }

    /// <summary>
    /// Chantier 1 de l'audit du 2026-12-20, « pressing sur la passe » (R126 à R130), ÉTEINTES PAR DÉFAUT : un interrupteur par
    /// règle (DecisionDesJoueurs, mêmes noms ; voir PresserSurLaPasse.cs). R126, un défenseur est désigné dès la frappe d'une
    /// passe au sol, sur le receveur attendu ; R127, il presse sur un signal, sinon il ferme ; R128, R119 n'est plus appliquée
    /// au désigné en place ; R129, le désigné en place garde la sortie avec une marge sur son rayon ; R130, seule la fuite du
    /// porteur compte dans R124. R127 est sans effet sans R126, R128 sans R119, R130 sans R124. Toutes éteintes : aucune ne se
    /// calcule, les empreintes sont celles d'avant. Hors du fichier de réglages ; le jeu ne les allume pas. Qui les allume : un
    /// test, l'option --avec-pressing-sur-la-passe de « ./simu match », « rejouer » et « lot --differencie » (les cinq, pour
    /// ces matchs seulement ; réglables après la construction, d'où le « set »), ou une situation (clé « regles_allumees »,
    /// noms « pression_sur_la_passe », « declencheurs_de_pression », « sortant_engage », « marge_de_maintien », « fuite_seule »).
    /// </summary>
    public bool AvecPressionSurLaPasse { get; set; }

    /// <summary>R127 (chantier 1), éteinte par défaut : voir <see cref="AvecPressionSurLaPasse"/>.</summary>
    public bool AvecDeclencheurs { get; set; }

    /// <summary>R128 (chantier 1), éteinte par défaut : voir <see cref="AvecPressionSurLaPasse"/>.</summary>
    public bool AvecSortantEngage { get; set; }

    /// <summary>R129 (chantier 1), éteinte par défaut : voir <see cref="AvecPressionSurLaPasse"/>.</summary>
    public bool AvecMargeDeMaintien { get; set; }

    /// <summary>R130 (chantier 1), éteinte par défaut : voir <see cref="AvecPressionSurLaPasse"/>.</summary>
    public bool AvecFuiteSeule { get; set; }

    /// <summary>Les cinq règles du chantier 1 d'un coup (R126 à R130) : pour l'écriture seulement ; chacune garde son interrupteur.</summary>
    public bool AvecPressingSurLaPasse
    {
        get => AvecPressionSurLaPasse && AvecDeclencheurs && AvecSortantEngage && AvecMargeDeMaintien && AvecFuiteSeule;
        set { AvecPressionSurLaPasse = value; AvecDeclencheurs = value; AvecSortantEngage = value; AvecMargeDeMaintien = value; AvecFuiteSeule = value; }
    }

    /// <summary>R126 à R130 : les compteurs hors journal du dernier match ou de la dernière situation.</summary>
    public CompteursDuPressingSurLaPasse? CompteursDuPressingSurLaPasse { get; private set; }

    /// <summary>
    /// Chantier 2 de l'audit du 2026-12-20, « le tir et le gardien » (R131 à R139), ÉTEINTES PAR DÉFAUT : un interrupteur par
    /// règle (ModeleDuTir, DecisionDesJoueurs, PhysiqueDuPas). R131, la dispersion d'un tir suit la vitesse du ballon ; R132,
    /// le pied du tir ; R133, une seule fonction pour la chance d'un tir, celle de la Physique ; R134, le tireur choisit son
    /// point et sa force ; R135, l'arrêt du gardien dans son plan (réaction, plongeon, hauteur) ; R136, le gardien sur la
    /// bissectrice ; R137, il monte quand le ballon est loin ; R138, fermer, sortir ou tenir ; R139, il court avec ses
    /// attributs. R132 est sans effet sans R131, R137 sans R136. Toutes éteintes : aucune ne se calcule, les empreintes sont
    /// celles d'avant. Hors du fichier de réglages ; le jeu ne les allume pas. Qui les allume : un test, l'option
    /// --avec-tir-et-gardien de « ./simu match », « rejouer » et « lot --differencie » (les neuf, pour ces matchs seulement),
    /// ou une situation (clé « regles_allumees », noms « dispersion_du_tir », « pied_du_tir », « chance_du_tir_unique »,
    /// « choix_de_la_visee », « arret_du_gardien », « gardien_bissectrice », « gardien_monte », « gardien_sort_ou_tient »,
    /// « gardien_attributs_de_course »).
    /// </summary>
    public bool AvecDispersionDuTir { get; set; }

    /// <summary>R132 (chantier 2), éteinte par défaut : voir <see cref="AvecDispersionDuTir"/>.</summary>
    public bool AvecPiedDuTir { get; set; }

    /// <summary>R133 (chantier 2), éteinte par défaut : voir <see cref="AvecDispersionDuTir"/>.</summary>
    public bool AvecChanceDuTirUnique { get; set; }

    /// <summary>R134 (chantier 2), éteinte par défaut : voir <see cref="AvecDispersionDuTir"/>.</summary>
    public bool AvecChoixDeLaVisee { get; set; }

    /// <summary>R135 (chantier 2), éteinte par défaut : voir <see cref="AvecDispersionDuTir"/>.</summary>
    public bool AvecArretDuGardien { get; set; }

    /// <summary>R136 (chantier 2), éteinte par défaut : voir <see cref="AvecDispersionDuTir"/>.</summary>
    public bool AvecGardienSurLaBissectrice { get; set; }

    /// <summary>R137 (chantier 2), éteinte par défaut : voir <see cref="AvecDispersionDuTir"/>.</summary>
    public bool AvecGardienQuiMonte { get; set; }

    /// <summary>R138 (chantier 2), éteinte par défaut : voir <see cref="AvecDispersionDuTir"/>. Nom distinct de « sortir ou tenir » des défenseurs (R119 à R125).</summary>
    public bool AvecGardienSortOuTient { get; set; }

    /// <summary>R139 (chantier 2), éteinte par défaut : voir <see cref="AvecDispersionDuTir"/>.</summary>
    public bool AvecGardienSelonSesAttributs { get; set; }

    /// <summary>Les neuf règles du chantier 2 d'un coup (R131 à R139) : pour l'écriture seulement ; chacune garde son interrupteur.</summary>
    public bool AvecTirEtGardien
    {
        get => AvecDispersionDuTir && AvecPiedDuTir && AvecChanceDuTirUnique && AvecChoixDeLaVisee && AvecArretDuGardien
            && AvecGardienSurLaBissectrice && AvecGardienQuiMonte && AvecGardienSortOuTient && AvecGardienSelonSesAttributs;
        set
        {
            AvecDispersionDuTir = value; AvecPiedDuTir = value; AvecChanceDuTirUnique = value; AvecChoixDeLaVisee = value; AvecArretDuGardien = value;
            AvecGardienSurLaBissectrice = value; AvecGardienQuiMonte = value; AvecGardienSortOuTient = value; AvecGardienSelonSesAttributs = value;
        }
    }

    /// <summary>
    /// Chantier 3 de l'audit du 2026-12-20, « la valeur du jeu du porteur » (R140 à R148), ÉTEINTES PAR DÉFAUT : un
    /// interrupteur par règle (DecisionDesJoueurs, ValeurDuJeu.cs). R140, toutes les notes du porteur en probabilité de but
    /// (elle exige R133 : le match est refusé sinon) ; R141, la valeur d'un lieu lit la défense ; R142, la course libre ;
    /// R143, la perte lue face à notre défense ; R144, attendre le démarquage ; R145, le dribble estimé comme le duel se
    /// résout ; R146, le centre sur une aile libre ; R147, conduire le long de l'aile ; R148, plus de tir de repli (elle
    /// exige R140 et R141 : refus sinon). R141, R145 et R146 sont sans effet sans R140 ; R142, R143 et R144 sans R141.
    /// Toutes éteintes : aucune ne se calcule, les empreintes sont celles d'avant. Hors du fichier de réglages ; le jeu ne
    /// les allume pas. Qui les allume : un test, l'option --avec-valeur-du-jeu de « ./simu match », « rejouer » et
    /// « lot --differencie » (les neuf, pour ces matchs seulement), ou une situation (clé « regles_allumees », noms
    /// « unite_de_but », « lieu_lit_la_defense », « course_libre », « perte_lue », « attente_du_demarquage »,
    /// « dribble_comme_le_duel », « centre_aile_libre », « conduite_le_long_de_l_aile », « sans_tir_de_repli »).
    /// </summary>
    public bool AvecUniteDeBut { get; set; }

    /// <summary>R141 (chantier 3), éteinte par défaut : voir <see cref="AvecUniteDeBut"/>.</summary>
    public bool AvecLieuQuiLitLaDefense { get; set; }

    /// <summary>R142 (chantier 3), éteinte par défaut : voir <see cref="AvecUniteDeBut"/>.</summary>
    public bool AvecCourseLibre { get; set; }

    /// <summary>R143 (chantier 3), éteinte par défaut : voir <see cref="AvecUniteDeBut"/>.</summary>
    public bool AvecPerteLue { get; set; }

    /// <summary>R144 (chantier 3), éteinte par défaut : voir <see cref="AvecUniteDeBut"/>.</summary>
    public bool AvecAttenteDuDemarquage { get; set; }

    /// <summary>R145 (chantier 3), éteinte par défaut : voir <see cref="AvecUniteDeBut"/>.</summary>
    public bool AvecDribbleCommeLeDuel { get; set; }

    /// <summary>R146 (chantier 3), éteinte par défaut : voir <see cref="AvecUniteDeBut"/>.</summary>
    public bool AvecCentreAileLibre { get; set; }

    /// <summary>R147 (chantier 3), éteinte par défaut : voir <see cref="AvecUniteDeBut"/>.</summary>
    public bool AvecConduiteLeLongDeLAile { get; set; }

    /// <summary>
    /// R148 (chantier 3), éteinte par défaut : R113 n'est plus appliquée, le champ « repli » de la ligne « tir » reste et vaut
    /// toujours « non ». La spécification nomme cette propriété « SansTirDeRepli » : ce nom est déjà celui de l'interrupteur
    /// de non-régression de R113 (<see cref="SansTirDeRepli"/>, qui retire aussi le champ « repli ») ; d'où ce nom-ci. La clé
    /// d'une situation est bien « sans_tir_de_repli ».
    /// </summary>
    public bool AvecTirSansRepli { get; set; }

    /// <summary>Les neuf règles du chantier 3 d'un coup (R140 à R148) : pour l'écriture seulement ; chacune garde son interrupteur.</summary>
    public bool AvecValeurDuJeu
    {
        get => AvecUniteDeBut && AvecLieuQuiLitLaDefense && AvecCourseLibre && AvecPerteLue && AvecAttenteDuDemarquage
            && AvecDribbleCommeLeDuel && AvecCentreAileLibre && AvecConduiteLeLongDeLAile && AvecTirSansRepli;
        set
        {
            AvecUniteDeBut = value; AvecLieuQuiLitLaDefense = value; AvecCourseLibre = value; AvecPerteLue = value; AvecAttenteDuDemarquage = value;
            AvecDribbleCommeLeDuel = value; AvecCentreAileLibre = value; AvecConduiteLeLongDeLAile = value; AvecTirSansRepli = value;
        }
    }

    /// <summary>
    /// Tests et comparaison seulement (chantier 3, point P3 de la relecture) : vrai, la course libre de R142 redonne aux
    /// adversaires leur réaction de passe même quand le porteur garde le ballon (la lettre du texte). Le jeu ne le règle jamais.
    /// </summary>
    public bool CourseLibreAvecReactionDePasse { get; set; }

    /// <summary>Tests seulement (chantier 3, preuve de la réduction (e)) : vrai, R104 calcule les notes du porteur avant de savoir s'il y a un candidat. Même résultat au bit près.</summary>
    public bool SansTriDesCandidatsDeLecture { get; set; }

    /// <summary>R140 à R148 : les compteurs hors journal « Valeur du jeu » du dernier match ou de la dernière situation.</summary>
    public CompteursDeLaValeurDuJeu? CompteursDeLaValeurDuJeu { get; private set; }

    /// <summary>
    /// Les neuf interrupteurs du chantier 3 tels que ce moteur les règle ; « depart » : la situation, qui peut en allumer
    /// (rien pour un match). Refus, avant toute ligne du journal : R140 sans R133 ; R148 sans R140 et R141.
    /// </summary>
    private InterrupteursDeLaValeurDuJeu ValeurDuJeu(Valeur? depart, InterrupteursDuTirEtDuGardien tirEtGardien)
    {
        bool Allumee(bool interrupteur, string regle) => interrupteur || (depart != null && RegleAllumee(depart, regle));
        var regles = new InterrupteursDeLaValeurDuJeu(
            Allumee(AvecUniteDeBut, RegleUniteDeBut), Allumee(AvecLieuQuiLitLaDefense, RegleLieuLitLaDefense),
            Allumee(AvecCourseLibre, RegleCourseLibre), Allumee(AvecPerteLue, ReglePerteLue),
            Allumee(AvecAttenteDuDemarquage, RegleAttenteDuDemarquage), Allumee(AvecDribbleCommeLeDuel, RegleDribbleCommeLeDuel),
            Allumee(AvecCentreAileLibre, RegleCentreAileLibre), Allumee(AvecConduiteLeLongDeLAile, RegleConduiteLeLongDeLAile),
            Allumee(AvecTirSansRepli, RegleSansTirDeRepli));
        if (regles.UniteDeBut && !tirEtGardien.ChanceDuTirUnique)
            throw new ErreurDEntree(
                "La règle R140 (« unite_de_but », la valeur du jeu en probabilité de but) est allumée sans la règle R133 (« chance_du_tir_unique », chantier 2) : " +
                "elle note le tir sur la chance du modèle du tir. Allume aussi le chantier 2 : ajoute --avec-tir-et-gardien à la commande, " +
                "ou « chance_du_tir_unique » aux « regles_allumees » de la situation.");
        if (regles.TirSansRepli && !(regles.UniteDeBut && regles.LieuQuiLitLaDefense))
            throw new ErreurDEntree(
                "La règle R148 (« sans_tir_de_repli ») est allumée sans les règles R140 (« unite_de_but ») et R141 (« lieu_lit_la_defense ») : " +
                "sans elles, rien ne remplace le tir de repli de R113. Allume les trois, ou éteins R148.");
        return regles;
    }

    /// <summary>
    /// Chantier 4 de l'audit du 2026-12-20, « la défense collective » (R149 à R157 ; spécification
    /// specs/moteur-de-match/07-chantier-4-defense-collective.md), ÉTEINTES PAR DÉFAUT : un interrupteur par règle
    /// (DecisionDesJoueurs, DefenseCollective.cs ; PhysiqueDuPas pour R155). R149, la menace sans ballon (qui garder en
    /// zone de danger, et par qui) ; R150, le bloc glisse avec la conduite ; R151, la ligne recule devant un porteur
    /// libre ; R152, le désigné couvert va au tacle en zone ; R153, le couvreur est le premier arrivé ; R154, la ligne se
    /// resserre en zone derrière celui qui sort ou couvre ; R155, le porteur ne traverse plus un défenseur (Physique) ;
    /// R156, la défense projetée du chantier 3 lit ces règles (sans effet sans R141) ; R157, le gardien reste entre ses
    /// poteaux (sans effet sans R136). Toutes éteintes : aucune ne se calcule, les empreintes sont celles d'avant. Hors du
    /// fichier de réglages ; le jeu ne les allume pas. Qui les allume : un test, l'option --avec-defense-collective de
    /// « ./simu match », « rejouer » et « lot --differencie » (les neuf, avec les lots 1 et 2 du cycle 2.6, pour ces matchs
    /// seulement), ou une situation (clé « regles_allumees », noms « menace_sans_ballon », « bloc_qui_glisse »,
    /// « ligne_qui_recule », « engagement_couvert », « couvreur_premier_arrive », « resserrement_en_zone »,
    /// « corps_qui_bloque », « defense_projetee », « gardien_entre_ses_poteaux »).
    /// </summary>
    public bool AvecMenaceSansBallon { get; set; }

    /// <summary>R150 (chantier 4), éteinte par défaut : voir <see cref="AvecMenaceSansBallon"/>.</summary>
    public bool AvecBlocQuiGlisse { get; set; }

    /// <summary>R151 (chantier 4), éteinte par défaut : voir <see cref="AvecMenaceSansBallon"/>.</summary>
    public bool AvecLigneQuiRecule { get; set; }

    /// <summary>R152 (chantier 4), éteinte par défaut : voir <see cref="AvecMenaceSansBallon"/>.</summary>
    public bool AvecEngagementCouvert { get; set; }

    /// <summary>R153 (chantier 4), éteinte par défaut : voir <see cref="AvecMenaceSansBallon"/>.</summary>
    public bool AvecCouvreurPremierArrive { get; set; }

    /// <summary>R154 (chantier 4), éteinte par défaut : voir <see cref="AvecMenaceSansBallon"/>.</summary>
    public bool AvecResserrementEnZone { get; set; }

    /// <summary>R155 (chantier 4, Physique), éteinte par défaut : voir <see cref="AvecMenaceSansBallon"/>.</summary>
    public bool AvecCorpsQuiBloque { get; set; }

    /// <summary>R156 (chantier 4), éteinte par défaut, sans effet sans R141 : voir <see cref="AvecMenaceSansBallon"/>.</summary>
    public bool AvecDefenseProjetee { get; set; }

    /// <summary>R157 (chantier 4), éteinte par défaut, sans effet sans R136 : voir <see cref="AvecMenaceSansBallon"/>.</summary>
    public bool AvecGardienEntreSesPoteaux { get; set; }

    /// <summary>
    /// Les neuf règles du chantier 4 d'un coup (R149 à R157) : pour l'écriture seulement ; chacune garde son interrupteur.
    /// L'option --avec-defense-collective allume en plus les lots 1 et 2 du cycle 2.6 (R116 à R125) : c'est la commande
    /// qui le fait, pas cette propriété.
    /// </summary>
    public bool AvecDefenseCollective
    {
        get => AvecMenaceSansBallon && AvecBlocQuiGlisse && AvecLigneQuiRecule && AvecEngagementCouvert && AvecCouvreurPremierArrive
            && AvecResserrementEnZone && AvecCorpsQuiBloque && AvecDefenseProjetee && AvecGardienEntreSesPoteaux;
        set
        {
            AvecMenaceSansBallon = value; AvecBlocQuiGlisse = value; AvecLigneQuiRecule = value; AvecEngagementCouvert = value; AvecCouvreurPremierArrive = value;
            AvecResserrementEnZone = value; AvecCorpsQuiBloque = value; AvecDefenseProjetee = value; AvecGardienEntreSesPoteaux = value;
        }
    }

    /// <summary>R149 à R157 : les compteurs hors journal « Défense collective » du dernier match ou de la dernière situation.</summary>
    public CompteursDeLaDefenseCollective? CompteursDeLaDefenseCollective { get; private set; }

    /// <summary>Les neuf interrupteurs du chantier 4 tels que ce moteur les règle ; « depart » : la situation, qui peut en allumer (rien pour un match).</summary>
    private InterrupteursDeLaDefenseCollective DefenseCollective(Valeur? depart)
    {
        bool Allumee(bool interrupteur, string regle) => interrupteur || (depart != null && RegleAllumee(depart, regle));
        return new InterrupteursDeLaDefenseCollective(
            Allumee(AvecMenaceSansBallon, RegleMenaceSansBallon), Allumee(AvecBlocQuiGlisse, RegleBlocQuiGlisse),
            Allumee(AvecLigneQuiRecule, RegleLigneQuiRecule), Allumee(AvecEngagementCouvert, RegleEngagementCouvert),
            Allumee(AvecCouvreurPremierArrive, RegleCouvreurPremierArrive), Allumee(AvecResserrementEnZone, RegleResserrementEnZone),
            Allumee(AvecCorpsQuiBloque, RegleCorpsQuiBloque), Allumee(AvecDefenseProjetee, RegleDefenseProjetee),
            Allumee(AvecGardienEntreSesPoteaux, RegleGardienEntreSesPoteaux));
    }

    /// <summary>
    /// Lot de corrections du diagnostic du 2026-12-21 (R158 à R163 ; spécification
    /// specs/moteur-de-match/08-lot-de-corrections-du-diagnostic.md), ÉTEINTES PAR DÉFAUT : un interrupteur par règle.
    /// R158, le tireur ne connaît pas les réflexes du gardien : il estime l'arrêt (sans effet sans R133 et R135) ; R159, la
    /// frappe forte monte (sans effet sans R131) ; R160, le porteur libre est fermé avant la surface (rang 3 de R115, cas
    /// (f), la ligne tient à 16,5 m ; son point 4 sans effet sans R151) ; R161, le sortant garde la sortie (sans effet sans
    /// R115) ; R162, le gardien lit le tireur et part avant la frappe, un tirage de plus par tir sur le flux « physique »
    /// (sans effet sans R135) ; R163, le gardien ferme l'angle selon la distance (sans effet sans R157). Toutes éteintes :
    /// aucune ne se calcule, les empreintes sont celles d'avant. Hors du fichier de réglages ; le jeu ne les allume pas.
    /// Qui les allume : un test, l'option --avec-corrections-du-diagnostic de « ./simu match », « rejouer » et
    /// « lot --differencie » (R158, R159, R160, R162 et R163, pour ces matchs seulement ; R161 a son option à part,
    /// --avec-sortie-gardee, voir <see cref="AvecSortieGardee"/>), ou une situation (clé « regles_allumees », noms
    /// « portee_du_gardien_estimee », « frappe_qui_monte », « fermeture_du_porteur_libre », « sortie_gardee »,
    /// « gardien_qui_anticipe », « gardien_ferme_l_angle »).
    /// </summary>
    public bool AvecPorteeEstimee { get; set; }

    /// <summary>R159 (lot de corrections du diagnostic), éteinte par défaut : voir <see cref="AvecPorteeEstimee"/>.</summary>
    public bool AvecFrappeQuiMonte { get; set; }

    /// <summary>R160 (lot de corrections du diagnostic), éteinte par défaut : voir <see cref="AvecPorteeEstimee"/>.</summary>
    public bool AvecFermetureDuPorteurLibre { get; set; }

    /// <summary>
    /// R161 (lot de corrections du diagnostic), éteinte par défaut, et SORTIE DU GROUPE du lot le 2026-12-21 :
    /// <see cref="AvecCorrectionsDuDiagnostic"/> ne l'allume plus. Codée à la lettre de la spécification, elle ne tient pas
    /// son critère (« les allers-retours et les désignations par match ne montent pas ») : sur le lot différencié de 20
    /// graines, les allers-retours passent d'environ 72 à 1043 par match. Cause nommée par le compteur (a) : 1086
    /// changements par match remplacent un désigné dépassé par un autre joueur lui-même dépassé (point 4 : « le choix de
    /// R115, D exclu » ; quand tous les candidats sont derrière le porteur, ce choix est un autre dépassé, relevé au pas
    /// suivant). La règle est à récrire par la conception ; son code est gardé tel quel, derrière cet interrupteur, pour
    /// qu'on puisse la remesurer. Qui l'allume : un test, une situation (« sortie_gardee »), ou l'option
    /// --avec-sortie-gardee, refusée sans --avec-corrections-du-diagnostic.
    /// </summary>
    public bool AvecSortieGardee { get; set; }

    /// <summary>R162 (lot de corrections du diagnostic, Physique et modèle du tir), éteinte par défaut : voir <see cref="AvecPorteeEstimee"/>.</summary>
    public bool AvecGardienQuiAnticipe { get; set; }

    /// <summary>R163 (lot de corrections du diagnostic), éteinte par défaut, sans effet sans R157 : voir <see cref="AvecPorteeEstimee"/>.</summary>
    public bool AvecGardienQuiFermeLAngle { get; set; }

    /// <summary>
    /// Les cinq règles du lot de corrections du diagnostic que l'option --avec-corrections-du-diagnostic allume d'un coup
    /// (R158, R159, R160, R162, R163) : pour l'écriture seulement ; chacune garde son interrupteur. R161 n'en fait plus
    /// partie (critère non tenu, voir <see cref="AvecSortieGardee"/>) : cette propriété ne la lit pas et ne l'écrit pas.
    /// </summary>
    public bool AvecCorrectionsDuDiagnostic
    {
        get => AvecPorteeEstimee && AvecFrappeQuiMonte && AvecFermetureDuPorteurLibre && AvecGardienQuiAnticipe && AvecGardienQuiFermeLAngle;
        set
        {
            AvecPorteeEstimee = value; AvecFrappeQuiMonte = value; AvecFermetureDuPorteurLibre = value;
            AvecGardienQuiAnticipe = value; AvecGardienQuiFermeLAngle = value;
        }
    }

    /// <summary>R158 à R163 : les compteurs hors journal « Corrections du diagnostic » du dernier match ou de la dernière situation (Décision et Physique les remplissent).</summary>
    public CompteursDesCorrectionsDuDiagnostic? CompteursDesCorrectionsDuDiagnostic { get; private set; }

    /// <summary>Les six interrupteurs du lot tels que ce moteur les règle ; « depart » : la situation, qui peut en allumer (rien pour un match).</summary>
    private InterrupteursDesCorrectionsDuDiagnostic CorrectionsDuDiagnostic(Valeur? depart)
    {
        bool Allumee(bool interrupteur, string regle) => interrupteur || (depart != null && RegleAllumee(depart, regle));
        return new InterrupteursDesCorrectionsDuDiagnostic(
            Allumee(AvecPorteeEstimee, ReglePorteeEstimee), Allumee(AvecFrappeQuiMonte, RegleFrappeQuiMonte),
            Allumee(AvecFermetureDuPorteurLibre, RegleFermetureDuPorteurLibre), Allumee(AvecSortieGardee, RegleSortieGardee),
            Allumee(AvecGardienQuiAnticipe, RegleGardienQuiAnticipe), Allumee(AvecGardienQuiFermeLAngle, RegleGardienQuiFermeLAngle));
    }

    /// <summary>
    /// Lot « valeur de la possession » du 2026-12-21 (R164 à R169 ; spécification
    /// specs/moteur-de-match/09-lot-valeur-de-la-possession.md), ÉTEINTES PAR DÉFAUT : un interrupteur par règle
    /// (DecisionDesJoueurs, ValeurDeLaPossession.cs et LeDuelPrevu.cs). R164, un lieu vaut aussi la passe qu'on y fera
    /// ensuite (sans effet sans R141) ; R165, le même tir partout : la chance de tir d'un lieu par la fonction et les
    /// candidats du tir (sans effet sans R141 et R133) ; R166, la réussite d'une conduite lue dans le duel prévu (sans
    /// effet sans R140) ; R167, celle de l'attente (sans effet sans R141) ; R168, le tir écrit ce qui reste après lui
    /// (sans effet sans R140) ; R169, attendre ne vaut pas le même tir (sans effet sans R141). Toutes éteintes : aucune ne
    /// se calcule, les empreintes sont celles d'avant. Hors du fichier de réglages ; le jeu ne les allume pas. Qui les
    /// allume : un test, l'option --avec-valeur-de-la-possession de « ./simu match », « rejouer » et « lot --differencie »
    /// (les six, pour ces matchs seulement ; refusée sans les chantiers 1 à 4 et le lot de corrections du diagnostic), ou
    /// une situation (clé « regles_allumees », noms « possession_a_plusieurs_coups », « meme_tir_partout »,
    /// « conduite_comme_le_duel », « attente_comme_le_duel », « tir_consomme_la_possession », « attente_sans_le_meme_tir »).
    /// L'option de match allume aussi le duel prévu « comme le moteur » (<see cref="AvecDuelPrevuCommeLeMoteur"/>).
    /// </summary>
    public bool AvecPossessionAPlusieursCoups { get; set; }

    /// <summary>R165 (lot « valeur de la possession »), éteinte par défaut : voir <see cref="AvecPossessionAPlusieursCoups"/>.</summary>
    public bool AvecMemeTirPartout { get; set; }

    /// <summary>R166 (lot « valeur de la possession »), éteinte par défaut : voir <see cref="AvecPossessionAPlusieursCoups"/>.</summary>
    public bool AvecConduiteCommeLeDuel { get; set; }

    /// <summary>R167 (lot « valeur de la possession »), éteinte par défaut : voir <see cref="AvecPossessionAPlusieursCoups"/>.</summary>
    public bool AvecAttenteCommeLeDuel { get; set; }

    /// <summary>R168 (lot « valeur de la possession »), éteinte par défaut : voir <see cref="AvecPossessionAPlusieursCoups"/>.</summary>
    public bool AvecTirQuiConsommeLaPossession { get; set; }

    /// <summary>R169 (lot « valeur de la possession »), éteinte par défaut : voir <see cref="AvecPossessionAPlusieursCoups"/>.</summary>
    public bool AvecAttenteSansLeMemeTir { get; set; }

    /// <summary>
    /// Reprise du 2026-12-21 du lot « valeur de la possession » (section « Reprise du 21/12 » de la spécification, DP1 à
    /// DP5), ÉTEINT PAR DÉFAUT : le duel prévu que lisent R166 et R167 fait, dans la tête du porteur, les mêmes pas que le
    /// moteur (le test du tacle à chaque pas, R8 pour le porteur et le défenseur, le corps qui bloque de R155, la cible du
    /// désigné). Avec lui (et R166 ou R167), la portée du dribble de R47 est aussi lue comme la Physique la juge (R81, la
    /// distance sur le terrain) : sur la borne même, le porteur ne propose plus un dribble que la Physique refuserait.
    /// Sans R166 ni R167, sans effet. Éteint : le duel prévu d'avant la reprise, au bit près. Dans une situation :
    /// le nom « duel_prevu_comme_le_moteur ».
    /// </summary>
    public bool AvecDuelPrevuCommeLeMoteur { get; set; }

    /// <summary>Les six règles du lot « valeur de la possession » (R164 à R169) et le duel prévu « comme le moteur » d'un coup : pour l'écriture seulement ; chacun garde son interrupteur.</summary>
    public bool AvecValeurDeLaPossession
    {
        get => AvecPossessionAPlusieursCoups && AvecMemeTirPartout && AvecConduiteCommeLeDuel && AvecAttenteCommeLeDuel
            && AvecTirQuiConsommeLaPossession && AvecAttenteSansLeMemeTir && AvecDuelPrevuCommeLeMoteur;
        set
        {
            AvecPossessionAPlusieursCoups = value; AvecMemeTirPartout = value; AvecConduiteCommeLeDuel = value;
            AvecAttenteCommeLeDuel = value; AvecTirQuiConsommeLaPossession = value; AvecAttenteSansLeMemeTir = value;
            AvecDuelPrevuCommeLeMoteur = value;
        }
    }

    /// <summary>Tests seulement (preuve des réductions exactes du lot « valeur de la possession ») : vrai, aucune réduction ; même match au bit près. Le jeu ne s'en sert jamais.</summary>
    public bool SansReductionsDeLaPossession { get; init; }

    /// <summary>
    /// Outil de mesure seulement (compteur (f) élargi de la reprise du 2026-12-21) : l'horloge que le programme de mesure
    /// prête au moteur (elle rend des millionièmes de seconde) ; avec elle, la Décision relève le temps passé par fonction
    /// (valeur d'un lieu, chance de tir, défense projetée, passes de suite, duel prévu). Le moteur n'a pas d'horloge à lui.
    /// Une horloge n'entre dans aucun résultat : même match, même empreinte. Le jeu et « ./simu » n'en prêtent jamais.
    /// </summary>
    public Func<long>? ChronometreDeLaPossession { get; init; }

    /// <summary>
    /// Tests et outils de mesure seulement : la Décision du dernier match (ou de la dernière situation) joué par ce moteur,
    /// pour relire après coup, sur une photo gardée, ce que le porteur lit (le duel prévu, la chance de tir d'un lieu).
    /// Rien du match n'en dépend ; rien avant le premier match.
    /// </summary>
    public DecisionDesJoueurs? DecisionDuDernierMatch { get; private set; }

    /// <summary>R164 à R169 : les compteurs hors journal « Valeur de la possession » du dernier match ou de la dernière situation.</summary>
    public CompteursDeLaValeurDeLaPossession? CompteursDeLaValeurDeLaPossession { get; private set; }

    /// <summary>Les six interrupteurs du lot tels que ce moteur les règle ; « depart » : la situation, qui peut en allumer (rien pour un match).</summary>
    private InterrupteursDeLaValeurDeLaPossession ValeurDeLaPossession(Valeur? depart)
    {
        bool Allumee(bool interrupteur, string regle) => interrupteur || (depart != null && RegleAllumee(depart, regle));
        return new InterrupteursDeLaValeurDeLaPossession(
            Allumee(AvecPossessionAPlusieursCoups, ReglePossessionAPlusieursCoups), Allumee(AvecMemeTirPartout, RegleMemeTirPartout),
            Allumee(AvecConduiteCommeLeDuel, RegleConduiteCommeLeDuel), Allumee(AvecAttenteCommeLeDuel, RegleAttenteCommeLeDuel),
            Allumee(AvecTirQuiConsommeLaPossession, RegleTirConsommeLaPossession), Allumee(AvecAttenteSansLeMemeTir, RegleAttenteSansLeMemeTir),
            Allumee(AvecDuelPrevuCommeLeMoteur, RegleDuelPrevuCommeLeMoteur));
    }

    /// <summary>
    /// Chantier 5 de l'audit du 2026-12-20, « contacts et duels » (R170 à R173 ; spécification
    /// specs/moteur-de-match/10-chantier-5-contacts-et-duels.md), ÉTEINTES PAR DÉFAUT : un interrupteur par règle, lu par
    /// la Physique seule (PhysiqueDuPas, ContactsEtDuels.cs). R170, on ne joue de la tête qu'un ballon à sa portée (sans
    /// effet sans R85 ni R109) ; R171, l'envoyé qui arriverait après l'autre va disputer le premier contact (sans effet
    /// sans R108) ; R172, un dribble seul peut finir en faute du défenseur (sans effet sans les duels au sol) ; R173, un
    /// duel aérien peut finir en faute du perdant (sans effet sans R85). Toutes éteintes : aucune ne se calcule, les
    /// empreintes sont celles d'avant. Aucun réglage nouveau. Hors du fichier de réglages ; le jeu ne les allume pas. Qui
    /// les allume : un test, l'option --avec-contacts-et-duels de « ./simu match », « rejouer » et « lot --differencie »
    /// (les quatre, pour ces matchs seulement ; refusée sans les options des chantiers 1 à 4), ou une situation (clé
    /// « regles_allumees », noms « tete_a_sa_portee », « premier_contact_dispute », « faute_sur_dribble »,
    /// « faute_aerienne »).
    /// </summary>
    public bool AvecTeteASaPortee { get; set; }

    /// <summary>R171 (chantier 5, Physique), éteinte par défaut : voir <see cref="AvecTeteASaPortee"/>.</summary>
    public bool AvecPremierContactDispute { get; set; }

    /// <summary>R172 (chantier 5, Physique), éteinte par défaut : voir <see cref="AvecTeteASaPortee"/>.</summary>
    public bool AvecFauteSurDribble { get; set; }

    /// <summary>R173 (chantier 5, Physique), éteinte par défaut : voir <see cref="AvecTeteASaPortee"/>.</summary>
    public bool AvecFauteAerienne { get; set; }

    /// <summary>Les quatre règles du chantier 5 d'un coup (R170 à R173) : pour l'écriture seulement ; chacune garde son interrupteur.</summary>
    public bool AvecContactsEtDuels
    {
        get => AvecTeteASaPortee && AvecPremierContactDispute && AvecFauteSurDribble && AvecFauteAerienne;
        set
        {
            AvecTeteASaPortee = value; AvecPremierContactDispute = value; AvecFauteSurDribble = value; AvecFauteAerienne = value;
        }
    }

    /// <summary>R170 à R173 : les compteurs hors journal « Contacts et duels » du dernier match ou de la dernière situation.</summary>
    public CompteursDesContactsEtDuels? CompteursDesContactsEtDuels { get; private set; }

    /// <summary>Les quatre interrupteurs du chantier 5 tels que ce moteur les règle ; « depart » : la situation, qui peut en allumer (rien pour un match).</summary>
    private InterrupteursDesContactsEtDuels ContactsEtDuels(Valeur? depart)
    {
        bool Allumee(bool interrupteur, string regle) => interrupteur || (depart != null && RegleAllumee(depart, regle));
        return new InterrupteursDesContactsEtDuels(
            Allumee(AvecTeteASaPortee, RegleTeteASaPortee), Allumee(AvecPremierContactDispute, ReglePremierContactDispute),
            Allumee(AvecFauteSurDribble, RegleFauteSurDribble), Allumee(AvecFauteAerienne, RegleFauteAerienne));
    }

    /// <summary>
    /// Lot « jeu ouvert » du 2026-12-22 (R174 à R185 ; spécification specs/moteur-de-match/11-lot-jeu-ouvert.md), ÉTEINTES
    /// PAR DÉFAUT : un interrupteur par règle. R174, la réception disputée (le duel d'accueil du receveur ; sans effet sans
    /// R141 ni le duel prévu « comme le moteur ») ; R175, l'espace devant soi vaut le terrain gagné (sans effet sans R142) ;
    /// R176, la suite du choc (sans effet sans R166 ni le duel prévu) ; R177, le centre vers un partenaire (sans effet sans
    /// R146) ; R179, les appels dans la surface ; R180, le défenseur qui retarde ralentit (sans effet sans R102) ; R181,
    /// quand le désigné est battu, le suivant sort (sans effet sans R115) ; R182, le tacle se décide sur la situation ;
    /// R183, la faute est à celui qui est en retard (Physique, et le duel prévu) ; R184, le dernier défenseur s'engage.
    /// Toutes éteintes : aucune ne se calcule, les empreintes sont celles d'avant. Aucun réglage nouveau, aucun tirage
    /// nouveau. Hors du fichier de réglages ; le jeu ne les allume pas. Qui les allume : un test, l'option
    /// --avec-jeu-ouvert de « ./simu match », « rejouer » et « lot --differencie » (les dix, pour ces matchs seulement ;
    /// refusée sans les options des chantiers 1 à 5, des corrections et de la valeur de la possession), ou une situation
    /// (clé « regles_allumees », noms de <see cref="ReglesDuJeuOuvert"/>).
    /// R185 (le tir en première touche) N'EST PAS CODÉE : ses réglages n'ont pas de valeur tant que la Recherche n'a pas
    /// répondu (question 2 de la spécification). Son interrupteur et son nom de situation existent ; l'allumer est refusé
    /// en clair (<see cref="RefuserLesReglesPasCodees"/>). R178 (la tête au but) est codée depuis le lot 15 (R206).
    /// </summary>
    public bool AvecReceptionDisputee { get; set; }

    /// <summary>R175 (lot « jeu ouvert », Décision), éteinte par défaut : voir <see cref="AvecReceptionDisputee"/>.</summary>
    public bool AvecEspaceQuiVaut { get; set; }

    /// <summary>R176 (lot « jeu ouvert », Décision), éteinte par défaut : voir <see cref="AvecReceptionDisputee"/>.</summary>
    public bool AvecSuiteDuChoc { get; set; }

    /// <summary>R177 (lot « jeu ouvert », Décision), éteinte par défaut : voir <see cref="AvecReceptionDisputee"/>.</summary>
    public bool AvecCentreVersUnPartenaire { get; set; }

    /// <summary>R178 (lot « jeu ouvert »), codée par le lot 15 (R206, la tête au but, avec ses deux réglages « tete_but.* ») ; éteinte par défaut ; --avec-jeu-ouvert seule ne l'allume pas, --avec-lot-15 l'allume. Sans effet sans R133. Voir <see cref="AvecReceptionDisputee"/>.</summary>
    public bool AvecTeteAuBut { get; set; }

    /// <summary>R179 (lot « jeu ouvert », Décision), éteinte par défaut : voir <see cref="AvecReceptionDisputee"/>.</summary>
    public bool AvecAppelsDansLaSurface { get; set; }

    /// <summary>R180 (lot « jeu ouvert », Décision), éteinte par défaut : voir <see cref="AvecReceptionDisputee"/>.</summary>
    public bool AvecRetardQuiRalentit { get; set; }

    /// <summary>R181 (lot « jeu ouvert », Décision), éteinte par défaut : voir <see cref="AvecReceptionDisputee"/>.</summary>
    public bool AvecSuivantQuiSort { get; set; }

    /// <summary>R182 (lot « jeu ouvert », Décision), éteinte par défaut : voir <see cref="AvecReceptionDisputee"/>.</summary>
    public bool AvecTacleSurLaSituation { get; set; }

    /// <summary>R183 (lot « jeu ouvert », Physique et duel prévu), éteinte par défaut : voir <see cref="AvecReceptionDisputee"/>.</summary>
    public bool AvecFauteDuRetard { get; set; }

    /// <summary>R184 (lot « jeu ouvert », Décision), éteinte par défaut : voir <see cref="AvecReceptionDisputee"/>.</summary>
    public bool AvecDernierQuiEngage { get; set; }

    /// <summary>Lot 16 (R212 à R217), éteints par défaut : voir <see cref="InterrupteursDuLot16"/>.</summary>
    public bool AvecTacleQuiVautLePenalty { get; set; }
    public bool AvecContenirDansSaSurface { get; set; }
    public bool AvecMarqueurCoteBut { get; set; }
    public bool AvecReceveurGarde { get; set; }
    public bool AvecCoupeVersLaLigneDeTir { get; set; }
    public bool AvecTirDevie { get; set; }

    /// <summary>Les six règles du lot 16 d'un coup (écriture seulement).</summary>
    public bool AvecLot16
    {
        get => AvecTacleQuiVautLePenalty && AvecContenirDansSaSurface && AvecMarqueurCoteBut && AvecReceveurGarde && AvecCoupeVersLaLigneDeTir && AvecTirDevie;
        set { AvecTacleQuiVautLePenalty = value; AvecContenirDansSaSurface = value; AvecMarqueurCoteBut = value; AvecReceveurGarde = value; AvecCoupeVersLaLigneDeTir = value; AvecTirDevie = value; }
    }

    /// <summary>Lot 17 (R218), éteint par défaut : voir <see cref="InterrupteursDuLot17"/>.</summary>
    public bool AvecPasseQuiEtire { get; set; }

    private InterrupteursDuLot17 Lot17() => new(AvecPasseQuiEtire);

    /// <summary>Lot 18 (R219, parties A et B), éteint par défaut : voir <see cref="InterrupteursDuLot18"/>. Sans effet sans R141, R177 et R206.</summary>
    public bool AvecValeurDuCentre { get; set; }

    private InterrupteursDuLot18 Lot18() => new(AvecValeurDuCentre);

    /// <summary>Lot 19 (R220, la garde serrée dans la surface), éteint par défaut : voir <see cref="InterrupteursDuLot19"/>.</summary>
    public bool AvecGardeSerree { get; set; }

    private InterrupteursDuLot19 Lot19() => new(AvecGardeSerree);

    /// <summary>Lot 20 (R221, disputer la réception dans la surface), éteint par défaut : voir <see cref="InterrupteursDuLot20"/>. Lu par la Physique seule.</summary>
    public bool AvecReceptionDisputeeSurface { get; set; }

    private InterrupteursDuLot20 Lot20() => new(AvecReceptionDisputeeSurface);

    /// <summary>Lot 21 (R222, le jeu sur les ailes), éteint par défaut : voir <see cref="InterrupteursDuLot21"/>. Lu par la Décision seule.</summary>
    public bool AvecJeuSurLesAiles { get; set; }

    private InterrupteursDuLot21 Lot21() => new(AvecJeuSurLesAiles);

    /// <summary>Lot 22 (R223, les centres de l'ailier), éteint par défaut : voir <see cref="InterrupteursDuLot22"/>. Lu par la Décision seule.</summary>
    public bool AvecCentresDeLAilier { get; set; }

    private InterrupteursDuLot22 Lot22() => new(AvecCentresDeLAilier);

    /// <summary>Lot 23 (R224, les sorties de la défense), éteint par défaut : voir <see cref="InterrupteursDuLot23"/>. Lu par la Physique seule.</summary>
    public bool AvecSortiesDeLaDefense { get; set; }

    private InterrupteursDuLot23 Lot23() => new(AvecSortiesDeLaDefense);

    /// <summary>Lot 24 (R225, le hors-jeu vient du comportement), éteint par défaut : voir <see cref="InterrupteursDuLot24"/>. Lu par la Décision seule.</summary>
    public bool AvecHorsJeuDuComportement { get; set; }

    /// <summary>Lot 24 (R226, le tacle en retard et la prudence dans sa surface), éteint par défaut : voir <see cref="InterrupteursDuLot24"/>. Lu par la Physique seule.</summary>
    public bool AvecFautesDeContact { get; set; }

    private InterrupteursDuLot24 Lot24() => new(AvecHorsJeuDuComportement, AvecFautesDeContact);

    /// <summary>Lot 25 (R227, le dégagement de première), éteint par défaut : voir <see cref="InterrupteursDuLot25"/>. Lu par la Décision seule.</summary>
    public bool AvecDegagementDePremiere { get; set; }

    /// <summary>Lot 25 (R228, les tacles mesurés), éteint par défaut : voir <see cref="InterrupteursDuLot25"/>. Lu par la Décision seule.</summary>
    public bool AvecTaclesMesures { get; set; }

    private InterrupteursDuLot25 Lot25() => new(AvecDegagementDePremiere, AvecTaclesMesures);

    /// <summary>Lot 26 (R229, le gardien de près bloque), éteint par défaut : voir <see cref="InterrupteursDuLot26"/>. Lu par le modèle du tir, donc par la Décision (la chance estimée) et par la Physique (l'arrêt).</summary>
    public bool AvecGardienQuiBloque { get; set; }

    /// <summary>Lot 26 (R230, les tirs de loin du porteur libre), éteint par défaut : voir <see cref="InterrupteursDuLot26"/>. Lu par la Décision seule.</summary>
    public bool AvecTirsDeLoin { get; set; }

    private InterrupteursDuLot26 Lot26() => new(AvecGardienQuiBloque, AvecTirsDeLoin);

    /// <summary>Lot 27 (R231, le gardien lit le tireur), éteint par défaut : voir <see cref="InterrupteursDuLot27"/>. Lu par le modèle du tir (la Décision, la chance estimée ; la Physique, l'arrêt).</summary>
    public bool AvecLectureDuTireur { get; set; }

    /// <summary>Lot 27 (R232, la dispersion par distance), éteint par défaut. Lu par le modèle du tir (la Décision et la Physique).</summary>
    public bool AvecDispersionParDistance { get; set; }

    private InterrupteursDuLot27 Lot27() => new(AvecLectureDuTireur, AvecDispersionParDistance);

    /// <summary>Lot 28 (R233, la pression de construction), éteint par défaut : voir <see cref="InterrupteursDuLot28"/>. Lu par la Décision seule ; sans effet sans R126 (pressing sur la passe).</summary>
    public bool AvecPressionDeConstruction { get; set; }

    /// <summary>Lot 28 (R234, l'ailier jusqu'à la ligne), éteint par défaut. Lu par la Décision seule ; sans effet sans R147 (la conduite le long de l'aile).</summary>
    public bool AvecAilierJusquALaLigne { get; set; }

    private InterrupteursDuLot28 Lot28() => new(AvecPressionDeConstruction, AvecAilierJusquALaLigne);

    /// <summary>Lot 29 (R235, la passe sûre), éteint par défaut : voir <see cref="InterrupteursDuLot29"/>. Lu par la Décision seule.</summary>
    public bool AvecPasseSure { get; set; }

    /// <summary>Lot 29 (R236, le choix du lob), éteint par défaut. Lu par la Décision seule.</summary>
    public bool AvecChoixDuLob { get; set; }

    private InterrupteursDuLot29 Lot29() => new(AvecPasseSure, AvecChoixDuLob);

    /// <summary>Lot 30 (R237, la passe de retrait), éteint par défaut : voir <see cref="InterrupteursDuLot30"/>. Lu par la Décision seule.</summary>
    public bool AvecPasseDeRetrait { get; set; }

    private InterrupteursDuLot30 Lot30() => new(AvecPasseDeRetrait);

    /// <summary>Lot 31 (R238, le coût d'une perte au-dessus du plancher), éteint par défaut : voir <see cref="InterrupteursDuLot31"/>. Lu par la Décision seule.</summary>
    public bool AvecCoutDUnePerte { get; set; }

    /// <summary>Lot 31 (R240, la passe de retrait hors du tiers offensif), éteint par défaut. Lu par la Décision seule.</summary>
    public bool AvecRetraitHorsTiersOffensif { get; set; }

    private InterrupteursDuLot31 Lot31() => new(AvecCoutDUnePerte, AvecRetraitHorsTiersOffensif);

    /// <summary>Lot 35 (R244, la passe sûre devant jouée sans attendre), éteint par défaut : voir <see cref="InterrupteursDuLot35"/>. Lu par la Décision seule.</summary>
    public bool AvecPasseDevantSansAttendre { get; set; }

    /// <summary>Lot 35 (R245, le tir de bonne chance joué sans attendre), éteint par défaut. Lu par la Décision seule.</summary>
    public bool AvecTirDevantSansAttendre { get; set; }

    private InterrupteursDuLot35 Lot35() => new(AvecPasseDevantSansAttendre, AvecTirDevantSansAttendre);

    /// <summary>Lot 32 (R241, la retenue du défenseur proche), éteint par défaut : voir <see cref="InterrupteursDuLot32"/>. Lu par la Physique seule.</summary>
    public bool AvecRetenue { get; set; }

    private InterrupteursDuLot32 Lot32() => new(AvecRetenue);

    /// <summary>Lot 33 (R242, le ballon contré garde sa vitesse et sa direction déviée), éteint par défaut : voir <see cref="InterrupteursDuLot33"/>. Lu par la Physique seule.</summary>
    public bool AvecBallonContreDevie { get; set; }

    private InterrupteursDuLot33 Lot33() => new(AvecBallonContreDevie);

    /// <summary>Lot 34 (R243, les têtes de dégagement : vitesse selon l'arrivée et l'élan, dispersion plus large), éteint par défaut : voir <see cref="InterrupteursDuLot34"/>. Lu par la Physique seule.</summary>
    public bool AvecTetesDeDegagement { get; set; }

    private InterrupteursDuLot34 Lot34() => new(AvecTetesDeDegagement);

    /// <summary>Lot 36 (R246, le défenseur ne touche pas à coup sûr la passe au sol qui file), éteint par défaut : voir <see cref="InterrupteursDuLot36"/>. Lu par la Physique seule.</summary>
    public bool AvecInterceptionsManquees { get; set; }

    private InterrupteursDuLot36 Lot36() => new(AvecInterceptionsManquees);

    /// <summary>Lot 37 (R247, le tir de loin n'est tenté que si la surface adverse est encombrée), éteint par défaut : voir <see cref="InterrupteursDuLot37"/>. Lu par la Décision seule.</summary>
    public bool AvecTirDeLoinSurfaceEncombree { get; set; }

    private InterrupteursDuLot37 Lot37() => new(AvecTirDeLoinSurfaceEncombree);

    /// <summary>Lot 38 (R248, le tireur a un geste : le ballon part « tir.geste » pas après la décision de tirer), éteint par défaut : voir <see cref="InterrupteursDuLot38"/>. Lu par la Physique seule.</summary>
    public bool AvecGesteDeFrappe { get; set; }

    private InterrupteursDuLot38 Lot38() => new(AvecGesteDeFrappe);

    /// <summary>Lot 39 (R249, le passeur lit l'élan du défenseur dans la ligne de sa passe au sol), éteint par défaut : voir <see cref="InterrupteursDuLot39"/>. Lu par la Décision seule.</summary>
    public bool AvecElanDuDefenseur { get; set; }

    /// <summary>Lot 39 (R250, un défenseur planté sur la ligne de la passe lobée, tout près du passeur, la gêne), éteint par défaut : voir <see cref="InterrupteursDuLot39"/>. Lu par la Décision seule.</summary>
    public bool AvecEcranSurLaLobee { get; set; }

    private InterrupteursDuLot39 Lot39() => new(AvecElanDuDefenseur, AvecEcranSurLaLobee);

    /// <summary>Lot 40 (R251, la passe à ligne coupée ou lobée sous un écran ne se tente que si le passeur est confiant et assez précis), éteint par défaut : voir <see cref="InterrupteursDuLot40"/>. Lu par la Décision seule.</summary>
    public bool AvecPasseRisqueeRare { get; set; }

    /// <summary>Lot 40 (R252, avec R249, un défenseur lancé qui vient sur le receveur ne ferme pas la ligne), éteint par défaut : voir <see cref="InterrupteursDuLot40"/>. Lu par la Décision seule.</summary>
    public bool AvecMarqueurDuReceveur { get; set; }

    private InterrupteursDuLot40 Lot40() => new(AvecPasseRisqueeRare, AvecMarqueurDuReceveur);

    /// <summary>Lot 41 (R253, avec R223, la passe lobée vers la surface s'estime comme un centre : plafond par la réussite réelle des centres de cette hauteur), éteint par défaut : voir <see cref="InterrupteursDuLot41"/>. Lu par la Décision seule.</summary>
    public bool AvecCentreEstimeCommeUnCentre { get; set; }

    /// <summary>Lot 41 (R254, le porteur pressé de son tiers défensif joue la passe courte sûre au lieu de conduire), éteint par défaut : voir <see cref="InterrupteursDuLot41"/>. Lu par la Décision seule.</summary>
    public bool AvecRelanceDuDefenseur { get; set; }

    private InterrupteursDuLot41 Lot41() => new(AvecCentreEstimeCommeUnCentre, AvecRelanceDuDefenseur);

    /// <summary>Lot 42 (R255, avec R179, les attaquants partent vers la surface avant que le joueur large n'entre dans le dernier tiers), éteint par défaut : voir <see cref="InterrupteursDuLot42"/>. Lu par la Décision seule.</summary>
    public bool AvecAppelsAnticipes { get; set; }

    private InterrupteursDuLot42 Lot42() => new(AvecAppelsAnticipes);

    /// <summary>Lot 43 (R256, quand un adversaire tient le ballon sur l'aile du dernier tiers, la ligne défensive se replie dans la surface), éteint par défaut : voir <see cref="InterrupteursDuLot43"/>. Lu par la Décision seule.</summary>
    public bool AvecRepliDeLaLigne { get; set; }

    /// <summary>Lot 43 (R257, avec R256, les milieux descendent du même nombre de mètres que la ligne), éteint par défaut : voir <see cref="InterrupteursDuLot43"/>. Lu par la Décision seule.</summary>
    public bool AvecLesMilieuxQuiSuivent { get; set; }

    private InterrupteursDuLot43 Lot43() => new(AvecRepliDeLaLigne, AvecLesMilieuxQuiSuivent);

    /// <summary>Lot 44 (R258, à la perte du ballon, les joueurs de champ les plus proches le pressent pendant cinq secondes), éteint par défaut : voir <see cref="InterrupteursDuLot44"/>. Lu par la Décision seule.</summary>
    public bool AvecContrePressing { get; set; }

    /// <summary>Lot 44 (R259, un défenseur de devant cadre le porteur qui avance entouré), éteint par défaut : voir <see cref="InterrupteursDuLot44"/>. Lu par la Décision seule.</summary>
    public bool AvecFermeLaCourse { get; set; }

    /// <summary>Lot 44 (R260, le porteur sans adversaire proche qui allait attendre conduit), éteint par défaut : voir <see cref="InterrupteursDuLot44"/>. Lu par la Décision seule.</summary>
    public bool AvecPorteurLibreAvance { get; set; }

    private InterrupteursDuLot44 Lot44() => new(AvecContrePressing, AvecFermeLaCourse, AvecPorteurLibreAvance);

    /// <summary>Lot 45 (R261, le porteur qui allait dégager joue la passe à un coéquipier libre et sûr), éteint par défaut : voir <see cref="InterrupteursDuLot45"/>. Lu par la Décision seule.</summary>
    public bool AvecDegagementEnDernierRecours { get; set; }

    /// <summary>Lot 45 (R262, le dégagement choisi part vers la touche, loin de l'adversaire le plus proche), éteint par défaut : voir <see cref="InterrupteursDuLot45"/>. Lu par la Décision seule.</summary>
    public bool AvecDegagementVersLaTouche { get; set; }

    /// <summary>Lot 45 (R263, un défenseur à portée qui n'est pas le désigné peut tacler), éteint par défaut : voir <see cref="InterrupteursDuLot45"/>. Lu par la Décision seule.</summary>
    public bool AvecDeuxiemeDefenseurTacle { get; set; }

    private InterrupteursDuLot45 Lot45() => new(AvecDegagementEnDernierRecours, AvecDegagementVersLaTouche, AvecDeuxiemeDefenseurTacle);

    /// <summary>Lot 47 (R266, le porteur ne rend pas la passe à celui qui vient de la lui donner et n'a pas bougé), éteint par défaut : voir <see cref="InterrupteursDuLot47"/>. Lu par la Décision seule.</summary>
    public bool AvecPasDeRetourSansAppel { get; set; }

    /// <summary>Lot 47 (R267, devant le but, pas de passe très courte qui ne rapproche pas du but), éteint par défaut : voir <see cref="InterrupteursDuLot47"/>. Lu par la Décision seule.</summary>
    public bool AvecPasDePasseDeContact { get; set; }

    private InterrupteursDuLot47 Lot47() => new(AvecPasDeRetourSansAppel, AvecPasDePasseDeContact);

    /// <summary>Lot 48 (R268, le centre part de près de la ligne de but), éteint par défaut : voir <see cref="InterrupteursDuLot48"/>. Lu par la Décision seule.</summary>
    public bool AvecLeCentreDePres { get; set; }

    /// <summary>Lot 48 (R269, pas de passe qui entre dans la zone vers un receveur collé à son adversaire), éteint par défaut : voir <see cref="InterrupteursDuLot48"/>. Lu par la Décision seule.</summary>
    public bool AvecPasDEntreeSurUnReceveurMarque { get; set; }

    private InterrupteursDuLot48 Lot48() => new(AvecLeCentreDePres, AvecPasDEntreeSurUnReceveurMarque);

    /// <summary>Lot 49 (R270, la relance ne s'éternise pas : le porteur qui garde le ballon dans son tiers défensif plus longtemps que presque tous les joueurs réels joue la passe sûre et franche qu'il a), éteint par défaut : voir <see cref="InterrupteursDuLot49"/>. Lu par la Décision seule.</summary>
    public bool AvecLaRelanceNeSEternisePas { get; set; }

    private InterrupteursDuLot49 Lot49() => new(AvecLaRelanceNeSEternisePas);

    /// <summary>Lot 50 (R271, le dribble s'engage : le porteur qui avance avec un adversaire devant lui à portée tente de le passer, avec une part par tiers du terrain tirée des dribbles tentés du réel), éteint par défaut : voir <see cref="InterrupteursDuLot50"/>. Lu par la Décision seule.</summary>
    public bool AvecLeDribbleSEngage { get; set; }

    private InterrupteursDuLot50 Lot50() => new(AvecLeDribbleSEngage);

    /// <summary>Lot 52 (R274, le porteur libre regarde avant de lâcher le ballon : il ne le lâche pas à la première décision), éteint par défaut : voir <see cref="InterrupteursDuLot52"/>. Lu par la Décision seule.</summary>
    public bool AvecLePorteurLibreRegarde { get; set; }

    /// <summary>Lot 52 (R275, la passe qui ne rapporte rien reste dans le pied : le porteur libre ne joue pas une passe dont le lieu d'arrivée ne vaut pas plus que celui de sa conduite), éteint par défaut : voir <see cref="InterrupteursDuLot52"/>. Lu par la Décision seule.</summary>
    public bool AvecLaPasseQuiNeRapporteRien { get; set; }

    private InterrupteursDuLot52 Lot52() => new(AvecLePorteurLibreRegarde, AvecLaPasseQuiNeRapporteRien);

    /// <summary>Lot 53 (R276, l'attente ne dure pas : le porteur qui vient d'attendre « attente.duree_max » secondes de suite joue une autre option), éteint par défaut : voir <see cref="InterrupteursDuLot53"/>. Lu par la Décision seule.</summary>
    public bool AvecLAttenteNeDureQuUnTemps { get; set; }

    /// <summary>Lot 53 (R277, le porteur lancé garde son cap : il ne choisit pas une conduite qui lui demande un demi-tour à pleine course quand une autre sûre ne le demande pas), éteint par défaut : voir <see cref="InterrupteursDuLot53"/>. Lu par la Décision seule.</summary>
    public bool AvecLePorteurLanceGardeSonCap { get; set; }

    private InterrupteursDuLot53 Lot53() => new(AvecLAttenteNeDureQuUnTemps, AvecLePorteurLanceGardeSonCap);

    /// <summary>Lot 54 (R278, la course avec le ballon : le porteur plafonne à « course_ballon.part_vitesse » de sa vitesse maximale et garde « course_ballon.part_acceleration » de son accélération), éteint par défaut : voir <see cref="InterrupteursDuLot54"/>. Lu par la Physique et par la Décision (qui prévoit comme le moteur).</summary>
    public bool AvecLaCourseAvecLeBallon { get; set; }

    /// <summary>Lot 54 (R279, le porteur qui conduit le ballon ne freine pas pour s'arrêter sur le point qu'il vise : il court « sans freinage »), éteint par défaut : voir <see cref="InterrupteursDuLot54"/>. Lu par la Physique et par la Décision.</summary>
    public bool AvecLePorteurNeFreinePasPourSonPointVise { get; set; }

    private InterrupteursDuLot54 Lot54() => new(AvecLaCourseAvecLeBallon, AvecLePorteurNeFreinePasPourSonPointVise);

    /// <summary>Lot 55 (R280, le porteur garde son axe : le porteur qui court et vient de conduire garde l'option de sa conduite tant que la nouvelle ne la dépasse pas de plus de « axe.ecart_net »), éteint par défaut : voir <see cref="InterrupteursDuLot55"/>. Lu par la Décision seule.</summary>
    public bool AvecLePorteurGardeSonAxe { get; set; }

    /// <summary>Lot 55 (R281, le défenseur de devant sort : les « presse.nombre » défenseurs les plus proches devant le porteur qui avance courent sur lui), éteint par défaut : voir <see cref="InterrupteursDuLot55"/>. Lu par la Décision seule.</summary>
    public bool AvecLeDefenseurDeDevantSort { get; set; }

    private InterrupteursDuLot55 Lot55() => new(AvecLePorteurGardeSonAxe, AvecLeDefenseurDeDevantSort);

    /// <summary>Lot 56 (R282, le receveur lancé garde sa vitesse en contrôlant : pendant « controle.delai » pas il continue sa course au lieu de freiner sur place), éteint par défaut : voir <see cref="InterrupteursDuLot56"/>. Lu par la Physique seule.</summary>
    public bool AvecLeReceveurLanceGardeSaVitesse { get; set; }

    /// <summary>Lot 56 (R283, la reprise de course part déjà vers l'avant : à la première conduite qui suit le contrôle, la vitesse du receveur est tournée vers la direction demandée d'au plus « reception.angle_max » degrés), éteint par défaut : voir <see cref="InterrupteursDuLot56"/>. Lu par la Physique seule.</summary>
    public bool AvecLaReprisePartDejaVersLAvant { get; set; }

    private InterrupteursDuLot56 Lot56() => new(AvecLeReceveurLanceGardeSaVitesse, AvecLaReprisePartDejaVersLAvant);

    /// <summary>Lot 57 (R284, le défenseur de devant engage le porteur qui avance sur lui : il tacle dès la chance de « engage.seuil » au lieu de celle de R228), éteint par défaut : voir <see cref="InterrupteursDuLot57"/> et jeu/LISEZMOI.md, « Le lot 57 ».</summary>
    public bool AvecLeDefenseurDeDevantEngage { get; set; }

    /// <summary>Lot 57 (R285, le désigné qui cadre se place sur la trajectoire du porteur qui avance, pas sur la ligne de son but), éteint par défaut : voir <see cref="InterrupteursDuLot57"/> et jeu/LISEZMOI.md, « Le lot 57 ».</summary>
    public bool AvecLeDefenseurCadreSurLaTrajectoire { get; set; }

    private InterrupteursDuLot57 Lot57() => new(AvecLeDefenseurDeDevantEngage, AvecLeDefenseurCadreSurLaTrajectoire);

    /// <summary>Lot 58 (R286, le ballon vite et haut ne se contrôle pas : la chance de rater un contrôle monte avec la difficulté du ballon, entière au premier contact d'un corner centré), éteint par défaut : voir <see cref="InterrupteursDuLot58"/> et jeu/LISEZMOI.md, « Le lot 58 ». Lu par la Physique seule.</summary>
    public bool AvecLeBallonViteEtHautNeSeControlePas { get; set; }

    /// <summary>Lot 58 (R287, le geste qui suit un contrôle difficile n'est pas parfait : le dribble est moins sûr et le tir moins juste pendant « controle_suite.duree » pas), éteint par défaut : voir <see cref="InterrupteursDuLot58"/>. Lu par la Physique seule.</summary>
    public bool AvecLeGesteSuivantNEstPasParfait { get; set; }

    private InterrupteursDuLot58 Lot58() => new(AvecLeBallonViteEtHautNeSeControlePas, AvecLeGesteSuivantNEstPasParfait);

    /// <summary>Lot 59 (R288, le bonus d'aile ne fait pas gagner une passe plus risquée que de garder le ballon), éteint par défaut : voir <see cref="InterrupteursDuLot59"/> et jeu/LISEZMOI.md, « Le lot 59 ». Lu par la Décision seule.</summary>
    public bool AvecLeBonusNeFaitPasGagnerLePari { get; set; }

    /// <summary>Lot 59 (R289, en contre-attaque le porteur qui allait passer ou attendre pour un avantage que son bruit renverse déjà conduit, s'il a de la place), éteint par défaut : voir <see cref="InterrupteursDuLot59"/>. Lu par la Décision seule.</summary>
    public bool AvecLaContreAttaqueSeConduit { get; set; }

    private InterrupteursDuLot59 Lot59() => new(AvecLeBonusNeFaitPasGagnerLePari, AvecLaContreAttaqueSeConduit);

    /// <summary>Lot 60 (R290, le porteur qui attend en courant ralentit jusqu'à un trot au lieu de s'arrêter net, sauf adversaire proche), éteint par défaut : voir <see cref="InterrupteursDuLot60"/> et jeu/LISEZMOI.md, « Le lot 60 ». Lu par la Physique seule.</summary>
    public bool AvecLAttenteEnCourseNeSArretePas { get; set; }

    /// <summary>Lot 60 (R291, le porteur qui conduit sans adversaire de champ à « course_libre.rayon » court à « course_ballon.part_vitesse » de sa vitesse maximale, sans freiner pour son point visé), éteint par défaut : voir <see cref="InterrupteursDuLot60"/>. Lu par la Physique seule.</summary>
    public bool AvecLePorteurLibreCourtAVitesseReelle { get; set; }

    private InterrupteursDuLot60 Lot60() => new(AvecLAttenteEnCourseNeSArretePas, AvecLePorteurLibreCourtAVitesseReelle);

    /// <summary>Lot 61 (R292, le porteur qui allait temporiser sans adversaire de champ à « protection.rayon » et sans coéquipier qui s'offre conduit), éteint par défaut : voir <see cref="InterrupteursDuLot61"/> et jeu/LISEZMOI.md, « Le lot 61 ». Lu par la Décision seule.</summary>
    public bool AvecLePorteurQueRienNePresseAvance { get; set; }

    /// <summary>Lot 61 (R293, la note de la temporisation ne compte le gain de l'attente du démarquage que pour protéger le ballon ou servir un coéquipier qui s'offre), éteint par défaut : voir <see cref="InterrupteursDuLot61"/>. Lu par la Décision seule.</summary>
    public bool AvecLAttenteSertAProteger { get; set; }

    private InterrupteursDuLot61 Lot61() => new(AvecLePorteurQueRienNePresseAvance, AvecLAttenteSertAProteger);

    /// <summary>Lot 62 (R294, le tacle que le porteur prévoit pour une conduite ne compte que dans la période de décision qu'il engage), éteint par défaut : voir <see cref="InterrupteursDuLot62"/> et jeu/LISEZMOI.md, « Le lot 62 ». Lu par la Décision seule.</summary>
    public bool AvecLeDuelNeJugeQueLEngagement { get; set; }

    /// <summary>Lot 62 (R295, le tacle que le porteur prévoit pour une conduite ne compte que jusqu'au pas où il atteint son point visé en courant sans freiner), éteint par défaut : voir <see cref="InterrupteursDuLot62"/>. Lu par la Décision seule.</summary>
    public bool AvecLeDuelJugeLaDureeJusquaD { get; set; }

    private InterrupteursDuLot62 Lot62() => new(AvecLeDuelNeJugeQueLEngagement, AvecLeDuelJugeLaDureeJusquaD);

    /// <summary>Lot 63 (R296, le gardien court au point où un ballon en l'air qui n'est pas un tir passe la ligne de son but dans le cadre), éteint par défaut : voir <see cref="InterrupteursDuLot63"/> et jeu/LISEZMOI.md, « Le lot 63 ». Lu par la Physique seule.</summary>
    public bool AvecLeGardienVaSurLeBallonQuiEntre { get; set; }

    /// <summary>Lot 63 (R297, chaque attaquant que le plan d'un coup franc envoie dans la surface a un marqueur parmi les défenseurs qui ne sont pas dans le mur), éteint par défaut : voir <see cref="InterrupteursDuLot63"/>. Lu par la Décision seule.</summary>
    public bool AvecChaqueAppelDuCoupFrancSonMarqueur { get; set; }

    private InterrupteursDuLot63 Lot63() => new(AvecLeGardienVaSurLeBallonQuiEntre, AvecChaqueAppelDuCoupFrancSonMarqueur);

    /// <summary>Lot 64 (R298, les attaquants du coup franc proche se tiennent derrière le cercle du mur, à 9,15 m + 1 m du ballon au moins), éteint par défaut : voir <see cref="InterrupteursDuLot64"/> et jeu/LISEZMOI.md, « Le lot 64 ». Lu par la Décision seule.</summary>
    public bool AvecLesAppelsDuCoupFrancDerriereLeCercle { get; set; }

    /// <summary>Lot 64 (R299, le coup franc proche attend que ses marqueurs soient à leur homme, ou « remise.attente_max »), éteint par défaut : voir <see cref="InterrupteursDuLot64"/>. Lu par la Physique seule (la remise).</summary>
    public bool AvecLeCoupFrancAttendSesMarqueurs { get; set; }

    private InterrupteursDuLot64 Lot64() => new(AvecLesAppelsDuCoupFrancDerriereLeCercle, AvecLeCoupFrancAttendSesMarqueurs);

    /// <summary>Lot 46 (R264, l'erreur de direction d'une passe croît avec la vitesse du ballon), éteint par défaut : voir <see cref="InterrupteursDuLot46"/>. Lu par la Physique seule.</summary>
    public bool AvecDispersionSelonLaVitesse { get; set; }

    /// <summary>Lot 46 (R265, celui qui presse le passeur lit sa passe au sol : il n'est pas surpris), éteint par défaut : voir <see cref="InterrupteursDuLot46"/>. Lu par la Physique seule.</summary>
    public bool AvecPresseurNonSurpris { get; set; }

    private InterrupteursDuLot46 Lot46() => new(AvecDispersionSelonLaVitesse, AvecPresseurNonSurpris);

    /// <summary>Lot 51 (R272, le ballon repoussé par le gardien est la réflexion du tir sur sa main inclinée), éteint par défaut : voir <see cref="InterrupteursDuLot51"/>. Lu par la Physique seule.</summary>
    public bool AvecArretDevieParLaMain { get; set; }

    /// <summary>Lot 51 (R273, le choc d'un défenseur en course est une collision avec un corps qui bouge), éteint par défaut : voir <see cref="InterrupteursDuLot51"/>. Lu par la Physique seule.</summary>
    public bool AvecCorpsEnMouvement { get; set; }

    private InterrupteursDuLot51 Lot51() => new(AvecArretDevieParLaMain, AvecCorpsEnMouvement);

    private InterrupteursDuLot16 Lot16() => new(AvecTacleQuiVautLePenalty, AvecContenirDansSaSurface, AvecMarqueurCoteBut, AvecReceveurGarde, AvecCoupeVersLaLigneDeTir, AvecTirDevie);

    /// <summary>R185 (lot « jeu ouvert »), PAS CODÉE : l'allumer est refusé. Voir <see cref="AvecReceptionDisputee"/>.</summary>
    public bool AvecPremiereTouche { get; set; }

    /// <summary>Les dix règles codées du lot « jeu ouvert » d'un coup (R174 à R177, R179 à R184 ; ni R178, que le lot 15 allume, ni R185, pas codée) : pour l'écriture seulement ; chacune garde son interrupteur.</summary>
    public bool AvecJeuOuvert
    {
        get => AvecReceptionDisputee && AvecEspaceQuiVaut && AvecSuiteDuChoc && AvecCentreVersUnPartenaire && AvecAppelsDansLaSurface
            && AvecRetardQuiRalentit && AvecSuivantQuiSort && AvecTacleSurLaSituation && AvecFauteDuRetard && AvecDernierQuiEngage;
        set
        {
            AvecReceptionDisputee = value; AvecEspaceQuiVaut = value; AvecSuiteDuChoc = value; AvecCentreVersUnPartenaire = value; AvecAppelsDansLaSurface = value;
            AvecRetardQuiRalentit = value; AvecSuivantQuiSort = value; AvecTacleSurLaSituation = value; AvecFauteDuRetard = value; AvecDernierQuiEngage = value;
        }
    }

    /// <summary>R174 à R185 : les compteurs hors journal « Jeu ouvert » du dernier match ou de la dernière situation.</summary>
    public CompteursDuJeuOuvert? CompteursDuJeuOuvert { get; private set; }

    /// <summary>Les douze interrupteurs du lot « jeu ouvert » tels que ce moteur les règle ; « depart » : la situation, qui peut en allumer (rien pour un match).</summary>
    private InterrupteursDuJeuOuvert JeuOuvert(Valeur? depart)
    {
        bool Allumee(bool interrupteur, string regle) => interrupteur || (depart != null && RegleAllumee(depart, regle));
        var i = new InterrupteursDuJeuOuvert(
            Allumee(AvecReceptionDisputee, RegleReceptionDisputee), Allumee(AvecEspaceQuiVaut, RegleEspaceQuiVaut), Allumee(AvecSuiteDuChoc, RegleSuiteDuChoc),
            Allumee(AvecCentreVersUnPartenaire, RegleCentreVersUnPartenaire), Allumee(AvecTeteAuBut, RegleTeteAuBut),
            Allumee(AvecAppelsDansLaSurface, RegleAppelsDansLaSurface), Allumee(AvecRetardQuiRalentit, RegleRetardQuiRalentit),
            Allumee(AvecSuivantQuiSort, RegleSuivantQuiSort), Allumee(AvecTacleSurLaSituation, RegleTacleSurLaSituation),
            Allumee(AvecFauteDuRetard, RegleFauteDuRetard), Allumee(AvecDernierQuiEngage, RegleDernierQuiEngage), Allumee(AvecPremiereTouche, ReglePremiereTouche));
        RefuserLesReglesPasCodees(i);
        return i;
    }

    /// <summary>
    /// R185 n'est pas codée : ses réglages (« tir.part_premiere_touche », « tir.duree_reglage ») n'ont pas de valeur tant
    /// que la Recherche n'a pas répondu. L'allumer est une erreur dite en clair, jamais un effet inventé. R178 (la tête au
    /// but) n'est plus refusée : le lot 15 (R206) lui a donné ses deux réglages et l'a codée.
    /// </summary>
    public static void RefuserLesReglesPasCodees(InterrupteursDuJeuOuvert i)
    {
        if (i.PremiereTouche)
            throw new ErreurDEntree(
                $"La règle R185, « le tir en première touche » (« {ReglePremiereTouche} »), n'est pas encore codée : ses réglages « tir.part_premiere_touche » et « tir.duree_reglage » " +
                "n'ont pas de valeur tant que la Recherche n'a pas répondu à la question 2 de specs/moteur-de-match/11-lot-jeu-ouvert.md (section 12). " +
                $"Retire « {ReglePremiereTouche} » de la clé « {CleDesReglesAllumees} » de la situation (ou n'allume pas AvecPremiereTouche).");
    }

    /// <summary>
    /// Lot 12 « gardien, visée, soutien » du 2026-12-22 (specs/moteur-de-match/12-lot-gardien-soutien-visee.md), R186 à
    /// R192, ÉTEINT PAR DÉFAUT, un interrupteur par règle : R186, en jeu le gardien réagit au ballon (il ne devine plus :
    /// le tirage de R162 n'est plus fait ; sans effet sans R135 et R162) ; R187, le tireur vise un tiers du but (neuf zones
    /// de trois points, un tirage du flux « decision » quand le tir est retenu ; sans effet sans R133 et R134) ; R188,
    /// suivre l'action (curseur « soutien ») ; R189, arriver de la deuxième ligne (curseur « entree_surface ») ; R190, se
    /// montrer entre les lignes (curseur « entre_les_lignes ») ; R191, décrocher ou prendre la profondeur (curseur
    /// « decrochage_profondeur ») ; R192, rentrer ou s'écarter (curseur « interieur_largeur »).
    /// Toutes éteintes : aucune ne se calcule, les empreintes sont celles d'avant. Un réglage nouveau, « appel.course_max »,
    /// demandé allumé ou non. Hors du fichier de réglages ; le jeu ne les allume pas. Qui les allume : un test, l'option
    /// --avec-lot-12 de « ./simu match », « rejouer » et « lot --differencie » (les sept, pour ces matchs seulement ;
    /// refusée sans les huit options des lots précédents), ou une situation (clé « regles_allumees », noms de
    /// <see cref="ReglesDuLot12"/>). Règle allumée, son curseur quitte la liste des « non lus » de l'en-tête (R88).
    /// </summary>
    public bool AvecGardienQuiReagit { get; set; }

    /// <summary>R187 (lot 12, Décision et modèle du tir), éteinte par défaut : voir <see cref="AvecGardienQuiReagit"/>.</summary>
    public bool AvecViseeParZone { get; set; }

    /// <summary>R188 (lot 12, Décision), éteinte par défaut : voir <see cref="AvecGardienQuiReagit"/>.</summary>
    public bool AvecSoutien { get; set; }

    /// <summary>R189 (lot 12, Décision), éteinte par défaut : voir <see cref="AvecGardienQuiReagit"/>.</summary>
    public bool AvecArriveeDeLaDeuxiemeLigne { get; set; }

    /// <summary>R190 (lot 12, Décision), éteinte par défaut : voir <see cref="AvecGardienQuiReagit"/>.</summary>
    public bool AvecEntreLesLignes { get; set; }

    /// <summary>R191 (lot 12, Décision), éteinte par défaut : voir <see cref="AvecGardienQuiReagit"/>.</summary>
    public bool AvecDecrochageOuProfondeur { get; set; }

    /// <summary>R192 (lot 12, Décision), éteinte par défaut : voir <see cref="AvecGardienQuiReagit"/>.</summary>
    public bool AvecInterieurOuLargeur { get; set; }

    /// <summary>Les sept règles du lot 12 d'un coup (R186 à R192) : pour l'écriture seulement ; chacune garde son interrupteur.</summary>
    public bool AvecLot12
    {
        get => AvecGardienQuiReagit && AvecViseeParZone && AvecSoutien && AvecArriveeDeLaDeuxiemeLigne && AvecEntreLesLignes
            && AvecDecrochageOuProfondeur && AvecInterieurOuLargeur;
        set
        {
            AvecGardienQuiReagit = value; AvecViseeParZone = value; AvecSoutien = value; AvecArriveeDeLaDeuxiemeLigne = value; AvecEntreLesLignes = value;
            AvecDecrochageOuProfondeur = value; AvecInterieurOuLargeur = value;
        }
    }

    /// <summary>R186 à R192 : les compteurs hors journal « Lot 12 » du dernier match ou de la dernière situation.</summary>
    public CompteursDuLot12? CompteursDuLot12 { get; private set; }

    /// <summary>Les sept interrupteurs du lot 12 tels que ce moteur les règle ; « depart » : la situation, qui peut en allumer (rien pour un match).</summary>
    private InterrupteursDuLot12 Lot12(Valeur? depart)
    {
        bool Allumee(bool interrupteur, string regle) => interrupteur || (depart != null && RegleAllumee(depart, regle));
        return new InterrupteursDuLot12(
            Allumee(AvecGardienQuiReagit, RegleGardienQuiReagit), Allumee(AvecViseeParZone, RegleViseeParZone), Allumee(AvecSoutien, RegleSoutien),
            Allumee(AvecArriveeDeLaDeuxiemeLigne, RegleArriveeDeLaDeuxiemeLigne), Allumee(AvecEntreLesLignes, RegleEntreLesLignes),
            Allumee(AvecDecrochageOuProfondeur, RegleDecrochageOuProfondeur), Allumee(AvecInterieurOuLargeur, RegleInterieurOuLargeur));
    }

    /// <summary>
    /// LOT 13 « le gardien au moment du tir » (2026-12-22 ; specs/moteur-de-match/13-lot-gardien-au-tir.md), R193 à R197,
    /// ÉTEINT PAR DÉFAUT, un interrupteur par règle : R193, le gardien va où la passe arrive (pendant le vol d'une passe
    /// attendue, il lit le ballon au point de rencontre ; sans effet sans R136 et R157) ; R194, il ne s'avance pas plus que
    /// la passe suivante ne le permet (R163 devient un plafond ; sans effet sans R163) ; R195, il se pose avant la frappe
    /// (seule son allure change ; sans effet sans R193) ; R196, pris à contre-pied, il freine avant de plonger (modèle du
    /// tir ; sans effet sans R135 et R186) ; R197, la mi-temps efface les suites d'un duel (défaut de logique, sans valeur).
    /// Toutes éteintes : aucune ne se calcule, les empreintes sont celles d'avant. Aucun réglage nouveau. Hors du fichier de
    /// réglages ; le jeu ne les allume pas. Qui les allume : un test, l'option --avec-lot-13 de « ./simu match »,
    /// « rejouer » et « lot --differencie » (les cinq, pour ces matchs seulement ; refusée sans les neuf options des lots
    /// précédents), ou une situation (clé « regles_allumees », noms de <see cref="ReglesDuLot13"/>).
    /// </summary>
    public bool AvecGardienQuiSuitLaPasse { get; set; }

    /// <summary>R194 (lot 13, Décision), éteinte par défaut : voir <see cref="AvecGardienQuiSuitLaPasse"/>.</summary>
    public bool AvecGardienQuiGardeLaPasse { get; set; }

    /// <summary>R195 (lot 13, Décision), éteinte par défaut : voir <see cref="AvecGardienQuiSuitLaPasse"/>.</summary>
    public bool AvecGardienPose { get; set; }

    /// <summary>R196 (lot 13, modèle du tir : Décision et Physique), éteinte par défaut : voir <see cref="AvecGardienQuiSuitLaPasse"/>.</summary>
    public bool AvecContrePiedDuGardien { get; set; }

    /// <summary>
    /// R197 (lot 13, la boucle du match), éteinte par défaut : à l'ouverture de chaque période, chaque joueur perd « éliminé
    /// jusqu'au pas » et « pas du dernier duel » (R84). Éteinte : une élimination commencée dans la dernière seconde d'une
    /// période se prolonge au coup d'envoi de la suivante (aucun pas n'est joué entre les deux, R5). Sans effet dans une
    /// situation (une seule période) : les éliminés au départ (« elimines_au_depart ») ne sont pas touchés.
    /// </summary>
    public bool AvecPauseQuiEffaceLesDuels { get; set; }

    /// <summary>Les cinq règles du lot 13 d'un coup (R193 à R197) : pour l'écriture seulement ; chacune garde son interrupteur.</summary>
    public bool AvecLot13
    {
        get => AvecGardienQuiSuitLaPasse && AvecGardienQuiGardeLaPasse && AvecGardienPose && AvecContrePiedDuGardien && AvecPauseQuiEffaceLesDuels;
        set
        {
            AvecGardienQuiSuitLaPasse = value; AvecGardienQuiGardeLaPasse = value; AvecGardienPose = value; AvecContrePiedDuGardien = value;
            AvecPauseQuiEffaceLesDuels = value;
        }
    }

    /// <summary>R193 à R197 : les compteurs hors journal « Lot 13 » du dernier match ou de la dernière situation.</summary>
    public CompteursDuLot13? CompteursDuLot13 { get; private set; }

    /// <summary>Les cinq interrupteurs du lot 13 tels que ce moteur les règle ; « depart » : la situation, qui peut en allumer (rien pour un match).</summary>
    private InterrupteursDuLot13 Lot13(Valeur? depart)
    {
        bool Allumee(bool interrupteur, string regle) => interrupteur || (depart != null && RegleAllumee(depart, regle));
        return new InterrupteursDuLot13(
            Allumee(AvecGardienQuiSuitLaPasse, RegleGardienQuiSuitLaPasse), Allumee(AvecGardienQuiGardeLaPasse, RegleGardienQuiGardeLaPasse),
            Allumee(AvecGardienPose, RegleGardienPose), Allumee(AvecContrePiedDuGardien, RegleContrePiedDuGardien),
            Allumee(AvecPauseQuiEffaceLesDuels, ReglePauseQuiEffaceLesDuels));
    }

    /// <summary>
    /// LOT 14 « fermer le tireur » du 2026-12-22 (R198 à R201 ; spécification specs/moteur-de-match/14-lot-fermer-le-tireur.md).
    /// ÉTEINT PAR DÉFAUT, un interrupteur par règle : R198, la défense se place où la passe arrive (pendant le vol d'une
    /// passe attendue qui arrive à « axe.distance_danger » ou moins du but, la zone de danger, le ballon du bloc, le recul
    /// de la ligne et les menaces lisent le point de rencontre ; sans effet sans R97) ; R199, près du but, le premier arrivé
    /// sort dès la frappe (à la place du choix de R126 ; sans effet sans R126) ; R200, on gêne le tireur de face (modèle du
    /// tir : la pression lue par un tir et son pied ne comptent que les adversaires placés devant lui) ; R201, les dépassés
    /// reviennent en courant (hors de la ligne défensive ; sans effet sans R107). Toutes éteintes : aucune ne se calcule,
    /// les empreintes sont celles d'avant. Aucun réglage nouveau. Hors du fichier de réglages ; le jeu ne les allume pas.
    /// Qui les allume : un test, l'option --avec-lot-14 de « ./simu match », « rejouer » et « lot --differencie » (les
    /// quatre, pour ces matchs seulement ; refusée sans les dix options des lots précédents), ou une situation (clé
    /// « regles_allumees », noms de <see cref="ReglesDuLot14"/>).
    /// </summary>
    public bool AvecDefenseQuiLitLArrivee { get; set; }

    /// <summary>R199 (lot 14, Décision), éteinte par défaut : voir <see cref="AvecDefenseQuiLitLArrivee"/>.</summary>
    public bool AvecFermetureDesLaFrappe { get; set; }

    /// <summary>R200 (lot 14, modèle du tir : Décision et Physique), éteinte par défaut : voir <see cref="AvecDefenseQuiLitLArrivee"/>.</summary>
    public bool AvecPressionDeFace { get; set; }

    /// <summary>R201 (lot 14, Décision), éteinte par défaut : voir <see cref="AvecDefenseQuiLitLArrivee"/>.</summary>
    public bool AvecRetourDefensif { get; set; }

    /// <summary>Les quatre règles du lot 14 d'un coup (R198 à R201) : pour l'écriture seulement ; chacune garde son interrupteur.</summary>
    public bool AvecLot14
    {
        get => AvecDefenseQuiLitLArrivee && AvecFermetureDesLaFrappe && AvecPressionDeFace && AvecRetourDefensif;
        set
        {
            AvecDefenseQuiLitLArrivee = value; AvecFermetureDesLaFrappe = value; AvecPressionDeFace = value; AvecRetourDefensif = value;
        }
    }

    /// <summary>
    /// LOT 14b, « étalonnage de la précision » (décision de Raphaël du 2026-12-23). ÉTEINT PAR DÉFAUT. Allumé, la dispersion
    /// d'un tir (R131 : largeur et hauteur) est multipliée par UN coefficient, « tir.coefficient_dispersion_match », le
    /// même pour toutes les situations ; la loi mesurée (v^0,505 et v^2,06, cou-de-pied, pied faible) reste. Ce coefficient
    /// est ÉTALONNÉ sur la part de tirs cadrés réelle (35 à 41 %, table 05), pas sur les buts : valeur sans source publiée
    /// (aucune étude ne mesure la dispersion d'un tir en match ; fiche tactique 10). La recherche qui l'a fixé est gardée
    /// dans specs/moteur-de-match/calculs/etalonnage_de_la_precision/. Sans effet sans R131. Éteint : aucune multiplication,
    /// les empreintes sont celles d'avant. Qui l'allume : un test, ou l'option --avec-lot-14b de « ./simu match »,
    /// « rejouer » et « lot --differencie » (refusée sans les onze options des lots précédents, --avec-lot-14 comprise).
    /// Il n'est pas dans <see cref="AvecLot14"/> : --avec-lot-14 seule ne l'allume pas, et une situation ne l'allume pas.
    /// </summary>
    public bool AvecPrecisionEtalonnee { get; set; }

    /// <summary>R198 à R201 : les compteurs hors journal « Lot 14 » du dernier match ou de la dernière situation.</summary>
    public CompteursDuLot14? CompteursDuLot14 { get; private set; }

    /// <summary>
    /// LOT 15, « coups de pied arrêtés et cartons » (R202 à R211 ; specs/moteur-de-match/15-lot-coups-de-pied-arretes-et-cartons.md).
    /// ÉTEINTES PAR DÉFAUT, une par règle : R202, le penalty (une faute dans la surface du fautif se tire à 11 m, tout le
    /// monde dehors, le gardien choisit un côté avant la frappe ; sans effet sans R135) ; R203, le corner (ballon sorti
    /// derrière la ligne de but après un défenseur ou son gardien) ; R204, l'arrêt au bout des bras repousse le ballon
    /// (sans effet sans R135) ; R205, se placer, courir, centrer sur corner (sans effet sans R203) ; R206, la tête au but :
    /// c'est R178 du lot « jeu ouvert », avec SON interrupteur <see cref="AvecTeteAuBut"/> (sans effet sans R133) ; R207, le
    /// coup franc tiré directement, vol avec gravité (sans effet sans R133) ; R208, le mur ; R209, le coup franc envoyé dans
    /// la surface ; R210, le carton suit la nature de la faute (aucun tirage) ; R211, l'exclu sort (sans effet sans R210).
    /// Toutes éteintes : aucune ne se calcule, les empreintes sont celles d'avant. Huit réglages nouveaux, lus règles
    /// allumées ou non. Qui les allume : un test, l'option --avec-lot-15 de « ./simu match », « rejouer » et
    /// « lot --differencie » (les dix, pour ces matchs seulement ; refusée sans les douze options des lots précédents,
    /// --avec-lot-14b comprise), ou une situation (clé « regles_allumees », noms de <see cref="ReglesDuLot15"/>).
    /// </summary>
    public bool AvecPenalty { get; set; }

    /// <summary>R203 (lot 15, Physique), éteinte par défaut : voir <see cref="AvecPenalty"/>.</summary>
    public bool AvecCorner { get; set; }

    /// <summary>R204 (lot 15, Physique), éteinte par défaut : voir <see cref="AvecPenalty"/>.</summary>
    public bool AvecArretRepousse { get; set; }

    /// <summary>R205 (lot 15, Décision), éteinte par défaut : voir <see cref="AvecPenalty"/>.</summary>
    public bool AvecPlacementSurCorner { get; set; }

    /// <summary>R207 (lot 15, modèle du tir, Décision et Physique), éteinte par défaut : voir <see cref="AvecPenalty"/>.</summary>
    public bool AvecCoupFrancDirect { get; set; }

    /// <summary>R208 (lot 15, Décision), éteinte par défaut : voir <see cref="AvecPenalty"/>.</summary>
    public bool AvecMur { get; set; }

    /// <summary>R209 (lot 15, Décision), éteinte par défaut : voir <see cref="AvecPenalty"/>.</summary>
    public bool AvecCoupFrancDansLaSurface { get; set; }

    /// <summary>R210 (lot 15, Physique), éteinte par défaut : voir <see cref="AvecPenalty"/>.</summary>
    public bool AvecCartons { get; set; }

    /// <summary>R211 (lot 15, Physique et boucle), éteinte par défaut : voir <see cref="AvecPenalty"/>.</summary>
    public bool AvecExclusion { get; set; }

    /// <summary>Les dix règles du lot 15 d'un coup (R202 à R211, R206 étant <see cref="AvecTeteAuBut"/>) : pour l'écriture seulement ; chacune garde son interrupteur.</summary>
    public bool AvecLot15
    {
        get => AvecPenalty && AvecCorner && AvecArretRepousse && AvecPlacementSurCorner && AvecTeteAuBut && AvecCoupFrancDirect && AvecMur
            && AvecCoupFrancDansLaSurface && AvecCartons && AvecExclusion;
        set
        {
            AvecPenalty = value; AvecCorner = value; AvecArretRepousse = value; AvecPlacementSurCorner = value; AvecTeteAuBut = value;
            AvecCoupFrancDirect = value; AvecMur = value; AvecCoupFrancDansLaSurface = value; AvecCartons = value; AvecExclusion = value;
        }
    }

    /// <summary>R202 à R211 : les compteurs hors journal « Lot 15 » du dernier match ou de la dernière situation.</summary>
    public CompteursDuLot15? CompteursDuLot15 { get; private set; }

    /// <summary>R246 (lot 36) : les compteurs hors journal du dernier match ou de la dernière situation (rien n'est compté règle éteinte).</summary>
    public CompteursDuLot36? CompteursDuLot36 { get; private set; }

    /// <summary>Les neuf interrupteurs propres au lot 15 tels que ce moteur les règle, et le rappel de R178 ; « depart » : la situation, qui peut en allumer (rien pour un match).</summary>
    private InterrupteursDuLot15 Lot15(Valeur? depart, InterrupteursDuJeuOuvert jeuOuvert)
    {
        bool Allumee(bool interrupteur, string regle) => interrupteur || (depart != null && RegleAllumee(depart, regle));
        return new InterrupteursDuLot15(
            Allumee(AvecPenalty, ReglePenalty), Allumee(AvecCorner, RegleCorner), Allumee(AvecArretRepousse, RegleArretRepousse),
            Allumee(AvecPlacementSurCorner, ReglePlacementSurCorner), Allumee(AvecCoupFrancDirect, RegleCoupFrancDirect), Allumee(AvecMur, RegleMur),
            Allumee(AvecCoupFrancDansLaSurface, RegleCoupFrancDansLaSurface), Allumee(AvecCartons, RegleCartons), Allumee(AvecExclusion, RegleExclusion))
        { TeteAuBut = jeuOuvert.TeteAuBut };
    }

    /// <summary>Les quatre interrupteurs du lot 14 (et celui du lot 14b) tels que ce moteur les règle ; « depart » : la situation, qui peut en allumer (rien pour un match).</summary>
    private InterrupteursDuLot14 Lot14(Valeur? depart)
    {
        bool Allumee(bool interrupteur, string regle) => interrupteur || (depart != null && RegleAllumee(depart, regle));
        return new InterrupteursDuLot14(
            Allumee(AvecDefenseQuiLitLArrivee, RegleDefenseQuiLitLArrivee), Allumee(AvecFermetureDesLaFrappe, RegleFermetureDesLaFrappe),
            Allumee(AvecPressionDeFace, ReglePressionDeFace), Allumee(AvecRetourDefensif, RegleRetourDefensif),
            // Lot 14b : hors des quatre règles ; aucune situation ne l'allume (pas de nom de situation).
            PrecisionEtalonnee: AvecPrecisionEtalonnee);
    }

    /// <summary>R131 à R139 : les compteurs hors journal « Tir et gardien » du dernier match ou de la dernière situation.</summary>
    public CompteursDuTirEtDuGardien? CompteursDuTirEtDuGardien { get; private set; }

    /// <summary>Le modèle du tir de la Physique du dernier match ou de la dernière situation (pour écrire les compteurs : les parts de vitesse, le nombre de points).</summary>
    public ModeleDuTir? ModeleDuTir { get; private set; }

    /// <summary>Les neuf interrupteurs du chantier 2 tels que ce moteur les règle ; « depart » : la situation, qui peut en allumer (rien pour un match).</summary>
    private InterrupteursDuTirEtDuGardien TirEtGardien(Valeur? depart)
    {
        bool Allumee(bool interrupteur, string regle) => interrupteur || (depart != null && RegleAllumee(depart, regle));
        return new InterrupteursDuTirEtDuGardien(
            Allumee(AvecDispersionDuTir, RegleDispersionDuTir), Allumee(AvecPiedDuTir, ReglePiedDuTir),
            Allumee(AvecChanceDuTirUnique, RegleChanceDuTirUnique), Allumee(AvecChoixDeLaVisee, RegleChoixDeLaVisee),
            Allumee(AvecArretDuGardien, RegleArretDuGardien), Allumee(AvecGardienSurLaBissectrice, RegleGardienBissectrice),
            Allumee(AvecGardienQuiMonte, RegleGardienMonte), Allumee(AvecGardienSortOuTient, RegleGardienSortOuTient),
            Allumee(AvecGardienSelonSesAttributs, RegleGardienAttributsDeCourse));
    }

    /// <summary>
    /// Chantier 2 : le champ d'en-tête « attributs_par_defaut », la liste triée des attributs nouveaux (« pied »,
    /// « pied_faible », « reflexes ») qu'au moins un joueur des deux équipes n'a pas dans son fichier et qui sont donc lus
    /// à leur valeur par défaut (« droit », 50, 50). Écrit seulement quand une règle allumée les lit (R132 avec R131, R135)
    /// et qu'il en manque : chantier éteint, l'en-tête est celui d'avant.
    /// </summary>
    private static IReadOnlyList<Champ>? AttributsParDefaut(EntreeDuMatch entree, InterrupteursDuTirEtDuGardien regles)
    {
        if (!regles.LitLesAttributsNouveaux) return null;
        var lus = new List<string>();
        if (regles.DispersionDuTir && regles.PiedDuTir) { lus.Add(Etat.ModeleDuTir.AttributPied); lus.Add(Etat.ModeleDuTir.AttributPiedFaible); }
        if (regles.ArretDuGardien) lus.Add(Etat.ModeleDuTir.AttributReflexes);
        // D1 (lot de corrections du diagnostic, S109) : « reflexes » n'est lu que pour un gardien (R135) ; il ne compte donc
        // comme « lu par défaut » que si un GARDIEN ne l'a pas dans son fichier. Les deux autres se lisent pour tout tireur.
        string[] absents = lus.Where(nom => entree.Equipes.A.Joueurs.Concat(entree.Equipes.B.Joueurs)
            .Where(j => nom != Etat.ModeleDuTir.AttributReflexes || MiseEnPlace.EstGardien(j))
            .Any(j => j.Qualites.Sorte != SorteDeValeur.Objet || j.Qualites.Chercher(nom) is null or { EstNul: true }))
            .OrderBy(nom => nom, StringComparer.Ordinal).ToArray();
        return absents.Length == 0 ? null : new[] { new Champ("attributs_par_defaut", Valeur.Liste(absents.Select(Valeur.De))) };
    }

    /// <summary>R116 à R118 : les compteurs hors journal du dernier match ou de la dernière situation (rien n'est compté lot éteint).</summary>
    public CompteursDeLaFermeture? CompteursDeLaFermeture { get; private set; }

    /// <summary>
    /// R115 (2026-12-15) : les compteurs hors journal de la désignation du dernier match ou de la dernière situation jouée
    /// par ce moteur (cadreurs dépassés, rang 2, relais du cas (e) relu, allers-retours, test 23). Jamais dans le journal.
    /// </summary>
    public CompteursDeLaDesignation? CompteursDeLaDesignation { get; private set; }

    /// <summary>
    /// R106 et R107 (2026-12-15) : les compteurs hors journal du dernier match ou de la dernière situation jouée par ce
    /// moteur (relais du cas (e), rang décisif, joueurs-pas de retour de la ligne). Rien avant le premier ; jamais dans le journal.
    /// </summary>
    public CompteursDeLaCompensation? CompteursDeLaCompensation { get; private set; }

    /// <summary>
    /// Tests seulement (tâche 2.2i, test de sens 6) : les tirages imposés au premier défenseur candidat qui lit une
    /// passe : un U par option du porteur, dans l'ordre de R32, puis U_i (DecisionDesJoueurs.TiragesDeLaPremiereLecture).
    /// Le jeu ne s'en sert jamais.
    /// </summary>
    public IReadOnlyList<double>? TiragesDeLaPremiereLecture { get; init; }

    /// <summary>
    /// La clé facultative du départ d'une situation : les règles que la variante éteint, et les noms des règles
    /// connues. Les mêmes noms que dans LectureDesSituations (module Données, que ce moteur ne lit pas) : un test les compare.
    /// </summary>
    public const string CleDesReglesEteintes = "regles_eteintes", RegleRetoucheDeLAxeDu14 = "axe_retouche_du_14", RegleAnticipation = "anticipation",
        RegleCompensation = "compensation", RegleAccesAuPointDeCadrage = "acces_au_point_de_cadrage",
        RegleDuelAerien = "duel_aerien", ReglePointDeTete = "point_de_tete", RegleTeteSansDuel = "tete_sans_duel", RegleDegagementDeLaTete = "degagement_de_la_tete",
        RegleCouvertureDuDuel = "couverture_du_duel", RegleTirDeRepli = "tir_de_repli";

    /// <summary>Les règles qu'une situation peut éteindre, dans l'ordre de LectureDesSituations.ReglesQuOnPeutEteindre.</summary>
    public static readonly IReadOnlyList<string> ReglesQuOnPeutEteindre = new[] { RegleRetoucheDeLAxeDu14, RegleAnticipation, RegleCompensation, RegleAccesAuPointDeCadrage,
        RegleDuelAerien, ReglePointDeTete, RegleTeteSansDuel, RegleDegagementDeLaTete, RegleCouvertureDuDuel, RegleTirDeRepli };

    /// <summary>
    /// La clé facultative du départ d'une situation (2026-12-15, tour 3) : les règles éteintes par défaut que la situation
    /// allume, et leurs noms. Les mêmes que dans LectureDesSituations : un test les compare.
    /// </summary>
    public const string CleDesReglesAllumees = "regles_allumees", RegleRetoucheDuVaEtVient = "retouche_du_va_et_vient",
        RegleOmbreDeCouverture = "ombre_de_couverture", RegleRepartitionDesLignes = "repartition_des_lignes", RegleLignesDejaFermees = "lignes_deja_fermees",
        RegleSortieCouverte = "sortie_couverte", RegleAngleDeSortie = "angle_de_sortie", RegleCouvreurAuPoint = "couvreur_au_point",
        ReglePartageDeLaLigne = "partage_de_la_ligne", RegleProfondeurDeSortie = "profondeur_de_sortie", RegleApprocheFreinee = "approche_freinee",
        RegleResserrementDeLaLigne = "resserrement_de_la_ligne",
        ReglePressionSurLaPasse = "pression_sur_la_passe", RegleDeclencheursDePression = "declencheurs_de_pression", RegleSortantEngage = "sortant_engage",
        RegleMargeDeMaintien = "marge_de_maintien", RegleFuiteSeule = "fuite_seule",
        // Chantier 2 (R131 à R139). « gardien_sort_ou_tient » est distinct de « sortir ou tenir » des défenseurs (R119 à R125).
        RegleDispersionDuTir = "dispersion_du_tir", ReglePiedDuTir = "pied_du_tir", RegleChanceDuTirUnique = "chance_du_tir_unique",
        RegleChoixDeLaVisee = "choix_de_la_visee", RegleArretDuGardien = "arret_du_gardien", RegleGardienBissectrice = "gardien_bissectrice",
        RegleGardienMonte = "gardien_monte", RegleGardienSortOuTient = "gardien_sort_ou_tient", RegleGardienAttributsDeCourse = "gardien_attributs_de_course",
        // Chantier 3 (R140 à R148). « sans_tir_de_repli » (R148) s'ALLUME ; « tir_de_repli » (R113) s'éteint par « regles_eteintes ».
        RegleUniteDeBut = "unite_de_but", RegleLieuLitLaDefense = "lieu_lit_la_defense", RegleCourseLibre = "course_libre", ReglePerteLue = "perte_lue",
        RegleAttenteDuDemarquage = "attente_du_demarquage", RegleDribbleCommeLeDuel = "dribble_comme_le_duel", RegleCentreAileLibre = "centre_aile_libre",
        RegleConduiteLeLongDeLAile = "conduite_le_long_de_l_aile", RegleSansTirDeRepli = "sans_tir_de_repli",
        // Chantier 4 (R149 à R157), dans l'ordre.
        RegleMenaceSansBallon = "menace_sans_ballon", RegleBlocQuiGlisse = "bloc_qui_glisse", RegleLigneQuiRecule = "ligne_qui_recule",
        RegleEngagementCouvert = "engagement_couvert", RegleCouvreurPremierArrive = "couvreur_premier_arrive", RegleResserrementEnZone = "resserrement_en_zone",
        RegleCorpsQuiBloque = "corps_qui_bloque", RegleDefenseProjetee = "defense_projetee", RegleGardienEntreSesPoteaux = "gardien_entre_ses_poteaux",
        // Lot de corrections du diagnostic (R158 à R163), dans l'ordre.
        ReglePorteeEstimee = "portee_du_gardien_estimee", RegleFrappeQuiMonte = "frappe_qui_monte", RegleFermetureDuPorteurLibre = "fermeture_du_porteur_libre",
        RegleSortieGardee = "sortie_gardee", RegleGardienQuiAnticipe = "gardien_qui_anticipe", RegleGardienQuiFermeLAngle = "gardien_ferme_l_angle",
        // Lot « valeur de la possession » (R164 à R169), dans l'ordre.
        ReglePossessionAPlusieursCoups = "possession_a_plusieurs_coups", RegleMemeTirPartout = "meme_tir_partout",
        RegleConduiteCommeLeDuel = "conduite_comme_le_duel", RegleAttenteCommeLeDuel = "attente_comme_le_duel",
        RegleTirConsommeLaPossession = "tir_consomme_la_possession", RegleAttenteSansLeMemeTir = "attente_sans_le_meme_tir",
        // Reprise du 2026-12-21 : le duel prévu de R166 et R167 fait les mêmes pas que le moteur (DP1 à DP5).
        RegleDuelPrevuCommeLeMoteur = "duel_prevu_comme_le_moteur",
        // Chantier 5 (R170 à R173), dans l'ordre.
        RegleTeteASaPortee = "tete_a_sa_portee", ReglePremierContactDispute = "premier_contact_dispute",
        RegleFauteSurDribble = "faute_sur_dribble", RegleFauteAerienne = "faute_aerienne",
        // Lot « jeu ouvert » (R174 à R185), dans l'ordre ; R185 n'est pas codée (l'allumer est refusé) ; R178 est codée par le lot 15 (R206).
        RegleReceptionDisputee = "reception_disputee", RegleEspaceQuiVaut = "espace_qui_vaut", RegleSuiteDuChoc = "suite_du_choc",
        RegleCentreVersUnPartenaire = "centre_vers_un_partenaire", RegleTeteAuBut = "tete_au_but", RegleAppelsDansLaSurface = "appels_dans_la_surface",
        RegleRetardQuiRalentit = "retard_qui_ralentit", RegleSuivantQuiSort = "suivant_qui_sort", RegleTacleSurLaSituation = "tacle_sur_la_situation",
        RegleFauteDuRetard = "faute_du_retard", RegleDernierQuiEngage = "dernier_qui_engage", ReglePremiereTouche = "premiere_touche",
        // Lot 12 (R186 à R192), dans l'ordre.
        RegleGardienQuiReagit = "gardien_qui_reagit", RegleViseeParZone = "visee_par_zone", RegleSoutien = "soutien",
        RegleArriveeDeLaDeuxiemeLigne = "arrivee_deuxieme_ligne", RegleEntreLesLignes = "entre_les_lignes",
        RegleDecrochageOuProfondeur = "decrochage_ou_profondeur", RegleInterieurOuLargeur = "interieur_ou_largeur",
        // Lot 13 (R193 à R197), dans l'ordre.
        RegleGardienQuiSuitLaPasse = "gardien_suit_la_passe", RegleGardienQuiGardeLaPasse = "gardien_garde_la_passe", RegleGardienPose = "gardien_pose",
        RegleContrePiedDuGardien = "contre_pied_du_gardien", ReglePauseQuiEffaceLesDuels = "pause_efface_les_duels",
        // Lot 14 (R198 à R201), dans l'ordre.
        RegleDefenseQuiLitLArrivee = "defense_lit_l_arrivee", RegleFermetureDesLaFrappe = "fermeture_des_la_frappe", ReglePressionDeFace = "pression_de_face",
        RegleRetourDefensif = "retour_defensif",
        // Lot 15 (R202 à R211), dans l'ordre ; R206 est « tete_au_but », le nom de R178.
        ReglePenalty = "penalty", RegleCorner = "corner", RegleArretRepousse = "arret_repousse", ReglePlacementSurCorner = "placement_sur_corner",
        RegleCoupFrancDirect = "coup_franc_direct", RegleMur = "mur", RegleCoupFrancDansLaSurface = "coup_franc_dans_la_surface",
        RegleCartons = "cartons", RegleExclusion = "exclusion";

    /// <summary>Les neuf noms de situation propres au lot 15, dans l'ordre (R202 à R205, R207 à R211 ; R206 s'allume par « tete_au_but »).</summary>
    public static readonly IReadOnlyList<string> ReglesDuLot15 = new[] { ReglePenalty, RegleCorner, RegleArretRepousse, ReglePlacementSurCorner,
        RegleCoupFrancDirect, RegleMur, RegleCoupFrancDansLaSurface, RegleCartons, RegleExclusion };

    /// <summary>Les quatre noms de situation du lot 14, dans l'ordre (R198 à R201).</summary>
    public static readonly IReadOnlyList<string> ReglesDuLot14 = new[] { RegleDefenseQuiLitLArrivee, RegleFermetureDesLaFrappe, ReglePressionDeFace, RegleRetourDefensif };

    /// <summary>Les cinq noms de situation du lot 13, dans l'ordre (R193 à R197).</summary>
    public static readonly IReadOnlyList<string> ReglesDuLot13 = new[] { RegleGardienQuiSuitLaPasse, RegleGardienQuiGardeLaPasse, RegleGardienPose,
        RegleContrePiedDuGardien, ReglePauseQuiEffaceLesDuels };

    /// <summary>Les sept noms de situation du lot 12, dans l'ordre (R186 à R192).</summary>
    public static readonly IReadOnlyList<string> ReglesDuLot12 = new[] { RegleGardienQuiReagit, RegleViseeParZone, RegleSoutien, RegleArriveeDeLaDeuxiemeLigne,
        RegleEntreLesLignes, RegleDecrochageOuProfondeur, RegleInterieurOuLargeur };

    /// <summary>Les douze noms de situation du lot « jeu ouvert », dans l'ordre (R174 à R185).</summary>
    public static readonly IReadOnlyList<string> ReglesDuJeuOuvert = new[] { RegleReceptionDisputee, RegleEspaceQuiVaut, RegleSuiteDuChoc, RegleCentreVersUnPartenaire,
        RegleTeteAuBut, RegleAppelsDansLaSurface, RegleRetardQuiRalentit, RegleSuivantQuiSort, RegleTacleSurLaSituation, RegleFauteDuRetard, RegleDernierQuiEngage,
        ReglePremiereTouche };

    /// <summary>Les règles qu'une situation peut allumer, dans l'ordre de LectureDesSituations.ReglesQuOnPeutAllumer.</summary>
    public static readonly IReadOnlyList<string> ReglesQuOnPeutAllumer = new[] { RegleRetoucheDuVaEtVient, RegleOmbreDeCouverture, RegleRepartitionDesLignes, RegleLignesDejaFermees,
        RegleSortieCouverte, RegleAngleDeSortie, RegleCouvreurAuPoint, ReglePartageDeLaLigne, RegleProfondeurDeSortie, RegleApprocheFreinee, RegleResserrementDeLaLigne,
        ReglePressionSurLaPasse, RegleDeclencheursDePression, RegleSortantEngage, RegleMargeDeMaintien, RegleFuiteSeule,
        RegleDispersionDuTir, ReglePiedDuTir, RegleChanceDuTirUnique, RegleChoixDeLaVisee, RegleArretDuGardien, RegleGardienBissectrice,
        RegleGardienMonte, RegleGardienSortOuTient, RegleGardienAttributsDeCourse,
        RegleUniteDeBut, RegleLieuLitLaDefense, RegleCourseLibre, ReglePerteLue, RegleAttenteDuDemarquage, RegleDribbleCommeLeDuel,
        RegleCentreAileLibre, RegleConduiteLeLongDeLAile, RegleSansTirDeRepli,
        RegleMenaceSansBallon, RegleBlocQuiGlisse, RegleLigneQuiRecule, RegleEngagementCouvert, RegleCouvreurPremierArrive, RegleResserrementEnZone,
        RegleCorpsQuiBloque, RegleDefenseProjetee, RegleGardienEntreSesPoteaux,
        ReglePorteeEstimee, RegleFrappeQuiMonte, RegleFermetureDuPorteurLibre, RegleSortieGardee, RegleGardienQuiAnticipe, RegleGardienQuiFermeLAngle,
        ReglePossessionAPlusieursCoups, RegleMemeTirPartout, RegleConduiteCommeLeDuel, RegleAttenteCommeLeDuel, RegleTirConsommeLaPossession, RegleAttenteSansLeMemeTir,
        RegleDuelPrevuCommeLeMoteur,
        RegleTeteASaPortee, ReglePremierContactDispute, RegleFauteSurDribble, RegleFauteAerienne,
        RegleReceptionDisputee, RegleEspaceQuiVaut, RegleSuiteDuChoc, RegleCentreVersUnPartenaire, RegleTeteAuBut, RegleAppelsDansLaSurface,
        RegleRetardQuiRalentit, RegleSuivantQuiSort, RegleTacleSurLaSituation, RegleFauteDuRetard, RegleDernierQuiEngage, ReglePremiereTouche,
        RegleGardienQuiReagit, RegleViseeParZone, RegleSoutien, RegleArriveeDeLaDeuxiemeLigne, RegleEntreLesLignes, RegleDecrochageOuProfondeur, RegleInterieurOuLargeur,
        RegleGardienQuiSuitLaPasse, RegleGardienQuiGardeLaPasse, RegleGardienPose, RegleContrePiedDuGardien, ReglePauseQuiEffaceLesDuels,
        RegleDefenseQuiLitLArrivee, RegleFermetureDesLaFrappe, ReglePressionDeFace, RegleRetourDefensif,
        ReglePenalty, RegleCorner, RegleArretRepousse, ReglePlacementSurCorner, RegleCoupFrancDirect, RegleMur, RegleCoupFrancDansLaSurface, RegleCartons, RegleExclusion };

    /// <summary>
    /// La clé facultative du départ d'une situation (chantier 5, S118 à S121) : le ballon libre posé au pas 0 est une passe
    /// déjà en vol, { "passeur": { "equipe", "numero" }, "vise": numéro ou null }, dont les réactions sont écoulées pour
    /// tous. Le même nom que dans le fichier de la situation (LectureDesSituations).
    /// </summary>
    public const string CleDeLaFrappeEnCours = "frappe_en_cours";

    /// <summary>
    /// La clé facultative du départ d'une situation (chantier 5, S121) : les tirages imposés du premier duel aérien,
    /// { "u_physique": U, "u_arbitre": U ou null, "z": z ou null }. Le même nom que dans le fichier de la situation.
    /// </summary>
    public const string CleDesTiragesDuDuelAerien = "tirages_du_premier_duel_aerien";

    /// <summary>La clé facultative du départ d'une situation : par équipe, les membres de la ligne défensive et son meneur (voir LectureDesSituations).</summary>
    public const string CleDesLignesDefensives = "lignes_defensives";

    /// <summary>
    /// La clé facultative du départ d'une situation (S23) : [U, z], les tirages du premier contrôle avec tirage. Le
    /// même nom que dans le fichier de la situation (LectureDesSituations, module Données, que ce moteur ne lit pas).
    /// </summary>
    public const string CleDesTiragesDuControle = "tirages_du_premier_controle";

    /// <summary>
    /// La clé facultative du départ d'une situation (S56 reposée, 2026-12-15, « s56-part ») : les tirages de lecture
    /// imposés d'un défenseur à une lecture de R104. Le même nom que dans le fichier de la situation (LectureDesSituations).
    /// </summary>
    public const string CleDesTiragesDeLecture = "tirages_de_lecture";

    /// <summary>
    /// La clé facultative du départ d'une situation (S54, tâche 2.3c) : les joueurs éliminés dès le départ et, s'il y a lieu,
    /// marqués « en retour ». Le même nom que dans le fichier de la situation (LectureDesSituations).
    /// </summary>
    public const string CleDesElimines = "elimines_au_depart";

    /// <summary>Lot 15 (S160) : la clé facultative des joueurs déjà avertis d'un carton jaune au départ d'une situation (contrôlée par LectureDesSituations).</summary>
    public const string CleDesAvertis = "avertis_au_depart";

    /// <summary>
    /// Chantier 5, clé « frappe_en_cours » d'une situation : dit à la Physique que le ballon libre du départ est une passe
    /// déjà en vol du passeur nommé vers le visé nommé (ou vers personne). Sans la clé, rien.
    /// </summary>
    private static void PoserLaFrappeEnCours(Valeur depart, EtatDuMatch etat, PhysiqueDuPas physique)
    {
        if (depart.Chercher(CleDeLaFrappeEnCours) is not { EstNul: false } frappe) return;
        Valeur qui = MiseEnPlace.Champ(frappe, "passeur");
        string equipe = MiseEnPlace.Champ(qui, "equipe").EnTexte();
        long numero = MiseEnPlace.Champ(qui, "numero").EnEntier();
        JoueurSurLeTerrain Joueur(long n) => etat.Joueurs.FirstOrDefault(j => j.Equipe == equipe && j.Numero == n)
            ?? throw new ErreurDEntree($"La clé « {CleDeLaFrappeEnCours} » de la situation nomme le joueur {n} de l'équipe {equipe}, qui n'est pas posé dans « joueurs ».");
        Valeur vise = MiseEnPlace.Champ(frappe, "vise");
        physique.PoserUneFrappeEnCours(etat, Joueur(numero), vise.EstNul ? null : Joueur(vise.EnEntier()));
    }

    public IEnumerable<LigneDuJournal> Jouer(EntreeDuMatch entree)
    {
        // --- Ce que la version 1 refuse, avant d'écrire la moindre ligne.
        if (entree.Interventions.Count > 0)
            throw new ErreurDEntree("Le moteur agents ne connaît pas encore les interventions en cours de match : la liste doit être vide.");
        // Sans « depart », c'est un match complet ; avec, une situation de test.
        return entree.Depart == null ? JouerLeMatch(entree) : JouerLaSituation(entree, entree.Depart);
    }

    /// <summary>
    /// Garde-fou technique (plan, détail de 1.4c2, point 4) : le nombre de pas qu'une période ne peut pas
    /// dépasser, ballon mort compris. Six heures à dix pas par seconde. Une constante du moteur, pas une
    /// valeur d'équilibrage : elle n'est jamais atteinte dans un match sain, et ne sert qu'à arrêter par une
    /// erreur claire un match où le ballon ne reviendrait plus en jeu (une remise que personne ne tire).
    /// </summary>
    public const long PlafondDePasParPeriode = 216_000;

    public const int NombreDePeriodes = 2;

    /// <summary>
    /// Un match complet (tâche 1.4c2 ; R4, R5). Le pas d'ouverture d'une période est un état de départ :
    /// rien n'y est joué (tranché par le CEO, fiche de mission 1.4c2). Première période : le pas 0.
    /// Seconde : le pas qui suit le « fin_de_periode » de la première. À ce pas, la boucle pose les
    /// joueurs, écrit « debut_de_periode », « possession », « phase », « remise_en_jeu », puis la trame.
    /// </summary>
    private IEnumerable<LigneDuJournal> JouerLeMatch(EntreeDuMatch entree)
    {
        var reglages = new LecteurDeReglages(entree.ReglagesMoteur);
        EtatDuMatch etat = MiseEnPlace.PourUnMatch(entree);
        // Chantier 2 (R131 à R139) : les neuf interrupteurs, les mêmes pour la Décision et la Physique.
        InterrupteursDuTirEtDuGardien tirEtGardien = TirEtGardien(null);
        // Chantier 3 (R140 à R148) : les neuf interrupteurs de la valeur du jeu ; R140 sans R133, ou R148 sans R140 et R141 : refus.
        InterrupteursDeLaValeurDuJeu valeurDuJeu = ValeurDuJeu(null, tirEtGardien);
        // Chantier 4 (R149 à R157) : les neuf interrupteurs de la défense collective, les mêmes pour la Décision et la Physique.
        InterrupteursDeLaDefenseCollective defenseCollective = DefenseCollective(null);
        // Lot de corrections du diagnostic (R158 à R163) : les six interrupteurs et les compteurs, les mêmes pour la Décision et la Physique.
        InterrupteursDesCorrectionsDuDiagnostic corrections = CorrectionsDuDiagnostic(null);
        var compteursDesCorrections = new CompteursDesCorrectionsDuDiagnostic { Regles = corrections };
        InterrupteursDuJeuOuvert jeuOuvert = JeuOuvert(null);
        var compteursDuJeuOuvert = new CompteursDuJeuOuvert { Regles = jeuOuvert };
        // Lot 12 (R186 à R192) : les sept interrupteurs et les compteurs, les mêmes pour la Décision et la Physique.
        InterrupteursDuLot12 lot12 = Lot12(null);
        var compteursDuLot12 = new CompteursDuLot12 { Regles = lot12 };
        CompteursDuLot12 = compteursDuLot12;
        // Lot 13 (R193 à R197) : les cinq interrupteurs et les compteurs, les mêmes pour la Décision et la Physique.
        InterrupteursDuLot13 lot13 = Lot13(null);
        var compteursDuLot13 = new CompteursDuLot13 { Regles = lot13 };
        CompteursDuLot13 = compteursDuLot13;
        // Lot 14 (R198 à R201) : les quatre interrupteurs et les compteurs, les mêmes pour la Décision et la Physique.
        InterrupteursDuLot14 lot14 = Lot14(null);
        var compteursDuLot14 = new CompteursDuLot14 { Regles = lot14 };
        CompteursDuLot14 = compteursDuLot14;
        // Lot 15 (R202 à R211) : les interrupteurs et les compteurs, les mêmes pour la Décision et la Physique.
        InterrupteursDuLot15 lot15 = Lot15(null, jeuOuvert);
        var compteursDuLot15 = new CompteursDuLot15 { Regles = lot15 };
        CompteursDuLot15 = compteursDuLot15;
        var compteursDuLot36 = new CompteursDuLot36();
        CompteursDuLot36 = compteursDuLot36;
        CompteursDesCorrectionsDuDiagnostic = compteursDesCorrections;
        var vraie = new DecisionDesJoueurs(reglages, etat.Longueur, etat.Largeur,
            new[]
            {
                new EquipeDeDecision(Evenement.EquipeA, entree.Equipes.A.Tactique),
                new EquipeDeDecision(Evenement.EquipeB, entree.Equipes.B.Tactique),
            },
            Array.Empty<PosteImpose>())
        {
            LigneLueALAncienne = LigneDePasseALAncienne, SansProtectionDeLAxe = SansProtectionDeLAxe, SansLaRetoucheDu14 = SansLaRetoucheDeLAxeDu14,
            SansAnticipation = SansAnticipation, TiragesDeLaPremiereLecture = TiragesDeLaPremiereLecture,
            LectureDuPasseurJusquaD = LectureDuPasseurJusquaD, SansTacleNiDribble = SansTacleNiDribble,
            SansCompensation = SansCompensation, SansAccesAuPointDeCadrage = SansAccesAuPointDeCadrage,
            AvecRetoucheDuVaEtVient = AvecRetoucheDuVaEtVient, SansCouvertureDuDuel = SansCouvertureDuDuel,
            SansTirDeRepli = SansTirDeRepli,
            AvecOmbreDeCouverture = AvecOmbreDeCouverture, AvecRepartitionDesLignes = AvecRepartitionDesLignes, AvecLignesDejaFermees = AvecLignesDejaFermees,
            AvecSortieCouverte = AvecSortieCouverte, AvecAngleDeSortie = AvecAngleDeSortie, AvecCouvreurAuPoint = AvecCouvreurAuPoint,
            AvecPartageDeLaLigne = AvecPartageDeLaLigne, AvecProfondeurDeSortie = AvecProfondeurDeSortie, AvecApprocheFreinee = AvecApprocheFreinee,
            AvecResserrementDeLaLigne = AvecResserrementDeLaLigne,
            AvecPressionSurLaPasse = AvecPressionSurLaPasse, AvecDeclencheurs = AvecDeclencheurs, AvecSortantEngage = AvecSortantEngage,
            AvecMargeDeMaintien = AvecMargeDeMaintien, AvecFuiteSeule = AvecFuiteSeule,
            TirEtGardien = tirEtGardien,
            ValeurDuJeu = valeurDuJeu, CourseLibreAvecReactionDePasse = CourseLibreAvecReactionDePasse, SansTriDesCandidats = SansTriDesCandidatsDeLecture,
            DefenseCollective = defenseCollective,
            CorrectionsDuDiagnostic = corrections, CompteursDesCorrectionsDuDiagnostic = compteursDesCorrections,
            ValeurDeLaPossession = ValeurDeLaPossession(null), SansReductionsDeLaPossession = SansReductionsDeLaPossession,
            JeuOuvert = jeuOuvert, CompteursDuJeuOuvert = compteursDuJeuOuvert,
            Lot12 = lot12, CompteursDuLot12 = compteursDuLot12,
            Lot13 = lot13, CompteursDuLot13 = compteursDuLot13,
            Lot14 = lot14, CompteursDuLot14 = compteursDuLot14,
            Lot15 = lot15, CompteursDuLot15 = compteursDuLot15, Lot16 = Lot16(), Lot17 = Lot17(),
            // Lot 18 (R219) : le centreur lit aussi R170 telle que la Physique la jouera.
            Lot18 = Lot18(), ContactsEtDuelsDeLaPhysique = ContactsEtDuels(null),
            Lot19 = Lot19(), Lot21 = Lot21(), Lot22 = Lot22(), Lot24 = Lot24(), Lot25 = Lot25(), Lot26 = Lot26(), Lot27 = Lot27(), Lot28 = Lot28(), Lot29 = Lot29(), Lot30 = Lot30(), Lot31 = Lot31(), Lot35 = Lot35(), Lot37 = Lot37(), Lot39 = Lot39(), Lot40 = Lot40(), Lot41 = Lot41(), Lot42 = Lot42(), Lot43 = Lot43(), Lot44 = Lot44(), Lot45 = Lot45(), Lot47 = Lot47(), Lot48 = Lot48(), Lot49 = Lot49(), Lot50 = Lot50(), Lot52 = Lot52(), Lot53 = Lot53(), Lot54 = Lot54(), Lot55 = Lot55(), Lot57 = Lot57(), Lot59 = Lot59(), Lot61 = Lot61(), Lot62 = Lot62(), Lot63 = Lot63(), Lot64 = Lot64(), FluxDuDribble = AvecLeDribbleSEngage ? Hasard.Flux(entree.Graine, MoteurAgents.FluxDuDribble) : null,
            ObservateurDesNotes = NotesDuPorteur,
        };
        CompteursDuJeuOuvert = compteursDuJeuOuvert;
        CompteursDeLaValeurDuJeu = vraie.CompteursDeLaValeurDuJeu;
        CompteursDeLaValeurDeLaPossession = vraie.CompteursDeLaValeurDeLaPossession;
        vraie.CompteursDeLaValeurDeLaPossession.Horloge = ChronometreDeLaPossession;
        DecisionDuDernierMatch = vraie;
        CompteursDeLaDefenseCollective = vraie.CompteursDeLaDefenseCollective;
        CompteursDeLaCompensation = vraie.CompteursDeLaCompensation;
        CompteursDeLaDesignation = vraie.CompteursDeLaDesignation;
        CompteursDeLaFermeture = vraie.CompteursDeLaFermeture;
        CompteursDeSortirOuTenir = vraie.CompteursDeSortirOuTenir;
        CompteursDuPressingSurLaPasse = vraie.CompteursDuPressingSurLaPasse;
        if (!vraie.TerrainDesPhotos)
            throw new ErreurDEntree(
                "Le moteur agents ne joue un match que sur le terrain entier : les photos d'une tactique sont écrites pour 105 m sur 68. " +
                "Écris « terrain »: { \"longueur\": 105, \"largeur\": 68 } dans les conditions du scénario (donnees/scenarios/).");
        IDecision decision = _decision ?? vraie;
        var physique = new PhysiqueDuPas(reglages)
        {
            FiltreAvantLeReceveur = !SansFiltreAvantLeReceveur, ControleALAncienne = ControleALAncienne, ViseAttendALAncienne = ReceveurViseALAncienne, DuelsAuSol = !SansDuelsAuSol,
            DuelAerien = !SansDuelAerien, PointDeTete = !SansPointDeTete, TeteSansDuel = !SansTeteSansDuel, DegagementDeLaTete = !SansDegagementDeLaTete,
            RepliDuTir = !SansTirDeRepli,
            TirEtGardien = tirEtGardien,
            CorpsQuiBloque = defenseCollective.CorpsQuiBloque, CompteursDeLaDefenseCollective = vraie.CompteursDeLaDefenseCollective,
            CorrectionsDuDiagnostic = corrections, CompteursDesCorrectionsDuDiagnostic = compteursDesCorrections,
            // Chantier 5 (R170 à R173) : les quatre interrupteurs, lus par la Physique seule.
            ContactsEtDuels = ContactsEtDuels(null),
            // Lot « jeu ouvert » : la Physique ne lit que R183 ; les compteurs sont ceux de la Décision.
            JeuOuvert = jeuOuvert, CompteursDuJeuOuvert = compteursDuJeuOuvert,
            Lot12 = lot12, CompteursDuLot12 = compteursDuLot12,
            Lot13 = lot13, CompteursDuLot13 = compteursDuLot13,
            Lot14 = lot14, CompteursDuLot14 = compteursDuLot14,
            Lot15 = lot15, CompteursDuLot15 = compteursDuLot15, Lot16 = Lot16(), Lot17 = Lot17(),
            Lot20 = Lot20(), Lot23 = Lot23(), Lot24 = Lot24(), Lot26 = Lot26(), Lot27 = Lot27(), Lot32 = Lot32(), Lot33 = Lot33(), Lot34 = Lot34(), Lot36 = Lot36(), Lot38 = Lot38(), Lot46 = Lot46(), Lot51 = Lot51(), Lot54 = Lot54(), Lot56 = Lot56(), Lot58 = Lot58(), Lot60 = Lot60(), Lot63 = Lot63(), Lot64 = Lot64(), CompteursDuLot36 = compteursDuLot36,
        };
        CompteursDeCourse = physique.Compteurs;
        CompteursDesDuels = physique.CompteursDesDuels;
        CompteursDuTirEtDuGardien = physique.CompteursDuTirEtDuGardien;
        CompteursDesContactsEtDuels = physique.CompteursDesContactsEtDuels;
        ModeleDuTir = physique.ModeleDuTir;

        Hasard fluxDecision = Hasard.Flux(entree.Graine, FluxDecision);
        Hasard fluxPhysique = Hasard.Flux(entree.Graine, FluxPhysique);
        Hasard fluxArbitre = Hasard.Flux(entree.Graine, FluxArbitre);

        // L'en-tête : les lignes d'une équipe ne dépendent que de sa tactique et de ses joueurs, pas de leur place.
        yield return Entete.PourUnMatch(this, entree, PasParSeconde, "continues", TactiquesNonLues(entree, lot12),
            champsAjoutes: AttributsParDefaut(entree, tirEtGardien),
            facultatifs: new FacultatifsDEntete
            {
                // Le gardien reste provisoire tant que R135, R136 et R138 ne sont pas allumées toutes les trois (chantier 2).
                GardienProvisoire = tirEtGardien.GardienEncoreProvisoire,
                ReglagesMoteurNonLus = reglages.Fermer(),
                Zones = Zones(vraie),
            },
            facultatifsEquipeA: ChampsDEquipe(entree.Equipes.A, Evenement.EquipeA, vraie, etat),
            facultatifsEquipeB: ChampsDEquipe(entree.Equipes.B, Evenement.EquipeB, vraie, etat));

        var intentions = new Intention[etat.Joueurs.Count];
        long pas = 0;
        for (int periode = 1; periode <= NombreDePeriodes; periode++)
        {
            // --- Le pas d'ouverture : ni décision ni physique. Entre les deux périodes, aucun pas n'est joué (R5).
            if (periode > 1) pas++;
            etat.Pas = pas;
            // Aucune désignation ne passe d'une période à l'autre (plan, 2.2a point 6 ; précisions de R75, T2 et
            // T4) : effacée avant la photo du coup d'envoi, quelle que soit la Décision.
            etat.DesignationDeA = null;
            etat.DesignationDeB = null;
            // De même pour les marques « en anticipation » (R105) : celle encore ouverte au dernier pas de la période y a
            // déjà écrit son événement (FermerLesAnticipations) ; il n'en reste aucune ici, l'effacement est une sûreté.
            etat.AnticipationDeA = null;
            etat.AnticipationDeB = null;
            // R103 : aucune marque « en retour » ne passe d'une période à l'autre (le ballon mort l'a déjà levée ; sûreté).
            foreach (JoueurSurLeTerrain j in etat.Joueurs) j.EnRetourContre = null;
            // R197 (lot 13, éteinte dans le jeu) : la mi-temps efface aussi les suites d'un duel (R84). Aucun pas n'est joué
            // entre deux périodes (R5) : sans elle, une seconde d'élimination commencée à la 45e minute continue au coup
            // d'envoi suivant. Compté règle allumée ou non (hors journal) ; seulement entre deux périodes.
            if (periode > 1)
                foreach (JoueurSurLeTerrain j in etat.Joueurs)
                {
                    // Le premier pas joué de la période est le pas qui suit celui de l'ouverture.
                    if (j.ElimineJusquAuPas is long fin && fin >= pas + 1) compteursDuLot13.ElimesALaPause++;
                    if (j.PasDuDernierDuelAuSol is long duel && physique.DansLeDelaiDUnDuel(duel, pas + 1)) compteursDuLot13.EnDelaiDeDuelALaPause++;
                }
            if (lot13.PauseQuiEffaceLesDuels)
                foreach (JoueurSurLeTerrain j in etat.Joueurs)
                {
                    j.ElimineJusquAuPas = null;
                    j.PasDuDernierDuelAuSol = null;
                }
            // R108 : aucun ballon disputé ne passe d'une période à l'autre (le ballon mort l'a déjà vidé ; sûreté).
            etat.BallonDispute = null;
            PhotoDeLInstant coupDEnvoi = PoserPourLeCoupDEnvoi(etat, periode, vraie, physique);
            // La Décision oublie la période précédente et dit la phase du coup d'envoi (R18).
            AnnonceDePhase? ouverture = _decision == null ? vraie.OuvrirLaPeriode(coupDEnvoi) : null;
            foreach (Evenement e in physique.CommencerLaPeriode(etat, periode))
            {
                yield return e;
                // Ordre de R5 : « debut_de_periode », « possession », « phase », « remise_en_jeu ».
                if (e.Genre == "possession" && ouverture != null)
                    yield return new Evenement { Pas = pas, Genre = GenrePhase, Equipe = ouverture.Equipe, Position = Geometrie.EnCentimetres(0.0, 0.0), Issue = ouverture.Phase };
            }
            yield return etat.EnTrame();

            // --- Les pas joués, jusqu'à ce que la Physique dise la période finie (R4).
            long ouverte = pas;
            while (!physique.PeriodeFinie)
            {
                pas++;
                if (pas - ouverte > PlafondDePasParPeriode)
                    throw new ErreurDEntree(
                        $"Le moteur agents s'arrête : la période {periode} dure depuis plus de {PlafondDePasParPeriode} pas (six heures) sans finir. " +
                        $"Au pas {pas - 1}, le ballon est « {etat.Ballon.Etat} » en ({Geometrie.TexteEnMetres(Geometrie.EnCentimetres(etat.Ballon.X))} ; {Geometrie.TexteEnMetres(Geometrie.EnCentimetres(etat.Ballon.Y))}), " +
                        $"{physique.JeuEffectif} pas de ballon en jeu comptés dans la période. Le ballon ne revient plus en jeu : c'est un défaut du moteur, pas des fichiers. " +
                        $"Copie ce message, avec la graine {entree.Graine}, et donne-le au CEO.");
                PhotoDeLInstant photo = etat.Photographier();
                etat.Pas = pas;
                // R75, R76 : la Décision calcule la désignation, la boucle l'écrit dans l'état, avant les décisions.
                AnnonceDePhase? annonce = null;
                IReadOnlyList<Evenement> tombees = Array.Empty<Evenement>();
                if (_decision == null)
                {
                    // R104 : les défenseurs candidats tirent leur lecture ici, dans le flux « decision », avant toute décision.
                    annonce = vraie.Preparer(photo, fluxDecision, out IReadOnlyList<AnnonceDeDesignation> designations, out IReadOnlyList<AnnonceDAnticipation> anticipations);
                    EcrireLesDesignations(etat, _designationsDEssai?.Invoke(photo) ?? designations);
                    tombees = EcrireLesAnticipations(etat, anticipations, pas);
                    LeverLesRetours(etat, vraie.RetoursLeves);
                    // Lot 15 (R205, R208, R209, R202) : la Décision a calculé le plan de remise, la boucle l'écrit dans l'état, comme la désignation.
                    if (vraie.PlanDeRemiseDuPas is { } planDeRemise) etat.PlanDeRemise = PlanDeRemise.Depuis(planDeRemise, etat);
                }
                if (annonce != null)
                    yield return new Evenement
                    {
                        Pas = pas,
                        Genre = GenrePhase,
                        Equipe = annonce.Equipe,
                        // Pendant un ballon mort, le lieu de la remise (R66, 2026-12-11) : là où la Décision lit le ballon.
                        Position = Geometrie.EnCentimetres(DecisionDesJoueurs.BallonLu(photo).X, DecisionDesJoueurs.BallonLu(photo).Y),
                        Issue = annonce.Phase,
                    };
                foreach (Evenement e in tombees) yield return e;
                // R211 (lot 15) : un exclu est sorti à la fin du pas précédent ; une intention par joueur présent, pas une de plus.
                if (intentions.Length != photo.Joueurs.Count) intentions = new Intention[photo.Joueurs.Count];
                for (int i = 0; i < intentions.Length; i++)
                    intentions[i] = decision.Decider(photo, photo.Joueurs[i], fluxDecision);
                foreach (Evenement e in FermerLesAnticipations(etat, physique.Appliquer(etat, photo, intentions, fluxPhysique, fluxArbitre), pas))
                    yield return e;
                yield return etat.EnTrame();
            }
        }
    }

    /// <summary>
    /// R5, la mise en place d'une période : les vingt-deux joueurs posés d'office, à l'arrêt. Joueurs de
    /// champ : la position visée par la Décision avec le ballon au centre, passée par R66 (dans son camp ;
    /// repoussée à « remise.distance_adverse » pour l'équipe qui n'engage pas), calcul que la Physique garde
    /// en un seul exemplaire. Le tireur (R65, mesuré sur les cibles) : le centre. Chaque gardien : sa cible
    /// de R68. Comme pour une situation, l'équipe sans ballon est posée la première : la place des joueurs
    /// de l'équipe qui engage dépend des adversaires (R26, R27). Rien ne dépend de la place qu'avaient les
    /// joueurs avant : la fin de la première période ne laisse aucune trace dans la seconde.
    /// Rend la photo du coup d'envoi, celle sur laquelle la Décision ouvre la période.
    /// </summary>
    private static PhotoDeLInstant PoserPourLeCoupDEnvoi(EtatDuMatch etat, int periode, DecisionDesJoueurs vraie, PhysiqueDuPas physique)
    {
        string engagement = PhysiqueDuPas.EngagementDeLaPeriode(periode);
        // La photo du coup d'envoi à venir : la Physique n'ouvrira la période (sens, ballon, possession) qu'une
        // fois les joueurs posés. La Décision y lit le sens de la nouvelle période, comme dans toute photo.
        PhotoDeLInstant Photo() => etat.Photographier() with
        {
            SensDeA = PhysiqueDuPas.SensDeAEnPeriode(periode),
            Periode = periode,
            PeriodeFinie = false,
            Ballon = new BallonVu(BallonSurLeTerrain.Mort, null, null, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0),
            Possession = engagement,
            Frappe = null,
            RemiseAttendue = new RemiseVue(PhysiqueDuPas.CoupDEnvoi, engagement, 0.0, 0.0, etat.Pas, null),
            RemiseAJouer = null,
            Obtention = null,
        };

        foreach (JoueurSurLeTerrain j in etat.Joueurs)
        {
            j.Vx = 0.0;
            j.Vy = 0.0;
            // Au pas d'ouverture, personne ne tente rien.
            j.DernierMotif = null;
            j.DernierGeste = null;
            j.DerniereLigneFermeeDe = null;
        }
        foreach (bool engage in new[] { false, true })
        {
            IReadOnlyList<(double X, double Y)?> visees = vraie.PositionsVisees(Photo());
            var cibles = new List<(JoueurSurLeTerrain Joueur, double X, double Y)>();
            for (int i = 0; i < etat.Joueurs.Count; i++)
            {
                JoueurSurLeTerrain j = etat.Joueurs[i];
                // Les deux gardiens se posent au premier passage : R68 ne lit que le ballon.
                if (j.EstGardien ? engage : (j.Equipe == engagement) != engage) continue;
                if (visees[i] is not (double x, double y))
                    throw new ErreurDEntree(
                        $"Joueur {j.Equipe}{j.Numero} : le placement ne sait pas où le poser pour le coup d'envoi, il n'a pas d'emplacement de champ dans la tactique. " +
                        "Vérifie « composition » dans le fichier de son équipe et les onze emplacements de sa tactique.");
                if (j.EstGardien)
                {
                    j.X = x;
                    j.Y = y;
                    continue;
                }
                (double cx, double cy) = physique.CibleDeCoupDEnvoi(periode, j.Equipe, x, y);
                j.X = cx;
                j.Y = cy;
                cibles.Add((j, cx, cy));
            }
            if (engage && PhysiqueDuPas.TireurDuCoupDEnvoi(periode, cibles) is JoueurSurLeTerrain tireur)
            {
                tireur.X = 0.0;
                tireur.Y = 0.0;
            }
        }
        return Photo();
    }

    /// <summary>Une situation de test : l'état de départ qu'elle écrit, ce qu'elle impose, pendant sa durée.</summary>
    private IEnumerable<LigneDuJournal> JouerLaSituation(EntreeDuMatch entree, Valeur depart)
    {

        var reglages = new LecteurDeReglages(entree.ReglagesMoteur);
        EtatDuMatch etat = MiseEnPlace.DepuisLeDepart(entree, out IReadOnlyList<JoueurSurLeTerrain> aPoser);
        var impositions = ImpositionsDeLaSituation.Lire(depart, etat, entree.Conditions.Terrain.LongueurCm);
        EliminerAuDepart(depart, etat);
        AvertirAuDepart(depart, etat);

        // La vraie Décision est construite à chaque match : elle demande ses valeurs de réglage avant
        // l'en-tête, et donne les zones et les lignes. Le sens d'attaque se lit dans l'état : dans une
        // situation, la mise en place y écrit +1 pour A (« Conventions communes »).
        // Chantier 2 (R131 à R139) : les neuf interrupteurs, que la situation peut allumer (clé « regles_allumees »).
        InterrupteursDuTirEtDuGardien tirEtGardien = TirEtGardien(depart);
        // Chantier 3 (R140 à R148) : les neuf interrupteurs de la valeur du jeu, que la situation peut allumer.
        InterrupteursDeLaValeurDuJeu valeurDuJeu = ValeurDuJeu(depart, tirEtGardien);
        // Chantier 4 (R149 à R157) : les neuf interrupteurs de la défense collective, que la situation peut allumer.
        InterrupteursDeLaDefenseCollective defenseCollective = DefenseCollective(depart);
        // Lot de corrections du diagnostic (R158 à R163) : les six interrupteurs, que la situation peut allumer, et les compteurs.
        InterrupteursDesCorrectionsDuDiagnostic corrections = CorrectionsDuDiagnostic(depart);
        var compteursDesCorrections = new CompteursDesCorrectionsDuDiagnostic { Regles = corrections };
        InterrupteursDuJeuOuvert jeuOuvert = JeuOuvert(depart);
        var compteursDuJeuOuvert = new CompteursDuJeuOuvert { Regles = jeuOuvert };
        // Lot 12 (R186 à R192) : les sept interrupteurs et les compteurs, les mêmes pour la Décision et la Physique.
        InterrupteursDuLot12 lot12 = Lot12(depart);
        var compteursDuLot12 = new CompteursDuLot12 { Regles = lot12 };
        CompteursDuLot12 = compteursDuLot12;
        // Lot 13 (R193 à R197) : de même ; R197 n'a pas d'effet dans une situation (une seule période).
        InterrupteursDuLot13 lot13 = Lot13(depart);
        var compteursDuLot13 = new CompteursDuLot13 { Regles = lot13 };
        CompteursDuLot13 = compteursDuLot13;
        // Lot 14 (R198 à R201) : de même.
        InterrupteursDuLot14 lot14 = Lot14(depart);
        var compteursDuLot14 = new CompteursDuLot14 { Regles = lot14 };
        CompteursDuLot14 = compteursDuLot14;
        // Lot 15 (R202 à R211) : les interrupteurs et les compteurs, les mêmes pour la Décision et la Physique.
        InterrupteursDuLot15 lot15 = Lot15(depart, jeuOuvert);
        var compteursDuLot15 = new CompteursDuLot15 { Regles = lot15 };
        CompteursDuLot15 = compteursDuLot15;
        var compteursDuLot36 = new CompteursDuLot36();
        CompteursDuLot36 = compteursDuLot36;
        CompteursDesCorrectionsDuDiagnostic = compteursDesCorrections;
        var vraie = new DecisionDesJoueurs(reglages, etat.Longueur, etat.Largeur,
            new[]
            {
                new EquipeDeDecision(Evenement.EquipeA, entree.Equipes.A.Tactique),
                new EquipeDeDecision(Evenement.EquipeB, entree.Equipes.B.Tactique),
            },
            impositions.Postes.Select(p => new PosteImpose(p.Equipe, p.Numero, p.X, p.Y)).ToArray(),
            impositions.SansDecision(etat), LignesImposees(depart, etat), impositions.AGesteImpose(etat))
        {
            LigneLueALAncienne = LigneDePasseALAncienne, SansProtectionDeLAxe = SansProtectionDeLAxe,
            SansLaRetoucheDu14 = SansLaRetoucheDeLAxeDu14 || RegleEteinte(depart, RegleRetoucheDeLAxeDu14),
            SansAnticipation = SansAnticipation || RegleEteinte(depart, RegleAnticipation),
            TiragesDeLaPremiereLecture = TiragesDeLaPremiereLecture,
            TiragesDeLecture = TiragesDeLectureDuDepart(depart, etat),
            LectureDuPasseurJusquaD = LectureDuPasseurJusquaD, SansTacleNiDribble = SansTacleNiDribble,
            SansCompensation = SansCompensation || RegleEteinte(depart, RegleCompensation),
            SansAccesAuPointDeCadrage = SansAccesAuPointDeCadrage || RegleEteinte(depart, RegleAccesAuPointDeCadrage),
            AvecRetoucheDuVaEtVient = AvecRetoucheDuVaEtVient || RegleAllumee(depart, RegleRetoucheDuVaEtVient),
            SansCouvertureDuDuel = SansCouvertureDuDuel || RegleEteinte(depart, RegleCouvertureDuDuel),
            SansTirDeRepli = SansTirDeRepli || RegleEteinte(depart, RegleTirDeRepli),
            AvecOmbreDeCouverture = AvecOmbreDeCouverture || RegleAllumee(depart, RegleOmbreDeCouverture),
            AvecRepartitionDesLignes = AvecRepartitionDesLignes || RegleAllumee(depart, RegleRepartitionDesLignes),
            AvecLignesDejaFermees = AvecLignesDejaFermees || RegleAllumee(depart, RegleLignesDejaFermees),
            AvecSortieCouverte = AvecSortieCouverte || RegleAllumee(depart, RegleSortieCouverte),
            AvecAngleDeSortie = AvecAngleDeSortie || RegleAllumee(depart, RegleAngleDeSortie),
            AvecCouvreurAuPoint = AvecCouvreurAuPoint || RegleAllumee(depart, RegleCouvreurAuPoint),
            AvecPartageDeLaLigne = AvecPartageDeLaLigne || RegleAllumee(depart, ReglePartageDeLaLigne),
            AvecProfondeurDeSortie = AvecProfondeurDeSortie || RegleAllumee(depart, RegleProfondeurDeSortie),
            AvecApprocheFreinee = AvecApprocheFreinee || RegleAllumee(depart, RegleApprocheFreinee),
            AvecResserrementDeLaLigne = AvecResserrementDeLaLigne || RegleAllumee(depart, RegleResserrementDeLaLigne),
            AvecPressionSurLaPasse = AvecPressionSurLaPasse || RegleAllumee(depart, ReglePressionSurLaPasse),
            AvecDeclencheurs = AvecDeclencheurs || RegleAllumee(depart, RegleDeclencheursDePression),
            AvecSortantEngage = AvecSortantEngage || RegleAllumee(depart, RegleSortantEngage),
            AvecMargeDeMaintien = AvecMargeDeMaintien || RegleAllumee(depart, RegleMargeDeMaintien),
            AvecFuiteSeule = AvecFuiteSeule || RegleAllumee(depart, RegleFuiteSeule),
            TirEtGardien = tirEtGardien,
            ValeurDuJeu = valeurDuJeu, CourseLibreAvecReactionDePasse = CourseLibreAvecReactionDePasse, SansTriDesCandidats = SansTriDesCandidatsDeLecture,
            DefenseCollective = defenseCollective,
            CorrectionsDuDiagnostic = corrections, CompteursDesCorrectionsDuDiagnostic = compteursDesCorrections,
            ValeurDeLaPossession = ValeurDeLaPossession(depart), SansReductionsDeLaPossession = SansReductionsDeLaPossession,
            JeuOuvert = jeuOuvert, CompteursDuJeuOuvert = compteursDuJeuOuvert,
            Lot12 = lot12, CompteursDuLot12 = compteursDuLot12,
            Lot13 = lot13, CompteursDuLot13 = compteursDuLot13,
            Lot14 = lot14, CompteursDuLot14 = compteursDuLot14,
            Lot15 = lot15, CompteursDuLot15 = compteursDuLot15, Lot16 = Lot16(), Lot17 = Lot17(),
            // Lot 18 (R219) : le centreur lit aussi R170 telle que la Physique la jouera.
            Lot18 = Lot18(), ContactsEtDuelsDeLaPhysique = ContactsEtDuels(depart),
            Lot19 = Lot19(), Lot21 = Lot21(), Lot22 = Lot22(), Lot24 = Lot24(), Lot25 = Lot25(), Lot26 = Lot26(), Lot27 = Lot27(), Lot28 = Lot28(), Lot29 = Lot29(), Lot30 = Lot30(), Lot31 = Lot31(), Lot35 = Lot35(), Lot37 = Lot37(), Lot39 = Lot39(), Lot40 = Lot40(), Lot41 = Lot41(), Lot42 = Lot42(), Lot43 = Lot43(), Lot44 = Lot44(), Lot45 = Lot45(), Lot47 = Lot47(), Lot48 = Lot48(), Lot49 = Lot49(), Lot50 = Lot50(), Lot52 = Lot52(), Lot53 = Lot53(), Lot54 = Lot54(), Lot55 = Lot55(), Lot57 = Lot57(), Lot59 = Lot59(), Lot61 = Lot61(), Lot62 = Lot62(), Lot63 = Lot63(), Lot64 = Lot64(), FluxDuDribble = AvecLeDribbleSEngage ? Hasard.Flux(entree.Graine, MoteurAgents.FluxDuDribble) : null,
            ObservateurDesNotes = NotesDuPorteur,
        };
        CompteursDuJeuOuvert = compteursDuJeuOuvert;
        CompteursDeLaValeurDuJeu = vraie.CompteursDeLaValeurDuJeu;
        CompteursDeLaValeurDeLaPossession = vraie.CompteursDeLaValeurDeLaPossession;
        vraie.CompteursDeLaValeurDeLaPossession.Horloge = ChronometreDeLaPossession;
        DecisionDuDernierMatch = vraie;
        CompteursDeLaDefenseCollective = vraie.CompteursDeLaDefenseCollective;
        CompteursDeLaCompensation = vraie.CompteursDeLaCompensation;
        CompteursDeLaDesignation = vraie.CompteursDeLaDesignation;
        CompteursDeLaFermeture = vraie.CompteursDeLaFermeture;
        CompteursDeSortirOuTenir = vraie.CompteursDeSortirOuTenir;
        CompteursDuPressingSurLaPasse = vraie.CompteursDuPressingSurLaPasse;
        // Le placement joue si au moins un joueur décide lui-même où il va, avec la vraie Décision.
        bool lePlacementJoue = _decision == null && impositions.QuelquUnDecideSansCibleImposee;
        if (lePlacementJoue || aPoser.Count > 0) VerifierQueLePlacementPeutJouer(etat, vraie, impositions);
        PoserSurLesPhotos(etat, aPoser, vraie);
        IDecision decision = _decision ?? vraie;
        PhysiqueDuPas.VerifierLeDepart(etat);
        // Toutes les valeurs de réglage de la Physique se demandent ici, avant l'en-tête.
        var physique = new PhysiqueDuPas(reglages)
        {
            FiltreAvantLeReceveur = !SansFiltreAvantLeReceveur, ControleALAncienne = ControleALAncienne, ViseAttendALAncienne = ReceveurViseALAncienne, DuelsAuSol = !SansDuelsAuSol,
            DuelAerien = !(SansDuelAerien || RegleEteinte(depart, RegleDuelAerien)),
            PointDeTete = !(SansPointDeTete || RegleEteinte(depart, ReglePointDeTete)),
            TeteSansDuel = !(SansTeteSansDuel || RegleEteinte(depart, RegleTeteSansDuel)),
            DegagementDeLaTete = !(SansDegagementDeLaTete || RegleEteinte(depart, RegleDegagementDeLaTete)),
            RepliDuTir = !(SansTirDeRepli || RegleEteinte(depart, RegleTirDeRepli)),
            TirEtGardien = tirEtGardien,
            CorpsQuiBloque = defenseCollective.CorpsQuiBloque, CompteursDeLaDefenseCollective = vraie.CompteursDeLaDefenseCollective,
            CorrectionsDuDiagnostic = corrections, CompteursDesCorrectionsDuDiagnostic = compteursDesCorrections,
            // Chantier 5 (R170 à R173) : les quatre interrupteurs, que la situation peut allumer.
            ContactsEtDuels = ContactsEtDuels(depart),
            // Lot « jeu ouvert » : la Physique ne lit que R183 ; les compteurs sont ceux de la Décision.
            JeuOuvert = jeuOuvert, CompteursDuJeuOuvert = compteursDuJeuOuvert,
            Lot12 = lot12, CompteursDuLot12 = compteursDuLot12,
            Lot13 = lot13, CompteursDuLot13 = compteursDuLot13,
            Lot14 = lot14, CompteursDuLot14 = compteursDuLot14,
            Lot15 = lot15, CompteursDuLot15 = compteursDuLot15, Lot16 = Lot16(), Lot17 = Lot17(),
            Lot20 = Lot20(), Lot23 = Lot23(), Lot24 = Lot24(), Lot26 = Lot26(), Lot27 = Lot27(), Lot32 = Lot32(), Lot33 = Lot33(), Lot34 = Lot34(), Lot36 = Lot36(), Lot38 = Lot38(), Lot46 = Lot46(), Lot51 = Lot51(), Lot54 = Lot54(), Lot56 = Lot56(), Lot58 = Lot58(), Lot60 = Lot60(), Lot63 = Lot63(), Lot64 = Lot64(), CompteursDuLot36 = compteursDuLot36,
        };
        CompteursDeCourse = physique.Compteurs;
        CompteursDesDuels = physique.CompteursDesDuels;
        CompteursDuTirEtDuGardien = physique.CompteursDuTirEtDuGardien;
        CompteursDesContactsEtDuels = physique.CompteursDesContactsEtDuels;
        ModeleDuTir = physique.ModeleDuTir;
        // Chantier 5, scènes aériennes (S118 à S121) : la passe déjà en vol au pas 0, et les tirages du premier duel aérien.
        PoserLaFrappeEnCours(depart, etat, physique);
        if (depart.Chercher(CleDesTiragesDuDuelAerien) is { EstNul: false } tirages)
            physique.TiragesDuPremierDuelAerien = new PhysiqueDuPas.TiragesDUnDuelAerien(
                MiseEnPlace.Champ(tirages, "u_physique").EnReel(),
                MiseEnPlace.Champ(tirages, "u_arbitre") is { EstNul: false } ua ? ua.EnReel() : null,
                MiseEnPlace.Champ(tirages, "z") is { EstNul: false } z ? z.EnReel() : null);
        // R59, tâche 2.2g : les tirages imposés au premier contrôle, par un test ou par la situation (S23).
        physique.TiragesDuPremierControle = TiragesDuPremierControle
            ?? (depart.Chercher(CleDesTiragesDuControle) is { EstNul: false } t ? (t.Elements[0].EnReel(), t.Elements[1].EnReel()) : null);
        long duree = MiseEnPlace.Champ(depart, "duree").EnEntier();

        // --- Trois flux séparés (R3) : un tirage de plus dans l'un ne décale pas les autres.
        Hasard fluxDecision = Hasard.Flux(entree.Graine, FluxDecision);
        Hasard fluxPhysique = Hasard.Flux(entree.Graine, FluxPhysique);
        Hasard fluxArbitre = Hasard.Flux(entree.Graine, FluxArbitre);

        // --- L'en-tête. Toutes les valeurs de réglage ont été demandées : la liste des non-lus est juste.
        yield return Entete.PourUnMatch(this, entree, PasParSeconde, "continues", TactiquesNonLues(entree, lot12),
            champsAjoutes: AttributsParDefaut(entree, tirEtGardien),
            facultatifs: new FacultatifsDEntete
            {
                // À l'étape 1, le gardien est toujours provisoire (spécification, section I) ; il ne l'est plus quand R135,
                // R136 et R138 sont allumées toutes les trois (chantier 2).
                GardienProvisoire = tirEtGardien.GardienEncoreProvisoire,
                ReglagesMoteurNonLus = reglages.Fermer(),
                Zones = Zones(vraie),
                Situation = SituationDuDepart(depart),
            },
            facultatifsEquipeA: ChampsDEquipe(entree.Equipes.A, Evenement.EquipeA, vraie, etat),
            facultatifsEquipeB: ChampsDEquipe(entree.Equipes.B, Evenement.EquipeB, vraie, etat));
        yield return etat.EnTrame();

        var intentions = new Intention[etat.Joueurs.Count];
        for (long pas = 1; pas <= duree; pas++)
        {
            // 0. Les déplacements datés de la situation, au début du pas, avant la Décision (plan 0.4).
            // R211 (lot 15) : un exclu est sorti à la fin du pas précédent ; une intention par joueur présent, pas une de plus.
            if (intentions.Length != etat.Joueurs.Count) intentions = new Intention[etat.Joueurs.Count];
            bool[] deplacesAvantLeDebut = etat.Joueurs.Select(j => j.DeplaceParLaSituation).ToArray();
            impositions.DeplacerAuDebutDuPas(pas, etat);
            // R115, retouche du tour 2, demande (i) (S64) : un joueur « déplacé » libéré par la situation à ce pas décide dès ce pas.
            for (int i = 0; i < deplacesAvantLeDebut.Length; i++)
                if (deplacesAvantLeDebut[i] && !etat.Joueurs[i].DeplaceParLaSituation)
                    vraie.RedevientOrdinaire(etat.Joueurs[i].Equipe, etat.Joueurs[i].Numero);

            // 1. Décision : tous sur la même photo, celle de la fin du pas précédent ; ordre A puis B, numéros croissants (R3).
            PhotoDeLInstant photo = etat.Photographier();
            etat.Pas = pas;
            // R18 : la Décision annonce la phase quand elle change ; la boucle l'écrit, avant la trame du pas.
            // Seulement quand le placement joue : une situation où personne ne se place n'a pas de phase.
            // R75, R76 : de même, la désignation calculée par la Décision est écrite dans l'état, avant les décisions.
            AnnonceDePhase? annonce = null;
            IReadOnlyList<Evenement> tombees = Array.Empty<Evenement>();
            if (lePlacementJoue)
            {
                // R104 : les défenseurs candidats tirent leur lecture ici, dans le flux « decision », avant toute décision.
                annonce = vraie.Preparer(photo, fluxDecision, out IReadOnlyList<AnnonceDeDesignation> designations, out IReadOnlyList<AnnonceDAnticipation> anticipations);
                EcrireLesDesignations(etat, _designationsDEssai?.Invoke(photo) ?? designations);
                tombees = EcrireLesAnticipations(etat, anticipations, pas);
                LeverLesRetours(etat, vraie.RetoursLeves);
                // Lot 15 (R205, R208, R209, R202) : la Décision a calculé le plan de remise, la boucle l'écrit dans l'état, comme la désignation.
                if (vraie.PlanDeRemiseDuPas is { } planDeRemise) etat.PlanDeRemise = PlanDeRemise.Depuis(planDeRemise, etat);
            }
            if (annonce != null)
                yield return new Evenement
                {
                    Pas = pas,
                    Genre = GenrePhase,
                    Equipe = annonce.Equipe,
                    // Pendant un ballon mort, le lieu de la remise (R66, 2026-12-11) : là où la Décision lit le ballon.
                        Position = Geometrie.EnCentimetres(DecisionDesJoueurs.BallonLu(photo).X, DecisionDesJoueurs.BallonLu(photo).Y),
                    Issue = annonce.Phase,
                };
            foreach (Evenement e in tombees) yield return e;
            for (int i = 0; i < intentions.Length; i++)
            {
                JoueurVu joueur = photo.Joueurs[i];
                Intention? decidee = impositions.Decide(i, etat) ? decision.Decider(photo, joueur, fluxDecision) : null;
                // 2. Impositions de la situation, entre la Décision et la Physique.
                intentions[i] = impositions.Appliquer(i, pas, joueur, decidee, etat);
                // Chantier 2 (S83) : un TIRER forcé sans point visé (« vise_but »: null) : le tireur choisit sa visée (R134, sinon R42).
                if (_decision == null && intentions[i].Geste is { Nom: "TIRER" } tir && impositions.TenteSonGesteImpose(i, pas)
                    && tir.Parametres.Sorte == SorteDeValeur.Objet && tir.Parametres.Chercher(ListeDActions.ParametreViseBut) is null or { EstNul: true })
                    intentions[i] = intentions[i] with { Geste = vraie.TirForceAViseeChoisie(photo, joueur, tir) };
                // Retouche (d) du 2026-12-15 : le geste imposé au porteur compte comme sa décision de ce pas (R31, R84).
                if (impositions.TenteSonGesteImpose(i, pas) && photo.EstPorteur(joueur))
                    etat.GesteImpose = new GesteImposeAuPorteur(etat.Joueurs[i], pas);
            }
            bool[] deplacesAvant = etat.Joueurs.Select(j => j.DeplaceParLaSituation).ToArray();
            IReadOnlyList<JoueurSurLeTerrain> presentsAvant = etat.Joueurs;

            // 3. Physique : ce qui se passe réellement, et les événements du pas, écrits avant sa trame.
            // Au dernier pas de sa durée, une situation se ferme comme une période (Conventions communes) :
            // « sans_suite », fin de conduite, « ballon_mort », « fin_de_periode ». Un match complet, lui,
            // s'arrête par R4 et non par une durée (JouerLeMatch).
            foreach (Evenement e in FermerLesAnticipations(etat, physique.Appliquer(etat, photo, intentions, fluxPhysique, fluxArbitre, dernierPasDeLaSituation: pas == duree), pas))
                yield return e;
            // T13 : un joueur que la Physique vient de rendre ordinaire (duel au sol) n'est plus « sans décision » pour la vraie Décision.
            // (Lu sur la liste d'avant la Physique : R211 peut en avoir retiré un joueur, et les rangs ne se répondent plus.)
            for (int i = 0; i < deplacesAvant.Length; i++)
                if (deplacesAvant[i] && !presentsAvant[i].DeplaceParLaSituation)
                    vraie.RedevientOrdinaire(presentsAvant[i].Equipe, presentsAvant[i].Numero);
            // R211 (lot 15) : la Physique a sorti un exclu ; ce que le fichier lui imposait sort avec lui, et les impositions
            // des autres gardent leur joueur (elles sont rangées par rang). Du dernier rang au premier : les rangs d'avant restent justes.
            if (!ReferenceEquals(presentsAvant, etat.Joueurs))
                for (int i = presentsAvant.Count - 1; i >= 0; i--)
                    if (!etat.Joueurs.Contains(presentsAvant[i])) impositions.OublierLeRang(i);
            yield return etat.EnTrame();
        }
    }

    public const string GenrePhase = "phase";

    /// <summary>
    /// R103 (tâche 2.3c) : la boucle efface de l'état les marques « en retour » que la Décision dit tomber à ce pas, comme
    /// elle écrit la désignation. La marque n'entre ni dans la trame ni dans le journal : l'effacer ne change aucune empreinte
    /// par lui-même ; cela empêche seulement qu'elle revienne si le même porteur reprenait le ballon plus tard.
    /// </summary>
    public static void LeverLesRetours(EtatDuMatch etat, IReadOnlyList<(string Equipe, int Numero)> leves)
    {
        foreach ((string equipe, int numero) in leves)
            foreach (JoueurSurLeTerrain j in etat.Joueurs)
                if (j.Equipe == equipe && j.Numero == numero) j.EnRetourContre = null;
    }

    /// <summary>
    /// R75, R76 (plan technique, détail de 2.2a, point 6) : la boucle écrit dans l'état les annonces de
    /// désignation de la Décision. Chaque annonce va dans le champ de l'équipe QUI DÉFEND ; « plus de
    /// désignation » le remet à vide. Les joueurs sont retrouvés par leur numéro : le porteur vu et le
    /// partenaire X dans l'autre équipe, le défenseur dans celle qui défend. Le constructeur de
    /// <see cref="DesignationDuDefenseur"/> refuse une désignation incohérente : aucun contrôle n'est recopié ici.
    /// Une équipe inconnue, deux annonces pour la même équipe ou un numéro absent sont des défauts du programme.
    /// La désignation n'entre ni dans la trame ni dans le journal : l'écrire ne change aucune empreinte.
    /// </summary>
    public static void EcrireLesDesignations(EtatDuMatch etat, IReadOnlyList<AnnonceDeDesignation> annonces)
    {
        var vues = new List<string>(2);
        foreach (AnnonceDeDesignation a in annonces)
        {
            if (a.Equipe != Evenement.EquipeA && a.Equipe != Evenement.EquipeB)
                throw new ArgumentException($"Annonce de désignation pour une équipe inconnue : « {a.Equipe} ». Attendu « A » ou « B ».");
            if (vues.Contains(a.Equipe))
                throw new ArgumentException($"Deux annonces de désignation au même pas pour l'équipe {a.Equipe} : une par équipe au plus.");
            vues.Add(a.Equipe);
            string attaque = a.Equipe == Evenement.EquipeA ? Evenement.EquipeB : Evenement.EquipeA;
            DesignationDuDefenseur? d = a.Designation is DesignationVue v
                ? new DesignationDuDefenseur(
                    v.Pas,
                    Joueur(etat, attaque, v.NumeroDuPorteurVu, "porteur vu"),
                    v.NumeroDuDefenseur is int n ? Joueur(etat, a.Equipe, n, "défenseur désigné") : null,
                    v.Option,
                    v.NumeroDuPartenaireX is int x ? Joueur(etat, attaque, x, "partenaire X") : null,
                    v.Declenchement)
                : null;
            if (a.Equipe == Evenement.EquipeA) etat.DesignationDeA = d;
            else etat.DesignationDeB = d;
        }
    }

    public const string GenreAnticipation = "anticipation";

    /// <summary>
    /// R104, R105 (tâche 2.2i) : la boucle écrit dans l'état les annonces d'anticipation de la Décision, comme elle le
    /// fait pour la désignation, et rend les événements « anticipation » des marques qui tombent (modèle de données, 6.4 :
    /// une ligne par marque, écrite quand elle tombe, datée du pas L de la lecture, avec « pas_fin »). « pas_fin » est
    /// le pas où la Décision lève la marque, celui dont la ligne fait partie (contrat de 6.3) : le premier pas que le
    /// joueur rejoue en joueur ordinaire. Pour une anticipation fausse, c'est donc L + N + 1.
    /// La marque qui tombe est relue dans l'état et non dans l'annonce : c'est là que la Physique a écrit le pas de la frappe.
    /// </summary>
    public static IReadOnlyList<Evenement> EcrireLesAnticipations(EtatDuMatch etat, IReadOnlyList<AnnonceDAnticipation> annonces, long pas)
    {
        if (annonces.Count == 0) return Array.Empty<Evenement>();
        var evenements = new List<Evenement>(annonces.Count);
        foreach (AnnonceDAnticipation a in annonces)
        {
            if (a.Equipe != Evenement.EquipeA && a.Equipe != Evenement.EquipeB)
                throw new ArgumentException($"Annonce d'anticipation pour une équipe inconnue : « {a.Equipe} ». Attendu « A » ou « B ».");
            string attaque = a.Equipe == Evenement.EquipeA ? Evenement.EquipeB : Evenement.EquipeA;
            if (a.Tombee is AnticipationVue t)
            {
                if (etat.AnticipationDe(a.Equipe) is not MarqueDAnticipation m || m.Joueur.Numero != t.Numero || m.Pas != t.Pas)
                    throw new ArgumentException($"Annonce d'anticipation : la marque de {a.Equipe}{t.Numero} (pas {t.Pas}) qui tombe n'est pas celle de l'état.");
                evenements.Add(new Evenement
                {
                    Pas = m.Pas,
                    Genre = GenreAnticipation,
                    Joueur = m.Joueur.Numero,
                    Equipe = a.Equipe,
                    Position = Geometrie.EnCentimetres(m.DepartX, m.DepartY),
                    Issue = a.Issue ?? throw new ArgumentException("Annonce d'anticipation : une marque qui tombe a une issue."),
                    ChampsPropres = new[]
                    {
                        new Champ("receveur", Valeur.De(m.Receveur.Numero)),
                        new Champ("cause", Valeur.De(m.Cause)),
                        new Champ("point_vise", Valeur.Point(Geometrie.EnCentimetres(m.X, m.Y))),
                        new Champ("pas_fin", Valeur.De(pas)),
                    },
                });
            }
            MarqueDAnticipation? nouvelle = a.Marque is AnticipationVue v
                ? new MarqueDAnticipation(
                    Joueur(etat, a.Equipe, v.Numero, "défenseur en anticipation"),
                    Joueur(etat, attaque, v.NumeroDuPorteur, "porteur lu"),
                    Joueur(etat, attaque, v.NumeroDuReceveur, "receveur lu"),
                    v.X, v.Y, v.Cause, v.Pas, v.DernierPas, v.DepartX, v.DepartY)
                : null;
            if (a.Equipe == Evenement.EquipeA) etat.AnticipationDeA = nouvelle;
            else etat.AnticipationDeB = nouvelle;
        }
        return evenements;
    }

    /// <summary>
    /// R105, fin de période (ajoutée le 2026-12-14) : au dernier pas d'une période (ou d'une situation, qui se ferme comme
    /// une période), toute marque « en anticipation » encore ouverte tombe et ÉCRIT son événement « anticipation » avant
    /// l'effacement de l'état ; jusqu'au 14 elle était effacée sans ligne, et un départ disparaissait du journal.
    /// Issue : « juste » si la marque est déjà jugée (la Physique a vu P frapper la passe attendue, même à ce pas) ;
    /// sinon « interrompue » (y compris une marque dont L + N est ce dernier pas : elle n'a pas de pas L + N + 1).
    /// « pas_fin » = ce pas. Place parmi les lignes du pas (proposition de design-technique, à confirmer par
    /// tech-architecte) : juste avant le « ballon_mort » de fin de période, pour que « fin_de_periode » reste juste après
    /// lui (R66) ; si le ballon était déjà mort (pas de cette ligne), juste avant « fin_de_periode ». Un pas sans
    /// « fin_de_periode » est rendu tel quel : aucune marque, aucune règle éteinte, aucune empreinte ne change alors.
    /// </summary>
    public static IReadOnlyList<Evenement> FermerLesAnticipations(EtatDuMatch etat, IReadOnlyList<Evenement> evenements, long pas)
    {
        int fin = -1;
        for (int i = 0; i < evenements.Count; i++)
            if (evenements[i].Genre == "fin_de_periode") { fin = i; break; }
        if (fin < 0 || (etat.AnticipationDeA == null && etat.AnticipationDeB == null)) return evenements;
        int place = fin > 0 && evenements[fin - 1].Genre == "ballon_mort" && evenements[fin - 1].Issue == "fin_de_periode" ? fin - 1 : fin;

        var annonces = new List<AnnonceDAnticipation>(2);
        foreach (string equipe in new[] { Evenement.EquipeA, Evenement.EquipeB })
            if (etat.AnticipationDe(equipe) is MarqueDAnticipation m)
            {
                AnticipationVue vue = new(m.Joueur.Numero, m.Porteur.Numero, m.Receveur.Numero, m.X, m.Y, m.Cause, m.Pas, m.DernierPas, m.DepartX, m.DepartY, m.PasDeLaFrappe);
                annonces.Add(new AnnonceDAnticipation(equipe, vue, m.PasDeLaFrappe != null ? DecisionDesJoueurs.IssueJuste : DecisionDesJoueurs.IssueInterrompue, null));
            }
        // Le même écrivain que pour toute marque qui tombe : il lève aussi les marques de l'état.
        IReadOnlyList<Evenement> tombees = EcrireLesAnticipations(etat, annonces, pas);
        var toutes = new List<Evenement>(evenements.Count + tombees.Count);
        for (int i = 0; i < place; i++) toutes.Add(evenements[i]);
        toutes.AddRange(tombees);
        for (int i = place; i < evenements.Count; i++) toutes.Add(evenements[i]);
        return toutes;
    }

    private static JoueurSurLeTerrain Joueur(EtatDuMatch etat, string equipe, int numero, string role) =>
        etat.Joueurs.FirstOrDefault(j => j.Equipe == equipe && j.Numero == numero)
        ?? throw new ArgumentException($"Annonce de désignation : le {role} {equipe}{numero} n'est pas sur le terrain.");

    /// <summary>
    /// Ce sans quoi le placement ne peut pas jouer, refusé avant la moindre ligne, en disant quoi écrire
    /// dans la situation. (Le refus du porteur qui décide lui-même est tombé avec la tâche 1.4c1.)
    /// </summary>
    private static void VerifierQueLePlacementPeutJouer(EtatDuMatch etat, DecisionDesJoueurs vraie, ImpositionsDeLaSituation impositions)
    {
        if (!vraie.TerrainDesPhotos)
            throw new ErreurDEntree(
                "La situation a des joueurs qui se placent eux-mêmes, mais son terrain n'est pas le terrain entier : les photos d'une tactique sont écrites pour 105 m sur 68. " +
                "Écris « terrain »: { \"longueur\": 105, \"largeur\": 68 }, ou impose une cible et une allure à ces joueurs.");
        if (etat.Ballon.Etat == BallonSurLeTerrain.Absent || etat.Possession == null)
            throw new ErreurDEntree(
                "La situation a des joueurs qui se placent eux-mêmes, mais elle n'a pas de ballon ou pas d'équipe en possession : la position visée d'un joueur dépend des deux (R21). " +
                "Écris un ballon et « possession »: \"A\" ou \"B\", ou impose une cible et une allure à ces joueurs.");
    }

    /// <summary>
    /// Pose les joueurs que la situation dit « sur leur photo » (ni position ni poste), avant la moindre
    /// ligne du journal : d'abord ceux de l'équipe sans ballon (leur place ne dépend que du ballon), puis
    /// ceux de l'équipe en possession (la leur dépend aussi des adversaires : R26, R27).
    /// </summary>
    private static void PoserSurLesPhotos(EtatDuMatch etat, IReadOnlyList<JoueurSurLeTerrain> aPoser, DecisionDesJoueurs vraie)
    {
        if (aPoser.Count == 0) return;
        foreach (bool enPossession in new[] { false, true })
        {
            IReadOnlyList<(double X, double Y)?> visees = vraie.PositionsVisees(etat.Photographier());
            for (int i = 0; i < etat.Joueurs.Count; i++)
            {
                JoueurSurLeTerrain j = etat.Joueurs[i];
                if (!aPoser.Contains(j) || (j.Equipe == etat.Possession) != enPossession) continue;
                if (visees[i] is not (double x, double y))
                    throw new ErreurDEntree(
                        $"Joueur {j.Equipe}{j.Numero} : ni « position » ni « poste » ne sont écrits, et le placement ne sait pas où le poser" +
                        " : il n'a pas d'emplacement de champ dans la tactique." +
                        " Écris sa « position » dans la situation.");
                j.X = x;
                j.Y = y;
            }
        }
        if (etat.Ballon.Etat == BallonSurLeTerrain.Tenu && etat.Ballon.Porteur != null)
        {
            etat.Ballon.X = etat.Ballon.Porteur.X;
            etat.Ballon.Y = etat.Ballon.Porteur.Y;
        }
    }

    /// <summary>
    /// La clé facultative « avertis_au_depart » du départ (lot 15, S160) : ces joueurs ont déjà un carton jaune, reçu « au
    /// pas 0 » ; R210 leur compte le suivant comme le deuxième. Aucune ligne au journal : ce carton est d'avant la scène.
    /// </summary>
    private static void AvertirAuDepart(Valeur depart, EtatDuMatch etat)
    {
        if (depart.Chercher(CleDesAvertis) is not { EstNul: false } liste) return;
        foreach (Valeur e in liste.Elements)
        {
            string equipe = MiseEnPlace.Champ(e, "equipe").EnTexte();
            int numero = (int)MiseEnPlace.Champ(e, "numero").EnEntier();
            JoueurSurLeTerrain j = etat.Joueurs.FirstOrDefault(x => x.Equipe == equipe && x.Numero == numero)
                ?? throw new ErreurDEntree($"Situation, « {CleDesAvertis} » : le joueur {equipe}{numero} n'est pas posé.");
            etat.Cartons.Add(new CartonRecu(j, 0, "jaune", "avant_la_situation"));
        }
    }

    /// <summary>
    /// La clé facultative « elimines_au_depart » du départ (S54, tâche 2.3c ; contrôlée par LectureDesSituations) : des joueurs
    /// éliminés dès le départ, du pas 1 à « jusqu_au_pas » compris (R84), et, si « battu_par » est un numéro, marqués « en
    /// retour » contre ce porteur adverse (R103), comme au pas d'un duel perdu. Sans la clé, rien.
    /// </summary>
    private static void EliminerAuDepart(Valeur depart, EtatDuMatch etat)
    {
        if (depart.Chercher(CleDesElimines) is not { EstNul: false } liste) return;
        foreach (Valeur e in liste.Elements)
        {
            Valeur joueur = MiseEnPlace.Champ(e, "joueur");
            string equipe = MiseEnPlace.Champ(joueur, "equipe").EnTexte();
            int numero = (int)MiseEnPlace.Champ(joueur, "numero").EnEntier();
            JoueurSurLeTerrain j = etat.Joueurs.FirstOrDefault(x => x.Equipe == equipe && x.Numero == numero)
                ?? throw new ErreurDEntree($"Situation, « {CleDesElimines} » : le joueur {equipe}{numero} n'est pas posé.");
            j.ElimineJusquAuPas = MiseEnPlace.Champ(e, "jusqu_au_pas").EnEntier();
            Valeur battu = MiseEnPlace.Champ(e, "battu_par");
            if (battu.EstNul) continue;
            string autre = equipe == Evenement.EquipeA ? Evenement.EquipeB : Evenement.EquipeA;
            int p = (int)battu.EnEntier();
            j.EnRetourContre = etat.Joueurs.FirstOrDefault(x => x.Equipe == autre && x.Numero == p)
                ?? throw new ErreurDEntree($"Situation, « {CleDesElimines} » : le porteur {autre}{p} qui a battu {equipe}{numero} n'est pas posé.");
        }
    }

    /// <summary>La clé « tirages_de_lecture » du départ d'une situation (contrôlée par LectureDesSituations) ; vide sans elle.</summary>
    private static IReadOnlyList<TiragesDeLectureImposes> TiragesDeLectureDuDepart(Valeur depart, EtatDuMatch etat)
    {
        if (depart.Chercher(CleDesTiragesDeLecture) is not { EstNul: false } liste) return Array.Empty<TiragesDeLectureImposes>();
        var tirages = new List<TiragesDeLectureImposes>();
        foreach (Valeur t in liste.Elements)
        {
            Valeur joueur = MiseEnPlace.Champ(t, "joueur");
            string equipe = MiseEnPlace.Champ(joueur, "equipe").EnTexte();
            int numero = (int)MiseEnPlace.Champ(joueur, "numero").EnEntier();
            if (!etat.Joueurs.Any(j => j.Equipe == equipe && j.Numero == numero))
                throw new ErreurDEntree($"Situation, « {CleDesTiragesDeLecture} » : le joueur {equipe}{numero} n'est pas posé.");
            tirages.Add(new TiragesDeLectureImposes(equipe, numero, MiseEnPlace.Champ(t, "pas").EnEntier(), (int)MiseEnPlace.Champ(t, "receveur").EnEntier(),
                MiseEnPlace.Champ(t, "u_passe").EnReel(), MiseEnPlace.Champ(t, "u_autres").EnReel(), MiseEnPlace.Champ(t, "u_intuition").EnReel()));
        }
        return tirages;
    }

    /// <summary>Vrai si la situation éteint cette règle (clé facultative « regles_eteintes » du départ). Un nom inconnu est refusé.</summary>
    private static bool RegleEteinte(Valeur depart, string regle) => RegleNommee(depart, regle, CleDesReglesEteintes, ReglesQuOnPeutEteindre, "éteindre");

    /// <summary>Vrai si la situation allume cette règle éteinte par défaut (clé facultative « regles_allumees »). Un nom inconnu est refusé.</summary>
    private static bool RegleAllumee(Valeur depart, string regle) => RegleNommee(depart, regle, CleDesReglesAllumees, ReglesQuOnPeutAllumer, "allumer");

    private static bool RegleNommee(Valeur depart, string regle, string cle, IReadOnlyList<string> possibles, string verbe)
    {
        if (depart.Chercher(cle) is not { EstNul: false } liste) return false;
        bool trouvee = false;
        foreach (Valeur r in liste.Elements)
        {
            if (!possibles.Contains(r.EnTexte()))
                throw new ErreurDEntree($"Situation : « {cle} » nomme « {r.EnTexte()} », une règle que le moteur agents ne sait pas {verbe}. Possibles : {string.Join(", ", possibles)}.");
            if (r.EnTexte() == regle) trouvee = true;
        }
        return trouvee;
    }

    /// <summary>
    /// Les lignes défensives qu'une situation impose (clé facultative « lignes_defensives » du départ), des numéros du
    /// fichier aux emplacements que la Décision connaît. Un membre doit être un joueur de champ posé, avec son emplacement.
    /// </summary>
    private static IReadOnlyList<LigneImposee> LignesImposees(Valeur depart, EtatDuMatch etat)
    {
        if (depart.Chercher(CleDesLignesDefensives) is not { EstNul: false } lignes) return Array.Empty<LigneImposee>();
        var liste = new List<LigneImposee>();
        foreach (Champ c in lignes.Champs)
        {
            int Emplacement(long numero)
            {
                foreach (JoueurSurLeTerrain j in etat.Joueurs)
                    if (j.Equipe == c.Nom && j.Numero == numero)
                        return j.Emplacement is int k && !j.EstGardien ? k
                            : throw new ErreurDEntree($"Situation, « {CleDesLignesDefensives} » : le joueur {c.Nom}{numero} n'est pas un joueur de champ de sa tactique ; il ne peut pas être membre de la ligne défensive.");
                throw new ErreurDEntree($"Situation, « {CleDesLignesDefensives} » : le joueur {c.Nom}{numero} n'est pas posé.");
            }
            int[] membres = MiseEnPlace.Champ(c.Valeur, "membres").Elements.Select(m => Emplacement(m.EnEntier())).ToArray();
            Valeur meneur = MiseEnPlace.Champ(c.Valeur, "meneur");
            liste.Add(new LigneImposee(c.Nom, membres, meneur.EstNul ? null : Emplacement(meneur.EnEntier())));
        }
        return liste;
    }

    /// <summary>R20 dans l'en-tête (demande 8) : les limites des zones, quand le terrain est celui des photos. Sinon le champ est absent.</summary>
    private static ZonesDEntete? Zones(DecisionDesJoueurs vraie)
    {
        if (!vraie.TerrainDesPhotos) return null;
        (IReadOnlyList<double> x, IReadOnlyList<double> y) = vraie.LimitesDesZones();
        return new ZonesDEntete(x.Select(m => Geometrie.EnCentimetres(m)).ToArray(), y.Select(m => Geometrie.EnCentimetres(m)).ToArray(), Geometrie.EnCentimetres(vraie.LimiteDeRelance));
    }

    /// <summary>
    /// Les champs d'une équipe dans l'en-tête : son gardien (demande 13), et, calculés par la Décision au
    /// départ (demande 12, R22, R90), sa ligne défensive, son meneur et sa ligne du milieu. Une ligne dont
    /// aucun membre n'est sur le terrain (situation à effectif réduit) est absente, jamais vide.
    /// </summary>
    private static FacultatifsDEquipe ChampsDEquipe(EquipeDuMatch equipe, string cote, DecisionDesJoueurs vraie, EtatDuMatch etat)
    {
        LignesDUneEquipe lignes = vraie.Lignes(cote, etat.Photographier().Joueurs);
        return new FacultatifsDEquipe
        {
            Gardien = Gardien(equipe, cote),
            LigneDefensive = lignes.Defensive.Count > 0 ? lignes.Defensive : null,
            MeneurLigne = lignes.Meneur,
            LigneDuMilieu = lignes.Milieu.Count > 0 ? lignes.Milieu : null,
        };
    }

    /// <summary>
    /// R88 sur les deux tactiques reçues, réunies : triées dans l'ordre des caractères, sans doublon.
    /// Lot 12 : une règle allumée fait lire son curseur ; il quitte la liste pour « relance » et « attaque_placee »
    /// (« entree_surface » et « entre_les_lignes », R189 et R190 : pour « attaque_placee » seulement) et reste « non lu »
    /// dans « defense ». Lot éteint : la liste d'avant, au caractère près.
    /// </summary>
    private IReadOnlyList<string> TactiquesNonLues(EntreeDuMatch entree, InterrupteursDuLot12 lot12)
    {
        IReadOnlyList<(string Curseur, bool EnRelance)> allumes = lot12.CurseursLus();
        IReadOnlyCollection<string> curseurs = allumes.Count == 0 ? CurseursLus : CurseursLus.Concat(allumes.Select(c => c.Curseur)).ToArray();
        var tous = new SortedSet<string>(StringComparer.Ordinal);
        foreach (EquipeDuMatch e in new[] { entree.Equipes.A, entree.Equipes.B })
        {
            foreach (string chemin in _r88(e.Tactique, curseurs, ConsignesLues))
                tous.Add(chemin);
            if (allumes.All(c => c.EnRelance)) continue;
            // Les curseurs lus en attaque placée seulement restent « non lus » en relance, s'ils l'étaient.
            IReadOnlyList<string> avant = _r88(e.Tactique, CurseursLus, ConsignesLues);
            foreach ((string curseur, bool enRelance) in allumes)
            {
                string chemin = $"roles.{DecisionDesJoueurs.PhaseRelance}.{curseur}";
                if (!enRelance && avant.Contains(chemin)) tous.Add(chemin);
            }
        }
        return tous.ToArray();
    }

    /// <summary>Le numéro du gardien de l'équipe (demande 13) : le joueur dont le champ « gardien » vaut oui. Un seul.</summary>
    private static int? Gardien(EquipeDuMatch equipe, string cote)
    {
        int[] gardiens = equipe.Joueurs.Where(MiseEnPlace.EstGardien).Select(j => j.Numero).ToArray();
        if (gardiens.Length > 1)
            throw new ErreurDEntree($"L'équipe {cote} (« {equipe.Nom} ») a {gardiens.Length} joueurs marqués gardien : {string.Join(", ", gardiens)}. Il en faut un seul.");
        return gardiens.Length == 1 ? gardiens[0] : null;
    }

    /// <summary>
    /// Le champ « situation » de l'en-tête : nom, empreinte du fichier, affichage. La commande les range
    /// dans le départ, sous « situation », avec ce que la situation impose.
    /// </summary>
    private static SituationDEntete? SituationDuDepart(Valeur depart)
    {
        Valeur? s = depart.Chercher("situation");
        if (s == null || s.EstNul) return null;
        return new SituationDEntete(
            MiseEnPlace.Champ(s, "nom").EnTexte(),
            MiseEnPlace.Champ(s, "empreinte").EnTexte(),
            MiseEnPlace.Champ(s, "affichage"));
    }
}
