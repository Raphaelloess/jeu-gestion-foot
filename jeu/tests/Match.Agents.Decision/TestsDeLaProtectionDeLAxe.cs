using System.Globalization;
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
/// Tâche « protéger l'axe et le but » (spécification, section J, R97 à R101, 2026-12-13, avec les décisions des
/// tours 2 et 3). Les valeurs attendues sont celles de la spécification (S49, S50 et ses variantes, S51) et de la
/// sortie du programme specs/moteur-de-match/calculs/proteger_axe-sortie.txt (qui fait foi), jamais des valeurs
/// relevées sur le moteur. Les positions jouées se lisent sur les trames, au centimètre : 0,01 m accepté. Les
/// cibles se lisent sur la Décision, avec la même tolérance (le programme écrit au centimètre).
/// Dans tout ce fichier, les positions sont dans le repère de l'équipe A, qui défend le but en u = 0.
/// </summary>
public class TestsDeLaProtectionDeLAxe
{
    private const double Tolerance = 0.01;

    private sealed record Partie(EntreeDuMatch Entree, List<LigneDuJournal> Lignes, SortedDictionary<long, PhotoDeLInstant> Photos)
    {
        public Trame[] Trames => Lignes.OfType<Trame>().ToArray();
        public string Empreinte => ((Fin)Lignes[^1]).Empreinte;
    }

    private static MoteurAgents Moteur() => new(Moteurs.ReglagesTactiquesNonLus);

    private static Partie Jouer(string situation, string? racine = null, bool sansAxe = false)
    {
        var donnees = new DonneesDuJeu(racine ?? Depot.Racine);
        EntreeDuMatch entree = CommandeSituation.Entree(donnees, Moteur(), donnees.LireSituation(situation), 1);
        var photos = new SortedDictionary<long, PhotoDeLInstant>();
        var moteur = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus, null, p => { photos[p.Pas] = p; return null!; }) { SansProtectionDeLAxe = sansAxe };
        return new Partie(entree, JournalDuMatch.Jouer(moteur, entree).Select(l => l.Ligne).ToList(), photos);
    }

    private static JoueurDeTrame J(Trame t, string equipe, int numero) => (equipe == "A" ? t.JoueursA : t.JoueursB).Single(j => j.Numero == numero);

    private static string Motif(Trame t, string equipe, int numero) => J(t, equipe, numero).ChampsAjoutes[0].Valeur.EnJson().Trim('"');

    private static (double U, double V) UV(Trame t, string equipe, int numero)
    {
        PointCm p = J(t, equipe, numero).Position;
        return ((p.X + 5250) / 100.0, -p.Y / 100.0);
    }

    private static void Proche((double U, double V) attendu, (double U, double V) obtenu, string quoi) =>
        Assert.True(Math.Abs(attendu.U - obtenu.U) <= Tolerance && Math.Abs(attendu.V - obtenu.V) <= Tolerance,
            $"{quoi} : attendu ({attendu.U} ; {attendu.V}), obtenu ({obtenu.U} ; {obtenu.V}) (à 0,01 près).");

    /// <summary>Le premier pas à partir duquel le joueur ne bouge plus jusqu'à la fin.</summary>
    private static long PoseAuPas(Trame[] t, string equipe, int numero)
    {
        PointCm fin = J(t[^1], equipe, numero).Position;
        int k = t.Length - 1;
        while (k > 0 && J(t[k - 1], equipe, numero).Position == fin) k--;
        return t[k].Pas;
    }

    /// <summary>Comme DansLeTriangle de LePorteurDecide.cs : triangle tireur – deux poteaux (0 ; ±3,66), bords compris.</summary>
    private static bool DansLeTriangle((double U, double V) p, (double U, double V) tireur)
    {
        (double U, double V) a = tireur, b = (0.0, -3.66), c = (0.0, 3.66);
        double d1 = (p.U - b.U) * (a.V - b.V) - (a.U - b.U) * (p.V - b.V);
        double d2 = (p.U - c.U) * (b.V - c.V) - (b.U - c.U) * (p.V - c.V);
        double d3 = (p.U - a.U) * (c.V - a.V) - (c.U - a.U) * (p.V - a.V);
        bool negatif = d1 < 0.0 || d2 < 0.0 || d3 < 0.0, positif = d1 > 0.0 || d2 > 0.0 || d3 > 0.0;
        return !(negatif && positif);
    }

    private static Evenement[] Anomalies(Partie p) => p.Lignes.OfType<Evenement>().Where(e => e.Genre == PhysiqueDuPas.GenreAnomalie).ToArray();

    // ------------------------------------------------------------------ une scène écrite par le test

    /// <summary>Un joueur d'une scène : posté (il décide) ou figé, à la position (U ; V) du repère de A.</summary>
    private sealed record Pose(string Equipe, int Numero, double U, double V, bool Fige = false);

    private static string F(double x) => x.ToString("R", CultureInfo.InvariantCulture);

    /// <summary>
    /// Écrit une situation dans une copie des données et la joue. Le premier joueur figé de l'équipe « porteur » tient
    /// le ballon. « reglages » : la clé « reglages » du fichier (valeurs du moteur changées pour cette scène).
    /// </summary>
    private sealed record Scene(Partie Partie, Pose[] Joueurs)
    {
        public PhotoDeLInstant Photo => Partie.Photos[0];

        /// <summary>La Décision telle que la boucle la construit pour cette scène.</summary>
        public DecisionDesJoueurs Decision(bool sansAxe = false) =>
            new(new LecteurDeReglages(Partie.Entree.ReglagesMoteur), 105.0, 68.0,
                new[] { new EquipeDeDecision("A", Partie.Entree.Equipes.A.Tactique), new EquipeDeDecision("B", Partie.Entree.Equipes.B.Tactique) },
                Joueurs.Where(j => !j.Fige).Select(j => new PosteImpose(j.Equipe, j.Numero, j.U - 52.5, -j.V)).ToArray(),
                Joueurs.Where(j => j.Fige).Select(j => (j.Equipe, j.Numero)).ToArray()) { SansProtectionDeLAxe = sansAxe };

        /// <summary>La cible et le motif d'un joueur sur une photo, dans le repère de A.</summary>
        public ((double U, double V) Cible, string Motif) Vise(string equipe, int numero, PhotoDeLInstant? photo = null, bool sansAxe = false)
        {
            PhotoDeLInstant p = photo ?? Photo;
            Deplacement d = Decision(sansAxe).Decider(p, p.Joueurs.Single(j => j.Equipe == equipe && j.Numero == numero), Hasard.Flux(1, "decision")).Deplacement;
            return ((d.CibleX + 52.5, -d.CibleY), d.Motif!);
        }
    }

    private static int _numeroDeScene;

    private static Scene Jouer(Pose[] joueurs, string tactiqueA = "base-442-pressing-1", string tactiqueB = "base-442", string porteur = "B",
        string? reglages = null, int duree = 2, string? racine = null)
    {
        racine ??= Depot.CopieDesDonnees();
        string nom = "axe-essai-" + Interlocked.Increment(ref _numeroDeScene).ToString(CultureInfo.InvariantCulture);
        Pose tient = joueurs.First(j => j.Fige && j.Equipe == porteur);
        string ecrits = string.Join(",\n    ", joueurs.Select(j =>
            $"{{ \"equipe\": \"{j.Equipe}\", \"numero\": {j.Numero}, \"statut\": \"{(j.Fige ? "fige" : "libre")}\", " +
            $"\"position\": {(j.Fige ? $"[{F(j.U)}, {F(j.V)}]" : "null")}, \"poste\": {(j.Fige ? "null" : $"[{F(j.U)}, {F(j.V)}]")}, " +
            "\"vitesse\": [0, 0], \"cible\": null, \"allure\": null, \"geste\": null, \"attributs\": {} }"));
        string texte = "{\n  \"version_format\": 1,\n  \"format\": \"situation-de-test\",\n  \"nom\": \"" + nom + "\",\n  \"moteur\": \"agents\",\n" +
            "  \"description\": \"Scène écrite par un test de la protection de l'axe.\",\n" +
            "  \"equipes\": { \"A\": { \"equipe\": \"equipe-a\", \"tactique\": \"" + tactiqueA + "\" }, \"B\": { \"equipe\": \"equipe-b\", \"tactique\": \"" + tactiqueB + "\" } },\n" +
            "  \"terrain\": { \"longueur\": 105, \"largeur\": 68 },\n  \"duree\": " + duree.ToString(CultureInfo.InvariantCulture) + ",\n  \"possession\": \"" + porteur + "\",\n" +
            "  \"ballon\": { \"etat\": \"tenu\", \"porteur\": { \"equipe\": \"" + tient.Equipe + "\", \"numero\": " + tient.Numero.ToString(CultureInfo.InvariantCulture) + " }, \"position\": null, \"hauteur\": 0, \"vitesse\": [0, 0, 0], \"remise\": null },\n" +
            "  \"joueurs\": [\n    " + ecrits + "\n  ],\n" +
            (reglages == null ? "" : "  \"reglages\": { " + reglages + " },\n") +
            "  \"deplacements\": [],\n  \"affichage\": { \"pastille\": { \"equipe\": \"" + joueurs[0].Equipe + "\", \"numero\": " + joueurs[0].Numero.ToString(CultureInfo.InvariantCulture) + " }, \"hauteur_du_ballon\": false }\n}\n";
        File.WriteAllText(Path.Combine(racine, "donnees", "situations", nom + ".json"), texte);
        return new Scene(Jouer(nom, racine), joueurs);
    }

    /// <summary>La mise en place de S50 avec le ballon ailleurs : B9, porteur figé, en (u ; v) ; A4 posté en (8 ; −7), A5 en (8 ; 7), cran 1.</summary>
    private static Scene S50AvecLeBallonEn(double u, double v, string? reglages = null) =>
        Jouer(new[] { new Pose("A", 4, 8, -7), new Pose("A", 5, 8, 7), new Pose("B", 9, u, v, true) }, reglages: reglages);

    // ------------------------------------------------------------------ R98 : S49

    [Fact(DisplayName = "R98, S49 « axe-cote-but » : A4, désigné dès le pas 1 (porteur à 6,32 m), se pose en (16,33 ; 8,90) au pas 22, motif « cadrage » : à 2 m du porteur, dans le triangle B9-poteaux, à l'intérieur de la ligne porteur – centre du but (qui passe par (16,25 ; 9,03)) ; sans la règle, il ne s'y pose pas")]
    public void R98_S49()
    {
        Partie p = Jouer("s49");
        Trame[] t = p.Trames;
        Assert.Equal(40, t[^1].Pas);
        Proche((16.33, 8.90), UV(t[^1], "A", 4), "A4 au pas 40");
        Assert.Equal(22L, PoseAuPas(t, "A", 4));
        Assert.All(t.Skip(1), x => Assert.Equal("cadrage", Motif(x, "A", 4)));
        Assert.Equal(new DesignationVue(1, 9, 4, DesignationDuDefenseur.Cadrage, null), p.Photos[1].DesignationDeA);
        (double u, double v) = UV(t[^1], "A", 4);
        Assert.Equal(2.0, Math.Sqrt((18 - u) * (18 - u) + (10 - v) * (10 - v)), 2);
        Assert.True(DansLeTriangle((u, v), (18, 10)));
        // À l'intérieur : plus près de l'axe (v plus petit) que le point de la ligne porteur – centre du but, à 2 m du porteur.
        Assert.True(v < 9.03 - 0.1);
        Assert.Empty(Anomalies(p));

        // Sans R98 : le défenseur désigné suit R76 seule ; il ne vient pas en (16,33 ; 8,90).
        (double U, double V) sans = UV(Jouer("s49", sansAxe: true).Trames[^1], "A", 4);
        Assert.True(Math.Abs(sans.U - 16.33) > 0.05 || Math.Abs(sans.V - 8.90) > 0.05, $"Sans la règle, A4 finit en ({sans.U} ; {sans.V}).");
    }

    // ------------------------------------------------------------------ R97, R99, R100 : S50 et ses variantes

    [Fact(DisplayName = "R97, R99, R100, S50 « axe-fermeture » (effort_pressing au cran 1) : personne n'est jamais désigné ; A4 et A5 rentrent et se posent en (7,47 ; −0,85) et (7,47 ; 0,85) au pas 21, motif « fermeture_axe », tous deux dans le triangle B9-poteaux, côte à côte ; à la mise en place (pas 0) ils sont sur leur poste, (8 ; −7) et (8 ; 7)")]
    public void R100_S50()
    {
        Partie p = Jouer("s50");
        Trame[] t = p.Trames;
        Assert.Equal(40, t[^1].Pas);
        // R97 : rien à la mise en place.
        Assert.Equal(((8.0, -7.0), (8.0, 7.0)), (UV(t[0], "A", 4), UV(t[0], "A", 5)));
        Proche((7.47, -0.85), UV(t[^1], "A", 4), "A4 au pas 40");
        Proche((7.47, 0.85), UV(t[^1], "A", 5), "A5 au pas 40");
        Assert.Equal((21L, 21L), (PoseAuPas(t, "A", 4), PoseAuPas(t, "A", 5)));
        Assert.All(t.Skip(1), x => Assert.Equal(("fermeture_axe", "fermeture_axe"), (Motif(x, "A", 4), Motif(x, "A", 5))));
        Assert.All(p.Photos.Values, x => Assert.Null(x.DesignationDeA?.NumeroDuDefenseur));
        Assert.True(DansLeTriangle(UV(t[^1], "A", 4), (14, 0)) && DansLeTriangle(UV(t[^1], "A", 5), (14, 0)));
        // Côte à côte, pas l'un derrière l'autre : même u, 1,70 m d'écart en largeur.
        Assert.Equal(UV(t[^1], "A", 4).U, UV(t[^1], "A", 5).U);
        Assert.Empty(Anomalies(p));
    }

    [Fact(DisplayName = "R97, S50, variante « sans-axe » (axe.distance_danger à 0 dans le fichier de la situation) : A4 et A5 restent en (8 ; −7) et (8 ; 7) pendant les 40 pas, motif « placement », le triangle est vide ; l'interrupteur des tests (MoteurAgents.SansProtectionDeLAxe) donne les mêmes trames sur S50")]
    public void R97_S50_SansAxe()
    {
        Partie p = Jouer("s50-sans-axe");
        Trame[] t = p.Trames;
        Assert.All(t, x => Assert.Equal(((8.0, -7.0), (8.0, 7.0)), (UV(x, "A", 4), UV(x, "A", 5))));
        Assert.All(t.Skip(1), x => Assert.Equal(("placement", "placement"), (Motif(x, "A", 4), Motif(x, "A", 5))));
        Assert.False(DansLeTriangle((8, -7), (14, 0)) || DansLeTriangle((8, 7), (14, 0)));

        Trame[] interrupteur = Jouer("s50", sansAxe: true).Trames;
        Assert.Equal(t.Select(x => (UV(x, "A", 4), UV(x, "A", 5))), interrupteur.Select(x => (UV(x, "A", 4), UV(x, "A", 5))));
        Assert.NotEqual(Jouer("s50").Empreinte, p.Empreinte);
    }

    [Fact(DisplayName = "R98, R100, R101, S50, variante « cran-3 » (rayon de sortie 8 m) : personne au pas 1, les deux rentrent en fermeurs ; A4 est désigné au pas 11 et le reste ; il se pose en (12 ; 0) (au centimètre dès le pas 38 ; pas 39 dans le programme, au milliardième), motif « cadrage » ; A5 se pose derrière lui en (8 ; 0) au pas 22, motif « couverture » ; tous deux dans le triangle")]
    public void R101_S50_Cran3()
    {
        Partie p = Jouer("s50-cran-3");
        Trame[] t = p.Trames;
        Assert.All(Enumerable.Range(1, 10), k => Assert.Equal(("fermeture_axe", "fermeture_axe"), (Motif(t[k], "A", 4), Motif(t[k], "A", 5))));
        Assert.All(Enumerable.Range(1, 10), k => Assert.Null(p.Photos[k].DesignationDeA?.NumeroDuDefenseur));
        Assert.All(Enumerable.Range(11, 29), k => Assert.Equal(4, p.Photos[k].DesignationDeA?.NumeroDuDefenseur));
        Assert.All(Enumerable.Range(11, 30), k => Assert.Equal(("cadrage", "couverture"), (Motif(t[k], "A", 4), Motif(t[k], "A", 5))));
        Proche((12.0, 0.0), UV(t[^1], "A", 4), "A4 au pas 40");
        Proche((8.0, 0.0), UV(t[^1], "A", 5), "A5 au pas 40");
        // Le programme écrit « posé depuis le pas 39 » pour A4 : il compare à un milliardième de mètre près. Au pas 38,
        // A4 est à 1,5 mm de sa cible ((12,0013 ; −0,0007) dans le programme) : sur les trames, écrites au centimètre, il
        // ne bouge plus dès le pas 38.
        Assert.Equal((38L, 22L), (PoseAuPas(t, "A", 4), PoseAuPas(t, "A", 5)));
        Assert.True(DansLeTriangle(UV(t[^1], "A", 4), (14, 0)) && DansLeTriangle(UV(t[^1], "A", 5), (14, 0)));
        Assert.Empty(Anomalies(p));
    }

    // ------------------------------------------------------------------ R98, R101 : S51

    [Fact(DisplayName = "R98, R101, S51 « axe-couverture » : A4, désigné dès le pas 1, se pose en (18,14 ; 5,27) au pas 17, motif « cadrage » ; A5 vient derrière lui en (14,25 ; 4,28) au pas 27, motif « couverture », à 6 m du porteur, sur la ligne ballon – centre du but ; sans la règle (R79), A5 s'arrêterait à côté de la ligne, en v = 2,5")]
    public void R101_S51()
    {
        Partie p = Jouer("s51");
        Trame[] t = p.Trames;
        Assert.Equal(50, t[^1].Pas);
        Assert.All(Enumerable.Range(1, 49), k => Assert.Equal(4, p.Photos[k].DesignationDeA?.NumeroDuDefenseur));
        Proche((18.14, 5.27), UV(t[^1], "A", 4), "A4 au pas 50");
        Proche((14.25, 4.28), UV(t[^1], "A", 5), "A5 au pas 50");
        Assert.Equal((17L, 27L), (PoseAuPas(t, "A", 4), PoseAuPas(t, "A", 5)));
        Assert.All(t.Skip(1), x => Assert.Equal(("cadrage", "couverture"), (Motif(x, "A", 4), Motif(x, "A", 5))));
        (double u, double v) = UV(t[^1], "A", 5);
        Assert.Equal(6.0, Math.Sqrt((20 - u) * (20 - u) + (6 - v) * (6 - v)), 2);
        // Sur la droite ballon – centre du but : v / u = 6 / 20.
        Assert.Equal(0.3, v / u, 2);
        Assert.True(DansLeTriangle(UV(t[^1], "A", 4), (20, 6)) && DansLeTriangle((u, v), (20, 6)));
        Assert.Empty(Anomalies(p));

        // Sans la règle : R79 seule. Avec les fichiers du jeu, A5 est membre de la ligne défensive (emplacement 5 de
        // base-442), alignée sur A4 (u = 16) : seul son v change, la moitié du chemin de −4 à 9, soit 2,5 (la
        // spécification, qui le suppose hors de la ligne, écrit (13 ; 2,5) : même v, à côté de la ligne ballon-but).
        (double U, double V) sans = UV(Jouer("s51", sansAxe: true).Trames[^1], "A", 5);
        Proche((16.0, 2.5), sans, "A5 sans la règle");
    }

    // ------------------------------------------------------------------ R97 : la frontière, entrée progressive

    [Fact(DisplayName = "R97, entrée progressive (tour 2) : ballon à 25,1 m puis 25,0 m, A4 vise (8 ; −7), « placement » ; à 24,9 m (h = 0,033) il vise (7,99 ; −6,79), « fermeture_axe » ; à 23,5 m, (7,79 ; −3,93) ; à 22,0 m et 21,9 m (h = 1), (7,58 ; −1,20) ; de 25,1 à 21,9 m par pas de 10 cm, sa cible ne bouge jamais de plus de 0,22 m (5,74 m sans la marge)")]
    public void R97_EntreeProgressive()
    {
        ((double U, double V) Cible, string Motif) A4(double uDuBallon, string? reglages = null) => S50AvecLeBallonEn(uDuBallon, 0, reglages).Vise("A", 4);

        foreach (double loin in new[] { 25.1, 25.0 })
        {
            Assert.Equal((8.0, -7.0), A4(loin).Cible);
            Assert.Equal("placement", A4(loin).Motif);
        }
        foreach ((double u, double cu, double cv) in new[] { (24.9, 7.99, -6.79), (23.5, 7.79, -3.93), (22.0, 7.58, -1.20), (21.9, 7.58, -1.20) })
        {
            ((double U, double V) cible, string motif) = A4(u);
            Proche((cu, cv), cible, $"cible de A4, ballon à {u} m");
            Assert.Equal("fermeture_axe", motif);
        }

        double plusGrand = 0.0;
        (double U, double V) avant = A4(25.1).Cible;
        for (int k = 250; k >= 219; k--)
        {
            (double U, double V) c = A4(k / 10.0).Cible;
            plusGrand = Math.Max(plusGrand, Math.Sqrt((c.U - avant.U) * (c.U - avant.U) + (c.V - avant.V) * (c.V - avant.V)));
            avant = c;
        }
        Assert.True(plusGrand <= 0.225, $"La cible de A4 saute de {plusGrand} m pour 10 cm de ballon.");

        // Rappel du premier tour : sans marge (axe.marge_entree à 0), la cible saute de 5,74 m entre 25,1 et 25,0 m.
        (double U, double V) brusque = A4(25.0, "\"axe.marge_entree\": 0").Cible;
        Assert.Equal(5.74, Math.Sqrt((brusque.U - 8.0) * (brusque.U - 8.0) + (brusque.V + 7.0) * (brusque.V + 7.0)), 2);
    }

    // ------------------------------------------------------------------ R99 : le resserrement seul

    [Fact(DisplayName = "R99 : ballon en (14 ; 0) (g = 1), avec axe.rayon_fermeture à 4 m (l'écart de 4,08 m le dépasse : aucun fermeur), A4 et A5 visent (8 ; −4,9) et (8 ; 4,9), le v de ±7 ramené de 30 %, sans motif propre (« placement ») ; avec axe.part_resserrement à 0, ils ne bougent pas")]
    public void R99_LeBlocSeResserre()
    {
        Scene s = S50AvecLeBallonEn(14, 0, "\"axe.rayon_fermeture\": 4");
        Proche((8.0, -4.9), s.Vise("A", 4).Cible, "A4");
        Proche((8.0, 4.9), s.Vise("A", 5).Cible, "A5");
        Assert.Equal(("placement", "placement"), (s.Vise("A", 4).Motif, s.Vise("A", 5).Motif));

        Scene sans = S50AvecLeBallonEn(14, 0, "\"axe.rayon_fermeture\": 4, \"axe.part_resserrement\": 0");
        Assert.Equal(((8.0, -7.0), (8.0, 7.0)), (sans.Vise("A", 4).Cible, sans.Vise("A", 5).Cible));
    }

    [Fact(DisplayName = "R99, ballon sur le côté : ballon en (10 ; 20) (g = 0,311), un joueur visé en (8 ; 5) : la droite ballon – centre du but passe en v = 16 à son u ; son v devient 16 + (5 − 16) × (1 − 0,3 × 0,311) = 6,02")]
    public void R99_AutourDeLaLigneBallonBut()
    {
        // axe.nombre_fermeurs à 0 : R99 seule.
        Scene s = Jouer(new[] { new Pose("A", 4, 8, 5), new Pose("B", 9, 10, 20, true) }, reglages: "\"axe.nombre_fermeurs\": 0");
        Proche((8.0, 6.02), s.Vise("A", 4).Cible, "A4");
        Assert.Equal("placement", s.Vise("A", 4).Motif);
    }

    // ------------------------------------------------------------------ R100 : les cas chiffrés des tours 2 et 3

    [Fact(DisplayName = "R100, ballon excentré (tour 3) : ballon en (10 ; 20) (h = 0,880), central posté en (8 ; 5), personne de désigné : F = (4,36 ; 7,69) à 4,00 m, aller en F ferait reculer de 3,64 m, q = 0,275 : il vise (7,12 ; 6,43), à 0,97 m de sa position visée (8 ; 6,02), recul 0,88 m, motif « fermeture_axe », et n'est pas dans le triangle (voulu) ; avec h = 1, le recul est de 1,00 m exactement")]
    public void R100_BallonExcentre_ReculLimite()
    {
        Scene s = Jouer(new[] { new Pose("A", 4, 8, 5), new Pose("B", 9, 10, 20, true) });
        ((double U, double V) cible, string motif) = s.Vise("A", 4);
        Proche((7.12, 6.43), cible, "cible du central");
        Assert.Equal("fermeture_axe", motif);
        Assert.Equal(0.97, Math.Sqrt((cible.U - 8.0) * (cible.U - 8.0) + (cible.V - 6.0247) * (cible.V - 6.0247)), 2);
        Assert.Equal(0.88, 8.0 - cible.U, 2);
        Assert.False(DansLeTriangle(cible, (10, 20)));

        (double U, double V) plein = Jouer(new[] { new Pose("A", 4, 8, 5), new Pose("B", 9, 10, 20, true) }, reglages: "\"axe.marge_entree\": 0").Vise("A", 4).Cible;
        Proche((7.00, 6.48), plein, "cible du central, h = 1");
    }

    [Fact(DisplayName = "R100, axe.recul_max à 0 : dès qu'il faudrait reculer, le fermeur ne bouge pas et garde son motif (pas de division par zéro)")]
    public void R100_ReculMaxNul()
    {
        Scene s = Jouer(new[] { new Pose("A", 4, 8, 5), new Pose("B", 9, 10, 20, true) }, reglages: "\"axe.recul_max\": 0");
        ((double U, double V) cible, string motif) = s.Vise("A", 4);
        Proche((8.0, 6.02), cible, "cible du central");
        Assert.Equal("placement", motif);
    }

    [Fact(DisplayName = "R100, deux fermeurs du même côté (tour 2) : ballon en (14 ; 0), A7 posté en (8 ; −7), A8 en (10 ; −6) (les A4 et A5 du programme, pris hors de la ligne défensive : R77 ne joue pas) : F1 = A8 sur la moitié négative du but, vise (9,53 ; −0,58) ; F2 = A7 reçoit l'autre moitié et vise (8,73 ; 0,69) ; ils sont à 1,50 m l'un de l'autre, tous deux dans le triangle, motif « fermeture_axe »")]
    public void R100_DeuxFermeursDuMemeCote_DeuxMoitiesDuBut()
    {
        Scene s = Jouer(new[] { new Pose("A", 7, 8, -7), new Pose("A", 8, 10, -6), new Pose("B", 9, 14, 0, true) });
        ((double U, double V) a4, string m4) = s.Vise("A", 7);
        ((double U, double V) a5, string m5) = s.Vise("A", 8);
        Proche((9.53, -0.58), a5, "A8");
        Proche((8.73, 0.69), a4, "A7");
        Assert.Equal(("fermeture_axe", "fermeture_axe"), (m4, m5));
        Assert.Equal(1.50, Math.Sqrt((a4.U - a5.U) * (a4.U - a5.U) + (a4.V - a5.V) * (a4.V - a5.V)), 2);
        Assert.True(DansLeTriangle(a4, (14, 0)) && DansLeTriangle(a5, (14, 0)));
    }

    [Fact(DisplayName = "R100, axe.nombre_fermeurs : à 1, un seul des deux centraux de S50 vient sur la ligne de tir (A4, le plus petit numéro à écart égal), l'autre reste resserré en (8 ; 4,9) ; à 0, personne ; un joueur plus haut que le ballon (uT ≥ uB) n'est jamais fermeur")]
    public void R100_NombreDeFermeurs_EtCandidats()
    {
        Scene un = S50AvecLeBallonEn(14, 0, "\"axe.nombre_fermeurs\": 1");
        Proche((7.47, -0.85), un.Vise("A", 4).Cible, "A4");
        Proche((8.0, 4.9), un.Vise("A", 5).Cible, "A5");
        Assert.Equal(("fermeture_axe", "placement"), (un.Vise("A", 4).Motif, un.Vise("A", 5).Motif));

        Scene zero = S50AvecLeBallonEn(14, 0, "\"axe.nombre_fermeurs\": 0");
        Assert.Equal(("placement", "placement"), (zero.Vise("A", 4).Motif, zero.Vise("A", 5).Motif));

        // A4 plus haut que le ballon : il se resserre (R99) autour du v du ballon mais ne ferme pas.
        Scene haut = Jouer(new[] { new Pose("A", 4, 20, 3), new Pose("B", 9, 14, 0, true) });
        Proche((20.0, 2.1), haut.Vise("A", 4).Cible, "A4 plus haut que le ballon");
        Assert.Equal("placement", haut.Vise("A", 4).Motif);
    }

    // ------------------------------------------------------------------ R98 et R101 : la bande d'entrée, K près du but

    [Fact(DisplayName = "R98, bande d'entrée (tour 2) : porteur en (20 ; 13), à 23,85 m (h = 0,382) : la désignation calcule encore les trois notes ; la cible de A4 est C0 + h × (C1 − C0), C0 étant la cible de son option (celle du moteur sans la règle) et C1 le point de R98 vers Gi = (0 ; −1,83), motif « cadrage »")]
    public void R98_BandeDEntree()
    {
        Scene s = Jouer(new[] { new Pose("A", 4, 18, 9), new Pose("B", 9, 20, 13, true) }, tactiqueA: "base-442");
        double h = (25.0 - Math.Sqrt(20 * 20 + 13 * 13)) / 3.0;
        Assert.Equal(0.382, h, 3);
        (double U, double V) c0 = s.Vise("A", 4, sansAxe: true).Cible;
        double d = Math.Sqrt(20 * 20 + (13 + 1.83) * (13 + 1.83));
        (double U, double V) c1 = (20 - 20 * 2 / d, 13 - (13 + 1.83) * 2 / d);
        ((double U, double V) cible, string motif) = s.Vise("A", 4);
        Proche((c0.U + h * (c1.U - c0.U), c0.V + h * (c1.V - c0.V)), cible, "cible de A4");
        Assert.Equal("cadrage", motif);
        Assert.True(Math.Abs(cible.U - c0.U) + Math.Abs(cible.V - c0.V) > 0.02, "La règle doit avoir déplacé la cible.");
        // La désignation garde l'option notée par R76, comme hors zone.
        Assert.Equal(s.Partie.Photos[1].DesignationDeA!.Option, s.Decision().Noter(s.Photo, s.Photo.Joueurs.Single(j => j.Equipe == "A" && j.Numero == 4), s.Photo.Joueurs.Single(j => j.Equipe == "B")).Option);
    }

    [Fact(DisplayName = "R101, bande d'entrée (tour 2) : porteur en (24 ; 0) (h = 1/3), A7 désigné, A8 posté en (18 ; −6) : sa cible est C0 + h × (K − C0), C0 étant la moitié du chemin (R79) vers la position visée de A7, K = (18 ; 0) ; motif « couverture »")]
    public void R101_BandeDEntree()
    {
        // A7 et A8 ne sont pas membres de la ligne défensive (comme dans S38). g = 1/8,5 : R99 ramène d'abord chaque v vers l'axe.
        Scene s = Jouer(new[] { new Pose("A", 7, 21, 2), new Pose("A", 8, 18, -6), new Pose("B", 9, 24, 0, true) }, tactiqueA: "base-442", reglages: "\"axe.nombre_fermeurs\": 0");
        double garde = 1.0 - 0.3 * (1.0 / 8.5), h = 1.0 / 3.0;
        (double U, double V) t7 = (21, 2 * garde), t8 = (18, -6 * garde);
        (double U, double V) c0 = (t8.U + 0.5 * (t7.U - t8.U), t8.V + 0.5 * (t7.V - t8.V));
        ((double U, double V) cible, string motif) = s.Vise("A", 8);
        Proche((c0.U + h * (18 - c0.U), c0.V + h * (0 - c0.V)), cible, "cible de A8");
        Assert.Equal("couverture", motif);
        Assert.Equal(7, s.Partie.Photos[1].DesignationDeA?.NumeroDuDefenseur);
    }

    [Fact(DisplayName = "R101, K près du but (précision) : ballon en (1 ; 0), dK dépasse dB : le point de couverture est le centre du but, (0 ; 0)")]
    public void R101_KPresDuBut()
    {
        Scene s = Jouer(new[] { new Pose("A", 7, 3, 2), new Pose("A", 8, 6, -3), new Pose("B", 9, 1, 0, true) }, tactiqueA: "base-442");
        Assert.Equal(7, s.Partie.Photos[1].DesignationDeA?.NumeroDuDefenseur);
        ((double U, double V) cible, string motif) = s.Vise("A", 8);
        Proche((0.0, 0.0), cible, "cible de A8");
        Assert.Equal("couverture", motif);
    }

    // ------------------------------------------------------------------ R97 : ballon mort, possession, symétrie

    [Fact(DisplayName = "R97, ballon mort (tour 2) : pendant un ballon mort dont la remise est attendue près du but, R99 et R100 jouent depuis le lieu de la remise (les fermeurs de S50 visent (7,47 ; ∓0,85)) ; R98 et R101 ne jouent pas, faute de porteur (S51 : ni « cadrage » ni « couverture »)")]
    public void R97_BallonMort()
    {
        // B9 ne tient plus le ballon : ce n'est plus « le porteur », et R78 le ferait marquer. Il est donc écarté de la
        // scène (loin, sur le côté) pour ne lire que R99 et R100 ; le lieu de la remise reste celui du ballon.
        static PhotoDeLInstant Mort(PhotoDeLInstant photo) => photo with
        {
            Joueurs = photo.Joueurs.Select(j => j.Equipe == "B" ? j with { X = 0.0, Y = 30.0 } : j).ToArray(),
            Ballon = photo.Ballon with { Etat = BallonSurLeTerrain.Mort, EquipeDuPorteur = null, NumeroDuPorteur = null },
            RemiseAttendue = new RemiseVue("coup_franc", "B", photo.Ballon.X, photo.Ballon.Y, photo.Pas, null),
        };
        Scene s50 = S50AvecLeBallonEn(14, 0);
        Proche((7.47, -0.85), s50.Vise("A", 4, Mort(s50.Photo)).Cible, "A4, ballon mort");
        Proche((7.47, 0.85), s50.Vise("A", 5, Mort(s50.Photo)).Cible, "A5, ballon mort");
        Assert.Equal("fermeture_axe", s50.Vise("A", 4, Mort(s50.Photo)).Motif);

        Scene s51 = Jouer(new[] { new Pose("A", 7, 16, 9), new Pose("A", 8, 10, -4), new Pose("B", 9, 20, 6, true) }, tactiqueA: "base-442");
        Assert.Equal(("cadrage", "couverture"), (s51.Vise("A", 7).Motif, s51.Vise("A", 8).Motif));
        Assert.DoesNotContain(s51.Vise("A", 7, Mort(s51.Photo)).Motif, new[] { "cadrage", "couverture" });
        Assert.DoesNotContain(s51.Vise("A", 8, Mort(s51.Photo)).Motif, new[] { "cadrage", "couverture" });
    }

    [Fact(DisplayName = "R97, changement de possession (précision) : sur la photo de S50, si l'équipe A a le ballon, elle n'est plus « sans ballon » : au même pas, plus de « fermeture_axe » ni de resserrement pour elle")]
    public void R97_LEquipeQuiALeBallonNeProtegePas()
    {
        Scene s = S50AvecLeBallonEn(14, 0);
        Assert.Equal("fermeture_axe", s.Vise("A", 4).Motif);
        PhotoDeLInstant aLeBallon = s.Photo with
        {
            Possession = "A",
            Ballon = s.Photo.Ballon with { Etat = BallonSurLeTerrain.Libre, EquipeDuPorteur = null, NumeroDuPorteur = null },
        };
        ((double U, double V) cible, string motif) = s.Vise("A", 4, aLeBallon);
        Assert.NotEqual("fermeture_axe", motif);
        Assert.True(Math.Abs(cible.V) > 6.0, $"A4, dont l'équipe a le ballon, ne doit pas rentrer vers l'axe : il vise ({cible.U} ; {cible.V}).");
    }

    [Fact(DisplayName = "R97 à R100, symétrie : la même scène que S50 pour l'équipe B (qui défend l'autre but) donne le miroir : B4 et B5 se posent à 7,47 m de leur ligne de but et à 0,85 m de l'axe, motif « fermeture_axe »")]
    public void Symetrie_LEquipeB()
    {
        // Dans le repère de A : le but de B est en u = 105. B4 à 8 m de sa ligne, 7 m à sa droite ; A9 à 14 m du but de B.
        Scene s = Jouer(new[] { new Pose("B", 4, 97, 7), new Pose("B", 5, 97, -7), new Pose("A", 9, 91, 0, true) },
            tactiqueA: "base-442", tactiqueB: "base-442-pressing-1", porteur: "A", duree: 40);
        Trame[] t = s.Partie.Trames;
        Proche((97.53, 0.85), UV(t[^1], "B", 4), "B4 au pas 40");
        Proche((97.53, -0.85), UV(t[^1], "B", 5), "B5 au pas 40");
        Assert.Equal((21L, 21L), (PoseAuPas(t, "B", 4), PoseAuPas(t, "B", 5)));
        Assert.All(t.Skip(1), x => Assert.Equal(("fermeture_axe", "fermeture_axe"), (Motif(x, "B", 4), Motif(x, "B", 5))));
    }

    // ------------------------------------------------------------------ les réglages

    [Fact(DisplayName = "Réglages : les neuf valeurs axe.* sont dans agents.json avec leur mention « SANS SOURCE », le moteur les demande toutes avant l'en-tête (aucune dans reglages_moteur_non_lus), et le motif « fermeture_axe » est accepté par la Physique")]
    public void LesNeufValeurs()
    {
        Assert.Equal(9, ReglagesDeLAxe.Lus.Count);
        var lus = new DonneesDuJeu(Depot.Racine).LireReglages("agents", NomsDesReglages.Tous);
        foreach (string nom in ReglagesDeLAxe.Lus)
        {
            Assert.Contains(nom, NomsDesReglages.Tous);
            Assert.StartsWith("SANS SOURCE, point ", lus.Valeurs.Single(v => v.Nom == nom).Mecanisme);
        }
        Entete e = Jouer("s50").Lignes.OfType<Entete>().Single();
        Assert.DoesNotContain(e.Facultatifs.ReglagesMoteurNonLus!, n => n.StartsWith("axe.", StringComparison.Ordinal));
        Assert.Contains("fermeture_axe", ListeDActions.MotifsEtape2Construits);
    }

    [Theory(DisplayName = "Réglages : une valeur axe.* avec laquelle la règle ne peut pas calculer arrête la situation avant de jouer, en français, en nommant la clé")]
    [InlineData("axe.nombre_fermeurs", "2.5")]
    [InlineData("axe.nombre_fermeurs", "-1")]
    [InlineData("axe.distance_danger", "-3")]
    [InlineData("axe.part_cone", "1.5")]
    [InlineData("axe.part_resserrement", "-0.1")]
    [InlineData("axe.recul_max", "-1")]
    public void UneValeurImpossibleEstRefusee(string nom, string valeur)
    {
        ErreurDEntree e = Assert.Throws<ErreurDEntree>(() => S50AvecLeBallonEn(14, 0, $"\"{nom}\": {valeur}"));
        Assert.Contains($"« {nom} »", e.Message);
        Assert.Contains("donnees/reglages/agents.json", e.Message);
    }

    // ------------------------------------------------------------------ non-régression : rien d'autre n'a changé

    private static Valeur ReferencesAvantLAxe() =>
        Valeur.LireJson(File.ReadAllText(Path.Combine(Depot.Racine, "tests", "references", "empreintes-avant-axe.json")));

    private static MoteurAgents MoteurSansLAxe() => new(Moteurs.ReglagesTactiquesNonLus) { SansProtectionDeLAxe = true };

    [Fact(DisplayName = "Protéger l'axe, non-régression : avec R97 à R101 éteintes (MoteurAgents.SansProtectionDeLAxe, hors du fichier de réglages), les 70 situations d'avant la tâche retrouvent leur empreinte (tests/references/empreintes-avant-axe.json) : rien d'autre n'a changé")]
    public void NonRegression_Situations()
    {
        var donnees = new DonneesDuJeu(Depot.Racine);
        Valeur situations = ReferencesAvantLAxe().Chercher("situations")!;
        Assert.Equal(70, situations.Champs.Count);
        var ecarts = new List<string>();
        foreach (Champ c in situations.Champs)
        {
            EntreeDuMatch entree = CommandeSituation.Entree(donnees, Moteur(), donnees.LireSituation(c.Nom), 1);
            string obtenue = ((Fin)JournalDuMatch.Jouer(MoteurSansLAxe(), entree).Last().Ligne).Empreinte;
            if (obtenue != c.Valeur.EnTexte()) ecarts.Add($"{c.Nom} : {c.Valeur.EnTexte()} attendue, {obtenue} obtenue");
        }
        Assert.True(ecarts.Count == 0, "Situations changées avec l'axe éteint : " + string.Join(" ; ", ecarts));
    }

    [Theory(DisplayName = "Protéger l'axe, non-régression : avec R97 à R101 éteintes, les matchs des graines 1, 42, 43, 2026 et 18 retrouvent l'empreinte d'avant la tâche (5bb6.6063.391a pour la graine 42, a665.fcd6.6545 pour la 18)")]
    [InlineData(1L)]
    [InlineData(42L)]
    [InlineData(43L)]
    [InlineData(2026L)]
    [InlineData(18L)]
    public void NonRegression_Matchs(long graine)
    {
        string attendue = ReferencesAvantLAxe().Chercher("graines")!.Chercher(graine.ToString(CultureInfo.InvariantCulture))!.EnTexte();
        EntreeDuMatch entree = PreparationDuMatch.Preparer(Depot.Racine, "agents", "base").Entree(graine, false);
        Assert.Equal(attendue, ((Fin)JournalDuMatch.Jouer(MoteurSansLAxe(), entree).Last().Ligne).Empreinte);
    }

    [Fact(DisplayName = "Protéger l'axe, le moyen de l'éteindre en match : avec « axe.distance_danger » à 0 dans le fichier de réglages, le match de la graine 42 retrouve l'empreinte d'avant la tâche, 5bb6.6063.391a ; avec la valeur du fichier (25 m), il en a une autre")]
    public void DistanceDeDangerNulle_LeMatchDAvant()
    {
        string racine = Depot.CopieDesDonnees();
        string chemin = Path.Combine(racine, "donnees", "reglages", "agents.json");
        string texte = File.ReadAllText(chemin);
        var motif = new System.Text.RegularExpressions.Regex("(\"axe\\.distance_danger\":\\s*\\{\\s*\"valeur\":\\s*)[^,\\s]+,");
        Assert.Matches(motif, texte);
        File.WriteAllText(chemin, motif.Replace(texte, m => m.Groups[1].Value + "0,", 1));
        EntreeDuMatch eteint = PreparationDuMatch.Preparer(racine, "agents", "base").Entree(42, false);
        Assert.Equal("5bb6.6063.391a", ((Fin)JournalDuMatch.Jouer(Moteur(), eteint).Last().Ligne).Empreinte);

        EntreeDuMatch allume = PreparationDuMatch.Preparer(Depot.Racine, "agents", "base").Entree(42, false);
        Assert.NotEqual("5bb6.6063.391a", ((Fin)JournalDuMatch.Jouer(Moteur(), allume).Last().Ligne).Empreinte);
    }

    [Fact(DisplayName = "Protéger l'axe : le moteur du jeu n'éteint jamais la règle : MoteurAgents.SansProtectionDeLAxe est faux tant qu'un test ne le règle pas")]
    public void LInterrupteurEstEteintParDefaut() => Assert.False(Moteur().SansProtectionDeLAxe);
}
