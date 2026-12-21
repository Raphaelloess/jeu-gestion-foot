using Jeu.Progression;

namespace Jeu.Commande.Commandes;

/// <summary>
/// La commande « progression » : simule N saisons d'un effectif d'essai avec les règles de la progression des joueurs
/// (specs/progression/01-regles-progression.md) et affiche des constats. Elle relie les modules, aucune règle ici.
/// </summary>
public sealed class CommandeProgression : ICommande
{
    public const long GraineParDefaut = 42;
    public const int SaisonsParDefaut = 20;
    public const int JoueursParDefaut = 1000;

    public string Nom => "progression";
    public string Exemple => "./simu progression";
    public string Resume => "Simule 20 saisons de 1 000 jeunes joueurs (progression, fatigue, blessures) et affiche des constats lisibles.";

    public int Executer(Contexte contexte, string[] arguments)
    {
        Arguments a = Arguments.Lire(Nom, arguments, new[] { "--graine", "--saisons", "--joueurs" }, Array.Empty<string>(),
            "./simu progression --graine 42");
        long graine = a.Valeur("--graine") == null ? GraineParDefaut : a.Graine(Nom, "./simu progression --graine 42");
        int saisons = Nombre(a, "--saisons", SaisonsParDefaut, 1, 26);
        int joueurs = Nombre(a, "--joueurs", JoueursParDefaut, 1, 20000);

        ReglagesDeProgression r = ReglagesDeProgression.Lire(contexte.Racine);
        EssaiDeProgression e = EssaiDeProgression.Lire(contexte.Racine, r);
        contexte.Sortie.WriteLine($"Simulation en cours ({joueurs} joueurs, {saisons} saisons) : quelques secondes…");
        contexte.Sortie.Flush();
        foreach (string ligne in ConstatsDeProgression.Rendre(r, e, joueurs, saisons, graine))
            contexte.Sortie.WriteLine(ligne);
        return Application.CodeReussite;
    }

    /// <summary>Un nombre entier entre deux bornes ; l'âge de 42 ans du contrat limite le nombre de saisons (16 + 26).</summary>
    private int Nombre(Arguments a, string option, int parDefaut, int min, int max)
    {
        string? texte = a.Valeur(option);
        if (texte == null) return parDefaut;
        if (!int.TryParse(texte, out int n) || texte.Any(c => c < '0' || c > '9') || n < min || n > max)
            throw new ErreurDeCommande(
                $"L'option {option} attend un nombre entier de {min} à {max}, écrit en chiffres. Le texte reçu : « {texte} ».\n" +
                $"Exemple : ./simu progression {option} {parDefaut}");
        return n;
    }
}
