namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Lot 22 « les centres de l'ailier » (R223, 2026-12-25) : l'interrupteur unique de la règle, hors du fichier de réglages.
/// Faux dans le jeu : le moteur redonne alors ses empreintes d'avant le lot, au bit près. Lue par la Décision seule
/// (LesCentresDeLAilier.cs) ; la Physique ne lit que les paramètres du geste CENTRER que la règle écrit.
/// </summary>
public sealed record InterrupteursDuLot22(bool CentresDeLAilier = false)
{
    public static readonly InterrupteursDuLot22 Eteints = new();
}
