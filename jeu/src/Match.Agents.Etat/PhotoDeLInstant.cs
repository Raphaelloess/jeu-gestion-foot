using Jeu.Noyau;

namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Un joueur tel que la Décision le voit : une copie, en lecture seule. Ce que le joueur PERÇOIT de
/// cette photo (portée de vue, partenaires vus) est l'affaire de la Décision.
/// </summary>
public sealed record JoueurVu(
    string Equipe, int Numero, int? Emplacement, bool EstGardien, Valeur Qualites, Valeur Ecarts,
    double X, double Y, double Vx, double Vy)
{
    // Étape 2 (tâche 2.1) : lus dans la photo par la Décision à partir de la tâche 2.2a.

    /// <summary>
    /// Son motif à la fin du pas précédent (celui de la trame), ou rien. Tâche 2.2a, précision de R75 (T1) :
    /// la Décision écarte de la désignation un joueur que R57 envoie vers le ballon (« interception »,
    /// « ballon_libre »), lu ici, un pas après, sans refaire le calcul de R57.
    /// </summary>
    public string? Motif { get; init; }

    /// <summary>« Éliminé jusqu'au pas » (R84) : le dernier pas de son élimination, compris ; rien s'il ne l'a jamais été.</summary>
    public long? ElimineJusquAuPas { get; init; }

    /// <summary>Le pas de son dernier duel au sol, comme porteur ou comme défenseur (R84) ; rien s'il n'en a disputé aucun.</summary>
    public long? PasDuDernierDuelAuSol { get; init; }

    /// <summary>
    /// La marque « en retour » (R103, tâche 2.3c) : le numéro du porteur adverse qui l'a battu dans un duel au sol, tant que
    /// la marque tient ; rien sinon. Posée par la Physique, lue et levée par la Décision.
    /// </summary>
    public int? EnRetourContre { get; init; }

    /// <summary>Un attribut (0 à 100, ou la taille en centimètres) : l'écart de la situation s'il y en a un, sinon le fichier d'équipe.</summary>
    public long Attribut(string nom)
    {
        Valeur? v = Ecarts.Chercher(nom) ?? Qualites.Chercher(nom);
        return v?.EnEntier() ?? throw new InvalidOperationException($"Le joueur {Numero} de l'équipe {Equipe} n'a pas d'attribut « {nom} ».");
    }
}

/// <summary>Le ballon tel que la Décision le voit. Le porteur est désigné par son équipe et son numéro.</summary>
public sealed record BallonVu(
    string Etat, string? EquipeDuPorteur, int? NumeroDuPorteur,
    double X, double Y, double Hauteur, double Vx, double Vy, double Vz);

/// <summary>La frappe en cours telle que la Décision la voit : genre (« passe », « centre », « degagement », « tir »), frappeur, pas de la frappe, partenaire visé, point visé, trajectoire.</summary>
public sealed record FrappeVue(string Genre, string Equipe, int Numero, long Pas, int? NumeroVise, double PointX, double PointY, string Trajectoire);

/// <summary>La remise attendue pendant un ballon mort : sorte, équipe qui remet, lieu, pas du ballon mort, tireur désigné (ou rien).</summary>
public sealed record RemiseVue(string Sorte, string? Equipe, double X, double Y, long Pas, int? NumeroDuTireur)
{
    /// <summary>Lot 15 (R207, R208) : vrai pour le coup franc né d'une faute (direct) ; faux pour celui d'un hors-jeu et pour toute autre remise.</summary>
    public bool DeFaute { get; init; }
}

/// <summary>La remise à jouer : le tireur tient le ballon (R50, R67, R71).</summary>
public sealed record RemiseAJouerVue(string Sorte, string Equipe, int NumeroDuTireur)
{
    /// <summary>Lot 15 (R207) : vrai pour le coup franc né d'une faute.</summary>
    public bool DeFaute { get; init; }
}

/// <summary>
/// Lot 15 : la place d'un joueur dans le plan de remise, telle que la Décision la voit (voir PlaceDeRemise). (X ; Y) et
/// l'arrivée sont dans le repère du terrain ; « NumeroMarque » : le numéro de l'adversaire suivi par un marqueur.
/// </summary>
public sealed record PlaceVue(string Equipe, int Numero, string Role, double X, double Y, double? ArriveeX, double? ArriveeY, int? NumeroMarque);

/// <summary>Lot 15 : le plan de remise tel que la Décision le voit (voir PlanDeRemise). « Equipe » : celle qui remet ; « Pas » : le pas du ballon mort.</summary>
public sealed record PlanVu(string Sorte, string Equipe, long Pas, IReadOnlyList<PlaceVue> Places)
{
    /// <summary>Le pas où la remise a été frappée, écrit par la Physique ; rien tant qu'elle ne l'est pas.</summary>
    public long? PasDeLaFrappe { get; init; }

    public PlaceVue? De(string equipe, int numero)
    {
        foreach (PlaceVue p in Places)
            if (p.Equipe == equipe && p.Numero == numero) return p;
        return null;
    }
}

/// <summary>L'obtention du ballon par le porteur actuel : à quel pas, à quel endroit (R31, R71).</summary>
public sealed record ObtentionVue(long Pas, double X, double Y);

/// <summary>Un joueur désigné par son équipe et son numéro (les deux équipes peuvent avoir les mêmes numéros).</summary>
public sealed record JoueurNomme(string Equipe, int Numero);

/// <summary>
/// La désignation du défenseur d'une équipe sans ballon, telle que la Décision la voit (R75, R76) : le
/// pas de la désignation, le porteur vu ce pas-là (numéro, de l'autre équipe), le défenseur désigné
/// (numéro, de cette équipe ; rien si la désignation n'a retenu personne), son option (« cadrage »,
/// « coupe_ligne », « pressing ») et, pour une coupe, le partenaire X du porteur (numéro, de l'autre équipe).
/// </summary>
public sealed record DesignationVue(long Pas, int NumeroDuPorteurVu, int? NumeroDuDefenseur, string? Option, int? NumeroDuPartenaireX)
{
    /// <summary>
    /// R127 (chantier 1, pressing sur la passe, 2026-12-20) : le drapeau d'une désignation faite pendant le vol d'une passe
    /// (R126) et de ses suites avec le même porteur et le même désigné : « ferme » (aucun signal : il cadre) ou « presse »
    /// (un signal : il presse, et le reste). Rien pour toute autre désignation, et toujours rien quand R127 est éteinte.
    /// Dans l'état et la photo seulement : ni dans la trame, ni dans le journal.
    /// </summary>
    public string? Declenchement { get; init; }
}

/// <summary>
/// La marque « en anticipation » d'une équipe sans ballon, telle que la Décision la voit (R104, R105, tâche 2.2i) : le
/// numéro du défenseur J (de cette équipe), celui du porteur lu P et du receveur attendu X (de l'autre équipe), le point
/// de coupe C (X ; Y) dans le repère du terrain, la cause (« evidente », « intuition »), le pas L de la lecture, le
/// dernier pas de la marque sans passe (L + N), la position de J au pas L, et le pas où P a frappé la passe attendue
/// (rien tant qu'il ne l'a pas fait ; écrit par la Physique).
/// </summary>
public sealed record AnticipationVue(
    int Numero, int NumeroDuPorteur, int NumeroDuReceveur, double X, double Y, string Cause, long Pas, long DernierPas,
    double DepartX, double DepartY, long? PasDeLaFrappe);

/// <summary>
/// R108, R112 (tâche 2.4) : le joueur d'une équipe envoyé à un ballon aérien disputé, tel que la Décision le voit : son
/// numéro (dans cette équipe), son point d'accès, s'il s'agit d'un point de tête, et le pas où le ballon y sera.
/// </summary>
public sealed record EnvoyeVu(int Numero, double X, double Y, bool PointDeTete, long? PasDuBallon);

/// <summary>
/// R108, R112 (tâche 2.4) : le ballon aérien disputé tel que la Décision le voit, écrit par la Physique au pas précédent :
/// le premier pas où ce vol a été disputé, puis l'envoyé de chaque équipe. La Décision le lit pour R112 (la couverture de
/// celui qui va au duel, DecisionDesJoueurs, CouvrirLeDuel.cs).
/// </summary>
public sealed record BallonDisputeVu(long Depuis, EnvoyeVu DeA, EnvoyeVu DeB)
{
    public EnvoyeVu De(string equipe) => equipe == "A" ? DeA : DeB;
}

/// <summary>
/// La photo de l'instant : l'état de la fin du pas précédent, figé, que tous les joueurs reçoivent au
/// même pas. Rien de ce qu'elle contient ne peut être changé par celui qui la lit (règle 2 du contrat).
/// </summary>
public sealed record PhotoDeLInstant(
    long Pas, double Longueur, double Largeur, IReadOnlyList<JoueurVu> Joueurs, BallonVu Ballon, string? Possession)
{
    // Ce que la Physique retient et que la Décision voit (plan technique, ajout du 2026-12-10) : des
    // copies en lecture seule, absentes de la trame et du journal.

    /// <summary>Le sens d'attaque de l'équipe A : +1 vers les x croissants, −1 sinon.</summary>
    public int SensDeA { get; init; } = +1;

    /// <summary>Le numéro de la période en cours.</summary>
    public int Periode { get; init; } = 1;

    /// <summary>Vrai quand la période est finie (R18 : aucune ligne « phase » alors).</summary>
    public bool PeriodeFinie { get; init; }

    public FrappeVue? Frappe { get; init; }
    public RemiseVue? RemiseAttendue { get; init; }
    public RemiseAJouerVue? RemiseAJouer { get; init; }

    /// <summary>Lot 15 (R202, R205, R208, R209) : le plan de remise en cours, ou rien (toujours rien quand ces règles sont éteintes).</summary>
    public PlanVu? PlanDeRemise { get; init; }

    /// <summary>L'obtention du ballon par son porteur ; rien si le ballon n'est pas tenu.</summary>
    public ObtentionVue? Obtention { get; init; }

    /// <summary>
    /// Situations de test seulement (retouche (d) du 2026-12-15) : le pas où la situation a imposé un geste au porteur, s'il
    /// tient le ballon depuis ; rien sinon, et toujours rien dans un match. Ce geste compte comme sa décision de ce pas :
    /// la suivante tombe « decision.periode » pas plus tard (R31 ; R84, « jusqu'à sa décision suivante »).
    /// </summary>
    public long? PasDuGesteImpose { get; init; }

    /// <summary>
    /// R155 (chantier 4, éteinte dans le jeu) : le pas où la Physique a arrêté la conduite du porteur devant un adversaire,
    /// s'il tient le ballon depuis ; rien sinon, et toujours rien quand R155 est éteinte. Le porteur décide au pas qui suit,
    /// puis à chaque « decision.periode » (R31).
    /// </summary>
    public long? PasDeLaConduiteBloquee { get; init; }

    // Étape 2 (tâche 2.1) : lus par la Décision à partir de la tâche 2.2a (R75, R76).

    /// <summary>La dernière désignation du défenseur de l'équipe A (R75), ou rien.</summary>
    public DesignationVue? DesignationDeA { get; init; }

    /// <summary>La même, pour l'équipe B.</summary>
    public DesignationVue? DesignationDeB { get; init; }

    public DesignationVue? DesignationDe(string equipe) => equipe == "A" ? DesignationDeA : DesignationDeB;

    /// <summary>Le joueur qui a raté le dernier contrôle, tant que personne n'a touché le ballon depuis (R75) ; rien sinon.</summary>
    public JoueurNomme? ControleRatePar { get; init; }

    /// <summary>La marque « en anticipation » de l'équipe A (R104, R105), ou rien.</summary>
    public AnticipationVue? AnticipationDeA { get; init; }

    /// <summary>La même, pour l'équipe B.</summary>
    public AnticipationVue? AnticipationDeB { get; init; }

    public AnticipationVue? AnticipationDe(string equipe) => equipe == "A" ? AnticipationDeA : AnticipationDeB;

    /// <summary>R108, R112 (tâche 2.4) : le ballon aérien disputé et ses deux envoyés, écrits par la Physique au pas précédent ; ou rien.</summary>
    public BallonDisputeVu? BallonDispute { get; init; }

    /// <summary>Le sens d'attaque d'une équipe (Notations) : +1 vers les x croissants, −1 vers les x décroissants.</summary>
    public int SensDe(string equipe) => equipe == "A" ? SensDeA : -SensDeA;

    /// <summary>Vrai si ce joueur tient le ballon.</summary>
    public bool EstPorteur(JoueurVu joueur) =>
        Ballon.Etat == BallonSurLeTerrain.Tenu && Ballon.EquipeDuPorteur == joueur.Equipe && Ballon.NumeroDuPorteur == joueur.Numero;
}

/// <summary>
/// Ce que la Décision (module Match.Agents.Decision, `tech-moteur-ia`) offre à la boucle : pour un
/// joueur, sur la photo de l'instant, une intention. « Flux » est le flux de hasard « decision » du
/// match (R3) ; la boucle interroge les joueurs dans l'ordre A puis B, numéros croissants.
/// </summary>
public interface IDecision
{
    Intention Decider(PhotoDeLInstant photo, JoueurVu joueur, Hasard flux);
}
