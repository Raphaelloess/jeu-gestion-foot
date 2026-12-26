using Jeu.Match.Agents.Etat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Physique;

/// <summary>
/// LOT 23, « les sorties de la défense » (R224, 2026-12-25 ; consigne du CTO, pas encore de fichier dans specs/).
/// Éteinte dans le jeu (<see cref="InterrupteursDuLot23"/>) : le moteur redonne alors ses empreintes d'avant.
///
/// LE COMPORTEMENT REPRODUIT : la défense ne renvoie pas tout proprement dans le terrain. Un défenseur qui joue le ballon
/// de la tête avec un adversaire au duel ne choisit pas où il part : il le renvoie d'où il vient, et le ballon finit
/// souvent en touche ou derrière sa ligne de but (corner). Un gardien garde dans ses mains le tir lent qui arrive près
/// de lui ; celui qu'il ne peut pas garder, il le pousse sur le côté, pas devant son but. Dans le vrai football, une
/// équipe obtient 4,7 à 5,4 corners par match (recherche/statistiques/05-reperes-fiche-d-arret.md) ; leur origine (tête,
/// tir contré, arrêt) et la part des arrêts captés n'ont pas de source publiée (même fiche : « non trouvé »).
///
/// LE CONSTAT (jeu/LISEZMOI.md, « Le lot 23 » ; specs/moteur-de-match/calculs/sorties_de_la_defense.py, graines 1 à 4 de
/// la configuration de référence) : 79 dégagements de la tête, dont 25 en duel : tous partent loin du but et vers la
/// touche (R111), aucun ne sort derrière la ligne de but. 19 arrêts : 2 captés, 17 repoussés, alors que les tirs arrêtés
/// vont de 15 à 23 m/s. 0,25 corner par équipe et par match.
///
/// LA RÈGLE :
/// 1. LE DÉGAGEMENT DE LA TÊTE DISPUTÉ. Une tête de dégagement (R110 : dans sa zone de danger) jouée dans un DUEL aérien
///    (R85 : un adversaire de champ est dans « duel_aerien.rayon ») ne suit plus la direction de R111 (« loin du but » et
///    « large » à parts égales). Le défenseur renvoie le ballon D'OÙ IL VIENT (recherche/tactique/05-jeu-de-tete-tacle-
///    compensation.md, source H2 : « clear back the way the ball came ») : la direction opposée à la vitesse au sol du
///    ballon au contact, tournée de z × « sorties.tete_erreur_angle » degrés au lieu de z × « duel_aerien.erreur_angle ».
///    Ballon tombé droit (vitesse au sol nulle) : vers la touche la plus proche (w de R111). Le vol ne change pas (lobé,
///    « duel_aerien.vitesse_tete », retombée à « duel_aerien.distance_degagement »). Un long ballon repart donc vers
///    l'avant ; un centre repart vers l'aile d'où il vient, et un corner vers son coin : avec la dispersion, ce ballon-là
///    recule souvent vers la ligne de but et sort (corner, R203) ou file en touche. Une tête de dégagement SANS duel
///    garde R111 : le défenseur seul choisit (même fiche, source H1 : haut, large, loin).
/// 2. L'ARRÊT CAPTÉ. Pour un arrêt fait au-delà des bras (R204 : Δ &gt; r0, e = (Δ − r0) / (C − r0), de 0 près du corps à 1 au
///    bout du plongeon), le gardien garde le ballon si e ≤ la part captée, qui dépend de la vitesse v du tir : 1 si
///    v ≤ « sorties.vitesse_captee », 0 si v ≥ « sorties.vitesse_repoussee », et entre les deux
///    (vitesse_repoussee − v) / (vitesse_repoussee − vitesse_captee). Sinon il le repousse (R204). Sans effet sans R204
///    (tout est alors capté).
/// 3. LE BALLON REPOUSSÉ PART SUR LE CÔTÉ. R204 le renvoie à 1 en largeur pour (2e − 1) en profondeur vers la ligne de
///    but : négatif quand e &lt; 0,5, le ballon revient alors vers le terrain, devant le but. Règle allumée, la profondeur
///    est e : de 0 (le long de la ligne de but, vers le côté) à 1 (à 45°, derrière la ligne). Le côté, la vitesse
///    (« arret.part_vitesse »), la garde du poteau (R204, 5 : jamais de but par le gardien) ne changent pas.
///
/// CE QUI NE CHANGE PAS : qui gagne le duel aérien, la hauteur et le pas de la tête, la remise de la tête (R86), la tête
/// au but (R206) ; quels tirs sont arrêtés (R135, R202) ; le tir contré (R55, R217). LE HASARD : aucun tirage de plus
/// (la tête emploie le z déjà tiré ; l'arrêt n'en tire pas).
///
/// LECTURES À VALIDER PAR RAPHAËL (la consigne ne les tranche pas) :
/// - « sous pression » se lit « dans un duel aérien » (R85) ; un défenseur seul sous le ballon dégage comme avant ;
/// - « vers le côté et vers l'arrière, avec dispersion » : écrit « d'où vient le ballon, avec dispersion ». Mesuré : 24
///   des 25 têtes de dégagement disputées se jouent sur un long ballon, dans l'axe, à 15 à 24 m de la ligne de but ;
///   « le côté » essayé d'abord (2026-12-25) les envoyait 12 fois sur 17 vers leur propre surface, jamais dehors. Pour un
///   centre, « d'où il vient » EST le côté, et la dispersion (45°) l'envoie vers l'arrière ;
/// - un dégagement de la tête disputé peut finir dans son propre but (aucune garde n'est ajoutée) : le vol lobé passe
///   au-dessus de la barre sauf en fin de course ;
/// - « repoussé vers le côté plutôt que vers l'axe devant lui » : mesuré, le ballon repoussé partait déjà vers la touche
///   17 fois sur 17 (R204), mais revenait vers le terrain 11 fois sur 17 ; la règle 3 ne change que cette profondeur. Un
///   ballon relâché devant le but (le rebond que l'attaquant reprend) n'existe donc plus, règle allumée.
/// </summary>
public sealed partial class PhysiqueDuPas
{
    /// <summary>L'interrupteur du lot 23 (R224), tel que le moteur le règle. Éteint dans le jeu.</summary>
    public InterrupteursDuLot23 Lot23 { get; init; } = InterrupteursDuLot23.Eteints;

    // R224 : les trois valeurs de donnees/reglages/agents.json, demandées règle allumée ou non.
    private double _sortiesTeteErreurAngle, _sortiesVitesseCaptee, _sortiesVitesseRepoussee;

    private void DemanderLesReglagesDesSortiesDeLaDefense(LecteurDeReglages r)
    {
        _sortiesTeteErreurAngle = r.Demander("sorties.tete_erreur_angle");
        if (!(_sortiesTeteErreurAngle >= 0.0 && _sortiesTeteErreurAngle <= 180.0))
            throw MauvaisReglage("sorties.tete_erreur_angle", _sortiesTeteErreurAngle, "un angle de 0 à 180 degrés : l'écart-type de l'erreur de direction d'un dégagement de la tête joué dans un duel (R224)");
        _sortiesVitesseCaptee = r.Demander("sorties.vitesse_captee");
        if (!(_sortiesVitesseCaptee >= 0.0))
            throw MauvaisReglage("sorties.vitesse_captee", _sortiesVitesseCaptee, "une vitesse en mètres par seconde, positive ou nulle : jusqu'à elle, le gardien garde dans ses mains tout tir qu'il arrête (R224)");
        _sortiesVitesseRepoussee = r.Demander("sorties.vitesse_repoussee");
        if (!(_sortiesVitesseRepoussee >= _sortiesVitesseCaptee))
            throw MauvaisReglage("sorties.vitesse_repoussee", _sortiesVitesseRepoussee, "une vitesse en mètres par seconde, au moins égale à « sorties.vitesse_captee » : à partir d'elle, le gardien ne garde dans ses mains que le tir qui arrive dans ses bras (R224)");
    }

    /// <summary>
    /// R224, 1, la direction moyenne dans le repère du terrain, vecteur unité : l'opposé de la vitesse au sol du ballon au
    /// contact (il repart d'où il vient). Vitesse au sol nulle : vers la touche la plus proche, (0 ; w) du repère de
    /// l'équipe, w de R111 (+1 si vC &gt; 0, −1 si vC &lt; 0, +1 si vC = 0), ramené au terrain.
    /// </summary>
    public static (double X, double Y) DirectionDuDegagementDispute(int sens, double cy, double vitesseX, double vitesseY)
    {
        double norme = Maths.Racine(vitesseX * vitesseX + vitesseY * vitesseY);
        if (norme > 0.0) return (-vitesseX / norme, -vitesseY / norme);
        double v = -sens * cy;
        return (0.0, -sens * (v < 0.0 ? -1.0 : 1.0));
    }

    /// <summary>
    /// R224, 1 : le dégagement de la tête joué dans un duel. Le même vol que R111 (lobé de la hauteur du contact, à
    /// « duel_aerien.vitesse_tete », retombée à « duel_aerien.distance_degagement » de C), dans la direction d'où vient
    /// le ballon, tournée de z × « sorties.tete_erreur_angle » degrés. Rend le point de chute D avant l'erreur.
    /// </summary>
    private (double X, double Y) DegagerDeLaTeteDisputee(EtatDuMatch etat, JoueurSurLeTerrain j, double cx, double cy, double h0, double vbx, double vby, double z)
    {
        (double dx, double dy) = DirectionDuDegagementDispute(SensDe(j.Equipe), cy, vbx, vby);
        (double rx, double ry) = Tourner(dx, dy, z * _sortiesTeteErreurAngle);
        // Lot 34 (R243, éteinte dans le jeu) : même direction, vitesse selon l'arrivée et l'élan (LesTetesDeDegagement.cs).
        if (Lot34.TetesDeDegagement) return LancerLeDegagementDeLaTete(etat, j, cx, cy, h0, vbx, vby, dx, dy, rx, ry);
        double duree = _distanceDegagement / _vitesseTete;
        BallonSurLeTerrain b = etat.Ballon;
        b.Hauteur = h0;
        b.Vx = _vitesseTete * rx;
        b.Vy = _vitesseTete * ry;
        b.Vz = _gravite * duree / 2.0 - h0 / duree;
        return (cx + _distanceDegagement * dx, cy + _distanceDegagement * dy);
    }

    /// <summary>
    /// R224, 2 : la part captée d'un tir de vitesse « vitesse » (m/s) : le gardien garde le ballon si e, sa place entre ses
    /// bras (0) et le bout de son plongeon (1), ne la dépasse pas. 1 jusqu'à « sorties.vitesse_captee », 0 à partir de
    /// « sorties.vitesse_repoussee », droite entre les deux.
    /// </summary>
    public double PartCaptee(double vitesse)
    {
        if (vitesse <= _sortiesVitesseCaptee) return 1.0;
        if (vitesse >= _sortiesVitesseRepoussee) return 0.0;
        return (_sortiesVitesseRepoussee - vitesse) / (_sortiesVitesseRepoussee - _sortiesVitesseCaptee);
    }

    /// <summary>
    /// R224, 3 : la part de profondeur (vers la ligne de but, pour 1 en largeur) du ballon repoussé, e étant sa place
    /// entre les bras (0) et le bout du plongeon (1). Éteinte : 2e − 1 (R204 : il revient vers le terrain quand e &lt; 0,5).
    /// Allumée : e (jamais vers le terrain).
    /// </summary>
    public double ProfondeurDuRepousse(double e) => Lot23.SortiesDeLaDefense ? e : 2.0 * e - 1.0;

    /// <summary>R224, 2 : vrai si la règle est allumée et si cet arrêt fait au-delà des bras (e de R204) est capté quand même.</summary>
    private bool CapteAuDelaDesBras(double e, double vitesseDuTir) => Lot23.SortiesDeLaDefense && e <= PartCaptee(vitesseDuTir);
}
