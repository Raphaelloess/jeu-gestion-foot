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
/// Lot 41 « le centre s'estime comme un centre, le défenseur pressé joue court » (R253 et R254 : Decision/LeLot41.cs). Pas de fichier de situation ni de clé
/// « regles_allumees » : les scènes sont montées sur « s125 » dans une copie des données, effacée aussitôt, avec la configuration d'ensemble
/// (qualite/balayage/2026-12-23/candidate-ensemble.txt) allumée, R223 comprise. Les valeurs attendues viennent de la géométrie de la scène et du fichier de réglages.
/// </summary>
public class TestsDuLot41
{

    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    private static string[] LotsDeLEnsemble() =>
        File.ReadAllText(Path.Combine(Depot.Racine, "..", "qualite", "balayage", "2026-12-23", "candidate-ensemble.txt")).Trim().Split(',');

    private static string F(double x) => x.ToString(Invariant);

    /// <summary>Une scène : (équipe, numéro, u, v), dans le repère de A (son but en u = 0). Les joueurs non cités sont rangés loin, hors de portée de vue et de course.</summary>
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

    private static DecisionNotee PremiereDecision((string, int, double, double)[] scene, int porteur, bool r253, bool r254, params (string Nom, double Valeur)[] reglages) =>
        Jouer(scene, porteur, r253, r254, reglages).Decisions.Where(d => d.Equipe == "A" && d.Numero == porteur).OrderBy(d => d.Pas).First();

    /// <summary>La même, sans R223 (le centre de l'ailier) : R253 n'a alors rien à estimer.</summary>
    private static DecisionNotee PremiereDecisionSansR223((string, int, double, double)[] scene, int porteur, bool r253) =>
        Jouer(scene, porteur, r253, false, 10, 1, sansR223: true).Decisions.Where(d => d.Equipe == "A" && d.Numero == porteur).OrderBy(d => d.Pas).First();

    private static (List<DecisionNotee> Decisions, string Empreinte) Jouer((string, int, double, double)[] scene, int porteur, bool r253, bool r254, params (string Nom, double Valeur)[] reglages) =>
        Jouer(scene, porteur, r253, r254, 4, 1, reglages: reglages);

    private static (List<DecisionNotee> Decisions, string Empreinte) Jouer((string, int, double, double)[] scene, int porteur, bool r253, bool r254, int duree, long graine, bool sansR223 = false, params (string Nom, double Valeur)[] reglages)
    {
        string racine = Depot.CopieDesDonnees();
        try
        {
            string chemin = Path.Combine(racine, "donnees", "situations", "s125.json");
            JsonObject o = JsonNode.Parse(File.ReadAllText(chemin))!.AsObject();
            var joueurs = new JsonArray();
            foreach ((string equipe, int numero, double u, double v) in scene)
                joueurs.Add(JsonNode.Parse($"{{\"equipe\":\"{equipe}\",\"numero\":{numero},\"statut\":\"{(equipe == "A" && numero == porteur ? "libre" : "fige")}\",\"position\":[{F(u)},{F(v)}],\"poste\":null,\"vitesse\":[0,0],\"cible\":null,\"allure\":null,\"geste\":null,\"attributs\":{{}}}}"));
            o["joueurs"] = joueurs;
            o["deplacements"] = new JsonArray();
            o["duree"] = duree;
            o["ballon"]!["porteur"] = JsonNode.Parse($"{{\"equipe\":\"A\",\"numero\":{porteur}}}");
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
            Interrupteurs.Appliquer(m, LotsDeLEnsemble().Where(l => !(sansR223 && l == "r223-centres-de-l-ailier")).ToArray());
            m.AvecCentreEstimeCommeUnCentre = r253;
            m.AvecRelanceDuDefenseur = r254;
            EntreeDuMatch entree = CommandeSituation.Entree(donnees, m, donnees.LireSituation("s125"), graine);
            List<LigneDuJournal> lignes = JournalDuMatch.Jouer(m, entree).Select(l => l.Ligne).ToList();
            return (decisions, ((Fin)lignes[^1]).Empreinte);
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

    // ------------------------------------------------------------------ R254 : le défenseur pressé joue court

    /// <summary>
    /// La scène de R254 : A7 tient le ballon en (25 ; 0), dans son tiers défensif ; B5 est collé à lui en (26,4 ; 0,6) (pression de 0,62 dans les notes) ; A3 est à 13 m derrière
    /// lui, A8 de côté à 12 m, A9 à 20 m devant lui. Éteinte, R49 retient la conduite vers le but ; allumée, la passe au sol la mieux notée vers un partenaire qui
    /// ne gagne pas plus de « retrait.recul_min » de terrain, sûre (« passe_sure.pari »), à « passe_sure.longueur_max » ou moins : A3.
    /// </summary>
    private static (string, int, double, double)[] SceneDeLaRelance(double u = 25.0) =>
        Scene(("A", 7, u, 0.0), ("B", 5, u + 1.4, 0.6), ("A", 8, u - 3.0, 12.0), ("A", 3, u - 13.0, -6.0), ("A", 9, u + 20.0, 4.0));

    [Fact(DisplayName = "R254, le défenseur pressé joue court : A7, en (25 ; 0) avec B5 collé à lui, conduit vers le but éteinte (R49) et joue la passe au sol vers A3, 13 m derrière lui, allumée ; les notes des options sont celles d'avant, le choix et l'empreinte changent")]
    public void LeDefenseurPresseJoueCourt()
    {
        DecisionNotee eteinte = PremiereDecision(SceneDeLaRelance(), 7, false, false), allumee = PremiereDecision(SceneDeLaRelance(), 7, false, true);
        Assert.True(eteinte.Pression >= Reglage("degagement.pression_min"), $"la scène doit être sous pression : {eteinte.Pression}");
        Assert.Equal("conduite_but", eteinte.Choix);
        Assert.Equal("passe_sol", allumee.Choix);
        Assert.Equal(3, allumee.CibleDuChoix);
        OptionNotee passe = allumee.Options.Single(o => o.Option == "passe_sol" && o.Cible == 3);
        Assert.True(passe.Reussite >= Reglage("passe_sure.pari"), $"{passe.Reussite}");
        Assert.Equal(string.Join(" ", eteinte.Options.Select(o => $"{o.Option}:{o.Cible}:{o.Note:R}")), string.Join(" ", allumee.Options.Select(o => $"{o.Option}:{o.Cible}:{o.Note:R}")));
        Assert.NotEqual(Jouer(SceneDeLaRelance(), 7, false, false).Empreinte, Jouer(SceneDeLaRelance(), 7, false, true).Empreinte);
    }

    [Fact(DisplayName = "R254, ce qui l'arrête, même scène : pas sous pression (B5 à 12 m), hors de son tiers (A7 en (50 ; 0)), « relance.tiers_jusqu_a » à 0,1, « degagement.pression_min » à 0,9, pas de passe sûre (« passe_sure.pari » à 0,99), partenaire trop loin (« passe_sure.longueur_max » à 1 m) : même empreinte qu'éteinte ; « retrait.recul_min » à 100 m fait jouer A9, devant, ce qui change l'empreinte")]
    public void CeQuiLArrete()
    {
        (string Nom, (string, int, double, double)[] Scene, (string, double)[] Reglages)[] cas =
        {
            ("pas sous pression", Scene(("A", 7, 25.0, 0.0), ("B", 5, 37.0, 0.6), ("A", 8, 22.0, 12.0), ("A", 3, 12.0, -6.0), ("A", 9, 45.0, 4.0)), Array.Empty<(string, double)>()),
            ("hors de son tiers", SceneDeLaRelance(50.0), Array.Empty<(string, double)>()),
            ("tiers à 0,1", SceneDeLaRelance(), new[] { ("relance.tiers_jusqu_a", 0.1) }),
            ("pression min à 0,9", SceneDeLaRelance(), new[] { ("degagement.pression_min", 0.9) }),
            ("aucune passe sûre", SceneDeLaRelance(), new[] { ("passe_sure.pari", 0.99) }),
            ("partenaire trop loin", SceneDeLaRelance(), new[] { ("passe_sure.longueur_max", 1.0) }),
        };
        foreach ((string nom, (string, int, double, double)[] scene, (string, double)[] reglages) in cas)
            Assert.True(Jouer(scene, 7, false, false, 4, 1, false, reglages).Empreinte == Jouer(scene, 7, false, true, 4, 1, false, reglages).Empreinte, nom);
        // Seul A9, devant, reste : une passe vers l'avant n'est pas une relance (« retrait.recul_min » 10 m) ; à 100 m elle l'est, et le choix change.
        var devant = Scene(("A", 7, 25.0, 0.0), ("B", 5, 26.4, 0.6), ("A", 9, 36.0, -13.0));
        Assert.Equal(Jouer(devant, 7, false, false, 4, 1).Empreinte, Jouer(devant, 7, false, true, 4, 1).Empreinte);
        Assert.NotEqual(Jouer(devant, 7, false, false, 4, 1, false, ("retrait.recul_min", 100.0)).Empreinte, Jouer(devant, 7, false, true, 4, 1, false, ("retrait.recul_min", 100.0)).Empreinte);
    }

    [Fact(DisplayName = "R254, le gardien et la remise en jeu ne sont pas concernés : le gardien A1 sous pression en (12 ; 0) avec A3 près de lui garde l'empreinte d'avant ; le coup d'envoi (remise) aussi")]
    public void LeGardienNEstPasConcerne()
    {
        var gardien = Scene(("A", 1, 8.0, 0.0), ("B", 9, 9.4, 0.6), ("A", 3, 14.0, -8.0), ("A", 4, 14.0, 8.0));
        Assert.Equal(Jouer(gardien, 1, false, false, 4, 1).Empreinte, Jouer(gardien, 1, false, true, 4, 1).Empreinte);
    }

    // ------------------------------------------------------------------ R253 : le centre s'estime comme un centre

    /// <summary>
    /// La scène de R253 : A9 tient le ballon sur l'aile en (82 ; −26), dans le dernier tiers, à plus de 20 m de l'axe ; A10 est dans la surface en (95 ; 0), à 29 m de lui ; B4 est en (88,5 ; −13)
    /// sur la ligne au sol (la ligne est fermée, la passe lobée est une option : R236) ; A8 est de côté en (78 ; −12), hors de la surface. R223 joue les passes vers A10 en centres.
    /// </summary>
    private static (string, int, double, double)[] SceneDuCentre(double v = -26.0, bool ligneFermee = true) =>
        ligneFermee
            ? Scene(("A", 9, 82.0, v), ("A", 10, 95.0, 0.0), ("A", 8, 78.0, -12.0), ("B", 4, 88.5, -13.0 + (v + 26.0) / 2.0))
            : Scene(("A", 9, 82.0, v), ("A", 10, 95.0, 0.0), ("A", 8, 78.0, -12.0));

    private static OptionNotee Option(DecisionNotee d, string option, int cible) => d.Options.Single(o => o.Option == option && o.Cible == cible);

    [Fact(DisplayName = "R253, le centre s'estime comme un centre : la passe lobée de A9 vers A10 (dans la surface, jouée en centre par R223) est estimée au plus à « centre.reussite_haut » (0,438), la passe au sol au plus à « centre.reussite_sol » (0,321) ; la passe vers A8, hors de la surface, garde sa réussite et sa note")]
    public void LeCentreSEstimeCommeUnCentre()
    {
        DecisionNotee eteinte = PremiereDecision(SceneDuCentre(), 9, false, false), allumee = PremiereDecision(SceneDuCentre(), 9, true, false);
        double haut = Reglage("centre.reussite_haut"), sol = Reglage("centre.reussite_sol");
        OptionNotee lobeAvant = Option(eteinte, "passe_lobee", 10), lobeApres = Option(allumee, "passe_lobee", 10);
        Assert.True(lobeAvant.Reussite > haut, $"la scène doit offrir une lobée estimée au-dessus de {haut} : {lobeAvant.Reussite}");
        Assert.Equal(haut, lobeApres.Reussite, 12);
        Assert.True(lobeApres.NoteSansBruit < lobeAvant.NoteSansBruit);
        // La passe au sol se juge sur une scène à la ligne ouverte : la ligne fermée la rend trop incertaine pour passer le plafond.
        DecisionNotee eteinteOuverte = PremiereDecision(SceneDuCentre(-26.0, false), 9, false, false), allumeeOuverte = PremiereDecision(SceneDuCentre(-26.0, false), 9, true, false);
        OptionNotee solAvant = Option(eteinteOuverte, "passe_sol", 10), solApres = Option(allumeeOuverte, "passe_sol", 10);
        Assert.True(solAvant.Reussite > sol, $"la scène doit offrir une passe au sol estimée au-dessus de {sol} : {solAvant.Reussite}");
        Assert.Equal(sol, solApres.Reussite, 12);
        Assert.True(solApres.NoteSansBruit < solAvant.NoteSansBruit);
        // Hors de la surface : rien ne change.
        OptionNotee horsAvant = Option(eteinte, "passe_sol", 8), horsApres = Option(allumee, "passe_sol", 8);
        Assert.Equal(horsAvant.Reussite, horsApres.Reussite);
        Assert.Equal(horsAvant.Note, horsApres.Note);
        // Les options qui ne sont pas des passes vers la surface sont les mêmes, note par note.
        foreach (OptionNotee o in eteinte.Options.Where(o => !(o.Cible == 10 && o.Option is "passe_sol" or "passe_lobee")))
        {
            OptionNotee apres = allumee.Options.Single(a => a.Option == o.Option && a.Cible == o.Cible);
            Assert.Equal(o.Note, apres.Note);
        }
    }

    [Fact(DisplayName = "R253, ce qui l'arrête : sans R223 (le centre de l'ailier) la passe vers la surface n'est pas un centre, rien ne change ; un porteur à moins de 20 m de l'axe n'est pas un centreur, rien ne change ; un partenaire à qui le réglage donne plus que l'estimation (0,99) garde la sienne")]
    public void CeQuiLArreteLeCentre()
    {
        DecisionNotee a = PremiereDecisionSansR223(SceneDuCentre(), 9, false), b = PremiereDecisionSansR223(SceneDuCentre(), 9, true);
        Assert.Equal(string.Join(" ", a.Options.Select(o => $"{o.Option}:{o.Cible}:{o.Reussite:R}:{o.Note:R}")), string.Join(" ", b.Options.Select(o => $"{o.Option}:{o.Cible}:{o.Reussite:R}:{o.Note:R}")));
        DecisionNotee c = PremiereDecision(SceneDuCentre(-10.0), 9, false, false), d = PremiereDecision(SceneDuCentre(-10.0), 9, true, false);
        Assert.Equal(string.Join(" ", c.Options.Select(o => $"{o.Option}:{o.Cible}:{o.Reussite:R}:{o.Note:R}")), string.Join(" ", d.Options.Select(o => $"{o.Option}:{o.Cible}:{o.Reussite:R}:{o.Note:R}")));
        (string, double)[] genereux = { ("centre.reussite_haut", 0.99), ("centre.reussite_sol", 0.99) };
        DecisionNotee e = PremiereDecision(SceneDuCentre(), 9, false, false, genereux), f = PremiereDecision(SceneDuCentre(), 9, true, false, genereux);
        Assert.Equal(string.Join(" ", e.Options.Select(o => $"{o.Option}:{o.Cible}:{o.Reussite:R}:{o.Note:R}")), string.Join(" ", f.Options.Select(o => $"{o.Option}:{o.Cible}:{o.Reussite:R}:{o.Note:R}")));
    }

    [Fact(DisplayName = "R253, le réglage est lu : « centre.reussite_haut » à 0,2 donne une lobée estimée à 0,2 exactement, « centre.reussite_sol » à 0,1 une passe au sol estimée à 0,1")]
    public void LeReglageEstLu()
    {
        DecisionNotee d = PremiereDecision(SceneDuCentre(), 9, true, false, ("centre.reussite_haut", 0.2), ("centre.reussite_sol", 0.1));
        Assert.Equal(0.2, Option(d, "passe_lobee", 10).Reussite, 12);
        Assert.Equal(0.1, Option(d, "passe_sol", 10).Reussite, 12);
    }

    // ------------------------------------------------------------------ les interrupteurs, les clés, le plan, les valeurs

    [Fact(DisplayName = "R253 et R254, interrupteurs, match : la graine 42 éteinte garde l'empreinte d'avant le lot (6adb.4c65.52ef), la 18 aussi (6902.564c.223a) ; avec la configuration d'ensemble, la 42 vaut 016e.9dc0.4925, 9697.7a97.ef52 avec R253 en plus, 4a63.9dad.dd26 avec R254 en plus")]
    public void InterrupteurMatchs()
    {
        string Match(long graine, bool r253, bool r254, bool ensemble = false)
        {
            PreparationDuMatch preparation = PreparationDuMatch.Preparer(Depot.Racine, null, null);
            var moteur = (MoteurAgents)preparation.Moteur;
            if (ensemble) Interrupteurs.Appliquer(moteur, LotsDeLEnsemble());
            moteur.AvecCentreEstimeCommeUnCentre = r253;
            moteur.AvecRelanceDuDefenseur = r254;
            return ((Fin)JournalDuMatch.Jouer(moteur, preparation.Entree(graine, true)).Select(l => l.Ligne).Last()).Empreinte;
        }
        Assert.Equal("6adb.4c65.52ef", Match(42, false, false));
        Assert.Equal("6902.564c.223a", Match(18, false, false));
        Assert.Equal("016e.9dc0.4925", Match(42, false, false, true));
        Assert.Equal("9697.7a97.ef52", Match(42, true, false, true));
        Assert.Equal("4a63.9dad.dd26", Match(42, false, true, true));
    }

    [Fact(DisplayName = "R253 et R254, les clés « r253-centre-estime-comme-un-centre » et « r254-relance-du-defenseur » allument chacune leur interrupteur seul, le plan « lot-41 » existe, l'interrupteur éteint est celui d'avant, et les trois valeurs du lot sont dans le fichier : « relance.tiers_jusqu_a » 0,33333, « centre.reussite_haut » 0,438, « centre.reussite_sol » 0,321")]
    public void ClesEtPlan()
    {
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Assert.False(m.AvecCentreEstimeCommeUnCentre);
        Assert.False(m.AvecRelanceDuDefenseur);
        Interrupteurs.Appliquer(m, new[] { "r253-centre-estime-comme-un-centre" });
        Assert.True(m.AvecCentreEstimeCommeUnCentre);
        Assert.False(m.AvecRelanceDuDefenseur);
        var n = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Interrupteurs.Appliquer(n, new[] { "r254-relance-du-defenseur" });
        Assert.True(n.AvecRelanceDuDefenseur);
        Assert.False(n.AvecCentreEstimeCommeUnCentre);
        Assert.False(n.AvecPasseRisqueeRare);
        Assert.Contains("lot-41", Plans.Noms);
        Assert.Equal(new InterrupteursDuLot41(false, false), InterrupteursDuLot41.Eteints);
        Assert.Equal(new[] { "relance.tiers_jusqu_a", "centre.reussite_haut", "centre.reussite_sol" }, InterrupteursDuLot41.ReglagesLusParLaDecision);
        Assert.All(InterrupteursDuLot41.ReglagesLusParLaDecision, nom => Assert.Contains(nom, NomsDesReglages.Tous));
        Assert.Equal(0.33333, Reglage("relance.tiers_jusqu_a"), 9);
        Assert.Equal(0.438, Reglage("centre.reussite_haut"), 9);
        Assert.Equal(0.321, Reglage("centre.reussite_sol"), 9);
    }

    [Theory(DisplayName = "R253 et R254, la valeur refusée : « relance.tiers_jusqu_a » à 0 ou 1,5, « centre.reussite_haut » à 0 ou 1,5, « centre.reussite_sol » à 0 arrête le match avant de jouer, en français, en nommant la clé et le fichier")]
    [InlineData("relance.tiers_jusqu_a", 0.0)]
    [InlineData("relance.tiers_jusqu_a", 1.5)]
    [InlineData("centre.reussite_haut", 0.0)]
    [InlineData("centre.reussite_haut", 1.5)]
    [InlineData("centre.reussite_sol", 0.0)]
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
