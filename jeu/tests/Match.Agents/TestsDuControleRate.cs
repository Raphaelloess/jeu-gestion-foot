using Jeu.Commande;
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
/// Tâche 2.2g (spécification, sous R59, « Le contrôle raté devient un geste », point 46). Comportement réel reproduit :
/// un vrai joueur perd le ballon à son premier contact environ 1 fois sur 100 à 200 au sol, 5 fois plus sur un ballon
/// aérien (comptes Wyscout, recherche/statistiques/04-passes-controles-choix.md) ; un contrôle lourd laisse filer le
/// ballon dans sa direction. Les numéros entre crochets sont ceux de la liste « Tests à écrire » de la spécification.
/// Ce sont des tests de SENS : aucun ne porte sur un total ni sur un taux de match. Les nombres attendus viennent de
/// specs/moteur-de-match/calculs/controle_rate.py (sortie : controle_rate-sortie.txt).
/// Les tests [7] et [9] sont aussi portés par S23_ControleRate et S22_Interception ; le [8] par R58_EgaliteDepasseeSansTirage.
/// </summary>
public partial class TestsDuBallonJoue
{
    /// <summary>La Physique avec les réglages du dépôt, pour appeler la formule seule.</summary>
    private static PhysiqueDuPas PhysiqueDuDepot(string? racine = null)
    {
        var donnees = new DonneesDuJeu(racine ?? Depot.Racine);
        return new PhysiqueDuPas(new LecteurDeReglages(CommandeSituation.Entree(donnees, Moteur(), donnees.LireSituation("s44"), 1).ReglagesMoteur));
    }

    /// <summary>Le premier contrôle d'une situation du dépôt, jouée par le vrai moteur.</summary>
    private static Evenement PremierControle(string situation, long graine = 1, (double U, double Z)? tirages = null) =>
        Jouer(Depot.Racine, situation, graine, tirages: tirages).OfType<Evenement>().First(e => e.Genre == "controle");

    // ------------------------------------------------------------------ [1] le sens de chaque cause, fonction seule

    [Fact(DisplayName = "R59 [1], sens, fonction seule : la chance de rater ne baisse jamais quand la vitesse monte (0 à 30 m/s), quand le ballon passe du sol à plus de 0,2 m, quand la pression monte (0 à 1), quand le manque de préparation monte (0 à 1), quand l'attribut « controle » baisse (100 à 0) ; elle monte strictement de 14 à 25 m/s, du sol à 0,63 m, de la pression 0 à 1, du manque 0 à 1 à 14,87 m/s ; elle reste entre 0 et 0,95")]
    public void R59_1_LeSensDeChaqueCause()
    {
        PhysiqueDuPas p = PhysiqueDuDepot();
        double Q(double vitesse, double hauteur, double pression, double manque, double controle) => p.ChanceDeRaterUnControle(vitesse, hauteur, pression, manque, controle).Q;
        double[] hauteurs = { 0.0, 0.2, 0.63 }, pressions = { 0.0, 0.5, 1.0 }, manques = { 0.0, 0.5, 1.0 }, controles = { 0.0, 50.0, 100.0 };
        foreach (double hauteur in hauteurs)
            foreach (double pression in pressions)
                foreach (double manque in manques)
                    foreach (double controle in controles)
                        for (int v = 0; v <= 30; v++)
                        {
                            double q = Q(v, hauteur, pression, manque, controle);
                            Assert.InRange(q, 0.0, 0.95);
                            string ou = FormattableString.Invariant($"vitesse {v}, hauteur {hauteur}, pression {pression}, manque {manque}, controle {controle}");
                            if (v < 30) Assert.True(Q(v + 1, hauteur, pression, manque, controle) >= q, "plus rapide, moins de ratés : " + ou);
                            Assert.True(Q(v, hauteur + 0.5, pression, manque, controle) >= q, "plus haut, moins de ratés : " + ou);
                            Assert.True(Q(v, hauteur, Math.Min(1.0, pression + 0.25), manque, controle) >= q, "plus pressé, moins de ratés : " + ou);
                            Assert.True(Q(v, hauteur, pression, Math.Min(1.0, manque + 0.25), controle) >= q, "moins préparé, moins de ratés : " + ou);
                            Assert.True(Q(v, hauteur, pression, manque, Math.Max(0.0, controle - 25.0)) >= q, "moins bon au contrôle, moins de ratés : " + ou);
                        }
        Assert.True(Q(25, 0, 0, 0, 50) > Q(14, 0, 0, 0, 50));
        Assert.True(Q(9, 0.63, 0, 0, 50) > Q(9, 0, 0, 0, 50));
        // À 0,2 m tout juste, le ballon est encore « au sol » : il faut dépasser « controle.hauteur_rebond ».
        Assert.Equal(Q(9, 0, 0, 0, 50), Q(9, 0.2, 0, 0, 50));
        Assert.True(Q(9, 0, 1, 0, 50) > Q(9, 0, 0, 0, 50));
        Assert.True(Q(14.87, 0, 0, 1, 50) > Q(14.87, 0, 0, 0, 50));
        Assert.True(Q(9, 0, 0, 0, 0) > Q(9, 0, 0, 0, 100));
        // Un ballon lent laisse le temps, même imprévu : à l'arrêt, la surprise ne pèse rien.
        Assert.Equal(Q(0, 0, 0, 0, 50), Q(0, 0, 0, 1, 50));
        // Le pire cas des réglages du dépôt : geste 0,005 × 5 × 5 × 3 × 1,5 = 0,5625, surprise 0,5 : 1 − 0,4375 × 0,5.
        Assert.Equal(0.78125, Q(30, 1.0, 1, 1, 0), 12);
        // Le plafond, 1 − « bornes.probabilite_min », ne se voit qu'avec une base bien plus forte (0,2, le haut de sa plage) :
        // le geste seul est plafonné à 0,95, et le tout aussi. Il n'y a plus de plancher (0,05 avant la tâche).
        string racine = Depot.CopieDesDonnees();
        EcrireReglage(racine, "controle.rate_base", "0.2");
        PhysiqueDuPas.ChanceDeRater plafond = PhysiqueDuDepot(racine).ChanceDeRaterUnControle(30, 1.0, 1, 1, 0);
        Assert.Equal((0.95, 0.95), (plafond.QGeste, plafond.Q));
        Assert.Equal(0.0025, Q(9, 0, 0, 0, 100), 12);
    }

    // ------------------------------------------------------------------ [2] les cas écrits dans la spécification

    [Theory(DisplayName = "R59 [2], les cas du tableau « Ce que cela donne », fonction seule, à 10⁻⁴ près, avec leur cause dominante")]
    [InlineData(9.0, 0.0, 0.0, 0.0, 50.0, 0.005, "aucune")]
    [InlineData(9.0, 0.0, 0.75, 0.0, 50.0, 0.0125, "pression")]
    [InlineData(15.0, 0.63, 0.0, 0.0, 50.0, 0.03125, "hauteur")]
    [InlineData(15.0, 0.63, 0.5, 0.0, 50.0, 0.0625, "hauteur")]
    [InlineData(14.87, 0.0, 0.0, 0.0, 50.0, 0.0061, "vitesse")]
    [InlineData(14.87, 0.0, 0.8075, 1.0, 50.0, 0.508, "surprise")]
    // Les mêmes lignes que controle_rate.py, partie 1 : S23 avec l'ancien frottement, et l'attribut « controle » à 0 et à 100.
    [InlineData(24.45, 0.0, 0.75, 0.0, 50.0, 0.04516, "vitesse")]
    [InlineData(9.0, 0.0, 0.0, 0.0, 0.0, 0.0075, "aucune")]
    [InlineData(9.0, 0.0, 0.0, 0.0, 100.0, 0.0025, "aucune")]
    // La cause à égalité : hauteur, puis vitesse, puis pression (H = V = 5 à 30 m/s ; V = P = 3 à 22 m/s sous pression 1).
    [InlineData(30.0, 0.63, 0.0, 0.0, 50.0, 0.125, "hauteur")]
    [InlineData(22.0, 0.0, 1.0, 0.0, 50.0, 0.045, "vitesse")]
    public void R59_2_LesCasDeLaSpecification(double vitesse, double hauteur, double pression, double manque, double controle, double attendue, string cause)
    {
        PhysiqueDuPas.ChanceDeRater c = PhysiqueDuDepot().ChanceDeRaterUnControle(vitesse, hauteur, pression, manque, controle);
        Assert.Equal(attendue, c.Q, 4);
        Assert.Equal(cause, c.Cause);
        // La surprise est une seconde chance de rater, indépendante du geste : q = 1 − (1 − q_geste)(1 − S).
        Assert.Equal(1.0 - (1.0 - c.QGeste) * (1.0 - c.Surprise), c.Q, 12);
    }

    [Fact(DisplayName = "R59, ballon à l'arrêt ou prise du gardien : aucune chance de rater, aucune cause (ce qui est écrit sur la ligne « controle » sans tirage)")]
    public void R59_SansTirage()
    {
        Assert.Equal((0.0, 0.0, PhysiqueDuPas.CauseAucune), (PhysiqueDuPas.ChanceDeRater.SansTirage.Q, PhysiqueDuPas.ChanceDeRater.SansTirage.Surprise, PhysiqueDuPas.ChanceDeRater.SansTirage.Cause));
        // S26 : le gardien provisoire prend la passe en retrait par R70, sans tirage.
        Evenement prise = PremierControle("s26");
        Assert.Equal((1, "B", "reussi", "0.0000", "\"aucune\""), (prise.Joueur!.Value, prise.Equipe, prise.Issue, Champ(prise, "chance_rate"), Champ(prise, "cause")));
    }

    // ------------------------------------------------------------------ [3] le manque de préparation

    [Fact(DisplayName = "R59 [3], le manque de préparation : anticipation 50 (7 pas de réaction), 0, 6 et 7 pas après la frappe : 1 ; 1/7 ; 0 ; le partenaire visé, au pas même de la frappe : 0. Anticipation 0 : 8 pas ; 100 : 6 pas. Le gardien provisoire lit son niveau (50) et non son attribut : 7 pas, même avec 0 d'anticipation (retouche (b) du CTO sur 2.2f)")]
    public void R59_3_LeManqueDePreparation()
    {
        string ballon = "{ \"etat\": \"libre\", \"porteur\": null, \"position\": [52.5, 0], \"hauteur\": 0, \"vitesse\": [0, 0, 0], \"remise\": null }";
        string racine = Essai("\"A\"", ballon, 1,
            Joueur("A", 7, "fige", "[30, 0]"), Joueur("A", 8, "fige", "[30, 5]", attributs: "{ \"anticipation\": 0 }"), Joueur("A", 9, "fige", "[30, 10]", attributs: "{ \"anticipation\": 100 }"),
            Joueur("B", 1, "fige", "[103, 0]", attributs: "{ \"anticipation\": 0 }"));
        JoueurVu Vu(string equipe, int numero) => JouerEnLisantLEtat(racine, equipe, numero).Vu;
        PhysiqueDuPas p = PhysiqueDuDepot();
        JoueurVu a7 = Vu("A", 7), a8 = Vu("A", 8), a9 = Vu("A", 9), gardien = Vu("B", 1);
        Assert.True(gardien.EstGardien);

        Assert.Equal(1.0, p.ManqueDePreparation(a7, 0, false));
        Assert.Equal(1.0 / 7.0, p.ManqueDePreparation(a7, 6, false), 12);
        Assert.Equal(0.0, p.ManqueDePreparation(a7, 7, false));
        Assert.Equal(0.0, p.ManqueDePreparation(a7, 50, false));
        Assert.Equal(0.0, p.ManqueDePreparation(a7, 0, true));
        // Un nombre de pas négatif ne se voit pas dans le moteur : il vaut « au pas de la frappe ».
        Assert.Equal(1.0, p.ManqueDePreparation(a7, -3, false));
        Assert.Equal((7.0 / 8.0, 0.0), (p.ManqueDePreparation(a8, 1, false), p.ManqueDePreparation(a8, 8, false)));
        Assert.Equal((5.0 / 6.0, 0.0), (p.ManqueDePreparation(a9, 1, false), p.ManqueDePreparation(a9, 6, false)));
        Assert.Equal(6.0 / 7.0, p.ManqueDePreparation(gardien, 1, false), 12);
        Assert.Equal(0.0, p.ManqueDePreparation(gardien, 7, false));
    }

    // ------------------------------------------------------------------ [4] le banc, même tirage

    [Theory(DisplayName = "R59 [4], sens, moteur, même tirage : S44 à S48 avec U imposé à 0,99 : la référence réussit ; plus rapide, plus haut, plus pressé, surpris : raté, avec la cause du titre")]
    [InlineData("s44", "reussi", "aucune", 10, true, "0.0050")]
    [InlineData("s45", "rate", "vitesse", 10, true, "0.0143")]
    [InlineData("s46", "rate", "hauteur", 10, true, "0.0313")]
    [InlineData("s47", "rate", "pression", 10, true, "0.0125")]
    [InlineData("s48", "rate", "surprise", 6, false, "0.5085")]
    public void R59_4_LeBancAuMemeTirage(string situation, string issue, string cause, int numero, bool vise, string chance)
    {
        Evenement controle = PremierControle(situation, tirages: (0.99, 0.0));
        Assert.Equal((numero, issue, "\"" + cause + "\"", vise ? "true" : "false", chance),
            (controle.Joueur!.Value, controle.Issue, Champ(controle, "cause"), Champ(controle, "vise"), Champ(controle, "chance_rate")));
    }

    [Fact(DisplayName = "R59, R60, S48 : le presseur touché dans les jambes au pas de la frappe n'intercepte pas, il contre : surprise 0,5 ; raté imposé : passe « contree », touchée par B6, ballon libre qui continue vers l'avant ; réussi imposé : « interceptee », possession à B")]
    public void R59_S48_UnContrePasUneInterception()
    {
        Evenement[] rate = Faits(Jouer(Depot.Racine, "s48", 1, tirages: (0.99, 0.0)));
        Assert.Equal(("controle", 1L, 6, "B", "rate", "\"interception\"", "0.5000"), (rate[0].Genre, rate[0].Pas, rate[0].Joueur!.Value, rate[0].Equipe, rate[0].Issue, Champ(rate[0], "nature"), Champ(rate[0], "surprise")));
        Assert.Equal(("passe", "contree", "{\"equipe\":\"B\",\"numero\":6}"), (rate[1].Genre, rate[1].Issue, Champ(rate[1], "touche_par")));
        Assert.DoesNotContain(rate, e => e.Genre == "possession" && e.Pas == 1);

        Evenement[] reussi = Faits(Jouer(Depot.Racine, "s48", 1, tirages: (0.0, 0.0)));
        Assert.Equal(("reussi", "interceptee"), (reussi[0].Issue, reussi[1].Issue));
        Assert.Contains(reussi, e => e.Genre == "possession" && e.Pas == 1 && e.Equipe == "B" && e.Issue == "interception");
    }

    // ------------------------------------------------------------------ [5], [6], [7] le banc sur les graines

    [Fact(DisplayName = "R59 [5], [6], [7], sens, moteur, graines 1 à 1 000 : chacune des situations S45, S46, S47, S48 a au moins autant de premiers contrôles ratés que la référence S44, et rate sur toute graine où la référence rate (même premier tirage du flux) ; sur chaque raté, à la trame du raté le ballon est à « controle.rayon » du joueur au plus (plus à 2 m), et à la trame suivante il a continué vers l'avant (produit scalaire positif ou nul avec son déplacement d'avant le contact). Aucun total attendu")]
    public void R59_5_6_7_LeBancSurLesGraines()
    {
        var donnees = new DonneesDuJeu(Depot.Racine);
        var rates = new Dictionary<string, HashSet<long>>();
        foreach ((string situation, _, _) in CommandeBanc.Situations)
        {
            SituationLue lue = donnees.LireSituation(situation);
            var ensemble = rates[situation] = new HashSet<long>();
            for (long graine = 1; graine <= 1000; graine++)
            {
                List<LigneDuJournal> lignes = JournalDuMatch.Jouer(Moteur(), CommandeSituation.Entree(donnees, Moteur(), lue, graine)).Select(l => l.Ligne).ToList();
                Evenement controle = lignes.OfType<Evenement>().First(e => e.Genre == "controle");
                if (controle.Issue != "rate") continue;
                ensemble.Add(graine);
                Trame[] t = Trames(lignes);
                int k = (int)controle.Pas;
                string ou = $"{situation}, graine {graine}, raté au pas {k}";
                string equipe = controle.Equipe!;
                Assert.True(Ecart(t[k].Ballon.Position, J(t[k], equipe, controle.Joueur!.Value).Position) <= 1.01, ou + " : le ballon n'est pas resté à portée du joueur");
                long avantX = t[k].Ballon.Position.X - t[k - 1].Ballon.Position.X, avantY = t[k].Ballon.Position.Y - t[k - 1].Ballon.Position.Y;
                long apresX = t[k + 1].Ballon.Position.X - t[k].Ballon.Position.X, apresY = t[k + 1].Ballon.Position.Y - t[k].Ballon.Position.Y;
                Assert.True(avantX * apresX + avantY * apresY >= 0, ou + " : le ballon raté est reparti en arrière");
                Assert.True(apresX != 0 || apresY != 0, ou + " : le ballon raté s'est arrêté net");
            }
        }
        HashSet<long> reference = rates["s44"];
        foreach (string situation in new[] { "s45", "s46", "s47", "s48" })
        {
            Assert.True(rates[situation].Count >= reference.Count, $"{situation} : {rates[situation].Count} ratés, moins que la référence ({reference.Count})");
            Assert.True(reference.IsSubsetOf(rates[situation]), $"{situation} réussit sur une graine où la référence rate : {string.Join(", ", reference.Except(rates[situation]))}");
        }
        // Le test ne prouve rien si la référence ne rate jamais, ou si le banc ne rate jamais plus qu'elle.
        Assert.NotEmpty(reference);
        Assert.True(rates["s48"].Count > reference.Count);
    }

    // ------------------------------------------------------------------ [6] le ballon raté garde sa direction

    [Fact(DisplayName = "R59 [6], le ballon raté, fonction seule : z = 0, même direction exactement, 0,3 fois la vitesse (9 m/s vers +x : 2,700 ; 0) ; z = +1, tourné de 30 degrés dans le sens inverse des aiguilles d'une montre (2,338 ; 1,350) ; z = −1, de l'autre côté ; pour tout z de −3 à +3, jamais en arrière")]
    public void R59_6_LeBallonRateFonctionSeule()
    {
        PhysiqueDuPas p = PhysiqueDuDepot();
        (double x0, double y0) = p.VitesseApresUnControleRate(9.0, 0.0, 0.0);
        Assert.Equal((2.7, 0.0), (Math.Round(x0, 12), y0));
        (double x1, double y1) = p.VitesseApresUnControleRate(9.0, 0.0, 1.0);
        Assert.Equal((2.338, 1.350), (Math.Round(x1, 3), Math.Round(y1, 3)));
        (double x2, double y2) = p.VitesseApresUnControleRate(9.0, 0.0, -1.0);
        Assert.Equal((2.338, -1.350), (Math.Round(x2, 3), Math.Round(y2, 3)));
        // Un ballon qui arrive en biais garde son biais.
        (double x3, double y3) = p.VitesseApresUnControleRate(-3.0, 4.0, 0.0);
        Assert.Equal((-0.9, 1.2), (Math.Round(x3, 12), Math.Round(y3, 12)));
        for (int i = -30; i <= 30; i++)
        {
            (double x, double y) = p.VitesseApresUnControleRate(9.0, 0.0, i / 10.0);
            Assert.True(x >= -1e-12, $"z = {i / 10.0} : le ballon repart en arrière (vx = {x})");
            Assert.Equal(2.7, Math.Sqrt(x * x + y * y), 12);
        }
    }

    [Theory(DisplayName = "R59 [6], le ballon raté, moteur (S44, raté imposé) : au pas du raté (13 ; 15 avant la tâche 2.2h, où A10 attendait sa réaction pour venir au ballon) le ballon est au point du contact, au sol ; sa vitesse vaut 0,3 fois celle du contact (10,27 m/s : 3,08), dans la même direction exactement avec z = 0, tournée de 30 degrés vers la gauche avec z = +1 ; il parcourt son premier segment au pas suivant ; l'ordre des tirages est U puis z seulement si le contrôle est raté")]
    [InlineData(0.0, 0.0)]
    [InlineData(1.0, 30.0)]
    public void R59_6_LeBallonRateDansLeMoteur(double z, double degres)
    {
        Suivi s = JouerEnLisantLEtat(Depot.Racine, "A", 10, situation: "s44", tirages: (0.999, z));
        Evenement controle = s.Evenements.First(e => e.Genre == "controle");
        Assert.Equal((13L, "rate", "10.27"), (controle.Pas, controle.Issue, Champ(controle, "vitesse")));
        EtatSuivi avant = s.Apres[12], au = s.Apres[13], apres = s.Apres[14];
        Assert.Equal((0.0, "libre", 0.0, 0.0), (avant.BallonVy, au.EtatDuBallon, au.Hauteur, au.BallonVz));
        // Le point du contact : à « controle.rayon » de A10, sur la trajectoire.
        Assert.Equal(s.Rayon, Math.Sqrt((au.X - au.BallonX) * (au.X - au.BallonX) + (au.Y - au.BallonY) * (au.Y - au.BallonY)), 9);
        double vitesse = Math.Sqrt(au.BallonVx * au.BallonVx + au.BallonVy * au.BallonVy);
        Assert.Equal(0.3 * controle.ChampPropre("vitesse")!.EnReel(), vitesse, 2);
        Assert.Equal(degres, Math.Atan2(au.BallonVy, au.BallonVx) * 180.0 / Math.PI, 9);
        // Il part au pas suivant, dans cette direction, et il a ralenti (R12).
        double dx = apres.BallonX - au.BallonX, dy = apres.BallonY - au.BallonY;
        Assert.Equal(degres, Math.Atan2(dy, dx) * 180.0 / Math.PI, 9);
        Assert.InRange(Math.Sqrt(dx * dx + dy * dy), 0.28, vitesse * 0.1);
    }

    [Fact(DisplayName = "R59, ordre des tirages : un contrôle réussi lit un tirage du flux « physique » (U) ; un contrôle raté en lit trois (U, puis z, qui en lit deux) ; des tirages imposés n'en lisent aucun")]
    public void R59_OrdreDesTirages()
    {
        // S45, 20 pas : le seul tirage du flux est celui du premier contrôle (passe sans erreur, A10 ne retouche pas avant six pas).
        string racine = Depot.CopieDesDonnees();
        Depot.Remplacer(racine, "donnees/situations/s45.json", "\"duree\": 40", "\"duree\": 9");
        int reussis = 0, rates = 0;
        for (long graine = 1; graine <= 400 && (reussis == 0 || rates == 0); graine++)
        {
            Suivi s = JouerEnLisantLEtat(racine, "A", 10, graine, situation: "s45");
            bool reussi = s.Evenements.First(e => e.Genre == "controle").Issue == "reussi";
            Assert.Equal(reussi ? 1 : 3, s.TiragesPhysique);
            if (reussi) reussis++; else rates++;
        }
        Assert.True(reussis > 0 && rates > 0, $"réussis {reussis}, ratés {rates} : le test doit voir les deux issues");
        Assert.Equal(0, JouerEnLisantLEtat(racine, "A", 10, situation: "s45", tirages: (0.99, 1.0)).TiragesPhysique);
        Assert.Equal(0, JouerEnLisantLEtat(racine, "A", 10, situation: "s45", tirages: (0.0, 0.0)).TiragesPhysique);
    }

    // ------------------------------------------------------------------ [10] réglages refusés

    [Theory(DisplayName = "R59 [10] : chacune des huit valeurs de la tâche 2.2g, hors de sa plage, arrête la situation avant de jouer, en français ; de même « controle.vitesse_facile » à zéro (la surprise divise par elle) et « passe.couloir_ouvert » à zéro (retouche (c) du CTO sur 2.2f)")]
    [InlineData("controle.rate_base", "-0.01", "une part de 0 à 0,2")]
    [InlineData("controle.rate_base", "0.21", "une part de 0 à 0,2")]
    [InlineData("controle.facteur_aerien", "0.5", "un nombre de 1 à 20")]
    [InlineData("controle.facteur_aerien", "21", "un nombre de 1 à 20")]
    [InlineData("controle.hausse_vitesse", "-0.1", "un nombre de 0 à 1")]
    [InlineData("controle.hausse_vitesse", "1.5", "un nombre de 0 à 1")]
    [InlineData("controle.hausse_pression", "-1", "un nombre de 0 à 10")]
    [InlineData("controle.hausse_pression", "11", "un nombre de 0 à 10")]
    [InlineData("controle.rate_surpris", "-0.5", "une part de 0 à 1")]
    [InlineData("controle.rate_surpris", "1.2", "une part de 0 à 1")]
    [InlineData("controle.part_technique", "-0.1", "une part de 0 à 1")]
    [InlineData("controle.part_technique", "1.1", "une part de 0 à 1")]
    [InlineData("controle.vitesse_gardee", "-0.3", "une part de 0 à 1")]
    [InlineData("controle.vitesse_gardee", "1.3", "une part de 0 à 1")]
    [InlineData("controle.deviation", "-5", "un nombre de degrés de 0 à 30")]
    [InlineData("controle.deviation", "31", "un nombre de degrés de 0 à 30")]
    [InlineData("controle.vitesse_facile", "0", "un nombre plus grand que zéro : la surprise d'un contrôle (R59) divise la vitesse du ballon par cette vitesse")]
    [InlineData("passe.couloir_ouvert", "0", "Le réglage « passe.couloir_ouvert » du moteur agents a une valeur avec laquelle la décision des joueurs ne peut pas calculer. Attendu : un nombre de mètres plus grand que zéro")]
    [InlineData("passe.couloir_ouvert", "-3", "Attendu : un nombre de mètres plus grand que zéro")]
    public void R59_10_ReglagesHorsPlage(string nom, string valeur, string attendu)
    {
        string racine = Depot.CopieDesDonnees();
        EcrireReglage(racine, nom, valeur);
        var r = Lancer(racine, "situation", "s44", "--graine", "1", "--sans-ouvrir");
        Assert.Equal(1, r.Code);
        Assert.Contains($"Le réglage « {nom} » du moteur agents", r.Erreurs);
        Assert.Contains(attendu, r.Erreurs);
        Assert.Contains("Corrige la valeur dans donnees/reglages/agents.json, puis relance.", r.Erreurs);
        Assert.DoesNotContain("   at ", r.Erreurs);
    }

    [Theory(DisplayName = "R59 [10] : les bornes des plages sont admises (0 et 0,2 pour la base, 1 et 20 pour le facteur aérien, 0 et 30 degrés pour la déviation…) : la situation se joue")]
    [InlineData("controle.rate_base", "0")]
    [InlineData("controle.rate_base", "0.2")]
    [InlineData("controle.facteur_aerien", "1")]
    [InlineData("controle.facteur_aerien", "20")]
    [InlineData("controle.rate_surpris", "0")]
    [InlineData("controle.rate_surpris", "1")]
    [InlineData("controle.vitesse_gardee", "0")]
    [InlineData("controle.vitesse_gardee", "1")]
    [InlineData("controle.deviation", "0")]
    [InlineData("controle.deviation", "30")]
    public void R59_10_BornesAdmises(string nom, string valeur)
    {
        string racine = Depot.CopieDesDonnees();
        EcrireReglage(racine, nom, valeur);
        Assert.Equal(0, Lancer(racine, "situation", "s44", "--graine", "1", "--sans-ouvrir").Code);
    }

    [Theory(DisplayName = "R59 [10] : un des sept noms retirés par la tâche 2.2g, resté dans le fichier de réglages, fait refuser le match avant de jouer, en nommant le nom en trop")]
    [InlineData("controle.reussite_base")]
    [InlineData("controle.perte_interception")]
    [InlineData("controle.rebond")]
    public void R59_10_NomRetirePresent(string nom)
    {
        string racine = Depot.CopieDesDonnees();
        Depot.Remplacer(racine, "donnees/reglages/agents.json", "    \"controle.delai_apres_echec\": {",
            "    \"" + nom + "\": {\n      \"valeur\": 2,\n      \"unite\": \"mètres\",\n      \"mecanisme\": \"Valeur d'avant la tâche 2.2g\"\n    },\n    \"controle.delai_apres_echec\": {");
        var r = Lancer(racine, "situation", "s44", "--graine", "1", "--sans-ouvrir");
        Assert.Equal(1, r.Code);
        Assert.StartsWith("ERREUR : ", r.Erreurs);
        Assert.Contains(nom, r.Erreurs);
        Assert.DoesNotContain("   at ", r.Erreurs);
    }

    [Fact(DisplayName = "R59 : sans vitesse gardée (controle.vitesse_gardee = 0), le ballon raté reste au point du contact, à l'arrêt ; avec 1, il continue à la vitesse du contact")]
    public void R59_VitesseGardeeAuxBornes()
    {
        foreach ((string valeur, double part) in new[] { ("0", 0.0), ("1", 1.0) })
        {
            string racine = Depot.CopieDesDonnees();
            EcrireReglage(racine, "controle.vitesse_gardee", valeur);
            Suivi s = JouerEnLisantLEtat(racine, "A", 10, situation: "s44", tirages: (0.999, 0.0));
            Evenement controle = s.Evenements.First(e => e.Genre == "controle");
            Assert.Equal("rate", controle.Issue);
            EtatSuivi au = s.Apres[controle.Pas];
            Assert.Equal(part * controle.ChampPropre("vitesse")!.EnReel(), au.BallonVx, 2);
            Assert.Equal(0.0, au.BallonVy);
        }
    }

    // ------------------------------------------------------------------ la situation qui impose son raté (S23)

    [Fact(DisplayName = "Situations, tâche 2.2g : la clé facultative « tirages_du_premier_controle » ([U, z]) arrive au moteur sous le même nom, dans le départ ; une situation qui ne l'écrit pas ne l'a pas ; un test qui impose ses tirages passe devant ceux de la situation (S23 réussi avec U = 0)")]
    public void TiragesDuPremierControle_DeLaSituationAuMoteur()
    {
        Assert.Equal(LectureDesSituations.CleDesTiragesDuControle, MoteurAgents.CleDesTiragesDuControle);
        var donnees = new DonneesDuJeu(Depot.Racine);
        Assert.Equal("[0.99,1]", donnees.LireSituation("s23").Depart.Chercher(MoteurAgents.CleDesTiragesDuControle)!.EnJson());
        Assert.Null(donnees.LireSituation("s44").Depart.Chercher(MoteurAgents.CleDesTiragesDuControle));
        Assert.Equal("rate", PremierControle("s23").Issue);
        Assert.Equal("reussi", PremierControle("s23", tirages: (0.0, 0.0)).Issue);
    }

    [Theory(DisplayName = "Situations, tâche 2.2g : « tirages_du_premier_controle » mal écrit est refusé en français, avec un exemple qui marche (celui de S23)")]
    [InlineData("[1.5, 1]", "le premier nombre, U, de 0 à 1")]
    [InlineData("[-0.1, 1]", "le premier nombre, U, de 0 à 1")]
    [InlineData("[0.99, 4]", "le second nombre, z, de −3 à +3")]
    [InlineData("[0.99, -3.5]", "le second nombre, z, de −3 à +3")]
    [InlineData("[0.99]", "U puis z")]
    [InlineData("\"rate\"", "U puis z")]
    public void TiragesDuPremierControle_MalEcrits(string valeur, string attendu)
    {
        string racine = Depot.CopieDesDonnees();
        Depot.Remplacer(racine, "donnees/situations/s23.json", "\"tirages_du_premier_controle\": [\n    0.99,\n    1\n  ]", "\"tirages_du_premier_controle\": " + valeur);
        var r = Lancer(racine, "situation", "s23", "--graine", "1", "--sans-ouvrir");
        Assert.Equal(1, r.Code);
        Assert.Contains("tirages_du_premier_controle", r.Erreurs);
        Assert.Contains(attendu, r.Erreurs);
        Assert.DoesNotContain("   at ", r.Erreurs);
        // L'exemple du message est ce que S23 écrit : il marche tel quel.
        if (r.Erreurs.Contains("Exemple :")) Assert.Contains("\"tirages_du_premier_controle\": [0.99, 1]", r.Erreurs);
    }

    // ------------------------------------------------------------------ non-régression : rien d'autre que le contrôle n'a changé

    private static Valeur ReferencesAvantLeControle() =>
        Valeur.LireJson(File.ReadAllText(Depot.Chemin("tests", "references", "empreintes-avant-controle.json")));

    private static MoteurAgents MoteurAuControleDAvant() => new(Moteurs.ReglagesTactiquesNonLus) { SansTacleNiDribble = true, SansAccesAuPointDeCadrage = true, SansJeuDeTete = true, SansTirDeRepli = true, ControleALAncienne = Depot.ControleDAvant, ReceveurViseALAncienne = true, SansProtectionDeLAxe = true, SansAnticipation = true, LectureDuPasseurJusquaD = true };

    [Fact(DisplayName = "Tâche 2.2g, non-régression : avec le contrôle d'avant (MoteurAgents.ControleALAncienne, hors du fichier de réglages), les 65 situations retrouvent l'empreinte d'avant la tâche (tests/references/empreintes-avant-controle.json) : rien d'autre que le contrôle n'a changé (formule de course R7 regroupée, réaction du gardien provisoire sur son niveau, contrôle de passe.couloir_ouvert)")]
    public void Controle_NonRegression_Situations()
    {
        var donnees = new DonneesDuJeu(Depot.SituationsDAvantLePasseur.Value);
        Valeur situations = ReferencesAvantLeControle().Chercher("situations")!;
        Assert.Equal(65, situations.Champs.Count);
        var ecarts = new List<string>();
        foreach (Champ c in situations.Champs)
        {
            EntreeDuMatch entree = CommandeSituation.Entree(donnees, Moteur(), donnees.LireSituation(c.Nom), 1);
            string obtenue = ((Fin)JournalDuMatch.Jouer(MoteurAuControleDAvant(), entree).Last().Ligne).Empreinte;
            if (obtenue != c.Valeur.EnTexte()) ecarts.Add($"{c.Nom} : {c.Valeur.EnTexte()} attendue, {obtenue} obtenue");
        }
        Assert.True(ecarts.Count == 0, "Situations changées avec le contrôle d'avant : " + string.Join(" ; ", ecarts));
    }

    [Theory(DisplayName = "Tâche 2.2g, non-régression : avec le contrôle d'avant, les quatre matchs de référence retrouvent l'empreinte d'avant la tâche (9efc.c089.77c1 pour la graine 42)")]
    [InlineData(1L)]
    [InlineData(42L)]
    [InlineData(43L)]
    [InlineData(2026L)]
    public void Controle_NonRegression_Matchs(long graine)
    {
        string attendue = ReferencesAvantLeControle().Chercher("graines")!.Chercher(graine.ToString(System.Globalization.CultureInfo.InvariantCulture))!.EnTexte();
        EntreeDuMatch entree = PreparationDuMatch.Preparer(Depot.Racine, "agents", "base").Entree(graine, false);
        Assert.Equal(attendue, ((Fin)JournalDuMatch.Jouer(MoteurAuControleDAvant(), entree).Last().Ligne).Empreinte);
    }

    [Fact(DisplayName = "R7 (retouche (a) du CTO sur 2.2f) : la formule de course n'a plus qu'un exemplaire, dans l'État : plancher + attribut / 100 × étendue (3 + 50 / 100 × 8 = 7 m/s ; 2 + 50 / 100 × 4 = 4 m/s²) ; la Physique rend les mêmes valeurs")]
    public void R7_UnSeulExemplaire()
    {
        Assert.Equal((7.0, 4.0, 3.0, 11.0), (CapaciteDeCourse.Maximale(3.0, 8.0, 50.0), CapaciteDeCourse.Maximale(2.0, 4.0, 50.0), CapaciteDeCourse.Maximale(3.0, 8.0, 0.0), CapaciteDeCourse.Maximale(3.0, 8.0, 100.0)));
        Suivi s = JouerEnLisantLEtat(Depot.Racine, "A", 10, situation: "s44");
        Assert.Equal((7.0, 4.0), (s.Physique.VitesseMaximale(s.Vu), s.Physique.AccelerationMaximale(s.Vu)));
    }

    // ------------------------------------------------------------------ la commande du banc

    [Fact(DisplayName = "Banc du contrôle : « ./simu banc controle --graines 60 » écrit une ligne par situation, S44 à S48, et ses trois constats ; deux lancements écrivent la même chose ; rien n'est écrit dans sorties/")]
    public void Banc_Affichage()
    {
        string racine = Depot.CopieDesDonnees();
        var r = Lancer(racine, "banc", "controle", "--graines", "60");
        Assert.Equal((0, ""), (r.Code, r.Erreurs));
        string[] lignes = r.Sortie.Split('\n');
        Assert.StartsWith("Banc d'essai du contrôle (R59) : la même passe, sans erreur, jouée sur les graines 1 à 60 dans cinq situations.", lignes[0]);
        foreach ((string situation, string nom, string cause) in CommandeBanc.Situations)
            Assert.Single(lignes, l => l.StartsWith(situation.ToUpperInvariant() + " " + nom, StringComparison.Ordinal) && l.Contains(cause) && l.Contains(" 60 "));
        Assert.Contains("SENS : conforme.", r.Sortie);
        Assert.Contains("BALLON RATÉ : conforme.", r.Sortie);
        Assert.Contains("./simu situation s23 --graine 1", r.Sortie);
        Assert.Equal(r.Sortie, Lancer(racine, "banc", "controle", "--graines", "60").Sortie);
        Assert.False(Directory.Exists(Path.Combine(racine, "sorties")));
    }

    [Fact(DisplayName = "Banc du contrôle : sans nom, avec un nom inconnu, avec un nombre de graines qui n'en est pas un ou une option inconnue, la commande s'arrête en français avec un exemple qui marche")]
    public void Banc_Erreurs()
    {
        void Refus(string[] args, params string[] morceaux)
        {
            var r = Lancer(Depot.Racine, args);
            Assert.Equal((1, ""), (r.Code, r.Sortie));
            Assert.StartsWith("ERREUR : ", r.Erreurs);
            foreach (string m in morceaux) Assert.Contains(m, r.Erreurs);
            Assert.DoesNotContain("   at ", r.Erreurs);
        }
        Refus(new[] { "banc" }, "Il manque le nom du banc d'essai", "Exemple : ./simu banc controle");
        Refus(new[] { "banc", "--graines", "10" }, "Il manque le nom du banc d'essai");
        Refus(new[] { "banc", "passe" }, "Banc d'essai inconnu : « passe »", "Exemple : ./simu banc controle");
        Refus(new[] { "banc", "controle", "--graines", "0" }, "un nombre entier de 1 à 100000 ; reçu « 0 »", "Exemple : ./simu banc controle --graines 200");
        Refus(new[] { "banc", "controle", "--graines", "beaucoup" }, "reçu « beaucoup »");
        Refus(new[] { "banc", "controle", "--graines", "200000" }, "reçu « 200000 »");
        Refus(new[] { "banc", "controle", "--vite" }, "Option inconnue : « --vite »");
    }

    [Fact(DisplayName = "Banc du contrôle, mesure : S48 sur 40 graines : 40 premiers contrôles, tous de B6, vitesse au contact 15,24 m/s ; les ratés ont la cause « surprise », aucun ballon ne repart en arrière ; S44 avec zéro raté n'a pas de distance")]
    public void Banc_Mesure()
    {
        var donnees = new DonneesDuJeu(Depot.Racine);
        CommandeBanc.Ligne surpris = CommandeBanc.Mesurer(donnees, "s48", "banc-surpris", "surprise", 40);
        Assert.Equal((40, 40, "surprise", 0), (surpris.Graines, surpris.Controles, surpris.CauseDesRates, surpris.BallonsRepartisEnArriere));
        Assert.Equal(15.24, surpris.VitesseMoyenne, 2);
        Assert.InRange(surpris.Rates, 1, 39);
        Assert.InRange(surpris.DistanceMoyenneApresUnRate!.Value, 2.0, 3.0);
        CommandeBanc.Ligne reference = CommandeBanc.Mesurer(donnees, "s44", "banc-reference", "aucune", 5);
        Assert.Equal((5, 0, "—", (double?)null, 0), (reference.Controles, reference.Rates, reference.CauseDesRates, reference.DistanceMoyenneApresUnRate, reference.ReprisParLeFautif));
    }

    [Fact(DisplayName = "Banc du contrôle, constats : une situation avec moins de ratés que la référence, une cause qui n'est pas celle du titre ou un ballon reparti en arrière s'écrivent « ÉCART », avec la consigne de donner le tableau au CEO")]
    public void Banc_ConstatsEnEcart()
    {
        string Ecrit(params CommandeBanc.Ligne[] lignes)
        {
            var sortie = new StringWriter { NewLine = "\n" };
            CommandeBanc.Ecrire(sortie, lignes);
            return sortie.ToString();
        }
        var reference = new CommandeBanc.Ligne("s44", "banc-reference", "aucune", 1000, 1000, 5, "aucune", 9.76, 1.4, 0, 4);
        string conforme = Ecrit(reference, new CommandeBanc.Ligne("s45", "banc-rapide", "vitesse", 1000, 1000, 5, "vitesse", 21.33, 3.5, 0, 0),
            new CommandeBanc.Ligne("s46", "banc-haut", "hauteur", 1000, 1000, 0, "—", 15.0, null, 0, 0));
        Assert.Contains("SENS : ÉCART.", conforme);
        Assert.Contains("CAUSES : conforme.", conforme);
        Assert.Contains("BALLON RATÉ : conforme.", conforme);
        Assert.Contains("aucun raté", conforme);
        Assert.Contains("5,0", conforme);
        Assert.Contains("21,33 m/s", conforme);

        string ecart = Ecrit(reference, new CommandeBanc.Ligne("s45", "banc-rapide", "vitesse", 1000, 0, 0, "—", 0.0, null, 0, 0),
            new CommandeBanc.Ligne("s47", "banc-presse", "pression", 1000, 1000, 9, "vitesse", 9.76, 1.4, 2, 0));
        Assert.Contains("SENS : ÉCART.", ecart);
        Assert.Contains("CAUSES : ÉCART.", ecart);
        Assert.Contains("BALLON RATÉ : ÉCART. 2 ballon(s) raté(s) reparti(s) en arrière.", ecart);
        Assert.Contains("donne-le au CEO", ecart);

        string bon = Ecrit(reference, new CommandeBanc.Ligne("s45", "banc-rapide", "vitesse", 1000, 1000, 14, "vitesse", 21.33, 3.5, 0, 0));
        Assert.Contains("SENS : conforme. La référence (S44) a le moins de ratés (5)", bon);
    }
}
