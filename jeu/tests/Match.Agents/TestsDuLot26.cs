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
/// Lot 26 « le gardien de près et les tirs de loin » (R229 : Etat/ModeleDuTir.cs ; R230 : Decision/LesTirsDeLoin.cs). Le
/// lot n'a ni fichier de situation ni clé « regles_allumees » : les interrupteurs s'allument par le moteur, et les scènes
/// sont celles du dépôt, retouchées dans une copie des données effacée aussitôt.
///
/// LA SCÈNE DE R229, montée sur « banc-tir-essai » (R135 allumée par la situation ; repère de la situation : le but visé est
/// en u = 105) : A10, en (96 ; 0), tire au pas 1 un ballon à ras de terre (vise_but [0 ; 0], 21 m/s, sans erreur) ; le
/// gardien B1 (taille 190, réflexes 60) se tient à 1,5 m devant lui, en (97,5 ; « ecart »). Le ballon met 1,5 / 21 = 0,07 s
/// à arriver à son plan : moins que sa réaction (0,09 s), il n'a que ses bras (r0 = 0,5 × 1,90 = 0,95 m) ; le centre de ce
/// qu'il couvre est à 1 m de haut, le ballon à 0 : l'écart de R135 vaut √(écart² + 1²) > 0,95 dès que l'écart est nul.
/// R229 : son corps bloque à 0,25 × 1,90 = 0,475 m de son axe, du sol à 1,90 m (la hauteur du bloc ne se teste pas : d'aussi près,
/// un tir cadré passe à son plan à moins de 0,4 m de haut, quelle que soit la hauteur visée).
/// LA SCÈNE DE R230, montée sur « s18-tirs-de-loin-1 » : A7, seul porteur, en (« u » ; 0), sans adversaire de champ ; B1 en
/// place. Allumée avec « tir_loin.probabilite » à 1 (chance 1,0 pour un tir moyen, un rôle neutre), il tire à sa première
/// décision ; éteinte, ou à 0, il conduit.
///
/// D'OÙ VIENNENT LES NOMBRES : la géométrie se calcule de tête (le calcul est écrit dans le test) ; les scènes comparent la
/// même graine, règle allumée et éteinte. Aucun test ne porte sur un taux à atteindre.
/// </summary>
public class TestsDuLot26
{
    private sealed record Partie(List<LigneDuJournal> Lignes)
    {
        public string Empreinte => ((Fin)Lignes[^1]).Empreinte;
        public Evenement[] De(string genre) => Lignes.OfType<Evenement>().Where(e => e.Genre == genre).OrderBy(e => e.Pas).ToArray();
        /// <summary>Les tirs du porteur A (un seul tireur dans chaque scène).</summary>
        public Evenement[] TirsDeA => De("tir").Where(e => e.Equipe == "A").ToArray();
    }

    private static Partie Jouer(string situation, bool r229 = false, bool r230 = false, Action<JsonObject>? changer = null, long graine = 1)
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
            var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus) { AvecGardienQuiBloque = r229, AvecTirsDeLoin = r230 };
            EntreeDuMatch entree = CommandeSituation.Entree(donnees, m, donnees.LireSituation(situation), graine);
            return new Partie(JournalDuMatch.Jouer(m, entree).Select(l => l.Ligne).ToList());
        }
        finally
        {
            // Une copie des données par partie retouchée : effacée aussitôt (consigne : ne rien laisser dans /tmp).
            if (changer != null) try { Directory.Delete(racine, recursive: true); } catch (IOException) { }
        }
    }

    private static JsonObject JoueurDuFichier(JsonObject situation, string equipe, int numero) =>
        situation["joueurs"]!.AsArray().Select(j => j!.AsObject()).Single(j => (string)j["equipe"]! == equipe && (int)j["numero"]! == numero);

    /// <summary>La scène de R229 : A10 en (96 ; 0) tire à ras de terre (« hauteur » : celle du point visé) ; B1 en (97,5 ; écart).</summary>
    private static Action<JsonObject> SceneDuBloc(double ecart, double hauteur = 0.0) => o =>
    {
        JsonObject a10 = JoueurDuFichier(o, "A", 10);
        a10["position"] = new JsonArray(96, 0);
        a10["geste"]!["parametres"] = new JsonObject { ["vise_but"] = new JsonArray(0, hauteur), ["vitesse"] = 21 };
        a10["geste"]!["erreur"] = "sans_erreur";
        JoueurDuFichier(o, "B", 1)["position"] = new JsonArray(97.5, ecart);
    };

    /// <summary>La scène de R230 : A7 en (u ; 0), seul ; l'équipe A a la consigne « tirs_de_loin » au cran donné ; B1 en place.</summary>
    private static Action<JsonObject> SceneDeLoin(double u, Action<JsonObject>? en_plus = null) => o =>
    {
        JoueurDuFichier(o, "A", 7)["position"] = new JsonArray(u, 0);
        en_plus?.Invoke(o);
    };

    private static Action<JsonObject> AvecLesReglages(Action<JsonObject> scene, params (string Nom, double Valeur)[] valeurs) => o =>
    {
        scene(o);
        var r = new JsonObject();
        foreach ((string nom, double valeur) in valeurs) r[nom] = valeur;
        o["reglages"] = r;
    };

    private static void Proche(double attendu, double obtenu, double tolerance = 1e-9) => Assert.InRange(obtenu, attendu - tolerance, attendu + tolerance);

    // ------------------------------------------------------------------ R229 : le gardien de près bloque

    [Fact(DisplayName = "R229, le corps bloque : B1 à 1,5 m devant le tireur, le ballon à ras de terre passe à 0,2 m de son axe, dans le temps de sa réaction : éteinte, but (écart de R135 √(0,2² + 1²) = 1,02 m pour 0,95 m de bras) ; allumée, arrêt")]
    public void LeCorpsBloque()
    {
        Partie eteinte = Jouer("banc-tir-essai", changer: SceneDuBloc(0.2)), allumee = Jouer("banc-tir-essai", r229: true, changer: SceneDuBloc(0.2));
        Assert.Single(eteinte.TirsDeA);
        Assert.Equal("cadre", eteinte.TirsDeA[0].Issue);
        Assert.Single(eteinte.De("but"));
        Assert.Empty(eteinte.De("arret"));
        Assert.Single(allumee.TirsDeA);
        Assert.Empty(allumee.De("but"));
        Assert.Contains(allumee.De("arret"), e => e.Equipe == "B" && e.Joueur == 1);
        Assert.NotEqual(eteinte.Empreinte, allumee.Empreinte);
    }

    [Fact(DisplayName = "R229, le bloc a sa largeur : le ballon passe à 0,6 m de l'axe de B1 (plus que 0,25 × 1,90 = 0,475 m) : but, éteinte ou allumée, même empreinte ; à 0,45 m (moins) : arrêt")]
    public void LeBlocALaLargeurDuCorps()
    {
        Partie eteinte = Jouer("banc-tir-essai", changer: SceneDuBloc(0.6)), allumee = Jouer("banc-tir-essai", r229: true, changer: SceneDuBloc(0.6));
        Assert.Single(eteinte.De("but"));
        Assert.Equal(eteinte.Empreinte, allumee.Empreinte);
        Partie dedans = Jouer("banc-tir-essai", r229: true, changer: SceneDuBloc(0.45));
        Assert.Empty(dedans.De("but"));
        Assert.Single(dedans.De("arret"));
    }

    [Fact(DisplayName = "R229, le réglage : « gardien.part_bloc » à 0 (aucun bloc) : allumée rejoue la partie éteinte ; à 0,5 (la valeur de gardien.part_envergure, 0,95 m) : le ballon à 0,6 m de l'axe est arrêté")]
    public void LeReglageDuBloc()
    {
        Partie eteinte = Jouer("banc-tir-essai", changer: SceneDuBloc(0.2));
        Partie a0 = Jouer("banc-tir-essai", r229: true, changer: AvecLesReglages(SceneDuBloc(0.2), ("gardien.part_bloc", 0.0)));
        Assert.Equal(eteinte.Empreinte, a0.Empreinte);
        Partie a05 = Jouer("banc-tir-essai", r229: true, changer: AvecLesReglages(SceneDuBloc(0.6), ("gardien.part_bloc", 0.5)));
        Assert.Empty(a05.De("but"));
        Assert.Single(a05.De("arret"));
    }

    // ------------------------------------------------------------------ R230 : les tirs de loin du porteur libre

    [Theory(DisplayName = "R230, la chance de tenter (calcul de tête) : probabilité × (0,5 + n(tir)) × (1 + part × (s du curseur + s de la consigne)), bornée de 0 à 1")]
    // Tir moyen, rôle et consigne neutres : la probabilité elle-même.
    [InlineData(0.08, 0.25, 0.5, 0.0, 0.0, 0.08)]
    // Tir 100 : 0,08 × 1,5 ; tir 0 : 0,08 × 0,5.
    [InlineData(0.08, 0.25, 1.0, 0.0, 0.0, 0.12)]
    [InlineData(0.08, 0.25, 0.0, 0.0, 0.0, 0.04)]
    // Les deux réglages de l'éditeur au cran extrême, dans le même sens : 1 ± 0,25 × 2.
    [InlineData(0.08, 0.25, 0.5, 1.0, 1.0, 0.12)]
    [InlineData(0.08, 0.25, 0.5, -1.0, -1.0, 0.04)]
    // Un seul des deux : 1 ± 0,25.
    [InlineData(0.08, 0.25, 0.5, 0.0, 1.0, 0.10)]
    // Bornée : plus de 1 devient 1 ; la part à 0 : les réglages ne pèsent plus.
    [InlineData(0.9, 0.5, 1.0, 1.0, 1.0, 1.0)]
    [InlineData(0.08, 0.0, 0.5, 1.0, 1.0, 0.08)]
    public void LaChanceDeTenter(double probabilite, double part, double nTir, double sCran, double sConsigne, double attendue) =>
        Proche(attendue, DecisionDesJoueurs.ChanceDuTirDeLoin(probabilite, part, nTir, sCran, sConsigne), 1e-12);

    [Fact(DisplayName = "R230, le porteur libre à 30 m tire : éteinte, A7 (30 m, seul) ne tire pas ; allumée avec « tir_loin.probabilite » à 1, il tire à sa première décision, repli « oui » ; même graine")]
    public void LePorteurLibreTire()
    {
        Action<JsonObject> scene = AvecLesReglages(SceneDeLoin(75), ("tir_loin.probabilite", 1.0));
        Partie eteinte = Jouer("s18-tirs-de-loin-1", changer: scene), allumee = Jouer("s18-tirs-de-loin-1", r230: true, changer: scene);
        Assert.Empty(eteinte.TirsDeA);
        Assert.Single(allumee.TirsDeA);
        Evenement tir = allumee.TirsDeA[0];
        Assert.Equal("oui", tir.ChampPropre("repli")!.EnTexte());
        // La première décision du porteur est au pas 3 (S18 : « il attend controle.delai, 2 pas ») ; le tir est écrit à son pas.
        Assert.InRange(tir.Pas, 1, 10);
        Assert.NotEqual(eteinte.Empreinte, allumee.Empreinte);
    }

    [Fact(DisplayName = "R230, la chance de tenter à 0, ou la règle éteinte : même empreinte ; à 1, A7 à 20 m (moins que « tir_loin.distance_min », 25 m) ne tire pas plus que sans la règle")]
    public void SansChanceOuTropPres()
    {
        Partie eteinte = Jouer("s18-tirs-de-loin-1", changer: SceneDeLoin(75));
        Partie a0 = Jouer("s18-tirs-de-loin-1", r230: true, changer: AvecLesReglages(SceneDeLoin(75), ("tir_loin.probabilite", 0.0)));
        Assert.Equal(eteinte.Empreinte, a0.Empreinte);
        // À 20 m (85) : la règle ne joue pas, le tir de la scène vient de sa note (R113, R40) : même empreinte qu'éteinte.
        Action<JsonObject> tropPres = AvecLesReglages(SceneDeLoin(85), ("tir_loin.probabilite", 1.0));
        Assert.Equal(Jouer("s18-tirs-de-loin-1", changer: tropPres).Empreinte, Jouer("s18-tirs-de-loin-1", r230: true, changer: tropPres).Empreinte);
    }

    [Fact(DisplayName = "R230, le porteur sous pression ne tire pas : B9 à 2 m de A7 (« pression.rayon » 4 m, pression > 0) : même empreinte qu'éteinte, probabilité à 1")]
    public void SousPressionRienNeChange()
    {
        Action<JsonObject> scene = AvecLesReglages(SceneDeLoin(75, o =>
        {
            // S18 n'a que A7 et B1 : B9 est ajouté, figé à 2 m devant A7.
            o["joueurs"]!.AsArray().Add(JsonNode.Parse("{\"equipe\":\"B\",\"numero\":9,\"statut\":\"fige\",\"position\":[77,0],\"poste\":null,\"vitesse\":[0,0],\"cible\":null,\"allure\":null,\"geste\":null,\"attributs\":{}}"));
        }), ("tir_loin.probabilite", 1.0));
        Assert.Equal(Jouer("s18-tirs-de-loin-1", changer: scene).Empreinte, Jouer("s18-tirs-de-loin-1", r230: true, changer: scene).Empreinte);
    }

    [Fact(DisplayName = "R230, la consigne tirs_de_loin et le curseur du rôle ont leur mécanisme : « tir_loin.probabilite » 0,5, « part_reglage » 0,5, tir moyen : au cran 5 de la consigne la chance est de 0,75, au cran 3 de 0,5, au cran 1 de 0,25 ; sur une même graine, le tirage décide, pas la consigne seule")]
    public void LaConsigneChangeLaChance()
    {
        // La chance se lit sur la fonction ; le tirage de la scène (graine 1) est le même aux trois crans (aucun autre tirage ne diffère
        // avant la décision) : il est tombé sous 0,75 et 0,5 mais pas sous 0,25 si la consigne change ce que fait A7.
        Assert.Equal(0.75, DecisionDesJoueurs.ChanceDuTirDeLoin(0.5, 0.5, 0.5, 0.0, 1.0), 12);
        Assert.Equal(0.5, DecisionDesJoueurs.ChanceDuTirDeLoin(0.5, 0.5, 0.5, 0.0, 0.0), 12);
        Assert.Equal(0.25, DecisionDesJoueurs.ChanceDuTirDeLoin(0.5, 0.5, 0.5, 0.0, -1.0), 12);
        Partie[] parties = new[] { "s18-tirs-de-loin-5", "s18-tirs-de-loin-1" }
            .Select(s => Jouer(s, r230: true, graine: GraineDeLaConsigne, changer: AvecLesReglages(SceneDeLoin(75), ("tir_loin.probabilite", 0.5), ("tir_loin.part_reglage", 0.5)))).ToArray();
        Assert.Single(parties[0].TirsDeA);
        Assert.Empty(parties[1].TirsDeA);
    }

    /// <summary>Une graine où le premier tirage du porteur tombe entre 0,25 et 0,75 (trouvée en rejouant la scène).</summary>
    private const long GraineDeLaConsigne = 1;

    // ------------------------------------------------------------------ les interrupteurs et les réglages

    [Fact(DisplayName = "R229 et R230, les interrupteurs : éteints par défaut dans le moteur ; les clés « r229-gardien-de-pres » et « r230-tirs-de-loin » du balayage n'allument chacune que la sienne ; le plan « lot-26 » existe ; les quatre réglages du lot")]
    public void Interrupteurs_()
    {
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Assert.False(m.AvecGardienQuiBloque);
        Assert.False(m.AvecTirsDeLoin);
        Interrupteurs.Appliquer(m, new[] { "r229-gardien-de-pres" });
        Assert.True(m.AvecGardienQuiBloque);
        Assert.False(m.AvecTirsDeLoin);
        var n = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Interrupteurs.Appliquer(n, new[] { "r230-tirs-de-loin" });
        Assert.True(n.AvecTirsDeLoin);
        Assert.False(n.AvecGardienQuiBloque);
        Assert.False(n.AvecDegagementDePremiere);
        Assert.False(n.AvecTaclesMesures);
        Assert.False(n.AvecFautesDeContact);
        Assert.Contains("lot-26", Plans.Noms);
        Assert.Equal(new InterrupteursDuLot26(false, false), InterrupteursDuLot26.Eteints);
        Assert.Equal(new[] { "gardien.part_bloc" }, InterrupteursDuLot26.ReglagesLusParLeModele);
        Assert.Equal(new[] { "tir_loin.distance_min", "tir_loin.probabilite", "tir_loin.part_reglage" }, InterrupteursDuLot26.ReglagesLusParLaDecision);
        Assert.All(InterrupteursDuLot26.ReglagesLusParLeModele.Concat(InterrupteursDuLot26.ReglagesLusParLaDecision), nom => Assert.Contains(nom, NomsDesReglages.Tous));
    }

    [Fact(DisplayName = "R229 et R230, les valeurs de départ dans le fichier de réglages : « gardien.part_bloc » 0,25, « tir_loin.distance_min » 25, « tir_loin.part_reglage » 0,25 ; « tir_loin.probabilite » dans l'intervalle de 0 à 1")]
    public void LesValeursDuFichier()
    {
        var donnees = new DonneesDuJeu(Depot.Racine);
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        var reglages = new LecteurDeReglages(CommandeSituation.Entree(donnees, m, donnees.LireSituation("s31"), 1).ReglagesMoteur);
        Assert.Equal(0.25, reglages.Demander("gardien.part_bloc"));
        Assert.Equal(25.0, reglages.Demander("tir_loin.distance_min"));
        Assert.Equal(0.25, reglages.Demander("tir_loin.part_reglage"));
        Assert.InRange(reglages.Demander("tir_loin.probabilite"), 0.0, 1.0);
    }

    [Theory(DisplayName = "R229 et R230, les réglages : un bloc plus large que les bras, une distance négative, une chance ou une part hors de leur plage arrêtent le match avant de jouer, en français, en nommant la clé")]
    [InlineData("gardien.part_bloc", -0.1)]
    [InlineData("gardien.part_bloc", 0.6)]
    [InlineData("tir_loin.distance_min", -1.0)]
    [InlineData("tir_loin.probabilite", -0.1)]
    [InlineData("tir_loin.probabilite", 1.5)]
    [InlineData("tir_loin.part_reglage", -0.1)]
    [InlineData("tir_loin.part_reglage", 0.6)]
    public void ReglageRefuse(string nom, double valeur)
    {
        ErreurDEntree e = Assert.Throws<ErreurDEntree>(() => Jouer("s31", changer: o => o["reglages"] = new JsonObject { [nom] = valeur }));
        Assert.Contains(nom, e.Message);
        Assert.Contains("donnees/reglages/agents.json", e.Message);
    }
}
