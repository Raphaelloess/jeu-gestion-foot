using System.Diagnostics;
using System.Text;
using Jeu.Donnees;
using Jeu.Lot;
using Jeu.Match.Agents;
using Jeu.Match.Agents.Physique;
using Jeu.Match.Contrat;
using Jeu.Match.Factice;
using Jeu.Mesures;
using Jeu.Noyau;

namespace Jeu.Commande.Commandes;

/// <summary>
/// La commande « lot » : joue beaucoup de matchs sans écrire leurs journaux, mesure chacun, compare
/// aux seuils lus dans le fichier des seuils et affiche le tableau vert ou rouge.
/// Elle ne fait que relier les modules : les mesures sont dans Mesures, le résumé et les verdicts dans Lot.
/// </summary>
public sealed class CommandeLot : ICommande
{
    public const string OptionMatchs = "--matchs";
    public const string OptionPremiereGraine = "--premiere-graine";
    public const string OptionSeulement = "--seulement";

    /// <summary>Chantier 0 de l'audit du 2026-12-20 : le lot à équipes différenciées et son tableau de bord (voir LotDifferencie).</summary>
    public const string DrapeauDifferencie = "--differencie";
    public const string FichierDuTableau = "tableau.txt";
    public const string FichierDuDetail = "matchs.csv";
    public const string FichierDesPaquets = "paquets.csv";
    public const string DebutDeLaLigneDEstimation = "Durée estimée de ce lot : ";

    /// <summary>
    /// En dessous de cette durée estimée, on ne dit rien : un lot court n'a pas besoin d'avertissement.
    /// C'est un seuil d'affichage de l'outil, pas un réglage du jeu.
    /// </summary>
    private static readonly TimeSpan DureeAPartirDeLaquelleOnPrevient = TimeSpan.FromSeconds(30);
    public const string DebutDeLaLigneDeDuree = "Durée de ce lot : ";

    /// <summary>La limite de l'outil, pas un réglage du jeu : au-delà, le lot durerait des jours.</summary>
    public const int NombreMaxDeMatchs = 1000000;

    private const string SeuilsDuFactice = "donnees/factice/seuils-d-essai.md";
    // Pour les vrais moteurs, le plan désigne ce fichier, hors du dossier jeu/. NON ESSAYÉ : aucun vrai moteur n'existe encore.
    private const string SeuilsDesMoteurs = "../specs/equilibrage/seuils.md";

    private readonly Func<string, IMoteurDeMatch> _nouveauMoteur;

    public CommandeLot() : this(nom => Moteurs.Trouver(nom, "choisi pour ce lot", "./simu lot --matchs 1000")) { }

    /// <summary>
    /// « nouveauMoteur » fabrique le moteur de chaque match du lot, d'après son nom. Les tests en passent
    /// un qui émet des anomalies techniques : aucun moteur construit n'en produit encore, et le code de
    /// sortie en cas de DÉFAUT doit pourtant être éprouvé.
    /// </summary>
    public CommandeLot(Func<string, IMoteurDeMatch> nouveauMoteur) => _nouveauMoteur = nouveauMoteur;

    public string Nom => "lot";
    public string Exemple => "./simu lot --matchs 1000";
    public string Resume => "Joue beaucoup de matchs et affiche le tableau vert ou rouge, d'après le fichier des seuils.";

    /// <summary>Le dossier d'un lot, relatif à jeu/. Sans date ni heure : le même lot retombe au même endroit.</summary>
    public static string DossierDuLot(string moteur, string scenario, long premiereGraine, long derniereGraine) =>
        $"sorties/lots/lot-{moteur}-{scenario}-graines-{premiereGraine}-a-{derniereGraine}";

    public static string FichierDesSeuils(string moteur) =>
        moteur == MoteurFactice.NomDuMoteur ? SeuilsDuFactice : SeuilsDesMoteurs;

    public int Executer(Contexte contexte, string[] arguments)
    {
        Arguments lus = Arguments.Lire(Nom, arguments,
            new[] { OptionMatchs, OptionPremiereGraine, PreparationDuMatch.OptionMoteur, PreparationDuMatch.OptionScenario, OptionSeulement },
            new[] { DrapeauDifferencie, CommandeMatch.DrapeauAvecPressingSurLaPasse, CommandeMatch.DrapeauAvecTirEtGardien, CommandeMatch.DrapeauAvecValeurDuJeu,
                CommandeMatch.DrapeauAvecFermetureDesLignes, CommandeMatch.DrapeauAvecSortirOuTenir, CommandeMatch.DrapeauAvecDefenseCollective,
                CommandeMatch.DrapeauAvecCorrectionsDuDiagnostic, CommandeMatch.DrapeauAvecSortieGardee, CommandeMatch.DrapeauAvecValeurDeLaPossession, CommandeMatch.DrapeauAvecContactsEtDuels, CommandeMatch.DrapeauAvecJeuOuvert, CommandeMatch.DrapeauAvecLot12, CommandeMatch.DrapeauAvecLot13, CommandeMatch.DrapeauAvecLot14, CommandeMatch.DrapeauAvecLot14b, CommandeMatch.DrapeauAvecLot15 });
        int nombre = LireLeNombreDeMatchs(lus.Valeur(OptionMatchs));
        long premiere = LireLaPremiereGraine(lus.Valeur(OptionPremiereGraine), nombre);
        long derniere = premiere + nombre - 1;

        // Lot 15 (coups de pied arrêtés et cartons) : avec le lot différencié seulement (lu avant tout : son refus donne la commande entière, les douze options d'un coup).
        if (lus.Drapeau(CommandeMatch.DrapeauAvecLot15) && !lus.Drapeau(DrapeauDifferencie))
            throw new ErreurDeCommande(
                $"L'option {CommandeMatch.DrapeauAvecLot15} ne s'emploie, dans un lot, qu'avec {DrapeauDifferencie} : le lot ordinaire juge le jeu tel qu'il est réglé, le lot 15 y est éteint.\n" +
                $"Ajoute {DrapeauDifferencie}.\nCommande entière à écrire : ./simu lot --matchs 20 {DrapeauDifferencie} {string.Join(" ", CommandeMatch.OptionsExigeesParLeLot15)} {CommandeMatch.DrapeauAvecLot15}");
        CommandeMatch.ExigerCeQueLeLot15Exige(lus.Drapeau(CommandeMatch.DrapeauAvecLot15), lus.Drapeau(CommandeMatch.DrapeauAvecPressingSurLaPasse),
            lus.Drapeau(CommandeMatch.DrapeauAvecTirEtGardien), lus.Drapeau(CommandeMatch.DrapeauAvecValeurDuJeu), lus.Drapeau(CommandeMatch.DrapeauAvecDefenseCollective),
            lus.Drapeau(CommandeMatch.DrapeauAvecCorrectionsDuDiagnostic), lus.Drapeau(CommandeMatch.DrapeauAvecValeurDeLaPossession), lus.Drapeau(CommandeMatch.DrapeauAvecContactsEtDuels),
            lus.Drapeau(CommandeMatch.DrapeauAvecJeuOuvert), lus.Drapeau(CommandeMatch.DrapeauAvecLot12), lus.Drapeau(CommandeMatch.DrapeauAvecLot13), lus.Drapeau(CommandeMatch.DrapeauAvecLot14),
            lus.Drapeau(CommandeMatch.DrapeauAvecLot14b), $"./simu lot --matchs 20 {DrapeauDifferencie}");
        // Lot 14b (étalonnage de la précision) : avec le lot différencié seulement (lu avant tout : son refus donne la commande entière, les onze options d'un coup).
        if (lus.Drapeau(CommandeMatch.DrapeauAvecLot14b) && !lus.Drapeau(DrapeauDifferencie))
            throw new ErreurDeCommande(
                $"L'option {CommandeMatch.DrapeauAvecLot14b} ne s'emploie, dans un lot, qu'avec {DrapeauDifferencie} : le lot ordinaire juge le jeu tel qu'il est réglé, l'étalonnage de la précision y est éteint.\n" +
                $"Ajoute {DrapeauDifferencie}.\nCommande entière à écrire : ./simu lot --matchs 20 {DrapeauDifferencie} {string.Join(" ", CommandeMatch.OptionsExigeesParLeLot14b)} {CommandeMatch.DrapeauAvecLot14b}");
        CommandeMatch.ExigerCeQueLeLot14bExige(lus.Drapeau(CommandeMatch.DrapeauAvecLot14b), lus.Drapeau(CommandeMatch.DrapeauAvecPressingSurLaPasse),
            lus.Drapeau(CommandeMatch.DrapeauAvecTirEtGardien), lus.Drapeau(CommandeMatch.DrapeauAvecValeurDuJeu), lus.Drapeau(CommandeMatch.DrapeauAvecDefenseCollective),
            lus.Drapeau(CommandeMatch.DrapeauAvecCorrectionsDuDiagnostic), lus.Drapeau(CommandeMatch.DrapeauAvecValeurDeLaPossession), lus.Drapeau(CommandeMatch.DrapeauAvecContactsEtDuels),
            lus.Drapeau(CommandeMatch.DrapeauAvecJeuOuvert), lus.Drapeau(CommandeMatch.DrapeauAvecLot12), lus.Drapeau(CommandeMatch.DrapeauAvecLot13), lus.Drapeau(CommandeMatch.DrapeauAvecLot14),
            $"./simu lot --matchs 20 {DrapeauDifferencie}");
        // Lot 14 (R198 à R201) : avec le lot différencié seulement (son refus donne la commande entière, les dix options d'un coup).
        if (lus.Drapeau(CommandeMatch.DrapeauAvecLot14) && !lus.Drapeau(DrapeauDifferencie))
            throw new ErreurDeCommande(
                $"L'option {CommandeMatch.DrapeauAvecLot14} ne s'emploie, dans un lot, qu'avec {DrapeauDifferencie} : le lot ordinaire juge le jeu tel qu'il est réglé, ces règles y sont éteintes.\n" +
                $"Ajoute {DrapeauDifferencie}.\nCommande entière à écrire : ./simu lot --matchs 20 {DrapeauDifferencie} {string.Join(" ", CommandeMatch.OptionsExigeesParLeLot14)} {CommandeMatch.DrapeauAvecLot14}");
        CommandeMatch.ExigerCeQueLeLot14Exige(lus.Drapeau(CommandeMatch.DrapeauAvecLot14), lus.Drapeau(CommandeMatch.DrapeauAvecPressingSurLaPasse),
            lus.Drapeau(CommandeMatch.DrapeauAvecTirEtGardien), lus.Drapeau(CommandeMatch.DrapeauAvecValeurDuJeu), lus.Drapeau(CommandeMatch.DrapeauAvecDefenseCollective),
            lus.Drapeau(CommandeMatch.DrapeauAvecCorrectionsDuDiagnostic), lus.Drapeau(CommandeMatch.DrapeauAvecValeurDeLaPossession), lus.Drapeau(CommandeMatch.DrapeauAvecContactsEtDuels),
            lus.Drapeau(CommandeMatch.DrapeauAvecJeuOuvert), lus.Drapeau(CommandeMatch.DrapeauAvecLot12), lus.Drapeau(CommandeMatch.DrapeauAvecLot13), $"./simu lot --matchs 20 {DrapeauDifferencie}");
        // Lot 13 (R193 à R197) : avec le lot différencié seulement (son refus donne la commande entière, les neuf options d'un coup).
        if (lus.Drapeau(CommandeMatch.DrapeauAvecLot13) && !lus.Drapeau(DrapeauDifferencie))
            throw new ErreurDeCommande(
                $"L'option {CommandeMatch.DrapeauAvecLot13} ne s'emploie, dans un lot, qu'avec {DrapeauDifferencie} : le lot ordinaire juge le jeu tel qu'il est réglé, ces règles y sont éteintes.\n" +
                $"Ajoute {DrapeauDifferencie}.\nCommande entière à écrire : ./simu lot --matchs 20 {DrapeauDifferencie} {string.Join(" ", CommandeMatch.OptionsExigeesParLeLot13)} {CommandeMatch.DrapeauAvecLot13}");
        CommandeMatch.ExigerCeQueLeLot13Exige(lus.Drapeau(CommandeMatch.DrapeauAvecLot13), lus.Drapeau(CommandeMatch.DrapeauAvecPressingSurLaPasse),
            lus.Drapeau(CommandeMatch.DrapeauAvecTirEtGardien), lus.Drapeau(CommandeMatch.DrapeauAvecValeurDuJeu), lus.Drapeau(CommandeMatch.DrapeauAvecDefenseCollective),
            lus.Drapeau(CommandeMatch.DrapeauAvecCorrectionsDuDiagnostic), lus.Drapeau(CommandeMatch.DrapeauAvecValeurDeLaPossession), lus.Drapeau(CommandeMatch.DrapeauAvecContactsEtDuels),
            lus.Drapeau(CommandeMatch.DrapeauAvecJeuOuvert), lus.Drapeau(CommandeMatch.DrapeauAvecLot12), $"./simu lot --matchs 20 {DrapeauDifferencie}");
        // Lot 12 (R186 à R192) : avec le lot différencié seulement (lu en premier : son refus donne la commande entière, les huit options d'un coup).
        if (lus.Drapeau(CommandeMatch.DrapeauAvecLot12) && !lus.Drapeau(DrapeauDifferencie))
            throw new ErreurDeCommande(
                $"L'option {CommandeMatch.DrapeauAvecLot12} ne s'emploie, dans un lot, qu'avec {DrapeauDifferencie} : le lot ordinaire juge le jeu tel qu'il est réglé, ces règles y sont éteintes.\n" +
                $"Ajoute {DrapeauDifferencie}.\nCommande entière à écrire : ./simu lot --matchs 20 {DrapeauDifferencie} {string.Join(" ", CommandeMatch.OptionsExigeesParLeLot12)} {CommandeMatch.DrapeauAvecLot12}");
        CommandeMatch.ExigerCeQueLeLot12Exige(lus.Drapeau(CommandeMatch.DrapeauAvecLot12), lus.Drapeau(CommandeMatch.DrapeauAvecPressingSurLaPasse),
            lus.Drapeau(CommandeMatch.DrapeauAvecTirEtGardien), lus.Drapeau(CommandeMatch.DrapeauAvecValeurDuJeu), lus.Drapeau(CommandeMatch.DrapeauAvecDefenseCollective),
            lus.Drapeau(CommandeMatch.DrapeauAvecCorrectionsDuDiagnostic), lus.Drapeau(CommandeMatch.DrapeauAvecValeurDeLaPossession), lus.Drapeau(CommandeMatch.DrapeauAvecContactsEtDuels),
            lus.Drapeau(CommandeMatch.DrapeauAvecJeuOuvert), $"./simu lot --matchs 20 {DrapeauDifferencie}");
        // Lot « jeu ouvert » (R174 à R185) : avec le lot différencié seulement (lu d'abord : son refus donne la commande entière, les sept options d'un coup).
        if (lus.Drapeau(CommandeMatch.DrapeauAvecJeuOuvert) && !lus.Drapeau(DrapeauDifferencie))
            throw new ErreurDeCommande(
                $"L'option {CommandeMatch.DrapeauAvecJeuOuvert} ne s'emploie, dans un lot, qu'avec {DrapeauDifferencie} : le lot ordinaire juge le jeu tel qu'il est réglé, ces règles y sont éteintes.\n" +
                $"Ajoute {DrapeauDifferencie}.\nCommande entière à écrire : ./simu lot --matchs 20 {DrapeauDifferencie} {string.Join(" ", CommandeMatch.OptionsExigeesParLeJeuOuvert)} {CommandeMatch.DrapeauAvecJeuOuvert}");
        CommandeMatch.ExigerCeQueLeJeuOuvertExige(lus.Drapeau(CommandeMatch.DrapeauAvecJeuOuvert), lus.Drapeau(CommandeMatch.DrapeauAvecPressingSurLaPasse),
            lus.Drapeau(CommandeMatch.DrapeauAvecTirEtGardien), lus.Drapeau(CommandeMatch.DrapeauAvecValeurDuJeu), lus.Drapeau(CommandeMatch.DrapeauAvecDefenseCollective),
            lus.Drapeau(CommandeMatch.DrapeauAvecCorrectionsDuDiagnostic), lus.Drapeau(CommandeMatch.DrapeauAvecValeurDeLaPossession), lus.Drapeau(CommandeMatch.DrapeauAvecContactsEtDuels),
            $"./simu lot --matchs 20 {DrapeauDifferencie}");
        // Lot « valeur de la possession » (R164 à R169) : avec le lot différencié seulement (lu d'abord : son refus donne la commande entière, quelle que soit l'option qui manque) ; et il exige les chantiers 1 à 4 et les corrections du diagnostic.
        if (lus.Drapeau(CommandeMatch.DrapeauAvecValeurDeLaPossession) && !lus.Drapeau(DrapeauDifferencie))
            throw new ErreurDeCommande(
                $"L'option {CommandeMatch.DrapeauAvecValeurDeLaPossession} ne s'emploie, dans un lot, qu'avec {DrapeauDifferencie} : le lot ordinaire juge le jeu tel qu'il est réglé, ces règles y sont éteintes.\n" +
                $"Ajoute {DrapeauDifferencie}.\nCommande entière à écrire : ./simu lot --matchs 20 {DrapeauDifferencie} {string.Join(" ", CommandeMatch.OptionsExigeesParLaValeurDeLaPossession)} {CommandeMatch.DrapeauAvecValeurDeLaPossession}");
        CommandeMatch.ExigerCeQueLaValeurDeLaPossessionExige(lus.Drapeau(CommandeMatch.DrapeauAvecValeurDeLaPossession), lus.Drapeau(CommandeMatch.DrapeauAvecPressingSurLaPasse),
            lus.Drapeau(CommandeMatch.DrapeauAvecTirEtGardien), lus.Drapeau(CommandeMatch.DrapeauAvecValeurDuJeu), lus.Drapeau(CommandeMatch.DrapeauAvecDefenseCollective),
            lus.Drapeau(CommandeMatch.DrapeauAvecCorrectionsDuDiagnostic), $"./simu lot --matchs 20 {DrapeauDifferencie}");
        // Chantier 5, contacts et duels (R170 à R173) : de même, avec le lot différencié seulement (le refus donne la commande entière) ; et il exige les chantiers 1 à 4.
        if (lus.Drapeau(CommandeMatch.DrapeauAvecContactsEtDuels) && !lus.Drapeau(DrapeauDifferencie))
            throw new ErreurDeCommande(
                $"L'option {CommandeMatch.DrapeauAvecContactsEtDuels} ne s'emploie, dans un lot, qu'avec {DrapeauDifferencie} : le lot ordinaire juge le jeu tel qu'il est réglé, ces règles y sont éteintes.\n" +
                $"Ajoute {DrapeauDifferencie}.\nCommande entière à écrire : ./simu lot --matchs 20 {DrapeauDifferencie} {string.Join(" ", CommandeMatch.ChantiersExigesParLesCorrections)} {CommandeMatch.DrapeauAvecContactsEtDuels}");
        CommandeMatch.ExigerLesChantiers1A4PourLesContacts(lus.Drapeau(CommandeMatch.DrapeauAvecContactsEtDuels), lus.Drapeau(CommandeMatch.DrapeauAvecPressingSurLaPasse),
            lus.Drapeau(CommandeMatch.DrapeauAvecTirEtGardien), lus.Drapeau(CommandeMatch.DrapeauAvecValeurDuJeu), lus.Drapeau(CommandeMatch.DrapeauAvecDefenseCollective),
            $"./simu lot --matchs 20 {DrapeauDifferencie}");
        // Chantier 1 (R126 à R130) : l'option de match n'est acceptée que par le lot différencié, qui mesure avec et sans elle.
        if (lus.Drapeau(CommandeMatch.DrapeauAvecPressingSurLaPasse) && !lus.Drapeau(DrapeauDifferencie))
            throw new ErreurDeCommande(
                $"L'option {CommandeMatch.DrapeauAvecPressingSurLaPasse} ne s'emploie, dans un lot, qu'avec {DrapeauDifferencie} : le lot ordinaire juge le jeu tel qu'il est réglé, cette règle y est éteinte.\n" +
                $"Ajoute {DrapeauDifferencie}.\nExemple : ./simu lot --matchs 20 {DrapeauDifferencie} {CommandeMatch.DrapeauAvecPressingSurLaPasse}");
        // Chantier 2 (R131 à R139) : de même.
        if (lus.Drapeau(CommandeMatch.DrapeauAvecTirEtGardien) && !lus.Drapeau(DrapeauDifferencie))
            throw new ErreurDeCommande(
                $"L'option {CommandeMatch.DrapeauAvecTirEtGardien} ne s'emploie, dans un lot, qu'avec {DrapeauDifferencie} : le lot ordinaire juge le jeu tel qu'il est réglé, ces règles y sont éteintes.\n" +
                $"Ajoute {DrapeauDifferencie}.\nExemple : ./simu lot --matchs 20 {DrapeauDifferencie} {CommandeMatch.DrapeauAvecTirEtGardien}");
        // Chantier 3 (R140 à R148) : de même ; et la valeur du jeu exige le tir et le gardien.
        if (lus.Drapeau(CommandeMatch.DrapeauAvecValeurDuJeu) && !lus.Drapeau(DrapeauDifferencie))
            throw new ErreurDeCommande(
                $"L'option {CommandeMatch.DrapeauAvecValeurDuJeu} ne s'emploie, dans un lot, qu'avec {DrapeauDifferencie} : le lot ordinaire juge le jeu tel qu'il est réglé, ces règles y sont éteintes.\n" +
                $"Ajoute {DrapeauDifferencie}.\nExemple : ./simu lot --matchs 20 {DrapeauDifferencie} {CommandeMatch.DrapeauAvecTirEtGardien} {CommandeMatch.DrapeauAvecValeurDuJeu}");
        CommandeMatch.ExigerLeTirEtLeGardien(lus.Drapeau(CommandeMatch.DrapeauAvecValeurDuJeu), lus.Drapeau(CommandeMatch.DrapeauAvecTirEtGardien), $"./simu lot --matchs 20 {DrapeauDifferencie}");
        // Lots 1 et 2 du cycle 2.6 (R116 à R125) et chantier 4 (R149 à R157) : de même, avec le lot différencié seulement ;
        // et la défense collective exige le pressing sur la passe.
        foreach (string option in new[] { CommandeMatch.DrapeauAvecFermetureDesLignes, CommandeMatch.DrapeauAvecSortirOuTenir, CommandeMatch.DrapeauAvecDefenseCollective })
            if (lus.Drapeau(option) && !lus.Drapeau(DrapeauDifferencie))
                throw new ErreurDeCommande(
                    $"L'option {option} ne s'emploie, dans un lot, qu'avec {DrapeauDifferencie} : le lot ordinaire juge le jeu tel qu'il est réglé, ces règles y sont éteintes.\n" +
                    $"Ajoute {DrapeauDifferencie}.\nExemple : ./simu lot --matchs 20 {DrapeauDifferencie} {(option == CommandeMatch.DrapeauAvecDefenseCollective ? CommandeMatch.DrapeauAvecPressingSurLaPasse + " " : "")}{option}");
        CommandeMatch.ExigerLePressingSurLaPasse(lus.Drapeau(CommandeMatch.DrapeauAvecDefenseCollective), lus.Drapeau(CommandeMatch.DrapeauAvecPressingSurLaPasse), $"./simu lot --matchs 20 {DrapeauDifferencie}");
        // R161 (sortie gardée), sortie du lot de corrections : refusée sans lui ; le message donne la commande entière, --differencie compris.
        CommandeMatch.ExigerLesCorrectionsDuDiagnostic(lus.Drapeau(CommandeMatch.DrapeauAvecSortieGardee), lus.Drapeau(CommandeMatch.DrapeauAvecCorrectionsDuDiagnostic),
            $"./simu lot --matchs 20 {DrapeauDifferencie}");
        // Lot de corrections du diagnostic (R158 à R160, R162, R163) : de même, avec le lot différencié seulement ; et il exige les chantiers 1 à 4.
        if (lus.Drapeau(CommandeMatch.DrapeauAvecCorrectionsDuDiagnostic) && !lus.Drapeau(DrapeauDifferencie))
            throw new ErreurDeCommande(
                $"L'option {CommandeMatch.DrapeauAvecCorrectionsDuDiagnostic} ne s'emploie, dans un lot, qu'avec {DrapeauDifferencie} : le lot ordinaire juge le jeu tel qu'il est réglé, ces règles y sont éteintes.\n" +
                $"Ajoute {DrapeauDifferencie}.\nCommande entière à écrire : ./simu lot --matchs 20 {DrapeauDifferencie} {string.Join(" ", CommandeMatch.ChantiersExigesParLesCorrections)} {CommandeMatch.DrapeauAvecCorrectionsDuDiagnostic}");
        CommandeMatch.ExigerLesChantiers1A4(lus.Drapeau(CommandeMatch.DrapeauAvecCorrectionsDuDiagnostic), lus.Drapeau(CommandeMatch.DrapeauAvecPressingSurLaPasse),
            lus.Drapeau(CommandeMatch.DrapeauAvecTirEtGardien), lus.Drapeau(CommandeMatch.DrapeauAvecValeurDuJeu), lus.Drapeau(CommandeMatch.DrapeauAvecDefenseCollective),
            $"./simu lot --matchs 20 {DrapeauDifferencie}");
        if (lus.Drapeau(DrapeauDifferencie))
        {
            const string exempleDifferencie = "./simu lot --matchs 20 --differencie";
            foreach (string incompatible in new[] { OptionSeulement, PreparationDuMatch.OptionScenario })
                if (lus.Valeur(incompatible) != null)
                    throw new ErreurDeCommande(
                        $"L'option {DrapeauDifferencie} ne s'emploie pas avec {incompatible} : elle joue son propre scénario, « {LotDifferencie.Scenario} ».\n" +
                        $"Retire {incompatible}.\nExemple : {exempleDifferencie}");
            if (lus.Valeur(PreparationDuMatch.OptionMoteur) is string autre && autre != MoteurAgents.NomDuMoteur)
                throw new ErreurDeCommande(
                    $"L'option {DrapeauDifferencie} ne vaut que pour le moteur « {MoteurAgents.NomDuMoteur} » (le moteur « {autre} » n'a ni porteur qui décide ni tirs à mesurer).\n" +
                    $"Retire {PreparationDuMatch.OptionMoteur} {autre}.\nExemple : {exempleDifferencie}");
            return LotDifferencie.Executer(contexte, lus, nombre, premiere, _nouveauMoteur, exempleDifferencie);
        }

        PreparationDuMatch preparation = PreparationDuMatch.Preparer(contexte, lus, Exemple);
        string nomDuMoteur = preparation.Moteur.Nom;
        string fichierDesSeuils = FichierDesSeuils(nomDuMoteur);
        // Les seuils sont lus avant de jouer : un fichier mal formé s'annonce tout de suite, pas après mille matchs.
        TableauDesSeuils seuils = TableauDesSeuils.LireFichier(contexte.Racine, fichierDesSeuils);

        // --seulement : on ne garde que ce test ; les scénarios joués sont alors ceux dont il a besoin. Le nom est vérifié avant de jouer.
        string? seulement = lus.Valeur(OptionSeulement);
        if (seulement != null)
        {
            TableauDesSeuils? reduit = seuils.SeulementCeTest(seulement);
            if (reduit == null)
                throw new ErreurDeCommande(
                    $"Test inconnu : « {seulement} » (demandé par {OptionSeulement}).\n" +
                    $"Tests possibles dans {fichierDesSeuils} : {string.Join(", ", seuils.NomsDesTests())}.\n" +
                    "Exemple : ./simu lot --matchs 1000 --seulement " + seuils.NomsDesTests()[0]);
            seuils = reduit;
        }

        string optionMoteur = lus.Valeur(PreparationDuMatch.OptionMoteur) is string m ? $" {PreparationDuMatch.OptionMoteur} {m}" : "";
        string optionScenario = lus.Valeur(PreparationDuMatch.OptionScenario) is string s ? $" {PreparationDuMatch.OptionScenario} {s}" : "";

        // Le moteur factice joue le seul scénario qu'on lui désigne (comme avant). Un vrai moteur joue chaque scénario
        // que le fichier des seuils nomme, sur les mêmes graines : c'est ce qui permet de comparer deux scénarios.
        bool plusieursScenarios = nomDuMoteur != MoteurFactice.NomDuMoteur;
        if (plusieursScenarios && lus.Valeur(PreparationDuMatch.OptionScenario) != null)
            throw new ErreurDeCommande(
                $"L'option {PreparationDuMatch.OptionScenario} ne s'emploie pas avec le moteur {nomDuMoteur} : le lot joue tous les scénarios que le fichier des seuils nomme.\n" +
                "Retire cette option.\nExemple : ./simu lot --matchs 100");
        IReadOnlyList<string> noms = plusieursScenarios ? seuils.NomsDesScenarios() : new[] { preparation.Scenario };
        var preparations = new List<PreparationDuMatch>();
        foreach (string nom in noms)
            preparations.Add(nom == preparation.Scenario ? preparation : PreparationDuMatch.Preparer(contexte.Racine, nomDuMoteur, nom, Exemple));

        TextWriter sortie = contexte.Sortie;
        var tableau = new List<string>();
        void Dire(string ligne)
        {
            sortie.WriteLine(ligne);
            tableau.Add(ligne);
        }

        string mention = Moteurs.Mention(preparation.Moteur);
        string origineDuMoteur = (preparation.MoteurParDefaut ? "par défaut" : "demandé par " + PreparationDuMatch.OptionMoteur)
                                 + (mention.Length > 0 ? " ; " + mention : "");
        string origineDuScenario = preparation.ScenarioParDefaut ? "par défaut" : "demandé par " + PreparationDuMatch.OptionScenario;
        string texteDesScenarios = plusieursScenarios
            ? $"{noms.Count} {(noms.Count > 1 ? "scénarios nommés" : "scénario nommé")} par {(seulement != null ? $"le test {seulement}" : "le fichier des seuils")} ({string.Join(", ", noms)})"
            : $"scénario {preparation.Scenario} ({origineDuScenario})";
        Dire($"Lot : {nombre} {(nombre > 1 ? "matchs" : "match")}{(plusieursScenarios ? " par scénario" : "")}, graines {premiere} à {derniere}, " +
             $"moteur {nomDuMoteur} version {preparation.Moteur.Version} ({origineDuMoteur}), {texteDesScenarios}");
        Dire($"Seuils lus dans : {fichierDesSeuils}      (empreinte {seuils.Empreinte})");
        if (seulement != null)
            Dire($"Lot partiel : seul le test {seulement} est joué et jugé ; les autres lignes du fichier des seuils sont laissées de côté. Ce n'est pas le constat complet.");
        sortie.Flush();

        // --- Jouer. L'avancement s'affiche à l'écran mais ne va pas dans le tableau enregistré.
        int coeurs = Environment.ProcessorCount;
        int total = nombre * preparations.Count;
        IReadOnlyList<int> jalons = LotDeMatchs.JalonsDAvancement(total);
        int dejaFinis = 0;
        var chrono = Stopwatch.StartNew();
        void Avancement(int finisDansLeSegment)
        {
            int finis = dejaFinis + finisDansLeSegment;
            if (!jalons.Contains(finis)) return;
            sortie.WriteLine($"Avancement : {finis} / {total}");
            // La première vague de matchs est ralentie par le démarrage du programme : à la première étape, l'estimation est refaite
            // sur ce qui est vraiment joué. Même ligne de début que l'estimation du départ, donc jamais enregistrée dans le tableau.
            if (finis == jalons[0] && finis < total)
            {
                TimeSpan affinee = TimeSpan.FromTicks(chrono.Elapsed.Ticks / finis * total);
                if (affinee >= DureeAPartirDeLaquelleOnPrevient)
                    sortie.WriteLine($"{DebutDeLaLigneDEstimation}environ {Duree(affinee)} au total (estimation refaite après {finis} matchs).");
            }
            sortie.Flush();
        }
        var joues = new List<MesuresDUnScenario>();
        // Les moteurs à agents du lot, gardés pour leurs compteurs hors journal (R57, tâche 2.1e) : un par match.
        var moteursAgents = new System.Collections.Concurrent.ConcurrentBag<MoteurAgents>();
        IMoteurDeMatch NouveauMoteur()
        {
            IMoteurDeMatch moteur = _nouveauMoteur(nomDuMoteur);
            if (moteur is MoteurAgents agents) moteursAgents.Add(agents);
            return moteur;
        }
        for (int k = 0; k < preparations.Count; k++)
        {
            PreparationDuMatch prep = preparations[k];
            var scenario = new ScenarioDuLot(
                prep.Scenario,
                NouveauMoteur,
                graine => prep.Entree(graine, ecrireLesPositions: true));
            if (k > 0)
            {
                joues.Add(LotDeMatchs.JouerLesGraines(scenario, premiere, nombre, coeurs, Avancement));
                dejaFinis += nombre;
                continue;
            }

            // Le premier scénario se joue par vagues d'un match par cœur, toutes gardées : rien n'est joué pour rien.
            // La première vague paie le démarrage à froid du programme : elle ne sert pas à estimer. L'estimation se tire de la
            // deuxième vague seule (sa durée, pas le temps écoulé depuis le début). Lot d'une seule vague : pas d'estimation de départ.
            int vague = Math.Min(coeurs, nombre);
            var morceaux = new List<MesuresDUnMatch>();
            morceaux.AddRange(LotDeMatchs.JouerLesGraines(scenario, premiere, vague, coeurs, Avancement).Matchs);
            dejaFinis += vague;
            int vague2 = Math.Min(vague, nombre - vague);
            if (vague2 > 0)
            {
                TimeSpan avant = chrono.Elapsed;
                morceaux.AddRange(LotDeMatchs.JouerLesGraines(scenario, premiere + vague, vague2, coeurs, Avancement).Matchs);
                dejaFinis += vague2;
                TimeSpan estimee = TimeSpan.FromTicks((chrono.Elapsed - avant).Ticks / vague2 * total);
                if (estimee >= DureeAPartirDeLaquelleOnPrevient)
                {
                    sortie.WriteLine($"{DebutDeLaLigneDEstimation}environ {Duree(estimee)}, sur {coeurs} {(coeurs > 1 ? "cœurs" : "cœur")}. " +
                                     $"(Estimée d'après la deuxième vague de {vague2} matchs, jouée ensemble ; la première, ralentie par le démarrage, n'est pas comptée. Ce n'est pas une promesse.)");
                    sortie.Flush();
                }
            }
            if (nombre > vague + vague2)
                morceaux.AddRange(LotDeMatchs.JouerLesGraines(scenario, premiere + vague + vague2, nombre - vague - vague2, coeurs, Avancement).Matchs);
            dejaFinis = nombre;
            joues.Add(new MesuresDUnScenario(scenario.Nom, morceaux.ToArray()));
        }
        chrono.Stop();
        var lot = new ResultatDuLot(premiere, nombre, joues);
        MesuresDUnScenario mesures = joues[0];

        // --- Juger et afficher.
        IReadOnlyList<LigneDeVerdict> verdicts = Verdicts.MarquerLesRougesAConfirmer(
            Verdicts.Juger(seuils, lot, preparation.Moteur.EtapeDuMoteur), nombre);
        long anomalies = Verdicts.AnomaliesTechniques(lot);
        string dossier = DossierDuLot(nomDuMoteur, plusieursScenarios ? (seulement != null ? "seulement-" + seulement : "tous") : preparation.Scenario, premiere, derniere);
        int verts = verdicts.Count(v => v.CompteDansLeTotal && v.Verdict == Verdict.Vert);
        int comptes = verdicts.Count(v => v.CompteDansLeTotal);
        bool avecDesPaquets = verdicts.Any(v => v.Seuil.EstUnTestDeSens);

        Dire("");
        foreach (string ligne in RenduDuLot.Tableau(verdicts)) Dire(ligne);
        Dire("");
        Dire(RenduDuLot.Compte(verdicts));
        Dire(RenduDuLot.Controle(anomalies));
        // Le critère « porteur bloqué » (sous R45) ne vaut que pour un moteur qui écrit le porteur dans ses trames.
        if (plusieursScenarios) foreach (string ligne in RenduDuLot.PorteursBloques(lot)) Dire(ligne);
        Dire($"Pour voir un match du lot, par exemple le premier : ./simu rejouer --graine {premiere}{optionMoteur}{optionScenario}");
        Dire(nombre > 1
            ? $"(Toute graine de {premiere} à {derniere} convient. L'empreinte affichée doit être celle de cette graine dans le détail par match.)"
            : "(L'empreinte affichée doit être celle de cette graine dans le détail par match.)");
        Dire($"Détail par match (tableur) : {dossier}/{FichierDuDetail}");
        if (avecDesPaquets) Dire($"Détail par paquet de graines des tests de sens (tableur) : {dossier}/{FichierDesPaquets}");
        Dire($"Ce tableau est enregistré dans : {dossier}/{FichierDuTableau}");
        Dire("");
        Dire("À recopier dans le compteur de cycles :");
        Dire($"  Moteur                   : {nomDuMoteur}, version {preparation.Moteur.Version}");
        Dire(plusieursScenarios
            ? $"  Scénarios                : {noms.Count}, {(seulement != null ? $"ceux du seul test {seulement} (lot partiel)" : "ceux du fichier des seuils")}"
            : $"  Scénario                 : {preparation.Scenario}");
        Dire("  Version du code          : à remplir");
        Dire($"  Empreinte des réglages   : {EmpreintesDesEntrees.Calculer(preparation.Entree(premiere, true)).Reglages}      ({preparation.FichierDesReglages})");
        Dire($"  Empreinte des seuils     : {seuils.Empreinte}      ({fichierDesSeuils})");
        Dire($"  Graines                  : {premiere} à {derniere} ({nombre} {(nombre > 1 ? "matchs" : "match")})");
        Dire($"  Tests verts sur le total : {verts} sur {comptes}");
        Dire($"  Contrôle du code         : anomalies techniques {anomalies}, attendu 0");
        Dire("  Le reste de la ligne du cycle (numéro, date, meilleur nombre atteint, progrès, coût, lien vers le rapport) est tenu par la Qualité.");

        // --- Enregistrer : le tableau et le détail par match. Jamais les journaux.
        string complet = Path.Combine(contexte.Racine, dossier.Replace('/', Path.DirectorySeparatorChar));
        Directory.CreateDirectory(complet);
        var utf8 = new UTF8Encoding(false);
        File.WriteAllText(Path.Combine(complet, FichierDuTableau), string.Join("\n", tableau) + "\n", utf8);
        File.WriteAllText(Path.Combine(complet, FichierDuDetail),
            plusieursScenarios ? RenduDuLot.DetailParMatchDeTousLesScenarios(joues) : RenduDuLot.DetailParMatch(mesures), utf8);
        if (avecDesPaquets) File.WriteAllText(Path.Combine(complet, FichierDesPaquets), RenduDuLot.DetailDesPaquets(verdicts), utf8);

        // Les compteurs hors journal de la course au ballon (R57, tâche 2.1e) : affichés et enregistrés à part, hors du
        // tableau (ils ne sont pas des mesures du journal et ne comptent dans aucun verdict). Somme sur tous les matchs.
        if (!moteursAgents.IsEmpty)
        {
            var somme = new CompteursDeLaCourseAuBallon();
            foreach (MoteurAgents moteurDuMatch in moteursAgents)
                if (moteurDuMatch.CompteursDeCourse is { } c) somme.Ajouter(c);
            // Tâche 2.2, étape 3 : à la suite, les compteurs des joueurs au ballon et des passes coupées, tirés du journal de chaque match.
            IReadOnlyList<string> lignes = LignesDesCompteurs(somme, total).Append("").Concat(RenduDuLot.JoueursAuBallon(lot))
                // Mesures P12 : défense des tirs, lue dans le journal de chaque match. Un signal, jamais un verdict ni un seuil.
                .Append("").Concat(RenduDuLot.DefenseDesTirs(lot.Scenarios.SelectMany(sc => sc.Matchs)))
                // Étape 2.5b : fautes, duels et tacles, avec le repère réel à côté. Un signal, jamais un verdict.
                .Append("").Concat(RenduDuLot.DuelsEtFautes(lot.Scenarios.SelectMany(sc => sc.Matchs))).ToList();
            sortie.WriteLine();
            foreach (string ligne in lignes) sortie.WriteLine(ligne);
            File.WriteAllText(Path.Combine(complet, FichierDesCompteurs), string.Join("\n", lignes) + "\n", utf8);
            sortie.WriteLine($"Ces compteurs sont enregistrés dans : {dossier}/{FichierDesCompteurs}");
        }

        // La durée est seule sur sa ligne, tout à la fin, et n'est pas enregistrée : c'est la seule chose qui varie.
        sortie.WriteLine();
        sortie.WriteLine($"{DebutDeLaLigneDeDuree}{Duree(chrono.Elapsed)}, sur {coeurs} {(coeurs > 1 ? "cœurs" : "cœur")}. " +
                         "(Cette ligne varie d'une machine à l'autre ; tout le reste doit être identique.)");

        return anomalies == 0 ? Application.CodeReussite : Application.CodeErreur;
    }

    /// <summary>Le fichier des compteurs hors journal de la course au ballon (R57, tâche 2.1e), à côté du tableau.</summary>
    public const string FichierDesCompteurs = "compteurs-course-au-ballon.txt";

    /// <summary>
    /// Les lignes des compteurs hors journal (R57, variante 2.1e) : choix « attend » et « attaque » par motif, au sol puis
    /// en l'air, le troisième cas, et le filet « en retard », en total et par match.
    /// </summary>
    public static IReadOnlyList<string> LignesDesCompteurs(CompteursDeLaCourseAuBallon c, int matchs)
    {
        string ParMatch(long n) => (n / (double)matchs).ToString("0.00", System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',');
        var lignes = new List<string>
        {
            $"Compteurs hors journal de la course au ballon (R57, tâche 2.1e), sur {matchs} matchs (total, puis par match) :",
        };
        foreach (bool enLAir in new[] { false, true })
            foreach (string motif in CompteursDeLaCourseAuBallon.Motifs)
            {
                long attend = c.Choix(motif, enLAir, "attend"), attaque = c.Choix(motif, enLAir, "attaque");
                lignes.Add($"  {(enLAir ? "en l'air" : "au sol  ")}  {motif,-12}  attend {attend} ({ParMatch(attend)})   attaque {attaque} ({ParMatch(attaque)})");
            }
        lignes.Add($"  au sol, « attend » du troisième cas : {c.TroisiemeCas} ({ParMatch(c.TroisiemeCas)})");
        lignes.Add($"  filet « en retard » : {c.Filet} déclenchements ({ParMatch(c.Filet)} par match ; cible 0)");
        return lignes;
    }

    private static string Duree(TimeSpan duree)
    {
        long secondes = (long)duree.TotalSeconds;
        if (secondes < 60) return $"{secondes} s";
        return $"{secondes / 60} min {secondes % 60} s";
    }

    private static bool QueDesChiffres(string texte) => texte.Length > 0 && texte.Length <= 18 && texte.All(c => c >= '0' && c <= '9');

    private static int LireLeNombreDeMatchs(string? texte)
    {
        const string exemple = "Exemple : ./simu lot --matchs 1000";
        if (texte == null)
            throw new ErreurDeCommande(
                "Il manque le nombre de matchs.\n" +
                $"Écris-le après {OptionMatchs}.\n" + exemple);
        if (!QueDesChiffres(texte))
            throw new ErreurDeCommande(
                $"Le nombre de matchs « {texte} » n'est pas un nombre entier.\n" +
                "Écris-le en chiffres seulement, sans espace, sans point et sans virgule.\n" + exemple);
        long nombre = long.Parse(texte);
        if (nombre < 1 || nombre > NombreMaxDeMatchs)
            throw new ErreurDeCommande(
                $"Le nombre de matchs « {texte} » n'est pas accepté.\n" +
                $"Un lot joue entre 1 et {NombreMaxDeMatchs} matchs.\n" + exemple);
        return (int)nombre;
    }

    private static long LireLaPremiereGraine(string? texte, int nombre)
    {
        const string exemple = "Exemple : ./simu lot --matchs 1000 --premiere-graine 2001";
        if (texte == null) return 1;
        if (!QueDesChiffres(texte))
            throw new ErreurDeCommande(
                $"La première graine « {texte} » n'est pas un nombre entier positif.\n" +
                "Écris-la en chiffres seulement, sans espace, sans point et sans virgule.\n" + exemple);
        long premiere = long.Parse(texte);
        if (premiere > Hasard.GraineMax - nombre + 1)
            throw new ErreurDeCommande(
                $"La première graine « {texte} » est trop grande pour un lot de {nombre} matchs.\n" +
                $"La dernière graine du lot ne doit pas dépasser {Hasard.GraineMax}.\n" + exemple);
        return premiere;
    }
}
