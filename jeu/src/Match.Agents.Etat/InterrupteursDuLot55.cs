namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Lot 55 « le porteur garde son axe, le défenseur de devant sort » (R280 et R281, 2026-12-29) : les interrupteurs du lot, hors du fichier de réglages. Faux dans le jeu : le moteur redonne alors ses empreintes
/// d'avant le lot, au bit près. Un interrupteur n'éteint que sa règle.
/// Le constat qui les fait naître (jeu/LISEZMOI.md, « Le lot 55 », graines 1 à 4 de la configuration d'ensemble n°2, F ; sorties qualite/balayage/2026-12-23/lot-55-*) : le jugement de Raphaël (27 et 29/12)
/// « les joueurs s'arrêtent avec le ballon ou avancent très très lentement » et « le 9 bleu ne se fait jamais presser et remonte le terrain trop facilement ». Mesuré : le porteur qui court change d'option de
/// conduite (but, aile, gauche, droite) à 52,9 % de ses décisions consécutives ; l'option nouvelle ne vaut qu'un cheveu de plus que l'ancienne (88 % des changements sous 0,0115 de note, l'écart que le bruit de R48
/// d'un joueur moyen peut produire), la vitesse de la demi-seconde qui suit tombe de 5,20 à 4,55 m/s ; et l'adversaire de devant le plus proche du porteur qui avance ne s'approche pas dans 66,5 % des trames.
/// R280 (<see cref="LePorteurGardeSonAxe"/>) : le porteur qui court et vient de conduire garde l'option de sa conduite tant que la nouvelle ne la dépasse pas de plus que le bruit ne le permet.
/// R281 (<see cref="LeDefenseurDeDevantSort"/>) : le défenseur le plus proche devant le porteur qui avance, et un second, courent sur lui. Lues par la Décision seule (LeLot55.cs).
/// </summary>
public sealed record InterrupteursDuLot55(bool LePorteurGardeSonAxe = false, bool LeDefenseurDeDevantSort = false)
{
    public static readonly InterrupteursDuLot55 Eteints = new();

    /// <summary>Les réglages du lot demandés au fichier par la Décision, règles allumées ou non.</summary>
    public static readonly IReadOnlyList<string> ReglagesLusParLaDecision = new[] { "axe.ecart_net", "axe.vitesse_min", "presse.nombre", "presse.duree", "presse.rayon" };
}
