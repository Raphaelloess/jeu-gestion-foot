namespace Jeu.Match.Contrat;

/// <summary>
/// La porte unique d'un moteur de match : jouer(entrée du match) → journal du match.
/// Le moteur factice, le moteur à agents et le moteur par zones la respectent tous les trois.
/// Un moteur ne lit aucun fichier, ne regarde pas l'heure et n'affiche rien.
/// </summary>
public interface IMoteurDeMatch
{
    /// <summary>« factice », « agents » ou « zones » : le nom écrit dans l'en-tête du journal.</summary>
    string Nom { get; }

    int Version { get; }

    /// <summary>Les noms des valeurs que ce moteur demande à son fichier de réglages (lecture stricte).</summary>
    IReadOnlyList<string> ReglagesDemandes { get; }

    /// <summary>Les réglages tactiques que ce moteur lit vraiment.</summary>
    IReadOnlyList<string> ReglagesTactiquesLus { get; }

    /// <summary>Les réglages tactiques qu'il connaît mais ne lit pas encore : ils sont signalés dans l'en-tête, jamais ignorés en silence.</summary>
    IReadOnlyList<string> ReglagesTactiquesConnusNonLus { get; }

    /// <summary>
    /// Joue le match et émet les lignes du journal dans l'ordre : l'en-tête d'abord, puis les trames
    /// et les événements. La ligne de fin est ajoutée par le contrat (<see cref="JournalDuMatch"/>).
    /// Les lignes sont produites au fur et à mesure : un match complet ne tient pas à garder en mémoire.
    /// </summary>
    IEnumerable<LigneDuJournal> Jouer(EntreeDuMatch entree);

    /// <summary>
    /// L'étape du plan du moteur que ce moteur déclare avoir atteinte (1, 2, …), ou rien s'il n'en déclare pas (le moteur
    /// factice). Elle ne vient pas du journal : elle ne change pas une empreinte. Le lot s'en sert pour savoir quels tests
    /// comptent déjà (colonne « etape » du tableau des seuils). Un moteur qui ne la déclare pas voit tous ses tests compter.
    /// </summary>
    int? EtapeDuMoteur => null;
}
