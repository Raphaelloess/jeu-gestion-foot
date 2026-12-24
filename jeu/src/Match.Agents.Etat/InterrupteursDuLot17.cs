namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Lot 17 « jeu large » (R218 ; specs/moteur-de-match/17-lot-jeu-large.md) : l'interrupteur de la passe qui étire. Faux dans le jeu : le moteur
/// redonne alors ses empreintes d'avant le lot, au bit près.
/// </summary>
public sealed record InterrupteursDuLot17(bool PasseQuiEtire = false)
{
    public static readonly InterrupteursDuLot17 Eteints = new();
}
