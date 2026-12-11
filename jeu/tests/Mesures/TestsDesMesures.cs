using Jeu.Match.Contrat;
using Jeu.Match.Factice;
using Jeu.Mesures;
using Xunit;

namespace Jeu.Tests.Mesures;

public class TestsDesMesures
{
    [Fact(DisplayName = "Mesures : un journal écrit à la main donne les comptes attendus, événements dans le désordre compris")]
    public void ComptesDesEvenements()
    {
        MesuresDUnMatch m = JournalALaMain.Mesurer(JournalALaMain.Texte());
        Assert.Equal(5, m.Graine);
        Assert.Equal("aaaa.bbbb.cccc", m.Empreinte);
        Assert.Equal(2, m.Valeur(Catalogue.Pas));
        Assert.Equal(3, m.Valeur(Catalogue.Trames));
        Assert.Equal(5, m.Valeur(Catalogue.Evenements));
        Assert.Equal(1, m.Valeur(Catalogue.Rebonds));
        Assert.Equal(3, m.Valeur(Catalogue.Contacts));
        Assert.Equal(1, m.Valeur(Catalogue.ContactsA));
        Assert.Equal(2, m.Valeur(Catalogue.ContactsB));
        Assert.Equal(1, m.Valeur(Catalogue.Signaux));
        Assert.Equal(1, m.Valeur(Catalogue.SignauxA));
        Assert.Equal(0, m.Valeur(Catalogue.SignauxB));
        Assert.Equal(0, m.Valeur(Catalogue.AnomaliesTechniques));
    }

    [Fact(DisplayName = "Mesures : les distances tirées des positions tombent juste, les joueurs sont retrouvés par leur numéro")]
    public void DistancesTireesDesPositions()
    {
        MesuresDUnMatch m = JournalALaMain.Mesurer(JournalALaMain.Texte());
        Assert.True(m.PositionsFournies);
        // Le ballon fait 5 mètres (3 et 4), puis ne bouge plus.
        Assert.Equal(500, m.Valeur(Catalogue.DistanceDuBallonCm));
        // Hauteurs : 0, puis 1,50 m, puis 0,50 m.
        Assert.Equal(200, m.Valeur(Catalogue.HauteurDuBallonCumuleeCm));
        // Équipe A : le 7 fait 3 mètres, le 4 fait 10 mètres (6 et 8).
        Assert.Equal(1300, m.Valeur(Catalogue.DistanceDesJoueursCmA));
        // Équipe B : le 1 fait 5 mètres.
        Assert.Equal(500, m.Valeur(Catalogue.DistanceDesJoueursCmB));
    }

    [Fact(DisplayName = "Mesures : un événement de genre anomalie_technique est compté comme anomalie technique")]
    public void AnomalieComptee()
    {
        MesuresDUnMatch m = JournalALaMain.Mesurer(JournalALaMain.Texte(5, JournalALaMain.Anomalie, JournalALaMain.Anomalie));
        Assert.Equal(2, m.Valeur(Catalogue.AnomaliesTechniques));
        Assert.Equal(7, m.Valeur(Catalogue.Evenements));
    }

    [Fact(DisplayName = "Mesures : un journal sans positions le dit, et ses comptes d'événements restent justes")]
    public void JournalSansPositions()
    {
        string texte = string.Join("\n", new[] { JournalALaMain.Entete(5, "aucune") }.Concat(JournalALaMain.Evenements).Append(JournalALaMain.Fin(5, 0))) + "\n";
        MesuresDUnMatch m = JournalALaMain.Mesurer(texte);
        Assert.False(m.PositionsFournies);
        Assert.Equal(3, m.Valeur(Catalogue.Contacts));
        Assert.Equal(0, m.Valeur(Catalogue.DistanceDuBallonCm));
    }

    [Fact(DisplayName = "Mesures : un journal coupé (sans ligne de fin) est refusé avec un message en français")]
    public void JournalCoupe()
    {
        string texte = JournalALaMain.Entete() + "\n" + JournalALaMain.Trames[0] + "\n";
        var e = Assert.Throws<JournalIllisible>(() => JournalALaMain.Mesurer(texte));
        Assert.Contains("ligne de fin", e.Message);
    }

    [Fact(DisplayName = "Mesures : le journal du moteur factice se mesure sans rien savoir du moteur, et les comptes collent à la ligne de fin")]
    public void JournalDuFactice()
    {
        List<LigneEcrite> journal = MatchCourt.Jouer(MatchCourt.Entree(graine: 42));
        MesuresDUnMatch m = CalculDesMesures.Mesurer(journal.Select(l => l.Ligne));
        var fin = (Fin)journal[^1].Ligne;
        Assert.Equal(42, m.Graine);
        Assert.Equal(fin.Empreinte, m.Empreinte);
        Assert.Equal(fin.Pas, m.Valeur(Catalogue.Pas));
        Assert.Equal(fin.Trames, m.Valeur(Catalogue.Trames));
        Assert.Equal(fin.Evenements, m.Valeur(Catalogue.Evenements));
        // Les trois genres du moteur factice font tous les événements : rien n'échappe au compte.
        Assert.Equal(fin.Evenements, m.Valeur(Catalogue.Rebonds) + m.Valeur(Catalogue.Contacts) + m.Valeur(Catalogue.Signaux));
        Assert.Equal(m.Valeur(Catalogue.Contacts), m.Valeur(Catalogue.ContactsA) + m.Valeur(Catalogue.ContactsB));
        Assert.Equal(m.Valeur(Catalogue.Signaux), m.Valeur(Catalogue.SignauxA) + m.Valeur(Catalogue.SignauxB));
        Assert.Equal(0, m.Valeur(Catalogue.AnomaliesTechniques));
        Assert.True(m.Valeur(Catalogue.DistanceDuBallonCm) > 0);
        // Les mêmes genres, écrits ici et dans le moteur : si l'un change, ce test le dit.
        Assert.Equal(MoteurFactice.GenreRebond, Catalogue.GenreRebond);
        Assert.Equal(MoteurFactice.GenreContact, Catalogue.GenreContact);
        Assert.Equal(MoteurFactice.GenreSignal, Catalogue.GenreSignal);
    }

    [Fact(DisplayName = "Mesures : le même journal donne deux fois les mêmes mesures, lu en mémoire ou relu depuis son texte")]
    public void MemeJournalMemesMesures()
    {
        List<LigneEcrite> journal = MatchCourt.Jouer(MatchCourt.Entree(graine: 7));
        MesuresDUnMatch enMemoire = CalculDesMesures.Mesurer(journal.Select(l => l.Ligne));
        MesuresDUnMatch relu = JournalALaMain.Mesurer(string.Join("\n", journal.Select(l => l.Texte)) + "\n");
        Assert.Equal(enMemoire.Quantites, relu.Quantites);
        Assert.Equal(enMemoire.Empreinte, relu.Empreinte);
    }

    [Fact(DisplayName = "Mesures : chaque grandeur du catalogue nomme des quantités qui existent, et les noms sont uniques")]
    public void CatalogueCoherent()
    {
        Assert.Equal(Catalogue.Quantites.Count, Catalogue.Quantites.Select(q => q.Nom).ToHashSet().Count);
        Assert.Equal(Catalogue.Grandeurs.Count, Catalogue.Grandeurs.Select(g => g.Nom).ToHashSet().Count);
        foreach (Grandeur g in Catalogue.Grandeurs)
        {
            Assert.True(Catalogue.Rang(g.Quantite) >= 0, $"La grandeur {g.Nom} nomme la quantité inconnue {g.Quantite}.");
            Assert.Equal(g.Facon is FaconDeResumer.RapportDeDeuxTotaux or FaconDeResumer.EcartAutourDeCinquanteDUnRapport, g.Diviseuse != null);
            if (g.Diviseuse != null) Assert.True(Catalogue.Rang(g.Diviseuse) >= 0);
            Assert.True(g.Diviseur >= 1);
            // Une grandeur par équipe le dit par son nom, et réciproquement.
            bool quantiteParEquipe = g.Quantite.EndsWith("_A") || g.Quantite.EndsWith("_B");
            Assert.Equal(quantiteParEquipe, g.Nom.EndsWith("_A") || g.Nom.EndsWith("_B"));
        }
        Assert.Null(Catalogue.Trouver("possession_A"));
        Assert.NotNull(Catalogue.Trouver("rebonds_par_match"));
    }
}
