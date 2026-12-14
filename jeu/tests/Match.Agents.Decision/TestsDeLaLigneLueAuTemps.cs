using System.Globalization;
using Jeu.Commande;
using Jeu.Commande.Commandes;
using Jeu.Donnees;
using Jeu.Match.Agents;
using Jeu.Match.Agents.Decision;
using Jeu.Match.Agents.Etat;
using Jeu.Match.Contrat;
using Jeu.Noyau;
using Xunit;

namespace Jeu.Tests.Decision;

/// <summary>
/// Tâche 2.2f (spécification, sous R38, « La ligne lue au temps » ; point 45). Comportement réel reproduit : le passeur
/// choisit une ligne qu'aucun défenseur ne peut atteindre à temps (réaction + course contre temps du ballon), ou il renonce
/// (recherche/tactique/03-passes-coupees-en-route.md, repère 3). Les numéros entre crochets sont ceux de la liste « Tests à
/// écrire » de la spécification. Aucun test ne porte sur un nombre d'interceptions. Les valeurs attendues viennent de
/// specs/moteur-de-match/calculs/passeur_ligne.py (sortie : passeur_ligne-sortie.txt), jamais du moteur.
/// </summary>
public partial class TestsDuPorteur
{
    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    /// <summary>Les réglages de la ligne lus dans le fichier du dépôt ; « arrivee » remplace « passe.vitesse_arrivee » (test [4]).</summary>
    private static ReglagesDeLaLigne Ligne(double? arrivee = null)
    {
        ReglagesLus lus = new DonneesDuJeu(Depot.Racine).LireReglages("agents", NomsDesReglages.Tous);
        var lecteur = new LecteurDeReglages(new ReglagesDuMoteur(lus.Valeurs.Select(v => new KeyValuePair<string, double>(v.Nom, v.Valeur))));
        var p = new ReglagesDuPorteur(lecteur);
        var d = new ReglagesDeLaDefense(lecteur);
        return new ReglagesDeLaLigne(p.Roulement, arrivee ?? p.PasseVitesseArrivee, p.PasseVitesseMax, p.MargeLigne, d.ControleRayon, p.ControleRayonSurpris);
    }

    /// <summary>Un adversaire aux attributs 50 (réaction 0,7 s, R7), en (u ; v), ses chiffres pris dans le fichier de réglage.</summary>
    private static AdversaireDeLaLigne A50(double u, double v)
    {
        ReglagesLus lus = new DonneesDuJeu(Depot.Racine).LireReglages("agents", NomsDesReglages.Tous);
        var d = new ReglagesDeLaDefense(new LecteurDeReglages(new ReglagesDuMoteur(lus.Valeurs.Select(x => new KeyValuePair<string, double>(x.Nom, x.Valeur)))));
        return new AdversaireDeLaLigne(u, v, TempsDeReaction.EnSecondes(d.ReactionMoyenne, d.ReactionEcart, 50),
            d.AccelerationPlancher + 0.5 * d.AccelerationEtendue, d.VitessePlancher + 0.5 * d.VitesseEtendue);
    }

    /// <summary>f d'une passe du porteur en (0 ; 0) vers D = le receveur, avec un seul adversaire.</summary>
    private static (double F, double Retard) F(double du, double dv, AdversaireDeLaLigne a, ReglagesDeLaLigne? r = null) =>
        LaLigneDePasse.FermetureDUnAdversaire(r ?? Ligne(), 0.0, 0.0, du, dv, du, dv, a);

    private static string Pos(double u, double v) => "[" + u.ToString("0.###", Invariant) + ", " + v.ToString("0.###", Invariant) + "]";

    // ------------------------------------------------------------------ [0] le temps du ballon, partagé avec la Physique

    [Fact(DisplayName = "Ligne lue au temps [0], R12, R52 : la trajectoire prévue est celle de la frappe sans erreur (départ 12,0847 ; 13,7028 ; 15,3819 m/s pour 10, 15, 20 m) ; le ballon atteint D après 0,957 ; 1,345 ; 1,638 (19,21 m) ; 1,689 s. Un seul exemplaire du calcul (RoulementDuBallon, dans l'État), lu par la Décision et par la Physique")]
    public void LigneAuTemps_TempsDuBallon()
    {
        ReglagesDeLaLigne r = Ligne();
        foreach ((double d, double depart, double arrivee) in new[] { (10.0, 12.0847, 0.957), (15.0, 13.7028, 1.345), (17.0, 14.367, 1.488), (19.21, 15.112, 1.638), (20.0, 15.3819, 1.689) })
        {
            TrajectoireAuSol t = r.Roulement.TrajectoirePrevue(d, r.VitesseArrivee, r.VitesseMax);
            Assert.Equal(depart, t.VitesseDeDepart, 3);
            Assert.Equal(arrivee, t.TempsDArrivee, 3);
            Assert.Equal(d, t.DistanceDArrivee);
            // Les points de fin de pas : tous avant D, un tous les dixièmes de seconde.
            Assert.All(t.Points, q => Assert.True(q.Distance < d));
            for (int k = 0; k < t.Points.Count; k++) Assert.Equal((k + 1) * 0.1, t.Points[k].Temps, 9);
        }
    }

    // ------------------------------------------------------------------ [1] receveur marqué

    [Fact(DisplayName = "Ligne lue au temps [1], receveur marqué : porteur en (60 ; 0), partenaires en (75 ; 12) et (75 ; −12), un adversaire 1,5 m derrière (75 ; −12), dans le prolongement de la passe : f vers lui = 1, sa note est sous celle de l'autre passe ; sur vingt graines, qualite_decision 90, la première passe va vers (75 ; 12)")]
    public void LigneAuTemps_1_ReceveurMarque()
    {
        double l = Math.Sqrt(15.0 * 15.0 + 12.0 * 12.0);
        double mu = 75.0 + 1.5 * 15.0 / l, mv = -12.0 - 1.5 * 12.0 / l;
        Assert.Equal(1.0, LaLigneDePasse.FermetureDUnAdversaire(Ligne(), 60, 0, 75, -12, 75, -12, A50(mu, mv)).F);
        // Le programme : le marqueur à 1,5 m est en avance de 0,438 s sur le ballon.
        Assert.Equal(-0.438, LaLigneDePasse.FermetureDUnAdversaire(Ligne(), 60, 0, 75, -12, 75, -12, A50(mu, mv)).Retard, 3);

        string racine = Essai("\"A\"", Tenu("A", 7), 6,
            Joueur("A", 7, "libre", "[60, 0]", "{\"qualite_decision\": 90}"), Joueur("A", 10, "fige", "[75, 12]"), Joueur("A", 11, "fige", "[75, -12]"),
            Joueur("B", 4, "fige", Pos(mu, mv)));
        IReadOnlyList<NoteDOption> notes = Poser("essai", racine).Notes("A", 7);
        Assert.True(Option(notes, "passe_sol", 11).Note < Option(notes, "passe_sol", 10).Note);
        Assert.Equal(Option(notes, "passe_sol", 10).Reussite - Reglages().PassePerteLigne, Option(notes, "passe_sol", 11).Reussite, 9);
        for (long graine = 1; graine <= 20; graine++)
        {
            Evenement passe = PremierGeste(Jouer(racine, "essai", graine))!;
            Assert.Equal(("passe", "10"), (passe.Genre, Champ(passe, "vise")));
        }
    }

    // ------------------------------------------------------------------ [2] défenseur loin

    [Fact(DisplayName = "Ligne lue au temps [2], défenseur loin : passe de 20 m, un adversaire à 6 m du milieu de la ligne : f = 0 (retard 1,371 s), et les notes sont exactement celles de la scène sans lui")]
    public void LigneAuTemps_2_DefenseurLoin()
    {
        (double f, double retard) = F(20, 0, A50(10, 6));
        Assert.Equal(0.0, f);
        Assert.Equal(1.371, retard, 3);

        IReadOnlyList<NoteDOption> sans = Poser("essai", Essai("\"A\"", Tenu("A", 7), 3, Joueur("A", 7, "libre", "[40, 0]"), Joueur("A", 10, "fige", "[60, 0]"))).Notes("A", 7);
        IReadOnlyList<NoteDOption> avec = Poser("essai", Essai("\"A\"", Tenu("A", 7), 3, Joueur("A", 7, "libre", "[40, 0]"), Joueur("A", 10, "fige", "[60, 0]"),
            Joueur("B", 4, "fige", "[50, 6]"))).Notes("A", 7);
        Assert.Equal(sans.Select(n => (n.Option, n.Partenaire, n.Note)), avec.Select(n => (n.Option, n.Partenaire, n.Note)));
    }

    // ------------------------------------------------------------------ [3] et [4] plus courte, plus rapide

    [Fact(DisplayName = "Ligne lue au temps [3], plus courte : marqueur à 3 m sur le côté du receveur ; passe de 10 m : f = 0 (retard 0,743 s) ; de 20 m : f = 0,9643 (retard 0,011 s) : la plus courte est jugée plus sûre")]
    public void LigneAuTemps_3_PlusCourte()
    {
        (double f10, double e10) = F(10, 0, A50(10, 3));
        (double f20, double e20) = F(20, 0, A50(20, 3));
        Assert.True(f10 < f20);
        Assert.Equal((0.0, 0.743), (f10, Math.Round(e10, 3)));
        Assert.Equal((0.9643, 0.011), (Math.Round(f20, 4), Math.Round(e20, 3)));
    }

    [Fact(DisplayName = "Ligne lue au temps [4], plus rapide : passe de 20 m, marqueur en (20 ; 3) ; passe.vitesse_arrivee à 9 (le fichier) : f = 0,9643 ; à 12 (changée par le test, pas dans le fichier) : f = 0 (retard 0,374 s) : la plus rapide est jugée plus sûre")]
    public void LigneAuTemps_4_PlusRapide()
    {
        Assert.Equal(9.0, Ligne().VitesseArrivee);
        (double f9, _) = F(20, 0, A50(20, 3), Ligne(9.0));
        (double f12, double e12) = F(20, 0, A50(20, 3), Ligne(12.0));
        Assert.True(f12 < f9);
        Assert.Equal(0.9643, f9, 4);
        Assert.Equal((0.0, 0.374), (f12, Math.Round(e12, 3)));
    }

    // ------------------------------------------------------------------ [5] dans ses jambes

    [Fact(DisplayName = "Ligne lue au temps [5], dans ses jambes : un adversaire à 3 m devant le passeur, à 0,3 m de la ligne (au plus controle.rayon_surpris) : f = 1. À 0,5 m, il est jugé inoffensif (f = 0, retard 0,500 s) : le ballon passe avant sa réaction (fidèle à R58, signalé par la spécification)")]
    public void LigneAuTemps_5_DansSesJambes()
    {
        (double f, double retard) = F(20, 0, A50(3, 0.3));
        Assert.Equal(1.0, f);
        Assert.True(double.IsNaN(retard));
        (double f5, double e5) = F(20, 0, A50(3, 0.5));
        Assert.Equal((0.0, 0.5), (f5, Math.Round(e5, 3)));
    }

    // ------------------------------------------------------------------ [6] le sens

    [Fact(DisplayName = "Ligne lue au temps [6], sens : un adversaire au milieu d'une passe de 20 m, de 0,5 à 6 m de la ligne par pas de 0,25 m : f ne monte jamais quand il s'éloigne ; 1 à 0,5 et 0,75 m, 0,3510 à 1 m, 0 dès 1,25 m (table du programme)")]
    public void LigneAuTemps_6_Sens()
    {
        double avant = double.PositiveInfinity;
        for (int k = 0; k <= 22; k++)
        {
            double h = 0.5 + 0.25 * k;
            double f = F(20, 0, A50(10, h)).F;
            Assert.True(f <= avant, $"À {h} m de la ligne, f = {f} monte (avant : {avant})");
            avant = f;
        }
        Assert.Equal(1.0, F(20, 0, A50(10, 0.5)).F);
        Assert.Equal(1.0, F(20, 0, A50(10, 0.75)).F);
        Assert.Equal(0.3510, F(20, 0, A50(10, 1.0)).F, 4);
        Assert.Equal(0.0, F(20, 0, A50(10, 1.25)).F);
    }

    // ------------------------------------------------------------------ [7] le marqueur qui suit

    [Fact(DisplayName = "Ligne lue au temps [7], marqueur qui suit : receveur en (20 ; 0), D en (22 ; 0), adversaire en (20 ; 1,5) : f au moins égale à celle calculée avec la seule distance à D ; et sur une passe plus longue où la distance au receveur compte seule (D en (26 ; 0)), strictement plus grande")]
    public void LigneAuTemps_7_MarqueurQuiSuit()
    {
        ReglagesDeLaLigne r = Ligne();
        double avecReceveur = LaLigneDePasse.FermetureDUnAdversaire(r, 0, 0, 22, 0, 20, 0, A50(20, 1.5)).F;
        double seulementD = LaLigneDePasse.FermetureDUnAdversaire(r, 0, 0, 22, 0, 22, 0, A50(20, 1.5)).F;
        Assert.True(avecReceveur >= seulementD);
        Assert.Equal(1.0, avecReceveur);
        // Même idée, receveur plus loin de D : la distance au receveur fait monter f.
        double loinAvec = LaLigneDePasse.FermetureDUnAdversaire(r, 0, 0, 26, 0, 20, 0, A50(20, 4.5)).F;
        double loinSeulementD = LaLigneDePasse.FermetureDUnAdversaire(r, 0, 0, 26, 0, 26, 0, A50(20, 4.5)).F;
        Assert.True(loinAvec > loinSeulementD, $"Avec le receveur : {loinAvec} ; avec D seul : {loinSeulementD}");
    }

    // ------------------------------------------------------------------ [8] les passes lobées

    [Fact(DisplayName = "Ligne lue au temps [8], passes lobées inchangées : porteur en (40 ; 0), partenaire à 30 m en (70 ; 0), un adversaire en (68 ; 2,5), qui gêne la réception de la lobée et ferme la passe au sol ; la note de la passe lobée est la même avec la ligne lue à l'ancienne et au temps ; celle de la passe au sol, non")]
    public void LigneAuTemps_8_LobeesInchangees()
    {
        string racine = Essai("\"A\"", Tenu("A", 7), 3, Joueur("A", 7, "libre", "[40, 0]"), Joueur("A", 10, "fige", "[70, 0]"),
            Joueur("B", 4, "fige", "[68, 2.5]"));
        IReadOnlyList<NoteDOption> auTemps = Poser("essai", racine).Notes("A", 7);
        IReadOnlyList<NoteDOption> aLAncienne = Poser("essai", racine, ligneDAvant: true).Notes("A", 7);
        Assert.Equal(Option(aLAncienne, "passe_lobee", 10).Note, Option(auTemps, "passe_lobee", 10).Note);
        Assert.Equal(Option(aLAncienne, "passe_lobee", 10).Reussite, Option(auTemps, "passe_lobee", 10).Reussite);
        Assert.True(Option(auTemps, "passe_lobee", 10).Reussite < Reglages().LobeeReussiteBase - Reglages().LobeePerteParMetre * 30.0, "L'adversaire doit gêner la lobée");
        Assert.NotEqual(Option(aLAncienne, "passe_sol", 10).Note, Option(auTemps, "passe_sol", 10).Note);
    }

    // ------------------------------------------------------------------ [9] réglage refusé

    private static void EcrireReglage(string racine, string nom, string valeur)
    {
        string chemin = Path.Combine(racine, "donnees", "reglages", "agents.json");
        string texte = File.ReadAllText(chemin);
        var motif = new System.Text.RegularExpressions.Regex("(\"" + System.Text.RegularExpressions.Regex.Escape(nom) + "\":\\s*\\{\\s*\"valeur\":\\s*)[^,\\s]+,");
        if (!motif.IsMatch(texte)) throw new InvalidOperationException($"Réglage « {nom} » introuvable dans agents.json : le test est à revoir.");
        File.WriteAllText(chemin, motif.Replace(texte, m => m.Groups[1].Value + valeur + ",", 1));
    }

    [Fact(DisplayName = "Ligne lue au temps [9], réglage refusé : passe.marge_ligne à 0, négative ou au-dessus de 1 : le match est refusé avant de jouer, en français, le message nomme le réglage et dit quoi corriger ; 0,1 et 1 sont admis")]
    public void LigneAuTemps_9_ReglageRefuse()
    {
        foreach (string valeur in new[] { "0", "-0.3", "1.01" })
        {
            string racine = Essai("\"A\"", Tenu("A", 7), 3, Joueur("A", 7, "libre", "[50, 0]"));
            EcrireReglage(racine, "passe.marge_ligne", valeur);
            ErreurDEntree e = Assert.Throws<ErreurDEntree>(() => Jouer(racine, "essai"));
            Assert.Contains("Le réglage « passe.marge_ligne »", e.Message);
            Assert.Contains("plus grand que 0 et au plus 1", e.Message);
            Assert.Contains("Corrige la valeur dans donnees/reglages/agents.json", e.Message);
        }
        foreach (string valeur in new[] { "0.1", "1" })
        {
            string racine = Essai("\"A\"", Tenu("A", 7), 3, Joueur("A", 7, "libre", "[50, 0]"));
            EcrireReglage(racine, "passe.marge_ligne", valeur);
            Assert.IsType<Fin>(Jouer(racine, "essai")[^1]);
        }
    }

    // ------------------------------------------------------------------ [10] non-régression

    private static Valeur ReferencesAvantLaLigne() =>
        Valeur.LireJson(File.ReadAllText(Depot.Chemin("tests", "references", "empreintes-avant-ligne.json")));

    /// <summary>Une copie des données avec B4 de S12 et S13 à sa place d'avant, faite une fois, jamais écrite après.</summary>
    private static readonly Lazy<string> SituationsDAvantLaLigne = new(() => Depot.AvecLesSituationsDAvantLaLigne(Depot.CopieDesDonnees()));

    [Fact(DisplayName = "Ligne lue au temps [10], non-régression : avec la ligne lue à l'ancienne (MoteurAgents.LigneDePasseALAncienne, hors du fichier de réglages) et B4 de S12 et S13 à sa place d'avant, les 65 situations retrouvent l'empreinte d'avant la tâche 2.2f (tests/references/empreintes-avant-ligne.json)")]
    public void LigneAuTemps_10_NonRegression_Situations()
    {
        var donnees = new DonneesDuJeu(SituationsDAvantLaLigne.Value);
        Valeur situations = ReferencesAvantLaLigne().Chercher("situations")!;
        Assert.Equal(65, situations.Champs.Count);
        var ecarts = new List<string>();
        foreach (Champ c in situations.Champs)
        {
            // Tâche 2.2g : ces empreintes datent aussi d'avant le contrôle raté physique : le moteur rejoue le contrôle d'avant.
            var moteur = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus) { LigneDePasseALAncienne = true, ControleALAncienne = Depot.ControleDAvant, ReceveurViseALAncienne = true, SansProtectionDeLAxe = true, SansAnticipation = true };
            EntreeDuMatch entree = CommandeSituation.Entree(donnees, moteur, donnees.LireSituation(c.Nom), 1);
            string obtenue = ((Fin)JournalDuMatch.Jouer(moteur, entree).Last().Ligne).Empreinte;
            if (obtenue != c.Valeur.EnTexte()) ecarts.Add($"{c.Nom} : {c.Valeur.EnTexte()} attendue, {obtenue} obtenue");
        }
        Assert.True(ecarts.Count == 0, "Situations changées par la ligne d'avant : " + string.Join(" ; ", ecarts));
    }

    [Theory(DisplayName = "Ligne lue au temps [10], non-régression : avec la ligne lue à l'ancienne, les quatre matchs de référence retrouvent l'empreinte d'avant la tâche 2.2f (aff5.c431.55b8 pour la graine 42)")]
    [InlineData(1L)]
    [InlineData(42L)]
    [InlineData(43L)]
    [InlineData(2026L)]
    public void LigneAuTemps_10_NonRegression_Matchs(long graine)
    {
        string attendue = ReferencesAvantLaLigne().Chercher("graines")!.Chercher(graine.ToString(Invariant))!.EnTexte();
        EntreeDuMatch entree = PreparationDuMatch.Preparer(Depot.Racine, "agents", "base").Entree(graine, false);
        // Tâche 2.2g : ces empreintes datent aussi d'avant le contrôle raté physique : le moteur rejoue le contrôle d'avant.
            var moteur = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus) { LigneDePasseALAncienne = true, ControleALAncienne = Depot.ControleDAvant, ReceveurViseALAncienne = true, SansProtectionDeLAxe = true, SansAnticipation = true };
        Assert.Equal(attendue, ((Fin)JournalDuMatch.Jouer(moteur, entree).Last().Ligne).Empreinte);
    }

    // ------------------------------------------------------------------ [11] S12 et S13 recalées

    [Fact(DisplayName = "Ligne lue au temps [11], S12 et S13 recalées : S12, B4 en (66,78 ; −6,90) : retard 0,287 s, f vers A11 = 0,0448, vers A10 = 0 ; à 90 de qualité de décision, la passe va vers A10 sur vingt graines ; à 10, vers A11 sur une part des vingt (0,32 annoncé). S13, B4 en (45,5 ; 1,01) : retard 0,172 s, f = 0,4270 ; cran 1 il garde le ballon, cran 5 il passe")]
    public void LigneAuTemps_11_S12_S13_Recalees()
    {
        ReglagesDeLaLigne r = Ligne();
        (double f11, double e11) = LaLigneDePasse.FermetureDUnAdversaire(r, 60, 0, 75, -12, 75, -12, A50(66.78, -6.90));
        Assert.Equal((0.0448, 0.287), (Math.Round(f11, 4), Math.Round(e11, 3)));
        Assert.Equal(0.0, LaLigneDePasse.FermetureDUnAdversaire(r, 60, 0, 75, 12, 75, 12, A50(66.78, -6.90)).F);
        (double f13, double e13) = LaLigneDePasse.FermetureDUnAdversaire(r, 38, 0, 53, 0, 53, 0, A50(45.5, 1.01));
        Assert.Equal((0.4270, 0.172), (Math.Round(f13, 4), Math.Round(e13, 3)));

        int versA11 = 0;
        for (long graine = 1; graine <= 20; graine++)
        {
            Assert.Equal("passe>10:sol", Nom(PremierGeste(Jouer(Depot.Racine, "s12-qualite-90", graine))));
            string nom = Nom(PremierGeste(Jouer(Depot.Racine, "s12-qualite-10", graine)));
            Assert.Contains(nom, new[] { "passe>10:sol", "passe>11:sol" });
            if (nom == "passe>11:sol") versA11++;
        }
        Assert.InRange(versA11, 1, 19);
        Assert.Null(PremierGeste(Jouer(Depot.Racine, "s13-risque-1")));
        Assert.Equal("passe>10:sol", Nom(PremierGeste(Jouer(Depot.Racine, "s13-risque-5"))));
    }
}
