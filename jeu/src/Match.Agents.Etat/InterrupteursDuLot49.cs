namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Lot 49 « la relance ne s'éternise pas » (R270, 2026-12-28) : l'interrupteur du lot, hors du fichier de réglages. Faux dans le jeu : le moteur redonne alors ses empreintes d'avant le lot, au bit près.
/// Le constat qui le fait naître (jeu/LISEZMOI.md, « Le lot 49 », graines 1 à 4, configuration d'ensemble + R246 + R252 + R258 + R260 + R261, contre Wyscout ouvert 2017-18, 1 826 matchs ; sorties
/// qualite/balayage/2026-12-23/lot-49-*.txt) : le moteur joue 44,38 passes par équipe et par match depuis son tiers défensif (réel 122,56) ; dans ce tiers le porteur conduit dans 83 % de ses décisions et
/// la conduite a la note la plus haute dans 90,2 % des décisions où une passe ouverte existe ; l'intervalle entre deux passes d'une équipe dont la première arrive dans ce tiers dépasse 6 s dans 28,3 % des cas
/// (réel 7,6 %), son 90e centile est de 10,0 s (réel 5,5 s) ; dans les deux autres tiers le moteur n'a pas ce défaut (plus de 6 s : 5,5 % et 1,0 % contre 5,6 % et 7,6 %).
/// R270 (<see cref="LaRelanceNeSEternisePas"/>) : le porteur qui garde le ballon dans son tiers défensif plus longtemps que 90 % des joueurs réels joue la passe sûre et franche qu'il a sous les yeux.
/// Lue par la Décision seule (LeLot49.cs).
/// </summary>
public sealed record InterrupteursDuLot49(bool LaRelanceNeSEternisePas = false)
{
    public static readonly InterrupteursDuLot49 Eteints = new();

    /// <summary>Les réglages du lot demandés au fichier par la Décision, règle allumée ou non.</summary>
    public static readonly IReadOnlyList<string> ReglagesLusParLaDecision = new[]
    {
        "relance.duree_max", "relance.receveur_franc",
    };
}
