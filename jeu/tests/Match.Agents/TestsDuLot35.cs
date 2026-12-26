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
using Xunit;

namespace Jeu.Tests.Agents;

/// <summary>
/// Lot 35 « l'occasion devant le but » (R244 et R245 : LeLot35.cs, NotesDuPorteur.cs). Le lot n'a ni fichier de situation ni clé
/// « regles_allumees » : les interrupteurs s'allument par le moteur, et la scène est celle du dépôt (« s125 », qui allume déjà les règles de
/// la valeur du jeu et de l'attente), retouchée dans une copie des données effacée aussitôt.
///
/// LA SCÈNE DE R244 : A7 tient le ballon en (73 ; 0), dans le tiers offensif (il commence à 70 m, les 2/3 de 105 m), libre, et décide au pas 2 ;
/// A9 est figé en (96 ; 4), à 23,3 m devant lui (la passe sûre va jusqu'à 25 m), loin de B4 (écarté en (100 ; −25)) et à 8 m du gardien B1 (103 ; 0). Éteinte, A7 temporise
/// (la note de l'attente dépasse celle de la passe vers A9 ; vérifié dans le premier test). La scène de R245 : A7 en (90 ; 0), à 15 m du but.
///
/// D'OÙ VIENNENT LES NOMBRES : les seuils se lisent dans les notes de la première décision (la réussite de la passe vers A9, la chance brute
/// du tir) ; aucun test ne porte sur un taux à atteindre.
/// </summary>
public class TestsDuLot35
{
    private sealed record Partie(List<DecisionNotee> Decisions, string Empreinte)
    {
        public DecisionNotee PremiereDecisionDeA7 => Decisions.Where(d => d.Equipe == "A" && d.Numero == 7).OrderBy(d => d.Pas).First();
    }

    private static Partie Jouer(Action<JsonObject> changer, bool r244 = false, bool r245 = false, IEnumerable<(string Nom, double Valeur)>? reglages = null, long graine = 1)
    {
        // Les conduites de A7 sont coûtées (comme au lot 31) : sans cela il conduit au lieu de temporiser, et la règle n'a rien à remplacer.
        string racine = Depot.CopieDesDonnees();
        try
        {
            string chemin = Path.Combine(racine, "donnees", "situations", "s125.json");
            JsonObject o = JsonNode.Parse(File.ReadAllText(chemin))!.AsObject();
            o["duree"] = 5;
            changer(o);
            ConduiteAuCran2(racine, o);
            {
                var r = new JsonObject { ["conduite.bonus_role"] = 1.0 };
                foreach ((string nom, double valeur) in reglages ?? Array.Empty<(string, double)>()) r[nom] = valeur;
                o["reglages"] = r;
            }
            File.WriteAllText(chemin, o.ToJsonString());
            var donnees = new DonneesDuJeu(racine);
            var decisions = new List<DecisionNotee>();
            var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus)
            {
                AvecPasseDevantSansAttendre = r244, AvecTirDevantSansAttendre = r245, NotesDuPorteur = decisions.Add,
            };
            EntreeDuMatch entree = CommandeSituation.Entree(donnees, m, donnees.LireSituation("s125"), graine);
            List<LigneDuJournal> lignes = JournalDuMatch.Jouer(m, entree).Select(l => l.Ligne).ToList();
            return new Partie(decisions, ((Fin)lignes[^1]).Empreinte);
        }
        finally
        {
            try { Directory.Delete(racine, recursive: true); } catch (IOException) { }
        }
    }

    /// <summary>
    /// A joue « base-442-conduite-2 » (écrite dans la copie des données) : le curseur « conduite » de tous ses rôles au cran 2 ; avec
    /// « conduite.bonus_role » à 1, ses conduites perdent 0,5 de note (S(2) = −0,5) et A7 temporise ou passe au lieu de conduire (comme au lot 31).
    /// </summary>
    private static void ConduiteAuCran2(string racine, JsonObject situation)
    {
        string source = Path.Combine(racine, "donnees", "tactiques", "base-442.json");
        JsonObject t = JsonNode.Parse(File.ReadAllText(source))!.AsObject();
        t["nom"] = "base-442-conduite-2";
        foreach ((_, JsonNode? role) in t["reglages"]!["roles"]!.AsObject())
            foreach ((_, JsonNode? phase) in role!.AsObject())
                phase!["conduite"] = 2;
        File.WriteAllText(Path.Combine(racine, "donnees", "tactiques", "base-442-conduite-2.json"), t.ToJsonString());
        situation["equipes"]!["A"]!["tactique"] = "base-442-conduite-2";
    }

    private static JsonObject JoueurDuFichier(JsonObject situation, string equipe, int numero) =>
        situation["joueurs"]!.AsArray().Select(j => j!.AsObject()).Single(j => (string)j["equipe"]! == equipe && (int)j["numero"]! == numero);

    private static void Placer(JsonObject situation, string equipe, int numero, double u, double v)
    {
        JsonObject j = JoueurDuFichier(situation, equipe, numero);
        j["position"] = new JsonArray(u, v);
        j["poste"] = null;
        j["statut"] = "fige";
    }

    private static void AjouterUnAdversaire(JsonObject situation, int numero, double u, double v)
    {
        JsonObject copie = JsonNode.Parse(JoueurDuFichier(situation, "B", 4).ToJsonString())!.AsObject();
        copie["numero"] = numero;
        copie["position"] = new JsonArray(u, v);
        situation["joueurs"]!.AsArray().Add(copie);
    }

    /// <summary>A7 porteur en (u ; 0), libre ; A9 figé en (96 ; 4) ; B4 écarté en (100 ; −25) ; B1 reste en (103 ; 0).</summary>
    private static Action<JsonObject> SceneDeLOccasion(double u = 73.0) => o =>
    {
        Placer(o, "A", 7, u, 0);
        JoueurDuFichier(o, "A", 7)["statut"] = "libre";
        Placer(o, "A", 9, 96, 4);
        Placer(o, "B", 4, 100, -25);
    };

    private static string Decrire(DecisionNotee d) =>
        $"choix {d.Choix} {d.CibleDuChoix} ; " + string.Join(" | ", d.Options.Select(o => $"{o.Option} {o.Cible} p={o.Reussite:F3} f={o.Fermeture:F2} L={o.Longueur:F1} n={o.Note:F4} adv_rec={o.AdversaireDuReceveur:F1}"));

    private static string Notes(DecisionNotee d) => string.Join(" ", d.Options.Select(o => $"{o.Option}:{o.Cible}:{o.Note:R}"));

    // ------------------------------------------------------------------ R244 : la passe sûre devant, sans attendre

    [Fact(DisplayName = "R244, la passe sûre devant sans attendre : éteinte, A7 (en (73 ; 0), dans le tiers offensif) temporise ; allumée, il joue au sol vers A9, libre, 23 m devant lui ; les notes des options sont identiques")]
    public void LaPasseDevantSeJoue()
    {
        Partie eteinte = Jouer(SceneDeLOccasion()), r244 = Jouer(SceneDeLOccasion(), r244: true);
        Assert.True(eteinte.PremiereDecisionDeA7.Choix == "temporisation", Decrire(eteinte.PremiereDecisionDeA7));
        OptionNotee passe = eteinte.PremiereDecisionDeA7.Options.Single(o => o.Option == "passe_sol" && o.Cible == 9);
        Assert.True(passe.Reussite >= 0.70, Decrire(eteinte.PremiereDecisionDeA7));
        Assert.Equal("passe_sol", r244.PremiereDecisionDeA7.Choix);
        Assert.Equal(9, r244.PremiereDecisionDeA7.CibleDuChoix);
        Assert.Equal(Notes(eteinte.PremiereDecisionDeA7), Notes(r244.PremiereDecisionDeA7));
        Assert.NotEqual(eteinte.Empreinte, r244.Empreinte);
    }

    [Fact(DisplayName = "R244, ce qui l'arrête (même empreinte qu'éteinte) : A9 n'est pas libre (un adversaire à 2 m de lui), la passe n'est pas sûre (« passe_sure.pari » à 0,999), elle gagne trop peu (« occasion.gain_min » à 30 m), elle est trop longue (« passe_sure.longueur_max » à 1 m), A7 n'est pas dans le tiers offensif (« retrait.tiers_offensif_depuis » à 1)")]
    public void CeQuiLArrete()
    {
        string eteinte = Jouer(SceneDeLOccasion()).Empreinte;
        Assert.NotEqual(eteinte, Jouer(SceneDeLOccasion(), r244: true).Empreinte);
        // Un adversaire à 2 m de A9, hors de la ligne de passe (derrière A9 : B5 en (98 ; 5,5)).
        Action<JsonObject> marque = o => { SceneDeLOccasion()(o); AjouterUnAdversaire(o, 5, 97.5, 5.5); };
        Partie sansLaPasse = Jouer(marque);
        Partie marqueeEtOn = Jouer(marque, r244: true);
        Assert.True(sansLaPasse.PremiereDecisionDeA7.Choix == "temporisation", Decrire(sansLaPasse.PremiereDecisionDeA7));
        Assert.True(marqueeEtOn.PremiereDecisionDeA7.Choix == "temporisation", Decrire(marqueeEtOn.PremiereDecisionDeA7));
        Assert.Equal(sansLaPasse.Empreinte, marqueeEtOn.Empreinte);
        foreach ((string nom, double valeur) in new[] { ("passe_sure.pari", 0.999), ("occasion.gain_min", 30.0), ("passe_sure.longueur_max", 1.0), ("retrait.tiers_offensif_depuis", 1.0) })
        {
            var reglage = new[] { (nom, valeur) };
            Assert.True(Jouer(SceneDeLOccasion(), r244: true, reglages: reglage).Empreinte == Jouer(SceneDeLOccasion(), reglages: reglage).Empreinte, nom);
        }
    }

    [Fact(DisplayName = "R244, « occasion.demarque_min » est lu : à 0 m la passe vers A9 marquée à 2 m se joue (A7 la joue), à 4 m (la valeur du fichier) elle ne se joue pas")]
    public void LeSeuilDuDemarquageEstLu()
    {
        Action<JsonObject> marque = o => { SceneDeLOccasion()(o); AjouterUnAdversaire(o, 5, 97.5, 5.5); };
        Partie quatre = Jouer(marque, r244: true), zero = Jouer(marque, r244: true, reglages: new[] { ("occasion.demarque_min", 0.0) });
        Assert.Equal("temporisation", quatre.PremiereDecisionDeA7.Choix);
        Assert.True(zero.PremiereDecisionDeA7.Choix == "passe_sol" && zero.PremiereDecisionDeA7.CibleDuChoix == 9, Decrire(zero.PremiereDecisionDeA7));
    }

    // ------------------------------------------------------------------ R245 : le tir, sans attendre

    [Fact(DisplayName = "R245, le tir sans attendre : A7 en (90 ; 0), à 13 m du but, temporise quand la passe vers A9 n'est pas sûre ; allumée, il tire dès que « occasion.tir_chance_min » est sous la chance brute lue dans les notes ; les notes des options sont identiques")]
    public void LeTirSeJoue()
    {
        Action<JsonObject> scene = o => { SceneDeLOccasion(90.0)(o); };
        // Près du but les conduites valent 0,8 : leur note est abaissée (« conduite.bonus_role » à 20) pour que A7 temporise.
        (string, double) cout = ("conduite.bonus_role", 20.0);
        Partie eteinte = Jouer(scene, reglages: new[] { cout });
        DecisionNotee d = eteinte.PremiereDecisionDeA7;
        Assert.True(d.Choix == "temporisation", Decrire(d));
        double chance = d.Options.Single(o => o.Option == "tir").Reussite;
        Partie bas = Jouer(scene, r245: true, reglages: new[] { cout, ("occasion.tir_chance_min", chance - 1e-6) });
        Assert.True(bas.PremiereDecisionDeA7.Choix == "tir", Decrire(bas.PremiereDecisionDeA7));
        Assert.Equal(Notes(d), Notes(bas.PremiereDecisionDeA7));
        Assert.NotEqual(eteinte.Empreinte, bas.Empreinte);
        // ce qui l'arrête : la chance du fichier au-dessus de celle du tir ; le but plus loin que « occasion.tir_distance_max » ; R245 éteinte.
        Assert.Equal(eteinte.Empreinte, Jouer(scene, r245: true, reglages: new[] { cout, ("occasion.tir_chance_min", chance + 1e-6) }).Empreinte);
        Assert.Equal(eteinte.Empreinte, Jouer(scene, r245: true, reglages: new[] { cout, ("occasion.tir_chance_min", chance - 1e-6), ("occasion.tir_distance_max", 5.0) }).Empreinte);
        Assert.Equal(eteinte.Empreinte, Jouer(scene, r244: true, reglages: new[] { cout, ("occasion.tir_chance_min", chance - 1e-6) }).Empreinte);
    }

    [Fact(DisplayName = "R244 et R245 ensemble : quand la passe sûre devant et le tir sont possibles, la mieux notée des deux est jouée ; R245 seule ne joue jamais la passe, R244 seule jamais le tir")]
    public void LesDeuxEnsemble()
    {
        Action<JsonObject> scene = o => { SceneDeLOccasion(78.0)(o); };
        (string, double) cout = ("conduite.bonus_role", 20.0);
        DecisionNotee d = Jouer(scene, reglages: new[] { cout }).PremiereDecisionDeA7;
        Assert.True(d.Choix == "temporisation", Decrire(d));
        double chance = d.Options.Single(o => o.Option == "tir").Reussite;
        double distance = 105.0 - 78.0;
        var reglages = new[] { cout, ("occasion.tir_chance_min", chance - 1e-6), ("occasion.tir_distance_max", distance + 1.0) };
        OptionNotee tir = d.Options.Single(o => o.Option == "tir"), passe = d.Options.Single(o => o.Option == "passe_sol" && o.Cible == 9);
        Assert.True(passe.Reussite >= 0.70, Decrire(d));
        Partie deux = Jouer(scene, r244: true, r245: true, reglages: reglages);
        string attendu = tir.Note > passe.Note ? "tir" : "passe_sol";
        Assert.True(deux.PremiereDecisionDeA7.Choix == attendu, attendu + " : " + Decrire(deux.PremiereDecisionDeA7));
        Assert.Equal("tir", Jouer(scene, r245: true, reglages: reglages).PremiereDecisionDeA7.Choix);
        Assert.Equal("passe_sol", Jouer(scene, r244: true, reglages: reglages).PremiereDecisionDeA7.Choix);
    }

    // ------------------------------------------------------------------ les interrupteurs et les réglages

    [Fact(DisplayName = "Lot 35, les interrupteurs : éteints par défaut dans le moteur ; la clé « r244-passe-devant-sans-attendre » n'allume que R244, « r245-tir-devant-sans-attendre » que R245 ; le plan « lot-35 » existe avec quatre configurations ; les quatre réglages lus par la Décision sont dans la liste des réglages")]
    public void Interrupteurs_()
    {
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Assert.False(m.AvecPasseDevantSansAttendre);
        Assert.False(m.AvecTirDevantSansAttendre);
        Interrupteurs.Appliquer(m, new[] { "r244-passe-devant-sans-attendre" });
        Assert.True(m.AvecPasseDevantSansAttendre);
        Assert.False(m.AvecTirDevantSansAttendre);
        var n = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Interrupteurs.Appliquer(n, new[] { "r245-tir-devant-sans-attendre" });
        Assert.True(n.AvecTirDevantSansAttendre);
        Assert.False(n.AvecPasseDevantSansAttendre);
        Assert.Contains("lot-35", Plans.Noms);
        Assert.Equal(new InterrupteursDuLot35(false, false), InterrupteursDuLot35.Eteints);
        Assert.Equal(4, InterrupteursDuLot35.ReglagesLusParLaDecision.Count);
        Assert.All(InterrupteursDuLot35.ReglagesLusParLaDecision, nom => Assert.Contains(nom, NomsDesReglages.Tous));
    }

    [Fact(DisplayName = "R244 et R245, les valeurs de départ dans le fichier de réglages : « occasion.gain_min » 10 m, « occasion.demarque_min » 4 m, « occasion.tir_distance_max » 18 m, « occasion.tir_chance_min » 0,113")]
    public void LesValeursDuFichier()
    {
        ReglagesDuMoteur r = PreparationDuMatch.Preparer(Depot.Racine, "agents", "base").Reglages;
        Assert.Equal(10.0, r.Demander("occasion.gain_min"));
        Assert.Equal(4.0, r.Demander("occasion.demarque_min"));
        Assert.Equal(18.0, r.Demander("occasion.tir_distance_max"));
        Assert.Equal(0.113, r.Demander("occasion.tir_chance_min"));
    }

    [Theory(DisplayName = "R244 et R245, les réglages : une valeur hors de sa plage arrête le match avant de jouer, en français, en nommant la clé")]
    [InlineData("occasion.gain_min", -1.0)]
    [InlineData("occasion.demarque_min", -0.5)]
    [InlineData("occasion.tir_distance_max", 0.0)]
    [InlineData("occasion.tir_chance_min", 1.5)]
    [InlineData("occasion.tir_chance_min", -0.1)]
    public void LeReglageRefuse(string nom, double valeur)
    {
        ErreurDEntree e = Assert.Throws<ErreurDEntree>(() => Jouer(SceneDeLOccasion(), r244: true, reglages: new[] { (nom, valeur) }));
        Assert.Contains(nom, e.Message);
        Assert.Contains("donnees/reglages/agents.json", e.Message);
    }
}
