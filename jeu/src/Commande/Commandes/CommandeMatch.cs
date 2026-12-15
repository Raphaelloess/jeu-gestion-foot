using Jeu.Match.Contrat;

namespace Jeu.Commande.Commandes;

/// <summary>La commande « match » : joue un match par sa graine et écrit son journal.</summary>
public sealed class CommandeMatch : ICommande
{
    private const string OptionGraine = "--graine";
    private const string DrapeauSansPositions = "--sans-positions";

    public string Nom => "match";
    public string Exemple => "./simu match --graine 42";
    public string Resume => "Joue un match et écrit son journal. Même graine, même empreinte.";

    /// <summary>Le nom du fichier du journal d'une graine, relatif au dossier jeu/. Le même pour toutes les commandes.</summary>
    public static string FichierDuJournal(long graine) => $"sorties/matchs/match-{graine}.journal.jsonl";

    public int Executer(Contexte contexte, string[] arguments)
    {
        Arguments lus = Arguments.Lire(Nom, arguments,
            new[] { OptionGraine, PreparationDuMatch.OptionMoteur, PreparationDuMatch.OptionScenario },
            new[] { DrapeauSansPositions });
        long graine = lus.Graine(Nom);
        bool ecrireLesPositions = !lus.Drapeau(DrapeauSansPositions);

        PreparationDuMatch preparation = PreparationDuMatch.Preparer(contexte, lus, Exemple);
        EntreeDuMatch entree = preparation.Entree(graine, ecrireLesPositions);

        string relatif = FichierDuJournal(graine);
        string complet = Path.Combine(contexte.Racine, relatif.Replace('/', Path.DirectorySeparatorChar));
        Directory.CreateDirectory(Path.GetDirectoryName(complet)!);

        Fin fin;
        using (var fichier = new FileStream(complet, FileMode.Create, FileAccess.Write))
        {
            fin = JournalDuMatch.Enregistrer(JournalDuMatch.Jouer(preparation.Moteur, entree), fichier, entree.Options);
        }

        TextWriter sortie = contexte.Sortie;
        preparation.AfficherLeChoix(sortie);
        sortie.WriteLine($"Graine    : {graine}");
        sortie.WriteLine($"Équipes   : {entree.Equipes.A.Nom} (ronds) contre {entree.Equipes.B.Nom} (carrés)");
        sortie.WriteLine($"Match joué : {fin.Pas} pas simulés, {fin.Evenements} événements.");
        sortie.WriteLine($"Empreinte : {fin.Empreinte}");
        sortie.WriteLine($"Journal écrit dans : {relatif}");
        if (!ecrireLesPositions)
            sortie.WriteLine("Positions non écrites dans le fichier (option --sans-positions) : l'empreinte est la même qu'avec elles.");
        // Mesures P12 : lues dans le journal qu'on vient d'écrire (un signal, pas un verdict). R114 : dans la même lecture,
        // les duels au sol au pas d'une frappe du même porteur.
        var duelsEtFrappes = new Jeu.Mesures.DuelsAuPasDUneFrappe();
        using (var lecture = new StreamReader(complet, new System.Text.UTF8Encoding(false)))
        {
            sortie.WriteLine();
            IEnumerable<LigneDuJournal> lignes = LectureDuJournal.Lire(lecture).Select(l => { duelsEtFrappes.Lire(l); return l; });
            foreach (string ligne in Jeu.Lot.RenduDuLot.DefenseDesTirs(new[] { Jeu.Mesures.CalculDesMesures.Mesurer(lignes) }))
                sortie.WriteLine(ligne);
        }
        // R114 (point 102) : deux compteurs, sans ligne de journal (format à confirmer par le CTO). Seulement pour le
        // moteur à agents : le moteur factice n'a pas de duels.
        if (preparation.Moteur is Jeu.Match.Agents.MoteurAgents agents && agents.CompteursDesDuels is { } duels)
        {
            sortie.WriteLine();
            foreach (string ligne in LignesDesTaclesSansObjet(duels.TaclesSansObjet, duelsEtFrappes.AuPasDUneFrappe))
                sortie.WriteLine(ligne);
        }
        Sorties.AvertirSiTropLourd(contexte);
        return Application.CodeReussite;
    }

    /// <summary>
    /// R114 : les deux lignes du bloc de fin. Des signaux, jamais des cibles ; la seconde doit valoir 0 sur toute graine
    /// (test de logique : un tacle ne fait plus de duel quand le porteur frappe au même pas).
    /// </summary>
    public static IReadOnlyList<string> LignesDesTaclesSansObjet(long taclesSansObjet, int duelsAuPasDUneFrappe) => new[]
    {
        $"Tacles sans objet (ballon parti au même pas, R114) : {taclesSansObjet}",
        $"Duels au sol au pas d'une frappe du même porteur : {duelsAuPasDUneFrappe}, attendu 0. {(duelsAuPasDUneFrappe == 0 ? "CORRECT" : "ANORMAL : donne cet écran au CEO")}",
    };
}
