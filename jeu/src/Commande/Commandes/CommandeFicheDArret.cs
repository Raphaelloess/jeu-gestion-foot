using System.Globalization;
using System.Text;
using Jeu.Commande.Balayage;
using Jeu.Match.Contrat;

namespace Jeu.Commande.Commandes;

/// <summary>
/// « ./simu fiche-d-arret » : prépare la fiche d'arrêt du moteur (qualite/fiches-de-test/2026-12-23-fiche-d-arret-du-moteur.md).
/// Lignes 1 à 11 : les cas à rejouer, rangés par ligne et numérotés (« ./simu rejouer --cas N »). Lignes 4, 6 et 7 : les comptes sur
/// les graines jouées. Ligne 13 : tous les matchs vont au bout. Ligne 14 : même graine = même match, et le jeu éteint retrouve les
/// empreintes de référence. Ligne 12 : les 14 tests de sens du lot ordinaire, joués dans la configuration (option --tests-de-sens, lourde).
/// Aucun chiffre n'est jugé : la fiche donne des cas et des comptes, c'est Raphaël qui coche.
/// </summary>
public sealed class CommandeFicheDArret : ICommande
{
    public string Nom => "fiche-d-arret";
    public string Exemple => "./simu fiche-d-arret --graines 1-20 --hasard 5";
    public string Resume => "Range les cas à rejouer par ligne de la fiche d'arrêt et fait tourner les contrôles des lignes 12 à 14 (OK ou ÉCHEC).";

    private static readonly (int Ligne, string Titre, string[] Types)[] Lignes =
    {
        (1, "Gardien : il bouge, arrête certains tirs, en encaisse d'autres", new[] { "tir_cadre", "arret" }),
        (2, "Un tireur gêné tire moins bien qu'un tireur libre", new[] { "tir_presse", "tir_libre" }),
        (3, "Défense de la surface (obligatoire)", new[] { "attaque_surface" }),
        (4, "Penalty rare, sur faute nette", new[] { "penalty" }),
        (5, "Corners", new[] { "corner" }),
        (6, "Fautes sifflées sur de vrais contacts, coups francs", new[] { "faute", "coup_franc" }),
        (7, "Jaunes plus fréquents que rouges", new[] { "jaune", "rouge" }),
        (9, "Variété : centres, longs ballons, dribbles", new[] { "centre", "long_ballon", "dribble" }),
        (10, "Têtes : duel aérien lisible", new[] { "tete", "duel_aerien" }),
    };

    public int Executer(Contexte contexte, string[] arguments)
    {
        Arguments lus = Arguments.Lire(Nom, arguments, new[] { "--graines", "--lots", "--hasard", "--tirage", "--coeurs" }, new[] { "--tests-de-sens", "--sans-lots" });
        (long premiere, long derniere) = CommandeBalayage.LireGraines(lus.Valeur("--graines") ?? "1-20");
        string[] lots = lus.Drapeau("--sans-lots") ? Array.Empty<string>()
            : lus.Valeur("--lots") is { } l && l != "candidate" ? l.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries) : Interrupteurs.Candidate.ToArray();
        Configuration config = Configuration.De(lots);
        TextWriter sortie = contexte.Sortie;
        sortie.WriteLine($"Fiche d'arrêt, configuration « {config.Nom} », graines {premiere} à {derniere}.");

        // 1. Les cas : « ./simu cas » pour tous les types des lignes 1 à 10, tirage fixe (mêmes cas d'une session à l'autre).
        var types = Lignes.SelectMany(x => x.Types).Distinct().ToArray();
        var argsCas = new List<string> { "--types", string.Join(",", types), "--graines", $"{premiere}-{derniere}", "--hasard", lus.Valeur("--hasard") ?? "5", "--tirage", lus.Valeur("--tirage") ?? "1" };
        if (lus.Drapeau("--sans-lots")) argsCas.Add("--sans-lots"); else if (lus.Valeur("--lots") != null) { argsCas.Add("--lots"); argsCas.Add(lus.Valeur("--lots")!); }
        if (lus.Valeur("--coeurs") != null) { argsCas.Add("--coeurs"); argsCas.Add(lus.Valeur("--coeurs")!); }
        var tampon = new StringWriter();
        int code = new CommandeCas().Executer(new Contexte(contexte.Racine, tampon, contexte.Erreurs), argsCas.ToArray());
        if (code != 0) return code;
        string dossier = Path.Combine(contexte.Racine, "sorties", "cas", config.Nom.Length > 80 ? "config-" + Math.Abs(config.Nom.GetHashCode()) : config.Nom);
        var tous = Directory.GetFiles(dossier, "g*.tsv").SelectMany(f => File.ReadAllLines(f).Where(x => x.Length > 0).Select(UnCas.Lire)).ToList();
        var numerotes = File.ReadAllLines(Path.Combine(contexte.Racine, CommandeCas.FichierDeLaListe)).Where(x => x.Length > 0).Select(UnCas.Lire).ToList();
        int matchs = (int)(derniere - premiere + 1);
        // La ligne 13 : un match qui n'allait pas au bout aurait levé une erreur et son fichier de cas n'existerait pas.
        bool tousAuBout = Enumerable.Range(0, matchs).All(i => File.Exists(Path.Combine(dossier, $"g{premiere + i}.tsv")));

        var fiche = new List<string>
        {
            $"# Fiche d'arrêt du moteur : cas à rejouer ({config.Nom}, graines {premiere} à {derniere})", "",
            "Chaque cas se rejoue par `./simu rejouer --cas N` (la page s'ouvre 5 s avant l'événement). Les listes sont tirées au hasard avec un tirage fixe : les mêmes d'une session à l'autre. **Aucun chiffre ne coche une ligne : tu regardes les cas et tu coches.**", "",
        };
        foreach ((int ligne, string titre, string[] t) in Lignes)
        {
            fiche.Add($"## Ligne {ligne} : {titre}");
            foreach (string type in t)
            {
                int total = tous.Count(x => x.Type == type);
                var ces = numerotes.Select((c, i) => (c, n: i + 1)).Where(x => x.c.Type == type).ToList();
                fiche.Add($"- **{type}** : {total} cas sur {matchs} matchs ({Par(total, matchs, 2):0.00} par équipe et par match)" + (total < 5 ? " ⚠ moins de 5 cas" : ""));
                foreach (var (c, n) in ces) fiche.Add($"  - n° **{n}** : graine {c.Graine}, minute {c.Minute:0.0}, équipe {c.Equipe} n°{c.Joueur}, {c.Issue}{(c.Detail == "" ? "" : " — " + c.Detail)} → `./simu rejouer --cas {n}`");
            }
            fiche.Add("");
        }
        fiche.Add("## Ligne 8 (obligatoire) : une équipe nettement plus forte domine");
        fiche.Add("Se regarde sur le scénario de mesure « differencie » (équipe forte contre équipe faible), pas sur ces graines : `./simu lot --matchs 20 --differencie " + string.Join(" ", lots.Select(c => Interrupteurs.Trouver(c).Option).Where(o => o != "")) + "`.");
        fiche.Add("");
        fiche.Add("## Ligne 11 (obligatoire) : un match rejoué ressemble à un match");
        for (int i = 0; i < Math.Min(3, matchs); i++)
            fiche.Add($"- graine {premiere + i}, 15 minutes à regarder : `./simu rejouer --graine {premiere + i} --a 20:00 --lots {(lots.Length == 0 ? "" : Interrupteurs.Nom(lots) == "candidate" ? "candidate" : string.Join(",", lots))}`");
        fiche.Add("");

        // 2. Les contrôles automatiques : lignes 13, 14, puis 12.
        fiche.Add("## Contrôles automatiques");
        string ok13 = tousAuBout ? "OK" : "ÉCHEC";
        fiche.Add($"- **Ligne 13** (aucun match bloqué : {matchs} matchs sur {matchs} vont au bout) : **{ok13}**");
        (string ok14, string detail14) = ControleDeLaLigne14(contexte, config);
        fiche.Add($"- **Ligne 14** (même graine = même match ; jeu éteint = empreintes de référence) : **{ok14}** — {detail14}. Les tests automatiques se lancent par `./simu verifier`.");
        if (lus.Drapeau("--tests-de-sens"))
        {
            sortie.WriteLine("Ligne 12 : les tests de sens du lot ordinaire dans cette configuration (long : un match par graine de paquet)…");
            sortie.Flush();
            var lotOrdinaire = new StringWriter();
            var commandeLot = new CommandeLot(nom => { IMoteurDeMatch m = Moteurs.Trouver(nom, "fiche d'arrêt", Exemple); if (m is Jeu.Match.Agents.MoteurAgents a) Interrupteurs.Appliquer(a, config.Lots); return m; });
            commandeLot.Executer(new Contexte(contexte.Racine, lotOrdinaire, contexte.Erreurs), new[] { "--matchs", "10" });
            string[] sens = lotOrdinaire.ToString().Split('\n').Where(x => x.StartsWith("SOU-") || x.StartsWith("NSO-")).ToArray();
            int verts = sens.Count(x => x.TrimEnd().Contains("VERT"));
            fiche.Add($"- **Ligne 12** (les tests de sens sont tous verts) : **{(sens.Length > 0 && verts == sens.Length ? "OK" : "ÉCHEC")}** — {verts} verts sur {sens.Length}");
            foreach (string s in sens) fiche.Add("  - " + s.TrimEnd());
        }
        else fiche.Add("- **Ligne 12** (tests de sens, 14 tests) : non lancée ici (lourde : 13 scénarios × 10 matchs dans la configuration). Option `--tests-de-sens`.");

        string fichier = Path.Combine(contexte.Racine, "sorties", "fiche-d-arret", "fiche.md");
        Directory.CreateDirectory(Path.GetDirectoryName(fichier)!);
        File.WriteAllLines(fichier, fiche, new UTF8Encoding(false));
        foreach (string s in fiche) sortie.WriteLine(s);
        sortie.WriteLine($"Fiche écrite dans : sorties/fiche-d-arret/fiche.md");
        return Application.CodeReussite;
    }

    private static double Par(int total, int matchs, int equipes) => matchs == 0 ? 0 : (double)total / matchs / equipes;

    /// <summary>Ligne 14 : la graine 42 rejouée deux fois donne la même empreinte (configuration jouée), et le jeu éteint donne l'empreinte de référence.</summary>
    private static (string, string) ControleDeLaLigne14(Contexte contexte, Configuration config)
    {
        PreparationDuMatch prep = PreparationDuMatch.Preparer(contexte.Racine, "agents", "base", "./simu fiche-d-arret");
        var a = Partie.Jouer(prep, config, 42);
        var b = Partie.Jouer(prep, config, 42);
        var eteint = Partie.Jouer(prep, Configuration.De(Array.Empty<string>()), 42);
        const string Reference42 = "6adb.4c65.52ef";
        bool memeMatch = a.Erreur == null && a.Empreinte == b.Empreinte && a.Empreinte != "";
        bool eteintOk = eteint.Empreinte == Reference42;
        return (memeMatch && eteintOk ? "OK" : "ÉCHEC", $"graine 42 rejouée deux fois : {a.Empreinte} et {b.Empreinte} ({(memeMatch ? "identiques" : "DIFFÉRENTES")}) ; jeu éteint : {eteint.Empreinte} (référence {Reference42}, {(eteintOk ? "identique" : "DIFFÉRENTE")})");
    }
}
