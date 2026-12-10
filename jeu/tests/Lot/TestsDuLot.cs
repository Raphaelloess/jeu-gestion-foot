using Jeu.Tests.LectureDesDonnees;
using Jeu.Lot;
using Jeu.Match.Contrat;
using Jeu.Match.Factice;
using Jeu.Mesures;
using Jeu.Tests.Mesures;
using Xunit;

namespace Jeu.Tests.Lot;

public class TestsDuLot
{
    private static ScenarioDuLot ScenarioCourt(SortedDictionary<string, double>? reglages = null, string nom = "essai") =>
        new(nom, () => new MoteurFactice(), graine => MatchCourt.Entree(graine: graine, reglages: reglages));

    private static ResultatDuLot Jouer(int nombre, int fils, long premiere = 1, SortedDictionary<string, double>? reglages = null) =>
        new(premiere, nombre, new[] { LotDeMatchs.JouerLesGraines(ScenarioCourt(reglages), premiere, nombre, fils) });

    /// <summary>Un lot fabriqué à la main : un match par valeur, avec la quantité voulue et rien d'autre.</summary>
    private static ResultatDuLot LotALaMain(string scenario, params (string Quantite, long Valeur)[][] matchs)
    {
        var liste = new List<MesuresDUnMatch>();
        for (int i = 0; i < matchs.Length; i++)
        {
            var q = new long[Catalogue.Quantites.Count];
            foreach (var (quantite, valeur) in matchs[i]) q[Catalogue.Rang(quantite)] = valeur;
            liste.Add(new MesuresDUnMatch(i + 1, "aaaa.bbbb.cccc", true, q));
        }
        return new ResultatDuLot(1, matchs.Length, new[] { new MesuresDUnScenario(scenario, liste) });
    }

    private static readonly string[] SeuilsLarges =
    {
        "| T1 | rebonds_par_match | essai | 0 | 100000 | rebonds par match | socle | essai |",
        "| T2 | ecart_typique_des_signaux | essai | 0 | 100000 | signaux | socle | essai |",
        "| T3 | part_des_contacts_A | essai | 0 | 1 | part | socle | essai |",
        "| T4 | distance_du_ballon_par_match | essai | 0 | 100 | mètres par match | socle | essai |",
    };

    private static string TexteDuTableau(ResultatDuLot lot)
    {
        IReadOnlyList<LigneDeVerdict> verdicts = Verdicts.Juger(TestsDesSeuils.Lire(SeuilsLarges), lot);
        return string.Join("\n", RenduDuLot.Tableau(verdicts)) + "\n" + RenduDuLot.Compte(verdicts) + "\n" + RenduDuLot.Controle(Verdicts.AnomaliesTechniques(lot));
    }

    [Fact(DisplayName = "Lot : le même petit lot, joué deux fois, donne le même tableau et le même détail par match")]
    public void DeuxFoisLeMemeTableau()
    {
        ResultatDuLot un = Jouer(6, 2), deux = Jouer(6, 2);
        Assert.Equal(TexteDuTableau(un), TexteDuTableau(deux));
        Assert.Equal(RenduDuLot.DetailParMatch(un.Scenarios[0]), RenduDuLot.DetailParMatch(deux.Scenarios[0]));
    }

    [Fact(DisplayName = "Lot : un fil ou plusieurs, même tableau et même détail par match")]
    public void UnFilOuPlusieurs()
    {
        ResultatDuLot unFil = Jouer(12, 1), quatreFils = Jouer(12, 4), douzeFils = Jouer(12, 12);
        string tableau = TexteDuTableau(unFil);
        Assert.Equal(tableau, TexteDuTableau(quatreFils));
        Assert.Equal(tableau, TexteDuTableau(douzeFils));
        string detail = RenduDuLot.DetailParMatch(unFil.Scenarios[0]);
        Assert.Equal(detail, RenduDuLot.DetailParMatch(quatreFils.Scenarios[0]));
        Assert.Equal(detail, RenduDuLot.DetailParMatch(douzeFils.Scenarios[0]));
    }

    [Fact(DisplayName = "Lot : les matchs sont rangés dans l'ordre des graines, et chaque empreinte est celle du match joué seul")]
    public void OrdreDesGrainesEtEmpreintes()
    {
        ResultatDuLot lot = Jouer(5, 4, premiere: 2001);
        Assert.Equal(2005, lot.DerniereGraine);
        IReadOnlyList<MesuresDUnMatch> matchs = lot.Scenarios[0].Matchs;
        Assert.Equal(5, matchs.Count);
        for (int i = 0; i < matchs.Count; i++)
        {
            Assert.Equal(2001 + i, matchs[i].Graine);
            Assert.Equal(MatchCourt.Empreinte(MatchCourt.Entree(graine: 2001 + i)), matchs[i].Empreinte);
        }
        string[] lignes = RenduDuLot.DetailParMatch(lot.Scenarios[0]).TrimEnd('\n').Split('\n');
        Assert.Equal(6, lignes.Length);
        Assert.StartsWith("graine;empreinte;pas;trames;evenements;anomalies_techniques;", lignes[0]);
        Assert.StartsWith("2001;" + matchs[0].Empreinte + ";600;601;", lignes[1]);
        Assert.All(lignes, l => Assert.Equal(2 + Catalogue.Quantites.Count, l.Split(';').Length));
    }

    [Fact(DisplayName = "Lot : une valeur de réglage changée en mémoire change une mesure")]
    public void UnReglageChangeUneMesure()
    {
        SortedDictionary<string, double> change = MatchCourt.Reglages();
        change["ballon.hauteur_max"] = change["ballon.hauteur_max"] * 2;
        ResultatDuLot avant = Jouer(4, 2), apres = Jouer(4, 2, reglages: change);
        Grandeur hauteur = Catalogue.Trouver("hauteur_moyenne_du_ballon")!;
        double a = Verdicts.Resumer(hauteur, avant.Scenarios[0].Matchs)!.Value;
        double b = Verdicts.Resumer(hauteur, apres.Scenarios[0].Matchs)!.Value;
        Assert.True(b > a * 1.9 && b < a * 2.1, $"La hauteur moyenne devait doubler : {a} puis {b}.");
        // Le réglage de la hauteur ne touche que la hauteur : les rebonds, eux, ne bougent pas.
        Grandeur rebonds = Catalogue.Trouver("rebonds_par_match")!;
        Assert.Equal(Verdicts.Resumer(rebonds, avant.Scenarios[0].Matchs), Verdicts.Resumer(rebonds, apres.Scenarios[0].Matchs));
        Assert.NotEqual(TexteDuTableau(avant), TexteDuTableau(Jouer(4, 2, reglages: new SortedDictionary<string, double>(MatchCourt.Reglages()) { ["ballon.vitesse"] = 60 })));
    }

    [Fact(DisplayName = "Lot : les trois façons de résumer donnent les nombres attendus sur un lot fabriqué à la main")]
    public void TroisFaconsDeResumer()
    {
        // Série classique : 2, 4, 4, 4, 5, 5, 7, 9. Total 40, donc 5 par match ; écart typique 2.
        long[] signaux = { 2, 4, 4, 4, 5, 5, 7, 9 };
        ResultatDuLot lot = LotALaMain("essai", signaux.Select(s => new[]
        {
            (Catalogue.Signaux, s), (Catalogue.ContactsA, s), (Catalogue.Contacts, 10L), (Catalogue.DistanceDuBallonCm, 100 * s),
        }).ToArray());
        IReadOnlyList<MesuresDUnMatch> matchs = lot.Scenarios[0].Matchs;
        Assert.Equal(5.0, Verdicts.Resumer(Catalogue.Trouver("signaux_par_match")!, matchs));
        Assert.Equal(2.0, Verdicts.Resumer(Catalogue.Trouver("ecart_typique_des_signaux")!, matchs));
        // Rapport de deux totaux : 40 contacts de A sur 80 contacts.
        Assert.Equal(0.5, Verdicts.Resumer(Catalogue.Trouver("part_des_contacts_A")!, matchs));
        // Changement d'unité : 4000 centimètres sur 8 matchs, soit 5 mètres par match.
        Assert.Equal(5.0, Verdicts.Resumer(Catalogue.Trouver("distance_du_ballon_par_match")!, matchs));
    }

    [Fact(DisplayName = "Lot : VERT dans la fourchette, bornes comprises ; ROUGE en dehors ; le compte suit")]
    public void VertOuRouge()
    {
        ResultatDuLot lot = LotALaMain("essai", new[] { (Catalogue.Rebonds, 10L) }, new[] { (Catalogue.Rebonds, 20L) });
        IReadOnlyList<LigneDeVerdict> v = Verdicts.Juger(TestsDesSeuils.Lire(
            "| T1 | rebonds_par_match | essai | 15 | 20 | rebonds | socle | essai |",
            "| T2 | rebonds_par_match | essai | 10 | 15 | rebonds | socle | essai |",
            "| T3 | rebonds_par_match | essai | 15.01 | 20 | rebonds | socle | essai |",
            "| T4 | rebonds_par_match | essai | 0 | 14.99 | rebonds | socle | essai |"), lot);
        Assert.Equal(new[] { "VERT", "VERT", "ROUGE", "ROUGE" }, v.Select(l => l.TexteDuVerdict).ToArray());
        Assert.Equal("15.00", v[0].TexteDeLaMesure);
        Assert.Equal("2 verts sur 4. 2 rouges.", RenduDuLot.Compte(v));
        IReadOnlyList<string> tableau = RenduDuLot.Tableau(v);
        Assert.Equal(5, tableau.Count);
        Assert.Matches("^Test +Grandeur +Mesuré +Attendu +Verdict$", tableau[0]);
        Assert.Matches("^T1 +rebonds_par_match +15\\.00 +de 15 à 20 rebonds +VERT$", tableau[1]);
        Assert.EndsWith("ROUGE", tableau[4]);
    }

    [Fact(DisplayName = "Lot : une grandeur inconnue s'affiche NON MESURÉ et ne compte jamais comme verte")]
    public void GrandeurInconnue()
    {
        ResultatDuLot lot = LotALaMain("essai", new[] { (Catalogue.Rebonds, 10L) });
        IReadOnlyList<LigneDeVerdict> v = Verdicts.Juger(TestsDesSeuils.Lire(
            "| T1 | possession_A | essai | 0 | 1000000 | part | 1 | essai |",
            "| T2 | rebonds_par_match | essai | 0 | 100 | rebonds | socle | essai |"), lot);
        Assert.Equal(Verdict.NonMesure, v[0].Verdict);
        Assert.StartsWith("NON MESURÉ", v[0].TexteDuVerdict);
        Assert.Equal("-", v[0].TexteDeLaMesure);
        Assert.Equal("1 vert sur 2. 1 non mesuré.", RenduDuLot.Compte(v));
        Assert.Matches("NON MESURÉ \\(grandeur inconnue du module Mesures\\)$", RenduDuLot.Tableau(v)[1]);
    }

    [Theory(DisplayName = "Lot : une ligne qui nomme un autre scénario, ou deux scénarios, s'affiche « NON MESURÉ (scénario non joué dans ce lot) »")]
    [InlineData("pressing_haut")]
    [InlineData("essai, pressing_haut")]
    [InlineData("essai puis pressing_haut")]
    [InlineData("essai / essai")]
    public void ScenarioNonJoue(string scenario)
    {
        ResultatDuLot lot = LotALaMain("essai", new[] { (Catalogue.Rebonds, 10L) });
        IReadOnlyList<LigneDeVerdict> v = Verdicts.Juger(TestsDesSeuils.Lire(
            $"| T1 | rebonds_par_match | {scenario} | 0 | 1000000 | rebonds | socle | essai |"), lot);
        Assert.Equal("NON MESURÉ (scénario non joué dans ce lot)", v[0].TexteDuVerdict);
        Assert.Equal("0 vert sur 1. 1 non mesuré.", RenduDuLot.Compte(v));
    }

    [Fact(DisplayName = "Lot : sans positions dans le journal, une grandeur tirée des positions est NON MESURÉ, les autres restent mesurées")]
    public void SansPositions()
    {
        string texte = string.Join("\n", new[] { JournalALaMain.Entete(1, "aucune") }.Concat(JournalALaMain.Evenements).Append(JournalALaMain.Fin(5, 0))) + "\n";
        var lot = new ResultatDuLot(1, 1, new[] { new MesuresDUnScenario("essai", new[] { JournalALaMain.Mesurer(texte) }) });
        IReadOnlyList<LigneDeVerdict> v = Verdicts.Juger(TestsDesSeuils.Lire(SeuilsLarges), lot);
        Assert.Equal(Verdict.Vert, v[0].Verdict);
        Assert.Equal("NON MESURÉ (le journal ne contient pas de positions)", v[3].TexteDuVerdict);
    }

    [Fact(DisplayName = "Lot : un rapport dont le total du bas est nul est NON MESURÉ, jamais une division par zéro")]
    public void RapportSansRienADiviser()
    {
        ResultatDuLot lot = LotALaMain("essai", new[] { (Catalogue.Rebonds, 10L) });
        LigneDeVerdict v = Verdicts.Juger(TestsDesSeuils.Lire(SeuilsLarges).Lignes[2], lot);
        Assert.Equal(Verdict.NonMesure, v.Verdict);
        Assert.Contains("rien à diviser", v.TexteDuVerdict);
    }

    [Fact(DisplayName = "Lot : un journal écrit à la main avec une anomalie_technique donne « DÉFAUT » ; sans elle, « CORRECT »")]
    public void AnomalieTechniqueDonneDefaut()
    {
        ResultatDuLot Lot(params string[] enPlus) => new(5, 2, new[]
        {
            new MesuresDUnScenario("essai", new[] { JournalALaMain.Mesurer(JournalALaMain.Texte(5)), JournalALaMain.Mesurer(JournalALaMain.Texte(6, enPlus)) }),
        });

        ResultatDuLot sain = Lot();
        Assert.Equal(0, Verdicts.AnomaliesTechniques(sain));
        Assert.Equal("Contrôle du code (hors compte) : anomalies techniques 0, attendu 0. CORRECT", RenduDuLot.Controle(0));

        ResultatDuLot malade = Lot(JournalALaMain.Anomalie);
        Assert.Equal(1, Verdicts.AnomaliesTechniques(malade));
        string controle = RenduDuLot.Controle(Verdicts.AnomaliesTechniques(malade));
        Assert.StartsWith("Contrôle du code (hors compte) : anomalies techniques 1, attendu 0. DÉFAUT", controle);
        Assert.Contains("le tableau n'est pas à lire", controle);
        Assert.DoesNotContain("CORRECT", controle);
        // Le contrôle est hors compte : les tests du tableau se comptent comme avant.
        IReadOnlyList<LigneDeVerdict> v = Verdicts.Juger(TestsDesSeuils.Lire(SeuilsLarges), malade);
        Assert.Equal("4 verts sur 4.", RenduDuLot.Compte(v));
        Assert.Contains(";1;", RenduDuLot.DetailParMatch(malade.Scenarios[0]).Split('\n')[2]);
    }

    [Fact(DisplayName = "Lot : un réglage que le moteur refuse remonte tel quel, pas emballé par les fils")]
    public void ErreurDuMoteur()
    {
        SortedDictionary<string, double> absurde = MatchCourt.Reglages();
        absurde["temps.duree_du_match"] = -1;
        Assert.Throws<ErreurDEntree>(() => Jouer(3, 2, reglages: absurde));
    }

    [Theory(DisplayName = "Lot : l'avancement s'affiche à chaque dixième du lot, et ne dépend que de la taille du lot")]
    [InlineData(1000, "100,200,300,400,500,600,700,800,900,1000")]
    [InlineData(20, "2,4,6,8,10,12,14,16,18,20")]
    [InlineData(25, "3,5,8,10,13,15,18,20,23,25")]
    [InlineData(3, "1,2,3")]
    [InlineData(1, "1")]
    public void Jalons(int nombre, string attendus)
    {
        Assert.Equal(attendus, string.Join(",", LotDeMatchs.JalonsDAvancement(nombre)));
        var vus = new List<int>();
        LotDeMatchs.JouerLesGraines(ScenarioCourt(), 1, Math.Min(nombre, 5), 3, finis => vus.Add(finis));
        Assert.Equal(Enumerable.Range(1, Math.Min(nombre, 5)).ToList(), vus);
    }
}
