namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Lot 20 « disputer la réception dans la surface » (R221, 2026-12-25) : l'interrupteur unique de la règle, hors du fichier
/// de réglages. Faux dans le jeu : le moteur redonne alors ses empreintes d'avant le lot, au bit près.
/// Le constat qui la fait naître (jeu/LISEZMOI.md, « Le lot 19 », constat (b)) : avec la garde serrée (R220), une passe au
/// sol qui entre dans la surface est encore reçue 78 fois sur 100 (réel : 56 environ), même avec un défenseur à 1,7 m ou
/// 2,7 m du receveur, parce que personne ne dispute la réception. Lue par la Physique seule
/// (LaReceptionDisputeeDansLaSurface.cs) : c'est elle qui envoie les joueurs au ballon (R57) et qui joue le contrôle (R59).
/// </summary>
public sealed record InterrupteursDuLot20(bool ReceptionDisputeeSurface = false)
{
    public static readonly InterrupteursDuLot20 Eteints = new();

    /// <summary>Les trois réglages nouveaux du lot (R221), demandés au fichier règle allumée ou non.</summary>
    public static readonly IReadOnlyList<string> ReglagesLus = new[] { "reception_surface.portee", "reception_surface.distance_defenseur", "reception_surface.part_duel" };
}
