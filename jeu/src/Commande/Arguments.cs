using Jeu.Noyau;

namespace Jeu.Commande;

/// <summary>La lecture de ce qui est tapé après le nom de la commande : des options « --nom valeur » et des drapeaux « --nom ».</summary>
public sealed class Arguments
{
    private readonly List<KeyValuePair<string, string>> _valeurs = new();
    private readonly List<string> _drapeaux = new();

    /// <summary>
    /// Toute option absente des deux listes arrête la commande, avec la liste des options possibles.
    /// « exemple » : la commande complète à montrer quand « --graine » n'a pas de valeur ; à donner quand
    /// la commande attend autre chose que des options (« situation » attend un nom de situation).
    /// </summary>
    public static Arguments Lire(string commande, string[] arguments, string[] optionsAValeur, string[] drapeaux, string? exemple = null)
    {
        var lus = new Arguments();
        string possibles = string.Join(", ", optionsAValeur.Select(o => o + " <valeur>").Concat(drapeaux));
        if (possibles.Length == 0) possibles = "aucune";
        for (int i = 0; i < arguments.Length; i++)
        {
            string a = arguments[i];
            if (Array.IndexOf(optionsAValeur, a) >= 0)
            {
                if (lus._valeurs.Any(v => v.Key == a))
                    throw new ErreurDeCommande($"L'option {a} est écrite deux fois. Garde-la une seule fois.");
                if (i + 1 >= arguments.Length || arguments[i + 1].StartsWith("--", StringComparison.Ordinal))
                    throw new ErreurDeCommande($"L'option {a} attend une valeur juste après elle. Exemple : " +
                        (a == "--graine" && exemple != null ? exemple : $"./simu {commande} {a} {(a == "--graine" ? "42" : "<valeur>")}"));
                lus._valeurs.Add(new KeyValuePair<string, string>(a, arguments[++i]));
            }
            else if (Array.IndexOf(drapeaux, a) >= 0)
            {
                if (!lus._drapeaux.Contains(a)) lus._drapeaux.Add(a);
            }
            else if (a.StartsWith("--", StringComparison.Ordinal))
            {
                throw new ErreurDeCommande(
                    $"Option inconnue : « {a} ».\n" +
                    $"Options possibles pour la commande {commande} : {possibles}.\n" +
                    "Pour le détail : ./simu aide");
            }
            else
            {
                throw new ErreurDeCommande(
                    $"Mot en trop : « {a} ».\n" +
                    $"La commande {commande} n'attend que des options qui commencent par deux tirets : {possibles}.\n" +
                    "Pour le détail : ./simu aide");
            }
        }
        return lus;
    }

    public string? Valeur(string option) => _valeurs.Where(v => v.Key == option).Select(v => v.Value).FirstOrDefault();

    public bool Drapeau(string nom) => _drapeaux.Contains(nom);

    /// <summary>
    /// La graine : obligatoire, en chiffres, entre 0 et la plus grande graine admise.
    /// « exemple » : la commande complète à montrer, quand « ./simu commande --graine 42 » ne marcherait pas.
    /// </summary>
    public long Graine(string commande, string? exemple = null)
    {
        exemple = "Exemple : " + (exemple ?? $"./simu {commande} --graine 42");
        string? texte = Valeur("--graine");
        if (texte == null)
            throw new ErreurDeCommande(
                "Il manque la graine.\n" +
                "La graine est le nombre entier qui désigne le match : même graine, même match.\n" + exemple);
        string chiffres = texte.StartsWith('-') ? texte.Substring(1) : texte;
        bool queDesChiffres = chiffres.Length > 0 && chiffres.All(c => c >= '0' && c <= '9');
        if (!queDesChiffres)
            throw new ErreurDeCommande(
                $"La graine « {texte} » n'est pas un nombre entier.\n" +
                "Écris-la en chiffres seulement, sans espace, sans point et sans virgule.\n" + exemple);
        if (texte.StartsWith('-'))
            throw new ErreurDeCommande(
                $"La graine « {texte} » est négative.\n" +
                $"Une graine est un nombre entier entre 0 et {Hasard.GraineMax}.\n" + exemple);
        string sansZeros = chiffres.TrimStart('0');
        if (sansZeros.Length > 16 || (sansZeros.Length > 0 && ulong.Parse(sansZeros) > (ulong)Hasard.GraineMax))
            throw new ErreurDeCommande(
                $"La graine « {texte} » est trop grande.\n" +
                $"Une graine est un nombre entier entre 0 et {Hasard.GraineMax}.\n" + exemple);
        return sansZeros.Length == 0 ? 0 : long.Parse(sansZeros);
    }
}
