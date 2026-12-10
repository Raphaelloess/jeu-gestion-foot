using System.Text;
using Jeu.Noyau;
using Xunit;

namespace Jeu.Tests.Noyau;

/// <summary>
/// Tâche 1.0a (demande 6) : le logarithme du Noyau et le tirage « z plafonné » de loi normale.
/// Les valeurs exactes sont figées dans tests/references/loi-normale.json (référence nouvelle : celle
/// des mathématiques, 7116.c4ba.06ec, ne bouge pas).
/// </summary>
public class TestsDeLaLoiNormale
{
    [Theory(DisplayName = "Maths : le logarithme est juste sur des valeurs connues")]
    [InlineData(1.0, 0.0)]
    [InlineData(2.0, 0.6931471805599453)]
    [InlineData(0.5, -0.6931471805599453)]
    [InlineData(2.718281828459045, 1.0)]
    [InlineData(10.0, 2.302585092994046)]
    [InlineData(1e-300, -690.7755278982137)]
    [InlineData(1e300, 690.7755278982137)]
    [InlineData(4.9e-324, -744.4400719213812)]
    public void Logarithme_ValeursConnues(double x, double attendu)
    {
        Assert.Equal(attendu, Maths.Logarithme(x), 1e-12);
    }

    [Fact(DisplayName = "Maths : le logarithme suit celui du langage à la tolérance près, sur une grille")]
    public void Logarithme_ContreLeLangage()
    {
        // Le logarithme du langage ne sert ici que de témoin, avec une tolérance relative : jamais dans la simulation.
        foreach (double x in GrilleDuLogarithme())
        {
            double attendu = Math.Log(x);
            double obtenu = Maths.Logarithme(x);
            Assert.True(Math.Abs(obtenu - attendu) <= 4e-16 * Math.Max(1.0, Math.Abs(attendu)),
                $"ln({x:R}) : attendu {attendu:R}, obtenu {obtenu:R}.");
        }
    }

    [Theory(DisplayName = "Maths : le logarithme refuse zéro, un nombre négatif, l'infini et une valeur non numérique")]
    [InlineData(0.0)]
    [InlineData(-1.0)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NaN)]
    public void Logarithme_Refuse(double x)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Maths.Logarithme(x));
    }

    [Fact(DisplayName = "Hasard : le tirage z reste entre −3 et +3, atteint ces bornes, et a la moyenne 0 et l'écart type 1 d'une loi normale")]
    public void Normale_BornesEtForme()
    {
        Hasard h = Hasard.Flux(42, "physique");
        const int n = 200000;
        double somme = 0.0, sommeDesCarres = 0.0;
        int auPlafond = 0, entreMoinsUnEtUn = 0;
        for (int i = 0; i < n; i++)
        {
            double z = h.NormalePlafonnee();
            Assert.InRange(z, -3.0, 3.0);
            if (z == 3.0 || z == -3.0) auPlafond++;
            if (z > -1.0 && z < 1.0) entreMoinsUnEtUn++;
            somme += z;
            sommeDesCarres += z * z;
        }
        double moyenne = somme / n;
        double variance = sommeDesCarres / n - moyenne * moyenne;
        Assert.InRange(moyenne, -0.01, 0.01);
        // Coupée à 3, la variance d'une loi normale vaut un peu moins de 1 (environ 0,987 à 0,99).
        Assert.InRange(variance, 0.975, 1.0);
        // Hors de [−3, 3] : 0,27 % des tirages d'une loi normale, ramenés sur les bornes.
        Assert.InRange(auPlafond, 350, 750);
        // Entre −1 et +1 : 68,3 % des tirages.
        Assert.InRange(entreMoinsUnEtUn / (double)n, 0.678, 0.688);
    }

    [Fact(DisplayName = "Hasard : un tirage z consomme toujours exactement deux tirages du flux, quelle que soit sa valeur")]
    public void Normale_DeuxTiragesParZ()
    {
        Hasard a = Hasard.Flux(7, "physique"), b = Hasard.Flux(7, "physique");
        for (int i = 0; i < 5000; i++)
        {
            a.NormalePlafonnee();
            b.Suivant();
            b.Suivant();
            Assert.Equal(a.Suivant(), b.Suivant());
        }
    }

    [Fact(DisplayName = "Hasard : la coupure de la loi normale est la constante fixe 3 du Noyau")]
    public void Normale_Coupure()
    {
        Assert.Equal(3.0, Hasard.CoupureDeLaLoiNormale);
    }

    [Fact(DisplayName = "Hasard : logarithme et loi normale donnent au bit près les valeurs de la référence (identiques sur toute machine)")]
    public void Empreintes_AuBitPres()
    {
        Valeur reference = Valeur.LireJson(File.ReadAllText(Depot.Chemin("tests", "references", "loi-normale.json")));
        string logarithme = EmpreinteDuLogarithme(), normale = EmpreinteDesTirages();
        string attenduLog = reference.Chercher("empreinte_du_logarithme")!.EnTexte();
        string attenduNormale = reference.Chercher("empreinte_des_tirages")!.EnTexte();
        Assert.True(attenduLog == logarithme && attenduNormale == normale,
            "Le logarithme ou la loi normale du Noyau ne donnent pas les mêmes résultats au bit près que sur la machine de référence (Linux). " +
            $"Logarithme : attendu {attenduLog}, obtenu {logarithme}. Loi normale : attendu {attenduNormale}, obtenu {normale}. " +
            "C'est le cas prévu par le plan technique (« Deux machines dès le socle ») : copie ce message et donne-le au CEO.");
    }

    private static string EmpreinteDuLogarithme()
    {
        var sb = new StringBuilder();
        foreach (double x in GrilleDuLogarithme())
        {
            Valeur.EcrireBitsDUnReel(sb, Maths.Logarithme(x));
            sb.Append('\n');
        }
        return Empreinte.DeTexte(sb.ToString());
    }

    /// <summary>Les 10 000 premiers z de chacun des trois flux de la graine 42.</summary>
    private static string EmpreinteDesTirages()
    {
        var sb = new StringBuilder();
        foreach (string flux in new[] { "decision", "physique", "arbitre" })
        {
            Hasard h = Hasard.Flux(42, flux);
            for (int i = 0; i < 10000; i++)
            {
                Valeur.EcrireBitsDUnReel(sb, h.NormalePlafonnee());
                sb.Append('\n');
            }
        }
        return Empreinte.DeTexte(sb.ToString());
    }

    /// <summary>
    /// La grille fixe du logarithme : des nombres de 1e-320 à 1e+300 environ, sans régularité simple,
    /// plus les nombres de ]0, 1] que la loi normale emploie (multiples de 2 puissance −53).
    /// </summary>
    private static IEnumerable<double> GrilleDuLogarithme()
    {
        double x = 1e-320;
        while (x < 1e300)
        {
            yield return x;
            x = x * 1.37 + 1e-321;
        }
        for (int i = 1; i <= 4000; i++) yield return i * 0.000249 + 0.0000001;
        Hasard h = Hasard.DepuisGraine(2026);
        for (int i = 0; i < 4000; i++) yield return 1.0 - h.Unite();
    }
}
