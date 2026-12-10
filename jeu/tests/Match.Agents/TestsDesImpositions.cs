using Jeu.Commande;
using Jeu.Commande.Commandes;
using Jeu.Donnees;
using Jeu.Match.Agents;
using Jeu.Match.Agents.Etat;
using Jeu.Match.Contrat;
using Jeu.Noyau;
using Xunit;

namespace Jeu.Tests.Agents;

/// <summary>
/// Demande du CTO à la relecture de la tâche 1.1 (point g) : ce qu'une situation impose aux joueurs
/// (« forcé », « forcé puis figé », cible imposée), testé seul, avant toute physique. La Décision est
/// une Décision d'essai : ces tests ne regardent que l'intention remise à la Physique.
/// Le premier pas joué est le pas 1.
/// </summary>
public class TestsDesImpositions
{
    private const string Passe = """{ "nom": "PASSER", "parametres": { "point_vise": [60, 10], "partenaire": null, "trajectoire": "lobee", "vitesse": null }, "erreur": "sans_erreur", "tirages": null }""";
    private const string TirImpose = """{ "nom": "TIRER", "parametres": { "vise_but": [-2.66, 1.0], "vitesse": null }, "erreur": "imposee", "tirages": [0.5, -1.25] }""";

    /// <summary>Une copie des données où A7 d'« immobile » reçoit un statut, une cible et un geste.</summary>
    private static string ImmobileAvecA7(string statut, string cible, string allure, string geste)
    {
        string racine = Depot.CopieDesDonnees();
        // Tâche 1.4a : un ballon libre à l'arrêt attire désormais le joueur le plus proche qui décide (R57). Ces
        // tests ne portent pas sur le ballon : il est donné à B11, figé, pour que rien d'autre ne se passe.
        Depot.Remplacer(racine, "donnees/situations/immobile.json",
            "\"ballon\": { \"etat\": \"libre\", \"porteur\": null, \"position\": [52.5, 0],",
            "\"ballon\": { \"etat\": \"tenu\", \"porteur\": { \"equipe\": \"B\", \"numero\": 11 }, \"position\": null,");
        Depot.Remplacer(racine, "donnees/situations/immobile.json",
            "{ \"equipe\": \"A\", \"numero\": 7, \"statut\": \"fige\", \"position\": [37, 7], \"poste\": null, \"vitesse\": [0, 0],\n      \"cible\": null, \"allure\": null, \"geste\": null,",
            $"{{ \"equipe\": \"A\", \"numero\": 7, \"statut\": \"{statut}\", \"position\": [37, 7], \"poste\": null, \"vitesse\": [0, 0],\n      \"cible\": {cible}, \"allure\": {allure}, \"geste\": {geste},");
        return racine;
    }

    private static Jeu.Match.Agents.MoteurAgents Moteur(IDecision? decision = null) => new(Moteurs.ReglagesTactiquesNonLus, decision);

    private static EntreeDuMatch Entree(string racine)
    {
        var donnees = new DonneesDuJeu(racine);
        return CommandeSituation.Entree(donnees, Moteur(), donnees.LireSituation("immobile"), 1);
    }

    /// <summary>Les impositions lues, la photo du pas 0 et l'index de A7 dans la liste des joueurs.</summary>
    private static (ImpositionsDeLaSituation Impositions, PhotoDeLInstant Photo, int A7) Lire(string racine)
    {
        EntreeDuMatch entree = Entree(racine);
        EtatDuMatch etat = MiseEnPlace.DepuisLeDepart(entree);
        var impositions = ImpositionsDeLaSituation.Lire(entree.Depart!, etat, entree.Conditions.Terrain.LongueurCm);
        PhotoDeLInstant photo = etat.Photographier();
        int a7 = Enumerable.Range(0, photo.Joueurs.Count).Single(i => photo.Joueurs[i].Equipe == "A" && photo.Joueurs[i].Numero == 7);
        return (impositions, photo, a7);
    }

    /// <summary>Ce qu'une Décision d'essai aurait décidé : courir vers un point, au motif « demarquage », en tentant de contrôler.</summary>
    private static Intention Decidee(JoueurVu j) =>
        new(new Deplacement(j.X + 3.0, j.Y - 4.0, 0.5, "demarquage"), new Geste("CONTROLER", Valeur.ObjetVide));

    [Fact(DisplayName = "Impositions : un joueur « forcé » tente au pas 1 le geste du fichier, avec le déplacement qu'il a décidé ; dès le pas 2, il décide de tout")]
    public void Force()
    {
        var (impositions, photo, a7) = Lire(ImmobileAvecA7("force", "null", "null", Passe));
        JoueurVu joueur = photo.Joueurs[a7];
        Assert.True(impositions.Decide(a7));
        Assert.True(impositions.QuelquUnDecide);
        Assert.True(impositions.QuelquUnDecideSansCibleImposee);

        Intention pas1 = impositions.Appliquer(a7, 1, joueur, Decidee(joueur));
        Assert.Equal("PASSER", pas1.Geste!.Nom);
        Assert.Equal("sans_erreur", pas1.Geste.Erreur);
        Assert.Null(pas1.Geste.Tirages);
        // Le point visé (60 ; 10) du repère de A devient (7,5 ; −10) dans le repère du journal.
        Assert.Equal(new[] { 7.5, -10.0 }, pas1.Geste.Parametres.Chercher("point_vise")!.Elements.Select(v => v.EnReel()));
        Assert.Equal("\"lobee\"", pas1.Geste.Parametres.Chercher("trajectoire")!.EnJson());
        // Seul le geste est imposé : le déplacement reste celui de la Décision.
        Assert.Equal(Decidee(joueur).Deplacement, pas1.Deplacement);

        Intention pas2 = impositions.Appliquer(a7, 2, joueur, Decidee(joueur));
        Assert.Equal(Decidee(joueur).Deplacement, pas2.Deplacement);
        Assert.Equal("CONTROLER", pas2.Geste!.Nom);

        // Un joueur forcé décide : sans intention de la Décision, c'est un défaut du programme, dit comme tel.
        Assert.Throws<InvalidOperationException>(() => impositions.Appliquer(a7, 2, joueur, null));
    }

    [Fact(DisplayName = "Impositions : un joueur « forcé puis figé » tente au pas 1 le geste du fichier sans bouger, puis ne fait plus rien ; la Décision ne lui est jamais demandée")]
    public void ForcePuisFige()
    {
        var (impositions, photo, a7) = Lire(ImmobileAvecA7("force_puis_fige", "null", "null", TirImpose));
        JoueurVu joueur = photo.Joueurs[a7];
        Assert.False(impositions.Decide(a7));
        Assert.False(impositions.QuelquUnDecide);

        Intention pas1 = impositions.Appliquer(a7, 1, joueur, null);
        Assert.Equal("TIRER", pas1.Geste!.Nom);
        Assert.Equal("imposee", pas1.Geste.Erreur);
        // Les tirages imposés voyagent avec le geste (plan, « Les situations de test »).
        Assert.Equal(new[] { 0.5, -1.25 }, pas1.Geste.Tirages);
        Assert.Equal(Intention.NeRienFaire(joueur).Deplacement, pas1.Deplacement);

        for (long pas = 2; pas <= 4; pas++)
            Assert.Equal(Intention.NeRienFaire(joueur), impositions.Appliquer(a7, pas, joueur, null));
        // Même si une Décision répondait, elle serait ignorée : il est figé.
        Assert.Equal(Intention.NeRienFaire(joueur), impositions.Appliquer(a7, 2, joueur, Decidee(joueur)));
    }

    [Fact(DisplayName = "Impositions : une cible et une allure imposées remplacent le déplacement décidé, à chaque pas, au motif « impose » (R87) ; le geste décidé reste")]
    public void CibleImposee()
    {
        var (impositions, photo, a7) = Lire(ImmobileAvecA7("libre", "[60, 10]", "0.75", "null"));
        JoueurVu joueur = photo.Joueurs[a7];
        Assert.True(impositions.Decide(a7));
        // La cible imposée suffit à le jouer sans Décision construite (S01).
        Assert.False(impositions.QuelquUnDecideSansCibleImposee);

        foreach (long pas in new long[] { 1, 2, 30 })
        {
            Intention i = impositions.Appliquer(a7, pas, joueur, Decidee(joueur));
            // (60 ; 10) du repère de A : x = 60 − 52,5, y = −10.
            Assert.Equal(new Deplacement(7.5, -10.0, 0.75, "impose"), i.Deplacement);
            Assert.Equal("CONTROLER", i.Geste!.Nom);
        }
    }

    [Fact(DisplayName = "Impositions : « forcé » avec une cible imposée garde la cible à chaque pas ; « forcé puis figé » ne la suit qu'au pas 1")]
    public void CibleImposeeEtGesteForce()
    {
        var (force, photo, a7) = Lire(ImmobileAvecA7("force", "[60, 10]", "1", Passe));
        JoueurVu joueur = photo.Joueurs[a7];
        Assert.Equal(new Deplacement(7.5, -10.0, 1.0, "impose"), force.Appliquer(a7, 1, joueur, Decidee(joueur)).Deplacement);
        Assert.Equal(new Deplacement(7.5, -10.0, 1.0, "impose"), force.Appliquer(a7, 2, joueur, Decidee(joueur)).Deplacement);

        var (puisFige, _, _) = Lire(ImmobileAvecA7("force_puis_fige", "[60, 10]", "1", Passe));
        Intention pas1 = puisFige.Appliquer(a7, 1, joueur, null);
        Assert.Equal("PASSER", pas1.Geste!.Nom);
        Assert.Equal(new Deplacement(7.5, -10.0, 1.0, "impose"), pas1.Deplacement);
        Assert.Equal(Intention.NeRienFaire(joueur), puisFige.Appliquer(a7, 2, joueur, null));
    }

    [Fact(DisplayName = "Impositions : un joueur figé ne reçoit jamais que « ne rien faire », et une cible imposée à un joueur figé est refusée en français")]
    public void Fige()
    {
        var (impositions, photo, a7) = Lire(Depot.Racine);
        Assert.False(impositions.Decide(a7));
        Assert.Equal(Intention.NeRienFaire(photo.Joueurs[a7]), impositions.Appliquer(a7, 1, photo.Joueurs[a7], null));

        string racine = ImmobileAvecA7("fige", "[60, 10]", "1", "null");
        ErreurDEntree e = Assert.Throws<ErreurDEntree>(() => Lire(racine));
        Assert.Contains("il est figé, il ne bouge pas", e.Message);
    }

    /// <summary>Une Décision d'essai : reste en place au motif « placement », et note qui elle a reçu.</summary>
    private sealed class DecisionQuiNote : IDecision
    {
        public readonly List<string> Appels = new();
        public Intention Decider(PhotoDeLInstant photo, JoueurVu joueur, Hasard flux)
        {
            Appels.Add($"{photo.Pas + 1}:{joueur.Equipe}{joueur.Numero}");
            return new Intention(new Deplacement(joueur.X, joueur.Y, 0.0, "placement"), null);
        }
    }

    [Theory(DisplayName = "Impositions dans la boucle : le geste forcé est remis à la Physique au pas 1 seulement (ici une passe sans ballon : refusée et comptée une fois)")]
    [InlineData("force", 50, "\"placement\"")]
    [InlineData("force_puis_fige", 0, "null")]
    public void DansLaBoucle(string statut, int appelsAttendus, string motifEnsuite)
    {
        string racine = ImmobileAvecA7(statut, "null", "null", Passe);
        var decision = new DecisionQuiNote();
        List<LigneDuJournal> lignes = JournalDuMatch.Jouer(Moteur(decision), Entree(racine)).Select(l => l.Ligne).ToList();

        // A7 n'a pas le ballon (B11 le tient) : la passe forcée est impossible, donc refusée et comptée.
        Evenement anomalie = Assert.Single(FermetureDeSituation.EvenementsAvant(lignes));
        Assert.Equal(1, anomalie.Pas);
        Assert.Equal(7, anomalie.Joueur);
        Assert.Equal("PASSER", anomalie.ChampPropre("action")!.EnTexte());

        Trame[] trames = lignes.OfType<Trame>().ToArray();
        JoueurDeTrame A7(long pas) => trames.Single(t => t.Pas == pas).JoueursA.Single(j => j.Numero == 7);
        Assert.Equal("\"PASSER\"", A7(1).ChampsAjoutes[1].Valeur.EnJson());
        Assert.Equal("null", A7(2).ChampsAjoutes[1].Valeur.EnJson());
        Assert.Equal("null", A7(50).ChampsAjoutes[1].Valeur.EnJson());
        Assert.Equal(motifEnsuite, A7(2).ChampsAjoutes[0].Valeur.EnJson());

        // « forcé » décide à chaque pas ; « forcé puis figé » n'est jamais interrogé.
        Assert.Equal(appelsAttendus, decision.Appels.Count);
        Assert.All(decision.Appels, a => Assert.EndsWith(":A7", a));
    }
}
