namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Lot 62 « l'horizon du duel que le porteur prévoit » (R294 et R295, 2027-01-01) : les interrupteurs du lot, hors du fichier de réglages. Faux dans le jeu : le moteur redonne alors ses empreintes d'avant le lot, au bit près.
/// Un interrupteur n'éteint que sa règle. Aucune valeur de réglage nouvelle : R294 lit « decision.periode » (5 pas), R295 ne lit que la course du porteur.
/// Le constat qui les fait naître (jeu/LISEZMOI.md, « Le lot 62 » ; sorties qualite/balayage/2026-12-23/lot-62-*) : le jugement de Raphaël (27, 29, 31/12 et 1/1) « les joueurs s'arrêtent ou avancent très très lentement avec le
/// ballon ». Le duel que la Décision prévoit pour une conduite (LeDuelPrevu.cs) dure, sur K15, de 11 à 30 pas pour 91,9 % des options (de 1,1 à 3 s ; horizon moyen de 16,4 à 21,7 pas selon la vitesse du porteur) alors que le moteur redécide toutes les 5 pas ; 87,9 % des tacles
/// prévus tombent après le pas 5 ; et les conduites retenues ont un tacle prévu dans au plus 0,5 % des cas : une conduite n'est jouée que si le défenseur ne peut pas la toucher dans les trois secondes qui suivent.
/// R294 (<see cref="LeDuelNeJugeQueLEngagement"/>) : le tacle prévu d'une conduite ne compte que dans les « decision.periode » pas que le porteur a engagés (il redécide ensuite). R295 (<see cref="LeDuelJugeLaDureeJusquaD"/>) :
/// le tacle prévu ne compte que pendant le temps que le porteur met à atteindre son point visé D en courant sans freiner. Les deux ensemble : la plus petite des deux fenêtres. Lues par la Décision seule (LeLot62.cs).
/// </summary>
public sealed record InterrupteursDuLot62(bool LeDuelNeJugeQueLEngagement = false, bool LeDuelJugeLaDureeJusquaD = false)
{
    public static readonly InterrupteursDuLot62 Eteints = new();

    /// <summary>Vrai si une des deux règles est allumée.</summary>
    public bool UneRegleAllumee => LeDuelNeJugeQueLEngagement || LeDuelJugeLaDureeJusquaD;
}
