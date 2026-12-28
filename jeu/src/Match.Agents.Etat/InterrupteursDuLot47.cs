namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Lot 47 « la passe qui ne change rien devant le but » (R266 et R267, 2026-12-28) : les interrupteurs du lot, hors du fichier de réglages. Faux dans le jeu : le
/// moteur redonne alors ses empreintes d'avant le lot, au bit près. Un interrupteur n'éteint que sa règle.
/// Le constat qui les fait naître (jeu/LISEZMOI.md, « Le lot 47 », graines 1 à 4, configuration d'ensemble + R246 + R252 + R258 + R260 + R261, contre Wyscout ouvert) : à moins de 25 m
/// du but, les passes d'une zone à la zone sont 25,75 par équipe et par match pour 5,11 dans le réel, dont 7,4 de moins de 5 m (réel 0,83) ; sur 9,50 paires de passes dont la première va de la zone
/// à la zone, 2,38 sont des retours au passeur (25,0 % ; réel : 0,03 sur 0,68, soit 3,7 %).
/// R266 (<see cref="PasDeRetourSansAppel"/>) : le porteur ne rend pas la passe à celui qui vient de la lui donner tant que celui-là n'a pas bougé (un-deux, pas ping-pong).
/// R267 (<see cref="PasDePasseDeContact"/>) : la passe de moins de quelques mètres qui ne rapproche pas du but ne se joue pas devant le but.
/// Lues par la Décision seule (LeLot47.cs).
/// </summary>
public sealed record InterrupteursDuLot47(bool PasDeRetourSansAppel = false, bool PasDePasseDeContact = false)
{
    public static readonly InterrupteursDuLot47 Eteints = new();

    /// <summary>Les réglages du lot demandés au fichier par la Décision, règles allumées ou non.</summary>
    public static readonly IReadOnlyList<string> ReglagesLusParLaDecision = new[]
    {
        "passe_inutile.zone", "passe_inutile.retour_deplacement", "passe_inutile.retour_duree", "passe_inutile.contact_longueur", "passe_inutile.contact_gain",
    };
}
