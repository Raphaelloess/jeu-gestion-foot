using System.Globalization;
using System.Text.Json.Nodes;
using Jeu.Commande;
using Jeu.Commande.Balayage;
using Jeu.Commande.Commandes;
using Jeu.Donnees;
using Jeu.Match.Agents;
using Jeu.Match.Agents.Decision;
using Jeu.Match.Agents.Etat;
using Jeu.Match.Contrat;
using Jeu.Noyau;
using Xunit;
using Xunit.Abstractions;

namespace Jeu.Tests.Agents;

/// <summary>
/// Lot 59 « le porteur ne joue pas la passe qui ne vaut que par un bonus, et conduit en contre-attaque » (R288 et R289 : Decision/LeLot59.cs).
/// Les scènes sont jouées par le moteur d'agents sur s125 (ses règles de F), les notes lues par l'observateur du porteur, sans bruit ou avec un bruit connu.
/// </summary>
public class TestsDuLot59
{
    private readonly ITestOutputHelper _sortie;

    public TestsDuLot59(ITestOutputHelper sortie) => _sortie = sortie;

    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    private static string[] LotsDeLEnsemble() =>
        File.ReadAllText(Path.Combine(Depot.Racine, "..", "qualite", "balayage", "2026-12-23", "candidate-ensemble-2.txt")).Trim().Split(',');

    private static string F(double x) => x.ToString(Invariant);

    /// <summary>Un joueur de la scène, dans le repère de A (son but en u = 0, il attaque vers u croissant) : (équipe, numéro, u, v, vitesse u, vitesse v, statut, cible).</summary>
    private sealed record J(string Equipe, int Numero, double U, double V, double Vu = 0.0, double Vv = 0.0, string Statut = "fige", (double U, double V)? Cible = null, double Allure = 1.0);

    private sealed record Partie(List<LigneDuJournal> Lignes, List<DecisionNotee> Decisions)
    {
        public string Empreinte => ((Fin)Lignes[^1]).Empreinte;
    }

    private static Partie Jouer(J[] scene, string ballon, string possession, int duree, bool r288, bool r289, long graine = 1, string[]? lotsEnPlus = null, params (string Nom, double Valeur)[] reglages) =>
        Jouer(scene, ballon, possession, duree, r288, r289, graine, lotsEnPlus, null, reglages);

    private static Partie Jouer(J[] scene, string ballon, string possession, int duree, bool r288, bool r289, long graine, string[]? lotsEnPlus, SortedDictionary<long, PhotoDeLInstant>? photos, params (string Nom, double Valeur)[] reglages)
    {
        string racine = Depot.CopieDesDonnees();
        try
        {
            string chemin = Path.Combine(racine, "donnees", "situations", "s125.json");
            JsonObject o = JsonNode.Parse(File.ReadAllText(chemin))!.AsObject();
            var joueurs = new JsonArray();
            var tous = new List<J>(scene);
            for (int n = 1; n <= 11; n++)
            {
                if (!tous.Any(j => j.Equipe == "A" && j.Numero == n)) tous.Add(new J("A", n, 2.0, -33.0 + n * 0.5));
                if (!tous.Any(j => j.Equipe == "B" && j.Numero == n)) tous.Add(new J("B", n, n == 1 ? 103.0 : 4.0, n == 1 ? 0.0 : 33.0 - n * 0.5));
            }
            foreach (J j in tous)
            {
                string cible = j.Cible is { } c ? $"[{F(c.U)},{F(c.V)}]" : "null";
                string allure = j.Cible != null ? F(j.Allure) : "null";
                joueurs.Add(JsonNode.Parse($"{{\"equipe\":\"{j.Equipe}\",\"numero\":{j.Numero},\"statut\":\"{j.Statut}\",\"position\":[{F(j.U)},{F(j.V)}],\"poste\":null,\"vitesse\":[{F(j.Vu)},{F(j.Vv)}],\"cible\":{cible},\"allure\":{allure},\"geste\":null,\"attributs\":{{}}}}"));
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
            var m = photos == null ? new MoteurAgents(Moteurs.ReglagesTactiquesNonLus) { NotesDuPorteur = decisions.Add } : new MoteurAgents(Moteurs.ReglagesTactiquesNonLus, null, p => { photos[p.Pas] = p; return null!; }) { NotesDuPorteur = decisions.Add };
            Interrupteurs.Appliquer(m, lotsEnPlus == null ? LotsDeLEnsemble() : LotsDeLEnsemble().Concat(lotsEnPlus).ToArray());
            m.AvecLeBonusNeFaitPasGagnerLePari = r288;
            m.AvecLaContreAttaqueSeConduit = r289;
            EntreeDuMatch entree = CommandeSituation.Entree(donnees, m, donnees.LireSituation("s125"), graine);
            return new Partie(JournalDuMatch.Jouer(m, entree).Select(l => l.Ligne).ToList(), decisions);
        }
        finally
        {
            try { Directory.Delete(racine, recursive: true); } catch (IOException) { }
        }
    }

    private static string BallonTenuPar(string equipe, int numero) =>
        $"{{\"etat\":\"tenu\",\"porteur\":{{\"equipe\":\"{equipe}\",\"numero\":{numero}}},\"position\":null,\"hauteur\":0,\"vitesse\":[0,0,0],\"remise\":null}}";

    /// <summary>L'action 1 de la graine 1 de G (pas 25582) : positions et vitesses du pas 25581, B (porteur B7) devenue A, A devenue B ; u = x + 52,5, v = −y.</summary>
    private static J[] Action1(bool defenseurLance = true) => new[]
    {
        new J("A", 1, 6.67, 1.33), new J("A", 2, 31.31, 27.69), new J("A", 3, 29.63, 12.42), new J("A", 4, 41.83, 7.95, 0.4, -0.5, "libre"),
        new J("A", 5, 32.52, -18.42), new J("A", 6, 46.84, 27.51), new J("A", 7, 41.83, 7.95), new J("A", 8, 40.71, -4.38), new J("A", 9, 43.32, -15.5), new J("A", 10, 48.14, 13.65), new J("A", 11, 59.57, -4.31),
        new J("B", 1, 92.0, 1.67), new J("B", 2, 55.3, -17.46), new J("B", 3, 66.1, -2.59), new J("B", 4, 64.03, 8.41),
        new J("B", 5, 48.95, 22.96, defenseurLance ? -1.4 : 0.0, defenseurLance ? -6.1 : 0.0, defenseurLance ? "libre" : "fige", defenseurLance ? (48.95 - 1.4 * 3, 22.96 - 6.1 * 3) : null),
        new J("B", 6, 41.31, -17.68), new J("B", 7, 39.65, 8.56, 2.6, -0.1), new J("B", 8, 39.85, 9.36), new J("B", 9, 40.19, 26.66), new J("B", 10, 34.45, -3.88), new J("B", 11, 36.18, 10.67),
    };

    private static J[] SceneCourse(double vitesse) => new[]
    {
        new J("A", 4, 45.0, 9.0, 0.0, 0.0, "libre"), new J("A", 6, 49.0, 22.0), new J("A", 8, 38.0, -8.0),
        new J("B", 1, 103.0, 0.0), new J("B", 7, 43.0, 7.0), new J("B", 9, 43.5, 10.5),
        new J("B", 5, 50.37, 14.06, -vitesse, 0.0, vitesse > 0 ? "libre" : "fige", vitesse > 0 ? (43.2, 14.06) : null, 1.0),
    };

    private static string BallonLibreA(double u, double v) =>
        $"{{\"etat\":\"libre\",\"porteur\":null,\"position\":[{F(u)},{F(v)}],\"hauteur\":0,\"vitesse\":[0,0,0],\"remise\":null}}";

    private static J[] SceneContre(double v7 = 7.0) => new[]
    {
        new J("A", 4, 45.0, 9.0, 0.0, 0.0, "libre"), new J("A", 6, 49.0, 22.0), new J("A", 8, 38.0, -8.0),
        new J("B", 1, 103.0, 0.0), new J("B", 7, 43.0, v7), new J("B", 9, 43.5, 10.5), new J("B", 10, 60.0, -20.0),
    };

    private static DecisionNotee? Decision(Partie p, string equipe, int numero, long pas) =>
        p.Decisions.FirstOrDefault(d => d.Equipe == equipe && d.Numero == numero && d.Pas == pas);

    private static string Choix(DecisionNotee? d) => d == null ? "aucune décision" : $"{d.Choix}{(d.CibleDuChoix is int c ? " " + c : "")}";

    private static string NotesEn(DecisionNotee d) => string.Join(" ; ", d.Options.Select(o => $"{o.Option} {o.Cible} {F(Math.Round(o.Note, 9))}"));

    // ------------------------------------------------------------------ R289, le porteur de la contre-attaque conduit

    private static Partie Contre(bool r289, long graine = 1, params (string Nom, double Valeur)[] reglages) =>
        Jouer(SceneContre(), BallonLibreA(45.6, 9.0), "B", 20, false, r289, graine, null, new[] { ("decision.bruit", 0.03) }.Concat(reglages).ToArray());

    [Fact(DisplayName = "R289, le porteur qui vient de prendre le ballon, avec un adversaire derrière lui et un seul devant, conduit au lieu de passer : graine 1, pas 8, A4 (pression 0,55) allait passer au sol (l'écart de bruit le met devant la conduite) ; allumée, il garde la conduite à droite, la règle est « r289 », et les notes de toutes les options sont celles d'éteinte")]
    public void R289_ConduitAuLieuDePasser()
    {
        Partie eteinte = Contre(false), allumee = Contre(true);
        DecisionNotee e = Decision(eteinte, "A", 4, 8)!, a = Decision(allumee, "A", 4, 8)!;
        _sortie.WriteLine($"éteinte {Choix(e)} ; allumée {Choix(a)} {a.RegleDuLot59}");
        Assert.Equal("passe_sol 6", Choix(e));
        Assert.Equal("conduite_droite", a.Choix);
        Assert.Null(a.CibleDuChoix);
        Assert.Equal("r289", a.RegleDuLot59);
        Assert.Null(e.RegleDuLot59);
        Assert.Equal(NotesEn(e), NotesEn(a));
        OptionNotee conduite = a.Options.Single(o => o.Option == "conduite_droite");
        Assert.True(conduite.Reussite >= 0.7, $"la conduite choisie doit être sûre : {conduite.Reussite}");
        Assert.True(conduite.Fermeture <= 0.5, $"et ouverte : {conduite.Fermeture}");
    }

    [Fact(DisplayName = "R289, ce qui l'arrête : « transition.duree » à 0 ou à 1 pas (le ballon est pris depuis plus longtemps), « transition.adversaires_max » à 0 (un adversaire de champ est devant le ballon), « transition.fermeture_max » à 0 (la conduite a un adversaire à 2 m) : A4 garde la passe d'éteinte, sans règle")]
    public void R289_CeQuiLArrete()
    {
        foreach ((string nom, double valeur) in new[] { ("transition.duree", 0.0), ("transition.duree", 1.0), ("transition.adversaires_max", 0.0), ("transition.fermeture_max", 0.0) })
        {
            DecisionNotee a = Decision(Contre(true, 1, (nom, valeur)), "A", 4, 8)!;
            Assert.True(a.RegleDuLot59 == null && a.Choix == "passe_sol", $"{nom} à {valeur} : {Choix(a)} {a.RegleDuLot59}");
        }
        DecisionNotee seule = Decision(Contre(true, 1, ("transition.adversaires_max", 1.0)), "A", 4, 8)!;
        Assert.Equal("r289", seule.RegleDuLot59);
    }

    [Fact(DisplayName = "R289, seulement en contre-attaque : le ballon pris il y a plus de « transition.duree » pas (ici 3 pas) ne déclenche rien, A4 passe comme éteinte ; la règle ne choisit pas un tir et ne remplace pas une conduite par une autre (graine 1, pas 3 : A4 conduit déjà à droite, rien)")]
    public void R289_SeulementEnContreAttaque()
    {
        DecisionNotee vieux = Decision(Contre(true, 1, ("transition.duree", 3.0)), "A", 4, 8)!;
        Assert.Null(vieux.RegleDuLot59);
        Assert.Equal("passe_sol", vieux.Choix);
        DecisionNotee conduit = Decision(Contre(true), "A", 4, 3)!;
        Assert.Null(conduit.RegleDuLot59);
        Assert.Equal("conduite_droite", conduit.Choix);
    }

    [Fact(DisplayName = "R289, R288 éteinte : R289 allumée seule ne touche pas la passe d'un porteur qui n'est pas en contre-attaque (A4 tient le ballon depuis le début du match, possession « A ») : même choix qu'éteinte")]
    public void R289_PasSansPriseDuBallon()
    {
        Partie e = Jouer(SceneContre(), BallonTenuPar("A", 4), "A", 20, false, false, 1, null, ("decision.bruit", 0.03));
        Partie a = Jouer(SceneContre(), BallonTenuPar("A", 4), "A", 20, false, true, 1, null, ("decision.bruit", 0.03), ("transition.duree", 0.0));
        Assert.Equal(e.Empreinte, a.Empreinte);
        Assert.All(a.Decisions, d => Assert.Null(d.RegleDuLot59));
    }

    [Fact(DisplayName = "R289, la durée : le ballon est pris au pas 2 (A4 le contrôle), la décision du pas 8 a 6 pas de contre-attaque : « transition.duree » à 5, rien ; à 6, la règle joue")]
    public void R289_LaDuree()
    {
        Assert.Null(Decision(Contre(true, 1, ("transition.duree", 5.0)), "A", 4, 8)!.RegleDuLot59);
        Assert.Equal("r289", Decision(Contre(true, 1, ("transition.duree", 6.0)), "A", 4, 8)!.RegleDuLot59);
    }

    [Fact(DisplayName = "R289, l'avantage de la passe sur la conduite doit tenir dans le bruit : « ailes.preference » à 2 (la passe a 0,00125 d'avance sur la conduite sans bruit) ; sans bruit, A4 garde sa passe au pas 8 ; avec un bruit de 0,03, la règle le fait conduire")]
    public void R289_LAvantageTientDansLeBruit()
    {
        Partie Jeu(bool r289, double bruit) => Jouer(SceneContre(), BallonLibreA(45.6, 9.0), "B", 20, false, r289, 1, null, ("decision.bruit", bruit), ("decision.bruit_pression", 0.0), ("ailes.preference", 2.0));
        DecisionNotee sansBruit = Decision(Jeu(true, 0.0), "A", 4, 8)!;
        Assert.Equal("passe_sol 6", Choix(sansBruit));
        Assert.Null(sansBruit.RegleDuLot59);
        DecisionNotee avecBruit = Decision(Jeu(true, 0.03), "A", 4, 8)!;
        Assert.Equal("r289", avecBruit.RegleDuLot59);
        Assert.Equal("conduite_droite", avecBruit.Choix);
    }

    // ------------------------------------------------------------------ R288, le bonus ne fait pas gagner le pari

    /// <summary>La scène de la course : A4 porte en (45 ; 9), A6 (49 ; 22) à qui il peut passer le long de l'aile, B5 court vers la ligne de passe à « vitesse » m/s ; « ailes.preference » 2 (le bonus de R222 qui met la passe devant la temporisation), pas de bruit.</summary>
    private static Partie Course(double vitesse, bool r288, params (string Nom, double Valeur)[] reglages) =>
        Jouer(SceneCourse(vitesse), BallonTenuPar("A", 4), "A", 30, r288, false, 1, null, new[] { ("decision.bruit", 0.0), ("decision.bruit_pression", 0.0), ("ailes.preference", 2.0) }.Concat(reglages).ToArray());

    private static DecisionNotee PremiereDeA4(Partie p) => p.Decisions.First(d => d.Equipe == "A" && d.Numero == 4);

    [Fact(DisplayName = "R288, la passe qui ne passe devant la temporisation que par le bonus d'aile, et dont la ligne est coupée par la course du défenseur (B5 à 7 m/s) : éteinte, A4 passe au sol à A6 ; allumée, il temporise, la règle est « r288 », les notes sont celles d'éteinte")]
    public void R288_LeBonusNeFaitPasGagnerUneLigneCoupee()
    {
        Partie eteinte = Course(7.0, false), allumee = Course(7.0, true);
        DecisionNotee e = PremiereDeA4(eteinte), a = PremiereDeA4(allumee);
        _sortie.WriteLine($"éteinte {Choix(e)} ; allumée {Choix(a)} {a.RegleDuLot59}");
        OptionNotee passe = e.Options.Single(o => o.Option == "passe_sol" && o.Cible == 6);
        Assert.True(passe.Valeur?.PreferenceDAile > 0.0, "le bonus d'aile doit être là");
        Assert.True(passe.Reussite >= 0.7, $"sans l'élan, la passe passe le pari (p = {passe.Reussite})");
        Assert.Equal("passe_sol 6", Choix(e));
        Assert.Equal(OptionTemporisation, a.Choix);
        Assert.Equal("r288", a.RegleDuLot59);
        Assert.Equal(NotesEn(e), NotesEn(a));
    }

    private const string OptionTemporisation = "temporisation";

    [Fact(DisplayName = "R288, ce qui l'arrête : B5 arrêté (aucune course ne ferme la ligne, la chance 0,716 passe le pari de 0,7), ou « ailes.preference » à 0 (pas de bonus à retirer), ou « passe_sure.pari » à 0,01 (aucune passe n'est un pari, et rien ne ferme la ligne) : A4 passe comme éteinte, sans règle")]
    public void R288_CeQuiLArrete()
    {
        Assert.Equal("passe_sol 6", Choix(PremiereDeA4(Course(0.0, true))));
        Assert.Null(PremiereDeA4(Course(0.0, true)).RegleDuLot59);
        DecisionNotee sansBonus = PremiereDeA4(Course(7.0, true, ("ailes.preference", 0.0)));
        Assert.Null(sansBonus.RegleDuLot59);
        DecisionNotee sansRisque = PremiereDeA4(Course(0.0, true, ("passe_sure.pari", 0.01)));
        Assert.Null(sansRisque.RegleDuLot59);
        Assert.Equal("passe_sol 6", Choix(sansRisque));
    }

    [Fact(DisplayName = "R288, la chance sous le pari suffit sans course : B5 arrêté, « passe_sure.pari » à 0,8 (la chance de 0,716 est dessous) : éteinte A4 passe, allumée il temporise (règle « r288 »)")]
    public void R288_ChanceSousLePari()
    {
        DecisionNotee e = PremiereDeA4(Course(0.0, false, ("passe_sure.pari", 0.8)));
        DecisionNotee a = PremiereDeA4(Course(0.0, true, ("passe_sure.pari", 0.8)));
        Assert.Equal("passe_sol 6", Choix(e));
        Assert.Equal(OptionTemporisation, a.Choix);
        Assert.Equal("r288", a.RegleDuLot59);
    }

    [Fact(DisplayName = "Lot 59, chaque règle n'agit que sur son point : R288 allumée seule ne fait pas conduire A4 en contre-attaque (graine 1, pas 8 : passe d'éteinte) ; R289 allumée seule ne retire pas le bonus d'aile de la passe de la course (A4 passe à A6 comme éteinte)")]
    public void ChaqueRegleSeulementSonPoint()
    {
        Partie r288 = Jouer(SceneContre(), BallonLibreA(45.6, 9.0), "B", 20, true, false, 1, null, ("decision.bruit", 0.03));
        Assert.Equal("passe_sol", Decision(r288, "A", 4, 8)!.Choix);
        Partie r289 = Jouer(SceneCourse(7.0), BallonTenuPar("A", 4), "A", 12, false, true, 1, null, ("decision.bruit", 0.0), ("decision.bruit_pression", 0.0), ("ailes.preference", 2.0));
        Assert.Equal("passe_sol 6", Choix(PremiereDeA4(r289)));
    }

    // ------------------------------------------------------------------ les interrupteurs, les clés, le plan, les valeurs

    [Fact(DisplayName = "Lot 59, interrupteurs, matchs : la graine 42 éteinte garde l'empreinte d'avant le lot (6adb.4c65.52ef), la 18 aussi (6902.564c.223a) ; avec F la graine 1 garde ebe4.e6ed.25ba ; avec G elle garde 0d1f.71c5.7d19 ; G + R288 + R289 la change (71c6.e8fc.41cc)")]
    public void InterrupteurMatchs()
    {
        string Match(long graine, bool r288, bool r289, string[]? lots = null)
        {
            PreparationDuMatch preparation = PreparationDuMatch.Preparer(Depot.Racine, null, null);
            var moteur = (MoteurAgents)preparation.Moteur;
            if (lots != null) Interrupteurs.Appliquer(moteur, lots);
            moteur.AvecLeBonusNeFaitPasGagnerLePari = r288;
            moteur.AvecLaContreAttaqueSeConduit = r289;
            return ((Fin)JournalDuMatch.Jouer(moteur, preparation.Entree(graine, true)).Select(l => l.Ligne).Last()).Empreinte;
        }
        string[] f = LotsDeLEnsemble();
        string[] g = f.Concat(new[] { "r276-l-attente-ne-dure-pas", "r277-le-porteur-lance-garde-son-cap", "r282-le-receveur-lance-garde-sa-vitesse", "r283-la-reprise-part-deja-vers-l-avant" }).ToArray();
        Assert.Equal("6adb.4c65.52ef", Match(42, false, false));
        Assert.Equal("6902.564c.223a", Match(18, false, false));
        Assert.Equal("ebe4.e6ed.25ba", Match(1, false, false, f));
        Assert.Equal("0d1f.71c5.7d19", Match(1, false, false, g));
        Assert.Equal("71c6.e8fc.41cc", Match(1, true, true, g));
    }

    private static double Reglage(string nom)
    {
        ReglagesLus lus = new DonneesDuJeu(Depot.Racine).LireReglages("agents", NomsDesReglages.Tous);
        return lus.Valeurs.Single(v => v.Nom == nom).Valeur;
    }

    [Fact(DisplayName = "Lot 59, les clés « r288-le-bonus-ne-fait-pas-gagner-le-pari » et « r289-la-contre-attaque-se-conduit » allument chacune son interrupteur seul ; le plan « lot-59 » existe (4 configurations) ; les trois valeurs sont lues dans le fichier (80 pas ; 5 adversaires ; 0,5)")]
    public void Cles_Plan_Reglages()
    {
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Assert.False(m.AvecLeBonusNeFaitPasGagnerLePari);
        Assert.False(m.AvecLaContreAttaqueSeConduit);
        Interrupteurs.Appliquer(m, new[] { "r288-le-bonus-ne-fait-pas-gagner-le-pari" });
        Assert.True(m.AvecLeBonusNeFaitPasGagnerLePari);
        Assert.False(m.AvecLaContreAttaqueSeConduit);
        var n = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Interrupteurs.Appliquer(n, new[] { "r289-la-contre-attaque-se-conduit" });
        Assert.False(n.AvecLeBonusNeFaitPasGagnerLePari);
        Assert.True(n.AvecLaContreAttaqueSeConduit);
        Assert.Contains("lot-59", Plans.Noms);
        Assert.Equal(4, Plans.Construire("lot-59", Arguments.Lire("balayage", Array.Empty<string>(), new[] { "--lots" }, Array.Empty<string>()), PreparationDuMatch.Preparer(Depot.Racine, "agents", "base")).Count);
        Assert.Equal(new InterrupteursDuLot59(false, false), InterrupteursDuLot59.Eteints);
        Assert.Equal(new[] { "transition.duree", "transition.adversaires_max", "transition.fermeture_max" }, InterrupteursDuLot59.ReglagesLusParLaDecision);
        Assert.All(InterrupteursDuLot59.ReglagesLusParLaDecision, nom => Assert.Contains(nom, NomsDesReglages.Tous));
        Assert.Equal(80.0, Reglage("transition.duree"), 9);
        Assert.Equal(5.0, Reglage("transition.adversaires_max"), 9);
        Assert.Equal(0.5, Reglage("transition.fermeture_max"), 9);
    }

    [Theory(DisplayName = "Lot 59, les valeurs refusées : « transition.duree » à −1, « transition.adversaires_max » à −1, « transition.fermeture_max » à −0,1 ou à 1,1 arrêtent le match avant de jouer, en français, en nommant la clé et le fichier")]
    [InlineData("transition.duree", -1.0)]
    [InlineData("transition.adversaires_max", -1.0)]
    [InlineData("transition.fermeture_max", -0.1)]
    [InlineData("transition.fermeture_max", 1.1)]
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
