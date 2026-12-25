using System.Text.Json.Nodes;
using Jeu.Commande;
using Jeu.Commande.Balayage;
using Jeu.Commande.Commandes;
using Jeu.Donnees;
using Jeu.Lot;
using Jeu.Match.Agents;
using Jeu.Match.Agents.Etat;
using Jeu.Match.Agents.Physique;
using Jeu.Match.Contrat;
using Xunit;

namespace Jeu.Tests.Agents;

/// <summary>
/// Lot 20 « disputer la réception dans la surface » (R221 ; LaReceptionDisputeeDansLaSurface.cs). Les scènes sont montées
/// à partir de « s125 », comme celles du lot 19 (le lot n'a ni fichier de situation ni clé « regles_allumees » :
/// l'interrupteur s'allume par le moteur). Base commune, repère de A qui attaque vers u = 105 (le but de B est en
/// (105 ; 0), sa surface va de u = 88,5 à 105, |v| ≤ 20,16) : A7, en (80 ; 10), passe au sol sans erreur à A9 au premier
/// pas, puis reste figé ; A9, libre, est dans la surface de B en (96 ; 2) ; B4, libre, est près de lui ; B6, libre, est
/// près du passeur (c'est lui que R75 désigne) ; le gardien B1 est figé en (103 ; 0).
///
/// D'OÙ VIENNENT LES NOMBRES : la formule se calcule de tête (elle est écrite dans le test) ; les scènes comparent la même
/// graine, règle allumée et éteinte. Aucun test ne porte sur un taux à atteindre.
/// </summary>
public class TestsDuLot20
{
    private sealed record Partie(List<LigneDuJournal> Lignes, SortedDictionary<long, PhotoDeLInstant> Photos)
    {
        public string Empreinte => ((Fin)Lignes[^1]).Empreinte;
        public Evenement Passe => Lignes.OfType<Evenement>().First(e => e.Genre == "passe" && e.Equipe == "A" && e.Joueur == 7);
        public Evenement? ControleDe(string equipe, int numero) => Lignes.OfType<Evenement>().FirstOrDefault(e => e.Genre == "controle" && e.Equipe == equipe && e.Joueur == numero);
        public string MotifDe(long pas, string equipe, int numero) => Photos[pas].Joueurs.Single(j => j.Equipe == equipe && j.Numero == numero).Motif!;
    }

    private static Partie Jouer(Action<JsonObject> changer, bool avecR221, bool avecR220 = true, long graine = 1)
    {
        string racine = Depot.CopieDesDonnees();
        try
        {
            string chemin = Path.Combine(racine, "donnees", "situations", "s125.json");
            JsonObject o = JsonNode.Parse(File.ReadAllText(chemin))!.AsObject();
            changer(o);
            File.WriteAllText(chemin, o.ToJsonString());
            var donnees = new DonneesDuJeu(racine);
            var photos = new SortedDictionary<long, PhotoDeLInstant>();
            var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus, null, p => { photos[p.Pas] = p; return null!; })
            {
                AvecGardeSerree = avecR220, AvecReceptionDisputeeSurface = avecR221,
            };
            EntreeDuMatch entree = CommandeSituation.Entree(donnees, m, donnees.LireSituation("s125"), graine);
            return new Partie(JournalDuMatch.Jouer(m, entree).Select(l => l.Ligne).ToList(), photos);
        }
        finally
        {
            // Une copie des données par partie jouée : effacée aussitôt (consigne : ne rien laisser dans /tmp).
            try { Directory.Delete(racine, recursive: true); } catch (IOException) { }
        }
    }

    private static JsonObject JoueurDuFichier(JsonObject situation, string equipe, int numero) =>
        situation["joueurs"]!.AsArray().Select(j => j!.AsObject()).Single(j => (string)j["equipe"]! == equipe && (int)j["numero"]! == numero);

    private static void Placer(JsonObject situation, string equipe, int numero, double u, double v, string statut)
    {
        JsonObject j = JoueurDuFichier(situation, equipe, numero);
        j["position"] = new JsonArray(u, v);
        j["statut"] = statut;
    }

    private static void Ajouter(JsonObject situation, string equipe, int numero, double u, double v, string statut)
    {
        JsonObject copie = JsonNode.Parse(JoueurDuFichier(situation, "A", 9).ToJsonString())!.AsObject();
        copie["equipe"] = equipe;
        copie["numero"] = numero;
        copie["position"] = new JsonArray(u, v);
        copie["statut"] = statut;
        copie["geste"] = null;
        situation["joueurs"]!.AsArray().Add(copie);
    }

    /// <summary>
    /// La base commune : A7 en (80 ; 10) passe au sol, sans erreur, à A9 (libre, en (a9u ; a9v)) au premier pas ; B6 libre à
    /// 3 m du passeur, côté but ; B4 libre en (b4u ; b4v).
    /// </summary>
    private static Action<JsonObject> Scene(double b4u, double b4v, double a9u = 96, double a9v = 2, Action<JsonObject>? enPlus = null) => o =>
    {
        o["duree"] = 40;
        Placer(o, "A", 7, 80, 10, "force_puis_fige");
        JoueurDuFichier(o, "A", 7)["geste"] = JsonNode.Parse(
            "{\"nom\": \"PASSER\", \"parametres\": {\"point_vise\": [" + a9u.ToString(System.Globalization.CultureInfo.InvariantCulture) + ", "
            + a9v.ToString(System.Globalization.CultureInfo.InvariantCulture) + "], \"partenaire\": 9, \"trajectoire\": \"sol\", \"vitesse\": null}, \"erreur\": \"sans_erreur\", \"tirages\": null}");
        Placer(o, "A", 9, a9u, a9v, "libre");
        Placer(o, "B", 4, b4u, b4v, "libre");
        Ajouter(o, "B", 6, 79, 13, "libre");
        enPlus?.Invoke(o);
    };

    private static string Champ(Evenement e, string nom) => e.ChampPropre(nom)?.EnJson().Trim('"') ?? "";

    private static double Nombre(Evenement e, string nom) => double.Parse(Champ(e, nom), System.Globalization.CultureInfo.InvariantCulture);

    private static PhysiqueDuPas PhysiqueDuDepot()
    {
        var donnees = new DonneesDuJeu(Depot.Racine);
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        return new PhysiqueDuPas(new LecteurDeReglages(CommandeSituation.Entree(donnees, m, donnees.LireSituation("s125"), 1).ReglagesMoteur));
    }

    // ------------------------------------------------------------------ la formule

    [Fact(DisplayName = "R221, la formule : une chance de rater de plus, indépendante ; q' = 1 − (1 − q) × (1 − C) ; la cause devient « dispute » quand C dépasse le geste et la surprise ; q' reste sous 1 − « bornes.probabilite_min »")]
    public void Formule()
    {
        PhysiqueDuPas p = PhysiqueDuDepot();
        // Un contrôle facile : ballon au sol, lent, joueur libre et prêt, attribut 50 : q = « controle.rate_base » = 0,005.
        PhysiqueDuPas.ChanceDeRater facile = p.ChanceDeRaterUnControle(5.0, 0.0, 0.0, 0.0, 50.0);
        Assert.Equal(0.005, facile.Q, 9);
        // C = 0,5 (un duel à chances égales) : 1 − 0,995 × 0,5 = 0,5025.
        PhysiqueDuPas.ChanceDeRater dispute = p.AvecLaDispute(facile, 0.5);
        Assert.Equal(0.5025, dispute.Q, 9);
        Assert.Equal(PhysiqueDuPas.CauseDispute, dispute.Cause);
        // Le reste de R59 n'est pas réécrit.
        Assert.Equal((facile.QGeste, facile.Surprise, facile.H, facile.V, facile.P), (dispute.QGeste, dispute.Surprise, dispute.H, dispute.V, dispute.P));
        // C = 0 : rien ne change, ni q ni la cause.
        Assert.Equal(facile, p.AvecLaDispute(facile, 0.0));
        // Une dispute plus petite que la part du geste ne prend pas la cause.
        Assert.Equal(facile.Cause, p.AvecLaDispute(facile, 0.001).Cause);
        // C = 1 : plafonnée, jamais 1.
        Assert.True(p.AvecLaDispute(facile, 1.0).Q < 1.0);
        // Plus de dispute, jamais moins de ratés.
        Assert.True(p.AvecLaDispute(facile, 0.6).Q > dispute.Q);
    }

    // ------------------------------------------------------------------ les scènes

    [Fact(DisplayName = "R221, le garde placé côté but (B4 à 1,5 m derrière A9) : il part au ballon dès le premier pas qui suit la frappe (motif « interception » au pas 2 ; éteinte, « marquage ») ; il reste à « tacle.distance » de A9, dont le contrôle devient un duel : cause « dispute », chance de rater entre 0,30 et 0,45 (éteinte : moins de 0,02) ; la passe reste « recue » (R60)")]
    public void LeGardeDisputeLeControle()
    {
        Partie eteinte = Jouer(Scene(97.5, 2), avecR221: false), allumee = Jouer(Scene(97.5, 2), avecR221: true);
        Assert.Equal("marquage", eteinte.MotifDe(1, "B", 4));
        Assert.Equal("marquage", allumee.MotifDe(1, "B", 4));
        Assert.Equal("marquage", eteinte.MotifDe(2, "B", 4));
        Assert.Equal("interception", allumee.MotifDe(2, "B", 4));
        // Il y court jusqu'au contact (le pas d'avant le contrôle de A9).
        Evenement controle = allumee.ControleDe("A", 9)!;
        for (long pas = 2; pas < controle.Pas; pas++) Assert.Equal("interception", allumee.MotifDe(pas, "B", 4));
        // Le contrôle : A9 est le visé, B4 est derrière lui (« de dos » : 0,50 − 0,15 = 0,35, plus au plus 0,10 s'il court plus
        // vite que lui), « part_duel » vaut 1 : C entre 0,25 et 0,45 ; q' = 1 − (1 − q) × (1 − C), q de l'ordre de 0,01.
        Assert.Equal(("true", "dispute", "recue"), (Champ(controle, "vise"), Champ(controle, "cause"), allumee.Passe.Issue));
        Assert.InRange(Nombre(controle, "chance_rate"), 0.30, 0.45);
        Evenement sans = eteinte.ControleDe("A", 9)!;
        Assert.Equal(("true", "pression", "recue"), (Champ(sans, "vise"), Champ(sans, "cause"), eteinte.Passe.Issue));
        Assert.InRange(Nombre(sans, "chance_rate"), 0.0, 0.02);
        Assert.NotEqual(eteinte.Empreinte, allumee.Empreinte);
    }

    [Fact(DisplayName = "R221, « part_duel » à 0 : le garde part quand même au ballon, mais il ne gêne plus le contrôle (cause et chance de R59)")]
    public void PartDuDuelNulle()
    {
        Partie p = Jouer(Scene(97.5, 2, enPlus: o => o["reglages"] = new JsonObject { ["reception_surface.part_duel"] = 0 }), avecR221: true);
        Assert.Equal("interception", p.MotifDe(2, "B", 4));
        Evenement controle = p.ControleDe("A", 9)!;
        Assert.Equal("pression", Champ(controle, "cause"));
        Assert.InRange(Nombre(controle, "chance_rate"), 0.0, 0.02);
    }

    [Fact(DisplayName = "R221, le garde placé côté ballon (B4 à 1,8 m de A9, vers le passeur) : sans réaction à attendre ni surprise, il coupe la passe avant A9 (« interceptee », touchée par B4) ; éteinte, le ballon arrive à A9")]
    public void LeGardeCoupeLaPasse()
    {
        Partie eteinte = Jouer(Scene(95, 3.5), avecR221: false), allumee = Jouer(Scene(95, 3.5), avecR221: true);
        Assert.Equal("interception", allumee.MotifDe(2, "B", 4));
        Assert.Equal("interceptee", allumee.Passe.Issue);
        Assert.Contains("\"numero\":4", Champ(allumee.Passe, "touche_par"));
        Assert.Contains("\"equipe\":\"B\"", Champ(allumee.Passe, "touche_par"));
        Evenement prise = allumee.ControleDe("B", 4)!;
        // Ni surpris (R58) ni mal préparé (R59, cause 4) : la surprise écrite est nulle.
        Assert.Equal(("interception", "0.0000"), (Champ(prise, "nature"), Champ(prise, "surprise")));
        Assert.Contains("\"equipe\":\"A\"", Champ(eteinte.Passe, "touche_par"));
        Assert.Contains("\"numero\":9", Champ(eteinte.Passe, "touche_par"));
    }

    [Fact(DisplayName = "R221, sans garde serrée (R220 éteinte) : à défaut de garde, le défenseur le plus proche à 4 m ou moins dispute (B4 à 1,5 m : « interception » au pas 2)")]
    public void ADefautLePlusProche()
    {
        Partie eteinte = Jouer(Scene(97.5, 2), avecR221: false, avecR220: false), allumee = Jouer(Scene(97.5, 2), avecR221: true, avecR220: false);
        Assert.NotEqual("interception", eteinte.MotifDe(2, "B", 4));
        Assert.Equal("interception", allumee.MotifDe(2, "B", 4));
    }

    [Fact(DisplayName = "R221, le garde d'abord : B5, qui garde A10 (à 0,8 m de lui), est plus près de A9 (1,2 m) que B4, le garde de A9 (1,5 m) ; c'est B4, le garde, qui dispute la passe vers A9")]
    public void LeGardeAvantLePlusProche()
    {
        // A10, figé en (96 ; 4), à 2 m de A9 ; B5 entre les deux, en (96 ; 3,2). R220 fait les paires de la plus courte à la
        // plus longue : B5 – A10 (0,8 m) d'abord, puis B4 – A9 (1,5 m).
        Action<JsonObject> scene = Scene(97.5, 2, enPlus: o =>
        {
            Ajouter(o, "A", 10, 96, 4, "fige");
            Ajouter(o, "B", 5, 96, 3.2, "libre");
        });
        Partie p = Jouer(scene, avecR221: true);
        Assert.Equal(("marquage", "marquage"), (p.MotifDe(1, "B", 4), p.MotifDe(1, "B", 5)));
        Assert.Equal("interception", p.MotifDe(2, "B", 4));
        Assert.NotEqual("interception", p.MotifDe(2, "B", 5));
        // Sans garde serrée (R220 éteinte), plus de garde : c'est le plus proche, B5, qui dispute.
        Partie sansGarde = Jouer(scene, avecR221: true, avecR220: false);
        Assert.Equal("interception", sansGarde.MotifDe(2, "B", 5));
        Assert.NotEqual("interception", sansGarde.MotifDe(2, "B", 4));
    }

    [Fact(DisplayName = "R221, la distance du défenseur : B4 à 4,5 m de A9, personne ne dispute (même empreinte qu'éteinte) ; « reception_surface.distance_defenseur » à 5, il dispute")]
    public void DistanceDuDefenseur()
    {
        Assert.Equal(Jouer(Scene(100.5, 2), avecR221: false).Empreinte, Jouer(Scene(100.5, 2), avecR221: true).Empreinte);
        Action<JsonObject> plusLoin = Scene(100.5, 2, enPlus: o => o["reglages"] = new JsonObject { ["reception_surface.distance_defenseur"] = 5 });
        Partie p = Jouer(plusLoin, avecR221: true);
        Assert.Equal("interception", p.MotifDe(2, "B", 4));
        Assert.NotEqual(Jouer(plusLoin, avecR221: false).Empreinte, p.Empreinte);
    }

    [Fact(DisplayName = "R221, la portée : A9 à 6,5 m de la surface (en (82 ; 2)), sa réception n'est pas disputée (même empreinte qu'éteinte) ; « reception_surface.portee » à 7, elle l'est")]
    public void Portee()
    {
        // La surface de B commence à u = 88,5 : (82 ; 2) est à 6,5 m d'elle, plus que les 5 m de la portée, moins que les 8 m de la garde (R220).
        Assert.Equal(Jouer(Scene(83.5, 2, a9u: 82, a9v: 2), avecR221: false).Empreinte, Jouer(Scene(83.5, 2, a9u: 82, a9v: 2), avecR221: true).Empreinte);
        Action<JsonObject> large = Scene(83.5, 2, a9u: 82, a9v: 2, enPlus: o => o["reglages"] = new JsonObject { ["reception_surface.portee"] = 7 });
        Partie p = Jouer(large, avecR221: true);
        Assert.Equal("interception", p.MotifDe(2, "B", 4));
        Assert.NotEqual(Jouer(large, avecR221: false).Empreinte, p.Empreinte);
    }

    [Fact(DisplayName = "R221, la passe lobée : le garde part aussi dès le premier pas qui suit la frappe (« interception » au pas 2) ; éteinte, il attend sa réaction")]
    public void PasseLobee()
    {
        Action<JsonObject> lobee = Scene(97.5, 2, enPlus: o => JoueurDuFichier(o, "A", 7)["geste"]!["parametres"]!["trajectoire"] = "lobee");
        Partie eteinte = Jouer(lobee, avecR221: false), allumee = Jouer(lobee, avecR221: true);
        Assert.Equal("lobee", Champ(allumee.Passe, "trajectoire"));
        Assert.Equal("interception", allumee.MotifDe(2, "B", 4));
        Assert.NotEqual("interception", eteinte.MotifDe(2, "B", 4));
    }

    // ------------------------------------------------------------------ l'interrupteur et les réglages

    [Fact(DisplayName = "R221, l'interrupteur : éteint par défaut dans le moteur ; la clé « r221-reception-disputee-surface » du balayage n'allume que lui ; le plan « lot-20 » joue la candidate avec R220, puis la même avec R221")]
    public void Interrupteur()
    {
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Assert.False(m.AvecReceptionDisputeeSurface);
        Interrupteurs.Appliquer(m, new[] { "r221-reception-disputee-surface" });
        Assert.True(m.AvecReceptionDisputeeSurface);
        Assert.False(m.AvecGardeSerree);
        Assert.False(m.AvecReceptionDisputee);
        Assert.False(m.AvecValeurDuCentre);
        Assert.False(m.AvecPasseQuiEtire);
        Assert.False(m.AvecLot16);
        Assert.False(m.AvecDefenseCollective);
        Assert.Contains("lot-20", Plans.Noms);
        Assert.False(InterrupteursDuLot20.Eteints.ReceptionDisputeeSurface);
        Assert.Equal(new[] { "reception_surface.portee", "reception_surface.distance_defenseur", "reception_surface.part_duel" }, InterrupteursDuLot20.ReglagesLus);
    }

    [Theory(DisplayName = "R221, les réglages : une valeur négative de « reception_surface.* », ou une « part_duel » de plus de 1, arrête le match avant de jouer, en français, en nommant la clé")]
    [InlineData("reception_surface.portee", -1.0)]
    [InlineData("reception_surface.distance_defenseur", -1.0)]
    [InlineData("reception_surface.part_duel", -0.1)]
    [InlineData("reception_surface.part_duel", 1.5)]
    public void ReglageRefuse(string nom, double valeur)
    {
        Action<JsonObject> scene = Scene(97.5, 2, enPlus: o => o["reglages"] = new JsonObject { [nom] = valeur });
        ErreurDEntree e = Assert.Throws<ErreurDEntree>(() => Jouer(scene, avecR221: false));
        Assert.Contains(nom, e.Message);
        Assert.Contains("donnees/reglages/agents.json", e.Message);
    }
}
