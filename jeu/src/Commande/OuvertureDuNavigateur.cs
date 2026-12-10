using System.Diagnostics;

namespace Jeu.Commande;

/// <summary>
/// Ouvre un fichier dans le navigateur de la machine : « open » sur macOS, « xdg-open » sur Linux
/// s'il existe. Ne lève jamais d'erreur : si rien ne peut s'ouvrir, elle rend « faux » et la
/// commande dit d'ouvrir la page à la main.
/// </summary>
public static class OuvertureDuNavigateur
{
    private const int AttenteEnMillisecondes = 5000;

    public static bool Ouvrir(string chemin)
    {
        try
        {
            ProcessStartInfo demarrage;
            if (OperatingSystem.IsWindows())
            {
                demarrage = new ProcessStartInfo(chemin) { UseShellExecute = true };
            }
            else
            {
                string? programme = ProgrammeDOuverture(OperatingSystem.IsMacOS(), OperatingSystem.IsLinux(), DansLeChemin);
                if (programme == null) return false;
                demarrage = new ProcessStartInfo(programme)
                {
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                };
                demarrage.ArgumentList.Add(chemin);
            }
            using Process? processus = Process.Start(demarrage);
            if (processus == null) return OperatingSystem.IsWindows();
            // Le lanceur du système rend la main tout de suite. S'il dit avoir échoué, on le croit.
            if (processus.WaitForExit(AttenteEnMillisecondes)) return processus.ExitCode == 0;
            return true;
        }
        catch (Exception e) when (e is System.ComponentModel.Win32Exception or InvalidOperationException or IOException or PlatformNotSupportedException)
        {
            return false;
        }
    }

    /// <summary>Le programme qui ouvre un fichier sur ce système, ou rien s'il n'y en a pas.</summary>
    public static string? ProgrammeDOuverture(bool macOs, bool linux, Func<string, bool> existe)
    {
        if (macOs) return existe("open") ? "open" : null;
        if (linux) return existe("xdg-open") ? "xdg-open" : null;
        return null;
    }

    private static bool DansLeChemin(string programme)
    {
        string chemins = Environment.GetEnvironmentVariable("PATH") ?? "";
        foreach (string dossier in chemins.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries))
        {
            try { if (File.Exists(Path.Combine(dossier, programme))) return true; }
            catch (ArgumentException) { }
        }
        return false;
    }
}
