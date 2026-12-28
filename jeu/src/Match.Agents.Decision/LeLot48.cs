using Jeu.Match.Agents.Etat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// Lot 48 (2026-12-28), ÉTEINT PAR DÉFAUT (<see cref="InterrupteursDuLot48"/>) : éteint, le moteur redonne ses empreintes d'avant, au bit près. Un interrupteur n'éteint que sa règle.
/// Aucune des deux règles ne tire de hasard : elles refusent une option et jouent la mieux notée des autres (même mécanisme que R266 et R267, lot 47).
///
/// Le diagnostic (jeu/LISEZMOI.md, « Le lot 48 » ; programmes entrees_dans_la_zone_lot_48.py, entonnoir_lot_48.py, passes_vers_la_zone_lot_48.py, origine_des_centres_lot_48.py ;
/// graines 1 à 4 de la configuration d'ensemble + R246 + R252 + R258 + R260 + R261, contre Wyscout ouvert 2017-18, 1 826 matchs ; sorties dans qualite/balayage/2026-12-23/lot-48-*.txt).
/// Le moteur entre dans la zone de moins de 25 m 44,25 fois par équipe et par match (réel 22,28 ; ×1,99). La ligne défensive et la compacité du bloc ne sont PAS la cause (ligne des quatre à
/// 18 à 23 m de sa ligne de but quand le ballon est à 25-45 m du but ; bloc de 25,6 m sur 40 m, la Coupe du monde 2022 en bloc médian : 22,5 à 29,1 m sur 39,6 m) ; la précision des passes
/// vers l'avant dans la ceinture de 25 à 45 m est celle du réel (75,6 % contre 75,1 % ; 78,4 % contre 78,6 %) : c'est le nombre de passes vers l'avant (centres compris) qui paraissait trop grand, lecture corrigée au lot 49 : l'écart est dans le tiers défensif.
///
/// R268, LE CENTRE PART DE PRÈS. Le comportement reproduit : l'ailier va chercher la zone proche de la ligne de but avant de centrer ou de servir un retrait (recherche/tactique/14-decision-de-centrer.md,
/// fait 3 : la distance à la ligne de but est le facteur le plus fort du choix de centrer, coefficient -0,125 par mètre ; recherche/tactique/15-conduite-de-l-ailier.md). Mesuré : le centre réel
/// part en médiane de 11,5 m de la ligne de but (quartiles 6,3 et 21,0 m ; 90 % à moins de 27,3 m ; 16,06 centres par équipe et par match) ; le centre du moteur en médiane de 26,5 m (premier décile
/// 17,0 m ; 60 % à plus de 25 m ; 31,25 centres). La règle : quand le ballon que le porteur allait jouer est un centre ou une passe vers la surface adverse partie de l'aile du dernier tiers (le test de
/// R223, sans son interrupteur) et que le porteur est à plus de « centre_proche.distance_max » de la ligne de but, il joue la mieux notée des autres options (R234, qui fait filer l'ailier le long de la
/// touche, joue juste avant). « centre_proche.distance_max » est le 90e centile de la mesure réelle (27,3 m), une borne observée dans le réel, pas un réglage tourné pour un score.
///
/// R269, PAS D'ENTRÉE SUR UN RECEVEUR MARQUÉ. Le comportement reproduit : on n'entre pas dans la surface en jouant dans les pieds d'un partenaire collé à son adversaire. HYPOTHÈSE (point L48-2) : ni
/// le réel ni la recherche ne donnent la distance du marqueur à la réception ; le repère est celui de Driblab pour le passeur (une passe est sous pression si un défenseur est à moins de 2 m :
/// recherche/statistiques/04-passes-controles-choix.md, P13), étendu au receveur. Mesuré (graines 1 à 4, lot-48-receveurs-marques-base-1-4.txt) : les passes au sol et lobées qui entrent dans la zone vers un receveur à 2 m ou moins d'un adversaire sont 4,00
/// par équipe et par match (9,8 % des passes d'entrée), reçues 75,0 % du temps contre 67,2 % pour l'ensemble des passes d'entrée : la mesure ne montre PAS qu'elles soient moins réussies, la règle vient du comportement attendu, pas d'un écart chiffré. La règle : le porteur à « entree_marquee.zone » du but adverse ou plus ne joue pas une passe au sol ou lobée dont le point visé est à
/// moins de « entree_marquee.zone » du but quand l'adversaire le plus proche du receveur (gardien compris, comme les notes du porteur) est à « entree_marquee.rayon » ou moins ; il joue la mieux notée des autres options.
/// Le centre de l'ailier n'est pas visé (R268 le traite). Le jeu seulement : ni remise, ni gardien.
/// </summary>
public sealed partial class DecisionDesJoueurs
{
    /// <summary>Les interrupteurs du lot 48, tels que le moteur les règle. Éteints dans le jeu.</summary>
    public InterrupteursDuLot48 Lot48 { get; init; } = InterrupteursDuLot48.Eteints;

    // Les valeurs de donnees/reglages/agents.json, demandées règles allumées ou non.
    private double _centreProcheDistanceMax, _entreeMarqueeZone, _entreeMarqueeRayon;

    private void DemanderLesReglagesDuLot48(LecteurDeReglages reglages)
    {
        _centreProcheDistanceMax = reglages.Demander("centre_proche.distance_max");
        if (!(_centreProcheDistanceMax > 0.0))
            throw LecteurDeReglages.MauvaisReglage("centre_proche.distance_max", "une distance en mètres, strictement positive : R268, l'ailier ne centre pas de plus loin de la ligne de but");
        _entreeMarqueeZone = reglages.Demander("entree_marquee.zone");
        if (!(_entreeMarqueeZone > 0.0))
            throw LecteurDeReglages.MauvaisReglage("entree_marquee.zone", "une distance en mètres, strictement positive : R269 ne vaut que pour une passe qui entre dans cette distance du but adverse");
        _entreeMarqueeRayon = reglages.Demander("entree_marquee.rayon");
        if (!(_entreeMarqueeRayon >= 0.0))
            throw LecteurDeReglages.MauvaisReglage("entree_marquee.rayon", "une distance en mètres, positive ou nulle : le receveur dont l'adversaire est à cette distance ou moins est marqué (R269)");
    }

    /// <summary>
    /// R268 et R269 : l'option que le porteur joue à la place de celle qu'il allait jouer (« candidate » : celle que R49 ou une règle précédente retient), ou rien : règles éteintes, candidate qui n'est pas refusée,
    /// ou aucune autre option. Le jeu seulement : ni remise, ni gardien.
    /// </summary>
    private NoteDOption? LEntreeQuiNeSeJoueQuePourLeBruitEstRefusee(Scene s, List<NoteDOption> options, NoteDOption? candidate)
    {
        if (!(Lot48.LeCentreDePres || Lot48.PasDEntreeSurUnReceveurMarque) || candidate == null) return null;
        if (s.Gardien || s.Remise != null) return null;
        if (!EntreeRefusee(s, candidate)) return null;
        NoteDOption? autre = null;
        foreach (NoteDOption o in options)
        {
            if (EntreeRefusee(s, o)) continue;
            if (autre == null || o.Note > autre.Note) autre = o;
        }
        return autre;
    }

    /// <summary>R268 ou R269 refuse cette option pour le porteur de la scène.</summary>
    private bool EntreeRefusee(Scene s, NoteDOption o)
    {
        if (Lot48.LeCentreDePres && (o.Option is OptionCentre or OptionPasseAuSol or OptionPasseLobee)
            && CentreDeLAilier(s.U, s.V, o.U, o.V, _longueur, _p.CentreLargeurMin) && _longueur - s.U > _centreProcheDistanceMax) return true;
        if (Lot48.PasDEntreeSurUnReceveurMarque && o.Option is OptionPasseAuSol or OptionPasseLobee && o.Partenaire is int vise
            && !CentreDeLAilier(s.U, s.V, o.U, o.V, _longueur, _p.CentreLargeurMin)
            && Distance(s.U, s.V, _longueur, 0.0) >= _entreeMarqueeZone && Distance(o.U, o.V, _longueur, 0.0) < _entreeMarqueeZone)
        {
            foreach ((JoueurVu j, double ju, double jv) in s.Partenaires)
            {
                if (j.Numero != vise) continue;
                double plusProche = double.PositiveInfinity;
                foreach ((double au, double av, _) in s.Adversaires)
                {
                    double d = Distance(au, av, ju, jv);
                    if (d < plusProche) plusProche = d;
                }
                return plusProche <= _entreeMarqueeRayon;
            }
        }
        return false;
    }
}
