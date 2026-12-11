using Jeu.Donnees;
using Jeu.Mesures;
using Xunit;

namespace Jeu.Tests.LectureDesDonnees;

public class TestsDesSeuils
{
    public const string EnTete =
        "# Titre libre\n\nDu texte que l'outil ne lit pas.\n\n" +
        "| test | grandeur | scenario | minimum | maximum | unite | etape | source |\n" +
        "|---|---|---|---|---|---|---|---|\n";

    public static TableauDesSeuils Lire(params string[] lignes) =>
        TableauDesSeuils.Lire(EnTete + string.Join("\n", lignes) + "\n", "seuils-du-test.md");

    private static ErreurDeDonnees Refuse(string texte) =>
        Assert.Throws<ErreurDeDonnees>(() => TableauDesSeuils.Lire(texte, "seuils-du-test.md"));

    [Fact(DisplayName = "Seuils : un tableau bien formé est lu, avec le numéro de ligne de chaque test")]
    public void TableauBienForme()
    {
        TableauDesSeuils t = Lire(
            "| T1 | rebonds_par_match | essai | 10 | 20.5 | rebonds par match | socle | essai |",
            "|T2|part_des_contacts_A|essai|-0.5|0.5|part|socle|essai|");
        Assert.Equal(2, t.Lignes.Count);
        Assert.Equal("T1", t.Lignes[0].Test);
        Assert.Equal(7, t.Lignes[0].NumeroDeLigne);
        Assert.Equal(10.0, t.Lignes[0].Minimum);
        Assert.Equal(20.5, t.Lignes[0].Maximum);
        Assert.Equal("20.5", t.Lignes[0].TexteDuMaximum);
        Assert.Equal(-0.5, t.Lignes[1].Minimum);
        Assert.Equal("seuils-du-test.md", t.Fichier);
    }

    [Fact(DisplayName = "Seuils : une ligne mal formée arrête la lecture, avec le numéro de la ligne")]
    public void LigneMalFormee()
    {
        ErreurDeDonnees e = Refuse(EnTete +
            "| T1 | rebonds_par_match | essai | 10 | 20 | rebonds | socle | essai |\n" +
            "| T2 | rebonds_par_match | essai | 10 | 20 | rebonds | socle |\n");
        Assert.Contains("seuils-du-test.md, ligne 8", e.Message);
        Assert.Contains("7 colonnes, il en faut 8", e.Message);
    }

    [Fact(DisplayName = "Seuils : un nombre écrit avec une virgule arrête la lecture et dit d'écrire 2.5 et pas 2,5")]
    public void Virgule()
    {
        ErreurDeDonnees e = Refuse(EnTete + "| T1 | rebonds_par_match | essai | 2,5 | 20 | rebonds | socle | essai |\n");
        Assert.Contains("ligne 7", e.Message);
        Assert.Contains("« 2,5 »", e.Message);
        Assert.Contains("écris 2.5 et pas 2,5", e.Message);

        e = Refuse(EnTete + "| T1 | rebonds_par_match | essai | 2 | 13,5 | rebonds | socle | essai |\n");
        Assert.Contains("le maximum « 13,5 »", e.Message);
    }

    [Theory(DisplayName = "Seuils : les autres défauts d'une ligne sont refusés avec le numéro de la ligne")]
    [InlineData("| T1 | rebonds_par_match | essai | dix | 20 | rebonds | socle | essai |", "n'est pas un nombre")]
    [InlineData("| T1 | rebonds_par_match | essai | 1e3 | 2000 | rebonds | socle | essai |", "n'est pas un nombre")]
    [InlineData("| T1 | rebonds_par_match | essai | 10 | .5 | rebonds | socle | essai |", "n'est pas un nombre")]
    [InlineData("| T1 | rebonds_par_match | essai | 30 | 20 | rebonds | socle | essai |", "plus grand que le maximum")]
    [InlineData("| T1 | rebonds_par_match | essai |  | 20 | rebonds | socle | essai |", "la colonne « minimum » est vide")]
    [InlineData("| T1 |  | essai | 10 | 20 | rebonds | socle | essai |", "la colonne « grandeur » est vide")]
    [InlineData("| T1 | rebonds_par_match | essai | 10 | 20 | rebonds | socle | essai", "finir par une barre verticale")]
    public void AutresDefauts(string ligne, string attendu)
    {
        ErreurDeDonnees e = Refuse(EnTete + ligne + "\n");
        Assert.Contains("ligne 7", e.Message);
        Assert.Contains(attendu, e.Message);
    }

    [Fact(DisplayName = "Seuils : un test écrit deux fois, des colonnes dans un autre ordre ou un fichier sans tableau sont refusés")]
    public void DefautsDuTableau()
    {
        ErreurDeDonnees e = Refuse(EnTete +
            "| T1 | rebonds_par_match | essai | 10 | 20 | rebonds | socle | essai |\n" +
            "| T1 | signaux_par_match | essai | 10 | 20 | signaux | socle | essai |\n");
        Assert.Contains("ligne 8", e.Message);
        Assert.Contains("écrit deux fois", e.Message);

        e = Refuse("| test | scenario | grandeur | minimum | maximum | unite | etape | source |\n|---|---|---|---|---|---|---|---|\n");
        Assert.Contains("ligne 1", e.Message);
        Assert.Contains("dans cet ordre", e.Message);

        e = Refuse("| test | grandeur | scenario | minimum | maximum | unite | etape | source |\n| T1 | rebonds_par_match | essai | 10 | 20 | rebonds | socle | essai |\n");
        Assert.Contains("ligne 2", e.Message);
        Assert.Contains("ligne de tirets", e.Message);

        e = Refuse("# Rien que du texte\n");
        Assert.Contains("aucun tableau des seuils", e.Message);
    }

    [Fact(DisplayName = "Seuils : l'empreinte du fichier ne dépend pas des fins de ligne, et change dès qu'un seuil change")]
    public void EmpreinteEtFinsDeLigne()
    {
        string unix = EnTete + "| T1 | rebonds_par_match | essai | 10 | 20 | rebonds | socle | essai |\n";
        string windows = unix.Replace("\n", "\r\n");
        string vieuxMac = unix.Replace("\n", "\r");
        string empreinte = TableauDesSeuils.Lire(unix, "f").Empreinte;
        Assert.Matches("^[0-9a-f]{4}\\.[0-9a-f]{4}\\.[0-9a-f]{4}$", empreinte);
        Assert.Equal(empreinte, TableauDesSeuils.Lire(windows, "f").Empreinte);
        Assert.Equal(empreinte, TableauDesSeuils.Lire(vieuxMac, "f").Empreinte);
        Assert.Single(TableauDesSeuils.Lire(windows, "f").Lignes);
        Assert.NotEqual(empreinte, TableauDesSeuils.Lire(unix.Replace("| 20 |", "| 21 |"), "f").Empreinte);
    }

    [Fact(DisplayName = "Seuils : un fichier absent est annoncé en français, avec son chemin")]
    public void FichierAbsent()
    {
        var e = Assert.Throws<ErreurDeDonnees>(() => TableauDesSeuils.LireFichier(Depot.CopieDesDonnees(), "donnees/factice/absent.md"));
        Assert.Contains("Fichier introuvable : donnees/factice/absent.md", e.Message);
    }

    [Fact(DisplayName = "Seuils d'essai du dépôt : huit colonnes, au moins quatre lignes, les trois façons de résumer, une grandeur d'événements, une de positions, une par équipe")]
    public void FichierDuDepot()
    {
        TableauDesSeuils t = TableauDesSeuils.LireFichier(Depot.Racine, "donnees/factice/seuils-d-essai.md");
        Assert.True(t.Lignes.Count >= 4);
        var grandeurs = new List<Grandeur>();
        foreach (LigneDeSeuil l in t.Lignes)
        {
            Assert.Equal("seuil d'essai, sans valeur de football", l.Source);
            Assert.Equal("essai", l.Scenario);
            Grandeur? g = Catalogue.Trouver(l.Grandeur);
            Assert.True(g != null, $"Ligne {l.NumeroDeLigne} : la grandeur {l.Grandeur} n'existe pas dans le module Mesures.");
            grandeurs.Add(g!);
        }
        // Le fichier d'essai du factice n'a pas de possession : la façon « écart autour de 50 » est éprouvée par les tests du lot à deux scénarios.
        foreach (FaconDeResumer facon in Enum.GetValues<FaconDeResumer>().Where(f => f != FaconDeResumer.EcartAutourDeCinquanteDUnRapport))
            Assert.Contains(grandeurs, g => g.Facon == facon);
        bool DesPositions(Grandeur g) => Catalogue.Quantites.Any(q => q.TireeDesPositions && (q.Nom == g.Quantite || q.Nom == g.Diviseuse));
        Assert.Contains(grandeurs, g => DesPositions(g));
        Assert.Contains(grandeurs, g => !DesPositions(g) && !g.Nom.EndsWith("_A") && !g.Nom.EndsWith("_B"));
        Assert.Contains(grandeurs, g => g.Nom.EndsWith("_A") || g.Nom.EndsWith("_B"));
    }
}
