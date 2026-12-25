using System.Text.Json.Nodes;
using Jeu.Commande;
using Jeu.Commande.Balayage;
using Jeu.Commande.Commandes;
using Jeu.Donnees;
using Jeu.Lot;
using Jeu.Match.Agents;
using Jeu.Match.Agents.Decision;
using Jeu.Match.Agents.Etat;
using Jeu.Match.Contrat;
using Xunit;

namespace Jeu.Tests.Agents;

/// <summary>
/// Lot 19 « garde serrée dans la surface » (R220 ; LaGardeSerree.cs). Les scènes sont montées à partir de « s125 » (le lot
/// n'a ni fichier de situation ni clé « regles_allumees » : l'interrupteur s'allume par le moteur, comme R218 et R219).
/// Base commune, repère de A qui attaque vers u = 105 (le but de B est en (105 ; 0)) : A7 tient le ballon, figé ; A9 est
/// figé dans la surface de B en (96 ; 2) ; B6, libre, est près du porteur (c'est lui que R75 désigne) ; B4, libre, part à
/// 6 m de A9 ; le gardien B1 est figé en (103 ; 0).
///
/// D'OÙ VIENNENT LES NOMBRES : la géométrie se calcule de tête (elle est écrite dans chaque test) ; les scènes comparent
/// la même graine, règle allumée et éteinte. Aucun test ne porte sur un taux à atteindre.
/// </summary>
public class TestsDuLot19
{
    private const double Distance = 1.5;

    private sealed record Partie(List<LigneDuJournal> Lignes, SortedDictionary<long, PhotoDeLInstant> Photos)
    {
        public string Empreinte => ((Fin)Lignes[^1]).Empreinte;
        public PhotoDeLInstant Derniere => Photos.Values.Last();
    }

    private static Partie Jouer(Action<JsonObject> changer, bool avecR220, long graine = 1)
    {
        string racine = Depot.CopieDesDonnees();
        string chemin = Path.Combine(racine, "donnees", "situations", "s125.json");
        JsonObject o = JsonNode.Parse(File.ReadAllText(chemin))!.AsObject();
        changer(o);
        File.WriteAllText(chemin, o.ToJsonString());
        var donnees = new DonneesDuJeu(racine);
        var photos = new SortedDictionary<long, PhotoDeLInstant>();
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus, null, p => { photos[p.Pas] = p; return null!; }) { AvecGardeSerree = avecR220 };
        EntreeDuMatch entree = CommandeSituation.Entree(donnees, m, donnees.LireSituation("s125"), graine);
        return new Partie(JournalDuMatch.Jouer(m, entree).Select(l => l.Ligne).ToList(), photos);
    }

    private static JsonObject JoueurDuFichier(JsonObject situation, string equipe, int numero) =>
        situation["joueurs"]!.AsArray().Select(j => j!.AsObject()).Single(j => (string)j["equipe"]! == equipe && (int)j["numero"]! == numero);

    private static void Placer(JsonObject situation, string equipe, int numero, double u, double v, string? statut = null)
    {
        JsonObject j = JoueurDuFichier(situation, equipe, numero);
        j["position"] = new JsonArray(u, v);
        if (statut != null) j["statut"] = statut;
    }

    private static void Ajouter(JsonObject situation, string equipe, int numero, double u, double v, string statut)
    {
        JsonObject copie = JsonNode.Parse(JoueurDuFichier(situation, "A", 9).ToJsonString())!.AsObject();
        copie["equipe"] = equipe;
        copie["numero"] = numero;
        copie["position"] = new JsonArray(u, v);
        copie["statut"] = statut;
        situation["joueurs"]!.AsArray().Add(copie);
    }

    /// <summary>La base commune : le porteur A7 figé en (pu ; pv), B6 libre à 3 m de lui côté but, A9 figé en (96 ; 2), B4 libre en (b4u ; b4v).</summary>
    private static Action<JsonObject> Scene(double pu, double pv, double b4u = 100, double b4v = -3, Action<JsonObject>? enPlus = null) => o =>
    {
        o["duree"] = 40;
        Placer(o, "A", 7, pu, pv, "fige");
        Placer(o, "A", 9, 96, 2, "fige");
        Placer(o, "B", 4, b4u, b4v, "libre");
        Ajouter(o, "B", 6, pu + 3, pv - 1, "libre");
        enPlus?.Invoke(o);
    };

    private static JoueurVu Vu(PhotoDeLInstant photo, string equipe, int numero) => photo.Joueurs.Single(j => j.Equipe == equipe && j.Numero == numero);

    private static double Ecart(JoueurVu a, JoueurVu b) => Math.Sqrt((a.X - b.X) * (a.X - b.X) + (a.Y - b.Y) * (a.Y - b.Y));

    /// <summary>La distance d'un joueur au centre du but de B, dans le repère du terrain (A attaque vers les x positifs à la première période).</summary>
    private static double AuButDeB(PhotoDeLInstant photo, JoueurVu j)
    {
        double butX = photo.SensDe("A") * 52.5;
        return Math.Sqrt((j.X - butX) * (j.X - butX) + j.Y * j.Y);
    }

    // ------------------------------------------------------------------ la géométrie

    [Fact(DisplayName = "R220, le point de garde : ballon dans le dos de l'attaquant, le garde est plein côté but ; ballon à angle droit, à mi-chemin entre le but et le ballon ; toujours à « garde.distance »")]
    public void PointDeGarde()
    {
        // Repère de l'équipe qui défend : son but en (0 ; 0). Attaquant en (10 ; 0), ballon en (25 ; 0), derrière lui : (8,5 ; 0).
        (double u, double v) = DecisionDesJoueurs.PointDeGardeSerree(10, 0, 25, 0, Distance);
        Assert.Equal(8.5, u, 9);
        Assert.Equal(0.0, v, 9);
        // Ballon sur l'aile, à angle droit, en (10 ; 20) : la direction (−1 ; +1), donc (10 − 1,5/√2 ; 1,5/√2).
        (u, v) = DecisionDesJoueurs.PointDeGardeSerree(10, 0, 10, 20, Distance);
        Assert.Equal(10 - Distance / Math.Sqrt(2), u, 9);
        Assert.Equal(Distance / Math.Sqrt(2), v, 9);
        // Le miroir : ballon en (10 ; −20).
        (u, v) = DecisionDesJoueurs.PointDeGardeSerree(10, 0, 10, -20, Distance);
        Assert.Equal(10 - Distance / Math.Sqrt(2), u, 9);
        Assert.Equal(-Distance / Math.Sqrt(2), v, 9);
        // Un cas quelconque : toujours à 1,5 m de l'attaquant, plus près du but que lui, du côté du ballon.
        (u, v) = DecisionDesJoueurs.PointDeGardeSerree(12, -5, 20, 9, Distance);
        Assert.Equal(Distance, Math.Sqrt((u - 12) * (u - 12) + (v + 5) * (v + 5)), 9);
        Assert.True(Math.Sqrt(u * u + v * v) < 13.0);
        Assert.True(v > -5);
        // Ballon entre l'attaquant et le but : plein côté but. Attaquant sur le centre du but : vers le ballon. Tout au même point : sa place.
        Assert.Equal((8.5, 0.0), DecisionDesJoueurs.PointDeGardeSerree(10, 0, 4, 0, Distance));
        Assert.Equal((Distance, 0.0), DecisionDesJoueurs.PointDeGardeSerree(0, 0, 10, 0, Distance));
        Assert.Equal((0.0, 0.0), DecisionDesJoueurs.PointDeGardeSerree(0, 0, 0, 0, Distance));
    }

    [Fact(DisplayName = "R220, l'attaquant qui court : le garde le lit en avance de w × 0,1 s + w² / (2 × freinage), dans le sens de sa course ; arrêté, à sa place")]
    public void PlaceLue()
    {
        // 4 m/s vers les u croissants, freinage 6 m/s² : 0,4 + 16 / 12 = 1,733 m d'avance.
        (double u, double v) = DecisionDesJoueurs.PlaceLueDeLAttaquant(10, 0, 4, 0, 6);
        Assert.Equal(10 + 0.4 + 16.0 / 12.0, u, 9);
        Assert.Equal(0.0, v, 9);
        // En biais, (3 ; −4) : 5 m/s, 0,5 + 25 / 12 = 2,583 m d'avance, soit (1,55 ; −2,067).
        (u, v) = DecisionDesJoueurs.PlaceLueDeLAttaquant(10, 2, 3, -4, 6);
        Assert.Equal(10 + 3 * (0.1 + 5.0 / 12.0), u, 9);
        Assert.Equal(2 - 4 * (0.1 + 5.0 / 12.0), v, 9);
        Assert.Equal((10.0, 2.0), DecisionDesJoueurs.PlaceLueDeLAttaquant(10, 2, 0, 0, 6));
        // Sans freinage connu : sa place.
        Assert.Equal((10.0, 2.0), DecisionDesJoueurs.PlaceLueDeLAttaquant(10, 2, 3, -4, 0));
    }

    [Fact(DisplayName = "R220, la scène qui bouge : A9 traverse la surface à 4 m/s ; lancé (du pas 20 à la fin), B4 reste entre 1 m et 2 m de lui")]
    public void LeGardeSuit()
    {
        // A9, déplacé par la situation de (96 ; 8) à (96 ; −8) en 40 pas (4 m/s) ; B4 part arrêté à 1,5 m de lui, côté but.
        Action<JsonObject> scene = Scene(88, 22, b4u: 97.5, b4v: 8, enPlus: o =>
        {
            Placer(o, "A", 9, 96, 8, "deplace");
            o["deplacements"] = JsonNode.Parse("[{\"qui\": {\"equipe\": \"A\", \"numero\": 9}, \"du_pas\": 0, \"au_pas\": 40, \"depart\": [96, 8], \"arrivee\": [96, -8]}]");
        });
        Partie p = Jouer(scene, avecR220: true);
        Assert.True(p.Photos.Count >= 40);
        foreach ((long pas, PhotoDeLInstant f) in p.Photos)
        {
            if (pas < 20) continue;
            Assert.Equal(DecisionDesJoueurs.MotifMarquage, Vu(f, "B", 4).Motif);
            Assert.InRange(Ecart(Vu(f, "A", 9), Vu(f, "B", 4)), 1.0, 2.0);
        }
    }

    [Fact(DisplayName = "R220, qui est à garder : la distance à la surface vaut 0 dedans, se mesure au bord devant, sur le côté et au coin")]
    public void DistanceALaSurface()
    {
        Assert.Equal(0.0, DecisionDesJoueurs.DistanceALaSurface(10, 0));
        Assert.Equal(0.0, DecisionDesJoueurs.DistanceALaSurface(16.5, -20.16));
        Assert.Equal(8.0, DecisionDesJoueurs.DistanceALaSurface(24.5, 3), 9);
        Assert.Equal(4.0, DecisionDesJoueurs.DistanceALaSurface(5, -24.16), 9);
        // Au coin : 3 m devant et 4 m sur le côté, donc 5 m.
        Assert.Equal(5.0, DecisionDesJoueurs.DistanceALaSurface(19.5, 24.16), 9);
    }

    // ------------------------------------------------------------------ les scènes

    [Theory(DisplayName = "R220, la scène : ballon à 30 m du but ou moins, B4 part à 6 m de A9 et vient se tenir à 1,5 m de lui, côté but et côté ballon ; éteinte, il reste loin")]
    // Le porteur en (88 ; 22) : à 27,8 m du centre du but, hors de la zone de danger (25 m) : R220 joue après R79.
    [InlineData(88.0, 22.0)]
    // Le porteur en (92 ; 14) : à 19,1 m, en zone de danger : R220 joue avant les preneurs de R101 et de R149.
    [InlineData(92.0, 14.0)]
    // Le miroir de la première : le ballon de l'autre côté.
    [InlineData(88.0, -22.0)]
    public void LeGardeSeColle(double pu, double pv)
    {
        Partie allumee = Jouer(Scene(pu, pv), avecR220: true), eteinte = Jouer(Scene(pu, pv), avecR220: false);
        PhotoDeLInstant fin = allumee.Derniere;
        JoueurVu a9 = Vu(fin, "A", 9), b4 = Vu(fin, "B", 4);
        // À « garde.distance » de lui (1,5 m), à l'arrondi de la course près.
        Assert.InRange(Ecart(a9, b4), Distance - 0.25, Distance + 0.25);
        // Côté but : plus près du but de B que l'attaquant. Côté ballon : du côté du porteur (A9 est en v = 2 ; le terrain porte y = −sens × v).
        Assert.True(AuButDeB(fin, b4) < AuButDeB(fin, a9));
        JoueurVu a7 = Vu(fin, "A", 7);
        Assert.True(Math.Abs(b4.Y - a7.Y) < Math.Abs(a9.Y - a7.Y));
        Assert.Equal(DecisionDesJoueurs.MotifMarquage, b4.Motif);
        // Éteinte : B4 n'est pas venu au contact (c'est le constat de la carte des causes), et le match n'est pas le même.
        JoueurVu b4Eteinte = Vu(eteinte.Derniere, "B", 4), a9Eteinte = Vu(eteinte.Derniere, "A", 9);
        Assert.True(Ecart(a9Eteinte, b4Eteinte) > 3.0);
        Assert.NotEqual(eteinte.Empreinte, allumee.Empreinte);
    }

    [Fact(DisplayName = "R220, un garde par attaquant : deux attaquants dans la surface, deux défenseurs libres, chacun a le sien à 1,5 m ; le plus proche du but est servi le premier, par le défenseur le plus proche de lui")]
    public void UnGardeParAttaquant()
    {
        // A10 figé en (99 ; −6) : à 8,5 m du but, plus dangereux que A9 (9,2 m). B5 libre en (100 ; 6). B4 en (100 ; −3) est le plus
        // proche de A10 (3,2 m contre 12 m) : il le prend ; B5 prend A9 (5,7 m).
        Action<JsonObject> scene = Scene(88, 22, enPlus: o =>
        {
            Ajouter(o, "A", 10, 99, -6, "fige");
            Ajouter(o, "B", 5, 100, 6, "libre");
        });
        PhotoDeLInstant fin = Jouer(scene, avecR220: true).Derniere;
        Assert.InRange(Ecart(Vu(fin, "A", 10), Vu(fin, "B", 4)), Distance - 0.25, Distance + 0.25);
        Assert.InRange(Ecart(Vu(fin, "A", 9), Vu(fin, "B", 5)), Distance - 0.25, Distance + 0.25);
    }

    [Fact(DisplayName = "R220, la portée : ballon à plus de « garde.portee_ballon » du but, la règle ne joue pas (même empreinte qu'éteinte) ; « garde.portee_ballon » à 0 l'éteint aussi")]
    public void HorsDePortee()
    {
        // Le porteur en (70 ; 26) : à 43,6 m du centre du but de B.
        Assert.Equal(Jouer(Scene(70, 26), avecR220: false).Empreinte, Jouer(Scene(70, 26), avecR220: true).Empreinte);
        Action<JsonObject> sansPortee = Scene(88, 22, enPlus: o => o["reglages"] = new JsonObject { ["garde.portee_ballon"] = 0 });
        Assert.Equal(Jouer(sansPortee, avecR220: false).Empreinte, Jouer(sansPortee, avecR220: true).Empreinte);
    }

    [Fact(DisplayName = "R220, hors de la surface et de son bord : un attaquant à plus de « garde.rayon_surface » de la surface n'est pas gardé de près")]
    public void HorsDuRayon()
    {
        // A9 en (78 ; 2) : à 10,5 m devant la surface de B (u de 88,5 à 105), plus que 8 m. Le ballon reste à portée (27,8 m).
        Action<JsonObject> scene = Scene(88, 22, b4u: 84, b4v: -3, enPlus: o => Placer(o, "A", 9, 78, 2));
        Assert.Equal(Jouer(scene, avecR220: false).Empreinte, Jouer(scene, avecR220: true).Empreinte);
    }

    [Fact(DisplayName = "R220, ballon mort : pendant un coup franc à 27,8 m du but, la règle ne joue pas (même empreinte qu'éteinte) ; le même ballon tenu au même endroit, elle joue")]
    public void BallonMort()
    {
        // Le ballon mort en (88 ; 22), coup franc pour A ; tous les joueurs de A sont figés : personne ne le joue pendant les 40 pas.
        Action<JsonObject> coupFranc = Scene(88, 22, enPlus: o =>
        {
            o["ballon"] = JsonNode.Parse("{\"etat\": \"mort\", \"porteur\": null, \"position\": [88, 22], \"hauteur\": 0, \"vitesse\": [0, 0, 0], \"remise\": {\"sorte\": \"coup_franc\", \"equipe\": \"A\"}}");
            Placer(o, "A", 7, 80, 22);
        });
        Partie eteinte = Jouer(coupFranc, avecR220: false), allumee = Jouer(coupFranc, avecR220: true);
        Assert.All(allumee.Photos.Values, p => Assert.Equal(BallonSurLeTerrain.Mort, p.Ballon.Etat));
        Assert.Equal(eteinte.Empreinte, allumee.Empreinte);
        // Le contrôle : ballon tenu au même endroit, les deux matchs diffèrent (c'est la scène « le garde se colle »).
        Assert.NotEqual(Jouer(Scene(88, 22), avecR220: false).Empreinte, Jouer(Scene(88, 22), avecR220: true).Empreinte);
    }

    // ------------------------------------------------------------------ l'interrupteur et les réglages

    [Fact(DisplayName = "R220, l'interrupteur : éteint par défaut dans le moteur ; la clé « r220-garde-serree » du balayage n'allume que lui ; le plan « lot-19 » joue la candidate avec et sans")]
    public void Interrupteur()
    {
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Assert.False(m.AvecGardeSerree);
        Interrupteurs.Appliquer(m, new[] { "r220-garde-serree" });
        Assert.True(m.AvecGardeSerree);
        Assert.False(m.AvecValeurDuCentre);
        Assert.False(m.AvecPasseQuiEtire);
        Assert.False(m.AvecLot16);
        Assert.False(m.AvecDefenseCollective);
        Assert.Contains("lot-19", Plans.Noms);
        Assert.False(InterrupteursDuLot19.Eteints.GardeSerree);
    }

    [Theory(DisplayName = "R220, les réglages : une valeur négative de « garde.* » arrête le match avant de jouer, en français, en nommant la clé")]
    [InlineData("garde.distance")]
    [InlineData("garde.rayon_surface")]
    [InlineData("garde.portee_ballon")]
    public void ReglageRefuse(string nom)
    {
        Action<JsonObject> scene = Scene(88, 22, enPlus: o => o["reglages"] = new JsonObject { [nom] = -1 });
        ErreurDEntree e = Assert.Throws<ErreurDEntree>(() => Jouer(scene, avecR220: false));
        Assert.Contains(nom, e.Message);
        Assert.Contains("donnees/reglages/agents.json", e.Message);
    }
}
