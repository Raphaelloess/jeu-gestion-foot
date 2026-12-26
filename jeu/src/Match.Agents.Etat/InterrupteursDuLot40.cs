namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Lot 40 « la passe risquée est rare, et le marqueur du receveur ne coupe pas la ligne » (R251 et R252, 2026-12-26) : les interrupteurs du lot, hors du
/// fichier de réglages. Faux dans le jeu : le moteur redonne alors ses empreintes d'avant le lot, au bit près. Un interrupteur n'éteint que sa règle.
/// R251 (<see cref="PasseRisqueeRare"/>) : une passe dont la ligne est coupée (ou sur le point de l'être), ou une passe lobée par-dessus un adversaire collé au
/// passeur, ne se tente que si le passeur est confiant (un tirage rare) ET que sa précision d'exécution est celle qu'il faut pour la faire passer.
/// R252 (<see cref="MarqueurDuReceveur"/>) : avec R249, un défenseur lancé qui vient sur le receveur (pas sur la ligne) ne ferme pas la ligne ; sans R249 elle ne
/// change rien (aucun défenseur n'est lu avec sa vitesse). Lues par la Décision seule (LeLot40.cs).
/// </summary>
public sealed record InterrupteursDuLot40(bool PasseRisqueeRare = false, bool MarqueurDuReceveur = false)
{
    public static readonly InterrupteursDuLot40 Eteints = new();

    /// <summary>Les réglages du lot demandés au fichier par la Décision, règles allumées ou non : R251 (R252 n'a pas de valeur à elle : elle lit « pression.rayon »).</summary>
    public static readonly IReadOnlyList<string> ReglagesLusParLaDecision = new[]
        { "risque.fermeture_min", "risque.confiance_base", "risque.confiance_passe", "risque.ecart_max" };
}
