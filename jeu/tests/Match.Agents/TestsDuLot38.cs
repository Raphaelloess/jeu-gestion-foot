using System.Globalization;
using System.Text.Json.Nodes;
using Jeu.Commande;
using Jeu.Commande.Balayage;
using Jeu.Commande.Commandes;
using Jeu.Match.Agents.Decision;
using Jeu.Donnees;
using Jeu.Lot;
using Jeu.Match.Agents;
using Jeu.Match.Agents.Etat;
using Jeu.Match.Contrat;
using Jeu.Noyau;
using Xunit;

namespace Jeu.Tests.Agents;

/// <summary>
/// Lot 38 « le tireur a un geste » (R248 : Physique/LeGesteDeFrappe.cs, lue dans TirEtGardien.cs). Le lot n'a ni fichier de situation ni clé
/// « regles_allumees » : l'interrupteur s'allume par le moteur, et la scène est celle de R230 (« s18-tirs-de-loin-1 » : A7 seul porteur en (u ; 0),
/// B1 gardien en place), retouchée dans une copie des données effacée aussitôt. A7 est à 30 m du but (u = 75), « tir_loin.probabilite » à 1 :
/// R230 le fait tirer à sa première décision ; le tir part alors de ses pieds. Les valeurs attendues viennent de la géométrie et du réglage « tir.geste »
/// écrits dans chaque test (le ballon part exactement « tir.geste » pas plus tard), pas d'un résultat de match.
/// </summary>
public class TestsDuLot38
{
    private sealed record Partie(List<LigneDuJournal> Lignes)
    {
        public string Empreinte => ((Fin)Lignes[^1]).Empreinte;
        public Evenement[] De(string genre) => Lignes.OfType<Evenement>().Where(e => e.Genre == genre).OrderBy(e => e.Pas).ToArray();
        public Evenement? Tir => De("tir").Where(e => e.Equipe == "A").FirstOrDefault();
        public Trame? Trame(long pas) => Lignes.OfType<Trame>().FirstOrDefault(t => t.Pas == pas);
        public long PasFin => (long)Tir!.ChampPropre("pas_fin")!.EnReel();
    }

    private static string Pt(double v) => v.ToString(CultureInfo.InvariantCulture);

    private static Partie Jouer(bool r248, Action<JsonObject>? changer = null, long graine = 1, string situation = "s18-tirs-de-loin-1", bool r230 = true)
    {
        string racine = Depot.CopieDesDonnees();
        try
        {
            string chemin = Path.Combine(racine, "donnees", "situations", situation + ".json");
            JsonObject o = JsonNode.Parse(File.ReadAllText(chemin))!.AsObject();
            changer?.Invoke(o);
            File.WriteAllText(chemin, o.ToJsonString());
            var donnees = new DonneesDuJeu(racine);
            var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus) { AvecTirsDeLoin = r230, AvecGesteDeFrappe = r248 };
            EntreeDuMatch entree = CommandeSituation.Entree(donnees, m, donnees.LireSituation(situation), graine);
            return new Partie(JournalDuMatch.Jouer(m, entree).Select(l => l.Ligne).ToList());
        }
        finally
        {
            try { Directory.Delete(racine, recursive: true); } catch (IOException) { }
        }
    }

    private static JsonObject JoueurDuFichier(JsonObject situation, string equipe, int numero) =>
        situation["joueurs"]!.AsArray().Select(j => j!.AsObject()).Single(j => (string)j["equipe"]! == equipe && (int)j["numero"]! == numero);

    /// <summary>La scène : A7 en (75 ; 0), « tir_loin.probabilite » à 1, « tir.geste » au besoin, puis des B « libre » aux places données (ils courent comme dans un match).</summary>
    private static Action<JsonObject> Scene(double? geste = null, params (int Numero, double U, double V)[] defenseurs) => o =>
    {
        JoueurDuFichier(o, "A", 7)["position"] = new JsonArray(75, 0);
        foreach ((int numero, double u, double v) in defenseurs)
            o["joueurs"]!.AsArray().Add(JsonNode.Parse($"{{\"equipe\":\"B\",\"numero\":{numero},\"statut\":\"libre\",\"position\":[{Pt(u)},{Pt(v)}],\"poste\":null,\"vitesse\":[0,0],\"cible\":null,\"allure\":null,\"geste\":null,\"attributs\":{{}}}}"));
        var r = new JsonObject { ["tir_loin.probabilite"] = 1.0 };
        if (geste != null) r["tir.geste"] = geste.Value;
        o["reglages"] = r;
    };

    private static Action<JsonObject> Longue(Action<JsonObject> scene) => o => { scene(o); o["duree"] = 100; };

    private static (long X, long Y) Ballon(Partie p, long pas) => (p.Trame(pas)!.Ballon.Position.X, p.Trame(pas)!.Ballon.Position.Y);

    [Fact(DisplayName = "R248, le geste : A7 libre à 30 m tire au pas 2 ; éteinte le ballon part à ce pas, allumée (« tir.geste » = 2) il reste à ses pieds (22,50 ; 0) aux pas 2 et 3 puis suit la même route deux pas plus tard : même issue, même trajectoire, fin du tir deux pas après")]
    public void LeGesteRetardeLaSortieDuBallon()
    {
        Partie eteinte = Jouer(false, Longue(Scene()));
        Partie allumee = Jouer(true, Longue(Scene()));
        long pas = eteinte.Tir!.Pas;
        Assert.Equal(2, pas);
        Assert.Equal(pas, allumee.Tir!.Pas);
        Assert.Equal(eteinte.Tir.Issue, allumee.Tir.Issue);
        Assert.Equal(eteinte.Tir.ChampPropre("franchit")!.EnJson(), allumee.Tir.ChampPropre("franchit")!.EnJson());
        Assert.Equal(eteinte.PasFin + 2, allumee.PasFin);
        // Éteinte : le ballon est parti au pas de la décision.
        Assert.NotEqual((2250L, 0L), Ballon(eteinte, pas));
        // Allumée : il reste en place aux pas 2 et 3, puis il est où l'éteinte l'avait deux pas plus tôt.
        Assert.Equal((2250L, 0L), Ballon(allumee, pas));
        Assert.Equal((2250L, 0L), Ballon(allumee, pas + 1));
        Assert.Equal(Ballon(eteinte, pas), Ballon(allumee, pas + 2));
        Assert.Equal(Ballon(eteinte, pas + 3), Ballon(allumee, pas + 5));
    }

    [Fact(DisplayName = "R248, le réglage : avec « tir.geste » = 4 le ballon reste quatre pas aux pieds du tireur et la fin du tir est quatre pas plus tard ; avec 0 la partie est exactement celle de la règle éteinte (même empreinte)")]
    public void LeReglageDuGeste()
    {
        Partie eteinte = Jouer(false, Longue(Scene()));
        Partie quatre = Jouer(true, Longue(Scene(4.0)));
        Assert.Equal(eteinte.PasFin + 4, quatre.PasFin);
        Assert.Equal((2250L, 0L), Ballon(quatre, 5));
        Assert.NotEqual((2250L, 0L), Ballon(quatre, 6));
        Partie zero = Jouer(true, Longue(Scene(0.0)));
        Assert.Equal(eteinte.Empreinte, zero.Empreinte);
    }

    [Fact(DisplayName = "R248, le défenseur qui ferme : A7 tire (graine 3) avec B4 libre en (80 ; −1,5) : éteinte le tir passe (non cadré) ; allumée B4, qui a couru pendant le geste, le contre (issue « contre », contre_par B4) ; avec « tir.geste » = 0 le tir passe comme éteinte")]
    public void LeDefenseurQuiFermeContreLeTir()
    {
        Action<JsonObject> scene(double? geste) => Longue(Scene(geste, (4, 80.0, -1.5)));
        Partie eteinte = Jouer(false, scene(null), 3);
        Partie allumee = Jouer(true, scene(null), 3);
        Partie zero = Jouer(true, scene(0.0), 3);
        Assert.Equal(eteinte.Tir!.Pas, allumee.Tir!.Pas);
        Assert.Equal("non_cadre", eteinte.Tir.Issue);
        Assert.Equal("contre", allumee.Tir.Issue);
        Valeur contreur = allumee.Tir.ChampPropre("contre_par")!;
        Assert.Equal(("B", 4.0), (contreur.Chercher("equipe")!.EnTexte(), contreur.Chercher("numero")!.EnReel()));
        Assert.Equal(eteinte.Empreinte, zero.Empreinte);
        Assert.NotEqual(eteinte.Empreinte, allumee.Empreinte);
    }

    [Fact(DisplayName = "R248, le penalty n'a pas de geste : la scène S153 (penalty en (94 ; 0)) jouée règle allumée a la même empreinte que règle éteinte, et la frappe est au pas qui suit la remise")]
    public void LePenaltyNAPasDeGeste()
    {
        Action<JsonObject> longue = o => o["duree"] = 100;
        Partie eteinte = Jouer(false, longue, 1, "s153", false);
        Partie allumee = Jouer(true, longue, 1, "s153", false);
        Evenement remise = eteinte.De("remise_en_jeu").First(e => e.ChampPropre("sorte")!.EnTexte() == "penalty");
        Assert.Equal(remise.Pas + 1, eteinte.De("tir").First().Pas);
        Assert.Equal(eteinte.Empreinte, allumee.Empreinte);
    }

    [Fact(DisplayName = "R248, interrupteur, match : la graine 42 éteinte garde l'empreinte d'avant le lot (6adb.4c65.52ef) et allumée en donne une autre")]
    public void InterrupteurMatchs()
    {
        string Match(bool r248)
        {
            PreparationDuMatch preparation = PreparationDuMatch.Preparer(Depot.Racine, null, null);
            var moteur = (MoteurAgents)preparation.Moteur;
            moteur.AvecGesteDeFrappe = r248;
            return ((Fin)JournalDuMatch.Jouer(moteur, preparation.Entree(42, true)).Select(l => l.Ligne).Last()).Empreinte;
        }
        Assert.Equal("6adb.4c65.52ef", Match(false));
        Assert.NotEqual("6adb.4c65.52ef", Match(true));
    }

    [Fact(DisplayName = "R248, la clé « r248-geste-de-frappe » allume l'interrupteur seul, le plan « lot-38 » existe, l'interrupteur éteint est celui d'avant, et « tir.geste » vaut 2 dans le fichier (lu par la Physique)")]
    public void CleEtPlan()
    {
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Assert.False(m.AvecGesteDeFrappe);
        Interrupteurs.Appliquer(m, new[] { "r248-geste-de-frappe" });
        Assert.True(m.AvecGesteDeFrappe);
        Assert.False(m.AvecTirDeLoinSurfaceEncombree);
        Assert.False(m.AvecInterceptionsManquees);
        Assert.Contains("lot-38", Plans.Noms);
        Assert.Equal(new InterrupteursDuLot38(false), InterrupteursDuLot38.Eteints);
        Assert.Equal(new[] { "tir.geste" }, InterrupteursDuLot38.ReglagesLusParLaPhysique);
        Assert.All(InterrupteursDuLot38.ReglagesLusParLaPhysique, nom => Assert.Contains(nom, NomsDesReglages.Tous));
        var donnees = new DonneesDuJeu(Depot.Racine);
        var lecteur = new LecteurDeReglages(CommandeSituation.Entree(donnees, new MoteurAgents(Moteurs.ReglagesTactiquesNonLus), donnees.LireSituation("s18-tirs-de-loin-1"), 1).ReglagesMoteur);
        Assert.Equal(2.0, lecteur.Demander("tir.geste"), 9);
    }

    [Theory(DisplayName = "R248, la valeur refusée : « tir.geste » négatif, plus grand que 10 ou non entier (1,5) arrête le match avant de jouer, en français, en nommant la clé et le fichier")]
    [InlineData(-1.0)]
    [InlineData(11.0)]
    [InlineData(1.5)]
    public void ValeurRefusee(double valeur)
    {
        ErreurDEntree e = Assert.Throws<ErreurDEntree>(() => Jouer(false, o => o["reglages"] = new JsonObject { ["tir.geste"] = valeur }));
        Assert.Contains("tir.geste", e.Message);
        Assert.Contains("donnees/reglages/agents.json", e.Message);
    }
}
