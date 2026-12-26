namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Lot 32 « la retenue du défenseur proche » (R241, 2026-12-26) : l'interrupteur du lot, hors du fichier de réglages. Faux dans le
/// jeu : le moteur redonne alors ses empreintes d'avant le lot, au bit près.
/// Le constat qui la fait naître (jeu/LISEZMOI.md, « Le lot 32 », diagnostic des graines 1 à 4, configuration plus11) : 8,9 fautes
/// par équipe et par match (réel : 11 à 13), dont 6,5 sur un tacle en retard, 1,3 sur un tacle, 0,9 dans un duel aérien et 0,3 sur
/// un dribble ; aucune faute de contact sans tacle (retenir, charger, pousser) alors que le porteur a un adversaire à portée de bras
/// pendant un quart de ses pas. R241 est lue par la Physique seule (LaRetenue.cs).
/// </summary>
public sealed record InterrupteursDuLot32(bool Retenue = false)
{
    public static readonly InterrupteursDuLot32 Eteints = new();

    /// <summary>Les quatre réglages de R241, demandés au fichier par la Physique, règle allumée ou non.</summary>
    public static readonly IReadOnlyList<string> ReglagesLusParLaPhysique = new[] { "retenue.portee", "retenue.taux", "retenue.facteur_dos", "retenue.vitesse_lancee" };
}
