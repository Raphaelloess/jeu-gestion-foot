using Jeu.Commande.Commandes;
using Jeu.Donnees;
using Jeu.Match.Contrat;

namespace Jeu.Commande;

/// <summary>Ce dont une commande a besoin : le dossier jeu/ et les deux sorties (texte normal, erreurs).</summary>
public sealed record Contexte(string Racine, TextWriter Sortie, TextWriter Erreurs);

/// <summary>Une commande de « simu ». Chaque commande vit dans son propre fichier, dans le dossier Commandes/.</summary>
public interface ICommande
{
    string Nom { get; }

    /// <summary>La ligne d'exemple montrée par l'aide.</summary>
    string Exemple { get; }

    string Resume { get; }

    /// <summary>Rend le code de sortie : 0 si tout va bien.</summary>
    int Executer(Contexte contexte, string[] arguments);
}

/// <summary>Une erreur prévue : le message est en français et dit quoi faire. Jamais de trace technique.</summary>
public sealed class ErreurDeCommande : Exception
{
    public ErreurDeCommande(string message) : base(message) { }
}

public static class Application
{
    public const int CodeReussite = 0;
    public const int CodeErreur = 1;
    public const int CodeErreurImprevue = 2;

    /// <summary>La liste des commandes, dans l'ordre de l'aide. Pour en brancher une : l'ajouter ici.</summary>
    public static IReadOnlyList<ICommande> Commandes { get; } = new ICommande[]
    {
        new CommandeMatch(),
        new CommandeRejouer(),
        new CommandeLot(),
        new CommandeSituation(),
        new CommandeBanc(),
        new CommandeBalayage(),
        new CommandeSynthese(),
        new CommandeCas(),
        new CommandeFicheDArret(),
        new CommandeNettoyer(),
        new CommandeVerifier(),
        new CommandeAide(),
    };

    public static int Lancer(string[] args, TextWriter sortie, TextWriter erreurs, string racine)
    {
        var contexte = new Contexte(racine, sortie, erreurs);
        return Proteger(args, erreurs, () =>
        {
            if (args.Length == 0)
            {
                CommandeAide.Afficher(sortie);
                return CodeReussite;
            }
            string nom = args[0];
            if (nom is "--aide" or "-h" or "--help") nom = "aide";
            ICommande? commande = Commandes.FirstOrDefault(c => c.Nom == nom);
            if (commande == null)
                throw new ErreurDeCommande(
                    $"Commande inconnue : « {args[0]} ».\n" +
                    "Commandes possibles : " + string.Join(", ", Commandes.Select(c => c.Nom)) + ".\n" +
                    "Pour le détail : ./simu aide");
            return commande.Executer(contexte, args.Skip(1).ToArray());
        });
    }

    /// <summary>
    /// Le filet de toutes les commandes : une erreur prévue s'affiche en français, sans trace, code 1 ;
    /// une erreur imprévue s'affiche avec son détail, code 2, pour être donnée au CEO.
    /// </summary>
    public static int Proteger(string[] args, TextWriter erreurs, Func<int> action)
    {
        try
        {
            return action();
        }
        catch (Exception e) when (e is ErreurDeCommande or ErreurDeDonnees or ErreurDEntree or JournalIllisible or ErreurDeJournal)
        {
            erreurs.WriteLine("ERREUR : " + e.Message);
            return CodeErreur;
        }
        catch (Exception e)
        {
            erreurs.WriteLine("ERREUR IMPRÉVUE : copie ce message et donne-le au CEO.");
            erreurs.WriteLine("Commande tapée : simu " + string.Join(" ", args));
            erreurs.WriteLine("Détail technique :");
            erreurs.WriteLine(e.ToString());
            return CodeErreurImprevue;
        }
    }
}
