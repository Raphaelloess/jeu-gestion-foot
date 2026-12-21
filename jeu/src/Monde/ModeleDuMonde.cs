namespace Jeu.Monde;

/// <summary>Un club tel qu'il est écrit dans clubs.json (spécification du monde, « Données »). Tout chiffre est caché au joueur.</summary>
public sealed record Club(
    string Id, string Nom, string Pays, int Division, string Ville, long Habitants, int? Fondation,
    double Revenus, double MasseSalariale, double Prestige, double NiveauCible, string Strategie,
    string Stade, long Capacite);

/// <summary>Un joueur tel qu'il est écrit dans joueurs.json. Les noms de champs sont ceux de specs/monde/00-contrat-joueur.md.</summary>
public sealed record Joueur(
    string Id, string Club, string Nom, string Prenom, string Nationalite, string PosteOrigine, bool Jeune,
    int Age, int Taille, string Pied, int PiedFaible, IReadOnlyList<(string Nom, int Valeur)> Attributs,
    int Plafond, double VitesseProgression, double AleaAnnuel, int Fragilite, int Professionnalisme, int Ambition)
{
    public string NomComplet => Prenom + " " + Nom;
}

/// <summary>Une saison passée d'un pays (M19) : champion, vainqueur de coupe, promus et relégués, par identifiant de club.</summary>
public sealed record SaisonPassee(
    int Saison, string Pays, string Champion, string VainqueurDeCoupe, IReadOnlyList<string> Promus, IReadOnlyList<string> Relegues);

/// <summary>
/// Ce que le générateur sait de plus que les fichiers, utile aux contrôles et aux signaux : jamais écrit, jamais montré.
/// Rangé dans le même ordre que les clubs et que les joueurs.
/// </summary>
public sealed record Coulisses(
    IReadOnlyList<double> LnRevenus,
    IReadOnlyList<IReadOnlyList<int>> DivisionsParSaison,
    IReadOnlyList<double> NiveauxActuels);

/// <summary>Un monde généré : sa graine, ses clubs, ses joueurs, son histoire.</summary>
public sealed record MondeGenere(
    long Graine, int VersionGenerateur, IReadOnlyList<Club> Clubs, IReadOnlyList<Joueur> Joueurs,
    IReadOnlyList<SaisonPassee> Histoire, Coulisses Coulisses);
