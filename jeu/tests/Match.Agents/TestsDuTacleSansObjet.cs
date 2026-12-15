using Jeu.Commande;
using Jeu.Commande.Commandes;
using Jeu.Donnees;
using Jeu.Match.Agents;
using Jeu.Match.Agents.Etat;
using Jeu.Match.Agents.Physique;
using Jeu.Match.Contrat;
using Jeu.Mesures;
using Jeu.Noyau;
using Xunit;

namespace Jeu.Tests.Agents;

/// <summary>
/// R114 (2026-12-15, décision de Raphaël) : on ne tacle pas un ballon déjà parti. Un TACLER dont le porteur visé a, au même
/// pas, une frappe acceptée (PASSER, CENTRER, DEGAGER, TIRER) est sans objet : ni duel, ni ligne, ni tirage, ni faute, ni
/// élimination, ni marque « en retour », ni délai de R84. Le tacle résolu un pas plus tôt reste un vrai duel. Situations :
/// S61 et ses huit variantes (specs/moteur-de-match/01-etapes-1-2.md, tableau des situations). Aucun test ne porte sur un
/// nombre de tacles : seul « duels au sol au pas d'une frappe du même porteur » doit valoir 0, c'est un test de logique.
/// </summary>
public class TestsDuTacleSansObjet
{
    private sealed class Partie
    {
        public required List<LigneDuJournal> Lignes { get; init; }
        public required MoteurAgents Moteur { get; init; }
        public Evenement[] Evenements => Lignes.OfType<Evenement>().ToArray();
        public Trame[] Trames => Lignes.OfType<Trame>().ToArray();
        public string Empreinte => ((Fin)Lignes[^1]).Empreinte;
        public Trame Trame(long pas) => Trames.Single(t => t.Pas == pas);
    }

    private static Partie Jouer(string racine, string situation, long graine = 1, IDecision? decision = null, bool sansTacle = false,
        List<PhotoDeLInstant>? photos = null)
    {
        var donnees = new DonneesDuJeu(racine);
        // « photos » : un espion qui voit chaque photo et rend « rien » (les annonces de la vraie Décision passent).
        var moteur = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus, decision, photos == null ? null : p => { photos.Add(p); return null!; }) { SansTacleNiDribble = sansTacle };
        EntreeDuMatch entree = CommandeSituation.Entree(donnees, new MoteurAgents(Moteurs.ReglagesTactiquesNonLus), donnees.LireSituation(situation), graine);
        return new Partie { Lignes = JournalDuMatch.Jouer(moteur, entree).Select(l => l.Ligne).ToList(), Moteur = moteur };
    }

    private static JoueurDeTrame Joueur(Trame t, string equipe, int numero) => (equipe == "A" ? t.JoueursA : t.JoueursB).Single(j => j.Numero == numero);
    private static string Motif(Trame t, string equipe, int numero) => Joueur(t, equipe, numero).ChampsAjoutes[0].Valeur.EnJson();
    private static string GesteDe(Trame t, string equipe, int numero) => Joueur(t, equipe, numero).ChampsAjoutes[1].Valeur.EnJson();
    private static string EtatDuBallon(Trame t) => t.Ballon.ChampsAjoutes.Single(c => c.Nom == "etat").Valeur.EnTexte();

    // ------------------------------------------------------------------ S61 : tacle et frappe au même pas

    [Theory(DisplayName = "R114, test 1 (S61 et les variantes centre, degagement, tir) : la ligne de frappe de A7 est datée du pas 1 ; aucune ligne « duel », « faute » ni « anomalie_technique » ; B4 n'a jamais le motif elimine ni retour, ni la marque « en retour » de R103 (lue dans la photo) ; au pas 1 la trame ne montre pas son TACLER (aucune trace) ; au pas 2 il redécide sur un ballon libre. Graines 1, 2 et 3")]
    [InlineData("s61", "passe", "PASSER", 1L)]
    [InlineData("s61", "passe", "PASSER", 2L)]
    [InlineData("s61", "passe", "PASSER", 3L)]
    [InlineData("s61-centre", "centre", "CENTRER", 1L)]
    [InlineData("s61-centre", "centre", "CENTRER", 2L)]
    [InlineData("s61-degagement", "degagement", "DEGAGER", 1L)]
    [InlineData("s61-degagement", "degagement", "DEGAGER", 2L)]
    [InlineData("s61-tir", "tir", "TIRER", 1L)]
    [InlineData("s61-tir", "tir", "TIRER", 2L)]
    public void R114_FrappeEtTacleAuMemePas(string situation, string genre, string geste, long graine)
    {
        var photos = new List<PhotoDeLInstant>();
        Partie p = Jouer(Depot.Racine, situation, graine, photos: photos);
        Evenement frappe = p.Evenements.Single(e => e.Genre == genre);
        Assert.Equal((1L, "A", 7), (frappe.Pas, frappe.Equipe, frappe.Joueur!.Value));
        Assert.DoesNotContain(p.Evenements, e => e.Genre is "duel" or "faute" or PhysiqueDuPas.GenreAnomalie);
        Assert.All(p.Trames, t => Assert.DoesNotContain(Motif(t, "B", 4), new[] { "\"elimine\"", "\"retour\"" }));
        // « Ni en retour » (R114) : la marque de R103, que pose un duel perdu, lue aussi dans la photo. Le motif « retour » est
        // propre à R103 (R107 ne change que l'allure, tour 2 du 2026-12-15) : les deux lectures disent la même chose.
        Assert.NotEmpty(photos);
        Assert.All(photos, ph => Assert.Null(ph.Joueurs.Single(j => j.Equipe == "B" && j.Numero == 4).EnRetourContre));
        Assert.Equal($"\"{geste}\"", GesteDe(p.Trame(1), "A", 7));
        Assert.Equal("null", GesteDe(p.Trame(1), "B", 4));
        Assert.Equal("libre", EtatDuBallon(p.Trame(1)));
        Assert.NotEqual("null", Motif(p.Trame(2), "B", 4));
        Assert.Equal(1L, p.Moteur.CompteursDesDuels!.TaclesSansObjet);
    }

    [Fact(DisplayName = "R114, S61 : B4, à 1,30 m de A7 et à 1,2 m de la ligne de passe (plus que controle.rayon), ne touche pas le ballon (aucune ligne « controle » de B4) ; A10 reçoit la passe ; B4 au pas 1 n'est pas figé : il bouge (motif cadrage, puis marquage)")]
    public void R114_S61_LaPassePart()
    {
        Partie p = Jouer(Depot.Racine, "s61");
        Assert.DoesNotContain(p.Evenements, e => e.Genre == "controle" && e.Equipe == "B");
        Evenement passe = p.Evenements.Single(e => e.Genre == "passe");
        Assert.Equal("recue", passe.Issue);
        Assert.Equal(new PointCm(-200, -120), Joueur(p.Trame(0), "B", 4).Position);
        Assert.NotEqual(Joueur(p.Trame(0), "B", 4).Position, Joueur(p.Trame(1), "B", 4).Position);
    }

    [Theory(DisplayName = "R114, test 2 (aucun tirage consommé) : S61 et S61 sans le TACLER forcé (s61-sans-tacle) ont la même empreinte, graines 1 à 10 ; le tacle forcé n'a pas de tirages imposés (erreur « tiree ») : un duel aurait pris un tirage dans le flux « arbitre »")]
    [InlineData(1L)]
    [InlineData(2L)]
    [InlineData(3L)]
    [InlineData(4L)]
    [InlineData(5L)]
    [InlineData(6L)]
    [InlineData(7L)]
    [InlineData(8L)]
    [InlineData(9L)]
    [InlineData(10L)]
    public void R114_AucuneTrace(long graine)
    {
        Assert.Equal(Jouer(Depot.Racine, "s61-sans-tacle", graine).Empreinte, Jouer(Depot.Racine, "s61", graine).Empreinte);
    }

    [Fact(DisplayName = "R114, test 3 (ballon au pied) : s61-conduite, A7 conduit au pas même du tacle : duel comme avant R114, issue selon les tirages imposés (0,99 ; 0,20) : « duel » ballon_gagne au pas 1, puis « possession » (tacle) ; aucun tacle sans objet")]
    public void R114_ConduiteAuMemePas()
    {
        Partie p = Jouer(Depot.Racine, "s61-conduite");
        Evenement[] pas1 = p.Evenements.Where(e => e.Pas == 1 && e.Genre != "phase").ToArray();
        Assert.Equal(new[] { "duel", "possession" }, pas1.Select(e => e.Genre));
        Assert.Equal(("ballon_gagne", "B", 4, "tacle"), (pas1[0].Issue, pas1[0].Equipe, pas1[0].Joueur!.Value, pas1[1].Issue));
        Assert.Equal(0L, p.Moteur.CompteursDesDuels!.TaclesSansObjet);
    }

    [Fact(DisplayName = "R114, test 4 (un pas avant) : s61-avant, tirages (0,99 ; 0,99) : « duel » defenseur_elimine au pas 1, B4 motif elimine du pas 1 au pas 10, puis la passe de A7 au pas 2, qui file à travers lui ; aucun tacle sans objet")]
    public void R114_TacleUnPasAvant()
    {
        Partie p = Jouer(Depot.Racine, "s61-avant");
        Evenement duel = p.Evenements.Single(e => e.Genre == "duel");
        Assert.Equal((1L, "defenseur_elimine", 7), (duel.Pas, duel.Issue, duel.Joueur!.Value));
        Assert.Equal(2L, p.Evenements.Single(e => e.Genre == "passe").Pas);
        for (long pas = 1; pas <= 10; pas++) Assert.Equal("\"elimine\"", Motif(p.Trame(pas), "B", 4));
        Assert.NotEqual("\"elimine\"", Motif(p.Trame(11), "B", 4));
        Assert.DoesNotContain(p.Evenements, e => e.Genre == "controle" && e.Equipe == "B");
        Assert.Equal(0L, p.Moteur.CompteursDesDuels!.TaclesSansObjet);
    }

    [Fact(DisplayName = "R114, test 4 (un pas avant, faute) : s61-avant-faute, tirages (0 ; 0,5) : au pas 1, « duel » (faute), « faute » (B4 sur A7), « ballon_mort » (faute) ; aucune passe : au pas 2, le PASSER écrit dans le fichier est refusé (le ballon est mort), une anomalie attendue de la situation forcée")]
    public void R114_TacleUnPasAvantFaute()
    {
        Partie p = Jouer(Depot.Racine, "s61-avant-faute");
        Evenement[] pas1 = p.Evenements.Where(e => e.Pas == 1 && e.Genre != "phase").ToArray();
        Assert.Equal(new[] { "duel", "faute", "ballon_mort" }, pas1.Select(e => e.Genre));
        Assert.Equal(("faute", "faute"), (pas1[0].Issue, pas1[2].Issue));
        Assert.DoesNotContain(p.Evenements, e => e.Genre == "passe");
        Evenement a = Assert.Single(p.Evenements, e => e.Genre == PhysiqueDuPas.GenreAnomalie);
        Assert.Equal((2L, "PASSER"), (a.Pas, a.ChampPropre("action")!.EnTexte()));
    }

    [Fact(DisplayName = "R114, test 5 (dans ses jambes) : s61-jambes, B4 sur la trajectoire en (51,2 ; 0) : la passe part au pas 1 et B4 la touche au pas 1 (ligne « controle » de B4, passe « contree »), sans ligne « duel » au pas 1 : le contact de R58 reste le seul ballon qu'il peut toucher")]
    public void R114_DansSesJambes()
    {
        Partie p = Jouer(Depot.Racine, "s61-jambes");
        Evenement passe = p.Evenements.First(e => e.Genre == "passe");
        Assert.Equal((1L, "contree"), (passe.Pas, passe.Issue));
        Assert.Contains(p.Evenements, e => e.Genre == "controle" && e.Pas == 1 && e.Equipe == "B" && e.Joueur == 4);
        Assert.DoesNotContain(p.Evenements, e => e.Genre == "duel" && e.Pas == 1);
        Assert.Equal(1L, p.Moteur.CompteursDesDuels!.TaclesSansObjet);
    }

    // ------------------------------------------------------------------ délai, cas limite 4, symétrie (Décision d'essai)

    private sealed class DecisionDEssai : IDecision
    {
        private readonly Func<PhotoDeLInstant, JoueurVu, Intention> _intention;
        public DecisionDEssai(Func<PhotoDeLInstant, JoueurVu, Intention> intention) { _intention = intention; }
        public Intention Decider(PhotoDeLInstant photo, JoueurVu joueur, Hasard flux) => _intention(photo, joueur);
    }

    private static Intention Rester(JoueurVu j, Geste? geste = null) => new(new Deplacement(j.X, j.Y, 0.0, "placement"), geste);

    private static Geste Tacler(int adversaire, params double[] tirages) =>
        new("TACLER", Valeur.Objet(new[] { new Champ("adversaire", Valeur.De(adversaire)), new Champ("agressivite", Valeur.De(3)) }),
            tirages.Length > 0 ? PhysiqueDuPas.ErreurImposee : Geste.ErreurTiree, tirages.Length > 0 ? tirages : null);

    private static Geste PasserVers(double x, double y) =>
        new("PASSER", Valeur.Objet(new[] { new Champ("point_vise", Valeur.Liste(new[] { Valeur.Reel(x), Valeur.Reel(y) })), new Champ("trajectoire", Valeur.De("sol")) }),
            "sans_erreur", null);

    /// <summary>Une situation « essai » dans une copie des données : le porteur est (equipe, 7 ou 9), possession à son équipe.</summary>
    private static string Essai(int duree, string equipeDuPorteur, int porteur, params string[] joueurs)
    {
        string racine = Depot.CopieDesDonnees();
        File.WriteAllText(Path.Combine(racine, "donnees", "situations", "essai.json"),
            "{ \"version_format\": 1, \"format\": \"situation-de-test\", \"nom\": \"essai\", \"moteur\": \"agents\", \"description\": \"Situation écrite par un test de R114.\", " +
            "\"equipes\": { \"A\": { \"equipe\": \"equipe-a\", \"tactique\": \"base-442\" }, \"B\": { \"equipe\": \"equipe-b\", \"tactique\": \"base-442\" } }, " +
            $"\"terrain\": {{ \"longueur\": 105, \"largeur\": 68 }}, \"duree\": {duree}, \"possession\": \"{equipeDuPorteur}\", " +
            $"\"ballon\": {{ \"etat\": \"tenu\", \"porteur\": {{ \"equipe\": \"{equipeDuPorteur}\", \"numero\": {porteur} }}, \"position\": null, \"hauteur\": 0, \"vitesse\": [0, 0, 0], \"remise\": null }}, " +
            $"\"joueurs\": [ {string.Join(", ", joueurs)} ], \"deplacements\": [], \"affichage\": {{ \"pastille\": null, \"hauteur_du_ballon\": false }} }}");
        return racine;
    }

    private static string J(string equipe, int numero, string position) =>
        $"{{ \"equipe\": \"{equipe}\", \"numero\": {numero}, \"statut\": \"libre\", \"position\": {position}, \"poste\": null, \"vitesse\": [0, 0], \"cible\": null, \"allure\": null, \"geste\": null, \"attributs\": {{}} }}";

    [Fact(DisplayName = "R114, cas limite 4 et délai de R84 : A7 tente au pas 1 un PASSER accepté mais mal formé (sans « point_vise ») pendant que B4 le tacle : le tacle est sans objet (aucun duel), la frappe est comptée en anomalie et le ballon reste au pied. B4 retacle au pas 2 : c'est un duel, sans refus pour le délai (le tacle sans objet n'a pas daté de « dernier duel ») ; personne n'est en retour")]
    public void R114_CasLimite4EtDelai()
    {
        var malForme = new Geste("PASSER", Valeur.Objet(new[] { new Champ("trajectoire", Valeur.De("sol")) }), "sans_erreur", null);
        string racine = Essai(6, "A", 7, J("A", 7, "[55, 0]"), J("B", 4, "[56, 0]"));
        Partie p = Jouer(racine, "essai", 1, new DecisionDEssai((photo, j) => (j.Equipe, j.Numero, photo.Pas) switch
        {
            ("A", 7, 0) => Rester(j, malForme),
            ("B", 4, 0) or ("B", 4, 1) => Rester(j, Tacler(7, 0.99, 0.99)),
            _ => Rester(j),
        }));
        Evenement a = Assert.Single(p.Evenements, e => e.Genre == PhysiqueDuPas.GenreAnomalie);
        Assert.Equal((1L, "A", 7, "PASSER"), (a.Pas, a.Equipe, a.Joueur!.Value, a.ChampPropre("action")!.EnTexte()));
        Evenement duel = Assert.Single(p.Evenements, e => e.Genre == "duel");
        Assert.Equal((2L, "defenseur_elimine"), (duel.Pas, duel.Issue));
        Assert.Equal("\"placement\"", Motif(p.Trame(1), "B", 4));
        Assert.Equal(1L, p.Moteur.CompteursDesDuels!.TaclesSansObjet);
    }

    [Fact(DisplayName = "R114, symétrie : la même règle pour l'équipe B. B9 porteur passe au pas 1 pendant que A4 le tacle : aucun duel, la passe part ; un pas plus tard (B9 passe au pas 2), le tacle du pas 1 fait un duel")]
    public void R114_Symetrie()
    {
        string racine = Essai(4, "B", 9, J("B", 9, "[50, 0]"), J("B", 10, "[35, 0]"), J("A", 4, "[49, 1]"));
        Partie MemePas(long pasDeLaPasse) => Jouer(racine, "essai", 1, new DecisionDEssai((photo, j) => (j.Equipe, j.Numero, photo.Pas) switch
        {
            ("B", 9, long q) when q == pasDeLaPasse - 1 => Rester(j, PasserVers(-17.5, 0)),
            ("A", 4, 0) => Rester(j, Tacler(9, 0.99, 0.99)),
            _ => Rester(j),
        }));
        Partie meme = MemePas(1);
        Assert.DoesNotContain(meme.Evenements, e => e.Genre is "duel" or "faute" or PhysiqueDuPas.GenreAnomalie);
        Assert.Equal((1L, "B", 9), meme.Evenements.Where(e => e.Genre == "passe").Select(e => (e.Pas, e.Equipe!, e.Joueur!.Value)).Single());
        Partie avant = MemePas(2);
        Evenement duel = Assert.Single(avant.Evenements, e => e.Genre == "duel");
        Assert.Equal((1L, "defenseur_elimine"), (duel.Pas, duel.Issue));
        Assert.Equal(2L, avant.Evenements.Single(e => e.Genre == "passe").Pas);
    }

    // ------------------------------------------------------------------ non-régression et matchs

    [Theory(DisplayName = "R114, test 6 (non-régression) : aucun porteur n'y frappe au pas d'un tacle, les empreintes ne changent pas : S20, S30 (a), S31 à S34 (et s31-force, s34-force), S50 cran-3, S53 et variantes, S54 et variante, et S57, écrite avec R106 et R107 le 2026-12-15. R115 (2026-12-15) a changé S31 (750f.b785.6859 avant : B4 désigné dès la photo 1, duel au pas 12) et S50 cran-3 (f0eb.75b9.76a2 avant : A4 désigné à la photo 6, plus de duel) ; R112 (même jour, la couverture de celui qui va au duel) a changé S34 (c321.144c.38df avant : A8 puis A7 couvrent le joueur de A envoyé au ballon disputé, motif couverture aux pas 65-66 et 68-74 ; mêmes événements) ; aucun tacle sans objet n'y apparaît")]
    [InlineData("s20", "9611.0115.1b79")]
    [InlineData("s30-pressing-1", "16d1.1bdd.5819")]
    [InlineData("s30-pressing-5", "7212.df82.5ea3")]
    [InlineData("s31", "e501.d776.9704")]
    [InlineData("s31-force", "6dd2.00c5.8b09")]
    [InlineData("s31-force-gagne", "4a53.c787.38db")]
    [InlineData("s32-agressivite-1", "7794.7e21.1112")]
    [InlineData("s32-agressivite-5", "d4d9.3f22.5d78")]
    [InlineData("s33", "21d5.171c.b2db")]
    [InlineData("s33-force", "adf6.cbd4.8e3e")]
    [InlineData("s33-force-perdu", "adf3.f029.4126")]
    [InlineData("s34", "2b7d.050c.255a")]
    [InlineData("s34-surface", "a677.ef18.1dad")] // depuis R113 (2026-12-15), le champ « repli » de la ligne « tir » ; 2634.5add.ac10 avant
    [InlineData("s34-force", "a813.eb34.2dcf")]
    [InlineData("s34-force-surface", "eb1f.92d5.7f83")]
    [InlineData("s50-cran-3", "3c5e.9c7b.4585")]
    [InlineData("s53", "97b1.0853.3a30")]
    [InlineData("s53-couvert", "5fb3.ddbc.cedc")]
    [InlineData("s53-dernier", "4c36.b54c.92bb")]
    [InlineData("s54", "4420.c3e2.1f54")]
    [InlineData("s54-sans-retour", "f2bb.b07a.990c")]
    [InlineData("s57", "8ec6.b6cf.9b8e")]
    public void R114_NonRegression(string situation, string empreinte)
    {
        Partie p = Jouer(Depot.Racine, situation);
        Assert.Equal(empreinte, p.Empreinte);
        Assert.Equal(0L, p.Moteur.CompteursDesDuels!.TaclesSansObjet);
    }

    [Theory(DisplayName = "R114, matchs : « duels au sol au pas d'une frappe du même porteur » vaut 0 (graines 42, 18, 1 et 43) ; le compteur des tacles sans objet est celui que « ./simu match » affiche, et la tâche 2.3c éteinte n'en a aucun. Un test de logique, pas un chiffre visé")]
    [InlineData(42L)]
    [InlineData(18L)]
    [InlineData(1L)]
    [InlineData(43L)]
    public void R114_Matchs(long graine)
    {
        EntreeDuMatch entree = PreparationDuMatch.Preparer(Depot.Racine, "agents", "base").Entree(graine, false);
        var moteur = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        var mesure = DuelsAuPasDUneFrappe.Compter(JournalDuMatch.Jouer(moteur, entree).Select(l => l.Ligne));
        Assert.True(mesure.Duels > 0, "le match doit avoir des duels au sol : sinon le test ne prouve rien");
        Assert.Equal(0, mesure.AuPasDUneFrappe);
        Assert.NotNull(moteur.CompteursDesDuels);
        if (graine != 42) return;
        // La tâche 2.3c éteinte, la Décision n'écrit aucun TACLER : aucun tacle sans objet (cas limite 7 de R114).
        var eteinte = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus) { SansTacleNiDribble = true, SansAccesAuPointDeCadrage = true, SansJeuDeTete = true, SansTirDeRepli = true };
        Assert.Equal("23da.9090.8cd2", ((Fin)JournalDuMatch.Jouer(eteinte, entree).Last().Ligne).Empreinte);
        Assert.Equal(0L, eteinte.CompteursDesDuels!.TaclesSansObjet);
    }

    [Fact(DisplayName = "R114, la mesure du journal : avant R114 (journal écrit à la main, comme le match 42 de la tâche 2.3c), un duel au sol « defenseur_elimine » suivi au même pas d'une passe du même porteur compte 1 ; un duel un pas avant la passe, ou une passe d'un autre joueur, ou un duel « ballon_gagne » dont le porteur est de l'autre équipe que la ligne, se lisent juste")]
    public void R114_LaMesureDuJournal()
    {
        static Evenement Duel(long pas, string equipe, int joueur, int porteur, string issue) => new()
        {
            Pas = pas, Genre = "duel", Joueur = joueur, Equipe = equipe, Issue = issue,
            ChampsPropres = new[] { new Champ("sorte", Valeur.De("sol")), new Champ("porteur", Valeur.De(porteur)) },
        };
        static Evenement Frappe(long pas, string genre, string equipe, int joueur) => new() { Pas = pas, Genre = genre, Joueur = joueur, Equipe = equipe };
        var lignes = new LigneDuJournal[]
        {
            Duel(10, "A", 7, 7, "defenseur_elimine"), Frappe(10, "passe", "A", 7),      // au même pas : compté
            Duel(20, "A", 8, 8, "defenseur_elimine"), Frappe(21, "centre", "A", 8),     // un pas avant : pas compté
            Duel(30, "B", 4, 9, "ballon_gagne"), Frappe(30, "tir", "A", 9),             // porteur A9, ligne de B4 : compté
            Duel(40, "B", 4, 9, "ballon_gagne"), Frappe(40, "tir", "B", 9),             // B9 n'était pas le porteur : pas compté
        };
        DuelsAuPasDUneFrappe m = DuelsAuPasDUneFrappe.Compter(lignes);
        Assert.Equal((4, 2), (m.Duels, m.AuPasDUneFrappe));
    }
}
