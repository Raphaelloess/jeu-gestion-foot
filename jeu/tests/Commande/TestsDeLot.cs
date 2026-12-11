using System.Text.RegularExpressions;
using Jeu.Commande;
using Jeu.Commande.Commandes;
using Jeu.Lot;
using Jeu.Match.Contrat;
using Jeu.Match.Factice;
using Jeu.Mesures;
using Xunit;

namespace Jeu.Tests.LigneDeCommande;

/// <summary>La commande lot, de bout en bout. Sauf mention, les matchs ne durent qu'une minute : les seuils d'essai sont alors rouges, c'est attendu.</summary>
public class TestsDeLot
{
    private sealed record Resultat(int Code, string Sortie, string Erreurs)
    {
        public string[] Lignes => Sortie.TrimEnd('\n').Split('\n');

        /// <summary>Tout l'affichage sauf la ligne de durée, la seule qui varie d'un lancement à l'autre.</summary>
        public string SansLaDuree => string.Join("\n", Lignes.Where(l => !l.StartsWith(CommandeLot.DebutDeLaLigneDeDuree)));

        public string[] LignesDeTests => Lignes.Where(l => l.StartsWith("ESSAI-")).ToArray();
    }

    private static Resultat Lancer(string racine, params string[] args)
    {
        var sortie = new StringWriter { NewLine = "\n" };
        var erreurs = new StringWriter { NewLine = "\n" };
        int code = Application.Lancer(args, sortie, erreurs, racine);
        return new Resultat(code, sortie.ToString(), erreurs.ToString());
    }

    private static string RacineCourte()
    {
        string racine = Depot.CopieDesDonneesFactice();
        Depot.EcrireReglage(racine, "temps.duree_du_match", "1,");
        Depot.EcrireReglage(racine, "temps.pas_par_seconde", "10,");
        return racine;
    }

    private static void EstUneErreurPrevue(Resultat r, params string[] morceaux)
    {
        Assert.Equal(Application.CodeErreur, r.Code);
        Assert.StartsWith("ERREUR : ", r.Erreurs);
        foreach (string m in morceaux) Assert.Contains(m, r.Erreurs);
        Assert.DoesNotContain("Exception", r.Erreurs);
        Assert.DoesNotContain("   at ", r.Erreurs);
        Assert.Equal("", r.Sortie);
    }

    private const string Seuils = "donnees/factice/seuils-d-essai.md";

    [Fact(DisplayName = "Commande lot : l'affichage suit la maquette 3 du plan, chaque ligne du tableau finit par VERT ou ROUGE")]
    public void Affichage()
    {
        string racine = RacineCourte();
        Resultat r = Lancer(racine, "lot", "--matchs", "6");
        Assert.Equal(0, r.Code);
        Assert.Equal("", r.Erreurs);
        string[] l = r.Lignes;
        Assert.Equal("Lot : 6 matchs, graines 1 à 6, moteur factice version 1 (par défaut ; MOTEUR FACTICE : ce n'est pas encore du football), scénario essai (par défaut)", l[0]);
        Assert.Matches(new Regex(@"^Seuils lus dans : donnees/factice/seuils-d-essai\.md      \(empreinte [0-9a-f]{4}\.[0-9a-f]{4}\.[0-9a-f]{4}\)$"), l[1]);
        for (int i = 1; i <= 6; i++) Assert.Equal($"Avancement : {i} / 6", l[1 + i]);
        Assert.Equal("", l[8]);
        Assert.Matches(new Regex("^Test +Grandeur +Mesuré +Attendu +Verdict$"), l[9]);
        Assert.Equal(6, r.LignesDeTests.Length);
        Assert.All(r.LignesDeTests, ligne => Assert.Matches(new Regex(" (VERT|ROUGE)$"), ligne));
        Assert.Contains(l, x => Regex.IsMatch(x, @"^\d verts? sur 6\."));
        Assert.Contains("Contrôle du code (hors compte) : anomalies techniques 0, attendu 0. CORRECT", l);
        Assert.Contains("Pour voir un match du lot, par exemple le premier : ./simu rejouer --graine 1", l);
        Assert.Contains("Détail par match (tableur) : sorties/lots/lot-factice-essai-graines-1-a-6/matchs.csv", l);
        Assert.Contains("À recopier dans le compteur de cycles :", l);
        Assert.Contains("  Version du code          : à remplir", l);
        Assert.Contains("  Graines                  : 1 à 6 (6 matchs)", l);
        Assert.Contains(l, x => Regex.IsMatch(x, @"^  Empreinte des réglages   : [0-9a-f.]{14} "));
        Assert.Contains(l, x => Regex.IsMatch(x, @"^  Empreinte des seuils     : [0-9a-f.]{14} "));
        // La durée : une ligne à part, la dernière, qui dit qu'elle varie.
        Assert.StartsWith(CommandeLot.DebutDeLaLigneDeDuree, l[^1]);
        Assert.Contains("varie d'une machine à l'autre", l[^1]);
        Assert.Single(l, x => x.Contains("Durée"));
    }

    [Fact(DisplayName = "Commande lot : deux lots identiques donnent deux affichages et deux dossiers identiques, au caractère près")]
    public void DeuxLotsIdentiques()
    {
        string racine = RacineCourte();
        string dossier = Path.Combine(racine, "sorties", "lots", "lot-factice-essai-graines-1-a-6");
        Resultat un = Lancer(racine, "lot", "--matchs", "6");
        string tableauUn = File.ReadAllText(Path.Combine(dossier, "tableau.txt"));
        string detailUn = File.ReadAllText(Path.Combine(dossier, "matchs.csv"));
        Resultat deux = Lancer(racine, "lot", "--matchs", "6");
        Assert.Equal(un.SansLaDuree, deux.SansLaDuree);
        Assert.Equal(tableauUn, File.ReadAllText(Path.Combine(dossier, "tableau.txt")));
        Assert.Equal(detailUn, File.ReadAllText(Path.Combine(dossier, "matchs.csv")));

        // Le tableau enregistré : l'affichage, sans l'avancement ni la durée.
        string attendu = string.Join("\n", un.Lignes.Where(x => !x.StartsWith("Avancement : ") && !x.StartsWith(CommandeLot.DebutDeLaLigneDeDuree))).TrimEnd('\n') + "\n";
        Assert.Equal(attendu, tableauUn);
        Assert.DoesNotContain("Durée", tableauUn);
        Assert.DoesNotContain('\r', tableauUn + detailUn);
    }

    [Fact(DisplayName = "Commande lot : aucun journal n'est écrit, et l'empreinte d'une graine dans matchs.csv est celle de la commande match")]
    public void PasDeJournalEtMemeEmpreinte()
    {
        string racine = RacineCourte();
        Resultat r = Lancer(racine, "lot", "--matchs", "4", "--premiere-graine", "41");
        Assert.Equal(0, r.Code);
        Assert.False(Directory.Exists(Path.Combine(racine, "sorties", "matchs")), "Un lot ne doit écrire aucun journal.");
        string[] fichiers = Directory.GetFiles(Path.Combine(racine, "sorties"), "*", SearchOption.AllDirectories).Select(f => Path.GetFileName(f)!).OrderBy(n => n, StringComparer.Ordinal).ToArray();
        Assert.Equal(new[] { "matchs.csv", "tableau.txt" }, fichiers);

        string[] detail = File.ReadAllText(Path.Combine(racine, "sorties", "lots", "lot-factice-essai-graines-41-a-44", "matchs.csv")).TrimEnd('\n').Split('\n');
        Assert.Equal(5, detail.Length);
        Assert.Equal(new[] { "41", "42", "43", "44" }, detail.Skip(1).Select(x => x.Split(';')[0]).ToArray());

        Resultat match = Lancer(racine, "match", "--graine", "42");
        string empreinte = match.Lignes.Single(x => x.StartsWith("Empreinte : ")).Substring("Empreinte : ".Length);
        Assert.Equal(empreinte, detail[2].Split(';')[1]);
    }

    [Fact(DisplayName = "Commande lot : --premiere-graine décale les graines, et la commande rejouer affichée reprend les options reçues")]
    public void PremiereGraineEtOptions()
    {
        string racine = RacineCourte();
        Resultat r = Lancer(racine, "lot", "--matchs", "3", "--premiere-graine", "2001", "--moteur", "factice", "--scenario", "essai");
        Assert.Equal(0, r.Code);
        Assert.Equal("Lot : 3 matchs, graines 2001 à 2003, moteur factice version 1 (demandé par --moteur ; MOTEUR FACTICE : ce n'est pas encore du football), scénario essai (demandé par --scenario)", r.Lignes[0]);
        Assert.Contains("Pour voir un match du lot, par exemple le premier : ./simu rejouer --graine 2001 --moteur factice --scenario essai", r.Lignes);
        Assert.Contains("  Graines                  : 2001 à 2003 (3 matchs)", r.Lignes);
        Assert.True(File.Exists(Path.Combine(racine, "sorties", "lots", "lot-factice-essai-graines-2001-a-2003", "tableau.txt")));
    }

    [Fact(DisplayName = "Commande lot : une valeur changée dans le fichier de réglages change une ligne du tableau ; remise, le tableau redevient le premier")]
    public void UneValeurChangeeChangeUneLigne()
    {
        string racine = RacineCourte();
        string reglages = Path.Combine(racine, "donnees", "factice", "reglages.json");
        string origine = File.ReadAllText(reglages);
        Resultat avant = Lancer(racine, "lot", "--matchs", "4");

        Depot.EcrireReglage(racine, "ballon.hauteur_max", "3,");
        Resultat pendant = Lancer(racine, "lot", "--matchs", "4");
        string[] a = avant.LignesDeTests, p = pendant.LignesDeTests;
        Assert.Equal(a.Length, p.Length);
        // Une seule ligne change : celle de la hauteur du ballon.
        string[] changees = a.Where((ligne, i) => ligne != p[i]).ToArray();
        Assert.Single(changees);
        Assert.Contains("hauteur_moyenne_du_ballon", changees[0]);
        // L'empreinte des réglages change aussi : le changement se voit dans le bloc à recopier.
        Assert.NotEqual(avant.Lignes.Single(x => x.Contains("Empreinte des réglages")), pendant.Lignes.Single(x => x.Contains("Empreinte des réglages")));

        File.WriteAllText(reglages, origine);
        Resultat apres = Lancer(racine, "lot", "--matchs", "4");
        Assert.Equal(avant.SansLaDuree, apres.SansLaDuree);
    }

    [Fact(DisplayName = "Commande lot : avec les fichiers du dépôt (matchs complets), toutes les lignes des seuils d'essai sont VERT")]
    public void ReglagesParDefautToutVert()
    {
        string racine = Depot.CopieDesDonneesFactice();
        Resultat r = Lancer(racine, "lot", "--matchs", "8");
        Assert.Equal(0, r.Code);
        Assert.True(r.LignesDeTests.Length >= 4);
        Assert.All(r.LignesDeTests, ligne => Assert.EndsWith(" VERT", ligne));
        Assert.Contains($"{r.LignesDeTests.Length} verts sur {r.LignesDeTests.Length}.", r.Lignes);
        Assert.Contains(r.Lignes, x => x.EndsWith("CORRECT"));
    }

    [Fact(DisplayName = "Commande lot : un seuil changé dans le fichier change l'empreinte des seuils et peut faire passer une ligne au ROUGE")]
    public void UnSeuilChange()
    {
        string racine = RacineCourte();
        Resultat avant = Lancer(racine, "lot", "--matchs", "2");
        Depot.Remplacer(racine, Seuils, "| 0.45 | 0.55 |", "| 0.99 | 1 |");
        Resultat apres = Lancer(racine, "lot", "--matchs", "2");
        Assert.NotEqual(avant.Lignes[1], apres.Lignes[1]);
        Assert.EndsWith(" ROUGE", apres.LignesDeTests.Single(x => x.Contains("part_des_contacts_A")));
    }

    [Fact(DisplayName = "Commande lot : une grandeur inconnue ou un autre scénario dans le fichier des seuils donne NON MESURÉ, compté à part")]
    public void NonMesureDansLaCommande()
    {
        string racine = RacineCourte();
        Depot.Remplacer(racine, Seuils, "| ESSAI-1 | rebonds_par_match | essai |", "| ESSAI-1 | grandeur_qui_n_existe_pas | essai |");
        Depot.Remplacer(racine, Seuils, "| ESSAI-3 | part_des_contacts_A | essai |", "| ESSAI-3 | part_des_contacts_A | essai, autre |");
        Resultat r = Lancer(racine, "lot", "--matchs", "2");
        Assert.Equal(0, r.Code);
        Assert.EndsWith("NON MESURÉ (grandeur inconnue du module Mesures)", r.LignesDeTests[0]);
        Assert.EndsWith("NON MESURÉ (scénario non joué dans ce lot)", r.LignesDeTests[2]);
        Assert.Contains(r.Lignes, x => Regex.IsMatch(x, @"^\d verts? sur 6\..* 2 non mesurés\.$"));
    }

    /// <summary>
    /// Le moteur factice, auquel on fait émettre en plus des anomalies techniques. Il garde le nom et la
    /// version du factice : la commande lit donc les mêmes fichiers et les mêmes seuils.
    /// </summary>
    private sealed class MoteurAvecAnomalies : IMoteurDeMatch
    {
        private readonly MoteurFactice _factice = new();
        private readonly Func<long, int> _anomaliesPourLaGraine;

        public MoteurAvecAnomalies(Func<long, int> anomaliesPourLaGraine) => _anomaliesPourLaGraine = anomaliesPourLaGraine;

        public string Nom => _factice.Nom;
        public int Version => _factice.Version;
        public IReadOnlyList<string> ReglagesDemandes => _factice.ReglagesDemandes;
        public IReadOnlyList<string> ReglagesTactiquesLus => _factice.ReglagesTactiquesLus;
        public IReadOnlyList<string> ReglagesTactiquesConnusNonLus => _factice.ReglagesTactiquesConnusNonLus;

        public IEnumerable<LigneDuJournal> Jouer(EntreeDuMatch entree)
        {
            foreach (LigneDuJournal ligne in _factice.Jouer(entree)) yield return ligne;
            for (int i = 0; i < _anomaliesPourLaGraine(entree.Graine); i++)
                yield return new Evenement { Pas = 0, Genre = Catalogue.GenreAnomalieTechnique, Issue = "fabriquee_par_le_test" };
        }
    }

    private static Resultat LancerLeLot(string racine, Func<long, int> anomaliesPourLaGraine, params string[] args)
    {
        var sortie = new StringWriter { NewLine = "\n" };
        var erreurs = new StringWriter { NewLine = "\n" };
        var commande = new CommandeLot(_ => new MoteurAvecAnomalies(anomaliesPourLaGraine));
        int code = commande.Executer(new Contexte(racine, sortie, erreurs), args);
        return new Resultat(code, sortie.ToString(), erreurs.ToString());
    }

    [Fact(DisplayName = "Commande lot (reprise R2) : une anomalie technique donne DÉFAUT et le code de sortie 1 ; sans anomalie, CORRECT et 0")]
    public void CodeDeSortieEnCasDeDefaut()
    {
        string racine = RacineCourte();

        // Le témoin : le même moteur d'essai sans aucune anomalie rend 0, et l'affichage du factice.
        Resultat sain = LancerLeLot(racine, _ => 0, "--matchs", "4");
        Assert.Equal(Application.CodeReussite, sain.Code);
        Assert.Contains("Contrôle du code (hors compte) : anomalies techniques 0, attendu 0. CORRECT", sain.Lignes);
        Assert.Equal(Lancer(racine, "lot", "--matchs", "4").SansLaDuree, sain.SansLaDuree);

        // Trois anomalies en tout : une à la graine 2, deux à la graine 4.
        Resultat r = LancerLeLot(racine, graine => graine == 2 ? 1 : graine == 4 ? 2 : 0, "--matchs", "4");
        Assert.Equal(Application.CodeErreur, r.Code);
        Assert.Equal(1, r.Code);
        Assert.Equal("", r.Erreurs);
        Assert.Contains(
            "Contrôle du code (hors compte) : anomalies techniques 3, attendu 0. DÉFAUT : c'est un défaut du code, " +
            "le tableau n'est pas à lire. Copie tout cet affichage et donne-le au CEO.", r.Lignes);
        Assert.DoesNotContain(r.Lignes, l => l.EndsWith(RenduDuLot.ControleCorrect));
        Assert.Contains("  Contrôle du code         : anomalies techniques 3, attendu 0", r.Lignes);
        // Le défaut ne compte pas dans « N verts sur M » : la ligne du compte est celle du lot sain.
        Assert.Equal(sain.Lignes.Single(l => l.Contains(" sur 6.")), r.Lignes.Single(l => l.Contains(" sur 6.")));

        // Le tableau et le détail sont tout de même enregistrés : ce sont les pièces à montrer.
        string dossier = Path.Combine(racine, "sorties", "lots", "lot-factice-essai-graines-1-a-4");
        Assert.Contains("DÉFAUT", File.ReadAllText(Path.Combine(dossier, CommandeLot.FichierDuTableau)));
        string[] detail = File.ReadAllText(Path.Combine(dossier, CommandeLot.FichierDuDetail)).TrimEnd('\n').Split('\n');
        int colonne = Array.IndexOf(detail[0].Split(';'), Catalogue.AnomaliesTechniques);
        Assert.True(colonne >= 0, "La colonne des anomalies techniques manque dans matchs.csv.");
        Assert.Equal(new[] { "0", "1", "0", "2" }, detail.Skip(1).Select(l => l.Split(';')[colonne]).ToArray());
    }

    [Fact(DisplayName = "Commande lot : --matchs absent, pas un nombre, nul ou trop grand : message en français qui dit quoi taper")]
    public void NombreDeMatchsRefuse()
    {
        EstUneErreurPrevue(Lancer(Depot.Racine, "lot"), "Il manque le nombre de matchs.", "./simu lot --matchs 1000");
        EstUneErreurPrevue(Lancer(Depot.Racine, "lot", "--matchs", "abc"), "Le nombre de matchs « abc » n'est pas un nombre entier.", "./simu lot --matchs 1000");
        EstUneErreurPrevue(Lancer(Depot.Racine, "lot", "--matchs", "2.5"), "n'est pas un nombre entier");
        EstUneErreurPrevue(Lancer(Depot.Racine, "lot", "--matchs", "-3"), "n'est pas un nombre entier");
        EstUneErreurPrevue(Lancer(Depot.Racine, "lot", "--matchs", "0"), "Un lot joue entre 1 et 1000000 matchs.");
        EstUneErreurPrevue(Lancer(Depot.Racine, "lot", "--matchs", "1000001"), "Un lot joue entre 1 et 1000000 matchs.");
        EstUneErreurPrevue(Lancer(Depot.Racine, "lot", "--matchs"), "L'option --matchs attend une valeur");
        EstUneErreurPrevue(Lancer(Depot.Racine, "lot", "--matchs", "10", "--premiere-graine", "abc"), "La première graine « abc »", "--premiere-graine 2001");
        EstUneErreurPrevue(Lancer(Depot.Racine, "lot", "--matchs", "10", "--premiere-graine", "9007199254740990"), "trop grande pour un lot de 10 matchs");
    }

    [Fact(DisplayName = "Commande lot : scénario ou moteur inconnu : message en français, avec la liste des noms possibles")]
    public void ScenarioOuMoteurInconnu()
    {
        EstUneErreurPrevue(Lancer(Depot.Racine, "lot", "--matchs", "10", "--scenario", "inconnu"),
            "Scénario inconnu : « inconnu » (demandé par --scenario).", "Scénarios possibles pour le moteur agents : base,");
        EstUneErreurPrevue(Lancer(Depot.Racine, "lot", "--matchs", "10", "--moteur", "turbo"), "Moteur inconnu : « turbo »");
    }

    [Fact(DisplayName = "Commande lot : fichier des seuils absent, mal formé ou avec une virgule : arrêt avant de jouer, avec le fichier et la ligne")]
    public void FichierDesSeuilsRefuse()
    {
        string racine = RacineCourte();
        string fichier = Path.Combine(racine, "donnees", "factice", "seuils-d-essai.md");
        string origine = File.ReadAllText(fichier);
        int ligneEssai1 = origine.Split('\n').ToList().FindIndex(x => x.StartsWith("| ESSAI-1 ")) + 1;

        Depot.Remplacer(racine, Seuils, "| 950 | 1050 |", "| 950,5 | 1050 |");
        EstUneErreurPrevue(Lancer(racine, "lot", "--matchs", "2"),
            $"Fichier mal formé : donnees/factice/seuils-d-essai.md, ligne {ligneEssai1}", "écris 2.5 et pas 2,5");

        File.WriteAllText(fichier, origine.Replace("| ESSAI-1 | rebonds_par_match | essai |", "| ESSAI-1 | rebonds_par_match |"));
        EstUneErreurPrevue(Lancer(racine, "lot", "--matchs", "2"),
            $"Fichier mal formé : donnees/factice/seuils-d-essai.md, ligne {ligneEssai1}", "7 colonnes, il en faut 8");

        File.Delete(fichier);
        EstUneErreurPrevue(Lancer(racine, "lot", "--matchs", "2"), "Fichier introuvable : donnees/factice/seuils-d-essai.md");
        Assert.False(Directory.Exists(Path.Combine(racine, "sorties")), "Rien ne doit être joué ni écrit quand les seuils sont refusés.");
    }

    [Fact(DisplayName = "Commande lot : --seulement ne juge que le test nommé et le dit")]
    public void Seulement()
    {
        string racine = RacineCourte();
        Resultat r = Lancer(racine, "lot", "--matchs", "4", "--seulement", "ESSAI-2");
        Assert.Equal(0, r.Code);
        Assert.Single(r.LignesDeTests);
        Assert.StartsWith("ESSAI-2 ", r.LignesDeTests[0]);
        Assert.Contains(r.Lignes, x => x.StartsWith("Lot partiel : seul le test ESSAI-2 est joué et jugé"));
        Assert.Contains(r.Lignes, x => Regex.IsMatch(x, @"^\d verts? sur 1\."));
    }

    [Fact(DisplayName = "Commande lot : --seulement avec un nom inconnu : message en français, avec la liste des tests, rien n'est joué")]
    public void SeulementInconnu()
    {
        string racine = RacineCourte();
        EstUneErreurPrevue(Lancer(racine, "lot", "--matchs", "4", "--seulement", "NOPE-1"),
            "Test inconnu : « NOPE-1 » (demandé par --seulement).", "Tests possibles dans donnees/factice/seuils-d-essai.md : ESSAI-1, ESSAI-2",
            "Exemple : ./simu lot --matchs 1000 --seulement ESSAI-1");
        EstUneErreurPrevue(Lancer(racine, "lot", "--matchs", "4", "--seulement"), "L'option --seulement attend une valeur");
        Assert.False(Directory.Exists(Path.Combine(racine, "sorties")));
    }
}
