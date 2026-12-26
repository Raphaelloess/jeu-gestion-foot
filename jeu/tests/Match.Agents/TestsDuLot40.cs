using System.Globalization;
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
/// Lot 40 « la passe risquée est rare et le marqueur du receveur ne coupe pas la ligne » (R251 et R252 : Decision/LeLot40.cs, LaLigneDePasse.cs).
/// Les scènes sont les quatre passes de la graine 1 jugées par Raphaël (ScenesDuLot39.cs, copie de « s125 », plus17 allumée). Les valeurs attendues viennent de la
/// géométrie de chaque scène et des formules des règles, pas d'un résultat de match. Les réglages de R251 sont changés scène par scène (« reglages » de la situation) :
/// confiance de base 0 (le passeur de note 50 n'est jamais confiant) ou 1 (toujours), écart de visée toléré 0 ou 100 m.
/// </summary>
public class TestsDuLot40
{
    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    private static string[] LotsDePlus17() =>
        File.ReadAllText(Path.Combine(Depot.Racine, "..", "qualite", "balayage", "2026-12-23", "candidate-plus17-r247.txt")).Trim().Split(',');

    private static string F(double x) => x.ToString(Invariant);

    [Flags]
    private enum Regles { Aucune = 0, R249 = 1, R250 = 2, R251 = 4, R252 = 8 }

    /// <summary>La première décision du porteur « passeur » de A sur la scène donnée (ScenesDuLot39), plus17 et les règles demandées ; « reglages » : valeurs du fichier changées pour cette scène.</summary>
    private static DecisionNotee PremiereDecision((string, int, double, double, double, double)[] scene, int passeur, Regles regles, params (string Nom, double Valeur)[] reglages) =>
        PremiereDecision(scene, passeur, regles, null, reglages);

    /// <summary>Comme ci-dessus, avec la note de passe du passeur (les autres joueurs gardent 50).</summary>
    private static DecisionNotee PremiereDecision((string, int, double, double, double, double)[] scene, int passeur, Regles regles, double? notePasse, params (string Nom, double Valeur)[] reglages) =>
        JouerLaScene(scene, passeur, regles, notePasse, 1, reglages).Decisions.Where(d => d.Equipe == "A" && d.Numero == passeur).OrderBy(d => d.Pas).First();

    /// <summary>La scène jouée dix pas avec la graine donnée : toutes les décisions notées et les événements du journal.</summary>
    private static (List<DecisionNotee> Decisions, List<Evenement> Evenements) JouerLaScene((string, int, double, double, double, double)[] scene, int passeur, Regles regles, double? notePasse, long graine, params (string Nom, double Valeur)[] reglages) =>
        JouerLaScene(scene, passeur, regles, notePasse, graine, 10, reglages);

    private static (List<DecisionNotee> Decisions, List<Evenement> Evenements) JouerLaScene((string, int, double, double, double, double)[] scene, int passeur, Regles regles, double? notePasse, long graine, int duree, params (string Nom, double Valeur)[] reglages)
    {
        string racine = Depot.CopieDesDonnees();
        try
        {
            string chemin = Path.Combine(racine, "donnees", "situations", "s125.json");
            JsonObject o = JsonNode.Parse(File.ReadAllText(chemin))!.AsObject();
            var joueurs = new JsonArray();
            var deplacements = new JsonArray();
            foreach ((string equipe, int numero, double u, double v, double vu, double vv) in scene)
            {
                bool porteur = equipe == "A" && numero == passeur;
                bool court = !porteur && (Math.Abs(vu) > 0.05 || Math.Abs(vv) > 0.05);
                joueurs.Add(JsonNode.Parse($"{{\"equipe\":\"{equipe}\",\"numero\":{numero},\"statut\":\"{(porteur ? "libre" : court ? "deplace" : "fige")}\",\"position\":[{F(u)},{F(v)}],\"poste\":null,\"vitesse\":[0,0],\"cible\":null,\"allure\":null,\"geste\":null,\"attributs\":{{{(porteur && notePasse != null ? "\"passe\":" + F(notePasse.Value) : "")}}}}}"));
                if (!court) continue;
                double u0 = u - 0.1 * vu, v0 = v - 0.1 * vv;
                deplacements.Add(JsonNode.Parse($"{{\"qui\":{{\"equipe\":\"{equipe}\",\"numero\":{numero}}},\"du_pas\":0,\"au_pas\":10,\"depart\":[{F(u0)},{F(v0)}],\"arrivee\":[{F(u0 + vu)},{F(v0 + vv)}]}}"));
            }
            o["joueurs"] = joueurs;
            o["deplacements"] = deplacements;
            o["duree"] = duree;
            o["ballon"]!["porteur"] = JsonNode.Parse($"{{\"equipe\":\"A\",\"numero\":{passeur}}}");
            if (reglages.Length > 0)
            {
                var r = new JsonObject();
                foreach ((string nom, double valeur) in reglages) r[nom] = valeur;
                o["reglages"] = r;
            }
            File.WriteAllText(chemin, o.ToJsonString());
            var donnees = new DonneesDuJeu(racine);
            var decisions = new List<DecisionNotee>();
            var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus) { NotesDuPorteur = decisions.Add };
            Interrupteurs.Appliquer(m, LotsDePlus17());
            m.AvecElanDuDefenseur = regles.HasFlag(Regles.R249);
            m.AvecEcranSurLaLobee = regles.HasFlag(Regles.R250);
            m.AvecPasseRisqueeRare = regles.HasFlag(Regles.R251);
            m.AvecMarqueurDuReceveur = regles.HasFlag(Regles.R252);
            EntreeDuMatch entree = CommandeSituation.Entree(donnees, m, donnees.LireSituation("s125"), graine);
            List<LigneDuJournal> lignes = JournalDuMatch.Jouer(m, entree).Select(l => l.Ligne).ToList();
            return (decisions, lignes.OfType<Evenement>().ToList());
        }
        finally
        {
            try { Directory.Delete(racine, recursive: true); } catch (IOException) { }
        }
    }

    private static OptionNotee Option(DecisionNotee d, string option, int cible) =>
        d.Options.Single(o => o.Option == option && o.Cible == cible);


    private static double Reglage(string nom)
    {
        ReglagesLus lus = new DonneesDuJeu(Depot.Racine).LireReglages("agents", NomsDesReglages.Tous);
        return lus.Valeurs.Single(v => v.Nom == nom).Valeur;
    }

    private static ReglagesDeLaLigne Ligne()
    {
        ReglagesLus lus = new DonneesDuJeu(Depot.Racine).LireReglages("agents", NomsDesReglages.Tous);
        var lecteur = new LecteurDeReglages(new ReglagesDuMoteur(lus.Valeurs.Select(v => new KeyValuePair<string, double>(v.Nom, v.Valeur))));
        var p = new ReglagesDuPorteur(lecteur);
        var d = new ReglagesDeLaDefense(lecteur);
        return new ReglagesDeLaLigne(p.Roulement, p.PasseVitesseArrivee, p.PasseVitesseMax, p.MargeLigne, d.ControleRayon, p.ControleRayonSurpris);
    }

    // ------------------------------------------------------------------ R252 : le marqueur du receveur ne coupe pas la ligne

    [Fact(DisplayName = "R252, le cas 4 de la graine 1 (A7 vers A11, pas 16003) : éteinte, R249 baisse la réussite de la passe courte de 0,834 à 0,579 (fermeture 0,511) à cause de B2, qui court vers le receveur et y arrive juste après le ballon ; allumée, la fermeture retombe à 0 et la réussite à 0,834, au bit près d'avant R249")]
    public void LeCasQuatre()
    {
        OptionNotee avant = Option(PremiereDecision(ScenesDuLot39.Cas4, 7, Regles.Aucune), "passe_sol", 11);
        OptionNotee elan = Option(PremiereDecision(ScenesDuLot39.Cas4, 7, Regles.R249), "passe_sol", 11);
        OptionNotee corrigee = Option(PremiereDecision(ScenesDuLot39.Cas4, 7, Regles.R249 | Regles.R252), "passe_sol", 11);
        Assert.Equal(0.0, avant.Fermeture!.Value);
        Assert.InRange(elan.Fermeture!.Value, 0.4, 0.6);
        Assert.True(elan.Reussite < 0.6, $"R249 seule : {elan.Reussite}");
        Assert.Equal(0.0, corrigee.Fermeture!.Value);
        Assert.Equal(avant.Reussite, corrigee.Reussite);
        Assert.Equal(avant.NoteSansBruit, corrigee.NoteSansBruit);
    }

    [Fact(DisplayName = "R252, le cas 3 reste corrigé : B4 coupe la ligne de la passe longue au milieu (à plus de 4 m du receveur) ; R249 + R252 gardent la fermeture 1 et la réussite 0,253 de R249 seule")]
    public void LeCasTroisResteCorrige()
    {
        OptionNotee elan = Option(PremiereDecision(ScenesDuLot39.Cas3, 10, Regles.R249), "passe_sol", 11);
        OptionNotee les_deux = Option(PremiereDecision(ScenesDuLot39.Cas3, 10, Regles.R249 | Regles.R252), "passe_sol", 11);
        Assert.Equal(1.0, les_deux.Fermeture!.Value);
        Assert.Equal(elan.Reussite, les_deux.Reussite);
        Assert.True(les_deux.Reussite < 0.3, $"{les_deux.Reussite}");
    }

    [Fact(DisplayName = "R252 seule, sans R249 : aucun défenseur n'est lu avec sa vitesse, rien ne change, option par option (cas 3 et cas 4)")]
    public void SansR249RienNeChange()
    {
        foreach (((string, int, double, double, double, double)[] scene, int passeur) in new[] { (ScenesDuLot39.Cas3, 10), (ScenesDuLot39.Cas4, 7) })
        {
            DecisionNotee eteinte = PremiereDecision(scene, passeur, Regles.Aucune), seule = PremiereDecision(scene, passeur, Regles.R252);
            Assert.Equal(eteinte.Options.Count, seule.Options.Count);
            for (int i = 0; i < eteinte.Options.Count; i++)
            {
                Assert.Equal(eteinte.Options[i].Reussite, seule.Options[i].Reussite);
                Assert.Equal(eteinte.Options[i].Note, seule.Options[i].Note);
            }
        }
    }

    [Fact(DisplayName = "R252, la ligne : un défenseur lancé qui vient sur le receveur et y arrive après le ballon (retard entre 0 et la marge) ferme la ligne sans la règle (fermeture > 0) et ne la ferme plus avec elle (0) ; celui qui y arrive avant le ballon la ferme toujours (1) ; un défenseur à l'arrêt n'est pas touché")]
    public void LaLigneLueAvecLaZoneDuReceveur()
    {
        ReglagesDeLaLigne r = Ligne();
        PassePrevue passe = LaLigneDePasse.Prevoir(r, 0, 0, 20, 0, A50(20, 0));
        double zone = Reglage("pression.rayon");
        // La rencontre du receveur (le receveur vient au-devant du ballon) n'est pas à 20 m : les défenseurs se placent par rapport à elle.
        double uw = passe.Rencontre.U;
        Assert.InRange(uw, 8.0, 19.0);
        // Un défenseur lancé vers le receveur : on cherche, à sa vitesse de 7 m/s en travers, la place où il arrive juste après le ballon.
        double? trouvee = null;
        for (double y = 4.0; y <= 30.0; y += 0.05)
        {
            (double f, double retard) = LaLigneDePasse.FermetureDUnAdversaire(r, passe, A50(uw, y, 0, -7));
            if (f > 0.2 && f < 0.8 && retard > 0.0) { trouvee = y; break; }
        }
        Assert.NotNull(trouvee);
        double y0 = trouvee!.Value;
        (double sans, _) = LaLigneDePasse.FermetureDUnAdversaire(r, passe, A50(uw, y0, 0, -7));
        (double avec, _) = LaLigneDePasse.FermetureDUnAdversaire(r, passe, A50(uw, y0, 0, -7) with { ZoneDuReceveur = zone });
        Assert.InRange(sans, 0.2, 0.8);
        Assert.Equal(0.0, avec);
        // Arrivé avant le ballon (plus près de la ligne), il la ferme : la zone n'y change rien.
        (double avant, double retardAvant) = LaLigneDePasse.FermetureDUnAdversaire(r, passe, A50(uw, 3.0, 0, -3));
        (double avantAvecZone, _) = LaLigneDePasse.FermetureDUnAdversaire(r, passe, A50(uw, 3.0, 0, -3) with { ZoneDuReceveur = zone });
        Assert.Equal(1.0, avant);
        Assert.True(retardAvant <= 0.0, $"{retardAvant}");
        Assert.Equal(1.0, avantAvecZone);
        // À l'arrêt : le calcul d'avant, au bit près, zone ou non.
        Assert.Equal(LaLigneDePasse.FermetureDUnAdversaire(r, passe, A50(uw, y0)), LaLigneDePasse.FermetureDUnAdversaire(r, passe, A50(uw, y0) with { ZoneDuReceveur = zone }));
    }

    private static AdversaireDeLaLigne A50(double u, double v, double vu = 0.0, double vv = 0.0) => new(u, v, 0.7, 4.0, 7.0, vu, vv);

    // ------------------------------------------------------------------ R251 : la passe risquée est rare et millimétrée

    private static (string Nom, double Valeur)[] Confiance(double base_, double ecartMax, params (string, double)[] plus) =>
        new[] { ("risque.confiance_base", base_), ("risque.ecart_max", ecartMax) }.Concat(plus).ToArray();

    [Fact(DisplayName = "R251, le cas 2 de la graine 1 (A10 vers A11, lobée de 26 m, B4 collé à A10 sur sa ligne) : sans la règle le passeur joue la lobée ; allumée, un passeur de note 50 (confiance de base 0) ne la tente pas, un passeur toujours confiant (confiance 1) ne la tente pas non plus à 26 m avec l'écart de visée du fichier (1,3 m pour 0,35 m), et la tente quand l'écart toléré est large : alors la décision est celle d'avant, au bit près")]
    public void LeCasDeux()
    {
        DecisionNotee eteinte = PremiereDecision(ScenesDuLot39.Cas2, 10, Regles.Aucune);
        Assert.Equal("passe_lobee", eteinte.Choix);
        Assert.Equal(11, eteinte.CibleDuChoix);
        // Pas confiant : jamais tentée.
        DecisionNotee peur = PremiereDecision(ScenesDuLot39.Cas2, 10, Regles.R251, Confiance(0.0, 100.0));
        Assert.NotEqual("passe_lobee", peur.Choix);
        // Confiant mais pas assez précis : l'écart de visée du fichier.
        DecisionNotee imprecis = PremiereDecision(ScenesDuLot39.Cas2, 10, Regles.R251, Confiance(1.0, Reglage("risque.ecart_max")));
        Assert.NotEqual("passe_lobee", imprecis.Choix);
        Assert.Equal("temporisation", imprecis.Choix);
        // Confiant et précis : la lobée se joue, la décision est exactement celle d'avant (le tirage de confiance vient après tous ceux du bruit).
        DecisionNotee tentee = PremiereDecision(ScenesDuLot39.Cas2, 10, Regles.R251, Confiance(1.0, 100.0));
        Assert.Equal(eteinte.Choix, tentee.Choix);
        Assert.Equal(eteinte.CibleDuChoix, tentee.CibleDuChoix);
        for (int i = 0; i < eteinte.Options.Count; i++) Assert.Equal(eteinte.Options[i].Note, tentee.Options[i].Note);
    }

    [Fact(DisplayName = "R251, le cas 1 de la graine 1 (A9 vers A10, lobée de 29 m, un adversaire à 0,92 m de A9) : la lobée est une option risquée (écran) ; le passeur de note 50 ne la tente pas, même confiant, à 29 m")]
    public void LeCasUn()
    {
        // La scène éteinte n'a pas la lobée comme choix (temporisation) : on lit les options. Allumée, jamais « passe_lobee » vers A10 quel que soit le tirage.
        foreach (double confiance in new[] { 0.0, 1.0 })
        {
            DecisionNotee d = PremiereDecision(ScenesDuLot39.Cas1, 9, Regles.R251, Confiance(confiance, Reglage("risque.ecart_max")));
            Assert.False(d.Choix == "passe_lobee" && d.CibleDuChoix == 10, $"confiance {confiance} : {d.Choix} {d.CibleDuChoix}");
        }
    }

    [Fact(DisplayName = "R251, la passe au sol à ligne coupée : avec R249 et la perte de ligne ramenée à 0 (pour que la passe garde sa note), A10 du cas 2 joue A3 (fermeture 1) ; allumée, le passeur de note 50 sans confiance ne la joue pas, confiant il la joue si l'écart de visée de la passe (distance × tan(2° × E)) est sous l'écart toléré et ne la joue pas s'il est au-dessus")]
    public void LaPasseAuSolACoupee()
    {
        var sansPerte = new[] { ("passe.perte_ligne", 0.0) };
        DecisionNotee eteinte = PremiereDecision(ScenesDuLot39.Cas2, 10, Regles.R249, sansPerte);
        Assert.Equal("passe_sol", eteinte.Choix);
        Assert.Equal(3, eteinte.CibleDuChoix);
        OptionNotee o = Option(eteinte, "passe_sol", 3);
        Assert.True(o.Fermeture!.Value >= Reglage("risque.fermeture_min"), $"fermeture {o.Fermeture}");
        // L'écart de visée de cette passe : E = (1 + part_pression × pression) × (1 + part_course × course) × (base − note) ; A10 est arrêté.
        double e = (1.0 + Reglage("execution.part_pression") * eteinte.Pression) * (Reglage("execution.base_technique") - 0.5);
        double angle = Reglage("passe.erreur_angle") * e * Math.PI / 180.0;
        double ecart = o.Longueur * Math.Tan(angle);
        Assert.InRange(ecart, 0.3, 3.0);
        Assert.NotEqual("passe_sol", PremiereDecision(ScenesDuLot39.Cas2, 10, Regles.R249 | Regles.R251, sansPerte.Concat(Confiance(0.0, 100.0)).ToArray()).Choix);
        Assert.NotEqual("passe_sol", PremiereDecision(ScenesDuLot39.Cas2, 10, Regles.R249 | Regles.R251, sansPerte.Concat(Confiance(1.0, ecart - 0.02)).ToArray()).Choix);
        DecisionNotee tentee = PremiereDecision(ScenesDuLot39.Cas2, 10, Regles.R249 | Regles.R251, sansPerte.Concat(Confiance(1.0, ecart + 0.02)).ToArray());
        Assert.Equal("passe_sol", tentee.Choix);
        Assert.Equal(3, tentee.CibleDuChoix);
    }

    [Fact(DisplayName = "R251, la confiance vient de la note de passe : avec une confiance de base de 0,5 et « risque.confiance_passe » 1, un passeur de note 0 a une confiance de 0 (il ne tente jamais) et un passeur de note 100 de 1 (il tente toujours, si sa précision le permet) ; la décision de la lobée du cas 2 en dépend")]
    public void LaConfianceVientDeLaNote()
    {
        // « passe_sure.pari » à presque 0 : R235 (plus17) ne remplace pas la lobée par une passe sûre, le passeur tient son pari.
        var reglages = new[] { ("risque.confiance_base", 0.5), ("risque.confiance_passe", 1.0), ("risque.ecart_max", 100.0), ("passe_sure.pari", 0.001) };
        DecisionNotee nul = PremiereDecision(ScenesDuLot39.Cas2, 10, Regles.R251, 0.0, reglages);
        DecisionNotee elite = PremiereDecision(ScenesDuLot39.Cas2, 10, Regles.R251, 100.0, reglages);
        Assert.Equal("refuse", nul.PariRisque);
        Assert.Equal("tente", elite.PariRisque);
        // À note 50, un gain de la note n'ajoute rien : la confiance reste la base (1 ici, donc il tente).
        DecisionNotee moyen = PremiereDecision(ScenesDuLot39.Cas2, 10, Regles.R251, Confiance(1.0, 100.0, ("risque.confiance_passe", 5.0)));
        Assert.Equal("tente", moyen.PariRisque);
    }

    [Fact(DisplayName = "R251, la précision vient de la note de passe : à écart toléré égal (1,2 m) et confiance acquise, le passeur de note 100 (E divisé par deux : 0,95 m pour la lobée de 26 m du cas 2) tente la lobée sous écran et le passeur de note 50 (1,9 m) ne la tente pas")]
    public void LaPrecisionVientDeLaNote()
    {
        var reglages = new[] { ("risque.confiance_base", 1.0), ("risque.ecart_max", 1.2), ("passe_sure.pari", 0.001) };
        DecisionNotee moyen = PremiereDecision(ScenesDuLot39.Cas2, 10, Regles.R251, reglages);
        DecisionNotee elite = PremiereDecision(ScenesDuLot39.Cas2, 10, Regles.R251, 100.0, reglages);
        Assert.Equal("refuse", moyen.PariRisque);
        Assert.Equal("tente", elite.PariRisque);
        Assert.Equal("passe_lobee", elite.Choix);
    }

    [Fact(DisplayName = "R251, le tirage est fait avant le refus : sur la scène du cas 2, une décision refusée et une décision tentée ont fait le même nombre de tirages du bruit (les notes des options sont les mêmes, option par option)")]
    public void TireD_AbordRefuseEnsuite()
    {
        DecisionNotee refusee = PremiereDecision(ScenesDuLot39.Cas2, 10, Regles.R251, Confiance(0.0, 100.0));
        DecisionNotee tentee = PremiereDecision(ScenesDuLot39.Cas2, 10, Regles.R251, Confiance(1.0, 100.0));
        Assert.Equal(tentee.Options.Count, refusee.Options.Count);
        for (int i = 0; i < tentee.Options.Count; i++) Assert.Equal(tentee.Options[i].Note, refusee.Options[i].Note);
    }

    [Fact(DisplayName = "R251, une option qui n'est pas risquée n'est jamais refusée : le cas 4 (conduite vers le but, la passe courte est à ligne ouverte) est décidé comme sans la règle, quels que soient la confiance et l'écart")]
    public void UneOptionSureNEstPasRefusee()
    {
        DecisionNotee eteinte = PremiereDecision(ScenesDuLot39.Cas4, 7, Regles.Aucune);
        foreach (var rg in new[] { Confiance(0.0, 0.0), Confiance(1.0, 100.0) })
        {
            DecisionNotee d = PremiereDecision(ScenesDuLot39.Cas4, 7, Regles.R251, rg);
            Assert.Equal(eteinte.Choix, d.Choix);
            Assert.Equal(eteinte.CibleDuChoix, d.CibleDuChoix);
        }
    }

    [Fact(DisplayName = "R251, les notes du porteur disent ce que la règle a fait : « pari_risque » vaut « refuse » (passeur sans confiance), « tente » (confiant et précis), et n'existe pas règle éteinte ni sur une décision dont l'option retenue n'est pas risquée ; la ligne du fichier des notes ne porte le champ que dans ces deux cas")]
    public void LesNotesDisentLePari()
    {
        Assert.Null(PremiereDecision(ScenesDuLot39.Cas2, 10, Regles.Aucune).PariRisque);
        DecisionNotee refuse = PremiereDecision(ScenesDuLot39.Cas2, 10, Regles.R251, Confiance(0.0, 100.0));
        DecisionNotee tente = PremiereDecision(ScenesDuLot39.Cas2, 10, Regles.R251, Confiance(1.0, 100.0));
        Assert.Equal("refuse", refuse.PariRisque);
        Assert.Equal("tente", tente.PariRisque);
        Assert.Null(PremiereDecision(ScenesDuLot39.Cas4, 7, Regles.R251, Confiance(0.0, 0.0)).PariRisque);
        Assert.Contains("\"pari_risque\":\"refuse\"", NotesDuPorteurEnFichier.Ligne(refuse));
        Assert.Contains("\"pari_risque\":\"tente\"", NotesDuPorteurEnFichier.Ligne(tente));
        Assert.DoesNotContain("pari_risque", NotesDuPorteurEnFichier.Ligne(PremiereDecision(ScenesDuLot39.Cas2, 10, Regles.Aucune)));
    }

    // ------------------------------------------------------------------ les interrupteurs, les clés, le plan, les valeurs

    [Fact(DisplayName = "R251 et R252, interrupteurs, match : la graine 42 éteinte garde l'empreinte d'avant le lot (6adb.4c65.52ef), la 18 aussi (6902.564c.223a) ; R251 allumée seule donne une autre empreinte ; R252 seule (sans R249) garde celle d'avant")]
    public void InterrupteurMatchs()
    {
        string Match(long graine, bool r251, bool r252)
        {
            PreparationDuMatch preparation = PreparationDuMatch.Preparer(Depot.Racine, null, null);
            var moteur = (MoteurAgents)preparation.Moteur;
            moteur.AvecPasseRisqueeRare = r251;
            moteur.AvecMarqueurDuReceveur = r252;
            return ((Fin)JournalDuMatch.Jouer(moteur, preparation.Entree(graine, true)).Select(l => l.Ligne).Last()).Empreinte;
        }
        Assert.Equal("6adb.4c65.52ef", Match(42, false, false));
        Assert.Equal("6902.564c.223a", Match(18, false, false));
        Assert.Equal("6adb.4c65.52ef", Match(42, false, true));
        Assert.NotEqual("6adb.4c65.52ef", Match(42, true, false));
    }

    [Fact(DisplayName = "R251 et R252, les clés « r251-passe-risquee-rare » et « r252-marqueur-du-receveur » allument chacune leur interrupteur seul, le plan « lot-40 » existe, l'interrupteur éteint est celui d'avant, et les quatre valeurs « risque.* » valent 0,5, 0,1, 1 et 0,35 dans le fichier (lues par la Décision)")]
    public void ClesEtPlan()
    {
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Assert.False(m.AvecPasseRisqueeRare);
        Assert.False(m.AvecMarqueurDuReceveur);
        Interrupteurs.Appliquer(m, new[] { "r251-passe-risquee-rare" });
        Assert.True(m.AvecPasseRisqueeRare);
        Assert.False(m.AvecMarqueurDuReceveur);
        Assert.False(m.AvecElanDuDefenseur);
        var n = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Interrupteurs.Appliquer(n, new[] { "r252-marqueur-du-receveur" });
        Assert.True(n.AvecMarqueurDuReceveur);
        Assert.False(n.AvecPasseRisqueeRare);
        Assert.Contains("lot-40", Plans.Noms);
        Assert.Equal(new InterrupteursDuLot40(false, false), InterrupteursDuLot40.Eteints);
        Assert.Equal(new[] { "risque.fermeture_min", "risque.confiance_base", "risque.confiance_passe", "risque.ecart_max" }, InterrupteursDuLot40.ReglagesLusParLaDecision);
        Assert.All(InterrupteursDuLot40.ReglagesLusParLaDecision, nom => Assert.Contains(nom, NomsDesReglages.Tous));
        Assert.Equal(0.5, Reglage("risque.fermeture_min"), 9);
        Assert.Equal(0.1, Reglage("risque.confiance_base"), 9);
        Assert.Equal(1.0, Reglage("risque.confiance_passe"), 9);
        Assert.Equal(0.35, Reglage("risque.ecart_max"), 9);
    }

    [Theory(DisplayName = "R251, la valeur refusée : « risque.fermeture_min » hors de 0 exclu à 1, « risque.confiance_base » hors de 0 à 1, « risque.confiance_passe » ou « risque.ecart_max » négative arrête le match avant de jouer, en français, en nommant la clé et le fichier")]
    [InlineData("risque.fermeture_min", 0.0)]
    [InlineData("risque.fermeture_min", 1.5)]
    [InlineData("risque.confiance_base", -0.1)]
    [InlineData("risque.confiance_base", 1.5)]
    [InlineData("risque.confiance_passe", -1.0)]
    [InlineData("risque.ecart_max", -0.5)]
    public void ValeurRefusee(string cle, double valeur)
    {
        string racine = Depot.CopieDesDonnees();
        try
        {
            string chemin = Path.Combine(racine, "donnees", "situations", "s125.json");
            JsonObject o = JsonNode.Parse(File.ReadAllText(chemin))!.AsObject();
            o["reglages"] = new JsonObject { [cle] = valeur };
            File.WriteAllText(chemin, o.ToJsonString());
            var donnees = new DonneesDuJeu(racine);
            var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
            ErreurDEntree e = Assert.Throws<ErreurDEntree>(() => JournalDuMatch.Jouer(m, CommandeSituation.Entree(donnees, m, donnees.LireSituation("s125"), 1)).Select(l => l.Ligne).ToList());
            Assert.Contains(cle, e.Message);
            Assert.Contains("donnees/reglages/agents.json", e.Message);
        }
        finally
        {
            try { Directory.Delete(racine, recursive: true); } catch (IOException) { }
        }
    }
}
