using System.Globalization;

namespace Jeu.Commande;

/// <summary>
/// Le dossier sorties/ : tout ce que produisent les commandes, et rien d'autre. Il peut être vidé à tout
/// moment, car tout s'y refabrique. Ce fichier sait le mesurer, le vider et dire quand il devient lourd.
/// </summary>
public static class Sorties
{
    public const string Nom = "sorties";

    /// <summary>
    /// Au-delà de ce poids, les commandes qui écrivent des journaux avertissent. Ce n'est pas un réglage
    /// du jeu : c'est le confort du disque de la personne qui lance les commandes (plan, « Le ménage de sorties/ »).
    /// </summary>
    public const long SeuilDAvertissement = 2L * 1024 * 1024 * 1024;

    /// <summary>Le suffixe des journaux gardés par « rejouer » quand un rejeu n'a pas donné le même match.</summary>
    public const string SuffixeDuJournalAncien = ".journal.ancien.jsonl";

    public static string Dossier(string racine) => Path.Combine(racine, Nom);

    /// <summary>Le poids en octets de tout ce que contient le dossier. Un lien n'est jamais suivi : on ne mesure que ce qui est dedans.</summary>
    public static long Poids(string dossier)
    {
        if (!Directory.Exists(dossier)) return 0;
        long total = 0;
        foreach (FileSystemInfo e in new DirectoryInfo(dossier).EnumerateFileSystemInfos())
        {
            if (e.LinkTarget != null) continue;
            if (e is DirectoryInfo d) total += Poids(d.FullName);
            else if (e is FileInfo f) total += f.Length;
        }
        return total;
    }

    /// <summary>« 1.2 Go », « 340.5 Mo », « 12 Ko », « 800 o » : un point pour la virgule, comme partout dans simu.</summary>
    public static string Taille(long octets)
    {
        const double Ko = 1024, Mo = Ko * 1024, Go = Mo * 1024;
        string F(double v) => v.ToString("0.0", CultureInfo.InvariantCulture);
        if (octets >= Go) return F(octets / Go) + " Go";
        if (octets >= Mo) return F(octets / Mo) + " Mo";
        if (octets >= Ko) return F(octets / Ko) + " Ko";
        return octets.ToString(CultureInfo.InvariantCulture) + " o";
    }

    /// <summary>Rend la phrase d'avertissement si le dossier dépasse le seuil, sinon null.</summary>
    public static string? Avertissement(string dossier, long seuil)
    {
        long poids = Poids(dossier);
        return poids > seuil
            ? $"{Nom}/ pèse {Taille(poids)}. ./simu nettoyer le vide sans rien perdre."
            : null;
    }

    /// <summary>Dernière ligne de match, rejouer et situation. N'empêche rien.</summary>
    public static void AvertirSiTropLourd(Contexte contexte)
    {
        string? phrase = Avertissement(Dossier(contexte.Racine), SeuilDAvertissement);
        if (phrase != null) contexte.Sortie.WriteLine(phrase);
    }

    /// <summary>Ce que le vidage a fait.</summary>
    public sealed record Bilan(bool Existait, long Octets, int Fichiers, int JournauxAnciens);

    /// <summary>
    /// Vide le contenu du dossier et rien d'autre. Garde-fou : le dossier lui-même doit s'appeler « sorties »,
    /// sinon on refuse avant de toucher à quoi que ce soit. Le dossier reste en place, vide. Un lien est
    /// retiré sans que sa cible soit touchée.
    /// </summary>
    public static Bilan Vider(string dossier)
    {
        string complet = Path.GetFullPath(dossier).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        if (Path.GetFileName(complet) != Nom)
            throw new ErreurDeCommande(
                $"Refus de vider « {complet} » : ce dossier ne s'appelle pas « {Nom} ».\n" +
                "Cette commande ne vide jamais autre chose que le dossier sorties/ de jeu/. Rien n'a été effacé.");
        if (!Directory.Exists(complet)) return new Bilan(false, 0, 0, 0);

        long octets = Poids(complet);
        int fichiers = 0, anciens = 0;
        foreach (FileSystemInfo e in new DirectoryInfo(complet).EnumerateFileSystemInfos().ToList())
        {
            if (e.LinkTarget != null) { e.Delete(); continue; }
            if (e is DirectoryInfo d)
            {
                (int f, int a) = Compter(d);
                fichiers += f; anciens += a;
                d.Delete(true);
            }
            else
            {
                fichiers++;
                if (e.Name.EndsWith(SuffixeDuJournalAncien, StringComparison.Ordinal)) anciens++;
                e.Delete();
            }
        }
        return new Bilan(true, octets, fichiers, anciens);
    }

    private static (int Fichiers, int Anciens) Compter(DirectoryInfo dossier)
    {
        int f = 0, a = 0;
        foreach (FileSystemInfo e in dossier.EnumerateFileSystemInfos())
        {
            if (e.LinkTarget != null) continue;
            if (e is DirectoryInfo d) { (int sf, int sa) = Compter(d); f += sf; a += sa; }
            else { f++; if (e.Name.EndsWith(SuffixeDuJournalAncien, StringComparison.Ordinal)) a++; }
        }
        return (f, a);
    }
}
