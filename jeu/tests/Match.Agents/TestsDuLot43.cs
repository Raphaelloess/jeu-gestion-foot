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
using Xunit;

namespace Jeu.Tests.Agents;

/// <summary>
/// Lot 43 « le bloc se replie dans sa surface » (R256 et R257 : Decision/LeLot43.cs, appelée par DecisionDesJoueurs.Cibles). Pas de fichier de situation : les scènes sont montées
/// sur « s125 » dans une copie des données, effacée aussitôt, avec la configuration d'ensemble (qualite/balayage/2026-12-23/candidate-ensemble.txt) allumée.
/// Ce qu'on lit : la profondeur (distance à leur ligne de but) des joueurs de A, qui défend, à la dernière trame de la scène jouée 10 secondes ; B tient le ballon.
/// </summary>
public class TestsDuLot43
{
    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    private static string[] LotsDeLEnsemble() =>
        File.ReadAllText(Path.Combine(Depot.Racine, "..", "qualite", "balayage", "2026-12-23", "candidate-ensemble.txt")).Trim().Split(',');

    private static string F(double x) => x.ToString(Invariant);

    /// <summary>
    /// La scène : A défend (son but en u = 0) ; B7 tient le ballon en (uB ; vB) dans le repère de A, figé ; trois autres joueurs de B figés devant la surface ; la ligne de A (2 à 5) en u = 22,
    /// les milieux de A (6 à 9) en u = 34, les attaquants de A (10 et 11) en u = 60, tous libres ; le gardien et le reste de B rangés loin.
    /// </summary>
    private static (string, int, double, double, bool)[] Scene(double uB, double vB)
    {
        var s = new List<(string, int, double, double, bool)>
        {
            ("A", 1, 2.0, 0.0, false),
            ("A", 2, 22.0, -26.0, true), ("A", 3, 22.0, -9.0, true), ("A", 4, 22.0, 9.0, true), ("A", 5, 22.0, 26.0, true),
            ("A", 6, 34.0, -24.0, true), ("A", 7, 34.0, -8.0, true), ("A", 8, 34.0, 8.0, true), ("A", 9, 34.0, 24.0, true),
            ("A", 10, 60.0, -6.0, true), ("A", 11, 60.0, 6.0, true),
            ("B", 1, 103.0, 0.0, false), ("B", 7, uB, vB, false), ("B", 9, 38.0, 0.0, false), ("B", 10, 44.0, -14.0, false), ("B", 11, 44.0, 14.0, false),
        };
        for (int n = 2; n <= 11; n++)
            if (!s.Any(j => j.Item1 == "B" && j.Item2 == n)) s.Add(("B", n, 100.0, 33.0 - n * 0.5, false));
        return s.ToArray();
    }

    private sealed record Partie(List<LigneDuJournal> Lignes)
    {
        public Trame[] Trames => Lignes.OfType<Trame>().ToArray();
    }

    /// <summary>La profondeur (u, en mètres de sa ligne de but) de chaque joueur de A à la dernière trame : x en centimètres de −5 250 (le but de A) à 5 250.</summary>
    private static Dictionary<int, double> Profondeurs(Partie p) =>
        p.Trames[^1].JoueursA.ToDictionary(j => j.Numero, j => j.Position.X / 100.0 + 52.5);

    private static Partie Jouer((string, int, double, double, bool)[] scene, bool r256, bool r257, params (string Nom, double Valeur)[] reglages)
    {
        string racine = Depot.CopieDesDonnees();
        try
        {
            string chemin = Path.Combine(racine, "donnees", "situations", "s125.json");
            JsonObject o = JsonNode.Parse(File.ReadAllText(chemin))!.AsObject();
            var joueurs = new JsonArray();
            foreach ((string equipe, int numero, double u, double v, bool libre) in scene)
                joueurs.Add(JsonNode.Parse($"{{\"equipe\":\"{equipe}\",\"numero\":{numero},\"statut\":\"{(libre ? "libre" : "fige")}\",\"position\":[{F(u)},{F(v)}],\"poste\":null,\"vitesse\":[0,0],\"cible\":null,\"allure\":null,\"geste\":null,\"attributs\":{{}}}}"));
            o["joueurs"] = joueurs;
            o["deplacements"] = new JsonArray();
            o["duree"] = 100;
            o["possession"] = "B";
            o["ballon"]!["porteur"] = JsonNode.Parse("{\"equipe\":\"B\",\"numero\":7}");
            if (reglages.Length > 0)
            {
                var r = new JsonObject();
                foreach ((string nom, double valeur) in reglages) r[nom] = valeur;
                o["reglages"] = r;
            }
            File.WriteAllText(chemin, o.ToJsonString());
            var donnees = new DonneesDuJeu(racine);
            var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
            Interrupteurs.Appliquer(m, LotsDeLEnsemble());
            m.AvecRepliDeLaLigne = r256;
            m.AvecLesMilieuxQuiSuivent = r257;
            EntreeDuMatch entree = CommandeSituation.Entree(donnees, m, donnees.LireSituation("s125"), 1);
            return new Partie(JournalDuMatch.Jouer(m, entree).Select(l => l.Ligne).ToList());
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

    private static readonly int[] LaLigne = { 2, 3, 4, 5 };
    private static readonly int[] LesMilieux = { 6, 7, 8, 9 };

    // ------------------------------------------------------------------ R256 : la ligne se replie dans sa surface

    [Fact(DisplayName = "R256, B7 tient le ballon sur l'aile en (26 ; 28), à 26 m de la ligne de but de A : éteinte, la ligne de A (2 à 5) reste hors de la surface de A (plus de 16,5 m, mesure sur les quatre) ; allumée, les quatre sont à 12 m ou moins (11 m visés) ; les attaquants de A, loin devant, ne bougent pas")]
    public void LaLigneSeReplie()
    {
        Dictionary<int, double> eteinte = Profondeurs(Jouer(Scene(26.0, 28.0), false, false)), allumee = Profondeurs(Jouer(Scene(26.0, 28.0), true, false));
        Assert.All(LaLigne, n => Assert.True(eteinte[n] > 16.5, $"éteinte : A{n} à {eteinte[n]:F1} m"));
        Assert.All(LaLigne, n => Assert.True(allumee[n] <= 12.0, $"allumée : A{n} à {allumee[n]:F1} m"));
        Assert.Equal(eteinte[10], allumee[10], 6);
        Assert.Equal(eteinte[11], allumee[11], 6);
    }

    [Fact(DisplayName = "R256, ce qui l'arrête : le ballon dans l'axe (B7 en (26 ; 8), à moins de « centre.largeur_min » de l'axe), ou loin (B7 en (50 ; 28), hors du dernier tiers) : la ligne est la même éteinte et allumée")]
    public void CeQuiLArrete()
    {
        foreach ((double u, double v) in new[] { (26.0, 8.0), (50.0, 28.0) })
        {
            Dictionary<int, double> eteinte = Profondeurs(Jouer(Scene(u, v), false, false)), allumee = Profondeurs(Jouer(Scene(u, v), true, false));
            Assert.All(LaLigne.Concat(LesMilieux), n => Assert.Equal(eteinte[n], allumee[n], 6));
        }
    }

    [Fact(DisplayName = "R256, la valeur est lue : « repli.profondeur » à 16 m (au lieu de 11) arrête la ligne de A à 16 m, ni plus haut ni plus bas qu'avant la règle sur ceux qui étaient plus bas")]
    public void LaValeurEstLue()
    {
        Dictionary<int, double> a16 = Profondeurs(Jouer(Scene(26.0, 28.0), true, false, ("repli.profondeur", 16.0))), a11 = Profondeurs(Jouer(Scene(26.0, 28.0), true, false));
        Assert.All(LaLigne, n => Assert.True(a16[n] > a11[n] + 3.0, $"A{n} : {a16[n]:F1} contre {a11[n]:F1}"));
        Assert.All(LaLigne, n => Assert.True(a16[n] <= 17.0, $"A{n} à {a16[n]:F1} m"));
    }

    // ------------------------------------------------------------------ R257 : les milieux suivent

    [Fact(DisplayName = "R257, avec R256 : A9, au motif « placement » (milieu qui tient sa place de photo), finit au moins 5 m plus bas que sans R257 (la ligne est descendue de 6 m : de 17 à 11) ; A8, sur une ligne de passe (« ombre »), les attaquants et la ligne ne bougent pas de plus (A7, que d'autres rôles prennent en route, n'est pas testé) ; seule, sans R256, elle ne change rien")]
    public void LesMilieuxSuivent()
    {
        Dictionary<int, double> sans = Profondeurs(Jouer(Scene(26.0, 28.0), true, false)), avec = Profondeurs(Jouer(Scene(26.0, 28.0), true, true));
        Assert.True(sans[9] - avec[9] >= 5.0, $"A9 : {sans[9]:F1} sans, {avec[9]:F1} avec");
        Assert.Equal(sans[8], avec[8], 6);
        Assert.All(LaLigne, n => Assert.Equal(sans[n], avec[n], 6));
        Assert.Equal(sans[10], avec[10], 6);
        Assert.Equal(sans[11], avec[11], 6);
        Dictionary<int, double> seule = Profondeurs(Jouer(Scene(26.0, 28.0), false, true)), eteinte = Profondeurs(Jouer(Scene(26.0, 28.0), false, false));
        Assert.All(seule.Keys, n => Assert.Equal(eteinte[n], seule[n], 6));
    }

    // ------------------------------------------------------------------ les interrupteurs, les clés, le plan, la valeur

    [Fact(DisplayName = "R256 et R257, interrupteurs, match : la graine 42 éteinte garde l'empreinte d'avant le lot (6adb.4c65.52ef), la 18 aussi (6902.564c.223a) ; avec la configuration d'ensemble (016e.9dc0.4925 pour la 42), R256 change l'empreinte de la 42, et R257 sans R256 ne la change pas")]
    public void InterrupteurMatchs()
    {
        string Match(long graine, bool r256, bool r257, bool ensemble = false)
        {
            PreparationDuMatch preparation = PreparationDuMatch.Preparer(Depot.Racine, null, null);
            var moteur = (MoteurAgents)preparation.Moteur;
            if (ensemble) Interrupteurs.Appliquer(moteur, LotsDeLEnsemble());
            moteur.AvecRepliDeLaLigne = r256;
            moteur.AvecLesMilieuxQuiSuivent = r257;
            return ((Fin)JournalDuMatch.Jouer(moteur, preparation.Entree(graine, true)).Select(l => l.Ligne).Last()).Empreinte;
        }
        Assert.Equal("6adb.4c65.52ef", Match(42, false, false));
        Assert.Equal("6902.564c.223a", Match(18, false, false));
        Assert.Equal("016e.9dc0.4925", Match(42, false, false, true));
        Assert.Equal("016e.9dc0.4925", Match(42, false, true, true));
        Assert.NotEqual("016e.9dc0.4925", Match(42, true, false, true));
    }

    [Fact(DisplayName = "R256 et R257, les clés « r256-repli-de-la-ligne » et « r257-les-milieux-suivent » allument chacune leur interrupteur seul, le plan « lot-43 » existe, l'interrupteur éteint est celui d'avant, et la valeur « repli.profondeur » est dans le fichier (11) et lue par la Décision")]
    public void ClesEtPlan()
    {
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Assert.False(m.AvecRepliDeLaLigne);
        Assert.False(m.AvecLesMilieuxQuiSuivent);
        Interrupteurs.Appliquer(m, new[] { "r256-repli-de-la-ligne" });
        Assert.True(m.AvecRepliDeLaLigne);
        Assert.False(m.AvecLesMilieuxQuiSuivent);
        Assert.False(m.AvecAppelsAnticipes);
        var m2 = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Interrupteurs.Appliquer(m2, new[] { "r257-les-milieux-suivent" });
        Assert.True(m2.AvecLesMilieuxQuiSuivent);
        Assert.False(m2.AvecRepliDeLaLigne);
        Assert.Contains("lot-43", Plans.Noms);
        Assert.Equal(new InterrupteursDuLot43(false, false), InterrupteursDuLot43.Eteints);
        Assert.Equal(new[] { "repli.profondeur" }, InterrupteursDuLot43.ReglagesLusParLaDecision);
        Assert.All(InterrupteursDuLot43.ReglagesLusParLaDecision, nom => Assert.Contains(nom, NomsDesReglages.Tous));
        Assert.Equal(11.0, Reglage("repli.profondeur"), 9);
    }

    [Theory(DisplayName = "R256, la valeur refusée : « repli.profondeur » à 0 ou à 20 m (hors de ]0 ; 16,5]) arrête le match avant de jouer, en français, en nommant la clé et le fichier")]
    [InlineData(0.0)]
    [InlineData(20.0)]
    public void ValeurRefusee(double valeur)
    {
        string racine = Depot.CopieDesDonnees();
        try
        {
            string chemin = Path.Combine(racine, "donnees", "situations", "s125.json");
            JsonObject o = JsonNode.Parse(File.ReadAllText(chemin))!.AsObject();
            o["reglages"] = new JsonObject { ["repli.profondeur"] = valeur };
            File.WriteAllText(chemin, o.ToJsonString());
            var donnees = new DonneesDuJeu(racine);
            var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
            ErreurDEntree e = Assert.Throws<ErreurDEntree>(() => JournalDuMatch.Jouer(m, CommandeSituation.Entree(donnees, m, donnees.LireSituation("s125"), 1)).Select(l => l.Ligne).ToList());
            Assert.Contains("repli.profondeur", e.Message);
            Assert.Contains("donnees/reglages/agents.json", e.Message);
        }
        finally
        {
            try { Directory.Delete(racine, recursive: true); } catch (IOException) { }
        }
    }
}
