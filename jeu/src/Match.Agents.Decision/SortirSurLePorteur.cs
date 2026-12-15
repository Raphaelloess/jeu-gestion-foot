using Jeu.Match.Agents.Etat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// Les compteurs hors journal de R115 (2026-12-15), comptés pendant le jeu : des signaux à lire, jamais des cibles. Rien
/// n'en est écrit dans le journal : l'empreinte d'un match ne dépend pas d'eux. Index 0 pour l'équipe A, 1 pour B ; le
/// match est la somme des deux. Les compteurs (a), (b), (c) et (f) sont comptés que R115 soit allumée ou non (pour
/// comparer avant et après) ; (d), (e) et (g) n'existent qu'avec elle.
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

    /// <summary>(g) Test de sens 23 : les pas où le désigné, après la désignation du pas, n'est pas de rang 1 alors qu'un autre candidat de son équipe l'est. Doit valoir 0.</summary>
    public long[] PasIllogiques { get; } = new long[2];

    /// <summary>Vrai si R115 était allumée : (d), (e) et (g) ont alors un sens.</summary>
    public bool AccesAuPointDeCadrage { get; internal set; }

    // Pour (f) seulement, jamais lu par une décision : par équipe, le porteur suivi, le désigné en place et celui d'avant lui.
    internal readonly int?[] PorteurSuivi = new int?[2], DesigneSuivi = new int?[2], DesigneDAvant = new int?[2];

    public static long Match(long[] parEquipe) => parEquipe[0] + parEquipe[1];
}

/// <summary>
/// QUI SORT SUR LE PORTEUR, R115 (spécification, section J, « Qui sort sur le porteur », 2026-12-15, design-tactique,
/// décision de Raphaël : défaut de logique à corriger). Sort sur le porteur celui qui arrive le premier entre lui et le but.
///
/// Quand R115 est allumée, elle remplace trois éléments de R106 : le rang « préférer un joueur non dépassé », son cas (e)
/// et l'écartement du couvreur (tour 5). Le reste est gardé : les candidats et leurs exclusions (R75), les cas (a) à (d),
/// les options et cibles de R76 et R98, le couvreur de R79 et R101, R102, R103 et R107.
/// - LE POINT À TENIR : P la position du porteur dans la photo, V sa vitesse dans la photo ; P(t) = P + V × t, borné aux
///   lignes du terrain coordonnée par coordonnée (lecture du programme calculs/designation_cadrage.py, « borner_terrain ») ;
///   K(t) le point de cadrage de R76 calculé sur P(t) (à « defense.distance_cadrage » de P(t) vers le centre du but du
///   défenseur, ce centre si P(t) en est plus près). Pour le choix seulement, aussi en zone de danger.
/// - LA MESURE : t_J le plus petit t = k × 0,1 s (k = 0, 1, 2…) tel que la durée de course de J jusqu'à K(t) (départ
///   arrêté, depuis sa position réelle, vitesse et accélération maximales de R7) soit au plus t. Aucune réaction, et
///   « controle.rayon » n'est pas retiré. M_J = K(t_J), d_J la distance de J à M_J.
/// - LES RANGS : rang 1, d_J ≤ rayon de sortie de J (formule de R75, borne comprise) ; rang 2, pas de rang 1 mais le
///   porteur dans son rayon de sortie (le test de R75 d'avant, borne comprise).
/// - LE CHOIX : dans le rang 1, sinon dans le rang 2, sinon personne (une désignation qui ne retient personne). Le plus
///   petit k ; à égalité, le désigné en place s'il est parmi les ex aequo, puis la plus courte course d_J, puis le plus
///   petit numéro.
/// - LE CAS (e) RELU : à un pas où un désigné D est en place pour le même porteur, une désignation est faite si D n'est
///   pas de rang 1 et qu'au moins un autre candidat l'est. Ordre (a), (b), (c), (e), (d) ; une désignation par équipe et
///   par pas ; le couvreur n'est plus écarté au cas (d).
/// Aucune mémoire (tout se lit sur la photo, y compris le désigné en place), aucun tirage, aucune valeur nouvelle.
///
/// POUR L'ÉTEINDRE (tests et variantes seulement) : <see cref="SansAccesAuPointDeCadrage"/>. Le code fait alors exactement
/// R75 et R106 d'avant, écartement du couvreur compris. SansTacleNiDribble ne l'éteint PAS (demande du CTO : un
/// interrupteur par règle ; un test qui en a besoin les empile).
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

    /// <summary>Vrai si R115 ne joue pas (son interrupteur seul : SansTacleNiDribble ne l'éteint pas).</summary>
    private bool AccesAuPointEteint => SansAccesAuPointDeCadrage;

    /// <summary>Les compteurs de R115 depuis la construction de cette Décision (un match, une situation).</summary>
    public CompteursDeLaDesignation CompteursDeLaDesignation { get; } = new();

    /// <summary>R115, la mesure d'un candidat : k (t_J = k × 0,1 s), la course d_J jusqu'au point de rencontre M_J, et M_J (repère du terrain).</summary>
    public readonly record struct AccesAuPointDeCadrage(long Pas, double Course, double X, double Y);

    /// <summary>Le rang de R115 d'un candidat : 1, 2, ou 0 (ni l'un ni l'autre).</summary>
    private int RangDeR115(JoueurVu j, JoueurVu porteur, AccesAuPointDeCadrage? acces)
    {
        double rayon = RayonDeSortie(j);
        if (acces is AccesAuPointDeCadrage a && a.Course <= rayon) return 1;
        return Distance(j.X, j.Y, porteur.X, porteur.Y) <= rayon ? 2 : 0;
    }

    // Les mesures déjà faites sur la photo en cours (une même photo sert au cas (e), à la désignation et au test 23).
    private PhotoDeLInstant? _photoDesAcces;
    private readonly SortedDictionary<(string Equipe, int Numero), AccesAuPointDeCadrage?> _acces = new();

    private AccesAuPointDeCadrage? AccesMemorise(PhotoDeLInstant photo, JoueurVu j, JoueurVu porteur)
    {
        if (!ReferenceEquals(photo, _photoDesAcces))
        {
            _acces.Clear();
            _photoDesAcces = photo;
        }
        if (!_acces.TryGetValue((j.Equipe, j.Numero), out AccesAuPointDeCadrage? a))
        {
            a = AccesAuPoint(photo, j, porteur);
            _acces[(j.Equipe, j.Numero)] = a;
        }
        return a;
    }

    /// <summary>
    /// R115, la mesure : le premier k tel que J puisse être en K(k × 0,1 s), ce point et la course jusqu'à lui ; rien si J
    /// ne peut pas courir (vitesse ou accélération nulle : course infinie). Le calcul s'arrête au premier k qui convient ;
    /// une fois P(t) arrêté (vitesse nulle, ou bornée aux lignes sur chaque axe où elle ne l'est pas), K ne bouge plus et
    /// k se déduit directement de la durée de course (cas limites 1 et 3).
    /// </summary>
    public AccesAuPointDeCadrage? AccesAuPoint(PhotoDeLInstant photo, JoueurVu j, JoueurVu porteur)
    {
        double vitesse = CapaciteDeCourse.Maximale(_d.VitessePlancher, _d.VitesseEtendue, j.Attribut("vitesse"));
        double acceleration = CapaciteDeCourse.Maximale(_d.AccelerationPlancher, _d.AccelerationEtendue, j.Attribut("acceleration"));
        double butX = -photo.SensDe(j.Equipe) * _longueur / 2.0;
        double demiL = _longueur / 2.0, demiW = _largeur / 2.0;
        double pasParSeconde = Maths.Arrondir(1.0 / DureeDuPas);
        for (long k = 0; ; k++)
        {
            // t = k × 0,1 s, écrit k / 10 pour que t soit le décimal exact (0,3 et non 0,30000000000000004).
            double t = k / pasParSeconde;
            double px = porteur.X + porteur.Vx * t, py = porteur.Y + porteur.Vy * t;
            bool arreteX = porteur.Vx == 0.0 || (porteur.Vx > 0.0 ? px >= demiL : px <= -demiL);
            bool arreteY = porteur.Vy == 0.0 || (porteur.Vy > 0.0 ? py >= demiW : py <= -demiW);
            (double kx, double ky) = PointDeCadrage(Maths.Borner(px, -demiL, demiL), Maths.Borner(py, -demiW, demiW), butX);
            double course = Distance(j.X, j.Y, kx, ky);
            double duree = DureeDeCourse.DepartArrete(course, acceleration, vitesse);
            if (duree <= t) return new AccesAuPointDeCadrage(k, course, kx, ky);
            if (!(arreteX && arreteY)) continue;
            // P(t) ne bougera plus : le premier pas k' > k où la durée tient dans k' × 0,1 s, avec la même comparaison.
            if (double.IsInfinity(duree) || double.IsNaN(duree)) return null;
            // Un départ proche de la réponse (l'arrondi), corrigé ensuite par la comparaison même de la boucle.
            long kk = Maths.Arrondir(duree * pasParSeconde);
            if (kk < k + 1) kk = k + 1;
            while (kk - 1 > k && duree <= (kk - 1) / pasParSeconde) kk--;
            while (duree > kk / pasParSeconde) kk++;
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

    /// <summary>
    /// R115, le choix (et son rang, pour le compteur (d)) : parmi les joueurs de l'équipe qui peuvent être désignés (R75),
    /// le rang 1 s'il n'est pas vide, sinon le rang 2 ; le plus petit k, puis le désigné en place (« enPlace », lu dans la
    /// photo), puis la plus courte course, puis le plus petit numéro. Rien si les deux rangs sont vides.
    /// </summary>
    private (JoueurVu? Retenu, int Rang) ChoixDeR115(PhotoDeLInstant photo, string equipe, JoueurVu porteur, long pasJoue, int? enPlace)
    {
        JoueurVu? retenu = null;
        int rangRetenu = 0;
        long kRetenu = long.MaxValue;
        double courseRetenue = double.PositiveInfinity;
        // La photo range les joueurs par numéro croissant : un ex aequo parfait garde le plus petit numéro.
        foreach (JoueurVu j in photo.Joueurs)
        {
            if (j.Equipe != equipe || !PeutEtreDesigne(j, pasJoue)) continue;
            AccesAuPointDeCadrage? a = AccesMemorise(photo, j, porteur);
            int rang = RangDeR115(j, porteur, a);
            if (rang == 0) continue;
            long k = a?.Pas ?? long.MaxValue;
            double course = a?.Course ?? double.PositiveInfinity;
            bool mieux;
            if (retenu == null || rang < rangRetenu) mieux = true;
            else if (rang > rangRetenu) mieux = false;
            else if (k != kRetenu) mieux = k < kRetenu;
            else if ((j.Numero == enPlace) != (retenu.Numero == enPlace)) mieux = j.Numero == enPlace;
            else mieux = course < courseRetenue;
            if (!mieux) continue;
            retenu = j;
            rangRetenu = rang;
            kRetenu = k;
            courseRetenue = course;
        }
        return (retenu, rangRetenu);
    }

    /// <summary>R115 : une désignation entière (choix de R115, puis R98 ou R76 comme avant). Compte (d).</summary>
    private DesignationVue DesignationDeR115(PhotoDeLInstant photo, string equipe, JoueurVu porteur, long pasJoue, int? enPlace)
    {
        (JoueurVu? retenu, int rang) = ChoixDeR115(photo, equipe, porteur, pasJoue, enPlace);
        if (rang == 2) CompteursDeLaDesignation.DesignationsAuRang2[Rang(equipe)]++;
        return OptionDuDesigne(photo, porteur, pasJoue, retenu);
    }

    /// <summary>
    /// R115, cas (e) relu, sur la photo : la désignation en place « avant » a un défenseur désigné D (qui a passé le test de
    /// (c)), D n'est pas de rang 1, et un autre joueur de son équipe qui peut être désigné l'est. Sans mémoire.
    /// </summary>
    private bool CasERelu(PhotoDeLInstant photo, string equipe, JoueurVu porteur, DesignationVue avant, long pasJoue) =>
        avant.NumeroDuDefenseur is int n && Chercher(photo, equipe, n) is JoueurVu d
        && RangDeR115(d, porteur, AccesMemorise(photo, d, porteur)) != 1
        && UnAutreAuRang1(photo, equipe, porteur, n, pasJoue);

    private bool UnAutreAuRang1(PhotoDeLInstant photo, string equipe, JoueurVu porteur, int sauf, long pasJoue)
    {
        foreach (JoueurVu j in photo.Joueurs)
            if (j.Equipe == equipe && j.Numero != sauf && PeutEtreDesigne(j, pasJoue) && RangDeR115(j, porteur, AccesMemorise(photo, j, porteur)) == 1)
                return true;
        return false;
    }

    // ------------------------------------------------------------------ les compteurs, après la désignation et les cibles du pas

    /// <summary>
    /// (f) : suit, pour le seul compteur, les désignations annoncées d'une équipe ; « porteur » nul quand il n'y a plus de
    /// désignation. Rien de ce qui est noté ici n'est relu par une décision.
    /// </summary>
    private void SuivreLesAllersRetours(string equipe, int? porteur, DesignationVue? faite)
    {
        CompteursDeLaDesignation c = CompteursDeLaDesignation;
        int r = Rang(equipe);
        int? nouveau = faite?.NumeroDuDefenseur;
        if (porteur == null || c.PorteurSuivi[r] != porteur)
        {
            c.PorteurSuivi[r] = porteur;
            c.DesigneSuivi[r] = nouveau;
            c.DesigneDAvant[r] = null;
            return;
        }
        if (nouveau == c.DesigneSuivi[r]) return;
        if (nouveau != null && c.DesigneSuivi[r] != null && nouveau == c.DesigneDAvant[r]) c.AllersRetours[r]++;
        c.DesigneDAvant[r] = c.DesigneSuivi[r];
        c.DesigneSuivi[r] = nouveau;
    }

    /// <summary>
    /// Compteurs (a), (b), (c) et (g), une fois par pas, sur la photo du pas, la désignation du pas et les cibles finales :
    /// « en cadrage » se lit sur le motif de la cible que la Décision donne au désigné à ce pas.
    /// </summary>
    private void CompterLaDesignation(PhotoDeLInstant photo)
    {
        CompteursDeLaDesignation c = CompteursDeLaDesignation;
        c.AccesAuPointDeCadrage = !SansAccesAuPointDeCadrage;
        foreach (string equipe in new[] { "A", "B" })
        {
            int r = Rang(equipe);
            if (_designationsDuPas[r] is not DesignationVue d || d.NumeroDuDefenseur is not int n) continue;
            JoueurVu? porteur = Chercher(photo, Autre(equipe), d.NumeroDuPorteurVu);
            int i = IndexDe(photo, equipe, n);
            if (porteur == null || i < 0) continue;
            JoueurVu designe = photo.Joueurs[i];
            c.PasAvecUnDesigne[r]++;
            if (!SansAccesAuPointDeCadrage && RangDeR115(designe, porteur, AccesMemorise(photo, designe, porteur)) != 1
                && UnAutreAuRang1(photo, equipe, porteur, n, photo.Pas + 1))
                c.PasIllogiques[r]++;
            if (i >= _cibles.Length || _cibles[i] is not Cible cible || cible.Motif != DesignationDuDefenseur.Cadrage) continue;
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
