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
/// Lot 48 « les entrées dans la zone de moins de 25 m » (R268 et R269 : Decision/LeLot48.cs). Pas de fichier de situation : les scènes sont montées sur « s125 » dans une copie des données, effacée aussitôt, avec la
/// configuration d'ensemble (qualite/balayage/2026-12-23/candidate-ensemble.txt) allumée. Les positions sont données dans le repère de A (son but en u = 0, il attaque vers u croissant ; sur le terrain x = u − 52,5 et y = −v).
/// Les deux scènes sont construites pour le test (quelques joueurs, les autres rangés loin et figés) : seul le porteur est libre, les autres joueurs de la scène sont figés à leur place. On les a trouvées en balayant les places
/// jusqu'à une scène où, règle éteinte, le porteur joue la passe visée : dans le jeu, la temporisation « par attente » (R144) est notée à un cheveu au-dessus de la passe qu'elle attend (lot 35), et c'est elle qui l'emporte presque toujours.
/// </summary>
public class TestsDuLot48
{
    private readonly ITestOutputHelper _sortie;

    public TestsDuLot48(ITestOutputHelper sortie) => _sortie = sortie;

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
    private static Partie Jouer((string, int, double, double, string?)[] scene, string[] libres, string ballon, int duree, bool r268, bool r269, long graine = 1, params (string Nom, double Valeur)[] reglages)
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
            m.AvecLeCentreDePres = r268;
            m.AvecPasDEntreeSurUnReceveurMarque = r269;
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

    private static readonly string[] Tous = Enumerable.Range(1, 11).SelectMany(n => new[] { "A" + n, "B" + n }).ToArray();

    private static DecisionNotee DecisionDe(Partie p, int numero, long pas) => p.Decisions.Single(d => d.Equipe == "A" && d.Numero == numero && d.Pas == pas);

    /// <summary>
    /// La scène de R268 : A6, ailier, tient le ballon en (73,5 ; 24,0), à 31,5 m de la ligne de but (le dernier tiers va jusqu'à 35 m) ; A9 en (97,0 ; 0,0) et A11 en (94,0 ; −8,0) sont dans la surface adverse ; B6 (79,0 ; 25,0) est à 5,5 m,
    /// B4 (98,0 ; 9,0) garde la surface, B1 est au but. Éteinte, A6 joue la passe au sol vers A9 (une passe d'ailier vers la surface, le test de R223).
    /// </summary>
    private static (string, int, double, double, string?)[] SceneDuCentreDeLoin() =>
        Scene(("A", 6, 73.5, 24.0, null), ("A", 9, 97.0, 0.0, null), ("A", 11, 94.0, -8.0, null), ("B", 1, 103.0, 0.0, null), ("B", 6, 79.0, 25.0, null), ("B", 4, 98.0, 9.0, null));

    /// <summary>
    /// La scène de R269 : A6 tient le ballon en (73,5 ; 16,0), à 33,7 m du but adverse et hors de l'aile du dernier tiers (|v| = 16 m, sous « centre.largeur_min ») ; A9 en (95,0 ; 4,0), dans la zone, a B4 à 2,1 m ; A11 en (94,0 ; −10,0),
    /// dans la zone, a B7 à 1,9 m (en face, sur le même v : B7 en (95,9 ; −10,0)). Éteinte, A6 joue la passe au sol vers A11 (0,190, la même note que sa temporisation, de peu au-dessus).
    /// </summary>
    private static (string, int, double, double, string?)[] SceneDeLEntreeMarquee(double marqueurDeA11 = 1.9) =>
        Scene(("A", 6, 73.5, 16.0, null), ("A", 9, 95.0, 4.0, null), ("A", 11, 94.0, -10.0, null), ("B", 1, 103.0, 0.0, null), ("B", 6, 79.0, 17.0, null), ("B", 4, 95.0, 2.1, null), ("B", 7, 94.0 + marqueurDeA11, -10.0, null));

    // ------------------------------------------------------------------ R268

    [Fact(DisplayName = "R268, le centre part de près : A6, ailier à 31,5 m de la ligne de but (plus que 27,3 m), tient le ballon avec A9 libre dans la surface ; éteinte, il joue la passe au sol vers A9 (une passe d'ailier vers la surface) ; allumée, il joue la mieux notée des autres options (la temporisation) ; les notes des options sont les mêmes")]
    public void R268CentreDeLoinRefuse()
    {
        Partie eteinte = Jouer(SceneDuCentreDeLoin(), new[] { "A6" }, BallonTenuPar("A", 6), 6, false, false, 1);
        Partie allumee = Jouer(SceneDuCentreDeLoin(), new[] { "A6" }, BallonTenuPar("A", 6), 6, true, false, 1);
        DecisionNotee avant = DecisionDe(eteinte, 6, 2), apres = DecisionDe(allumee, 6, 2);
        Assert.Equal(("passe_sol", 9), (avant.Choix, avant.CibleDuChoix));
        Assert.Equal("temporisation", apres.Choix);
        Assert.True(avant.Options.Single(o => o.Option == "temporisation").Note >= apres.Options.Where(o => o.Option != "passe_sol" || o.Cible != 9).Max(o => o.Note) - 1e-12);
        Assert.Equal(avant.Options.Select(o => (o.Option, o.Cible, o.Note)), apres.Options.Select(o => (o.Option, o.Cible, o.Note)));
    }

    [Fact(DisplayName = "R268, ce qui l'arrête, même scène : « centre_proche.distance_max » à 32 m (A6 est à 31,5 m de la ligne de but), ou A6 à 20 m de la ligne de but (en (85,0 ; 24,0)) avec la valeur de 27,3 m : A6 joue la même option qu'éteinte")]
    public void R268CeQuiLArrete()
    {
        Partie p = Jouer(SceneDuCentreDeLoin(), new[] { "A6" }, BallonTenuPar("A", 6), 6, true, false, 1, ("centre_proche.distance_max", 32.0));
        DecisionNotee d = DecisionDe(p, 6, 2);
        Assert.Equal(("passe_sol", 9), (d.Choix, d.CibleDuChoix));
        var deProche = SceneDuCentreDeLoin().Where(j => j.Item1 + j.Item2 != "A6").Append(("A", 6, 85.0, 24.0, (string?)null)).ToArray();
        Partie eteinte = Jouer(deProche, new[] { "A6" }, BallonTenuPar("A", 6), 6, false, false, 1);
        Partie allumee = Jouer(deProche, new[] { "A6" }, BallonTenuPar("A", 6), 6, true, false, 1);
        DecisionNotee avant = DecisionDe(eteinte, 6, 2), apres = DecisionDe(allumee, 6, 2);
        Assert.Equal((avant.Choix, avant.CibleDuChoix), (apres.Choix, apres.CibleDuChoix));
    }

    // ------------------------------------------------------------------ R269

    [Fact(DisplayName = "R269, pas d'entrée sur un receveur marqué : A6 (33,7 m du but) a A11 dans la zone à 1,9 m de B7 (A9, à 2,1 m de B4, n'est pas marqué au sens de 2 m) ; éteinte, il joue la passe au sol vers A11 ; allumée, il joue la mieux notée des autres options (la temporisation) ; les notes sont les mêmes")]
    public void R269EntreeMarqueeRefusee()
    {
        Partie eteinte = Jouer(SceneDeLEntreeMarquee(), new[] { "A6" }, BallonTenuPar("A", 6), 6, false, false, 1);
        Partie allumee = Jouer(SceneDeLEntreeMarquee(), new[] { "A6" }, BallonTenuPar("A", 6), 6, false, true, 1);
        DecisionNotee avant = DecisionDe(eteinte, 6, 2), apres = DecisionDe(allumee, 6, 2);
        Assert.Equal(("passe_sol", 11), (avant.Choix, avant.CibleDuChoix));
        Assert.Equal("temporisation", apres.Choix);
        Assert.Equal(avant.Options.Select(o => (o.Option, o.Cible, o.Note)), apres.Options.Select(o => (o.Option, o.Cible, o.Note)));
        Assert.InRange(avant.Options.Single(o => o.Option == "passe_sol" && o.Cible == 11).AdversaireDuReceveur!.Value, 0.0, Reglage("entree_marquee.rayon"));
    }

    [Fact(DisplayName = "R269, ce qui l'arrête, même scène : « entree_marquee.rayon » à 0 (B7 est à 1,9 m, plus que 0 m), « entree_marquee.zone » à 1 m (la passe n'entre plus dans la zone), ou B7 à 2,1 m de A11 : A6 joue la passe au sol vers A11, comme éteinte")]
    public void R269CeQuiLArrete()
    {
        foreach ((string nom, double valeur) in new[] { ("entree_marquee.rayon", 0.0), ("entree_marquee.zone", 1.0) })
        {
            Partie p = Jouer(SceneDeLEntreeMarquee(), new[] { "A6" }, BallonTenuPar("A", 6), 6, false, true, 1, (nom, valeur));
            DecisionNotee d = DecisionDe(p, 6, 2);
            Assert.True(d.Choix == "passe_sol" && d.CibleDuChoix == 11, $"{nom} à {valeur} : A6 a joué {d.Choix} {d.CibleDuChoix}");
        }
        Partie loin = Jouer(SceneDeLEntreeMarquee(2.1), new[] { "A6" }, BallonTenuPar("A", 6), 6, false, true, 1);
        DecisionNotee l = DecisionDe(loin, 6, 2);
        Assert.Equal(("passe_sol", 11), (l.Choix, l.CibleDuChoix));
    }

    // ------------------------------------------------------------------ les interrupteurs, les clés, le plan, les valeurs

    private static string[] Base() => LotsDeLEnsemble().Concat(new[] { "r246-interceptions-manquees", "r252-marqueur-du-receveur", "r258-contre-pressing", "r260-porteur-libre-avance", "r261-degagement-dernier-recours" }).ToArray();

    [Fact(DisplayName = "R268 et R269, interrupteurs, match : la graine 42 éteinte garde l'empreinte d'avant le lot (6adb.4c65.52ef), la 18 aussi (6902.564c.223a) ; avec la base du lot (ensemble + R246, R252, R258, R260, R261) la graine 1 garde 2d39.bac7.782c ; R268 seule la change (b9e2.7d45.d1a3), R269 seule aussi (d9e5.f399.5393), les deux ensemble aussi (8724.f637.868f)")]
    public void InterrupteurMatchs()
    {
        string Match(long graine, bool r268, bool r269, string[]? lots = null)
        {
            PreparationDuMatch preparation = PreparationDuMatch.Preparer(Depot.Racine, null, null);
            var moteur = (MoteurAgents)preparation.Moteur;
            if (lots != null) Interrupteurs.Appliquer(moteur, lots);
            moteur.AvecLeCentreDePres = r268;
            moteur.AvecPasDEntreeSurUnReceveurMarque = r269;
            return ((Fin)JournalDuMatch.Jouer(moteur, preparation.Entree(graine, true)).Select(l => l.Ligne).Last()).Empreinte;
        }
        Assert.Equal("6adb.4c65.52ef", Match(42, false, false));
        Assert.Equal("6902.564c.223a", Match(18, false, false));
        Assert.Equal("2d39.bac7.782c", Match(1, false, false, Base()));
        Assert.Equal("b9e2.7d45.d1a3", Match(1, true, false, Base()));
        Assert.Equal("d9e5.f399.5393", Match(1, false, true, Base()));
        Assert.Equal("8724.f637.868f", Match(1, true, true, Base()));
    }

    [Fact(DisplayName = "R268 et R269, les clés « r268-le-centre-part-de-pres » et « r269-pas-d-entree-sur-un-receveur-marque » allument chacune leur interrupteur seul, le plan « lot-48 » existe, l'interrupteur éteint est celui d'avant, et les trois valeurs sont dans le fichier (27,3 m, 25 m, 2 m)")]
    public void ClesEtPlan()
    {
        string[] cles = { "r268-le-centre-part-de-pres", "r269-pas-d-entree-sur-un-receveur-marque" };
        for (int i = 0; i < cles.Length; i++)
        {
            var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
            Assert.Equal(new[] { false, false }, new[] { m.AvecLeCentreDePres, m.AvecPasDEntreeSurUnReceveurMarque });
            Interrupteurs.Appliquer(m, new[] { cles[i] });
            bool[] attendu = { false, false };
            attendu[i] = true;
            Assert.Equal(attendu, new[] { m.AvecLeCentreDePres, m.AvecPasDEntreeSurUnReceveurMarque });
            Assert.False(m.AvecContrePressing);
        }
        Assert.Contains("lot-48", Plans.Noms);
        Assert.Equal(new InterrupteursDuLot48(false, false), InterrupteursDuLot48.Eteints);
        Assert.Equal(3, InterrupteursDuLot48.ReglagesLusParLaDecision.Count);
        Assert.All(InterrupteursDuLot48.ReglagesLusParLaDecision, nom => Assert.Contains(nom, NomsDesReglages.Tous));
        Assert.Equal(27.3, Reglage("centre_proche.distance_max"), 9);
        Assert.Equal(25.0, Reglage("entree_marquee.zone"), 9);
        Assert.Equal(2.0, Reglage("entree_marquee.rayon"), 9);
    }

    [Theory(DisplayName = "R268 et R269, les valeurs refusées : « centre_proche.distance_max » et « entree_marquee.zone » à 0, « entree_marquee.rayon » à −1 arrêtent le match avant de jouer, en français, en nommant la clé et le fichier")]
    [InlineData("centre_proche.distance_max", 0.0)]
    [InlineData("entree_marquee.zone", 0.0)]
    [InlineData("entree_marquee.rayon", -1.0)]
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
