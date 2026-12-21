using Jeu.Donnees;
using Jeu.Match.Contrat;
using Jeu.Noyau;
using Jeu.Visionneuse;

namespace Jeu.Commande.Commandes;

/// <summary>
/// La commande « situation » : joue une situation de test (donnees/situations/) avec le moteur que la
/// situation nomme, écrit son journal dans sorties/situations/, en fabrique la page de la visionneuse à
/// partir de ce fichier, et l'ouvre. Même situation, même graine : même empreinte.
/// La commande relie les modules et rien de plus : la situation est lue par Données, jouée par le moteur.
/// </summary>
public sealed class CommandeSituation : ICommande
{
    private const string OptionGraine = "--graine";
    private const string DrapeauSansOuvrir = "--sans-ouvrir";

    private readonly Func<string, bool> _ouvrir;

    public CommandeSituation() : this(OuvertureDuNavigateur.Ouvrir) { }

    /// <summary>« ouvrir » reçoit le chemin de la page et dit s'il a pu l'ouvrir. Les tests en passent un faux.</summary>
    public CommandeSituation(Func<string, bool> ouvrir) => _ouvrir = ouvrir;

    public string Nom => "situation";
    public string Exemple => "./simu situation immobile --graine 1";
    public string Resume => "Joue une situation de test (moteur à agents) et la montre en pastilles dans le navigateur.";

    /// <summary>Les fichiers d'une situation jouée, relatifs au dossier jeu/.</summary>
    public static string FichierDuJournal(string nom, long graine) => $"sorties/situations/{nom}-{graine}.journal.jsonl";
    public static string FichierDeLaPage(string nom, long graine) => $"sorties/situations/{nom}-{graine}.html";

    public int Executer(Contexte contexte, string[] arguments)
    {
        // Le nom de la situation est le premier mot, avant les options.
        string? tape = arguments.Length > 0 && !arguments[0].StartsWith("--", StringComparison.Ordinal) ? arguments[0] : null;
        // Un nom de fichier de situation est en minuscules ; la spécification écrit « S01 ». Les deux se tapent.
        string? nom = tape?.ToLowerInvariant();
        string[] options = nom == null ? arguments : arguments.Skip(1).ToArray();
        var donnees = new DonneesDuJeu(contexte.Racine);
        IReadOnlyList<string> connues = donnees.Situations();
        // Sans situation écrite, aucun exemple : il échouerait lui aussi. Sinon, l'exemple nomme une situation qui existe.
        string liste = connues.Count == 0
            ? "Aucune situation n'est encore écrite dans " + DonneesDuJeu.DossierDesSituations + "/ : les situations arrivent avec le moteur à agents."
            : "Situations écrites : " + string.Join(", ", connues) + ".\nExemple : ./simu situation " + connues[0] + " --graine 1";

        if (nom == null)
            throw new ErreurDeCommande("Il manque le nom de la situation.\n" + liste);
        // Le nom d'abord : les exemples des messages qui suivent nomment alors une situation qui existe.
        if (!DonneesDuJeu.EstUnNomSimple(nom) || !connues.Contains(nom))
            throw new ErreurDeCommande($"Situation inconnue : « {tape} ».\n" + liste);
        Arguments lus = Arguments.Lire(Nom, options, new[] { OptionGraine }, new[] { DrapeauSansOuvrir, CommandeMatch.DrapeauNotesDuPorteur }, exemple: $"./simu {Nom} {nom} --graine 1");
        long graine = lus.Graine(Nom, exemple: $"./simu {Nom} {nom} --graine 1");

        // Lecture stricte : un fichier abîmé est annoncé ici, avec son fichier et sa ligne.
        SituationLue situation = donnees.LireSituation(nom);
        IMoteurDeMatch moteur = Moteurs.Trouver(situation.Moteur, $"écrit dans la situation {nom}", Exemple);
        EntreeDuMatch entree = Entree(donnees, moteur, situation, graine);

        string relatifJournal = FichierDuJournal(nom, graine);
        string journal = Complet(contexte, relatifJournal);
        string relatifPage = FichierDeLaPage(nom, graine);
        string page = Complet(contexte, relatifPage);
        Directory.CreateDirectory(Path.GetDirectoryName(journal)!);

        // Le journal s'écrit à côté et ne prend sa place qu'une fois complet : un match arrêté ne laisse rien de faux.
        string enCours = journal + ".en-cours";
        Fin fin;
        // Les notes du porteur (option --notes-du-porteur) : un observateur du moteur à agents, hors du journal.
        var notes = new List<Jeu.Match.Agents.Decision.DecisionNotee>();
        bool notesDuPorteur = lus.Drapeau(CommandeMatch.DrapeauNotesDuPorteur);
        var agents = moteur as Jeu.Match.Agents.MoteurAgents;
        if (notesDuPorteur && agents == null)
            throw new ErreurDeCommande(
                $"L'option {CommandeMatch.DrapeauNotesDuPorteur} ne vaut que pour le moteur à agents : le moteur « {moteur.Nom} » n'a pas de porteur qui note ses options.\n" +
                $"Exemple : ./simu {Nom} {nom} --graine 1");
        try
        {
            if (agents != null) agents.NotesDuPorteur = notesDuPorteur ? notes.Add : null;
            using var fichier = new FileStream(enCours, FileMode.Create, FileAccess.Write);
            fin = JournalDuMatch.Enregistrer(JournalDuMatch.Jouer(moteur, entree), fichier, entree.Options);
        }
        catch
        {
            File.Delete(enCours);
            throw;
        }
        finally
        {
            if (agents != null) agents.NotesDuPorteur = null;
        }
        File.Move(enCours, journal, overwrite: true);

        // La page se fabrique à partir du fichier du journal, jamais à partir du match en mémoire.
        FabriqueDePage.Fabriquer(journal, page);

        TextWriter sortie = contexte.Sortie;
        sortie.WriteLine($"Moteur    : {($"{moteur.Nom}, version {moteur.Version}").PadRight(24)}(écrit dans la situation)");
        sortie.WriteLine($"Situation : {nom.PadRight(24)}({situation.Fichier})");
        sortie.WriteLine($"Ce qu'elle montre : {situation.Description}");
        sortie.WriteLine($"Graine    : {graine}");
        sortie.WriteLine($"Équipes   : {entree.Equipes.A.Nom} (ronds) contre {entree.Equipes.B.Nom} (carrés)");
        sortie.WriteLine($"Situation jouée : {fin.Pas} pas simulés, {fin.Evenements} événements.");
        sortie.WriteLine($"Empreinte : {fin.Empreinte}");
        sortie.WriteLine($"Journal écrit dans : {relatifJournal}");
        sortie.WriteLine($"Page écrite dans : {relatifPage}");
        if (notesDuPorteur)
        {
            sortie.WriteLine();
            sortie.WriteLine($"Notes du porteur ({notes.Count} décisions ; hors du journal, l'empreinte est la même que sans l'option) :");
            foreach (Jeu.Match.Agents.Decision.DecisionNotee d in notes)
                foreach (string ligne in NotesDuPorteurEnFichier.EnClair(d))
                    sortie.WriteLine(ligne);
            sortie.WriteLine();
        }
        if (lus.Drapeau(DrapeauSansOuvrir))
        {
            sortie.WriteLine($"Page non ouverte (option {DrapeauSansOuvrir}). Pour la voir, double-clique sur ce fichier :");
            sortie.WriteLine(page);
        }
        else if (_ouvrir(page))
        {
            sortie.WriteLine("Ouverture dans le navigateur…");
        }
        else
        {
            sortie.WriteLine("Le navigateur n'a pas pu être ouvert depuis ici. Ouvre la page à la main : double-clique sur ce fichier :");
            sortie.WriteLine(page);
        }
        Sorties.AvertirSiTropLourd(contexte);
        return Application.CodeReussite;
    }

    /// <summary>
    /// L'entrée d'une situation : les équipes, les tactiques et les réglages lus par Données comme pour
    /// un match ; le terrain de la situation ; et le départ qu'elle impose. Au départ s'ajoute, sous
    /// « situation », ce que l'en-tête du journal doit nommer : le nom, l'empreinte du fichier, l'affichage.
    /// </summary>
    public static EntreeDuMatch Entree(DonneesDuJeu donnees, IMoteurDeMatch moteur, SituationLue situation, long graine)
    {
        ReglagesLus reglages = donnees.LireReglages(moteur.Nom, moteur.ReglagesDemandes);
        // Les valeurs que la situation change (clé facultative « reglages ») remplacent celles du fichier de réglages.
        var valeurs = reglages.Valeurs.Select(v => new KeyValuePair<string, double>(v.Nom, v.Valeur)).ToList();
        foreach (KeyValuePair<string, double> change in situation.ReglagesChanges)
        {
            int rang = valeurs.FindIndex(v => v.Key == change.Key);
            if (rang < 0)
                throw new ErreurDeDonnees(
                    $"Valeur de réglage inconnue dans {situation.Fichier} : « {LectureDesSituations.CleDesReglages} → {change.Key} ».\n" +
                    $"Le moteur « {moteur.Nom} » ne connaît que les noms de {reglages.Fichier}. Corrige le nom ou retire la ligne, puis relance.");
            valeurs[rang] = change;
        }
        string[] clesTactiques = moteur.ReglagesTactiquesLus.Concat(moteur.ReglagesTactiquesConnusNonLus).ToArray();

        EquipeDuMatch Equipe(string fichierEquipe, string fichierTactique)
        {
            EquipeLue e = donnees.LireEquipe(moteur.Nom, fichierEquipe);
            TactiqueLue t = donnees.LireTactique(moteur.Nom, fichierTactique, clesTactiques);
            return new EquipeDuMatch(e.Nom, e.Joueurs.Select(j => new JoueurDuMatch(j.Numero, j.Qualites)).ToArray(), t.Reglages, e.Composition);
        }

        Valeur nomme = Valeur.Objet(new[]
        {
            new Champ("nom", Valeur.De(situation.Nom)),
            new Champ("empreinte", Valeur.De(situation.Empreinte)),
            new Champ("affichage", situation.Affichage),
        });
        Valeur depart = Valeur.Objet(situation.Depart.Champs.Append(new Champ("situation", nomme)));

        return new EntreeDuMatch(
            graine,
            new EquipesDuMatch(Equipe(situation.EquipeA, situation.TactiqueA), Equipe(situation.EquipeB, situation.TactiqueB)),
            new ConditionsDuMatch(new Terrain(situation.LongueurDuTerrainCm, situation.LargeurDuTerrainCm), Valeur.ObjetVide),
            new ReglagesDuMoteur(valeurs),
            Array.Empty<Valeur>(),
            // La visionneuse a besoin des positions : une situation les écrit toujours.
            new OptionsDuMatch(EcrireLesPositions: true),
            depart);
    }

    private static string Complet(Contexte contexte, string relatif) =>
        Path.Combine(contexte.Racine, relatif.Replace('/', Path.DirectorySeparatorChar));
}
