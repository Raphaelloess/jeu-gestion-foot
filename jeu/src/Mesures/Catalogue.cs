namespace Jeu.Mesures;

/// <summary>
/// Une quantité élémentaire : un nombre entier compté ou additionné sur un seul match, à partir de
/// son journal. « TireeDesPositions » dit si elle a besoin des lignes « trame » (un journal sans
/// positions continues ne peut pas la fournir). « TireeDeLEntete » dit si elle a besoin du sens d'attaque
/// ou des champs facultatifs de l'en-tête (gardien, lignes) : un journal qui ne les écrit pas ne peut pas la fournir.
/// </summary>
public sealed record Quantite(string Nom, bool TireeDesPositions, string Explication, bool TireeDeLEntete = false);

/// <summary>Les trois façons de résumer un lot. C'est le module Lot qui fait le calcul.</summary>
public enum FaconDeResumer
{
    /// <summary>Le total sur tous les matchs, divisé par le nombre de matchs.</summary>
    TotalParMatch,

    /// <summary>Le total d'une quantité divisé par le total d'une autre.</summary>
    RapportDeDeuxTotaux,

    /// <summary>L'écart typique de la quantité d'un match à l'autre.</summary>
    EcartTypiqueEntreMatchs,

    /// <summary>
    /// Pour chaque match, 100 × une quantité / une autre, moins 50 ; puis la racine de la moyenne des carrés de ces écarts
    /// (la possession autour de 50, convention M8 de la liste des tests). Un match où le bas est nul rend la grandeur incalculable.
    /// </summary>
    EcartAutourDeCinquanteDUnRapport,
}

/// <summary>
/// Une grandeur : le nom que le tableau des seuils emploie, et la façon de la tirer des quantités
/// élémentaires. « Diviseur » ne fait que changer d'unité (des centimètres aux mètres) ; « Multiplicateur »
/// vaut 100 pour une grandeur écrite en pourcentage (le rapport est multiplié par 100).
/// Une grandeur qui porte sur une équipe le dit par son nom : il finit par _A ou _B.
/// </summary>
public sealed record Grandeur(
    string Nom,
    FaconDeResumer Facon,
    string Quantite,
    string? Diviseuse,
    long Diviseur,
    string Unite,
    int Decimales,
    string Explication,
    long Multiplicateur = 1);

/// <summary>
/// Tout ce que le module Mesures sait mesurer. Les genres d'événements sont ceux qu'on lit dans le
/// journal : ce module ne connaît que le journal, jamais le moteur qui l'a écrit.
/// Aucun seuil ici : les fourchettes vivent dans le tableau des seuils.
/// </summary>
public static class Catalogue
{
    public const string GenreAnomalieTechnique = "anomalie_technique";
    public const string GenreRebond = "essai_rebond";
    public const string GenreContact = "essai_contact";
    public const string GenreSignal = "essai_signal";

    public const string Pas = "pas";
    public const string Trames = "trames";
    public const string Evenements = "evenements";
    public const string AnomaliesTechniques = "anomalies_techniques";
    public const string Rebonds = "rebonds";
    public const string Contacts = "contacts";
    public const string ContactsA = "contacts_A";
    public const string ContactsB = "contacts_B";
    public const string Signaux = "signaux";
    public const string SignauxA = "signaux_A";
    public const string SignauxB = "signaux_B";
    public const string DistanceDuBallonCm = "distance_du_ballon_cm";
    public const string HauteurDuBallonCumuleeCm = "hauteur_du_ballon_cumulee_cm";
    public const string DistanceDesJoueursCmA = "distance_des_joueurs_cm_A";
    public const string DistanceDesJoueursCmB = "distance_des_joueurs_cm_B";

    // --- Quantités de l'étape 1 du moteur (tâche 1.5b). Toutes entières. « remise non » : passe jouée en jeu courant, hors remise en jeu.
    public const string PassesTentees = "passes_tentees";
    public const string PassesJugees = "passes_jugees";
    public const string PassesReussies = "passes_reussies";
    public const string Tirs = "tirs";
    public const string TirsJuges = "tirs_juges";
    public const string TirsCadres = "tirs_cadres";
    public const string PossessionPasA = "possession_pas_A";
    public const string BallonEnJeuPas = "ballon_en_jeu_pas";
    public const string PassesTenteesA = "passes_tentees_A";
    public const string PassesJugeesA = "passes_jugees_A";
    public const string PassesReussiesA = "passes_reussies_A";
    public const string PassesLonguesJugeesA = "passes_longues_jugees_A";
    public const string SequencesA = "sequences_A";
    public const string RecuperationsA = "recuperations_A";
    public const string RecuperationsHauteurCmA = "recuperations_hauteur_cm_A";
    public const string TirsA = "tirs_A";
    public const string TirsDistanceCmA = "tirs_distance_cm_A";
    public const string CentresB = "centres_B";
    public const string PassesRemiseNonTenteesB = "passes_remise_non_tentees_B";
    public const string PassesRemiseNonTenteesBDansLeCampDeA = "passes_remise_non_tentees_B_camp_de_A";
    public const string PassesRemiseNonJugeesB = "passes_remise_non_jugees_B";
    public const string PassesRemiseNonSansGainB = "passes_remise_non_sans_gain_B";
    public const string PassesRemiseNonReussiesB = "passes_remise_non_reussies_B";
    public const string PassesRemiseNonReussiesCouloirsB = "passes_remise_non_reussies_couloirs_B";
    public const string PassesEntreLesLignesB = "passes_entre_les_lignes_B";
    public const string TramesPossessionB = "trames_possession_B";
    public const string BlocDernierDefenseurCmA = "bloc_dernier_defenseur_cm_A";
    public const string BlocLongueurCmA = "bloc_longueur_cm_A";
    public const string BlocLargeurCmA = "bloc_largeur_cm_A";
    public const string TramesAttaquePlaceeA = "trames_attaque_placee_A";
    public const string BlocLargeurEnAttaqueCmA = "bloc_largeur_en_attaque_cm_A";

    // --- Critère « porteur bloqué » (spécification, sous R45, 2026-12-12) : un contrôle du code, pas une mesure d'équilibrage.
    public const string PorteursBloques = "porteurs_bloques";
    public const string PlusLonguePossessionPas = "plus_longue_possession_pas";
    // --- Compteurs de la tâche 2.2, étape 3 (spécification, sous R57 « Au plus k adversaires » et sous R58 « Contact d'un joueur
    // --- surpris ») : des constats, comparés à des repères réels, jamais des cibles. Calcul : JoueursAuBallon.cs.
    public const string Buts = "buts";
    public const string BallonPassesSol = "ballon_passes_sol";
    public const string BallonPassesLobees = "ballon_passes_lobees";
    // --- Étape 2.5b (2026-12-15) : fautes, coups francs, duels et tacles, jeu de tête. Des signaux, jamais des cibles. Calcul : DuelsEtFautes.cs.
    public const string FautesA = "fautes_A", FautesB = "fautes_B", CoupsFrancsA = "coups_francs_A", CoupsFrancsB = "coups_francs_B";
    public const string DuelsSol = "duels_sol", DuelsSolGagnesParLeDefenseur = "duels_sol_gagnes_defenseur", DuelsSolGagnesParLePorteur = "duels_sol_gagnes_porteur", DuelsSolFautes = "duels_sol_fautes";
    public const string TaclesGagnes = "tacles_gagnes", TaclesPerdus = "tacles_perdus", TaclesFautes = "tacles_dont_fautes";
    public const string DuelsAeriensGagnesA = "duels_aeriens_gagnes_A", DuelsAeriensGagnesB = "duels_aeriens_gagnes_B";
    public const string Tetes = "tetes", TetesSansDuel = "tetes_sans_duel", TetesDegagements = "tetes_degagements";
    // --- Mesures P12 (décision du board du 2026-12-13) : où sont les défenseurs au moment du tir. Des signaux, jamais des seuils.
    // --- Calcul : DefenseDesTirs.cs. « Triangle » : le triangle tireur-poteaux du but attaqué, adversaires de champ seuls, à l'état du pas d'avant le tir.
    public static readonly string[] TirsTriangle = { "tirs_triangle_0", "tirs_triangle_1", "tirs_triangle_2", "tirs_triangle_3_plus" };
    public const string TirsMesuresDuTriangle = "tirs_mesures_du_triangle";
    public const string TirsTriangleSomme = "tirs_triangle_somme";
    public const string TirsContres = "tirs_contres";
    public const string TirsHorsSurface = "tirs_hors_surface";
    // --- R113 (2026-12-15, tirer de loin faute de mieux) : le champ « repli » de la ligne « tir ». Calcul : DefenseDesTirs.cs.
    public const string TirsAvecRepliEcrit = "tirs_avec_repli_ecrit", TirsDeRepli = "tirs_de_repli", TirsHorsSurfaceDeRepli = "tirs_hors_surface_de_repli";
    // --- Retouche de l'axe du 2026-12-14 : ce qui départage les causes, sur les positions réelles. Calcul : DefenseDesTirs.cs.
    // 1. Le triangle une seconde avant le tir (à partir de la place du tireur à ce moment-là).
    public const string TirsTriangleAvantMesures = "tirs_triangle_avant_mesures", TirsTriangleAvantOuverts = "tirs_triangle_avant_ouverts", TirsTriangleAvantSomme = "tirs_triangle_avant_somme";
    // 2. Au tir : les joueurs de l'équipe qui défend par motif, et le chemin qu'ils ont fait dans la dernière seconde.
    public const string TirsRolesMesures = "tirs_roles_mesures", TirsRolesCadrage = "tirs_roles_cadrage", TirsRolesCouverture = "tirs_roles_couverture",
        TirsRolesFermeture = "tirs_roles_fermeture", TirsRolesMarquage = "tirs_roles_marquage",
        TirsRolesCheminMesures = "tirs_roles_chemin_mesures", TirsRolesCheminCm = "tirs_roles_chemin_cm";
    // 3. Du ballon reçu par le tireur à sa frappe.
    public const string TirsApresReception = "tirs_apres_reception", TirsReceptionDelaiMs = "tirs_reception_delai_ms", TirsJusteApresPasseDansLaZone = "tirs_juste_apres_passe_dans_la_zone";
    // 4. Le ballon plus bas que la ligne défensive.
    public const string TirsLigneMesures = "tirs_ligne_mesures", TirsBallonSousLaLigne = "tirs_ballon_sous_la_ligne";
    // 5. Les tirs contrés : qui, avec quel motif, à quelle distance de la trajectoire.
    public const string TirsContresLus = "tirs_contres_lus", TirsContresParAdversaire = "tirs_contres_par_adversaire", TirsContresParLEquipeDuTireur = "tirs_contres_par_l_equipe_du_tireur",
        TirsContresMotifCadrage = "tirs_contres_motif_cadrage", TirsContresMotifCouverture = "tirs_contres_motif_couverture", TirsContresMotifFermeture = "tirs_contres_motif_fermeture_axe",
        TirsContresMotifMarquage = "tirs_contres_motif_marquage", TirsContresMotifAutre = "tirs_contres_motif_autre",
        TirsContresDistanceMesures = "tirs_contres_distance_mesures", TirsContresDistanceCm = "tirs_contres_distance_cm";
    // 6. Le tireur seul avant sa réception, et les attaquants de la zone de danger sans défenseur à moins de 8 m.
    public const string TirsSeulMesures = "tirs_seul_mesures", TirsSeulDistanceCm = "tirs_seul_distance_cm", TirsSeulAPlusDe8m = "tirs_seul_a_plus_de_8m",
        TirsAttaquantsDeLaZone = "tirs_attaquants_de_la_zone", TirsAttaquantsSansPreneur = "tirs_attaquants_sans_preneur", TirsAvecAttaquantSansPreneur = "tirs_avec_attaquant_sans_preneur",
        TirsAttaquantsMesures = "tirs_attaquants_mesures";
    private static readonly string[] Cases = { "0", "1", "2", "3_4", "5_plus" };
    /// <summary>Passes au sol selon le nombre d'adversaires de champ distincts au motif interception entre pas et pas_fin (0, 1, 2, 3-4, 5 et plus).</summary>
    public static readonly string[] BallonEnvoyes = Cases.Select(c => "ballon_envoyes_" + c).ToArray();
    public const string BallonEnvoyesSomme = "ballon_envoyes_somme";
    public const string BallonEnvoyesMax = "ballon_envoyes_max";
    /// <summary>Passes au sol selon le plus grand nombre de ces adversaires au même pas.</summary>
    public static readonly string[] BallonSimultanes = Cases.Select(c => "ballon_simultanes_" + c).ToArray();
    public const string BallonSimultanesMax = "ballon_simultanes_max";
    /// <summary>Passes au sol reçues, selon le nombre d'adversaires envoyés (dès 1 : une coupe ratée).</summary>
    public static readonly string[] BallonRecuesSol = Cases.Select(c => "ballon_recues_sol_envoyes_" + c).ToArray();
    /// <summary>Tirs de l'équipe du passeur dans les 10 s après la dernière de ses passes au sol reçues, selon la case de cette passe.</summary>
    public static readonly string[] BallonTirs10s = Cases.Select(c => "ballon_tirs_10s_envoyes_" + c).ToArray();
    /// <summary>Passes touchées au départ (premier contact dans les 4 premiers pas) : « sol » ou « lobee », par un adversaire, un partenaire non visé ou le visé.</summary>
    public static string BallonDepart(bool auSol, string qui) => $"ballon_depart_{(auSol ? "sol" : "lobee")}_{qui}";
    private static readonly string[] Departs = { BallonDepart(true, "adversaire"), BallonDepart(true, "partenaire"), BallonDepart(true, "vise"),
        BallonDepart(false, "adversaire"), BallonDepart(false, "partenaire"), BallonDepart(false, "vise") };
    public const string BallonDepartAdversairePositionInconnue = "ballon_depart_adversaire_position_inconnue";
    /// <summary>Ces passes touchées au départ par un adversaire, selon sa distance au passeur dans l'état du pas de la frappe : moins de 0,5 m, 0,5 à 1 m, 1 à 2 m, 2 m et plus.</summary>
    public static readonly string[] BallonDepartAdversaireDistance = { "ballon_depart_adversaire_d_0_05", "ballon_depart_adversaire_d_05_1", "ballon_depart_adversaire_d_1_2", "ballon_depart_adversaire_d_2_plus" };
    /// <summary>Selon l'angle θ entre la passe et le toucheur, vu du passeur (0 = dans l'axe) : 0-45°, 45-90°, 90-135°, 135-180°.</summary>
    public static readonly string[] BallonDepartAdversaireAngle = { "ballon_depart_adversaire_angle_0_45", "ballon_depart_adversaire_angle_45_90", "ballon_depart_adversaire_angle_90_135", "ballon_depart_adversaire_angle_135_180" };
    /// <summary>Les mêmes, pour un toucheur à moins d'1 m du passeur (le presseur collé).</summary>
    public static readonly string[] BallonDepartAdversaireColleAngle = { "ballon_depart_colle_angle_0_45", "ballon_depart_colle_angle_45_90", "ballon_depart_colle_angle_90_135", "ballon_depart_colle_angle_135_180" };

    /// <summary>Les quantités, dans l'ordre des colonnes du détail par match.</summary>
    public static IReadOnlyList<Quantite> Quantites { get; } = new[]
    {
        new Quantite(Pas, false, "Le dernier pas simulé du match."),
        new Quantite(Trames, true, "Le nombre de lignes de positions du journal."),
        new Quantite(Evenements, false, "Le nombre d'événements du journal, tous genres confondus."),
        new Quantite(AnomaliesTechniques, false, "Le nombre d'événements de genre anomalie_technique : attendu à zéro."),
        new Quantite(Rebonds, false, "Le nombre d'événements de genre essai_rebond."),
        new Quantite(Contacts, false, "Le nombre d'événements de genre essai_contact."),
        new Quantite(ContactsA, false, "Les essai_contact de l'équipe A."),
        new Quantite(ContactsB, false, "Les essai_contact de l'équipe B."),
        new Quantite(Signaux, false, "Le nombre d'événements de genre essai_signal."),
        new Quantite(SignauxA, false, "Les essai_signal de l'équipe A."),
        new Quantite(SignauxB, false, "Les essai_signal de l'équipe B."),
        new Quantite(DistanceDuBallonCm, true, "Le chemin du ballon d'une trame à la suivante, additionné, en centimètres."),
        new Quantite(HauteurDuBallonCumuleeCm, true, "La hauteur du ballon additionnée sur toutes les trames, en centimètres."),
        new Quantite(DistanceDesJoueursCmA, true, "Le chemin de tous les joueurs de l'équipe A, additionné, en centimètres."),
        new Quantite(DistanceDesJoueursCmB, true, "Le chemin de tous les joueurs de l'équipe B, additionné, en centimètres."),
        new Quantite(PassesTentees, false, "Les passes tentées des deux équipes : événements passe dont remise n'est pas touche."),
        new Quantite(PassesJugees, false, "Les passes tentées dont l'issue n'est pas sans_suite."),
        new Quantite(PassesReussies, false, "Les passes jugées d'issue recue."),
        new Quantite(Tirs, false, "Les événements tir, toutes issues confondues."),
        new Quantite(TirsJuges, false, "Les tirs dont l'issue n'est pas sans_suite."),
        new Quantite(TirsCadres, false, "Les tirs d'issue cadre."),
        new Quantite(PossessionPasA, false, "Les pas de ballon en jeu où l'équipe A est en possession."),
        new Quantite(BallonEnJeuPas, false, "Les pas de ballon en jeu, entre une remise_en_jeu et le ballon_mort suivant."),
        new Quantite(PassesTenteesA, false, "Les passes tentées de l'équipe A."),
        new Quantite(PassesJugeesA, false, "Les passes jugées de l'équipe A."),
        new Quantite(PassesReussiesA, false, "Les passes réussies de l'équipe A."),
        new Quantite(PassesLonguesJugeesA, false, "Les passes jugées de A dont la longueur est d'au moins 32 mètres."),
        new Quantite(SequencesA, false, "Les séquences de A : ses remise_en_jeu, plus ses possession d'issue interception, tacle, ballon_libre ou gardien."),
        new Quantite(RecuperationsA, false, "Les possession de A d'issue interception, tacle ou ballon_libre.", TireeDeLEntete: true),
        new Quantite(RecuperationsHauteurCmA, false, "La somme des u (distance à la ligne de but de A) du lieu de ces récupérations, en centimètres.", TireeDeLEntete: true),
        new Quantite(TirsA, false, "Les tirs de l'équipe A."),
        new Quantite(TirsDistanceCmA, false, "La somme des distances des tirs de A au centre du but adverse, en centimètres.", TireeDeLEntete: true),
        new Quantite(CentresB, false, "Les événements centre de l'équipe B."),
        new Quantite(PassesRemiseNonTenteesB, false, "Les passes tentées de B dont remise vaut non."),
        new Quantite(PassesRemiseNonTenteesBDansLeCampDeA, false, "Parmi elles, celles partant du camp de A (u de A inférieur à 52,5 m).", TireeDeLEntete: true),
        new Quantite(PassesRemiseNonJugeesB, false, "Les passes jugées de B dont remise vaut non."),
        new Quantite(PassesRemiseNonSansGainB, false, "Parmi elles, celles dont l'arrivée n'est pas plus proche du but adverse que le départ.", TireeDeLEntete: true),
        new Quantite(PassesRemiseNonReussiesB, false, "Les passes réussies de B dont remise vaut non."),
        new Quantite(PassesRemiseNonReussiesCouloirsB, false, "Parmi elles, celles reçues dans un couloir extérieur (|y| de l'arrivée au-dessus de 20,4 m)."),
        new Quantite(PassesEntreLesLignesB, true, "Les passes réussies de B (remise non) reçues strictement entre la ligne défensive et la ligne du milieu de A, lues à la trame du pas de réception.", TireeDeLEntete: true),
        new Quantite(TramesPossessionB, true, "Les trames où B est en possession.", TireeDeLEntete: true),
        new Quantite(BlocDernierDefenseurCmA, true, "Sur ces trames, la somme du plus petit u parmi les joueurs de champ de A, en centimètres.", TireeDeLEntete: true),
        new Quantite(BlocLongueurCmA, true, "Sur ces trames, la somme de (plus grand u − plus petit u) parmi les joueurs de champ de A, en centimètres.", TireeDeLEntete: true),
        new Quantite(BlocLargeurCmA, true, "Sur ces trames, la somme de (plus grand y − plus petit y) parmi les joueurs de champ de A, en centimètres.", TireeDeLEntete: true),
        new Quantite(TramesAttaquePlaceeA, true, "Les trames où le dernier événement phase a pour équipe A et pour issue attaque_placee.", TireeDeLEntete: true),
        new Quantite(BlocLargeurEnAttaqueCmA, true, "Sur ces trames, la somme de (plus grand y − plus petit y) parmi les joueurs de champ de A, en centimètres.", TireeDeLEntete: true),
        new Quantite(PorteursBloques, true, "Les possessions individuelles (trames consécutives où le même joueur tient le ballon) de plus de 300 pas : porteurs bloqués, attendu à zéro."),
        new Quantite(PlusLonguePossessionPas, true, "La plus longue possession individuelle du match, en pas (trames consécutives où le même joueur tient le ballon)."),
    }.Concat(QuantitesDesJoueursAuBallon()).Concat(QuantitesDesDuelsEtDesFautes()).Concat(QuantitesDeLaDefenseDesTirs()).ToArray();

    private static IEnumerable<Quantite> QuantitesDesDuelsEtDesFautes()
    {
        yield return new Quantite(FautesA, false, "Les événements faute dont le fautif est de l'équipe A.");
        yield return new Quantite(FautesB, false, "Les événements faute dont le fautif est de l'équipe B.");
        yield return new Quantite(CoupsFrancsA, false, "Les coups francs tirés par A : remise_en_jeu de sorte coup_franc.");
        yield return new Quantite(CoupsFrancsB, false, "Les coups francs tirés par B : remise_en_jeu de sorte coup_franc.");
        yield return new Quantite(DuelsSol, false, "Les événements duel de sorte sol (tacle, dribble, ou les deux au même pas).");
        yield return new Quantite(DuelsSolGagnesParLeDefenseur, false, "Parmi eux, ceux d'issue ballon_gagne (le défenseur gagne le ballon).");
        yield return new Quantite(DuelsSolGagnesParLePorteur, false, "Parmi eux, ceux d'issue defenseur_elimine (le porteur élimine le défenseur).");
        yield return new Quantite(DuelsSolFautes, false, "Parmi eux, ceux d'issue faute (le porteur obtient un coup franc).");
        yield return new Quantite(TaclesGagnes, false, "Les duels au sol de déclencheur tacle ou tacle_et_dribble, d'issue ballon_gagne.");
        yield return new Quantite(TaclesPerdus, false, "Les duels au sol de déclencheur tacle ou tacle_et_dribble, d'issue defenseur_elimine ou faute.");
        yield return new Quantite(TaclesFautes, false, "Parmi les tacles perdus, ceux d'issue faute.");
        yield return new Quantite(DuelsAeriensGagnesA, false, "Les duels aériens (duel de sorte aerien) gagnés par un joueur de A : les perdus de B.");
        yield return new Quantite(DuelsAeriensGagnesB, false, "Les duels aériens gagnés par un joueur de B : les perdus de A.");
        yield return new Quantite(Tetes, false, "Les événements tete, toutes issues confondues.");
        yield return new Quantite(TetesSansDuel, false, "Parmi eux, ceux dont le champ duel vaut non (un seul joueur saute).");
        yield return new Quantite(TetesDegagements, false, "Parmi eux, ceux d'issue degagement (les autres sont des remises).");
    }

    private static IEnumerable<Quantite> QuantitesDeLaDefenseDesTirs()
    {
        string[] mots = { "aucun", "un", "deux", "trois ou plus" };
        for (int i = 0; i < 4; i++)
            yield return new Quantite(TirsTriangle[i], true, $"Les tirs où {mots[i]} adversaire(s) de champ se trouvent dans le triangle tireur-poteaux, à l'état du pas d'avant le tir.", TireeDeLEntete: true);
        yield return new Quantite(TirsMesuresDuTriangle, true, "Les tirs dont on a pu lire le triangle (la trame du pas d'avant existe) : le bas des parts de tirs ouverts.", TireeDeLEntete: true);
        yield return new Quantite(TirsTriangleSomme, true, "La somme, sur ces tirs, des adversaires de champ dans le triangle.", TireeDeLEntete: true);
        yield return new Quantite(TirsContres, false, "Les tirs d'issue contre.");
        yield return new Quantite(TirsHorsSurface, false, "Les tirs partis de hors de la surface de réparation adverse (plus de 16,5 m de la ligne de but, ou |y| au-dessus de 20,16 m).", TireeDeLEntete: true);
        yield return new Quantite(TirsAvecRepliEcrit, false, "Les tirs dont la ligne porte le champ « repli » (R113 allumée, moteur à agents).");
        yield return new Quantite(TirsDeRepli, false, "Les tirs retenus par R113, tir de loin faute de mieux (champ « repli » : « oui »).");
        yield return new Quantite(TirsHorsSurfaceDeRepli, false, "Parmi les tirs partis de hors de la surface, ceux retenus par R113 (champ « repli » : « oui »).", TireeDeLEntete: true);
        // Retouche de l'axe du 14 : des signaux sur les positions réelles, jamais des cibles. Tous ont besoin des trames et de l'en-tête.
        (string Nom, string Texte)[] retouche =
        {
            (TirsTriangleAvantMesures, "Les tirs dont on a pu lire le triangle une seconde avant le départ (la trame existe et le tireur y est)."),
            (TirsTriangleAvantOuverts, "Parmi eux, ceux où aucun adversaire de champ n'est dans le triangle tireur-poteaux une seconde avant le départ."),
            (TirsTriangleAvantSomme, "La somme, sur ces tirs, des adversaires de champ dans ce triangle."),
            (TirsRolesMesures, "Les tirs dont on a lu les motifs des défenseurs à l'état du pas d'avant le tir."),
            (TirsRolesCadrage, "La somme, sur ces tirs, des défenseurs de champ au motif cadrage."),
            (TirsRolesCouverture, "La somme, sur ces tirs, des défenseurs de champ au motif couverture."),
            (TirsRolesFermeture, "La somme, sur ces tirs, des défenseurs de champ au motif fermeture_axe."),
            (TirsRolesMarquage, "La somme, sur ces tirs, des défenseurs de champ au motif marquage."),
            (TirsRolesCheminMesures, "Les joueurs de ces quatre motifs dont on a aussi la position une seconde avant."),
            (TirsRolesCheminCm, "La somme, pour eux, du chemin fait pendant la dernière seconde avant le tir, en centimètres."),
            (TirsApresReception, "Les tirs dont le tireur a reçu une passe de son équipe dans les 10 secondes d'avant (la dernière passe reçue par lui)."),
            (TirsReceptionDelaiMs, "La somme, pour ces tirs, du temps entre la fin de cette passe et le départ du tir, en millisecondes."),
            (TirsJusteApresPasseDansLaZone, "Les tirs pris dans les 3 secondes après une passe reçue par le tireur dans la zone de danger (à 25 m ou moins du but attaqué)."),
            (TirsLigneMesures, "Les tirs dont on a pu comparer le ballon à la ligne défensive (meneur de la ligne écrit dans l'en-tête et trame du pas d'avant)."),
            (TirsBallonSousLaLigne, "Parmi eux, ceux où le ballon est plus près de la ligne de but que le meneur de la ligne défensive."),
            (TirsContresLus, "Les tirs contrés dont on a lu le contreur (équipe, numéro) et sa position à l'état du pas d'avant."),
            (TirsContresParAdversaire, "Parmi eux, ceux contrés par un joueur de l'équipe adverse du tireur."),
            (TirsContresParLEquipeDuTireur, "Parmi eux, ceux contrés par un joueur de l'équipe du tireur."),
            (TirsContresMotifCadrage, "Les tirs contrés dont le contreur avait le motif cadrage."),
            (TirsContresMotifCouverture, "Les tirs contrés dont le contreur avait le motif couverture."),
            (TirsContresMotifFermeture, "Les tirs contrés dont le contreur avait le motif fermeture_axe."),
            (TirsContresMotifMarquage, "Les tirs contrés dont le contreur avait le motif marquage."),
            (TirsContresMotifAutre, "Les tirs contrés dont le contreur avait un autre motif."),
            (TirsContresDistanceMesures, "Les tirs contrés dont on a pu mesurer la distance du contreur à la trajectoire (départ du tir vers le point franchi de la ligne de but)."),
            (TirsContresDistanceCm, "La somme de ces distances, en centimètres."),
            (TirsSeulMesures, "Les tirs avec réception où l'on a lu le tireur et un défenseur de champ une seconde avant la fin de la passe."),
            (TirsSeulDistanceCm, "La somme, pour eux, de la distance du tireur au défenseur de champ le plus proche une seconde avant sa réception, en centimètres."),
            (TirsSeulAPlusDe8m, "Parmi eux, ceux où ce défenseur est à plus de 8 m."),
            (TirsAttaquantsMesures, "Les tirs dont on a pu lire l'état du pas d'avant pour compter les attaquants de la zone de danger."),
            (TirsAttaquantsDeLaZone, "La somme, sur ces tirs, des attaquants de champ (le tireur exclu) dans la zone de danger, à 25 m ou moins du but attaqué."),
            (TirsAttaquantsSansPreneur, "Parmi eux, ceux dont le défenseur de champ le plus proche est à plus de 8 m."),
            (TirsAvecAttaquantSansPreneur, "Les tirs où au moins un attaquant de la zone est dans ce cas."),
        };
        // Les trois mesures de la réception ne lisent que des événements (passes et tirs) et le sens d'attaque : elles tiennent sans trames.
        string[] sansTrames = { TirsApresReception, TirsReceptionDelaiMs, TirsJusteApresPasseDansLaZone };
        foreach ((string nom, string texte) in retouche)
            yield return new Quantite(nom, !sansTrames.Contains(nom), texte, TireeDeLEntete: true);
    }

    private static IEnumerable<Quantite> QuantitesDesJoueursAuBallon()
    {
        yield return new Quantite(Buts, false, "Les événements but.");
        yield return new Quantite(BallonPassesSol, false, "Les passes au sol (trajectoire sol), remises comprises.");
        yield return new Quantite(BallonPassesLobees, false, "Les passes lobées (trajectoire lobee), remises comprises.");
        string[] mots = { "aucun", "1", "2", "3 ou 4", "5 ou plus" };
        for (int c = 0; c < 5; c++)
            yield return new Quantite(BallonEnvoyes[c], true, $"Les passes au sol où {mots[c]} adversaire(s) de champ distinct(s) ont eu le motif interception entre pas et pas_fin.");
        yield return new Quantite(BallonEnvoyesSomme, true, "La somme, sur les passes au sol, de ces adversaires distincts.");
        yield return new Quantite(BallonEnvoyesMax, true, "Le plus grand nombre de ces adversaires distincts sur une passe au sol du match.");
        for (int c = 0; c < 5; c++)
            yield return new Quantite(BallonSimultanes[c], true, $"Les passes au sol où le plus grand nombre d'adversaires au motif interception au même pas est : {mots[c]}.");
        yield return new Quantite(BallonSimultanesMax, true, "Le plus grand nombre d'adversaires au motif interception au même pas, sur une passe au sol du match.");
        for (int c = 0; c < 5; c++)
            yield return new Quantite(BallonRecuesSol[c], true, $"Les passes au sol reçues où {mots[c]} adversaire(s) ont été envoyés (dès 1 : coupe ratée).");
        for (int c = 0; c < 5; c++)
            yield return new Quantite(BallonTirs10s[c], true, $"Les tirs de l'équipe du passeur dans ]pas_fin ; pas_fin + 100] de la dernière de ses passes au sol reçues, quand {mots[c]} adversaire(s) y ont été envoyés.");
        foreach (string d in Departs)
            yield return new Quantite(d, false, "Les passes (" + (d.Contains("_sol_") ? "au sol" : "lobées") + ") dont le premier contact a lieu dans les 4 premiers pas (pas_fin − pas ≤ 3), par " +
                (d.EndsWith("adversaire") ? "un adversaire." : d.EndsWith("partenaire") ? "un partenaire non visé." : "le partenaire visé."));
        yield return new Quantite(BallonDepartAdversairePositionInconnue, true, "Parmi les passes touchées au départ par un adversaire, celles dont la trame du pas d'avant la frappe manque.");
        string[] distances = { "moins de 0,5 m", "0,5 à 1 m", "1 à 2 m", "2 m ou plus" };
        string[] angles = { "0 à 45°", "45 à 90°", "90 à 135°", "135 à 180°" };
        for (int i = 0; i < 4; i++)
            yield return new Quantite(BallonDepartAdversaireDistance[i], true, $"Passes touchées au départ par un adversaire à {distances[i]} du passeur (état du pas de la frappe).");
        for (int i = 0; i < 4; i++)
            yield return new Quantite(BallonDepartAdversaireAngle[i], true, $"Passes touchées au départ par un adversaire placé à {angles[i]} de l'axe de la passe, vu du passeur.");
        for (int i = 0; i < 4; i++)
            yield return new Quantite(BallonDepartAdversaireColleAngle[i], true, $"Les mêmes, adversaire à moins d'1 m du passeur, à {angles[i]} de l'axe de la passe.");
    }

    /// <summary>Les grandeurs que le tableau des seuils peut nommer.</summary>
    public static IReadOnlyList<Grandeur> Grandeurs { get; } = new[]
    {
        new Grandeur("rebonds_par_match", FaconDeResumer.TotalParMatch, Rebonds, null, 1, "rebonds par match", 2,
            "Tirée des événements seuls. Total des rebonds, divisé par le nombre de matchs."),
        new Grandeur("signaux_par_match", FaconDeResumer.TotalParMatch, Signaux, null, 1, "signaux par match", 2,
            "Tirée des événements seuls. Total des signaux, divisé par le nombre de matchs."),
        new Grandeur("ecart_typique_des_signaux", FaconDeResumer.EcartTypiqueEntreMatchs, Signaux, null, 1, "signaux", 2,
            "Tirée des événements seuls. Écart typique du nombre de signaux d'un match à l'autre."),
        new Grandeur("contacts_par_match_A", FaconDeResumer.TotalParMatch, ContactsA, null, 1, "contacts par match", 2,
            "Par équipe. Total des contacts de l'équipe A, divisé par le nombre de matchs."),
        new Grandeur("contacts_par_match_B", FaconDeResumer.TotalParMatch, ContactsB, null, 1, "contacts par match", 2,
            "Par équipe. Total des contacts de l'équipe B, divisé par le nombre de matchs."),
        new Grandeur("part_des_contacts_A", FaconDeResumer.RapportDeDeuxTotaux, ContactsA, Contacts, 1, "du total des contacts", 4,
            "Par équipe. Total des contacts de l'équipe A, divisé par le total des contacts des deux équipes."),
        new Grandeur("distance_du_ballon_par_match", FaconDeResumer.TotalParMatch, DistanceDuBallonCm, null, 100, "mètres par match", 2,
            "Tirée des positions. Chemin total du ballon, divisé par le nombre de matchs."),
        new Grandeur("hauteur_moyenne_du_ballon", FaconDeResumer.RapportDeDeuxTotaux, HauteurDuBallonCumuleeCm, Trames, 100, "mètres", 4,
            "Tirée des positions. Hauteur du ballon additionnée sur toutes les trames, divisée par le nombre de trames."),
        new Grandeur("distance_des_joueurs_par_match_A", FaconDeResumer.TotalParMatch, DistanceDesJoueursCmA, null, 100, "mètres par match", 2,
            "Par équipe, tirée des positions. Chemin total des joueurs de l'équipe A, divisé par le nombre de matchs."),
        new Grandeur("distance_des_joueurs_par_match_B", FaconDeResumer.TotalParMatch, DistanceDesJoueursCmB, null, 100, "mètres par match", 2,
            "Par équipe, tirée des positions. Chemin total des joueurs de l'équipe B, divisé par le nombre de matchs."),

        // --- Les vingt grandeurs de l'étape 1 (specs/equilibrage/seuils.md). Les pourcentages sont des rapports multipliés par 100.
        new Grandeur("passes_par_match", FaconDeResumer.TotalParMatch, PassesTentees, null, 1, "passes par match", 2,
            "Passes tentées des deux équipes (touches non comptées), divisées par le nombre de matchs."),
        new Grandeur("taux_passes_reussies", FaconDeResumer.RapportDeDeuxTotaux, PassesReussies, PassesJugees, 1, "%", 2,
            "100 × passes réussies / passes jugées, deux équipes ensemble.", 100),
        new Grandeur("tirs_par_match", FaconDeResumer.TotalParMatch, Tirs, null, 1, "tirs par match", 2,
            "Tirs des deux équipes, toutes issues, divisés par le nombre de matchs."),
        new Grandeur("tirs_pour_100_passes", FaconDeResumer.RapportDeDeuxTotaux, Tirs, PassesTentees, 1, "tirs pour 100 passes", 3,
            "100 × tirs / passes tentées, deux équipes ensemble.", 100),
        new Grandeur("part_tirs_cadres", FaconDeResumer.RapportDeDeuxTotaux, TirsCadres, TirsJuges, 1, "%", 2,
            "100 × tirs cadrés / tirs jugés (un tir sans_suite n'entre pas dans le diviseur).", 100),
        new Grandeur("ecart_typique_possession_A", FaconDeResumer.EcartAutourDeCinquanteDUnRapport, PossessionPasA, BallonEnJeuPas, 1, "points de possession", 2,
            "Racine de la moyenne, sur les matchs, du carré de (possession de A en % moins 50)."),
        new Grandeur("hauteur_recuperations_A", FaconDeResumer.RapportDeDeuxTotaux, RecuperationsHauteurCmA, RecuperationsA, 100, "mètres", 2,
            "Moyenne de u (distance à la ligne de but de A) des récupérations de A."),
        new Grandeur("passes_entre_les_lignes_B", FaconDeResumer.TotalParMatch, PassesEntreLesLignesB, null, 1, "passes par match", 2,
            "Passes réussies de B reçues entre la ligne défensive et la ligne du milieu de A, par match."),
        new Grandeur("part_passes_sans_gain_B", FaconDeResumer.RapportDeDeuxTotaux, PassesRemiseNonSansGainB, PassesRemiseNonJugeesB, 1, "%", 2,
            "100 × passes jugées de B sans gain de terrain / passes jugées de B (remise non).", 100),
        new Grandeur("part_passes_recues_couloirs_B", FaconDeResumer.RapportDeDeuxTotaux, PassesRemiseNonReussiesCouloirsB, PassesRemiseNonReussiesB, 1, "%", 2,
            "100 × passes réussies de B reçues en couloir extérieur / passes réussies de B (remise non).", 100),
        new Grandeur("centres_par_match_B", FaconDeResumer.TotalParMatch, CentresB, null, 1, "centres par match", 2,
            "Centres de B, par match."),
        new Grandeur("part_passes_longues_A", FaconDeResumer.RapportDeDeuxTotaux, PassesLonguesJugeesA, PassesJugeesA, 1, "%", 2,
            "100 × passes jugées de A d'au moins 32 mètres / passes jugées de A.", 100),
        new Grandeur("taux_passes_reussies_A", FaconDeResumer.RapportDeDeuxTotaux, PassesReussiesA, PassesJugeesA, 1, "%", 2,
            "100 × passes réussies de A / passes jugées de A.", 100),
        new Grandeur("passes_par_sequence_A", FaconDeResumer.RapportDeDeuxTotaux, PassesTenteesA, SequencesA, 1, "passes par séquence", 2,
            "Passes tentées de A / séquences de A."),
        new Grandeur("distance_tirs_A", FaconDeResumer.RapportDeDeuxTotaux, TirsDistanceCmA, TirsA, 100, "mètres", 2,
            "Moyenne de la distance des tirs de A au centre du but adverse."),
        new Grandeur("part_passes_camp_adverse_B", FaconDeResumer.RapportDeDeuxTotaux, PassesRemiseNonTenteesBDansLeCampDeA, PassesRemiseNonTenteesB, 1, "%", 2,
            "100 × passes tentées de B (remise non) parties du camp de A / passes tentées de B (remise non).", 100),
        new Grandeur("hauteur_dernier_defenseur_A", FaconDeResumer.RapportDeDeuxTotaux, BlocDernierDefenseurCmA, TramesPossessionB, 100, "mètres", 2,
            "Moyenne, sur les trames où B a le ballon, du plus petit u parmi les joueurs de champ de A."),
        new Grandeur("longueur_bloc_A", FaconDeResumer.RapportDeDeuxTotaux, BlocLongueurCmA, TramesPossessionB, 100, "mètres", 2,
            "Moyenne, sur les trames où B a le ballon, de la longueur du bloc de A."),
        new Grandeur("largeur_bloc_A", FaconDeResumer.RapportDeDeuxTotaux, BlocLargeurCmA, TramesPossessionB, 100, "mètres", 2,
            "Moyenne, sur les trames où B a le ballon, de la largeur du bloc de A."),
        new Grandeur("largeur_avec_ballon_A", FaconDeResumer.RapportDeDeuxTotaux, BlocLargeurEnAttaqueCmA, TramesAttaquePlaceeA, 100, "mètres", 2,
            "Moyenne, sur les trames d'attaque placée de A, de la largeur de A."),
    };

    /// <summary>Le rang d'une quantité dans la liste, ou −1 si ce nom n'existe pas.</summary>
    public static int Rang(string quantite)
    {
        for (int i = 0; i < Quantites.Count; i++)
            if (string.Equals(Quantites[i].Nom, quantite, StringComparison.Ordinal)) return i;
        return -1;
    }

    /// <summary>La grandeur de ce nom, ou rien : une grandeur inconnue ne doit jamais passer pour mesurée.</summary>
    public static Grandeur? Trouver(string grandeur)
    {
        foreach (Grandeur g in Grandeurs)
            if (string.Equals(g.Nom, grandeur, StringComparison.Ordinal)) return g;
        return null;
    }
}
