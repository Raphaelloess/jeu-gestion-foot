using System.Globalization;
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
/// Tâches 2.3a (duel au sol : R81, R83, R84) et 2.3b (faute et coup franc : R82, ligne « faute » de R65), sur des gestes
/// TACLER et DRIBBLER forcés par une situation ou par une Décision d'essai. Les nombres attendus sont ceux de la
/// spécification (specs/moteur-de-match/01-etapes-1-2.md, « Étape 2 : situations forcées », blocs s31-force, s33-force,
/// s34-force ; « Valeurs calculées par le programme »). Positions du journal : centimètres, origine au centre ; pour
/// l'équipe A, x = u − 52,5.
/// </summary>
public class TestsDesDuelsAuSol
{
    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    // Tâche 2.3c : le défenseur tacle et le porteur dribble seuls ; « sansTacle » éteint la tâche 2.3c (MoteurAgents.SansTacleNiDribble),
    // pour retrouver le moteur des tâches 2.3a et 2.3b, où seuls les gestes forcés font des duels.
    // R115 (2026-12-15) : SansTacleNiDribble ne l'éteint pas ; « sansAcces » l'éteint (MoteurAgents.SansAccesAuPointDeCadrage), pour les empreintes d'avant.
    // Tâche 2.4 : « sansTete » éteint le jeu de tête (MoteurAgents.SansJeuDeTete, ses quatre interrupteurs), pour les empreintes d'avant.
    private static MoteurAgents Moteur(IDecision? decision = null, bool sansDuels = false, bool sansTacle = false, bool sansAcces = false, bool sansTete = false) =>
        new(Moteurs.ReglagesTactiquesNonLus, decision) { SansDuelsAuSol = sansDuels, SansTacleNiDribble = sansTacle, SansAccesAuPointDeCadrage = sansAcces, SansJeuDeTete = sansTete, SansTirDeRepli = sansTete };

    private static List<LigneDuJournal> Jouer(string racine, string situation, long graine = 1, IDecision? decision = null, bool sansDuels = false, bool sansTacle = false)
    {
        var donnees = new DonneesDuJeu(racine);
        EntreeDuMatch entree = CommandeSituation.Entree(donnees, Moteur(), donnees.LireSituation(situation), graine);
        return JournalDuMatch.Jouer(Moteur(decision, sansDuels, sansTacle), entree).Select(l => l.Ligne).ToList();
    }

    private static string Empreinte(List<LigneDuJournal> lignes) => ((Fin)lignes.Last()).Empreinte;

    private static Evenement[] Evenements(List<LigneDuJournal> lignes) => lignes.OfType<Evenement>().ToArray();

    private static Evenement[] DuPas(List<LigneDuJournal> lignes, long pas) => Evenements(lignes).Where(e => e.Pas == pas && e.Genre != "phase").ToArray();

    private static Evenement[] Anomalies(List<LigneDuJournal> lignes) => Evenements(lignes).Where(e => e.Genre == PhysiqueDuPas.GenreAnomalie).ToArray();

    private static JoueurDeTrame Joueur(Trame t, string equipe, int numero) => (equipe == "A" ? t.JoueursA : t.JoueursB).Single(j => j.Numero == numero);

    private static string Motif(Trame t, string equipe, int numero) => Joueur(t, equipe, numero).ChampsAjoutes[0].Valeur.EnJson();

    private static PointCm Cm(double u, double v) => new((long)Math.Round((u - 52.5) * 100.0), (long)Math.Round(-v * 100.0));

    private static string Texte(Evenement e, string champ) => e.ChampPropre(champ)!.EnJson();

    /// <summary>Remplace la valeur d'un réglage du moteur à agents (donnees/reglages/agents.json) dans une copie des données.</summary>
    private static void EcrireReglageAgents(string racine, string nom, string remplacement)
    {
        string chemin = Path.Combine(racine, "donnees", "reglages", "agents.json");
        string texte = File.ReadAllText(chemin);
        var motif = new System.Text.RegularExpressions.Regex("(\"" + System.Text.RegularExpressions.Regex.Escape(nom) + "\":\\s*\\{\\s*\"valeur\":\\s*)[^,\\s]+,");
        if (!motif.IsMatch(texte)) throw new InvalidOperationException($"Réglage « {nom} » introuvable dans agents.json : le test est à revoir.");
        File.WriteAllText(chemin, motif.Replace(texte, m => m.Groups[1].Value + remplacement + ",", 1));
    }

    // ------------------------------------------------------------------ situations écrites par les tests

    private static string J(string equipe, int numero, string statut, string position, string geste = "null", string attributs = "{}", string poste = "null", string vitesse = "[0, 0]") =>
        $"{{ \"equipe\": \"{equipe}\", \"numero\": {numero}, \"statut\": \"{statut}\", \"position\": {position}, \"poste\": {poste}, \"vitesse\": {vitesse}, \"cible\": null, \"allure\": null, \"geste\": {geste}, \"attributs\": {attributs} }}";

    private static string Tacler(int adversaire, int cran, string tirages, int? auPas = null) =>
        $"{{ \"nom\": \"TACLER\", \"parametres\": {{ \"adversaire\": {adversaire}, \"agressivite\": {cran} }}, \"erreur\": {(tirages == "null" ? "\"tiree\"" : "\"imposee\"")}, \"tirages\": {tirages}{(auPas is int p ? $", \"au_pas\": {p}" : "")} }}";

    private static string Dribbler(int adversaire, string tirages) =>
        $"{{ \"nom\": \"DRIBBLER\", \"parametres\": {{ \"adversaire\": {adversaire} }}, \"erreur\": {(tirages == "null" ? "\"tiree\"" : "\"imposee\"")}, \"tirages\": {tirages} }}";

    /// <summary>Écrit une situation « essai » dans une copie des données et rend la racine de la copie. A7 porte le ballon.</summary>
    private static string Essai(int duree, params string[] joueurs) => EssaiDeplace(duree, "", joueurs);

    /// <summary>Comme <see cref="Essai"/>, avec des déplacements écrits par la situation (liste JSON, sans crochets).</summary>
    private static string EssaiDeplace(int duree, string deplacements, params string[] joueurs)
    {
        string racine = Depot.CopieDesDonnees();
        File.WriteAllText(Path.Combine(racine, "donnees", "situations", "essai.json"),
            "{ \"version_format\": 1, \"format\": \"situation-de-test\", \"nom\": \"essai\", \"moteur\": \"agents\", \"description\": \"Situation écrite par un test des tâches 2.3a et 2.3b.\", " +
            "\"equipes\": { \"A\": { \"equipe\": \"equipe-a\", \"tactique\": \"base-442\" }, \"B\": { \"equipe\": \"equipe-b\", \"tactique\": \"base-442\" } }, " +
            $"\"terrain\": {{ \"longueur\": 105, \"largeur\": 68 }}, \"duree\": {duree}, \"possession\": \"A\", " +
            "\"ballon\": { \"etat\": \"tenu\", \"porteur\": { \"equipe\": \"A\", \"numero\": 7 }, \"position\": null, \"hauteur\": 0, \"vitesse\": [0, 0, 0], \"remise\": null }, " +
            $"\"joueurs\": [ {string.Join(", ", joueurs)} ], \"deplacements\": [ {deplacements} ], \"affichage\": {{ \"pastille\": null, \"hauteur_du_ballon\": false }} }}");
        return racine;
    }

    /// <summary>Une Décision d'essai : le test dit ce que chaque joueur tente à chaque pas.</summary>
    private sealed class DecisionDEssai : IDecision
    {
        private readonly Func<PhotoDeLInstant, JoueurVu, Intention> _intention;
        public DecisionDEssai(Func<PhotoDeLInstant, JoueurVu, Intention> intention) { _intention = intention; }
        public Intention Decider(PhotoDeLInstant photo, JoueurVu joueur, Hasard flux) => _intention(photo, joueur);
    }

    private static Intention Rester(JoueurVu j, Geste? geste = null) => new(new Deplacement(j.X, j.Y, 0.0, "placement"), geste);

    private static Geste GesteTacler(int adversaire, int cran = 3, params double[] tirages) =>
        new("TACLER", Valeur.Objet(new[] { new Champ("adversaire", Valeur.De(adversaire)), new Champ("agressivite", Valeur.De(cran)) }),
            tirages.Length > 0 ? PhysiqueDuPas.ErreurImposee : Geste.ErreurTiree, tirages.Length > 0 ? tirages : null);

    private static Geste GesteDribbler(int adversaire, params double[] tirages) =>
        new("DRIBBLER", Valeur.Objet(new[] { new Champ("adversaire", Valeur.De(adversaire)) }),
            tirages.Length > 0 ? PhysiqueDuPas.ErreurImposee : Geste.ErreurTiree, tirages.Length > 0 ? tirages : null);

    // ------------------------------------------------------------------ R83 : la formule commune, dans l'état

    private static ChanceDuDuelAuSol Formule()
    {
        var donnees = new DonneesDuJeu(Depot.Racine);
        EntreeDuMatch entree = CommandeSituation.Entree(donnees, Moteur(), donnees.LireSituation("s31-force"), 1);
        return new ChanceDuDuelAuSol(new LecteurDeReglages(entree.ReglagesMoteur));
    }

    private static JoueurVu Vu(string equipe, int numero, double u, double v, double vu = 0.0, double vv = 0.0, int tacle = 50, int dribble = 50) =>
        new(equipe, numero, numero, false, Valeur.Objet(new[] { new Champ("tacle", Valeur.De(tacle)), new Champ("dribble", Valeur.De(dribble)) }), Valeur.ObjetVide,
            u - 52.5, -v, vu, -vv);

    private static PhotoDeLInstant Photo(params JoueurVu[] joueurs) =>
        new(0, 105.0, 68.0, joueurs, new BallonVu(BallonSurLeTerrain.Tenu, "A", 7, 0, 0, 0, 0, 0, 0), "A");

    [Fact(DisplayName = "R83 : la chance du défenseur, un seul exemplaire dans Match.Agents.Etat (ChanceDuDuelAuSol) : s31-force 0,53 de face ; s33-force 0,35 ; s34-force de dos (a = −1) ; bornerP plafonne à 0,95 et plancher à 0,05 ; e borné à ±1")]
    public void R83_ChanceDuDefenseur()
    {
        ChanceDuDuelAuSol f = Formule();
        // s31-force : A7 (55 ; 0) à l'arrêt, dribble 50 ; B4 (56 ; 0), tacle 30. 0,50 + 0,6 × (0,30 − 0,50) + 0,15 = 0,53.
        EstimationDuDuel s31 = f.Estimer(Photo(), Vu("A", 7, 55, 0), Vu("B", 4, 56, 0, tacle: 30));
        Assert.Equal((0.53, EstimationDuDuel.DeFace, 0.0), (Math.Round(s31.ChanceDuDefenseur, 12), s31.Angle, s31.EcartDeVitesse));
        // s33-force : A7 dribble 80, B4 (56,5 ; 0) tacle 30 : 0,35.
        Assert.Equal(0.35, f.Estimer(Photo(), Vu("A", 7, 55, 0, dribble: 80), Vu("B", 4, 56.5, 0, tacle: 30)).ChanceDuDefenseur, 12);
        // s34-force : B6 en (54 ; 0), derrière le porteur à l'arrêt (direction de jeu : le but adverse) : de dos, 0,50 − 0,15 = 0,35.
        EstimationDuDuel s34 = f.Estimer(Photo(), Vu("A", 7, 55, 0), Vu("B", 6, 54, 0));
        Assert.Equal((0.35, EstimationDuDuel.DeDos), (Math.Round(s34.ChanceDuDefenseur, 12), s34.Angle));
        // Bornes : tacle 100 contre dribble 0, de face, défenseur 8 m/s plus vite : 0,5 + 0,6 + 0,15 + 0,10 = 1,35, plafonné à 0,95 ; e = +1.
        EstimationDuDuel haut = f.Estimer(Photo(), Vu("A", 7, 55, 0, dribble: 0), Vu("B", 4, 56, 0, vu: -8.0, tacle: 100));
        Assert.Equal((0.95, 1.0), (haut.ChanceDuDefenseur, haut.EcartDeVitesse));
        // L'inverse, de dos, porteur 8 m/s plus vite : 0,5 − 0,6 − 0,15 − 0,10 = −0,35, relevé à 0,05 ; e = −1.
        EstimationDuDuel bas = f.Estimer(Photo(), Vu("A", 7, 55, 0, vu: 8.0, tacle: 50, dribble: 100), Vu("B", 4, 54, 0, tacle: 0));
        Assert.Equal((0.05, -1.0, EstimationDuDuel.DeDos), (bas.ChanceDuDefenseur, bas.EcartDeVitesse, bas.Angle));
        // e : (2 − 0) / 4 = 0,5 → 0,53 + 0,05.
        Assert.Equal(0.58, f.Estimer(Photo(), Vu("A", 7, 55, 0), Vu("B", 4, 56, 0, vu: -2.0, tacle: 30)).ChanceDuDefenseur, 12);
    }

    [Fact(DisplayName = "R83, l'angle a : de face jusqu'à 60 degrés, de côté jusqu'à 120, de dos au-delà ; direction de jeu = la vitesse du porteur au-dessus de 0,5 m/s, sinon le centre du but adverse (pas l'axe u) ; positions confondues : de côté")]
    public void R83_Angle()
    {
        ChanceDuDuelAuSol f = Formule();
        int A(double du, double dv, double vu = 0.0, double vv = 0.0, double u = 55, double v = 0) =>
            f.Estimer(Photo(), Vu("A", 7, u, v, vu, vv), Vu("B", 4, u + du, v + dv)).Angle;
        double Dir(double degres, out double dv) { dv = Math.Sin(degres * Math.PI / 180.0); return Math.Cos(degres * Math.PI / 180.0); }
        foreach ((double degres, int attendu) in new[] { (0.0, 1), (59.0, 1), (61.0, 0), (90.0, 0), (119.0, 0), (121.0, -1), (180.0, -1) })
        {
            double du = Dir(degres, out double dv);
            Assert.True(attendu == A(du, dv), $"{degres} degrés : attendu {attendu}");
            Assert.True(attendu == A(du, -dv), $"−{degres} degrés : attendu {attendu}");
        }
        // Porteur lancé à 3 m/s vers sa gauche (v négatif) : le défenseur devant lui dans ce sens est de face ; celui de l'axe u, de côté.
        Assert.Equal(1, A(0, -1, vv: -3.0));
        Assert.Equal(0, A(1, 0, vv: -3.0));
        // À 0,5 m/s exactement, la vitesse ne « dépasse » pas : c'est la direction du but adverse.
        Assert.Equal(1, A(1, 0, vv: -0.5));
        // Le centre du but adverse, pas l'axe u : porteur en (95 ; 30), défenseur 1 m vers le centre du but (direction (10 ; −30)).
        double l = Math.Sqrt(10 * 10 + 30 * 30);
        Assert.Equal(1, A(10 / l, -30 / l, u: 95, v: 30));
        Assert.Equal(0, A(1, 0, u: 95, v: 30 + 40));
        Assert.Equal(0, A(0, 0));
    }

    // ------------------------------------------------------------------ les six situations forcées

    [Fact(DisplayName = "s31-force (R81, R83, R84) : au pas 1, une seule ligne « duel » (sol, tacle, defenseur_elimine, joueur 7 équipe A, perdant 4, porteur 7, défenseur 4, lieu (55 ; 0)) ; A7 garde le ballon ; B4 immobile des pas 1 à 10, motif elimine ; il redécide au pas 11 ; aucune faute, aucune anomalie")]
    public void S31Force()
    {
        List<LigneDuJournal> lignes = Jouer(Depot.Racine, "s31-force");
        Evenement[] duels = Evenements(lignes).Where(e => e.Genre == "duel").ToArray();
        Evenement d = Assert.Single(duels);
        Assert.Equal((1L, "A", 7, "defenseur_elimine", Cm(55, 0)), (d.Pas, d.Equipe, d.Joueur!.Value, d.Issue, d.Position!.Value));
        Assert.Equal(("\"sol\"", "4", "7", "4", "\"tacle\""), (Texte(d, "sorte"), Texte(d, "perdant"), Texte(d, "porteur"), Texte(d, "defenseur"), Texte(d, "declencheur")));
        Assert.Empty(Anomalies(lignes));
        Assert.DoesNotContain(Evenements(lignes), e => e.Genre is "faute" or "possession");
        Trame[] t = lignes.OfType<Trame>().ToArray();
        for (int pas = 1; pas <= 10; pas++)
        {
            Assert.Equal("\"elimine\"", Motif(t[pas], "B", 4));
            Assert.Equal(Cm(56, 0), Joueur(t[pas], "B", 4).Position);
        }
        Assert.NotEqual("\"elimine\"", Motif(t[11], "B", 4));
        // Toutes les trames sauf la dernière, où la fin de la situation rend le ballon mort.
        Assert.All(t[..^1], x => Assert.Equal("{\"equipe\":\"A\",\"numero\":7}", x.Ballon.ChampsAjoutes[1].Valeur.EnJson()));
        // Spécification : il cadre et se pose en (57 ; 0) au pas 17, « Motif : cadrage ».
        Assert.Equal((Cm(57, 0), "\"cadrage\""), (Joueur(t[17], "B", 4).Position, Motif(t[17], "B", 4)));
    }

    [Fact(DisplayName = "s31-force-gagne (R83, R84) : tirages (0,99 ; 0,20) : au pas 1, « duel » (ballon_gagne, joueur 4 équipe B, perdant 7) puis « possession » (issue tacle, perdue par 7) ; B4 tient le ballon")]
    public void S31ForceGagne()
    {
        List<LigneDuJournal> lignes = Jouer(Depot.Racine, "s31-force-gagne");
        Evenement[] pas1 = DuPas(lignes, 1);
        Assert.Equal(new[] { "duel", "possession" }, pas1.Select(e => e.Genre));
        Assert.Equal(("B", 4, "ballon_gagne", "7"), (pas1[0].Equipe, pas1[0].Joueur!.Value, pas1[0].Issue, Texte(pas1[0], "perdant")));
        Assert.Equal(("B", 4, "tacle", "7"), (pas1[1].Equipe, pas1[1].Joueur!.Value, pas1[1].Issue, Texte(pas1[1], "perdue_par")));
        Assert.Equal("{\"equipe\":\"B\",\"numero\":4}", lignes.OfType<Trame>().ElementAt(1).Ballon.ChampsAjoutes[1].Valeur.EnJson());
        Assert.Empty(Anomalies(lignes));
    }

    [Fact(DisplayName = "s33-force (R81, R83, R84) : au pas 1, « duel » (déclencheur dribble, defenseur_elimine, joueur 7), aucune ligne « faute » ; A7 part en conduite vers D = (60,5 ; 0) (motif conduite) et ne redécide pas avant le pas 6 (retouche (d)) : dans la trame du pas 5 il est en (55,72 ; 0), comme le calcule la spécification ; B4, figé, porte le motif elimine ; la ligne « conduite » (départ (55 ; 0), arrivée (55,72 ; 0), pas_fin 5) est datée du pas 1 ; au pas 5, « ballon_mort » (fin_de_periode)")]
    public void S33Force()
    {
        List<LigneDuJournal> lignes = Jouer(Depot.Racine, "s33-force");
        // La ligne « conduite » est datée de son premier pas (R61) : au pas 1, juste après le duel.
        Evenement[] pas1 = DuPas(lignes, 1);
        Assert.Equal(new[] { "duel", "conduite" }, pas1.Select(e => e.Genre));
        Evenement d = pas1[0];
        Assert.Equal(("duel", "A", 7, "defenseur_elimine", "\"dribble\""), (d.Genre, d.Equipe, d.Joueur!.Value, d.Issue, Texte(d, "declencheur")));
        Assert.DoesNotContain(Evenements(lignes), e => e.Genre == "faute");
        Trame[] t = lignes.OfType<Trame>().ToArray();
        Assert.Equal(("\"conduite\"", "\"elimine\""), (Motif(t[1], "A", 7), Motif(t[1], "B", 4)));
        // Au pas 1 il part tout droit vers D (y inchangé), plus vite qu'un porteur qui temporise.
        Assert.True(Joueur(t[1], "A", 7).Position.X > Cm(55, 0).X && Joueur(t[1], "A", 7).Position.Y == 0);
        Evenement conduite = pas1[1];
        Assert.Equal((Cm(55, 0), "5"), (conduite.Position!.Value, Texte(conduite, "pas_fin")));
        // Retouche (d) : le geste forcé du pas 1 compte comme sa décision ; aucune décision aux pas 2 à 5, la conduite vers
        // D n'est pas remplacée : A7 reste sur la droite y = 0 et arrive en (55,72 ; 0) (bloc « Valeurs calculées par le programme »).
        for (int pas = 2; pas <= 5; pas++)
        {
            Assert.Equal("null", Joueur(t[pas], "A", 7).ChampsAjoutes[1].Valeur.EnJson());
            Assert.Equal(("\"conduite\"", 0L), (Motif(t[pas], "A", 7), Joueur(t[pas], "A", 7).Position.Y));
        }
        Assert.Equal(Cm(55.72, 0), Joueur(t[5], "A", 7).Position);
        Assert.Equal("[3.22,0.00]", Texte(conduite, "arrivee").Replace(" ", ""));
        Assert.Equal(new[] { "ballon_mort", "fin_de_periode" }, DuPas(lignes, 5).Select(e => e.Genre));
        Assert.Equal("fin_de_periode", DuPas(lignes, 5)[0].Issue);
        Assert.Empty(Anomalies(lignes));
    }

    // ------------------------------------------------------------------ retouche (d) : le geste forcé est daté

    [Fact(DisplayName = "Retouche (d), R31 et R84 : le geste forcé d'un porteur compte comme sa décision de ce pas. s33-force jouée 12 pas : A7 ne décide rien aux pas 2 à 5, décide au pas 6 = 1 + decision.periode, puis au pas 11 ; sans la retouche, il décidait aux pas 2 et 7 (controle.delai puis calendrier)")]
    public void RetoucheD_LeGesteForceEstDate()
    {
        string racine = Depot.CopieDesDonnees();
        Depot.Remplacer(racine, "donnees/situations/s33-force.json", "\"duree\": 5,", "\"duree\": 12,");
        Trame[] t = Jouer(racine, "s33-force").OfType<Trame>().ToArray();
        string Geste(int pas) => Joueur(t[pas], "A", 7).ChampsAjoutes[1].Valeur.EnJson();
        Assert.Equal("\"DRIBBLER\"", Geste(1));
        var decide = Enumerable.Range(2, 10).Where(p => Geste(p) != "null").ToArray();
        Assert.True(decide.SequenceEqual(new[] { 6, 11 }), "A7 a un geste aux pas : " + string.Join(", ", decide));
    }

    [Fact(DisplayName = "Retouche (d), la photo : le pas du geste imposé au porteur ne se voit que tant qu'il tient le ballon sans l'avoir perdu depuis ; jamais si un autre le tient, ni s'il l'a repris après, ni dans un état qui n'en a pas")]
    public void RetoucheD_LaPhoto()
    {
        var donnees = new DonneesDuJeu(Depot.Racine);
        EtatDuMatch etat = MiseEnPlace.DepuisLeDepart(CommandeSituation.Entree(donnees, Moteur(), donnees.LireSituation("s33-force"), 1));
        JoueurSurLeTerrain a7 = etat.Joueurs.Single(j => j.Equipe == "A"), b4 = etat.Joueurs.Single(j => j.Equipe == "B");
        Assert.Null(etat.Photographier().PasDuGesteImpose);
        etat.GesteImpose = new GesteImposeAuPorteur(a7, 1);
        Assert.Equal(1L, etat.Photographier().PasDuGesteImpose);
        // Il l'a repris au pas 3 : son geste du pas 1 ne compte plus.
        etat.Obtention = new ObtentionDuBallon(a7, 3, a7.X, a7.Y);
        Assert.Null(etat.Photographier().PasDuGesteImpose);
        // Un autre le tient.
        etat.Obtention = new ObtentionDuBallon(b4, 2, b4.X, b4.Y);
        etat.Ballon.Porteur = b4;
        Assert.Null(etat.Photographier().PasDuGesteImpose);
        // Le ballon n'est plus tenu.
        etat.Ballon.Porteur = a7;
        etat.Obtention = new ObtentionDuBallon(a7, 0, a7.X, a7.Y);
        Assert.Equal(1L, etat.Photographier().PasDuGesteImpose);
        etat.Ballon.Etat = BallonSurLeTerrain.Libre;
        Assert.Null(etat.Photographier().PasDuGesteImpose);
    }

    // ------------------------------------------------------------------ retouche (f) : T13, le joueur déplacé redevient ordinaire

    [Fact(DisplayName = "T13 (précision sous R84), porteur : A7, déplacé par la situation à 4 m/s, subit une faute de B6 au pas 1 (tirages 0,20 ; 0,50). Dès ce pas il est un joueur ordinaire : il n'est plus posé par le fichier, freine (lancé à 4 m/s), revient au lieu de la faute, et tire lui-même le coup franc au pas 51 ; sans T13, il serait resté porté par le fichier")]
    public void T13_LePorteurDeplaceRedevientOrdinaire()
    {
        string racine = EssaiDeplace(60, "{ \"qui\": { \"equipe\": \"A\", \"numero\": 7 }, \"du_pas\": 0, \"au_pas\": 60, \"depart\": [55, 0], \"arrivee\": [79, 0] }",
            J("A", 7, "deplace", "[55, 0]"), J("A", 8, "libre", "null", poste: "[45, 10]"),
            J("B", 6, "force_puis_fige", "[54, 0]", Tacler(7, 5, "[0.2, 0.5]")));
        List<LigneDuJournal> lignes = Jouer(racine, "essai");
        Assert.Equal(new[] { "duel", "faute", "ballon_mort" }, DuPas(lignes, 1).Select(e => e.Genre));
        // Au pas 1, le fichier le pose en (55,4 ; 0), lancé à 4 m/s : c'est le lieu de la faute.
        PointCm lieu = DuPas(lignes, 1)[1].Position!.Value;
        Assert.Equal(Cm(55.4, 0), lieu);
        Trame[] t = lignes.OfType<Trame>().ToArray();
        long[] x = Enumerable.Range(0, 40).Select(p => Joueur(t[p], "A", 7).Position.X).ToArray();
        // Il continue sur son élan en freinant (plus porté par le fichier, qui le mettrait 40 cm plus loin à chaque pas)...
        Assert.True(x[1] > lieu.X && x[2] > x[1] && x[2] - x[1] < x[1] - lieu.X, string.Join(" ", x));
        Assert.True(Joueur(t[2], "A", 7).Position != Cm(55.8, 0));
        Assert.NotEqual("\"impose\"", Motif(t[3], "A", 7));
        // ... puis revient au lieu de la faute, et tire le coup franc.
        Assert.Contains(lieu, Enumerable.Range(5, 45).Select(p => Joueur(t[p], "A", 7).Position));
        Evenement remise = Evenements(lignes).Single(e => e.Genre == "remise_en_jeu");
        Assert.Equal((51L, "A", 7, "\"coup_franc\"", lieu), (remise.Pas, remise.Equipe, remise.Joueur!.Value, Texte(remise, "sorte"), remise.Position!.Value));
        Assert.Equal(("A", 7, "\"coup_franc\""), Evenements(lignes).Where(e => e.Genre == "passe").Select(e => (e.Equipe!, e.Joueur!.Value, Texte(e, "remise"))).First());
        Assert.Empty(Anomalies(lignes));
    }

    [Theory(DisplayName = "T13 (précision sous R84), défenseur : B4, déplacé par la situation, est dribblé par A7 au pas 1 ; quelle que soit l'issue il n'est plus porté par le fichier. ballon_gagne (0,20) : il tient le ballon et décide (TEMPORISER au pas 2, R31) ; defenseur_elimine (0,50) : motif elimine aux pas 1 à 10, il freine et s'arrête, puis redécide au pas 11, et peut alors être désigné (R75)")]
    [InlineData(0.20, "ballon_gagne")]
    [InlineData(0.50, "defenseur_elimine")]
    public void T13_LeDefenseurDeplaceRedevientOrdinaire(double tirage, string issue)
    {
        // B4 recule de (56,5 ; 0) vers (57,9 ; 0) à 1 m/s, du pas 0 au pas 14.
        string racine = EssaiDeplace(14, "{ \"qui\": { \"equipe\": \"B\", \"numero\": 4 }, \"du_pas\": 0, \"au_pas\": 14, \"depart\": [56.5, 0], \"arrivee\": [57.9, 0] }",
            J("A", 7, "force", "[55, 0]", Dribbler(4, $"[{tirage.ToString(Invariant)}]"), attributs: "{ \"dribble\": 80 }"),
            J("B", 4, "deplace", "[56.5, 0]", attributs: "{ \"tacle\": 30 }"));
        List<LigneDuJournal> lignes = Jouer(racine, "essai");
        Evenement d = Evenements(lignes).First(e => e.Genre == "duel");
        Assert.Equal((1L, issue), (d.Pas, d.Issue));
        Trame[] t = lignes.OfType<Trame>().ToArray();
        // Porté par le fichier, il serait en u = 56,5 + 0,1 × p à chaque pas : il ne l'est plus après le pas 1.
        Assert.All(Enumerable.Range(3, 8), p => Assert.NotEqual(Cm(56.5 + 0.1 * p, 0), Joueur(t[p], "B", 4).Position));
        if (issue == "ballon_gagne")
        {
            Assert.Equal("{\"equipe\":\"B\",\"numero\":4}", t[2].Ballon.ChampsAjoutes[1].Valeur.EnJson());
            Assert.Equal("\"TEMPORISER\"", Joueur(t[2], "B", 4).ChampsAjoutes[1].Valeur.EnJson());
        }
        else
        {
            Assert.All(Enumerable.Range(1, 10), p => Assert.Equal("\"elimine\"", Motif(t[p], "B", 4)));
            Assert.Equal(Joueur(t[9], "B", 4).Position, Joueur(t[10], "B", 4).Position);
            // Redevenu ordinaire pour la Décision aussi (DecisionDesJoueurs.RedevientOrdinaire) : il peut être désigné face au
            // porteur (R75) ; resté « sans décision », il n'aurait eu que « placement ».
            Assert.True(Motif(t[11], "B", 4) is "\"cadrage\"" or "\"coupe_ligne\"" or "\"pressing\"", Motif(t[11], "B", 4));
        }
        Assert.Empty(Anomalies(lignes));
    }

    [Fact(DisplayName = "T13 : sans duel, un joueur déplacé par la situation le reste jusqu'au bout (S29) : le fichier le pose à chaque pas, motif impose")]
    public void T13_SansDuelIlResteDeplace()
    {
        Trame[] t = Jouer(Depot.Racine, "s29").OfType<Trame>().ToArray();
        Assert.All(Enumerable.Range(1, 60), p => Assert.Equal(("\"impose\"", Cm(60 + 0.2 * p, 0)), (Motif(t[p], "A", 7), Joueur(t[p], "A", 7).Position)));
    }

    // ------------------------------------------------------------------ le motif « elimine » est réservé à la Physique

    [Fact(DisplayName = "Motif « elimine » (R84, retouche du CTO) : seule la Physique élimine un joueur. Écrit par une Décision, ce motif est refusé et compté (anomalie_technique, action « deplacement », la raison dite) ; la trame garde ce qu'il a tenté, mais il n'est pas éliminé : son tacle du pas suivant fait un duel")]
    public void MotifElimine_ReserveALaPhysique()
    {
        List<LigneDuJournal> lignes = Jouer(Scene(1.0), "essai", 1, new DecisionDEssai((photo, j) =>
            (j.Equipe, j.Numero, photo.Pas) switch
            {
                ("B", 4, 0) => new Intention(new Deplacement(j.X, j.Y, 0.0, ListeDActions.MotifElimine), null),
                ("B", 4, 1) => Rester(j, GesteTacler(7, 3, 0.99, 0.99)),
                _ => Rester(j),
            }));
        Evenement a = Assert.Single(Anomalies(lignes));
        Assert.Equal((1L, "B", 4, "deplacement"), (a.Pas, a.Equipe, a.Joueur!.Value, a.ChampPropre("action")!.EnTexte()));
        Assert.Contains("réservé à la Physique", a.ChampPropre("raison")!.EnTexte());
        // La trame dit ce que le joueur a tenté, même refusé (convention de la Physique) : l'anomalie du même pas dit que
        // ce motif n'a eu aucun effet.
        Assert.Equal("\"elimine\"", Motif(lignes.OfType<Trame>().ElementAt(1), "B", 4));
        // Il n'est pas éliminé : son tacle du pas 2 fait un duel.
        Assert.Equal(2L, Evenements(lignes).Single(e => e.Genre == "duel").Pas);
    }

    [Fact(DisplayName = "s33-force-perdu (R83, R84) : tirage (0,20) : « duel » (ballon_gagne, joueur 4 équipe B), « possession » (tacle) ; le ballon saute dans les pieds de B4, figé, qui le garde ; aucun tirage de faute")]
    public void S33ForcePerdu()
    {
        List<LigneDuJournal> lignes = Jouer(Depot.Racine, "s33-force-perdu");
        Evenement[] pas1 = DuPas(lignes, 1);
        Assert.Equal(new[] { "duel", "possession" }, pas1.Select(e => e.Genre));
        Assert.Equal(("B", 4, "ballon_gagne", "\"dribble\""), (pas1[0].Equipe, pas1[0].Joueur!.Value, pas1[0].Issue, Texte(pas1[0], "declencheur")));
        Assert.All(lignes.OfType<Trame>().ToArray()[1..^1], t =>
        {
            Assert.Equal("{\"equipe\":\"B\",\"numero\":4}", t.Ballon.ChampsAjoutes[1].Valeur.EnJson());
            Assert.Equal(Cm(56.5, 0), t.Ballon.Position);
        });
    }

    [Fact(DisplayName = "s34-force (R82, R65, R91, R93, R67) : au pas 1, « duel » (faute, joueur 7, perdant 6), « faute » (joueur 6 équipe B, victime 7, lieu (55 ; 0)), « ballon_mort » (faute, equipe_remise A), sans ligne « possession » ; au pas 51, « remise_en_jeu » coup_franc en (55 ; 0) par A7, puis une passe de A7 qui porte « remise » : coup_franc ; B6 figé ne bouge pas")]
    public void S34Force()
    {
        List<LigneDuJournal> lignes = Jouer(Depot.Racine, "s34-force");
        Evenement[] pas1 = DuPas(lignes, 1);
        Assert.Equal(new[] { "duel", "faute", "ballon_mort" }, pas1.Select(e => e.Genre));
        Assert.Equal(("A", 7, "faute", "6", "\"tacle\""), (pas1[0].Equipe, pas1[0].Joueur!.Value, pas1[0].Issue, Texte(pas1[0], "perdant"), Texte(pas1[0], "declencheur")));
        Assert.Equal(("B", 6, "coup_franc", "7", Cm(55, 0)), (pas1[1].Equipe, pas1[1].Joueur!.Value, pas1[1].Issue, Texte(pas1[1], "victime"), pas1[1].Position!.Value));
        Assert.Equal(("faute", "\"A\"", Cm(55, 0)), (pas1[2].Issue, Texte(pas1[2], "equipe_remise"), pas1[2].Position!.Value));
        Evenement remise = Evenements(lignes).Single(e => e.Genre == "remise_en_jeu");
        Assert.Equal((51L, "A", 7, "\"coup_franc\"", Cm(55, 0)), (remise.Pas, remise.Equipe, remise.Joueur!.Value, Texte(remise, "sorte"), remise.Position!.Value));
        Evenement passe = Evenements(lignes).First(e => e.Genre == "passe");
        Assert.Equal(("A", 7, "\"coup_franc\""), (passe.Equipe, passe.Joueur!.Value, Texte(passe, "remise")));
        Assert.All(lignes.OfType<Trame>(), t => Assert.Equal(Cm(54, 0), Joueur(t, "B", 6).Position));
        Assert.Empty(Anomalies(lignes));
    }

    [Fact(DisplayName = "s34-force-surface (R65, ligne faute) : la faute est en (96 ; 0), dans la surface de B ; A7 porte le ballon jusqu'en (88,5 ; 0), posé au pas 26 ; au pas 51, « remise_en_jeu » coup_franc en (88,5 ; 0), « position » [36.00, 0.00] ; pas de penalty")]
    public void S34ForceSurface()
    {
        List<LigneDuJournal> lignes = Jouer(Depot.Racine, "s34-force-surface");
        Assert.Equal(new[] { "duel", "faute", "ballon_mort" }, DuPas(lignes, 1).Select(e => e.Genre));
        Assert.Equal(Cm(96, 0), DuPas(lignes, 1)[1].Position!.Value);
        Evenement remise = Evenements(lignes).Single(e => e.Genre == "remise_en_jeu");
        Assert.Equal((51L, 7, new PointCm(3600, 0)), (remise.Pas, remise.Joueur!.Value, remise.Position!.Value));
        Trame[] t = lignes.OfType<Trame>().ToArray();
        int pose = Enumerable.Range(1, 50).First(p => Joueur(t[p], "A", 7).Position == new PointCm(3600, 0));
        Assert.Equal(26, pose);
    }

    // ------------------------------------------------------------------ R81 : « à portée », un seul duel

    /// <summary>A7 porteur en (55 ; 0) à l'arrêt ; B4 en (55 + d ; 0) ; B5 en (50 ; 5) ; le gardien de B en (100 ; 0). Tous décident (Décision d'essai).</summary>
    private static string Scene(double distanceB4) => Essai(3,
        J("A", 7, "libre", "[55, 0]"), J("A", 1, "libre", "[10, 0]"),
        J("B", 4, "libre", $"[{(55 + distanceB4).ToString(Invariant)}, 0]"), J("B", 5, "libre", "[50, 5]"), J("B", 1, "libre", "[100, 0]"));

    private static List<LigneDuJournal> JouerScene(double distanceB4, Func<JoueurVu, Geste?> geste) =>
        Jouer(Scene(distanceB4), "essai", 1, new DecisionDEssai((photo, j) => Rester(j, photo.Pas == 0 ? geste(j) : null)));

    public static IEnumerable<object[]> GestesRefuses() => new[]
    {
        new object[] { "tacle à 1,51 m (borne : tacle.distance 1,5 m comprise)", 1.51, "B4:TACLER:7", "plus loin que « tacle.distance » (1.50 m) (R81)" },
        new object[] { "tacle d'un joueur qui ne tient pas le ballon", 1.0, "B4:TACLER:1", "ne tient pas le ballon : on ne tacle que le porteur (R81)" },
        new object[] { "tacle par le gardien provisoire", 1.0, "B1:TACLER:7", "le gardien provisoire ne dispute aucun duel (R72)" },
        new object[] { "tacle d'un adversaire absent", 1.0, "B4:TACLER:9", "le n° 9 de l'équipe A, n'est pas sur le terrain" },
        new object[] { "dribble à 2,00 m exactement (borne : dribble.distance exclue)", 2.0, "A7:DRIBBLER:4", "il faut moins que « dribble.distance » (2.00 m) (R81)" },
        new object[] { "dribble par un joueur sans ballon", 1.0, "A1:DRIBBLER:4", "réservé au porteur" },
        new object[] { "dribble du gardien provisoire", 1.0, "A7:DRIBBLER:1", "on ne dribble qu'un joueur de champ (R47, R72)" },
        new object[] { "geste sans adversaire", 1.0, "A7:DRIBBLER:", "ne précise pas son « adversaire »" },
    };

    [Theory(DisplayName = "R81, « à portée » : un TACLER ou un DRIBBLER hors de portée est refusé et compté (anomalie_technique, la raison dite), sans duel et sans effet ; le jeu continue")]
    [MemberData(nameof(GestesRefuses))]
    public void R81_HorsDePortee(string cas, double distanceB4, string qui, string raison)
    {
        string[] q = qui.Split(':');
        List<LigneDuJournal> lignes = JouerScene(distanceB4, j =>
            j.Equipe == q[0][..1] && j.Numero == int.Parse(q[0][1..], Invariant)
                ? q[1] == "TACLER" ? GesteTacler(int.Parse(q[2], Invariant))
                : q[2] == "" ? new Geste("DRIBBLER", Valeur.ObjetVide) : GesteDribbler(int.Parse(q[2], Invariant))
                : null);
        Evenement a = Assert.Single(Anomalies(lignes));
        Assert.True(a.ChampPropre("raison")!.EnTexte().Contains(raison), $"{cas} : {a.ChampPropre("raison")!.EnTexte()}");
        Assert.Equal((1L, q[1]), (a.Pas, a.ChampPropre("action")!.EnTexte()));
        Assert.DoesNotContain(Evenements(lignes), e => e.Genre is "duel" or "faute");
    }

    [Fact(DisplayName = "R81, bornes acceptées : un tacle à 1,50 m exactement et un dribble à 1,99 m font chacun un duel")]
    public void R81_BornesAcceptees()
    {
        Assert.Single(Evenements(JouerScene(1.5, j => j.Equipe == "B" && j.Numero == 4 ? GesteTacler(7, 3, 0.99, 0.99) : null)), e => e.Genre == "duel");
        Assert.Single(Evenements(JouerScene(1.99, j => j.Equipe == "A" && j.Numero == 7 ? GesteDribbler(4, 0.99) : null)), e => e.Genre == "duel");
    }

    [Fact(DisplayName = "R81, un seul duel par pas : tacle et dribble l'un visant l'autre font UN duel « tacle_et_dribble » (défenseur : le tacleur) ; si le porteur dribble B5 pendant que B4 le tacle, seul le tacle compte (déclencheur tacle, ni anomalie ni conduite) ; un second tacle au même pas est refusé et compté")]
    public void R81_UnSeulDuel()
    {
        List<LigneDuJournal> lignes = JouerScene(1.0, j => (j.Equipe, j.Numero) switch
        {
            ("A", 7) => GesteDribbler(4, 0.99),
            ("B", 4) => GesteTacler(7, 3, 0.99, 0.99),
            _ => null,
        });
        Evenement d = Assert.Single(Evenements(lignes), e => e.Genre == "duel");
        Assert.Equal(("\"tacle_et_dribble\"", "4", "defenseur_elimine"), (Texte(d, "declencheur"), Texte(d, "defenseur"), d.Issue));
        Assert.Empty(Anomalies(lignes));
        // Le dribble est dans le duel : le porteur qui gagne conduit vers D.
        Assert.Equal("\"conduite\"", Motif(lignes.OfType<Trame>().ElementAt(1), "A", 7));

        // A7 dribble B5 (à 1,5 m derrière lui en u, mais la Physique ne recontrôle pas l'angle « devant »), B4 le tacle.
        string racine = Essai(3, J("A", 7, "libre", "[55, 0]"), J("B", 4, "libre", "[56, 0]"), J("B", 5, "libre", "[55, 1.5]"));
        lignes = Jouer(racine, "essai", 1, new DecisionDEssai((photo, j) => Rester(j, photo.Pas != 0 ? null : (j.Equipe, j.Numero) switch
        {
            ("A", 7) => GesteDribbler(5, 0.99),
            ("B", 4) => GesteTacler(7, 3, 0.99, 0.99),
            ("B", 5) => GesteTacler(7, 3, 0.99, 0.99),
            _ => null,
        })));
        d = Assert.Single(Evenements(lignes), e => e.Genre == "duel");
        Assert.Equal(("\"tacle\"", "4"), (Texte(d, "declencheur"), Texte(d, "defenseur")));
        Evenement a = Assert.Single(Anomalies(lignes));
        Assert.Equal((5, "TACLER"), (a.Joueur!.Value, a.ChampPropre("action")!.EnTexte()));
        Assert.Contains("un seul duel par porteur et par pas (R81)", a.ChampPropre("raison")!.EnTexte());
        Assert.NotEqual("\"conduite\"", Motif(lignes.OfType<Trame>().ElementAt(1), "A", 7));
        Assert.DoesNotContain(Evenements(lignes), e => e.Genre == "conduite");
    }

    // ------------------------------------------------------------------ R84 : élimination, délai, suites

    [Fact(DisplayName = "R84, élimination et délai : B4 tacle A7 à chaque pas (tirages 0,99 ; 0,99 : il est éliminé). Pas 1 : duel. Pas 2 à 10 : refusé, « éliminé jusqu'au pas 10 » ; pas 11 : de nouveau un duel. B5 tacle aussi à chaque pas : refusé jusqu'au pas 10 (le porteur est dans le délai), puis il n'a plus son tour au pas 11 (un seul duel par pas)")]
    public void R84_EliminationEtDelai()
    {
        string racine = Essai(12, J("A", 7, "libre", "[55, 0]"), J("B", 4, "libre", "[56, 0]"), J("B", 5, "libre", "[55, 1]"));
        List<LigneDuJournal> lignes = Jouer(racine, "essai", 1, new DecisionDEssai((photo, j) => Rester(j, (j.Equipe, j.Numero) switch
        {
            ("B", 4) or ("B", 5) => GesteTacler(7, 3, 0.99, 0.99),
            _ => null,
        })));
        Assert.Equal(new[] { 1L, 11L }, Evenements(lignes).Where(e => e.Genre == "duel").Select(e => e.Pas));
        Assert.All(Evenements(lignes).Where(e => e.Genre == "duel"), d => Assert.Equal("4", Texte(d, "defenseur")));
        Evenement[] anomalies = Anomalies(lignes);
        for (long pas = 2; pas <= 10; pas++)
        {
            Evenement b4 = anomalies.Single(a => a.Pas == pas && a.Joueur == 4);
            Assert.Contains("éliminé jusqu'au pas 10", b4.ChampPropre("raison")!.EnTexte());
            Evenement b5 = anomalies.Single(a => a.Pas == pas && a.Joueur == 5);
            Assert.Contains("l'adversaire visé (n° 7) a disputé un duel au sol au pas 1 : pas d'autre duel avant le pas 11 (R84", b5.ChampPropre("raison")!.EnTexte());
        }
        Assert.Contains("un seul duel par porteur et par pas", anomalies.Single(a => a.Pas == 11 && a.Joueur == 5).ChampPropre("raison")!.EnTexte());
        // Au pas 12, B4 vient d'être éliminé de nouveau, A7 et B4 sont dans le délai.
        Assert.Equal(2, anomalies.Count(a => a.Pas == 12));
    }

    [Fact(DisplayName = "R84 : le défenseur éliminé ne se fige pas net : lancé à 3 m/s vers le porteur, il freine au plus fort et s'arrête (allure 0 dans R8, point 38), motif elimine")]
    public void R84_EliminéFreine()
    {
        string racine = Depot.CopieDesDonnees();
        Depot.Remplacer(racine, "donnees/situations/s31-force.json", "\"position\": [\n        56,\n        0\n      ],\n      \"poste\": null,\n      \"vitesse\": [\n        0,\n        0\n      ]",
            "\"position\": [\n        56,\n        0\n      ],\n      \"poste\": null,\n      \"vitesse\": [\n        -3,\n        0\n      ]");
        Trame[] t = Jouer(racine, "s31-force").OfType<Trame>().ToArray();
        long[] x = Enumerable.Range(0, 12).Select(p => Joueur(t[p], "B", 4).Position.X).ToArray();
        // Il avance encore (vers les x décroissants), de moins en moins, puis s'arrête.
        Assert.True(x[1] < x[0] && x[2] < x[1], string.Join(" ", x));
        Assert.True(x[0] - x[1] > x[1] - x[2]);
        Assert.Equal(x[9], x[10]);
        Assert.All(Enumerable.Range(1, 10), p => Assert.Equal("\"elimine\"", Motif(t[p], "B", 4)));
    }

    [Fact(DisplayName = "R84 : un joueur éliminé ne contrôle pas un ballon qui lui arrive dessus. A7 est taclé par B4 au pas 1 (éliminé) et passe au pas 2 à travers lui : la passe file ; sans les duels (interrupteur), B4 l'intercepte. Depuis R114 (2026-12-15), la passe est datée du pas d'après le tacle : au même pas, le tacle serait sans objet")]
    public void R84_EliminéNeControlePas()
    {
        string passe = "{ \"nom\": \"PASSER\", \"parametres\": { \"point_vise\": [70, 0], \"partenaire\": null, \"trajectoire\": \"sol\", \"vitesse\": 12 }, \"erreur\": \"sans_erreur\", \"tirages\": null, \"au_pas\": 2 }";
        string racine = Essai(10, J("A", 7, "force_puis_fige", "[55, 0]", passe), J("B", 4, "force", "[56, 0]", Tacler(7, 3, "[0.99, 0.99]")));
        List<LigneDuJournal> avec = Jouer(racine, "essai");
        Evenement duel = Evenements(avec).Single(e => e.Genre == "duel");
        Assert.Equal(("defenseur_elimine", 1L), (duel.Issue, duel.Pas));
        Assert.DoesNotContain(Evenements(avec), e => e.Genre == "controle");
        Evenement p = Evenements(avec).Single(e => e.Genre == "passe");
        Assert.Equal(("sans_suite", 2L), (p.Issue, p.Pas));
        List<LigneDuJournal> sans = Jouer(racine, "essai", sansDuels: true);
        Assert.Contains(Evenements(sans), e => e.Genre == "controle" && e.Joueur == 4 && e.Equipe == "B");
    }

    [Fact(DisplayName = "R114 (ancien cas du test R84 ci-dessus) : A7 passe au pas même où B4 le tacle, à travers lui : le tacle est sans objet (aucune ligne « duel », aucune anomalie), B4 n'est pas éliminé et la passe lui arrive dans les jambes : il la touche (ligne « controle » de B4, R58), comme sans les duels")]
    public void R114_TacleSansObjetLaPasseArriveDansLesJambes()
    {
        string passe = "{ \"nom\": \"PASSER\", \"parametres\": { \"point_vise\": [70, 0], \"partenaire\": null, \"trajectoire\": \"sol\", \"vitesse\": 12 }, \"erreur\": \"sans_erreur\", \"tirages\": null }";
        string racine = Essai(10, J("A", 7, "force_puis_fige", "[55, 0]", passe), J("B", 4, "force", "[56, 0]", Tacler(7, 3, "[0.99, 0.99]")));
        List<LigneDuJournal> avec = Jouer(racine, "essai");
        Assert.DoesNotContain(Evenements(avec), e => e.Genre is "duel" or "faute");
        Assert.Empty(Anomalies(avec));
        Assert.Equal(1L, Evenements(avec).Single(e => e.Genre == "passe").Pas);
        Assert.Contains(Evenements(avec), e => e.Genre == "controle" && e.Joueur == 4 && e.Equipe == "B" && e.Pas == 1);
        Assert.DoesNotContain(avec.OfType<Trame>(), t => Motif(t, "B", 4) == "\"elimine\"");
    }

    [Fact(DisplayName = "R84 et R61 : une conduite en cours se termine au pas où le porteur perd le ballon (ballon_gagne : « duel », « possession ») ou subit une faute (« duel », « faute », « ballon_mort ») ; sa ligne « conduite », datée de son premier pas, porte « pas_fin » 3")]
    public void R84_ConduiteTerminee()
    {
        // Un porteur figé termine sa conduite : A7 et B4 décident donc ici par une Décision d'essai. A7 conduit vers les u
        // croissants dès le pas 1, puis ne fait plus rien d'autre ; B4 le tacle au pas 3.
        Geste conduire = new("CONDUIRE", Valeur.Objet(new[] { new Champ("direction", Valeur.Point(new PointCm(100, 0))) }));
        string racine = Essai(6, J("A", 7, "libre", "[55, 0]"), J("B", 4, "libre", "[56.3, 0]"));
        foreach ((double[] tirages, string[] attendu) in new[]
        {
            (new[] { 0.99, 0.0 }, new[] { "duel", "possession" }),
            (new[] { 0.0, 0.5 }, new[] { "duel", "faute", "ballon_mort" }),
        })
        {
            List<LigneDuJournal> lignes = Jouer(racine, "essai", 1, new DecisionDEssai((photo, j) => (j.Equipe, photo.Pas) switch
            {
                ("A", 0) => Rester(j, conduire),
                ("B", 2) => Rester(j, GesteTacler(7, 3, tirages)),
                _ => Rester(j),
            }));
            string vu = string.Join(" ; ", DuPas(lignes, 3).Select(e => e.Genre + (e.ChampPropre("raison") is { } r ? " (" + r.EnTexte() + ")" : "")));
            Assert.True(string.Join(" ; ", attendu) == vu, vu);
            Evenement conduite = Assert.Single(Evenements(lignes), e => e.Genre == "conduite");
            Assert.Equal((1L, "3"), (conduite.Pas, Texte(conduite, "pas_fin")));
        }
    }

    // ------------------------------------------------------------------ R82 : la faute, et l'ordre des tirages

    [Fact(DisplayName = "R82 : chance de faute = borner(0,10 + 0,15 de dos + 0,08 × A, 0,01, 0,6) : de face au cran 3 0,10 ; de dos au cran 5 0,33 ; de face au cran 1 0,02 ; de côté au cran 5 0,18")]
    public void R82_ChanceDeFaute()
    {
        var donnees = new DonneesDuJeu(Depot.Racine);
        EntreeDuMatch entree = CommandeSituation.Entree(donnees, Moteur(), donnees.LireSituation("s34-force"), 1);
        var physique = new PhysiqueDuPas(new LecteurDeReglages(entree.ReglagesMoteur));
        Assert.Equal(0.10, physique.ChanceDeFaute(EstimationDuDuel.DeFace, 3), 12);
        Assert.Equal(0.33, physique.ChanceDeFaute(EstimationDuDuel.DeDos, 5), 12);
        Assert.Equal(0.02, physique.ChanceDeFaute(EstimationDuDuel.DeFace, 1), 12);
        Assert.Equal(0.18, physique.ChanceDeFaute(EstimationDuDuel.DeCote, 5), 12);
        // Les bornes, avec des réglages changés dans une copie : plafond 0,2, plancher 0,05.
        string racine = Depot.CopieDesDonnees();
        EcrireReglageAgents(racine, "faute.max", "0.2");
        EcrireReglageAgents(racine, "faute.min", "0.05");
        var d2 = new DonneesDuJeu(racine);
        var p2 = new PhysiqueDuPas(new LecteurDeReglages(CommandeSituation.Entree(d2, Moteur(), d2.LireSituation("s34-force"), 1).ReglagesMoteur));
        Assert.Equal((0.2, 0.05), (p2.ChanceDeFaute(EstimationDuDuel.DeDos, 5), p2.ChanceDeFaute(EstimationDuDuel.DeFace, 1)));
    }

    /// <summary>
    /// Joue le pas 1 d'une scène construite à la main (A7 porteur en (55 ; 0), B4 en (56 ; 0) ou (54 ; 0)), avec des flux
    /// de la graine « graine », et rend les événements et ce qui reste dans chaque flux (le tirage suivant).
    /// </summary>
    private static (IReadOnlyList<Evenement> Evenements, double ArbitreSuivant, double PhysiqueSuivant) UnPas(long graine, double uB4, Geste? geste7, Geste? geste4)
    {
        var donnees = new DonneesDuJeu(Depot.Racine);
        EntreeDuMatch entree = CommandeSituation.Entree(donnees, Moteur(), donnees.LireSituation("s31-force"), graine);
        EtatDuMatch etat = MiseEnPlace.DepuisLeDepart(entree);
        etat.Joueurs.Single(j => j.Equipe == "B").X = uB4 - 52.5;
        var physique = new PhysiqueDuPas(new LecteurDeReglages(entree.ReglagesMoteur));
        PhotoDeLInstant photo = etat.Photographier();
        etat.Pas = 1;
        Intention[] intentions = photo.Joueurs.Select(j => Rester(j, j.Equipe == "A" ? geste7 : geste4)).ToArray();
        Hasard arbitre = Hasard.Flux(graine, MoteurAgents.FluxArbitre), phys = Hasard.Flux(graine, MoteurAgents.FluxPhysique);
        IReadOnlyList<Evenement> ev = physique.Appliquer(etat, photo, intentions, phys, arbitre);
        return (ev, arbitre.Unite(), phys.Unite());
    }

    private static double Tirage(long graine, string flux, int rang)
    {
        Hasard h = Hasard.Flux(graine, flux);
        double u = 0.0;
        for (int i = 0; i <= rang; i++) u = h.Unite();
        return u;
    }

    [Fact(DisplayName = "R82, R83, ordre des tirages : un tacle tire d'abord U dans le flux arbitre (faute si U < Pfaute), puis, sans faute, U dans le flux physique (ballon_gagne si U < Pdef) ; avec faute, rien dans le flux physique ; un dribble seul ne tire rien dans le flux arbitre ; un tirage imposé ne prend rien dans son flux. Vérifié sur les graines 1 à 60, issues recalculées à partir des flux")]
    public void R82_OrdreDesTirages()
    {
        int fautes = 0, gagnes = 0, elimines = 0;
        for (long graine = 1; graine <= 60; graine++)
        {
            double a0 = Tirage(graine, MoteurAgents.FluxArbitre, 0), a1 = Tirage(graine, MoteurAgents.FluxArbitre, 1);
            double p0 = Tirage(graine, MoteurAgents.FluxPhysique, 0), p1 = Tirage(graine, MoteurAgents.FluxPhysique, 1);

            // Tacle de dos au cran 5 (B4 derrière A7) : Pfaute 0,33 ; Pdef 0,50 + 0,6 × (0,30 − 0,50) − 0,15 = 0,23 (B4 tacle 30, A7 dribble 50).
            var (ev, arbitreSuivant, physiqueSuivant) = UnPas(graine, 54, null, GesteTacler(7, 5));
            string issue = ev.Single(e => e.Genre == "duel").Issue!;
            string attendue = a0 < 0.33 ? "faute" : p0 < 0.23 ? "ballon_gagne" : "defenseur_elimine";
            Assert.True(attendue == issue, $"graine {graine} : {issue}, attendu {attendue}");
            Assert.Equal(a1, arbitreSuivant);
            Assert.Equal(issue == "faute" ? p0 : p1, physiqueSuivant);
            if (issue == "faute") fautes++; else if (issue == "ballon_gagne") gagnes++; else elimines++;

            // Dribble seul (B4 devant, de face : Pdef 0,53, celle de s31-force) : rien dans le flux arbitre.
            (ev, arbitreSuivant, physiqueSuivant) = UnPas(graine, 56, GesteDribbler(4), null);
            Assert.Equal(p0 < 0.53 ? "ballon_gagne" : "defenseur_elimine", ev.Single(e => e.Genre == "duel").Issue);
            Assert.Equal((a0, p1), (arbitreSuivant, physiqueSuivant));

            // Tirages imposés : aucun flux n'est lu.
            (_, arbitreSuivant, physiqueSuivant) = UnPas(graine, 56, null, GesteTacler(7, 3, 0.5, 0.5));
            Assert.Equal((a0, p0), (arbitreSuivant, physiqueSuivant));
        }
        // Les trois issues apparaissent : le test a bien parcouru chaque branche.
        Assert.True(fautes > 0 && gagnes > 0 && elimines > 0, $"fautes {fautes}, gagnés {gagnes}, éliminés {elimines}");
    }

    // ------------------------------------------------------------------ R65 : le lieu du coup franc

    [Fact(DisplayName = "R65, ligne faute : hors de la surface du fautif, le coup franc est au lieu de la faute ; dedans, au point le plus proche de ses trois côtés (16,5 m sur 40,32), jamais sur la ligne de but ; dans les deux sens d'attaque ; la limite elle-même compte comme dedans")]
    public void R65_LieuDuCoupFranc()
    {
        // B défend le but des x positifs en première période (sens −1).
        Assert.Equal((36.0, 0.0), PhysiqueDuPas.LieuDuCoupFranc(105, -1, 43.5, 0));
        Assert.Equal((30.0, 5.0), PhysiqueDuPas.LieuDuCoupFranc(105, -1, 30.0, 5.0));
        Assert.Equal((36.0, -3.0), PhysiqueDuPas.LieuDuCoupFranc(105, -1, 36.0, -3.0));
        // Près du côté de la surface : (u = 10 ; y = 19) est à 1,16 m du côté, à 6,5 m du devant.
        (double x, double y) = PhysiqueDuPas.LieuDuCoupFranc(105, -1, 42.5, 19.0);
        Assert.Equal((42.5, 20.16), (x, Math.Round(y, 2)));
        (x, y) = PhysiqueDuPas.LieuDuCoupFranc(105, -1, 42.5, -19.0);
        Assert.Equal((42.5, -20.16), (x, Math.Round(y, 2)));
        // Hors de la largeur de la surface : au lieu de la faute.
        Assert.Equal((50.0, 25.0), PhysiqueDuPas.LieuDuCoupFranc(105, -1, 50.0, 25.0));
        // Le même but défendu par A en seconde période (sens −1 pour A) ; et le but des x négatifs (sens +1).
        Assert.Equal((-36.0, 2.0), PhysiqueDuPas.LieuDuCoupFranc(105, +1, -50.0, 2.0));
        Assert.Equal((-30.0, 2.0), PhysiqueDuPas.LieuDuCoupFranc(105, +1, -30.0, 2.0));
    }

    [Fact(DisplayName = "R65 : le coup franc est tiré par la victime, même quand un partenaire est plus près du lieu (s34-force-surface, A8 posté en (88,6 ; 1))")]
    public void R65_LaVictimeTire()
    {
        string racine = Depot.CopieDesDonnees();
        Depot.Remplacer(racine, "donnees/situations/s34-force-surface.json", "\"poste\": [\n        75,\n        10\n      ]", "\"poste\": [\n        88.6,\n        1\n      ]");
        List<LigneDuJournal> lignes = Jouer(racine, "s34-force-surface");
        Evenement remise = Evenements(lignes).Single(e => e.Genre == "remise_en_jeu");
        Assert.Equal((7, new PointCm(3600, 0)), (remise.Joueur!.Value, remise.Position!.Value));
    }

    // ------------------------------------------------------------------ l'interrupteur et les empreintes

    [Theory(DisplayName = "Interrupteur (hors du fichier de réglages) : tant que la Décision n'écrit ni TACLER ni DRIBBLER (tâche 2.3c éteinte par MoteurAgents.SansTacleNiDribble, R115 par SansAccesAuPointDeCadrage, le jeu de tête de la tâche 2.4 par SansJeuDeTete, empilés), le match joue de même avec ou sans les duels : graine 42 23da.9090.8cd2, graine 18 bb27.28cf.bbce, les empreintes d'avant les tâches 2.3a et 2.3b ; le jeu ne règle jamais l'interrupteur")]
    [InlineData(42L, "23da.9090.8cd2")]
    [InlineData(18L, "bb27.28cf.bbce")]
    public void Interrupteur_Matchs(long graine, string attendue)
    {
        Assert.False(new MoteurAgents(Moteurs.ReglagesTactiquesNonLus).SansDuelsAuSol);
        EntreeDuMatch entree = PreparationDuMatch.Preparer(Depot.Racine, "agents", "base").Entree(graine, false);
        Assert.Equal(attendue, ((Fin)JournalDuMatch.Jouer(Moteur(sansTacle: true, sansAcces: true, sansTete: true), entree).Last().Ligne).Empreinte);
        Assert.Equal(attendue, ((Fin)JournalDuMatch.Jouer(Moteur(sansDuels: true, sansTacle: true, sansAcces: true, sansTete: true), entree).Last().Ligne).Empreinte);
    }

    private static readonly string[] SituationsForcees = { "s31-force", "s31-force-gagne", "s33-force", "s33-force-perdu", "s34-force", "s34-force-surface" };

    [Fact(DisplayName = "Interrupteur, situations : la tâche 2.3c éteinte, toutes les situations du dépôt d'avant ces tâches ont la même empreinte avec et sans les duels ; les six situations forcées changent (sans les duels, aucune ligne « duel » ni « faute », le ballon reste à A7)")]
    public void Interrupteur_Situations()
    {
        string[] toutes = Directory.GetFiles(Depot.Chemin("donnees", "situations"), "*.json")
            .Select(f => Path.GetFileNameWithoutExtension(f)).OrderBy(n => n, StringComparer.Ordinal).ToArray();
        Assert.True(toutes.Length >= 87 + SituationsForcees.Length, $"{toutes.Length} situations trouvées");
        var ecarts = new List<string>();
        // Tâche 2.3c : S54 et sa variante posent un joueur éliminé dès le départ ; sans les duels, la Physique ne tient pas
        // d'élimination : elles ne sont pas « d'avant ces tâches ». On s'en tient à la liste relevée avant la tâche 2.3c.
        string[] dAvant = Valeur.LireJson(File.ReadAllText(Depot.Chemin("tests", "references", "empreintes-avant-tacle.json")))
            .Chercher("situations")!.Champs.Select(c => c.Nom).ToArray();
        foreach (string s in toutes.Intersect(dAvant).Except(SituationsForcees))
        {
            string avec = Empreinte(Jouer(Depot.Racine, s, sansTacle: true)), sans = Empreinte(Jouer(Depot.Racine, s, sansDuels: true, sansTacle: true));
            if (avec != sans) ecarts.Add($"{s} : {avec} avec, {sans} sans");
        }
        Assert.True(ecarts.Count == 0, "Situations changées par les duels : " + string.Join(" ; ", ecarts));
        foreach (string s in SituationsForcees)
        {
            List<LigneDuJournal> sans = Jouer(Depot.Racine, s, sansDuels: true, sansTacle: true);
            Assert.DoesNotContain(Evenements(sans), e => e.Genre is "duel" or "faute");
            Assert.Empty(Anomalies(sans));
            Assert.NotEqual(Empreinte(Jouer(Depot.Racine, s, sansTacle: true)), Empreinte(sans));
        }
    }

    [Fact(DisplayName = "Réglages (tâches 2.3a, 2.3b) : la Physique demande avant l'en-tête les dix duel_sol.*, les cinq faute.*, et, pour « à portée » (R81) et le point D du dribble (R84), tacle.distance, dribble.distance et dribble.distance_gagnee ; aucun d'eux n'est plus dans reglages_moteur_non_lus ; le motif « elimine » est accepté")]
    public void Reglages()
    {
        Entete e = Jouer(Depot.Racine, "s31-force").OfType<Entete>().Single();
        // Lot 24 (R226) : trois « faute.* » de plus, lues par la Physique à part (InterrupteursDuLot24.ReglagesLusParLaPhysique) : hors de ce compte.
        string[] attendus = NomsDesReglages.Tous.Where(n => n.StartsWith("duel_sol.", StringComparison.Ordinal) || n.StartsWith("faute.", StringComparison.Ordinal))
            .Except(InterrupteursDuLot24.ReglagesLusParLaPhysique).ToArray();
        Assert.Equal(15, attendus.Length);
        foreach (string n in attendus.Concat(new[] { "tacle.distance", "dribble.distance", "dribble.distance_gagnee" }))
        {
            Assert.Contains(n, PhysiqueDuPas.ReglagesLus);
            Assert.DoesNotContain(n, e.Facultatifs.ReglagesMoteurNonLus!);
        }
        Assert.Equal(PhysiqueDuPas.ReglagesLus.Count, PhysiqueDuPas.ReglagesLus.Distinct().Count());
        Assert.Contains("elimine", ListeDActions.MotifsEtape2Construits);
        Assert.Equal(ListeDActions.MotifElimine, "elimine");
    }

    [Fact(DisplayName = "Réglages refusés avant le match : duel_sol.ecart_vitesse nul, duel_sol.angle_dos plus petit que duel_sol.angle_face, faute.min plus grand que faute.max, duel_sol.duree_elimination nul ; le message nomme la clé")]
    public void ReglagesRefuses()
    {
        foreach ((string nom, string valeur, string attendu) in new[]
        {
            ("duel_sol.ecart_vitesse", "0", "« duel_sol.ecart_vitesse »"),
            ("duel_sol.angle_dos", "50", "« duel_sol.angle_dos »"),
            ("faute.min", "0.7", "« faute.max »"),
            ("duel_sol.duree_elimination", "0", "« duel_sol.duree_elimination »"),
        })
        {
            string racine = Depot.CopieDesDonnees();
            EcrireReglageAgents(racine, nom, valeur);
            var donnees = new DonneesDuJeu(racine);
            EntreeDuMatch entree = CommandeSituation.Entree(donnees, Moteur(), donnees.LireSituation("s31-force"), 1);
            ErreurDEntree erreur = Assert.Throws<ErreurDEntree>(() => new PhysiqueDuPas(new LecteurDeReglages(entree.ReglagesMoteur)));
            Assert.Contains(attendu, erreur.Message);
        }
    }
}
