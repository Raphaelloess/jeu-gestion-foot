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
/// Tâche 2.1 : l'état et le contrat de l'étape 2, sans aucun changement de comportement.
/// 1. Les champs de l'état et de la photo (défenseur désigné, élimination, dernier duel, contrôle raté).
/// 2. Les trois gestes de l'étape 2, acceptés et sans effet ; l'agressivité du tacle, de 1 à 5.
/// 3. Le lecteur des situations : l'agressivité et les tirages imposés d'un duel.
/// 4. Les lignes « duel » et « faute », écrites et relues.
/// 5. La vitesse d'un joueur déplacé par la situation.
/// Aucune règle R75 à R86 n'est jouée ici : ces tests ne regardent que ce qui est rangé et transporté.
/// </summary>
public class TestsDeLEtatDeLEtape2
{
    private static MoteurAgents Moteur(IDecision? decision = null) => new(Moteurs.ReglagesTactiquesNonLus, decision);

    private static EntreeDuMatch Entree(string racine, string situation, long graine = 1)
    {
        var donnees = new DonneesDuJeu(racine);
        return CommandeSituation.Entree(donnees, Moteur(), donnees.LireSituation(situation), graine);
    }

    /// <summary>
    /// « tirages » (tâche 2.2g) : U et z imposés au premier contrôle avec tirage (MoteurAgents.TiragesDuPremierControle).
    /// « sansDuels » (tâches 2.3a, 2.3b) : les duels au sol et les fautes éteints (MoteurAgents.SansDuelsAuSol), pour
    /// rejouer ce que ces tests regardaient à la tâche 2.1, quand TACLER et DRIBBLER étaient encore sans effet.
    /// </summary>
    private static List<LigneDuJournal> Jouer(string racine, string situation, long graine = 1, IDecision? decision = null, (double U, double Z)? tirages = null, bool sansDuels = false) =>
        JournalDuMatch.Jouer(new MoteurAgents(Moteurs.ReglagesTactiquesNonLus, decision) { TiragesDuPremierControle = tirages, SansDuelsAuSol = sansDuels }, Entree(racine, situation, graine)).Select(l => l.Ligne).ToList();

    /// <summary>Une Décision d'essai : le test dit ce que chaque joueur interrogé tente, et voit passer chaque photo.</summary>
    private sealed class DecisionDEssai : IDecision
    {
        private readonly Func<PhotoDeLInstant, JoueurVu, Intention> _intention;
        public readonly SortedDictionary<long, PhotoDeLInstant> Photos = new();
        public DecisionDEssai(Func<PhotoDeLInstant, JoueurVu, Intention> intention) { _intention = intention; }
        public Intention Decider(PhotoDeLInstant photo, JoueurVu joueur, Hasard flux)
        {
            Photos[photo.Pas] = photo;
            return _intention(photo, joueur);
        }
    }

    private static Intention Rester(JoueurVu j, Geste? geste = null) => new(new Deplacement(j.X, j.Y, 0.0, "placement"), geste);

    private static Geste Tacle(Valeur? agressivite, bool avecAdversaire = true)
    {
        var champs = new List<Champ>();
        if (avecAdversaire) champs.Add(new Champ("adversaire", Valeur.De(11)));
        if (agressivite != null) champs.Add(new Champ("agressivite", agressivite));
        return new Geste("TACLER", Valeur.Objet(champs));
    }

    private static JoueurSurLeTerrain UnJoueur(string equipe, int numero, double x = 0.0, double y = 0.0) => new()
    {
        Equipe = equipe, Numero = numero, Emplacement = numero, EstGardien = numero == 1,
        Qualites = Valeur.ObjetVide, Ecarts = Valeur.ObjetVide, X = x, Y = y,
    };

    private static EtatDuMatch UnEtat(params JoueurSurLeTerrain[] joueurs) =>
        new(105.0, 68.0, joueurs, new BallonSurLeTerrain { Etat = BallonSurLeTerrain.Libre }, null);

    /// <summary>Une copie des données où « immobile » donne le ballon à B11 (figé) et où des joueurs changent de statut.</summary>
    private static string Immobile(params (string Equipe, int Numero, string Statut)[] changements)
    {
        string racine = Depot.CopieDesDonnees();
        Depot.Remplacer(racine, "donnees/situations/immobile.json",
            "\"ballon\": { \"etat\": \"libre\", \"porteur\": null, \"position\": [52.5, 0],",
            "\"ballon\": { \"etat\": \"tenu\", \"porteur\": { \"equipe\": \"B\", \"numero\": 11 }, \"position\": null,");
        foreach (var (equipe, numero, statut) in changements)
            Depot.Remplacer(racine, "donnees/situations/immobile.json",
                $"{{ \"equipe\": \"{equipe}\", \"numero\": {numero}, \"statut\": \"fige\"",
                $"{{ \"equipe\": \"{equipe}\", \"numero\": {numero}, \"statut\": \"{statut}\"");
        return racine;
    }

    /// <summary>La même copie, où A7 est « forcé puis figé » et tente le geste écrit (texte JSON du geste entier).</summary>
    private static string ImmobileAvecGesteDeA7(string geste)
    {
        string racine = Immobile();
        Depot.Remplacer(racine, "donnees/situations/immobile.json",
            "{ \"equipe\": \"A\", \"numero\": 7, \"statut\": \"fige\", \"position\": [37, 7], \"poste\": null, \"vitesse\": [0, 0],\n      \"cible\": null, \"allure\": null, \"geste\": null,",
            "{ \"equipe\": \"A\", \"numero\": 7, \"statut\": \"force_puis_fige\", \"position\": [37, 7], \"poste\": null, \"vitesse\": [0, 0],\n      \"cible\": null, \"allure\": null, \"geste\": " + geste + ",");
        return racine;
    }

    private static string GesteTacler(string parametres = "\"adversaire\": 11, \"agressivite\": 3", string suite = "\"erreur\": \"imposee\", \"tirages\": [0.99, 0.80]") =>
        $"{{ \"nom\": \"TACLER\", \"parametres\": {{ {parametres} }}, {suite} }}";

    private static string GesteDribbler(string suite = "\"erreur\": \"imposee\", \"tirages\": [0.50]") =>
        $"{{ \"nom\": \"DRIBBLER\", \"parametres\": {{ \"adversaire\": 11 }}, {suite} }}";

    private static string ErreurDeLecture(string geste)
    {
        string racine = ImmobileAvecGesteDeA7(geste);
        return Assert.Throws<ErreurDeDonnees>(() => new DonneesDuJeu(racine).LireSituation("immobile")).Message;
    }

    private static Evenement[] Anomalies(IEnumerable<LigneDuJournal> lignes) =>
        lignes.OfType<Evenement>().Where(e => e.Genre == PhysiqueDuPas.GenreAnomalie).ToArray();

    // ------------------------------------------------------------------ 1. l'état et la photo

    [Fact(DisplayName = "Tâche 2.1, état : « éliminé jusqu'au pas » et « pas du dernier duel au sol » sont vides au départ, se rangent par joueur et se lisent dans la photo")]
    public void ChampsParJoueur()
    {
        JoueurSurLeTerrain a7 = UnJoueur("A", 7), b4 = UnJoueur("B", 4);
        EtatDuMatch etat = UnEtat(a7, b4);
        Assert.All(etat.Photographier().Joueurs, j => Assert.Equal((null, null), ((long?, long?))(j.ElimineJusquAuPas, j.PasDuDernierDuelAuSol)));
        Assert.All(etat.Joueurs, j => Assert.False(j.DeplaceParLaSituation));

        b4.ElimineJusquAuPas = 10;
        b4.PasDuDernierDuelAuSol = 1;
        a7.PasDuDernierDuelAuSol = 1;
        PhotoDeLInstant photo = etat.Photographier();
        JoueurVu vuA7 = photo.Joueurs.Single(j => j.Equipe == "A"), vuB4 = photo.Joueurs.Single(j => j.Equipe == "B");
        Assert.Equal((null, 1L), ((long?, long?))(vuA7.ElimineJusquAuPas, vuA7.PasDuDernierDuelAuSol));
        Assert.Equal((10L, 1L), ((long?, long?))(vuB4.ElimineJusquAuPas, vuB4.PasDuDernierDuelAuSol));
    }

    [Fact(DisplayName = "Tâche 2.1, état (R75, R76) : la désignation de chaque équipe (pas, porteur vu, défenseur, option, partenaire X) se range dans l'état et se lit dans la photo ; une désignation qui ne retient personne garde son pas ; sans désignation, la photo n'en montre pas")]
    public void DesignationDansLaPhoto()
    {
        JoueurSurLeTerrain a7 = UnJoueur("A", 7), a10 = UnJoueur("A", 10), b4 = UnJoueur("B", 4), b9 = UnJoueur("B", 9);
        EtatDuMatch etat = UnEtat(a7, a10, b4, b9);
        PhotoDeLInstant vide = etat.Photographier();
        Assert.Null(vide.DesignationDeA);
        Assert.Null(vide.DesignationDeB);
        Assert.Null(vide.DesignationDe("A"));
        Assert.Null(vide.ControleRatePar);

        etat.DesignationDeB = new DesignationDuDefenseur(6, a7, b4, DesignationDuDefenseur.CoupeLigne, a10);
        etat.DesignationDeA = new DesignationDuDefenseur(12, b9, null, null, null);
        Assert.Same(etat.DesignationDeB, etat.DesignationDe("B"));
        Assert.Same(etat.DesignationDeA, etat.DesignationDe("A"));
        PhotoDeLInstant photo = etat.Photographier();
        Assert.Equal(new DesignationVue(6, 7, 4, "coupe_ligne", 10), photo.DesignationDeB);
        Assert.Equal(new DesignationVue(6, 7, 4, "coupe_ligne", 10), photo.DesignationDe("B"));
        Assert.Equal(new DesignationVue(12, 9, null, null, null), photo.DesignationDe("A"));

        foreach (string option in new[] { "cadrage", "pressing" })
        {
            etat.DesignationDeB = new DesignationDuDefenseur(8, a7, b4, option, null);
            Assert.Equal(new DesignationVue(8, 7, 4, option, null), etat.Photographier().DesignationDeB);
        }
        Assert.Equal(new[] { "cadrage", "coupe_ligne", "pressing" }, DesignationDuDefenseur.Options);

        // Le contrôle raté : l'état nomme le joueur, la photo donne son équipe et son numéro.
        etat.ControleRatePar = a10;
        Assert.Equal(new JoueurNomme("A", 10), etat.Photographier().ControleRatePar);
    }

    [Fact(DisplayName = "Tâche 2.1, état : une désignation incohérente est refusée (option inconnue ou absente, défenseur de l'équipe du porteur, partenaire X sans coupe ou coupe sans X, X adverse ou porteur lui-même, option sans défenseur)")]
    public void DesignationIncoherente()
    {
        JoueurSurLeTerrain a7 = UnJoueur("A", 7), a10 = UnJoueur("A", 10), b4 = UnJoueur("B", 4), b5 = UnJoueur("B", 5);
        void Refuse(string attendu, JoueurSurLeTerrain? defenseur, string? option, JoueurSurLeTerrain? x) =>
            Assert.Contains(attendu, Assert.Throws<ArgumentException>(() => new DesignationDuDefenseur(1, a7, defenseur, option, x)).Message);

        Refuse("sans défenseur", null, "cadrage", null);
        Refuse("sans défenseur", null, null, a10);
        Refuse("Reçu : « marquage »", b4, "marquage", null);
        Refuse("Reçu : « rien »", b4, null, null);
        Refuse("même équipe", a10, "cadrage", null);
        Refuse("« coupe_ligne », et seulement avec elle", b4, "cadrage", a10);
        Refuse("« coupe_ligne », et seulement avec elle", b4, "coupe_ligne", null);
        Refuse("partenaire du porteur vu", b4, "coupe_ligne", b5);
        Refuse("partenaire du porteur vu", b4, "coupe_ligne", a7);
    }

    [Fact(DisplayName = "Tâche 2.1, état (R75) : la photo nomme le joueur qui a raté le dernier contrôle, du pas du contrôle raté jusqu'au premier contact suivant, et personne le reste du temps (S23 sur 40 graines : A10 rate au pas 4 sur les graines impaires, où la situation impose son raté depuis la tâche 2.2g, puis reprend le ballon qui roule ; sur les graines paires le test impose la réussite)")]
    public void ControleRateDansLaPhoto()
    {
        int rates = 0, repris = 0;
        for (long graine = 1; graine <= 40; graine++)
        {
            var espion = new DecisionDEssai((_, j) => Rester(j));
            // Tâche 2.2g : S23 impose son raté (U = 0,99) ; une graine sur deux, le test impose la réussite (U = 0).
            List<LigneDuJournal> lignes = Jouer(Depot.Racine, "s23", graine, espion, graine % 2 == 0 ? (0.0, 0.0) : null);
            Evenement[] controles = lignes.OfType<Evenement>().Where(e => e.Genre == "controle").ToArray();
            Assert.Equal((4L, 10, "A"), (controles[0].Pas, controles[0].Joueur!.Value, controles[0].Equipe));

            // La photo du pas p est celle sur laquelle on décide au pas p + 1. Qui doit-elle nommer ? Le
            // dernier contact avant elle, s'il est un contrôle raté ; la frappe de A7 (pas 1) n'en est pas un.
            foreach ((long pas, PhotoDeLInstant photo) in espion.Photos)
            {
                Evenement? dernier = controles.LastOrDefault(c => c.Pas <= pas);
                JoueurNomme? attendu = dernier is { Issue: "rate" } ? new JoueurNomme(dernier.Equipe!, dernier.Joueur!.Value) : null;
                Assert.True(attendu == photo.ControleRatePar, $"graine {graine}, photo du pas {pas} : attendu {attendu?.ToString() ?? "personne"}, lu {photo.ControleRatePar?.ToString() ?? "personne"}");
                // Tant qu'il est nommé, le ballon est libre.
                if (photo.ControleRatePar != null) Assert.Equal(BallonSurLeTerrain.Libre, photo.Ballon.Etat);
            }
            if (controles[0].Issue == "rate") rates++;
            if (controles[0].Issue == "rate" && controles.Skip(1).Any(c => c.Issue == "reussi")) repris++;
        }
        // Le test ne prouve rien si aucune graine ne rate, ou si personne ne reprend jamais le ballon.
        Assert.Equal(20, rates);
        Assert.True(repris >= 1, "aucune graine où A10 reprend le ballon après son contrôle raté");
    }

    [Fact(DisplayName = "Tâche 2.1, état (R75), tâche 2.2g : un ballon raté qui roule sur le terrain nomme A10 ; dès qu'il a franchi la ligne (le ballon est mort), il ne nomme plus personne")]
    public void ControleRateEtBallonMort()
    {
        // A7 passe le long de la ligne de touche (à 0,5 m d'elle) vers A10, serré par B4.
        string racine = Depot.CopieDesDonnees();
        string J(string equipe, int numero, string statut, string position, string poste, string geste) =>
            $"{{ \"equipe\": \"{equipe}\", \"numero\": {numero}, \"statut\": \"{statut}\", \"position\": {position}, \"poste\": {poste}, \"vitesse\": [0, 0], \"cible\": null, \"allure\": null, \"geste\": {geste}, \"attributs\": {{}} }}";
        string passe = "{ \"nom\": \"PASSER\", \"parametres\": { \"point_vise\": [60, 33.5], \"partenaire\": 10, \"trajectoire\": \"sol\", \"vitesse\": 25 }, \"erreur\": \"sans_erreur\", \"tirages\": null }";
        File.WriteAllText(Path.Combine(racine, "donnees", "situations", "essai.json"),
            "{ \"version_format\": 1, \"format\": \"situation-de-test\", \"nom\": \"essai\", \"moteur\": \"agents\", \"description\": \"Situation écrite par un test de la tâche 2.1.\", " +
            "\"equipes\": { \"A\": { \"equipe\": \"equipe-a\", \"tactique\": \"base-442-rayon-1\" }, \"B\": { \"equipe\": \"equipe-b\", \"tactique\": \"base-442-rayon-1\" } }, " +
            "\"terrain\": { \"longueur\": 105, \"largeur\": 68 }, \"duree\": 13, \"possession\": \"A\", " +
            "\"ballon\": { \"etat\": \"tenu\", \"porteur\": { \"equipe\": \"A\", \"numero\": 7 }, \"position\": null, \"hauteur\": 0, \"vitesse\": [0, 0, 0], \"remise\": null }, " +
            $"\"joueurs\": [ {J("A", 7, "force_puis_fige", "[50, 33.5]", "null", passe)}, {J("A", 10, "libre", "null", "[60, 33.5]", "null")}, {J("B", 4, "fige", "[61, 33.5]", "null", "null")} ], " +
            "\"deplacements\": [], \"affichage\": { \"pastille\": null, \"hauteur_du_ballon\": true } }");

        // Tâche 2.2g : le ballon raté n'est plus posé, il roule. Dévié vers la ligne (z = −1), il sort quelques pas plus
        // tard : A10 est nommé tant que le ballon roule sur le terrain, plus personne dès qu'il est mort.
        var espion = new DecisionDEssai((_, j) => Rester(j));
        List<LigneDuJournal> lignes = Jouer(racine, "essai", 1, espion, (0.99, -1.0));
        Evenement controle = lignes.OfType<Evenement>().First(e => e.Genre == "controle");
        Assert.Equal("rate", controle.Issue);
        Evenement mort = lignes.OfType<Evenement>().First(e => e.Genre == "ballon_mort");
        Assert.True(mort.Pas > controle.Pas && mort.Pas < 12, $"contrôle raté au pas {controle.Pas}, ballon mort au pas {mort.Pas}");
        for (long pas = controle.Pas; pas < mort.Pas; pas++)
        {
            Assert.Equal(BallonSurLeTerrain.Libre, espion.Photos[pas].Ballon.Etat);
            Assert.Equal(new JoueurNomme("A", 10), espion.Photos[pas].ControleRatePar);
        }
        Assert.Equal(BallonSurLeTerrain.Mort, espion.Photos[mort.Pas].Ballon.Etat);
        Assert.Null(espion.Photos[mort.Pas].ControleRatePar);
    }

    // ------------------------------------------------------------------ 2. les trois gestes de l'étape 2

    [Theory(DisplayName = "Tâche 2.1 (R87) : DRIBBLER, TACLER (agressivité de 1 à 5) et DISPUTER_DE_LA_TETE sont acceptés par le contrôle des actions (aucune anomalie) ; duels au sol éteints (interrupteur des tests, tâches 2.3a et 2.3b), ils restent sans effet : tentés à chaque pas par A7, ou par le porteur B11, rien ne bouge, le ballon reste tenu, et le journal est celui du même joueur sans geste, au nom du geste près dans la trame. Duels allumés, le tacle de A7 à 22 m de B11 et le dribble de B11 sont refusés par la Physique (R81, TestsDesDuelsAuSol)")]
    [InlineData("DRIBBLER", null)]
    [InlineData("DISPUTER_DE_LA_TETE", null)]
    [InlineData("TACLER", 1)]
    [InlineData("TACLER", 2)]
    [InlineData("TACLER", 3)]
    [InlineData("TACLER", 4)]
    [InlineData("TACLER", 5)]
    public void GestesAcceptesEtSansEffet(string nom, int? agressivite)
    {
        Geste geste = nom == "TACLER" ? Tacle(Valeur.De(agressivite!.Value))
            : new Geste(nom, nom == "DRIBBLER" ? Valeur.Objet(new[] { new Champ("adversaire", Valeur.De(4)) }) : Valeur.ObjetVide);
        string racine = Immobile(("A", 7, "libre"), ("B", 11, "libre"));
        List<LigneDuJournal> avec = Jouer(racine, "immobile", 1, new DecisionDEssai((_, j) => Rester(j, geste)), sansDuels: true);
        List<LigneDuJournal> sans = Jouer(racine, "immobile", 1, new DecisionDEssai((_, j) => Rester(j)), sansDuels: true);

        Assert.Empty(Anomalies(avec));
        if (nom != "DISPUTER_DE_LA_TETE")
            Assert.NotEmpty(Anomalies(Jouer(racine, "immobile", 1, new DecisionDEssai((_, j) => Rester(j, geste)))));
        // La trame dit ce qui a été tenté : c'est la seule différence entre les deux journaux.
        Trame derniere = avec.OfType<Trame>().Last();
        Assert.Equal($"\"{nom}\"", derniere.JoueursA.Single(j => j.Numero == 7).ChampsAjoutes[1].Valeur.EnJson());
        Assert.Equal($"\"{nom}\"", derniere.JoueursB.Single(j => j.Numero == 11).ChampsAjoutes[1].Valeur.EnJson());
        string[] Textes(List<LigneDuJournal> lignes) => lignes.Where(l => l is Trame or Evenement).Select(EcritureDuJournal.Ecrire).ToArray();
        Assert.Equal(Textes(sans), Textes(avec).Select(t => t.Replace($"\"geste\":\"{nom}\"", "\"geste\":null")));
        Assert.All(avec.OfType<Trame>().Take(50), t => Assert.Equal("\"tenu\"", t.Ballon.ChampsAjoutes[0].Valeur.EnJson()));
    }

    public static IEnumerable<object?[]> AgressivitesRefusees() => new[]
    {
        new object?[] { "0", "vaut 0" },
        new object?[] { "6", "vaut 6" },
        new object?[] { "-1", "vaut -1" },
        new object?[] { "3.0", "n'est pas un nombre entier" },
        new object?[] { "\"3\"", "n'est pas un nombre entier" },
        new object?[] { "null", "ne précise pas son « agressivite »" },
        new object?[] { null, "ne précise pas son « agressivite »" },
    };

    [Theory(DisplayName = "Tâche 2.1 (R80, règle 5 du contrat) : un TACLER dont l'agressivité n'est pas un cran entier de 1 à 5 (0, 6, négatif, à virgule, texte, vide, absente) est refusé et compté à chaque pas, sans effet")]
    [MemberData(nameof(AgressivitesRefusees))]
    public void AgressiviteRefusee(string? json, string raison)
    {
        Geste geste = Tacle(json == null ? null : Valeur.LireJson(json));
        string racine = Immobile(("A", 7, "libre"));
        List<LigneDuJournal> lignes = Jouer(racine, "immobile", 1, new DecisionDEssai((_, j) => Rester(j, geste)));
        Evenement[] anomalies = Anomalies(lignes);
        Assert.Equal(50, anomalies.Length);
        Assert.All(anomalies, a =>
        {
            Assert.Equal(("A", 7, "refusee", "TACLER"), (a.Equipe, a.Joueur!.Value, a.Issue, a.ChampPropre("action")!.EnTexte()));
            Assert.Contains(raison, a.ChampPropre("raison")!.EnTexte());
            Assert.Contains("un cran entier de 1 à 5 (R80)", a.ChampPropre("raison")!.EnTexte());
        });
        Assert.All(lignes.OfType<Trame>(), t => Assert.Equal(new PointCm(-1550, -700), t.JoueursA.Single(j => j.Numero == 7).Position));
    }

    [Fact(DisplayName = "Tâche 2.1 : un TACLER dont les paramètres ne sont pas un objet est refusé comme un tacle sans agressivité, sans arrêter le match")]
    public void TaclerSansObjet()
    {
        JoueurSurLeTerrain a7 = UnJoueur("A", 7);
        PhotoDeLInstant photo = UnEtat(a7).Photographier();
        var refus = ControleDesActions.Controler(photo, photo.Joueurs[0], Rester(photo.Joueurs[0], new Geste("TACLER", Valeur.Nul)));
        Assert.Null(refus.RaisonDuDeplacement);
        Assert.Contains("ne précise pas son « agressivite »", refus.RaisonDuGeste);
        // Les bornes du lecteur des situations (module Données) et celles de la liste d'actions sont les mêmes.
        Assert.Equal((LectureDesSituations.AgressiviteMin, LectureDesSituations.AgressiviteMax), ((long)ListeDActions.AgressiviteMin, (long)ListeDActions.AgressiviteMax));
        foreach (string geste in LectureDesSituations.NomsDesGestes)
            Assert.Equal(LectureDesSituations.TiragesDUnDuel(geste), ListeDActions.TiragesDUnDuel(geste));
        Assert.Equal((2, 1, null), ((int?, int?, int?))(ListeDActions.TiragesDUnDuel("TACLER"), ListeDActions.TiragesDUnDuel("DRIBBLER"), ListeDActions.TiragesDUnDuel("DISPUTER_DE_LA_TETE")));
    }

    // ------------------------------------------------------------------ 3. le lecteur des situations

    [Fact(DisplayName = "Tâche 2.1, situations : un TACLER forcé porte l'adversaire visé, l'agressivité (cran 3) et deux tirages imposés (0,99 ; 0,80) ; ils voyagent avec le geste jusqu'à la Physique ; duels éteints (interrupteur des tests), elle n'en fait rien ; duels allumés, B11 étant à 22 m, elle le refuse (R81) et rien ne bouge non plus")]
    public void TaclerForceTransporte()
    {
        string racine = ImmobileAvecGesteDeA7(GesteTacler());
        EntreeDuMatch entree = Entree(racine, "immobile");
        EtatDuMatch etat = MiseEnPlace.DepuisLeDepart(entree);
        var impositions = ImpositionsDeLaSituation.Lire(entree.Depart!, etat, entree.Conditions.Terrain.LongueurCm);
        PhotoDeLInstant photo = etat.Photographier();
        int a7 = Enumerable.Range(0, photo.Joueurs.Count).Single(i => photo.Joueurs[i].Equipe == "A" && photo.Joueurs[i].Numero == 7);

        Intention pas1 = impositions.Appliquer(a7, 1, photo.Joueurs[a7], null);
        Assert.Equal("TACLER", pas1.Geste!.Nom);
        Assert.Equal(11, pas1.Geste.Parametres.Chercher("adversaire")!.EnEntier());
        Assert.Equal(3, pas1.Geste.Parametres.Chercher("agressivite")!.EnEntier());
        Assert.Equal("imposee", pas1.Geste.Erreur);
        Assert.Equal(new[] { 0.99, 0.80 }, pas1.Geste.Tirages);
        Assert.True(ControleDesActions.Controler(photo, photo.Joueurs[a7], pas1).Aucun);
        Assert.Null(impositions.Appliquer(a7, 2, photo.Joueurs[a7], null).Geste);

        // Jouée en entier, duels éteints : aucune anomalie, A7 a tenté TACLER au pas 1 seulement, rien n'a bougé.
        List<LigneDuJournal> lignes = Jouer(racine, "immobile", sansDuels: true);
        Assert.Empty(Anomalies(lignes));
        List<LigneDuJournal> allumes = Jouer(racine, "immobile");
        Evenement refus = Assert.Single(Anomalies(allumes));
        Assert.Equal((1L, 7), (refus.Pas, refus.Joueur!.Value));
        Assert.Contains("(R81)", refus.ChampPropre("raison")!.EnTexte());
        Assert.Equal(lignes.OfType<Trame>().Select(EcritureDuJournal.Ecrire), allumes.OfType<Trame>().Select(EcritureDuJournal.Ecrire));
        Trame[] trames = lignes.OfType<Trame>().ToArray();
        Assert.Equal("\"TACLER\"", trames[1].JoueursA.Single(j => j.Numero == 7).ChampsAjoutes[1].Valeur.EnJson());
        Assert.Equal("null", trames[2].JoueursA.Single(j => j.Numero == 7).ChampsAjoutes[1].Valeur.EnJson());
        Assert.All(trames, t => Assert.Equal(trames[0].JoueursA.Select(j => j.Position), t.JoueursA.Select(j => j.Position)));
        Assert.All(trames, t => Assert.Equal(trames[0].JoueursB.Select(j => j.Position), t.JoueursB.Select(j => j.Position)));
    }

    [Fact(DisplayName = "Tâche 2.1, situations : un DRIBBLER forcé porte l'adversaire visé et un tirage imposé (0,50) ; sans tirage imposé (« tiree »), TACLER et DRIBBLER voyagent sans tirages")]
    public void DribblerForceTransporte()
    {
        Geste Lu(string geste)
        {
            EntreeDuMatch entree = Entree(ImmobileAvecGesteDeA7(geste), "immobile");
            EtatDuMatch etat = MiseEnPlace.DepuisLeDepart(entree);
            var impositions = ImpositionsDeLaSituation.Lire(entree.Depart!, etat, entree.Conditions.Terrain.LongueurCm);
            PhotoDeLInstant photo = etat.Photographier();
            int a7 = Enumerable.Range(0, photo.Joueurs.Count).Single(i => photo.Joueurs[i].Equipe == "A" && photo.Joueurs[i].Numero == 7);
            return impositions.Appliquer(a7, 1, photo.Joueurs[a7], null).Geste!;
        }

        Geste dribble = Lu(GesteDribbler());
        Assert.Equal(("DRIBBLER", "imposee"), (dribble.Nom, dribble.Erreur));
        Assert.Equal(11, dribble.Parametres.Chercher("adversaire")!.EnEntier());
        Assert.Equal(new[] { 0.50 }, dribble.Tirages);

        // Les bornes 0 et 1 sont admises.
        Assert.Equal(new[] { 0.0, 1.0 }, Lu(GesteTacler(suite: "\"erreur\": \"imposee\", \"tirages\": [0, 1]")).Tirages);

        Geste tire = Lu(GesteDribbler("\"erreur\": \"tiree\", \"tirages\": null"));
        Assert.Equal(("tiree", null), (tire.Erreur, tire.Tirages));
        Geste tacleTire = Lu(GesteTacler(suite: "\"erreur\": \"tiree\", \"tirages\": null"));
        Assert.Equal(("tiree", null), (tacleTire.Erreur, tacleTire.Tirages));
    }

    [Theory(DisplayName = "Tâche 2.1, situations : l'agressivité d'un TACLER forcé est obligatoire, entière, de 1 à 5 ; le message dit la clé, ce qui est attendu et un exemple")]
    [InlineData("\"adversaire\": 11", "Clé manquante", "geste → parametres → agressivite")]
    [InlineData("\"adversaire\": 11, \"agressivite\": 0", "Le fichier contient 0.", "Exemple : \"agressivite\": 3")]
    [InlineData("\"adversaire\": 11, \"agressivite\": 6", "un cran entier de 1 à 5", "Exemple : \"agressivite\": 3")]
    [InlineData("\"adversaire\": 11, \"agressivite\": 2.5", "un nombre entier", "agressivite")]
    [InlineData("\"adversaire\": 11, \"agressivite\": null", "un nombre entier", "agressivite")]
    [InlineData("\"agressivite\": 3", "Clé manquante", "geste → parametres → adversaire")]
    public void AgressiviteDuFichier(string parametres, string attendu1, string attendu2)
    {
        string message = ErreurDeLecture(GesteTacler(parametres));
        Assert.Contains("donnees/situations/immobile.json", message);
        Assert.Contains(attendu1, message);
        Assert.Contains(attendu2, message);
    }

    [Theory(DisplayName = "Tâche 2.1, situations : les tirages imposés d'un duel sont deux nombres de 0 à 1 pour TACLER, un pour DRIBBLER ; mauvais nombre de tirages, tirage hors de 0 à 1, « sans_erreur », ou tirages écrits sans « imposee » : refusés avec un exemple")]
    [InlineData("TACLER", "\"erreur\": \"imposee\", \"tirages\": [0.5]", "deux nombres entre crochets, chacun de 0 à 1", "Le fichier contient [0.5].")]
    [InlineData("TACLER", "\"erreur\": \"imposee\", \"tirages\": [0.5, 0.5, 0.5]", "deux nombres entre crochets", "Exemple : \"erreur\": \"imposee\", \"tirages\": [0.99, 0.8]")]
    [InlineData("TACLER", "\"erreur\": \"imposee\", \"tirages\": [0.5, -1.25]", "chacun de 0 à 1", "[0.5,-1.25]")]
    [InlineData("TACLER", "\"erreur\": \"imposee\", \"tirages\": [1.01, 0.5]", "chacun de 0 à 1", "tirages")]
    [InlineData("TACLER", "\"erreur\": \"imposee\", \"tirages\": null", "deux nombres entre crochets", "Le fichier contient null.")]
    [InlineData("TACLER", "\"erreur\": \"imposee\", \"tirages\": [0.5, \"a\"]", "deux nombres entre crochets", "tirages")]
    [InlineData("TACLER", "\"erreur\": \"imposee\", \"tirages\": 0.5", "deux nombres entre crochets", "Le fichier contient 0.5.")]
    [InlineData("TACLER", "\"erreur\": \"sans_erreur\", \"tirages\": null", "« sans_erreur » ne s'applique pas au geste TACLER", "Exemple : \"erreur\": \"imposee\", \"tirages\": [0.99, 0.8]")]
    [InlineData("TACLER", "\"erreur\": \"tiree\", \"tirages\": [0.5, 0.5]", "ne vont qu'avec « erreur »: \"imposee\"", "Écris null.")]
    [InlineData("DRIBBLER", "\"erreur\": \"imposee\", \"tirages\": [0.5, 0.5]", "un nombre entre crochets, de 0 à 1", "Exemple : \"erreur\": \"imposee\", \"tirages\": [0.5]")]
    [InlineData("DRIBBLER", "\"erreur\": \"imposee\", \"tirages\": [1.5]", "un nombre entre crochets, de 0 à 1", "Le fichier contient [1.5].")]
    [InlineData("DRIBBLER", "\"erreur\": \"imposee\", \"tirages\": []", "un nombre entre crochets, de 0 à 1", "Le fichier contient [].")]
    [InlineData("DRIBBLER", "\"erreur\": \"sans_erreur\", \"tirages\": null", "« sans_erreur » ne s'applique pas au geste DRIBBLER", "Exemple : \"erreur\": \"imposee\", \"tirages\": [0.5]")]
    [InlineData("DRIBBLER", "\"erreur\": \"tiree\", \"tirages\": [0.5]", "ne vont qu'avec « erreur »: \"imposee\"", "Écris null.")]
    public void TiragesDUnDuelRefuses(string nom, string suite, string attendu1, string attendu2)
    {
        string message = ErreurDeLecture(nom == "TACLER" ? GesteTacler(suite: suite) : GesteDribbler(suite));
        Assert.Contains("donnees/situations/immobile.json", message);
        Assert.Contains(attendu1, message);
        Assert.Contains(attendu2, message);
    }

    [Fact(DisplayName = "Tâche 2.1, situations : chaque exemple affiché par un message d'erreur du lecteur, recopié tel quel dans le fichier, est accepté")]
    public void LesExemplesDesMessagesSontAcceptes()
    {
        static string Exemple(string message) => message[(message.LastIndexOf("Exemple : ", StringComparison.Ordinal) + "Exemple : ".Length)..].Trim();

        string agressivite = Exemple(ErreurDeLecture(GesteTacler("\"adversaire\": 11, \"agressivite\": 9")));
        Assert.Equal("\"agressivite\": 3", agressivite);
        new DonneesDuJeu(ImmobileAvecGesteDeA7(GesteTacler("\"adversaire\": 11, " + agressivite))).LireSituation("immobile");

        string tacle = Exemple(ErreurDeLecture(GesteTacler(suite: "\"erreur\": \"sans_erreur\", \"tirages\": null")));
        Assert.Equal(tacle, Exemple(ErreurDeLecture(GesteTacler(suite: "\"erreur\": \"imposee\", \"tirages\": [2, 2]"))));
        new DonneesDuJeu(ImmobileAvecGesteDeA7(GesteTacler(suite: tacle))).LireSituation("immobile");

        string dribble = Exemple(ErreurDeLecture(GesteDribbler("\"erreur\": \"sans_erreur\", \"tirages\": null")));
        Assert.Equal(dribble, Exemple(ErreurDeLecture(GesteDribbler("\"erreur\": \"imposee\", \"tirages\": [2]"))));
        new DonneesDuJeu(ImmobileAvecGesteDeA7(GesteDribbler(dribble))).LireSituation("immobile");
    }

    [Fact(DisplayName = "Tâche 2.1, situations (S42) : la règle des tirages z ne change pas pour les autres gestes : un TIRER imposé garde z1 et z2 de −3 à +3 (un z négatif est accepté, un seul z ou un z de 3,5 est refusé), et DISPUTER_DE_LA_TETE ne prend pas les tirages d'un duel au sol")]
    public void LesTiragesZNeChangentPas()
    {
        string Tir(string tirages) => $"{{ \"nom\": \"TIRER\", \"parametres\": {{ \"vise_but\": [-2.66, 1.0], \"vitesse\": null }}, \"erreur\": \"imposee\", \"tirages\": {tirages} }}";
        new DonneesDuJeu(ImmobileAvecGesteDeA7(Tir("[0.5, -1.25]"))).LireSituation("immobile");
        Assert.Contains("z1 et z2, chacun de −3 à +3", ErreurDeLecture(Tir("[0.5]")));
        Assert.Contains("chacun de −3 à +3", ErreurDeLecture(Tir("[0.5, 3.5]")));
        new DonneesDuJeu(ImmobileAvecGesteDeA7("{ \"nom\": \"TIRER\", \"parametres\": { \"vise_but\": [-2.66, 1.0], \"vitesse\": null }, \"erreur\": \"sans_erreur\", \"tirages\": null }")).LireSituation("immobile");

        string Tete(string suite) => $"{{ \"nom\": \"DISPUTER_DE_LA_TETE\", \"parametres\": {{ }}, {suite} }}";
        new DonneesDuJeu(ImmobileAvecGesteDeA7(Tete("\"erreur\": \"tiree\", \"tirages\": null"))).LireSituation("immobile");
        Assert.Contains("z1 et z2", ErreurDeLecture(Tete("\"erreur\": \"imposee\", \"tirages\": [0.5]")));
    }

    // ------------------------------------------------------------------ 4. les lignes « duel » et « faute »

    private static Evenement Relu(Evenement e)
    {
        string texte = EcritureDuJournal.Ecrire(e);
        var relu = Assert.IsType<Evenement>(LectureDuJournal.LireLigne(texte, 2));
        // Aller-retour : la ligne relue se réécrit à l'identique.
        Assert.Equal(texte, EcritureDuJournal.Ecrire(relu));
        return relu;
    }

    [Theory(DisplayName = "Tâche 2.1, journal (R81, R84) : la ligne « duel » d'un duel au sol s'écrit et se relit avec tous ses champs ; le vainqueur est le défenseur si l'issue est ballon_gagne, le porteur si elle est defenseur_elimine ou faute ; « equipe » est celle du vainqueur")]
    [InlineData("tacle", "ballon_gagne", 4, "B", 7)]
    [InlineData("tacle", "defenseur_elimine", 7, "A", 4)]
    [InlineData("tacle", "faute", 7, "A", 4)]
    [InlineData("dribble", "ballon_gagne", 4, "B", 7)]
    [InlineData("dribble", "defenseur_elimine", 7, "A", 4)]
    [InlineData("tacle_et_dribble", "ballon_gagne", 4, "B", 7)]
    [InlineData("tacle_et_dribble", "defenseur_elimine", 7, "A", 4)]
    [InlineData("tacle_et_dribble", "faute", 7, "A", 4)]
    public void DuelAuSolAllerRetour(string declencheur, string issue, int vainqueur, string equipe, int perdant)
    {
        JoueurSurLeTerrain a7 = UnJoueur("A", 7, 2.5, 0.0), b4 = UnJoueur("B", 4, 3.5, 0.0);
        Evenement relu = Relu(LignesDesDuels.DuelAuSol(1, a7, b4, declencheur, issue, 2.5, 0.0));
        Assert.Equal((1L, "duel", vainqueur, equipe, new PointCm(250, 0), issue), (relu.Pas, relu.Genre, relu.Joueur!.Value, relu.Equipe, relu.Position!.Value, relu.Issue));
        Assert.Equal(new[] { "sorte", "perdant", "porteur", "defenseur", "declencheur" }, relu.ChampsPropres.Select(c => c.Nom));
        Assert.Equal("sol", relu.ChampPropre("sorte")!.EnTexte());
        Assert.Equal(perdant, relu.ChampPropre("perdant")!.EnEntier());
        Assert.Equal(7, relu.ChampPropre("porteur")!.EnEntier());
        Assert.Equal(4, relu.ChampPropre("defenseur")!.EnEntier());
        Assert.Equal(declencheur, relu.ChampPropre("declencheur")!.EnTexte());
        // « Formes communes » (réponse à T4) : le porteur est de l'équipe « equipe » sauf si l'issue est ballon_gagne.
        Assert.Equal(issue == "ballon_gagne" ? "B" : "A", relu.Equipe);
    }

    [Fact(DisplayName = "Tâche 2.1, journal : la ligne « duel » de s31-force s'écrit au caractère près comme la spécification la décrit (pas 1, sorte sol, déclencheur tacle, issue defenseur_elimine, joueur 7 équipe A, perdant 4, porteur 7, défenseur 4, lieu (55 ; 0))")]
    public void FormeDeLaLigneDuel()
    {
        // (55 ; 0) dans le repère de A : x = 55 − 52,5 = 2,5.
        JoueurSurLeTerrain a7 = UnJoueur("A", 7, 2.5, 0.0), b4 = UnJoueur("B", 4, 3.5, 0.0);
        Assert.Equal(
            "{\"type\":\"evenement\",\"pas\":1,\"genre\":\"duel\",\"joueur\":7,\"equipe\":\"A\",\"position\":[2.50,0.00],\"issue\":\"defenseur_elimine\"," +
            "\"sorte\":\"sol\",\"perdant\":4,\"porteur\":7,\"defenseur\":4,\"declencheur\":\"tacle\"}",
            EcritureDuJournal.Ecrire(LignesDesDuels.DuelAuSol(1, a7, b4, "tacle", "defenseur_elimine", 2.5, 0.0)));
    }

    [Fact(DisplayName = "Tâche 2.1, journal (R85) : la ligne « duel » d'un duel aérien s'écrit et se relit : sorte aerien, issue tete_gagnee, déclencheur tete, vainqueur et perdant, porteur et défenseur vides")]
    public void DuelAerienAllerRetour()
    {
        JoueurSurLeTerrain a10 = UnJoueur("A", 10), b4 = UnJoueur("B", 4);
        Evenement e = LignesDesDuels.DuelAerien(29, b4, a10, 30.0, -1.234);
        Assert.Equal(
            "{\"type\":\"evenement\",\"pas\":29,\"genre\":\"duel\",\"joueur\":4,\"equipe\":\"B\",\"position\":[30.00,-1.23],\"issue\":\"tete_gagnee\"," +
            "\"sorte\":\"aerien\",\"perdant\":10,\"porteur\":null,\"defenseur\":null,\"declencheur\":\"tete\"}",
            EcritureDuJournal.Ecrire(e));
        Evenement relu = Relu(e);
        Assert.Equal((29L, "duel", 4, "B", "tete_gagnee"), (relu.Pas, relu.Genre, relu.Joueur!.Value, relu.Equipe, relu.Issue));
        Assert.Equal(("aerien", 10L, "tete"), (relu.ChampPropre("sorte")!.EnTexte(), relu.ChampPropre("perdant")!.EnEntier(), relu.ChampPropre("declencheur")!.EnTexte()));
        Assert.True(relu.ChampPropre("porteur")!.EstNul);
        Assert.True(relu.ChampPropre("defenseur")!.EstNul);
    }

    [Fact(DisplayName = "Tâche 2.1, journal (R82) : la ligne « faute » s'écrit et se relit : le fautif, son équipe, le lieu, l'issue coup_franc, la victime (s34-force : joueur 6 équipe B, victime 7, lieu (55 ; 0))")]
    public void FauteAllerRetour()
    {
        JoueurSurLeTerrain a7 = UnJoueur("A", 7, 2.5, 0.0), b6 = UnJoueur("B", 6, 1.5, 0.0);
        Evenement e = LignesDesDuels.Faute(1, b6, a7, 2.5, 0.0);
        Assert.Equal(
            "{\"type\":\"evenement\",\"pas\":1,\"genre\":\"faute\",\"joueur\":6,\"equipe\":\"B\",\"position\":[2.50,0.00],\"issue\":\"coup_franc\",\"victime\":7}",
            EcritureDuJournal.Ecrire(e));
        Evenement relu = Relu(e);
        Assert.Equal((1L, "faute", 6, "B", new PointCm(250, 0), "coup_franc"), (relu.Pas, relu.Genre, relu.Joueur!.Value, relu.Equipe, relu.Position!.Value, relu.Issue));
        Assert.Equal(new[] { "victime" }, relu.ChampsPropres.Select(c => c.Nom));
        Assert.Equal(7, relu.ChampPropre("victime")!.EnEntier());
    }

    [Fact(DisplayName = "Tâche 2.1, journal : une ligne « duel » ou « faute » incohérente est refusée (issue ou déclencheur inconnus, deux joueurs de la même équipe, faute née d'un dribble seul : R82)")]
    public void LignesIncoherentes()
    {
        JoueurSurLeTerrain a7 = UnJoueur("A", 7), a8 = UnJoueur("A", 8), b4 = UnJoueur("B", 4);
        void Refuse(string attendu, Func<Evenement> ligne) => Assert.Contains(attendu, Assert.Throws<ArgumentException>(() => ligne()).Message);

        Refuse("Reçu : « tete_gagnee »", () => LignesDesDuels.DuelAuSol(1, a7, b4, "tacle", "tete_gagnee", 0, 0));
        Refuse("Reçu : « tete »", () => LignesDesDuels.DuelAuSol(1, a7, b4, "tete", "ballon_gagne", 0, 0));
        Refuse("d'équipes opposées", () => LignesDesDuels.DuelAuSol(1, a7, a8, "tacle", "ballon_gagne", 0, 0));
        Refuse("Une faute ne naît que d'un tacle (R82)", () => LignesDesDuels.DuelAuSol(1, a7, b4, "dribble", "faute", 0, 0));
        Refuse("d'équipes opposées", () => LignesDesDuels.DuelAerien(1, a7, a8, 0, 0));
        Refuse("d'équipes opposées", () => LignesDesDuels.Faute(1, a7, a8, 0, 0));
    }

    // ------------------------------------------------------------------ 5. la vitesse d'un joueur déplacé par la situation

    [Fact(DisplayName = "Tâche 2.1, point 5 : un joueur « déplacé par la situation » porte dans l'état et dans la photo la vitesse de son déplacement écrit (S08 : B2 à B5 vont de u = 80 à u = 60 en 100 pas, soit 2 m/s vers les x décroissants), puis zéro une fois arrivé ; un joueur libre ou figé n'est pas concerné")]
    public void VitesseDUnJoueurDeplace()
    {
        var espion = new DecisionDEssai((_, j) => Rester(j));
        Jouer(Depot.Racine, "s08", 1, espion);
        Assert.Equal(150, espion.Photos.Count);
        foreach ((long pas, PhotoDeLInstant photo) in espion.Photos)
        {
            // La photo « du pas p » est prise au début du pas p + 1, après le déplacement de ce pas-là.
            long joue = pas + 1;
            foreach (JoueurVu b in photo.Joueurs.Where(j => j.Equipe == "B" && j.Numero is >= 2 and <= 5))
            {
                Assert.Equal(joue <= 100 ? -2.0 : 0.0, b.Vx, 12);
                Assert.Equal(0.0, b.Vy, 12);
                // Sa position reste celle du fichier : 80 − 0,2 × pas dans le repère de A, soit x = 27,5 − 0,2 × pas.
                Assert.Equal(27.5 - 0.2 * Math.Min(joue, 100), b.X, 9);
            }
            JoueurVu a7 = photo.Joueurs.Single(j => j.Equipe == "A" && j.Numero == 7);
            Assert.Equal((0.0, 0.0), (a7.Vx, a7.Vy));
        }
    }

    [Fact(DisplayName = "Tâche 2.1, point 5 : hors de ses déplacements un joueur déplacé est à l'arrêt ; pendant un déplacement, sa vitesse est son déplacement du pas d'avant divisé par 0,1 s (nulle au premier pas, R115 cas limite 12) ; un déplacement d'un seul pas le pose sans lui donner de vitesse ; la Physique ne le déplace pas et ne touche pas à sa vitesse")]
    public void VitesseHorsDeplacement()
    {
        string racine = Depot.CopieDesDonnees();
        // B2 : rien avant le pas 10, puis de (80 ; 18) à (74 ; 10) du pas 10 au pas 30 : 6 m et 8 m en 2 s. B3 : posé au pas 5, d'un coup.
        Depot.Remplacer(racine, "donnees/situations/s08.json",
            "\"numero\": 2 }, \"du_pas\": 0, \"au_pas\": 100, \"depart\": [80, 18], \"arrivee\": [60, 18] }",
            "\"numero\": 2 }, \"du_pas\": 10, \"au_pas\": 30, \"depart\": [80, 18], \"arrivee\": [74, 10] }");
        Depot.Remplacer(racine, "donnees/situations/s08.json",
            "\"numero\": 3 }, \"du_pas\": 0, \"au_pas\": 100, \"depart\": [80, 6], \"arrivee\": [60, 6] }",
            "\"numero\": 3 }, \"du_pas\": 5, \"au_pas\": 5, \"depart\": [80, 6], \"arrivee\": [70, 6] }");
        // La photo sur laquelle on décide au pas p est prise juste après le déplacement du début de ce pas.
        var espion = new DecisionDEssai((_, j) => Rester(j));
        List<LigneDuJournal> lignes = Jouer(racine, "s08", 1, espion);
        (double, double) Vitesse(int numero, long pas)
        {
            JoueurVu j = espion.Photos[pas - 1].Joueurs.Single(x => x.Equipe == "B" && x.Numero == numero);
            return (Math.Round(j.Vx, 9), Math.Round(j.Vy, 9));
        }
        Assert.Equal((0.0, 0.0), Vitesse(2, 1));
        Assert.Equal((0.0, 0.0), Vitesse(2, 9));
        // R115, cas limite 12 (2026-12-15) : la vitesse est le déplacement du pas d'avant divisé par 0,1 s. Au pas 10,
        // premier pas du déplacement, B2 est posé sur son départ, où il était déjà : vitesse nulle (avant R115 : (−3 ; 4)
        // dès ce pas). Il n'a sa vitesse qu'à partir du pas 11.
        Assert.Equal((0.0, 0.0), Vitesse(2, 10));
        // v vers le bas dans le repère de A : y monte dans celui du terrain (y = −v).
        Assert.Equal((-3.0, 4.0), Vitesse(2, 11));
        Assert.Equal((-3.0, 4.0), Vitesse(2, 30));
        Assert.Equal((0.0, 0.0), Vitesse(2, 31));
        Assert.Equal((0.0, 0.0), Vitesse(2, 150));
        Assert.Equal((0.0, 0.0), Vitesse(3, 4));
        Assert.Equal((0.0, 0.0), Vitesse(3, 5));
        Assert.Equal((0.0, 0.0), Vitesse(3, 6));
        Assert.Equal(17.5, espion.Photos[4].Joueurs.Single(x => x.Equipe == "B" && x.Numero == 3).X, 9);
        // B4 et B5 gardent le déplacement d'origine : 2 m/s.
        Assert.Equal((-2.0, 0.0), Vitesse(4, 50));

        // Jouée en entier : à la trame de chaque pas, B2 est exactement où le fichier le pose (la Physique ne l'a pas fait glisser).
        Trame[] trames = lignes.OfType<Trame>().ToArray();
        for (int pas = 10; pas <= 30; pas++)
        {
            double part = (pas - 10) / 20.0;
            Assert.Equal(Geometrie.EnCentimetres(27.5 - 6.0 * part, -18.0 + 8.0 * part), trames[pas].JoueursB.Single(j => j.Numero == 2).Position);
        }
        Assert.Equal(trames[30].JoueursB.Single(j => j.Numero == 2).Position, trames[150].JoueursB.Single(j => j.Numero == 2).Position);
    }
}
