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
/// Lot 30 « la passe de retrait » (R237 : LeLot30.cs). Le lot n'a ni fichier de situation ni clé
/// « regles_allumees » : les interrupteurs s'allument par le moteur, et la scène est celle du dépôt (« s125 »), retouchée dans
/// une copie des données effacée aussitôt.
///
/// LA SCÈNE : A7 tient le ballon au centre (60 ; 0) et décide au pas 2 ; A9 est figé en (85 ; 4), à 25,3 m devant lui ; A8 est figé en
/// (45 ; 3), à 15,1 m derrière lui ; B4 est figé loin de toute ligne ; B1, le gardien, reste en (103 ; 0). Les conduites de A7 sont
/// coûtées comme au lot 29 (curseur « conduite » au cran 2, « conduite.bonus_role » à 1) pour que les passes passent devant.
///
/// D'OÙ VIENNENT LES NOMBRES : le seuil du pari (« passe_sure.pari ») se lit dans les notes de la première décision : la réussite
/// attendue de la passe que A7 retient éteinte (vers A9), celle de la passe de retrait (vers A8). Le test ne suppose aucune note : il
/// règle le seuil entre les deux et compare la même graine règle éteinte et allumée. Aucun test ne porte sur un taux à atteindre.
/// </summary>
public class TestsDuLot30
{
    private sealed record Partie(List<DecisionNotee> Decisions, string Empreinte)
    {
        public DecisionNotee PremiereDecisionDeA7 => Decisions.Where(d => d.Equipe == "A" && d.Numero == 7).OrderBy(d => d.Pas).First();
    }

    private static Partie Jouer(Action<JsonObject> changer, bool r237 = false, long graine = 1, IEnumerable<(string Nom, double Valeur)>? reglages = null, bool conduitesCoutees = false)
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
            var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus) { AvecPasseDeRetrait = r237, NotesDuPorteur = decisions.Add };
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

    /// <summary>A7 porteur en (60 ; 0) ; A9 en (85 ; 4) : une passe de 25 m devant ; A8 en (45 ; 3) : une passe de 15 m derrière ; B4 écarté.</summary>
    private static Action<JsonObject> SceneDuRetrait(double ua8 = 45.0) => o =>
    {
        Placer(o, "A", 7, 60, 0);
        o["joueurs"]!.AsArray().Select(j => j!.AsObject()).Single(j => (string)j["equipe"]! == "A" && (int)j["numero"]! == 7)["statut"] = "libre";
        Placer(o, "A", 9, 85, 4);
        AjouterUnPartenaire(o, 8, ua8, 3);
        Placer(o, "B", 4, 96, -25);
    };

    /// <summary>Les options d'une décision, pour les messages d'échec.</summary>
    private static string Decrire(DecisionNotee d) =>
        $"choix {d.Choix} {d.CibleDuChoix} ; " + string.Join(" | ", d.Options.Select(o => $"{o.Option} {o.Cible} p={o.Reussite:F2} f={o.Fermeture:F2} L={o.Longueur:F1} n={o.Note:F4}"));

    /// <summary>La passe vers A9 que A7 retient éteinte, et la passe au sol vers A8 : la réussite de la seconde doit passer celle de la première.</summary>
    private static (DecisionNotee Decision, OptionNotee Choisie, OptionNotee Retrait) LePariEtLeRetrait()
    {
        DecisionNotee d = Jouer(SceneDuRetrait(), conduitesCoutees: true).PremiereDecisionDeA7;
        OptionNotee? choisie = d.Options.FirstOrDefault(o => o.Option == d.Choix && o.Cible == d.CibleDuChoix && (o.Option == "passe_sol" || o.Option == "passe_lobee"));
        Assert.True(choisie != null && choisie.Cible == 9, Decrire(d));
        OptionNotee? retrait = d.Options.FirstOrDefault(o => o.Option == "passe_sol" && o.Cible == 8);
        Assert.True(retrait != null, Decrire(d));
        return (d, choisie!, retrait!);
    }

    // ------------------------------------------------------------------ R237 : la passe de retrait

    [Fact(DisplayName = "R237, la passe de retrait : la passe vers A9 que A7 retient éteinte devient, allumée, la passe au sol vers A8, 15 m derrière lui (seuil du pari réglé entre les deux réussites, lues dans les notes) : le choix change, la note des options ne change pas")]
    public void LaPasseDeRetrait()
    {
        (DecisionNotee d, OptionNotee choisie, OptionNotee retrait) = LePariEtLeRetrait();
        Assert.True(retrait.Reussite > choisie.Reussite, $"la scène doit offrir un retrait plus sûr que la passe retenue : {retrait.Reussite} contre {choisie.Reussite}");
        Assert.True(retrait.Note < choisie.Note, $"éteinte, la passe vers l'avant doit être mieux notée que le retrait : {choisie.Note} contre {retrait.Note}");
        (string, double)[] seuils = { ("passe_sure.pari", (choisie.Reussite + retrait.Reussite) / 2.0) };
        Partie eteinte = Jouer(SceneDuRetrait(), reglages: seuils, conduitesCoutees: true), allumee = Jouer(SceneDuRetrait(), r237: true, reglages: seuils, conduitesCoutees: true);
        Assert.Equal(d.Choix, eteinte.PremiereDecisionDeA7.Choix);
        Assert.Equal(9, eteinte.PremiereDecisionDeA7.CibleDuChoix);
        Assert.Equal("passe_sol", allumee.PremiereDecisionDeA7.Choix);
        Assert.Equal(8, allumee.PremiereDecisionDeA7.CibleDuChoix);
        Assert.Equal(string.Join(" ", eteinte.PremiereDecisionDeA7.Options.Select(o => $"{o.Option}:{o.Cible}:{o.Note:R}")), string.Join(" ", allumee.PremiereDecisionDeA7.Options.Select(o => $"{o.Option}:{o.Cible}:{o.Note:R}")));
        Assert.NotEqual(eteinte.Empreinte, allumee.Empreinte);
    }

    [Fact(DisplayName = "R237, ce qui l'arrête, même scène : la passe retenue n'est pas un pari (« passe_sure.pari » sous sa réussite), le retrait est lui-même un pari (« passe_sure.pari » au-dessus de la sienne), il n'est pas assez derrière (« retrait.recul_min » à 20 m), il est trop loin (« passe_sure.longueur_max » à 1 m), « retrait.recul_min » à 0 le garde : même empreinte qu'éteinte, sauf le dernier cas")]
    public void CeQuiLArrete()
    {
        (_, OptionNotee choisie, OptionNotee retrait) = LePariEtLeRetrait();
        double entre = (choisie.Reussite + retrait.Reussite) / 2.0;
        Partie reference = Jouer(SceneDuRetrait(), reglages: new[] { ("passe_sure.pari", entre) }, conduitesCoutees: true);
        (string Nom, (string, double)[] Seuils)[] cas =
        {
            ("pas un pari", new[] { ("passe_sure.pari", choisie.Reussite - 0.005) }),
            ("le retrait est un pari", new[] { ("passe_sure.pari", retrait.Reussite + 0.005) }),
            ("pas assez derrière", new[] { ("passe_sure.pari", entre), ("retrait.recul_min", 20.0) }),
            ("trop loin", new[] { ("passe_sure.pari", entre), ("passe_sure.longueur_max", 1.0) }),
        };
        foreach ((string nom, (string, double)[] seuils) in cas)
            Assert.True(Jouer(SceneDuRetrait(), reglages: seuils, conduitesCoutees: true).Empreinte == Jouer(SceneDuRetrait(), r237: true, reglages: seuils, conduitesCoutees: true).Empreinte, nom);
        Assert.NotEqual(reference.Empreinte, Jouer(SceneDuRetrait(), r237: true, reglages: new[] { ("passe_sure.pari", entre), ("retrait.recul_min", 0.0) }, conduitesCoutees: true).Empreinte);
    }

    [Fact(DisplayName = "R237, le partenaire est devant : A8 en (70 ; 3), devant A7 : allumée, même empreinte qu'éteinte (le retrait n'est pas une passe vers l'avant)")]
    public void UnPartenaireDevantNEstPasUnRetrait()
    {
        (_, OptionNotee choisie, OptionNotee retrait) = LePariEtLeRetrait();
        (string, double)[] seuils = { ("passe_sure.pari", (choisie.Reussite + retrait.Reussite) / 2.0) };
        Assert.Equal(Jouer(SceneDuRetrait(70.0), reglages: seuils, conduitesCoutees: true).Empreinte, Jouer(SceneDuRetrait(70.0), r237: true, reglages: seuils, conduitesCoutees: true).Empreinte);
    }

    // ------------------------------------------------------------------ les interrupteurs et les réglages

    [Fact(DisplayName = "R237, l'interrupteur : éteint par défaut dans le moteur ; la clé « r237-passe-de-retrait » du balayage n'allume que la sienne ; le plan « lot-30 » existe ; le réglage lu par la Décision est dans la liste des réglages")]
    public void Interrupteurs_()
    {
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Assert.False(m.AvecPasseDeRetrait);
        Interrupteurs.Appliquer(m, new[] { "r237-passe-de-retrait" });
        Assert.True(m.AvecPasseDeRetrait);
        Assert.False(m.AvecPasseSure);
        Assert.False(m.AvecChoixDuLob);
        Assert.Contains("lot-30", Plans.Noms);
        Assert.Equal(new InterrupteursDuLot30(false), InterrupteursDuLot30.Eteints);
        Assert.Single(InterrupteursDuLot30.ReglagesLusParLaDecision);
        Assert.All(InterrupteursDuLot30.ReglagesLusParLaDecision, nom => Assert.Contains(nom, NomsDesReglages.Tous));
    }

    [Fact(DisplayName = "R237, la valeur de départ dans le fichier de réglages : « retrait.recul_min » 10 m")]
    public void LaValeurDuFichier()
    {
        ReglagesDuMoteur r = PreparationDuMatch.Preparer(Depot.Racine, "agents", "base").Reglages;
        Assert.Equal(10.0, r.Demander("retrait.recul_min"));
    }

    [Fact(DisplayName = "R237, le réglage : une valeur négative arrête le match avant de jouer, en français, en nommant la clé")]
    public void LeReglageRefuse()
    {
        ErreurDEntree e = Assert.Throws<ErreurDEntree>(() => Jouer(SceneDuRetrait(), r237: true, reglages: new[] { ("retrait.recul_min", -1.0) }));
        Assert.Contains("retrait.recul_min", e.Message);
        Assert.Contains("donnees/reglages/agents.json", e.Message);
    }
}
