namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Lot 33 « le ballon contré garde sa vitesse et sa direction déviée » (R242, 2026-12-26) : l'interrupteur du lot, hors du fichier de
/// réglages. Faux dans le jeu : le moteur redonne alors ses empreintes d'avant le lot, au bit près.
/// Le constat qui la fait naître (jeu/LISEZMOI.md, « Le lot 33 », graines 1 à 4, configuration plus12) : un tir contré est posé à l'arrêt
/// à 3 m du contreur (R55 : vitesse après le contact 0,3 m/s pour 20,9 m/s avant, 0 corner sur 20 tirs contrés) et un centre
/// qu'un défenseur rate au contrôle repart à 0,30 de sa vitesse, jamais en arrière (R59) ; dans le réel, un ballon contré garde une grande part
/// de sa vitesse et change de direction. R242 est lue par la Physique seule (LeBallonContre.cs).
/// </summary>
public sealed record InterrupteursDuLot33(bool BallonContreDevie = false)
{
    public static readonly InterrupteursDuLot33 Eteints = new();

    /// <summary>Le réglage de R242, demandé au fichier par la Physique, règle allumée ou non.</summary>
    public static readonly IReadOnlyList<string> ReglagesLusParLaPhysique = new[] { "ballon_contre.restitution" };
}
