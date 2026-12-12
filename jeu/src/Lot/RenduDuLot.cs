using System.Globalization;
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
                v.TexteDeLAttendu,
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
        // Un test dont l'étape n'est pas atteinte s'affiche mais ne compte ici ni en vert, ni en rouge, ni en non mesuré.
        IReadOnlyList<LigneDeVerdict> comptes = verdicts.Where(v => v.CompteDansLeTotal).ToArray();
        int horsCompte = verdicts.Count - comptes.Count;
        int verts = comptes.Count(v => v.Verdict == Verdict.Vert);
        int rouges = comptes.Count(v => v.Verdict == Verdict.Rouge);
        int nonMesures = comptes.Count(v => v.Verdict == Verdict.NonMesure);
        var sb = new StringBuilder();
        sb.Append(verts).Append(verts > 1 ? " verts sur " : " vert sur ").Append(comptes.Count).Append('.');
        if (rouges > 0) sb.Append(' ').Append(rouges).Append(rouges > 1 ? " rouges." : " rouge.");
        if (nonMesures > 0) sb.Append(' ').Append(nonMesures).Append(nonMesures > 1 ? " non mesurés." : " non mesuré.");
        if (horsCompte > 0)
            sb.Append(" Affichés mais hors compte (leur étape n'est pas atteinte) : ").Append(horsCompte).Append(horsCompte > 1 ? " lignes." : " ligne.");
        return sb.ToString();
    }

    /// <summary>La ligne du contrôle du code. Elle ne compte pas dans « N verts sur M ».</summary>
    public static string Controle(long anomalies) =>
        $"Contrôle du code (hors compte) : anomalies techniques {anomalies}, attendu 0. " +
        (anomalies == 0
            ? ControleCorrect
            : ControleDefaut + " : c'est un défaut du code, le tableau n'est pas à lire. Copie tout cet affichage et donne-le au CEO.");

    /// <summary>
    /// Le critère « porteur bloqué » (spécification, sous R45, 2026-12-12), sur tous les matchs de tous les scénarios :
    /// une ligne de contrôle (hors compte, comme les anomalies), la plus longue possession du lot, puis les graines
    /// concernées, avec pour chacune son scénario, son nombre de porteurs bloqués et sa plus longue possession.
    /// Le détail de chaque match est dans le tableur (colonnes porteurs_bloques et plus_longue_possession_pas).
    /// </summary>
    public static IReadOnlyList<string> PorteursBloques(ResultatDuLot lot)
    {
        var concernes = new List<(string Scenario, MesuresDUnMatch Match)>();
        long matchs = 0;
        (string Scenario, long Graine, long Pas)? plusLongue = null;
        foreach (MesuresDUnScenario s in lot.Scenarios)
            foreach (MesuresDUnMatch m in s.Matchs)
            {
                matchs++;
                if (m.Valeur(Catalogue.PorteursBloques) > 0) concernes.Add((s.Scenario, m));
                long pas = m.Valeur(Catalogue.PlusLonguePossessionPas);
                if (plusLongue == null || pas > plusLongue.Value.Pas) plusLongue = (s.Scenario, m.Graine, pas);
            }
        // Les milliers séparés par une espace, comme dans le reste des affichages, sans dépendre de la langue de la machine.
        static string N(long n)
        {
            string chiffres = n.ToString(CultureInfo.InvariantCulture);
            var sb = new StringBuilder();
            for (int i = 0; i < chiffres.Length; i++)
            {
                if (i > 0 && (chiffres.Length - i) % 3 == 0) sb.Append(' ');
                sb.Append(chiffres[i]);
            }
            return sb.ToString();
        }
        var lignes = new List<string>
        {
            $"Contrôle du code (hors compte) : matchs avec un porteur bloqué (possession de plus de {CalculDesMesures.PorteurBloquePas} pas) " +
            $"{concernes.Count} sur {matchs}, attendu 0. {(concernes.Count == 0 ? ControleCorrect : ControleDefaut)}",
        };
        if (plusLongue is { } p)
            lignes.Add($"  Plus longue possession du lot : {N(p.Pas)} pas (graine {p.Graine}, scénario {p.Scenario}).");
        lignes.Add(concernes.Count == 0
            ? "  Graines concernées : aucune."
            : "  Graines concernées : " + string.Join(" ; ", concernes.Select(c =>
                $"{c.Match.Graine} ({c.Scenario}, {c.Match.Valeur(Catalogue.PorteursBloques)} porteur(s) bloqué(s), plus longue possession {N(c.Match.Valeur(Catalogue.PlusLonguePossessionPas))} pas)")) + ".");
        return lignes;
    }

    /// <summary>
    /// Le détail par paquet de chaque test de sens, pour un tableur : une ligne par test et par paquet de graines.
    /// Les nombres sont écrits avec un point, à six décimales, quelle que soit la langue de l'ordinateur.
    /// </summary>
    public static string DetailDesPaquets(IReadOnlyList<LigneDeVerdict> verdicts)
    {
        string Nombre(double? v) => v == null ? "" : v.Value.ToString("F6", CultureInfo.InvariantCulture);
        var sb = new StringBuilder();
        sb.Append("test;grandeur;paquet;premiere_graine;derniere_graine;premier_scenario;second_scenario;valeur_premier;valeur_second;ecart;dans_le_sens\n");
        foreach (LigneDeVerdict v in verdicts.Where(v => v.Seuil.EstUnTestDeSens))
            foreach (DetailDePaquet d in v.Paquets)
                sb.Append(v.Seuil.Test).Append(';').Append(v.Seuil.Grandeur).Append(';').Append(d.Numero).Append(';')
                  .Append(d.PremiereGraine).Append(';').Append(d.DerniereGraine).Append(';')
                  .Append(v.Seuil.Scenario).Append(';').Append(v.Seuil.ScenarioSecond).Append(';')
                  .Append(Nombre(d.Premier)).Append(';').Append(Nombre(d.Second)).Append(';').Append(Nombre(d.Ecart)).Append(';')
                  .Append(d.DansLeSens == null ? "incalculable" : d.DansLeSens == true ? "oui" : "non").Append('\n');
        return sb.ToString();
    }

    /// <summary>
    /// Le détail par match de plusieurs scénarios dans un seul fichier : une colonne « scenario » en tête, puis les colonnes
    /// du détail d'un scénario. Les lignes suivent l'ordre des scénarios, puis celui des graines.
    /// </summary>
    public static string DetailParMatchDeTousLesScenarios(IReadOnlyList<MesuresDUnScenario> scenarios)
    {
        var sb = new StringBuilder();
        bool premiereLigne = true;
        foreach (MesuresDUnScenario s in scenarios)
        {
            string[] lignes = DetailParMatch(s).TrimEnd('\n').Split('\n');
            for (int i = premiereLigne ? 0 : 1; i < lignes.Length; i++)
                sb.Append(i == 0 ? "scenario" : s.Scenario).Append(';').Append(lignes[i]).Append('\n');
            premiereLigne = false;
        }
        return sb.ToString();
    }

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
