using System.Diagnostics;
using System.Text;
using Jeu.Donnees;
using Jeu.Lot;
using Jeu.Match.Agents;
using Jeu.Match.Agents.Decision;
using Jeu.Match.Contrat;
using Jeu.Mesures;

namespace Jeu.Commande.Commandes;

/// <summary>
/// « ./simu lot --differencie » : le tableau de bord du chantier 0 de l'audit du 2026-12-20. Joue le scénario « differencie »
/// (donnees/mesure/differencie.json : une équipe forte au pressing haut contre une équipe faible en bloc bas) sur une suite de graines,
/// et mesure par possession, par première touche, par tir, par passe, par duel. C'est un OUTIL : il ne change aucune règle du moteur,
/// ne juge rien contre un seuil, et le journal et l'empreinte de chaque match sont ceux du match joué sans lui.
/// Avec « --avec-pressing-sur-la-passe » (chantier 1, R126 à R130, éteint dans le jeu), les mêmes matchs sont joués règles
/// allumées, pour comparer : le rapport le dit en tête et s'enregistre dans un autre dossier que celui du jeu tel qu'il est.
/// De même avec « --avec-tir-et-gardien » (chantier 2, R131 à R139, éteint dans le jeu).
/// </summary>
public static class LotDifferencie
{
    public static string Scenario => System.Environment.GetEnvironmentVariable("SIMU_SCENARIO") ?? "differencie";
    public const string FichierDuRapport = "rapport.txt";
    public const string FichierDuDetail = "matchs.csv";

    public static string Dossier(long premiere, long derniere, bool avecPressingSurLaPasse = false, bool avecTirEtGardien = false, bool avecValeurDuJeu = false,
        bool avecFermetureDesLignes = false, bool avecSortirOuTenir = false, bool avecDefenseCollective = false, bool avecCorrectionsDuDiagnostic = false, bool avecSortieGardee = false,
        bool avecValeurDeLaPossession = false, bool avecContactsEtDuels = false, bool avecJeuOuvert = false, bool avecLot12 = false, bool avecLot13 = false, bool avecLot14 = false, bool avecLot14b = false, bool avecLot15 = false) =>
        $"sorties/lots/lot-agents-differencie{(avecPressingSurLaPasse ? "-pressing-sur-la-passe" : "")}{(avecTirEtGardien ? "-tir-et-gardien" : "")}{(avecValeurDuJeu ? "-valeur-du-jeu" : "")}"
        + $"{(avecFermetureDesLignes ? "-fermeture-des-lignes" : "")}{(avecSortirOuTenir ? "-sortir-ou-tenir" : "")}{(avecDefenseCollective ? "-defense-collective" : "")}{(avecCorrectionsDuDiagnostic ? "-corrections-du-diagnostic" : "")}{(avecSortieGardee ? "-sortie-gardee" : "")}{(avecValeurDeLaPossession ? "-valeur-de-la-possession" : "")}{(avecContactsEtDuels ? "-contacts-et-duels" : "")}{(avecJeuOuvert ? "-jeu-ouvert" : "")}{(avecLot12 ? "-lot-12" : "")}{(avecLot13 ? "-lot-13" : "")}{(avecLot14 ? "-lot-14" : "")}{(avecLot14b ? "-lot-14b" : "")}{(avecLot15 ? "-lot-15" : "")}-graines-{premiere}-a-{derniere}";

    /// <summary>Les décisions du porteur d'un match, lues par l'observateur des notes (hors journal : l'empreinte ne change pas).</summary>
    internal static DecisionLue Lire(DecisionNotee d)
    {
        OptionNotee? tir = d.Options.FirstOrDefault(o => o.Option == DecisionDesJoueurs.OptionTir);
        // Le moteur nomme ses équipes « A » et « B » (comme le journal) : toute autre étiquette est une erreur du code, pas un choix.
        char equipe = d.Equipe == "A" ? 'A' : d.Equipe == "B" ? 'B'
            : throw new InvalidOperationException($"Équipe inattendue dans une décision du porteur : « {d.Equipe} » (attendu « A » ou « B »).");
        return new DecisionLue(d.Pas, equipe, d.Numero, d.Pression, d.AdversaireLePlusProche, d.Possession, d.Cas, d.Choix, tir?.Reussite);
    }

    public static int Executer(Contexte contexte, Arguments lus, int nombre, long premiere, Func<string, IMoteurDeMatch> nouveauMoteur, string exemple)
    {
        long derniere = premiere + nombre - 1;
        bool avecPressing = lus.Drapeau(CommandeMatch.DrapeauAvecPressingSurLaPasse);
        bool avecTirEtGardien = lus.Drapeau(CommandeMatch.DrapeauAvecTirEtGardien);
        bool avecValeurDuJeu = lus.Drapeau(CommandeMatch.DrapeauAvecValeurDuJeu);
        bool avecFermeture = lus.Drapeau(CommandeMatch.DrapeauAvecFermetureDesLignes);
        bool avecSortirOuTenir = lus.Drapeau(CommandeMatch.DrapeauAvecSortirOuTenir);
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
        if (!new DonneesDuJeu(contexte.Racine).ScenariosDeMesure().Contains(Scenario))
            throw new ErreurDeCommande(
                $"Le scénario de mesure « {Scenario} » est introuvable : le fichier {DonneesDuJeu.DossierDesScenariosDeMesure}/{Scenario}.json manque.\n" +
                "Remets-le (il fait partie du dépôt), ou joue un lot ordinaire.\nExemple : ./simu lot --matchs 1 --seulement ETA1");
        PreparationDuMatch prep = PreparationDuMatch.PreparerUnScenarioDeMesure(contexte.Racine, Scenario, exemple);
        ScenarioLu scenario = new DonneesDuJeu(contexte.Racine).LireScenarioDeMesure(prep.Moteur.Nom, Scenario);
        string nomA = prep.Equipes.A.Nom, nomB = prep.Equipes.B.Nom;

        TextWriter sortie = contexte.Sortie;
        var rapport = new List<string>();
        void Dire(string ligne) { sortie.WriteLine(ligne); rapport.Add(ligne); }
        Dire($"Lot différencié : {nombre} {(nombre > 1 ? "matchs" : "match")}, graines {premiere} à {derniere}, moteur {prep.Moteur.Nom} version {prep.Moteur.Version}, scénario {Scenario}");
        Dire($"Équipes : A = {scenario.EquipeA} avec la tactique {scenario.TactiqueA} ; B = {scenario.EquipeB} avec la tactique {scenario.TactiqueB}");
        Dire($"Réglages lus dans : {prep.FichierDesReglages}  (rien n'est changé : c'est un outil de mesure)");
        if (avecPressing)
            Dire($"Pressing sur la passe (R126 à R130) allumé par l'option {CommandeMatch.DrapeauAvecPressingSurLaPasse} : éteint dans le jeu, ces matchs ne sont pas ceux du jeu. Pour comparer, relance la même commande sans cette option.");
        if (avecTirEtGardien)
            Dire($"Tir et gardien (R131 à R139) allumés par l'option {CommandeMatch.DrapeauAvecTirEtGardien} : éteints dans le jeu, ces matchs ne sont pas ceux du jeu. Pour comparer, relance la même commande sans cette option.");
        if (avecValeurDuJeu)
            Dire($"Valeur du jeu (R140 à R148) allumée par l'option {CommandeMatch.DrapeauAvecValeurDuJeu} : éteinte dans le jeu, ces matchs ne sont pas ceux du jeu. Pour comparer, relance la même commande sans cette option.");
        if (avecFermeture)
            Dire($"Fermeture des lignes (R116 à R118) allumée par l'option {CommandeMatch.DrapeauAvecFermetureDesLignes} : éteinte dans le jeu, ces matchs ne sont pas ceux du jeu. Pour comparer, relance la même commande sans cette option.");
        if (avecSortirOuTenir)
            Dire($"Sortir ou tenir (R119 à R125) allumé par l'option {CommandeMatch.DrapeauAvecSortirOuTenir} : éteint dans le jeu, ces matchs ne sont pas ceux du jeu. Pour comparer, relance la même commande sans cette option.");
        if (avecDefenseCollective)
            Dire($"Défense collective (R149 à R157, avec les lots 1 et 2, R116 à R125) allumée par l'option {CommandeMatch.DrapeauAvecDefenseCollective} : éteinte dans le jeu, ces matchs ne sont pas ceux du jeu. Pour comparer, relance la même commande sans cette option.");
        if (avecCorrections)
            Dire(CommandeMatch.LigneDesCorrectionsAllumees("ces matchs ne sont pas ceux du jeu. Pour comparer, relance la même commande sans cette option."));
        if (avecSortieGardee)
            Dire(CommandeMatch.LigneDeLaSortieGardeeAllumee("Pour comparer, relance la même commande sans cette option."));
        if (avecValeurDeLaPossession)
            Dire(CommandeMatch.LigneDeLaValeurDeLaPossessionAllumee("ces matchs ne sont pas ceux du jeu. Pour comparer, relance la même commande sans cette option."));
        if (avecContactsEtDuels)
            Dire(CommandeMatch.LigneDesContactsEtDuelsAllumes("ces matchs ne sont pas ceux du jeu. Pour comparer, relance la même commande sans cette option."));
        if (avecJeuOuvert)
            Dire(CommandeMatch.LigneDuJeuOuvertAllume("ces matchs ne sont pas ceux du jeu. Pour comparer, relance la même commande sans cette option."));
        if (avecLot12)
            Dire(CommandeMatch.LigneDuLot12Allume("ces matchs ne sont pas ceux du jeu. Pour comparer, relance la même commande sans cette option."));
        if (avecLot13)
            Dire(CommandeMatch.LigneDuLot13Allume("ces matchs ne sont pas ceux du jeu. Pour comparer, relance la même commande sans cette option."));
        if (avecLot14)
            Dire(CommandeMatch.LigneDuLot14Allume("ces matchs ne sont pas ceux du jeu. Pour comparer, relance la même commande sans cette option."));
        if (avecLot14b)
            Dire(CommandeMatch.LigneDuLot14bAllume(prep.Reglages.Demander(Jeu.Match.Agents.Etat.ModeleDuTir.ReglageDuCoefficientDeDispersion), "ces matchs ne sont pas ceux du jeu. Pour comparer, relance la même commande sans cette option."));
        if (avecLot15)
            Dire(CommandeMatch.LigneDuLot15Allume("ces matchs ne sont pas ceux du jeu. Pour comparer, relance la même commande sans cette option."));
        sortie.Flush();

        int coeurs = Environment.ProcessorCount;
        IReadOnlyList<int> jalons = LotDeMatchs.JalonsDAvancement(nombre);
        var resultats = new MatchDifferencie[nombre];
        var verrou = new object();
        int finis = 0;
        bool gardienProvisoire = false;
        var chrono = Stopwatch.StartNew();
        try
        {
            Parallel.For(0, nombre, new ParallelOptions { MaxDegreeOfParallelism = coeurs }, i =>
            {
                long graine = premiere + i;
                IMoteurDeMatch moteur = nouveauMoteur(prep.Moteur.Nom);
                var decisions = new List<DecisionLue>();
                if (moteur is MoteurAgents agents)
                {
                    agents.NotesDuPorteur = d => decisions.Add(Lire(d));
                    // Un moteur neuf par match : rien à rendre éteint ensuite.
                    agents.AvecPressingSurLaPasse = avecPressing;
                    agents.AvecTirEtGardien = avecTirEtGardien;
                    agents.AvecValeurDuJeu = avecValeurDuJeu;
                    agents.AvecFermetureDesLignes = avecFermeture;
                    agents.AvecSortirOuTenir = avecSortirOuTenir;
                    if (avecDefenseCollective) CommandeMatch.AllumerLaDefenseCollective(agents);
                    agents.AvecCorrectionsDuDiagnostic = avecCorrections;
                    agents.AvecSortieGardee = avecSortieGardee;
                    agents.AvecValeurDeLaPossession = avecValeurDeLaPossession;
                    agents.AvecContactsEtDuels = avecContactsEtDuels;
                    agents.AvecJeuOuvert = avecJeuOuvert;
                    agents.AvecLot12 = avecLot12;
                    agents.AvecLot13 = avecLot13;
                    agents.AvecLot14 = avecLot14;
                    agents.AvecPrecisionEtalonnee = avecLot14b;
                    if (avecLot15) agents.AvecLot15 = true;
                }
                var collecteur = new MesuresDeJeu.Collecteur();
                string? empreinte = null;
                foreach (LigneEcrite ligne in JournalDuMatch.Jouer(moteur, prep.Entree(graine, ecrireLesPositions: true)))
                {
                    collecteur.Lire(ligne.Ligne);
                    if (ligne.Ligne is Entete e && e.Facultatifs.GardienProvisoire == true) gardienProvisoire = true;
                    if (ligne.Ligne is Fin f) empreinte = f.Empreinte;
                }
                var supplementaires = new Dictionary<string, long>();
                if (moteur is MoteurAgents { CompteursDeLaDesignation: { } c })
                {
                    supplementaires["designation.pas_en_cadrage"] = CompteursDeLaDesignation.Match(c.PasEnCadrage);
                    supplementaires["designation.cadreurs_depasses"] = CompteursDeLaDesignation.Match(c.CadreursDepasses);
                    supplementaires["designation.allers_retours"] = CompteursDeLaDesignation.Match(c.AllersRetours);
                    supplementaires["designation.changements"] = c.Changements(0) + c.Changements(1);
                }
                // Chantier 1 : les compteurs (a) à (d) du pressing sur la passe, relevés règles allumées ou éteintes.
                if (moteur is MoteurAgents { CompteursDuPressingSurLaPasse: { } p })
                {
                    supplementaires["pressing_passe.passes_au_sol"] = p.PassesAuSol;
                    supplementaires["pressing_passe.passes_avec_un_designe"] = p.PassesAvecUnDesigne;
                    supplementaires["pressing_passe.premieres_decisions"] = p.DistancesALaPremiereDecision.Nombre;
                    supplementaires["pressing_passe.premieres_decisions_proches"] = p.PremieresDecisionsProches;
                    supplementaires["pressing_passe.premieres_decisions_sans_pression"] = p.PremieresDecisionsSansPression;
                    supplementaires["pressing_passe.changements_en_vol"] = p.ChangementsEnVolParLeCasC + p.ChangementsEnVolFauteDeTemps + p.ChangementsEnVolAutres;
                    supplementaires["pressing_passe.changements_en_vol_faute_de_temps"] = p.ChangementsEnVolFauteDeTemps;
                    supplementaires["pressing_passe.changements_faute_de_couverture"] = p.ChangementsFauteDeCouverture;
                }
                // Chantier 2 : les compteurs (b) à (e) du tir et du gardien, relevés règles allumées ou éteintes.
                if (moteur is MoteurAgents { CompteursDuTirEtDuGardien: { } tg })
                {
                    supplementaires["tir_gardien.tirs"] = tg.Tirs;
                    supplementaires["tir_gardien.tirs_du_pied_faible"] = tg.TirsDuPiedFaible;
                    foreach (((string part, string surface, string issue), long nombreDeTirs) in tg.TirsParVitesseEtSurface)
                        supplementaires[$"tir_gardien.part_{part.Replace(',', '_')}.{surface}.{issue}"] = nombreDeTirs;
                    string[] hauteurs = { "bas", "mi", "haut" };
                    for (int h = 0; h < hauteurs.Length; h++)
                    {
                        supplementaires[$"tir_gardien.cadres_{hauteurs[h]}"] = tg.CadresParHauteur[h];
                        supplementaires[$"tir_gardien.arrets_{hauteurs[h]}"] = tg.ArretsParHauteur[h];
                    }
                    for (int h = 0; h < tg.CarteDesVisees.Length; h++)
                        for (int k = 0; k < tg.CarteDesVisees[h].Length; k++)
                            supplementaires[$"tir_gardien.visee_h{h}_k{k}"] = tg.CarteDesVisees[h][k];
                    supplementaires["tir_gardien.visees_hors_carte"] = tg.ViseesHorsCarte;
                    for (int t = 0; t < tg.AvanceeDuGardien.Length; t++)
                        supplementaires[$"tir_gardien.avancee_tranche_{t}"] = tg.AvanceeDuGardien[t];
                    supplementaires["tir_gardien.pas_en_fermeture"] = tg.PasEnFermeture;
                    supplementaires["tir_gardien.pas_en_sortie"] = tg.PasEnSortie;
                    supplementaires["tir_gardien.ballons_pris_en_sortie"] = tg.BallonsPrisEnSortie;
                }
                // Chantier 3 : les compteurs (a), (c) et (e) de la valeur du jeu, relevés règles allumées ou éteintes.
                if (moteur is MoteurAgents { CompteursDeLaValeurDuJeu: { } vj })
                {
                    supplementaires["valeur_du_jeu.decisions"] = vj.Decisions;
                    foreach ((string option, long fois) in vj.Evaluees) supplementaires[$"valeur_du_jeu.evaluee.{option}"] = fois;
                    foreach ((string option, long fois) in vj.Choisies) supplementaires[$"valeur_du_jeu.choisie.{option}"] = fois;
                    supplementaires["valeur_du_jeu.temporisations_par_attente"] = vj.TemporisationsParAttente;
                    supplementaires["valeur_du_jeu.tirs"] = vj.Tirs;
                    supplementaires["valeur_du_jeu.tirs_hors_surface"] = vj.TirsHorsSurface;
                    supplementaires["valeur_du_jeu.tirs_a_la_premiere_decision"] = vj.TirsALaPremiereDecision;
                    supplementaires["valeur_du_jeu.tirs_de_repli"] = vj.TirsDeRepli;
                    foreach ((string composante, long fois) in vj.ComposanteAuTir) supplementaires[$"valeur_du_jeu.composante_au_tir.{composante}"] = fois;
                    supplementaires["valeur_du_jeu.lieux_evalues"] = vj.LieuxEvalues;
                    supplementaires["valeur_du_jeu.chances_de_lieu"] = vj.ChancesDeLieu;
                    supplementaires["valeur_du_jeu.chances_de_la_perte"] = vj.ChancesDeLaPerte;
                    supplementaires["valeur_du_jeu.lectures_sans_candidat"] = vj.LecturesSansCandidat;
                    supplementaires["valeur_du_jeu.lectures_avec_candidat"] = vj.LecturesAvecCandidat;
                }
                // Chantier 4 : les compteurs (a) à (e) et (g) de la défense collective, relevés règles allumées ou éteintes.
                if (moteur is MoteurAgents { CompteursDeLaDefenseCollective: { } dc })
                    foreach ((string cle, long valeur) in dc.EnEntiers()) supplementaires[Jeu.Match.Agents.Etat.CompteursDeLaDefenseCollective.Prefixe + cle] = valeur;
                // Lot de corrections du diagnostic : les compteurs (a) à (d), relevés règles allumées ou éteintes.
                if (moteur is MoteurAgents { CompteursDesCorrectionsDuDiagnostic: { } cd })
                    foreach ((string cle, long valeur) in cd.EnEntiers()) supplementaires[Jeu.Match.Agents.Etat.CompteursDesCorrectionsDuDiagnostic.Prefixe + cle] = valeur;
                // Lot « valeur de la possession » : les compteurs (a) à (f), relevés règles allumées ou éteintes.
                if (moteur is MoteurAgents { CompteursDeLaValeurDeLaPossession: { } vp })
                    foreach ((string cle, long valeur) in vp.EnEntiers()) supplementaires[CompteursDeLaValeurDeLaPossession.Prefixe + cle] = valeur;
                // Chantier 5 : les compteurs (a) à (d) des contacts et duels, relevés règles allumées ou éteintes.
                if (moteur is MoteurAgents { CompteursDesContactsEtDuels: { } ced })
                    foreach ((string cle, long valeur) in ced.EnEntiers()) supplementaires[Jeu.Match.Agents.Etat.CompteursDesContactsEtDuels.Prefixe + cle] = valeur;
                // Lot « jeu ouvert » : les compteurs que seul le moteur sait, relevés règles allumées seulement (éteintes, tout y est nul).
                if (moteur is MoteurAgents { CompteursDuJeuOuvert: { Regles.UneRegleAllumee: true } cjo })
                    foreach ((string cle, long valeur) in cjo.EnEntiers()) supplementaires[Jeu.Match.Agents.Etat.CompteursDuJeuOuvert.Prefixe + cle] = valeur;
                // Lot 12 : les compteurs que seul le moteur sait, relevés règles allumées seulement.
                if (moteur is MoteurAgents { CompteursDuLot12: { Regles.UneRegleAllumee: true } c12 })
                    foreach ((string cle, long valeur) in c12.EnEntiers()) supplementaires[Jeu.Match.Agents.Etat.CompteursDuLot12.Prefixe + cle] = valeur;
                // Lot 13 : de même (lot éteint, les mêmes compteurs se lisent avec le programme de mesure : c'est l'« avant »).
                if (moteur is MoteurAgents { CompteursDuLot13: { Regles.UneRegleAllumee: true } c13 })
                    foreach ((string cle, long valeur) in c13.EnEntiers()) supplementaires[Jeu.Match.Agents.Etat.CompteursDuLot13.Prefixe + cle] = valeur;
                // Lot 14 : de même (lot éteint, ses compteurs se lisent avec le programme de mesure : ce sont les causes du diagnostic).
                if (moteur is MoteurAgents { CompteursDuLot14: { Regles.UneRegleAllumee: true } c14 })
                    foreach ((string cle, long valeur) in c14.EnEntiers()) supplementaires[Jeu.Match.Agents.Etat.CompteursDuLot14.Prefixe + cle] = valeur;
                // Lot 15 : de même (lot éteint, ses compteurs marqués * se lisent avec le programme de mesure).
                if (moteur is MoteurAgents { CompteursDuLot15: { Regles.UneRegleAllumee: true } c15 })
                    foreach ((string cle, long valeur) in c15.EnEntiers()) supplementaires[Jeu.Match.Agents.Etat.CompteursDuLot15.Prefixe + cle] = valeur;
                resultats[i] = new MatchDifferencie(collecteur.Terminer(decisions, supplementaires), empreinte ?? "");
                lock (verrou)
                {
                    finis++;
                    if (jalons.Contains(finis)) { sortie.WriteLine($"Avancement : {finis} / {nombre}"); sortie.Flush(); }
                }
            });
        }
        catch (AggregateException e) when (e.InnerExceptions.Count > 0)
        {
            System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(e.InnerExceptions[0]).Throw();
        }
        chrono.Stop();

        Dire("");
        foreach (string ligne in RenduDuLotDifferencie.Rapport(resultats, nomA, nomB, gardienProvisoire)) Dire(ligne);
        long anomalies = resultats.Sum(m => m.Mesures.Compte("anomalies_techniques"));
        Dire("");
        Dire(anomalies == 0
            ? "Contrôle du code : anomalies techniques 0, attendu 0. CORRECT"
            : $"Contrôle du code : anomalies techniques {anomalies}, attendu 0. DÉFAUT : c'est un défaut du code, pas du football. Copie ce rapport et donne-le au CEO.");
        Dire($"Le scénario « {Scenario} » est un scénario de mesure : `./simu rejouer` ne le connaît pas. L'empreinte de chaque graine est dans {FichierDuDetail}.");

        string dossier = Dossier(premiere, derniere, avecPressing, avecTirEtGardien, avecValeurDuJeu, avecFermeture, avecSortirOuTenir, avecDefenseCollective, avecCorrections, avecSortieGardee, avecValeurDeLaPossession, avecContactsEtDuels, avecJeuOuvert, avecLot12, avecLot13, avecLot14, avecLot14b, avecLot15);
        string complet = Path.Combine(contexte.Racine, dossier.Replace('/', Path.DirectorySeparatorChar));
        Directory.CreateDirectory(complet);
        var utf8 = new UTF8Encoding(false);
        Dire($"Ce rapport est enregistré dans : {dossier}/{FichierDuRapport}");
        Dire($"Détail par match (tableur) : {dossier}/{FichierDuDetail}");
        File.WriteAllText(Path.Combine(complet, FichierDuRapport), string.Join("\n", rapport) + "\n", utf8);
        File.WriteAllText(Path.Combine(complet, FichierDuDetail), RenduDuLotDifferencie.DetailParMatch(resultats), utf8);

        // La durée est seule sur sa ligne, tout à la fin, et n'est pas enregistrée : c'est la seule chose qui varie.
        sortie.WriteLine();
        sortie.WriteLine($"{CommandeLot.DebutDeLaLigneDeDuree}{Duree(chrono.Elapsed)}, sur {coeurs} {(coeurs > 1 ? "cœurs" : "cœur")}. (Cette ligne varie d'une machine à l'autre ; tout le reste doit être identique.)");
        return anomalies == 0 ? Application.CodeReussite : Application.CodeErreur;
    }

    private static string Duree(TimeSpan duree)
    {
        long secondes = (long)duree.TotalSeconds;
        return secondes < 60 ? $"{secondes} s" : $"{secondes / 60} min {secondes % 60} s";
    }
}
