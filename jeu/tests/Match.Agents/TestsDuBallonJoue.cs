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
/// valeur est une chance (0,83 ; 0,70 ; 0,69), le test compte sur 200 graines et accepte trois écarts
/// types autour de la chance annoncée ; le compte exact mesuré est écrit dans le rapport de la tâche.
/// </summary>
public partial class TestsDuBallonJoue
{
    private static MoteurAgents Moteur(IDecision? decision = null) => new(Moteurs.ReglagesTactiquesNonLus, decision);

    /// <summary>« ligneDAvant » (tâche 2.2f) : le porteur lit la ligne de passe à l'ancienne, en mètres, pour retrouver un journal d'avant la tâche.</summary>
    /// « controleDAvant » (tâche 2.2g) : le contrôle se joue comme avant la tâche (Depot.ControleDAvant), pour la même raison.
    /// « tirages » (tâche 2.2g) : U et z imposés au premier contrôle avec tirage (MoteurAgents.TiragesDuPremierControle).
    /// « viseDAvant » (tâche 2.2h) : le partenaire visé attend sa réaction comme les autres (MoteurAgents.ReceveurViseALAncienne),
    /// pour retrouver un journal d'avant la tâche, ou pour un test qui éprouve autre chose que le départ du visé.
    private static List<LigneDuJournal> Jouer(string racine, string situation, long graine = 1, IDecision? decision = null, bool ligneDAvant = false,
        bool controleDAvant = false, (double U, double Z)? tirages = null, bool viseDAvant = false)
    {
        var donnees = new DonneesDuJeu(racine);
        EntreeDuMatch entree = CommandeSituation.Entree(donnees, Moteur(), donnees.LireSituation(situation), graine);
        MoteurAgents moteur = new(Moteurs.ReglagesTactiquesNonLus, decision)
        {
            LigneDePasseALAncienne = ligneDAvant, ControleALAncienne = controleDAvant ? Depot.ControleDAvant : null, TiragesDuPremierControle = tirages, ReceveurViseALAncienne = viseDAvant,
            // Tâche 2.3c : un comportement « d'avant » date aussi d'avant le tacle et le dribble.
            SansTacleNiDribble = ligneDAvant || controleDAvant || viseDAvant,
        };
        return JournalDuMatch.Jouer(moteur, entree).Select(l => l.Ligne).ToList();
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

    /// <summary>
    /// Tâche 2.2b : met « serrage_marquage » au cran 1 (k = 0, pas de marquage, R78) dans toute une tactique de la copie.
    /// Pour les tests qui éprouvent une autre règle sur des joueurs immobiles : le marquage les déplacerait.
    /// </summary>
    private static string SansMarquage(string racine, string tactique = "base-442-rayon-1")
    {
        Depot.Remplacer(racine, $"donnees/tactiques/{tactique}.json", "\"serrage_marquage\": 3", "\"serrage_marquage\": 1");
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

    [Theory(DisplayName = "R51, R52 : passe au sol de 20 m, tirages imposés. Sans erreur : 15,38 m/s droit devant (vitesse de frappe récrite le 2026-12-11 ; 14,28 avant). Tirages (+3 ; −2) : 6 degrés à gauche et 10 % moins vite. Tirages (+1 ; +1) avec un adversaire à 2 m (pression 0,5, E = 1,5) : 3 degrés et 7,5 % plus vite")]
    // Calculé à la main d'après R12 et R52 (frappe 15,3819 m/s, calculs/ballon.py). Sans erreur : r = 5,1443 m/s², 1,5125 m au premier pas.
    [InlineData("\"sans_erreur\"", "null", false, -99, 0)]
    // 13,8437 m/s, 6 degrés : 1,3620 m, soit (1,3545 ; 0,1424).
    [InlineData("\"imposee\"", "[3, -2]", false, -115, 14)]
    // 16,1510 m/s, 2 degrés : 1,5876 m, soit (1,5867 ; 0,0554).
    [InlineData("\"imposee\"", "[1, 1]", false, -91, 6)]
    // 16,5355 m/s, 3 degrés : 1,6252 m, soit (1,6230 ; 0,0851).
    [InlineData("\"imposee\"", "[1, 1]", true, -88, 9)]
    public void R52_PasseAuSol(string erreur, string tirages, bool pression, long x, long y)
    {
        var joueurs = new List<string> { Joueur("A", 7, "force_puis_fige", "[50, 0]", geste: Passe("[70, 0]", "null", "sol", erreur: erreur, tirages: tirages)) };
        // Figé en (50 ; 2), à 2 m du passeur : 1 − 2 / 4 = 0,5 de pression (R35).
        if (pression) joueurs.Add(Joueur("B", 4, "fige", "[50, 2]"));
        Trame[] t = Trames(Jouer(Essai("\"A\"", Tenu("A", 7), 5, joueurs.ToArray()), "essai"));
        // Premier segment (R12) : 0,1 s × (v + v') / 2, avec v' = v − 0,1 × r(v). Un tirage z1 positif envoie le ballon à gauche du passeur : y positif dans le journal.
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

    [Fact(DisplayName = "R53, R57, R60 : un centre est lobé vers Z ; sans partenaire visé, le partenaire de champ au plus petit temps d'accès va au point de chute ; A9, à 6 m, attaque le ballon et le contrôle au pas 18 (« recue ») ; la ligne « centre » n'a pas de champ « vise » et sa remise vaut « non »")]
    public void R53_Centre()
    {
        string geste = "{ \"nom\": \"CENTRER\", \"parametres\": { \"point_vise\": [96, 0] }, \"erreur\": \"sans_erreur\", \"tirages\": null }";
        // A9 est à 6 m de Z, sa mise en place d'origine (rapproché à 2 m pendant la tâche 2.1c, où il freinait
        // toujours et manquait le ballon). Depuis la tâche 2.1d (R57, variante du 2026-12-11), il estime arriver
        // après le ballon et l'attaque sans freiner : il le contrôle au pas 18, comme avant la tâche 2.1c
        // (chute_lobee-sortie.txt, section 4.2). Le détail de sa course : « R57_CeQueCouteLeFreinage ».
        // Tâche 2.2e : ce test éprouve le centre et le choix du joueur au plus petit temps d'accès, pas la réaction ; il garde
        // la réaction d'avant (0,3 s à anticipation 50), d'où ses chiffres (chute_lobee-sortie.txt, section 4.2).
        var lignes = Jouer(AvecLaReactionDAvant(Essai("\"A\"", Tenu("A", 6), 40,
            Joueur("A", 6, "force_puis_fige", "[95, 25]", geste: geste), Joueur("A", 9, "libre", poste: "[90, 0]"), Joueur("A", 10, "libre", poste: "[80, 10]"))), "essai");
        Evenement controle = Faits(lignes).First(e => e.Genre == "controle");
        Assert.Equal((18L, 9, "A"), (controle.Pas, controle.Joueur!.Value, controle.Equipe));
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

    [Fact(DisplayName = "S03 (b), R59 (tâche 2.2g) : le ballon lobé est pris à 15 m/s, à 0,63 m du sol : chance de rater écrite 0,0313 (0,005 × 5 × 1,25 ; 0,17 avant la tâche), cause « hauteur », receveur visé, sans surprise ; aucun compte de réussites")]
    public void S03b_ChanceDeControle()
    {
        Evenement controle = Faits(Jouer(Depot.Racine, "s03-b")).First(e => e.Genre == "controle");
        Assert.Equal(("true", "15.00", "0.63", "0.0000", "0.0000", "0.0313", "\"hauteur\""),
            (Champ(controle, "vise"), Champ(controle, "vitesse"), Champ(controle, "hauteur"), Champ(controle, "pression"), Champ(controle, "surprise"), Champ(controle, "chance_rate"), Champ(controle, "cause")));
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

    [Theory(DisplayName = "S22, R57, R60, R17, R59 [9] : B6 coupe la passe vers u = 61,0 (11,0 m du départ ; son point d'accès, un mètre plus loin, est en u = 61,97 comme le calcule ballon.py) au pas 9 ; lignes « controle » (nature interception) puis « passe » (interceptee ou contree) ; quand le contrôle réussit, « possession », issue interception, perdue par le 7 ; posé après sa réaction, B6 n'est plus puni (surprise 0, chance de rater sous 0,05) ; raté imposé : le ballon reste à sa portée")]
    [InlineData(false)]
    [InlineData(true)]
    public void S22_Interception(bool imposer)
    {
        // Tâche 2.2e : ce test éprouve la coupe de la passe (R60, R17) avec la réaction d'avant (B6, anticipation 90 : 0,06 s,
        // 1 pas). À la réaction de 2.2e (0,62 s, 7 pas), B6 ne coupe plus au pas 9 : voir TempsDeReaction_S22.
        string racine = ReactionDAvant.Value;
        int reussis = 0, rates = 0;
        for (long graine = 1; graine <= (imposer ? 1 : 20); graine++)
        {
            // Tâche 2.2h : et avec le visé d'avant (A10 attend sa réaction, « placement » au pas 3, « reception » au pas 4).
            var lignes = Jouer(racine, "s22", graine, tirages: imposer ? (0.9999, 0.0) : null, viseDAvant: true);
            Evenement[] faits = Faits(lignes);
            Assert.Equal(("controle", 9L, 6, "B", "\"interception\""), (faits[0].Genre, faits[0].Pas, faits[0].Joueur!.Value, faits[0].Equipe, Champ(faits[0], "nature")));
            Evenement passe = faits[1];
            Assert.Equal(("passe", 1L, 7, "A"), (passe.Genre, passe.Pas, passe.Joueur!.Value, passe.Equipe));
            // u = 61,07 : x = 8,57 dans le journal (8,53 avant la tâche 2.1e, où B6 arrivait lancé ; 8,76 avant le 2026-12-11).
            Assert.Equal("[8.57,0.00]", Champ(passe, "arrivee"));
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
                // R59 (tâche 2.2g) : raté, le ballon reste libre au point du contact, à « controle.rayon » de B6 au plus (2 m
                // avant) ; la possession reste à A tant que personne ne le tient (R17).
                rates++;
                Trame t = Trames(lignes)[9];
                Assert.Equal("libre", EtatDuBallon(t));
                Assert.InRange(Ecart(t.Ballon.Position, J(t, "B", 6).Position), 0.0, 1.01);
                Assert.DoesNotContain(faits, e => e.Genre == "possession" && e.Pas == 9);
            }
            // R59 [9], « le défenseur posé n'est plus puni » : B6 touche après sa réaction : aucune surprise, chance de rater sous 0,05.
            Assert.Equal("0.0000", Champ(faits[0], "surprise"));
            Assert.True(faits[0].ChampPropre("chance_rate")!.EnReel() < 0.05, $"graine {graine} : chance de rater {Champ(faits[0], "chance_rate")}");
            // Le motif de B6 pendant sa course, et sa réaction (0,06 s) : il part dès le pas 2.
            Assert.Equal("\"interception\"", Motif(Trames(lignes)[2], "B", 6));
            Assert.Equal("\"reception\"", Motif(Trames(lignes)[4], "A", 10));
            Assert.Equal("\"placement\"", Motif(Trames(lignes)[3], "A", 10));
        }
        // Tâche 2.2g : plus de fourchette (l'ancienne chance, 0,70, punissait tout ballon venu d'un adversaire). Les deux
        // branches ci-dessus sont jouées : le raté est imposé une fois (U = 0,9999 contre une chance de rater de 0,005).
        if (imposer) Assert.Equal((0, 1), (reussis, rates));
        else Assert.True(reussis >= 1, "aucun contrôle réussi sur 20 graines");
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

    // ------------------------------------------------------------------ R57, tâche 2.1c : on freine pour attendre un ballon en l'air

    /// <summary>
    /// Joue la situation « essai » et rend, avec le journal, l'état EXACT d'un joueur après chaque pas : la
    /// trame n'écrit que des centimètres, alors que la photo donnée à la Décision du pas p + 1 (elle porte le
    /// numéro p, celui du dernier pas joué) donne la position et la vitesse d'après le pas p, sans arrondi. « decision » dit ce que tente le joueur suivi ; la course
    /// au ballon (R57) remplace ensuite son déplacement, comme en match.
    /// </summary>
    private static (List<LigneDuJournal> Lignes, SortedDictionary<long, JoueurVu> Apres) JouerEnSuivant(
        string racine, string equipe, int numero, long graine = 1, Func<PhotoDeLInstant, JoueurVu, Intention>? decision = null, bool viseDAvant = false)
    {
        var apres = new SortedDictionary<long, JoueurVu>();
        var lignes = Jouer(racine, "essai", graine, new DecisionDEssai((photo, j) =>
        {
            apres[photo.Pas] = photo.Joueurs.Single(v => v.Equipe == equipe && v.Numero == numero);
            return decision?.Invoke(photo, j) ?? Rester(j);
        }), viseDAvant: viseDAvant);
        return (lignes, apres);
    }

    /// <summary>
    /// « Posé » sur le point de chute : à moins d'un milliardième de mètre, et non à l'égalité exacte. Le point de
    /// chute est recalculé à chaque pas (R57) et son dernier chiffre bouge par arrondi (mesuré à la tâche 2.1c :
    /// 7 millionièmes de milliardième de mètre) ; le joueur posé le suit. Voir « R57_PointDeChuteRecalcule ».
    /// </summary>
    private const double UnMilliardieme = 1e-9;

    private static string AvecVitesse(string joueur, string vitesse) => joueur.Replace("\"vitesse\": [0, 0]", $"\"vitesse\": {vitesse}");

    /// <summary>
    /// La section 1 de specs/moteur-de-match/calculs/chute_lobee-sortie.txt, tableau « Règle CORRIGÉE (freinage
    /// de R8) », recopié en entier : pas, distance au point de chute (mm), vitesse (mm/s).
    /// </summary>
    private static readonly (int Pas, int DistanceMm, int VitesseMm)[] ChuteLobeeSection1 =
    {
        (0, 2693, 0), (1, 2693, 0), (2, 2693, 0), (3, 2693, 0), (4, 2643, 500), (5, 2544, 986), (6, 2398, 1458), (7, 2207, 1916),
        (8, 1971, 2361), (9, 1691, 2794), (10, 1370, 3214), (11, 1008, 3622), (12, 686, 3215), (13, 425, 2615), (14, 223, 2015),
        (15, 82, 1415), (16, 0, 815), (17, 0, 0), (18, 0, 0), (19, 0, 0), (20, 0, 0), (21, 0, 0), (22, 0, 0), (23, 0, 0), (24, 0, 0),
        (25, 0, 0), (26, 0, 0), (27, 0, 0), (28, 0, 0), (29, 0, 0), (30, 0, 0), (31, 0, 0), (32, 0, 0), (33, 0, 0), (34, 0, 0),
        (35, 0, 0), (36, 0, 0), (37, 0, 0), (38, 0, 0), (39, 0, 0), (40, 0, 0),
    };

    /// <summary>A7 en (57,5 ; 0) fait une passe lobée sans erreur vers (102,5 ; 0), A10 visé, parti de (100 ; 1) à l'arrêt : la mise en place de chute_lobee.py, section 1.</summary>
    /// <summary>Tâche 2.2e : avec la réaction d'avant (0,3 s), celle des valeurs de chute_lobee-sortie.txt, section 1 : ces tests éprouvent le freinage.</summary>
    private static string EssaiDeChuteLobee() => AvecLaReactionDAvant(Essai("\"A\"", Tenu("A", 7), 41,
        Joueur("A", 7, "force_puis_fige", "[57.5, 0]", geste: Passe("[102.5, 0]", "10", "lobee")), Joueur("A", 10, "libre", "[100, 1]")));

    [Fact(DisplayName = "R57 (précision du 2026-12-11, tâche 2.1c) contre chute_lobee.py, section 1, pas par pas : A10 part au pas 4 vers le point de chute (102,5 ; 0) ; pas 11 : à 1,008 m, 3,622 m/s ; pas 12 : 0,686 m, 3,215 m/s (il freine) ; pas 15 : 0,082 m, 1,415 m/s ; posé au pas 16, à l'arrêt au pas 17 ; il ne dépasse jamais le point")]
    public void R57_OnFreinePourAttendreUnBallonEnLAir()
    {
        // Tâche 2.2h : visé d'avant (A10 part au pas 4, comme le programme le compte) ; le test éprouve le freinage, pas le départ.
        (List<LigneDuJournal> lignes, SortedDictionary<long, JoueurVu> apres) = JouerEnSuivant(EssaiDeChuteLobee(), "A", 10, viseDAvant: true);
        // Dans le repère du journal (origine au centre, y = −v) : départ (47,5 ; −1), point de chute (50 ; 0).
        const double chuteX = 50.0, chuteY = 0.0;
        double longueur = Math.Sqrt(2.5 * 2.5 + 1.0);
        Evenement controle = Faits(lignes).First(e => e.Genre == "controle");
        Assert.True(controle.Pas >= 29, $"Le premier contrôle est au pas {controle.Pas} : A10 doit avoir attendu le ballon.");

        // Jusqu'au pas d'avant le contrôle, toutes les lignes du programme, au millimètre et au millimètre par seconde.
        foreach ((int pas, int distanceMm, int vitesseMm) in ChuteLobeeSection1.Where(l => l.Pas < controle.Pas))
        {
            JoueurVu j = apres[pas];
            double distance = Math.Sqrt((j.X - chuteX) * (j.X - chuteX) + (j.Y - chuteY) * (j.Y - chuteY));
            double vitesse = Math.Sqrt(j.Vx * j.Vx + j.Vy * j.Vy);
            Assert.True(Math.Abs(distance * 1000.0 - distanceMm) <= 0.5001, $"Pas {pas} : A10 est à {distance:F6} m du point de chute, chute_lobee.py écrit {distanceMm} mm.");
            Assert.True(Math.Abs(vitesse * 1000.0 - vitesseMm) <= 0.5001, $"Pas {pas} : A10 va à {vitesse:F6} m/s, chute_lobee.py écrit {vitesseMm} mm/s.");
            // Il ne dépasse jamais le point : son avance le long de la droite départ-chute ne passe pas la longueur.
            double avance = ((j.X - 47.5) * 2.5 + (j.Y + 1.0) * 1.0) / longueur;
            Assert.True(avance <= longueur + 1e-9, $"Pas {pas} : A10 a dépassé le point de chute de {avance - longueur:E3} m.");
            if (pas >= 16) Assert.True(distance <= UnMilliardieme, $"Pas {pas} : A10 n'est pas posé sur le point de chute ({distance:E3} m).");
            if (pas >= 17) Assert.True(vitesse <= UnMilliardieme, $"Pas {pas} : A10 n'est pas à l'arrêt ({vitesse:E3} m/s).");
        }

        // Ce qu'on lit dans la page : réaction de 0,3 s (motif « placement » aux pas 1 à 3, « reception » ensuite),
        // posé en (50,00 ; 0,00) au pas 16.
        Trame[] t = Trames(lignes);
        Assert.Equal("\"placement\"", Motif(t[3], "A", 10));
        Assert.Equal(new PointCm(4750, -100), J(t[3], "A", 10).Position);
        Assert.Equal("\"reception\"", Motif(t[4], "A", 10));
        Assert.NotEqual(new PointCm(4750, -100), J(t[4], "A", 10).Position);
        Assert.NotEqual(new PointCm(5000, 0), J(t[15], "A", 10).Position);
        for (int k = 16; k < controle.Pas; k++) Assert.Equal(new PointCm(5000, 0), J(t[k], "A", 10).Position);
    }

    [Fact(DisplayName = "R57 (tâche 2.1c) : posé sur le point de chute, A10 n'en bouge plus jusqu'au pas 40, ballon contrôlé compris (graines où le contrôle réussit, parmi les vingt premières), et il attend le ballon sur toutes : contrôle de A10 au pas 30, sur le point")]
    public void R57_PoseSurLePointDeChuteIlNEnBougePlus()
    {
        string racine = EssaiDeChuteLobee();
        int reussis = 0;
        for (long graine = 1; graine <= 20; graine++)
        {
            (List<LigneDuJournal> lignes, SortedDictionary<long, JoueurVu> apres) = JouerEnSuivant(racine, "A", 10, graine);
            Evenement controle = Faits(lignes).First(e => e.Genre == "controle");
            Assert.Equal((30L, 10, "A"), (controle.Pas, controle.Joueur!.Value, controle.Equipe));
            long dernier = controle.Issue == "reussi" ? 40 : controle.Pas - 1;
            if (controle.Issue == "reussi") reussis++;
            for (long pas = 17; pas <= dernier; pas++)
            {
                JoueurVu j = apres[pas];
                Assert.True(Math.Abs(j.X - 50.0) <= UnMilliardieme && Math.Abs(j.Y) <= UnMilliardieme && Math.Abs(j.Vx) <= UnMilliardieme && Math.Abs(j.Vy) <= UnMilliardieme,
                    FormattableString.Invariant($"Graine {graine}, pas {pas} : A10 est en ({j.X:R} ; {j.Y:R}), vitesse ({j.Vx:R} ; {j.Vy:R})."));
            }
        }
        Assert.True(reussis >= 10, $"Le contrôle n'a réussi que sur {reussis} graines sur 20 : le test ne regarde plus assez de courses jusqu'au pas 40.");
    }

    [Fact(DisplayName = "R57 (tâche 2.1c), point à surveiller : le point de chute est recalculé à chaque pas et son dernier chiffre bouge par arrondi ; le joueur posé le suit par des pas de moins d'un millième de milliardième de mètre (1e-12 m), jamais visibles : sa position écrite dans les trames est la même, au centimètre, du pas 16 au pas 29")]
    public void R57_PointDeChuteRecalcule()
    {
        (List<LigneDuJournal> lignes, SortedDictionary<long, JoueurVu> apres) = JouerEnSuivant(EssaiDeChuteLobee(), "A", 10);
        Trame[] t = Trames(lignes);
        for (int pas = 17; pas <= 29; pas++)
        {
            double pasFait = Math.Sqrt(Math.Pow(apres[pas].X - apres[pas - 1].X, 2) + Math.Pow(apres[pas].Y - apres[pas - 1].Y, 2));
            Assert.True(pasFait <= 1e-12, $"Pas {pas} : A10, posé, a fait un pas de {pasFait:E3} m.");
            Assert.Equal(new PointCm(5000, 0), J(t[pas], "A", 10).Position);
        }
    }

    [Fact(DisplayName = "R57 (tâche 2.1c), R8 cas limite, joueur déjà lancé : à 7 m/s, 3 m avant le point de chute quand il change de cible (pas 4), A10 le dépasse une seule fois (de 0,74 m au plus, au pas 14), revient, se pose dessus au pas 21 et n'oscille pas")]
    public void R57_JoueurDejaLanceVersLePointDeChute()
    {
        // Passe lobée de (40 ; 0) vers (85 ; 0). A10 part de (79,9 ; 0) à 7 m/s vers le but : pendant sa réaction
        // (pas 1 à 3) sa Décision le fait courir droit devant, 2,1 m ; au pas 4 il est à 3 m du point, lancé.
        // C'est le cas limite de R8 (S01 : « à 7 m/s vers une cible à 3 m, dépasse de 0,74 m, pas 11, posé au pas 18 »), trois pas plus tard.
        string racine = Essai("\"A\"", Tenu("A", 7), 41,
            Joueur("A", 7, "force_puis_fige", "[40, 0]", geste: Passe("[85, 0]", "10", "lobee")), AvecVitesse(Joueur("A", 10, "libre", "[79.9, 0]"), "[7, 0]"));
        (List<LigneDuJournal> lignes, SortedDictionary<long, JoueurVu> apres) = JouerEnSuivant(racine, "A", 10, 1,
            (photo, j) => photo.Pas < 3 ? new Intention(new Deplacement(52.5, 0.0, 1.0, "placement"), null) : Rester(j),
            viseDAvant: true); // tâche 2.2h : visé d'avant, il change de cible au pas 4 ; le test éprouve le cas limite de R8
        const double chute = 32.5;
        Evenement controle = Faits(lignes).First(e => e.Genre == "controle");
        Assert.True(controle.Pas >= 29, $"Le premier contrôle est au pas {controle.Pas}.");
        long fin = controle.Pas - 1;
        double[] x = Enumerable.Range(0, (int)fin + 1).Select(k => apres[k].X).ToArray();
        Assert.All(Enumerable.Range(0, (int)fin + 1), k => Assert.Equal(0.0, apres[k].Y));
        Assert.Equal(chute - 3.0, x[3], 9);
        Assert.Equal(7.0, apres[3].Vx, 9);

        // Il dépasse une seule fois : une traversée du point, à l'aller ; au retour il se pose dessus sans repasser.
        int traversees = 0;
        for (int k = 1; k <= fin; k++)
            if ((x[k - 1] < chute - 1e-9 && x[k] > chute + 1e-9) || (x[k - 1] > chute + 1e-9 && x[k] < chute - 1e-9)) traversees++;
        Assert.Equal(1, traversees);
        double plusLoin = x.Max();
        Assert.Equal(0.74, plusLoin - chute, 2);
        Assert.Equal(14, Array.IndexOf(x, plusLoin));
        for (int k = 14; k <= fin; k++) Assert.True(x[k] >= chute - UnMilliardieme, $"Pas {k} : au retour, A10 est repassé de l'autre côté du point.");
        for (int k = 15; k <= 21; k++) Assert.True(x[k] < x[k - 1], $"Pas {k} : A10 ne revient pas vers le point.");
        // Posé au pas 21, pas avant ; à l'arrêt au pas suivant ; il n'oscille pas : plus aucun mouvement jusqu'au ballon.
        Assert.True(x[20] > chute + 0.01);
        for (long k = 21; k <= fin; k++) Assert.True(Math.Abs(x[k] - chute) <= UnMilliardieme, FormattableString.Invariant($"Pas {k} : A10 est en x = {x[k]:R}, le point de chute en {chute:R}."));
        for (long k = 22; k <= fin; k++) Assert.True(Math.Abs(apres[k].Vx) <= UnMilliardieme, FormattableString.Invariant($"Pas {k} : A10 n'est pas à l'arrêt ({apres[k].Vx:R} m/s)."));
    }

    [Fact(DisplayName = "R57 (variante 2.1e) [7], ballon au sol à l'arrêt : c'est une cible fixe, la course se fait avec le freinage de R8 (elle était sans freinage depuis la tâche 2.1c). B6, à l'arrêt à 5 m d'un ballon immobile, s'en approche sans jamais le dépasser et n'arrive pas lancé : à chaque pas jusqu'à son contrôle, il ne va pas plus vite que la vitesse d'approche de R8 pour la distance du pas d'avant")]
    public void R57_BallonALArretAvecFreinage()
    {
        string ballon = "{ \"etat\": \"libre\", \"porteur\": null, \"position\": [60, 0], \"hauteur\": 0, \"vitesse\": [0, 0, 0], \"remise\": null }";
        (List<LigneDuJournal> lignes, SortedDictionary<long, JoueurVu> apres) = JouerEnSuivant(Essai("null", ballon, 40, Joueur("B", 6, "libre", "[65, 0]")), "B", 6);
        Evenement controle = Faits(lignes).First(e => e.Genre == "controle");
        Assert.Equal((6, "B"), (controle.Joueur!.Value, controle.Equipe));
        Assert.Equal("\"ballon_libre\"", Motif(Trames(lignes)[(int)controle.Pas - 1], "B", 6));
        for (long k = 1; k < controle.Pas; k++) Assert.True(apres[k].X > 7.5 && apres[k].X <= apres[k - 1].X, $"Pas {k} : B6 en x = {apres[k].X:R}.");
        // R8 avec freinage : la vitesse d'un pas ne dépasse jamais la vitesse d'approche calculée sur la distance du pas d'avant.
        for (long k = 1; k < controle.Pas; k++)
        {
            double vitesse = Math.Sqrt(apres[k].Vx * apres[k].Vx + apres[k].Vy * apres[k].Vy);
            double distance = Math.Sqrt((apres[k - 1].X - 7.5) * (apres[k - 1].X - 7.5) + apres[k - 1].Y * apres[k - 1].Y);
            (double freinee, _) = PhysiqueDuPas.VitesseDApproche(distance, 0.6, 1.2, 7.0);
            Assert.True(vitesse <= freinee + 1e-9, $"Pas {k}, parti à {distance:F3} m du ballon : {vitesse:F3} m/s, vitesse d'approche {freinee:F3} m/s.");
        }
    }

    [Fact(DisplayName = "R57, passe au sol, empreintes (graine 1) : S23 garde son journal (5bfd.47d2.6b16 ; A10 attend un ballon déjà à sa portée, même course). S22 change à la tâche 2.1e (09ca.8318.ad35 avant, 4888.b2af.5ab8 après) : B6 attend en freinant au lieu de passer lancé ; mêmes événements")]
    public void R57_PasseAuSolEmpreintes()
    {
        // Tâche 2.2e : empreintes de la réaction d'avant (0,3 s) ; celles de la réaction de 2.2e sont dans le LISEZMOI.
        // Tâche 2.2f : et de la ligne lue à l'ancienne (dans S23, A10 rejoue le ballon après son contrôle ; ce choix a changé).
        // Tâche 2.2g : et du contrôle d'avant (les lignes « controle » ont depuis sept champs de plus, et S23 impose son raté).
        // Tâche 2.2h : et du visé d'avant (il attendait sa réaction comme les autres).
        Assert.Equal("4888.b2af.5ab8", ((Fin)Jouer(ReactionDAvant.Value, "s22", ligneDAvant: true, controleDAvant: true, viseDAvant: true)[^1]).Empreinte);
        Assert.Equal("5bfd.47d2.6b16", ((Fin)Jouer(ReactionDAvant.Value, "s23", ligneDAvant: true, controleDAvant: true, viseDAvant: true)[^1]).Empreinte);
    }

    [Fact(DisplayName = "R57 (tâche 2.1c), dès la dernière retombée la course redevient sans freinage : A10, visé par une passe lobée trop courte de 40 m, court vers le ballon qui a fini de rebondir (pas 35) et roule vers lui ; deux pas avant son contrôle (pas 46), à 2,4 m du ballon, il est encore à 7 m/s, plus vite que ne le permet le freinage de R8 à cette distance")]
    public void R57_ApresLaDerniereRetombeeSansFreinage()
    {
        // Tâche 2.2e : réaction d'avant (0,3 s) ; le test éprouve la course sans freinage après la dernière retombée.
        string racine = AvecLaReactionDAvant(Essai("\"A\"", Tenu("A", 7), 60,
            Joueur("A", 7, "force_puis_fige", "[30, 0]", geste: Passe("[60, 0]", "10", "lobee")), Joueur("A", 10, "libre", "[100, 0]")));
        // Tâche 2.2h : visé d'avant (contrôle au pas 46 ; avec le visé d'aujourd'hui, parti deux pas plus tôt : pas 44).
        (List<LigneDuJournal> lignes, SortedDictionary<long, JoueurVu> apres) = JouerEnSuivant(racine, "A", 10, viseDAvant: true);
        Evenement controle = Faits(lignes).First(e => e.Genre == "controle");
        Assert.Equal((46L, 10, "A"), (controle.Pas, controle.Joueur!.Value, controle.Equipe));
        Trame[] t = Trames(lignes);
        // Le ballon rebondit deux fois (en l'air aux pas 21 à 29 et 31 à 34), puis roule à partir du pas 35.
        Assert.True(t[25].Ballon.HauteurCm > 0 && t[33].Ballon.HauteurCm > 0);
        for (int k = 35; k <= 45; k++) Assert.Equal((k, 0L, "libre"), (k, t[k].Ballon.HauteurCm, EtatDuBallon(t[k])));
        Assert.Equal("\"reception\"", Motif(t[44], "A", 10));
        JoueurVu j = apres[44];
        double distance = Math.Abs(j.X - t[44].Ballon.Position.X / 100.0);
        Assert.Equal(-7.0, j.Vx, 9);
        Assert.InRange(distance, 2.0, 2.6);
        // Son point d'accès est entre lui et le ballon, qui vient vers lui : s'il freinait pour s'y poser, il irait au plus à la vitesse d'approche de R8 pour cette distance.
        (double freinee, _) = PhysiqueDuPas.VitesseDApproche(distance, 0.6, 1.2, 7.0);
        Assert.True(freinee < 6.0, $"Vitesse d'approche à {distance:F3} m : {freinee:F3} m/s.");
    }

    [Fact(DisplayName = "R57 (variante du 2026-12-11, tâche 2.1d ; test inversé, il constatait le coût du freinage en 2.1c) : A9, à 6 m du point de chute d'un centre, estime 1,58 s de course pour 1,37 s de vol (pas 4) : il attaque, sans freiner ; sa course est celle d'avant la tâche 2.1c, trame pour trame (chute_lobee-sortie.txt, section 4.2 : 5,141 ; 5,495 ; 5,838 m/s aux pas 15 à 17, à 1,348 m du point au pas 17) ; il contrôle le ballon au pas 18 et le centre est « recue »")]
    public void R57_CeQueCouteLeFreinage()
    {
        string geste = "{ \"nom\": \"CENTRER\", \"parametres\": { \"point_vise\": [96, 0] }, \"erreur\": \"sans_erreur\", \"tirages\": null }";
        // Tâche 2.2e : réaction d'avant (0,3 s), celle de chute_lobee-sortie.txt, section 4.2 ; le test éprouve le choix d'attaquer.
        string racine = AvecLaReactionDAvant(Essai("\"A\"", Tenu("A", 6), 40,
            Joueur("A", 6, "force_puis_fige", "[95, 25]", geste: geste), Joueur("A", 9, "libre", poste: "[90, 0]"), Joueur("A", 10, "libre", poste: "[80, 10]")));
        (List<LigneDuJournal> lignes, SortedDictionary<long, JoueurVu> apres) = JouerEnSuivant(racine, "A", 9);
        Evenement controle = Faits(lignes).First(e => e.Genre == "controle");
        Assert.Equal((18L, 9, "A"), (controle.Pas, controle.Joueur!.Value, controle.Equipe));
        Evenement centre = Faits(lignes).Single(e => e.Genre == "centre");
        Assert.Equal(("recue", "{\"equipe\":\"A\",\"numero\":9}"), (centre.Issue, Champ(centre, "touche_par")));
        // La colonne « variante » de la section 4.2, au millimètre : Z est en x = 43,5 dans le repère du journal.
        foreach ((int pas, int distanceMm, int vitesseMm) in ChuteLobeeSection42Variante)
        {
            JoueurVu j = apres[pas];
            double distance = Math.Sqrt((43.5 - j.X) * (43.5 - j.X) + j.Y * j.Y);
            double vitesse = Math.Sqrt(j.Vx * j.Vx + j.Vy * j.Vy);
            Assert.True(Math.Abs(distance * 1000.0 - distanceMm) <= 0.5001, $"Pas {pas} : A9 est à {distance:F6} m de Z, chute_lobee.py écrit {distanceMm} mm.");
            Assert.True(Math.Abs(vitesse * 1000.0 - vitesseMm) <= 0.5001, $"Pas {pas} : A9 va à {vitesse:F6} m/s, chute_lobee.py écrit {vitesseMm} mm/s.");
        }

        // Son choix, lu dans l'état (même mise en place, A9 posé en (90 ; 0) au lieu d'y être placé) : rien pendant sa
        // réaction, « attaque » au pas 4, gardé jusqu'à la retombée ; au pas 18, le ballon a rebondi, nouveau point
        // d'accès, nouveau choix (encore « attaque », section 4.2) ; il contrôle, le ballon est tenu : choix effacé au pas 19.
        string posee = AvecLaReactionDAvant(Essai("\"A\"", Tenu("A", 6), 40,
            Joueur("A", 6, "force_puis_fige", "[95, 25]", geste: geste), Joueur("A", 9, "libre", "[90, 0]"), Joueur("A", 10, "libre", "[80, 10]")));
        Suivi suivi = JouerEnLisantLEtat(posee, "A", 9);
        for (long pas = 1; pas <= 3; pas++) Assert.Null(suivi.Apres[pas].Choix);
        for (long pas = 4; pas <= 18; pas++) Assert.Equal((pas, JoueurSurLeTerrain.Attaque), (pas, suivi.Apres[pas].Choix));
        Assert.Equal(1, suivi.Apres[17].Retombees);
        Assert.Null(suivi.Apres[19].Choix);
        // Ce qu'il estimait au pas 4 (sur l'état d'après le pas 3) : 1,58 s de course pour 1,37 s de vol.
        (double temps, double vol) = Estimation(suivi, 4);
        Assert.Equal((1.58, 1.37), (Math.Round(temps, 2), Math.Round(vol, 2)));
    }

    /// <summary>
    /// La section 4.2 de specs/moteur-de-match/calculs/chute_lobee-sortie.txt, colonne « variante » (A9 à 6 m de Z),
    /// recopiée jusqu'au contrôle : pas, distance à Z (mm), vitesse (mm/s).
    /// </summary>
    private static readonly (int Pas, int DistanceMm, int VitesseMm)[] ChuteLobeeSection42Variante =
    {
        (0, 6000, 0), (1, 6000, 0), (2, 6000, 0), (3, 6000, 0), (4, 5950, 500), (5, 5851, 986), (6, 5706, 1458), (7, 5514, 1916),
        (8, 5278, 2361), (9, 4999, 2794), (10, 4677, 3214), (11, 4315, 3622), (12, 3913, 4019), (13, 3473, 4404), (14, 2995, 4778),
        (15, 2481, 5141), (16, 1931, 5495), (17, 1348, 5838), (18, 798, 5539),
    };

    // ------------------------------------------------------------------ R57, tâche 2.1d : n'attendre le ballon en l'air que si l'on arrive avant lui

    /// <summary>Ce que l'état retient, à la fin d'un pas, du joueur suivi (position, vitesse, choix de course) et du ballon.</summary>
    private sealed record EtatSuivi(double X, double Y, double Vx, double Vy, string? Choix,
        double BallonX, double BallonY, double Hauteur, double BallonVx, double BallonVy, double BallonVz, int Retombees, string EtatDuBallon,
        long? PasDuBallon = null);

    private sealed record Suivi(List<Evenement> Evenements, SortedDictionary<long, EtatSuivi> Apres, JoueurVu Vu, PhysiqueDuPas Physique, double Gravite, double Rayon,
        EtatDuMatch Etat, double MargeAttente)
    {
        /// <summary>Tâche 2.2g : le nombre de tirages bruts lus dans le flux « physique » pendant la situation (un U en lit un, un z en lit deux).</summary>
        public int TiragesPhysique { get; init; }
    }

    /// <summary>
    /// Le nombre de tirages déjà lus dans « flux », parti de la graine : on lit son prochain tirage et on cherche son
    /// rang dans la suite d'un flux neuf. Sert à prouver qu'une règle ne tire pas (R58, R59 [8]).
    /// </summary>
    private static int TiragesLus(Hasard flux, long graine)
    {
        ulong prochain = flux.Suivant();
        Hasard neuf = Hasard.Flux(graine, MoteurAgents.FluxPhysique);
        for (int k = 0; k < 100000; k++)
            if (neuf.Suivant() == prochain) return k;
        throw new InvalidOperationException("Le flux « physique » a lu plus de 100 000 tirages : le test est à revoir.");
    }

    /// <summary>
    /// Joue la situation « essai » comme la boucle du moteur (impositions de la situation, Décision sur la photo,
    /// Physique ; MoteurAgents.JouerLaSituation), chaque joueur qui décide « restant » sur place, pour lire dans
    /// l'état, après chaque pas, le choix de course du joueur suivi : ce choix n'est ni dans la photo ni dans le
    /// journal. Les joueurs doivent avoir une position écrite (pas de placement). Le test compare les événements
    /// à ceux du vrai moteur : cette copie de la boucle ne doit rien changer au match.
    /// « poser » place le joueur suivi au mètre près sans arrondi (une situation écrite arrondit les positions) ;
    /// la comparaison au vrai moteur n'est alors pas faite, puisqu'il ne joue pas la même mise en place.
    /// « toucher » (tâche 2.1e) modifie l'état au début d'un pas, avant la photo : au pas 0, pour poser au dernier
    /// chiffre un ballon qui roule et un joueur lancé ; plus tard, pour déplacer un joueur de force. La comparaison au
    /// vrai moteur n'est pas faite non plus.
    /// </summary>
    private static Suivi JouerEnLisantLEtat(string racine, string equipe, int numero, long graine = 1, (double X, double Y)? poser = null,
        string situation = "essai", Action<long, EtatDuMatch>? toucher = null, (double U, double Z)? tirages = null, bool viseDAvant = false)
    {
        var donnees = new DonneesDuJeu(racine);
        EntreeDuMatch entree = CommandeSituation.Entree(donnees, Moteur(), donnees.LireSituation(situation), graine);
        EtatDuMatch etat = MiseEnPlace.DepuisLeDepart(entree, out IReadOnlyList<JoueurSurLeTerrain> aPoser);
        Assert.Empty(aPoser);
        var impositions = ImpositionsDeLaSituation.Lire(entree.Depart!, etat, entree.Conditions.Terrain.LongueurCm);
        var physique = new PhysiqueDuPas(new LecteurDeReglages(entree.ReglagesMoteur)) { ViseAttendALAncienne = viseDAvant };
        // Tâche 2.2g : comme le moteur, les tirages que la situation impose à son premier contrôle (S23).
        // « tirages » : ceux que le test impose lui-même passent devant, comme dans le moteur.
        if (tirages != null) physique.TiragesDuPremierControle = tirages;
        else if (entree.Depart!.Chercher(MoteurAgents.CleDesTiragesDuControle) is { EstNul: false } imposes)
            physique.TiragesDuPremierControle = (imposes.Elements[0].EnReel(), imposes.Elements[1].EnReel());
        var lecteur = new LecteurDeReglages(entree.ReglagesMoteur);
        Hasard flux = Hasard.Flux(graine, MoteurAgents.FluxPhysique), arbitre = Hasard.Flux(graine, MoteurAgents.FluxArbitre);
        long duree = MiseEnPlace.Champ(entree.Depart!, "duree").EnEntier();
        int rang = Enumerable.Range(0, etat.Joueurs.Count).Single(i => etat.Joueurs[i].Equipe == equipe && etat.Joueurs[i].Numero == numero);
        if (poser is (double px, double py)) (etat.Joueurs[rang].X, etat.Joueurs[rang].Y) = (px, py);
        toucher?.Invoke(0, etat);
        JoueurVu vu = etat.Photographier().Joueurs[rang];
        var evenements = new List<Evenement>();
        var apres = new SortedDictionary<long, EtatSuivi>();
        EtatSuivi Lire()
        {
            JoueurSurLeTerrain j = etat.Joueurs[rang];
            BallonSurLeTerrain b = etat.Ballon;
            return new EtatSuivi(j.X, j.Y, j.Vx, j.Vy, j.ChoixDeCourseAuBallon, b.X, b.Y, b.Hauteur, b.Vx, b.Vy, b.Vz, b.Retombees, b.Etat, j.PasDuBallonAuPoint);
        }
        apres[0] = Lire();
        var intentions = new Intention[etat.Joueurs.Count];
        for (long pas = 1; pas <= duree; pas++)
        {
            impositions.DeplacerAuDebutDuPas(pas, etat);
            toucher?.Invoke(pas, etat);
            PhotoDeLInstant photo = etat.Photographier();
            etat.Pas = pas;
            for (int i = 0; i < intentions.Length; i++)
                intentions[i] = impositions.Appliquer(i, pas, photo.Joueurs[i], impositions.Decide(i) ? Rester(photo.Joueurs[i]) : null);
            evenements.AddRange(physique.Appliquer(etat, photo, intentions, flux, arbitre, dernierPasDeLaSituation: pas == duree));
            apres[pas] = Lire();
        }
        // La copie de la boucle joue le même match que le moteur.
        var suivi = new Suivi(evenements, apres, vu, physique, lecteur.Demander("ballon.gravite"), lecteur.Demander("controle.rayon"), etat, lecteur.Demander("chasse.marge_attente"))
        {
            TiragesPhysique = TiragesLus(flux, graine),
        };
        if (poser != null || toucher != null) return suivi;
        var vrai = Jouer(racine, situation, graine, new DecisionDEssai((_, j) => Rester(j)), tirages: tirages, viseDAvant: viseDAvant).OfType<Evenement>().Select(e => (e.Pas, e.Genre, e.Issue)).ToArray();
        Assert.Equal(vrai, evenements.Select(e => (e.Pas, e.Genre, e.Issue)).ToArray());
        return suivi;
    }

    /// <summary>
    /// L'estimation de R57 (variante) au pas « pas », refaite par le test sur l'état d'après le pas précédent (la photo
    /// de ce pas) : temps du joueur (départ arrêté, réaction écoulée) et vol restant du ballon jusqu'à sa retombée.
    /// </summary>
    private static (double Temps, double Vol) Estimation(Suivi s, long pas)
    {
        EtatSuivi e = s.Apres[pas - 1];
        double vol = (e.BallonVz + Maths.Racine(e.BallonVz * e.BallonVz + 2.0 * s.Gravite * Math.Max(e.Hauteur, 0.0))) / s.Gravite;
        double chuteX = e.BallonX + e.BallonVx * vol, chuteY = e.BallonY + e.BallonVy * vol;
        double distance = Maths.Racine((chuteX - e.X) * (chuteX - e.X) + (chuteY - e.Y) * (chuteY - e.Y));
        double temps = PhysiqueDuPas.DureeDeCourse(Math.Max(0.0, distance - s.Rayon), s.Physique.AccelerationMaximale(s.Vu), s.Physique.VitesseMaximale(s.Vu));
        return (temps, vol);
    }

    private static string CentreVersZ(string positionDeA9)
    {
        string geste = "{ \"nom\": \"CENTRER\", \"parametres\": { \"point_vise\": [96, 0] }, \"erreur\": \"sans_erreur\", \"tirages\": null }";
        // Tâche 2.2e : réaction d'avant (0,3 s) : les tests qui s'en servent éprouvent le choix attendre ou attaquer.
        return AvecLaReactionDAvant(Essai("\"A\"", Tenu("A", 6), 40,
            Joueur("A", 6, "force_puis_fige", "[95, 25]", geste: geste), Joueur("A", 9, "libre", positionDeA9), Joueur("A", 10, "libre", "[80, 10]")));
    }

    /// <summary>
    /// L'estimation de la tâche 2.1e pour un ballon en l'air (R57, « le ballon en l'air (2.1d) : même estimation ») au pas
    /// « pas », refaite par le test sur l'état d'après le pas précédent : le temps lancé avec freinage vers le point de chute
    /// (NAttente, retouche du 2026-12-12 : sur une copie du joueur avec sa vitesse, à « controle.rayon » du point à chaque pas
    /// jusqu'au pas N où le ballon touche le sol, N = partie entière de (vol / 0,1) + 1), le vol restant, et le choix qui en découle.
    /// </summary>
    private static (int? PasEnAttente, double Vol, string Choix) EstimationLancee(Suivi s, long pas)
    {
        EtatSuivi e = s.Apres[pas - 1];
        double vol = (e.BallonVz + Maths.Racine(e.BallonVz * e.BallonVz + 2.0 * s.Gravite * Math.Max(e.Hauteur, 0.0))) / s.Gravite;
        double chuteX = e.BallonX + e.BallonVx * vol, chuteY = e.BallonY + e.BallonVy * vol;
        JoueurVu vu = s.Vu with { X = e.X, Y = e.Y, Vx = e.Vx, Vy = e.Vy };
        int? n = s.Physique.NAttente(s.Etat, vu, chuteX, chuteY, (long)(vol / 0.1) + 1);
        return (n, vol, PhysiqueDuPas.ChoixDeCourse(n, vol, s.MargeAttente));
    }

    [Fact(DisplayName = "R57 (variante 2.1e), le choix et son cas limite : il attend si son temps lancé avec freinage plus « chasse.marge_attente » est au plus le temps du ballon, à un milliardième de seconde près ; « jamais » attaque. Test 10 de la spécification (2.1d sous la même estimation) : le centre vers Z, A9 à 6 m attaque, A9 à 2 m attend, et le choix du moteur est celui de l'estimation refaite par le test")]
    public void R57_ALEgaliteIlAttend()
    {
        // 13 pas avec freinage (1,3 s) + 0,1 s de marge = 1,4 s de ballon : égalité, il attend.
        Assert.Equal(JoueurSurLeTerrain.Attend, PhysiqueDuPas.ChoixDeCourse(13, 1.4, 0.1));
        Assert.Equal(JoueurSurLeTerrain.Attend, PhysiqueDuPas.ChoixDeCourse(13, 1.4 - 0.5e-9, 0.1));
        Assert.Equal(JoueurSurLeTerrain.Attaque, PhysiqueDuPas.ChoixDeCourse(13, 1.4 - 2e-9, 0.1));
        // « Juste à temps » (même pas que le ballon) : il attaque avec la marge de 0,1 s, il attendrait avec une marge nulle.
        Assert.Equal(JoueurSurLeTerrain.Attaque, PhysiqueDuPas.ChoixDeCourse(11, 1.1, 0.1));
        Assert.Equal(JoueurSurLeTerrain.Attend, PhysiqueDuPas.ChoixDeCourse(11, 1.1, 0.0));
        Assert.Equal(JoueurSurLeTerrain.Attend, PhysiqueDuPas.ChoixDeCourse(0, 0.0, 0.0));
        Assert.Equal(JoueurSurLeTerrain.Attaque, PhysiqueDuPas.ChoixDeCourse(null, 1.37, 0.1));

        // Dans le moteur, test 10 : A9 à 6 m de Z attaque (et le centre est reçu, voir R57_CeQueCouteLeFreinage) ; à 2 m il attend.
        foreach ((string position, string attendu) in new[] { ("[90, 0]", JoueurSurLeTerrain.Attaque), ("[94, 0]", JoueurSurLeTerrain.Attend) })
        {
            Suivi s = JouerEnLisantLEtat(CentreVersZ(position), "A", 9);
            Assert.Null(s.Apres[3].Choix);
            (_, _, string estime) = EstimationLancee(s, 4);
            Assert.Equal((position, attendu, attendu), (position, estime, s.Apres[4].Choix));
            Evenement centre = s.Evenements.Single(e => e.Genre == "centre");
            Assert.Equal((position, "recue"), (position, centre.Issue));
        }
    }

    [Fact(DisplayName = "R57 (variante du 2026-12-11), « une seule fois » : A9, à 4 m de Z, estime au pas 4 1,22 s de course pour 1,37 s de vol et attend ; refaite plus tard sur sa position, l'estimation dirait « il attaque » (dès le pas 6), mais son choix n'est pas refait : « attend » à chaque pas jusqu'à la retombée ; il contrôle au pas 17, comme avec la règle « toujours freiner » (chute_lobee-sortie.txt, section 4.3)")]
    public void R57_LeChoixNEstPasRefait()
    {
        Suivi s = JouerEnLisantLEtat(CentreVersZ("[92, 0]"), "A", 9);
        (double temps, double vol) = Estimation(s, 4);
        Assert.Equal((1.22, 1.37), (Math.Round(temps, 2), Math.Round(vol, 2)));
        Evenement controle = s.Evenements.First(e => e.Genre == "controle");
        Assert.Equal((17L, 9, "A"), (controle.Pas, controle.Joueur!.Value, controle.Equipe));
        long[] auraitAttaque = Enumerable.Range(5, 12).Select(k => (long)k).Where(k => { var (t, v) = Estimation(s, k); return t > v + 1e-9; }).ToArray();
        Assert.Contains(6L, auraitAttaque);
        for (long pas = 4; pas <= 16; pas++) Assert.Equal((pas, JoueurSurLeTerrain.Attend), (pas, s.Apres[pas].Choix));
    }

    [Fact(DisplayName = "R57 (variante du 2026-12-11, estimation de la tâche 2.1e), ce que l'état retient : A10, en (80 ; 0), visé par une passe lobée trop courte ; vide pendant sa réaction ; « attaque » au pas 4 ; au premier rebond (nouveau point d'accès, pas 22) il choisit de nouveau et attend, jusqu'à son contrôle (pas 30) ; aucun « pas du ballon au point » tant que le ballon est en l'air. En (74 ; 0), il contrôle après la dernière retombée : dès que le ballon roule (pas 36), son choix devient celui d'un ballon au sol, avec le pas où le ballon doit atteindre son point")]
    public void R57_LeChoixSeRefaitAuRebondEtPasseAuSolQuandLeBallonRoule()
    {
        // Tâche 2.2e : réaction d'avant (0,3 s) : le test éprouve ce que l'état retient du choix.
        // Tâche 2.2h : et visé d'avant (« vide pendant sa réaction », premier choix au pas 4).
        string Racine(string position) => AvecLaReactionDAvant(Essai("\"A\"", Tenu("A", 7), 60,
            Joueur("A", 7, "force_puis_fige", "[30, 0]", geste: Passe("[60, 0]", "10", "lobee")), Joueur("A", 10, "libre", position)));
        Suivi s = JouerEnLisantLEtat(Racine("[80, 0]"), "A", 10, viseDAvant: true);
        Evenement controle = s.Evenements.First(e => e.Genre == "controle");
        Assert.Equal((30L, 10, "A"), (controle.Pas, controle.Joueur!.Value, controle.Equipe));
        string?[] attendu = new string?[31];
        for (int pas = 4; pas <= 21; pas++) attendu[pas] = JoueurSurLeTerrain.Attaque;
        for (int pas = 22; pas <= 30; pas++) attendu[pas] = JoueurSurLeTerrain.Attend;
        for (int pas = 1; pas <= 30; pas++) Assert.Equal((pas, attendu[pas], (long?)null), (pas, s.Apres[pas].Choix, s.Apres[pas].PasDuBallon));
        // Le pas 22 suit la première retombée : nouveau point d'accès, nouveau choix, fait sur l'estimation de ce pas-là.
        Assert.Equal((0, 1), (s.Apres[20].Retombees, s.Apres[21].Retombees));
        foreach (long pas in new long[] { 4, 22 }) Assert.Equal((pas, EstimationLancee(s, pas).Choix), (pas, s.Apres[pas].Choix));

        // En (74 ; 0) : il attaque à chaque retombée ; le ballon roule à partir du pas 35, et dès le pas 36 (sur l'état du
        // pas 35) A10 prend un point d'accès au sol : un choix, et le pas où le ballon doit l'atteindre, gardés jusqu'au contrôle.
        Suivi roule = JouerEnLisantLEtat(Racine("[74, 0]"), "A", 10, viseDAvant: true);
        Evenement prise = roule.Evenements.First(e => e.Genre == "controle");
        Assert.Equal((10, "A"), (prise.Joueur!.Value, prise.Equipe));
        Assert.Equal((0.0, 0.0), (roule.Apres[35].Hauteur, roule.Apres[35].BallonVz));
        for (long pas = 4; pas <= 35; pas++) Assert.Equal((pas, JoueurSurLeTerrain.Attaque, (long?)null), (pas, roule.Apres[pas].Choix, roule.Apres[pas].PasDuBallon));
        long? auPoint = roule.Apres[36].PasDuBallon;
        Assert.NotNull(auPoint);
        Assert.True(auPoint >= prise.Pas, $"Le ballon doit atteindre son point au pas {auPoint}, après le contrôle du pas {prise.Pas}.");
        for (long pas = 36; pas < prise.Pas; pas++) Assert.Equal((pas, roule.Apres[36].Choix, auPoint), (pas, roule.Apres[pas].Choix, roule.Apres[pas].PasDuBallon));
    }

    // ------------------------------------------------------------------ R57, tâche 2.1e : course vers un ballon au sol en mouvement

    // Les valeurs viennent de specs/moteur-de-match/calculs/course_sol-sortie.txt (« RÉSULTAT : aucun écart ») et de la
    // spécification, sous R57, « Variante 2.1e ». Les numéros entre crochets sont ceux de sa liste « Tests à écrire ».

    private static string BallonQuiRoule(double vitesse) =>
        $"{{ \"etat\": \"libre\", \"porteur\": null, \"position\": [52.5, 0], \"hauteur\": 0, \"vitesse\": [{vitesse}, 0, 0], \"remise\": null }}";

    /// <summary>La distance roulée par un ballon lancé à « vitesse » au bout de 0, 1, … « pas » pas, lue dans le moteur (ballon seul ; un joueur figé loin de lui).</summary>
    private static double[] Roulement(double vitesse, int pas)
    {
        Suivi s = JouerEnLisantLEtat(Essai("null", BallonQuiRoule(vitesse), pas, Joueur("B", 11, "fige", "[52.5, 30]")), "B", 11);
        return Enumerable.Range(0, pas + 1).Select(k => s.Apres[k].BallonX - s.Apres[0].BallonX).ToArray();
    }

    /// <summary>
    /// Les reconstructions de course_sol.py (B11 au pas 124 et A9 au pas 1474 du match 42) : un ballon roule à 14 m/s le long
    /// de l'axe des x et passe en (0 ; 0) au pas « pasAuPoint » ; le joueur, posé au dernier chiffre avec sa vitesse, n'a
    /// pas de réaction (anticipation 100) : il court dès le pas 1, sur la photo du pas 0, comme dans le programme. Ses autres
    /// attributs sont à 50. « ensuite » peut le déplacer de force au début d'un pas.
    /// </summary>
    /// « vitesse » : celle du ballon au départ (14 m/s par défaut) ; « leLongDeY » : il roule le long de l'axe des y (vers
    /// les y croissants) au lieu de l'axe des x.
    private static Suivi AuSol(string equipe, int numero, double x, double y, double vx, double vy, int pasAuPoint, int duree, Action<long, EtatDuMatch>? ensuite = null,
        double vitesse = 14.0, bool leLongDeY = false)
    {
        double depart = Roulement(vitesse, pasAuPoint)[pasAuPoint];
        // Tâche 2.2e : réaction d'avant (0,3 s à 50, donc nulle à 100) : ces reconstructions éprouvent la course, pas la réaction.
        string racine = AvecLaReactionDAvant(Essai("null", BallonQuiRoule(vitesse), duree, Joueur(equipe, numero, "libre", "[52.5, 20]", attributs: "{\"anticipation\": 100}")));
        return JouerEnLisantLEtat(racine, equipe, numero, toucher: (pas, etat) =>
        {
            if (pas == 0)
            {
                (etat.Ballon.X, etat.Ballon.Y, etat.Ballon.Vx, etat.Ballon.Vy) = leLongDeY ? (0.0, -depart, 0.0, vitesse) : (-depart, 0.0, vitesse, 0.0);
                JoueurSurLeTerrain j = etat.Joueurs.Single(k => k.Equipe == equipe && k.Numero == numero);
                (j.X, j.Y, j.Vx, j.Vy) = (x, y, vx, vy);
            }
            ensuite?.Invoke(pas, etat);
        });
    }

    /// <summary>Le point de la trajectoire où le ballon de « AuSol » est au pas « k » (il passe en (0 ; 0) au pas « pasAuPoint »).</summary>
    private static (double X, double Y) PointDeLaTrajectoire(int pasAuPoint, int k)
    {
        double[] roule = Roulement(14.0, Math.Max(pasAuPoint, k));
        return (roule[k] - roule[pasAuPoint], 0.0);
    }

    private static double Distance(EtatSuivi e, (double X, double Y) q) => Math.Sqrt((e.X - q.X) * (e.X - q.X) + (e.Y - q.Y) * (e.Y - q.Y));

    /// <summary>A9 reconstruit : lancé à 4,0 m/s à l'opposé de (0 ; 0), à 2,6928 m ; le ballon y passe au pas 12.</summary>
    private static Suivi A9Reconstruit(Action<long, EtatDuMatch>? ensuite = null)
    {
        double d = 2.6928, y = -Math.Sqrt(d * d - 2.2 * 2.2);
        return AuSol("A", 9, 2.2, y, 4.0 * 2.2 / d, 4.0 * y / d, 12, 25, ensuite);
    }

    /// <summary>B11 reconstruit : lancé à 3,5 m/s vers (0 ; 0), à 4,9 m ; le ballon y passe au pas 14.</summary>
    private static Suivi B11Reconstruit(Action<long, EtatDuMatch>? ensuite = null) => AuSol("B", 11, 0.0, -4.9, 0.0, 3.5, 14, 25, ensuite);

    [Fact(DisplayName = "R57 (variante 2.1e) [1, 2] : le temps lancé rejoue R8 sur une copie du joueur. À l'arrêt (exemple 3) : 7,80 m en 18 pas, 4,20 m en 12 pas, 0 à « controle.rayon » ; « jamais » s'il lui faut plus de pas que la limite. Lancé à contresens (A9 reconstruit) : 18 pas vers l'ancien point, là où la formule de départ arrêté dit 0,92 s")]
    public void R57_TempsLance()
    {
        Suivi s23 = JouerEnLisantLEtat(Depot.Racine, "A", 10, situation: "s23");
        JoueurVu arret = s23.Vu;
        Assert.Equal((0.0, 0.0, 7.0, 4.0), (arret.Vx, arret.Vy, s23.Physique.VitesseMaximale(arret), s23.Physique.AccelerationMaximale(arret)));
        PhysiqueDuPas p = s23.Physique;
        Assert.Equal(18, p.PasLance(s23.Etat, arret, arret.X + 7.80, arret.Y, false, 100));
        Assert.Equal(12, p.PasLance(s23.Etat, arret, arret.X + 4.20, arret.Y, false, 100));
        Assert.Null(p.PasLance(s23.Etat, arret, arret.X + 7.80, arret.Y, false, 17));
        Assert.Equal(0, p.PasLance(s23.Etat, arret, arret.X + 1.0, arret.Y, false, 0));

        Suivi a9 = A9Reconstruit();
        Assert.Equal(18, a9.Physique.PasLance(a9.Etat, a9.Vu, 0.0, 0.0, false, 100));
        double formule = PhysiqueDuPas.DureeDeCourse(2.6928 - a9.Rayon, 4.0, 7.0);
        Assert.Equal(0.92, Math.Round(formule, 2));
    }

    [Fact(DisplayName = "R57 (variante 2.1e) [3, 8, 9], S22 : B6 prend son point au pas 2 (photo du pas 1 : le ballon est encore tenu) : u = 61,97, le ballon y est au pas 9 ; 6 pas en attaque comme en attente pour 8 pas de ballon : il attend (freinage), garde ce choix jusqu'au contact, au pas 9, à 0,42 m du point, sans passer la trajectoire ; ballon à 11,46 m/s ; le déclencheur « en retard » ne joue pas")]
    public void R57_S22_IlAttend()
    {
        // Tâche 2.2e : réaction d'avant (B6 : 0,06 s) ; le test éprouve le choix d'attendre.
        Suivi s = JouerEnLisantLEtat(ReactionDAvant.Value, "B", 6, situation: "s22");
        // Le point, lu sur le ballon du même S22 sans B6 (déplacé loin au pas 0) : il roule librement jusqu'au pas 9.
        Suivi libre = JouerEnLisantLEtat(ReactionDAvant.Value, "B", 6, situation: "s22", toucher: (pas, etat) =>
        {
            if (pas == 0) etat.Joueurs.Single(j => j.Equipe == "B" && j.Numero == 6).Y = 30.0;
        });
        (double X, double Y) q = (libre.Apres[9].BallonX, libre.Apres[9].BallonY);
        Assert.Equal(61.97, Math.Round(q.X + 52.5, 2));
        Assert.Equal(11.46, Math.Round(libre.Apres[9].BallonVx, 2));

        Assert.Equal(((string?)null, (long?)null), (s.Apres[1].Choix, s.Apres[1].PasDuBallon));
        Evenement controle = s.Evenements.First(e => e.Genre == "controle");
        Assert.Equal((9L, 6, "B"), (controle.Pas, controle.Joueur!.Value, controle.Equipe));
        for (long pas = 2; pas <= 9; pas++) Assert.Equal((pas, JoueurSurLeTerrain.Attend, (long?)9), (pas, s.Apres[pas].Choix, s.Apres[pas].PasDuBallon));
        Assert.Equal(0.42, Math.Round(Distance(s.Apres[9], q), 2));
        // Il se pose : parti en y = −2, il approche la trajectoire (y = 0) sans la passer.
        for (long pas = 1; pas <= 9; pas++) Assert.True(s.Apres[pas].Y <= 0.0 && s.Apres[pas].Y >= s.Apres[pas - 1].Y, $"Pas {pas} : B6 en y = {s.Apres[pas].Y:R}.");
        Assert.Equal(6, s.Physique.PasLance(s.Etat, s.Vu, q.X, q.Y, true, 8));
        Assert.Equal(0, s.Physique.DeclenchementsEnRetard);
    }

    [Fact(DisplayName = "R57 (variante 2.1e) [4], S23 : A10 prend son point au pas 4 (le ballon du pas 4, à moins de « controle.rayon ») : temps lancé 0, il attend ; contact au pas 4, A10 en u = 59,95 ; la fourchette des ratés est vérifiée par S23_ControleRate")]
    public void R57_S23_IlAttend()
    {
        // Tâche 2.2e : réaction d'avant (0,3 s) ; à celle de 2.2e, A10 ne bouge pas avant le contact (voir R58_JoueurSurpris_S23).
        // Tâche 2.2h : et visé d'avant (il prend son point au pas 4 ; aujourd'hui il part dès le pas 2 : voir R58_JoueurSurpris_S23).
        Suivi s = JouerEnLisantLEtat(ReactionDAvant.Value, "A", 10, situation: "s23", viseDAvant: true);
        Assert.Equal((JoueurSurLeTerrain.Attend, (long?)4), (s.Apres[4].Choix, s.Apres[4].PasDuBallon));
        Evenement controle = s.Evenements.First(e => e.Genre == "controle");
        Assert.Equal((4L, 10, "A"), (controle.Pas, controle.Joueur!.Value, controle.Equipe));
        Assert.Equal(59.95, Math.Round(s.Apres[4].X + 52.5, 2));
        Assert.Equal(0, s.Physique.DeclenchementsEnRetard);
    }

    [Fact(DisplayName = "R57 (variante 2.1e) [5, 9] : un receveur en avance se pose et attend. A9 reconstruit (lancé à contresens) : l'ancien point (pas 12) n'est plus un point d'accès ; son point est celui du pas 15, 14 pas en attaque, 13 en attente : il attend, et touche le ballon au pas 15 à 0,38 m du point ; le déclencheur ne joue pas")]
    public void R57_UnReceveurEnAvanceAttend()
    {
        Suivi s = A9Reconstruit();
        (double X, double Y) q = PointDeLaTrajectoire(12, 15);
        for (long pas = 1; pas <= 15; pas++) Assert.Equal((pas, JoueurSurLeTerrain.Attend, (long?)15), (pas, s.Apres[pas].Choix, s.Apres[pas].PasDuBallon));
        Assert.Equal(14, s.Physique.PasLance(s.Etat, s.Vu, q.X, q.Y, false, 15));
        Assert.Equal(13, s.Physique.PasLance(s.Etat, s.Vu, q.X, q.Y, true, 15));
        Evenement controle = s.Evenements.First(e => e.Genre == "controle");
        Assert.Equal((15L, 9, "A"), (controle.Pas, controle.Joueur!.Value, controle.Equipe));
        Assert.Equal(0.380, Math.Round(Distance(s.Apres[15], q), 3));
        Assert.Equal(0, s.Physique.DeclenchementsEnRetard);
    }

    [Fact(DisplayName = "R57 (variante 2.1e) [6, 9] : un receveur juste à temps attaque. B11 reconstruit (lancé vers son point) : son ancien point (pas 14) est atteint en 8 pas, mais le premier point d'accès est celui du pas 11, 11 pas en attaque : même pas que le ballon, il attaque (sans freinage) et touche le ballon au pas 11 à 0,63 m du point ; le déclencheur ne joue pas")]
    public void R57_UnReceveurJusteATempsAttaque()
    {
        Suivi s = B11Reconstruit();
        (double X, double Y) q = PointDeLaTrajectoire(14, 11);
        Assert.Equal(-2.83, Math.Round(q.X, 2));
        Assert.Equal(8, s.Physique.PasLance(s.Etat, s.Vu, 0.0, 0.0, false, 14));
        Assert.Equal(11, s.Physique.PasLance(s.Etat, s.Vu, q.X, q.Y, false, 11));
        int? enAttente = s.Physique.PasLance(s.Etat, s.Vu, q.X, q.Y, true, 40);
        Assert.True(enAttente >= 11, $"En attente : {enAttente} pas.");
        for (long pas = 1; pas <= 11; pas++) Assert.Equal((pas, JoueurSurLeTerrain.Attaque, (long?)11), (pas, s.Apres[pas].Choix, s.Apres[pas].PasDuBallon));
        Evenement controle = s.Evenements.First(e => e.Genre == "controle");
        Assert.Equal((11L, 11, "B"), (controle.Pas, controle.Joueur!.Value, controle.Equipe));
        Assert.Equal(0.626, Math.Round(Distance(s.Apres[11], q), 3));
        Assert.Equal(0, s.Physique.DeclenchementsEnRetard);
    }

    [Fact(DisplayName = "R57 (variante 2.1e) [9] : le déclencheur « en retard ». B11 reconstruit, ramené de force à 10 m de son point au début du pas 4 : il ne peut plus l'atteindre dans les 8 pas qui restent au ballon ; au même pas, il oublie ce point et en prend un nouveau, plus loin sur la trajectoire, et refait son choix")]
    public void R57_DeclencheurEnRetard()
    {
        (double X, double Y) q = PointDeLaTrajectoire(14, 11);
        Suivi s = B11Reconstruit((pas, etat) =>
        {
            if (pas != 4) return;
            JoueurSurLeTerrain j = etat.Joueurs.Single(k => k.Equipe == "B" && k.Numero == 11);
            (j.X, j.Y, j.Vx, j.Vy) = (q.X, q.Y - 10.0, 0.0, 0.0);
        });
        Assert.Equal((long?)11, s.Apres[3].PasDuBallon);
        Assert.Equal(1, s.Physique.DeclenchementsEnRetard);
        long? nouveau = s.Apres[4].PasDuBallon;
        Assert.True(nouveau > 11, $"Au pas 4, le pas du ballon au point vaut {nouveau}.");
        Assert.NotNull(s.Apres[4].Choix);
        // Le nouveau point est gardé : plus aucun déclenchement.
        Assert.Equal(1, s.Physique.DeclenchementsEnRetard);
        for (long pas = 5; pas <= nouveau && s.Apres.ContainsKey(pas) && s.Apres[pas].PasDuBallon != null; pas++) Assert.Equal((pas, nouveau), (pas, s.Apres[pas].PasDuBallon));
    }

    // ------------------------------------------------------------------ R57, retouche du 2026-12-12 (tests 12 à 15)
    // Valeurs de specs/moteur-de-match/calculs/course_sol.py, cas 6 et 7 (« RÉSULTAT : aucun écart », lancé par le CEO).

    /// <summary>Cas 6 de course_sol.py : en (0 ; 0,77), lancé à 5 m/s à l'opposé du point (0 ; 0) ; ballon à 8 m/s, en (0 ; 0) au pas 6.</summary>
    private static Suivi CasElan() => AuSol("A", 9, 0.0, 0.77, 0.0, 5.0, 6, 32, vitesse: 8.0);

    [Fact(DisplayName = "R57 (retouche du 2026-12-12) [12, 15], l'élan compté (défaut 1, cas 6 de course_sol.py) : A9, à 0,77 m du point du pas 6 mais lancé à 5 m/s à l'opposé, n'y est plus au pas 6 (n_attente « jamais », pas « là en attaque ») alors que la première version disait n = 0 ; il prend le point du pas 26 (là en attaque, n_attente « jamais »), l'attaque, touche le ballon au pas 26 ; le filet ne se déclenche pas")]
    public void R57_ElanCompte()
    {
        Suivi s = CasElan();
        (double X, double Y) q6 = PointDeLaTrajectoire8(6, 6), q5 = PointDeLaTrajectoire8(6, 5);
        Assert.Equal((0.0, 0.0), (Math.Round(q6.X, 9), q6.Y));
        // La première version (première entrée dans le rayon) : déjà dedans, n = 0. La retouche : il n'y est plus au pas 6.
        Assert.Equal(0, s.Physique.PasLance(s.Etat, s.Vu, q6.X, q6.Y, true, 6));
        Assert.Null(s.Physique.NAttente(s.Etat, s.Vu, q6.X, q6.Y, 6));
        Assert.False(s.Physique.LaEnAttaque(s.Etat, s.Vu, q6.X, q6.Y, q5.X, q5.Y, 6));

        (double X, double Y) q26 = PointDeLaTrajectoire8(6, 26), q25 = PointDeLaTrajectoire8(6, 25);
        Assert.True(s.Physique.LaEnAttaque(s.Etat, s.Vu, q26.X, q26.Y, q25.X, q25.Y, 26));
        Assert.Null(s.Physique.NAttente(s.Etat, s.Vu, q26.X, q26.Y, 26));
        for (long pas = 1; pas <= 26; pas++) Assert.Equal((pas, JoueurSurLeTerrain.Attaque, (long?)26), (pas, s.Apres[pas].Choix, s.Apres[pas].PasDuBallon));
        Evenement controle = s.Evenements.First(e => e.Genre == "controle");
        Assert.Equal((26L, 9, "A"), (controle.Pas, controle.Joueur!.Value, controle.Equipe));
        Assert.Equal(0, s.Physique.DeclenchementsEnRetard);
        Assert.Equal((0L, 1L), (s.Physique.Compteurs.Choix("ballon_libre", false, JoueurSurLeTerrain.Attend), s.Physique.Compteurs.Choix("ballon_libre", false, JoueurSurLeTerrain.Attaque)));
    }

    /// <summary>Le point où le ballon de « CasElan » (8 m/s) est au pas « k » ; il passe en (0 ; 0) au pas « pasAuPoint ».</summary>
    private static (double X, double Y) PointDeLaTrajectoire8(int pasAuPoint, int k)
    {
        double[] roule = Roulement(8.0, Math.Max(pasAuPoint, k));
        return (roule[k] - roule[pasAuPoint], 0.0);
    }

    [Fact(DisplayName = "R57 (retouche du 2026-12-12) [13, 15], la copie qui tourne (défaut 2, cas 7 de course_sol.py) : un joueur en (−2,50 ; −1,59), lancé à 7 m/s le long des x ; sa copie sans freinage vers (0 ; 0) n'y entre jamais en 25 pas (la première version rejetait le point), sa copie avec freinage y est au pas 25 (n_attente 20) : le point est gardé, il n'est pas « là en attaque », il attend. Joué dans le moteur (ballon réel à 14 m/s le long des y, en (0 ; 0) au pas 25) : son point est celui du pas 21 ; il l'attend et touche le ballon au pas 20, sans déclencher le filet")]
    public void R57_LaCopieQuiTourne()
    {
        Suivi s = AuSol("A", 9, -2.50, -1.59, 7.0, 0.0, 25, 30, vitesse: 14.0, leLongDeY: true);
        PhysiqueDuPas p = s.Physique;
        Assert.Null(p.PasLance(s.Etat, s.Vu, 0.0, 0.0, false, 25));
        int? attente = p.NAttente(s.Etat, s.Vu, 0.0, 0.0, 25);
        Assert.Equal(20, attente);
        // Le dernier segment du ballon du programme (1 m par pas le long des y) ; « là en attaque » est faux.
        bool la = p.LaEnAttaque(s.Etat, s.Vu, 0.0, 0.0, 0.0, -1.0, 25);
        Assert.False(la);
        Assert.True(PhysiqueDuPas.EstUnPointDAcces(la, attente));
        Assert.Equal(JoueurSurLeTerrain.Attend, PhysiqueDuPas.ChoixDeCourseAuSol(la, attente, 25, s.MargeAttente));

        // Dans le moteur, le ballon réel (14 m/s, freiné par le roulement) n'est pas le ballon fictif du programme (1 m par
        // pas) : son premier point d'accès est celui du pas 21, où la copie avec freinage est posée. Il l'attend, garde ce
        // point et ce choix, et touche le ballon au pas 20, avant le point (R58), sans que le filet joue.
        (double X, double Y) q21 = (0.0, PointDeLaTrajectoire(25, 21).X);
        Assert.NotNull(p.NAttente(s.Etat, s.Vu, q21.X, q21.Y, 21));
        Evenement controle = s.Evenements.First(e => e.Genre == "controle");
        Assert.Equal((20L, 9, "A"), (controle.Pas, controle.Joueur!.Value, controle.Equipe));
        for (long pas = 1; pas <= 20; pas++) Assert.Equal((pas, JoueurSurLeTerrain.Attend, (long?)21), (pas, s.Apres[pas].Choix, s.Apres[pas].PasDuBallon));
        Assert.Equal(0, s.Physique.DeclenchementsEnRetard);
    }

    [Fact(DisplayName = "R57 (retouche du 2026-12-12) [14], le troisième cas du choix : « là en attaque » faux, n_attente = k, marge 0,1 s : il attend (seule la course avec freinage le met là au pas k, sans avance) ; « là en attaque » vrai et la même attente : il attaque ; une avance d'un pas : il attend dans les deux cas")]
    public void R57_TroisiemeCasDuChoix()
    {
        Assert.Equal(JoueurSurLeTerrain.Attend, PhysiqueDuPas.ChoixDeCourseAuSol(false, 25, 25, 0.1));
        Assert.Equal(JoueurSurLeTerrain.Attaque, PhysiqueDuPas.ChoixDeCourseAuSol(true, 25, 25, 0.1));
        Assert.Equal(JoueurSurLeTerrain.Attaque, PhysiqueDuPas.ChoixDeCourseAuSol(true, null, 25, 0.1));
        Assert.Equal(JoueurSurLeTerrain.Attend, PhysiqueDuPas.ChoixDeCourseAuSol(false, 24, 25, 0.1));
        Assert.Equal(JoueurSurLeTerrain.Attend, PhysiqueDuPas.ChoixDeCourseAuSol(true, 24, 25, 0.1));
        Assert.Equal(JoueurSurLeTerrain.Attend, PhysiqueDuPas.ChoixDeCourseAuSol(true, 25, 25, 0.0));
    }

    [Fact(DisplayName = "R57 (variante 2.1e), réglage « chasse.marge_attente » : lu par la Physique ; hors de 0 à 1 seconde (négatif, ou plus d'une seconde), la situation est refusée avant de jouer, en français ; 0 et 1 sont admis")]
    public void R57_MargeAttenteHorsPlage()
    {
        foreach (string valeur in new[] { "-0.1", "1.5" })
        {
            string racine = Depot.CopieDesDonnees();
            EcrireReglage(racine, "chasse.marge_attente", valeur);
            var r = Lancer(racine, "situation", "s22", "--graine", "1", "--sans-ouvrir");
            Assert.Equal(1, r.Code);
            Assert.Contains("Le réglage « chasse.marge_attente » du moteur agents a une valeur avec laquelle la physique ne peut pas calculer", r.Erreurs);
            Assert.Contains("Attendu : un nombre de secondes entre 0 et 1 : c'est l'avance minimale pour qu'un joueur attende le ballon", r.Erreurs);
            Assert.DoesNotContain("   at ", r.Erreurs);
        }
        foreach (string valeur in new[] { "0", "1" })
        {
            string racine = Depot.CopieDesDonnees();
            EcrireReglage(racine, "chasse.marge_attente", valeur);
            Assert.Equal(0, Lancer(racine, "situation", "s22", "--graine", "1", "--sans-ouvrir").Code);
        }
    }

    // ------------------------------------------------------------------ S23 : R59, contrôle raté

    [Fact(DisplayName = "S23, R59 (tâche 2.2g), tirages imposés (U = 0,99 ; z = +1) : passe à 25 m/s, adversaire à 1 m du receveur ; contact au pas 4, ballon à 21,45 m/s, pression 0,6764, chance de rater 0,0337 (tâche 2.2h : A10, visé, vient au ballon dès la frappe et le prend 0,29 m plus tôt, à 1,29 m de l'adversaire ; avant : 21,33 m/s, 0,75, 0,0354) : raté, cause « vitesse », sur toute graine. Le ballon reste au point du contact à ce pas (à 1 m de A10, plus à 2 m), puis continue vers l'avant à 0,3 fois sa vitesse (6,40 m/s), dévié de 30 degrés sur sa gauche ; A10 court après lui dès sa réaction écoulée (motif ballon_libre, pas 11) et ne le retouche pas avant six pas")]
    public void S23_ControleRate()
    {
        foreach (long graine in new long[] { 1, 2, 3, 17, 200 })
        {
            Suivi s = JouerEnLisantLEtat(Depot.Racine, "A", 10, graine, situation: "s23");
            var lignes = Jouer(Depot.Racine, "s23", graine);
            Evenement[] faits = Faits(lignes);
            Trame[] t = Trames(lignes);
            // Le ballon est à 1 m de A10 au pas 4 : 9 m parcourus, partis à 25 m/s.
            Assert.Equal(("controle", 4L, 10, "A", "rate", "\"reception\""), (faits[0].Genre, faits[0].Pas, faits[0].Joueur!.Value, faits[0].Equipe, faits[0].Issue, Champ(faits[0], "nature")));
            Assert.Equal(("true", "21.45", "0.00", "0.6764", "0.0000", "0.0337", "\"vitesse\""),
                (Champ(faits[0], "vise"), Champ(faits[0], "vitesse"), Champ(faits[0], "hauteur"), Champ(faits[0], "pression"), Champ(faits[0], "surprise"), Champ(faits[0], "chance_rate"), Champ(faits[0], "cause")));
            Assert.Equal(("passe", "recue", "4"), (faits[1].Genre, faits[1].Issue, Champ(faits[1], "pas_fin")));
            // [7] Le ballon raté n'est plus posé : à la trame du raté il est libre, au point du contact, à « controle.rayon » de A10.
            Assert.Equal("libre", EtatDuBallon(t[4]));
            Assert.Equal(1.0, Ecart(t[4].Ballon.Position, J(t[4], "A", 10).Position), 2);
            // [6] z = +1 : sa vitesse vaut 0,3 fois celle du contact, tournée de 30 degrés dans le sens inverse des aiguilles d'une montre.
            double avant = Math.Sqrt(s.Apres[3].BallonVx * s.Apres[3].BallonVx + s.Apres[3].BallonVy * s.Apres[3].BallonVy);
            Assert.Equal(0.0, s.Apres[3].BallonVy);
            Assert.True(s.Apres[3].BallonVx > 21.45 && avant > 21.45, "avant le contact, le ballon roule vers les x croissants à plus de 21,45 m/s");
            double apres = Math.Sqrt(s.Apres[4].BallonVx * s.Apres[4].BallonVx + s.Apres[4].BallonVy * s.Apres[4].BallonVy);
            Assert.Equal(0.3 * faits[0].ChampPropre("vitesse")!.EnReel(), apres, 2);
            Assert.Equal(30.0, Math.Atan2(s.Apres[4].BallonVy, s.Apres[4].BallonVx) * 180.0 / Math.PI, 9);
            Assert.Equal((0.0, 0.0), (s.Apres[4].Hauteur, s.Apres[4].BallonVz));
            // Il roule : à chaque trame jusqu'à sa reprise, il s'est éloigné du point du contact, toujours vers l'avant.
            Evenement suivant = faits[2];
            Assert.Equal(("controle", 10, "A"), (suivant.Genre, suivant.Joueur!.Value, suivant.Equipe));
            Assert.True(suivant.Pas >= 4 + 6, $"graine {graine} : second contrôle au pas {suivant.Pas}");
            for (long pas = 5; pas < suivant.Pas; pas++)
                Assert.True(t[pas].Ballon.Position.X > t[pas - 1].Ballon.Position.X && t[pas].Ballon.Position.Y > t[pas - 1].Ballon.Position.Y, $"graine {graine}, pas {pas} : le ballon raté ne continue pas vers l'avant, sur la gauche");
            // R57 : réaction de A10, 0,7 s (7 pas) après le raté du pas 4 ; il court vers le ballon qui roule au pas 11.
            Assert.NotEqual("\"ballon_libre\"", Motif(t[10], "A", 10));
            Assert.Equal("\"ballon_libre\"", Motif(t[11], "A", 10));
        }
    }

    [Fact(DisplayName = "R59 (tâche 2.2g), R63 : un ballon raté près de la ligne n'est plus « posé dehors » : il reste sur le terrain au pas du raté, roule, et s'il franchit la ligne c'est une sortie ordinaire, quelques pas plus tard, touche pour l'adversaire de celui qui a raté (z = −1 : dévié vers la ligne) ; dévié vers le terrain (z = +1), il ne sort pas")]
    public void R59_ControleRateVersLeDehors()
    {
        // A7 passe le long de la ligne de touche (à 0,5 m d'elle) vers A10 ; dans le journal, cette ligne est en y = −34.
        string racine = Essai("\"A\"", Tenu("A", 7), 12,
            Joueur("A", 7, "force_puis_fige", "[50, 33.5]", geste: Passe("[60, 33.5]", "10", "sol", "25")), Joueur("A", 10, "libre", poste: "[60, 33.5]"), Joueur("B", 4, "fige", "[61, 33.5]"));
        var dehors = Jouer(racine, "essai", 1, tirages: (0.99, -1.0));
        Evenement[] faits = Faits(dehors);
        Assert.Equal(("controle", 4L, "rate"), (faits[0].Genre, faits[0].Pas, faits[0].Issue));
        Assert.Equal("libre", EtatDuBallon(Trames(dehors)[4]));
        Evenement mort = faits.First(e => e.Genre == "ballon_mort");
        Assert.True(mort.Pas > 4, $"le ballon est sorti au pas {mort.Pas} : il ne doit plus sortir au pas même du raté");
        Assert.Equal((10, "A", "touche", "\"B\""), (mort.Joueur!.Value, mort.Equipe, mort.Issue, Champ(mort, "equipe_remise")));
        Assert.Equal(-3400, mort.Position!.Value.Y);

        Evenement[] dedans = Faits(Jouer(racine, "essai", 1, tirages: (0.99, 1.0)));
        Assert.Equal("rate", dedans[0].Issue);
        Assert.DoesNotContain(dedans, e => e.Genre == "ballon_mort");
    }

    // ------------------------------------------------------------------ R58 : ballon à l'arrêt, égalités, CONTROLER demandé

    [Fact(DisplayName = "R58, Notations : ballon à l'arrêt, deux joueurs à égale distance. Même équipe : le plus petit numéro tente. Équipes différentes : un tirage du flux « physique » départage (les deux équipes gagnent selon la graine)")]
    public void R58_EgaliteStricte()
    {
        string ballon = "{ \"etat\": \"libre\", \"porteur\": null, \"position\": [52.5, 0], \"hauteur\": 0, \"vitesse\": [0, 0, 0], \"remise\": null }";
        string memeEquipe = Essai("\"A\"", ballon, 3, Joueur("A", 8, "libre", poste: "[52.5, 0.5]"), Joueur("A", 7, "libre", poste: "[52.5, -0.5]"));
        Evenement controle = Faits(Jouer(memeEquipe, "essai")).First();
        Assert.Equal(("controle", 1L, 7, "\"ballon_libre\""), (controle.Genre, controle.Pas, controle.Joueur!.Value, Champ(controle, "nature")));

        // Tâche 2.2b : sans marquage, sinon B7, sans ballon, marquerait A7 (R78) et quitterait l'égalité.
        string deuxEquipes = SansMarquage(Essai("\"A\"", ballon, 3, Joueur("A", 7, "libre", poste: "[52.5, 0.5]"), Joueur("B", 7, "libre", poste: "[52.5, -0.5]")));
        var equipes = Enumerable.Range(1, 20).Select(g => Faits(Jouer(deuxEquipes, "essai", g)).First().Equipe).ToArray();
        Assert.Contains("A", equipes);
        Assert.Contains("B", equipes);
        // Le tirage qui départage est le premier du flux « physique » : moins de 0,5, équipe A.
        Assert.Equal(Hasard.Flux(1, MoteurAgents.FluxPhysique).Unite() < 0.5 ? "A" : "B", equipes[0]);
    }

    [Fact(DisplayName = "R58, Notations (défaut relevé par le CTO), R59 [8] : une égalité entre deux équipes qu'un troisième joueur, plus proche, fait disparaître ne coûte aucun tirage ; et un ballon à l'arrêt est pris sans tirage (point 46 d) : B9 prend le ballon, issue « reussi », chance de rater 0, cause « aucune », le flux « physique » n'a rien lu. Témoin : sans B9, l'égalité entre A8 et B7 coûte un tirage, un seul")]
    public void R58_EgaliteDepasseeSansTirage()
    {
        string ballon = "{ \"etat\": \"libre\", \"porteur\": null, \"position\": [52.5, 0], \"hauteur\": 0, \"vitesse\": [0, 0, 0], \"remise\": null }";
        // A8 et B7 sont à 0,5 m du ballon, à égalité ; B9, vu après eux, est à 0,3 m : lui seul tente.
        string avec = Essai("\"A\"", ballon, 1, Joueur("A", 8, "libre", "[52.5, 0.5]"), Joueur("B", 7, "libre", "[52.5, -0.5]"), Joueur("B", 9, "libre", "[52.8, 0]"));
        string egalite = Essai("\"A\"", ballon, 1, Joueur("A", 8, "libre", "[52.5, 0.5]"), Joueur("B", 7, "libre", "[52.5, -0.5]"));
        for (long graine = 1; graine <= 20; graine++)
        {
            Suivi s = JouerEnLisantLEtat(avec, "B", 9, graine);
            Evenement controle = s.Evenements[0];
            Assert.Equal(("controle", 9, "B", "reussi", "\"ballon_libre\""), (controle.Genre, controle.Joueur!.Value, controle.Equipe, controle.Issue, Champ(controle, "nature")));
            Assert.Equal(("0.0000", "\"aucune\"", "0.00"), (Champ(controle, "chance_rate"), Champ(controle, "cause"), Champ(controle, "vitesse")));
            Assert.Equal(0, s.TiragesPhysique);

            Suivi temoin = JouerEnLisantLEtat(egalite, "A", 8, graine);
            Assert.Equal(("controle", "reussi"), (temoin.Evenements[0].Genre, temoin.Evenements[0].Issue));
            Assert.Equal(1, temoin.TiragesPhysique);
        }
    }

    [Fact(DisplayName = "R58, Notations : trois joueurs à égalité, un de A et deux de B : un seul tirage ; A gagne s'il est sous 0,5, sinon c'est le plus petit numéro de B, jamais l'autre")]
    public void R58_EgaliteATrois()
    {
        string ballon = "{ \"etat\": \"libre\", \"porteur\": null, \"position\": [52.5, 0], \"hauteur\": 0, \"vitesse\": [0, 0, 0], \"remise\": null }";
        // B3 et B4, figés plus haut, tiennent la limite du hors-jeu loin de A7 : sans eux, R26 (écriture du 2026-12-10) le ferait
        // reculer de la marge dès le pas 1, et il ne serait plus à égalité. Figés, ils ne disputent pas le ballon.
        // Tâche 2.2b : sans marquage, sinon B7 et B8, sans ballon, marqueraient A7 (R78) et quitteraient l'égalité.
        string racine = SansMarquage(Essai("\"A\"", ballon, 1, Joueur("A", 7, "libre", poste: "[52.5, 0.5]"), Joueur("B", 7, "libre", poste: "[52.5, -0.5]"), Joueur("B", 8, "libre", poste: "[53, 0]"),
            Joueur("B", 3, "fige", "[80, 20]"), Joueur("B", 4, "fige", "[80, -20]")));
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

    [Fact(DisplayName = "S24, R63, R65 à R67, R91, R93, R9 : le ballon sort en (50 ; 34) au pas 8 : « passe … sortie », « ballon_mort » (touche, remise à B), « possession » (remise) ; il continue, bute contre la limite en (50 ; 40) au pas 14 ; B6 sort du terrain (motif remise, 4,2 m/s), le ramasse au pas 52, le porte sur la ligne ; « remise_en_jeu » (touche) au pas 78 (81 avant la tâche 2.2b : B6 marque d'abord A7, R78) ; puis B6 joue la touche : une « passe » qui porte « remise » : touche. Le ballon n'a jamais sauté")]
    public void S24_Touche()
    {
        // Tâche 2.2e : réaction d'avant (0,3 s) ; le test éprouve la touche, et ses pas sont ceux de cette réaction.
        var lignes = Jouer(ReactionDAvant.Value, "s24");
        Evenement[] faits = Faits(lignes);
        Trame[] t = Trames(lignes);
        Assert.Equal(new[] { "passe", "ballon_mort", "possession", "remise_en_jeu" }, faits.Take(4).Select(e => e.Genre));
        // Tâche 1.4c1 : au pas qui suit la remise, B6 passe, sans attendre « controle.delai » ; la Physique écrit « remise » : touche.
        Evenement touche = faits.Skip(4).First(e => e.Genre == "passe");
        Assert.Equal((79L, 6, "B", "\"touche\"", "\"sol\""), (touche.Pas, touche.Joueur!.Value, touche.Equipe, Champ(touche, "remise"), Champ(touche, "trajectoire")));
        // R18 : « phase_arretee » au pas qui suit « ballon_mort », pour l'équipe qui remet ; la phase suivante au pas qui suit « remise_en_jeu ».
        // Les deux lignes portent le lieu de la remise (R66), pas l'endroit où le ballon roule.
        Evenement[] phases = lignes.OfType<Evenement>().Where(e => e.Genre == "phase").Take(3).ToArray();
        Assert.Equal(new[] { (1L, "A", "attaque_placee"), (9L, "B", "phase_arretee"), (79L, "B", "attaque_placee") }, phases.Select(e => (e.Pas, e.Equipe!, e.Issue!)));
        Assert.Equal(new PointCm(-250, -3400), phases[1].Position);

        // Le journal garde ses lignes : même point de sortie, sur la ligne. Seul le pas change (8 au lieu de 7 : le ballon freine plus fort).
        Assert.Equal((1L, 7, "A", "sortie", "null", "null", "8"), (faits[0].Pas, faits[0].Joueur!.Value, faits[0].Equipe, faits[0].Issue, Champ(faits[0], "vise"), Champ(faits[0], "touche_par"), Champ(faits[0], "pas_fin")));
        Assert.Equal("[-2.50,-34.00]", Champ(faits[0], "arrivee"));
        Assert.Equal((8L, 7, "A", "touche", "\"B\""), (faits[1].Pas, faits[1].Joueur!.Value, faits[1].Equipe, faits[1].Issue, Champ(faits[1], "equipe_remise")));
        Assert.Equal(new PointCm(-250, -3400), faits[1].Position);
        Assert.Equal((8L, (int?)null, "B", "remise", "7", new PointCm(-250, -3400)), (faits[2].Pas, faits[2].Joueur, faits[2].Equipe, faits[2].Issue, Champ(faits[2], "perdue_par"), faits[2].Position!.Value));
        Assert.Equal((78L, 6, "B", "jouee", "\"touche\"", new PointCm(-250, -3400)), (faits[3].Pas, faits[3].Joueur!.Value, faits[3].Equipe, faits[3].Issue, Champ(faits[3], "sorte"), faits[3].Position!.Value));

        // R91 : mort au franchissement, le ballon ne s'y fige plus. Au pas 8 il est déjà 55 cm derrière la ligne ;
        // il roule encore (11,7 m/s à la sortie), bute contre la limite, six mètres plus loin, au pas 14, et n'en bouge
        // plus tant que personne ne vient (valeurs de calculs/ballon.py : pas 8, pas 14, (50,0 ; 40,0)).
        Assert.All(Enumerable.Range(8, 70), pas => Assert.Equal("mort", EtatDuBallon(t[pas])));
        Assert.Equal(new PointCm(-250, -3455), t[8].Ballon.Position);
        Assert.InRange(Ecart(t[9].Ballon.Position, t[8].Ballon.Position), 1.10, 1.20);
        Assert.True(t[13].Ballon.Position.Y > -4000);
        Assert.All(Enumerable.Range(14, 38), pas => Assert.Equal(new PointCm(-250, -4000), t[pas].Ballon.Position));
        // Le champ « porteur » de la trame reste vide tant que le ballon est mort, même porté.
        Assert.All(Enumerable.Range(8, 70), pas => Assert.Equal("null", t[pas].Ballon.ChampsAjoutes[1].Valeur.EnJson()));

        // R93, R9 : B6 va le chercher. Motif « remise », au plus 4,2 m/s (42 cm par pas) ; il franchit la ligne de touche
        // sans dépasser la limite ; il ramasse le ballon au pas 52 (4,4 s après la sortie ; 54 avant la tâche 2.2b, où B6 ne marquait pas A7 avant la
        // sortie ; ballon.py, qui ne rejoue pas sa course d'avant la sortie : 4,7 s), dès qu'il est à « controle.rayon » (1 m) ; le ballon le suit alors pas à pas.
        Assert.Equal("\"remise\"", Motif(t[9], "B", 6));
        Assert.All(Enumerable.Range(10, 69), pas => Assert.True(Ecart(J(t[pas], "B", 6).Position, J(t[pas - 1], "B", 6).Position) <= 0.43));
        Assert.True(Ecart(J(t[51], "B", 6).Position, t[51].Ballon.Position) > 1.0);
        Assert.All(Enumerable.Range(52, 27), pas => Assert.Equal(J(t[pas], "B", 6).Position, t[pas].Ballon.Position));
        long plusLoin = Enumerable.Range(8, 71).Min(pas => J(t[pas], "B", 6).Position.Y);
        Assert.InRange(plusLoin, -4000, -3900);
        // R67 : la remise est jouée quand B6, ballon porté, est POSÉ sur le lieu de la remise, sur la ligne (7,0 s après la sortie, pas 78 ; 7,3 s avant la tâche 2.2b ; ballon.py : 7,4 s, pas 82, sans le marquage du début).
        Assert.NotEqual(new PointCm(-250, -3400), J(t[77], "B", 6).Position);
        Assert.Equal((new PointCm(-250, -3400), new PointCm(-250, -3400), "tenu"), (J(t[78], "B", 6).Position, t[78].Ballon.Position, EtatDuBallon(t[78])));
        // « Le ballon se téléporte » (avis de Raphaël) : entre la sortie et la touche jouée, il ne fait jamais plus de
        // 1,2 m en un pas (sa course), ni plus d'un mètre au ramassage (« controle.rayon »).
        Assert.All(Enumerable.Range(1, 78), pas => Assert.True(Ecart(t[pas].Ballon.Position, t[pas - 1].Ballon.Position) <= 1.5, $"Le ballon saute au pas {pas}."));
        // Aucun adversaire à moins de 9 m du lieu de la remise quand elle est jouée.
        Assert.All(new[] { 7, 8 }, n => Assert.True(Ecart(J(t[77], "A", n).Position, new PointCm(-250, -3400)) >= 9.0));

        // R4 : l'horloge de jeu effectif à la trame k est le nombre de trames 0 à k − 1 « tenu » ou « libre ». Elle
        // vaut 8 du pas 8 au pas 78 (arrêtée 70 pas), puis repart, jusqu'au ballon mort suivant.
        int Horloge(int k) => t.Take(k).Count(x => EtatDuBallon(x) is "tenu" or "libre");
        Assert.Equal((8, 8, 9, 10), (Horloge(8), Horloge(78), Horloge(79), Horloge(80)));
    }

    [Fact(DisplayName = "R66 : pendant le ballon mort, la cible d'un adversaire à moins de 9 m du lieu de la remise (et non du ballon, qui roule dehors) est repoussée à 9 m : A8, posté en (54 ; 31), à 5 m du lieu de la touche, s'écarte sur la même droite jusqu'à (57,2 ; 28,6)")]
    public void R66_AdversaireRepousse()
    {
        string racine = Depot.CopieDesDonnees();
        Depot.Remplacer(racine, "donnees/situations/s24.json", "45,\n        10", "54,\n        31");
        // Tâche 2.2b : sans marquage, pour que la cible repoussée soit celle de la photo (R78 la déplacerait d'abord).
        SansMarquage(racine);
        Trame[] t = Trames(Jouer(racine, "s24"));
        Assert.Equal(new PointCm(150, -3100), J(t[0], "A", 8).Position);
        // Lu au pas 50, pendant que B6 est dehors avec le ballon : la distance se mesure depuis le lieu de la remise, (50 ; 34).
        Assert.Equal(new PointCm(470, -2860), J(t[50], "A", 8).Position);
        Assert.InRange(Ecart(J(t[50], "A", 8).Position, new PointCm(-250, -3400)), 8.99, 9.01);
        Assert.True(Ecart(J(t[50], "A", 8).Position, t[50].Ballon.Position) > 12.0);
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

    [Fact(DisplayName = "R66, modifiée le 2026-12-11 : pendant un ballon mort dont la remise est attendue, la Décision lit le ballon au LIEU DE LA REMISE, pas là où il roule ou est porté ; hors de ce cas, à sa position")]
    public void R66_LaDecisionLitLeLieuDeLaRemise()
    {
        var donnees = new DonneesDuJeu(Depot.Racine);
        PhotoDeLInstant photo = MiseEnPlace.DepuisLeDepart(CommandeSituation.Entree(donnees, Moteur(), donnees.LireSituation("s24"), 1)).Photographier();
        var dehors = new BallonVu(BallonSurLeTerrain.Mort, null, null, -2.5, -40.0, 0.0, 0.0, 0.0, 0.0);
        // Ballon mort contre la limite, touche attendue en (−2,5 ; −34) : c'est ce lieu que la Décision lit.
        Assert.Equal((-2.5, -34.0), Jeu.Match.Agents.Decision.DecisionDesJoueurs.BallonLu(photo with { Ballon = dehors, RemiseAttendue = new RemiseVue("touche", "B", -2.5, -34.0, 8, 6) }));
        // Ballon mort sans remise attendue (fin de période) : sa position.
        Assert.Equal((-2.5, -40.0), Jeu.Match.Agents.Decision.DecisionDesJoueurs.BallonLu(photo with { Ballon = dehors, RemiseAttendue = null }));
        // Ballon en jeu : sa position, même si une remise traînait dans la photo.
        var libre = dehors with { Etat = BallonSurLeTerrain.Libre, X = 3.0, Y = 4.0 };
        Assert.Equal((3.0, 4.0), Jeu.Match.Agents.Decision.DecisionDesJoueurs.BallonLu(photo with { Ballon = libre, RemiseAttendue = new RemiseVue("touche", "B", -2.5, -34.0, 8, 6) }));
    }

    // ------------------------------------------------------------------ S25 (variante), R63, R64

    [Fact(DisplayName = "S25, variante, R63, R65, R91, R93 : la passe de B4 franchit sa propre ligne de but hors du cadre, en (105 ; 11), au pas 5 : « ballon_mort » (sortie_de_but), six mètres pour B bien que B ait touché le ballon en dernier ; le ballon roule jusqu'à la limite, en (111,0 ; 12,2), au pas 11 ; le gardien B1 sort le chercher, le porte en (99,5 ; 0), le remet au pas 114 (10,9 s après la sortie ; ballon.py, qui le fait courir à 3 m/s : 10,7 s ; pas 89 avant la tâche 2.1b, quand il courait à la vitesse de ses attributs) et joue le six mètres au pas 115 vers B4, son seul partenaire (R71, R50)")]
    public void S25_SixMetres()
    {
        var lignes = Jouer(Depot.Racine, "s25-passe");
        Evenement[] faits = Faits(lignes);
        Assert.Equal(new[] { "passe", "ballon_mort", "remise_en_jeu", "passe" }, faits.Take(4).Select(e => e.Genre));
        Assert.Equal((115L, 1, "B", "\"six_metres\"", "4"), (faits[3].Pas, faits[3].Joueur!.Value, faits[3].Equipe, Champ(faits[3], "remise"), Champ(faits[3], "vise")));
        Assert.Equal(("sortie", "[52.50,-11.00]", "5"), (faits[0].Issue, Champ(faits[0], "arrivee"), Champ(faits[0], "pas_fin")));
        Assert.Equal((5L, 4, "B", "sortie_de_but", "\"B\""), (faits[1].Pas, faits[1].Joueur!.Value, faits[1].Equipe, faits[1].Issue, Champ(faits[1], "equipe_remise")));
        Assert.Equal(new PointCm(5250, -1100), faits[1].Position);
        // B avait déjà la possession : aucune ligne « possession ».
        Assert.Equal((114L, 1, "B", "\"six_metres\""), (faits[2].Pas, faits[2].Joueur!.Value, faits[2].Equipe, Champ(faits[2], "sorte")));
        Assert.Equal(new PointCm(4700, 0), faits[2].Position);
        Trame[] t = Trames(lignes);
        // R91 : le ballon n'est plus posé d'un coup au point du six mètres. Il roule derrière la ligne et bute contre la
        // limite au pas 11, en (111,0 ; 12,2) (valeurs de calculs/ballon.py), sur la droite de la passe.
        Assert.Equal("mort", EtatDuBallon(t[5]));
        Assert.True(t[5].Ballon.Position.X > 5250 && t[5].Ballon.Position.X < 5350);
        Assert.All(Enumerable.Range(11, 20), pas => Assert.Equal(new PointCm(5850, -1220), t[pas].Ballon.Position));
        // R93, R9 : le gardien, tireur du six mètres, sort derrière sa ligne de but (motif « remise »), prend le ballon et le rapporte.
        Assert.Equal("\"remise\"", Motif(t[10], "B", 1));
        Assert.True(Enumerable.Range(5, 109).Max(pas => J(t[pas], "B", 1).Position.X) > 5700);
        Assert.Equal((new PointCm(4700, 0), new PointCm(4700, 0), "tenu"), (J(t[114], "B", 1).Position, t[114].Ballon.Position, EtatDuBallon(t[114])));
        Assert.All(Enumerable.Range(1, 114), pas => Assert.True(Ecart(t[pas].Ballon.Position, t[pas - 1].Ballon.Position) <= 1.5, $"Le ballon saute au pas {pas}."));
    }

    [Fact(DisplayName = "R64, R65, R66, R92, R93, R95 : une passe de B4 dans son propre but écrit « but » (joueur B4, pour A), « ballon_mort » (but) ; le ballon roule au fond du filet, 2 m derrière la ligne ; sans gardien, le tireur B10 va l'y chercher et le porte au centre ; coup d'envoi pour B ; la cible de A10 est ramenée dans son camp puis repoussée à 9,15 m du centre (le rond central), et le coup d'envoi l'attend")]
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
        int but = (int)faits[2].Pas, remise = (int)faits[3].Pas;
        // R92 : le ballon n'est plus posé au centre. Il est dans le filet dès le pas du but, roule jusqu'au fond
        // (2 m derrière la ligne, sur la droite de la passe : y = −2) et s'y arrête.
        Assert.InRange(t[but].Ballon.Position.X, 5250, 5450);
        Assert.Equal(new PointCm(5450, -200), t[but + 5].Ballon.Position);
        // R94 ne joue pas : B n'a pas de gardien. R93 seule : B10, tireur, va chercher le ballon dans le filet
        // (il sort du terrain derrière la ligne de but), puis le porte jusqu'au centre.
        Assert.Equal("\"remise\"", Motif(t[but + 1], "B", 10));
        int ramassage = Enumerable.Range(but, remise - but).First(pas => t[pas].Ballon.Position == J(t[pas], "B", 10).Position);
        Assert.True(J(t[ramassage], "B", 10).Position.X > 5250);
        Assert.All(Enumerable.Range(but + 5, ramassage - but - 5), pas => Assert.Equal(new PointCm(5450, -200), t[pas].Ballon.Position));
        Assert.All(Enumerable.Range(ramassage, remise - ramassage + 1), pas => Assert.Equal(J(t[pas], "B", 10).Position, t[pas].Ballon.Position));
        Assert.All(Enumerable.Range(but, remise - but), pas => Assert.Equal("mort", EtatDuBallon(t[pas])));
        Assert.All(Enumerable.Range(1, remise), pas => Assert.True(Ecart(t[pas].Ballon.Position, t[pas - 1].Ballon.Position) <= 1.5, $"Le ballon saute au pas {pas}."));
        // A10 visait (89 ; 0), dans le camp de B : ramené sur la ligne médiane, donc sur le centre, puis repoussé de 9,15 m
        // vers son but (« engagement.rayon_rond », R95 ; 9 m avant le 2026-12-11). Il y est avant le coup d'envoi.
        Assert.Equal(new PointCm(-915, 0), J(t[remise], "A", 10).Position);
    }

    [Theory(DisplayName = "R63, R64 : ballon lancé par une situation, sans dernier joueur. Ligne de touche : « ballon_mort » (touche), remise à personne. Ligne de but dans le cadre : « but » pour l'équipe qui attaque ce but. Au-dessus de la barre : sortie de but, six mètres pour l'équipe qui défend. R91, R92 : le ballon finit sa course contre la limite, 6 m derrière la ligne, ou au fond du filet, 2 m derrière ; personne ne vient")]
    [InlineData("[0, 12, 0]", "ballon_mort", "touche", "null", -2500, -1500, -2500, -2100)]
    [InlineData("[20, 0, 0]", "but", "but", "\"B\"", 3000, 0, 3200, 0)]
    [InlineData("[20, 0, 20]", "ballon_mort", "sortie_de_but", "\"B\"", 3000, 0, 3600, 0)]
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
        // Arrêté contre la limite ou le filet, il est retombé au sol et n'en bouge plus.
        Assert.Equal(0, fin.Ballon.HauteurCm);
        Assert.Equal(fin.Ballon.Position, Trames(lignes)[^20].Ballon.Position);
        // R91 : un ballon qui a buté en l'air tombe droit et ne rebondit pas : une fois arrêté au sol, sa hauteur ne remonte plus.
        Trame[] toutes = Trames(lignes);
        int bute = Enumerable.Range(1, toutes.Length - 1).First(k => toutes[k].Ballon.Position == fin.Ballon.Position);
        Assert.All(Enumerable.Range(bute + 1, toutes.Length - bute - 1), k => Assert.True(toutes[k].Ballon.HauteurCm <= toutes[k - 1].Ballon.HauteurCm, $"Le ballon remonte au pas {k}."));
        // Personne pour la tirer : la remise attend, rien d'autre n'est écrit.
        Assert.DoesNotContain(faits, e => e.Genre == "remise_en_jeu");
    }

    // ------------------------------------------------------------------ S26 : hors-jeu (R62)

    [Fact(DisplayName = "S26, R62, R65 : A10, derrière l'avant-dernier adversaire au pas de la frappe, touche le ballon en premier : « hors_jeu », « ballon_mort » (hors_jeu), « passe … hors_jeu », « possession » (remise) ; le ballon reste au sol au point du contact, (74,6 ; 0) (74,3 avant la tâche 2.1e : A10 attend désormais le ballon en freinant) ; coup franc pour B en (80 ; 0) : B4 vient prendre le ballon, le porte au lieu du coup franc, et le joue par une « passe » qui porte « remise » : coup_franc (R91, R93)")]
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
            // R91 : le joueur signalé arrête le ballon, qui reste au sol, à l'arrêt, au point du contact (il n'est plus posé d'un coup en (80 ; 0)).
            Trame[] t = Trames(lignes);
            Assert.Equal("[22.09,0.00]", Champ(faits[2], "arrivee"));
            Assert.Equal(("mort", new PointCm(2209, 0), 0L), (EtatDuBallon(t[pas]), t[pas].Ballon.Position, t[pas].Ballon.HauteurCm));
            Assert.Equal(new PointCm(2209, 0), t[pas + 20].Ballon.Position);
            // R93 : B4 le ramasse, puis le porte au lieu du coup franc, où la remise est jouée.
            int remise = (int)faits[4].Pas;
            Assert.Equal((new PointCm(2750, 0), new PointCm(2750, 0)), (J(t[remise], "B", 4).Position, t[remise].Ballon.Position));
            Assert.Equal(J(t[remise - 5], "B", 4).Position, t[remise - 5].Ballon.Position);
            Assert.All(Enumerable.Range((int)pas + 1, remise - (int)pas), k => Assert.True(Ecart(t[k].Ballon.Position, t[k - 1].Ballon.Position) <= 1.5, $"Le ballon saute au pas {k}."));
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

    [Fact(DisplayName = "R4 : le temps passé ballon mort ne compte pas, même quand le ballon roule dehors ou qu'on le rapporte. Réglé à 30 dans S24 : 8 pas avant la touche, 70 pas d'arrêt (73 avant la tâche 2.2b), la période finit au pas 100, quand 30 trames « tenu » ou « libre » précèdent")]
    public void R4_LeBallonMortNeComptePas()
    {
        // Tâche 2.2e : réaction d'avant (0,3 s), comme S24_Touche.
        string racine = AvecLaReactionDAvant(Depot.CopieDesDonnees());
        EcrireReglage(racine, "match.jeu_effectif_par_periode", "30");
        var lignes = Jouer(racine, "s24");
        Evenement fin = Faits(lignes).Single(e => e.Genre == "fin_de_periode");
        Assert.Equal(100L, fin.Pas);
        Assert.Equal(30, Trames(lignes).Take(100).Count(t => EtatDuBallon(t) is "tenu" or "libre"));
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

        // S24 : le ballon sort au pas 8, où le jeu effectif atteint 8.
        racine = Depot.CopieDesDonnees();
        EcrireReglage(racine, "match.jeu_effectif_par_periode", "8");
        faits = Faits(Jouer(racine, "s24"));
        Assert.Equal(new[] { "passe", "ballon_mort", "possession", "fin_de_periode" }, faits.Select(e => e.Genre));
        Assert.Equal(("touche", 8L), (faits[1].Issue, faits[3].Pas));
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
    [InlineData("s03-b", "1dd1.7426.5248", true)]
    [InlineData("s22", "d37d.c7fe.fd9b", true)]
    // Tâche 2.2g : S23 impose les deux tirages de son premier contrôle ; les graines 1 et 2 y donnent le même journal.
    [InlineData("s23", "d8de.6a3f.bcdf", false)]
    [InlineData("s24", "55a1.73c0.2703", true)]
    [InlineData("s25-passe", "4982.e100.a1da", true)]
    [InlineData("s26", "d364.1e8a.7a24", true)]
    public void EmpreintesDesSituations(string situation, string empreinte, bool tirage)
    {
        string Empreinte(long graine) => ((Fin)Jouer(Depot.Racine, situation, graine)[^1]).Empreinte;
        Assert.Equal(empreinte, Empreinte(1));
        Assert.Equal(empreinte, Empreinte(1));
        if (tirage) Assert.NotEqual(empreinte, Empreinte(2));
        else Assert.Equal(empreinte, Empreinte(2));
    }

    // ------------------------------------------------------------------ fin d'une situation (Conventions communes, R66)

    [Theory(DisplayName = "Fin de situation : chacune des 87 situations du dépôt se ferme comme une période au dernier pas de sa durée, et nulle part ailleurs : « ballon_mort » (fin_de_periode, remise à personne) puis « fin_de_periode » (periode_1) ; seule « fin_de_periode » si le ballon est déjà mort ou s'il n'y a pas de ballon ; dernière trame : ballon mort ; empreinte du LISEZMOI")]
    // Le banc de tirs (lot 26) : la scène que R229 et R230 reprennent ; empreinte lue par « ./simu situation banc-tir-essai --graine 1 ».
    [InlineData("banc-tir-essai", "196d.450b.3556")]
    [InlineData("immobile", "b30e.835c.11d7")]
    [InlineData("s01-cible-dehors", "6d3c.c992.8086")]
    [InlineData("s01-vitesse-90", "179a.f6da.2db1")]
    [InlineData("s01", "9f24.376f.ae93")]
    [InlineData("s02", "1d22.445b.1471")]
    [InlineData("s03-b", "1dd1.7426.5248")]
    [InlineData("s03", "21de.5fd3.ac45")]
    [InlineData("s04", "b529.8cec.06e8")]
    [InlineData("s05-hauteur-1", "9694.1f06.6302")]
    [InlineData("s05-hauteur-5", "9e01.8e08.70ba")]
    [InlineData("s05-ligne-1", "4ac1.d538.08f3")]
    [InlineData("s05-ligne-5", "7d46.3645.8fd9")]
    [InlineData("s06-compacite-1", "55f8.291b.c009")]
    [InlineData("s06-compacite-5", "c676.d404.f997")]
    [InlineData("s07-largeur-1", "b5ab.2eb1.e60a")]
    [InlineData("s07-largeur-5", "8748.7bd0.16e8")]
    [InlineData("s08", "4974.57fc.05a4")]
    [InlineData("s09-rayon-1", "3a04.9c00.4e18")]
    [InlineData("s09-rayon-5", "f7dc.649d.482c")]
    [InlineData("s10-rigueur-1", "874d.6bef.431f")]
    [InlineData("s10-rigueur-5", "b070.8a46.8d99")]
    [InlineData("s22", "d37d.c7fe.fd9b")]
    [InlineData("s23", "d8de.6a3f.bcdf")]
    [InlineData("s24", "55a1.73c0.2703")]
    [InlineData("s25-passe", "4982.e100.a1da")]
    [InlineData("s26", "d364.1e8a.7a24")]
    [InlineData("s36", "3dbb.9be5.cce1")]
    // Tâche 1.4b : le tir et le gardien provisoire.
    [InlineData("s16", "4773.674a.ab6e")]
    [InlineData("s17", "ecb8.78f5.e34a")]
    [InlineData("s25", "9fcf.6e83.632f")]
    [InlineData("s27", "92a2.eb32.95d6")]
    [InlineData("s27-engagement", "def4.6450.fdd7")]
    [InlineData("s28", "a5b5.dbe6.a971")]
    [InlineData("s42", "4170.561e.3b2c")]
    [InlineData("s42-arret", "6a06.b1b7.7f91")]
    [InlineData("s42-non-cadre", "994a.fdde.7e54")]
    [InlineData("s42-pression", "ee01.7f10.2640")]
    // Tâche 1.4c1 : la décision du porteur.
    [InlineData("s11", "38be.c2fc.755e")]
    [InlineData("s12-qualite-10", "fdaf.3411.7832")]
    [InlineData("s12-qualite-90", "2750.5c05.36ad")]
    [InlineData("s13-risque-1", "bf8e.ecbb.26ec")]
    [InlineData("s13-risque-5", "ee42.4cd2.bc87")]
    [InlineData("s14-courte", "c222.bf25.ea02")]
    [InlineData("s14-longue", "958e.05df.25c7")]
    [InlineData("s15-vision-10", "5056.f3f5.e8f0")]
    [InlineData("s15-vision-90", "5e8d.3e3e.7952")]
    [InlineData("s18-tirs-de-loin-1", "65e3.96ca.b130")]
    [InlineData("s18-tirs-de-loin-5", "d3b9.5fe2.6724")]
    [InlineData("s19-centre-1", "f476.d0df.1ad2")]
    [InlineData("s19-centre-5", "bdd2.af65.dcb8")]
    [InlineData("s20-adversaire", "acd9.b0e3.766e")]
    [InlineData("s20", "9611.0115.1b79")]
    [InlineData("s21-un-adversaire", "3568.5d27.24b7")]
    [InlineData("s21", "9054.b2db.90f7")]
    [InlineData("s40", "35e1.b94f.50b5")]
    [InlineData("s41", "16cf.370c.cb37")]
    // Usure de la temporisation (sous R45, 2026-12-12) : le blocage de la graine 18, avec et sans usure.
    [InlineData("s43", "d1e9.61fe.49a4")]
    [InlineData("s43-blocage-sans-usure", "c35e.ecc8.9c83")]
    // Tâche 2.2g : les cinq situations du banc d'essai du contrôle.
    [InlineData("s44", "c57c.3684.dc14")]
    [InlineData("s45", "228a.8f42.1ca8")]
    [InlineData("s46", "3164.43d6.eff7")]
    [InlineData("s47", "f965.c02c.f0d3")]
    [InlineData("s48", "652c.bbe0.aa20")]
    [InlineData("s49", "8abb.7bb0.b06c")]
    [InlineData("s50", "e1aa.37c7.34ee")]
    [InlineData("s50-cran-3", "3c5e.9c7b.4585")]
    [InlineData("s50-sans-axe", "af36.1a87.9022")]
    [InlineData("s51", "0e92.682c.94d4")]
    // Retouche de l'axe du 2026-12-14 : S50 « ballon-bas », S60 et ses trois variantes.
    [InlineData("s50-ballon-bas", "319a.0f9a.b300")]
    // R114 (2026-12-15) : le tacle du carré 5 au pas 25, au pas même de la passe du 10, est sans objet ; s55 retrouve
    // l'empreinte d'avant la tâche 2.3c (790e.eb30.5f07 de la tâche 2.3c à R114).
    [InlineData("s55", "8390.94a2.f204")]
    [InlineData("s55-derriere", "f260.10e4.f1a7")]
    [InlineData("s55-fort", "2004.698f.36c3")]
    [InlineData("s55-sans-anticipation", "7487.d504.07c2")]
    // S56 reposée le 2026-12-15 (point 99) : A au cran 1 de rayon_liberte, places au centimètre, variante « s56-part ».
    [InlineData("s56", "a9b7.a210.3a61")]
    [InlineData("s56-fort", "dc55.f9e0.1eb4")]
    [InlineData("s56-part", "2408.a8cb.da0f")]
    [InlineData("s60", "9ddb.673b.2016")]
    [InlineData("s60-sans-prise", "35e3.4447.ce62")]
    [InlineData("s60-passe", "0178.b287.5b7c")]
    [InlineData("s60-passe-sans-prise", "aad7.524a.0c18")]
    // Tâche 2.2a2 : le défenseur désigné.
    [InlineData("s29", "9b11.1465.fd9d")]
    [InlineData("s29-loin", "1de7.20da.c423")]
    [InlineData("s30-coupe", "a54e.74d5.1e17")]
    [InlineData("s30-pressing-1", "16d1.1bdd.5819")]
    // Tâche 2.2b : la ligne, le marquage, la couverture.
    [InlineData("s37-serrage-1", "21a4.03c9.9671")]
    [InlineData("s37-serrage-5", "8ec6.3353.4794")]
    [InlineData("s38", "4813.b639.2ec6")]
    // Tâches 2.3a et 2.3b : le duel au sol et la faute.
    [InlineData("s31-force", "6dd2.00c5.8b09")]
    [InlineData("s31-force-gagne", "4a53.c787.38db")]
    // Retouche (d) du 2026-12-15 : le geste forcé compte comme la décision de son pas (8feb.58f9.89fc avant).
    [InlineData("s33-force", "adf6.cbd4.8e3e")]
    [InlineData("s33-force-perdu", "adf3.f029.4126")]
    [InlineData("s34-force", "a813.eb34.2dcf")]
    [InlineData("s34-force-surface", "eb1f.92d5.7f83")]
    // Tâche 2.3c : le défenseur tacle (R80), retarde (R102), le porteur dribble (R47), le battu revient (R103).
    [InlineData("s30-pressing-5", "7212.df82.5ea3")]
    [InlineData("s31", "e501.d776.9704")]
    [InlineData("s32-agressivite-1", "7794.7e21.1112")]
    [InlineData("s32-agressivite-5", "d4d9.3f22.5d78")]
    [InlineData("s33", "21d5.171c.b2db")]
    [InlineData("s34", "2b7d.050c.255a")]
    [InlineData("s34-surface", "a677.ef18.1dad")]
    [InlineData("s53", "97b1.0853.3a30")]
    [InlineData("s53-couvert", "5fb3.ddbc.cedc")]
    [InlineData("s53-dernier", "4c36.b54c.92bb")]
    [InlineData("s54", "4420.c3e2.1f54")]
    [InlineData("s54-sans-retour", "f2bb.b07a.990c")]
    // R114 (2026-12-15) : on ne tacle pas un ballon déjà parti.
    [InlineData("s61", "7400.fbca.7c3c")]
    [InlineData("s61-avant", "fd35.8452.069e")]
    [InlineData("s61-avant-faute", "a3b2.bfa5.a79d")]
    [InlineData("s61-centre", "49d5.8372.d3a0")]
    [InlineData("s61-conduite", "7221.a76e.2462")]
    [InlineData("s61-degagement", "dda2.ec37.acc7")]
    [InlineData("s61-jambes", "cd05.f901.139b")]
    [InlineData("s61-sans-tacle", "7400.fbca.7c3c")]
    [InlineData("s61-tir", "b021.8c99.6ea1")]
    // R106 et R107 (2026-12-15) : compenser un partenaire dépassé, la ligne revient en courant.
    [InlineData("s57", "8ec6.b6cf.9b8e")]
    [InlineData("s57-ligne", "23f8.1d6e.254c")]
    [InlineData("s57-ligne-sans-compensation", "3910.9be0.a13e")]
    [InlineData("s57-sans-compensation", "b34b.4097.4e94")]
    [InlineData("s62", "80ad.96cd.ec30")]
    [InlineData("s62-sans-compensation", "ea53.1492.2e61")]
    [InlineData("s62-seul", "b4ee.6ccf.ad2b")]
    [InlineData("s63", "51ab.75ff.3d12")]
    [InlineData("s63-sans-regle", "b884.df5f.89d9")]
    [InlineData("s63-arret", "43f3.8425.9609")]
    [InlineData("s63-arret-sans-regle", "43f3.8425.9609")]
    [InlineData("s63-miroir", "5944.1b49.084a")]
    // Retouche du va-et-vient de R115 (tour 2), éteinte par défaut depuis le 2026-12-15 (décision de Raphaël) : S64 l'allume
    // par sa clé « regles_allumees » ; sa variante « regle-du-15 » joue le moteur du jeu.
    [InlineData("s64", "2744.ec03.b153")]
    [InlineData("s64-regle-du-15", "a288.1143.fe76")]
    // Tâche 2.4 (le jeu de tête) : S35, jamais écrite jusque-là, et ses quatre variantes ; S58 et ses deux variantes. R112 (la
    // couverture de celui qui va au duel, 2026-12-15) a changé s14-courte (4ff3.f5b4.24e3 avant), s14-longue (2038.a02a.cf62),
    // s34 (c321.144c.38df), s35 (af19.1a8e.fdee), s35-30m (45a9.d254.1b99), s58 (0703.3aaf.542c) et s58-duel (d316.179e.866f) ;
    // MoteurAgents.SansCouvertureDuDuel les retrouve toutes (tests/references/empreintes-avant-couverture-du-duel.json).
    [InlineData("s35", "f63e.91a1.bf16")]
    [InlineData("s35-sans-b", "dc5a.6784.9153")]
    [InlineData("s35-gardien", "3e8e.225f.ba78")]
    [InlineData("s35-gardien-duel", "5881.1f54.4551")]
    [InlineData("s35-30m", "eefc.8517.e863")]
    [InlineData("s58", "034f.1c48.8d7d")]
    [InlineData("s58-duel", "71af.c9ab.ebfe")]
    [InlineData("s58-sans-regle", "265b.f9cf.07c5")]
    // R113 (2026-12-15, tirer de loin faute de mieux) : S59 et ses trois variantes. Changent avec R113 : s14-courte (f981.87a1.f44c) et
    // s14-longue (1673.baff.0eff), où un porteur tire de repli ; et, par le seul champ « repli » de la ligne « tir » (« non »), s16
    // (d50b.1c16.b898), s17 (6c79.4158.8644), s18-tirs-de-loin-5 (11c1.5297.a747), s25 (f5a5.9d71.3d00), s27 (a7c1.833b.37cd),
    // s27-engagement (871c.1b91.7304), s34-surface (2634.5add.ac10), s35-gardien-duel (0e69.37f6.5e79), s35-sans-b (6886.243a.e147),
    // s42 (f3e4.e982.0e7c), s42-arret (aa41.f0b6.0213), s42-non-cadre (9907.f680.9005), s42-pression (3237.7d0d.6f51),
    // s60-passe-sans-prise (42bb.0f32.f9c0), s61-tir (0621.8d42.d11a) ; MoteurAgents.SansTirDeRepli les retrouve toutes
    // (tests/references/empreintes-avant-tir-de-repli.json).
    [InlineData("s59", "e81f.5e3f.0e7e")]
    [InlineData("s59-sans-regle", "0aba.9775.20fa")]
    [InlineData("s59-axe-ouvert", "34c1.15b2.2b6b")]
    [InlineData("s59-cran-1", "20f5.aba9.537e")]
    // Cycle 2.6, lot 1 (R116 à R118, fermer les lignes, 2026-12-16) : S65 à S70 et leurs variantes ; les règles sont éteintes par
    // défaut, les scènes les allument par « regles_allumees » ; aucune autre situation ne change.
    [InlineData("s65", "1d30.ce08.b6fa")]
    [InlineData("s65-appel", "d787.64ff.7321")]
    [InlineData("s65-sans-regle", "941d.eca9.8d0a")]
    [InlineData("s65-serrage-1", "5149.89d9.d91d")]
    [InlineData("s65-serrage-5", "f706.9b63.2bee")]
    [InlineData("s66", "d7e4.c164.6e7f")]
    [InlineData("s66-chacun-pour-soi", "5c6f.c89f.e003")]
    [InlineData("s66-sans-regle", "445d.2d99.cb59")]
    [InlineData("s67", "599d.f885.efe8")]
    [InlineData("s67-doublon", "2c21.da13.37dd")]
    [InlineData("s67-sans-regle", "dba8.de21.b965")]
    [InlineData("s68", "8c24.4f62.5f88")]
    [InlineData("s68-sans-regle", "b865.d28e.4ca6")]
    [InlineData("s69", "4739.0834.eb49")]
    [InlineData("s69-seul", "7542.5bde.7e5a")]
    [InlineData("s70", "26b9.d889.3349")]
    [InlineData("s70-sans-regle", "148d.509b.49a8")]
    [InlineData("s71", "4f7b.9532.b710")]
    [InlineData("s71-seul", "bac4.6f75.a8e4")]
    [InlineData("s71-seul-sans-regle", "c1d9.5e57.6499")]
    [InlineData("s72", "3a4f.6a8b.53c7")]
    [InlineData("s72-appel", "50ce.3f2f.5650")]
    [InlineData("s72-cote", "513e.4450.589d")]
    [InlineData("s72-cote-sans-regle", "012e.450d.6918")]
    [InlineData("s72-deux-menaces", "eba6.356d.e192")]
    [InlineData("s72-sans-regle", "5e36.7448.b04b")]
    [InlineData("s73", "acb5.ed8a.539a")]
    [InlineData("s73-conduite", "0354.3ebf.7f5d")]
    [InlineData("s73-sans-regle", "ae10.5a03.1d01")]
    [InlineData("s74", "d374.3247.da99")]
    [InlineData("s74-appel", "3326.85ce.0ba0")]
    [InlineData("s74-appel-sans-regle", "92b9.cbd2.fc99")]
    [InlineData("s74-sans-regle", "9e5b.90bf.dbb1")]
    [InlineData("s75", "1f3f.ec7d.f5d6")]
    [InlineData("s75-lot-1-seul", "b634.edea.d7ef")]
    [InlineData("s75-sans-profondeur", "3525.e226.4f66")]
    [InlineData("s76", "be47.309f.7d18")]
    [InlineData("s76-effort-5", "deb7.2761.cbd1")]
    [InlineData("s76-il-avance", "15c9.3a31.4a20")]
    [InlineData("s76-il-avance-sans-regle", "5b78.42e2.8b1b")]
    [InlineData("s76-sans-regle", "deb7.2761.cbd1")]
    [InlineData("s77", "564d.24b0.a5b6")]
    [InlineData("s77-il-fuit", "668e.980a.f22c")]
    [InlineData("s77-il-fuit-sans-regle", "668e.980a.f22c")]
    [InlineData("s77-sans-regle", "4f7b.9532.b710")]
    [InlineData("s78", "633c.72cc.9e2c")]
    [InlineData("s78-ailier", "e2ec.f6c6.2b55")]
    [InlineData("s78-ailier-sans-regle", "ebf5.beb8.840a")]
    [InlineData("s78-conduite", "ec19.ea67.fcc6")]
    [InlineData("s78-cote", "86c3.7687.bf28")]
    [InlineData("s78-cote-sans-regle", "a3af.6e34.4292")]
    [InlineData("s78-sans-regle", "4f7b.9532.b710")]
    // Chantier 1 de l'audit (R126 à R130, pressing sur la passe, 2026-12-20) : quatorze situations.
    [InlineData("s76-il-avance-engage", "a33c.e444.cadb")]
    [InlineData("s76-sans-regle-engage", "3f79.2ddb.64d6")]
    [InlineData("s78-conduite-engage", "dfd3.ca21.5720")]
    [InlineData("s79", "62de.0a92.2d46")]
    [InlineData("s79-en-retard", "fcf0.9ad5.6356")]
    [InlineData("s79-isolee", "3321.3fee.2540")]
    [InlineData("s79-laterale", "c75b.1807.2e83")]
    [InlineData("s79-loin", "5b40.ff09.0034")]
    [InlineData("s79-loin-cran-5", "2d99.8630.814b")]
    [InlineData("s79-retrait", "6bc5.8314.6c7c")]
    [InlineData("s79-sans-regle", "5b32.9c1f.6cdb")]
    [InlineData("s80", "e30d.2d97.51f8")]
    [InlineData("s80-il-fuit", "668e.980a.f22c")]
    [InlineData("s80-sans-regle", "8346.62a1.f743")]
    // Chantier 2 de l'audit (R131 à R139, le tir et le gardien, 2026-12-20) : vingt-quatre situations, S81 à S87 et leurs variantes.
    [InlineData("s81", "52a9.72f8.374a")]
    [InlineData("s81-pression", "315f.ffcd.ed79")]
    [InlineData("s81-sans-regle", "2b01.7236.fd05")]
    [InlineData("s81-vitesse-23", "ad3c.65f0.7826")]
    [InlineData("s81-vitesse-23-sans-regle", "06ed.e9e3.3696")]
    [InlineData("s82", "0ebe.08cb.921f")]
    [InlineData("s82-ambidextre", "79bc.ba39.c12f")]
    [InlineData("s82-gauche", "084e.a8d2.dc15")]
    [InlineData("s83", "dc8c.7a4c.bdd8")]
    [InlineData("s83-defenseur", "63a7.ad7c.d016")]
    [InlineData("s83-gardien-decale", "541b.88e0.526e")]
    [InlineData("s83-reflexes-20", "bbd5.871c.400e")]
    [InlineData("s83-reflexes-80", "707a.a7f2.d72f")]
    [InlineData("s84", "bdd8.6f0f.18a0")]
    [InlineData("s84-sans-regle", "90a5.0baa.bdc2")]
    [InlineData("s85", "d0b0.109b.d039")]
    [InlineData("s85-pas-seul", "9121.c9ad.d8c5")]
    [InlineData("s85-sans-regle", "cb7f.78eb.681c")]
    [InlineData("s86", "4146.8f18.77dc")]
    [InlineData("s86-attaquant-devant", "32f0.06cf.6b6e")]
    [InlineData("s86-sans-regle", "6a94.b84c.82ab")]
    [InlineData("s87", "6647.93bd.1db3")]
    [InlineData("s87-loin", "85d8.38b4.496e")]
    [InlineData("s87-sans-monter", "76eb.50af.c3e6")]
    [InlineData("s88", "805a.1f9a.e8e0")]
    [InlineData("s88-sans-regle", "8606.e809.aaa6")]
    [InlineData("s88-unite-seule", "805a.1f9a.e8e0")]
    [InlineData("s89", "f9ce.f156.aa9b")]
    [InlineData("s89-cote-ouvert", "2dd9.86ef.1566")]
    [InlineData("s89-sans-course", "f9ce.f156.aa9b")]
    [InlineData("s90", "e5df.479a.b226")]
    [InlineData("s90-sans-attente", "e5df.479a.b226")]
    [InlineData("s90-immobile", "d30e.be29.b397")]
    [InlineData("s91", "8c00.8d93.00d9")]
    [InlineData("s91-rapide", "672a.7c48.31f9")]
    [InlineData("s91-sans-course", "8c00.8d93.00d9")]
    [InlineData("s92", "a52c.1a6f.91da")]
    [InlineData("s92-couvert", "9f56.fcc4.f32f")]
    [InlineData("s92-sans-regle", "606e.f90f.b09b")]
    [InlineData("s92-couvert-sans-regle", "9c32.8cfd.f609")]
    [InlineData("s93", "bb8f.980d.8173")]
    [InlineData("s93-seul", "cbf4.b516.c5d6")]
    [InlineData("s93-presse", "88a0.52a4.a95e")]
    [InlineData("s93-sans-regle", "d6ae.1e95.cafe")]
    [InlineData("s94-il-arrive", "8db8.604a.3391")]
    [InlineData("s94-il-reste", "8d6b.5f60.3a7a")]
    [InlineData("s94-sans-regle", "aef6.32aa.41e3")]
    [InlineData("s84-entre-poteaux", "3c76.3716.e32a")]
    [InlineData("s95", "bcdc.7108.42df")]
    [InlineData("s95-presse", "c24a.7c8a.e82c")]
    [InlineData("s95-sans-regle", "e2ef.a69d.e580")]
    [InlineData("s96", "d460.26a4.6687")]
    [InlineData("s96-dernier", "c1fd.4561.9c03")]
    [InlineData("s96-seul", "ac07.9318.ef9a")]
    [InlineData("s96-il-conduit", "5aa5.836a.6a9a")]
    [InlineData("s96-il-conduit-vite", "69b5.af57.b8f0")]
    [InlineData("s96-sans-regle", "a51f.a540.3099")]
    [InlineData("s97", "b33c.3c72.a829")]
    [InlineData("s97-il-repart", "9c04.0f2b.3c07")]
    [InlineData("s97-sans-regle", "81d1.2c8d.d38d")]
    [InlineData("s98", "aa66.1070.1cc2")]
    [InlineData("s98-sans-regle", "2006.b582.bc84")]
    [InlineData("s99", "e8c2.5bac.d953")]
    [InlineData("s99-de-cote", "ae5f.d4d1.1b49")]
    [InlineData("s99-elimine", "9d1e.ea07.eaca")]
    [InlineData("s99-sans-regle", "c33b.19d1.e90a")]
    [InlineData("s100", "411b.2223.4be2")]
    [InlineData("s100-passe", "bc0d.dea8.5214")]
    [InlineData("s100-sans-regle", "411b.2223.4be2")]
    [InlineData("s101", "f521.3d46.d23d")]
    [InlineData("s101-axe", "ad6f.6cdf.8c0b")]
    [InlineData("s101-ligne", "72cb.266e.4432")]
    [InlineData("s101-loin", "f636.e58a.52d7")]
    [InlineData("s101-sans-regle", "5d5e.452c.9474")]
    [InlineData("s102", "1fa8.facd.0907")]
    [InlineData("s102-retour", "103d.1432.c33d")]
    [InlineData("s102-sans-regle", "e90f.6b26.f1e6")]
    [InlineData("s103", "5b62.7437.d7b6")]
    [InlineData("s103-reflexes-20", "5b62.7437.d7b6")]
    [InlineData("s103-reflexes-80", "5b62.7437.d7b6")]
    [InlineData("s104", "fb3a.d5f4.db92")]
    [InlineData("s104-haut", "48ca.f516.5872")]
    [InlineData("s104-haut-sans-regle", "e92f.bf4e.bd3a")]
    [InlineData("s104-sans-regle", "228d.ae27.3bb6")]
    [InlineData("s104-vitesse-18", "7bd9.b25b.2c56")]
    [InlineData("s104-vitesse-18-sans-regle", "83bd.d944.ea44")]
    [InlineData("s104-z2", "0c7b.7e30.a071")]
    [InlineData("s104-z2-sans-regle", "f64f.bf88.d8ab")]
    [InlineData("s105", "b21c.0c9a.2300")]
    [InlineData("s105-aile", "9a35.60a7.689a")]
    [InlineData("s105-aile-sans-regle", "350d.e679.b084")]
    [InlineData("s105-cran-5", "d342.8215.0768")]
    [InlineData("s105-sans-regle", "635b.0cd2.571e")]
    [InlineData("s106", "45c7.1206.1baf")]
    [InlineData("s106-il-file", "b875.b84a.003f")]
    [InlineData("s106-il-file-sans-regle", "b875.b84a.003f")]
    [InlineData("s106-ligne", "8bcb.8505.8480")]
    [InlineData("s106-ligne-sans-regle", "3256.d710.5056")]
    [InlineData("s106-sans-regle", "11af.dd59.b61f")]
    [InlineData("s107-bon", "2520.0164.f7cb")]
    [InlineData("s107-mauvais", "899b.c699.303f")]
    [InlineData("s107-sans-regle", "f25e.ceb8.0686")]
    [InlineData("s108", "712f.73ad.2ab5")]
    [InlineData("s108-11", "d055.24fa.2e66")]
    [InlineData("s108-4", "9513.755c.589d")]
    [InlineData("s108-8", "d63f.813e.b8c9")]
    [InlineData("s108-cote", "0b4f.8959.a98e")]
    [InlineData("s108-il-avance", "cc55.1bca.2d1d")]
    [InlineData("s108-loin", "1de5.ef04.1f11")]
    [InlineData("s110", "eeca.447c.8247")]
    [InlineData("s110-aile-fermee", "6c62.6751.6677")]
    [InlineData("s110-sans-suite", "932a.4a02.47dc")]
    [InlineData("s111-attendre", "c343.f94d.9032")]
    [InlineData("s111-ressortir", "4ee6.1ed9.5aba")]
    [InlineData("s112", "35c2.41f7.7141")]
    [InlineData("s112-dribbleur", "dce3.bb9b.bd7c")]
    [InlineData("s112-il-arrive", "37ad.6c20.552c")]
    [InlineData("s112-pas-couvert", "12a2.8df9.6613")]
    [InlineData("s112-sans-regle", "501c.5479.83aa")]
    [InlineData("s113", "ded6.6fcf.7b1c")]
    [InlineData("s113-pas-couvert", "3e74.57e4.dec5")]
    [InlineData("s113-sans-regle", "36d0.e095.d673")]
    [InlineData("s114", "316a.78e6.1c70")]
    [InlineData("s114-sans-regle", "316a.78e6.1c70")]
    [InlineData("s115", "2f4a.8c76.0ed3")]
    [InlineData("s115-sans-mur", "c471.26db.0229")]
    [InlineData("s115-sans-regle", "abd0.b776.1e86")]
    [InlineData("s116", "7bc7.fbfd.7b08")]
    [InlineData("s116-sans-regle", "9fd5.242a.f7cc")]
    // Reprise du 2026-12-21 du lot « valeur de la possession » (le duel prévu « comme le moteur », DP1 à DP5) : S117 et ses deux variantes.
    [InlineData("s117", "a1a3.e5a8.bca2")]
    [InlineData("s117-ancien-duel", "b6eb.99ae.3f14")]
    [InlineData("s117-seul", "d495.4f78.3da4")]
    // Chantier 5, « contacts et duels » (R170 à R173, 2026-12-21) : S118 à S121 et leurs variantes, vingt-deux situations.
    [InlineData("s118", "9072.407c.28ef")]
    [InlineData("s118-grand", "53db.bdcc.7e9f")]
    [InlineData("s118-petit", "399e.b3ed.31cb")]
    [InlineData("s118-sans-regle", "cd72.02fd.26df")]
    [InlineData("s118-tous-grands", "cd72.02fd.26df")]
    [InlineData("s118-tous-grands-sans-regle", "cd72.02fd.26df")]
    [InlineData("s119", "d0f3.7db7.2a76")]
    [InlineData("s119-miroir", "acde.d54d.1d8d")]
    [InlineData("s119-sans-regle", "0b0b.5c0a.2d00")]
    [InlineData("s119-trop-loin", "2b01.1458.cdcb")]
    [InlineData("s119-trop-loin-sans-regle", "2b01.1458.cdcb")]
    [InlineData("s120", "422f.8bd7.a421")]
    [InlineData("s120-de-dos", "0f29.7d3f.c438")]
    [InlineData("s120-de-face", "b1d6.d1c1.49a6")]
    [InlineData("s120-il-arrive", "27ca.f46c.e208")]
    [InlineData("s120-pas-de-faute", "b1d6.d1c1.49a6")]
    [InlineData("s120-sans-regle", "f189.7d66.7d6d")]
    [InlineData("s120-surface", "60d1.1e85.f10c")]
    [InlineData("s121", "774f.f791.b0e7")]
    [InlineData("s121-dans-sa-surface", "a61b.2d35.0fe8")]
    [InlineData("s121-pas-de-faute", "3982.fb58.fbf3")]
    [InlineData("s121-sans-regle", "3982.fb58.fbf3")]
    [InlineData("s122-demarque", "0009.06f9.3390")]
    [InlineData("s122-loin", "ae13.7f7a.4fd4")]
    [InlineData("s122-sans-regle", "da0d.71ba.5503")]
    [InlineData("s122", "da0d.71ba.5503")]
    [InlineData("s123-ferme", "63bf.54c5.2486")]
    [InlineData("s123-sans-regle", "9405.6a4e.5262")]
    [InlineData("s123", "b2b1.cb4c.6730")]
    [InlineData("s124-sans-regle", "57c4.2799.5730")]
    [InlineData("s124", "a3ef.650d.ef77")]
    [InlineData("s125-personne", "a40f.533d.9935")]
    [InlineData("s125-sans-regle", "99fe.c3ef.d848")]
    [InlineData("s125-seul", "1967.d1e1.f56f")]
    [InlineData("s125", "99fe.c3ef.d848")]
    [InlineData("s127-au-centre", "ef10.3ac3.8632")]
    [InlineData("s127-sans-regle", "3c21.4824.331a")]
    [InlineData("s127", "5d92.4056.6319")]
    [InlineData("s128-couvert", "5b38.81e0.166f")]
    [InlineData("s128-sans-regle", "0e40.252c.484d")]
    [InlineData("s128", "0e40.252c.484d")]
    [InlineData("s129-contact-sans-regle", "3286.a896.86a3")]
    [InlineData("s129-contact", "ba25.a4b4.d125")]
    [InlineData("s129-sans-regle", "7115.3bd9.17f5")]
    [InlineData("s129", "5f7c.eba5.1ae2")]
    [InlineData("s130-dernier-sans-regle", "09b0.07f7.c3cc")]
    [InlineData("s130-dernier", "8407.0a6e.c759")]
    [InlineData("s130-egaux-sans-regle", "7044.2f1f.7fca")]
    [InlineData("s130-egaux", "5ba7.2f51.177f")]
    [InlineData("s130-fort-de-dos-sans-regle", "2b59.61d7.edf5")]
    [InlineData("s130-fort-de-dos", "4060.f94b.978c")]
    [InlineData("s130-fort-sans-regle", "fd5b.236f.03f3")]
    [InlineData("s130-fort", "fd5b.236f.03f3")]
    [InlineData("s130-sans-regle", "b649.84a9.7992")]
    [InlineData("s130", "5ba7.2f51.177f")]
    [InlineData("s131-s110", "eeca.447c.8247")]
    [InlineData("s131-s112", "0c24.fa00.ac97")]
    [InlineData("s131-s115", "2f4a.8c76.0ed3")]
    [InlineData("s131-s117", "77db.292f.3d39")]
    [InlineData("s131-s88", "805a.1f9a.e8e0")]
    [InlineData("s131-s90", "e5df.479a.b226")]
    [InlineData("s109", "33c5.5532.84f0")]
    [InlineData("s109-gardien-fort", "5ed0.7d7c.8747")]
    [InlineData("s132", "f4d2.aafd.58f1")]
    [InlineData("s132-sans-regle", "e908.dbfa.cb17")]
    [InlineData("s133", "2f66.892e.3865")]
    [InlineData("s133-exterieur", "7bb4.b892.dd52")]
    [InlineData("s133-sans-regle", "2f66.892e.3865")]
    [InlineData("s134", "7647.9d01.efab")]
    [InlineData("s134-gardien-decale", "4c3f.7cc9.f46b")]
    [InlineData("s134-impose", "7b4a.4adf.2072")]
    [InlineData("s134-sans-regle", "f973.67fd.e82b")]
    [InlineData("s135", "e1c2.5842.936c")]
    [InlineData("s135-cran-1", "47b4.0707.de8c")]
    [InlineData("s135-cran-5", "686c.00bb.f615")]
    [InlineData("s135-sans-regle", "47b4.0707.de8c")]
    [InlineData("s136", "ca17.0327.cc44")]
    [InlineData("s136-aile", "024f.f8ce.3132")]
    [InlineData("s136-cran-1", "ce59.199f.30c6")]
    [InlineData("s136-il-le-suit", "3a8f.b5ee.3180")]
    [InlineData("s136-sans-regle", "ce59.199f.30c6")]
    [InlineData("s137", "e96f.a04f.e3c3")]
    [InlineData("s137-ballon-passe", "b5f7.0dba.110e")]
    [InlineData("s137-cran-1", "4a30.b90e.05e1")]
    [InlineData("s137-sans-regle", "4a30.b90e.05e1")]
    [InlineData("s137-seul", "feec.4ead.e75f")]
    [InlineData("s138", "916b.7bac.1968")]
    [InlineData("s138-decrochage", "2df3.38ea.d0d8")]
    [InlineData("s138-defense", "916b.7bac.1968")]
    [InlineData("s138-interieur", "6104.9624.dac5")]
    [InlineData("s138-largeur", "5aaf.43fe.08ad")]
    [InlineData("s138-profondeur", "12e4.bfbd.6153")]
    [InlineData("s138-sans-regle", "916b.7bac.1968")]
    [InlineData("s139-s108", "712f.73ad.2ab5")]
    [InlineData("s139-s122", "ff14.9d9f.a6f7")]
    [InlineData("s139-s123", "b2b1.cb4c.6730")]
    [InlineData("s139-s127", "5d92.4056.6319")]
    [InlineData("s139-s85", "d0b0.109b.d039")]
    [InlineData("s140", "736f.48b4.7118")]
    [InlineData("s140-sans-regle", "3f5f.1d6a.15fa")]
    [InlineData("s140-seul", "b516.e53c.54f0")]
    [InlineData("s140-en-retrait", "6306.673c.0cc5")]
    [InlineData("s141", "59f1.6f69.4456")]
    [InlineData("s141-sans-regle", "b36b.4e99.e20d")]
    [InlineData("s141-r193-seule", "2389.337b.2c46")]
    [InlineData("s141-coupee", "d8f6.2e3f.89ac")]
    [InlineData("s142", "6422.5b7d.5a13")]
    [InlineData("s142-sans-regle", "d093.7aa6.4620")]
    [InlineData("s143", "cfc5.f50d.bc5b")]
    [InlineData("s143-vers-le-ballon", "e556.a691.720c")]
    [InlineData("s143-pret", "f4d2.aafd.58f1")]
    [InlineData("s143-sans-regle", "ca89.7a4b.85ed")]
    [InlineData("s144", "2cef.4cb9.0bdb")]
    [InlineData("s144-sans-regle", "12c9.72be.f356")]
    [InlineData("s146-s85", "d0b0.109b.d039")]
    [InlineData("s146-s86", "4146.8f18.77dc")]
    [InlineData("s146-s87", "6647.93bd.1db3")]
    [InlineData("s146-s101", "3626.6f5e.7888")]
    [InlineData("s146-s108", "c2f5.e812.25b1")]
    [InlineData("s146-s132", "f4d2.aafd.58f1")]
    [InlineData("s146-s133", "2f66.892e.3865")]
    [InlineData("s147", "44f4.e04c.946f")]
    [InlineData("s147-coupee", "6468.92e4.5426")]
    [InlineData("s147-en-retrait", "8fcc.3480.2d00")]
    [InlineData("s147-en-retrait-sans-regle", "8fcc.3480.2d00")]
    [InlineData("s147-sans-regle", "8cb8.751e.dd29")]
    [InlineData("s148", "d8bf.25d3.755d")]
    [InlineData("s148-depasse", "086a.629c.3568")]
    [InlineData("s148-depasse-sans-regle", "1180.6875.fdf8")]
    [InlineData("s148-loin-du-but", "314e.15fb.49dc")]
    [InlineData("s148-sans-regle", "c73d.ee81.a5c4")]
    [InlineData("s149", "7fdd.a695.6e47")]
    [InlineData("s149-sans-regle", "b0be.ffad.0486")]
    [InlineData("s151", "3188.544f.d7cc")]
    [InlineData("s151-camp-adverse", "92ff.4156.3fa4")]
    [InlineData("s151-cran-1", "631f.9aaf.7b2c")]
    [InlineData("s151-cran-1-sans-regle", "e36f.73ba.f18c")]
    [InlineData("s151-cran-5", "3188.544f.d7cc")]
    [InlineData("s151-cran-5-sans-regle", "3188.544f.d7cc")]
    [InlineData("s151-reste-devant", "24e1.16a1.285c")]
    [InlineData("s151-sans-regle", "631f.9aaf.7b2c")]
    [InlineData("s152-s50", "e1aa.37c7.34ee")]
    [InlineData("s152-s79", "62de.0a92.2d46")]
    [InlineData("s152-s85", "d0b0.109b.d039")]
    [InlineData("s152-s86", "4146.8f18.77dc")]
    [InlineData("s152-s87", "6647.93bd.1db3")]
    [InlineData("s152-s95", "e77e.1b00.3ca4")]
    [InlineData("s152-s96", "d460.26a4.6687")]
    [InlineData("s152-s97", "b33c.3c72.a829")]
    [InlineData("s152-s98", "aa66.1070.1cc2")]
    [InlineData("s152-s99", "e8c2.5bac.d953")]
    [InlineData("s152-s100", "51df.cbdc.46bd")]
    [InlineData("s152-s101", "f521.3d46.d23d")]
    [InlineData("s152-s102", "1fa8.facd.0907")]
    [InlineData("s152-s105", "b21c.0c9a.2300")]
    [InlineData("s152-s127", "5d92.4056.6319")]
    [InlineData("s152-s128", "0e40.252c.484d")]
    [InlineData("s152-s129", "3d72.a6a7.483e")]
    [InlineData("s152-s140", "736f.48b4.7118")]
    [InlineData("s152-s141", "59f1.6f69.4456")]
    [InlineData("s152-s142", "6422.5b7d.5a13")]
    [InlineData("s153-dehors", "b6ae.03a2.7c88")]
    [InlineData("s153-limite", "a295.70db.4068")]
    [InlineData("s153-sans-regle", "6ef4.a668.764d")]
    [InlineData("s153", "43a3.c04f.d277")]
    [InlineData("s154-attaquant", "eeb3.8581.6bf3")]
    [InlineData("s154-autre-cote", "861c.ef92.0327")]
    [InlineData("s154-gardien", "78d0.5c23.4f9a")]
    [InlineData("s154-personne", "7f3f.7c90.787e")]
    [InlineData("s154-sans-regle", "c4aa.f245.9532")]
    [InlineData("s154", "afb5.8dbb.4ddc")]
    [InlineData("s155-repousse-sans-regle", "867c.717c.5c73")]
    [InlineData("s155-repousse", "51c9.dd28.d81e")]
    [InlineData("s155-revient", "444d.3d5e.cc9f")]
    [InlineData("s155", "0912.94a5.36c9")]
    [InlineData("s156-presse", "8cb6.1567.98cc")]
    [InlineData("s156-sans-regle", "bc2d.78ec.80a6")]
    [InlineData("s156", "ad90.2e64.1c2d")]
    [InlineData("s157-loin", "d417.47ed.19e8")]
    [InlineData("s157-sa-surface", "283b.e18f.3c41")]
    [InlineData("s157-sans-regle", "d26e.a3f3.3cba")]
    [InlineData("s157", "6683.c8d7.f046")]
    [InlineData("s158-hors-jeu", "1749.63af.0696")]
    [InlineData("s158-loin", "8b13.999b.71f1")]
    [InlineData("s158-partenaires", "5f7a.33af.d60d")]
    [InlineData("s158-sans-mur", "dc92.7008.d6c1")]
    [InlineData("s158-sans-regle", "739a.23d9.cf84")]
    [InlineData("s158", "a196.4353.bfce")]
    [InlineData("s159-hors-jeu", "3f0a.9df1.9367")]
    [InlineData("s159-sans-regle", "277c.dee1.71a0")]
    [InlineData("s159", "4d24.3be1.42cc")]
    [InlineData("s160-de-dos", "0da9.4a52.2376")]
    [InlineData("s160-deuxieme", "3401.b715.fbcb")]
    [InlineData("s160-prometteuse", "517a.a04c.53d5")]
    [InlineData("s160-rien", "da69.a4c9.c925")]
    [InlineData("s160-sans-regle", "47ea.797e.9ffe")]
    [InlineData("s160-surface", "f346.d731.6bf0")]
    [InlineData("s160", "13fc.318e.def1")]
    [InlineData("s161-sans-regle", "f6a9.bc79.1602")]
    [InlineData("s161", "a4fc.1dcf.3c31")]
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

    [Fact(DisplayName = "Fin de situation : le dépôt a 539 situations (538, plus la scène du banc de tirs, « banc-tir-essai » ; les 538 : 499, plus les trente-neuf du lot 15, « coups de pied arrêtés et cartons » : S153 et ses trois variantes, S154 et ses cinq variantes, S155 et ses trois variantes, S156 et ses deux variantes, S157 et ses trois variantes, S158 et ses cinq variantes, S159 et ses deux variantes, S160 et ses six variantes, S161 et sa variante ; S162 est un test, sans fichier ; les 499 : 459, dont les vingt-trois du lot 13 dites ensuite, plus les quarante du lot 14, « fermer le tireur » : S147 et ses quatre variantes, S148 et ses quatre variantes, S149 et sa variante, S151 et ses sept variantes, et les vingt scènes d'avant rejouées de S152 ; S150 est un test direct du modèle du tir, sans fichier ; les 459 : 436, dont les trente-cinq du lot 12 dites ensuite, plus les vingt-trois du lot 13, « le gardien au moment du tir » : S140 et ses trois variantes, S141 et ses trois variantes, S142 et sa variante, S143 et ses trois variantes, S144 et sa variante, et les sept scènes d'avant rejouées de S146 ; S145 est un test du moteur, sans fichier ; les 436 : 401, plus les trente-cinq du lot 12, « gardien, visée, soutien » : S132 et sa variante, S133 et ses deux variantes, S134 et ses trois variantes, S135 et ses trois variantes, S136 et ses quatre variantes, S137 et ses quatre variantes, S138 et ses six variantes, les cinq scènes de S139 ; 401 : 362, plus les trente-neuf du lot « jeu ouvert » : S122 et ses trois variantes, S123 et ses deux variantes, S124 et sa variante, S125 et ses trois variantes, S127 et ses deux variantes, S128 et ses deux variantes, S129 et ses trois variantes, S130 et ses neuf variantes, les six scènes de S131 ; 362 : 340, plus les vingt-deux du chantier 5, « contacts et duels » : S118 et ses cinq variantes, S119 et ses quatre variantes, S120 et ses six variantes, S121 et ses trois variantes ; 340 : 337, plus les trois de la reprise du lot « valeur de la possession » : S117 et ses deux variantes ; 337 : 317, plus les vingt du lot « valeur de la possession » : S110 et ses deux variantes, les deux scènes de S111, S112 et ses quatre variantes, S113 et ses deux variantes, S114 et sa variante, S115 et ses deux variantes, S116 et sa variante ; 317 : 283, plus les trente-quatre du lot de corrections du diagnostic : S103 et ses deux variantes, S104 et ses sept variantes, S105 et ses quatre variantes, S106 et ses cinq variantes, les trois variantes de S107, S108 et ses six variantes, S109 et sa variante ; 283 : 253, plus les trente du chantier 4 de l'audit, la défense collective : S95 à S102 avec leurs variantes et s84-entre-poteaux ; 253 : 230, plus les vingt-trois du chantier 3 de l'audit, la valeur du jeu du porteur : S88 et ses deux variantes, S89 et ses deux variantes, S90 et ses deux variantes, S91 et ses deux variantes, S92 et ses trois variantes, S93 et ses trois variantes, et les trois variantes de S94 ; 230 : 206, plus les vingt-quatre du chantier 2 de l'audit, le tir et le gardien : S81 et ses quatre variantes, S82 et ses deux variantes, S83 et ses quatre variantes, S84 et sa variante, S85 et ses deux variantes, S86 et ses deux variantes, S87 et ses deux variantes ; 206 : 192, plus les quatorze du chantier 1 de l'audit, pressing sur la passe : S79 et ses sept variantes, S80 et ses deux variantes, et les variantes « engage » de « s76-sans-regle », « s76-il-avance » et « s78-conduite » ; 192 : 157, plus les trente-cinq du cycle 2.6, lot 2 : S71 et ses deux variantes, S72 et ses cinq variantes, S73 et ses deux variantes, S74 et ses trois variantes, S75 et ses deux variantes, S76 et ses quatre variantes, S77 et ses trois variantes, S78 et ses six variantes ; 157 : 140, plus les dix-sept du cycle 2.6, lot 1 : S65 et ses quatre variantes, S66, S67 et leurs deux variantes, S68, S69 et S70 et leur variante ; 140 : 136, plus les quatre de R113 : S59 et ses trois variantes ; 136 : 128, plus les huit du jeu de tête de la tâche 2.4 : S35 et ses quatre variantes, S58 et ses deux variantes ; 128 : 126, plus les deux de la retouche du va-et-vient de R115 : S64 et sa variante « regle-du-15 » ; 126 : 121, plus les cinq de R115 du 2026-12-15 : S63 et ses quatre variantes ; 121 : 114, plus les sept de R106 et R107 du 2026-12-15 : S57 et ses trois variantes, S62 et ses deux variantes ; 114 : 105, plus les neuf de R114 : S61 et ses huit variantes ; 105 : 93, plus les douze de la tâche 2.3c : s30-pressing-5, s31, s32-agressivite-1 et -5, s33, s34 et s34-surface, s53 et ses deux variantes, s54 et sa variante ; 93 : 65, plus les cinq du banc d'essai du contrôle, S44 à S48, tâche 2.2g, plus les cinq de « protéger l'axe », S49 à S51 et les deux variantes de S50, 2026-12-13, plus les cinq de la retouche du 2026-12-14 : « s50-ballon-bas », S60 et ses trois variantes, plus les cinq de la tâche 2.2i, « anticiper une passe » : S55 et ses deux variantes, S56 et sa variante, plus « s55-derriere », correction du point de coupe du 2026-12-14, plus « s56-part », S56 reposée le 2026-12-15, plus les six du duel au sol et de la faute, tâches 2.3a et 2.3b : s31-force et sa variante, s33-force et sa variante, s34-force et sa variante), toutes dans le test de fermeture ci-dessus")]
    public void FinDeSituation_AucuneSituationOubliee()
    {
        string[] duTest = typeof(TestsDuBallonJoue).GetMethod(nameof(FinDeSituation_ToutesLesSituations))!
            .GetCustomAttributesData().Where(a => a.AttributeType == typeof(InlineDataAttribute))
            .Select(a => (string)((IEnumerable<System.Reflection.CustomAttributeTypedArgument>)a.ConstructorArguments[0].Value!).First().Value!).OrderBy(n => n, StringComparer.Ordinal).ToArray();
        Assert.Equal(539, duTest.Length);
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
        Assert.Equal(("touche", "periode_1", 120L), (e[0].Issue, e[1].Issue, e[1].Pas));
        Assert.True(e[0].Pas < 100);
        Trame[] t = Trames(lignes);
        Assert.Equal(("mort", "mort", t[119].Ballon.Position), (EtatDuBallon(t[119]), EtatDuBallon(t[120]), t[120].Ballon.Position));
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
