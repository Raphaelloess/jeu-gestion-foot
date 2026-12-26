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
/// Lot 39 « le passeur lit ce qui ferme sa ligne » (R249, l'élan du défenseur ; R250, l'écran sur la passe lobée : Decision/LeLot39.cs, LaLigneDePasse.cs).
/// Le lot n'a ni fichier de situation ni clé « regles_allumees » : les interrupteurs s'allument par le moteur, et les scènes sont les quatre passes de la graine 1
/// que Raphaël a jugées le 26/12 (ScenesDuLot39.cs : les 22 joueurs, leur place et leur vitesse au pas d'avant la passe), posées dans une copie de « s125 » (les
/// joueurs qui courent sont déplacés en ligne droite à leur vitesse relevée, au statut « deplace », pour que la première décision les voie courir).
/// La configuration est plus17 (candidate-plus17-r247.txt), avec ou sans les deux règles. Les valeurs attendues viennent de la géométrie de chaque scène et des
/// formules des règles, pas d'un résultat de match ; seule la scène de la passe de la graine 1 donne les nombres cités dans le LISEZMOI.
/// </summary>
public class TestsDuLot39
{
    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    private static string[] LotsDePlus17() =>
        File.ReadAllText(Path.Combine(Depot.Racine, "..", "qualite", "balayage", "2026-12-23", "candidate-plus17-r247.txt")).Trim().Split(',');

    private static string F(double x) => x.ToString(Invariant);

    /// <summary>La première décision du porteur « passeur » de A sur la scène donnée, règles allumées ou non, ou « Empreinte » du match de la scène.</summary>
    private static DecisionNotee PremiereDecision((string, int, double, double, double, double)[] scene, int passeur, bool r249, bool r250, bool plus17 = true)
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
                joueurs.Add(JsonNode.Parse($"{{\"equipe\":\"{equipe}\",\"numero\":{numero},\"statut\":\"{(porteur ? "libre" : court ? "deplace" : "fige")}\",\"position\":[{F(u)},{F(v)}],\"poste\":null,\"vitesse\":[0,0],\"cible\":null,\"allure\":null,\"geste\":null,\"attributs\":{{}}}}"));
                if (!court) continue;
                // Le joueur court en ligne droite pendant dix pas, à sa vitesse relevée ; au pas 1, l'état que lit la première décision (au pas 2), il est en (u ; v).
                double u0 = u - 0.1 * vu, v0 = v - 0.1 * vv;
                deplacements.Add(JsonNode.Parse($"{{\"qui\":{{\"equipe\":\"{equipe}\",\"numero\":{numero}}},\"du_pas\":0,\"au_pas\":10,\"depart\":[{F(u0)},{F(v0)}],\"arrivee\":[{F(u0 + vu)},{F(v0 + vv)}]}}"));
            }
            o["joueurs"] = joueurs;
            o["deplacements"] = deplacements;
            o["duree"] = 10;
            o["ballon"]!["porteur"] = JsonNode.Parse($"{{\"equipe\":\"A\",\"numero\":{passeur}}}");
            File.WriteAllText(chemin, o.ToJsonString());
            var donnees = new DonneesDuJeu(racine);
            var decisions = new List<DecisionNotee>();
            var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus) { NotesDuPorteur = decisions.Add };
            if (plus17) Interrupteurs.Appliquer(m, LotsDePlus17());
            m.AvecElanDuDefenseur = r249;
            m.AvecEcranSurLaLobee = r250;
            EntreeDuMatch entree = CommandeSituation.Entree(donnees, m, donnees.LireSituation("s125"), 1);
            JournalDuMatch.Jouer(m, entree).Select(l => l.Ligne).ToList();
            return decisions.Where(d => d.Equipe == "A" && d.Numero == passeur).OrderBy(d => d.Pas).First();
        }
        finally
        {
            try { Directory.Delete(racine, recursive: true); } catch (IOException) { }
        }
    }

    private static OptionNotee Option(DecisionNotee d, string option, int cible) =>
        d.Options.Single(o => o.Option == option && o.Cible == cible);

    /// <summary>Une copie de la scène où le joueur (équipe, numéro) est placé en (u ; v) à la vitesse (vu ; vv).</summary>
    private static (string, int, double, double, double, double)[] Avec((string, int, double, double, double, double)[] scene, string equipe, int numero, double u, double v, double vu, double vv) =>
        scene.Select(j => j.Item1 == equipe && j.Item2 == numero ? (equipe, numero, u, v, vu, vv) : j).ToArray();

    private static double Reglage(string nom)
    {
        ReglagesLus lus = new DonneesDuJeu(Depot.Racine).LireReglages("agents", NomsDesReglages.Tous);
        return lus.Valeurs.Single(v => v.Nom == nom).Valeur;
    }

    // ------------------------------------------------------------------ R249 : l'élan du défenseur

    [Fact(DisplayName = "R249, la durée d'un joueur lancé : DureeDeCourse.Lancee à vitesse nulle redonne DepartArrete ; lancé à 5 m/s, 3 m se courent en 0,5 s (racine(25 + 2 × 4 × 3) = 7, (7 − 5) / 4) et 5 m en 0,5 + 2 / 7 s ; lancé à la pointe, x / pointe")]
    public void DureeDUnJoueurLance()
    {
        foreach (double x in new[] { 0.5, 3.0, 7.0, 20.0 })
            Assert.Equal(DureeDeCourse.DepartArrete(x, 4.0, 7.0), DureeDeCourse.Lancee(x, 0.0, 4.0, 7.0), 12);
        Assert.Equal(0.5, DureeDeCourse.Lancee(3.0, 5.0, 4.0, 7.0), 12);
        Assert.Equal(0.5 + 2.0 / 7.0, DureeDeCourse.Lancee(5.0, 5.0, 4.0, 7.0), 12);
        Assert.Equal(10.0 / 7.0, DureeDeCourse.Lancee(10.0, 9.0, 4.0, 7.0), 12);
        Assert.Equal(0.0, DureeDeCourse.Lancee(0.0, 5.0, 4.0, 7.0));
        // Une vitesse négative (il s'éloigne) n'aide pas : comme à l'arrêt.
        Assert.Equal(DureeDeCourse.DepartArrete(4.0, 4.0, 7.0), DureeDeCourse.Lancee(4.0, -3.0, 4.0, 7.0), 12);
    }

    private static ReglagesDeLaLigne Ligne()
    {
        ReglagesLus lus = new DonneesDuJeu(Depot.Racine).LireReglages("agents", NomsDesReglages.Tous);
        var lecteur = new LecteurDeReglages(new ReglagesDuMoteur(lus.Valeurs.Select(v => new KeyValuePair<string, double>(v.Nom, v.Valeur))));
        var p = new ReglagesDuPorteur(lecteur);
        var d = new ReglagesDeLaDefense(lecteur);
        return new ReglagesDeLaLigne(p.Roulement, p.PasseVitesseArrivee, p.PasseVitesseMax, p.MargeLigne, d.ControleRayon, p.ControleRayonSurpris);
    }

    /// <summary>Un adversaire aux attributs 50 (réaction 0,7 s, 4 m/s², 7 m/s), en (u ; v), à la vitesse (vu ; vv).</summary>
    private static AdversaireDeLaLigne A50(double u, double v, double vu = 0.0, double vv = 0.0) =>
        new(u, v, 0.7, 4.0, 7.0, vu, vv);

    [Fact(DisplayName = "R249, la ligne : un défenseur à 5,5 m de la ligne qui court vers elle à 7 m/s y est en 0,8 s, avant le passage du ballon (retard sous 0, f = 1) ; arrêté à la même place, il n'y est qu'après plus de 2 s (retard au-dessus de la marge, f = 0) ; vitesse nulle : le calcul d'avant, au bit près")]
    public void LaLigneLueAvecL_Elan()
    {
        ReglagesDeLaLigne r = Ligne();
        // Passe au sol de (0 ; 0) vers un receveur en (20 ; 0), le défenseur en (12 ; 5,5).
        PassePrevue passe = LaLigneDePasse.Prevoir(r, 0, 0, 20, 0, A50(20, 0));
        (double fArrete, double retardArrete) = LaLigneDePasse.FermetureDUnAdversaire(r, passe, A50(12, 5.5));
        (double fLance, double retardLance) = LaLigneDePasse.FermetureDUnAdversaire(r, passe, A50(12, 5.5, 0, -7));
        Assert.Equal(0.0, fArrete);
        Assert.True(retardArrete > r.Marge, $"arrêté : {retardArrete}");
        // 0,7 s de réaction à 7 m/s : il est en (12 ; 0,6) (4,9 m parcourus), dans le rayon de contact du point (12 ; 0), où le ballon n'arrive qu'après 0,8 s.
        Assert.Equal(1.0, fLance);
        Assert.True(retardLance <= 0.0, $"lancé : {retardLance}");
        // Un défenseur lancé qui s'éloigne de la ligne n'est pas plus près d'elle qu'à l'arrêt.
        (double fLoin, double retardLoin) = LaLigneDePasse.FermetureDUnAdversaire(r, passe, A50(12, 5.5, 0, 7));
        Assert.Equal(0.0, fLoin);
        Assert.True(retardLoin >= retardArrete - 1e-9, $"qui s'éloigne : {retardLoin} contre {retardArrete}");
        // Les deux vitesses à zéro : exactement le calcul d'avant (la même valeur, au bit près).
        Assert.Equal(retardArrete, LaLigneDePasse.FermetureDUnAdversaire(r, passe, new AdversaireDeLaLigne(12, 5.5, 0.7, 4.0, 7.0)).Retard);
    }

    [Fact(DisplayName = "R249, le ballon passe sur lui pendant sa réaction : un défenseur lancé qui croise la ligne à l'instant où le ballon y passe (à moins de « controle.rayon_surpris » de sa course en ligne droite) touche le ballon : retard nul, f = 1")]
    public void LeBallonPasseSurLuiPendantSaReaction()
    {
        ReglagesDeLaLigne r = Ligne();
        PassePrevue passe = LaLigneDePasse.Prevoir(r, 0, 0, 20, 0, A50(20, 0));
        // Passe à 14 m/s environ au départ : à 3 m du passeur à peu près à 0,2 s. Le défenseur est en (3 ; 1) et court en travers de la ligne à 5 m/s :
        // à 0,2 s il est en (3 ; 0). Le ballon et lui sont au même point, à moins de 0,4 m.
        AdversaireDeLaLigne a = A50(3, 1.0, 0, -5);
        (double f, double retard) = LaLigneDePasse.FermetureDUnAdversaire(r, passe, a);
        Assert.Equal(1.0, f);
        Assert.True(retard <= 0.0, $"retard {retard}");
    }

    [Fact(DisplayName = "R249, le cas 3 de la graine 1 (A10 vers A11, pas 31248) : éteinte, la passe est jugée sûre (fermeture 0) ; allumée, B4 et B3 qui courent vers sa ligne la ferment (fermeture 1) et la réussite estimée perd exactement « passe.perte_ligne » × l'écart de fermeture ; la passe lobée n'est pas touchée")]
    public void LeCasTrois()
    {
        DecisionNotee eteinte = PremiereDecision(ScenesDuLot39.Cas3, 10, false, false);
        DecisionNotee allumee = PremiereDecision(ScenesDuLot39.Cas3, 10, true, false);
        OptionNotee avant = Option(eteinte, "passe_sol", 11), apres = Option(allumee, "passe_sol", 11);
        Assert.Equal(0.0, avant.Fermeture!.Value);
        Assert.Equal(1.0, apres.Fermeture!.Value);
        Assert.Equal(Reglage("passe.perte_ligne") * (apres.Fermeture!.Value - avant.Fermeture!.Value), avant.Reussite - apres.Reussite, 9);
        Assert.True(avant.Reussite > 0.7, $"éteinte : {avant.Reussite}");
        Assert.True(apres.Reussite < 0.3, $"allumée : {apres.Reussite}");
        // Allumée, la passe du cas 3 n'est plus dans les meilleures options du porteur (éteinte, elle est à égalité avec la meilleure, la temporisation : 0,1012 pour 0,1013 ; c'est elle que le match avait tirée).
        Assert.InRange(eteinte.Options.Max(o => o.NoteSansBruit) - avant.NoteSansBruit, 0.0, 0.001);
        Assert.True(allumee.Options.Count(o => o.NoteSansBruit > apres.NoteSansBruit) >= 3, $"allumée, {allumee.Options.Count(o => o.NoteSansBruit > apres.NoteSansBruit)} options seulement valent plus que la passe du cas 3");
        Assert.True(allumee.Options.Max(o => o.NoteSansBruit) > apres.NoteSansBruit, "la meilleure option allumée vaut plus que la passe du cas 3 (qui a perdu en note)");
        // La passe lobée n'est pas lue par R249 : mêmes réussites, option par option.
        foreach (OptionNotee l in eteinte.Options.Where(o => o.Option == "passe_lobee"))
            Assert.Equal(l.Reussite, allumee.Options.Single(o => o.Option == "passe_lobee" && o.Cible == l.Cible).Reussite);
    }

    [Fact(DisplayName = "R249, le cas 4 de la graine 1 (A7 vers A11, pas 16003) : la passe courte est encore une option (réussite estimée au-dessus de 0,5) mais B3, qui court vers sa ligne, la ferme à moitié (fermeture entre 0 et 1) : la graduation de « passe.marge_ligne », pas un veto")]
    public void LeCasQuatre()
    {
        OptionNotee avant = Option(PremiereDecision(ScenesDuLot39.Cas4, 7, false, false), "passe_sol", 11);
        OptionNotee apres = Option(PremiereDecision(ScenesDuLot39.Cas4, 7, true, false), "passe_sol", 11);
        Assert.Equal(0.0, avant.Fermeture!.Value);
        Assert.InRange(apres.Fermeture!.Value, 0.2, 0.8);
        Assert.True(apres.Reussite > 0.5 && apres.Reussite < avant.Reussite, $"{avant.Reussite} puis {apres.Reussite}");
    }

    [Fact(DisplayName = "R249, un défenseur arrêté ne change rien : sur le cas 3 où B4 et B3 sont remis à l'arrêt, les notes allumée et éteinte sont les mêmes, option par option")]
    public void UnDefenseurArreteNeChangeRien()
    {
        var scene = ScenesDuLot39.Cas3.Select(j => j.Item1 == "B" ? (j.Item1, j.Item2, j.Item3, j.Item4, 0.0, 0.0) : j).ToArray();
        DecisionNotee eteinte = PremiereDecision(scene, 10, false, false), allumee = PremiereDecision(scene, 10, true, false);
        Assert.Equal(eteinte.Options.Count, allumee.Options.Count);
        for (int i = 0; i < eteinte.Options.Count; i++)
        {
            Assert.Equal(eteinte.Options[i].Reussite, allumee.Options[i].Reussite);
            Assert.Equal(eteinte.Options[i].Note, allumee.Options[i].Note);
        }
    }

    // ------------------------------------------------------------------ R250 : l'écran sur la passe lobée

    [Fact(DisplayName = "R250, les cas 1 et 2 de la graine 1 (A9 vers A10, pas 14905 ; A10 vers A11, pas 26207) : un adversaire est sur la ligne de la passe lobée, à moins de 3 m du passeur : sa réussite estimée baisse exactement de « lobee.perte_ecran » ; la passe au sol vers le même receveur ne change pas")]
    public void LesCasUnEtDeux()
    {
        double perte = Reglage("lobee.perte_ecran");
        foreach (((string, int, double, double, double, double)[] scene, int passeur, int vise) in new[] { (ScenesDuLot39.Cas1, 9, 10), (ScenesDuLot39.Cas2, 10, 11) })
        {
            DecisionNotee eteinte = PremiereDecision(scene, passeur, false, false), allumee = PremiereDecision(scene, passeur, false, true);
            Assert.Equal(Option(eteinte, "passe_lobee", vise).Reussite - perte, Option(allumee, "passe_lobee", vise).Reussite, 9);
            Assert.Equal(Option(eteinte, "passe_sol", vise).Reussite, Option(allumee, "passe_sol", vise).Reussite);
        }
    }

    [Fact(DisplayName = "R250, l'écran se mesure : le défenseur du cas 2 à plus de 3 m du passeur, derrière lui, ou à plus de 1,5 m de la ligne ne gêne plus la passe lobée (même réussite allumée et éteinte) ; à 2,95 m de lui et à 1,4 m de la ligne, il la gêne")]
    public void L_EcranSeMesure()
    {
        // Cas 2 : A10 porte en (u ; v) ; sa passe lobée va vers A11. On place B4 par rapport à la ligne du passeur au point visé.
        var cas2 = ScenesDuLot39.Cas2;
        (double ua, double va) = (cas2.Single(j => j.Item1 == "A" && j.Item2 == 10).Item3, cas2.Single(j => j.Item1 == "A" && j.Item2 == 10).Item4);
        var a11 = cas2.Single(j => j.Item1 == "A" && j.Item2 == 11);
        // Le point visé de la passe (R37) : la place du receveur plus sa vitesse × (distance / « passe.vitesse_estimee »).
        double duree = Math.Sqrt((a11.Item3 - ua) * (a11.Item3 - ua) + (a11.Item4 - va) * (a11.Item4 - va)) / Reglage("passe.vitesse_estimee");
        double ub = a11.Item3 + a11.Item5 * duree, vb = a11.Item4 + a11.Item6 * duree;
        double dx = ub - ua, dy = vb - va, n = Math.Sqrt(dx * dx + dy * dy), ex = dx / n, ey = dy / n;
        double perte = Reglage("lobee.perte_ecran");
        // Tous les autres adversaires de champ sont à l'arrêt, loin de la ligne et DEVANT le receveur (sinon A11 serait hors-jeu et la passe ne serait plus une option).
        double[] largeurs = { -33, -27, -21, -15, 15, 21, 27, 33, -30, 30 };
        var vide = cas2.Select(j => j.Item1 == "B" && j.Item2 != 1 ? ("B", j.Item2, j.Item2 <= 9 ? 95.0 : 100.0, largeurs[j.Item2 - 2], 0.0, 0.0) : j).ToArray();

        double Baisse(double devant, double cote)
        {
            var scene = Avec(vide, "B", 4, ua + ex * devant - ey * cote, va + ey * devant + ex * cote, 0, 0);
            // Sans les lots de plus17 : R236 écarterait la passe lobée dont la ligne au sol est ouverte, et il n'y aurait rien à comparer.
            double sans = Option(PremiereDecision(scene, 10, false, false, plus17: false), "passe_lobee", 11).Reussite;
            double avec = Option(PremiereDecision(scene, 10, false, true, plus17: false), "passe_lobee", 11).Reussite;
            return sans - avec;
        }
        Assert.Equal(perte, Baisse(2.6, 1.4), 9);   // dans le couloir : à 2,95 m du passeur (2,6 devant, 1,4 de côté), à 1,4 m de la ligne
        Assert.Equal(0.0, Baisse(3.2, 0.0), 9);     // trop loin du passeur
        Assert.Equal(0.0, Baisse(-1.0, 0.0), 9);    // derrière le passeur, à 1 m de lui : à portée de la largeur, seul le sens l'écarte
        Assert.Equal(0.0, Baisse(2.0, 1.7), 9);     // trop loin de la ligne
    }

    // ------------------------------------------------------------------ les interrupteurs, les clés, le plan, les valeurs

    [Fact(DisplayName = "R249 et R250, interrupteurs, match : la graine 42 éteinte garde l'empreinte d'avant le lot (6adb.4c65.52ef), la 18 aussi (6902.564c.223a) ; chaque règle allumée seule donne une autre empreinte")]
    public void InterrupteurMatchs()
    {
        string Match(long graine, bool r249, bool r250)
        {
            PreparationDuMatch preparation = PreparationDuMatch.Preparer(Depot.Racine, null, null);
            var moteur = (MoteurAgents)preparation.Moteur;
            moteur.AvecElanDuDefenseur = r249;
            moteur.AvecEcranSurLaLobee = r250;
            return ((Fin)JournalDuMatch.Jouer(moteur, preparation.Entree(graine, true)).Select(l => l.Ligne).Last()).Empreinte;
        }
        Assert.Equal("6adb.4c65.52ef", Match(42, false, false));
        Assert.Equal("6902.564c.223a", Match(18, false, false));
        Assert.NotEqual("6adb.4c65.52ef", Match(42, true, false));
        Assert.NotEqual("6adb.4c65.52ef", Match(42, false, true));
    }

    [Fact(DisplayName = "R249 et R250, les clés « r249-elan-du-defenseur » et « r250-ecran-sur-la-lobee » allument chacune leur interrupteur seul, le plan « lot-39 » existe, l'interrupteur éteint est celui d'avant, et les trois valeurs « lobee.ecran_* », « lobee.perte_ecran » valent 3, 1,5 et 0,3 dans le fichier (lues par la Décision)")]
    public void ClesEtPlan()
    {
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Assert.False(m.AvecElanDuDefenseur);
        Assert.False(m.AvecEcranSurLaLobee);
        Interrupteurs.Appliquer(m, new[] { "r249-elan-du-defenseur" });
        Assert.True(m.AvecElanDuDefenseur);
        Assert.False(m.AvecEcranSurLaLobee);
        Assert.False(m.AvecInterceptionsManquees);
        var n = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Interrupteurs.Appliquer(n, new[] { "r250-ecran-sur-la-lobee" });
        Assert.True(n.AvecEcranSurLaLobee);
        Assert.False(n.AvecElanDuDefenseur);
        Assert.Contains("lot-39", Plans.Noms);
        Assert.Equal(new InterrupteursDuLot39(false, false), InterrupteursDuLot39.Eteints);
        Assert.Equal(new[] { "lobee.ecran_distance", "lobee.ecran_largeur", "lobee.perte_ecran" }, InterrupteursDuLot39.ReglagesLusParLaDecision);
        Assert.All(InterrupteursDuLot39.ReglagesLusParLaDecision, nom => Assert.Contains(nom, NomsDesReglages.Tous));
        Assert.Equal(3.0, Reglage("lobee.ecran_distance"), 9);
        Assert.Equal(1.5, Reglage("lobee.ecran_largeur"), 9);
        Assert.Equal(0.3, Reglage("lobee.perte_ecran"), 9);
    }

    [Theory(DisplayName = "R250, la valeur refusée : « lobee.perte_ecran » hors de 0 à 1, « lobee.ecran_distance » ou « lobee.ecran_largeur » négative arrête le match avant de jouer, en français, en nommant la clé et le fichier")]
    [InlineData("lobee.perte_ecran", -0.1)]
    [InlineData("lobee.perte_ecran", 1.5)]
    [InlineData("lobee.ecran_distance", -1.0)]
    [InlineData("lobee.ecran_largeur", -1.0)]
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
