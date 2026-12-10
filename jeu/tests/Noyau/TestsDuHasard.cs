using System.Text;
using Jeu.Noyau;
using Xunit;

namespace Jeu.Tests.Noyau;

public class TestsDuHasard
{
    // Valeurs de référence publiées : tests du dépôt public « rust-random/rngs » (rand_xoshiro),
    // fichiers xoshiro256starstar.rs et splitmix64.rs, qui indiquent les avoir produites avec le
    // programme de référence des auteurs (xoshiro256starstar.c et splitmix64.c, Blackman et Vigna).
    // Relues en ligne le 2026-12-10.

    [Fact(DisplayName = "Hasard : xoshiro256** donne les valeurs de référence publiées")]
    public void Xoshiro_ValeursDeReference()
    {
        Hasard h = Hasard.DepuisEtat(1, 2, 3, 4);
        ulong[] attendu =
        {
            11520UL, 0UL, 1509978240UL, 1215971899390074240UL, 1216172134540287360UL,
            607988272756665600UL, 16172922978634559625UL, 8476171486693032832UL,
            10595114339597558777UL, 2904607092377533576UL,
        };
        foreach (ulong a in attendu) Assert.Equal(a, h.Suivant());
    }

    [Fact(DisplayName = "Hasard : SplitMix64 donne les valeurs de référence publiées")]
    public void SplitMix64_ValeursDeReference()
    {
        ulong etat = 1477776061723855037UL;
        ulong[] attendu =
        {
            1985237415132408290UL, 2979275885539914483UL, 13511426838097143398UL,
            8488337342461049707UL, 15141737807933549159UL,
        };
        foreach (ulong a in attendu) Assert.Equal(a, SplitMix64.Suivant(ref etat));
    }

    [Fact(DisplayName = "Hasard : FNV-1a donne ses valeurs connues (valeurs citées de mémoire, non relues)")]
    public void Fnv1a_ValeursConnues()
    {
        Assert.Equal(0xcbf29ce484222325UL, Hasard.Fnv1a64(Array.Empty<byte>()));
        Assert.Equal(0xaf63dc4c8601ec8cUL, Hasard.Fnv1a64(Encoding.UTF8.GetBytes("a")));
        Assert.Equal(0x85944171f73967e8UL, Hasard.Fnv1a64(Encoding.UTF8.GetBytes("foobar")));
    }

    [Fact(DisplayName = "Hasard : même graine, même suite")]
    public void MemeGraine_MemeSuite()
    {
        Hasard a = Hasard.DepuisGraine(42), b = Hasard.DepuisGraine(42);
        for (int i = 0; i < 1000; i++) Assert.Equal(a.Suivant(), b.Suivant());
        Hasard c = Hasard.Flux(42, "physique"), d = Hasard.Flux(42, "physique");
        for (int i = 0; i < 1000; i++) Assert.Equal(c.Suivant(), d.Suivant());
    }

    [Fact(DisplayName = "Hasard : graine différente, suite différente")]
    public void GraineDifferente_SuiteDifferente()
    {
        Hasard a = Hasard.DepuisGraine(42), b = Hasard.DepuisGraine(43);
        Assert.NotEqual(Suite(a, 8), Suite(b, 8));
        Assert.NotEqual(Suite(Hasard.Flux(42, "decision"), 8), Suite(Hasard.Flux(43, "decision"), 8));
    }

    [Fact(DisplayName = "Hasard : les flux decision, physique et arbitre sont différents entre eux")]
    public void FluxNommes_Differents()
    {
        ulong[] d = Suite(Hasard.Flux(42, "decision"), 8);
        ulong[] p = Suite(Hasard.Flux(42, "physique"), 8);
        ulong[] a = Suite(Hasard.Flux(42, "arbitre"), 8);
        Assert.NotEqual(d, p);
        Assert.NotEqual(d, a);
        Assert.NotEqual(p, a);
        Assert.NotEqual(d, Suite(Hasard.DepuisGraine(42), 8));
    }

    [Fact(DisplayName = "Hasard : un tirage de plus dans un flux ne décale pas les autres")]
    public void TirageDePlus_NeDecalePasLesAutres()
    {
        Hasard decision1 = Hasard.Flux(42, "decision"), physique1 = Hasard.Flux(42, "physique"), arbitre1 = Hasard.Flux(42, "arbitre");
        var sansTirageDePlus = new List<ulong>();
        for (int i = 0; i < 50; i++) { decision1.Suivant(); sansTirageDePlus.Add(physique1.Suivant()); sansTirageDePlus.Add(arbitre1.Suivant()); }

        Hasard decision2 = Hasard.Flux(42, "decision"), physique2 = Hasard.Flux(42, "physique"), arbitre2 = Hasard.Flux(42, "arbitre");
        var avecTiragesDePlus = new List<ulong>();
        for (int i = 0; i < 50; i++)
        {
            decision2.Suivant(); decision2.Suivant(); decision2.Unite();
            avecTiragesDePlus.Add(physique2.Suivant()); avecTiragesDePlus.Add(arbitre2.Suivant());
        }
        Assert.Equal(sansTirageDePlus, avecTiragesDePlus);
    }

    [Fact(DisplayName = "Hasard : les flux nommés donnent les mêmes valeurs à chaque lancement et sur toute machine")]
    public void FluxNommes_ValeursFigees()
    {
        // Valeurs relevées sous Linux le 2026-12-10. Si elles changent, tous les matchs changent.
        Assert.Equal(PremierTirageDecision, Hasard.Flux(42, "decision").Suivant());
        Assert.Equal(PremierTiragePhysique, Hasard.Flux(42, "physique").Suivant());
        Assert.Equal(PremierTirageArbitre, Hasard.Flux(42, "arbitre").Suivant());
    }

    private const ulong PremierTirageDecision = 7843273074615444775UL;
    private const ulong PremierTiragePhysique = 16043928385120208689UL;
    private const ulong PremierTirageArbitre = 6638742972914426636UL;

    [Fact(DisplayName = "Hasard : les tirages restent dans leurs bornes")]
    public void Tirages_DansLesBornes()
    {
        Hasard h = Hasard.DepuisGraine(7);
        var vus = new bool[6];
        for (int i = 0; i < 10000; i++)
        {
            double u = h.Unite();
            Assert.True(u >= 0.0 && u < 1.0);
            double e = h.Entre(-3.0, 5.0);
            Assert.True(e >= -3.0 && e < 5.0);
            int n = h.Entier(6);
            Assert.InRange(n, 0, 5);
            vus[n] = true;
        }
        Assert.All(vus, Assert.True);
    }

    [Theory(DisplayName = "Hasard : une graine hors bornes est refusée")]
    [InlineData(-1L)]
    [InlineData(Hasard.GraineMax + 1)]
    public void GraineHorsBornes_Refusee(long graine)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Hasard.DepuisGraine(graine));
        Assert.Throws<ArgumentOutOfRangeException>(() => Hasard.Flux(graine, "decision"));
    }

    [Fact(DisplayName = "Hasard : les graines 0 et la plus grande sont admises")]
    public void GrainesLimites_Admises()
    {
        Hasard.DepuisGraine(0).Suivant();
        Hasard.Flux(Hasard.GraineMax, "arbitre").Suivant();
    }

    private static ulong[] Suite(Hasard h, int n) => Enumerable.Range(0, n).Select(_ => h.Suivant()).ToArray();
}
