namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Lot 41 « le centre s'estime comme un centre, le défenseur pressé joue court » (R253 et R254, 2026-12-27) : les interrupteurs du lot, hors du fichier de réglages.
/// Faux dans le jeu : le moteur redonne alors ses empreintes d'avant le lot, au bit près. Un interrupteur n'éteint que sa règle.
/// R253 (<see cref="CentreEstimeCommeUnCentre"/>) : avec R223, la passe du joueur de côté qui sera jouée comme un centre n'est jamais estimée au-dessus de la réussite des centres réels
/// de sa hauteur (sans R223 elle ne change rien).
/// R254 (<see cref="RelanceDuDefenseur"/>) : dans son tiers défensif, le porteur sous pression dont R49 retient une conduite ou l'attente joue la passe courte,
/// latérale ou en retrait, si elle est sûre. Lues par la Décision seule (LeLot41.cs).
/// </summary>
public sealed record InterrupteursDuLot41(bool CentreEstimeCommeUnCentre = false, bool RelanceDuDefenseur = false)
{
    public static readonly InterrupteursDuLot41 Eteints = new();

    /// <summary>Les réglages du lot demandés au fichier par la Décision, règles allumées ou non : R254 (« relance.tiers_jusqu_a ») et R253 (deux valeurs « centre.reussite_* »).</summary>
    public static readonly IReadOnlyList<string> ReglagesLusParLaDecision = new[] { "relance.tiers_jusqu_a", "centre.reussite_haut", "centre.reussite_sol" };
}
