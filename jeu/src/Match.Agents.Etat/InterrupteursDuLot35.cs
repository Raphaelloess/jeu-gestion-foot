namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Lot 35 « l'occasion devant le but » (R244 et R245, 2026-12-26) : les interrupteurs du lot, hors du fichier de réglages. Faux dans le jeu :
/// le moteur redonne alors ses empreintes d'avant le lot, au bit près. Un interrupteur n'éteint que sa règle.
/// Le constat (jeu/LISEZMOI.md, « Le lot 35 », notes du porteur des graines 1 à 4, configuration plus14) : dans le tiers offensif, 722 des
/// 2 652 décisions du jeu sont une temporisation, et 664 d'entre elles (92 %) sont notées par l'attente de R144 (N*, la meilleure passe dans
/// une demi-seconde) ; N* dépasse de 24 % la meilleure passe notée une demi-seconde plus tard (65 % des cas), et 37 de ces temporisations ont
/// sous les yeux une passe sûre devant un partenaire libre, 17 un tir à 18 m ou moins dont la chance brute atteint les buts par tir de la zone 11 à 18 m (0,113).
/// R244 (<see cref="PasseDevantSansAttendre"/>) : le porteur du tiers offensif dont R49 retient la temporisation joue la passe sûre devant, au lieu d'attendre.
/// R245 (<see cref="TirDevantSansAttendre"/>) : le même, quand c'est un tir à 18 m ou moins dont la chance brute atteint les buts par tir de la zone 11 à 18 m.
/// Les deux règles sont lues par la Décision seule (LeLot35.cs, NotesDuPorteur.cs).
/// </summary>
public sealed record InterrupteursDuLot35(bool PasseDevantSansAttendre = false, bool TirDevantSansAttendre = false)
{
    public static readonly InterrupteursDuLot35 Eteints = new();

    /// <summary>Les réglages du lot demandés au fichier par la Décision, règles allumées ou non : R244 et R245.</summary>
    public static readonly IReadOnlyList<string> ReglagesLusParLaDecision = new[]
    {
        "occasion.gain_min", "occasion.demarque_min", "occasion.tir_distance_max", "occasion.tir_chance_min",
    };
}
