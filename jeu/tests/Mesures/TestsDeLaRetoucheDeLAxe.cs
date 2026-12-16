using System.Globalization;
using System.Text.RegularExpressions;
using Jeu.Commande;
using Jeu.Lot;
using Jeu.Match.Contrat;
using Jeu.Mesures;
using Xunit;

namespace Jeu.Tests.Mesures;

/// <summary>
/// Les mesures de la « Défense des tirs » ajoutées le 2026-12-14 (retouche de l'axe) : triangle une seconde avant, motifs des
/// défenseurs, réception puis tir, ballon sous la ligne, contreurs, tireur seul, attaquants sans preneur. D'abord sur un
/// journal écrit à la main dont chaque chiffre se refait de tête (voir le commentaire de chaque tir), puis sur le match 42.
/// Ce sont des signaux : aucun test ne fixe un seuil ni une cible.
/// </summary>
public class TestsDeLaRetoucheDeLAxe
{
    private static string F(double x) => x.ToString("F2", CultureInfo.InvariantCulture);
    private static string P(double x, double y) => "[" + F(x) + "," + F(y) + "]";

    private static string Entete() =>
        "{\"type\":\"entete\",\"format\":\"journal-de-match\",\"version_format\":1,\"moteur\":{\"nom\":\"ecrit_a_la_main\",\"version\":1},\"graine\":9," +
        "\"pas_par_seconde\":10,\"terrain\":{\"longueur\":105,\"largeur\":68}," +
        "\"equipes\":{\"A\":{\"nom\":\"a\",\"joueurs\":[{\"numero\":1},{\"numero\":2},{\"numero\":3},{\"numero\":4}],\"gardien\":1,\"ligne_defensive\":[2],\"meneur_ligne\":2,\"ligne_du_milieu\":[2]}," +
        "\"B\":{\"nom\":\"b\",\"joueurs\":[{\"numero\":1},{\"numero\":2},{\"numero\":3},{\"numero\":4},{\"numero\":5}],\"gardien\":1,\"ligne_defensive\":[2],\"meneur_ligne\":2,\"ligne_du_milieu\":[2]}}," +
        "\"fournit\":\"continues\",\"reglages_tactiques_non_lus\":[],\"empreintes\":{\"reglages\":\"r\",\"equipes\":\"e\",\"tactiques\":\"t\",\"conditions\":\"c\"}}";

    private static string J(int numero, double x, double y, string motif) =>
        "{\"numero\":" + numero + ",\"position\":" + P(x, y) + ",\"motif\":\"" + motif + "\",\"geste\":null}";

    /// <summary>
    /// A attaque vers +x (but en x = 52,50, centre en (52,5 ; 0)). Tireur A2 ; A3 et A4 attaquants ; B2 tient la ligne (meneur), B3 cadre, B4 marque, B5 couvre.
    /// Les positions changent à quelques pas précis pour que chaque mesure ait son chiffre :
    /// A2 : (35 ; 0) jusqu'au pas 29, (40 ; 0) du pas 30 au 49, (50 ; 0) dès le pas 50.
    /// B3 : (35 ; 10) jusqu'au pas 29, (38 ; 3) ensuite. B4 : (45 ; 10) jusqu'au pas 49, (51 ; 2) ensuite. B5 : (46 ; 8) jusqu'au pas 34, (46 ; 0,5) ensuite.
    /// Le ballon est en (40 ; 0) jusqu'au pas 49, en (50 ; 0) ensuite.
    /// </summary>
    private static string Trame(long pas)
    {
        string a2 = pas < 30 ? J(2, 35, 0, "placement") : pas < 50 ? J(2, 40, 0, "placement") : J(2, 50, 0, "placement");
        string b3 = pas < 30 ? J(3, 35, 10, "cadrage") : J(3, 38, 3, "cadrage");
        string b4 = pas < 50 ? J(4, 45, 10, "marquage") : J(4, 51, 2, "marquage");
        string b5 = pas < 35 ? J(5, 46, 8, "couverture") : J(5, 46, 0.5, "couverture");
        string ballon = pas < 50 ? P(40, 0) : P(50, 0);
        return "{\"type\":\"trame\",\"pas\":" + pas + ",\"ballon\":{\"position\":" + ballon + ",\"hauteur\":0.00},\"joueurs\":{\"A\":[" +
            J(1, -50, 0, "gardien") + "," + a2 + "," + J(3, 40, -15, "placement") + "," + J(4, 45, 4, "placement") + "],\"B\":[" +
            J(1, 52, 0, "gardien") + "," + J(2, 48, 0, "fermeture_axe") + "," + b3 + "," + b4 + "," + b5 + "]}}";
    }

    private static string Passe(long pas, long pasFin, double x, double y) =>
        "{\"type\":\"evenement\",\"pas\":" + pas + ",\"genre\":\"passe\",\"joueur\":3,\"equipe\":\"A\",\"position\":" + P(x, y) + ",\"issue\":\"recue\",\"vise\":2," +
        "\"point_vise\":" + P(x, y) + ",\"trajectoire\":\"sol\",\"remise\":\"non\",\"arrivee\":" + P(x, y) + ",\"touche_par\":{\"equipe\":\"A\",\"numero\":2},\"pas_fin\":" + pasFin + "}";

    private static string Tir(long pas, double x, double y, string issue, string suite) =>
        "{\"type\":\"evenement\",\"pas\":" + pas + ",\"genre\":\"tir\",\"joueur\":2,\"equipe\":\"A\",\"position\":" + P(x, y) + ",\"issue\":\"" + issue + "\"," + suite + "}";

    private static MesuresDUnMatch Mesurer(bool sansPositions = false)
    {
        var lignes = new List<string>
        {
            Entete(),
            "{\"type\":\"evenement\",\"pas\":0,\"genre\":\"debut_de_periode\",\"joueur\":null,\"equipe\":null,\"position\":null,\"issue\":\"periode_1\",\"sens\":{\"A\":1,\"B\":-1},\"engagement\":\"A\"}",
        };
        for (long pas = 0; pas <= 70; pas++)
        {
            if (!sansPositions) lignes.Add(Trame(pas));
            // Passe 1 : A3 vers A2, reçue au pas 30 en (40 ; 0). Une seconde avant (pas 20), A2 est en (35 ; 0) et le défenseur le plus proche est B3 en (35 ; 10) : 10 m.
            if (pas == 30) lignes.Add(Passe(20, 30, 35, 0));
            // Tir 1 : départ au pas 40 en (40 ; 0), 1 s après la réception. Écrit à son pas_fin (43), comme le fait le moteur.
            if (pas == 43) lignes.Add(Tir(40, 40, 0, "cadre", "\"vise_but\":" + P(1, 1) + ",\"franchit\":" + P(1, 1) + ",\"contre_par\":null,\"pas_fin\":43"));
            // Passe 2 : reçue au pas 62 en (50 ; 0). Une seconde avant (pas 52), A2 est en (50 ; 0) et B2 en (48 ; 0) : 2 m.
            if (pas == 62) lignes.Add(Passe(56, 62, 50, 0));
            // Tir 2 : départ au pas 65 en (50 ; 0), contré par B4 (51 ; 2) sur une trajectoire qui va de (50 ; 0) à (52,5 ; 2).
            if (pas == 68) lignes.Add(Tir(65, 50, 0, "contre", "\"vise_but\":" + P(2, 1) + ",\"franchit\":" + P(2, 1) + ",\"contre_par\":{\"equipe\":\"B\",\"numero\":4},\"pas_fin\":68"));
        }
        lignes.Add("{\"type\":\"fin\",\"pas\":70,\"trames\":71,\"evenements\":5,\"empreinte\":\"aaaa.bbbb.cccc\"}");
        return JournalALaMain.Mesurer(string.Join("\n", lignes) + "\n");
    }

    [Fact(DisplayName = "Retouche du 14, mesure 1 : le triangle une seconde avant le départ, depuis la place du tireur à ce moment-là, gardien exclu")]
    public void TriangleUneSecondeAvant()
    {
        MesuresDUnMatch m = Mesurer();
        // Tir 1, trame du pas 30 : seul B2 (48 ; 0) est dans le triangle (40 ; 0)-poteaux. Tir 2, trame du pas 55 : B4 (51 ; 2) est hors du triangle (50 ; 0)-poteaux, B2 est derrière.
        Assert.Equal(2L, m.Valeur(Catalogue.TirsTriangleAvantMesures));
        Assert.Equal(1L, m.Valeur(Catalogue.TirsTriangleAvantOuverts));
        Assert.Equal(1L, m.Valeur(Catalogue.TirsTriangleAvantSomme));
        // La mesure du pas d'avant ne change pas : tir 1 (pas 39) a B2 et B5 dans le triangle, tir 2 (pas 64) aucun.
        Assert.Equal(new long[] { 1, 0, 1, 0 }, Catalogue.TirsTriangle.Select(m.Valeur));
    }

    [Fact(DisplayName = "Retouche du 14, mesure 2 : au tir, les défenseurs de champ par motif, et le chemin qu'ils ont fait dans la seconde d'avant")]
    public void RolesAuTir()
    {
        MesuresDUnMatch m = Mesurer();
        Assert.Equal(2L, m.Valeur(Catalogue.TirsRolesMesures));
        Assert.Equal(2L, m.Valeur(Catalogue.TirsRolesCadrage));
        Assert.Equal(2L, m.Valeur(Catalogue.TirsRolesCouverture));
        Assert.Equal(2L, m.Valeur(Catalogue.TirsRolesFermeture));
        Assert.Equal(2L, m.Valeur(Catalogue.TirsRolesMarquage));
        // Tir 1, pas 29 -> 39 : B2 0 m ; B3 (35 ; 10) -> (38 ; 3) = 7,62 m ; B4 0 m ; B5 (46 ; 8) -> (46 ; 0,5) = 7,50 m. Tir 2, pas 54 -> 64 : personne ne bouge.
        Assert.Equal(8L, m.Valeur(Catalogue.TirsRolesCheminMesures));
        Assert.Equal(762L + 750L, m.Valeur(Catalogue.TirsRolesCheminCm));
    }

    [Fact(DisplayName = "Retouche du 14, mesure 3 : le temps entre le ballon reçu par le tireur et sa frappe, et les tirs pris juste après une passe reçue dans la zone de danger")]
    public void ReceptionPuisTir()
    {
        MesuresDUnMatch m = Mesurer();
        // Tir 1 : passe finie au pas 30, départ au pas 40 : 1 000 ms. Tir 2 : passe finie au pas 62, départ au pas 65 : 300 ms.
        Assert.Equal(2L, m.Valeur(Catalogue.TirsApresReception));
        Assert.Equal(1300L, m.Valeur(Catalogue.TirsReceptionDelaiMs));
        // Les deux passes finissent à 12,5 m et 2,5 m du but : dans la zone de 25 m, et à moins de 3 s du tir.
        Assert.Equal(2L, m.Valeur(Catalogue.TirsJusteApresPasseDansLaZone));
    }

    [Fact(DisplayName = "Retouche du 14, mesure 4 : le ballon plus bas que la ligne défensive (plus près du but que le meneur de la ligne)")]
    public void BallonSousLaLigne()
    {
        MesuresDUnMatch m = Mesurer();
        // Le meneur B2 est en (48 ; 0) : à 4,5 m de la ligne de but. Tir 1 : ballon en (40 ; 0), à 12,5 m : au-dessus. Tir 2 : ballon en (50 ; 0), à 2,5 m : sous la ligne.
        Assert.Equal(2L, m.Valeur(Catalogue.TirsLigneMesures));
        Assert.Equal(1L, m.Valeur(Catalogue.TirsBallonSousLaLigne));
    }

    [Fact(DisplayName = "Retouche du 14, mesure 5 : pour un tir contré, l'équipe et le motif du contreur, et sa distance à la trajectoire au départ")]
    public void Contreur()
    {
        MesuresDUnMatch m = Mesurer();
        Assert.Equal(1L, m.Valeur(Catalogue.TirsContres));
        Assert.Equal(1L, m.Valeur(Catalogue.TirsContresLus));
        Assert.Equal(1L, m.Valeur(Catalogue.TirsContresParAdversaire));
        Assert.Equal(0L, m.Valeur(Catalogue.TirsContresParLEquipeDuTireur));
        Assert.Equal(1L, m.Valeur(Catalogue.TirsContresMotifMarquage));
        Assert.Equal(0L, m.Valeur(Catalogue.TirsContresMotifCadrage) + m.Valeur(Catalogue.TirsContresMotifCouverture) + m.Valeur(Catalogue.TirsContresMotifFermeture) + m.Valeur(Catalogue.TirsContresMotifAutre));
        // B4 (51 ; 2) à la trajectoire (50 ; 0) -> (52,5 ; 2) : le pied de la perpendiculaire est à 63,4 % du chemin ; 0,937 m, soit 94 cm.
        Assert.Equal(1L, m.Valeur(Catalogue.TirsContresDistanceMesures));
        Assert.Equal(94L, m.Valeur(Catalogue.TirsContresDistanceCm));
    }

    [Fact(DisplayName = "Retouche du 14, mesure 6 : le tireur et son défenseur le plus proche une seconde avant sa réception ; les attaquants de la zone sans défenseur à moins de 8 m au moment du tir")]
    public void TireurSeulEtAttaquantsSansPreneur()
    {
        MesuresDUnMatch m = Mesurer();
        // Passe 1 (trame du pas 20) : A2 (35 ; 0), B3 (35 ; 10) à 10 m. Passe 2 (trame du pas 52) : A2 (50 ; 0), B2 (48 ; 0) à 2 m (B4, en (51 ; 2), est à 2,24 m).
        Assert.Equal(2L, m.Valeur(Catalogue.TirsSeulMesures));
        Assert.Equal(1000L + 200L, m.Valeur(Catalogue.TirsSeulDistanceCm));
        Assert.Equal(1L, m.Valeur(Catalogue.TirsSeulAPlusDe8m));
        // À chaque tir, deux attaquants de champ autres que le tireur sont dans la zone : A3 (40 ; -15), à 19,5 m du but, dont le défenseur le plus proche est à plus de 8 m ;
        // A4 (45 ; 4), gardé par B5 (46 ; 0,5) à 3,6 m.
        Assert.Equal(2L, m.Valeur(Catalogue.TirsAttaquantsMesures));
        Assert.Equal(4L, m.Valeur(Catalogue.TirsAttaquantsDeLaZone));
        Assert.Equal(2L, m.Valeur(Catalogue.TirsAttaquantsSansPreneur));
        Assert.Equal(2L, m.Valeur(Catalogue.TirsAvecAttaquantSansPreneur));
    }

    [Fact(DisplayName = "Retouche du 14 : sans positions rien n'est inventé : les mesures qui lisent les trames restent à zéro et le rendu dit « non mesurable » ; celles de la réception, tirées des seuls événements, restent")]
    public void SansPositions()
    {
        MesuresDUnMatch m = Mesurer(sansPositions: true);
        string[] nouvelles = Catalogue.Quantites.Select(q => q.Nom).SkipWhile(n => n != Catalogue.TirsTriangleAvantMesures).ToArray();
        Assert.Equal(32, nouvelles.Length);
        string[] deLaReception = { Catalogue.TirsApresReception, Catalogue.TirsReceptionDelaiMs, Catalogue.TirsJusteApresPasseDansLaZone };
        Assert.All(nouvelles.Except(deLaReception), n => Assert.Equal(0L, m.Valeur(n)));
        Assert.Equal(new long[] { 2, 1300, 2 }, deLaReception.Select(m.Valeur));
        string texte = string.Join("\n", RenduDuLot.DefenseDesTirs(new[] { m }));
        Assert.Contains("Une seconde avant le tir : non mesurable.", texte);
        Assert.Contains("Ballon plus bas que la ligne défensive : non mesurable.", texte);
        Assert.Contains("Tirs qui suivent un ballon reçu par le tireur (10 s au plus) : 2 sur 2", texte);
    }

    [Fact(DisplayName = "Retouche du 14, rendu : sept lignes de plus sous les cinq habituelles, chacune avec les chiffres du journal écrit à la main")]
    public void Rendu()
    {
        IReadOnlyList<string> l = RenduDuLot.DefenseDesTirs(new[] { Mesurer() });
        Assert.Equal(12, l.Count);
        Assert.Equal("  Une seconde avant le tir, aucun défenseur de champ dans le triangle : 1 sur 2 (50,0 %) ; moyenne 0,50 défenseur par tir", l[5]);
        Assert.StartsWith("  Défenseurs au tir, par tir en moyenne : cadrage 1,00 ; couverture 1,00 ; fermeture de l'axe 1,00 ; marquage 1,00. Chemin qu'ils ont fait dans la dernière seconde : 1,9 m en moyenne", l[6]);
        Assert.Equal("  Tirs qui suivent un ballon reçu par le tireur (10 s au plus) : 2 sur 2 (100,0 %) ; délai moyen 0,7 s ; pris dans les 3 s après une passe reçue dans la zone de danger : 2 sur 2 (100,0 %)", l[7]);
        Assert.Equal("  Ballon plus bas que la ligne défensive (plus près du but que le meneur de la ligne) : 1 sur 2 (50,0 %)", l[8]);
        Assert.StartsWith("  Tirs contrés, le contreur : de l'équipe adverse 1, de l'équipe du tireur 0 ; motif cadrage 0, couverture 0, fermeture de l'axe 0, marquage 1, autre 0 ; distance à la trajectoire au départ 0,9 m en moyenne", l[9]);
        Assert.Equal("  Tireur une seconde avant de recevoir le ballon : défenseur le plus proche à 6,0 m en moyenne ; à plus de 8 m : 1 sur 2 (50,0 %)", l[10]);
        Assert.Equal("  Autres attaquants dans la zone de danger (25 m du but) : 4, dont 2 sans défenseur à moins de 8 m ; tirs avec au moins un attaquant dans ce cas : 2 sur 2 (100,0 %)", l[11]);
    }

    [Fact(DisplayName = "Retouche du 14 : la zone de danger de la mesure (25 m) est celle du réglage « axe.distance_danger » du moteur : si l'un change, ce test le dit")]
    public void LaZoneDeDangerEstCelleDuReglage()
    {
        string texte = File.ReadAllText(Depot.Chemin("donnees", "reglages", "agents.json"));
        System.Text.RegularExpressions.Match m = Regex.Match(texte, "\"axe\\.distance_danger\"\\s*:\\s*\\{\\s*\"valeur\"\\s*:\\s*([0-9.]+)");
        Assert.True(m.Success, "Réglage axe.distance_danger introuvable dans agents.json.");
        Assert.Equal(DefenseDesTirs.ZoneDeDangerCm, (long)(double.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture) * 100.0));
    }

    [Fact(DisplayName = "Retouche du 14, match de la graine 42 : les sept lignes de plus, telles que Raphaël les voit dans « ./simu match --graine 42 ». Un relevé, pas une cible, refait le 2026-12-15 après R113, tirer de loin faute de mieux (empreinte 6adb.4c65.52ef : 111 tirs, 101 sans défenseur une seconde avant, 23 contrés), puis, avant, après R112, la couverture de celui qui va au duel (empreinte b5b8.face.35d0 : 115 tirs, 101 sans défenseur une seconde avant, 20 contrés), puis, avant, après la première moitié de la tâche 2.4, le jeu de tête (empreinte 8a99.2ff2.31e8 : 104 tirs, 83 sans défenseur une seconde avant, 15 contrés), puis, avant, après R115, le défenseur qui sort sur le porteur est celui qui atteint le premier son point de cadrage (empreinte b318.a678.e3f9 : 110 tirs, 98 sans défenseur une seconde avant, 12 contrés ; après R106 et R107, relais de compensation et retour de ligne en course qui garde son motif, tour 2, 5f64.729b.7f25 : 134 tirs, 121 sans défenseur une seconde avant, 30 contrés ; au premier code de R107, motif « retour », b2ff.387f.0f8b : 143 tirs, 127 sans défenseur une seconde avant, 24 contrés ; après R114, on ne tacle pas un ballon déjà parti, a31f.2919.28da : 157 tirs, 120 sans défenseur une seconde avant, 43 contrés ; au tour 3 de la tâche 2.3c, qui retrouvait le match du tour 1, 024b.b2d3.1bc1 : 153 tirs, 123 sans défenseur une seconde avant, 32 contrés ; au tour 2, bf07.a0e6.7cda : 165 tirs, 133 sans défenseur une seconde avant, 45 contrés ; après la correction de la lecture du passeur, 23da.9090.8cd2 : 183 tirs, 143 sans défenseur une seconde avant, 42 contrés ; après la correction du point de coupe de R104 du 14, 2b41.e54a.fa97 : 133 tirs, 101 sans défenseur une seconde avant, 37 contrés ; à la tâche 2.2i, 1d34.aae5.bcc6 : 97 tirs, 73 sans défenseur une seconde avant, 23 contrés ; avant elle, b26e.c395.8c36 : 152 tirs, 107 sans défenseur une seconde avant, 35 contrés)")]
    public void Match42()
    {
        PreparationDuMatch preparation = PreparationDuMatch.Preparer(Depot.Racine, null, null);
        EntreeDuMatch entree = preparation.Entree(42, true);
        MesuresDUnMatch m = CalculDesMesures.Mesurer(JournalDuMatch.Jouer(preparation.Moteur, entree).Select(l => l.Ligne));
        Assert.Equal("6adb.4c65.52ef", m.Empreinte);
        IReadOnlyList<string> l = RenduDuLot.DefenseDesTirs(new[] { m });
        Assert.Equal(12, l.Count);
        Assert.Equal("  Une seconde avant le tir, aucun défenseur de champ dans le triangle : 101 sur 111 (91,0 %) ; moyenne 0,10 défenseur par tir", l[5]);
        Assert.Equal("  Tirs qui suivent un ballon reçu par le tireur (10 s au plus) : 111 sur 111 (100,0 %) ; délai moyen 0,8 s ; pris dans les 3 s après une passe reçue dans la zone de danger : 110 sur 111 (99,1 %)", l[7]);
        Assert.Equal("  Ballon plus bas que la ligne défensive (plus près du but que le meneur de la ligne) : 6 sur 111 (5,4 %)", l[8]);
        Assert.Equal("  Tireur une seconde avant de recevoir le ballon : défenseur le plus proche à 4,0 m en moyenne ; à plus de 8 m : 1 sur 111 (0,9 %)", l[10]);
        Assert.Equal("  Autres attaquants dans la zone de danger (25 m du but) : 185, dont 1 sans défenseur à moins de 8 m ; tirs avec au moins un attaquant dans ce cas : 1 sur 111 (0,9 %)", l[11]);
        Assert.StartsWith("  Défenseurs au tir, par tir en moyenne : cadrage 0,99 ; couverture 1,00 ; fermeture de l'axe 0,10 ; marquage 4,48. Chemin qu'ils ont fait dans la dernière seconde : 3,4 m en moyenne", l[6]);
        Assert.StartsWith("  Tirs contrés, le contreur : de l'équipe adverse 23, de l'équipe du tireur 0 ; motif cadrage 17, couverture 4, fermeture de l'axe 0, marquage 0, autre 2 ; distance à la trajectoire au départ 0,7 m en moyenne", l[9]);
    }
}
