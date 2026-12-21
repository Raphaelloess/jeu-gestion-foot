using System.Text.RegularExpressions;
using System.Xml.Linq;
using Xunit;

namespace Jeu.Tests.Architecture;

public class TestsDArchitecture
{
    private const string Tous = "*";

    /// <summary>
    /// Le tableau « Modules » de technique/plan-technique.md (version 0.3), recopié : pour chaque
    /// module, ceux dont il a le droit de dépendre. Si le plan change, ce tableau change avec lui.
    /// </summary>
    private static readonly SortedDictionary<string, string[]> Modules = new(StringComparer.Ordinal)
    {
        ["Noyau"] = Array.Empty<string>(),
        ["Donnees"] = new[] { "Noyau" },
        ["Match.Contrat"] = new[] { "Noyau" },
        ["Match.Factice"] = new[] { "Noyau", "Match.Contrat" },
        ["Match.Agents.Etat"] = new[] { "Noyau", "Match.Contrat" },
        ["Match.Agents.Decision"] = new[] { "Noyau", "Match.Agents.Etat" },
        ["Match.Agents.Physique"] = new[] { "Noyau", "Match.Agents.Etat", "Match.Contrat" },
        ["Match.Agents"] = new[] { "Match.Agents.Etat", "Match.Agents.Decision", "Match.Agents.Physique", "Match.Contrat" },
        ["Match.Zones"] = new[] { "Noyau", "Match.Contrat" },
        ["Mesures"] = new[] { "Noyau", "Match.Contrat" },
        ["Lot"] = new[] { "Noyau", "Donnees", "Match.Contrat", "Mesures" },
        ["Visionneuse"] = new[] { "Match.Contrat" },
        // Ajouté le 2026-12-21 (progression des joueurs, consigne du CTO) : comme le module Monde du plan, Noyau et Données.
        // Le plan technique ne le nomme pas encore : signalé au CTO pour mise à jour du tableau « Modules ».
        ["Progression"] = new[] { "Noyau", "Donnees" },
        ["Commande"] = new[] { Tous },
    };

    private static IEnumerable<string> ProjetsDeSrc() =>
        Directory.GetDirectories(Depot.Chemin("src")).Select(d => Path.GetFileName(d)!).OrderBy(n => n, StringComparer.Ordinal);

    [Fact(DisplayName = "Architecture : chaque projet de src/ figure dans le tableau « Modules » du plan")]
    public void ChaqueProjetEstDansLeTableau()
    {
        foreach (string projet in ProjetsDeSrc())
        {
            Assert.True(Modules.ContainsKey(projet),
                $"Le dossier src/{projet} n'est pas un module du tableau « Modules » du plan technique. Un module ne s'ajoute que par une mise à jour du plan.");
            Assert.True(File.Exists(Depot.Chemin("src", projet, projet + ".csproj")),
                $"Le dossier src/{projet} doit contenir le fichier de projet {projet}.csproj.");
        }
    }

    [Fact(DisplayName = "Architecture : aucun module ne dépend d'un module que le plan ne lui permet pas")]
    public void DependancesPermises()
    {
        foreach (string projet in ProjetsDeSrc().Where(Modules.ContainsKey))
        {
            XDocument fichier = XDocument.Load(Depot.Chemin("src", projet, projet + ".csproj"));
            foreach (XElement reference in fichier.Descendants().Where(e => e.Name.LocalName == "ProjectReference"))
            {
                string cible = Path.GetFileNameWithoutExtension(((string?)reference.Attribute("Include") ?? "").Replace('\\', '/'));
                string[] permis = Modules[projet];
                Assert.True(permis.Contains(Tous) || permis.Contains(cible),
                    $"Le module {projet} dépend de {cible} : le plan technique ne le permet pas (permis : {(permis.Length == 0 ? "rien" : string.Join(", ", permis))}).");
            }
        }
    }

    [Fact(DisplayName = "Architecture : la Visionneuse ne dépend que de Match.Contrat, ne nomme aucun moteur et ne joue aucun match")]
    public void LaVisionneuseNeConnaitQueLeContrat()
    {
        XDocument projet = XDocument.Load(Depot.Chemin("src", "Visionneuse", "Visionneuse.csproj"));
        string[] references = projet.Descendants().Where(e => e.Name.LocalName == "ProjectReference")
            .Select(e => Path.GetFileNameWithoutExtension(((string?)e.Attribute("Include") ?? "").Replace('\\', '/'))).ToArray();
        Assert.Equal(new[] { "Match.Contrat" }, references);

        string[] fichiers = Directory.GetFiles(Depot.Chemin("src", "Visionneuse"), "*.cs", SearchOption.AllDirectories)
            .Where(f => !f.Contains(Path.DirectorySeparatorChar + "obj" + Path.DirectorySeparatorChar)
                        && !f.Contains(Path.DirectorySeparatorChar + "bin" + Path.DirectorySeparatorChar)).ToArray();
        Assert.NotEmpty(fichiers);
        foreach (string fichier in fichiers)
        {
            string texte = File.ReadAllText(fichier);
            // Elle lit un fichier de journal : elle ne reçoit ni moteur, ni entrée de match, ni match en mémoire.
            foreach (string interdit in new[] { "Jeu.Match.Factice", "Jeu.Match.Agents", "Jeu.Match.Zones", "Jeu.Donnees", "Jeu.Commande", "IMoteurDeMatch", "EntreeDuMatch", "JournalDuMatch", "Hasard" })
                Assert.False(texte.Contains(interdit, StringComparison.Ordinal), $"{Path.GetFileName(fichier)} contient « {interdit} » : la Visionneuse ne lit que le journal.");
        }
    }

    private static string[] References(string module) =>
        XDocument.Load(Depot.Chemin("src", module, module + ".csproj")).Descendants().Where(e => e.Name.LocalName == "ProjectReference")
            .Select(e => Path.GetFileNameWithoutExtension(((string?)e.Attribute("Include") ?? "").Replace('\\', '/')))
            .OrderBy(n => n, StringComparer.Ordinal).ToArray();

    private static string[] FichiersDeCode(string module)
    {
        string[] fichiers = Directory.GetFiles(Depot.Chemin("src", module), "*.cs", SearchOption.AllDirectories)
            .Where(f => !f.Contains(Path.DirectorySeparatorChar + "obj" + Path.DirectorySeparatorChar)
                        && !f.Contains(Path.DirectorySeparatorChar + "bin" + Path.DirectorySeparatorChar)).ToArray();
        Assert.NotEmpty(fichiers);
        return fichiers;
    }

    [Fact(DisplayName = "Architecture : les Mesures ne dépendent que du Noyau et de Match.Contrat, ne nomment aucun moteur, ne jouent aucun match et ne touchent aucun fichier")]
    public void LesMesuresNeVoientQueLeJournal()
    {
        Assert.Equal(new[] { "Match.Contrat", "Noyau" }, References("Mesures"));
        foreach (string fichier in FichiersDeCode("Mesures"))
        {
            string texte = File.ReadAllText(fichier);
            foreach (string interdit in new[] { "Factice", "Match.Agents", "Match.Zones", "IMoteurDeMatch", "EntreeDuMatch", "JournalDuMatch", "File.", "Directory.", "Console" })
                Assert.False(texte.Contains(interdit, StringComparison.Ordinal),
                    $"{Path.GetFileName(fichier)} contient « {interdit} » : les Mesures ne connaissent que le journal, aucun moteur, aucun fichier.");
        }
    }

    [Fact(DisplayName = "Architecture : le Lot dépend du Noyau, des Données, de Match.Contrat et des Mesures, ne nomme aucun moteur et n'écrit aucun journal")]
    public void LeLotNeNommeAucunMoteur()
    {
        Assert.Equal(new[] { "Donnees", "Match.Contrat", "Mesures", "Noyau" }, References("Lot"));
        foreach (string fichier in FichiersDeCode("Lot"))
        {
            string texte = File.ReadAllText(fichier);
            // Il joue par la porte unique du contrat, et ne garde ni n'écrit les lignes du journal.
            foreach (string interdit in new[] { "Factice", "Match.Agents", "Match.Zones", "EcrivainDeFichierDeJournal", "Enregistrer(", "FileStream", "StreamWriter", "File.Write", "Console" })
                Assert.False(texte.Contains(interdit, StringComparison.Ordinal),
                    $"{Path.GetFileName(fichier)} contient « {interdit} » : le Lot ne connaît aucun moteur par son nom et n'écrit aucun journal.");
        }
    }

    [Fact(DisplayName = "Architecture : le modèle de la page de la visionneuse ne fait appel à rien d'extérieur (ni adresse, ni bibliothèque)")]
    public void LeModeleDeLaPageEstAutonome()
    {
        string[] fichiers = Directory.GetFiles(Depot.Chemin("src", "Visionneuse", "modele"));
        Assert.Equal(new[] { "page.html", "style.css", "visionneuse.js" }, fichiers.Select(f => Path.GetFileName(f)!).OrderBy(n => n, StringComparer.Ordinal).ToArray());
        foreach (string fichier in fichiers)
        {
            string texte = File.ReadAllText(fichier);
            foreach (string interdit in new[] { "http", "www.", "src=", "href=", "@import", "url(", "<link", "<iframe", "fetch(", "XMLHttpRequest", "require(", "import " })
                Assert.False(texte.Contains(interdit, StringComparison.OrdinalIgnoreCase), $"{Path.GetFileName(fichier)} contient « {interdit} » : la page doit s'ouvrir seule, hors connexion.");
        }
    }

    [Fact(DisplayName = "Architecture : le lanceur refait la préparation quand le modèle de la page change")]
    public void LeLanceurSurveilleLeModele()
    {
        string texte = File.ReadAllText(Depot.Chemin("simu"));
        foreach (string motif in new[] { "-name '*.html'", "-name '*.css'", "-name '*.js'" })
            Assert.Contains(motif, texte);
    }

    [Fact(DisplayName = "Architecture : aucune bibliothèque extérieure dans src/ (seuls les tests en ont une)")]
    public void AucuneBibliothequeExterieure()
    {
        foreach (string fichier in Directory.GetFiles(Depot.Chemin("src"), "*.csproj", SearchOption.AllDirectories))
        {
            XDocument projet = XDocument.Load(fichier);
            Assert.False(projet.Descendants().Any(e => e.Name.LocalName is "PackageReference" or "Reference"),
                $"{Path.GetFileName(fichier)} fait appel à une bibliothèque extérieure : c'est interdit sans note de décision.");
        }
    }

    [Fact(DisplayName = "Architecture : les versions des paquets de test sont écrites exactement, sans étoile")]
    public void VersionsExactes()
    {
        XDocument projet = XDocument.Load(Depot.Chemin("tests", "Tests.csproj"));
        var paquets = projet.Descendants().Where(e => e.Name.LocalName == "PackageReference").ToArray();
        Assert.NotEmpty(paquets);
        foreach (XElement p in paquets)
            Assert.Matches(new Regex(@"^\d+\.\d+\.\d+$"), (string?)p.Attribute("Version") ?? "");
    }

    [Fact(DisplayName = "Architecture : la version figée demande .NET 10 avec un numéro de kit minimal, jamais exact")]
    public void VersionFigee()
    {
        string global = File.ReadAllText(Depot.Chemin("global.json"));
        Assert.Contains("\"version\": \"10.0.100\"", global);
        Assert.Contains("\"rollForward\": \"latestFeature\"", global);
        Assert.Contains("<TargetFramework>net10.0</TargetFramework>", File.ReadAllText(Depot.Chemin("Directory.Build.props")));
    }

    [Fact(DisplayName = "Architecture : le lanceur simu a des fins de ligne simples et renvoie au guide d'installation")]
    public void Lanceur()
    {
        byte[] octets = File.ReadAllBytes(Depot.Chemin("simu"));
        Assert.DoesNotContain((byte)'\r', octets);
        string texte = File.ReadAllText(Depot.Chemin("simu"));
        Assert.StartsWith("#!/bin/sh\n", texte);
        Assert.Contains("operations/guides/01-installer-le-necessaire.md", texte);
        Assert.Contains("DOTNET_CLI_TELEMETRY_OPTOUT=1", texte);
        if (!OperatingSystem.IsWindows())
            Assert.True((File.GetUnixFileMode(Depot.Chemin("simu")) & UnixFileMode.UserExecute) != 0,
                "Le lanceur simu doit être exécutable (chmod +x simu).");
    }
}
