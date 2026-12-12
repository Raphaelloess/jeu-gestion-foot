using Jeu.Lot;
using Jeu.Mesures;
using Xunit;

namespace Jeu.Tests.Mesures;

/// <summary>
/// Le critère « porteur bloqué » (spécification, sous R45, 2026-12-12) : une possession individuelle va du pas
/// où un joueur obtient le ballon (« tenu ») au pas où il ne le tient plus ; elle est bloquée au-delà de 300 pas.
/// Tiré des trames seules (état du ballon et porteur), sur un journal écrit à la main.
/// </summary>
public class TestsDuPorteurBloque
{
    private static string Trame(long pas, string? porteur, string etat = "tenu") =>
        "{\"type\":\"trame\",\"pas\":" + pas + ",\"ballon\":{\"position\":[0.00,0.00],\"hauteur\":0.00,\"etat\":\"" + (porteur == null ? (etat == "tenu" ? "libre" : etat) : etat) + "\",\"porteur\":" +
        (porteur == null ? "null" : "{\"equipe\":\"" + porteur[..1] + "\",\"numero\":" + porteur[1..] + "}") +
        "},\"joueurs\":{\"A\":[{\"numero\":4,\"position\":[0.00,0.00]},{\"numero\":7,\"position\":[1.00,0.00]}],\"B\":[{\"numero\":1,\"position\":[-5.00,-5.00]}]}}";

    /// <summary>Un journal dont les trames suivent la liste (porteur, nombre de trames) ; « null » : ballon libre.</summary>
    private static MesuresDUnMatch Mesurer(params (string? Porteur, int Trames)[] morceaux)
    {
        var lignes = new List<string> { JournalALaMain.Entete() };
        long pas = 0;
        foreach ((string? porteur, int n) in morceaux)
            for (int i = 0; i < n; i++) lignes.Add(Trame(pas++, porteur));
        lignes.Add("{\"type\":\"fin\",\"pas\":" + (pas - 1) + ",\"trames\":" + pas + ",\"evenements\":0,\"empreinte\":\"aaaa.bbbb.cccc\"}");
        return JournalALaMain.Mesurer(string.Join("\n", lignes) + "\n");
    }

    [Fact(DisplayName = "Porteur bloqué (sous R45) : 301 trames tenues par le même joueur font un porteur bloqué ; 300 non. Une trame de ballon libre, ou un autre porteur, ouvre une nouvelle possession, même si le même joueur reprend le ballon")]
    public void PorteurBloque_Compte()
    {
        MesuresDUnMatch m = Mesurer(("A4", 301), (null, 1), ("A4", 300), ("A7", 300), ("B1", 5));
        Assert.Equal(1, m.Valeur(Catalogue.PorteursBloques));
        Assert.Equal(301, m.Valeur(Catalogue.PlusLonguePossessionPas));

        MesuresDUnMatch sansBlocage = Mesurer(("A4", 300), (null, 2), ("A4", 300));
        Assert.Equal(0, sansBlocage.Valeur(Catalogue.PorteursBloques));
        Assert.Equal(300, sansBlocage.Valeur(Catalogue.PlusLonguePossessionPas));

        // La dernière possession, fermée par la fin du journal, compte aussi.
        Assert.Equal(1, Mesurer((null, 3), ("B1", 400)).Valeur(Catalogue.PorteursBloques));
        // Un journal sans état du ballon (le moteur factice) n'a jamais de porteur.
        Assert.Equal(0, JournalALaMain.Mesurer(JournalALaMain.Texte()).Valeur(Catalogue.PlusLonguePossessionPas));
        Assert.True(Catalogue.Quantites.Single(q => q.Nom == Catalogue.PorteursBloques).TireeDesPositions);
    }

    [Fact(DisplayName = "Porteur bloqué (sous R45) : le lot affiche une ligne de contrôle (matchs concernés sur le total, attendu 0), la plus longue possession du lot, puis les graines concernées avec leur scénario")]
    public void PorteurBloque_Rendu()
    {
        MesuresDUnMatch Match(long graine, long bloques, long plusLongue)
        {
            var q = new long[Catalogue.Quantites.Count];
            q[Catalogue.Rang(Catalogue.PorteursBloques)] = bloques;
            q[Catalogue.Rang(Catalogue.PlusLonguePossessionPas)] = plusLongue;
            return new MesuresDUnMatch(graine, "aaaa.bbbb.cccc", true, q);
        }
        var lot = new ResultatDuLot(17, 2, new[]
        {
            new MesuresDUnScenario("base", new[] { Match(17, 0, 77), Match(18, 2, 11392) }),
            new MesuresDUnScenario("largeur-1", new[] { Match(17, 0, 60), Match(18, 0, 90) }),
        });
        Assert.Equal(new[]
        {
            "Contrôle du code (hors compte) : matchs avec un porteur bloqué (possession de plus de 300 pas) 1 sur 4, attendu 0. DÉFAUT",
            "  Plus longue possession du lot : 11 392 pas (graine 18, scénario base).",
            "  Graines concernées : 18 (base, 2 porteur(s) bloqué(s), plus longue possession 11 392 pas).",
        }, RenduDuLot.PorteursBloques(lot));

        var sain = new ResultatDuLot(1, 1, new[] { new MesuresDUnScenario("base", new[] { Match(1, 0, 77) }) });
        Assert.Equal(new[]
        {
            "Contrôle du code (hors compte) : matchs avec un porteur bloqué (possession de plus de 300 pas) 0 sur 1, attendu 0. CORRECT",
            "  Plus longue possession du lot : 77 pas (graine 1, scénario base).",
            "  Graines concernées : aucune.",
        }, RenduDuLot.PorteursBloques(sain));
    }
}
