using Jeu.Match.Agents.Etat;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// COUVRIR CELUI QUI VA AU DUEL (spécification, « Jeu de tête », R112, tâche 2.4, seconde moitié ; tour 5, point 5).
/// Tant qu'un ballon aérien est disputé (R108), le joueur que R57 envoie au ballon pour l'équipe SANS ballon (R17) tient
/// lieu de défenseur désigné pour la couverture, et pour elle seule :
/// - hors zone de danger : R79 telle qu'elle est codée (Couvrir), T0 étant la position visée qu'il a quittée (sa cible
///   d'après R77, sans R78, celle que la Décision calcule pour lui comme pour tout joueur) ;
/// - en zone de danger (R97, lue sur la position du ballon) : R101 telle qu'elle est codée (CouvrirSurLaLigne), B étant
///   remplacé par son point d'accès A (point de tête ou point de chute) et « defense.distance_cadrage » par 0 : K est le
///   point du segment [A, centre de son but] à min(« axe.distance_couverture », dA / 2) de A ; h et C0 restent ceux de R101.
/// Le couvreur est choisi par R79 ou R101, rien d'autre : aucune règle nouvelle de choix. Il est « le couvreur de R101 »
/// que R100 écarte des fermeurs. Motif « couverture ».
///
/// QUI VA AU DUEL : la Décision ne refait pas R57 et ne lit pas son motif. Elle lit le « ballon disputé » que la Physique
/// a écrit dans l'état au pas d'avant (photo, PhotoDeLInstant.BallonDispute : les deux joueurs choisis par R108 et leur
/// point d'accès), que la réaction de l'envoyé soit écoulée ou non. La couverture commence donc au deuxième pas du vol ;
/// elle cesse d'elle-même au premier pas décidé après que la Physique a vidé ce champ (ballon joué, contrôlé, mort, ou
/// qui n'est plus disputé). Aucune mémoire, aucun tirage.
///
/// CE QUE R112 NE LIT PAS : aucun réglage tactique, aucun attribut. Comportement de base, le même pour les deux équipes.
/// L'équipe en possession ne reçoit aucune règle (ses joueurs gardent R27).
///
/// Comportement réel : dans la surface, « mark, cover and defend the goal » (fiche recherche/tactique/05, H1) ; le
/// deuxième défenseur couvre (fiche 04, G3) ; l'équipe se prépare à un second ballon (H2). Fiabilité moyenne pour
/// « couvrir », faible pour le second ballon. Sans source : la place du couvreur (les 4 m de R101 repris).
///
/// POUR L'ÉTEINDRE : <see cref="SansCouvertureDuDuel"/> (tests), ou le nom « couverture_du_duel » dans la clé
/// « regles_eteintes » d'une situation. Éteinte, le moteur redonne les empreintes d'avant R112, au bit près.
/// </summary>
public sealed partial class DecisionDesJoueurs
{
    /// <summary>
    /// Tests et situations seulement (tâche 2.4, R112, interrupteur de non-régression) : vrai, personne ne couvre celui qui
    /// va au duel. Hors du fichier de réglages ; le jeu ne le règle jamais (MoteurAgents.SansCouvertureDuDuel).
    /// </summary>
    public bool SansCouvertureDuDuel { get; init; }

    /// <summary>
    /// R112 : le joueur que l'équipe « equipe », sans ballon, envoie au ballon disputé, tel que la Physique l'a écrit au pas
    /// d'avant ; rien si la règle est éteinte ou si le ballon n'est pas disputé. L'appelant ne le demande que pour l'équipe
    /// sans ballon.
    /// </summary>
    private EnvoyeVu? EnvoyeAuDuel(PhotoDeLInstant photo, string equipe) =>
        SansCouvertureDuDuel || photo.BallonDispute is not BallonDisputeVu dispute ? null : dispute.De(equipe);

    /// <summary>
    /// Celui que la couverture (R79, R101) suit, par son rang dans « enCours » : R112, le joueur envoyé au duel s'il y en a
    /// un ; sinon le défenseur désigné (R75). −1 s'il n'est pas parmi les cibles en cours (anticipation, porteur) ou s'il
    /// n'y en a pas.
    /// </summary>
    private int RangDuCouvert(List<CibleEnCours> enCours, EnvoyeVu? duel)
    {
        for (int n = 0; n < enCours.Count; n++)
            if (duel != null ? enCours[n].Joueur.Numero == duel.Numero : EstLeDefenseurDesigne(enCours[n].Joueur)) return n;
        return -1;
    }
}
