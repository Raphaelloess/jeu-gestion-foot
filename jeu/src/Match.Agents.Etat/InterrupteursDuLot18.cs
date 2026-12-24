namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Lot 18 « valeur du centre » (R219 ; specs/moteur-de-match/18-lot-valeur-du-centre.md) : l'interrupteur unique des deux
/// parties de la règle (A, la réussite du centre lue sur ce que fera le ballon ; B, la valeur lue sur ce que fera celui qui
/// le reçoit). Faux dans le jeu : le moteur redonne alors ses empreintes d'avant le lot, au bit près.
/// Sans effet sans R141, R177 et R206 (« tete_au_but », avec la chance du tir unique).
/// </summary>
public sealed record InterrupteursDuLot18(bool ValeurDuCentre = false)
{
    public static readonly InterrupteursDuLot18 Eteints = new();
}
