namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Lot 61 « la temporisation du porteur » (R292 et R293, 2027-01-01) : les interrupteurs du lot, hors du fichier de réglages. Faux dans le jeu : le moteur redonne alors ses empreintes d'avant le lot, au bit près.
/// Un interrupteur n'éteint que sa règle.
/// Le constat qui les fait naître (jeu/LISEZMOI.md, « Le lot 61 » ; sorties qualite/balayage/2026-12-23/lot-61-*) : le jugement de Raphaël (27 et 29/12, 31/12) « les joueurs s'arrêtent toujours ou avancent très très
/// lentement avec le ballon ». Mesuré sur K15 (graines 1 à 4) : 11,7 % des décisions de jeu sont une temporisation ; 65,0 % d'entre elles ont l'adversaire de champ le plus proche à 2 m ou plus (rien à protéger), 64 %
/// sont gagnées par le gain de l'attente du démarquage (la meilleure passe dans une demi-seconde, R144) qui vaut 0,028 de plus que garder le ballon, quand l'avance de la temporisation sur la meilleure autre option est de 0,0025.
/// R292 (<see cref="LePorteurQueRienNePresseAvance"/>) : le porteur dont l'option retenue est la temporisation, sans adversaire de champ à moins de « protection.rayon » et sans coéquipier qui s'offre (un appel :
/// devant lui, libre, qui court vers l'avant), joue la conduite la mieux notée dont la réussite est d'au moins « passe_sure.pari ». R293 (<see cref="LAttenteSertAProteger"/>) : la note de la temporisation ne compte le
/// gain de l'attente du démarquage que si le porteur protège le ballon (un adversaire de champ à moins de « protection.rayon ») ou s'il a un appel à attendre ; sinon elle vaut garder le ballon sans plus. Lues par la
/// Décision seule (LeLot61.cs).
/// </summary>
public sealed record InterrupteursDuLot61(bool LePorteurQueRienNePresseAvance = false, bool LAttenteSertAProteger = false)
{
    public static readonly InterrupteursDuLot61 Eteints = new();

    /// <summary>Les réglages du lot demandés au fichier par la Décision, règles allumées ou non.</summary>
    public static readonly IReadOnlyList<string> ReglagesLusParLaDecision = new[] { "protection.rayon" };
}
