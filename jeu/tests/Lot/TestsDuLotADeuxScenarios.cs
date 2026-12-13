using Jeu.Commande;
using Jeu.Donnees;
using Jeu.Lot;
using Jeu.Mesures;
using Xunit;

namespace Jeu.Tests.Lot;

/// <summary>
/// Le lot à deux scénarios (tâche 1.5b) : lecture des dix colonnes, règle des paquets (M3), étape qui compte, et la commande de bout en bout.
/// </summary>
public class TestsDuLotADeuxScenarios
{
    private const string EnTeteDix =
        "| test | grandeur | scenario | minimum | maximum | unite | etape | source | sens | paquets |\n|---|---|---|---|---|---|---|---|---|---|\n";

    private static TableauDesSeuils Lire(params string[] lignes) =>
        TableauDesSeuils.Lire(EnTeteDix + string.Join("\n", lignes) + "\n", "seuils-du-test.md");

    private static ErreurDeDonnees Refuse(params string[] lignes) =>
        Assert.Throws<ErreurDeDonnees>(() => Lire(lignes));

    private const string LigneDeSens =
        "| S1 | centres_par_match_B | s1 puis s2 | — | — | centres | 1 | essai | au-dessus de 0 | 10 sur 10 |";

    [Fact(DisplayName = "Seuils à dix colonnes : un test de sens est lu avec ses deux scénarios, son sens et ses paquets")]
    public void LectureDUnTestDeSens()
    {
        TableauDesSeuils t = Lire(LigneDeSens, "| F1 | centres_par_match_B | s1 | 0 | 5 | centres | 2 | essai | — | — |");
        LigneDeSeuil s = t.Lignes[0];
        Assert.True(s.EstUnTestDeSens);
        Assert.Equal("s1", s.Scenario);
        Assert.Equal("s2", s.ScenarioSecond);
        Assert.True(s.SensAuDessus);
        Assert.Equal(10, s.Paquets);
        Assert.Equal(10, s.PaquetsExiges);
        Assert.Equal(1, s.NumeroDEtape);
        Assert.False(t.Lignes[1].EstUnTestDeSens);
        Assert.Equal(2, t.Lignes[1].NumeroDEtape);
        Assert.Equal(new[] { "s1", "s2" }, t.NomsDesScenarios());
    }

    [Fact(DisplayName = "Seuils à dix colonnes : un sens inconnu, des paquets mal écrits ou un minimum chiffré sur un test de sens arrêtent la lecture, avec la ligne")]
    public void LignesRefusees()
    {
        Assert.Contains("sens « vers le haut »", Refuse("| S1 | centres_par_match_B | s1 puis s2 | — | — | c | 1 | e | vers le haut | 10 sur 10 |").Message);
        Assert.Contains("« 10 sur 10 »", Refuse("| S1 | centres_par_match_B | s1 puis s2 | — | — | c | 1 | e | au-dessus de 0 | dix |").Message);
        Assert.Contains("ne dépasse pas", Refuse("| S1 | centres_par_match_B | s1 puis s2 | — | — | c | 1 | e | au-dessus de 0 | 11 sur 10 |").Message);
        Assert.Contains("colonnes minimum et maximum", Refuse("| S1 | centres_par_match_B | s1 puis s2 | 0 | 5 | c | 1 | e | au-dessus de 0 | 10 sur 10 |").Message);
        Assert.Contains("deux scénarios différents", Refuse("| S1 | centres_par_match_B | s1 puis s1 | — | — | c | 1 | e | au-dessus de 0 | 10 sur 10 |").Message);
        ErreurDeDonnees e = Refuse("| F1 | centres_par_match_B | s1 | 0 | 5 | c | 1 | e | au-dessus de 0 | 10 sur 10 |");
        Assert.Contains("sens et paquets", e.Message);
        Assert.Contains("ligne 3", e.Message);
    }

    [Fact(DisplayName = "Seuils : un fichier à huit colonnes (celui du moteur factice) reste lu, et un en-tête à neuf colonnes est refusé")]
    public void HuitOuDixColonnes()
    {
        Assert.Single(Jeu.Tests.LectureDesDonnees.TestsDesSeuils.Lire("| T1 | rebonds_par_match | essai | 10 | 20 | rebonds | socle | essai |").Lignes);
        ErreurDeDonnees e = Assert.Throws<ErreurDeDonnees>(() => TableauDesSeuils.Lire("| test | grandeur | scenario | minimum | maximum | unite | etape | source | sens |\n|---|---|---|---|---|---|---|---|---|\n", "x.md"));
        Assert.Contains("ligne 1", e.Message);
    }

    // --- Un lot fabriqué à la main : « nombre » matchs par scénario, une quantité par match.

    private static MesuresDUnMatch Match(long graine, params (string Quantite, long Valeur)[] valeurs)
    {
        var q = new long[Catalogue.Quantites.Count];
        foreach (var (nom, v) in valeurs) q[Catalogue.Rang(nom)] = v;
        return new MesuresDUnMatch(graine, "aaaa.bbbb.cccc", true, q);
    }

    private static ResultatDuLot Lot(Func<int, long> premier, Func<int, long> second, int nombre = 20)
    {
        MesuresDUnScenario Joue(string nom, Func<int, long> f) =>
            new(nom, Enumerable.Range(0, nombre).Select(i => Match(i + 1, (Catalogue.CentresB, f(i)))).ToArray());
        return new ResultatDuLot(1, nombre, new[] { Joue("s1", premier), Joue("s2", second) });
    }

    private static LigneDeVerdict Juger(ResultatDuLot lot) => Verdicts.Juger(Lire(LigneDeSens), lot)[0];

    [Fact(DisplayName = "Lot à deux scénarios (M3) : l'écart va dans le sens attendu dans les dix paquets, le test est VERT et le dit « 10 paquets sur 10 »")]
    public void DixSurDix()
    {
        LigneDeVerdict v = Juger(Lot(i => 1, i => 2));
        Assert.Equal(Verdict.Vert, v.Verdict);
        Assert.Equal(10, v.PaquetsDansLeSens);
        Assert.Equal("VERT (10 paquets sur 10)", v.TexteDuVerdict);
        Assert.Equal(10, v.Paquets.Count);
        // 20 matchs, 10 paquets : deux matchs par paquet, graines 1-2, 3-4, …
        Assert.Equal((1L, 2L), (v.Paquets[0].PremiereGraine, v.Paquets[0].DerniereGraine));
        Assert.Equal((19L, 20L), (v.Paquets[9].PremiereGraine, v.Paquets[9].DerniereGraine));
        Assert.Contains("s1 1.00 ; s2 2.00 ; écart +1.00", v.TexteDeLaMesure);
    }

    [Fact(DisplayName = "Lot à deux scénarios (M3) : un seul paquet à l'envers suffit à rendre le test ROUGE, même si le lot entier est dans le bon sens")]
    public void UnPaquetAL_Envers()
    {
        // Le second scénario fait 2 partout, sauf dans le dernier paquet (graines 19 et 20) où il fait 0.
        LigneDeVerdict v = Juger(Lot(i => 1, i => i >= 18 ? 0 : 2));
        Assert.Equal(Verdict.Rouge, v.Verdict);
        Assert.Equal(9, v.PaquetsDansLeSens);
        Assert.Equal("ROUGE (9 paquets sur 10)", v.TexteDuVerdict);
        Assert.True(v.MesureSecond > v.MesurePremier, "Sur le lot entier l'écart est bon : c'est la règle des paquets qui rend le test rouge.");
    }

    [Fact(DisplayName = "Lot à deux scénarios (M3) : une égalité, zéro compris, n'est pas dans le sens attendu")]
    public void EgaliteEstRouge()
    {
        LigneDeVerdict v = Juger(Lot(i => 1, i => i < 2 ? 1 : 2));
        Assert.Equal(Verdict.Rouge, v.Verdict);
        Assert.Equal(9, v.PaquetsDansLeSens);
        Assert.Equal(false, v.Paquets[0].DansLeSens);
        Assert.Equal(0.0, v.Paquets[0].Ecart);
    }

    [Fact(DisplayName = "Lot à deux scénarios (M3) : le sens « au-dessous de 0 » se lit dans l'autre sens, second moins premier")]
    public void SensAuDessous()
    {
        TableauDesSeuils t = Lire(LigneDeSens.Replace("au-dessus de 0", "au-dessous de 0"));
        Assert.Equal(Verdict.Rouge, Verdicts.Juger(t, Lot(i => 1, i => 2))[0].Verdict);
        Assert.Equal(Verdict.Vert, Verdicts.Juger(t, Lot(i => 2, i => 1))[0].Verdict);
    }

    [Fact(DisplayName = "Lot à deux scénarios (M3) : une grandeur incalculable dans un paquet donne NON MESURÉ, jamais vert")]
    public void IncalculableEstNonMesure()
    {
        TableauDesSeuils t = Lire("| S2 | taux_passes_reussies_A | s1 puis s2 | — | — | % | 1 | e | au-dessous de 0 | 10 sur 10 |");
        // Aucune passe jugée de A dans les deux premiers matchs du premier scénario : le taux n'existe pas dans le paquet 1.
        MesuresDUnScenario Joue(string nom, bool vide) => new(nom, Enumerable.Range(0, 20).Select(i =>
            Match(i + 1, (Catalogue.PassesReussiesA, vide && i < 2 ? 0 : 5), (Catalogue.PassesJugeesA, vide && i < 2 ? 0 : 10))).ToArray());
        var lot = new ResultatDuLot(1, 20, new[] { Joue("s1", true), Joue("s2", false) });
        LigneDeVerdict v = Verdicts.Juger(t, lot)[0];
        Assert.Equal(Verdict.NonMesure, v.Verdict);
        Assert.Contains("paquet 1", v.TexteDuVerdict);
        Assert.Contains("NON MESURÉ", v.TexteDuVerdict);
    }

    [Fact(DisplayName = "Lot à deux scénarios : un lot plus petit que le nombre de paquets est NON MESURÉ, et un scénario non joué aussi")]
    public void LotTropPetitOuScenarioAbsent()
    {
        Assert.Equal(Verdict.NonMesure, Juger(Lot(i => 1, i => 2, nombre: 9)).Verdict);
        var seul = new ResultatDuLot(1, 20, new[] { Lot(i => 1, i => 2).Scenarios[0] });
        LigneDeVerdict v = Juger(seul);
        Assert.Equal(Verdict.NonMesure, v.Verdict);
        Assert.Contains(Verdicts.RaisonScenarioNonJoue, v.TexteDuVerdict);
    }

    [Fact(DisplayName = "Lot à deux scénarios : le découpage en paquets couvre tous les matchs une fois, dans l'ordre, pour toute taille de lot")]
    public void DecoupageEnPaquets()
    {
        foreach (int n in new[] { 10, 11, 19, 100, 101, 1000 })
        {
            int attendu = 0;
            for (int i = 0; i < 10; i++)
            {
                (int debut, int nombre) = Verdicts.Paquet(n, 10, i);
                Assert.Equal(attendu, debut);
                Assert.InRange(nombre, n / 10, n / 10 + 1);
                attendu += nombre;
            }
            Assert.Equal(n, attendu);
        }
        Assert.Equal((100, 100), Verdicts.Paquet(1000, 10, 1));
    }

    [Fact(DisplayName = "Lot à deux scénarios : un test d'une étape que le moteur n'a pas atteinte s'affiche mais ne compte pas dans « N verts sur M »")]
    public void EtapeQuiCompte()
    {
        TableauDesSeuils t = Lire(LigneDeSens, "| F1 | centres_par_match_B | s1 | 100 | 200 | centres | 2 | e | — | — |");
        ResultatDuLot lot = Lot(i => 1, i => 2);

        IReadOnlyList<LigneDeVerdict> etape1 = Verdicts.Juger(t, lot, etapeDuMoteur: 1);
        Assert.Equal(Verdict.Rouge, etape1[1].Verdict);
        Assert.False(etape1[1].CompteDansLeTotal);
        Assert.Contains("hors compte avant l'étape 2", etape1[1].TexteDuVerdict);
        Assert.Equal("1 vert sur 1. Affichés mais hors compte (leur étape n'est pas atteinte) : 1 ligne.", RenduDuLot.Compte(etape1));

        // Une fois l'étape 2 atteinte, la même ligne compte, et son rouge aussi.
        Assert.Equal("1 vert sur 2. 1 rouge.", RenduDuLot.Compte(Verdicts.Juger(t, lot, etapeDuMoteur: 2)));
        // Un moteur qui ne déclare pas d'étape (le factice) voit tout compter.
        Assert.Equal("1 vert sur 2. 1 rouge.", RenduDuLot.Compte(Verdicts.Juger(t, lot)));
    }

    [Fact(DisplayName = "Lot à deux scénarios : paquets.csv donne une ligne par test de sens et par paquet, avec les graines et l'écart")]
    public void FichierDesPaquets()
    {
        string csv = RenduDuLot.DetailDesPaquets(new[] { Juger(Lot(i => 1, i => 2)) });
        string[] l = csv.TrimEnd('\n').Split('\n');
        Assert.Equal("test;grandeur;paquet;premiere_graine;derniere_graine;premier_scenario;second_scenario;valeur_premier;valeur_second;ecart;dans_le_sens", l[0]);
        Assert.Equal(11, l.Length);
        Assert.Equal("S1;centres_par_match_B;1;1;2;s1;s2;1.000000;2.000000;1.000000;oui", l[1]);
    }

    [Fact(DisplayName = "Mesures : l'écart typique de possession se compte autour de 50, pas autour de la moyenne du lot (FRA2, M8)")]
    public void EcartAutourDeCinquante()
    {
        Grandeur g = Catalogue.Trouver("ecart_typique_possession_A")!;
        // Deux matchs à 60 % et à 40 % : écarts de +10 et -10, écart typique 10.
        MesuresDUnMatch[] deux = { Match(1, (Catalogue.PossessionPasA, 60), (Catalogue.BallonEnJeuPas, 100)), Match(2, (Catalogue.PossessionPasA, 40), (Catalogue.BallonEnJeuPas, 100)) };
        Assert.Equal(10.0, Verdicts.Resumer(g, deux)!.Value, 9);
        // Deux matchs à 60 % : la moyenne du lot est 60, l'écart autour de 50 vaut 10 (et non 0 comme autour de la moyenne).
        MesuresDUnMatch[] memes = { deux[0], Match(3, (Catalogue.PossessionPasA, 60), (Catalogue.BallonEnJeuPas, 100)) };
        Assert.Equal(10.0, Verdicts.Resumer(g, memes)!.Value, 9);
        // Un match sans ballon en jeu : la série est incalculable.
        Assert.Null(Verdicts.Resumer(g, new[] { deux[0], Match(4) }));
    }

    [Fact(DisplayName = "Mesures : un rapport en pourcentage est multiplié par 100, et une hauteur est rendue en mètres")]
    public void PourcentageEtMetres()
    {
        MesuresDUnMatch[] matchs = { Match(1, (Catalogue.PassesReussies, 3), (Catalogue.PassesJugees, 4), (Catalogue.RecuperationsHauteurCmA, 2500), (Catalogue.RecuperationsA, 2)) };
        Assert.Equal(75.0, Verdicts.Resumer(Catalogue.Trouver("taux_passes_reussies")!, matchs)!.Value, 9);
        Assert.Equal(12.5, Verdicts.Resumer(Catalogue.Trouver("hauteur_recuperations_A")!, matchs)!.Value, 9);
    }

    // --- La commande, de bout en bout, sur de vrais matchs d'une minute.

    private static string RacineAvecDeuxScenarios(string seuilsDuTest, out string fichierDesSeuils)
    {
        string racine = Depot.CopieDesDonnees();
        // Des matchs d'une minute de jeu effectif : tout le circuit tourne, en une seconde.
        Depot.Remplacer(racine, "donnees/reglages/agents.json", "\"valeur\": 16800", "\"valeur\": 600");
        // Le fichier des seuils se lit à ../specs/equilibrage/seuils.md : on en fabrique un, à côté de la copie de donnees/.
        string racineDuTest = Path.Combine(racine, "jeu");
        Directory.CreateDirectory(racineDuTest);
        Directory.Move(Path.Combine(racine, "donnees"), Path.Combine(racineDuTest, "donnees"));
        Directory.CreateDirectory(Path.Combine(racine, "specs", "equilibrage"));
        fichierDesSeuils = Path.Combine(racine, "specs", "equilibrage", "seuils.md");
        File.WriteAllText(fichierDesSeuils, seuilsDuTest);
        return racineDuTest;
    }

    private const string SeuilsDuTest =
        EnTeteDix +
        "| E1 | passes_par_match | base | 0 | 100000 | passes par match | 2 | essai | — | — |\n" +
        "| E2 | hauteur_dernier_defenseur_A | bloc-hauteur-1 puis bloc-hauteur-5 | — | — | mètres | 1 | essai | au-dessus de 0 | 2 sur 2 |\n";

    [Fact(DisplayName = "Commande lot : elle joue chaque scénario du fichier des seuils sur les mêmes graines, et écrit tableau, détail par match et détail par paquet")]
    public void CommandeDeBoutEnBout()
    {
        string racine = RacineAvecDeuxScenarios(SeuilsDuTest, out _);
        var sortie = new StringWriter { NewLine = "\n" };
        var erreurs = new StringWriter { NewLine = "\n" };
        int code = Application.Lancer(new[] { "lot", "--matchs", "2" }, sortie, erreurs, racine);
        string texte = sortie.ToString();
        Assert.Equal("", erreurs.ToString());
        Assert.Equal(0, code);
        Assert.Contains("Lot : 2 matchs par scénario, graines 1 à 2", texte);
        Assert.Contains("3 scénarios nommés par le fichier des seuils (base, bloc-hauteur-1, bloc-hauteur-5)", texte);
        Assert.Contains("Avancement : 6 / 6", texte);
        string[] lignes = texte.Split('\n');
        Assert.Contains(lignes, l => l.StartsWith("E1") && l.Contains("ROUGE") == false && l.Contains("VERT") && l.Contains("hors compte avant l'étape 2"));
        Assert.Contains(lignes, l => l.StartsWith("E2") && l.Contains("paquets sur 2)") && l.Contains("bloc-hauteur-1") && l.Contains("bloc-hauteur-5"));
        Assert.Contains("Contrôle du code (hors compte) : anomalies techniques 0, attendu 0. CORRECT", texte);
        Assert.Contains("Affichés mais hors compte (leur étape n'est pas atteinte) : 1 ligne.", texte);

        string dossier = Path.Combine(racine, "sorties", "lots", "lot-agents-tous-graines-1-a-2");
        // Tâche 2.1e : les compteurs hors journal de la course au ballon (R57) s'écrivent à part, hors du tableau.
        Assert.Equal(new[] { "compteurs-course-au-ballon.txt", "matchs.csv", "paquets.csv", "tableau.txt" }, Directory.GetFiles(dossier).Select(Path.GetFileName).OrderBy(x => x).ToArray());
        string compteurs = File.ReadAllText(Path.Combine(dossier, "compteurs-course-au-ballon.txt"));
        Assert.StartsWith("Compteurs hors journal de la course au ballon (R57, tâche 2.1e), sur 6 matchs (total, puis par match) :", compteurs);
        Assert.Contains("  filet « en retard » : ", compteurs);
        Assert.Contains(compteurs.Split('\n')[0], texte);
        // Mesures P12 : la défense des tirs suit les compteurs, à l'écran et dans le même fichier, sans verdict.
        Assert.Contains("Défense des tirs, sur 6 matchs (", texte);
        Assert.Contains("Défense des tirs, sur 6 matchs (", compteurs);
        Assert.Contains("  Tirs contrés : ", texte);
        Assert.DoesNotContain("Compteurs hors journal", File.ReadAllText(Path.Combine(dossier, "tableau.txt")));
        string[] matchs = File.ReadAllText(Path.Combine(dossier, "matchs.csv")).TrimEnd('\n').Split('\n');
        Assert.StartsWith("scenario;graine;empreinte;", matchs[0]);
        Assert.Equal(1 + 3 * 2, matchs.Length);
        Assert.StartsWith("bloc-hauteur-5;2;", matchs[^1]);
        Assert.Equal(3, File.ReadAllText(Path.Combine(dossier, "paquets.csv")).TrimEnd('\n').Split('\n').Length);
    }

    [Fact(DisplayName = "Commande lot : le même lot joué deux fois donne le même tableau, au caractère près, durée et estimation exceptées")]
    public void MemeTableauDeuxFois()
    {
        string racine = RacineAvecDeuxScenarios(SeuilsDuTest, out _);
        string Jouer()
        {
            var sortie = new StringWriter { NewLine = "\n" };
            Application.Lancer(new[] { "lot", "--matchs", "2" }, sortie, new StringWriter(), racine);
            return string.Join("\n", sortie.ToString().Split('\n').Where(l => !l.StartsWith(CommandeLotConstantes.Duree) && !l.StartsWith(CommandeLotConstantes.Estimation)));
        }
        Assert.Equal(Jouer(), Jouer());
    }

    [Fact(DisplayName = "Commande lot : l'option --scenario est refusée avec le moteur à agents, code de sortie 1, et l'exemple donné marche")]
    public void ScenarioRefuse()
    {
        string racine = RacineAvecDeuxScenarios(SeuilsDuTest, out _);
        var sortie = new StringWriter { NewLine = "\n" };
        var erreurs = new StringWriter { NewLine = "\n" };
        int code = Application.Lancer(new[] { "lot", "--matchs", "2", "--scenario", "base" }, sortie, erreurs, racine);
        Assert.Equal(Application.CodeErreur, code);
        Assert.StartsWith("ERREUR : L'option --scenario ne s'emploie pas avec le moteur agents", erreurs.ToString());
        Assert.Contains("Exemple : ./simu lot --matchs 100", erreurs.ToString());
        Assert.Equal("", sortie.ToString());
        // L'exemple affiché, lancé tel quel (avec un lot plus petit), réussit.
        var ok = new StringWriter { NewLine = "\n" };
        Assert.Equal(0, Application.Lancer(new[] { "lot", "--matchs", "2" }, ok, new StringWriter(), racine));
    }

    [Fact(DisplayName = "Commande lot : un scénario nommé par les seuils mais absent des données arrête la commande avec un message en français, code 1")]
    public void ScenarioAbsentDesDonnees()
    {
        string seuils = EnTeteDix + "| E2 | hauteur_dernier_defenseur_A | base puis fantome | — | — | mètres | 1 | essai | au-dessus de 0 | 2 sur 2 |\n";
        string racine = RacineAvecDeuxScenarios(seuils, out _);
        var sortie = new StringWriter { NewLine = "\n" };
        var erreurs = new StringWriter { NewLine = "\n" };
        int code = Application.Lancer(new[] { "lot", "--matchs", "2" }, sortie, erreurs, racine);
        Assert.Equal(Application.CodeErreur, code);
        Assert.Contains("Scénario inconnu : « fantome »", erreurs.ToString());
        Assert.DoesNotContain("   at ", erreurs.ToString());
    }
}

/// <summary>Les débuts de ligne que les tests écartent pour comparer deux lancements.</summary>
internal static class CommandeLotConstantes
{
    public const string Duree = Jeu.Commande.Commandes.CommandeLot.DebutDeLaLigneDeDuree;
    public const string Estimation = Jeu.Commande.Commandes.CommandeLot.DebutDeLaLigneDEstimation;
}
