using System.Text;
using Jeu.Commande.Balayage;
using Jeu.Match.Contrat;

namespace Jeu.Commande.Commandes;

/// <summary>
/// « ./simu cas » : l'outil « choisir les cas » (demande de Raphaël du 2026-12-23, spec specs/moteur-de-match/outil-choisir-les-cas.md).
/// Il joue les graines demandées dans la configuration demandée (la candidate par défaut), range chaque événement du journal dans
/// un type de cas (tir cadré, penalty, corner, rouge, centre…), et affiche une liste NUMÉROTÉE. On rejoue ensuite un cas :
/// « ./simu rejouer --cas N », qui ouvre la page du match 5 secondes avant l'événement. Les cas d'une graine sont gardés dans
/// sorties/cas/ : un match déjà joué n'est pas rejoué. Aucune règle du moteur n'est touchée.
/// </summary>
public sealed class CommandeCas : ICommande
{
    public const string FichierDeLaListe = "sorties/cas/liste.tsv";
    public string Nom => "cas";
    public string Exemple => "./simu cas --types tir_cadre,penalty --graines 1-20 --hasard 5";
    public string Resume => "Liste numérotée de cas du journal (tir cadré, penalty, corner, rouge…) à rejouer avec « rejouer --cas N ».";

    public int Executer(Contexte contexte, string[] arguments)
    {
        Arguments lus = Arguments.Lire(Nom, arguments, new[] { "--types", "--graines", "--lots", "--hasard", "--tirage", "--coeurs" }, new[] { "--liste-des-types", "--sans-lots" });
        TextWriter sortie = contexte.Sortie;
        if (lus.Drapeau("--liste-des-types"))
        {
            foreach ((string t, string d) in ExtractionDesCas.Types) sortie.WriteLine($"  {t,-16} {d}");
            return Application.CodeReussite;
        }
        string[] types = (lus.Valeur("--types") ?? string.Join(",", ExtractionDesCas.Types.Select(t => t.Type))).Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        foreach (string t in types)
            if (!ExtractionDesCas.Types.Any(x => x.Type == t))
                throw new ErreurDeCommande($"Type de cas inconnu : « {t} ». Types possibles : {string.Join(", ", ExtractionDesCas.Types.Select(x => x.Type))}.\nLa liste avec leur définition : ./simu cas --liste-des-types");
        (long premiere, long derniere) = CommandeBalayage.LireGraines(lus.Valeur("--graines") ?? "1-20");
        string[] lots = lus.Drapeau("--sans-lots") ? Array.Empty<string>()
            : lus.Valeur("--lots") is { } l && l != "candidate" ? l.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries) : Interrupteurs.Candidate.ToArray();
        Configuration config = Configuration.De(lots);
        PreparationDuMatch prep = PreparationDuMatch.Preparer(contexte.Racine, "agents", "base", Exemple);
        string dossier = Path.Combine(contexte.Racine, "sorties", "cas", config.Nom.Length > 80 ? "config-" + Math.Abs(config.Nom.GetHashCode()) : config.Nom);
        Directory.CreateDirectory(dossier);

        long[] graines = Enumerable.Range(0, (int)(derniere - premiere + 1)).Select(i => premiere + i).ToArray();
        var parGraine = new Dictionary<long, List<UnCas>>();
        var aJouer = graines.Where(g => !File.Exists(Path.Combine(dossier, $"g{g}.tsv"))).ToArray();
        if (aJouer.Length > 0)
        {
            sortie.WriteLine($"Configuration « {config.Nom} » : {aJouer.Length} match(s) à jouer sur {graines.Length} (les autres sont déjà gardés dans {Path.GetRelativePath(contexte.Racine, dossier)}).");
            sortie.Flush();
            int coeurs = int.TryParse(lus.Valeur("--coeurs"), out int c) ? c : Environment.ProcessorCount;
            int finis = 0;
            Parallel.ForEach(aJouer, new ParallelOptions { MaxDegreeOfParallelism = coeurs }, g =>
            {
                List<UnCas> cas = JouerEtExtraire(prep, config, g);
                File.WriteAllLines(Path.Combine(dossier, $"g{g}.tsv"), cas.Select(x => x.Ligne()), new UTF8Encoding(false));
                int n = Interlocked.Increment(ref finis);
                lock (sortie) { sortie.WriteLine($"  graine {g} jouée : {cas.Count} cas ({n}/{aJouer.Length})"); sortie.Flush(); }
            });
        }
        foreach (long g in graines) parGraine[g] = File.ReadAllLines(Path.Combine(dossier, $"g{g}.tsv")).Where(x => x.Length > 0).Select(UnCas.Lire).ToList();

        int hasard = int.TryParse(lus.Valeur("--hasard"), out int h) ? h : 0;
        int tirage = int.TryParse(lus.Valeur("--tirage"), out int tg) ? tg : 1;
        var choisis = new List<UnCas>();
        sortie.WriteLine();
        foreach (string type in types)
        {
            List<UnCas> tous = graines.SelectMany(g => parGraine[g]).Where(x => x.Type == type).OrderBy(x => x.Graine).ThenBy(x => x.Pas).ToList();
            List<UnCas> pris = tous;
            if (hasard > 0 && tous.Count > hasard)
            {
                // Tirage fixe : le même choix d'une session à l'autre (graine du tirage = --tirage, mêlée au nom du type).
                var rng = new Random(tirage * 7919 + type.Aggregate(17, (a, ch) => a * 31 + ch));
                pris = tous.OrderBy(_ => rng.Next()).Take(hasard).OrderBy(x => x.Graine).ThenBy(x => x.Pas).ToList();
            }
            sortie.WriteLine($"{type} : {tous.Count} cas sur {graines.Length} graines" + (tous.Count < 5 ? "  ⚠ moins de 5 cas : le type ne se vérifie pas sur ces graines" : "") + (pris.Count < tous.Count ? $" ; {pris.Count} tirés au hasard (tirage {tirage})" : ""));
            foreach (UnCas x in pris)
            {
                choisis.Add(x);
                sortie.WriteLine($"  {choisis.Count,4}. graine {x.Graine}, minute {x.Minute:0.0} (pas {x.Pas}), équipe {x.Equipe} n°{x.Joueur}, {x.Issue}{(x.Detail == "" ? "" : " — " + x.Detail)}");
            }
        }
        string liste = Path.Combine(contexte.Racine, FichierDeLaListe.Replace('/', Path.DirectorySeparatorChar));
        Directory.CreateDirectory(Path.GetDirectoryName(liste)!);
        File.WriteAllLines(liste, choisis.Select(x => x.Ligne()), new UTF8Encoding(false));
        sortie.WriteLine();
        sortie.WriteLine($"{choisis.Count} cas numérotés, gardés dans {FichierDeLaListe}. Pour en rejouer un : ./simu rejouer --cas <numéro>");
        return Application.CodeReussite;
    }

    public static List<UnCas> JouerEtExtraire(PreparationDuMatch prep, Configuration config, long graine)
    {
        IMoteurDeMatch moteur = Moteurs.Trouver(Jeu.Match.Agents.MoteurAgents.NomDuMoteur, "choisir les cas", "./simu cas");
        if (moteur is Jeu.Match.Agents.MoteurAgents agents) Interrupteurs.Appliquer(agents, config.Lots);
        EntreeDuMatch entree = prep.Entree(graine, ecrireLesPositions: true);
        return ExtractionDesCas.Extraire(JournalDuMatch.Jouer(moteur, entree).Select(l => l.Ligne), config.Nom, graine,
            prep.Conditions.Terrain.LongueurCm / 100.0, prep.Conditions.Terrain.LargeurCm / 100.0).ToList();
    }
}
