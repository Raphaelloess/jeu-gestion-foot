using Jeu.Match.Agents.Etat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Physique;

/// <summary>
/// Lot 63, R296 « le gardien va sur le ballon qui entre dans son but » (2027-01-02), ÉTEINTE PAR DÉFAUT (<see cref="InterrupteursDuLot63"/>) : éteinte, le moteur redonne ses empreintes d'avant, au bit près. Aucun tirage,
/// aucun réglage nouveau.
///
/// LE CONSTAT (jeu/LISEZMOI.md, « Le lot 63 » ; programme specs/moteur-de-match/calculs/coups_francs_et_buts_directs_lot_63.py ; graines 1 à 16 de K15, qualite/balayage/2026-12-23/lot-63-*). Jugement de Raphaël
/// (2/1), graine 1, pas 28600 : « le but n'a pas de sens : personne ne frappe d'ici, et même dans l'éventualité d'un centre loupé qui se retrouve cadré, le gardien aurait dû le capter relativement facilement ».
/// Le journal lui donne raison : B n° 2 (34,8 ; −28,6) lobe un centre vers (45,7 ; 5,1) ; le ballon part 13 degrés trop à gauche de la visée, monte à 7 m, revient et passe la ligne de but à (52,5 ; 0,95), à 0,97 m
/// du sol, 2,2 s plus tard ; le gardien (51,4 ; −2,4) ne bouge pas, motif « gardien » pendant tout le vol. Ce n'est pas un tir : la Physique n'applique l'arrêt (R69, R135) qu'à un tir, et R138 ne fait sortir le gardien
/// que sur un ballon qui retombe dans sa surface (« un ballon qui sort du terrain avant de retomber n'a pas de point d'accès »). Un ballon en l'air qui passe la ligne dans le cadre n'a donc aucun gardien.
/// Mesuré sur K15, graines 1 à 16 (qualite/balayage/2026-12-23/lot-63-coups-francs-K15-graines-1-a-16.txt) : 8 buts sur 86 sont des centres qui entrent sans aucune touche (0,50 par match ; graine 1 pas 28600, graine 2 pas 7821, graine 4 pas 7074, ...).
///
/// R296. COMPORTEMENT RÉEL : un gardien qui voit un ballon en l'air venir vers son but, frappé ou dévié par n'importe qui (un centre manqué, une déviation, un dégagement raté de son équipe), va à sa rencontre et le
/// prend ; plus le ballon est vite, plus l'arrivée est proche, plus il est loin de sa course, moins il y arrive (la difficulté vient du temps et de la vitesse de course, rien n'est tiré). SOURCE : aucune chiffrée ;
/// le comportement est celui du football (un gardien n'attend pas immobile un ballon qui entre) : HYPOTHÈSE, point L63-1 ; « aucune vérité affichée » : le réel ne compte pas ces ballons (aucun tag de but sur une passe).
/// LOI : au pas où le ballon est libre, en l'air, n'est pas un tir (l'appelant l'écarte), et que sa trajectoire prévue (R57 : vitesse horizontale constante, gravité) franchit la LIGNE DE BUT que ce gardien garde
/// dans le cadre (|y| < 3,66 m) à moins de 2,44 m du sol, le gardien dont la réaction est écoulée (R57) se dirige vers ce point à sa vitesse maximale, sans freiner (il se jette). La prise est celle de R70 (aucun
/// tirage) : le gardien prend le ballon qui passe à « gardien_provisoire.portee » de lui, à 2,44 m ou moins. Un ballon qu'il n'atteint pas entre ; un ballon au-dessus de la barre ou à côté n'est pas concerné.
/// Le ballon de son propre équipier (une déviation qui va dans son but) compte aussi : R138 l'écarte, R296 non.
/// </summary>
public sealed partial class PhysiqueDuPas
{
    /// <summary>Les interrupteurs du lot 63, tels que le moteur les règle. Éteints dans le jeu.</summary>
    public InterrupteursDuLot63 Lot63 { get; init; } = InterrupteursDuLot63.Eteints;

    /// <summary>
    /// R296, la loi seule : un ballon qui franchit la ligne « ligne » en (x ; y), à « hauteur » du sol, entre dans le but que garde une équipe de sens d'attaque « sensDuGardien » si cette ligne est une ligne de but, si elle est de SON côté
    /// (« sens × x » négatif : il garde le but opposé à celui qu'il attaque), si le ballon passe entre les poteaux (|y| &lt; 3,66 m) et sous la barre (moins de 2,44 m).
    /// </summary>
    public static bool EntreDansLeCadre(string ligne, double x, double y, double hauteur, int sensDuGardien) =>
        ligne == LigneDeBut && sensDuGardien * x < 0.0 && Maths.Absolu(y) < DemiLargeurDuBut && hauteur < HauteurDuBut;

    /// <summary>La hauteur d'un ballon en l'air « instant » secondes après l'état (hauteur, vitesse verticale) : la gravité seule (R57, R91).</summary>
    public static double HauteurApres(double hauteur, double vitesseVerticale, double gravite, double instant) =>
        hauteur + vitesseVerticale * instant - gravite * instant * instant / 2.0;

    /// <summary>
    /// R296 : le point de la ligne de but que ce gardien garde où le ballon prévu entre dans le cadre, s'il y entre ; rien sinon. « duree » : la durée du vol prévu jusqu'au point de chute (R57),
    /// « sortie » : où la trajectoire prévue franchit une ligne du terrain, et à quelle part de ce vol (vitesse horizontale constante : la part est celle du temps).
    /// </summary>
    internal (double X, double Y)? PointOuLeBallonEntreDansLeBut(JoueurVu gardien, Vol ballon, double duree, (string Ligne, double X, double Y, double Part) sortie)
    {
        if (!Lot63.LeGardienVaSurLeBallonQuiEntre) return null;
        double hauteur = HauteurApres(ballon.Hauteur, ballon.Vz, _gravite, sortie.Part * duree);
        return EntreDansLeCadre(sortie.Ligne, sortie.X, sortie.Y, hauteur, SensDe(gardien.Equipe)) ? (sortie.X, sortie.Y) : null;
    }
}
