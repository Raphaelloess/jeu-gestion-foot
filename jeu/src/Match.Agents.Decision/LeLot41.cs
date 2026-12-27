using Jeu.Match.Agents.Etat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// Lot 41 (2026-12-27), ÉTEINT PAR DÉFAUT (<see cref="InterrupteursDuLot41"/>) : éteint, le moteur redonne ses empreintes d'avant, au bit près. Un interrupteur
/// n'éteint que sa règle. Aucune des deux règles ne tire de hasard.
///
/// R253, LE CENTRE S'ESTIME COMME UN CENTRE (avec R223). Le comportement reproduit : un joueur de côté sait qu'un centre n'arrive pas comme une passe ; il en attend ce
/// que les centres arrivent, selon qu'il les lève ou les joue à ras de terre. Réel (Wyscout ouvert, 58 634 centres de jeu ouvert, `centres_wyscout_lot_41.py`, copie
/// `qualite/balayage/2026-12-23/lot-41-centres-wyscout.txt`) : 31,3 % de centres précis ; arrivant dans la surface, 43,8 % [43,2 ; 44,4] pour les centres hauts (tag 801, lu
/// « haut » : HYPOTHÈSE sur le sens du tag) et 32,1 % [31,3 ; 32,9] pour les autres. Avant la règle, le centre de l'ailier (R223 : une passe vers la surface jouée en centre) se
/// notait comme une passe : 0,71 estimé pour 31 % reçus à ras de terre, 0,56 pour 18,5 % reçus en l'air (graines 1 à 4, jeu/LISEZMOI.md, « Le lot 41 »). La règle : la réussite
/// estimée d'une passe que R223 jouera en centre est la plus petite de l'estimation de R37 (au sol) ou de R38 (lobée) et de « centre.reussite_haut » (lobée) ou
/// « centre.reussite_sol » (à ras de terre) ; la note, les tirages et le geste sont ceux d'avant. Ce que la règle ne lit PAS : les défenseurs de la surface et la longueur de
/// la passe, parce que le réel n'en donne pas de repère (Wyscout n'a pas la position des défenseurs ; la réussite selon la longueur, voir le fichier, varie de 22 à 48 %
/// sans sens simple) ; un estimateur du premier contact face aux défenseurs et au gardien (p_vol × chance du duel aérien, essayé : voir le LISEZMOI) ramène les centres à 6 à 13
/// par équipe et par match, parce que dans ce moteur aucun attaquant n'arrive à temps à la zone visée dans plus de la moitié des cas : le défaut est dans les appels, pas dans l'estimation.
///
/// R254, LE DÉFENSEUR PRESSÉ JOUE COURT. Le comportement reproduit (recherche/tactique/02, D9 et D10 : « le premier passeur sous pression joue souvent court, en
/// retrait ou sur le côté, à quelques mètres ; un contrôle ou un virage de plus augmente le risque de perte ») : le porteur de son tiers défensif, sous pression, ne
/// garde pas le ballon aux pieds quand une passe courte sûre existe. La règle : le porteur de champ, dans le jeu, à « relance.tiers_jusqu_a » de la longueur ou moins
/// de son but, avec une pression d'au moins « degagement.pression_min » (le seuil que le moteur appelle déjà « sous pression »), dont R49 retient une conduite ou l'attente,
/// joue la passe au sol la mieux notée vers un partenaire dont le point visé gagne au plus « retrait.recul_min » de terrain (latérale ou en retrait : la classe réelle
/// des passes qui ne vont pas vers l'avant), à « passe_sure.longueur_max » ou moins, dont la réussite attendue est d'au moins « passe_sure.pari ». Sans telle passe, R49
/// reste. Trois valeurs de réglage sont nouvelles : la limite du tiers (« relance.tiers_jusqu_a », la borne des tiers de la statistique réelle), « centre.reussite_haut » et « centre.reussite_sol » : le reste est lu
/// dans R235, R237 et R46.
///
/// À VALIDER PAR RAPHAËL : (1) « relance.tiers_jusqu_a » (un tiers) est une convention de classement ; (2) R254 réutilise le seuil du pari de R235 et la pression
/// de R46 ; (3) R254 ne remplace pas le dribble (un duel voulu) ; (4) R253 ne distingue pas les centres selon les défenseurs de la surface : aucun repère réel.
/// </summary>
public sealed partial class DecisionDesJoueurs
{
    /// <summary>Les interrupteurs du lot 41, tels que le moteur les règle. Éteints dans le jeu.</summary>
    public InterrupteursDuLot41 Lot41 { get; init; } = InterrupteursDuLot41.Eteints;

    // R254 : la valeur de donnees/reglages/agents.json, demandée règle allumée ou non.
    private double _relanceTiersJusquA, _centreReussiteHaut, _centreReussiteSol;

    private void DemanderLesReglagesDuLot41(LecteurDeReglages reglages)
    {
        _centreReussiteHaut = reglages.Demander("centre.reussite_haut");
        if (!(_centreReussiteHaut > 0.0 && _centreReussiteHaut <= 1.0))
            throw LecteurDeReglages.MauvaisReglage("centre.reussite_haut", "une réussite, de 0 exclu à 1 : ce que le joueur de côté attend d'un centre en l'air (R253)");
        _centreReussiteSol = reglages.Demander("centre.reussite_sol");
        if (!(_centreReussiteSol > 0.0 && _centreReussiteSol <= 1.0))
            throw LecteurDeReglages.MauvaisReglage("centre.reussite_sol", "une réussite, de 0 exclu à 1 : ce que le joueur de côté attend d'un centre à ras de terre (R253)");
        _relanceTiersJusquA = reglages.Demander("relance.tiers_jusqu_a");
        if (!(_relanceTiersJusquA > 0.0 && _relanceTiersJusquA <= 1.0))
            throw LecteurDeReglages.MauvaisReglage("relance.tiers_jusqu_a", "une part de la longueur du terrain depuis son but, de 0 exclu à 1 : le porteur qui est à cette distance de son but ou moins est dans son tiers défensif (R254)");
    }

    /// <summary>R253 : la réussite estimée d'une passe que R223 jouera en centre : la plus petite de « p » (R37 ou R38) et de la réussite des centres réels de cette hauteur (comparaison directe, le réglage est lu tel quel).</summary>
    private double ReussiteDuCentre(double p, bool lobee)
    {
        double reel = lobee ? _centreReussiteHaut : _centreReussiteSol;
        return p < reel ? p : reel;
    }

    /// <summary>
    /// R254 : l'option que le porteur joue à la place de sa conduite ou de son attente, ou rien. « meilleure » : l'option que R49 retient.
    /// </summary>
    private NoteDOption? LaRelanceDuDefenseur(Scene s, List<NoteDOption> options, NoteDOption? meilleure)
    {
        if (!Lot41.RelanceDuDefenseur || meilleure == null) return null;
        if (s.Gardien || s.Remise != null) return null;
        if (!(s.U <= _relanceTiersJusquA * _longueur)) return null;
        if (!(s.Pression >= _p.DegagementPressionMin)) return null;
        if (!(meilleure.Option is OptionConduiteBut or OptionConduiteDroite or OptionConduiteGauche or OptionConduiteAile or OptionTemporisation)) return null;
        NoteDOption? relance = null;
        foreach (NoteDOption o in options)
        {
            if (o.Option != OptionPasseAuSol || !(o.Reussite >= _passeSurePari)) continue;
            if (o.U - s.U > _retraitReculMin) continue;
            if (Distance(s.U, s.V, o.U, o.V) > _passeSureLongueurMax) continue;
            if (relance == null || o.Note > relance.Note) relance = o;
        }
        return relance;
    }
}
