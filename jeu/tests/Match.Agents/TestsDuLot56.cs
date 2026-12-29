using System.Globalization;
using System.Text.Json.Nodes;
using Jeu.Commande;
using Jeu.Commande.Balayage;
using Jeu.Commande.Commandes;
using Jeu.Donnees;
using Jeu.Lot;
using Jeu.Match.Agents;
using Jeu.Match.Agents.Etat;
using Jeu.Match.Agents.Physique;
using Jeu.Match.Contrat;
using Jeu.Noyau;
using Xunit;
using Xunit.Abstractions;

namespace Jeu.Tests.Agents;

/// <summary>
/// Lot 56 « la réception et la reprise de course » (R282 : le receveur lancé garde sa vitesse en contrôlant ; R283 : la reprise de course part déjà vers l'avant ; Physique/LeLot56.cs).
/// Deux familles : (1) la loi seule de R283 (<see cref="PhysiqueDuPas.VitesseApresLePremierContact"/>), sur des nombres ; (2) la Physique sur une situation « essai » : un seul joueur, A7, tient le
/// ballon depuis le pas 0 (son obtention) et court à (6 ; 0) m/s ; une décision d'essai imite la Décision de R31 : TEMPORISER au pas 0 (le pas qui suit l'obtention), puis, au pas de la première décision
/// (pas 1, « controle.delai » vaut 2), CONDUIRE vers une direction donnée. Les trames de A7 donnent sa vitesse à chaque pas (distance entre deux trames divisée par 0,1 s).
/// </summary>
public class TestsDuLot56
{
    private readonly ITestOutputHelper _sortie;

    public TestsDuLot56(ITestOutputHelper sortie) => _sortie = sortie;

    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    private static string[] LotsDeLEnsemble() =>
        File.ReadAllText(Path.Combine(Depot.Racine, "..", "qualite", "balayage", "2026-12-23", "candidate-ensemble-2.txt")).Trim().Split(',');

    private static string F(double x) => x.ToString(Invariant);

    // ------------------------------------------------------------------ la scène

    private sealed class DecisionDEssai : IDecision
    {
        private readonly Func<PhotoDeLInstant, JoueurVu, Intention> _intention;
        public DecisionDEssai(Func<PhotoDeLInstant, JoueurVu, Intention> intention) { _intention = intention; }
        public Intention Decider(PhotoDeLInstant photo, JoueurVu joueur, Hasard flux) => _intention(photo, joueur);
    }

    private static Intention Rester(JoueurVu j, Geste? geste = null) => new(new Deplacement(j.X, j.Y, 0.0, "placement"), geste);

    private static Geste Conduire(double dx, double dy) => new("CONDUIRE", Valeur.Objet(new[]
    {
        new Champ("direction", Valeur.Liste(new[] { Valeur.Reel(dx), Valeur.Reel(dy) })),
    }), PhysiqueDuPas.SansErreur);

    /// <summary>
    /// A7 tient le ballon depuis le pas 0 et court à (vx0 ; vy0) m/s depuis (10 ; 0). « pasTemporiser » : le pas où la décision d'essai donne TEMPORISER (0, comme la Décision de R31 ; −1 : jamais) ;
    /// « pasConduire » : le pas où elle donne CONDUIRE vers (cdx ; cdy) (1, la première décision ; −1 : jamais). Rien ailleurs (geste vide, déplacement « placement » à l'allure 0). Rend, par pas de 0 à
    /// « duree », la place et la vitesse (distance entre deux trames divisée par 0,1 s) de A7.
    /// </summary>
    private sealed record Course(double[] X, double[] Y)
    {
        public double Vitesse(int pas) => Maths.Racine((X[pas] - X[pas - 1]) * (X[pas] - X[pas - 1]) + (Y[pas] - Y[pas - 1]) * (Y[pas] - Y[pas - 1])) / 0.1;
        public double Vx(int pas) => (X[pas] - X[pas - 1]) / 0.1;
        public double Vy(int pas) => (Y[pas] - Y[pas - 1]) / 0.1;
        public double CapEnDegres(int pas) => Math.Atan2(Vy(pas), Vx(pas)) * 180.0 / Math.PI;
    }

    private static Course Courir(int duree, bool r282, bool r283, double vx0 = 6.0, double vy0 = 0.0, int pasTemporiser = 0, int pasConduire = 1,
        double cdx = 0.0, double cdy = 1.0, int numero = 7, params (string Cle, double Valeur)[] reglages)
    {
        string racine = Depot.CopieDesDonnees();
        try
        {
            string r = reglages.Length == 0 ? "" : ", \"reglages\": { " + string.Join(", ", reglages.Select(g => $"\"{g.Cle}\": {F(g.Valeur)}")) + " }";
            File.WriteAllText(Path.Combine(racine, "donnees", "situations", "essai.json"),
                "{ \"version_format\": 1, \"format\": \"situation-de-test\", \"nom\": \"essai\", \"moteur\": \"agents\", \"description\": \"Situation écrite par un test du lot 56.\"" + r + ", " +
                "\"equipes\": { \"A\": { \"equipe\": \"equipe-a\", \"tactique\": \"base-442-rayon-1\" }, \"B\": { \"equipe\": \"equipe-b\", \"tactique\": \"base-442-rayon-1\" } }, " +
                $"\"terrain\": {{ \"longueur\": 105, \"largeur\": 68 }}, \"duree\": {duree}, \"possession\": \"A\", " +
                $"\"ballon\": {{ \"etat\": \"tenu\", \"porteur\": {{ \"equipe\": \"A\", \"numero\": {numero} }}, \"position\": null, \"hauteur\": 0, \"vitesse\": [0, 0, 0], \"remise\": null }}, " +
                $"\"joueurs\": [ {{ \"equipe\": \"A\", \"numero\": {numero}, \"statut\": \"libre\", \"position\": [10, 0], \"poste\": null, \"vitesse\": [{F(vx0)}, {F(vy0)}], \"cible\": null, \"allure\": null, \"geste\": null, \"attributs\": {{}} }} ], " +
                "\"deplacements\": [], \"affichage\": { \"pastille\": null, \"hauteur_du_ballon\": true } }");
            var decision = new DecisionDEssai((photo, j) =>
            {
                if (!photo.EstPorteur(j)) return Rester(j);
                if (photo.Pas == pasTemporiser) return Rester(j, new Geste("TEMPORISER", Valeur.ObjetVide));
                if (photo.Pas == pasConduire) return Rester(j, Conduire(cdx, cdy));
                return Rester(j);
            });
            var moteur = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus, decision) { AvecLeReceveurLanceGardeSaVitesse = r282, AvecLaReprisePartDejaVersLAvant = r283 };
            var donnees = new DonneesDuJeu(racine);
            EntreeDuMatch entree = CommandeSituation.Entree(donnees, moteur, donnees.LireSituation("essai"), 1);
            Trame[] trames = JournalDuMatch.Jouer(moteur, entree).Select(l => l.Ligne).OfType<Trame>().ToArray();
            double[] x = trames.Select(t => t.JoueursA.Single(j => j.Numero == numero).Position.X / 100.0).ToArray();
            double[] y = trames.Select(t => t.JoueursA.Single(j => j.Numero == numero).Position.Y / 100.0).ToArray();
            return new Course(x, y);
        }
        finally
        {
            try { Directory.Delete(racine, recursive: true); } catch (IOException) { }
        }
    }

    private static void MemeCourse(Course a, Course b, int pas)
    {
        for (int k = 0; k <= pas; k++)
        {
            Assert.Equal(a.X[k], b.X[k], 9);
            Assert.Equal(a.Y[k], b.Y[k], 9);
        }
    }

    // ------------------------------------------------------------------ R282

    [Fact(DisplayName = "R282, le receveur lancé garde sa vitesse : A7 court à 6 m/s, la Décision donne TEMPORISER au pas qui suit l'obtention (R31), puis CONDUIRE droit devant ; éteinte, il freine de 0,6 m/s (5,4 m/s au pas 1) ; allumée, il a encore 6,0 m/s")]
    public void R282LeRecveurLanceContinue()
    {
        Course eteinte = Courir(8, false, false, cdx: 1.0, cdy: 0.0);
        Course allumee = Courir(8, true, false, cdx: 1.0, cdy: 0.0);
        for (int pas = 1; pas <= 4; pas++) _sortie.WriteLine($"pas {pas} : éteinte {eteinte.Vitesse(pas):F3} m/s, allumée {allumee.Vitesse(pas):F3} m/s");
        Assert.Equal(5.4, eteinte.Vitesse(1), 6);
        Assert.Equal(6.0, allumee.Vitesse(1), 6);
        Assert.Equal(0.0, allumee.Y[1], 9);
        Assert.True(allumee.X[2] > eteinte.X[2] + 0.05, "il a gardé plus d'élan au pas suivant");
        // la cible visée est à 1 m : un joueur qui voudrait s'y arrêter freinerait ; R282 court sans freinage
        Course proche = Courir(8, true, false, cdx: 1.0, cdy: 0.0, reglages: ("conduite.distance", 1.0));
        Assert.Equal(6.0, proche.Vitesse(1), 6);
    }

    [Fact(DisplayName = "R282, ce qui l'arrête : un receveur à 2 m/s (sous « reception.vitesse_min »), « reception.vitesse_min » à 100, un TEMPORISER donné au pas 3 (une vraie décision, pas celle de R31) : la course est celle d'éteinte, au centimètre")]
    public void R282CeQuiLArrete()
    {
        MemeCourse(Courir(8, false, false, 2.0), Courir(8, true, false, 2.0), 8);
        MemeCourse(Courir(8, false, false), Courir(8, true, false, reglages: ("reception.vitesse_min", 100.0)), 8);
        MemeCourse(Courir(8, false, false, pasTemporiser: 3, pasConduire: -1), Courir(8, true, false, pasTemporiser: 3, pasConduire: -1), 8);
        // le gardien qui tient le ballon n'est pas un receveur de R282 : même course
        Course g = Courir(8, true, false, numero: 1, pasConduire: -1);
        _sortie.WriteLine($"gardien : pas 1 {g.Vitesse(1):F3} m/s, pas 2 {g.Vitesse(2):F3} m/s");
        MemeCourse(Courir(8, false, false, numero: 1, pasConduire: -1), g, 8);
        // et la règle change bien quelque chose dans la scène de référence
        Assert.NotEqual(Courir(8, false, false).X[2], Courir(8, true, false).X[2]);
    }

    [Fact(DisplayName = "R282, la fenêtre est « controle.delai » : à 5 pas, la Décision d'essai ne donne que TEMPORISER au pas 0 ; le receveur garde 6,0 m/s aux pas 1 à 4 et freine au pas 5 (5,4 m/s)")]
    public void R282LaFenetre()
    {
        Course c = Courir(8, true, false, pasConduire: -1, reglages: ("controle.delai", 5.0));
        for (int pas = 1; pas <= 6; pas++) _sortie.WriteLine($"pas {pas} : {c.Vitesse(pas):F3} m/s");
        for (int pas = 1; pas <= 4; pas++) Assert.Equal(6.0, c.Vitesse(pas), 6);
        Assert.Equal(5.4, c.Vitesse(5), 6);
    }

    // ------------------------------------------------------------------ R283, la loi

    private static (double, double) Tourner(double vx, double vy, double dx, double dy, double angleMax = 45.0, double part = 0.9)
    {
        double a = angleMax * Maths.Pi / 180.0;
        return PhysiqueDuPas.VitesseApresLePremierContact(vx, vy, dx, dy, Maths.Cosinus(a), Maths.Sinus(a), part);
    }

    [Fact(DisplayName = "R283, la loi : à 6 m/s vers (1 ; 0), une direction à 90° (vers 0 ; 1) tourne la course de 45° et la vitesse devient 5,4 m/s (0,9 × 6) ; à −90° elle tourne de l'autre côté ; à 180° elle tourne de 45° ; à 20°, elle part droit vers la direction avec 1 − 0,1 × (1 − cos 20°)/(1 − cos 45°) de la vitesse")]
    public void R283LaLoi()
    {
        double c45 = Maths.Cosinus(45.0 * Maths.Pi / 180.0);
        (double vx, double vy) = Tourner(6.0, 0.0, 0.0, 1.0);
        Assert.Equal(5.4 * c45, vx, 9);
        Assert.Equal(5.4 * c45, vy, 9);
        (vx, vy) = Tourner(6.0, 0.0, 0.0, -1.0);
        Assert.Equal(5.4 * c45, vx, 9);
        Assert.Equal(-5.4 * c45, vy, 9);
        (vx, vy) = Tourner(6.0, 0.0, -1.0, 0.0);
        Assert.Equal(5.4 * c45, vx, 9);
        Assert.Equal(5.4 * c45, vy, 9);
        double a20 = 20.0 * Maths.Pi / 180.0;
        (vx, vy) = Tourner(6.0, 0.0, Maths.Cosinus(a20), Maths.Sinus(a20));
        double facteur = 1.0 - 0.1 * (1.0 - Maths.Cosinus(a20)) / (1.0 - c45);
        Assert.Equal(6.0 * facteur * Maths.Cosinus(a20), vx, 9);
        Assert.Equal(6.0 * facteur * Maths.Sinus(a20), vy, 9);
        // une vitesse qui n'est pas vers +x : la rotation se fait depuis sa propre direction
        (vx, vy) = Tourner(0.0, 4.0, 1.0, 0.0);
        Assert.Equal(3.6 * c45, vx, 9);
        Assert.Equal(3.6 * c45, vy, 9);
    }

    [Fact(DisplayName = "R283, la loi, ce qui l'arrête : angle maximal 0 ou vitesse nulle ou direction nulle : rien ne change ; part gardée 1 : seule la direction change ; direction dans la même direction : rien ne change")]
    public void R283LaLoiCeQuiLArrete()
    {
        Assert.Equal((6.0, 0.0), Tourner(6.0, 0.0, 0.0, 1.0, angleMax: 0.0));
        Assert.Equal((0.0, 0.0), Tourner(0.0, 0.0, 0.0, 1.0));
        Assert.Equal((6.0, 0.0), Tourner(6.0, 0.0, 0.0, 0.0));
        (double vx, double vy) = Tourner(6.0, 0.0, 0.0, 1.0, part: 1.0);
        Assert.Equal(6.0, Maths.Racine(vx * vx + vy * vy), 9);
        Assert.True(vy > 0.0);
        (vx, vy) = Tourner(6.0, 0.0, 3.0, 0.0);
        Assert.Equal(6.0, vx, 9);
        Assert.Equal(0.0, vy, 9);
    }

    // ------------------------------------------------------------------ R283, la Physique

    [Fact(DisplayName = "R283, la reprise : A7 court à 6 m/s, TEMPORISER au pas 0, CONDUIRE vers (0 ; 1) au pas 1 : éteinte, sa course est encore presque droite au pas 2 (cap de moins de 15°) ; allumée, la vitesse est tournée de 45° puis R8 la mène vers la direction demandée : cap de 52,7° (de 45° à 60°), et au pas 6 il a plus avancé vers +y")]
    public void R283LaReprise()
    {
        Course eteinte = Courir(8, false, false);
        Course allumee = Courir(8, false, true);
        for (int pas = 1; pas <= 6; pas++) _sortie.WriteLine($"pas {pas} : éteinte cap {eteinte.CapEnDegres(pas):F1}° {eteinte.Vitesse(pas):F2} m/s, allumée cap {allumee.CapEnDegres(pas):F1}° {allumee.Vitesse(pas):F2} m/s");
        // le pas 1 est le même : la rotation attend la première décision
        MemeCourse(eteinte, allumee, 1);
        Assert.InRange(eteinte.CapEnDegres(2), -1.0, 15.0);
        Assert.InRange(allumee.CapEnDegres(2), 45.0, 60.0);
        Assert.True(allumee.Y[6] > eteinte.Y[6] + 0.1, "à pas 6 il a plus avancé vers la direction demandée");
    }

    [Fact(DisplayName = "R283, ce qui l'arrête : « reception.angle_max » à 0, un receveur à 2 m/s, « reception.vitesse_min » à 100, une conduite donnée au pas 3 (pas la première décision) : la course est celle d'éteinte, au centimètre")]
    public void R283CeQuiLArrete()
    {
        MemeCourse(Courir(8, false, false), Courir(8, false, true, reglages: ("reception.angle_max", 0.0)), 8);
        MemeCourse(Courir(8, false, false, 2.0), Courir(8, false, true, 2.0), 8);
        MemeCourse(Courir(8, false, false), Courir(8, false, true, reglages: ("reception.vitesse_min", 100.0)), 8);
        MemeCourse(Courir(8, false, false, pasConduire: 3), Courir(8, false, true, pasConduire: 3), 8);
        Assert.NotEqual(Courir(8, false, false).Y[4], Courir(8, false, true).Y[4]);
    }

    [Fact(DisplayName = "R283, « reception.vitesse_gardee » : à 1,0 la rotation ne coûte rien (A7 a plus de vitesse au pas 2 qu'à 0,9) ; « reception.angle_max » à 90 : la course est tournée de 90° (cap de 80° à 100° au pas 2)")]
    public void R283LesReglages()
    {
        Course neuf = Courir(8, false, true);
        Course entier = Courir(8, false, true, reglages: ("reception.vitesse_gardee", 1.0));
        Assert.True(entier.Vitesse(2) > neuf.Vitesse(2) + 0.1, $"{entier.Vitesse(2)} contre {neuf.Vitesse(2)}");
        Course droit = Courir(8, false, true, reglages: ("reception.angle_max", 90.0));
        _sortie.WriteLine($"angle max 90° : cap au pas 2 {droit.CapEnDegres(2):F1}°");
        Assert.InRange(droit.CapEnDegres(2), 80.0, 100.0);
    }

    [Fact(DisplayName = "Lot 56, chaque interrupteur n'éteint que sa règle : R283 seule donne au pas 1 la course d'éteinte (freinage de R31), R282 seule donne au pas 2 un cap sans rotation (même cap qu'éteinte, moins de 15°), R282 + R283 cumulent (6 m/s au pas 1, cap de 45° à 60° au pas 2)")]
    public void ChaqueInterrupteurSeul()
    {
        Course eteinte = Courir(8, false, false);
        Course seule283 = Courir(8, false, true);
        Course seule282 = Courir(8, true, false);
        Course les2 = Courir(8, true, true);
        MemeCourse(eteinte, seule283, 1);
        Assert.Equal(5.4, seule283.Vitesse(1), 6);
        Assert.Equal(6.0, seule282.Vitesse(1), 6);
        Assert.InRange(seule282.CapEnDegres(2), -1.0, 15.0);
        Assert.Equal(6.0, les2.Vitesse(1), 6);
        Assert.InRange(les2.CapEnDegres(2), 45.0, 60.0);
    }

    // ------------------------------------------------------------------ les interrupteurs, les clés, le plan, les valeurs

    private static double Reglage(string nom)
    {
        ReglagesLus lus = new DonneesDuJeu(Depot.Racine).LireReglages("agents", NomsDesReglages.Tous);
        return lus.Valeurs.Single(v => v.Nom == nom).Valeur;
    }

    [Fact(DisplayName = "Lot 56, interrupteurs, matchs : la graine 42 éteinte garde l'empreinte d'avant le lot (6adb.4c65.52ef), la 18 aussi (6902.564c.223a) ; avec F (46 lots) la graine 1 garde ebe4.e6ed.25ba ; F + R282 + R283 la change (ad30.c013.39db)")]
    public void InterrupteurMatchs()
    {
        string Match(long graine, bool r282, bool r283, string[]? lots = null)
        {
            PreparationDuMatch preparation = PreparationDuMatch.Preparer(Depot.Racine, null, null);
            var moteur = (MoteurAgents)preparation.Moteur;
            if (lots != null) Interrupteurs.Appliquer(moteur, lots);
            moteur.AvecLeReceveurLanceGardeSaVitesse = r282;
            moteur.AvecLaReprisePartDejaVersLAvant = r283;
            return ((Fin)JournalDuMatch.Jouer(moteur, preparation.Entree(graine, true)).Select(l => l.Ligne).Last()).Empreinte;
        }
        Assert.Equal("6adb.4c65.52ef", Match(42, false, false));
        Assert.Equal("6902.564c.223a", Match(18, false, false));
        Assert.Equal("ebe4.e6ed.25ba", Match(1, false, false, LotsDeLEnsemble()));
        Assert.Equal("ad30.c013.39db", Match(1, true, true, LotsDeLEnsemble()));
    }

    [Fact(DisplayName = "Lot 56, les clés « r282-le-receveur-lance-garde-sa-vitesse » et « r283-la-reprise-part-deja-vers-l-avant » allument chacune son interrupteur seul ; le plan « lot-56 » existe (6 configurations) ; les trois valeurs sont lues dans le fichier (3 m/s ; 45° ; 0,9)")]
    public void Cles_Plan_Reglages()
    {
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Assert.False(m.AvecLeReceveurLanceGardeSaVitesse);
        Assert.False(m.AvecLaReprisePartDejaVersLAvant);
        Interrupteurs.Appliquer(m, new[] { "r282-le-receveur-lance-garde-sa-vitesse" });
        Assert.True(m.AvecLeReceveurLanceGardeSaVitesse);
        Assert.False(m.AvecLaReprisePartDejaVersLAvant);
        var n = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Interrupteurs.Appliquer(n, new[] { "r283-la-reprise-part-deja-vers-l-avant" });
        Assert.False(n.AvecLeReceveurLanceGardeSaVitesse);
        Assert.True(n.AvecLaReprisePartDejaVersLAvant);
        Assert.False(n.AvecLePorteurGardeSonAxe);
        Assert.Contains("lot-56", Plans.Noms);
        Assert.Equal(6, Plans.Construire("lot-56", Arguments.Lire("balayage", Array.Empty<string>(), new[] { "--lots" }, Array.Empty<string>()), PreparationDuMatch.Preparer(Depot.Racine, "agents", "base")).Count);
        Assert.Equal(new InterrupteursDuLot56(false, false), InterrupteursDuLot56.Eteints);
        Assert.Equal(new[] { "reception.vitesse_min", "reception.angle_max", "reception.vitesse_gardee" }, InterrupteursDuLot56.ReglagesLusParLaPhysique);
        Assert.All(InterrupteursDuLot56.ReglagesLusParLaPhysique, nom => Assert.Contains(nom, NomsDesReglages.Tous));
        Assert.Equal(3.0, Reglage("reception.vitesse_min"), 9);
        Assert.Equal(45.0, Reglage("reception.angle_max"), 9);
        Assert.Equal(0.9, Reglage("reception.vitesse_gardee"), 9);
    }

    [Theory(DisplayName = "Lot 56, les valeurs refusées : « reception.vitesse_min » à −1, « reception.angle_max » à −1 ou à 181, « reception.vitesse_gardee » à 0 ou à 1,5 arrêtent le match avant de jouer, en français, en nommant la clé et le fichier")]
    [InlineData("reception.vitesse_min", -1.0)]
    [InlineData("reception.angle_max", -1.0)]
    [InlineData("reception.angle_max", 181.0)]
    [InlineData("reception.vitesse_gardee", 0.0)]
    [InlineData("reception.vitesse_gardee", 1.5)]
    public void ValeurRefusee(string cle, double valeur)
    {
        string racine = Depot.CopieDesDonnees();
        try
        {
            string chemin = Path.Combine(racine, "donnees", "situations", "s125.json");
            JsonObject o = JsonNode.Parse(File.ReadAllText(chemin))!.AsObject();
            o["reglages"] = new JsonObject { [cle] = valeur };
            File.WriteAllText(chemin, o.ToJsonString());
            var donnees = new DonneesDuJeu(racine);
            var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
            ErreurDEntree e = Assert.Throws<ErreurDEntree>(() => JournalDuMatch.Jouer(m, CommandeSituation.Entree(donnees, m, donnees.LireSituation("s125"), 1)).Select(l => l.Ligne).ToList());
            Assert.Contains(cle, e.Message);
            Assert.Contains("donnees/reglages/agents.json", e.Message);
        }
        finally
        {
            try { Directory.Delete(racine, recursive: true); } catch (IOException) { }
        }
    }
}
