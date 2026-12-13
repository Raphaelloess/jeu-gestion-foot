using Jeu.Match.Agents.Etat;
using Jeu.Match.Agents.Physique;
using Xunit;

namespace Jeu.Tests.Agents;

/// <summary>
/// P14 (mesure du 2026-12-13, « la vitesse du lot ») : la course rejouée par R57 (« là en attaque », « n_attente ») a été
/// accélérée sans changer un seul résultat. Ce test le prouve : sur des milliers de cas tirés au sort (départ à l'arrêt ou
/// lancé, près des lignes ou au milieu, cible proche ou lointaine, joueur de champ ou gardien), la version rapide rend
/// exactement ce que rend la lecture lente d'avant (le joueur copié, tous les pas passés par DeplacerLeJoueur, aucun raccourci).
/// </summary>
public partial class TestsDuBallonJoue
{
    [Fact(DisplayName = "P14 : la course d'une copie rejouée par R57 (NAttente, LaEnAttaque) rend exactement ce que rendait la lecture lente d'avant, sur 6 000 cas tirés au sort")]
    public void P14_LaCopieRapideRendLeMemeResultat()
    {
        Suivi s = JouerEnLisantLEtat(Depot.Racine, "A", 10, situation: "s23");
        PhysiqueDuPas p = s.Physique;
        var hasard = new Random(14);
        double Entre(double a, double b) => a + (b - a) * hasard.NextDouble();
        int nulsAttente = 0, vraisAttaque = 0, total = 0;
        for (int cas = 0; cas < 6000; cas++)
        {
            // Un joueur : position (parfois contre une ligne), vitesse (parfois dépassant la sienne), gardien une fois sur dix.
            double x = hasard.Next(4) == 0 ? (hasard.Next(2) == 0 ? -1 : 1) * Entre(51.0, 52.5) : Entre(-52.5, 52.5);
            double y = hasard.Next(4) == 0 ? (hasard.Next(2) == 0 ? -1 : 1) * Entre(33.0, 34.0) : Entre(-34.0, 34.0);
            double vitesse = hasard.Next(3) == 0 ? 0.0 : Entre(0.0, 9.0), angle = Entre(0.0, 6.283185307179586);
            JoueurVu vu = s.Vu with { X = x, Y = y, Vx = vitesse * Math.Cos(angle), Vy = vitesse * Math.Sin(angle), EstGardien = hasard.Next(10) == 0 };
            // Une cible à quelques mètres ou plus loin, un pas k de 0 à 40, un début de segment à un pas de ballon de la cible.
            double distance = hasard.Next(3) == 0 ? Entre(0.0, 3.0) : Entre(0.0, 30.0), cap = Entre(0.0, 6.283185307179586);
            double qx = x + distance * Math.Cos(cap), qy = y + distance * Math.Sin(cap);
            double pas = Entre(0.0, 1.5), direction = Entre(0.0, 6.283185307179586);
            double debutX = qx - pas * Math.Cos(direction), debutY = qy - pas * Math.Sin(direction);
            long k = hasard.Next(41);

            int? attente = p.NAttente(s.Etat, vu, qx, qy, k);
            Assert.Equal(p.NAttenteDeReference(s.Etat, vu, qx, qy, k), attente);
            bool la = p.LaEnAttaque(s.Etat, vu, qx, qy, debutX, debutY, k);
            Assert.Equal(p.LaEnAttaqueDeReference(s.Etat, vu, qx, qy, debutX, debutY, k), la);
            total++;
            if (attente == null) nulsAttente++;
            if (la) vraisAttaque++;
        }
        // Le tirage n'est pas vide de sens : il y a des cas où la copie arrive et des cas où elle n'arrive pas.
        Assert.InRange(nulsAttente, 500, total - 500);
        Assert.InRange(vraisAttaque, 100, total - 500);
    }

    [Fact(DisplayName = "P14 : le raccourci resserré (portée par pas, vitesse bornée) ne dépasse jamais la vraie course de la lecture lente, et rend le même résultat, sur 6 000 cas tirés au sort")]
    public void P14_LeRaccourciResserreEstExact()
    {
        Suivi s = JouerEnLisantLEtat(Depot.Racine, "A", 10, situation: "s23");
        PhysiqueDuPas p = s.Physique;
        var hasard = new Random(1414);
        double Entre(double a, double b) => a + (b - a) * hasard.NextDouble();
        int comparees = 0;
        for (int cas = 0; cas < 6000; cas++)
        {
            double x = hasard.Next(4) == 0 ? (hasard.Next(2) == 0 ? -1 : 1) * Entre(51.0, 52.5) : Entre(-52.5, 52.5);
            double y = hasard.Next(4) == 0 ? (hasard.Next(2) == 0 ? -1 : 1) * Entre(33.0, 34.0) : Entre(-34.0, 34.0);
            // Des vitesses de départ de 0 jusqu'au-delà de la vitesse maximale (ce qui rend PlusVite plus grand que la vitesse maximale).
            double vitesse = hasard.Next(3) == 0 ? 0.0 : Entre(0.0, 11.0), angle = Entre(0.0, 6.283185307179586);
            JoueurVu vu = s.Vu with { X = x, Y = y, Vx = vitesse * Math.Cos(angle), Vy = vitesse * Math.Sin(angle), EstGardien = hasard.Next(10) == 0 };
            double distance = hasard.Next(3) == 0 ? Entre(0.0, 3.0) : Entre(0.0, 40.0), cap = Entre(0.0, 6.283185307179586);
            double qx = x + distance * Math.Cos(cap), qy = y + distance * Math.Sin(cap);
            double pas = Entre(0.0, 1.5), direction = Entre(0.0, 6.283185307179586);
            double debutX = qx - pas * Math.Cos(direction), debutY = qy - pas * Math.Sin(direction);
            int k = 1 + hasard.Next(40);

            // 1. À chaque pas n, la vraie course (avec et sans freinage) n'a pas couvert plus que la portée resserrée du pas n.
            double[] portees = p.PorteesResserreesPourUnTest(vu, k);
            foreach (bool sansFreinage in new[] { false, true })
            {
                double[] vraies = p.DistancesParcouruesDeReference(s.Etat, vu, qx, qy, k, sansFreinage);
                for (int n = 0; n < k; n++) Assert.True(vraies[n] <= portees[n], $"cas {cas}, pas {n + 1}, sansFreinage {sansFreinage} : {vraies[n]} > {portees[n]}");
            }
            // 2. Avec ce raccourci au pas k, les deux réponses sont celles de la lecture lente.
            Assert.Equal(p.NAttenteDeReference(s.Etat, vu, qx, qy, k), p.NAttenteResserreePourUnTest(s.Etat, vu, qx, qy, k));
            Assert.Equal(p.LaEnAttaqueDeReference(s.Etat, vu, qx, qy, debutX, debutY, k), p.LaEnAttaqueResserreePourUnTest(s.Etat, vu, qx, qy, debutX, debutY, k));
            comparees++;
        }
        Assert.Equal(6000, comparees);
    }

    [Fact(DisplayName = "P14 : Placement.Ouverture (segment calculé une fois) rend exactement le plus petit des DistanceAuSegment, plafonné au couloir, sur 6 000 cas tirés au sort")]
    public void P14_OuvertureEgaleLeDistanceAuSegment()
    {
        var hasard = new Random(2727);
        double Entre(double a, double b) => a + (b - a) * hasard.NextDouble();
        for (int cas = 0; cas < 6000; cas++)
        {
            double bu = Entre(0.0, 105.0), bv = Entre(0.0, 68.0);
            // Un candidat parfois confondu avec le ballon (segment réduit à un point).
            double cu = hasard.Next(10) == 0 ? bu : Entre(0.0, 105.0), cv = hasard.Next(10) == 0 ? bv : Entre(0.0, 68.0);
            double couloir = Entre(0.5, 6.0);
            var adversaires = new List<(double U, double V)>();
            for (int a = hasard.Next(11); a > 0; a--) adversaires.Add((Entre(0.0, 105.0), Entre(0.0, 68.0)));
            double attendu = couloir;
            foreach ((double u, double v) in adversaires)
            {
                double d = Jeu.Match.Agents.Decision.Placement.DistanceAuSegment(u, v, bu, bv, cu, cv);
                if (d < attendu) attendu = d;
            }
            Assert.Equal(attendu, Jeu.Match.Agents.Decision.Placement.Ouverture(cu, cv, bu, bv, adversaires, couloir));
        }
    }
}
