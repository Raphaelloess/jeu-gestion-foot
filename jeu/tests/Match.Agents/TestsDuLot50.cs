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
/// Lot 50 « le dribble s'engage » (R271 : Decision/LeLot50.cs). Pas de fichier de situation : les scènes sont montées sur « s125 » dans une copie des données, effacée aussitôt, avec la
/// configuration d'ensemble (qualite/balayage/2026-12-23/candidate-ensemble.txt) allumée. Les positions sont données dans le repère de A (son but en u = 0, il attaque vers u croissant ; sur le terrain x = u − 52,5 et y = −v).
/// La scène est construite pour le test : le porteur A4 est seul libre, B9 est figé à 1,5 m devant lui (l'option dribble de R47 existe), les autres joueurs sont rangés loin et figés. Les trois parts de la règle sont posées
/// par la scène (0 ou 1) pour que le tirage de la règle ne laisse aucun doute : dans le jeu elles valent 0,0136, 0,0335 et 0,0528.
/// </summary>
public class TestsDuLot50
{
    private readonly ITestOutputHelper _sortie;

    public TestsDuLot50(ITestOutputHelper sortie) => _sortie = sortie;

    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    private static string[] LotsDeLEnsemble() =>
        File.ReadAllText(Path.Combine(Depot.Racine, "..", "qualite", "balayage", "2026-12-23", "candidate-ensemble.txt")).Trim().Split(',');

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
    private static Partie Jouer((string, int, double, double, string?)[] scene, string[] libres, string ballon, int duree, bool r271, long graine = 1, string[]? lotsEnPlus = null, params (string Nom, double Valeur)[] reglages)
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
            m.AvecLeDribbleSEngage = r271;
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


    /// <summary>La première décision de A (numéro donné) dans le jeu (cas « jeu ») : celle de la scène.</summary>
    private static DecisionNotee PremiereDecision(Partie p, int numero) =>
        p.Decisions.Where(d => d.Equipe == "A" && d.Numero == numero && d.Cas == "jeu").OrderBy(d => d.Pas).First();

    /// <summary>
    /// La scène de R271 : A4 tient le ballon en (u ; 0,0), B9 est figé à 1,5 m devant lui, en (u + 1,5 ; 0,2) : un adversaire à moins de « dribble.distance » (2 m), devant lui. B1, le gardien, est loin (103 ; 0).
    /// Aucun partenaire de A n'est près : le porteur n'a ni passe ni tir de valeur, il avance.
    /// </summary>
    private static (string, int, double, double, string?)[] SceneDuDribble(double u, double ecart = 1.5) =>
        Scene(("A", 4, u, 0.0, null), ("B", 9, u + ecart, 0.2, null), ("B", 1, 103.0, 0.0, null));

    private static (string, double)[] Parts(double defensif, double median, double offensif) =>
        new[] { ("dribble.engage_defensif", defensif), ("dribble.engage_median", median), ("dribble.engage_offensif", offensif) };

    private static readonly string[] Libres = { "A4" };

    // ------------------------------------------------------------------ R271

    [Fact(DisplayName = "R271, le dribble s'engage : A4 tient le ballon au milieu du terrain (u = 52,5), B9 figé à 1,5 m devant lui ; éteinte, il conduit (l'option dribble existe mais sa note est plus basse) ; allumée avec la part du tiers médian à 1, à la première décision il dribble B9 ; les notes des options sont les mêmes")]
    public void R271LeDribbleSEngage()
    {
        (string, double)[] parts = Parts(0.0, 1.0, 0.0);
        Partie eteinte = Jouer(SceneDuDribble(52.5), Libres, BallonTenuPar("A", 4), 20, false, 1, null, parts);
        Partie allumee = Jouer(SceneDuDribble(52.5), Libres, BallonTenuPar("A", 4), 20, true, 1, null, parts);
        DecisionNotee avant = PremiereDecision(eteinte, 4), apres = PremiereDecision(allumee, 4);
        _sortie.WriteLine($"éteinte : {avant.Choix} {avant.CibleDuChoix} (pas {avant.Pas}) ; allumée : {apres.Choix} {apres.CibleDuChoix} (pas {apres.Pas})");
        Assert.StartsWith("conduite", avant.Choix);
        Assert.Contains(avant.Options, o => o.Option == "dribble" && o.Cible == 9);
        Assert.Equal("dribble", apres.Choix);
        Assert.Equal(9, apres.CibleDuChoix);
        Assert.Equal(avant.Options.Select(o => (o.Option, o.Cible, o.Note)), apres.Options.Select(o => (o.Option, o.Cible, o.Note)));
        // Le duel est joué par la Physique comme tout dribble : une ligne « duel » déclenchée par un dribble, au pas du geste.
        Assert.Contains(allumee.Evenements, e => e.Genre == "duel" && e.ChampPropre("declencheur")!.EnJson() == "\"dribble\"");
        Assert.DoesNotContain(eteinte.Evenements, e => e.Genre == "duel" && e.ChampPropre("declencheur")!.EnJson() == "\"dribble\"");
    }

    [Fact(DisplayName = "R271, la part de chaque tiers : avec la seule part du tiers médian à 1, A4 dribble à u = 52,5 mais ne dribble ni à u = 33 (tiers défensif) ni à u = 85 (tiers offensif) ; avec la seule part du tiers défensif à 1 il dribble à u = 33 (et pas à 52,5) ; avec la seule part du tiers offensif à 1 il dribble à u = 85 (et pas à 52,5)")]
    public void R271LesTiers()
    {
        string ChoixA(double u, (string, double)[] parts) =>
            PremiereDecision(Jouer(SceneDuDribble(u), Libres, BallonTenuPar("A", 4), 20, true, 1, null, parts), 4).Choix!;
        Assert.Equal("dribble", ChoixA(52.5, Parts(0.0, 1.0, 0.0)));
        Assert.NotEqual("dribble", ChoixA(33.0, Parts(0.0, 1.0, 0.0)));
        Assert.NotEqual("dribble", ChoixA(85.0, Parts(0.0, 1.0, 0.0)));
        Assert.Equal("dribble", ChoixA(33.0, Parts(1.0, 0.0, 0.0)));
        Assert.NotEqual("dribble", ChoixA(52.5, Parts(1.0, 0.0, 0.0)));
        Assert.Equal("dribble", ChoixA(85.0, Parts(0.0, 0.0, 1.0)));
        Assert.NotEqual("dribble", ChoixA(52.5, Parts(0.0, 0.0, 1.0)));
    }

    [Fact(DisplayName = "R271, ce qui l'arrête, même scène au milieu du terrain, trois parts à 1 : aucune part à 0 (jamais de dribble), B9 à 3 m derrière lui (pas d'option dribble : R47 veut un adversaire devant), « dribble.distance » à 0 m (aucun adversaire à portée) : allumée, le match est le même qu'éteinte, au bit près")]
    public void R271CeQuiLArrete()
    {
        var variantes = new (string Nom, double Ecart, (string, double)[] Reglages)[]
        {
            ("aucune part", 1.5, Parts(0.0, 0.0, 0.0)),
            ("B9 à 3 m derrière lui", -3.0, Parts(1.0, 1.0, 1.0)),
            ("dribble.distance à 0 m", 1.5, new[] { ("dribble.distance", 0.0), ("dribble.engage_defensif", 1.0), ("dribble.engage_median", 1.0), ("dribble.engage_offensif", 1.0) }),
        };
        foreach ((string nom, double ecart, (string, double)[] reglages) in variantes)
        {
            Partie eteinte = Jouer(SceneDuDribble(52.5, ecart), Libres, BallonTenuPar("A", 4), 20, false, 1, null, reglages);
            Partie allumee = Jouer(SceneDuDribble(52.5, ecart), Libres, BallonTenuPar("A", 4), 20, true, 1, null, reglages);
            Assert.Equal(eteinte.Empreinte, allumee.Empreinte);
            Assert.Equal(eteinte.Decisions.Count, allumee.Decisions.Count);
            Assert.DoesNotContain(allumee.Decisions, d => d.Choix == "dribble");
            _sortie.WriteLine($"{nom} : même match");
        }
    }


    // ------------------------------------------------------------------ l'interrupteur, la clé, le plan, les valeurs

    private static string[] Base() => LotsDeLEnsemble().Concat(new[] { "r246-interceptions-manquees", "r252-marqueur-du-receveur", "r258-contre-pressing", "r260-porteur-libre-avance", "r261-degagement-dernier-recours" }).ToArray();

    [Fact(DisplayName = "R271, interrupteur, match : la graine 42 éteinte garde l'empreinte d'avant le lot (6adb.4c65.52ef), la 18 aussi (6902.564c.223a) ; avec la base du lot (ensemble + R246, R252, R258, R260, R261) la graine 1 garde 2d39.bac7.782c ; R271 la change (ca77.1b46.44a8)")]
    public void InterrupteurMatchs()
    {
        string Match(long graine, bool r271, string[]? lots = null)
        {
            PreparationDuMatch preparation = PreparationDuMatch.Preparer(Depot.Racine, null, null);
            var moteur = (MoteurAgents)preparation.Moteur;
            if (lots != null) Interrupteurs.Appliquer(moteur, lots);
            moteur.AvecLeDribbleSEngage = r271;
            return ((Fin)JournalDuMatch.Jouer(moteur, preparation.Entree(graine, true)).Select(l => l.Ligne).Last()).Empreinte;
        }
        Assert.Equal("6adb.4c65.52ef", Match(42, false));
        Assert.Equal("6902.564c.223a", Match(18, false));
        Assert.Equal("2d39.bac7.782c", Match(1, false, Base()));
        Assert.Equal("ca77.1b46.44a8", Match(1, true, Base()));
    }

    [Fact(DisplayName = "R271, la clé « r271-le-dribble-s-engage » allume son interrupteur seul, le plan « lot-50 » existe, l'interrupteur éteint est celui d'avant, et les trois valeurs sont dans le fichier (0,0136 ; 0,0335 ; 0,0528)")]
    public void ClesEtPlan()
    {
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Assert.False(m.AvecLeDribbleSEngage);
        Interrupteurs.Appliquer(m, new[] { "r271-le-dribble-s-engage" });
        Assert.True(m.AvecLeDribbleSEngage);
        Assert.False(m.AvecLaRelanceNeSEternisePas);
        Assert.False(m.AvecContrePressing);
        Assert.Contains("lot-50", Plans.Noms);
        Assert.Equal(new InterrupteursDuLot50(false), InterrupteursDuLot50.Eteints);
        Assert.Equal(3, InterrupteursDuLot50.ReglagesLusParLaDecision.Count);
        Assert.All(InterrupteursDuLot50.ReglagesLusParLaDecision, nom => Assert.Contains(nom, NomsDesReglages.Tous));
        Assert.Equal(0.0136, Reglage("dribble.engage_defensif"), 9);
        Assert.Equal(0.0335, Reglage("dribble.engage_median"), 9);
        Assert.Equal(0.0528, Reglage("dribble.engage_offensif"), 9);
    }

    [Theory(DisplayName = "R271, les valeurs refusées : « dribble.engage_defensif » à −0,1, « dribble.engage_median » à 1,5 et « dribble.engage_offensif » à 2 arrêtent le match avant de jouer, en français, en nommant la clé et le fichier")]
    [InlineData("dribble.engage_defensif", -0.1)]
    [InlineData("dribble.engage_median", 1.5)]
    [InlineData("dribble.engage_offensif", 2.0)]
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
