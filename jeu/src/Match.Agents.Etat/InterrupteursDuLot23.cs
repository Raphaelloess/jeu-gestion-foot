namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Lot 23 « les sorties de la défense » (R224, 2026-12-25) : l'interrupteur unique de la règle, hors du fichier de
/// réglages. Faux dans le jeu : le moteur redonne alors ses empreintes d'avant le lot, au bit près.
/// Le constat qui la fait naître (jeu/LISEZMOI.md, « Le lot 22 », défaut 1, et « Le lot 23 », le diagnostic) : la défense
/// renvoie tout dans le terrain. Sur quatre matchs, 79 dégagements de la tête : aucun derrière la ligne de but ; 19 arrêts
/// du gardien : 2 captés, 17 repoussés ; 0,25 corner par équipe et par match (réel : 4,7 à 5,4). Lue par la Physique seule
/// (LesSortiesDeLaDefense.cs) : c'est elle qui joue la tête (R111) et l'arrêt (R204).
/// </summary>
public sealed record InterrupteursDuLot23(bool SortiesDeLaDefense = false)
{
    public static readonly InterrupteursDuLot23 Eteints = new();

    /// <summary>Les trois réglages nouveaux du lot (R224), demandés au fichier règle allumée ou non.</summary>
    public static readonly IReadOnlyList<string> ReglagesLus = new[] { "sorties.tete_erreur_angle", "sorties.vitesse_captee", "sorties.vitesse_repoussee" };
}
