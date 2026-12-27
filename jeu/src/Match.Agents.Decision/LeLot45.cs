using Jeu.Match.Agents.Etat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// Lot 45 (2026-12-27), ÉTEINT PAR DÉFAUT (<see cref="InterrupteursDuLot45"/>) : éteint, le moteur redonne ses empreintes d'avant, au bit près. Un interrupteur
/// n'éteint que sa règle. Aucune des trois règles ne tire de hasard.
///
/// Le diagnostic (jeu/LISEZMOI.md, « Le lot 45 » ; programmes diagnostic_lot_45.py et reel_wyscout_lot_45.py ; graines 1 à 4 de la configuration d'ensemble ; sorties
/// qualite/balayage/2026-12-23/lot-45-diagnostic-1-4.txt et lot-45-reel-wyscout.txt). Les dégagements choisis par la note (R46, 68 sur 4 graines, 17 par match) partent tous droit vers
/// le centre du but adverse à 45 m (écart latéral médian du point visé 3,4 m), la note du dégagement ne dépend de rien (médiane 0,0053) : dans 35 cas sur 68 (51,5 %) un coéquipier
/// libre et sûr existait, et sa passe était notée plus bas dans les 35 cas. Résultat : 49 % de dégagements contrés, 25 % interceptés, 10 % sortis. Le réel (Wyscout ouvert 2017-18,
/// 53 165 dégagements) : l'angle du dégagement avec l'axe de la longueur du terrain a pour médiane 49 degrés (quartiles 24 et 84), l'arrivée est plus loin de l'axe que le départ dans 83 %
/// des cas, et le ballon sort juste après dans 40 % des cas. Le deuxième défenseur : à 1,5 m ou moins du porteur, 24,9 % des pas de possession ont un défenseur, 2,0 % en ont deux, et un
/// geste TACLER n'y est donné que dans 0,1 % des pas ; seul le défenseur désigné (R75) est évalué par R80.
///
/// R261, LE DÉGAGEMENT EN DERNIER RECOURS. Le comportement reproduit : un joueur pressé dans son tiers défensif qui voit un coéquipier libre et une passe sûre joue cette passe ; il ne dégage que
/// sans solution (recherche/tactique/02-comportements-defensifs.md, D9 et D10 : « le premier passeur sous pression joue souvent court » ; Raphaël, 2026-12-27, action 2 : « le dégagement en
/// touche n'a pas de sens car il avait des coéquipiers démarqués »). La règle : quand l'option que R49 retient est le dégagement (joueur de champ, dans le jeu), le porteur joue à la place la
/// passe (au sol ou lobée) la mieux notée vers un coéquipier dont l'adversaire le plus proche est à « degagement.libre_distance » ou plus, dont la réussite estimée atteint « passe_sure.pari » et qui est
/// à « passe_sure.longueur_max » ou moins. Sans telle passe, R49 reste. Valeur « degagement.libre_distance » SANS SOURCE (point L45-1) ; les deux autres sont celles de R235.
///
/// R262, LE DÉGAGEMENT VERS LA TOUCHE. Le comportement reproduit : un dégagement sous pression va vers l'espace, le plus souvent vers la touche, pas droit devant (recherche/tactique/05-jeu-de-tete-tacle-compensation.md,
/// H1 et H2 : « clear back the way the ball came, or into space » ; Wyscout ouvert, 49 414 dégagements du tiers défensif : angle médian 49 degrés avec l'axe de la longueur). La règle : le dégagement choisi par
/// la note (jamais celui du gardien, ni R227, qui a sa propre direction) part à « degagement.angle_touche » degrés de l'axe de la longueur, du côté opposé à l'adversaire de champ le plus proche (« vers l'espace »),
/// à égalité du côté où se trouve le joueur. La Physique garde la longueur (45 m) et l'erreur d'angle : seule la direction demandée change.
///
/// R263, LE DEUXIÈME DÉFENSEUR QUI TACLE. Le comportement reproduit : tout défenseur à portée qui pense gagner le ballon tacle, pas seulement celui que l'équipe a désigné pour presser (recherche/tactique/05, « retarder puis engager » ;
/// le tacle réel est une décision individuelle). La règle : à un pas où le défenseur désigné n'a donné aucun geste TACLER, le défenseur de champ non désigné le plus proche du porteur (à égalité le plus petit numéro) pour
/// qui R102 (un partenaire le couvre, ou il est le dernier) et R80 (à « tacle.distance », hors délai, chance estimée au moins égale au seuil de R228 − A × « tacle.part_agressivite ») donnent un tacle, tacle. Un seul
/// tacle par équipe et par pas (la Physique refuse un deuxième duel sur le même porteur). Aucune valeur nouvelle : ce sont celles de R80, R102 et R228. Ce que la règle ne fait pas : le porteur qui prévoit le duel (LeDuelPrevu.cs)
/// ne compte toujours que le désigné.
///
/// À VALIDER PAR RAPHAËL : (1) « degagement.libre_distance » (4 m) ; (2) « degagement.angle_touche » est la médiane réelle, sans choix du côté dans le réel (R262 choisit « loin de l'adversaire le plus proche » : HYPOTHÈSE) ;
/// (3) R261 réutilise le seuil du pari et la longueur de R235 ; (4) R263 n'ajoute aucun réglage : elle donne le seuil de R228 à chaque défenseur à portée.
/// </summary>
public sealed partial class DecisionDesJoueurs
{
    /// <summary>Les interrupteurs du lot 45, tels que le moteur les règle. Éteints dans le jeu.</summary>
    public InterrupteursDuLot45 Lot45 { get; init; } = InterrupteursDuLot45.Eteints;

    // Les valeurs de donnees/reglages/agents.json, demandées règles allumées ou non.
    private double _degagementLibreDistance, _degagementAngleTouche;

    private void DemanderLesReglagesDuLot45(LecteurDeReglages reglages)
    {
        _degagementLibreDistance = reglages.Demander("degagement.libre_distance");
        if (!(_degagementLibreDistance >= 0.0))
            throw LecteurDeReglages.MauvaisReglage("degagement.libre_distance", "une distance en mètres, positive ou nulle : le coéquipier dont l'adversaire le plus proche est à cette distance ou plus est libre (R261)");
        _degagementAngleTouche = reglages.Demander("degagement.angle_touche");
        if (!(_degagementAngleTouche >= 0.0 && _degagementAngleTouche <= 90.0))
            throw LecteurDeReglages.MauvaisReglage("degagement.angle_touche", "un angle en degrés, de 0 (droit devant) à 90 (vers la touche) : l'écart du dégagement avec l'axe de la longueur du terrain (R262)");
    }

    /// <summary>
    /// R261 : la passe que le porteur joue à la place de son dégagement, ou rien : règle éteinte, option retenue qui n'est pas le dégagement, gardien ou remise, ou aucune passe vers un
    /// coéquipier libre et sûr. « meilleure » : l'option que R49 retient.
    /// </summary>
    private NoteDOption? LeDegagementEnDernierRecours(Scene s, List<NoteDOption> options, NoteDOption? meilleure)
    {
        if (!Lot45.DegagementEnDernierRecours || meilleure == null) return null;
        if (meilleure.Option != OptionDegagement || s.Gardien || s.Remise != null) return null;
        NoteDOption? passe = null;
        foreach (NoteDOption o in options)
        {
            if (!(o.Option is OptionPasseAuSol or OptionPasseLobee) || !(o.Reussite >= _passeSurePari)) continue;
            if (Distance(s.U, s.V, o.U, o.V) > _passeSureLongueurMax) continue;
            // Libre : l'adversaire le plus proche (gardien compris) du PARTENAIRE, pas du point visé, est à la distance voulue ou plus.
            bool libre = false;
            foreach ((JoueurVu j, double ju, double jv) in s.Partenaires)
            {
                if (j.Numero != o.Partenaire) continue;
                double? adversaire = PlusProcheAdversaire(s, ju, jv);
                libre = adversaire == null || adversaire.Value >= _degagementLibreDistance;
                break;
            }
            if (!libre) continue;
            if (passe == null || o.Note > passe.Note) passe = o;
        }
        return passe;
    }

    /// <summary>
    /// R262 : la direction (u ; v) du dégagement de ce porteur, dans le repère de son équipe, de longueur 1 : à « degagement.angle_touche » degrés de l'axe de la longueur (vers u croissant), du côté (v) opposé à
    /// l'adversaire de champ le plus proche ; à égalité (aucun adversaire, ou dans l'axe du joueur), du côté où il se trouve (les v positifs s'il est dans l'axe).
    /// </summary>
    private (double U, double V) DirectionDuDegagementVersLaTouche(Scene s)
    {
        double plusProche = double.PositiveInfinity, ecartLateral = 0.0;
        foreach ((double au, double av, bool gardien) in s.Adversaires)
        {
            if (gardien) continue;
            double d = Distance(s.U, s.V, au, av);
            if (d < plusProche) { plusProche = d; ecartLateral = av - s.V; }
        }
        double cote = ecartLateral > 0.0 ? -1.0 : ecartLateral < 0.0 ? 1.0 : (s.V < 0.0 ? -1.0 : 1.0);
        double angle = _degagementAngleTouche * DegresEnRadians;
        return (Maths.Cosinus(angle), cote * Maths.Sinus(angle));
    }

    /// <summary>
    /// R263 : à ce pas, pour chaque équipe dont le défenseur désigné ne donne aucun TACLER, le tacle du défenseur de champ non désigné le plus proche du porteur adverse qui en tente un (R102 puis R80), s'il y en a un.
    /// Posé dans la même mémoire que celui du désigné : un seul tacle par équipe et par pas.
    /// </summary>
    private void LeSecondDefenseurTacle(PhotoDeLInstant photo)
    {
        if (!Lot45.DeuxiemeDefenseurTacle || SansTacleNiDribble) return;
        JoueurVu? porteur = PorteurPourLaDefense(photo);
        if (porteur == null || !photo.EstPorteur(porteur)) return;
        string equipe = Autre(porteur.Equipe);
        if (_taclesDuPas[Rang(equipe)] != null) return;
        JoueurVu? retenu = null;
        Geste? geste = null;
        double plusProche = double.PositiveInfinity;
        foreach (JoueurVu j in photo.Joueurs)
        {
            if (j.Equipe != equipe || j.EstGardien || EstLeDefenseurDesigne(j)) continue;
            double d = Distance(j.X, j.Y, porteur.X, porteur.Y);
            if (!(d < plusProche)) continue;
            // R102 (couvert ou dernier) puis R80 (portée, délai, seuil) : les mêmes tests que ceux du désigné.
            if (!CouvertOuDernier(photo, j, porteur)) continue;
            Geste? tacle = TacleSelonR80(photo, j, porteur);
            if (tacle == null) continue;
            plusProche = d;
            retenu = j;
            geste = tacle;
        }
        if (retenu == null || geste == null) return;
        _taclesDuPas[Rang(equipe)] = (retenu.Numero, geste);
        _tacleDonne[Rang(equipe)] = (photo.Pas + 1, retenu.Numero, porteur.Numero);
    }
}
