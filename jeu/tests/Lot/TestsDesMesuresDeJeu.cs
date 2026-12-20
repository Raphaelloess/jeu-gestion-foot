using Jeu.Lot;
using Jeu.Match.Contrat;
using Xunit;

namespace Jeu.Tests.Lot;

/// <summary>
/// Chantier 0 de l'audit du 2026-12-20 : les mesures par possession, par première touche, par tir et par passe, et les petits
/// calculs statistiques. Un journal écrit à la main dont chaque chiffre se vérifie de tête ; aucun moteur. Ces tests ne fixent
/// aucun seuil de football : ils vérifient que l'outil compte ce qu'il annonce.
/// </summary>
public class TestsDesMesuresDeJeu
{
    private const string Entete =
        "{\"type\":\"entete\",\"format\":\"journal-de-match\",\"version_format\":1,\"moteur\":{\"nom\":\"ecrit_a_la_main\",\"version\":1},\"graine\":9," +
        "\"pas_par_seconde\":10,\"terrain\":{\"longueur\":105,\"largeur\":68}," +
        "\"equipes\":{\"A\":{\"nom\":\"a\",\"joueurs\":[{\"numero\":7},{\"numero\":11}]},\"B\":{\"nom\":\"b\",\"joueurs\":[{\"numero\":5}]}}," +
        "\"fournit\":\"continues\",\"reglages_tactiques_non_lus\":[],\"empreintes\":{\"reglages\":\"r\",\"equipes\":\"e\",\"tactiques\":\"t\",\"conditions\":\"c\"}}";

    private static string Trame(long pas, double x) =>
        "{\"type\":\"trame\",\"pas\":" + pas + ",\"ballon\":{\"position\":[" + F(x) + ",0.00],\"hauteur\":0.00},\"joueurs\":{\"A\":[{\"numero\":7,\"position\":[0.00,0.00]}],\"B\":[{\"numero\":5,\"position\":[1.00,1.00]}]}}";

    private static string F(double x) => x.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture);

    private static string Ev(long pas, string genre, string? equipe, int? joueur, double x, double y, string issue, string suite = "") =>
        "{\"type\":\"evenement\",\"pas\":" + pas + ",\"genre\":\"" + genre + "\",\"joueur\":" + (joueur?.ToString() ?? "null") + ",\"equipe\":" + (equipe == null ? "null" : "\"" + equipe + "\"") +
        ",\"position\":[" + F(x) + "," + F(y) + "],\"issue\":\"" + issue + "\"" + suite + "}";

    private static string Passe(long pas, string equipe, int joueur, double x, double y, double versX, double versY, string issue = "recue") =>
        Ev(pas, "passe", equipe, joueur, x, y, issue, ",\"vise\":11,\"point_vise\":[" + F(versX) + "," + F(versY) + "],\"trajectoire\":\"sol\",\"remise\":\"non\",\"arrivee\":[" + F(versX) + "," + F(versY) + "],\"pas_fin\":" + (pas + 2));

    private static string Debut(long pas, int sensA) =>
        "{\"type\":\"evenement\",\"pas\":" + pas + ",\"genre\":\"debut_de_periode\",\"joueur\":null,\"equipe\":null,\"position\":null,\"issue\":\"periode_1\",\"sens\":{\"A\":" + sensA + ",\"B\":" + -sensA + "},\"engagement\":\"A\"}";

    /// <summary>
    /// Première période (A attaque vers +x) : A a le ballon du pas 0 au pas 14 (trois passes : avant 10 m, latérale de 30 m, arrière 6 m ; un tir cadré
    /// de (40 ; 0) au pas 12, but au pas 14, ballon mort au pas 14) ; B l'a du pas 20 au pas 30 (une passe vers l'avant, car B attaque vers -x ; coupée) ;
    /// A le reprend au pas 30 et le garde jusqu'à la fin de période, au pas 40. Seconde période (pas 100) : A attaque vers -x.
    /// </summary>
    private static string Journal()
    {
        var lignes = new List<string>
        {
            Entete,
            Trame(0, 0), Trame(10, 45), Trame(14, 50), Trame(20, 0), Trame(25, -5), Trame(30, -20), Trame(40, -20), Trame(101, 0),
            Debut(0, 1),
            Ev(0, "possession", "A", null, 0, 0, "remise", ",\"perdue_par\":null"),
            Passe(1, "A", 7, 0, 0, 10, 0),
            Passe(5, "A", 7, 10, 0, 10, 30),
            Passe(8, "A", 11, 10, 30, 4, 30),
            Ev(12, "tir", "A", 11, 40, 0, "cadre", ",\"vise_but\":[0.0,1.0],\"franchit\":[0.0,1.0],\"contre_par\":null,\"pas_fin\":14,\"repli\":\"non\""),
            Ev(14, "but", "A", 11, 52.5, 0, "valide", ",\"pour\":\"A\""),
            Ev(14, "ballon_mort", "A", 11, 52.5, 0, "but", ",\"equipe_remise\":\"B\""),
            Ev(20, "possession", "B", null, 0, 0, "remise", ",\"perdue_par\":11"),
            Passe(22, "B", 5, 0, 0, -10, 0, "interceptee"),
            Ev(30, "possession", "A", 7, -20, 0, "interception", ",\"perdue_par\":5"),
            Ev(35, "faute", "A", 7, -20, 0, "coup_franc", ",\"victime\":5"),
            Ev(36, "duel", "B", 5, -20, 0, "tete_gagnee", ",\"sorte\":\"aerien\",\"perdant\":7,\"porteur\":null,\"defenseur\":null,\"declencheur\":\"tete\""),
            Ev(37, "tete", "B", 5, -20, 0, "remise", ",\"hauteur\":2.1,\"duel\":\"non\""),
            Ev(40, "fin_de_periode", null, null, 0, 0, "periode_1"),
            Debut(100, -1),
            Passe(101, "A", 7, 0, 0, -10, 0),
        };
        int trames = lignes.Count(l => l.Contains("\"type\":\"trame\""));
        int evenements = lignes.Count(l => l.Contains("\"type\":\"evenement\""));
        lignes.Add("{\"type\":\"fin\",\"pas\":101,\"trames\":" + trames + ",\"evenements\":" + evenements + ",\"empreinte\":\"aaaa.bbbb.cccc\"}");
        return string.Join("\n", lignes) + "\n";
    }

    private static DecisionLue Dec(long pas, char equipe, int numero, double pression, double? adv, long possession, string cas = "jeu", string? choix = "passe_sol", double? pTir = null) =>
        new(pas, equipe, numero, pression, adv, possession, cas, choix, pTir);

    private static IReadOnlyList<DecisionLue> Decisions() => new[]
    {
        Dec(3, 'A', 7, 0.0, 5.0, 2),
        Dec(8, 'A', 7, 0.4, 1.0, 7),
        Dec(10, 'A', 11, 0.2, 1.5, 2),
        Dec(12, 'A', 11, 0.4, 1.0, 4, choix: "tir", pTir: 0.3),
        Dec(21, 'B', 5, 0.0, null, 2),
        Dec(25, 'B', 5, 0.0, null, 12),
        Dec(0, 'A', 7, 0.0, 9.0, 0, cas: "remise"),
    };

    private static MesuresDeJeuDUnMatch Mesurer(IReadOnlyDictionary<string, long>? supplementaires = null) =>
        MesuresDeJeu.Calculer(LectureDuJournal.Lire(new StringReader(Journal())), Decisions(), supplementaires);

    [Fact(DisplayName = "Mesures de jeu : trois possessions, avec leur durée, leurs passes, leur zone atteinte et leur issue")]
    public void LesPossessions()
    {
        MesuresDeJeuDUnMatch m = Mesurer();
        Assert.Equal(3, m.Possessions.Count);
        PossessionMesuree a1 = m.Possessions[0], b = m.Possessions[1], a2 = m.Possessions[2];

        // A : du pas 0 au ballon mort du pas 14 ; 3 passes ; un tir ; un but ; le ballon est allé à x = 50 : dernier quart.
        Assert.Equal(('A', 14L, 3, 4, "but", 1), (a1.Equipe, a1.DureePas, a1.Passes, a1.ZoneAtteinte, a1.Issue, a1.Tirs));
        // Pression moyenne des décisions de A prises dans la possession : (0,0 + 0,4 + 0,2 + 0,4) / 4.
        Assert.Equal(0.25, a1.PressionMoyenne!.Value, 9);

        // B : du pas 20 au pas 30 ; une passe, coupée ; B attaque vers -x : le ballon est allé jusqu'à x = -5, soit 5 m devant le centre = 3e quart.
        Assert.Equal(('B', 10L, 1, 3, "passe_coupee"), (b.Equipe, b.DureePas, b.Passes, b.ZoneAtteinte, b.Issue));
        Assert.Equal(0.0, b.PressionMoyenne!.Value, 9);

        // A reprend au pas 30 et la période finit au pas 40 ; A n'est allé qu'à x = -20 : 2e quart.
        Assert.Equal(('A', 10L, 0, 2, "fin_de_periode"), (a2.Equipe, a2.DureePas, a2.Passes, a2.ZoneAtteinte, a2.Issue));
        Assert.Null(a2.PressionMoyenne);

        Assert.Equal(14, m.Compte("pas_de_possession.A") - 10);
        Assert.Equal(10, m.Compte("pas_de_possession.B"));
    }

    [Fact(DisplayName = "Mesures de jeu : passes avant, latérales et arrière, changements d'aile, passes longues, et sens d'attaque de chaque période")]
    public void LesPasses()
    {
        MesuresDeJeuDUnMatch m = Mesurer();
        Assert.Equal(5, m.Passes.Count);
        // Avant : A (10 m), B vers -x (10 m, B attaque vers -x), A en seconde période vers -x (10 m). Latérale : 30 m de côté. Arrière : 6 m.
        Assert.Equal(3, m.Compte("passes_avant"));
        Assert.Equal(1, m.Compte("passes_laterales"));
        Assert.Equal(1, m.Compte("passes_arriere"));
        Assert.Equal(1, m.Compte("changements_d_aile"));
        Assert.Equal(1, m.Compte("passes_longues"));
        Assert.Equal(4, m.Compte("passes.A"));
        Assert.Equal(1, m.Compte("passes.B"));
        Assert.Equal(-6.0, m.Passes.Min(p => p.GainM), 9);
        Assert.Equal(30.0, m.Passes.Max(p => p.LongueurM), 9);
        Assert.Equal(1, m.Compte("passe_issue.interceptee"));
    }

    [Fact(DisplayName = "Mesures de jeu : un tir a sa distance, son angle d'ouverture, son but, et l'estimation p du porteur retrouvée par équipe, numéro et pas")]
    public void LesTirs()
    {
        MesuresDeJeuDUnMatch m = Mesurer();
        TirMesure t = Assert.Single(m.Tirs);
        Assert.Equal('A', t.Equipe);
        Assert.Equal(12.5, t.DistanceM, 9);
        Assert.Equal(2 * Math.Atan(3.66 / 12.5) * 180 / Math.PI, t.AngleDegres, 9);
        Assert.True(t.Cadre);
        Assert.True(t.But);
        Assert.Equal(0.3, t.P!.Value, 9);
        Assert.Equal(1, m.Compte("buts.A"));
        Assert.Equal(0, m.Compte("but_sans_tir"));
        Assert.Equal(0, m.Compte("tirs_sans_estimation"));
    }

    [Fact(DisplayName = "Mesures de jeu : un but sans tir qui le précède est compté à part, et un tir sans décision notée n'a pas d'estimation p")]
    public void ButSansTirEtTirSansEstimation()
    {
        MesuresDeJeuDUnMatch sansDecision = MesuresDeJeu.Calculer(LectureDuJournal.Lire(new StringReader(Journal())), Array.Empty<DecisionLue>());
        Assert.Null(Assert.Single(sansDecision.Tirs).P);
        Assert.Equal(1, sansDecision.Compte("tirs_sans_estimation"));

        string sansTir = string.Join("\n", Journal().Split('\n').Where(l => !l.Contains("\"genre\":\"tir\""))).Replace("\"evenements\":21", "\"evenements\":20");
        MesuresDeJeuDUnMatch m = MesuresDeJeu.Calculer(LectureDuJournal.Lire(new StringReader(sansTir)), Decisions());
        Assert.Equal(1, m.Compte("but_sans_tir"));
        Assert.Empty(m.Tirs);
    }

    [Fact(DisplayName = "Mesures de jeu : première touche (décisions à 7 pas ou moins, tirs dans les 0,7 s) et pression à la première décision de chaque obtention")]
    public void PremiereTouche()
    {
        MesuresDeJeuDUnMatch m = Mesurer();
        // Six décisions « jeu » (la septième est une remise) ; cinq sont à 7 pas ou moins, une à 12.
        Assert.Equal(6, m.Decisions);
        Assert.Equal(5, m.DecisionsAPasLe7);
        Assert.Equal(1, m.TirsDecides);
        Assert.Equal(1, m.TirsDansLes7Pas);
        // Premières décisions : (7, possession 2), (11, possession 2 : autre joueur), (B 5, possession 2). Celles de possession 7, 4 et 12 n'en sont pas.
        Assert.Equal(3, m.Receptions.Count);
        Assert.Equal(new double?[] { 5.0, 1.5, null }, m.Receptions.Select(r => r.AdversaireProcheM).ToArray());
        Assert.Equal(new[] { 0.0, 0.2, 0.0 }, m.Receptions.Select(r => r.Pression).ToArray());
    }

    [Fact(DisplayName = "Mesures de jeu : fautes, duels aériens, têtes sans duel, et compteurs supplémentaires du moteur ajoutés tels quels")]
    public void ContactsEtSupplementaires()
    {
        MesuresDeJeuDUnMatch m = Mesurer(new Dictionary<string, long> { ["designation.allers_retours"] = 7 });
        Assert.Equal(1, m.Compte("fautes"));
        Assert.Equal(1, m.Compte("faute.coup_franc"));
        Assert.Equal(1, m.Compte("duels_aeriens"));
        Assert.Equal(1, m.Compte("duels_aeriens_gagnes.B"));
        Assert.Equal(1, m.Compte("tetes"));
        Assert.Equal(1, m.Compte("tetes_sans_duel"));
        Assert.Equal(7, m.Compte("designation.allers_retours"));
        Assert.Equal(0, m.Compte("anomalies_techniques"));
    }

    [Fact(DisplayName = "Mesures de jeu : un journal sans en-tête est refusé avec un message, pas une exception brute")]
    public void SansEntete()
    {
        var e = Assert.Throws<JournalIllisible>(() => MesuresDeJeu.Calculer(Array.Empty<LigneDuJournal>(), Array.Empty<DecisionLue>()));
        Assert.Contains("pas d'en-tête", e.Message);
    }

    // --- Les petits calculs statistiques. Les valeurs de Wilson sont celles de specs/equilibrage/wilson.py (fonction « wilson »), recopiées.

    [Theory(DisplayName = "Statistiques : l'intervalle de Wilson est celui de specs/equilibrage/wilson.py")]
    [InlineData(630, 997, 0.6015050685632545, 0.6612737767605211)]
    [InlineData(10, 10, 0.7224598312333834, 1.0)]
    [InlineData(1, 2, 0.09452865480086614, 0.9054713451991339)]
    [InlineData(77, 100, 0.6784543514317231, 0.841568452531236)]
    [InlineData(5, 1000, 0.0021375039957652504, 0.011651125604761368)]
    public void Wilson(long succes, long essais, double bas, double haut)
    {
        var (b, h) = Statistiques.Wilson(succes, essais)!.Value;
        Assert.Equal(bas, b, 12);
        Assert.Equal(haut, h, 12);
    }

    [Fact(DisplayName = "Statistiques : zéro succès donne un bas à zéro (à l'erreur d'arrondi près), et zéro essai ne donne rien")]
    public void WilsonAuxBords()
    {
        Assert.Equal(0.0, Statistiques.Wilson(0, 10)!.Value.Bas, 12);
        Assert.Equal(0.2775401687666166, Statistiques.Wilson(0, 10)!.Value.Haut, 12);
        Assert.Null(Statistiques.Wilson(0, 0));
    }

    [Fact(DisplayName = "Statistiques : moyenne, écart-type de l'échantillon, médiane et centile, et rien quand il n'y a pas assez de valeurs")]
    public void MoyenneEcartTypeMedianeCentile()
    {
        double[] v = { 2, 4, 4, 4, 5, 5, 7, 9 };
        Assert.Equal(5.0, Statistiques.Moyenne(v)!.Value, 12);
        // Somme des carrés des écarts = 32 ; divisée par n − 1 = 7.
        Assert.Equal(Math.Sqrt(32.0 / 7.0), Statistiques.EcartType(v)!.Value, 12);
        Assert.Equal(4.5, Statistiques.Mediane(v)!.Value, 12);
        Assert.Equal(4.0, Statistiques.Mediane(new double[] { 9, 1, 4 })!.Value, 12);
        // Rang 0,875 sur 8 valeurs : position 6,125, entre la 7e valeur (7) et la 8e (9).
        Assert.Equal(7.25, Statistiques.Centile(v, 0.875)!.Value, 12);
        Assert.Null(Statistiques.EcartType(new double[] { 3 }));
        Assert.Null(Statistiques.Moyenne(Array.Empty<double>()));
        Assert.Null(Statistiques.Mediane(Array.Empty<double>()));
    }

    // --- Le rapport.

    [Fact(DisplayName = "Rapport du lot différencié : une fréquence s'écrit en pourcentage avec son intervalle de Wilson et ses effectifs, une fréquence sans cas le dit")]
    public void TauxEcrit()
    {
        Assert.Equal("63,2 % [60,2 ; 66,1] (630 sur 997)", RenduDuLotDifferencie.Taux(630, 997));
        Assert.Equal("sans objet (0 cas)", RenduDuLotDifferencie.Taux(0, 0));
        Assert.Equal("0,0 % [0,0 ; 27,8] (0 sur 10)", RenduDuLotDifferencie.Taux(0, 10));
    }

    [Fact(DisplayName = "Rapport du lot différencié : sur le journal écrit à la main, les neuf sections donnent les chiffres vérifiés plus haut")]
    public void RapportSurLeJournalAMain()
    {
        var match = new MatchDifferencie(Mesurer(), "aaaa.bbbb.cccc");
        string texte = string.Join("\n", RenduDuLotDifferencie.Rapport(new[] { match }, "a", "b", gardienProvisoire: true));
        Assert.Contains("Équipe A : a.  Équipe B : b.  1 match.", texte);
        Assert.Contains("Matchs gagnés par A : 100,0 % [20,7 ; 100,0] (1 sur 1)", texte);
        Assert.Contains("  Équipe A : 2 possessions", texte);
        Assert.Contains("  Équipe B : 1 possessions", texte);
        Assert.Contains("issue « but » : 50,0 % [9,5 ; 90,5] (1 sur 2)", texte);
        Assert.Contains("zone la plus avancée atteinte : quart 4 (le dernier, devant le but adverse) : 50,0 %", texte);
        Assert.Contains("Décisions prises à 7 pas (0,7 s) ou moins après l'obtention : 83,3 % [43,6 ; 97,0] (5 sur 6)", texte);
        Assert.Contains("Tirs décidés dans les 0,7 premières secondes : 100,0 % [20,7 ; 100,0] (1 sur 1)", texte);
        // La bande 12 à 18 m contient le tir (12,5 m) : 1 tir, 1 but, p moyen 30 %, écart +70 points.
        Assert.Contains("12 à 18 m            |     1 | 100,0 % [20,7 ; 100,0] (1 sur 1)", texte);
        Assert.Contains("| 30,0 %     | +70,0", texte);
        Assert.Contains("Pression nulle : 66,7 % [20,8 ; 93,9] (2 sur 3)", texte);
        Assert.Contains("Adversaire à moins de 2 m : 50,0 % [9,5 ; 90,5] (1 sur 2)", texte);
        Assert.Contains("Vers l'avant (plus de 3 m) : 60,0 % [23,1 ; 88,2] (3 sur 5)", texte);
        Assert.Contains("Gardien : provisoire", texte);
        // Un seul match : pas d'écart-type, et le rapport le dit au lieu d'inventer un zéro.
        Assert.Contains("écart-type sans objet", texte);
        string sans = string.Join("\n", RenduDuLotDifferencie.Rapport(new[] { match }, "a", "b", gardienProvisoire: false));
        Assert.DoesNotContain("Gardien : provisoire", sans);
    }
}
