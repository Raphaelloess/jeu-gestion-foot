namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Lot 43 « le bloc se replie dans sa surface » (R256 et R257, 2026-12-27) : les interrupteurs du lot, hors du fichier de réglages.
/// Faux dans le jeu : le moteur redonne alors ses empreintes d'avant le lot, au bit près. Un interrupteur n'éteint que sa règle.
/// R256 (<see cref="RepliDeLaLigne"/>) : quand un adversaire tient le ballon sur l'aile du dernier tiers (de quoi centrer), la ligne défensive se replie à
/// « repli.profondeur » mètres de sa ligne de but au plus, dans la surface. R257 (<see cref="LesMilieuxSuivent"/>, avec R256 : seule elle ne fait rien) : les milieux
/// qui tiennent leur place de photo descendent du même nombre de mètres que la ligne, pour que le bloc reste d'un seul tenant. Lues par la Décision seule (LeLot43.cs).
/// </summary>
public sealed record InterrupteursDuLot43(bool RepliDeLaLigne = false, bool LesMilieuxSuivent = false)
{
    public static readonly InterrupteursDuLot43 Eteints = new();

    /// <summary>Le réglage du lot demandé au fichier par la Décision, règles allumées ou non : « repli.profondeur ».</summary>
    public static readonly IReadOnlyList<string> ReglagesLusParLaDecision = new[] { "repli.profondeur" };
}
