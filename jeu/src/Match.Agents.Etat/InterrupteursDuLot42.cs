namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Lot 42 « les attaquants partent avant le centre » (R255, 2026-12-27) : l'interrupteur du lot, hors du fichier de réglages.
/// Faux dans le jeu : le moteur redonne alors ses empreintes d'avant le lot, au bit près. Un interrupteur n'éteint que sa règle.
/// R255 (<see cref="AppelsAnticipes"/>) : avec R179, les trois appels dans la surface partent quand le joueur large tient le ballon
/// « appel.avance_m » mètres avant le dernier tiers, pas seulement une fois dedans. Lue par la Décision seule (LeLot42.cs).
/// </summary>
public sealed record InterrupteursDuLot42(bool AppelsAnticipes = false)
{
    public static readonly InterrupteursDuLot42 Eteints = new();

    /// <summary>Le réglage du lot demandé au fichier par la Décision, règle allumée ou non : « appel.avance_m ».</summary>
    public static readonly IReadOnlyList<string> ReglagesLusParLaDecision = new[] { "appel.avance_m" };
}
