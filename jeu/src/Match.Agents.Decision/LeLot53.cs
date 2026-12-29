using Jeu.Match.Agents.Etat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// Lot 53 (2026-12-29), ÉTEINT PAR DÉFAUT (<see cref="InterrupteursDuLot53"/>) : éteint, le moteur redonne ses empreintes d'avant, au bit près. Un interrupteur n'éteint que sa règle. Aucune des deux règles
/// ne tire de hasard : elles ne changent que le choix, sur des notes qui restent les mêmes.
///
/// Le diagnostic (jeu/LISEZMOI.md, « Le lot 53 » ; programme specs/moteur-de-match/calculs/arrets_du_porteur_lot_53.py ; graine 1 de la configuration d'ensemble n°2, F ; sorties
/// qualite/balayage/2026-12-23/lot-53-*). Jugement de Raphaël (27 et 29/12, trois vidéos) : « les joueurs s'arrêtent avec le ballon ou avancent très très lentement ». Mesuré : le porteur de champ court à
/// 3,45 m/s pour une croisière de 5,6 m/s. (1) Les 41 arrêts d'au moins 1 s sont tous des temporisations ; l'adversaire le plus proche est à 2,0 m (médiane) ; aucune temporisation n'est choisie avec un adversaire à
/// 4 m ou plus (R260, dans F) : l'hypothèse « le porteur s'arrête alors que personne ne le presse » est fausse. Mais l'attente se répète : 313 attentes, dont 114 d'au moins deux décisions de suite et jusqu'à
/// sept (3,5 s). (2) La première conduite qui suit un contrôle demande un virage de 90° ou plus au cap du receveur dans la moitié des cas (178 sur 350 ; il courait vers le ballon, pas vers l'avant) ;
/// la vitesse du porteur tombe de 4,1 m/s avant le contrôle à 2,9 m/s 0,3 s après et ne remonte à 3,5 m/s qu'au bout de 1,1 s (à 2,0 m/s environ pendant plus d'une demi-seconde après un virage de 90° ou plus). Pour une conduite
/// prise à 3 m/s ou plus, un virage de 90° ou plus est rare (58 cas sur 1 410, 4 %) mais coûteux : la vitesse moyenne de la demi-seconde qui suit est de 3,2 m/s (90 à 135°) et de 1,8 m/s (135° et plus) contre 5,3 m/s sous 20° :
/// c'est la loi de R7 et R8 (l'écart de vitesse se rattrape à l'accélération maximale), et la Physique n'est pas en cause.
///
/// R276, L'ATTENTE NE DURE PAS. Le comportement reproduit (hypothèse, point L53-1 : aucune source ne chiffre la durée d'une protection du ballon sur place) : le joueur qui temporise attend une passe ou un
/// appel ; il le fait un instant, pas trois secondes devant un défenseur qui ne le tacle pas (la possession individuelle réelle dure 2,49 s en moyenne : recherche/statistiques/08, fait 1). Règle : en jeu
/// (ni remise, ni gardien), quand l'option retenue est la temporisation et que le porteur vient d'enchaîner « attente.duree_max » secondes de décisions de temporisation (une décision d'attente vaut
/// « decision.periode » pas), il joue la mieux notée des autres options. Aucun tirage.
///
/// R277, LE PORTEUR LANCÉ GARDE SON CAP. Le comportement reproduit (hypothèse, points L53-2 et L53-3 ; le vrai football : un joueur lancé ne se retourne pas à pleine course quand une autre direction lui convient, il
/// continue et arrondit) : en jeu (ni remise, ni gardien), quand l'option retenue est une conduite, que le porteur court à « elan.vitesse_min » ou plus et que la direction de cette conduite fait avec son
/// cap un angle d'au moins « elan.virage_max », il joue la conduite la mieux notée dont la réussite est d'au moins « passe_sure.pari » et dont l'angle est plus petit ; sans telle conduite, rien ne change.
///
/// À VALIDER PAR RAPHAËL : (1) 1 s d'attente au plus (L53-1) ; (2) 3 m/s et 90° (L53-2 et L53-3 : mesurés sur le moteur, pas sur le réel) ; (3) R277 réutilise « passe_sure.pari » (0,7, R235) ; (4) les deux
/// règles ne rendent pas le porteur plus rapide à elles seules : la vitesse de croisière (« conduite.part_vitesse » 0,8) est un réglage de `design-equilibrage` (voir le LISEZMOI, « Le lot 53 »).
/// </summary>
public sealed partial class DecisionDesJoueurs
{
    /// <summary>Les interrupteurs du lot 53, tels que le moteur les règle. Éteints dans le jeu.</summary>
    public InterrupteursDuLot53 Lot53 { get; init; } = InterrupteursDuLot53.Eteints;

    // Les valeurs de donnees/reglages/agents.json, demandées règles allumées ou non.
    private double _attenteDureeMax, _elanVitesseMin, _elanCosinusDuVirageMax;

    // Les décisions de temporisation que le porteur vient d'enchaîner (R276) : à qui, à quelle durée de possession a eu lieu la dernière, et combien de suite. Rien de tout cela ne se lit règle éteinte.
    private string? _attenteEquipe;
    private int _attenteNumero;
    private long _attentePossession;
    private int _attenteSuite;

    private void DemanderLesReglagesDuLot53(LecteurDeReglages reglages)
    {
        _attenteDureeMax = reglages.Demander("attente.duree_max");
        if (!(_attenteDureeMax >= 0.0))
            throw LecteurDeReglages.MauvaisReglage("attente.duree_max", "une durée en secondes, positive ou nulle : R276, le porteur qui vient d'attendre cette durée de suite joue une autre option (0 : il n'attend jamais)");
        _elanVitesseMin = reglages.Demander("elan.vitesse_min");
        if (!(_elanVitesseMin >= 0.0))
            throw LecteurDeReglages.MauvaisReglage("elan.vitesse_min", "une vitesse en mètres par seconde, positive ou nulle : R277, le porteur qui court à cette vitesse ou plus garde son cap");
        double virage = reglages.Demander("elan.virage_max");
        if (!(virage >= 0.0 && virage <= 180.0))
            throw LecteurDeReglages.MauvaisReglage("elan.virage_max", "un angle de 0 à 180 degrés : R277, un virage de cet angle ou plus entre le cap du porteur et sa conduite est évité quand une autre conduite sûre en demande moins");
        _elanCosinusDuVirageMax = Maths.Cosinus(virage * DegresEnRadians);
    }

    /// <summary>Le nombre de décisions de temporisation que ce porteur vient d'enchaîner, à sa décision de durée de possession « possession » ; 0 s'il n'a pas attendu à sa décision d'avant.</summary>
    private int AttentesDeSuite(Scene s, long possession) =>
        _attenteEquipe == s.Porteur.Equipe && _attenteNumero == s.Porteur.Numero && possession == _attentePossession + _p.Periode ? _attenteSuite : 0;

    /// <summary>R276 : à la fin d'une décision de jeu, ce que le porteur a choisi (l'attente ou autre chose) ; la suite d'attentes repart de zéro à tout autre choix. Règle éteinte : rien n'est gardé.</summary>
    private void NoterLAttente(Scene s, long possession, NoteDOption? choisie)
    {
        if (!Lot53.LAttenteNeDureQuUnTemps) return;
        _attenteSuite = choisie != null && choisie.Option == OptionTemporisation ? AttentesDeSuite(s, possession) + 1 : 0;
        _attenteEquipe = s.Porteur.Equipe;
        _attenteNumero = s.Porteur.Numero;
        _attentePossession = possession;
    }

    /// <summary>
    /// R276 : l'option que le porteur joue à la place d'une attente de plus, ou rien : règle éteinte, option retenue qui n'est pas la temporisation, remise ou gardien, attente pas assez longue, ou aucune autre
    /// option. « retenue » : l'option que R49 ou une règle précédente retient ; « possession » : les pas écoulés depuis l'obtention du ballon.
    /// </summary>
    private NoteDOption? LAttenteNeDureQuUnTempsRefuse(Scene s, List<NoteDOption> options, NoteDOption? retenue, long possession)
    {
        if (!Lot53.LAttenteNeDureQuUnTemps || retenue == null || retenue.Option != OptionTemporisation) return null;
        if (s.Gardien || s.Remise != null) return null;
        if (!(AttentesDeSuite(s, possession) * _p.Periode * DureeDuPas >= _attenteDureeMax)) return null;
        NoteDOption? autre = null;
        foreach (NoteDOption o in options)
            if (o.Option != OptionTemporisation && (autre == null || o.Note > autre.Note)) autre = o;
        return autre;
    }

    /// <summary>Le cosinus de l'angle entre le cap du porteur (sa vitesse sur la photo) et la direction de la conduite « o » ; rien si la conduite ne bouge pas.</summary>
    private static double? CosinusDuVirage(Scene s, NoteDOption o, double vitesse)
    {
        double dx = s.Sens * (o.U - s.U), dy = -s.Sens * (o.V - s.V);
        double longueur = Maths.Racine(dx * dx + dy * dy);
        if (!(longueur > 0.0)) return null;
        return (dx * s.Porteur.Vx + dy * s.Porteur.Vy) / (longueur * vitesse);
    }

    /// <summary>
    /// R277 : la conduite que le porteur lancé joue à la place de celle qui lui demande un demi-tour, ou rien : règle éteinte, option retenue qui n'est pas une conduite, remise ou gardien, porteur trop lent,
    /// virage de la conduite retenue plus petit que « elan.virage_max », ou aucune conduite sûre qui en demande moins.
    /// </summary>
    private NoteDOption? LePorteurLanceGardeSonCapChoisit(Scene s, List<NoteDOption> options, NoteDOption? retenue)
    {
        if (!Lot53.LePorteurLanceGardeSonCap || retenue == null) return null;
        if (s.Gardien || s.Remise != null) return null;
        if (!(retenue.Option is OptionConduiteBut or OptionConduiteDroite or OptionConduiteGauche or OptionConduiteAile)) return null;
        double vitesse = Maths.Racine(s.Porteur.Vx * s.Porteur.Vx + s.Porteur.Vy * s.Porteur.Vy);
        if (!(vitesse >= _elanVitesseMin) || !(vitesse > 0.0)) return null;
        if (CosinusDuVirage(s, retenue, vitesse) is not { } cosinusRetenue || cosinusRetenue > _elanCosinusDuVirageMax) return null;
        NoteDOption? meilleure = null;
        foreach (NoteDOption o in options)
        {
            if (!(o.Option is OptionConduiteBut or OptionConduiteDroite or OptionConduiteGauche or OptionConduiteAile) || !(o.Reussite >= _passeSurePari)) continue;
            if (!(CosinusDuVirage(s, o, vitesse) is { } cosinus && cosinus > _elanCosinusDuVirageMax)) continue;
            if (meilleure == null || o.Note > meilleure.Note) meilleure = o;
        }
        return meilleure;
    }
}
