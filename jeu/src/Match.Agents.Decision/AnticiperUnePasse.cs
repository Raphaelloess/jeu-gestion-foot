using Jeu.Match.Agents.Etat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// R104, R105 (plan technique, comme pour la désignation : la Décision calcule, la boucle écrit dans l'état) : ce que
/// la Décision annonce pour la marque « en anticipation » d'une équipe SANS ballon, à un pas. « Tombee » et « Issue » :
/// la marque qui tombe à ce pas et son issue (« juste », « fausse », « interrompue »), ou rien ; la boucle en écrit
/// l'événement « anticipation ». « Marque » : la marque qui vaut après ce pas de préparation (une nouvelle, ou rien).
/// Une annonce n'est faite que si quelque chose change ; les deux peuvent arriver au même pas (une marque tombe, un
/// autre joueur part).
/// </summary>
public sealed record AnnonceDAnticipation(string Equipe, AnticipationVue? Tombee, string? Issue, AnticipationVue? Marque);

/// <summary>
/// Les tirages de lecture qu'une situation de test impose (clé « tirages_de_lecture », S56 reposée, 2026-12-15) : au
/// défenseur (Equipe ; Numero), à la lecture du pas « Pas » (le pas L de R104), s'il est candidat pour le receveur
/// « Receveur » : U de la passe au sol vers lui, U de toute autre option, puis U_i.
/// </summary>
public sealed record TiragesDeLectureImposes(string Equipe, int Numero, long Pas, int Receveur, double UPasse, double UAutres, double UIntuition);

/// <summary>Ce qu'un défenseur a lu d'une passe (R104) : pour les tests, et pour expliquer un départ. « Retard » : e_J pour ce receveur, en secondes.</summary>
public sealed record LectureDUnDefenseur(int Numero, int Receveur, double Retard, string? Cause);

/// <summary>
/// ANTICIPER UNE PASSE, tâche 2.2i (spécification, section J, R104 et R105, 2026-12-13, avec le tour 4 et les
/// précisions de lecture ; ligne 8 de principes-etape-2.md, changée par Raphaël). Comportement réel reproduit
/// (recherche/tactique/07-anticiper-la-passe.md) : quand la passe est évidente, ou plus rarement sur une intuition,
/// un défenseur part AVANT de voir la passe pour la couper ; les meilleurs se trompent moins (établi, pour le sens
/// seulement). La fréquence, la part d'erreurs et le coût d'une erreur n'ont aucune source : rien ici ne vise un
/// nombre d'interceptions.
///
/// QUAND (R104). Au pas L, si le ballon est tenu par un joueur de champ P de l'autre équipe, qui décide lui-même, hors
/// remise en jeu, et si le pas L + 1 est son prochain pas de décision (R31) : le défenseur lit le jeu 0,1 s avant une
/// frappe possible, dans la fenêtre que mesurent les études (80 à 160 ms), pas plus tôt.
///
/// CE QU'IL LIT. Le moteur n'a ni tête ni pied d'appui : le défenseur lit ce que ces signes annoncent, les NOTES du
/// porteur sur l'état du pas (le même calcul que la décision du porteur, sans bruit, sans tirage : Evaluer), chacune
/// brouillée par ± « lecture.bruit » × (1 − n(anticipation)). Il ne lit pas la décision du porteur, qui n'est pas prise.
/// - Passe « évidente » : l'option lue en tête est une passe au sol vers un receveur X pour lequel il est candidat, et
///   son avance lue sur toutes les autres est au moins « lecture.ecart_evident » : il part.
/// - « Intuition » : même option en tête, avance sous le seuil : il part avec la chance « lecture.chance_intuition ».
/// - Sinon (conduite, tir, passe lobée, passe vers un autre) : il ne fait rien. Une passe lobée n'est jamais anticipée.
///
/// LA RENCONTRE (correction du 2026-12-14). Le receveur X vient au ballon (2.2h) : il le touche à sa rencontre W, en
/// amont de D, et rien n'est atteint après W (R58). W : le premier point de la trajectoire prévue où X, parti arrêté,
/// sans réaction, est à portée à temps ; à défaut l'arrivée (LaLigneDePasse.Rencontre). Calculée une fois par passe
/// évaluée. Seuls les points d'abscisse STRICTEMENT INFÉRIEURE à celle de W sont des points de coupe possibles.
///
/// QUI EST CANDIDAT. Pour un receveur X : le défenseur dont le retard À LA COUPE e vérifie 0 &lt; e ≤ sa réaction, qui
/// n'est pas « dans ses jambes » et dont le point de coupe C existe. Depuis la correction du 2026-12-15, e est LE retard
/// de 2.2f (LaLigneDePasse.FermetureDUnAdversaire : points lus tous les centièmes en amont de W, « dans ses jambes » sur
/// [ballon, W]) : un seul calcul, sur la même passe prévue que les notes du porteur. En réagissant à la frappe il
/// arriverait trop tard pour passer devant le receveur ; en partant sans attendre il peut toucher le ballon avant lui.
/// Le marqueur placé derrière le receveur ou à sa hauteur ne l'est donc presque jamais : il ferme le receveur à la
/// réception (R75, R78).
/// Ne lisent pas : le défenseur désigné, un joueur éliminé, un joueur que R57 envoie au ballon, un joueur qui ne décide
/// pas ; en zone de danger, le couvreur et les fermeurs (ils protègent le but d'abord) ; toute l'équipe tant qu'un de
/// ses joueurs porte la marque. En zone de danger, un PRENEUR ne lit que la passe vers l'attaquant qu'il garde (point 97,
/// À VALIDER PAR RAPHAËL) : il ne quitte pas son attaquant pour le ballon d'un autre.
///
/// UN SEUL À LA FOIS PAR ÉQUIPE : si plusieurs partiraient au même pas, part celui au plus petit retard (à égalité, le
/// plus petit numéro).
///
/// LE DÉPART. Dès le pas L, sa cible est son point de coupe C (LaLigneDePasse.PointDeCoupe, avec la borne de la rencontre :
/// toujours en amont du receveur, plus de « à défaut D »), allure 1, freinage de R8,
/// motif « anticipation » ; aucune correction de placement ne s'applique à lui, et il n'est ni désigné, ni preneur, ni
/// couvreur, ni fermeur : un joueur en anticipation ne couvre pas.
///
/// LA FIN (R105). « Juste » : P frappe une passe au sol vers X avant la fin du pas L + N (N : ses pas de réaction) ;
/// la Physique le constate (MarqueDAnticipation.PasDeLaFrappe), lui retire toute réaction pour cette trajectoire, et la
/// marque tombe quand cette frappe n'est plus en cours. « Fausse » : rien de tel à la fin du pas L + N ; jusque-là il
/// court vers C : c'est le coût, sans malus ajouté. « Interrompue » : son équipe n'est plus sans ballon, le ballon est
/// mort, ou il est éliminé, avant d'avoir été jugée. Fin de période (2026-12-14) : la boucle écrit la marque encore
/// ouverte au dernier pas (MoteurAgents.FermerLesAnticipations), « interrompue », ou « juste » si elle était jugée.
///
/// MÉMOIRE : aucune dans la Décision. La marque vit dans l'état, la Décision la relit dans la photo.
/// LE HASARD : flux « decision », dans la PRÉPARATION du pas (avant la décision de tout joueur : « un seul par
/// lecture » doit être connu avant les cibles), équipe A puis B, numéros croissants. Chaque candidat tire un U par
/// option du porteur, dans l'ordre de R32, puis U_i, qu'il serve ou non : le nombre de tirages ne dépend jamais des
/// valeurs tirées (proposition de la relecture, à confirmer par `tech-architecte`). Un joueur candidat pour aucun
/// receveur ne tire rien. Au pas L le porteur ne tire rien (il décide au pas L + 1).
///
/// CE QUE LA RÈGLE NE LIT PAS : aucun réglage tactique. Comportement de base, le même pour les deux équipes ; seul
/// l'attribut « anticipation » du défenseur fait la différence. Aucun curseur de l'éditeur ne la change.
///
/// POUR L'ÉTEINDRE (tests et variantes « sans-anticipation » seulement) : <see cref="SansAnticipation"/>.
/// </summary>
public sealed partial class DecisionDesJoueurs
{
    public const string MotifAnticipation = "anticipation";
    public const string IssueJuste = "juste", IssueFausse = "fausse", IssueInterrompue = "interrompue";

    /// <summary>
    /// Tests et situations « sans-anticipation » seulement (non-régression de la tâche 2.2i) : vrai, R104 et R105 ne
    /// jouent pas : aucune lecture, aucun tirage, aucune marque. C'est le moteur d'avant la tâche, à l'empreinte près.
    /// Hors du fichier de réglages : la règle n'a pas de valeur qui l'éteigne sans changer le compte des tirages. Jamais
    /// une option du jeu ; seul le moteur le règle, à la demande d'un test (MoteurAgents.SansAnticipation).
    /// </summary>
    public bool SansAnticipation { get; init; }

    /// <summary>
    /// Tests seulement (test de sens 6, « fausse » ; tour 4 : dans S56 le défenseur ne part que 2,2 fois sur cent) : les
    /// tirages imposés au PREMIER candidat qui tire dans le match ou la situation : un U par option du porteur, dans
    /// l'ordre de R32, puis U_i. Le flux n'est alors pas lu pour lui. Le jeu ne s'en sert jamais.
    /// </summary>
    public IReadOnlyList<double>? TiragesDeLaPremiereLecture { get; set; }

    /// <summary>
    /// Situations de test seulement (clé « tirages_de_lecture », S56 reposée, 2026-12-15, variante « s56-part ») : les
    /// tirages de lecture imposés à un défenseur à la lecture d'un pas, s'il est candidat pour le receveur nommé. Vide
    /// pour un match : le jeu ne s'en sert jamais.
    /// </summary>
    public IReadOnlyList<TiragesDeLectureImposes> TiragesDeLecture { get; init; } = Array.Empty<TiragesDeLectureImposes>();

    /// <summary>Les marques valables à ce pas, A puis B : celles de la photo, moins celles qui tombent, plus celle que ce pas vient de poser.</summary>
    private readonly AnticipationVue?[] _anticipationsDuPas = new AnticipationVue?[2];

    /// <summary>Par rang de la photo : le rôle reçu en zone de danger aux cibles de ce pas (R104 : le couvreur et les fermeurs ne lisent pas).</summary>
    private RoleEnZone[] _rolesDuPas = Array.Empty<RoleEnZone>();

    /// <summary>Par rang de la photo : pour un preneur, le numéro de l'attaquant qu'il garde (R104, point 97, 2026-12-14), lu avec les rôles.</summary>
    private int?[] _gardesDuPas = Array.Empty<int?>();

    private static readonly IReadOnlyList<AnnonceDAnticipation> AucuneAnticipation = Array.Empty<AnnonceDAnticipation>();

    /// <summary>Vrai si ce joueur porte la marque « en anticipation » à ce pas (R105).</summary>
    private bool EstEnAnticipation(JoueurVu j) =>
        _anticipationsDuPas[Rang(j.Equipe)] is AnticipationVue m && m.Numero == j.Numero;

    // ------------------------------------------------------------------ R105 : les marques qui tombent

    /// <summary>
    /// R105, au début du pas, AVANT la désignation (un joueur dont la marque tombe redevient un joueur ordinaire dès ce
    /// pas). Pour chaque équipe qui a une marque dans la photo : elle tombe, avec son issue, ou elle tient.
    /// - Jugée (la Physique a vu P frapper la passe attendue) : elle tombe, « juste », quand cette frappe n'est plus en
    ///   cours (la trajectoire a pris fin ou changé), ou sur une fin sans attendre.
    /// - Pas encore jugée : fin sans attendre → « interrompue » ; sinon, passé le pas L + N → « fausse ».
    /// Fin sans attendre : l'équipe n'est plus sans ballon (la possession n'est plus à l'autre), ballon mort, joueur éliminé.
    /// </summary>
    private void LeverLesMarques(PhotoDeLInstant photo, ref List<AnnonceDAnticipation>? annonces)
    {
        long pasJoue = photo.Pas + 1;
        foreach (string equipe in new[] { "A", "B" })
        {
            AnticipationVue? m = SansAnticipation ? null : photo.AnticipationDe(equipe);
            _anticipationsDuPas[Rang(equipe)] = m;
            if (m == null) continue;
            JoueurVu? j = Chercher(photo, equipe, m.Numero);
            bool finSansAttendre = j == null
                || photo.Possession != Autre(equipe)
                || photo.Ballon.Etat == BallonSurLeTerrain.Mort
                || j.ElimineJusquAuPas is long fin && fin >= pasJoue;
            string? issue = null;
            if (m.PasDeLaFrappe is long frappe)
            {
                bool enCours = photo.Frappe is FrappeVue f && f.Genre == "passe" && f.Pas == frappe;
                if (finSansAttendre || !enCours) issue = IssueJuste;
            }
            else if (finSansAttendre) issue = IssueInterrompue;
            else if (pasJoue > m.DernierPas) issue = IssueFausse;
            if (issue == null) continue;
            _anticipationsDuPas[Rang(equipe)] = null;
            (annonces ??= new()).Add(new AnnonceDAnticipation(equipe, m, issue, null));
        }
    }

    // ------------------------------------------------------------------ R104 : la lecture

    /// <summary>
    /// R104, « Quand » : le porteur P que l'équipe sans ballon peut lire à ce pas, ou rien. Le ballon est tenu par un
    /// joueur de champ qui décide lui-même (ni figé, ni à geste imposé : il n'aurait pas de « prochain pas de
    /// décision »), hors remise en jeu (le pas d'une remise n'est pas connu d'avance, R67), et le pas suivant est son
    /// prochain pas de décision (R31 : « controle.delai » pas après l'obtention, puis tous les « decision.periode » pas).
    /// </summary>
    private JoueurVu? PorteurLisible(PhotoDeLInstant photo)
    {
        if (photo.Ballon.Etat != BallonSurLeTerrain.Tenu || photo.RemiseAJouer != null) return null;
        JoueurVu? p = Chercher(photo, photo.Ballon.EquipeDuPorteur, photo.Ballon.NumeroDuPorteur);
        if (p == null || p.EstGardien) return null;
        if (_sansDecision.Contains((p.Equipe, p.Numero)) || _gestesImposes.Contains((p.Equipe, p.Numero))) return null;
        // L'âge de la possession au pas L + 1, celui où il déciderait.
        long attente = PasDePossession(photo) + 1;
        if (attente < _p.ControleDelai || (attente - _p.ControleDelai) % _p.Periode != 0) return null;
        return p;
    }

    /// <summary>
    /// R104 : la lecture du pas. Rend vrai si un joueur vient de recevoir la marque (les cibles du pas sont alors à
    /// refaire avec elle). Les rôles lus (défenseur désigné, couvreur, fermeurs) sont ceux des cibles de ce pas calculées
    /// SANS la marque nouvelle (précision de lecture) : <see cref="_rolesDuPas"/>, que Cibles vient de remplir.
    /// </summary>
    private bool LireLesPasses(PhotoDeLInstant photo, Hasard? flux, ref List<AnnonceDAnticipation>? annonces)
    {
        if (SansAnticipation || flux == null) return false;
        if (PorteurLisible(photo) is not JoueurVu porteur) return false;
        string equipe = Autre(porteur.Equipe);
        // Un seul à la fois par équipe (tour 4, point (a)) : tant qu'une marque tient, personne ne lit ni ne tire.
        if (_anticipationsDuPas[Rang(equipe)] != null) return false;

        List<LectureDUnDefenseur> lectures = Lire(photo, porteur, flux, out Scene scene, out List<NoteDOption> notes, out List<PassePrevue?> prevues);
        // « Un seul par lecture » : le plus petit retard ; les joueurs sont lus par numéro croissant, « < » garde le plus petit numéro.
        LectureDUnDefenseur? retenu = null;
        foreach (LectureDUnDefenseur l in lectures)
            if (l.Cause != null && (retenu == null || l.Retard < retenu.Retard)) retenu = l;
        if (retenu == null) return false;

        JoueurVu j = Chercher(photo, equipe, retenu.Numero)!;
        int option = -1;
        for (int k = 0; k < notes.Count; k++)
            if (notes[k].Option == OptionPasseAuSol && notes[k].Partenaire == retenu.Receveur) { option = k; break; }
        AdversaireDeLaLigne lui = AdversaireDeLaLigne(j, U(scene.Sens, j.X), V(scene.Sens, j.Y));
        // Le point de coupe, sur les seuls Q_k en amont de la rencontre du receveur. Un candidat en a toujours un (depuis
        // le tour 2 du 15, c'est une condition de candidat ; avant, e ≤ réaction le garantissait) : son absence serait un
        // défaut du programme, pas du jeu.
        (double cu, double cv, double _) = LaLigneDePasse.PointDeCoupe(_ligne, prevues[option]!, lui)
            ?? throw new InvalidOperationException($"R104 : {equipe}{j.Numero}, candidat pour {porteur.Equipe}{retenu.Receveur}, n'a aucun point de coupe en amont de la rencontre : défaut du moteur.");
        long pasJoue = photo.Pas + 1;
        // N : ses pas de réaction (2.2e) : il lui faut ce temps pour voir qu'il s'est trompé, le même que pour voir partir une passe.
        long n = TempsDeReaction.EnPas(lui.Reaction, DureeDuPas);
        var marque = new AnticipationVue(j.Numero, porteur.Numero, retenu.Receveur,
            Maths.Borner(X(scene.Sens, cu), -_longueur / 2.0, _longueur / 2.0), Maths.Borner(Y(scene.Sens, cv), -_largeur / 2.0, _largeur / 2.0),
            retenu.Cause!, pasJoue, pasJoue + n, j.X, j.Y, null);
        _anticipationsDuPas[Rang(equipe)] = marque;

        // Une marque de cette équipe tombée à ce même pas : une seule annonce porte les deux.
        annonces ??= new();
        int deja = annonces.FindIndex(a => a.Equipe == equipe);
        if (deja >= 0) annonces[deja] = annonces[deja] with { Marque = marque };
        else annonces.Add(new AnnonceDAnticipation(equipe, null, null, marque));
        return true;
    }

    /// <summary>
    /// R104, « Qui lit », « Pour quel receveur », « La lecture » : pour chaque joueur de l'équipe sans ballon qui est
    /// candidat pour au moins un receveur, ce qu'il lit. Numéros croissants (l'ordre de la photo, celui des tirages).
    /// « Cause » : « evidente », « intuition », ou rien s'il ne part pas. Les candidats seuls tirent.
    /// </summary>
    private List<LectureDUnDefenseur> Lire(PhotoDeLInstant photo, JoueurVu porteur, Hasard flux,
        out Scene scene, out List<NoteDOption> notes, out List<PassePrevue?> prevues)
    {
        long pasJoue = photo.Pas + 1;
        string equipe = Autre(porteur.Equipe);
        // Les notes sans bruit du porteur, sur l'état du pas L, âge de la possession compris (rien n'est projeté au pas L + 1),
        // et, au même rang, chaque passe au sol prévue avec la rencontre W de son receveur : calculée une fois, par Evaluer,
        // et relue ici (un seul exemplaire, correction du 2026-12-15).
        scene = Regarder(photo, porteur);
        prevues = new List<PassePrevue?>();
        var lectures = new List<LectureDUnDefenseur>();
        // Réduction exacte (e) (chantier 3, relecture technique) : les notes du porteur ne servent qu'aux défenseurs
        // candidats. On cherche d'abord, à peu de frais (les passes prévues et les retards), s'il y en a un ; sans candidat,
        // personne ne lit et personne ne tire : les notes ne sont pas calculées. Le résultat est le même au bit près.
        if (!SansTriDesCandidats && !UnCandidatExiste(photo, scene, equipe, pasJoue))
        {
            CompteursDeLaValeurDuJeu.LecturesSansCandidat++;
            notes = new List<NoteDOption>();
            return lectures;
        }
        CompteursDeLaValeurDuJeu.LecturesAvecCandidat++;
        notes = Evaluer(scene, seulementLesPasses: false, flux: null, PasDePossession(photo), prevues);
        double[]? retards = null, tirages = null;

        for (int i = 0; i < photo.Joueurs.Count; i++)
        {
            JoueurVu j = photo.Joueurs[i];
            if (j.Equipe != equipe || !PeutEtreDesigne(j, pasJoue) || EstLeDefenseurDesigne(j)) continue;
            // En zone de danger, le couvreur (R101) et les fermeurs (R100) protègent le but d'abord.
            if (i < _rolesDuPas.Length && _rolesDuPas[i] is RoleEnZone.Couvreur or RoleEnZone.Fermeur) continue;
            // En zone de danger, un preneur ne lit que la passe vers l'attaquant qu'il garde (point 97, 2026-12-14).
            int? garde = i < _rolesDuPas.Length && _rolesDuPas[i] == RoleEnZone.Preneur && i < _gardesDuPas.Length ? _gardesDuPas[i] : null;

            AdversaireDeLaLigne lui = AdversaireDeLaLigne(j, U(scene.Sens, j.X), V(scene.Sens, j.Y));
            retards ??= new double[notes.Count];
            bool candidat = false;
            for (int k = 0; k < notes.Count; k++)
            {
                retards[k] = double.NaN;
                NoteDOption o = notes[k];
                if (o.Option != OptionPasseAuSol) continue;
                // Le receveur : un partenaire de champ du porteur (jamais son gardien).
                JoueurVu? x = null;
                double xu = 0.0, xv = 0.0;
                foreach ((JoueurVu Joueur, double U, double V) p in scene.Partenaires)
                    if (p.Joueur.Numero == o.Partenaire) { x = p.Joueur; xu = p.U; xv = p.V; break; }
                if (x == null || x.EstGardien) continue;
                if (garde is int g && x.Numero != g) continue;
                PassePrevue passe = prevues[k] ??= LaLigneDePasse.Prevoir(_ligne, scene.U, scene.V, o.U, o.V, AdversaireDeLaLigne(x, xu, xv));
                (double e, bool estCandidat) = RetardEtCandidat(passe, lui);
                if (!estCandidat) continue;
                retards[k] = e;
                candidat = true;
            }
            if (!candidat) continue;

            // La lecture : L_o = N_o + (2 U_o − 1) × bruit × (1 − n(anticipation)), un tirage par option, puis U_i.
            tirages ??= new double[notes.Count + 1];
            // R140 (chantier 3) : les notes lues sont alors des probabilités de but ; le bruit et le seuil de lecture × e.
            double bruit = _lectureEnNote.Bruit * (1.0 - j.Attribut("anticipation") / 100.0);
            IReadOnlyList<double>? imposes = TiragesDeLaPremiereLecture;
            if (imposes != null)
            {
                if (imposes.Count != notes.Count + 1)
                    throw new InvalidOperationException($"Tirages imposés à la première lecture : {imposes.Count} donnés, {notes.Count + 1} attendus (un par option du porteur, puis U_i).");
                TiragesDeLaPremiereLecture = null;
                for (int k = 0; k <= notes.Count; k++) tirages[k] = imposes[k];
            }
            else if (TiragesDuFichier(j, pasJoue, notes, retards!) is (TiragesDeLectureImposes t, int versX))
            {
                // S56 reposée (clé « tirages_de_lecture » de la situation) : rien n'est tiré dans le flux pour lui à cette lecture.
                for (int k = 0; k < notes.Count; k++) tirages[k] = k == versX ? t.UPasse : t.UAutres;
                tirages[notes.Count] = t.UIntuition;
            }
            else
            {
                for (int k = 0; k <= notes.Count; k++) tirages[k] = flux.Unite();
            }
            double[] lesRetards = retards!;
            (int tete, string? cause) = LireLesNotes(_lectureEnNote, notes.Select(n => n.Note).ToArray(), tirages, bruit, k => !double.IsNaN(lesRetards[k]));
            if (tete < 0) continue;
            lectures.Add(new LectureDUnDefenseur(j.Numero, notes[tete].Partenaire!.Value, lesRetards[tete], cause));
        }
        return lectures;
    }

    /// <summary>
    /// Tests seulement (preuve de la réduction (e)) : vrai, la lecture calcule les notes du porteur avant de savoir s'il y a
    /// un candidat, comme avant le chantier 3. Le résultat doit être le même au bit près (un test compare les empreintes).
    /// </summary>
    public bool SansTriDesCandidats { get; init; }

    /// <summary>
    /// Réduction (e) : vrai si au moins un joueur de l'équipe sans ballon est candidat pour au moins un receveur d'une passe
    /// au sol que le porteur évaluerait. Les mêmes filtres et le même test que <see cref="Lire"/>, sur les mêmes passes
    /// prévues (CiblesDesPasses, la liste même des options « passe_sol » de R32, dans le même ordre) ; aucun tirage.
    /// </summary>
    private bool UnCandidatExiste(PhotoDeLInstant photo, Scene scene, string equipe, long pasJoue)
    {
        List<(JoueurVu Joueur, double JU, double JV, double U, double V, double D)> cibles = CiblesDesPasses(scene);
        if (cibles.Count == 0) return false;
        var passes = new PassePrevue?[cibles.Count];
        for (int i = 0; i < photo.Joueurs.Count; i++)
        {
            JoueurVu j = photo.Joueurs[i];
            if (j.Equipe != equipe || !PeutEtreDesigne(j, pasJoue) || EstLeDefenseurDesigne(j)) continue;
            if (i < _rolesDuPas.Length && _rolesDuPas[i] is RoleEnZone.Couvreur or RoleEnZone.Fermeur) continue;
            int? garde = i < _rolesDuPas.Length && _rolesDuPas[i] == RoleEnZone.Preneur && i < _gardesDuPas.Length ? _gardesDuPas[i] : null;
            AdversaireDeLaLigne lui = AdversaireDeLaLigne(j, U(scene.Sens, j.X), V(scene.Sens, j.Y));
            for (int k = 0; k < cibles.Count; k++)
            {
                (JoueurVu x, double xu, double xv, double du, double dv, _) = cibles[k];
                if (x.EstGardien) continue;
                if (garde is int g && x.Numero != g) continue;
                PassePrevue passe = passes[k] ??= LaLigneDePasse.Prevoir(_ligne, scene.U, scene.V, du, dv, AdversaireDeLaLigne(x, xu, xv));
                if (RetardEtCandidat(passe, lui).Candidat) return true;
            }
        }
        return false;
    }

    /// <summary>
    /// R104, « La lecture », seule (un seul exemplaire, pour la Décision et pour le test de sens 4, qui la joue sur les
    /// notes de S56 avec trois valeurs d'anticipation) : L_o = N_o + (2 U_o − 1) × bruit, « tirages » donnant un U par
    /// option dans l'ordre de R32, puis U_i. Rend l'option lue en tête (à égalité, la première de R32) et la cause du
    /// départ (« evidente », « intuition », ou rien), ou (−1, rien) si l'option en tête n'est pas une passe au sol vers un
    /// receveur pour qui ce défenseur est candidat (« candidat »). Aucun tirage ici : ils sont donnés.
    /// </summary>
    public static (int Tete, string? Cause) LireLesNotes(ReglagesDeLaLecture lecture, IReadOnlyList<double> notes, IReadOnlyList<double> tirages,
        double bruit, Func<int, bool> candidat)
    {
        var lues = new double[notes.Count];
        for (int k = 0; k < notes.Count; k++)
            lues[k] = notes[k] + (2.0 * tirages[k] - 1.0) * bruit;
        double ui = tirages[notes.Count];

        // L'option lue en tête (à égalité, la première de R32) et son avance sur la plus haute des autres.
        int tete = 0;
        for (int k = 1; k < notes.Count; k++)
            if (lues[k] > lues[tete]) tete = k;
        if (!candidat(tete)) return (-1, null);
        double seconde = double.NegativeInfinity;
        for (int k = 0; k < notes.Count; k++)
            if (k != tete && lues[k] > seconde) seconde = lues[k];
        string? cause = lues[tete] - seconde >= lecture.EcartEvident ? MarqueDAnticipation.Evidente
            : ui < lecture.ChanceIntuition ? MarqueDAnticipation.Intuition
            : null;
        return (tete, cause);
    }

    /// <summary>
    /// Les tirages de lecture imposés par la situation (clé « tirages_de_lecture ») à ce joueur pour la lecture de ce pas,
    /// et l'option de la passe au sol vers le receveur nommé, s'il est candidat pour lui ; sinon rien (les valeurs ne
    /// servent pas, et il tire dans le flux comme toujours).
    /// </summary>
    private (TiragesDeLectureImposes, int)? TiragesDuFichier(JoueurVu j, long pasJoue, List<NoteDOption> notes, double[] retards)
    {
        foreach (TiragesDeLectureImposes t in TiragesDeLecture)
        {
            if (t.Equipe != j.Equipe || t.Numero != j.Numero || t.Pas != pasJoue) continue;
            for (int k = 0; k < notes.Count; k++)
                if (notes[k].Option == OptionPasseAuSol && notes[k].Partenaire == t.Receveur && !double.IsNaN(retards[k])) return (t, k);
            return null;
        }
        return null;
    }

    /// <summary>
    /// Pour les tests et pour expliquer un départ : ce que lisent, sur cette photo, les défenseurs candidats de l'équipe
    /// sans ballon (R104), avec les tirages de « flux », sans poser aucune marque ni choisir « un seul par lecture ».
    /// Vide si personne ne peut lire à ce pas. Ne change rien à l'état de la Décision, sauf la préparation du pas.
    /// </summary>
    public IReadOnlyList<LectureDUnDefenseur> LecturesDuPas(PhotoDeLInstant photo, Hasard flux)
    {
        Preparer(photo);
        if (SansAnticipation || PorteurLisible(photo) is not JoueurVu porteur || _anticipationsDuPas[Rang(Autre(porteur.Equipe))] != null)
            return Array.Empty<LectureDUnDefenseur>();
        return Lire(photo, porteur, flux, out _, out _, out _);
    }

    /// <summary>
    /// Pour les tests et pour expliquer un départ : le retard À LA COUPE e_J (secondes) de ce défenseur sur la passe au
    /// sol du porteur vers ce receveur, tel que R104 le prend depuis le 2026-12-14 (NaN : « dans ses jambes », ou le
    /// porteur n'évalue pas cette passe ; +∞ : aucun point avant la rencontre), sa réaction, et s'il est candidat
    /// (0 &lt; e ≤ réaction). Aucun tirage ; ne change rien à l'état de la Décision, sauf la préparation du pas. Les rôles
    /// (preneur) ne sont pas lus ici : c'est le retard seul.
    /// </summary>
    public (double Retard, double Reaction, bool Candidat) RetardDeLecture(PhotoDeLInstant photo, JoueurVu porteur, JoueurVu defenseur, int receveur)
    {
        CoupeLue? c = Coupe(photo, porteur, defenseur, receveur);
        if (c == null) return (double.NaN, ReactionDe(defenseur), false);
        return (c.Retard, c.Reaction, c.Candidat);
    }

    /// <summary>
    /// R104, « Pour quel receveur » : le retard à la coupe e de ce défenseur sur cette passe et s'il est candidat. Depuis
    /// le 2026-12-15, e est le retard de 2.2f (LaLigneDePasse.FermetureDUnAdversaire : points lus en amont de W, « dans ses
    /// jambes » sur [ballon, W]) et il faut en plus que son point de coupe C existe ; avant (LectureDuPasseurJusquaD), e se
    /// lisait aux seuls Q_k, « dans ses jambes » sur [ballon, D]. NaN : « dans ses jambes » (R58 lui donne déjà ce contact).
    /// e ≤ 0 : déjà à l'heure, R57 l'enverra après la frappe. e > réaction (+∞ : aucun point avant la rencontre) : il ne
    /// peut pas passer devant le receveur.
    /// </summary>
    private (double Retard, bool Candidat) RetardEtCandidat(PassePrevue passe, AdversaireDeLaLigne lui)
    {
        double e = LectureDuPasseurJusquaD ? LaLigneDePasse.RetardALaCoupeSurLesQk(_ligne, passe, lui) : LaLigneDePasse.FermetureDUnAdversaire(_ligne, passe, lui).Retard;
        bool candidat = !double.IsNaN(e) && e > 0.0 && e <= lui.Reaction
            && (LectureDuPasseurJusquaD || LaLigneDePasse.PointDeCoupe(_ligne, passe, lui) != null);
        return (e, candidat);
    }

    /// <summary>
    /// Pour les tests (test de sens 10) et pour expliquer un départ : sur la passe au sol du porteur vers ce receveur,
    /// la rencontre W du receveur et le point de coupe C de ce défenseur, avec leur abscisse sur la trajectoire prévue
    /// (mètres depuis le ballon), positions dans le repère de l'équipe du porteur ; le retard à la coupe et la réaction
    /// du défenseur. C est rien s'il n'a aucun point à temps en amont de W. Rien si le porteur n'évalue pas cette passe.
    /// </summary>
    public CoupeLue? Coupe(PhotoDeLInstant photo, JoueurVu porteur, JoueurVu defenseur, int receveur)
    {
        Preparer(photo);
        Scene s = Regarder(photo, porteur);
        AdversaireDeLaLigne lui = AdversaireDeLaLigne(defenseur, U(s.Sens, defenseur.X), V(s.Sens, defenseur.Y));
        var prevues = new List<PassePrevue?>();
        List<NoteDOption> notes = Evaluer(s, seulementLesPasses: false, flux: null, PasDePossession(photo), prevues);
        for (int k = 0; k < notes.Count; k++)
        {
            NoteDOption o = notes[k];
            if (o.Option != OptionPasseAuSol || o.Partenaire != receveur) continue;
            foreach ((JoueurVu Joueur, double U, double V) p in s.Partenaires)
                if (p.Joueur.Numero == receveur)
                {
                    PassePrevue passe = prevues[k] ?? LaLigneDePasse.Prevoir(_ligne, s.U, s.V, o.U, o.V, AdversaireDeLaLigne(p.Joueur, p.U, p.V));
                    (double wu, double wv, double ws) = passe.Rencontre;
                    (double e, bool candidat) = RetardEtCandidat(passe, lui);
                    return new CoupeLue(wu, wv, ws, LaLigneDePasse.PointDeCoupe(_ligne, passe, lui), e, lui.Reaction) { Candidat = candidat };
                }
        }
        return null;
    }

    /// <summary>
    /// Pour les tests et pour expliquer une lecture : le rôle de ce joueur en zone de danger à ce pas, tel que R104 le lit
    /// (« preneur », « couvreur », « fermeur », ou rien), et, pour un preneur, le numéro de l'attaquant qu'il garde.
    /// Aucun tirage ; ne change rien à l'état de la Décision, sauf la préparation du pas.
    /// </summary>
    public (string? Role, int? Garde) RoleEnZoneLu(PhotoDeLInstant photo, JoueurVu j)
    {
        Preparer(photo);
        int i = -1;
        for (int k = 0; k < photo.Joueurs.Count; k++)
            if (photo.Joueurs[k].Equipe == j.Equipe && photo.Joueurs[k].Numero == j.Numero) { i = k; break; }
        if (i < 0 || i >= _rolesDuPas.Length) return (null, null);
        string? role = _rolesDuPas[i] switch
        {
            RoleEnZone.Preneur => "preneur",
            RoleEnZone.Couvreur => "couvreur",
            RoleEnZone.Fermeur => "fermeur",
            _ => null,
        };
        return (role, i < _gardesDuPas.Length ? _gardesDuPas[i] : null);
    }

    private double ReactionDe(JoueurVu j) => AdversaireDeLaLigne(j, 0.0, 0.0).Reaction;
}

/// <summary>
/// Ce que R104 calcule pour un défenseur et un receveur (pour les tests et pour expliquer un départ) : la rencontre W du
/// receveur (WU ; WV) et son abscisse WS sur la trajectoire prévue ; le point de coupe C (U ; V ; S), ou rien ; le
/// retard à la coupe et la réaction du défenseur, en secondes. Positions dans le repère de l'équipe du porteur.
/// </summary>
public sealed record CoupeLue(double WU, double WV, double WS, (double U, double V, double S)? C, double Retard, double Reaction)
{
    /// <summary>R104 : ce défenseur est-il candidat pour ce receveur (0 &lt; retard ≤ réaction, et, depuis le tour 2 du 15, C existe) ?</summary>
    public bool Candidat { get; init; }
}

