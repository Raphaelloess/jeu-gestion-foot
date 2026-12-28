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
/// Lot 47 « la passe qui ne change rien devant le but » (R266 et R267 : Decision/LeLot47.cs). Pas de fichier de situation : les scènes sont montées sur « s125 » dans une copie des données, effacée aussitôt, avec la
/// configuration d'ensemble (qualite/balayage/2026-12-23/candidate-ensemble.txt) allumée. Les positions sont données dans le repère de A (son but en u = 0, il attaque vers u croissant ; sur le terrain x = u − 52,5 et y = −v).
/// </summary>
public class TestsDuLot47
{
    private readonly ITestOutputHelper _sortie;

    public TestsDuLot47(ITestOutputHelper sortie) => _sortie = sortie;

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

    /// <summary>La partie jouée sur la scène. « libres » : les numéros de A et B qui jouent (les autres sont figés), « gesteDeA10 » : le geste que A10 est forcé de jouer au pas 1, ou rien.</summary>
    private static Partie Jouer((string, int, double, double, string?)[] scene, string[] libres, string ballon, int duree, bool r266, bool r267, long graine = 1, params (string Nom, double Valeur)[] reglages)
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
            Interrupteurs.Appliquer(m, LotsDeLEnsemble());
            m.AvecPasDeRetourSansAppel = r266;
            m.AvecPasDePasseDeContact = r267;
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

    // ------------------------------------------------------------------ la scène du ping-pong : la graine 2 du lot 47, pas 2425

    /// <summary>
    /// Les 22 joueurs de la graine 2 de la configuration d'ensemble + R246 + R252 + R258 + R260 + R261 au pas 2425 (repère de A), mesurés sur le journal : A10 tient le ballon en (86,89 ; 8,54), pressé par B3 à 0,46 m ; A7 en (85,33 ; 9,20)
    /// et A11 en (86,25 ; 6,30) sont à côté. Dans ce match, A10 joue au pas 2426 une passe de 1,5 m vers A7, qui la lui rend au pas 2428 (pression 1,0, adversaire à 1,8 m), puis A10 la lui rend au pas 2430.
    /// </summary>
    private static (string, int, double, double, string?)[] SceneDuPingPong() => new (string, int, double, double, string?)[]
    {
        ("A", 1, 13.04, 1.29, null), ("A", 2, 70.62, 30.17, null), ("A", 3, 60.95, 12.6, null), ("A", 4, 60.14, -7.67, null), ("A", 5, 71.28, -25.47, null), ("A", 6, 87.91, 28.9, null),
        ("A", 7, 85.33, 9.2, null), ("A", 8, 77.32, -5.02, null), ("A", 9, 87.7, -23.55, null), ("A", 10, 86.89, 8.54, null), ("A", 11, 86.25, 6.3, null),
        ("B", 1, 101.97, 1.77, null), ("B", 2, 91.92, -6.56, null), ("B", 3, 86.7, 8.11, null), ("B", 4, 86.34, 5.84, null), ("B", 5, 89.96, 14.78, null), ("B", 6, 85.74, -21.0, null),
        ("B", 7, 82.36, -3.4, null), ("B", 8, 85.08, 7.07, null), ("B", 9, 82.85, 22.21, null), ("B", 10, 66.15, -1.08, null), ("B", 11, 65.0, 8.03, null),
    };

    private static readonly string[] Tous = Enumerable.Range(1, 11).SelectMany(n => new[] { "A" + n, "B" + n }).ToArray();

    /// <summary>La scène des tests de R266 : celle du ping-pong, avec A7 en (85,89 ; 10,54). Mesurée en balayant les places de A7 : graine 2, A10 lui passe le ballon au pas 2 ; au pas 5, éteinte, A7 le rend à A10 (note 0,0792, contre 0,0672 la temporisation).</summary>
    private static (string, int, double, double, string?)[] SceneDuRetour() =>
        SceneDuPingPong().Where(j => j.Item1 + j.Item2 != "A7").Append(("A", 7, 85.89, 10.54, (string?)null)).ToArray();

    private static DecisionNotee DecisionDe(Partie p, int numero, long pas) => p.Decisions.Single(d => d.Equipe == "A" && d.Numero == numero && d.Pas == pas);

    // ------------------------------------------------------------------ R266

    [Fact(DisplayName = "R266, pas de retour sans appel : A10 passe à A7 (2,2 m) au pas 2 ; éteinte, A7 lui rend le ballon au pas 5 (passe au sol vers A10, 0,0792) ; allumée, A7 temporise (la passe vers A10 est refusée, la temporisation est la mieux notée des autres, 0,0672) ; les notes des options sont les mêmes")]
    public void R266RetourRefuse()
    {
        Partie eteinte = Jouer(SceneDuRetour(), Tous, BallonTenuPar("A", 10), 12, false, false, 2);
        Partie allumee = Jouer(SceneDuRetour(), Tous, BallonTenuPar("A", 10), 12, true, false, 2);
        DecisionNotee avant = DecisionDe(eteinte, 7, 5), apres = DecisionDe(allumee, 7, 5);
        Assert.Equal("passe_sol", avant.Choix);
        Assert.Equal(10, avant.CibleDuChoix);
        Assert.Equal("temporisation", apres.Choix);
        Assert.Equal(avant.Options.Select(o => (o.Option, o.Cible, o.Note)), apres.Options.Select(o => (o.Option, o.Cible, o.Note)));
    }

    [Fact(DisplayName = "R266, ce qui l'arrête, même scène : « passe_inutile.retour_deplacement » à 0 (le passeur est toujours « parti »), « passe_inutile.retour_duree » à 0 (le retour vient trop tard), ou « passe_inutile.zone » à 1 m (A7 est hors zone) : A7 rend le ballon à A10 au pas 5, comme éteinte")]
    public void R266CeQuiLArrete()
    {
        foreach ((string nom, double valeur) in new[] { ("passe_inutile.retour_deplacement", 0.0), ("passe_inutile.retour_duree", 0.0), ("passe_inutile.zone", 1.0) })
        {
            Partie p = Jouer(SceneDuRetour(), Tous, BallonTenuPar("A", 10), 12, true, false, 2, (nom, valeur));
            DecisionNotee d = DecisionDe(p, 7, 5);
            Assert.True(d.Choix == "passe_sol" && d.CibleDuChoix == 10, $"{nom} à {valeur} : A7 a joué {d.Choix} {d.CibleDuChoix}");
        }
    }

    // ------------------------------------------------------------------ R267

    [Fact(DisplayName = "R267, pas de passe de contact : A10 (pressé par B3, 0,46 m) a A7 à 2,2 m, qui ne le rapproche pas du but (gain de −1,8 m) ; éteinte, il lui passe le ballon au pas 2 ; allumée, il joue la passe au sol vers A6 (19,8 m) ; le gain de la passe vers A7 est bien inférieur à 3 m et sa longueur à 5 m")]
    public void R267ContactRefuse()
    {
        Partie eteinte = Jouer(SceneDuRetour(), Tous, BallonTenuPar("A", 10), 6, false, false, 2);
        Partie allumee = Jouer(SceneDuRetour(), Tous, BallonTenuPar("A", 10), 6, false, true, 2);
        DecisionNotee avant = DecisionDe(eteinte, 10, 2), apres = DecisionDe(allumee, 10, 2);
        Assert.Equal(("passe_sol", 7), (avant.Choix, avant.CibleDuChoix));
        OptionNotee versA7 = avant.Options.Single(o => o.Option == "passe_sol" && o.Cible == 7);
        Assert.InRange(versA7.Longueur, 0.0, Reglage("passe_inutile.contact_longueur"));
        Assert.Equal(("passe_sol", 6), (apres.Choix, apres.CibleDuChoix));
        Assert.Equal(avant.Options.Select(o => (o.Option, o.Cible, o.Note)), apres.Options.Select(o => (o.Option, o.Cible, o.Note)));
    }

    [Fact(DisplayName = "R267, ce qui l'arrête, même scène : « passe_inutile.contact_longueur » à 0 (la passe de 2,2 m n'est plus une passe de contact), ou « passe_inutile.zone » à 1 m : A10 passe à A7 au pas 2, comme éteinte")]
    public void R267CeQuiLArrete()
    {
        foreach ((string nom, double valeur) in new[] { ("passe_inutile.contact_longueur", 0.0), ("passe_inutile.zone", 1.0) })
        {
            Partie p = Jouer(SceneDuRetour(), Tous, BallonTenuPar("A", 10), 6, false, true, 2, (nom, valeur));
            DecisionNotee d = DecisionDe(p, 10, 2);
            Assert.True(d.Choix == "passe_sol" && d.CibleDuChoix == 7, $"{nom} à {valeur} : A10 a joué {d.Choix} {d.CibleDuChoix}");
        }
    }

    [Fact(DisplayName = "R266 et R267, le gardien n'est pas concerné : A1, gardien de A, tient le ballon à 2 m de A7 à moins de 25 m du but adverse ; allumées, il joue la même passe qu'éteintes (même empreinte)")]
    public void LeGardienNEstPasConcerne()
    {
        var scene = Scene(("A", 1, 90.0, 0.0, null), ("A", 7, 91.5, 1.5, null), ("A", 10, 70.0, 20.0, null));
        string[] libres = { "A1", "A7", "A10" };
        Partie eteinte = Jouer(scene, libres, BallonTenuPar("A", 1), 60, false, false, 1);
        Partie allumees = Jouer(scene, libres, BallonTenuPar("A", 1), 60, true, true, 1);
        Assert.Contains(eteinte.Evenements, e => e.Genre == "passe" && e.Equipe == "A" && e.Joueur == 1);
        Assert.Equal(eteinte.Empreinte, allumees.Empreinte);
    }

    // ------------------------------------------------------------------ les interrupteurs, les clés, le plan, les valeurs

    private static string[] Base() => LotsDeLEnsemble().Concat(new[] { "r246-interceptions-manquees", "r252-marqueur-du-receveur", "r258-contre-pressing", "r260-porteur-libre-avance", "r261-degagement-dernier-recours" }).ToArray();

    [Fact(DisplayName = "R266 et R267, interrupteurs, match : la graine 42 éteinte garde l'empreinte d'avant le lot (6adb.4c65.52ef), la 18 aussi (6902.564c.223a) ; avec la configuration d'ensemble, la graine 1 garde e717.89fa.101e ; avec la base du lot (ensemble + R246, R252, R258, R260, R261) 2d39.bac7.782c ; R266 seule la change (64c0.e589.d626), R267 seule aussi (e8c2.d939.ccb6)")]
    public void InterrupteurMatchs()
    {
        string Match(long graine, bool r266, bool r267, string[]? lots = null)
        {
            PreparationDuMatch preparation = PreparationDuMatch.Preparer(Depot.Racine, null, null);
            var moteur = (MoteurAgents)preparation.Moteur;
            if (lots != null) Interrupteurs.Appliquer(moteur, lots);
            moteur.AvecPasDeRetourSansAppel = r266;
            moteur.AvecPasDePasseDeContact = r267;
            return ((Fin)JournalDuMatch.Jouer(moteur, preparation.Entree(graine, true)).Select(l => l.Ligne).Last()).Empreinte;
        }
        Assert.Equal("6adb.4c65.52ef", Match(42, false, false));
        Assert.Equal("6902.564c.223a", Match(18, false, false));
        Assert.Equal("e717.89fa.101e", Match(1, false, false, LotsDeLEnsemble()));
        Assert.Equal("2d39.bac7.782c", Match(1, false, false, Base()));
        Assert.Equal("64c0.e589.d626", Match(1, true, false, Base()));
        Assert.Equal("e8c2.d939.ccb6", Match(1, false, true, Base()));
    }

    [Fact(DisplayName = "R266 et R267, les clés « r266-pas-de-retour-sans-appel » et « r267-pas-de-passe-de-contact » allument chacune leur interrupteur seul, le plan « lot-47 » existe, l'interrupteur éteint est celui d'avant, et les cinq valeurs sont dans le fichier (25 m, 3 m, 20 pas, 5 m, 3 m)")]
    public void ClesEtPlan()
    {
        string[] cles = { "r266-pas-de-retour-sans-appel", "r267-pas-de-passe-de-contact" };
        for (int i = 0; i < cles.Length; i++)
        {
            var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
            Assert.Equal(new[] { false, false }, new[] { m.AvecPasDeRetourSansAppel, m.AvecPasDePasseDeContact });
            Interrupteurs.Appliquer(m, new[] { cles[i] });
            bool[] attendu = { false, false };
            attendu[i] = true;
            Assert.Equal(attendu, new[] { m.AvecPasDeRetourSansAppel, m.AvecPasDePasseDeContact });
            Assert.False(m.AvecContrePressing);
        }
        Assert.Contains("lot-47", Plans.Noms);
        Assert.Equal(new InterrupteursDuLot47(false, false), InterrupteursDuLot47.Eteints);
        Assert.Equal(5, InterrupteursDuLot47.ReglagesLusParLaDecision.Count);
        Assert.All(InterrupteursDuLot47.ReglagesLusParLaDecision, nom => Assert.Contains(nom, NomsDesReglages.Tous));
        Assert.Equal(25.0, Reglage("passe_inutile.zone"), 9);
        Assert.Equal(3.0, Reglage("passe_inutile.retour_deplacement"), 9);
        Assert.Equal(20.0, Reglage("passe_inutile.retour_duree"), 9);
        Assert.Equal(5.0, Reglage("passe_inutile.contact_longueur"), 9);
        Assert.Equal(3.0, Reglage("passe_inutile.contact_gain"), 9);
    }

    [Theory(DisplayName = "R266 et R267, les valeurs refusées : « passe_inutile.zone » à 0, « retour_deplacement », « retour_duree », « contact_longueur » et « contact_gain » à −1 arrêtent le match avant de jouer, en français, en nommant la clé et le fichier")]
    [InlineData("passe_inutile.zone", 0.0)]
    [InlineData("passe_inutile.retour_deplacement", -1.0)]
    [InlineData("passe_inutile.retour_duree", -1.0)]
    [InlineData("passe_inutile.contact_longueur", -1.0)]
    [InlineData("passe_inutile.contact_gain", -1.0)]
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
