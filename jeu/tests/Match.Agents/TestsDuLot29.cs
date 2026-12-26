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
/// Lot 29 « la passe sûre et le choix du lob » (R235 et R236 : LeLot29.cs). Le lot n'a ni fichier de situation ni clé
/// « regles_allumees » : les interrupteurs s'allument par le moteur, et la scène est celle du dépôt (« s125 »), retouchée dans
/// une copie des données effacée aussitôt.
///
/// LA SCÈNE : A7 tient le ballon au centre (60 ; 0) et décide au pas 2. A9 est figé en (85 ; 4), à 25,3 m devant lui (la passe lobée
/// est une option dès 20 m ; R236 écarte le lob sous 30 m quand la ligne au sol est ouverte). B4 est figé loin de la ligne ; B1, le
/// gardien, reste en (103 ; 0). Pour R235, A8 est figé à côté de A7 : une passe courte et sûre.
///
/// D'OÙ VIENNENT LES NOMBRES : les seuils de R235 se lisent dans les notes de la première décision (la réussite attendue de la passe
/// retenue, celle de la passe sûre) : le test ne suppose aucune note, il règle le seuil entre les deux et compare la même graine
/// règle éteinte et allumée. Aucun test ne porte sur un taux à atteindre.
/// </summary>
public class TestsDuLot29
{
    private sealed record Partie(List<DecisionNotee> Decisions, string Empreinte)
    {
        public DecisionNotee PremiereDecisionDeA7 => Decisions.Where(d => d.Equipe == "A" && d.Numero == 7).OrderBy(d => d.Pas).First();
    }

    private static Partie Jouer(Action<JsonObject> changer, bool r235 = false, bool r236 = false, long graine = 1, IEnumerable<(string Nom, double Valeur)>? reglages = null, bool conduitesCoutees = false)
    {
        string racine = Depot.CopieDesDonnees();
        try
        {
            string chemin = Path.Combine(racine, "donnees", "situations", "s125.json");
            JsonObject o = JsonNode.Parse(File.ReadAllText(chemin))!.AsObject();
            o["duree"] = 5;
            changer(o);
            if (conduitesCoutees) ConduiteAuCran2(racine, o);
            if (reglages != null || conduitesCoutees)
            {
                var r = new JsonObject();
                if (conduitesCoutees) r["conduite.bonus_role"] = 1.0;
                if (reglages != null)
                    foreach ((string nom, double valeur) in reglages) r[nom] = valeur;
                o["reglages"] = r;
            }
            File.WriteAllText(chemin, o.ToJsonString());
            var donnees = new DonneesDuJeu(racine);
            var decisions = new List<DecisionNotee>();
            var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus) { AvecPasseSure = r235, AvecChoixDuLob = r236, NotesDuPorteur = decisions.Add };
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
    /// « conduite.bonus_role » à 1, ses conduites perdent 0,5 de note (S(2) = −0,5) et les passes passent devant (comme au lot 28).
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

    private static void AjouterUnPartenaire(JsonObject situation, int numero, double u, double v)
    {
        JsonObject copie = JsonNode.Parse(JoueurDuFichier(situation, "A", 9).ToJsonString())!.AsObject();
        copie["numero"] = numero;
        copie["position"] = new JsonArray(u, v);
        situation["joueurs"]!.AsArray().Add(copie);
    }

    private static void AjouterUnAdversaire(JsonObject situation, int numero, double u, double v)
    {
        JsonObject copie = JsonNode.Parse(JoueurDuFichier(situation, "B", 4).ToJsonString())!.AsObject();
        copie["numero"] = numero;
        copie["position"] = new JsonArray(u, v);
        situation["joueurs"]!.AsArray().Add(copie);
    }

    /// <summary>A7 porteur en (ua ; 0), A9 en (85 ; 4), B4 écarté en (96 ; −25) : la ligne de A7 à A9 est ouverte.</summary>
    private static Action<JsonObject> SceneDuLob(double ua = 60.0, double u4 = 96.0, double v4 = -25.0) => o =>
    {
        Placer(o, "A", 7, ua, 0);
        o["joueurs"]!.AsArray().Select(j => j!.AsObject()).Single(j => (string)j["equipe"]! == "A" && (int)j["numero"]! == 7)["statut"] = "libre";
        Placer(o, "A", 9, 85, 4);
        Placer(o, "B", 4, u4, v4);
    };

    /// <summary>Les options d'une décision, pour les messages d'échec.</summary>
    private static string Decrire(DecisionNotee d) =>
        $"choix {d.Choix} {d.CibleDuChoix} ; " + string.Join(" | ", d.Options.Select(o => $"{o.Option} {o.Cible} p={o.Reussite:F2} f={o.Fermeture:F2} L={o.Longueur:F1} n={o.Note:F4}"));

    private static OptionNotee? Option(DecisionNotee d, string option, int cible) => d.Options.FirstOrDefault(o => o.Option == option && o.Cible == cible);

    // ------------------------------------------------------------------ R236 : le choix du lob

    [Fact(DisplayName = "R236, le lob écarté : A7 à 25,3 m de A9, la ligne au sol ouverte (fermeture sous 0,5) : éteinte, la passe lobée vers 9 est notée ; allumée, elle ne l'est plus, la passe au sol vers 9 reste")]
    public void LeLobEcarte()
    {
        Partie eteinte = Jouer(SceneDuLob()), allumee = Jouer(SceneDuLob(), r236: true);
        OptionNotee? sol = Option(eteinte.PremiereDecisionDeA7, "passe_sol", 9);
        Assert.NotNull(sol);
        Assert.True(sol!.Fermeture < 0.5, $"la scène doit avoir une ligne ouverte : fermeture {sol.Fermeture}");
        Assert.True(sol.Longueur >= 20.0 && sol.Longueur < 30.0, $"la longueur de la passe doit être de 20 à 30 m : {sol.Longueur}");
        Assert.NotNull(Option(eteinte.PremiereDecisionDeA7, "passe_lobee", 9));
        Assert.Null(Option(allumee.PremiereDecisionDeA7, "passe_lobee", 9));
        Assert.NotNull(Option(allumee.PremiereDecisionDeA7, "passe_sol", 9));
        Assert.Equal(sol.Note, Option(allumee.PremiereDecisionDeA7, "passe_sol", 9)!.Note);
    }

    [Fact(DisplayName = "R236, la ligne fermée : B4 posté sur la ligne de A7 à A9 (fermeture de 0,5 ou plus) : allumée, la passe lobée vers 9 est notée comme éteinte")]
    public void LaLigneFermee()
    {
        // B5, plus loin que A9 et sur le côté, évite le hors-jeu de A9 (B4 seul ferait la ligne du hors-jeu en u = 72).
        Action<JsonObject> fermee = o =>
        {
            SceneDuLob(u4: 72.0, v4: 2.0)(o);
            AjouterUnAdversaire(o, 5, 92, -25);
        };
        Partie eteinte = Jouer(fermee), allumee = Jouer(fermee, r236: true);
        Assert.True(Option(eteinte.PremiereDecisionDeA7, "passe_sol", 9) != null, Decrire(eteinte.PremiereDecisionDeA7));
        OptionNotee sol = Option(eteinte.PremiereDecisionDeA7, "passe_sol", 9)!;
        Assert.True(sol.Fermeture >= 0.5, $"B4 doit fermer la ligne : fermeture {sol.Fermeture}");
        OptionNotee? lob = Option(allumee.PremiereDecisionDeA7, "passe_lobee", 9);
        Assert.NotNull(lob);
        Assert.Equal(Option(eteinte.PremiereDecisionDeA7, "passe_lobee", 9)!.Note, lob!.Note);
    }

    [Fact(DisplayName = "R236, la distance : A7 à 35 m de A9 (30 m et plus), la ligne ouverte : la passe lobée vers 9 reste une option, allumée comme éteinte ; « lobee.longueur_libre » à 0 : même empreinte qu'éteinte, même scène courte")]
    public void LaDistance()
    {
        Action<JsonObject> loin = SceneDuLob(ua: 50.0);
        Assert.True(Option(Jouer(loin, r236: true).PremiereDecisionDeA7, "passe_lobee", 9) != null, Decrire(Jouer(loin, r236: true).PremiereDecisionDeA7));
        Assert.NotNull(Option(Jouer(loin).PremiereDecisionDeA7, "passe_lobee", 9));
        Assert.Equal(Jouer(SceneDuLob()).Empreinte, Jouer(SceneDuLob(), r236: true, reglages: new[] { ("lobee.longueur_libre", 0.0) }).Empreinte);
    }

    // ------------------------------------------------------------------ R235 : la passe sûre

    /// <summary>A7 porteur en (60 ; 0) ; A9 en (85 ; 4) : une passe de 25 m ; A8 en (68 ; 6) : une passe de 10 m ; B4 écarté.</summary>
    private static Action<JsonObject> SceneDuPari() => o =>
    {
        SceneDuLob()(o);
        AjouterUnPartenaire(o, 8, 68, 6);
    };

    /// <summary>La passe que A7 retient éteinte, si c'est une passe vers 9 ou vers 8, et la passe au sol vers l'autre.</summary>
    private static (DecisionNotee Decision, OptionNotee Choisie, OptionNotee Autre) LePariEtLaPasseSure()
    {
        DecisionNotee d = Jouer(SceneDuPari(), conduitesCoutees: true).PremiereDecisionDeA7;
        OptionNotee? choisie = d.Options.FirstOrDefault(o => o.Option == d.Choix && o.Cible == d.CibleDuChoix && (o.Option == "passe_sol" || o.Option == "passe_lobee"));
        Assert.True(choisie != null, Decrire(d));
        OptionNotee? autre = d.Options.Where(o => o.Option == "passe_sol" && o.Cible != choisie!.Cible && o.Cible is 8 or 9).OrderByDescending(o => o.Reussite).FirstOrDefault();
        Assert.True(autre != null, Decrire(d));
        return (d, choisie!, autre!);
    }

    [Fact(DisplayName = "R235, la passe sûre : le pari que A7 retient éteinte (passe de réussite attendue p) devient, allumée, la passe au sol sûre de réussite plus haute (seuils réglés entre les deux, lus dans les notes) : le choix change, la note des options ne change pas")]
    public void LaPasseSure()
    {
        (DecisionNotee d, OptionNotee choisie, OptionNotee sure) = LePariEtLaPasseSure();
        Assert.True(sure.Reussite > choisie.Reussite, $"la scène doit offrir une passe plus sûre que le pari : {sure.Reussite} contre {choisie.Reussite}");
        double pari = choisie.Reussite + 0.005, reussite = sure.Reussite - 0.005;
        (string, double)[] seuils = { ("passe_sure.pari", pari), ("passe_sure.reussite", reussite), ("passe_sure.longueur_max", 25.0) };
        Partie eteinte = Jouer(SceneDuPari(), reglages: seuils, conduitesCoutees: true), allumee = Jouer(SceneDuPari(), r235: true, reglages: seuils, conduitesCoutees: true);
        Assert.Equal(d.Choix, eteinte.PremiereDecisionDeA7.Choix);
        Assert.Equal("passe_sol", allumee.PremiereDecisionDeA7.Choix);
        Assert.Equal(sure.Cible, allumee.PremiereDecisionDeA7.CibleDuChoix);
        Assert.Equal(string.Join(" ", eteinte.PremiereDecisionDeA7.Options.Select(o => $"{o.Option}:{o.Cible}:{o.Note:R}")), string.Join(" ", allumee.PremiereDecisionDeA7.Options.Select(o => $"{o.Option}:{o.Cible}:{o.Note:R}")));
        Assert.NotEqual(eteinte.Empreinte, allumee.Empreinte);
    }

    [Fact(DisplayName = "R235, ce qui l'arrête, même scène : la passe retenue n'est pas un pari (« passe_sure.pari » sous sa réussite), aucune passe n'est assez sûre (« passe_sure.reussite » à 1), la passe sûre est trop loin (« passe_sure.longueur_max » à 1 m) : même empreinte qu'éteinte")]
    public void CeQuiLArrete()
    {
        (_, OptionNotee choisie, OptionNotee sure) = LePariEtLaPasseSure();
        Partie reference = Jouer(SceneDuPari(), conduitesCoutees: true);
        (string Nom, (string, double)[] Seuils)[] cas =
        {
            ("pas un pari", new[] { ("passe_sure.pari", choisie.Reussite - 0.005), ("passe_sure.reussite", sure.Reussite - 0.005) }),
            ("aucune passe sûre", new[] { ("passe_sure.pari", choisie.Reussite + 0.005), ("passe_sure.reussite", 1.0) }),
            ("trop loin", new[] { ("passe_sure.pari", choisie.Reussite + 0.005), ("passe_sure.reussite", sure.Reussite - 0.005), ("passe_sure.longueur_max", 1.0) }),
        };
        foreach ((string nom, (string, double)[] seuils) in cas)
            Assert.True(reference.Empreinte == Jouer(SceneDuPari(), r235: true, reglages: seuils, conduitesCoutees: true).Empreinte, nom);
    }

    // ------------------------------------------------------------------ les interrupteurs et les réglages

    [Fact(DisplayName = "R235 et R236, les interrupteurs : éteints par défaut dans le moteur ; les clés « r235-passe-sure » et « r236-choix-du-lob » du balayage n'allument chacune que la sienne ; le plan « lot-29 » existe ; les cinq réglages lus par la Décision sont dans la liste des réglages")]
    public void Interrupteurs_()
    {
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Assert.False(m.AvecPasseSure);
        Assert.False(m.AvecChoixDuLob);
        Interrupteurs.Appliquer(m, new[] { "r235-passe-sure" });
        Assert.True(m.AvecPasseSure);
        Assert.False(m.AvecChoixDuLob);
        var n = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Interrupteurs.Appliquer(n, new[] { "r236-choix-du-lob" });
        Assert.True(n.AvecChoixDuLob);
        Assert.False(n.AvecPasseSure);
        Assert.False(n.AvecAilierJusquALaLigne);
        Assert.Contains("lot-29", Plans.Noms);
        Assert.Equal(new InterrupteursDuLot29(false, false), InterrupteursDuLot29.Eteints);
        Assert.Equal(5, InterrupteursDuLot29.ReglagesLusParLaDecision.Count);
        Assert.All(InterrupteursDuLot29.ReglagesLusParLaDecision, nom => Assert.Contains(nom, NomsDesReglages.Tous));
    }

    [Fact(DisplayName = "R235 et R236, les valeurs de départ dans le fichier de réglages : « passe_sure.pari » 0,70, « passe_sure.reussite » 0,85, « passe_sure.longueur_max » 25 m, « lobee.longueur_libre » 30 m, « lobee.fermeture_min » 0,5")]
    public void LesValeursDuFichier()
    {
        ReglagesDuMoteur r = PreparationDuMatch.Preparer(Depot.Racine, "agents", "base").Reglages;
        Assert.Equal(0.70, r.Demander("passe_sure.pari"));
        Assert.Equal(0.85, r.Demander("passe_sure.reussite"));
        Assert.Equal(25.0, r.Demander("passe_sure.longueur_max"));
        Assert.Equal(30.0, r.Demander("lobee.longueur_libre"));
        Assert.Equal(0.5, r.Demander("lobee.fermeture_min"));
    }

    [Theory(DisplayName = "R235 et R236, les réglages : un seuil hors de sa plage arrête le match avant de jouer, en français, en nommant la clé")]
    [InlineData("passe_sure.pari", 0.0)]
    [InlineData("passe_sure.pari", 1.5)]
    [InlineData("passe_sure.reussite", 0.0)]
    [InlineData("passe_sure.longueur_max", 0.0)]
    [InlineData("lobee.longueur_libre", -1.0)]
    [InlineData("lobee.fermeture_min", 0.0)]
    [InlineData("lobee.fermeture_min", 1.2)]
    public void LesReglagesRefuses(string cle, double valeur)
    {
        ErreurDEntree e = Assert.Throws<ErreurDEntree>(() => Jouer(SceneDuLob(), r235: true, reglages: new[] { (cle, valeur) }));
        Assert.Contains(cle, e.Message);
        Assert.Contains("donnees/reglages/agents.json", e.Message);
    }
}
