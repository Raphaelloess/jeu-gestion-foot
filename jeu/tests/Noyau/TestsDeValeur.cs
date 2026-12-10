using Jeu.Noyau;
using Xunit;

namespace Jeu.Tests.Noyau;

public class TestsDeValeur
{
    [Fact(DisplayName = "Valeur : lecture puis écriture d'un JSON redonne le même texte")]
    public void AllerRetour()
    {
        const string texte = "{\"a\":1,\"b\":-12.50,\"c\":\"Équipe \\\"A\\\"\",\"d\":[1,null,true,{\"e\":[]}],\"f\":null,\"g\":9007199254740991}";
        Assert.Equal(texte, Valeur.LireJson(texte).EnJson());
    }

    [Fact(DisplayName = "Valeur : les trois sortes de nombres donnent la même valeur")]
    public void Nombres()
    {
        Assert.Equal(SorteDeValeur.Entier, Valeur.LireJson("12").Sorte);
        Assert.Equal(SorteDeValeur.Fixe, Valeur.LireJson("12.50").Sorte);
        Assert.Equal(SorteDeValeur.Reel, Valeur.LireJson("1.25e1").Sorte);
        Assert.Equal(12.5, Valeur.LireJson("12.50").EnReel());
        Assert.Equal(12.5, Valeur.LireJson("1.25e1").EnReel());
        Assert.Equal(0.1, Valeur.LireJson("0.1").EnReel());
        Assert.Equal(-0.35, Valeur.LireJson("-0.35").EnReel());
        Assert.Equal(-1250, Valeur.LireJson("-12.50").Mantisse);
    }

    [Fact(DisplayName = "Valeur : un nombre réel ne s'écrit pas dans un journal")]
    public void ReelRefuse() =>
        Assert.Throws<InvalidOperationException>(() => Valeur.Liste(new[] { Valeur.Reel(0.1) }).EnJson());

    [Theory(DisplayName = "Valeur : un JSON mal formé est refusé avec le numéro de la ligne")]
    [InlineData("{\n  \"a\": 1,\n  \"b\": 2,\n}", 4)]
    [InlineData("{\n  \"a\": 1,5\n}", 2)]
    [InlineData("{\n  \"a\": 1\n", 3)]
    [InlineData("{\n \"a\": 1,\n \"a\": 2\n}", 3)]
    [InlineData("{\n // commentaire\n \"a\": 1\n}", 2)]
    public void MalForme(string texte, long ligne)
    {
        ErreurDeJson e = Assert.Throws<ErreurDeJson>(() => Valeur.LireJson(texte));
        Assert.Equal(ligne, e.Ligne);
    }

    [Fact(DisplayName = "Valeur : la forme canonique ne dépend ni de l'ordre des clés, ni des espaces, ni des fins de ligne, ni de l'écriture d'un nombre")]
    public void Canonique()
    {
        string a = Valeur.LireJson("{\"x\": 1.0,\n \"y\": [1, 2], \"z\": null}").Canonique();
        string b = Valeur.LireJson("{\"z\":null,\r\n\"y\":[1.00,2],\"x\":1}").Canonique();
        Assert.Equal(a, b);
        Assert.NotEqual(a, Valeur.LireJson("{\"x\":1.5,\"y\":[1,2],\"z\":null}").Canonique());
        Assert.NotEqual(a, Valeur.LireJson("{\"x\":1,\"y\":[2,1],\"z\":null}").Canonique());
    }
}
