using Jeu.Match.Agents.Etat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Physique;

/// <summary>
/// Lot 58, R286 « le ballon vite et haut ne se contrôle pas » et R287 « le geste qui suit un contrôle difficile n'est pas parfait » (2026-12-31), ÉTEINTES PAR DÉFAUT (<see cref="InterrupteursDuLot58"/>) :
/// éteintes, le moteur redonne ses empreintes d'avant, au bit près.
///
/// LE CONSTAT (jeu/LISEZMOI.md, « Le lot 58 » ; programme specs/moteur-de-match/calculs/corners_et_controles_lot_58.py ; sorties qualite/balayage/2026-12-23/lot-58-*). Raphaël (31/12) sur trois buts de G :
/// au corner, « ni l'espace ni le temps de contrôler un ballon frappé très fort » ; sur un but, « tous les gestes étaient parfaits, du contrôle au tir ». Le moteur n'a ni volée ni tir de première du pied : un
/// ballon qui arrive au pied se contrôle ou se rate (R59), et la chance de rater d'un ballon en l'air à 15 m/s sous pression maximale est de 9 % (0,005 × 5 × 1,25 × 3). Mesuré sur G, graines 1 à 4 : sur
/// 27 corners centrés touchés par un joueur de champ, le premier attaquant (7 cas) contrôle du pied dans 4 cas, le ballon arrive à 15 m/s (plafond de « passe.lobee_vitesse »), à 0,6 m du sol, avec un adversaire à moins de
/// 2 m dans 6 cas ; le défenseur contrôle dans 9 cas sur 20 et ne rate jamais.
///
/// LE RÉEL. Wyscout ouvert 2017-18 (qualite/balayage/2026-12-23/lot-58-corners-wyscout.txt, 13 058 corners centrés) : le premier geste est un dégagement de la défense (31,0 %), un duel aérien (38,5 % des corners, les deux
/// camps), un tir de la tête (4,0 %), un tir du pied (2,2 %), une passe de la tête (2,8 %), une passe (2,5 %), une touche (2,0 %) : la tête fait environ quatre contacts sur cinq, et le pied joue un ballon rapide
/// surtout d'une frappe ou d'une passe d'un seul contact, pas d'un contrôle. Aucune source ne chiffre la chance de rater un contrôle d'un ballon frappé fort sous pression : TOUT CE QUI SUIT EST UNE HYPOTHÈSE de
/// modèle (points L58-1 à L58-4).
///
/// R286. COMPORTEMENT. Un ballon qui arrive vite, en l'air, sur un joueur pressé ne se contrôle pas : le pied le dévie ou le manque, le ballon repart libre (le raté de R59 : au sol, au tiers de sa vitesse), et c'est
/// le suivant qui le reprend ; au corner centré, aucun joueur n'a ni l'espace ni le temps : la difficulté est entière. LOI : D = 1 pour le premier contact d'un corner centré ; sinon D = 0 si le ballon est à « controle.hauteur_rebond » ou
/// moins du sol, et D = v × p sinon, p étant la pression R35 du receveur (0 à 1) et v la vitesse du ballon ramenée de « controle_dur.vitesse_min » (0) à « controle_dur.vitesse_pleine » (1). La chance de rater devient
/// q' = q + (1 − q) × « controle_dur.part_max » × D (q : la chance de R59). AUCUN TIRAGE DE PLUS : c'est le tirage du contrôle qui est comparé à q'.
///
/// R287. COMPORTEMENT. Un joueur qui vient de contrôler un ballon difficile n'est pas en équilibre : son premier dribble est moins sûr et son premier tir moins juste, de moins en moins à mesure que le temps passe.
/// LOI : au contrôle réussi d'un ballon en mouvement, D' = le plus grand de D (ci-dessus, calculé même si R286 est éteinte) et « controle_suite.part_lobee » × p pour un ballon venu d'une passe lobée ou d'un centre ; le
/// joueur le garde pendant « controle_suite.duree » pas, pondéré par (1 − pas écoulés / durée). Pendant ce temps : la chance du défenseur dans un duel contre lui devient c + (1 − c) × « controle_suite.part_dribble » × D'
/// (c : la chance de R83) ; l'erreur d'un tir de ce joueur (le facteur E de R54) est multipliée par 1 + « controle_suite.part_tir » × D'. La Décision n'est pas touchée : elle estime ses gestes comme avant. Aucun tirage de plus.
///
/// VALEURS (agents.json, toutes SANS SOURCE) : « controle_dur.vitesse_min » 10 m/s, « controle_dur.vitesse_pleine » 15 m/s (la vitesse horizontale d'un ballon lobé), « controle_dur.part_max » 0,9,
/// « controle_suite.duree » 20 pas (2 s), « controle_suite.part_dribble » 0,5, « controle_suite.part_tir » 1,0, « controle_suite.part_lobee » 0,5.
/// </summary>
public sealed partial class PhysiqueDuPas
{
    /// <summary>La cause écrite au journal quand le ballon dur fait l'essentiel de la chance de rater (R286).</summary>
    public const string CauseBallonDur = "ballon_dur";

    /// <summary>Les interrupteurs du lot 58, tels que le moteur les règle. Éteints dans le jeu.</summary>
    public InterrupteursDuLot58 Lot58 { get; init; } = InterrupteursDuLot58.Eteints;

    private double _controleDurVitesseMin, _controleDurVitessePleine, _controleDurPartMax;
    private double _controleSuitePartDribble, _controleSuitePartTir, _controleSuitePartLobee;
    private long _controleSuiteDuree;

    // Par joueur (rang de l'état) : la difficulté du dernier contrôle réussi et le pas où il a eu lieu.
    private double[] _difficulteDuControle = Array.Empty<double>();
    private long[] _pasDuControleDifficile = Array.Empty<long>();

    private void DemanderLesReglagesDuLot58(LecteurDeReglages r)
    {
        _controleDurVitesseMin = PositifOuNul(r, "controle_dur.vitesse_min");
        _controleDurVitessePleine = r.Demander("controle_dur.vitesse_pleine");
        if (!(_controleDurVitessePleine > _controleDurVitesseMin))
            throw MauvaisReglage("controle_dur.vitesse_pleine", _controleDurVitessePleine, "une vitesse en m/s plus grande que controle_dur.vitesse_min : R286, la vitesse du ballon à laquelle un contrôle est impossible (difficulté entière)");
        _controleDurPartMax = r.Demander("controle_dur.part_max");
        if (!(_controleDurPartMax >= 0.0 && _controleDurPartMax <= 1.0))
            throw MauvaisReglage("controle_dur.part_max", _controleDurPartMax, "une part de 0 à 1 : R286, la chance de rater qu'ajoute un ballon de difficulté entière (0 : rien ne change ; 1 : le contrôle est toujours raté)");
        _controleSuiteDuree = EnPas(r, "controle_suite.duree", 1);
        _controleSuitePartDribble = r.Demander("controle_suite.part_dribble");
        if (!(_controleSuitePartDribble >= 0.0 && _controleSuitePartDribble <= 1.0))
            throw MauvaisReglage("controle_suite.part_dribble", _controleSuitePartDribble, "une part de 0 à 1 : R287, la part de ce qui manque au défenseur pour gagner son duel qu'ajoute un contrôle de difficulté entière");
        _controleSuitePartTir = PositifOuNul(r, "controle_suite.part_tir");
        _controleSuitePartLobee = r.Demander("controle_suite.part_lobee");
        if (!(_controleSuitePartLobee >= 0.0 && _controleSuitePartLobee <= 1.0))
            throw MauvaisReglage("controle_suite.part_lobee", _controleSuitePartLobee, "une part de 0 à 1 : R287, la difficulté qu'un ballon venu d'une passe lobée ou d'un centre ajoute à la pression du receveur");
    }

    /// <summary>Les tableaux par joueur, au premier pas (même taille que « _controlesRates »).</summary>
    private void PreparerLesControlesDifficiles(int joueurs)
    {
        _difficulteDuControle = new double[joueurs];
        _pasDuControleDifficile = new long[joueurs];
        for (int i = 0; i < joueurs; i++) _pasDuControleDifficile[i] = long.MinValue / 2;
    }

    /// <summary>
    /// R286, la difficulté D d'un ballon (0 à 1), sans tirage : 1 pour le premier contact d'un corner centré ; sinon 0 pour un ballon à « hauteurRebond » ou moins du sol, et v × p pour un ballon en l'air,
    /// v étant la vitesse ramenée de « vitesseMin » (0) à « vitessePleine » (1) et p la pression du receveur, bornée de 0 à 1.
    /// </summary>
    public static double DifficulteDuBallon(double vitesse, double hauteur, double hauteurRebond, double pression, bool corner, double vitesseMin, double vitessePleine)
    {
        if (corner) return 1.0;
        if (!(hauteur > hauteurRebond)) return 0.0;
        double v = vitessePleine > vitesseMin ? Maths.Borner((vitesse - vitesseMin) / (vitessePleine - vitesseMin), 0.0, 1.0) : (vitesse >= vitesseMin ? 1.0 : 0.0);
        return v * Maths.Borner(pression, 0.0, 1.0);
    }

    /// <summary>
    /// R286, la loi seule : la chance de rater q' = q + (1 − q) × partMax × D, plafonnée comme R59 (1 − « bornes.probabilite_min »). La cause devient « ballon_dur » quand ce que D ajoute dépasse la chance q de R59.
    /// D nul : la chance de R59, telle quelle.
    /// </summary>
    public ChanceDeRater AvecLeBallonDur(ChanceDeRater chance, double difficulte, double partMax)
    {
        if (!(difficulte > 0.0) || !(partMax > 0.0)) return chance;
        double ajout = (1.0 - chance.Q) * partMax * difficulte;
        double plafond = 1.0 - _probabiliteMin;
        return chance with { Q = PlusPetit(plafond, chance.Q + ajout), Cause = ajout > chance.Q ? CauseBallonDur : chance.Cause };
    }

    /// <summary>R286 dans le jeu : la chance de R59 relevée par la difficulté du ballon (règle éteinte : rien).</summary>
    private ChanceDeRater AvecLeBallonDurSiLaRegleJoue(ChanceDeRater chance, double difficulte) =>
        Lot58.LeBallonViteEtHautNeSeControlePas ? AvecLeBallonDur(chance, difficulte, _controleDurPartMax) : chance;

    /// <summary>
    /// R287, ce que le receveur garde du contrôle : D' = le plus grand de D (calculé même si R286 est éteinte) et « controle_suite.part_lobee » × p pour un ballon venu d'une passe lobée ou d'un centre.
    /// À la réussite d'un contrôle d'un ballon en mouvement seulement.
    /// </summary>
    private void NoterLeControleDifficile(EtatDuMatch etat, int rang, double difficulte, bool lobee, double pression)
    {
        if (!Lot58.LeGesteSuivantNEstPasParfait) return;
        double d = difficulte;
        double lob = lobee ? _controleSuitePartLobee * Maths.Borner(pression, 0.0, 1.0) : 0.0;
        if (lob > d) d = lob;
        _difficulteDuControle[rang] = d;
        _pasDuControleDifficile[rang] = etat.Pas;
    }

    /// <summary>R287, la loi seule : D' × (1 − pas écoulés / durée), 0 hors de la fenêtre (de 0 à « durée » − 1 pas écoulés).</summary>
    public static double PartDeLaDifficulteGardee(double difficulte, long pasEcoules, long duree)
    {
        if (pasEcoules < 0 || pasEcoules >= duree || !(difficulte > 0.0)) return 0.0;
        return difficulte * (1.0 - (double)pasEcoules / duree);
    }

    private double DifficulteGardee(EtatDuMatch etat, int rang) =>
        !Lot58.LeGesteSuivantNEstPasParfait || rang >= _difficulteDuControle.Length ? 0.0
            : PartDeLaDifficulteGardee(_difficulteDuControle[rang], etat.Pas - _pasDuControleDifficile[rang], _controleSuiteDuree);

    /// <summary>R287, la loi seule : la chance du défenseur c + (1 − c) × part × D' (D' nul ou négatif : c, telle quelle).</summary>
    public static double ChanceDuDefenseurAvecLaDifficulte(double chance, double difficulte, double partDribble) =>
        difficulte > 0.0 ? chance + (1.0 - chance) * partDribble * difficulte : chance;

    /// <summary>R287, la loi seule : le facteur de l'erreur d'un tir 1 + part × D' (D' nul ou négatif : 1).</summary>
    public static double FacteurDErreurAvecLaDifficulte(double difficulte, double partTir) =>
        difficulte > 0.0 ? 1.0 + partTir * difficulte : 1.0;

    /// <summary>R287, la chance du défenseur dans un duel contre le porteur « rang » : c + (1 − c) × « controle_suite.part_dribble » × D'. Règle éteinte, ou rien de gardé : c, telle quelle.</summary>
    private double ChanceDuDefenseurApresUnControleDifficile(EtatDuMatch etat, int rangDuPorteur, double chance) =>
        ChanceDuDefenseurAvecLaDifficulte(chance, DifficulteGardee(etat, rangDuPorteur), _controleSuitePartDribble);

    /// <summary>R287, le facteur de l'erreur d'un tir du joueur « rang » : 1 + « controle_suite.part_tir » × D'. Règle éteinte, ou rien de gardé : 1.</summary>
    private double FacteurDErreurApresUnControleDifficile(EtatDuMatch etat, int rang) =>
        FacteurDErreurAvecLaDifficulte(DifficulteGardee(etat, rang), _controleSuitePartTir);
}
