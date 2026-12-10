namespace Jeu.Mesures;

/// <summary>
/// Une quantité élémentaire : un nombre entier compté ou additionné sur un seul match, à partir de
/// son journal. « TireeDesPositions » dit si elle a besoin des lignes « trame » (un journal sans
/// positions continues ne peut pas la fournir).
/// </summary>
public sealed record Quantite(string Nom, bool TireeDesPositions, string Explication);

/// <summary>Les trois façons de résumer un lot. C'est le module Lot qui fait le calcul.</summary>
public enum FaconDeResumer
{
    /// <summary>Le total sur tous les matchs, divisé par le nombre de matchs.</summary>
    TotalParMatch,

    /// <summary>Le total d'une quantité divisé par le total d'une autre.</summary>
    RapportDeDeuxTotaux,

    /// <summary>L'écart typique de la quantité d'un match à l'autre.</summary>
    EcartTypiqueEntreMatchs,
}

/// <summary>
/// Une grandeur : le nom que le tableau des seuils emploie, et la façon de la tirer des quantités
/// élémentaires. « Diviseur » ne fait que changer d'unité (des centimètres aux mètres).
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
    string Explication);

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
