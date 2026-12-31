namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Lot 57 « la pression sur le porteur » (R284 et R285, 2026-12-31) : les interrupteurs du lot, hors du fichier de réglages. Faux dans le jeu : le moteur redonne alors ses empreintes d'avant le lot, au bit près.
/// Un interrupteur n'éteint que sa règle. Le constat qui les fait naître (jeu/LISEZMOI.md, « Le lot 57 », journaux de la configuration G, graines 1 à 4 ; sorties qualite/balayage/2026-12-23/lot-57-*) : le jugement de
/// Raphaël (27/12) « le 9 bleu ne se fait jamais presser et remonte le terrain trop facilement malgré 3 adversaires autour ». Mesuré : les adversaires de devant sont dépassés sans le moindre duel dans la quasi-totalité
/// des cas, la moitié d'entre eux à 1,5 m ou moins du porteur.
/// R284 (<see cref="LeDefenseurDeDevantEngage"/>) : le défenseur qui tacle (le désigné, R75, ou le second, R263) et qui a le porteur qui avance DEVANT lui n'attend pas la chance de R228 : il engage dès la chance de
/// « engage.seuil ». R285 (<see cref="LeDefenseurCadreSurLaTrajectoire"/>) : le désigné qui cadre le porteur qui avance se place sur sa trajectoire, pas sur la ligne qui va au centre de son but. Lues par la Décision seule (LeLot57.cs).
/// </summary>
public sealed record InterrupteursDuLot57(bool LeDefenseurDeDevantEngage = false, bool LeDefenseurCadreSurLaTrajectoire = false)
{
    public static readonly InterrupteursDuLot57 Eteints = new();

    /// <summary>Les réglages du lot demandés au fichier par la Décision, règles allumées ou non.</summary>
    public static readonly IReadOnlyList<string> ReglagesLusParLaDecision = new[] { "engage.seuil", "trajectoire.angle_max" };
}
