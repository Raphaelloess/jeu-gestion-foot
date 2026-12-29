using System.Globalization;
using System.Text.Json.Nodes;
using Jeu.Commande;
using Jeu.Commande.Balayage;
using Jeu.Commande.Commandes;
using Jeu.Donnees;
using Jeu.Lot;
using Jeu.Match.Agents;
using Jeu.Match.Agents.Decision;
using Jeu.Match.Agents.Etat;
using Jeu.Match.Contrat;
using Jeu.Noyau;
using Xunit;
using Xunit.Abstractions;

namespace Jeu.Tests.Agents;

/// <summary>
/// Lot 52 « le porteur libre garde le ballon » (R274 et R275 : Decision/LeLot52.cs). Pas de fichier de situation : les scènes sont montées sur « s125 » dans une copie des données, effacée aussitôt, avec la
/// configuration d'ensemble n°2, F (qualite/balayage/2026-12-23/candidate-ensemble-2.txt, 46 lots) allumée. Les positions sont données dans le repère de A (son but en u = 0, il attaque vers u croissant ; sur le terrain x = u − 52,5 et y = −v).
/// La scène est construite pour le test (quelques joueurs, les autres rangés loin et figés). Le porteur, A4, est à 45 m de son but, au milieu du terrain, et aucun adversaire ne s'approche de lui à moins de 4 m (sauf là où le test le dit). Dans une scène vide les choix de A4 sont presque toujours des conduites (la note d'une conduite est celle d'une réussite de 1,00) : pour obtenir une passe, la scène monte le bruit des notes (« decision.bruit » à 0,3, la valeur du jeu est 0,01) et cherche une graine où la passe est retenue ; la graine est donnée dans le test, la décision est rejouable.
/// </summary>
public class TestsDuLot52
{
    private readonly ITestOutputHelper _sortie;

    public TestsDuLot52(ITestOutputHelper sortie) => _sortie = sortie;

    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    private static string[] LotsDeLEnsemble() =>
        File.ReadAllText(Path.Combine(Depot.Racine, "..", "qualite", "balayage", "2026-12-23", "candidate-ensemble-2.txt")).Trim().Split(',');

    private static string F(double x) => x.ToString(Invariant);

    private sealed record Partie(List<LigneDuJournal> Lignes, List<DecisionNotee> Decisions)
    {
        public Evenement[] Evenements => Lignes.OfType<Evenement>().ToArray();
        public string Empreinte => ((Fin)Lignes[^1]).Empreinte;
    }

    /// <summary>Un joueur de la scène : (équipe, numéro, u, v, geste JSON ou rien). Les joueurs non cités sont rangés loin, figés.</summary>
    private static (string, int, double, double, string?)[] Scene(params (string, int, double, double, string?)[] cites)
    {
        var scene = new List<(string, int, double, double, string?)>(cites);
        for (int n = 1; n <= 11; n++)
        {
            if (!scene.Any(j => j.Item1 == "A" && j.Item2 == n)) scene.Add(("A", n, 2.0, -33.0 + n * 0.5, null));
            if (!scene.Any(j => j.Item1 == "B" && j.Item2 == n)) scene.Add(("B", n, n == 1 ? 103.0 : 100.0, n == 1 ? 0.0 : 33.0 - n * 0.5, null));
        }
        return scene.ToArray();
    }

    /// <summary>La partie jouée sur la scène. « libres » : les joueurs (A4, B9…) qui jouent, les autres sont figés ; « lotsEnPlus » : des clés allumées au-dessus de l'ensemble (R260) ; « reglages » : des valeurs de réglage de la scène.</summary>
    private static Partie Jouer((string, int, double, double, string?)[] scene, string[] libres, string ballon, int duree, bool r274, bool r275, long graine = 1, string[]? lotsEnPlus = null, params (string Nom, double Valeur)[] reglages)
    {
        string racine = Depot.CopieDesDonnees();
        try
        {
            string chemin = Path.Combine(racine, "donnees", "situations", "s125.json");
            JsonObject o = JsonNode.Parse(File.ReadAllText(chemin))!.AsObject();
            var joueurs = new JsonArray();
            foreach ((string equipe, int numero, double u, double v, string? geste) in scene)
            {
                string statut = geste != null ? "force_puis_fige" : libres.Contains(equipe + numero) ? "libre" : "fige";
                joueurs.Add(JsonNode.Parse($"{{\"equipe\":\"{equipe}\",\"numero\":{numero},\"statut\":\"{statut}\",\"position\":[{F(u)},{F(v)}],\"poste\":null,\"vitesse\":[0,0],\"cible\":null,\"allure\":null,\"geste\":{geste ?? "null"},\"attributs\":{{}}}}"));
            }
            o["joueurs"] = joueurs;
            o["deplacements"] = new JsonArray();
            o["duree"] = duree;
            o["possession"] = "A";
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
            Interrupteurs.Appliquer(m, lotsEnPlus == null ? LotsDeLEnsemble() : LotsDeLEnsemble().Concat(lotsEnPlus).ToArray());
            m.AvecLePorteurLibreRegarde = r274;
            m.AvecLaPasseQuiNeRapporteRien = r275;
            EntreeDuMatch entree = CommandeSituation.Entree(donnees, m, donnees.LireSituation("s125"), graine);
            return new Partie(JournalDuMatch.Jouer(m, entree).Select(l => l.Ligne).ToList(), decisions);
        }
        finally
        {
            try { Directory.Delete(racine, recursive: true); } catch (IOException) { }
        }
    }

    private static double Reglage(string nom)
    {
        ReglagesLus lus = new DonneesDuJeu(Depot.Racine).LireReglages("agents", NomsDesReglages.Tous);
        return lus.Valeurs.Single(v => v.Nom == nom).Valeur;
    }

    private static string BallonTenuPar(string equipe, int numero) =>
        $"{{\"etat\":\"tenu\",\"porteur\":{{\"equipe\":\"{equipe}\",\"numero\":{numero}}},\"position\":null,\"hauteur\":0,\"vitesse\":[0,0,0],\"remise\":null}}";


    private static DecisionNotee DecisionAuPas(Partie p, int numero, long pas) => p.Decisions.Single(d => d.Equipe == "A" && d.Numero == numero && d.Pas == pas);

    // La scène : A4 libre au milieu, A9 devant lui (13 m), A8 à 4 m sur le côté ; bruit des notes à 0,3 (voir l'en-tête).
    private static (string, int, double, double, string?)[] SceneDevant(double? bU = null, double? bV = null) =>
        bU is { } u ? Scene(("A", 4, 45.0, 0.0, null), ("A", 9, 58.0, 8.0, null), ("A", 8, 49.0, -4.0, null), ("B", 1, 103.0, 0.0, null), ("B", 9, u, bV!.Value, null))
                    : Scene(("A", 4, 45.0, 0.0, null), ("A", 9, 58.0, 8.0, null), ("A", 8, 49.0, -4.0, null), ("B", 1, 103.0, 0.0, null), ("B", 9, 85.0, 0.0, null));

    // La scène de R275 : A4 libre, un seul receveur, A8, à 10 m derrière lui : sa place vaut moins que celle où la conduite mène.
    private static (string, int, double, double, string?)[] SceneDerriere(double? bU = null, double? bV = null) =>
        bU is { } u ? Scene(("A", 4, 45.0, 0.0, null), ("A", 8, 35.0, 5.0, null), ("B", 1, 103.0, 0.0, null), ("B", 9, u, bV!.Value, null))
                    : Scene(("A", 4, 45.0, 0.0, null), ("A", 8, 35.0, 5.0, null), ("B", 1, 103.0, 0.0, null), ("B", 9, 85.0, 0.0, null));

    private static readonly (string, double) Bruit = ("decision.bruit", 0.3);
    private static readonly string[] Libres = { "A4", "A9", "A8" };

    private static OptionNotee Option(DecisionNotee d, string option, int? cible) => d.Options.Single(o => o.Option == option && o.Cible == cible);

    /// <summary>La conduite la mieux notée dont la réussite est d'au moins 0,7 (« passe_sure.pari »).</summary>
    private static OptionNotee MeilleureConduiteSure(DecisionNotee d) =>
        d.Options.Where(o => o.Option.StartsWith("conduite") && o.Reussite >= 0.7).OrderByDescending(o => o.Note).First();

    // ------------------------------------------------------------------ R274

    [Fact(DisplayName = "R274, le porteur libre regarde avant de lâcher le ballon : A4, à 45 m de son but, sans adversaire à moins de 40 m, A9 libre devant ; graine 1 (bruit 0,3) : éteinte, à la première décision (pas 2, 0,2 s après le contrôle) il joue la passe au sol vers A9 ; allumée, il joue sa meilleure conduite sûre ; les notes des options sont les mêmes")]
    public void R274LePorteurLibreRegarde()
    {
        Partie eteinte = Jouer(SceneDevant(), Libres, BallonTenuPar("A", 4), 15, false, false, 1, null, Bruit);
        Partie allumee = Jouer(SceneDevant(), Libres, BallonTenuPar("A", 4), 15, true, false, 1, null, Bruit);
        DecisionNotee avant = DecisionAuPas(eteinte, 4, 2);
        DecisionNotee apres = DecisionAuPas(allumee, 4, 2);
        _sortie.WriteLine($"éteinte : {avant.Choix} {avant.CibleDuChoix} (possession {avant.Possession}, adversaire à {avant.AdversaireLePlusProche:F1} m) ; allumée : {apres.Choix}");
        Assert.Equal(2, avant.Possession);
        Assert.Equal("passe_sol", avant.Choix);
        Assert.Equal(9, avant.CibleDuChoix);
        Assert.StartsWith("conduite", apres.Choix);
        Assert.Equal(MeilleureConduiteSure(apres).Option, apres.Choix);
        Assert.Equal(avant.Options.Select(o => (o.Option, o.Cible, o.Note)), apres.Options.Select(o => (o.Option, o.Cible, o.Note)));
    }

    [Fact(DisplayName = "R274, la règle ne vaut que pour la première décision : graine 3 (bruit 0,3), A4 joue la passe au sol vers A9 à la décision du pas 7 (0,7 s de possession, plus que « regard.duree_min » de 0,5 s), allumée comme éteinte")]
    public void R274SeulementALaPremiereDecision()
    {
        Partie eteinte = Jouer(SceneDevant(), Libres, BallonTenuPar("A", 4), 15, false, false, 3, null, Bruit);
        Partie allumee = Jouer(SceneDevant(), Libres, BallonTenuPar("A", 4), 15, true, false, 3, null, Bruit);
        DecisionNotee avant = DecisionAuPas(eteinte, 4, 7);
        DecisionNotee apres = DecisionAuPas(allumee, 4, 7);
        _sortie.WriteLine($"pas 7, éteinte : {avant.Choix} {avant.CibleDuChoix} ; allumée : {apres.Choix} {apres.CibleDuChoix} (possession {apres.Possession})");
        Assert.Equal(7, apres.Possession);
        Assert.Equal("passe_sol", avant.Choix);
        Assert.Equal("passe_sol", apres.Choix);
        Assert.Equal(avant.CibleDuChoix, apres.CibleDuChoix);
        Assert.Equal(eteinte.Empreinte, allumee.Empreinte);
    }

    [Fact(DisplayName = "R274, ce qui l'arrête, même scène et même graine (1) : « regard.duree_min » à 0, un adversaire à 3,2 m de A4, « avance.distance_libre » à 100 m (personne n'est libre) : le match est le même qu'éteinte")]
    public void R274CeQuiLArrete()
    {
        var variantes = new (string Nom, (string, int, double, double, string?)[] Scene, (string, double)[] Reglages)[]
        {
            ("durée à 0", SceneDevant(), new[] { Bruit, ("regard.duree_min", 0.0) }),
            ("adversaire à 3,2 m", SceneDevant(47.0, 3.0), new[] { Bruit }),
            ("personne n'est libre (100 m)", SceneDevant(), new[] { Bruit, ("avance.distance_libre", 100.0) }),
        };
        foreach ((string nom, var scene, var reglages) in variantes)
        {
            Partie eteinte = Jouer(scene, Libres, BallonTenuPar("A", 4), 15, false, false, 1, null, reglages);
            Partie allumee = Jouer(scene, Libres, BallonTenuPar("A", 4), 15, true, false, 1, null, reglages);
            Assert.Equal(eteinte.Empreinte, allumee.Empreinte);
            Assert.Equal(eteinte.Decisions.Count, allumee.Decisions.Count);
            _sortie.WriteLine($"{nom} : même match ({eteinte.Decisions.Count} décisions)");
        }
    }

    // ------------------------------------------------------------------ R275

    [Fact(DisplayName = "R275, la passe qui ne rapporte rien reste dans le pied : A4 libre, un seul receveur, A8 à 10 m derrière lui ; graine 14 (bruit 0,3) : éteinte, à la décision du pas 7 il joue la passe au sol vers A8, dont le lieu d'arrivée vaut moins que celui de sa meilleure conduite sûre ; allumée, il joue cette conduite ; les notes des options sont les mêmes")]
    public void R275LaPasseQuiNeRapporteRien()
    {
        Partie eteinte = Jouer(SceneDerriere(), Libres, BallonTenuPar("A", 4), 15, false, false, 14, null, Bruit);
        Partie allumee = Jouer(SceneDerriere(), Libres, BallonTenuPar("A", 4), 15, false, true, 14, null, Bruit);
        DecisionNotee avant = DecisionAuPas(eteinte, 4, 7);
        DecisionNotee apres = DecisionAuPas(allumee, 4, 7);
        OptionNotee passe = Option(avant, "passe_sol", 8);
        OptionNotee conduite = MeilleureConduiteSure(avant);
        _sortie.WriteLine($"éteinte : {avant.Choix} {avant.CibleDuChoix} (q de la passe {passe.Valeur!.Q:F4}, q de la conduite {conduite.Valeur!.Q:F4}) ; allumée : {apres.Choix}");
        Assert.Equal("passe_sol", avant.Choix);
        Assert.Equal(8, avant.CibleDuChoix);
        Assert.True(passe.Valeur!.Q <= conduite.Valeur!.Q);
        Assert.Equal(conduite.Option, apres.Choix);
        Assert.Equal(avant.Options.Select(o => (o.Option, o.Cible, o.Note)), apres.Options.Select(o => (o.Option, o.Cible, o.Note)));
    }

    [Fact(DisplayName = "R275, ce qui l'arrête : graine 6 (bruit 0,3), A4 joue la passe au sol vers A8 au pas 12 et le lieu d'arrivée de la passe vaut plus que celui de la conduite : même match allumée ; graine 14 avec un adversaire à 3,2 m de A4, ou « avance.distance_libre » à 100 m : même match qu'éteinte")]
    public void R275CeQuiLArrete()
    {
        Partie eteinte6 = Jouer(SceneDerriere(), Libres, BallonTenuPar("A", 4), 15, false, false, 6, null, Bruit);
        Partie allumee6 = Jouer(SceneDerriere(), Libres, BallonTenuPar("A", 4), 15, false, true, 6, null, Bruit);
        DecisionNotee d6 = DecisionAuPas(eteinte6, 4, 12);
        Assert.Equal("passe_sol", d6.Choix);
        Assert.True(Option(d6, "passe_sol", 8).Valeur!.Q > MeilleureConduiteSure(d6).Valeur!.Q);
        Assert.Equal(eteinte6.Empreinte, allumee6.Empreinte);
        var variantes = new (string Nom, (string, int, double, double, string?)[] Scene, (string, double)[] Reglages)[]
        {
            ("adversaire à 3,2 m", SceneDerriere(47.0, 3.0), new[] { Bruit }),
            ("personne n'est libre (100 m)", SceneDerriere(), new[] { Bruit, ("avance.distance_libre", 100.0) }),
        };
        foreach ((string nom, var scene, var reglages) in variantes)
        {
            Partie eteinte = Jouer(scene, Libres, BallonTenuPar("A", 4), 15, false, false, 14, null, reglages);
            Partie allumee = Jouer(scene, Libres, BallonTenuPar("A", 4), 15, false, true, 14, null, reglages);
            Assert.Equal(eteinte.Empreinte, allumee.Empreinte);
            Assert.Equal(eteinte.Decisions.Count, allumee.Decisions.Count);
            _sortie.WriteLine($"{nom} : même match ({eteinte.Decisions.Count} décisions)");
        }
    }

    [Fact(DisplayName = "Lot 52, chaque interrupteur n'éteint que sa règle : sur la scène de R275 (graine 14, première décision à 0,7 s), R274 allumée seule donne le match d'éteinte ; sur la scène de R274 (graine 1), R275 allumée seule donne aussi le match d'éteinte")]
    public void ChaqueInterrupteurSeulementSaRegle()
    {
        Partie eteinteDerriere = Jouer(SceneDerriere(), Libres, BallonTenuPar("A", 4), 15, false, false, 14, null, Bruit);
        Partie r274Derriere = Jouer(SceneDerriere(), Libres, BallonTenuPar("A", 4), 15, true, false, 14, null, Bruit);
        Assert.Equal(eteinteDerriere.Empreinte, r274Derriere.Empreinte);
        Partie eteinteDevant = Jouer(SceneDevant(), Libres, BallonTenuPar("A", 4), 15, false, false, 1, null, Bruit);
        Partie r275Devant = Jouer(SceneDevant(), Libres, BallonTenuPar("A", 4), 15, false, true, 1, null, Bruit);
        Assert.Equal(eteinteDevant.Empreinte, r275Devant.Empreinte);
        Partie r274Devant = Jouer(SceneDevant(), Libres, BallonTenuPar("A", 4), 15, true, false, 1, null, Bruit);
        Assert.NotEqual(eteinteDevant.Empreinte, r274Devant.Empreinte);
    }

    // ------------------------------------------------------------------ l'interrupteur, la clé, le plan, la valeur

    [Fact(DisplayName = "Lot 52, interrupteur, match : la graine 42 éteinte garde l'empreinte d'avant le lot (6adb.4c65.52ef), la 18 aussi (6902.564c.223a) ; avec F (46 lots) la graine 1 garde ebe4.e6ed.25ba ; F + R274 et R275 la change (cbc7.0ee2.b4aa)")]
    public void InterrupteurMatchs()
    {
        string Match(long graine, bool r274, bool r275, string[]? lots = null)
        {
            PreparationDuMatch preparation = PreparationDuMatch.Preparer(Depot.Racine, null, null);
            var moteur = (MoteurAgents)preparation.Moteur;
            if (lots != null) Interrupteurs.Appliquer(moteur, lots);
            moteur.AvecLePorteurLibreRegarde = r274;
            moteur.AvecLaPasseQuiNeRapporteRien = r275;
            return ((Fin)JournalDuMatch.Jouer(moteur, preparation.Entree(graine, true)).Select(l => l.Ligne).Last()).Empreinte;
        }
        Assert.Equal("6adb.4c65.52ef", Match(42, false, false));
        Assert.Equal("6902.564c.223a", Match(18, false, false));
        Assert.Equal("ebe4.e6ed.25ba", Match(1, false, false, LotsDeLEnsemble()));
        Assert.Equal("cbc7.0ee2.b4aa", Match(1, true, true, LotsDeLEnsemble()));
    }

    [Fact(DisplayName = "Lot 52, les clés « r274-le-porteur-libre-regarde » et « r275-la-passe-qui-ne-rapporte-rien » allument chacune son interrupteur seul ; le plan « lot-52 » existe ; la valeur « regard.duree_min » est lue dans le fichier, à 0,5 s")]
    public void Cles_Plan_Reglage()
    {
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Assert.False(m.AvecLePorteurLibreRegarde);
        Assert.False(m.AvecLaPasseQuiNeRapporteRien);
        Interrupteurs.Appliquer(m, new[] { "r274-le-porteur-libre-regarde" });
        Assert.True(m.AvecLePorteurLibreRegarde);
        Assert.False(m.AvecLaPasseQuiNeRapporteRien);
        var n = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Interrupteurs.Appliquer(n, new[] { "r275-la-passe-qui-ne-rapporte-rien" });
        Assert.False(n.AvecLePorteurLibreRegarde);
        Assert.True(n.AvecLaPasseQuiNeRapporteRien);
        Assert.False(n.AvecLeDribbleSEngage);
        Assert.Contains("lot-52", Plans.Noms);
        Assert.Equal(new InterrupteursDuLot52(false, false), InterrupteursDuLot52.Eteints);
        Assert.Equal(new[] { "regard.duree_min" }, InterrupteursDuLot52.ReglagesLusParLaDecision);
        Assert.All(InterrupteursDuLot52.ReglagesLusParLaDecision, nom => Assert.Contains(nom, NomsDesReglages.Tous));
        Assert.Equal(0.5, Reglage("regard.duree_min"), 9);
    }

    [Theory(DisplayName = "Lot 52, la valeur refusée : « regard.duree_min » à −1 arrête le match avant de jouer, en français, en nommant la clé et le fichier")]
    [InlineData("regard.duree_min", -1.0)]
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
