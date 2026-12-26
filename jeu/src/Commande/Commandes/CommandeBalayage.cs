using System.Diagnostics;
using System.Globalization;
using System.Text;
using Jeu.Commande.Balayage;

namespace Jeu.Commande.Commandes;

/// <summary>
/// « ./simu balayage » : l'outil de balayage décidé par le board du 2026-12-23. Il joue une liste de configurations
/// (lots allumés, réglages changés) sur une suite de graines, sans écrire de journal, et écrit un fichier CSV par match
/// (reprise possible : un match déjà écrit n'est pas rejoué). Il ne juge rien et ne vise aucun chiffre : il lit les comptes du
/// journal et les range, pour que la carte des causes dise quel lot déplace quoi.
/// </summary>
public sealed class CommandeBalayage : ICommande
{
    public const string OptionPlan = "--plan";
    public const string OptionGraines = "--graines";
    public const string OptionNom = "--nom";
    public const string OptionLots = "--lots";
    public const string OptionReglage = "--reglage";
    public const string OptionValeurs = "--valeurs";
    public const string OptionEssai = "--essai";
    public const string DrapeauListe = "--liste";
    public const string DrapeauProfil = "--profil";

    public string Nom => "balayage";
    public string Exemple => "./simu balayage --plan seuls --graines 1-20";
    public string Resume => "Joue beaucoup de configurations de lots et de réglages sur 20 graines et range les comptes dans un CSV (rien n'est jugé).";

    public int Executer(Contexte contexte, string[] arguments)
    {
        Arguments lus = Arguments.Lire(Nom, arguments, new[] { OptionPlan, OptionGraines, OptionNom, OptionLots, OptionReglage, OptionValeurs, OptionEssai, "--coeurs" }, new[] { DrapeauListe, DrapeauProfil });
        string plan = lus.Valeur(OptionPlan) ?? throw new ErreurDeCommande($"Il manque {OptionPlan}. Plans : {string.Join(", ", Plans.Noms)}.\nExemple : {Exemple}");
        (long premiere, long derniere) = LireGraines(lus.Valeur(OptionGraines) ?? "1-20");
        PreparationDuMatch prep = PreparationDuMatch.Preparer(contexte.Racine, "agents", "base", Exemple);
        IReadOnlyList<Configuration> configs = Plans.Construire(plan, lus, prep);
        if (lus.Valeur(OptionEssai) is { } essai && int.TryParse(essai, out int n)) configs = configs.Take(n).ToList();
        TextWriter sortie = contexte.Sortie;
        sortie.WriteLine($"Plan « {plan} » : {configs.Count} configurations × {derniere - premiere + 1} graines ({premiere} à {derniere}), scénario base (équipes égales), moteur agents.");
        if (lus.Drapeau(DrapeauListe))
        {
            foreach (Configuration c in configs) sortie.WriteLine("  " + c.Nom);
            return Application.CodeReussite;
        }
        string nom = lus.Valeur(OptionNom) ?? plan;
        string dossier = Path.Combine(contexte.Racine, "sorties", "balayage");
        Directory.CreateDirectory(dossier);
        string fichier = Path.Combine(dossier, nom + ".csv");
        var deja = new HashSet<(string, long)>();
        if (File.Exists(fichier))
            foreach (string l in File.ReadLines(fichier).Skip(1)) { string[] p = l.Split(';'); deja.Add((p[0], long.Parse(p[1], CultureInfo.InvariantCulture))); }
        var travaux = new List<(Configuration, long)>();
        foreach (Configuration c in configs)
            for (long g = premiere; g <= derniere; g++)
                if (!deja.Contains((c.Nom, g))) travaux.Add((c, g));
        sortie.WriteLine($"{deja.Count} matchs déjà dans {nom}.csv, {travaux.Count} à jouer.");
        bool entete = !File.Exists(fichier);
        using var ecrivain = new StreamWriter(fichier, append: true, new UTF8Encoding(false));
        var verrou = new object();
        if (entete) { ecrivain.WriteLine(Entete); ecrivain.Flush(); }
        int coeurs = int.TryParse(lus.Valeur("--coeurs"), out int cc) ? cc : Environment.ProcessorCount;
        int finis = 0;
        var chrono = Stopwatch.StartNew();
        Parallel.ForEach(travaux, new ParallelOptions { MaxDegreeOfParallelism = coeurs }, t =>
        {
            Resultat r = Partie.Jouer(prep, t.Item1, t.Item2, lus.Drapeau(DrapeauProfil));
            lock (verrou)
            {
                ecrivain.WriteLine(Ligne(r)); ecrivain.Flush();
                finis++;
                if (finis % 20 == 0 || finis == travaux.Count)
                {
                    double reste = chrono.Elapsed.TotalSeconds / finis * (travaux.Count - finis);
                    sortie.WriteLine($"Avancement : {finis} / {travaux.Count} matchs, reste environ {reste / 60:0} min");
                    sortie.Flush();
                }
            }
        });
        sortie.WriteLine($"Terminé en {chrono.Elapsed.TotalMinutes:0.0} min. Comptes dans sorties/balayage/{nom}.csv ; résumé : ./simu synthese --fichier {nom}");
        return Application.CodeReussite;
    }

    public static readonly string[] ClesDeComptes =
    {
        "tirs", "tirs_cadres", "tirs_contres", "tirs_non_cadres", "buts", "arrets", "fautes", "penaltys", "coups_francs", "corners", "jaunes", "rouges",
        "temps_hors_decision_ms", "temps_decision_reste_ms", "temps_v0_hors_tir_ms", "temps_chance_de_tir_ms", "temps_pi_et_sigma_ms", "temps_s_k_ms", "temps_duel_prevu_ms",
        "hors_jeu", "passes", "centres", "centres_recus", "centres_contres", "centres_autres", "degagements", "tetes", "conduites", "duels_aeriens", "duels_sol", "sorties_de_but", "touches", "six_metres", "tirs_surface", "pl_cb", "pl_cm", "pl_ch", "pl_sb", "pl_sm", "pl_sh", "plb_cb", "plb_cm", "plb_ch", "plb_sb", "plb_sm", "plb_sh", "tirs_d1", "tirs_d2", "tirs_d3", "tirs_d4", "cadres_d1", "cadres_d2", "cadres_d3", "cadres_d4", "buts_d1", "buts_d2", "buts_d3", "buts_d4", "arrets_d1", "arrets_d2", "arrets_d3", "arrets_d4", "dribbles", "dribbles_surface", "dribbles_surface_faute", "dribbles_faute", "fautes_surface", "passes_entrant_surface", "passes_entrant_surface_recues", "passes_ailes", "passes_axe", "passes_t3_ailes", "passes_t3_axe",
        "passes_t3off_aile", "passes_t3off_couloir", "passes_t3off_axe", "passes_lobees_aile_vers_surface",
        "passes_recues", "actions_off_aile", "actions_off_couloir", "actions_off_axe", "actions_mil_aile", "actions_mil_couloir", "actions_mil_axe",
        "centres_du_jeu", "centres_du_jeu_recus", "centres_du_jeu_au_sol",
        "arrets_captes", "arrets_repousses",
        "tacles", "tacles_gagnes",
        "receptions", "receptions_sous_pression",
    };

    public static string Entete => "configuration;graine;empreinte;secondes;pas;au_bout;erreur;" + string.Join(";", ClesDeComptes);

    public static string Ligne(Resultat r) =>
        $"{r.Configuration};{r.Graine};{r.Empreinte};{r.Secondes.ToString(CultureInfo.InvariantCulture)};{r.Pas};{(r.AuBout ? 1 : 0)};{(r.Erreur ?? "").Replace(';', ',')};" +
        string.Join(";", ClesDeComptes.Select(c => r.Compte(c).ToString(CultureInfo.InvariantCulture)));

    public static (long, long) LireGraines(string texte)
    {
        string[] p = texte.Split('-');
        if (p.Length == 1 && long.TryParse(p[0], out long u)) return (u, u);
        if (p.Length == 2 && long.TryParse(p[0], out long a) && long.TryParse(p[1], out long b) && b >= a) return (a, b);
        throw new ErreurDeCommande($"Graines illisibles : « {texte} ». Écris « 1-20 » ou « 7 ».");
    }
}
