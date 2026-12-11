using Jeu.Donnees;
using Jeu.Mesures;
using Xunit;

namespace Jeu.Tests.LectureDesDonnees;

/// <summary>Le vrai fichier des seuils du moteur à agents (specs/equilibrage/seuils.md) et les scénarios qu'il nomme (tâche 1.5b).</summary>
public class TestsDesSeuilsDuMoteurAgents
{
    private static TableauDesSeuils Lire() => TableauDesSeuils.LireFichier(Depot.Racine, "../specs/equilibrage/seuils.md");

    [Fact(DisplayName = "Seuils du moteur à agents : vingt lignes, six à fourchette (étape 2) et quatorze de sens (étape 1), toutes mesurées par le module Mesures")]
    public void VingtLignes()
    {
        TableauDesSeuils t = Lire();
        Assert.Equal(20, t.Lignes.Count);
        Assert.Equal(6, t.Lignes.Count(l => !l.EstUnTestDeSens));
        Assert.Equal(14, t.Lignes.Count(l => l.EstUnTestDeSens));
        Assert.All(t.Lignes.Where(l => !l.EstUnTestDeSens), l => Assert.Equal(2, l.NumeroDEtape));
        Assert.All(t.Lignes.Where(l => l.EstUnTestDeSens), l => Assert.Equal(1, l.NumeroDEtape));
        Assert.All(t.Lignes.Where(l => l.EstUnTestDeSens), l => Assert.Equal((10, 10), (l.Paquets, l.PaquetsExiges)));
        foreach (LigneDeSeuil l in t.Lignes)
            Assert.True(Catalogue.Trouver(l.Grandeur) != null, $"{l.Test} : la grandeur {l.Grandeur} n'est pas connue du module Mesures (la ligne serait NON MESURÉ).");
    }

    [Fact(DisplayName = "Scénarios : les treize noms du fichier des seuils existent, et chacun ne diffère de « base » que par son nom et la tactique de l'équipe A")]
    public void LesTreizeScenarios()
    {
        TableauDesSeuils t = Lire();
        IReadOnlyList<string> noms = t.NomsDesScenarios();
        Assert.Equal(13, noms.Count);
        var donnees = new DonneesDuJeu(Depot.Racine);
        ScenarioLu baseLue = donnees.LireScenario("agents", "base");
        foreach (string nom in noms.Where(n => n != "base"))
        {
            ScenarioLu s = donnees.LireScenario("agents", nom);
            Assert.Equal(baseLue.EquipeA, s.EquipeA);
            Assert.Equal(baseLue.EquipeB, s.EquipeB);
            Assert.Equal(baseLue.TactiqueB, s.TactiqueB);
            Assert.Equal(baseLue.LongueurDuTerrainCm, s.LongueurDuTerrainCm);
            Assert.Equal(baseLue.LargeurDuTerrainCm, s.LargeurDuTerrainCm);
            Assert.NotEqual(baseLue.TactiqueA, s.TactiqueA);
        }
    }

    [Fact(DisplayName = "Scénarios : chaque paire de comparaison joue deux tactiques différentes pour l'équipe A, et l'équipe B garde la même")]
    public void LesPaires()
    {
        var donnees = new DonneesDuJeu(Depot.Racine);
        foreach (LigneDeSeuil l in Lire().Lignes.Where(l => l.EstUnTestDeSens))
        {
            ScenarioLu premier = donnees.LireScenario("agents", l.Scenario), second = donnees.LireScenario("agents", l.ScenarioSecond!);
            Assert.NotEqual(premier.TactiqueA, second.TactiqueA);
            Assert.Equal("base-442", premier.TactiqueB);
            Assert.Equal("base-442", second.TactiqueB);
        }
    }
}
