using Jeu.Match.Agents.Etat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// Compteur (j) de R115, retouche du tour 2 : le détail d'un aller-retour A → B → A (la place rendue à A par B, même
/// porteur). Hors du journal : rien ici ne change une empreinte. « Pas » : le pas joué du retour vers A. « PasGardes » :
/// les pas pendant lesquels B a gardé la place. Causes : « e » (cas (e) relu), « d » (période), « c » (le désigné ne pouvait
/// plus l'être). « OptionDeB » et « MotifDeB » : l'option de sa désignation, et le motif de sa cible au dernier pas où il
/// était désigné. « EcartB » et « EcartA » : au retour, course jusqu'au point moins rayon de sortie (B mesuré comme la règle
/// le mesure, sur sa cible avec la retouche ; A sur K) ; infini si la copie n'arrive jamais. « Classe » : le test du porteur
/// figé, compteur (i) : « porteur », « cible » ou « course ».
/// </summary>
public sealed record AllerRetourDetaille(string Equipe, long Pas, int Porteur, int A, int B, long PasGardes, char CauseVersB, char CauseVersA,
    string? OptionDeB, string? MotifDeB, double EcartB, double EcartA, string Classe);

/// <summary>
/// Les compteurs hors journal de R115 (2026-12-15), comptés pendant le jeu : des signaux à lire, jamais des cibles. Rien
/// n'en est écrit dans le journal : l'empreinte d'un match ne dépend pas d'eux. Index 0 pour l'équipe A, 1 pour B ; le
/// match est la somme des deux. Les compteurs (a), (b), (c), (f) et (h) sont comptés que R115 soit allumée ou non (pour
/// comparer avant et après) ; (d), (e), (g), (i) et (j) n'existent qu'avec elle.
/// </summary>
public sealed class CompteursDeLaDesignation
{
    /// <summary>
    /// Compteur (c) : la distance au ballon en deçà de laquelle (borne comprise) un autre défenseur non dépassé est compté.
    /// Une constante de MESURE, celle de la seconde mesure du CEO (spécification, R115, « Le constat » et compteur (c)) :
    /// elle ne change aucun comportement et ne vit donc pas dans le fichier de réglages.
    /// </summary>
    public const double DistanceDeLaMesureDuCeo = 15.0;

    /// <summary>(a) Les pas où l'équipe a un défenseur désigné, après la désignation du pas.</summary>
    public long[] PasAvecUnDesigne { get; } = new long[2];

    /// <summary>(a) Parmi eux, les pas où sa cible du pas porte le motif « cadrage ».</summary>
    public long[] PasEnCadrage { get; } = new long[2];

    /// <summary>(b) Cadreurs dépassés : parmi (a) en « cadrage », son u réel dépasse uP + « compensation.marge » (définition de R106, photo du pas).</summary>
    public long[] CadreursDepasses { get; } = new long[2];

    /// <summary>(c) Parmi (b), un autre défenseur de champ de son équipe, non dépassé, est à 15 m ou moins du ballon.</summary>
    public long[] CadreursDepassesAvecUnAutreProche { get; } = new long[2];

    /// <summary>(d) R115 : les désignations faites au rang 2 (personne au rang 1 : le porteur à portée, faute de mieux).</summary>
    public long[] DesignationsAuRang2 { get; } = new long[2];

    /// <summary>(e) R115 : les désignations faites par le cas (e) relu.</summary>
    public long[] RelaisDuCasE { get; } = new long[2];

    /// <summary>(f) Les allers-retours : une désignation rend la place, avec le même porteur, au joueur qui l'avait juste avant le désigné précédent (A → B → A).</summary>
    public long[] AllersRetours { get; } = new long[2];

    /// <summary>
    /// (g) Test de sens 23 : les pas où le désigné, après la désignation du pas, n'est pas de rang 1 alors qu'un autre candidat
    /// de son équipe l'est. Doit valoir 0. Avec la retouche, son rang se lit sur sa cible, et les pas de (g bis) n'y sont pas.
    /// </summary>
    public long[] PasIllogiques { get; } = new long[2];

    /// <summary>
    /// (g bis) Retouche du tour 2, cas limite « un désigné choisi au rang 1 sur K reçoit de R76 une option dont la cible est
    /// hors de son rayon (rare) » : les pas où le désigné, au pas même de sa désignation, n'est pas de rang 1 sur la cible de
    /// cette option alors qu'un autre l'est. Un signal, sans valeur attendue ; ces pas ne comptent pas dans (g).
    /// </summary>
    public long[] PasHorsDuRangALaDesignation { get; } = new long[2];

    /// <summary>(h) Les changements de désigné pour un même porteur (d'un joueur à un autre), faits par le cas (e) relu.</summary>
    public long[] ChangementsParLeCasE { get; } = new long[2];

    /// <summary>(h) Les mêmes, faits par une désignation de période (cas (d)).</summary>
    public long[] ChangementsParLaPeriode { get; } = new long[2];

    /// <summary>(h) Les mêmes, faits parce que le désigné ne pouvait plus l'être (cas (c)).</summary>
    public long[] ChangementsParLeCasC { get; } = new long[2];

    /// <summary>(h) Les mêmes, faits pendant le vol d'une passe parce que le désigné n'était plus retenu et qu'un autre l'était (R126, chantier 1 ; 0 sans R126).</summary>
    public long[] ChangementsEnVol { get; } = new long[2];

    /// <summary>(i) Allers-retours où B redevient de rang 1 avec la vitesse du porteur figée à sa désignation : un vrai changement du porteur.</summary>
    public long[] AllersRetoursPorteur { get; } = new long[2];

    /// <summary>(i) Allers-retours où B reste hors du rang 1, avec une option autre que « cadrage ».</summary>
    public long[] AllersRetoursCible { get; } = new long[2];

    /// <summary>(i) Allers-retours où B reste hors du rang 1 en « cadrage » : le seuil frôlé (défaut 2).</summary>
    public long[] AllersRetoursCourse { get; } = new long[2];

    /// <summary>(j) Le détail de chaque aller-retour, dans l'ordre du match.</summary>
    public List<AllerRetourDetaille> Details { get; } = new();

    /// <summary>Vrai si R115 était allumée : (d), (e), (g), (i) et (j) ont alors un sens.</summary>
    public bool AccesAuPointDeCadrage { get; internal set; }

    /// <summary>Vrai si la retouche du tour 2 (va-et-vient) était allumée, avec R115.</summary>
    public bool RetoucheDuVaEtVient { get; internal set; }

    /// <summary>Vrai si R126 (désigné dès la frappe, chantier 1) était allumée : les changements « en vol » ont alors un sens.</summary>
    public bool PressionSurLaPasse { get; internal set; }

    // Pour (f), (h), (i) et (j) seulement, jamais lus par une décision : par équipe, le porteur suivi, le désigné en place
    // et celui d'avant lui ; le pas et la cause de la désignation du désigné en place, et la vitesse du porteur à ce pas ;
    // le motif de la cible du désigné au dernier pas compté.
    internal readonly int?[] PorteurSuivi = new int?[2], DesigneSuivi = new int?[2], DesigneDAvant = new int?[2];
    internal readonly long[] PasDuDesigneSuivi = new long[2];
    internal readonly char[] CauseDuDesigneSuivi = new char[2];
    internal readonly (double Vx, double Vy)[] VitesseDuPorteurALaDesignation = new (double, double)[2];
    internal readonly string?[] DernierMotifDuDesigne = new string?[2];

    public static long Match(long[] parEquipe) => parEquipe[0] + parEquipe[1];

    /// <summary>(h) Tous les changements de désigné d'une équipe (ou du match, avec Match), toutes causes.</summary>
    public long Changements(int equipe) => ChangementsParLeCasE[equipe] + ChangementsParLaPeriode[equipe] + ChangementsParLeCasC[equipe] + ChangementsEnVol[equipe];
}

/// <summary>
/// QUI SORT SUR LE PORTEUR, R115 (spécification, section J, « Qui sort sur le porteur », 2026-12-15, design-tactique,
/// décision de Raphaël : défaut de logique à corriger). Sort sur le porteur celui qui arrive le premier entre lui et le but.
///
/// Quand R115 est allumée, elle remplace trois éléments de R106 : le rang « préférer un joueur non dépassé », son cas (e)
/// et l'écartement du couvreur (tour 5). Le reste est gardé : les candidats et leurs exclusions (R75), les cas (a) à (d),
/// les options et cibles de R76 et R98, le couvreur de R79 et R101, R102, R103 et R107.
/// - LE POINT À TENIR : P la position du porteur dans la photo, V sa vitesse dans la photo ; P(t) = P + V × t, borné aux
///   lignes du terrain coordonnée par coordonnée (cas limite 3) ; K(t) le point de cadrage de R76 calculé sur P(t) (à
///   « defense.distance_cadrage » de P(t) vers le centre du but du défenseur, ce centre si P(t) en est plus près). Pour le
///   choix seulement, aussi en zone de danger.
/// - LES RANGS : rang 1, la course d_J jusqu'au point de rencontre au plus le rayon de sortie de J (formule de R75) ; rang
///   2, pas de rang 1 mais le porteur dans son rayon de sortie (le test de R75 d'avant, borne comprise).
/// - LE CAS (e) RELU : à un pas où un désigné D est en place pour le même porteur, une désignation est faite si D n'est
///   pas de rang 1 et qu'au moins un autre candidat l'est. Ordre (a), (b), (c), (e), (d) ; une désignation par équipe et
///   par pas ; le couvreur n'est plus écarté au cas (d).
///
/// LA RETOUCHE DU TOUR 2 (2026-12-15, design-tactique ; « Retouche du tour 2 » sous R115), allumée sauf interrupteur de
/// test, corrige le va-et-vient de la désignation sans aucune valeur nouvelle :
/// (1) LE TEMPS D'ACCÈS COMPTE L'ÉLAN : t_J est le premier k × 0,1 s où une COPIE de J (position ET vitesse), courant
///     vers le point fixe M_k = K(k × 0,1 s) selon R8 avec freinage (CopieQuiSePose), y est posée au pas k au plus tard ;
///     d_J est la longueur de son trajet, demi-tour compris ; rang 1 : d_J ≤ rayon × (1 + 10⁻⁹), la marge de calcul de
///     R8 (d_J est une somme). Pas de marge d'hystérésis (point 116).
/// (2) LE RANG DU DÉSIGNÉ EN PLACE se lit sur la cible qu'il suit (R76, R98, R102), calculée sur P(t) (et sur le partenaire
///     X prolongé de même, pour une coupe), au lieu de K(t).
/// (3) À UNE PÉRIODE, LE DÉSIGNÉ GARDE LA SORTIE tant qu'il n'est pas battu : il reste s'il est de rang 1, ou de rang 2
///     sans personne d'autre au rang 1 ; sinon le choix se fait comme à une première désignation.
/// (4) AU RANG 2, LE PLUS PROCHE DU PORTEUR : le plus petit temps d'accès au porteur de R75 (R57, réaction comprise),
///     puis le désigné en place, puis le plus petit numéro. Le k ne sert plus au rang 2.
/// Au cas (e) relu, le choix se fait parmi les AUTRES joueurs de rang 1 (le désigné n'en est pas) : plus petit k, puis
/// plus courte course, puis plus petit numéro (lecture du programme calculs/designation_cadrage.py, partie 4).
/// Aucune règle prédéfinie « le plus proche » au rang 1 : le premier arrivé au point côté but (principe de Raphaël du 15).
/// Aucune mémoire (tout se lit sur la photo, y compris le désigné en place et son option), aucun tirage.
///
/// POUR L'ÉTEINDRE (tests et variantes seulement) : <see cref="SansAccesAuPointDeCadrage"/> éteint toute R115, retouche
/// comprise (R75 et R106 d'avant). La retouche du tour 2 (va-et-vient) est ÉTEINTE PAR DÉFAUT (décision de Raphaël du
/// 2026-12-15 : elle aggrave les allers-retours) : sans <see cref="AvecRetoucheDuVaEtVient"/>, R115 joue telle que codée
/// le 15 (départ arrêté, rang du désigné sur K, choix de période et rang 2 au plus petit k). SansTacleNiDribble n'éteint
/// ni l'une ni l'autre (demande du CTO : un interrupteur par règle).
/// </summary>
public sealed partial class DecisionDesJoueurs
{
    /// <summary>
    /// Tests seulement (R115, 2026-12-15, non-régression) : vrai, R115 ne joue pas : c'est la désignation de R75 et R106
    /// d'avant, à l'empreinte près. Hors du fichier de réglages : la règle n'a pas de valeur qui l'éteigne. Le jeu ne le
    /// change jamais ; seul le moteur le règle (MoteurAgents.SansAccesAuPointDeCadrage, ou la clé « regles_eteintes »
    /// d'une situation : « acces_au_point_de_cadrage »).
    /// </summary>
    public bool SansAccesAuPointDeCadrage { get; init; }

    /// <summary>
    /// R115, retouche du tour 2 (2026-12-15), éteinte par défaut (décision de Raphaël du 15 : elle fait monter les
    /// allers-retours et les cadreurs dépassés au lieu de les faire baisser) : vrai, la retouche joue (copie lancée, rang
    /// du désigné sur sa propre cible, garde de la place, rang 2 au temps) ; faux, R115 joue telle que codée le 15. Sans
    /// effet si R115 est éteinte. Hors du fichier de réglages. Seul le moteur le règle (MoteurAgents.AvecRetoucheDuVaEtVient,
    /// l'option --avec-retouche-du-va-et-vient de « ./simu match », ou la clé « regles_allumees » d'une situation :
    /// « retouche_du_va_et_vient »).
    /// </summary>
    public bool AvecRetoucheDuVaEtVient { get; init; }

    /// <summary>Vrai si R115 ne joue pas (son interrupteur seul : SansTacleNiDribble ne l'éteint pas).</summary>
    private bool AccesAuPointEteint => SansAccesAuPointDeCadrage;

    /// <summary>Vrai si la retouche du tour 2 ne joue pas (R115 du 15).</summary>
    private bool RetoucheEteinte => !AvecRetoucheDuVaEtVient;

    /// <summary>Les compteurs de R115 depuis la construction de cette Décision (un match, une situation).</summary>
    public CompteursDeLaDesignation CompteursDeLaDesignation { get; } = new();

    /// <summary>R115, la mesure d'un candidat : k (t_J = k × 0,1 s), la course d_J jusqu'au point de rencontre M_J, et M_J (repère du terrain).</summary>
    public readonly record struct AccesAuPointDeCadrage(long Pas, double Course, double X, double Y);

    private const double MargeDeCalcul = CopieQuiSePose.MargeDeCalcul;

    private static readonly double PasParSeconde = Maths.Arrondir(1.0 / DureeDuPas);

    // ------------------------------------------------------------------ les mesures d'une photo, gardées le temps de la photo

    // Une même photo sert au cas (e), à la désignation et aux compteurs : chaque mesure n'est faite qu'une fois. La clé dit
    // ce qui est mesuré : le joueur, et la cible (Option nulle : K ; sinon l'option et le partenaire X de sa désignation).
    private PhotoDeLInstant? _photoDesAcces;
    private SortedDictionary<(string Equipe, int Numero, string? Option, int? X), AccesAuPointDeCadrage?> _acces = new();
    // R129 (lecture 5) : le raccourci du rang 1 dépend du seuil ; la clé dit donc aussi si la marge de maintien y est.
    private SortedDictionary<(string Equipe, int Numero, string? Option, int? X, bool AvecMarge), bool> _peutEtreDeRang1 = new();

    private void OublierSiNouvellePhoto(PhotoDeLInstant photo)
    {
        if (ReferenceEquals(photo, _photoDesAcces)) return;
        _acces.Clear();
        _peutEtreDeRang1.Clear();
        // Cycle 2.6, lot 2 : les mesures de R119, R120 et R123 sont gardées le temps de la même photo.
        OublierLaSortie();
        _photoDesAcces = photo;
    }

    /// <summary>
    /// R115 : la mesure de J sur la cible voulue, telle que la règle en vigueur la fait (lancée avec la retouche, départ
    /// arrêté sans elle), gardée pour la photo. « saDesignation » : rien pour K ; la désignation en place de J pour sa cible
    /// propre (retouche (2)).
    /// </summary>
    private AccesAuPointDeCadrage? AccesMemorise(PhotoDeLInstant photo, JoueurVu j, JoueurVu porteur, DesignationVue? saDesignation = null)
    {
        OublierSiNouvellePhoto(photo);
        var cle = Cle(photo, j, porteur, saDesignation);
        if (!_acces.TryGetValue(cle, out AccesAuPointDeCadrage? a))
        {
            a = RetoucheEteinte ? AccesDepartArrete(photo, j, porteur) : AccesLance(photo, j, porteur, cle.Option == null ? null : saDesignation);
            _acces[cle] = a;
        }
        return a;
    }

    /// <summary>La clé d'une mesure : sur K (Option nulle), ou sur la cible propre du désigné quand elle n'est pas K (retouche (2)).</summary>
    private (string Equipe, int Numero, string? Option, int? X) Cle(PhotoDeLInstant photo, JoueurVu j, JoueurVu porteur, DesignationVue? saDesignation)
    {
        if (RetoucheEteinte || saDesignation == null) return (j.Equipe, j.Numero, null, null);
        string option = OptionDuPas(photo, j, porteur, saDesignation);
        // Une cible de cadrage hors zone de danger EST K(t), au dernier chiffre (même formule que PointDeCadrage) : même mesure.
        if (option == DesignationDuDefenseur.Cadrage && !EnZoneAvecEffet(photo, j)) return (j.Equipe, j.Numero, null, null);
        return (j.Equipe, j.Numero, option, option == DesignationDuDefenseur.CoupeLigne ? saDesignation.NumeroDuPartenaireX : null);
    }

    /// <summary>
    /// L'option que suit le désigné à ce pas : celle de sa désignation, sauf qu'un « pressing » ni couvert ni dernier vise le
    /// point de cadrage (R102, comme CiblerLesDefenseursDesignes ; R102 ne joue pas avec SansTacleNiDribble).
    /// </summary>
    private string OptionDuPas(PhotoDeLInstant photo, JoueurVu d, JoueurVu porteur, DesignationVue saDesignation)
    {
        string option = saDesignation.Option ?? DesignationDuDefenseur.Cadrage;
        // R127.4 : Σ5 lève R102 pour ce pas (même test que CiblerLesDefenseursDesignes).
        if (!SansTacleNiDribble && option == DesignationDuDefenseur.Pressing && !R102Levee(photo, porteur, saDesignation) && !CouvertOuDernier(photo, d, porteur))
            option = DesignationDuDefenseur.Cadrage;
        return option;
    }

    private bool EnZoneAvecEffet(PhotoDeLInstant photo, JoueurVu j)
    {
        ZoneDeDanger zone = Zone(photo, photo.SensDe(j.Equipe));
        return zone.EnZone && zone.H > 0.0;
    }

    // ------------------------------------------------------------------ la règle du 15 : départ arrêté

    /// <summary>
    /// R115, la mesure de la règle du 15 (départ arrêté) ou de la retouche (lancée), selon l'interrupteur : sur K, sans
    /// mémoire. Pour les tests et pour expliquer un choix.
    /// </summary>
    public AccesAuPointDeCadrage? AccesAuPoint(PhotoDeLInstant photo, JoueurVu j, JoueurVu porteur) =>
        RetoucheEteinte ? AccesDepartArrete(photo, j, porteur) : AccesLance(photo, j, porteur, null);

    /// <summary>R115, retouche (2) : la mesure lancée du désigné sur la cible de sa désignation (option, partenaire X), sans mémoire. Pour les tests.</summary>
    public AccesAuPointDeCadrage? AccesSurSaCible(PhotoDeLInstant photo, JoueurVu d, JoueurVu porteur, DesignationVue saDesignation) =>
        AccesLance(photo, d, porteur, saDesignation);

    /// <summary>
    /// R115 du 15, la mesure : le premier k tel que J puisse être en K(k × 0,1 s), départ arrêté (durée de course de R75,
    /// vitesse et accélération maximales de R7), ce point et la course en ligne droite jusqu'à lui ; rien si J ne peut pas
    /// courir. Une fois P(t) arrêté, K ne bouge plus et k se déduit directement de la durée de course (cas limites 1 et 3).
    /// </summary>
    private AccesAuPointDeCadrage? AccesDepartArrete(PhotoDeLInstant photo, JoueurVu j, JoueurVu porteur)
    {
        double vitesse = CapaciteDeCourse.Maximale(_d.VitessePlancher, _d.VitesseEtendue, j.Attribut("vitesse"));
        double acceleration = CapaciteDeCourse.Maximale(_d.AccelerationPlancher, _d.AccelerationEtendue, j.Attribut("acceleration"));
        double butX = -photo.SensDe(j.Equipe) * _longueur / 2.0;
        double demiL = _longueur / 2.0, demiW = _largeur / 2.0;
        for (long k = 0; ; k++)
        {
            // t = k × 0,1 s, écrit k / 10 pour que t soit le décimal exact (0,3 et non 0,30000000000000004).
            double t = k / PasParSeconde;
            double px = porteur.X + porteur.Vx * t, py = porteur.Y + porteur.Vy * t;
            bool arreteX = porteur.Vx == 0.0 || (porteur.Vx > 0.0 ? px >= demiL : px <= -demiL);
            bool arreteY = porteur.Vy == 0.0 || (porteur.Vy > 0.0 ? py >= demiW : py <= -demiW);
            // R120 (cycle 2.6, lot 2) : K_a(t) à la place de K(t) quand la règle joue à ce pas ; sinon K, au bit près.
            (double kx, double ky) = PointDeCadrageDuPas(photo, j.Equipe, Maths.Borner(px, -demiL, demiL), Maths.Borner(py, -demiW, demiW), butX);
            double course = Distance(j.X, j.Y, kx, ky);
            double duree = DureeDeCourse.DepartArrete(course, acceleration, vitesse);
            if (duree <= t) return new AccesAuPointDeCadrage(k, course, kx, ky);
            if (!(arreteX && arreteY)) continue;
            // P(t) ne bougera plus : le premier pas k' > k où la durée tient dans k' × 0,1 s, avec la même comparaison.
            if (double.IsInfinity(duree) || double.IsNaN(duree)) return null;
            // Un départ proche de la réponse (l'arrondi), corrigé ensuite par la comparaison même de la boucle.
            long kk = Maths.Arrondir(duree * PasParSeconde);
            if (kk < k + 1) kk = k + 1;
            while (kk - 1 > k && duree <= (kk - 1) / PasParSeconde) kk--;
            while (duree > kk / PasParSeconde) kk++;
            return new AccesAuPointDeCadrage(kk, course, kx, ky);
        }
    }

    /// <summary>R76 (cadrer) appliqué au point (px ; py) : à « distance_cadrage » de lui vers le centre du but (butX ; 0), ce centre s'il en est plus près.</summary>
    private (double X, double Y) PointDeCadrage(double px, double py, double butX)
    {
        double d = Distance(px, py, butX, 0.0);
        if (d <= _d.DistanceCadrage) return (butX, 0.0);
        return (px + (butX - px) * _d.DistanceCadrage / d, py + (0.0 - py) * _d.DistanceCadrage / d);
    }

    // ------------------------------------------------------------------ la retouche (1) et (2) : la copie lancée

    /// <summary>Un joueur prolongé selon sa vitesse de la photo, k pas plus tard, chaque coordonnée arrêtée à sa ligne (cas limite 3).</summary>
    private (double X, double Y) Prolonge(JoueurVu q, long k)
    {
        double t = k / PasParSeconde;
        return (Maths.Borner(q.X + q.Vx * t, -_longueur / 2.0, _longueur / 2.0), Maths.Borner(q.Y + q.Vy * t, -_largeur / 2.0, _largeur / 2.0));
    }

    /// <summary>
    /// Les points visés de la mesure lancée : M(k), et « fixe(k) » vrai si M ne bouge plus à partir de k (P(t), et X(t) pour
    /// une coupe, arrêtés). Sur K sans désignation ; sinon sur la cible de la désignation (retouche (2)) : celle de R76, R98 et
    /// R102, calculée sur P(t) et X(t), avec la zone et la couverture lues sur la photo.
    /// </summary>
    private (Func<long, (double X, double Y)> M, Func<long, bool> Fixe) PointsVises(PhotoDeLInstant photo, JoueurVu j, JoueurVu porteur, DesignationVue? saDesignation)
    {
        bool PorteurArrete(long k) => Prolonge(porteur, k) == Prolonge(porteur, k + 1);
        if (saDesignation == null)
        {
            double butX = -photo.SensDe(j.Equipe) * _longueur / 2.0;
            return (k => { (double px, double py) = Prolonge(porteur, k); return PointDeCadrageDuPas(photo, j.Equipe, px, py, butX); }, PorteurArrete);
        }
        string option = OptionDuPas(photo, j, porteur, saDesignation);
        ZoneDeDanger zone = Zone(photo, photo.SensDe(j.Equipe));
        JoueurVu? x = Chercher(photo, porteur.Equipe, saDesignation.NumeroDuPartenaireX);
        bool avecX = option == DesignationDuDefenseur.CoupeLigne && x != null;
        return (k =>
        {
            (double px, double py) = Prolonge(porteur, k);
            JoueurVu? xk = null;
            if (avecX)
            {
                (double qx, double qy) = Prolonge(x!, k);
                xk = x! with { X = qx, Y = qy };
            }
            (double cx, double cy, _) = CibleDuDesigne(photo, j, porteur with { X = px, Y = py }, option, avecX ? xk : x, zone);
            return (cx, cy);
        }, k => PorteurArrete(k) && (!avecX || Prolonge(x!, k) == Prolonge(x!, k + 1)));
    }

    private CopieQuiSePose.Limites LimitesDeLaCopie(JoueurVu j)
    {
        double vitesse = CapaciteDeCourse.Maximale(_d.VitessePlancher, _d.VitesseEtendue, j.Attribut("vitesse"));
        double acceleration = CapaciteDeCourse.Maximale(_d.AccelerationPlancher, _d.AccelerationEtendue, j.Attribut("acceleration"));
        return new CopieQuiSePose.Limites(vitesse, acceleration, _d.PartFreinage, _d.VitesseArretNet, _d.PartDemarrage, Maths.Racine(j.Vx * j.Vx + j.Vy * j.Vy));
    }

    /// <summary>
    /// R115, retouche (1) : t_J est le plus petit k × 0,1 s tel que la copie lancée de J vers le point fixe M_k y est posée au
    /// pas k au plus tard ; M_J = M_k ; d_J la longueur du trajet de la copie. Deux raccourcis exacts (spécification, « Calcul ») :
    /// un k est sauté si M_k est plus loin que ce que la copie peut couvrir en k pas ; dès que M ne bouge plus, une seule copie,
    /// et k = max(ce k, le pas de pose). Rien si elle n'est jamais posée (garde-fou de CopieQuiSePose).
    /// </summary>
    private AccesAuPointDeCadrage? AccesLance(PhotoDeLInstant photo, JoueurVu j, JoueurVu porteur, DesignationVue? saDesignation)
    {
        (Func<long, (double X, double Y)> m, Func<long, bool> fixe) = PointsVises(photo, j, porteur, saDesignation);
        CopieQuiSePose.Limites l = LimitesDeLaCopie(j);
        double demiL = _longueur / 2.0, demiW = _largeur / 2.0;
        for (long k = 0; k <= CopieQuiSePose.PasMax; k++)
        {
            (double mx, double my) = m(k);
            if (fixe(k))
            {
                (long Pas, double Longueur)? pose = CopieQuiSePose.PoseSur(l, j.X, j.Y, j.Vx, j.Vy, mx, my, demiL, demiW, CopieQuiSePose.PasMax);
                return pose is (long n, double longueur) ? new AccesAuPointDeCadrage(n > k ? n : k, longueur, mx, my) : null;
            }
            if (Distance(j.X, j.Y, mx, my) > l.Portee(k)) continue;
            if (CopieQuiSePose.PoseSur(l, j.X, j.Y, j.Vx, j.Vy, mx, my, demiL, demiW, k) is (_, double trajet))
                return new AccesAuPointDeCadrage(k, trajet, mx, my);
        }
        return null;
    }

    /// <summary>
    /// Un raccourci exact pour le rang 1 seulement : la course de la copie est au moins la distance en ligne droite de J au
    /// point où elle se pose, donc au moins la plus petite distance de J aux points M_k. Si celle-ci dépasse le rayon (avec la
    /// marge de calcul, et une seconde par prudence sur les arrondis), J ne peut pas être de rang 1 : inutile de jouer les
    /// copies. Sinon on mesure.
    /// </summary>
    private bool PeutEtreDeRang1(PhotoDeLInstant photo, JoueurVu j, JoueurVu porteur, DesignationVue? saDesignation, double rayon)
    {
        (Func<long, (double X, double Y)> m, Func<long, bool> fixe) = PointsVises(photo, j, porteur, saDesignation);
        double seuil = rayon * (1.0 + 2.0 * MargeDeCalcul);
        for (long k = 0; k <= CopieQuiSePose.PasMax; k++)
        {
            (double mx, double my) = m(k);
            if (Distance(j.X, j.Y, mx, my) <= seuil) return true;
            if (fixe(k)) return false;
        }
        return true;
    }

    // ------------------------------------------------------------------ les rangs

    /// <summary>
    /// Le rang de R115 de J : 1, 2, ou 0 (ni l'un ni l'autre). « saDesignation » : rien, J est mesuré sur K ; sa désignation
    /// en place, il est mesuré sur sa cible (retouche (2) ; sans la retouche, toujours sur K).
    /// </summary>
    private int RangDeR115(PhotoDeLInstant photo, JoueurVu j, JoueurVu porteur, DesignationVue? saDesignation = null, bool enPlace = false)
    {
        double rayon = RayonDeSortie(j);
        if (EstDeRang1(photo, j, porteur, saDesignation, rayon, enPlace)) return 1;
        return Distance(j.X, j.Y, porteur.X, porteur.Y) <= rayon ? 2 : 0;
    }

    /// <summary>
    /// Le rang 1 de J. « enPlace » (R129, chantier 1) : J est le désigné en place sur ce même porteur ; règle allumée, ses
    /// deux seuils du rang 1 se lisent avec « designation.marge_maintien » en plus de son rayon (lecture 5 : jamais le rang 2).
    /// </summary>
    private bool EstDeRang1(PhotoDeLInstant photo, JoueurVu j, JoueurVu porteur, DesignationVue? saDesignation, double rayon, bool enPlace = false)
    {
        bool avecMarge = enPlace && AvecMargeDeMaintien && _pressing.MargeMaintien > 0.0;
        if (avecMarge) rayon += _pressing.MargeMaintien;
        if (RetoucheEteinte) return AccesMemorise(photo, j, porteur) is AccesAuPointDeCadrage a && a.Course <= rayon;
        OublierSiNouvellePhoto(photo);
        (string Equipe, int Numero, string? Option, int? X) cle = Cle(photo, j, porteur, saDesignation);
        DesignationVue? cible = cle.Option == null ? null : saDesignation;
        var cleDuRaccourci = (cle.Equipe, cle.Numero, cle.Option, cle.X, avecMarge);
        if (!_peutEtreDeRang1.TryGetValue(cleDuRaccourci, out bool peut))
        {
            peut = PeutEtreDeRang1(photo, j, porteur, cible, rayon);
            _peutEtreDeRang1[cleDuRaccourci] = peut;
        }
        return peut && AccesMemorise(photo, j, porteur, cible) is AccesAuPointDeCadrage b && b.Course <= rayon * (1.0 + MargeDeCalcul);
    }

    // ------------------------------------------------------------------ le choix

    /// <summary>
    /// R115, le choix (et son rang, pour le compteur (d)) : parmi les joueurs de l'équipe qui peuvent être désignés (R75),
    /// sauf « exclu », tous mesurés sur K. Le rang 1 s'il n'est pas vide : le plus petit k, puis le désigné en place
    /// (« enPlace », lu dans la photo), puis la plus courte course, puis le plus petit numéro. Sinon le rang 2 : règle du 15,
    /// comme le rang 1 ; retouche (4), le plus petit temps d'accès au porteur de R75, puis le désigné en place, puis le plus
    /// petit numéro. Rien si les deux rangs sont vides.
    /// </summary>
    private (JoueurVu? Retenu, int Rang) ChoixDeR115(PhotoDeLInstant photo, string equipe, JoueurVu porteur, long pasJoue, int? enPlace, int? exclu = null,
        bool memePorteur = false)
    {
        JoueurVu? retenu = null;
        int rangRetenu = 0;
        long kRetenu = long.MaxValue;
        double courseRetenue = double.PositiveInfinity, tempsRetenu = double.PositiveInfinity;
        // La photo range les joueurs par numéro croissant : un ex aequo parfait garde le plus petit numéro.
        foreach (JoueurVu j in photo.Joueurs)
        {
            if (j.Equipe != equipe || j.Numero == exclu || !PeutEtreDesigne(j, pasJoue)) continue;
            // « memePorteur » (chantier 1) : « enPlace » est le désigné en place SUR CE PORTEUR (désignation de période ou
            // relais du cas (e)). R129 : son rang 1 se lit avec la marge de maintien. R128 : R119 ne lui est pas appliquée
            // (un sortant qui arrive n'est pas rappelé faute de couverture) ; R123 lui reste appliquée.
            bool designeEnPlace = memePorteur && j.Numero == enPlace;
            int rang = RangDeR115(photo, j, porteur, null, designeEnPlace);
            if (rang == 0) continue;
            // R123 puis R119 (cycle 2.6, lot 2, précision P1) : un membre de la ligne écarté n'est ni de rang 1 ni de rang 2.
            char ecart = EcartDeLaSortie(photo, j, porteur);
            if (designeEnPlace && AvecSortantEngage && ecart == 'c') ecart = '\0';
            if (ecart != '\0')
            {
                if (ecart == 'p') _ecarteParLaProfondeur = true;
                else _ecarteFauteDeCouverture = true;
                continue;
            }
            long k = long.MaxValue;
            double course = double.PositiveInfinity, temps = double.PositiveInfinity;
            if (rang == 1 || RetoucheEteinte)
            {
                AccesAuPointDeCadrage? a = AccesMemorise(photo, j, porteur);
                k = a?.Pas ?? long.MaxValue;
                course = a?.Course ?? double.PositiveInfinity;
            }
            else temps = TempsDAccesAuPorteur(j, porteur);
            bool auRang2ParLePorteur = rang == 2 && !RetoucheEteinte;
            bool mieux;
            if (retenu == null || rang < rangRetenu) mieux = true;
            else if (rang > rangRetenu) mieux = false;
            else if (auRang2ParLePorteur)
            {
                if (temps != tempsRetenu) mieux = temps < tempsRetenu;
                else mieux = (j.Numero == enPlace) && (retenu.Numero != enPlace);
            }
            else if (k != kRetenu) mieux = k < kRetenu;
            else if ((j.Numero == enPlace) != (retenu.Numero == enPlace)) mieux = j.Numero == enPlace;
            else mieux = course < courseRetenue;
            if (!mieux) continue;
            retenu = j;
            rangRetenu = rang;
            kRetenu = k;
            courseRetenue = course;
            tempsRetenu = temps;
        }
        // R160, 1 (lot de corrections du diagnostic, éteinte dans le jeu) : rangs 1 et 2 vides devant un porteur libre près
        // de la surface, le rang 3 : le premier non dépassé au point côté but, sans rayon ni filtre.
        if (retenu == null && ChoixDeRang3(photo, equipe, porteur, pasJoue, enPlace, exclu) is JoueurVu fermeur) return (fermeur, 3);
        return (retenu, rangRetenu);
    }

    /// <summary>R115 : une désignation entière (choix de R115, puis R98 ou R76 comme avant). Compte (d).</summary>
    private DesignationVue DesignationDeR115(PhotoDeLInstant photo, string equipe, JoueurVu porteur, long pasJoue, int? enPlace, int? exclu = null,
        bool memePorteur = false)
    {
        _ecarteParLaProfondeur = _ecarteFauteDeCouverture = false;
        (JoueurVu? retenu, int rang) = ChoixDeR115(photo, equipe, porteur, pasJoue, enPlace, exclu, memePorteur);
        CompterLeRang(equipe, rang);
        // Compteurs (a) et (f) du lot 2 (hors journal).
        CompterLesEcarts(retenu == null);
        // R160, 3 : au rang 3, l'option est « cadrage » ; aux rangs 1 et 2, R98 ou R76 comme avant.
        return OptionSelonLeRang(photo, porteur, pasJoue, retenu, rang);
    }

    /// <summary>
    /// R115, retouche (3), désignation de période avec un désigné D en place pour le même porteur : D reste désigné s'il est
    /// de rang 1 (lu sur sa cible), ou s'il est de rang 2 et que personne d'autre n'est de rang 1 ; sinon le choix se fait
    /// comme à une première désignation. Une désignation entière : le compte de la période repart, R76 refait l'option de D.
    /// </summary>
    private DesignationVue PeriodeDeR115(PhotoDeLInstant photo, string equipe, JoueurVu porteur, long pasJoue, DesignationVue avant)
    {
        if (avant.NumeroDuDefenseur is int n && Chercher(photo, equipe, n) is JoueurVu d)
        {
            // R129 (chantier 1) : le rang 1 du désigné en place se lit avec la marge de maintien.
            int rang = RangDeR115(photo, d, porteur, avant, enPlace: true);
            // R123 et R119 (lot 2) : à une désignation de période, un désigné écarté ne garde pas la sortie.
            // R128 (chantier 1) : seul l'écart « p » (R123, la profondeur) compte encore pour lui.
            if (rang != 0 && EcartDeLaSortie(photo, d, porteur) is char ecart && (AvecSortantEngage ? ecart == 'p' : ecart != '\0')) rang = 0;
            if (rang == 1 || (rang == 2 && !UnAutreAuRang1(photo, equipe, porteur, n, pasJoue)))
            {
                if (rang == 2) CompteursDeLaDesignation.DesignationsAuRang2[Rang(equipe)]++;
                return OptionDuDesigne(photo, porteur, pasJoue, d);
            }
        }
        return DesignationDeR115(photo, equipe, porteur, pasJoue, avant.NumeroDuDefenseur, memePorteur: true);
    }

    /// <summary>
    /// Compteur (e) du chantier 1, à une désignation de période : le désigné en place, encore de rang 1 ou 2, est-il écarté
    /// faute de couverture (R119), R128 éteinte ? Avec R128, toujours faux. Ne change aucun choix (mesures gardées pour la photo).
    /// </summary>
    private bool DesigneEnPlaceSansCouverture(PhotoDeLInstant photo, string equipe, JoueurVu porteur, DesignationVue avant) =>
        AvecSortieCouverte && !AvecSortantEngage
        && avant.NumeroDuDefenseur is int n && Chercher(photo, equipe, n) is JoueurVu d && PeutEtreDesigne(d, photo.Pas + 1)
        && RangDeR115(photo, d, porteur, RetoucheEteinte ? null : avant, enPlace: true) != 0 && EcartDeLaSortie(photo, d, porteur) == 'c';

    /// <summary>
    /// R115, cas (e) relu, sur la photo : la désignation en place « avant » a un défenseur désigné D (qui a passé le test de
    /// (c)), D n'est pas de rang 1 (sur sa cible avec la retouche, sur K sans elle), et un autre joueur de son équipe qui
    /// peut être désigné l'est (sur K). Sans mémoire.
    /// </summary>
    private bool CasERelu(PhotoDeLInstant photo, string equipe, JoueurVu porteur, DesignationVue avant, long pasJoue) =>
        avant.NumeroDuDefenseur is int n && Chercher(photo, equipe, n) is JoueurVu d
        && RangDeR115(photo, d, porteur, avant, enPlace: true) != 1
        && UnAutreAuRang1(photo, equipe, porteur, n, pasJoue);

    /// <summary>R115, le choix du cas (e) relu : avec la retouche, parmi les autres joueurs de rang 1 (le désigné en place n'en est pas) ; sans elle, comme le 15.</summary>
    private DesignationVue RelaisDeR115(PhotoDeLInstant photo, string equipe, JoueurVu porteur, long pasJoue, int enPlace) =>
        RetoucheEteinte
            ? DesignationDeR115(photo, equipe, porteur, pasJoue, enPlace, memePorteur: true)
            : DesignationDeR115(photo, equipe, porteur, pasJoue, enPlace, exclu: enPlace);

    private bool UnAutreAuRang1(PhotoDeLInstant photo, string equipe, JoueurVu porteur, int sauf, long pasJoue)
    {
        foreach (JoueurVu j in photo.Joueurs)
            // R123 et R119 (lot 2, précision P1) : un autre membre de la ligne écarté n'est pas « de rang 1 ».
            if (j.Equipe == equipe && j.Numero != sauf && PeutEtreDesigne(j, pasJoue) && RangFiltre(photo, j, porteur) == 1)
                return true;
        return false;
    }

    // ------------------------------------------------------------------ les compteurs, après la désignation et les cibles du pas

    /// <summary>
    /// (f), (h), (i) et (j) : suit, pour les seuls compteurs, les désignations annoncées d'une équipe ; « porteur » nul quand
    /// il n'y a plus de désignation. « cause » : 'a', 'b', 'c', 'e' ou 'd', le cas qui a fait la désignation. Rien de ce qui
    /// est noté ici n'est relu par une décision ; les mesures faites pour (i) et (j) ne changent aucun choix.
    /// </summary>
    private void SuivreLesAllersRetours(PhotoDeLInstant photo, string equipe, JoueurVu? porteur, DesignationVue? faite, DesignationVue? avant, char cause, long pasJoue)
    {
        CompteursDeLaDesignation c = CompteursDeLaDesignation;
        int r = Rang(equipe);
        int? nouveau = faite?.NumeroDuDefenseur;
        int? numeroDuPorteur = faite == null ? null : porteur?.Numero;
        void NoterLeNouveau()
        {
            c.PasDuDesigneSuivi[r] = pasJoue;
            c.CauseDuDesigneSuivi[r] = cause;
            c.VitesseDuPorteurALaDesignation[r] = porteur == null ? (0.0, 0.0) : (porteur.Vx, porteur.Vy);
        }
        if (numeroDuPorteur == null || c.PorteurSuivi[r] != numeroDuPorteur)
        {
            c.PorteurSuivi[r] = numeroDuPorteur;
            c.DesigneSuivi[r] = nouveau;
            c.DesigneDAvant[r] = null;
            NoterLeNouveau();
            return;
        }
        if (nouveau == c.DesigneSuivi[r]) return;
        if (nouveau != null && c.DesigneSuivi[r] is int b)
        {
            if (cause == 'e') c.ChangementsParLeCasE[r]++;
            else if (cause == 'd') c.ChangementsParLaPeriode[r]++;
            else if (cause == 't') c.ChangementsEnVol[r]++;
            else c.ChangementsParLeCasC[r]++;
            // Compteur (a) du lot de corrections du diagnostic (hors journal) : la cause de ce changement, nommée.
            NommerLaCauseDuChangement(photo, equipe, porteur, b, nouveau.Value, avant, cause, pasJoue);
            if (nouveau == c.DesigneDAvant[r])
            {
                c.AllersRetours[r]++;
                if (!AccesAuPointEteint && porteur != null) DetaillerLAllerRetour(photo, equipe, porteur, nouveau.Value, b, avant, cause, pasJoue);
            }
        }
        c.DesigneDAvant[r] = c.DesigneSuivi[r];
        c.DesigneSuivi[r] = nouveau;
        NoterLeNouveau();
    }

    /// <summary>
    /// (i) et (j), au pas du retour vers A : B est le désigné en place (« avant »). Le test du porteur figé : le rang 1 de B
    /// recalculé avec la vitesse du porteur relevée à la désignation de B, sur les positions et vitesses du moment, mesuré
    /// comme la règle en vigueur le mesure ; rangé « porteur », « cible » ou « course », sans aucun seuil.
    /// </summary>
    private void DetaillerLAllerRetour(PhotoDeLInstant photo, string equipe, JoueurVu porteur, int a, int b, DesignationVue? avant, char cause, long pasJoue)
    {
        CompteursDeLaDesignation c = CompteursDeLaDesignation;
        int r = Rang(equipe);
        JoueurVu? jb = Chercher(photo, equipe, b), ja = Chercher(photo, equipe, a);
        if (jb == null || ja == null) return;
        DesignationVue? desB = avant?.NumeroDuDefenseur == b ? avant : null;
        double rayonB = RayonDeSortie(jb), rayonA = RayonDeSortie(ja);
        AccesAuPointDeCadrage? mesureB = AccesMemorise(photo, jb, porteur, RetoucheEteinte ? null : desB);
        AccesAuPointDeCadrage? mesureA = AccesMemorise(photo, ja, porteur);
        (double vx, double vy) = c.VitesseDuPorteurALaDesignation[r];
        JoueurVu fige = porteur with { Vx = vx, Vy = vy };
        AccesAuPointDeCadrage? figee = RetoucheEteinte ? AccesDepartArrete(photo, jb, fige) : AccesLance(photo, jb, fige, desB);
        bool rang1Fige = figee is AccesAuPointDeCadrage f && f.Course <= (RetoucheEteinte ? rayonB : rayonB * (1.0 + MargeDeCalcul));
        string classe;
        if (rang1Fige) { classe = "porteur"; c.AllersRetoursPorteur[r]++; }
        else if ((desB?.Option ?? DesignationDuDefenseur.Cadrage) != DesignationDuDefenseur.Cadrage) { classe = "cible"; c.AllersRetoursCible[r]++; }
        else { classe = "course"; c.AllersRetoursCourse[r]++; }
        c.Details.Add(new AllerRetourDetaille(equipe, pasJoue, porteur.Numero, a, b, pasJoue - c.PasDuDesigneSuivi[r], c.CauseDuDesigneSuivi[r], cause,
            desB?.Option, c.DernierMotifDuDesigne[r],
            mesureB is AccesAuPointDeCadrage mb ? mb.Course - rayonB : double.PositiveInfinity,
            mesureA is AccesAuPointDeCadrage ma ? ma.Course - rayonA : double.PositiveInfinity, classe));
    }

    /// <summary>
    /// Compteurs (a), (b), (c) et (g), une fois par pas, sur la photo du pas, la désignation du pas et les cibles finales :
    /// « en cadrage » se lit sur le motif de la cible que la Décision donne au désigné à ce pas. (g) : le rang du désigné se
    /// lit sur la cible de la désignation du pas avec la retouche, sur K sans elle.
    /// </summary>
    private void CompterLaDesignation(PhotoDeLInstant photo)
    {
        CompteursDeLaDesignation c = CompteursDeLaDesignation;
        c.AccesAuPointDeCadrage = !SansAccesAuPointDeCadrage;
        c.RetoucheDuVaEtVient = !SansAccesAuPointDeCadrage && AvecRetoucheDuVaEtVient;
        c.PressionSurLaPasse = AvecPressionSurLaPasse;
        foreach (string equipe in new[] { "A", "B" })
        {
            int r = Rang(equipe);
            c.DernierMotifDuDesigne[r] = null;
            if (_designationsDuPas[r] is not DesignationVue d || d.NumeroDuDefenseur is not int n) continue;
            // R126.5 : pendant le vol, le porteur de la désignation est R*. Le test 23 ne se lit pas en vol : le cas (e) relu
            // n'y joue pas (R126 garde le désigné tant qu'aucun autre n'est RETENU, ce qui demande aussi d'être à temps).
            JoueurVu? porteur = PorteurDeLaDesignation(photo, equipe, d, out bool enVol);
            int i = IndexDe(photo, equipe, n);
            if (porteur == null || i < 0) continue;
            JoueurVu designe = photo.Joueurs[i];
            c.PasAvecUnDesigne[r]++;
            // R129 : le désigné du pas se lit avec la marge de maintien, comme le cas (e) relu le lit.
            // R161 allumée : le rang du désigné en place n'est plus lu (point 3) ; ce test de logique ne se lit plus.
            if (!SansAccesAuPointDeCadrage && !SortieGardee && !enVol && RangDeR115(photo, designe, porteur, d, enPlace: true) != 1
                && UnAutreAuRang1(photo, equipe, porteur, n, photo.Pas + 1))
            {
                // Avec la retouche, une désignation faite à ce pas peut donner une option (R76, R98) dont la cible est hors du
                // rayon : cas limite de la retouche, « rare », compté à part (le cas (e) peut jouer au pas suivant). Hors de ce
                // pas, le cas (e) relu l'aurait déjà corrigé : c'est le test de logique, qui doit valoir 0.
                if (d.Pas == photo.Pas + 1 && AvecRetoucheDuVaEtVient) c.PasHorsDuRangALaDesignation[r]++;
                else c.PasIllogiques[r]++;
            }
            if (i >= _cibles.Length || _cibles[i] is not Cible cible) continue;
            c.DernierMotifDuDesigne[r] = cible.Motif;
            // R152 (chantier 4) : « engagement » est le cadrage d'un défenseur couvert, à portée de tacle ; il compte ici comme un cadrage.
            if (cible.Motif != DesignationDuDefenseur.Cadrage && cible.Motif != MotifEngagement) continue;
            c.PasEnCadrage[r]++;
            if (!EstDepasse(photo, designe, porteur)) continue;
            c.CadreursDepasses[r]++;
            foreach (JoueurVu j in photo.Joueurs)
                if (j.Equipe == equipe && j.Numero != n && !j.EstGardien && !EstDepasse(photo, j, porteur)
                    && Distance(j.X, j.Y, photo.Ballon.X, photo.Ballon.Y) <= CompteursDeLaDesignation.DistanceDeLaMesureDuCeo)
                {
                    c.CadreursDepassesAvecUnAutreProche[r]++;
                    break;
                }
        }
    }

    private static int IndexDe(PhotoDeLInstant photo, string equipe, int numero)
    {
        for (int i = 0; i < photo.Joueurs.Count; i++)
            if (photo.Joueurs[i].Equipe == equipe && photo.Joueurs[i].Numero == numero) return i;
        return -1;
    }
}
