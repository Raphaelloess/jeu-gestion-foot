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
/// Tâche 2.2e (spécification, sous R57, « Le temps de réaction », point 44). Comportement réel reproduit : un joueur ne
/// part vers une passe qu'après l'avoir vue partir, en 0,65 à 0,75 s (recherche/tactique/03-passes-coupees-en-route.md,
/// repère 1). R = anticipation.reaction_moyenne + anticipation.reaction_ecart × (1 − 2 n(anticipation)) ; le joueur peut
/// changer de cible au pas P0 + N, N = plafond(R / 0,1 − 10⁻⁹). Les numéros entre crochets sont ceux de la liste « Tests à
/// écrire » de la spécification. Aucun test ne porte sur un nombre d'interceptions.
/// </summary>
public partial class TestsDuBallonJoue
{
    /// <summary>
    /// Met dans une copie des données la réaction d'avant la tâche 2.2e : moyenne et écart à 0,3, qui redonnent
    /// 0,6 × (1 − n(anticipation)). Pour les tests qui éprouvent un autre mécanisme que la réaction (freinage, choix
    /// attendre ou attaquer, filet, touche) : leurs chiffres viennent des programmes lancés avec cette réaction.
    /// </summary>
    private static string AvecLaReactionDAvant(string racine)
    {
        EcrireReglage(racine, "anticipation.reaction_moyenne", "0.3");
        EcrireReglage(racine, "anticipation.reaction_ecart", "0.3");
        return racine;
    }

    /// <summary>Une copie des données du dépôt avec la réaction d'avant, faite une fois, lue par plusieurs tests (jamais écrite après).</summary>
    private static readonly Lazy<string> ReactionDAvant = new(() => AvecLaReactionDAvant(Depot.CopieDesDonnees()));

    /// <summary>
    /// Tâche 2.2f : les empreintes d'avant la tâche 2.2e datent aussi d'avant la ligne lue au temps. Les tests de
    /// non-régression les rejouent donc avec la réaction d'avant, la ligne lue à l'ancienne (moteur réglé par
    /// MoteurAgents.LigneDePasseALAncienne) et B4 de S12 et S13 à sa place d'avant.
    /// </summary>
    private static readonly Lazy<string> ReactionEtLigneDAvant = new(() => Depot.AvecLesSituationsDAvantLaLigne(AvecLaReactionDAvant(Depot.CopieDesDonnees())));

    /// <summary>Tâche 2.2g : ces empreintes datent aussi d'avant le contrôle raté physique : le moteur rejoue le contrôle d'avant.</summary>
    private static MoteurAgents MoteurALaLigneDAvant() => new(Moteurs.ReglagesTactiquesNonLus) { SansTacleNiDribble = true, SansAccesAuPointDeCadrage = true, SansJeuDeTete = true, SansTirDeRepli = true, LigneDePasseALAncienne = true, ControleALAncienne = Depot.ControleDAvant, ReceveurViseALAncienne = true, SansProtectionDeLAxe = true, SansAnticipation = true, LectureDuPasseurJusquaD = true };

    private static Valeur ReferencesAvantLaReaction() =>
        Valeur.LireJson(File.ReadAllText(Depot.Chemin("tests", "references", "empreintes-avant-reaction.json")));

    // ------------------------------------------------------------------ [1] non-régression

    [Fact(DisplayName = "Temps de réaction [1], non-régression : avec anticipation.reaction_moyenne = anticipation.reaction_ecart = 0,3 (l'ancienne formule 0,6 × (1 − n)), les 65 situations retrouvent l'empreinte d'avant la tâche 2.2e (tests/references/empreintes-avant-reaction.json)")]
    public void TempsDeReaction_NonRegression_Situations()
    {
        var donnees = new DonneesDuJeu(ReactionEtLigneDAvant.Value);
        Valeur situations = ReferencesAvantLaReaction().Chercher("situations")!;
        Assert.Equal(65, situations.Champs.Count);
        var ecarts = new List<string>();
        foreach (Champ c in situations.Champs)
        {
            EntreeDuMatch entree = CommandeSituation.Entree(donnees, Moteur(), donnees.LireSituation(c.Nom), 1);
            string obtenue = ((Fin)JournalDuMatch.Jouer(MoteurALaLigneDAvant(), entree).Last().Ligne).Empreinte;
            if (obtenue != c.Valeur.EnTexte()) ecarts.Add($"{c.Nom} : {c.Valeur.EnTexte()} attendue, {obtenue} obtenue");
        }
        Assert.True(ecarts.Count == 0, "Situations changées par la réaction d'avant : " + string.Join(" ; ", ecarts));
    }

    [Theory(DisplayName = "Temps de réaction [1], non-régression : avec moyenne et écart à 0,3, les quatre matchs de référence retrouvent l'empreinte d'avant la tâche 2.2e (af5d.9893.72f2 pour la graine 42)")]
    [InlineData(1L)]
    [InlineData(42L)]
    [InlineData(43L)]
    [InlineData(2026L)]
    public void TempsDeReaction_NonRegression_Matchs(long graine)
    {
        string attendue = ReferencesAvantLaReaction().Chercher("graines")!.Chercher(graine.ToString(System.Globalization.CultureInfo.InvariantCulture))!.EnTexte();
        EntreeDuMatch entree = PreparationDuMatch.Preparer(ReactionEtLigneDAvant.Value, "agents", "base").Entree(graine, false);
        Assert.Equal(attendue, ((Fin)JournalDuMatch.Jouer(MoteurALaLigneDAvant(), entree).Last().Ligne).Empreinte);
    }

    // ------------------------------------------------------------------ [2] la formule

    [Fact(DisplayName = "Temps de réaction [2], la formule seule : R = 0,8 ; 0,7 ; 0,6 s à anticipation 0, 50, 100 (moyenne 0,7, écart 0,1) ; N = 8, 7, 6 pas ; pour chaque anticipation entière de 0 à 100, R > 0 et R ne monte jamais quand l'anticipation monte ; N ne prend que 8, 7, 6 ; à 0,3 et 0,3, l'ancienne formule (0,3 s, 3 pas à 50 ; 0 à 100)")]
    public void TempsDeReaction_LaFormule()
    {
        static double R(double a) => TempsDeReaction.EnSecondes(0.7, 0.1, a);
        Assert.Equal((0.8, 0.7, 0.6), (Math.Round(R(0), 12), Math.Round(R(50), 12), Math.Round(R(100), 12)));
        Assert.Equal((8L, 7L, 6L), (TempsDeReaction.EnPas(R(0), 0.1), TempsDeReaction.EnPas(R(50), 0.1), TempsDeReaction.EnPas(R(100), 0.1)));
        // Le tableau de la spécification : 25 → 8 pas, 75 → 7, 90 (B6 de S22) → 0,62 s, 7 pas.
        Assert.Equal((8L, 7L, 7L), (TempsDeReaction.EnPas(R(25), 0.1), TempsDeReaction.EnPas(R(75), 0.1), TempsDeReaction.EnPas(R(90), 0.1)));
        Assert.Equal(0.62, Math.Round(R(90), 12));
        double avant = double.PositiveInfinity;
        for (int a = 0; a <= 100; a++)
        {
            double r = R(a);
            Assert.True(r > 0.0, $"Anticipation {a} : R = {r}");
            Assert.True(r <= avant, $"Anticipation {a} : R = {r} monte (avant : {avant})");
            Assert.Contains(TempsDeReaction.EnPas(r, 0.1), new long[] { 6, 7, 8 });
            avant = r;
        }
        // La règle d'avant : 0,6 × (1 − n) ; 3 pas à 50, 6 à 0, aucun à 100.
        Assert.Equal(0.3, TempsDeReaction.EnSecondes(0.3, 0.3, 50), 12);
        Assert.Equal((6L, 3L, 0L, 1L), (TempsDeReaction.EnPas(TempsDeReaction.EnSecondes(0.3, 0.3, 0), 0.1), TempsDeReaction.EnPas(TempsDeReaction.EnSecondes(0.3, 0.3, 50), 0.1),
            TempsDeReaction.EnPas(TempsDeReaction.EnSecondes(0.3, 0.3, 100), 0.1), TempsDeReaction.EnPas(TempsDeReaction.EnSecondes(0.3, 0.3, 90), 0.1)));
        // Le reste : R − écoulé avant le pas N, zéro à partir de lui (jamais un « presque zéro » d'arrondi).
        Assert.Equal(0.1, TempsDeReaction.Reste(0.7, 6, 0.1), 9);
        Assert.Equal(0.0, TempsDeReaction.Reste(0.7, 7, 0.1));
        Assert.Equal(0.0, TempsDeReaction.Reste(0.7, 12, 0.1));
        Assert.Equal(0.7, TempsDeReaction.Reste(0.7, 0, 0.1));
    }

    // ------------------------------------------------------------------ [3] pas de départ avant la réaction

    /// <summary>
    /// A6 en (40 ; 0) passe au sol, sans erreur, à 14 m/s, vers A10 en (75 ; 0) : 35 m. B4, à mi-chemin, à 3 m de la ligne,
    /// en (57,5 ; 3), anticipation « anticipation ». Chaque joueur qui décide reste sur place tant que R57 ne l'envoie pas.
    /// Mise en place trouvée par essais (tâche 2.2e) : à la vitesse par défaut (20 m/s au départ), B4 n'a aucun point d'accès,
    /// même avec l'ancienne réaction ; à 14 m/s, il en a un dès qu'il peut le chercher, avec l'une et l'autre réaction.
    /// </summary>
    private static string PasseLongueAvecUnAdversaire(int anticipation, bool reactionDAvant = false)
    {
        string racine = Essai("\"A\"", Tenu("A", 6), 30,
            Joueur("A", 6, "force_puis_fige", "[40, 0]", geste: Passe("[75, 0]", "10", "sol", "14"), attributs: Cinquante),
            Joueur("A", 10, "libre", "[75, 0]", attributs: Cinquante),
            Joueur("B", 4, "libre", "[57.5, 3]", attributs: "{\"vitesse\": 50, \"acceleration\": 50, \"anticipation\": " + anticipation + ", \"controle\": 50}"));
        return reactionDAvant ? AvecLaReactionDAvant(racine) : racine;
    }

    private static long PremierPasAvecLeMotif(IEnumerable<LigneDuJournal> lignes, string equipe, int numero, string motif) =>
        Trames(lignes).First(t => Motif(t, equipe, numero) == "\"" + motif + "\"").Pas;

    [Theory(DisplayName = "Temps de réaction [3] : passe au sol de 35 m à 14 m/s, B4 à mi-chemin à 3 m de la ligne. Réaction d'avant (anticipation 50, 3 pas) : B4 part vers la ligne au pas 4 (la mise en place convient). Réaction de 2.2e : aux pas 1 à 7 (P0 à P0 + 6, P0 = 1, le pas de la frappe), B4 n'a jamais le motif interception et reste où sa Décision le tient ; premier motif interception au pas 8 (P0 + 7) à anticipation 50, au pas 9 à 0, au pas 7 à 100")]
    [InlineData(50, 8L)]
    [InlineData(0, 9L)]
    [InlineData(100, 7L)]
    public void TempsDeReaction_PasDeDepartAvantLaReaction(int anticipation, long premierPas)
    {
        // Contre-épreuve : la scène envoie bien B4 vers la ligne avec l'ancienne réaction (P0 + 3).
        Assert.Equal(4L, PremierPasAvecLeMotif(JouerEnRestant(PasseLongueAvecUnAdversaire(50, reactionDAvant: true)), "B", 4, "interception"));

        List<LigneDuJournal> lignes = JouerEnRestant(PasseLongueAvecUnAdversaire(anticipation));
        Evenement passe = lignes.OfType<Evenement>().First(e => e.Genre == "passe");
        Assert.Equal(1L, passe.Pas);
        Trame[] t = Trames(lignes);
        PointCm depart = J(t[0], "B", 4).Position;
        for (long pas = 1; pas < premierPas; pas++)
        {
            Assert.NotEqual("\"interception\"", Motif(t[pas], "B", 4));
            Assert.Equal(depart, J(t[pas], "B", 4).Position);
        }
        Assert.Equal(premierPas, PremierPasAvecLeMotif(lignes, "B", 4, "interception"));
    }

    [Fact(DisplayName = "Temps de réaction [3], le partenaire visé, avec le visé d'avant la tâche 2.2h (il attendait sa réaction comme les autres) : dans la même scène, A10 (anticipation 50) a son premier motif reception 4 pas plus tard qu'avec la réaction d'avant (7 pas de réaction au lieu de 3). Depuis la tâche 2.2h il n'attend plus : voir « R57, le receveur visé n'attend pas »")]
    public void TempsDeReaction_LePartenaireVise()
    {
        var viseDAvant = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus) { SansTacleNiDribble = true, ReceveurViseALAncienne = true };
        long avant = PremierPasAvecLeMotif(JouerEnRestant(PasseLongueAvecUnAdversaire(50, reactionDAvant: true), viseDAvant), "A", 10, "reception");
        long apres = PremierPasAvecLeMotif(JouerEnRestant(PasseLongueAvecUnAdversaire(50), viseDAvant), "A", 10, "reception");
        Assert.Equal((4L, 8L), (avant, apres));
    }

    // ------------------------------------------------------------------ [4] R58, la fonction du rayon seule

    [Fact(DisplayName = "Temps de réaction [4], R58, la fonction du rayon seule : un joueur d'anticipation 50 est surpris 7 pas (rayon 0,4 m aux pas P0 à P0 + 6, 1 m au pas P0 + 7) ; à 100, 6 pas ; à 0, 8 pas")]
    public void TempsDeReaction_RayonDuJoueurSurpris()
    {
        string racine = Essai("\"A\"", Tenu("A", 7), 3,
            Joueur("A", 7, "libre", "[50, 0]", attributs: Cinquante),
            Joueur("B", 4, "libre", "[60, 0]", attributs: Cinquante),
            Joueur("B", 5, "libre", "[60, 5]", attributs: "{\"vitesse\": 50, \"acceleration\": 50, \"anticipation\": 100, \"controle\": 50}"),
            Joueur("B", 6, "libre", "[60, 10]", attributs: "{\"vitesse\": 50, \"acceleration\": 50, \"anticipation\": 0, \"controle\": 50}"));
        Suivi s = JouerEnLisantLEtat(racine, "B", 4);
        PhysiqueDuPas p = s.Physique;
        PhotoDeLInstant photo = s.Etat.Photographier();
        JoueurVu Vu(int numero) => photo.Joueurs.Single(j => j.Equipe == "B" && j.Numero == numero);
        foreach ((int numero, long surpris) in new[] { (4, 7L), (5, 6L), (6, 8L) })
        {
            for (long k = 0; k < surpris; k++) Assert.Equal((numero, k, 0.4), (numero, k, p.RayonDeContactApres(Vu(numero), k)));
            Assert.Equal((numero, surpris, 1.0), (numero, surpris, p.RayonDeContactApres(Vu(numero), surpris)));
        }
    }

    // ------------------------------------------------------------------ [5] réglages refusés

    [Fact(DisplayName = "Temps de réaction [5], réglages refusés avant de jouer : anticipation.reaction_moyenne à 0, négative ou au-dessus de 2 ; anticipation.reaction_ecart négatif ou au-dessus de la moyenne ; le message nomme le réglage et dit quoi corriger. 0,3 et 0,3 sont admis, 2 et 2 aussi")]
    public void TempsDeReaction_ReglagesRefuses()
    {
        foreach ((string nom, string valeur) in new[] { ("anticipation.reaction_moyenne", "0"), ("anticipation.reaction_moyenne", "-0.1"), ("anticipation.reaction_moyenne", "2.1"),
                     ("anticipation.reaction_ecart", "-0.1"), ("anticipation.reaction_ecart", "0.71") })
        {
            string racine = Essai("\"A\"", Tenu("A", 7), 3, Joueur("A", 7, "libre", "[50, 0]"));
            EcrireReglage(racine, nom, valeur);
            ErreurDEntree e = Assert.Throws<ErreurDEntree>(() => Jouer(racine, "essai"));
            Assert.Contains($"Le réglage « {nom} »", e.Message);
            Assert.Contains("Corrige la valeur dans donnees/reglages/agents.json", e.Message);
        }
        foreach ((string moyenne, string ecart) in new[] { ("0.3", "0.3"), ("2", "2") })
        {
            string racine = Essai("\"A\"", Tenu("A", 7), 3, Joueur("A", 7, "libre", "[50, 0]"));
            EcrireReglage(racine, "anticipation.reaction_moyenne", moyenne);
            EcrireReglage(racine, "anticipation.reaction_ecart", ecart);
            Assert.IsType<Fin>(Jouer(racine, "essai")[^1]);
        }
    }

    // ------------------------------------------------------------------ [6] R75, le défenseur désigné

    [Theory(DisplayName = "Temps de réaction [6], R75 : dans les scènes de désignation S29, S30 (coupe), S30 (pressing, cran 1) et S36, où tous les candidats ont 50 d'anticipation, la suite des désignations des deux équipes (pas, porteur, défenseur, choix, partenaire X), lue dans les photos, est la même avec la réaction d'avant et avec celle de 2.2e")]
    [InlineData("s29")]
    [InlineData("s30-coupe")]
    [InlineData("s30-pressing-1")]
    [InlineData("s36")]
    public void TempsDeReaction_LeDefenseurDesigneNeChangePas(string situation)
    {
        static List<DesignationVue> Designations(string racine, string situation)
        {
            var donnees = new DonneesDuJeu(racine);
            EntreeDuMatch entree = CommandeSituation.Entree(donnees, Moteur(), donnees.LireSituation(situation), 1);
            var vues = new List<DesignationVue>();
            // L'espion voit chaque photo et rend « rien » : les annonces de la vraie Décision passent (TestsDuDefenseurDesigne).
            var moteur = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus, null, p =>
            {
                foreach (DesignationVue? d in new[] { p.DesignationDeA, p.DesignationDeB })
                    if (d != null && !vues.Contains(d)) vues.Add(d);
                return null!;
            });
            JournalDuMatch.Jouer(moteur, entree).ToList();
            return vues;
        }
        List<DesignationVue> avant = Designations(ReactionDAvant.Value, situation);
        List<DesignationVue> apres = Designations(Depot.Racine, situation);
        Assert.Equal(avant, apres);
        if (situation != "s36") Assert.Contains(avant, d => d.NumeroDuDefenseur != null);
    }

    // ------------------------------------------------------------------ S22 à la réaction de 2.2e (constat)

    [Fact(DisplayName = "Temps de réaction, S22 (constat) : B6, anticipation 90, réagit en 0,62 s (7 pas) au lieu de 0,06 s (1 pas) : aux pas 1 à 7 il n'a jamais le motif interception ; il ne coupe plus la passe au pas 9")]
    public void TempsDeReaction_S22()
    {
        List<LigneDuJournal> lignes = Jouer(Depot.Racine, "s22");
        Trame[] t = Trames(lignes);
        for (int pas = 1; pas <= 7; pas++) Assert.NotEqual("\"interception\"", Motif(t[pas], "B", 6));
        Assert.DoesNotContain(Faits(lignes), e => e.Genre == "controle" && e.Equipe == "B" && e.Joueur == 6 && e.Pas == 9);
    }
}
