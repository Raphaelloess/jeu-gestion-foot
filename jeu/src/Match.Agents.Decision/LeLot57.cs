using Jeu.Match.Agents.Etat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// Lot 57 (2026-12-31), ÉTEINT PAR DÉFAUT (<see cref="InterrupteursDuLot57"/>) : éteint, le moteur redonne ses empreintes d'avant, au bit près. Un interrupteur n'éteint que sa règle. Aucune des deux règles ne tire
/// de hasard : R284 ne change que le seuil d'un tacle que R80 teste déjà ; R285 ne change que la cible du désigné qui cadre.
///
/// Le diagnostic (jeu/LISEZMOI.md, « Le lot 57 » ; programme specs/moteur-de-match/calculs/pression_sur_le_porteur_lot_57.py ; graines 1 à 4 de la configuration G, sorties qualite/balayage/2026-12-23/lot-57-*).
/// Jugement de Raphaël (27/12) : « le 9 bleu ne se fait jamais presser et remonte le terrain trop facilement malgré 3 adversaires autour ». Mesuré sur G : un adversaire de devant à 3 m ou moins du porteur est
/// dépassé (il se retrouve derrière lui en 1,5 s) sans qu'aucun duel au sol n'ait lieu dans presque tous les cas, et la moitié de ces dépassements se font à 1,5 m ou moins, la portée du tacle (« tacle.distance ») :
/// le défenseur est au contact et ne tente rien, parce que R228 (« tacle_mesure.seuil » 0,7) ne l'autorise qu'à une chance estimée de 0,7 (de face, avec 2 m/s de vitesse en plus ; jamais de côté), le réglage
/// qui a ramené les tacles de 44 à 16 par équipe et par match, et que le désigné retarde (R102) tant qu'il n'est pas couvert ou dernier.
///
/// R284, LE DÉFENSEUR DE DEVANT ENGAGE LE PORTEUR QUI AVANCE SUR LUI. Le comportement reproduit (recherche/tactique/05-jeu-de-tete-tacle-compensation.md, T1 et T2 : « retarder puis engager » ; un partenaire qui couvre
/// donne « greater confidence to commit » ; recherche/tactique/13-defenseur-dans-sa-surface.md, F1 : le défenseur ne tacle que quand il ne peut plus reculer, avec le « jockeying » qui retarde) : quand le défenseur est
/// couvert ou dernier (R102, inchangé) et qu'il tient le porteur DEVANT lui, c'est-à-dire que le porteur court à « axe.vitesse_min » ou plus et que le défenseur est du côté où il va (produit scalaire positif), le test de
/// R80 se fait avec « engage.seuil » à la place de la base de R228 (le « moins l'agressivité » reste). Ce n'est pas un tacle de plus partout : le porteur qui ne court pas, ou dont le défenseur est derrière lui ou sur
/// le côté, garde le seuil de R228. S'applique au désigné (R75) et au second défenseur de R263, qui passent tous deux par R80.
///
/// R285, LE DÉSIGNÉ CADRE SUR LA TRAJECTOIRE DU PORTEUR QUI AVANCE. Le comportement reproduit (recherche/tactique/13, F1 : « jockeying » = des mouvements « to force the dribbler to move in a way that they do not want
/// to », qui empêche le porteur d'avancer ou le pousse vers la touche ; recherche/tactique/05, T2 ; recherche/tactique/08, sujet 1 : se placer entre le ballon et le but) : le désigné qui cadre (R76) vise le point à
/// « defense.distance_cadrage » du porteur sur la ligne qui va au centre de son but ; quand le porteur court à « axe.vitesse_min » ou plus dans une direction qui fait au plus « trajectoire.angle_max » avec cette
/// ligne, il vise le point à la même distance sur la direction de la course du porteur, c'est-à-dire sur son chemin : le porteur qui veut passer doit le dribbler (R47, R271) ou le contourner. Rien ne change en zone de
/// danger (R98), pour la coupe de ligne (R102) ni pour le motif, qui reste « cadrage ».
///
/// À VALIDER PAR RAPHAËL : (1) « engage.seuil » 0,5 (point L57-1 : sans source chiffrée ; la base de R80 avant R228, à pile ou face ; à 0,6 la règle ne déclenchait rien dans les scènes essayées) ; (2) « trajectoire.angle_max » 60° (point L57-2 : sans source chiffrée) ;
/// (3) R284 relève le nombre de tacles de R228, calibré sur les 15 à 18 tentatives réelles : à lire avec la mesure du lot, sans cible.
/// </summary>
public sealed partial class DecisionDesJoueurs
{
    /// <summary>Les interrupteurs du lot 57, tels que le moteur les règle. Éteints dans le jeu.</summary>
    public InterrupteursDuLot57 Lot57 { get; init; } = InterrupteursDuLot57.Eteints;

    // Les valeurs de donnees/reglages/agents.json, demandées règles allumées ou non.
    private double _engageSeuil, _trajectoireCosinusMax;

    private void DemanderLesReglagesDuLot57(LecteurDeReglages reglages)
    {
        _engageSeuil = reglages.Demander("engage.seuil");
        if (!(_engageSeuil >= 0.0 && _engageSeuil <= 1.0))
            throw LecteurDeReglages.MauvaisReglage("engage.seuil", "une part de 0 à 1 : R284, la chance estimée à partir de laquelle le défenseur couvert tacle le porteur qui avance sur lui (à la place de « tacle_mesure.seuil » ; 0 : il tacle toujours)");
        double angle = reglages.Demander("trajectoire.angle_max");
        if (!(angle >= 0.0 && angle <= 180.0))
            throw LecteurDeReglages.MauvaisReglage("trajectoire.angle_max", "un angle en degrés, de 0 à 180 : R285, l'écart au plus entre la course du porteur et la ligne qui va au but du défenseur pour que celui-ci se place sur sa trajectoire (0 : seulement dans l'axe du but ; 180 : toujours)");
        _trajectoireCosinusMax = Maths.Cosinus(angle * Maths.Pi / 180.0);
    }

    /// <summary>
    /// R284 : vrai quand la règle est allumée, que le porteur court à « axe.vitesse_min » ou plus et que le défenseur est du côté où il va (produit scalaire de sa vitesse et du vecteur porteur → défenseur positif).
    /// </summary>
    private bool LePorteurAvanceSurLeDefenseur(JoueurVu defenseur, JoueurVu porteur)
    {
        if (!Lot57.LeDefenseurDeDevantEngage) return false;
        if (!(Distance(0.0, 0.0, porteur.Vx, porteur.Vy) >= _axeVitesseMin)) return false;
        return (defenseur.X - porteur.X) * porteur.Vx + (defenseur.Y - porteur.Y) * porteur.Vy > 0.0;
    }

    /// <summary>
    /// R285 : le point où le désigné qui cadre se place, sur la trajectoire du porteur, à « defense.distance_cadrage » de lui, ou rien (règle éteinte, porteur plus lent que « axe.vitesse_min », course à plus de
    /// « trajectoire.angle_max » de la ligne qui va au centre du but du défenseur, porteur à moins de « defense.distance_cadrage » de ce but).
    /// </summary>
    private (double X, double Y)? PointDeCadrageSurLaTrajectoire(PhotoDeLInstant photo, JoueurVu defenseur, JoueurVu porteur)
    {
        if (!Lot57.LeDefenseurCadreSurLaTrajectoire) return null;
        double vitesse = Distance(0.0, 0.0, porteur.Vx, porteur.Vy);
        if (!(vitesse >= _axeVitesseMin) || !(vitesse > 0.0)) return null;
        double butX = -photo.SensDe(defenseur.Equipe) * _longueur / 2.0;
        double gx = butX - porteur.X, gy = -porteur.Y;
        double g = Maths.Racine(gx * gx + gy * gy);
        if (!(g > _d.DistanceCadrage)) return null;
        if (!((porteur.Vx * gx + porteur.Vy * gy) / (vitesse * g) >= _trajectoireCosinusMax)) return null;
        return (porteur.X + _d.DistanceCadrage * porteur.Vx / vitesse, porteur.Y + _d.DistanceCadrage * porteur.Vy / vitesse);
    }
}
