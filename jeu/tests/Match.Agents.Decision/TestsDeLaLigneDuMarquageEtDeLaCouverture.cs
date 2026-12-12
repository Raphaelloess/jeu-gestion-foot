using Jeu.Commande;
using Jeu.Commande.Commandes;
using Jeu.Donnees;
using Jeu.Match.Agents;
using Jeu.Match.Agents.Decision;
using Jeu.Match.Agents.Etat;
using Jeu.Match.Agents.Physique;
using Jeu.Match.Contrat;
using Jeu.Noyau;
using Xunit;

namespace Jeu.Tests.Decision;

/// <summary>
/// Tâche 2.2b : la ligne s'aligne, on marque, on couvre (spécification, section J, R77, R78, R79 et leurs
/// précisions du 2026-12-11 ; R29 pour l'ordre et le motif). Les valeurs attendues sont celles de la
/// spécification (mises en place de S36, S37, S38 ; exemple 3, point 4) et du programme
/// specs/moteur-de-match/calculs/defense-sortie.txt, section 7, jamais des valeurs relevées sur le moteur.
/// Les positions se lisent sur les trames, au centimètre : les tests acceptent 0,01 m. Chaque test de
/// situation donne aussi ce qu'on verrait SANS la règle : il échoue si on la retire.
/// </summary>
public class TestsDeLaLigneDuMarquageEtDeLaCouverture
{
    private const double Tolerance = 0.01;

    private sealed record Partie(EntreeDuMatch Entree, List<LigneDuJournal> Lignes, SortedDictionary<long, PhotoDeLInstant> Photos)
    {
        public Trame[] Trames => Lignes.OfType<Trame>().ToArray();
        public PhotoDeLInstant AuDebutDu(long pas) => Photos[pas - 1];
        public string Empreinte => ((Fin)Lignes[^1]).Empreinte;
    }

    private static Partie Jouer(string situation, string? racine = null, long graine = 1)
    {
        var donnees = new DonneesDuJeu(racine ?? Depot.Racine);
        EntreeDuMatch entree = CommandeSituation.Entree(donnees, new MoteurAgents(Moteurs.ReglagesTactiquesNonLus), donnees.LireSituation(situation), graine);
        var photos = new SortedDictionary<long, PhotoDeLInstant>();
        var moteur = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus, null, p => { photos[p.Pas] = p; return null!; });
        return new Partie(entree, JournalDuMatch.Jouer(moteur, entree).Select(l => l.Ligne).ToList(), photos);
    }

    private static JoueurDeTrame J(Trame t, string equipe, int numero) => (equipe == "A" ? t.JoueursA : t.JoueursB).Single(j => j.Numero == numero);

    private static string Motif(Trame t, string equipe, int numero) => J(t, equipe, numero).ChampsAjoutes[0].Valeur.EnJson().Trim('"');

    /// <summary>La position d'un joueur dans le repère de l'équipe A (u = x + 52,5 ; v = −y), en mètres.</summary>
    private static (double U, double V) UV(Trame t, string equipe, int numero)
    {
        PointCm p = J(t, equipe, numero).Position;
        return ((p.X + 5250) / 100.0, -p.Y / 100.0);
    }

    private static void Proche(double attendu, double obtenu, string quoi) =>
        Assert.True(Math.Abs(attendu - obtenu) <= Tolerance, $"{quoi} : attendu {attendu}, obtenu {obtenu} (à 0,01 près).");

    /// <summary>Le premier pas à partir duquel le joueur ne bouge plus jusqu'à la fin.</summary>
    private static long PoseAuPas(Trame[] t, string equipe, int numero)
    {
        PointCm fin = J(t[^1], equipe, numero).Position;
        int k = t.Length - 1;
        while (k > 0 && J(t[k - 1], equipe, numero).Position == fin) k--;
        return t[k].Pas;
    }

    private static Evenement[] Anomalies(Partie p) => p.Lignes.OfType<Evenement>().Where(e => e.Genre == PhysiqueDuPas.GenreAnomalie).ToArray();

    /// <summary>Un joueur figé de plus, écrit dans une copie de s36 (repère de l'équipe A).</summary>
    private static string S36Avec(params (string Equipe, int Numero, double U, double V)[] figes)
    {
        string racine = Depot.CopieDesDonnees();
        string ajout = string.Concat(figes.Select(f => FormattableString.Invariant(
            $"{{ \"equipe\": \"{f.Equipe}\", \"numero\": {f.Numero}, \"statut\": \"fige\", \"position\": [{f.U}, {f.V}], \"poste\": null, \"vitesse\": [0, 0],\n      \"cible\": null, \"allure\": null, \"geste\": null, \"attributs\": {{}} }},\n    ")));
        Depot.Remplacer(racine, "donnees/situations/s36.json", "{ \"equipe\": \"B\", \"numero\": 7,", ajout + "{ \"equipe\": \"B\", \"numero\": 7,");
        return racine;
    }

    /// <summary>R78 à la main : le point M à « marquage.distance » (2 m) de X vers le centre du but (0 ; 0), et T + k × (M − T) en v seulement.</summary>
    private static double VMarque(double tv, double xu, double xv, double k)
    {
        double d = Math.Sqrt(xu * xu + xv * xv);
        double mv = xv - xv * 2.0 / d;
        return tv + k * (mv - tv);
    }

    // ------------------------------------------------------------------ R77 : S36

    [Fact(DisplayName = "R77, S36 : les numéros 2, 3, 4 et 5 à u = 32,875 (le meneur, le 2, et les centraux alignés sur lui ; sans R77 les centraux seraient à 29,875) ; motif « placement » pour le meneur et pour le 5, déjà à sa hauteur, « alignement » pour le 3 et le 4 ; aucune anomalie")]
    public void R77_S36()
    {
        Partie p = Jouer("s36");
        Trame[] t = p.Trames;
        foreach (int n in new[] { 2, 3, 4, 5 })
            for (int k = 0; k < t.Length; k++) Proche(32.875, UV(t[k], "A", n).U, $"A{n}, u, pas {k}");
        // Sans R77, le 3 et le 4 seraient 3 m plus bas : le test échoue si l'on retire la règle.
        Assert.All(new[] { 3, 4 }, n => Assert.True(Math.Abs(UV(t[^1], "A", n).U - 29.875) > 1.0));
        Assert.All(Enumerable.Range(1, t.Length - 1), k =>
        {
            Assert.Equal("placement", Motif(t[k], "A", 2));
            Assert.Equal("alignement", Motif(t[k], "A", 3));
            Assert.Equal("alignement", Motif(t[k], "A", 4));
            // R29 : « la dernière correction qui a RÉELLEMENT déplacé la cible » ; le 5, latéral, est déjà à la hauteur du meneur.
            Assert.Equal("placement", Motif(t[k], "A", 5));
        });
        Assert.Empty(Anomalies(p));
    }

    [Fact(DisplayName = "R77, exemple 3, point 4 (sans fichier de situation) : bloc.hauteur au cran 5, ballon adverse en (65,625 ; 0) ; la ligne est à 47,99 au cran 1 de compacité, à 53,51 au cran 5 ; longueur du bloc (attaquants − ligne) : 32,50 m et 17,50 m")]
    public void R77_Exemple3()
    {
        PhotoDeLInstant photo = Jouer("s36").AuDebutDu(1);
        // Le porteur B7 et le ballon en (65,625 ; 0) dans le repère de A, qui défend.
        double x = 65.625 - 52.5;
        photo = photo with
        {
            Ballon = photo.Ballon with { X = x, Y = 0.0 },
            Joueurs = photo.Joueurs.Select(j => j.Equipe == "B" ? j with { X = x, Y = 0.0 } : j).ToArray(),
        };
        foreach ((int cran, double ligne, double longueur) in new[] { (1, 47.99, 32.50), (5, 53.51, 17.50) })
        {
            string racine = Depot.CopieDesDonnees();
            Depot.Remplacer(racine, "donnees/tactiques/base-442.json", "\"bloc\": { \"hauteur\": 3, \"hauteur_ligne\": 3, \"compacite\": 3,",
                $"\"bloc\": {{ \"hauteur\": 5, \"hauteur_ligne\": 3, \"compacite\": {cran},");
            var donnees = new DonneesDuJeu(racine);
            ReglagesLus lus = donnees.LireReglages("agents", NomsDesReglages.Tous);
            var decision = new DecisionDesJoueurs(new LecteurDeReglages(new ReglagesDuMoteur(lus.Valeurs.Select(v => new KeyValuePair<string, double>(v.Nom, v.Valeur)))),
                105.0, 68.0, new[] { new EquipeDeDecision("A", donnees.LireTactique("base-442").Reglages), new EquipeDeDecision("B", donnees.LireTactique("base-442").Reglages) },
                Array.Empty<PosteImpose>());
            IReadOnlyList<(double X, double Y)?> visees = decision.PositionsVisees(photo);
            double U(int numero) => visees[photo.Joueurs.ToList().FindIndex(j => j.Equipe == "A" && j.Numero == numero)]!.Value.X + 52.5;
            foreach (int n in new[] { 2, 3, 4, 5 }) Proche(ligne, U(n), $"cran {cran}, A{n}");
            Proche(longueur, U(10) - U(2), $"cran {cran}, longueur du bloc");
        }
    }

    // ------------------------------------------------------------------ R78 : S37

    [Fact(DisplayName = "R78, S37 : au cran 1 de serrage_marquage, k = 0 : A7 reste en (40 ; 0), motif « placement » ; au cran 5, k = 0,6 : A7 se pose en (37,01 ; 2,27) au pas 16, motif « marquage » (sans R78 il resterait en (40 ; 0)) ; le curseur change le comportement à graine égale")]
    public void R78_S37()
    {
        Partie p1 = Jouer("s37-serrage-1");
        Trame[] t1 = p1.Trames;
        Assert.All(t1, t => Assert.Equal((40.0, 0.0), UV(t, "A", 7)));
        Assert.All(t1.Skip(1), t => Assert.Equal("placement", Motif(t, "A", 7)));

        Partie p5 = Jouer("s37-serrage-5");
        Trame[] t5 = p5.Trames;
        (double u, double v) = UV(t5[^1], "A", 7);
        Proche(37.01, u, "cran 5, u");
        Proche(2.27, v, "cran 5, v");
        Assert.Equal(16L, PoseAuPas(t5, "A", 7));
        Assert.All(t5.Skip(1), t => Assert.Equal("marquage", Motif(t, "A", 7)));
        Assert.NotEqual(p1.Empreinte, p5.Empreinte);
        Assert.Empty(Anomalies(p1));
        Assert.Empty(Anomalies(p5));
    }

    [Fact(DisplayName = "R78 : au-delà de marquage.rayon (8 m) de la place visée, pas de marquage : B10 à 8,5 m de (40 ; 0), A7 reste, motif « placement »")]
    public void R78_HorsDuRayon()
    {
        string racine = Depot.CopieDesDonnees();
        Depot.Remplacer(racine, "donnees/situations/s37-serrage-5.json", "\"position\": [\n        37,\n        4\n      ]", "\"position\": [\n        31.5,\n        0\n      ]");
        Trame[] t = Jouer("s37-serrage-5", racine).Trames;
        Assert.Equal((40.0, 0.0), UV(t[^1], "A", 7));
        Assert.Equal("placement", Motif(t[^1], "A", 7));
    }

    // ------------------------------------------------------------------ R29 : l'ordre et le motif

    [Fact(DisplayName = "R29, R77, R78 : un membre de la ligne que le marquage décale porte « marquage » ; il garde le u du meneur (32,875), seul son v change ; les autres membres gardent « alignement » ou « placement »")]
    public void R29_LeMarquageApresLAlignement()
    {
        // B10 figé en (34 ; 9), à 3,2 m de la place du 3 (32,875 ; 6). Cran 3 de serrage_marquage : k = 0,3.
        Partie p = Jouer("s36", S36Avec(("B", 10, 34.0, 9.0)));
        Trame[] t = p.Trames;
        (double u3, double v3) = UV(t[^1], "A", 3);
        Proche(32.875, u3, "A3, u (la ligne reste alignée)");
        Proche(VMarque(6.0, 34.0, 9.0, 0.3), v3, "A3, v");
        Assert.True(Math.Abs(v3 - 6.0) > 0.5, "Sans R78, le 3 resterait en v = 6.");
        Assert.Equal("marquage", Motif(t[^1], "A", 3));
        Assert.Equal("alignement", Motif(t[^1], "A", 4));
        Assert.Equal("placement", Motif(t[^1], "A", 2));
        Assert.Empty(Anomalies(p));
    }

    [Fact(DisplayName = "R78 (précision) : deux joueurs peuvent marquer le même adversaire ; B10 figé en (34 ; 0), entre les centraux 3 et 4 : les deux portent « marquage » et se rapprochent de lui en v, symétriquement")]
    public void R78_DeuxMarqueursPourUnAdversaire()
    {
        Trame[] t = Jouer("s36", S36Avec(("B", 10, 34.0, 0.0))).Trames;
        (double u3, double v3) = UV(t[^1], "A", 3);
        (double u4, double v4) = UV(t[^1], "A", 4);
        Assert.Equal(("marquage", "marquage"), (Motif(t[^1], "A", 3), Motif(t[^1], "A", 4)));
        Proche(VMarque(6.0, 34.0, 0.0, 0.3), v3, "A3, v");
        Proche(VMarque(-6.0, 34.0, 0.0, 0.3), v4, "A4, v");
        Proche(-v3, v4, "symétrie");
        Proche(32.875, u3, "A3, u");
        Proche(32.875, u4, "A4, u");
    }

    // ------------------------------------------------------------------ R79 : S38

    [Fact(DisplayName = "R79, S38 : A7 cadre et se pose en (43 ; 0) au pas 14, motif « cadrage » ; A8 couvre la place quittée : posé en (40 ; −5) au pas 18, motif « couverture » (sans R79, il resterait en (40 ; −10))")]
    public void R79_S38()
    {
        Partie p = Jouer("s38");
        Trame[] t = p.Trames;
        Assert.Equal((43.0, 0.0), UV(t[^1], "A", 7));
        Assert.Equal(14L, PoseAuPas(t, "A", 7));
        Assert.All(t.Skip(1), x => Assert.Equal("cadrage", Motif(x, "A", 7)));
        Assert.Equal((40.0, -5.0), UV(t[^1], "A", 8));
        Assert.Equal(18L, PoseAuPas(t, "A", 8));
        Assert.All(t.Skip(1), x => Assert.Equal("couverture", Motif(x, "A", 8)));
        Assert.Empty(Anomalies(p));
    }

    /// <summary>La Décision de S38 telle que la boucle la construit : A7 et A8 postés, B9 figé.</summary>
    private static DecisionDesJoueurs DecisionDeS38(EntreeDuMatch entree) =>
        new(new LecteurDeReglages(entree.ReglagesMoteur), 105.0, 68.0,
            new[] { new EquipeDeDecision("A", entree.Equipes.A.Tactique), new EquipeDeDecision("B", entree.Equipes.B.Tactique) },
            new[] { new PosteImpose("A", 7, -12.5, 0.0), new PosteImpose("A", 8, -12.5, 10.0) }, new[] { ("B", 9) });

    private static string MotifDecide(DecisionDesJoueurs d, PhotoDeLInstant photo, int numero) =>
        d.Decider(photo, photo.Joueurs.Single(j => j.Equipe == "A" && j.Numero == numero), Hasard.Flux(1, "decision")).Deplacement.Motif!;

    [Fact(DisplayName = "R66, R77 à R79 (précision) : pendant un ballon mort, aucune couverture (ni défenseur désigné) ; le marquage et l'alignement, eux, s'appliquent")]
    public void BallonMort_AucuneCouverture()
    {
        Partie p = Jouer("s38");
        PhotoDeLInstant photo = p.AuDebutDu(5);
        Assert.Equal(("cadrage", "couverture"), (MotifDecide(DecisionDeS38(p.Entree), photo, 7), MotifDecide(DecisionDeS38(p.Entree), photo, 8)));

        // La même photo, ballon mort, remise à B au même endroit : plus de désignation, donc plus de couverture ni de
        // cadrage. B9 ne tient plus le ballon : ce n'est plus « le porteur », et A7, qui l'a à 5 m de sa place, le marque (R78).
        PhotoDeLInstant mort = photo with
        {
            Ballon = photo.Ballon with { Etat = BallonSurLeTerrain.Mort, EquipeDuPorteur = null, NumeroDuPorteur = null },
            RemiseAttendue = new RemiseVue("touche", "B", photo.Ballon.X, photo.Ballon.Y, photo.Pas, null),
        };
        DecisionDesJoueurs d = DecisionDeS38(p.Entree);
        Assert.Equal(("marquage", "placement"), (MotifDecide(d, mort, 7), MotifDecide(d, mort, 8)));

        // S37 au cran 5, ballon mort : A7 marque toujours B10 (R78 s'applique).
        Partie s37 = Jouer("s37-serrage-5");
        PhotoDeLInstant p37 = s37.AuDebutDu(5);
        PhotoDeLInstant mort37 = p37 with
        {
            Ballon = p37.Ballon with { Etat = BallonSurLeTerrain.Mort, EquipeDuPorteur = null, NumeroDuPorteur = null },
            RemiseAttendue = new RemiseVue("touche", "B", p37.Ballon.X, p37.Ballon.Y, p37.Pas, null),
        };
        var d37 = new DecisionDesJoueurs(new LecteurDeReglages(s37.Entree.ReglagesMoteur), 105.0, 68.0,
            new[] { new EquipeDeDecision("A", s37.Entree.Equipes.A.Tactique), new EquipeDeDecision("B", s37.Entree.Equipes.B.Tactique) },
            new[] { new PosteImpose("A", 7, -12.5, 0.0) }, new[] { ("B", 8), ("B", 10) });
        Assert.Equal("marquage", MotifDecide(d37, mort37, 7));
    }
}
