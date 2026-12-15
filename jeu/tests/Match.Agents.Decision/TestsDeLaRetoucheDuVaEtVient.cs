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
/// R115, retouche du tour 2 (spécification, section J, « Retouche du tour 2 », 2026-12-15, design-tactique) : (1) le temps
/// d'accès compte l'élan (copie lancée qui se pose, trajet demi-tour compris) ; (2) le rang du désigné se lit sur sa cible ;
/// (3) le désigné garde la sortie tant qu'il n'est pas battu ; (4) au rang 2, le plus proche du porteur ; aucune marge
/// (point 116). Tests de sens 16 à 24 rejoués, 25 à 31, S64 et sa variante, l'interrupteur SansRetoucheDuVaEtVient, les
/// compteurs (h), (i) et (j). Les nombres attendus sont ceux de la sortie du programme
/// specs/moteur-de-match/calculs/designation_cadrage-sortie.txt (parties 4 et 5), jamais relevés sur le moteur ; là où le
/// programme ne donne rien (suite des désignations de S64 retouche allumée), le test le dit.
/// Positions : repère de A, qui défend le but en u = 0 ; dans le journal, x = u − 52,5 et y = −v.
/// </summary>
public class TestsDeLaRetoucheDuVaEtVient
{
    private const double Tolerance = 0.01;
    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    private static MoteurAgents Moteur(bool sansRetouche = false, bool sansAcces = false,
        Func<PhotoDeLInstant, IReadOnlyList<AnnonceDeDesignation>>? espion = null) =>
        new(Moteurs.ReglagesTactiquesNonLus, null, espion) { SansRetoucheDuVaEtVient = sansRetouche, SansAccesAuPointDeCadrage = sansAcces };

    private sealed record Partie(EntreeDuMatch Entree, List<LigneDuJournal> Lignes, SortedDictionary<long, PhotoDeLInstant> Photos, MoteurAgents Moteur)
    {
        public Trame[] Trames => Lignes.OfType<Trame>().ToArray();
        public string Empreinte => ((Fin)Lignes[^1]).Empreinte;

        public (long Pas, int? Defenseur)[] Designations(string equipe = "A") =>
            Photos.Values.Select(p => p.DesignationDe(equipe)).OfType<DesignationVue>()
                .GroupBy(d => d.Pas).Select(g => (g.Key, g.First().NumeroDuDefenseur)).OrderBy(d => d.Key).ToArray();
    }

    private static Partie Jouer(string situation, bool sansRetouche = false, bool sansAcces = false)
    {
        var donnees = new DonneesDuJeu(Depot.Racine);
        EntreeDuMatch entree = CommandeSituation.Entree(donnees, Moteur(), donnees.LireSituation(situation), 1);
        var photos = new SortedDictionary<long, PhotoDeLInstant>();
        MoteurAgents moteur = Moteur(sansRetouche, sansAcces, p => { photos[p.Pas] = p; return null!; });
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

    private static string Liste((long Pas, int? Defenseur)[] d) =>
        string.Join(", ", d.Select(x => $"pas {x.Pas} : {x.Defenseur?.ToString(Invariant) ?? "personne"}"));

    private static void SansTaclePossible(Partie p)
    {
        Evenement[] interdits = p.Lignes.OfType<Evenement>().Where(e => e.Genre is "duel" or "faute").ToArray();
        Assert.True(interdits.Length == 0, "Garde « sans tacle possible » : lignes " + string.Join(", ", interdits.Select(e => $"« {e.Genre} » au pas {e.Pas}")));
        Assert.Equal(40, p.Trames[^1].Pas);
    }

    /// <summary>Une Décision construite comme la boucle le fait pour une situation où B9 (et les joueurs « figes ») ne décident pas.</summary>
    private static DecisionDesJoueurs Decision(Partie p, bool sansRetouche = false, params (string, int)[] figes) =>
        new(new LecteurDeReglages(p.Entree.ReglagesMoteur), 105.0, 68.0,
            new[] { new EquipeDeDecision("A", p.Entree.Equipes.A.Tactique), new EquipeDeDecision("B", p.Entree.Equipes.B.Tactique) },
            Array.Empty<PosteImpose>(), new[] { ("B", 9) }.Concat(figes).ToArray()) { SansRetoucheDuVaEtVient = sansRetouche };

    /// <summary>
    /// La photo de départ de S63 « arret » (B9 figé en (50 ; 0)), avec les joueurs de A donnés par (numéro, u, v, vitesse en u) :
    /// ils sont faits sur A3 (défenseur central, crans 3, attributs 50, « tacle » 0), seul le numéro change ; « autresB » ajoute
    /// des joueurs de B faits sur B9 (numéro, u, v).
    /// </summary>
    private static PhotoDeLInstant Photo(Partie arret, long pas, DesignationVue? designation, (int Numero, double U, double V)[]? autresB,
        params (int Numero, double U, double V, double Vu)[] joueurs)
    {
        PhotoDeLInstant photo = arret.Photos[0];
        JoueurVu modele = Vu(photo, "A", 3), b9 = Vu(photo, "B", 9);
        IEnumerable<JoueurVu> a = joueurs.Select(j => modele with { Numero = j.Numero, X = j.U - 52.5, Y = -j.V, Vx = j.Vu, Vy = 0.0, Motif = null });
        IEnumerable<JoueurVu> b = (autresB ?? Array.Empty<(int, double, double)>()).Select(j => b9 with { Numero = j.Numero, X = j.U - 52.5, Y = -j.V });
        return photo with
        {
            Pas = pas,
            Joueurs = a.Concat(photo.Joueurs.Where(j => j.Equipe == "B")).Concat(b).OrderBy(j => j.Equipe, StringComparer.Ordinal).ThenBy(j => j.Numero).ToArray(),
            DesignationDeA = designation,
        };
    }

    private static PhotoDeLInstant AvecPorteur(PhotoDeLInstant photo, double u, double v, double vu, double vv) =>
        photo with { Joueurs = photo.Joueurs.Select(j => j.Equipe == "B" && j.Numero == 9 ? j with { X = u - 52.5, Y = -v, Vx = vu, Vy = -vv } : j).ToArray() };

    private static int? Designe(DecisionDesJoueurs d, PhotoDeLInstant photo)
    {
        d.Preparer(photo, out IReadOnlyList<AnnonceDeDesignation> annonces);
        return Assert.Single(annonces, x => x.Equipe == "A").Designation?.NumeroDuDefenseur;
    }

    // ------------------------------------------------------------------ (1) la copie de la Décision est R8

    [Fact(DisplayName = "R115, retouche (1) : la copie lancée de la Décision (Match.Agents.Etat, CopieQuiSePose) est R8 avec freinage au dernier chiffre : sur 3 000 cas tirés au sort (départ arrêté ou lancé, jusqu'au-delà de la vitesse maximale, près des lignes ou au milieu), ses distances au départ pas par pas sont exactement celles de la vraie règle (PhysiqueDuPas.DeplacerLeJoueur)")]
    public void Retouche1_LaCopieEstR8()
    {
        Partie p = Jouer("s63-arret");
        var lecteur = new LecteurDeReglages(p.Entree.ReglagesMoteur);
        var physique = new Jeu.Match.Agents.Physique.PhysiqueDuPas(lecteur);
        double r(string nom) => lecteur.Demander(nom);
        EtatDuMatch etat = MiseEnPlace.DepuisLeDepart(p.Entree, out _);
        JoueurVu modele = Vu(p.Photos[0], "A", 3);
        var hasard = new Random(115);
        double Entre(double a, double b) => a + (b - a) * hasard.NextDouble();
        int posees = 0;
        for (int cas = 0; cas < 3000; cas++)
        {
            double x = hasard.Next(4) == 0 ? (hasard.Next(2) == 0 ? -1 : 1) * Entre(51.0, 52.5) : Entre(-52.5, 52.5);
            double y = hasard.Next(4) == 0 ? (hasard.Next(2) == 0 ? -1 : 1) * Entre(33.0, 34.0) : Entre(-34.0, 34.0);
            double vitesse = hasard.Next(3) == 0 ? 0.0 : Entre(0.0, 11.0), angle = Entre(0.0, 6.283185307179586);
            JoueurVu vu = modele with { X = x, Y = y, Vx = vitesse * Math.Cos(angle), Vy = vitesse * Math.Sin(angle) };
            double distance = hasard.Next(3) == 0 ? Entre(0.0, 3.0) : Entre(0.0, 30.0), cap = Entre(0.0, 6.283185307179586);
            double qx = Math.Clamp(x + distance * Math.Cos(cap), -52.5, 52.5), qy = Math.Clamp(y + distance * Math.Sin(cap), -34.0, 34.0);
            int k = 1 + hasard.Next(60);
            double[] vraies = physique.DistancesParcouruesDeReference(etat, vu, qx, qy, k, sansFreinage: false);
            var l = new CopieQuiSePose.Limites(physique.VitesseMaximale(vu), physique.AccelerationMaximale(vu), r("deplacement.part_freinage"),
                r("deplacement.vitesse_arret_net"), r("deplacement.part_demarrage"), Math.Sqrt(vu.Vx * vu.Vx + vu.Vy * vu.Vy));
            double cx = vu.X, cy = vu.Y, cvx = vu.Vx, cvy = vu.Vy;
            for (int n = 0; n < k; n++)
            {
                CopieQuiSePose.Pas(l, 52.5, 34.0, ref cx, ref cy, ref cvx, ref cvy, qx, qy);
                double dx = cx - vu.X, dy = cy - vu.Y;
                Assert.True(Maths.Racine(dx * dx + dy * dy) == vraies[n], $"cas {cas}, pas {n + 1} : copie {Maths.Racine(dx * dx + dy * dy)}, règle {vraies[n]}");
            }
            if (CopieQuiSePose.PoseSur(l, vu.X, vu.Y, vu.Vx, vu.Vy, qx, qy, 52.5, 34.0, k) is (long pose, _))
            {
                posees++;
                Assert.InRange(pose, 0, k);
            }
        }
        Assert.InRange(posees, 300, 2700);
    }

    // ------------------------------------------------------------------ tests de sens 16 à 24, rejoués retouche allumée

    [Fact(DisplayName = "R115 retouchée, test 16 rejoué, S63 : mêmes désignations aux mêmes pas que la règle du 15 (A7 au pas 1, A3 au pas 2 puis aux pas 7, 12, … 37) et mêmes positions au pas 40 (A3 en (37,88 ; 0,16) « cadrage », A7 posé en (46,75 ; 1,5) « couverture ») ; pas 2, k lancés : A3 16 pas, course 3,88 m ; A7 84 pas, 50,95 m (programme, partie 4) ; 0 aller-retour, test 23 à 0")]
    public void Test16_S63_Retouche()
    {
        Partie p = Jouer("s63");
        SansTaclePossible(p);
        (long, int?)[] attendues = new[] { (1L, (int?)7) }.Concat(Enumerable.Range(0, 8).Select(k => (2L + 5L * k, (int?)3))).ToArray();
        Assert.True(attendues.SequenceEqual(p.Designations()), "Désignations obtenues : " + Liste(p.Designations()));
        Trame fin = p.Trames[^1];
        Proche((37.88, 0.16), UV(fin, "A", 3), "A3 au pas 40");
        Proche((46.75, 1.5), UV(fin, "A", 7), "A7 au pas 40");
        Assert.Equal(("cadrage", "couverture"), (Motif(fin, "A", 3), Motif(fin, "A", 7)));
        DecisionDesJoueurs d = Decision(p);
        PhotoDeLInstant p1 = p.Photos[1];
        JoueurVu porteur = Vu(p1, "B", 9);
        DecisionDesJoueurs.AccesAuPointDeCadrage a3 = d.AccesAuPoint(p1, Vu(p1, "A", 3), porteur)!.Value;
        DecisionDesJoueurs.AccesAuPointDeCadrage a7 = d.AccesAuPoint(p1, Vu(p1, "A", 7), porteur)!.Value;
        Assert.Equal((16L, 3.88), (a3.Pas, Math.Round(a3.Course, 2)));
        Assert.Equal((84L, 50.95), (a7.Pas, Math.Round(a7.Course, 2)));
        CompteursDeLaDesignation c = p.Moteur.CompteursDeLaDesignation!;
        Assert.Equal((0L, 0L), (c.AllersRetours[0], c.PasIllogiques[0]));
        Assert.True(c.RetoucheDuVaEtVient);
    }

    [Fact(DisplayName = "R115 retouchée, test 17 rejoué, S63 « arret » : A7 à chaque désignation (pas 1, 6, … 36), jamais A3 ; au pas 40, A7 posé en (48 ; 0) « cadrage », A3 en (46,75 ; 1,5) « couverture » (programme, partie 4) ; et « arret-sans-regle » garde son empreinte (43f3.8425.9609)")]
    public void Test17_S63_Arret_Retouche()
    {
        Partie p = Jouer("s63-arret");
        SansTaclePossible(p);
        (long, int?)[] attendues = Enumerable.Range(0, 8).Select(k => (1L + 5L * k, (int?)7)).ToArray();
        Assert.True(attendues.SequenceEqual(p.Designations()), "Désignations obtenues : " + Liste(p.Designations()));
        Trame fin = p.Trames[^1];
        Proche((48.0, 0.0), UV(fin, "A", 7), "A7 au pas 40");
        Proche((46.75, 1.5), UV(fin, "A", 3), "A3 au pas 40");
        Assert.Equal(("cadrage", "couverture"), (Motif(fin, "A", 7), Motif(fin, "A", 3)));
        Assert.Equal("43f3.8425.9609", Jouer("s63-arret-sans-regle").Empreinte);
    }

    [Fact(DisplayName = "R115 retouchée, tests 18, 20 et 21 relus (photos) : joueurs à l'arrêt, la course est la ligne droite : test 20, 8,00 m en (40 ; 0) rang 1 (borne comprise, 8 × (1 + 10⁻⁹)), 8,01 m en (39,99 ; 0) non ; test 18, A2 et A5 symétriques, même k (18 pas) et même course (5,00 m), A2 sans désigné en place, A5 s'il est en place ; test 21, porteur à 5 m/s, A3 à l'arrêt : k = 16 pas, rencontre (39,50 ; 0), course 3,91 m, rang 1 (programme, partie 5)")]
    public void Tests18_20_21_Relus()
    {
        Partie arret = Jouer("s63-arret");
        foreach ((double u, int attendu, double course) in new[] { (40.0, 3, 8.0), (39.99, 7, 8.01) })
        {
            PhotoDeLInstant photo = Photo(arret, 0, null, null, (3, u, 0.0, 0.0), (7, 56.5, 0.0, 0.0));
            DecisionDesJoueurs d = Decision(arret);
            Assert.Equal(course, d.AccesAuPoint(photo, Vu(photo, "A", 3), Vu(photo, "B", 9))!.Value.Course, 9);
            Assert.Equal(attendu, Designe(d, photo));
        }
        PhotoDeLInstant sans = Photo(arret, 0, null, null, (2, 44.0, -3.0, 0.0), (5, 44.0, 3.0, 0.0));
        DecisionDesJoueurs e = Decision(arret);
        DecisionDesJoueurs.AccesAuPointDeCadrage a2 = e.AccesAuPoint(sans, Vu(sans, "A", 2), Vu(sans, "B", 9))!.Value;
        DecisionDesJoueurs.AccesAuPointDeCadrage a5 = e.AccesAuPoint(sans, Vu(sans, "A", 5), Vu(sans, "B", 9))!.Value;
        Assert.Equal((18L, 18L), (a2.Pas, a5.Pas));
        Assert.Equal(a2.Course, a5.Course);
        Assert.Equal(5.0, a2.Course, 9);
        Assert.Equal(2, Designe(Decision(arret), sans));
        PhotoDeLInstant avec = Photo(arret, 5, new DesignationVue(1, 9, 5, DesignationDuDefenseur.Cadrage, null), null, (2, 44.0, -3.0, 0.0), (5, 44.0, 3.0, 0.0));
        Assert.Equal(5, Designe(Decision(arret), avec));
        PhotoDeLInstant t21 = AvecPorteur(Photo(arret, 0, null, null, (3, 37.0, 3.0, 0.0), (7, 56.5, 0.0, 0.0)), 49.5, 0.0, -5.0, 0.0);
        DecisionDesJoueurs f = Decision(arret);
        DecisionDesJoueurs.AccesAuPointDeCadrage a = f.AccesAuPoint(t21, Vu(t21, "A", 3), Vu(t21, "B", 9))!.Value;
        Assert.Equal((16L, 3.91), (a.Pas, Math.Round(a.Course, 2)));
        Proche((39.5, 0.0), (a.X + 52.5, -a.Y), "Test 21, point de rencontre");
        Assert.Equal(3, Designe(f, t21));
    }

    [Fact(DisplayName = "R115 retouchée, test 22 rejoué : S57, A4 avant A6 au pas 1 (k lancés avec freinage : 17 et 18 pas ; règle du 15 : 15 et 16), A4 à chaque désignation, mêmes poses (38 ; 0) et (38,5 ; 1,5) ; S62, A6 au pas 1, A4 au pas 2 (cas (e) relu) puis A4, mêmes poses (44,5 ; 0) et (45,25 ; 1,5) ; pas 2 (photo du moteur), A4 9 pas, course 0,95 m, A6 84 pas, 50,57 m ; S62 « seul » : A6 aux pas 1, 6, … 36 (programme, partie 4)")]
    public void Test22_Rejoue()
    {
        Partie s57 = Jouer("s57");
        SansTaclePossible(s57);
        PhotoDeLInstant p0 = s57.Photos[0];
        DecisionDesJoueurs d = Decision(s57);
        Assert.Equal((17L, 18L), (d.AccesAuPoint(p0, Vu(p0, "A", 4), Vu(p0, "B", 9))!.Value.Pas, d.AccesAuPoint(p0, Vu(p0, "A", 6), Vu(p0, "B", 9))!.Value.Pas));
        Assert.True(Enumerable.Range(0, 8).Select(k => (1L + 5L * k, (int?)4)).SequenceEqual(s57.Designations()), "S57 : " + Liste(s57.Designations()));
        Trame fin57 = s57.Trames[^1];
        Proche((38.0, 0.0), UV(fin57, "A", 4), "S57, A4 au pas 40");
        Proche((38.5, 1.5), UV(fin57, "A", 6), "S57, A6 au pas 40");

        Partie s62 = Jouer("s62");
        SansTaclePossible(s62);
        (long, int?)[] attendues = new[] { (1L, (int?)6) }.Concat(Enumerable.Range(0, 8).Select(k => (2L + 5L * k, (int?)4))).ToArray();
        Assert.True(attendues.SequenceEqual(s62.Designations()), "S62 : " + Liste(s62.Designations()));
        PhotoDeLInstant p1 = s62.Photos[1];
        DecisionDesJoueurs e = Decision(s62);
        DecisionDesJoueurs.AccesAuPointDeCadrage a4 = e.AccesAuPoint(p1, Vu(p1, "A", 4), Vu(p1, "B", 9))!.Value;
        DecisionDesJoueurs.AccesAuPointDeCadrage a6 = e.AccesAuPoint(p1, Vu(p1, "A", 6), Vu(p1, "B", 9))!.Value;
        Assert.Equal((9L, 0.95), (a4.Pas, Math.Round(a4.Course, 2)));
        Assert.Equal((84L, 50.57), (a6.Pas, Math.Round(a6.Course, 2)));
        Trame fin62 = s62.Trames[^1];
        Proche((44.5, 0.0), UV(fin62, "A", 4), "S62, A4 au pas 40");
        Proche((45.25, 1.5), UV(fin62, "A", 6), "S62, A6 au pas 40");
        Assert.Equal(("cadrage", "couverture"), (Motif(fin62, "A", 4), Motif(fin62, "A", 6)));

        Partie seul = Jouer("s62-seul");
        Assert.True(Enumerable.Range(0, 8).Select(k => (1L + 5L * k, (int?)6)).SequenceEqual(seul.Designations()), "S62 seul : " + Liste(seul.Designations()));
    }

    [Fact(DisplayName = "R115 retouchée, test 24 rejoué, symétrie : S63 en miroir pour l'équipe B donne les mêmes désignations aux mêmes pas et les mêmes positions tournées d'un demi-tour à chaque pas (à 1e-9 m près)")]
    public void Test24_Symetrie_Retouche()
    {
        Partie a = Jouer("s63"), b = Jouer("s63-miroir");
        Assert.True(a.Designations("A").SequenceEqual(b.Designations("B")), "Miroir : " + Liste(b.Designations("B")));
        foreach (int n in new[] { 3, 7 })
            for (long k = 0; k <= 39; k++)
            {
                JoueurVu ja = Vu(a.Photos[k], "A", n), jb = Vu(b.Photos[k], "B", n);
                Assert.True(Math.Abs(ja.X + jb.X) < 1e-9 && Math.Abs(ja.Y + jb.Y) < 1e-9, $"Pas {k} : A{n} ({ja.X} ; {ja.Y}), B{n} ({jb.X} ; {jb.Y}).");
            }
    }

    // ------------------------------------------------------------------ tests de sens 25 à 28 : photos

    [Fact(DisplayName = "R115 retouchée, test de sens 25, l'élan compte (photo ; défaut 1) : porteur arrêté en (50 ; 0), K = (48 ; 0) ; J en (41 ; 0), cran 3 ; à l'arrêt : 22 pas, 7,00 m, rang 1 (désigné) ; lancé à 5 m/s vers son but, à l'opposé de K : 33 pas, 10,68 m, pas de rang 1 (pas désigné ; la règle du 15 le désignait, 7,00 m) ; lancé à 5 m/s vers K : 16 pas, 7,00 m, rang 1, plus tôt qu'à l'arrêt (programme, partie 5)")]
    public void Test25_LElanCompte()
    {
        Partie arret = Jouer("s63-arret");
        foreach ((double vu, long k, double course, int? designe) in new[] { (0.0, 22L, 7.0, (int?)3), (-5.0, 33L, 10.68, (int?)null), (5.0, 16L, 7.0, (int?)3) })
        {
            PhotoDeLInstant photo = Photo(arret, 0, null, null, (3, 41.0, 0.0, vu));
            DecisionDesJoueurs d = Decision(arret);
            DecisionDesJoueurs.AccesAuPointDeCadrage a = d.AccesAuPoint(photo, Vu(photo, "A", 3), Vu(photo, "B", 9))!.Value;
            Assert.Equal((k, course), (a.Pas, Math.Round(a.Course, 2)));
            Assert.Equal(designe, Designe(d, photo));
            // La règle du 15 : départ arrêté, 7,00 m dans les trois cas, rang 1, désigné.
            DecisionDesJoueurs du15 = Decision(arret, sansRetouche: true);
            Assert.Equal(7.0, du15.AccesAuPoint(photo, Vu(photo, "A", 3), Vu(photo, "B", 9))!.Value.Course, 9);
            Assert.Equal(3, Designe(du15, photo));
        }
    }

    [Fact(DisplayName = "R115 retouchée, test de sens 26, désigné en pressing (photo ; défaut 3) : porteur arrêté en (50 ; 0) ; A5 désigné en place, option « pressing », en (57,5 ; 0), couvert (A2, figé, en (44 ; 4), à 7,21 m du porteur côté but : R102 lui laisse le porteur pour cible) : 7,50 m jusqu'au porteur, rang 1 sur sa cible ; 9,50 m jusqu'à K. A3 en (40 ; 0), 8,00 m jusqu'à K, rang 1. Retouche : pas de cas (e), A5 reste désigné ; règle du 15 : cas (e) vers A3 (programme, partie 5)")]
    public void Test26_DesigneEnPressing()
    {
        Partie arret = Jouer("s63-arret");
        var enPlace = new DesignationVue(1, 9, 5, DesignationDuDefenseur.Pressing, null);
        PhotoDeLInstant photo = Photo(arret, 2, enPlace, null, (2, 44.0, 4.0, 0.0), (3, 40.0, 0.0, 0.0), (5, 57.5, 0.0, 0.0));
        DecisionDesJoueurs d = Decision(arret, false, ("A", 2));
        JoueurVu porteur = Vu(photo, "B", 9), a5 = Vu(photo, "A", 5);
        Assert.True(d.CouvertOuDernier(photo, a5, porteur));
        Assert.Equal(7.5, d.AccesSurSaCible(photo, a5, porteur, enPlace)!.Value.Course, 9);
        Assert.Equal(9.5, d.AccesAuPoint(photo, a5, porteur)!.Value.Course, 9);
        Assert.Equal(8.0, d.AccesAuPoint(photo, Vu(photo, "A", 3), porteur)!.Value.Course, 9);
        d.Preparer(photo, out IReadOnlyList<AnnonceDeDesignation> annonces);
        Assert.DoesNotContain(annonces, x => x.Equipe == "A");
        Assert.Equal(3, Designe(Decision(arret, true, ("A", 2)), photo));
    }

    [Fact(DisplayName = "R115 retouchée, test de sens 27, désigné en coupe (photo ; défaut 3) : porteur arrêté en (50 ; 0), B10 figé en (20 ; 10) ; A6 en (40 ; 6) : R76 lui donne « coupe_ligne » (notes : cadrage 0,3250, coupe 0,4117, pressing 0,0668), cible (39,2 ; 3,6) à 2,53 m, rang 1 sur sa cible ; K à 10,00 m. A4 en (40 ; 0), 8,00 m jusqu'à K. Retouche : pas de cas (e) ; règle du 15 : cas (e) vers A4 (programme, partie 5)")]
    public void Test27_DesigneEnCoupe()
    {
        Partie arret = Jouer("s63-arret");
        PhotoDeLInstant sansDesigne = Photo(arret, 2, null, new[] { (10, 20.0, 10.0) }, (4, 40.0, 0.0, 0.0), (6, 40.0, 6.0, 0.0));
        DecisionDesJoueurs d = Decision(arret, false, ("B", 10));
        JoueurVu porteur = Vu(sansDesigne, "B", 9), a6 = Vu(sansDesigne, "A", 6);
        NotesDuDefenseur notes = d.Noter(sansDesigne, a6, porteur);
        Assert.Equal((DesignationDuDefenseur.CoupeLigne, (int?)10), (notes.Option, notes.PartenaireX));
        Assert.Equal((0.3250, 0.4117, 0.0668), (Math.Round(notes.Cadrer, 4), Math.Round(notes.Couper!.Value, 4), Math.Round(notes.Presser, 4)));
        var enPlace = new DesignationVue(1, 9, 6, DesignationDuDefenseur.CoupeLigne, 10);
        PhotoDeLInstant photo = sansDesigne with { DesignationDeA = enPlace };
        DecisionDesJoueurs.AccesAuPointDeCadrage propre = d.AccesSurSaCible(photo, a6, porteur, enPlace)!.Value;
        Proche((39.2, 3.6), (propre.X + 52.5, -propre.Y), "Cible de coupe de A6");
        Assert.Equal(2.53, Math.Round(propre.Course, 2));
        Assert.Equal(10.0, d.AccesAuPoint(photo, a6, porteur)!.Value.Course, 9);
        Assert.Equal(8.0, d.AccesAuPoint(photo, Vu(photo, "A", 4), porteur)!.Value.Course, 9);
        d.Preparer(photo, out IReadOnlyList<AnnonceDeDesignation> annonces);
        Assert.DoesNotContain(annonces, x => x.Equipe == "A");
        Assert.Equal(4, Designe(Decision(arret, true, ("B", 10)), photo));
    }

    [Fact(DisplayName = "R115 retouchée, test de sens 28, porteur en diagonale vers la touche (photo ; cas limite 3) : B9 en (40 ; 28), 4 m/s vers le but et 4 m/s vers la touche ; J à l'arrêt en (26 ; 30) ; le porteur prolongé glisse le long de la ligne v = 34 : k = 20 pas, rencontre (30,63 ; 32,54), en deçà de u = 32,59 (arrêt complet), course 5,28 m ; règle du 15 : 18 pas, rencontre (31,41 ; 32,56), 5,99 m (programme, partie 5)")]
    public void Test28_Diagonale()
    {
        Partie arret = Jouer("s63-arret");
        PhotoDeLInstant photo = AvecPorteur(Photo(arret, 0, null, null, (3, 26.0, 30.0, 0.0)), 40.0, 28.0, -4.0, 4.0);
        JoueurVu j = Vu(photo, "A", 3), porteur = Vu(photo, "B", 9);
        DecisionDesJoueurs.AccesAuPointDeCadrage a = Decision(arret).AccesAuPoint(photo, j, porteur)!.Value;
        Assert.Equal((20L, 5.28), (a.Pas, Math.Round(a.Course, 2)));
        Proche((30.63, 32.54), (a.X + 52.5, -a.Y), "Rencontre, retouche");
        Assert.True(a.X + 52.5 < 32.59 - 0.01);
        DecisionDesJoueurs.AccesAuPointDeCadrage b = Decision(arret, sansRetouche: true).AccesAuPoint(photo, j, porteur)!.Value;
        Assert.Equal((18L, 5.99), (b.Pas, Math.Round(b.Course, 2)));
        Proche((31.41, 32.56), (b.X + 52.5, -b.Y), "Rencontre, règle du 15");
    }

    // ------------------------------------------------------------------ test de sens 31 : le défaut 1 en deux photos

    [Fact(DisplayName = "R115 retouchée, test de sens 31, le défaut 1 en deux photos : porteur constant en (50 ; 0) à 5,5 m/s vers le but ; J remonte à 4,4 m/s, u de 36 à 50, v de 1 à 9 ; photo 2 un pas plus tard, J ayant fait le premier pas de sa copie lancée. Règle du 15 : 49 positions où elle donne le rang 1 à un joueur que la copie lancée n'y met pas, et 7 qui perdent le rang 1 en un pas (premier exemple, J en (40 ; 7) : départ arrêté 7,62 m puis 8,30 m ; trajet lancé 24,66 m puis 24,28 m) ; retouche : 0 (programme, partie 5)")]
    public void Test31_LeDefaut1EnDeuxPhotos()
    {
        Partie arret = Jouer("s63-arret");
        DecisionDesJoueurs lancee = Decision(arret), du15 = Decision(arret, sansRetouche: true);
        var lecteur = new LecteurDeReglages(arret.Entree.ReglagesMoteur);
        var physique = new Jeu.Match.Agents.Physique.PhysiqueDuPas(lecteur);
        int faux = 0, bascules15 = 0, basculesLancee = 0;
        (int U, int V, double A1, double A2, double L1, double L2)? exemple = null;
        for (int u = 36; u <= 50; u++)
            for (int v = 1; v <= 9; v++)
            {
                PhotoDeLInstant ph1 = AvecPorteur(Photo(arret, 0, null, null, (3, u, v, 4.4)), 50.0, 0.0, -5.5, 0.0);
                JoueurVu j1 = Vu(ph1, "A", 3), porteur1 = Vu(ph1, "B", 9);
                double rayon = lancee.RayonDeSortie(j1);
                DecisionDesJoueurs.AccesAuPointDeCadrage? l1 = lancee.AccesAuPoint(ph1, j1, porteur1);
                if (l1 is not DecisionDesJoueurs.AccesAuPointDeCadrage m1) continue;
                DecisionDesJoueurs.AccesAuPointDeCadrage a1 = du15.AccesAuPoint(ph1, j1, porteur1)!.Value;
                var l = new CopieQuiSePose.Limites(physique.VitesseMaximale(j1), physique.AccelerationMaximale(j1), lecteur.Demander("deplacement.part_freinage"),
                    lecteur.Demander("deplacement.vitesse_arret_net"), lecteur.Demander("deplacement.part_demarrage"), 4.4);
                double x = j1.X, y = j1.Y, vx = j1.Vx, vy = j1.Vy;
                CopieQuiSePose.Pas(l, 52.5, 34.0, ref x, ref y, ref vx, ref vy, m1.X, m1.Y);
                PhotoDeLInstant ph2 = AvecPorteur(ph1, 50.0 - 0.55, 0.0, -5.5, 0.0);
                ph2 = ph2 with { Joueurs = ph2.Joueurs.Select(q => q.Equipe == "A" ? q with { X = x, Y = y, Vx = vx, Vy = vy } : q).ToArray() };
                JoueurVu j2 = Vu(ph2, "A", 3), porteur2 = Vu(ph2, "B", 9);
                DecisionDesJoueurs.AccesAuPointDeCadrage a2 = du15.AccesAuPoint(ph2, j2, porteur2)!.Value;
                DecisionDesJoueurs.AccesAuPointDeCadrage? l2 = lancee.AccesAuPoint(ph2, j2, porteur2);
                bool r15_1 = a1.Course <= rayon, r15_2 = a2.Course <= rayon;
                bool rl_1 = m1.Course <= rayon * (1.0 + 1e-9), rl_2 = l2 is DecisionDesJoueurs.AccesAuPointDeCadrage m2 && m2.Course <= rayon * (1.0 + 1e-9);
                if (r15_1 && !rl_1) faux++;
                if (r15_1 && !r15_2)
                {
                    bascules15++;
                    exemple ??= (u, v, a1.Course, a2.Course, m1.Course, l2?.Course ?? double.NaN);
                }
                if (rl_1 && !rl_2) basculesLancee++;
            }
        Assert.Equal(49, faux);
        Assert.Equal(7, bascules15);
        Assert.Equal(0, basculesLancee);
        Assert.Equal((40, 7), (exemple!.Value.U, exemple.Value.V));
        Assert.Equal((7.62, 8.30, 24.66, 24.28), (Math.Round(exemple.Value.A1, 2), Math.Round(exemple.Value.A2, 2), Math.Round(exemple.Value.L1, 2), Math.Round(exemple.Value.L2, 2)));
    }

    // ------------------------------------------------------------------ test de sens 29 : S64

    [Fact(DisplayName = "R115 retouchée, test de sens 29, S64 « va-et-vient » (porteur à 5,5 m/s constants pendant 40 pas ; A4 libéré au pas 6 à 4,4 m/s ; sans tacle possible) : retouche allumée, 0 aller-retour et test 23 à 0 ; suite relevée sur le moteur (le programme n'en donne pas) : A3 au pas 1 (rang 2), gardé au pas 6, personne au pas 11, A4 aux pas 16, 21, 26 (rang 2), personne aux pas 31 et 36 : A4, qui remonte dans le mauvais sens, n'est jamais de rang 1")]
    public void Test29_S64_Retouche()
    {
        Partie p = Jouer("s64");
        SansTaclePossible(p);
        (long, int?)[] attendues = { (1, 3), (6, 3), (11, null), (16, 4), (21, 4), (26, 4), (31, null), (36, null) };
        Assert.True(attendues.SequenceEqual(p.Designations()), "Désignations obtenues : " + Liste(p.Designations()));
        CompteursDeLaDesignation c = p.Moteur.CompteursDeLaDesignation!;
        Assert.Equal((0L, 0L), (c.AllersRetours[0], c.PasIllogiques[0]));
        // A4 est libre à partir du pas 6, lancé à 4,4 m/s (cas limite 12, demande (i)) : sa vitesse dans la photo du pas 5.
        Assert.Equal(4.4, Vu(p.Photos[5], "A", 4).Vx, 9);
        Assert.Equal(35.2, Vu(p.Photos[5], "A", 4).X + 52.5, 9);
        Assert.NotEqual(35.2, Vu(p.Photos[6], "A", 4).X + 52.5, 3);
    }

    [Fact(DisplayName = "R115, test de sens 29, S64 « regle-du-15 » (retouche éteinte par la clé « regles_eteintes ») : la trace du programme (TRACE S64 (33 ; 6)) : A3 au pas 1, A4 au pas 6 (jugé à l'arrêt : course 6,00 m, rang 1, alors qu'il remonte), personne au pas 11 (course 9,03 m : il a perdu le rang 1 en freinant), A4 au pas 16 (rang 2), personne au pas 31. Pas d'aller-retour au sens strict : l'ÉCART du programme est gardé (décision du CEO), la scène sert de trace du flottement ; le test 31 est la preuve du défaut. Même empreinte que s64 jouée avec SansRetoucheDuVaEtVient")]
    public void Test29_S64_RegleDu15()
    {
        Partie p = Jouer("s64-regle-du-15");
        SansTaclePossible(p);
        (long, int?)[] attendues = { (1, 3), (6, 4), (11, null), (16, 4), (21, 4), (26, 4), (31, null), (36, null) };
        Assert.True(attendues.SequenceEqual(p.Designations()), "Désignations obtenues : " + Liste(p.Designations()));
        DecisionDesJoueurs du15 = Decision(p, sansRetouche: true, ("A", 4));
        double[] attenduesA4 = { 6.00, 6.03, 6.19, 6.74, 7.57, 9.03 };
        for (int i = 0; i < 6; i++)
        {
            PhotoDeLInstant ph = p.Photos[5 + i];
            Assert.Equal(attenduesA4[i], Math.Round(du15.AccesAuPoint(ph, Vu(ph, "A", 4), Vu(ph, "B", 9))!.Value.Course, 2));
        }
        Assert.Equal(0L, p.Moteur.CompteursDeLaDesignation!.AllersRetours[0]);
        Assert.Equal(p.Empreinte, Jouer("s64", sansRetouche: true).Empreinte);
        Assert.False(p.Moteur.CompteursDeLaDesignation!.RetoucheDuVaEtVient);
    }

    // ------------------------------------------------------------------ l'interrupteur

    private static Valeur References(string fichier) => Valeur.LireJson(File.ReadAllText(Depot.Chemin("tests", "references", fichier)));

    [Fact(DisplayName = "Interrupteur de la retouche (hors du fichier de réglages), situations : avec MoteurAgents.SansRetoucheDuVaEtVient, les 126 situations d'avant la retouche retrouvent l'empreinte de R115 du 15 (tests/references/empreintes-avant-retouche.json, relevées avant le code, graine 1) ; le jeu ne règle jamais l'interrupteur ; la clé « regles_eteintes » accepte « retouche_du_va_et_vient » (même nom dans Données et dans le moteur)")]
    public void Interrupteur_Situations()
    {
        Assert.False(new MoteurAgents(Moteurs.ReglagesTactiquesNonLus).SansRetoucheDuVaEtVient);
        Assert.Equal(LectureDesSituations.ReglesQuOnPeutEteindre, MoteurAgents.ReglesQuOnPeutEteindre);
        Assert.Contains("retouche_du_va_et_vient", MoteurAgents.ReglesQuOnPeutEteindre);
        Valeur situations = References("empreintes-avant-retouche.json").Chercher("situations")!;
        Assert.Equal(126, situations.Champs.Count);
        var ecarts = new List<string>();
        foreach (Champ c in situations.Champs)
        {
            string obtenue = Jouer(c.Nom, sansRetouche: true).Empreinte;
            if (obtenue != c.Valeur.EnTexte()) ecarts.Add($"{c.Nom} : {c.Valeur.EnTexte()} attendue, {obtenue} obtenue");
        }
        Assert.True(ecarts.Count == 0, "Situations changées avec la retouche éteinte : " + string.Join(" ; ", ecarts));
    }

    [Theory(DisplayName = "Interrupteur de la retouche, matchs : éteinte, les graines 1, 42, 43, 2026 et 18 retrouvent l'empreinte de R115 du 15 (b318.a678.e3f9 pour la 42, 8708.c627.e00f pour la 18) ; avec SansAccesAuPointDeCadrage en plus, celle d'avant R115 (5f64.729b.7f25, f75c.e36f.bc40) ; allumée, une autre empreinte")]
    [InlineData(1L)]
    [InlineData(42L)]
    [InlineData(43L)]
    [InlineData(2026L)]
    [InlineData(18L)]
    public void Interrupteur_Matchs(long graine)
    {
        string g = graine.ToString(Invariant);
        string du15 = References("empreintes-avant-retouche.json").Chercher("graines")!.Chercher(g)!.EnTexte();
        string avantR115 = References("empreintes-avant-cadrage.json").Chercher("graines")!.Chercher(g)!.EnTexte();
        if (graine == 42) Assert.Equal(("b318.a678.e3f9", "5f64.729b.7f25"), (du15, avantR115));
        if (graine == 18) Assert.Equal(("8708.c627.e00f", "f75c.e36f.bc40"), (du15, avantR115));
        EntreeDuMatch entree = PreparationDuMatch.Preparer(Depot.Racine, "agents", "base").Entree(graine, false);
        Assert.Equal(du15, ((Fin)JournalDuMatch.Jouer(Moteur(sansRetouche: true), entree).Last().Ligne).Empreinte);
        Assert.Equal(avantR115, ((Fin)JournalDuMatch.Jouer(Moteur(sansRetouche: true, sansAcces: true), entree).Last().Ligne).Empreinte);
        Assert.NotEqual(du15, ((Fin)JournalDuMatch.Jouer(Moteur(), entree).Last().Ligne).Empreinte);
    }

    // ------------------------------------------------------------------ test 23 et compteurs (h), (i), (j) sur un match

    [Theory(DisplayName = "R115 retouchée, test de sens 23 et compteurs (h), (i), (j) sur un match entier : 0 pas où le désigné en place depuis un pas d'avant n'est pas de rang 1 (sur sa cible) alors qu'un autre l'est ; les pas où une désignation du pas donne une option dont la cible est hors du rayon (cas limite de la retouche, « rare ») sont comptés à part, sans seuil ; chaque aller-retour est rangé dans une seule classe du test du porteur figé et détaillé une fois ; les changements de désigné sont la somme de leurs causes")]
    [InlineData(42L)]
    [InlineData(18L)]
    public void Test23_EtCompteurs(long graine)
    {
        EntreeDuMatch entree = PreparationDuMatch.Preparer(Depot.Racine, "agents", "base").Entree(graine, false);
        MoteurAgents moteur = Moteur();
        _ = JournalDuMatch.Jouer(moteur, entree).Last();
        CompteursDeLaDesignation c = moteur.CompteursDeLaDesignation!;
        Assert.True(c.RetoucheDuVaEtVient);
        Assert.Equal((0L, 0L), (c.PasIllogiques[0], c.PasIllogiques[1]));
        long allers = CompteursDeLaDesignation.Match(c.AllersRetours);
        Assert.Equal(allers, CompteursDeLaDesignation.Match(c.AllersRetoursPorteur) + CompteursDeLaDesignation.Match(c.AllersRetoursCible) + CompteursDeLaDesignation.Match(c.AllersRetoursCourse));
        Assert.Equal(allers, c.Details.Count);
        Assert.All(c.Details, a => Assert.Contains(a.Classe, new[] { "porteur", "cible", "course" }));
        Assert.True(c.Changements(0) + c.Changements(1) >= allers);
        Assert.True(CompteursDeLaDesignation.Match(c.PasAvecUnDesigne) > 1000);
    }

    // ------------------------------------------------------------------ la clé « puis_libre » (demande (i))

    private static string S64Ecrite(string racine, string ancien, string nouveau)
    {
        string chemin = Path.Combine(racine, "donnees", "situations", "s64.json");
        string texte = File.ReadAllText(chemin);
        Assert.Contains(ancien, texte);
        File.WriteAllText(chemin, texte.Replace(ancien, nouveau));
        return racine;
    }

    [Fact(DisplayName = "Situations, clé facultative « puis_libre » d'un déplacement (S64), même nom dans Données et dans le moteur : sur le ballon, ou sans pas de déplacement (du_pas = au_pas), elle est refusée en français avec un exemple ; l'exemple est celui de S64, accepté tel quel ; false ou absente, le joueur reste déplacé jusqu'au bout (comme avant)")]
    public void PuisLibre_LesErreurs()
    {
        Assert.Equal(LectureDesSituations.ClePuisLibre, ImpositionsDeLaSituation.ClePuisLibre);
        const string ancien = "\"du_pas\": 1,\n      \"au_pas\": 6,";
        ErreurDeDonnees e1 = Assert.Throws<ErreurDeDonnees>(() =>
            new DonneesDuJeu(S64Ecrite(Depot.CopieDesDonnees(), ancien, "\"du_pas\": 6,\n      \"au_pas\": 6,")).LireSituation("s64"));
        Assert.Contains("puis_libre", e1.Message);
        Assert.Contains("Exemple : \"du_pas\": 1, \"au_pas\": 6, \"puis_libre\": true", e1.Message);
        ErreurDeDonnees e2 = Assert.Throws<ErreurDeDonnees>(() =>
            new DonneesDuJeu(S64Ecrite(Depot.CopieDesDonnees(), "\"qui\": {\n        \"equipe\": \"B\",\n        \"numero\": 9\n      },\n      \"du_pas\": 1,\n      \"au_pas\": 40,",
                "\"qui\": \"ballon\",\n      \"du_pas\": 1,\n      \"au_pas\": 40,\n      \"puis_libre\": true,")).LireSituation("s64"));
        Assert.Contains("Seul un joueur", e2.Message);
        Assert.Contains("Exemple : \"puis_libre\": true", e2.Message);
        // L'exemple, tel quel : c'est le déplacement de A4 dans S64 (du_pas 1, au_pas 6, puis_libre vrai), lu sans erreur.
        Assert.Equal("true", new DonneesDuJeu(Depot.Racine).LireSituation("s64").Depart.Chercher("deplacements")!.Elements[0].Chercher("puis_libre")!.EnJson());
        // false : A4 reste déplacé, posé en (35,2 ; 6) jusqu'au bout.
        string racine = S64Ecrite(Depot.CopieDesDonnees(), "\"puis_libre\": true", "\"puis_libre\": false");
        var donnees = new DonneesDuJeu(racine);
        MoteurAgents m = Moteur();
        Trame fin = JournalDuMatch.Jouer(m, CommandeSituation.Entree(donnees, m, donnees.LireSituation("s64"), 1)).Select(l => l.Ligne).OfType<Trame>().Last();
        JoueurDeTrame a4 = fin.JoueursA.Single(j => j.Numero == 4);
        Assert.Equal((35.2, 6.0), (Math.Round((a4.Position.X + 5250) / 100.0, 2), Math.Round(-a4.Position.Y / 100.0, 2)));
    }
}
