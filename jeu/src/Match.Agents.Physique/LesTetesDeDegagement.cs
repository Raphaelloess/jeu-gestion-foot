using Jeu.Match.Agents.Etat;
using Jeu.Match.Contrat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Physique;

/// <summary>
/// Lot 34, R243 « la tête de dégagement n'est pas à vitesse fixe » (2026-12-26), ÉTEINTE PAR DÉFAUT (<see cref="InterrupteursDuLot34"/>) :
/// éteinte, le moteur redonne ses empreintes d'avant, au bit près.
///
/// CE QUE LA RÈGLE REPRODUIT. Un défenseur qui dégage un ballon de la tête l'envoie haut, long et large (recherche/tactique/05-jeu-de-tete-
/// tacle-compensation.md, source H1 : « plus haut que les adversaires, plus large que l'axe, plus loin du but ») ; la vitesse du ballon
/// dépend de la vitesse à laquelle il arrive et de l'élan du joueur, la direction est dispersée de plus de 30 degrés, et le ballon finit
/// souvent en touche ou derrière la ligne de fond. Le moteur faisait autrement : toute tête de dégagement partait à « duel_aerien.vitesse_tete »
/// (8,0 m/s), quelle que soit la vitesse d'arrivée (de 0 à 15 m/s) et l'élan, et retombait à une distance fixée (« duel_aerien.distance_degagement »).
/// Mesure (graines 1 à 4, configuration plus13, programme specs/moteur-de-match/calculs/tetes_de_degagement.py ; jeu/LISEZMOI.md, « Le lot 34 ») :
/// 61 têtes de dégagement, vitesse de sortie 8,0 m/s avec un écart-type de 0,0 ; 2 sorties du terrain sur 61.
///
/// LA RÈGLE (le choix de la direction moyenne ne change pas : R111, ou R224 dans un duel ; aucun tirage de plus, le z de la tête est celui d'avant) :
/// 1. LA VITESSE HORIZONTALE de départ : v = borner(« tetes.vitesse_min » + « tetes.part_arrivee » × vitesse horizontale du ballon à l'arrivée
///    + « tetes.part_elan » × vitesse du joueur au contact ; « tetes.vitesse_min » ; « tetes.vitesse_max »).
/// 2. LA VITESSE VERTICALE est « tetes.vitesse_verticale » (le ballon part haut) : le ballon retombe donc à v × T de la tête, T étant son temps
///    de vol (de la hauteur du contact h0 au sol) ; un dégagement plus rapide va plus loin, et peut franchir la touche ou la ligne de fond.
/// 3. LA DISPERSION d'un dégagement joué sans duel passe de « duel_aerien.erreur_angle » à « tetes.erreur_angle » (z × cet angle) ; celle d'un
///    dégagement disputé reste « sorties.tete_erreur_angle » (R224).
/// </summary>
public sealed partial class PhysiqueDuPas
{
    /// <summary>Les interrupteurs du lot 34, tels que le moteur les règle. Éteints dans le jeu.</summary>
    public InterrupteursDuLot34 Lot34 { get; init; } = InterrupteursDuLot34.Eteints;

    // R243 : les valeurs de donnees/reglages/agents.json, demandées règle allumée ou non.
    private double _tetesVitesseMin, _tetesPartArrivee, _tetesPartElan, _tetesVitesseMax, _tetesVitesseVerticale, _tetesErreurAngle;

    private void DemanderLesReglagesDesTetesDeDegagement(LecteurDeReglages r)
    {
        _tetesVitesseMin = r.Demander("tetes.vitesse_min");
        if (!(_tetesVitesseMin > 0.0))
            throw MauvaisReglage("tetes.vitesse_min", _tetesVitesseMin, "une vitesse en mètres par seconde, strictement positive : la vitesse horizontale d'une tête de dégagement qui part d'un ballon arrivé à l'arrêt par un joueur à l'arrêt (R243)");
        _tetesPartArrivee = r.Demander("tetes.part_arrivee");
        if (!(_tetesPartArrivee >= 0.0 && _tetesPartArrivee <= 2.0))
            throw MauvaisReglage("tetes.part_arrivee", _tetesPartArrivee, "un nombre de 0 à 2 : la part de la vitesse horizontale d'arrivée du ballon qui s'ajoute à la vitesse d'une tête de dégagement (R243)");
        _tetesPartElan = r.Demander("tetes.part_elan");
        if (!(_tetesPartElan >= 0.0 && _tetesPartElan <= 3.0))
            throw MauvaisReglage("tetes.part_elan", _tetesPartElan, "un nombre de 0 à 3 : la part de la vitesse du joueur au contact qui s'ajoute à la vitesse d'une tête de dégagement (R243)");
        _tetesVitesseMax = r.Demander("tetes.vitesse_max");
        if (!(_tetesVitesseMax >= _tetesVitesseMin))
            throw MauvaisReglage("tetes.vitesse_max", _tetesVitesseMax, "une vitesse en mètres par seconde, au moins égale à « tetes.vitesse_min » : la vitesse horizontale qu'une tête de dégagement ne dépasse jamais (R243)");
        _tetesVitesseVerticale = r.Demander("tetes.vitesse_verticale");
        if (!(_tetesVitesseVerticale > 0.0))
            throw MauvaisReglage("tetes.vitesse_verticale", _tetesVitesseVerticale, "une vitesse en mètres par seconde, strictement positive : la vitesse verticale d'une tête de dégagement, qui fixe sa hauteur et son temps de vol (R243)");
        _tetesErreurAngle = r.Demander("tetes.erreur_angle");
        if (!(_tetesErreurAngle >= 0.0 && _tetesErreurAngle <= 180.0))
            throw MauvaisReglage("tetes.erreur_angle", _tetesErreurAngle, "un angle de 0 à 180 degrés : l'écart-type de l'erreur de direction d'un dégagement de la tête joué sans duel (R243)");
    }

    /// <summary>
    /// R243, 1 : la vitesse horizontale (m/s) d'une tête de dégagement : vitesse_min + part_arrivee × arrivée + part_elan × élan, bornée à
    /// [vitesse_min ; vitesse_max]. « arrivee » : la vitesse horizontale du ballon avant le contact ; « elan » : la vitesse du joueur au contact.
    /// </summary>
    public static double VitesseDeLaTeteDeDegagement(double arrivee, double elan, double vitesseMin, double partArrivee, double partElan, double vitesseMax) =>
        Maths.Borner(vitesseMin + partArrivee * arrivee + partElan * elan, vitesseMin, vitesseMax);

    /// <summary>R243, 2 : le temps de vol (s) d'un ballon lancé de la hauteur h0 (m) avec la vitesse verticale vz (m/s) jusqu'à son retour à 0 m.</summary>
    public static double TempsDeVolDuDegagement(double h0, double vz, double gravite) => (vz + Maths.Racine(vz * vz + 2.0 * gravite * h0)) / gravite;

    /// <summary>
    /// R243 : lance le ballon dans la direction (rx ; ry) (unité, erreur comprise) avec la vitesse de la règle. Rend le point de chute avant
    /// l'erreur de direction (dx ; dy, unité), pour la ligne « tete » : au bout du temps de vol, à la vitesse de départ.
    /// </summary>
    public (double X, double Y) LancerLeDegagementDeLaTete(EtatDuMatch etat, JoueurSurLeTerrain j, double cx, double cy, double h0, double vbx, double vby, double dx, double dy, double rx, double ry)
    {
        double arrivee = Maths.Racine(vbx * vbx + vby * vby);
        double elan = Maths.Racine(j.Vx * j.Vx + j.Vy * j.Vy);
        double v = VitesseDeLaTeteDeDegagement(arrivee, elan, _tetesVitesseMin, _tetesPartArrivee, _tetesPartElan, _tetesVitesseMax);
        double vol = TempsDeVolDuDegagement(h0, _tetesVitesseVerticale, _gravite);
        BallonSurLeTerrain b = etat.Ballon;
        b.Hauteur = h0;
        b.Vx = v * rx;
        b.Vy = v * ry;
        b.Vz = _tetesVitesseVerticale;
        return (cx + v * vol * dx, cy + v * vol * dy);
    }
}
