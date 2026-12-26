using Jeu.Match.Agents.Etat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// Lot 28 (2026-12-26), ÉTEINT PAR DÉFAUT (<see cref="InterrupteursDuLot28"/>) : éteint, le moteur redonne ses empreintes d'avant,
/// au bit près. Un interrupteur n'éteint que sa règle.
///
/// R233, LA PRESSION DE CONSTRUCTION. Le comportement reproduit : l'équipe qui défend ne laisse pas l'adversaire construire à son
/// aise ; le défenseur qui voit partir la passe vers un receveur qui construit dans sa moitié part dès la frappe et arrive à la
/// réception ou juste après, au premier contrôle (fiche recherche/tactique/02, D3, D7, D10 : un joueur qui voit la passe partir
/// la ferme, il presse sur un déclencheur, dont le mauvais ou le premier contrôle ; fiche 08, sujet 4 ; CIES n° 93 : un joueur
/// de champ subit 9,2 pressions fortes par match, un milieu 12 à 16, soit environ une réception sur cinq ; recherche/statistiques/04).
/// Aucune source ne chiffre ce délai : la marge est SANS SOURCE (point L28-1).
/// Le constat (jeu/LISEZMOI.md, « Le lot 28 ») : R126 ne retient un défenseur que s'il est « à temps », c'est-à-dire s'il arrive
/// avant la première décision du receveur (k_J ≤ k_W + « controle.delai », 2 pas). Une passe vole 1 s environ : un défenseur à
/// plus de 5 à 6 m de W n'est jamais retenu, personne n'est désigné pendant le vol, et la désignation ne naît qu'à la réception ;
/// à la frappe l'adversaire le plus proche du receveur est à 9,6 m en moyenne au milieu de terrain, à l'arrivée à 7,2 m, en
/// placement ou en « ombre » (il ferme une ligne, pas le receveur), et le receveur joue sans pression. Le rayon de sortie
/// (8 m) n'est presque jamais la condition qui retient : c'est le temps.
/// LA RÈGLE, allumée : dans la condition (i) de R126.1 (« à temps »), quand le point de rencontre W du ballon et du receveur est
/// dans la moitié de terrain de l'équipe qui construit (u ≤ la moitié de la longueur, repère de cette équipe), le défenseur peut
/// arriver « pression_construction.marge_temps » pas après la limite de R126 : k_J ≤ k_W + « controle.delai » + la marge. Il le
/// ferme pendant le vol et le presse à la réception, au lieu de partir à la réception. Le rayon de sortie (condition (ii), réglé
/// par le curseur « effort_pressing »), R119 et R123 (iii) ne changent pas ; le choix du défenseur et la décision de presser ou
/// de cadrer (R127) non plus. Sans effet sans R126.
///
/// R234, L'AILIER JUSQU'À LA LIGNE. Le comportement reproduit : un joueur large qui a de l'espace devant lui dans le dernier
/// tiers file le long de la touche jusqu'à la zone de la ligne de but, d'où il centre ou donne en retrait (fiche
/// recherche/tactique/15, « Ce que ça implique », 1 : « espace devant et défenseur en face → conduire », « ligne de but proche et
/// partenaires dans la surface → centrer » ; fiche 14, fait 3 : plus le porteur est près de la ligne de but, plus il centre,
/// coefficient −0,125 par mètre, le facteur le plus fort ; fait 12, récit d'ailiers qui vont moins souvent jusqu'à la ligne).
/// Aucune source ne chiffre la part de ces courses : la règle dit le geste, pas sa fréquence. Le constat : 3 centres sur 100
/// partent de moins de 10 m de la ligne de but ; le joueur large temporise à une décision sur deux (la note de l'attente, 0,07 à
/// 0,14, bat toujours celle d'une conduite, 0,03 à 0,04) puis lobe vers la surface de 28 m.
/// LA RÈGLE, allumée. À une décision du porteur, il retient la conduite le long de la touche (R147) à la place de ce qu'il
/// avait retenu quand ce geste était l'attente, le centre ou une passe vers la surface (un ballon que le joueur large envoie de
/// loin, R223), et que tout est vrai : (a) c'est un joueur de champ, dans le jeu (pas une remise), et l'option « conduite_aile »
/// est notée (R147 allumée) ; (b) l'option que R49 retient est la temporisation, l'option « centre », ou une passe, au sol ou
/// lobée, dont le point visé est dans la surface adverse (le test de R223, sans son interrupteur) : une passe vers un partenaire
/// hors de la surface, un tir, un dribble, une autre conduite l'emportent comme avant ; (c) il est large (|v| ≥
/// « centre.largeur_min ») et plus loin de la ligne de but que « debordement.zone » (la zone d'où l'on centre : il ne la dépasse
/// pas), dans le dernier tiers ; (d) sa pression (R35) vaut 0 ; (e) le couloir est libre : aucun adversaire de champ plus
/// avancé que lui, à moins de « ailes.liberte_min » (R222) du segment de sa conduite ; (f) le curseur « conduite » de son rôle
/// n'est pas au cran le plus bas (un rôle qui interdit de conduire attend). Aucun tirage. Pourquoi l'attente seule ne suffit pas
/// (essai du 2026-12-26, quatre graines) : après quelques pas de conduite, la passe lobée vers la surface reprend l'avantage (sa
/// note monte quand il approche) et la conduite s'arrête à 1,8 m de gain en moyenne ; le joueur n'arrive jamais dans la zone.
///
/// À VALIDER PAR RAPHAËL : (1) « debordement.zone » (10 m) est la valeur de la consigne du CTO, pas une mesure ; (2) le facteur
/// de R233 est SANS SOURCE ; (3) R234 remplace l'attente, le centre et la passe vers la surface, pas les autres options (un partenaire démarqué hors de la surface, un tir, un dribble) ;
/// (4) la moitié de terrain comme zone de construction est une lecture, pas une mesure (la fiche 02 ne chiffre pas la hauteur du pressing).
/// </summary>
public sealed partial class DecisionDesJoueurs
{
    /// <summary>Les interrupteurs du lot 28, tels que le moteur les règle. Éteints dans le jeu.</summary>
    public InterrupteursDuLot28 Lot28 { get; init; } = InterrupteursDuLot28.Eteints;

    // R233 et R234 : les deux valeurs de donnees/reglages/agents.json, demandées règles allumées ou non.
    private long _constructionMargeTemps;
    private double _debordementZone;

    private void DemanderLesReglagesDuLot28(LecteurDeReglages reglages)
    {
        double marge = reglages.Demander("pression_construction.marge_temps");
        if (!(marge >= 0.0) || marge != Maths.Arrondir(marge))
            throw LecteurDeReglages.MauvaisReglage("pression_construction.marge_temps", "un nombre entier de pas, positif ou nul : ce dont le défenseur peut arriver après la limite « à temps » de R126 quand le receveur construit dans sa moitié (R233)");
        _constructionMargeTemps = Maths.Arrondir(marge);
        _debordementZone = reglages.Demander("debordement.zone");
        if (!(_debordementZone >= 0.0))
            throw LecteurDeReglages.MauvaisReglage("debordement.zone", "une distance en mètres, positive ou nulle : le joueur large file le long de la touche jusqu'à cette distance de la ligne de but (R234)");
    }

    /// <summary>
    /// R233 : la marge, en pas, que R126.1 (i) ajoute à « k_W + controle.delai » pour ce receveur : « pression_construction.marge_temps »
    /// quand W est dans la moitié de terrain de l'équipe qui construit, 0 sinon et règle éteinte (R126 comme avant).
    /// </summary>
    private long MargeDeConstruction(PhotoDeLInstant photo, PasseAttendue p) =>
        Lot28.PressionDeConstruction && EnZoneDeConstruction(photo.SensDe(p.Receveur.Equipe), p.Wx) ? _constructionMargeTemps : 0L;

    /// <summary>R233 : la place x du terrain est dans la moitié de l'équipe qui construit (sens : celui de cette équipe) ; le milieu compris.</summary>
    public bool EnZoneDeConstruction(int sens, double x) => U(sens, x) <= _longueur / 2.0;

    /// <summary>
    /// R234 : l'option que le porteur retient à la place de la temporisation, ou rien. « meilleure » : l'option que R49 retient.
    /// </summary>
    private NoteDOption? LAilierDeborde(Scene s, List<NoteDOption> options, NoteDOption? meilleure)
    {
        if (!Lot28.AilierJusquALaLigne || meilleure == null) return null;
        bool versLaSurface = meilleure.Option is OptionPasseAuSol or OptionPasseLobee && CentreDeLAilier(s.U, s.V, meilleure.U, meilleure.V, _longueur, _p.CentreLargeurMin);
        if (meilleure.Option != OptionTemporisation && meilleure.Option != OptionCentre && !versLaSurface) return null;
        if (s.Gardien || s.Remise != null || s.Pression != 0.0) return null;
        if (!(Maths.Absolu(s.V) >= _p.CentreLargeurMin)) return null;
        double ligne = _longueur - s.U;
        if (!(ligne > _debordementZone) || !(ligne <= _longueur / 3.0)) return null;
        if (Cran(s, "conduite") <= 1) return null;
        NoteDOption? aile = options.Find(o => o.Option == OptionConduiteAile);
        if (aile == null) return null;
        // (e) : le couloir est libre, du porteur au point de sa conduite.
        foreach ((double au, double av, bool gardien) in s.Adversaires)
        {
            if (gardien || au < s.U) continue;
            (double qu, double qv) = PointDeLaConduiteLePlusProche(s.U, s.V, aile.U, aile.V, au, av);
            if (Distance(au, av, qu, qv) < _ailesLiberteMin) return null;
        }
        return aile;
    }

    /// <summary>Le point du segment [A ; B] le plus proche de P, dans le repère de l'équipe.</summary>
    private static (double U, double V) PointDeLaConduiteLePlusProche(double au, double av, double bu, double bv, double pu, double pv)
    {
        double du = bu - au, dv = bv - av, n = du * du + dv * dv;
        if (!(n > 0.0)) return (au, av);
        double t = Maths.Borner(((pu - au) * du + (pv - av) * dv) / n, 0.0, 1.0);
        return (au + t * du, av + t * dv);
    }
}
