namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Lot 30 « la passe de retrait » (R237, 2026-12-26) : l'interrupteur du lot, hors du fichier de réglages. Faux dans le jeu : le
/// moteur redonne alors ses empreintes d'avant le lot, au bit près. Un interrupteur n'éteint que sa règle.
/// Le constat qui la fait naître (jeu/LISEZMOI.md, « Le lot 30 », graines 1 à 8 de la configuration « candidate-plus10 », sens
/// d'attaque lu dans les lignes « debut_de_periode ») : le moteur joue 3,2 % de ses passes vers l'arrière (gain inférieur à −10 m),
/// le réel 12,8 % (Wyscout, 96,0 % précises) ; dans 32 % des décisions où le porteur n'a qu'un pari à jouer, une passe de retrait
/// de réussite attendue d'au moins 0,70 existait, et il ne la retient pas.
/// La règle est lue par la Décision seule (LeLot30.cs), dans le choix du porteur.
/// </summary>
public sealed record InterrupteursDuLot30(bool PasseDeRetrait = false)
{
    public static readonly InterrupteursDuLot30 Eteints = new();

    /// <summary>Le réglage du lot demandé au fichier par la Décision, règle allumée ou non : R237.</summary>
    public static readonly IReadOnlyList<string> ReglagesLusParLaDecision = new[] { "retrait.recul_min" };
}
