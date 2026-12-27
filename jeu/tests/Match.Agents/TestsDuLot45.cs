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

namespace Jeu.Tests.Agents;

/// <summary>
/// Lot 45 « le dégagement en dernier recours, le dégagement vers la touche, le deuxième défenseur qui tacle » (R261, R262 et R263 : Decision/LeLot45.cs). Pas de fichier de situation : les scènes sont montées
/// sur « s125 » dans une copie des données, effacée aussitôt, avec la configuration d'ensemble (qualite/balayage/2026-12-23/candidate-ensemble.txt) allumée. Les positions sont données dans le repère de A
/// (son but en u = 0, il attaque vers u croissant ; sur le terrain x = u − 52,5 et y = −v).
/// </summary>
public class TestsDuLot45
{
    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    private static string[] LotsDeLEnsemble() =>
        File.ReadAllText(Path.Combine(Depot.Racine, "..", "qualite", "balayage", "2026-12-23", "candidate-ensemble.txt")).Trim().Split(',');

    private static string F(double x) => x.ToString(Invariant);

    private sealed record Partie(List<LigneDuJournal> Lignes, List<DecisionNotee> Decisions)
    {
        public Trame[] Trames => Lignes.OfType<Trame>().ToArray();
        public Evenement[] Evenements => Lignes.OfType<Evenement>().ToArray();
        public string Empreinte => ((Fin)Lignes[^1]).Empreinte;
    }

    /// <summary>Un joueur de la scène : (équipe, numéro, u, v, libre, attribut « tacle » ou −1 pour celui du fichier). Les joueurs non cités sont rangés loin, figés.</summary>
    private static (string, int, double, double, bool, int)[] Scene(params (string, int, double, double, bool, int)[] cites)
    {
        var scene = new List<(string, int, double, double, bool, int)>(cites);
        for (int n = 1; n <= 11; n++)
        {
            if (!scene.Any(j => j.Item1 == "A" && j.Item2 == n)) scene.Add(("A", n, 2.0, -33.0 + n * 0.5, false, -1));
            if (!scene.Any(j => j.Item1 == "B" && j.Item2 == n)) scene.Add(("B", n, n == 1 ? 103.0 : 100.0, n == 1 ? 0.0 : 33.0 - n * 0.5, false, -1));
        }
        return scene.ToArray();
    }

    private static Partie Jouer((string, int, double, double, bool, int)[] scene, string possession, string ballon, int duree, bool r261, bool r262, bool r263, long graine = 1, params (string Nom, double Valeur)[] reglages)
    {
        string racine = Depot.CopieDesDonnees();
        try
        {
            string chemin = Path.Combine(racine, "donnees", "situations", "s125.json");
            JsonObject o = JsonNode.Parse(File.ReadAllText(chemin))!.AsObject();
            var joueurs = new JsonArray();
            foreach ((string equipe, int numero, double u, double v, bool libre, int tacle) in scene)
                joueurs.Add(JsonNode.Parse($"{{\"equipe\":\"{equipe}\",\"numero\":{numero},\"statut\":\"{(libre ? "libre" : "fige")}\",\"position\":[{F(u)},{F(v)}],\"poste\":null,\"vitesse\":[0,0],\"cible\":null,\"allure\":null,\"geste\":null,\"attributs\":{{{(tacle >= 0 ? $"\"tacle\":{tacle}" : "")}}}}}"));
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
            m.AvecDegagementEnDernierRecours = r261;
            m.AvecDegagementVersLaTouche = r262;
            m.AvecDeuxiemeDefenseurTacle = r263;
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

    private const string BallonTenuParA7 = "{\"etat\":\"tenu\",\"porteur\":{\"equipe\":\"A\",\"numero\":7},\"position\":null,\"hauteur\":0,\"vitesse\":[0,0,0],\"remise\":null}";

    private static DecisionNotee PremiereDeA7(Partie p) => p.Decisions.Where(d => d.Equipe == "A" && d.Numero == 7).OrderBy(d => d.Pas).First();


    // ------------------------------------------------------------------ R261 : le dégagement en dernier recours

    /// <summary>
    /// La scène de R261 : A7 tient le ballon en (14 ; 0), dans sa moitié, pressé par B9 à 1 m devant lui (pression 0,74, phase de relance) ; A3 en (22 ; 9) et A4 en (22 ; −9) sont libres (l'adversaire le plus proche à
    /// 11,4 m) et leur passe est estimée à 0,73, au-dessus de « passe_sure.pari ». « degagement.note » vaut 0,5 dans la scène (les conduites, notées 0,0075, battent sinon le dégagement, 0,0052) : le dégagement est
    /// l'option que R49 retient.
    /// </summary>
    private static (string, int, double, double, bool, int)[] SceneDuDegagement(params (string, int, double, double, bool, int)[] plus) =>
        Scene(new[] { ("A", 7, 14.0, 0.0, true, -1), ("B", 9, 15.0, 0.0, true, -1), ("A", 3, 22.0, 9.0, true, -1), ("A", 4, 22.0, -9.0, true, -1) }.Concat(plus).ToArray());

    private static readonly (string, double) DegagementNote = ("degagement.note", 0.5);

    [Fact(DisplayName = "R261, le dégagement en dernier recours : A7, pressé par B9, a A3 et A4 libres et sûrs (réussite estimée 0,73 chacun, adversaire à 11,4 m) ; éteinte, R49 retient le dégagement ; allumée, il joue la passe au sol la mieux notée vers A3 (note −0,2062 contre −0,2093 vers A4), et les notes des options sont les mêmes")]
    public void LeDegagementEnDernierRecours()
    {
        DecisionNotee eteinte = PremiereDeA7(Jouer(SceneDuDegagement(), "A", BallonTenuParA7, 6, false, false, false, 1, DegagementNote)), allumee = PremiereDeA7(Jouer(SceneDuDegagement(), "A", BallonTenuParA7, 6, true, false, false, 1, DegagementNote));
        Assert.Equal("degagement", eteinte.Choix);
        Assert.Equal("passe_sol", allumee.Choix);
        Assert.Equal(3, allumee.CibleDuChoix);
        OptionNotee choisie = allumee.Options.First(o => o.Option == "passe_sol" && o.Cible == 3), autre = allumee.Options.First(o => o.Option == "passe_sol" && o.Cible == 4);
        Assert.True(choisie.Reussite >= Reglage("passe_sure.pari"), $"{choisie.Reussite}");
        Assert.True(choisie.AdversaireDuReceveur >= Reglage("degagement.libre_distance"), $"{choisie.AdversaireDuReceveur}");
        Assert.True(choisie.Note > autre.Note, $"{choisie.Note} contre {autre.Note}");
        Assert.Equal(string.Join(" ", eteinte.Options.Select(o => $"{o.Option}:{o.Cible}:{o.Note:R}")), string.Join(" ", allumee.Options.Select(o => $"{o.Option}:{o.Cible}:{o.Note:R}")));
    }

    [Fact(DisplayName = "R261, ce qui l'arrête, même scène : un adversaire à 2 m de A3 et un à 2 m de A4 (aucun coéquipier libre), ou « degagement.libre_distance » à 50 m, ou « passe_sure.longueur_max » à 5 m : A7 dégage comme éteinte ; le gardien qui dégage n'est pas concerné")]
    public void CeQuiLArreteLeDernierRecours()
    {
        var marques = new[] { ("B", 10, 23.5, 9.0, true, -1), ("B", 11, 23.5, -9.0, true, -1) };
        Assert.Equal("degagement", PremiereDeA7(Jouer(SceneDuDegagement(marques), "A", BallonTenuParA7, 6, true, false, false, 1, DegagementNote)).Choix);
        Assert.Equal("degagement", PremiereDeA7(Jouer(SceneDuDegagement(), "A", BallonTenuParA7, 6, true, false, false, 1, DegagementNote, ("degagement.libre_distance", 50.0))).Choix);
        Assert.Equal("degagement", PremiereDeA7(Jouer(SceneDuDegagement(), "A", BallonTenuParA7, 6, true, false, false, 1, DegagementNote, ("passe_sure.longueur_max", 5.0))).Choix);
        // Le gardien (A1 tient le ballon dans sa surface) : R261 ne le regarde pas, l'empreinte ne change pas.
        const string tenuParA1 = "{\"etat\":\"tenu\",\"porteur\":{\"equipe\":\"A\",\"numero\":1},\"position\":null,\"hauteur\":0,\"vitesse\":[0,0,0],\"remise\":null}";
        var gardien = Scene(("A", 1, 3.0, 0.0, true, -1), ("A", 3, 12.0, 9.0, true, -1), ("B", 9, 30.0, 0.0, true, -1));
        Assert.Equal(Jouer(gardien, "A", tenuParA1, 60, false, false, false).Empreinte, Jouer(gardien, "A", tenuParA1, 60, true, false, false).Empreinte);
    }

    // ------------------------------------------------------------------ R262 : le dégagement vers la touche

    /// <summary>L'angle (degrés) avec l'axe de la longueur et le signe de y du dégagement de A7 : du point de départ au point visé du journal.</summary>
    private static (double Angle, double Dy, double Longueur) DuDegagement(Partie p)
    {
        Evenement e = p.Evenements.First(x => x.Genre == "degagement" && x.Equipe == "A" && x.Joueur == 7);
        double x0 = e.Position!.Value.X / 100.0, y0 = e.Position!.Value.Y / 100.0;
        Valeur vise = e.ChampPropre("point_vise")!;
        double dx = vise.Elements[0].EnReel() - x0, dy = vise.Elements[1].EnReel() - y0;
        return (Math.Atan2(Math.Abs(dy), dx) * 180.0 / Math.PI, dy, Math.Sqrt(dx * dx + dy * dy));
    }

    [Fact(DisplayName = "R262, le dégagement vers la touche : A7 dégage ; éteinte, le point visé est droit vers le but adverse (moins de 5 degrés de l'axe, 45 m) ; allumée, il est à « degagement.angle_touche » (49) degrés de l'axe, 45 m aussi, du côté opposé à l'adversaire de champ le plus proche (B9 du côté des v positifs, donc y du terrain négatif : le ballon part vers y positif ; B9 du côté des v négatifs : vers y négatif)")]
    public void LeDegagementVersLaTouche()
    {
        // A7 en (14 ; 2), B9 en (15 ; 0) : B9 est du côté des v négatifs (y du terrain positif), le dégagement part du côté des v positifs, soit y négatif.
        var versPlus = SceneDuDegagement().Where(j => j.Item1 + j.Item2 != "A7" && j.Item1 + j.Item2 != "B9").Concat(new[] { ("A", 7, 14.0, 2.0, true, -1), ("B", 9, 15.0, 0.0, true, -1) }).ToArray();
        var versMoins = SceneDuDegagement().Where(j => j.Item1 + j.Item2 != "A7" && j.Item1 + j.Item2 != "B9").Concat(new[] { ("A", 7, 14.0, -2.0, true, -1), ("B", 9, 15.0, 0.0, true, -1) }).ToArray();
        (double angleEteinte, _, double longueurEteinte) = DuDegagement(Jouer(versPlus, "A", BallonTenuParA7, 12, false, false, false, 1, DegagementNote));
        Assert.True(angleEteinte < 5.0, $"{angleEteinte}");
        Assert.Equal(45.0, longueurEteinte, 1);
        (double angle, double dy, double longueur) = DuDegagement(Jouer(versPlus, "A", BallonTenuParA7, 12, false, true, false, 1, DegagementNote));
        Assert.Equal(Reglage("degagement.angle_touche"), angle, 1);
        Assert.Equal(45.0, longueur, 1);
        Assert.True(dy < 0.0, $"B9 du côté des y positifs : le ballon part vers y négatif ({dy})");
        (double angleMoins, double dyMoins, _) = DuDegagement(Jouer(versMoins, "A", BallonTenuParA7, 12, false, true, false, 1, DegagementNote));
        Assert.Equal(Reglage("degagement.angle_touche"), angleMoins, 1);
        Assert.True(dyMoins > 0.0, $"B9 du côté des y négatifs : le ballon part vers y positif ({dyMoins})");
    }

    [Fact(DisplayName = "R262, ce qui l'arrête : « degagement.angle_touche » à 0 (droit devant) rend un dégagement dans l'axe ; le gardien qui dégage (A1 dans sa surface) n'est pas concerné : même empreinte allumée ou éteinte")]
    public void CeQuiLArreteLaTouche()
    {
        var scene = SceneDuDegagement().Where(j => j.Item1 + j.Item2 != "A7").Concat(new[] { ("A", 7, 14.0, 2.0, true, -1) }).ToArray();
        (double angle, _, _) = DuDegagement(Jouer(scene, "A", BallonTenuParA7, 12, false, true, false, 1, DegagementNote, ("degagement.angle_touche", 0.0)));
        Assert.True(angle < 0.1, $"{angle}");
        const string tenuParA1 = "{\"etat\":\"tenu\",\"porteur\":{\"equipe\":\"A\",\"numero\":1},\"position\":null,\"hauteur\":0,\"vitesse\":[0,0,0],\"remise\":null}";
        var gardien = Scene(("A", 1, 3.0, 0.0, true, -1), ("A", 3, 12.0, 9.0, true, -1), ("B", 9, 30.0, 0.0, true, -1));
        Assert.Equal(Jouer(gardien, "A", tenuParA1, 60, false, false, false).Empreinte, Jouer(gardien, "A", tenuParA1, 60, false, true, false).Empreinte);
    }

    // ------------------------------------------------------------------ R263 : le deuxième défenseur tacle

    private const string BallonTenuParB7 = "{\"etat\":\"tenu\",\"porteur\":{\"equipe\":\"B\",\"numero\":7},\"position\":null,\"hauteur\":0,\"vitesse\":[0,0,0],\"remise\":null}";

    /// <summary>
    /// La scène de R263 : B7 (qui attaque vers u décroissant) tient le ballon en (70 ; 0). A5, derrière lui en (71 ; 0,6) à 1,17 m, est le défenseur désigné (motif « cadrage ») ; A3 en (69,5 ; −1,3) à 1,39 m, devant lui,
    /// est le deuxième défenseur à portée (« tacle.distance » 1,5 m) ; A4 en (66 ; 4) les couvre (plus près du but de A que le porteur, à moins de 8 m de lui). « tacle_mesure.seuil » vaut 0,5 dans la scène (celui de R80
    /// avant R228) : à 0,7, personne ne tacle ici, ni éteinte ni allumée.
    /// </summary>
    private static (string, int, double, double, bool, int)[] SceneDuSecondDefenseur(bool couvert = true) =>
        Scene(new[] { ("B", 7, 70.0, 0.0, true, -1), ("A", 5, 71.0, 0.6, true, -1), ("A", 3, 69.5, -1.3, true, -1) }.Concat(couvert ? new[] { ("A", 4, 66.0, 4.0, true, -1) } : Array.Empty<(string, int, double, double, bool, int)>()).ToArray());

    private static Evenement? PremierDuel(Partie p) => p.Evenements.Where(e => e.Genre == "duel").OrderBy(e => e.Pas).FirstOrDefault();

    [Fact(DisplayName = "R263, le deuxième défenseur tacle : B7 tient le ballon avec A5 (désigné, derrière lui, 1,17 m) et A3 (devant lui, 1,39 m) à portée ; éteinte, le premier duel est un tacle de A5 au pas 7 ; allumée, A3 tacle au pas 1, avant que le désigné n'y soit prêt ; A5 est bien le désigné (motif « cadrage ») et A3 non (motif « alignement »)")]
    public void LeDeuxiemeDefenseurTacle()
    {
        Partie eteinte = Jouer(SceneDuSecondDefenseur(), "B", BallonTenuParB7, 30, false, false, false, 1, ("tacle_mesure.seuil", 0.5)), allumee = Jouer(SceneDuSecondDefenseur(), "B", BallonTenuParB7, 30, false, false, true, 1, ("tacle_mesure.seuil", 0.5));
        Evenement duelEteint = PremierDuel(eteinte)!, duelAllume = PremierDuel(allumee)!;
        Assert.Equal(5, duelEteint.ChampPropre("defenseur")!.EnEntier());
        Assert.Equal(7, duelEteint.Pas);
        Assert.Equal("tacle", duelEteint.ChampPropre("declencheur")!.EnTexte());
        Assert.Equal(3, duelAllume.ChampPropre("defenseur")!.EnEntier());
        Assert.Equal(1, duelAllume.Pas);
        Assert.Equal("tacle", duelAllume.ChampPropre("declencheur")!.EnTexte());
        // Les motifs sont lus sur la partie éteinte (dans l'allumée, A3 est éliminé par son propre duel dès le pas 1) : A5 est le désigné, A3 ne l'est pas.
        Trame t = eteinte.Trames.Single(x => x.Pas == 3);
        Assert.Equal("cadrage", Motif(J(t, "A", 5)));
        Assert.Equal("alignement", Motif(J(t, "A", 3)));
        // Un seul tacle sur le porteur au même pas : la Physique n'a refusé aucun geste (aucune anomalie dans le journal).
        Assert.DoesNotContain(allumee.Evenements, e => e.Genre == "anomalie");
        Assert.NotEqual(eteinte.Empreinte, allumee.Empreinte);
    }

    [Fact(DisplayName = "R263, ce qui l'arrête, même scène : A3 sans personne pour le couvrir (R102 : il retarde), « tacle.distance » à 1 m (A3 à 1,39 m est trop loin), ou le seuil de la configuration d'ensemble (0,7 : personne ne tacle) : l'empreinte est celle de la règle éteinte")]
    public void CeQuiLArreteLeDeuxiemeDefenseur()
    {
        foreach ((string nom, bool couvert, (string, double)[] reglages) in new[]
        {
            ("sans couverture", false, new[] { ("tacle_mesure.seuil", 0.5) }), ("tacle.distance 1 m", true, new[] { ("tacle_mesure.seuil", 0.5), ("tacle.distance", 1.0) }), ("seuil 0,7", true, new[] { ("tacle_mesure.seuil", 0.7) }),
        })
            Assert.True(Jouer(SceneDuSecondDefenseur(couvert), "B", BallonTenuParB7, 30, false, false, false, 1, reglages).Empreinte == Jouer(SceneDuSecondDefenseur(couvert), "B", BallonTenuParB7, 30, false, false, true, 1, reglages).Empreinte, nom);
    }

    // ------------------------------------------------------------------ les interrupteurs, les clés, le plan, les valeurs

    [Fact(DisplayName = "R261 à R263, interrupteurs, match : la graine 42 éteinte garde l'empreinte d'avant le lot (6adb.4c65.52ef), la 18 aussi (6902.564c.223a) ; avec la configuration d'ensemble, chaque règle allumée seule change l'empreinte de la graine 1 (e717.89fa.101e éteintes)")]
    public void InterrupteurMatchs()
    {
        string Match(long graine, bool r261, bool r262, bool r263, bool ensemble = false)
        {
            PreparationDuMatch preparation = PreparationDuMatch.Preparer(Depot.Racine, null, null);
            var moteur = (MoteurAgents)preparation.Moteur;
            if (ensemble) Interrupteurs.Appliquer(moteur, LotsDeLEnsemble());
            moteur.AvecDegagementEnDernierRecours = r261;
            moteur.AvecDegagementVersLaTouche = r262;
            moteur.AvecDeuxiemeDefenseurTacle = r263;
            return ((Fin)JournalDuMatch.Jouer(moteur, preparation.Entree(graine, true)).Select(l => l.Ligne).Last()).Empreinte;
        }
        Assert.Equal("6adb.4c65.52ef", Match(42, false, false, false));
        Assert.Equal("6902.564c.223a", Match(18, false, false, false));
        Assert.Equal("e717.89fa.101e", Match(1, false, false, false, true));
        Assert.NotEqual("e717.89fa.101e", Match(1, true, false, false, true));
        Assert.NotEqual("e717.89fa.101e", Match(1, false, true, false, true));
        Assert.NotEqual("e717.89fa.101e", Match(1, false, false, true, true));
    }

    [Fact(DisplayName = "R261 à R263, les clés « r261-degagement-dernier-recours », « r262-degagement-vers-la-touche » et « r263-deuxieme-defenseur-tacle » allument chacune leur interrupteur seul, le plan « lot-45 » existe (sept configurations), l'interrupteur éteint est celui d'avant, et les deux valeurs sont dans le fichier (4 m, 49 degrés)")]
    public void ClesEtPlan()
    {
        string[] cles = { "r261-degagement-dernier-recours", "r262-degagement-vers-la-touche", "r263-deuxieme-defenseur-tacle" };
        for (int i = 0; i < cles.Length; i++)
        {
            var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
            Assert.Equal(new[] { false, false, false }, new[] { m.AvecDegagementEnDernierRecours, m.AvecDegagementVersLaTouche, m.AvecDeuxiemeDefenseurTacle });
            Interrupteurs.Appliquer(m, new[] { cles[i] });
            bool[] attendu = { false, false, false };
            attendu[i] = true;
            Assert.Equal(attendu, new[] { m.AvecDegagementEnDernierRecours, m.AvecDegagementVersLaTouche, m.AvecDeuxiemeDefenseurTacle });
            Assert.False(m.AvecContrePressing);
        }
        Assert.Contains("lot-45", Plans.Noms);
        Assert.Equal(new InterrupteursDuLot45(false, false, false), InterrupteursDuLot45.Eteints);
        Assert.Equal(new[] { "degagement.libre_distance", "degagement.angle_touche" }, InterrupteursDuLot45.ReglagesLusParLaDecision);
        Assert.All(InterrupteursDuLot45.ReglagesLusParLaDecision, nom => Assert.Contains(nom, NomsDesReglages.Tous));
        Assert.Equal(4.0, Reglage("degagement.libre_distance"), 9);
        Assert.Equal(49.0, Reglage("degagement.angle_touche"), 9);
    }

    [Theory(DisplayName = "R261 à R263, les valeurs refusées : « degagement.libre_distance » à −1, « degagement.angle_touche » à 91 ou à −1 arrêtent le match avant de jouer, en français, en nommant la clé et le fichier")]
    [InlineData("degagement.libre_distance", -1.0)]
    [InlineData("degagement.angle_touche", 91.0)]
    [InlineData("degagement.angle_touche", -1.0)]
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
