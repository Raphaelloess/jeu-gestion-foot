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
    };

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
