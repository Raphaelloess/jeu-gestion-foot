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
/// Lot 28 « la pression de construction et l'ailier jusqu'à la ligne » (R233 : PresserSurLaPasse.cs et LeLot28.cs ; R234 :
/// LeLot28.cs). Le lot n'a ni fichier de situation ni clé « regles_allumees » : les interrupteurs s'allument par le moteur, et
/// les scènes sont celles du dépôt (« s79 », « s125 »), retouchées dans une copie des données effacée aussitôt.
///
/// LA SCÈNE DE R233, montée sur « s79 » (R126 et R127 allumées par la situation ; le repère est celui de A, qui défend u = 0 ;
/// B attaque vers u = 0 et défend u = 105, sa moitié est u ≥ 52,5). B6 en (85 ; 0) passe au sol vers (70 ; 0) pour B9, qui
/// vient au ballon : il le rencontre en W ≈ (72,3 ; 0), à 10 pas de la frappe (k_W). A4 est écarté en (30 ; 25), hors de
/// portée. A7 est posté en (ux ; 0). La limite « à temps » de R126 vaut k_W + « controle.delai » = 12 pas ; A7 à 5,3 m de
/// son point de cadrage (2 m devant W, côté de son but) y met environ 16 pas : trop tard éteinte, à temps avec la marge de 10 pas.
/// LA SCÈNE DE R234, montée sur « s125 » : A7 tient le ballon en (72 ; 26), à 33 m de la ligne de but, sur l'aile, libre ; A9
/// et B4 sont figés dans la surface, à plus de 20 m de sa conduite.
///
/// D'OÙ VIENNENT LES NOMBRES : la géométrie se calcule de tête (le calcul est écrit dans le test) ; les scènes comparent la
/// même graine, règle allumée et éteinte. Aucun test ne porte sur un taux à atteindre.
/// </summary>
public class TestsDuLot28
{
    private sealed record Partie(List<LigneDuJournal> Lignes, List<DecisionNotee> Decisions, SortedDictionary<long, PhotoDeLInstant> Photos)
    {
        public string Empreinte => ((Fin)Lignes[^1]).Empreinte;
        /// <summary>Le défenseur désigné de A à la photo de ce pas, ou rien.</summary>
        public int? DesigneDeA(long pas) => Photos.TryGetValue(pas, out PhotoDeLInstant? p) ? p.DesignationDeA?.NumeroDuDefenseur : null;
        /// <summary>La première décision de A7, option par option.</summary>
        public DecisionNotee PremiereDecisionDeA7 => Decisions.Where(d => d.Equipe == "A" && d.Numero == 7).OrderBy(d => d.Pas).First();
    }

    private static Partie Jouer(string situation, Action<JsonObject> changer, bool r233 = false, bool r234 = false, long graine = 1, int? cranDeConduite = null)
    {
        string racine = Depot.CopieDesDonnees();
        try
        {
            string chemin = Path.Combine(racine, "donnees", "situations", situation + ".json");
            JsonObject o = JsonNode.Parse(File.ReadAllText(chemin))!.AsObject();
            changer(o);
            if (cranDeConduite is int cran) ConduiteAuCran(racine, o, cran);
            File.WriteAllText(chemin, o.ToJsonString());
            var donnees = new DonneesDuJeu(racine);
            var decisions = new List<DecisionNotee>();
            var photos = new SortedDictionary<long, PhotoDeLInstant>();
            var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus, null, p => { photos[p.Pas] = p; return null!; })
            {
                AvecPressionDeConstruction = r233, AvecAilierJusquALaLigne = r234, NotesDuPorteur = decisions.Add,
            };
            EntreeDuMatch entree = CommandeSituation.Entree(donnees, m, donnees.LireSituation(situation), graine);
            return new Partie(JournalDuMatch.Jouer(m, entree).Select(l => l.Ligne).ToList(), decisions, photos);
        }
        finally
        {
            try { Directory.Delete(racine, recursive: true); } catch (IOException) { }
        }
    }

    private static JsonObject JoueurDuFichier(JsonObject situation, string equipe, int numero) =>
        situation["joueurs"]!.AsArray().Select(j => j!.AsObject()).Single(j => (string)j["equipe"]! == equipe && (int)j["numero"]! == numero);

    private static void Poster(JsonObject situation, string equipe, int numero, double u, double v)
    {
        JsonObject j = JoueurDuFichier(situation, equipe, numero);
        j["poste"] = new JsonArray(u, v);
    }

    private static void Figer(JsonObject situation, string equipe, int numero, double u, double v)
    {
        JsonObject j = JoueurDuFichier(situation, equipe, numero);
        j["position"] = new JsonArray(u, v);
        j["poste"] = null;
        j["statut"] = "fige";
    }

    /// <summary>R233 : B6 en (85 ; 0) passe au sol vers (70 ; 0) pour B9 (posté là) ; B10 en (75 ; −8) ; A4 écarté ; A7 posté en (ux ; 0).</summary>
    private static Action<JsonObject> SceneDeLaConstruction(double u7 = 65.0, double decalage = 30.0, IEnumerable<(string Nom, double Valeur)>? reglages = null) => o =>
    {
        JsonObject b6 = JoueurDuFichier(o, "B", 6);
        b6["position"] = new JsonArray(55 + decalage, 0);
        b6["geste"]!["parametres"]!["point_vise"] = new JsonArray(40 + decalage, 0);
        Poster(o, "B", 9, 40 + decalage, 0);
        Figer(o, "B", 10, 45 + decalage, -8);
        Poster(o, "A", 4, 30, 25);
        Poster(o, "A", 7, u7, 0);
        if (reglages != null)
        {
            var r = new JsonObject();
            foreach ((string nom, double valeur) in reglages) r[nom] = valeur;
            o["reglages"] = r;
        }
    };

    // ------------------------------------------------------------------ R233 : la pression de construction

    [Fact(DisplayName = "R233, la marge de temps : B construit dans sa moitié (W en u ≈ 72,3, B défend u = 105), A7 posté en (65 ; 0) arrive après la limite « à temps » de R126 (12 pas) : éteinte, personne n'est désigné pendant le vol (pas 2) ; allumée, A7 est désigné sur B9 dès le pas 2 ; la même scène dans la moitié où B attaque (tout décalé de 30 m vers A) : même empreinte allumée ou éteinte")]
    public void LaMargeDeTemps()
    {
        Partie eteinte = Jouer("s79", SceneDeLaConstruction()), allumee = Jouer("s79", SceneDeLaConstruction(), r233: true);
        Assert.Null(eteinte.DesigneDeA(2));
        Assert.Equal(7, allumee.DesigneDeA(2));
        Assert.NotEqual(eteinte.Empreinte, allumee.Empreinte);
        // Dans la moitié de B où il attaque (W en u ≈ 42,3), la règle ne joue pas : mêmes décisions.
        Action<JsonObject> hors = SceneDeLaConstruction(u7: 35.0, decalage: 0.0);
        Assert.Equal(Jouer("s79", hors).Empreinte, Jouer("s79", hors, r233: true).Empreinte);
    }

    [Fact(DisplayName = "R233, la marge à 0 : même empreinte qu'éteinte ; sans R126 (rien n'est désigné pendant le vol), la règle est sans effet")]
    public void LaMargeAZero_EtSansR126()
    {
        Partie eteinte = Jouer("s79", SceneDeLaConstruction());
        Assert.Equal(eteinte.Empreinte, Jouer("s79", SceneDeLaConstruction(reglages: new[] { ("pression_construction.marge_temps", 0.0) }), r233: true).Empreinte);
        Action<JsonObject> sansR126 = o =>
        {
            SceneDeLaConstruction()(o);
            o["regles_allumees"] = new JsonArray("ombre_de_couverture");
        };
        Assert.Equal(Jouer("s79", sansR126).Empreinte, Jouer("s79", sansR126, r233: true).Empreinte);
    }

    // ------------------------------------------------------------------ R234 : l'ailier jusqu'à la ligne

    /// <summary>R234 : A7 tient le ballon en (72 ; 26) ; A9 et B4 figés dans la surface (de la scène du dépôt) ; « en plus » ajoute un défenseur.</summary>
    private static Action<JsonObject> SceneDeLAile(double u7 = 72.0, Action<JsonObject>? enPlus = null, IEnumerable<(string Nom, double Valeur)>? reglages = null) => o =>
    {
        o["duree"] = 20;
        JsonObject a7 = JoueurDuFichier(o, "A", 7);
        a7["position"] = new JsonArray(u7, 26);
        enPlus?.Invoke(o);
        if (reglages != null)
        {
            var r = new JsonObject();
            foreach ((string nom, double valeur) in reglages) r[nom] = valeur;
            o["reglages"] = r;
        }
    };

    /// <summary>
    /// A joue « base-442-conduite-N » (écrite dans la copie des données) : le curseur « conduite » de tous ses rôles au cran N.
    /// Avec « conduite.bonus_role » à 1, ses conduites perdent 0,5 de note au cran 2 (S(2) = −0,5) : l'attente passe devant.
    /// </summary>
    private static void ConduiteAuCran(string racine, JsonObject situation, int cran)
    {
        string source = Path.Combine(racine, "donnees", "tactiques", "base-442.json");
        JsonObject t = JsonNode.Parse(File.ReadAllText(source))!.AsObject();
        t["nom"] = "base-442-conduite-" + cran;
        foreach ((_, JsonNode? role) in t["reglages"]!["roles"]!.AsObject())
            foreach ((_, JsonNode? phase) in role!.AsObject())
                phase!["conduite"] = cran;
        File.WriteAllText(Path.Combine(racine, "donnees", "tactiques", "base-442-conduite-" + cran + ".json"), t.ToJsonString());
        situation["equipes"]!["A"]!["tactique"] = "base-442-conduite-" + cran;
    }

    private static void AjouterUnDefenseur(JsonObject situation, int numero, double u, double v)
    {
        JsonObject copie = JsonNode.Parse(JoueurDuFichier(situation, "B", 4).ToJsonString())!.AsObject();
        copie["numero"] = numero;
        copie["position"] = new JsonArray(u, v);
        situation["joueurs"]!.AsArray().Add(copie);
    }

    private static readonly (string, double)[] ConduiteCoutee = { ("conduite.bonus_role", 1.0) };

    [Fact(DisplayName = "R234, le débordement : A7 libre sur l'aile en (72 ; 26), à 33 m de la ligne de but, personne devant lui, le curseur « conduite » de son rôle au cran 2 (ses conduites valent 0,035, l'attente 0,125) : éteinte, sa première décision est la temporisation ; allumée, il retient la conduite le long de la touche (« conduite_aile ») et les notes des options sont les mêmes")]
    public void LeDebordement()
    {
        Partie eteinte = Jouer("s125", SceneDeLAile(reglages: ConduiteCoutee), cranDeConduite: 2), allumee = Jouer("s125", SceneDeLAile(reglages: ConduiteCoutee), r234: true, cranDeConduite: 2);
        Assert.Equal("temporisation", eteinte.PremiereDecisionDeA7.Choix);
        Assert.Equal("conduite_aile", allumee.PremiereDecisionDeA7.Choix);
        Assert.Equal(string.Join(" ", eteinte.PremiereDecisionDeA7.Options.Select(o => $"{o.Option}:{o.Note:R}")), string.Join(" ", allumee.PremiereDecisionDeA7.Options.Select(o => $"{o.Option}:{o.Note:R}")));
        Assert.NotEqual(eteinte.Empreinte, allumee.Empreinte);
    }

    [Fact(DisplayName = "R234, ce qui l'arrête, même scène : un défenseur à 2 m du bout de sa conduite (couloir fermé), A7 à 8 m de la ligne de but (dans la zone), « debordement.zone » à 40 m, le curseur « conduite » au cran 1 (un rôle qui interdit de conduire) : même empreinte qu'éteinte")]
    public void CeQuiLArrete()
    {
        (string Nom, Action<JsonObject> Scene, int Cran)[] cas =
        {
            ("couloir fermé", SceneDeLAile(enPlus: o => AjouterUnDefenseur(o, 5, 79, 24.5), reglages: ConduiteCoutee), 2),
            ("dans la zone", SceneDeLAile(u7: 97.0, reglages: ConduiteCoutee), 2),
            ("zone large", SceneDeLAile(reglages: new[] { ("debordement.zone", 40.0), ("conduite.bonus_role", 1.0) }), 2),
            ("cran 1", SceneDeLAile(reglages: ConduiteCoutee), 1),
        };
        foreach ((string nom, Action<JsonObject> scene, int cran) in cas)
            Assert.True(Jouer("s125", scene, cranDeConduite: cran).Empreinte == Jouer("s125", scene, r234: true, cranDeConduite: cran).Empreinte, nom);
    }

    // ------------------------------------------------------------------ les interrupteurs et les réglages

    [Fact(DisplayName = "R233 et R234, les interrupteurs : éteints par défaut dans le moteur ; les clés « r233-pression-de-construction » et « r234-ailier-jusqu-a-la-ligne » du balayage n'allument chacune que la sienne ; le plan « lot-28 » existe ; les deux réglages du lot sont dans la liste des noms")]
    public void Interrupteurs_()
    {
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Assert.False(m.AvecPressionDeConstruction);
        Assert.False(m.AvecAilierJusquALaLigne);
        Interrupteurs.Appliquer(m, new[] { "r233-pression-de-construction" });
        Assert.True(m.AvecPressionDeConstruction);
        Assert.False(m.AvecAilierJusquALaLigne);
        var n = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Interrupteurs.Appliquer(n, new[] { "r234-ailier-jusqu-a-la-ligne" });
        Assert.True(n.AvecAilierJusquALaLigne);
        Assert.False(n.AvecPressionDeConstruction);
        Assert.False(n.AvecDispersionParDistance);
        Assert.Contains("lot-28", Plans.Noms);
        Assert.Equal(new InterrupteursDuLot28(false, false), InterrupteursDuLot28.Eteints);
        Assert.Equal(2, InterrupteursDuLot28.ReglagesLusParLaDecision.Count);
        Assert.All(InterrupteursDuLot28.ReglagesLusParLaDecision, nom => Assert.Contains(nom, NomsDesReglages.Tous));
    }

    [Fact(DisplayName = "R233 et R234, les valeurs de départ dans le fichier de réglages : « pression_construction.marge_temps » 10 pas, « debordement.zone » 10 m")]
    public void LesValeursDuFichier()
    {
        ReglagesDuMoteur r = PreparationDuMatch.Preparer(Depot.Racine, "agents", "base").Reglages;
        Assert.Equal(10.0, r.Demander("pression_construction.marge_temps"));
        Assert.Equal(10.0, r.Demander("debordement.zone"));
    }

    [Theory(DisplayName = "R233 et R234, les réglages : une marge négative ou non entière, une zone négative arrêtent le match avant de jouer, en français, en nommant la clé")]
    [InlineData("pression_construction.marge_temps", -1.0)]
    [InlineData("pression_construction.marge_temps", 2.5)]
    [InlineData("debordement.zone", -1.0)]
    public void LesReglagesRefuses(string cle, double valeur)
    {
        ErreurDEntree e = Assert.Throws<ErreurDEntree>(() => Jouer("s79", SceneDeLaConstruction(reglages: new[] { (cle, valeur) }), r233: true));
        Assert.Contains(cle, e.Message);
        Assert.Contains("donnees/reglages/agents.json", e.Message);
    }
}
