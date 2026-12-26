namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Lot 34 « les têtes de dégagement » (R243, 2026-12-26) : l'interrupteur du lot, hors du fichier de réglages. Faux dans le jeu : le moteur
/// redonne alors ses empreintes d'avant le lot, au bit près.
/// Le constat qui la fait naître (jeu/LISEZMOI.md, « Le lot 34 », graines 1 à 4, configuration plus13) : les 61 têtes de dégagement partent
/// TOUTES à 8,0 m/s (écart-type 0,0) pour une arrivée de 0 à 15 m/s, retombent à une distance fixée (17 m en moyenne) et ne sortent du terrain
/// que 2 fois sur 61 ; dans le réel, un défenseur qui dégage de la tête envoie le ballon haut, long et large, à une vitesse qui dépend de
/// l'élan et de la vitesse d'arrivée du ballon, souvent en touche ou derrière la ligne de fond. R243 est lue par la Physique seule (LesTetesDeDegagement.cs).
/// </summary>
public sealed record InterrupteursDuLot34(bool TetesDeDegagement = false)
{
    public static readonly InterrupteursDuLot34 Eteints = new();

    /// <summary>Les réglages de R243, demandés au fichier par la Physique, règle allumée ou non.</summary>
    public static readonly IReadOnlyList<string> ReglagesLusParLaPhysique = new[]
    {
        "tetes.vitesse_min", "tetes.part_arrivee", "tetes.part_elan", "tetes.vitesse_max", "tetes.vitesse_verticale", "tetes.erreur_angle",
    };
}
