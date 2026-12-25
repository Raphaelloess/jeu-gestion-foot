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
using Jeu.Noyau;
using Xunit;

namespace Jeu.Tests.Agents;

/// <summary>
/// Lot 25 « le dégagement de première et les tacles mesurés » (R227 : LeDegagementDePremiere.cs ; R228 :
/// LesTaclesMesures.cs). Le lot n'a ni fichier de situation ni clé « regles_allumees » : les interrupteurs s'allument par
/// le moteur, et les scènes sont celles du dépôt, retouchées dans une copie des données effacée aussitôt.
///
/// LA SCÈNE DE R227, montée sur « s58 » (repère de A, qui défend le but en u = 0 ; sa surface va de u = 0 à 16,5,
/// |v| ≤ 20,16) : B7, en (12 ; 27), centre À RAS DE TERRE et sans erreur vers Z = (9 ; 0) ; A4, posté en Z, va au-devant du
/// ballon et le contrôle du pied sur sa route, vers (9,6 ; 5,2) ; B9 est figé près de ce point ; A5 est posté loin, en
/// (4 ; −14). Le ballon roule de (12 ; 27) vers (9 ; 0) : sa direction est (−3 ; −27) / √738, « d'où il vient » est
/// (3 ; 27) / √738 = (0,1104 ; 0,9939).
/// LES SCÈNES DE R228 sont « s31 » (B4 tacle au pas 14 avec une chance estimée de 0,590) et « s32 » (crans 1 et 5).
///
/// D'OÙ VIENNENT LES NOMBRES : la géométrie se calcule de tête (le calcul est écrit dans le test) ; les scènes comparent la
/// même graine, règle allumée et éteinte. Aucun test ne porte sur un taux à atteindre.
/// </summary>
public class TestsDuLot25
{
    private sealed record Partie(List<LigneDuJournal> Lignes, SortedDictionary<long, PhotoDeLInstant> Photos)
    {
        public string Empreinte => ((Fin)Lignes[^1]).Empreinte;
        public Evenement[] De(string genre) => Lignes.OfType<Evenement>().Where(e => e.Genre == genre).OrderBy(e => e.Pas).ToArray();
        /// <summary>Le premier contrôle réussi de A4, ou rien.</summary>
        public Evenement? ControleDeA4 => De("controle").FirstOrDefault(e => e.Equipe == "A" && e.Joueur == 4 && e.Issue == "reussi");
        /// <summary>Le premier dégagement de A4, ou rien.</summary>
        public Evenement? DegagementDeA4 => De("degagement").FirstOrDefault(e => e.Equipe == "A" && e.Joueur == 4);
    }

    private static Partie Jouer(string situation, bool r227 = false, bool r228 = false, Action<JsonObject>? changer = null, long graine = 1)
    {
        string racine = changer == null ? Depot.Racine : Depot.CopieDesDonnees();
        try
        {
            if (changer != null)
            {
                string chemin = Path.Combine(racine, "donnees", "situations", situation + ".json");
                JsonObject o = JsonNode.Parse(File.ReadAllText(chemin))!.AsObject();
                changer(o);
                File.WriteAllText(chemin, o.ToJsonString());
            }
            var donnees = new DonneesDuJeu(racine);
            var photos = new SortedDictionary<long, PhotoDeLInstant>();
            var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus, null, p => { photos[p.Pas] = p; return null!; })
            {
                AvecDegagementDePremiere = r227, AvecTaclesMesures = r228,
            };
            EntreeDuMatch entree = CommandeSituation.Entree(donnees, m, donnees.LireSituation(situation), graine);
            return new Partie(JournalDuMatch.Jouer(m, entree).Select(l => l.Ligne).ToList(), photos);
        }
        finally
        {
            // Une copie des données par partie retouchée : effacée aussitôt (consigne : ne rien laisser dans /tmp).
            if (changer != null) try { Directory.Delete(racine, recursive: true); } catch (IOException) { }
        }
    }

    private static JsonObject JoueurDuFichier(JsonObject situation, string equipe, int numero) =>
        situation["joueurs"]!.AsArray().Select(j => j!.AsObject()).Single(j => (string)j["equipe"]! == equipe && (int)j["numero"]! == numero);

    /// <summary>
    /// La scène de R227 : tout est décalé de « recul » mètres vers le milieu du terrain (0 : dans la surface de A). B7 centre
    /// à ras de terre de (12 ; 27) vers Z = (9 ; 0) ; A4 posté en Z ; B9 figé en (b9u ; b9v) ; A5 posté loin.
    /// </summary>
    private static Action<JsonObject> Scene(double b9u, double b9v, double recul = 0.0) => o =>
    {
        JsonObject b7 = JoueurDuFichier(o, "B", 7);
        b7["position"] = new JsonArray(12 + recul, 27);
        b7["geste"]!["parametres"] = new JsonObject { ["point_vise"] = new JsonArray(9 + recul, 0), ["trajectoire"] = "sol" };
        JoueurDuFichier(o, "A", 4)["poste"] = new JsonArray(9 + recul, 0);
        JoueurDuFichier(o, "A", 5)["poste"] = new JsonArray(4 + recul, -14);
        JsonObject b9 = JoueurDuFichier(o, "B", 9);
        b9["statut"] = "fige";
        b9["poste"] = null;
        b9["position"] = new JsonArray(b9u + recul, b9v);
    };

    private static (double X, double Y) Point(Evenement e, string champ)
    {
        Valeur v = e.ChampPropre(champ)!;
        return (v.Elements[0].EnReel(), v.Elements[1].EnReel());
    }

    /// <summary>Le lieu d'une ligne du journal, en mètres (le journal l'écrit en centimètres entiers).</summary>
    private static (double X, double Y) Lieu(Evenement e) => (e.Position!.Value.X / 100.0, e.Position!.Value.Y / 100.0);

    private static void Proche(double attendu, double obtenu, double tolerance = 1e-9) => Assert.InRange(obtenu, attendu - tolerance, attendu + tolerance);

    // ------------------------------------------------------------------ R227 : les calculs de tête

    [Fact(DisplayName = "R227, 2, le ballon à dégager de première : un centre adverse, au sol ou en l'air ; tout ballon en l'air ; pas une passe au sol, pas un centre de son équipe au sol")]
    public void BallonADegager()
    {
        Assert.True(DecisionDesJoueurs.BallonADegagerDePremiere("centre", adverse: true, hauteur: 0.0));
        Assert.True(DecisionDesJoueurs.BallonADegagerDePremiere("centre", adverse: true, hauteur: 1.2));
        Assert.True(DecisionDesJoueurs.BallonADegagerDePremiere("passe", adverse: true, hauteur: 0.3));
        Assert.True(DecisionDesJoueurs.BallonADegagerDePremiere("degagement", adverse: false, hauteur: 2.0));
        Assert.True(DecisionDesJoueurs.BallonADegagerDePremiere(null, adverse: false, hauteur: 0.1));
        Assert.False(DecisionDesJoueurs.BallonADegagerDePremiere("passe", adverse: true, hauteur: 0.0));
        Assert.False(DecisionDesJoueurs.BallonADegagerDePremiere("centre", adverse: false, hauteur: 0.0));
        Assert.False(DecisionDesJoueurs.BallonADegagerDePremiere(null, adverse: true, hauteur: 0.0));
    }

    [Theory(DisplayName = "R227, la direction (calcul de tête, repère du défenseur : son but en u = 0) : d'où vient le ballon, ou sa route prolongée, du côté qui s'éloigne de l'adversaire ; jamais vers sa surface de but ; ballon tombé droit : la touche la plus proche")]
    // Défenseur en (10 ; 0), ballon venu avec la vitesse (−3 ; −4) (norme 5) : « d'où il vient » = (0,6 ; 0,8).
    // Adversaire en (10 ; −2), à l'opposé de l'arrivée du ballon : produit (0,6 ; 0,8)·(0 ; −2) = −1,6 < 0 : il repart d'où il vient.
    [InlineData(10.0, 0.0, -3.0, -4.0, 10.0, -2.0, 0.6, 0.8)]
    // Adversaire en (10 ; 2), du côté d'où vient le ballon : produit +1,6 > 0 : le ballon continue, (−0,6 ; −0,8). Il coupe la
    // ligne de but à v = 0 − 0,8 × 10 / 0,6 = −13,33 : plus de 9,16 m de l'axe, hors de la surface de but : gardé (corner).
    [InlineData(10.0, 0.0, -3.0, -4.0, 10.0, 2.0, -0.6, -0.8)]
    // Ballon venu avec (0 ; −5) : « d'où il vient » = (0 ; 1). Adversaire pile sur le côté, en (12 ; 0) : produit 0 × 2 + 1 × 0 = 0 :
    // égalité, d'où il vient.
    [InlineData(10.0, 0.0, 0.0, -5.0, 12.0, 0.0, 0.0, 1.0)]
    // Ballon venu avec (−4 ; −3) : continuer, (−0,8 ; −0,6), couperait la ligne de but à v = −0,6 × 10 / 0,8 = −7,5, dans la
    // surface de but (9,16) : même avec l'adversaire du côté de l'arrivée, il repart d'où il vient, (0,8 ; 0,6).
    [InlineData(10.0, 0.0, -4.0, -3.0, 11.0, 1.0, 0.8, 0.6)]
    // Ballon venu de derrière lui, avec (4 ; 3) : « d'où il vient » = (−0,8 ; −0,6), vers sa surface de but (v = −7,5) : il
    // le prolonge, (0,8 ; 0,6), même avec l'adversaire devant lui.
    [InlineData(10.0, 0.0, 4.0, 3.0, 12.0, 1.0, 0.8, 0.6)]
    // Ballon tombé droit (sans vitesse au sol) : la touche la plus proche ; dans l'axe, celle des v positifs.
    [InlineData(10.0, -5.0, 0.0, 0.0, 11.0, 0.0, 0.0, -1.0)]
    [InlineData(10.0, 5.0, 0.0, 0.0, 11.0, 0.0, 0.0, 1.0)]
    [InlineData(10.0, 0.0, 0.0, 0.0, 11.0, 0.0, 0.0, 1.0)]
    public void Direction(double u, double v, double wu, double wv, double au, double av, double du, double dv)
    {
        (double obtenuU, double obtenuV) = DecisionDesJoueurs.DirectionDuDegagementDePremiere(u, v, wu, wv, au, av);
        Proche(du, obtenuU, 1e-12);
        Proche(dv, obtenuV, 1e-12);
    }

    // ------------------------------------------------------------------ R227 : les scènes

    [Fact(DisplayName = "R227, pressé dans sa surface : éteinte, A4 contrôle le centre à ras de terre et garde le ballon ; allumée, même contrôle, puis au pas suivant il dégage d'où vient le ballon (B9 en (9,5 ; 2,5), à moins de 4 m, de l'autre côté), à 45 m, vers (3 ; 27) / √738")]
    public void DegageDOuVientLeBallon()
    {
        Action<JsonObject> scene = Scene(9.5, 2.5);
        Partie eteinte = Jouer("s58", changer: scene), allumee = Jouer("s58", r227: true, changer: scene);
        Evenement avant = eteinte.ControleDeA4!, controle = allumee.ControleDeA4!;
        // Le contrôle ne change pas : même pas, même lieu, dans la surface de A (x = u − 52,5 de −52,5 à −36).
        Assert.Equal(avant.Pas, controle.Pas);
        Assert.Equal(avant.Position, controle.Position);
        Assert.InRange(Lieu(controle).X, -52.5, -36.0);
        // Éteinte : A4 ne dégage pas au pas qui suit son contrôle. Allumée : il dégage à ce pas.
        Assert.DoesNotContain(eteinte.De("degagement"), e => e.Pas == avant.Pas + 1);
        Evenement degagement = allumee.DegagementDeA4!;
        Assert.Equal(controle.Pas + 1, degagement.Pas);
        // B9 est à 4 m ou moins de lui, à l'opposé de l'arrivée du ballon : le ballon repart d'où il vient.
        // Repère du terrain (A attaque vers les x croissants : x = u − 52,5, y = −v) : direction (3 ; −27) / √738.
        (double x, double y) = Point(degagement, "point_vise");
        double norme = Math.Sqrt(738.0);
        Proche(Lieu(degagement).X + 45.0 * 3.0 / norme, x, 0.02);
        Proche(Lieu(degagement).Y - 45.0 * 27.0 / norme, y, 0.02);
        Assert.Equal("lobee", degagement.ChampPropre("trajectoire")!.EnTexte());
        Assert.NotEqual(eteinte.Empreinte, allumee.Empreinte);
    }

    [Fact(DisplayName = "R227, l'adversaire du côté d'où vient le ballon : B9 en (12 ; 7), à 3 m ; A4 laisse filer le ballon dans sa course, vers (−3 ; −27) / √738 ; il sort en touche de l'autre côté")]
    public void ProlongeLaRouteDuBallon()
    {
        Partie allumee = Jouer("s58", r227: true, changer: Scene(12, 7));
        Evenement controle = allumee.ControleDeA4!, degagement = allumee.DegagementDeA4!;
        Assert.Equal(controle.Pas + 1, degagement.Pas);
        (double x, double y) = Point(degagement, "point_vise");
        double norme = Math.Sqrt(738.0);
        Proche(Lieu(degagement).X - 45.0 * 3.0 / norme, x, 0.02);
        Proche(Lieu(degagement).Y + 45.0 * 27.0 / norme, y, 0.02);
        // Le ballon sort : la ligne « ballon_mort » qui suit est une touche, du côté des y positifs (v négatifs), rendue à B.
        Assert.Equal("sortie", degagement.Issue);
        Evenement mort = allumee.De("ballon_mort").First(e => e.Pas > degagement.Pas);
        Assert.Equal("touche", mort.Issue);
        Assert.True(Lieu(mort).Y > 0.0);
        Assert.Equal("B", mort.ChampPropre("equipe_remise")!.EnTexte());
    }

    [Theory(DisplayName = "R227, hors de ses conditions, rien ne change : même empreinte qu'éteinte, et A4 contrôle sans dégager au pas suivant")]
    [InlineData(9.0, -6.0, 0.0, "B9 à 11 m : personne à 4 m ou moins, il contrôle et relance")]
    [InlineData(9.5, 2.5, 10.0, "tout est 10 m plus haut : A4 contrôle vers u = 19,6, hors de sa surface (16,5 m)")]
    public void HorsConditions(double b9u, double b9v, double recul, string cas)
    {
        Action<JsonObject> scene = Scene(b9u, b9v, recul);
        Partie eteinte = Jouer("s58", changer: scene), allumee = Jouer("s58", r227: true, changer: scene);
        Assert.True(eteinte.Empreinte == allumee.Empreinte, cas);
        // La scène dit bien quelque chose : A4 a contrôlé le centre.
        Evenement controle = allumee.ControleDeA4!;
        Assert.DoesNotContain(allumee.De("degagement"), e => e.Pas == controle.Pas + 1);
    }

    [Fact(DisplayName = "R227, le réglage : « premiere.distance_adversaire » à 7 m, B9 en (9,5 ; −0,5), à 5,7 m, suffit à faire dégager (à 4 m, non) ; à 2 m, B9 en (9,5 ; 2,5), à 2,7 m, ne suffit plus (même empreinte qu'éteinte)")]
    public void LeReglageChangeLeComportement()
    {
        Action<JsonObject> loin = Scene(9.5, -0.5), pres = Scene(9.5, 2.5);
        Partie a4 = Jouer("s58", r227: true, changer: loin);
        Assert.DoesNotContain(a4.De("degagement"), e => e.Pas == a4.ControleDeA4!.Pas + 1);
        Partie a7 = Jouer("s58", r227: true, changer: o => { loin(o); o["reglages"] = new JsonObject { ["premiere.distance_adversaire"] = 7.0 }; });
        Assert.Equal(a7.ControleDeA4!.Pas + 1, a7.DegagementDeA4!.Pas);
        Partie a2 = Jouer("s58", r227: true, changer: o => { pres(o); o["reglages"] = new JsonObject { ["premiere.distance_adversaire"] = 2.0 }; });
        Partie eteinte = Jouer("s58", changer: o => { pres(o); o["reglages"] = new JsonObject { ["premiere.distance_adversaire"] = 2.0 }; });
        Assert.Equal(eteinte.Empreinte, a2.Empreinte);
    }

    // ------------------------------------------------------------------ R228 : les tacles mesurés

    [Fact(DisplayName = "R228, le seuil, S31 (B4, de face, moins vite que le porteur : chance estimée sous 0,65) : éteinte (seuil 0,50), B4 tacle ; allumée (seuil 0,70), il ne tacle ni à ce pas ni avant")]
    public void LeSeuilRetientLeTacle()
    {
        Partie eteinte = Jouer("s31"), allumee = Jouer("s31", r228: true);
        Evenement duel = eteinte.De("duel").First();
        Assert.Equal("tacle", duel.ChampPropre("declencheur")!.EnTexte());
        Assert.DoesNotContain(allumee.De("duel"), e => e.Pas <= duel.Pas);
        Assert.NotEqual(eteinte.Empreinte, allumee.Empreinte);
    }

    [Fact(DisplayName = "R228, l'agressivité garde sa part, S32 : au cran 1 (seuil 0,70 + 0,20 = 0,90), toujours aucun tacle, même empreinte ; au cran 5 (seuil 0,70 − 0,20 = 0,50), le tacle de dos du pas 30 (chance 0,407) n'est plus lancé ; avec « tacle_mesure.seuil » à 0,60 (seuil 0,40), il l'est : même empreinte qu'éteinte")]
    public void LAgressiviteGardeSaPart()
    {
        Assert.Equal(Jouer("s32-agressivite-1").Empreinte, Jouer("s32-agressivite-1", r228: true).Empreinte);
        Partie eteinte = Jouer("s32-agressivite-5"), allumee = Jouer("s32-agressivite-5", r228: true);
        Assert.Equal(30, eteinte.De("duel").First().Pas);
        Assert.DoesNotContain(allumee.De("duel"), e => e.Pas <= 30);
        Partie a060 = Jouer("s32-agressivite-5", r228: true, changer: o => o["reglages"] = new JsonObject { ["tacle_mesure.seuil"] = 0.6 });
        Assert.Equal(eteinte.Empreinte, a060.Empreinte);
    }

    [Fact(DisplayName = "R228, le réglage : « tacle_mesure.seuil » à 0,5 (la valeur de « tacle.seuil »), S31 allumée rejoue la partie éteinte ; à 1 (aucune chance n'y arrive), B4 ne tacle jamais")]
    public void LeReglageDuSeuil()
    {
        Partie eteinte = Jouer("s31");
        Partie a050 = Jouer("s31", r228: true, changer: o => o["reglages"] = new JsonObject { ["tacle_mesure.seuil"] = 0.5 });
        Assert.Equal(eteinte.Empreinte, a050.Empreinte);
        Partie a1 = Jouer("s31", r228: true, changer: o => o["reglages"] = new JsonObject { ["tacle_mesure.seuil"] = 1.0 });
        Assert.Empty(a1.De("duel"));
    }

    // ------------------------------------------------------------------ les interrupteurs et les réglages

    [Fact(DisplayName = "R227 et R228, les interrupteurs : éteints par défaut dans le moteur ; les clés « r227-degagement-de-premiere » et « r228-tacles-mesures » du balayage n'allument chacune que le sien ; le plan « lot-25 » existe ; les trois réglages du lot")]
    public void Interrupteurs_()
    {
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Assert.False(m.AvecDegagementDePremiere);
        Assert.False(m.AvecTaclesMesures);
        Interrupteurs.Appliquer(m, new[] { "r227-degagement-de-premiere" });
        Assert.True(m.AvecDegagementDePremiere);
        Assert.False(m.AvecTaclesMesures);
        var n = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Interrupteurs.Appliquer(n, new[] { "r228-tacles-mesures" });
        Assert.True(n.AvecTaclesMesures);
        Assert.False(n.AvecDegagementDePremiere);
        Assert.False(n.AvecFautesDeContact);
        Assert.False(n.AvecHorsJeuDuComportement);
        Assert.False(n.AvecTirDevie);
        Assert.False(n.AvecDefenseCollective);
        Assert.Contains("lot-25", Plans.Noms);
        Assert.Equal(new InterrupteursDuLot25(false, false), InterrupteursDuLot25.Eteints);
        Assert.Equal(new[] { "premiere.distance_adversaire", "tacle_mesure.seuil" }, InterrupteursDuLot25.ReglagesLusParLaDecision);
        Assert.Equal(new[] { "tir_devie.part_vitesse" }, InterrupteursDuLot25.ReglagesLusParLaPhysique);
        Assert.All(InterrupteursDuLot25.ReglagesLusParLaDecision.Concat(InterrupteursDuLot25.ReglagesLusParLaPhysique), nom => Assert.Contains(nom, NomsDesReglages.Tous));
    }

    [Fact(DisplayName = "R217, le nombre sorti du code : « tir_devie.part_vitesse » vaut 0,6 dans le fichier de réglages, la valeur que le code portait en dur")]
    public void LeNombreDeR217EstDansLeFichier()
    {
        var donnees = new DonneesDuJeu(Depot.Racine);
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        var reglages = new LecteurDeReglages(CommandeSituation.Entree(donnees, m, donnees.LireSituation("s31"), 1).ReglagesMoteur);
        Assert.Equal(0.6, reglages.Demander("tir_devie.part_vitesse"));
        Assert.Equal(4.0, reglages.Demander("premiere.distance_adversaire"));
        Assert.Equal(0.7, reglages.Demander("tacle_mesure.seuil"));
    }

    [Theory(DisplayName = "R227, R228 et R217, les réglages : une distance négative, un seuil ou une part hors de 0 à 1 arrêtent le match avant de jouer, en français, en nommant la clé")]
    [InlineData("premiere.distance_adversaire", -1.0)]
    [InlineData("tacle_mesure.seuil", -0.1)]
    [InlineData("tacle_mesure.seuil", 1.5)]
    [InlineData("tir_devie.part_vitesse", -0.1)]
    [InlineData("tir_devie.part_vitesse", 1.5)]
    public void ReglageRefuse(string nom, double valeur)
    {
        ErreurDEntree e = Assert.Throws<ErreurDEntree>(() => Jouer("s31", changer: o => o["reglages"] = new JsonObject { [nom] = valeur }));
        Assert.Contains(nom, e.Message);
        Assert.Contains("donnees/reglages/agents.json", e.Message);
    }
}
