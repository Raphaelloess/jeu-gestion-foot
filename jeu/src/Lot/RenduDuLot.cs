using System.Text;
using Jeu.Mesures;

namespace Jeu.Lot;

/// <summary>
/// Le texte du tableau du lot et le détail par match. Rien ici ne dépend de l'heure ni de la
/// machine : deux lots identiques donnent deux textes identiques, au caractère près.
/// </summary>
public static class RenduDuLot
{
    public const string ControleCorrect = "CORRECT";
    public const string ControleDefaut = "DÉFAUT";

    /// <summary>Le tableau : une ligne de titres, puis une ligne par test, qui finit par le verdict en toutes lettres.</summary>
    public static IReadOnlyList<string> Tableau(IReadOnlyList<LigneDeVerdict> verdicts)
    {
        var rangees = new List<string[]> { new[] { "Test", "Grandeur", "Mesuré", "Attendu", "Verdict" } };
        foreach (LigneDeVerdict v in verdicts)
            rangees.Add(new[]
            {
                v.Seuil.Test,
                v.Seuil.Grandeur,
                v.TexteDeLaMesure,
                $"de {v.Seuil.TexteDuMinimum} à {v.Seuil.TexteDuMaximum} {v.Seuil.Unite}",
                v.TexteDuVerdict,
            });

        var largeurs = new int[5];
        foreach (string[] r in rangees)
            for (int c = 0; c < 5; c++)
                if (r[c].Length > largeurs[c]) largeurs[c] = r[c].Length;

        var lignes = new List<string>();
        foreach (string[] r in rangees)
        {
            var sb = new StringBuilder();
            for (int c = 0; c < 4; c++) sb.Append(r[c].PadRight(largeurs[c] + 3));
            sb.Append(r[4]);
            lignes.Add(sb.ToString());
        }
        return lignes;
    }

    /// <summary>« 2 verts sur 3. 1 rouge. » Un test non mesuré n'est jamais compté comme vert.</summary>
    public static string Compte(IReadOnlyList<LigneDeVerdict> verdicts)
    {
        int verts = verdicts.Count(v => v.Verdict == Verdict.Vert);
        int rouges = verdicts.Count(v => v.Verdict == Verdict.Rouge);
        int nonMesures = verdicts.Count(v => v.Verdict == Verdict.NonMesure);
        var sb = new StringBuilder();
        sb.Append(verts).Append(verts > 1 ? " verts sur " : " vert sur ").Append(verdicts.Count).Append('.');
        if (rouges > 0) sb.Append(' ').Append(rouges).Append(rouges > 1 ? " rouges." : " rouge.");
        if (nonMesures > 0) sb.Append(' ').Append(nonMesures).Append(nonMesures > 1 ? " non mesurés." : " non mesuré.");
        return sb.ToString();
    }

    /// <summary>La ligne du contrôle du code. Elle ne compte pas dans « N verts sur M ».</summary>
    public static string Controle(long anomalies) =>
        $"Contrôle du code (hors compte) : anomalies techniques {anomalies}, attendu 0. " +
        (anomalies == 0
            ? ControleCorrect
            : ControleDefaut + " : c'est un défaut du code, le tableau n'est pas à lire. Copie tout cet affichage et donne-le au CEO.");

    /// <summary>
    /// Le détail par match, pour un tableur : la graine, l'empreinte, puis chaque quantité élémentaire.
    /// Séparateur : le point-virgule. Que des nombres entiers : aucune question de point ou de virgule.
    /// </summary>
    public static string DetailParMatch(MesuresDUnScenario scenario)
    {
        var sb = new StringBuilder();
        sb.Append("graine;empreinte");
        foreach (Quantite q in Catalogue.Quantites) sb.Append(';').Append(q.Nom);
        sb.Append('\n');
        foreach (MesuresDUnMatch m in scenario.Matchs)
        {
            sb.Append(m.Graine).Append(';').Append(m.Empreinte);
            foreach (long valeur in m.Quantites) sb.Append(';').Append(valeur);
            sb.Append('\n');
        }
        return sb.ToString();
    }
}
