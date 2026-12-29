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
/// Lot 55 « le porteur garde son axe, le défenseur de devant sort » (R280 et R281 : Decision/LeLot55.cs). Pas de fichier de situation : les scènes sont montées sur « s125 » dans une copie des données, effacée
/// aussitôt, avec la configuration d'ensemble n°2, F (qualite/balayage/2026-12-23/candidate-ensemble-2.txt, 46 lots) allumée. Les positions sont données dans le repère de A (son but en u = 0, il attaque vers u
/// croissant). R280 : A4, libre au milieu, court à (2 ; 5) m/s ; l'adversaire est à 40 m ; le bruit des notes est à 0,02 (écart de note de l'ordre de 0,001 à 0,006 entre deux conduites) et la graine est donnée dans
/// chaque test (rejouable ; cherchée par un balayage de graines). R281 : la scène de R259 (TestsDuLot44), B7 tient le ballon en (70 ; 0) et avance vers u décroissant, avec A9 de plus.
/// </summary>
public class TestsDuLot55
{
    private readonly ITestOutputHelper _sortie;

    public TestsDuLot55(ITestOutputHelper sortie) => _sortie = sortie;

    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    private static string[] LotsDeLEnsemble() =>
        File.ReadAllText(Path.Combine(Depot.Racine, "..", "qualite", "balayage", "2026-12-23", "candidate-ensemble-2.txt")).Trim().Split(',');

    private static string F(double x) => x.ToString(Invariant);

    private sealed record Partie(List<LigneDuJournal> Lignes, List<DecisionNotee> Decisions)
    {
        public Trame[] Trames => Lignes.OfType<Trame>().ToArray();
        public string Empreinte => ((Fin)Lignes[^1]).Empreinte;
    }

    /// <summary>Un joueur de la scène : (équipe, numéro, u, v). Les joueurs non cités sont rangés loin, figés.</summary>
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

    /// <summary>
    /// La partie jouée sur la scène. « libres » : les joueurs qui jouent, les autres sont figés ; « vitesse » : la vitesse de départ de A4 (repère de A) ; « possession » : l'équipe qui a le ballon ;
    /// « reglages » : des valeurs de réglage de la situation.
    /// </summary>
    private static Partie Jouer((string, int, double, double)[] scene, string[] libres, string possession, string ballon, int duree, bool r280, bool r281, long graine = 1, double[]? vitesse = null, params (string Nom, double Valeur)[] reglages)
    {
        string racine = Depot.CopieDesDonnees();
        try
        {
            string chemin = Path.Combine(racine, "donnees", "situations", "s125.json");
            JsonObject o = JsonNode.Parse(File.ReadAllText(chemin))!.AsObject();
            var joueurs = new JsonArray();
            foreach ((string equipe, int numero, double u, double v) in scene)
            {
                string statut = libres.Contains(equipe + numero) ? "libre" : "fige";
                string vit = vitesse != null && equipe == "A" && numero == 4 ? F(vitesse[0]) + "," + F(vitesse[1]) : "0,0";
                joueurs.Add(JsonNode.Parse($"{{\"equipe\":\"{equipe}\",\"numero\":{numero},\"statut\":\"{statut}\",\"position\":[{F(u)},{F(v)}],\"poste\":null,\"vitesse\":[{vit}],\"cible\":null,\"allure\":null,\"geste\":null,\"attributs\":{{}}}}"));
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
            m.AvecLePorteurGardeSonAxe = r280;
            m.AvecLeDefenseurDeDevantSort = r281;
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

    private static string Motif(JoueurDeTrame j) => j.ChampsAjoutes[0].Valeur.EnJson().Trim('"');

    private static JoueurDeTrame J(Trame t, string equipe, int numero) => (equipe == "A" ? t.JoueursA : t.JoueursB).Single(j => j.Numero == numero);

    private static DecisionNotee DecisionAuPas(Partie p, int numero, long pas) => p.Decisions.Single(d => d.Equipe == "A" && d.Numero == numero && d.Pas == pas);

    private static readonly (string, double) Bruit = ("decision.bruit", 0.02);
    private static readonly string[] Libres = { "A4", "A9", "A8" };
    private static readonly double[] Course = { 2.0, 5.0 };

    // La scène de R280 : A4 libre au milieu, qui court ; l'adversaire (B9) est à 40 m ; A9 et A8 des partenaires.
    private static (string, int, double, double)[] SceneDeLAxe() =>
        Scene(("A", 4, 45.0, 0.0), ("A", 9, 58.0, 8.0), ("A", 8, 49.0, -4.0), ("B", 1, 103.0, 0.0), ("B", 9, 85.0, 0.0));

    private static Partie JouerLAxe(bool r280, long graine, double[]? vitesse = null, params (string Nom, double Valeur)[] reglages) =>
        Jouer(SceneDeLAxe(), Libres, "A", BallonTenuPar("A", 4), 20, r280, false, graine, vitesse ?? Course, reglages.Prepend(Bruit).ToArray());

    private static OptionNotee Choisie(DecisionNotee d) => d.Options.Single(o => o.Option == d.Choix);

    private static OptionNotee Option(DecisionNotee d, string option) => d.Options.Single(o => o.Option == option);

    // ------------------------------------------------------------------ R280

    [Theory(DisplayName = "R280, le porteur garde son axe : A4 court (2 ; 5), aucun adversaire près, bruit 0,02 ; éteinte, la conduite change au pas 7 (graine 8 : conduite_but puis conduite_gauche ; graine 6 : conduite_droite puis conduite_but) pour moins de 0,0115 de note ; allumée, il garde la conduite du pas 2 ; les notes du pas 7 sont les mêmes")]
    [InlineData(8, "conduite_but", "conduite_gauche")]
    [InlineData(6, "conduite_droite", "conduite_but")]
    public void R280LePorteurGardeSonAxe(long graine, string premiere, string changee)
    {
        Partie eteinte = JouerLAxe(false, graine), allumee = JouerLAxe(true, graine);
        DecisionNotee avant = DecisionAuPas(eteinte, 4, 7), apres = DecisionAuPas(allumee, 4, 7);
        Assert.Equal(premiere, DecisionAuPas(eteinte, 4, 2).Choix);
        Assert.Equal(premiere, DecisionAuPas(allumee, 4, 2).Choix);
        Assert.Equal(changee, avant.Choix);
        double ecart = Choisie(avant).Note - Option(avant, premiere).Note;
        _sortie.WriteLine($"pas 7, éteinte : {avant.Choix} (écart de note {ecart:F4} avec {premiere}) ; allumée : {apres.Choix}");
        Assert.True(ecart > 0.0 && ecart <= Reglage("axe.ecart_net"));
        Assert.Equal(premiere, apres.Choix);
        Assert.Equal(avant.Options.Select(o => (o.Option, o.Cible, o.Note)), apres.Options.Select(o => (o.Option, o.Cible, o.Note)));
        Assert.NotEqual(eteinte.Empreinte, allumee.Empreinte);
    }

    [Fact(DisplayName = "R280, ce qui l'arrête, graine 8 : « axe.ecart_net » à 0 ou à 0,001 (l'écart de 0,0012 est une raison nette), « axe.vitesse_min » à 100 m/s, ou A4 qui court à 0,5 m/s : le match est le même qu'éteinte")]
    public void R280CeQuiLArrete()
    {
        Partie eteinte = JouerLAxe(false, 8);
        var variantes = new (string Nom, double[]? Vitesse, (string, double)[] Reglages)[]
        {
            ("ecart_net à 0", Course, new[] { ("axe.ecart_net", 0.0) }),
            ("ecart_net à 0,001", Course, new[] { ("axe.ecart_net", 0.001) }),
            ("vitesse_min à 100", Course, new[] { ("axe.vitesse_min", 100.0) }),
        };
        foreach ((string nom, double[]? vitesse, var reglages) in variantes)
        {
            Partie a = JouerLAxe(false, 8, vitesse, reglages), b = JouerLAxe(true, 8, vitesse, reglages);
            Assert.Equal(a.Empreinte, b.Empreinte);
            Assert.Equal(a.Decisions.Count, b.Decisions.Count);
            _sortie.WriteLine($"{nom} : même match ({a.Decisions.Count} décisions)");
        }
        // Un porteur lent n'a pas d'axe à garder : même match qu'éteinte (la vitesse de départ de A4 est de 0,5 m/s ; il est à la décision du pas 7 sous 3 m/s).
        double[] lent = { 0.0, 0.5 };
        Partie lenteEteinte = JouerLAxe(false, 8, lent), lenteAllumee = JouerLAxe(true, 8, lent);
        Assert.Equal(lenteEteinte.Empreinte, lenteAllumee.Empreinte);
        Assert.NotEqual(eteinte.Empreinte, JouerLAxe(true, 8).Empreinte);
    }

    // ------------------------------------------------------------------ R281

    private static readonly string[] LibresDeLaCourse = { "B7", "A5", "A3", "A8", "A6", "A9", "A4", "A2" };

    /// <summary>
    /// La scène de R281 (celle de R259, TestsDuLot44, avec A9 de plus) : B7, qui attaque vers u décroissant, tient le ballon en (70 ; 0) et avance ; A5 et A3, collés à lui, sont derrière ou à côté (A5 est le défenseur
    /// désigné de R75, motif « cadrage ») ; A8, à 8 m devant lui en (62 ; 2), et A9, à 11 m devant lui en (60 ; 5), sont les deux défenseurs de devant à portée ; A6, à 13 m en (59 ; −7), est hors de « presse.rayon » ;
    /// A4 et A2 sont à 25 m ou plus.
    /// </summary>
    private static (string, int, double, double)[] SceneDeLaSortie() =>
        Scene(("B", 7, 70.0, 0.0), ("A", 5, 70.8, 0.9), ("A", 3, 69.5, -1.5), ("A", 8, 62.0, 2.0), ("A", 6, 59.0, -7.0), ("A", 9, 60.0, 5.0), ("A", 4, 45.0, 4.0), ("A", 2, 45.0, -12.0), ("B", 9, 40.0, 0.0));

    private static Partie JouerLaSortie(bool r281, params (string Nom, double Valeur)[] reglages) =>
        Jouer(SceneDeLaSortie(), LibresDeLaCourse, "B", BallonTenuPar("B", 7), 70, false, r281, 1, null, reglages);

    /// <summary>Le premier pas où un joueur de A diffère entre les deux parties (motif ou position) et les joueurs qui diffèrent : l'effet direct de la règle, pas celui d'un match déjà divergé.</summary>
    private static (Trame? Trame, int[] Joueurs) PremierEcart(Partie eteinte, Partie allumee)
    {
        foreach (Trame t in allumee.Trames)
        {
            Trame avant = eteinte.Trames.Single(x => x.Pas == t.Pas);
            int[] differents = t.JoueursA.Where(j => Motif(j) != Motif(J(avant, "A", j.Numero)) || j.Position != J(avant, "A", j.Numero).Position).Select(j => j.Numero).ToArray();
            if (differents.Length > 0) return (t, differents);
        }
        return (null, Array.Empty<int>());
    }

    private static double Distance(Trame t, string e1, int n1, string e2, int n2) =>
        Math.Sqrt(Math.Pow(J(t, e1, n1).Position.X - J(t, e2, n2).Position.X, 2) + Math.Pow(J(t, e1, n1).Position.Y - J(t, e2, n2).Position.Y, 2)) / 100.0;

    [Fact(DisplayName = "R281, le défenseur de devant sort : B7 avance, A5 (collé à lui) est le désigné, A8 et A9 sont devant lui à moins de 12 m ; au premier pas où l'allumée diffère de l'éteinte (après « presse.duree », porteur à « axe.vitesse_min » ou plus), A8 et A9, les « presse.nombre » (2) plus proches devant lui à 12 m ou moins, hors le désigné (A5, collé à lui), prennent « pressing » et sont devant B7 ; A6, à 13 m, et A3, derrière lui, ne sont pas envoyés")]
    public void R281LeDefenseurDeDevantSort()
    {
        Partie eteinte = JouerLaSortie(false), allumee = JouerLaSortie(true);
        (Trame? premiere, int[] changes) = PremierEcart(eteinte, allumee);
        Assert.NotNull(premiere);
        Assert.True(premiere!.Pas > (long)Reglage("presse.duree"), $"la règle ne joue qu'après {Reglage("presse.duree")} pas : {premiere.Pas}");
        Trame av = eteinte.Trames.Single(x => x.Pas == premiere.Pas);
        _sortie.WriteLine($"premier écart au pas {premiere.Pas} : joueurs {string.Join(",", changes)} ; motifs éteinte/allumée : " + string.Join(" ", new[] { 3, 5, 6, 8, 9 }.Select(n => $"A{n} {Motif(J(av, "A", n))}/{Motif(J(premiere, "A", n))}")));
        Assert.Equal(new[] { 8, 9 }, changes);
        Assert.Equal("pressing", Motif(J(premiere, "A", 8)));
        Assert.Equal("pressing", Motif(J(premiere, "A", 9)));
        Assert.Equal("cadrage", Motif(J(premiere, "A", 5)));   // le désigné de R75 (A5, collé à B7) garde la main
        Assert.NotEqual("pressing", Motif(J(premiere, "A", 6)));   // A6 est à 13 m de B7 : hors de « presse.rayon » (12 m)
        Trame avantTrame = eteinte.Trames.Single(x => x.Pas == premiere.Pas);
        Assert.NotEqual("pressing", Motif(J(avantTrame, "A", 8)));
        Assert.NotEqual("pressing", Motif(J(avantTrame, "A", 9)));
        foreach (int n in new[] { 8, 9 })
        {
            Assert.True(J(premiere, "A", n).Position.X < J(premiere, "B", 7).Position.X, $"A{n} doit être devant B7 (B7 avance vers u décroissant)");
            Assert.True(Distance(premiere, "A", n, "B", 7) <= Reglage("presse.rayon"), $"A{n} à {Distance(premiere, "A", n, "B", 7):F1} m de B7");
        }
        // Ils courent sur lui : à la fin de la période suivante, A6 et A9 sont plus près de B7 que dans la partie éteinte.
        Trame finAllumee = allumee.Trames.Single(t => t.Pas == premiere.Pas + 8), finEteinte = eteinte.Trames.Single(t => t.Pas == premiere.Pas + 8);
        foreach (int n in new[] { 8, 9 })
            Assert.True(Distance(finAllumee, "A", n, "B", 7) < Distance(finEteinte, "A", n, "B", 7) - 0.5, $"A{n} : {Distance(finAllumee, "A", n, "B", 7):F1} m contre {Distance(finEteinte, "A", n, "B", 7):F1} m éteinte");
        Assert.NotEqual(eteinte.Empreinte, allumee.Empreinte);
    }

    [Fact(DisplayName = "R281, « presse.nombre » : à 1, un seul des deux (A8, le plus proche) est envoyé ; à 0, « presse.duree » à 1000 pas, « axe.vitesse_min » à 100 m/s ou « presse.rayon » à 1 m : l'empreinte est celle de la règle éteinte")]
    public void R281CeQuiLArrete()
    {
        Partie eteinte = JouerLaSortie(false);
        Partie un = JouerLaSortie(true, ("presse.nombre", 1.0));
        (Trame? t1, int[] changes) = PremierEcart(eteinte, un);
        Assert.NotNull(t1);
        // À ce pas, un seul des défenseurs de devant, A8 (8 m, le plus proche), court sur B7 sous le motif « pressing » (l'éteinte n'en a aucun).
        Trame avant1 = eteinte.Trames.Single(x => x.Pas == t1!.Pas);
        int[] presses = new[] { 6, 8, 9 }.Where(n => Motif(J(t1!, "A", n)) == "pressing" && Motif(J(avant1, "A", n)) != "pressing").ToArray();
        _sortie.WriteLine($"presse.nombre 1 : premier écart au pas {t1!.Pas}, joueurs {string.Join(",", changes)}, envoyé : {string.Join(",", presses)}");
        Assert.Equal(new[] { 8 }, presses);
        foreach ((string nom, (string, double)[] reglages) in new[]
        {
            ("nombre 0", new[] { ("presse.nombre", 0.0) }), ("durée 1000", new[] { ("presse.duree", 1000.0) }),
            ("vitesse_min 100", new[] { ("axe.vitesse_min", 100.0) }), ("rayon 1", new[] { ("presse.rayon", 1.0) }),
        })
            Assert.True(JouerLaSortie(false, reglages).Empreinte == JouerLaSortie(true, reglages).Empreinte, nom);
    }

    [Fact(DisplayName = "Lot 55, chaque interrupteur n'éteint que sa règle : sur la scène de R280 (graine 8), R281 allumée seule donne le match d'éteinte ; sur la scène de R281, R280 allumée seule ne change que B7, le porteur : A joue les mêmes décisions que dans le match éteint jusqu'au pas où B7 joue autre chose")]
    public void ChaqueInterrupteurSeulementSaRegle()
    {
        Assert.Equal(JouerLAxe(false, 8).Empreinte, Jouer(SceneDeLAxe(), Libres, "A", BallonTenuPar("A", 4), 20, false, true, 8, Course, Bruit).Empreinte);
        Partie eteinte = JouerLaSortie(false), r280 = Jouer(SceneDeLaSortie(), LibresDeLaCourse, "B", BallonTenuPar("B", 7), 70, true, false, 1, null);
        // Les décisions des joueurs de A (les défenseurs) sont les mêmes tant que B7 joue les mêmes : on compare les notes du premier pas de B7.
        DecisionNotee a = eteinte.Decisions.Where(d => d.Equipe == "B" && d.Numero == 7).OrderBy(d => d.Pas).First();
        DecisionNotee b = r280.Decisions.Where(d => d.Equipe == "B" && d.Numero == 7).OrderBy(d => d.Pas).First();
        Assert.Equal(a.Options.Select(o => (o.Option, o.Cible, o.Note)), b.Options.Select(o => (o.Option, o.Cible, o.Note)));
        Assert.Equal(a.Choix, b.Choix);
    }

    // ------------------------------------------------------------------ les interrupteurs, les clés, le plan, les valeurs

    [Fact(DisplayName = "Lot 55, interrupteurs, matchs : la graine 42 éteinte garde l'empreinte d'avant le lot (6adb.4c65.52ef), la 18 aussi (6902.564c.223a) ; avec F (46 lots) la graine 1 garde ebe4.e6ed.25ba ; F + R280 + R281 la change (8c59.a7be.f532)")]
    public void InterrupteurMatchs()
    {
        string Match(long graine, bool r280, bool r281, string[]? lots = null)
        {
            PreparationDuMatch preparation = PreparationDuMatch.Preparer(Depot.Racine, null, null);
            var moteur = (MoteurAgents)preparation.Moteur;
            if (lots != null) Interrupteurs.Appliquer(moteur, lots);
            moteur.AvecLePorteurGardeSonAxe = r280;
            moteur.AvecLeDefenseurDeDevantSort = r281;
            return ((Fin)JournalDuMatch.Jouer(moteur, preparation.Entree(graine, true)).Select(l => l.Ligne).Last()).Empreinte;
        }
        Assert.Equal("6adb.4c65.52ef", Match(42, false, false));
        Assert.Equal("6902.564c.223a", Match(18, false, false));
        Assert.Equal("ebe4.e6ed.25ba", Match(1, false, false, LotsDeLEnsemble()));
        Assert.Equal("8c59.a7be.f532", Match(1, true, true, LotsDeLEnsemble()));
    }

    [Fact(DisplayName = "Lot 55, les clés « r280-le-porteur-garde-son-axe » et « r281-le-defenseur-de-devant-sort » allument chacune son interrupteur seul ; le plan « lot-55 » existe (6 configurations) ; les cinq valeurs sont lues dans le fichier (0,0115 ; 3 m/s ; 2 défenseurs ; 10 pas ; 12 m)")]
    public void Cles_Plan_Reglages()
    {
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Assert.False(m.AvecLePorteurGardeSonAxe);
        Assert.False(m.AvecLeDefenseurDeDevantSort);
        Interrupteurs.Appliquer(m, new[] { "r280-le-porteur-garde-son-axe" });
        Assert.True(m.AvecLePorteurGardeSonAxe);
        Assert.False(m.AvecLeDefenseurDeDevantSort);
        var n = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Interrupteurs.Appliquer(n, new[] { "r281-le-defenseur-de-devant-sort" });
        Assert.False(n.AvecLePorteurGardeSonAxe);
        Assert.True(n.AvecLeDefenseurDeDevantSort);
        Assert.False(n.AvecLAttenteNeDureQuUnTemps);
        Assert.Contains("lot-55", Plans.Noms);
        Assert.Equal(6, Plans.Construire("lot-55", Arguments.Lire("balayage", Array.Empty<string>(), new[] { "--lots" }, Array.Empty<string>()), PreparationDuMatch.Preparer(Depot.Racine, "agents", "base")).Count);
        Assert.Equal(new InterrupteursDuLot55(false, false), InterrupteursDuLot55.Eteints);
        Assert.Equal(new[] { "axe.ecart_net", "axe.vitesse_min", "presse.nombre", "presse.duree", "presse.rayon" }, InterrupteursDuLot55.ReglagesLusParLaDecision);
        Assert.All(InterrupteursDuLot55.ReglagesLusParLaDecision, nom => Assert.Contains(nom, NomsDesReglages.Tous));
        Assert.Equal(0.0115, Reglage("axe.ecart_net"), 9);
        Assert.Equal(3.0, Reglage("axe.vitesse_min"), 9);
        Assert.Equal(2.0, Reglage("presse.nombre"), 9);
        Assert.Equal(10.0, Reglage("presse.duree"), 9);
        Assert.Equal(12.0, Reglage("presse.rayon"), 9);
    }

    [Theory(DisplayName = "Lot 55, les valeurs refusées : « axe.ecart_net » à −1, « axe.vitesse_min » à −1, « presse.nombre » à −1, « presse.duree » à −1, « presse.rayon » à 0 arrêtent le match avant de jouer, en français, en nommant la clé et le fichier")]
    [InlineData("axe.ecart_net", -1.0)]
    [InlineData("axe.vitesse_min", -1.0)]
    [InlineData("presse.nombre", -1.0)]
    [InlineData("presse.duree", -1.0)]
    [InlineData("presse.rayon", 0.0)]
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
