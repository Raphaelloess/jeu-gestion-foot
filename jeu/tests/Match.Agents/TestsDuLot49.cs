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
/// Lot 49 « la relance ne s'éternise pas » (R270 : Decision/LeLot49.cs). Pas de fichier de situation : les scènes sont montées sur « s125 » dans une copie des données, effacée aussitôt, avec la
/// configuration d'ensemble (qualite/balayage/2026-12-23/candidate-ensemble.txt) allumée. Les positions sont données dans le repère de A (son but en u = 0, il attaque vers u croissant ; sur le terrain x = u − 52,5 et y = −v).
/// La scène est construite pour le test (quelques joueurs, les autres rangés loin et figés) : le porteur A4 et ses deux receveurs A3 et A5 sont libres, les autres joueurs de la scène sont figés à leur place. La durée de garde du ballon est ramenée à 1 s par un réglage de la scène (« relance.duree_max »), pour que la décision tombe avant que le porteur ne sorte de son tiers : dans le jeu, la valeur est de 5,5 s.
/// </summary>
public class TestsDuLot49
{
    private readonly ITestOutputHelper _sortie;

    public TestsDuLot49(ITestOutputHelper sortie) => _sortie = sortie;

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
    private static Partie Jouer((string, int, double, double, string?)[] scene, string[] libres, string ballon, int duree, bool r270, long graine = 1, string[]? lotsEnPlus = null, params (string Nom, double Valeur)[] reglages)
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
            m.AvecLaRelanceNeSEternisePas = r270;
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


    private static DecisionNotee DecisionDe(Partie p, int numero, long pas) => p.Decisions.Single(d => d.Equipe == "A" && d.Numero == numero && d.Pas == pas);


    /// <summary>La première décision de A (numéro donné) prise au pas « pasMin » ou après ; « possession » en pas écoulés depuis l'obtention.</summary>
    private static DecisionNotee PremiereDecisionApres(Partie p, int numero, long possessionMin) =>
        p.Decisions.Where(d => d.Equipe == "A" && d.Numero == numero && d.Possession >= possessionMin).OrderBy(d => d.Pas).First();

    private static DecisionNotee DecisionAuPas(Partie p, int numero, long pas) => p.Decisions.Single(d => d.Equipe == "A" && d.Numero == numero && d.Pas == pas);

    /// <summary>
    /// La scène de R270 : A4, défenseur, tient le ballon en (12,0 ; 0,0), à 12 m de son but (son tiers défensif va jusqu'à 35 m), sans aucun adversaire près de lui ; A3 en (22,0 ; 12,0) et A5 en (22,0 ; −12,0) sont libres, à 12 m de lui ;
    /// B9 (60,0 ; 0,0) est loin. Éteinte, A4 temporise (avec R260, il conduit).
    /// </summary>
    private static (string, int, double, double, string?)[] SceneDeLaRelance(double uDuPorteur = 12.0) =>
        Scene(("A", 4, uDuPorteur, 0.0, null), ("A", 3, uDuPorteur + 10.0, 12.0, null), ("A", 5, uDuPorteur + 10.0, -12.0, null), ("B", 1, 103.0, 0.0, null), ("B", 9, 60.0, 0.0, null));

    private static readonly (string, double) DureeCourte = ("relance.duree_max", 1.0);

    // ------------------------------------------------------------------ R270

    [Fact(DisplayName = "R270, la relance ne s'éternise pas : A4 tient le ballon à 12 m de son but, sans adversaire près de lui, A3 et A5 libres ; éteinte, il temporise (R144, par attente) ; allumée (garde de 1 s), à la première décision où il garde le ballon depuis 10 pas, il joue la passe au sol la mieux notée vers un receveur franc ; les notes des options sont les mêmes")]
    public void R270LaRelanceNeSEternisePas()
    {
        Partie allumee = Jouer(SceneDeLaRelance(), new[] { "A4", "A3", "A5" }, BallonTenuPar("A", 4), 20, true, 1, null, DureeCourte);
        DecisionNotee apres = PremiereDecisionApres(allumee, 4, 10);
        Partie eteinte = Jouer(SceneDeLaRelance(), new[] { "A4", "A3", "A5" }, BallonTenuPar("A", 4), 20, false, 1, null, DureeCourte);
        DecisionNotee avant = DecisionAuPas(eteinte, 4, apres.Pas);
        _sortie.WriteLine($"éteinte : {avant.Choix} {avant.CibleDuChoix} (pas {avant.Pas}, possession {avant.Possession}) ; allumée : {apres.Choix} {apres.CibleDuChoix}");
        Assert.Equal("temporisation", avant.Choix);
        Assert.Equal("passe_sol", apres.Choix);
        Assert.Contains(apres.CibleDuChoix, new int?[] { 3, 5 });
        Assert.Equal(avant.Options.Select(o => (o.Option, o.Cible, o.Note)), apres.Options.Select(o => (o.Option, o.Cible, o.Note)));
        // La passe jouée est la mieux notée des passes au sol sûres, à 25 m ou moins, vers un receveur à plus de 2 m de tout adversaire.
        double note = apres.Options.Single(o => o.Option == "passe_sol" && o.Cible == apres.CibleDuChoix).Note;
        Assert.DoesNotContain(apres.Options, o => o.Option == "passe_sol" && o.Reussite >= 0.7 && o.Longueur <= 25.0 && (o.AdversaireDuReceveur ?? 1e9) > 2.0 && o.Note > note + 1e-12);
    }

    [Fact(DisplayName = "R270, la conduite aussi : même scène avec R260 (le porteur libre avance) allumée, A4 conduit éteinte ; allumée, à la première décision où il garde le ballon depuis 10 pas, il joue une passe au sol vers A3 ou A5")]
    public void R270LaConduiteAussi()
    {
        string[] avecR260 = { "r260-porteur-libre-avance" };
        string[] libres = { "A4", "A3", "A5" };
        Partie allumee = Jouer(SceneDeLaRelance(), libres, BallonTenuPar("A", 4), 20, true, 1, avecR260, DureeCourte);
        DecisionNotee apres = PremiereDecisionApres(allumee, 4, 10);
        Partie eteinte = Jouer(SceneDeLaRelance(), libres, BallonTenuPar("A", 4), 20, false, 1, avecR260, DureeCourte);
        DecisionNotee avant = DecisionAuPas(eteinte, 4, apres.Pas);
        _sortie.WriteLine($"éteinte : {avant.Choix} {avant.CibleDuChoix} (pas {avant.Pas}, possession {avant.Possession}) ; allumée : {apres.Choix} {apres.CibleDuChoix}");
        Assert.StartsWith("conduite", avant.Choix);
        Assert.Equal("passe_sol", apres.Choix);
        Assert.Contains(apres.CibleDuChoix, new int?[] { 3, 5 });
    }

    [Fact(DisplayName = "R270, ce qui l'arrête, même scène : « relance.duree_max » à 100 s, « relance.tiers_jusqu_a » à 0,1 (A4, à 12 m, est hors de son tiers), A4 à 40 m de son but, « relance.receveur_franc » à 50 m (aucun receveur n'est franc), « passe_sure.pari » à 0,99 ou « passe_sure.longueur_max » à 1 m : A4 joue la même option qu'éteinte")]
    public void R270CeQuiLArrete()
    {
        Partie ref1 = Jouer(SceneDeLaRelance(), new[] { "A4", "A3", "A5" }, BallonTenuPar("A", 4), 20, true, 1, null, DureeCourte);
        long pas = PremiereDecisionApres(ref1, 4, 10).Pas;
        var variantes = new (string Nom, double? U, (string, double)[] Reglages)[]
        {
            ("durée de 100 s", null, new[] { ("relance.duree_max", 100.0) }),
            ("tiers à 0,1", null, new[] { DureeCourte, ("relance.tiers_jusqu_a", 0.1) }),
            ("A4 à 40 m", 40.0, new[] { DureeCourte }),
            ("receveur franc à 50 m", null, new[] { DureeCourte, ("relance.receveur_franc", 50.0) }),
            ("pari à 0,99", null, new[] { DureeCourte, ("passe_sure.pari", 0.99) }),
            ("longueur à 1 m", null, new[] { DureeCourte, ("passe_sure.longueur_max", 1.0) }),
        };
        foreach ((string nom, double? u, (string, double)[] reglages) in variantes)
        {
            Partie eteinte = Jouer(SceneDeLaRelance(u ?? 12.0), new[] { "A4", "A3", "A5" }, BallonTenuPar("A", 4), 20, false, 1, null, reglages);
            Partie allumee = Jouer(SceneDeLaRelance(u ?? 12.0), new[] { "A4", "A3", "A5" }, BallonTenuPar("A", 4), 20, true, 1, null, reglages);
            Assert.Equal(eteinte.Empreinte, allumee.Empreinte);
            Assert.Equal(eteinte.Decisions.Count, allumee.Decisions.Count);
            _sortie.WriteLine($"{nom} : même match (pas de la scène de référence {pas})");
        }
    }

    // ------------------------------------------------------------------ l'interrupteur, la clé, le plan, les valeurs

    private static string[] Base() => LotsDeLEnsemble().Concat(new[] { "r246-interceptions-manquees", "r252-marqueur-du-receveur", "r258-contre-pressing", "r260-porteur-libre-avance", "r261-degagement-dernier-recours" }).ToArray();

    [Fact(DisplayName = "R270, interrupteur, match : la graine 42 éteinte garde l'empreinte d'avant le lot (6adb.4c65.52ef), la 18 aussi (6902.564c.223a) ; avec la base du lot (ensemble + R246, R252, R258, R260, R261) la graine 1 garde 2d39.bac7.782c ; R270 la change (e443.dc79.555c)")]
    public void InterrupteurMatchs()
    {
        string Match(long graine, bool r270, string[]? lots = null)
        {
            PreparationDuMatch preparation = PreparationDuMatch.Preparer(Depot.Racine, null, null);
            var moteur = (MoteurAgents)preparation.Moteur;
            if (lots != null) Interrupteurs.Appliquer(moteur, lots);
            moteur.AvecLaRelanceNeSEternisePas = r270;
            return ((Fin)JournalDuMatch.Jouer(moteur, preparation.Entree(graine, true)).Select(l => l.Ligne).Last()).Empreinte;
        }
        Assert.Equal("6adb.4c65.52ef", Match(42, false));
        Assert.Equal("6902.564c.223a", Match(18, false));
        Assert.Equal("2d39.bac7.782c", Match(1, false, Base()));
        Assert.Equal("e443.dc79.555c", Match(1, true, Base()));
    }

    [Fact(DisplayName = "R270, la clé « r270-la-relance-ne-s-eternise-pas » allume son interrupteur seul, le plan « lot-49 » existe, l'interrupteur éteint est celui d'avant, et les deux valeurs sont dans le fichier (5,5 s, 2 m)")]
    public void ClesEtPlan()
    {
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Assert.False(m.AvecLaRelanceNeSEternisePas);
        Interrupteurs.Appliquer(m, new[] { "r270-la-relance-ne-s-eternise-pas" });
        Assert.True(m.AvecLaRelanceNeSEternisePas);
        Assert.False(m.AvecPasDEntreeSurUnReceveurMarque);
        Assert.False(m.AvecContrePressing);
        Assert.Contains("lot-49", Plans.Noms);
        Assert.Equal(new InterrupteursDuLot49(false), InterrupteursDuLot49.Eteints);
        Assert.Equal(2, InterrupteursDuLot49.ReglagesLusParLaDecision.Count);
        Assert.All(InterrupteursDuLot49.ReglagesLusParLaDecision, nom => Assert.Contains(nom, NomsDesReglages.Tous));
        Assert.Equal(5.5, Reglage("relance.duree_max"), 9);
        Assert.Equal(2.0, Reglage("relance.receveur_franc"), 9);
    }

    [Theory(DisplayName = "R270, les valeurs refusées : « relance.duree_max » à 0 et « relance.receveur_franc » à −1 arrêtent le match avant de jouer, en français, en nommant la clé et le fichier")]
    [InlineData("relance.duree_max", 0.0)]
    [InlineData("relance.receveur_franc", -1.0)]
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
