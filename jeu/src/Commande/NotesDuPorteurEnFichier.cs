using System.Globalization;
using System.Text;
using Jeu.Match.Agents.Decision;

namespace Jeu.Commande;

/// <summary>
/// Le fichier des notes du porteur (option « --notes-du-porteur » de « match », outil de mesure du 2026-12-15) :
/// sorties/matchs/match-N.decisions.jsonl, à côté du journal et jamais dedans. Une ligne JSON par ligne :
/// - la première : {"genre":"entete","format":"notes-du-porteur","version_format":1,"graine":N,"journal":"match-N.journal.jsonl"} ;
/// - puis une ligne « decision » par décision du porteur (tous les « decision.periode » pas tant qu'il garde le ballon) ;
/// - la dernière : {"genre":"fin","decisions":nombre,"empreinte":"…"}, l'empreinte du journal joué en même temps. Un
///   programme qui relit les deux fichiers vérifie ainsi qu'ils viennent du même match.
/// Les nombres s'écrivent avec un point : positions et distances au centimètre, notes avec six décimales, p, pression et gênes avec quatre.
/// </summary>
public sealed class NotesDuPorteurEnFichier : IDisposable
{
    public const string Format = "notes-du-porteur";
    public const int VersionDuFormat = 1;

    private readonly StreamWriter _ecrivain;
    private long _decisions;

    /// <summary>Le nom du fichier des notes d'une graine, relatif au dossier jeu/.</summary>
    public static string Fichier(long graine) => $"sorties/matchs/match-{graine}.decisions.jsonl";

    public NotesDuPorteurEnFichier(string chemin, long graine, string nomDuJournal)
    {
        _ecrivain = new StreamWriter(new FileStream(chemin, FileMode.Create, FileAccess.Write), new UTF8Encoding(false)) { NewLine = "\n" };
        _ecrivain.WriteLine($"{{\"genre\":\"entete\",\"format\":\"{Format}\",\"version_format\":{VersionDuFormat},\"graine\":{graine},\"journal\":{Texte(nomDuJournal)}}}");
    }

    public long Decisions => _decisions;

    /// <summary>L'observateur à poser sur le moteur : une ligne par décision, dans l'ordre du match.</summary>
    public void Ecrire(DecisionNotee d)
    {
        _decisions++;
        _ecrivain.WriteLine(Ligne(d));
    }

    /// <summary>La ligne de fin, une fois le match joué.</summary>
    public void Terminer(string empreinte)
    {
        _ecrivain.WriteLine($"{{\"genre\":\"fin\",\"decisions\":{_decisions},\"empreinte\":{Texte(empreinte)}}}");
        _ecrivain.Flush();
    }

    public void Dispose() => _ecrivain.Dispose();

    /// <summary>
    /// Une décision en une ligne JSON. Champs : pas, equipe, numero, position [x, y], phase, pression, adv_proche_m
    /// (distance du porteur à l'adversaire le plus proche), possession_pas, cas, choix, choix_cible, puis « options » : pour
    /// chacune, option, cible, point [x, y], p, note_sans_bruit, note, fermeture, reception, longueur_m, adv_receveur_m.
    /// Un champ sans objet vaut null.
    /// </summary>
    public static string Ligne(DecisionNotee d)
    {
        var sb = new StringBuilder(160 + 200 * d.Options.Count);
        sb.Append("{\"genre\":\"decision\",\"pas\":").Append(d.Pas.ToString(CultureInfo.InvariantCulture))
            .Append(",\"equipe\":").Append(Texte(d.Equipe))
            .Append(",\"numero\":").Append(d.Numero.ToString(CultureInfo.InvariantCulture))
            .Append(",\"position\":[").Append(Nombre(d.X, 2)).Append(',').Append(Nombre(d.Y, 2)).Append(']')
            .Append(",\"phase\":").Append(Texte(d.Phase))
            .Append(",\"pression\":").Append(Nombre(d.Pression, 4))
            .Append(",\"adv_proche_m\":").Append(Nombre(d.AdversaireLePlusProche, 2))
            .Append(",\"possession_pas\":").Append(d.Possession.ToString(CultureInfo.InvariantCulture))
            .Append(",\"cas\":").Append(Texte(d.Cas))
            .Append(",\"choix\":").Append(d.Choix == null ? "null" : Texte(d.Choix))
            .Append(",\"choix_cible\":").Append(Entier(d.CibleDuChoix))
            .Append(",\"options\":[");
        for (int i = 0; i < d.Options.Count; i++)
        {
            OptionNotee o = d.Options[i];
            if (i > 0) sb.Append(',');
            sb.Append("{\"option\":").Append(Texte(o.Option))
                .Append(",\"cible\":").Append(Entier(o.Cible))
                .Append(",\"point\":[").Append(Nombre(o.X, 2)).Append(',').Append(Nombre(o.Y, 2)).Append(']')
                .Append(",\"p\":").Append(Nombre(o.Reussite, 4))
                .Append(",\"note_sans_bruit\":").Append(Nombre(o.NoteSansBruit, 6))
                .Append(",\"note\":").Append(Nombre(o.Note, 6))
                .Append(",\"fermeture\":").Append(Nombre(o.Fermeture, 4))
                .Append(",\"reception\":").Append(Nombre(o.Reception, 4))
                .Append(",\"longueur_m\":").Append(Nombre(o.Longueur, 2))
                .Append(",\"adv_receveur_m\":").Append(Nombre(o.AdversaireDuReceveur, 2))
                .Append('}');
        }
        return sb.Append("]}").ToString();
    }

    private static string Entier(int? n) => n == null ? "null" : n.Value.ToString(CultureInfo.InvariantCulture);

    private static string Nombre(double? x, int decimales)
    {
        if (x is not double v || double.IsNaN(v) || double.IsInfinity(v)) return "null";
        string texte = Math.Round(v, decimales, MidpointRounding.AwayFromZero).ToString("F" + decimales, CultureInfo.InvariantCulture);
        // « -0.00 » s'écrit « 0.00 » : un zéro n'a pas de signe dans ce fichier.
        return texte.TrimStart('-').Trim('0', '.').Length == 0 ? texte.TrimStart('-') : texte;
    }

    private static string Texte(string t)
    {
        var sb = new StringBuilder(t.Length + 2).Append('"');
        foreach (char c in t)
        {
            if (c == '"' || c == '\\') sb.Append('\\').Append(c);
            else if (c < ' ') sb.Append("\\u").Append(((int)c).ToString("x4", CultureInfo.InvariantCulture));
            else sb.Append(c);
        }
        return sb.Append('"').ToString();
    }
}
