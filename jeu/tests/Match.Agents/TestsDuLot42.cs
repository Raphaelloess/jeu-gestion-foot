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
/// Lot 42 « les attaquants partent avant le centre » (R255 : Decision/LeLot42.cs, appelée par JeuOuvert.AppelsDansLaSurface). Pas de fichier de situation : les scènes sont montées
/// sur « s125 » dans une copie des données, effacée aussitôt, avec la configuration d'ensemble (qualite/balayage/2026-12-23/candidate-ensemble.txt) allumée, R179 comprise.
/// Ce qu'on lit : le motif « appel_surface » des trames (R179 : les joueurs qui courent attaquer la surface).
/// </summary>
public class TestsDuLot42
{
    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    private static string[] LotsDeLEnsemble() =>
        File.ReadAllText(Path.Combine(Depot.Racine, "..", "qualite", "balayage", "2026-12-23", "candidate-ensemble.txt")).Trim().Split(',');

    private static string F(double x) => x.ToString(Invariant);

    /// <summary>Une scène : (équipe, numéro, u, v), dans le repère de A (son but en u = 0). Les joueurs non cités sont rangés loin, figés. Les cités de A sont libres.</summary>
    private static (string, int, double, double)[] Scene(params (string, int, double, double)[] cites)
    {
        var scene = new List<(string, int, double, double)>(cites);
        for (int n = 1; n <= 11; n++)
        {
            if (!scene.Any(j => j.Item1 == "A" && j.Item2 == n)) scene.Add(("A", n, 2.0, -33.0 + n * 0.5));
            if (!scene.Any(j => j.Item1 == "B" && j.Item2 == n)) scene.Add(("B", n, n == 1 ? 103.0 : 100.0, n == 1 ? 0.0 : 33.0 - n * 0.5));
        }
        return scene.ToArray();
    }

    /// <summary>La scène de R255 « le ballon est tenu » : A7 sur l'aile en (u ; 28), A9, A10 et A11 devant lui au milieu, le reste rangé.</summary>
    private static (string, int, double, double)[] SceneDuPorteurSurLAile(double u) =>
        Scene(("A", 7, u, 28.0), ("A", 9, u - 8.0, 6.0), ("A", 10, u - 10.0, -4.0), ("A", 11, u - 6.0, 14.0), ("A", 8, u - 14.0, -12.0));

    /// <summary>Les numéros des joueurs de A au motif « appel_surface » au pas 1 (le premier pas où les motifs sont écrits) de la scène jouée 3 secondes.</summary>
    private static int[] Appelants((string, int, double, double)[] scene, int porteur, bool r255, params (string Nom, double Valeur)[] reglages) =>
        Jouer(scene, porteur, r255, reglages).Trames.Where(t => t.Pas == 1).SelectMany(t => t.JoueursA)
            .Where(j => j.ChampsAjoutes[0].Valeur.EnJson().Trim('"') == ListeDActions.MotifAppelDeSurface).Select(j => j.Numero).OrderBy(n => n).ToArray();

    private sealed record Partie(List<LigneDuJournal> Lignes)
    {
        public Trame[] Trames => Lignes.OfType<Trame>().ToArray();
        public string Empreinte => ((Fin)Lignes[^1]).Empreinte;
    }

    private static Partie Jouer((string, int, double, double)[] scene, int porteur, bool r255, params (string Nom, double Valeur)[] reglages) =>
        Jouer(scene, porteur, r255, null, reglages);

    /// <summary>« passe » : le porteur joue au pas 1 une passe au sol imposée vers le partenaire « Vise », au point (U ; V) (statut « force_puis_fige »).</summary>
    private static Partie Jouer((string, int, double, double)[] scene, int porteur, bool r255, (double U, double V, int Vise)? passe, params (string Nom, double Valeur)[] reglages)
    {
        string racine = Depot.CopieDesDonnees();
        try
        {
            string chemin = Path.Combine(racine, "donnees", "situations", "s125.json");
            JsonObject o = JsonNode.Parse(File.ReadAllText(chemin))!.AsObject();
            var joueurs = new JsonArray();
            foreach ((string equipe, int numero, double u, double v) in scene)
            {
                bool libre = equipe == "A" && u > 5.0;
                bool impose = passe != null && equipe == "A" && numero == porteur;
                string statut = impose ? "force_puis_fige" : libre ? "libre" : "fige";
                string geste = impose
                    ? $"{{\"nom\":\"PASSER\",\"parametres\":{{\"point_vise\":[{F(passe!.Value.U)},{F(passe.Value.V)}],\"partenaire\":{passe.Value.Vise},\"trajectoire\":\"sol\",\"vitesse\":null}},\"erreur\":\"sans_erreur\",\"tirages\":null}}"
                    : "null";
                joueurs.Add(JsonNode.Parse($"{{\"equipe\":\"{equipe}\",\"numero\":{numero},\"statut\":\"{statut}\",\"position\":[{F(u)},{F(v)}],\"poste\":null,\"vitesse\":[0,0],\"cible\":null,\"allure\":null,\"geste\":{geste},\"attributs\":{{}}}}"));
            }
            o["joueurs"] = joueurs;
            o["deplacements"] = new JsonArray();
            o["duree"] = 3;
            o["ballon"]!["porteur"] = JsonNode.Parse($"{{\"equipe\":\"A\",\"numero\":{porteur}}}");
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
            m.AvecAppelsAnticipes = r255;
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

    // ------------------------------------------------------------------ R255 : les attaquants partent avant le centre

    [Fact(DisplayName = "R255, le joueur large tient le ballon avant le dernier tiers : A7 en (60 ; 28), à 45 m de la ligne de but (le dernier tiers commence à 35 m), éteinte aucun joueur de A n'attaque la surface ; allumée, trois joueurs de A (les plus vite arrivés aux trois points de R179 : A9, A10, A11) ont le motif « appel_surface » dès le premier pas")]
    public void LePorteurAvantLeDernierTiers()
    {
        Assert.Equal(Array.Empty<int>(), Appelants(SceneDuPorteurSurLAile(60.0), 7, false));
        int[] appelants = Appelants(SceneDuPorteurSurLAile(60.0), 7, true);
        Assert.Equal(3, appelants.Length);
        Assert.Equal(new[] { 9, 10, 11 }, appelants);
    }

    [Fact(DisplayName = "R255, ce qui l'arrête : A7 en (45 ; 28), à 60 m de la ligne de but (hors de la moitié adverse), « appel.avance_m » à 5 m (A7 à 45 m de la ligne de but, plus loin que 35 + 5), A7 à 15 m de l'axe (pas sur l'aile) : aucun appelant")]
    public void CeQuiLArrete()
    {
        Assert.Equal(Array.Empty<int>(), Appelants(SceneDuPorteurSurLAile(45.0), 7, true));
        Assert.Equal(Array.Empty<int>(), Appelants(SceneDuPorteurSurLAile(60.0), 7, true, ("appel.avance_m", 5.0)));
        Assert.Equal(3, Appelants(SceneDuPorteurSurLAile(60.0), 7, true, ("appel.avance_m", 12.0)).Length);
        (string, int, double, double)[] auCentre = Scene(("A", 7, 60.0, 15.0), ("A", 9, 52.0, 6.0), ("A", 10, 50.0, -4.0), ("A", 11, 54.0, 14.0), ("A", 8, 46.0, -12.0));
        Assert.Equal(Array.Empty<int>(), Appelants(auCentre, 7, true));
    }

    [Fact(DisplayName = "R255, dans le dernier tiers R179 est inchangée : A7 en (80 ; 28) a ses trois appelants éteinte comme allumée, et le match joué a la même empreinte")]
    public void DansLeDernierTiersRienNeChange()
    {
        (string, int, double, double)[] scene = SceneDuPorteurSurLAile(80.0);
        Assert.Equal(3, Appelants(scene, 7, false).Length);
        Assert.Equal(Appelants(scene, 7, false), Appelants(scene, 7, true));
    }

    [Fact(DisplayName = "R255, la passe en l'air : A8 passe vers A11 sur l'aile du dernier tiers (point visé en (82 ; 28)) ; allumée, pendant que le ballon vole A9 et A10 (pas le passeur A8, pas le receveur A11) ont le motif « appel_surface » ; éteinte, jamais pendant le vol")]
    public void LaPasseEnLAir()
    {
        (string, int, double, double)[] scene = Scene(("A", 8, 60.0, 14.0), ("A", 11, 82.0, 28.0), ("A", 9, 56.0, 4.0), ("A", 10, 58.0, -6.0), ("A", 6, 50.0, -20.0), ("A", 7, 52.0, 20.0));
        Partie eteinte = Jouer(scene, 8, false, (82.0, 28.0, 11)), allumee = Jouer(scene, 8, true, (82.0, 28.0, 11));
        Evenement passe = allumee.Lignes.OfType<Evenement>().First(e => e.Genre == "passe" && e.Equipe == "A" && e.Joueur == 8);
        Assert.Equal("11", passe.ChampPropre("vise")?.EnJson().Trim('"'));
        long debut = passe.Pas + 1;
        Trame enVol = allumee.Trames.First(t => t.Pas >= debut);
        int[] appelants = enVol.JoueursA.Where(j => j.ChampsAjoutes[0].Valeur.EnJson().Trim('"') == ListeDActions.MotifAppelDeSurface).Select(j => j.Numero).OrderBy(n => n).ToArray();
        Assert.DoesNotContain(8, appelants);
        Assert.DoesNotContain(11, appelants);
        Assert.NotEmpty(appelants);
        Trame memeInstant = eteinte.Trames.First(t => t.Pas >= debut);
        Assert.DoesNotContain(memeInstant.JoueursA, j => j.ChampsAjoutes[0].Valeur.EnJson().Trim('"') == ListeDActions.MotifAppelDeSurface);
    }

    // ------------------------------------------------------------------ les interrupteurs, la clé, le plan, la valeur

    [Fact(DisplayName = "R255, interrupteur, match : la graine 42 éteinte garde l'empreinte d'avant le lot (6adb.4c65.52ef), la 18 aussi (6902.564c.223a) ; avec la configuration d'ensemble, R255 change l'empreinte de la 42")]
    public void InterrupteurMatchs()
    {
        string Match(long graine, bool r255, bool ensemble = false)
        {
            PreparationDuMatch preparation = PreparationDuMatch.Preparer(Depot.Racine, null, null);
            var moteur = (MoteurAgents)preparation.Moteur;
            if (ensemble) Interrupteurs.Appliquer(moteur, LotsDeLEnsemble());
            moteur.AvecAppelsAnticipes = r255;
            return ((Fin)JournalDuMatch.Jouer(moteur, preparation.Entree(graine, true)).Select(l => l.Ligne).Last()).Empreinte;
        }
        Assert.Equal("6adb.4c65.52ef", Match(42, false));
        Assert.Equal("6902.564c.223a", Match(18, false));
        Assert.Equal("016e.9dc0.4925", Match(42, false, true));
        Assert.NotEqual("016e.9dc0.4925", Match(42, true, true));
    }

    [Fact(DisplayName = "R255, la clé « r255-appels-anticipes » allume l'interrupteur seul, le plan « lot-42 » existe, l'interrupteur éteint est celui d'avant, et la valeur « appel.avance_m » est dans le fichier (17,5) et lue par la Décision")]
    public void ClesEtPlan()
    {
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Assert.False(m.AvecAppelsAnticipes);
        Interrupteurs.Appliquer(m, new[] { "r255-appels-anticipes" });
        Assert.True(m.AvecAppelsAnticipes);
        Assert.False(m.AvecRelanceDuDefenseur);
        Assert.False(m.AvecCentreEstimeCommeUnCentre);
        Assert.Contains("lot-42", Plans.Noms);
        Assert.Equal(new InterrupteursDuLot42(false), InterrupteursDuLot42.Eteints);
        Assert.Equal(new[] { "appel.avance_m" }, InterrupteursDuLot42.ReglagesLusParLaDecision);
        Assert.All(InterrupteursDuLot42.ReglagesLusParLaDecision, nom => Assert.Contains(nom, NomsDesReglages.Tous));
        Assert.Equal(17.5, Reglage("appel.avance_m"), 9);
    }

    [Fact(DisplayName = "R255, la valeur refusée : « appel.avance_m » à −1 arrête le match avant de jouer, en français, en nommant la clé et le fichier")]
    public void ValeurRefusee()
    {
        string racine = Depot.CopieDesDonnees();
        try
        {
            string chemin = Path.Combine(racine, "donnees", "situations", "s125.json");
            JsonObject o = JsonNode.Parse(File.ReadAllText(chemin))!.AsObject();
            o["reglages"] = new JsonObject { ["appel.avance_m"] = -1.0 };
            File.WriteAllText(chemin, o.ToJsonString());
            var donnees = new DonneesDuJeu(racine);
            var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
            ErreurDEntree e = Assert.Throws<ErreurDEntree>(() => JournalDuMatch.Jouer(m, CommandeSituation.Entree(donnees, m, donnees.LireSituation("s125"), 1)).Select(l => l.Ligne).ToList());
            Assert.Contains("appel.avance_m", e.Message);
            Assert.Contains("donnees/reglages/agents.json", e.Message);
        }
        finally
        {
            try { Directory.Delete(racine, recursive: true); } catch (IOException) { }
        }
    }
}
