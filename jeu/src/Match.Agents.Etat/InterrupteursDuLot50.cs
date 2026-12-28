namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Lot 50 « le dribble s'engage » (R271, 2026-12-28) : l'interrupteur du lot, hors du fichier de réglages. Faux dans le jeu : le moteur redonne alors ses empreintes d'avant le lot, au bit près.
/// Le constat qui le fait naître (jeu/LISEZMOI.md, « Le lot 50 », graines 1 à 4 de la base ensemble + R246 + R252 + R258 + R260 + R261 ; sorties qualite/balayage/2026-12-23/lot-50-*.txt) :
/// un porteur qui avance a un adversaire à moins de 2 m dans 38,0 % de ses pas de possession (719,6 s par match), et ses défenseurs tentent déjà 15 tacles par équipe et par match (réel : 15 à 18) ;
/// ce qui manque est le dribble : le moteur en joue 4,4 par équipe et par match, tous dans le tiers offensif, contre 13,74 dans le réel (2,05, 5,14 et 6,55 par tiers) ; la note du dribble (réussite
/// estimée 0,46) reste sous celle d'une conduite (réussite 1,00).
/// R271 (<see cref="LeDribbleSEngage"/>) : le porteur qui avance avec un adversaire devant lui à portée dribblable tente le dribble, avec une part par décision qui dépend du tiers. Un seul tirage, au moment
/// de la décision, dans un flux à part (« dribble »), seulement quand la règle est allumée et la décision éligible. Lue par la Décision seule (LeLot50.cs).
/// </summary>
public sealed record InterrupteursDuLot50(bool LeDribbleSEngage = false)
{
    public static readonly InterrupteursDuLot50 Eteints = new();

    /// <summary>Les réglages du lot demandés au fichier par la Décision, règle allumée ou non.</summary>
    public static readonly IReadOnlyList<string> ReglagesLusParLaDecision = new[]
    {
        "dribble.engage_defensif", "dribble.engage_median", "dribble.engage_offensif",
    };
}
