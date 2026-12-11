using System.ComponentModel;
using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace Jeu.Commande.Commandes;

/// <summary>
/// La commande « verifier » : lance tous les tests automatiques, puis affiche un résumé écrit par
/// nous, en français. Le résumé se tire du fichier de résultats, jamais de ce qu'affiche l'outil de
/// test, dont la langue change d'une machine à l'autre.
/// </summary>
public sealed class CommandeVerifier : ICommande
{
    private const string DossierDesResultats = "sorties/verifier";
    private const string FichierDesResultats = "resultats.trx";
    private const string FichierDuDetail = "detail-technique.txt";

    public string Nom => "verifier";
    public string Exemple => "./simu verifier";
    public string Resume => "Lance tous les tests automatiques et dit s'ils passent.";

    public int Executer(Contexte contexte, string[] arguments)
    {
        Arguments.Lire(Nom, arguments, Array.Empty<string>(), Array.Empty<string>());
        TextWriter sortie = contexte.Sortie;

        string dossier = Path.Combine(contexte.Racine, DossierDesResultats.Replace('/', Path.DirectorySeparatorChar));
        Directory.CreateDirectory(dossier);
        string resultats = Path.Combine(dossier, FichierDesResultats);
        string detail = Path.Combine(dossier, FichierDuDetail);
        // Un vieux fichier de résultats ne doit jamais passer pour celui de ce lancement.
        if (File.Exists(resultats)) File.Delete(resultats);

        sortie.WriteLine("Vérification : lancement de tous les tests automatiques…");
        sortie.WriteLine("(La première fois, la bibliothèque de tests se télécharge : il faut internet, et une à deux minutes.)");
        sortie.Flush();

        // Les tests copient jeu/donnees/ dans des dossiers temporaires « simu-tests-… ». Leur ménage de fin
        // ne se fait pas toujours (constaté le 2026-12-11 : des milliers de copies restées) : la commande
        // les retire elle-même, avant et après, y compris celles laissées par d'anciens lancements.
        RetirerLesCopiesDesTests();
        try { LancerLesTests(contexte.Racine, dossier, detail); }
        finally { RetirerLesCopiesDesTests(); }

        if (!File.Exists(resultats))
            throw new ErreurDeCommande(PourquoiAucunResultat(detail));

        return Resumer(XDocument.Load(resultats), sortie);
    }

    /// <summary>Supprime les dossiers « simu-tests-… » du dossier temporaire de la machine.</summary>
    internal static int RetirerLesCopiesDesTests()
    {
        int retirees = 0;
        string[] dossiers;
        try { dossiers = Directory.GetDirectories(Path.GetTempPath(), "simu-tests-*"); }
        catch (IOException) { return 0; }
        catch (UnauthorizedAccessException) { return 0; }
        foreach (string d in dossiers)
        {
            try { Directory.Delete(d, true); retirees++; }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
        return retirees;
    }

    private static void LancerLesTests(string racine, string dossier, string detail)
    {
        var demarrage = new ProcessStartInfo("dotnet")
        {
            WorkingDirectory = racine,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
        };
        foreach (string a in new[]
                 {
                     "test", Path.Combine("tests", "Tests.csproj"), "-c", "Release", "--nologo",
                     "--logger", "trx;LogFileName=" + FichierDesResultats, "--results-directory", dossier,
                 })
            demarrage.ArgumentList.Add(a);
        demarrage.Environment["DOTNET_CLI_TELEMETRY_OPTOUT"] = "1";
        demarrage.Environment["DOTNET_NOLOGO"] = "1";

        var lignes = new StringBuilder();
        try
        {
            using var processus = new Process { StartInfo = demarrage };
            processus.OutputDataReceived += (_, e) => { if (e.Data != null) lock (lignes) lignes.AppendLine(e.Data); };
            processus.ErrorDataReceived += (_, e) => { if (e.Data != null) lock (lignes) lignes.AppendLine(e.Data); };
            processus.Start();
            processus.BeginOutputReadLine();
            processus.BeginErrorReadLine();
            processus.WaitForExit();
        }
        catch (Win32Exception)
        {
            throw new ErreurDeCommande(
                "Le programme « dotnet » est introuvable : les tests ne peuvent pas être lancés.\n" +
                "Suis le guide operations/guides/01-installer-le-necessaire.md, puis relance ./simu verifier");
        }
        File.WriteAllText(detail, lignes.ToString(), new UTF8Encoding(false));
    }

    /// <summary>Aucun fichier de résultats : soit la bibliothèque de tests n'a pas pu être téléchargée, soit les tests ne compilent pas.</summary>
    private static string PourquoiAucunResultat(string detail)
    {
        string texte = File.Exists(detail) ? File.ReadAllText(detail) : "";
        string ou = DossierDesResultats + "/" + FichierDuDetail;
        // Les codes d'erreur (NU…, CS…) sont les mêmes dans toutes les langues : on se fie à eux, pas aux phrases.
        if (Regex.IsMatch(texte, @"\bNU1\d{3}\b"))
            return "La bibliothèque de tests n'a pas pu être téléchargée.\n" +
                   "Vérifie que l'ordinateur est connecté à internet, puis relance ./simu verifier\n" +
                   "(Seule cette commande a besoin d'internet, et seulement la première fois.)\n" +
                   $"Si cela recommence : copie ce message et donne-le au CEO, avec le fichier {ou}";
        var message = new StringBuilder();
        message.AppendLine("Les tests n'ont pas pu être lancés : aucun résultat n'a été produit.");
        message.AppendLine("Copie ce message et donne-le au CEO.");
        string[] erreurs = texte.Split('\n')
            .Where(l => Regex.IsMatch(l, @"\b(error|erreur)\b|\b(CS|MSB|NETSDK)\d{4}\b"))
            .Select(l => l.Trim()).Distinct().Take(10).ToArray();
        foreach (string e in erreurs) message.AppendLine("  " + e);
        message.Append($"Le détail technique complet est dans : {ou}");
        return message.ToString();
    }

    /// <summary>Lit le fichier de résultats et affiche le résumé. Rend 0 seulement si tout passe.</summary>
    public static int Resumer(XDocument resultats, TextWriter sortie)
    {
        var tests = resultats.Descendants()
            .Where(e => e.Name.LocalName == "UnitTestResult")
            .Select(e => new
            {
                Nom = (string?)e.Attribute("testName") ?? "(test sans nom)",
                Issue = (string?)e.Attribute("outcome") ?? "",
                Message = e.Descendants().FirstOrDefault(m => m.Name.LocalName == "Message")?.Value ?? "",
            })
            .OrderBy(t => t.Nom, StringComparer.Ordinal)
            .ToArray();

        int reussis = tests.Count(t => t.Issue == "Passed");
        var nonLances = tests.Where(t => t.Issue == "NotExecuted").ToArray();
        var echecs = tests.Where(t => t.Issue != "Passed" && t.Issue != "NotExecuted").ToArray();

        sortie.WriteLine();
        sortie.WriteLine($"Tests réussis  : {reussis}");
        sortie.WriteLine($"Tests en échec : {echecs.Length}");
        if (nonLances.Length > 0) sortie.WriteLine($"Tests non lancés : {nonLances.Length}");
        foreach (var t in echecs)
        {
            sortie.WriteLine($"  ÉCHEC : {t.Nom}");
            foreach (string ligne in t.Message.Split('\n').Select(l => l.TrimEnd()).Where(l => l.Length > 0).Take(12))
                sortie.WriteLine($"      {ligne}");
        }
        foreach (var t in nonLances) sortie.WriteLine($"  NON LANCÉ : {t.Nom}");

        sortie.WriteLine();
        if (tests.Length == 0)
        {
            sortie.WriteLine("RÉSULTAT : ÉCHEC. Aucun test n'a été trouvé. Copie ce message et donne-le au CEO.");
            return Application.CodeErreur;
        }
        if (echecs.Length > 0 || nonLances.Length > 0)
        {
            sortie.WriteLine($"RÉSULTAT : ÉCHEC. {echecs.Length + nonLances.Length} test(s) sur {tests.Length} ne passent pas. Copie ce message et donne-le au CEO.");
            return Application.CodeErreur;
        }
        sortie.WriteLine($"RÉSULTAT : TOUS LES TESTS PASSENT ({reussis} sur {tests.Length}).");
        return Application.CodeReussite;
    }
}
