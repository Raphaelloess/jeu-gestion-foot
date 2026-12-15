using Jeu.Commande;
using Jeu.Match.Agents.Etat;
using Jeu.Commande.Commandes;
using Jeu.Donnees;
using Jeu.Match.Agents;
using Jeu.Match.Agents.Physique;
using Jeu.Match.Contrat;
using Jeu.Noyau;
using Xunit;

namespace Jeu.Tests.Agents;

/// <summary>
/// Tâche 2.2, étape 3 (spécification, sous R57 « Au plus k adversaires vers une passe au sol », point 42, et sous R58
/// « Contact d'un joueur surpris par la frappe », point 43). Les valeurs attendues viennent de
/// specs/moteur-de-match/calculs/joueurs_au_ballon.py (sections 1, 1b et 2) : passe de A6, en (0 ; 0) dans le calcul, vers
/// A10 en (20 ; 6) ; ici, le calcul est posé en u = 40 + x, v = y. Comme dans le calcul, chaque joueur qui décide reste sur
/// place tant que R57 ne l'envoie pas au ballon (Décision d'essai « Rester »), et tous les attributs utiles sont à 50.
/// </summary>
public partial class TestsDuBallonJoue
{
    private const string Cinquante = "{\"vitesse\": 50, \"acceleration\": 50, \"anticipation\": 50, \"controle\": 50}";

    private static readonly (int Numero, double X, double Y)[] BlocDuCalcul =
    {
        (2, 23.0, -12.0), (3, 25.0, -3.0), (4, 25.0, 4.0), (5, 23.0, 13.0), (6, 9.0, -11.0),
        (7, 1.6, -1.2), (8, 8.0, 5.5), (9, 10.0, 13.0), (10, -7.0, -4.0), (11, -7.0, 5.0),
    };

    private static string Position(double x, double y) =>
        "[" + (40.0 + x).ToString("0.###", System.Globalization.CultureInfo.InvariantCulture) + ", " + y.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture) + "]";

    /// <summary>La passe type du calcul (section 1), avec le bloc donné ; « attributs » remplace ceux d'un adversaire.</summary>
    private static string PasseTypeDuCalcul(IEnumerable<(int Numero, double X, double Y)> bloc, int duree = 30, Func<int, string>? attributs = null)
    {
        var joueurs = new List<string>
        {
            Joueur("A", 6, "force_puis_fige", Position(0, 0), geste: Passe(Position(20, 6), "10", "sol"), attributs: Cinquante),
            Joueur("A", 10, "libre", Position(20, 6), attributs: Cinquante),
        };
        foreach ((int numero, double x, double y) in bloc)
            joueurs.Add(Joueur("B", numero, "libre", Position(x, y), attributs: attributs?.Invoke(numero) ?? Cinquante));
        return Essai("\"A\"", Tenu("A", 6), duree, joueurs.ToArray());
    }

    private static List<LigneDuJournal> JouerEnRestant(string racine, MoteurAgents? moteur = null)
    {
        var donnees = new DonneesDuJeu(racine);
        EntreeDuMatch entree = CommandeSituation.Entree(donnees, Moteur(), donnees.LireSituation("essai"), 1);
        IDecision decision = new DecisionDEssai((_, j) => Rester(j));
        MoteurAgents m = moteur is null ? Moteur(decision) : new MoteurAgents(Moteurs.ReglagesTactiquesNonLus, decision) { SansFiltreAvantLeReceveur = moteur.SansFiltreAvantLeReceveur, ReceveurViseALAncienne = moteur.ReceveurViseALAncienne };
        return JournalDuMatch.Jouer(m, entree).Select(l => l.Ligne).ToList();
    }

    /// <summary>Les numéros des joueurs de B qui ont eu le motif « interception » dans au moins une trame, dans l'ordre.</summary>
    private static int[] Intercepteurs(IEnumerable<LigneDuJournal> lignes) =>
        Trames(lignes).SelectMany(t => t.JoueursB.Where(j => Motif(t, "B", j.Numero) == "\"interception\"").Select(j => j.Numero))
            .Distinct().OrderBy(x => x).ToArray();

    // ------------------------------------------------------------------ R57, au plus k adversaires (point 42)

    [Theory(DisplayName = "R57, au plus k [3] : passe type du calcul (section 1), filtre « avant le receveur » actif : tous les points des dix adversaires sont après le contact prévu de A10, personne n'a le motif interception, pour k = 1 comme pour k = 2 ; sans le filtre et à k = 10 (règle d'avant), ils courent tous")]
    [InlineData(1)]
    [InlineData(2)]
    public void R57_AuPlusK_PasseType(int k)
    {
        string racine = PasseTypeDuCalcul(BlocDuCalcul);
        EcrireReglage(racine, "chasse.k_interception", k.ToString(System.Globalization.CultureInfo.InvariantCulture));
        Assert.Empty(Intercepteurs(JouerEnRestant(racine)));

        // Contre-épreuve : la règle d'avant (k = 10, sans filtre) envoie bien le bloc entier (calcul : « 10 courent »).
        EcrireReglage(racine, "chasse.k_interception", "10");
        Assert.Equal(new[] { 2, 3, 4, 5, 6, 7, 8, 9, 10, 11 }, Intercepteurs(JouerEnRestant(racine, new MoteurAgents(Moteurs.ReglagesTactiquesNonLus) { SansTacleNiDribble = true, SansFiltreAvantLeReceveur = true })));
    }

    [Theory(DisplayName = "R57, au plus k [2] : variante 1b du calcul, B8 en (10 ; 3,8) et B9 en (14 ; 4,9), à moins d'1 m de la ligne, avant A10 ; filtre actif : k = 1, seul B8 a le motif interception ; k = 2, B8 et B9")]
    [InlineData(1, new[] { 8 })]
    [InlineData(2, new[] { 8, 9 })]
    public void R57_AuPlusK_Variante1b(int k, int[] attendus)
    {
        var bloc = BlocDuCalcul.Select(b => b.Numero switch { 8 => (8, 10.0, 3.8), 9 => (9, 14.0, 4.9), _ => b }).ToArray();
        string racine = PasseTypeDuCalcul(bloc);
        EcrireReglage(racine, "chasse.k_interception", k.ToString(System.Globalization.CultureInfo.InvariantCulture));
        List<LigneDuJournal> lignes = JouerEnRestant(racine);
        Assert.Equal(attendus, Intercepteurs(lignes));
        // Jamais plus de k au même pas.
        Assert.All(Trames(lignes), t => Assert.True(t.JoueursB.Count(j => Motif(t, "B", j.Numero) == "\"interception\"") <= k));
    }

    [Fact(DisplayName = "R57, au plus k [4, 5] : le filtre seul ; sans point du visé (limite absente), tout point passe ; un point à la même abscisse que celui du visé est écarté (strictement avant) ; un point avant passe")]
    public void R57_AuPlusK_Filtre()
    {
        Assert.True(PhysiqueDuPas.FiltrePasse(42.0, null));
        Assert.True(PhysiqueDuPas.FiltrePasse(0.0, null));
        Assert.False(PhysiqueDuPas.FiltrePasse(17.6, 17.6));
        Assert.False(PhysiqueDuPas.FiltrePasse(21.36, 17.6));
        Assert.True(PhysiqueDuPas.FiltrePasse(9.78, 17.6));
    }

    [Fact(DisplayName = "R57, au plus k [6] : égalités du classement ; le pas du ballon d'abord ; au même pas, celui qui court déjà reste devant ; même pas et aucun ne court, la plus petite distance ; même distance, le plus petit numéro")]
    public void R57_AuPlusK_Egalites()
    {
        static int C((long, bool, double, int) a, (long, bool, double, int) b) => PhysiqueDuPas.ComparerLesCandidats(a, b);
        Assert.True(C((7, false, 9.0, 9), (8, true, 1.0, 2)) < 0);   // premier au ballon, même s'il est loin et ne court pas
        Assert.True(C((8, true, 9.0, 9), (8, false, 1.0, 2)) < 0);   // même pas : celui qui court déjà
        Assert.True(C((8, false, 1.0, 9), (8, false, 2.0, 2)) < 0);  // aucun ne court : la plus petite distance
        Assert.True(C((8, false, 1.0, 2), (8, false, 1.0, 9)) < 0);  // même distance : le plus petit numéro
        Assert.True(C((8, false, 1.0, 9), (8, false, 1.0, 2)) > 0);
    }

    [Fact(DisplayName = "R57, au plus k [7] : remplacement. B3 (anticipation 50) part au pas 3 ; B8 (anticipation 0, 6 pas de réaction), posé près de la ligne, a son point plus tôt quand sa réaction s'écoule : il remplace B3 au même pas ; B3 reprend la cible de sa Décision (motif placement) et son choix de course est vidé")]
    public void R57_AuPlusK_Remplacement()
    {
        // B3 en (14 ; 6,9) : à peu près 1 m de la ligne vers 14,5 m ; B8 en (8 ; 3,4), sur la ligne avant lui, réaction 0,6 s.
        // Tâche 2.2e : réaction d'avant (0,3 s à 50, 0,6 s à 0) ; le test éprouve le remplacement, pas la réaction.
        var bloc = new[] { (3, 14.0, 6.9), (8, 8.0, 3.4) };
        string racine = AvecLaReactionDAvant(PasseTypeDuCalcul(bloc, attributs: n => n == 8 ? "{\"vitesse\": 50, \"acceleration\": 50, \"anticipation\": 0, \"controle\": 50}" : Cinquante));
        List<LigneDuJournal> lignes = JouerEnRestant(racine);
        Trame[] t = Trames(lignes);
        long Premier(int numero) => t.First(x => Motif(x, "B", numero) == "\"interception\"").Pas;
        long departB3 = Premier(3), departB8 = Premier(8);
        Assert.True(departB3 < departB8, $"B3 part au pas {departB3}, B8 au pas {departB8}");
        // Au pas où B8 part, B3 n'a plus le motif interception (au plus un à la fois, k = 1).
        Assert.Equal("\"placement\"", Motif(t.Single(x => x.Pas == departB8), "B", 3));
        Assert.True(Motif(t.Single(x => x.Pas == departB8 - 1), "B", 3) == "\"interception\"");
        // Son choix de course est vidé (état du joueur, lu par la copie de la boucle).
        Suivi s = JouerEnLisantLEtat(racine, "B", 3);
        Assert.NotNull(s.Apres[departB8 - 1].Choix);
        Assert.Null(s.Apres[departB8].Choix);
    }

    [Fact(DisplayName = "R57, au plus k [6], dans le moteur : « celui qui court déjà reste ». B3 (anticipation 50), à 1,2 m de la ligne vers 11 m, part le premier ; B8 (anticipation 0), de l'autre côté, 0,6 m de la ligne vers 11,2 m, devient candidat trois pas plus tard avec un point que le ballon atteint au même pas que celui de B3, et lui-même plus près de son point : B3 garde le ballon, B8 n'a jamais le motif interception")]
    public void R57_AuPlusK_CourtDejaDansLeMoteur()
    {
        // Positions trouvées par balayage (tâche 2.2, étape 3) : sans le critère 2 du classement (CourtDeja forcé à faux dans
        // CourseAuBallon.cs), B8 remplace B3 dès qu'il est candidat (motifs des trames 0 à 8 « ....33388 ») ; avec lui, B3 court jusqu'au ballon (« ....33333 »).
        double ux = 20 / 20.88, uy = 6 / 20.88, px = -uy, py = ux;
        // Tâche 2.2e : réaction d'avant (positions trouvées avec elle) ; le test éprouve le classement, pas la réaction.
        var bloc = new[] { (3, 11.0 * ux + 1.2 * px, 11.0 * uy + 1.2 * py), (8, 11.2 * ux - 0.6 * px, 11.2 * uy - 0.6 * py) };
        string racine = AvecLaReactionDAvant(PasseTypeDuCalcul(bloc, attributs: n => n == 8 ? "{\"vitesse\": 50, \"acceleration\": 50, \"anticipation\": 0, \"controle\": 50}" : Cinquante));
        Trame[] t = Trames(JouerEnRestant(racine));
        string suite = string.Join("", t.Take(10).Select(x => Motif(x, "B", 3) == "\"interception\"" ? "3" : Motif(x, "B", 8) == "\"interception\"" ? "8" : "."));
        Assert.Equal("....33333.", suite);
        Assert.DoesNotContain(8, Intercepteurs(JouerEnRestant(racine)));
    }

    // ------------------------------------------------------------------ R58, contact d'un joueur surpris (point 43)

    /// <summary>A7 en (50 ; 0) passe au sol, sans erreur, vers A10 en (70 ; 0) ; B4 posé à 0,77 m de A7, sous l'angle θ (0 = devant).</summary>
    private static List<LigneDuJournal> PresseurColle(double theta, int anticipation)
    {
        double a = theta * Math.PI / 180.0;
        string position = "[" + (50.0 + 0.77 * Math.Cos(a)).ToString("0.####", System.Globalization.CultureInfo.InvariantCulture) + ", " +
                          (0.77 * Math.Sin(a)).ToString("0.####", System.Globalization.CultureInfo.InvariantCulture) + "]";
        string racine = Essai("\"A\"", Tenu("A", 7), 8,
            Joueur("A", 7, "force_puis_fige", "[50, 0]", geste: Passe("[70, 0]", "10", "sol"), attributs: Cinquante),
            Joueur("A", 10, "libre", "[70, 0]", attributs: Cinquante),
            Joueur("B", 4, "libre", position, attributs: "{\"vitesse\": 50, \"acceleration\": 50, \"anticipation\": " + anticipation + ", \"controle\": 50}"));
        return JouerEnRestant(racine);
    }

    [Theory(DisplayName = "R58, joueur surpris [2] (repris à la tâche 2.2e, test 4) : presseur B4 à 0,77 m du passeur, passe de 20 m. Anticipation 50 : derrière (180°) et à côté (90°), aucun contact pendant les 0,4 s ; devant (0°), contact au pas 1 (le pas de la frappe). Anticipation 100 (réaction 0,6 s, 6 pas : il n'est plus « jamais surpris ») : derrière et à côté, aucun contact pendant 6 pas ; devant, contact au pas 1 (dans ses jambes)")]
    [InlineData(180.0, 50, false, 4)]
    [InlineData(90.0, 50, false, 4)]
    [InlineData(0.0, 50, true, 0)]
    [InlineData(180.0, 100, false, 6)]
    [InlineData(90.0, 100, false, 6)]
    [InlineData(0.0, 100, true, 0)]
    public void R58_JoueurSurpris_PresseurColle(double theta, int anticipation, bool contactAuPas1, int pasSansContact)
    {
        List<LigneDuJournal> lignes = PresseurColle(theta, anticipation);
        Evenement passe = lignes.OfType<Evenement>().First(e => e.Genre == "passe");
        Assert.Equal(1L, passe.Pas);
        if (contactAuPas1)
        {
            Assert.Equal(("1", "{\"equipe\":\"B\",\"numero\":4}"), (Champ(passe, "pas_fin"), Champ(passe, "touche_par")));
        }
        else
        {
            bool b4AuDepart = lignes.OfType<Evenement>().Any(e => e.Genre == "controle" && e.Equipe == "B" && e.Joueur == 4 && e.Pas <= pasSansContact);
            Assert.False(b4AuDepart, $"B4 touche la passe dans les {pasSansContact} premiers pas alors qu'il est surpris");
            Assert.NotEqual("{\"equipe\":\"B\",\"numero\":4}", Champ(passe, "touche_par"));
        }
    }

    [Fact(DisplayName = "R58, joueur surpris [3] : le partenaire visé n'est jamais surpris ; S23 : A10 contrôle au pas 4. Avec la réaction d'avant (0,3 s), en u = 59,95, empreinte 5bfd.47d2.6b16 ; depuis la tâche 2.2e (0,7 s, 7 pas), il n'a pas encore bougé quand le ballon arrive : contact au pas 4 à sa place, u = 60,00, empreinte 5a6f.1625.9747 (avec la ligne lue à l'ancienne ; a641.52c1.6acc depuis la tâche 2.2f, où A10 rejoue ensuite le ballon vers A7 au lieu de conduire). Ces trois empreintes se retrouvent avec le contrôle d'avant la tâche 2.2g ; avec le contrôle de la tâche 2.2g (raté imposé, ballon qui roule) : même contact, empreinte 683d.b46b.90bb. Ces quatre empreintes se retrouvent avec le visé d'avant la tâche 2.2h ; aujourd'hui A10, visé, part vers le ballon dès le pas 2 : contact au pas 4 en u = 59,71, empreinte d8de.6a3f.bcdf")]
    public void R58_JoueurSurpris_S23()
    {
        foreach ((string racine, long x, string empreinte, bool ligneDAvant, bool controleDAvant, bool viseDAvant) in new[]
                 {
                     (ReactionDAvant.Value, 745L, "5bfd.47d2.6b16", true, true, true), (Depot.Racine, 750L, "5a6f.1625.9747", true, true, true),
                     (Depot.Racine, 750L, "a641.52c1.6acc", false, true, true), (Depot.Racine, 750L, "683d.b46b.90bb", false, false, true),
                     (Depot.Racine, 721L, "d8de.6a3f.bcdf", false, false, false),
                 })
        {
            List<LigneDuJournal> lignes = Jouer(racine, "s23", ligneDAvant: ligneDAvant, controleDAvant: controleDAvant, viseDAvant: viseDAvant);
            Evenement controle = lignes.OfType<Evenement>().First(e => e.Genre == "controle");
            Assert.Equal((4L, "A", 10, x), (controle.Pas, controle.Equipe, controle.Joueur!.Value, controle.Position!.Value.X));
            Assert.Equal(empreinte, ((Fin)lignes[^1]).Empreinte);
        }
    }

    [Theory(DisplayName = "R58, joueur surpris, « jamais surpris : le partenaire visé » : A7 passe vers (60 ; 0) ; un partenaire posé à 0,7 m de la ligne, juste à côté du passeur, touche le ballon au pas 1 s'il est le visé ; s'il ne l'est pas (passe pour A10, plus loin), il est surpris et le ballon passe")]
    [InlineData(9, true)]
    [InlineData(10, false)]
    public void R58_JoueurSurpris_LeViseJamais(int vise, bool contactDuA9AuPas1)
    {
        string racine = Essai("\"A\"", Tenu("A", 7), 6,
            Joueur("A", 7, "force_puis_fige", "[50, 0]", geste: Passe("[60, 0]", vise.ToString(System.Globalization.CultureInfo.InvariantCulture), "sol"), attributs: Cinquante),
            Joueur("A", 9, "libre", "[50.6, 0.7]", attributs: Cinquante),
            Joueur("A", 10, "libre", "[60, 0]", attributs: Cinquante));
        Evenement passe = JouerEnRestant(racine).OfType<Evenement>().First(e => e.Genre == "passe");
        bool a9AuPas1 = Champ(passe, "pas_fin") == "1" && Champ(passe, "touche_par") == "{\"equipe\":\"A\",\"numero\":9}";
        Assert.Equal(contactDuA9AuPas1, a9AuPas1);
    }

    [Fact(DisplayName = "R57 et R58, réglages refusés avant le match : chasse.k_interception hors de 1 à 10 ou non entier ; controle.rayon_surpris négatif ou plus grand que controle.rayon ; le message nomme le réglage et dit quoi corriger")]
    public void R57R58_ReglagesRefuses()
    {
        foreach ((string nom, string valeur) in new[] { ("chasse.k_interception", "0"), ("chasse.k_interception", "11"), ("chasse.k_interception", "1.5"),
                     ("controle.rayon_surpris", "-0.1"), ("controle.rayon_surpris", "1.2") })
        {
            string racine = Essai("\"A\"", Tenu("A", 7), 3, Joueur("A", 7, "libre", "[50, 0]"));
            EcrireReglage(racine, nom, valeur);
            ErreurDEntree e = Assert.Throws<ErreurDEntree>(() => Jouer(racine, "essai"));
            Assert.Contains($"Le réglage « {nom} »", e.Message);
            Assert.Contains("Corrige la valeur dans donnees/reglages/agents.json", e.Message);
        }
    }

    // ------------------------------------------------------------------ non-régression (R57 [1], R58 [1])

    private static Valeur ReferencesAvant() => Valeur.LireJson(File.ReadAllText(Depot.Chemin("tests", "references", "empreintes-avant-joueurs-au-ballon.json")));

    /// <summary>Une copie des données avec la règle d'avant : chasse.k_interception = 10, controle.rayon_surpris = 1,0.</summary>
    private static string RegleDAvant()
    {
        string racine = Depot.CopieDesDonnees();
        EcrireReglage(racine, "chasse.k_interception", "10");
        EcrireReglage(racine, "controle.rayon_surpris", "1.0");
        // Tâche 2.2e : ces empreintes datent d'avant la nouvelle réaction ; on remet aussi l'ancienne (0,3 et 0,3).
        // Tâche 2.2f : et d'avant la ligne lue au temps : B4 de S12 et S13 à sa place d'avant, moteur à la ligne d'avant.
        // Tâche 2.2g : et d'avant le contrôle raté physique : moteur au contrôle d'avant (Depot.ControleDAvant).
        return Depot.AvecLesSituationsDAvantLaLigne(AvecLaReactionDAvant(racine));
    }

    [Fact(DisplayName = "R57 au plus k [1], R58 joueur surpris [1] : avec chasse.k_interception = 10, le filtre « avant le receveur » éteint et controle.rayon_surpris = 1,0, les 65 situations retrouvent l'empreinte du commit des compteurs (tests/references/empreintes-avant-joueurs-au-ballon.json)")]
    public void NonRegression_Situations()
    {
        string racine = RegleDAvant();
        var donnees = new DonneesDuJeu(racine);
        Valeur situations = ReferencesAvant().Chercher("situations")!;
        Assert.Equal(65, situations.Champs.Count);
        var ecarts = new List<string>();
        foreach (Champ c in situations.Champs)
        {
            var moteur = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus) { SansTacleNiDribble = true, SansAccesAuPointDeCadrage = true, SansJeuDeTete = true, SansTirDeRepli = true, SansFiltreAvantLeReceveur = true, LigneDePasseALAncienne = true, ControleALAncienne = Depot.ControleDAvant, ReceveurViseALAncienne = true, SansProtectionDeLAxe = true, SansAnticipation = true, LectureDuPasseurJusquaD = true };
            EntreeDuMatch entree = CommandeSituation.Entree(donnees, moteur, donnees.LireSituation(c.Nom), 1);
            string obtenue = ((Fin)JournalDuMatch.Jouer(moteur, entree).Last().Ligne).Empreinte;
            if (obtenue != c.Valeur.EnTexte()) ecarts.Add($"{c.Nom} : {c.Valeur.EnTexte()} attendue, {obtenue} obtenue");
        }
        Assert.True(ecarts.Count == 0, "Situations changées par la règle d'avant : " + string.Join(" ; ", ecarts));
    }

    [Theory(DisplayName = "R57 au plus k [1], R58 joueur surpris [1] : avec chasse.k_interception = 10, le filtre éteint et controle.rayon_surpris = 1,0, les quatre matchs de référence retrouvent l'empreinte du commit des compteurs")]
    [InlineData(1L)]
    [InlineData(42L)]
    [InlineData(43L)]
    [InlineData(2026L)]
    public void NonRegression_Matchs(long graine)
    {
        string racine = RegleDAvant();
        string attendue = ReferencesAvant().Chercher("graines")!.Chercher(graine.ToString(System.Globalization.CultureInfo.InvariantCulture))!.EnTexte();
        var moteur = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus) { SansTacleNiDribble = true, SansAccesAuPointDeCadrage = true, SansJeuDeTete = true, SansTirDeRepli = true, SansFiltreAvantLeReceveur = true, LigneDePasseALAncienne = true, ControleALAncienne = Depot.ControleDAvant, ReceveurViseALAncienne = true, SansProtectionDeLAxe = true, SansAnticipation = true, LectureDuPasseurJusquaD = true };
        EntreeDuMatch entree = PreparationDuMatch.Preparer(racine, "agents", "base").Entree(graine, false);
        Assert.Equal(attendue, ((Fin)JournalDuMatch.Jouer(moteur, entree).Last().Ligne).Empreinte);
    }
}
