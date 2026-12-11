using Jeu.Match.Contrat;

namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Le seul passage du moteur à agents vers ses valeurs de réglage. Chaque valeur lue passe par
/// <see cref="ReglagesDuMoteur.Demander"/> (une clé absente arrête le match, en français) ; ce lecteur
/// note ce qui a été demandé, pour écrire dans l'en-tête « reglages_moteur_non_lus » : les clés du
/// fichier qu'aucun mécanisme n'a demandées.
///
/// Toute valeur se demande à la mise en place, avant l'en-tête : sinon l'en-tête mentirait. Après
/// <see cref="Fermer"/>, une demande est un défaut du moteur et s'arrête.
/// </summary>
public sealed class LecteurDeReglages
{
    private readonly ReglagesDuMoteur _reglages;
    private readonly SortedSet<string> _demandes = new(StringComparer.Ordinal);
    private bool _ferme;

    public LecteurDeReglages(ReglagesDuMoteur reglages) { _reglages = reglages; }

    public double Demander(string nom)
    {
        if (_ferme)
            throw new InvalidOperationException(
                $"Le moteur demande le réglage « {nom} » après avoir écrit l'en-tête : la liste « reglages_moteur_non_lus » serait fausse. Toute valeur se demande à la mise en place.");
        double v = _reglages.Demander(nom);
        _demandes.Add(nom);
        return v;
    }

    /// <summary>
    /// L'erreur d'une valeur de réglage avec laquelle une règle ne peut pas calculer : elle arrête le match
    /// avant de jouer, en français, en nommant la clé et le fichier (tâche 1.4c1 : la Décision, qui ne
    /// connaît pas le contrat du match, passe par ici).
    /// </summary>
    public static Exception MauvaisReglage(string nom, string attendu) =>
        new ErreurDEntree($"Le réglage « {nom} » du moteur agents a une valeur avec laquelle la décision des joueurs ne peut pas calculer. " +
            $"Attendu : {attendu}. Corrige la valeur dans donnees/reglages/agents.json, puis relance.");

    /// <summary>Clôt les demandes et rend les clés jamais demandées, triées (ordre des caractères), sans doublon.</summary>
    public IReadOnlyList<string> Fermer()
    {
        _ferme = true;
        // « ParNom » est rangé par nom, dans l'ordre des caractères : la liste sort donc déjà triée.
        return _reglages.ParNom.Select(p => p.Key).Where(k => !_demandes.Contains(k)).ToArray();
    }
}
