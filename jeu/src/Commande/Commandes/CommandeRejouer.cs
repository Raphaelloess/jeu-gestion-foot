using Jeu.Match.Contrat;
using Jeu.Noyau;
using Jeu.Visionneuse;

namespace Jeu.Commande.Commandes;

/// <summary>
/// La commande « rejouer » : rejoue un match par sa graine, compare au journal déjà enregistré s'il y
/// en a un, écrit le journal, fabrique la page de la visionneuse à partir de ce fichier, et l'ouvre.
/// </summary>
public sealed class CommandeRejouer : ICommande
{
    private const string OptionGraine = "--graine";
    public const string DrapeauSansOuvrir = "--sans-ouvrir";

    /// <summary>Le début de toute ligne de trame, tel que l'unique écrivain du journal l'écrit.</summary>
    private const string DebutDUneTrame = "{\"type\":\"trame\",";

    private readonly Func<string, bool> _ouvrir;

    public CommandeRejouer() : this(OuvertureDuNavigateur.Ouvrir) { }

    /// <summary>« ouvrir » reçoit le chemin de la page et dit s'il a pu l'ouvrir. Les tests en passent un faux.</summary>
    public CommandeRejouer(Func<string, bool> ouvrir) => _ouvrir = ouvrir;

    public string Nom => "rejouer";
    public string Exemple => "./simu rejouer --graine 42";
    public string Resume => "Rejoue un match par sa graine et le montre en pastilles dans le navigateur.";

    /// <summary>Le nom du fichier de la page d'une graine, relatif au dossier jeu/.</summary>
    public static string FichierDeLaPage(long graine) => $"sorties/matchs/match-{graine}.html";

    /// <summary>Où l'ancien journal est mis de côté quand le rejeu ne lui est pas identique : c'est la pièce à montrer.</summary>
    public static string FichierDeLAncienJournal(long graine) => $"sorties/matchs/match-{graine}.journal.ancien.jsonl";

    public int Executer(Contexte contexte, string[] arguments)
    {
        Arguments lus = Arguments.Lire(Nom, arguments,
            new[] { OptionGraine, PreparationDuMatch.OptionMoteur, PreparationDuMatch.OptionScenario },
            new[] { DrapeauSansOuvrir });
        long graine = lus.Graine(Nom);
        PreparationDuMatch preparation = PreparationDuMatch.Preparer(contexte, lus, Exemple);
        // La visionneuse a besoin des positions : rejouer les écrit toujours.
        EntreeDuMatch entree = preparation.Entree(graine, ecrireLesPositions: true);

        string relatifJournal = CommandeMatch.FichierDuJournal(graine);
        string journal = Complet(contexte, relatifJournal);
        string relatifPage = FichierDeLaPage(graine);
        string page = Complet(contexte, relatifPage);
        Directory.CreateDirectory(Path.GetDirectoryName(journal)!);

        // 1. Ce qui est déjà enregistré pour cette graine, lu AVANT de rejouer.
        ContenuDUnJournal? ancien = File.Exists(journal) ? ContenuDUnJournal.DuFichier(journal) : null;

        // 2. Le match est rejoué. Le nouveau journal s'écrit à côté, pour ne remplacer l'ancien qu'une fois complet.
        string enCours = journal + ".en-cours";
        var nouveau = new ContenuDUnJournal();
        Fin fin;
        using (var fichier = new FileStream(enCours, FileMode.Create, FileAccess.Write))
        {
            fin = JournalDuMatch.Enregistrer(
                Observer(JournalDuMatch.Jouer(preparation.Moteur, entree), nouveau), fichier, entree.Options);
        }

        // 3. Le verdict : trois cas, et jamais « NON » quand ce n'est pas le même match.
        Verdict verdict = Comparer(ancien, nouveau, out string detail);
        string relatifAncien = FichierDeLAncienJournal(graine);
        if (verdict == Verdict.Different) File.Move(journal, Complet(contexte, relatifAncien), overwrite: true);
        File.Move(enCours, journal, overwrite: true);

        // 4. La page se fabrique à partir du fichier du journal, jamais à partir du match en mémoire.
        FabriqueDePage.Fabriquer(journal, page);

        TextWriter sortie = contexte.Sortie;
        preparation.AfficherLeChoix(sortie);
        sortie.WriteLine($"Match rejoué à partir de la graine {graine}.");
        switch (verdict)
        {
            case Verdict.Identique:
                sortie.WriteLine("Identique au journal enregistré : OUI");
                if (detail.Length > 0) sortie.WriteLine(detail);
                sortie.WriteLine($"Empreinte : {fin.Empreinte}");
                break;
            case Verdict.Different:
                sortie.WriteLine("Identique au journal enregistré : NON");
                sortie.WriteLine(detail);
                sortie.WriteLine($"Empreinte du match rejoué : {fin.Empreinte}");
                sortie.WriteLine("Le même moteur, les mêmes réglages et la même graine doivent donner le même match : copie ces lignes et donne-les au CEO.");
                sortie.WriteLine($"L'ancien journal est gardé dans : {relatifAncien}");
                sortie.WriteLine($"Le nouveau journal est écrit dans : {relatifJournal}");
                break;
            case Verdict.PasLeMemeMatch:
                sortie.WriteLine("Le journal enregistré pour cette graine vient d'un autre moteur ou d'autres réglages : ce n'est pas le même match, rien à comparer.");
                sortie.WriteLine(detail);
                sortie.WriteLine($"Le match vient d'être joué. Journal écrit dans : {relatifJournal} (il remplace l'ancien)");
                sortie.WriteLine($"Empreinte : {fin.Empreinte}");
                break;
            case Verdict.AncienIllisible:
                sortie.WriteLine("Un journal est enregistré pour cette graine, mais il est inutilisable : rien à comparer.");
                sortie.WriteLine(detail);
                sortie.WriteLine($"Le match vient d'être joué. Journal écrit dans : {relatifJournal} (il remplace l'ancien)");
                sortie.WriteLine($"Empreinte : {fin.Empreinte}");
                break;
            default:
                sortie.WriteLine("Aucun journal enregistré pour cette graine : rien à comparer.");
                sortie.WriteLine($"Le match vient d'être joué. Journal écrit dans : {relatifJournal}");
                sortie.WriteLine($"Empreinte : {fin.Empreinte}");
                break;
        }
        sortie.WriteLine($"Page écrite dans : {relatifPage}");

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
        // Un rejeu qui n'est pas identique est un échec de la chaîne : le code de sortie le dit aussi.
        return verdict == Verdict.Different ? Application.CodeErreur : Application.CodeReussite;
    }

    private static string Complet(Contexte contexte, string relatif) =>
        Path.Combine(contexte.Racine, relatif.Replace('/', Path.DirectorySeparatorChar));

    private enum Verdict { RienAComparer, AncienIllisible, PasLeMemeMatch, Identique, Different }

    private static IEnumerable<LigneEcrite> Observer(IEnumerable<LigneEcrite> journal, ContenuDUnJournal contenu)
    {
        foreach (LigneEcrite ligne in journal)
        {
            contenu.Recevoir(ligne.Texte);
            yield return ligne;
        }
    }

    private static Verdict Comparer(ContenuDUnJournal? ancien, ContenuDUnJournal nouveau, out string detail)
    {
        detail = "";
        nouveau.Terminer();
        if (ancien == null) return Verdict.RienAComparer;

        Entete? enteteAncien;
        try { enteteAncien = LectureDuJournal.LireLigne(ancien.PremiereLigne ?? "", 1) as Entete; }
        catch (JournalIllisible e)
        {
            detail = "Raison : " + e.Message;
            return Verdict.AncienIllisible;
        }
        if (enteteAncien == null)
        {
            detail = "Raison : sa première ligne n'est pas un en-tête de journal.";
            return Verdict.AncienIllisible;
        }

        // L'en-tête porte le moteur, sa version, la graine, le terrain, les équipes et les empreintes des
        // réglages, des équipes, des tactiques et des conditions. S'il diffère, ce n'est pas le même match.
        if (ancien.PremiereLigne != nouveau.PremiereLigne)
        {
            var enteteNouveau = (Entete)LectureDuJournal.LireLigne(nouveau.PremiereLigne!, 1)!;
            detail = "Ce qui diffère : " + string.Join(" ; ", Differences(enteteAncien, enteteNouveau)) + ".";
            return Verdict.PasLeMemeMatch;
        }

        Fin? finAncien = null;
        try { finAncien = LectureDuJournal.LireLigne(ancien.DerniereLigne ?? "", ancien.Lignes) as Fin; }
        catch (JournalIllisible) { }
        if (finAncien == null)
        {
            detail = "Raison : il n'a pas de ligne de fin (fichier coupé).";
            return Verdict.AncienIllisible;
        }

        // Identique : les mêmes événements et la même ligne de fin, dans le même ordre, et les mêmes
        // trames quand le journal enregistré en contient (un journal écrit sans positions n'en a pas).
        bool memesEvenements = ancien.EmpreinteHorsTrames == nouveau.EmpreinteHorsTrames;
        bool sansPositions = ancien.Trames == 0;
        bool memesTrames = sansPositions || (ancien.Trames == nouveau.Trames && ancien.EmpreinteDesTrames == nouveau.EmpreinteDesTrames);
        if (memesEvenements && memesTrames)
        {
            if (sansPositions && nouveau.Trames > 0)
                detail = "(Le journal enregistré n'avait pas les positions : la comparaison porte sur les événements et sur l'empreinte du match.)";
            return Verdict.Identique;
        }
        detail = $"Empreinte écrite à la fin du journal enregistré : {finAncien.Empreinte}";
        return Verdict.Different;
    }

    private static IEnumerable<string> Differences(Entete ancien, Entete nouveau)
    {
        var trouvees = new List<string>();
        if (ancien.Moteur != nouveau.Moteur)
            trouvees.Add($"le moteur (enregistré : {ancien.Moteur.Nom}, version {ancien.Moteur.Version} ; aujourd'hui : {nouveau.Moteur.Nom}, version {nouveau.Moteur.Version})");
        if (ancien.Graine != nouveau.Graine)
            trouvees.Add($"la graine (enregistrée : {ancien.Graine})");
        if (ancien.Empreintes.Reglages != nouveau.Empreintes.Reglages)
            trouvees.Add($"les réglages du moteur (empreinte enregistrée : {ancien.Empreintes.Reglages} ; aujourd'hui : {nouveau.Empreintes.Reglages})");
        if (ancien.Empreintes.Equipes != nouveau.Empreintes.Equipes)
            trouvees.Add("les équipes");
        if (ancien.Empreintes.Tactiques != nouveau.Empreintes.Tactiques)
            trouvees.Add("les tactiques");
        if (ancien.Empreintes.Conditions != nouveau.Empreintes.Conditions)
            trouvees.Add("les conditions du match (terrain compris)");
        if (trouvees.Count == 0) trouvees.Add("l'en-tête du journal (un champ autre que le moteur, les réglages, les équipes, les tactiques et les conditions)");
        return trouvees;
    }

    /// <summary>
    /// Ce qu'on retient d'un journal pour le comparer à un autre sans garder ses dizaines de mégaoctets :
    /// sa première et sa dernière ligne, et deux empreintes, celle de ses trames et celle du reste.
    /// </summary>
    private sealed class ContenuDUnJournal
    {
        private readonly CalculDEmpreinte _trames = new();
        private readonly CalculDEmpreinte _horsTrames = new();
        private bool _termine;

        public string? PremiereLigne { get; private set; }
        public string? DerniereLigne { get; private set; }
        public long Lignes { get; private set; }
        public long Trames { get; private set; }
        public string EmpreinteDesTrames { get; private set; } = "";
        public string EmpreinteHorsTrames { get; private set; } = "";

        public static ContenuDUnJournal DuFichier(string chemin)
        {
            var contenu = new ContenuDUnJournal();
            using var lecteur = new StreamReader(chemin, new System.Text.UTF8Encoding(false));
            string? ligne;
            while ((ligne = lecteur.ReadLine()) != null)
                if (ligne.Length > 0) contenu.Recevoir(ligne);
            contenu.Terminer();
            return contenu;
        }

        public void Recevoir(string ligne)
        {
            Lignes++;
            DerniereLigne = ligne;
            if (PremiereLigne == null)
            {
                PremiereLigne = ligne;
                return;
            }
            if (ligne.StartsWith(DebutDUneTrame, StringComparison.Ordinal))
            {
                Trames++;
                _trames.AjouterLigne(ligne);
            }
            else
            {
                _horsTrames.AjouterLigne(ligne);
            }
        }

        public void Terminer()
        {
            if (_termine) return;
            _termine = true;
            EmpreinteDesTrames = _trames.Terminer();
            EmpreinteHorsTrames = _horsTrames.Terminer();
            _trames.Dispose();
            _horsTrames.Dispose();
        }
    }
}
