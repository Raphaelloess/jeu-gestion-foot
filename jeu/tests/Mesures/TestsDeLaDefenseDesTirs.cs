using Jeu.Commande;
using Jeu.Lot;
using Jeu.Match.Contrat;
using Jeu.Mesures;
using Xunit;

namespace Jeu.Tests.Mesures;

/// <summary>
/// Mesures P12 (décision du board du 2026-12-13) : défenseurs dans le triangle tireur-poteaux, tirs contrés, tirs hors de la
/// surface. D'abord sur un journal écrit à la main, dont chaque chiffre se vérifie de tête ; puis sur le vrai match de la graine 42.
/// </summary>
public class TestsDeLaDefenseDesTirs
{
    private static string Entete(bool complet = true) =>
        "{\"type\":\"entete\",\"format\":\"journal-de-match\",\"version_format\":1,\"moteur\":{\"nom\":\"ecrit_a_la_main\",\"version\":1},\"graine\":9," +
        "\"pas_par_seconde\":10,\"terrain\":{\"longueur\":105,\"largeur\":68}," +
        "\"equipes\":{\"A\":{\"nom\":\"a\",\"joueurs\":[{\"numero\":1},{\"numero\":2}]" + (complet ? ",\"gardien\":1,\"ligne_defensive\":[2],\"meneur_ligne\":2,\"ligne_du_milieu\":[2]" : "") + "}," +
        "\"B\":{\"nom\":\"b\",\"joueurs\":[{\"numero\":1},{\"numero\":2},{\"numero\":3},{\"numero\":4},{\"numero\":5}]" + (complet ? ",\"gardien\":1" : "") + "}}," +
        "\"fournit\":\"continues\",\"reglages_tactiques_non_lus\":[],\"empreintes\":{\"reglages\":\"r\",\"equipes\":\"e\",\"tactiques\":\"t\",\"conditions\":\"c\"}}";

    private static string P(double x, double y) =>
        "[" + x.ToString("F2", System.Globalization.CultureInfo.InvariantCulture) + "," + y.ToString("F2", System.Globalization.CultureInfo.InvariantCulture) + "]";

    private static string Joueur(int numero, double x, double y) => "{\"numero\":" + numero + ",\"position\":" + P(x, y) + "}";

    /// <summary>
    /// A attaque vers +x (but à x = 52,50). Les cinq joueurs de B, à chaque trame : le gardien B1 sur sa ligne (jamais compté), B2 dans le
    /// triangle d'un tir parti de (40 ; 0), B3 hors du triangle (45 ; 10), B4 derrière le tireur, B5 qui ne vient dans le triangle qu'à partir du pas 10.
    /// </summary>
    private static string Trame(long pas) =>
        "{\"type\":\"trame\",\"pas\":" + pas + ",\"ballon\":{\"position\":[0.00,0.00],\"hauteur\":0.00},\"joueurs\":{\"A\":[" +
        Joueur(1, -50, 0) + "," + Joueur(2, 40, 0) + "],\"B\":[" +
        Joueur(1, 52.0, 0) + "," + Joueur(2, 48, 0) + "," + Joueur(3, 45, 10) + "," + Joueur(4, 30, 0) + "," + (pas >= 10 ? Joueur(5, 46, 0.5) : Joueur(5, 46, 8)) + "]}}";

    private static string Ev(long pas, string genre, string equipe, string position, string issue, string suite = "") =>
        "{\"type\":\"evenement\",\"pas\":" + pas + ",\"genre\":\"" + genre + "\",\"joueur\":2,\"equipe\":" + (equipe == "" ? "null" : "\"" + equipe + "\"") +
        ",\"position\":" + position + ",\"issue\":\"" + issue + "\"" + suite + "}";

    private static MesuresDUnMatch Mesurer(bool complet = true)
    {
        var lignes = new List<string> { Entete(complet), Ev(0, "debut_de_periode", "", "null", "periode_1", ",\"sens\":{\"A\":1,\"B\":-1},\"engagement\":\"A\"") };
        for (long pas = 0; pas <= 60; pas++)
        {
            lignes.Add(Trame(pas));
            // Les tirs sont écrits à leur pas_fin (issue différée), 3 pas après leur départ, comme le fait le moteur.
            // Tir 1 de A en (40 ; 0), pas 9 : à l'état du pas 8, B2 seul est dans le triangle (B5 n'y est pas encore) → 1.
            if (pas == 12) lignes.Add(Ev(9, "tir", "A", P(40, 0), "cadre", ",\"pas_fin\":12"));
            // Tir 2 de A en (40 ; 0), pas 20 : à l'état du pas 19, B2 et B5 sont dans le triangle → 2.
            if (pas == 23) lignes.Add(Ev(20, "tir", "A", P(40, 0), "non_cadre", ",\"pas_fin\":23"));
            // Tir 3 de B (son but est à x = -52,50) en (-30 ; 25) : hors de la surface, contré ; aucun joueur de A de champ sauf A2 en (40 ; 0), loin du triangle → 0.
            if (pas == 53) lignes.Add(Ev(50, "tir", "B", P(-30, 25), "contre", ",\"pas_fin\":53"));
            // Tir 4 de A en (50 ; 0), pas 55 : dans la surface ; B2 (48 ; 0) est entre le tireur et le but ? non, il est derrière lui (x < 50) → hors triangle ; B5 aussi.
            if (pas == 58) lignes.Add(Ev(55, "tir", "A", P(50, 0), "cadre", ",\"pas_fin\":58"));
        }
        lignes.Add("{\"type\":\"fin\",\"pas\":60,\"trames\":61,\"evenements\":5,\"empreinte\":\"aaaa.bbbb.cccc\"}");
        return JournalALaMain.Mesurer(string.Join("\n", lignes) + "\n");
    }

    [Fact(DisplayName = "P12, défenseurs dans le triangle : à l'état du pas d'avant le tir, adversaires de champ seuls (le gardien ne compte jamais), bords compris ; un journal avec tir écrit à son pas_fin donne le même compte")]
    public void Triangle()
    {
        MesuresDUnMatch m = Mesurer();
        // Tir 1 : 1 ; tir 2 : 2 ; tir 3 : 0 ; tir 4 : 0 (les défenseurs sont derrière le tireur).
        Assert.Equal(new long[] { 2, 1, 1, 0 }, Catalogue.TirsTriangle.Select(m.Valeur));
        Assert.Equal(4L, m.Valeur(Catalogue.TirsMesuresDuTriangle));
        Assert.Equal(3L, m.Valeur(Catalogue.TirsTriangleSomme));
        Assert.Equal(4L, m.Valeur(Catalogue.Tirs));
    }

    [Fact(DisplayName = "P12, tirs contrés : les tirs d'issue contre, comptés avec leur total")]
    public void Contres() => Assert.Equal(1L, Mesurer().Valeur(Catalogue.TirsContres));

    [Fact(DisplayName = "P12, tirs hors de la surface : plus de 16,5 m de la ligne de but ou |y| au-dessus de 20,16 m, vu du but attaqué par chaque équipe")]
    public void HorsSurface() => Assert.Equal(1L, Mesurer().Valeur(Catalogue.TirsHorsSurface));

    [Fact(DisplayName = "P12 : un journal dont l'en-tête ne dit ni gardien ni lignes ne donne ni triangle ni surface (rien n'est inventé), mais compte les contrés")]
    public void EnteteIncomplet()
    {
        MesuresDUnMatch m = Mesurer(complet: false);
        Assert.Equal(0L, m.Valeur(Catalogue.TirsMesuresDuTriangle));
        Assert.Equal(0L, m.Valeur(Catalogue.TirsHorsSurface));
        Assert.Equal(1L, m.Valeur(Catalogue.TirsContres));
        string texte = string.Join("\n", RenduDuLot.DefenseDesTirs(new[] { m }));
        Assert.Contains("non mesurable", texte);
    }

    [Fact(DisplayName = "P12, rendu : les cinq premières lignes (les trois mesures du 13) sont inchangées, suivies des sept du 14, sans seuil ni verdict")]
    public void Rendu()
    {
        IReadOnlyList<string> l = RenduDuLot.DefenseDesTirs(new[] { Mesurer() });
        Assert.Equal("Défense des tirs, sur 1 match (4 tirs) : des signaux à lire, pas des seuils.", l[0]);
        Assert.Equal("  Défenseurs de champ dans le triangle tireur-poteaux (état du pas d'avant le tir), sur 4 tirs : 0 : 2 ; 1 : 1 ; 2 : 1 ; 3 et plus : 0", l[1]);
        Assert.Equal("  Tirs ouverts (aucun défenseur de champ dans le triangle) : 2 sur 4 (50,0 %) ; moyenne 0,75 défenseur par tir", l[2]);
        Assert.Equal("  Tirs contrés : 1 sur 4 (25,0 %)", l[3]);
        Assert.Equal("  Tirs pris hors de la surface : 1 sur 4 (25,0 %)", l[4]);
        // Depuis le 2026-12-14, sept lignes de plus suivent ces cinq-là (voir TestsDeLaRetoucheDeLAxe) : les cinq premières n'ont pas changé.
        Assert.Equal(12, l.Count);
        // Aucun seuil dans le fichier des seuils : ces grandeurs ne sont pas des grandeurs de seuil.
        Assert.All(new[] { "tirs_ouverts", "tirs_contres", "tirs_hors_surface" }, g => Assert.Null(Catalogue.Trouver(g)));
    }

    [Fact(DisplayName = "P12, match de la graine 42 (moteur à agents), depuis R113 (2026-12-15, tirer de loin faute de mieux : empreinte 6adb.4c65.52ef) : 111 tirs, 100 ouverts à l'état du pas d'avant le tir et 11 avec un défenseur dans le triangle, 23 contrés, 16 hors de la surface, tous de repli, et 35 tirs de repli en tout (depuis R112, 2026-12-15, la couverture de celui qui va au duel, fin de la tâche 2.4 : empreinte b5b8.face.35d0) : 115 tirs, 109 ouverts à l'état du pas d'avant le tir et 6 avec un défenseur dans le triangle, 20 contrés, 0 hors de la surface (depuis la première moitié de la tâche 2.4, le jeu de tête : empreinte 8a99.2ff2.31e8) : 104 tirs, 100 ouverts à l'état du pas d'avant le tir et 4 avec un défenseur dans le triangle, 15 contrés, 0 hors de la surface (depuis R115, 2026-12-15, le défenseur qui sort sur le porteur est celui qui atteint le premier son point de cadrage : empreinte b318.a678.e3f9) : 110 tirs, 108 ouverts à l'état du pas d'avant le tir et 2 avec un défenseur dans le triangle, 12 contrés, 0 hors de la surface (depuis R106 et R107, tour 2, 5f64.729b.7f25 : 134 tirs, 126 ouverts, 8 avec un défenseur, 30 contrés ; au premier code de R107, motif « retour », b2ff.387f.0f8b : 143 tirs, 140 ouverts, 3 avec un défenseur, 24 contrés ; depuis R114, on ne tacle pas un ballon déjà parti, a31f.2919.28da : 157 tirs, 134 ouverts, 23 avec un défenseur, 43 contrés ; au tour 3 de la tâche 2.3c, 024b.b2d3.1bc1, seul le défenseur qui presse se tenant au point de cadrage quand il retarde : 153 tirs, 135 ouverts, 18 avec un défenseur, 32 contrés ; au tour 2 de la tâche 2.3c, quand tout défenseur qui retardait se tenait au point de cadrage : 165 tirs, 145 ouverts, 20 avec un défenseur, 45 contrés ; depuis la lecture du passeur corrigée le 2026-12-15 : 183 tirs, 157 ouverts, 26 avec un défenseur, 42 contrés ; depuis la correction du point de coupe de R104 du 14 : 133 tirs, 118 ouverts, 15 avec un défenseur, 37 contrés ; à la tâche 2.2i : 97 tirs, 82 ouverts, 15 avec un défenseur, 23 contrés ; avant 2.2i, depuis la retouche du 14 de « protéger l'axe » : 152 tirs, 124 ouverts, 28 avec un défenseur, 35 contrés ; le 13, avant la retouche : 142 tirs, 134 ouverts, 8 avec un défenseur, 33 contrés ; avant « protéger l'axe » : 155 tirs, tous ouverts, 1 contré). Un relevé, pas une cible : rien n'a été réglé pour l'obtenir")]
    public void Match42()
    {
        PreparationDuMatch preparation = PreparationDuMatch.Preparer(Depot.Racine, null, null);
        EntreeDuMatch entree = preparation.Entree(42, true);
        MesuresDUnMatch m = CalculDesMesures.Mesurer(JournalDuMatch.Jouer(preparation.Moteur, entree).Select(l => l.Ligne));
        Assert.Equal("6adb.4c65.52ef", m.Empreinte);
        Assert.Equal(111L, m.Valeur(Catalogue.Tirs));
        // NB (écrit avant « protéger l'axe », quand le match 42 avait 155 tirs) : tirs_du_match.py (le calcul de référence du CEO) lit la dernière trame écrite avant la ligne du tir, soit le pas
        // pas_fin − 1 (le tir est écrit à sa fin) : il trouve 146 tirs à 0 et 9 à 1. À l'état du pas d'avant le tir, comme la
        // consigne le définit, tous sont ouverts. Voir le rapport de tech-outils du 2026-12-13.
        Assert.Equal(new long[] { 100, 11, 0, 0 }, Catalogue.TirsTriangle.Select(m.Valeur));
        Assert.Equal(23L, m.Valeur(Catalogue.TirsContres));
        Assert.Equal(16L, m.Valeur(Catalogue.TirsHorsSurface));
        // R113 : chaque tir porte « repli » ; les 16 tirs hors de la surface sont tous des tirs de repli (le moteur n'en avait aucun avant).
        Assert.Equal(111L, m.Valeur(Catalogue.TirsAvecRepliEcrit));
        Assert.Equal(35L, m.Valeur(Catalogue.TirsDeRepli));
        Assert.Equal(16L, m.Valeur(Catalogue.TirsHorsSurfaceDeRepli));
    }
}
