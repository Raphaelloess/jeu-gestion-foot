using Jeu.Match.Agents.Etat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Decision;

/// <summary>Les trois notes de R76 pour un défenseur, sur une photo : pour les tests et pour expliquer un choix. « Couper » est absente sans partenaire X.</summary>
public sealed record NotesDuDefenseur(double Cadrer, double? Couper, double Presser, string Option, int? PartenaireX);

/// <summary>
/// LE DÉFENSEUR DÉSIGNÉ, tâche 2.2a2 (spécification, section J, R75 et R76, avec leurs précisions du
/// 2026-12-11 ; plan technique, détail de 2.2a). C'est le « défenseur face au porteur » du chapitre 7 : dans
/// l'équipe sans ballon, un seul joueur sort sur le porteur, et choisit de le cadrer, de couper une ligne de
/// passe ou de le presser. Tous les autres gardent leur placement.
///
/// QUAND une équipe désigne (T2) : (a) au premier pas où il y a un porteur ; (b) quand le porteur n'est plus
/// celui de la désignation précédente ; (c) quand le défenseur désigné ne peut plus l'être ; (e) (R106, 2026-12-15)
/// quand il est dépassé et qu'un partenaire non dépassé a le porteur à portée ; (d) sinon « defense.periode » pas
/// après la précédente. Une désignation qui ne retient personne compte. Dès qu'il n'y a plus de porteur, plus de
/// désignation, sans attendre. Le choix préfère un joueur non dépassé, et à une désignation de période le couvreur
/// du désigné en place est écarté (R106 : voir CompenserUnPartenaireDepasse.cs).
/// R115 (2026-12-15), allumée sauf interrupteur de test : le choix se fait sur le temps pour atteindre le point de cadrage
/// (porteur prolongé), en deux rangs, et le cas (e) est relu ; elle remplace le rang de R106, son cas (e) et l'écartement
/// du couvreur (voir SortirSurLePorteur.cs). Les cas (a) à (d) ne changent pas.
///
/// MÉMOIRE : aucune. La Décision calcule la désignation, la boucle l'écrit dans l'état, et la Décision la
/// relit dans la photo des pas suivants (point 6 du détail de 2.2a). Au pas où elle désigne, la photo est
/// déjà prise : ce pas-là, les joueurs décident avec la désignation qu'elle vient de calculer.
///
/// LE HASARD : aucun tirage. R75 et R76 sont des calculs ; le flux « decision » garde son ordre.
///
/// Quel réglage tactique change quel comportement (un test par ligne, tests/Match.Agents.Decision) :
/// - curseur « effort_pressing » (rôle défense) → le rayon de sortie du joueur (R75 ; S05, S30 : 4 m au
///   cran 1, 8 m au cran 3) et sa note « presser » (R76 ; S30 : il cadre au cran 1, il presse au cran 5).
/// </summary>
public sealed partial class DecisionDesJoueurs
{
    public const string MotifInterception = "interception", MotifBallonLibre = "ballon_libre";

    /// <summary>Le curseur de rôle lu par le défenseur désigné (R75, R76).</summary>
    public const string CurseurEffortPressing = "effort_pressing";

    /// <summary>Les désignations valables à ce pas, A puis B : celles de la photo, remplacées par celles que ce pas vient d'annoncer.</summary>
    private readonly DesignationVue?[] _designationsDuPas = new DesignationVue?[2];

    private static int Rang(string equipe) => equipe == "A" ? 0 : 1;

    private static string Autre(string equipe) => equipe == "A" ? "B" : "A";

    // ------------------------------------------------------------------ R75 : qui est le porteur

    /// <summary>
    /// Le porteur pour R75 et R76 (précisions, T4), ou rien. Deux cas seulement : le ballon est « tenu » par un
    /// joueur de champ, remise jouée (le tireur qui tient le ballon avant sa remise n'est pas encore un porteur :
    /// personne ne le cadre ni ne le tacle avant la remise) ; ou le ballon est « libre » et le dernier contrôle
    /// a été raté par un joueur de champ de l'équipe en possession, que personne n'a touché depuis.
    /// Jamais le gardien provisoire ; jamais pendant un ballon mort.
    /// </summary>
    public static JoueurVu? PorteurPourLaDefense(PhotoDeLInstant photo)
    {
        JoueurVu? porteur = null;
        if (photo.Ballon.Etat == BallonSurLeTerrain.Tenu)
        {
            if (photo.RemiseAJouer != null) return null;
            porteur = Chercher(photo, photo.Ballon.EquipeDuPorteur, photo.Ballon.NumeroDuPorteur);
        }
        else if (photo.Ballon.Etat == BallonSurLeTerrain.Libre && photo.ControleRatePar is JoueurNomme rate && rate.Equipe == photo.Possession)
        {
            porteur = Chercher(photo, rate.Equipe, rate.Numero);
        }
        return porteur == null || porteur.EstGardien ? null : porteur;
    }

    private static JoueurVu? Chercher(PhotoDeLInstant photo, string? equipe, int? numero)
    {
        if (equipe == null || numero == null) return null;
        foreach (JoueurVu j in photo.Joueurs)
            if (j.Equipe == equipe && j.Numero == numero) return j;
        return null;
    }

    // ------------------------------------------------------------------ R75 : qui peut être désigné

    /// <summary>
    /// Vrai si ce joueur peut être désigné au pas « pasJoue » (précisions de R75) : un joueur de champ qui
    /// décide (ni figé, ni déplacé par la situation, ni à cible imposée), que R57 n'envoie pas vers le ballon
    /// (motif « interception » ou « ballon_libre » dans la photo : T1) et qui n'est pas éliminé (R84).
    /// R105 (tâche 2.2i) : ni un joueur « en anticipation » ; il n'est donc ni désigné (R75), ni preneur, ni couvreur
    /// (R101), ni fermeur (R100), qui passent tous par ce test.
    /// </summary>
    private bool PeutEtreDesigne(JoueurVu j, long pasJoue) =>
        EstDeChamp(j)
        && !EstEnAnticipation(j)
        && !_sansDecision.Contains((j.Equipe, j.Numero))
        && j.Motif != MotifInterception && j.Motif != MotifBallonLibre
        && !(j.ElimineJusquAuPas is long fin && fin >= pasJoue);

    /// <summary>R75 : le rayon de sortie du joueur, « defense.rayon_sortie » × (1 + s(effort_pressing) × « defense.part_sortie »).</summary>
    public double RayonDeSortie(JoueurVu j) =>
        _d.RayonSortie * (1.0 + TactiqueDeLEquipe.S(EffortPressing(j)) * _d.PartSortie);

    private long EffortPressing(JoueurVu j) =>
        Trouver(j.Equipe).Tactique.Curseur(j.Emplacement!.Value, TactiqueDeLEquipe.RoleDefense, CurseurEffortPressing);

    /// <summary>
    /// R57, appliquée au porteur (précisions de R75) : réaction + durée de course, départ arrêté, sur la
    /// distance au porteur moins « controle.rayon ». Réaction (tâche 2.2e) : « anticipation.reaction_moyenne »
    /// + « anticipation.reaction_ecart » × (1 − 2 n(anticipation)), la même formule que R57 : elle ne sert ici qu'à classer
    /// les candidats, la part commune s'annule et seule compte la différence due à l'anticipation.
    /// Vitesse et accélération maximales : R7 (le gardien n'est jamais candidat).
    /// </summary>
    public double TempsDAccesAuPorteur(JoueurVu j, JoueurVu porteur)
    {
        double reaction = TempsDeReaction.EnSecondes(_d.ReactionMoyenne, _d.ReactionEcart, j.Attribut("anticipation"));
        double distance = Distance(j.X, j.Y, porteur.X, porteur.Y) - _d.ControleRayon;
        return reaction + DureeDeCourseDe(j, distance > 0.0 ? distance : 0.0);
    }

    // ------------------------------------------------------------------ R75 : quand et qui

    /// <summary>
    /// R75, R76 : les désignations à annoncer sur cette photo, une par équipe au plus, et celles qui valent à
    /// ce pas (<see cref="_designationsDuPas"/>). Une équipe désigne si elle défend face à un porteur, aux
    /// quatre moments de T2 ; elle annonce « plus de désignation » si elle en avait une et qu'il n'y a plus de
    /// porteur face à elle.
    /// </summary>
    private IReadOnlyList<AnnonceDeDesignation> Designer(PhotoDeLInstant photo)
    {
        long pasJoue = photo.Pas + 1;
        JoueurVu? porteur = PorteurPourLaDefense(photo);
        List<AnnonceDeDesignation>? annonces = null;
        foreach (string equipe in new[] { "A", "B" })
        {
            DesignationVue? avant = photo.DesignationDe(equipe);
            DesignationVue? maintenant = avant;
            char cause = ' ';
            // Le porteur que suivent les compteurs de ce pas : celui de la photo, ou (R126) le porteur attendu R* pendant un vol.
            JoueurVu? porteurSuivi = porteur;
            if (porteur == null && PasseAttenduePour(photo, equipe) is PasseAttendue passe)
            {
                // R126 (chantier 1, éteinte par défaut) : pas de porteur, mais une passe au sol en vol vers un receveur nommé :
                // un défenseur est désigné sur le receveur attendu (voir PresserSurLaPasse.cs).
                maintenant = DesignerEnVol(photo, equipe, passe, avant, pasJoue, out bool annonce, out cause);
                if (annonce) (annonces ??= new()).Add(new AnnonceDeDesignation(equipe, maintenant));
                porteurSuivi = passe.Attendu;
            }
            else if (porteur == null || porteur.Equipe == equipe)
            {
                // Plus de porteur face à cette équipe (passe, tir, ballon mort, ballon perdu ou gagné) : plus de désignation.
                maintenant = null;
                if (avant != null) (annonces ??= new()).Add(new AnnonceDeDesignation(equipe, null));
            }
            else if (avant == null                                                                  // (a)
                || avant.NumeroDuPorteurVu != porteur.Numero                                        // (b)
                || avant.NumeroDuDefenseur is int n && !(Chercher(photo, equipe, n) is JoueurVu d && PeutEtreDesigne(d, pasJoue))) // (c)
            {
                cause = avant == null ? 'a' : avant.NumeroDuPorteurVu != porteur.Numero ? 'b' : 'c';
                maintenant = AccesAuPointEteint
                    ? Designation(photo, equipe, porteur, pasJoue)
                    : DesignationDeR115(photo, equipe, porteur, pasJoue, avant?.NumeroDuDefenseur);
                (annonces ??= new()).Add(new AnnonceDeDesignation(equipe, maintenant));
            }
            else if (CasF(photo, equipe, porteur, avant, pasJoue, out DesignationVue? fermeture))   // (f), R160
            {
                // R160, 2 (lot de corrections du diagnostic, éteinte dans le jeu) : un porteur libre près de la surface,
                // personne de désigné sur lui : quelqu'un sort (rang 1, 2, sinon 3). Personne de trouvé : CasF rend faux,
                // rien n'est annoncé, et les cas (e) et (d) se lisent comme sans la règle.
                cause = 'f';
                maintenant = fermeture;
                (annonces ??= new()).Add(new AnnonceDeDesignation(equipe, maintenant));
            }
            else if (SortieGardee && SortantReleve(photo, equipe, porteur, avant, pasJoue, out DesignationVue? remplacement)) // (e) selon R161
            {
                // R161, 2 à 4 (éteinte dans le jeu) : le sortant n'est relevé que dépassé, rappelé par R123, ou devancé nettement.
                cause = 'e';
                maintenant = remplacement;
                (annonces ??= new()).Add(new AnnonceDeDesignation(equipe, maintenant));
                CompteursDeLaDesignation.RelaisDuCasE[Rang(equipe)]++;
            }
            else if (!SortieGardee && !AccesAuPointEteint && CasERelu(photo, equipe, porteur, avant, pasJoue))      // (e) relu, R115
            {
                // Une désignation entière, qui remet à zéro le compte de la période ; le désigné en place n'est pas de rang 1.
                cause = 'e';
                maintenant = RelaisDeR115(photo, equipe, porteur, pasJoue, avant.NumeroDuDefenseur!.Value);
                (annonces ??= new()).Add(new AnnonceDeDesignation(equipe, maintenant));
                CompteursDeLaDesignation.RelaisDuCasE[Rang(equipe)]++;
            }
            else if (AccesAuPointEteint && CasE(photo, equipe, porteur, avant, pasJoue))            // (e), R106
            {
                // Une désignation entière (le couvreur n'est pas écarté), qui remet à zéro le compte de la période.
                cause = 'e';
                maintenant = Designation(photo, equipe, porteur, pasJoue);
                (annonces ??= new()).Add(new AnnonceDeDesignation(equipe, maintenant));
                CompteursDeLaCompensation.Relais++;
            }
            else if (pasJoue - avant.Pas >= _d.Periode)                                             // (d)
            {
                // R115 allumée : le couvreur n'est plus écarté ; avec la retouche du tour 2, le désigné garde la sortie tant
                // qu'il n'est pas battu (retouche (3)). Éteinte, R106, tour 5 : le couvreur du désigné qui peut le rester ne
                // lui reprend pas sa place.
                cause = 'd';
                // Compteur (e) du chantier 1 (hors journal) : le désigné en place, encore à portée, perd-il la sortie faute de couverture ?
                bool sansCouverture = !AccesAuPointEteint && DesigneEnPlaceSansCouverture(photo, equipe, porteur, avant);
                maintenant = AccesAuPointEteint
                    ? Designation(photo, equipe, porteur, pasJoue, CouvreurAEcarter(photo, equipe, porteur, avant))
                    // R161, 3 : le désigné en place, que le test du pas n'a pas relevé, est redésigné (le compte repart).
                    : SortieGardee
                        ? PeriodeAvecSortieGardee(photo, equipe, porteur, pasJoue, avant)
                        : RetoucheEteinte
                            ? DesignationDeR115(photo, equipe, porteur, pasJoue, avant.NumeroDuDefenseur, memePorteur: true)
                            : PeriodeDeR115(photo, equipe, porteur, pasJoue, avant);
                (annonces ??= new()).Add(new AnnonceDeDesignation(equipe, maintenant));
                if (sansCouverture && maintenant.NumeroDuDefenseur != avant.NumeroDuDefenseur) CompteursDuPressingSurLaPasse.ChangementsFauteDeCouverture++;
            }
            // R181 (lot « jeu ouvert », éteinte dans le jeu), le cas « g » : le porteur que personne ne tient (aucun désigné, ou
            // un désigné dépassé) voit sortir le suivant, sans rayon de sortie ; un joueur au contact prend le relais.
            if (JeuOuvert.SuivantQuiSort && porteur != null && porteur.Equipe != equipe)
            {
                if (LeSuivantSort(photo, equipe, porteur, maintenant, avant, pasJoue) is DesignationVue suivant)
                {
                    bool dejaAnnoncee = !ReferenceEquals(maintenant, avant);
                    maintenant = suivant;
                    cause = 'g';
                    if (dejaAnnoncee) annonces![^1] = new AnnonceDeDesignation(equipe, maintenant);
                    else (annonces ??= new()).Add(new AnnonceDeDesignation(equipe, maintenant));
                    _sortiParLeCasG[Rang(equipe)] = (porteur.Numero, suivant.NumeroDuDefenseur!.Value);
                }
                else if (_sortiParLeCasG[Rang(equipe)] is (int p0, int d0) && !(maintenant?.NumeroDuPorteurVu == p0 && maintenant.NumeroDuDefenseur == d0))
                    _sortiParLeCasG[Rang(equipe)] = null;
            }
            else if (JeuOuvert.SuivantQuiSort) _sortiParLeCasG[Rang(equipe)] = null;
            // R127 (chantier 1, éteinte par défaut) : la suite d'une désignation faite pendant le vol, même porteur et même
            // désigné : une désignation refaite recopie l'option et le drapeau ; « ferme » passe à « presse » sur Σ4 ou Σ5.
            if (AvecDeclencheurs && porteur != null && porteur.Equipe != equipe && avant is { Declenchement: not null, NumeroDuDefenseur: not null }
                && maintenant != null && avant.NumeroDuPorteurVu == porteur.Numero && maintenant.NumeroDuDefenseur == avant.NumeroDuDefenseur)
            {
                DesignationVue suite = SuivreLeDeclenchement(photo, porteur, avant, maintenant, pasJoue);
                if (!ReferenceEquals(suite, maintenant))
                {
                    bool dejaAnnoncee = !ReferenceEquals(maintenant, avant);
                    maintenant = suite;
                    if (dejaAnnoncee) annonces![^1] = new AnnonceDeDesignation(equipe, maintenant);
                    else (annonces ??= new()).Add(new AnnonceDeDesignation(equipe, maintenant));
                }
            }
            // Compteurs (f), (h), (i), (j) de R115 (hors journal) : les désignations annoncées de ce pas, ou plus de désignation.
            if (annonces != null && annonces.Count > 0 && annonces[^1].Equipe == equipe)
            {
                SuivreLesAllersRetours(photo, equipe, maintenant == null ? null : porteurSuivi, maintenant, avant, cause, pasJoue);
                // Compteur (g) du lot 2 (hors journal) : la profondeur d'une nouvelle sortie d'un membre de la ligne.
                if (porteurSuivi != null && porteurSuivi.Equipe != equipe) MesurerLaProfondeur(photo, equipe, porteurSuivi, maintenant, avant);
            }
            _designationsDuPas[Rang(equipe)] = maintenant;
        }
        return annonces ?? (IReadOnlyList<AnnonceDeDesignation>)AucuneDesignation;
    }

    /// <summary>
    /// R75 (lecture unique, réponse à P5) : parmi les joueurs de champ de l'équipe qui défend qui peuvent être
    /// désignés et ont le porteur dans leur propre rayon de sortie (borne comprise), celui qui a le plus petit
    /// temps d'accès au porteur ; à égalité, le plus petit numéro. Puis R76 : son option. Sans candidat, une
    /// désignation qui ne retient personne.
    /// </summary>
    private DesignationVue Designation(PhotoDeLInstant photo, string equipe, JoueurVu porteur, long pasJoue, int? ecarte = null, bool sansCompter = false)
    {
        // « sansCompter » (duel prévu « comme le moteur », DP1) : le même choix, sans toucher aux compteurs hors journal.
        // R106 : deux classements tenus ensemble, les non-dépassés d'abord ; les dépassés ne servent que s'il n'y a aucun
        // non-dépassé. R106 éteinte : personne n'est dépassé, c'est R75 seule. « ecarte » : le couvreur que le tour 5 de R106
        // écarte à une désignation de période (rien sinon).
        JoueurVu? retenu = null, retenuDepasse = null, premierDeR75 = null;
        double meilleur = double.PositiveInfinity, meilleurDepasse = double.PositiveInfinity, meilleurDeR75 = double.PositiveInfinity;
        _ecarteParLaProfondeur = _ecarteFauteDeCouverture = false;
        // La photo range les joueurs par numéro croissant : « < » garde le plus petit numéro à égalité.
        foreach (JoueurVu j in photo.Joueurs)
        {
            if (j.Equipe != equipe || j.Numero == ecarte || !EstCandidat(j, porteur, pasJoue)) continue;
            // R123 et R119 avec R115 éteinte (précision P2, tests seulement) : la mesure au départ arrêté, pour ces filtres seulement.
            char ecart = EcartDeLaSortie(photo, j, porteur);
            if (ecart != '\0')
            {
                if (ecart == 'p') _ecarteParLaProfondeur = true;
                else _ecarteFauteDeCouverture = true;
                continue;
            }
            double temps = TempsDAccesAuPorteur(j, porteur);
            if (temps < meilleurDeR75) { meilleurDeR75 = temps; premierDeR75 = j; }
            if (!CompensationEteinte && EstDepasse(photo, j, porteur))
            {
                if (temps < meilleurDepasse) { meilleurDepasse = temps; retenuDepasse = j; }
            }
            else if (temps < meilleur) { meilleur = temps; retenu = j; }
        }
        // Compteur hors journal : le rang a écarté un dépassé que R75 seule aurait retenu.
        if (!sansCompter && retenu != null && premierDeR75 != null && premierDeR75 != retenu) CompteursDeLaCompensation.RangDecisif++;
        retenu ??= retenuDepasse;
        // Compteurs (a) et (f) du lot 2 (hors journal), comme dans DesignationDeR115 ; lot éteint, rien n'est compté.
        if (!sansCompter) CompterLesEcarts(retenu == null);
        return OptionDuDesigne(photo, porteur, pasJoue, retenu);
    }

    /// <summary>
    /// Après le choix du joueur (R75 et R106, ou R115) : la désignation qui le retient, avec son option (R98 en zone de
    /// danger, R76 ailleurs) ; sans joueur, une désignation qui ne retient personne.
    /// </summary>
    private DesignationVue OptionDuDesigne(PhotoDeLInstant photo, JoueurVu porteur, long pasJoue, JoueurVu? retenu)
    {
        if (retenu == null) return new DesignationVue(pasJoue, porteur.Numero, null, null, null);
        // R98 (précision du 2026-12-13, tour 2) : une désignation faite en zone de danger, ballon entré de toute la
        // marge (h = 1), enregistre « cadrer », sans partenaire X, et ne calcule pas les trois notes.
        ZoneDeDanger zone = Zone(photo, photo.SensDe(retenu.Equipe));
        if (zone.EnZone && zone.H >= 1.0) return new DesignationVue(pasJoue, porteur.Numero, retenu.Numero, DesignationDuDefenseur.Cadrage, null);
        NotesDuDefenseur notes = Noter(photo, retenu, porteur);
        return new DesignationVue(pasJoue, porteur.Numero, retenu.Numero, notes.Option, notes.PartenaireX);
    }

    // ------------------------------------------------------------------ R76 : les trois notes

    /// <summary>
    /// R76, au pas de la désignation, sur l'état du pas (la photo). Valeurs des lieux pour l'équipe du porteur (R34).
    /// - Cadrer : « cadrer_base » + « cadrer_danger » × V(porteur).
    /// - Couper : « couper_base » + « couper_valeur » × max(0, V(X) − V(porteur)), X étant le coéquipier de champ
    ///   du porteur de plus haute valeur (à égalité, le plus petit numéro) parmi ceux dont le segment [porteur, X]
    ///   passe à « portee_coupe » ou moins du défenseur ; sans X, pas de note.
    /// - Presser : « presser_base » + « presser_curseur » × s(effort_pressing) − « presser_par_metre » × distance,
    ///   plus « presser_ballon_libre » si le ballon n'est pas « tenu » (le contrôle raté).
    /// La plus haute ; à égalité, dans cet ordre.
    /// </summary>
    public NotesDuDefenseur Noter(PhotoDeLInstant photo, JoueurVu defenseur, JoueurVu porteur)
    {
        int sens = photo.SensDe(porteur.Equipe);
        double vPorteur = ValeurDuLieu(U(sens, porteur.X), V(sens, porteur.Y));
        double cadrer = _d.CadrerBase + _d.CadrerDanger * vPorteur;

        JoueurVu? x = null;
        double vX = 0.0;
        foreach (JoueurVu j in photo.Joueurs)
        {
            if (j.Equipe != porteur.Equipe || j.EstGardien || j.Numero == porteur.Numero) continue;
            (double qx, double qy) = PointDuSegment(defenseur.X, defenseur.Y, porteur.X, porteur.Y, j.X, j.Y, 0.0);
            if (Distance(defenseur.X, defenseur.Y, qx, qy) > _d.PorteeCoupe) continue;
            double v = ValeurDuLieu(U(sens, j.X), V(sens, j.Y));
            if (x == null || v > vX) { x = j; vX = v; }
        }
        double? couper = x == null ? null : _d.CouperBase + _d.CouperValeur * (vX > vPorteur ? vX - vPorteur : 0.0);

        double presser = _d.PresserBase + _d.PresserCurseur * TactiqueDeLEquipe.S(EffortPressing(defenseur))
            - _d.PresserParMetre * Distance(defenseur.X, defenseur.Y, porteur.X, porteur.Y)
            + (photo.Ballon.Etat == BallonSurLeTerrain.Tenu ? 0.0 : _d.PresserBallonLibre);

        string option = DesignationDuDefenseur.Cadrage;
        double meilleure = cadrer;
        if (couper is double c && c > meilleure) { option = DesignationDuDefenseur.CoupeLigne; meilleure = c; }
        if (presser > meilleure) option = DesignationDuDefenseur.Pressing;
        return new NotesDuDefenseur(cadrer, couper, presser, option, option == DesignationDuDefenseur.CoupeLigne ? x!.Numero : null);
    }

    // ------------------------------------------------------------------ R76 : la cible, à chaque pas

    /// <summary>
    /// R76 (précisions, T2) : la cible du défenseur désigné, recalculée à chaque pas sur la photo ; l'option
    /// (et le partenaire X) restent ceux de la désignation. Allure 1, motif : le nom de l'option, même quand la
    /// cible est déjà l'endroit où il se trouve. Rend, pour chaque rang de la photo, la cible qui remplace
    /// celle du placement (R29 : R75 est la dernière correction de l'équipe sans ballon).
    /// </summary>
    private void CiblerLesDefenseursDesignes(PhotoDeLInstant photo, Cible?[] cibles)
    {
        foreach (string equipe in new[] { "A", "B" })
        {
            _taclesDuPas[Rang(equipe)] = null;
            _tacleDonne[Rang(equipe)] = null;
            if (_designationsDuPas[Rang(equipe)] is not DesignationVue d || d.NumeroDuDefenseur is not int numero || d.Option == null) continue;
            // R126.5 : pendant le vol de la passe attendue, le porteur de la désignation est R* (R placé en W, à l'arrêt).
            JoueurVu? porteur = PorteurDeLaDesignation(photo, equipe, d, out bool enVol);
            if (porteur == null) continue;
            ZoneDeDanger zone = Zone(photo, photo.SensDe(equipe));
            for (int i = 0; i < photo.Joueurs.Count; i++)
            {
                JoueurVu j = photo.Joueurs[i];
                if (j.Equipe != equipe || j.Numero != numero) continue;
                (Geste? tacle, double x, double y, double allure, string motif) = GesteEtCibleDuDesigne(photo, j, porteur, d, zone, enVol);
                if (tacle != null)
                {
                    _taclesDuPas[Rang(equipe)] = (numero, tacle);
                    // Compteur (c) du lot « valeur de la possession » (hors journal) : le pas joué, le tacleur, le porteur visé.
                    _tacleDonne[Rang(equipe)] = (photo.Pas + 1, numero, porteur.Numero);
                }
                cibles[i] = new Cible(x, y, allure, motif);
            }
        }
        // R263 (lot 45, éteinte dans le jeu) : sans tacle du désigné, un autre défenseur à portée qui pense gagner le ballon tacle.
        LeSecondDefenseurTacle(photo);
    }

    /// <summary>
    /// Ce que fait le désigné « j » à ce pas, face à « porteur », avec la désignation « d » (son option, son partenaire X) :
    /// son geste TACLER s'il en tente un (R102 puis R80), sa cible, son allure (R124) et son motif. UN SEUL EXEMPLAIRE : le
    /// moteur l'appelle sur la photo du pas (CiblerLesDefenseursDesignes) ; le porteur qui prévoit le duel l'appelle sur ses
    /// états projetés (LeDuelPrevu.cs, DP2 de la reprise du 2026-12-21), avec « agressiviteSupposee » = 0 (PV-5).
    ///
    /// R102, à chaque pas et à toute distance : ni couvert ni dernier, il retarde. Pas de geste ; s'il PRESSE, sa cible
    /// devient le point de cadrage, motif « cadrage » (correction du tour 4, tranchée par design-tactique le 2026-12-15).
    /// S'il COUPE, il garde sa cible et son motif « coupe_ligne » : fermer la ligne entre le porteur et un receveur, c'est
    /// déjà retarder sans s'engager (D6, G2, G3) ; quitter la ligne rouvrirait la passe. S'il cadre, il cadre déjà. L'option
    /// et le partenaire X de la désignation restent inchangés : il reprend la cible de son option dès que (a) ou (b)
    /// redevient vraie. Couvert ou dernier : R80 décide du tacle. R127.4 : Σ5 (mauvais contrôle) lève R102 pour ce pas.
    /// En vol, R80 ne rend jamais de geste : R* ne tient pas le ballon (aucun tacle en vol, R114).
    /// </summary>
    private (Geste? Tacle, double X, double Y, double Allure, string Motif) GesteEtCibleDuDesigne(PhotoDeLInstant photo, JoueurVu j, JoueurVu porteur,
        DesignationVue d, ZoneDeDanger zone, bool enVol, double? agressiviteSupposee = null)
    {
        string option = d.Option!;
        Geste? tacle = null;
        bool retarde = false;
        if (!SansTacleNiDribble)
        {
            if (R102Levee(photo, porteur, d) || CouvertOuDernier(photo, j, porteur)) tacle = TacleSelonR80(photo, j, porteur, agressiviteSupposee);
            else
            {
                retarde = true;
                if (option == DesignationDuDefenseur.Pressing) option = DesignationDuDefenseur.Cadrage;
            }
        }
        (double x, double y, string motif) = CibleDuPas(photo, j, porteur, option, d, zone, enVol);
        // R124 (cycle 2.6, lot 2) : hors zone, celui qui cadre ou presse ralentit en approchant ; sinon l'allure 1 de R76.
        // R126.5 : en vol, « presser » court à l'allure 1 ; déclassé par R102, il suit son motif « cadrage » (lecture 2).
        double allure = AvecApprocheFreinee && !zone.EnZone && (motif == DesignationDuDefenseur.Cadrage || (motif == DesignationDuDefenseur.Pressing && !enVol))
            ? AllureDApproche(j, porteur, x, y)
            : 1.0;
        // R180 (lot « jeu ouvert », éteinte dans le jeu) : celui qui retarde ne recule pas aussi vite que le porteur vient sur lui.
        if (JeuOuvert.RetardQuiRalentit && retarde && !enVol && RetardQuiRalentit(photo, j, porteur) && allure > _r.AllureBase)
        {
            allure = _r.AllureBase;
            if (!_enPrevisionDuDuel) CompteursDuJeuOuvert.RetardsRalentis++;
        }
        return (tacle, x, y, allure, motif);
    }

    /// <summary>
    /// La cible du désigné à ce pas, option du pas déjà fixée (R102 appliquée) : celle de <see cref="CibleDuDesigne"/> ; en
    /// vol (R126.5), K* pour « cadrer » comme pour « presser » (il ne dispute pas le ballon au chasseur de R57), le motif
    /// restant celui de l'option. Un seul exemplaire, pour la cible posée et pour celle que R118 et R121 calculent d'avance.
    /// </summary>
    private (double X, double Y, string Motif) CibleDuPas(PhotoDeLInstant photo, JoueurVu j, JoueurVu porteur, string option, DesignationVue d, ZoneDeDanger zone, bool enVol) =>
        enVol
            ? CoupeVersLaLigneDeTir(photo, j, CibleDuDesigne(photo, j, porteur, DesignationDuDefenseur.Cadrage, null, zone, motifDeBase: option))
            // R152 (chantier 4, éteinte dans le jeu) : en zone, couvert ou dernier (le test de R102, positions réelles), il engage.
            : CibleDuDesigne(photo, j, porteur, option, Chercher(photo, porteur.Equipe, d.NumeroDuPartenaireX), zone,
                engage: DefenseCollective.EngagementCouvert && zone.EnZone && CouvertOuDernier(photo, j, porteur)
                    // R213 (lot 16, éteinte dans le jeu) : dans sa surface, ou si le porteur y sera avant la décision suivante, il contient à 2 m au lieu d'engager.
                    && !(Lot16.ContenirDansSaSurface && PorteurDansOuVersLaSurface(photo, j, porteur)));

    /// <summary>
    /// R216 (lot 16, éteinte dans le jeu) : le désigné qui ne peut pas être à K* (la cible « cadrage » de R126.5, à 2 m de W) en
    /// k_W + « controle.delai » pas au plus, pendant le vol d'une passe attendue qui arrive près du but (u de W ≤ 24,5 m), vise
    /// le point Q(s) du segment W–but à s mètres de W : le plus petit s (2,0 m à (2,0 + |WG|)/2, par pas de 0,5 m) atteint dans
    /// ce délai ; aucun : celui du plus petit temps, à égalité le plus petit s. Le temps est la durée de course départ arrêté (mesure de R115).
    /// Le motif reste celui de la cible de R126.5 (le motif « ligne_de_tir » de la spécification n'est pas écrit : il serait inconnu du journal).
    /// </summary>
    private (double X, double Y, string Motif) CoupeVersLaLigneDeTir(PhotoDeLInstant photo, JoueurVu j, (double X, double Y, string Motif) cible)
    {
        if (!Lot16.CoupeVersLaLigneDeTir || !_lot14.FermetureDesLaFrappe || LaPasseAttendue(photo) is not PasseAttendue p || p.EquipeQuiDefend != j.Equipe) return cible;
        int sens = photo.SensDe(j.Equipe);
        if (U(sens, p.Wx) > 24.5) return cible;
        long delai = p.KW + _p.ControleDelai;
        long Pas(double x, double y)
        {
            double duree = DureeDeCourseDe(j, Distance(j.X, j.Y, x, y));
            long k = (long)(duree / DureeDuPas - 1e-9);
            return k < duree / DureeDuPas - 1e-9 ? k + 1 : k;
        }
        if (Pas(cible.X, cible.Y) <= delai) return cible;
        double gx = -sens * _longueur / 2.0, gy = 0.0;
        double wg = Distance(p.Wx, p.Wy, gx, gy);
        if (!(wg > 0.0)) return cible;
        double ux = (gx - p.Wx) / wg, uy = (gy - p.Wy) / wg;
        double sMax = (2.0 + wg) / 2.0;
        double meilleurS = 2.0; long meilleurK = long.MaxValue;
        for (double sd = 2.0; ; sd += 0.5)
        {
            double sv = sd > sMax ? sMax : sd;
            double qx = p.Wx + sv * ux, qy = p.Wy + sv * uy;
            long k = Pas(qx, qy);
            if (k <= delai) return (qx, qy, cible.Motif);
            if (k < meilleurK) { meilleurK = k; meilleurS = sv; }
            if (sd >= sMax) break;
        }
        return (p.Wx + meilleurS * ux, p.Wy + meilleurS * uy, cible.Motif);
    }

    /// <summary>R213 : le porteur est dans la surface du défenseur, ou y sera dans « decision.periode » pas (0,1 s chacun) à sa vitesse actuelle.</summary>
    private bool PorteurDansOuVersLaSurface(PhotoDeLInstant photo, JoueurVu j, JoueurVu porteur)
    {
        int sens = photo.SensDe(j.Equipe);
        double dt = _p.Periode * 0.1;
        bool Dedans(double x, double y) => U(sens, x) <= 16.5 && Maths.Absolu(V(sens, y)) <= 20.16;
        return Dedans(porteur.X, porteur.Y) || Dedans(porteur.X + porteur.Vx * dt, porteur.Y + porteur.Vy * dt);
    }

    /// <summary>
    /// La cible du désigné et son motif, une fois son option fixée pour ce pas (R102 déjà appliquée) : celle de l'option
    /// (R76), glissée vers le cadrage intérieur en zone de danger (R98), bornée au terrain. « porteur » et « x » (le
    /// partenaire X, rien s'il manque) sont ceux de la photo, ou (R115, retouche (2)) les mêmes prolongés au temps t.
    /// </summary>
    private (double X, double Y, string Motif) CibleDuDesigne(PhotoDeLInstant photo, JoueurVu j, JoueurVu porteur, string option, JoueurVu? x, ZoneDeDanger zone,
        string? motifDeBase = null, bool engage = false)
    {
        // R120 (cycle 2.6, lot 2) : hors zone, « cadrer » vise K_a (la passe la plus dangereuse, sinon l'intérieur) quand la
        // règle joue à ce pas ; sinon la cible de l'option, au bit près. Le cas se lit sur la photo, le point sur « porteur ».
        (double cx, double cy) = option == DesignationDuDefenseur.Cadrage && !zone.EnZone && AngleDuPas(photo, j.Equipe) is AngleDeSortie a
            ? PointDeCadrageEnAngle(photo.SensDe(j.Equipe), porteur.X, porteur.Y, a)
            : CibleDeLOption(photo, j, porteur, option, x);
        // R285 (lot 57, éteinte dans le jeu) : hors zone de danger, le désigné qui cadre le porteur qui avance se place sur sa trajectoire.
        if (option == DesignationDuDefenseur.Cadrage && !zone.EnZone && PointDeCadrageSurLaTrajectoire(photo, j, porteur) is (double tx, double ty)) { cx = tx; cy = ty; }
        // « motifDeBase » (R126.5, en vol) : le motif de l'option gardée quand la cible, elle, est celle du cadrage.
        string motif = motifDeBase ?? option;
        if (zone.EnZone && zone.H > 0.0)
        {
            // R98 : en zone de danger, il cadre côté but, à l'intérieur, quelle que soit l'option gardée. Dans la
            // bande d'entrée (h < 1), sa cible glisse de celle de son option (C0) vers ce point (C1).
            // R152 : couvert ou dernier, C1 est le point à « tacle.distance » du porteur, sur le même segment ; motif « engagement ».
            (double x1, double y1) = engage ? CadrageInterieur(photo, j, porteur, _duels.TacleDistance) : CadrageInterieur(photo, j, porteur);
            double nx = zone.H >= 1.0 ? x1 : cx + zone.H * (x1 - cx);
            double ny = zone.H >= 1.0 ? y1 : cy + zone.H * (y1 - cy);
            if (zone.H >= 1.0 || nx != cx || ny != cy) motif = engage ? MotifEngagement : DesignationDuDefenseur.Cadrage;
            cx = nx;
            cy = ny;
        }
        cx = Maths.Borner(cx, -_longueur / 2.0, _longueur / 2.0);
        cy = Maths.Borner(cy, -_largeur / 2.0, _largeur / 2.0);
        return (cx, cy, motif);
    }

    /// <summary>
    /// Cadrer : le point à « distance_cadrage » du porteur, sur le segment porteur – centre du but du défenseur
    /// (ce centre si le porteur en est plus près). Couper : le point du segment [porteur, X] le plus proche du
    /// défenseur, à « distance_cadrage » au moins du porteur. Presser : le porteur.
    /// </summary>
    private (double X, double Y) CibleDeLOption(PhotoDeLInstant photo, JoueurVu defenseur, JoueurVu porteur, string option, JoueurVu? partenaireX)
    {
        if (option == DesignationDuDefenseur.Cadrage)
        {
            double butX = -photo.SensDe(defenseur.Equipe) * _longueur / 2.0, butY = 0.0;
            double d = Distance(porteur.X, porteur.Y, butX, butY);
            if (d <= _d.DistanceCadrage) return (butX, butY);
            return (porteur.X + (butX - porteur.X) * _d.DistanceCadrage / d, porteur.Y + (butY - porteur.Y) * _d.DistanceCadrage / d);
        }
        if (option == DesignationDuDefenseur.CoupeLigne && partenaireX is JoueurVu x)
            return PointDuSegment(defenseur.X, defenseur.Y, porteur.X, porteur.Y, x.X, x.Y, _d.DistanceCadrage);
        return (porteur.X, porteur.Y);
    }

    /// <summary>Le point du segment [a, b] le plus proche de p, à « mini » au moins de a (ou b, si le segment est plus court).</summary>
    private static (double X, double Y) PointDuSegment(double px, double py, double ax, double ay, double bx, double by, double mini)
    {
        double longueur = Distance(ax, ay, bx, by);
        if (longueur == 0.0) return (ax, ay);
        double t = ((px - ax) * (bx - ax) + (py - ay) * (by - ay)) / longueur;
        t = Maths.Borner(t, mini < longueur ? mini : longueur, longueur);
        return (ax + (bx - ax) * t / longueur, ay + (by - ay) * t / longueur);
    }
}
