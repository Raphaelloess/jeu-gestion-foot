namespace Jeu.Commande.Commandes;

/// <summary>La commande « nettoyer » : vide sorties/ et dit ce qui a été libéré. Rien hors de sorties/ n'est touché.</summary>
public sealed class CommandeNettoyer : ICommande
{
    public string Nom => "nettoyer";
    public string Exemple => "./simu nettoyer";
    public string Resume => "Vide le dossier sorties/ (journaux, pages, lots) et dit ce qu'il a libéré. Tout se refabrique.";

    public int Executer(Contexte contexte, string[] arguments)
    {
        Arguments.Lire(Nom, arguments, Array.Empty<string>(), Array.Empty<string>());
        Sorties.Bilan bilan = Sorties.Vider(Sorties.Dossier(contexte.Racine));
        TextWriter sortie = contexte.Sortie;
        if (!bilan.Existait)
            sortie.WriteLine("sorties/ n'existe pas encore : rien à libérer.");
        else if (bilan.Fichiers == 0)
            sortie.WriteLine("sorties/ était déjà vide : rien à libérer.");
        else
        {
            sortie.WriteLine($"sorties/ vidé : {Sorties.Taille(bilan.Octets)} libérés ({bilan.Fichiers} fichiers). Tout se refabrique par ./simu rejouer.");
            if (bilan.JournauxAnciens > 0)
                sortie.WriteLine($"Dont {bilan.JournauxAnciens} journal(aux) ancien(s) gardé(s) par rejouer, maintenant effacé(s).");
        }
        return Application.CodeReussite;
    }
}
