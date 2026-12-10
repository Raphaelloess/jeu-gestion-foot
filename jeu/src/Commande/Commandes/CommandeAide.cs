using Jeu.Match.Factice;

namespace Jeu.Commande.Commandes;

/// <summary>La commande « aide » : la liste des commandes, en français.</summary>
public sealed class CommandeAide : ICommande
{
    public string Nom => "aide";
    public string Exemple => "./simu aide";
    public string Resume => "Affiche cette liste.";

    public int Executer(Contexte contexte, string[] arguments)
    {
        Arguments.Lire(Nom, arguments, Array.Empty<string>(), Array.Empty<string>());
        Afficher(contexte.Sortie);
        return Application.CodeReussite;
    }

    public static void Afficher(TextWriter sortie)
    {
        sortie.WriteLine("simu : le banc d'essai du moteur de match.");
        sortie.WriteLine($"Pour l'instant, c'est le {MoteurFactice.NomAffiche} qui joue : ce n'est pas encore du football.");
        sortie.WriteLine();
        sortie.WriteLine("Commandes (à taper depuis le dossier jeu/) :");
        foreach (ICommande c in Application.Commandes)
            sortie.WriteLine($"  {c.Exemple.PadRight(38)}{c.Resume}");
        sortie.WriteLine();
        sortie.WriteLine("Options des commandes match, rejouer et lot :");
        sortie.WriteLine($"  {"--moteur <nom>".PadRight(38)}Le moteur à utiliser, à la place de celui de donnees/par-defaut.json.");
        sortie.WriteLine($"  {"".PadRight(38)}{Moteurs.Liste}");
        sortie.WriteLine($"  {"--scenario <nom>".PadRight(38)}Le scénario à utiliser (qui joue contre qui), à la place de celui par défaut.");
        sortie.WriteLine("Options de la commande lot :");
        sortie.WriteLine($"  {"--matchs <nombre>".PadRight(38)}Le nombre de matchs à jouer. Sans autre option, ce sont les graines 1 à <nombre>.");
        sortie.WriteLine($"  {"--premiere-graine <numéro>".PadRight(38)}La première graine du lot, à la place de 1. Exemple : 2001 pour les graines 2001 à 3000.");
        sortie.WriteLine("Option de la commande situation (nom de la situation en premier mot) :");
        sortie.WriteLine($"  {"--graine <numéro>".PadRight(38)}La graine du match. Accepte aussi --sans-ouvrir, comme rejouer.");
        sortie.WriteLine("Option de la commande rejouer :");
        sortie.WriteLine($"  {CommandeRejouer.DrapeauSansOuvrir.PadRight(38)}Fabrique la page sans ouvrir le navigateur, et donne son chemin.");
        sortie.WriteLine("Option de la commande match :");
        sortie.WriteLine($"  {"--sans-positions".PadRight(38)}N'écrit pas les positions dans le fichier du journal. Le match et son empreinte ne changent pas.");
        sortie.WriteLine();
        sortie.WriteLine("Si une commande affiche autre chose que prévu : copie le message et donne-le au CEO.");
    }
}
