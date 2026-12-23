using Jeu.Match.Contrat;
using Jeu.Noyau;
using Jeu.Commande.Balayage;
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

    public const string OptionCas = "--cas", OptionPas = "--pas", OptionA = "--a", OptionLots = "--lots", DrapeauCandidate = "--candidate";

    public int Executer(Contexte contexte, string[] arguments)
    {
        // Outil « choisir les cas » : --cas N (un cas de la dernière liste de « ./simu cas »), --a MM:SS ou --pas N (la page s'ouvre
        // cinq secondes avant), --candidate ou --lots a,b,c (les lots du moteur, par la liste unique des interrupteurs).
        (string[] arguments2, ChoixDeLaPage choix) = ChoixDeLaPage.Lire(contexte, arguments);
        arguments = arguments2;
        Arguments lus = Arguments.Lire(Nom, arguments,
            new[] { OptionGraine, PreparationDuMatch.OptionMoteur, PreparationDuMatch.OptionScenario },
            new[] { DrapeauSansOuvrir, CommandeMatch.DrapeauAvecFermetureDesLignes, CommandeMatch.DrapeauAvecSortirOuTenir, CommandeMatch.DrapeauAvecPressingSurLaPasse, CommandeMatch.DrapeauAvecTirEtGardien, CommandeMatch.DrapeauAvecValeurDuJeu, CommandeMatch.DrapeauAvecDefenseCollective, CommandeMatch.DrapeauAvecCorrectionsDuDiagnostic, CommandeMatch.DrapeauAvecSortieGardee, CommandeMatch.DrapeauAvecValeurDeLaPossession, CommandeMatch.DrapeauAvecContactsEtDuels, CommandeMatch.DrapeauAvecJeuOuvert, CommandeMatch.DrapeauAvecLot12, CommandeMatch.DrapeauAvecLot13, CommandeMatch.DrapeauAvecLot14, CommandeMatch.DrapeauAvecLot14b, CommandeMatch.DrapeauAvecLot15 });
        bool avecPressing = lus.Drapeau(CommandeMatch.DrapeauAvecPressingSurLaPasse);
        bool avecTirEtGardien = lus.Drapeau(CommandeMatch.DrapeauAvecTirEtGardien);
        bool avecValeurDuJeu = lus.Drapeau(CommandeMatch.DrapeauAvecValeurDuJeu);
        bool avecDefenseCollective = lus.Drapeau(CommandeMatch.DrapeauAvecDefenseCollective);
        bool avecCorrections = lus.Drapeau(CommandeMatch.DrapeauAvecCorrectionsDuDiagnostic);
        bool avecSortieGardee = lus.Drapeau(CommandeMatch.DrapeauAvecSortieGardee);
        bool avecValeurDeLaPossession = lus.Drapeau(CommandeMatch.DrapeauAvecValeurDeLaPossession);
        bool avecContactsEtDuels = lus.Drapeau(CommandeMatch.DrapeauAvecContactsEtDuels);
        bool avecJeuOuvert = lus.Drapeau(CommandeMatch.DrapeauAvecJeuOuvert);
        bool avecLot12 = lus.Drapeau(CommandeMatch.DrapeauAvecLot12);
        bool avecLot13 = lus.Drapeau(CommandeMatch.DrapeauAvecLot13);
        bool avecLot14 = lus.Drapeau(CommandeMatch.DrapeauAvecLot14);
        bool avecLot14b = lus.Drapeau(CommandeMatch.DrapeauAvecLot14b);
        bool avecLot15 = lus.Drapeau(CommandeMatch.DrapeauAvecLot15);
        // Le lot 14b avant tout : son refus donne la commande entière, les onze options d'un coup.
        CommandeMatch.ExigerCeQueLeLot15Exige(avecLot15, avecPressing, avecTirEtGardien, avecValeurDuJeu, avecDefenseCollective, avecCorrections, avecValeurDeLaPossession, avecContactsEtDuels, avecJeuOuvert, avecLot12, avecLot13, avecLot14, avecLot14b, Exemple);
        CommandeMatch.ExigerCeQueLeLot14bExige(avecLot14b, avecPressing, avecTirEtGardien, avecValeurDuJeu, avecDefenseCollective, avecCorrections, avecValeurDeLaPossession, avecContactsEtDuels, avecJeuOuvert, avecLot12, avecLot13, avecLot14, Exemple);
        // Puis le lot 14 : son refus donne la commande entière, les dix options d'un coup.
        CommandeMatch.ExigerCeQueLeLot14Exige(avecLot14, avecPressing, avecTirEtGardien, avecValeurDuJeu, avecDefenseCollective, avecCorrections, avecValeurDeLaPossession, avecContactsEtDuels, avecJeuOuvert, avecLot12, avecLot13, Exemple);
        // Puis le lot 13 : son refus donne la commande entière, les neuf options d'un coup.
        CommandeMatch.ExigerCeQueLeLot13Exige(avecLot13, avecPressing, avecTirEtGardien, avecValeurDuJeu, avecDefenseCollective, avecCorrections, avecValeurDeLaPossession, avecContactsEtDuels, avecJeuOuvert, avecLot12, Exemple);
        // Le lot 12 en premier : son refus donne la commande entière, les huit options d'un coup.
        CommandeMatch.ExigerCeQueLeLot12Exige(avecLot12, avecPressing, avecTirEtGardien, avecValeurDuJeu, avecDefenseCollective, avecCorrections, avecValeurDeLaPossession, avecContactsEtDuels, avecJeuOuvert, Exemple);
        // Le jeu ouvert d'abord : son refus donne la commande entière, les sept options d'un coup.
        CommandeMatch.ExigerCeQueLeJeuOuvertExige(avecJeuOuvert, avecPressing, avecTirEtGardien, avecValeurDuJeu, avecDefenseCollective, avecCorrections, avecValeurDeLaPossession, avecContactsEtDuels, Exemple);
        // La valeur de la possession ensuite : son refus donne la commande entière, quelle que soit l'option qui manque.
        CommandeMatch.ExigerCeQueLaValeurDeLaPossessionExige(avecValeurDeLaPossession, avecPressing, avecTirEtGardien, avecValeurDuJeu, avecDefenseCollective, avecCorrections, Exemple);
        // Les contacts et duels ensuite : leur refus donne aussi la commande entière, les quatre chantiers d'un coup.
        CommandeMatch.ExigerLesChantiers1A4PourLesContacts(avecContactsEtDuels, avecPressing, avecTirEtGardien, avecValeurDuJeu, avecDefenseCollective, Exemple);
        CommandeMatch.ExigerLeTirEtLeGardien(avecValeurDuJeu, avecTirEtGardien, Exemple);
        CommandeMatch.ExigerLePressingSurLaPasse(avecDefenseCollective, avecPressing, Exemple);
        CommandeMatch.ExigerLesCorrectionsDuDiagnostic(avecSortieGardee, avecCorrections, Exemple);
        CommandeMatch.ExigerLesChantiers1A4(avecCorrections, avecPressing, avecTirEtGardien, avecValeurDuJeu, avecDefenseCollective, Exemple);
        bool avecFermeture = lus.Drapeau(CommandeMatch.DrapeauAvecFermetureDesLignes);
        bool avecSortirOuTenir = lus.Drapeau(CommandeMatch.DrapeauAvecSortirOuTenir);
        long graine = lus.Graine(Nom);
        PreparationDuMatch preparation = PreparationDuMatch.Preparer(contexte, lus, Exemple);
        // La visionneuse a besoin des positions : rejouer les écrit toujours.
        EntreeDuMatch entree = preparation.Entree(graine, ecrireLesPositions: true);
        // Les mêmes options de lot que « match » : le journal n'en garde pas trace (son en-tête doit rester celui du
        // jeu, pour que les empreintes ne changent pas), c'est donc à celui qui rejoue de redire les mêmes options.
        var agents = preparation.Moteur as Jeu.Match.Agents.MoteurAgents;
        if (avecFermeture && agents == null)
            throw new ErreurDeCommande(
                $"L'option {CommandeMatch.DrapeauAvecFermetureDesLignes} ne vaut que pour le moteur à agents : le moteur « {preparation.Moteur.Nom} » n'a pas de joueurs qui ferment les lignes de passe.\n" +
                $"Exemple : {Exemple} {CommandeMatch.DrapeauAvecFermetureDesLignes}");
        if (avecSortirOuTenir && agents == null)
            throw new ErreurDeCommande(
                $"L'option {CommandeMatch.DrapeauAvecSortirOuTenir} ne vaut que pour le moteur à agents : le moteur « {preparation.Moteur.Nom} » n'a pas de défenseurs qui sortent sur le porteur.\n" +
                $"Exemple : {Exemple} {CommandeMatch.DrapeauAvecSortirOuTenir}");
        if (avecPressing && agents == null)
            throw new ErreurDeCommande(
                $"L'option {CommandeMatch.DrapeauAvecPressingSurLaPasse} ne vaut que pour le moteur à agents : le moteur « {preparation.Moteur.Nom} » n'a pas de défenseur désigné pendant une passe.\n" +
                $"Exemple : {Exemple} {CommandeMatch.DrapeauAvecPressingSurLaPasse}");
        if (avecTirEtGardien && agents == null)
            throw new ErreurDeCommande(
                $"L'option {CommandeMatch.DrapeauAvecTirEtGardien} ne vaut que pour le moteur à agents : le moteur « {preparation.Moteur.Nom} » n'a ni tireur qui choisit sa visée ni gardien qui plonge.\n" +
                $"Exemple : {Exemple} {CommandeMatch.DrapeauAvecTirEtGardien}");
        if (avecValeurDuJeu && agents == null)
            throw new ErreurDeCommande(
                $"L'option {CommandeMatch.DrapeauAvecValeurDuJeu} ne vaut que pour le moteur à agents : le moteur « {preparation.Moteur.Nom} » n'a pas de porteur qui note ses options.\n" +
                $"Exemple : {Exemple} {CommandeMatch.DrapeauAvecTirEtGardien} {CommandeMatch.DrapeauAvecValeurDuJeu}");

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
        try
        {
            // Allumés pour ce rejeu seulement : rendus éteints dans le « finally », comme dans « match ».
            if (agents != null) { agents.AvecFermetureDesLignes = avecFermeture; agents.AvecSortirOuTenir = avecSortirOuTenir; agents.AvecPressingSurLaPasse = avecPressing; agents.AvecTirEtGardien = avecTirEtGardien; agents.AvecValeurDuJeu = avecValeurDuJeu; if (avecDefenseCollective) CommandeMatch.AllumerLaDefenseCollective(agents); agents.AvecCorrectionsDuDiagnostic = avecCorrections; agents.AvecSortieGardee = avecSortieGardee; agents.AvecValeurDeLaPossession = avecValeurDeLaPossession; agents.AvecContactsEtDuels = avecContactsEtDuels; agents.AvecJeuOuvert = avecJeuOuvert; agents.AvecLot12 = avecLot12; agents.AvecLot13 = avecLot13; agents.AvecLot14 = avecLot14; agents.AvecPrecisionEtalonnee = avecLot14b; if (avecLot15) agents.AvecLot15 = true; }
            if (agents != null && choix.Lots.Count > 0) Interrupteurs.Appliquer(agents, choix.Lots);
            using var fichier = new FileStream(enCours, FileMode.Create, FileAccess.Write);
            fin = JournalDuMatch.Enregistrer(
                Observer(JournalDuMatch.Jouer(preparation.Moteur, entree), nouveau), fichier, entree.Options);
        }
        finally
        {
            if (agents != null) { agents.AvecFermetureDesLignes = false; agents.AvecSortirOuTenir = false; agents.AvecPressingSurLaPasse = false; agents.AvecTirEtGardien = false; agents.AvecValeurDuJeu = false; agents.AvecDefenseCollective = false; agents.AvecCorrectionsDuDiagnostic = false; agents.AvecSortieGardee = false; agents.AvecValeurDeLaPossession = false; agents.AvecContactsEtDuels = false; agents.AvecJeuOuvert = false; agents.AvecLot12 = false; agents.AvecLot13 = false; agents.AvecLot14 = false; agents.AvecPrecisionEtalonnee = false; if (avecLot15) agents.AvecLot15 = false; }
        }

        // 3. Le verdict : trois cas, et jamais « NON » quand ce n'est pas le même match.
        Verdict verdict = Comparer(ancien, nouveau, out string detail);
        string relatifAncien = FichierDeLAncienJournal(graine);
        if (verdict == Verdict.Different) File.Move(journal, Complet(contexte, relatifAncien), overwrite: true);
        File.Move(enCours, journal, overwrite: true);

        // 4. La page se fabrique à partir du fichier du journal, jamais à partir du match en mémoire.
        FabriqueDePage.Fabriquer(journal, page);
        if (choix.PasInitial is { } pasInitial) PositionnerLaPage(page, pasInitial);

        TextWriter sortie = contexte.Sortie;
        preparation.AfficherLeChoix(sortie);
        sortie.WriteLine($"Match rejoué à partir de la graine {graine}.");
        if (avecFermeture)
            sortie.WriteLine($"Fermeture des lignes (R116 à R118) allumée par l'option {CommandeMatch.DrapeauAvecFermetureDesLignes} : éteinte dans le jeu, l'empreinte n'est pas celle du jeu.");
        if (avecSortirOuTenir)
            sortie.WriteLine($"Sortir ou tenir (R119 à R125) allumé par l'option {CommandeMatch.DrapeauAvecSortirOuTenir} : éteint dans le jeu, l'empreinte n'est pas celle du jeu.");
        if (avecPressing)
            sortie.WriteLine($"Pressing sur la passe (R126 à R130) allumé par l'option {CommandeMatch.DrapeauAvecPressingSurLaPasse} : éteint dans le jeu, l'empreinte n'est pas celle du jeu.");
        if (avecTirEtGardien)
            sortie.WriteLine($"Tir et gardien (R131 à R139) allumés par l'option {CommandeMatch.DrapeauAvecTirEtGardien} : éteints dans le jeu, l'empreinte n'est pas celle du jeu.");
        if (avecValeurDuJeu)
            sortie.WriteLine($"Valeur du jeu (R140 à R148) allumée par l'option {CommandeMatch.DrapeauAvecValeurDuJeu} : éteinte dans le jeu, l'empreinte n'est pas celle du jeu.");
        if (avecDefenseCollective)
            sortie.WriteLine($"Défense collective (R149 à R157, avec les lots 1 et 2, R116 à R125) allumée par l'option {CommandeMatch.DrapeauAvecDefenseCollective} : éteinte dans le jeu, l'empreinte n'est pas celle du jeu.");
        if (avecCorrections)
            sortie.WriteLine(CommandeMatch.LigneDesCorrectionsAllumees("l'empreinte n'est pas celle du jeu."));
        if (avecSortieGardee)
            sortie.WriteLine(CommandeMatch.LigneDeLaSortieGardeeAllumee("L'empreinte n'est pas celle du lot de corrections."));
        if (avecValeurDeLaPossession)
            sortie.WriteLine(CommandeMatch.LigneDeLaValeurDeLaPossessionAllumee("l'empreinte n'est pas celle du jeu."));
        if (avecContactsEtDuels)
            sortie.WriteLine(CommandeMatch.LigneDesContactsEtDuelsAllumes("l'empreinte n'est pas celle du jeu."));
        if (avecJeuOuvert)
            sortie.WriteLine(CommandeMatch.LigneDuJeuOuvertAllume("l'empreinte n'est pas celle du jeu."));
        if (avecLot12)
            sortie.WriteLine(CommandeMatch.LigneDuLot12Allume("l'empreinte n'est pas celle du jeu."));
        if (avecLot13)
            sortie.WriteLine(CommandeMatch.LigneDuLot13Allume("l'empreinte n'est pas celle du jeu."));
        if (avecLot14)
            sortie.WriteLine(CommandeMatch.LigneDuLot14Allume("l'empreinte n'est pas celle du jeu."));
        if (avecLot14b)
            sortie.WriteLine(CommandeMatch.LigneDuLot14bAllume(preparation.Reglages.Demander(Jeu.Match.Agents.Etat.ModeleDuTir.ReglageDuCoefficientDeDispersion), "l'empreinte n'est pas celle du jeu."));
        if (avecLot15)
            sortie.WriteLine(CommandeMatch.LigneDuLot15Allume("l'empreinte n'est pas celle du jeu."));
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
                sortie.WriteLine($"Piste la plus courante : le journal enregistré a été joué avec d'autres options de lot que ce rejeu ({OptionsDeLot(avecFermeture, avecSortirOuTenir, avecPressing, avecTirEtGardien, avecValeurDuJeu, avecDefenseCollective, avecCorrections, avecSortieGardee, avecValeurDeLaPossession, avecContactsEtDuels, avecJeuOuvert, avecLot12, avecLot13, avecLot14, avecLot14b, avecLot15)}). Le journal ne garde pas les options : rejoue avec celles de la commande match ({CommandeMatch.DrapeauAvecFermetureDesLignes}, {CommandeMatch.DrapeauAvecSortirOuTenir}, {CommandeMatch.DrapeauAvecPressingSurLaPasse}, {CommandeMatch.DrapeauAvecTirEtGardien}, {CommandeMatch.DrapeauAvecValeurDuJeu}, {CommandeMatch.DrapeauAvecDefenseCollective}, {CommandeMatch.DrapeauAvecCorrectionsDuDiagnostic}, {CommandeMatch.DrapeauAvecSortieGardee}, {CommandeMatch.DrapeauAvecValeurDeLaPossession}, {CommandeMatch.DrapeauAvecContactsEtDuels}, {CommandeMatch.DrapeauAvecJeuOuvert}, {CommandeMatch.DrapeauAvecLot12}, {CommandeMatch.DrapeauAvecLot13}, {CommandeMatch.DrapeauAvecLot14}, {CommandeMatch.DrapeauAvecLot14b}), par exemple {Exemple} {CommandeMatch.DrapeauAvecFermetureDesLignes}");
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

    private static string OptionsDeLot(bool fermeture, bool sortir, bool pressing, bool tirEtGardien, bool valeurDuJeu, bool defenseCollective, bool corrections, bool sortieGardee, bool valeurDeLaPossession, bool contactsEtDuels, bool jeuOuvert, bool lot12, bool lot13, bool lot14, bool lot14b, bool lot15)
    {
        var allumees = new List<string>();
        if (fermeture) allumees.Add(CommandeMatch.DrapeauAvecFermetureDesLignes);
        if (sortir) allumees.Add(CommandeMatch.DrapeauAvecSortirOuTenir);
        if (pressing) allumees.Add(CommandeMatch.DrapeauAvecPressingSurLaPasse);
        if (tirEtGardien) allumees.Add(CommandeMatch.DrapeauAvecTirEtGardien);
        if (valeurDuJeu) allumees.Add(CommandeMatch.DrapeauAvecValeurDuJeu);
        if (defenseCollective) allumees.Add(CommandeMatch.DrapeauAvecDefenseCollective);
        if (corrections) allumees.Add(CommandeMatch.DrapeauAvecCorrectionsDuDiagnostic);
        if (sortieGardee) allumees.Add(CommandeMatch.DrapeauAvecSortieGardee);
        if (valeurDeLaPossession) allumees.Add(CommandeMatch.DrapeauAvecValeurDeLaPossession);
        if (contactsEtDuels) allumees.Add(CommandeMatch.DrapeauAvecContactsEtDuels);
        if (jeuOuvert) allumees.Add(CommandeMatch.DrapeauAvecJeuOuvert);
        if (lot12) allumees.Add(CommandeMatch.DrapeauAvecLot12);
        if (lot13) allumees.Add(CommandeMatch.DrapeauAvecLot13);
        if (lot14) allumees.Add(CommandeMatch.DrapeauAvecLot14);
        if (lot14b) allumees.Add(CommandeMatch.DrapeauAvecLot14b);
        if (lot15) allumees.Add(CommandeMatch.DrapeauAvecLot15);
        return allumees.Count == 0 ? "ici : aucune, jeu par défaut" : "ici : " + string.Join(" ", allumees);
    }

    private static string OuiOuNon(bool? valeur) => valeur == true ? "oui" : "non";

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
        // Chantier 2 : l'option --avec-tir-et-gardien change l'en-tête (le gardien n'est plus provisoire) ; c'est le seul champ
        // d'en-tête qu'une option de match change, et la piste est alors de rejouer avec la même option.
        if (ancien.Facultatifs.GardienProvisoire != nouveau.Facultatifs.GardienProvisoire)
            trouvees.Add($"le gardien provisoire (enregistré : {OuiOuNon(ancien.Facultatifs.GardienProvisoire)} ; aujourd'hui : {OuiOuNon(nouveau.Facultatifs.GardienProvisoire)}) : " +
                $"l'un des deux matchs a été joué avec l'option {CommandeMatch.DrapeauAvecTirEtGardien}, l'autre sans ; pour comparer, rejoue avec la même option que la commande match");
        // Lot 12 : l'option --avec-lot-12 change aussi l'en-tête (R88 : les curseurs de soutien que ses règles lisent quittent
        // la liste des réglages tactiques « non lus ») ; la piste est la même : rejouer avec l'option de la commande match.
        if (!ancien.ReglagesTactiquesNonLus.SequenceEqual(nouveau.ReglagesTactiquesNonLus))
            trouvees.Add($"les réglages tactiques non lus (enregistrés : {ancien.ReglagesTactiquesNonLus.Count} ; aujourd'hui : {nouveau.ReglagesTactiquesNonLus.Count}) : " +
                $"l'un des deux matchs a été joué avec l'option {CommandeMatch.DrapeauAvecLot12}, qui fait lire cinq curseurs de rôle, l'autre sans ; pour comparer, rejoue avec la même option que la commande match");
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

    /// <summary>Écrit dans la page (avant son script) le pas où elle s'ouvre ; la visionneuse le lit à son démarrage.</summary>
    public static void PositionnerLaPage(string page, long pas)
    {
        string texte = File.ReadAllText(page);
        int i = texte.IndexOf("<script", StringComparison.Ordinal);
        if (i < 0) return;
        File.WriteAllText(page, texte.Insert(i, $"<script>window.PAS_INITIAL = {pas};</script>\n"));
    }
}

/// <summary>Ce que « rejouer » lit en plus des options du match : le cas choisi, le pas où ouvrir la page, les lots du moteur.</summary>
public sealed record ChoixDeLaPage(long? PasInitial, IReadOnlyList<string> Lots)
{
    /// <summary>Cinq secondes avant l'événement (cinquante pas) : de quoi voir ce qui le prépare.</summary>
    public const long AvantLEvenement = 50;

    /// <summary>Rend les arguments sans les options de ce choix (« --graine » est ajoutée pour un cas) et le choix lu.</summary>
    public static (string[], ChoixDeLaPage) Lire(Contexte contexte, string[] arguments)
    {
        var reste = new List<string>();
        long? pas = null;
        string? graineDuCas = null;
        var lots = new List<string>();
        for (int i = 0; i < arguments.Length; i++)
        {
            string a = arguments[i];
            string Valeur() => i + 1 < arguments.Length && !arguments[i + 1].StartsWith("--", StringComparison.Ordinal) ? arguments[++i] : throw new ErreurDeCommande($"L'option {a} attend une valeur juste après elle.");
            switch (a)
            {
                case CommandeRejouer.OptionCas:
                {
                    if (!int.TryParse(Valeur(), out int n) || n < 1) throw new ErreurDeCommande("--cas attend le numéro d'un cas de la liste de « ./simu cas » (1, 2, 3…).");
                    string liste = Path.Combine(contexte.Racine, CommandeCas.FichierDeLaListe.Replace('/', Path.DirectorySeparatorChar));
                    if (!File.Exists(liste)) throw new ErreurDeCommande("Aucune liste de cas : lance d'abord ./simu cas --types tir_cadre --graines 1-20");
                    string[] l = File.ReadAllLines(liste).Where(x => x.Length > 0).ToArray();
                    if (n > l.Length) throw new ErreurDeCommande($"Le cas {n} n'existe pas : la liste en a {l.Length}.");
                    UnCas cas = UnCas.Lire(l[n - 1]);
                    graineDuCas = cas.Graine.ToString();
                    pas = Math.Max(0, cas.Pas - AvantLEvenement);
                    lots.AddRange(cas.Configuration == "base" ? Array.Empty<string>() : cas.Configuration == "candidate" ? Interrupteurs.Candidate : cas.Configuration.Split('+'));
                    break;
                }
                case CommandeRejouer.OptionPas:
                    pas = long.TryParse(Valeur(), out long p) && p >= 0 ? Math.Max(0, p - AvantLEvenement) : throw new ErreurDeCommande("--pas attend un numéro de pas (0, 1, 2…).");
                    break;
                case CommandeRejouer.OptionA:
                {
                    string[] mmss = Valeur().Split(':');
                    if (mmss.Length != 2 || !int.TryParse(mmss[0], out int mm) || !int.TryParse(mmss[1], out int ss) || mm < 0 || ss < 0 || ss > 59)
                        throw new ErreurDeCommande("--a attend minute:seconde, par exemple 34:12 (minutes de terrain depuis le début du match).");
                    pas = Math.Max(0, (mm * 60L + ss) * 10 - AvantLEvenement);
                    break;
                }
                case CommandeRejouer.DrapeauCandidate: lots.AddRange(Interrupteurs.Candidate); break;
                case CommandeRejouer.OptionLots:
                    lots.AddRange(Valeur().Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).SelectMany(x => x == "candidate" ? Interrupteurs.Candidate : new[] { x }));
                    break;
                default: reste.Add(a); break;
            }
        }
        if (graineDuCas != null)
        {
            int k = reste.IndexOf("--graine");
            if (k >= 0) reste.RemoveRange(k, 2);
            reste.Add("--graine"); reste.Add(graineDuCas);
        }
        return (reste.ToArray(), new ChoixDeLaPage(pas, lots.Distinct().ToArray()));
    }
}
