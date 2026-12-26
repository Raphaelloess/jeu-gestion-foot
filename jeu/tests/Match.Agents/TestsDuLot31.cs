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
/// Lot 31 « le coût d'une perte et le retrait hors du tiers offensif » (R238 et R240 : LeLot31.cs, ValeurDuJeu.cs, LeLot30.cs). Le lot n'a
/// ni fichier de situation ni clé « regles_allumees » : les interrupteurs s'allument par le moteur, et la scène est celle du dépôt
/// (« s125 »), retouchée dans une copie des données effacée aussitôt.
///
/// LA SCÈNE (comme au lot 30) : A7 tient le ballon au centre (60 ; 0) et décide au pas 2 ; A9 est figé en (85 ; 4), à 25,3 m devant lui ;
/// A8 est figé en (45 ; 3), à 15,1 m derrière lui ; B4 est figé loin de toute ligne. Dans le tiers offensif (R240), la même scène est
/// décalée de 11 m (B4 en (100 ; −25), pour que A9 reste en jeu) : A7 en (71 ; 0), A9 en (96 ; 4), A8 en (56 ; 3) ; le tiers offensif commence à 70 m (2/3 de 105 m).
///
/// D'OÙ VIENNENT LES NOMBRES : le seuil du pari se lit dans les notes de la première décision (comme au lot 30) ; le plancher du coût
/// d'une perte (R238) est la valeur du fichier. Aucun test ne porte sur un taux à atteindre.
/// </summary>
public class TestsDuLot31
{
    private sealed record Partie(List<DecisionNotee> Decisions, string Empreinte)
    {
        public DecisionNotee PremiereDecisionDeA7 => Decisions.Where(d => d.Equipe == "A" && d.Numero == 7).OrderBy(d => d.Pas).First();
    }

    private static Partie Jouer(Action<JsonObject> changer, bool r237 = false, bool r238 = false, bool r240 = false, bool valeurDuJeu = false, long graine = 1,
        IEnumerable<(string Nom, double Valeur)>? reglages = null, bool conduitesCoutees = false)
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
            var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus)
            {
                AvecPasseDeRetrait = r237, AvecCoutDUnePerte = r238, AvecRetraitHorsTiersOffensif = r240, NotesDuPorteur = decisions.Add,
            };
            // Les notes de valeur (Q, Qadv) n'existent que si R140 à R148 sont allumées (chantier 3) : seulement pour les cas de R238.
            if (valeurDuJeu) m.AvecValeurDuJeu = true;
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
    private static Action<JsonObject> SceneDuRetrait(double decalage = 0.0) => o =>
    {
        Placer(o, "A", 7, 60 + decalage, 0);
        o["joueurs"]!.AsArray().Select(j => j!.AsObject()).Single(j => (string)j["equipe"]! == "A" && (int)j["numero"]! == 7)["statut"] = "libre";
        Placer(o, "A", 9, 85 + decalage, 4);
        AjouterUnPartenaire(o, 8, 45 + decalage, 3);
        Placer(o, "B", 4, decalage > 0.0 ? 100 : 96, -25);
    };

    /// <summary>Les options d'une décision, pour les messages d'échec.</summary>
    private static string Decrire(DecisionNotee d) =>
        $"choix {d.Choix} {d.CibleDuChoix} ; " + string.Join(" | ", d.Options.Select(o => $"{o.Option} {o.Cible} p={o.Reussite:F2} f={o.Fermeture:F2} L={o.Longueur:F1} n={o.Note:F4}"));

    /// <summary>
    /// Près du but adverse la temporisation vaut plus que la passe vers A9 (0,27 contre 0,23 à 71 m) : pour que le choix soit une passe,
    /// l'usure de la temporisation (« temporisation.usure ») est fortement relevée et son délai (« temporisation.delai_usure ») mis à 0.
    /// Dans la scène du milieu du terrain, rien de tel.
    /// </summary>
    private static (string, double)[] Avec(double decalage, params (string, double)[] reglages) =>
        decalage > 0.0 ? reglages.Append(("temporisation.usure", 10.0)).Append(("temporisation.delai_usure", 0.0)).ToArray() : reglages;

    /// <summary>Le seuil du pari qui sépare la passe vers A9 (retenue éteinte) de la passe de retrait vers A8, lu dans les notes de la scène.</summary>
    private static (string, double)[] SeuilDuPari(double decalage)
    {
        DecisionNotee d = Jouer(SceneDuRetrait(decalage), reglages: Avec(decalage), conduitesCoutees: true).PremiereDecisionDeA7;
        OptionNotee? choisie = d.Options.FirstOrDefault(o => o.Option == d.Choix && o.Cible == d.CibleDuChoix && (o.Option == "passe_sol" || o.Option == "passe_lobee"));
        Assert.True(choisie != null && choisie.Cible == 9, Decrire(d));
        OptionNotee? retrait = d.Options.FirstOrDefault(o => o.Option == "passe_sol" && o.Cible == 8);
        Assert.True(retrait != null && retrait.Reussite > choisie!.Reussite, Decrire(d));
        return Avec(decalage, ("passe_sure.pari", (choisie.Reussite + retrait.Reussite) / 2.0));
    }

    // ------------------------------------------------------------------ R238 : le coût d'une perte

    [Fact(DisplayName = "R238, le coût d'une perte : allumée, la valeur de la perte (Qadv) de chaque option notée vaut celle d'éteinte moins « valeur.plancher » ; la liste des options et leur réussite ne changent pas, leur valeur Q ne baisse pas ; la note d'une passe qui peut être perdue monte")]
    public void LeCoutDUnePerte()
    {
        double plancher = PreparationDuMatch.Preparer(Depot.Racine, "agents", "base").Reglages.Demander("valeur.plancher");
        DecisionNotee eteinte = Jouer(SceneDuRetrait(), valeurDuJeu: true).PremiereDecisionDeA7, allumee = Jouer(SceneDuRetrait(), valeurDuJeu: true, r238: true).PremiereDecisionDeA7;
        Assert.Equal(eteinte.Options.Count, allumee.Options.Count);
        int comptees = 0;
        for (int i = 0; i < eteinte.Options.Count; i++)
        {
            OptionNotee e = eteinte.Options[i], a = allumee.Options[i];
            Assert.Equal((e.Option, e.Cible), (a.Option, a.Cible));
            Assert.Equal(e.Reussite, a.Reussite);
            if (e.Valeur == null) { Assert.Null(a.Valeur); continue; }
            Assert.NotNull(a.Valeur);
            comptees++;
            Assert.True(Math.Abs(e.Valeur.QAdv - plancher - a.Valeur!.QAdv) < 1e-12, $"{e.Option} {e.Cible} {e.Valeur.Composante}/{a.Valeur.Composante} : éteinte {e.Valeur.QAdv:R} allumée {a.Valeur.QAdv:R} plancher {plancher} ; pas {eteinte.Pas}/{allumee.Pas} pos {eteinte.X},{eteinte.Y}/{allumee.X},{allumee.Y}");
            Assert.True(a.Valeur.QAdv >= -1e-12, $"le coût d'une perte ne doit pas être négatif : {a.Valeur.QAdv}");
            // Q lit lui-même la perte du lieu (net(X ; g) = g × X − (1 − g) × Qadv) : il peut monter, jamais baisser.
            Assert.True(a.Valeur.Q >= e.Valeur.Q - 1e-12, $"{e.Option} {e.Cible} : Q {a.Valeur.Q:R} contre {e.Valeur.Q:R}");
            if (e.Reussite < 1.0 && (e.Option == "passe_sol" || e.Option == "passe_lobee"))
                Assert.True(a.NoteSansBruit > e.NoteSansBruit, $"{e.Option} {e.Cible} : {a.NoteSansBruit} contre {e.NoteSansBruit}");
        }
        Assert.True(comptees >= 3, "la scène doit avoir au moins trois options à valeur notée : " + Decrire(eteinte));
    }

    [Fact(DisplayName = "R238, un interrupteur n'éteint que sa règle : sans R140 à R148 (aucune valeur de perte lue), R238 allumée donne la même empreinte qu'éteinte")]
    public void SansLaValeurDuJeuElleNeChangeRien()
    {
        Assert.Equal(Jouer(SceneDuRetrait(), conduitesCoutees: true).Empreinte, Jouer(SceneDuRetrait(), r238: true, conduitesCoutees: true).Empreinte);
    }

    // ------------------------------------------------------------------ R240 : le retrait hors du tiers offensif

    [Fact(DisplayName = "R240, hors du tiers offensif (A7 en (60 ; 0), avant les 70 m) : allumée seule, A7 joue le retrait au sol vers A8 comme avec R237 (seuil du pari réglé entre les deux réussites, lues dans les notes) ; la note des options ne change pas")]
    public void LeRetraitHorsDuTiersOffensif()
    {
        (string, double)[] seuils = SeuilDuPari(0.0);
        Partie eteinte = Jouer(SceneDuRetrait(), reglages: seuils, conduitesCoutees: true);
        Partie r240 = Jouer(SceneDuRetrait(), r240: true, reglages: seuils, conduitesCoutees: true);
        Partie r237 = Jouer(SceneDuRetrait(), r237: true, reglages: seuils, conduitesCoutees: true);
        Assert.Equal(9, eteinte.PremiereDecisionDeA7.CibleDuChoix);
        Assert.Equal("passe_sol", r240.PremiereDecisionDeA7.Choix);
        Assert.Equal(8, r240.PremiereDecisionDeA7.CibleDuChoix);
        Assert.Equal(r237.Empreinte, r240.Empreinte);
        Assert.NotEqual(eteinte.Empreinte, r240.Empreinte);
        Assert.Equal(string.Join(" ", eteinte.PremiereDecisionDeA7.Options.Select(o => $"{o.Option}:{o.Cible}:{o.Note:R}")), string.Join(" ", r240.PremiereDecisionDeA7.Options.Select(o => $"{o.Option}:{o.Cible}:{o.Note:R}")));
    }

    [Fact(DisplayName = "R240, dans le tiers offensif (A7 en (71 ; 0), au-delà des 70 m) : R237 rend le ballon à A8, R240 ne le fait pas (A7 garde la passe vers A9, même empreinte qu'éteinte) ; R237 et R240 ensemble : R240 l'emporte (même empreinte qu'éteinte)")]
    public void DansLeTiersOffensifLeRetraitSArrete()
    {
        (string, double)[] seuils = SeuilDuPari(11.0);
        Partie eteinte = Jouer(SceneDuRetrait(11.0), reglages: seuils, conduitesCoutees: true);
        Partie r237 = Jouer(SceneDuRetrait(11.0), r237: true, reglages: seuils, conduitesCoutees: true);
        Partie r240 = Jouer(SceneDuRetrait(11.0), r240: true, reglages: seuils, conduitesCoutees: true);
        Partie deux = Jouer(SceneDuRetrait(11.0), r237: true, r240: true, reglages: seuils, conduitesCoutees: true);
        Assert.Equal(8, r237.PremiereDecisionDeA7.CibleDuChoix);
        Assert.Equal(9, eteinte.PremiereDecisionDeA7.CibleDuChoix);
        Assert.Equal(eteinte.Empreinte, r240.Empreinte);
        Assert.Equal(eteinte.Empreinte, deux.Empreinte);
        Assert.NotEqual(eteinte.Empreinte, r237.Empreinte);
    }

    [Fact(DisplayName = "R240, « retrait.tiers_offensif_depuis » à 1 : le tiers offensif n'est plus que le but même, A7 en (71 ; 0) rend le ballon à A8 comme avec R237 ; à 0,5 : A7 en (60 ; 0) n'est plus hors du tiers, même empreinte qu'éteinte")]
    public void LeSeuilDuTiersEstLu()
    {
        (string, double)[] pari = SeuilDuPari(11.0);
        Partie r237 = Jouer(SceneDuRetrait(11.0), r237: true, reglages: pari, conduitesCoutees: true);
        Partie large = Jouer(SceneDuRetrait(11.0), r240: true, reglages: pari.Append(("retrait.tiers_offensif_depuis", 1.0)).ToArray(), conduitesCoutees: true);
        Assert.Equal(r237.Empreinte, large.Empreinte);
        (string, double)[] pari0 = SeuilDuPari(0.0);
        Partie eteinte = Jouer(SceneDuRetrait(), reglages: pari0, conduitesCoutees: true);
        Partie etroit = Jouer(SceneDuRetrait(), r240: true, reglages: pari0.Append(("retrait.tiers_offensif_depuis", 0.5)).ToArray(), conduitesCoutees: true);
        Assert.Equal(eteinte.Empreinte, etroit.Empreinte);
    }

    // ------------------------------------------------------------------ les interrupteurs et les réglages

    [Fact(DisplayName = "Lot 31, les interrupteurs : éteints par défaut dans le moteur ; la clé « r238-cout-d-une-perte » n'allume que R238, « r240-retrait-hors-tiers-offensif » que R240 ; le plan « lot-31 » existe ; le réglage lu par la Décision est dans la liste des réglages")]
    public void Interrupteurs_()
    {
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Assert.False(m.AvecCoutDUnePerte);
        Assert.False(m.AvecRetraitHorsTiersOffensif);
        Interrupteurs.Appliquer(m, new[] { "r238-cout-d-une-perte" });
        Assert.True(m.AvecCoutDUnePerte);
        Assert.False(m.AvecRetraitHorsTiersOffensif);
        Assert.False(m.AvecPasseDeRetrait);
        var n = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Interrupteurs.Appliquer(n, new[] { "r240-retrait-hors-tiers-offensif" });
        Assert.True(n.AvecRetraitHorsTiersOffensif);
        Assert.False(n.AvecCoutDUnePerte);
        Assert.False(n.AvecPasseDeRetrait);
        Assert.Contains("lot-31", Plans.Noms);
        Assert.Equal(new InterrupteursDuLot31(false, false), InterrupteursDuLot31.Eteints);
        Assert.Single(InterrupteursDuLot31.ReglagesLusParLaDecision);
        Assert.All(InterrupteursDuLot31.ReglagesLusParLaDecision, nom => Assert.Contains(nom, NomsDesReglages.Tous));
    }

    [Fact(DisplayName = "R240, la valeur de départ dans le fichier de réglages : « retrait.tiers_offensif_depuis » 0,66667 (les deux tiers de la longueur)")]
    public void LaValeurDuFichier()
    {
        ReglagesDuMoteur r = PreparationDuMatch.Preparer(Depot.Racine, "agents", "base").Reglages;
        Assert.Equal(0.66667, r.Demander("retrait.tiers_offensif_depuis"));
    }

    [Theory(DisplayName = "R240, le réglage : zéro, une valeur négative ou plus grande que 1 arrête le match avant de jouer, en français, en nommant la clé")]
    [InlineData(0.0)]
    [InlineData(-0.5)]
    [InlineData(1.5)]
    public void LeReglageRefuse(double valeur)
    {
        ErreurDEntree e = Assert.Throws<ErreurDEntree>(() => Jouer(SceneDuRetrait(), r240: true, reglages: new[] { ("retrait.tiers_offensif_depuis", valeur) }));
        Assert.Contains("retrait.tiers_offensif_depuis", e.Message);
        Assert.Contains("donnees/reglages/agents.json", e.Message);
    }
}
