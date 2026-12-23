using Jeu.Match.Agents.Etat;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// Les compteurs hors journal de R106 et R107, comptés pendant le jeu (2026-12-15) : des signaux à lire, jamais des
/// cibles. Rien n'en est écrit dans le journal : l'empreinte d'un match ne dépend pas d'eux.
/// </summary>
public sealed class CompteursDeLaCompensation
{
    /// <summary>R106, cas (e) : les désignations refaites parce que le défenseur désigné était dépassé et qu'un partenaire non dépassé avait le porteur à portée.</summary>
    public long Relais { get; internal set; }

    /// <summary>R106, le rang : les désignations (tous cas) où le joueur qu'aurait retenu R75 seule (le plus petit temps d'accès) était dépassé, et où un non-dépassé a été retenu à sa place.</summary>
    public long RangDecisif { get; internal set; }

    /// <summary>R107 : les joueurs-pas où les conditions 1 à 5 de R107 sont vraies (un membre de la ligne passé par le ballon court, allure 1, vers sa place derrière le ballon). Compté sur les conditions, jamais sur un motif.</summary>
    public long JoueursPasDeRetourDeLigne { get; internal set; }
}

/// <summary>
/// COMPENSER UN PARTENAIRE DÉPASSÉ, R106 et R107 (spécification, section J, « Compenser un partenaire dépassé », texte
/// récrit le 2026-12-15 par design-tactique, lecture B du cas (e), et précisé pour le code le même jour).
///
/// - R106, définition : à un pas où il y a un porteur au sens de R75, un joueur de champ de l'équipe sans ballon est
///   « dépassé » si son u réel dépasse uP + « compensation.marge » (positions de la photo, borne exclue ; u lu dans le
///   repère de l'équipe qui défend). Aucune mémoire, aucun tirage.
/// - R106, le rang : parmi les candidats de R75 (ils peuvent être désignés et ont le porteur dans leur rayon de sortie), on
///   retient d'abord ceux qui ne sont pas dépassés ; le plus petit temps d'accès parmi eux, puis le plus petit numéro.
///   S'il n'y en a aucun, et seulement alors, parmi les dépassés, comme avant R106 (il poursuit le porteur, faute de mieux).
/// - R106, cas (e) : à un pas où une désignation est en place avec un défenseur désigné D, si D est dépassé et qu'au moins
///   un autre joueur, non dépassé, peut être désigné et a le porteur dans son rayon (borne comprise), la désignation est
///   refaite à ce pas, entière. Ordre : (a), (b), (c), (e), (d) ; une seule désignation par équipe et par pas. Testé à
///   chaque pas sur la photo, sans mémoire (aucune marque « dépassé à sa désignation »).
/// - R106, le couvreur écarté (tour 5) : à une désignation de période (cas (d) seul), avec le même porteur, si D peut
///   encore l'être (il passe déjà le test de (c), n'est pas dépassé et a toujours le porteur dans son rayon), le joueur de
///   son équipe qui porte le motif « couverture » dans la photo est écarté du choix. Jamais aux cas (a), (b), (c), (e).
/// - R107 : un membre de la ligne défensive de l'équipe sans ballon, qui décide (ni figé, ni déplacé, ni à cible imposée,
///   ni éliminé, ni envoyé au ballon, ni en anticipation, ni défenseur désigné), ballon pas mort : si son u réel est plus
///   grand que uB (point au sol du ballon, borne exclue) et si sa cible finale C vérifie uC ≤ uB (borne comprise), il y
///   court : allure 1 au lieu de celle de R28. Sa cible n'est pas touchée, son motif non plus (tour 2 du 2026-12-15 : il
///   garde celui de sa cible finale, couverture, fermeture_axe, alignement…, relu à chaque pas ; R107 n'écrit jamais de
///   motif, « retour » reste propre à R103). Sinon, rien ne change.
///   Un joueur « en retour » de R103 n'est pas concerné : il court déjà, et R103 garde la priorité sur sa cible et son motif.
///
/// R106 et R107 ne lisent aucun réglage tactique et aucun attribut : comportement de base, le même pour les deux équipes.
/// Une seule valeur : « compensation.marge » (R106 ; sans source, point 72).
///
/// POUR LES ÉTEINDRE (tests et variantes « sans-compensation » seulement) : <see cref="SansCompensation"/>. L'interrupteur
/// de la tâche 2.3c, <see cref="SansTacleNiDribble"/>, les éteint aussi : il promet « le moteur d'avant la tâche 2.3c »,
/// et R106 et R107 sont venues après (choix de tech-moteur-ia, 2026-12-15 ; voir le rapport de la tâche).
///
/// LOT 14 (2026-12-22, R201, éteinte dans le jeu ; specs/moteur-de-match/14-lot-fermer-le-tireur.md) : R107 ne fait courir
/// que les membres de la ligne. R201 fait de même pour les joueurs de champ HORS de la ligne (milieux, attaquants) : équipe
/// sans ballon, ballon en jeu dans sa moitié de terrain, le joueur plus haut que le ballon et sa place derrière le ballon,
/// mêmes conditions de liberté que R107 ; son allure devient min(1 ; allure de R28 + (1 − « placement.allure_base »)) si
/// elle est plus grande ; cible et motif inchangés. Elle lit le curseur « rigueur_replacement » par l'allure de R28. Le
/// ballon lu est le point d'arrivée de la passe si R198 joue. Sans effet sans R107 (<see cref="SansCompensation"/>). Le code
/// est dans Lot14.cs (AllureDuRetourDefensif). Interrupteur : « retour_defensif », option « --avec-lot-14 ».
/// </summary>
public sealed partial class DecisionDesJoueurs
{
    private readonly ReglagesDeLaCompensation _compensation;

    /// <summary>
    /// Tests seulement (R106 et R107, 2026-12-15, non-régression) : vrai, R106 (rang, cas (e), couvreur écarté) et R107 ne
    /// jouent pas : c'est la Décision d'avant, à l'empreinte près. Hors du fichier de réglages : ces règles n'ont pas de
    /// valeur qui les éteigne. Le jeu ne le change jamais ; seul le moteur le règle (MoteurAgents.SansCompensation, ou
    /// la clé « regles_eteintes » d'une situation).
    /// </summary>
    public bool SansCompensation { get; init; }

    /// <summary>Vrai si R106 et R107 ne jouent pas : leur interrupteur, ou celui de la tâche 2.3c, qui ramène au moteur d'avant elle.</summary>
    private bool CompensationEteinte => SansCompensation || SansTacleNiDribble;

    /// <summary>Les compteurs de R106 et R107 depuis la construction de cette Décision (un match, une situation).</summary>
    public CompteursDeLaCompensation CompteursDeLaCompensation { get; } = new();

    /// <summary>R107 : le nombre de joueurs qui courent à ce pas, compté par le dernier calcul des cibles (Preparer l'ajoute une fois au compteur).</summary>
    private int _retoursDeLigneDuPas;

    // ------------------------------------------------------------------ R106 : dépassé

    /// <summary>
    /// R106 : vrai si le joueur « j » (de l'équipe qui défend) est dépassé par le porteur : son u réel dépasse
    /// uP + « compensation.marge », u lu dans le repère de son équipe, positions de la photo, borne exclue.
    /// </summary>
    public bool EstDepasse(PhotoDeLInstant photo, JoueurVu j, JoueurVu porteur)
    {
        int sens = photo.SensDe(j.Equipe);
        return U(sens, j.X) > U(sens, porteur.X) + _compensation.Marge;
    }

    /// <summary>R75 : un candidat de la désignation, qui peut être désigné et a le porteur dans son propre rayon de sortie (borne comprise).</summary>
    private bool EstCandidat(JoueurVu j, JoueurVu porteur, long pasJoue) =>
        PeutEtreDesigne(j, pasJoue) && Distance(j.X, j.Y, porteur.X, porteur.Y) <= RayonDeSortie(j);

    /// <summary>
    /// R106, cas (e), sur la photo : la désignation en place « avant » a un défenseur désigné D, D est dépassé, et un autre
    /// joueur de son équipe, non dépassé, est candidat de R75. Rien n'est gardé d'un pas à l'autre. Faux quand R106 est éteinte.
    /// </summary>
    private bool CasE(PhotoDeLInstant photo, string equipe, JoueurVu porteur, DesignationVue avant, long pasJoue)
    {
        if (CompensationEteinte || avant.NumeroDuDefenseur is not int n || Chercher(photo, equipe, n) is not JoueurVu d) return false;
        if (!EstDepasse(photo, d, porteur)) return false;
        foreach (JoueurVu j in photo.Joueurs)
            if (j.Equipe == equipe && j.Numero != n && EstCandidat(j, porteur, pasJoue) && !EstDepasse(photo, j, porteur)) return true;
        return false;
    }

    /// <summary>
    /// R106, tour 5 : à une désignation de période (cas (d) seul), le numéro du joueur à écarter du choix : le couvreur
    /// (motif « couverture » dans la photo) du défenseur désigné en place, si celui-ci peut encore l'être (il a passé le
    /// test de (c), n'est pas dépassé, a toujours le porteur dans son rayon de sortie). Rien sinon, et rien si R106 est éteinte.
    /// S'il y avait plusieurs joueurs au motif « couverture » (aucune règle n'en fait deux), le premier par numéro.
    /// </summary>
    private int? CouvreurAEcarter(PhotoDeLInstant photo, string equipe, JoueurVu porteur, DesignationVue avant)
    {
        if (CompensationEteinte || avant.NumeroDuDefenseur is not int n || Chercher(photo, equipe, n) is not JoueurVu d) return null;
        if (EstDepasse(photo, d, porteur) || Distance(d.X, d.Y, porteur.X, porteur.Y) > RayonDeSortie(d)) return null;
        foreach (JoueurVu j in photo.Joueurs)
            if (j.Equipe == equipe && j.Numero != n && j.Motif == MotifCouverture) return j.Numero;
        return null;
    }

    // ------------------------------------------------------------------ R107 : la ligne revient en courant

    /// <summary>
    /// R107, après la cible finale du joueur (R29 ; en zone de danger l'ordre de R97 à R101 ; R103) et avant R75 : rend vrai
    /// si ce membre de la ligne court à ce pas (allure 1, cible et motif inchangés). « cu » : le u de sa cible
    /// finale ; « ub » : le u du point au sol du ballon ; tous deux dans le repère de son équipe. Les conditions 1 et 3
    /// (équipe sans ballon, ballon pas mort) sont vérifiées par l'appelant.
    /// </summary>
    private bool CourtVersLaLigne(PhotoDeLInstant photo, CibleEnCours c, int sens, double cu, double ub)
    {
        if (CompensationEteinte || !c.MembreDeLaLigne) return false;
        JoueurVu j = c.Joueur;
        long pasJoue = photo.Pas + 1;
        // 2. Il décide ; ni éliminé, ni envoyé au ballon (motif de la photo, lecture T1), ni défenseur désigné de ce pas. Le
        //    joueur « en anticipation » n'arrive pas ici (sa cible est son point de coupe, hors des cibles en cours).
        if (_sansDecision.Contains((j.Equipe, j.Numero)) || EstElimine(j, pasJoue) || EstLeDefenseurDesigne(j)) return false;
        if (j.Motif == MotifInterception || j.Motif == MotifBallonLibre) return false;
        // R103 garde la priorité : le battu en retour court déjà, avec sa cible et son motif.
        if (!SansTacleNiDribble && RetourTient(photo, j)) return false;
        // 4. Plus haut que le ballon (borne exclue) ; 5. sa place est derrière le ballon (borne comprise).
        return U(sens, j.X) > ub && cu <= ub;
    }
}
