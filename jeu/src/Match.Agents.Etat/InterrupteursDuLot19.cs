namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Lot 19 « garde serrée dans la surface » (R220, 2026-12-25) : l'interrupteur unique de la règle, hors du fichier de
/// réglages. Faux dans le jeu : le moteur redonne alors ses empreintes d'avant le lot, au bit près.
/// Le constat qui la fait naître (qualite/balayage/2026-12-23/carte-des-causes.md, « Défenseur le plus proche du receveur ») :
/// à l'arrivée d'une passe au sol dans la surface, le défenseur le plus proche du receveur est à 3,5 m en moyenne, et aucun
/// réglage du marquage existant ne le rapproche. Lue par la Décision seule (LaGardeSerree.cs).
/// </summary>
public sealed record InterrupteursDuLot19(bool GardeSerree = false)
{
    public static readonly InterrupteursDuLot19 Eteints = new();

    /// <summary>Les trois réglages nouveaux du lot (R220), demandés au fichier règle allumée ou non.</summary>
    public static readonly IReadOnlyList<string> ReglagesLus = new[] { "garde.distance", "garde.rayon_surface", "garde.portee_ballon" };
}
