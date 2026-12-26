using Jeu.Match.Agents.Etat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// Lot « valeur de la possession » du 2026-12-21 (R164 à R169 ; spécification
/// specs/moteur-de-match/09-lot-valeur-de-la-possession.md) : les six interrupteurs, un par règle, hors du fichier de
/// réglages, et celui de la reprise du même jour (« DuelPrevuCommeLeMoteur », DP1 à DP5 : la fonction du duel prévu que
/// lisent R166 et R167 ; sans R166 ni R167, sans effet ; éteint, le duel prévu d'avant la reprise, au bit près). Tous faux
/// dans le jeu : le moteur redonne alors les empreintes d'avant le lot, au bit près. Chacun n'éteint que sa règle.
/// « Sans effet sans » (aucun refus) : R164, R165, R167 et R169 sans R141 ; R165 sans R133 ; R166 et R168 sans R140 ; se
/// lit dans les propriétés « …Lue » de la Décision.
///
/// LOT « JEU OUVERT » (2026-12-22, éteint dans le jeu) : R174, chaque passe de S_k lit la réception disputée de son
/// receveur (note = g0 × note − (1 − g0) × Qadv du lieu) ; la borne de rang C2 (p × B − perte) n'est alors plus un
/// minorant, les passes sont lues dans l'ordre de R32. R177, 5 : sur l'aile, dans le dernier tiers, le centre vers un
/// partenaire est une suite possible du joueur imaginé (« suite de » centre N). Le centre n'est donc plus « inchangé »
/// quand R177 est allumée.
/// </summary>
public sealed record InterrupteursDeLaValeurDeLaPossession(
    bool PossessionAPlusieursCoups = false, bool MemeTirPartout = false, bool ConduiteCommeLeDuel = false,
    bool AttenteCommeLeDuel = false, bool TirQuiConsommeLaPossession = false, bool AttenteSansLeMemeTir = false,
    bool DuelPrevuCommeLeMoteur = false)
{
    public static readonly InterrupteursDeLaValeurDeLaPossession Eteints = new();
    public static readonly InterrupteursDeLaValeurDeLaPossession Allumes = new(true, true, true, true, true, true, true);

    /// <summary>Vrai si une règle au moins est allumée (pour l'écriture des compteurs). L'interrupteur du duel prévu seul n'allume rien : il n'a d'effet qu'avec R166 ou R167.</summary>
    public bool UneRegleAllumee => PossessionAPlusieursCoups || MemeTirPartout || ConduiteCommeLeDuel || AttenteCommeLeDuel
        || TirQuiConsommeLaPossession || AttenteSansLeMemeTir;

    /// <summary>Les règles allumées, par leur numéro (« R164, R166 »), pour l'écriture des compteurs.</summary>
    public string Noms()
    {
        (bool Allumee, string Nom)[] regles =
        {
            (PossessionAPlusieursCoups, "R164"), (MemeTirPartout, "R165"), (ConduiteCommeLeDuel, "R166"), (AttenteCommeLeDuel, "R167"),
            (TirQuiConsommeLaPossession, "R168"), (AttenteSansLeMemeTir, "R169"),
        };
        return string.Join(", ", regles.Where(r => r.Allumee).Select(r => r.Nom));
    }
}

/// <summary>
/// Les deux valeurs de réglage du lot (section 3 de la spécification), demandées avant l'en-tête, lot allumé ou non, et
/// les quatre valeurs de la faute (R82) que le duel prévu relit (la Physique les lit et les contrôle déjà). Aucune n'est
/// écrite dans le code. Les deux nouvelles sont SANS SOURCE (points PV-1 et PV-4) ; jamais réglées sur un nombre de tirs.
/// </summary>
public sealed class ReglagesDeLaValeurDeLaPossession
{
    /// <summary>Les noms nouveaux, dans l'ordre du tableau de la section 3 de la spécification.</summary>
    public static readonly IReadOnlyList<string> Lus = new[] { "possession.passes_suivantes", "tir.part_reprise" };

    /// <summary>R164 : n, le nombre de passes suivantes que le porteur compte après son option (0, 1 ou 2).</summary>
    public int PassesSuivantes { get; }
    /// <summary>R168 : r, la part des tirs non marqués après lesquels l'équipe du tireur reprend le ballon.</summary>
    public double PartReprise { get; }
    public double FauteBase { get; }
    public double FautePartDos { get; }
    public double FauteMin { get; }
    public double FauteMax { get; }
    /// <summary>R155, relue par le duel prévu « comme le moteur » (DP2) : « corps.rayon », la distance sous laquelle le porteur ne passe pas devant un adversaire.</summary>
    public double CorpsRayon { get; }

    public ReglagesDeLaValeurDeLaPossession(LecteurDeReglages r)
    {
        double passes = r.Demander("possession.passes_suivantes");
        if (!(passes >= 0.0 && passes <= 2.0 && passes == (int)passes))
            throw LecteurDeReglages.MauvaisReglage("possession.passes_suivantes", "un nombre entier de passes, de 0 à 2 (0 : le porteur ne compte aucune passe après son option, R164 est sans effet)");
        PassesSuivantes = (int)passes;
        PartReprise = r.Demander("tir.part_reprise");
        if (!(PartReprise >= 0.0 && PartReprise <= 1.0))
            throw LecteurDeReglages.MauvaisReglage("tir.part_reprise", "une part de 0 à 1 (0 : l'équipe du tireur ne reprend jamais le ballon après un tir non marqué)");
        // Lues et contrôlées par la Physique (R82) : un seul message, le sien.
        FauteBase = r.Demander("faute.base");
        FautePartDos = r.Demander("faute.part_dos");
        FauteMin = r.Demander("faute.min");
        FauteMax = r.Demander("faute.max");
        // Lue et contrôlée par la Physique (R155) : le duel prévu « comme le moteur » la relit pour la même géométrie.
        CorpsRayon = r.Demander("corps.rayon");
    }
}

/// <summary>
/// Compteurs hors journal « Valeur de la possession (R164 à R169) », (a) à (f) de la section 5 de la spécification : des
/// SIGNAUX à comparer aux fiches de la Recherche, jamais des cibles. Aucune règle ne les lit ; ils n'entrent ni dans la
/// trame ni dans le journal, et se relèvent règles allumées ou éteintes, avec la même mesure, pour comparer avant et après
/// (les lignes qui n'existent que règle allumée le disent). Tout est compté par la Décision, sur la photo de chaque pas.
/// </summary>
public sealed class CompteursDeLaValeurDeLaPossession
{
    /// <summary>(a) : « vers l'arrière » : le point visé est à plus de 3 m derrière le passeur (« vers l'avant » : à plus de 3 m devant ; « latérale » : le reste). Une borne de mesure, pas un réglage.</summary>
    public const double RetraitEnMetres = 3.0;
    /// <summary>(a) : « changement d'aile » : plus de 25 m de côté. Une borne de mesure.</summary>
    public const double ChangementDAileEnMetres = 25.0;
    /// <summary>(b) : une possession est « arrivée » quand son porteur décide à moins de 25 m du centre du but ; la bande du tir choisi : 12 à 18 m. Bornes de mesure (celles du diagnostic).</summary>
    public const double DistanceDArrivee = 25.0, BandeBasse = 12.0, BandeHaute = 18.0;
    /// <summary>(c) : l'horizon, en pas, où la perte d'une conduite (0,9 s) et d'une attente (0,5 s) est constatée. Bornes de mesure.</summary>
    public const int HorizonDeLaConduite = 9, HorizonDeLAttente = 5;
    /// <summary>(d) : « dans les 3 s » ; (e) : « en moins de 2 s ». Bornes de mesure, en pas.</summary>
    public const int PasApresLeTir = 30, PasDUneBoucle = 20;

    /// <summary>Les règles du lot allumées pour ce match (pour l'écriture).</summary>
    public InterrupteursDeLaValeurDeLaPossession Regles { get; set; } = InterrupteursDeLaValeurDeLaPossession.Eteints;
    /// <summary>« possession.passes_suivantes » du fichier (pour l'écriture).</summary>
    public int PassesSuivantes { get; set; }

    // ---- (a) Les suites.
    /// <summary>Options choisies dont la composante est « suite » (S_n au-dessus de V_0) ; parmi elles, les passes ; les passes vers l'arrière ; les changements d'aile.</summary>
    public long ChoixParLaSuite { get; set; }
    public long PassesParLaSuite { get; set; }
    public long PassesParLaSuiteVersLArriere { get; set; }
    public long PassesParLaSuiteChangementDAile { get; set; }
    /// <summary>Toutes les passes choisies du match (au sol et lobées, cas « jeu »), et celles vers l'arrière, et les changements d'aile.</summary>
    public long PassesChoisies { get; set; }
    public long PassesChoisiesVersLAvant { get; set; }
    public long PassesChoisiesVersLArriere { get; set; }
    public long PassesChoisiesChangementDAile { get; set; }

    // ---- (b) Les tirs, par équipe (rang 0 : A ; rang 1 : B).
    public long[] Possessions { get; } = new long[2];
    /// <summary>Les pas où l'équipe a la possession lisible (la durée moyenne d'une possession : pas / possessions × 0,1 s).</summary>
    public long[] PasDePossession { get; } = new long[2];
    public long[] PossessionsArrivees { get; } = new long[2];
    public long[] PossessionsArriveesAvecTir { get; } = new long[2];
    public long[] TirsChoisis { get; } = new long[2];
    public long[] TirsALaPremiereDecision { get; } = new long[2];
    public long[] DecisionsDansLaBande { get; } = new long[2];
    public long[] TirsDansLaBande { get; } = new long[2];

    // ---- (c) Le duel prévu face au moteur, par type d'option (rang 0 : conduite ; rang 1 : attente).
    // Réécrit par la reprise du 21/12 (spécification, R.5) : une garde choisie est suivie JUSQU'À LA DÉCISION SUIVANTE du
    // porteur (« decision.periode » pas, ou le pas qui suit un arrêt par un corps), et une perte n'est comptée que si le
    // duel est né d'un TACLER. L'ancienne mesure (tout duel perdu dans 9 pas pour une conduite, 5 pour une attente) est
    // gardée à côté, découpée, pour dire quelle part de ses pertes venait de l'horizon trop long (M1).
    public long[] GardesSuivies { get; } = new long[2];
    public double[] SommeDesPertesPrevues { get; } = new double[2];
    /// <summary>Pertes constatées : le porteur perd le ballon par un duel né d'un TACLER, avant sa décision suivante.</summary>
    public long[] PertesConstatees { get; } = new long[2];
    /// <summary>Parmi les gardes suivies, celles où un contact était prévu (ancien duel prévu seulement) ; celles où un tacle était prévu (perte au-dessus de 0).</summary>
    public long[] ContactsPrevus { get; } = new long[2];
    public long[] TaclesPrevus { get; } = new long[2];
    /// <summary>
    /// Parmi les pertes constatées (duel prévu allumé) : celles où un contact était prévu (ancien duel prévu) ; celles où un
    /// tacle était prévu ; celles où le défenseur du duel joué est le presseur que le duel prévu nommait. Pour dire quel
    /// point sans source l'écart met en cause ; rien ne les lit.
    /// </summary>
    public long[] PertesAvecContactPrevu { get; } = new long[2];
    public long[] PertesAvecTaclePrevu { get; } = new long[2];
    public long[] PertesParLePresseurPrevu { get; } = new long[2];
    /// <summary>Parmi les pertes constatées : le tacle était prévu au pas même où le moteur l'a donné ; à un autre pas (les autres : pas prévu).</summary>
    public long[] PertesAvecTacleAuMemePas { get; } = new long[2];
    public long[] PertesAvecTacleAUnAutrePas { get; } = new long[2];
    /// <summary>
    /// M2 (biais de sélection) : par tranche de perte prévue (<see cref="Tranches"/> : 0 ; moins de 0,1 ; 0,1 à 0,3 ; 0,3 à
    /// 0,6 ; 0,6 et plus), les gardes suivies, la somme des pertes prévues et les pertes constatées. Rang : type × 5 + tranche.
    /// </summary>
    public long[] GardesParTranche { get; } = new long[2 * Tranches];
    public double[] SommePrevueParTranche { get; } = new double[2 * Tranches];
    public long[] PertesParTranche { get; } = new long[2 * Tranches];
    /// <summary>PV-7 : gardes où le duel prévu nommait un presseur ; parmi elles, celles où le défenseur désigné sur le porteur n'est plus lui à un pas de l'horizon.</summary>
    public long[] GardesAvecPresseur { get; } = new long[2];
    public long[] DesigneChange { get; } = new long[2];
    /// <summary>R155 : gardes où un arrêt par un corps était prévu ; où il a eu lieu avant la décision suivante ; les deux.</summary>
    public long[] ArretsPrevus { get; } = new long[2];
    public long[] ArretsConstates { get; } = new long[2];
    public long[] ArretsPrevusEtConstates { get; } = new long[2];
    /// <summary>
    /// L'ancienne mesure (M1) : tout duel au sol perdu par le porteur dans l'ancien horizon (9 pas, 5 pas). Elle se découpe
    /// en : pertes constatées (ci-dessus) ; pertes par un TACLER donné après la décision suivante ; pertes dans un duel né
    /// d'un DRIBBLER du porteur (choisi à une décision suivante) ; et celles dont le déclencheur n'a pas pu être lu (attendu 0).
    /// </summary>
    public long[] PertesAncienneMesure { get; } = new long[2];
    public long[] PertesApresLaDecisionSuivante { get; } = new long[2];
    public long[] PertesDansUnDribble { get; } = new long[2];
    public long[] PertesDeDeclencheurInconnu { get; } = new long[2];

    /// <summary>Le nombre de tranches de perte prévue, et la tranche d'une perte prévue (bornes de mesure, pas des réglages).</summary>
    public const int Tranches = 5;
    public static int TrancheDe(double pertePrevue) =>
        !(pertePrevue > 0.0) ? 0 : pertePrevue < 0.1 ? 1 : pertePrevue < 0.3 ? 2 : pertePrevue < 0.6 ? 3 : 4;

    // ---- (d) Après un tir non marqué.
    public long TirsNonMarques { get; set; }
    public long TirsNonMarquesRepris { get; set; }

    // ---- (e) Les boucles de passes.
    public long PassesFrappees { get; set; }
    public long PassesEnBoucle { get; set; }

    // ---- (f) Le coût (les lieux évalués sont dans les compteurs « Valeur du jeu »).
    public long SuitesEvaluees { get; set; }
    public long PassesDeSuite { get; set; }
    public long ChancesDuMemeTir { get; set; }
    public long CandidatsEcourtes { get; set; }
    public long ValeursEnMemoire { get; set; }
    public long DuelsPrevus { get; set; }
    /// <summary>(f), reprise du 2026-12-21, réduction C4 : les duels prévus « comme le moteur » réglés sans rien dérouler (personne ne peut arriver à portée).</summary>
    public long DuelsReglesSansDerouler { get; set; }
    /// <summary>
    /// (f) élargi, outil de mesure seulement : l'horloge que le programme de mesure prête à la Décision (elle rend des
    /// millionièmes de seconde). Le moteur n'a pas d'horloge à lui et n'en lit jamais dans le jeu ni dans les tests : rien
    /// ici (par défaut), aucun temps n'est relevé. Une horloge n'entre dans aucun résultat : seuls les temps ci-dessous,
    /// hors journal, en dépendent ; le match et son empreinte sont les mêmes avec ou sans.
    /// </summary>
    public Func<long>? Horloge { get; set; }
    /// <summary>Vrai quand une horloge de mesure est prêtée : les temps par fonction sont relevés.</summary>
    public bool Chronometre => Horloge != null;
    /// <summary>
    /// Le temps propre de chaque partie du calcul (celui des parties qu'elle appelle n'y est pas), en millionièmes de seconde : 0, le match hors
    /// de la décision du porteur ; 1, la décision du porteur, le reste ; 2, la valeur d'un lieu hors tir (V_0 : carte, course
    /// libre) ; 3, la chance de tir d'un lieu ; 4, Π et Σ (la défense projetée) ; 5, S_k (les passes de suite : leur
    /// réussite, leur perte) ; 6, le duel prévu (ses propres projections comprises).
    /// </summary>
    public long[] Temps { get; } = new long[NomsDesTemps.Length];
    public static readonly string[] NomsDesTemps = { "hors_decision", "decision_reste", "v0_hors_tir", "chance_de_tir", "pi_et_sigma", "s_k", "duel_prevu" };
    public const int TempsHorsDecision = 0, TempsDeLaDecision = 1, TempsDeV0 = 2, TempsDuTir = 3, TempsDePi = 4, TempsDeSk = 5, TempsDuDuel = 6;
    /// <summary>(f) élargi : les décisions du porteur (tous les cas), les passes de suite écartées par la borne C1 avant tout calcul de leur lieu.</summary>
    public long PassesEcarteesParLaBorne { get; set; }
    /// <summary>(f) élargi : les chances du même tir qui ont lu d'abord la visée gagnante d'un lieu voisin (C3).</summary>
    public long ChancesAvecViseeEnPremier { get; set; }
    /// <summary>(f) élargi : les visées (candidats de R134) que les chances du même tir avaient à lire ; celles qui ne sont pas écourtées sont calculées en entier.</summary>
    public long CandidatsDeTir { get; set; }
    /// <summary>(f) élargi : les décisions du porteur (tous les cas), pour séparer « plus de décisions » de « plus cher par décision ».</summary>
    public long DecisionsDuPorteur { get; set; }

    /// <summary>Le préfixe des clés de ces compteurs dans les mesures d'un lot.</summary>
    public const string Prefixe = "possession.";

    /// <summary>Tous les compteurs en nombres entiers, sous leur clé (probabilités en millionièmes) : la même liste pour l'écran d'un match et pour la somme d'un lot.</summary>
    public IEnumerable<(string Cle, long Valeur)> EnEntiers()
    {
        static long Millioniemes(double p) => Maths.Arrondir(p * 1_000_000.0);
        (bool Allumee, string Cle)[] regles =
        {
            (Regles.PossessionAPlusieursCoups, "r164"), (Regles.MemeTirPartout, "r165"), (Regles.ConduiteCommeLeDuel, "r166"),
            (Regles.AttenteCommeLeDuel, "r167"), (Regles.TirQuiConsommeLaPossession, "r168"), (Regles.AttenteSansLeMemeTir, "r169"),
        };
        yield return ("regles_allumees", Regles.UneRegleAllumee ? 1 : 0);
        foreach ((bool allumee, string cle) in regles) yield return ("regle." + cle, allumee ? 1 : 0);
        // Reprise du 2026-12-21 : le duel prévu de R166 et R167 fait les mêmes pas que le moteur (DP1 à DP5).
        yield return ("regle.duel_comme_le_moteur", Regles.DuelPrevuCommeLeMoteur ? 1 : 0);
        yield return ("passes_suivantes", PassesSuivantes);
        yield return ("choix_par_la_suite", ChoixParLaSuite);
        yield return ("passes_par_la_suite", PassesParLaSuite);
        yield return ("passes_par_la_suite_vers_l_arriere", PassesParLaSuiteVersLArriere);
        yield return ("passes_par_la_suite_changement_d_aile", PassesParLaSuiteChangementDAile);
        yield return ("passes_choisies", PassesChoisies);
        yield return ("passes_choisies_vers_l_avant", PassesChoisiesVersLAvant);
        yield return ("passes_choisies_vers_l_arriere", PassesChoisiesVersLArriere);
        yield return ("passes_choisies_changement_d_aile", PassesChoisiesChangementDAile);
        for (int e = 0; e < 2; e++)
        {
            string equipe = e == 0 ? "A" : "B";
            yield return ($"possessions.{equipe}", Possessions[e]);
            yield return ($"pas_de_possession.{equipe}", PasDePossession[e]);
            yield return ($"possessions_arrivees.{equipe}", PossessionsArrivees[e]);
            yield return ($"possessions_arrivees_avec_tir.{equipe}", PossessionsArriveesAvecTir[e]);
            yield return ($"tirs_choisis.{equipe}", TirsChoisis[e]);
            yield return ($"tirs_a_la_premiere_decision.{equipe}", TirsALaPremiereDecision[e]);
            yield return ($"decisions_dans_la_bande.{equipe}", DecisionsDansLaBande[e]);
            yield return ($"tirs_dans_la_bande.{equipe}", TirsDansLaBande[e]);
        }
        for (int t = 0; t < 2; t++)
        {
            string type = t == 0 ? "conduite" : "attente";
            yield return ($"gardes_suivies.{type}", GardesSuivies[t]);
            yield return ($"pertes_prevues_millioniemes.{type}", Millioniemes(SommeDesPertesPrevues[t]));
            yield return ($"pertes_constatees.{type}", PertesConstatees[t]);
            yield return ($"contacts_prevus.{type}", ContactsPrevus[t]);
            yield return ($"tacles_prevus.{type}", TaclesPrevus[t]);
            yield return ($"pertes_avec_contact_prevu.{type}", PertesAvecContactPrevu[t]);
            yield return ($"pertes_avec_tacle_prevu.{type}", PertesAvecTaclePrevu[t]);
            yield return ($"pertes_par_le_presseur_prevu.{type}", PertesParLePresseurPrevu[t]);
            yield return ($"pertes_avec_tacle_au_meme_pas.{type}", PertesAvecTacleAuMemePas[t]);
            yield return ($"pertes_avec_tacle_a_un_autre_pas.{type}", PertesAvecTacleAUnAutrePas[t]);
            for (int k = 0; k < Tranches; k++)
            {
                yield return ($"tranche{k}.gardes.{type}", GardesParTranche[t * Tranches + k]);
                yield return ($"tranche{k}.pertes_prevues_millioniemes.{type}", Millioniemes(SommePrevueParTranche[t * Tranches + k]));
                yield return ($"tranche{k}.pertes_constatees.{type}", PertesParTranche[t * Tranches + k]);
            }
            yield return ($"gardes_avec_presseur.{type}", GardesAvecPresseur[t]);
            yield return ($"designe_change.{type}", DesigneChange[t]);
            yield return ($"arrets_prevus.{type}", ArretsPrevus[t]);
            yield return ($"arrets_constates.{type}", ArretsConstates[t]);
            yield return ($"arrets_prevus_et_constates.{type}", ArretsPrevusEtConstates[t]);
            yield return ($"pertes_ancienne_mesure.{type}", PertesAncienneMesure[t]);
            yield return ($"pertes_apres_la_decision_suivante.{type}", PertesApresLaDecisionSuivante[t]);
            yield return ($"pertes_dans_un_dribble.{type}", PertesDansUnDribble[t]);
            yield return ($"pertes_de_declencheur_inconnu.{type}", PertesDeDeclencheurInconnu[t]);
        }
        yield return ("tirs_non_marques", TirsNonMarques);
        yield return ("tirs_non_marques_repris", TirsNonMarquesRepris);
        yield return ("passes_frappees", PassesFrappees);
        yield return ("passes_en_boucle", PassesEnBoucle);
        yield return ("suites_evaluees", SuitesEvaluees);
        yield return ("passes_de_suite", PassesDeSuite);
        yield return ("chances_du_meme_tir", ChancesDuMemeTir);
        yield return ("candidats_ecourtes", CandidatsEcourtes);
        yield return ("valeurs_en_memoire", ValeursEnMemoire);
        yield return ("duels_prevus", DuelsPrevus);
        yield return ("duels_regles_sans_derouler", DuelsReglesSansDerouler);
        yield return ("passes_ecartees_par_la_borne", PassesEcarteesParLaBorne);
        yield return ("chances_avec_visee_en_premier", ChancesAvecViseeEnPremier);
        yield return ("candidats_de_tir", CandidatsDeTir);
        yield return ("decisions_du_porteur", DecisionsDuPorteur);
        yield return ("chronometre", Chronometre ? 1 : 0);
        // Les temps, en microsecondes (0 sans le chronomètre).
        for (int k = 0; k < NomsDesTemps.Length; k++)
            yield return ("temps_microsecondes." + NomsDesTemps[k], Temps[k]);
    }
}

/// <summary>
/// LA VALEUR DE LA POSSESSION (lot du 2026-12-21, R164 à R169 ; spécification
/// specs/moteur-de-match/09-lot-valeur-de-la-possession.md), TOUTE ÉTEINTE PAR DÉFAUT, un interrupteur par règle.
///
/// COMPORTEMENTS RÉELS REPRODUITS (section 1 de la spécification ; fiches de la Recherche citées là) :
/// - R164 (P1) : un lieu vaut la chance de marquer dans les actions qui suivent, pas seulement par un tir immédiat ; les
///   joueurs recyclent, changent d'aile, attendent la supériorité (modèles xT et VAEP, fiche tactique 11 §1, principe
///   établi ; fiche 08 sujets 5 et 8). Un lieu vaut donc aussi la meilleure passe que le joueur pourra y faire ensuite.
/// - R165 (P2) : le porteur juge un tir avec la même lecture qu'il le prenne ou qu'il l'imagine chez un partenaire
///   (fiche 11 §5) : la chance de tir d'un lieu passe par la fonction et les candidats du tir (ModeleDuTir.MeilleureSomme).
/// - R166, R167 (P3) : un porteur ne perd le ballon en le gardant que si un défenseur l'engage et gagne le duel ; le
///   défenseur non couvert retarde (fiche 05, T1 ; fiche 04, G2, G3) : LeDuelPrevu.cs.
/// - R168 (P4) : un tir met fin à la séquence ; la plupart rendent le ballon, quelques-uns reviennent (fiche 11 §4).
/// - R169 (P5) : le joueur tire quand la chance est bonne ; il n'attend pas pour reprendre le même tir, il attend qu'un
///   partenaire ou un espace s'ouvre (fiche 11 §5 ; fiche 08 sujets 5 et 6).
/// Aucun chiffre n'est visé. SANS SOURCE : les points PV-1 à PV-10 de la spécification.
///
/// HASARD : aucun tirage nouveau, aucune option nouvelle ; l'ordre de R32 ne change pas (R48 et R104 ne se décalent pas).
///
/// LECTURES RETENUES, SIGNALÉES DANS LE RAPPORT DE LIVRAISON :
/// - R164, 4 : dans la photo Σ d'un coup suivant, les partenaires du joueur qui aurait le ballon sont lus à vitesse nulle
///   (« il ne voit pas les courses futures de ses partenaires ») ; les adversaires gardent la vitesse de la photo (le
///   presseur d'une passe part départ arrêté, Π, 2 ; seul le gardien, que Π avance, lit la sienne).
/// - R164, 1 : w est celui du porteur de la décision (« w est celui de l'équipe ») à tous les coups ; la technique de
///   passe, la vision et la pression sont celles du joueur qui ferait la passe, lues sur Σ.
/// - R164, 6 : « Suite » et « SuiteDe » ne sont écrits que quand S_n dépasse V_0 (la composante est alors « suite ») :
///   sous V_0, la réduction exacte (b) ne calcule pas S_n jusqu'au bout.
/// - R169 : le poids du risque de la temporisation reste celui du code de R141, 3 (« decision.poids_risque »).
///
/// COÛT, réductions exactes (aucune option n'est écartée par une estimation ; un test rejoue un match sans elles et
/// compare l'empreinte) : (a) mémoire de V_k par (joueur, lieu, temps, k, garde, exclu) pour une même scène ; (b) dans
/// S_k, p_j et Qadv(E_j) d'abord, puis la valeur du lieu avec le seuil sous lequel elle ne peut pas donner la plus haute
/// note (pris un peu plus bas que le calcul exact : on ne saute jamais à tort) ; ce seuil descend jusqu'à la chance de
/// tir, où ModeleDuTir.MeilleureSomme arrête l'addition d'un candidat dès qu'il ne peut plus compter ; (c) au-delà de
/// « tir.distance_max », pas de chance de tir.
/// </summary>
public sealed partial class DecisionDesJoueurs
{
    public const string ComposanteSuite = "suite", ComposanteAttente = "attente";
    /// <summary>Pour les compteurs : le genre « tir » d'une frappe et la sorte « coup_d_envoi » d'une remise, tels que la photo les écrit.</summary>
    private const string GenreDuTir = "tir", SorteCoupDEnvoi = "coup_d_envoi";

    private readonly ReglagesDeLaValeurDeLaPossession _possession;

    /// <summary>Les six interrupteurs du lot (hors du fichier de réglages ; le moteur les règle). Tous éteints dans le jeu : rien de ce fichier ne se calcule.</summary>
    public InterrupteursDeLaValeurDeLaPossession ValeurDeLaPossession { get; init; } = InterrupteursDeLaValeurDeLaPossession.Eteints;

    /// <summary>Les compteurs hors journal « Valeur de la possession » de ce match ou de cette situation.</summary>
    public CompteursDeLaValeurDeLaPossession CompteursDeLaValeurDeLaPossession { get; } = new();

    /// <summary>Tests seulement (preuve des réductions exactes du lot) : vrai, aucune réduction (ni seuil, ni mémoire, ni passe écartée). Même résultat au bit près.</summary>
    public bool SansReductionsDeLaPossession { get; init; }

    /// <summary>R164 joue : son interrupteur, R141, et au moins une passe suivante.</summary>
    private bool SuiteLue => ValeurDeLaPossession.PossessionAPlusieursCoups && ValeurDuJeu.LitLaDefense && _possession.PassesSuivantes > 0;
    /// <summary>R165 joue : son interrupteur, R141 et R133.</summary>
    private bool MemeTirPartoutLu => ValeurDeLaPossession.MemeTirPartout && ValeurDuJeu.LitLaDefense && TirEtGardien.ChanceDuTirUnique;
    /// <summary>R166 joue : son interrupteur et R140.</summary>
    private bool ConduiteLueDansLeDuel => ValeurDeLaPossession.ConduiteCommeLeDuel && ValeurDuJeu.UniteDeBut;
    /// <summary>R167 joue : son interrupteur et R141.</summary>
    private bool AttenteLueDansLeDuel => ValeurDeLaPossession.AttenteCommeLeDuel && ValeurDuJeu.LitLaDefense;
    /// <summary>Reprise du 2026-12-21 : le duel prévu de R166 et R167 fait les mêmes pas que le moteur (DP1 à DP5) ; éteint, le duel prévu d'avant.</summary>
    private bool DuelCommeLeMoteur => ValeurDeLaPossession.DuelPrevuCommeLeMoteur;
    /// <summary>Reprise : la portée du dribble (R47) est aussi lue comme la Physique la juge (R81), quand le duel prévu « comme le moteur » joue (avec R166 ou R167).</summary>
    private bool PorteeDuDribbleCommeLeMoteur => DuelCommeLeMoteur && (ConduiteLueDansLeDuel || AttenteLueDansLeDuel);
    /// <summary>R168 joue : son interrupteur et R140.</summary>
    private bool TirConsommeLaPossession => ValeurDeLaPossession.TirQuiConsommeLaPossession && ValeurDuJeu.UniteDeBut;
    /// <summary>R169 joue : son interrupteur et R141.</summary>
    private bool AttenteSansLeMemeTirLue => ValeurDeLaPossession.AttenteSansLeMemeTir && ValeurDuJeu.LitLaDefense;

    // ------------------------------------------------------------------ (f) élargi : le chronomètre par fonction

    private int _categorieDuChrono;
    private long _depuisLeChrono;
    private bool _chronoParti;

    /// <summary>
    /// Outil de mesure (R.3 de la reprise) : passe le chronomètre à la partie « categorie » et rend celle qu'il quittait,
    /// à lui rendre en sortant. Sans horloge prêtée (dans le jeu, dans les tests) : rien, aucune horloge n'est lue.
    /// Une horloge n'entre dans aucun résultat : le match et son empreinte sont les mêmes avec ou sans.
    /// </summary>
    private int Chrono(int categorie)
    {
        CompteursDeLaValeurDeLaPossession c = CompteursDeLaValeurDeLaPossession;
        if (c.Horloge is not { } horloge) return 0;
        long t = horloge();
        if (_chronoParti) c.Temps[_categorieDuChrono] += t - _depuisLeChrono;
        _chronoParti = true;
        _depuisLeChrono = t;
        int avant = _categorieDuChrono;
        _categorieDuChrono = categorie;
        return avant;
    }

    // ------------------------------------------------------------------ R168 : ce qui reste après un tir

    /// <summary>
    /// R168 : ce que vaut la branche d'échec d'un tir pris là où la carte de fond vaut « fond » : r × B − (1 − r) ×
    /// « valeur.plancher » (une part r où l'équipe du tireur reprend le ballon près du lieu ; le reste, l'adversaire relance).
    /// Avec r = 0 : −« valeur.plancher », au bit près (la note du tir de R140, 1).
    /// </summary>
    public double ResteApresLeTir(double fond) => _possession.PartReprise * fond - (1.0 - _possession.PartReprise) * _p.ValeurPlancher;

    /// <summary>R168, 1 et 2 : ce que vaut un tir de chance « c » pris là où la carte de fond vaut « fond » : c + (1 − c) × le reste. La même écriture pour le tir du porteur et pour un tir imaginé.</summary>
    public double ValeurDUnTir(double c, double fond) => c + (1.0 - c) * ResteApresLeTir(fond);

    /// <summary>R168, 2 : une chance de tir de lieu devenue une valeur ; règle éteinte, la chance brute.</summary>
    private double ValeurDUneChance(double c, double fond) => TirConsommeLaPossession ? ValeurDUnTir(c, fond) : c;

    /// <summary>
    /// Pour les réductions exactes : la chance sous laquelle un tir ne peut pas valoir « valeur » (règle éteinte : la valeur
    /// même, au bit près). Avec R168, l'inverse de <see cref="ValeurDUnTir"/>, pris un milliardième plus bas : la valeur
    /// croît avec la chance (le reste est toujours sous 1), et la marge couvre l'arrondi ; on ne saute jamais à tort.
    /// </summary>
    private double ChanceQuiVaut(double valeur, double fond)
    {
        if (!TirConsommeLaPossession) return valeur;
        double reste = ResteApresLeTir(fond);
        return (valeur - reste) / (1.0 - reste) - 1e-9;
    }

    // ------------------------------------------------------------------ R165 : le même tir partout

    /// <summary>
    /// R165 : c(J, Σ), la chance de tir de ce joueur sur cette photo, par la fonction et les candidats du tir du porteur
    /// (R134 ; éteinte, le seul point de R42 à pleine vitesse), lecture estimée de R158 comprise.
    /// </summary>
    // C3 : les visées gagnantes de la décision en cours (le tireur, où il était posé, le rang de sa visée), dans l'ordre
    // du calcul ; vidée au début de chaque décision du porteur. Elle ne change aucun résultat, seulement l'ordre de lecture.
    private readonly List<(string Equipe, int Numero, double X, double Y, int Visee)> _viseesGagnantes = new();

    private int ViseeGagnanteLaPlusProche(JoueurVu tireur)
    {
        int visee = -1;
        double plusPres = double.PositiveInfinity;
        foreach ((string equipe, int numero, double x, double y, int v) in _viseesGagnantes)
        {
            if (equipe != tireur.Equipe || numero != tireur.Numero) continue;
            double d2 = (x - tireur.X) * (x - tireur.X) + (y - tireur.Y) * (y - tireur.Y);
            if (d2 < plusPres) { plusPres = d2; visee = v; }
        }
        return visee;
    }

    private double ChanceDuMemeTir(PhotoDeLInstant photo, JoueurVu tireur, double acquis)
    {
        (double Y, double H)? impose = null;
        if (!TirEtGardien.ChoixDeLaVisee)
        {
            int sens = photo.SensDe(tireur.Equipe);
            impose = (Y(sens, VDuPointVise(photo, tireur.Equipe, sens)), _p.TirHauteurVisee);
        }
        // C3 (réduction exacte, reprise du 2026-12-21) : la visée qui a gagné au lieu le plus proche déjà calculé pour ce
        // tireur dans la même décision est lue la première. La somme rendue ne dépend pas de l'ordre.
        int enPremier = impose == null && !SansReductionsDeLaPossession ? ViseeGagnanteLaPlusProche(tireur) : -1;
        // R187, 6 (lot 12, éteinte dans le jeu) : la même fonction partout : la plus grande moyenne de zone, sur 3 × l'unité.
        bool parZone = ViseeParZoneLue;
        long somme = parZone
            ? _modeleDuTir.MeilleureSommeDesZones(photo, tireur, acquis, out int ecourtes, out int gagnante, enPremier, SansReductionsDeLaPossession)
            : _modeleDuTir.MeilleureSomme(photo, tireur, acquis, impose, out ecourtes, out gagnante, enPremier, SansReductionsDeLaPossession);
        if (gagnante >= 0) _viseesGagnantes.Add((tireur.Equipe, tireur.Numero, tireur.X, tireur.Y, gagnante));
        if (enPremier >= 0) CompteursDeLaValeurDeLaPossession.ChancesAvecViseeEnPremier++;
        CompteursDeLaValeurDeLaPossession.ChancesDuMemeTir++;
        CompteursDeLaValeurDeLaPossession.CandidatsEcourtes += ecourtes;
        CompteursDeLaValeurDeLaPossession.CandidatsDeTir += parZone ? ModeleDuTir.ColonnesDeZone * ModeleDuTir.BandesDeZone * _modeleDuTir.PartsDeVitesse.Count
            : impose != null ? 1 : _modeleDuTir.NombreDePoints * ModeleDuTir.NombreDeHauteurs * _modeleDuTir.PartsDeVitesse.Count;
        return (double)somme / (parZone ? _modeleDuTir.UniteDesZones : _modeleDuTir.UniteDesSommes);
    }

    /// <summary>Tests (R165, test exact ; S116) : Qtir d'un joueur sur une photo telle quelle (aucune projection), sans rien d'acquis.</summary>
    public double ChanceDeTirLue(PhotoDeLInstant photo, JoueurVu tireur) =>
        MemeTirPartoutLu
            ? ChanceDuMemeTir(photo, tireur, 0.0)
            : (double)_modeleDuTir.MeilleureSommeAuSol(photo, tireur, _valeur.PointsDeTir, 0.0) / _modeleDuTir.UniteDesSommes;

    // ------------------------------------------------------------------ R164 : un lieu vaut aussi la passe qu'on y fera ensuite

    /// <summary>
    /// V_k d'un lieu et ce qui l'explique : « Lieu », V_0 (la valeur de R141) et son détail ; « V », V_k = max(V_0 ; S_k) ;
    /// « Suite », S_k quand elle dépasse V_0 (rien sinon) ; « SuiteDe », la passe qui la donne (« passe_lobee 7 »).
    /// </summary>
    private readonly record struct ValeurAvecSuiteLue(ValeurDUnLieu Lieu, double V, double? Suite, string? SuiteDe);

    /// <summary>Réduction (a) : une valeur gardée, et le seuil avec lequel elle a été calculée (au-dessus de lui, elle est exacte).</summary>
    private readonly record struct ValeurGardee(ValeurAvecSuiteLue Valeur, double Seuil);

    /// <summary>
    /// R164 : V_k(J, P, t) sur la scène « s » (la photo du pas, ou la photo projetée Σ d'un coup d'avant). « w » : le poids
    /// du risque des passes du porteur de la décision. « seuil » : la valeur sous laquelle celui qui appelle n'a pas besoin
    /// du résultat exact (il prendra un plus grand) ; au-dessus, le résultat est exact.
    /// </summary>
    private ValeurAvecSuiteLue ValeurAvecSuite(Scene s, double pu, double pv, double t, JoueurVu jb, bool garde, double w, int k,
        JoueurVu? exclu = null, double seuil = double.NegativeInfinity)
    {
        if (SansReductionsDeLaPossession) seuil = double.NegativeInfinity;
        if (k <= 0 || !SuiteLue)
        {
            ValeurDUnLieu seul = ValeurLue(s, pu, pv, t, jb, garde, exclu, seuil: seuil);
            return new ValeurAvecSuiteLue(seul, seul.Q, null, null);
        }
        var cle = (jb.Numero, pu, pv, t, k, garde, exclu?.Numero ?? -1);
        // Réduction (a). Une valeur gardée sert si elle a été calculée sans seuil (tout y est exact) ; ou, pour un appel
        // qui a lui-même un seuil (il ne lit que V), si elle est exacte (au-dessus de son seuil) ou si l'on sait déjà
        // qu'elle ne dépasse pas le seuil de cet appel.
        if (!SansReductionsDeLaPossession && s.Valeurs != null && s.Valeurs.TryGetValue(cle, out ValeurGardee gardee)
            && (double.IsNegativeInfinity(gardee.Seuil)
                || (!double.IsNegativeInfinity(seuil) && (gardee.Valeur.V > gardee.Seuil || seuil >= gardee.Seuil))))
        {
            CompteursDeLaValeurDeLaPossession.ValeursEnMemoire++;
            return gardee.Valeur;
        }

        // La photo projetée Σ = Π(P, t), construite même quand Q n'en a pas besoin (lieu hors de portée de tir).
        Projection pr = ProjectionDe(s);
        int presseur = Presseur(pr, pu, pv, garde, exclu, out double reaction, out bool avecSaVitesse, s, jb, t);
        PhotoDeLInstant sigma = Projeter(s, pr, pu, pv, t, jb, exclu, presseur, reaction, avecSaVitesse, out JoueurVu pose);
        int? couvreur = _couvreurDePi;
        double? recul = _reculDePi;
        ValeurDUnLieu lieu = ValeurLue(s, pu, pv, t, jb, garde, exclu, sigma, pose, seuil, presseurConnu: (presseur, reaction, avecSaVitesse))
            with { Couvreur = couvreur, Recul = recul };

        // S_k ne compte que si elle dépasse V_0 (V_k = max) et le seuil de celui qui appelle.
        double plancher = SansReductionsDeLaPossession ? double.NegativeInfinity : lieu.Q > seuil ? lieu.Q : seuil;
        // R174 (lot « jeu ouvert », éteinte dans le jeu) : le receveur ne joue la suite que s'il a gardé le ballon jusqu'à la
        // fin de son contrôle : V_k = max(V_0 ; net(S_k ; g0)). S_k ne compte que si net(S_k ; g0) dépasse le plancher.
        bool dispute = lieu.G0 < 1.0;
        if (dispute) plancher = SeuilAvantLeDuelDAccueil(plancher, lieu.G0, lieu.PerteAuLieu);
        (double note, string? de) = MeilleureSuite(s, sigma, pose, w, k, plancher);
        if (dispute && de != null) note = lieu.G0 * note - (1.0 - lieu.G0) * lieu.PerteAuLieu;
        ValeurAvecSuiteLue valeur = de != null && note > lieu.Q
            ? new ValeurAvecSuiteLue(lieu, note, note, de)
            : new ValeurAvecSuiteLue(lieu, lieu.Q, null, null);
        (s.Valeurs ??= new SortedDictionary<(int Numero, double U, double V, double T, int K, bool Garde, int Exclu), ValeurGardee>())[cle] = new ValeurGardee(valeur, seuil);
        return valeur;
    }

    /// <summary>
    /// R164, 1 : S_k(J, P, t), la meilleure suite : sur la scène vue par J dans Σ (J porteur, en P, à vitesse nulle), la plus
    /// haute note p_j × V_{k−1}(J_j, L_j, t_j) − w × (1 − p_j) × Qadv(E_j) de ses passes au sol et lobées vers un partenaire
    /// vu (R33, sa vision ; R37, le hors-jeu lu sur Σ). Aucune préférence, aucun bruit, aucun tirage. Rend la note et la
    /// passe qui la donne ; « de » est rien si aucune passe n'est possible ou si aucune ne dépasse « plancher » (la note
    /// rendue n'est alors pas exacte : elle ne dépasse pas le plancher).
    /// </summary>
    private (double Note, string? De) MeilleureSuite(Scene parent, PhotoDeLInstant sigma, JoueurVu pose, double w, int k, double plancher)
    {
        int avant = Chrono(CompteursDeLaValeurDeLaPossession.TempsDeSk);
        (double, string?) suite = LaMeilleureSuite(parent, sigma, pose, w, k, plancher);
        Chrono(avant);
        return suite;
    }

    private (double Note, string? De) LaMeilleureSuite(Scene parent, PhotoDeLInstant sigma, JoueurVu pose, double w, int k, double plancher)
    {
        CompteursDeLaValeurDeLaPossession c = CompteursDeLaValeurDeLaPossession;
        c.SuitesEvaluees++;
        Scene vue = Regarder(PhotoDuCoupSuivant(sigma, pose), pose);
        double technique = _p.PasseGainTechnique * (N(vue, "passe") - 0.5);
        var cibles = CiblesDesPasses(vue);
        bool reduire = !SansReductionsDeLaPossession;

        // 1. Ce qui se sait de chaque passe AVANT la valeur de son lieu : sa réussite p, son lieu, son moment, ce que
        //    coûte sa perte ; dans l'ordre de R32 (les passes au sol, puis les lobées), qui départage les notes égales (R49).
        var passes = new List<PasseDeSuite>(2 * cibles.Count);
        // R236 (lot 29, éteinte dans le jeu) : la même lecture que les options du porteur, pour la passe qu'on fera ensuite.
        double[]? fermetures = Lot29.ChoixDuLob ? new double[cibles.Count] : null;
        int rang = -1;
        foreach ((JoueurVu j, double ju, double jv, double du, double dv, double d) in cibles)
        {
            rang++;
            c.PassesDeSuite++;
            double p = ReussiteDeLaPasseAuSol(vue, j, ju, jv, du, dv, d, technique, out PassePrevue? prevue, out double f, out _);
            if (fermetures != null) fermetures[rang] = f;
            // R141, 2 : le lieu est la rencontre W, au temps du ballon jusqu'à W plus « controle.delai » ; E = W.
            prevue ??= LaLigneDePasse.Prevoir(_ligne, vue.U, vue.V, du, dv, AdversaireDeLaLigne(j, ju, jv));
            passes.Add(PasseDeSuiteVers(vue, passes.Count, OptionPasseAuSol, j, prevue.Rencontre.U, prevue.Rencontre.V, TempsALaRencontre(prevue) + _p.ControleDelai * DureeDuPas, p, w));
        }
        rang = -1;
        foreach ((JoueurVu j, _, _, double du, double dv, double d) in cibles)
        {
            rang++;
            if (d < _p.LobeeDistanceMin) continue;
            if (fermetures != null && LobeEcartee(d, fermetures[rang])) continue;
            c.PassesDeSuite++;
            double p = ReussiteDeLaPasseLobee(vue, du, dv, d, technique, out _);
            passes.Add(PasseDeSuiteVers(vue, passes.Count, OptionPasseLobee, j, du, dv, d / _valeur.LobeeVitesse + _p.ControleDelai * DureeDuPas, p, w));
        }

        // 2. C2 (réduction exacte, reprise du 2026-12-21) : les passes sont lues de la plus prometteuse à la moins
        //    prometteuse, pour que la meilleure note monte vite et que les lieux suivants soient coupés plus tôt. Le rang :
        //    p × B − perte, B la carte de fond du lieu (une valeur plus petite ou égale à la note : V ≥ V_0 ≥ B). Le plus
        //    grand ne dépend pas de l'ordre ; à note égale, la passe que l'ordre de R32 donnait la première est gardée.
        //    R174 (lot « jeu ouvert ») : p × B − perte n'est plus un minorant de la note (un receveur disputé vaut moins que
        //    B) ; allumée, les passes sont lues dans l'ordre de R32 (spécification, R174, 5). Le plus grand n'en dépend pas.
        if (reduire && !(JeuOuvert.ReceptionDisputee && DuelCommeLeMoteur)) passes.Sort(static (a, b) => a.Plancher != b.Plancher ? b.Plancher.CompareTo(a.Plancher) : a.Rang.CompareTo(b.Rang));

        // 3. Les notes. C1 (réduction exacte) : la borne haute vraie de la valeur d'un lieu qui s'écrit sans rien calculer
        //    est 1. Preuve, sous les conditions lues ici (sinon C1 ne fait rien) : une réussite est bornée dans [0 ; 1], le
        //    plancher et le poids du risque ne sont pas négatifs, « menace.max » ne dépasse pas 1 (refusé au chargement).
        //    Alors la carte de fond est dans [0 ; 1] ; une chance de tir est une somme entière sur son unité, dans [0 ; 1] ;
        //    avec R168, c + (1 − c) × reste, le reste ne dépassant pas la carte ; Q = le plus grand des trois ; une perte
        //    n'est jamais négative ; et S_k = p × V − perte ne dépasse pas V. Donc V ≤ 1 à toute profondeur. Si p − perte
        //    est strictement sous la meilleure note déjà trouvée (marge d'arrondi comprise), la passe ne peut ni la dépasser
        //    ni l'égaler : ni Σ, ni Π, ni la course libre, ni la chance de tir de son lieu ne sont calculées.
        //    (Une borne plus serrée de la chance de tir, visée par visée, est déjà ce que fait MeilleureSomme avec le seuil
        //    qu'on lui passe : hors cadre, trop haut, disque du gardien ; la refaire ici coûterait ce qu'elle épargne.)
        bool borneVraie = reduire && _p.ProbabiliteMin >= 0.0 && _p.ProbabiliteMax <= 1.0 && _p.ValeurPlancher >= 0.0 && w >= 0.0 && _valeur.MenaceMax <= 1.0;
        double meilleure = plancher;
        string? de = null;
        int rangDeLaMeilleure = int.MaxValue;
        foreach (PasseDeSuite q in passes)
        {
            if (borneVraie && !double.IsNegativeInfinity(meilleure) && q.P - q.Perte < meilleure - Maths.Absolu(meilleure) * 1e-9 - 1e-12)
            {
                c.PassesEcarteesParLaBorne++;
                continue;
            }
            double note = NoteDUneSuite(vue, q, w, k, meilleure);
            if (note > meilleure || (note == meilleure && de != null && q.Rang < rangDeLaMeilleure))
            {
                meilleure = note;
                de = $"{q.Option} {q.Joueur.Numero}";
                rangDeLaMeilleure = q.Rang;
            }
        }
        // R177, 5 (lot « jeu ouvert », éteinte dans le jeu) : sur l'aile, dans le dernier tiers, le centre du joueur imaginé
        // vers un partenaire s'ajoute à ses passes, sans préférence ; après elles dans l'ordre de R32 : il ne gagne que s'il
        // dépasse. Toujours calculé (aucune réduction ne le saute).
        if (JeuOuvert.CentreVersUnPartenaire && ValeurDuJeu.CentreSurAileLibre && SurLAileDansLeDernierTiers(vue.U, vue.V)
            && CentreVersUnPartenaire(vue, w, technique, compter: false) is CentreEvalue centre && centre.Note > meilleure)
        {
            meilleure = centre.Note;
            de = $"{OptionCentre} {centre.Joueur.Numero}";
        }
        return (meilleure, de);
    }

    /// <summary>Une passe de suite avant la valeur de son lieu : son rang dans l'ordre de R32, sa réussite, son lieu et son moment, ce que coûte sa perte, et p × B − perte (son rang de lecture, C2).</summary>
    private readonly record struct PasseDeSuite(int Rang, string Option, JoueurVu Joueur, double U, double V, double T, double P, double Perte, double Plancher);

    private PasseDeSuite PasseDeSuiteVers(Scene vue, int rang, string option, JoueurVu j, double lu, double lv, double tj, double p, double w)
    {
        double perte = w * (1.0 - p) * ValeurDeLaPerte(vue, lu, lv);
        return new PasseDeSuite(rang, option, j, lu, lv, tj, p, perte, p * CarteDeFond(Distance(lu, lv, _longueur, 0.0)) - perte);
    }

    /// <summary>La note d'une passe de suite : p × V_{k−1}(lieu) − w × (1 − p) × Qadv(E), E = le lieu ; la valeur du lieu n'est calculée exactement qu'au-dessus du seuil qui ferait dépasser (ou égaler) « meilleure ».</summary>
    private double NoteDUneSuite(Scene vue, PasseDeSuite q, double w, int k, double meilleure)
    {
        // Le seuil exact serait (meilleure + perte) / p ; pris un peu plus bas, l'arrondi ne fait jamais sauter à tort.
        double seuil = double.NegativeInfinity;
        if (!double.IsNegativeInfinity(meilleure) && q.P > 0.0)
        {
            double exact = (meilleure + q.Perte) / q.P;
            seuil = exact - Maths.Absolu(exact) * 1e-9 - 1e-12;
        }
        ValeurAvecSuiteLue v = ValeurAvecSuite(vue, q.U, q.V, q.T, q.Joueur, garde: false, w, k - 1, null, seuil);
        return q.P * v.V - q.Perte;
    }

    /// <summary>
    /// R164, 4 : la photo Σ telle que le joueur posé la lit pour ses passes : ses partenaires à vitesse nulle (il ne voit
    /// pas leurs courses futures), et aucune remise à jouer (le coup suivant est du jeu courant). Une copie ; les
    /// adversaires ne changent pas.
    /// </summary>
    private static PhotoDeLInstant PhotoDuCoupSuivant(PhotoDeLInstant sigma, JoueurVu pose)
    {
        bool rienAChanger = sigma.RemiseAJouer == null;
        if (rienAChanger)
            foreach (JoueurVu j in sigma.Joueurs)
                if (j.Equipe == pose.Equipe && (j.Vx != 0.0 || j.Vy != 0.0)) { rienAChanger = false; break; }
        if (rienAChanger) return sigma;
        var joueurs = new List<JoueurVu>(sigma.Joueurs.Count);
        foreach (JoueurVu j in sigma.Joueurs)
            joueurs.Add(j.Equipe == pose.Equipe && (j.Vx != 0.0 || j.Vy != 0.0) ? j with { Vx = 0.0, Vy = 0.0 } : j);
        return sigma with { Joueurs = joueurs, RemiseAJouer = null };
    }

    // ------------------------------------------------------------------ les compteurs (a) à (e)

    /// <summary>Compteurs (a) et (b), à chaque décision du porteur (cas « jeu ») : l'option choisie, sa composante, la distance au but.</summary>
    private void CompterLaPossessionALaDecision(Scene s, long attente, string cas, List<NoteDOption> options, List<DetailDOption>? details, string? choix)
    {
        FermerLesGardesALaDecision(s);
        CompteursDeLaValeurDeLaPossession.DecisionsDuPorteur++;
        if (cas != CasJeu) return;
        CompteursDeLaValeurDeLaPossession c = CompteursDeLaValeurDeLaPossession;
        int e = Rang(s.Equipe.Nom);
        double dbut = Distance(s.U, s.V, _longueur, 0.0);
        // (b) Une possession est « arrivée » à sa première décision à moins de 25 m du centre du but ; comptée une fois.
        if (dbut < CompteursDeLaValeurDeLaPossession.DistanceDArrivee && !_possessionArrivee[e])
        {
            _possessionArrivee[e] = true;
            c.PossessionsArrivees[e]++;
        }
        bool dansLaBande = dbut >= CompteursDeLaValeurDeLaPossession.BandeBasse && dbut < CompteursDeLaValeurDeLaPossession.BandeHaute;
        if (dansLaBande) c.DecisionsDansLaBande[e]++;
        if (choix == null) return;
        int rang = RangDuChoix(options, choix);
        if (choix == OptionTir)
        {
            c.TirsChoisis[e]++;
            // (b) Une possession arrivée qui finit en tir : comptée une fois.
            if (_possessionArrivee[e] && !_possessionAvecTir[e])
            {
                _possessionAvecTir[e] = true;
                c.PossessionsArriveesAvecTir[e]++;
            }
            if (attente == _p.ControleDelai) c.TirsALaPremiereDecision[e]++;
            if (dansLaBande) c.TirsDansLaBande[e]++;
            return;
        }
        if (rang < 0) return;
        NoteDOption o = options[rang];
        ValeurNotee? valeur = details != null ? details[rang].Valeur : null;
        bool parLaSuite = valeur?.Composante == ComposanteSuite;
        if (parLaSuite) c.ChoixParLaSuite++;
        if (choix is OptionPasseAuSol or OptionPasseLobee)
        {
            bool arriere = o.U - s.U < -CompteursDeLaValeurDeLaPossession.RetraitEnMetres;
            if (o.U - s.U > CompteursDeLaValeurDeLaPossession.RetraitEnMetres) c.PassesChoisiesVersLAvant++;
            bool aile = Maths.Absolu(o.V - s.V) > CompteursDeLaValeurDeLaPossession.ChangementDAileEnMetres;
            c.PassesChoisies++;
            // Lot « jeu ouvert », compteur (c), hors journal : la passe choisie va-t-elle vers un receveur dont la réception est disputée (R174) ?
            if (JeuOuvert.ReceptionDisputee)
            {
                if (valeur?.GardeALaDecision != null) CompteursDuJeuOuvert.PassesChoisiesDisputees++;
                else CompteursDuJeuOuvert.PassesChoisiesLibres++;
            }
            if (arriere) c.PassesChoisiesVersLArriere++;
            if (aile) c.PassesChoisiesChangementDAile++;
            if (parLaSuite)
            {
                c.PassesParLaSuite++;
                if (arriere) c.PassesParLaSuiteVersLArriere++;
                if (aile) c.PassesParLaSuiteChangementDAile++;
            }
            return;
        }
        // Compteur (c) : une conduite ou une attente choisie est suivie jusqu'à la décision suivante du porteur.
        bool conduite = choix is OptionConduiteBut or OptionConduiteDroite or OptionConduiteGauche or OptionConduiteAile;
        if (!conduite && choix != OptionTemporisation) return;
        int type = conduite ? 0 : 1;
        // La perte prévue : celle du duel prévu (R166, R167 allumées) ; sinon 1 − p de la règle en vigueur (R44, R141, 3).
        double prevue = valeur?.Duel is DuelPrevu duel ? duel.Perte : 1.0 - o.Reussite;
        int tranche = type * CompteursDeLaValeurDeLaPossession.Tranches + CompteursDeLaValeurDeLaPossession.TrancheDe(prevue);
        c.GardesSuivies[type]++;
        c.SommeDesPertesPrevues[type] += prevue;
        c.GardesParTranche[tranche]++;
        c.SommePrevueParTranche[tranche] += prevue;
        int? presseurPrevu = null;
        bool contactPrevu = false, taclePrevu = false, arretPrevu = false;
        long? pasDuTaclePrevu = null;
        if (valeur?.Duel is DuelPrevu lu)
        {
            presseurPrevu = lu.Presseur;
            contactPrevu = lu.Contact != null;
            taclePrevu = lu.Perte > 0.0;
            arretPrevu = lu.ArretPar != null;
            // Le pas joué où le tacle est prévu. Duel prévu « comme le moteur » : le test du pas j se fait sur la photo
            // P + j − 1, le geste est joué au pas P + j. Ancien duel prévu : le contact au pas k se lit après k déplacements,
            // soit sur la photo P + k, jouée au pas P + k + 1 (le décalage E7 de la reprise).
            if (lu.TacleAuPas is int j) pasDuTaclePrevu = s.Photo.Pas + j;
            else if (taclePrevu && lu.Contact is int k) pasDuTaclePrevu = s.Photo.Pas + k + 1;
            if (contactPrevu) c.ContactsPrevus[type]++;
            if (taclePrevu) c.TaclesPrevus[type]++;
            if (arretPrevu) c.ArretsPrevus[type]++;
            if (presseurPrevu != null) c.GardesAvecPresseur[type]++;
        }
        long ancienHorizon = conduite ? CompteursDeLaValeurDeLaPossession.HorizonDeLaConduite : CompteursDeLaValeurDeLaPossession.HorizonDeLAttente;
        _gardesSuivies.Add(new GardeSuivie(s.Equipe.Nom, s.Porteur.Numero, s.Photo.Pas,
            s.Photo.Pas + (ancienHorizon > _p.Periode ? ancienHorizon : _p.Periode), type, tranche, presseurPrevu, contactPrevu, taclePrevu, pasDuTaclePrevu, arretPrevu));
    }

    /// <summary>Compteur (c) : toute décision du porteur ferme l'horizon des gardes ouvertes de son équipe (les duels joués après elle ne leur appartiennent plus).</summary>
    private void FermerLesGardesALaDecision(Scene s)
    {
        foreach (GardeSuivie g in _gardesSuivies)
            if (g.Fin == null && g.Equipe == s.Equipe.Nom && g.Pas < s.Photo.Pas) g.Fin = s.Photo.Pas;
    }

    /// <summary>Le rang de l'option choisie dans la liste : la plus haute note de ce nom (R49 : à égalité, la première).</summary>
    private static int RangDuChoix(List<NoteDOption> options, string choix)
    {
        int rang = -1;
        for (int i = 0; i < options.Count; i++)
            if (options[i].Option == choix && (rang < 0 || options[i].Note > options[rang].Note)) rang = i;
        return rang;
    }

    /// <summary>
    /// Compteur (c) : une conduite ou une attente choisie à la photo « Pas ». « Fin » : la photo de la décision suivante du
    /// porteur (rien tant qu'elle n'est pas venue) : un duel joué au pas « Fin » ou avant appartient à cette garde.
    /// « Limite » : la dernière photo de l'ancienne mesure (M1). « Tranche » : type × 5 + tranche de perte prévue.
    /// </summary>
    private sealed class GardeSuivie(string equipe, int numero, long pas, long limite, int type, int tranche, int? presseurPrevu, bool contactPrevu,
        bool taclePrevu, long? pasDuTaclePrevu, bool arretPrevu)
    {
        public string Equipe { get; } = equipe;
        public int Numero { get; } = numero;
        public long Pas { get; } = pas;
        public long Limite { get; } = limite;
        public int Type { get; } = type;
        public int Tranche { get; } = tranche;
        public int? PresseurPrevu { get; } = presseurPrevu;
        public bool ContactPrevu { get; } = contactPrevu;
        public bool TaclePrevu { get; } = taclePrevu;
        public long? PasDuTaclePrevu { get; } = pasDuTaclePrevu;
        public bool ArretPrevu { get; } = arretPrevu;
        public long? Fin { get; set; }
        public bool DesigneChange { get; set; }
        public bool ArretVu { get; set; }
    }

    /// <summary>Compteur (c) : le TACLER que la Décision a donné à un pas (le pas joué, le tacleur, le porteur visé), par équipe du tacleur.</summary>
    private readonly (long Pas, int Tacleur, int Porteur)?[] _tacleDonne = new (long, int, int)?[2], _tacleDonneAvant = new (long, int, int)?[2];

    /// <summary>Compteur (d) : un tir frappé au pas « Pas » par cette équipe, suivi 3 s.</summary>
    private readonly record struct TirSuivi(string Equipe, long Pas);

    // Pour les compteurs seulement, jamais lus par une règle.
    private readonly bool[] _possessionArrivee = new bool[2], _possessionAvecTir = new bool[2];
    private string? _equipeDeLaPossessionComptee;
    private readonly List<GardeSuivie> _gardesSuivies = new();
    private readonly List<TirSuivi> _tirsSuivis = new();
    private long _pasDeLaDerniereFrappeComptee = -1;
    private (string Equipe, int Passeur, int? Vise, long Pas)? _passeDAvant;

    /// <summary>
    /// Compteurs (b), (c), (d) et (e), une fois par pas, règles allumées ou non, sur la photo : la possession qui change de
    /// camp (une possession : une suite de pas où la même équipe a la possession lisible) ; les gardes suivies ; les tirs
    /// suivis ; les passes qui reviennent au passeur d'avant.
    /// </summary>
    private void CompterLaValeurDeLaPossession(PhotoDeLInstant photo)
    {
        CompteursDeLaValeurDeLaPossession c = CompteursDeLaValeurDeLaPossession;
        c.Regles = ValeurDeLaPossession;
        c.PassesSuivantes = _possession.PassesSuivantes;

        // (b) La possession : comptée quand elle commence ; elle finit quand l'autre équipe la prend.
        string? equipe = PossessionLisible(photo)?.Nom;
        if (equipe != null && equipe != _equipeDeLaPossessionComptee)
        {
            _equipeDeLaPossessionComptee = equipe;
            c.Possessions[Rang(equipe)]++;
            _possessionArrivee[0] = _possessionArrivee[1] = _possessionAvecTir[0] = _possessionAvecTir[1] = false;
        }
        if (equipe != null) c.PasDePossession[Rang(equipe)]++;

        // (c) Les gardes suivies (reprise du 21/12, R.5). Sur la photo q : le duel joué au pas q, s'il y en a un, a été décidé
        // sur la photo q − 1 ; il appartient à la garde si la décision suivante du porteur n'est pas venue avant (q ≤ Fin).
        for (int i = _gardesSuivies.Count - 1; i >= 0; i--)
        {
            GardeSuivie g = _gardesSuivies[i];
            JoueurVu? j = Chercher(photo, g.Equipe, g.Numero);
            bool tient = j != null && photo.Ballon.Etat == BallonSurLeTerrain.Tenu && photo.Ballon.EquipeDuPorteur == g.Equipe && photo.Ballon.NumeroDuPorteur == g.Numero;
            bool dansLaGarde = g.Fin == null || photo.Pas <= g.Fin;
            if (j?.PasDuDernierDuelAuSol is long q && q > g.Pas && q <= g.Limite)
            {
                // Une faute subie (ballon mort) n'est pas une perte ; un défenseur éliminé non plus.
                if (!tient && photo.Ballon.Etat != BallonSurLeTerrain.Mort)
                {
                    c.PertesAncienneMesure[g.Type]++;
                    // Le déclencheur : la Décision a-t-elle donné, pour ce pas, un TACLER sur ce porteur ? (Un TACLER qu'elle
                    // donne n'est jamais refusé par la Physique : R80 lit les conditions de R81 ; face à un DRIBBLER du même
                    // pas, c'est le tacle qui fait le duel, déclencheur « tacle_et_dribble ».)
                    (long Pas, int Tacleur, int Porteur)? tacle = _tacleDonneAvant[Rang(Autre(g.Equipe))];
                    bool lisible = q == photo.Pas;
                    bool parTacle = lisible && tacle is (long pasDuTacle, _, int vise) && pasDuTacle == q && vise == g.Numero;
                    if (!lisible) c.PertesDeDeclencheurInconnu[g.Type]++;
                    else if (!parTacle) c.PertesDansUnDribble[g.Type]++;
                    else if (!dansLaGarde) c.PertesApresLaDecisionSuivante[g.Type]++;
                    else
                    {
                        c.PertesConstatees[g.Type]++;
                        c.PertesParTranche[g.Tranche]++;
                        if (g.ContactPrevu) c.PertesAvecContactPrevu[g.Type]++;
                        if (g.TaclePrevu) c.PertesAvecTaclePrevu[g.Type]++;
                        if (g.PasDuTaclePrevu == q) c.PertesAvecTacleAuMemePas[g.Type]++;
                        else if (g.PasDuTaclePrevu != null) c.PertesAvecTacleAUnAutrePas[g.Type]++;
                        if (g.PresseurPrevu is int prevu && tacle!.Value.Tacleur == prevu) c.PertesParLePresseurPrevu[g.Type]++;
                    }
                }
                _gardesSuivies.RemoveAt(i);
                continue;
            }
            if (j == null || photo.Pas >= g.Limite) { _gardesSuivies.RemoveAt(i); continue; }
            if (g.Fin != null || !tient) continue;
            // R155 : la conduite arrêtée par un corps avant la décision suivante (le porteur redécide sur cette photo).
            bool arrete = photo.PasDeLaConduiteBloquee is long bloquee && bloquee > g.Pas;
            if (arrete && !g.ArretVu)
            {
                g.ArretVu = true;
                c.ArretsConstates[g.Type]++;
                if (g.ArretPrevu) c.ArretsPrevusEtConstates[g.Type]++;
            }
            // L'horizon finit sur cette photo si le porteur y redécide : « decision.periode » pas après, ou après l'arrêt.
            if (arrete || photo.Pas - g.Pas >= _p.Periode) { g.Fin = photo.Pas; continue; }
            // PV-7 : le défenseur désigné sur le porteur à ce pas de l'horizon n'est plus le presseur prévu.
            if (g.PresseurPrevu is int presseur && !g.DesigneChange
                && !(_designationsDuPas[Rang(Autre(g.Equipe))] is DesignationVue d && d.NumeroDuPorteurVu == g.Numero && d.NumeroDuDefenseur == presseur))
            {
                g.DesigneChange = true;
                c.DesigneChange[g.Type]++;
            }
        }

        // (d) et (e) : la frappe du pas, lue une fois.
        if (photo.Frappe is FrappeVue f && f.Pas != _pasDeLaDerniereFrappeComptee)
        {
            _pasDeLaDerniereFrappeComptee = f.Pas;
            if (f.Genre == GenreDuTir) _tirsSuivis.Add(new TirSuivi(f.Equipe, f.Pas));
            else if (f.Genre == GenrePasse)
            {
                c.PassesFrappees++;
                if (_passeDAvant is { } avant && avant.Equipe == f.Equipe && avant.Vise == f.Numero && f.NumeroVise == avant.Passeur
                    && f.Pas - avant.Pas < CompteursDeLaValeurDeLaPossession.PasDUneBoucle) c.PassesEnBoucle++;
                _passeDAvant = (f.Equipe, f.Numero, f.NumeroVise, f.Pas);
            }
        }
        for (int i = _tirsSuivis.Count - 1; i >= 0; i--)
        {
            TirSuivi t = _tirsSuivis[i];
            // Un but : le coup d'envoi suit ; le tir n'est pas « non marqué », il sort du compte.
            if (photo.RemiseAttendue is RemiseVue r && r.Sorte == SorteCoupDEnvoi && r.Pas > t.Pas) { _tirsSuivis.RemoveAt(i); continue; }
            bool repris = photo.Pas > t.Pas && photo.Ballon.Etat == BallonSurLeTerrain.Tenu && photo.Ballon.EquipeDuPorteur == t.Equipe;
            if (repris || photo.Pas - t.Pas >= CompteursDeLaValeurDeLaPossession.PasApresLeTir)
            {
                c.TirsNonMarques++;
                if (repris) c.TirsNonMarquesRepris++;
                _tirsSuivis.RemoveAt(i);
            }
        }
    }
}
