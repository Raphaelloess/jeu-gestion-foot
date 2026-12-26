using System.Text.Json.Nodes;
using Jeu.Commande;
using Jeu.Commande.Balayage;
using Jeu.Commande.Commandes;
using Jeu.Donnees;
using Jeu.Match.Agents;
using Jeu.Match.Agents.Etat;
using Jeu.Match.Agents.Physique;
using Jeu.Match.Contrat;
using Jeu.Noyau;
using Xunit;

namespace Jeu.Tests.Agents;

/// <summary>
/// Lot 36 « le défenseur ne touche pas à coup sûr la passe au sol qui file » (R246 : LesInterceptionsManquees.cs). Pas de fichier de situation
/// propre : la scène est « s22 » (A7 en (50 ; 0) passe au sol à A10 en (70 ; 0), sans erreur ; B6, anticipation 90, est seul adversaire) dont
/// on déplace B6 sur la ligne, en (60 ; 0,3), pour que la passe passe à 0,3 m de lui. Les valeurs attendues viennent de la formule, calculée dans
/// le test, pas d'un résultat de match.
/// </summary>
public class TestsDuLot36
{
    private sealed record Partie(List<LigneDuJournal> Lignes, CompteursDuLot36 Compteurs)
    {
        public Evenement[] Faits => Lignes.OfType<Evenement>().ToArray();
        public Evenement Passe => Faits.First(e => e.Genre == "passe");
        public string Empreinte => ((Fin)Lignes[^1]).Empreinte;
    }

    private static Partie Jouer(bool r246, long graine = 1, Action<JsonObject>? changer = null, string situation = "s22")
    {
        string racine = Depot.CopieDesDonnees();
        try
        {
            string chemin = Path.Combine(racine, "donnees", "situations", situation + ".json");
            JsonObject o = JsonNode.Parse(File.ReadAllText(chemin))!.AsObject();
            changer?.Invoke(o);
            File.WriteAllText(chemin, o.ToJsonString());
            var donnees = new DonneesDuJeu(racine);
            var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus) { AvecInterceptionsManquees = r246 };
            EntreeDuMatch entree = CommandeSituation.Entree(donnees, m, donnees.LireSituation(situation), graine);
            var lignes = JournalDuMatch.Jouer(m, entree).Select(l => l.Ligne).ToList();
            return new Partie(lignes, m.CompteursDuLot36!);
        }
        finally
        {
            try { Directory.Delete(racine, recursive: true); } catch (IOException) { }
        }
    }

    /// <summary>B6 posé sur la ligne de la passe, à 0,3 m d'elle ; le reste de s22 ne change pas ; des réglages imposés si on en donne.</summary>
    private static Action<JsonObject> BSurLaLigne(params (string Nom, double Valeur)[] reglages) => o =>
    {
        foreach (JsonNode? j in o["joueurs"]!.AsArray())
            if (j!["equipe"]!.GetValue<string>() == "B" && j["numero"]!.GetValue<int>() == 6)
                j["poste"] = new JsonArray(60, 0.3);
        if (reglages.Length == 0) return;
        var r = new JsonObject();
        foreach ((string nom, double valeur) in reglages) r[nom] = valeur;
        o["reglages"] = r;
    };

    // ------------------------------------------------------------------ R246 : la formule

    [Theory(DisplayName = "R246, la formule (calcul de tête) : 1 − exp(−taux × (avance + demi-corde) ÷ vitesse) ; en plein centre à 10 m/s avec le taux 4,3 : 1 − exp(−0,86) ; un ballon plus lent est plus souvent touché ; à 0,6 m de l'axe la demi-corde est 0,8 ; taux nul : 0 ; ballon à l'arrêt, ou qui ne passe pas dans le cercle : 1 (la règle n'y touche pas) ; déjà passé : 0")]
    [InlineData(1.0, 0.0, 1.0, 10.0, 4.3, 0.57684)]
    [InlineData(1.0, 0.0, 1.0, 5.0, 4.3, 0.82093)]
    [InlineData(1.0, 0.0, 1.0, 20.0, 4.3, 0.34949)]
    [InlineData(1.0, 0.6, 0.8, 10.0, 4.3, 0.49742)]
    [InlineData(1.0, 0.0, 1.0, 10.0, 0.0, 0.0)]
    [InlineData(1.0, 0.0, 1.0, 0.0, 4.3, 1.0)]
    [InlineData(1.0, 1.0, 0.0, 10.0, 4.3, 1.0)]
    [InlineData(1.0, 0.0, -1.5, 10.0, 4.3, 0.0)]
    public void R246_LaFormule(double rayon, double distance, double avance, double vitesse, double taux, double attendu)
    {
        double calcule = Math.Abs(distance) >= rayon || vitesse <= 0.0 ? 1.0
            : avance + Math.Sqrt(rayon * rayon - distance * distance) <= 0.0 ? 0.0
            : 1.0 - Math.Exp(-taux * (avance + Math.Sqrt(rayon * rayon - distance * distance)) / vitesse);
        Assert.Equal(calcule, PhysiqueDuPas.ChanceDeToucherLeBallonQuiFile(rayon, distance, avance, vitesse, taux), 9);
        Assert.Equal(attendu, PhysiqueDuPas.ChanceDeToucherLeBallonQuiFile(rayon, distance, avance, vitesse, taux), 4);
    }

    // ------------------------------------------------------------------ R246 sur S22

    [Fact(DisplayName = "R246, S22 (B6 sur la ligne, à 0,3 m) : éteinte, B6 coupe la passe (« interceptee » ou « contree ») et aucun compteur ne bouge ; allumée avec le taux 0, il ne la touche jamais, A10 la reçoit, au même pas de frappe, et B6 n'a tiré sa chance qu'UNE fois (il ne retente pas au pas suivant)")]
    public void R246_S22_ManqueeSansRetenter()
    {
        Partie eteinte = Jouer(false, changer: BSurLaLigne());
        Assert.Contains(eteinte.Passe.Issue, new[] { "interceptee", "contree" });
        Assert.Equal((0L, 0L), (eteinte.Compteurs.Tires, eteinte.Compteurs.Manques));

        Partie allumee = Jouer(true, changer: BSurLaLigne(("interception.taux", 0.0)));
        Assert.Equal("recue", allumee.Passe.Issue);
        Assert.Equal(eteinte.Passe.Pas, allumee.Passe.Pas);
        Assert.Equal((1L, 1L), (allumee.Compteurs.Tires, allumee.Compteurs.Manques));
        Assert.DoesNotContain(allumee.Faits, e => e.Genre == "controle" && e.Equipe == "B");
        Assert.NotEqual(eteinte.Empreinte, allumee.Empreinte);
    }

    [Fact(DisplayName = "R246, S22 : avec le taux 100 (chance de 0,999997 à 15 m/s), B6 touche la passe comme éteinte sur 10 graines : même issue, même pas de fin ; une chance tirée par graine, aucune manquée")]
    public void R246_S22_TauxGrand()
    {
        for (long graine = 1; graine <= 10; graine++)
        {
            Partie eteinte = Jouer(false, graine, BSurLaLigne());
            Partie allumee = Jouer(true, graine, BSurLaLigne(("interception.taux", 100.0)));
            Assert.Equal(eteinte.Passe.Issue, allumee.Passe.Issue);
            Assert.Equal(eteinte.Passe.ChampPropre("pas_fin")!.EnReel(), allumee.Passe.ChampPropre("pas_fin")!.EnReel());
            Assert.Equal((1L, 0L), (allumee.Compteurs.Tires, allumee.Compteurs.Manques));
        }
    }

    [Fact(DisplayName = "R246, S22 avec la valeur du fichier (4,3) : sur 40 graines, B6 manque la passe dans une part de cas entre 20 % et 80 % (la chance vaut environ 0,43 à cette vitesse et à 0,3 m de la ligne) et chaque manquée donne la passe reçue par A10")]
    public void R246_S22_UnePartDeManques()
    {
        int manques = 0;
        for (long graine = 1; graine <= 40; graine++)
        {
            Partie p = Jouer(true, graine, BSurLaLigne());
            Assert.Equal(1L, p.Compteurs.Tires);
            if (p.Compteurs.Manques == 1)
            {
                manques++;
                Assert.Equal("recue", p.Passe.Issue);
            }
            else Assert.Contains(p.Passe.Issue, new[] { "interceptee", "contree" });
        }
        Assert.InRange(manques, 8, 32);
    }

    [Fact(DisplayName = "R246, ce qu'elle ne touche pas : une passe lobée (S22 avec trajectoire « lobee ») ne tire aucune chance, taux 0 ou non")]
    public void R246_PasUnePasseAuSol()
    {
        Partie lobee = Jouer(true, 1, o =>
        {
            BSurLaLigne(("interception.taux", 0.0))(o);
            foreach (JsonNode? j in o["joueurs"]!.AsArray())
                if (j!["equipe"]!.GetValue<string>() == "A" && j["numero"]!.GetValue<int>() == 7)
                    j["geste"]!["parametres"]!["trajectoire"] = "lobee";
        });
        Assert.Equal("lobee", lobee.Passe.ChampPropre("trajectoire")!.EnTexte());
        Assert.Equal((0L, 0L), (lobee.Compteurs.Tires, lobee.Compteurs.Manques));
    }

    [Fact(DisplayName = "R246, ce qu'elle ne touche pas : le partenaire visé (A10) ne tire aucune chance : un adversaire absent de la ligne (B6 en (62 ; 20)), taux 0, la passe est reçue et aucune chance n'est tirée")]
    public void R246_PasLeVise()
    {
        Partie p = Jouer(true, 1, o =>
        {
            BSurLaLigne(("interception.taux", 0.0))(o);
            foreach (JsonNode? j in o["joueurs"]!.AsArray())
                if (j!["equipe"]!.GetValue<string>() == "B" && j["numero"]!.GetValue<int>() == 6)
                    j["poste"] = new JsonArray(62, 20);
        });
        Assert.Equal("recue", p.Passe.Issue);
        Assert.Equal((0L, 0L), (p.Compteurs.Tires, p.Compteurs.Manques));
    }

    // ------------------------------------------------------------------ l'interrupteur, la clé, le plan, la valeur du fichier

    [Fact(DisplayName = "R246, interrupteur, match : éteinte (le jeu), la graine 42 garde l'empreinte d'avant le lot (6adb.4c65.52ef) et aucun compteur ne bouge ; allumée, le match a une autre empreinte, des chances tirées et une part seulement manquée")]
    public void R246_InterrupteurMatchs()
    {
        (string, CompteursDuLot36) Match(bool r246)
        {
            PreparationDuMatch preparation = PreparationDuMatch.Preparer(Depot.Racine, null, null);
            var moteur = (MoteurAgents)preparation.Moteur;
            moteur.AvecInterceptionsManquees = r246;
            var lignes = JournalDuMatch.Jouer(moteur, preparation.Entree(42, true)).Select(l => l.Ligne).ToList();
            return (((Fin)lignes[^1]).Empreinte, moteur.CompteursDuLot36!);
        }
        (string eteinte, CompteursDuLot36 c0) = Match(false);
        (string allumee, CompteursDuLot36 c1) = Match(true);
        Assert.Equal("6adb.4c65.52ef", eteinte);
        Assert.Equal((0L, 0L), (c0.Tires, c0.Manques));
        Assert.NotEqual(eteinte, allumee);
        Assert.True(c1.Tires > 0 && c1.Manques > 0 && c1.Manques < c1.Tires, $"tirées {c1.Tires}, manquées {c1.Manques}");
    }

    [Fact(DisplayName = "R246, la clé « r246-interceptions-manquees » allume l'interrupteur seul, le plan « lot-36 » existe, l'interrupteur éteint est celui d'avant, et la valeur « interception.taux » du fichier est 4,3 (lue par la Physique, dans la liste des réglages)")]
    public void R246_CleEtPlan()
    {
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Assert.False(m.AvecInterceptionsManquees);
        Interrupteurs.Appliquer(m, new[] { "r246-interceptions-manquees" });
        Assert.True(m.AvecInterceptionsManquees);
        Assert.False(m.AvecTetesDeDegagement);
        Assert.False(m.AvecTirDevantSansAttendre);
        Assert.Contains("lot-36", Plans.Noms);
        Assert.Equal(new InterrupteursDuLot36(false), InterrupteursDuLot36.Eteints);
        Assert.Equal(new[] { "interception.taux" }, InterrupteursDuLot36.ReglagesLusParLaPhysique);
        Assert.All(InterrupteursDuLot36.ReglagesLusParLaPhysique, nom => Assert.Contains(nom, NomsDesReglages.Tous));
        var donnees = new DonneesDuJeu(Depot.Racine);
        var lecteur = new LecteurDeReglages(CommandeSituation.Entree(donnees, new MoteurAgents(Moteurs.ReglagesTactiquesNonLus), donnees.LireSituation("s22"), 1).ReglagesMoteur);
        Assert.Equal(4.3, lecteur.Demander("interception.taux"), 9);
    }

    [Theory(DisplayName = "R246, la valeur refusée : « interception.taux » hors de 0 à 100 (négative, ou 101) arrête le match avant de jouer, en français, en nommant la clé et le fichier")]
    [InlineData(-1.0)]
    [InlineData(101.0)]
    public void R246_ValeurRefusee(double valeur)
    {
        ErreurDEntree e = Assert.Throws<ErreurDEntree>(() => Jouer(false, 1, BSurLaLigne(("interception.taux", valeur))));
        Assert.Contains("interception.taux", e.Message);
        Assert.Contains("donnees/reglages/agents.json", e.Message);
    }
}
