using System.Globalization;
using System.Text.Json.Nodes;
using Jeu.Commande;
using Jeu.Commande.Balayage;
using Jeu.Commande.Commandes;
using Jeu.Donnees;
using Jeu.Match.Agents;
using Jeu.Match.Agents.Decision;
using Jeu.Match.Agents.Etat;
using Jeu.Match.Contrat;
using Jeu.Noyau;
using Xunit;
using Xunit.Abstractions;

namespace Jeu.Tests.Agents;

/// <summary>
/// Lot 61 « la temporisation du porteur » (R292 : le porteur que rien ne presse avance ; R293 : la note de l'attente sert à protéger ; Decision/LeLot61.cs).
/// Les scènes sont jouées par le moteur d'agents sur s125 (les règles de F, candidate-ensemble-2), les notes lues par l'observateur du porteur, avec un bruit de décision connu (0,3).
/// Scène de base, dans le repère de A (son but en u = 0, il attaque vers u croissant) : A4 tient le ballon en (45 ; 0) ; A9 (58 ; 8) et A8 (49 ; −4) sont ses partenaires, A9 peut faire une course ;
/// B9 est l'adversaire le plus proche, à « d » mètres devant A4 ; le gardien B1 est en (103 ; 0). La décision lue est celle du pas 2 (la première après l'attente du contrôle).
/// </summary>
public class TestsDuLot61
{
    private readonly ITestOutputHelper _sortie;

    public TestsDuLot61(ITestOutputHelper sortie) => _sortie = sortie;

    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    private static string[] LotsDeLEnsemble() =>
        File.ReadAllText(Path.Combine(Depot.Racine, "..", "qualite", "balayage", "2026-12-23", "candidate-ensemble-2.txt")).Trim().Split(',');

    private static string F(double x) => x.ToString(Invariant);

    /// <summary>Un joueur de la scène : (équipe, numéro, u, v, vitesse u, vitesse v, statut, cible).</summary>
    private sealed record J(string Equipe, int Numero, double U, double V, double Vu = 0.0, double Vv = 0.0, string Statut = "fige", (double U, double V)? Cible = null, double Allure = 1.0);

    private sealed record Partie(List<LigneDuJournal> Lignes, List<DecisionNotee> Decisions)
    {
        public string Empreinte => ((Fin)Lignes[^1]).Empreinte;
    }

    private static Partie Jouer(J[] scene, string ballon, string possession, int duree, bool r292, bool r293, long graine, params (string Nom, double Valeur)[] reglages)
    {
        string racine = Depot.CopieDesDonnees();
        try
        {
            string chemin = Path.Combine(racine, "donnees", "situations", "s125.json");
            JsonObject o = JsonNode.Parse(File.ReadAllText(chemin))!.AsObject();
            var joueurs = new JsonArray();
            var tous = new List<J>(scene);
            for (int n = 1; n <= 11; n++)
            {
                if (!tous.Any(j => j.Equipe == "A" && j.Numero == n)) tous.Add(new J("A", n, 2.0, -33.0 + n * 0.5));
                if (!tous.Any(j => j.Equipe == "B" && j.Numero == n)) tous.Add(new J("B", n, n == 1 ? 103.0 : 4.0, n == 1 ? 0.0 : 33.0 - n * 0.5));
            }
            foreach (J j in tous)
            {
                string cible = j.Cible is { } c ? $"[{F(c.U)},{F(c.V)}]" : "null";
                string allure = j.Cible != null ? F(j.Allure) : "null";
                joueurs.Add(JsonNode.Parse($"{{\"equipe\":\"{j.Equipe}\",\"numero\":{j.Numero},\"statut\":\"{j.Statut}\",\"position\":[{F(j.U)},{F(j.V)}],\"poste\":null,\"vitesse\":[{F(j.Vu)},{F(j.Vv)}],\"cible\":{cible},\"allure\":{allure},\"geste\":null,\"attributs\":{{}}}}"));
            }
            o["joueurs"] = joueurs;
            o["deplacements"] = new JsonArray();
            o["duree"] = duree;
            o["possession"] = possession;
            o["ballon"] = JsonNode.Parse(ballon);
            if (reglages.Length > 0)
            {
                var r = new JsonObject();
                foreach ((string nom, double valeur) in reglages) r[nom] = valeur;
                o["reglages"] = r;
            }
            File.WriteAllText(chemin, o.ToJsonString());
            var donnees = new DonneesDuJeu(racine);
            var decisions = new List<DecisionNotee>();
            var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus) { NotesDuPorteur = decisions.Add };
            Interrupteurs.Appliquer(m, LotsDeLEnsemble());
            m.AvecLePorteurQueRienNePresseAvance = r292;
            m.AvecLAttenteSertAProteger = r293;
            EntreeDuMatch entree = CommandeSituation.Entree(donnees, m, donnees.LireSituation("s125"), graine);
            return new Partie(JournalDuMatch.Jouer(m, entree).Select(l => l.Ligne).ToList(), decisions);
        }
        finally
        {
            try { Directory.Delete(racine, recursive: true); } catch (IOException) { }
        }
    }


    private static string[] LotsDeK14() =>
        File.ReadAllText(Path.Combine(Depot.Racine, "..", "qualite", "balayage", "2026-12-23", "candidate-ensemble-3.txt")).Trim().Split(',');

    private static string BallonTenuPar(string equipe, int numero) =>
        $"{{\"etat\":\"tenu\",\"porteur\":{{\"equipe\":\"{equipe}\",\"numero\":{numero}}},\"position\":null,\"hauteur\":0,\"vitesse\":[0,0,0],\"remise\":null}}";

    private const string OptionTemporisation = "temporisation";

    // ------------------------------------------------------------------ les scènes

    /// <summary>La scène de base : A4 porte en (45 ; 0), A9 en (58 ; 8) (ou celui qu'on donne), A8 en (49 ; −4), B9 à « d » mètres devant A4, le gardien B1 en (103 ; 0), plus les joueurs qu'on ajoute.</summary>
    private static J[] Scene(double d = 3.0, J? a9 = null, params J[] enPlus) =>
        new[] { new J("A", 4, 45.0, 0.0, 0.0, 0.0, "libre"), a9 ?? new J("A", 9, 58.0, 8.0), new J("A", 8, 49.0, -4.0), new J("B", 1, 103.0, 0.0), new J("B", 9, 45.0 + d, 0.0) }.Concat(enPlus).ToArray();

    /// <summary>A9 fait une course droit devant, à « v » m/s (à l'arrêt si v est nul).</summary>
    private static J Course9(double v, double u = 58.0, double vv = 8.0, double sens = 1.0) =>
        v > 0.0 ? new J("A", 9, u, vv, sens * v, 0.0, "libre", (u + sens * 3.0 * v, vv)) : new J("A", 9, u, vv);

    private static Partie Essai(J[] scene, int porteur, bool r292, bool r293, long graine, params (string Nom, double Valeur)[] reglages) =>
        Jouer(scene, BallonTenuPar("A", porteur), "A", 4, r292, r293, graine, new[] { ("decision.bruit", 0.3) }.Concat(reglages).ToArray());

    /// <summary>Comme <see cref="Essai"/> avec un porteur de B (qui attaque vers u décroissant).</summary>
    private static Partie EssaiDeB(J[] scene, int porteur, bool r292, long graine) =>
        Jouer(scene, BallonTenuPar("B", porteur), "B", 4, r292, false, graine, ("decision.bruit", 0.3));

    private static DecisionNotee? Decision(Partie p, int numero = 4, long pas = 2, string equipe = "A") =>
        p.Decisions.FirstOrDefault(d => d.Equipe == equipe && d.Numero == numero && d.Pas == pas);

    private static string Choix(DecisionNotee? d) => d == null ? "aucune décision" : $"{d.Choix}{(d.CibleDuChoix is int c ? " " + c : "")}";

    private static string NotesEn(DecisionNotee d) => string.Join(" ; ", d.Options.Select(o => $"{o.Option} {o.Cible} {F(Math.Round(o.Note, 9))}"));

    /// <summary>La première graine de 1 à 60 où le porteur, règles éteintes, choisit la temporisation au pas 2 (la règle n'a quelque chose à défaire que là) ; 0 sinon.</summary>
    private static long GraineQuiTemporise(J[] scene, int porteur = 4, params (string Nom, double Valeur)[] reglages)
    {
        for (long g = 1; g <= 60; g++)
            if (Decision(Essai(scene, porteur, false, false, g, reglages), porteur)?.Choix == OptionTemporisation) return g;
        return 0;
    }

    // ------------------------------------------------------------------ R292, le porteur que rien ne presse avance

    [Fact(DisplayName = "R292, le porteur qui allait attendre sans qu'aucun adversaire de champ soit à moins de 2 m (B9 à 3 m) et sans appel d'un coéquipier conduit : graine 7, pas 2, A4 temporise éteinte ; allumée, il joue la conduite la mieux notée parmi celles dont la réussite est d'au moins 0,7 (règle « r292 »), les notes sont celles d'éteinte")]
    public void R292_LePorteurQueRienNePresseAvance()
    {
        DecisionNotee e = Decision(Essai(Scene(), 4, false, false, 7))!, a = Decision(Essai(Scene(), 4, true, false, 7))!;
        _sortie.WriteLine($"éteinte {Choix(e)} ; allumée {Choix(a)} {a.RegleDuLot61}");
        Assert.Equal(OptionTemporisation, e.Choix);
        Assert.Null(e.RegleDuLot61);
        Assert.Equal("r292", a.RegleDuLot61);
        Assert.Equal(NotesEn(e), NotesEn(a));
        OptionNotee meilleure = a.Options.Where(o => o.Option.StartsWith("conduite_") && o.Reussite >= 0.7).OrderByDescending(o => o.Note).First();
        Assert.Equal(meilleure.Option, a.Choix);
        Assert.Null(a.CibleDuChoix);
        Assert.True(a.Options.Count(o => o.Option.StartsWith("conduite_") && o.Reussite >= 0.7) >= 2, "plusieurs conduites sûres : la règle prend la mieux notée, pas la première");
        Assert.Contains(a.Options, o => o.Option.StartsWith("conduite_") && o.Reussite >= 0.7 && o.Note < meilleure.Note);
    }

    [Fact(DisplayName = "R292, ce qui l'arrête : un adversaire de champ à 1,5 m, « protection.rayon » à 3,5 (B9 à 3 m), un appel de A9 (course droit devant à 5 m/s, libre à plus de 4 m) : la temporisation est gardée, aucune règle")]
    public void R292_CeQuiLArrete()
    {
        foreach ((string nom, J[] scene, (string, double)[] reglages) in new (string, J[], (string, double)[])[]
        {
            ("adversaire à 1,5 m", Scene(1.5), new[] { ("decision.bruit", 0.6) }),
            ("protection.rayon 3,5", Scene(3.0), new[] { ("protection.rayon", 3.5) }),
            ("appel de A9 à 5 m/s", Scene(3.0, Course9(5.0)), Array.Empty<(string, double)>()),
            ("appel de A9 à 3 m/s, la vitesse minimale", Scene(3.0, Course9(3.0)), Array.Empty<(string, double)>()),
        })
        {
            long g = GraineQuiTemporise(scene, 4, reglages);
            Assert.True(g > 0, $"{nom} : aucune graine où A4 temporise éteinte");
            DecisionNotee a = Decision(Essai(scene, 4, true, false, g, reglages))!;
            _sortie.WriteLine($"{nom} : graine {g}, allumée {Choix(a)} {a.RegleDuLot61}");
            Assert.Equal(OptionTemporisation, a.Choix);
            Assert.Null(a.RegleDuLot61);
        }
    }

    [Fact(DisplayName = "R292, ce qui ne compte pas comme un appel : A9 marqué (B8 à 2 m de lui, à 3,9 m), A9 qui recule, A9 derrière le porteur, A9 à plus de 25 m, A9 à 2 m/s, le gardien de A devant à 5 m/s ; et l'adversaire qui ne presse pas : le gardien B1 à 1,5 m de A4 : la règle joue (« r292 »)")]
    public void R292_CeQuiNEstPasUnAppel()
    {
        foreach ((string nom, J[] scene) in new (string, J[])[]
        {
            ("A9 marqué à 2 m", Scene(3.0, Course9(5.0), new J("B", 8, 58.0, 10.0))),
            ("A9 marqué à 3,9 m", Scene(3.0, Course9(5.0), new J("B", 8, 58.0, 11.9))),
            ("A9 recule", Scene(3.0, Course9(5.0, 58.0, 8.0, -1.0))),
            ("A9 derrière le porteur", Scene(3.0, Course9(5.0, 40.0, 8.0))),
            ("A9 à plus de 25 m", Scene(3.0, Course9(5.0, 72.0, 8.0))),
            ("A9 à 2 m/s", Scene(3.0, Course9(2.0))),
            ("le gardien de A devant", Scene(3.0, null, new J("A", 1, 60.0, -12.0, 5.0, 0.0, "libre", (75.0, -12.0)))),
            ("le gardien B1 à 1,5 m", new[] { new J("A", 4, 45.0, 0.0, 0.0, 0.0, "libre"), new J("A", 9, 58.0, 8.0), new J("A", 8, 49.0, -4.0), new J("B", 1, 46.5, 0.0), new J("B", 9, 48.0, 0.0) }),
        })
        {
            long g = GraineQuiTemporise(scene);
            Assert.True(g > 0, $"{nom} : aucune graine où A4 temporise éteinte");
            DecisionNotee a = Decision(Essai(scene, 4, true, false, g))!;
            _sortie.WriteLine($"{nom} : graine {g}, allumée {Choix(a)} {a.RegleDuLot61}");
            Assert.Equal("r292", a.RegleDuLot61);
            Assert.StartsWith("conduite_", a.Choix);
        }
    }

    [Fact(DisplayName = "R292, le sens de l'attaque : B attaque vers u décroissant, son B9 qui court vers u décroissant à 5 m/s, libre, est un appel (la règle se tait) ; le même qui court vers u croissant (il recule) n'en est pas un (la règle joue)")]
    public void R292_LeSensDeLAttaque()
    {
        J[] SceneDeB(double sens) => new[]
        {
            new J("B", 4, 60.0, 0.0, 0.0, 0.0, "libre"), new J("B", 9, 47.0, 8.0, sens * 5.0, 0.0, "libre", (47.0 + sens * 15.0, 8.0)), new J("B", 8, 56.0, -4.0),
            new J("A", 1, 2.0, 0.0), new J("A", 9, 57.0, 0.0), new J("B", 1, 103.0, 0.0),
        };
        foreach ((double sens, string attendu) in new[] { (-1.0, "silence"), (1.0, "r292") })
        {
            J[] scene = SceneDeB(sens);
            long g = 1;
            while (g <= 60 && Decision(EssaiDeB(scene, 4, false, g), 4, 2, "B")?.Choix != OptionTemporisation) g++;
            Assert.True(g <= 60, $"sens {sens} : aucune graine où B4 temporise éteinte");
            DecisionNotee a = Decision(EssaiDeB(scene, 4, true, g), 4, 2, "B")!;
            _sortie.WriteLine($"sens {sens}, graine {g} : allumée {Choix(a)} {a.RegleDuLot61}");
            if (attendu == "silence") { Assert.Null(a.RegleDuLot61); Assert.Equal(OptionTemporisation, a.Choix); }
            else Assert.Equal("r292", a.RegleDuLot61);
        }
    }

    [Fact(DisplayName = "R292, un coéquipier libre à 4,1 m de tout adversaire qui court à 5 m/s est un appel (la règle se tait) ; le même à 3,9 m est marqué (la règle joue)")]
    public void R292_LeMarquageSeJugeA4Metres()
    {
        J[] Marque(double ecart) => Scene(3.0, Course9(5.0), new J("B", 8, 58.0, 8.0 + ecart));
        long libre = GraineQuiTemporise(Marque(4.1)), marque = GraineQuiTemporise(Marque(3.9));
        Assert.True(libre > 0 && marque > 0);
        Assert.Null(Decision(Essai(Marque(4.1), 4, true, false, libre))!.RegleDuLot61);
        Assert.Equal("r292", Decision(Essai(Marque(3.9), 4, true, false, marque))!.RegleDuLot61);
    }

    /// <summary>La scène S117 du dépôt (A7 porte en (75 ; 0) à l'arrêt, B6 arrive sur lui à 3,6 m/s, B4 le couvre, gardien de B en (103 ; 0) ; les règles de la situation et R228, comme le test du lot 57), jouée avec R292 allumée ou non.</summary>
    private static DecisionNotee? S117(bool r292, long graine, params (string Nom, double Valeur)[] reglages)
    {
        string racine = Depot.CopieDesDonnees();
        try
        {
            string chemin = Path.Combine(racine, "donnees", "situations", "s117.json");
            JsonObject o = JsonNode.Parse(File.ReadAllText(chemin))!.AsObject();
            var r = new JsonObject();
            foreach ((string nom, double valeur) in reglages) r[nom] = valeur;
            o["reglages"] = r;
            File.WriteAllText(chemin, o.ToJsonString());
            var donnees = new DonneesDuJeu(racine);
            var decisions = new List<DecisionNotee>();
            var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus) { NotesDuPorteur = decisions.Add };
            Interrupteurs.Appliquer(m, new[] { "r228-tacles-mesures" });
            m.AvecLePorteurQueRienNePresseAvance = r292;
            _ = JournalDuMatch.Jouer(m, CommandeSituation.Entree(donnees, m, donnees.LireSituation("s117"), graine)).ToList();
            return decisions.FirstOrDefault(d => d.Equipe == "A" && d.Numero == 7 && d.Pas == 2);
        }
        finally
        {
            try { Directory.Delete(racine, recursive: true); } catch (IOException) { }
        }
    }

    [Fact(DisplayName = "R292, la conduite doit être sûre : sur S117 (B6 arrive sur A7 à 3,6 m/s, duel prévu : la conduite n'a que 0,3475 de réussite), « protection.rayon » à 0 : A7 garde la temporisation (la première graine où elle est choisie éteinte) ; avec « passe_sure.pari » à 0,3 la même conduite est jouée (règle « r292 »)")]
    public void R292_LaConduiteDoitEtreSure()
    {
        (string, double)[] sans = { ("decision.bruit", 0.3), ("protection.rayon", 0.0) };
        long g = 1;
        while (g <= 60 && S117(false, g, sans)?.Choix != OptionTemporisation) g++;
        Assert.True(g <= 60, "aucune graine où A7 temporise éteinte");
        DecisionNotee e = S117(false, g, sans)!, a = S117(true, g, sans)!;
        _sortie.WriteLine($"graine {g} : éteinte {Choix(e)} ; allumée {Choix(a)} {a.RegleDuLot61} ; " + string.Join(" ; ", a.Options.Where(o => o.Option.StartsWith("conduite_")).Select(o => $"{o.Option} p {F(Math.Round(o.Reussite, 4))}")));
        Assert.Equal(OptionTemporisation, e.Choix);
        Assert.Equal(OptionTemporisation, a.Choix);
        Assert.Null(a.RegleDuLot61);
        Assert.Equal(3, a.Options.Count(o => o.Option.StartsWith("conduite_")));
        Assert.All(a.Options.Where(o => o.Option.StartsWith("conduite_")), o => Assert.Equal(0.3475, o.Reussite, 4));
        (string, double)[] bas = { ("decision.bruit", 0.3), ("protection.rayon", 0.0), ("passe_sure.pari", 0.3) };
        Assert.Equal(OptionTemporisation, S117(false, g, bas)!.Choix);
        DecisionNotee c = S117(true, g, bas)!;
        Assert.Equal("r292", c.RegleDuLot61);
        Assert.StartsWith("conduite_", c.Choix);
        // la règle avec l'adversaire à 1,4 m et le rayon de 2 m (valeur du fichier) : il y a un ballon à couvrir, la règle se tait
        DecisionNotee presse = S117(true, g, ("decision.bruit", 0.3), ("passe_sure.pari", 0.3))!;
        Assert.Null(presse.RegleDuLot61);
    }

    [Fact(DisplayName = "R292, la règle ne change que la temporisation : un porteur qui n'attend pas (graine 1, scène de base, éteinte il joue autre chose que la temporisation au pas 2) joue la même chose allumée, sans règle")]
    public void R292_NeTouchePasLesAutresChoix()
    {
        long g = 1;
        while (g <= 60 && Decision(Essai(Scene(), 4, false, false, g))!.Choix == OptionTemporisation) g++;
        Assert.True(g <= 60);
        DecisionNotee e = Decision(Essai(Scene(), 4, false, false, g))!, a = Decision(Essai(Scene(), 4, true, true, g))!;
        Assert.Equal(Choix(e), Choix(a));
        Assert.Null(a.RegleDuLot61);
    }

    [Fact(DisplayName = "R292, le tir de loin décidé par R230 n'est pas remplacé : A4 à 35 m du but, libre, la surface encombrée, « tir_loin.probabilite » à 1 : graines 9, 11, 25 et 29, où la meilleure note est la temporisation, il tire éteinte comme allumée (aucune règle « r292 »)")]
    public void R292_LeTirDeLoinNEstPasRemplace()
    {
        J[] scene = Scene(6.0, null, new J("B", 2, 97.0, -8.0), new J("B", 3, 97.0, -3.0), new J("B", 4, 97.0, 3.0), new J("B", 5, 97.0, 8.0))
            .Select(j => j.Equipe == "A" && j.Numero == 4 ? j with { U = 70.0 } : j.Equipe == "B" && j.Numero == 9 ? j with { U = 76.0 } : j).ToArray();
        (string, double)[] reglages = { ("tir_loin.probabilite", 1.0), ("tir_loin.distance_min", 10.0) };
        foreach (long g in new long[] { 9, 11, 25, 29 })
        {
            DecisionNotee e = Decision(Essai(scene, 4, false, false, g, reglages))!, a = Decision(Essai(scene, 4, true, false, g, reglages))!;
            _sortie.WriteLine($"graine {g} : éteinte {Choix(e)} ; allumée {Choix(a)} {a.RegleDuLot61} ; meilleure note {a.Options.OrderByDescending(o => o.Note).First().Option}");
            Assert.Equal(OptionTemporisation, a.Options.OrderByDescending(o => o.Note).First().Option);
            Assert.Equal("tir", e.Choix);
            Assert.Equal("tir", a.Choix);
            Assert.Null(a.RegleDuLot61);
        }
    }

    [Fact(DisplayName = "R292, la conduite le long de l'aile est une conduite : A4 large (à 28 m de l'axe), libre, temporise éteinte et la conduite d'aile est la mieux notée des conduites sûres : allumée, il joue « conduite_aile »")]
    public void R292_LaConduiteDAileCompte()
    {
        J[] scene = Scene(3.0, null).Select(j => j.Equipe == "A" && j.Numero == 4 ? j with { U = 50.0, V = 28.0 } : j.Equipe == "B" && j.Numero == 9 ? j with { U = 53.0, V = 28.0 } : j).ToArray();
        (string, double)[] bruyant = { ("decision.bruit", 0.6) };
        long trouvee = 0;
        for (long k = 1; k <= 200 && trouvee == 0; k++)
            if (Decision(Essai(scene, 4, false, false, k, bruyant))!.Choix == OptionTemporisation && Decision(Essai(scene, 4, true, false, k, bruyant))!.Choix == "conduite_aile") trouvee = k;
        Assert.True(trouvee > 0, "aucune graine où A4 temporise éteinte et joue la conduite d'aile allumée");
        DecisionNotee a = Decision(Essai(scene, 4, true, false, trouvee, bruyant))!;
        _sortie.WriteLine($"graine {trouvee} : allumée {Choix(a)} {a.RegleDuLot61}");
        Assert.Equal("r292", a.RegleDuLot61);
    }

    // ------------------------------------------------------------------ R293, la note de l'attente sert à protéger

    private static OptionNotee Attente(DecisionNotee d) => d.Options.Single(o => o.Option == OptionTemporisation);

    [Fact(DisplayName = "R293, la note de la temporisation ne compte N*, la meilleure passe dans une demi-seconde, que s'il y a un ballon à couvrir ou un appel : B9 à 3 m, sans appel, N* disparaît (la note baisse, les autres notes sont celles d'éteinte, la graine 7 conduit au lieu d'attendre)")]
    public void R293_SansRienACouvrirLAttenteNeVautPlusRien()
    {
        DecisionNotee e = Decision(Essai(Scene(), 4, false, false, 7))!, a = Decision(Essai(Scene(), 4, false, true, 7))!;
        _sortie.WriteLine($"éteinte {Choix(e)} N* {Attente(e).Valeur?.NEtoile} ; allumée {Choix(a)} N* {Attente(a).Valeur?.NEtoile}");
        Assert.NotNull(Attente(e).Valeur?.NEtoile);
        Assert.Null(Attente(a).Valeur?.NEtoile);
        Assert.True(Attente(a).NoteSansBruit < Attente(e).NoteSansBruit);
        foreach (OptionNotee o in e.Options.Where(o => o.Option != OptionTemporisation))
            Assert.Equal(o.NoteSansBruit, a.Options.Single(x => x.Option == o.Option && x.Cible == o.Cible).NoteSansBruit, 12);
        Assert.Equal(OptionTemporisation, e.Choix);
        Assert.NotEqual(OptionTemporisation, a.Choix);
        Assert.Null(a.RegleDuLot61);
    }

    [Fact(DisplayName = "R293, ce qui garde N* : un adversaire de champ à 1,5 m, « protection.rayon » à 3,5, un appel de A9 (5 m/s) ; et « protection.rayon » à 0 avec l'adversaire à 1,5 m le retire")]
    public void R293_CeQuiGardeLAttente()
    {
        foreach ((string nom, J[] scene, (string, double)[] reglages, bool garde) in new (string, J[], (string, double)[], bool)[]
        {
            ("adversaire à 1,5 m", Scene(1.5), Array.Empty<(string, double)>(), true),
            ("protection.rayon 3,5", Scene(3.0), new[] { ("protection.rayon", 3.5) }, true),
            ("appel de A9", Scene(3.0, Course9(5.0)), Array.Empty<(string, double)>(), true),
            ("rayon 0, adversaire à 1,5 m", Scene(1.5), new[] { ("protection.rayon", 0.0) }, false),
            ("A9 marqué", Scene(3.0, Course9(5.0), new J("B", 8, 58.0, 10.0)), Array.Empty<(string, double)>(), false),
        })
        {
            DecisionNotee e = Decision(Essai(scene, 4, false, false, 7, reglages))!, a = Decision(Essai(scene, 4, false, true, 7, reglages))!;
            _sortie.WriteLine($"{nom} : éteinte N* {Attente(e).Valeur?.NEtoile} ; allumée N* {Attente(a).Valeur?.NEtoile}");
            Assert.NotNull(Attente(e).Valeur?.NEtoile);
            Assert.Equal(garde, Attente(a).Valeur?.NEtoile != null);
            if (garde) Assert.Equal(Attente(e).NoteSansBruit, Attente(a).NoteSansBruit, 12);
        }
    }

    [Fact(DisplayName = "Lot 61, chaque règle n'agit que sur son point : R292 allumée seule ne change aucune note (N* reste) ; R293 allumée seule ne remplace jamais un choix (aucune règle « r292 » dans les décisions)")]
    public void ChaqueRegleSeulementSonPoint()
    {
        DecisionNotee e = Decision(Essai(Scene(), 4, false, false, 7))!, r292 = Decision(Essai(Scene(), 4, true, false, 7))!;
        Assert.Equal(NotesEn(e), NotesEn(r292));
        Assert.Equal(Attente(e).Valeur?.NEtoile, Attente(r292).Valeur?.NEtoile);
        Partie r293 = Essai(Scene(), 4, false, true, 7);
        Assert.NotEmpty(r293.Decisions);
        Assert.All(r293.Decisions, d => Assert.Null(d.RegleDuLot61));
    }

    // ------------------------------------------------------------------ les interrupteurs, les clés, le plan, les valeurs

    [Fact(DisplayName = "Lot 61, interrupteurs, matchs : la graine 42 éteinte garde l'empreinte d'avant le lot (6adb.4c65.52ef), la 18 aussi (6902.564c.223a) ; avec K15 la graine 1 garde 85f2.4d41.9574 ; K15 + R292 seule donne d091.868a.905a, + R293 seule ee15.21c5.5a55, les deux af65.2684.af7c")]
    public void InterrupteurMatchs()
    {
        string Match(long graine, bool r292, bool r293, string[]? lots = null)
        {
            PreparationDuMatch preparation = PreparationDuMatch.Preparer(Depot.Racine, null, null);
            var moteur = (MoteurAgents)preparation.Moteur;
            if (lots != null) Interrupteurs.Appliquer(moteur, lots);
            moteur.AvecLePorteurQueRienNePresseAvance = r292;
            moteur.AvecLAttenteSertAProteger = r293;
            return ((Fin)JournalDuMatch.Jouer(moteur, preparation.Entree(graine, true)).Select(l => l.Ligne).Last()).Empreinte;
        }
        string[] k15 = LotsDeK14().Concat(new[] { "r290-l-attente-en-course-ne-s-arrete-pas", "r291-le-porteur-libre-court-a-sa-vitesse-avec-ballon" }).ToArray();
        Assert.Equal("6adb.4c65.52ef", Match(42, false, false));
        Assert.Equal("6902.564c.223a", Match(18, false, false));
        Assert.Equal("85f2.4d41.9574", Match(1, false, false, k15));
        Assert.Equal("d091.868a.905a", Match(1, true, false, k15));
        Assert.Equal("ee15.21c5.5a55", Match(1, false, true, k15));
        Assert.Equal("af65.2684.af7c", Match(1, true, true, k15));
    }

    private static double Reglage(string nom)
    {
        ReglagesLus lus = new DonneesDuJeu(Depot.Racine).LireReglages("agents", NomsDesReglages.Tous);
        return lus.Valeurs.Single(v => v.Nom == nom).Valeur;
    }

    [Fact(DisplayName = "Lot 61, les clés « r292-le-porteur-que-rien-ne-presse-avance » et « r293-l-attente-sert-a-proteger » allument chacune son interrupteur seul ; le plan « lot-61 » existe (4 configurations de 55, 56, 56 et 57 lots, K15 d'abord) ; « protection.rayon » vaut 2 m")]
    public void Cles_Plan_Reglages()
    {
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Assert.False(m.AvecLePorteurQueRienNePresseAvance);
        Assert.False(m.AvecLAttenteSertAProteger);
        Interrupteurs.Appliquer(m, new[] { "r292-le-porteur-que-rien-ne-presse-avance" });
        Assert.True(m.AvecLePorteurQueRienNePresseAvance);
        Assert.False(m.AvecLAttenteSertAProteger);
        var n = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Interrupteurs.Appliquer(n, new[] { "r293-l-attente-sert-a-proteger" });
        Assert.False(n.AvecLePorteurQueRienNePresseAvance);
        Assert.True(n.AvecLAttenteSertAProteger);
        Assert.Contains("lot-61", Plans.Noms);
        var configurations = Plans.Construire("lot-61", Arguments.Lire("balayage", Array.Empty<string>(), new[] { "--lots" }, Array.Empty<string>()), PreparationDuMatch.Preparer(Depot.Racine, "agents", "base"));
        Assert.Equal(4, configurations.Count);
        Assert.Equal(new[] { 55, 56, 56, 57 }, configurations.Select(c => c.Lots.Count).ToArray());
        Assert.Equal(LotsDeK14(), configurations[0].Lots.Take(53).ToArray());
        Assert.Equal(new[] { "r290-l-attente-en-course-ne-s-arrete-pas", "r291-le-porteur-libre-court-a-sa-vitesse-avec-ballon" }, configurations[0].Lots.Skip(53).ToArray());
        Assert.Equal("r292-le-porteur-que-rien-ne-presse-avance", configurations[1].Lots[^1]);
        Assert.Equal("r293-l-attente-sert-a-proteger", configurations[2].Lots[^1]);
        Assert.Equal(new[] { "r292-le-porteur-que-rien-ne-presse-avance", "r293-l-attente-sert-a-proteger" }, configurations[3].Lots.Skip(55).ToArray());
        Assert.Equal(new InterrupteursDuLot61(false, false), InterrupteursDuLot61.Eteints);
        Assert.Equal(new[] { "protection.rayon" }, InterrupteursDuLot61.ReglagesLusParLaDecision);
        Assert.All(InterrupteursDuLot61.ReglagesLusParLaDecision, nom => Assert.Contains(nom, NomsDesReglages.Tous));
        Assert.Equal(2.0, Reglage("protection.rayon"), 9);
    }

    [Theory(DisplayName = "Lot 61, la valeur refusée : « protection.rayon » à −1 arrête le match avant de jouer, en français, en nommant la clé et le fichier")]
    [InlineData("protection.rayon", -1.0)]
    public void ValeurRefusee(string cle, double valeur)
    {
        string racine = Depot.CopieDesDonnees();
        try
        {
            string chemin = Path.Combine(racine, "donnees", "situations", "s125.json");
            JsonObject o = JsonNode.Parse(File.ReadAllText(chemin))!.AsObject();
            o["reglages"] = new JsonObject { [cle] = valeur };
            File.WriteAllText(chemin, o.ToJsonString());
            var donnees = new DonneesDuJeu(racine);
            var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
            ErreurDEntree e = Assert.Throws<ErreurDEntree>(() => JournalDuMatch.Jouer(m, CommandeSituation.Entree(donnees, m, donnees.LireSituation("s125"), 1)).Select(l => l.Ligne).ToList());
            Assert.Contains(cle, e.Message);
            Assert.Contains("donnees/reglages/agents.json", e.Message);
        }
        finally
        {
            try { Directory.Delete(racine, recursive: true); } catch (IOException) { }
        }
    }
}
