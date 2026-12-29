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
using Jeu.Match.Agents.Physique;
using Jeu.Match.Contrat;
using Jeu.Noyau;
using Xunit;
using Xunit.Abstractions;

namespace Jeu.Tests.Agents;

/// <summary>
/// Lot 54 « la course du porteur avec le ballon » (R278 : plafond à 0,94 et accélération à 0,76 avec le ballon ; R279 : le porteur ne freine pas pour le point qu'il vise). Deux familles :
/// (1) la Physique, sur une situation « essai » : un seul joueur, A7, tient le ballon et reçoit l'ordre CONDUIRE vers l'avant toutes les 0,5 s (comme la Décision), sur une longue ligne droite ; ce qu'on mesure
///     est sa vitesse tenue (distance sur 1 s), le pas où il a parcouru 5 m, et la même course rejouée en Python (specs/moteur-de-match/calculs/course_du_porteur_lot_54.py, modes « decisions » et « loi ») ;
/// (2) la Décision, montée comme au lot 53 (s125, F allumée) : elle prévoit comme le moteur, ses notes changent quand la règle est allumée.
/// Les valeurs sont celles de la mesure de 52 joueurs professionnels (recherche/statistiques/12-vitesse-avec-ballon-professionnels-2026.md).
/// </summary>
public class TestsDuLot54
{
    private readonly ITestOutputHelper _sortie;

    public TestsDuLot54(ITestOutputHelper sortie) => _sortie = sortie;

    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    private static string[] LotsDeLEnsemble() =>
        File.ReadAllText(Path.Combine(Depot.Racine, "..", "qualite", "balayage", "2026-12-23", "candidate-ensemble-2.txt")).Trim().Split(',');

    private static string F(double x) => x.ToString(Invariant);

    // ------------------------------------------------------------------ la Physique

    private sealed class DecisionDEssai : IDecision
    {
        private readonly Func<PhotoDeLInstant, JoueurVu, Intention> _intention;
        public DecisionDEssai(Func<PhotoDeLInstant, JoueurVu, Intention> intention) { _intention = intention; }
        public Intention Decider(PhotoDeLInstant photo, JoueurVu joueur, Hasard flux) => _intention(photo, joueur);
    }

    private static Intention Rester(JoueurVu j, Geste? geste = null) => new(new Deplacement(j.X, j.Y, 0.0, "placement"), geste);

    private static Geste Conduire(double dx, double dy) => new("CONDUIRE", Valeur.Objet(new[]
    {
        new Champ("direction", Valeur.Liste(new[] { Valeur.Reel(dx), Valeur.Reel(dy) })),
    }), PhysiqueDuPas.SansErreur);

    /// <summary>La trajectoire de A7, tenant le ballon sur « duree » pas, conduisant vers l'avant (u croissant) à chaque décision (tous les 5 pas) : ses abscisses en mètres, une par trame (pas 0 à duree).</summary>
    private static double[] CourseDeA7(int duree, bool r278, bool r279, double u0 = 10.0)
    {
        string racine = Depot.CopieDesDonnees();
        try
        {
            File.WriteAllText(Path.Combine(racine, "donnees", "situations", "essai.json"),
                "{ \"version_format\": 1, \"format\": \"situation-de-test\", \"nom\": \"essai\", \"moteur\": \"agents\", \"description\": \"Situation écrite par un test du lot 54.\", " +
                "\"equipes\": { \"A\": { \"equipe\": \"equipe-a\", \"tactique\": \"base-442-rayon-1\" }, \"B\": { \"equipe\": \"equipe-b\", \"tactique\": \"base-442-rayon-1\" } }, " +
                $"\"terrain\": {{ \"longueur\": 105, \"largeur\": 68 }}, \"duree\": {duree}, \"possession\": \"A\", " +
                "\"ballon\": { \"etat\": \"tenu\", \"porteur\": { \"equipe\": \"A\", \"numero\": 7 }, \"position\": null, \"hauteur\": 0, \"vitesse\": [0, 0, 0], \"remise\": null }, " +
                $"\"joueurs\": [ {{ \"equipe\": \"A\", \"numero\": 7, \"statut\": \"libre\", \"position\": [{F(u0)}, 0], \"poste\": null, \"vitesse\": [0, 0], \"cible\": null, \"allure\": null, \"geste\": null, \"attributs\": {{}} }} ], " +
                "\"deplacements\": [], \"affichage\": { \"pastille\": null, \"hauteur_du_ballon\": true } }");
            var decision = new DecisionDEssai((photo, j) => photo.Pas % 5 == 0 && photo.EstPorteur(j) ? Rester(j, Conduire(1.0, 0.0)) : Rester(j));
            var moteur = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus, decision) { AvecLaCourseAvecLeBallon = r278, AvecLePorteurNeFreinePasPourSonPointVise = r279 };
            var donnees = new DonneesDuJeu(racine);
            EntreeDuMatch entree = CommandeSituation.Entree(donnees, moteur, donnees.LireSituation("essai"), 1);
            Trame[] trames = JournalDuMatch.Jouer(moteur, entree).Select(l => l.Ligne).OfType<Trame>().ToArray();
            return trames.Select(t => t.JoueursA.Single(j => j.Numero == 7).Position.X / 100.0).ToArray();
        }
        finally
        {
            try { Directory.Delete(racine, recursive: true); } catch (IOException) { }
        }
    }

    /// <summary>La vitesse tenue entre deux pas : la distance parcourue divisée par la durée (en m/s).</summary>
    private static double Vitesse(double[] x, int de, int a) => (x[a] - x[de]) / ((a - de) * 0.1);

    /// <summary>Le premier pas où le porteur a parcouru « distance » mètres depuis son départ.</summary>
    private static int PasOuIlAParcouru(double[] x, double distance)
    {
        for (int pas = 1; pas < x.Length; pas++)
            if (x[pas] - x[0] >= distance) return pas;
        return -1;
    }

    [Fact(DisplayName = "R278, le plafond avec le ballon : conduit vers l'avant sans freiner (R279 allumée), A7 tient 5,60 m/s éteinte et 6,58 m/s allumée (0,94 × 7 m/s, attributs à 50) ; sur 20 m, 3,60 s éteinte contre 3,10 s")]
    public void R278LePlafond()
    {
        double[] eteinte = CourseDeA7(70, false, true);
        double[] allumee = CourseDeA7(70, true, true);
        _sortie.WriteLine($"vitesse tenue (pas 40 à 60) : éteinte {Vitesse(eteinte, 40, 60):F2} m/s, allumée {Vitesse(allumee, 40, 60):F2} m/s");
        Assert.InRange(Vitesse(eteinte, 40, 60), 5.55, 5.65);
        Assert.InRange(Vitesse(allumee, 40, 60), 6.50, 6.62);
    }

    [Fact(DisplayName = "R278, l'accélération avec le ballon : de l'arrêt, A7 parcourt 5 m au pas 15 éteinte et au pas 17 allumée (1,49 s contre 1,67 s : 0,76 de l'accélération), puis 20 m plus loin il est plus vite avec 0,94 du plafond")]
    public void R278LAcceleration()
    {
        double[] eteinte = CourseDeA7(70, false, true);
        double[] allumee = CourseDeA7(70, true, true);
        int e5 = PasOuIlAParcouru(eteinte, 5.0), a5 = PasOuIlAParcouru(allumee, 5.0);
        int e20 = PasOuIlAParcouru(eteinte, 20.0), a20 = PasOuIlAParcouru(allumee, 20.0);
        _sortie.WriteLine($"5 m : éteinte pas {e5}, allumée pas {a5} ; 20 m : éteinte pas {e20}, allumée pas {a20}");
        Assert.Equal(15, e5);
        Assert.Equal(17, a5);
        Assert.True(a5 > e5, "avec le ballon, le démarrage est plus lent");
        Assert.True(a20 < e20 + 0, $"sur 20 m le plafond plus haut rattrape le départ : pas {a20} contre {e20}");
    }

    [Fact(DisplayName = "R279, le point visé n'est pas un arrêt : avec le freinage de R8 vers D (5 m devant, redonné toutes les 0,5 s), A7 tient 5,57 m/s sous un plafond de 5,6 m/s ; sans freinage, 5,60 m/s ; avec le plafond de R278 et le freinage, 5,82 m/s seulement (au lieu de 6,58) ; avec R278 et R279, 6,58 m/s")]
    public void R279LePointVise()
    {
        double avecFreinage = Vitesse(CourseDeA7(70, false, false), 40, 60);
        double sansFreinage = Vitesse(CourseDeA7(70, false, true), 40, 60);
        double plafondHautAvecFreinage = Vitesse(CourseDeA7(70, true, false), 40, 60);
        double plafondHautSansFreinage = Vitesse(CourseDeA7(70, true, true), 40, 60);
        _sortie.WriteLine($"éteinte, freinage {avecFreinage:F2} ; R279 seule {sansFreinage:F2} ; R278 seule {plafondHautAvecFreinage:F2} ; les deux {plafondHautSansFreinage:F2}");
        Assert.InRange(avecFreinage, 5.50, 5.65);
        Assert.InRange(sansFreinage, 5.55, 5.65);
        Assert.InRange(plafondHautAvecFreinage, 5.75, 5.90);
        Assert.InRange(plafondHautSansFreinage, 6.50, 6.62);
        Assert.True(plafondHautAvecFreinage < plafondHautSansFreinage - 0.5, "le défaut que R279 règle : avec le freinage vers D, le plafond plus haut de R278 ne sert qu'au tiers");
    }

    [Fact(DisplayName = "Lot 54, la course de la Physique est la course rejouée en Python (course_du_porteur_lot_54.py) : les pas où A7 a parcouru 5, 10 et 20 m (15, 24, 42 éteinte ; 15, 24, 42 avec R279 seule ; 17, 25, 40 avec R278 + R279), éteinte, R279 seule et R278 + R279")]
    public void LaPhysiqueEstLeProgramme()
    {
        // Valeurs lues sur « python3 -I specs/moteur-de-match/calculs/course_du_porteur_lot_54.py decisions » et sur le même calcul, de l'arrêt (le programme pose le point D à 5 m devant à chaque décision).
        double[] eteinte = CourseDeA7(70, false, false);
        double[] r279 = CourseDeA7(70, false, true);
        double[] les2 = CourseDeA7(70, true, true);
        Assert.Equal((15, 24, 42), (PasOuIlAParcouru(eteinte, 5.0), PasOuIlAParcouru(eteinte, 10.0), PasOuIlAParcouru(eteinte, 20.0)));
        Assert.Equal((15, 24, 42), (PasOuIlAParcouru(r279, 5.0), PasOuIlAParcouru(r279, 10.0), PasOuIlAParcouru(r279, 20.0)));
        Assert.Equal((17, 25, 40), (PasOuIlAParcouru(les2, 5.0), PasOuIlAParcouru(les2, 10.0), PasOuIlAParcouru(les2, 20.0)));
    }

    // ------------------------------------------------------------------ la loi de R8, sans le match

    [Fact(DisplayName = "R278, la loi de R8 : « partAcceleration » à 1,0 est l'exemplaire d'avant au dernier chiffre ; à 0,76, l'accélération d'un pas est 0,76 fois plus faible, mais le freinage et le virage d'un pas ne changent pas")]
    public void LaLoiDeR8()
    {
        const double vmax = 7.0, acc = 4.0, freinage = 1.5, arretNet = 1.2, demarrage = 0.25;
        // Départ de l'arrêt vers une cible lointaine : un pas.
        void Pas(double partAcc, double vx0, double vy0, double cx, double cy, out double vx, out double vy)
        {
            double x = 0.0, y = 0.0; vx = vx0; vy = vy0;
            PasDuJoueur.Deplacer(vmax, acc, freinage, arretNet, demarrage, partAcc, true, cx, cy, 1.0, false, 60.0, 40.0, ref x, ref y, ref vx, ref vy);
        }
        // L'ancienne signature (sans la part) et la nouvelle à 1,0 : mêmes quatre nombres au bit près, sur un départ, une course lancée, un freinage et un virage.
        foreach ((double vx0, double vy0, double cx, double cy) in new[] { (0.0, 0.0, 30.0, 0.0), (5.0, 0.0, 30.0, 0.0), (5.0, 0.0, 0.0, 0.0), (5.0, 0.0, 0.0, 30.0) })
        {
            double ax = 0.0, ay = 0.0, avx = vx0, avy = vy0;
            PasDuJoueur.Deplacer(vmax, acc, freinage, arretNet, demarrage, true, cx, cy, 1.0, false, 60.0, 40.0, ref ax, ref ay, ref avx, ref avy);
            Pas(1.0, vx0, vy0, cx, cy, out double nvx, out double nvy);
            Assert.Equal((avx, avy), (nvx, nvy));
        }
        // Départ : 4 m/s² × (1 + 0,25) × 0,1 s = 0,5 m/s ; avec 0,76 : 0,38 m/s.
        Pas(1.0, 0.0, 0.0, 30.0, 0.0, out double v1, out _);
        Pas(0.76, 0.0, 0.0, 30.0, 0.0, out double v76, out _);
        Assert.Equal(0.5, v1, 9);
        Assert.Equal(0.38, v76, 9);
        // Freinage : lancé à 5 m/s, cible derrière : 6 m/s² × 0,1 = 0,6 m/s perdus, quelle que soit la part.
        Pas(1.0, 5.0, 0.0, -30.0, 0.0, out double f1, out _);
        Pas(0.76, 5.0, 0.0, -30.0, 0.0, out double f76, out _);
        Assert.Equal(4.4, f1, 9);
        Assert.Equal(f1, f76, 12);
        // Virage à angle droit : le changement de vitesse du pas est celui du freinage (0,6 m/s), la même chose.
        Pas(1.0, 5.0, 0.0, 0.0, 30.0, out double t1x, out double t1y);
        Pas(0.76, 5.0, 0.0, 0.0, 30.0, out double t76x, out double t76y);
        Assert.Equal((t1x, t1y), (t76x, t76y));
    }

    // ------------------------------------------------------------------ la Décision prévoit comme le moteur

    private static (string, int, double, double, string?)[] Scene(double uB9 = 47.0) =>
        new (string, int, double, double, string?)[]
        {
            ("A", 1, 2.0, -33.0, null), ("A", 2, 2.0, -32.5, null), ("A", 3, 2.0, -32.0, null), ("A", 4, 45.0, 0.0, null), ("A", 5, 2.0, -31.0, null), ("A", 6, 2.0, -30.5, null),
            ("A", 7, 2.0, -30.0, null), ("A", 8, 49.0, -4.0, null), ("A", 9, 58.0, 8.0, null), ("A", 10, 2.0, -28.5, null), ("A", 11, 2.0, -28.0, null),
            ("B", 1, 103.0, 0.0, null), ("B", 2, 100.0, 31.0, null), ("B", 3, 100.0, 30.5, null), ("B", 4, 100.0, 30.0, null), ("B", 5, 100.0, 29.5, null), ("B", 6, 100.0, 29.0, null),
            ("B", 7, 100.0, 28.5, null), ("B", 8, 100.0, 28.0, null), ("B", 9, uB9, 0.0, null), ("B", 10, 100.0, 27.0, null), ("B", 11, 100.0, 26.5, null),
        };

    /// <summary>Les décisions de A4 sur la scène (un adversaire, B9, à 2 m devant lui), bruit des notes à 0,3, graine donnée.</summary>
    private static List<DecisionNotee> DecisionsDeLaScene(bool r278, bool r279, long graine, double uB9 = 47.0, double vitesseA4 = 0.0)
    {
        string racine = Depot.CopieDesDonnees();
        try
        {
            string chemin = Path.Combine(racine, "donnees", "situations", "s125.json");
            JsonObject o = JsonNode.Parse(File.ReadAllText(chemin))!.AsObject();
            var joueurs = new JsonArray();
            foreach ((string equipe, int numero, double u, double v, string? _) in Scene(uB9))
            {
                string statut = equipe == "A" && numero is 4 or 8 or 9 ? "libre" : "fige";
                joueurs.Add(JsonNode.Parse($"{{\"equipe\":\"{equipe}\",\"numero\":{numero},\"statut\":\"{statut}\",\"position\":[{F(u)},{F(v)}],\"poste\":null,\"vitesse\":[0,0],\"cible\":null,\"allure\":null,\"geste\":null,\"attributs\":{{}}}}"));
            }
            o["joueurs"] = joueurs;
            o["deplacements"] = new JsonArray();
            o["duree"] = 20;
            o["possession"] = "A";
            o["ballon"] = JsonNode.Parse("{\"etat\":\"tenu\",\"porteur\":{\"equipe\":\"A\",\"numero\":4},\"position\":null,\"hauteur\":0,\"vitesse\":[0,0,0],\"remise\":null}");
            o["reglages"] = new JsonObject { ["decision.bruit"] = 0.3 };
            File.WriteAllText(chemin, o.ToJsonString());
            var donnees = new DonneesDuJeu(racine);
            var decisions = new List<DecisionNotee>();
            var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus) { NotesDuPorteur = decisions.Add };
            Interrupteurs.Appliquer(m, LotsDeLEnsemble());
            m.AvecLaCourseAvecLeBallon = r278;
            m.AvecLePorteurNeFreinePasPourSonPointVise = r279;
            EntreeDuMatch entree = CommandeSituation.Entree(donnees, m, donnees.LireSituation("s125"), graine);
            JournalDuMatch.Jouer(m, entree).Select(l => l.Ligne).ToList();
            return decisions;
        }
        finally
        {
            try { Directory.Delete(racine, recursive: true); } catch (IOException) { }
        }
    }

    private static double SommeDesNotes(List<DecisionNotee> decisions) =>
        decisions.Where(d => d.Equipe == "A" && d.Numero == 4 && d.Pas == 2).SelectMany(d => d.Options).Where(o => o.Option.StartsWith("conduite", StringComparison.Ordinal)).Sum(o => o.Note + o.Reussite);

    [Fact(DisplayName = "Lot 54, la Décision lit la course du porteur : à la première décision de A4 (un adversaire à 2 m), les notes et réussites des conduites changent avec R278 (la durée d'une conduite suit son plafond), les passes gardent leurs notes ; (R279 et R278 prévues comme le moteur, au bit près : TestsDuDuelPrevuCommeLeMoteur.DP5_AvecLeLot54)")]
    public void LaDecisionPrevoitCommeLeMoteur()
    {
        var eteint = DecisionsDeLaScene(false, false, 5);
        var r278 = DecisionsDeLaScene(true, false, 5);
        double e = SommeDesNotes(eteint), a = SommeDesNotes(r278);
        _sortie.WriteLine($"somme des notes et réussites des conduites : éteint {e:F6}, R278 {a:F6}");
        Assert.True(e > 0.0);
        Assert.NotEqual(e, a);
        var passesEteint = eteint.Single(d => d.Equipe == "A" && d.Numero == 4 && d.Pas == 2).Options.Where(o => o.Option.StartsWith("passe", StringComparison.Ordinal)).Select(o => (o.Option, o.Cible, o.Reussite)).ToArray();
        var passes278 = r278.Single(d => d.Equipe == "A" && d.Numero == 4 && d.Pas == 2).Options.Where(o => o.Option.StartsWith("passe", StringComparison.Ordinal)).Select(o => (o.Option, o.Cible, o.Reussite)).ToArray();
        Assert.Equal(passesEteint, passes278);
    }

    // ------------------------------------------------------------------ l'interrupteur, les clés, le plan, les valeurs

    [Fact(DisplayName = "Lot 54, interrupteurs, match : la graine 42 éteinte garde l'empreinte d'avant le lot (6adb.4c65.52ef), la 18 aussi (6902.564c.223a) ; avec F (46 lots) la graine 1 garde ebe4.e6ed.25ba ; F + R278 + R279 la change (1964.089c.f195)")]
    public void InterrupteurMatchs()
    {
        string Match(long graine, bool r278, bool r279, string[]? lots = null)
        {
            PreparationDuMatch preparation = PreparationDuMatch.Preparer(Depot.Racine, null, null);
            var moteur = (MoteurAgents)preparation.Moteur;
            if (lots != null) Interrupteurs.Appliquer(moteur, lots);
            moteur.AvecLaCourseAvecLeBallon = r278;
            moteur.AvecLePorteurNeFreinePasPourSonPointVise = r279;
            return ((Fin)JournalDuMatch.Jouer(moteur, preparation.Entree(graine, true)).Select(l => l.Ligne).Last()).Empreinte;
        }
        Assert.Equal("6adb.4c65.52ef", Match(42, false, false));
        Assert.Equal("6902.564c.223a", Match(18, false, false));
        Assert.Equal("ebe4.e6ed.25ba", Match(1, false, false, LotsDeLEnsemble()));
        Assert.Equal("1964.089c.f195", Match(1, true, true, LotsDeLEnsemble()));
    }

    [Fact(DisplayName = "Lot 54, les clés « r278-la-course-avec-le-ballon » et « r279-le-porteur-ne-freine-pas-pour-son-point-vise » allument chacune son interrupteur seul ; le plan « lot-54 » existe ; les deux valeurs sont lues dans le fichier (0,94 et 0,76)")]
    public void Cles_Plan_Reglages()
    {
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Assert.False(m.AvecLaCourseAvecLeBallon);
        Assert.False(m.AvecLePorteurNeFreinePasPourSonPointVise);
        Interrupteurs.Appliquer(m, new[] { "r278-la-course-avec-le-ballon" });
        Assert.True(m.AvecLaCourseAvecLeBallon);
        Assert.False(m.AvecLePorteurNeFreinePasPourSonPointVise);
        var n = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Interrupteurs.Appliquer(n, new[] { "r279-le-porteur-ne-freine-pas-pour-son-point-vise" });
        Assert.False(n.AvecLaCourseAvecLeBallon);
        Assert.True(n.AvecLePorteurNeFreinePasPourSonPointVise);
        Assert.False(n.AvecLAttenteNeDureQuUnTemps);
        Assert.Contains("lot-54", Plans.Noms);
        Assert.Equal(new InterrupteursDuLot54(false, false), InterrupteursDuLot54.Eteints);
        Assert.Equal(new[] { "course_ballon.part_vitesse", "course_ballon.part_acceleration" }, InterrupteursDuLot54.ReglagesLus);
        Assert.All(InterrupteursDuLot54.ReglagesLus, nom => Assert.Contains(nom, NomsDesReglages.Tous));
        ReglagesLus lus = new DonneesDuJeu(Depot.Racine).LireReglages("agents", NomsDesReglages.Tous);
        Assert.Equal(0.94, lus.Valeurs.Single(v => v.Nom == "course_ballon.part_vitesse").Valeur, 9);
        Assert.Equal(0.76, lus.Valeurs.Single(v => v.Nom == "course_ballon.part_acceleration").Valeur, 9);
    }

    [Theory(DisplayName = "Lot 54, les valeurs refusées : « course_ballon.part_vitesse » à 0 ou à 1,2, « course_ballon.part_acceleration » à 0 ou à 1,5 arrêtent le match avant de jouer, en français, en nommant la clé et le fichier")]
    [InlineData("course_ballon.part_vitesse", 0.0)]
    [InlineData("course_ballon.part_vitesse", 1.2)]
    [InlineData("course_ballon.part_acceleration", 0.0)]
    [InlineData("course_ballon.part_acceleration", 1.5)]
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
