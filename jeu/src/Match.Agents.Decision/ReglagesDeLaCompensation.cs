using Jeu.Match.Agents.Etat;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// La valeur de réglage de « compenser un partenaire dépassé » (R106, 2026-12-15). Elle n'est pas écrite dans le code :
/// elle vient de donnees/reglages/agents.json et se demande ici, avant l'en-tête. SANS SOURCE (point 72 de la
/// spécification) : une valeur de départ, à régler à l'étape 2.6, jamais avant, et jamais sur un nombre de tacles ou de buts.
/// R107 ne lit aucune valeur : elle compare deux positions au ballon.
/// </summary>
public sealed class ReglagesDeLaCompensation
{
    /// <summary>Le seul nom lu, celui du tableau des valeurs de la spécification.</summary>
    public static readonly IReadOnlyList<string> Lus = new[] { "compensation.marge" };

    /// <summary>R106 : de combien un joueur doit être plus haut que le porteur (u réel, borne exclue) pour être « dépassé ».</summary>
    public double Marge { get; }

    public ReglagesDeLaCompensation(LecteurDeReglages r)
    {
        Marge = r.Demander("compensation.marge");
        // Cas limite 1 de R106 : une valeur négative est refusée au chargement des réglages.
        if (!(Marge >= 0.0))
            throw LecteurDeReglages.MauvaisReglage("compensation.marge", "une distance en mètres, positive ou nulle (0 : dépassé dès qu'il est plus haut que le porteur)");
    }
}
