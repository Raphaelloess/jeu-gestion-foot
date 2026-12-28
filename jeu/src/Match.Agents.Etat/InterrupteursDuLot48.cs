namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Lot 48 « les entrées dans la zone de moins de 25 m » (R268 et R269, 2026-12-28) : les interrupteurs du lot, hors du fichier de réglages. Faux dans le jeu : le moteur redonne alors ses
/// empreintes d'avant le lot, au bit près. Un interrupteur n'éteint que sa règle.
/// Le constat qui les fait naître (jeu/LISEZMOI.md, « Le lot 48 », graines 1 à 4, configuration d'ensemble + R246 + R252 + R258 + R260 + R261, contre Wyscout ouvert 2017-18) : le moteur entre
/// dans la zone 44,25 fois par équipe et par match pour 22,28 dans le réel ; il envoie 31,25 centres par équipe et par match dont la moitié part de plus de 26,5 m de la ligne de but (réel :
/// 16,06 centres, médiane 11,5 m, 90 % à moins de 27,3 m) ; ses passes au sol et lobées qui entrent dans la zone vers un receveur à 2 m ou moins d'un adversaire sont 4,00 par équipe et par match,
/// reçues 75,0 % du temps contre 67,2 % pour l'ensemble des passes d'entrée (la mesure ne montre pas qu'elles réussissent moins : R269 vient du comportement attendu).
/// R268 (<see cref="LeCentreDePres"/>) : le centre (et la passe vers la surface de l'ailier) ne part pas de plus loin de la ligne de but que n'en part 90 % des centres réels.
/// R269 (<see cref="PasDEntreeSurUnReceveurMarque"/>) : pas de passe qui entre dans la zone vers un receveur collé à son adversaire.
/// Lues par la Décision seule (LeLot48.cs).
/// </summary>
public sealed record InterrupteursDuLot48(bool LeCentreDePres = false, bool PasDEntreeSurUnReceveurMarque = false)
{
    public static readonly InterrupteursDuLot48 Eteints = new();

    /// <summary>Les réglages du lot demandés au fichier par la Décision, règles allumées ou non.</summary>
    public static readonly IReadOnlyList<string> ReglagesLusParLaDecision = new[]
    {
        "centre_proche.distance_max", "entree_marquee.zone", "entree_marquee.rayon",
    };
}
