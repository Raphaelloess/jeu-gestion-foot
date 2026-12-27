namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Lot 45 « le dégagement en dernier recours, le dégagement vers la touche, le deuxième défenseur qui tacle » (R261, R262 et R263, 2026-12-27) : les interrupteurs du lot, hors du fichier de réglages.
/// Faux dans le jeu : le moteur redonne alors ses empreintes d'avant le lot, au bit près. Un interrupteur n'éteint que sa règle.
/// R261 (<see cref="DegagementEnDernierRecours"/>) : le porteur qui allait dégager joue la passe à un coéquipier libre et sûr quand il y en a un.
/// R262 (<see cref="DegagementVersLaTouche"/>) : le dégagement choisi part vers la touche, du côté opposé à l'adversaire le plus proche, au lieu de partir droit vers le but adverse.
/// R263 (<see cref="DeuxiemeDefenseurTacle"/>) : le tacle n'est plus réservé au défenseur désigné : un autre défenseur à portée qui estime gagner le ballon tacle quand le désigné ne tacle pas.
/// Lues par la Décision seule (LeLot45.cs).
/// </summary>
public sealed record InterrupteursDuLot45(bool DegagementEnDernierRecours = false, bool DegagementVersLaTouche = false, bool DeuxiemeDefenseurTacle = false)
{
    public static readonly InterrupteursDuLot45 Eteints = new();

    /// <summary>Les réglages du lot demandés au fichier par la Décision, règles allumées ou non.</summary>
    public static readonly IReadOnlyList<string> ReglagesLusParLaDecision = new[]
    {
        "degagement.libre_distance", "degagement.angle_touche",
    };
}
