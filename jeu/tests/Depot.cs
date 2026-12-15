using Jeu.Match.Contrat;
using Jeu.Match.Factice;
using Jeu.Noyau;

namespace Jeu.Tests;

/// <summary>Ce dont les tests ont besoin pour retrouver le dossier jeu/ et fabriquer des matchs courts.</summary>
public static class Depot
{
    /// <summary>Le dossier jeu/ : celui qui contient le lanceur « simu » et le dossier « src ».</summary>
    public static string Racine { get; } =
        Jeu.Commande.Programme.TrouverLaRacine(AppContext.BaseDirectory)
        ?? throw new InvalidOperationException("Dossier jeu/ introuvable autour des tests.");

    private static readonly List<string> Copies = new();

    /// <summary>
    /// Tâche 2.2g : les sept valeurs « controle.* » retirées du fichier de réglages le 2026-12-13 (reussite_base 0,95 ;
    /// perte_vitesse 0,02 ; perte_pression 0,15 ; perte_interception 0,25 ; perte_rebond 0,10 ; gain_technique 0,2 ;
    /// rebond 2 m) et le plafond de bornerP (0,95). Pour les tests de non-régression, qui rejouent le contrôle d'avant
    /// (MoteurAgents.ControleALAncienne) et doivent retrouver les empreintes enregistrées avant la tâche.
    /// </summary>
    public static readonly Jeu.Match.Agents.Physique.PhysiqueDuPas.ControleDAvant ControleDAvant = new(0.95, 0.02, 0.15, 0.25, 0.10, 0.2, 2.0, 0.95);

    public static string Chemin(params string[] morceaux) => Path.Combine(new[] { Racine }.Concat(morceaux).ToArray());

    /// <summary>Un dossier temporaire qui contient une copie de jeu/donnees/, pour abîmer des fichiers sans toucher aux vrais.</summary>
    public static string CopieDesDonnees()
    {
        string dossier = Path.Combine(Path.GetTempPath(), "simu-tests-" + Guid.NewGuid().ToString("N"));
        lock (Copies)
        {
            // Le ménage se fait à la fin des tests : rien ne doit rester sur la machine de Raphaël.
            if (Copies.Count == 0)
                AppDomain.CurrentDomain.ProcessExit += (_, _) =>
                {
                    foreach (string d in Copies)
                        try { Directory.Delete(d, true); } catch (IOException) { } catch (UnauthorizedAccessException) { }
                };
            Copies.Add(dossier);
        }
        Copier(Chemin("donnees"), Path.Combine(dossier, "donnees"));
        return dossier;
    }

    /// <summary>
    /// La même copie, où le fichier par défaut nomme le moteur factice et son scénario d'essai, comme au
    /// socle. Depuis la tâche 1.4c2, le dépôt joue par défaut le moteur à agents : les tests des commandes
    /// qui se servent du moteur factice (un match d'une minute, rapide à jouer) le nomment ainsi.
    /// </summary>
    public static string CopieDesDonneesFactice()
    {
        string dossier = CopieDesDonnees();
        Remplacer(dossier, "donnees/par-defaut.json", "\"moteur\": \"agents\"", "\"moteur\": \"factice\"");
        Remplacer(dossier, "donnees/par-defaut.json", "\"scenario\": \"base\"", "\"scenario\": \"essai\"");
        return dossier;
    }

    private static void Copier(string source, string destination)
    {
        Directory.CreateDirectory(destination);
        foreach (string f in Directory.GetFiles(source)) File.Copy(f, Path.Combine(destination, Path.GetFileName(f)));
        foreach (string d in Directory.GetDirectories(source)) Copier(d, Path.Combine(destination, Path.GetFileName(d)));
    }

    /// <summary>
    /// Remplace, dans le fichier de réglages du moteur factice d'une copie, le nombre d'une valeur et la
    /// virgule qui le suit. Ne dépend pas de la valeur en place : les tests restent justes si l'Équilibreur
    /// change une valeur dans le vrai fichier.
    /// </summary>
    public static void EcrireReglage(string racine, string nom, string remplacement)
    {
        string chemin = Path.Combine(racine, "donnees", "factice", "reglages.json");
        string texte = File.ReadAllText(chemin);
        var motif = new System.Text.RegularExpressions.Regex(
            "(\"" + System.Text.RegularExpressions.Regex.Escape(nom) + "\":\\s*\\{\\s*\"valeur\":\\s*)[^,\\s]+,");
        if (!motif.IsMatch(texte)) throw new InvalidOperationException($"Réglage « {nom} » introuvable dans donnees/factice/reglages.json : le test est à revoir.");
        File.WriteAllText(chemin, motif.Replace(texte, m => m.Groups[1].Value + remplacement, 1));
    }

    /// <summary>
    /// Tâche 2.2f : dans une copie des données, remet B4 de S12 et de S13 à sa place d'avant la tâche (la ligne y était
    /// lue en mètres). Pour les tests de non-régression, qui rejouent l'ancienne lecture de la ligne et doivent retrouver
    /// les empreintes d'avant. Rend la même racine.
    /// </summary>
    public static string AvecLesSituationsDAvantLaLigne(string racine)
    {
        foreach (string s12 in new[] { "s12-qualite-10", "s12-qualite-90" })
            Remplacer(racine, $"donnees/situations/{s12}.json", "\"position\": [66.76, -6.93]", "\"position\": [65.72, -8.23]");
        foreach (string s13 in new[] { "s13-risque-1", "s13-risque-5" })
            Remplacer(racine, $"donnees/situations/{s13}.json", "\"position\": [45.5, 1.01]", "\"position\": [45.5, 1.8]");
        return racine;
    }

    /// <summary>
    /// Une copie des données avec B4 de S12 à sa place d'avant la correction du 2026-12-15 (lecture du passeur), faite
    /// une fois, jamais écrite après : les tests de non-régression des tâches d'avant y rejouent leurs situations.
    /// </summary>
    public static readonly Lazy<string> SituationsDAvantLePasseur = new(() => AvecLaS12DAvantLePasseur(CopieDesDonnees()));

    /// <summary>
    /// B4 de S12 remis à sa place d'avant la correction du 2026-12-15 (lecture du passeur), où l'avait mis la tâche 2.2f,
    /// pour le test (a) de non-régression de cette correction.
    /// </summary>
    public static string AvecLaS12DAvantLePasseur(string racine)
    {
        foreach (string s12 in new[] { "s12-qualite-10", "s12-qualite-90" })
            Remplacer(racine, $"donnees/situations/{s12}.json", "\"position\": [66.76, -6.93]", "\"position\": [66.78, -6.9]");
        return racine;
    }

    public static void Remplacer(string racine, string fichierRelatif, string ancien, string nouveau)
    {
        string chemin = Path.Combine(racine, fichierRelatif.Replace('/', Path.DirectorySeparatorChar));
        string texte = File.ReadAllText(chemin);
        if (!texte.Contains(ancien)) throw new InvalidOperationException($"Texte « {ancien} » absent de {fichierRelatif} : le test est à revoir.");
        File.WriteAllText(chemin, texte.Replace(ancien, nouveau));
    }
}

/// <summary>Des entrées de match fabriquées en mémoire, pour des matchs courts. Ces valeurs sont celles des tests, pas celles du jeu.</summary>
public static class MatchCourt
{
    public static SortedDictionary<string, double> Reglages() => new(StringComparer.Ordinal)
    {
        ["temps.pas_par_seconde"] = 10,
        ["temps.duree_du_match"] = 1,
        ["pastilles.vitesse"] = 4,
        ["ballon.vitesse"] = 30,
        ["ballon.rayon_de_contact"] = 3,
        ["ballon.hauteur_max"] = 2,
        ["ballon.periode_de_hauteur"] = 3,
        ["signal.nombre_par_minute"] = 30,
        ["signal.duree_max"] = 5,
    };

    public static Valeur Tactique(double agitation, Valeur? inutilise = null) => Valeur.Objet(new[]
    {
        new Champ("essai.agitation", Valeur.Reel(agitation)),
        new Champ("essai.inutilise", inutilise ?? Valeur.Nul),
    });

    public static EquipeDuMatch Equipe(string nom, int joueurs, Valeur tactique) =>
        new(nom, Enumerable.Range(1, joueurs).Select(n => new JoueurDuMatch(n, Valeur.ObjetVide)).ToArray(), tactique);

    public static EntreeDuMatch Entree(
        long graine = 42,
        SortedDictionary<string, double>? reglages = null,
        Valeur? tactiqueA = null,
        Valeur? tactiqueB = null,
        bool ecrireLesPositions = true,
        long longueurCm = 10500,
        long largeurCm = 6800,
        int joueursA = 11,
        int joueursB = 11)
    {
        return new EntreeDuMatch(
            graine,
            new EquipesDuMatch(
                Equipe("Équipe A", joueursA, tactiqueA ?? Tactique(1.0)),
                Equipe("Équipe B", joueursB, tactiqueB ?? Tactique(1.0))),
            new ConditionsDuMatch(new Terrain(longueurCm, largeurCm), Valeur.ObjetVide),
            new ReglagesDuMoteur(reglages ?? Reglages()),
            Array.Empty<Valeur>(),
            new OptionsDuMatch(ecrireLesPositions));
    }

    public static List<LigneEcrite> Jouer(EntreeDuMatch entree) =>
        JournalDuMatch.Jouer(new MoteurFactice(), entree).ToList();

    public static string Empreinte(EntreeDuMatch entree) =>
        JournalDuMatch.Derouler(JournalDuMatch.Jouer(new MoteurFactice(), entree)).Empreinte;
}
