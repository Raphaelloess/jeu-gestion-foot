using System.Text.RegularExpressions;
using Jeu.Noyau;
using Xunit;

namespace Jeu.Tests.Noyau;

public class TestsDeLEmpreinteEtDesLongueurs
{
    [Fact(DisplayName = "Empreinte : valeur de référence publiée (SHA-256 de « abc », norme FIPS 180 ; citée de mémoire, non relue)")]
    public void Empreinte_ValeurDeReference()
    {
        // SHA-256("abc") commence par ba7816bf 8f01cfea…
        Assert.Equal("ba78.16bf.8f01", Empreinte.DeTexte("abc"));
    }

    [Fact(DisplayName = "Empreinte : une seule forme courte, trois groupes de quatre caractères")]
    public void Empreinte_Forme()
    {
        Assert.Matches(new Regex("^[0-9a-f]{4}\\.[0-9a-f]{4}\\.[0-9a-f]{4}$"), Empreinte.DeTexte("Équipe A"));
        Assert.Equal(Empreinte.DeTexte("a\nb\n"), Empreinte.DeLignes(new[] { "a", "b" }));
        Assert.NotEqual(Empreinte.DeTexte("a"), Empreinte.DeTexte("b"));
        using var calcul = new CalculDEmpreinte();
        calcul.AjouterLigne("a");
        calcul.AjouterLigne("b");
        Assert.Equal(Empreinte.DeTexte("a\nb\n"), calcul.Terminer());
    }

    [Theory(DisplayName = "Longueurs : les mètres passent en centimètres entiers et s'écrivent avec deux décimales et un point")]
    [InlineData(-45.0, -4500L, "-45.00")]
    [InlineData(0.0, 0L, "0.00")]
    [InlineData(1.2, 120L, "1.20")]
    [InlineData(-3.45, -345L, "-3.45")]
    [InlineData(0.054, 5L, "0.05")]
    [InlineData(-0.056, -6L, "-0.06")]
    [InlineData(52.4999, 5250L, "52.50")]
    [InlineData(105.0, 10500L, "105.00")]
    public void Longueurs(double metres, long centimetres, string texte)
    {
        Assert.Equal(centimetres, Geometrie.EnCentimetres(metres));
        Assert.Equal(texte, Geometrie.TexteEnMetres(centimetres));
    }

    [Fact(DisplayName = "Longueurs : une longueur non numérique est refusée")]
    public void Longueur_NonNumerique() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Geometrie.EnCentimetres(double.NaN));
}
