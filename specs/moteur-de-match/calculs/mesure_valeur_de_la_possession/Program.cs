using System.Diagnostics;
using Jeu.Commande;
using Jeu.Commande.Commandes;
using Jeu.Lot;
using Jeu.Match.Agents;
using Jeu.Match.Agents.Decision;
using Jeu.Match.Contrat;
using Jeu.Mesures;

// Programme de mesure du lot « valeur de la possession » (R164 à R169), gardé avec la spécification
// specs/moteur-de-match/09-lot-valeur-de-la-possession.md (section 7, « Mesure »). Il ne change rien au jeu : il joue des
// matchs avec les interrupteurs choisis UN PAR UN (ce que « ./simu » ne sait pas faire : son option allume les six), sur le
// scénario « base » ou « differencie », et écrit le même rapport que « ./simu lot --differencie » (mêmes fonctions).
// Il sert aux ablations (E4 sans R164, sans R165…) et au lot « base » de 10 graines.
//
// À lancer depuis la racine du dépôt :
//   dotnet build -c Release specs/moteur-de-match/calculs/mesure_valeur_de_la_possession --artifacts-path /tmp/mesure-possession
//   dotnet /tmp/mesure-possession/bin/mesure_valeur_de_la_possession/release/mesure_valeur_de_la_possession.dll jeu base 1 10 e3,lot
// Arguments : <dossier jeu> <base|differencie> <première graine> <dernière graine> <règles> [sans-reductions] [chrono]
// Règles, séparées par des virgules : « e3 » (chantiers 1 à 4 et corrections du diagnostic, sans R161), « lot » (R164 à R169
// et le duel prévu « comme le moteur »), puis « -164 » … « -169 » pour en éteindre une, « +164 » … « +169 » pour en allumer
// une seule ; « +dp » et « -dp » allument et éteignent le duel prévu « comme le moteur » (reprise du 2026-12-21, DP1 à DP5).
// Chantier 5, « contacts et duels » (specs/moteur-de-match/10-chantier-5-contacts-et-duels.md, étape 3, « Mesure ») : « c5 »
// allume R170 à R173, « -170 » … « -173 » en éteint une, « +170 » … « +173 » en allume une seule ; le rapport porte alors le
// bloc « Contacts et duels ». Exemple, E5 sans R164 sur 20 graines :
//   dotnet /tmp/mesure-possession/bin/mesure_valeur_de_la_possession/release/mesure_valeur_de_la_possession.dll jeu differencie 1 20 e3,+166,+167,+dp,+168,+169,+165,c5
// « chrono » (reprise, R.3) : relève en plus le temps de calcul par fonction (ligne « Temps de calcul par match » du compteur
// (f)) ; l'empreinte de chaque graine est la même avec ou sans. Le temps par match se lit à côté de chaque empreinte.
if (args.Length < 5)
{
    Console.Error.WriteLine("Arguments : <dossier jeu> <base|differencie> <première graine> <dernière graine> <règles> [sans-reductions] [chrono]");
    Console.Error.WriteLine("Exemple : dotnet mesure_valeur_de_la_possession.dll jeu base 1 10 e3,lot,-164");
    return 1;
}
string racine = Path.GetFullPath(args[0]);
string scenario = args[1];
long premiere = long.Parse(args[2]), derniere = long.Parse(args[3]);
string[] regles = args[4].Split(',', StringSplitOptions.RemoveEmptyEntries);
bool sansReductions = args.Skip(5).Contains("sans-reductions");
bool chronometre = args.Skip(5).Contains("chrono");
int nombre = (int)(derniere - premiere + 1);

PreparationDuMatch Preparer() => scenario == "differencie"
    ? PreparationDuMatch.PreparerUnScenarioDeMesure(racine, "differencie", "x")
    : PreparationDuMatch.Preparer(racine, null, null);

MoteurAgents Moteur()
{
    // Le moteur n'a pas d'horloge (elle y est interdite) : pour le relevé « chrono », ce programme lui en prête une, par
    // match, qui rend des millionièmes de seconde. Elle ne nourrit que les temps hors journal du compteur (f).
    Func<long>? horloge = null;
    if (chronometre)
    {
        var montre = Stopwatch.StartNew();
        horloge = () => montre.ElapsedTicks * 1_000_000L / Stopwatch.Frequency;
    }
    var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus) { SansReductionsDeLaPossession = sansReductions, ChronometreDeLaPossession = horloge };
    foreach (string r in regles)
        switch (r)
        {
            case "e3":
                m.AvecPressingSurLaPasse = true; m.AvecTirEtGardien = true; m.AvecValeurDuJeu = true;
                CommandeMatch.AllumerLaDefenseCollective(m); m.AvecCorrectionsDuDiagnostic = true; break;
            case "lot": m.AvecValeurDeLaPossession = true; break;
            case "+164": m.AvecPossessionAPlusieursCoups = true; break;
            case "+165": m.AvecMemeTirPartout = true; break;
            case "+166": m.AvecConduiteCommeLeDuel = true; break;
            case "+167": m.AvecAttenteCommeLeDuel = true; break;
            case "+168": m.AvecTirQuiConsommeLaPossession = true; break;
            case "+169": m.AvecAttenteSansLeMemeTir = true; break;
            case "-164": m.AvecPossessionAPlusieursCoups = false; break;
            case "-165": m.AvecMemeTirPartout = false; break;
            case "-166": m.AvecConduiteCommeLeDuel = false; break;
            case "-167": m.AvecAttenteCommeLeDuel = false; break;
            case "-168": m.AvecTirQuiConsommeLaPossession = false; break;
            case "-169": m.AvecAttenteSansLeMemeTir = false; break;
            case "+dp": m.AvecDuelPrevuCommeLeMoteur = true; break;
            case "-dp": m.AvecDuelPrevuCommeLeMoteur = false; break;
            case "c5": m.AvecContactsEtDuels = true; break;
            case "+170": m.AvecTeteASaPortee = true; break;
            case "+171": m.AvecPremierContactDispute = true; break;
            case "+172": m.AvecFauteSurDribble = true; break;
            case "+173": m.AvecFauteAerienne = true; break;
            case "-170": m.AvecTeteASaPortee = false; break;
            case "-171": m.AvecPremierContactDispute = false; break;
            case "-172": m.AvecFauteSurDribble = false; break;
            case "-173": m.AvecFauteAerienne = false; break;
            default: throw new ArgumentException("Règle inconnue : « " + r + " ». Attendu : e3, lot, +164 à +169, -164 à -169, +dp, -dp, c5, +170 à +173, -170 à -173. Exemple : e3,lot,c5,-172");
        }
    return m;
}

// La même lecture que LotDifferencie.Lire (hors journal : l'empreinte ne change pas).
static DecisionLue Lire(DecisionNotee d)
{
    OptionNotee? tir = d.Options.FirstOrDefault(o => o.Option == DecisionDesJoueurs.OptionTir);
    return new DecisionLue(d.Pas, d.Equipe == "A" ? 'A' : 'B', d.Numero, d.Pression, d.AdversaireLePlusProche, d.Possession, d.Cas, d.Choix, tir?.Reussite);
}

PreparationDuMatch entete = Preparer();
Console.WriteLine($"Mesure : scénario {scenario}, graines {premiere} à {derniere}, règles {string.Join(",", regles)}{(sansReductions ? ", sans les réductions exactes" : "")}{(chronometre ? ", avec le chronomètre par fonction" : "")}");
var resultats = new MatchDifferencie[nombre];
var durees = new double[nombre];
// Chaque anomalie technique (un geste que la Physique refuse), écrite en clair sous les empreintes : attendu aucune.
var anomaliesLues = new List<string>[nombre];
var total = Stopwatch.StartNew();
Parallel.For(0, nombre, new ParallelOptions { MaxDegreeOfParallelism = Environment.ProcessorCount }, i =>
{
    long graine = premiere + i;
    PreparationDuMatch prep = Preparer();
    MoteurAgents m = Moteur();
    var decisions = new List<DecisionLue>();
    m.NotesDuPorteur = d => decisions.Add(Lire(d));
    var collecteur = new MesuresDeJeu.Collecteur();
    string empreinte = "";
    var chrono = Stopwatch.StartNew();
    foreach (LigneEcrite ligne in JournalDuMatch.Jouer(m, prep.Entree(graine, ecrireLesPositions: true)))
    {
        collecteur.Lire(ligne.Ligne);
        if (ligne.Ligne is Fin f) empreinte = f.Empreinte;
        if (ligne.Ligne is Evenement { Genre: "anomalie_technique" } a)
            (anomaliesLues[i] ??= new List<string>()).Add($"graine {graine}, pas {a.Pas}, {a.Equipe}{a.Joueur} : " + string.Join(" ; ", a.ChampsPropres.Select(c => $"{c.Nom} = {c.Valeur.EnJson()}")));
    }
    durees[i] = chrono.Elapsed.TotalSeconds;
    // Les mêmes compteurs hors journal que « ./simu lot --differencie » (voir LotDifferencie.Executer), sauf la carte du
    // tir et du gardien (chantier 2), que ce programme ne relève pas.
    var supplementaires = new Dictionary<string, long>();
    if (m.CompteursDeLaDesignation is { } c)
    {
        supplementaires["designation.pas_en_cadrage"] = CompteursDeLaDesignation.Match(c.PasEnCadrage);
        supplementaires["designation.cadreurs_depasses"] = CompteursDeLaDesignation.Match(c.CadreursDepasses);
        supplementaires["designation.allers_retours"] = CompteursDeLaDesignation.Match(c.AllersRetours);
        supplementaires["designation.changements"] = c.Changements(0) + c.Changements(1);
    }
    if (m.CompteursDeLaValeurDuJeu is { } vj)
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
    if (m.CompteursDeLaValeurDeLaPossession is { } vp)
        foreach ((string cle, long valeur) in vp.EnEntiers()) supplementaires[CompteursDeLaValeurDeLaPossession.Prefixe + cle] = valeur;
    if (m.CompteursDesContactsEtDuels is { } ced)
        foreach ((string cle, long valeur) in ced.EnEntiers()) supplementaires[Jeu.Match.Agents.Etat.CompteursDesContactsEtDuels.Prefixe + cle] = valeur;
    resultats[i] = new MatchDifferencie(collecteur.Terminer(decisions, supplementaires), empreinte);
});
total.Stop();
for (int i = 0; i < nombre; i++) Console.WriteLine($"graine {premiere + i} : empreinte {resultats[i].Empreinte} ; {durees[i]:F1} s");
foreach (List<string>? lues in anomaliesLues)
    if (lues != null)
        foreach (string a in lues) Console.WriteLine("ANOMALIE TECHNIQUE : " + a);
Console.WriteLine();
foreach (string ligne in RenduDuLotDifferencie.Rapport(resultats, entete.Equipes.A.Nom, entete.Equipes.B.Nom, false)) Console.WriteLine(ligne);
long anomalies = resultats.Sum(m => m.Mesures.Compte("anomalies_techniques"));
Console.WriteLine();
Console.WriteLine($"Anomalies techniques : {anomalies} (attendu 0).");
Console.WriteLine($"Durée de ce lot : {(long)total.Elapsed.TotalSeconds} s, sur {Environment.ProcessorCount} cœurs.");
return anomalies == 0 ? 0 : 1;
