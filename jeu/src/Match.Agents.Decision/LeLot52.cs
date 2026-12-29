using Jeu.Match.Agents.Etat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// Lot 52 (2026-12-29), ÉTEINT PAR DÉFAUT (<see cref="InterrupteursDuLot52"/>) : éteint, le moteur redonne ses empreintes d'avant, au bit près. Un interrupteur n'éteint que sa règle. Aucune des deux règles
/// ne tire de hasard : elles ne changent que le choix, sur des notes qui restent les mêmes.
///
/// Le diagnostic (jeu/LISEZMOI.md, « Le lot 52 » ; programme specs/moteur-de-match/calculs/passes_en_trop_lot_52.py ; graines 1 à 4 de la configuration d'ensemble n°2, F, contre Wyscout ouvert 2017-18,
/// 1 826 matchs ; sorties qualite/balayage/2026-12-23/lot-52-*.txt). F joue 578 passes par équipe et par match (hors centres) pour 409 dans le réel. L'excès n'est pas dans les passes courtes sur place
/// seulement : la médiane de la longueur est de 15,1 m (réel 16,9 m), les passes de moins de 10 m sont 25,5 % du total (réel 21,1 %), l'excès est dans toutes les classes de longueur jusqu'à 30 m et dans les
/// trois tiers (milieu +92, offensif +45, défensif +33). Ce qui diffère est le TEMPS : l'intervalle entre deux passes d'une même séquence a pour médiane 1,70 s (réel 2,59 s), 39 % des intervalles font moins
/// de 1,5 s (réel 19 %). La cause se lit dans les décisions : le porteur décide 0,2 s après le contrôle (« controle.delai », 2 pas), puis toutes les 0,5 s ; 38 % de ses possessions s'arrêtent à
/// cette première décision, par une passe (1 766 sur 4 625 passes), dont 140 par équipe et par match avec aucun adversaire à moins de 4 m ; la possession individuelle moyenne est de 1,52 s pour
/// 2,49 s dans le réel (J1 League, recherche/statistiques/08, fait 1 : loi gamma de forme 2,29 et d'échelle 1,09 s, dont 4,6 % des possessions durent 0,5 s ou moins).
///
/// R274, LE PORTEUR LIBRE REGARDE AVANT DE LÂCHER LE BALLON. Le comportement reproduit : un joueur que personne ne presse ne lâche pas le ballon au premier contact ; il le contrôle, regarde autour
/// de lui (0,44 regard par seconde dans les 10 s qui précèdent la réception, davantage quand l'adversaire est à 4 m ou plus : Jordet et coll., recherche/statistiques/08, fait 5) et avance. Règle : en jeu
/// (ni remise, ni gardien), quand l'option que le porteur retient (R49 ou une règle précédente) est une passe (pas le centre de l'ailier, R223), qu'il garde le ballon depuis moins de « regard.duree_min »
/// secondes, que son adversaire le plus proche (gardien compris) est à « avance.distance_libre » ou plus (R260), il joue à la place la conduite la mieux notée dont la réussite est d'au moins
/// « passe_sure.pari » (R235) ; sans telle conduite, rien ne change. « regard.duree_min » (0,5 s) est la borne que presque aucun joueur réel ne franchit vers le bas (5e centile de la loi gamma : 0,52 s) :
/// une borne observée, pas un réglage tourné. À la décision suivante (0,5 s plus tard), la règle ne s'applique plus.
///
/// R275, LA PASSE QUI NE RAPPORTE RIEN RESTE DANS LE PIED. Le comportement reproduit (hypothèse, point L52-2 : aucune source ne chiffre ce comportement ; il est la lecture, pour un porteur libre, de
/// « une passe se joue pour le lieu où elle arrive » : un joueur qui peut avancer sans pression ne donne pas le ballon à un partenaire qui ne le met pas mieux que lui) : le porteur libre ne joue pas une passe dont
/// la valeur du lieu d'arrivée (la probabilité de but que le moteur lui donne, « q » des notes) n'est pas plus haute que celle de sa meilleure conduite sûre. Règle : en jeu (ni remise, ni gardien), quand l'option
/// retenue est une passe (pas le centre de l'ailier), que l'adversaire le plus proche est à « avance.distance_libre » ou plus, et que la valeur du lieu d'arrivée de la passe est inférieure ou égale à celle
/// de la meilleure conduite dont la réussite est d'au moins « passe_sure.pari », il joue cette conduite. Aucune valeur de réglage propre : la comparaison est sans marge.
///
/// À VALIDER PAR RAPHAËL : (1) 0,5 s (5e centile de la loi réelle, un championnat, préprint) ; (2) R274 et R275 réutilisent « avance.distance_libre » (4 m, R260) et « passe_sure.pari » (0,7, R235) : changer l'un
/// de ces réglages change les deux règles ; (3) R275 est sans source chiffrée ; (4) les deux règles remplacent une passe par une conduite : elles font avancer le porteur, jamais reculer.
/// </summary>
public sealed partial class DecisionDesJoueurs
{
    /// <summary>Les interrupteurs du lot 52, tels que le moteur les règle. Éteints dans le jeu.</summary>
    public InterrupteursDuLot52 Lot52 { get; init; } = InterrupteursDuLot52.Eteints;

    // La valeur de donnees/reglages/agents.json, demandée règle allumée ou non.
    private double _regardDureeMin;

    private void DemanderLesReglagesDuLot52(LecteurDeReglages reglages)
    {
        _regardDureeMin = reglages.Demander("regard.duree_min");
        if (!(_regardDureeMin >= 0.0))
            throw LecteurDeReglages.MauvaisReglage("regard.duree_min", "une durée en secondes, positive ou nulle : R274, le porteur libre qui garde le ballon depuis moins longtemps ne le lâche pas (0 : la règle ne fait rien)");
    }

    /// <summary>L'option retenue est une passe que le porteur de cette scène joue vraiment comme une passe (pas le centre de l'ailier de R223).</summary>
    private bool EstUnePasseDeChamp(Scene s, NoteDOption o) =>
        (o.Option == OptionPasseAuSol || o.Option == OptionPasseLobee) && !EstUnCentreDeLAilier(s, o.U, o.V);

    /// <summary>Aucun adversaire (gardien compris) à « avance.distance_libre » ou moins du porteur : la même lecture que R260.</summary>
    private bool LePorteurEstLibre(Scene s)
    {
        double? plusProche = PlusProcheAdversaire(s, s.U, s.V);
        return plusProche == null || !(plusProche.Value < _avanceDistanceLibre);
    }

    /// <summary>La conduite la mieux notée dont la réussite est d'au moins « passe_sure.pari » (même choix que R260), avec son rang dans la liste des options ; rien sans telle conduite.</summary>
    private (NoteDOption Conduite, int Rang)? LaConduiteSure(List<NoteDOption> options)
    {
        (NoteDOption, int)? conduite = null;
        for (int i = 0; i < options.Count; i++)
        {
            NoteDOption o = options[i];
            if (!(o.Option is OptionConduiteBut or OptionConduiteDroite or OptionConduiteGauche or OptionConduiteAile) || !(o.Reussite >= _passeSurePari)) continue;
            if (conduite == null || o.Note > conduite.Value.Item1.Note) conduite = (o, i);
        }
        return conduite;
    }

    /// <summary>
    /// R274 : la conduite que le porteur libre joue à la place de la passe qu'il allait lâcher aussitôt, ou rien. « retenue » : l'option que R49 ou une règle précédente retient ; « possession » : les pas
    /// écoulés depuis l'obtention du ballon.
    /// </summary>
    private NoteDOption? LePorteurLibreRegarde(Scene s, List<NoteDOption> options, NoteDOption? retenue, long possession)
    {
        if (!Lot52.LePorteurLibreRegarde || retenue == null) return null;
        if (s.Gardien || s.Remise != null) return null;
        if (!EstUnePasseDeChamp(s, retenue)) return null;
        if (!(possession * DureeDuPas < _regardDureeMin)) return null;
        if (!LePorteurEstLibre(s)) return null;
        return LaConduiteSure(options)?.Conduite;
    }

    /// <summary>
    /// R275 : la conduite que le porteur libre joue à la place d'une passe dont le lieu d'arrivée ne vaut pas plus que celui de sa conduite, ou rien. « details » est au même rang que « options » ; sans la valeur
    /// de l'une des deux options (valeur du jeu éteinte), rien ne change.
    /// </summary>
    private NoteDOption? LaPasseQuiNeRapporteRienResteDansLePied(Scene s, List<NoteDOption> options, List<DetailDOption>? details, NoteDOption? retenue)
    {
        if (!Lot52.LaPasseQuiNeRapporteRienResteDansLePied || retenue == null || details == null) return null;
        if (s.Gardien || s.Remise != null) return null;
        if (!EstUnePasseDeChamp(s, retenue)) return null;
        if (!LePorteurEstLibre(s)) return null;
        int rangDeLaPasse = options.IndexOf(retenue);
        if (rangDeLaPasse < 0 || details[rangDeLaPasse].Valeur is not { } valeurDeLaPasse) return null;
        if (LaConduiteSure(options) is not { } sure) return null;
        if (details[sure.Rang].Valeur is not { } valeurDeLaConduite) return null;
        return valeurDeLaPasse.Q <= valeurDeLaConduite.Q ? sure.Conduite : null;
    }
}
