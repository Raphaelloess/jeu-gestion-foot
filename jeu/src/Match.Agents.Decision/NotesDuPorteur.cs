using Jeu.Match.Agents.Etat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// Une option telle que le porteur l'a jugée à une décision (notes du porteur, outil de mesure du 2026-12-15).
/// « Cible » : le partenaire visé d'une passe, ou l'adversaire X d'un dribble ; rien sinon. (X ; Y) : le point D de
/// l'option, dans le repère du terrain. « Reussite » : p de l'option. « NoteSansBruit » : la note de R36 à R47, avant le
/// bruit de R48 ; « Note » : celle que le porteur compare (R49), bruit compris.
/// « Fermeture » : ce que le porteur lit sur le chemin : f de R37 pour une passe au sol (la ligne, lue au temps jusqu'à la
/// rencontre), fd de R44 pour une conduite, fc de R40 pour un tir (part du cône occupée) ; rien sinon.
/// « Reception » : pr_X de R37 pour une passe au sol (la pression lue au receveur), fr de R38 pour une passe lobée ; rien sinon.
/// « Longueur » : la distance du porteur au point D (pour un dribble : jusqu'à D, au-delà de X).
/// « AdversaireDuReceveur » : pour une passe, la distance du partenaire visé (sa position du pas, pas D) à l'adversaire le
/// plus proche, gardien compris ; rien sinon, ou si aucun adversaire n'est sur le terrain.
/// </summary>
public sealed record OptionNotee(string Option, int? Cible, double X, double Y, double Reussite, double NoteSansBruit, double Note,
    double? Fermeture, double? Reception, double Longueur, double? AdversaireDuReceveur)
{
    /// <summary>
    /// Chantier 3 (R140 allumée) : ce que l'option vaut en probabilité de but : Q, le moment t_D, la composante retenue, la
    /// course libre, le presseur imaginé, la valeur de la perte ; pour la temporisation, N* et le partenaire qui le donne.
    /// Rien quand R140 est éteinte, ni pour le tir (sa réussite est sa chance brute) ni pour le dégagement.
    /// </summary>
    public ValeurNotee? Valeur { get; init; }
}

/// <summary>
/// Une décision du porteur et toutes les options qu'il a notées (notes du porteur). « Pas » : le pas où le geste choisi est
/// joué, celui de ses événements dans le journal (la photo lue est celle du pas d'avant). (X ; Y) : le porteur, repère du
/// terrain. « Pression » : R35. « AdversaireLePlusProche » : la distance du porteur à l'adversaire le plus proche, gardien
/// compris (rien si aucun). « Possession » : les pas écoulés depuis l'obtention (R31, usure de R45). « Cas » : « jeu »,
/// « remise » (R50, R67), « gardien » (R71) ou « geste_impose » (situation de test). « Choix » : l'option à la plus haute
/// note (R49), ou « tir » quand R113 l'a retenu faute de mieux ; s'il n'y en a aucune, le repli de la règle : « passe_au_plus_proche » (R50) ou « degagement » (R71), ou
/// rien si même le repli n'a rien donné. « CibleDuChoix » : le partenaire ou l'adversaire de ce choix.
/// </summary>
public sealed record DecisionNotee(long Pas, string Equipe, int Numero, double X, double Y, string Phase, double Pression,
    double? AdversaireLePlusProche, long Possession, string Cas, string? Choix, int? CibleDuChoix, IReadOnlyList<OptionNotee> Options)
{
    /// <summary>
    /// Lot 40 (R251 allumée seulement : éteinte, rien, et la ligne du fichier est celle d'avant) : « tente » quand l'option que le porteur allait jouer était une passe
    /// risquée et qu'il la tente (confiant et assez précis), « refuse » quand il joue la meilleure autre option.
    /// </summary>
    public string? PariRisque { get; init; }

    /// <summary>
    /// Lot 59 (R288 ou R289 allumée seulement : éteinte, rien, et la ligne du fichier est celle d'avant) : « r288 » ou « r289 » quand la règle a remplacé l'option que R49 ou une règle précédente retenait ;
    /// « r288+r289 » quand les deux l'ont fait, l'une après l'autre.
    /// </summary>
    public string? RegleDuLot59 { get; init; }

    /// <summary>
    /// Lot 61 (R292 allumée seulement : éteinte, rien, et la ligne du fichier est celle d'avant) : « r292 » quand la règle a remplacé la temporisation que R49 ou une règle précédente retenait par une conduite.
    /// (R293 change une note, pas le choix : rien à écrire ici, la note de la temporisation est dans les options.)
    /// </summary>
    public string? RegleDuLot61 { get; init; }
}

/// <summary>Au même rang qu'une option de R32 : sa note avant le bruit, et la gêne lue (voir OptionNotee).</summary>
internal readonly record struct DetailDOption(double NoteSansBruit, double? Fermeture, double? Reception, ValeurNotee? Valeur = null);

/// <summary>
/// LES NOTES DU PORTEUR (outil de mesure demandé le 2026-12-15, mesure de l'évitement du duel) : à chaque décision du
/// porteur, ce qu'il a donné à chaque option et ce qu'il a choisi, remis à un observateur. Ce n'est pas une règle du jeu :
/// rien du match n'en dépend. Le calcul des options, les tirages du flux « decision » et le choix sont exactement ceux de
/// R31 à R50 ; les grandeurs de plus (distances, notes sans bruit) se lisent sur la même scène, sans aucun tirage. Sans
/// observateur, rien de tout cela n'est calculé. Les notes ne vont jamais dans le journal du match : son empreinte ne
/// change pas, que l'observateur soit là ou non (un test le vérifie sur les graines 42 et 18).
/// </summary>
public sealed partial class DecisionDesJoueurs
{
    /// <summary>Les cas d'une décision du porteur, tels qu'écrits dans les notes.</summary>
    public const string CasJeu = "jeu", CasRemise = "remise", CasGardien = "gardien", CasGesteImpose = "geste_impose";

    /// <summary>Le nom du repli de R50 dans les notes : aucune passe notée, le tireur passe au partenaire le plus proche.</summary>
    public const string RepliPasseAuPlusProche = "passe_au_plus_proche";

    /// <summary>
    /// L'observateur des notes du porteur ; rien dans le jeu ordinaire. Le moteur le pose quand la commande demande les
    /// notes (« ./simu match --graine N --notes-du-porteur »). Il est appelé une fois par décision évaluée, dans l'ordre du match.
    /// </summary>
    public Action<DecisionNotee>? ObservateurDesNotes { get; init; }

    /// <summary>
    /// Une décision du porteur : les notes de R32 (Evaluer), puis le choix de R49 (Choisir), puis, si rien n'a été noté,
    /// le repli de la règle. Le hasard est tiré dans Evaluer seul, comme avant l'outil de mesure. Avec un observateur, la
    /// même évaluation garde en plus le détail de chaque option, et la décision est remise à l'observateur.
    /// </summary>
    /// <summary>Lot 59 : la règle qui a remplacé le choix à cette décision (pour les notes du porteur) ; rien sinon.</summary>
    private string? _regleDuLot59;

    /// <summary>Lot 59 : garde le nom de la règle quand elle rend une option, pour les notes du porteur.</summary>
    private NoteDOption? EnRegle59(string regle, NoteDOption? option)
    {
        if (option != null) _regleDuLot59 = _regleDuLot59 == null ? regle : _regleDuLot59 + "+" + regle;
        return option;
    }

    private Geste? Decider(Scene s, bool seulementLesPasses, Hasard flux, long attente, string cas,
        Func<Geste?>? repli = null, string? nomDuRepli = null)
    {
        // R113 lit la gêne de chaque option (fD, f) : le détail est gardé dès que la règle est allumée.
        // Chantier 3 : avec R140, le détail porte la composante de Q, que les compteurs hors journal lisent.
        List<DetailDOption>? details = ObservateurDesNotes == null && SansTirDeRepli && !ValeurDuJeu.UniteDeBut && !Lot40.PasseRisqueeRare && !Lot52.LaPasseQuiNeRapporteRienResteDansLePied && !Lot59.LeBonusNeFaitPasGagnerLePari && !Lot59.LaContreAttaqueSeConduit ? null : new List<DetailDOption>();
        _pariRisque = null;
        _regleDuLot59 = null;
        _regleDuLot61 = null;
        List<NoteDOption> options = Evaluer(s, seulementLesPasses, flux, attente, details: details);
        // R113 passe devant R49 quand ses quatre conditions sont vraies ; les tirages de R48 sont déjà faits.
        // R148 (chantier 3) : allumée, R113 n'est jamais appliquée ; le tir de loin naît de la comparaison des valeurs.
        bool tirDeRepli = !ValeurDuJeu.PlusDeTirDeRepli && TirDeRepli(s, options, details!);
        // R230 (lot 26, éteinte dans le jeu) : le porteur libre, loin du but, tente sa chance ; le tirage n'est fait que si R113 ne tire pas déjà.
        bool tirDeLoin = !tirDeRepli && TirDeLoinDuPorteurLibre(s, options, flux);
        // R234 (lot 28, éteinte dans le jeu) : le joueur large libre file le long de la touche au lieu d'attendre ; aucun tirage.
        NoteDOption? deborde = tirDeRepli || tirDeLoin ? null : LAilierDeborde(s, options, Meilleure(options));
        // R235 (lot 29, éteinte dans le jeu) : le pari écarté au profit d'une passe sûre ; aucun tirage. R234 passe devant.
        deborde ??= tirDeRepli || tirDeLoin ? null : LaPasseSure(s, options, Meilleure(options));
        // R237 (lot 30, éteinte dans le jeu) : sans passe sûre, le porteur qui n'a qu'un pari rend le ballon à un partenaire derrière lui ; aucun tirage.
        deborde ??= tirDeRepli || tirDeLoin ? null : LePasseDeRetrait(s, options, Meilleure(options));
        // R254 (lot 41, éteinte dans le jeu) : le défenseur pressé qui allait conduire ou attendre joue la passe courte sûre ; aucun tirage.
        deborde ??= tirDeRepli || tirDeLoin ? null : LaRelanceDuDefenseur(s, options, Meilleure(options));
        // R270 (lot 49, éteinte dans le jeu) : le porteur qui garde le ballon dans son tiers défensif plus longtemps que presque tous les joueurs réels joue la passe sûre et franche qu'il a ; aucun tirage.
        deborde ??= tirDeRepli || tirDeLoin ? null : LaRelanceNeSEternisePas(s, options, Meilleure(options), attente);
        // R261 (lot 45, éteinte dans le jeu) : le porteur qui allait dégager joue la passe à un coéquipier libre et sûr quand il y en a un ; aucun tirage.
        deborde ??= tirDeRepli || tirDeLoin ? null : LeDegagementEnDernierRecours(s, options, Meilleure(options));
        // R244 et R245 (lot 35, éteintes dans le jeu) : devant le but, le porteur qui allait attendre joue la passe sûre devant ou le tir qu'il a sous les yeux ; aucun tirage.
        deborde ??= tirDeRepli || tirDeLoin ? null : LOccasionSeJoue(s, options, Meilleure(options));
        // R260 (lot 44, éteinte dans le jeu) : sans adversaire près de lui, le porteur qui allait attendre conduit ; aucun tirage.
        deborde ??= tirDeRepli || tirDeLoin ? null : LePorteurLibreAvance(s, options, Meilleure(options));
        // R274 (lot 52, éteinte dans le jeu) : le porteur sans adversaire près de lui ne lâche pas le ballon à la première décision, il avance ; aucun tirage.
        deborde = tirDeRepli || tirDeLoin ? deborde : LePorteurLibreRegarde(s, options, deborde ?? Meilleure(options), attente) ?? deborde;
        // R275 (lot 52, éteinte dans le jeu) : le porteur sans adversaire près de lui ne joue pas une passe dont le lieu d'arrivée ne vaut pas plus que celui de sa conduite sûre ; aucun tirage.
        deborde = tirDeRepli || tirDeLoin ? deborde : LaPasseQuiNeRapporteRienResteDansLePied(s, options, details, deborde ?? Meilleure(options)) ?? deborde;
        // R276 (lot 53, éteinte dans le jeu) : le porteur qui vient d'attendre une seconde de suite joue la mieux notée des autres options ; aucun tirage.
        deborde = tirDeRepli || tirDeLoin ? deborde : LAttenteNeDureQuUnTempsRefuse(s, options, deborde ?? Meilleure(options), attente) ?? deborde;
        // R292 (lot 61, éteinte dans le jeu) : le porteur que rien ne presse et que personne n'attend n'attend pas, il conduit ; aucun tirage.
        deborde = tirDeRepli || tirDeLoin ? deborde : EnRegle61("r292", LePorteurQueRienNePresseAvanceChoisit(s, options, deborde ?? Meilleure(options))) ?? deborde;
        // R280 (lot 55, éteinte dans le jeu) : le porteur qui court et vient de conduire garde l'option de sa conduite tant que la nouvelle ne la dépasse pas nettement ; aucun tirage. Jamais par-dessus le choix d'une règle précédente.
        deborde = tirDeRepli || tirDeLoin || deborde != null ? deborde : LePorteurGardeSonAxeChoisit(s, options, Meilleure(options), attente) ?? deborde;
        // R277 (lot 53, éteinte dans le jeu) : le porteur lancé ne choisit pas une conduite qui lui demande un demi-tour quand une conduite sûre lui en demande moins ; aucun tirage.
        deborde = tirDeRepli || tirDeLoin ? deborde : LePorteurLanceGardeSonCapChoisit(s, options, deborde ?? Meilleure(options)) ?? deborde;
        // R266 et R267 (lot 47, éteintes dans le jeu) : devant le but, la passe qui ne change rien (retour au passeur resté sur place, passe de contact) est refusée, la mieux notée des autres options est jouée ; aucun tirage.
        deborde = tirDeRepli || tirDeLoin ? deborde : LaPasseQuiNeChangeRienEstRefusee(s, options, deborde ?? Meilleure(options)) ?? deborde;
        // R268 et R269 (lot 48, éteintes dans le jeu) : le centre de loin et la passe qui entre dans la zone vers un receveur marqué sont refusés, la mieux notée des autres options est jouée ; aucun tirage.
        deborde = tirDeRepli || tirDeLoin ? deborde : LEntreeQuiNeSeJoueQuePourLeBruitEstRefusee(s, options, deborde ?? Meilleure(options)) ?? deborde;
        // R288 (lot 59, éteinte dans le jeu) : la passe que seul son bonus d'aile fait gagner, alors qu'elle est plus risquée que de garder le ballon, n'est pas jouée ; aucun tirage.
        deborde = tirDeRepli || tirDeLoin ? deborde : EnRegle59("r288", LeBonusNeFaitPasGagnerLePariChoisit(s, options, details, deborde ?? Meilleure(options))) ?? deborde;
        // R289 (lot 59, éteinte dans le jeu) : en contre-attaque, le porteur qui allait passer ou attendre pour un avantage que son bruit renverse déjà conduit, s'il a de la place ; aucun tirage.
        deborde = tirDeRepli || tirDeLoin ? deborde : EnRegle59("r289", LaContreAttaqueSeConduitChoisit(s, options, details, deborde ?? Meilleure(options))) ?? deborde;
        // R271 (lot 50, éteinte dans le jeu) : le porteur qui avance avec un adversaire devant lui à portée dribble, avec une part par tiers du terrain ; un tirage, seulement quand la décision est éligible.
        if (!tirDeRepli && !tirDeLoin) deborde = LeDribbleSEngage(s, options, deborde ?? Meilleure(options), flux) ?? deborde;
        // R251 (lot 40, éteinte dans le jeu) : la passe risquée que le porteur allait jouer ne se tente que s'il est confiant et assez précis ; le tirage est fait, puis le refus.
        if (!tirDeRepli && !tirDeLoin) deborde = LaPasseRisqueeEstRare(s, options, details!, deborde ?? Meilleure(options), flux) ?? deborde;
        Geste? geste = tirDeRepli || tirDeLoin ? GesteTirer(s, repli: true, flux) : Choisir(options, s, flux, deborde);
        bool replie = geste == null && repli != null;
        if (replie) geste = repli!();
        // R276 : ce que le porteur a choisi à cette décision de jeu, pour compter les attentes de suite à la suivante.
        if (cas == CasJeu) NoterLAttente(s, attente, tirDeRepli || tirDeLoin ? null : deborde ?? Meilleure(options));
        // R280 : la conduite choisie à cette décision de jeu, pour la décision suivante.
        if (cas == CasJeu) NoterLAxe(s, attente, tirDeRepli || tirDeLoin ? null : deborde ?? Meilleure(options));
        // Chantier 3, compteurs hors journal (a) et (c) : rien du match n'en dépend.
        CompterLesDecisions(s, attente, cas, options, details, tirDeRepli || tirDeLoin ? OptionTir : (deborde ?? Meilleure(options))?.Option, tirDeRepli);
        if (ObservateurDesNotes is { } observateur)
        {
            NoteDOption? meilleure = tirDeRepli || tirDeLoin ? options.Find(o => o.Option == OptionTir) : deborde ?? Meilleure(options);
            string? choix = meilleure?.Option ?? (replie && geste != null ? nomDuRepli : null);
            int? cible = meilleure?.Partenaire ?? (replie && geste != null ? PartenaireDuGeste(geste) : null);
            observateur(Noter(s, attente, cas, options, details!, choix, cible) with { PariRisque = _pariRisque, RegleDuLot59 = _regleDuLot59, RegleDuLot61 = _regleDuLot61 });
        }
        return geste;
    }

    /// <summary>Le partenaire d'un geste PASSER (repli de R50), lu dans ses paramètres ; rien pour un autre geste.</summary>
    private static int? PartenaireDuGeste(Geste geste)
    {
        if (geste.Nom != "PASSER") return null;
        foreach (Champ c in geste.Parametres.Champs)
            if (c.Nom == "partenaire") return (int)c.Valeur.EnEntier();
        return null;
    }

    private DecisionNotee Noter(Scene s, long attente, string cas, List<NoteDOption> options, List<DetailDOption> details, string? choix, int? cible)
    {
        var notees = new List<OptionNotee>(options.Count);
        for (int i = 0; i < options.Count; i++)
        {
            NoteDOption o = options[i];
            DetailDOption d = details[i];
            double? adversaireDuReceveur = null;
            if (o.Option is OptionPasseAuSol or OptionPasseLobee)
                foreach ((JoueurVu j, double ju, double jv) in s.Partenaires)
                    if (j.Numero == o.Partenaire) adversaireDuReceveur = PlusProcheAdversaire(s, ju, jv);
            notees.Add(new OptionNotee(o.Option, o.Partenaire, X(s.Sens, o.U), Y(s.Sens, o.V), o.Reussite, d.NoteSansBruit, o.Note,
                d.Fermeture, d.Reception, Distance(s.U, s.V, o.U, o.V), adversaireDuReceveur) { Valeur = d.Valeur });
        }
        return new DecisionNotee(s.Photo.Pas + 1, s.Equipe.Nom, s.Porteur.Numero, s.Porteur.X, s.Porteur.Y, s.Phase, s.Pression,
            PlusProcheAdversaire(s, s.U, s.V), attente, cas, choix, cible, notees);
    }

    /// <summary>La distance du point (u ; v) à l'adversaire le plus proche, gardien compris ; rien sans adversaire.</summary>
    private static double? PlusProcheAdversaire(Scene s, double u, double v)
    {
        double plusProche = double.PositiveInfinity;
        foreach ((double au, double av, _) in s.Adversaires)
        {
            double d = Distance(au, av, u, v);
            if (d < plusProche) plusProche = d;
        }
        return double.IsInfinity(plusProche) ? null : plusProche;
    }
}
