using Jeu.Lot;
using Jeu.Mesures;
using Xunit;

namespace Jeu.Tests.Mesures;

/// <summary>
/// Tâche 2.2, étape 3, commit 1 : les compteurs du lot (spécification, sous R57 « Au plus k adversaires », compteurs 1 à 3,
/// et sous R58 « Contact d'un joueur surpris », compteur « passes touchées au départ »), sur un journal écrit à la main.
/// Les valeurs attendues se lisent dans le journal : qui a le motif interception à quel pas, et les champs des passes.
/// </summary>
public class TestsDesJoueursAuBallon
{
    // Trois adversaires B1, B2, B3 et deux joueurs de A. Les motifs « interception » de B, par pas : 2 → B1 ; 3 → B1, B2 ;
    // 4 → B2, B3 ; 6 → B1, B2, B3 (après la passe : ne compte pas, sinon le plus grand nombre au même pas serait 3). A4 est à 0,6 m derrière B1 (passeur de la deuxième passe).
    private static string Joueur(int numero, double x, double y, string? motif) =>
        "{\"numero\":" + numero + ",\"position\":[" + x.ToString("F2", System.Globalization.CultureInfo.InvariantCulture) + "," +
        y.ToString("F2", System.Globalization.CultureInfo.InvariantCulture) + "],\"motif\":" + (motif == null ? "null" : "\"" + motif + "\"") + ",\"geste\":null}";

    private static string Trame(long pas)
    {
        string? M(int numero) => (pas, numero) switch
        {
            (2, 1) or (3, 1) or (3, 2) or (4, 2) or (4, 3) or (6, 1) or (6, 2) or (6, 3) => "interception",
            _ => "placement",
        };
        return "{\"type\":\"trame\",\"pas\":" + pas + ",\"ballon\":{\"position\":[0.00,0.00],\"hauteur\":0.00},\"joueurs\":{\"A\":[" +
               Joueur(4, -0.6, 0.0, "placement") + "," + Joueur(7, 5.0, 5.0, "placement") + "],\"B\":[" +
               Joueur(1, 0.0, 0.0, M(1)) + "," + Joueur(2, 3.0, 3.0, M(2)) + "," + Joueur(3, 4.0, -4.0, M(3)) + "]}}";
    }

    private static string Passe(long pas, long pasFin, string equipe, int joueur, string position, string trajectoire, string issue, int vise, string pointVise, string touchePar) =>
        "{\"type\":\"evenement\",\"pas\":" + pas + ",\"genre\":\"passe\",\"joueur\":" + joueur + ",\"equipe\":\"" + equipe + "\",\"position\":" + position +
        ",\"issue\":\"" + issue + "\",\"vise\":" + vise + ",\"point_vise\":" + pointVise + ",\"trajectoire\":\"" + trajectoire + "\",\"remise\":\"non\",\"arrivee\":[1.00,0.00],\"touche_par\":" + touchePar + ",\"pas_fin\":" + pasFin + "}";

    private static string Tir(long pas, string equipe) =>
        "{\"type\":\"evenement\",\"pas\":" + pas + ",\"genre\":\"tir\",\"joueur\":7,\"equipe\":\"" + equipe + "\",\"position\":[30.00,0.00],\"issue\":\"cadre\",\"pas_fin\":" + (pas + 3) + "}";

    private static string But(long pas) =>
        "{\"type\":\"evenement\",\"pas\":" + pas + ",\"genre\":\"but\",\"joueur\":7,\"equipe\":\"A\",\"position\":[52.50,0.00],\"issue\":\"valide\",\"pour\":\"A\"}";

    private static MesuresDUnMatch Mesurer(string pointViseDeB = "[10.00,0.00]")
    {
        var lignes = new List<string> { JournalALaMain.Entete() };
        var evenements = new List<string>();
        for (long pas = 0; pas <= 30; pas++)
        {
            lignes.Add(Trame(pas));
            // Chaque passe est écrite à son pas_fin, comme le moteur le fait (issue différée).
            if (pas == 5) evenements.Add(Passe(1, 5, "A", 7, "[5.00,5.00]", "sol", "recue", 4, "[10.00,0.00]", "{\"equipe\":\"A\",\"numero\":4}"));
            if (pas == 12) evenements.Add(Passe(10, 12, "B", 1, "[0.00,0.00]", "sol", "interceptee", 2, pointViseDeB, "{\"equipe\":\"A\",\"numero\":4}"));
            if (pas == 22) evenements.Add(Passe(20, 22, "A", 7, "[5.00,5.00]", "lobee", "recue", 9, "[30.00,5.00]", "{\"equipe\":\"A\",\"numero\":4}"));
            if (pas == 10) evenements.Add(Tir(10, "B"));
            lignes.AddRange(evenements);
            evenements.Clear();
        }
        // Après la trame 30 : un tir de A dans les 10 s de sa passe reçue (pas_fin 5 : ]5 ; 105]), un autre trop tard, un but.
        lignes.Add(Tir(50, "A"));
        lignes.Add(Tir(200, "A"));
        lignes.Add(But(53));
        lignes.Add("{\"type\":\"fin\",\"pas\":200,\"trames\":31,\"evenements\":7,\"empreinte\":\"aaaa.bbbb.cccc\"}");
        return JournalALaMain.Mesurer(string.Join("\n", lignes) + "\n");
    }

    [Fact(DisplayName = "Compteurs 2.2 (sous R57), 1 : par passe au sol, les adversaires distincts au motif interception entre pas et pas_fin (B1, B2, B3 : 3) et leur plus grand nombre au même pas (2) ; une passe sans adversaire envoyé compte dans la case 0 ; un motif après pas_fin ne compte pas")]
    public void Compteur1_JoueursEnvoyes()
    {
        MesuresDUnMatch m = Mesurer();
        Assert.Equal((2L, 1L), (m.Valeur(Catalogue.BallonPassesSol), m.Valeur(Catalogue.BallonPassesLobees)));
        Assert.Equal(new long[] { 1, 0, 0, 1, 0 }, Catalogue.BallonEnvoyes.Select(m.Valeur));
        Assert.Equal((3L, 3L), (m.Valeur(Catalogue.BallonEnvoyesSomme), m.Valeur(Catalogue.BallonEnvoyesMax)));
        Assert.Equal(new long[] { 1, 0, 1, 0, 0 }, Catalogue.BallonSimultanes.Select(m.Valeur));
        Assert.Equal(2L, m.Valeur(Catalogue.BallonSimultanesMax));
        Assert.Equal(new[] { 0, 1, 2, 3, 3, 4, 4, 4 }, new[] { 0, 1, 2, 3, 4, 5, 6, 10 }.Select(JoueursAuBallon.Case));
    }

    [Fact(DisplayName = "Compteurs 2.2 (sous R57), 2 : un tir de l'équipe du passeur dans ]pas_fin ; pas_fin + 100] est rattaché à sa dernière passe au sol reçue (case 3-4) ; un tir plus tard, ou d'une équipe sans passe reçue, ne compte pas ; les buts sont comptés")]
    public void Compteur2_TirsApresUneCoupeRatee()
    {
        MesuresDUnMatch m = Mesurer();
        Assert.Equal(new long[] { 0, 0, 0, 1, 0 }, Catalogue.BallonRecuesSol.Select(m.Valeur));
        Assert.Equal(new long[] { 0, 0, 0, 1, 0 }, Catalogue.BallonTirs10s.Select(m.Valeur));
        Assert.Equal((3L, 1L), (m.Valeur(Catalogue.Tirs), m.Valeur(Catalogue.Buts)));
    }

    [Fact(DisplayName = "Compteurs 2.2 (sous R58) : passes touchées au départ (pas_fin − pas ≤ 3), par équipe du toucheur ; l'adversaire est rangé par sa distance au passeur (0,6 m) et son angle à l'axe de la passe (derrière : 135-180°), lus à la trame du pas d'avant la frappe")]
    public void Compteur3_PassesToucheesAuDepart()
    {
        MesuresDUnMatch m = Mesurer();
        // La passe au sol de A (pas 1 → 5) : premier contact au 5e pas, pas « au départ ».
        Assert.Equal((1L, 0L, 0L), (m.Valeur(Catalogue.BallonDepart(true, "adversaire")), m.Valeur(Catalogue.BallonDepart(true, "partenaire")), m.Valeur(Catalogue.BallonDepart(true, "vise"))));
        Assert.Equal((0L, 1L, 0L), (m.Valeur(Catalogue.BallonDepart(false, "adversaire")), m.Valeur(Catalogue.BallonDepart(false, "partenaire")), m.Valeur(Catalogue.BallonDepart(false, "vise"))));
        Assert.Equal(new long[] { 0, 1, 0, 0 }, Catalogue.BallonDepartAdversaireDistance.Select(m.Valeur));
        Assert.Equal(new long[] { 0, 0, 0, 1 }, Catalogue.BallonDepartAdversaireAngle.Select(m.Valeur));
        Assert.Equal(new long[] { 0, 0, 0, 1 }, Catalogue.BallonDepartAdversaireColleAngle.Select(m.Valeur));
        Assert.Equal(0L, m.Valeur(Catalogue.BallonDepartAdversairePositionInconnue));
    }

    [Theory(DisplayName = "Compteurs 2.2 (sous R58) : l'angle θ du toucheur, A4 à 0,6 m derrière le passeur B1 (direction −x), selon le point visé de la passe : (10 ; 0), derrière, 135-180° ; (−10 ; 5), devant, 0-45° ; (−5 ; 10), 45-90° ; (5 ; 10), 90-135°")]
    [InlineData("[10.00,0.00]", 3)]
    [InlineData("[-10.00,5.00]", 0)]
    [InlineData("[-5.00,10.00]", 1)]
    [InlineData("[5.00,10.00]", 2)]
    public void Compteur3_AngleDuToucheur(string pointVise, int case_)
    {
        MesuresDUnMatch m = Mesurer(pointVise);
        long[] attendu = new long[4];
        attendu[case_] = 1;
        Assert.Equal(attendu, Catalogue.BallonDepartAdversaireAngle.Select(m.Valeur));
        Assert.Equal(attendu, Catalogue.BallonDepartAdversaireColleAngle.Select(m.Valeur));
    }

    [Fact(DisplayName = "Compteurs 2.2 : le lot les affiche à la suite des compteurs de la course au ballon, avec les repères réels rappelés sans verdict")]
    public void Compteurs_Rendu()
    {
        var lot = new ResultatDuLot(1, 1, new[] { new MesuresDUnScenario("base", new[] { Mesurer() }) });
        IReadOnlyList<string> l = RenduDuLot.JoueursAuBallon(lot);
        Assert.Equal("Compteurs des joueurs au ballon et des passes coupées (sous R57 et R58), sur 1 matchs (des constats, pas des cibles) :", l[0]);
        Assert.Equal("  tirs par match : 3,00 ; buts par match : 1,00", l[1]);
        Assert.Equal("  1. Adversaires envoyés au ballon (motif interception) par passe au sol (2 passes) : moyenne 1,50, maximum 3", l[2]);
        Assert.Contains("maximum 2 : 0 : 1 (50,0 %) ; 1 : 0 (0,0 %) ; 2 : 1 (50,0 %)", l[4]);
        Assert.Equal("     0 : 0 tirs / 0 passe ; 1 : 0 tirs / 0 passe ; 2 : 0 tirs / 0 passe ; 3-4 : 100,0 (1 tirs / 1 passes) ; 5 et plus : 0 tirs / 0 passe", l[6]);
        Assert.Contains("toutes : par un adversaire 1 sur 3 (33,3 % ; repère réel : environ 3 % touchées par un adversaire en 0,4 s)", string.Join("\n", l));
    }
}
