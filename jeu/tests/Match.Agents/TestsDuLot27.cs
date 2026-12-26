using System.Text.Json.Nodes;
using Jeu.Commande;
using Jeu.Commande.Balayage;
using Jeu.Commande.Commandes;
using Jeu.Donnees;
using Jeu.Lot;
using Jeu.Match.Agents;
using Jeu.Match.Agents.Etat;
using Jeu.Match.Contrat;
using Jeu.Noyau;
using Xunit;

namespace Jeu.Tests.Agents;

/// <summary>
/// Lot 27 « le gardien lit le tireur, la dispersion par distance » (R231, R232 : Etat/ModeleDuTir.cs, un seul exemplaire pour
/// la Décision et la Physique ; pas de R233 : voir jeu/LISEZMOI.md). Le lot n'a ni fichier de situation ni clé
/// « regles_allumees » : les interrupteurs s'allument par le moteur, et les scènes sont celles du dépôt, retouchées dans une
/// copie des données effacée aussitôt.
///
/// LA SCÈNE DE R231, montée sur « banc-tir-essai » (R135 allumée par la situation ; le but visé est en u = 105) : A10, en
/// (96 ; 0), tire au pas 1 un ballon à ras de terre vers (0 ; 0) à 21 m/s, sans erreur ; le gardien B1 se tient en
/// (97,5 ; 1,5). Le ballon passe à 1,5 m de son axe, à 0 de haut, alors que son centre est à 1 m : l'écart de R135 vaut
/// √(1,5² + 1²) = 1,80 m ; ses bras font 0,5 × taille = 0,95 m (taille 190). Le ballon met 1,5 / 21 = 0,07 s à arriver à son
/// plan, moins que sa réaction : sans lecture il ne couvre que ses bras, c'est un but. Avec une bonne lecture (R162, 3 :
/// τ = 0,07 + 0,22 = 0,29 s de plongeon à 3 ou 4 m/s, borné à r_p = 0,65 + 0,7 × 1,90 = 1,98 m) il couvre 1,98 m : arrêt. Avec une
/// mauvaise (τ = 0,07 − réaction − 0,22 < 0) il ne couvre que ses bras : but. Le côté lu est imposé par le geste
/// (« lecture_du_gardien » : « bon » ou « mauvais », comme R162 le permet aux situations de test).
/// LA SCÈNE DE R232 : A10 en (75 ; 0), à 30 m du centre du but, tire à 21 m/s avec une erreur imposée (z1 = 2, z2 = 0) vers (0 ; 0).
///
/// D'OÙ VIENNENT LES NOMBRES : la géométrie se calcule de tête (le calcul est écrit dans le test) ; les scènes comparent la
/// même graine, règle allumée et éteinte. Aucun test ne porte sur un taux à atteindre.
/// </summary>
public class TestsDuLot27
{
    private sealed record Partie(List<LigneDuJournal> Lignes)
    {
        public string Empreinte => ((Fin)Lignes[^1]).Empreinte;
        public Evenement[] De(string genre) => Lignes.OfType<Evenement>().Where(e => e.Genre == genre).OrderBy(e => e.Pas).ToArray();
        public Evenement[] TirsDeA => De("tir").Where(e => e.Equipe == "A").ToArray();
    }

    private static Partie Jouer(string situation, bool r231 = false, bool r232 = false, bool lot14b = false, Action<JsonObject>? changer = null, long graine = 1)
    {
        string racine = changer == null ? Depot.Racine : Depot.CopieDesDonnees();
        try
        {
            if (changer != null)
            {
                string chemin = Path.Combine(racine, "donnees", "situations", situation + ".json");
                JsonObject o = JsonNode.Parse(File.ReadAllText(chemin))!.AsObject();
                changer(o);
                File.WriteAllText(chemin, o.ToJsonString());
            }
            var donnees = new DonneesDuJeu(racine);
            var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus) { AvecLectureDuTireur = r231, AvecDispersionParDistance = r232, AvecPrecisionEtalonnee = lot14b };
            EntreeDuMatch entree = CommandeSituation.Entree(donnees, m, donnees.LireSituation(situation), graine);
            return new Partie(JournalDuMatch.Jouer(m, entree).Select(l => l.Ligne).ToList());
        }
        finally
        {
            if (changer != null) try { Directory.Delete(racine, recursive: true); } catch (IOException) { }
        }
    }

    private static JsonObject JoueurDuFichier(JsonObject situation, string equipe, int numero) =>
        situation["joueurs"]!.AsArray().Select(j => j!.AsObject()).Single(j => (string)j["equipe"]! == equipe && (int)j["numero"]! == numero);

    /// <summary>La scène de R231 : A10 en (x ; 0) tire à ras de terre vers (0 ; 0), le côté lu par B1 est imposé ; B1 en (97,5 ; y).</summary>
    private static Action<JsonObject> SceneDeLaLecture(string? lecture, double yDuGardien = 1.5, double xDuTireur = 96.0) => o =>
    {
        JsonObject a10 = JoueurDuFichier(o, "A", 10);
        a10["position"] = new JsonArray(xDuTireur, 0);
        var parametres = new JsonObject { ["vise_but"] = new JsonArray(0, 0), ["vitesse"] = 21 };
        if (lecture != null) parametres["lecture_du_gardien"] = lecture;
        a10["geste"]!["parametres"] = parametres;
        a10["geste"]!["erreur"] = "sans_erreur";
        JoueurDuFichier(o, "B", 1)["position"] = new JsonArray(97.5 + (xDuTireur - 96.0), yDuGardien);
    };

    /// <summary>La scène de R232 : A10 en (75 ; 0), 30 m du centre du but, erreur imposée z1 = 2 ; le coefficient et le facteur du fichier sont imposés.</summary>
    private static Action<JsonObject> SceneDeLaDistance(double xDuTireur = 75.0, double facteur = 0.5) => o =>
    {
        JsonObject a10 = JoueurDuFichier(o, "A", 10);
        a10["position"] = new JsonArray(xDuTireur, 0);
        a10["geste"]!["parametres"] = new JsonObject { ["vise_but"] = new JsonArray(0, 0), ["vitesse"] = 21 };
        a10["geste"]!["erreur"] = "imposee";
        a10["geste"]!["tirages"] = new JsonArray(2.0, 0.0);
        o["reglages"] = new JsonObject { ["tir.coefficient_dispersion_match"] = 2.0, ["tir_distance.facteur_lointain"] = facteur };
    };

    private static Action<JsonObject> AvecLesReglages(Action<JsonObject> scene, params (string Nom, double Valeur)[] valeurs) => o =>
    {
        scene(o);
        var r = o["reglages"] as JsonObject ?? new JsonObject();
        foreach ((string nom, double valeur) in valeurs) r[nom] = valeur;
        o["reglages"] = r;
    };

    private static void Proche(double attendu, double obtenu, double tolerance = 1e-9) => Assert.InRange(obtenu, attendu - tolerance, attendu + tolerance);

    private static string? ChampDeLaLecture(Evenement tir) => tir.ChampPropre("lecture")?.EnTexte();

    // ------------------------------------------------------------------ R231 : le gardien lit le tireur

    [Fact(DisplayName = "R231, la bonne lecture : B1 en (97,5 ; 1,5), le ballon à ras de terre passe à 1,5 m de son axe (écart de R135 1,80 m, bras 0,95 m, plus de réaction) : éteinte, but ; allumée avec la bonne lecture imposée, il part avant la frappe et couvre 1,98 m : arrêt, la ligne « tir » porte lecture = bon")]
    public void LaBonneLecture()
    {
        Partie eteinte = Jouer("banc-tir-essai", changer: SceneDeLaLecture("bon")), allumee = Jouer("banc-tir-essai", r231: true, changer: SceneDeLaLecture("bon"));
        Assert.Single(eteinte.De("but"));
        Assert.Empty(eteinte.De("arret"));
        Assert.Null(ChampDeLaLecture(eteinte.TirsDeA[0]));
        Assert.Empty(allumee.De("but"));
        Assert.Contains(allumee.De("arret"), e => e.Equipe == "B" && e.Joueur == 1);
        Assert.Equal("bon", ChampDeLaLecture(allumee.TirsDeA[0]));
        Assert.NotEqual(eteinte.Empreinte, allumee.Empreinte);
    }

    [Fact(DisplayName = "R231, la mauvaise lecture : le même tir, le côté lu est le mauvais : le gardien perd le temps qu'il avait pris en plus de sa réaction, il ne couvre que ses bras : but, comme éteinte (la ligne « tir » porte lecture = mauvais)")]
    public void LaMauvaiseLecture()
    {
        Partie eteinte = Jouer("banc-tir-essai", changer: SceneDeLaLecture("mauvais")), allumee = Jouer("banc-tir-essai", r231: true, changer: SceneDeLaLecture("mauvais"));
        Assert.Single(eteinte.De("but"));
        Assert.Single(allumee.De("but"));
        Assert.Empty(allumee.De("arret"));
        Assert.Equal("mauvais", ChampDeLaLecture(allumee.TirsDeA[0]));
    }

    [Fact(DisplayName = "R231, la distance : le tireur à 9 m du centre du but est lu ; avec « gardien_lit.distance_max » à 8 m, il ne l'est plus : même empreinte qu'éteinte ; à 15 m du but (A10 en 90), même empreinte qu'éteinte")]
    public void LaDistanceDeLecture()
    {
        Partie eteinte = Jouer("banc-tir-essai", changer: SceneDeLaLecture("bon"));
        Partie trop = Jouer("banc-tir-essai", r231: true, changer: AvecLesReglages(SceneDeLaLecture("bon"), ("gardien_lit.distance_max", 8.0)));
        Assert.Equal(eteinte.Empreinte, trop.Empreinte);
        Partie dedans = Jouer("banc-tir-essai", r231: true, changer: AvecLesReglages(SceneDeLaLecture("bon"), ("gardien_lit.distance_max", 9.5)));
        Assert.Empty(dedans.De("but"));
        Partie loin = Jouer("banc-tir-essai", r231: true, changer: SceneDeLaLecture("bon", xDuTireur: 90.0));
        Assert.Equal(Jouer("banc-tir-essai", changer: SceneDeLaLecture("bon", xDuTireur: 90.0)).Empreinte, loin.Empreinte);
        Assert.Null(ChampDeLaLecture(loin.TirsDeA[0]));
    }

    [Fact(DisplayName = "R231, « avec angle » : le ballon qui vient dans les bras du gardien (B1 en (97,5 ; 0,3), à 0,3 m de l'axe, moins de 0,95 m) n'est pas lu : le tir est jugé comme éteinte, la ligne « tir » ne porte pas de champ « lecture »")]
    public void LeBallonDansLesBrasNEstPasLu()
    {
        Partie eteinte = Jouer("banc-tir-essai", changer: SceneDeLaLecture("bon", yDuGardien: 0.3)), allumee = Jouer("banc-tir-essai", r231: true, changer: SceneDeLaLecture("bon", yDuGardien: 0.3));
        Assert.Null(ChampDeLaLecture(allumee.TirsDeA[0]));
        Assert.Equal(eteinte.De("but").Length, allumee.De("but").Length);
        Assert.Equal(eteinte.De("arret").Length, allumee.De("arret").Length);
    }

    [Fact(DisplayName = "R231, sans R135 (l'arrêt du gardien) la règle est sans effet : même empreinte, allumée ou éteinte")]
    public void SansLArretDuGardien()
    {
        Action<JsonObject> sansArret = o =>
        {
            SceneDeLaLecture("bon")(o);
            var regles = o["regles_allumees"]!.AsArray();
            for (int i = regles.Count - 1; i >= 0; i--) if ((string)regles[i]! == "arret_du_gardien") regles.RemoveAt(i);
        };
        Assert.Equal(Jouer("banc-tir-essai", changer: sansArret).Empreinte, Jouer("banc-tir-essai", r231: true, changer: sansArret).Empreinte);
    }

    [Fact(DisplayName = "R231, ce que le tireur estime (R133, R162, 5) : la part d'arrêt calculée par le modèle pour ce tir vaut q × 1 + (1 − q) × 0 avec q = 0,7 quand le tireur est à 9 m, et 0 (R135 seul, le gardien est battu) à 20 m ou pour une tête ou un coup franc (tirDuJeu faux)")]
    public void LeTireurCompteLaLecture()
    {
        var reglages = new LecteurDeReglages(PreparationDuMatch.Preparer(Depot.Racine, "agents", "base").Reglages);
        var modele = new ModeleDuTir(reglages) { AvecArretDuGardien = true, AvecLectureDuTireur = true };
        // B1, à 1,5 m devant le tireur (comme la scène de R229) : taille 1,90, bras 0,95 m, plongeon 3,6 m/s jusqu'à 1,98 m, réaction 0,09 s ; il lit le bon côté une fois sur 0,7.
        var gardien = new GardienAuTir("B", 1, 97.5, 1.5, 97.5, 7.5, 1.0, 0.09, 3.6, 0.95, 1.98, (1.98 - 0.95) / 3.6) { ChanceDeLecture = 0.7 };
        var sans = new DispersionDuTir(0.0, 0.0, 1.0, null);
        TrajectoireDeTir Tir(double x0) => ModeleDuTir.Trajectoire(x0, 0.0, 105.0, 1, 0.0, 0.0, 21.0, sans, 0.0, 0.0);
        Assert.Equal(70_000, modele.PartDArret(gardien, 96.0, 0.0, 105.0, 1, Tir(96.0), false, tirDuJeu: true));
        Assert.Equal(0, modele.PartDArret(gardien, 96.0, 0.0, 105.0, 1, Tir(96.0), false, tirDuJeu: false));
        // Le tireur à 20 m du but : le plan du gardien est à 12,5 m de lui (0,6 s de vol) ; on met le gardien à 5 m de la ligne du ballon, hors de sa portée même en plongeant (1,98 + 3 × 0,22 = 2,6 m) : R231 ne lit pas ce tir (plus de 11 m), R135 seul : battu.
        var loin = gardien with { Y = 5.0, X = 97.5 };
        Assert.Equal(0, modele.PartDArret(loin, 85.0, 0.0, 105.0, 1, Tir(85.0), false, tirDuJeu: true));
        // Éteinte : la lecture ne joue pas.
        modele.AvecLectureDuTireur = false;
        Assert.Equal(0, modele.PartDArret(gardien, 96.0, 0.0, 105.0, 1, Tir(96.0), false, tirDuJeu: true));
        Assert.False(modele.LitLeTireur(96.0, 0.0, 105.0));
        modele.AvecLectureDuTireur = true;
        Assert.True(modele.LitLeTireur(96.0, 0.0, 105.0));
        Assert.True(modele.LitLeTireur(94.0, 0.0, 105.0));
        Assert.False(modele.LitLeTireur(93.9, 0.0, 105.0));
        Assert.False(modele.LitLeTireur(96.0, 9.0, 105.0));
    }

    // ------------------------------------------------------------------ R232 : la dispersion par distance

    private static ModeleDuTir ModeleDeLaDispersion(bool etalonne, bool parDistance, double facteur = 0.5, double coefficient = 2.0)
    {
        ReglagesDuMoteur r = PreparationDuMatch.Preparer(Depot.Racine, "agents", "base").Reglages;
        var imposes = new Dictionary<string, double> { ["tir.coefficient_dispersion_match"] = coefficient, ["tir_distance.facteur_lointain"] = facteur, ["tir_distance.proche"] = 11.0, ["tir_distance.lointaine"] = 30.0 };
        var m = new ModeleDuTir(new LecteurDeReglages(new ReglagesDuMoteur(r.ParNom.Select(x => KeyValuePair.Create(x.Key, imposes.TryGetValue(x.Key, out double v) ? v : x.Value)))))
        {
            AvecDispersionDuTir = true, AvecPiedDuTir = true, AvecPrecisionEtalonnee = etalonne, AvecDispersionParDistance = parDistance,
        };
        return m;
    }

    private static readonly Lazy<JoueurVu> Tireur = new(() =>
    {
        var donnees = new DonneesDuJeu(Depot.Racine);
        var photos = new SortedDictionary<long, PhotoDeLInstant>();
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus, null, p => { photos[p.Pas] = p; return null!; });
        _ = JournalDuMatch.Jouer(m, CommandeSituation.Entree(donnees, m, donnees.LireSituation("s148"), 1)).ToList();
        return photos[1].Joueurs.Single(j => j.Equipe == "B" && j.Numero == 10);
    });

    [Theory(DisplayName = "R232, le facteur de distance (calcul de tête, « tir_distance.proche » 11 m, « lointaine » 30 m, facteur lointain 0,4) : 1 jusqu'à 11 m ; 0,7 à 20,5 m (milieu de la droite) ; 0,4 à 30 m et au-delà")]
    [InlineData(5.0, 1.0)]
    [InlineData(11.0, 1.0)]
    [InlineData(20.5, 0.7)]
    [InlineData(30.0, 0.4)]
    [InlineData(40.0, 0.4)]
    public void LeFacteurDeDistance(double distance, double attendu) => Proche(attendu, ModeleDeLaDispersion(true, true, facteur: 0.4).FacteurDeDistance(distance), 1e-12);

    [Fact(DisplayName = "R232, la dispersion (test direct du modèle du tir, coefficient 2, facteur lointain 0,5) : à 5 m et à 11 m rien ne change ; à 30 m les deux écarts-types valent exactement 0,5 fois ceux du lot 14b ; sans distance donnée (une tête, un coup franc) : ceux du lot 14b ; règle éteinte, ou sans le lot 14b : au bit près ceux d'avant ; la surface, E et la montée ne changent pas")]
    public void LaDispersionSuitLaDistance()
    {
        JoueurVu tireur = Tireur.Value;
        ModeleDuTir sans = ModeleDeLaDispersion(true, false), avec = ModeleDeLaDispersion(true, true), sansLot14b = ModeleDeLaDispersion(false, true);
        foreach (double v in new[] { 14.0, 18.0, 23.0 })
        {
            DispersionDuTir d0 = sans.Dispersion(tireur, v, ModeleDuTir.PiedFort, 1.2, 30.0), d1 = avec.Dispersion(tireur, v, ModeleDuTir.PiedFort, 1.2, 30.0);
            Assert.True(d1.SigmaH == d0.SigmaH * 0.5, "σ_h à 30 m");
            Assert.True(d1.SigmaV == d0.SigmaV * 0.5, "σ_v à 30 m");
            Assert.Equal((d0.E, d0.Surface, d0.Montee), (d1.E, d1.Surface, d1.Montee));
            Assert.Equal(sans.Dispersion(tireur, v, ModeleDuTir.PiedFort, 1.2), avec.Dispersion(tireur, v, ModeleDuTir.PiedFort, 1.2));
            Assert.Equal(sans.Dispersion(tireur, v, ModeleDuTir.PiedFort, 1.2, 5.0), avec.Dispersion(tireur, v, ModeleDuTir.PiedFort, 1.2, 5.0));
            Assert.Equal(sans.Dispersion(tireur, v, ModeleDuTir.PiedFort, 1.2, 11.0), avec.Dispersion(tireur, v, ModeleDuTir.PiedFort, 1.2, 11.0));
            Assert.Equal(sansLot14b.Dispersion(tireur, v, ModeleDuTir.PiedFort, 1.2), sansLot14b.Dispersion(tireur, v, ModeleDuTir.PiedFort, 1.2, 30.0));
        }
        // À 20,5 m : la droite, 0,75 (milieu entre 1 et 0,5).
        Proche(0.75 * sans.Dispersion(tireur, 18.0, ModeleDuTir.PiedFort, 1.0, 20.5).SigmaH, avec.Dispersion(tireur, 18.0, ModeleDuTir.PiedFort, 1.0, 20.5).SigmaH, 1e-12);
    }

    [Fact(DisplayName = "R232, un tir de 30 m (A10 en (75 ; 0), z1 = 2, coefficient 2) : éteinte, la dispersion fait franchir la ligne hors du cadre (non cadré) ; allumée avec le facteur lointain à 0,5, la même frappe est cadrée ; facteur à 1 : comme éteinte ; à 15 m du but (A10 en 90), même empreinte qu'éteinte")]
    public void UnTirDeLoinEstPlusPrecis()
    {
        Partie eteinte = Jouer("banc-tir-essai", lot14b: true, changer: SceneDeLaDistance()), allumee = Jouer("banc-tir-essai", r232: true, lot14b: true, changer: SceneDeLaDistance());
        Assert.Equal("non_cadre", eteinte.TirsDeA[0].Issue);
        Assert.Equal("cadre", allumee.TirsDeA[0].Issue);
        Assert.NotEqual(eteinte.Empreinte, allumee.Empreinte);
        Partie a1 = Jouer("banc-tir-essai", r232: true, lot14b: true, changer: SceneDeLaDistance(facteur: 1.0));
        Assert.Equal(eteinte.Empreinte, a1.Empreinte);
        Action<JsonObject> pres = SceneDeLaDistance(xDuTireur: 94.0);
        Assert.Equal(Jouer("banc-tir-essai", lot14b: true, changer: pres).Empreinte, Jouer("banc-tir-essai", r232: true, lot14b: true, changer: pres).Empreinte);
    }

    [Fact(DisplayName = "R232, sans le lot 14b (l'étalonnage de la précision) la règle est sans effet : même empreinte, allumée ou éteinte")]
    public void SansLeLot14b() =>
        Assert.Equal(Jouer("banc-tir-essai", changer: SceneDeLaDistance()).Empreinte, Jouer("banc-tir-essai", r232: true, changer: SceneDeLaDistance()).Empreinte);

    // ------------------------------------------------------------------ les interrupteurs et les réglages

    [Fact(DisplayName = "R231 et R232, les interrupteurs : éteints par défaut dans le moteur ; les clés « r231-gardien-lit-le-tireur » et « r232-dispersion-par-distance » du balayage n'allument chacune que la sienne ; le plan « lot-27 » existe ; les quatre réglages du lot sont dans la liste des noms")]
    public void Interrupteurs_()
    {
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Assert.False(m.AvecLectureDuTireur);
        Assert.False(m.AvecDispersionParDistance);
        Interrupteurs.Appliquer(m, new[] { "r231-gardien-lit-le-tireur" });
        Assert.True(m.AvecLectureDuTireur);
        Assert.False(m.AvecDispersionParDistance);
        var n = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Interrupteurs.Appliquer(n, new[] { "r232-dispersion-par-distance" });
        Assert.True(n.AvecDispersionParDistance);
        Assert.False(n.AvecLectureDuTireur);
        Assert.False(n.AvecGardienQuiBloque);
        Assert.False(n.AvecTirsDeLoin);
        Assert.Contains("lot-27", Plans.Noms);
        Assert.Equal(new InterrupteursDuLot27(false, false), InterrupteursDuLot27.Eteints);
        Assert.Equal(4, InterrupteursDuLot27.ReglagesLusParLeModele.Count);
        Assert.All(InterrupteursDuLot27.ReglagesLusParLeModele, nom => Assert.Contains(nom, NomsDesReglages.Tous));
        // Le moteur éteint règle un modèle éteint ; allumé, le modèle suit.
        ModeleDuTir modele = ModeleDeLaDispersion(true, false);
        new InterrupteursDuLot27(true, true).Regler(modele);
        Assert.True(modele.AvecLectureDuTireur);
        Assert.True(modele.AvecDispersionParDistance);
        InterrupteursDuLot27.Eteints.Regler(modele);
        Assert.False(modele.AvecLectureDuTireur);
        Assert.False(modele.AvecDispersionParDistance);
    }

    [Fact(DisplayName = "R231 et R232, les valeurs de départ dans le fichier de réglages : « gardien_lit.distance_max » 11, « tir_distance.proche » 11, « tir_distance.lointaine » 25 ; « tir_distance.facteur_lointain » dans ]0 ; 1]")]
    public void LesValeursDuFichier()
    {
        ReglagesDuMoteur r = PreparationDuMatch.Preparer(Depot.Racine, "agents", "base").Reglages;
        Assert.Equal(11.0, r.Demander("gardien_lit.distance_max"));
        Assert.Equal(11.0, r.Demander("tir_distance.proche"));
        Assert.Equal(25.0, r.Demander("tir_distance.lointaine"));
        Assert.InRange(r.Demander("tir_distance.facteur_lointain"), 1e-9, 1.0);
    }

    [Theory(DisplayName = "R231 et R232, les réglages : une distance négative, une zone d'arrivée avant celle de départ, un facteur nul ou plus grand que 1 arrêtent le match avant de jouer, en français, en nommant la clé")]
    [InlineData("gardien_lit.distance_max", -1.0)]
    [InlineData("tir_distance.proche", -1.0)]
    [InlineData("tir_distance.lointaine", 5.0)]
    [InlineData("tir_distance.facteur_lointain", 0.0)]
    [InlineData("tir_distance.facteur_lointain", 1.5)]
    public void ReglageRefuse(string nom, double valeur)
    {
        ErreurDEntree e = Assert.Throws<ErreurDEntree>(() => Jouer("s31", changer: o => o["reglages"] = new JsonObject { [nom] = valeur }));
        Assert.Contains(nom, e.Message);
        Assert.Contains("donnees/reglages/agents.json", e.Message);
    }
}
