namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Lot 44 « le contre-pressing, le porteur entouré, le porteur libre » (R258, R259 et R260, 2026-12-27) : les interrupteurs du lot, hors du fichier de réglages.
/// Faux dans le jeu : le moteur redonne alors ses empreintes d'avant le lot, au bit près. Un interrupteur n'éteint que sa règle.
/// R258 (<see cref="ContrePressing"/>) : dans les secondes qui suivent la perte du ballon en jeu, les joueurs de champ (hors ligne défensive) les plus proches du ballon
/// vont le presser. R259 (<see cref="FermeLaCourse"/>) : le porteur qui avance depuis un moment avec un adversaire collé à lui voit un défenseur de devant le cadrer.
/// R260 (<see cref="PorteurLibreAvance"/>) : le porteur sans adversaire proche qui allait attendre conduit à la place. Lues par la Décision seule (LeLot44.cs).
/// </summary>
public sealed record InterrupteursDuLot44(bool ContrePressing = false, bool FermeLaCourse = false, bool PorteurLibreAvance = false)
{
    public static readonly InterrupteursDuLot44 Eteints = new();

    /// <summary>Les réglages du lot demandés au fichier par la Décision, règles allumées ou non.</summary>
    public static readonly IReadOnlyList<string> ReglagesLusParLaDecision = new[]
    {
        "contre.duree", "contre.nombre", "contre.rayon", "course.duree", "course.escorte", "course.rayon", "avance.distance_libre",
    };
}
