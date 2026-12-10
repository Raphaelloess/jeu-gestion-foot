using System.Text;

namespace Jeu.Commande;

/// <summary>Le point d'entrée du programme « simu ». Il relie les modules et rien de plus : aucune règle du jeu ici.</summary>
public static class Programme
{
    public static int Main(string[] args)
    {
        // Les accents doivent sortir correctement quel que soit le réglage du terminal.
        Console.OutputEncoding = new UTF8Encoding(false);
        string? racine = TrouverLaRacine(AppContext.BaseDirectory);
        if (racine == null)
        {
            Console.Error.WriteLine("ERREUR : le dossier jeu/ est introuvable autour du programme.");
            Console.Error.WriteLine("Lance le programme par le lanceur : place-toi dans le dossier jeu/ et tape ./simu aide");
            return Application.CodeErreur;
        }
        return Application.Lancer(args, Console.Out, Console.Error, racine);
    }

    /// <summary>Remonte les dossiers jusqu'à celui qui contient le lanceur « simu » et le dossier « src ».</summary>
    public static string? TrouverLaRacine(string depart)
    {
        DirectoryInfo? dossier = new DirectoryInfo(depart);
        while (dossier != null)
        {
            if (File.Exists(Path.Combine(dossier.FullName, "simu")) && Directory.Exists(Path.Combine(dossier.FullName, "src")))
                return dossier.FullName;
            dossier = dossier.Parent;
        }
        return null;
    }
}
