using System.Text;
using Jeu.Noyau;
using Xunit;

namespace Jeu.Tests.Noyau;

public class TestsDesMaths
{
    private const double Tolerance = 1e-12;

    [Theory(DisplayName = "Maths : sinus et cosinus sont justes sur des valeurs connues")]
    [InlineData(0.0, 0.0, 1.0)]
    [InlineData(1.0, 0.8414709848078965, 0.5403023058681398)]
    [InlineData(-2.5, -0.5984721441039565, -0.8011436155469337)]
    [InlineData(100.0, -0.5063656411097588, 0.8623188722876839)]
    [InlineData(1000.0, 0.8268795405320025, 0.5623790762907029)]
    public void SinusCosinus_ValeursConnues(double angle, double sinus, double cosinus)
    {
        Assert.Equal(sinus, Maths.Sinus(angle), Tolerance);
        Assert.Equal(cosinus, Maths.Cosinus(angle), Tolerance);
    }

    [Fact(DisplayName = "Maths : angles remarquables et racine")]
    public void AnglesRemarquables()
    {
        Assert.Equal(0.5, Maths.Sinus(Maths.Pi / 6.0), Tolerance);
        Assert.Equal(1.0, Maths.Sinus(Maths.Pi / 2.0), Tolerance);
        Assert.Equal(0.5, Maths.Cosinus(Maths.Pi / 3.0), Tolerance);
        Assert.Equal(-1.0, Maths.Cosinus(Maths.Pi), Tolerance);
        Assert.Equal(0.0, Maths.Sinus(Maths.DeuxPi), Tolerance);
        Assert.Equal(1.4142135623730951, Maths.Racine(2.0), Tolerance);
        Assert.Equal(12.0, Maths.Racine(144.0));
    }

    [Fact(DisplayName = "Maths : sinus et cosinus suivent ceux du langage à la tolérance près, sur une grille")]
    public void SinusCosinus_ContreLeLangage()
    {
        // Les fonctions du langage ne servent ici que de témoin, avec une tolérance : jamais dans la simulation.
        foreach (double x in Grille())
        {
            Assert.Equal(Math.Sin(x), Maths.Sinus(x), Tolerance);
            Assert.Equal(Math.Cos(x), Maths.Cosinus(x), Tolerance);
        }
        foreach (double x in new[] { -999999.5, -12345.678, 54321.0123, 999999.5 })
        {
            Assert.Equal(Math.Sin(x), Maths.Sinus(x), 1e-9);
            Assert.Equal(Math.Cos(x), Maths.Cosinus(x), 1e-9);
        }
    }

    [Fact(DisplayName = "Maths : empreinte au bit près sur la grille de référence (identique sur toute machine)")]
    public void Empreinte_AuBitPres()
    {
        var sb = new StringBuilder();
        foreach (double x in Grille())
        {
            Valeur.EcrireBitsDUnReel(sb, Maths.Sinus(x));
            Valeur.EcrireBitsDUnReel(sb, Maths.Cosinus(x));
            Valeur.EcrireBitsDUnReel(sb, Maths.Racine(Maths.Absolu(x)));
            sb.Append('\n');
        }
        string calculee = Empreinte.DeTexte(sb.ToString());
        Valeur reference = Valeur.LireJson(File.ReadAllText(Depot.Chemin("tests", "references", "mathematiques.json")));
        string attendue = reference.Chercher("empreinte_de_la_grille")!.EnTexte();
        Assert.True(attendue == calculee,
            $"Les mathématiques du Noyau ne donnent pas les mêmes résultats au bit près que sur la machine de référence (Linux). " +
            $"Attendu : {attendue}. Obtenu sur cette machine : {calculee}. " +
            "C'est le cas prévu par le plan technique (« Deux machines dès le socle ») : copie ce message et donne-le au CEO.");
    }

    /// <summary>La grille fixe : 8 001 angles entre −1 500 et +1 500 environ, sans régularité simple.</summary>
    private static IEnumerable<double> Grille()
    {
        for (int i = -4000; i <= 4000; i++)
            yield return i * 0.37 + i * i * 0.00001 + 0.123456789;
    }

    [Fact(DisplayName = "Maths : un angle hors bornes ou non numérique est refusé")]
    public void HorsBornes_Refuse()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Maths.Sinus(Maths.AngleMax * 2));
        Assert.Throws<ArgumentOutOfRangeException>(() => Maths.Cosinus(double.NaN));
        Assert.Throws<ArgumentOutOfRangeException>(() => Maths.Racine(-1.0));
        Assert.Throws<ArgumentOutOfRangeException>(() => Maths.Arrondir(double.PositiveInfinity));
    }

    [Fact(DisplayName = "Maths : l'arrondi va au plus proche, le demi s'éloigne de zéro")]
    public void Arrondi()
    {
        Assert.Equal(2, Maths.Arrondir(1.5));
        Assert.Equal(-2, Maths.Arrondir(-1.5));
        Assert.Equal(1, Maths.Arrondir(1.4999));
        Assert.Equal(0, Maths.Arrondir(-0.4));
        Assert.Equal(3.0, Maths.Borner(7.0, -3.0, 3.0));
        Assert.Equal(2.5, Maths.Absolu(-2.5));
    }
}
