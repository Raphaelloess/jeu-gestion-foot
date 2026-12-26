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
/// Lot 33 « le ballon contré garde sa vitesse et sa direction déviée » (R242 : LeBallonContre.cs). Pas de fichier de situation propre : les
/// scènes sont celles du dépôt, retouchées dans une copie des données.
/// - « s17 » (le tir contré de R55) : A10 tire sans erreur, B4, figé à 3 m sur la trajectoire, contre au pas 2 ; B4 décalé de 0,45 m sur le côté
///   n'est plus de face : le ballon effleure son cercle de 0,5 m ;
/// - « s23 » (le contrôle raté de R59) : A7 centre au pas 1 vers (62 ; 0), A10 est mis hors du chemin, B4 est « libre » en (60 ; 0,1) : il joue le
///   ballon (ligne « controle », nature « interception ») ; le premier tirage de contrôle est imposé (U = 0,999 : raté ; z = +1).
/// Les mesures se lisent sur les trames : un pas dure un dixième de seconde, la vitesse du ballon est l'écart de position entre deux trames × 10.
/// Les vitesses attendues viennent de la formule du modèle (collision, restitution seule), calculée dans le test, pas d'un résultat de match.
/// </summary>
public class TestsDuLot33
{
    private sealed record Partie(List<LigneDuJournal> Lignes)
    {
        public string Empreinte => ((Fin)Lignes[^1]).Empreinte;
        public Evenement[] De(string genre) => Lignes.OfType<Evenement>().Where(e => e.Genre == genre).OrderBy(e => e.Pas).ToArray();
        public Trame Trame(long pas) => Lignes.OfType<Trame>().Single(t => t.Pas == pas);
        public (double Vx, double Vy) VitesseDuBallon(long de) =>
            ((Trame(de + 1).Ballon.Position.X - Trame(de).Ballon.Position.X) / 10.0, (Trame(de + 1).Ballon.Position.Y - Trame(de).Ballon.Position.Y) / 10.0);
        public double Vitesse(long de) { (double vx, double vy) = VitesseDuBallon(de); return Math.Sqrt(vx * vx + vy * vy); }
    }

    private static Partie Jouer(string situation, bool r242, Action<JsonObject> changer, bool r217 = false, (double U, double Z)? tirages = null)
    {
        string racine = Depot.CopieDesDonnees();
        try
        {
            string chemin = Path.Combine(racine, "donnees", "situations", situation + ".json");
            JsonObject o = JsonNode.Parse(File.ReadAllText(chemin))!.AsObject();
            changer(o);
            File.WriteAllText(chemin, o.ToJsonString());
            var donnees = new DonneesDuJeu(racine);
            var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus) { AvecBallonContreDevie = r242, AvecTirDevie = r217, TiragesDuPremierControle = tirages };
            EntreeDuMatch entree = CommandeSituation.Entree(donnees, m, donnees.LireSituation(situation), 1);
            return new Partie(JournalDuMatch.Jouer(m, entree).Select(l => l.Ligne).ToList());
        }
        finally
        {
            try { Directory.Delete(racine, recursive: true); } catch (IOException) { }
        }
    }

    private static JsonObject Joueur(JsonObject situation, string equipe, int numero) =>
        situation["joueurs"]!.AsArray().Select(j => j!.AsObject()).Single(j => (string)j["equipe"]! == equipe && (int)j["numero"]! == numero);

    private static void Regler(JsonObject situation, params (string Nom, double Valeur)[] valeurs)
    {
        var r = new JsonObject();
        foreach ((string nom, double valeur) in valeurs) r[nom] = valeur;
        situation["reglages"] = r;
    }

    /// <summary>S17 : B4 décalé de « decalage » mètres sur le côté de sa place ; « e » : « ballon_contre.restitution » (le réglage du fichier si nul).</summary>
    private static Action<JsonObject> TirContre(double decalage, double? e = null) => o =>
    {
        JsonArray p = Joueur(o, "B", 4)["position"]!.AsArray();
        Joueur(o, "B", 4)["position"] = new JsonArray((double)p[0]!, (double)p[1]! + decalage);
        if (e is double valeur) Regler(o, ("ballon_contre.restitution", valeur));
    };

    /// <summary>S23 : A7 centre vers (62 ; 0) ; A10 est écarté ; B4, libre en (60 ; 0,1), joue le ballon. « genre » : « CENTRER » ou « PASSER » (au sol, vers A10).</summary>
    private static Action<JsonObject> CentreJoueParB4(bool adversaire = true, string genre = "CENTRER") => o =>
    {
        JsonObject a7 = Joueur(o, "A", 7), a10 = Joueur(o, "A", 10), b4 = Joueur(o, "B", 4);
        if (genre == "CENTRER") a7["geste"] = JsonNode.Parse("{\"nom\":\"CENTRER\",\"parametres\":{\"point_vise\":[62,0]},\"erreur\":\"sans_erreur\",\"tirages\":null}");
        else a7["geste"] = JsonNode.Parse("{\"nom\":\"PASSER\",\"parametres\":{\"point_vise\":[62,0],\"partenaire\":10,\"trajectoire\":\"sol\",\"vitesse\":15},\"erreur\":\"sans_erreur\",\"tirages\":null}");
        if (adversaire)
        {
            a10["statut"] = "fige";
            a10["position"] = new JsonArray(50.0, 25.0);
            b4["statut"] = "libre";
            b4["geste"] = null;
            b4["position"] = new JsonArray(60.0, 0.1);
        }
    };

    private const double Marge = 1e-9;

    // ------------------------------------------------------------------ le modèle : la collision, restitution seule

    [Theory(DisplayName = "R242, le modèle : v' = v − (1 + e)(v·n)n si le ballon va vers le corps ; de face à e = 0,5, il repart à moitié de sa vitesse en sens inverse ; e = 0 : il colle (part normale nulle) ; e = 1 : il rebondit sans perte")]
    [InlineData(-20.0, 0.0, 1.0, 0.0, 0.5, 10.0, 0.0)]
    [InlineData(-20.0, 0.0, 1.0, 0.0, 0.0, 0.0, 0.0)]
    [InlineData(-20.0, 0.0, 1.0, 0.0, 1.0, 20.0, 0.0)]
    [InlineData(-20.0, 0.0, 3.0, 0.0, 0.5, 10.0, 0.0)]
    public void LeModele_DeFace(double vx, double vy, double nx, double ny, double e, double attenduX, double attenduY)
    {
        (double x, double y) = PhysiqueDuPas.VitesseApresLeCorps(vx, vy, nx, ny, e);
        Assert.Equal(attenduX, x, 9);
        Assert.Equal(attenduY, y, 9);
    }

    [Fact(DisplayName = "R242, le modèle : un ballon oblique garde sa part tangente et rend la moitié de sa part normale ; (−10 ; −10) contre une paroi de normale (0 ; 1) à e = 0,5 repart à (−10 ; +5)")]
    public void LeModele_Oblique()
    {
        (double x, double y) = PhysiqueDuPas.VitesseApresLeCorps(-10.0, -10.0, 0.0, 1.0, 0.5);
        Assert.Equal(-10.0, x, 9);
        Assert.Equal(5.0, y, 9);
    }

    [Fact(DisplayName = "R242, le modèle : un ballon qui s'éloigne déjà du corps (v·n ≥ 0), ou qui le frôle (v·n = 0), garde sa vitesse ; une normale nulle renvoie le ballon sur lui-même, à −e fois sa vitesse")]
    public void LeModele_SEloigneOuNormaleNulle()
    {
        Assert.Equal((12.0, -3.0), PhysiqueDuPas.VitesseApresLeCorps(12.0, -3.0, 1.0, 0.0, 0.5));
        Assert.Equal((0.0, 7.0), PhysiqueDuPas.VitesseApresLeCorps(0.0, 7.0, 1.0, 0.0, 0.5));
        Assert.Equal((-6.0, 3.0), PhysiqueDuPas.VitesseApresLeCorps(12.0, -6.0, 0.0, 0.0, 0.5));
    }

    [Fact(DisplayName = "R242, le modèle : la vitesse ne peut que baisser (|v'| ≤ |v|) pour toute direction du ballon, de la normale et tout e de 0 à 1 (grille de 24 directions × 24 normales × 6 coefficients)")]
    public void LeModele_LEnergieNeMontePas()
    {
        foreach (double e in new[] { 0.0, 0.2, 0.5, 0.8, 0.95, 1.0 })
            for (int a = 0; a < 24; a++)
                for (int b = 0; b < 24; b++)
                {
                    double ang = a * Math.PI / 12.0, bng = b * Math.PI / 12.0;
                    double vx = 20.0 * Math.Cos(ang), vy = 20.0 * Math.Sin(ang);
                    (double x, double y) = PhysiqueDuPas.VitesseApresLeCorps(vx, vy, Math.Cos(bng), Math.Sin(bng), e);
                    Assert.True(x * x + y * y <= vx * vx + vy * vy + Marge, $"e {e}, ballon {a}, normale {b}");
                }
    }

    // ------------------------------------------------------------------ le tir contré

    [Fact(DisplayName = "R242, le tir contré (S17) : éteinte, le ballon est posé à l'arrêt à 3 m de B4 (R55) ; allumée, il repart au pas qui suit le contact, à la moitié de la vitesse qu'il avait, et en sens inverse (vers le tireur)")]
    public void TirContre_DeFace()
    {
        Partie eteinte = Jouer("s17", false, TirContre(0.0));
        Assert.Equal(0.0, eteinte.Vitesse(3), 9);
        Assert.Equal(eteinte.Trame(2).Ballon.Position, eteinte.Trame(5).Ballon.Position);

        Partie allumee = Jouer("s17", true, TirContre(0.0));
        Evenement tir = Assert.Single(allumee.De("tir"));
        Assert.Equal(("contre", 2L), (tir.Issue, tir.ChampPropre("pas_fin")!.EnEntier()));
        Assert.True(allumee.VitesseDuBallon(3).Vx < 0.0, "le ballon revient vers le tireur (x décroît)");
        Assert.True(allumee.Vitesse(3) > 5.0);
        Assert.NotEqual(eteinte.Empreinte, allumee.Empreinte);

        // La restitution est un réglage : à 1 la vitesse de retour double, à 0 le ballon colle.
        double v05 = allumee.Vitesse(3);
        double v10 = Jouer("s17", true, TirContre(0.0, 1.0)).Vitesse(3);
        Assert.Equal(2.0, v10 / v05, 1);
        Assert.InRange(Jouer("s17", true, TirContre(0.0, 0.0)).Vitesse(3), 0.0, 0.2);
    }

    [Fact(DisplayName = "R242, le tir contré (S17) : B4 décalé de 0,45 m, le tir n'effleure que le bord de son cercle de 0,5 m ; le ballon garde sa direction vers l'avant (x croît) et plus de vitesse qu'un tir de face ; il est dévié sur le côté")]
    public void TirContre_Effleure()
    {
        Partie deFace = Jouer("s17", true, TirContre(0.0));
        Partie effleure = Jouer("s17", true, TirContre(0.45));
        Assert.Equal("contre", Assert.Single(effleure.De("tir")).Issue);
        (double vx, double vy) = effleure.VitesseDuBallon(3);
        Assert.True(vx > 0.0, "le ballon continue vers l'avant");
        Assert.True(Math.Abs(vy) > 3.0, "il change de direction (écart de côté)");
        Assert.True(effleure.Vitesse(3) > 1.5 * deFace.Vitesse(3), $"effleuré {effleure.Vitesse(3):0.0} m/s contre de face {deFace.Vitesse(3):0.0} m/s");
    }

    [Fact(DisplayName = "R242 et R217 (lot 16) : les deux allumées, R242 gouverne (même match que R242 seule) ; R217 seule garde son modèle, éteinte R242 : le tir de face de S17 est dévié par R217 comme avant (vitesse différente de R242)")]
    public void R242_GouverneEtR217_ResteCeQuElleEtait()
    {
        // De face, les deux modèles rendent la moitié de la vitesse (« ballon.rebond » et la restitution valent 0,5) ; à l'effleurement, R217 ne garde que
        // 0,6 de la part tangente, R242 la garde toute : les matchs diffèrent.
        Partie les_deux = Jouer("s17", true, TirContre(0.45), r217: true);
        Assert.Equal(Jouer("s17", true, TirContre(0.45)).Empreinte, les_deux.Empreinte);
        Partie r217 = Jouer("s17", false, TirContre(0.45), r217: true);
        Assert.NotEqual(les_deux.Empreinte, r217.Empreinte);
        Assert.True(r217.Vitesse(3) > 1.0, "R217 seule fait repartir le ballon");
        Assert.True(les_deux.Vitesse(3) > r217.Vitesse(3), $"R242 garde la part tangente : {les_deux.Vitesse(3):0.0} m/s contre {r217.Vitesse(3):0.0} avec R217");
    }

    [Fact(DisplayName = "R242, le tir qui s'éloigne : B4 posé à 0,3 m derrière le tireur (le ballon part de son cercle en s'en éloignant) : éteinte, le tir est « contre » au pas de la frappe (R55) ; allumée, aucune collision, le tir n'est pas contré et le ballon file")]
    public void TirQuiSEloigne_NEstPasContre()
    {
        static Action<JsonObject> Derriere() => o => Joueur(o, "B", 4)["position"] = new JsonArray(88.7, -6.0);
        Partie eteinte = Jouer("s17", false, Derriere());
        Assert.Equal("contre", Assert.Single(eteinte.De("tir")).Issue);
        Partie allumee = Jouer("s17", true, Derriere());
        Evenement tir = Assert.Single(allumee.De("tir"));
        Assert.NotEqual("contre", tir.Issue);
        Assert.True(allumee.Vitesse(3) > 10.0, "le ballon file, il n'a rien touché");
    }

    // ------------------------------------------------------------------ le centre raté par l'adversaire

    [Fact(DisplayName = "R242, le centre raté par B4 (S23 retouchée) : éteinte, le ballon repart à 0,30 de sa vitesse (R59) ; allumée, il repart par la collision, à la vitesse que donne la formule avec la normale du contact (ballon − B4) et sa vitesse de 15 m/s")]
    public void Centre_RateParLAdversaire()
    {
        (double, double) tirages = (0.999, 1.0);
        Partie eteinte = Jouer("s23", false, CentreJoueParB4(), tirages: tirages);
        Evenement controle = eteinte.De("controle").First(e => e.Joueur == 4);
        Assert.Equal(("rate", "B"), (controle.Issue, controle.Equipe));
        Assert.Equal("contree", Assert.Single(eteinte.De("centre")).Issue);
        double vitesse = controle.ChampPropre("vitesse")!.EnReel();
        Assert.InRange(eteinte.Vitesse(controle.Pas), 0.28 * vitesse, 0.32 * vitesse);

        Partie allumee = Jouer("s23", true, CentreJoueParB4(), tirages: tirages);
        Evenement c = allumee.De("controle").First(e => e.Joueur == 4);
        Assert.Equal(controle.Pas, c.Pas);
        Trame t = allumee.Trame(c.Pas);
        PointCm b4 = t.JoueursB.Single(j => j.Numero == 4).Position;
        // Le ballon arrive le long de l'axe, vers les x croissants, à « vitesse » m/s ; la normale va de B4 au point du contact.
        (double ex, double ey) = PhysiqueDuPas.VitesseApresLeCorps(vitesse, 0.0, (t.Ballon.Position.X - b4.X) / 100.0, (t.Ballon.Position.Y - b4.Y) / 100.0, 0.5);
        (double vx, double vy) = allumee.VitesseDuBallon(c.Pas);
        Assert.InRange(Math.Sqrt(vx * vx + vy * vy), 0.95 * Math.Sqrt(ex * ex + ey * ey), 1.05 * Math.Sqrt(ex * ex + ey * ey));
        Assert.True(Math.Sqrt(vx * vx + vy * vy) > 0.6 * vitesse, "le centre dévié garde plus que le 0,3 d'un contrôle raté");
        Assert.NotEqual(eteinte.Empreinte, allumee.Empreinte);
    }

    [Fact(DisplayName = "R242, ce qu'elle ne touche pas : une passe au sol que B4 rate (même scène, geste PASSER) et un centre que son partenaire A10 rate (S23 telle quelle) donnent le même match, allumée ou non")]
    public void Centre_PasseEtPartenaire_Inchanges()
    {
        (double, double) tirages = (0.999, 1.0);
        Partie passe = Jouer("s23", false, CentreJoueParB4(genre: "PASSER"), tirages: tirages);
        Assert.Equal("rate", passe.De("controle").First(e => e.Joueur == 4).Issue);
        Assert.Equal(passe.Empreinte, Jouer("s23", true, CentreJoueParB4(genre: "PASSER"), tirages: tirages).Empreinte);

        Partie partenaire = Jouer("s23", false, o => Joueur(o, "A", 7)["geste"] = JsonNode.Parse("{\"nom\":\"CENTRER\",\"parametres\":{\"point_vise\":[60,0]},\"erreur\":\"sans_erreur\",\"tirages\":null}"));
        Assert.Equal("recue", Assert.Single(partenaire.De("centre")).Issue);
        Assert.Equal(partenaire.Empreinte, Jouer("s23", true, o => Joueur(o, "A", 7)["geste"] = JsonNode.Parse("{\"nom\":\"CENTRER\",\"parametres\":{\"point_vise\":[60,0]},\"erreur\":\"sans_erreur\",\"tirages\":null}")).Empreinte);
    }

    // ------------------------------------------------------------------ l'interrupteur et les réglages

    [Fact(DisplayName = "R242, l'interrupteur : éteint dans le moteur, éteint dans le jeu (même match de S17 que le moteur par défaut) ; la clé « r242-ballon-contre-devie » l'allume seul ; le plan « lot-33 » existe ; le réglage est lu et dans le fichier")]
    public void Interrupteur_Cle_Plan_Reglage()
    {
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Assert.False(m.AvecBallonContreDevie);
        Assert.False(m.AvecTirDevie);
        Interrupteurs.Appliquer(m, new[] { "r242-ballon-contre-devie" });
        Assert.True(m.AvecBallonContreDevie);
        Assert.False(m.AvecTirDevie);
        Assert.False(m.AvecRetenue);
        Assert.Contains("lot-33", Plans.Noms);
        Assert.Equal(new InterrupteursDuLot33(false), InterrupteursDuLot33.Eteints);
        Assert.Equal(new[] { "ballon_contre.restitution" }, InterrupteursDuLot33.ReglagesLusParLaPhysique);
        Assert.All(InterrupteursDuLot33.ReglagesLusParLaPhysique, nom => Assert.Contains(nom, NomsDesReglages.Tous));
        Assert.Equal(Jouer("s17", false, TirContre(0.0)).Empreinte, Jouer("s17", false, TirContre(0.0, 1.0)).Empreinte);
        var donnees = new DonneesDuJeu(Depot.Racine);
        Assert.Equal(0.5, new LecteurDeReglages(CommandeSituation.Entree(donnees, new MoteurAgents(Moteurs.ReglagesTactiquesNonLus), donnees.LireSituation("s17"), 1).ReglagesMoteur).Demander("ballon_contre.restitution"));
    }

    [Theory(DisplayName = "R242, le réglage : une restitution négative ou au-dessus de 1 arrête le match avant de jouer, en français, en nommant la clé et le fichier")]
    [InlineData(-0.1)]
    [InlineData(1.5)]
    public void ReglageRefuse(double valeur)
    {
        ErreurDEntree e = Assert.Throws<ErreurDEntree>(() => Jouer("s17", false, TirContre(0.0, valeur)));
        Assert.Contains("ballon_contre.restitution", e.Message);
        Assert.Contains("donnees/reglages/agents.json", e.Message);
    }
}
