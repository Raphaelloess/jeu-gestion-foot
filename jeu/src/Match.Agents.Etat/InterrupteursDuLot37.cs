namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Lot 37 « le tir de loin est un repli » (R247, 2026-12-26) : l'interrupteur du lot, hors du fichier de réglages. Faux dans le jeu : le moteur
/// redonne alors ses empreintes d'avant le lot, au bit près. Un interrupteur n'éteint que sa règle.
/// Le constat (jeu/LISEZMOI.md, « Le lot 37 », graines 1 à 4 de la référence plus16 + R246) : R230 (les tirs de loin du porteur libre) fournit à elle
/// seule 6,3 des 8,8 tirs de 25 m et plus par équipe et par match (sans R230 : 2,5 ; réel 2,8), et dans 34 cas sur 57 aucun adversaire de champ
/// n'est dans la surface au moment de ces tirs. Or la source de R230 (fiche recherche/tactique/06) dit que le tir de loin est un choix de repli
/// « quand l'espace devant le tireur est libre ET que la surface est encombrée » : R230 n'a codé que le premier terme.
/// R247 (<see cref="TirDeLoinSurfaceEncombree"/>) : le tir de loin de R230 n'est tenté que si la surface adverse compte au moins
/// « tir_loin.defenseurs_surface_min » adversaires de champ. Lue par la Décision seule (LeLot37.cs).
/// </summary>
public sealed record InterrupteursDuLot37(bool TirDeLoinSurfaceEncombree = false)
{
    public static readonly InterrupteursDuLot37 Eteints = new();

    /// <summary>Les réglages du lot demandés au fichier par la Décision, règle allumée ou non : R247.</summary>
    public static readonly IReadOnlyList<string> ReglagesLusParLaDecision = new[] { "tir_loin.defenseurs_surface_min" };
}
