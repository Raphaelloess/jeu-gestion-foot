using Jeu.Match.Agents.Etat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// Lot 49 (2026-12-28), ÉTEINT PAR DÉFAUT (<see cref="InterrupteursDuLot49"/>) : éteint, le moteur redonne ses empreintes d'avant, au bit près. Aucun tirage : la règle ne change que le choix.
///
/// Le diagnostic (jeu/LISEZMOI.md, « Le lot 49 » ; programmes direction_des_passes_lot_49.py, notes_des_directions_lot_49.py, portees_apres_reception_lot_49.py, possessions_par_tiers_lot_49.py ;
/// graines 1 à 4 de la configuration d'ensemble + R246 + R252 + R258 + R260 + R261, contre Wyscout ouvert 2017-18, 1 826 matchs ; sorties qualite/balayage/2026-12-23/lot-49-*.txt).
/// La consigne supposait trop de passes vers l'avant depuis 25 à 60 m ; la mesure, centres exclus (le lot 48 les comptait), dit autre chose : la part vers l'avant est au réel de 35 à 60 m
/// (44,3 % contre 41,0 % ; 50,7 % contre 49,1 %) et l'écart est dans le tiers défensif : 44,38 passes par équipe et par match en partent (réel 122,56), 79,4 % vers l'avant (réel 62,9 %). La cause se lit
/// dans les notes : dans ce tiers le porteur conduit dans 83,0 % de ses décisions ; quand une conduite et une passe ouverte existent, la conduite a la note la plus haute dans 90,2 % des cas, parce
/// qu'elle est notée avec une réussite de 1,00 (lot 41) ; l'intervalle entre deux passes d'une équipe dont la première arrive dans son tiers défensif dépasse 6 s dans 28,3 % des cas (réel 7,6 %),
/// son 90e centile est de 10,0 s (réel 5,5 s) ; dans les deux autres tiers le moteur n'a pas ce défaut.
///
/// R270, LA RELANCE NE S'ÉTERNISE PAS. Le comportement reproduit : un joueur qui a le ballon dans son propre tiers ne le garde pas plus longtemps que presque tous les joueurs réels (la relance
/// se joue en passes : 99 % des suites d'une passe qui arrive dans ce tiers sont une passe, Wyscout) ; la passe part plus tôt (remarque de Raphaël, 26/12). Source : Wyscout ouvert, temps entre le départ d'une passe
/// et le départ de l'événement suivant de la même équipe, passes arrivées dans le tiers défensif : médiane 2,8 s, 90e centile 5,5 s (lot-49-portees-reel.txt). Le réel compte le vol du ballon dans cet
/// intervalle : une possession de la même durée est donc un peu plus longue que le réel, la borne est large. Règle : en jeu (ni remise, ni gardien), le porteur à « relance.tiers_jusqu_a » (R254) de sa ligne
/// de but ou moins, dont R49 (ou une règle précédente) retient une conduite ou la temporisation, qui garde le ballon depuis au moins « relance.duree_max » secondes, joue la passe au sol la mieux notée qui est
/// sûre (« passe_sure.pari », R235), à « passe_sure.longueur_max » ou moins, vers un receveur franc (aucun adversaire, gardien compris, à « relance.receveur_franc » ou moins de lui) ; sans telle passe,
/// rien ne change. Contrairement à R254, la passe peut aller vers l'avant et le porteur n'a pas besoin d'être pressé. Aucun tirage.
///
/// À VALIDER PAR RAPHAËL : (1) « relance.duree_max » est le 90e centile du réel (une borne observée, pas un réglage tourné), le choix du centile est une lecture ; (2) « relance.receveur_franc » (2 m) est le repère de
/// Driblab (une passe est sous pression si un défenseur est à moins de 2 m), étendu au receveur : sans source directe ; (3) la règle réutilise « passe_sure.pari », « passe_sure.longueur_max » et « relance.tiers_jusqu_a ».
/// </summary>
public sealed partial class DecisionDesJoueurs
{
    /// <summary>Les interrupteurs du lot 49, tels que le moteur les règle. Éteints dans le jeu.</summary>
    public InterrupteursDuLot49 Lot49 { get; init; } = InterrupteursDuLot49.Eteints;

    // Les valeurs de donnees/reglages/agents.json, demandées règle allumée ou non.
    private double _relanceDureeMax, _relanceReceveurFranc;

    private void DemanderLesReglagesDuLot49(LecteurDeReglages reglages)
    {
        _relanceDureeMax = reglages.Demander("relance.duree_max");
        if (!(_relanceDureeMax > 0.0))
            throw LecteurDeReglages.MauvaisReglage("relance.duree_max", "une durée en secondes, strictement positive : R270, le porteur de son tiers défensif qui garde le ballon depuis cette durée ou plus joue la passe sûre qu'il a");
        _relanceReceveurFranc = reglages.Demander("relance.receveur_franc");
        if (!(_relanceReceveurFranc >= 0.0))
            throw LecteurDeReglages.MauvaisReglage("relance.receveur_franc", "une distance en mètres, positive ou nulle : le receveur d'une passe de R270 n'a aucun adversaire à cette distance ou moins");
    }

    /// <summary>
    /// R270 : l'option que le porteur joue à la place de sa conduite ou de son attente trop longues, ou rien. « meilleure » : l'option que R49 ou une règle précédente retient ; « possession » : les pas
    /// écoulés depuis l'obtention du ballon.
    /// </summary>
    private NoteDOption? LaRelanceNeSEternisePas(Scene s, List<NoteDOption> options, NoteDOption? meilleure, long possession)
    {
        if (!Lot49.LaRelanceNeSEternisePas || meilleure == null) return null;
        if (s.Gardien || s.Remise != null) return null;
        if (!(s.U <= _relanceTiersJusquA * _longueur)) return null;
        if (!(possession * DureeDuPas >= _relanceDureeMax)) return null;
        if (!(meilleure.Option is OptionConduiteBut or OptionConduiteDroite or OptionConduiteGauche or OptionConduiteAile or OptionTemporisation)) return null;
        NoteDOption? relance = null;
        foreach (NoteDOption o in options)
        {
            if (o.Option != OptionPasseAuSol || !(o.Reussite >= _passeSurePari)) continue;
            if (Distance(s.U, s.V, o.U, o.V) > _passeSureLongueurMax) continue;
            if (!RecepteurFranc(s, o)) continue;
            if (relance == null || o.Note > relance.Note) relance = o;
        }
        return relance;
    }

    /// <summary>Le partenaire visé par cette passe n'a aucun adversaire (gardien compris) à « relance.receveur_franc » ou moins de lui ; sa position est celle du pas, comme pour R269.</summary>
    private bool RecepteurFranc(Scene s, NoteDOption o)
    {
        if (o.Partenaire is not int vise) return false;
        foreach ((JoueurVu j, double ju, double jv) in s.Partenaires)
        {
            if (j.Numero != vise) continue;
            double? plusProche = PlusProcheAdversaire(s, ju, jv);
            return plusProche == null || plusProche.Value > _relanceReceveurFranc;
        }
        return false;
    }
}
