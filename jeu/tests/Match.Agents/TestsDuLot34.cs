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
/// Lot 34 « les têtes de dégagement » (R243 : LesTetesDeDegagement.cs). Pas de fichier de situation propre : les scènes sont celles du dépôt.
/// - « s58 » (jeu de tête) : A4, seul sous le centre de B7, dégage de la tête sans duel au pas 15 (R111) ;
/// - « s58-duel » : A4 et B9 se disputent le ballon ; si A4 gagne, il dégage (R224 le renvoie d'où il vient).
/// Les réglages de R243 sont imposés dans une copie de la situation pour isoler un terme à la fois (par exemple « part_arrivee » et « part_elan » à
/// 0 : la vitesse est exactement le plancher). Les vitesses attendues viennent de la formule, calculée dans le test, pas d'un résultat de match.
/// </summary>
public class TestsDuLot34
{
    private sealed record Partie(List<LigneDuJournal> Lignes, SortedDictionary<long, PhotoDeLInstant> Photos)
    {
        public string Empreinte => ((Fin)Lignes[^1]).Empreinte;
        public Evenement[] Faits => Lignes.OfType<Evenement>().ToArray();
        public Evenement[] De(string genre) => Faits.Where(e => e.Genre == genre).OrderBy(e => e.Pas).ToArray();
        public Evenement Tete => De("tete").First();
        /// <summary>Le ballon à la fin du pas de la tête (la photo montre l'état après le pas) : sa vitesse de départ, sa hauteur au contact.</summary>
        public BallonVu Depart => Photos[Tete.Pas].Ballon;
        public double VitesseDeDepart => Math.Sqrt(Depart.Vx * Depart.Vx + Depart.Vy * Depart.Vy);
    }

    private static Partie Jouer(string situation, bool r243, long graine = 1, Action<JsonObject>? changer = null, bool r224 = false)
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
            var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus, null, p => { photos[p.Pas] = p; return null!; }) { AvecTetesDeDegagement = r243, AvecSortiesDeLaDefense = r224 };
            EntreeDuMatch entree = CommandeSituation.Entree(donnees, m, donnees.LireSituation(situation), graine);
            return new Partie(JournalDuMatch.Jouer(m, entree).Select(l => l.Ligne).ToList(), photos);
        }
        finally
        {
            if (changer != null)
                try { Directory.Delete(racine, recursive: true); } catch (IOException) { }
        }
    }

    private static Action<JsonObject> Reglages(params (string Nom, double Valeur)[] valeurs) => o =>
    {
        var r = new JsonObject();
        foreach ((string nom, double valeur) in valeurs) r[nom] = valeur;
        o["reglages"] = r;
    };

    private static double Angle(double ax, double ay, double bx, double by) => Math.Atan2(ax * by - ay * bx, ax * bx + ay * by) * 180.0 / Math.PI;

    private static PhysiqueDuPas PhysiqueDuDepot()
    {
        var donnees = new DonneesDuJeu(Depot.Racine);
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        return new PhysiqueDuPas(new LecteurDeReglages(CommandeSituation.Entree(donnees, m, donnees.LireSituation("s125"), 1).ReglagesMoteur));
    }

    // ------------------------------------------------------------------ R243, 1 : la vitesse (la formule)

    [Theory(DisplayName = "R243, 1, la formule (calcul de tête) : v = borner(min + part_arrivee × arrivée + part_elan × élan ; min ; max) ; 12 + 0,5 × 8 + 1 × 4 = 20 ; arrivée et élan nuls : le plancher ; tout grand : le plafond ; une part nulle ignore son terme")]
    [InlineData(8.0, 4.0, 12.0, 0.5, 1.0, 25.0, 20.0)]
    [InlineData(0.0, 0.0, 12.0, 0.5, 1.0, 25.0, 12.0)]
    [InlineData(15.0, 10.0, 12.0, 0.5, 1.0, 25.0, 25.0)]
    [InlineData(15.0, 10.0, 12.0, 0.0, 0.0, 25.0, 12.0)]
    [InlineData(15.0, 0.0, 12.0, 0.0, 1.0, 25.0, 12.0)]
    [InlineData(0.0, 6.0, 12.0, 1.0, 0.5, 25.0, 15.0)]
    public void R243_LaFormule(double arrivee, double elan, double min, double partArrivee, double partElan, double max, double attendu) =>
        Assert.Equal(attendu, PhysiqueDuPas.VitesseDeLaTeteDeDegagement(arrivee, elan, min, partArrivee, partElan, max), 12);

    [Theory(DisplayName = "R243, 2, le temps de vol (calcul de tête) : lancé du sol à g m/s, le ballon revient au bout de 2 s ; de 2,5 m avec 9 m/s, (9 + √(81 + 2 × 9,81 × 2,5)) / 9,81")]
    [InlineData(0.0, 9.81, 9.81, 2.0)]
    [InlineData(2.5, 9.0, 9.81, 2.079913)]
    public void R243_LeTempsDeVol(double h0, double vz, double g, double attendu)
    {
        double calcule = (vz + Math.Sqrt(vz * vz + 2.0 * g * h0)) / g;
        Assert.Equal(calcule, PhysiqueDuPas.TempsDeVolDuDegagement(h0, vz, g), 12);
        Assert.Equal(attendu, PhysiqueDuPas.TempsDeVolDuDegagement(h0, vz, g), 6);
    }

    // ------------------------------------------------------------------ R243 sur S58 : A4 dégage sans duel (R111)

    [Fact(DisplayName = "R243, 1 et 2, S58 : éteinte, A4 dégage à 8 m/s ; allumée avec part_arrivee et part_elan à 0, il dégage à 14 m/s exactement (tetes.vitesse_min), avec la vitesse verticale 9 m/s, au même pas, du même point, à la même hauteur ; le point de chute est à 14 × le temps de vol")]
    public void R243_S58_LaVitesseEtLeVol()
    {
        Partie sans = Jouer("s58", false);
        Partie avec = Jouer("s58", true, changer: Reglages(("tetes.vitesse_min", 14.0), ("tetes.part_arrivee", 0.0), ("tetes.part_elan", 0.0), ("tetes.vitesse_max", 30.0), ("tetes.vitesse_verticale", 9.0)));
        Evenement t0 = sans.Tete, t1 = avec.Tete;
        Assert.Equal("degagement", t0.Issue);
        Assert.Equal((t0.Pas, t0.Equipe, t0.Joueur, t0.Issue, t0.Position), (t1.Pas, t1.Equipe, t1.Joueur, t1.Issue, t1.Position));
        Assert.Equal(t0.ChampPropre("hauteur")!.EnReel(), t1.ChampPropre("hauteur")!.EnReel());
        Assert.Equal("non", t1.ChampPropre("duel")!.EnTexte());
        Assert.Equal(8.0, sans.VitesseDeDepart, 9);
        Assert.Equal(14.0, avec.VitesseDeDepart, 9);
        Assert.Equal(9.0, avec.Depart.Vz, 9);
        Assert.Equal(t0.ChampPropre("hauteur")!.EnReel(), avec.Depart.Hauteur, 2);
        // Le point de chute du journal (au centimètre) : C + 14 × T × d, d la direction moyenne (celle de R111, qui ne change pas).
        double cx = t1.Position!.Value.X / 100.0, cy = t1.Position!.Value.Y / 100.0;
        double h0 = t1.ChampPropre("hauteur")!.EnReel();
        double duree = PhysiqueDuPas.TempsDeVolDuDegagement(h0, 9.0, 9.81);
        Valeur vise = t1.ChampPropre("point_vise")!, ancien = t0.ChampPropre("point_vise")!;
        double distance = Math.Sqrt(Math.Pow(vise.Elements[0].EnReel() - cx, 2) + Math.Pow(vise.Elements[1].EnReel() - cy, 2));
        Assert.Equal(14.0 * duree, distance, 1);
        // La même direction moyenne qu'éteinte (R111) : les deux points visés sont alignés avec C.
        Assert.Equal(0.0, Angle(ancien.Elements[0].EnReel() - cx, ancien.Elements[1].EnReel() - cy, vise.Elements[0].EnReel() - cx, vise.Elements[1].EnReel() - cy), 0);
        Assert.NotEqual(sans.Empreinte, avec.Empreinte);
    }

    [Fact(DisplayName = "R243, 1, S58 : la vitesse dépend de l'arrivée du ballon et de l'élan : part_arrivee à 1 ajoute la vitesse horizontale d'arrivée, part_elan à 1 celle d'A4 au contact ; avec les valeurs du fichier, la vitesse est entre 12 et 25 m/s")]
    public void R243_S58_ArriveeEtElan()
    {
        Func<double, double, Partie> jouer = (pa, pe) => Jouer("s58", true, changer: Reglages(("tetes.vitesse_min", 12.0), ("tetes.vitesse_max", 40.0), ("tetes.part_arrivee", pa), ("tetes.part_elan", pe), ("tetes.vitesse_verticale", 9.0), ("tetes.erreur_angle", 35.0)));
        Partie neutre = jouer(0.0, 0.0), arrivee = jouer(1.0, 0.0), elan = jouer(0.0, 1.0), les2 = jouer(1.0, 1.0);
        Assert.Equal(12.0, neutre.VitesseDeDepart, 9);
        long pas = neutre.Tete.Pas;
        // Même geste au même pas : seule la vitesse change.
        Assert.All(new[] { arrivee, elan, les2 }, p => Assert.Equal(pas, p.Tete.Pas));
        // L'arrivée : la vitesse horizontale du ballon lue sur la photo du pas d'avant (la photo montre l'état après le pas) (le ballon vole sans changer de vitesse horizontale).
        BallonVu avantContact = neutre.Photos[pas - 1].Ballon;
        double arriveeLue = Math.Sqrt(avantContact.Vx * avantContact.Vx + avantContact.Vy * avantContact.Vy);
        Assert.True(arriveeLue > 1.0, $"le centre de B7 arrive à {arriveeLue:F2} m/s : assez pour que le terme se voie");
        Assert.Equal(12.0 + arriveeLue, arrivee.VitesseDeDepart, 6);
        // L'élan : la vitesse d'A4 lue sur la photo du pas de la tête (JoueurVu).
        JoueurVu a4 = neutre.Photos[pas].Joueurs.Single(j => j.Equipe == "A" && j.Numero == 4);
        double elanLu = Math.Sqrt(a4.Vx * a4.Vx + a4.Vy * a4.Vy);
        Assert.Equal(12.0 + elanLu, elan.VitesseDeDepart, 6);
        Assert.Equal(12.0 + arriveeLue + elanLu, les2.VitesseDeDepart, 6);
        // Les valeurs du fichier : entre 12 et 25.
        Partie fichier = Jouer("s58", true);
        Assert.InRange(fichier.VitesseDeDepart, 12.0 - 1e-9, 25.0 + 1e-9);
    }

    [Fact(DisplayName = "R243, 1, S58 : la vitesse est bornée par tetes.vitesse_max (arrivée et élan très grands : vmax exactement)")]
    public void R243_S58_LePlafond()
    {
        Partie p = Jouer("s58", true, changer: Reglages(("tetes.vitesse_min", 12.0), ("tetes.vitesse_max", 13.0), ("tetes.part_arrivee", 2.0), ("tetes.part_elan", 3.0)));
        Assert.Equal(13.0, p.VitesseDeDepart, 9);
    }

    [Fact(DisplayName = "R243, 3, S58 : l'erreur de direction d'un dégagement sans duel est z × tetes.erreur_angle (35) au lieu de z × duel_aerien.erreur_angle (20) autour de la même direction moyenne ; erreur_angle à 20 : la direction d'avant")]
    public void R243_S58_LaDispersion()
    {
        Partie sans = Jouer("s58", false);
        Partie large = Jouer("s58", true, changer: Reglages(("tetes.erreur_angle", 35.0)));
        Partie egal = Jouer("s58", true, changer: Reglages(("tetes.erreur_angle", 20.0)));
        Evenement t0 = sans.Tete;
        double cx = t0.Position!.Value.X / 100.0, cy = t0.Position!.Value.Y / 100.0;
        Valeur ancien = t0.ChampPropre("point_vise")!;
        double moyenneX = ancien.Elements[0].EnReel() - cx, moyenneY = ancien.Elements[1].EnReel() - cy;
        double erreurSans = Angle(moyenneX, moyenneY, sans.Depart.Vx, sans.Depart.Vy);
        double erreurLarge = Angle(moyenneX, moyenneY, large.Depart.Vx, large.Depart.Vy);
        double erreurEgale = Angle(moyenneX, moyenneY, egal.Depart.Vx, egal.Depart.Vy);
        Assert.True(Math.Abs(erreurSans) > 1.0, $"S58 tire z différent de 0 : erreur de {erreurSans:F2}°");
        // Le point visé du journal est au centimètre près : l'angle est connu à 0,2° près.
        Assert.True(Math.Abs(erreurLarge - 1.75 * erreurSans) < 0.3, $"{erreurLarge:F2}° allumée, {erreurSans:F2}° éteinte (attendu : 1,75 fois plus)");
        Assert.True(Math.Abs(erreurEgale - erreurSans) < 0.3, $"{erreurEgale:F2}° à 20°, {erreurSans:F2}° éteinte (attendu : la même)");
    }

    // ------------------------------------------------------------------ R243 sur S58-duel : le dégagement disputé (R224)

    [Fact(DisplayName = "R243, S58 « duel », vingt graines, avec R224 : A4 vainqueur dégage dans la même direction qu'avec R224 seule (la dispersion reste celle de R224, 45°), à la vitesse de R243 (plancher exact si les parts sont nulles) ; sans R224, le duel suit R111 avec l'erreur de R243")]
    public void R243_S58Duel()
    {
        int degagements = 0;
        for (long graine = 1; graine <= 20; graine++)
        {
            Partie seule = Jouer("s58-duel", false, graine, r224: true);
            if (seule.Tete.Issue != "degagement") continue;
            degagements++;
            Partie les2 = Jouer("s58-duel", true, graine, Reglages(("tetes.vitesse_min", 15.0), ("tetes.part_arrivee", 0.0), ("tetes.part_elan", 0.0), ("tetes.vitesse_max", 30.0), ("tetes.erreur_angle", 10.0)), r224: true);
            Assert.Equal((seule.Tete.Pas, seule.Tete.Joueur, seule.Tete.Issue), (les2.Tete.Pas, les2.Tete.Joueur, les2.Tete.Issue));
            Assert.Equal(8.0, seule.VitesseDeDepart, 9);
            Assert.Equal(15.0, les2.VitesseDeDepart, 9);
            // Même direction (R224 : d'où vient le ballon, erreur z × 45 ; tetes.erreur_angle, réglée à 10, n'y change rien).
            Assert.Equal(0.0, Angle(seule.Depart.Vx, seule.Depart.Vy, les2.Depart.Vx, les2.Depart.Vy), 6);
            // Sans R224, le duel est dégagé comme R111 : l'erreur est celle de R243 (10°), pas 20° ni 45°.
            Partie r111 = Jouer("s58-duel", false, graine);
            Partie r111Large = Jouer("s58-duel", true, graine, Reglages(("tetes.vitesse_min", 15.0), ("tetes.part_arrivee", 0.0), ("tetes.part_elan", 0.0), ("tetes.vitesse_max", 30.0), ("tetes.erreur_angle", 10.0)));
            Assert.Equal(15.0, r111Large.VitesseDeDepart, 9);
            Evenement t = r111.Tete;
            double cx = t.Position!.Value.X / 100.0, cy = t.Position!.Value.Y / 100.0;
            Valeur ancien = t.ChampPropre("point_vise")!;
            double erreur20 = Angle(ancien.Elements[0].EnReel() - cx, ancien.Elements[1].EnReel() - cy, r111.Depart.Vx, r111.Depart.Vy);
            double erreur10 = Angle(ancien.Elements[0].EnReel() - cx, ancien.Elements[1].EnReel() - cy, r111Large.Depart.Vx, r111Large.Depart.Vy);
            Assert.True(Math.Abs(erreur10 - 0.5 * erreur20) < 0.3, $"graine {graine} : {erreur10:F2}° à 10°, {erreur20:F2}° à 20° (attendu : la moitié)");
        }
        Assert.True(degagements >= 3, $"sur vingt graines, A4 dégage {degagements} fois : le cas doit être joué");
    }

    // ------------------------------------------------------------------ l'interrupteur et les réglages

    [Fact(DisplayName = "R243, l'interrupteur : éteint dans le moteur ; la clé « r243-tetes-de-degagement » l'allume seul ; le plan « lot-34 » existe ; les six réglages sont lus et dans le fichier ; une situation sans tête de dégagement donne le même match, allumée ou non")]
    public void Interrupteur_Cle_Plan_Reglages()
    {
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Assert.False(m.AvecTetesDeDegagement);
        Interrupteurs.Appliquer(m, new[] { "r243-tetes-de-degagement" });
        Assert.True(m.AvecTetesDeDegagement);
        Assert.False(m.AvecBallonContreDevie);
        Assert.False(m.AvecRetenue);
        Assert.Contains("lot-34", Plans.Noms);
        Assert.Equal(new InterrupteursDuLot34(false), InterrupteursDuLot34.Eteints);
        Assert.Equal(new[] { "tetes.vitesse_min", "tetes.part_arrivee", "tetes.part_elan", "tetes.vitesse_max", "tetes.vitesse_verticale", "tetes.erreur_angle" }, InterrupteursDuLot34.ReglagesLusParLaPhysique);
        Assert.All(InterrupteursDuLot34.ReglagesLusParLaPhysique, nom => Assert.Contains(nom, NomsDesReglages.Tous));
        Assert.Equal(Jouer("s17", false).Empreinte, Jouer("s17", true).Empreinte);
        var donnees = new DonneesDuJeu(Depot.Racine);
        var lecteur = new LecteurDeReglages(CommandeSituation.Entree(donnees, new MoteurAgents(Moteurs.ReglagesTactiquesNonLus), donnees.LireSituation("s58"), 1).ReglagesMoteur);
        Assert.Equal(new[] { 12.0, 0.3, 0.5, 25.0, 7.5, 35.0 }, InterrupteursDuLot34.ReglagesLusParLaPhysique.Select(lecteur.Demander).ToArray());
        PhysiqueDuPas p = PhysiqueDuDepot();
        Assert.NotNull(p);
    }

    [Theory(DisplayName = "R243, les réglages refusés : chacun des six, hors de sa plage, arrête le match avant de jouer, en français, en nommant la clé et le fichier")]
    [InlineData("tetes.vitesse_min", 0.0)]
    [InlineData("tetes.vitesse_min", -3.0)]
    [InlineData("tetes.part_arrivee", -0.1)]
    [InlineData("tetes.part_arrivee", 2.5)]
    [InlineData("tetes.part_elan", -0.1)]
    [InlineData("tetes.part_elan", 3.5)]
    [InlineData("tetes.vitesse_max", 11.0)]
    [InlineData("tetes.vitesse_verticale", 0.0)]
    [InlineData("tetes.vitesse_verticale", -1.0)]
    [InlineData("tetes.erreur_angle", -1.0)]
    [InlineData("tetes.erreur_angle", 181.0)]
    public void ReglageRefuse(string nom, double valeur)
    {
        ErreurDEntree e = Assert.Throws<ErreurDEntree>(() => Jouer("s58", false, changer: Reglages((nom, valeur))));
        Assert.Contains(nom, e.Message);
        Assert.Contains("donnees/reglages/agents.json", e.Message);
    }

    // ------------------------------------------------------------------ R243 : le lancer, avec un joueur en course (aucune scène du dépôt n'en a un)

    [Fact(DisplayName = "R243, 1 et 2, le lancer (joueur de vitesse (3 ; 4), ballon arrivé à (8 ; 6), contact à 2 m, réglages du fichier) : vitesse min + part_arrivee × 10 + part_elan × 5 (bornée) dans la direction donnée, vitesse verticale du fichier, hauteur gardée, point de chute à v × le temps de vol ; l'élan compte")]
    public void R243_LeLancer_JoueurEnCourse()
    {
        var donnees = new DonneesDuJeu(Depot.Racine);
        var lecteur = new LecteurDeReglages(CommandeSituation.Entree(donnees, new MoteurAgents(Moteurs.ReglagesTactiquesNonLus), donnees.LireSituation("s125"), 1).ReglagesMoteur);
        double min = lecteur.Demander("tetes.vitesse_min"), pa = lecteur.Demander("tetes.part_arrivee"), pe = lecteur.Demander("tetes.part_elan");
        double max = lecteur.Demander("tetes.vitesse_max"), vz = lecteur.Demander("tetes.vitesse_verticale");
        PhysiqueDuPas p = new(lecteur);
        JoueurSurLeTerrain Joueur(double vx, double vy) => new() { Equipe = "A", Numero = 4, Emplacement = 4, EstGardien = false, Qualites = Valeur.LireJson("{}"), Ecarts = Valeur.LireJson("{}"), X = 0.0, Y = 0.0, Vx = vx, Vy = vy };
        EtatDuMatch Etat(JoueurSurLeTerrain j) => new(105.0, 68.0, new[] { j }, new BallonSurLeTerrain { Etat = BallonSurLeTerrain.Libre }, null);
        JoueurSurLeTerrain courant = Joueur(3.0, 4.0), arret = Joueur(0.0, 0.0);
        EtatDuMatch e1 = Etat(courant), e2 = Etat(arret);
        (double x1, double y1) = p.LancerLeDegagementDeLaTete(e1, courant, 0.0, 0.0, 2.0, 8.0, 6.0, 1.0, 0.0, 0.6, 0.8);
        (double x2, double y2) = p.LancerLeDegagementDeLaTete(e2, arret, 0.0, 0.0, 2.0, 8.0, 6.0, 1.0, 0.0, 0.6, 0.8);
        double duree = PhysiqueDuPas.TempsDeVolDuDegagement(2.0, vz, 9.81);
        double v1 = Maths.Borner(min + pa * 10.0 + pe * 5.0, min, max), v2 = Maths.Borner(min + pa * 10.0, min, max);
        Assert.True(v1 > v2, "l'élan ajoute de la vitesse");
        Assert.Equal(v1 * 0.6, e1.Ballon.Vx, 9);
        Assert.Equal(v1 * 0.8, e1.Ballon.Vy, 9);
        Assert.Equal(vz, e1.Ballon.Vz, 9);
        Assert.Equal(2.0, e1.Ballon.Hauteur, 9);
        Assert.Equal((v1 * duree, 0.0), (x1, y1));
        // À l'arrêt : sans le terme de l'élan.
        Assert.Equal(v2 * 0.6, e2.Ballon.Vx, 9);
        Assert.Equal((v2 * duree, 0.0), (x2, y2));
    }
}
