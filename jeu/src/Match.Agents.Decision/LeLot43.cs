using Jeu.Match.Agents.Etat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// Lot 43 (2026-12-27), ÉTEINT PAR DÉFAUT (<see cref="InterrupteursDuLot43"/>) : éteint, le moteur redonne ses empreintes d'avant, au bit près. Un interrupteur
/// n'éteint que sa règle. Aucune des deux règles ne tire de hasard.
///
/// R256, LA LIGNE SE REPLIE DANS SA SURFACE. Le comportement reproduit : quand un adversaire tient le ballon sur l'aile du dernier tiers, de quoi centrer, la défense ne
/// reste pas au bord de la surface : ses défenseurs sont dans la surface au moment du centre (Coupe du monde 2018, 949 centres de jeu ouvert : de 0 à 3 défenseurs dans
/// la surface pour 29,1 % des centres, de 4 à 6 pour 60,5 %, 7 ou plus pour 10,4 % ; recherche/tactique/14-decision-de-centrer.md, fait 5 ; « bloc bas » de la FIFA : huit
/// joueurs de champ dans le tiers défensif, recherche/tactique/01-effets-tactiques-etapes-1-2.md, F1 ; Raphaël, 26/12, cas 4 : « la défense devrait mieux gérer »).
/// Le défaut mesuré (jeu/LISEZMOI.md, « Le lot 43 », defense_au_tir_lot_43.py, graines 1 à 4 de la configuration d'ensemble) : au départ des 174 centres, 94,8 % ont de 0 à 3
/// défenseurs dans la surface (aucun dans 59,2 %), moyenne 0,99 ; la ligne des quatre arrières est à 18,2 m en médiane de la ligne de but, hors de la surface (16,5 m), et
/// le ballon à 26,8 m. Cause lue dans le code : la position de photo de la défense suit la hauteur du ballon, et la ligne qui recule devant un porteur (R151) ne descend jamais sous la
/// surface (« ligne.ecart_recul », plancher de 16,5 m). La règle : l'équipe sans ballon, ballon en jeu, un adversaire tenant (ou jouant) le ballon à « un tiers de la longueur »
/// ou moins de sa ligne de but et à « centre.largeur_min » ou plus de l'axe (la condition de R146 pour centrer) : chaque membre de la ligne défensive dont la cible est plus
/// profonde que « repli.profondeur » est ramené à cette profondeur (jamais plus haut qu'avant), sauf le défenseur qui cadre ou s'engage sur le porteur (R75 et R152 gardent
/// la main) ; il y court (allure 1, comme R151). « repli.profondeur » : 11 m, le point de réparation (Lois du jeu, loi 14), SANS SOURCE pour la valeur exacte (point L43-1) ;
/// la source dit seulement que la plupart des défenseurs sont dans la surface au centre.
///
/// R257, LES MILIEUX SUIVENT (avec R256). Le comportement reproduit : le bloc descend d'un seul tenant, la ligne et le milieu gardent leur écart (compacité : un bloc médian
/// fait de 22,5 à 29,1 m de longueur à la Coupe du monde 2022, recherche/tactique/01, F2 ; un bloc qui se décale d'un seul tenant selon le ballon, recherche/tactique/02-comportements-defensifs.md, défense de zone ;
/// 21,8 m entre le joueur le plus haut et le dernier défenseur dans le match de la Ligue des champions lu). La règle : de combien R256 a fait descendre la ligne (la cible la plus
/// haute de ses membres avant R256 moins « repli.profondeur »), les joueurs de la ligne du milieu qui tiennent leur place de photo (motif « placement » ou « alignement », ni
/// marqueurs, ni couvreurs, ni sur une ligne de passe) descendent du même nombre de mètres, et courent. Les attaquants ne bougent pas : ils restent devant (« bloc bas » : huit joueurs
/// de champ dans le tiers défensif, deux devant).
///
/// Ce que les règles ne règlent PAS : aucun nombre de défenseurs n'est visé (la répartition 29,1 / 60,5 / 10,4 % est le repère de comparaison, pas une cible) ; le ballon
/// qui n'est pas sur l'aile (tirs de l'axe) est laissé à R97 à R101 ; aucun nouveau motif de déplacement n'est écrit (le journal garde le motif d'avant : la trame dit
/// seulement où le joueur est).
/// </summary>
public sealed partial class DecisionDesJoueurs
{
    /// <summary>Les interrupteurs du lot 43, tels que le moteur les règle. Éteints dans le jeu.</summary>
    public InterrupteursDuLot43 Lot43 { get; init; } = InterrupteursDuLot43.Eteints;

    // R256 : la valeur de donnees/reglages/agents.json, demandée règle allumée ou non.
    private double _repliProfondeur;

    private void DemanderLesReglagesDuLot43(LecteurDeReglages reglages)
    {
        _repliProfondeur = reglages.Demander("repli.profondeur");
        if (!(_repliProfondeur > 0.0 && _repliProfondeur <= ProfondeurDeLaSurface))
            throw LecteurDeReglages.MauvaisReglage("repli.profondeur", "une profondeur en mètres de 0 exclu à 16,5 (la surface) : à quelle distance de leur ligne de but les défenseurs se replient quand un adversaire tient le ballon sur l'aile du dernier tiers (R256)");
    }

    /// <summary>R256 : le ballon (ou le point où il arrive) est sur l'aile du dernier tiers de l'équipe qui défend : de quoi centrer (la condition de R146 : « centre.largeur_min » de l'axe, un tiers de la longueur).</summary>
    private bool BalleSurLAileDansSonTiers(double ub, double vb) =>
        ub <= _longueur / 3.0 && Maths.Absolu(vb) >= _p.CentreLargeurMin;

    /// <summary>R256 : ceux qui gardent leur cible, parce que R75, R98 ou R152 les ont chargés du porteur.</summary>
    private static bool SurLePorteur(string motif) =>
        motif == DesignationDuDefenseur.Cadrage || motif == DesignationDuDefenseur.Pressing || motif == MotifEngagement;

    /// <summary>
    /// R256 puis R257 : modifie les cibles de l'équipe sans ballon « e » dans « enCours » et rend un tableau (une case par joueur de la photo, vrai pour ceux dont la cible a été baissée, pour qu'ils y courent) ;
    /// rien (null) quand les règles sont éteintes ou que le ballon n'est pas sur l'aile du dernier tiers, ou que la ligne vise déjà moins profond que « repli.profondeur ».
    /// </summary>
    private bool[]? LeBlocSeReplie(List<CibleEnCours> enCours, Equipe e, PhotoDeLInstant photo, double ub, double vb)
    {
        if (!Lot43.RepliDeLaLigne || photo.Ballon.Etat == BallonSurLeTerrain.Mort || !BalleSurLAileDansSonTiers(ub, vb)) return null;
        // Où la ligne visait avant la règle : la plus grande profondeur visée par ses membres qui ne sont pas sur le porteur.
        double reference = -1.0;
        foreach (CibleEnCours c in enCours)
            if (c.MembreDeLaLigne && !SurLePorteur(c.Motif) && c.U > reference) reference = c.U;
        double descente = reference - _repliProfondeur;
        if (!(descente > 0.0)) return null;
        var baisses = new bool[photo.Joueurs.Count];
        for (int i = 0; i < enCours.Count; i++)
        {
            CibleEnCours c = enCours[i];
            if (SurLePorteur(c.Motif)) continue;
            if (c.MembreDeLaLigne)
            {
                if (c.U > _repliProfondeur) { enCours[i] = c with { U = _repliProfondeur }; baisses[c.Indice] = true; }
            }
            else if (Lot43.LesMilieuxSuivent && e.LigneDuMilieu.Contains(c.Joueur.Emplacement!.Value) && (c.Motif == MotifPlacement || c.Motif == MotifAlignement))
            {
                double haut = c.U - descente;
                enCours[i] = c with { U = haut < 0.0 ? 0.0 : haut };
                baisses[c.Indice] = true;
            }
        }
        return baisses;
    }
}
