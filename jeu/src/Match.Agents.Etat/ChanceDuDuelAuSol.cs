using Jeu.Noyau;

namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Ce que R83 calcule sur l'état du pas, avant tout tirage : la chance du défenseur, l'angle a (+1 de face, 0 de côté,
/// −1 de dos) et l'écart de vitesse e. L'angle sert aussi à la faute (R82 : « de dos », a = −1).
/// </summary>
public sealed record EstimationDuDuel(double ChanceDuDefenseur, int Angle, double EcartDeVitesse)
{
    /// <summary>
    /// Lot « jeu ouvert » (R182, R183) : P_sit, la chance de la SITUATION : la formule de R83 sans le terme des attributs
    /// (base, angle, vitesse, bornes). À attributs égaux (tacle du défenseur = dribble du porteur), c'est la chance du
    /// défenseur, au bit près (le terme retiré vaut zéro). Calculée toujours, lue seulement quand R182 ou R183 est allumée.
    /// </summary>
    public double ChanceDeLaSituation { get; init; }

    /// <summary>
    /// Lot « jeu ouvert » (R183) : ρ = (1 − Pdef) / (1 − P_sit), le retard de celui qui tacle : 1 à attributs égaux, plus de
    /// 1 pour le défenseur dominé, moins de 1 pour le dominant. P_sit = 1 : ρ = 1 (la spécification le dit).
    /// </summary>
    public double Rho => ChanceDeLaSituation < 1.0 ? (1.0 - ChanceDuDefenseur) / (1.0 - ChanceDeLaSituation) : 1.0;

    public const int DeFace = +1, DeCote = 0, DeDos = -1;
}

/// <summary>
/// R83, la chance du défenseur dans un duel au sol : UN SEUL EXEMPLAIRE de la formule (plan technique, détail de 2.3a
/// à 2.3c, point 4). La Physique s'en sert pour tirer l'issue du duel (tâche 2.3a) ; la Décision s'en servira pour
/// estimer la chance avant de tacler (R80, tâche 2.3c). Elle vit ici, dans l'état commun, parce que la Décision n'a pas
/// le droit d'appeler la Physique. Aucun tirage, aucune lecture de la tactique : tout se lit dans la photo de l'instant.
///
/// Pdef = bornerP(duel_sol.base + duel_sol.poids_attributs × (n(tacle) du défenseur − n(dribble) du porteur)
///                + duel_sol.poids_angle × a + duel_sol.poids_vitesse × e).
/// - a : φ est l'angle entre la direction de jeu du porteur (sa vitesse si elle dépasse duel_sol.vitesse_direction,
///   sinon la direction qui va de lui au centre du but adverse, Notations) et la direction qui va du porteur au
///   défenseur. a = +1 si φ ≤ duel_sol.angle_face (bornes comprises du côté écrit), 0 si φ ≤ duel_sol.angle_dos,
///   −1 au-delà. Positions confondues : a = 0 (précision du 2026-12-11).
/// - e = borner((vitesse du défenseur − vitesse du porteur) / duel_sol.ecart_vitesse, −1, 1), vitesses sans signe.
/// Le « porteur » est celui qui tient le ballon ; le « défenseur », l'autre joueur du duel, qu'il tacle ou qu'il soit dribblé.
/// </summary>
public sealed class ChanceDuDuelAuSol
{
    /// <summary>Les valeurs de réglage que la formule demande, dans l'ordre où elle les demande.</summary>
    public static readonly IReadOnlyList<string> ReglagesLus = new[]
    {
        "duel_sol.base", "duel_sol.poids_attributs", "duel_sol.poids_angle", "duel_sol.angle_face", "duel_sol.angle_dos",
        "duel_sol.poids_vitesse", "duel_sol.ecart_vitesse", "duel_sol.vitesse_direction",
        "bornes.probabilite_min", "bornes.probabilite_max",
    };

    private readonly double _base, _poidsAttributs, _poidsAngle, _poidsVitesse, _ecartVitesse, _vitesseDirection;
    private readonly double _cosFace, _cosDos;
    private readonly double _probabiliteMin, _probabiliteMax;

    /// <summary>Les valeurs se demandent ici, à la mise en place, avant l'en-tête. Celles avec lesquelles la formule n'a pas de sens arrêtent le match avant de jouer.</summary>
    public ChanceDuDuelAuSol(LecteurDeReglages r)
    {
        _base = r.Demander("duel_sol.base");
        _poidsAttributs = r.Demander("duel_sol.poids_attributs");
        _poidsAngle = r.Demander("duel_sol.poids_angle");
        double angleFace = r.Demander("duel_sol.angle_face");
        double angleDos = r.Demander("duel_sol.angle_dos");
        _poidsVitesse = r.Demander("duel_sol.poids_vitesse");
        _ecartVitesse = r.Demander("duel_sol.ecart_vitesse");
        _vitesseDirection = r.Demander("duel_sol.vitesse_direction");
        _probabiliteMin = r.Demander("bornes.probabilite_min");
        _probabiliteMax = r.Demander("bornes.probabilite_max");

        foreach ((string nom, double v) in new[] { ("duel_sol.base", _base), ("duel_sol.poids_attributs", _poidsAttributs), ("duel_sol.poids_angle", _poidsAngle), ("duel_sol.poids_vitesse", _poidsVitesse) })
            if (!double.IsFinite(v)) throw LecteurDeReglages.MauvaisReglage(nom, "un nombre (R83)");
        if (!(angleFace >= 0.0 && angleFace <= 180.0))
            throw LecteurDeReglages.MauvaisReglage("duel_sol.angle_face", "un angle en degrés de 0 à 180 : jusqu'à cet angle, le défenseur est « de face » (R83)");
        if (!(angleDos >= angleFace && angleDos <= 180.0))
            throw LecteurDeReglages.MauvaisReglage("duel_sol.angle_dos", "un angle en degrés de duel_sol.angle_face à 180 : au-delà, le défenseur est « de dos » (R83)");
        if (!(_ecartVitesse > 0.0))
            throw LecteurDeReglages.MauvaisReglage("duel_sol.ecart_vitesse", "un nombre de mètres par seconde plus grand que zéro : l'écart de vitesse est divisé par cette valeur (R83)");
        if (!(_vitesseDirection >= 0.0))
            throw LecteurDeReglages.MauvaisReglage("duel_sol.vitesse_direction", "un nombre de mètres par seconde, positif ou nul (R83)");
        if (!(_probabiliteMin >= 0.0 && _probabiliteMin <= _probabiliteMax && _probabiliteMax <= 1.0))
            throw LecteurDeReglages.MauvaisReglage("bornes.probabilite_max", "une part de bornes.probabilite_min à 1 (bornerP)");
        // L'angle se compare par son cosinus : « φ ≤ angle » vaut « cos φ ≥ cos angle » pour des angles de 0 à 180 degrés.
        // Aucune fonction inverse n'est nécessaire, et le cosinus du Noyau donne le même dernier chiffre partout.
        _cosFace = Maths.Cosinus(angleFace * Maths.Pi / 180.0);
        _cosDos = Maths.Cosinus(angleDos * Maths.Pi / 180.0);
    }

    /// <summary>
    /// R83 sur la photo de l'instant. « porteur » tient le ballon, « defenseur » est l'adversaire du duel. Les niveaux
    /// d'attribut sont ceux de la photo (écarts de la situation compris).
    /// </summary>
    public EstimationDuDuel Estimer(PhotoDeLInstant photo, JoueurVu porteur, JoueurVu defenseur)
    {
        int a = Angle(photo, porteur, defenseur);
        double vitesseDefenseur = Maths.Racine(defenseur.Vx * defenseur.Vx + defenseur.Vy * defenseur.Vy);
        double vitessePorteur = Maths.Racine(porteur.Vx * porteur.Vx + porteur.Vy * porteur.Vy);
        double e = Maths.Borner((vitesseDefenseur - vitessePorteur) / _ecartVitesse, -1.0, 1.0);
        double attributs = defenseur.Attribut("tacle") / 100.0 - porteur.Attribut("dribble") / 100.0;
        double p = Maths.Borner(_base + _poidsAttributs * attributs + _poidsAngle * a + _poidsVitesse * e, _probabiliteMin, _probabiliteMax);
        // Lot « jeu ouvert » (R182, R183) : la même formule sans le terme des attributs, dans le même ordre d'addition.
        double situation = Maths.Borner(_base + _poidsAngle * a + _poidsVitesse * e, _probabiliteMin, _probabiliteMax);
        return new EstimationDuDuel(p, a, e) { ChanceDeLaSituation = situation };
    }

    /// <summary>R83, l'angle a : +1 de face, 0 de côté, −1 de dos, lu sur les positions et la vitesse du porteur dans la photo.</summary>
    private int Angle(PhotoDeLInstant photo, JoueurVu porteur, JoueurVu defenseur)
    {
        double versX = defenseur.X - porteur.X, versY = defenseur.Y - porteur.Y;
        double vers = Maths.Racine(versX * versX + versY * versY);
        if (!(vers > 0.0)) return EstimationDuDuel.DeCote;

        double jeuX, jeuY;
        double vitesse = Maths.Racine(porteur.Vx * porteur.Vx + porteur.Vy * porteur.Vy);
        if (vitesse > _vitesseDirection)
        {
            jeuX = porteur.Vx;
            jeuY = porteur.Vy;
        }
        else
        {
            // Notations, « Direction du but adverse » : du porteur au centre du but adverse, pas l'axe u.
            jeuX = photo.SensDe(porteur.Equipe) * photo.Longueur / 2.0 - porteur.X;
            jeuY = -porteur.Y;
        }
        double jeu = Maths.Racine(jeuX * jeuX + jeuY * jeuY);
        // Porteur posé sur le centre du but adverse, à l'arrêt : il n'a pas de direction de jeu. Aucune règle ne le dit ;
        // le cas ne se produit pas sur un terrain (le porteur serait sur la ligne de but). « De côté », comme des positions confondues.
        if (!(jeu > 0.0)) return EstimationDuDuel.DeCote;
        double cosinus = (jeuX * versX + jeuY * versY) / (jeu * vers);
        if (cosinus >= _cosFace) return EstimationDuDuel.DeFace;
        if (cosinus >= _cosDos) return EstimationDuDuel.DeCote;
        return EstimationDuDuel.DeDos;
    }
}
