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

    private static Partie Jouer(string situation, string? racine = null, bool sansAxe = false, bool sansRetouche = false, bool sansTacle = false, bool sansAcces = false)
    {
        var donnees = new DonneesDuJeu(racine ?? Depot.Racine);
        EntreeDuMatch entree = CommandeSituation.Entree(donnees, Moteur(), donnees.LireSituation(situation), 1);
        var photos = new SortedDictionary<long, PhotoDeLInstant>();
        var moteur = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus, null, p => { photos[p.Pas] = p; return null!; }) { SansProtectionDeLAxe = sansAxe, SansLaRetoucheDeLAxeDu14 = sansRetouche, SansAnticipation = sansAxe || sansRetouche, SansTacleNiDribble = sansTacle || sansAxe || sansRetouche, SansAccesAuPointDeCadrage = sansAcces || sansAxe || sansRetouche };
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
        public DecisionDesJoueurs Decision(bool sansAxe = false, bool sansRetouche = false, bool sansCompensation = false) =>
            new(new LecteurDeReglages(Partie.Entree.ReglagesMoteur), 105.0, 68.0,
                new[] { new EquipeDeDecision("A", Partie.Entree.Equipes.A.Tactique), new EquipeDeDecision("B", Partie.Entree.Equipes.B.Tactique) },
                Joueurs.Where(j => !j.Fige).Select(j => new PosteImpose(j.Equipe, j.Numero, j.U - 52.5, -j.V)).ToArray(),
                Joueurs.Where(j => j.Fige).Select(j => (j.Equipe, j.Numero)).ToArray()) { SansProtectionDeLAxe = sansAxe, SansLaRetoucheDu14 = sansRetouche, SansCompensation = sansCompensation };

        /// <summary>La même Décision, R106 et R107 éteintes (2026-12-15).</summary>
        public DecisionDesJoueurs DecisionSansCompensation() => Decision(sansCompensation: true);

        /// <summary>La cible et le motif d'un joueur sur une photo, dans le repère de A.</summary>
        public ((double U, double V) Cible, string Motif) Vise(string equipe, int numero, PhotoDeLInstant? photo = null, bool sansAxe = false, bool sansRetouche = false)
        {
            Deplacement d = Deplacement(equipe, numero, photo, sansAxe, sansRetouche);
            return ((d.CibleX + 52.5, -d.CibleY), d.Motif!);
        }

        /// <summary>Le déplacement décidé (cible, allure, motif) d'un joueur sur une photo.</summary>
        public Deplacement Deplacement(string equipe, int numero, PhotoDeLInstant? photo = null, bool sansAxe = false, bool sansRetouche = false)
        {
            PhotoDeLInstant p = photo ?? Photo;
            return Decision(sansAxe, sansRetouche).Decider(p, p.Joueurs.Single(j => j.Equipe == equipe && j.Numero == numero), Hasard.Flux(1, "decision")).Deplacement;
        }
    }

    private static int _numeroDeScene;

    private static Scene Jouer(Pose[] joueurs, string tactiqueA = "base-442-pressing-1", string tactiqueB = "base-442", string porteur = "B",
        string? reglages = null, int duree = 2, string? racine = null, string? cles = null)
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
            // « cles » : d'autres clés facultatives, écrites telles quelles (« lignes_defensives », « regles_eteintes »).
            (cles == null ? "" : "  " + cles + ",\n") +
            "  \"deplacements\": [],\n  \"affichage\": { \"pastille\": { \"equipe\": \"" + joueurs[0].Equipe + "\", \"numero\": " + joueurs[0].Numero.ToString(CultureInfo.InvariantCulture) + " }, \"hauteur_du_ballon\": false }\n}\n";
        File.WriteAllText(Path.Combine(racine, "donnees", "situations", nom + ".json"), texte);
        return new Scene(Jouer(nom, racine), joueurs);
    }

    /// <summary>La mise en place de S50 avec le ballon ailleurs : B9, porteur figé, en (u ; v) ; A4 posté en (8 ; −7), A5 en (8 ; 7), cran 1.</summary>
    private static Scene S50AvecLeBallonEn(double u, double v, string? reglages = null, double uDesCentraux = 8) =>
        Jouer(new[] { new Pose("A", 4, uDesCentraux, -7), new Pose("A", 5, uDesCentraux, 7), new Pose("B", 9, u, v, true) }, reglages: reglages);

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

    [Fact(DisplayName = "R98, R100, R101, S50, variante « cran-3 » (rayon de sortie 8 m) : personne au pas 1, les deux rentrent en fermeurs ; A4 est désigné au pas 11 et le reste ; il se pose en (12 ; 0) (au centimètre dès le pas 38 ; pas 39 dans le programme, au milliardième), motif « cadrage » ; A5 se pose derrière lui en (8 ; 0) au pas 22, motif « couverture » ; tous deux dans le triangle. Ces nombres sont ceux d'avant la tâche 2.3c et d'avant R115 (MoteurAgents.SansTacleNiDribble et SansAccesAuPointDeCadrage empilés) : depuis 2.3c, A4, qui suit son point avec retard, passe à 1,31 m du porteur au pas 30 et, couvert par A5, tacle au pas 31 (TestsDeLaProtectionDeLAxe, test suivant)")]
    public void R101_S50_Cran3()
    {
        Partie p = Jouer("s50-cran-3", sansTacle: true, sansAcces: true);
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

    [Fact(DisplayName = "R80, R102 a, S50 « cran-3 » depuis la tâche 2.3c, jouée R115 éteinte : A4, désigné au pas 11, cadre et rattrape son point avec retard (R8) ; au pas 30 il est à 1,5 m ou moins du porteur, couvert par A5 (côté but, à moins de 8 m) : TACLER au pas 31, ligne « duel » (sol, tacle) au pas 31 ; R115 allumée (2026-12-15), A4 atteint le point de cadrage (12 ; 0) par une course de 7,47 m, dans son rayon : il est désigné dès la photo du pas 6, et aucun duel n'a lieu ; un signal pour design-tactique, pas une cible")]
    public void R80_S50_Cran3_Tacle()
    {
        Partie r115 = Jouer("s50-cran-3");
        long premier = r115.Photos.Values.First(ph => ph.DesignationDeA?.NumeroDuDefenseur == 4).Pas;
        Assert.Equal(6L, premier);
        Assert.DoesNotContain(r115.Lignes.OfType<Evenement>(), e => e.Genre == "duel");
        Partie p = Jouer("s50-cran-3", sansAcces: true);
        Trame[] t = p.Trames;
        Assert.Equal("\"TACLER\"", J(t[31], "A", 4).ChampsAjoutes[1].Valeur.EnJson());
        Assert.DoesNotContain(Enumerable.Range(1, 30), k => J(t[k], "A", 4).ChampsAjoutes[1].Valeur.EnJson() == "\"TACLER\"");
        Evenement duel = p.Lignes.OfType<Evenement>().Single(e => e.Genre == "duel");
        Assert.Equal((31L, "\"tacle\""), (duel.Pas, duel.ChampPropre("declencheur")!.EnJson()));
    }

    // ------------------------------------------------------------------ R98, R101 : S51

    [Fact(DisplayName = "R98, R101, S51 « axe-couverture » : A4, désigné dès le pas 1, se pose en (18,14 ; 5,27) au pas 17, motif « cadrage » ; A5, qui n'est pas membre de la ligne défensive (clé « lignes_defensives »), vient derrière lui en courant et se pose en (14,25 ; 4,28) au pas 26 (retouche du 14 ; pas 27 à l'allure du 13), motif « couverture », à 6 m du porteur, sur la ligne ballon – centre du but ; sans la règle (R79), A5 s'arrêterait en (13 ; 2,5), à côté de la ligne")]
    public void R101_S51()
    {
        Partie p = Jouer("s51");
        Trame[] t = p.Trames;
        Assert.Equal(50, t[^1].Pas);
        Assert.All(Enumerable.Range(1, 49), k => Assert.Equal(4, p.Photos[k].DesignationDeA?.NumeroDuDefenseur));
        Proche((18.14, 5.27), UV(t[^1], "A", 4), "A4 au pas 50");
        Proche((14.25, 4.28), UV(t[^1], "A", 5), "A5 au pas 50");
        // Les pas de pose du programme (« S51 … pas de pose : moteur du 13 : A4 au pas 17, A5 au pas 27 ; retouche du 14 : A4 au pas 17, A5 au pas 26 »).
        Assert.Equal((17L, 26L), (PoseAuPas(t, "A", 4), PoseAuPas(t, "A", 5)));
        Trame[] du13 = Jouer("s51", sansRetouche: true).Trames;
        Assert.Equal((17L, 27L), (PoseAuPas(du13, "A", 4), PoseAuPas(du13, "A", 5)));
        Proche((14.25, 4.28), UV(du13[^1], "A", 5), "A5 au pas 50, moteur du 13");
        Assert.All(t.Skip(1), x => Assert.Equal(("cadrage", "couverture"), (Motif(x, "A", 4), Motif(x, "A", 5))));
        // La situation dit elle-même qui est membre de la ligne : A4 seul, qui la mène.
        Entete entete = p.Lignes.OfType<Entete>().Single();
        Assert.Equal(new[] { 4 }, entete.EquipeA.Facultatifs.LigneDefensive);
        Assert.Equal(4, entete.EquipeA.Facultatifs.MeneurLigne);
        (double u, double v) = UV(t[^1], "A", 5);
        Assert.Equal(6.0, Math.Sqrt((20 - u) * (20 - u) + (6 - v) * (6 - v)), 2);
        // Sur la droite ballon – centre du but : v / u = 6 / 20.
        Assert.Equal(0.3, v / u, 2);
        Assert.True(DansLeTriangle(UV(t[^1], "A", 4), (20, 6)) && DansLeTriangle((u, v), (20, 6)));
        Assert.Empty(Anomalies(p));

        // Sans la règle : R79 seule. A5 n'est pas membre de la ligne : il fait la moitié du chemin vers la place de A4,
        // de (10 ; −4) vers (16 ; 9), soit (13 ; 2,5) (programme : « sans la règle (R79), cible de A5 s'il n'est pas
        // membre de la ligne »), à côté de la ligne ballon-but.
        (double U, double V) sans = UV(Jouer("s51", sansAxe: true).Trames[^1], "A", 5);
        Proche((13.0, 2.5), sans, "A5 sans la règle");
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

    [Fact(DisplayName = "R100, axe.nombre_fermeurs : à 1, un seul des deux centraux de S50 vient sur la ligne de tir (A4, le plus petit numéro à écart égal), l'autre reste resserré en (8 ; 4,9) ; à 0, personne ; moteur du 13 : un joueur plus haut que le ballon (uT ≥ uB) n'est jamais fermeur (la retouche du 14 retire cette condition : test R100_SansLaConditionPlusBasQueLeBallon)")]
    public void R100_NombreDeFermeurs_EtCandidats()
    {
        Scene un = S50AvecLeBallonEn(14, 0, "\"axe.nombre_fermeurs\": 1");
        Proche((7.47, -0.85), un.Vise("A", 4).Cible, "A4");
        Proche((8.0, 4.9), un.Vise("A", 5).Cible, "A5");
        Assert.Equal(("fermeture_axe", "placement"), (un.Vise("A", 4).Motif, un.Vise("A", 5).Motif));

        Scene zero = S50AvecLeBallonEn(14, 0, "\"axe.nombre_fermeurs\": 0");
        Assert.Equal(("placement", "placement"), (zero.Vise("A", 4).Motif, zero.Vise("A", 5).Motif));

        // Moteur du 13 : A4 plus haut que le ballon se resserre (R99) autour du v du ballon mais ne ferme pas.
        Scene haut = Jouer(new[] { new Pose("A", 4, 20, 3), new Pose("B", 9, 14, 0, true) });
        Proche((20.0, 2.1), haut.Vise("A", 4, sansRetouche: true).Cible, "A4 plus haut que le ballon, moteur du 13");
        Assert.Equal("placement", haut.Vise("A", 4, sansRetouche: true).Motif);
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

    [Fact(DisplayName = "Réglages : les dix valeurs axe.* (les neuf du 13, plus « axe.part_prise » de la retouche du 14, point 91) sont dans agents.json avec leur mention « SANS SOURCE », le moteur les demande toutes avant l'en-tête (aucune dans reglages_moteur_non_lus), et le motif « fermeture_axe » est accepté par la Physique")]
    public void LesDixValeurs()
    {
        Assert.Equal(10, ReglagesDeLAxe.Lus.Count);
        Assert.Contains("axe.part_prise", ReglagesDeLAxe.Lus);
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
    [InlineData("axe.part_prise", "1.2")]
    [InlineData("axe.part_prise", "-0.1")]
    public void UneValeurImpossibleEstRefusee(string nom, string valeur)
    {
        ErreurDEntree e = Assert.Throws<ErreurDEntree>(() => S50AvecLeBallonEn(14, 0, $"\"{nom}\": {valeur}"));
        Assert.Contains($"« {nom} »", e.Message);
        Assert.Contains("donnees/reglages/agents.json", e.Message);
    }

    // ------------------------------------------------------------------ non-régression : rien d'autre n'a changé

    private static Valeur ReferencesAvantLAxe() =>
        Valeur.LireJson(File.ReadAllText(Path.Combine(Depot.Racine, "tests", "references", "empreintes-avant-axe.json")));

    private static MoteurAgents MoteurSansLAxe() => new(Moteurs.ReglagesTactiquesNonLus) { SansTacleNiDribble = true, SansAccesAuPointDeCadrage = true, SansJeuDeTete = true, SansTirDeRepli = true, SansProtectionDeLAxe = true, SansAnticipation = true, LectureDuPasseurJusquaD = true };

    [Fact(DisplayName = "Protéger l'axe, non-régression : avec R97 à R101 éteintes (MoteurAgents.SansProtectionDeLAxe, hors du fichier de réglages), les 70 situations d'avant la tâche retrouvent leur empreinte (tests/references/empreintes-avant-axe.json) : rien d'autre n'a changé")]
    public void NonRegression_Situations()
    {
        var donnees = new DonneesDuJeu(Depot.SituationsDAvantLePasseur.Value);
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

    [Fact(DisplayName = "Protéger l'axe, le moyen de l'éteindre en match : avec « axe.distance_danger » à 0 dans le fichier de réglages (et « anticiper une passe », tâche 2.2i, éteinte par son interrupteur de test), le match de la graine 42 retrouve l'empreinte d'avant la tâche, 5bb6.6063.391a ; avec la valeur du fichier (25 m), il en a une autre")]
    public void DistanceDeDangerNulle_LeMatchDAvant()
    {
        string racine = Depot.CopieDesDonnees();
        string chemin = Path.Combine(racine, "donnees", "reglages", "agents.json");
        string texte = File.ReadAllText(chemin);
        var motif = new System.Text.RegularExpressions.Regex("(\"axe\\.distance_danger\":\\s*\\{\\s*\"valeur\":\\s*)[^,\\s]+,");
        Assert.Matches(motif, texte);
        File.WriteAllText(chemin, motif.Replace(texte, m => m.Groups[1].Value + "0,", 1));
        EntreeDuMatch eteint = PreparationDuMatch.Preparer(racine, "agents", "base").Entree(42, false);
        // Depuis la tâche 2.2i, « anticiper une passe » s'éteint à part (interrupteur de test) : sans elle, le moteur d'avant est retrouvé.
        // Depuis la tâche 2.4, le jeu de tête aussi (SansJeuDeTete). À savoir : R110 lit la même valeur (la zone où une tête
        // dégage) ; « axe.distance_danger » à 0 éteint donc aussi le dégagement de la tête, pas le reste du jeu de tête.
        Assert.Equal("5bb6.6063.391a", ((Fin)JournalDuMatch.Jouer(new MoteurAgents(Moteurs.ReglagesTactiquesNonLus) { SansTacleNiDribble = true, SansAccesAuPointDeCadrage = true, SansJeuDeTete = true, SansTirDeRepli = true, SansAnticipation = true, LectureDuPasseurJusquaD = true }, eteint).Last().Ligne).Empreinte);

        EntreeDuMatch allume = PreparationDuMatch.Preparer(Depot.Racine, "agents", "base").Entree(42, false);
        Assert.NotEqual("5bb6.6063.391a", ((Fin)JournalDuMatch.Jouer(Moteur(), allume).Last().Ligne).Empreinte);
    }

    [Fact(DisplayName = "Protéger l'axe : le moteur du jeu n'éteint jamais la règle : MoteurAgents.SansProtectionDeLAxe est faux tant qu'un test ne le règle pas")]
    public void LInterrupteurEstEteintParDefaut() => Assert.False(Moteur().SansProtectionDeLAxe);

    // ================================================================== RETOUCHE DU 2026-12-14 (point d'arrêt de l'axe)
    // Les attendus viennent de specs/moteur-de-match/calculs/proteger_axe-sortie.txt (version du 14, « aucun écart ») et du
    // bloc « Retouche du point d'arrêt (2026-12-14) » de la spécification. Quand un nombre vient d'une formule de la
    // règle et non du programme, le test le dit.

    private static double D((double U, double V) a, (double U, double V) b) => Math.Sqrt((a.U - b.U) * (a.U - b.U) + (a.V - b.V) * (a.V - b.V));

    /// <summary>Le plus grand déplacement d'un joueur en un pas, sur toutes les trames (mètres par pas).</summary>
    private static double PlusGrandPas(Trame[] t, string equipe, int numero)
    {
        double max = 0.0;
        for (int k = 1; k < t.Length; k++) max = Math.Max(max, D(UV(t[k - 1], equipe, numero), UV(t[k], equipe, numero)));
        return max;
    }

    // ------------------------------------------------------------------ R101 : les preneurs, S60

    [Fact(DisplayName = "R101 (preneurs), R97 (allure), S60 « axe-second-attaquant », le schéma vu par Raphaël : A4, désigné dès le pas 1, se pose en (14,07 ; −2,46), motif « cadrage » ; A5, le preneur de B10, se pose en (10,14 ; 4,35), motif « marquage », à 2,49 m de B10, côté but ; il ne couvre pas : le couvreur est A6, le milieu, qui redescend en courant et se pose en K = (10,10 ; −1,89), motif « couverture » ; aucun fermeur ; B10 n'a jamais son défenseur le plus proche à plus de 2,49 m")]
    public void R101_S60_LeSecondAttaquantEstGarde()
    {
        Partie p = Jouer("s60");
        Trame[] t = p.Trames;
        Assert.Equal(50, t[^1].Pas);
        Assert.All(Enumerable.Range(1, 49), k => Assert.Equal(4, p.Photos[k].DesignationDeA?.NumeroDuDefenseur));
        Proche((14.07, -2.46), UV(t[^1], "A", 4), "A4 au pas 50");
        Proche((10.14, 4.35), UV(t[^1], "A", 5), "A5 au pas 50");
        Proche((10.10, -1.89), UV(t[^1], "A", 6), "A6 au pas 50");
        Assert.Equal(("cadrage", "marquage", "couverture"), (Motif(t[^1], "A", 4), Motif(t[^1], "A", 5), Motif(t[^1], "A", 6)));
        Assert.All(t.Skip(1), x => Assert.Equal(("cadrage", "marquage", "couverture"), (Motif(x, "A", 4), Motif(x, "A", 5), Motif(x, "A", 6))));
        // Les pas de pose du programme (« S60, pas de pose : en courant : A4 au pas 15, A5 au pas 6, A6 au pas 28 »).
        Assert.Equal((15L, 6L, 28L), (PoseAuPas(t, "A", 4), PoseAuPas(t, "A", 5), PoseAuPas(t, "A", 6)));
        // A5 : à 2,49 m de B10, et plus près de son but que lui (côté but).
        Assert.Equal(2.49, D(UV(t[^1], "A", 5), (12, 6)), 2);
        Assert.True(D(UV(t[^1], "A", 5), (0, 0)) < D((12, 6), (0, 0)));
        // « B10 n'est jamais seul » : son défenseur le plus proche est au plus loin à 2,49 m.
        Assert.All(t, x => Assert.True(new[] { 4, 5, 6 }.Min(n => D(UV(x, "A", n), (12, 6))) <= 2.49 + Tolerance, $"Au pas {x.Pas}, B10 est seul."));
        // A6 court (allure 1, R97) : il dépasse l'allure de replacement (0,7 × 7 m/s = 0,49 m par pas).
        Assert.True(PlusGrandPas(t, "A", 6) > 0.55, $"A6 ne court pas : {PlusGrandPas(t, "A", 6)} m par pas au plus.");
        // A6 est dans le triangle B9-poteaux, derrière A4, à 6 m du porteur.
        Assert.Equal(6.0, D(UV(t[^1], "A", 6), (16, -3)), 2);
        Assert.True(DansLeTriangle(UV(t[^1], "A", 4), (16, -3)) && DansLeTriangle(UV(t[^1], "A", 6), (16, -3)));
        // La situation dit que personne n'est membre de la ligne défensive.
        Assert.Null(p.Lignes.OfType<Entete>().Single().EquipeA.Facultatifs.LigneDefensive);
        Assert.Empty(Anomalies(p));
    }

    [Fact(DisplayName = "R101, S60, variante « sans-prise » (la retouche du 14 éteinte par le fichier de la situation : le moteur du 13) : A5, le plus proche du point de couverture, lâche B10 et se pose en K = (10,10 ; −1,89) au pas 22, motif « couverture » ; A6 ne bouge que par le resserrement, vers (20 ; 0,5), motif « placement » ; B10 reste seul, à 8,12 m du défenseur le plus proche ; l'interrupteur des tests (MoteurAgents.SansLaRetoucheDeLAxeDu14) donne les mêmes trames sur S60")]
    public void R101_S60_SansPrise()
    {
        Partie p = Jouer("s60-sans-prise");
        Trame[] t = p.Trames;
        Assert.All(Enumerable.Range(1, 49), k => Assert.Equal(4, p.Photos[k].DesignationDeA?.NumeroDuDefenseur));
        Proche((14.07, -2.46), UV(t[^1], "A", 4), "A4 au pas 50");
        Proche((10.10, -1.89), UV(t[^1], "A", 5), "A5 au pas 50");
        Proche((20.0, 0.5), UV(t[^1], "A", 6), "A6 au pas 50");
        Assert.Equal(("cadrage", "couverture", "placement"), (Motif(t[^1], "A", 4), Motif(t[^1], "A", 5), Motif(t[^1], "A", 6)));
        Assert.Equal((15L, 22L, 9L), (PoseAuPas(t, "A", 4), PoseAuPas(t, "A", 5), PoseAuPas(t, "A", 6)));
        Assert.Equal(8.12, new[] { 4, 5, 6 }.Min(n => D(UV(t[^1], "A", n), (12, 6))), 2);

        Trame[] interrupteur = Jouer("s60", sansRetouche: true).Trames;
        Assert.Equal(t.Select(x => (UV(x, "A", 4), UV(x, "A", 5), UV(x, "A", 6))), interrupteur.Select(x => (UV(x, "A", 4), UV(x, "A", 5), UV(x, "A", 6))));
        Assert.NotEqual(Jouer("s60").Empreinte, p.Empreinte);
    }

    [Fact(DisplayName = "R101, S60, variantes « passe » et « passe-sans-prise » (B9 passe à B10 au pas 30) : avec la retouche, pendant le vol personne ne lâche un attaquant (A5 garde B10, A4 garde B9, A6 ferme la ligne de tir), B10 contrôle avec A5 à moins de 3 m (pression non nulle) et A5 est désigné dans les trois pas ; sans la retouche, B10 contrôle seul (pression nulle, défenseur le plus proche à plus de 5 m), tire et marque : le défaut vu par Raphaël")]
    public void R101_S60_Passe()
    {
        static Evenement Controle(Partie p) => p.Lignes.OfType<Evenement>().First(e => e.Genre == "controle" && e.Equipe == "B" && e.Joueur == 10);
        static (double U, double V) B10(Trame x) => UV(x, "B", 10);

        Partie avec = Jouer("s60-passe");
        Trame[] t = avec.Trames;
        Evenement passe = avec.Lignes.OfType<Evenement>().First(e => e.Genre == "passe");
        Assert.Equal((30L, 9, "B", "recue"), (passe.Pas, passe.Joueur!.Value, passe.Equipe!, passe.Issue!));
        Evenement c = Controle(avec);
        // Avant la passe, comme en S60 : A5 garde B10, A6 couvre.
        Assert.Equal(("cadrage", "marquage", "couverture"), (Motif(t[29], "A", 4), Motif(t[29], "A", 5), Motif(t[29], "A", 6)));
        // Pendant le vol (du pas qui suit la frappe au pas d'avant le contrôle) : A5 reste preneur de B10, A4 garde B9, A6 ferme.
        Assert.All(Enumerable.Range(31, (int)c.Pas - 31), k => Assert.Equal(("marquage", "marquage", "fermeture_axe"), (Motif(t[k], "A", 4), Motif(t[k], "A", 5), Motif(t[k], "A", 6))));
        Assert.True(D(UV(t[c.Pas], "A", 5), B10(t[c.Pas])) < 3.0, "À la réception, A5 doit être contre B10.");
        Assert.True(c.ChampPropre("pression")!.EnReel() > 0.0);
        Assert.Contains(Enumerable.Range((int)c.Pas, 4), k => avec.Photos.TryGetValue(k, out PhotoDeLInstant? ph) && ph.DesignationDeA?.NumeroDuDefenseur == 5);
        Assert.DoesNotContain(avec.Lignes.OfType<Evenement>(), e => e.Genre == "but");

        Partie sans = Jouer("s60-passe-sans-prise");
        Trame[] ts = sans.Trames;
        Evenement cs = Controle(sans);
        Assert.Equal(("cadrage", "couverture"), (Motif(ts[29], "A", 4), Motif(ts[29], "A", 5)));
        Assert.Equal(0.0, cs.ChampPropre("pression")!.EnReel());
        Assert.True(new[] { 4, 5, 6 }.Min(n => D(UV(ts[cs.Pas], "A", n), B10(ts[cs.Pas]))) > 5.0, "Sans la retouche, B10 doit recevoir seul.");
        Evenement tir = sans.Lignes.OfType<Evenement>().Single(e => e.Genre == "tir");
        Assert.Equal((10, "B", "cadre"), (tir.Joueur!.Value, tir.Equipe!, tir.Issue!));
        Assert.Contains(sans.Lignes.OfType<Evenement>(), e => e.Genre == "but" && e.Equipe == "B" && e.Joueur == 10);
    }

    [Fact(DisplayName = "R101 (preneurs), kz et le curseur serrage_marquage : même scène (B9 porteur en (16 ; −3), B10 en (12 ; 6), A7 posté en (10 ; 5), ballon dans la surface : g = 1), consigne changée, comportement différent : A7 fait la part kz = k + 0,5 × (1 − k) du chemin de (10 ; 2,94) vers M = (10,21 ; 5,11) : 0,50 au cran 1 (alors que R78 ne ferait rien), 0,65 au cran 3 (il vise (10,14 ; 4,35)), 0,80 au cran 5 ; avec axe.part_prise à 0, c'est le marquage ordinaire de R78 (0,30 au cran 3) ; le preneur court (allure 1)")]
    public void R101_Kz_EtLeSerrageDuMarquage()
    {
        Pose[] scene = { new Pose("A", 7, 10, 5), new Pose("B", 9, 16, -3, true), new Pose("B", 10, 12, 6, true) };
        (double U, double V) depart = (10.0, -1.875 + (5.0 + 1.875) * 0.7);
        double dX = Math.Sqrt(12 * 12 + 6 * 6);
        (double U, double V) m = (12 - 12 * 2 / dX, 6 - 6 * 2 / dX);
        Proche((10.21, 5.11), m, "le point de marquage du programme");
        (double U, double V) A(double kz) => (depart.U + kz * (m.U - depart.U), depart.V + kz * (m.V - depart.V));

        Scene cran3 = Jouer(scene, tactiqueA: "base-442");
        Proche((10.14, 4.35), cran3.Vise("A", 7).Cible, "A7 au cran 3 (le nombre du programme pour A5)");
        Proche(A(0.65), cran3.Vise("A", 7).Cible, "A7 au cran 3");
        Assert.Equal("marquage", cran3.Vise("A", 7).Motif);
        Assert.Equal(1.0, cran3.Deplacement("A", 7).Allure);
        Assert.Equal(0.7, cran3.Deplacement("A", 7, sansRetouche: true).Allure, 9);

        Scene cran1 = Jouer(scene, tactiqueA: "base-442-serrage-7-a-1");
        Proche(A(0.50), cran1.Vise("A", 7).Cible, "A7 au cran 1");
        Assert.Equal("marquage", cran1.Vise("A", 7).Motif);
        // Moteur du 13, cran 1 : k = 0, R78 ne fait rien (axe.nombre_fermeurs à 0 pour ne lire que le marquage : sans
        // preneur, le moteur du 13 faisait de A7 un fermeur).
        Scene cran1SansFermeur = Jouer(scene, tactiqueA: "base-442-serrage-7-a-1", reglages: "\"axe.nombre_fermeurs\": 0");
        Proche(depart, cran1SansFermeur.Vise("A", 7, sansRetouche: true).Cible, "A7 au cran 1, moteur du 13");
        Proche(A(0.50), cran1SansFermeur.Vise("A", 7).Cible, "A7 au cran 1, sans fermeur");

        Scene cran5 = Jouer(scene, tactiqueA: "base-442-serrage-7-a-5");
        Proche(A(0.80), cran5.Vise("A", 7).Cible, "A7 au cran 5");

        Scene sansPrise = Jouer(scene, tactiqueA: "base-442", reglages: "\"axe.part_prise\": 0");
        Proche(A(0.30), sansPrise.Vise("A", 7).Cible, "A7 au cran 3, axe.part_prise à 0");
    }

    [Fact(DisplayName = "R101 (preneurs), l'ordre et l'unicité : les attaquants sont pris du plus proche du but au plus éloigné, un défenseur garde au plus un attaquant : B11 en (11 ; 7) (13,04 m du but) passe avant B10 en (12 ; 6) (13,42 m) et reçoit A7, pourtant plus près de B10 ; B10 reste sans preneur ; avec un second défenseur, A8, chacun a le sien ; le porteur n'est jamais « à garder » ; un attaquant hors de la zone (à plus de 25 m du but) non plus")]
    public void R101_Preneurs_OrdreEtUnicite()
    {
        (double U, double V) M((double U, double V) x) { double d = Math.Sqrt(x.U * x.U + x.V * x.V); return (x.U - x.U * 2 / d, x.V - x.V * 2 / d); }
        (double U, double V) depart7 = (10.0, -1.875 + (5.0 + 1.875) * 0.7);
        (double U, double V) Cible((double U, double V) t, (double U, double V) x) => (t.U + 0.65 * (M(x).U - t.U), t.V + 0.65 * (M(x).V - t.V));

        Scene un = Jouer(new[] { new Pose("A", 7, 10, 5), new Pose("B", 9, 16, -3, true), new Pose("B", 10, 12, 6, true), new Pose("B", 11, 11, 7, true) }, tactiqueA: "base-442");
        Proche(Cible(depart7, (11, 7)), un.Vise("A", 7).Cible, "A7 garde B11, le plus proche du but");

        // A8 posté en (13 ; 8) : resserré autour de la ligne ballon-but (v = −3 × 13 / 16 au même u), il est à moins de 8 m de B10.
        (double U, double V) depart8 = (13.0, -2.4375 + (8.0 + 2.4375) * 0.7);
        Scene deux = Jouer(new[] { new Pose("A", 7, 10, 5), new Pose("A", 8, 13, 8), new Pose("B", 9, 16, -3, true), new Pose("B", 10, 12, 6, true), new Pose("B", 11, 11, 7, true) }, tactiqueA: "base-442");
        Assert.Null(deux.Partie.Photos[1].DesignationDeA?.NumeroDuDefenseur);
        // B11 d'abord : le plus proche de lui parmi A7 (4,18 m) et A8 (2,39 m) est A8 ; B10 prend alors A7.
        Proche(Cible(depart8, (11, 7)), deux.Vise("A", 8).Cible, "A8 garde B11");
        Proche(Cible(depart7, (12, 6)), deux.Vise("A", 7).Cible, "A7 garde B10");
        Assert.Equal(("marquage", "marquage"), (deux.Vise("A", 7).Motif, deux.Vise("A", 8).Motif));

        // Le porteur seul près du but : personne à garder, A7 est libre et vient fermer (motif « fermeture_axe »).
        Scene seul = Jouer(new[] { new Pose("A", 7, 10, 5), new Pose("B", 9, 16, -3, true) }, tactiqueA: "base-442");
        Assert.Equal("fermeture_axe", seul.Vise("A", 7).Motif);
        // Un attaquant à 26 m du centre du but, hors de la zone : pas « à garder » ; A7 vient fermer aussi.
        Scene loin = Jouer(new[] { new Pose("A", 7, 10, 5), new Pose("B", 9, 16, -3, true), new Pose("B", 10, 10, 24, true) }, tactiqueA: "base-442");
        Assert.Equal("fermeture_axe", loin.Vise("A", 7).Motif);
    }

    [Fact(DisplayName = "R101, le couvreur est pris parmi les joueurs libres : dans S60 sans A6 (A7 désigné sur B9, A8 preneur de B10), il ne reste personne : pas de couvreur, A8 garde B10 en (10,14 ; 4,35), motif « marquage » ; avec le moteur du 13, A8 lâche B10 et va couvrir en K = (10,10 ; −1,89)")]
    public void R101_SansJoueurLibre_PersonneNeCouvre()
    {
        Scene s = Jouer(new[] { new Pose("A", 7, 11, -4), new Pose("A", 8, 10, 5), new Pose("B", 9, 16, -3, true), new Pose("B", 10, 12, 6, true) }, tactiqueA: "base-442");
        Assert.Equal(7, s.Partie.Photos[1].DesignationDeA?.NumeroDuDefenseur);
        PhotoDeLInstant pas1 = s.Partie.Photos[1];
        Proche((14.07, -2.46), s.Vise("A", 7, pas1).Cible, "A7, désigné");
        Proche((10.14, 4.35), s.Vise("A", 8, pas1).Cible, "A8, preneur");
        Assert.Equal(("cadrage", "marquage"), (s.Vise("A", 7, pas1).Motif, s.Vise("A", 8, pas1).Motif));

        Proche((10.10, -1.89), s.Vise("A", 8, pas1, sansRetouche: true).Cible, "A8, moteur du 13");
        Assert.Equal("couverture", s.Vise("A", 8, pas1, sansRetouche: true).Motif);
    }

    [Fact(DisplayName = "R101 (preneurs) et R97 (allure), ballon mort : pendant un ballon mort dont la remise est attendue près du but, les preneurs jouent (A7 garde B10, motif « marquage », même cible), mais personne ne court avant la remise : allure de R28 (0,7 au cran 3), contre 1 ballon en jeu")]
    public void R101_BallonMort_PreneursSansCourir()
    {
        Scene s = Jouer(new[] { new Pose("A", 7, 10, 5), new Pose("B", 9, 16, -3, true), new Pose("B", 10, 12, 6, true) }, tactiqueA: "base-442");
        // B9 est écarté de la scène (loin, hors zone) : il ne tient plus le ballon ; le lieu de la remise reste celui du ballon.
        PhotoDeLInstant mort = s.Photo with
        {
            Joueurs = s.Photo.Joueurs.Select(j => j.Equipe == "B" && j.Numero == 9 ? j with { X = 0.0, Y = 30.0 } : j).ToArray(),
            Ballon = s.Photo.Ballon with { Etat = BallonSurLeTerrain.Mort, EquipeDuPorteur = null, NumeroDuPorteur = null },
            RemiseAttendue = new RemiseVue("coup_franc", "B", s.Photo.Ballon.X, s.Photo.Ballon.Y, s.Photo.Pas, null),
        };
        Deplacement enJeu = s.Deplacement("A", 7), arrete = s.Deplacement("A", 7, mort);
        Assert.Equal(("marquage", "marquage"), (enJeu.Motif, arrete.Motif));
        Proche((10.14, 4.35), (arrete.CibleX + 52.5, -arrete.CibleY), "A7, ballon mort");
        Assert.Equal(1.0, enJeu.Allure);
        Assert.Equal(0.7, arrete.Allure, 9);
    }

    // ------------------------------------------------------------------ R99 : la ligne ne reste pas plus haut que le ballon

    [Fact(DisplayName = "R99 (uL), R100 (sans « uT < uB »), S50, variante « ballon-bas » : B9 en (6 ; 10), A4 meneur de la ligne posté en (8 ; −3), A5 membre posté en (8 ; 3), cran 1 : la ligne descend de u = 8 à uL = 6 ; A5 se pose en (5,00 ; 5,61) au pas 16 et A4 en (5,00 ; 1,63) au pas 19, motif « fermeture_axe » dès le pas 1, en courant (allure 1 tant qu'ils sont plus haut que le ballon, u > 6 : R107 ne change que l'allure, tour 2 du 2026-12-15) ; aucun n'est plus haut que le ballon ; ils ne sont pas dans le triangle (ballon excentré, q < 1 : voulu) ; avant la retouche ils restaient en (8 ; 0,90) et (8 ; 5,10), sans fermeur. R115 éteinte (MoteurAgents.SansAccesAuPointDeCadrage) : depuis R115 (2026-12-15), A5, dont la course jusqu'au point de cadrage tient dans son rayon de 4 m (point 108), sort sur le porteur au pas 11 (test suivant)")]
    public void R99_S50_BallonBas()
    {
        Partie p = Jouer("s50-ballon-bas", sansAcces: true);
        Trame[] t = p.Trames;
        Assert.Equal(40, t[^1].Pas);
        Assert.All(p.Photos.Values, x => Assert.Null(x.DesignationDeA?.NumeroDuDefenseur));
        Proche((5.00, 1.63), UV(t[^1], "A", 4), "A4 au pas 40");
        Proche((5.00, 5.61), UV(t[^1], "A", 5), "A5 au pas 40");
        Assert.All(t.Skip(1), x => Assert.Equal(("fermeture_axe", "fermeture_axe"), (Motif(x, "A", 4), Motif(x, "A", 5))));
        // R107 (tour 2 du 2026-12-15) : tant qu'un membre de la ligne est plus haut que le ballon (u > 6 dans l'état du pas)
        // avec sa cible de fermeur derrière lui, il y court (allure 1) en gardant son motif. Lu sur la Décision, photo par
        // photo, construite comme la boucle (postes, ligne A4-A5 menée par A4, B9 figé).
        var postes = new[] { new PosteImpose("A", 4, 8.0 - 52.5, 3.0), new PosteImpose("A", 5, 8.0 - 52.5, -3.0) };
        PhotoDeLInstant ph0 = p.Photos[0];
        JoueurVu V0(int n) => ph0.Joueurs.Single(j => j.Equipe == "A" && j.Numero == n);
        var lignes = new[] { new LigneImposee("A", new[] { V0(4).Emplacement!.Value, V0(5).Emplacement!.Value }, V0(4).Emplacement) };
        int hauts = 0;
        foreach (PhotoDeLInstant ph in p.Photos.Values)
        {
            var d = new DecisionDesJoueurs(new LecteurDeReglages(p.Entree.ReglagesMoteur), 105.0, 68.0,
                new[] { new EquipeDeDecision("A", p.Entree.Equipes.A.Tactique), new EquipeDeDecision("B", p.Entree.Equipes.B.Tactique) },
                postes, new[] { ("B", 9) }, lignes) { SansAccesAuPointDeCadrage = true };
            d.Preparer(ph);
            foreach (int n in new[] { 4, 5 })
            {
                JoueurVu j = ph.Joueurs.Single(x => x.Equipe == "A" && x.Numero == n);
                Deplacement dep = d.Decider(ph, j, Hasard.Flux(1, "decision")).Deplacement;
                Assert.Equal("fermeture_axe", dep.Motif);
                if (j.X + 52.5 > 6.0) { hauts++; Assert.Equal(1.0, dep.Allure); }
            }
        }
        Assert.True(hauts > 0);
        // Les pas de pose du programme (« ballon-bas, pas de pose : en courant : A4 au pas 19, A5 au pas 16 »).
        Assert.Equal((19L, 16L), (PoseAuPas(t, "A", 4), PoseAuPas(t, "A", 5)));
        Assert.True(UV(t[^1], "A", 4).U <= 6.0 && UV(t[^1], "A", 5).U <= 6.0);
        // A5 va vers le ballon (son v monte au-dessus de 5,10).
        Assert.True(UV(t[^1], "A", 5).V > 5.10);
        Assert.False(DansLeTriangle(UV(t[^1], "A", 4), (6, 10)) || DansLeTriangle(UV(t[^1], "A", 5), (6, 10)));
        // La cible de A5 est à 4,51 m du ballon : le plancher de 2 m vaut pour F, pas pour la cible.
        Assert.Equal(4.51, D(UV(t[^1], "A", 5), (6, 10)), 1);
        Entete entete = p.Lignes.OfType<Entete>().Single();
        Assert.Equal(new[] { 4, 5 }, entete.EquipeA.Facultatifs.LigneDefensive);
        Assert.Equal(4, entete.EquipeA.Facultatifs.MeneurLigne);
        Assert.Empty(Anomalies(p));

        // Avant la retouche (moteur du 13) : aucun fermeur, ils restent 2 m plus haut que le ballon.
        Trame[] du13 = Jouer("s50-ballon-bas", sansRetouche: true).Trames;
        Proche((8.0, 0.90), UV(du13[^1], "A", 4), "A4, moteur du 13");
        Proche((8.0, 5.10), UV(du13[^1], "A", 5), "A5, moteur du 13");
        Assert.DoesNotContain("fermeture_axe", new[] { Motif(du13[^1], "A", 4), Motif(du13[^1], "A", 5) });
    }

    [Fact(DisplayName = "R99 (uL) : le plancher de 5,5 m et l'entrée progressive : ballon en (3 ; 10), la ligne postée à u = 8 descend à uL = 5,5 (la surface de but), pas à 3 ; ballon plus haut que la ligne (14 ; 0), elle garde le u du meneur ; ballon sous la ligne mais hors zone ((2 ; 30), à 30 m du but), elle le garde aussi ; le meneur que uL déplace porte « alignement »")]
    public void R99_ULigne_PlancherEtHorsZone()
    {
        // axe.nombre_fermeurs à 0 : on ne lit que R99 et R77.
        const string sansFermeur = "\"axe.nombre_fermeurs\": 0";
        Scene bas = S50AvecLeBallonEn(3, 10, sansFermeur);
        Assert.Equal((5.5, 5.5), (bas.Vise("A", 4).Cible.U, bas.Vise("A", 5).Cible.U));
        Assert.Equal(("alignement", "alignement"), (bas.Vise("A", 4).Motif, bas.Vise("A", 5).Motif));
        Assert.Equal(8.0, bas.Vise("A", 4, sansRetouche: true).Cible.U);
        // Le membre de la ligne que R99 fait descendre court (allure 1 quand h = 1) ; le moteur du 13 le laissait à l'allure de R28.
        Assert.Equal(1.0, bas.Deplacement("A", 4).Allure);
        Assert.True(bas.Deplacement("A", 4, sansRetouche: true).Allure < 1.0);

        Scene haut = S50AvecLeBallonEn(14, 0, sansFermeur);
        Assert.Equal((8.0, 8.0), (haut.Vise("A", 4).Cible.U, haut.Vise("A", 5).Cible.U));
        // Ballon devant la ligne, joueur sans rôle : l'allure reste celle de R28.
        Assert.Equal(haut.Deplacement("A", 4, sansRetouche: true).Allure, haut.Deplacement("A", 4).Allure);

        Scene horsZone = S50AvecLeBallonEn(2, 30, sansFermeur);
        Assert.Equal((8.0, 8.0), (horsZone.Vise("A", 4).Cible.U, horsZone.Vise("A", 5).Cible.U));
    }

    // ------------------------------------------------------------------ R100 : plancher de F, condition retirée, q depuis la ligne

    [Theory(DisplayName = "R100, « ligne proche du ballon » (décision du tour 2 de la retouche) : ballon en (14 ; 0), centraux postés en (u ; ±7) : de 6 à 2 m derrière le ballon, A4 vise exactement la cible du moteur du 13, dans le triangle ; à 1 m, le plancher de 2 m joue : (12,02 ; −0,26) au lieu de (12,39 ; −0,21) le 13")]
    [InlineData(8.0, 7.47, -0.85, 7.47, -0.85)]
    [InlineData(9.0, 8.45, -0.72, 8.45, -0.72)]
    [InlineData(10.0, 9.44, -0.60, 9.44, -0.60)]
    [InlineData(11.0, 10.42, -0.47, 10.42, -0.47)]
    [InlineData(12.0, 11.40, -0.34, 11.40, -0.34)]
    [InlineData(13.0, 12.02, -0.26, 12.39, -0.21)]
    public void R100_LigneProcheDuBallon(double uDeLaLigne, double u, double v, double uDu13, double vDu13)
    {
        Scene s = S50AvecLeBallonEn(14, 0, uDesCentraux: uDeLaLigne);
        ((double U, double V) a4, string m4) = s.Vise("A", 4);
        ((double U, double V) a5, string m5) = s.Vise("A", 5);
        Proche((u, v), a4, "A4");
        Proche((u, -v), a5, "A5, le symétrique");
        Assert.Equal(("fermeture_axe", "fermeture_axe"), (m4, m5));
        Assert.True(DansLeTriangle(a4, (14, 0)) && DansLeTriangle(a5, (14, 0)));
        (double U, double V) du13 = s.Vise("A", 4, sansRetouche: true).Cible;
        Proche((uDu13, vDu13), du13, "A4, moteur du 13");
        if (uDeLaLigne < 13.0) Assert.Equal(du13, a4);
        else Assert.Equal(2.0, D((14, 0), a4), 2);
    }

    [Fact(DisplayName = "R100, la condition « uT < uB » est retirée, et le recul se mesure depuis la ligne : ballon en (14 ; 0), A4 (la ligne) posté en (12 ; −7), A7, un milieu, posté en (16 ; 5), plus haut que le ballon : il ferme la moitié du but de son côté, F est le point à 2 m du ballon (12,02 ; 0,26) ; revenir jusqu'à la ligne est libre (uF est au-dessus de uL − 1 m : q = 1), il vise F, dans le triangle ; mesuré depuis le joueur (formule du 13), il n'aurait fait que le quart du chemin ; moteur du 13 : il n'est pas candidat et reste en (16 ; 3,5)")]
    public void R100_SansLaConditionPlusBasQueLeBallon()
    {
        Scene s = Jouer(new[] { new Pose("A", 4, 12, -7), new Pose("A", 7, 16, 5), new Pose("B", 9, 14, 0, true) });
        // F : calcul de la règle (le programme n'a pas ce cas) : G* = (0 ; 1,83), le point du segment [B, G*] à 2 m de B.
        double longueur = Math.Sqrt(14 * 14 + 1.83 * 1.83);
        (double U, double V) f = (14 - 14 * 2 / longueur, 1.83 * 2 / longueur);
        ((double U, double V) cible, string motif) = s.Vise("A", 7);
        Proche(f, cible, "A7, plus haut que le ballon");
        Proche((12.02, 0.26), cible, "A7");
        Assert.Equal("fermeture_axe", motif);
        Assert.True(DansLeTriangle(cible, (14, 0)));
        Assert.Equal(1.0, s.Deplacement("A", 7).Allure);

        ((double U, double V) du13, string motifDu13) = s.Vise("A", 7, sansRetouche: true);
        Proche((16.0, 3.5), du13, "A7, moteur du 13");
        Assert.Equal("placement", motifDu13);

        // Un membre de la ligne plus haut que le ballon : la ligne descend à la hauteur du ballon (uL = 14), puis il
        // ferme, retenu à 1 m sous la ligne : u = 13 exactement. Depuis R107 (2026-12-15), plus haut que le ballon (u 20 > 14)
        // avec sa cible derrière lui (13 ≤ 14), il y court, allure 1, en gardant le motif « fermeture_axe » (tour 2 du 15 :
        // R107 ne change que l'allure) ; sa cible ne change pas. R107 éteinte : le même motif.
        Scene ligne = Jouer(new[] { new Pose("A", 4, 20, 3), new Pose("B", 9, 14, 0, true) });
        ((double U, double V) a4, string m4) = ligne.Vise("A", 4);
        Assert.Equal(13.0, a4.U, 9);
        Assert.Equal("fermeture_axe", m4);
        Assert.Equal(1.0, ligne.Deplacement("A", 4).Allure);
        Assert.Equal("fermeture_axe", ligne.DecisionSansCompensation().Decider(ligne.Photo, ligne.Photo.Joueurs.Single(j => j.Equipe == "A" && j.Numero == 4), Hasard.Flux(1, "decision")).Deplacement.Motif);
    }

    // ------------------------------------------------------------------ l'interrupteur « sans la retouche du 14 »

    private static Valeur ReferencesAvantLaRetouche() =>
        Valeur.LireJson(File.ReadAllText(Path.Combine(Depot.Racine, "tests", "references", "empreintes-avant-retouche-axe.json")));

    private static MoteurAgents MoteurDu13() => new(Moteurs.ReglagesTactiquesNonLus) { SansTacleNiDribble = true, SansAccesAuPointDeCadrage = true, SansJeuDeTete = true, SansTirDeRepli = true, SansLaRetoucheDeLAxeDu14 = true, SansAnticipation = true, LectureDuPasseurJusquaD = true };

    /// <summary>Les situations dont le fichier a changé le 14 (S51 : A5 sorti de la ligne défensive, ce que l'en-tête écrit) : leur empreinte du 13 ne peut plus être retrouvée.</summary>
    private static readonly string[] FichiersChangesLe14 = { "s51" };

    [Fact(DisplayName = "Retouche du 14, non-régression : avec la retouche éteinte (MoteurAgents.SansLaRetoucheDeLAxeDu14, hors du fichier de réglages), les situations du 13 retrouvent exactement leur empreinte du 13 (tests/references/empreintes-avant-retouche-axe.json, relevées dans les journaux du 13) : 74 sur 75, S51 exceptée (son fichier a changé : A5 n'est plus membre de la ligne)")]
    public void Retouche_NonRegression_Situations()
    {
        var donnees = new DonneesDuJeu(Depot.SituationsDAvantLePasseur.Value);
        Valeur situations = ReferencesAvantLaRetouche().Chercher("situations")!;
        Assert.Equal(75, situations.Champs.Count);
        var ecarts = new List<string>();
        foreach (Champ c in situations.Champs)
        {
            if (FichiersChangesLe14.Contains(c.Nom)) continue;
            EntreeDuMatch entree = CommandeSituation.Entree(donnees, Moteur(), donnees.LireSituation(c.Nom), 1);
            string obtenue = ((Fin)JournalDuMatch.Jouer(MoteurDu13(), entree).Last().Ligne).Empreinte;
            if (obtenue != c.Valeur.EnTexte()) ecarts.Add($"{c.Nom} : {c.Valeur.EnTexte()} attendue, {obtenue} obtenue");
        }
        Assert.True(ecarts.Count == 0, "Situations changées avec la retouche éteinte : " + string.Join(" ; ", ecarts));
    }

    [Theory(DisplayName = "Retouche du 14, non-régression : avec la retouche éteinte, les matchs des graines 1, 42, 43, 2026 et 18 retrouvent exactement l'empreinte du 13 (e872.1582.08ea pour la graine 42, 3819.d398.ac05 pour la 18) ; avec la retouche, le match en a une autre")]
    [InlineData(1L)]
    [InlineData(42L)]
    [InlineData(43L)]
    [InlineData(2026L)]
    [InlineData(18L)]
    public void Retouche_NonRegression_Matchs(long graine)
    {
        string attendue = ReferencesAvantLaRetouche().Chercher("graines")!.Chercher(graine.ToString(CultureInfo.InvariantCulture))!.EnTexte();
        if (graine == 42) Assert.Equal("e872.1582.08ea", attendue);
        if (graine == 18) Assert.Equal("3819.d398.ac05", attendue);
        EntreeDuMatch entree = PreparationDuMatch.Preparer(Depot.Racine, "agents", "base").Entree(graine, false);
        Assert.Equal(attendue, ((Fin)JournalDuMatch.Jouer(MoteurDu13(), entree).Last().Ligne).Empreinte);
        if (graine == 42) Assert.NotEqual(attendue, ((Fin)JournalDuMatch.Jouer(Moteur(), entree).Last().Ligne).Empreinte);
    }

    [Fact(DisplayName = "Retouche du 14 : le moteur du jeu n'éteint jamais la retouche (MoteurAgents.SansLaRetoucheDeLAxeDu14 est faux tant qu'un test ne le règle pas) ; les deux interrupteurs ensemble redonnent le moteur d'avant l'axe (5bb6.6063.391a pour la graine 42)")]
    public void Retouche_LInterrupteurEstEteintParDefaut()
    {
        Assert.False(Moteur().SansLaRetoucheDeLAxeDu14);
        EntreeDuMatch entree = PreparationDuMatch.Preparer(Depot.Racine, "agents", "base").Entree(42, false);
        var lesDeux = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus) { SansTacleNiDribble = true, SansAccesAuPointDeCadrage = true, SansJeuDeTete = true, SansTirDeRepli = true, SansProtectionDeLAxe = true, SansLaRetoucheDeLAxeDu14 = true, SansAnticipation = true, LectureDuPasseurJusquaD = true };
        Assert.Equal("5bb6.6063.391a", ((Fin)JournalDuMatch.Jouer(lesDeux, entree).Last().Ligne).Empreinte);
    }

    // ------------------------------------------------------------------ les clés nouvelles d'une situation

    [Fact(DisplayName = "Situations, clés facultatives du 14 : « lignes_defensives », « regles_eteintes » et « au_pas » portent le même nom dans Données et dans le moteur ; les exemples des messages d'erreur sont acceptés tels quels ; une situation sans ces clés garde son départ")]
    public void Situations_LesClesNouvelles()
    {
        Assert.Equal(LectureDesSituations.CleDesLignesDefensives, MoteurAgents.CleDesLignesDefensives);
        Assert.Equal(LectureDesSituations.CleDesReglesEteintes, MoteurAgents.CleDesReglesEteintes);
        // R106 et R107 (2026-12-15) : « compensation », pour les variantes « sans-compensation » de S57 et S62 ; R115 (même
        // jour) : « acces_au_point_de_cadrage », pour les variantes « sans-regle » et « arret-sans-regle » de S63. Tâche 2.4 : les
        // cinq règles du jeu de tête, « duel_aerien » (R85), « point_de_tete » (R108), « tete_sans_duel » (R109) et
        // « degagement_de_la_tete » (R110 et R111), puis « couverture_du_duel » (R112) ; « s58-sans-regle » éteint les quatre dernières.
        // Puis « tir_de_repli » (R113, 2026-12-15 ; « s59-sans-regle »).
        Assert.Equal(new[] { MoteurAgents.RegleRetoucheDeLAxeDu14, MoteurAgents.RegleAnticipation, MoteurAgents.RegleCompensation, MoteurAgents.RegleAccesAuPointDeCadrage,
            MoteurAgents.RegleDuelAerien, MoteurAgents.ReglePointDeTete, MoteurAgents.RegleTeteSansDuel, MoteurAgents.RegleDegagementDeLaTete,
            MoteurAgents.RegleCouvertureDuDuel, MoteurAgents.RegleTirDeRepli }, LectureDesSituations.ReglesQuOnPeutEteindre);
        // La retouche du va-et-vient de R115 (tour 2), éteinte par défaut depuis le 15 (décision de Raphaël) : une situation
        // l'allume par « regles_allumees » (S64).
        Assert.Equal(LectureDesSituations.CleDesReglesAllumees, MoteurAgents.CleDesReglesAllumees);
        // Puis les trois règles du cycle 2.6, lot 1 (R116 à R118, 2026-12-16), éteintes par défaut.
        // Puis les sept du cycle 2.6, lot 2 (R119 à R125, même jour), éteintes par défaut.
        Assert.Equal(new[] { MoteurAgents.RegleRetoucheDuVaEtVient, MoteurAgents.RegleOmbreDeCouverture, MoteurAgents.RegleRepartitionDesLignes, MoteurAgents.RegleLignesDejaFermees,
            MoteurAgents.RegleSortieCouverte, MoteurAgents.RegleAngleDeSortie, MoteurAgents.RegleCouvreurAuPoint, MoteurAgents.ReglePartageDeLaLigne,
            MoteurAgents.RegleProfondeurDeSortie, MoteurAgents.RegleApprocheFreinee, MoteurAgents.RegleResserrementDeLaLigne,
            // Puis les cinq du chantier 1 (R126 à R130, pressing sur la passe, 2026-12-20), éteintes par défaut.
            MoteurAgents.ReglePressionSurLaPasse, MoteurAgents.RegleDeclencheursDePression, MoteurAgents.RegleSortantEngage, MoteurAgents.RegleMargeDeMaintien,
            MoteurAgents.RegleFuiteSeule,
            // Puis les neuf du chantier 2 (R131 à R139, le tir et le gardien, 2026-12-20), éteintes par défaut.
            MoteurAgents.RegleDispersionDuTir, MoteurAgents.ReglePiedDuTir, MoteurAgents.RegleChanceDuTirUnique, MoteurAgents.RegleChoixDeLaVisee, MoteurAgents.RegleArretDuGardien,
            MoteurAgents.RegleGardienBissectrice, MoteurAgents.RegleGardienMonte, MoteurAgents.RegleGardienSortOuTient, MoteurAgents.RegleGardienAttributsDeCourse,
            // Puis les neuf du chantier 3 (R140 à R148, la valeur du jeu du porteur, 2026-12-21), éteintes par défaut.
            MoteurAgents.RegleUniteDeBut, MoteurAgents.RegleLieuLitLaDefense, MoteurAgents.RegleCourseLibre, MoteurAgents.ReglePerteLue, MoteurAgents.RegleAttenteDuDemarquage,
            MoteurAgents.RegleDribbleCommeLeDuel, MoteurAgents.RegleCentreAileLibre, MoteurAgents.RegleConduiteLeLongDeLAile, MoteurAgents.RegleSansTirDeRepli,
            // Puis les neuf du chantier 4 (R149 à R157, la défense collective, 2026-12-21), éteintes par défaut.
            MoteurAgents.RegleMenaceSansBallon, MoteurAgents.RegleBlocQuiGlisse, MoteurAgents.RegleLigneQuiRecule, MoteurAgents.RegleEngagementCouvert, MoteurAgents.RegleCouvreurPremierArrive,
            MoteurAgents.RegleResserrementEnZone, MoteurAgents.RegleCorpsQuiBloque, MoteurAgents.RegleDefenseProjetee, MoteurAgents.RegleGardienEntreSesPoteaux,
            // Puis les six du lot de corrections du diagnostic (R158 à R163, 2026-12-21), éteintes par défaut.
            MoteurAgents.ReglePorteeEstimee, MoteurAgents.RegleFrappeQuiMonte, MoteurAgents.RegleFermetureDuPorteurLibre, MoteurAgents.RegleSortieGardee,
            MoteurAgents.RegleGardienQuiAnticipe, MoteurAgents.RegleGardienQuiFermeLAngle,
            // Puis les six du lot « valeur de la possession » (R164 à R169, 2026-12-21), éteintes par défaut.
            MoteurAgents.ReglePossessionAPlusieursCoups, MoteurAgents.RegleMemeTirPartout, MoteurAgents.RegleConduiteCommeLeDuel, MoteurAgents.RegleAttenteCommeLeDuel,
            MoteurAgents.RegleTirConsommeLaPossession, MoteurAgents.RegleAttenteSansLeMemeTir,
            // Puis l'interrupteur de la reprise du même lot (le duel prévu « comme le moteur », DP1 à DP5), éteint par défaut.
            MoteurAgents.RegleDuelPrevuCommeLeMoteur,
            // Puis les quatre du chantier 5, « contacts et duels » (R170 à R173, 2026-12-21), éteintes par défaut.
            MoteurAgents.RegleTeteASaPortee, MoteurAgents.ReglePremierContactDispute, MoteurAgents.RegleFauteSurDribble, MoteurAgents.RegleFauteAerienne,
            // Puis les douze du lot « jeu ouvert » (R174 à R185, 2026-12-22), éteintes par défaut.
            MoteurAgents.RegleReceptionDisputee, MoteurAgents.RegleEspaceQuiVaut, MoteurAgents.RegleSuiteDuChoc, MoteurAgents.RegleCentreVersUnPartenaire,
            MoteurAgents.RegleTeteAuBut, MoteurAgents.RegleAppelsDansLaSurface, MoteurAgents.RegleRetardQuiRalentit, MoteurAgents.RegleSuivantQuiSort,
            MoteurAgents.RegleTacleSurLaSituation, MoteurAgents.RegleFauteDuRetard, MoteurAgents.RegleDernierQuiEngage, MoteurAgents.ReglePremiereTouche,
            // Puis les sept du lot 12, « gardien, visée, soutien » (R186 à R192, 2026-12-22), éteintes par défaut.
            MoteurAgents.RegleGardienQuiReagit, MoteurAgents.RegleViseeParZone, MoteurAgents.RegleSoutien, MoteurAgents.RegleArriveeDeLaDeuxiemeLigne,
            MoteurAgents.RegleEntreLesLignes, MoteurAgents.RegleDecrochageOuProfondeur, MoteurAgents.RegleInterieurOuLargeur,
            // Puis les cinq du lot 13, « le gardien au moment du tir » (R193 à R197, 2026-12-22), éteintes par défaut.
            MoteurAgents.RegleGardienQuiSuitLaPasse, MoteurAgents.RegleGardienQuiGardeLaPasse, MoteurAgents.RegleGardienPose, MoteurAgents.RegleContrePiedDuGardien,
            MoteurAgents.ReglePauseQuiEffaceLesDuels,
            MoteurAgents.RegleDefenseQuiLitLArrivee, MoteurAgents.RegleFermetureDesLaFrappe, MoteurAgents.ReglePressionDeFace, MoteurAgents.RegleRetourDefensif,
            // Puis les neuf noms nouveaux du lot 15 (R202 à R205 et R207 à R211, coups de pied arrêtés et cartons, 2026-12-23), éteints par défaut ; R206 est R178, déjà dans la liste (« tete_au_but »).
            MoteurAgents.ReglePenalty, MoteurAgents.RegleCorner, MoteurAgents.RegleArretRepousse, MoteurAgents.ReglePlacementSurCorner, MoteurAgents.RegleCoupFrancDirect,
            MoteurAgents.RegleMur, MoteurAgents.RegleCoupFrancDansLaSurface, MoteurAgents.RegleCartons, MoteurAgents.RegleExclusion }, LectureDesSituations.ReglesQuOnPeutAllumer);
        Assert.Equal(LectureDesSituations.CleDuPasDuGeste, ImpositionsDeLaSituation.CleDuPasDuGeste);

        // Les exemples écrits dans les messages d'erreur, tels quels.
        Scene s = S50AvecLeBallonEnAvecCles("\"lignes_defensives\": { \"A\": { \"membres\": [4, 5], \"meneur\": 4 } },\n  \"regles_eteintes\": [\"axe_retouche_du_14\"]");
        Entete e = s.Partie.Lignes.OfType<Entete>().Single();
        Assert.Equal(new[] { 4, 5 }, e.EquipeA.Facultatifs.LigneDefensive);
        Assert.Equal(4, e.EquipeA.Facultatifs.MeneurLigne);

        var donnees = new DonneesDuJeu(Depot.Racine);
        Assert.Null(donnees.LireSituation("s50").Depart.Chercher(MoteurAgents.CleDesLignesDefensives));
        Assert.Null(donnees.LireSituation("s50").Depart.Chercher(MoteurAgents.CleDesReglesEteintes));
        Assert.Equal("[\"axe_retouche_du_14\"]", donnees.LireSituation("s60-sans-prise").Depart.Chercher(MoteurAgents.CleDesReglesEteintes)!.EnJson());
        Assert.Equal("{\"A\":{\"membres\":[],\"meneur\":null}}", donnees.LireSituation("s60").Depart.Chercher(MoteurAgents.CleDesLignesDefensives)!.EnJson());
    }

    private static Scene S50AvecLeBallonEnAvecCles(string cles) =>
        Jouer(new[] { new Pose("A", 4, 8, -7), new Pose("A", 5, 8, 7), new Pose("B", 9, 14, 0, true) }, cles: cles);

    [Theory(DisplayName = "Situations, clés facultatives du 14 : une clé mal écrite est refusée en français, avec le nom de la clé et un exemple")]
    [InlineData("\"lignes_defensives\": { \"A\": { \"membres\": [4, 5], \"meneur\": 7 } }", "meneur", "doit être l'un des membres")]
    [InlineData("\"lignes_defensives\": { \"A\": { \"membres\": [4, 5], \"meneur\": null } }", "meneur", "a un meneur")]
    [InlineData("\"lignes_defensives\": { \"A\": { \"membres\": [4, 6], \"meneur\": 4 } }", "membres", "n'est pas posé")]
    [InlineData("\"lignes_defensives\": { \"C\": { \"membres\": [], \"meneur\": null } }", "lignes_defensives", "« A » ou « B »")]
    [InlineData("\"regles_eteintes\": [\"tout\"]", "regles_eteintes", "axe_retouche_du_14")]
    [InlineData("\"regles_eteintes\": []", "regles_eteintes", "au moins un nom")]
    public void Situations_UneCleMalEcriteEstRefusee(string cles, string cle, string morceau)
    {
        ErreurDeDonnees e = Assert.Throws<ErreurDeDonnees>(() => S50AvecLeBallonEnAvecCles(cles));
        Assert.Contains(cle, e.Message);
        Assert.Contains(morceau, e.Message);
        Assert.Contains("Exemple : ", e.Message);
    }

    [Fact(DisplayName = "Situations, « lignes_defensives » : la ligne écrite remplace celle de la tactique : dans la scène de S50 (ballon en (3 ; 20), sous la ligne, trop loin pour qu'un défenseur sorte), avec A4 seul membre, A5 (membre selon la tactique) ne descend plus avec la ligne et garde u = 8 ; sans membre du tout, personne ne descend et l'en-tête n'a pas de ligne défensive")]
    public void Situations_LaLigneEcriteRemplaceCelleDeLaTactique()
    {
        Pose[] scene = { new Pose("A", 4, 8, -7), new Pose("A", 5, 8, 7), new Pose("B", 9, 3, 20, true) };
        Scene parLaTactique = Jouer(scene, reglages: "\"axe.nombre_fermeurs\": 0", duree: 30);
        Assert.Equal((5.5, 5.5), (UV(parLaTactique.Partie.Trames[^1], "A", 4).U, UV(parLaTactique.Partie.Trames[^1], "A", 5).U));

        Scene a4Seul = Jouer(scene, reglages: "\"axe.nombre_fermeurs\": 0", duree: 30, cles: "\"lignes_defensives\": { \"A\": { \"membres\": [4], \"meneur\": 4 } }");
        Assert.Equal((5.5, 8.0), (UV(a4Seul.Partie.Trames[^1], "A", 4).U, UV(a4Seul.Partie.Trames[^1], "A", 5).U));

        Scene personne = Jouer(scene, reglages: "\"axe.nombre_fermeurs\": 0", duree: 30, cles: "\"lignes_defensives\": { \"A\": { \"membres\": [], \"meneur\": null } }");
        Assert.Equal((8.0, 8.0), (UV(personne.Partie.Trames[^1], "A", 4).U, UV(personne.Partie.Trames[^1], "A", 5).U));
        Assert.Null(personne.Partie.Lignes.OfType<Entete>().Single().EquipeA.Facultatifs.LigneDefensive);
    }
}
