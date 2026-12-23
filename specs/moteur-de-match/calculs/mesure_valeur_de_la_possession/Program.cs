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
// Arguments : <dossier jeu> <base|differencie> <première graine> <dernière graine> <règles> [sans-reductions] [chrono] [trace=<pas>-<pas>:<fichier>]
// Règles, séparées par des virgules : « e3 » (chantiers 1 à 4 et corrections du diagnostic, sans R161), « lot » (R164 à R169
// et le duel prévu « comme le moteur »), puis « -164 » … « -169 » pour en éteindre une, « +164 » … « +169 » pour en allumer
// une seule ; « +dp » et « -dp » allument et éteignent le duel prévu « comme le moteur » (reprise du 2026-12-21, DP1 à DP5).
// Chantier 5, « contacts et duels » (specs/moteur-de-match/10-chantier-5-contacts-et-duels.md, étape 3, « Mesure ») : « c5 »
// allume R170 à R173, « -170 » … « -173 » en éteint une, « +170 » … « +173 » en allume une seule ; le rapport porte alors le
// bloc « Contacts et duels ». Exemple, E5 sans R164 sur 20 graines :
//   dotnet /tmp/mesure-possession/bin/mesure_valeur_de_la_possession/release/mesure_valeur_de_la_possession.dll jeu differencie 1 20 e3,+166,+167,+dp,+168,+169,+165,c5
// Lot « jeu ouvert » (specs/moteur-de-match/11-lot-jeu-ouvert.md, section 7, ordre de mesure J0 à J4) : « jo » allume les dix
// règles codées (R174 à R177, R179 à R184), « +174 » … « +184 » en allume une seule, « -174 » … « -184 » en éteint une
// (R178 et R185 ne sont pas codées : « +178 » et « +185 » sont refusées par le moteur, en clair). Le rapport porte alors le
// bloc « Jeu ouvert », et dans tous les cas le bloc « Mesures lues au journal » (tirs des numéros 10 et 11, passes vers
// l'avant et vers l'arrière, centres, conduites de plus de 15 et de 30 m, fautes par équipe, ballons reçus, couloirs), avec
// les définitions de l'audit du 2026-12-22, et une ligne « ABLATION; » à recopier dans un tableau. Exemples :
//   J0 (l'état audité) : … jeu base 1 10 e3,+166,+167,+dp,+168,+169,+165,c5
//   J4 (tout le lot, R164 comprise) : … jeu base 1 10 e3,lot,c5,jo          J4 sans R181 : … e3,lot,c5,jo,-181
// Lot 12 « gardien, visée, soutien » (specs/moteur-de-match/12-lot-gardien-soutien-visee.md, section 8, ordre de mesure L0 à
// L3) : « l12 » allume les sept règles (R186 à R192), « +186 » … « +192 » en allume une seule, « -186 » … « -192 » en éteint
// une. Le rapport porte toujours le bloc « Lot 12 » (ses compteurs (a) et (d) se lisent aussi lot éteint : c'est L0) et le
// bloc « Mesures du lot 12 lues au journal » (tirs, cadrés, buts, hors surface, distance, tirs par poste, réceptions et temps
// des milieux à moins de 25 m du but), avec une ligne « ABLATION12; » à recopier. Exemples :
//   L0 (tout ce qui précède) : … jeu base 1 10 e3,lot,c5,jo            L1 : … e3,lot,c5,jo,+186
//   L2 : … e3,lot,c5,jo,+186,+187      L3 : … e3,lot,c5,jo,+186,+187,+188,+189,+190      L3 sans R189 : … ,-189 à la fin
// Lot 13 « le gardien au moment du tir » (specs/moteur-de-match/13-lot-gardien-au-tir.md, section 7, « Mesure ») : « l13 »
// allume les cinq règles (R193 à R197), « +193 » … « +197 » en allume une seule, « -193 » … « -197 » en éteint une. Le
// rapport porte toujours le bloc « Lot 13 » (ses compteurs se lisent aussi lot éteint : c'est l'« avant ») et une ligne
// « ABLATION13; » (les compteurs bruts, à recopier ; le tableau se fait avec specs/moteur-de-match/calculs/tableau_lot_13.py).
// Exemples (graines de la spécification : « base » 3 à 12, « differencie » 1 à 20) :
//   lot 12 seul : … jeu base 3 12 e3,lot,c5,jo,l12        avec R197 seule : … e3,lot,c5,jo,l12,+197
//   tout le lot 13 : … e3,lot,c5,jo,l12,l13                tout le lot 13 sans R194 : … e3,lot,c5,jo,l12,l13,-194
// Lot 14 « fermer le tireur » (specs/moteur-de-match/14-lot-fermer-le-tireur.md, sections 5 et 7) : « l14 » allume les
// quatre règles (R198 à R201), « +198 » … « +201 » en allume une seule, « -198 » … « -201 » en éteint une. Le rapport porte
// toujours le bloc « Lot 14 » (ses compteurs se lisent aussi lot éteint : ils mesurent d'abord les causes du diagnostic) et
// une ligne « ABLATION14; » (les compteurs bruts ; le tableau se fait avec specs/moteur-de-match/calculs/tableau_lot_14.py).
// Exemples (mêmes graines : « base » 3 à 12, « differencie » 1 à 20) :
//   lot 13 seul : … jeu base 3 12 e3,lot,c5,jo,l12,l13     avec R200 seule : … e3,lot,c5,jo,l12,l13,+200
//   tout le lot 14 : … e3,lot,c5,jo,l12,l13,l14             tout le lot 14 sans R199 : … e3,lot,c5,jo,l12,l13,l14,-199
// Lot 14b « étalonnage de la précision » (décision de Raphaël du 2026-12-23 ; LISEZMOI, « Lot 14b ») : « l14b » allume le
// coefficient de dispersion en match (« tir.coefficient_dispersion_match » du fichier de réglages), « -14b » l'éteint.
// L'argument « coef=<valeur> » (après les règles) remplace, pour ce lancement seulement, la valeur du fichier : il ne sert
// qu'à la recherche de l'étalonnage (specs/moteur-de-match/calculs/etalonnage_de_la_precision/recherche.py). Le rapport
// porte alors une ligne « ETALONNAGE; » : tirs, cadrés et part cadrée des deux équipes, avec l'intervalle de Wilson à 95 %.
// Exemples :
//   lot 14 et étalonnage du fichier : … jeu base 3 12 e3,lot,c5,jo,l12,l13,l14,l14b
//   un essai de la recherche : … jeu base 3 12 e3,lot,c5,jo,l12,l13,l14,l14b coef=2.5
// Lot 15 « coups de pied arrêtés et cartons » (specs/moteur-de-match/15-lot-coups-de-pied-arretes-et-cartons.md) : « l15 »
// allume ses dix règles (R202 à R211 ; R206 est R178), « +202 » … « +211 » en allume une seule, « -202 » … « -211 » en éteint
// une. Le rapport porte toujours le bloc « Lot 15 » (ses compteurs marqués * se lisent lot éteint : la mesure L0) et une
// ligne « ABLATION15; » (les compteurs bruts).
//   tout le lot 15 : … jeu base 3 12 e3,lot,c5,jo,l12,l13,l14,l14b,l15     sans R211 : … e3,lot,c5,jo,l12,l13,l14,l14b,l15,-211
// « chrono » (reprise, R.3) : relève en plus le temps de calcul par fonction (ligne « Temps de calcul par match » du compteur
// (f)) ; l'empreinte de chaque graine est la même avec ou sans. Le temps par match se lit à côté de chaque empreinte.
if (args.Length < 5)
{
    Console.Error.WriteLine("Arguments : <dossier jeu> <base|differencie> <première graine> <dernière graine> <règles> [sans-reductions] [chrono] [trace=<pas>-<pas>:<fichier>] [coef=<valeur>]");
    Console.Error.WriteLine("Exemple : dotnet mesure_valeur_de_la_possession.dll jeu base 1 10 e3,lot,-164");
    return 1;
}
string racine = Path.GetFullPath(args[0]);
string scenario = args[1];
long premiere = long.Parse(args[2]), derniere = long.Parse(args[3]);
string[] regles = args[4].Split(',', StringSplitOptions.RemoveEmptyEntries);
bool sansReductions = args.Skip(5).Contains("sans-reductions");
bool chronometre = args.Skip(5).Contains("chrono");
// « trace=<premier pas>-<dernier pas>:<fichier> » (lot 12, recherche d'une anomalie technique) : écrit dans le fichier les
// lignes brutes du journal de cette fenêtre de pas, pour chaque graine jouée (à employer avec une seule graine). Hors
// journal : rien du match n'en dépend.
string? trace = args.Skip(5).FirstOrDefault(x => x.StartsWith("trace=", StringComparison.Ordinal));
long traceDe = 0, traceA = -1;
string? fichierDeTrace = null;
if (trace != null)
{
    string[] morceaux = trace.Substring(6).Split(':', 2);
    string[] bornes = morceaux[0].Split('-');
    traceDe = long.Parse(bornes[0]);
    traceA = long.Parse(bornes[1]);
    fichierDeTrace = morceaux[1];
    File.WriteAllText(fichierDeTrace, "");
}
// « coef=<valeur> » (lot 14b, recherche de l'étalonnage) : la valeur de « tir.coefficient_dispersion_match » de ce
// lancement, à la place de celle du fichier. Sans l'argument : le fichier, tel quel.
const string NomDuCoefficient = Jeu.Match.Agents.Etat.ModeleDuTir.ReglageDuCoefficientDeDispersion;
string? coefDemande = args.Skip(5).FirstOrDefault(x => x.StartsWith("coef=", StringComparison.Ordinal));
double? coefficient = null;
if (coefDemande != null)
{
    if (!double.TryParse(coefDemande.Substring(5), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out double lu) || !(lu > 0.0))
    {
        Console.Error.WriteLine($"L'argument « {coefDemande} » n'est pas compris : après « coef= », un nombre plus grand que 0, écrit avec un point (il remplace {NomDuCoefficient} pour ce lancement).");
        Console.Error.WriteLine("Exemple : dotnet mesure_valeur_de_la_possession.dll jeu base 3 12 e3,lot,c5,jo,l12,l13,l14,l14b coef=2.5");
        return 1;
    }
    coefficient = lu;
}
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
            case "jo": m.AvecJeuOuvert = true; break;
            case "+174": m.AvecReceptionDisputee = true; break;
            case "+175": m.AvecEspaceQuiVaut = true; break;
            case "+176": m.AvecSuiteDuChoc = true; break;
            case "+177": m.AvecCentreVersUnPartenaire = true; break;
            case "+178": m.AvecTeteAuBut = true; break;
            case "+179": m.AvecAppelsDansLaSurface = true; break;
            case "+180": m.AvecRetardQuiRalentit = true; break;
            case "+181": m.AvecSuivantQuiSort = true; break;
            case "+182": m.AvecTacleSurLaSituation = true; break;
            case "+183": m.AvecFauteDuRetard = true; break;
            case "+184": m.AvecDernierQuiEngage = true; break;
            case "+185": m.AvecPremiereTouche = true; break;
            case "-174": m.AvecReceptionDisputee = false; break;
            case "-175": m.AvecEspaceQuiVaut = false; break;
            case "-176": m.AvecSuiteDuChoc = false; break;
            case "-177": m.AvecCentreVersUnPartenaire = false; break;
            case "-179": m.AvecAppelsDansLaSurface = false; break;
            case "-180": m.AvecRetardQuiRalentit = false; break;
            case "-181": m.AvecSuivantQuiSort = false; break;
            case "-182": m.AvecTacleSurLaSituation = false; break;
            case "-183": m.AvecFauteDuRetard = false; break;
            case "-184": m.AvecDernierQuiEngage = false; break;
            case "l12": m.AvecLot12 = true; break;
            case "+186": m.AvecGardienQuiReagit = true; break;
            case "+187": m.AvecViseeParZone = true; break;
            case "+188": m.AvecSoutien = true; break;
            case "+189": m.AvecArriveeDeLaDeuxiemeLigne = true; break;
            case "+190": m.AvecEntreLesLignes = true; break;
            case "+191": m.AvecDecrochageOuProfondeur = true; break;
            case "+192": m.AvecInterieurOuLargeur = true; break;
            case "-186": m.AvecGardienQuiReagit = false; break;
            case "-187": m.AvecViseeParZone = false; break;
            case "-188": m.AvecSoutien = false; break;
            case "-189": m.AvecArriveeDeLaDeuxiemeLigne = false; break;
            case "-190": m.AvecEntreLesLignes = false; break;
            case "-191": m.AvecDecrochageOuProfondeur = false; break;
            case "-192": m.AvecInterieurOuLargeur = false; break;
            case "l13": m.AvecLot13 = true; break;
            case "+193": m.AvecGardienQuiSuitLaPasse = true; break;
            case "+194": m.AvecGardienQuiGardeLaPasse = true; break;
            case "+195": m.AvecGardienPose = true; break;
            case "+196": m.AvecContrePiedDuGardien = true; break;
            case "+197": m.AvecPauseQuiEffaceLesDuels = true; break;
            case "-193": m.AvecGardienQuiSuitLaPasse = false; break;
            case "-194": m.AvecGardienQuiGardeLaPasse = false; break;
            case "-195": m.AvecGardienPose = false; break;
            case "-196": m.AvecContrePiedDuGardien = false; break;
            case "-197": m.AvecPauseQuiEffaceLesDuels = false; break;
            case "l14": m.AvecLot14 = true; break;
            case "+198": m.AvecDefenseQuiLitLArrivee = true; break;
            case "+199": m.AvecFermetureDesLaFrappe = true; break;
            case "+200": m.AvecPressionDeFace = true; break;
            case "+201": m.AvecRetourDefensif = true; break;
            case "-198": m.AvecDefenseQuiLitLArrivee = false; break;
            case "-199": m.AvecFermetureDesLaFrappe = false; break;
            case "-200": m.AvecPressionDeFace = false; break;
            case "-201": m.AvecRetourDefensif = false; break;
            case "l14b": m.AvecPrecisionEtalonnee = true; break;
            case "l15": m.AvecLot15 = true; break;
            case "+202": m.AvecPenalty = true; break;
            case "+203": m.AvecCorner = true; break;
            case "+204": m.AvecArretRepousse = true; break;
            case "+205": m.AvecPlacementSurCorner = true; break;
            case "+206": m.AvecTeteAuBut = true; break;
            case "+207": m.AvecCoupFrancDirect = true; break;
            case "+208": m.AvecMur = true; break;
            case "+209": m.AvecCoupFrancDansLaSurface = true; break;
            case "+210": m.AvecCartons = true; break;
            case "+211": m.AvecExclusion = true; break;
            case "-202": m.AvecPenalty = false; break;
            case "-203": m.AvecCorner = false; break;
            case "-204": m.AvecArretRepousse = false; break;
            case "-205": m.AvecPlacementSurCorner = false; break;
            case "-206": m.AvecTeteAuBut = false; break;
            case "-207": m.AvecCoupFrancDirect = false; break;
            case "-208": m.AvecMur = false; break;
            case "-209": m.AvecCoupFrancDansLaSurface = false; break;
            case "-210": m.AvecCartons = false; break;
            case "-211": m.AvecExclusion = false; break;
            case "-14b": m.AvecPrecisionEtalonnee = false; break;
            default: throw new ArgumentException("Règle inconnue : « " + r + " ». Attendu : e3, lot, +164 à +169, -164 à -169, +dp, -dp, c5, +170 à +173, -170 à -173, jo, +174 à +185, -174 à -184, l12, +186 à +192, -186 à -192, l13, +193 à +197, -193 à -197, l14, +198 à +201, -198 à -201, l14b, -14b, l15, +202 à +211, -202 à -211. Exemple : e3,lot,c5,jo,+186,+187");
        }
    return m;
}

// La même lecture que LotDifferencie.Lire (hors journal : l'empreinte ne change pas).
static DecisionLue Lire(DecisionNotee d)
{
    OptionNotee? tir = d.Options.FirstOrDefault(o => o.Option == DecisionDesJoueurs.OptionTir);
    return new DecisionLue(d.Pas, d.Equipe == "A" ? 'A' : 'B', d.Numero, d.Pression, d.AdversaireLePlusProche, d.Possession, d.Cas, d.Choix, tir?.Reussite);
}

// L'entrée d'un match : celle de la préparation, ou la même avec le coefficient de ce lancement (« coef= »).
EntreeDuMatch Entree(PreparationDuMatch prep, long graine)
{
    EntreeDuMatch e = prep.Entree(graine, ecrireLesPositions: true);
    if (coefficient is not double k) return e;
    return e with { ReglagesMoteur = new ReglagesDuMoteur(e.ReglagesMoteur.ParNom.Select(v => new KeyValuePair<string, double>(v.Key, v.Key == NomDuCoefficient ? k : v.Value))) };
}

PreparationDuMatch entete = Preparer();
double coefficientJoue = coefficient ?? entete.Reglages.Demander(NomDuCoefficient);
bool etalonnageAllume = Moteur().AvecPrecisionEtalonnee;
Console.WriteLine($"Mesure : scénario {scenario}, graines {premiere} à {derniere}, règles {string.Join(",", regles)}{(sansReductions ? ", sans les réductions exactes" : "")}{(chronometre ? ", avec le chronomètre par fonction" : "")}"
    + (etalonnageAllume ? string.Create(System.Globalization.CultureInfo.InvariantCulture, $", {NomDuCoefficient} = {coefficientJoue} ({(coefficient != null ? "argument coef=" : "fichier de réglages")})") : coefficient != null ? ", coef= sans effet (l14b n'est pas dans les règles)" : ""));
var resultats = new MatchDifferencie[nombre];
var durees = new double[nombre];
var journaux = new MesuresDuJournal[nombre];
// Chaque anomalie technique (un geste que la Physique refuse), écrite en clair sous les empreintes : attendu aucune.
var anomaliesLues = new List<string>[nombre];
// Lot 12 : ses compteurs hors journal, relevés règles allumées ou éteintes (la somme des matchs, par clé).
var lot12 = new SortedDictionary<string, long>(StringComparer.Ordinal);
// Lot 13 : de même (lot éteint : l'« avant » ; les clés « regle.* » y valent alors 0).
var lot13 = new SortedDictionary<string, long>(StringComparer.Ordinal);
// Lot 14 : de même (lot éteint : les causes du diagnostic, section 1 de sa spécification).
var lot14 = new SortedDictionary<string, long>(StringComparer.Ordinal);
// Lot 15 : de même (lot éteint : les compteurs marqués * de la section 5 de sa spécification, la mesure L0).
var lot15 = new SortedDictionary<string, long>(StringComparer.Ordinal);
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
    var lu = journaux[i] = new MesuresDuJournal();
    var chrono = Stopwatch.StartNew();
    foreach (LigneEcrite ligne in JournalDuMatch.Jouer(m, Entree(prep, graine)))
    {
        collecteur.Lire(ligne.Ligne);
        lu.Lire(ligne.Ligne);
        if (fichierDeTrace != null)
        {
            long? pasDeLaLigne = ligne.Ligne is Evenement ev ? ev.Pas : ligne.Ligne is Trame tr ? tr.Pas : null;
            if (pasDeLaLigne is long pl && pl >= traceDe && pl <= traceA)
                lock (anomaliesLues) File.AppendAllText(fichierDeTrace, ligne.Texte + "\n");
        }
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
    if (m.CompteursDuJeuOuvert is { Regles.UneRegleAllumee: true } cjo)
        foreach ((string cle, long valeur) in cjo.EnEntiers()) supplementaires[Jeu.Match.Agents.Etat.CompteursDuJeuOuvert.Prefixe + cle] = valeur;
    if (m.CompteursDuLot12 is { } c12)
        lock (lot12)
            foreach ((string cle, long valeur) in c12.EnEntiers()) lot12[cle] = lot12.GetValueOrDefault(cle) + valeur;
    if (m.CompteursDuLot13 is { } c13)
        lock (lot13)
            foreach ((string cle, long valeur) in c13.EnEntiers()) lot13[cle] = lot13.GetValueOrDefault(cle) + valeur;
    if (m.CompteursDuLot14 is { } c14)
        lock (lot14)
            foreach ((string cle, long valeur) in c14.EnEntiers()) lot14[cle] = lot14.GetValueOrDefault(cle) + valeur;
    if (m.CompteursDuLot15 is { } c15)
        lock (lot15)
            foreach ((string cle, long valeur) in c15.EnEntiers()) lot15[cle] = lot15.GetValueOrDefault(cle) + valeur;
    resultats[i] = new MatchDifferencie(collecteur.Terminer(decisions, supplementaires), empreinte);
});
total.Stop();
for (int i = 0; i < nombre; i++) Console.WriteLine($"graine {premiere + i} : empreinte {resultats[i].Empreinte} ; {durees[i]:F1} s");
foreach (List<string>? lues in anomaliesLues)
    if (lues != null)
        foreach (string a in lues) Console.WriteLine("ANOMALIE TECHNIQUE : " + a);
Console.WriteLine();
foreach (string ligne in RenduDuLotDifferencie.Rapport(resultats, entete.Equipes.A.Nom, entete.Equipes.B.Nom, false)) Console.WriteLine(ligne);
Console.WriteLine();
foreach (string ligne in MesuresDuJournal.Rapport(journaux, entete.Equipes.A.Nom, entete.Equipes.B.Nom, scenario, string.Join(",", regles), total.Elapsed.TotalSeconds)) Console.WriteLine(ligne);
Console.WriteLine();
foreach (string ligne in RenduDuLotDifferencie.Lot12(cle => lot12.GetValueOrDefault(cle), nombre)) Console.WriteLine(ligne);
Console.WriteLine();
foreach (string ligne in MesuresDuJournal.RapportDuLot12(journaux, scenario, string.Join(",", regles))) Console.WriteLine(ligne);
Console.WriteLine();
foreach (string ligne in RenduDuLotDifferencie.Lot13(cle => lot13.GetValueOrDefault(cle), nombre)) Console.WriteLine(ligne);
Console.WriteLine($"ABLATION13;{scenario};{string.Join(",", regles)};matchs={nombre};" + string.Join(";", lot13.Select(x => $"{x.Key}={x.Value}")));
Console.WriteLine();
foreach (string ligne in RenduDuLotDifferencie.Lot14(cle => lot14.GetValueOrDefault(cle), nombre)) Console.WriteLine(ligne);
Console.WriteLine($"ABLATION14;{scenario};{string.Join(",", regles)};matchs={nombre};" + string.Join(";", lot14.Select(x => $"{x.Key}={x.Value}")));
Console.WriteLine();
foreach (string ligne in RenduDuLotDifferencie.Lot15(cle => lot15.GetValueOrDefault(cle), nombre)) Console.WriteLine(ligne);
Console.WriteLine($"ABLATION15;{scenario};{string.Join(",", regles)};matchs={nombre};" + string.Join(";", lot15.Select(x => $"{x.Key}={x.Value}")));
if (etalonnageAllume)
{
    // Lot 14b : la seule mesure que la recherche de l'étalonnage lit (jamais les buts).
    long tirsLus = journaux.Sum(j => j.Tirs[0] + j.Tirs[1]), cadresLus = journaux.Sum(j => j.Cadres[0] + j.Cadres[1]);
    Console.WriteLine();
    Console.WriteLine("ETALONNAGE;scenario;regles;coefficient;matchs;tirs;cadres;part_cadree");
    Console.WriteLine(string.Create(System.Globalization.CultureInfo.InvariantCulture, $"ETALONNAGE;{scenario};{string.Join(",", regles)};{coefficientJoue};{nombre};{tirsLus};{cadresLus};{MesuresDuJournal.PartAvecIntervalle(cadresLus, tirsLus)}"));
}
long anomalies = resultats.Sum(m => m.Mesures.Compte("anomalies_techniques"));
Console.WriteLine();
Console.WriteLine($"Anomalies techniques : {anomalies} (attendu 0).");
Console.WriteLine($"Durée de ce lot : {(long)total.Elapsed.TotalSeconds} s, sur {Environment.ProcessorCount} cœurs.");
return anomalies == 0 ? 0 : 1;

/// <summary>
/// Lot « jeu ouvert », compteurs (a), (e), (f) de la section 5 de la spécification 11 : ce qui se lit dans le journal d'un
/// match, avec les définitions de l'audit du 2026-12-22 (memoire/seances/2026-12-22-audit-2/qualite-realisme.md) : une passe
/// va « vers l'avant » si elle gagne plus de 3 m vers le but adverse, « vers l'arrière » si elle en perd plus de 3 ; une
/// conduite est une ligne « conduite » du journal, sa longueur va de son départ à son arrivée ; un centre est une ligne
/// « centre ». Aucun effet sur le match : le programme ne fait que lire les lignes.
/// </summary>
sealed class MesuresDuJournal
{
    private int _sensDeA = 1;
    public readonly long[] Tirs = new long[2], TirsDes10Et11 = new long[2], Buts = new long[2], Passes = new long[2], PassesRecues = new long[2],
        VersLAvant = new long[2], VersLArriere = new long[2], Entre10Et11 = new long[2], Centres = new long[2], Conduites = new long[2],
        ConduitesDe15 = new long[2], ConduitesDe30 = new long[2], Fautes = new long[2], TetesAuBut = new long[2];
    public readonly long[] PasParCouloir = new long[5];
    public long Trames;
    public readonly SortedDictionary<(int Equipe, int Numero), long> BallonsRecus = new();
    // Lot 12 (spécification 12, section 6, compteur (d) et tableau d'auto-évaluation) : par équipe, les tirs cadrés, contrés,
    // hors surface, la somme des distances au centre du but, les buts selon le lieu du dernier tir de l'équipe ; par équipe
    // et par numéro, les tirs, les réceptions et le temps (en pas) à moins de 25 m du centre du but adverse.
    public readonly long[] Cadres = new long[2], Contres = new long[2], HorsSurface = new long[2], ButsHorsSurface = new long[2], ButsDansLaSurface = new long[2];
    public readonly double[] DistanceDesTirs = new double[2];
    public readonly long[,] TirsParNumero = new long[2, 12], ReceptionsPres = new long[2, 12], PasPres = new long[2, 12];
    private readonly bool[] _dernierTirHorsSurface = new bool[2];
    private const double Pres = 25.0, DemiLongueur = 52.5, ProfondeurDeLaSurface = 16.5, DemiLargeurDeLaSurface = 20.16;

    /// <summary>La distance d'un point (mètres) au centre du but que vise l'équipe « r », et s'il est hors de la surface de ce but.</summary>
    private (double Distance, bool HorsSurface) AuButVise(int r, double x, double y)
    {
        int versLeBut = r == 0 ? _sensDeA : -_sensDeA;
        double u = DemiLongueur - versLeBut * x;   // la distance à la ligne de but visée
        return (Math.Sqrt(u * u + y * y), u > ProfondeurDeLaSurface || Math.Abs(y) > DemiLargeurDeLaSurface);
    }

    private static (double X, double Y)? Point(Jeu.Noyau.Valeur? v)
    {
        if (v == null || v.EstNul) return null;
        using var d = System.Text.Json.JsonDocument.Parse(v.EnJson());
        if (d.RootElement.ValueKind != System.Text.Json.JsonValueKind.Array || d.RootElement.GetArrayLength() < 2) return null;
        return (d.RootElement[0].GetDouble(), d.RootElement[1].GetDouble());
    }

    public void Lire(LigneDuJournal ligne)
    {
        if (ligne is Trame t)
        {
            Trames++;
            int couloir = (int)((t.Ballon.Position.Y / 100.0 + 34.0) / 13.6);
            PasParCouloir[couloir < 0 ? 0 : couloir > 4 ? 4 : couloir]++;
            for (int q = 0; q < 2; q++)
                foreach (JoueurDeTrame j in q == 0 ? t.JoueursA : t.JoueursB)
                    if (j.Numero is >= 1 and <= 11 && AuButVise(q, j.Position.X / 100.0, j.Position.Y / 100.0).Distance < Pres) PasPres[q, j.Numero]++;
            return;
        }
        if (ligne is not Evenement e) return;
        if (e.Genre == "debut_de_periode" && e.ChampPropre("sens") is { } sens)
        {
            using var d = System.Text.Json.JsonDocument.Parse(sens.EnJson());
            _sensDeA = d.RootElement.GetProperty("A").GetInt32();
            return;
        }
        if (e.Equipe is not ("A" or "B")) return;
        int r = e.Equipe == "A" ? 0 : 1;
        int versLeBut = r == 0 ? _sensDeA : -_sensDeA;
        switch (e.Genre)
        {
            case "tir":
                Tirs[r]++;
                if (e.Joueur is 10 or 11) TirsDes10Et11[r]++;
                if (e.Joueur is int tireur and >= 1 and <= 11) TirsParNumero[r, tireur]++;
                if (e.Issue == "cadre") Cadres[r]++;
                if (e.Issue == "contre") Contres[r]++;
                if (e.Position is { } lieuDuTir)
                {
                    (double distance, bool hors) = AuButVise(r, lieuDuTir.X / 100.0, lieuDuTir.Y / 100.0);
                    DistanceDesTirs[r] += distance;
                    if (hors) HorsSurface[r]++;
                    _dernierTirHorsSurface[r] = hors;
                }
                if (e.ChampPropre("partie")?.EnJson().Trim('"') == "tete") TetesAuBut[r]++;
                break;
            case "but":
                if (e.ChampPropre("pour")?.EnJson().Trim('"') is "A" or "B")
                {
                    int pour = e.ChampPropre("pour")!.EnJson().Trim('"') == "A" ? 0 : 1;
                    Buts[pour]++;
                    if (_dernierTirHorsSurface[pour]) ButsHorsSurface[pour]++; else ButsDansLaSurface[pour]++;
                }
                break;
            case "passe":
                Passes[r]++;
                if (e.Issue == "recue")
                {
                    PassesRecues[r]++;
                    if (e.ChampPropre("vise")?.EnJson() is string vise && int.TryParse(vise, out int numero) && e.Joueur is int passeur
                        && ((passeur == 10 && numero == 11) || (passeur == 11 && numero == 10))) Entre10Et11[r]++;
                }
                if (e.Position is { } depart && Point(e.ChampPropre("arrivee")) is (double ax, _))
                {
                    double gain = (ax - depart.X / 100.0) * versLeBut;
                    if (gain > 3.0) VersLAvant[r]++;
                    else if (gain < -3.0) VersLArriere[r]++;
                }
                break;
            case "centre":
                Centres[r]++;
                break;
            case "conduite":
                Conduites[r]++;
                if (e.Position is { } debut && Point(e.ChampPropre("arrivee")) is (double cx, double cy))
                {
                    double dx = cx - debut.X / 100.0, dy = cy - debut.Y / 100.0, longueur = Math.Sqrt(dx * dx + dy * dy);
                    if (longueur >= 15.0) ConduitesDe15[r]++;
                    if (longueur >= 30.0) ConduitesDe30[r]++;
                }
                break;
            case "faute":
                Fautes[r]++;
                break;
            case "controle":
                if (e.ChampPropre("nature")?.EnJson().Trim('"') == "reception" && e.Joueur is int receveur)
                {
                    BallonsRecus[(r, receveur)] = BallonsRecus.GetValueOrDefault((r, receveur)) + 1;
                    if (receveur is >= 1 and <= 11 && e.Position is { } lieu && AuButVise(r, lieu.X / 100.0, lieu.Y / 100.0).Distance < Pres) ReceptionsPres[r, receveur]++;
                }
                break;
        }
    }

    /// <summary>L'intervalle de Wilson à 95 % d'une part (k sur n), en pour cent.</summary>
    private static string Wilson(long k, long n)
    {
        if (n == 0) return "sans objet";
        const double z = 1.959963984540054;
        double p = (double)k / n, d = 1 + z * z / n, c = (p + z * z / (2 * n)) / d, h = z * Math.Sqrt(p * (1 - p) / n + z * z / (4.0 * n * n)) / d;
        return string.Create(System.Globalization.CultureInfo.InvariantCulture, $"{100 * p:F1} % [{100 * (c - h):F1} ; {100 * (c + h):F1}]");
    }

    /// <summary>La même part, avec son intervalle de Wilson à 95 %, pour une ligne lue par un autre programme (lot 14b).</summary>
    public static string PartAvecIntervalle(long k, long n) => Wilson(k, n);

    /// <summary>
    /// Lot 12 : les mesures de la table de référence (recherche/statistiques/05) qui se lisent au journal, les deux équipes
    /// ensemble puis par équipe. « Cadré » : l'issue « cadre » de la ligne « tir » (but ou arrêt ; un tir contré n'est pas
    /// cadré, comme dans la table). Le but est rangé selon le lieu du dernier tir de son équipe. Postes de la tactique de
    /// base (4-4-2) : défenseurs 2 à 5, milieux 6 à 9, attaquants 10 et 11. Les fréquences portent leur intervalle de Wilson
    /// à 95 % ; les moyennes par équipe et par match, leur demi-intervalle à 95 % (loi normale, sur les équipes-matchs).
    /// </summary>
    public static IEnumerable<string> RapportDuLot12(MesuresDuJournal[] ms, string scenario, string regles)
    {
        var ic = System.Globalization.CultureInfo.InvariantCulture;
        int n = ms.Length;
        string F(double x, string f = "F1") => x.ToString(f, ic);
        // Une moyenne par équipe et par match, avec son demi-intervalle à 95 % ; « q » : 0, 1, ou −1 pour les deux équipes.
        string Moyenne(Func<MesuresDuJournal, int, double> f, int q)
        {
            var xs = new List<double>();
            foreach (MesuresDuJournal m in ms)
                for (int r = 0; r < 2; r++)
                    if (q < 0 || q == r) xs.Add(f(m, r));
            double moyenne = xs.Average(), variance = xs.Count > 1 ? xs.Sum(x => (x - moyenne) * (x - moyenne)) / (xs.Count - 1) : 0.0;
            return $"{F(moyenne, "F2")} ± {F(1.959963984540054 * Math.Sqrt(variance / xs.Count), "F2")}";
        }
        long S(Func<MesuresDuJournal, int, long> f, int q) => ms.Sum(m => (q != 1 ? f(m, 0) : 0) + (q != 0 ? f(m, 1) : 0));
        long Poste(MesuresDuJournal m, int r, long[,] t, int de, int a) { long s = 0; for (int k = de; k <= a; k++) s += t[r, k]; return s; }
        yield return "MESURES DU LOT 12 LUES AU JOURNAL (table 05 ; par équipe et par match ; des signaux, jamais des cibles)";
        foreach ((int q, string nom) in new[] { (-1, "Les deux équipes"), (0, "A"), (1, "B") })
        {
            long tirs = S((m, r) => m.Tirs[r], q), cadres = S((m, r) => m.Cadres[r], q), hors = S((m, r) => m.HorsSurface[r], q), dans = tirs - hors;
            double distance = ms.Sum(m => (q != 1 ? m.DistanceDesTirs[0] : 0.0) + (q != 0 ? m.DistanceDesTirs[1] : 0.0));
            yield return $"  {nom} : tirs {Moyenne((m, r) => m.Tirs[r], q)} ; buts {Moyenne((m, r) => m.Buts[r], q)} ; cadrés {Wilson(cadres, tirs)} ; contrés {Wilson(S((m, r) => m.Contres[r], q), tirs)} ; "
                + $"hors surface {Wilson(hors, tirs)} ; distance moyenne des tirs {(tirs == 0 ? "sans objet" : F(distance / tirs) + " m")} ; "
                + $"buts par tir dans la surface {Wilson(S((m, r) => m.ButsDansLaSurface[r], q), dans)} ; hors surface {Wilson(S((m, r) => m.ButsHorsSurface[r], q), hors)}.";
            yield return $"      tirs par poste : défenseurs (2 à 5) {Wilson(S((m, r) => Poste(m, r, m.TirsParNumero, 2, 5), q), tirs)} ; milieux (6 à 9) {Wilson(S((m, r) => Poste(m, r, m.TirsParNumero, 6, 9), q), tirs)} ; "
                + $"attaquants (10, 11) {Wilson(S((m, r) => Poste(m, r, m.TirsParNumero, 10, 11), q), tirs)} ; par numéro et par match : "
                + string.Join(", ", Enumerable.Range(2, 10).Select(k => $"{k} : {F((double)S((m, r) => m.TirsParNumero[r, k], q) / (n * (q < 0 ? 2 : 1)), "F2")}"));
            yield return $"      réceptions à moins de 25 m du but adverse, par équipe et par match : milieux (6 à 9) {Moyenne((m, r) => Poste(m, r, m.ReceptionsPres, 6, 9), q)} ; attaquants {Moyenne((m, r) => Poste(m, r, m.ReceptionsPres, 10, 11), q)} ; "
                + $"défenseurs {Moyenne((m, r) => Poste(m, r, m.ReceptionsPres, 2, 5), q)} ; par numéro : "
                + string.Join(", ", Enumerable.Range(2, 10).Select(k => $"{k} : {F((double)S((m, r) => m.ReceptionsPres[r, k], q) / (n * (q < 0 ? 2 : 1)), "F2")}"));
            yield return $"      temps à moins de 25 m du but adverse, en secondes par joueur et par match : milieux {Moyenne((m, r) => Poste(m, r, m.PasPres, 6, 9) / 40.0, q)} ; attaquants {Moyenne((m, r) => Poste(m, r, m.PasPres, 10, 11) / 20.0, q)} ; "
                + "par numéro : " + string.Join(", ", Enumerable.Range(2, 10).Select(k => $"{k} : {F(S((m, r) => m.PasPres[r, k], q) / 10.0 / (n * (q < 0 ? 2 : 1)), "F0")}"));
        }
        string P(long k, long sur) => sur == 0 ? "" : (100.0 * k / sur).ToString("F1", ic);
        long T = S((m, r) => m.Tirs[r], -1), H = S((m, r) => m.HorsSurface[r], -1);
        double parEquipe = 2.0 * n;
        yield return "ABLATION12;scenario;regles;matchs;tirs_par_equipe;buts_par_equipe;part_cadres;part_contres;part_hors_surface;distance_des_tirs;buts_par_tir_dans_la_surface;buts_par_tir_hors_surface;"
            + "part_tirs_defenseurs;part_tirs_milieux;part_tirs_attaquants;receptions_milieux_a_25m;receptions_attaquants_a_25m;secondes_milieu_a_25m";
        yield return string.Join(";", "ABLATION12", scenario, regles.Replace(';', ','), n.ToString(ic), F(T / parEquipe, "F2"), F(S((m, r) => m.Buts[r], -1) / parEquipe, "F2"),
            P(S((m, r) => m.Cadres[r], -1), T), P(S((m, r) => m.Contres[r], -1), T), P(H, T), T == 0 ? "" : F(ms.Sum(m => m.DistanceDesTirs[0] + m.DistanceDesTirs[1]) / T),
            P(S((m, r) => m.ButsDansLaSurface[r], -1), T - H), P(S((m, r) => m.ButsHorsSurface[r], -1), H),
            P(S((m, r) => Poste(m, r, m.TirsParNumero, 2, 5), -1), T), P(S((m, r) => Poste(m, r, m.TirsParNumero, 6, 9), -1), T), P(S((m, r) => Poste(m, r, m.TirsParNumero, 10, 11), -1), T),
            F(S((m, r) => Poste(m, r, m.ReceptionsPres, 6, 9), -1) / parEquipe, "F2"), F(S((m, r) => Poste(m, r, m.ReceptionsPres, 10, 11), -1) / parEquipe, "F2"),
            F(S((m, r) => Poste(m, r, m.PasPres, 6, 9), -1) / 40.0 / parEquipe));
    }

    public static IEnumerable<string> Rapport(MesuresDuJournal[] ms, string nomA, string nomB, string scenario, string regles, double secondes)
    {
        var ic = System.Globalization.CultureInfo.InvariantCulture;
        int n = ms.Length;
        long S(Func<MesuresDuJournal, long> f) => ms.Sum(f);
        string M(long x) => ((double)x / n).ToString("F1", ic);
        yield return "MESURES LUES AU JOURNAL (lot « jeu ouvert », compteurs (a), (e), (f) ; définitions de l'audit du 2026-12-22 ; des signaux, jamais des cibles)";
        for (int r = 0; r < 2; r++)
        {
            int q = r;
            string nom = r == 0 ? $"A ({nomA})" : $"B ({nomB})";
            long tirs = S(m => m.Tirs[q]), passes = S(m => m.Passes[q]), recues = S(m => m.PassesRecues[q]), conduites = S(m => m.Conduites[q]);
            yield return $"  {nom} : tirs {M(tirs)} par match, buts {M(S(m => m.Buts[q]))} ; tirs des numéros 10 et 11 : {Wilson(S(m => m.TirsDes10Et11[q]), tirs)} ; "
                + $"passes {M(passes)} par match, vers l'avant {Wilson(S(m => m.VersLAvant[q]), passes)}, vers l'arrière {Wilson(S(m => m.VersLArriere[q]), passes)} ; "
                + $"passes réussies entre le 10 et le 11 : {Wilson(S(m => m.Entre10Et11[q]), recues)} des passes réussies.";
            yield return $"      centres {M(S(m => m.Centres[q]))} par match ; têtes au but {M(S(m => m.TetesAuBut[q]))} ; conduites {M(conduites)} par match, de 15 m ou plus : {Wilson(S(m => m.ConduitesDe15[q]), conduites)}, "
                + $"de 30 m ou plus : {Wilson(S(m => m.ConduitesDe30[q]), conduites)} ; fautes commises {M(S(m => m.Fautes[q]))} par match.";
            var recus = new SortedDictionary<int, long>();
            foreach (MesuresDuJournal m in ms)
                foreach (((int equipe, int numero), long fois) in m.BallonsRecus)
                    if (equipe == q) recus[numero] = recus.GetValueOrDefault(numero) + fois;
            yield return "      ballons reçus par match, par numéro : " + string.Join(", ", recus.Select(x => $"{x.Key} : {M(x.Value)}"));
        }
        long trames = S(m => m.Trames);
        if (trames > 0)
            yield return "  Temps du ballon par couloir (cinq de 13,6 m, de y = −34 à y = +34) : "
                + string.Join(" ; ", Enumerable.Range(0, 5).Select(k => (100.0 * S(m => m.PasParCouloir[k]) / trames).ToString("F1", ic) + " %"));
        // Une ligne à recopier dans un tableau d'ablation (séparateur « ; », nombres par match ou parts en pour cent).
        string P(long k, long sur) => sur == 0 ? "" : (100.0 * k / sur).ToString("F1", ic);
        long tA = S(m => m.Tirs[0]), tB = S(m => m.Tirs[1]), pT = S(m => m.Passes[0] + m.Passes[1]), cT = S(m => m.Conduites[0] + m.Conduites[1]);
        yield return "ABLATION;scenario;regles;matchs;tirs_A;tirs_B;buts_A;buts_B;part_tirs_10_11;part_passes_arriere;part_passes_avant;centres;part_conduites_15m;part_conduites_30m;fautes_A;fautes_B;passes;part_10_11_des_passes_reussies;secondes";
        yield return string.Join(";", "ABLATION", scenario, regles.Replace(';', ','), n.ToString(ic), M(tA), M(tB), M(S(m => m.Buts[0])), M(S(m => m.Buts[1])),
            P(S(m => m.TirsDes10Et11[0] + m.TirsDes10Et11[1]), tA + tB), P(S(m => m.VersLArriere[0] + m.VersLArriere[1]), pT), P(S(m => m.VersLAvant[0] + m.VersLAvant[1]), pT),
            M(S(m => m.Centres[0] + m.Centres[1])), P(S(m => m.ConduitesDe15[0] + m.ConduitesDe15[1]), cT), P(S(m => m.ConduitesDe30[0] + m.ConduitesDe30[1]), cT),
            M(S(m => m.Fautes[0])), M(S(m => m.Fautes[1])), M(pT), P(S(m => m.Entre10Et11[0] + m.Entre10Et11[1]), S(m => m.PassesRecues[0] + m.PassesRecues[1])),
            ((long)secondes).ToString(ic));
    }
}
