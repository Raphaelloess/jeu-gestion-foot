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
/// Lot 60 « la course du porteur avec le ballon, suite » (R290 : l'attente en course ne s'arrête pas net ; R291 : le porteur libre court à sa vitesse réelle avec le ballon ; Physique/LeLot60.cs).
/// Une situation « essai » : un seul joueur de A, A7 (ou le gardien A1), tient le ballon depuis le pas 0 et court à (vx0 ; vy0) m/s depuis (x0 ; 0) ; un adversaire de B (B5) peut être posé à un point donné.
/// La décision d'essai donne TEMPORISER et CONDUIRE aux pas demandés, rien ailleurs. Les trames de A7 donnent sa vitesse à chaque pas (distance entre deux trames divisée par 0,1 s).
/// Les points d'une situation sont dans le repère du fichier (u de 0 à 105 le long du terrain, v de −34 à 34) : le porteur part de u = 10, au point (−42,5 ; 0) des trames. Seuls les joueurs écrits dans la
/// situation existent : sans B5, le porteur n'a aucun adversaire, donc il est libre.
/// </summary>
public class TestsDuLot60
{
    private readonly ITestOutputHelper _sortie;

    public TestsDuLot60(ITestOutputHelper sortie) => _sortie = sortie;

    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    private static string[] LotsDeK14() =>
        File.ReadAllText(Path.Combine(Depot.Racine, "..", "qualite", "balayage", "2026-12-23", "candidate-ensemble-3.txt")).Trim().Split(',');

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

    private sealed record Course(double[] X, double[] Y)
    {
        public double Vitesse(int pas) => Maths.Racine((X[pas] - X[pas - 1]) * (X[pas] - X[pas - 1]) + (Y[pas] - Y[pas - 1]) * (Y[pas] - Y[pas - 1])) / 0.1;
        /// <summary>La vitesse moyenne de A7 entre les pas « de » et « a » : les positions des trames sont au centimètre, la vitesse d'un seul pas n'a que 0,1 m/s de précision, celle-ci 0,01 m/s sur 10 pas.</summary>
        public double Moyenne(int de, int a) => (X[a] - X[de]) / ((a - de) * 0.1);
        /// <summary>La vitesse moyenne de A7 entre les pas « de » et « a », sur le chemin à vol d'oiseau (course droite) : pour une course qui n'est pas sur un axe.</summary>
        public double MoyenneDroite(int de, int a) => Maths.Racine((X[a] - X[de]) * (X[a] - X[de]) + (Y[a] - Y[de]) * (Y[a] - Y[de])) / ((a - de) * 0.1);
    }

    /// <summary>
    /// Le porteur (A7, ou A1 si « numero » vaut 1) tient le ballon depuis le pas 0 et court à (vx0 ; vy0) m/s depuis (x0 ; 0). « pasTemporiser » : le pas où la décision d'essai donne TEMPORISER (−1 : jamais) ;
    /// « pasConduire » : le pas où elle donne CONDUIRE vers (1 ; 0), puis tous les 5 pas comme la Décision (−1 : jamais). « adversaire » : la place de B5, s'il y en a un. Rien ailleurs.
    /// </summary>
    private static Course Courir(int duree, bool r290, bool r291, double vx0 = 6.0, double x0 = 10.0, int pasTemporiser = -1, int pasConduire = -1,
        (double X, double Y)? adversaire = null, int numero = 7, int numeroAdversaire = 5, double vy0 = 0.0, params (string Cle, double Valeur)[] reglages)
    {
        string racine = Depot.CopieDesDonnees();
        try
        {
            string r = reglages.Length == 0 ? "" : ", \"reglages\": { " + string.Join(", ", reglages.Select(g => $"\"{g.Cle}\": {F(g.Valeur)}")) + " }";
            string autre = adversaire is { } a
                ? $", {{ \"equipe\": \"B\", \"numero\": {numeroAdversaire}, \"statut\": \"libre\", \"position\": [{F(a.X)}, {F(a.Y)}], \"poste\": null, \"vitesse\": [0, 0], \"cible\": null, \"allure\": null, \"geste\": null, \"attributs\": {{}} }}"
                : "";
            File.WriteAllText(Path.Combine(racine, "donnees", "situations", "essai.json"),
                "{ \"version_format\": 1, \"format\": \"situation-de-test\", \"nom\": \"essai\", \"moteur\": \"agents\", \"description\": \"Situation écrite par un test du lot 60.\"" + r + ", " +
                "\"equipes\": { \"A\": { \"equipe\": \"equipe-a\", \"tactique\": \"base-442-rayon-1\" }, \"B\": { \"equipe\": \"equipe-b\", \"tactique\": \"base-442-rayon-1\" } }, " +
                $"\"terrain\": {{ \"longueur\": 105, \"largeur\": 68 }}, \"duree\": {duree}, \"possession\": \"A\", " +
                $"\"ballon\": {{ \"etat\": \"tenu\", \"porteur\": {{ \"equipe\": \"A\", \"numero\": {numero} }}, \"position\": null, \"hauteur\": 0, \"vitesse\": [0, 0, 0], \"remise\": null }}, " +
                $"\"joueurs\": [ {{ \"equipe\": \"A\", \"numero\": {numero}, \"statut\": \"libre\", \"position\": [{F(x0)}, 0], \"poste\": null, \"vitesse\": [{F(vx0)}, {F(vy0)}], \"cible\": null, \"allure\": null, \"geste\": null, \"attributs\": {{}} }}{autre} ], " +
                "\"deplacements\": [], \"affichage\": { \"pastille\": null, \"hauteur_du_ballon\": true } }");
            var decision = new DecisionDEssai((photo, j) =>
            {
                if (!photo.EstPorteur(j)) return Rester(j);
                if (photo.Pas == pasTemporiser) return Rester(j, new Geste("TEMPORISER", Valeur.ObjetVide));
                if (pasConduire >= 0 && photo.Pas >= pasConduire && (photo.Pas - pasConduire) % 5 == 0) return Rester(j, Conduire(1.0, 0.0));
                return Rester(j);
            });
            var moteur = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus, decision) { AvecLAttenteEnCourseNeSArretePas = r290, AvecLePorteurLibreCourtAVitesseReelle = r291 };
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

    // ------------------------------------------------------------------ R290

    [Fact(DisplayName = "R290, l'attente en course ne s'arrête pas net : A7 court à 6 m/s et temporise au pas 0, sans adversaire ; éteinte, il freine de 0,6 m/s par pas jusqu'à l'arrêt (0 au pas 10) ; allumée, il ralentit de 0,6 m/s par pas jusqu'à 2,0 m/s (le trot) et les garde, droit devant")]
    public void R290LAttenteEnCourse()
    {
        Course eteinte = Courir(14, false, false, pasTemporiser: 0);
        Course allumee = Courir(14, true, false, pasTemporiser: 0);
        for (int pas = 1; pas <= 10; pas++) _sortie.WriteLine($"pas {pas} : éteinte {eteinte.Vitesse(pas):F3} m/s, allumée {allumee.Vitesse(pas):F3} m/s");
        for (int pas = 1; pas <= 5; pas++)
        {
            Assert.Equal(6.0 - 0.6 * pas, eteinte.Vitesse(pas), 6);
            Assert.Equal(6.0 - 0.6 * pas, allumee.Vitesse(pas), 6);
        }
        Assert.Equal(0.6, eteinte.Vitesse(9), 6);
        Assert.Equal(0.0, eteinte.Vitesse(10), 9);
        // éteinte, il a dépassé son point d'attente (R61 : « il reste sur place » vise l'endroit du geste) : il y revient, à reculons, après l'arrêt
        Assert.True(eteinte.X[14] < eteinte.X[10] - 0.1, $"{eteinte.X[14]} contre {eteinte.X[10]}");
        for (int pas = 7; pas <= 14; pas++) Assert.Equal(2.0, allumee.Vitesse(pas), 6);
        Assert.Equal(0.0, allumee.Y[14], 9);
        // le point visé à « conduite.distance » devant lui est un cap, pas un arrêt : à 0,3 m il freinerait jusqu'à 1,8 m/s s'il voulait s'y arrêter, il garde 2,0 m/s
        Course pointProche = Courir(14, true, false, pasTemporiser: 0, reglages: ("conduite.distance", 0.3));
        Assert.Equal(2.0, pointProche.Vitesse(10), 6);
        Assert.True(allumee.X[14] > eteinte.X[14] + 1.0, "il a avancé pendant que l'autre s'arrêtait");
    }

    [Theory(DisplayName = "R290, l'attente tient le trot sur tout cap : A7 court à 6 m/s dans une direction qui n'est pas sur un axe (17, 33, 45, 61, 73 ou 89 degrés) et temporise au pas 0, sans adversaire ; allumée, il est à 2,0 m/s du pas 8 au pas 20 (R8 pose la vitesse voulue sur un cap non axial à un dernier chiffre près : sans la marge de calcul, la règle lâchait le porteur arrivé sur le trot, qui s'arrêtait) ; éteinte, il est arrêté au pas 10")]
    [InlineData(17.0)]
    [InlineData(33.0)]
    [InlineData(45.0)]
    [InlineData(61.0)]
    [InlineData(73.0)]
    [InlineData(89.0)]
    public void R290LeTrotSurToutCap(double degres)
    {
        double rad = degres * Math.PI / 180.0;
        double vx = 6.0 * Math.Cos(rad), vy = 6.0 * Math.Sin(rad);
        Course allumee = Courir(24, true, false, vx0: vx, vy0: vy, pasTemporiser: 0);
        Course eteinte = Courir(24, false, false, vx0: vx, vy0: vy, pasTemporiser: 0);
        _sortie.WriteLine($"{degres} degrés : allumée {allumee.MoyenneDroite(8, 20):F3} m/s, éteinte au pas 10 {eteinte.Vitesse(10):F3} m/s");
        Assert.Equal(2.0, allumee.MoyenneDroite(8, 20), 1);
        Assert.Equal(0.0, eteinte.Vitesse(10), 9);
    }

    [Fact(DisplayName = "R290, ce qui l'arrête : un porteur à 1,5 m/s (sous le trot), « attente_course.trot » à 100, un adversaire de champ à 3,2 m avec « attente_course.protection » à 5 m, le gardien qui temporise : la course est celle d'éteinte, au centimètre ; le gardien adverse à 3,2 m ne fait pas protéger le ballon ; avec « attente_course.protection » à 0 le même adversaire ne l'arrête plus")]
    public void R290CeQuiLArrete()
    {
        MemeCourse(Courir(12, false, false, 1.5, pasTemporiser: 0), Courir(12, true, false, 1.5, pasTemporiser: 0), 12);
        MemeCourse(Courir(12, false, false, pasTemporiser: 0), Courir(12, true, false, pasTemporiser: 0, reglages: ("attente_course.trot", 100.0)), 12);
        // l'adversaire B5 à 3,2 m, sous la distance de protection de 5 m : le porteur protège le ballon, il freine sur place comme avant (B5 reste à plus de 1 m du corps : R155 ne joue pas)
        (double, double) proche = (11.0, 3.0);
        Course protege = Courir(12, true, false, pasTemporiser: 0, adversaire: proche, reglages: ("attente_course.protection", 5.0));
        MemeCourse(Courir(12, false, false, pasTemporiser: 0, adversaire: proche, reglages: ("attente_course.protection", 5.0)), protege, 12);
        Course sansProtection = Courir(12, true, false, pasTemporiser: 0, adversaire: proche, reglages: ("attente_course.protection", 0.0));
        Assert.Equal(2.0, sansProtection.Vitesse(10), 6);
        // le gardien ADVERSE à 3,2 m n'est pas un adversaire de champ : il ne fait pas protéger le ballon (le même calcul que plus haut, avec B1 à la place de B5)
        Course devantLeGardien = Courir(12, true, false, pasTemporiser: 0, adversaire: proche, numeroAdversaire: 1, reglages: ("attente_course.protection", 5.0));
        Assert.Equal(2.0, devantLeGardien.Vitesse(10), 6);
        // le gardien qui tient le ballon et temporise n'est pas concerné
        Course g = Courir(12, true, false, pasTemporiser: 0, numero: 1);
        _sortie.WriteLine($"gardien : pas 9 {g.Vitesse(9):F3} m/s");
        MemeCourse(Courir(12, false, false, pasTemporiser: 0, numero: 1), g, 12);
        // et la règle change bien quelque chose dans la scène de référence
        Assert.NotEqual(Courir(12, false, false, pasTemporiser: 0).X[12], Courir(12, true, false, pasTemporiser: 0).X[12]);
    }

    [Fact(DisplayName = "R290, la conduite reprend de l'allure gardée : A7 à 6 m/s temporise au pas 0 puis conduit droit devant au pas 6 ; éteinte, il a 0,0 m/s au pas 9 si rien ne le relance (repart de l'arrêt) ; allumée, il repart de 2,0 m/s et a plus de vitesse 5 pas après")]
    public void R290LaReprise()
    {
        Course eteinte = Courir(20, false, false, pasTemporiser: 0, pasConduire: 10);
        Course allumee = Courir(20, true, false, pasTemporiser: 0, pasConduire: 10);
        for (int pas = 9; pas <= 16; pas++) _sortie.WriteLine($"pas {pas} : éteinte {eteinte.Vitesse(pas):F3} m/s, allumée {allumee.Vitesse(pas):F3} m/s");
        Assert.Equal(0.0, eteinte.Vitesse(10), 9);
        Assert.Equal(2.0, allumee.Vitesse(9), 6);
        Assert.True(allumee.Vitesse(15) > eteinte.Vitesse(15) + 1.0, $"{allumee.Vitesse(15)} contre {eteinte.Vitesse(15)}");
    }

    // ------------------------------------------------------------------ R291

    [Fact(DisplayName = "R291, le porteur libre court à sa vitesse réelle : A7 conduit droit devant (une décision tous les 5 pas) à 5 m/s sans adversaire à 8 m ; éteinte, sa vitesse moyenne des pas 6 à 16 est de 5,57 m/s (plafond de 5,6, un peu de freinage vers D) ; allumée, 6,58 m/s (0,94 × 7) sans perte d'accélération")]
    public void R291LePorteurLibre()
    {
        Course eteinte = Courir(16, false, false, 5.0, pasConduire: 0);
        Course allumee = Courir(16, false, true, 5.0, pasConduire: 0);
        for (int pas = 1; pas <= 12; pas++) _sortie.WriteLine($"pas {pas} : éteinte {eteinte.Vitesse(pas):F3} m/s, allumée {allumee.Vitesse(pas):F3} m/s");
        Assert.InRange(eteinte.Moyenne(6, 16), 5.54, 5.60);
        Assert.InRange(allumee.Moyenne(6, 16), 6.56, 6.60);
        // l'accélération n'est pas réduite : de 5 m/s, 5,35 m/s au pas 1 (à 0,1 près : les positions sont au centimètre) et le plafond est atteint au pas 5
        Assert.InRange(allumee.Vitesse(1), 5.2, 5.5);
        Assert.InRange(allumee.Moyenne(5, 9), 6.4, 6.7);
    }

    [Fact(DisplayName = "R291, ce qui l'arrête : un adversaire de champ à 6,7 m (sous « course_libre.rayon » 8 m), « course_libre.rayon » à 100 (adversaire à 50 m) : la course est celle d'éteinte, au centimètre ; le gardien adverse à 6,7 m ne compte pas ; « course_libre.rayon » à 0 rend libre même avec l'adversaire à 6,7 m ; « course_ballon.part_vitesse » à 0,7 (sous 0,8) ne baisse pas le plafond : 5,6 m/s")]
    public void R291CeQuiLArrete()
    {
        (double, double) devant = (16.0, 3.0);
        MemeCourse(Courir(10, false, false, 5.0, pasConduire: 0, adversaire: devant), Courir(10, false, true, 5.0, pasConduire: 0, adversaire: devant), 10);
        // un adversaire à 50 m : libre avec le rayon de 8 m (le test R291LePorteurLibre), plus libre avec un rayon de 100 m
        (double, double) loin = (60.0, 0.0);
        MemeCourse(Courir(10, false, false, 5.0, pasConduire: 0, adversaire: loin), Courir(10, false, true, 5.0, pasConduire: 0, adversaire: loin, reglages: ("course_libre.rayon", 100.0)), 10);
        Assert.NotEqual(Courir(10, false, false, 5.0, pasConduire: 0, adversaire: loin).X[10], Courir(10, false, true, 5.0, pasConduire: 0, adversaire: loin).X[10]);
        // le gardien ADVERSE à 6,7 m n'est pas un adversaire de champ : le porteur est libre
        Assert.InRange(Courir(16, false, true, 5.0, pasConduire: 0, adversaire: devant, numeroAdversaire: 1).Moyenne(8, 16), 6.5, 6.65);
        Course rayonNul = Courir(16, false, true, 5.0, pasConduire: 0, adversaire: devant, reglages: ("course_libre.rayon", 0.0));
        Assert.InRange(rayonNul.Moyenne(8, 16), 6.5, 6.65);
        Course moinsVite = Courir(16, false, true, 5.0, pasConduire: 0, reglages: ("course_ballon.part_vitesse", 0.7));
        _sortie.WriteLine($"part 0,7 : vitesse moyenne des pas 6 à 16 {moinsVite.Moyenne(6, 16):F3} m/s");
        Assert.InRange(moinsVite.Moyenne(6, 16), 5.57, 5.63);
        // la règle change bien quelque chose dans la scène de référence
        Assert.NotEqual(Courir(10, false, false, 5.0, pasConduire: 0).X[10], Courir(10, false, true, 5.0, pasConduire: 0).X[10]);
    }

    [Fact(DisplayName = "R291, sans freinage pour son point visé : avec « conduite.distance » à 1 m, éteinte le porteur qui conduit freine pour s'arrêter sur D (moins de 5 m/s au pas 1, 4,4 m/s) ; allumée, libre, il accélère (plus de 5,2 m/s)")]
    public void R291SansFreinage()
    {
        Course eteinte = Courir(10, false, false, 5.0, pasConduire: 0, reglages: ("conduite.distance", 1.0));
        Course allumee = Courir(10, false, true, 5.0, pasConduire: 0, reglages: ("conduite.distance", 1.0));
        for (int pas = 1; pas <= 6; pas++) _sortie.WriteLine($"pas {pas} : éteinte {eteinte.Vitesse(pas):F3} m/s, allumée {allumee.Vitesse(pas):F3} m/s");
        Assert.InRange(eteinte.Vitesse(1), 4.2, 4.6);
        Assert.InRange(allumee.Vitesse(1), 5.2, 5.5);
    }

    [Fact(DisplayName = "Lot 60, chaque interrupteur n'éteint que sa règle : R291 seule ne change pas la course de la temporisation (même course qu'éteinte), R290 seule ne change pas la conduite libre (même course qu'éteinte)")]
    public void ChaqueInterrupteurSeul()
    {
        MemeCourse(Courir(12, false, false, pasTemporiser: 0), Courir(12, false, true, pasTemporiser: 0), 12);
        MemeCourse(Courir(12, false, false, 5.0, pasConduire: 0), Courir(12, true, false, 5.0, pasConduire: 0), 12);
        // ensemble, chacune fait son effet : R290 change la temporisation de R291 seule, R291 change la conduite de R290 seule
        Course les2 = Courir(20, true, true, 5.0, pasTemporiser: 0, pasConduire: 6);
        Assert.NotEqual(Courir(20, false, true, 5.0, pasTemporiser: 0, pasConduire: 6).X[20], les2.X[20]);
        Assert.NotEqual(Courir(20, true, false, 5.0, pasTemporiser: 0, pasConduire: 6).X[20], les2.X[20]);
    }

    // ------------------------------------------------------------------ les interrupteurs, les clés, le plan, les valeurs

    private static double Reglage(string nom)
    {
        ReglagesLus lus = new DonneesDuJeu(Depot.Racine).LireReglages("agents", NomsDesReglages.Tous);
        return lus.Valeurs.Single(v => v.Nom == nom).Valeur;
    }

    [Fact(DisplayName = "Lot 60, interrupteurs, matchs : la graine 42 éteinte garde l'empreinte d'avant le lot (6adb.4c65.52ef), la 18 aussi (6902.564c.223a) ; avec K14 (53 lots) la graine 1 garde 4aca.4d75.32b2 ; K14 + R290 + R291 la change (85f2.4d41.9574)")]
    public void InterrupteurMatchs()
    {
        string Match(long graine, bool r290, bool r291, string[]? lots = null)
        {
            PreparationDuMatch preparation = PreparationDuMatch.Preparer(Depot.Racine, null, null);
            var moteur = (MoteurAgents)preparation.Moteur;
            if (lots != null) Interrupteurs.Appliquer(moteur, lots);
            moteur.AvecLAttenteEnCourseNeSArretePas = r290;
            moteur.AvecLePorteurLibreCourtAVitesseReelle = r291;
            return ((Fin)JournalDuMatch.Jouer(moteur, preparation.Entree(graine, true)).Select(l => l.Ligne).Last()).Empreinte;
        }
        Assert.Equal("6adb.4c65.52ef", Match(42, false, false));
        Assert.Equal("6902.564c.223a", Match(18, false, false));
        Assert.Equal("4aca.4d75.32b2", Match(1, false, false, LotsDeK14()));
        Assert.Equal("85f2.4d41.9574", Match(1, true, true, LotsDeK14()));
    }

    [Fact(DisplayName = "Lot 60, les clés « r290-l-attente-en-course-ne-s-arrete-pas » et « r291-le-porteur-libre-court-a-sa-vitesse-avec-ballon » allument chacune son interrupteur seul ; le plan « lot-60 » existe (4 configurations) ; les trois valeurs sont lues dans le fichier (2,0 m/s ; 1,5 m ; 8,0 m)")]
    public void Cles_Plan_Reglages()
    {
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Assert.False(m.AvecLAttenteEnCourseNeSArretePas);
        Assert.False(m.AvecLePorteurLibreCourtAVitesseReelle);
        Interrupteurs.Appliquer(m, new[] { "r290-l-attente-en-course-ne-s-arrete-pas" });
        Assert.True(m.AvecLAttenteEnCourseNeSArretePas);
        Assert.False(m.AvecLePorteurLibreCourtAVitesseReelle);
        var n = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Interrupteurs.Appliquer(n, new[] { "r291-le-porteur-libre-court-a-sa-vitesse-avec-ballon" });
        Assert.False(n.AvecLAttenteEnCourseNeSArretePas);
        Assert.True(n.AvecLePorteurLibreCourtAVitesseReelle);
        Assert.False(n.AvecLeReceveurLanceGardeSaVitesse);
        Assert.Contains("lot-60", Plans.Noms);
        var configurations = Plans.Construire("lot-60", Arguments.Lire("balayage", Array.Empty<string>(), new[] { "--lots" }, Array.Empty<string>()), PreparationDuMatch.Preparer(Depot.Racine, "agents", "base"));
        Assert.Equal(4, configurations.Count);
        // la première est K14 (53 lots), les trois autres y ajoutent R290, R291, puis les deux
        Assert.Equal(53, configurations[0].Lots.Count);
        Assert.Equal(LotsDeK14(), configurations[0].Lots.ToArray());
        Assert.Equal(54, configurations[1].Lots.Count);
        Assert.Equal(54, configurations[2].Lots.Count);
        Assert.Equal(55, configurations[3].Lots.Count);
        Assert.Equal(new InterrupteursDuLot60(false, false), InterrupteursDuLot60.Eteints);
        Assert.Equal(new[] { "attente_course.trot", "attente_course.protection", "course_libre.rayon" }, InterrupteursDuLot60.ReglagesLusParLaPhysique);
        Assert.All(InterrupteursDuLot60.ReglagesLusParLaPhysique, nom => Assert.Contains(nom, NomsDesReglages.Tous));
        Assert.Equal(2.0, Reglage("attente_course.trot"), 9);
        Assert.Equal(1.5, Reglage("attente_course.protection"), 9);
        Assert.Equal(8.0, Reglage("course_libre.rayon"), 9);
    }

    [Theory(DisplayName = "Lot 60, les valeurs refusées : « attente_course.trot » à 0 ou à −1, « attente_course.protection » à −1, « course_libre.rayon » à −1 arrêtent le match avant de jouer, en français, en nommant la clé et le fichier")]
    [InlineData("attente_course.trot", 0.0)]
    [InlineData("attente_course.trot", -1.0)]
    [InlineData("attente_course.protection", -1.0)]
    [InlineData("course_libre.rayon", -1.0)]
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
