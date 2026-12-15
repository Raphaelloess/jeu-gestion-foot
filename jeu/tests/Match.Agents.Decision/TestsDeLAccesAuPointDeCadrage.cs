using System.Globalization;
using Jeu.Commande;
using Jeu.Commande.Commandes;
using Jeu.Donnees;
using Jeu.Match.Agents;
using Jeu.Match.Agents.Decision;
using Jeu.Match.Agents.Etat;
using Jeu.Match.Contrat;
using Jeu.Noyau;
using Xunit;

namespace Jeu.Tests.Decision;

/// <summary>
/// R115, « qui sort sur le porteur » (spécification, section J, 2026-12-15, design-tactique, décision de Raphaël) : celui
/// qui arrive le premier au point de cadrage, le porteur prolongé selon sa vitesse ; deux rangs ; le cas (e) relu.
/// Un test par test de sens (16 à 24), les cas limites 2, 3 et 12, l'interrupteur et les compteurs. Les nombres attendus
/// sont ceux de la sortie du programme specs/moteur-de-match/calculs/designation_cadrage-sortie.txt, jamais relevés sur
/// le moteur ; là où le programme ne donne rien (S63 « arret-sans-regle »), le test le dit.
/// Positions : repère de A, qui défend le but en u = 0 ; dans le journal, x = u − 52,5 et y = −v.
///
/// Quand une désignation est « faite au pas N » : la boucle l'écrit dans l'état à la fin du pas N, avec son pas N ; la
/// photo prise au début du pas N + 1 la montre. On lit donc les désignations dans les photos, par leur pas propre.
/// </summary>
public class TestsDeLAccesAuPointDeCadrage
{
    private const double Tolerance = 0.01;
    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    // La retouche du va-et-vient (tour 2) est éteinte par défaut depuis le 2026-12-15 (décision de Raphaël) : les tests de
    // ce fichier lisent R115 telle que codée le 15 ; leurs relectures avec la retouche allumée : TestsDeLaRetoucheDuVaEtVient.
    // Tâche 2.4 : « sansTete » éteint le jeu de tête (MoteurAgents.SansJeuDeTete), pour les empreintes d'avant.
    private static MoteurAgents Moteur(bool sansAcces = false, bool sansCompensation = false, bool sansTacle = false,
        Func<PhotoDeLInstant, IReadOnlyList<AnnonceDeDesignation>>? espion = null, bool sansTete = false) =>
        new(Moteurs.ReglagesTactiquesNonLus, null, espion)
        {
            SansAccesAuPointDeCadrage = sansAcces, SansCompensation = sansCompensation, SansTacleNiDribble = sansTacle, SansJeuDeTete = sansTete, SansTirDeRepli = sansTete,
        };

    private sealed record Partie(EntreeDuMatch Entree, List<LigneDuJournal> Lignes, SortedDictionary<long, PhotoDeLInstant> Photos, MoteurAgents Moteur)
    {
        public Trame[] Trames => Lignes.OfType<Trame>().ToArray();
        public string Empreinte => ((Fin)Lignes[^1]).Empreinte;

        /// <summary>Toutes les désignations d'une équipe, une par pas où elle a été faite : (pas, numéro du défenseur désigné).</summary>
        public (long Pas, int? Defenseur)[] Designations(string equipe = "A") =>
            Photos.Values.Select(p => p.DesignationDe(equipe)).OfType<DesignationVue>()
                .GroupBy(d => d.Pas).Select(g => (g.Key, g.First().NumeroDuDefenseur)).OrderBy(d => d.Key).ToArray();
    }

    private static Partie Jouer(string situation, bool sansAcces = false, bool sansCompensation = false, bool sansTete = false)
    {
        var donnees = new DonneesDuJeu(Depot.Racine);
        EntreeDuMatch entree = CommandeSituation.Entree(donnees, Moteur(), donnees.LireSituation(situation), 1);
        var photos = new SortedDictionary<long, PhotoDeLInstant>();
        MoteurAgents moteur = Moteur(sansAcces, sansCompensation, espion: p => { photos[p.Pas] = p; return null!; }, sansTete: sansTete);
        return new Partie(entree, JournalDuMatch.Jouer(moteur, entree).Select(l => l.Ligne).ToList(), photos, moteur);
    }

    private static JoueurDeTrame J(Trame t, string equipe, int numero) => (equipe == "A" ? t.JoueursA : t.JoueursB).Single(j => j.Numero == numero);

    private static string Motif(Trame t, string equipe, int numero) => J(t, equipe, numero).ChampsAjoutes[0].Valeur.EnJson().Trim('"');

    private static (double U, double V) UV(Trame t, string equipe, int numero)
    {
        PointCm p = J(t, equipe, numero).Position;
        return ((p.X + 5250) / 100.0, -p.Y / 100.0);
    }

    private static JoueurVu Vu(PhotoDeLInstant photo, string equipe, int numero) => photo.Joueurs.Single(j => j.Equipe == equipe && j.Numero == numero);

    private static void Proche((double U, double V) attendu, (double U, double V) obtenu, string quoi) =>
        Assert.True(Math.Abs(attendu.U - obtenu.U) <= Tolerance && Math.Abs(attendu.V - obtenu.V) <= Tolerance,
            $"{quoi} : attendu ({attendu.U} ; {attendu.V}), obtenu ({obtenu.U} ; {obtenu.V}) (à 0,01 près).");

    /// <summary>Le pas à partir duquel le joueur est posé sur (u ; v) jusqu'au dernier pas photographié (à 1e-9 m près, comme le programme) ; rien s'il n'y est pas au dernier.</summary>
    private static long? PoseAuPas(Partie p, string equipe, int numero, double u, double v)
    {
        bool Sur(PhotoDeLInstant ph)
        {
            JoueurVu j = Vu(ph, equipe, numero);
            return Math.Abs(j.X + 52.5 - u) <= 1e-9 && Math.Abs(-j.Y - v) <= 1e-9;
        }
        PhotoDeLInstant[] ph = p.Photos.Values.ToArray();
        if (!Sur(ph[^1])) return null;
        int k = ph.Length - 1;
        while (k > 0 && Sur(ph[k - 1])) k--;
        return ph[k].Pas;
    }

    private static string Liste((long Pas, int? Defenseur)[] d) =>
        string.Join(", ", d.Select(x => $"pas {x.Pas} : {x.Defenseur?.ToString(Invariant) ?? "personne"}"));

    /// <summary>Le défenseur désigné d'une équipe pas par pas, de 1 à 39 (photo du pas p : la désignation en place à la fin du pas p).</summary>
    private static int?[] DesigneParPas(Partie p, string equipe = "A") =>
        Enumerable.Range(1, 39).Select(k => p.Photos[k].DesignationDe(equipe)?.NumeroDuDefenseur).ToArray();

    /// <summary>
    /// Garde commune (comme les tests 7, 10 et 11 de R106) : la scène est « sans tacle possible » (« tacle » 0 pour les
    /// défenseurs, « dribble » 100 pour le porteur, lus dans la photo de départ) et aucune ligne « duel » ni « faute »
    /// n'apparaît sur les 40 pas. Sinon la mise en place n'est pas lue, et le test échoue là.
    /// </summary>
    private static void SansTaclePossible(Partie p, string defense, int porteur, params int[] defenseurs)
    {
        PhotoDeLInstant depart = p.Photos[0];
        foreach (int n in defenseurs)
            Assert.True(Vu(depart, defense, n).Attribut("tacle") == 0, $"{defense}{n} devrait avoir « tacle » 0 dans la situation.");
        string attaque = defense == "A" ? "B" : "A";
        Assert.True(Vu(depart, attaque, porteur).Attribut("dribble") == 100, $"{attaque}{porteur} devrait avoir « dribble » 100 dans la situation.");
        Evenement[] interdits = p.Lignes.OfType<Evenement>().Where(e => e.Genre is "duel" or "faute").ToArray();
        Assert.True(interdits.Length == 0, "Garde « sans tacle possible » : lignes " + string.Join(", ", interdits.Select(e => $"« {e.Genre} » au pas {e.Pas}")));
        Assert.Equal(40, p.Trames[^1].Pas);
    }

    /// <summary>Une Décision construite comme la boucle le fait pour une situation où seul B9 ne décide pas (figé ou déplacé).</summary>
    private static DecisionDesJoueurs Decision(Partie p, bool sansAcces = false) =>
        new(new LecteurDeReglages(p.Entree.ReglagesMoteur), 105.0, 68.0,
            new[] { new EquipeDeDecision("A", p.Entree.Equipes.A.Tactique), new EquipeDeDecision("B", p.Entree.Equipes.B.Tactique) },
            Array.Empty<PosteImpose>(), new[] { ("B", 9) }) { SansAccesAuPointDeCadrage = sansAcces };

    // ------------------------------------------------------------------ cas limite 12 : la vitesse d'un porteur déplacé

    [Fact(DisplayName = "R115, cas limite 12 (demande (b)) : la photo donne au porteur « déplacé par la situation » son déplacement du pas d'avant divisé par 0,1 s : S63, à l'arrêt dans la photo du pas 0 (état de mise en place), 5 m/s vers le but de A dans celles des pas 1 à 20, 0 à partir du pas 21 (posé en (40 ; 0)) ; S62, 0 puis 7 m/s jusqu'au pas 5, 0 au pas 6")]
    public void CasLimite12_LaVitesseDuPorteurDeplace()
    {
        Partie s63 = Jouer("s63");
        for (long k = 0; k <= 39; k++)
        {
            JoueurVu b9 = Vu(s63.Photos[k], "B", 9);
            double attendue = k == 0 || k >= 21 ? 0.0 : -5.0;
            Assert.True(Math.Abs(b9.Vx - attendue) < 1e-9 && b9.Vy == 0.0, $"S63, photo du pas {k} : vitesse de B9 ({b9.Vx} ; {b9.Vy}), attendue ({attendue} ; 0).");
            Assert.Equal(Math.Max(40.0, 50.0 - 0.5 * k), b9.X + 52.5, 9);
        }
        Partie s62 = Jouer("s62");
        Assert.Equal(0.0, Vu(s62.Photos[0], "B", 9).Vx);
        Assert.Equal(-7.0, Vu(s62.Photos[1], "B", 9).Vx, 9);
        Assert.Equal(-7.0, Vu(s62.Photos[5], "B", 9).Vx, 9);
        Assert.Equal(0.0, Vu(s62.Photos[6], "B", 9).Vx);
    }

    // ------------------------------------------------------------------ test de sens 16 : S63

    [Fact(DisplayName = "R115, test de sens 16, S63 « milieu-depasse » (sans tacle possible) : aucune ligne duel ni faute ; A7 désigné au pas 1 (rang 2 : personne de rang 1, courses 8,5 et 11,40 m) ; A3 désigné au pas 2 par le cas (e) relu (15 pas, rencontre en (40 ; 0), course 4,20 m sur les positions du moteur ; A7 76 pas, 46,95 m), puis aux pas 7, 12, … 37, jamais A7 ; A3 cadre ; au pas 40, A3 en (37,88 ; 0,16), motif « cadrage », pas encore posé sur sa cible (38 ; 0), A7 posé en (46,75 ; 1,5) depuis le pas 28, motif « couverture » ; 40 pas avec un désigné en cadrage, dont 9 cadreur dépassé ; test 23 : 0 (programme, partie 1) ; retouche du va-et-vient (tour 2) éteinte, comme par défaut : ce sont les nombres de R115 du 15, relus avec la retouche dans TestsDeLaRetoucheDuVaEtVient")]
    public void Test16_S63()
    {
        Partie p = Jouer("s63");
        SansTaclePossible(p, "A", 9, 3, 7);
        (long, int?)[] attendues = new[] { (1L, (int?)7) }.Concat(Enumerable.Range(0, 8).Select(k => (2L + 5L * k, (int?)3))).ToArray();
        Assert.True(attendues.SequenceEqual(p.Designations()), "Désignations obtenues : " + Liste(p.Designations()));
        Assert.Equal(DesignationDuDefenseur.Cadrage, p.Photos[2].DesignationDeA!.Option);

        // Pas 1, sur la photo du pas 0 (porteur à l'arrêt en (50 ; 0)) : personne de rang 1, A7 seul a le porteur à portée.
        DecisionDesJoueurs d = Decision(p);
        PhotoDeLInstant p0 = p.Photos[0];
        JoueurVu porteur0 = Vu(p0, "B", 9);
        DecisionDesJoueurs.AccesAuPointDeCadrage a7 = d.AccesAuPoint(p0, Vu(p0, "A", 7), porteur0)!.Value;
        DecisionDesJoueurs.AccesAuPointDeCadrage a3 = d.AccesAuPoint(p0, Vu(p0, "A", 3), porteur0)!.Value;
        Assert.Equal((8.5, 11.40), (Math.Round(a7.Course, 2), Math.Round(a3.Course, 2)));
        Assert.Equal(21L, a7.Pas);
        Assert.True(a7.Course > d.RayonDeSortie(Vu(p0, "A", 7)) && a3.Course > d.RayonDeSortie(Vu(p0, "A", 3)));
        // Pas 2, sur la photo du pas 1 (porteur en (49,5 ; 0), 5 m/s vers le but) : positions du moteur.
        PhotoDeLInstant p1 = p.Photos[1];
        JoueurVu porteur1 = Vu(p1, "B", 9);
        Assert.Equal((49.5, -5.0), (Math.Round(porteur1.X + 52.5, 9), Math.Round(porteur1.Vx, 9)));
        DecisionDesJoueurs.AccesAuPointDeCadrage b3 = d.AccesAuPoint(p1, Vu(p1, "A", 3), porteur1)!.Value;
        DecisionDesJoueurs.AccesAuPointDeCadrage b7 = d.AccesAuPoint(p1, Vu(p1, "A", 7), porteur1)!.Value;
        Assert.Equal((15L, 4.20), (b3.Pas, Math.Round(b3.Course, 2)));
        Proche((40.0, 0.0), (b3.X + 52.5, -b3.Y), "Point de rencontre de A3 au pas 2");
        Assert.Equal((76L, 46.95), (b7.Pas, Math.Round(b7.Course, 2)));

        Trame fin = p.Trames[^1];
        Proche((37.88, 0.16), UV(fin, "A", 3), "A3 au pas 40");
        Proche((46.75, 1.5), UV(fin, "A", 7), "A7 au pas 40");
        Assert.Equal(("cadrage", "couverture"), (Motif(fin, "A", 3), Motif(fin, "A", 7)));
        Assert.Null(PoseAuPas(p, "A", 3, 38.0, 0.0));
        Assert.Equal(28L, PoseAuPas(p, "A", 7, 46.75, 1.5));

        CompteursDeLaDesignation c = p.Moteur.CompteursDeLaDesignation!;
        Assert.Equal((40L, 9L), (c.PasEnCadrage[0], c.CadreursDepasses[0]));
        Assert.Equal((1L, 0L), (c.RelaisDuCasE[0], c.PasIllogiques[0]));
    }

    [Fact(DisplayName = "R115, test de sens 16, variante S63 « sans-regle » (R115 éteinte par la clé « regles_eteintes ») : A7 désigné au pas 1, dépassé, faute de mieux ; personne au pas 6 (période) ; A3 au pas 11 (période ; à la main : vers le pas 10), puis aux pas 16, 21, … 36 ; au pas 40, A3 posé en (38 ; 0) depuis le pas 36, motif « cadrage », A7 posé en (46,75 ; 1,5) depuis le pas 37, motif « couverture » (programme, partie 1) ; même empreinte que S63 joué avec MoteurAgents.SansAccesAuPointDeCadrage")]
    public void Test16_S63_SansRegle()
    {
        Partie p = Jouer("s63-sans-regle");
        SansTaclePossible(p, "A", 9, 3, 7);
        (long, int?)[] attendues = new[] { (1L, (int?)7), (6L, (int?)null) }.Concat(Enumerable.Range(0, 6).Select(k => (11L + 5L * k, (int?)3))).ToArray();
        Assert.True(attendues.SequenceEqual(p.Designations()), "Désignations obtenues : " + Liste(p.Designations()));
        Trame fin = p.Trames[^1];
        Assert.Equal(("cadrage", "couverture"), (Motif(fin, "A", 3), Motif(fin, "A", 7)));
        Assert.Equal(36L, PoseAuPas(p, "A", 3, 38.0, 0.0));
        Assert.Equal(37L, PoseAuPas(p, "A", 7, 46.75, 1.5));
        Assert.Equal(p.Empreinte, Jouer("s63", sansAcces: true).Empreinte);
        Assert.False(p.Moteur.CompteursDeLaDesignation!.AccesAuPointDeCadrage);
    }

    // ------------------------------------------------------------------ test de sens 17 : S63 « arret »

    [Fact(DisplayName = "R115, test de sens 17, S63 « arret » (B9 figé en (50 ; 0)) : A7 est désigné à chaque désignation (pas 1, 6, … 36), jamais A3 : il arrive le premier au point côté but (48 ; 0), en passant au travers du porteur ; au pas 40, A7 posé en (48 ; 0) depuis le pas 24, motif « cadrage », A3 posé en (46,75 ; 1,5) depuis le pas 28, motif « couverture » (programme, partie 1) ; c'est le point 106 à valider")]
    public void Test17_S63_Arret()
    {
        Partie p = Jouer("s63-arret");
        SansTaclePossible(p, "A", 9, 3, 7);
        (long, int?)[] attendues = Enumerable.Range(0, 8).Select(k => (1L + 5L * k, (int?)7)).ToArray();
        Assert.True(attendues.SequenceEqual(p.Designations()), "Désignations obtenues : " + Liste(p.Designations()));
        Trame fin = p.Trames[^1];
        Assert.Equal(("cadrage", "couverture"), (Motif(fin, "A", 7), Motif(fin, "A", 3)));
        Assert.Equal(24L, PoseAuPas(p, "A", 7, 48.0, 0.0));
        Assert.Equal(28L, PoseAuPas(p, "A", 3, 46.75, 1.5));
    }

    [Fact(DisplayName = "R115, test de sens 17, variante S63 « arret-sans-regle » (R115 éteinte) : A7 est désigné aux pas 1, 6, … 36 et A3 jamais. La spécification attendait A3 « vers le pas 18, à la main » ; le programme ne liste aucun changement de désigné (« pas 1 : A7 ») : A7 n'est plus dépassé (u ≤ 51) quand A3, en couvrant, arrive à 8 m du porteur, et le cas (e) de R106 ne joue donc pas. Sur cette scène, R115 allumée ou éteinte donne le même match (même empreinte que « arret ») : l'écart du point 106 ne s'y voit pas")]
    public void Test17_S63_ArretSansRegle()
    {
        Partie p = Jouer("s63-arret-sans-regle");
        SansTaclePossible(p, "A", 9, 3, 7);
        (long, int?)[] attendues = Enumerable.Range(0, 8).Select(k => (1L + 5L * k, (int?)7)).ToArray();
        Assert.True(attendues.SequenceEqual(p.Designations()), "Désignations obtenues : " + Liste(p.Designations()));
        Assert.Equal(Jouer("s63-arret").Empreinte, p.Empreinte);
        Assert.Equal(p.Empreinte, Jouer("s63-arret", sansAcces: true).Empreinte);
    }

    // ------------------------------------------------------------------ tests 18 à 21 : sur une photo

    /// <summary>
    /// La photo de départ de S63 « arret » (B9 figé en (50 ; 0)), avec les joueurs de A donnés par (numéro, u, v) : ils sont
    /// faits sur A3 (défenseur central, même emplacement, mêmes crans, attributs 50, « tacle » 0), seul le numéro change.
    /// </summary>
    private static PhotoDeLInstant Photo(Partie arret, long pas, DesignationVue? designation, params (int Numero, double U, double V)[] joueurs)
    {
        PhotoDeLInstant photo = arret.Photos[0];
        JoueurVu modele = Vu(photo, "A", 3);
        IEnumerable<JoueurVu> a = joueurs.Select(j => modele with { Numero = j.Numero, X = j.U - 52.5, Y = -j.V, Vx = 0.0, Vy = 0.0, Motif = null });
        return photo with
        {
            Pas = pas,
            Joueurs = a.Concat(photo.Joueurs.Where(j => j.Equipe == "B")).OrderBy(j => j.Equipe, StringComparer.Ordinal).ThenBy(j => j.Numero).ToArray(),
            DesignationDeA = designation,
        };
    }

    private static int? Designe(DecisionDesJoueurs d, PhotoDeLInstant photo)
    {
        d.Preparer(photo, out IReadOnlyList<AnnonceDeDesignation> annonces);
        return Assert.Single(annonces, x => x.Equipe == "A").Designation?.NumeroDuDefenseur;
    }

    [Fact(DisplayName = "R115, test de sens 18, égalité au pas près (photo) : porteur arrêté en (50 ; 0) ; A2 en (44 ; −3) et A5 en (44 ; 3), même t (16 pas) et même course (5 m) ; sans désigné en place : A2 (plus petit numéro) ; avec A5 désigné en place, à une désignation de période : A5 garde la place ; retouche du va-et-vient (tour 2) éteinte, comme par défaut : ce sont les nombres de R115 du 15, relus avec la retouche dans TestsDeLaRetoucheDuVaEtVient")]
    public void Test18_EgaliteAuPasPres()
    {
        Partie arret = Jouer("s63-arret");
        PhotoDeLInstant sans = Photo(arret, 0, null, (2, 44.0, -3.0), (5, 44.0, 3.0));
        DecisionDesJoueurs d = Decision(arret);
        JoueurVu porteur = Vu(sans, "B", 9);
        DecisionDesJoueurs.AccesAuPointDeCadrage a2 = d.AccesAuPoint(sans, Vu(sans, "A", 2), porteur)!.Value;
        DecisionDesJoueurs.AccesAuPointDeCadrage a5 = d.AccesAuPoint(sans, Vu(sans, "A", 5), porteur)!.Value;
        Assert.Equal((16L, 16L), (a2.Pas, a5.Pas));
        Assert.Equal(a2.Course, a5.Course);
        Assert.Equal(5.0, a2.Course, 9);
        Assert.Equal(2, Designe(Decision(arret), sans));
        // A5 désigné au pas 1 ; photo du pas 5 : le pas 6 est une désignation de période (cas (d)).
        PhotoDeLInstant avec = Photo(arret, 5, new DesignationVue(1, 9, 5, DesignationDuDefenseur.Cadrage, null), (2, 44.0, -3.0), (5, 44.0, 3.0));
        Assert.Equal(5, Designe(Decision(arret), avec));
    }

    [Fact(DisplayName = "R115, test de sens 19, pas de mémoire (photo) : deux Décisions, l'une qui a vu A3 désigné sur une autre photo, l'autre qui n'a rien vu ; sur la même photo suivante (A7 désigné en place, à une désignation de période), elles annoncent la même désignation")]
    public void Test19_PasDeMemoire()
    {
        Partie arret = Jouer("s63-arret");
        DecisionDesJoueurs une = Decision(arret), autre = Decision(arret);
        une.Preparer(Photo(arret, 0, null, (3, 40.0, 0.0), (7, 56.5, 0.0)), out IReadOnlyList<AnnonceDeDesignation> histoire);
        Assert.Equal(3, Assert.Single(histoire).Designation!.NumeroDuDefenseur);
        PhotoDeLInstant suivante = Photo(arret, 5, new DesignationVue(1, 9, 7, DesignationDuDefenseur.Cadrage, null), (3, 37.0, 3.0), (7, 56.5, 0.0));
        une.Preparer(suivante, out IReadOnlyList<AnnonceDeDesignation> a1);
        autre.Preparer(suivante, out IReadOnlyList<AnnonceDeDesignation> a2);
        Assert.Equal(a1, a2);
        Assert.Equal(7, Assert.Single(a1).Designation!.NumeroDuDefenseur);
    }

    [Fact(DisplayName = "R115, test de sens 20, borne du rayon (photo) : porteur arrêté en (50 ; 0), cran 3 (rayon 8 m) ; un joueur en (40 ; 0) a une course de 8,00 m jusqu'à (48 ; 0) : rang 1, il est désigné devant A7 (rang 2) ; en (39,99 ; 0), 8,01 m : ni rang 1, ni rang 2 (10,01 m du porteur), c'est A7, rang 2, qui est désigné")]
    public void Test20_BorneDuRayon()
    {
        Partie arret = Jouer("s63-arret");
        foreach ((double u, int attendu, double course) in new[] { (40.0, 3, 8.0), (39.99, 7, 8.01) })
        {
            PhotoDeLInstant photo = Photo(arret, 0, null, (3, u, 0.0), (7, 56.5, 0.0));
            DecisionDesJoueurs d = Decision(arret);
            DecisionDesJoueurs.AccesAuPointDeCadrage a = d.AccesAuPoint(photo, Vu(photo, "A", 3), Vu(photo, "B", 9))!.Value;
            Assert.Equal(course, a.Course, 9);
            Assert.Equal(8.0, d.RayonDeSortie(Vu(photo, "A", 3)), 12);
            Assert.Equal(attendu, Designe(d, photo));
        }
    }

    [Fact(DisplayName = "R115, test de sens 21, la vitesse du porteur compte (photo) : A3 en (37 ; 3), porteur en (49,5 ; 0) ; arrêté : course de 10,92 m, pas de rang 1 (A7, rang 2, est désigné) ; à 5 m/s vers le but : t = 15 pas, rencontre en (40 ; 0), course 4,24 m, rang 1 (A3 est désigné) ; retouche du va-et-vient (tour 2) éteinte, comme par défaut : ce sont les nombres de R115 du 15, relus avec la retouche dans TestsDeLaRetoucheDuVaEtVient")]
    public void Test21_LaVitesseDuPorteurCompte()
    {
        Partie arret = Jouer("s63-arret");
        foreach ((double vitesse, int attendu) in new[] { (0.0, 7), (-5.0, 3) })
        {
            PhotoDeLInstant photo = Photo(arret, 0, null, (3, 37.0, 3.0), (7, 56.5, 0.0));
            photo = photo with { Joueurs = photo.Joueurs.Select(j => j.Equipe == "B" && j.Numero == 9 ? j with { X = 49.5 - 52.5, Vx = vitesse } : j).ToArray() };
            DecisionDesJoueurs d = Decision(arret);
            DecisionDesJoueurs.AccesAuPointDeCadrage a = d.AccesAuPoint(photo, Vu(photo, "A", 3), Vu(photo, "B", 9))!.Value;
            if (vitesse == 0.0)
                Assert.Equal(10.92, Math.Round(a.Course, 2));
            else
            {
                Assert.Equal((15L, 4.24), (a.Pas, Math.Round(a.Course, 2)));
                Proche((40.0, 0.0), (a.X + 52.5, -a.Y), "Point de rencontre");
            }
            Assert.Equal(attendu, Designe(d, photo));
        }
    }

    [Fact(DisplayName = "R115, cas limites 2 et 3 (photo) : porteur en (1 ; 0), 5 m/s vers son but (celui de A) ; P(t) s'arrête sur la ligne de but, à moins de 2 m du centre du but : K est ce centre (0 ; 0) ; un joueur en (5 ; 5) y arrive en un temps fini (point de rencontre (0 ; 0)) ; le même joueur, porteur arrêté, vise (0 ; 0) aussi (porteur à 1 m du centre)")]
    public void CasLimites2Et3()
    {
        Partie arret = Jouer("s63-arret");
        foreach (double vitesse in new[] { -5.0, 0.0 })
        {
            PhotoDeLInstant photo = Photo(arret, 0, null, (3, 5.0, 5.0));
            photo = photo with { Joueurs = photo.Joueurs.Select(j => j.Equipe == "B" && j.Numero == 9 ? j with { X = 1.0 - 52.5, Vx = vitesse } : j).ToArray() };
            DecisionDesJoueurs.AccesAuPointDeCadrage a = Decision(arret).AccesAuPoint(photo, Vu(photo, "A", 3), Vu(photo, "B", 9))!.Value;
            Assert.Equal((0.0, 0.0), (Math.Round(a.X + 52.5, 9), Math.Round(-a.Y, 9)));
            Assert.Equal(Math.Sqrt(50.0), a.Course, 9);
            Assert.True(a.Pas > 0 && a.Pas < 100, $"t = {a.Pas} pas");
        }
    }

    // ------------------------------------------------------------------ test de sens 22 : S57 et S62 relues

    [Fact(DisplayName = "R115, test de sens 22, S57 relue : au pas 1, A4 arrive au point de cadrage en 15 pas, A6 en 16 ; A4 est désigné à chaque désignation (1, 6, … 36), jamais A6, sans écarter le couvreur ; mêmes poses qu'avec R106 seule (A4 en (38 ; 0), A6 en (38,5 ; 1,5), depuis le pas 17) ; même empreinte qu'avant R115 (8ec6.b6cf.9b8e) ; retouche du va-et-vient (tour 2) éteinte, comme par défaut : ce sont les nombres de R115 du 15, relus avec la retouche dans TestsDeLaRetoucheDuVaEtVient")]
    public void Test22_S57()
    {
        Partie p = Jouer("s57");
        SansTaclePossible(p, "A", 9, 4, 6);
        DecisionDesJoueurs d = Decision(p);
        PhotoDeLInstant p0 = p.Photos[0];
        Assert.Equal((15L, 16L), (d.AccesAuPoint(p0, Vu(p0, "A", 4), Vu(p0, "B", 9))!.Value.Pas, d.AccesAuPoint(p0, Vu(p0, "A", 6), Vu(p0, "B", 9))!.Value.Pas));
        (long, int?)[] attendues = Enumerable.Range(0, 8).Select(k => (1L + 5L * k, (int?)4)).ToArray();
        Assert.True(attendues.SequenceEqual(p.Designations()), "Désignations obtenues : " + Liste(p.Designations()));
        Assert.Equal(17L, PoseAuPas(p, "A", 4, 38.0, 0.0));
        Assert.Equal(17L, PoseAuPas(p, "A", 6, 38.5, 1.5));
        Assert.Equal("8ec6.b6cf.9b8e", p.Empreinte);
    }

    [Fact(DisplayName = "R115, test de sens 22, S62 relue : au pas 1 (porteur à l'arrêt), A6 14 pas, A4 21 pas (course 8,00 m, borne comprise) : A6 désigné ; au pas 2 (porteur en (49,3 ; 0) à 7 m/s), A4 arrive au point en 9 pas (rencontre en (41 ; 0)), A6 en 82, course 50,59 m (joueurs à leur poste, comme le programme ; 81 sur la photo du moteur) : A4 désigné par le cas (e) relu (au lieu du pas 4), puis aux pas 7, 12, … 37, jamais A6 ; mêmes poses au pas 40 qu'avec R106 (A4 en (44,5 ; 0), motif « cadrage », A6 en (45,25 ; 1,5), motif « couverture ») ; retouche du va-et-vient (tour 2) éteinte, comme par défaut : ce sont les nombres de R115 du 15, relus avec la retouche dans TestsDeLaRetoucheDuVaEtVient")]
    public void Test22_S62()
    {
        Partie p = Jouer("s62");
        SansTaclePossible(p, "A", 9, 4, 6);
        DecisionDesJoueurs d = Decision(p);
        PhotoDeLInstant p0 = p.Photos[0], p1 = p.Photos[1];
        DecisionDesJoueurs.AccesAuPointDeCadrage a4 = d.AccesAuPoint(p0, Vu(p0, "A", 4), Vu(p0, "B", 9))!.Value;
        Assert.Equal((14L, 21L), (d.AccesAuPoint(p0, Vu(p0, "A", 6), Vu(p0, "B", 9))!.Value.Pas, a4.Pas));
        Assert.Equal(8.0, a4.Course, 9);
        Assert.Equal(49.3, Vu(p1, "B", 9).X + 52.5, 9);
        // Le programme lit le pas 2 « joueurs à leur poste » : porteur de la photo du pas 1, A4 et A6 à leur place de départ.
        PhotoDeLInstant aLeurPoste = p1 with
        {
            Joueurs = p1.Joueurs.Select(j => j.Equipe == "A" && j.Numero is 4 or 6 ? Vu(p0, "A", j.Numero) : j).ToArray(),
        };
        DecisionDesJoueurs.AccesAuPointDeCadrage b4 = d.AccesAuPoint(aLeurPoste, Vu(aLeurPoste, "A", 4), Vu(aLeurPoste, "B", 9))!.Value;
        Assert.Equal(9L, b4.Pas);
        Proche((41.0, 0.0), (b4.X + 52.5, -b4.Y), "Point de rencontre de A4 au pas 2");
        DecisionDesJoueurs.AccesAuPointDeCadrage b6 = d.AccesAuPoint(aLeurPoste, Vu(aLeurPoste, "A", 6), Vu(aLeurPoste, "B", 9))!.Value;
        Assert.Equal(82L, b6.Pas);
        Assert.Equal(50.59, b6.Course, 2);
        // Sur la photo du moteur (A6 a fait un pas, A4 aussi) : A4 toujours en 9 pas ; A6 en 81 (un pas de moins, il est
        // parti vers le porteur), loin du rang 1 dans les deux lectures.
        Assert.Equal(9L, d.AccesAuPoint(p1, Vu(p1, "A", 4), Vu(p1, "B", 9))!.Value.Pas);
        Assert.Equal(81L, d.AccesAuPoint(p1, Vu(p1, "A", 6), Vu(p1, "B", 9))!.Value.Pas);
        (long, int?)[] attendues = new[] { (1L, (int?)6) }.Concat(Enumerable.Range(0, 8).Select(k => (2L + 5L * k, (int?)4))).ToArray();
        Assert.True(attendues.SequenceEqual(p.Designations()), "Désignations obtenues : " + Liste(p.Designations()));
        Trame fin = p.Trames[^1];
        Proche((44.5, 0.0), UV(fin, "A", 4), "A4 au pas 40");
        Proche((45.25, 1.5), UV(fin, "A", 6), "A6 au pas 40");
        Assert.Equal(("cadrage", "couverture"), (Motif(fin, "A", 4), Motif(fin, "A", 6)));
        Assert.NotNull(PoseAuPas(p, "A", 4, 44.5, 0.0));
        Assert.NotNull(PoseAuPas(p, "A", 6, 45.25, 1.5));
        Assert.Equal(1L, p.Moteur.CompteursDeLaDesignation!.RelaisDuCasE[0]);
    }

    [Fact(DisplayName = "R115, test de sens 22, S62 « seul » relue : A6 désigné aux pas 1, 6, … 36 et à aucun autre ; empreinte d'avant R115 (b4ee.6ccf.ad2b)")]
    public void Test22_S62_Seul()
    {
        Partie p = Jouer("s62-seul");
        (long, int?)[] attendues = Enumerable.Range(0, 8).Select(k => (1L + 5L * k, (int?)6)).ToArray();
        Assert.True(attendues.SequenceEqual(p.Designations()), "Désignations obtenues : " + Liste(p.Designations()));
        Assert.Equal("b4ee.6ccf.ad2b", p.Empreinte);
    }

    // ------------------------------------------------------------------ test de sens 23 : test de logique sur un match

    [Theory(DisplayName = "R115, test de sens 23, test de logique : sur un match entier, aucun pas où le désigné, après la désignation du pas, n'est pas de rang 1 alors qu'un autre candidat de son équipe l'est (compteur (g) : 0, équipes A et B)")]
    [InlineData(42L)]
    [InlineData(18L)]
    public void Test23_DeLogique(long graine)
    {
        EntreeDuMatch entree = PreparationDuMatch.Preparer(Depot.Racine, "agents", "base").Entree(graine, false);
        MoteurAgents moteur = Moteur();
        _ = JournalDuMatch.Jouer(moteur, entree).Last();
        CompteursDeLaDesignation c = moteur.CompteursDeLaDesignation!;
        Assert.True(c.AccesAuPointDeCadrage);
        Assert.Equal((0L, 0L), (c.PasIllogiques[0], c.PasIllogiques[1]));
        Assert.True(CompteursDeLaDesignation.Match(c.PasAvecUnDesigne) > 1000, "Le compteur des pas avec un désigné devrait avoir compté tout le match.");
    }

    // ------------------------------------------------------------------ test de sens 24 : la symétrie

    [Fact(DisplayName = "R115, test de sens 24, symétrie : S63 jouée en miroir pour l'équipe B (« s63-miroir ») donne les mêmes désignations aux mêmes pas (B7 au pas 1, B3 au pas 2, puis B3), et les mêmes positions tournées d'un demi-tour à chaque pas (à 1e-9 m près)")]
    public void Test24_Symetrie()
    {
        Partie a = Jouer("s63"), b = Jouer("s63-miroir");
        Assert.True(a.Designations("A").SequenceEqual(b.Designations("B")), "Miroir : " + Liste(b.Designations("B")));
        Assert.Empty(b.Designations("A"));
        foreach ((int na, int nb) in new[] { (3, 3), (7, 7) })
            for (long k = 0; k <= 39; k++)
            {
                JoueurVu ja = Vu(a.Photos[k], "A", na), jb = Vu(b.Photos[k], "B", nb);
                Assert.True(Math.Abs(ja.X + jb.X) < 1e-9 && Math.Abs(ja.Y + jb.Y) < 1e-9, $"Pas {k} : A{na} ({ja.X} ; {ja.Y}), B{nb} ({jb.X} ; {jb.Y}).");
            }
        Assert.Equal(Motif(a.Trames[^1], "A", 3), Motif(b.Trames[^1], "B", 3));
    }

    // ------------------------------------------------------------------ l'interrupteur

    private static Valeur References(string fichier) => Valeur.LireJson(File.ReadAllText(Depot.Chemin("tests", "references", fichier)));

    [Fact(DisplayName = "Interrupteur R115 (hors du fichier de réglages), situations : R115 éteinte (MoteurAgents.SansAccesAuPointDeCadrage) seule (avec le jeu de tête de la tâche 2.4, SansJeuDeTete), les 121 situations d'avant la tâche retrouvent leur empreinte (tests/references/empreintes-avant-cadrage.json, relevées avant le code, graine 1) ; le jeu ne règle jamais l'interrupteur")]
    public void Interrupteur_Situations()
    {
        Assert.False(new MoteurAgents(Moteurs.ReglagesTactiquesNonLus).SansAccesAuPointDeCadrage);
        Valeur situations = References("empreintes-avant-cadrage.json").Chercher("situations")!;
        Assert.Equal(121, situations.Champs.Count);
        var ecarts = new List<string>();
        foreach (Champ c in situations.Champs)
        {
            string obtenue = Jouer(c.Nom, sansAcces: true, sansTete: true).Empreinte;
            if (obtenue != c.Valeur.EnTexte()) ecarts.Add($"{c.Nom} : {c.Valeur.EnTexte()} attendue, {obtenue} obtenue");
        }
        Assert.True(ecarts.Count == 0, "Situations changées avec R115 éteinte : " + string.Join(" ; ", ecarts));
    }

    [Theory(DisplayName = "Interrupteur R115, matchs : éteinte seule (avec le jeu de tête de la tâche 2.4, SansJeuDeTete), les graines 1, 42, 43, 2026 et 18 retrouvent l'empreinte d'avant (5f64.729b.7f25 pour la 42, f75c.e36f.bc40 pour la 18) ; avec SansCompensation en plus : a31f.2919.28da et e392.8343.3336 (et les trois autres graines d'avant R106) ; allumée, une autre empreinte")]
    [InlineData(1L)]
    [InlineData(42L)]
    [InlineData(43L)]
    [InlineData(2026L)]
    [InlineData(18L)]
    public void Interrupteur_Matchs(long graine)
    {
        string g = graine.ToString(Invariant);
        string avant = References("empreintes-avant-cadrage.json").Chercher("graines")!.Chercher(g)!.EnTexte();
        string avantR106 = References("empreintes-avant-compensation.json").Chercher("graines")!.Chercher(g)!.EnTexte();
        if (graine == 42) Assert.Equal(("5f64.729b.7f25", "a31f.2919.28da"), (avant, avantR106));
        if (graine == 18) Assert.Equal(("f75c.e36f.bc40", "e392.8343.3336"), (avant, avantR106));
        EntreeDuMatch entree = PreparationDuMatch.Preparer(Depot.Racine, "agents", "base").Entree(graine, false);
        MoteurAgents eteinte = Moteur(sansAcces: true, sansTete: true);
        Assert.Equal(avant, ((Fin)JournalDuMatch.Jouer(eteinte, entree).Last().Ligne).Empreinte);
        CompteursDeLaDesignation c = eteinte.CompteursDeLaDesignation!;
        Assert.Equal((0L, 0L, 0L), (CompteursDeLaDesignation.Match(c.DesignationsAuRang2), CompteursDeLaDesignation.Match(c.RelaisDuCasE), CompteursDeLaDesignation.Match(c.PasIllogiques)));
        Assert.Equal(avantR106, ((Fin)JournalDuMatch.Jouer(Moteur(sansAcces: true, sansCompensation: true, sansTete: true), entree).Last().Ligne).Empreinte);
        Assert.NotEqual(avant, ((Fin)JournalDuMatch.Jouer(Moteur(), entree).Last().Ligne).Empreinte);
    }

    [Fact(DisplayName = "Interrupteur R115 : SansTacleNiDribble ne l'éteint pas (demande du CTO : un interrupteur par règle) ; sur S62, SansTacleNiDribble seul garde R115 (A4 au pas 2), empilé avec SansAccesAuPointDeCadrage il redonne la désignation d'avant (A6 seul jusqu'au pas 25)")]
    public void SansTacleNEteintPasR115()
    {
        var donnees = new DonneesDuJeu(Depot.Racine);
        foreach ((bool sansAcces, int? auPas2) in new[] { (false, (int?)4), (true, (int?)6) })
        {
            var photos = new SortedDictionary<long, PhotoDeLInstant>();
            MoteurAgents m = Moteur(sansAcces: sansAcces, sansTacle: true, espion: p => { photos[p.Pas] = p; return null!; });
            _ = JournalDuMatch.Jouer(m, CommandeSituation.Entree(donnees, m, donnees.LireSituation("s62"), 1)).Last();
            Assert.Equal(auPas2, photos[2].DesignationDeA!.NumeroDuDefenseur);
        }
    }

    [Fact(DisplayName = "Interrupteur R115 dans les situations : la clé « regles_eteintes » accepte « acces_au_point_de_cadrage » (même nom dans Données et dans le moteur) ; « s57-sans-compensation » et « s62-sans-compensation » éteignent R106, R107 et R115 et gardent leurs empreintes d'avant (b34b.4097.4e94, ea53.1492.2e61), celles de S57 et S62 jouées avec SansCompensation et SansAccesAuPointDeCadrage")]
    public void LesVariantesSansCompensationEteignentR115()
    {
        Assert.Equal(LectureDesSituations.ReglesQuOnPeutEteindre, MoteurAgents.ReglesQuOnPeutEteindre);
        Assert.Contains("acces_au_point_de_cadrage", MoteurAgents.ReglesQuOnPeutEteindre);
        Assert.Equal("b34b.4097.4e94", Jouer("s57-sans-compensation").Empreinte);
        Assert.Equal("ea53.1492.2e61", Jouer("s62-sans-compensation").Empreinte);
        Assert.Equal("b34b.4097.4e94", Jouer("s57", sansAcces: true, sansCompensation: true).Empreinte);
        Assert.Equal("ea53.1492.2e61", Jouer("s62", sansAcces: true, sansCompensation: true).Empreinte);
    }

    // ------------------------------------------------------------------ les compteurs de ./simu match

    [Fact(DisplayName = "./simu match, R115 : après les deux lignes des tacles sans objet, une ligne vide puis les lignes « Défenseur qui sort sur le porteur (R115) » (pas avec un désigné et en cadrage, cadreurs dépassés en nombre et en part, la même mesure avec un autre non dépassé à 15 m, rang 2 et relais du cas (e) relu, allers-retours, test 23 à 0 « CORRECT » ; depuis le tour 2 : le cas limite de la retouche, les changements (h), le rangement (i), l'état de la retouche (éteinte par défaut depuis la décision de Raphaël du 15, avec l'option qui l'allume), le fichier du détail (j)), puis la ligne de R107 ; la ligne des relais de R106 n'y est plus. Graine 18, depuis R113, tirer de loin faute de mieux (6902.564c.223a) : 1919 cadreurs dépassés sur 12201 pas en cadrage (15,7 %), 679 désignations au rang 2, 400 relais du cas (e) relu, 70 allers-retours, 12066 joueurs-pas de R107 ; depuis R112, fin de la tâche 2.4 (f333.a40f.607d) : 2048 cadreurs dépassés sur 13417 pas en cadrage (15,3 %), 794 désignations au rang 2, 442 relais du cas (e) relu, 92 allers-retours, 12616 joueurs-pas de R107 ; depuis le jeu de tête (2f53.b0d6.98b5) : 2087 cadreurs dépassés sur 13093 pas en cadrage (15,9 %), 768 désignations au rang 2, 438 relais du cas (e) relu, 104 allers-retours, 10604 joueurs-pas de R107 ; R115 du 15 (8708.c627.e00f) : 1976 cadreurs dépassés sur 13324 pas en cadrage (14,8 %), 742 désignations au rang 2, 466 relais du cas (e) relu, 78 allers-retours, 10764 joueurs-pas de R107 (avec la retouche, 348f.8056.472f : TestsDeLaRetoucheDuVaEtVient.LOptionDeLaCommande) : des relevés, pas des cibles ; rien n'a été réglé pour les obtenir")]
    public void LesCompteursDuMatch()
    {
        string racine = Depot.CopieDesDonnees();
        var sortie = new StringWriter { NewLine = "\n" };
        Assert.Equal(0, Application.Lancer(new[] { "match", "--graine", "18" }, sortie, new StringWriter(), racine));
        string texte = sortie.ToString();
        string[] l = texte.Split('\n');
        int i = Array.FindIndex(l, x => x.StartsWith("Défenseur qui sort sur le porteur (R115)", StringComparison.Ordinal));
        Assert.True(i > 2, texte);
        Assert.Equal("", l[i - 1]);
        Assert.StartsWith("Duels au sol au pas d'une frappe du même porteur", l[i - 2]);
        Assert.Equal("  Pas avec un défenseur désigné : 13291 (A 6641, B 6650) ; dont en cadrage : 12201 (A 6037, B 6164)", l[i + 1]);
        Assert.Equal("  Cadreurs dépassés (plus loin de leur but que le porteur, de plus de compensation.marge) : 1919 sur 12201 pas en cadrage (15,7 %) (A 872, B 1047) ; dont avec un autre défenseur non dépassé à 15 m du ballon ou moins : 1775 (A 793, B 982)", l[i + 2]);
        Assert.Equal("  Désignations au rang 2 (faute de mieux) : 679 (A 308, B 371) ; relais par le cas (e) relu : 400 (A 197, B 203)", l[i + 3]);
        Assert.Equal("  Allers-retours (la place rendue à celui qui l'avait juste avant, même porteur) : 70 (A 31, B 39)", l[i + 4]);
        Assert.Equal("  Pas où le désigné n'est pas de rang 1 alors qu'un autre l'est (test 23) : 0, attendu 0. CORRECT", l[i + 5]);
        Assert.Equal("  Pas où le désigné, au pas de sa désignation, reçoit une option dont la cible est hors de son rayon (cas limite de la retouche) : 0 (A 0, B 0)", l[i + 6]);
        Assert.Equal("  Changements de désigné, même porteur (h) : 660 (A 320, B 340) : cas (e) relu 400, période 252, désigné qui ne peut plus l'être 8 ; allers-retours pour 100 changements : 10,6", l[i + 7]);
        Assert.Equal("  Allers-retours rangés par le test du porteur figé (i) : porteur 41, cible 0, course 29", l[i + 8]);
        Assert.Equal("  Retouche du va-et-vient (tour 2) : éteinte par défaut (R115 du 15) ; pour l'allumer : --avec-retouche-du-va-et-vient", l[i + 9]);
        Assert.Equal("  Détail de chaque aller-retour (j) écrit dans : sorties/matchs/match-18.allers-retours.txt", l[i + 10]);
        Assert.Equal("Retours de ligne en course (R107) : 12066 joueurs-pas (1206,6 s de course cumulées)", l[i + 11]);
        string[] detail = File.ReadAllLines(Path.Combine(racine, "sorties", "matchs", "match-18.allers-retours.txt"));
        Assert.Equal(2 + 70, detail.Length);
        Assert.StartsWith("Allers-retours de la désignation (R115, compteur (j)), graine 18, retouche du va-et-vient éteinte.", detail[0]);
        Assert.DoesNotContain(l, x => x.StartsWith("Retouche du va-et-vient (R115, tour 2) allumée par l'option", StringComparison.Ordinal));
        Assert.DoesNotContain("Relais de compensation (R106", texte);
        Assert.Contains("Empreinte : 6902.564c.223a", texte);
    }
}
