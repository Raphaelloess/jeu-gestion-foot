using Jeu.Commande;
using Jeu.Match.Contrat;
using Jeu.Noyau;
using Xunit;

namespace Jeu.Tests.Factice;

/// <summary>
/// Les empreintes de référence de jeu/tests/references/, créées sous Linux. Ce test les recalcule
/// avec les fichiers du dépôt, moteur factice et scénario d'essai NOMMÉS (depuis la tâche 1.4c2 le défaut est le moteur à agents), et les compare. Aucune commande ne réécrit ce dossier :
/// une référence ne change que par une décision, à la main.
/// </summary>
public class TestsDesReferences
{
    private static Valeur Reference() =>
        Valeur.LireJson(File.ReadAllText(Depot.Chemin("tests", "references", "empreintes-factice.json")));

    private const string RemettreLesValeurs =
        "Les fichiers de données par défaut ont été modifiés depuis l'enregistrement des références : " +
        "remets la valeur d'origine dans le fichier nommé ci-dessous, puis relance ./simu verifier. ";

    [Fact(DisplayName = "Références : les fichiers de réglages par défaut n'ont pas été modifiés")]
    public void LesEntreesSontCellesDesReferences()
    {
        Valeur reference = Reference();
        PreparationDuMatch preparation = PreparationDuMatch.Preparer(Depot.Racine, reference.Chercher("moteur")!.EnTexte(), reference.Chercher("scenario")!.EnTexte());
        Assert.Equal(reference.Chercher("moteur")!.EnTexte(), preparation.Moteur.Nom);
        Assert.Equal(reference.Chercher("version_du_moteur")!.EnEntier(), preparation.Moteur.Version);
        Assert.Equal(reference.Chercher("scenario")!.EnTexte(), preparation.Scenario);

        EmpreintesDEntete calculees = EmpreintesDesEntrees.Calculer(preparation.Entree(42, true));
        Valeur attendues = reference.Chercher("empreintes_des_entrees")!;
        Comparer("reglages", "donnees/factice/reglages.json", attendues, calculees.Reglages);
        Comparer("equipes", "donnees/factice/equipe-a.json ou equipe-b.json", attendues, calculees.Equipes);
        Comparer("tactiques", "donnees/factice/tactique-essai.json", attendues, calculees.Tactiques);
        Comparer("conditions", "donnees/factice/scenario-essai.json (le terrain)", attendues, calculees.Conditions);
    }

    private static void Comparer(string nom, string fichier, Valeur attendues, string calculee)
    {
        string attendue = attendues.Chercher(nom)!.EnTexte();
        Assert.True(attendue == calculee,
            RemettreLesValeurs + $"Fichier : {fichier}. Empreinte des {nom} attendue : {attendue} ; obtenue : {calculee}.");
    }

    [Theory(DisplayName = "Références : l'empreinte de la graine est retrouvée, caractère pour caractère")]
    [InlineData(1L)]
    [InlineData(42L)]
    [InlineData(43L)]
    [InlineData(2026L)]
    public void EmpreinteDeReference(long graine)
    {
        Valeur reference = Reference();
        PreparationDuMatch preparation = PreparationDuMatch.Preparer(Depot.Racine, reference.Chercher("moteur")!.EnTexte(), reference.Chercher("scenario")!.EnTexte());
        EntreeDuMatch entree = preparation.Entree(graine, false);

        EmpreintesDEntete entrees = EmpreintesDesEntrees.Calculer(entree);
        Valeur e = reference.Chercher("empreintes_des_entrees")!;
        bool entreesIntactes =
            e.Chercher("reglages")!.EnTexte() == entrees.Reglages && e.Chercher("equipes")!.EnTexte() == entrees.Equipes &&
            e.Chercher("tactiques")!.EnTexte() == entrees.Tactiques && e.Chercher("conditions")!.EnTexte() == entrees.Conditions;
        Assert.True(entreesIntactes,
            RemettreLesValeurs + "Le test « Références : les fichiers de réglages par défaut n'ont pas été modifiés » dit lequel.");

        string attendue = reference.Chercher("graines")!.Chercher(graine.ToString(System.Globalization.CultureInfo.InvariantCulture))!.EnTexte();
        string calculee = JournalDuMatch.Derouler(JournalDuMatch.Jouer(preparation.Moteur, entree)).Empreinte;
        Assert.True(attendue == calculee,
            $"Graine {graine} : empreinte de référence {attendue} (créée sous Linux), empreinte obtenue sur cette machine {calculee}. " +
            "Les fichiers de données sont pourtant ceux des références : c'est le code ou la machine qui donne un autre match. " +
            "Si c'est le Mac : c'est le cas prévu par le plan technique (« Deux machines dès le socle »), l'étape S3 n'est pas constatée. " +
            "Copie ce message et donne-le au CEO.");
    }
}
