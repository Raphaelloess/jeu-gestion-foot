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
/// Lot 44 « le contre-pressing, le porteur entouré, le porteur libre » (R258, R259 et R260 : Decision/LeLot44.cs). Pas de fichier de situation : les scènes sont montées sur « s125 »
/// dans une copie des données, effacée aussitôt, avec la configuration d'ensemble (qualite/balayage/2026-12-23/candidate-ensemble.txt) allumée. Les valeurs attendues viennent
/// de la géométrie de la scène et du fichier de réglages. Les positions sont données dans le repère de A (son but en u = 0, il attaque vers u croissant).
/// </summary>
public class TestsDuLot44
{
    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    private static string[] LotsDeLEnsemble() =>
        File.ReadAllText(Path.Combine(Depot.Racine, "..", "qualite", "balayage", "2026-12-23", "candidate-ensemble.txt")).Trim().Split(',');

    private static string F(double x) => x.ToString(Invariant);

    private sealed record Partie(List<LigneDuJournal> Lignes, List<DecisionNotee> Decisions)
    {
        public Trame[] Trames => Lignes.OfType<Trame>().ToArray();
        public string Empreinte => ((Fin)Lignes[^1]).Empreinte;
    }

    /// <summary>Une scène : (équipe, numéro, u, v, libre). Les joueurs non cités sont rangés loin, figés, hors de portée de vue et de course.</summary>
    private static (string, int, double, double, bool)[] Scene(params (string, int, double, double, bool)[] cites)
    {
        var scene = new List<(string, int, double, double, bool)>(cites);
        for (int n = 1; n <= 11; n++)
        {
            if (!scene.Any(j => j.Item1 == "A" && j.Item2 == n)) scene.Add(("A", n, 2.0, -33.0 + n * 0.5, false));
            if (!scene.Any(j => j.Item1 == "B" && j.Item2 == n)) scene.Add(("B", n, n == 1 ? 103.0 : 100.0, n == 1 ? 0.0 : 33.0 - n * 0.5, false));
        }
        return scene.ToArray();
    }

    private static Partie Jouer((string, int, double, double, bool)[] scene, string possession, string ballon, int duree, bool r258, bool r259, bool r260, long graine = 1, params (string Nom, double Valeur)[] reglages)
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
            m.AvecContrePressing = r258;
            m.AvecFermeLaCourse = r259;
            m.AvecPorteurLibreAvance = r260;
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

    private static string Motif(JoueurDeTrame j) => j.ChampsAjoutes[0].Valeur.EnJson().Trim('"');

    private static JoueurDeTrame J(Trame t, string equipe, int numero) => (equipe == "A" ? t.JoueursA : t.JoueursB).Single(j => j.Numero == numero);

    // ------------------------------------------------------------------ R258 : le contre-pressing

    private const string BallonLibreEn50 = "{\"etat\":\"libre\",\"porteur\":null,\"position\":[50,0],\"hauteur\":0,\"vitesse\":[0,0,0],\"remise\":null}";

    /// <summary>
    /// La scène de R258 : le ballon est libre en (50 ; 0), la possession est à A ; B9, libre, est à 30 cm : il le prend dès le premier pas, A perd le ballon en jeu. Autour : A8 à 3 m (le
    /// défenseur désigné de R75), A6 à 7 m, A7 à 11 m, A9 à 17 m (hors de « contre.rayon »), la ligne de A (2 à 5) à 8-10 m derrière ; tous libres. B, qui a le ballon, n'a que B9 près.
    /// </summary>
    private static (string, int, double, double, bool)[] SceneDeLaPerte() =>
        Scene(("B", 9, 50.3, 0.0, true), ("A", 8, 53.0, 0.0, true), ("A", 6, 46.0, -5.5, true), ("A", 7, 44.0, 9.0, true), ("A", 9, 60.0, 14.0, true),
              ("A", 2, 40.0, -24.0, true), ("A", 3, 40.0, -8.0, true), ("A", 4, 41.0, 8.0, true), ("A", 5, 40.0, 24.0, true));

    private static int[] QuiPresse(Partie p, long deuxieme, long troisieme) =>
        p.Trames.Where(t => t.Pas >= deuxieme && t.Pas <= troisieme).SelectMany(t => t.JoueursA.Where(j => Motif(j) == "pressing").Select(j => j.Numero)).Distinct().OrderBy(n => n).ToArray();

    [Fact(DisplayName = "R258, le contre-pressing : A perd le ballon en jeu (B9 le prend en (50 ; 0)) ; éteinte, A7 et A8 n'ont pas le motif « pressing » dans les 1,2 s qui suivent ; allumée, A8 (3 m) et A7 (11 m), les « contre.nombre » (2) plus proches hors défenseur désigné (A6) et hors ligne (2 à 5), l'ont et A7 court vers le ballon ; A9, à 17 m (hors de « contre.rayon » 15 m), non")]
    public void LeContrePressing()
    {
        Partie eteinte = Jouer(SceneDeLaPerte(), "A", BallonLibreEn50, 45, false, false, false), allumee = Jouer(SceneDeLaPerte(), "A", BallonLibreEn50, 45, true, false, false);
        int[] avant = QuiPresse(eteinte, 2, 12), apres = QuiPresse(allumee, 2, 12);
        int[] nouveaux = apres.Except(avant).ToArray();
        Assert.Equal(Reglage("contre.nombre"), nouveaux.Length);
        Assert.Equal(new[] { 7, 8 }, nouveaux);
        // A7 court vers le ballon : plus de 2 m plus près à la fin des 1,2 s qu'au début.
        Trame debut = allumee.Trames.Single(t => t.Pas == 2), fin = allumee.Trames.Single(t => t.Pas == 12);
        double Dist(Trame t, int n) => Math.Sqrt(Math.Pow(J(t, "A", n).Position.X - t.Ballon.Position.X, 2) + Math.Pow(J(t, "A", n).Position.Y - t.Ballon.Position.Y, 2)) / 100.0;
        Assert.True(Dist(fin, 7) < Dist(debut, 7) - 2.0, $"A7 : {Dist(debut, 7):F1} m puis {Dist(fin, 7):F1} m du ballon");
        Assert.NotEqual(eteinte.Empreinte, allumee.Empreinte);
    }

    [Fact(DisplayName = "R258, ce qui l'arrête, même scène : « contre.nombre » à 0 et « contre.rayon » à 0,5 m (personne à portée) donnent l'empreinte de la règle éteinte ; une équipe qui n'a pas perdu le ballon (A8 le tient, B9 à 8 m) n'est pas envoyée (empreinte éteinte : la perte jamais datée ne compte pas) ; « contre.duree » à 1 pas : A7 n'est plus envoyé à partir du pas 8")]
    public void CeQuiLArreteLeContrePressing()
    {
        foreach ((string nom, (string, double)[] reglages) in new[] { ("nombre 0", new[] { ("contre.nombre", 0.0) }), ("rayon 0,5", new[] { ("contre.rayon", 0.5) }) })
            Assert.True(Jouer(SceneDeLaPerte(), "A", BallonLibreEn50, 45, false, false, false, 1, reglages).Empreinte == Jouer(SceneDeLaPerte(), "A", BallonLibreEn50, 45, true, false, false, 1, reglages).Empreinte, nom);
        // Pas de perte : A garde le ballon (A8 le tient) ; B9 est à 8 m. Rien à presser, même empreinte.
        const string tenuParA8 = "{\"etat\":\"tenu\",\"porteur\":{\"equipe\":\"A\",\"numero\":8},\"position\":null,\"hauteur\":0,\"vitesse\":[0,0,0],\"remise\":null}";
        var sansPerte = Scene(("A", 8, 50.0, 0.0, true), ("A", 6, 46.0, -5.5, true), ("A", 7, 44.0, 9.0, true), ("B", 9, 58.0, 0.0, true));
        Assert.Equal(Jouer(sansPerte, "A", tenuParA8, 45, false, false, false).Empreinte, Jouer(sansPerte, "A", tenuParA8, 45, true, false, false).Empreinte);
        // La même perte avec « contre.duree » à 1 pas : la fenêtre est refermée presque aussitôt, A7 n'a plus le motif « pressing » de la règle à partir du pas 8.
        Partie courte = Jouer(SceneDeLaPerte(), "A", BallonLibreEn50, 45, true, false, false, 1, ("contre.duree", 1.0)), longue = Jouer(SceneDeLaPerte(), "A", BallonLibreEn50, 45, true, false, false);
        Assert.DoesNotContain(7, QuiPresse(courte, 8, 12));
        Assert.Contains(7, QuiPresse(longue, 8, 12));
    }

    // ------------------------------------------------------------------ R259 : le défenseur de devant cadre le porteur entouré

    private const string BallonTenuParB7 = "{\"etat\":\"tenu\",\"porteur\":{\"equipe\":\"B\",\"numero\":7},\"position\":null,\"hauteur\":0,\"vitesse\":[0,0,0],\"remise\":null}";

    /// <summary>
    /// La scène de R259 : B7 (qui attaque vers u décroissant) tient le ballon en (70 ; 0) et avance ; A5 (à 0,9 m) et A3 (à 1,6 m) sont collés à lui, A8 est à 8 m devant lui en (62 ; 2), A6 à 11 m
    /// devant lui de côté en (59 ; −7), tous libres ; A4 et A2 sont loin devant ; B9 est plus loin devant, figé.
    /// </summary>
    private static (string, int, double, double, bool)[] SceneDeLaCourse() =>
        Scene(("B", 7, 70.0, 0.0, true), ("A", 5, 70.8, 0.9, true), ("A", 3, 69.5, -1.5, true), ("A", 8, 62.0, 2.0, true), ("A", 6, 59.0, -7.0, true), ("A", 4, 45.0, 4.0, true), ("A", 2, 45.0, -12.0, true), ("B", 9, 40.0, 0.0, false));

    [Fact(DisplayName = "R259, le défenseur de devant cadre le porteur entouré : B7 avance depuis plus de « course.duree » (2 s) avec A5 et A3 collés à lui ; au premier pas où l'allumée diffère de l'éteinte, un seul joueur de A change, A6 (le plus proche des deux défenseurs devant lui à portée : A8, désigné, est exclu), et prend « cadrage » ; il est devant B7 dans le sens de sa course, à « course.rayon » (12 m) ou moins")]
    public void LeDefenseurDeDevantCadre()
    {
        Partie eteinte = Jouer(SceneDeLaCourse(), "B", BallonTenuParB7, 70, false, false, false), allumee = Jouer(SceneDeLaCourse(), "B", BallonTenuParB7, 70, false, true, false);
        long debut = (long)Reglage("course.duree");
        // Les deux parties sont les mêmes jusqu'au pas où la règle agit : le premier pas où un motif de A diffère est son effet direct, pas celui d'un match qui a déjà divergé.
        Trame? premiere = null;
        int[] changes = Array.Empty<int>();
        foreach (Trame t in allumee.Trames)
        {
            Trame avant = eteinte.Trames.Single(x => x.Pas == t.Pas);
            int[] differents = t.JoueursA.Where(j => Motif(j) != Motif(J(avant, "A", j.Numero)) || j.Position != J(avant, "A", j.Numero).Position).Select(j => j.Numero).ToArray();
            if (differents.Length > 0) { premiere = t; changes = differents; break; }
        }
        Assert.NotNull(premiere);
        Assert.True(premiere!.Pas > debut, $"la règle ne joue qu'après {debut} pas : {premiere.Pas}");
        Assert.Equal(new[] { 6 }, changes);
        Assert.Equal("cadrage", Motif(J(premiere, "A", 6)));
        Assert.NotEqual("cadrage", Motif(J(eteinte.Trames.Single(x => x.Pas == premiere.Pas), "A", 6)));
        Assert.True(J(premiere, "A", 6).Position.X < J(premiere, "B", 7).Position.X, "A6 doit être devant B7 (B7 avance vers u décroissant)");
        double d = Math.Sqrt(Math.Pow(J(premiere, "A", 6).Position.X - J(premiere, "B", 7).Position.X, 2) + Math.Pow(J(premiere, "A", 6).Position.Y - J(premiere, "B", 7).Position.Y, 2)) / 100.0;
        Assert.True(d <= Reglage("course.rayon"), $"A6 à {d:F1} m de B7");
        Assert.NotEqual(eteinte.Empreinte, allumee.Empreinte);
    }

    [Fact(DisplayName = "R259, ce qui l'arrête, même scène : « course.duree » à 1000 pas (le porteur n'est jamais tenu assez longtemps), « course.escorte » à 0 (personne ne l'entoure), « course.rayon » à 1 m (personne à portée) : l'empreinte est celle de la règle éteinte")]
    public void CeQuiLArreteLaCourse()
    {
        foreach ((string nom, (string, double)[] reglages) in new[] { ("durée 1000", new[] { ("course.duree", 1000.0) }), ("escorte 0", new[] { ("course.escorte", 0.0) }), ("rayon 1", new[] { ("course.rayon", 1.0) }) })
            Assert.True(Jouer(SceneDeLaCourse(), "B", BallonTenuParB7, 60, false, false, false, 1, reglages).Empreinte == Jouer(SceneDeLaCourse(), "B", BallonTenuParB7, 60, false, true, false, 1, reglages).Empreinte, nom);
    }

    // ------------------------------------------------------------------ R260 : le porteur libre conduit

    private const string BallonTenuParA7 = "{\"etat\":\"tenu\",\"porteur\":{\"equipe\":\"A\",\"numero\":7},\"position\":null,\"hauteur\":0,\"vitesse\":[0,0,0],\"remise\":null}";

    /// <summary>La scène de R260 : A7 tient le ballon en (70 ; 0), dans le dernier tiers, sans partenaire à qui passer ; l'adversaire le plus proche, B6, est à « d » m devant lui.</summary>
    private static (string, int, double, double, bool)[] SceneDuPorteurLibre(double d) =>
        Scene(("A", 7, 70.0, 0.0, true), ("B", 6, 70.0 + d, 0.0, false), ("B", 4, 100.0, 5.0, false));

    private static DecisionNotee Premiere(Partie p) => p.Decisions.Where(d => d.Equipe == "A" && d.Numero == 7).OrderBy(d => d.Pas).First();

    [Fact(DisplayName = "R260, le porteur libre n'attend pas : A7 tient le ballon en (70 ; 0), l'adversaire le plus proche à 14 m ; éteinte, R49 retient la temporisation (note 0,0342 contre 0,0339 à la meilleure conduite) ; allumée, il joue la meilleure conduite (conduite_but, réussite estimée 1,00 ≥ « passe_sure.pari ») ; les notes des options sont celles d'avant")]
    public void LePorteurLibreConduit()
    {
        DecisionNotee eteinte = Premiere(Jouer(SceneDuPorteurLibre(14.0), "A", BallonTenuParA7, 4, false, false, false)), allumee = Premiere(Jouer(SceneDuPorteurLibre(14.0), "A", BallonTenuParA7, 4, false, false, true));
        Assert.Equal("temporisation", eteinte.Choix);
        Assert.Equal("conduite_but", allumee.Choix);
        OptionNotee choisie = allumee.Options.First(o => o.Option == allumee.Choix);
        Assert.True(choisie.Reussite >= Reglage("passe_sure.pari"), $"{choisie.Reussite}");
        Assert.Equal(string.Join(" ", eteinte.Options.Select(o => $"{o.Option}:{o.Cible}:{o.Note:R}")), string.Join(" ", allumee.Options.Select(o => $"{o.Option}:{o.Cible}:{o.Note:R}")));
    }

    [Fact(DisplayName = "R260, ce qui l'arrête, même scène : « avance.distance_libre » à 20 m (l'adversaire à 14 m est trop près pour que le porteur soit libre) : il temporise comme éteinte ; l'adversaire à 8 m, la meilleure option de R49 n'est plus la temporisation mais la conduite : même choix éteinte et allumée")]
    public void CeQuiLArreteLePorteurLibre()
    {
        Assert.Equal("temporisation", Premiere(Jouer(SceneDuPorteurLibre(14.0), "A", BallonTenuParA7, 4, false, false, true, 1, ("avance.distance_libre", 20.0))).Choix);
        Assert.Equal("conduite_but", Premiere(Jouer(SceneDuPorteurLibre(8.0), "A", BallonTenuParA7, 4, false, false, false)).Choix);
        Assert.Equal("conduite_but", Premiere(Jouer(SceneDuPorteurLibre(8.0), "A", BallonTenuParA7, 4, false, false, true)).Choix);
    }

    // ------------------------------------------------------------------ les interrupteurs, les clés, le plan, les valeurs

    [Fact(DisplayName = "R258 à R260, interrupteurs, match : la graine 42 éteinte garde l'empreinte d'avant le lot (6adb.4c65.52ef), la 18 aussi (6902.564c.223a) ; avec la configuration d'ensemble, chaque règle allumée seule change l'empreinte de la graine 1 (e717.89fa.101e éteintes)")]
    public void InterrupteurMatchs()
    {
        string Match(long graine, bool r258, bool r259, bool r260, bool ensemble = false)
        {
            PreparationDuMatch preparation = PreparationDuMatch.Preparer(Depot.Racine, null, null);
            var moteur = (MoteurAgents)preparation.Moteur;
            if (ensemble) Interrupteurs.Appliquer(moteur, LotsDeLEnsemble());
            moteur.AvecContrePressing = r258;
            moteur.AvecFermeLaCourse = r259;
            moteur.AvecPorteurLibreAvance = r260;
            return ((Fin)JournalDuMatch.Jouer(moteur, preparation.Entree(graine, true)).Select(l => l.Ligne).Last()).Empreinte;
        }
        Assert.Equal("6adb.4c65.52ef", Match(42, false, false, false));
        Assert.Equal("6902.564c.223a", Match(18, false, false, false));
        Assert.Equal("e717.89fa.101e", Match(1, false, false, false, true));
        Assert.NotEqual("e717.89fa.101e", Match(1, true, false, false, true));
        Assert.NotEqual("e717.89fa.101e", Match(1, false, true, false, true));
        Assert.NotEqual("e717.89fa.101e", Match(1, false, false, true, true));
    }

    [Fact(DisplayName = "R258 à R260, les clés « r258-contre-pressing », « r259-ferme-la-course » et « r260-porteur-libre-avance » allument chacune leur interrupteur seul, le plan « lot-44 » existe, l'interrupteur éteint est celui d'avant, et les sept valeurs sont dans le fichier (50 pas, 2 joueurs, 15 m ; 20 pas, 3 m, 12 m ; 4 m) et lues par la Décision")]
    public void ClesEtPlan()
    {
        (string Cle, Func<MoteurAgents, bool[]> Lire)[] cas =
        {
            ("r258-contre-pressing", m => new[] { m.AvecContrePressing, m.AvecFermeLaCourse, m.AvecPorteurLibreAvance }),
            ("r259-ferme-la-course", m => new[] { m.AvecContrePressing, m.AvecFermeLaCourse, m.AvecPorteurLibreAvance }),
            ("r260-porteur-libre-avance", m => new[] { m.AvecContrePressing, m.AvecFermeLaCourse, m.AvecPorteurLibreAvance }),
        };
        for (int i = 0; i < cas.Length; i++)
        {
            var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
            Assert.Equal(new[] { false, false, false }, cas[i].Lire(m));
            Interrupteurs.Appliquer(m, new[] { cas[i].Cle });
            bool[] attendu = { false, false, false };
            attendu[i] = true;
            Assert.Equal(attendu, cas[i].Lire(m));
            Assert.False(m.AvecRepliDeLaLigne);
        }
        Assert.Contains("lot-44", Plans.Noms);
        Assert.Equal(new InterrupteursDuLot44(false, false, false), InterrupteursDuLot44.Eteints);
        Assert.Equal(new[] { "contre.duree", "contre.nombre", "contre.rayon", "course.duree", "course.escorte", "course.rayon", "avance.distance_libre" }, InterrupteursDuLot44.ReglagesLusParLaDecision);
        Assert.All(InterrupteursDuLot44.ReglagesLusParLaDecision, nom => Assert.Contains(nom, NomsDesReglages.Tous));
        Assert.Equal(50.0, Reglage("contre.duree"), 9);
        Assert.Equal(2.0, Reglage("contre.nombre"), 9);
        Assert.Equal(15.0, Reglage("contre.rayon"), 9);
        Assert.Equal(20.0, Reglage("course.duree"), 9);
        Assert.Equal(3.0, Reglage("course.escorte"), 9);
        Assert.Equal(12.0, Reglage("course.rayon"), 9);
        Assert.Equal(4.0, Reglage("avance.distance_libre"), 9);
    }

    [Theory(DisplayName = "R258 à R260, les valeurs refusées : « contre.rayon » à 0, « course.rayon » à 0, « contre.nombre » à −1 arrêtent le match avant de jouer, en français, en nommant la clé et le fichier")]
    [InlineData("contre.rayon", 0.0)]
    [InlineData("course.rayon", 0.0)]
    [InlineData("contre.nombre", -1.0)]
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
