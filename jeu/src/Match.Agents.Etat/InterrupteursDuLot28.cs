namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Lot 28 « la pression de construction et l'ailier jusqu'à la ligne » (R233 et R234, 2026-12-26) : les deux interrupteurs du
/// lot, hors du fichier de réglages. Faux tous les deux dans le jeu : le moteur redonne alors ses empreintes d'avant le lot,
/// au bit près. Un interrupteur n'éteint que sa règle.
/// Les constats qui les font naître (jeu/LISEZMOI.md, « Le lot 28 », le diagnostic, graines 1 à 4 de la configuration de
/// référence « candidate-plus8 ») : quand une équipe construit dans sa moitié, l'adversaire le plus proche du receveur reste en
/// moyenne à 7 m à l'arrivée du ballon, et ne se met à moins de 3 m que 12 % du temps au milieu de terrain ; et 3 % seulement
/// des centres partent de moins de 10 m de la ligne de but (le joueur large attend à 28 m, puis lobe vers la surface).
/// Les deux règles sont lues par la Décision seule : R233 dans PresserSurLaPasse.cs (la condition « à temps » du défenseur qui ferme le
/// receveur pendant le vol), R234 dans LeLot28.cs (le choix du porteur).
/// </summary>
public sealed record InterrupteursDuLot28(bool PressionDeConstruction = false, bool AilierJusquALaLigne = false)
{
    public static readonly InterrupteursDuLot28 Eteints = new();

    /// <summary>Les deux réglages du lot demandés au fichier par la Décision, règles allumées ou non : R233 puis R234.</summary>
    public static readonly IReadOnlyList<string> ReglagesLusParLaDecision = new[] { "pression_construction.marge_temps", "debordement.zone" };
}
