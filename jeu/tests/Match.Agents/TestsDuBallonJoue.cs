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
/// Tâche 1.4a, « le ballon joué » : la course sans freinage (R8), les gestes du porteur et leurs erreurs
/// (R51 à R53, R61), le contrôle (R15, R58 à R60), la course au ballon (R57), la possession (R17), le
/// hors-jeu (R62), les sorties, le but, le ballon mort et les remises (R63 à R67), le jeu effectif et les
/// périodes (R4, R5), et les situations s03-b, S22, S23, S24, S25 (variante de la passe) et S26.
///
/// Les valeurs attendues viennent de la spécification (« Mise en place détaillée ») ; les positions du
/// journal sont en centimètres, origine au centre : pour l'équipe A, x = u − 52,5 et y = −v. Quand une
/// valeur est une chance (0,83 ; 0,70 ; 0,63), le test compte sur 200 graines et accepte trois écarts
/// types autour de la chance annoncée ; le compte exact mesuré est écrit dans le rapport de la tâche.
/// </summary>
public class TestsDuBallonJoue
{
    private static MoteurAgents Moteur(IDecision? decision = null) => new(Moteurs.ReglagesTactiquesNonLus, decision);

    private static List<LigneDuJournal> Jouer(string racine, string situation, long graine = 1, IDecision? decision = null)
    {
        var donnees = new DonneesDuJeu(racine);
        EntreeDuMatch entree = CommandeSituation.Entree(donnees, Moteur(), donnees.LireSituation(situation), graine);
        return JournalDuMatch.Jouer(Moteur(decision), entree).Select(l => l.Ligne).ToList();
    }

    /// <summary>
    /// Les événements du jeu : sans les lignes « phase », que la boucle écrit d'après la Décision, et sans la
    /// fermeture du dernier pas (« ballon_mort », « fin_de_periode »), dont l'aide vérifie la présence.
    /// </summary>
    private static Evenement[] Faits(IEnumerable<LigneDuJournal> lignes) => FermetureDeSituation.EvenementsAvant(lignes).Where(e => e.Genre != "phase").ToArray();

    private static Trame[] Trames(IEnumerable<LigneDuJournal> lignes) => lignes.OfType<Trame>().ToArray();

    private static string Champ(Evenement e, string nom) => e.ChampPropre(nom)?.EnJson() ?? "(absent)";

    private static string EtatDuBallon(Trame t) => t.Ballon.ChampsAjoutes[0].Valeur.EnTexte();

    private static JoueurDeTrame J(Trame t, string equipe, int numero) => (equipe == "A" ? t.JoueursA : t.JoueursB).Single(j => j.Numero == numero);

    private static string Motif(Trame t, string equipe, int numero) => J(t, equipe, numero).ChampsAjoutes[0].Valeur.EnJson();

    private static double Ecart(PointCm a, PointCm b) => Math.Sqrt((a.X - b.X) * (double)(a.X - b.X) + (a.Y - b.Y) * (double)(a.Y - b.Y)) / 100.0;

    private static (int Code, string Sortie, string Erreurs) Lancer(string racine, params string[] args)
    {
        var sortie = new StringWriter { NewLine = "\n" };
        var erreurs = new StringWriter { NewLine = "\n" };
        int code = Application.Lancer(args, sortie, erreurs, racine);
        return (code, sortie.ToString(), erreurs.ToString());
    }

    private static void EcrireReglage(string racine, string nom, string valeur)
    {
        string chemin = Path.Combine(racine, "donnees", "reglages", "agents.json");
        string texte = File.ReadAllText(chemin);
        var motif = new System.Text.RegularExpressions.Regex("(\"" + System.Text.RegularExpressions.Regex.Escape(nom) + "\":\\s*\\{\\s*\"valeur\":\\s*)[^,\\s]+,");
        if (!motif.IsMatch(texte)) throw new InvalidOperationException($"Réglage « {nom} » introuvable dans agents.json : le test est à revoir.");
        File.WriteAllText(chemin, motif.Replace(texte, m => m.Groups[1].Value + valeur + ",", 1));
    }

    // ------------------------------------------------------------------ situations écrites par les tests

    private static string Joueur(string equipe, int numero, string statut, string position = "null", string poste = "null", string geste = "null", string attributs = "{}") =>
        $"{{ \"equipe\": \"{equipe}\", \"numero\": {numero}, \"statut\": \"{statut}\", \"position\": {position}, \"poste\": {poste}, \"vitesse\": [0, 0], \"cible\": null, \"allure\": null, \"geste\": {geste}, \"attributs\": {attributs} }}";

    private static string Passe(string point, string partenaire, string trajectoire, string vitesse = "null", string erreur = "\"sans_erreur\"", string tirages = "null") =>
        $"{{ \"nom\": \"PASSER\", \"parametres\": {{ \"point_vise\": {point}, \"partenaire\": {partenaire}, \"trajectoire\": \"{trajectoire}\", \"vitesse\": {vitesse} }}, \"erreur\": {erreur}, \"tirages\": {tirages} }}";

    private static string Tenu(string equipe, int numero) =>
        $"{{ \"etat\": \"tenu\", \"porteur\": {{ \"equipe\": \"{equipe}\", \"numero\": {numero} }}, \"position\": null, \"hauteur\": 0, \"vitesse\": [0, 0, 0], \"remise\": null }}";

    /// <summary>Écrit la situation « essai » dans une copie des données et rend la racine de cette copie.</summary>
    private static string Essai(string possession, string ballon, int duree, params string[] joueurs)
    {
        string racine = Depot.CopieDesDonnees();
        File.WriteAllText(Path.Combine(racine, "donnees", "situations", "essai.json"),
            "{ \"version_format\": 1, \"format\": \"situation-de-test\", \"nom\": \"essai\", \"moteur\": \"agents\", \"description\": \"Situation écrite par un test de la tâche 1.4a.\", " +
            "\"equipes\": { \"A\": { \"equipe\": \"equipe-a\", \"tactique\": \"base-442-rayon-1\" }, \"B\": { \"equipe\": \"equipe-b\", \"tactique\": \"base-442-rayon-1\" } }, " +
            $"\"terrain\": {{ \"longueur\": 105, \"largeur\": 68 }}, \"duree\": {duree}, \"possession\": {possession}, \"ballon\": {ballon}, " +
            $"\"joueurs\": [ {string.Join(", ", joueurs)} ], \"deplacements\": [], \"affichage\": {{ \"pastille\": null, \"hauteur_du_ballon\": true }} }}");
        return racine;
    }

    /// <summary>Une Décision d'essai : le test dit ce que chaque joueur interrogé tente, d'après la photo.</summary>
    private sealed class DecisionDEssai : IDecision
    {
        private readonly Func<PhotoDeLInstant, JoueurVu, Intention> _intention;
        public DecisionDEssai(Func<PhotoDeLInstant, JoueurVu, Intention> intention) { _intention = intention; }
        public Intention Decider(PhotoDeLInstant photo, JoueurVu joueur, Hasard flux) => _intention(photo, joueur);
    }

    private static Intention Rester(JoueurVu j, Geste? geste = null) => new(new Deplacement(j.X, j.Y, 0.0, "placement"), geste);

    private static Geste PasserVers(double x, double y, int? partenaire, string trajectoire = "sol") => new("PASSER", Valeur.Objet(new[]
    {
        new Champ("point_vise", Valeur.Liste(new[] { Valeur.Reel(x), Valeur.Reel(y) })),
        new Champ("partenaire", Valeur.EntierOuNul(partenaire)),
        new Champ("trajectoire", Valeur.De(trajectoire)),
        new Champ("vitesse", Valeur.Nul),
    }), PhysiqueDuPas.SansErreur);

    private static Geste Vers(string nom, double dx, double dy) => new(nom, Valeur.Objet(new[]
    {
        new Champ("direction", Valeur.Liste(new[] { Valeur.Reel(dx), Valeur.Reel(dy) })),
    }), PhysiqueDuPas.SansErreur);

    // ------------------------------------------------------------------ R8 : la course sans freinage

    [Fact(DisplayName = "R8, course sans freinage (reprise 1 du CTO) : même départ que S01, mais le joueur ne prépare pas son arrêt ; au pas 50 il est à 29,70 m (28,85 avec freinage) et au pas 51 il a passé sa cible, lancé")]
    public void R8_CourseSansFreinage()
    {
        string racine = Depot.CopieDesDonnees();
        Depot.Remplacer(racine, "donnees/situations/s01.json", "\"cible\": [35, 0], \"allure\": 1", "\"cible\": null, \"allure\": null");
        // Terrain de 40 m : la cible (35 ; 0) est en x = +15 dans le journal ; A7 part de x = −15.
        long[] X(bool sansFreinage) => Trames(Jouer(racine, "s01", 1, new DecisionDEssai((_, j) =>
            new Intention(new Deplacement(15.0, 0.0, 1.0, "placement", sansFreinage), null)))).Select(t => J(t, "A", 7).Position.X).ToArray();
        long[] sans = X(true), avec = X(false);

        // Valeurs calculées pas par pas (course.py pour le démarrage : 7 m/s au pas 18, après 7,30 m ; puis 0,70 m par pas).
        Assert.Equal(-1500 + 730, sans[18]);
        Assert.Equal(-1500 + 2970, sans[50]);
        Assert.Equal(-1500 + 2885, avec[50]);
        // Au pas 51 il lui reste 0,30 m : il ne peut perdre que 0,6 m/s en un pas (freinage 6 m/s²), il avance de 0,64 m.
        Assert.Equal(-1500 + 3034, sans[51]);
        // Avec freinage, il est posé sur sa cible au pas 55 et ne la dépasse jamais (S01).
        Assert.Equal(1500, avec[55]);
        Assert.True(avec.Max() == 1500);
        // « Tout le reste de la règle s'applique » : lancé, il dépasse sa cible puis revient vers elle. (Sans freinage,
        // il ne se pose pas : cette course est faite pour un ballon qu'on rejoint, pas pour une cible fixe.)
        Assert.True(sans.Max() > 1700 && sans[^1] < sans.Max(), $"maximum {sans.Max()}, fin {sans[^1]}");
    }

    // ------------------------------------------------------------------ R51 à R53 : les frappes et leurs erreurs

    [Theory(DisplayName = "R51, R52 : passe au sol de 20 m, tirages imposés. Sans erreur : 14,28 m/s droit devant. Tirages (+3 ; −2) : 6 degrés à gauche et 10 % moins vite. Tirages (+1 ; +1) avec un adversaire à 2 m (pression 0,5, E = 1,5) : 3 degrés et 7,5 % plus vite")]
    [InlineData("\"sans_erreur\"", "null", false, -108, 0)]
    [InlineData("\"imposee\"", "[3, -2]", false, -123, 13)]
    [InlineData("\"imposee\"", "[1, 1]", false, -101, 5)]
    [InlineData("\"imposee\"", "[1, 1]", true, -97, 8)]
    public void R52_PasseAuSol(string erreur, string tirages, bool pression, long x, long y)
    {
        var joueurs = new List<string> { Joueur("A", 7, "force_puis_fige", "[50, 0]", geste: Passe("[70, 0]", "null", "sol", erreur: erreur, tirages: tirages)) };
        // Figé en (50 ; 2), à 2 m du passeur : 1 − 2 / 4 = 0,5 de pression (R35).
        if (pression) joueurs.Add(Joueur("B", 4, "fige", "[50, 2]"));
        Trame[] t = Trames(Jouer(Essai("\"A\"", Tenu("A", 7), 5, joueurs.ToArray()), "essai"));
        // Premier segment (R12) : 0,1 s × (v − 0,075). Un tirage z1 positif envoie le ballon à gauche du passeur : y positif dans le journal.
        Assert.Equal(new PointCm(x, y), t[1].Ballon.Position);
        Assert.Equal("libre", EtatDuBallon(t[1]));
    }

    [Fact(DisplayName = "R3, R52 : erreur tirée dans le flux « physique » : même graine, même trajectoire ; autre graine, autre trajectoire ; et le flux « decision » n'y change rien")]
    public void R52_ErreurTiree()
    {
        string racine = Essai("\"A\"", Tenu("A", 7), 5, Joueur("A", 7, "force_puis_fige", "[50, 0]", geste: Passe("[70, 0]", "null", "sol", erreur: "\"tiree\"")));
        PointCm Ballon(long graine) => Trames(Jouer(racine, "essai", graine))[3].Ballon.Position;
        Assert.Equal(Ballon(1), Ballon(1));
        Assert.NotEqual(Ballon(1), Ballon(2));
        // Le premier tirage z1 est celui du flux « physique » de la graine : la direction en dépend, de 2 degrés par unité (E = 1).
        double z1 = Hasard.Flux(1, MoteurAgents.FluxPhysique).NormalePlafonnee();
        Assert.Equal(z1 > 0.0, Ballon(1).Y > 0);
    }

    [Theory(DisplayName = "R53, R13 : passe lobée de 30 m. Sans erreur : 15 m/s, sommet à 4,91 m au pas 10. Tirages (+1 ; +1) : chute tournée de 2 × 1,5 = 3 degrés, 8 % plus loin, donc plus haut (5,69 m au pas 10)")]
    [InlineData("\"sans_erreur\"", "null", -750, 0, 491)]
    [InlineData("\"imposee\"", "[1, 1]", -752, 79, 569)]
    public void R53_PasseLobee(string erreur, string tirages, long x, long y, long hauteur)
    {
        Trame[] t = Trames(Jouer(Essai("\"A\"", Tenu("A", 7), 12, Joueur("A", 7, "force_puis_fige", "[30, 0]", geste: Passe("[60, 0]", "null", "lobee", erreur: erreur, tirages: tirages))), "essai"));
        Assert.Equal(new PointCm(x, y), t[10].Ballon.Position);
        Assert.Equal(hauteur, t[10].Ballon.HauteurCm);
    }

    [Theory(DisplayName = "R53 : dégagement à 45 m dans la direction donnée (au pas 15 : 22,5 m parcourus, 11,04 m de haut) ; tirage (+1 ; 0) : 10 × 1,5 = 15 degrés à gauche")]
    [InlineData("\"sans_erreur\"", "null", 15, -1000, 0, 1104)]
    [InlineData("\"imposee\"", "[1, 0]", 10, -1801, 388, 981)]
    public void R53_Degagement(string erreur, string tirages, int pas, long x, long y, long hauteur)
    {
        string geste = $"{{ \"nom\": \"DEGAGER\", \"parametres\": {{ \"direction\": [1, 0] }}, \"erreur\": {erreur}, \"tirages\": {tirages} }}";
        Trame[] t = Trames(Jouer(Essai("\"A\"", Tenu("A", 4), 40, Joueur("A", 4, "force_puis_fige", "[20, 0]", geste: geste)), "essai"));
        Assert.Equal(new PointCm(x, y), t[pas].Ballon.Position);
        Assert.Equal(hauteur, t[pas].Ballon.HauteurCm);
    }

    [Fact(DisplayName = "R53, R57, R60 : un centre est lobé vers Z ; sans partenaire visé, le partenaire de champ au plus petit temps d'accès va au point de chute ; la ligne « centre » n'a pas de champ « vise » et sa remise vaut « non »")]
    public void R53_Centre()
    {
        string geste = "{ \"nom\": \"CENTRER\", \"parametres\": { \"point_vise\": [96, 0] }, \"erreur\": \"sans_erreur\", \"tirages\": null }";
        var lignes = Jouer(Essai("\"A\"", Tenu("A", 6), 40,
            Joueur("A", 6, "force_puis_fige", "[95, 25]", geste: geste), Joueur("A", 9, "libre", poste: "[90, 0]"), Joueur("A", 10, "libre", poste: "[80, 10]")), "essai");
        Evenement centre = Faits(lignes).Single(e => e.Genre == "centre");
        Assert.Equal((1L, 6, "A", "recue"), (centre.Pas, centre.Joueur!.Value, centre.Equipe, centre.Issue));
        Assert.Null(centre.ChampPropre("vise"));
        Assert.Equal("[43.50,0.00]", Champ(centre, "point_vise"));
        Assert.Equal("\"lobee\"", Champ(centre, "trajectoire"));
        Assert.Equal("\"non\"", Champ(centre, "remise"));
        Assert.Equal("{\"equipe\":\"A\",\"numero\":9}", Champ(centre, "touche_par"));
        // A9, à 6 m de Z, y court (motif « reception ») ; A10, plus loin, garde sa place.
        Trame[] t = Trames(lignes);
        Assert.Contains(t, x => Motif(x, "A", 9) == "\"reception\"");
        Assert.DoesNotContain(t, x => Motif(x, "A", 10) == "\"reception\"");
    }

    [Theory(DisplayName = "Règle 5 du contrat : une frappe ou une conduite qui ne peut pas s'exécuter est refusée et comptée, sans effet (le porteur garde le ballon)")]
    [InlineData("PASSER", "sous-les-pieds", "le point visé est la position du porteur")]
    [InlineData("PASSER", "partenaire-absent", "le partenaire visé, le numéro 99, n'est pas un autre joueur de son équipe présent sur le terrain")]
    [InlineData("PASSER", "vide", "le geste ne précise pas son « point_vise »")]
    [InlineData("CENTRER", "vide", "le geste ne précise pas son « point_vise »")]
    [InlineData("DEGAGER", "vide", "le geste ne précise pas sa « direction »")]
    [InlineData("CONDUIRE", "nulle", "le geste ne précise pas sa « direction »")]
    public void GesteInexecutable(string nom, string cas, string raison)
    {
        string racine = Essai("\"A\"", Tenu("A", 7), 5, Joueur("A", 7, "libre", "[50, 0]"));
        var decision = new DecisionDEssai((photo, j) =>
        {
            if (photo.Pas != 0) return Rester(j);
            Geste g = cas switch
            {
                "sous-les-pieds" => PasserVers(j.X, j.Y, null),
                "partenaire-absent" => PasserVers(j.X + 10.0, j.Y, 99),
                "nulle" => Vers(nom, 0.0, 0.0),
                _ => new Geste(nom, Valeur.ObjetVide),
            };
            return Rester(j, g);
        });
        var lignes = Jouer(racine, "essai", 1, decision);
        Evenement anomalie = Assert.Single(Faits(lignes));
        Assert.Equal((PhysiqueDuPas.GenreAnomalie, 1L, 7), (anomalie.Genre, anomalie.Pas, anomalie.Joueur!.Value));
        Assert.Equal(nom, anomalie.ChampPropre("action")!.EnTexte());
        Assert.Contains(raison, anomalie.ChampPropre("raison")!.EnTexte());
        // « Sans effet » : il le tient jusqu'à la fermeture de la situation, qui rend le ballon mort à la dernière trame.
        Assert.All(Trames(lignes)[..^1], t => Assert.Equal("tenu", EtatDuBallon(t)));
        Assert.Equal("mort", EtatDuBallon(Trames(lignes)[^1]));
    }

    // TIRER, ARRETER et la prise du ballon par le gardien provisoire, refusés « pas encore construit » jusqu'à la
    // tâche 1.4b, sont construits : leurs tests sont dans TestsDuTirEtDuGardien.

    // ------------------------------------------------------------------ R61 : conduite et temporisation

    [Fact(DisplayName = "R61 : cinq décisions CONDUIRE de suite font une seule conduite, à 80 % de la vitesse maximale (5,6 m/s), ballon tenu ; TEMPORISER la termine (une ligne « conduite ») et le porteur revient se poser là où il a temporisé")]
    public void R61_ConduiteEtTemporisation()
    {
        string racine = Essai("\"A\"", Tenu("A", 7), 60, Joueur("A", 7, "libre", "[55, 0]"));
        var decision = new DecisionDEssai((photo, j) => photo.Pas switch
        {
            0 or 5 or 10 or 15 => Rester(j, Vers("CONDUIRE", 1.0, 0.0)),
            20 => Rester(j, Vers("CONDUIRE", 0.0, -1.0)),
            30 => Rester(j, new Geste("TEMPORISER", Valeur.ObjetVide)),
            _ => Rester(j),
        });
        var lignes = Jouer(racine, "essai", 1, decision);
        Trame[] t = Trames(lignes);

        Evenement conduite = Assert.Single(Faits(lignes));
        Assert.Equal(("conduite", 1L, 7, "A", "terminee"), (conduite.Genre, conduite.Pas, conduite.Joueur!.Value, conduite.Equipe, conduite.Issue));
        Assert.Equal(new PointCm(250, 0), conduite.Position);
        Assert.Equal("31", Champ(conduite, "pas_fin"));
        // « arrivee » : le lieu de la fin, là où il était quand il a choisi autre chose (l'état du pas 30).
        PointCm fin = J(t[30], "A", 7).Position;
        Assert.Equal(Valeur.Point(fin).EnJson(), Champ(conduite, "arrivee"));

        for (int pas = 1; pas <= 60; pas++)
        {
            // Au pas 60, le dernier, la situation se ferme : le ballon est mort, posé là où le porteur le tenait.
            Assert.Equal(pas < 60 ? "tenu" : "mort", EtatDuBallon(t[pas]));
            Assert.Equal(J(t[pas], "A", 7).Position, t[pas].Ballon.Position);
            Assert.Equal(pas <= 30 ? "\"conduite\"" : "\"temporisation\"", Motif(t[pas], "A", 7));
            // 5,6 m/s : au plus 56 cm par pas (un centimètre d'arrondi).
            Assert.True(Ecart(J(t[pas], "A", 7).Position, J(t[pas - 1], "A", 7).Position) <= 0.57, $"pas {pas} : {Ecart(J(t[pas], "A", 7).Position, J(t[pas - 1], "A", 7).Position)} m");
        }
        // Il a d'abord avancé vers le but (x croissant), puis sur le côté (y décroissant : la direction (0 ; −1) est donnée dans le repère du journal).
        Assert.True(J(t[10], "A", 7).Position.X > 450 && J(t[10], "A", 7).Position.Y == 0, $"pas 10 : {J(t[10], "A", 7).Position}");
        Assert.True(J(t[30], "A", 7).Position.Y < -100, $"pas 30 : {J(t[30], "A", 7).Position}");
        // Sa vitesse de conduite : 5,6 m/s atteints (56 cm entre deux trames).
        Assert.Contains(Enumerable.Range(1, 30), pas => Ecart(J(t[pas], "A", 7).Position, J(t[pas - 1], "A", 7).Position) >= 0.55);
        // Temporisation : lancé, il dépasse, revient, et finit posé sur le lieu où il a temporisé.
        Assert.Equal(fin, J(t[60], "A", 7).Position);
    }

    [Fact(DisplayName = "R61 : un porteur « forcé puis figé » qui conduit ne conduit qu'un pas : figé, il ne décide plus, sa conduite se termine au pas 2")]
    public void R61_ConduiteForceePuisFigee()
    {
        string geste = "{ \"nom\": \"CONDUIRE\", \"parametres\": { \"direction\": [1, 0] }, \"erreur\": \"sans_erreur\", \"tirages\": null }";
        var lignes = Jouer(Essai("\"A\"", Tenu("A", 7), 10, Joueur("A", 7, "force_puis_fige", "[55, 0]", geste: geste)), "essai");
        Evenement conduite = Assert.Single(Faits(lignes));
        Assert.Equal(("conduite", 1L, "2"), (conduite.Genre, conduite.Pas, Champ(conduite, "pas_fin")));
        Assert.Equal("\"conduite\"", Motif(Trames(lignes)[1], "A", 7));
        Assert.Equal("null", Motif(Trames(lignes)[2], "A", 7));
    }

    // ------------------------------------------------------------------ S03 (b) : R15, R58, R59

    [Fact(DisplayName = "S03 (b), R15, R58 : le joueur sous le sommet (ballon à 4,9 m) ne tente rien ; le joueur visé tente le contrôle au pas 20, un mètre avant la chute (ballon en u = 59, à 0,63 m du sol au contact) ; « passe … recue », pas_fin 20")]
    public void S03b_LeBallonTropHautNeSeJouePas()
    {
        for (long graine = 1; graine <= 20; graine++)
        {
            var lignes = Jouer(Depot.Racine, "s03-b", graine);
            Evenement[] faits = Faits(lignes);
            Assert.DoesNotContain(faits, e => e.Genre == "controle" && e.Joueur == 8);
            Evenement controle = faits.First(e => e.Genre == "controle");
            Assert.Equal((20L, 10, "A", "\"reception\""), (controle.Pas, controle.Joueur!.Value, controle.Equipe, Champ(controle, "nature")));
            Assert.Equal(new PointCm(750, 0), controle.Position);
            Evenement passe = faits.Single(e => e.Genre == "passe");
            Assert.Equal((1L, 7, "recue"), (passe.Pas, passe.Joueur!.Value, passe.Issue));
            Assert.Equal("10", Champ(passe, "vise"));
            Assert.Equal("\"lobee\"", Champ(passe, "trajectoire"));
            Assert.Equal("[6.50,0.00]", Champ(passe, "arrivee"));
            Assert.Equal("20", Champ(passe, "pas_fin"));
            // Au pas 10 le ballon est au-dessus de A8, à 4,91 m ; au pas 19, 0,1 s avant, il est encore à 0,93 m.
            Trame[] t = Trames(lignes);
            Assert.Equal((new PointCm(-750, 0), 491L), (t[10].Ballon.Position, t[10].Ballon.HauteurCm));
            Assert.Equal(93L, t[19].Ballon.HauteurCm);
        }
    }

    [Fact(DisplayName = "S03 (b), R59 : chance de contrôle annoncée 0,83 (0,95 − 0,02 × (15 − 14) − 0,10 de rebond) ; sur 200 graines, entre 150 et 182 contrôles réussis (166 ± 3 écarts types)")]
    public void S03b_ChanceDeControle()
    {
        int reussis = Enumerable.Range(1, 200).Count(g => Faits(Jouer(Depot.Racine, "s03-b", g)).First(e => e.Genre == "controle").Issue == "reussi");
        Assert.InRange(reussis, 150, 182);
    }

    [Fact(DisplayName = "R15, R89 : un ballon lobé qui passe à 1,2 m du sol au-dessus d'un joueur (plus haut que le pied, plus bas que la tête) ne se joue pas à l'étape 1 : pas de jeu de tête")]
    public void R15_EntreLePiedEtLaTete()
    {
        // A8 est à 3 m du passeur, sur la trajectoire : le ballon entre dans son rayon à 2 m du départ, à 1,22 m du sol, et monte.
        var lignes = Jouer(Essai("\"A\"", Tenu("A", 7), 25,
            Joueur("A", 7, "force_puis_fige", "[30, 0]", geste: Passe("[60, 0]", "10", "lobee")), Joueur("A", 8, "libre", poste: "[33, 0]"), Joueur("A", 10, "libre", poste: "[60, 0]")), "essai");
        Assert.DoesNotContain(Faits(lignes), e => e.Genre == "controle" && e.Joueur == 8);
        Assert.Contains(Faits(lignes), e => e.Genre == "controle" && e.Joueur == 10 && e.Pas == 20);
    }

    // ------------------------------------------------------------------ S22 : R57, R17, R60

    [Fact(DisplayName = "S22, R57, R60, R17 : B6 coupe la passe vers u = 61,3 (11,3 m du départ) au pas 9 ; lignes « controle » (nature interception) puis « passe » (interceptee ou contree) ; quand le contrôle réussit, « possession », issue interception, perdue par le 7")]
    public void S22_Interception()
    {
        int reussis = 0;
        for (long graine = 1; graine <= 200; graine++)
        {
            var lignes = Jouer(Depot.Racine, "s22", graine);
            Evenement[] faits = Faits(lignes);
            Assert.Equal(("controle", 9L, 6, "B", "\"interception\""), (faits[0].Genre, faits[0].Pas, faits[0].Joueur!.Value, faits[0].Equipe, Champ(faits[0], "nature")));
            Evenement passe = faits[1];
            Assert.Equal(("passe", 1L, 7, "A"), (passe.Genre, passe.Pas, passe.Joueur!.Value, passe.Equipe));
            // u = 61,26 : x = 8,76 dans le journal.
            Assert.Equal("[8.76,0.00]", Champ(passe, "arrivee"));
            Assert.Equal("{\"equipe\":\"B\",\"numero\":6}", Champ(passe, "touche_par"));
            Assert.Equal("9", Champ(passe, "pas_fin"));
            bool reussi = faits[0].Issue == "reussi";
            Assert.Equal(reussi ? "interceptee" : "contree", passe.Issue);
            if (reussi)
            {
                reussis++;
                Assert.Equal(("possession", 9L, 6, "B", "interception", "7"), (faits[2].Genre, faits[2].Pas, faits[2].Joueur!.Value, faits[2].Equipe, faits[2].Issue, Champ(faits[2], "perdue_par")));
                Assert.Equal("tenu", EtatDuBallon(Trames(lignes)[9]));
            }
            else
            {
                // R59 : raté, le ballon est libre, à l'arrêt, à 2 m de B6 ; la possession reste à A tant que personne ne le tient (R17).
                Trame t = Trames(lignes)[9];
                Assert.Equal("libre", EtatDuBallon(t));
                Assert.InRange(Ecart(t.Ballon.Position, J(t, "B", 6).Position), 1.98, 2.02);
                Assert.DoesNotContain(faits, e => e.Genre == "possession" && e.Pas == 9);
            }
            // Le motif de B6 pendant sa course, et sa réaction (0,06 s) : il part dès le pas 2.
            Assert.Equal("\"interception\"", Motif(Trames(lignes)[2], "B", 6));
            Assert.Equal("\"reception\"", Motif(Trames(lignes)[4], "A", 10));
            Assert.Equal("\"placement\"", Motif(Trames(lignes)[3], "A", 10));
        }
        // Chance annoncée : 0,70 (ballon à 13 m/s, passe adverse). 200 graines : 140 ± 3 écarts types.
        Assert.InRange(reussis, 121, 159);
    }

    [Fact(DisplayName = "R57 : la durée de course de la règle (départ arrêté) : 1,06 m en 0,73 s à 4 m/s² ; au-delà de m² / (2a) = 6,125 m, à vitesse maximale ; S26 : 7 m (8 m moins le rayon) en 1,88 s")]
    public void R57_DureeDeCourse()
    {
        Assert.Equal(0.728, PhysiqueDuPas.DureeDeCourse(1.06, 4.0, 7.0), 3);
        Assert.Equal(1.75, PhysiqueDuPas.DureeDeCourse(6.125, 4.0, 7.0), 12);
        Assert.Equal(1.875, PhysiqueDuPas.DureeDeCourse(7.0, 4.0, 7.0), 12);
        Assert.Equal(0.0, PhysiqueDuPas.DureeDeCourse(0.0, 4.0, 7.0));
        Assert.Equal(double.PositiveInfinity, PhysiqueDuPas.DureeDeCourse(1.0, 0.0, 7.0));
    }

    // ------------------------------------------------------------------ S23 : R59, contrôle raté

    [Fact(DisplayName = "S23, R59 : passe à 25 m/s, adversaire à 1 m du receveur : chance annoncée 0,63 ; sur 200 graines entre 53 et 95 contrôles ratés (74 ± 3 écarts types). Raté : ballon à l'arrêt à 2 m, le plus proche va le chercher (motif ballon_libre) et ne retente pas avant six pas")]
    public void S23_ControleRate()
    {
        int rates = 0;
        for (long graine = 1; graine <= 200; graine++)
        {
            var lignes = Jouer(Depot.Racine, "s23", graine);
            Evenement[] faits = Faits(lignes);
            Trame[] t = Trames(lignes);
            // Le ballon est à 1 m de A10 au pas 4 : 9 m parcourus à 25 m/s.
            Assert.Equal(("controle", 4L, 10, "A", "\"reception\""), (faits[0].Genre, faits[0].Pas, faits[0].Joueur!.Value, faits[0].Equipe, Champ(faits[0], "nature")));
            Assert.Equal(("passe", "recue", "4"), (faits[1].Genre, faits[1].Issue, Champ(faits[1], "pas_fin")));
            if (faits[0].Issue == "reussi")
            {
                Assert.Equal("tenu", EtatDuBallon(t[4]));
                continue;
            }
            rates++;
            Assert.Equal("libre", EtatDuBallon(t[4]));
            Assert.InRange(Ecart(t[4].Ballon.Position, J(t[4], "A", 10).Position), 1.98, 2.02);
            Assert.Equal(t[4].Ballon.Position, t[7].Ballon.Position);
            // Réaction de A10 : 0,3 s après la déviation ; puis il court vers le ballon.
            Assert.Equal("\"ballon_libre\"", Motif(t[8], "A", 10));
            Evenement suivant = faits[2];
            Assert.Equal(("controle", 10, "\"ballon_libre\""), (suivant.Genre, suivant.Joueur!.Value, Champ(suivant, "nature")));
            Assert.True(suivant.Pas >= 4 + 6, $"graine {graine} : second contrôle au pas {suivant.Pas}");
        }
        Assert.InRange(rates, 53, 95);
    }

    [Fact(DisplayName = "R59, R63 : un contrôle raté près de la ligne peut poser le ballon dehors : il est sorti, touche pour l'adversaire de celui qui a raté ; sinon il est à 2 m du joueur")]
    public void R59_ControleRateVersLeDehors()
    {
        string racine = Essai("\"A\"", Tenu("A", 7), 8,
            Joueur("A", 7, "force_puis_fige", "[50, 33.5]", geste: Passe("[60, 33.5]", "10", "sol", "25")), Joueur("A", 10, "libre", poste: "[60, 33.5]"), Joueur("B", 4, "fige", "[61, 33.5]"));
        int dehors = 0, dedans = 0;
        for (long graine = 1; graine <= 200; graine++)
        {
            var lignes = Jouer(racine, "essai", graine);
            Evenement[] faits = Faits(lignes);
            if (faits[0].Issue != "rate") continue;
            Evenement? mort = faits.FirstOrDefault(e => e.Genre == "ballon_mort");
            if (mort == null)
            {
                dedans++;
                continue;
            }
            dehors++;
            Assert.Equal((4L, 10, "A", "touche", "\"B\""), (mort.Pas, mort.Joueur!.Value, mort.Equipe, mort.Issue, Champ(mort, "equipe_remise")));
            Assert.Equal(-3400, mort.Position!.Value.Y);
            Assert.Equal("mort", EtatDuBallon(Trames(lignes)[4]));
        }
        Assert.True(dehors > 0 && dedans > 0, $"dehors {dehors}, dedans {dedans}");
    }

    // ------------------------------------------------------------------ R58 : ballon à l'arrêt, égalités, CONTROLER demandé

    [Fact(DisplayName = "R58, Notations : ballon à l'arrêt, deux joueurs à égale distance. Même équipe : le plus petit numéro tente. Équipes différentes : un tirage du flux « physique » départage (les deux équipes gagnent selon la graine)")]
    public void R58_EgaliteStricte()
    {
        string ballon = "{ \"etat\": \"libre\", \"porteur\": null, \"position\": [52.5, 0], \"hauteur\": 0, \"vitesse\": [0, 0, 0], \"remise\": null }";
        string memeEquipe = Essai("\"A\"", ballon, 3, Joueur("A", 8, "libre", poste: "[52.5, 0.5]"), Joueur("A", 7, "libre", poste: "[52.5, -0.5]"));
        Evenement controle = Faits(Jouer(memeEquipe, "essai")).First();
        Assert.Equal(("controle", 1L, 7, "\"ballon_libre\""), (controle.Genre, controle.Pas, controle.Joueur!.Value, Champ(controle, "nature")));

        string deuxEquipes = Essai("\"A\"", ballon, 3, Joueur("A", 7, "libre", poste: "[52.5, 0.5]"), Joueur("B", 7, "libre", poste: "[52.5, -0.5]"));
        var equipes = Enumerable.Range(1, 20).Select(g => Faits(Jouer(deuxEquipes, "essai", g)).First().Equipe).ToArray();
        Assert.Contains("A", equipes);
        Assert.Contains("B", equipes);
        // Le tirage qui départage est le premier du flux « physique » : moins de 0,5, équipe A.
        Assert.Equal(Hasard.Flux(1, MoteurAgents.FluxPhysique).Unite() < 0.5 ? "A" : "B", equipes[0]);
    }

    [Fact(DisplayName = "R58, Notations (défaut relevé par le CTO) : une égalité entre deux équipes qu'un troisième joueur, plus proche, fait disparaître ne coûte aucun tirage : sur 200 graines, B9 réussit ou rate exactement comme dans la même scène sans B7, où il n'y a pas d'égalité")]
    public void R58_EgaliteDepasseeSansTirage()
    {
        string ballon = "{ \"etat\": \"libre\", \"porteur\": null, \"position\": [52.5, 0], \"hauteur\": 0, \"vitesse\": [0, 0, 0], \"remise\": null }";
        // A8 et B7 sont à 0,5 m du ballon, à égalité ; B9, vu après eux, est à 0,3 m : lui seul tente.
        string avec = Essai("\"A\"", ballon, 1, Joueur("A", 8, "libre", poste: "[52.5, 0.5]"), Joueur("B", 7, "libre", poste: "[52.5, -0.5]"), Joueur("B", 9, "libre", poste: "[52.8, 0]"));
        // Le témoin : la même scène sans B7, donc sans égalité. A8 y reste, parce qu'un adversaire proche pèse sur la réussite de B9 (R59).
        string seul = Essai("\"A\"", ballon, 1, Joueur("A", 8, "libre", poste: "[52.5, 0.5]"), Joueur("B", 9, "libre", poste: "[52.8, 0]"));
        (string, int, string?)[] Issues(string racine) => Enumerable.Range(1, 200).Select(g => Faits(Jouer(racine, "essai", g))[0]).Select(e => (e.Genre, e.Joueur!.Value, e.Issue)).ToArray();
        (string, int, string?)[] attendu = Issues(seul);
        Assert.All(attendu, e => Assert.Equal(("controle", 9), (e.Item1, e.Item2)));
        // Le test ne prouve quelque chose que si les deux issues existent : un tirage de trop les décalerait.
        Assert.Contains(attendu, e => e.Item3 == "reussi");
        Assert.Contains(attendu, e => e.Item3 == "rate");
        Assert.Equal(attendu, Issues(avec));
    }

    [Fact(DisplayName = "R58, Notations : trois joueurs à égalité, un de A et deux de B : un seul tirage ; A gagne s'il est sous 0,5, sinon c'est le plus petit numéro de B, jamais l'autre")]
    public void R58_EgaliteATrois()
    {
        string ballon = "{ \"etat\": \"libre\", \"porteur\": null, \"position\": [52.5, 0], \"hauteur\": 0, \"vitesse\": [0, 0, 0], \"remise\": null }";
        // B3 et B4, figés plus haut, tiennent la limite du hors-jeu loin de A7 : sans eux, R26 (écriture du 2026-12-10) le ferait
        // reculer de la marge dès le pas 1, et il ne serait plus à égalité. Figés, ils ne disputent pas le ballon.
        string racine = Essai("\"A\"", ballon, 1, Joueur("A", 7, "libre", poste: "[52.5, 0.5]"), Joueur("B", 7, "libre", poste: "[52.5, -0.5]"), Joueur("B", 8, "libre", poste: "[53, 0]"),
            Joueur("B", 3, "fige", "[80, 20]"), Joueur("B", 4, "fige", "[80, -20]"));
        var vus = new HashSet<string>();
        for (long graine = 1; graine <= 40; graine++)
        {
            Evenement controle = Faits(Jouer(racine, "essai", graine))[0];
            string attendu = Hasard.Flux(graine, MoteurAgents.FluxPhysique).Unite() < 0.5 ? "A7" : "B7";
            Assert.Equal(("controle", attendu), (controle.Genre, controle.Equipe + controle.Joueur));
            vus.Add(attendu);
        }
        Assert.Equal(2, vus.Count);
    }

    [Fact(DisplayName = "R58, règle 5 : un joueur qui ne décide pas mais demande CONTROLER tente si le ballon est à sa portée ; sinon son geste est refusé et compté à chaque pas")]
    public void R58_ControlerDemande()
    {
        string Ballon(string u) => $"{{ \"etat\": \"libre\", \"porteur\": null, \"position\": [{u}, 0], \"hauteur\": 0, \"vitesse\": [0, 0, 0], \"remise\": null }}";
        var decision = new DecisionDEssai((_, j) => new Intention(new Deplacement(j.X, j.Y, 0.0, null), new Geste("CONTROLER", Valeur.ObjetVide)));

        Evenement[] loin = Faits(Jouer(Essai("\"A\"", Ballon("70"), 4, Joueur("A", 7, "libre", "[50, 0]")), "essai", 1, decision));
        Assert.Equal(4, loin.Length);
        Assert.All(loin, a => Assert.Equal((PhysiqueDuPas.GenreAnomalie, "CONTROLER"), (a.Genre, a.ChampPropre("action")!.EnTexte())));
        Assert.Contains("le ballon n'est pas passé à sa portée", loin[0].ChampPropre("raison")!.EnTexte());

        Evenement[] pres = Faits(Jouer(Essai("\"A\"", Ballon("50.5"), 1, Joueur("A", 7, "libre", "[50, 0]")), "essai", 1, decision));
        Assert.Equal(("controle", 7), (pres[0].Genre, pres[0].Joueur!.Value));
        Assert.DoesNotContain(pres, e => e.Genre == PhysiqueDuPas.GenreAnomalie);
    }

    [Fact(DisplayName = "R17 : la première équipe à tenir un ballon que personne n'avait écrit une ligne « possession » (issue ballon_libre, perdue par personne)")]
    public void R17_PremierePossession()
    {
        string ballon = "{ \"etat\": \"libre\", \"porteur\": null, \"position\": [52.5, 0], \"hauteur\": 0, \"vitesse\": [0, 0, 0], \"remise\": null }";
        // La possession écrite est à A ; c'est B7, seul près du ballon, qui le prend.
        Evenement[] faits = Enumerable.Range(1, 20).Select(g => Faits(Jouer(Essai("\"A\"", ballon, 3, Joueur("B", 7, "libre", poste: "[52.5, 0.5]")), "essai", g))).First(f => f[0].Issue == "reussi");
        Assert.Equal(("possession", 7, "B", "ballon_libre", "null"), (faits[1].Genre, faits[1].Joueur!.Value, faits[1].Equipe, faits[1].Issue, Champ(faits[1], "perdue_par")));
    }

    // ------------------------------------------------------------------ S24 : touche, R63, R65 à R67, R4

    [Fact(DisplayName = "S24, R63, R65 à R67 : le ballon sort en (50 ; 34) au pas 7 : « passe … sortie », « ballon_mort » (touche, remise à B), « possession » (remise) ; B6, le plus proche, trotte vers le ballon (motif remise, 4,2 m/s : remise.allure 0,6) ; « remise_en_jeu » (touche) au pas 57, 5 s après (remise.delai) ; puis B6 joue la touche : une « passe » qui porte « remise » : touche (R50, R67, tâche 1.4c1)")]
    public void S24_Touche()
    {
        var lignes = Jouer(Depot.Racine, "s24");
        Evenement[] faits = Faits(lignes);
        Trame[] t = Trames(lignes);
        Assert.Equal(new[] { "passe", "ballon_mort", "possession", "remise_en_jeu" }, faits.Take(4).Select(e => e.Genre));
        // Tâche 1.4c1 : au pas qui suit la remise, B6 passe, sans attendre « controle.delai » ; la Physique écrit « remise » : touche.
        Evenement touche = faits.Skip(4).First(e => e.Genre == "passe");
        Assert.Equal((58L, 6, "B", "\"touche\"", "\"sol\""), (touche.Pas, touche.Joueur!.Value, touche.Equipe, Champ(touche, "remise"), Champ(touche, "trajectoire")));
        // R18 : « phase_arretee » au pas qui suit « ballon_mort », pour l'équipe qui remet ; la phase suivante au pas qui suit « remise_en_jeu ».
        Evenement[] phases = lignes.OfType<Evenement>().Where(e => e.Genre == "phase").Take(3).ToArray();
        Assert.Equal(new[] { (1L, "A", "attaque_placee"), (8L, "B", "phase_arretee"), (58L, "B", "attaque_placee") }, phases.Select(e => (e.Pas, e.Equipe!, e.Issue!)));

        Assert.Equal((1L, 7, "A", "sortie", "null", "null", "7"), (faits[0].Pas, faits[0].Joueur!.Value, faits[0].Equipe, faits[0].Issue, Champ(faits[0], "vise"), Champ(faits[0], "touche_par"), Champ(faits[0], "pas_fin")));
        Assert.Equal("[-2.50,-34.00]", Champ(faits[0], "arrivee"));
        Assert.Equal((7L, 7, "A", "touche", "\"B\""), (faits[1].Pas, faits[1].Joueur!.Value, faits[1].Equipe, faits[1].Issue, Champ(faits[1], "equipe_remise")));
        Assert.Equal(new PointCm(-250, -3400), faits[1].Position);
        Assert.Equal((7L, (int?)null, "B", "remise", "7"), (faits[2].Pas, faits[2].Joueur, faits[2].Equipe, faits[2].Issue, Champ(faits[2], "perdue_par")));
        Assert.Equal((57L, 6, "B", "jouee", "\"touche\""), (faits[3].Pas, faits[3].Joueur!.Value, faits[3].Equipe, faits[3].Issue, Champ(faits[3], "sorte")));

        // Le ballon mort est posé au lieu de la remise, du pas 7 au pas 56 : les 50 pas de « remise.delai ».
        Assert.All(Enumerable.Range(7, 50), pas => Assert.Equal(("mort", new PointCm(-250, -3400)), (EtatDuBallon(t[pas]), t[pas].Ballon.Position)));
        Assert.Equal("tenu", EtatDuBallon(t[57]));
        // B6 trotte : motif « remise », au plus 4,2 m/s (42 cm par pas). Il arrive à 1 m du ballon avant la fin du délai :
        // c'est « remise.delai » qui fixe le pas de la remise (avec l'allure 0,3 d'avant, il arrivait au pas 71).
        Assert.Equal("\"remise\"", Motif(t[8], "B", 6));
        Assert.All(Enumerable.Range(9, 48), pas => Assert.True(Ecart(J(t[pas], "B", 6).Position, J(t[pas - 1], "B", 6).Position) <= 0.43));
        Assert.True(Ecart(J(t[20], "B", 6).Position, t[20].Ballon.Position) > 1.0);
        Assert.True(Ecart(J(t[50], "B", 6).Position, new PointCm(-250, -3400)) <= 1.0);
        Assert.True(Ecart(J(t[57], "B", 6).Position, new PointCm(-250, -3400)) <= 1.0);
        // Aucun adversaire à moins de 9 m du ballon au moment de la remise.
        Assert.All(new[] { 7, 8 }, n => Assert.True(Ecart(J(t[56], "A", n).Position, t[56].Ballon.Position) >= 9.0));

        // R4 : l'horloge de jeu effectif à la trame k est le nombre de trames 0 à k − 1 « tenu » ou « libre ». Elle
        // vaut 7 du pas 7 au pas 57 (arrêtée 50 pas), puis repart, jusqu'au ballon mort suivant.
        int Horloge(int k) => t.Take(k).Count(x => EtatDuBallon(x) is "tenu" or "libre");
        Assert.Equal((7, 7, 8, 9), (Horloge(7), Horloge(57), Horloge(58), Horloge(59)));
    }

    [Fact(DisplayName = "R66 : pendant le ballon mort, la cible d'un adversaire à moins de 9 m du ballon est repoussée à 9 m : A8, posté en (54 ; 31), à 5 m du lieu de la touche, s'écarte sur la même droite jusqu'à (57,2 ; 28,6)")]
    public void R66_AdversaireRepousse()
    {
        string racine = Depot.CopieDesDonnees();
        Depot.Remplacer(racine, "donnees/situations/s24.json", "45,\n        10", "54,\n        31");
        Trame[] t = Trames(Jouer(racine, "s24"));
        Assert.Equal(new PointCm(150, -3100), J(t[0], "A", 8).Position);
        // Lu au pas 56, le dernier du ballon mort (la remise est jouée au pas 57 depuis que le tireur trotte).
        Assert.Equal(new PointCm(470, -2860), J(t[56], "A", 8).Position);
        Assert.InRange(Ecart(J(t[56], "A", 8).Position, t[56].Ballon.Position), 8.99, 9.01);
    }

    [Theory(DisplayName = "R66, R67, R62 : ballon mort au pas 0 d'une situation ; le tireur marche, la remise est jouée après 50 pas au moins, la passe qui suit porte la sorte de la remise. Sur une touche, pas de hors-jeu ; sur un coup franc, le partenaire derrière l'avant-dernier adversaire est signalé")]
    [InlineData("touche", false)]
    [InlineData("coup_franc", true)]
    public void R67_RemiseEtPasseQuiSuit(string sorte, bool horsJeu)
    {
        string ballon = $"{{ \"etat\": \"mort\", \"porteur\": null, \"position\": [70, 34], \"hauteur\": 0, \"vitesse\": [0, 0, 0], \"remise\": {{ \"sorte\": \"{sorte}\", \"equipe\": \"A\" }} }}";
        string racine = Essai("\"B\"", ballon, 120,
            Joueur("A", 7, "libre", "[70, 30]"), Joueur("A", 10, "libre", "[90, 20]"), Joueur("B", 4, "fige", "[80, 0]"), Joueur("B", 1, "fige", "[103, 0]"));
        var decision = new DecisionDEssai((photo, j) => photo.EstPorteur(j) ? Rester(j, PasserVers(37.5, -20.0, 10)) : Rester(j));
        var lignes = Jouer(racine, "essai", 1, decision);
        Evenement[] faits = Faits(lignes);

        // La possession était écrite à B : elle passe à A au premier pas (« possession », issue remise).
        Assert.Equal(("possession", 1L, "A", "remise"), (faits[0].Genre, faits[0].Pas, faits[0].Equipe, faits[0].Issue));
        Evenement remise = faits[1];
        Assert.Equal(("remise_en_jeu", 7, "A", "jouee", $"\"{sorte}\""), (remise.Genre, remise.Joueur!.Value, remise.Equipe, remise.Issue, Champ(remise, "sorte")));
        Assert.True(remise.Pas >= 50, $"remise au pas {remise.Pas}");
        Assert.Equal("\"remise\"", Motif(Trames(lignes)[2], "A", 7));

        Evenement passe = faits.Single(e => e.Genre == "passe");
        Assert.Equal((remise.Pas + 1, $"\"{sorte}\""), (passe.Pas, Champ(passe, "remise")));
        Assert.Equal(horsJeu ? "hors_jeu" : "recue", passe.Issue);
        Assert.Equal(horsJeu, faits.Any(e => e.Genre == "hors_jeu"));
    }

    // ------------------------------------------------------------------ S25 (variante), R63, R64

    [Fact(DisplayName = "S25, variante, R63, R65 : la passe de B4 franchit sa propre ligne de but hors du cadre, en (105 ; 11), au pas 4 : « ballon_mort » (sortie_de_but), six mètres pour B bien que B ait touché le ballon en dernier ; ballon en (99,5 ; 0) ; le gardien B1 le remet au pas 54 et joue le six mètres au pas 55 vers B4, son seul partenaire (R71, R50)")]
    public void S25_SixMetres()
    {
        var lignes = Jouer(Depot.Racine, "s25-passe");
        Evenement[] faits = Faits(lignes);
        Assert.Equal(new[] { "passe", "ballon_mort", "remise_en_jeu", "passe" }, faits.Take(4).Select(e => e.Genre));
        Assert.Equal((55L, 1, "B", "\"six_metres\"", "4"), (faits[3].Pas, faits[3].Joueur!.Value, faits[3].Equipe, Champ(faits[3], "remise"), Champ(faits[3], "vise")));
        Assert.Equal(("sortie", "[52.50,-11.00]", "4"), (faits[0].Issue, Champ(faits[0], "arrivee"), Champ(faits[0], "pas_fin")));
        Assert.Equal((4L, 4, "B", "sortie_de_but", "\"B\""), (faits[1].Pas, faits[1].Joueur!.Value, faits[1].Equipe, faits[1].Issue, Champ(faits[1], "equipe_remise")));
        Assert.Equal(new PointCm(5250, -1100), faits[1].Position);
        // B avait déjà la possession : aucune ligne « possession ».
        Assert.Equal((54L, 1, "B", "\"six_metres\""), (faits[2].Pas, faits[2].Joueur!.Value, faits[2].Equipe, Champ(faits[2], "sorte")));
        Assert.Equal(new PointCm(4700, 0), faits[2].Position);
        Trame[] t = Trames(lignes);
        Assert.Equal(("mort", new PointCm(4700, 0)), (EtatDuBallon(t[4]), t[4].Ballon.Position));
        Assert.Equal("\"remise\"", Motif(t[10], "B", 1));
    }

    [Fact(DisplayName = "R64, R65, R66 : une passe de B4 dans son propre but écrit « but » (joueur B4, pour A), « ballon_mort » (but), coup d'envoi pour B au centre, tiré par son joueur de champ le plus proche du centre ; la cible de A10 est ramenée dans son camp puis repoussée à 9 m du ballon")]
    public void R64_ButEtCoupDEnvoi()
    {
        string racine = Essai("\"B\"", Tenu("B", 4), 300,
            Joueur("A", 10, "libre", poste: "[89, 0]"), Joueur("B", 4, "force_puis_fige", "[100, 2]", geste: Passe("[110, 2]", "null", "sol")), Joueur("B", 10, "libre", poste: "[90, 5]"));
        var lignes = Jouer(racine, "essai");
        Evenement[] faits = Faits(lignes);
        Assert.Equal(new[] { "passe", "but", "ballon_mort", "remise_en_jeu" }, faits.Take(4).Select(e => e.Genre));
        Assert.Equal("sortie", faits[0].Issue);
        Assert.Equal((4, "B", "valide", "\"A\""), (faits[1].Joueur!.Value, faits[1].Equipe, faits[1].Issue, Champ(faits[1], "pour")));
        Assert.Equal(new PointCm(5250, -200), faits[1].Position);
        Assert.Equal(("but", "\"B\""), (faits[2].Issue, Champ(faits[2], "equipe_remise")));
        Assert.Equal((10, "B", "\"coup_d_envoi\""), (faits[3].Joueur!.Value, faits[3].Equipe, Champ(faits[3], "sorte")));
        Assert.Equal(new PointCm(0, 0), faits[3].Position);
        Trame[] t = Trames(lignes);
        Assert.Equal(new PointCm(0, 0), t[(int)faits[2].Pas].Ballon.Position);
        // A10 visait (89 ; 0), dans le camp de B : ramené sur la ligne médiane, donc sur le ballon, puis repoussé de 9 m vers son but.
        Assert.Equal(new PointCm(-900, 0), J(t[(int)faits[3].Pas - 1], "A", 10).Position);
    }

    [Theory(DisplayName = "R63, R64 : ballon lancé par une situation, sans dernier joueur. Ligne de touche : « ballon_mort » (touche), remise à personne. Ligne de but dans le cadre : « but » pour l'équipe qui attaque ce but. Au-dessus de la barre : sortie de but, six mètres pour l'équipe qui défend")]
    [InlineData("[0, 12, 0]", "ballon_mort", "touche", "null", -2500, -1500, -2500, -1500)]
    [InlineData("[20, 0, 0]", "but", "but", "\"B\"", 3000, 0, 0, 0)]
    [InlineData("[20, 0, 20]", "ballon_mort", "sortie_de_but", "\"B\"", 3000, 0, 2450, 0)]
    public void R63_SortieSansDernierJoueur(string vitesse, string premier, string issue, string equipeRemise, long x, long y, long ballonX, long ballonY)
    {
        string racine = Depot.CopieDesDonnees();
        Depot.Remplacer(racine, "donnees/situations/s02.json", "\"vitesse\": [12, 0, 0]", $"\"vitesse\": {vitesse}");
        var lignes = Jouer(racine, "s02");
        Evenement[] faits = Faits(lignes);
        Assert.Equal(premier, faits[0].Genre);
        Assert.Null(faits[0].Joueur);
        if (premier == "but") Assert.Equal(("valide", "\"A\""), (faits[0].Issue, Champ(faits[0], "pour")));
        Evenement mort = faits.Single(e => e.Genre == "ballon_mort");
        Assert.Equal((issue, equipeRemise, new PointCm(x, y)), (mort.Issue, Champ(mort, "equipe_remise"), mort.Position!.Value));
        Trame fin = Trames(lignes)[^1];
        Assert.Equal(("mort", new PointCm(ballonX, ballonY)), (EtatDuBallon(fin), fin.Ballon.Position));
        // Personne pour la tirer : la remise attend, rien d'autre n'est écrit.
        Assert.DoesNotContain(faits, e => e.Genre == "remise_en_jeu");
    }

    // ------------------------------------------------------------------ S26 : hors-jeu (R62)

    [Fact(DisplayName = "S26, R62, R65 : A10, derrière l'avant-dernier adversaire au pas de la frappe, touche le ballon en premier : « hors_jeu », « ballon_mort » (hors_jeu), « passe … hors_jeu », « possession » (remise) ; coup franc pour B en (80 ; 0), tiré par B4, qui le joue par une « passe » qui porte « remise » : coup_franc (tâche 1.4c1)")]
    public void S26_HorsJeu()
    {
        for (long graine = 1; graine <= 5; graine++)
        {
            var lignes = Jouer(Depot.Racine, "s26", graine);
            Evenement[] faits = Faits(lignes);
            Assert.Equal(new[] { "hors_jeu", "ballon_mort", "passe", "possession", "remise_en_jeu" }, faits.Take(5).Select(e => e.Genre));
            Evenement coupFranc = faits.Skip(5).First(e => e.Genre == "passe");
            Assert.Equal((faits[4].Pas + 1, 4, "B", "\"coup_franc\""), (coupFranc.Pas, coupFranc.Joueur!.Value, coupFranc.Equipe, Champ(coupFranc, "remise")));
            long pas = faits[0].Pas;
            Assert.Equal((10, "A", "coup_franc", new PointCm(2750, 0)), (faits[0].Joueur!.Value, faits[0].Equipe, faits[0].Issue, faits[0].Position!.Value));
            Assert.Equal((pas, 7, "A", "hors_jeu", "\"B\"", new PointCm(2750, 0)), (faits[1].Pas, faits[1].Joueur!.Value, faits[1].Equipe, faits[1].Issue, Champ(faits[1], "equipe_remise"), faits[1].Position!.Value));
            Assert.Equal((1L, "hors_jeu", "10", "{\"equipe\":\"A\",\"numero\":10}", pas.ToString()), (faits[2].Pas, faits[2].Issue, Champ(faits[2], "vise"), Champ(faits[2], "touche_par"), Champ(faits[2], "pas_fin")));
            Assert.Equal((pas, "B", "remise", "7"), (faits[3].Pas, faits[3].Equipe, faits[3].Issue, Champ(faits[3], "perdue_par")));
            Assert.Equal((4, "B", "\"coup_franc\"", new PointCm(2750, 0)), (faits[4].Joueur!.Value, faits[4].Equipe, Champ(faits[4], "sorte"), faits[4].Position!.Value));
            Assert.True(faits[4].Pas >= pas + 50);
            // Aucune tentative de contrôle : le jeu s'arrête au contact (les contrôles viennent après la remise).
            Assert.DoesNotContain(faits, e => e.Genre == "controle" && e.Pas <= faits[4].Pas);
            Assert.Equal(("mort", new PointCm(2750, 0)), (EtatDuBallon(Trames(lignes)[(int)pas]), Trames(lignes)[(int)pas].Ballon.Position));
        }
    }

    [Fact(DisplayName = "R62 : pas de hors-jeu sur un dégagement, même vers un partenaire derrière l'avant-dernier adversaire ; et pas de hors-jeu avec moins de deux adversaires sur le terrain (S22 : A10 est devant le seul adversaire)")]
    public void R62_PasDeHorsJeu()
    {
        string geste = "{ \"nom\": \"DEGAGER\", \"parametres\": { \"direction\": [1, 0] }, \"erreur\": \"sans_erreur\", \"tirages\": null }";
        var lignes = Jouer(Essai("\"A\"", Tenu("A", 4), 60,
            Joueur("A", 4, "force_puis_fige", "[40, 0]", geste: geste), Joueur("A", 10, "libre", "[85, 0]"), Joueur("B", 4, "fige", "[70, 10]"), Joueur("B", 1, "fige", "[103, 20]")), "essai");
        Evenement[] faits = Faits(lignes);
        Assert.DoesNotContain(faits, e => e.Genre == "hors_jeu");
        Evenement degagement = faits.Single(e => e.Genre == "degagement");
        Assert.Equal(("recue", "{\"equipe\":\"A\",\"numero\":10}"), (degagement.Issue, Champ(degagement, "touche_par")));
        Assert.Null(degagement.ChampPropre("vise"));

        Assert.DoesNotContain(Faits(Jouer(Depot.Racine, "s22")), e => e.Genre == "hors_jeu");
    }

    // ------------------------------------------------------------------ R4, R5, R66 : jeu effectif et périodes

    [Fact(DisplayName = "R4, R66 : la période s'arrête au pas où le ballon en jeu atteint « match.jeu_effectif_par_periode ». Réglé à 5 dans S24 : la passe en cours reçoit « sans_suite », puis « ballon_mort » (fin_de_periode), puis « fin_de_periode » (periode_1), au pas 5 ; aucune remise ne suit")]
    public void R4_FinDePeriodePendantUnePasse()
    {
        string racine = Depot.CopieDesDonnees();
        EcrireReglage(racine, "match.jeu_effectif_par_periode", "5");
        var lignes = Jouer(racine, "s24");
        Evenement[] faits = Faits(lignes);
        Assert.Equal(new[] { "passe", "ballon_mort", "fin_de_periode" }, faits.Select(e => e.Genre));
        Assert.Equal((1L, "sans_suite", "null", "5"), (faits[0].Pas, faits[0].Issue, Champ(faits[0], "touche_par"), Champ(faits[0], "pas_fin")));
        Assert.Equal((5L, (int?)null, (string?)null, "fin_de_periode", "null"), (faits[1].Pas, faits[1].Joueur, faits[1].Equipe, faits[1].Issue, Champ(faits[1], "equipe_remise")));
        Assert.Equal((5L, (int?)null, (string?)null, "periode_1"), (faits[2].Pas, faits[2].Joueur, faits[2].Equipe, faits[2].Issue));
        Assert.All(Trames(lignes).Skip(5), t => Assert.Equal("mort", EtatDuBallon(t)));
    }

    [Fact(DisplayName = "R4 : le temps passé ballon mort ne compte pas. Réglé à 30 dans S24 : 7 pas avant la touche, 50 pas d'arrêt, la période finit au pas 80, quand 30 trames « tenu » ou « libre » précèdent")]
    public void R4_LeBallonMortNeComptePas()
    {
        string racine = Depot.CopieDesDonnees();
        EcrireReglage(racine, "match.jeu_effectif_par_periode", "30");
        var lignes = Jouer(racine, "s24");
        Evenement fin = Faits(lignes).Single(e => e.Genre == "fin_de_periode");
        Assert.Equal(80L, fin.Pas);
        Assert.Equal(30, Trames(lignes).Take(80).Count(t => EtatDuBallon(t) is "tenu" or "libre"));
        // Le ballon est déjà mort à ce pas ? Non : il était tenu ; « ballon_mort » (fin_de_periode) précède donc « fin_de_periode ».
        Assert.Equal("fin_de_periode", Faits(lignes).Last(e => e.Genre == "ballon_mort").Issue);
    }

    [Fact(DisplayName = "R4, R61, R66 : la fin de période termine la conduite en cours (sa ligne avant « ballon_mort ») ; si le ballon est déjà mort à ce pas, seule « fin_de_periode » est écrite")]
    public void R4_FinDePeriode_ConduiteEtBallonDejaMort()
    {
        string racine = Essai("\"A\"", Tenu("A", 7), 30, Joueur("A", 7, "libre", "[55, 0]"));
        EcrireReglage(racine, "match.jeu_effectif_par_periode", "12");
        var decision = new DecisionDEssai((photo, j) => photo.Pas == 0 ? Rester(j, Vers("CONDUIRE", 1.0, 0.0)) : Rester(j));
        Evenement[] faits = Faits(Jouer(racine, "essai", 1, decision));
        Assert.Equal(new[] { "conduite", "ballon_mort", "fin_de_periode" }, faits.Select(e => e.Genre));
        Assert.Equal(("12", 12L), (Champ(faits[0], "pas_fin"), faits[1].Pas));

        // S24 : le ballon sort au pas 7, où le jeu effectif atteint 7.
        racine = Depot.CopieDesDonnees();
        EcrireReglage(racine, "match.jeu_effectif_par_periode", "7");
        faits = Faits(Jouer(racine, "s24"));
        Assert.Equal(new[] { "passe", "ballon_mort", "possession", "fin_de_periode" }, faits.Select(e => e.Genre));
        Assert.Equal(("touche", 7L), (faits[1].Issue, faits[3].Pas));
    }

    [Fact(DisplayName = "R5 : ouverture d'une période par la Physique : « debut_de_periode » avec le sens de chaque équipe et l'engagement (A puis B, côtés échangés), « possession » (remise, toujours écrite, perdue par personne), « remise_en_jeu » (coup_d_envoi) sans délai, par le joueur de champ le plus proche du centre")]
    public void R5_DebutDePeriode()
    {
        var donnees = new DonneesDuJeu(Depot.Racine);
        EntreeDuMatch entree = CommandeSituation.Entree(donnees, Moteur(), donnees.LireSituation("immobile"), 1);
        var physique = new PhysiqueDuPas(new LecteurDeReglages(entree.ReglagesMoteur));
        EtatDuMatch etat = MiseEnPlace.DepuisLeDepart(entree);

        foreach ((int periode, string engagement, string sens) in new[] { (1, "A", "{\"A\":1,\"B\":-1}"), (2, "B", "{\"A\":-1,\"B\":1}") })
        {
            etat.Pas = periode;
            IReadOnlyList<Evenement> e = physique.CommencerLaPeriode(etat, periode);
            Assert.Equal(new[] { "debut_de_periode", "possession", "remise_en_jeu" }, e.Select(x => x.Genre));
            Assert.Equal(($"periode_{periode}", (int?)null, (string?)null, sens, $"\"{engagement}\""), (e[0].Issue, e[0].Joueur, e[0].Equipe, Champ(e[0], "sens"), Champ(e[0], "engagement")));
            Assert.Equal((engagement, "remise", "null", (int?)null), (e[1].Equipe, e[1].Issue, Champ(e[1], "perdue_par"), e[1].Joueur));
            JoueurSurLeTerrain tireur = etat.Joueurs.Where(j => j.Equipe == engagement && !j.EstGardien).OrderBy(j => j.X * j.X + j.Y * j.Y).ThenBy(j => j.Numero).First();
            Assert.Equal((tireur.Numero, engagement, "jouee", "\"coup_d_envoi\""), (e[2].Joueur!.Value, e[2].Equipe, e[2].Issue, Champ(e[2], "sorte")));
            Assert.Equal((BallonSurLeTerrain.Tenu, tireur, engagement), (etat.Ballon.Etat, etat.Ballon.Porteur, etat.Possession));
            Assert.Equal(periode == 1 ? 1 : -1, physique.SensDe("A"));
            Assert.Equal(periode == 1 ? -1 : 1, physique.SensDe("B"));
            Assert.Equal(0L, physique.JeuEffectif);
            Assert.False(physique.PeriodeFinie);
        }
        Assert.Throws<ArgumentOutOfRangeException>(() => physique.CommencerLaPeriode(etat, 3));
    }

    [Fact(DisplayName = "R5 : sans joueur de champ pour engager (situation à effectif réduit), le coup d'envoi attend : le ballon reste mort au centre, aucune « remise_en_jeu »")]
    public void R5_DebutDePeriodeSansTireur()
    {
        string racine = Essai("null", "{ \"etat\": \"libre\", \"porteur\": null, \"position\": [20, 0], \"hauteur\": 0, \"vitesse\": [0, 0, 0], \"remise\": null }", 5, Joueur("B", 7, "fige", "[60, 0]"));
        var donnees = new DonneesDuJeu(racine);
        EntreeDuMatch entree = CommandeSituation.Entree(donnees, Moteur(), donnees.LireSituation("essai"), 1);
        var physique = new PhysiqueDuPas(new LecteurDeReglages(entree.ReglagesMoteur));
        EtatDuMatch etat = MiseEnPlace.DepuisLeDepart(entree);
        etat.Pas = 1;
        Assert.Equal(new[] { "debut_de_periode", "possession" }, physique.CommencerLaPeriode(etat, 1).Select(x => x.Genre));
        Assert.Equal((BallonSurLeTerrain.Mort, 0.0, 0.0), (etat.Ballon.Etat, etat.Ballon.X, etat.Ballon.Y));
    }

    // ------------------------------------------------------------------ réglages, empreintes

    [Theory(DisplayName = "1.4a, 1.4c1 : un réglage du ballon joué ou de la décision du porteur sans sens arrête la situation avant de jouer, en français")]
    [InlineData("pression.rayon", "0", "Le réglage « pression.rayon » du moteur agents a une valeur avec laquelle la physique ne peut pas calculer (elle vaut zéro). Attendu : un nombre plus grand que zéro : la pression se mesure")]
    [InlineData("controle.rayon", "-1", "Le réglage « controle.rayon » du moteur agents a une valeur avec laquelle la physique ne peut pas calculer (elle est négative). Attendu : un nombre positif ou nul")]
    [InlineData("remise.delai", "2.5", "Le réglage « remise.delai » du moteur agents a une valeur avec laquelle la physique ne peut pas calculer. Attendu : un nombre entier de pas, au moins 0")]
    [InlineData("match.jeu_effectif_par_periode", "0", "Attendu : un nombre entier de pas, au moins 1")]
    [InlineData("remise.allure", "1.5", "Attendu : une part entre 0 et 1 : c'est une allure")]
    // Tâche 1.4c1 : les réglages de la décision du porteur avec lesquels une règle diviserait par zéro, ou attendrait un demi-pas.
    [InlineData("decision.distance_pivot", "0", "Le réglage « decision.distance_pivot » du moteur agents a une valeur avec laquelle la décision des joueurs ne peut pas calculer. Attendu : un nombre plus grand que zéro : le bonus de longueur d'une passe divise par cette distance")]
    [InlineData("decision.periode", "0", "Le réglage « decision.periode » du moteur agents a une valeur avec laquelle la décision des joueurs ne peut pas calculer. Attendu : un nombre entier de pas, au moins 1")]
    [InlineData("gardien_provisoire.delai_relance", "2.5", "Attendu : un nombre entier de pas, au moins 0")]
    [InlineData("tir.angle_plein", "0", "Attendu : un nombre plus grand que zéro : la perte d'angle d'un tir divise par cet angle")]
    public void ReglageSansSens(string nom, string valeur, string attendu)
    {
        string racine = Depot.CopieDesDonnees();
        EcrireReglage(racine, nom, valeur);
        var r = Lancer(racine, "situation", "s22", "--graine", "1", "--sans-ouvrir");
        Assert.Equal(1, r.Code);
        Assert.Contains(attendu, r.Erreurs);
        Assert.Contains("Corrige la valeur dans donnees/reglages/agents.json, puis relance.", r.Erreurs);
        Assert.DoesNotContain("   at ", r.Erreurs);
    }

    [Theory(DisplayName = "R2 : chaque situation de la tâche 1.4a, jouée deux fois avec la graine 1, donne la même empreinte, celle du LISEZMOI ; depuis la tâche 1.4c1, toutes ont une suite jouée (décision du porteur, contrôles) : une autre graine donne une autre empreinte")]
    [InlineData("s03-b", "7861.37bd.ff70", true)]
    [InlineData("s22", "1fdf.2ef5.4c03", true)]
    [InlineData("s23", "78ba.6808.0b2b", true)]
    [InlineData("s24", "5598.8519.0786", true)]
    [InlineData("s25-passe", "5519.5639.7cab", true)]
    [InlineData("s26", "a627.954c.144f", true)]
    public void EmpreintesDesSituations(string situation, string empreinte, bool tirage)
    {
        string Empreinte(long graine) => ((Fin)Jouer(Depot.Racine, situation, graine)[^1]).Empreinte;
        Assert.Equal(empreinte, Empreinte(1));
        Assert.Equal(empreinte, Empreinte(1));
        if (tirage) Assert.NotEqual(empreinte, Empreinte(2));
        else Assert.Equal(empreinte, Empreinte(2));
    }

    // ------------------------------------------------------------------ fin d'une situation (Conventions communes, R66)

    [Theory(DisplayName = "Fin de situation : chacune des 55 situations du dépôt se ferme comme une période au dernier pas de sa durée, et nulle part ailleurs : « ballon_mort » (fin_de_periode, remise à personne) puis « fin_de_periode » (periode_1) ; seule « fin_de_periode » si le ballon est déjà mort ou s'il n'y a pas de ballon ; dernière trame : ballon mort ; empreinte du LISEZMOI")]
    [InlineData("immobile", "b30e.835c.11d7")]
    [InlineData("s01-cible-dehors", "6d3c.c992.8086")]
    [InlineData("s01-vitesse-90", "179a.f6da.2db1")]
    [InlineData("s01", "9f24.376f.ae93")]
    [InlineData("s02", "4c65.01ef.26c8")]
    [InlineData("s03-b", "7861.37bd.ff70")]
    [InlineData("s03", "54f7.60e6.29ef")]
    [InlineData("s04", "b647.47f3.09f9")]
    [InlineData("s05-hauteur-1", "f4ac.ff2c.934e")]
    [InlineData("s05-hauteur-5", "04c3.dcca.db2f")]
    [InlineData("s05-ligne-1", "8c2c.3ddd.d4e9")]
    [InlineData("s05-ligne-5", "5a6b.c610.d931")]
    [InlineData("s06-compacite-1", "3a11.6bc0.c395")]
    [InlineData("s06-compacite-5", "283e.b727.b0aa")]
    [InlineData("s07-largeur-1", "9ea9.3a7a.8412")]
    [InlineData("s07-largeur-5", "275e.efc0.e873")]
    [InlineData("s08", "a0b8.733a.3fb3")]
    [InlineData("s09-rayon-1", "3a04.9c00.4e18")]
    [InlineData("s09-rayon-5", "f7dc.649d.482c")]
    [InlineData("s10-rigueur-1", "874d.6bef.431f")]
    [InlineData("s10-rigueur-5", "b070.8a46.8d99")]
    [InlineData("s22", "1fdf.2ef5.4c03")]
    [InlineData("s23", "78ba.6808.0b2b")]
    [InlineData("s24", "5598.8519.0786")]
    [InlineData("s25-passe", "5519.5639.7cab")]
    [InlineData("s26", "a627.954c.144f")]
    [InlineData("s36", "caf3.e906.4e34")]
    // Tâche 1.4b : le tir et le gardien provisoire.
    [InlineData("s16", "910a.1cea.f266")]
    [InlineData("s17", "6c79.4158.8644")]
    [InlineData("s25", "75b9.3799.89c5")]
    [InlineData("s27", "43e7.b75b.1a5b")]
    [InlineData("s28", "7369.afcd.5a82")]
    [InlineData("s42", "b460.0eb1.417a")]
    [InlineData("s42-arret", "5cff.8f5a.66f4")]
    [InlineData("s42-non-cadre", "c30f.8ff4.9222")]
    [InlineData("s42-pression", "e93a.9d36.dc5f")]
    // Tâche 1.4c1 : la décision du porteur.
    [InlineData("s11", "c22f.7004.26a6")]
    [InlineData("s12-qualite-10", "358d.0e60.df5d")]
    [InlineData("s12-qualite-90", "cc33.81a1.d1cb")]
    [InlineData("s13-risque-1", "7e62.2775.8536")]
    [InlineData("s13-risque-5", "4323.c826.f7c8")]
    [InlineData("s14-courte", "d96e.93a7.9fee")]
    [InlineData("s14-longue", "543e.1fa7.6367")]
    [InlineData("s15-vision-10", "5056.f3f5.e8f0")]
    [InlineData("s15-vision-90", "c68a.c1e1.9009")]
    [InlineData("s18-tirs-de-loin-1", "65e3.96ca.b130")]
    [InlineData("s18-tirs-de-loin-5", "11c1.5297.a747")]
    [InlineData("s19-centre-1", "8411.3c7b.4c31")]
    [InlineData("s19-centre-5", "c263.7bcb.715a")]
    [InlineData("s20-adversaire", "57b0.378e.1fa1")]
    [InlineData("s20", "9611.0115.1b79")]
    [InlineData("s21-un-adversaire", "3568.5d27.24b7")]
    [InlineData("s21", "e520.30f5.faa0")]
    [InlineData("s40", "35e1.b94f.50b5")]
    [InlineData("s41", "e3df.3069.1913")]
    public void FinDeSituation_ToutesLesSituations(string situation, string empreinte)
    {
        var lignes = Jouer(Depot.Racine, situation);
        Fin fin = (Fin)lignes[^1];
        Trame[] t = Trames(lignes);
        Evenement[] tous = lignes.OfType<Evenement>().ToArray();

        // La dernière ligne avant la dernière trame est « fin_de_periode », au dernier pas ; il n'y en a pas d'autre.
        Assert.IsType<Trame>(lignes[^2]);
        Evenement fermeture = Assert.IsType<Evenement>(lignes[^3]);
        Assert.Equal(("fin_de_periode", fin.Pas, "periode_1", (int?)null, (string?)null), (fermeture.Genre, fermeture.Pas, fermeture.Issue, fermeture.Joueur, fermeture.Equipe));
        Assert.Single(tous, e => e.Genre == "fin_de_periode");

        string avant = EtatDuBallon(t[^2]);
        Evenement[] morts = tous.Where(e => e.Genre == "ballon_mort" && e.Issue == "fin_de_periode").ToArray();
        if (avant is "absent" or "mort")
        {
            // Rien ne peut mourir : aucune ligne « ballon_mort » de fermeture, et le ballon reste ce qu'il était.
            Assert.Empty(morts);
            Assert.Equal(avant, EtatDuBallon(t[^1]));
        }
        else
        {
            Evenement mort = Assert.Single(morts);
            Assert.Same(mort, lignes[^4]);
            Assert.Equal((fin.Pas, (int?)null, "null", t[^1].Ballon.Position), (mort.Pas, mort.Joueur, Champ(mort, "equipe_remise"), mort.Position!.Value));
            Assert.Equal("mort", EtatDuBallon(t[^1]));
        }
        Assert.Equal(empreinte, fin.Empreinte);
    }

    [Fact(DisplayName = "Fin de situation : le dépôt a 55 situations, toutes dans le test de fermeture ci-dessus")]
    public void FinDeSituation_AucuneSituationOubliee()
    {
        string[] duTest = typeof(TestsDuBallonJoue).GetMethod(nameof(FinDeSituation_ToutesLesSituations))!
            .GetCustomAttributesData().Where(a => a.AttributeType == typeof(InlineDataAttribute))
            .Select(a => (string)((IEnumerable<System.Reflection.CustomAttributeTypedArgument>)a.ConstructorArguments[0].Value!).First().Value!).OrderBy(n => n, StringComparer.Ordinal).ToArray();
        Assert.Equal(55, duTest.Length);
        Assert.Equal(new DonneesDuJeu(Depot.Racine).Situations().OrderBy(n => n, StringComparer.Ordinal), duTest);
    }

    [Fact(DisplayName = "Fin de situation, R66 : une passe encore en route au dernier pas reçoit l'issue « sans_suite » (pas_fin = le dernier pas), puis « ballon_mort », puis « fin_de_periode » ; le ballon s'arrête là où il était")]
    public void FinDeSituation_PasseEnCours()
    {
        string racine = Essai("\"A\"", Tenu("A", 7), 5, Joueur("A", 7, "force_puis_fige", "[50, 0]", geste: Passe("[80, 0]", "null", "sol")));
        var lignes = Jouer(racine, "essai");
        Evenement[] e = lignes.OfType<Evenement>().ToArray();
        Assert.Equal(new[] { "passe", "ballon_mort", "fin_de_periode" }, e.Select(x => x.Genre));
        Assert.Equal((1L, 7, "sans_suite", "5", "null"), (e[0].Pas, e[0].Joueur!.Value, e[0].Issue, Champ(e[0], "pas_fin"), Champ(e[0], "touche_par")));
        Assert.Equal((5L, "fin_de_periode", 5L, "periode_1"), (e[1].Pas, e[1].Issue, e[2].Pas, e[2].Issue));
        Trame[] t = Trames(lignes);
        Assert.Equal("libre", EtatDuBallon(t[4]));
        Assert.Equal("mort", EtatDuBallon(t[5]));
        // Le ballon a encore roulé pendant le dernier pas, puis il est mort sur place : sa position est celle de la ligne « ballon_mort ».
        Assert.True(t[5].Ballon.Position.X > t[4].Ballon.Position.X);
        Assert.Equal(t[5].Ballon.Position, e[1].Position!.Value);
        Assert.Equal(Valeur.Point(t[5].Ballon.Position).EnJson(), Champ(e[0], "arrivee"));
    }

    [Fact(DisplayName = "Fin de situation, R61, R66 : une conduite en cours au dernier pas se termine et écrit sa ligne « conduite » (pas_fin = le dernier pas, arrivée = le lieu du porteur), avant « ballon_mort » et « fin_de_periode » (ce qu'on lira en S15, S18, S20)")]
    public void FinDeSituation_ConduiteEnCours()
    {
        string racine = Essai("\"A\"", Tenu("A", 7), 8, Joueur("A", 7, "libre", "[55, 0]"));
        var decision = new DecisionDEssai((photo, j) => photo.Pas == 0 ? Rester(j, Vers("CONDUIRE", 1.0, 0.0)) : Rester(j));
        var lignes = Jouer(racine, "essai", 1, decision);
        Evenement[] e = lignes.OfType<Evenement>().ToArray();
        Assert.Equal(new[] { "conduite", "ballon_mort", "fin_de_periode" }, e.Select(x => x.Genre));
        Trame[] t = Trames(lignes);
        Assert.Equal((1L, 7, "terminee", "8", Valeur.Point(J(t[8], "A", 7).Position).EnJson()), (e[0].Pas, e[0].Joueur!.Value, e[0].Issue, Champ(e[0], "pas_fin"), Champ(e[0], "arrivee")));
        Assert.True(J(t[8], "A", 7).Position.X > 250);
        Assert.Equal((8L, 8L), (e[1].Pas, e[2].Pas));
        Assert.Equal(("tenu", "mort"), (EtatDuBallon(t[7]), EtatDuBallon(t[8])));
    }

    [Fact(DisplayName = "Fin de situation, R66 : si le ballon est déjà mort au dernier pas (sorti en touche, personne pour la remettre), seule « fin_de_periode » est écrite, et le ballon ne bouge pas")]
    public void FinDeSituation_BallonDejaMort()
    {
        string racine = Depot.CopieDesDonnees();
        Depot.Remplacer(racine, "donnees/situations/s02.json", "\"vitesse\": [12, 0, 0]", "\"vitesse\": [0, 12, 0]");
        var lignes = Jouer(racine, "s02");
        Evenement[] e = lignes.OfType<Evenement>().ToArray();
        Assert.Equal(new[] { "ballon_mort", "fin_de_periode" }, e.Select(x => x.Genre));
        Assert.Equal(("touche", "periode_1", 100L), (e[0].Issue, e[1].Issue, e[1].Pas));
        Assert.True(e[0].Pas < 100);
        Trame[] t = Trames(lignes);
        Assert.Equal(("mort", "mort", t[99].Ballon.Position), (EtatDuBallon(t[99]), EtatDuBallon(t[100]), t[100].Ballon.Position));
    }

    [Fact(DisplayName = "Fin de situation, R4 : une période déjà finie par le jeu effectif ne se ferme pas une seconde fois au dernier pas ; et la Physique appelée sans dire « dernier pas » ne ferme rien")]
    public void FinDeSituation_PasDeuxFois()
    {
        string racine = Essai("\"A\"", Tenu("A", 7), 30, Joueur("A", 7, "fige", "[55, 0]"));
        EcrireReglage(racine, "match.jeu_effectif_par_periode", "12");
        Evenement[] e = Jouer(racine, "essai").OfType<Evenement>().ToArray();
        Assert.Equal(new[] { ("ballon_mort", 12L), ("fin_de_periode", 12L) }, e.Select(x => (x.Genre, x.Pas)));

        // La Physique seule, sans la boucle : dix pas sans l'indication, aucun événement ; avec elle, la fermeture.
        var donnees = new DonneesDuJeu(Depot.Racine);
        EntreeDuMatch entree = CommandeSituation.Entree(donnees, Moteur(), donnees.LireSituation("immobile"), 1);
        var physique = new PhysiqueDuPas(new LecteurDeReglages(entree.ReglagesMoteur));
        EtatDuMatch etat = MiseEnPlace.DepuisLeDepart(entree);
        Hasard flux = Hasard.Flux(1, MoteurAgents.FluxPhysique), arbitre = Hasard.Flux(1, MoteurAgents.FluxArbitre);
        Intention[] rien = etat.Joueurs.Select(j => new Intention(new Deplacement(j.X, j.Y, 0.0, null), null)).ToArray();
        for (long pas = 1; pas <= 10; pas++)
        {
            PhotoDeLInstant photo = etat.Photographier();
            etat.Pas = pas;
            Assert.Empty(physique.Appliquer(etat, photo, rien, flux, arbitre));
        }
        Assert.False(physique.PeriodeFinie);
        PhotoDeLInstant derniere = etat.Photographier();
        etat.Pas = 11;
        Assert.Equal(new[] { "ballon_mort", "fin_de_periode" }, physique.Appliquer(etat, derniere, rien, flux, arbitre, dernierPasDeLaSituation: true).Select(x => x.Genre));
        Assert.True(physique.PeriodeFinie);
        Assert.Equal(BallonSurLeTerrain.Mort, etat.Ballon.Etat);
    }
}
