using Jeu.Match.Agents.Etat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// Lot 50 (2026-12-28), ÉTEINT PAR DÉFAUT (<see cref="InterrupteursDuLot50"/>) : éteint, le moteur redonne ses empreintes d'avant, au bit près. Un interrupteur n'éteint que sa règle.
///
/// Le diagnostic (jeu/LISEZMOI.md, « Le lot 50 » ; programmes contacts_lot_50.py, decisions_du_dribble_lot_50.py, duels_wyscout_lot_50.py, etalonnage_du_dribble_lot_50.py ; graines 1 à 4 de la base
/// ensemble + R246 + R252 + R258 + R260 + R261 ; sorties qualite/balayage/2026-12-23/lot-50-*.txt). L'hypothèse de départ était que les défenseurs n'engagent pas le porteur. La mesure la corrige : un porteur
/// a un adversaire de champ à moins de 2 m dans 38,0 % de ses pas de possession, mais ses défenseurs tentent déjà 15 tacles par équipe et par match (réel : 15 à 18, recherche/statistiques/03). Ce qui manque
/// est l'autre moitié du duel : le dribble. Le moteur en joue 4,4 par équipe et par match, tous dans le tiers offensif, contre 13,74 dans le réel (Wyscout ouvert 2017-18, 3 652 équipes-matchs : 2,05 dans le
/// tiers défensif, 5,14 au milieu, 6,55 dans le tiers offensif). La cause se lit dans les notes : l'option dribble existe dans 3 868 décisions sur 6 347 où un adversaire est à moins de 2 m (graines 1 à 4), sa
/// réussite estimée médiane est de 0,46 et sa note médiane de −0,003, quand la meilleure option, le plus souvent une conduite notée avec une réussite de 1,00 (lot 41), a 0,016 : le porteur conduit
/// (le dribble est choisi 37 fois). Sorties : qualite/balayage/2026-12-23/lot-50-notes-au-contact-base-1-4.txt.
///
/// R271, LE DRIBBLE S'ENGAGE. Le comportement reproduit : un porteur qui avance et qui a un adversaire devant lui à portée tente de le passer (13,74 dribbles tentés par équipe et par match dans le réel,
/// gagnés 60,1 %, perdus 26,5 %, ballon libre 13,4 % ; la Physique, R83, tire l'issue). La règle : en jeu (ni remise, ni gardien), quand l'option que le porteur retient (R49 ou une règle précédente) est une
/// conduite (but, droite, gauche ou aile : il avance) et que l'option dribble existe (R47 : un adversaire de champ à moins de « dribble.distance », devant lui, hors délai de R84), il tire une fois U dans un flux à part
/// (« dribble », qui ne décale pas les autres : le match reste celui de la base jusqu'au premier dribble que la règle fait jouer) et dribble si U est sous la part de son tiers : « dribble.engage_defensif », « dribble.engage_median » ou « dribble.engage_offensif », le tiers étant celui de « relance.tiers_jusqu_a » (R254, un tiers de
/// la longueur) depuis son but, de son but (défensif), jusqu'à un tiers de la ligne adverse (offensif). Ni la note de l'option dribble, ni celle d'une autre option ne changent : seul le choix change, et le duel est joué
/// par la Physique comme tout dribble (R81, R83, R84). Aucune règle de la Physique n'est touchée.
///
/// LES PARTS SONT UN ÉTALONNAGE (HYPOTHÈSE, point L50-1) : le réel donne le nombre de dribbles tentés par tiers, pas la part des décisions où un adversaire est devant. Chaque part est (le taux réel du tiers moins
/// les dribbles que la note choisit déjà) divisé par le nombre de décisions éligibles de la base du moteur (etalonnage_du_dribble_lot_50.py). Aucune cible sur les tirs, les buts ni les visites dans la zone.
///
/// À VALIDER PAR RAPHAËL : (1) les trois parts (point L50-1) ; (2) seule la conduite qui avance est éligible, pas la temporisation ni la passe ; (3) l'issue du dribble dans le moteur (R83) donne environ 46 % de dribbles
/// perdus contre 26,5 % dans le réel : la Physique et `design-equilibrage` en décident, pas ce lot.
/// </summary>
public sealed partial class DecisionDesJoueurs
{
    /// <summary>Les interrupteurs du lot 50, tels que le moteur les règle. Éteints dans le jeu.</summary>
    public InterrupteursDuLot50 Lot50 { get; init; } = InterrupteursDuLot50.Eteints;

    /// <summary>Le flux de hasard du tirage de R271 (« dribble », MoteurAgents.FluxDuDribble) : posé par le moteur seulement quand la règle est allumée. Rien : la règle tire dans le flux de la décision.</summary>
    public Hasard? FluxDuDribble { get; init; }

    // Les valeurs de donnees/reglages/agents.json, demandées règle allumée ou non.
    private double _dribbleEngageDefensif, _dribbleEngageMedian, _dribbleEngageOffensif;

    private void DemanderLesReglagesDuLot50(LecteurDeReglages reglages)
    {
        _dribbleEngageDefensif = PartDuDribble(reglages, "dribble.engage_defensif");
        _dribbleEngageMedian = PartDuDribble(reglages, "dribble.engage_median");
        _dribbleEngageOffensif = PartDuDribble(reglages, "dribble.engage_offensif");
    }

    private static double PartDuDribble(LecteurDeReglages reglages, string nom)
    {
        double part = reglages.Demander(nom);
        if (!(part >= 0.0 && part <= 1.0))
            throw LecteurDeReglages.MauvaisReglage(nom, "une part de 0 à 1 : R271, la part des décisions où le porteur qui avance a un adversaire devant lui à portée et où il dribble (0 : jamais ; 1 : toujours)");
        return part;
    }

    /// <summary>
    /// R271 : l'option dribble que le porteur joue à la place de sa conduite, ou rien. « retenue » : l'option que R49 ou une règle précédente retient. Le tirage n'est fait que si la règle est allumée et la
    /// décision éligible : règle éteinte, aucun flux n'est touché.
    /// </summary>
    private NoteDOption? LeDribbleSEngage(Scene s, List<NoteDOption> options, NoteDOption? retenue, Hasard flux)
    {
        if (!Lot50.LeDribbleSEngage || retenue == null) return null;
        if (s.Gardien || s.Remise != null) return null;
        if (!(retenue.Option is OptionConduiteBut or OptionConduiteDroite or OptionConduiteGauche or OptionConduiteAile)) return null;
        NoteDOption? dribble = null;
        foreach (NoteDOption o in options)
            if (o.Option == OptionDribble) { dribble = o; break; }
        if (dribble == null) return null;
        double tiers = _relanceTiersJusquA * _longueur;
        double part = s.U < tiers ? _dribbleEngageDefensif : s.U < _longueur - tiers ? _dribbleEngageMedian : _dribbleEngageOffensif;
        return (FluxDuDribble ?? flux).Unite() < part ? dribble : null;
    }
}
