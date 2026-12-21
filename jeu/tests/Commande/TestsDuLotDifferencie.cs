using Jeu.Commande;
using Jeu.Commande.Commandes;
using Jeu.Donnees;
using Jeu.Match.Agents;
using Jeu.Match.Contrat;
using Jeu.Mesures;
using Xunit;

namespace Jeu.Tests.LigneDeCommande;

/// <summary>
/// « ./simu lot --differencie » (chantier 0 de l'audit du 2026-12-20), de bout en bout, sur de vrais matchs du moteur à agents raccourcis
/// à une minute de jeu effectif (comme les autres tests de lot). Aucun test ici ne fixe une valeur de football : ils vérifient la commande,
/// ses fichiers, ses codes de sortie, le déterminisme, et que l'outil ne change pas le match joué.
/// </summary>
public class TestsDuLotDifferencie
{
    private sealed record Resultat(int Code, string Sortie, string Erreurs)
    {
        public string SansLaDuree => string.Join("\n", Sortie.TrimEnd('\n').Split('\n').Where(l => !l.StartsWith(CommandeLot.DebutDeLaLigneDeDuree)));
    }

    private static string RacineCourte()
    {
        string racine = Depot.CopieDesDonnees();
        // Des matchs d'une minute de jeu effectif (comme TestsDuLotADeuxScenarios) : tout le circuit tourne, en une seconde.
        Depot.Remplacer(racine, "donnees/reglages/agents.json", "\"valeur\": 16800", "\"valeur\": 600");
        return racine;
    }

    private static Resultat Lancer(string racine, params string[] args) => Lancer(racine, new CommandeLot(), args);

    private static Resultat Lancer(string racine, CommandeLot commande, params string[] args)
    {
        var sortie = new StringWriter { NewLine = "\n" };
        var erreurs = new StringWriter { NewLine = "\n" };
        int code = commande.Executer(new Contexte(racine, sortie, erreurs), args);
        return new Resultat(code, sortie.ToString(), erreurs.ToString());
    }

    private static string[] Mots(string exemple) => exemple.Split(' ').Skip(2).ToArray(); // « ./simu lot … » sans les deux premiers mots

    [Fact(DisplayName = "Lot différencié : la commande joue le scénario de mesure, affiche les neuf sections, écrit rapport.txt et matchs.csv, et rend 0")]
    public void DeBoutEnBout()
    {
        string racine = RacineCourte();
        Resultat r = Lancer(racine, "--matchs", "2", "--differencie");
        Assert.Equal(0, r.Code);
        Assert.Equal("", r.Erreurs);
        Assert.Contains("Lot différencié : 2 matchs, graines 1 à 2, moteur agents version", r.Sortie);
        Assert.Contains("Équipes : A = equipe-forte avec la tactique mesure-pressing-haut ; B = equipe-faible avec la tactique mesure-bloc-bas", r.Sortie);
        Assert.Contains("Avancement : 2 / 2", r.Sortie);
        foreach (string titre in new[] { "1. DOMINATION", "2. PAR POSSESSION", "3. PREMIÈRE TOUCHE", "4. LE TIR", "5. PRESSION DU PORTEUR", "6. PASSES",
                     "7. FAUTES ET DUELS", "8. DÉFENSE SUR LE PORTEUR", "9. DISPERSION ENTRE MATCHS" })
            Assert.Contains(titre, r.Sortie);
        Assert.Contains("Gardien : provisoire dans le moteur actuel", r.Sortie);
        Assert.Contains("Contrôle du code : anomalies techniques 0, attendu 0. CORRECT", r.Sortie);
        Assert.Contains("Durée de ce lot : ", r.Sortie);
        Assert.DoesNotContain("Exception", r.Sortie);

        string dossier = Path.Combine(racine, "sorties", "lots", "lot-agents-differencie-graines-1-a-2");
        Assert.Equal(new[] { "matchs.csv", "rapport.txt" }, Directory.GetFiles(dossier).Select(Path.GetFileName).OrderBy(x => x).ToArray());
        string[] detail = File.ReadAllLines(Path.Combine(dossier, "matchs.csv"));
        Assert.Equal(3, detail.Length);
        Assert.StartsWith("graine;empreinte;buts de A;", detail[0]);
        Assert.Matches("^1;[0-9a-f]{4}\\.[0-9a-f]{4}\\.[0-9a-f]{4};", detail[1]);
        Assert.Matches("^2;[0-9a-f]{4}\\.[0-9a-f]{4}\\.[0-9a-f]{4};", detail[2]);
        // Le rapport enregistré est celui de l'écran, sans la ligne de durée.
        string enregistre = File.ReadAllText(Path.Combine(dossier, "rapport.txt"));
        Assert.Contains("TABLEAU DE BORD DU LOT DIFFÉRENCIÉ", enregistre);
        Assert.DoesNotContain("Avancement", enregistre);
    }

    [Fact(DisplayName = "Lot différencié : même graines, même rapport (au caractère près, hors la ligne de durée), et le rapport est enregistré à l'identique")]
    public void Determinisme()
    {
        string racine = RacineCourte();
        Resultat un = Lancer(racine, "--matchs", "2", "--differencie");
        string rapportUn = File.ReadAllText(Path.Combine(racine, "sorties", "lots", "lot-agents-differencie-graines-1-a-2", "rapport.txt"));
        string detailUn = File.ReadAllText(Path.Combine(racine, "sorties", "lots", "lot-agents-differencie-graines-1-a-2", "matchs.csv"));
        Resultat deux = Lancer(racine, "--matchs", "2", "--differencie");
        Assert.Equal(un.SansLaDuree, deux.SansLaDuree);
        Assert.Equal(rapportUn, File.ReadAllText(Path.Combine(racine, "sorties", "lots", "lot-agents-differencie-graines-1-a-2", "rapport.txt")));
        Assert.Equal(detailUn, File.ReadAllText(Path.Combine(racine, "sorties", "lots", "lot-agents-differencie-graines-1-a-2", "matchs.csv")));
        // --premiere-graine décale les graines.
        Resultat decale = Lancer(racine, "--matchs", "1", "--premiere-graine", "7", "--differencie");
        Assert.Contains("graines 7 à 7", decale.Sortie);
        Assert.True(File.Exists(Path.Combine(racine, "sorties", "lots", "lot-agents-differencie-graines-7-a-7", "rapport.txt")));
    }

    [Fact(DisplayName = "Lot différencié : l'outil ne change pas le match (l'empreinte du lot est celle du même match joué sans observateur de décisions)")]
    public void LOutilNeChangePasLeMatch()
    {
        string racine = RacineCourte();
        Lancer(racine, "--matchs", "1", "--differencie");
        string[] detail = File.ReadAllLines(Path.Combine(racine, "sorties", "lots", "lot-agents-differencie-graines-1-a-1", "matchs.csv"));
        string empreinteDuLot = detail[1].Split(';')[1];

        PreparationDuMatch prep = PreparationDuMatch.PreparerUnScenarioDeMesure(racine, "differencie", "./simu lot --matchs 20 --differencie");
        Fin fin = JournalDuMatch.Jouer(prep.Moteur, prep.Entree(1, ecrireLesPositions: true)).Select(l => l.Ligne).OfType<Fin>().Single();
        Assert.Equal(fin.Empreinte, empreinteDuLot);
    }

    [Theory(DisplayName = "Lot différencié : une option incompatible est refusée (code 1, message en français) et l'Exemple du message marche tel quel")]
    [InlineData("--seulement", "ETA1")]
    [InlineData("--scenario", "base")]
    [InlineData("--moteur", "factice")]
    public void OptionsIncompatibles(string option, string valeur)
    {
        string racine = RacineCourte();
        var sortie = new StringWriter { NewLine = "\n" };
        var erreurs = new StringWriter { NewLine = "\n" };
        int code = Application.Lancer(new[] { "lot", "--matchs", "1", "--differencie", option, valeur }, sortie, erreurs, racine);
        Assert.Equal(Application.CodeErreur, code);
        Assert.StartsWith("ERREUR : ", erreurs.ToString());
        Assert.Contains("--differencie", erreurs.ToString());
        Assert.DoesNotContain("Exception", erreurs.ToString());
        Assert.Equal("", sortie.ToString());

        // L'Exemple affiché marche tel quel et rend 0.
        string exemple = erreurs.ToString().Split('\n').Single(l => l.StartsWith("Exemple : ")).Substring("Exemple : ".Length);
        Assert.Equal("./simu lot --matchs 20 --differencie", exemple);
        var sortie2 = new StringWriter { NewLine = "\n" };
        var erreurs2 = new StringWriter { NewLine = "\n" };
        int code2 = Application.Lancer(Mots("./simu " + exemple), sortie2, erreurs2, racine);
        Assert.Equal(0, code2);
        Assert.Equal("", erreurs2.ToString());
        Assert.Contains("Lot différencié : 20 matchs", sortie2.ToString());
    }

    [Fact(DisplayName = "Lot différencié : sans le fichier du scénario de mesure, la commande s'arrête avec un message, code 1")]
    public void ScenarioIntrouvable()
    {
        string racine = RacineCourte();
        File.Delete(Path.Combine(racine, "donnees", "mesure", "differencie.json"));
        var sortie = new StringWriter { NewLine = "\n" };
        var erreurs = new StringWriter { NewLine = "\n" };
        int code = Application.Lancer(new[] { "lot", "--matchs", "1", "--differencie" }, sortie, erreurs, racine);
        Assert.Equal(Application.CodeErreur, code);
        Assert.StartsWith("ERREUR : ", erreurs.ToString());
        Assert.Contains("donnees/mesure/differencie.json manque", erreurs.ToString());
        Assert.Contains("Exemple : ./simu lot --matchs 1 --seulement ETA1", erreurs.ToString());
        Assert.Equal("", sortie.ToString());
    }

    /// <summary>Le moteur à agents, auquel on fait émettre en plus une anomalie technique : même nom et même version, mêmes fichiers lus.</summary>
    private sealed class MoteurAgentsAvecAnomalie : IMoteurDeMatch
    {
        private readonly MoteurAgents _vrai = (MoteurAgents)Moteurs.Trouver(MoteurAgents.NomDuMoteur, "test", "./simu lot");
        public string Nom => _vrai.Nom;
        public int Version => _vrai.Version;
        public IReadOnlyList<string> ReglagesDemandes => _vrai.ReglagesDemandes;
        public IReadOnlyList<string> ReglagesTactiquesLus => _vrai.ReglagesTactiquesLus;
        public IReadOnlyList<string> ReglagesTactiquesConnusNonLus => _vrai.ReglagesTactiquesConnusNonLus;

        public IEnumerable<LigneDuJournal> Jouer(EntreeDuMatch entree)
        {
            foreach (LigneDuJournal ligne in _vrai.Jouer(entree)) yield return ligne;
            yield return new Evenement { Pas = 0, Genre = Catalogue.GenreAnomalieTechnique, Issue = "fabriquee_par_le_test" };
        }
    }

    [Fact(DisplayName = "Lot différencié : une anomalie technique donne DÉFAUT et le code de sortie 1")]
    public void AnomalieTechnique()
    {
        string racine = RacineCourte();
        Resultat r = Lancer(racine, new CommandeLot(_ => new MoteurAgentsAvecAnomalie()), "--matchs", "1", "--differencie");
        Assert.Equal(Application.CodeErreur, r.Code);
        Assert.Contains("Contrôle du code : anomalies techniques 1, attendu 0. DÉFAUT : c'est un défaut du code", r.Sortie);
    }

    [Fact(DisplayName = "Lot différencié (données) : les attributs vont de 30 à 80, l'équipe A est forte et l'équipe B faible, les tactiques sont opposées")]
    public void LesDonneesDuScenario()
    {
        var donnees = new DonneesDuJeu(Depot.Racine);
        ScenarioLu s = donnees.LireScenarioDeMesure("agents", "differencie");
        EquipeLue fort = donnees.LireEquipe("agents", s.EquipeA), faible = donnees.LireEquipe("agents", s.EquipeB);
        static IEnumerable<long> Attributs(EquipeLue e, bool gardien) =>
            e.Joueurs.Where(j => j.Qualites.Chercher("gardien")!.EnBooleen() == gardien).SelectMany(j =>
                LectureDesEquipes.Attributs.Concat(LectureDesEquipes.AttributsAeriens).Select(a => j.Qualites.Chercher(a)!.EnEntier()));
        long[] f = Attributs(fort, false).ToArray(), w = Attributs(faible, false).ToArray();
        Assert.Equal(80, f.Max());
        Assert.Equal(30, w.Min());
        Assert.True(f.Min() >= 30 && w.Max() <= 80);
        Assert.True(f.Min() > w.Max(), "Chaque attribut de champ de l'équipe forte dépasse ceux de l'équipe faible.");
        // Gardien différent (les attributs sont écrits ; le moteur actuel ne les lit pas : gardien provisoire).
        Assert.NotEqual(Attributs(fort, true).First(), Attributs(faible, true).First());
        // Tactiques opposées : pressing haut et passes courtes contre bloc bas et jeu long.
        TactiqueLue a = donnees.LireTactique(s.TactiqueA), b = donnees.LireTactique(s.TactiqueB);
        Assert.Equal(5, a.Reglages.Chercher("consignes")!.Chercher("bloc")!.Chercher("hauteur")!.EnEntier());
        Assert.Equal(1, b.Reglages.Chercher("consignes")!.Chercher("bloc")!.Chercher("hauteur")!.EnEntier());
        Assert.Equal("courte", a.Reglages.Chercher("consignes")!.Chercher("relance")!.Chercher("type")!.EnTexte());
        Assert.Equal("longue", b.Reglages.Chercher("consignes")!.Chercher("relance")!.Chercher("type")!.EnTexte());
    }
}
