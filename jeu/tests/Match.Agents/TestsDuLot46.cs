using System.Text.Json.Nodes;
using Jeu.Commande;
using Jeu.Commande.Balayage;
using Jeu.Commande.Commandes;
using Jeu.Donnees;
using Jeu.Match.Agents;
using Jeu.Match.Agents.Etat;
using Jeu.Match.Agents.Physique;
using Jeu.Match.Contrat;
using Jeu.Noyau;
using Xunit;

namespace Jeu.Tests.Agents;

/// <summary>
/// Lot 46 « l'exécution d'une passe » : R264 (l'angle d'erreur d'une passe suit la vitesse du ballon) et R265 (celui qui presse le passeur lit sa
/// passe au sol : LeLot46.cs). Pas de fichier de situation propre : la scène est « s22 » (A7 en (50 ; 0) passe au sol à A10 en (70 ; 0) ; B6, anticipation
/// 90, est seul adversaire), dont on change le geste de A7 (erreur imposée, vitesse voulue) ou les adversaires. Les valeurs attendues viennent de la formule
/// et de la géométrie, calculées dans le test, pas d'un résultat de match.
/// </summary>
public class TestsDuLot46
{
    private sealed record Partie(List<LigneDuJournal> Lignes)
    {
        public Evenement[] Faits => Lignes.OfType<Evenement>().ToArray();
        public Evenement Passe => Faits.First(e => e.Genre == "passe");
        public string Empreinte => ((Fin)Lignes[^1]).Empreinte;
        public (long X, long Y) Ballon(long pas) => (Lignes.OfType<Trame>().First(t => t.Pas == pas).Ballon.Position.X, Lignes.OfType<Trame>().First(t => t.Pas == pas).Ballon.Position.Y);
    }

    private static Partie Jouer(bool r264, bool r265, long graine = 1, Action<JsonObject>? changer = null)
    {
        string racine = Depot.CopieDesDonnees();
        try
        {
            string chemin = Path.Combine(racine, "donnees", "situations", "s22.json");
            JsonObject o = JsonNode.Parse(File.ReadAllText(chemin))!.AsObject();
            changer?.Invoke(o);
            File.WriteAllText(chemin, o.ToJsonString());
            var donnees = new DonneesDuJeu(racine);
            var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus) { AvecDispersionSelonLaVitesse = r264, AvecPresseurNonSurpris = r265 };
            EntreeDuMatch entree = CommandeSituation.Entree(donnees, m, donnees.LireSituation("s22"), graine);
            return new Partie(JournalDuMatch.Jouer(m, entree).Select(l => l.Ligne).ToList());
        }
        finally
        {
            try { Directory.Delete(racine, recursive: true); } catch (IOException) { }
        }
    }

    private static JsonNode Joueur(JsonObject o, string equipe, int numero) =>
        o["joueurs"]!.AsArray().First(j => j!["equipe"]!.GetValue<string>() == equipe && j["numero"]!.GetValue<int>() == numero)!;

    /// <summary>
    /// La scène de R264 : A7 donne le geste « nom » (PASSER ou DEGAGER) avec les tirages imposés z1 = 3 (le plus grand écart) et z2 = 0, la vitesse voulue « vitesse »
    /// (rien : la vitesse d'avant), la trajectoire demandée ; B6 est posé loin de tout, en (62 ; 30), pour qu'aucune pression ni aucun contact ne s'en mêle.
    /// </summary>
    private static Action<JsonObject> SceneDeLaVitesse(string nom, string trajectoire, double? vitesse) => o =>
    {
        JsonNode geste = Joueur(o, "A", 7)["geste"]!;
        geste["nom"] = nom;
        geste["erreur"] = "imposee";
        geste["tirages"] = new JsonArray(3.0, 0.0);
        var p = new JsonObject();
        if (nom == "PASSER")
        {
            p["point_vise"] = new JsonArray(70, 0);
            p["partenaire"] = 10;
            p["trajectoire"] = trajectoire;
            p["vitesse"] = vitesse;
        }
        else p["direction"] = new JsonArray(1, 0);
        geste["parametres"] = p;
        Joueur(o, "B", 6)["poste"] = new JsonArray(62, 30);
    };

    /// <summary>L'angle (en radians, signé) entre l'axe de la passe et la direction du ballon à « pas » pas après la frappe, lu sur les trames (en centimètres) à partir de (50 ; 0).</summary>
    private static double AngleDuBallon(Partie p, long pasApres)
    {
        (long x, long y) = p.Ballon(p.Passe.Pas + pasApres);
        return Math.Atan2(y, x + 250);
    }

    // ------------------------------------------------------------------ R264 : la formule

    [Theory(DisplayName = "R264, la formule (calcul de tête) : (vitesse / référence)^exposant ; à la vitesse de référence 1 ; au double 2^0,505 = 1,4191 ; à la moitié 0,7047 ; exposant nul : 1 ; vitesse nulle ou négative : 1")]
    [InlineData(13.7, 13.7, 0.505, 1.0)]
    [InlineData(27.4, 13.7, 0.505, 1.41912)]
    [InlineData(6.85, 13.7, 0.505, 0.70466)]
    [InlineData(20.0, 13.7, 0.0, 1.0)]
    [InlineData(0.0, 13.7, 0.505, 1.0)]
    [InlineData(-3.0, 13.7, 0.505, 1.0)]
    public void R264_LaFormule(double vitesse, double reference, double exposant, double attendu)
    {
        double calcule = vitesse > 0.0 ? Math.Pow(vitesse / reference, exposant) : 1.0;
        Assert.Equal(calcule, PhysiqueDuPas.FacteurDeVitesse(vitesse, reference, exposant), 6);
        Assert.Equal(attendu, PhysiqueDuPas.FacteurDeVitesse(vitesse, reference, exposant), 4);
    }

    // ------------------------------------------------------------------ R264 sur S22

    [Theory(DisplayName = "R264, S22 (A7 passe avec l'erreur z1 = 3 imposée) : éteinte l'angle du ballon est celui d'avant ; allumée il est multiplié par (vitesse voulue / 13,7)^0,505, à 0,03 près : au sol à 20 m/s (× 1,2105), au sol à 8 m/s (× 0,7621), lobée à 25 m/s (× 1,3549), lobée à la vitesse du lob de 15 m/s (× 1,0468)")]
    [InlineData("sol", 20.0)]
    [InlineData("sol", 8.0)]
    [InlineData("lobee", 25.0)]
    [InlineData("lobee", -1.0)]
    public void R264_LAngleSuitLaVitesse(string trajectoire, double vitesseDonnee)
    {
        double? vitesse = vitesseDonnee > 0.0 ? vitesseDonnee : null;
        double voulue = vitesse ?? 15.0;
        Partie eteinte = Jouer(false, false, 1, SceneDeLaVitesse("PASSER", trajectoire, vitesse));
        Partie allumee = Jouer(true, false, 1, SceneDeLaVitesse("PASSER", trajectoire, vitesse));
        Assert.Equal(eteinte.Passe.Pas, allumee.Passe.Pas);
        double avant = AngleDuBallon(eteinte, 6), apres = AngleDuBallon(allumee, 6);
        Assert.True(Math.Abs(avant) > 0.05, $"l'erreur imposée doit donner un angle net, lu {avant}");
        double attendu = Math.Pow(voulue / 13.7, 0.505);
        Assert.InRange(apres / avant, attendu - 0.03, attendu + 0.03);
        Assert.NotEqual(eteinte.Empreinte, allumee.Empreinte);
    }

    [Fact(DisplayName = "R264, ce qu'elle ne touche pas : un dégagement (S22 avec le geste DEGAGER, erreur imposée) part dans la même direction, au centime près, règle éteinte ou allumée")]
    public void R264_PasUnDegagement()
    {
        Partie eteinte = Jouer(false, false, 1, SceneDeLaVitesse("DEGAGER", "sol", null));
        Partie allumee = Jouer(true, false, 1, SceneDeLaVitesse("DEGAGER", "sol", null));
        Assert.Equal("degagement", allumee.Faits.First(e => e.Genre == "degagement").Genre);
        Assert.Equal(eteinte.Ballon(eteinte.Faits.First(e => e.Genre == "degagement").Pas + 6), allumee.Ballon(allumee.Faits.First(e => e.Genre == "degagement").Pas + 6));
        Assert.NotEqual(0L, eteinte.Ballon(eteinte.Faits.First(e => e.Genre == "degagement").Pas + 6).Y);
    }

    [Fact(DisplayName = "R264, l'exposant 0 : allumée avec « passe.dispersion_exposant » = 0, la partie est exactement celle de la règle éteinte (même empreinte, tirages imposés ou non)")]
    public void R264_ExposantNul()
    {
        Action<JsonObject> zero = o =>
        {
            SceneDeLaVitesse("PASSER", "sol", 20.0)(o);
            o["reglages"] = new JsonObject { ["passe.dispersion_exposant"] = 0.0 };
        };
        Partie eteinte = Jouer(false, false, 1, zero);
        Partie allumee = Jouer(true, false, 1, zero);
        Assert.Equal(eteinte.Empreinte, allumee.Empreinte);
    }

    // ------------------------------------------------------------------ R265 sur S22

    /// <summary>
    /// Les adversaires de la scène de R265 : B6 retiré de s22 puis, selon la liste, des B « libre » aux places données (numéro, x, y) ; le numéro 1 est le gardien.
    /// A7 passe toujours au sol à A10 de (50 ; 0) à (70 ; 0), sans erreur : la ligne est l'axe y = 0.
    /// </summary>
    private static Action<JsonObject> Adversaires(params (int Numero, double X, double Y)[] adversaires) => o =>
    {
        o["joueurs"]!.AsArray().Remove(Joueur(o, "B", 6));
        foreach ((int numero, double x, double y) in adversaires)
            o["joueurs"]!.AsArray().Add(JsonNode.Parse($"{{\"equipe\":\"B\",\"numero\":{numero},\"statut\":\"libre\",\"position\":null,\"poste\":[{x.ToString(System.Globalization.CultureInfo.InvariantCulture)},{y.ToString(System.Globalization.CultureInfo.InvariantCulture)}],\"vitesse\":[0,0],\"cible\":null,\"allure\":null,\"geste\":null,\"attributs\":{{}}}}"));
    };

    private static string Issue(Partie p) => p.Passe.Issue;

    [Fact(DisplayName = "R265, S22 : B6 en (51,5 ; 0,6) presse A7 (1,6 m) et la passe passe à 0,6 m de lui : éteinte il est surpris (rayon 0,4 m) et la passe est reçue par A10 ; allumée son rayon est complet (1 m), il touche la passe (« interceptee » ou « contree »), au même pas de frappe")]
    public void R265_LePresseurTouche()
    {
        Partie eteinte = Jouer(false, false, 1, Adversaires((6, 51.5, 0.6)));
        Partie allumee = Jouer(false, true, 1, Adversaires((6, 51.5, 0.6)));
        Assert.Equal("recue", Issue(eteinte));
        Assert.Contains(Issue(allumee), new[] { "interceptee", "contree" });
        Assert.Equal(eteinte.Passe.Pas, allumee.Passe.Pas);
        Assert.NotEqual(eteinte.Empreinte, allumee.Empreinte);
    }

    [Fact(DisplayName = "R265, ce qu'elle ne touche pas (1) : B6 en (55 ; 0,6), à 5 m du passeur (au-delà de « pression.rayon » : 4 m), n'est pas le presseur : allumée la passe est reçue comme éteinte, même partie")]
    public void R265_TropLoinDuPasseur()
    {
        Partie eteinte = Jouer(false, false, 1, Adversaires((6, 55.0, 0.6)));
        Partie allumee = Jouer(false, true, 1, Adversaires((6, 55.0, 0.6)));
        Assert.Equal("recue", Issue(allumee));
        Assert.Equal(eteinte.Empreinte, allumee.Empreinte);
    }

    [Fact(DisplayName = "R265, ce qu'elle ne touche pas (2) : seul l'adversaire le plus proche est le presseur : B8 en (50,5 ; −2) (2,1 m, hors de la ligne) est plus près que B6 en (53 ; 0,6) (3,1 m, sur la ligne) : B6 reste surpris, la passe est reçue comme éteinte (B2 et B3 sont posés au fond, en (90 ; ±25), pour que A10 ne soit pas hors-jeu)")]
    public void R265_SeulLePlusProche()
    {
        Partie eteinte = Jouer(false, false, 1, Adversaires((6, 53.0, 0.6), (8, 50.5, -2.0), (2, 90.0, 25.0), (3, 90.0, -25.0)));
        Partie allumee = Jouer(false, true, 1, Adversaires((6, 53.0, 0.6), (8, 50.5, -2.0), (2, 90.0, 25.0), (3, 90.0, -25.0)));
        Assert.Equal("recue", Issue(eteinte));
        Assert.Equal("recue", Issue(allumee));
        Assert.Equal(eteinte.Empreinte, allumee.Empreinte);
    }

    [Fact(DisplayName = "R265, ce qu'elle ne touche pas (3) : le gardien adverse (B1 en (50 ; −3), à 3 m, hors de sa portée de 1,2 m) n'est jamais le presseur : B6 en (53 ; 0,6), à 3,1 m, devient le presseur et touche la passe (« interceptee » ou « contree »), alors qu'éteinte elle est reçue (B2 et B3 au fond, en (90 ; ±25), pour que A10 ne soit pas hors-jeu)")]
    public void R265_PasLeGardien()
    {
        Partie eteinte = Jouer(false, false, 1, Adversaires((6, 53.0, 0.6), (1, 50.0, -3.0), (2, 90.0, 25.0), (3, 90.0, -25.0)));
        Partie allumee = Jouer(false, true, 1, Adversaires((6, 53.0, 0.6), (1, 50.0, -3.0), (2, 90.0, 25.0), (3, 90.0, -25.0)));
        Assert.Equal("recue", Issue(eteinte));
        Assert.Contains(Issue(allumee), new[] { "interceptee", "contree" });
    }

    [Fact(DisplayName = "R265, ce qu'elle ne touche pas (4) : une passe lobée n'a pas de presseur : S22 avec A7 qui lobe vers A10 et B6 en (51,5 ; 0,6) : même partie, même empreinte, allumée ou non")]
    public void R265_PasUnePasseLobee()
    {
        Action<JsonObject> lobee = o =>
        {
            Adversaires((6, 51.5, 0.6))(o);
            Joueur(o, "A", 7)["geste"]!["parametres"]!["trajectoire"] = "lobee";
        };
        Partie eteinte = Jouer(false, false, 1, lobee);
        Partie allumee = Jouer(false, true, 1, lobee);
        Assert.Equal(eteinte.Empreinte, allumee.Empreinte);
    }

    // ------------------------------------------------------------------ les interrupteurs, les clés, le plan, les valeurs du fichier

    [Fact(DisplayName = "Lot 46, interrupteurs, match : éteints (le jeu), la graine 42 garde l'empreinte d'avant le lot (6adb.4c65.52ef) ; avec R264 seule, avec R265 seule, puis avec les deux, chaque match a une autre empreinte")]
    public void Lot46_InterrupteursMatchs()
    {
        string Match(bool r264, bool r265)
        {
            PreparationDuMatch preparation = PreparationDuMatch.Preparer(Depot.Racine, null, null);
            var moteur = (MoteurAgents)preparation.Moteur;
            moteur.AvecDispersionSelonLaVitesse = r264;
            moteur.AvecPresseurNonSurpris = r265;
            var lignes = JournalDuMatch.Jouer(moteur, preparation.Entree(42, true)).Select(l => l.Ligne).ToList();
            return ((Fin)lignes[^1]).Empreinte;
        }
        string eteint = Match(false, false), a = Match(true, false), b = Match(false, true), les2 = Match(true, true);
        Assert.Equal("6adb.4c65.52ef", eteint);
        Assert.Equal(4, new[] { eteint, a, b, les2 }.Distinct().Count());
    }

    [Fact(DisplayName = "Lot 46, les clés « r264-dispersion-selon-la-vitesse » et « r265-presseur-non-surpris » allument chacune son interrupteur seul, le plan « lot-46 » existe, l'interrupteur éteint est celui d'avant, et les deux valeurs du fichier sont 13,7 et 0,505 (lues par la Physique, dans la liste des réglages)")]
    public void Lot46_ClesEtPlan()
    {
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Assert.False(m.AvecDispersionSelonLaVitesse);
        Assert.False(m.AvecPresseurNonSurpris);
        Interrupteurs.Appliquer(m, new[] { "r264-dispersion-selon-la-vitesse" });
        Assert.True(m.AvecDispersionSelonLaVitesse);
        Assert.False(m.AvecPresseurNonSurpris);
        var n = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Interrupteurs.Appliquer(n, new[] { "r265-presseur-non-surpris" });
        Assert.True(n.AvecPresseurNonSurpris);
        Assert.False(n.AvecDispersionSelonLaVitesse);
        Assert.False(n.AvecInterceptionsManquees);
        Assert.Contains("lot-46", Plans.Noms);
        Assert.Equal(new InterrupteursDuLot46(false, false), InterrupteursDuLot46.Eteints);
        Assert.Equal(new[] { "passe.dispersion_vitesse_ref", "passe.dispersion_exposant" }, InterrupteursDuLot46.ReglagesLusParLaPhysique);
        Assert.All(InterrupteursDuLot46.ReglagesLusParLaPhysique, nom => Assert.Contains(nom, NomsDesReglages.Tous));
        var donnees = new DonneesDuJeu(Depot.Racine);
        var lecteur = new LecteurDeReglages(CommandeSituation.Entree(donnees, new MoteurAgents(Moteurs.ReglagesTactiquesNonLus), donnees.LireSituation("s22"), 1).ReglagesMoteur);
        Assert.Equal(13.7, lecteur.Demander("passe.dispersion_vitesse_ref"), 9);
        Assert.Equal(0.505, lecteur.Demander("passe.dispersion_exposant"), 9);
    }

    [Theory(DisplayName = "Lot 46, les valeurs refusées : « passe.dispersion_vitesse_ref » nulle ou négative, « passe.dispersion_exposant » négatif ou au-dessus de 3 arrêtent le match avant de jouer, en français, en nommant la clé et le fichier")]
    [InlineData("passe.dispersion_vitesse_ref", 0.0)]
    [InlineData("passe.dispersion_vitesse_ref", -5.0)]
    [InlineData("passe.dispersion_exposant", -0.1)]
    [InlineData("passe.dispersion_exposant", 3.5)]
    public void Lot46_ValeurRefusee(string cle, double valeur)
    {
        ErreurDEntree e = Assert.Throws<ErreurDEntree>(() => Jouer(false, false, 1, o => o["reglages"] = new JsonObject { [cle] = valeur }));
        Assert.Contains(cle, e.Message);
        Assert.Contains("donnees/reglages/agents.json", e.Message);
    }
}
