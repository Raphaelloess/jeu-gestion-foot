namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Lot 31 « le coût d'une perte et le retrait hors du tiers offensif » (R238 et R240, 2026-12-26) : les interrupteurs du lot, hors du
/// fichier de réglages. Faux dans le jeu : le moteur redonne alors ses empreintes d'avant le lot, au bit près. Un interrupteur n'éteint
/// que sa règle.
/// R238 (<see cref="CoutDUnePerte"/>) : le constat (jeu/LISEZMOI.md, « Le lot 31 », notes du porteur de la graine 3, plus10) : le coût d'une
/// perte (Qadv) porte le plancher de la carte de fond (« valeur.plancher », 0,005) partout ; dans le dernier cinquième du terrain, il vaut
/// 0,0058 dont 0,005 de plancher, le rapport gain / coût y est de 7,6 pour 75,8 dans le réel (Wyscout : 0,04 % de buts adverses dans les 15 s
/// après une passe perdue, 3,03 % de buts pour une passe réussie).
/// R240 (<see cref="RetraitHorsTiersOffensif"/>) : la passe de retrait de R237, mais pas dans le tiers offensif (le réel y joue 20,5 % de
/// passes vers l'avant ; le moteur 15,3 % avant R237, 12,4 % après).
/// Les deux règles sont lues par la Décision seule (LeLot31.cs, ValeurDuJeu.cs, LeLot30.cs).
/// </summary>
public sealed record InterrupteursDuLot31(bool CoutDUnePerte = false, bool RetraitHorsTiersOffensif = false)
{
    public static readonly InterrupteursDuLot31 Eteints = new();

    /// <summary>Le réglage du lot demandé au fichier par la Décision, règles allumées ou non : R240.</summary>
    public static readonly IReadOnlyList<string> ReglagesLusParLaDecision = new[] { "retrait.tiers_offensif_depuis" };
}
