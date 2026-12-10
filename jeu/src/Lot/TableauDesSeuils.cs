using System.Globalization;
using Jeu.Donnees;
using Jeu.Noyau;

namespace Jeu.Lot;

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
    string Source);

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
        bool enTeteVu = false, separateurVu = false;
        string[] brutes = normalise.Split('\n');
        for (int i = 0; i < brutes.Length; i++)
        {
            int numero = i + 1;
            string ligne = brutes[i].Trim();
            if (!ligne.StartsWith('|')) continue;
            if (!ligne.EndsWith('|') || ligne.Length < 2)
                throw MalFormee(fichier, numero, "une ligne du tableau doit commencer et finir par une barre verticale « | »");
            string[] cases = ligne.Substring(1, ligne.Length - 2).Split('|').Select(c => c.Trim()).ToArray();
            if (cases.Length != Colonnes.Count)
                throw MalFormee(fichier, numero, $"la ligne a {cases.Length} colonnes, il en faut {Colonnes.Count} ({string.Join(", ", Colonnes)})");

            if (!enTeteVu)
            {
                if (!cases.SequenceEqual(Colonnes, StringComparer.Ordinal))
                    throw MalFormee(fichier, numero, "la première ligne du tableau doit nommer les huit colonnes, dans cet ordre : " + string.Join(" | ", Colonnes));
                enTeteVu = true;
                continue;
            }
            if (!separateurVu)
            {
                if (!cases.All(c => c.Length > 0 && c.All(k => k == '-' || k == ':')))
                    throw MalFormee(fichier, numero, "la deuxième ligne du tableau doit être la ligne de tirets (|---|---|…)");
                separateurVu = true;
                continue;
            }

            for (int c = 0; c < cases.Length; c++)
                if (cases[c].Length == 0)
                    throw MalFormee(fichier, numero, $"la colonne « {Colonnes[c]} » est vide");
            if (lignes.Any(l => string.Equals(l.Test, cases[0], StringComparison.Ordinal)))
                throw MalFormee(fichier, numero, $"le test « {cases[0]} » est écrit deux fois");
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
