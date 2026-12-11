using Jeu.Match.Contrat;
using Jeu.Mesures;
using Xunit;

namespace Jeu.Tests.Mesures;

/// <summary>
/// Les 31 quantités de l'étape 1 (tâche 1.5b), sur un journal écrit à la main dont chaque chiffre se vérifie de tête.
/// Le même calcul est refait, sans le code du jeu, par specs/equilibrage/mesures_de_controle.py sur de vrais journaux.
/// </summary>
public class TestsDesMesuresDeLEtape1
{
    private static string Joueurs(int n) => "[" + string.Join(",", Enumerable.Range(1, n).Select(i => "{\"numero\":" + i + "}")) + "]";

    private static string Entete(bool complet = true) =>
        "{\"type\":\"entete\",\"format\":\"journal-de-match\",\"version_format\":1,\"moteur\":{\"nom\":\"ecrit_a_la_main\",\"version\":1},\"graine\":9," +
        "\"pas_par_seconde\":10,\"terrain\":{\"longueur\":105,\"largeur\":68}," +
        "\"equipes\":{\"A\":{\"nom\":\"a\",\"joueurs\":" + Joueurs(4) + (complet ? ",\"gardien\":1,\"ligne_defensive\":[2],\"meneur_ligne\":2,\"ligne_du_milieu\":[3]" : "") + "}," +
        "\"B\":{\"nom\":\"b\",\"joueurs\":" + Joueurs(1) + (complet ? ",\"gardien\":1" : "") + "}}," +
        "\"fournit\":\"continues\",\"reglages_tactiques_non_lus\":[],\"empreintes\":{\"reglages\":\"r\",\"equipes\":\"e\",\"tactiques\":\"t\",\"conditions\":\"c\"}}";

    private static string Ev(long pas, string genre, string? equipe, string position, string issue, string suite = "") =>
        "{\"type\":\"evenement\",\"pas\":" + pas + ",\"genre\":\"" + genre + "\",\"joueur\":null,\"equipe\":" + (equipe == null ? "null" : "\"" + equipe + "\"") +
        ",\"position\":" + position + ",\"issue\":\"" + issue + "\"" + suite + "}";

    private static string Passe(long pas, string equipe, string depart, string arrivee, string issue, string remise, long pasFin) =>
        Ev(pas, "passe", equipe, depart, issue, ",\"remise\":\"" + remise + "\",\"arrivee\":" + arrivee + ",\"pas_fin\":" + pasFin);

    private static string Trame(long pas) =>
        "{\"type\":\"trame\",\"pas\":" + pas + ",\"ballon\":{\"position\":[0.00,0.00],\"hauteur\":0.00},\"joueurs\":{\"A\":[" +
        "{\"numero\":1,\"position\":[-50.00,0.00]},{\"numero\":2,\"position\":[-20.00,-10.00]},{\"numero\":3,\"position\":[-5.00,5.00]},{\"numero\":4,\"position\":[-10.00,15.00]}]," +
        "\"B\":[{\"numero\":1,\"position\":[0.00,0.00]}]}}";

    /// <summary>Les événements sont écrits dans le désordre des pas, comme un moteur qui écrit une issue après coup.</summary>
    private static string Journal(bool complet = true)
    {
        var lignes = new List<string>
        {
            Entete(complet),
            Ev(0, "debut_de_periode", null, "null", "periode_1", ",\"sens\":{\"A\":1,\"B\":-1},\"engagement\":\"A\""),
            Ev(0, "remise_en_jeu", "A", "[0.00,0.00]", "jouee", ",\"sorte\":\"coup_d_envoi\""),
            Ev(0, "possession", "A", "[0.00,0.00]", "remise"),
            Ev(12, "possession", "A", "[20.00,0.00]", "ballon_libre"),
            Ev(7, "possession", "B", "[0.00,0.00]", "interception"),
            Ev(12, "phase", "A", "[20.00,0.00]", "attaque_placee"),
            Trame(9),
            Trame(13),
            // Passes : 5 tentées (la touche n'en est pas une), 4 jugées, 2 réussies.
            Passe(1, "A", "[0.00,0.00]", "[10.00,0.00]", "recue", "coup_d_envoi", 3),
            Passe(4, "A", "[-5.00,0.00]", "[30.00,0.00]", "interceptee", "non", 6),
            Passe(7, "B", "[-5.00,0.00]", "[-8.00,25.00]", "recue", "non", 9),
            Passe(10, "B", "[0.00,0.00]", "[3.00,0.00]", "interceptee", "non", 12),
            Passe(14, "A", "[0.00,0.00]", "[1.00,0.00]", "recue", "touche", 15),
            Passe(20, "B", "[0.00,0.00]", "[1.00,0.00]", "sans_suite", "non", 22),
            // Tirs : trois, deux jugés, un cadré ; deux de A, à 12,5 m puis 7 m du but.
            Ev(5, "tir", "A", "[40.00,0.00]", "cadre"),
            Ev(15, "tir", "A", "[45.50,0.00]", "sans_suite"),
            Ev(8, "tir", "B", "[-40.00,0.00]", "contre"),
            Ev(11, "centre", "B", "[0.00,0.00]", "recu"),
            Ev(11, "centre", "A", "[0.00,0.00]", "recu"),
            Ev(30, "ballon_mort", null, "[0.00,0.00]", "but"),
            "{\"type\":\"fin\",\"pas\":30,\"trames\":2,\"evenements\":19,\"empreinte\":\"aaaa.bbbb.cccc\"}",
        };
        return string.Join("\n", lignes) + "\n";
    }

    private static MesuresDUnMatch Mesurer(string texte) => JournalALaMain.Mesurer(texte);

    [Fact(DisplayName = "Mesures étape 1 : les passes (touches écartées), les tirs et les centres tombent juste")]
    public void PassesTirsCentres()
    {
        MesuresDUnMatch m = Mesurer(Journal());
        Assert.Equal(5, m.Valeur(Catalogue.PassesTentees));
        Assert.Equal(4, m.Valeur(Catalogue.PassesJugees));
        Assert.Equal(2, m.Valeur(Catalogue.PassesReussies));
        Assert.Equal(2, m.Valeur(Catalogue.PassesTenteesA));
        Assert.Equal(2, m.Valeur(Catalogue.PassesJugeesA));
        Assert.Equal(1, m.Valeur(Catalogue.PassesReussiesA));
        // Une seule passe longue (35 mètres, au moins 32) : la passe de 10 mètres n'en est pas une.
        Assert.Equal(1, m.Valeur(Catalogue.PassesLonguesJugeesA));
        Assert.Equal(3, m.Valeur(Catalogue.Tirs));
        Assert.Equal(2, m.Valeur(Catalogue.TirsJuges));
        Assert.Equal(1, m.Valeur(Catalogue.TirsCadres));
        Assert.Equal(2, m.Valeur(Catalogue.TirsA));
        // 12,50 m + 7,00 m : le but adverse de A est à 52,50 m du centre, dans le sens d'attaque de A.
        Assert.Equal(1950, m.Valeur(Catalogue.TirsDistanceCmA));
        Assert.Equal(1, m.Valeur(Catalogue.CentresB));
    }

    [Fact(DisplayName = "Mesures étape 1 : les passes de B en jeu courant (camp de A, sans gain, couloirs) se lisent dans le repère de chaque équipe")]
    public void PassesDeBDansLeRepere()
    {
        MesuresDUnMatch m = Mesurer(Journal());
        Assert.Equal(3, m.Valeur(Catalogue.PassesRemiseNonTenteesB));
        Assert.Equal(2, m.Valeur(Catalogue.PassesRemiseNonJugeesB));
        // Seule la passe partie de x = -5 est dans le camp de A (A attaque vers les x positifs).
        Assert.Equal(1, m.Valeur(Catalogue.PassesRemiseNonTenteesBDansLeCampDeA));
        // B attaque vers les x négatifs : la passe de 0 à +3 recule, celle de -5 à -8 avance.
        Assert.Equal(1, m.Valeur(Catalogue.PassesRemiseNonSansGainB));
        Assert.Equal(1, m.Valeur(Catalogue.PassesRemiseNonReussiesB));
        Assert.Equal(1, m.Valeur(Catalogue.PassesRemiseNonReussiesCouloirsB));
    }

    [Fact(DisplayName = "Mesures étape 1 : la possession, les séquences et les récupérations suivent les pas, pas l'ordre d'écriture")]
    public void PossessionSequencesRecuperations()
    {
        MesuresDUnMatch m = Mesurer(Journal());
        Assert.Equal(30, m.Valeur(Catalogue.BallonEnJeuPas));
        // A a le ballon de 0 à 7, puis de 12 à 30 : 7 + 18.
        Assert.Equal(25, m.Valeur(Catalogue.PossessionPasA));
        // Une remise en jeu de A, plus un ballon libre repris par A.
        Assert.Equal(2, m.Valeur(Catalogue.SequencesA));
        Assert.Equal(1, m.Valeur(Catalogue.RecuperationsA));
        // u = 52,50 m + 20,00 m.
        Assert.Equal(7250, m.Valeur(Catalogue.RecuperationsHauteurCmA));
    }

    [Fact(DisplayName = "Mesures étape 1 : les trames donnent le bloc de A sans ballon, sa largeur en attaque placée, et les passes entre les lignes")]
    public void TramesEtLignes()
    {
        MesuresDUnMatch m = Mesurer(Journal());
        // Trame du pas 9 : B a le ballon (depuis le pas 7). Joueurs de champ de A : x de -20 à -5, y de -10 à 15.
        Assert.Equal(1, m.Valeur(Catalogue.TramesPossessionB));
        Assert.Equal(3250, m.Valeur(Catalogue.BlocDernierDefenseurCmA));
        Assert.Equal(1500, m.Valeur(Catalogue.BlocLongueurCmA));
        Assert.Equal(2500, m.Valeur(Catalogue.BlocLargeurCmA));
        // Trame du pas 13 : A a le ballon et le dernier événement phase est son attaque placée.
        Assert.Equal(1, m.Valeur(Catalogue.TramesAttaquePlaceeA));
        Assert.Equal(2500, m.Valeur(Catalogue.BlocLargeurEnAttaqueCmA));
        // La passe de B reçue au pas 9 en u = 44,50 m ; ligne défensive de A à 32,50 m, ligne du milieu à 47,50 m.
        Assert.Equal(1, m.Valeur(Catalogue.PassesEntreLesLignesB));
        Assert.True(m.EnteteComplet);
    }

    [Fact(DisplayName = "Mesures étape 1 : un journal dont l'en-tête ne nomme ni gardien ni lignes le dit, au lieu de mesurer à moitié")]
    public void EnteteIncomplet()
    {
        MesuresDUnMatch m = Mesurer(Journal(complet: false));
        Assert.False(m.EnteteComplet);
        // Ce qui ne dépend pas de l'en-tête reste mesuré.
        Assert.Equal(5, m.Valeur(Catalogue.PassesTentees));
    }

    [Fact(DisplayName = "Mesures étape 1 : les vingt grandeurs de seuils.md existent dans le catalogue, avec les noms du fichier")]
    public void LesVingtGrandeurs()
    {
        string[] noms =
        {
            "passes_par_match", "taux_passes_reussies", "tirs_par_match", "tirs_pour_100_passes", "part_tirs_cadres", "ecart_typique_possession_A",
            "hauteur_recuperations_A", "passes_entre_les_lignes_B", "part_passes_sans_gain_B", "part_passes_recues_couloirs_B", "centres_par_match_B",
            "part_passes_longues_A", "taux_passes_reussies_A", "passes_par_sequence_A", "distance_tirs_A", "part_passes_camp_adverse_B",
            "hauteur_dernier_defenseur_A", "longueur_bloc_A", "largeur_bloc_A", "largeur_avec_ballon_A",
        };
        foreach (string nom in noms) Assert.NotNull(Catalogue.Trouver(nom));
    }
}
