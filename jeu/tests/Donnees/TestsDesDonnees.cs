using Jeu.Commande;
using Jeu.Donnees;
using Jeu.Match.Contrat;
using Jeu.Match.Factice;
using Xunit;

namespace Jeu.Tests.LectureDesDonnees;

public class TestsDesDonnees
{
    private static readonly MoteurFactice Moteur = new();

    private static ReglagesLus LireReglages(string racine) => new DonneesDuJeu(racine).LireReglages("factice", Moteur.ReglagesDemandes);

    [Fact(DisplayName = "Données : les fichiers par défaut du dépôt se lisent, avec Équipe A, Équipe B et leurs numéros")]
    public void FichiersParDefaut()
    {
        var donnees = new DonneesDuJeu(Depot.Racine);
        ParDefautLu parDefaut = donnees.LireParDefaut();
        // Depuis la tâche 1.4c2 (demande 9) : le moteur à agents et son scénario de base ; le factice reste appelable par son nom.
        Assert.Equal("agents", parDefaut.Moteur);
        Assert.Equal("base", parDefaut.Scenario);
        // Depuis la tâche 1.5b : « base » et les douze scénarios de comparaison du fichier des seuils.
        Assert.Equal(13, donnees.Scenarios("agents").Count);
        Assert.Contains("base", donnees.Scenarios("agents"));
        Assert.Contains("essai", donnees.Scenarios("factice"));
        Assert.Equal("Équipe A", PreparationDuMatch.Preparer(Depot.Racine, "factice", "essai").Equipes.A.Nom);

        PreparationDuMatch preparation = PreparationDuMatch.Preparer(Depot.Racine, null, null);
        Assert.Equal("Équipe A", preparation.Equipes.A.Nom);
        Assert.Equal("Équipe B", preparation.Equipes.B.Nom);
        Assert.Equal(Enumerable.Range(1, 11), preparation.Equipes.A.Joueurs.Select(j => j.Numero));
        Assert.Equal(Enumerable.Range(1, 11), preparation.Equipes.B.Joueurs.Select(j => j.Numero));
        Assert.True(preparation.Conditions.Terrain.LongueurCm > 0 && preparation.Conditions.Terrain.LargeurCm > 0);
    }

    [Fact(DisplayName = "Données : chaque valeur de réglage porte sa valeur, son unité et son mécanisme")]
    public void FormatDesReglages()
    {
        ReglagesLus reglages = LireReglages(Depot.Racine);
        Assert.Equal(Moteur.ReglagesDemandes, reglages.Valeurs.Select(v => v.Nom));
        Assert.All(reglages.Valeurs, v => { Assert.NotEmpty(v.Unite); Assert.NotEmpty(v.Mecanisme); });
    }

    [Fact(DisplayName = "Données : fichier absent, le message nomme le fichier et dit quoi faire")]
    public void FichierAbsent()
    {
        string racine = Depot.CopieDesDonnees();
        File.Delete(Path.Combine(racine, "donnees", "factice", "reglages.json"));
        ErreurDeDonnees e = Assert.Throws<ErreurDeDonnees>(() => LireReglages(racine));
        Assert.Contains("Fichier introuvable : donnees/factice/reglages.json", e.Message);
        Assert.Contains("remets-le en place", e.Message);
    }

    [Fact(DisplayName = "Données : JSON mal formé, le message nomme le fichier et la ligne")]
    public void FichierMalForme()
    {
        string racine = Depot.CopieDesDonnees();
        Depot.EcrireReglage(racine, "ballon.vitesse", "12");
        ErreurDeDonnees e = Assert.Throws<ErreurDeDonnees>(() => LireReglages(racine));
        Assert.Contains("Fichier mal formé : donnees/factice/reglages.json, ligne 22", e.Message);
    }

    [Fact(DisplayName = "Données : une virgule à la place du point dans un nombre est refusée")]
    public void VirguleDecimale()
    {
        string racine = Depot.CopieDesDonnees();
        Depot.EcrireReglage(racine, "ballon.vitesse", "12,5,");
        ErreurDeDonnees e = Assert.Throws<ErreurDeDonnees>(() => LireReglages(racine));
        Assert.Contains("Fichier mal formé : donnees/factice/reglages.json, ligne 21", e.Message);
    }

    [Fact(DisplayName = "Données : clé inconnue, le message nomme le fichier, la clé et les clés attendues")]
    public void CleInconnue()
    {
        string racine = Depot.CopieDesDonnees();
        Depot.Remplacer(racine, "donnees/factice/reglages.json", "\"ballon.vitesse\"", "\"ballon.vitese\"");
        ErreurDeDonnees e = Assert.Throws<ErreurDeDonnees>(() => LireReglages(racine));
        // La clé attendue manque, et la clé mal écrite est inconnue : le premier défaut rencontré est annoncé.
        Assert.Contains("donnees/factice/reglages.json", e.Message);
        Assert.Contains("ballon.vites", e.Message);

        string racine2 = Depot.CopieDesDonnees();
        Depot.Remplacer(racine2, "donnees/factice/reglages.json", "\"unite\": \"minutes\",", "\"unite\": \"minutes\", \"commentaire\": \"x\",");
        ErreurDeDonnees e2 = Assert.Throws<ErreurDeDonnees>(() => LireReglages(racine2));
        Assert.Contains("Clé inconnue dans donnees/factice/reglages.json : « valeurs → temps.duree_du_match → commentaire »", e2.Message);
        Assert.Contains("Clés attendues à cet endroit : valeur, unite, mecanisme", e2.Message);

        string racine3 = Depot.CopieDesDonnees();
        Depot.Remplacer(racine3, "donnees/par-defaut.json", "\"moteur\"", "\"moteurs\"");
        ErreurDeDonnees e3 = Assert.Throws<ErreurDeDonnees>(() => new DonneesDuJeu(racine3).LireParDefaut());
        Assert.Contains("donnees/par-defaut.json", e3.Message);
    }

    [Fact(DisplayName = "Données : une valeur de réglage en trop dans le fichier (que le moteur ne demande pas) est une clé inconnue")]
    public void ReglageEnTrop()
    {
        string racine = Depot.CopieDesDonnees();
        Depot.Remplacer(racine, "donnees/factice/reglages.json", "\"valeurs\": {",
            "\"valeurs\": {\n \"essai.en_trop\": { \"valeur\": 1, \"unite\": \"u\", \"mecanisme\": \"m\" },");
        ErreurDeDonnees e = Assert.Throws<ErreurDeDonnees>(() => LireReglages(racine));
        Assert.Contains("Clé inconnue dans donnees/factice/reglages.json : « valeurs → essai.en_trop »", e.Message);
    }

    [Fact(DisplayName = "Données : clé manquante, le message nomme le fichier, la clé et ce qui était attendu")]
    public void CleManquante()
    {
        string racine = Depot.CopieDesDonnees();
        Depot.Remplacer(racine, "donnees/factice/reglages.json", "\"unite\": \"minutes\",", "");
        ErreurDeDonnees e = Assert.Throws<ErreurDeDonnees>(() => LireReglages(racine));
        Assert.Contains("Clé manquante dans donnees/factice/reglages.json : « valeurs → temps.duree_du_match → unite »", e.Message);
        Assert.Contains("Attendu : un texte", e.Message);
    }

    [Fact(DisplayName = "Données : mauvais type, le message nomme le fichier, la clé, ce qui était attendu et ce qui a été trouvé")]
    public void MauvaisType()
    {
        string racine = Depot.CopieDesDonnees();
        Depot.EcrireReglage(racine, "temps.duree_du_match", "\"quatre-vingt-dix\",");
        ErreurDeDonnees e = Assert.Throws<ErreurDeDonnees>(() => LireReglages(racine));
        Assert.Contains("Mauvaise valeur dans donnees/factice/reglages.json, clé « valeurs → temps.duree_du_match → valeur »", e.Message);
        Assert.Contains("Attendu : un nombre", e.Message);
        Assert.Contains("contient un texte", e.Message);
    }

    [Fact(DisplayName = "Données : la tactique d'essai a ses deux clés, toutes deux obligatoires ; une clé de plus est refusée")]
    public void TactiqueStricte()
    {
        var cles = Moteur.ReglagesTactiquesLus.Concat(Moteur.ReglagesTactiquesConnusNonLus).ToArray();
        Assert.Equal(new[] { "essai.agitation", "essai.inutilise" }, cles);
        TactiqueLue t = new DonneesDuJeu(Depot.Racine).LireTactique("factice", "tactique-essai", cles);
        Assert.Equal(1.0, t.Reglages.Chercher("essai.agitation")!.EnReel());
        Assert.True(t.Reglages.Chercher("essai.inutilise")!.EstNul);

        string racine = Depot.CopieDesDonnees();
        Depot.Remplacer(racine, "donnees/factice/tactique-essai.json", "\"essai.inutilise\": null", "\"essai.inutilise\": null, \"essai.autre\": 1");
        Assert.Contains("Clé inconnue", Assert.Throws<ErreurDeDonnees>(() => new DonneesDuJeu(racine).LireTactique("factice", "tactique-essai", cles)).Message);

        string racine2 = Depot.CopieDesDonnees();
        Depot.Remplacer(racine2, "donnees/factice/tactique-essai.json", ",\n    \"essai.inutilise\": null", "");
        Assert.Contains("Clé manquante", Assert.Throws<ErreurDeDonnees>(() => new DonneesDuJeu(racine2).LireTactique("factice", "tactique-essai", cles)).Message);
    }

    [Fact(DisplayName = "Données : deux joueurs avec le même numéro dans une équipe sont refusés")]
    public void NumeroEnDouble()
    {
        string racine = Depot.CopieDesDonnees();
        Depot.Remplacer(racine, "donnees/factice/equipe-a.json", "{ \"numero\": 2 }", "{ \"numero\": 1 }");
        ErreurDeDonnees e = Assert.Throws<ErreurDeDonnees>(() => new DonneesDuJeu(racine).LireEquipe("factice", "equipe-a"));
        Assert.Contains("joueurs[2] → numero", e.Message);
    }

    [Fact(DisplayName = "Données : les empreintes des entrées ne changent pas quand seules les fins de ligne et les descriptions changent")]
    public void EmpreintesSurLesValeursLues()
    {
        EmpreintesDEntete reference = EmpreintesDesEntrees.Calculer(PreparationDuMatch.Preparer(Depot.Racine, "factice", "essai").Entree(42, true));

        string racine = Depot.CopieDesDonnees();
        foreach (string f in Directory.GetFiles(Path.Combine(racine, "donnees"), "*.json", SearchOption.AllDirectories))
            File.WriteAllText(f, File.ReadAllText(f).Replace("\n", "\r\n"));
        Depot.Remplacer(racine, "donnees/factice/reglages.json", "\"unite\": \"minutes\"", "\"unite\": \"minutes (autre description)\"");
        Assert.Equal(reference, EmpreintesDesEntrees.Calculer(PreparationDuMatch.Preparer(racine, "factice", "essai").Entree(42, true)));

        Depot.EcrireReglage(racine, "ballon.vitesse", "777.25,");
        EmpreintesDEntete change = EmpreintesDesEntrees.Calculer(PreparationDuMatch.Preparer(racine, "factice", "essai").Entree(42, true));
        Assert.NotEqual(reference.Reglages, change.Reglages);
        Assert.Equal(reference.Equipes, change.Equipes);
    }
}
