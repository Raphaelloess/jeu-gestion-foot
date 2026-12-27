using Jeu.Match.Agents.Etat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// Lot 42 (2026-12-27), ÉTEINT PAR DÉFAUT (<see cref="InterrupteursDuLot42"/>) : éteint, le moteur redonne ses empreintes d'avant, au bit près. Aucun tirage de hasard.
///
/// R255, LES ATTAQUANTS PARTENT AVANT LE CENTRE (avec R179). Le comportement reproduit : sur un ballon d'aile, les attaquants sont déjà dans la surface quand le centre
/// est joué (réel, Coupe du monde 2018, 949 centres de jeu ouvert : 1 à 2 attaquants dans la surface pour 60,8 % des centres, 3 à 4 pour 36,0 %, 5 ou plus pour 3,2 % ;
/// 3,3 joueurs dans la surface à l'arrivée du ballon à la Coupe du monde 2022 ; recherche/tactique/14-decision-de-centrer.md, faits 5 et 7) : leur course part AVANT que
/// l'ailier ne centre, pas au moment où il y arrive. Le défaut mesuré (jeu/LISEZMOI.md, « Le lot 42 », attaquants_au_centre_lot_42.py, graines 1 à 4 de la configuration
/// d'ensemble) : R179 envoie bien trois appelants dans 100 % des centres, mais seulement depuis 1,7 s en médiane (32 % depuis moins d'une seconde), à 11,7 m du point
/// de penalty en médiane ; au départ du centre, 66,7 % des centres n'ont aucun attaquant dans la surface (réel : de 1 à 2 pour 60,8 %), et aucun attaquant ne peut
/// atteindre le point visé à temps dans 51 % des centres. Cause : R179 joue seulement quand l'ailier tient le ballon DANS le dernier tiers (condition de R146), et le centre
/// suit en moins de deux secondes.
/// La règle : R179 joue aussi (1) quand le joueur large (à « centre.largeur_min » de l'axe ou plus) tient le ballon à « appel.avance_m » mètres ou moins AVANT le dernier tiers,
/// et (2) quand une passe de son équipe est en l'air vers un point de cette zone (ailier du dernier tiers) : les attaquants partent quand le ballon part, pas quand il arrive ;
/// le passeur et le receveur ne sont pas appelés. Tout le reste de R179 est inchangé (trois points, plus courte durée de course, plafond de R26 : un appelant n'est jamais hors-jeu).
/// « appel.avance_m » : SANS SOURCE (point L42-1) ; 17,5 m, c'est la moitié de terrain adverse (convention : la zone de R255 = un tiers de la longueur + 17,5 m = la moitié) ;
/// Ce que la règle ne règle PAS (mesuré, jeu/LISEZMOI.md « Le lot 42 ») : dans 87,5 % des centres partis sans attaquant dans la surface, la ligne de hors-jeu des défenseurs est
/// hors de la surface (médiane 18,9 m de la ligne de but) : le plafond de R26 garde les appelants au bord de la surface ; la hauteur de la ligne défensive (réel : 4 à 6 défenseurs dans
/// la surface au centre pour 60,5 % des centres, moteur 0 à 3 dans 85 à 95 %) est un défaut de la défense, pas de cette règle.
/// </summary>
public sealed partial class DecisionDesJoueurs
{
    /// <summary>Les interrupteurs du lot 42, tels que le moteur les règle. Éteints dans le jeu.</summary>
    public InterrupteursDuLot42 Lot42 { get; init; } = InterrupteursDuLot42.Eteints;

    // R255 : la valeur de donnees/reglages/agents.json, demandée règle allumée ou non.
    private double _appelAvanceM;

    private void DemanderLesReglagesDuLot42(LecteurDeReglages reglages)
    {
        _appelAvanceM = reglages.Demander("appel.avance_m");
        if (!(_appelAvanceM >= 0.0))
            throw LecteurDeReglages.MauvaisReglage("appel.avance_m", "une distance en mètres, positive ou nulle : de combien avant le dernier tiers les attaquants partent vers la surface quand le joueur large tient le ballon (R255)");
    }

    /// <summary>R255 : le joueur large tient le ballon avant le dernier tiers, à « appel.avance_m » mètres ou moins de sa limite (la condition de R146 sur la profondeur, élargie).</summary>
    private bool SurLAileAvantLeDernierTiers(double u, double v) =>
        Maths.Absolu(v) >= _p.CentreLargeurMin && _longueur - u <= _longueur / 3.0 + _appelAvanceM;

    /// <summary>
    /// R255 : la passe de l'équipe « e » en vol vers un joueur de champ, dont le point visé est sur l'aile du dernier tiers (ou à « appel.avance_m » avant) : le point visé
    /// dans le repère de l'équipe, le numéro du passeur et celui du partenaire visé ; rien sinon (ballon tenu, mort, remise, contrôle raté, passe de l'autre équipe, partenaire gardien).
    /// </summary>
    private (double U, double V, int Passeur, int Vise)? PasseVersLAile(PhotoDeLInstant photo, Equipe e, int sens)
    {
        if (photo.Ballon.Etat != BallonSurLeTerrain.Libre || photo.RemiseAJouer != null || photo.ControleRatePar != null) return null;
        if (photo.Frappe is not FrappeVue f || f.Equipe != e.Nom || f.Genre != "passe" || f.NumeroVise is not int vise) return null;
        if (Chercher(photo, e.Nom, vise) is not JoueurVu receveur || receveur.EstGardien) return null;
        double u = U(sens, f.PointX), v = V(sens, f.PointY);
        if (!SurLAileAvantLeDernierTiers(u, v)) return null;
        return (u, v, f.Numero, vise);
    }
}
