using Jeu.Commande;
using Jeu.Lot;
using Jeu.Match.Contrat;
using Jeu.Mesures;
using Xunit;

namespace Jeu.Tests.Mesures;

/// <summary>
/// Étape 2.5b : le lot compte les fautes, les coups francs, les duels au sol et les tacles, les duels aériens et les têtes.
/// Un journal écrit à la main, dont chaque chiffre se vérifie de tête, puis le vrai match de la graine 42 (en test de commande).
/// Ce sont des signaux : aucun test ici ne fixe un seuil, et aucun ne compare à un repère réel.
/// </summary>
public class TestsDesDuelsEtDesFautes
{
    private static string Ev(string genre, string equipe, string issue, string suite = "") =>
        "{\"type\":\"evenement\",\"pas\":1,\"genre\":\"" + genre + "\",\"joueur\":4,\"equipe\":\"" + equipe + "\",\"position\":[1.00,1.00],\"issue\":\"" + issue + "\"" + suite + "}";

    private static string Duel(string equipeVainqueur, string sorte, string declencheur, string issue) =>
        Ev("duel", equipeVainqueur, issue, ",\"sorte\":\"" + sorte + "\",\"perdant\":7,\"declencheur\":\"" + declencheur + "\"");

    private static string Tete(string equipe, string duel, string issue) => Ev("tete", equipe, issue, ",\"duel\":\"" + duel + "\"");

    /// <summary>
    /// 3 fautes (2 de A, 1 de B) ; 3 coups francs tirés (1 de A, 2 de B) et une remise en touche qui ne compte pas ;
    /// 6 duels au sol : tacle gagné, tacle_et_dribble gagné, tacle perdu (éliminé), tacle perdu (faute), dribble gagné par le porteur, dribble gagné par le défenseur ;
    /// 3 duels aériens (A, A, B gagnent) ; 4 têtes : 2 avec duel (dont un dégagement), 2 sans duel (dont un dégagement).
    /// </summary>
    private static MesuresDUnMatch Mesurer()
    {
        string[] evenements =
        {
            Ev("faute", "A", "coup_franc", ",\"victime\":2"), Ev("faute", "A", "coup_franc", ",\"victime\":2"), Ev("faute", "B", "coup_franc", ",\"victime\":2"),
            Ev("remise_en_jeu", "A", "jouee", ",\"sorte\":\"coup_franc\""), Ev("remise_en_jeu", "B", "jouee", ",\"sorte\":\"coup_franc\""),
            Ev("remise_en_jeu", "B", "jouee", ",\"sorte\":\"coup_franc\""), Ev("remise_en_jeu", "A", "jouee", ",\"sorte\":\"touche\""),
            Duel("A", "sol", "tacle", "ballon_gagne"), Duel("B", "sol", "tacle_et_dribble", "ballon_gagne"),
            Duel("A", "sol", "tacle", "defenseur_elimine"), Duel("B", "sol", "tacle", "faute"),
            Duel("A", "sol", "dribble", "defenseur_elimine"), Duel("A", "sol", "dribble", "ballon_gagne"),
            Duel("A", "aerien", "tete", "tete_gagnee"), Duel("A", "aerien", "tete", "tete_gagnee"), Duel("B", "aerien", "tete", "tete_gagnee"),
            Tete("A", "oui", "remise"), Tete("B", "oui", "degagement"), Tete("A", "non", "remise"), Tete("B", "non", "degagement"),
        };
        string texte = string.Join("\n", new[] { JournalALaMain.Entete() }.Concat(JournalALaMain.Trames).Concat(evenements).Append(JournalALaMain.Fin(evenements.Length))) + "\n";
        return JournalALaMain.Mesurer(texte);
    }

    [Fact(DisplayName = "2.5b, fautes : les événements faute, comptés par équipe du fautif")]
    public void Fautes()
    {
        MesuresDUnMatch m = Mesurer();
        Assert.Equal(2L, m.Valeur(Catalogue.FautesA));
        Assert.Equal(1L, m.Valeur(Catalogue.FautesB));
    }

    [Fact(DisplayName = "2.5b, coups francs : les remises en jeu de sorte coup_franc, par équipe du tireur ; une touche ne compte pas")]
    public void CoupsFrancs()
    {
        MesuresDUnMatch m = Mesurer();
        Assert.Equal(1L, m.Valeur(Catalogue.CoupsFrancsA));
        Assert.Equal(2L, m.Valeur(Catalogue.CoupsFrancsB));
    }

    [Fact(DisplayName = "2.5b, duels au sol : tous les duels de sorte sol, puis gagnés par le défenseur, par le porteur, et finis en faute")]
    public void DuelsAuSol()
    {
        MesuresDUnMatch m = Mesurer();
        Assert.Equal(6L, m.Valeur(Catalogue.DuelsSol));
        Assert.Equal(3L, m.Valeur(Catalogue.DuelsSolGagnesParLeDefenseur));
        Assert.Equal(2L, m.Valeur(Catalogue.DuelsSolGagnesParLePorteur));
        Assert.Equal(1L, m.Valeur(Catalogue.DuelsSolFautes));
    }

    [Fact(DisplayName = "2.5b, tacles : gagnés et perdus ne comptent que les duels dont le déclencheur est tacle ou tacle_et_dribble ; un dribble seul n'est pas un tacle ; la faute est perdue et comptée à part")]
    public void Tacles()
    {
        MesuresDUnMatch m = Mesurer();
        Assert.Equal(2L, m.Valeur(Catalogue.TaclesGagnes));
        Assert.Equal(2L, m.Valeur(Catalogue.TaclesPerdus));
        Assert.Equal(1L, m.Valeur(Catalogue.TaclesFautes));
    }

    [Fact(DisplayName = "2.5b, duels aériens : gagnés par chaque équipe (les perdus de l'une sont les gagnés de l'autre)")]
    public void DuelsAeriens()
    {
        MesuresDUnMatch m = Mesurer();
        Assert.Equal(2L, m.Valeur(Catalogue.DuelsAeriensGagnesA));
        Assert.Equal(1L, m.Valeur(Catalogue.DuelsAeriensGagnesB));
        Assert.Equal(6L, m.Valeur(Catalogue.DuelsSol));
    }

    [Fact(DisplayName = "2.5b, têtes : toutes les têtes, celles sans duel, et les dégagements de la tête")]
    public void Tetes()
    {
        MesuresDUnMatch m = Mesurer();
        Assert.Equal(4L, m.Valeur(Catalogue.Tetes));
        Assert.Equal(2L, m.Valeur(Catalogue.TetesSansDuel));
        Assert.Equal(2L, m.Valeur(Catalogue.TetesDegagements));
    }

    [Fact(DisplayName = "2.5b : un journal sans faute ni duel donne des zéros (rien n'est inventé) et le rendu ne divise pas par zéro")]
    public void JournalSansDuels()
    {
        MesuresDUnMatch m = JournalALaMain.Mesurer(JournalALaMain.Texte());
        Assert.All(new[] { Catalogue.FautesA, Catalogue.FautesB, Catalogue.CoupsFrancsA, Catalogue.DuelsSol, Catalogue.TaclesGagnes, Catalogue.TaclesPerdus,
            Catalogue.DuelsAeriensGagnesA, Catalogue.DuelsAeriensGagnesB, Catalogue.Tetes }, n => Assert.Equal(0L, m.Valeur(n)));
        string texte = string.Join("\n", RenduDuLot.DuelsEtFautes(new[] { m }));
        Assert.Contains("Fautes : A 0, B 0, en tout 0 (0,0 par équipe et par match)", texte);
        Assert.Contains("gagnés 0 (0,0 par équipe et par match, —)", texte);
    }

    [Fact(DisplayName = "2.5b, rendu : une ligne par mesure, avec les chiffres du journal écrit à la main, le repère réel et sa source à côté, sans verdict ni seuil")]
    public void Rendu()
    {
        IReadOnlyList<string> l = RenduDuLot.DuelsEtFautes(new[] { Mesurer() });
        Assert.Equal(8, l.Count);
        Assert.StartsWith("Fautes, duels et tacles, sur 1 match : des signaux à lire, pas des seuils.", l[0]);
        Assert.StartsWith("  Fautes : A 2, B 1, en tout 3 (1,5 par équipe et par match). Repère réel : 11 à 13 par équipe et par match (FBref/Opta", l[1]);
        Assert.Contains("recherche/statistiques/03", l[1]);
        Assert.StartsWith("  Coups francs tirés : A 1, B 2, en tout 3 (1,5 par équipe et par match)", l[2]);
        Assert.StartsWith("  Duels au sol : 6 (6,0 par match) ; gagnés par le défenseur 3 (50,0 %), par le porteur 2 (33,3 %), faute du défenseur 1 (16,7 %).", l[3]);
        Assert.StartsWith("  Tacles (un duel au sol dont le déclencheur est « tacle » ou « tacle_et_dribble ») : tentés 4 (2,0 par équipe et par match), gagnés 2 (1,0 par équipe et par match, 50,0 %), perdus 2 (1,0 par équipe et par match), dont 1 fautes.", l[4]);
        Assert.Contains("tentés 15 à 18, gagnés 9 à 10,5", l[4]);
        Assert.StartsWith("  Duels aériens : 3 (3,0 par match) ; gagnés par A 2 (perdus par B), gagnés par B 1 (perdus par A) ; part gagnée par A 66,7 %.", l[5]);
        Assert.Contains("24 à 31 par match", l[5]);
        Assert.StartsWith("  Têtes : 4 (4,0 par match) ; sans duel 2 (50,0 %), dégagements de la tête 2 (50,0 %).", l[6]);
        Assert.Contains("Tierney", l[6]);
        Assert.StartsWith("  Tirs contrés : 0 sur 0 tirs (—) (0,0 par match).", l[7]);
        Assert.DoesNotContain(l, x => x.Contains("VERT") || x.Contains("ROUGE"));
        // Aucune de ces grandeurs n'est une grandeur de seuil : le tableau des seuils ne les nomme pas.
        Assert.All(new[] { "fautes", "tacles", "duels_aeriens", "tetes", "coups_francs" }, g => Assert.Null(Catalogue.Trouver(g)));
    }

    [Fact(DisplayName = "2.5b : le détail par match (tableur) porte une colonne par nouvelle quantité, et le lot agrège la somme des matchs")]
    public void LotSommeDesMatchs()
    {
        MesuresDUnMatch m = Mesurer();
        IReadOnlyList<string> deux = RenduDuLot.DuelsEtFautes(new[] { m, m });
        Assert.StartsWith("Fautes, duels et tacles, sur 2 matchs :", deux[0]);
        Assert.StartsWith("  Fautes : A 4, B 2, en tout 6 (1,5 par équipe et par match)", deux[1]);
        Assert.Contains("fautes_A", Catalogue.Quantites.Select(q => q.Nom));
        Assert.Contains("tetes_degagements", Catalogue.Quantites.Select(q => q.Nom));
    }

    [Fact(DisplayName = "2.5b, match de la graine 42 (moteur à agents, empreinte 6adb.4c65.52ef inchangée par ces mesures) : fautes A 1 et B 1, coups francs 1 et 1, 23 duels au sol (11 gagnés par le défenseur, 10 par le porteur, 2 fautes), tacles 10 gagnés et 9 perdus dont 2 fautes, duels aériens 5 gagnés par A et 2 par B, 68 têtes dont 61 sans duel et 2 dégagements, 23 tirs contrés. Un relevé, pas une cible : rien n'a été réglé pour l'obtenir")]
    public void Match42()
    {
        PreparationDuMatch preparation = PreparationDuMatch.Preparer(Depot.Racine, null, null);
        EntreeDuMatch entree = preparation.Entree(42, true);
        MesuresDUnMatch m = CalculDesMesures.Mesurer(JournalDuMatch.Jouer(preparation.Moteur, entree).Select(l => l.Ligne));
        Assert.Equal("6adb.4c65.52ef", m.Empreinte);
        Assert.Equal(new long[] { 1, 1, 1, 1 }, new[] { Catalogue.FautesA, Catalogue.FautesB, Catalogue.CoupsFrancsA, Catalogue.CoupsFrancsB }.Select(m.Valeur));
        Assert.Equal(new long[] { 23, 11, 10, 2 }, new[] { Catalogue.DuelsSol, Catalogue.DuelsSolGagnesParLeDefenseur, Catalogue.DuelsSolGagnesParLePorteur, Catalogue.DuelsSolFautes }.Select(m.Valeur));
        Assert.Equal(new long[] { 10, 9, 2 }, new[] { Catalogue.TaclesGagnes, Catalogue.TaclesPerdus, Catalogue.TaclesFautes }.Select(m.Valeur));
        Assert.Equal(new long[] { 5, 2 }, new[] { Catalogue.DuelsAeriensGagnesA, Catalogue.DuelsAeriensGagnesB }.Select(m.Valeur));
        Assert.Equal(new long[] { 68, 61, 2 }, new[] { Catalogue.Tetes, Catalogue.TetesSansDuel, Catalogue.TetesDegagements }.Select(m.Valeur));
        Assert.Equal(23L, m.Valeur(Catalogue.TirsContres));
        // Chaque faute naît d'un tacle (R82) : les fautes sifflées sont exactement les duels au sol finis en faute.
        Assert.Equal(m.Valeur(Catalogue.FautesA) + m.Valeur(Catalogue.FautesB), m.Valeur(Catalogue.DuelsSolFautes));
    }
}
