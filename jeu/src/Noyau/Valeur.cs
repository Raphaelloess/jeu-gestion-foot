using System.Text;
using System.Text.Json;

namespace Jeu.Noyau;

public enum SorteDeValeur { Nul, Booleen, Entier, Fixe, Reel, Texte, Liste, Objet }

/// <summary>Un champ nommé d'un objet. L'ordre des champs est celui où ils ont été donnés.</summary>
public readonly record struct Champ(string Nom, Valeur Valeur);

/// <summary>
/// Un arbre de valeurs : ce que contient un fichier de données ou une ligne de journal.
/// Il sert aux réglages tactiques (opaques pour le contrat), aux champs propres des événements
/// et aux champs qu'un moteur ajoute. Trois sortes de nombres :
/// l'entier ; le « fixe » (un entier et un nombre de décimales, par exemple des centimètres écrits
/// en mètres) ; le réel. Seuls l'entier et le fixe s'écrivent dans un journal : leur texte se
/// fabrique à partir d'entiers, donc il est le même sur toute machine.
/// </summary>
public sealed class Valeur
{
    private static readonly Champ[] AucunChamp = Array.Empty<Champ>();
    private static readonly Valeur[] AucunElement = Array.Empty<Valeur>();

    public SorteDeValeur Sorte { get; }
    private readonly bool _booleen;
    private readonly long _entier;
    private readonly int _decimales;
    private readonly double _reel;
    private readonly string? _texte;
    private readonly IReadOnlyList<Valeur> _elements = AucunElement;
    private readonly IReadOnlyList<Champ> _champs = AucunChamp;

    private Valeur(SorteDeValeur sorte, bool booleen = false, long entier = 0, int decimales = 0, double reel = 0.0,
        string? texte = null, IReadOnlyList<Valeur>? elements = null, IReadOnlyList<Champ>? champs = null)
    {
        Sorte = sorte; _booleen = booleen; _entier = entier; _decimales = decimales; _reel = reel; _texte = texte;
        if (elements != null) _elements = elements;
        if (champs != null) _champs = champs;
    }

    public static readonly Valeur Nul = new(SorteDeValeur.Nul);
    public static readonly Valeur ObjetVide = new(SorteDeValeur.Objet);

    public static Valeur De(bool b) => new(SorteDeValeur.Booleen, booleen: b);
    public static Valeur De(long n) => new(SorteDeValeur.Entier, entier: n);
    public static Valeur De(string t) => new(SorteDeValeur.Texte, texte: t ?? throw new ArgumentNullException(nameof(t)));
    public static Valeur TexteOuNul(string? t) => t == null ? Nul : De(t);
    public static Valeur EntierOuNul(int? n) => n == null ? Nul : De(n.Value);

    /// <summary>Un nombre à décimales fixes : « mantisse » vaut le nombre multiplié par dix puissance « decimales ».</summary>
    public static Valeur Fixe(long mantisse, int decimales)
    {
        if (decimales < 1 || decimales > 15)
            throw new ArgumentOutOfRangeException(nameof(decimales), "Un nombre fixe a de 1 à 15 décimales.");
        return new(SorteDeValeur.Fixe, entier: mantisse, decimales: decimales);
    }

    /// <summary>Une longueur en centimètres, écrite en mètres avec deux décimales.</summary>
    public static Valeur Metres(long centimetres) => Fixe(centimetres, 2);

    /// <summary>Un point du terrain : une liste de deux longueurs.</summary>
    public static Valeur Point(PointCm p) => Liste(new[] { Metres(p.X), Metres(p.Y) });

    public static Valeur Reel(double r) => new(SorteDeValeur.Reel, reel: r);

    public static Valeur Liste(IEnumerable<Valeur> elements) => new(SorteDeValeur.Liste, elements: elements.ToArray());

    public static Valeur Objet(IEnumerable<Champ> champs)
    {
        Champ[] tableau = champs.ToArray();
        for (int i = 0; i < tableau.Length; i++)
            for (int j = 0; j < i; j++)
                if (string.Equals(tableau[i].Nom, tableau[j].Nom, StringComparison.Ordinal))
                    throw new ArgumentException($"Le champ « {tableau[i].Nom} » est donné deux fois.");
        return new(SorteDeValeur.Objet, champs: tableau);
    }

    public bool EstNul => Sorte == SorteDeValeur.Nul;
    public bool EstNombre => Sorte is SorteDeValeur.Entier or SorteDeValeur.Fixe or SorteDeValeur.Reel;

    public bool EnBooleen() => Sorte == SorteDeValeur.Booleen ? _booleen : throw Mauvais("un booléen");
    public long EnEntier() => Sorte == SorteDeValeur.Entier ? _entier : throw Mauvais("un nombre entier");
    public string EnTexte() => Sorte == SorteDeValeur.Texte ? _texte! : throw Mauvais("un texte");
    public IReadOnlyList<Valeur> Elements => Sorte == SorteDeValeur.Liste ? _elements : throw Mauvais("une liste");
    public IReadOnlyList<Champ> Champs => Sorte == SorteDeValeur.Objet ? _champs : throw Mauvais("un objet");
    public long Mantisse => Sorte == SorteDeValeur.Fixe ? _entier : throw Mauvais("un nombre fixe");
    public int Decimales => Sorte == SorteDeValeur.Fixe ? _decimales : throw Mauvais("un nombre fixe");

    /// <summary>
    /// La valeur d'un nombre, quelle que soit sa sorte. Pour un fixe : une seule division entre deux
    /// nombres exacts, donc le même résultat que la lecture directe du texte.
    /// </summary>
    public double EnReel()
    {
        switch (Sorte)
        {
            case SorteDeValeur.Entier: return _entier;
            case SorteDeValeur.Reel: return _reel;
            case SorteDeValeur.Fixe:
                double diviseur = 1.0;
                for (int i = 0; i < _decimales; i++) diviseur *= 10.0;
                return _entier / diviseur;
            default: throw Mauvais("un nombre");
        }
    }

    /// <summary>Le champ d'un objet, ou « null » (au sens du langage) s'il n'y est pas.</summary>
    public Valeur? Chercher(string nom)
    {
        // Parcours par rang : « foreach » sur l'interface fabriquerait un énumérateur à chaque recherche (mesure du 2026-12-13, P14).
        IReadOnlyList<Champ> champs = Champs;
        for (int i = 0; i < champs.Count; i++)
            if (string.Equals(champs[i].Nom, nom, StringComparison.Ordinal)) return champs[i].Valeur;
        return null;
    }

    private InvalidOperationException Mauvais(string attendu) =>
        new($"Valeur de sorte {Sorte} : {attendu} était attendu.");

    // ---------------------------------------------------------------- écriture

    /// <summary>Écrit la valeur en JSON sur une seule ligne, sans espace. Un réel est refusé : voir le résumé de la classe.</summary>
    public void EcrireJson(StringBuilder sb)
    {
        switch (Sorte)
        {
            case SorteDeValeur.Nul: sb.Append("null"); break;
            case SorteDeValeur.Booleen: sb.Append(_booleen ? "true" : "false"); break;
            case SorteDeValeur.Entier: EcrireEntier(sb, _entier); break;
            case SorteDeValeur.Fixe: EcrireFixe(sb, _entier, _decimales); break;
            case SorteDeValeur.Reel:
                throw new InvalidOperationException(
                    "Un nombre réel ne s'écrit pas dans un journal : passe par un entier ou par un nombre fixe (Valeur.Fixe, Valeur.Metres).");
            case SorteDeValeur.Texte: EcrireTexte(sb, _texte!); break;
            case SorteDeValeur.Liste:
                sb.Append('[');
                for (int i = 0; i < _elements.Count; i++)
                {
                    if (i > 0) sb.Append(',');
                    _elements[i].EcrireJson(sb);
                }
                sb.Append(']');
                break;
            case SorteDeValeur.Objet:
                sb.Append('{');
                for (int i = 0; i < _champs.Count; i++)
                {
                    if (i > 0) sb.Append(',');
                    EcrireTexte(sb, _champs[i].Nom);
                    sb.Append(':');
                    _champs[i].Valeur.EcrireJson(sb);
                }
                sb.Append('}');
                break;
        }
    }

    public string EnJson()
    {
        var sb = new StringBuilder();
        EcrireJson(sb);
        return sb.ToString();
    }

    /// <summary>Écrit un entier chiffre par chiffre : rien ne dépend de la langue de la machine.</summary>
    public static void EcrireEntier(StringBuilder sb, long n)
    {
        if (n < 0) sb.Append('-');
        // On passe par le non signé pour que le plus petit entier possible s'écrive aussi.
        ulong v = n < 0 ? (ulong)(-(n + 1)) + 1UL : (ulong)n;
        EcrireChiffres(sb, v, 1);
    }

    public static void EcrireFixe(StringBuilder sb, long mantisse, int decimales)
    {
        if (mantisse < 0) sb.Append('-');
        ulong v = mantisse < 0 ? (ulong)(-(mantisse + 1)) + 1UL : (ulong)mantisse;
        ulong puissance = 1;
        for (int i = 0; i < decimales; i++) puissance *= 10;
        EcrireChiffres(sb, v / puissance, 1);
        sb.Append('.');
        EcrireChiffres(sb, v % puissance, decimales);
    }

    private static void EcrireChiffres(StringBuilder sb, ulong v, int largeurMin)
    {
        Span<char> tampon = stackalloc char[20];
        int i = tampon.Length;
        do
        {
            tampon[--i] = (char)('0' + (int)(v % 10));
            v /= 10;
        } while (v != 0);
        while (tampon.Length - i < largeurMin) tampon[--i] = '0';
        sb.Append(tampon.Slice(i));
    }

    /// <summary>Un texte entre guillemets. Les lettres accentuées restent telles quelles (le fichier est en UTF-8).</summary>
    public static void EcrireTexte(StringBuilder sb, string texte)
    {
        const string hexa = "0123456789abcdef";
        sb.Append('"');
        foreach (char c in texte)
        {
            switch (c)
            {
                case '"': sb.Append("\\\""); break;
                case '\\': sb.Append("\\\\"); break;
                case '\n': sb.Append("\\n"); break;
                case '\r': sb.Append("\\r"); break;
                case '\t': sb.Append("\\t"); break;
                default:
                    if (c < ' ')
                        sb.Append("\\u00").Append(hexa[c >> 4]).Append(hexa[c & 15]);
                    else
                        sb.Append(c);
                    break;
            }
        }
        sb.Append('"');
    }

    // ---------------------------------------------------------------- forme canonique, pour les empreintes

    /// <summary>
    /// Une écriture qui ne dépend que des valeurs : les champs d'un objet sont rangés par nom, et un
    /// nombre compte par sa valeur (« 1 », « 1.0 » et « 1.00 » donnent la même chose). Une fin de ligne
    /// ou un espace changés dans un fichier ne changent donc pas son empreinte.
    /// </summary>
    public void EcrireCanonique(StringBuilder sb)
    {
        switch (Sorte)
        {
            case SorteDeValeur.Nul: sb.Append('n'); break;
            case SorteDeValeur.Booleen: sb.Append(_booleen ? 'v' : 'f'); break;
            case SorteDeValeur.Entier:
            case SorteDeValeur.Fixe:
            case SorteDeValeur.Reel:
                EcrireBitsDUnReel(sb, EnReel());
                break;
            case SorteDeValeur.Texte: EcrireTexte(sb, _texte!); break;
            case SorteDeValeur.Liste:
                sb.Append('[');
                foreach (Valeur e in _elements) { e.EcrireCanonique(sb); sb.Append(','); }
                sb.Append(']');
                break;
            case SorteDeValeur.Objet:
                sb.Append('{');
                foreach (Champ c in _champs.OrderBy(c => c.Nom, StringComparer.Ordinal))
                {
                    EcrireTexte(sb, c.Nom);
                    sb.Append(':');
                    c.Valeur.EcrireCanonique(sb);
                    sb.Append(',');
                }
                sb.Append('}');
                break;
        }
    }

    public string Canonique()
    {
        var sb = new StringBuilder();
        EcrireCanonique(sb);
        return sb.ToString();
    }

    /// <summary>Les 64 bits d'un réel, en hexadécimal : exact, et sans passer par une écriture décimale.</summary>
    public static void EcrireBitsDUnReel(StringBuilder sb, double r)
    {
        const string hexa = "0123456789abcdef";
        // Zéro négatif et zéro positif sont la même valeur.
        if (r == 0.0) r = 0.0;
        ulong bits = (ulong)BitConverter.DoubleToInt64Bits(r);
        sb.Append('#');
        for (int i = 60; i >= 0; i -= 4) sb.Append(hexa[(int)((bits >> i) & 15)]);
    }

    // ---------------------------------------------------------------- lecture

    /// <summary>
    /// Lit un texte JSON. Lecture stricte : pas de commentaire, pas de virgule en trop, pas de clé en double.
    /// En cas de défaut, lève <see cref="ErreurDeJson"/> avec le numéro de la ligne.
    /// </summary>
    public static Valeur LireJson(string texte)
    {
        byte[] octets = Encoding.UTF8.GetBytes(texte);
        var lecteur = new Utf8JsonReader(octets, new JsonReaderOptions
        {
            AllowTrailingCommas = false,
            CommentHandling = JsonCommentHandling.Disallow,
            MaxDepth = 64,
        });
        try
        {
            if (!lecteur.Read()) throw new ErreurDeJson("le texte est vide", 1);
            Valeur v = LireValeur(ref lecteur, octets);
            if (lecteur.Read()) throw new ErreurDeJson("du texte en trop après la fin", Ligne(octets, lecteur.TokenStartIndex));
            return v;
        }
        catch (JsonException e)
        {
            // Le message de la bibliothèque est en anglais : on ne garde que le numéro de ligne.
            throw new ErreurDeJson("le texte n'est pas du JSON correct (accolade, guillemet ou virgule en trop ou en moins)",
                (e.LineNumber ?? 0) + 1);
        }
    }

    private static long Ligne(byte[] octets, long position)
    {
        long ligne = 1;
        for (long i = 0; i < position && i < octets.Length; i++)
            if (octets[i] == (byte)'\n') ligne++;
        return ligne;
    }

    private static Valeur LireValeur(ref Utf8JsonReader lecteur, byte[] octets)
    {
        switch (lecteur.TokenType)
        {
            case JsonTokenType.Null: return Nul;
            case JsonTokenType.True: return De(true);
            case JsonTokenType.False: return De(false);
            case JsonTokenType.String: return De(lecteur.GetString()!);
            case JsonTokenType.Number: return LireNombre(ref lecteur);
            case JsonTokenType.StartArray:
                var elements = new List<Valeur>();
                while (true)
                {
                    lecteur.Read();
                    if (lecteur.TokenType == JsonTokenType.EndArray) break;
                    elements.Add(LireValeur(ref lecteur, octets));
                }
                return new Valeur(SorteDeValeur.Liste, elements: elements.ToArray());
            case JsonTokenType.StartObject:
                var champs = new List<Champ>();
                while (true)
                {
                    lecteur.Read();
                    if (lecteur.TokenType == JsonTokenType.EndObject) break;
                    string nom = lecteur.GetString()!;
                    long debut = lecteur.TokenStartIndex;
                    foreach (Champ c in champs)
                        if (string.Equals(c.Nom, nom, StringComparison.Ordinal))
                            throw new ErreurDeJson($"la clé « {nom} » est écrite deux fois", Ligne(octets, debut));
                    lecteur.Read();
                    champs.Add(new Champ(nom, LireValeur(ref lecteur, octets)));
                }
                return new Valeur(SorteDeValeur.Objet, champs: champs.ToArray());
            default:
                throw new ErreurDeJson("contenu inattendu", Ligne(octets, lecteur.TokenStartIndex));
        }
    }

    private static Valeur LireNombre(ref Utf8JsonReader lecteur)
    {
        ReadOnlySpan<byte> brut = lecteur.ValueSpan;
        bool negatif = false;
        int point = -1;
        bool simple = true;
        ulong mantisse = 0;
        int chiffres = 0;
        for (int i = 0; i < brut.Length; i++)
        {
            byte b = brut[i];
            if (b == (byte)'-' && i == 0) negatif = true;
            else if (b == (byte)'.') point = i;
            else if (b >= (byte)'0' && b <= (byte)'9')
            {
                mantisse = mantisse * 10 + (ulong)(b - (byte)'0');
                chiffres++;
            }
            else { simple = false; break; }
        }
        // Au-delà de quinze chiffres, ou avec un exposant, on garde le réel tel que la bibliothèque le lit.
        // (Un entier sans point est gardé exact jusqu'à dix-huit chiffres : une graine en a jusqu'à seize.)
        if (!simple || chiffres > 18 || (point >= 0 && chiffres > 15)) return Reel(lecteur.GetDouble());
        long signe = negatif ? -(long)mantisse : (long)mantisse;
        if (point < 0) return De(signe);
        int decimales = brut.Length - point - 1;
        return Fixe(signe, decimales);
    }
}

/// <summary>Un texte JSON illisible. Le message est en français et la ligne est donnée.</summary>
public sealed class ErreurDeJson : Exception
{
    public long Ligne { get; }
    public string Defaut { get; }

    public ErreurDeJson(string defaut, long ligne) : base($"ligne {ligne} : {defaut}")
    {
        Defaut = defaut;
        Ligne = ligne;
    }
}
