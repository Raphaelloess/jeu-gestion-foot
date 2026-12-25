namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Lot 21 « le jeu sur les ailes » (R222, 2026-12-25) : l'interrupteur unique de la règle, hors du fichier de réglages.
/// Faux dans le jeu : le moteur redonne alors ses empreintes d'avant le lot, au bit près.
/// Le constat qui la fait naître (mesure du 2026-12-25, graine 1, configuration « candidate-plus ») : le porteur ne joue
/// presque jamais vers le partenaire libre dans un couloir (7 passes choisies sur 4 466 occasions), parce qu'une fois sur
/// deux il ne le voit pas (R33 ne lui montre que ses six partenaires les plus proches) et que, quand il le voit, cette
/// passe longue vaut moins que garder le ballon. Lue par la Décision seule (LeJeuSurLesAiles.cs).
/// </summary>
public sealed record InterrupteursDuLot21(bool JeuSurLesAiles = false)
{
    public static readonly InterrupteursDuLot21 Eteints = new();

    /// <summary>Les trois réglages nouveaux du lot (R222), demandés au fichier règle allumée ou non.</summary>
    public static readonly IReadOnlyList<string> ReglagesLus = new[] { "ailes.liberte_min", "ailes.bloc_plein", "ailes.preference" };
}
