using Jeu.Match.Contrat;

namespace Jeu.Commande.Commandes;

/// <summary>La commande « match » : joue un match par sa graine et écrit son journal.</summary>
public sealed class CommandeMatch : ICommande
{
    private const string OptionGraine = "--graine";
    private const string DrapeauSansPositions = "--sans-positions";

    /// <summary>
    /// Outil de mesure (2026-12-15) : écrire aussi, dans un fichier à part, les notes que le porteur donne à chaque option
    /// à chaque décision. Le journal et son empreinte restent les mêmes que sans l'option.
    /// </summary>
    public const string DrapeauNotesDuPorteur = "--notes-du-porteur";

    public string Nom => "match";
    public string Exemple => "./simu match --graine 42";
    public string Resume => "Joue un match et écrit son journal. Même graine, même empreinte.";

    /// <summary>Le nom du fichier du journal d'une graine, relatif au dossier jeu/. Le même pour toutes les commandes.</summary>
    public static string FichierDuJournal(long graine) => $"sorties/matchs/match-{graine}.journal.jsonl";

    public int Executer(Contexte contexte, string[] arguments)
    {
        Arguments lus = Arguments.Lire(Nom, arguments,
            new[] { OptionGraine, PreparationDuMatch.OptionMoteur, PreparationDuMatch.OptionScenario },
            new[] { DrapeauSansPositions, DrapeauNotesDuPorteur });
        long graine = lus.Graine(Nom);
        bool ecrireLesPositions = !lus.Drapeau(DrapeauSansPositions);
        bool notesDuPorteur = lus.Drapeau(DrapeauNotesDuPorteur);

        PreparationDuMatch preparation = PreparationDuMatch.Preparer(contexte, lus, Exemple);
        EntreeDuMatch entree = preparation.Entree(graine, ecrireLesPositions);
        var agentsNotes = preparation.Moteur as Jeu.Match.Agents.MoteurAgents;
        if (notesDuPorteur && agentsNotes == null)
            throw new ErreurDeCommande(
                $"L'option {DrapeauNotesDuPorteur} ne vaut que pour le moteur à agents : le moteur « {preparation.Moteur.Nom} » n'a pas de porteur qui note ses options.\n" +
                $"Exemple : {Exemple} {DrapeauNotesDuPorteur}");

        string relatif = FichierDuJournal(graine);
        string complet = Path.Combine(contexte.Racine, relatif.Replace('/', Path.DirectorySeparatorChar));
        Directory.CreateDirectory(Path.GetDirectoryName(complet)!);
        string relatifDesNotes = NotesDuPorteurEnFichier.Fichier(graine);

        Fin fin;
        long decisions = 0;
        NotesDuPorteurEnFichier? notes = notesDuPorteur
            ? new NotesDuPorteurEnFichier(Path.Combine(contexte.Racine, relatifDesNotes.Replace('/', Path.DirectorySeparatorChar)), graine, Path.GetFileName(relatif))
            : null;
        try
        {
            // Les notes passent par un observateur du moteur, hors du journal : le journal écrit est le même que sans elles.
            if (agentsNotes != null) agentsNotes.NotesDuPorteur = notes == null ? null : notes.Ecrire;
            using (var fichier = new FileStream(complet, FileMode.Create, FileAccess.Write))
            {
                fin = JournalDuMatch.Enregistrer(JournalDuMatch.Jouer(preparation.Moteur, entree), fichier, entree.Options);
            }
            if (notes != null)
            {
                notes.Terminer(fin.Empreinte);
                decisions = notes.Decisions;
            }
        }
        finally
        {
            if (agentsNotes != null) agentsNotes.NotesDuPorteur = null;
            notes?.Dispose();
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
        if (notesDuPorteur)
            sortie.WriteLine($"Notes du porteur écrites dans : {relatifDesNotes} ({decisions} décisions ; hors du journal, l'empreinte est la même que sans l'option).");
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
        // R106, R107 et R115 (2026-12-15) : compteurs comptés pendant le jeu par la Décision, hors du journal.
        if (preparation.Moteur is Jeu.Match.Agents.MoteurAgents moteurAgents && moteurAgents.CompteursDeLaCompensation is { } compensation)
        {
            sortie.WriteLine();
            foreach (string ligne in LignesDeLaCompensation(compensation, moteurAgents.CompteursDeLaDesignation))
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

    /// <summary>
    /// R106, R107 et R115 : les lignes du bloc de fin. Des signaux, jamais des cibles ; seul le test 23 de R115 a une valeur
    /// attendue (0 : un test de logique). R115 allumée (toujours dans le jeu) : six lignes sur la désignation du défenseur
    /// qui sort, à la place de celle des relais de R106 (R115 remplace le rang et le cas (e) de R106 : ces deux compteurs
    /// y restent à 0). R115 éteinte (tests seulement) : la ligne des relais de R106. Puis la ligne de R107.
    /// </summary>
    public static IReadOnlyList<string> LignesDeLaCompensation(Jeu.Match.Agents.Decision.CompteursDeLaCompensation c,
        Jeu.Match.Agents.Decision.CompteursDeLaDesignation? designation = null)
    {
        var lignes = new List<string>();
        if (designation is { AccesAuPointDeCadrage: true }) lignes.AddRange(LignesDeLaDesignation(designation));
        else lignes.Add($"Relais de compensation (R106, cas (e)) : {c.Relais} ; désignations où un joueur dépassé a cédé la place : {c.RangDecisif}");
        lignes.Add($"Retours de ligne en course (R107) : {c.JoueursPasDeRetourDeLigne} joueurs-pas ({Virgule((double)c.JoueursPasDeRetourDeLigne / Jeu.Match.Agents.MoteurAgents.PasParSeconde, "0.0")} s de course cumulées)");
        return lignes;
    }

    /// <summary>
    /// R115 : les compteurs (a) à (g) de la spécification, pour le match puis par équipe. Des signaux : la part des cadreurs
    /// dépassés doit baisser par rapport à la règle d'avant, mais aucune valeur n'est visée.
    /// </summary>
    public static IReadOnlyList<string> LignesDeLaDesignation(Jeu.Match.Agents.Decision.CompteursDeLaDesignation d)
    {
        static long M(long[] x) => Jeu.Match.Agents.Decision.CompteursDeLaDesignation.Match(x);
        static string Equipes(long[] x) => $"(A {x[0]}, B {x[1]})";
        long enCadrage = M(d.PasEnCadrage), depasses = M(d.CadreursDepasses), illogiques = M(d.PasIllogiques);
        string part = enCadrage == 0 ? "sans objet" : Virgule(100.0 * depasses / enCadrage, "0.0") + " %";
        return new[]
        {
            "Défenseur qui sort sur le porteur (R115) : des signaux, pas des cibles.",
            $"  Pas avec un défenseur désigné : {M(d.PasAvecUnDesigne)} {Equipes(d.PasAvecUnDesigne)} ; dont en cadrage : {enCadrage} {Equipes(d.PasEnCadrage)}",
            $"  Cadreurs dépassés (plus loin de leur but que le porteur, de plus de compensation.marge) : {depasses} sur {enCadrage} pas en cadrage ({part}) {Equipes(d.CadreursDepasses)} ; dont avec un autre défenseur non dépassé à {Virgule(Jeu.Match.Agents.Decision.CompteursDeLaDesignation.DistanceDeLaMesureDuCeo, "0")} m du ballon ou moins : {M(d.CadreursDepassesAvecUnAutreProche)} {Equipes(d.CadreursDepassesAvecUnAutreProche)}",
            $"  Désignations au rang 2 (faute de mieux) : {M(d.DesignationsAuRang2)} {Equipes(d.DesignationsAuRang2)} ; relais par le cas (e) relu : {M(d.RelaisDuCasE)} {Equipes(d.RelaisDuCasE)}",
            $"  Allers-retours (la place rendue à celui qui l'avait juste avant, même porteur) : {M(d.AllersRetours)} {Equipes(d.AllersRetours)}",
            $"  Pas où le désigné n'est pas de rang 1 alors qu'un autre l'est (test 23) : {illogiques}, attendu 0. {(illogiques == 0 ? "CORRECT" : "ANORMAL : donne cet écran au CEO")}",
        };
    }

    private static string Virgule(double x, string format) =>
        x.ToString(format, System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',');
}
