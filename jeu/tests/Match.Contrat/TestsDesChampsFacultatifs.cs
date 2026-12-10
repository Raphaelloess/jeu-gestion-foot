using Jeu.Match.Contrat;
using Jeu.Match.Factice;
using Jeu.Noyau;
using Xunit;

namespace Jeu.Tests.Contrat;

/// <summary>
/// Tâche 1.0a : le champ « depart » de l'entrée, les champs facultatifs de l'en-tête (plan 0.4) et les
/// noms réservés. Ce qui compte d'abord : rien ne bouge pour le moteur factice.
/// </summary>
public class TestsDesChampsFacultatifs
{
    private static readonly MoteurDeTest Moteur = new((_, _) => Array.Empty<LigneDuJournal>());

    private static readonly string[] NomsFacultatifsDEntete =
        { "carte_de_valeur", "gardien_provisoire", "zones", "reglages_moteur_non_lus", "situation" };

    private static readonly string[] NomsFacultatifsDEquipe = { "gardien", "ligne_defensive", "meneur_ligne", "ligne_du_milieu" };

    private static FacultatifsDEntete UnEnteteComplet() => new()
    {
        CarteDeValeur = new CarteDeValeur(Valeur.Fixe(3, 1), Valeur.De(100), Valeur.Fixe(5, 3)),
        GardienProvisoire = true,
        Zones = new ZonesDEntete(
            new long[] { -5250, -2625, 0, 2625, 5250 },
            new long[] { -3400, -2040, -680, 680, 2040, 3400 },
            3500),
        ReglagesMoteurNonLus = new[] { "defense.periode", "tacle.seuil" },
        Situation = new SituationDEntete("course", "aaaa.bbbb.cccc",
            Valeur.Objet(new[] { new Champ("pastille", Valeur.Nul), new Champ("hauteur_du_ballon", Valeur.De(true)) })),
    };

    [Fact(DisplayName = "Contrat (1.0a) : sans champ facultatif, l'en-tête est celui du socle, au caractère près")]
    public void SansFacultatifLEnteteNeChangePas()
    {
        EntreeDuMatch entree = MatchCourt.Entree();
        string avant = EcritureDuJournal.Ecrire(Entete.PourUnMatch(Moteur, entree, 10, "continues", Array.Empty<string>()));
        string apres = EcritureDuJournal.Ecrire(Entete.PourUnMatch(Moteur, entree, 10, "continues", Array.Empty<string>(),
            facultatifs: FacultatifsDEntete.Aucun, facultatifsEquipeA: FacultatifsDEquipe.Aucun, facultatifsEquipeB: new FacultatifsDEquipe()));
        Assert.Equal(avant, apres);
        foreach (string nom in NomsFacultatifsDEntete.Concat(NomsFacultatifsDEquipe))
            Assert.DoesNotContain("\"" + nom + "\"", apres);

        // L'en-tête réel du moteur factice ne porte aucun des nouveaux champs.
        string enteteFactice = MatchCourt.Jouer(MatchCourt.Entree())[0].Texte;
        foreach (string nom in NomsFacultatifsDEntete.Concat(NomsFacultatifsDEquipe).Append("depart"))
            Assert.DoesNotContain("\"" + nom + "\"", enteteFactice);
    }

    [Fact(DisplayName = "Contrat (1.0a) : tous les champs facultatifs s'écrivent dans l'ordre fixé, se relisent et se réécrivent à l'identique")]
    public void TousLesFacultatifs()
    {
        EntreeDuMatch entree = MatchCourt.Entree(joueursA: 3, joueursB: 1);
        Entete entete = Entete.PourUnMatch(Moteur, entree, 10, "continues", Array.Empty<string>(),
            champsAjoutes: new[] { new Champ("champ_du_futur", Valeur.De(1)) },
            facultatifs: UnEnteteComplet(),
            facultatifsEquipeA: new FacultatifsDEquipe { Gardien = 1, LigneDefensive = new[] { 2, 3 }, MeneurLigne = 2, LigneDuMilieu = Array.Empty<int>() },
            facultatifsEquipeB: new FacultatifsDEquipe { Gardien = 1 });
        string texte = EcritureDuJournal.Ecrire(entete);

        Assert.Contains(
            "\"A\":{\"nom\":\"Équipe A\",\"joueurs\":[{\"numero\":1},{\"numero\":2},{\"numero\":3}]," +
            "\"gardien\":1,\"ligne_defensive\":[2,3],\"meneur_ligne\":2,\"ligne_du_milieu\":[]}", texte);
        Assert.Contains("\"B\":{\"nom\":\"Équipe B\",\"joueurs\":[{\"numero\":1}],\"gardien\":1}", texte);
        Assert.EndsWith(
            "}," +
            "\"carte_de_valeur\":{\"max\":0.3,\"portee\":100,\"plancher\":0.005}," +
            "\"gardien_provisoire\":true," +
            "\"zones\":{\"x\":[-52.50,-26.25,0.00,26.25,52.50],\"y\":[-34.00,-20.40,-6.80,6.80,20.40,34.00],\"limite_relance\":35.00}," +
            "\"reglages_moteur_non_lus\":[\"defense.periode\",\"tacle.seuil\"]," +
            "\"situation\":{\"nom\":\"course\",\"empreinte\":\"aaaa.bbbb.cccc\",\"affichage\":{\"pastille\":null,\"hauteur_du_ballon\":true}}," +
            "\"champ_du_futur\":1}", texte);

        var relu = (Entete)LectureDuJournal.LireLigne(texte, 1)!;
        Assert.Equal(texte, EcritureDuJournal.Ecrire(relu));
        Assert.True(relu.Facultatifs.GardienProvisoire);
        Assert.Equal(3500, relu.Facultatifs.Zones!.LimiteRelanceCm);
        Assert.Equal(new[] { "defense.periode", "tacle.seuil" }, relu.Facultatifs.ReglagesMoteurNonLus);
        Assert.Equal("course", relu.Facultatifs.Situation!.Nom);
        Assert.Equal(new[] { 2, 3 }, relu.EquipeA.Facultatifs.LigneDefensive);
        Assert.Equal(2, relu.EquipeA.Facultatifs.MeneurLigne);
        Assert.Null(relu.EquipeB.Facultatifs.MeneurLigne);
        Assert.Null(relu.EquipeB.Facultatifs.LigneDuMilieu);
        // Les champs nommés ne se retrouvent pas en double parmi les champs ajoutés.
        Assert.Equal("champ_du_futur", relu.ChampsAjoutes.Single().Nom);
        Assert.Empty(relu.EquipeA.ChampsAjoutes);
    }

    [Fact(DisplayName = "Contrat (1.0a) : un journal sans champ facultatif se relit avec chaque champ facultatif à « rien »")]
    public void JournalAncienSeRelit()
    {
        string texte = MatchCourt.Jouer(MatchCourt.Entree())[0].Texte;
        var relu = (Entete)LectureDuJournal.LireLigne(texte, 1)!;
        Assert.Equal(FacultatifsDEntete.Aucun, relu.Facultatifs);
        Assert.Equal(new FacultatifsDEquipe(), relu.EquipeA.Facultatifs);
        Assert.Null(relu.EquipeA.Facultatifs.Gardien);
        Assert.Empty(relu.ChampsAjoutes);
    }

    public static IEnumerable<object[]> NomsReservesDEntete() => NomsFacultatifsDEntete.Select(n => new object[] { n });
    public static IEnumerable<object[]> NomsReservesDEquipe() => NomsFacultatifsDEquipe.Select(n => new object[] { n });

    [Theory(DisplayName = "Contrat (1.0a) : un champ facultatif de l'en-tête ne peut pas être écrit comme champ ajouté")]
    [MemberData(nameof(NomsReservesDEntete))]
    public void FacultatifDEnteteReserve(string nom)
    {
        Entete entete = Entete.PourUnMatch(Moteur, MatchCourt.Entree(), 10, "continues", Array.Empty<string>(),
            champsAjoutes: new[] { new Champ(nom, Valeur.De(1)) });
        var e = Assert.Throws<InvalidOperationException>(() => EcritureDuJournal.Ecrire(entete));
        Assert.Contains($"« {nom} » est réservé", e.Message);
    }

    [Theory(DisplayName = "Contrat (1.0a) : un champ facultatif d'une équipe ne peut pas être écrit comme champ ajouté")]
    [MemberData(nameof(NomsReservesDEquipe))]
    public void FacultatifDEquipeReserve(string nom)
    {
        Entete entete = Entete.PourUnMatch(Moteur, MatchCourt.Entree(), 10, "continues", Array.Empty<string>(),
            champsAjoutesEquipeA: new[] { new Champ(nom, Valeur.De(1)) });
        var e = Assert.Throws<InvalidOperationException>(() => EcritureDuJournal.Ecrire(entete));
        Assert.Contains($"« {nom} » est réservé", e.Message);
    }

    [Theory(DisplayName = "Contrat (1.0a, demande 15) : « type » et les six champs communs sont refusés comme champs propres d'un événement")]
    [InlineData("type")]
    [InlineData("pas")]
    [InlineData("genre")]
    [InlineData("joueur")]
    [InlineData("equipe")]
    [InlineData("position")]
    [InlineData("issue")]
    public void NomsReservesDUnEvenement(string nom)
    {
        var ev = new Evenement { Pas = 1, Genre = "duel", ChampsPropres = new[] { new Champ(nom, Valeur.De("sol")) } };
        var e = Assert.Throws<InvalidOperationException>(() => EcritureDuJournal.Ecrire(ev));
        Assert.Contains($"« {nom} » est réservé", e.Message);
        // « sorte » est le nom pris à la place de « type » (demande 15) : il passe.
        EcritureDuJournal.Ecrire(new Evenement { Pas = 1, Genre = "duel", ChampsPropres = new[] { new Champ("sorte", Valeur.De("sol")) } });
    }

    [Theory(DisplayName = "Contrat (1.0a) : « reglages_moteur_non_lus » doit être triée et sans doublon")]
    [InlineData("b", "a")]
    [InlineData("a", "a")]
    public void ReglagesMoteurNonLusRanges(string premier, string second)
    {
        Entete entete = Entete.PourUnMatch(Moteur, MatchCourt.Entree(), 10, "continues", Array.Empty<string>(),
            facultatifs: new FacultatifsDEntete { ReglagesMoteurNonLus = new[] { premier, second } });
        Assert.Throws<InvalidOperationException>(() => EcritureDuJournal.Ecrire(entete));
    }

    [Fact(DisplayName = "Contrat (1.0a) : la carte de valeur n'accepte que des nombres entiers ou fixes, jamais un réel libre")]
    public void CarteDeValeurSansReelLibre()
    {
        Entete entete = Entete.PourUnMatch(Moteur, MatchCourt.Entree(), 10, "continues", Array.Empty<string>(),
            facultatifs: new FacultatifsDEntete { CarteDeValeur = new CarteDeValeur(Valeur.Reel(0.3), Valeur.De(100), Valeur.Fixe(5, 3)) });
        Assert.Throws<InvalidOperationException>(() => EcritureDuJournal.Ecrire(entete));
    }

    [Fact(DisplayName = "Contrat (1.0a, demande 4) : un match n'a pas de départ imposé ; le moteur factice refuse un départ rempli, avec un message")]
    public void DepartRefuseParLeFactice()
    {
        Assert.Null(MatchCourt.Entree().Depart);
        EntreeDuMatch avecDepart = MatchCourt.Entree() with { Depart = Valeur.Objet(new[] { new Champ("duree", Valeur.De(50)) }) };
        ErreurDEntree e = Assert.Throws<ErreurDEntree>(() => MatchCourt.Jouer(avecDepart));
        Assert.Contains("ne joue pas les situations de test", e.Message);
        Assert.Contains("moteur à agents", e.Message);
    }

    [Fact(DisplayName = "Contrat (1.0a) : la composition d'une équipe compte dans l'empreinte des équipes, et son absence ne change rien")]
    public void CompositionDansLEmpreinte()
    {
        EntreeDuMatch sans = MatchCourt.Entree();
        EntreeDuMatch avec = sans with
        {
            Equipes = sans.Equipes with { A = sans.Equipes.A with { Composition = Enumerable.Range(1, 11).ToArray() } },
        };
        EntreeDuMatch autre = sans with
        {
            Equipes = sans.Equipes with { A = sans.Equipes.A with { Composition = Enumerable.Range(1, 11).Reverse().ToArray() } },
        };
        EmpreintesDEntete e0 = EmpreintesDesEntrees.Calculer(sans);
        EmpreintesDEntete e1 = EmpreintesDesEntrees.Calculer(avec);
        EmpreintesDEntete e2 = EmpreintesDesEntrees.Calculer(autre);
        Assert.NotEqual(e0.Equipes, e1.Equipes);
        Assert.NotEqual(e1.Equipes, e2.Equipes);
        Assert.Equal(e0.Reglages, e1.Reglages);
        Assert.Equal(e0.Tactiques, e1.Tactiques);
    }
}
