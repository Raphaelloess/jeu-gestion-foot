using Jeu.Match.Agents.Etat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// Lot 12 « gardien, visée, soutien » du 2026-12-22 (R186 à R192 ; spécification
/// specs/moteur-de-match/12-lot-gardien-soutien-visee.md), côté Décision. TOUTES ÉTEINTES DANS LE JEU : un interrupteur
/// par règle (<see cref="InterrupteursDuLot12"/>), éteint = le code d'avant, au bit près. Un réglage nouveau,
/// « appel.course_max » (R189, R190), demandé règles allumées ou non, après tous les autres.
///
/// Où chaque règle est écrite :
/// - R186, en jeu le gardien réagit au ballon : ModeleDuTir.cs (GardienQuiDevine) pour la chance que lit le tireur, et la
///   Physique (TirEtGardien.cs) pour le tirage de lecture qui n'est plus fait ;
/// - R187, le tireur vise un tiers du but : ModeleDuTir.cs (ChoisirLaZone, MeilleureSommeDesZones) et ce fichier
///   (<see cref="ViseeParZoneLue"/>, <see cref="ZoneDuTir"/>), lue par TirerDeLoin.cs et ValeurDeLaPossession.cs ;
/// - R188, suivre l'action : ce fichier (<see cref="AllureDeSoutien"/>), lue par DecisionDesJoueurs.Cibles après R28 ;
/// - R189, arriver de la deuxième ligne, et R190, se montrer entre les lignes : ce fichier
///   (<see cref="CoursesDeSoutien"/>), lues par Cibles après R179 et avant R27 ;
/// - R191, décrocher ou prendre la profondeur, et R192, rentrer ou s'écarter : ce fichier
///   (<see cref="DecalerLesPlaces"/>), lues par Cibles après R25 et avant R26.
///
/// HASARD : R187 tire un nombre du flux « decision » quand le tir est retenu, après tous les bruits des notes ; les
/// autres règles de ce fichier ne tirent rien. MIROIR : tout est écrit dans le repère de l'équipe (u vers le but adverse).
///
/// COMPORTEMENTS RÉELS REPRODUITS (spécification, section 2) : un tireur vise un côté du but, pas un point au centimètre ;
/// les milieux accompagnent l'action, l'un arrive lancé dans la surface après les attaquants, un autre se montre entre la
/// défense et le milieu adverses, et il reste quelqu'un derrière le ballon. SANS SOURCE : L12-2 à L12-6 (le tiers et ses
/// trois points, l'échelle du soutien, un seul coureur, ses points et sa distance, le milieu exact entre les lignes et
/// l'équilibre à un, l'ampleur de 8 m). Aucun chiffre n'est visé.
///
/// LECTURES SIGNALÉES AU RAPPORT (la spécification ne les tranche pas mot pour mot) :
/// - R189, 5 et R190, 5, « tant que la condition tient » : lu à la lettre, une passe en vol entre partenaires fait tomber
///   la condition (« un partenaire TIENT le ballon ») et finit la course ; un nouveau choix se fait au ballon tenu suivant ;
/// - R189, « la condition de R179 est fausse » : la condition de lieu de R179 (aile, dernier tiers), que R179 soit
///   allumée ou non ;
/// - R189, 2 et 3 : le point est choisi d'abord (ouverture ; à égalité, celui que son meilleur candidat atteint le plus
///   tôt) ; si le point choisi n'a aucun candidat, personne ne part ;
/// - R190, 1, « positions de la photo » : les positions réelles des joueurs adverses dans la photo de l'instant ;
/// - R190, 3, « place de photo » : la place visée du pas après R25, R191 et R192 ;
/// - R191 et R192 jouent aussi ballon mort et à la mise en place (elles déplacent la place de photo elle-même).
/// </summary>
public sealed partial class DecisionDesJoueurs
{
    private readonly InterrupteursDuLot12 _lot12 = InterrupteursDuLot12.Eteints;

    /// <summary>Les interrupteurs du lot 12, tels que le moteur les règle. Tous éteints dans le jeu. R186 règle le modèle du tir de la Décision.</summary>
    public InterrupteursDuLot12 Lot12
    {
        get => _lot12;
        init
        {
            _lot12 = value;
            value.Regler(_modeleDuTir);
        }
    }

    /// <summary>Les compteurs hors journal du lot (le même objet que celui de la Physique, si le moteur le donne).</summary>
    public CompteursDuLot12 CompteursDuLot12 { get; init; } = new();

    /// <summary>« appel.course_max » : la course la plus longue vers un point de R189 ou de R190, au cran 5 (mètres). SANS SOURCE, L12-4.</summary>
    private double _appelCourseMax;

    private void DemanderLesReglagesDuLot12(LecteurDeReglages reglages)
    {
        _appelCourseMax = reglages.Demander("appel.course_max");
        if (!(_appelCourseMax > 0.0))
            throw LecteurDeReglages.MauvaisReglage("appel.course_max", "un nombre de mètres plus grand que zéro : c'est la course la plus longue d'un milieu vers la surface ou entre les lignes, au cran 5 de son curseur (R189, R190)");
    }

    // ------------------------------------------------------------------ R187 : le tireur vise un tiers du but

    /// <summary>R187 : lue seulement avec R133 (la chance du tir) et R134 (le choix de la visée), qu'elle remplace ; sans elles, sans effet.</summary>
    private bool ViseeParZoneLue => Lot12.ViseeParZone && TirEtGardien.ChanceDuTirUnique && TirEtGardien.ChoixDeLaVisee;

    /// <summary>R187, 1 à 3 : la zone et la vitesse choisies par ce porteur sur la photo du pas (le modèle garde la dernière réponse).</summary>
    private ModeleDuTir.ZoneDuTir ZoneDuTir(Scene s) => _modeleDuTir.ChoisirLaZone(s.Photo, s.Porteur);

    /// <summary>
    /// R187, 4 et 7 : le point de la zone (0 à 2, par v croissant dans le repère du tireur). « impose » : le paramètre
    /// « point_de_zone » d'un tir forcé (aucun tirage). Sinon un tirage U du flux « decision », fait ici, quand le tir est
    /// retenu, donc après tous les bruits des notes : partie entière de 3U.
    /// </summary>
    private int PointDeLaZone(Hasard? flux, int? impose)
    {
        if (impose is int n) return n;
        if (flux == null) return ListeDActions.PointDeZoneParDefaut;
        int point = (int)(ModeleDuTir.PointsParZone * flux.Unite());
        return point < ModeleDuTir.PointsParZone ? point : ModeleDuTir.PointsParZone - 1;
    }

    // ------------------------------------------------------------------ R191, R192 : la place de photo se décale

    /// <summary>R192 : la plus grande largeur |v| d'une place écartée (mètres ; la spécification l'écrit, un mètre en deçà de la touche : une donnée de la règle, pas un réglage).</summary>
    public const double LargeurMaxDUnePlaceEcartee = 33.0;

    /// <summary>Le cran neutre d'un curseur (Notations : s(3) = 0).</summary>
    private const long CranNeutre = 3;

    private int _placesDecaleesDuPas, _placesEcarteesDuPas, _soutiensDuPas;
    private bool _equilibreDuPas;

    private static string RoleDeLaPhase(string phase) => phase == PhaseRelance ? TactiqueDeLEquipe.RoleRelance : TactiqueDeLEquipe.RoleAttaquePlacee;

    /// <summary>
    /// R191 et R192, équipe en possession, après R25 et avant R26, ligne défensive comprise. R191 : u de la place +=
    /// s(cran de « decrochage_profondeur ») × « placement.rayon_liberte_max » (cran 1 : plus bas ; cran 5 : plus haut).
    /// R192 : |v| += s(cran de « interieur_largeur ») × « placement.rayon_liberte_max », sans changer de côté, |v| gardé
    /// entre 0 et <see cref="LargeurMaxDUnePlaceEcartee"/> ; v = 0 : rien. Curseurs lus dans le rôle de la phase. Au cran
    /// 3, rien n'est touché (pas même un « + 0 »). Un joueur « posté » par une situation n'est pas déplacé. La cible
    /// reste bornée ensuite par le hors-jeu (R26) et par le terrain (R29).
    /// </summary>
    private void DecalerLesPlaces(PhotoDeLInstant photo, Equipe e, string phase, double[] u, double[] v, bool compter)
    {
        if (!Lot12.DecrochageOuProfondeur && !Lot12.InterieurOuLargeur) return;
        string role = RoleDeLaPhase(phase);
        for (int k = TactiqueDeLEquipe.PremierEmplacementDeChamp; k <= TactiqueDeLEquipe.DernierEmplacement; k++)
        {
            if (EstPoste(photo, e, k)) continue;
            if (Lot12.DecrochageOuProfondeur && e.Tactique.Curseur(k, role, InterrupteursDuLot12.CurseurDecrochageOuProfondeur) is long profondeur && profondeur != CranNeutre)
            {
                u[k] += TactiqueDeLEquipe.S(profondeur) * _r.RayonLiberteMax;
                if (compter) _placesDecaleesDuPas++;
            }
            if (Lot12.InterieurOuLargeur && v[k] != 0.0 && e.Tactique.Curseur(k, role, InterrupteursDuLot12.CurseurInterieurOuLargeur) is long largeur && largeur != CranNeutre)
            {
                double ecart = Maths.Borner(Maths.Absolu(v[k]) + TactiqueDeLEquipe.S(largeur) * _r.RayonLiberteMax, 0.0, LargeurMaxDUnePlaceEcartee);
                v[k] = ecart == 0.0 ? 0.0 : v[k] > 0.0 ? ecart : -ecart;
                if (compter) _placesEcarteesDuPas++;
            }
        }
    }

    /// <summary>Vrai si l'emplacement « k » de l'équipe est tenu par un joueur qu'une situation a « posté » (sa place est imposée).</summary>
    private bool EstPoste(PhotoDeLInstant photo, Equipe e, int k)
    {
        if (_postes.Count == 0) return false;
        foreach (JoueurVu j in photo.Joueurs)
        {
            if (j.Equipe != e.Nom || j.Emplacement != k) continue;
            foreach (PosteImpose p in _postes)
                if (p.Equipe == j.Equipe && p.Numero == j.Numero) return true;
        }
        return false;
    }

    // ------------------------------------------------------------------ R188 : suivre l'action

    /// <summary>
    /// R188, après R28, pour un joueur de champ de l'équipe en possession (ni porteur, ni membre de la ligne défensive, ni
    /// joueur sans décision), ballon en jeu : si sa place visée est DEVANT lui (u visé > u du joueur), il court à l'allure
    /// 1 quand elle est à plus de « placement.distance_sprint » × (5 − cran) / 4, cran du curseur « soutien » lu dans le
    /// rôle de la phase. Cran 1 : la distance de R28, rien ne change ; cran 5 : toujours. La place visée ne change pas.
    /// Rend l'allure (celle reçue si la règle ne joue pas).
    /// </summary>
    private double AllureDeSoutien(PhotoDeLInstant photo, Equipe e, string phase, int sens, JoueurVu j, double uVise, double distance, double allure)
    {
        if (allure >= 1.0) return allure;
        if (photo.Ballon.Etat == BallonSurLeTerrain.Mort || photo.RemiseAJouer != null) return allure;
        int k = j.Emplacement!.Value;
        if (e.LigneDefensive.Contains(k) || _sansDecision.Contains((j.Equipe, j.Numero))) return allure;
        if (!(uVise > U(sens, j.X))) return allure;
        long cran = e.Tactique.Curseur(k, RoleDeLaPhase(phase), InterrupteursDuLot12.CurseurSoutien);
        if (!(distance > _r.DistanceSprint * (CranMax - cran) / (CranMax - CranMin))) return allure;
        _soutiensDuPas++;
        return 1.0;
    }

    private const long CranMin = 1, CranMax = 5;

    // ------------------------------------------------------------------ R189, R190 : les courses

    /// <summary>R189, 1 : la demi-largeur de la surface de but (Lois du jeu : 18,32 m de large). Pas un réglage.</summary>
    public const double DemiLargeurDeLaSurfaceDeBut = 9.16;

    /// <summary>Le rang d'une règle de course dans la mémoire et les compteurs : R189 puis R190.</summary>
    private const int CourseR189 = 0, CourseR190 = 1;

    // La mémoire de R189, 5 et de R190, 5 : (coureur, point) par équipe (A, B) et par règle. « Avant » : à la fin du pas
    // précédent ; « DuPas » : ce que le dernier calcul des cibles de ce pas a retenu (les cibles peuvent être refaites dans
    // le même pas, R104 : chaque calcul repart de « Avant »). Vidée à chaque période ; une perte de balle la vide d'elle-même
    // (l'équipe n'a plus le ballon : la condition tombe).
    private readonly (int Numero, int Point)?[,] _coursesAvant = new (int, int)?[2, 2];
    private readonly (int Numero, int Point)?[,] _coursesDuPas = new (int, int)?[2, 2];

    private void OublierLesCoursesDuPas()
    {
        for (int e = 0; e < 2; e++)
            for (int r = 0; r < 2; r++) _coursesDuPas[e, r] = null;
        _soutiensDuPas = 0;
        _placesDecaleesDuPas = 0;
        _placesEcarteesDuPas = 0;
        _equilibreDuPas = false;
    }

    /// <summary>R5 : à l'ouverture d'une période, rien ne passe de la précédente.</summary>
    private void OublierLeLot12()
    {
        OublierLesCoursesDuPas();
        for (int e = 0; e < 2; e++)
        {
            for (int r = 0; r < 2; r++) { _coursesAvant[e, r] = null; _receptionsAttendues[e, r] = null; }
            _perteAuPas[e] = null;
        }
        _possessionSuivie = null;
        _entreeDansLaSurface = false;
    }

    /// <summary>
    /// R189 et R190, pour l'équipe « e » en possession, en phase d'attaque placée, quand un de ses joueurs de champ TIENT
    /// le ballon (hors remise à jouer). Rend, par rang de la photo, le point visé (repère de l'équipe) et le motif du
    /// joueur envoyé ; rien si aucune des deux règles ne joue.
    ///
    /// R189, « arriver de la deuxième ligne » : le ballon est à « tir.distance_max » ou moins de la ligne de but adverse
    /// (ub ≥ L − cette distance) et il n'est pas sur l'aile dans le dernier tiers (là, R179 décide seule). Trois points :
    /// (L − 11 ; 0), (L − 11 ; −9,16), (L − 11 ; +9,16), u plafonné à la limite (R26). Le point : la plus grande ouverture
    /// (R27) ; à égalité, celui que son coureur atteint le plus tôt, puis cet ordre. Le coureur : parmi les joueurs
    /// derrière le ballon (u ≤ ub), à « appel.course_max » × (cran − 1) / 4 du point ou moins (cran de « entree_surface »,
    /// rôle « attaque_placee » ; cran 1 : jamais), la plus courte durée de course (R7, départ arrêté) ; à égalité, le plus
    /// petit numéro. Un seul. Motif « appel_surface », allure 1.
    ///
    /// R190, « se montrer entre les lignes » : u_I est le milieu entre la moyenne des u de la ligne défensive adverse et
    /// celle de sa ligne de milieu (joueurs de champ présents) ; rien si une ligne est vide, si la défense n'est pas plus
    /// haute que le milieu, ou si u_I ≤ ub. Trois points : (u_I ; −13,6), (u_I ; 0), (u_I ; +13,6), les centres des trois
    /// couloirs intérieurs (R20), u plafonné à la limite. Même choix du point. Le joueur : sous u_I (u &lt; u_I), place de
    /// photo dans un couloir intérieur (|v| ≤ 20,4), même distance maximale avec le curseur « entre_les_lignes » ; ni un
    /// coureur de R179, ni celui de R189. Équilibre : s'il ne restait, après R189 et R190, aucun joueur hors ligne, de
    /// couloir intérieur, derrière le ballon, R190 ne s'applique pas. Motif « entre_les_lignes », allure de R28 et R188.
    ///
    /// Pas de va-et-vient (R189, 5 ; R190, 5) : le coureur et son point sont gardés tant que la condition tient, sauf si un
    /// autre point est plus ouvert d'au moins « placement.gain_min_demarquage » (le coureur reste, le point change). Une
    /// fois lancé, il peut dépasser le ballon et sortir de la distance maximale. Le coureur qui reçoit le ballon devient
    /// porteur : l'appel est effacé, personne ne part à ce pas pour cette règle. Exclus toujours : le gardien, le porteur,
    /// les membres de la ligne défensive, un joueur sans décision.
    /// </summary>
    private (double U, double V, string Motif)?[]? CoursesDeSoutien(PhotoDeLInstant photo, Equipe e, string phase, int sens, double ub, double vb,
        double limite, List<(double U, double V)> adversairesDeChamp, double[] v, (double U, double V)?[]? appels)
    {
        if (!Lot12.ArriveeDeLaDeuxiemeLigne && !Lot12.EntreLesLignes) return null;
        if (phase != PhaseAttaquePlacee) return null;
        if (photo.Ballon.Etat != BallonSurLeTerrain.Tenu || photo.Ballon.EquipeDuPorteur != e.Nom || photo.RemiseAJouer != null) return null;
        if (Chercher(photo, e.Nom, photo.Ballon.NumeroDuPorteur) is not JoueurVu porteur || porteur.EstGardien) return null;
        int rang = Rang(e.Nom);
        (double U, double V, string Motif)?[]? courses = null;
        Span<(double U, double V)> points = stackalloc (double, double)[PointsDeCourse];
        int coureurDeR189 = -1;

        if (Lot12.ArriveeDeLaDeuxiemeLigne && ub >= _longueur - _p.TirDistanceMax && !SurLAileDansLeDernierTiers(ub, vb))
        {
            double pu = _longueur - DistanceDuPointDePenalty;
            if (pu > limite) pu = limite;
            points[0] = (pu, 0.0);
            points[1] = (pu, -DemiLargeurDeLaSurfaceDeBut);
            points[2] = (pu, DemiLargeurDeLaSurfaceDeBut);
            coureurDeR189 = ChoisirLaCourse(photo, e, sens, ub, vb, porteur, points, InterrupteursDuLot12.CurseurEntreeDansLaSurface, CourseR189,
                adversairesDeChamp, uMax: ub, borneComprise: true, vDesPlaces: null, appels, dejaPris: -1, out int point);
            if (coureurDeR189 >= 0)
            {
                (courses ??= new (double, double, string)?[photo.Joueurs.Count])[coureurDeR189] = (points[point].U, points[point].V, ListeDActions.MotifAppelDeSurface);
                _coursesDuPas[rang, CourseR189] = (photo.Joueurs[coureurDeR189].Numero, point);
            }
        }

        if (Lot12.EntreLesLignes && HauteurEntreLesLignes(photo, e, sens) is double uI && uI > ub)
        {
            double pu = uI > limite ? limite : uI, couloir = Placement.LargeurDeCouloir(_largeur);
            points[0] = (pu, -couloir);
            points[1] = (pu, 0.0);
            points[2] = (pu, couloir);
            int coureur = ChoisirLaCourse(photo, e, sens, ub, vb, porteur, points, InterrupteursDuLot12.CurseurEntreLesLignes, CourseR190,
                adversairesDeChamp, uMax: uI, borneComprise: false, vDesPlaces: v, appels, dejaPris: coureurDeR189, out int point);
            if (coureur >= 0)
            {
                // R190, 4 : l'équilibre. Il doit rester un joueur hors ligne, de couloir intérieur, derrière le ballon.
                bool ilEnReste = false;
                for (int i = 0; i < photo.Joueurs.Count && !ilEnReste; i++)
                {
                    JoueurVu j = photo.Joueurs[i];
                    if (j.Equipe != e.Nom || !EstDeChamp(j) || j.Numero == porteur.Numero || i == coureur || i == coureurDeR189 || appels?[i] != null) continue;
                    int k = j.Emplacement!.Value;
                    if (e.LigneDefensive.Contains(k) || Maths.Absolu(v[k]) > DemiLargeurDesCouloirsInterieurs()) continue;
                    ilEnReste = U(sens, j.X) <= ub;
                }
                if (ilEnReste)
                {
                    (courses ??= new (double, double, string)?[photo.Joueurs.Count])[coureur] = (points[point].U, points[point].V, ListeDActions.MotifEntreLesLignes);
                    _coursesDuPas[rang, CourseR190] = (photo.Joueurs[coureur].Numero, point);
                }
                else _equilibreDuPas = true;
            }
        }
        return courses;
    }

    private const int PointsDeCourse = 3;

    /// <summary>R190, 3 : la demi-largeur des trois couloirs intérieurs (R20 : un couloir et demi de part et d'autre de l'axe, 20,4 m).</summary>
    private double DemiLargeurDesCouloirsInterieurs() => 1.5 * Placement.LargeurDeCouloir(_largeur);

    /// <summary>
    /// R190, 1 : u_I, dans le repère de l'équipe « e » : le milieu entre la moyenne des u de la ligne défensive adverse et
    /// celle de sa ligne de milieu (R22, R90 ; joueurs de champ présents, positions réelles de la photo de l'instant).
    /// Rien si une des deux lignes est vide ou si la défense n'est pas plus haute en u que le milieu.
    /// </summary>
    private double? HauteurEntreLesLignes(PhotoDeLInstant photo, Equipe e, int sens)
    {
        double sommeDeLaDefense = 0.0, sommeDuMilieu = 0.0;
        int defenseurs = 0, milieux = 0;
        foreach (JoueurVu a in photo.Joueurs)
        {
            if (a.Equipe == e.Nom || !EstDeChamp(a)) continue;
            Equipe adverse = Trouver(a.Equipe);
            int k = a.Emplacement!.Value;
            if (adverse.LigneDefensive.Contains(k)) { sommeDeLaDefense += U(sens, a.X); defenseurs++; }
            else if (adverse.LigneDuMilieu.Contains(k)) { sommeDuMilieu += U(sens, a.X); milieux++; }
        }
        if (defenseurs == 0 || milieux == 0) return null;
        double uDeLaDefense = sommeDeLaDefense / defenseurs, uDuMilieu = sommeDuMilieu / milieux;
        if (!(uDeLaDefense > uDuMilieu)) return null;
        return (uDeLaDefense + uDuMilieu) / 2.0;
    }

    /// <summary>
    /// R189, 2, 3 et 5 (et R190 par renvoi) : le coureur d'une règle de course et son point, parmi « points » (repère de
    /// l'équipe, dans l'ordre de la règle). Rend le rang du coureur dans la photo, ou −1 : personne.
    /// « uMax », « borneComprise » : un candidat nouveau est à u ≤ uMax (R189 : derrière le ballon) ou u &lt; uMax (R190 : sous
    /// u_I). « vDesPlaces » : s'il est donné, la place de photo du candidat est dans un couloir intérieur (R190, 3).
    /// « appels » : les coureurs de R179, exclus ; « dejaPris » : le coureur de l'autre règle, exclu.
    /// </summary>
    private int ChoisirLaCourse(PhotoDeLInstant photo, Equipe e, int sens, double ub, double vb, JoueurVu porteur, ReadOnlySpan<(double U, double V)> points,
        string curseur, int regle, List<(double U, double V)> adversairesDeChamp, double uMax, bool borneComprise, double[]? vDesPlaces,
        (double U, double V)?[]? appels, int dejaPris, out int point)
    {
        point = -1;
        Span<double> ouvertures = stackalloc double[PointsDeCourse];
        for (int p = 0; p < PointsDeCourse; p++)
            ouvertures[p] = Placement.Ouverture(points[p].U, points[p].V, ub, vb, adversairesDeChamp, _r.CouloirOuvert);

        // R189, 5 : le coureur en place est gardé, avec son point, sauf si un autre point est plus ouvert d'au moins le gain.
        if (_coursesAvant[Rang(e.Nom), regle] is (int numero, int pointGarde))
        {
            // Il a reçu le ballon : l'appel est effacé ; un autre peut partir au pas suivant.
            if (numero == porteur.Numero) return -1;
            for (int i = 0; i < photo.Joueurs.Count; i++)
            {
                JoueurVu j = photo.Joueurs[i];
                if (j.Equipe != e.Nom || j.Numero != numero) continue;
                if (!PeutCourir(e, j, porteur) || i == dejaPris || appels?[i] != null) break;
                int autre = -1;
                double duree = double.PositiveInfinity;
                for (int p = 0; p < PointsDeCourse; p++)
                {
                    if (p == pointGarde || !(ouvertures[p] - ouvertures[pointGarde] >= _r.GainMinDemarquage)) continue;
                    double d = DureeDeCourseDe(j, Distance(j.X, j.Y, X(sens, points[p].U), Y(sens, points[p].V)));
                    if (autre < 0 || ouvertures[p] > ouvertures[autre] || ouvertures[p] == ouvertures[autre] && d < duree) { autre = p; duree = d; }
                }
                point = autre >= 0 ? autre : pointGarde;
                return i;
            }
        }

        // R189, 3 : par point, le candidat à la plus courte durée de course (la photo range les joueurs par numéro
        // croissant : « < » garde le plus petit numéro à égalité).
        Span<int> candidats = stackalloc int[PointsDeCourse];
        Span<double> durees = stackalloc double[PointsDeCourse];
        for (int p = 0; p < PointsDeCourse; p++)
        {
            candidats[p] = -1;
            durees[p] = double.PositiveInfinity;
            double px = X(sens, points[p].U), py = Y(sens, points[p].V);
            for (int i = 0; i < photo.Joueurs.Count; i++)
            {
                JoueurVu j = photo.Joueurs[i];
                if (j.Equipe != e.Nom || !PeutCourir(e, j, porteur) || i == dejaPris || appels?[i] != null) continue;
                double uj = U(sens, j.X);
                if (borneComprise ? uj > uMax : uj >= uMax) continue;
                int k = j.Emplacement!.Value;
                if (vDesPlaces != null && Maths.Absolu(vDesPlaces[k]) > DemiLargeurDesCouloirsInterieurs()) continue;
                long cran = e.Tactique.Curseur(k, TactiqueDeLEquipe.RoleAttaquePlacee, curseur);
                if (cran <= CranMin) continue;
                double distance = Distance(j.X, j.Y, px, py);
                if (distance > _appelCourseMax * (cran - CranMin) / (CranMax - CranMin)) continue;
                double duree = DureeDeCourseDe(j, distance);
                if (duree < durees[p]) { durees[p] = duree; candidats[p] = i; }
            }
        }
        // R189, 2 : le point de plus grande ouverture ; à égalité, celui que son coureur atteint le plus tôt, puis l'ordre.
        int choisi = 0;
        for (int p = 1; p < PointsDeCourse; p++)
            if (ouvertures[p] > ouvertures[choisi] || ouvertures[p] == ouvertures[choisi] && durees[p] < durees[choisi]) choisi = p;
        if (candidats[choisi] < 0) return -1;
        point = choisi;
        return candidats[choisi];
    }

    /// <summary>Communs à R188, R189 et R190 : un joueur de champ de l'équipe, qui n'est ni le porteur, ni un membre de la ligne défensive, ni un joueur sans décision.</summary>
    private bool PeutCourir(Equipe e, JoueurVu j, JoueurVu porteur) =>
        EstDeChamp(j) && j.Numero != porteur.Numero && !e.LigneDefensive.Contains(j.Emplacement!.Value) && !_sansDecision.Contains((j.Equipe, j.Numero));

    // ------------------------------------------------------------------ les compteurs hors journal (section 6 : c, d, e)

    /// <summary>La fenêtre du compteur (e), en secondes : un tir adverse dans les 15 s qui suivent un ballon perdu pendant une course. Une borne de lecture, pas un réglage.</summary>
    private const double FenetreDuPrixDesCourses = 15.0;

    // Une course finie par une passe vers le coureur : on attend de voir s'il la reçoit (par équipe, par règle).
    private readonly int?[,] _receptionsAttendues = new int?[2, 2];
    private readonly long?[] _perteAuPas = new long?[2];
    private string? _possessionSuivie;
    private bool _entreeDansLaSurface;
    private long _dernierTirCompte = -1;

    /// <summary>
    /// Les compteurs (c), (d) et (e) du lot, une fois par pas, sur les cibles finales. Rien du match n'en dépend. Les
    /// comptes des courses ne bougent que si R189 ou R190 est allumée ; (d) est compté toujours (il sert au match de
    /// référence, lot éteint).
    /// </summary>
    private void CompterLeLot12(PhotoDeLInstant photo)
    {
        CompteursDuLot12 c = CompteursDuLot12;
        c.PasEnSoutien += _soutiensDuPas;
        c.PlacesDecalees += _placesDecaleesDuPas;
        c.PlacesEcartees += _placesEcarteesDuPas;
        if (_equilibreDuPas) c.EntreLesLignesRetenuParLEquilibre++;
        FrappeVue? tir = photo.Frappe is FrappeVue f && f.Genre == GenreDuTir ? f : null;

        // (d) Le tir d'une possession qui n'est jamais entrée dans la surface : lu avant de suivre le ballon de ce pas
        // (un tir en vol y entre de lui-même).
        if (tir != null && tir.Pas != _dernierTirCompte)
        {
            _dernierTirCompte = tir.Pas;
            if (tir.Equipe == _possessionSuivie && !_entreeDansLaSurface) c.TirsDePossessionsSansSurface++;
        }
        if (photo.Possession != _possessionSuivie)
        {
            _possessionSuivie = photo.Possession;
            _entreeDansLaSurface = false;
        }
        if (_possessionSuivie != null && photo.Ballon.Etat != BallonSurLeTerrain.Mort && photo.Ballon.Etat != BallonSurLeTerrain.Absent)
        {
            int sens = photo.SensDe(_possessionSuivie);
            if (_longueur - U(sens, photo.Ballon.X) <= ModeleDuTir.ProfondeurDeLaSurface && Maths.Absolu(photo.Ballon.Y) <= ModeleDuTir.DemiLargeurDeLaSurface)
                _entreeDansLaSurface = true;
        }

        if (!Lot12.ArriveeDeLaDeuxiemeLigne && !Lot12.EntreLesLignes) return;
        for (int e = 0; e < 2; e++)
        {
            string equipe = _equipes[e].Nom;
            int rang = Rang(equipe);
            bool perdu = photo.Possession != equipe;
            bool perteComptee = false;
            // (e) Le tir adverse dans la fenêtre qui suit une perte.
            if (_perteAuPas[rang] is long perte)
            {
                if ((photo.Pas - perte) * DureeDuPas > FenetreDuPrixDesCourses) _perteAuPas[rang] = null;
                else if (tir != null && tir.Equipe != equipe && tir.Pas > perte)
                {
                    c.PertesSuiviesDUnTirAdverse++;
                    _perteAuPas[rang] = null;
                }
            }
            for (int r = 0; r < 2; r++)
            {
                (int Numero, int Point)? avant = _coursesAvant[rang, r], maintenant = _coursesDuPas[rang, r];
                // Une réception attendue : la passe partie vers le coureur à la fin de sa course.
                if (_receptionsAttendues[rang, r] is int attendu)
                {
                    bool? recue = null;
                    if (photo.Ballon.Etat == BallonSurLeTerrain.Tenu) recue = photo.Ballon.EquipeDuPorteur == equipe && photo.Ballon.NumeroDuPorteur == attendu;
                    else if (perdu || photo.Ballon.Etat == BallonSurLeTerrain.Mort || photo.Frappe is not FrappeVue enVol || enVol.NumeroVise != attendu) recue = false;
                    if (recue == true) c.CoursesFiniesParUneReception[r]++;
                    else if (recue == false)
                    {
                        if (perdu) { c.CoursesFiniesParUnePerte[r]++; perteComptee = true; }
                        else c.CoursesFiniesAutrement[r]++;
                    }
                    if (recue != null) _receptionsAttendues[rang, r] = null;
                }
                if (maintenant is (int coureur, int point))
                {
                    c.PasDeCourse[r]++;
                    if (avant?.Numero != coureur) c.Courses[r]++;
                    else if (avant.Value.Point != point) c.ChangementsDePoint[r]++;
                }
                if (avant is not (int ancien, _) || maintenant?.Numero == ancien) continue;
                // La course de « ancien » est finie à ce pas : comment ?
                if (photo.Ballon.Etat == BallonSurLeTerrain.Tenu && photo.Ballon.EquipeDuPorteur == equipe && photo.Ballon.NumeroDuPorteur == ancien)
                    c.CoursesFiniesParUneReception[r]++;
                else if (tir != null && tir.Equipe == equipe) c.CoursesFiniesParUnTir[r]++;
                else if (perdu) { c.CoursesFiniesParUnePerte[r]++; perteComptee = true; }
                else if (photo.Frappe is FrappeVue passe && passe.Equipe == equipe && passe.NumeroVise == ancien) _receptionsAttendues[rang, r] = ancien;
                else c.CoursesFiniesAutrement[r]++;
            }
            if (perteComptee)
            {
                c.PertesPendantUneCourse++;
                _perteAuPas[rang] = photo.Pas;
            }
        }
    }

    /// <summary>Au début de la préparation d'un pas : ce que le pas précédent a retenu devient la mémoire.</summary>
    private void RetenirLesCoursesDuPasPrecedent()
    {
        for (int e = 0; e < 2; e++)
            for (int r = 0; r < 2; r++) _coursesAvant[e, r] = _coursesDuPas[e, r];
    }
}
