using System.Globalization;
using Jeu.Commande.Balayage;

namespace Jeu.Commande.Commandes;

/// <summary>
/// « ./simu synthese --fichier NOM » : lit sorties/balayage/NOM.csv (écrit par « balayage ») et range, par configuration,
/// la moyenne PAR ÉQUIPE ET PAR MATCH de chaque compte (le total du match divisé par deux : une seule unité partout), l'écart
/// à la base du même fichier, et la durée. Le tableau est écrit aussi en NOM.synthese.md. Aucun seuil, aucun verdict.
/// </summary>
public sealed class CommandeSynthese : ICommande
{
    public string Nom => "synthese";
    public string Exemple => "./simu synthese --fichier seuls";
    public string Resume => "Résume un fichier de balayage : moyennes par équipe et par match, écart à la base (aucun verdict).";

    private static readonly string[] Colonnes = { "tirs", "tirs_cadres", "tirs_contres", "buts", "fautes", "penaltys", "corners", "jaunes", "rouges", "passes", "centres", "duels_aeriens" };

    public int Executer(Contexte contexte, string[] arguments)
    {
        Arguments lus = Arguments.Lire(Nom, arguments, new[] { "--fichier" }, Array.Empty<string>());
        string nom = lus.Valeur("--fichier") ?? throw new ErreurDeCommande($"Il manque --fichier. Exemple : {Exemple}");
        string chemin = Path.Combine(contexte.Racine, "sorties", "balayage", nom + ".csv");
        if (!File.Exists(chemin)) throw new ErreurDeCommande($"Fichier introuvable : sorties/balayage/{nom}.csv. Lance d'abord ./simu balayage --plan … --nom {nom}");
        string[] lignes = File.ReadAllLines(chemin);
        string[] entete = lignes[0].Split(';');
        int Col(string c) => Array.IndexOf(entete, c);
        var groupes = new List<(string Nom, List<string[]> Lignes)>();
        foreach (string l in lignes.Skip(1))
        {
            string[] p = l.Split(';');
            var g = groupes.FirstOrDefault(x => x.Nom == p[0]);
            if (g.Lignes == null) { g = (p[0], new List<string[]>()); groupes.Add(g); }
            g.Lignes.Add(p);
        }
        double[]? baseMoy = null;
        var sortie = new List<string>
        {
            $"# Synthèse de {nom} : moyennes PAR ÉQUIPE ET PAR MATCH (total du match ÷ 2), écart à « base » entre parenthèses",
            "", "Aucun seuil, aucun verdict : un écart est un signal à expliquer par une cause, jamais une cible (règle du 12/12).", "",
            "| configuration | matchs | erreurs | s/match | " + string.Join(" | ", Colonnes) + " |",
            "|---|---|---|---|" + string.Join("|", Colonnes.Select(_ => "---")) + "|",
        };
        foreach ((string cfg, List<string[]> l) in groupes.OrderBy(g => g.Nom == "base" ? 0 : 1))
        {
            var bons = l.Where(p => p[Col("erreur")] == "" && p[Col("au_bout")] == "1").ToList();
            int erreurs = l.Count - bons.Count;
            double sec = l.Average(p => double.Parse(p[Col("secondes")], CultureInfo.InvariantCulture));
            if (bons.Count == 0)
            {
                string raison = l.Select(p => p[Col("erreur")]).FirstOrDefault(e => e != "") ?? "match non terminé";
                sortie.Add($"| {cfg} | 0 | {erreurs} | {sec:0.0} | refusé ou arrêté : {raison.Replace("|", "/")} |");
                continue;
            }
            double[] moy = Colonnes.Select(c => bons.Average(p => double.Parse(p[Col(c)], CultureInfo.InvariantCulture)) / 2.0).ToArray();
            if (cfg == "base") baseMoy = moy;
            string Cell(int i) => baseMoy == null || cfg == "base" ? moy[i].ToString("0.00", CultureInfo.InvariantCulture)
                : $"{moy[i].ToString("0.00", CultureInfo.InvariantCulture)} ({(moy[i] - baseMoy[i] >= 0 ? "+" : "")}{(moy[i] - baseMoy[i]).ToString("0.00", CultureInfo.InvariantCulture)})";
            sortie.Add($"| {cfg} | {bons.Count} | {erreurs} | {sec:0.0} | " + string.Join(" | ", Colonnes.Select((_, i) => Cell(i))) + " |");
        }
        foreach (string s in sortie) contexte.Sortie.WriteLine(s);
        File.WriteAllLines(Path.Combine(contexte.Racine, "sorties", "balayage", nom + ".synthese.md"), sortie);
        return Application.CodeReussite;
    }
}
