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
// Lot « jeu ouvert » (specs/moteur-de-match/11-lot-jeu-ouvert.md, section 7, ordre de mesure J0 à J4) : « jo » allume les dix
// règles codées (R174 à R177, R179 à R184), « +174 » … « +184 » en allume une seule, « -174 » … « -184 » en éteint une
// (R178 et R185 ne sont pas codées : « +178 » et « +185 » sont refusées par le moteur, en clair). Le rapport porte alors le
// bloc « Jeu ouvert », et dans tous les cas le bloc « Mesures lues au journal » (tirs des numéros 10 et 11, passes vers
// l'avant et vers l'arrière, centres, conduites de plus de 15 et de 30 m, fautes par équipe, ballons reçus, couloirs), avec
// les définitions de l'audit du 2026-12-22, et une ligne « ABLATION; » à recopier dans un tableau. Exemples :
//   J0 (l'état audité) : … jeu base 1 10 e3,+166,+167,+dp,+168,+169,+165,c5
//   J4 (tout le lot, R164 comprise) : … jeu base 1 10 e3,lot,c5,jo          J4 sans R181 : … e3,lot,c5,jo,-181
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
            default: throw new ArgumentException("Règle inconnue : « " + r + " ». Attendu : e3, lot, +164 à +169, -164 à -169, +dp, -dp, c5, +170 à +173, -170 à -173, jo, +174 à +185, -174 à -184. Exemple : e3,lot,c5,jo,-181");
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
var journaux = new MesuresDuJournal[nombre];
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
    var lu = journaux[i] = new MesuresDuJournal();
    var chrono = Stopwatch.StartNew();
    foreach (LigneEcrite ligne in JournalDuMatch.Jouer(m, prep.Entree(graine, ecrireLesPositions: true)))
    {
        collecteur.Lire(ligne.Ligne);
        lu.Lire(ligne.Ligne);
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
                if (e.ChampPropre("partie")?.EnJson().Trim('"') == "tete") TetesAuBut[r]++;
                break;
            case "but":
                if (e.ChampPropre("pour")?.EnJson().Trim('"') is "A" or "B") Buts[e.ChampPropre("pour")!.EnJson().Trim('"') == "A" ? 0 : 1]++;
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
                    BallonsRecus[(r, receveur)] = BallonsRecus.GetValueOrDefault((r, receveur)) + 1;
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
