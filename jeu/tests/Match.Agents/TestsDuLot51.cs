using System.Text.Json.Nodes;
using Jeu.Commande;
using Jeu.Commande.Balayage;
using Jeu.Commande.Commandes;
using Jeu.Donnees;
using Jeu.Match.Agents;
using Jeu.Match.Agents.Etat;
using Jeu.Match.Agents.Physique;
using Jeu.Match.Contrat;
using Jeu.Noyau;
using Xunit;

namespace Jeu.Tests.Agents;

/// <summary>
/// Lot 51 « le ballon dévié par un corps » (R272 « le gardien dévie de la main » et R273 « le défenseur en course est un corps qui bouge » : LeLot51.cs). Pas de fichier de situation propre : les scènes
/// sont celles du dépôt, retouchées dans une copie des données, effacée aussitôt.
/// - « s155-revient » et « s155-repousse » (R204) : A10 tire à 23 m/s ; le gardien B1 arrête d'un contact franc (e petit) ou au bout des bras (e grand) ; R224 éteinte, les deux sont repoussés ;
/// - « s17 » (le tir contré de R55, avec R242) : B4, figé à 3 m du tireur, contre ; avec une vitesse initiale écrite à la main il est un corps en course ;
/// - « s23 » (le contrôle raté de R59) : le passeur est avancé de 30 m pour que B4, « libre », soit à 15 m de sa ligne de but (dans sa surface) ; le premier tirage de contrôle est imposé (raté).
/// Les directions attendues viennent des formules du modèle, calculées dans le test, pas d'un résultat de match. Aucun test ne porte sur un taux à atteindre.
/// </summary>
public class TestsDuLot51
{
    private sealed record Partie(List<LigneDuJournal> Lignes, SortedDictionary<long, PhotoDeLInstant> Photos, MoteurAgents Moteur)
    {
        public string Empreinte => ((Fin)Lignes[^1]).Empreinte;
        public Evenement[] Faits => Lignes.OfType<Evenement>().ToArray();
        public Evenement[] De(string genre) => Faits.Where(e => e.Genre == genre).OrderBy(e => e.Pas).ToArray();
        public Trame Trame(long pas) => Lignes.OfType<Trame>().Single(t => t.Pas == pas);
        public (double Vx, double Vy) VitesseDuBallon(long de) =>
            ((Trame(de + 1).Ballon.Position.X - Trame(de).Ballon.Position.X) / 10.0, (Trame(de + 1).Ballon.Position.Y - Trame(de).Ballon.Position.Y) / 10.0);
        public double Vitesse(long de) { (double vx, double vy) = VitesseDuBallon(de); return Math.Sqrt(vx * vx + vy * vy); }
        /// <summary>e de R204 (compteur hors journal, au millième), pour une scène à un seul arrêt.</summary>
        public double E => Moteur.CompteursDuLot15!.EnEntiers().Single(x => x.Cle == "arrets.somme_des_e").Valeur / 1000.0;
    }

    private static Partie Jouer(string situation, Action<MoteurAgents> moteur, Action<JsonObject>? changer = null, (double U, double Z)? tirages = null)
    {
        string racine = Depot.CopieDesDonnees();
        try
        {
            string chemin = Path.Combine(racine, "donnees", "situations", situation + ".json");
            JsonObject o = JsonNode.Parse(File.ReadAllText(chemin))!.AsObject();
            changer?.Invoke(o);
            File.WriteAllText(chemin, o.ToJsonString());
            var donnees = new DonneesDuJeu(racine);
            var photos = new SortedDictionary<long, PhotoDeLInstant>();
            var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus, null, p => { photos[p.Pas] = p; return null!; }) { TiragesDuPremierControle = tirages };
            moteur(m);
            EntreeDuMatch entree = CommandeSituation.Entree(donnees, m, donnees.LireSituation(situation), 1);
            return new Partie(JournalDuMatch.Jouer(m, entree).Select(l => l.Ligne).ToList(), photos, m);
        }
        finally
        {
            try { Directory.Delete(racine, recursive: true); } catch (IOException) { }
        }
    }

    private static JsonObject Joueur(JsonObject situation, string equipe, int numero) =>
        situation["joueurs"]!.AsArray().Select(j => j!.AsObject()).Single(j => (string)j["equipe"]! == equipe && (int)j["numero"]! == numero);

    private static Action<JsonObject> Regler(params (string Nom, double Valeur)[] valeurs) => o =>
    {
        var r = new JsonObject();
        foreach ((string nom, double valeur) in valeurs) r[nom] = valeur;
        o["reglages"] = r;
    };

    private static (double X, double Y) Unite(double x, double y) { double n = Math.Sqrt(x * x + y * y); return (x / n, y / n); }

    private const double Marge = 1e-9;

    // ------------------------------------------------------------------ R272, la loi : la réflexion du tir sur une main inclinée

    [Theory(DisplayName = "R272, la loi (calcul de tête) : le tir (20 ; 0), le côté +1 : à 0 degré la main renvoie le ballon d'où il vient (−1 ; 0), à 45 degrés à angle droit (0 ; 1), à 60 degrés à 120 degrés du tir (0,5 ; √3/2) ; le côté −1 est le miroir ; un tir oblique de (10 ; 10) à 0 degré revient sur lui-même ; un tir immobile ne donne aucune direction (0 ; côté)")]
    [InlineData(20.0, 0.0, 1.0, 0.0, -1.0, 0.0)]
    [InlineData(20.0, 0.0, 1.0, 45.0, 0.0, 1.0)]
    [InlineData(20.0, 0.0, 1.0, 60.0, 0.5, 0.8660254037844386)]
    [InlineData(20.0, 0.0, -1.0, 60.0, 0.5, -0.8660254037844386)]
    [InlineData(-20.0, 0.0, 1.0, 45.0, 0.0, 1.0)]
    [InlineData(10.0, 10.0, 1.0, 0.0, -0.7071067811865476, -0.7071067811865476)]
    [InlineData(0.0, 0.0, -1.0, 30.0, 0.0, -1.0)]
    public void R272_LaLoi(double vx, double vy, double cote, double inclinaison, double attenduX, double attenduY)
    {
        (double x, double y) = PhysiqueDuPas.DirectionDeLArretDevie(vx, vy, cote, inclinaison);
        Assert.Equal(attenduX, x, 9);
        Assert.Equal(attenduY, y, 9);
    }

    [Fact(DisplayName = "R272, la loi : la direction est toujours un vecteur unité, du côté demandé pour un tir de face ; pour un tir (1 ; 0) elle vaut (−cos 2α ; cote × sin 2α) à chaque pas de 5 degrés de 0 à 90 (grille de 24 directions de tir × 19 inclinaisons × 2 côtés)")]
    public void R272_LaLoi_Grille()
    {
        foreach (double cote in new[] { 1.0, -1.0 })
            for (int a = 0; a <= 90; a += 5)
            {
                (double x, double y) = PhysiqueDuPas.DirectionDeLArretDevie(1.0, 0.0, cote, a);
                double deux = 2.0 * a * Math.PI / 180.0;
                Assert.Equal(-Math.Cos(deux), x, 9);
                Assert.Equal(cote * Math.Sin(deux), y, 9);
                for (int d = 0; d < 24; d++)
                {
                    (double ux, double uy) = PhysiqueDuPas.DirectionDeLArretDevie(20.0 * Math.Cos(d * Math.PI / 12.0), 20.0 * Math.Sin(d * Math.PI / 12.0), cote, a);
                    Assert.Equal(1.0, ux * ux + uy * uy, 9);
                }
            }
    }

    // ------------------------------------------------------------------ R272, les arrêts de S155

    /// <summary>La direction du ballon après l'arrêt, lue sur la photo du pas de l'arrêt, et celle du tir, lue sur la photo du pas d'avant (le ballon en vol).</summary>
    private static ((double X, double Y) Tir, (double X, double Y) Apres, long Pas) DirectionsDeLArret(Partie p)
    {
        Evenement arret = Assert.Single(p.De("arret"));
        BallonVu avant = p.Photos[arret.Pas - 1].Ballon, apres = p.Photos[arret.Pas].Ballon;
        return (Unite(avant.Vx, avant.Vy), Unite(apres.Vx, apres.Vy), arret.Pas);
    }

    [Fact(DisplayName = "R272, S155 « revient » (contact franc, e < 0,5) et « repousse » (au bout des bras, e > 0,5), R224 éteinte : éteinte, le ballon est visé vers le côté de la ligne de but (R204) ; allumée avec 60 degrés, il part dans la direction que donne la loi pour l'e de l'arrêt (celui de « revient » revient vers le terrain), avec la même vitesse (arret.part_vitesse), au même pas")]
    public void R272_ArretsDeS155()
    {
        foreach (string scene in new[] { "s155-revient", "s155-repousse" })
        {
            Partie eteinte = Jouer(scene, m => { });
            Partie allumee = Jouer(scene, m => m.AvecArretDevieParLaMain = true);
            Evenement a0 = Assert.Single(eteinte.De("arret")), a1 = Assert.Single(allumee.De("arret"));
            Assert.Equal(("repousse", "repousse", a0.Pas), (a0.Issue, a1.Issue, a1.Pas));
            double e = allumee.E;
            Assert.Equal(eteinte.E, e, 9);
            var (tir, apres, pas) = DirectionsDeLArret(allumee);
            // Le côté est celui du ballon par rapport au gardien : on essaie les deux et l'un des deux est la direction lue.
            (double px, double py) = PhysiqueDuPas.DirectionDeLArretDevie(tir.X, tir.Y, 1.0, 60.0 * e);
            (double mx, double my) = PhysiqueDuPas.DirectionDeLArretDevie(tir.X, tir.Y, -1.0, 60.0 * e);
            bool plus = Math.Abs(apres.X - px) < 2e-3 && Math.Abs(apres.Y - py) < 2e-3, moins = Math.Abs(apres.X - mx) < 2e-3 && Math.Abs(apres.Y - my) < 2e-3;
            Assert.True(plus || moins, $"{scene} : e {e}, lu ({apres.X:0.0000} ; {apres.Y:0.0000}), attendu ({px:0.0000} ; {py:0.0000}) ou ({mx:0.0000} ; {my:0.0000})");
            // Même vitesse que sans la règle : R272 ne change que la direction.
            BallonVu v0 = eteinte.Photos[pas].Ballon, v1 = allumee.Photos[pas].Ballon;
            Assert.Equal(Math.Sqrt(v0.Vx * v0.Vx + v0.Vy * v0.Vy), Math.Sqrt(v1.Vx * v1.Vx + v1.Vy * v1.Vy), 9);
            Assert.DoesNotContain(allumee.Faits, f => f.Genre == "but");
            if (e < 0.5) Assert.True(allumee.Photos[pas].Ballon.Vx < 0.0, "près du corps, le ballon revient vers le terrain (A attaque vers les x positifs : la ligne de B est du côté des Vx positifs)");
            Assert.NotEqual(eteinte.Empreinte, allumee.Empreinte);
        }
    }

    [Fact(DisplayName = "R272, la garde du poteau : avec une main inclinée jusqu'à 90 degrés, le ballon du bout du plongeon (S155 « repousse ») est renvoyé vers la ligne de but, dans le cadre ; il n'y entre jamais (aucun but), il est visé hors du cadre comme R204, 5, et sort derrière la ligne")]
    public void R272_GardeDuPoteau()
    {
        Partie p = Jouer("s155-repousse", m => m.AvecArretDevieParLaMain = true, Regler(("arret.angle_main_max", 90.0)));
        Assert.True(p.E > 0.5, $"e vaut {p.E}");
        Assert.Equal("repousse", Assert.Single(p.De("arret")).Issue);
        Assert.DoesNotContain(p.Faits, f => f.Genre == "but");
        Evenement sortie = p.De("ballon_mort").First(e => e.Issue == "sortie_de_but");
        Assert.True(Math.Abs(sortie.Position!.Value.Y / 100.0) >= 3.66, $"le ballon franchit la ligne à y = {sortie.Position!.Value.Y / 100.0}");
    }

    [Fact(DisplayName = "R272, le réglage à 0 degré : la main reste face au tir, tout ballon repoussé revient d'où il vient (S155 « repousse » : Vx négatif, le ballon revient vers le terrain)")]
    public void R272_ReglageNul()
    {
        Partie p = Jouer("s155-repousse", m => m.AvecArretDevieParLaMain = true, Regler(("arret.angle_main_max", 0.0)));
        var (tir, apres, _) = DirectionsDeLArret(p);
        Assert.Equal(-tir.X, apres.X, 6);
        Assert.Equal(-tir.Y, apres.Y, 6);
    }

    // ------------------------------------------------------------------ R273, la loi : la collision avec un corps qui bouge

    [Theory(DisplayName = "R273, la loi (calcul de tête) : e = 0,5, le corps à l'origine, le ballon à sa gauche (n = (−1 ; 0)) : ballon (10 ; 0), corps immobile → (−5 ; 0) (la loi de R242) ; corps qui s'éloigne à (4 ; 0) → (1 ; 0) ; ballon (−3 ; 0) qui s'éloigne déjà → inchangé ; corps qui court vers lui à (−8 ; 0), ballon (−3 ; 0) → (−10,5 ; 0)")]
    [InlineData(10.0, 0.0, 0.0, 0.0, -5.0, 0.0)]
    [InlineData(10.0, 0.0, 4.0, 0.0, 1.0, 0.0)]
    [InlineData(-3.0, 0.0, 0.0, 0.0, -3.0, 0.0)]
    [InlineData(-3.0, 0.0, -8.0, 0.0, -10.5, 0.0)]
    public void R273_LaLoi(double vx, double vy, double wx, double wy, double attenduX, double attenduY)
    {
        (double x, double y) = PhysiqueDuPas.VitesseApresUnCorpsEnMouvement(vx, vy, wx, wy, -1.0, 0.0, 0.5);
        Assert.Equal(attenduX, x, 9);
        Assert.Equal(attenduY, y, 9);
    }

    [Fact(DisplayName = "R273, la loi : un corps immobile redonne exactement la loi de R242 pour toute direction du ballon, toute normale et tout e (grille de 24 × 24 × 6) ; la vitesse après ne dépasse jamais |v| + |w| (grille avec un corps de 0 à 8 m/s) ; une normale nulle renvoie le ballon relativement au corps à −e fois sa vitesse relative")]
    public void R273_LaLoi_Grille()
    {
        foreach (double e in new[] { 0.0, 0.2, 0.5, 0.8, 0.95, 1.0 })
            for (int a = 0; a < 24; a++)
                for (int b = 0; b < 24; b++)
                {
                    double vx = 20.0 * Math.Cos(a * Math.PI / 12.0), vy = 20.0 * Math.Sin(a * Math.PI / 12.0), nx = Math.Cos(b * Math.PI / 12.0), ny = Math.Sin(b * Math.PI / 12.0);
                    Assert.Equal(PhysiqueDuPas.VitesseApresLeCorps(vx, vy, nx, ny, e), PhysiqueDuPas.VitesseApresUnCorpsEnMouvement(vx, vy, 0.0, 0.0, nx, ny, e));
                    foreach (double w in new[] { 2.0, 5.0, 8.0 })
                        for (int c = 0; c < 8; c++)
                        {
                            double wx = w * Math.Cos(c * Math.PI / 4.0), wy = w * Math.Sin(c * Math.PI / 4.0);
                            (double x, double y) = PhysiqueDuPas.VitesseApresUnCorpsEnMouvement(vx, vy, wx, wy, nx, ny, e);
                            Assert.True(Math.Sqrt(x * x + y * y) <= 20.0 + w + Marge, $"e {e}, ballon {a}, normale {b}, corps {w} m/s direction {c}");
                        }
                }
        (double rx, double ry) = PhysiqueDuPas.VitesseApresUnCorpsEnMouvement(12.0, -6.0, 2.0, 2.0, 0.0, 0.0, 0.5);
        Assert.Equal(2.0 - 0.5 * 10.0, rx, 9);
        Assert.Equal(2.0 - 0.5 * -8.0, ry, 9);
    }

    // ------------------------------------------------------------------ R273, le tir contré (S17 avec R242)

    /// <summary>S17 : B4 posé avec la vitesse initiale (vx ; 0) (écrite à la main dans la scène : il court vers sa ligne de but, du côté des x positifs de A).</summary>
    private static Action<JsonObject> ContreurEnCourse(double vx) => o => Joueur(o, "B", 4)["vitesse"] = new JsonArray(vx, 0.0);

    [Fact(DisplayName = "R273, le tir contré (S17, R242 allumée) : B4 immobile, la règle ne change rien (même match) ; B4 qui recule vers sa ligne de but à 3 m/s, la vitesse du ballon est celle de la loi du corps en mouvement (calculée dans le test avec la vitesse de B4 lue sur les trames) : le ballon repart plus vers la ligne de but que s'il était immobile")]
    public void R273_TirContre()
    {
        Partie immobile = Jouer("s17", m => m.AvecBallonContreDevie = true);
        Assert.Equal(immobile.Empreinte, Jouer("s17", m => { m.AvecBallonContreDevie = true; m.AvecCorpsEnMouvement = true; }).Empreinte);

        Partie sans = Jouer("s17", m => m.AvecBallonContreDevie = true, ContreurEnCourse(3.0));
        Partie avec = Jouer("s17", m => { m.AvecBallonContreDevie = true; m.AvecCorpsEnMouvement = true; }, ContreurEnCourse(3.0));
        Evenement tir = Assert.Single(avec.De("tir"));
        Assert.Equal("contre", tir.Issue);
        long pas = tir.ChampPropre("pas_fin")!.EnEntier();
        // B4 court dans les deux parties ; sa vitesse au pas du contact est lue sur les trames de la partie sans la règle (la règle ne change que le ballon après le contact).
        double wx = (sans.Trame(pas).JoueursB.Single(j => j.Numero == 4).Position.X - sans.Trame(pas - 1).JoueursB.Single(j => j.Numero == 4).Position.X) / 10.0;
        Assert.True(wx > 1.0, $"B4 court vers sa ligne de but : {wx:0.00} m/s");
        (double sx, double sy) = sans.VitesseDuBallon(pas + 1);
        (double ax, double ay) = avec.VitesseDuBallon(pas + 1);
        Assert.True(ax > sx, $"le ballon repart plus vers la ligne de but avec la règle : {ax:0.00} contre {sx:0.00}");
        Assert.NotEqual(sans.Empreinte, avec.Empreinte);
    }

    // ------------------------------------------------------------------ R273, le contrôle raté (S23 avancée dans la surface de B)

    /// <summary>S23 : le passeur A7 est en (80 ; 0) et vise (92 ; 0) (CENTRER ou PASSER au sol vers A10 posté en (92 ; 25)) ; B4, libre en (90 ; 0,1), joue le ballon : il est à 15 m de sa ligne de but. « dx » : de combien tout est avancé ou reculé.</summary>
    private static Action<JsonObject> BallonSurB4(string genre, double dx = 0.0) => o =>
    {
        JsonObject a7 = Joueur(o, "A", 7), a10 = Joueur(o, "A", 10), b4 = Joueur(o, "B", 4);
        a7["position"] = new JsonArray(80.0 + dx, 0.0);
        if (genre == "CENTRER") a7["geste"] = JsonNode.Parse($"{{\"nom\":\"CENTRER\",\"parametres\":{{\"point_vise\":[{92 + dx},0]}},\"erreur\":\"sans_erreur\",\"tirages\":null}}");
        else a7["geste"] = JsonNode.Parse($"{{\"nom\":\"PASSER\",\"parametres\":{{\"point_vise\":[{92 + dx},0],\"partenaire\":10,\"trajectoire\":\"sol\",\"vitesse\":15}},\"erreur\":\"sans_erreur\",\"tirages\":null}}");
        a10["statut"] = "fige";
        a10["position"] = new JsonArray(70.0 + dx, 25.0);
        b4["statut"] = "libre";
        b4["geste"] = null;
        b4["position"] = new JsonArray(90.0 + dx, 0.1);
    };

    [Fact(DisplayName = "R273, le contrôle raté d'une passe dans la surface (S23 avancée, B4 à 15 m de sa ligne) : éteinte, le ballon repart à 0,30 de sa vitesse (R59) ; allumée, il repart par la collision avec B4, avec la vitesse de la loi du corps en mouvement (B4 court vers le ballon : sa vitesse et la normale ballon − B4 sont lues sur les trames) ; un centre : R242 + R273 donne un autre ballon que R242 seule (B4 court)")]
    public void R273_ControleRate_Passe()
    {
        (double, double) tirages = (0.999, 1.0);
        Partie eteinte = Jouer("s23", m => { }, BallonSurB4("PASSER"), tirages);
        Evenement controle = eteinte.De("controle").First(e => e.Joueur == 4);
        Assert.Equal(("rate", "B"), (controle.Issue, controle.Equipe));
        double vitesse = controle.ChampPropre("vitesse")!.EnReel();
        Assert.InRange(eteinte.Vitesse(controle.Pas), 0.28 * vitesse, 0.32 * vitesse);

        Partie allumee = Jouer("s23", m => m.AvecCorpsEnMouvement = true, BallonSurB4("PASSER"), tirages);
        Evenement c = allumee.De("controle").First(e => e.Joueur == 4);
        Assert.Equal(controle.Pas, c.Pas);
        Trame t = allumee.Trame(c.Pas);
        PointCm b4 = t.JoueursB.Single(j => j.Numero == 4).Position;
        // Le ballon arrive le long de l'axe, vers les x croissants ; B4 court vers lui : sa vitesse est lue sur les trames (écart des positions des pas c − 1 et c, × 10) et la normale va de B4 au point du contact.
        PointCm b4Avant = allumee.Trame(c.Pas - 1).JoueursB.Single(j => j.Numero == 4).Position;
        double wx = (b4.X - b4Avant.X) / 100.0 * 10.0, wy = (b4.Y - b4Avant.Y) / 100.0 * 10.0;
        double nx = (t.Ballon.Position.X - b4.X) / 100.0, ny = (t.Ballon.Position.Y - b4.Y) / 100.0;
        (double ex, double ey) = PhysiqueDuPas.VitesseApresUnCorpsEnMouvement(vitesse, 0.0, wx, wy, nx, ny, 0.5);
        (double ix, double iy) = PhysiqueDuPas.VitesseApresLeCorps(vitesse, 0.0, nx, ny, 0.5);
        (double vx, double vy) = allumee.VitesseDuBallon(c.Pas);
        Assert.True(Math.Sqrt(wx * wx + wy * wy) > 1.0, $"B4 court vers le ballon : {wx:0.00} ; {wy:0.00} m/s");
        Assert.True(Math.Abs(vx - ex) < 0.1 * Math.Sqrt(ex * ex + ey * ey) && Math.Abs(vy - ey) < 0.1 * Math.Sqrt(ex * ex + ey * ey),
            $"lu ({vx:0.00} ; {vy:0.00}), formule du corps en mouvement ({ex:0.00} ; {ey:0.00}), vitesse du contact {vitesse:0.00}, corps ({wx:0.00} ; {wy:0.00})");
        Assert.True(Math.Abs(ex - ix) + Math.Abs(ey - iy) > 1.0, "le corps en mouvement ne donne pas la loi du corps immobile");
        Assert.True(Math.Sqrt(vx * vx + vy * vy) > 0.4 * vitesse, "la passe déviée garde plus que le 0,3 d'un contrôle raté");
        Assert.NotEqual(eteinte.Empreinte, allumee.Empreinte);

        Partie centre242 = Jouer("s23", m => m.AvecBallonContreDevie = true, BallonSurB4("CENTRER"), tirages);
        Partie centre273 = Jouer("s23", m => { m.AvecBallonContreDevie = true; m.AvecCorpsEnMouvement = true; }, BallonSurB4("CENTRER"), tirages);
        Assert.Equal("rate", centre242.De("controle").First(e => e.Joueur == 4).Issue);
        Assert.NotEqual(centre242.Empreinte, centre273.Empreinte);
    }

    [Fact(DisplayName = "R273, hors de la surface : S23 telle qu'elle est (B4 en (60 ; 0,1), à 45 m de sa ligne) donne le même match règle allumée ou non, la passe ratée garde le 0,30 de R59")]
    public void R273_HorsDeLaSurface()
    {
        (double, double) tirages = (0.999, 1.0);
        Action<JsonObject> loin = o =>
        {
            JsonObject a7 = Joueur(o, "A", 7), a10 = Joueur(o, "A", 10), b4 = Joueur(o, "B", 4);
            a7["geste"] = JsonNode.Parse("{\"nom\":\"PASSER\",\"parametres\":{\"point_vise\":[62,0],\"partenaire\":10,\"trajectoire\":\"sol\",\"vitesse\":15},\"erreur\":\"sans_erreur\",\"tirages\":null}");
            a10["statut"] = "fige";
            a10["position"] = new JsonArray(50.0, 25.0);
            b4["statut"] = "libre";
            b4["geste"] = null;
            b4["position"] = new JsonArray(60.0, 0.1);
        };
        Partie sans = Jouer("s23", m => { }, loin, tirages), avec = Jouer("s23", m => m.AvecCorpsEnMouvement = true, loin, tirages);
        Assert.Equal("rate", avec.De("controle").First(e => e.Joueur == 4).Issue);
        Assert.Equal(sans.Empreinte, avec.Empreinte);
    }

    // ------------------------------------------------------------------ l'interrupteur, les clés, le plan, les réglages

    [Fact(DisplayName = "Lot 51, les matchs : la graine 42 éteinte garde l'empreinte d'avant le lot (6adb.4c65.52ef), la 18 aussi (6902.564c.223a) ; la configuration F (46 lots, candidate-ensemble-2.txt) garde ebe4.e6ed.25ba à la graine 1 ; R272 et R273 allumées au-dessus de F la changent")]
    public void InterrupteurMatchs()
    {
        string Match(long graine, string[]? lots = null, bool r272 = false, bool r273 = false)
        {
            PreparationDuMatch preparation = PreparationDuMatch.Preparer(Depot.Racine, null, null);
            var moteur = (MoteurAgents)preparation.Moteur;
            if (lots != null) Interrupteurs.Appliquer(moteur, lots);
            moteur.AvecArretDevieParLaMain = r272;
            moteur.AvecCorpsEnMouvement = r273;
            return ((Fin)JournalDuMatch.Jouer(moteur, preparation.Entree(graine, true)).Select(l => l.Ligne).Last()).Empreinte;
        }
        string[] f = File.ReadAllText(Path.Combine(Depot.Racine, "..", "qualite", "balayage", "2026-12-23", "candidate-ensemble-2.txt")).Trim().Split(',');
        Assert.Equal(46, f.Length);
        Assert.Equal("6adb.4c65.52ef", Match(42));
        Assert.Equal("6902.564c.223a", Match(18));
        Assert.Equal("ebe4.e6ed.25ba", Match(1, f));
        Assert.Equal("f3fb.e2d6.09f5", Match(1, f, r272: true));
        Assert.Equal("584f.f463.5a88", Match(1, f, r273: true));
        Assert.Equal("a541.2269.c79a", Match(1, f, r272: true, r273: true));
    }

    [Fact(DisplayName = "Lot 51, les clés « r272-arret-devie-par-la-main » et « r273-corps-en-mouvement » allument chacune son interrupteur seul ; le plan « lot-51 » a quatre configurations (F, F + R272, F + R273, F + les deux) sur 46 lots ; le réglage est lu, dans le fichier, à 60 degrés")]
    public void Cles_Plan_Reglage()
    {
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Assert.False(m.AvecArretDevieParLaMain);
        Assert.False(m.AvecCorpsEnMouvement);
        Interrupteurs.Appliquer(m, new[] { "r272-arret-devie-par-la-main" });
        Assert.True(m.AvecArretDevieParLaMain);
        Assert.False(m.AvecCorpsEnMouvement);
        var n = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Interrupteurs.Appliquer(n, new[] { "r273-corps-en-mouvement" });
        Assert.False(n.AvecArretDevieParLaMain);
        Assert.True(n.AvecCorpsEnMouvement);
        Assert.False(n.AvecLeDribbleSEngage);
        Assert.Contains("lot-51", Plans.Noms);
        Assert.Equal(new InterrupteursDuLot51(false, false), InterrupteursDuLot51.Eteints);
        Assert.Equal(new[] { "arret.angle_main_max" }, InterrupteursDuLot51.ReglagesLusParLaPhysique);
        Assert.All(InterrupteursDuLot51.ReglagesLusParLaPhysique, nom => Assert.Contains(nom, NomsDesReglages.Tous));
        var donnees = new DonneesDuJeu(Depot.Racine);
        Assert.Equal(60.0, new LecteurDeReglages(CommandeSituation.Entree(donnees, new MoteurAgents(Moteurs.ReglagesTactiquesNonLus), donnees.LireSituation("s155"), 1).ReglagesMoteur).Demander("arret.angle_main_max"));
    }

    [Theory(DisplayName = "Lot 51, le réglage : une inclinaison négative ou au-dessus de 90 degrés arrête le match avant de jouer, en français, en nommant la clé et le fichier")]
    [InlineData(-1.0)]
    [InlineData(91.0)]
    public void ReglageRefuse(double valeur)
    {
        ErreurDEntree e = Assert.Throws<ErreurDEntree>(() => Jouer("s155-revient", m => { }, Regler(("arret.angle_main_max", valeur))));
        Assert.Contains("arret.angle_main_max", e.Message);
        Assert.Contains("donnees/reglages/agents.json", e.Message);
    }
}
