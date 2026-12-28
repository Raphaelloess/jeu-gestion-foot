using Jeu.Noyau;
using Jeu.Match.Agents.Etat;

namespace Jeu.Match.Agents.Physique;

/// <summary>
/// Lot 38, R248 « le tireur a un geste » (2026-12-26), ÉTEINTE PAR DÉFAUT (<see cref="InterrupteursDuLot38"/>) : éteinte, le moteur redonne ses
/// empreintes d'avant, au bit près.
///
/// CE QUE LA RÈGLE REPRODUIT. Un tir du pied n'est pas instantané : le pied d'appui se pose, la jambe part en arrière puis revient frapper.
/// Pendant ce geste le défenseur qui ferme le tireur peut se jeter dans la ligne et contrer le tir (dans le réel, 23,6 % des tirs sont
/// contrés : 22,7 % de 11 à 18 m, 32,1 % de 18 à 25 m ; Wyscout ouvert, `tirs_par_bande_wyscout_lot_38.py`). Le moteur faisait partir le ballon
/// au pas même de la décision : le contre ne se jugeait que sur les places de ce pas, et un défenseur qui arrive ne pouvait jamais contrer.
/// Durée du geste : SANS SOURCE directe (point L38-1) ; repère indirect, fiche recherche/tactique/07 (H6 : la zone des hanches renseigne le
/// gardien 160 ms avant le contact du pied) : le geste dure au moins de l'ordre de 0,16 s.
///
/// CE QUE LA RÈGLE FAIT. Un tir du pied du jeu (ni penalty ni coup franc direct, ni tête) garde le ballon à la place du tireur pendant
/// « tir.geste » pas (un pas = 0,1 s) : même mécanisme que la tête au but (R206, « Retard »), qui part au pas qui suit son contact. Le
/// ballon est « libre », mais un tir ne se contrôle pas (R58) : nul ne le prend. Les joueurs, eux, continuent de courir ; au pas où le
/// ballon part, le contre est le même qu'avant (R55 : un joueur de champ à « tir.rayon_contre » ou moins de la trajectoire, ballon sous
/// « ballon.hauteur_tete »), jugé sur les places d'alors. LE HASARD : aucun tirage de plus ; la trajectoire (z1, z2), la lecture du gardien
/// et la dispersion sont tirées à la décision, comme avant ; le gardien juge le tir sur sa trajectoire, pas sur l'heure.
/// </summary>
public sealed partial class PhysiqueDuPas
{
    /// <summary>Les interrupteurs du lot 38, tels que le moteur les règle. Éteints dans le jeu.</summary>
    public InterrupteursDuLot38 Lot38 { get; init; } = InterrupteursDuLot38.Eteints;

    // R248 : la valeur de donnees/reglages/agents.json, demandée règle allumée ou non.
    private int _tirGeste;

    /// <summary>R248 : le nombre de pas que dure le geste d'un tir du pied (la valeur lue au fichier).</summary>
    public int GesteDuTir => _tirGeste;

    private void DemanderLeReglageDuGesteDeFrappe(LecteurDeReglages r)
    {
        double v = r.Demander("tir.geste");
        if (!(v >= 0.0 && v <= 10.0) || v != Maths.Arrondir(v))
            throw MauvaisReglage("tir.geste", v, "un nombre entier de pas de 0 à 10 (un pas dure un dixième de seconde) : le temps que le ballon reste au pied du tireur entre sa décision et sa frappe (R248)");
        _tirGeste = (int)v;
    }
}
