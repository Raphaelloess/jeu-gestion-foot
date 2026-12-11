using Jeu.Donnees;
using Jeu.Lot;
using Jeu.Mesures;
using Xunit;

namespace Jeu.Tests.Lot;

/// <summary>Reprise du CTO : un test de sens ne se déclare rouge qu'à 1 000 matchs ; avant, il dit « à confirmer à 1 000 ».</summary>
public class TestsDuLotAConfirmer
{
    private const string Seuils =
        "| test | grandeur | scenario | minimum | maximum | unite | etape | source | sens | paquets |\n|---|---|---|---|---|---|---|---|---|---|\n" +
        "| S1 | centres_par_match_B | s1 puis s2 | — | — | centres | 1 | essai | au-dessus de 0 | 10 sur 10 |\n" +
        "| F1 | centres_par_match_B | s1 | 0 | 1 | centres | 1 | essai | — | — |\n";

    private static MesuresDUnMatch Match(long graine, long centres)
    {
        var q = new long[Catalogue.Quantites.Count];
        q[Catalogue.Rang(Catalogue.CentresB)] = centres;
        return new MesuresDUnMatch(graine, "aaaa.bbbb.cccc", true, q);
    }

    /// <summary>Deux scénarios égaux partout : le test de sens est ROUGE (une égalité n'est pas dans le sens), le test à fourchette aussi.</summary>
    private static IReadOnlyList<LigneDeVerdict> Juger(int nombre)
    {
        MesuresDUnScenario Joue(string nom) => new(nom, Enumerable.Range(0, nombre).Select(i => Match(i + 1, 2)).ToArray());
        var lot = new ResultatDuLot(1, nombre, new[] { Joue("s1"), Joue("s2") });
        return Verdicts.MarquerLesRougesAConfirmer(Verdicts.Juger(TableauDesSeuils.Lire(Seuils, "t.md"), lot), nombre);
    }

    [Fact(DisplayName = "Lot : sous 1 000 matchs, un test de sens ROUGE dit « à confirmer à 1 000 » et reste compté rouge")]
    public void SousMille()
    {
        LigneDeVerdict v = Juger(100)[0];
        Assert.Equal(Verdict.Rouge, v.Verdict);
        Assert.True(v.CompteDansLeTotal);
        Assert.Equal("ROUGE (0 paquets sur 10) ; à confirmer à 1 000", v.TexteDuVerdict);
        Assert.Equal(Verdict.Rouge, Juger(999)[0].Verdict);
        Assert.Contains("à confirmer à 1 000", Juger(999)[0].TexteDuVerdict);
    }

    [Fact(DisplayName = "Lot : à 1 000 matchs, le test de sens ROUGE est déclaré rouge sans réserve")]
    public void AMille()
    {
        Assert.Equal("ROUGE (0 paquets sur 10)", Juger(1000)[0].TexteDuVerdict);
    }

    [Fact(DisplayName = "Lot : un test à fourchette ROUGE n'est pas concerné par « à confirmer à 1 000 »")]
    public void FourchetteNonConcernee()
    {
        LigneDeVerdict f = Juger(100)[1];
        Assert.Equal(Verdict.Rouge, f.Verdict);
        Assert.Equal("ROUGE", f.TexteDuVerdict);
    }
}
