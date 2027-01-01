using Jeu.Match.Agents.Etat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// Chantier 3 : les neuf interrupteurs de R140 à R148, un par règle, tous éteints dans le jeu (hors du fichier de
/// réglages ; MoteurAgents les règle, mêmes noms avec « Avec »). Chacun n'éteint que sa règle ; ce que la spécification
/// appelle « sans effet sans » se lit dans les propriétés « …Lue » ci-dessous.
/// </summary>
public sealed record InterrupteursDeLaValeurDuJeu(
    bool UniteDeBut, bool LieuQuiLitLaDefense, bool CourseLibre, bool PerteLue, bool AttenteDuDemarquage,
    bool DribbleCommeLeDuel, bool CentreAileLibre, bool ConduiteLeLongDeLAile, bool TirSansRepli)
{
    public static readonly InterrupteursDeLaValeurDuJeu Eteints = new(false, false, false, false, false, false, false, false, false);
    public static readonly InterrupteursDeLaValeurDuJeu Allumes = new(true, true, true, true, true, true, true, true, true);

    /// <summary>R141 joue : sans effet sans R140.</summary>
    public bool LitLaDefense => UniteDeBut && LieuQuiLitLaDefense;
    /// <summary>R142 joue : sans effet sans R141.</summary>
    public bool LitLaCourseLibre => LitLaDefense && CourseLibre;
    /// <summary>R143 joue : sans effet sans R141.</summary>
    public bool LitLaPerte => LitLaDefense && PerteLue;
    /// <summary>R144 joue : sans effet sans R141.</summary>
    public bool AttendLeDemarquage => LitLaDefense && AttenteDuDemarquage;
    /// <summary>R145 joue : sans effet sans R140.</summary>
    public bool DribbleEstimeParLeDuel => UniteDeBut && DribbleCommeLeDuel;
    /// <summary>R146 joue : sans effet sans R140.</summary>
    public bool CentreSurAileLibre => UniteDeBut && CentreAileLibre;
    /// <summary>R148 joue : elle exige R140 et R141 (le moteur refuse le match sinon).</summary>
    public bool PlusDeTirDeRepli => TirSansRepli && LitLaDefense;
    public bool AuMoinsUn => UniteDeBut || LieuQuiLitLaDefense || CourseLibre || PerteLue || AttenteDuDemarquage
        || DribbleCommeLeDuel || CentreAileLibre || ConduiteLeLongDeLAile || TirSansRepli;
}

/// <summary>
/// Les trois valeurs de réglage du chantier 3 (spécification specs/moteur-de-match/06-chantier-3-valeur-du-jeu.md,
/// section 3), et deux valeurs que la Physique lisait seule (« conduite.part_vitesse », « passe.lobee_vitesse »). Aucune
/// n'est écrite dans le code : elles viennent de donnees/reglages/agents.json et se demandent ici, avant l'en-tête, que le
/// chantier soit allumé ou non. « menace.max » est ancrée sur une source (fiche tactique 06 : 3,7 à 4,2 % de buts sur les
/// tirs hors surface) ; les deux autres sont SANS SOURCE (points C3-6 et C3-7). Jamais réglées sur un nombre de buts ou de tirs.
/// </summary>
public sealed class ReglagesDeLaValeurDuJeu
{
    /// <summary>Les noms nouveaux, dans l'ordre du tableau de la section 3 de la spécification.</summary>
    public static readonly IReadOnlyList<string> Lus = new[] { "menace.max", "menace.points_de_tir", "course.distance_arret" };

    /// <summary>R140 : le haut de la carte de fond B, en probabilité de but.</summary>
    public double MenaceMax { get; }
    /// <summary>
    /// R141 : le nombre de points visés, à ras de terre et à pleine vitesse, pour la chance de tir d'un lieu. Lue tant que
    /// R165 (lot « valeur de la possession ») est éteinte ; R165 allumée, un lieu est jugé sur les 81 candidats du tir du
    /// porteur (R134) et cette valeur n'est plus lue.
    /// </summary>
    public int PointsDeTir { get; }
    /// <summary>R142 : la distance au but où la course libre s'arrête pour tirer.</summary>
    public double DistanceArret { get; }
    /// <summary>« conduite.part_vitesse » (R61) : v_c = cette part de la vitesse maximale du joueur.</summary>
    public double PartVitesseDeConduite { get; }
    /// <summary>« passe.lobee_vitesse » (R52) : la durée d'un vol lobé est sa distance divisée par cette vitesse.</summary>
    public double LobeeVitesse { get; }

    public ReglagesDeLaValeurDuJeu(LecteurDeReglages r, double valeurPlancher, double tirDistanceMax)
    {
        MenaceMax = r.Demander("menace.max");
        if (!(MenaceMax > valeurPlancher && MenaceMax <= 1.0))
            throw LecteurDeReglages.MauvaisReglage("menace.max", "une probabilité de but, plus grande que valeur.plancher et d'au plus 1 (égale au plancher, la carte de fond serait plate)");
        double points = r.Demander("menace.points_de_tir");
        if (!(points >= 1.0 && points <= 99.0 && points == (int)points))
            throw LecteurDeReglages.MauvaisReglage("menace.points_de_tir", "un nombre entier de points visés, de 1 à 99");
        PointsDeTir = (int)points;
        DistanceArret = r.Demander("course.distance_arret");
        if (!(DistanceArret >= 0.0 && DistanceArret <= tirDistanceMax))
            throw LecteurDeReglages.MauvaisReglage("course.distance_arret", "une distance en mètres, de 0 à la valeur de tir.distance_max");
        PartVitesseDeConduite = r.Demander("conduite.part_vitesse");
        LobeeVitesse = r.Demander("passe.lobee_vitesse");
    }
}

/// <summary>
/// R140, « L'échelle » : les douze constantes exprimées en « note », telles que la Décision les lit. R140 éteinte : la
/// valeur du fichier (facteur 1, au bit près). Allumée : la valeur du fichier × e, e = « menace.max » / « valeur.max »
/// (calculée, pas une valeur de réglage) : chaque préférence garde, face à la valeur du meilleur lieu, le poids qu'elle
/// avait (point C3-9, sans source). La Décision ne lit AUCUNE de ces douze valeurs ailleurs qu'ici : un test relit le code
/// source et échoue si l'une d'elles est lue sans passer par cette classe (test de sens 10).
/// </summary>
public sealed class ConstantesDeNote
{
    /// <summary>Les douze noms, dans l'ordre de la spécification (« L'échelle »).</summary>
    public static readonly IReadOnlyList<string> Noms = new[]
    {
        "decision.bruit", "decision.bruit_pression", "decision.bonus_longueur", "tir.bonus_role", "tir.bonus_tirs_de_loin",
        "centre.bonus_role", "conduite.bonus_role", "dribble.bonus_role", "degagement.note", "temporisation.usure",
        "lecture.ecart_evident", "lecture.bruit",
    };

    /// <summary>e : 1 quand R140 est éteinte.</summary>
    public double Echelle { get; }
    public double Bruit { get; }
    public double BruitPression { get; }
    public double BonusLongueur { get; }
    public double TirBonusRole { get; }
    public double TirBonusTirsDeLoin { get; }
    public double CentreBonusRole { get; }
    public double ConduiteBonusRole { get; }
    public double DribbleBonusRole { get; }
    public double DegagementNote { get; }
    public double TemporisationUsure { get; }
    public double LectureEcartEvident { get; }
    public double LectureBruit { get; }

    /// <summary>« duFichier » : les douze valeurs du fichier, dans l'ordre de <see cref="Noms"/>.</summary>
    public ConstantesDeNote(double echelle, IReadOnlyList<double> duFichier)
    {
        if (duFichier.Count != Noms.Count)
            throw new ArgumentException($"{Noms.Count} constantes de note attendues, {duFichier.Count} données.");
        Echelle = echelle;
        Bruit = duFichier[0] * echelle;
        BruitPression = duFichier[1] * echelle;
        BonusLongueur = duFichier[2] * echelle;
        TirBonusRole = duFichier[3] * echelle;
        TirBonusTirsDeLoin = duFichier[4] * echelle;
        CentreBonusRole = duFichier[5] * echelle;
        ConduiteBonusRole = duFichier[6] * echelle;
        DribbleBonusRole = duFichier[7] * echelle;
        DegagementNote = duFichier[8] * echelle;
        TemporisationUsure = duFichier[9] * echelle;
        LectureEcartEvident = duFichier[10] * echelle;
        LectureBruit = duFichier[11] * echelle;
    }

    /// <summary>La valeur lue par la Décision pour ce nom (un des douze de <see cref="Noms"/>).</summary>
    public double Lue(string nom) => nom switch
    {
        "decision.bruit" => Bruit,
        "decision.bruit_pression" => BruitPression,
        "decision.bonus_longueur" => BonusLongueur,
        "tir.bonus_role" => TirBonusRole,
        "tir.bonus_tirs_de_loin" => TirBonusTirsDeLoin,
        "centre.bonus_role" => CentreBonusRole,
        "conduite.bonus_role" => ConduiteBonusRole,
        "dribble.bonus_role" => DribbleBonusRole,
        "degagement.note" => DegagementNote,
        "temporisation.usure" => TemporisationUsure,
        "lecture.ecart_evident" => LectureEcartEvident,
        "lecture.bruit" => LectureBruit,
        _ => throw new ArgumentException($"« {nom} » n'est pas une constante de note."),
    };
}

/// <summary>
/// Notes du porteur, chantier 3 (modèle de données, section 12) : ce que l'option vaut en probabilité de but.
/// « Q » : la valeur du lieu où le ballon serait joué (R141) ; « T » : le moment t_D, en secondes (rien sans R141) ;
/// « Composante » : ce qui donne Q, « tir » (la chance de tir du lieu), « course » (la course libre, R142) ou « fond » (la
/// carte B) ; « CourseLibre » : s, les mètres de course libre ; « Presseur » : le numéro de l'adversaire que le porteur
/// imagine sortir (Π), ou rien ; « QAdv » : ce que vaut la perte (R143). Pour la temporisation avec R144 : « NEtoile », la
/// meilleure passe dans une demi-seconde, et « AttenteDe », le partenaire qui la donne (« passe_sol 9 »).
/// </summary>
public sealed record ValeurNotee(double Q, double? T, string Composante, int CourseLibre, int? Presseur, double QAdv)
{
    /// <summary>R156 (chantier 4, éteinte dans le jeu) : le numéro du couvreur que le porteur imagine (Π), ou rien (règle éteinte, pas de presseur, lieu sans tir).</summary>
    public int? CouvreurDePi { get; init; }
    /// <summary>R156, 3 (chantier 4, éteinte dans le jeu) : de combien de mètres, au plus, un membre de la ligne adverse recule dans la défense que le porteur imagine (Π) ; rien si elle n'y recule pas.</summary>
    public double? ReculDeLaLigneDePi { get; init; }
    public double? NEtoile { get; init; }
    public string? AttenteDe { get; init; }
    /// <summary>R146, 3 : pour le centre, la remise de la tête dont il vaut la valeur, « J1 vers J2 » ; rien sans J1 ou sans J2.</summary>
    public string? Remise { get; init; }
    /// <summary>Vrai si la temporisation vaut par l'attente : N* dépasse la valeur de rester sur place.</summary>
    public bool ParAttente => NEtoile is double n && n > Q;
    /// <summary>R164 (lot « valeur de la possession », éteinte dans le jeu) : V_0, la valeur de R141 du lieu ; « Q » est alors V_n. Rien, règle éteinte ou option qui ne lit pas V_n.</summary>
    public double? V0 { get; init; }
    /// <summary>R164 : S_n, la meilleure suite, quand elle dépasse V_0 (la composante est alors « suite ») ; rien sinon.</summary>
    public double? Suite { get; init; }
    /// <summary>R164 : la passe qui donne la suite (« passe_lobee 7 ») ; rien sans suite.</summary>
    public string? SuiteDe { get; init; }
    /// <summary>R166, R167 : le duel que le porteur prévoit pour une conduite ou une attente ; rien, règle éteinte ou autre option.</summary>
    public DuelPrevu? Duel { get; init; }
    /// <summary>R174 (lot « jeu ouvert », éteinte dans le jeu) : g0, la chance que le receveur garde le ballon jusqu'à la fin de son contrôle ; rien, règle éteinte, ou personne ne lui dispute la réception (g0 = g1 = 1).</summary>
    public double? GardeAuControle { get; init; }
    /// <summary>R174 : g1, la chance qu'il le garde jusqu'à sa première décision et une période de plus ; rien comme <see cref="GardeAuControle"/>.</summary>
    public double? GardeALaDecision { get; init; }
    /// <summary>R177 (lot « jeu ouvert ») : pour le centre vers un partenaire, son numéro, la part du vol (p_vol) et celle du premier contact (p_contact) ; rien sinon.</summary>
    public int? CentreVers { get; init; }
    public double? ReussiteDuVol { get; init; }
    public double? ReussiteDuContact { get; init; }
    /// <summary>R219 (lot 18, éteinte dans le jeu) : pour le centre, les quatre parts, c_tête, c_remise, Q_tête et Q_pied ; rien, règle éteinte (p_vol et p_contact ne sont alors pas lus).</summary>
    public DecisionDesJoueurs.CentreLu? CentreLu { get; init; }
    /// <summary>R222 (lot 21, éteinte dans le jeu) : pour une passe vers un partenaire large et libre, la préférence ajoutée à sa note ; rien sinon.</summary>
    public double? PreferenceDAile { get; init; }
}

/// <summary>
/// Compteurs hors journal « Valeur du jeu (R140 à R148) » : des signaux à comparer aux fiches de la Recherche, jamais des
/// cibles. Comptés à chaque décision du porteur, chantier allumé ou non (rien du match n'en dépend). Les passes par
/// direction, les changements d'aile et les dribbles réussis se lisent dans le journal (rapport du lot).
/// </summary>
public sealed class CompteursDeLaValeurDuJeu
{
    /// <summary>(a) Par option : combien de fois évaluée, combien de fois choisie.</summary>
    public SortedDictionary<string, long> Evaluees { get; } = new(StringComparer.Ordinal);
    public SortedDictionary<string, long> Choisies { get; } = new(StringComparer.Ordinal);
    /// <summary>(a) Temporisations choisies « par attente » (R144 : N* au-dessus de la valeur de rester).</summary>
    public long TemporisationsParAttente { get; set; }
    /// <summary>Décisions du porteur comptées.</summary>
    public long Decisions { get; set; }
    /// <summary>(c) Tirs choisis ; hors de la surface ; à la première décision après l'obtention ; retenus par R113.</summary>
    public long Tirs { get; set; }
    public long TirsHorsSurface { get; set; }
    public long TirsALaPremiereDecision { get; set; }
    public long TirsDeRepli { get; set; }
    /// <summary>(c) Au tir choisi, la composante de Q du lieu du tireur (celle de la temporisation) : « tir », « course », « fond ».</summary>
    public SortedDictionary<string, long> ComposanteAuTir { get; } = new(StringComparer.Ordinal);
    /// <summary>(e) Coût : lieux évalués (Q), chances de tir d'un lieu calculées (Qtir, Qcourse, QtirAdv), et celles que la réduction (b) a écourtées.</summary>
    public long LieuxEvalues { get; set; }
    public long ChancesDeLieu { get; set; }
    public long ChancesDeLaPerte { get; set; }
    /// <summary>(e) Lectures de R104 où aucun défenseur n'était candidat : les notes du porteur n'y sont plus calculées (réduction (e)).</summary>
    public long LecturesSansCandidat { get; set; }
    public long LecturesAvecCandidat { get; set; }

    internal static void Plus(SortedDictionary<string, long> compte, string cle) =>
        compte[cle] = compte.TryGetValue(cle, out long n) ? n + 1 : 1;
}

/// <summary>
/// LA VALEUR DU JEU DU PORTEUR (chantier 3 de l'audit du 2026-12-20, R140 à R148 ; spécification
/// specs/moteur-de-match/06-chantier-3-valeur-du-jeu.md, avec les lectures P1 à P9 de la relecture technique).
///
/// COMPORTEMENT RÉEL REPRODUIT (V1 à V9 de la spécification) : le porteur compare ses options sur une seule échelle, la
/// chance de marquer qui suit (chapitre 7 du doc ; modèles de valeur, fiche statistiques 04, P10) ; la qualité d'une
/// occasion dépend de la clarté du passage et de la pression plus que de la distance (fiche tactique 10, section 3 ; fiche
/// 08, sujet 6) ; un receveur derrière la ligne ou avec de l'espace est une menace (fiche 08, sujet 8) ; le côté faible
/// libéré par le bloc qui coulisse (fiche 08, sujets 5 et 7 ; fiche 09, collectif 2) ; attendre le démarquage plutôt que
/// passer par défaut (fiche 08, sujets 5 et 8) ; le un contre un face à un défenseur seul (fiche 06, T1 à T4) ; l'ailier
/// qui déborde et centre quand la surface est occupée (fiche 08, sujet 7). Aucun chiffre n'est visé. SANS SOURCE : les
/// points C3-1 à C3-17 de la spécification.
///
/// LECTURE RETENUE POUR R142 (point P3 de la relecture, À VALIDER PAR RAPHAËL) : quand le porteur GARDE le ballon
/// (conduite, dribble, temporisation), les adversaires n'ont AUCUNE réaction dans le calcul de la course libre. Le texte
/// de R142 leur donnait le temps d'accès de 2.2f, donc la réaction de 0,7 s : or cette durée est celle d'un défenseur qui
/// réagit À UNE FRAPPE (fiche tactique 04, « ce qu'on peut tenir » : 0,65 à 0,75 s « pour tout défenseur qui réagit à la
/// frappe », d'après la fiche 03). Face à un porteur qui conduit, le défenseur est déjà orienté, recule et accompagne
/// (fiche 04, G2 : « rester équilibré et freiner par petits pas pour réagir au premier geste » ; fiche 08, sujet 3 : il
/// recule et retarde ; fiche 09, principe 1). Avec la lettre du texte, un défenseur à 2 m du chemin d'une conduite
/// laissait passer le porteur. Pour une PASSE ou un CENTRE (une frappe), la réaction reste celle de 2.2f.
/// <see cref="CourseLibreAvecReactionDePasse"/> rend la lettre du texte, pour comparer.
///
/// HASARD : aucun tirage nouveau, sauf les deux de l'option « conduite_aile » (R147), à son rang. La photo avancée de R144
/// ne tire rien et n'ajoute rien aux options (R104 et R48 ne se décalent pas).
///
/// COÛT : la chance de tir d'un lieu passe par ModeleDuTir.MeilleureSommeAuSol (le même calcul que le tir, sur une photo
/// projetée). Réductions exactes (relecture, « décisions de code », 3) : (a) Qtir à « tir.distance_max » ou moins,
/// Qcourse si un point de course existe ; (b) B, puis Qcourse, puis Qtir, et la recherche du contre d'un point sautée
/// quand sa somme sans contre reste sous ce qui est déjà acquis ; (c) la valeur de la perte au porteur une fois par
/// décision, et sa chance de tir à « tir.distance_max » ou moins de notre but ; (d) une seule projection par lieu et par
/// temps ; (e) R104 ne demande les notes que s'il y a un candidat (AnticiperUnePasse). Aucune option n'est écartée par une borne.
///
/// LOT « JEU OUVERT » (2026-12-22, specs/moteur-de-match/11-lot-jeu-ouvert.md ; éteint dans le jeu, un interrupteur par règle) :
/// - R174 (LaReceptionDisputee.cs) : pour un joueur qui REÇOIT, la valeur du lieu lit deux chances de garder, g0 (tacle
///   prévu dès le contrôle) et g1 (avant sa première décision), données par le duel d'accueil : V_0 = max(net(Qtir ; g0) ;
///   net(Qcourse ; g0) ; net(B ; g1)), net(X ; g) = g × X − (1 − g) × Qadv. Une valeur peut devenir négative. Le porteur
///   qui garde déjà le ballon ne la lit pas. Réduction exacte : aucun duel déroulé si le presseur ne peut pas être à
///   portée de tacle avant le dernier test.
/// - R175 (CourseQuiVaut) : Qcourse = max(Qtir(X_s) ; B(X_s)) : une course libre qui finit hors de portée de tir vaut le
///   fond de son point d'arrêt, plus 0 ; sur l'aile (|v| ≥ « centre.largeur_min »), une seconde course est lue le long de
///   la touche, composante « course_aile ».
/// - R177 (LeCentreVersUnPartenaire.cs) : la remise du centre, ValeurDeLaRemise, est lue pour un partenaire visé.
/// </summary>
public sealed partial class DecisionDesJoueurs
{
    /// <summary>R147 : la quatrième conduite, le long de la touche.</summary>
    public const string OptionConduiteAile = "conduite_aile";

    public const string ComposanteTir = "tir", ComposanteCourse = "course", ComposanteFond = "fond";

    /// <summary>R175 (lot « jeu ouvert ») : la composante d'un lieu qui vaut par sa course le long de la ligne de touche.</summary>
    public const string ComposanteCourseDAile = "course_aile";

    private readonly ReglagesDeLaValeurDuJeu _valeur;
    private InterrupteursDeLaValeurDuJeu _valeurDuJeu = InterrupteursDeLaValeurDuJeu.Eteints;
    private ConstantesDeNote _note;
    private ReglagesDeLaLecture _lectureEnNote;

    /// <summary>
    /// Chantier 3 : les neuf interrupteurs de R140 à R148 (hors du fichier de réglages ; le moteur les règle). Tous éteints
    /// dans le jeu : rien de ce fichier ne se calcule, les empreintes sont celles d'avant.
    /// </summary>
    public InterrupteursDeLaValeurDuJeu ValeurDuJeu
    {
        get => _valeurDuJeu;
        init
        {
            _valeurDuJeu = value;
            ReglerLEchelle();
        }
    }

    /// <summary>
    /// Tests et comparaison seulement (point P3 de la relecture) : vrai, la course libre (R142) redonne aux adversaires
    /// leur réaction de passe (2.2f) même quand le porteur garde le ballon : la lettre du texte de R142. Faux (le jeu) : la
    /// lecture retenue, sans réaction. Hors du fichier de réglages.
    /// </summary>
    public bool CourseLibreAvecReactionDePasse { get; init; }

    /// <summary>R140, « L'échelle » : les douze constantes de note telles que cette Décision les lit (pour les tests).</summary>
    public ConstantesDeNote ConstantesDeNote => _note;

    /// <summary>Chantier 3 : les compteurs hors journal de ce match ou de cette situation.</summary>
    public CompteursDeLaValeurDuJeu CompteursDeLaValeurDuJeu { get; } = new();

    /// <summary>e = « menace.max » / « valeur.max » quand R140 est allumée, 1 sinon ; et les douze constantes qui en dépendent.</summary>
    [System.Diagnostics.CodeAnalysis.MemberNotNull(nameof(_note), nameof(_lectureEnNote))]
    private void ReglerLEchelle()
    {
        double e = 1.0;
        if (_valeurDuJeu.UniteDeBut)
        {
            if (!(_p.ValeurMax > 0.0))
                throw LecteurDeReglages.MauvaisReglage("valeur.max", "une valeur plus grande que 0 quand la règle R140 est allumée : l'échelle des préférences est menace.max / valeur.max");
            e = _valeur.MenaceMax / _p.ValeurMax;
        }
        _note = new ConstantesDeNote(e, new[]
        {
            _p.Bruit, _p.BruitPression, _p.BonusLongueur, _p.TirBonusRole, _modeleDuTir.BonusTirsDeLoin, _p.CentreBonusRole,
            _p.ConduiteBonusRole, _duels.DribbleBonusRole, _p.DegagementNote, _p.TemporisationUsure, _lecture.EcartEvident, _lecture.Bruit,
        });
        _lectureEnNote = _valeurDuJeu.UniteDeBut ? _lecture.ALEchelle(e) : _lecture;
    }

    // ------------------------------------------------------------------ la carte de fond, la course

    /// <summary>
    /// La carte de fond : B = « valeur.plancher » + (« menace.max » − « valeur.plancher ») × borner01(1 − d / « valeur.portee »)²,
    /// d étant la distance au centre du but visé. La forme de R34, le plancher ajouté au lieu de borner.
    /// </summary>
    public double CarteDeFond(double d)
    {
        double part = Borner01(1.0 - d / _p.ValeurPortee);
        return _p.ValeurPlancher + (_valeur.MenaceMax - _p.ValeurPlancher) * part * part;
    }

    /// <summary>
    /// Π, 5 : la distance parcourue au temps t par un joueur qui réagit après « r », part à la vitesse « v0 », accélère de
    /// « a » jusqu'à « vmax ». τ = max(0 ; t − r) ; τ1 = max(0 ; (vmax − v0) / a).
    /// </summary>
    public static double Course(double r, double v0, double a, double vmax, double t)
    {
        double tau = t - r > 0.0 ? t - r : 0.0;
        double tau1 = a > 0.0 && vmax > v0 ? (vmax - v0) / a : 0.0;
        if (tau <= tau1) return v0 * tau + a * tau * tau / 2.0;
        return v0 * tau1 + a * tau1 * tau1 / 2.0 + vmax * (tau - tau1);
    }

    /// <summary>L'inverse de <see cref="Course"/> : le temps pour parcourir « x » mètres ; « r » pour une distance nulle.</summary>
    public static double TempsDeCourse(double x, double r, double v0, double a, double vmax)
    {
        if (!(x > 0.0)) return r;
        double tau1 = a > 0.0 && vmax > v0 ? (vmax - v0) / a : 0.0;
        double x1 = v0 * tau1 + a * tau1 * tau1 / 2.0;
        if (x <= x1) return r + (-v0 + Maths.Racine(v0 * v0 + 2.0 * a * x)) / a;
        return vmax > 0.0 ? r + tau1 + (x - x1) / vmax : double.PositiveInfinity;
    }

    // ------------------------------------------------------------------ Π : la défense projetée

    /// <summary>Un adversaire tel que Π le lit, dans le repère de l'équipe du porteur : place, vitesse, réaction (R57) et course (R7, R73, R139).</summary>
    private sealed class AdversaireProjete
    {
        public required JoueurVu Joueur { get; init; }
        public required double U { get; init; }
        public required double V { get; init; }
        public required double Vu { get; init; }
        public required double Vv { get; init; }
        public required double Reaction { get; init; }
        public required double Acceleration { get; init; }
        public required double VitesseMax { get; init; }
    }

    /// <summary>Ce que Π lit de la scène, calculé une fois par scène : les adversaires (ordre de la photo) et le rang du défenseur désigné en place, ou −1.</summary>
    private sealed class Projection
    {
        public required AdversaireProjete[] Adversaires { get; init; }
        public required int Designe { get; init; }
    }

    private Projection ProjectionDe(Scene s)
    {
        if (s.Projection != null) return s.Projection;
        var adversaires = new List<AdversaireProjete>();
        // Le défenseur désigné en place « dans la photo » : la désignation que l'état porte, faite pour ce porteur.
        int? numero = s.Photo.DesignationDe(Autre(s.Equipe.Nom)) is DesignationVue d && d.NumeroDuPorteurVu == s.Porteur.Numero ? d.NumeroDuDefenseur : null;
        int designe = -1;
        foreach (JoueurVu j in s.Photo.Joueurs)
        {
            if (j.Equipe == s.Equipe.Nom) continue;
            double u = U(s.Sens, j.X), v = V(s.Sens, j.Y);
            AdversaireDeLaLigne lu = AdversaireDeLaLigne(j, u, v);
            if (!j.EstGardien && numero == j.Numero) designe = adversaires.Count;
            adversaires.Add(new AdversaireProjete
            {
                Joueur = j, U = u, V = v, Vu = s.Sens * j.Vx, Vv = -s.Sens * j.Vy,
                Reaction = lu.Reaction, Acceleration = lu.Acceleration, VitesseMax = lu.VitesseMax,
            });
        }
        return s.Projection = new Projection { Adversaires = adversaires.ToArray(), Designe = designe };
    }

    /// <summary>Π, 2 : le point de cadrage K_P = P + « defense.distance_cadrage » × (G − P) / d(P) ; P lui-même sur le centre du but.</summary>
    private (double U, double V) PointDeCadrage(double pu, double pv)
    {
        double d = Distance(pu, pv, _longueur, 0.0);
        if (!(d > 0.0)) return (pu, pv);
        return (pu + _d.DistanceCadrage * (_longueur - pu) / d, pv + _d.DistanceCadrage * (0.0 - pv) / d);
    }

    /// <summary>Le temps d'accès de 2.2f (lecture P1) : la réaction, puis la course départ arrêté sur la distance moins « controle.rayon ».</summary>
    private double AccesDe(AdversaireProjete a, double u, double v, double reaction)
    {
        double x = Distance(a.U, a.V, u, v) - _d.ControleRayon;
        return reaction + DureeDeCourse.DepartArrete(x > 0.0 ? x : 0.0, a.Acceleration, a.VitesseMax);
    }

    /// <summary>La vitesse de la photo projetée sur la direction du point, bornée à 0.</summary>
    private static double VitesseVers(AdversaireProjete a, double u, double v)
    {
        double du = u - a.U, dv = v - a.V;
        double n = Maths.Racine(du * du + dv * dv);
        if (!(n > 0.0)) return 0.0;
        double v0 = (a.Vu * du + a.Vv * dv) / n;
        return v0 > 0.0 ? v0 : 0.0;
    }

    /// <summary>
    /// Π, 2 : le presseur, par son rang dans la projection, ou −1. Le porteur garde le ballon : le défenseur désigné en
    /// place, sans réaction, avec sa vitesse de la photo. Sinon (passe, centre) : l'adversaire de champ au plus petit temps
    /// d'accès au point de cadrage (à égalité, le plus petit numéro : l'ordre de la photo), avec sa réaction, départ arrêté.
    /// « exclu » : l'adversaire éliminé par le dribble (R145).
    /// </summary>
    private int Presseur(Projection pr, double pu, double pv, bool garde, JoueurVu? exclu, out double reaction, out bool avecSaVitesse,
        Scene? s = null, JoueurVu? jb = null, double t = 0.0)
    {
        reaction = 0.0;
        avecSaVitesse = garde;
        if (garde) return pr.Designe >= 0 && !ReferenceEquals(pr.Adversaires[pr.Designe].Joueur, exclu) ? pr.Designe : -1;
        // R156, 1 (chantier 4, éteinte dans le jeu) : pour une passe, le candidat que R126 choisirait, le receveur placé en P.
        if (DefenseCollective.DefenseProjetee && AvecPressionSurLaPasse && s != null && jb != null
            && PresseurSelonR126(s, pr, jb, pu, pv, t, exclu) is int choisi)
        {
            reaction = pr.Adversaires[choisi].Reaction;
            return choisi;
        }
        (double ku, double kv) = PointDeCadrage(pu, pv);
        int presseur = -1;
        double plusTot = double.PositiveInfinity;
        for (int i = 0; i < pr.Adversaires.Length; i++)
        {
            AdversaireProjete a = pr.Adversaires[i];
            if (a.Joueur.EstGardien || ReferenceEquals(a.Joueur, exclu)) continue;
            double acces = AccesDe(a, ku, kv, a.Reaction);
            if (acces < plusTot) { plusTot = acces; presseur = i; }
        }
        if (presseur >= 0) reaction = pr.Adversaires[presseur].Reaction;
        return presseur;
    }

    /// <summary>La cible « tenir » du gardien « g » pour un ballon en (ballonX ; ballonY), repère du terrain : R136 et R137 si R136 est allumée, sinon R68.</summary>
    private (double X, double Y) CibleTenirDuGardien(PhotoDeLInstant photo, JoueurVu g, double ballonX, double ballonY)
    {
        int sens = photo.SensDe(g.Equipe);
        if (!TirEtGardien.GardienSurLaBissectrice) return CibleDeR68(sens, ballonX, ballonY);
        (double cp, double cy) = CibleSurLaBissectrice(sens * ballonX + _longueur / 2.0, ballonY, PorteeDePlongeonDe(g));
        return (sens * (cp - _longueur / 2.0), cy);
    }

    /// <summary>
    /// Π(P, t) : la photo du pas, le joueur « jb » posé en P à vitesse nulle, le presseur avancé vers le point de cadrage,
    /// le gardien adverse avancé vers sa cible « tenir » pour un ballon en P, « exclu » retiré ; les autres à leur place.
    /// Une copie : la photo du pas n'est pas touchée. « jbEnP » : le joueur posé, tel que le modèle du tir doit le lire.
    /// </summary>
    private PhotoDeLInstant Projeter(Scene s, Projection pr, double pu, double pv, double t, JoueurVu jb, JoueurVu? exclu,
        int presseur, double reaction, bool avecSaVitesse, out JoueurVu jbEnP)
    {
        // Le chronomètre de mesure : les projections du duel prévu restent comptées avec lui.
        if (_enPrevisionDuDuel) return LaPhotoProjetee(s, pr, pu, pv, t, jb, exclu, presseur, reaction, avecSaVitesse, out jbEnP);
        int avant = Chrono(CompteursDeLaValeurDeLaPossession.TempsDePi);
        PhotoDeLInstant projetee = LaPhotoProjetee(s, pr, pu, pv, t, jb, exclu, presseur, reaction, avecSaVitesse, out jbEnP);
        Chrono(avant);
        return projetee;
    }

    private PhotoDeLInstant LaPhotoProjetee(Scene s, Projection pr, double pu, double pv, double t, JoueurVu jb, JoueurVu? exclu,
        int presseur, double reaction, bool avecSaVitesse, out JoueurVu jbEnP)
    {
        double px = X(s.Sens, pu), py = Y(s.Sens, pv);
        var joueurs = new List<JoueurVu>(s.Photo.Joueurs.Count);
        JoueurVu? pose = null;
        int rang = -1;
        // R156, 2 et 3 (chantier 4, éteinte dans le jeu) : le couvreur et la ligne qui recule, là où Π les met ; rien, règle éteinte.
        (double U, double V)?[]? places = DefenseProjeteeDe(s, pr, pu, pv, t, exclu, presseur, reaction, avecSaVitesse, out _couvreurDePi);
        foreach (JoueurVu j in s.Photo.Joueurs)
        {
            bool adverse = j.Equipe != s.Equipe.Nom;
            if (adverse) rang++;
            if (ReferenceEquals(j, exclu)) continue;
            if (!adverse)
            {
                if (j.Numero == jb.Numero) { pose = j with { X = px, Y = py, Vx = 0.0, Vy = 0.0 }; joueurs.Add(pose); }
                else joueurs.Add(j);
                continue;
            }
            if (rang == presseur)
            {
                AdversaireProjete a = pr.Adversaires[rang];
                (double ku, double kv) = PointDeCadrage(pu, pv);
                double d = Distance(a.U, a.V, ku, kv);
                if (d > 0.0)
                {
                    double x = Course(reaction, avecSaVitesse ? VitesseVers(a, ku, kv) : 0.0, a.Acceleration, a.VitesseMax, t);
                    if (x > d) x = d;
                    joueurs.Add(j with { X = X(s.Sens, a.U + x * (ku - a.U) / d), Y = Y(s.Sens, a.V + x * (kv - a.V) / d) });
                }
                else joueurs.Add(j);
                continue;
            }
            if (places != null && places[rang] is (double qu, double qv))
            {
                joueurs.Add(j with { X = X(s.Sens, qu), Y = Y(s.Sens, qv) });
                continue;
            }
            if (j.EstGardien)
            {
                (double cx, double cy) = CibleTenirDuGardien(s.Photo, j, px, py);
                double dx = cx - j.X, dy = cy - j.Y;
                double d = Maths.Racine(dx * dx + dy * dy);
                if (d > 0.0)
                {
                    double v0 = (j.Vx * dx + j.Vy * dy) / d;
                    double x = Course(0.0, v0 > 0.0 ? v0 : 0.0, _modeleDuTir.AccelerationMaximale(j), _modeleDuTir.VitesseMaximale(j), t);
                    if (x > d) x = d;
                    // Il « tient » : son motif n'est plus celui d'une fermeture (R135, 3 lit le motif pour la hauteur de son centre).
                    joueurs.Add(j with { X = j.X + x * dx / d, Y = j.Y + x * dy / d, Motif = MotifGardien });
                }
                else joueurs.Add(j with { Motif = MotifGardien });
                continue;
            }
            joueurs.Add(j);
        }
        jbEnP = pose ?? throw new InvalidOperationException($"Π : le joueur {jb.Equipe}{jb.Numero} n'est pas dans la photo : défaut du moteur.");
        return s.Photo with { Joueurs = joueurs };
    }

    // ------------------------------------------------------------------ R141, R142 : Q(P, t)

    /// <summary>Q(P, t) et ce qui l'explique : la composante retenue, les mètres de course libre, le numéro du presseur de Π.</summary>
    private readonly record struct ValeurDUnLieu(double Q, string Composante, int CourseLibre, int? Presseur, int? Couvreur = null, double? Recul = null)
    {
        /// <summary>R174 (lot « jeu ouvert ») : g0 et g1 du duel d'accueil du receveur en ce lieu, et Qadv du lieu ; (1 ; 1 ; 0) quand personne ne dispute la réception, règle éteinte, ou porteur qui garde.</summary>
        public double G0 { get; init; } = 1.0;
        public double G1 { get; init; } = 1.0;
        public double PerteAuLieu { get; init; }
        public bool Dispute => G0 < 1.0 || G1 < 1.0;
    }

    /// <summary>
    /// R141, 1 : la plus grande somme brute de la chance du tir de ce joueur sur cette photo projetée, « menace.points_de_tir »
    /// points à ras de terre, à pleine vitesse. R165 allumée (lot « valeur de la possession ») : sur les candidats de R134,
    /// la fonction même du tir du porteur ; « menace.points_de_tir » n'est alors plus lue.
    /// </summary>
    private double ChanceDeTirDuLieu(PhotoDeLInstant projetee, JoueurVu tireur, double acquis)
    {
        CompteursDeLaValeurDuJeu.ChancesDeLieu++;
        int avant = Chrono(CompteursDeLaValeurDeLaPossession.TempsDuTir);
        // R165 (lot « valeur de la possession », éteinte dans le jeu) : les candidats et la fonction du tir du porteur.
        double chance = MemeTirPartoutLu
            ? ChanceDuMemeTir(projetee, tireur, acquis)
            : (double)_modeleDuTir.MeilleureSommeAuSol(projetee, tireur, _valeur.PointsDeTir, acquis) / _modeleDuTir.UniteDesSommes;
        Chrono(avant);
        return chance;
    }

    /// <summary>
    /// R141 : Q(P, t) = max(Qtir ; Qcourse ; B). « jb » : le joueur qui aurait le ballon en P (le receveur, ou le porteur).
    /// « garde » : le porteur garde le ballon (conduite, dribble, temporisation) ; sinon c'est une passe ou un centre.
    /// « exclu » : l'adversaire éliminé par le dribble (R145), absent de Π et de la course libre.
    /// Sans R141 : Q = B. L'ordre du calcul est celui de la réduction (b) : B, puis Qcourse, puis Qtir.
    /// </summary>
    private ValeurDUnLieu ValeurLue(Scene s, double pu, double pv, double t, JoueurVu jb, bool garde, JoueurVu? exclu = null,
        PhotoDeLInstant? dejaProjetee = null, JoueurVu? dejaPose = null, double seuil = double.NegativeInfinity, bool sansLeTir = false,
        (int Presseur, double Reaction, bool AvecSaVitesse)? presseurConnu = null)
    {
        int avant = Chrono(CompteursDeLaValeurDeLaPossession.TempsDeV0);
        ValeurDUnLieu lue = LaValeurLue(s, pu, pv, t, jb, garde, exclu, dejaProjetee, dejaPose, seuil, sansLeTir, presseurConnu);
        Chrono(avant);
        return lue;
    }

    private ValeurDUnLieu LaValeurLue(Scene s, double pu, double pv, double t, JoueurVu jb, bool garde, JoueurVu? exclu,
        PhotoDeLInstant? dejaProjetee, JoueurVu? dejaPose, double seuil, bool sansLeTir,
        (int Presseur, double Reaction, bool AvecSaVitesse)? presseurConnu)
    {
        double d = Distance(pu, pv, _longueur, 0.0);
        double b = CarteDeFond(d);
        if (!ValeurDuJeu.LitLaDefense) return new ValeurDUnLieu(b, ComposanteFond, 0, null);
        CompteursDeLaValeurDuJeu.LieuxEvalues++;
        Projection pr = ProjectionDe(s);
        int presseur;
        double reaction;
        bool avecSaVitesse;
        // R164 : le presseur de ce lieu est déjà connu de celui qui a construit la photo projetée.
        if (presseurConnu is (int connu, double saReaction, bool saVitesse)) { presseur = connu; reaction = saReaction; avecSaVitesse = saVitesse; }
        else presseur = Presseur(pr, pu, pv, garde, exclu, out reaction, out avecSaVitesse, s, jb, t);
        int? couvreur = null;
        double? recul = null;
        double qc = 0.0;
        int libres = 0;
        // R164, réduction (b) : « seuil », la valeur sous laquelle celui qui appelle n'a pas besoin du résultat exact
        // (sans lui, l'infini négatif : ce qui est acquis est la carte de fond, comme avant le lot).
        double acquis = b > seuil ? b : seuil;
        // R174 (lot « jeu ouvert », éteinte dans le jeu) : celui qui REÇOIT le ballon en ce lieu doit d'abord le garder : le
        // duel d'accueil donne g0 (garder jusqu'à la fin du contrôle) et g1 (garder jusqu'à la décision et une période de plus).
        double g0 = 1.0, g1 = 1.0, perteAuLieu = 0.0;
        bool dispute = false;
        if (JeuOuvert.ReceptionDisputee && !garde && DuelCommeLeMoteur && !jb.EstGardien)
        {
            (g0, g1) = DuelDAccueil(s, pr, pu, pv, t, jb, exclu, presseur, reaction, avecSaVitesse);
            dispute = g0 < 1.0 || g1 < 1.0;
            if (dispute)
            {
                perteAuLieu = ValeurDeLaPerte(s, pu, pv);
                // Réduction (b) récrite pour ce lieu : ce qui est acquis est net(B ; g1) (ou le seuil), et une valeur X ne
                // compte que si net(X ; g0) le dépasse : X doit dépasser (acquis + (1 − g0) × Qadv) / g0.
                double net1 = g1 * b - (1.0 - g1) * perteAuLieu;
                acquis = SeuilAvantLeDuelDAccueil(net1 > seuil ? net1 : seuil, g0, perteAuLieu);
            }
        }
        bool courseDAile = false;
        if (ValeurDuJeu.LitLaCourseLibre)
            (qc, libres) = CourseLibre(s, pr, pu, pv, d, t, jb, garde, exclu, presseur, reaction, avecSaVitesse, acquis, out courseDAile);
        double qt = 0.0;
        // R169 : « sansLeTir », la valeur de rester sur place sans la chance du tir que le porteur a déjà.
        if (d <= _p.TirDistanceMax && !sansLeTir)
        {
            // Réduction (d) : une projection déjà faite pour ce lieu et ce temps (la temporisation) n'est pas refaite.
            JoueurVu? tireur = dejaPose;
            PhotoDeLInstant projetee = dejaProjetee != null && tireur != null
                ? dejaProjetee
                : Projeter(s, pr, pu, pv, t, jb, exclu, presseur, reaction, avecSaVitesse, out tireur);
            // R156 : le couvreur de Π de cette projection (rien si elle n'a pas été refaite, ou règle éteinte), pour les notes.
            if (dejaProjetee == null || dejaPose == null) { couvreur = _couvreurDePi; recul = _reculDePi; }
            // R168 (éteinte dans le jeu) : la chance devient c + (1 − c) × le reste ; éteinte, la chance brute, au bit près.
            qt = ValeurDUneChance(ChanceDeTirDuLieu(projetee, tireur, ChanceQuiVaut(acquis > qc ? acquis : qc, b)), b);
        }
        string course = courseDAile ? ComposanteCourseDAile : ComposanteCourse;
        if (dispute)
        {
            // R174, 3 : V_0 = max(net(Qtir ; g0) ; net(Qcourse ; g0) ; net(B ; g1)), net(X ; g) = g × X − (1 − g) × Qadv(L).
            // net(· ; g0) croît avec X : le plus grand des deux premiers est celui du plus grand X.
            double sansGarder = qt > qc ? qt : qc;
            double n0 = g0 * sansGarder - (1.0 - g0) * perteAuLieu, n1 = g1 * b - (1.0 - g1) * perteAuLieu;
            string laquelle = !(n0 > n1) ? ComposanteFond : qt >= qc ? ComposanteTir : course;
            return new ValeurDUnLieu(n0 > n1 ? n0 : n1, laquelle, libres, presseur >= 0 ? pr.Adversaires[presseur].Joueur.Numero : null, couvreur, recul)
            {
                G0 = g0, G1 = g1, PerteAuLieu = perteAuLieu,
            };
        }
        double q = qt;
        if (qc > q) q = qc;
        if (b > q) q = b;
        string composante = qt > b && qt >= qc ? ComposanteTir : qc > b ? course : ComposanteFond;
        return new ValeurDUnLieu(q, composante, libres, presseur >= 0 ? pr.Adversaires[presseur].Joueur.Numero : null, couvreur, recul);
    }

    /// <summary>
    /// R142, la course libre : s, le nombre de mètres que « jb » peut conduire de P vers le centre du but avant qu'un
    /// adversaire de champ l'atteigne (points X_k tous les mètres, tant qu'on reste à « course.distance_arret » ou plus du
    /// but), et Qcourse = la chance de tir en X_s au temps t + s / v_c. Un point est libre si chaque adversaire y arrive
    /// STRICTEMENT après le joueur. Le presseur part avec sa réaction et sa vitesse de Π ; les autres, départ arrêté, avec
    /// leur réaction de 2.2f pour une passe ou un centre, sans réaction quand le porteur garde le ballon (lecture retenue,
    /// P3). Le gardien ne compte pas : son effet passe par la chance de tir.
    /// </summary>
    private (double Q, int Libres) CourseLibre(Scene s, Projection pr, double pu, double pv, double d, double t, JoueurVu jb, bool garde,
        JoueurVu? exclu, int presseur, double reaction, bool avecSaVitesse, double fond, out bool parLAile)
    {
        parLAile = false;
        if (JeuOuvert.EspaceQuiVaut) return CourseQuiVaut(s, pr, pu, pv, d, t, jb, garde, exclu, presseur, reaction, avecSaVitesse, fond, out parLAile);
        double arret = _valeur.DistanceArret;
        if (d - 1.0 < arret) return (0.0, 0);
        double vc = PartVitesseDeConduite * _modeleDuTir.VitesseMaximale(jb);
        if (!(vc > 0.0)) return (0.0, 0);
        double eu = (_longueur - pu) / d, ev = (0.0 - pv) / d;
        bool sansReaction = garde && !CourseLibreAvecReactionDePasse;
        int libres = 0;
        for (int k = 1; d - k >= arret; k++)
        {
            if (!PointLibre(pr, pu + k * eu, pv + k * ev, t + k / vc, exclu, presseur, reaction, avecSaVitesse, sansReaction)) break;
            libres = k;
        }
        if (libres == 0) return (0.0, 0);
        double su = pu + libres * eu, sv = pv + libres * ev;
        // R141, 1 : au-delà de « tir.distance_max », le lieu n'offre pas de tir.
        if (Distance(su, sv, _longueur, 0.0) > _p.TirDistanceMax) return (0.0, libres);
        return (TirAuBoutDeLaCourse(s, pr, su, sv, t + libres / vc, jb, garde, exclu, fond), libres);
    }

    /// <summary>R142 : vrai si le point X est libre au temps « tj » : chaque adversaire de champ y arrive STRICTEMENT après le joueur.</summary>
    private bool PointLibre(Projection pr, double xu, double xv, double tj, JoueurVu? exclu, int presseur, double reaction, bool avecSaVitesse, bool sansReaction)
    {
        for (int i = 0; i < pr.Adversaires.Length; i++)
        {
            AdversaireProjete a = pr.Adversaires[i];
            if (a.Joueur.EstGardien || ReferenceEquals(a.Joueur, exclu)) continue;
            double ecart = Distance(a.U, a.V, xu, xv) - _d.ControleRayon;
            if (ecart < 0.0) ecart = 0.0;
            double ta = i == presseur
                ? TempsDeCourse(ecart, reaction, avecSaVitesse ? VitesseVers(a, xu, xv) : 0.0, a.Acceleration, a.VitesseMax)
                : TempsDeCourse(ecart, sansReaction ? 0.0 : a.Reaction, 0.0, a.Acceleration, a.VitesseMax);
            if (!(ta > tj)) return false;
        }
        return true;
    }

    /// <summary>R142 : la chance de tir (R168 allumée : sa valeur) au bout de la course, en (su ; sv), au temps « tb » ; le lieu est à portée de tir.</summary>
    private double TirAuBoutDeLaCourse(Scene s, Projection pr, double su, double sv, double tb, JoueurVu jb, bool garde, JoueurVu? exclu, double fond)
    {
        int presseurAuBout = Presseur(pr, su, sv, garde, exclu, out double reactionAuBout, out bool vitesseAuBout, s, jb, tb);
        PhotoDeLInstant projetee = Projeter(s, pr, su, sv, tb, jb, exclu, presseurAuBout, reactionAuBout, vitesseAuBout, out JoueurVu tireur);
        if (!TirConsommeLaPossession) return ChanceDeTirDuLieu(projetee, tireur, fond);
        // R168, 2 (éteinte dans le jeu) : la chance au bout de la course devient une valeur, avec la carte de fond de ce bout.
        double fondAuBout = CarteDeFond(Distance(su, sv, _longueur, 0.0));
        return ValeurDUnTir(ChanceDeTirDuLieu(projetee, tireur, ChanceQuiVaut(fond, fondAuBout)), fondAuBout);
    }

    /// <summary>
    /// R175 (lot « jeu ouvert », éteinte dans le jeu), « l'espace devant vaut le terrain gagné » : la course libre de R142,
    /// avec deux changements.
    /// 1. Qcourse = max(Qtir(X_s) ; B(X_s)) si s ≥ 1, 0 sinon : au-delà de « tir.distance_max », seul Qtir est nul ; la
    ///    course vaut la carte de fond de son point d'arrêt.
    /// 2. Si |v(L)| ≥ « centre.largeur_min », une seconde course est lue le long de la ligne de touche, direction (1 ; 0),
    ///    points tous les mètres, même test de liberté, jusqu'à 1 m de la ligne de but (aucune quand le lieu est à moins
    ///    de 2 m de cette ligne). Qcourse est la plus grande des deux ; « parLAile » dit que c'est la seconde.
    /// Vaut pour tous les joueurs. « Libres » : les mètres de la course retenue.
    /// COMPORTEMENT RÉEL REPRODUIT : un joueur qui a de l'espace devant lui avance, même loin du but, et un ailier libre
    /// file le long de la ligne (spécification, section 2). SANS SOURCE : J11-2 (la course vaut la carte de son point
    /// d'arrêt, sans décote pour le temps passé).
    /// </summary>
    private (double Q, int Libres) CourseQuiVaut(Scene s, Projection pr, double pu, double pv, double d, double t, JoueurVu jb, bool garde,
        JoueurVu? exclu, int presseur, double reaction, bool avecSaVitesse, double fond, out bool parLAile)
    {
        parLAile = false;
        double vc = PartVitesseDeConduite * _modeleDuTir.VitesseMaximale(jb);
        if (!(vc > 0.0)) return (0.0, 0);
        bool sansReaction = garde && !CourseLibreAvecReactionDePasse;
        CompteursDuJeuOuvert c = CompteursDuJeuOuvert;
        c.CoursesLues++;
        double Vaut(double su, double sv, int libres, out bool horsDePortee)
        {
            double fondAuBout = CarteDeFond(Distance(su, sv, _longueur, 0.0));
            horsDePortee = Distance(su, sv, _longueur, 0.0) > _p.TirDistanceMax;
            if (horsDePortee) return fondAuBout;
            double tir = TirAuBoutDeLaCourse(s, pr, su, sv, t + libres / vc, jb, garde, exclu, fond);
            return tir > fondAuBout ? tir : fondAuBout;
        }
        // La course vers le centre du but (R142), tant qu'on reste à « course.distance_arret » ou plus du but.
        double arret = _valeur.DistanceArret;
        double q = 0.0;
        int retenus = 0;
        if (!(d - 1.0 < arret))
        {
            double eu = (_longueur - pu) / d, ev = (0.0 - pv) / d;
            int libres = 0;
            for (int k = 1; d - k >= arret; k++)
            {
                if (!PointLibre(pr, pu + k * eu, pv + k * ev, t + k / vc, exclu, presseur, reaction, avecSaVitesse, sansReaction)) break;
                libres = k;
            }
            if (libres > 0)
            {
                q = Vaut(pu + libres * eu, pv + libres * ev, libres, out bool horsDePortee);
                retenus = libres;
                if (horsDePortee) c.CoursesHorsDePortee++;
            }
        }
        // La course le long de la ligne de touche, pour un lieu d'aile.
        if (Maths.Absolu(pv) >= _p.CentreLargeurMin && pu <= _longueur - 2.0)
        {
            int libres = 0;
            for (int k = 1; pu + k <= _longueur - 1.0; k++)
            {
                if (!PointLibre(pr, pu + k, pv, t + k / vc, exclu, presseur, reaction, avecSaVitesse, sansReaction)) break;
                libres = k;
            }
            if (libres > 0)
            {
                double qa = Vaut(pu + libres, pv, libres, out _);
                if (qa > q)
                {
                    q = qa;
                    retenus = libres;
                    parLAile = true;
                    c.CoursesDAileRetenues++;
                }
            }
        }
        return (q, retenus);
    }

    // ------------------------------------------------------------------ R143 : la perte

    /// <summary>
    /// R143 : Qadv(E) = max(Badv(E) ; QtirAdv(E)). QtirAdv : l'adversaire de champ le plus proche de E y est posé, à
    /// l'arrêt ; nos joueurs et notre gardien restent où la photo les montre (Π au temps 0) ; 0 si E est à plus de
    /// « tir.distance_max » de notre but. Sans R143 (ou sans R141) : Badv(E). R238 (lot 31) en retire le plancher de la carte de fond.
    /// </summary>
    private double ValeurDeLaPerte(Scene s, double eu, double ev)
    {
        double brute = ValeurBruteDeLaPerte(s, eu, ev);
        // R238 (lot 31, éteinte dans le jeu) : le plancher de la carte de fond est une valeur de repère, pas un danger ; le coût d'une perte
        // est la menace au-dessus de lui. Badv(E) vaut au moins le plancher : le coût ne devient jamais négatif.
        return Lot31.CoutDUnePerte ? brute - _p.ValeurPlancher : brute;
    }

    private double ValeurBruteDeLaPerte(Scene s, double eu, double ev)
    {
        double d = Distance(eu, ev, 0.0, 0.0);
        double b = CarteDeFond(d);
        if (!ValeurDuJeu.LitLaPerte || d > _p.TirDistanceMax) return b;
        Projection pr = ProjectionDe(s);
        int tireur = -1;
        double plusPres = double.PositiveInfinity;
        for (int i = 0; i < pr.Adversaires.Length; i++)
        {
            AdversaireProjete a = pr.Adversaires[i];
            if (a.Joueur.EstGardien) continue;
            double distance = Distance(a.U, a.V, eu, ev);
            if (distance < plusPres) { plusPres = distance; tireur = i; }
        }
        if (tireur < 0) return b;
        JoueurVu lui = pr.Adversaires[tireur].Joueur;
        JoueurVu pose = lui with { X = X(s.Sens, eu), Y = Y(s.Sens, ev), Vx = 0.0, Vy = 0.0 };
        var joueurs = new List<JoueurVu>(s.Photo.Joueurs.Count);
        foreach (JoueurVu j in s.Photo.Joueurs) joueurs.Add(ReferenceEquals(j, lui) ? pose : j);
        CompteursDeLaValeurDuJeu.ChancesDeLaPerte++;
        // R165, R168 (lot « valeur de la possession », éteintes dans le jeu) : le même tir, et ce qui reste après lui, vus par l'adversaire (avec Badv).
        double q = MemeTirPartoutLu
            ? ChanceDuMemeTir(s.Photo with { Joueurs = joueurs }, pose, ChanceQuiVaut(b, b))
            : (double)_modeleDuTir.MeilleureSommeAuSol(s.Photo with { Joueurs = joueurs }, pose, _valeur.PointsDeTir, ChanceQuiVaut(b, b)) / _modeleDuTir.UniteDesSommes;
        q = ValeurDUneChance(q, b);
        return q > b ? q : b;
    }

    /// <summary>Réduction (c) : la valeur de la perte là où est le porteur (conduites, dribble, temporisation), une fois par scène.</summary>
    private double ValeurDeLaPerteAuPorteur(Scene s) => s.PerteAuPorteur ??= ValeurDeLaPerte(s, s.U, s.V);

    // ------------------------------------------------------------------ R140 : les notes

    /// <summary>
    /// R140, 2 : p × Q(lieu, t) − w × (1 − p) × Qadv(E), sans préférence ni bruit, et le détail pour les notes du porteur.
    /// « t » : rien quand R141 est éteinte (Q = B, aucun moment n'est lu).
    /// </summary>
    private double NoteEnBut(Scene s, double p, double w, double lu, double lv, double t, JoueurVu jb, bool garde, double qadv,
        out ValeurNotee valeur, JoueurVu? exclu = null, double? wDesPasses = null)
    {
        // R164 (lot « valeur de la possession », éteinte dans le jeu) : le lieu vaut aussi la meilleure passe qu'on y fera
        // ensuite, V_n au lieu de Q. « wDesPasses » : le poids du risque des passes du porteur (celui de la suite).
        if (SuiteLue)
        {
            ValeurAvecSuiteLue v = ValeurAvecSuite(s, lu, lv, t, jb, garde, wDesPasses ?? w, _possession.PassesSuivantes, exclu);
            valeur = new ValeurNotee(v.V, t, v.Suite != null ? ComposanteSuite : v.Lieu.Composante, v.Lieu.CourseLibre, v.Lieu.Presseur, qadv)
            {
                CouvreurDePi = v.Lieu.Couvreur, ReculDeLaLigneDePi = v.Lieu.Recul, V0 = v.Lieu.Q, Suite = v.Suite, SuiteDe = v.SuiteDe,
                GardeAuControle = v.Lieu.Dispute ? v.Lieu.G0 : null, GardeALaDecision = v.Lieu.Dispute ? v.Lieu.G1 : null,
            };
            return p * v.V - w * (1.0 - p) * qadv;
        }
        ValeurDUnLieu q = ValeurLue(s, lu, lv, t, jb, garde, exclu);
        valeur = new ValeurNotee(q.Q, ValeurDuJeu.LitLaDefense ? t : null, q.Composante, q.CourseLibre, q.Presseur, qadv)
        {
            CouvreurDePi = q.Couvreur, ReculDeLaLigneDePi = q.Recul,
            GardeAuControle = q.Dispute ? q.G0 : null, GardeALaDecision = q.Dispute ? q.G1 : null,
        };
        return p * q.Q - w * (1.0 - p) * qadv;
    }

    /// <summary>Le temps que le ballon met jusqu'à la rencontre W d'une passe au sol prévue (un point de fin de pas, à défaut l'arrivée).</summary>
    private static double TempsALaRencontre(PassePrevue passe)
    {
        foreach ((double temps, double distance) in passe.Trajectoire.Points)
            if (Maths.Absolu(distance - passe.Rencontre.S) <= 1e-9) return temps;
        return passe.Trajectoire.TempsDArrivee;
    }

    /// <summary>
    /// R140, 2 et R141, 2 pour une passe au sol : avec R141, le lieu est la rencontre W, au temps du ballon jusqu'à W plus
    /// « controle.delai », et E = W ; sans R141, le lieu et E sont le point visé D, et Q = B.
    /// </summary>
    private double NoteEnButDeLaPasseAuSol(Scene s, JoueurVu j, double ju, double jv, double du, double dv, double p, double w,
        ref PassePrevue? prevue, out ValeurNotee valeur)
    {
        double lu = du, lv = dv, t = 0.0;
        if (ValeurDuJeu.LitLaDefense)
        {
            prevue ??= LaLigneDePasse.Prevoir(_ligne, s.U, s.V, du, dv, AdversaireDeLaLigne(j, ju, jv));
            lu = prevue.Rencontre.U;
            lv = prevue.Rencontre.V;
            t = TempsALaRencontre(prevue) + _p.ControleDelai * DureeDuPas;
        }
        return NoteEnBut(s, p, w, lu, lv, t, j, garde: false, ValeurDeLaPerte(s, lu, lv), out valeur) + p * ValeurDeLEtirement(s, lu, lv);
    }

    /// <summary>R140, 2 et R141, 2 pour une passe lobée : le lieu et E sont D ; t = d / « passe.lobee_vitesse » + « controle.delai ».</summary>
    private double NoteEnButDeLaPasseLobee(Scene s, JoueurVu j, double du, double dv, double d, double p, double w, out ValeurNotee valeur) =>
        NoteEnBut(s, p, w, du, dv, d / _valeur.LobeeVitesse + _p.ControleDelai * DureeDuPas, j, garde: false, ValeurDeLaPerte(s, du, dv), out valeur) + p * ValeurDeLEtirement(s, du, dv);

    /// <summary>R218 : la part de la valeur de l'axe qu'un étirement complet rend (sans source, L17-1 : tirée de buts réels sous pression, 8 % et 15 %, transposée à l'espace libéré).</summary>
    private const double EtirementPart = 0.47;

    /// <summary>
    /// R218 (lot 17, éteinte dans le jeu), « la passe qui étire » : E = κ × O × M × r × B(C) pour une passe qui amène le ballon en (lu ; lv)
    /// dans un tiers latéral, depuis un autre tiers. O : le receveur est libre (1 − pression de R35 en L) ; M : parmi les adversaires de champ
    /// côté but (u ≥ lu), la part de ceux du tiers axial ; r : la réussite de base d'une passe de L à l'axe (R37), sans pression ; B(C) : la carte
    /// de fond au point (lu ; 0). Tout se lit sur la photo du pas ; E ≥ 0 ; aucun tirage. Éteinte, ou passe qui n'étire pas : 0.
    /// </summary>
    private double ValeurDeLEtirement(Scene s, double lu, double lv)
    {
        if (!Lot17.PasseQuiEtire) return 0.0;
        double tiers = _largeur / 6.0;
        int tierL = lv > tiers ? 1 : lv < -tiers ? -1 : 0;
        int tierP = s.V > tiers ? 1 : s.V < -tiers ? -1 : 0;
        if (tierL == 0 || tierL == tierP) return 0.0;
        int enAvant = 0, dansLAxe = 0;
        foreach ((double au, double av, bool gardien) in s.Adversaires)
        {
            if (gardien || au < lu) continue;
            enAvant++;
            if (Maths.Absolu(av) <= tiers) dansLAxe++;
        }
        if (enAvant == 0) return 0.0;
        double m = (double)dansLAxe / enAvant;
        double o = 1.0 - Pression(new[] { (lu, lv) }, s.Adversaires);
        double r = BornerP(_p.PasseReussiteBase - _p.PassePerteParMetre * Maths.Absolu(lv));
        return EtirementPart * o * m * r * CarteDeFond(_longueur - lu);
    }

    /// <summary>
    /// R146, 3 : ce que vaut un centre réussi. J1 : le partenaire de champ le plus proche de Z, à moins de
    /// « centre.rayon_zone » ; J2 : le partenaire de champ le plus proche de J1, autre que J1 et le porteur. La valeur est
    /// celle du lieu de J2, au temps du vol du centre, de la remise et du contrôle. Sans J1 ou sans J2 : B(Z).
    /// </summary>
    private ValeurNotee ValeurDuCentre(Scene s, double zu, double zv, double qadv)
    {
        (JoueurVu Joueur, double U, double V)? j1 = null;
        double plusPres = double.PositiveInfinity;
        foreach ((JoueurVu j, double ju, double jv) in s.Partenaires)
        {
            if (j.EstGardien) continue;
            double distance = Distance(ju, jv, zu, zv);
            if (distance < _p.CentreRayonZone && distance < plusPres) { plusPres = distance; j1 = (j, ju, jv); }
        }
        return ValeurDeLaRemise(s, zu, zv, qadv, j1);
    }

    /// <summary>
    /// R146, 3, la remise : la valeur du lieu de J2 (le partenaire de champ le plus proche de J1, autre que J1 et le
    /// porteur), au temps du vol du centre, de la remise et du contrôle ; sans J1 ou sans J2 : B(Z). Un seul exemplaire,
    /// pour R146 (J1 : le plus proche de Z) et pour R177 (lot « jeu ouvert » : J1 est le partenaire visé).
    /// </summary>
    private ValeurNotee ValeurDeLaRemise(Scene s, double zu, double zv, double qadv, (JoueurVu Joueur, double U, double V)? j1)
    {
        if (j1 is (JoueurVu premier, double au, double av))
        {
            // Lot 18 : la recherche de J2 est partagée avec R219, B1 (LaValeurDuCentre.cs) ; la même boucle qu'avant.
            if (PartenaireDeLaRemise(s, premier, au, av) is (JoueurVu second, double bu, double bv))
            {
                double t = Distance(zu, zv, s.U, s.V) / _valeur.LobeeVitesse + Distance(bu, bv, au, av) / _p.PasseVitesseEstimee + _p.ControleDelai * DureeDuPas;
                ValeurDUnLieu q = ValeurLue(s, bu, bv, t, second, garde: false);
                return new ValeurNotee(q.Q, ValeurDuJeu.LitLaDefense ? t : null, q.Composante, q.CourseLibre, q.Presseur, qadv)
                {
                    Remise = $"{premier.Numero} vers {second.Numero}", CouvreurDePi = q.Couvreur, ReculDeLaLigneDePi = q.Recul,
                    GardeAuControle = q.Dispute ? q.G0 : null, GardeALaDecision = q.Dispute ? q.G1 : null,
                };
            }
        }
        return new ValeurNotee(CarteDeFond(Distance(zu, zv, _longueur, 0.0)), null, ComposanteFond, 0, null, qadv);
    }

    // ------------------------------------------------------------------ R144 : attendre le démarquage

    /// <summary>
    /// R144 : N*, la plus haute note (R140, sans bruit, sans préférence) des passes au sol et lobées que le porteur
    /// évaluerait sur la photo avancée Φ : chaque joueur, sauf lui, déplacé de sa vitesse de la photo × « decision.periode »
    /// (gardiens compris). Tout y est lu sur Φ : les partenaires vus, le hors-jeu, les fermetures, la réception, sa
    /// pression, Π. Aucun tirage ; rien n'entre dans les options. Rien si aucune passe n'y est possible.
    /// </summary>
    private (double Note, string Option, int Numero)? MeilleurePasseDansUneDemiSeconde(Scene s, double w, double technique)
    {
        double delta = _p.Periode * DureeDuPas;
        var joueurs = new List<JoueurVu>(s.Photo.Joueurs.Count);
        foreach (JoueurVu j in s.Photo.Joueurs)
            joueurs.Add(j.Equipe == s.Porteur.Equipe && j.Numero == s.Porteur.Numero ? j : j with { X = j.X + j.Vx * delta, Y = j.Y + j.Vy * delta });
        Scene phi = Regarder(s.Photo with { Joueurs = joueurs }, s.Porteur);
        (double Note, string Option, int Numero)? meilleure = null;
        var cibles = CiblesDesPasses(phi);
        // R236 (lot 29, éteinte dans le jeu) : la même lecture que les options du porteur, sur la photo avancée.
        double[]? fermetures = Lot29.ChoixDuLob ? new double[cibles.Count] : null;
        int rang = -1;
        foreach ((JoueurVu j, double ju, double jv, double du, double dv, double d) in cibles)
        {
            rang++;
            double p = ReussiteDeLaPasseAuSol(phi, j, ju, jv, du, dv, d, technique, out PassePrevue? prevue, out double f, out _);
            if (fermetures != null) fermetures[rang] = f;
            double note = NoteEnButDeLaPasseAuSol(phi, j, ju, jv, du, dv, p, w, ref prevue, out _);
            if (meilleure == null || note > meilleure.Value.Note) meilleure = (note, OptionPasseAuSol, j.Numero);
        }
        rang = -1;
        foreach ((JoueurVu j, _, _, double du, double dv, double d) in cibles)
        {
            rang++;
            if (d < _p.LobeeDistanceMin) continue;
            if (fermetures != null && LobeEcartee(d, fermetures[rang])) continue;
            double p = ReussiteDeLaPasseLobee(phi, du, dv, d, technique, out _);
            double note = NoteEnButDeLaPasseLobee(phi, j, du, dv, d, p, w, out _);
            if (meilleure == null || note > meilleure.Value.Note) meilleure = (note, OptionPasseLobee, j.Numero);
        }
        return meilleure;
    }

    /// <summary>
    /// R141, 3 et R144 : la temporisation en probabilité de but. p_t lit la pression qui vient, π(P0, Δ) dans Π (le désigné
    /// qui arrive ferme la fenêtre) ; la note est p_t × max(Q(P0, Δ) ; N*) − w × (1 − p_t) × Qadv(P0), l'usure à part.
    /// </summary>
    private double NoteEnButDeLaTemporisation(Scene s, double w, double technique, out double pt, out ValeurNotee valeur)
    {
        double delta = _p.Periode * DureeDuPas;
        double qadv = ValeurDeLaPerteAuPorteur(s);
        Projection pr = ProjectionDe(s);
        int presseur = Presseur(pr, s.U, s.V, garde: true, null, out double reaction, out bool avecSaVitesse);
        PhotoDeLInstant projetee = Projeter(s, pr, s.U, s.V, delta, s.Porteur, null, presseur, reaction, avecSaVitesse, out JoueurVu lui);
        // R156 : le couvreur de cette projection, pour les notes (ValeurLue ne la refait pas).
        int? couvreurDeLAttente = _couvreurDePi;
        double? reculDeLAttente = _reculDePi;
        // R167 (lot « valeur de la possession », éteinte dans le jeu) : p_t se lit dans le duel prévu (le défenseur peut-il
        // l'atteindre, tacle-t-il, gagne-t-il), à la place de la pression qui vient.
        DuelPrevu? duel = AttenteLueDansLeDuel ? DuelDeLAttente(s) : null;
        pt = duel is DuelPrevu prevu ? prevu.PGarde : BornerP(1.0 - _p.TemporisationPertePression * _modeleDuTir.Pression(projetee, lui));
        // R169 (éteinte dans le jeu) : la part « rester » ne compte plus la chance du tir que le porteur a déjà : max(Qcourse ; B).
        ValeurDUnLieu q = ValeurLue(s, s.U, s.V, delta, s.Porteur, garde: true, null, projetee, lui, sansLeTir: AttenteSansLeMemeTirLue);
        valeur = new ValeurNotee(q.Q, delta, q.Composante, q.CourseLibre, q.Presseur, qadv) { CouvreurDePi = q.Couvreur ?? couvreurDeLAttente, ReculDeLaLigneDePi = q.Recul ?? reculDeLAttente, Duel = duel };
        double gain = q.Q;
        // R293 (lot 61, éteinte dans le jeu) : le gain de l'attente du démarquage ne compte que pour protéger le ballon ou servir un coéquipier qui s'offre.
        if (ValeurDuJeu.AttendLeDemarquage && LAttenteSeJustifie(s) && MeilleurePasseDansUneDemiSeconde(s, w, technique) is (double note, string option, int numero))
        {
            valeur = valeur with { NEtoile = note, AttenteDe = $"{option} {numero}" };
            if (note > gain)
            {
                gain = note;
                // R169, 2 : la composante notée de la temporisation est alors « attente » (N*) ; jamais « tir ».
                if (AttenteSansLeMemeTirLue) valeur = valeur with { Composante = ComposanteAttente };
            }
        }
        return pt * gain - _p.PoidsRisque * (1.0 - pt) * qadv;
    }

    // ------------------------------------------------------------------ les compteurs

    /// <summary>Compteurs (a) et (c), à chaque décision du porteur : options évaluées, option choisie, et ce qu'on sait d'un tir choisi.</summary>
    private void CompterLaDecision(Scene s, long attente, string cas, List<NoteDOption> options, List<DetailDOption>? details, string? choix, bool tirDeRepli)
    {
        CompteursDeLaValeurDuJeu c = CompteursDeLaValeurDuJeu;
        c.Decisions++;
        ValeurNotee? temporisation = null;
        for (int i = 0; i < options.Count; i++)
        {
            CompteursDeLaValeurDuJeu.Plus(c.Evaluees, options[i].Option);
            if (options[i].Option == OptionTemporisation && details != null) temporisation = details[i].Valeur;
        }
        if (choix == null) return;
        CompteursDeLaValeurDuJeu.Plus(c.Choisies, choix);
        if (choix == OptionTemporisation && temporisation is { ParAttente: true }) c.TemporisationsParAttente++;
        if (choix != OptionTir) return;
        c.Tirs++;
        if (tirDeRepli) c.TirsDeRepli++;
        if (_longueur - s.U > ModeleDuTir.ProfondeurDeLaSurface || Maths.Absolu(s.V) > ModeleDuTir.DemiLargeurDeLaSurface) c.TirsHorsSurface++;
        if (cas == CasJeu && attente == _p.ControleDelai) c.TirsALaPremiereDecision++;
        if (temporisation != null) CompteursDeLaValeurDuJeu.Plus(c.ComposanteAuTir, temporisation.Composante);
    }

    /// <summary>Les compteurs d'une décision du porteur : ceux du chantier 3, puis ceux du lot « valeur de la possession » (aucune règle ne les lit).</summary>
    private void CompterLesDecisions(Scene s, long attente, string cas, List<NoteDOption> options, List<DetailDOption>? details, string? choix, bool tirDeRepli)
    {
        CompterLaDecision(s, attente, cas, options, details, choix, tirDeRepli);
        CompterLaPossessionALaDecision(s, attente, cas, options, details, choix);
    }
}
