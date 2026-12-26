using Jeu.Match.Agents.Etat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// Lot 26, R230 « les tirs de loin du porteur libre » (2026-12-25), ÉTEINTE PAR DÉFAUT (<see cref="InterrupteursDuLot26"/>) :
/// éteinte, le moteur redonne ses empreintes d'avant, au bit près. Sa jumelle R229 (le gardien de près bloque) est dans
/// Etat/ModeleDuTir.cs : un interrupteur n'éteint que sa règle.
///
/// CE QUE LA RÈGLE REPRODUIT. Dans le vrai football un quart des tirs partent de 25 m ou plus du but (Wyscout ouvert,
/// 41 880 tirs de cinq championnats, 2017-18 : recherche/statistiques/09c-wyscout-tirs-par-distance.md) ; le tir hors de la
/// surface est un choix de repli, surtout de milieux de terrain, qui vient quand l'espace devant le tireur est libre (fiche
/// recherche/tactique/06, S1, S2, S4 : « surtout des milieux », « quand l'espace devant le tireur est libre et que la surface
/// est encombrée »). Un tir de cette distance se perd presque toujours (2,1 % de buts) : on le tente parce qu'il est possible,
/// pas parce qu'il vaut mieux que la passe. SANS SOURCE : la chance de le tenter à chaque décision (point L26-2) ; la
/// distance de 25 m est celle de la bande de la fiche 09c (point L26-1).
///
/// LE DIAGNOSTIC (jeu/LISEZMOI.md, « Le lot 26 ») : sur les graines 1 à 20, 5 % des tirs seulement partent de 25 m ou plus.
/// La note du tir, comme R113 (« il y croit », condition d), lit la chance du modèle du tir : à 25 m et plus, avec la
/// dispersion de match (« tir.coefficient_dispersion_match ») et un gardien qui couvre ses poteaux, elle vaut 0,000 à 0,046
/// (graine 3 : 106 décisions de porteurs libres entre 25 et 35 m, aucun tir). Un porteur qui juge un tir d'après sa seule
/// chance de but ne tire donc jamais de là, alors que les vrais joueurs tirent.
///
/// LA RÈGLE, allumée. À une décision du porteur, il retient le tir, quelle que soit la note des autres options, si tout est
/// vrai : (a) c'est un joueur de champ, dans le jeu (pas une remise) ; (b) le tir est évalué (le ballon est à « tir.distance_max »
/// ou moins du centre du but : R40) ; (c) il est à « tir_loin.distance_min » ou plus de ce centre ; (d) il a de l'espace : sa
/// pression (R35) vaut exactement 0 ; (e) un tirage U du flux « decision » est plus petit que p. Le tirage n'est fait que si
/// (a) à (d) sont vraies : un porteur qui ne remplit pas les conditions ne consomme rien.
/// p = « tir_loin.probabilite » × (0,5 + n(tir)) × (1 + « tir_loin.part_reglage » × (s(cran du curseur tir du rôle) +
/// s(consigne tirs_de_loin))), bornée de 0 à 1. Un tireur adroit tente plus, un rôle et une consigne qui demandent de tirer
/// aussi (cran 1 à 5, s de −1 à +1) : chaque réglage de l'éditeur tactique a ici son mécanisme.
///
/// CE QUI NE CHANGE PAS : R113 (un tir de repli plus près), la note du tir, la visée et la vitesse (R134, le modèle du tir),
/// le gardien, la Physique. Le geste porte « repli » = « oui » (le tir est pris faute de mieux, comme R113).
///
/// À VALIDER PAR RAPHAËL : (1) la chance de tenter (« tir_loin.probabilite ») est étalonnée sur la part des tirs de 25 m et plus
/// de la fiche 09c, pas tirée d'une source sur la décision ; (2) la lecture « de l'espace » : aucun adversaire de champ à
/// « pression.rayon » ou moins ; elle ne regarde ni la ligne de passe vers l'avant ni la fermeture de la conduite.
/// </summary>
public sealed partial class DecisionDesJoueurs
{
    /// <summary>
    /// Les interrupteurs du lot 26, tels que le moteur les règle. Éteints dans le jeu. R229 règle le modèle du tir de la
    /// Décision (la chance que le tireur estime) ; R230 est lue ici.
    /// </summary>
    public InterrupteursDuLot26 Lot26
    {
        get => _lot26;
        init
        {
            _lot26 = value;
            value.Regler(_modeleDuTir);
        }
    }
    private readonly InterrupteursDuLot26 _lot26 = InterrupteursDuLot26.Eteints;

    // R230 : les trois valeurs de donnees/reglages/agents.json, demandées règle allumée ou non.
    private double _tirLoinDistanceMin, _tirLoinProbabilite, _tirLoinPartReglage;

    private void DemanderLesReglagesDuLot26(LecteurDeReglages reglages)
    {
        _tirLoinDistanceMin = reglages.Demander("tir_loin.distance_min");
        if (!(_tirLoinDistanceMin >= 0.0))
            throw LecteurDeReglages.MauvaisReglage("tir_loin.distance_min", "une distance en mètres, positive ou nulle : le porteur libre tente un tir de loin à partir de cette distance du centre du but (R230)");
        _tirLoinProbabilite = reglages.Demander("tir_loin.probabilite");
        if (!(_tirLoinProbabilite >= 0.0 && _tirLoinProbabilite <= 1.0))
            throw LecteurDeReglages.MauvaisReglage("tir_loin.probabilite", "une chance de 0 à 1 : la chance qu'un porteur libre, à tir moyen et rôle neutre, tente un tir de loin à une décision (R230)");
        _tirLoinPartReglage = reglages.Demander("tir_loin.part_reglage");
        if (!(_tirLoinPartReglage >= 0.0 && _tirLoinPartReglage <= 0.5))
            throw LecteurDeReglages.MauvaisReglage("tir_loin.part_reglage", "une part de 0 à 0,5 : ce que pèse chacun des deux réglages de l'éditeur (curseur tir du rôle, consigne tirs_de_loin) sur la chance de tenter (R230)");
    }

    /// <summary>
    /// R230 (e), la chance de tenter : « probabilite » × (0,5 + n(tir)) × (1 + « partReglage » × (sCran + sConsigne)), bornée de 0 à 1.
    /// n(tir) est l'attribut tir sur 0 à 1 ; sCran et sConsigne sont les s des deux réglages de l'éditeur, de −1 à +1.
    /// </summary>
    public static double ChanceDuTirDeLoin(double probabilite, double partReglage, double nTir, double sCran, double sConsigne)
    {
        double p = probabilite * (0.5 + nTir) * (1.0 + partReglage * (sCran + sConsigne));
        return Maths.Borner(p, 0.0, 1.0);
    }

    /// <summary>
    /// R230 : le porteur tente-t-il un tir de loin à cette décision ? Les conditions (a) à (d) d'abord, sans rien tirer ; puis le
    /// tirage (e), le seul du flux « decision » que la règle consomme. Sans flux (les notes des tests), jamais.
    /// </summary>
    private bool TirDeLoinDuPorteurLibre(Scene s, List<NoteDOption> options, Hasard? flux)
    {
        if (!_lot26.TirsDeLoin || flux == null || s.Gardien || s.Remise != null) return false;
        if (!options.Exists(o => o.Option == OptionTir)) return false;
        if (s.Pression != 0.0) return false;
        if (Distance(s.U, s.V, _longueur, 0.0) < _tirLoinDistanceMin) return false;
        // R247 (lot 37) : le tir de loin est un repli, la surface est encombrée ; aucun tirage sinon.
        if (!LaSurfaceEstEncombree(s)) return false;
        double chance = ChanceDuTirDeLoin(_tirLoinProbabilite, _tirLoinPartReglage, N(s, "tir"),
            TactiqueDeLEquipe.S(Cran(s, "tir")), TactiqueDeLEquipe.S(s.Equipe.Tactique.Consigne("dernier_tiers", "tirs_de_loin")));
        return flux.Unite() < chance;
    }
}
