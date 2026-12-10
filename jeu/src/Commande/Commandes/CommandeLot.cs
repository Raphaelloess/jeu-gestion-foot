namespace Jeu.Commande.Commandes;

/// <summary>
/// La commande « lot ». PAS ENCORE CONSTRUITE : elle le dit et rend un code d'erreur.
/// Elle sera remplie à l'étape S5 du socle, avec les Mesures et le Lot.
/// </summary>
public sealed class CommandeLot : ICommande
{
    public string Nom => "lot";
    public string Exemple => "./simu lot --matchs 1000";
    public string Resume => "Joue beaucoup de matchs et affiche le tableau vert ou rouge. PAS ENCORE CONSTRUITE.";

    public int Executer(Contexte contexte, string[] arguments)
    {
        throw new ErreurDeCommande(
            "commande pas encore construite : lot.\n" +
            "Elle arrive à l'étape S5 du socle, avec les mesures et le tableau des seuils. En attendant : ./simu match --graine 42");
    }
}
