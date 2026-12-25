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
/// Lot 22 « les centres de l'ailier » (R223 ; LesCentresDeLAilier.cs). Les scènes sont montées à partir de « s125 » (le
/// lot n'a ni fichier de situation ni clé « regles_allumees » : l'interrupteur s'allume par le moteur, comme R218 à R222) ;
/// la valeur du jeu (R140) y est allumée.
/// Base commune, repère de A qui attaque vers u = 105 (le but de B est en (105 ; 0), sa surface commence à u = 88,5) :
/// A7 tient le ballon sur l'aile, en (80 ; 26), libre, et décide ; A9 est figé dans la surface, en (95 ; 4), seul ; B4 est
/// figé en (99 ; −12), plus près de son but que A9 (A9 n'est pas hors-jeu) et à 16,5 m de lui ; le gardien B1 est figé en
/// (103 ; 0). Trois défenseurs figés à 4,5 m de A7 ferment ses conduites sans le presser (« pression.rayon » : 4 m) : B5
/// vers le but, B6 vers l'axe, B8 le long de la touche. Sans eux, A7 seul devant le but garde le ballon et avance.
/// A7 attend parfois une décision (son attente vaut la passe, R144) : les tests lisent la décision du pas de la frappe.
///
/// D'OÙ VIENNENT LES NOMBRES : la géométrie se calcule de tête (le calcul est écrit dans le test) ; les scènes comparent la
/// même graine, règle allumée et éteinte. Aucun test ne porte sur un taux à atteindre.
/// </summary>
public class TestsDuLot22
{
    private sealed record Partie(List<LigneDuJournal> Lignes, List<DecisionNotee> Decisions, SortedDictionary<long, PhotoDeLInstant> Photos)
    {
        public string Empreinte => ((Fin)Lignes[^1]).Empreinte;
        /// <summary>La première frappe de A7 (« passe » ou « centre »), ou rien.</summary>
        public Evenement? Frappe => Lignes.OfType<Evenement>().Where(e => e.Genre is "passe" or "centre" && e.Equipe == "A" && e.Joueur == 7).OrderBy(e => e.Pas).FirstOrDefault();
        /// <summary>Les décisions de A7 jusqu'à celle du pas « dernier » compris, option par option (nom, cible, note avec son bruit).</summary>
        public List<(long, string?, int?, string)> DecisionsDeA7(long dernier) => Decisions.Where(d => d.Equipe == "A" && d.Numero == 7 && d.Pas <= dernier)
            .Select(d => (d.Pas, d.Choix, d.CibleDuChoix, string.Join(" ", d.Options.Select(o => $"{o.Option}:{o.Cible}:{o.Note:R}")))).ToList();
        /// <summary>La décision de A7 au pas de sa frappe.</summary>
        public DecisionNotee DecisionDeLaFrappe => Decisions.Single(d => d.Equipe == "A" && d.Numero == 7 && d.Pas == Frappe!.Pas);
        public Evenement? ControleDeA9 => Lignes.OfType<Evenement>().FirstOrDefault(e => e.Genre == "controle" && e.Equipe == "A" && e.Joueur == 9);
        /// <summary>La plus grande hauteur du ballon entre deux pas (bornes comprises).</summary>
        public double HauteurMax(long du, long au) => Photos.Where(p => p.Key >= du && p.Key <= au).Max(p => p.Value.Ballon.Hauteur);
    }

    private static Partie Jouer(Action<JsonObject> changer, bool avecR223, long graine = 1)
    {
        string racine = Depot.CopieDesDonnees();
        try
        {
            string chemin = Path.Combine(racine, "donnees", "situations", "s125.json");
            JsonObject o = JsonNode.Parse(File.ReadAllText(chemin))!.AsObject();
            changer(o);
            File.WriteAllText(chemin, o.ToJsonString());
            var donnees = new DonneesDuJeu(racine);
            var decisions = new List<DecisionNotee>();
            var photos = new SortedDictionary<long, PhotoDeLInstant>();
            var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus, null, p => { photos[p.Pas] = p; return null!; })
            {
                AvecCentresDeLAilier = avecR223, NotesDuPorteur = decisions.Add,
            };
            EntreeDuMatch entree = CommandeSituation.Entree(donnees, m, donnees.LireSituation("s125"), graine);
            return new Partie(JournalDuMatch.Jouer(m, entree).Select(l => l.Ligne).ToList(), decisions, photos);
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

    private static void Ajouter(JsonObject situation, string equipe, int numero, double u, double v)
    {
        JsonObject copie = JsonNode.Parse(JoueurDuFichier(situation, "A", 9).ToJsonString())!.AsObject();
        copie["equipe"] = equipe;
        copie["numero"] = numero;
        copie["position"] = new JsonArray(u, v);
        copie["statut"] = "fige";
        situation["joueurs"]!.AsArray().Add(copie);
    }

    /// <summary>
    /// La base commune : A7 porteur libre en (pu ; pv), A9 en (a9u ; a9v) (figé, ou libre), B4 figé en (b4u ; −12), le gardien B1
    /// figé en (103 ; 0), et trois défenseurs figés à 4,5 m de A7 : B5 vers le but (0,69 ; −0,72), B6 vers l'axe, B8 le long de la touche.
    /// </summary>
    private static Action<JsonObject> Scene(double pu = 80, double pv = 26, double a9u = 95, double a9v = 4, double b4u = 99, bool a9Libre = false,
        Action<JsonObject>? enPlus = null) => o =>
    {
        o["duree"] = 40;
        Placer(o, "A", 7, pu, pv, "libre");
        Placer(o, "A", 9, a9u, a9v, a9Libre ? "libre" : "fige");
        Placer(o, "B", 4, b4u, -12, "fige");
        Ajouter(o, "B", 5, pu + 0.69 * 4.5, pv - 0.72 * 4.5);
        Ajouter(o, "B", 6, pu, pv - 4.5);
        Ajouter(o, "B", 8, pu + 4.5, pv);
        enPlus?.Invoke(o);
    };

    /// <summary>B9 figé en (87,5 ; 15), au milieu de la ligne de A7 (80 ; 26) à A9 (95 ; 4) : la passe au sol est fermée, il faut passer par-dessus.</summary>
    private static void FermerLaLigneAuSol(JsonObject o) => Ajouter(o, "B", 9, 87.5, 15);

    private static string Texte(Evenement e, string champ) => e.ChampPropre(champ)!.EnTexte();

    private static double Nombre(Evenement e, string champ) => double.Parse(e.ChampPropre(champ)!.EnJson().Trim('"'), System.Globalization.CultureInfo.InvariantCulture);

    private static (double X, double Y) PointVise(Evenement e)
    {
        Valeur v = e.ChampPropre("point_vise")!;
        return (v.Elements[0].EnReel(), v.Elements[1].EnReel());
    }

    // ------------------------------------------------------------------ la géométrie

    [Fact(DisplayName = "R223, le centreur et la surface : sur l'aile (20 m ou plus de l'axe), dans le dernier tiers (35 m ou moins de la ligne de but), vers un point de la surface (16,5 m × 40,32 m, bords compris)")]
    public void Geometrie()
    {
        // Terrain de 105 m, « centre.largeur_min » = 20. Le dernier tiers commence à u = 70 ; la surface va de u = 88,5 à 105, |v| ≤ 20,16.
        Assert.True(DecisionDesJoueurs.CentreDeLAilier(80, 26, 95, 4, 105, 20));
        Assert.True(DecisionDesJoueurs.CentreDeLAilier(80, -26, 95, -4, 105, 20));
        // Les bords : à 20 m juste de l'axe et à 35 m juste de la ligne de but, il est centreur ; un peu en deçà, non.
        Assert.True(DecisionDesJoueurs.CentreDeLAilier(70, 20, 95, 4, 105, 20));
        Assert.False(DecisionDesJoueurs.CentreDeLAilier(70, 19.9, 95, 4, 105, 20));
        Assert.False(DecisionDesJoueurs.CentreDeLAilier(69.9, 20, 95, 4, 105, 20));
        // Le point visé : les quatre bords de la surface comptent ; dehors, non.
        Assert.True(DecisionDesJoueurs.CentreDeLAilier(80, 26, 88.5, 20.16, 105, 20));
        Assert.True(DecisionDesJoueurs.CentreDeLAilier(80, 26, 105, -20.16, 105, 20));
        Assert.False(DecisionDesJoueurs.CentreDeLAilier(80, 26, 88.4, 0, 105, 20));
        Assert.False(DecisionDesJoueurs.CentreDeLAilier(80, 26, 95, 20.2, 105, 20));
        Assert.False(DecisionDesJoueurs.CentreDeLAilier(80, 26, 105.1, 0, 105, 20));
        // Le porteur dans la surface n'est pas sur l'aile (|v| ≤ 20,16 < « centre.largeur_min » seulement si elle vaut plus de 20,16).
        Assert.False(DecisionDesJoueurs.CentreDeLAilier(95, 10, 95, 4, 105, 20));
    }

    // ------------------------------------------------------------------ les scènes

    [Fact(DisplayName = "R223, le ballon vers la surface est un centre : éteinte, A7 donne une « passe » à A9 ; allumée, les mêmes décisions, le même point visé, la même trajectoire, écrits « centre »")]
    public void LaPasseDevientUnCentre()
    {
        Partie eteinte = Jouer(Scene(), avecR223: false), allumee = Jouer(Scene(), avecR223: true);
        // Éteinte : une ligne « passe », qui vise A9. Allumée : au même pas, une ligne « centre ».
        Evenement passe = eteinte.Frappe!, centre = allumee.Frappe!;
        Assert.Equal("passe", passe.Genre);
        Assert.Equal(9, (int)passe.ChampPropre("vise")!.EnEntier());
        Assert.Equal("centre", centre.Genre);
        Assert.Equal(passe.Pas, centre.Pas);
        Assert.Equal(PointVise(passe), PointVise(centre));
        Assert.Equal(Texte(passe, "trajectoire"), Texte(centre, "trajectoire"));
        Assert.Equal("non", Texte(centre, "remise"));
        // Les décisions de A7 sont les mêmes, option par option, jusqu'à la frappe : ni les notes, ni les tirages, ni le choix ne changent.
        Assert.True(allumee.DecisionDeLaFrappe.Choix is DecisionDesJoueurs.OptionPasseAuSol or DecisionDesJoueurs.OptionPasseLobee);
        Assert.Equal(9, allumee.DecisionDeLaFrappe.CibleDuChoix);
        Assert.Equal(eteinte.DecisionsDeA7(passe.Pas), allumee.DecisionsDeA7(centre.Pas));
        // Le point visé est dans la surface de B : x de 36 à 52,5 dans le repère du terrain (u de 88,5 à 105), |y| ≤ 20,16.
        (double x, double y) = PointVise(centre);
        Assert.InRange(x, 36.0, 52.5);
        Assert.InRange(y, -20.16, 20.16);
        // Personne n'est désigné : la ligne « centre » ne porte pas de champ « vise ».
        Assert.Null(centre.ChampPropre("vise"));
        Assert.NotEqual(eteinte.Empreinte, allumee.Empreinte);
    }

    [Fact(DisplayName = "R223, le centre à ras de terre : la ligne au sol ouverte, A7 retient la passe au sol ; le centre est écrit « sol » et le ballon ne quitte pas le sol")]
    public void CentreARasDeTerre()
    {
        Partie allumee = Jouer(Scene(), avecR223: true);
        Evenement centre = allumee.Frappe!;
        Assert.Equal("centre", centre.Genre);
        Assert.Equal(DecisionDesJoueurs.OptionPasseAuSol, allumee.DecisionDeLaFrappe.Choix);
        Assert.Equal("sol", Texte(centre, "trajectoire"));
        long fin = centre.ChampPropre("pas_fin")!.EnEntier();
        Assert.True(fin > centre.Pas + 5);
        Assert.Equal(0.0, allumee.HauteurMax(centre.Pas, fin), 12);
    }

    [Fact(DisplayName = "R223, le centre aérien : un défenseur sur la ligne au sol, A7 retient la passe lobée ; le centre est écrit « lobee » et le ballon monte à plus d'un mètre")]
    public void CentreAerien()
    {
        Action<JsonObject> scene = Scene(enPlus: FermerLaLigneAuSol);
        Partie eteinte = Jouer(scene, avecR223: false), allumee = Jouer(scene, avecR223: true);
        Evenement passe = eteinte.Frappe!, centre = allumee.Frappe!;
        Assert.Equal("passe", passe.Genre);
        Assert.Equal("centre", centre.Genre);
        Assert.Equal(DecisionDesJoueurs.OptionPasseLobee, allumee.DecisionDeLaFrappe.Choix);
        Assert.Equal(9, allumee.DecisionDeLaFrappe.CibleDuChoix);
        Assert.Equal("lobee", Texte(passe, "trajectoire"));
        Assert.Equal("lobee", Texte(centre, "trajectoire"));
        Assert.Equal(PointVise(passe), PointVise(centre));
        long fin = centre.ChampPropre("pas_fin")!.EnEntier();
        Assert.True(allumee.HauteurMax(centre.Pas, fin) > 1.0);
    }

    [Fact(DisplayName = "R223, personne n'est désigné : éteinte, A9 contrôle la passe en partenaire visé ; allumée, il contrôle le centre sans être visé, et il n'est jamais plus sûr de son contrôle")]
    public void PersonneNEstDesigne()
    {
        Action<JsonObject> scene = Scene(a9Libre: true);
        Partie eteinte = Jouer(scene, avecR223: false), allumee = Jouer(scene, avecR223: true);
        Assert.Equal("passe", eteinte.Frappe!.Genre);
        Assert.Equal("centre", allumee.Frappe!.Genre);
        Evenement avant = eteinte.ControleDeA9!, apres = allumee.ControleDeA9!;
        Assert.True(avant.ChampPropre("vise")!.EnBooleen());
        Assert.False(apres.ChampPropre("vise")!.EnBooleen());
        // Le manque de préparation de R59 ne peut que s'ajouter : la chance de rater ne baisse pas.
        Assert.True(Nombre(apres, "chance_rate") >= Nombre(avant, "chance_rate"));
    }

    [Theory(DisplayName = "R223, hors de ses conditions, rien ne change : même empreinte qu'éteinte, et la frappe de A7 reste une « passe » vers A9")]
    [InlineData(80.0, 15.0, 95.0, 99.0, "A7 à 15 m de l'axe : pas sur l'aile")]
    [InlineData(68.0, 26.0, 95.0, 99.0, "A7 à 37 m de la ligne de but : hors du dernier tiers")]
    [InlineData(80.0, 26.0, 86.0, 90.0, "A9 en (86 ; 4), à 2,5 m de la surface : le point visé est dehors")]
    public void HorsConditions(double pu, double pv, double a9u, double b4u, string cas)
    {
        Action<JsonObject> scene = Scene(pu, pv, a9u, b4u: b4u);
        Partie eteinte = Jouer(scene, avecR223: false), allumee = Jouer(scene, avecR223: true);
        Assert.True(eteinte.Empreinte == allumee.Empreinte, cas);
        // La scène dit bien quelque chose : A7 a donné le ballon à A9, et c'est resté une passe.
        Assert.True(allumee.Frappe is { Genre: "passe" } passe && (int)passe.ChampPropre("vise")!.EnEntier() == 9, cas);
    }

    // ------------------------------------------------------------------ l'interrupteur

    [Fact(DisplayName = "R223, l'interrupteur : éteint par défaut dans le moteur ; la clé « r223-centres-de-l-ailier » du balayage n'allume que lui ; le plan « lot-22 » existe")]
    public void Interrupteur()
    {
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Assert.False(m.AvecCentresDeLAilier);
        Interrupteurs.Appliquer(m, new[] { "r223-centres-de-l-ailier" });
        Assert.True(m.AvecCentresDeLAilier);
        Assert.False(m.AvecJeuSurLesAiles);
        Assert.False(m.AvecGardeSerree);
        Assert.False(m.AvecReceptionDisputeeSurface);
        Assert.False(m.AvecPasseQuiEtire);
        Assert.False(m.AvecValeurDuCentre);
        Assert.False(m.AvecLot16);
        Assert.False(m.AvecJeuOuvert);
        Assert.False(InterrupteursDuLot22.Eteints.CentresDeLAilier);
        Assert.Contains("lot-22", Plans.Noms);
    }
}
