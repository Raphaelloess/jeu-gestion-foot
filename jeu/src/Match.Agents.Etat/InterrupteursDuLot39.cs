namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Lot 39 « le passeur lit ce qui ferme sa ligne » (R249 et R250, 2026-12-26) : les interrupteurs du lot, hors du fichier de réglages. Faux dans
/// le jeu : le moteur redonne alors ses empreintes d'avant le lot, au bit près. Un interrupteur n'éteint que sa règle.
/// Le constat (jeu/LISEZMOI.md, « Le lot 39 », graines 1 à 4 de la référence plus17 = plus15 + R246 + R247) : l'estimation de réussite d'une passe
/// au sol suppose chaque défenseur arrêté puis parti après sa réaction (« départ arrêté », LaLigneDePasse) alors que le défenseur court déjà ;
/// et l'estimation d'une passe lobée ne regarde que l'adversaire le plus proche du point d'arrivée : un défenseur planté sur la ligne, tout près
/// du passeur, ne la gêne pas (la mesure : 25 % de passes lobées reçues avec un tel défenseur, 63 % sans, pour 49 % et 54 % d'estimation).
/// R249 (<see cref="ElanDuDefenseur"/>) : la ligne de passe au sol est lue avec la vitesse du défenseur.
/// R250 (<see cref="EcranSurLaLobee"/>) : la passe lobée a une réussite estimée plus basse quand un défenseur est planté sur sa ligne tout près du passeur.
/// Lues par la Décision seule (LeLot39.cs).
/// </summary>
public sealed record InterrupteursDuLot39(bool ElanDuDefenseur = false, bool EcranSurLaLobee = false)
{
    public static readonly InterrupteursDuLot39 Eteints = new();

    /// <summary>Les réglages du lot demandés au fichier par la Décision, règles allumées ou non : R250 (R249 n'a pas de valeur à elle).</summary>
    public static readonly IReadOnlyList<string> ReglagesLusParLaDecision = new[] { "lobee.ecran_distance", "lobee.ecran_largeur", "lobee.perte_ecran" };
}
