namespace Jeu.Commande.Commandes;

/// <summary>
/// La commande « rejouer ». PAS ENCORE CONSTRUITE : elle le dit et rend un code d'erreur.
/// Elle sera remplie à l'étape S4 du socle, avec la Visionneuse.
/// </summary>
public sealed class CommandeRejouer : ICommande
{
    public string Nom => "rejouer";
    public string Exemple => "./simu rejouer --graine 42";
    public string Resume => "Rejoue un match par sa graine et le montre en pastilles. PAS ENCORE CONSTRUITE.";

    public int Executer(Contexte contexte, string[] arguments)
    {
        throw new ErreurDeCommande(
            "commande pas encore construite : rejouer.\n" +
            "Elle arrive à l'étape S4 du socle, avec la visionneuse. En attendant : ./simu match --graine 42");
    }
}
