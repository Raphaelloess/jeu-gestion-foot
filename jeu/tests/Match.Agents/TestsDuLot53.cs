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
/// Lot 53 « le porteur ne s'arrête pas, il garde son cap » (R276 et R277 : Decision/LeLot53.cs). Pas de fichier de situation : les scènes sont montées sur « s125 » dans une copie des données, effacée aussitôt, avec la
/// configuration d'ensemble n°2, F (qualite/balayage/2026-12-23/candidate-ensemble-2.txt, 46 lots) allumée. Les positions sont données dans le repère de A (son but en u = 0, il attaque vers u croissant ; sur le terrain x = u − 52,5 et y = −v).
/// La scène est construite pour le test (quelques joueurs, les autres rangés loin et figés). Le porteur, A4, est à 45 m de son but, au milieu du terrain. R276 : un adversaire, B9, à 2 m devant lui (la temporisation n'est choisie que sous la pression d'un adversaire à moins de 4 m, R260). R277 : A4 court (vitesse donnée dans le repère de A, u vers l'avant, v vers la gauche du terrain), B9 est à 40 m. La scène monte le bruit des notes (« decision.bruit » à 0,3, la valeur du jeu est 0,01) pour que le choix varie d'une graine à l'autre ; la graine est donnée dans le test (cherchée par un balayage de graines), la décision est rejouable.
/// </summary>
public class TestsDuLot53
{
    private readonly ITestOutputHelper _sortie;

    public TestsDuLot53(ITestOutputHelper sortie) => _sortie = sortie;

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
    private static Partie Jouer((string, int, double, double, string?)[] scene, string[] libres, string ballon, int duree, bool r276, bool r277, long graine = 1, double[]? vitesse = null, string[]? lotsEnPlus = null, params (string Nom, double Valeur)[] reglages)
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
                joueurs.Add(JsonNode.Parse($"{{\"equipe\":\"{equipe}\",\"numero\":{numero},\"statut\":\"{statut}\",\"position\":[{F(u)},{F(v)}],\"poste\":null,\"vitesse\":[{(vitesse != null && equipe == "A" && numero == 4 ? F(vitesse[0]) + "," + F(vitesse[1]) : "0,0")}],\"cible\":null,\"allure\":null,\"geste\":{geste ?? "null"},\"attributs\":{{}}}}"));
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
            m.AvecLAttenteNeDureQuUnTemps = r276;
            m.AvecLePorteurLanceGardeSonCap = r277;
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


    private static readonly (string, double) Bruit = ("decision.bruit", 0.3);
    private static readonly string[] Libres = { "A4", "A9", "A8" };
    private static readonly double[] Course = { 2.0, 5.0 };

    // La scène de R276 : A4 libre au milieu, un adversaire (B9) à 2 m devant lui ; A9 et A8 des partenaires.
    private static (string, int, double, double, string?)[] SceneAttente() =>
        Scene(("A", 4, 45.0, 0.0, null), ("A", 9, 58.0, 8.0, null), ("A", 8, 49.0, -4.0, null), ("B", 1, 103.0, 0.0, null), ("B", 9, 47.0, 0.0, null));

    // La scène de R277 : A4 court (2 m/s vers l'avant, 5 m/s vers la gauche du terrain) ; l'adversaire est à 40 m.
    private static (string, int, double, double, string?)[] SceneCourse() =>
        Scene(("A", 4, 45.0, 0.0, null), ("A", 9, 58.0, 8.0, null), ("A", 8, 49.0, -4.0, null), ("B", 1, 103.0, 0.0, null), ("B", 9, 85.0, 0.0, null));

    private static DecisionNotee DecisionAuPas(Partie p, int numero, long pas) => p.Decisions.Single(d => d.Equipe == "A" && d.Numero == numero && d.Pas == pas);

    private static bool EstUneConduite(string option) => option.StartsWith("conduite", StringComparison.Ordinal);

    /// <summary>L'angle en degrés entre la course de A4 (2 ; 5 dans le repère de A : x = u, y = −v) et la direction de la conduite « o » à partir de la position de la décision.</summary>
    private static double Virage(DecisionNotee d, OptionNotee o)
    {
        double vx = Course[0], vy = -Course[1];
        double dx = o.X - d.X, dy = o.Y - d.Y;
        return Math.Acos((dx * vx + dy * vy) / (Math.Sqrt(dx * dx + dy * dy) * Math.Sqrt(vx * vx + vy * vy))) * 180.0 / Math.PI;
    }

    // ------------------------------------------------------------------ R276

    [Fact(DisplayName = "R276, l'attente ne dure pas : A4 avec un adversaire à 2 m ; graine 127 (bruit 0,3) : éteinte, il temporise aux pas 2, 7 et 12 ; allumée, il temporise aux pas 2 et 7 (une seconde d'attente) et, au pas 12, joue la mieux notée des autres options ; les notes des options sont les mêmes")]
    public void R276LAttenteNeDurePas()
    {
        Partie eteinte = Jouer(SceneAttente(), Libres, BallonTenuPar("A", 4), 20, false, false, 127, null, null, Bruit);
        Partie allumee = Jouer(SceneAttente(), Libres, BallonTenuPar("A", 4), 20, true, false, 127, null, null, Bruit);
        foreach (long pas in new long[] { 2, 7, 12 }) Assert.Equal("temporisation", DecisionAuPas(eteinte, 4, pas).Choix);
        Assert.Equal("temporisation", DecisionAuPas(allumee, 4, 2).Choix);
        Assert.Equal("temporisation", DecisionAuPas(allumee, 4, 7).Choix);
        DecisionNotee avant = DecisionAuPas(eteinte, 4, 12);
        DecisionNotee apres = DecisionAuPas(allumee, 4, 12);
        OptionNotee autre = apres.Options.Where(o => o.Option != "temporisation").OrderByDescending(o => o.Note).First();
        _sortie.WriteLine($"pas 12, éteinte : {avant.Choix} ; allumée : {apres.Choix} {apres.CibleDuChoix} (adversaire à {apres.AdversaireLePlusProche:F1} m)");
        Assert.NotEqual("temporisation", apres.Choix);
        Assert.Equal(autre.Option, apres.Choix);
        Assert.Equal(autre.Cible, apres.CibleDuChoix);
        Assert.Equal(avant.Options.Select(o => (o.Option, o.Cible, o.Note)), apres.Options.Select(o => (o.Option, o.Cible, o.Note)));
    }

    [Fact(DisplayName = "R276, ce qui la règle : « attente.duree_max » à 0,5 s, la deuxième attente (pas 7) est refusée ; à 100 s, ou pour une seule attente de suite (graine 2), le match est le même qu'éteinte")]
    public void R276CeQuiLaRegle()
    {
        Partie courte = Jouer(SceneAttente(), Libres, BallonTenuPar("A", 4), 20, true, false, 127, null, null, Bruit, ("attente.duree_max", 0.5));
        Assert.Equal("temporisation", DecisionAuPas(courte, 4, 2).Choix);
        Assert.NotEqual("temporisation", DecisionAuPas(courte, 4, 7).Choix);
        Partie eteinte = Jouer(SceneAttente(), Libres, BallonTenuPar("A", 4), 20, false, false, 127, null, null, Bruit);
        Partie longue = Jouer(SceneAttente(), Libres, BallonTenuPar("A", 4), 20, true, false, 127, null, null, Bruit, ("attente.duree_max", 100.0));
        Assert.Equal(eteinte.Empreinte, longue.Empreinte);
        Assert.Equal(eteinte.Decisions.Count, longue.Decisions.Count);
        // Une seule attente de suite ne change rien : graine 2, A4 temporise au pas 2 puis conduit.
        Partie eteinte2 = Jouer(SceneAttente(), Libres, BallonTenuPar("A", 4), 20, false, false, 2, null, null, Bruit);
        Partie allumee2 = Jouer(SceneAttente(), Libres, BallonTenuPar("A", 4), 20, true, false, 2, null, null, Bruit);
        Assert.Equal("temporisation", DecisionAuPas(eteinte2, 4, 2).Choix);
        Assert.NotEqual("temporisation", DecisionAuPas(eteinte2, 4, 7).Choix);
        Assert.Equal(eteinte2.Empreinte, allumee2.Empreinte);
    }

    // ------------------------------------------------------------------ R277

    [Fact(DisplayName = "R277, le porteur lancé garde son cap : A4 court à (2 ; 5) m/s dans le repère de A, aucun adversaire près ; graine 18 (bruit 0,3) : éteinte, à la première décision (pas 2) il joue conduite_gauche, un virage de 113° ; allumée, il joue la conduite sûre la mieux notée qui demande moins de 90° ; les notes sont les mêmes")]
    public void R277LePorteurLanceGardeSonCap()
    {
        Partie eteinte = Jouer(SceneCourse(), Libres, BallonTenuPar("A", 4), 15, false, false, 18, Course, null, Bruit);
        Partie allumee = Jouer(SceneCourse(), Libres, BallonTenuPar("A", 4), 15, false, true, 18, Course, null, Bruit);
        DecisionNotee avant = DecisionAuPas(eteinte, 4, 2);
        DecisionNotee apres = DecisionAuPas(allumee, 4, 2);
        OptionNotee choisieAvant = avant.Options.Single(o => o.Option == avant.Choix);
        OptionNotee attendue = avant.Options.Where(o => EstUneConduite(o.Option) && o.Reussite >= 0.7 && Virage(avant, o) < 90.0).OrderByDescending(o => o.Note).First();
        _sortie.WriteLine($"éteinte : {avant.Choix} ({Virage(avant, choisieAvant):F0}°) ; allumée : {apres.Choix} ({Virage(apres, apres.Options.Single(o => o.Option == apres.Choix)):F0}°)");
        Assert.StartsWith("conduite", avant.Choix);
        Assert.True(Virage(avant, choisieAvant) >= 90.0);
        Assert.Equal(attendue.Option, apres.Choix);
        Assert.True(Virage(apres, apres.Options.Single(o => o.Option == apres.Choix)) < 90.0);
        Assert.Equal(avant.Options.Select(o => (o.Option, o.Cible, o.Note)), apres.Options.Select(o => (o.Option, o.Cible, o.Note)));
    }

    [Fact(DisplayName = "R277, ce qui l'arrête, même scène et même graine (18) : A4 ne court pas, « elan.vitesse_min » à 100 m/s, ou « elan.virage_max » à 120° (le virage de 113° passe) : le match est le même qu'éteinte")]
    public void R277CeQuiLArrete()
    {
        Partie eteinte = Jouer(SceneCourse(), Libres, BallonTenuPar("A", 4), 15, false, false, 18, Course, null, Bruit);
        var variantes = new (string Nom, double[]? Vitesse, (string, double)[] Reglages)[]
        {
            ("lent", new[] { 0.0, 0.5 }, new[] { Bruit }),
            ("vitesse_min à 100", Course, new[] { Bruit, ("elan.vitesse_min", 100.0) }),
            ("virage_max à 120", Course, new[] { Bruit, ("elan.virage_max", 120.0) }),
        };
        foreach ((string nom, double[]? vitesse, var reglages) in variantes)
        {
            Partie a = Jouer(SceneCourse(), Libres, BallonTenuPar("A", 4), 15, false, false, 18, vitesse, null, reglages);
            Partie b = Jouer(SceneCourse(), Libres, BallonTenuPar("A", 4), 15, false, true, 18, vitesse, null, reglages);
            Assert.Equal(a.Empreinte, b.Empreinte);
            Assert.Equal(a.Decisions.Count, b.Decisions.Count);
            _sortie.WriteLine($"{nom} : même match ({a.Decisions.Count} décisions)");
        }
        Assert.NotEqual(eteinte.Empreinte, Jouer(SceneCourse(), Libres, BallonTenuPar("A", 4), 15, false, true, 18, Course, null, Bruit).Empreinte);
    }

    [Fact(DisplayName = "Lot 53, chaque interrupteur n'éteint que sa règle : sur la scène de R277 (graine 18), R276 allumée seule donne le match d'éteinte ; sur la scène de R276 (graine 127), R277 allumée seule donne aussi le match d'éteinte")]
    public void ChaqueInterrupteurSeulementSaRegle()
    {
        Partie eteinteCourse = Jouer(SceneCourse(), Libres, BallonTenuPar("A", 4), 15, false, false, 18, Course, null, Bruit);
        Partie r276Course = Jouer(SceneCourse(), Libres, BallonTenuPar("A", 4), 15, true, false, 18, Course, null, Bruit);
        Assert.Equal(eteinteCourse.Empreinte, r276Course.Empreinte);
        Partie eteinteAttente = Jouer(SceneAttente(), Libres, BallonTenuPar("A", 4), 20, false, false, 127, null, null, Bruit);
        Partie r277Attente = Jouer(SceneAttente(), Libres, BallonTenuPar("A", 4), 20, false, true, 127, null, null, Bruit);
        Assert.Equal(eteinteAttente.Empreinte, r277Attente.Empreinte);
        Partie r276Attente = Jouer(SceneAttente(), Libres, BallonTenuPar("A", 4), 20, true, false, 127, null, null, Bruit);
        Assert.NotEqual(eteinteAttente.Empreinte, r276Attente.Empreinte);
    }

    // ------------------------------------------------------------------ l'interrupteur, la clé, le plan, la valeur

    [Fact(DisplayName = "Lot 53, interrupteur, match : la graine 42 éteinte garde l'empreinte d'avant le lot (6adb.4c65.52ef), la 18 aussi (6902.564c.223a) ; avec F (46 lots) la graine 1 garde ebe4.e6ed.25ba ; F + R276 et R277 la change (4d56.2cbb.a9cd)")]
    public void InterrupteurMatchs()
    {
        string Match(long graine, bool r276, bool r277, string[]? lots = null)
        {
            PreparationDuMatch preparation = PreparationDuMatch.Preparer(Depot.Racine, null, null);
            var moteur = (MoteurAgents)preparation.Moteur;
            if (lots != null) Interrupteurs.Appliquer(moteur, lots);
            moteur.AvecLAttenteNeDureQuUnTemps = r276;
            moteur.AvecLePorteurLanceGardeSonCap = r277;
            return ((Fin)JournalDuMatch.Jouer(moteur, preparation.Entree(graine, true)).Select(l => l.Ligne).Last()).Empreinte;
        }
        Assert.Equal("6adb.4c65.52ef", Match(42, false, false));
        Assert.Equal("6902.564c.223a", Match(18, false, false));
        Assert.Equal("ebe4.e6ed.25ba", Match(1, false, false, LotsDeLEnsemble()));
        Assert.Equal("4d56.2cbb.a9cd", Match(1, true, true, LotsDeLEnsemble()));
    }

    [Fact(DisplayName = "Lot 53, les clés « r276-l-attente-ne-dure-pas » et « r277-le-porteur-lance-garde-son-cap » allument chacune son interrupteur seul ; le plan « lot-53 » existe ; les trois valeurs sont lues dans le fichier (1 s, 3 m/s, 90°)")]
    public void Cles_Plan_Reglages()
    {
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Assert.False(m.AvecLAttenteNeDureQuUnTemps);
        Assert.False(m.AvecLePorteurLanceGardeSonCap);
        Interrupteurs.Appliquer(m, new[] { "r276-l-attente-ne-dure-pas" });
        Assert.True(m.AvecLAttenteNeDureQuUnTemps);
        Assert.False(m.AvecLePorteurLanceGardeSonCap);
        var n = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Interrupteurs.Appliquer(n, new[] { "r277-le-porteur-lance-garde-son-cap" });
        Assert.False(n.AvecLAttenteNeDureQuUnTemps);
        Assert.True(n.AvecLePorteurLanceGardeSonCap);
        Assert.False(n.AvecLePorteurLibreRegarde);
        Assert.Contains("lot-53", Plans.Noms);
        Assert.Equal(new InterrupteursDuLot53(false, false), InterrupteursDuLot53.Eteints);
        Assert.Equal(new[] { "attente.duree_max", "elan.vitesse_min", "elan.virage_max" }, InterrupteursDuLot53.ReglagesLusParLaDecision);
        Assert.All(InterrupteursDuLot53.ReglagesLusParLaDecision, nom => Assert.Contains(nom, NomsDesReglages.Tous));
        Assert.Equal(1.0, Reglage("attente.duree_max"), 9);
        Assert.Equal(3.0, Reglage("elan.vitesse_min"), 9);
        Assert.Equal(90.0, Reglage("elan.virage_max"), 9);
    }

    [Theory(DisplayName = "Lot 53, les valeurs refusées : « attente.duree_max » à −1, « elan.vitesse_min » à −1, « elan.virage_max » à 200 arrêtent le match avant de jouer, en français, en nommant la clé et le fichier")]
    [InlineData("attente.duree_max", -1.0)]
    [InlineData("elan.vitesse_min", -1.0)]
    [InlineData("elan.virage_max", 200.0)]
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
