using Jeu.Match.Agents.Etat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// Une répartition de mesures (compteurs (g), (h) et (i) de « sortir ou tenir ») : combien de mesures tombent entre deux
/// bornes, leur moyenne et la plus grande. Des relevés, jamais des cibles.
/// </summary>
public sealed class Repartition
{
    /// <summary>Les bornes hautes des classes, croissantes (borne comprise) ; une dernière classe prend tout le reste.</summary>
    public IReadOnlyList<double> Bornes { get; }
    public long[] Comptes { get; }
    public long Nombre { get; private set; }
    public double Somme { get; private set; }
    public double Plus { get; private set; } = double.NegativeInfinity;

    public Repartition(params double[] bornes)
    {
        Bornes = bornes;
        Comptes = new long[bornes.Length + 1];
    }

    public void Ajouter(double x)
    {
        int i = 0;
        while (i < Bornes.Count && x > Bornes[i]) i++;
        Comptes[i]++;
        Nombre++;
        Somme += x;
        if (x > Plus) Plus = x;
    }

    public double Moyenne => Nombre == 0 ? 0.0 : Somme / Nombre;
}

/// <summary>
/// Les compteurs hors journal de « sortir ou tenir » (cycle 2.6, lot 2, R119 à R125 ; section 4 de la spécification,
/// compteurs (a) à (j)). Des signaux, jamais des cibles ; rien n'en est écrit dans le journal, l'empreinte d'un match ne
/// dépend pas d'eux. Comme (a), (b), (c), (f) et (h) de R115, les relevés qui ne lisent que ce que le moteur fait déjà
/// ((b), (d), (e), (g), (h), (i)) sont comptés que le lot soit allumé ou non, pour comparer avant et après (section 6, « les
/// signaux à regarder ») ; (a), (c), (f) et (j) ne peuvent valoir que 0 sans leur règle. Index 0 pour A, 1 pour B.
/// </summary>
public sealed class CompteursDeSortirOuTenir
{
    /// <summary>(a) Désignations où un défenseur de la ligne a été écarté faute de couverture (R119) ; dont celles qui n'ont retenu personne.</summary>
    public long EcartesFauteDeCouverture { get; internal set; }
    public long EcartesFauteDeCouvertureSansPersonne { get; internal set; }

    /// <summary>(b) Pas hors zone avec un porteur face à l'équipe ; parmi eux, ceux sans défenseur désigné (le coût de R119 et R123).</summary>
    public long PasHorsZoneAvecUnPorteur { get; internal set; }
    public long PasSansDesigne { get; internal set; }

    /// <summary>(c) Pas où le sortant cadre en angle : sur la passe la plus dangereuse (X*), ou tourné vers l'intérieur (R120).</summary>
    public long PasSurUnePasse { get; internal set; }
    public long PasTourneVersLInterieur { get; internal set; }

    /// <summary>(d) Changements de couvreur pour un même sortant (même porteur), d'un pas au suivant.</summary>
    public long ChangementsDeCouvreur { get; internal set; }

    /// <summary>(e) Pas où deux membres de la ligne marquent le même adversaire (hors zone, ballon en jeu) : 0 avec R122.</summary>
    public long PasAvecUnDoublon { get; internal set; }

    /// <summary>(f) Désignations où un défenseur de la ligne a été écarté par la profondeur (R123).</summary>
    public long EcartesParLaProfondeur { get; internal set; }

    /// <summary>
    /// (g) Profondeur de chaque sortie d'un membre de la ligne : u du point de rencontre moins u_L, mesurée à la désignation
    /// (précision P12), à chaque nouveau sortant (ou nouveau porteur), hors zone. Mètres.
    /// </summary>
    public Repartition Profondeurs { get; } = new(0.0, 2.0, 3.0, 5.0, 7.5, 10.0);

    /// <summary>(h) Vitesse du sortant (photo) au premier pas où il est à 4 m ou moins du porteur, une fois par sortie, hors zone. m/s.</summary>
    public Repartition VitessesALApproche { get; } = new(2.0, 3.0, 4.0, 5.0, 6.0);

    /// <summary>La distance au porteur de la mesure (h) : une constante de MESURE (spécification, compteur (h)), pas un réglage.</summary>
    public const double DistanceDeLaMesureH = 4.0;

    /// <summary>(i) À chaque pas de sortie d'un membre de la ligne (hors zone), le plus grand intervalle en largeur entre deux voisins de la ligne, sortant exclu, positions réelles. Mètres.</summary>
    public Repartition Intervalles { get; } = new(10.0, 15.0, 20.0, 25.0);

    /// <summary>(j) Joueurs-pas d'un membre de la ligne (hors zone) en motif « resserrement », puis « couverture », par poste.</summary>
    public long ResserrementCentraux { get; internal set; }
    public long ResserrementLateraux { get; internal set; }
    public long CouvertureCentraux { get; internal set; }
    public long CouvertureLateraux { get; internal set; }

    /// <summary>Les règles allumées pendant ce match (pour l'affichage) : R119, R120, R121, R122, R123, R124, R125.</summary>
    public bool[] Regles { get; } = new bool[7];

    public bool UneRegleAllumee => Regles.Any(r => r);

    // Pour (d) et (h) seulement, jamais lus par une décision.
    internal readonly long[] PasDuCouvreur = { long.MinValue, long.MinValue };
    internal readonly (int? Sortant, int? Porteur, int? Couvreur)[] CouvreurDAvant = new (int?, int?, int?)[2];
    internal readonly (int? Sortant, int? Porteur, bool Mesure)[] Approche = new (int?, int?, bool)[2];
}

/// <summary>
/// SORTIR OU TENIR (cycle 2.6, lot 2 : spécification specs/moteur-de-match/03-cycle-2-6-lot-2-declenchement-de-la-pression.md,
/// R119 à R125, avec les précisions P1 à P14 de la relecture technique du 2026-12-16). Retour de Raphaël sur le lot 1 : les
/// centraux sortent trop tôt et trop fort, laissent de l'espace derrière eux, les latéraux participent peu ; la défense ne doit
/// pas toujours chercher à reprendre le ballon (recherche/tactique/09, principes collectifs 1 et 2, individuels 1 et 2).
/// Comportement réel (fiche 08, A1 à A4, A8 à A10, A15 ; fiches 02, 04, 05) : un central ne sort que si le porteur vient à lui
/// et qu'un partenaire couvre derrière ; celui qui sort arrive en ralentissant, côté intérieur ; la ligne se resserre derrière
/// lui. Fiabilité moyenne à forte pour le sens, AUCUNE mesure : les sept valeurs sont sans source.
///
/// Toutes les règles jouent HORS de la zone de danger (R97 : distance du ballon au but &gt; axe.distance_danger, précision P9),
/// pour l'équipe sans ballon. Notations : repère de l'équipe qui défend, u vers son but (G = (0 ; 0)), v en largeur.
/// - R123 (profondeur) et R119 (couverture) : à chaque désignation de R115, un membre de la ligne de rang 1 ou 2 est écarté si
///   son point de rencontre M_J (mesure de R115 sur le point de cadrage) est à plus de « sortie.profondeur_ligne » × (1 + s(
///   effort_pressing) × « defense.part_sortie ») devant u_L (le u du meneur après R23 et R24, précision P3), ou si aucun autre
///   membre de la ligne qui décide n'atteint (u_L ; v de C(M_J)) en une durée de course au plus t_J = k_J × 0,1 s (P4). R123
///   d'abord. Le filtre joue dans le choix ET dans le test « un autre de rang 1 » du cas (e) relu (P1) ; le rang du désigné en
///   place n'y est pas filtré : un sortant n'est pas rappelé entre deux désignations, mais à la suivante il n'est plus candidat.
///   R115 éteinte (tests seulement) : la mesure au départ arrêté est faite pour ces deux filtres seulement (P2).
/// - R120 (angle) : X*, la menace du lot 1 au plus grand gain dont la passe fait au plus « sortie.angle_max » avec la direction
///   du but et dont le point visé est à plus de dc du porteur : le point de cadrage K_a est à dc du porteur sur la ligne de
///   passe vers X*. Sans X*, porteur sur un côté (|v| &gt; « sortie.demi_largeur_axe ») : K tourné de « sortie.angle_interieur »
///   vers l'axe autour du porteur. Sinon K. X* et le sens de rotation se lisent sur la photo (P5, P6) ; K_a(t) se calcule sur le
///   porteur prolongé. K_a remplace K dans la cible « cadrer » (R76), le point de R102, la mesure de R115, M_J de R119 et R123.
/// - R121 (couvreur) : C = C(S_D), S_D la cible du désigné ; parmi les candidats couvreurs (les autres membres de la ligne si le
///   désigné en est un, mesurés sur (u de leur place après R77 ; v de C) ; sinon les joueurs hors de la ligne, sur C), le
///   premier arrivé (durée de course départ arrêté ; à égalité le plus petit numéro) y va en entier. Remplace R79 hors zone,
///   sauf pendant un duel (R112, précision P10).
/// - R122 (partage) : les membres de la ligne autres que le désigné et le couvreur se partagent les adversaires de champ à
///   « marquage.rayon » de leur place : le plus dangereux d'abord (V(D_X)), au premier arrivé à son point de marquage. Un
///   joueur, un adversaire. Remplace R78 pour eux.
/// - R124 (approche) : l'allure du sortant qui cadre ou presse vaut borner(d / « approche.distance » + w_P / m,
///   « approche.allure_min », 1), au lieu de 1. R8 garde son freinage. R115 mesure toujours à allure 1 (point 15).
/// - R125 (resserrement) : quand le désigné est membre de la ligne, les autres membres (sauf le couvreur) sont ramenés, côté par
///   côté depuis v_C, à « ligne.intervalle_max » au plus de leur voisin, en v seulement ; motif « resserrement ».
///
/// AUCUN rôle « le plus proche » n'est posé d'avance : chaque choix se fait au temps de course, puis au numéro. LE HASARD :
/// aucun tirage. LA MÉMOIRE : aucune (seuls les compteurs hors journal se souviennent du pas d'avant).
///
/// Quel réglage tactique change quel comportement (tests/Match.Agents.Decision/TestsDeSortirOuTenir.cs) :
/// - curseur « effort_pressing » (rôle défense) : pour un membre de la ligne, jusqu'où il monte (R123 : 2,5 m au cran 1, 5 m
///   au cran 3, 7,5 m au cran 5 ; S76 « effort-5 »), en plus du rayon de sortie et de la note « presser » de R75 et R76 ;
/// - curseur « serrage_marquage » (rôle défense) : pour la ligne, la part du chemin vers l'adversaire pris par R122 (S74).
///
/// POUR L'ALLUMER (éteint par défaut dans le jeu, point G de la spécification) : un interrupteur par règle, réglés par le
/// moteur (MoteurAgents), par l'option « --avec-sortir-ou-tenir » de « ./simu match » (les sept), ou par la clé
/// « regles_allumees » d'une situation (« sortie_couverte », « angle_de_sortie », « couvreur_au_point »,
/// « partage_de_la_ligne », « profondeur_de_sortie », « approche_freinee », « resserrement_de_la_ligne »). Tout éteint : aucune
/// de ces règles ne se calcule, les empreintes sont celles d'avant.
/// </summary>
public sealed partial class DecisionDesJoueurs
{
    public const string MotifResserrement = "resserrement";

    /// <summary>R119, sortir ou tenir. Éteinte par défaut : tout défenseur de la ligne peut sortir sans couverture.</summary>
    public bool AvecSortieCouverte { get; init; }

    /// <summary>R120, l'angle de sortie. Éteinte par défaut : K, tout droit vers le centre du but, partout.</summary>
    public bool AvecAngleDeSortie { get; init; }

    /// <summary>R121, le couvreur au point. Éteinte par défaut : R79, le plus proche de la place quittée, la moitié du chemin.</summary>
    public bool AvecCouvreurAuPoint { get; init; }

    /// <summary>R122, la ligne se partage les attaquants. Éteinte par défaut : R78 pour la ligne.</summary>
    public bool AvecPartageDeLaLigne { get; init; }

    /// <summary>R123, la profondeur de sortie. Éteinte par défaut : un défenseur de la ligne sort jusqu'à son rayon de sortie.</summary>
    public bool AvecProfondeurDeSortie { get; init; }

    /// <summary>R124, l'approche freinée. Éteinte par défaut : le sortant court à l'allure 1 jusqu'au freinage de R8.</summary>
    public bool AvecApprocheFreinee { get; init; }

    /// <summary>R125, le resserrement de la ligne. Éteinte par défaut : les membres de la ligne autres que le couvreur gardent leur cible.</summary>
    public bool AvecResserrementDeLaLigne { get; init; }

    /// <summary>Les compteurs du lot depuis la construction de cette Décision (un match, une situation).</summary>
    public CompteursDeSortirOuTenir CompteursDeSortirOuTenir { get; } = new();

    private readonly ReglagesDeLaSortie _sortie;

    // ------------------------------------------------------------------ mesures gardées le temps d'une photo

    // R119 et R123 : l'écart d'un candidat (« \0 » : retenu ; 'p' : profondeur ; 'c' : couverture), et u_L par équipe.
    private SortedDictionary<(string Equipe, int Numero), char> _ecartsDeLaSortie = new();
    private readonly double?[] _uDeLaLigneDeLaPhoto = new double?[2];
    // R161, 1 : u_M, la hauteur tenue par le meneur avant R151, pour R123.
    private readonly double?[] _uTenueDeLaPhoto = new double?[2];
    private readonly bool[] _uDeLaLigneLu = new bool[2];
    // R120 : le cas de la photo, par équipe.
    private readonly AngleDeSortie?[] _angleDeLaPhoto = new AngleDeSortie?[2];
    private readonly bool[] _angleLu = new bool[2];

    /// <summary>Remet à zéro les mesures du lot quand la photo change (appelée par OublierSiNouvellePhoto).</summary>
    private void OublierLaSortie()
    {
        _ecartsDeLaSortie.Clear();
        _uDeLaLigneLu[0] = _uDeLaLigneLu[1] = false;
        _angleLu[0] = _angleLu[1] = false;
    }

    // ------------------------------------------------------------------ u_L

    /// <summary>
    /// u_L (précision P3) : le u visé du meneur de la ligne de l'équipe, après R21 (postes compris), R23 et R24, avant R77 ;
    /// hors zone, c'est le u de toute la ligne (R77). Le même calcul que les cibles du pas. Rien sans meneur.
    /// </summary>
    private double? UDeLaLigne(PhotoDeLInstant photo, string equipe)
    {
        OublierSiNouvellePhoto(photo);
        int r = Rang(equipe);
        if (_uDeLaLigneLu[r]) return _uDeLaLigneDeLaPhoto[r];
        Equipe e = Trouver(equipe);
        double? ul = null;
        _uTenueDeLaPhoto[r] = null;
        if (EmplacementDuMeneur(photo, e) is int meneur)
        {
            int sens = photo.SensDe(equipe);
            (double bx, double by) = BallonLu(photo);
            // R150 (chantier 4, éteinte dans le jeu) : le même calcul que les cibles du pas lit B*.
            (double ubDuBloc, double vbDuBloc) = BallonQuiGlisse(photo, e, sens, U(sens, bx), V(sens, by), false, false);
            (double[] u, _) = PositionsDePhoto(photo, e, false, sens, ubDuBloc, vbDuBloc);
            Placement.DecalerLeBloc(u, e.LigneDefensive, e.Tactique, _r);
            Placement.Compacter(u, e.Tactique, _r);
            ul = u[meneur];
            _uTenueDeLaPhoto[r] = ul;
            // R151 (P2 de la relecture, proposition appliquée, à confirmer) : u_L de R119 et R123 est u_M'.
            if (DefenseCollective.LigneQuiRecule) ul = LigneQuiRecule(photo, e, sens, ul.Value, null);
        }
        _uDeLaLigneDeLaPhoto[r] = ul;
        _uDeLaLigneLu[r] = true;
        return ul;
    }

    /// <summary>
    /// u_L pour R123. R161, 1 (lot de corrections du diagnostic, éteinte dans le jeu) : la hauteur TENUE par le meneur
    /// (u_M, avant R151), pour que la sortie qui arrêterait le recul ne soit pas interdite par ce recul même. Éteinte :
    /// le même u_L que R119 (u_M' de R151).
    /// </summary>
    private double? UDeLaLignePourLaProfondeur(PhotoDeLInstant photo, string equipe)
    {
        double? ul = UDeLaLigne(photo, equipe);
        return SortieGardee ? _uTenueDeLaPhoto[Rang(equipe)] : ul;
    }

    private bool EstMembreDeLaLigne(JoueurVu j) => EstDeChamp(j) && Trouver(j.Equipe).LigneDefensive.Contains(j.Emplacement!.Value);

    // ------------------------------------------------------------------ R123 et R119 : le filtre des candidats

    /// <summary>R123 : la profondeur permise à J, « sortie.profondeur_ligne » × (1 + s(effort_pressing) × « defense.part_sortie »), comme le rayon de sortie.</summary>
    public double ProfondeurDeSortie(JoueurVu j) =>
        _sortie.ProfondeurLigne * (1.0 + TactiqueDeLEquipe.S(EffortPressing(j)) * _d.PartSortie);

    /// <summary>La mesure de R115 qui donne M_J et t_J pour R119 et R123 : celle en vigueur, sur le point de cadrage ; R115 éteinte, le départ arrêté (P2).</summary>
    private AccesAuPointDeCadrage? MesureDeLaSortie(PhotoDeLInstant photo, JoueurVu j, JoueurVu porteur) =>
        AccesAuPointEteint ? AccesDepartArrete(photo, j, porteur) : AccesMemorise(photo, j, porteur);

    /// <summary>
    /// R123 puis R119, à une désignation : '\0' si J est retenu, 'p' s'il est écarté par la profondeur, 'c' faute de
    /// couverture. Seuls les membres de la ligne, hors zone, règle allumée, sont testés. Gardé le temps de la photo.
    /// </summary>
    private char EcartDeLaSortie(PhotoDeLInstant photo, JoueurVu j, JoueurVu porteur)
    {
        if (!AvecProfondeurDeSortie && !AvecSortieCouverte) return '\0';
        if (!EstMembreDeLaLigne(j)) return '\0';
        int sens = photo.SensDe(j.Equipe);
        if (Zone(photo, sens).EnZone) return '\0';
        OublierSiNouvellePhoto(photo);
        if (_ecartsDeLaSortie.TryGetValue((j.Equipe, j.Numero), out char deja)) return deja;
        char ecart = '\0';
        if (UDeLaLigne(photo, j.Equipe) is double ul)
        {
            AccesAuPointDeCadrage? a = MesureDeLaSortie(photo, j, porteur);
            if (a is not AccesAuPointDeCadrage m)
                // Jamais au point (garde-fou de la mesure) : pas de point de rencontre, pas de sortie.
                ecart = AvecProfondeurDeSortie ? 'p' : 'c';
            else
            {
                double um = U(sens, m.X), vm = V(sens, m.Y);
                // R161, 1 : R123 mesure depuis la ligne tenue ; R119 garde u_M' (la couverture se prend où la ligne est vraiment).
                double ulDeR123 = SortieGardee ? UDeLaLignePourLaProfondeur(photo, j.Equipe) ?? ul : ul;
                if (AvecProfondeurDeSortie && um - ulDeR123 > ProfondeurDeSortie(j)) ecart = 'p';
                else if (AvecSortieCouverte && !CouvertALaSortie(photo, j, sens, ul, um, vm, m.Pas)) ecart = 'c';
            }
        }
        _ecartsDeLaSortie[(j.Equipe, j.Numero)] = ecart;
        return ecart;
    }

    /// <summary>
    /// R119 : un autre membre de la ligne qui décide (ni éliminé, ni envoyé au ballon, ni en anticipation) atteint-il la
    /// projection (u_L ; v de C(M_J)) en une durée de course départ arrêté au plus t_J = k_J × 0,1 s (P4) ?
    /// </summary>
    private bool CouvertALaSortie(PhotoDeLInstant photo, JoueurVu j, int sens, double ul, double um, double vm, long k)
    {
        (_, double cv) = PointDeCouverture(um, vm);
        double t = k / PasParSeconde;
        long pasJoue = photo.Pas + 1;
        foreach (JoueurVu q in photo.Joueurs)
        {
            if (q.Equipe != j.Equipe || q.Numero == j.Numero || !EstMembreDeLaLigne(q) || !PeutEtreDesigne(q, pasJoue)) continue;
            if (DureeDeCourseDe(q, Distance(U(sens, q.X), V(sens, q.Y), ul, cv)) <= t) return true;
        }
        return false;
    }

    /// <summary>C(M) = M + « axe.distance_couverture » × (G − M) / |G − M|, ou G si M en est plus près (R101 portée hors zone). Repère de l'équipe.</summary>
    private (double U, double V) PointDeCouverture(double mu, double mv)
    {
        double d = Distance(mu, mv, 0.0, 0.0);
        if (d <= _axe.DistanceCouverture) return (0.0, 0.0);
        return (mu - mu * _axe.DistanceCouverture / d, mv - mv * _axe.DistanceCouverture / d);
    }

    /// <summary>La durée de course départ arrêté de R115 (vitesse et accélération maximales de R7, sans réaction).</summary>
    private double DureeDeCourseDe(JoueurVu j, double metres) =>
        DureeDeCourse.DepartArrete(metres,
            CapaciteDeCourse.Maximale(_d.AccelerationPlancher, _d.AccelerationEtendue, j.Attribut("acceleration")),
            CapaciteDeCourse.Maximale(_d.VitessePlancher, _d.VitesseEtendue, j.Attribut("vitesse")));

    /// <summary>Le rang de R115 avec les filtres de R119 et R123 (P1) : 0 pour un membre de la ligne écarté.</summary>
    private int RangFiltre(PhotoDeLInstant photo, JoueurVu j, JoueurVu porteur)
    {
        int rang = RangDeR115(photo, j, porteur);
        return rang != 0 && EcartDeLaSortie(photo, j, porteur) != '\0' ? 0 : rang;
    }

    // Compteurs (a) et (f) : ce que le dernier choix de R115 a écarté.
    private bool _ecarteParLaProfondeur, _ecarteFauteDeCouverture;

    private void CompterLesEcarts(bool personne)
    {
        if (_ecarteFauteDeCouverture)
        {
            CompteursDeSortirOuTenir.EcartesFauteDeCouverture++;
            if (personne) CompteursDeSortirOuTenir.EcartesFauteDeCouvertureSansPersonne++;
        }
        if (_ecarteParLaProfondeur) CompteursDeSortirOuTenir.EcartesParLaProfondeur++;
        _ecarteFauteDeCouverture = _ecarteParLaProfondeur = false;
    }

    /// <summary>
    /// Compteur (g), à une désignation annoncée : un membre de la ligne retenu hors zone, nouveau sortant (ou nouveau porteur) :
    /// la profondeur u(M_J) − u_L, mesurée à la désignation (P12). Ne change aucun choix.
    /// </summary>
    private void MesurerLaProfondeur(PhotoDeLInstant photo, string equipe, JoueurVu porteur, DesignationVue? faite, DesignationVue? avant)
    {
        if (faite?.NumeroDuDefenseur is not int n) return;
        if (avant != null && avant.NumeroDuDefenseur == n && avant.NumeroDuPorteurVu == faite.NumeroDuPorteurVu) return;
        if (Chercher(photo, equipe, n) is not JoueurVu j || !EstMembreDeLaLigne(j)) return;
        int sens = photo.SensDe(equipe);
        if (Zone(photo, sens).EnZone) return;
        if (UDeLaLignePourLaProfondeur(photo, equipe) is not double ul || MesureDeLaSortie(photo, j, porteur) is not AccesAuPointDeCadrage m) return;
        CompteursDeSortirOuTenir.Profondeurs.Ajouter(U(sens, m.X) - ul);
    }

    // ------------------------------------------------------------------ R120 : l'angle de sortie

    /// <summary>
    /// Le cas de R120 pour une équipe, lu sur la photo (P5) : sur une passe (le point visé D de X*, repère de l'équipe), ou une
    /// rotation (+1 ou −1, le sens qui rapproche v de 0, P6). Rien : K (règle éteinte, zone de danger, pas de porteur face à
    /// l'équipe, porteur dans l'axe sans passe, ou angles nuls).
    /// </summary>
    private readonly record struct AngleDeSortie(int? Menace, double Du, double Dv, int Rotation);

    private AngleDeSortie? AngleDuPas(PhotoDeLInstant photo, string equipe)
    {
        if (!AvecAngleDeSortie) return null;
        // Duel prévu « comme le moteur » (reprise du 2026-12-21) : sur un état projeté, le même calcul, sans la mémoire de
        // la photo du pas (elle n'est ni lue ni vidée : rien de ce que le moteur garde pour ce pas n'est touché).
        if (_enPrevisionDuDuel) return AngleSurLaPhoto(photo, equipe);
        OublierSiNouvellePhoto(photo);
        int r = Rang(equipe);
        if (_angleLu[r]) return _angleDeLaPhoto[r];
        _angleLu[r] = true;
        return _angleDeLaPhoto[r] = AngleSurLaPhoto(photo, equipe);
    }

    /// <summary>Le cas de R120 pour une équipe, calculé sur cette photo, sans mémoire (voir <see cref="AngleDuPas"/>, qui le garde pour la photo du pas).</summary>
    private AngleDeSortie? AngleSurLaPhoto(PhotoDeLInstant photo, string equipe)
    {
        int sens = photo.SensDe(equipe);
        if (Zone(photo, sens).EnZone) return null;
        // R126 (chantier 1, lecture 6) : pendant le vol d'une passe attendue, R120 lit R* comme porteur et W comme ballon, et
        // R n'est pas une menace. Sinon, le porteur et le ballon de la photo, comme avant.
        JoueurVu? porteur = PorteurPourLaDefense(photo);
        (double X, double Y, int Exclu)? attendu = null;
        if (porteur == null && PasseAttenduePour(photo, equipe) is PasseAttendue passe)
        {
            porteur = passe.Attendu;
            attendu = (passe.Wx, passe.Wy, passe.Receveur.Numero);
        }
        if (porteur == null || porteur.Equipe == equipe) return null;
        double pu = U(sens, porteur.X), pv = V(sens, porteur.Y), dc = _d.DistanceCadrage;
        if (_sortie.AngleMax > 0.0)
        {
            // θ ≤ angle_max, écrit cos θ ≥ cos(angle_max) : θ et l'angle sont entre 0 et 180 degrés (cosinus décroissant).
            double cosMax = Maths.Cosinus(_sortie.AngleMax * Maths.Pi / 180.0);
            double gu = -pu, gv = -pv, ng = Distance(gu, gv, 0.0, 0.0);
            foreach (Menace m in LesMenaces(photo, Trouver(equipe), sens, attendu))
            {
                double du = m.Du - pu, dv = m.Dv - pv, nd = Distance(du, dv, 0.0, 0.0);
                if (!(nd > dc) || ng == 0.0) continue;
                if ((du * gu + dv * gv) / (nd * ng) >= cosMax)
                    return new AngleDeSortie(m.X.Numero, m.Du, m.Dv, 0);
            }
        }
        if (Maths.Absolu(pv) <= _sortie.DemiLargeurAxe || !(_sortie.AngleInterieur > 0.0)) return null;
        double a = _sortie.AngleInterieur * Maths.Pi / 180.0;
        int sensDeRotation = Maths.Absolu(PointTourne(pu, pv, a).V) < Maths.Absolu(PointTourne(pu, pv, -a).V) ? 1 : -1;
        return new AngleDeSortie(null, 0.0, 0.0, sensDeRotation);
    }

    /// <summary>P + dc × w tourné de « a » (radians), w = (G − P) / |G − P| ; G si P en est à dc ou moins. Repère de l'équipe.</summary>
    private (double U, double V) PointTourne(double pu, double pv, double a)
    {
        double dc = _d.DistanceCadrage, dg = Distance(pu, pv, 0.0, 0.0);
        if (dg <= dc) return (0.0, 0.0);
        double wu = -pu / dg, wv = -pv / dg, c = Maths.Cosinus(a), s = Maths.Sinus(a);
        return (pu + dc * (wu * c - wv * s), pv + dc * (wu * s + wv * c));
    }

    /// <summary>
    /// R120 : K_a pour le porteur en (px ; py) (repère du terrain, la photo ou le porteur prolongé), dans le cas « a » lu sur
    /// la photo. Sur une passe : à dc du porteur vers D (K si D en est à dc ou moins) ; une rotation : K tourné autour du porteur.
    /// </summary>
    private (double X, double Y) PointDeCadrageEnAngle(int sens, double px, double py, AngleDeSortie a)
    {
        double pu = U(sens, px), pv = V(sens, py), dc = _d.DistanceCadrage;
        double ku, kv;
        if (a.Menace != null)
        {
            double d = Distance(a.Du, a.Dv, pu, pv);
            if (d > dc) { ku = pu + dc * (a.Du - pu) / d; kv = pv + dc * (a.Dv - pv) / d; }
            else
            {
                double dg = Distance(pu, pv, 0.0, 0.0);
                if (dg <= dc) { ku = 0.0; kv = 0.0; }
                else { ku = pu - pu * dc / dg; kv = pv - pv * dc / dg; }
            }
        }
        else (ku, kv) = PointTourne(pu, pv, a.Rotation * _sortie.AngleInterieur * Maths.Pi / 180.0);
        return (X(sens, ku), Y(sens, kv));
    }

    /// <summary>
    /// Le point de cadrage d'un défenseur de « equipe » pour le porteur en (px ; py) : K_a si R120 joue à ce pas, sinon K
    /// (PointDeCadrage, inchangé au bit près).
    /// </summary>
    private (double X, double Y) PointDeCadrageDuPas(PhotoDeLInstant photo, string equipe, double px, double py, double butX) =>
        AngleDuPas(photo, equipe) is AngleDeSortie a ? PointDeCadrageEnAngle(photo.SensDe(equipe), px, py, a) : PointDeCadrage(px, py, butX);

    // ------------------------------------------------------------------ R124 : l'approche freinée

    /// <summary>
    /// R124 : l'allure du sortant qui cadre ou presse, hors zone : borner(d / « approche.distance » + w_P / m,
    /// « approche.allure_min », 1), d sa distance à sa cible, w_P la vitesse du porteur dans la photo, m sa vitesse maximale (R7).
    /// « approche.distance » à 0 : 1, comme sans la règle.
    /// </summary>
    public double AllureDApproche(JoueurVu j, JoueurVu porteur, double cx, double cy)
    {
        if (!(_sortie.ApprocheDistance > 0.0)) return 1.0;
        double m = CapaciteDeCourse.Maximale(_d.VitessePlancher, _d.VitesseEtendue, j.Attribut("vitesse"));
        // R130 (chantier 1, éteinte par défaut) : seule compte la composante de la vitesse du porteur qui l'éloigne du sortant.
        double w = AvecFuiteSeule ? VitesseDeFuite(j, porteur) : Maths.Racine(porteur.Vx * porteur.Vx + porteur.Vy * porteur.Vy);
        return Maths.Borner(Distance(j.X, j.Y, cx, cy) / _sortie.ApprocheDistance + w / m, _sortie.AllureMin, 1.0);
    }

    // ------------------------------------------------------------------ R121 : le couvreur au point

    /// <summary>
    /// R121, hors zone, ballon en jeu, sans duel (P10) : si un désigné D est parmi les cibles en cours, C = C(S_D) avec S_D sa
    /// cible du pas (celle que CiblerLesDefenseursDesignes posera) ; le premier arrivé parmi ses candidats couvreurs va à son
    /// point en entier, motif « couverture ». Rend son rang dans « enCours » (ou −1) ; « vC » : le v de C (point d'appui de
    /// R125, même sans couvreur, P11), rien sans désigné.
    /// </summary>
    private int CouvrirAuPoint(List<CibleEnCours> enCours, PhotoDeLInstant photo, Equipe e, int sens, long pasJoue, out double? vC)
    {
        vC = null;
        int designe = RangDuCouvert(enCours, null);
        if (designe < 0 || CibleDuDesignePourR118(photo, e.Nom) is not (_, double sx, double sy)) return -1;
        (double cu, double cv) = PointDeCouverture(U(sens, sx), V(sens, sy));
        vC = cv;
        bool ligne = enCours[designe].MembreDeLaLigne;
        int retenu = -1;
        double plusTot = double.PositiveInfinity, ru = 0.0, rv = 0.0;
        // « enCours » suit l'ordre de la photo, numéros croissants : « < » garde le plus petit numéro à égalité.
        for (int n = 0; n < enCours.Count; n++)
        {
            CibleEnCours c = enCours[n];
            if (n == designe || c.MembreDeLaLigne != ligne || !PeutEtreDesigne(c.Joueur, pasJoue)) continue;
            // Un membre de la ligne reste dans la ligne : il est mesuré sur sa projection (u de sa place après R77 ; v de C).
            double pu = ligne ? c.U0 : cu;
            double duree = DureeDeCourseDe(c.Joueur, Distance(U(sens, c.Joueur.X), V(sens, c.Joueur.Y), pu, cv));
            if (duree < plusTot) { plusTot = duree; retenu = n; ru = pu; rv = cv; }
        }
        if (retenu < 0) return -1;
        CibleEnCours p = enCours[retenu];
        // Retouche du CTO (relecture du lot 2, point 8) : le couvreur porte le motif « couverture » même s'il est déjà au point.
        enCours[retenu] = p with { U = ru, V = rv, Motif = MotifCouverture };
        return retenu;
    }

    // ------------------------------------------------------------------ R122 : la ligne se partage les attaquants

    /// <summary>
    /// R122, hors zone, ballon en jeu : les membres de la ligne qui décident, sauf le désigné et le couvreur, repartent de leur
    /// place T (après R77) ; les adversaires de champ (sauf le porteur, hors-jeu compris) à « marquage.rayon » de la place d'au
    /// moins l'un d'eux sont pris, du plus grand V(D_X) au plus petit (puis numéro), par le premier arrivé à son point de
    /// marquage (u de T ; v de M_X), parmi ceux qui ont X à portée et sont encore libres. Cible : celle de R78 pour X, en v.
    /// Rend, pour le compteur (e), qui a pris qui (rang dans « enCours » → numéro de l'adversaire).
    /// </summary>
    private SortedDictionary<int, int> PartagerLaLigne(List<CibleEnCours> enCours, PhotoDeLInstant photo, Equipe e, int sens, int couvreur, long pasJoue)
    {
        var prises = new SortedDictionary<int, int>();
        var libres = new List<int>(enCours.Count);
        for (int n = 0; n < enCours.Count; n++)
        {
            CibleEnCours c = enCours[n];
            if (!c.MembreDeLaLigne || n == couvreur || EstLeDefenseurDesigne(c.Joueur) || !PeutEtreDesigne(c.Joueur, pasJoue)) continue;
            enCours[n] = c with { U = c.U0, V = c.V0, Motif = c.Motif0 };
            libres.Add(n);
        }
        if (libres.Count == 0) return prises;

        // Les adversaires à prendre, rangés par V(D_X) décroissant puis par numéro (la photo suit les numéros croissants).
        int sensP = -sens;
        double bP = U(sensP, photo.Ballon.X), bvP = V(sensP, photo.Ballon.Y);
        var adversaires = new List<(JoueurVu X, double U, double V, double Valeur)>();
        foreach (JoueurVu x in photo.Joueurs)
        {
            if (x.Equipe == e.Nom || x.EstGardien || photo.EstPorteur(x)) continue;
            double xu = U(sens, x.X), xv = V(sens, x.Y);
            bool aPortee = false;
            foreach (int n in libres)
                if (Distance(enCours[n].U0, enCours[n].V0, xu, xv) <= _d.MarquageRayon) { aPortee = true; break; }
            if (!aPortee) continue;
            (double du, double dv) = PointDeLaPasse(bP, bvP, sensP, x, U(sensP, x.X), V(sensP, x.Y));
            double valeur = ValeurDuLieu(du, dv);
            int rang = adversaires.Count;
            while (rang > 0 && adversaires[rang - 1].Valeur < valeur) rang--;
            adversaires.Insert(rang, (x, xu, xv, valeur));
        }
        foreach ((JoueurVu x, double xu, double xv, _) in adversaires)
        {
            // M_X : le point de R78, à « marquage.distance » de X vers le centre du but (ce centre si X en est plus près).
            (_, double mv) = PointDeMarquage(xu, xv);
            int retenu = -1;
            double plusTot = double.PositiveInfinity;
            foreach (int n in libres)
            {
                CibleEnCours c = enCours[n];
                if (Distance(c.U0, c.V0, xu, xv) > _d.MarquageRayon) continue;
                double duree = DureeDeCourseDe(c.Joueur, Distance(U(sens, c.Joueur.X), V(sens, c.Joueur.Y), c.U0, mv));
                if (duree < plusTot) { plusTot = duree; retenu = n; }
            }
            if (retenu < 0) continue;
            CibleEnCours p = enCours[retenu];
            double k = _d.MarquagePartBase * (1.0 + TactiqueDeLEquipe.S(e.Tactique.Curseur(p.Joueur.Emplacement!.Value, TactiqueDeLEquipe.RoleDefense, CurseurSerrageMarquage)));
            double nv = p.V0 + k * (mv - p.V0);
            if (nv != p.V0) enCours[retenu] = p with { V = nv, Motif = MotifMarquage };
            prises[retenu] = x.Numero;
            libres.Remove(retenu);
        }
        return prises;
    }

    // ------------------------------------------------------------------ R125 : la ligne se resserre

    /// <summary>
    /// R125, hors zone, ballon en jeu, quand le désigné est membre de la ligne : les autres membres qui décident (sauf le
    /// couvreur) sont rangés de chaque côté du point d'appui v_C (« vC » de R121 ; R121 éteinte ou sans jouer, le v de la place
    /// quittée T0), du plus proche au plus loin ; chacun est ramené à « ligne.intervalle_max » au plus du précédent (corrigé),
    /// en v seulement, motif « resserrement ». Jamais écarté du point d'appui.
    /// </summary>
    private void ResserrerLaLigne(List<CibleEnCours> enCours, PhotoDeLInstant photo, Equipe e, int sens, int couvreur, double? vC, long pasJoue)
    {
        int designe = RangDuCouvert(enCours, null);
        if (designe < 0 || !enCours[designe].MembreDeLaLigne) return;
        double appui = vC ?? enCours[designe].V0;
        double vp = appui;
        if (_designationsDuPas[Rang(e.Nom)] is DesignationVue d && PorteurDeLaDesignation(photo, e.Nom, d, out _) is JoueurVu porteur)
            vp = V(sens, porteur.Y);
        var haut = new List<int>();
        var bas = new List<int>();
        for (int n = 0; n < enCours.Count; n++)
        {
            CibleEnCours c = enCours[n];
            if (n == designe || n == couvreur || !c.MembreDeLaLigne || !PeutEtreDesigne(c.Joueur, pasJoue)) continue;
            // À v_T = v_C exactement : le côté du porteur ; porteur au point d'appui aussi : le côté v > v_C.
            if (c.V > appui || (c.V == appui && vp >= appui)) haut.Add(n);
            else bas.Add(n);
        }
        foreach ((List<int> cote, double signe) in new[] { (haut, 1.0), (bas, -1.0) })
        {
            // Du plus proche au plus loin ; à égalité, le plus petit numéro (« enCours » suit les numéros croissants : tri stable).
            List<int> ordre = cote.OrderBy(n => Maths.Absolu(enCours[n].V - appui)).ToList();
            double precedent = appui;
            foreach (int n in ordre)
            {
                CibleEnCours c = enCours[n];
                if (Maths.Absolu(c.V - precedent) > _sortie.IntervalleMax)
                    enCours[n] = c = c with { V = precedent + signe * _sortie.IntervalleMax, Motif = MotifResserrement };
                precedent = c.V;
            }
        }
    }

    // ------------------------------------------------------------------ l'ensemble, dans l'ordre de la section 2

    /// <summary>
    /// Hors zone, ballon en jeu, équipe sans ballon, hors mise en place : le couvreur (R121, ou R79), puis R122, puis R125, dans
    /// l'ordre de la section 2 de la spécification. Rend le rang du couvreur dans « enCours » (ou −1), que le lot 1 exclut de ses
    /// joueurs (frottement relevé par la relecture). Tout éteint : exactement Couvrir (R79), rien d'autre ne se calcule.
    /// </summary>
    private int CouvrirPartagerResserrer(List<CibleEnCours> enCours, PhotoDeLInstant photo, Equipe e, int sens, long pasJoue, EnvoyeVu? duel)
    {
        int couvreur;
        double? vC = null;
        // P10 : pendant un duel (R112), R79 suit le joueur envoyé au ballon ; R121 ne joue pas.
        if (AvecCouvreurAuPoint && duel == null) couvreur = CouvrirAuPoint(enCours, photo, e, sens, pasJoue, out vC);
        else couvreur = Couvrir(enCours, pasJoue, duel);
        SortedDictionary<int, int>? prises = AvecPartageDeLaLigne ? PartagerLaLigne(enCours, photo, e, sens, couvreur, pasJoue) : null;
        if (AvecResserrementDeLaLigne) ResserrerLaLigne(enCours, photo, e, sens, couvreur, vC, pasJoue);
        // Compteurs (d) et (e), hors journal : le couvreur et les doublons de marquage de la ligne (lus, jamais relus par une décision).
        int r = Rang(e.Nom);
        _couvreursDuPas[r] = couvreur >= 0 ? enCours[couvreur].Joueur.Numero : null;
        _doublonsDuPas[r] = DoublonDansLaLigne(enCours, photo, e, sens, prises);
        return couvreur;
    }

    // Pour les compteurs (d) et (e) : le couvreur et le doublon du dernier calcul des cibles, par équipe.
    private readonly int?[] _couvreursDuPas = new int?[2];
    private readonly bool?[] _doublonsDuPas = new bool?[2];

    /// <summary>
    /// Compteur (e) : deux membres de la ligne qui décident, en motif « marquage », prennent-ils le même adversaire ?
    /// L'adversaire d'un membre : celui de R122 s'il l'a pris, sinon celui de R78 (le plus proche de sa place T, à
    /// « marquage.rayon » ou moins).
    /// </summary>
    private bool DoublonDansLaLigne(List<CibleEnCours> enCours, PhotoDeLInstant photo, Equipe e, int sens, SortedDictionary<int, int>? prises)
    {
        var vus = new SortedSet<int>();
        for (int n = 0; n < enCours.Count; n++)
        {
            CibleEnCours c = enCours[n];
            // Ceux qui décident seulement : un joueur éliminé ou envoyé au ballon garde sa cible de R78, que la Physique remplace.
            if (!c.MembreDeLaLigne || c.Motif != MotifMarquage || !PeutEtreDesigne(c.Joueur, photo.Pas + 1)) continue;
            int? x = null;
            if (prises != null && prises.TryGetValue(n, out int pris)) x = pris;
            else
            {
                double plusPetite = double.PositiveInfinity;
                foreach (JoueurVu a in photo.Joueurs)
                {
                    if (a.Equipe == e.Nom || a.EstGardien || photo.EstPorteur(a)) continue;
                    double d = Distance(c.U0, c.V0, U(sens, a.X), V(sens, a.Y));
                    if (d < plusPetite) { plusPetite = d; x = a.Numero; }
                }
                if (plusPetite > _d.MarquageRayon) x = null;
            }
            if (x is int numero && !vus.Add(numero)) return true;
        }
        return false;
    }

    // ------------------------------------------------------------------ les compteurs du pas

    /// <summary>
    /// Les compteurs (b), (c), (d), (e), (h), (i) et (j), une fois par pas, sur la photo, la désignation et les cibles finales
    /// du pas. Rien ici ne change une décision.
    /// </summary>
    private void CompterLaSortie(PhotoDeLInstant photo)
    {
        CompteursDeSortirOuTenir c = CompteursDeSortirOuTenir;
        c.Regles[0] = AvecSortieCouverte; c.Regles[1] = AvecAngleDeSortie; c.Regles[2] = AvecCouvreurAuPoint; c.Regles[3] = AvecPartageDeLaLigne;
        c.Regles[4] = AvecProfondeurDeSortie; c.Regles[5] = AvecApprocheFreinee; c.Regles[6] = AvecResserrementDeLaLigne;
        JoueurVu? porteur = PorteurPourLaDefense(photo);
        bool enJeu = photo.Ballon.Etat != BallonSurLeTerrain.Mort && photo.Ballon.Etat != BallonSurLeTerrain.Absent;
        foreach (string equipe in new[] { "A", "B" })
        {
            int r = Rang(equipe);
            int sens = photo.SensDe(equipe);
            bool horsZone = !Zone(photo, sens).EnZone;
            int? couvreur = _couvreursDuPas[r];
            bool? doublon = _doublonsDuPas[r];
            _couvreursDuPas[r] = null;
            _doublonsDuPas[r] = null;
            if (doublon == true && horsZone && enJeu) c.PasAvecUnDoublon++;
            if (porteur == null || porteur.Equipe == equipe || !horsZone)
            {
                c.Approche[r] = (null, null, false);
                c.CouvreurDAvant[r] = (null, null, null);
                continue;
            }
            c.PasHorsZoneAvecUnPorteur++;
            if (_designationsDuPas[r] is not DesignationVue d || d.NumeroDuDefenseur is not int n || Chercher(photo, equipe, n) is not JoueurVu sortant)
            {
                c.PasSansDesigne++;
                c.Approche[r] = (null, null, false);
                c.CouvreurDAvant[r] = (null, null, null);
                continue;
            }
            int i = IndexDe(photo, equipe, n);
            Cible? cible = i >= 0 && i < _cibles.Length ? _cibles[i] : null;
            // (c) : le sortant cadre en angle à ce pas.
            if (cible is Cible cc && cc.Motif == DesignationDuDefenseur.Cadrage && AngleDuPas(photo, equipe) is AngleDeSortie a)
            {
                if (a.Menace != null) c.PasSurUnePasse++;
                else c.PasTourneVersLInterieur++;
            }
            // (d) : un autre couvreur pour le même sortant et le même porteur qu'au pas d'avant.
            (int? s0, int? p0, int? q0) = c.CouvreurDAvant[r];
            if (c.PasDuCouvreur[r] == photo.Pas - 1 && s0 == n && p0 == porteur.Numero && q0 != null && couvreur != null && q0 != couvreur) c.ChangementsDeCouvreur++;
            c.CouvreurDAvant[r] = (n, porteur.Numero, couvreur);
            c.PasDuCouvreur[r] = photo.Pas;
            // (h) : la vitesse du sortant au premier pas où il est à 4 m ou moins du porteur, une fois par sortie.
            (int? s1, int? p1, bool mesure) = c.Approche[r];
            if (s1 != n || p1 != porteur.Numero) mesure = false;
            if (!mesure && Distance(sortant.X, sortant.Y, porteur.X, porteur.Y) <= CompteursDeSortirOuTenir.DistanceDeLaMesureH)
            {
                c.VitessesALApproche.Ajouter(Maths.Racine(sortant.Vx * sortant.Vx + sortant.Vy * sortant.Vy));
                mesure = true;
            }
            c.Approche[r] = (n, porteur.Numero, mesure);
            // (i) et (j) : la ligne pendant la sortie d'un de ses membres.
            Equipe e = Trouver(equipe);
            if (!EstMembreDeLaLigne(sortant)) continue;
            var vs = new List<double>();
            foreach (JoueurVu q in photo.Joueurs)
                if (q.Equipe == equipe && q.Numero != n && EstMembreDeLaLigne(q)) vs.Add(V(sens, q.Y));
            vs.Sort();
            if (vs.Count >= 2)
            {
                double plus = 0.0;
                for (int k = 1; k < vs.Count; k++) if (vs[k] - vs[k - 1] > plus) plus = vs[k] - vs[k - 1];
                c.Intervalles.Ajouter(plus);
            }
        }
        // (j) : par poste, les membres de la ligne hors zone en « resserrement » ou en « couverture ».
        for (int i = 0; i < photo.Joueurs.Count && i < _cibles.Length; i++)
        {
            JoueurVu j = photo.Joueurs[i];
            if (_cibles[i] is not Cible x || (x.Motif != MotifResserrement && x.Motif != MotifCouverture)) continue;
            if (!EstMembreDeLaLigne(j) || Zone(photo, photo.SensDe(j.Equipe)).EnZone) continue;
            bool lateral = EstLateral(photo, j);
            if (x.Motif == MotifResserrement) { if (lateral) c.ResserrementLateraux++; else c.ResserrementCentraux++; }
            else { if (lateral) c.CouvertureLateraux++; else c.CouvertureCentraux++; }
        }
    }

    /// <summary>
    /// Compteur (j) : un latéral est, dans une ligne d'au moins quatre membres présents, l'un des deux plus excentrés par le v de
    /// leur emplacement sur la photo de référence de R22 (hauteur 2, couloir 3) ; les autres sont des centraux.
    /// </summary>
    private bool EstLateral(PhotoDeLInstant photo, JoueurVu j)
    {
        Equipe e = Trouver(j.Equipe);
        var membres = new List<(double V, int Numero)>();
        foreach (JoueurVu q in photo.Joueurs)
            if (q.Equipe == j.Equipe && EstMembreDeLaLigne(q)) membres.Add((e.Tactique.Photo(false, 2, 3, q.Emplacement!.Value).V, q.Numero));
        if (membres.Count < 4) return false;
        membres.Sort();
        return membres[0].Numero == j.Numero || membres[^1].Numero == j.Numero;
    }
}
