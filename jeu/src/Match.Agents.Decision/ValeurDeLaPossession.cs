using Jeu.Match.Agents.Etat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// Lot « valeur de la possession » du 2026-12-21 (R164 à R169 ; spécification
/// specs/moteur-de-match/09-lot-valeur-de-la-possession.md) : les six interrupteurs, un par règle, hors du fichier de
/// réglages. Tous faux dans le jeu : le moteur redonne alors les empreintes d'avant le lot, au bit près. Chacun n'éteint
/// que sa règle. « Sans effet sans » (aucun refus) : R164, R165, R167 et R169 sans R141 ; R165 sans R133 ; R166 et R168
/// sans R140 ; se lit dans les propriétés « …Lue » de la Décision.
/// </summary>
public sealed record InterrupteursDeLaValeurDeLaPossession(
    bool PossessionAPlusieursCoups = false, bool MemeTirPartout = false, bool ConduiteCommeLeDuel = false,
    bool AttenteCommeLeDuel = false, bool TirQuiConsommeLaPossession = false, bool AttenteSansLeMemeTir = false)
{
    public static readonly InterrupteursDeLaValeurDeLaPossession Eteints = new();
    public static readonly InterrupteursDeLaValeurDeLaPossession Allumes = new(true, true, true, true, true, true);

    /// <summary>Vrai si une règle au moins est allumée (pour l'écriture des compteurs).</summary>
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
    public long[] GardesSuivies { get; } = new long[2];
    public double[] SommeDesPertesPrevues { get; } = new double[2];
    public long[] PertesConstatees { get; } = new long[2];
    /// <summary>Parmi les gardes suivies, celles où un contact était prévu ; celles où un tacle était prévu (perte au-dessus de 0).</summary>
    public long[] ContactsPrevus { get; } = new long[2];
    public long[] TaclesPrevus { get; } = new long[2];
    /// <summary>
    /// Parmi les pertes constatées (duel prévu allumé) : celles où un contact était prévu ; celles où un tacle était prévu ;
    /// celles où le défenseur du duel joué est le presseur que le duel prévu nommait. Pour dire quel point sans source
    /// l'écart met en cause (PV-5 à PV-9) ; rien ne les lit.
    /// </summary>
    public long[] PertesAvecContactPrevu { get; } = new long[2];
    public long[] PertesAvecTaclePrevu { get; } = new long[2];
    public long[] PertesParLePresseurPrevu { get; } = new long[2];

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
    /// <summary>R168 joue : son interrupteur et R140.</summary>
    private bool TirConsommeLaPossession => ValeurDeLaPossession.TirQuiConsommeLaPossession && ValeurDuJeu.UniteDeBut;
    /// <summary>R169 joue : son interrupteur et R141.</summary>
    private bool AttenteSansLeMemeTirLue => ValeurDeLaPossession.AttenteSansLeMemeTir && ValeurDuJeu.LitLaDefense;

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
    private double ChanceDuMemeTir(PhotoDeLInstant photo, JoueurVu tireur, double acquis)
    {
        (double Y, double H)? impose = null;
        if (!TirEtGardien.ChoixDeLaVisee)
        {
            int sens = photo.SensDe(tireur.Equipe);
            impose = (Y(sens, VDuPointVise(photo, tireur.Equipe, sens)), _p.TirHauteurVisee);
        }
        long somme = _modeleDuTir.MeilleureSomme(photo, tireur, acquis, impose, out int ecourtes, SansReductionsDeLaPossession);
        CompteursDeLaValeurDeLaPossession.ChancesDuMemeTir++;
        CompteursDeLaValeurDeLaPossession.CandidatsEcourtes += ecourtes;
        return (double)somme / _modeleDuTir.UniteDesSommes;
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
        (double note, string? de) = MeilleureSuite(s, sigma, pose, w, k, plancher);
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
        CompteursDeLaValeurDeLaPossession c = CompteursDeLaValeurDeLaPossession;
        c.SuitesEvaluees++;
        Scene vue = Regarder(PhotoDuCoupSuivant(sigma, pose), pose);
        double technique = _p.PasseGainTechnique * (N(vue, "passe") - 0.5);
        double meilleure = plancher;
        string? de = null;
        var cibles = CiblesDesPasses(vue);
        bool reduire = !SansReductionsDeLaPossession;
        foreach ((JoueurVu j, double ju, double jv, double du, double dv, double d) in cibles)
        {
            c.PassesDeSuite++;
            double p = ReussiteDeLaPasseAuSol(vue, j, ju, jv, du, dv, d, technique, out PassePrevue? prevue, out _, out _);
            // R141, 2 : le lieu est la rencontre W, au temps du ballon jusqu'à W plus « controle.delai » ; E = W.
            prevue ??= LaLigneDePasse.Prevoir(_ligne, vue.U, vue.V, du, dv, AdversaireDeLaLigne(j, ju, jv));
            double note = NoteDUneSuite(vue, j, prevue.Rencontre.U, prevue.Rencontre.V, TempsALaRencontre(prevue) + _p.ControleDelai * DureeDuPas, p, w, k, meilleure);
            if (note > meilleure) { meilleure = note; de = $"{OptionPasseAuSol} {j.Numero}"; }
        }
        foreach ((JoueurVu j, _, _, double du, double dv, double d) in cibles)
        {
            if (d < _p.LobeeDistanceMin) continue;
            c.PassesDeSuite++;
            double p = ReussiteDeLaPasseLobee(vue, du, dv, d, technique, out _);
            double note = NoteDUneSuite(vue, j, du, dv, d / _valeur.LobeeVitesse + _p.ControleDelai * DureeDuPas, p, w, k, meilleure);
            if (note > meilleure) { meilleure = note; de = $"{OptionPasseLobee} {j.Numero}"; }
        }
        return (meilleure, de);
    }

    /// <summary>La note d'une passe de suite : p × V_{k−1}(lieu) − w × (1 − p) × Qadv(E), E = le lieu ; la valeur du lieu n'est calculée exactement qu'au-dessus du seuil qui ferait dépasser « meilleure ».</summary>
    private double NoteDUneSuite(Scene vue, JoueurVu j, double lu, double lv, double tj, double p, double w, int k, double meilleure)
    {
        double perte = w * (1.0 - p) * ValeurDeLaPerte(vue, lu, lv);
        // Le seuil exact serait (meilleure + perte) / p ; pris un peu plus bas, l'arrondi ne fait jamais sauter à tort.
        double seuil = double.NegativeInfinity;
        if (!double.IsNegativeInfinity(meilleure) && p > 0.0)
        {
            double exact = (meilleure + perte) / p;
            seuil = exact - Maths.Absolu(exact) * 1e-9 - 1e-12;
        }
        ValeurAvecSuiteLue v = ValeurAvecSuite(vue, lu, lv, tj, j, garde: false, w, k - 1, null, seuil);
        return p * v.V - perte;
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
        // Compteur (c) : une conduite ou une attente choisie est suivie jusqu'à son horizon.
        bool conduite = choix is OptionConduiteBut or OptionConduiteDroite or OptionConduiteGauche or OptionConduiteAile;
        if (!conduite && choix != OptionTemporisation) return;
        int type = conduite ? 0 : 1;
        // La perte prévue : celle du duel prévu (R166, R167 allumées) ; sinon 1 − p de la règle en vigueur (R44, R141, 3).
        double prevue = valeur?.Duel is DuelPrevu duel ? duel.Perte : 1.0 - o.Reussite;
        c.GardesSuivies[type]++;
        c.SommeDesPertesPrevues[type] += prevue;
        int? presseurPrevu = null;
        bool contactPrevu = false, taclePrevu = false;
        if (valeur?.Duel is DuelPrevu lu)
        {
            presseurPrevu = lu.Presseur;
            contactPrevu = lu.Contact != null;
            taclePrevu = lu.Perte > 0.0;
            if (contactPrevu) c.ContactsPrevus[type]++;
            if (taclePrevu) c.TaclesPrevus[type]++;
        }
        _gardesSuivies.Add(new GardeSuivie(s.Equipe.Nom, s.Porteur.Numero, s.Photo.Pas,
            s.Photo.Pas + (conduite ? CompteursDeLaValeurDeLaPossession.HorizonDeLaConduite : CompteursDeLaValeurDeLaPossession.HorizonDeLAttente), type,
            presseurPrevu, contactPrevu, taclePrevu));
    }

    /// <summary>Le rang de l'option choisie dans la liste : la plus haute note de ce nom (R49 : à égalité, la première).</summary>
    private static int RangDuChoix(List<NoteDOption> options, string choix)
    {
        int rang = -1;
        for (int i = 0; i < options.Count; i++)
            if (options[i].Option == choix && (rang < 0 || options[i].Note > options[rang].Note)) rang = i;
        return rang;
    }

    /// <summary>Compteur (c) : une conduite ou une attente choisie à la photo « Pas », suivie jusqu'à la photo « Limite ».</summary>
    private readonly record struct GardeSuivie(string Equipe, int Numero, long Pas, long Limite, int Type, int? PresseurPrevu, bool ContactPrevu, bool TaclePrevu);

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

        // (c) Les gardes suivies : un duel au sol du porteur dans l'horizon, et il ne tient plus le ballon (une faute subie, ballon mort, n'est pas une perte).
        for (int i = _gardesSuivies.Count - 1; i >= 0; i--)
        {
            GardeSuivie g = _gardesSuivies[i];
            JoueurVu? j = Chercher(photo, g.Equipe, g.Numero);
            bool duel = j?.PasDuDernierDuelAuSol is long q && q > g.Pas && q <= g.Limite;
            if (duel)
            {
                bool tientEncore = photo.Ballon.Etat == BallonSurLeTerrain.Tenu && photo.Ballon.EquipeDuPorteur == g.Equipe && photo.Ballon.NumeroDuPorteur == g.Numero;
                if (!tientEncore && photo.Ballon.Etat != BallonSurLeTerrain.Mort)
                {
                    c.PertesConstatees[g.Type]++;
                    if (g.ContactPrevu) c.PertesAvecContactPrevu[g.Type]++;
                    if (g.TaclePrevu) c.PertesAvecTaclePrevu[g.Type]++;
                    // Le défenseur du duel joué : l'adversaire dont le dernier duel au sol est au même pas que celui du porteur.
                    if (g.PresseurPrevu is int prevu && j!.PasDuDernierDuelAuSol is long pasDuDuel)
                        foreach (JoueurVu d in photo.Joueurs)
                            if (d.Equipe != g.Equipe && d.Numero == prevu && d.PasDuDernierDuelAuSol == pasDuDuel) { c.PertesParLePresseurPrevu[g.Type]++; break; }
                }
                _gardesSuivies.RemoveAt(i);
            }
            else if (j == null || photo.Pas >= g.Limite) _gardesSuivies.RemoveAt(i);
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
