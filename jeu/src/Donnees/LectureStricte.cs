using System.Text;
using Jeu.Noyau;

namespace Jeu.Donnees;

/// <summary>Un fichier de données absent, mal formé ou mal rempli. Le message est en français, nomme le fichier et dit quoi faire.</summary>
public sealed class ErreurDeDonnees : Exception
{
    public ErreurDeDonnees(string message) : base(message) { }
}

/// <summary>
/// La lecture stricte du plan technique : une clé inconnue, une clé manquante ou une valeur du
/// mauvais type arrête tout. Rien n'est deviné, aucune valeur par défaut n'est cachée dans le code.
/// On demande chaque clé attendue, puis on « ferme » l'objet : toute clé non demandée est une erreur.
/// </summary>
public sealed class ObjetStrict
{
    private readonly Valeur _valeur;
    private readonly List<string> _demandees = new();

    /// <summary>Le nom du fichier, relatif au dossier jeu/, tel qu'il s'affiche dans les messages.</summary>
    public string Fichier { get; }

    /// <summary>Le chemin de cet objet dans le fichier (vide à la racine).</summary>
    public string Chemin { get; }

    private ObjetStrict(Valeur valeur, string fichier, string chemin)
    {
        _valeur = valeur;
        Fichier = fichier;
        Chemin = chemin;
    }

    /// <summary>Lit un fichier JSON dont la racine est un objet.</summary>
    public static ObjetStrict LireFichier(string racineDuJeu, string cheminRelatif, string aQuoiIlSert)
    {
        string complet = Path.Combine(racineDuJeu, cheminRelatif.Replace('/', Path.DirectorySeparatorChar));
        if (!File.Exists(complet))
            throw new ErreurDeDonnees(
                $"Fichier introuvable : {cheminRelatif}\n" +
                $"Ce fichier contient {aQuoiIlSert}. Il fait partie du dépôt : remets-le en place (ou récupère de nouveau le dépôt), puis relance.");
        string texte;
        try { texte = File.ReadAllText(complet, new UTF8Encoding(false)); }
        catch (IOException e)
        {
            throw new ErreurDeDonnees($"Fichier illisible : {cheminRelatif}\nLe système a refusé la lecture ({e.GetType().Name}). Vérifie que le fichier n'est pas ouvert ailleurs, puis relance.");
        }
        Valeur valeur;
        try { valeur = Valeur.LireJson(texte); }
        catch (ErreurDeJson e)
        {
            throw new ErreurDeDonnees(
                $"Fichier mal formé : {cheminRelatif}, ligne {e.Ligne}\n" +
                $"Défaut : {e.Defaut}.\n" +
                "Corrige cette ligne (ou la précédente), ou reprends le fichier d'origine du dépôt, puis relance.");
        }
        if (valeur.Sorte != SorteDeValeur.Objet)
            throw new ErreurDeDonnees($"Fichier mal formé : {cheminRelatif}\nLe fichier doit commencer par une accolade ouvrante : un objet était attendu, il contient {NomDeSorte(valeur)}.");
        return new ObjetStrict(valeur, cheminRelatif, "");
    }

    private string CheminDe(string cle) => Chemin.Length == 0 ? cle : Chemin + " → " + cle;

    private Valeur Demander(string cle, string attendu)
    {
        if (!_demandees.Contains(cle)) _demandees.Add(cle);
        return _valeur.Chercher(cle)
            ?? throw new ErreurDeDonnees(
                $"Clé manquante dans {Fichier} : « {CheminDe(cle)} »\nAttendu : {attendu}. Ajoute cette clé, ou reprends le fichier d'origine du dépôt.");
    }

    private ErreurDeDonnees MauvaisType(string cle, string attendu, Valeur trouve) =>
        new($"Mauvaise valeur dans {Fichier}, clé « {CheminDe(cle)} »\nAttendu : {attendu}. Le fichier contient {NomDeSorte(trouve)}. Corrige la valeur, puis relance.");

    public string Texte(string cle)
    {
        Valeur v = Demander(cle, "un texte entre guillemets");
        return v.Sorte == SorteDeValeur.Texte ? v.EnTexte() : throw MauvaisType(cle, "un texte entre guillemets", v);
    }

    public long Entier(string cle)
    {
        Valeur v = Demander(cle, "un nombre entier");
        return v.Sorte == SorteDeValeur.Entier ? v.EnEntier() : throw MauvaisType(cle, "un nombre entier", v);
    }

    /// <summary>Un nombre, avec un point pour les décimales (jamais une virgule).</summary>
    public double Nombre(string cle)
    {
        Valeur v = Demander(cle, "un nombre (avec un point pour les décimales)");
        return v.EstNombre ? v.EnReel() : throw MauvaisType(cle, "un nombre (avec un point pour les décimales)", v);
    }

    /// <summary>« attendu » : ce que le message dit d'une clé manquante, quand « un objet entre accolades » ne suffit pas à la réécrire.</summary>
    public ObjetStrict Objet(string cle, string attendu = "un objet entre accolades")
    {
        Valeur v = Demander(cle, attendu);
        return v.Sorte == SorteDeValeur.Objet
            ? new ObjetStrict(v, Fichier, CheminDe(cle))
            : throw MauvaisType(cle, "un objet entre accolades", v);
    }

    /// <summary>Une liste d'objets, chacun à lire strictement à son tour.</summary>
    public IReadOnlyList<ObjetStrict> ListeDObjets(string cle)
    {
        Valeur v = Demander(cle, "une liste entre crochets");
        if (v.Sorte != SorteDeValeur.Liste) throw MauvaisType(cle, "une liste entre crochets", v);
        var objets = new List<ObjetStrict>();
        for (int i = 0; i < v.Elements.Count; i++)
        {
            string nom = $"{cle}[{i + 1}]";
            if (v.Elements[i].Sorte != SorteDeValeur.Objet) throw MauvaisType(nom, "un objet entre accolades", v.Elements[i]);
            objets.Add(new ObjetStrict(v.Elements[i], Fichier, CheminDe(nom)));
        }
        return objets;
    }

    public bool Booleen(string cle)
    {
        Valeur v = Demander(cle, "true ou false (oui ou non), sans guillemets");
        return v.Sorte == SorteDeValeur.Booleen ? v.EnBooleen() : throw MauvaisType(cle, "true ou false (oui ou non), sans guillemets", v);
    }

    /// <summary>Un texte pris dans une liste fermée : le message donne la liste.</summary>
    public string TexteParmi(string cle, IReadOnlyList<string> admis)
    {
        string t = Texte(cle);
        if (!admis.Contains(t))
            throw Erreur(cle, $"Attendu : l'un de {string.Join(", ", admis.Select(a => "« " + a + " »"))}. Le fichier contient « {t} ».");
        return t;
    }

    /// <summary>Vrai si la clé vaut « null ». La clé doit exister : une clé facultative s'écrit avec null, jamais en l'omettant.</summary>
    public bool EstNul(string cle) => Demander(cle, "une valeur, ou null").EstNul;

    /// <summary>Un objet, ou rien si la clé vaut « null ».</summary>
    public ObjetStrict? ObjetOuNul(string cle) => EstNul(cle) ? null : Objet(cle);

    /// <summary>
    /// Une liste de nombres de longueur fixe : un point [u, v], une vitesse [vu, vv]… Les nombres sont
    /// rendus tels qu'écrits dans le fichier (entier ou décimal), pour que le moteur les reçoive sans arrondi.
    /// </summary>
    public IReadOnlyList<Valeur> Nombres(string cle, int combien, string sens)
    {
        string attendu = $"une liste de {combien} nombres entre crochets ({sens})";
        Valeur v = Demander(cle, attendu);
        if (v.Sorte != SorteDeValeur.Liste || v.Elements.Count != combien || v.Elements.Any(e => !e.EstNombre))
            throw MauvaisType(cle, attendu, v);
        return v.Elements;
    }

    /// <summary>La valeur telle quelle, sans contrôle de forme (un réglage que le moteur ne lit pas encore peut valoir « null »).</summary>
    public Valeur Brut(string cle) => Demander(cle, "une valeur (ou null)");

    /// <summary>L'objet tel qu'il est écrit dans le fichier, à transmettre une fois contrôlé.</summary>
    public Valeur Contenu => _valeur;

    /// <summary>Les noms des clés présentes, dans l'ordre du fichier.</summary>
    public IReadOnlyList<string> Cles => _valeur.Champs.Select(c => c.Nom).ToArray();

    /// <summary>À appeler quand toutes les clés attendues ont été demandées : une clé en trop arrête tout.</summary>
    public void Fermer()
    {
        foreach (Champ c in _valeur.Champs)
        {
            if (_demandees.Contains(c.Nom)) continue;
            string attendues = _demandees.Count == 0 ? "aucune" : string.Join(", ", _demandees);
            throw new ErreurDeDonnees(
                $"Clé inconnue dans {Fichier} : « {CheminDe(c.Nom)} »\n" +
                $"Clés attendues à cet endroit : {attendues}.\n" +
                "Corrige le nom de la clé ou retire-la, puis relance.");
        }
    }

    /// <summary>Chaque fichier porte un numéro de version de son format.</summary>
    public void ExigerVersion(long versionConnue)
    {
        long version = Entier("version_format");
        if (version != versionConnue)
            throw new ErreurDeDonnees(
                $"Mauvaise valeur dans {Fichier}, clé « version_format »\nAttendu : {versionConnue}. Le fichier contient {version}. Ce programme ne sait lire que le format numéro {versionConnue}.");
    }

    public ErreurDeDonnees Erreur(string cle, string message) =>
        new($"Mauvaise valeur dans {Fichier}, clé « {CheminDe(cle)} »\n{message}");

    private static string NomDeSorte(Valeur v) => v.Sorte switch
    {
        SorteDeValeur.Nul => "la valeur vide (null)",
        SorteDeValeur.Booleen => "vrai ou faux",
        SorteDeValeur.Entier => "un nombre entier",
        SorteDeValeur.Fixe or SorteDeValeur.Reel => "un nombre à virgule",
        SorteDeValeur.Texte => "un texte",
        SorteDeValeur.Liste => "une liste",
        _ => "un objet",
    };
}
