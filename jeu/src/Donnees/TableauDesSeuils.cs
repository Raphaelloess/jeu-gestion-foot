using System.Globalization;
using Jeu.Noyau;

namespace Jeu.Donnees;

/// <summary>Une ligne du tableau des seuils, telle qu'elle est écrite dans le fichier.</summary>
public sealed record LigneDeSeuil(
    int NumeroDeLigne,
    string Test,
    string Grandeur,
    string Scenario,
    double Minimum,
    double Maximum,
    string TexteDuMinimum,
    string TexteDuMaximum,
    string Unite,
    string Etape,
    string Source,
    string? ScenarioSecond = null,
    string? Sens = null,
    int Paquets = 0,
    int PaquetsExiges = 0)
{
    /// <summary>Vrai pour un test qui compare deux scénarios (colonnes sens et paquets remplies) ; faux pour un test à fourchette.</summary>
    public bool EstUnTestDeSens => Sens != null;

    /// <summary>Vrai si l'écart attendu (second moins premier) est positif ; faux s'il est négatif. Sans objet pour un test à fourchette.</summary>
    public bool SensAuDessus => string.Equals(Sens, TableauDesSeuils.SensAuDessus, StringComparison.Ordinal);

    /// <summary>Le numéro de l'étape du moteur à partir de laquelle le test compte ; rien si la colonne n'est pas un nombre (« socle »), et le test compte alors toujours.</summary>
    public int? NumeroDEtape => int.TryParse(Etape, NumberStyles.None, CultureInfo.InvariantCulture, out int n) ? n : null;
}

/// <summary>
/// Le tableau des seuils : un fichier Markdown que l'outil lit lui-même et que Raphaël peut lire.
/// Seules les lignes qui commencent par une barre verticale font partie du tableau ; le reste du
/// fichier est du texte libre. La lecture est stricte : une ligne mal formée arrête tout, avec son numéro.
/// </summary>
public sealed class TableauDesSeuils
{
    /// <summary>Les huit colonnes du plan technique, dans cet ordre.</summary>
    public static readonly IReadOnlyList<string> Colonnes =
        new[] { "test", "grandeur", "scenario", "minimum", "maximum", "unite", "etape", "source" };

    /// <summary>
    /// Les dix colonnes du lot à deux scénarios : les huit, puis sens et paquets. Un fichier à huit colonnes
    /// (celui du moteur factice) reste lu tel quel : il n'a que des tests à fourchette.
    /// </summary>
    public static readonly IReadOnlyList<string> ColonnesEtendues = Colonnes.Concat(new[] { "sens", "paquets" }).ToArray();

    public const string SensAuDessus = "au-dessus de 0";
    public const string SensAuDessous = "au-dessous de 0";
    public const string SeparateurDeScenarios = " puis ";
    public const string CaseSansObjet = "—";

    private TableauDesSeuils(string fichier, string empreinte, IReadOnlyList<LigneDeSeuil> lignes)
    {
        Fichier = fichier;
        Empreinte = empreinte;
        Lignes = lignes;
    }

    /// <summary>Le fichier lu, tel qu'il s'affiche.</summary>
    public string Fichier { get; }

    /// <summary>L'empreinte du fichier entier. Elle ne dépend pas des fins de ligne (Mac, Linux ou Windows).</summary>
    public string Empreinte { get; }

    public IReadOnlyList<LigneDeSeuil> Lignes { get; }

    /// <summary>Les noms des tests du fichier, dans l'ordre où ils sont écrits.</summary>
    public IReadOnlyList<string> NomsDesTests() => Lignes.Select(l => l.Test).ToArray();

    /// <summary>
    /// Le même tableau réduit à un seul test (pour l'option --seulement). L'empreinte reste celle du fichier entier :
    /// c'est bien ce fichier-là qui a été lu. Rien si le test n'existe pas.
    /// </summary>
    public TableauDesSeuils? SeulementCeTest(string test)
    {
        LigneDeSeuil[] gardees = Lignes.Where(l => string.Equals(l.Test, test, StringComparison.Ordinal)).ToArray();
        return gardees.Length == 0 ? null : new TableauDesSeuils(Fichier, Empreinte, gardees);
    }

    public static TableauDesSeuils LireFichier(string dossierDeDepart, string cheminRelatif)
    {
        string chemin = Path.Combine(dossierDeDepart, cheminRelatif.Replace('/', Path.DirectorySeparatorChar));
        if (!File.Exists(chemin))
            throw new ErreurDeDonnees(
                $"Fichier introuvable : {cheminRelatif}\n" +
                "Ce fichier contient le tableau des seuils : les fourchettes auxquelles le lot compare ses mesures. " +
                "Il fait partie du dépôt : remets-le en place (ou récupère de nouveau le dépôt), puis relance.");
        return Lire(File.ReadAllText(chemin), cheminRelatif);
    }

    public static TableauDesSeuils Lire(string texte, string fichier)
    {
        // Une seule forme de fin de ligne avant tout calcul : l'empreinte est la même sur toute machine.
        string normalise = texte.Replace("\r\n", "\n").Replace('\r', '\n');
        if (normalise.Length > 0 && normalise[0] == '﻿') normalise = normalise.Substring(1);
        string empreinte = Noyau.Empreinte.DeTexte(normalise);

        var lignes = new List<LigneDeSeuil>();
        bool enTeteVu = false, separateurVu = false, etendu = false;
        string[] brutes = normalise.Split('\n');
        for (int i = 0; i < brutes.Length; i++)
        {
            int numero = i + 1;
            string ligne = brutes[i].Trim();
            if (!ligne.StartsWith('|')) continue;
            if (!ligne.EndsWith('|') || ligne.Length < 2)
                throw MalFormee(fichier, numero, "une ligne du tableau doit commencer et finir par une barre verticale « | »");
            string[] cases = ligne.Substring(1, ligne.Length - 2).Split('|').Select(c => c.Trim()).ToArray();
            if (!enTeteVu)
            {
                // La première ligne dit de quelle forme est le fichier : huit colonnes, ou dix.
                if (cases.SequenceEqual(ColonnesEtendues, StringComparer.Ordinal)) etendu = true;
                else if (!cases.SequenceEqual(Colonnes, StringComparer.Ordinal))
                {
                    if (cases.Length != Colonnes.Count && cases.Length != ColonnesEtendues.Count)
                        throw MalFormee(fichier, numero, $"la ligne a {cases.Length} colonnes, il en faut {Colonnes.Count} ({string.Join(", ", Colonnes)}), ou {ColonnesEtendues.Count} avec sens et paquets");
                    throw MalFormee(fichier, numero, "la première ligne du tableau doit nommer les huit colonnes, dans cet ordre : " + string.Join(" | ", Colonnes) + " (ou les dix, avec sens et paquets à la fin)");
                }
                enTeteVu = true;
                continue;
            }
            int attendues = etendu ? ColonnesEtendues.Count : Colonnes.Count;
            if (cases.Length != attendues)
                throw MalFormee(fichier, numero, $"la ligne a {cases.Length} colonnes, il en faut {attendues} ({string.Join(", ", etendu ? ColonnesEtendues : Colonnes)})");
            if (!separateurVu)
            {
                if (!cases.All(c => c.Length > 0 && c.All(k => k == '-' || k == ':')))
                    throw MalFormee(fichier, numero, "la deuxième ligne du tableau doit être la ligne de tirets (|---|---|…)");
                separateurVu = true;
                continue;
            }

            for (int c = 0; c < cases.Length; c++)
                if (cases[c].Length == 0)
                    throw MalFormee(fichier, numero, $"la colonne « {(etendu ? ColonnesEtendues : Colonnes)[c]} » est vide");
            if (lignes.Any(l => string.Equals(l.Test, cases[0], StringComparison.Ordinal)))
                throw MalFormee(fichier, numero, $"le test « {cases[0]} » est écrit deux fois");
            if (etendu && cases[2].Contains(SeparateurDeScenarios))
            {
                lignes.Add(LireUnTestDeSens(fichier, numero, cases));
                continue;
            }
            if (etendu && (cases[8] != CaseSansObjet || cases[9] != CaseSansObjet))
                throw MalFormee(fichier, numero, $"un test à fourchette (un seul scénario) doit porter « {CaseSansObjet} » dans les colonnes sens et paquets");
            double minimum = LireNombre(fichier, numero, "minimum", cases[3]);
            double maximum = LireNombre(fichier, numero, "maximum", cases[4]);
            if (minimum > maximum)
                throw MalFormee(fichier, numero, $"le minimum ({cases[3]}) est plus grand que le maximum ({cases[4]})");
            lignes.Add(new LigneDeSeuil(numero, cases[0], cases[1], cases[2], minimum, maximum, cases[3], cases[4], cases[5], cases[6], cases[7]));
        }

        if (!enTeteVu || !separateurVu)
            throw new ErreurDeDonnees(
                $"Fichier mal formé : {fichier}\n" +
                "Défaut : aucun tableau des seuils dans ce fichier. Il doit contenir un tableau dont la première ligne est : | " + string.Join(" | ", Colonnes) + " |\n" +
                "Corrige le fichier, ou reprends le fichier d'origine du dépôt, puis relance.");
        return new TableauDesSeuils(fichier, empreinte, lignes);
    }

    /// <summary>
    /// Un test de sens : « premier puis second » dans la colonne scenario, « — » pour le minimum et le maximum,
    /// un sens, et « N sur M » pour les paquets. Le nombre de paquets et le nombre exigé viennent du fichier (règle M3).
    /// </summary>
    private static LigneDeSeuil LireUnTestDeSens(string fichier, int numero, string[] cases)
    {
        string[] deux = cases[2].Split(SeparateurDeScenarios);
        if (deux.Length != 2 || deux[0].Trim().Length == 0 || deux[1].Trim().Length == 0 || deux[0].Contains(' ') || deux[1].Contains(' '))
            throw MalFormee(fichier, numero, $"la colonne scenario d'un test de sens doit être « premier{SeparateurDeScenarios}second », avec deux noms sans espace (lu : « {cases[2]} »)");
        if (string.Equals(deux[0], deux[1], StringComparison.Ordinal))
            throw MalFormee(fichier, numero, "un test de sens compare deux scénarios différents");
        if (cases[3] != CaseSansObjet || cases[4] != CaseSansObjet)
            throw MalFormee(fichier, numero, $"un test de sens doit porter « {CaseSansObjet} » dans les colonnes minimum et maximum");
        if (cases[8] != SensAuDessus && cases[8] != SensAuDessous)
            throw MalFormee(fichier, numero, $"la colonne sens « {cases[8]} » n'est pas reconnue. Écris « {SensAuDessus} » ou « {SensAuDessous} »");
        string[] np = cases[9].Split(" sur ");
        if (np.Length != 2 || !int.TryParse(np[0], NumberStyles.None, CultureInfo.InvariantCulture, out int exiges)
            || !int.TryParse(np[1], NumberStyles.None, CultureInfo.InvariantCulture, out int paquets))
            throw MalFormee(fichier, numero, $"la colonne paquets « {cases[9]} » n'est pas de la forme « 10 sur 10 »");
        if (paquets < 1 || exiges < 1 || exiges > paquets)
            throw MalFormee(fichier, numero, $"la colonne paquets « {cases[9]} » doit avoir au moins un paquet, et un nombre exigé qui ne dépasse pas le nombre de paquets");
        return new LigneDeSeuil(numero, cases[0], cases[1], deux[0], 0, 0, cases[3], cases[4], cases[5], cases[6], cases[7], deux[1], cases[8], paquets, exiges);
    }

    /// <summary>Les noms des scénarios que le tableau nomme, dans l'ordre où ils apparaissent, sans doublon.</summary>
    public IReadOnlyList<string> NomsDesScenarios()
    {
        var noms = new List<string>();
        foreach (LigneDeSeuil l in Lignes)
        {
            if (!noms.Contains(l.Scenario)) noms.Add(l.Scenario);
            if (l.ScenarioSecond != null && !noms.Contains(l.ScenarioSecond)) noms.Add(l.ScenarioSecond);
        }
        return noms;
    }

    private static double LireNombre(string fichier, int numero, string colonne, string texte)
    {
        if (texte.Contains(','))
            throw MalFormee(fichier, numero,
                $"le {colonne} « {texte} » contient une virgule. Les nombres s'écrivent avec un point : écris 2.5 et pas 2,5");
        bool correct = texte.Length > 0;
        int debut = texte.StartsWith('-') ? 1 : 0;
        int points = 0;
        for (int i = debut; i < texte.Length; i++)
        {
            if (texte[i] == '.') points++;
            else if (texte[i] < '0' || texte[i] > '9') correct = false;
        }
        if (texte.Length == debut || points > 1 || texte.EndsWith('.') || (texte.Length > debut && texte[debut] == '.')) correct = false;
        if (!correct || !double.TryParse(texte, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out double v))
            throw MalFormee(fichier, numero, $"le {colonne} « {texte} » n'est pas un nombre. Exemples de nombres acceptés : 12, -3, 2.5");
        return v;
    }

    private static ErreurDeDonnees MalFormee(string fichier, int numero, string defaut) =>
        new($"Fichier mal formé : {fichier}, ligne {numero}\n" +
            $"Défaut : {defaut}.\n" +
            "Corrige cette ligne, ou reprends le fichier d'origine du dépôt, puis relance.");
}
