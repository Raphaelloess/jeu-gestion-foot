using Jeu.Match.Contrat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Un joueur sur le terrain. Positions et vitesses dans le repère du terrain du journal, en mètres et
/// en mètres par seconde. Seule la Physique (et la mise en place) les change : la Décision ne voit que
/// la photo de l'instant (<see cref="PhotoDeLInstant"/>).
/// </summary>
public sealed class JoueurSurLeTerrain
{
    public required string Equipe { get; init; }
    public required int Numero { get; init; }

    /// <summary>L'emplacement de 1 à 11 qu'il occupe dans la tactique, ou rien si l'équipe n'en a pas.</summary>
    public required int? Emplacement { get; init; }

    /// <summary>Le gardien de l'équipe (champ « gardien » de son fichier d'équipe).</summary>
    public required bool EstGardien { get; init; }

    /// <summary>Ses qualités, telles que le fichier d'équipe les donne.</summary>
    public required Valeur Qualites { get; init; }

    /// <summary>Les écarts aux qualités imposés par une situation de test (« sauf écart écrit ») : un objet, souvent vide.</summary>
    public required Valeur Ecarts { get; init; }

    public double X { get; set; }
    public double Y { get; set; }
    public double Vx { get; set; }
    public double Vy { get; set; }

    /// <summary>Ce qu'il a tenté au dernier pas, pour la trame : son motif (ou rien) et le nom de son geste (ou rien).</summary>
    public string? DernierMotif { get; set; }
    public string? DernierGeste { get; set; }

    /// <summary>
    /// Cycle 2.6, lot 1 (R116) : avec le motif « ombre », le numéro de l'adversaire dont il ferme la ligne au dernier pas ;
    /// rien sinon. Écrit dans la trame (« ferme_la_ligne_de ») seulement avec ce motif.
    /// </summary>
    public int? DerniereLigneFermeeDe { get; set; }

    // ---- Étape 2 (tâche 2.1) : ce que les duels retiendront. Aucune règle ne les écrit encore ; depuis la
    // tâche 2.2a2, la Décision lit « éliminé jusqu'au pas » dans la photo (un joueur éliminé n'est pas désigné, R75).

    /// <summary>
    /// « Éliminé jusqu'au pas » (R84) : le DERNIER pas de son élimination, compris ; rien s'il ne l'a
    /// jamais été. Éliminé au pas p pour « duel_sol.duree_elimination » pas, il porte p + durée − 1 et
    /// redécide au pas suivant.
    /// </summary>
    public long? ElimineJusquAuPas { get; set; }

    /// <summary>Le pas de son dernier duel au sol, comme porteur ou comme défenseur (R84, délai compté par joueur) ; rien s'il n'en a disputé aucun.</summary>
    public long? PasDuDernierDuelAuSol { get; set; }

    /// <summary>
    /// La marque « en retour » (R103, tâche 2.3c ; modèle de données, 4.6) : le porteur P qui l'a battu dans un duel au sol,
    /// ou rien. Posée par la Physique au pas du duel perdu (issue « defenseur_elimine »), lue et levée par la Décision (la
    /// boucle l'efface ici quand la Décision dit qu'elle tombe : P ne tient plus le ballon, ballon mort, équipe en possession).
    /// Ni dans la trame ni dans le journal : ce que Raphaël voit, c'est le motif « retour ».
    /// </summary>
    public JoueurSurLeTerrain? EnRetourContre { get; set; }

    /// <summary>
    /// Son « choix de course au ballon » (R57 ; tâche 2.1d pour le ballon en l'air, étendu au ballon au sol en
    /// mouvement par la variante 2.1e ; modèle de données, 5.1) : <see cref="Attend"/> (course avec le freinage de
    /// R8, il se pose sur le point), <see cref="Attaque"/> (course sans freinage) ou rien. Rien quand R57 ne l'envoie
    /// pas vers un point d'accès (ballon à l'arrêt, point d'arrêt ou de sortie, ballon tenu ou mort).
    /// Fixé une seule fois, au pas où il prend son point d'accès, et gardé jusqu'à un nouveau point d'accès.
    /// Seule la Physique l'écrit et le lit : il n'est ni dans la photo (la Décision ne le lit pas) ni dans le journal.
    /// </summary>
    public string? ChoixDeCourseAuBallon { get; set; }

    /// <summary>
    /// Ballon au sol en mouvement (R57, variante 2.1e ; modèle de données, 5.1) : le pas où le ballon doit atteindre
    /// le point d'accès que ce joueur garde, retenu au pas où il l'a pris. Il sert au déclencheur « en retard » (d).
    /// Rien sans point d'accès au sol. Seule la Physique l'écrit et le lit (ni photo, ni journal).
    /// </summary>
    public long? PasDuBallonAuPoint { get; set; }

    /// <summary>
    /// Ballon au sol en mouvement (R57, retouche du 2026-12-12 de la variante 2.1e ; modèle de données, 5.1) : le point
    /// où est le ballon un pas avant d'atteindre le point d'accès gardé (Q_{k−1}, ou la position du ballon dans l'état
    /// du pas si k = 1). C'est le début du segment du ballon que le déclencheur « en retard » teste pour un joueur qui
    /// attaque (« là en attaque », le contact de R58). Écrit et effacé avec <see cref="PasDuBallonAuPoint"/>.
    /// Seule la Physique l'écrit et le lit (ni photo, ni journal).
    /// </summary>
    public (double X, double Y)? DebutDuSegmentAuPoint { get; set; }

    /// <summary>Il peut être au point d'accès, en freinant, au moins « chasse.marge_attente » avant le ballon : il l'y attend.</summary>
    public const string Attend = "attend";

    /// <summary>Il n'a pas cette avance : il l'attaque en courant, sans freiner.</summary>
    public const string Attaque = "attaque";

    /// <summary>
    /// Vrai quand une situation de test porte elle-même ce joueur (statut « deplace » : S08, S31, S32) :
    /// c'est le fichier qui le pose à chaque pas, pas la physique. Sa vitesse est alors celle de son
    /// déplacement écrit, donnée par la boucle ; la Physique ne le déplace pas et n'y touche pas.
    /// Posé par la boucle en lisant la situation ; toujours faux dans un match.
    /// </summary>
    public bool DeplaceParLaSituation { get; set; }
}

/// <summary>
/// Le ballon. « Etat » : « tenu », « libre » ou « mort » (R11). Un ballon tenu est à la position de son porteur.
/// « absent » n'est pas un état de jeu : c'est une situation de test écrite sans ballon (S01). La trame du
/// journal exige un ballon ; il y est alors écrit « absent », au centre, et aucune règle ne le regarde.
/// </summary>
public sealed class BallonSurLeTerrain
{
    public const string Tenu = "tenu";
    public const string Libre = "libre";
    public const string Mort = "mort";
    public const string Absent = "absent";

    public required string Etat { get; set; }
    public JoueurSurLeTerrain? Porteur { get; set; }
    public double X { get; set; }
    public double Y { get; set; }
    public double Hauteur { get; set; }
    public double Vx { get; set; }
    public double Vy { get; set; }
    public double Vz { get; set; }

    /// <summary>
    /// Le nombre de retombées au sol depuis que ce ballon est libre (R14) : il rebondit aux premières,
    /// puis roule. Seule la Physique le change. Une frappe (tâche 1.4a) le remettra à zéro.
    /// </summary>
    public int Retombees { get; set; }

    /// <summary>
    /// Vrai quand une situation de test déplace elle-même le ballon (S04) : c'est le fichier qui le
    /// porte, pas la physique. Personne ne court alors vers lui et personne ne le contrôle (tâche 1.4a).
    /// Posé par la boucle en lisant la situation ; toujours faux dans un match.
    /// </summary>
    public bool PorteParLaSituation { get; set; }

    /// <summary>La remise en jeu attendue d'un ballon mort (sorte et équipe), telle que la situation l'écrit ; rien sinon.</summary>
    public Valeur? Remise { get; set; }
}

/// <summary>
/// Une passe, un centre, un dégagement ou un tir dont l'issue n'est pas encore connue (plan technique,
/// « Ce que la Décision voit de ce que la Physique retient »). Un tir en vol est une frappe de genre
/// « tir ». Seule la Physique l'écrit ; elle y ajoute ce qu'elle seule lit (signalements, détail du tir).
/// </summary>
public record FrappeEnCours(
    string Genre, JoueurSurLeTerrain Passeur, long Pas, double X0, double Y0, JoueurSurLeTerrain? Vise,
    double PointX, double PointY, string Trajectoire);

/// <summary>La remise attendue pendant un ballon mort (R65, R66) : sorte, équipe, lieu, pas du ballon mort, tireur désigné (ou rien).</summary>
public sealed record RemiseAttendue(string Sorte, string? Equipe, double X, double Y, long Pas, JoueurSurLeTerrain? Tireur)
{
    /// <summary>Lot 15 (R207, R208) : vrai pour le coup franc né d'une FAUTE (direct) ; faux pour celui d'un hors-jeu (indirect) et pour toute autre remise. Ni dans la trame ni dans le journal.</summary>
    public bool DeFaute { get; init; }
}

/// <summary>La remise à jouer (R67) : le tireur tient le ballon, et sa prochaine passe portera cette sorte.</summary>
public sealed record RemiseAJouer(string Sorte, JoueurSurLeTerrain Tireur)
{
    /// <summary>Lot 15 (R207) : vrai pour le coup franc né d'une faute. Voir <see cref="RemiseAttendue.DeFaute"/>.</summary>
    public bool DeFaute { get; init; }
}

/// <summary>
/// Lot 15 (R205, R208, R209 ; spécification, « Placement de remise ») : la place d'un joueur nommé dans le plan de remise.
/// « Role » : un des noms de <see cref="PlanDeRemise"/>. (X ; Y) : sa place de départ, dans le repère du terrain ;
/// (ArriveeX ; ArriveeY) : pour un attaquant de surface, le point vers lequel il court à la frappe ; « Marque » : pour un
/// marqueur, l'adversaire qu'il suit (sa place est alors relue à chaque pas, à 1 m côté but de cet adversaire) ;
/// « Suit » : pour un attaquant de R209, sa place de départ est relue à chaque pas à la hauteur de la ligne adverse.
/// </summary>
public sealed record PlaceDeRemise(JoueurSurLeTerrain Joueur, string Role, double X, double Y)
{
    public double? ArriveeX { get; init; }
    public double? ArriveeY { get; init; }
    public JoueurSurLeTerrain? Marque { get; init; }
}

/// <summary>
/// Lot 15 : le plan de remise d'un corner (R205), d'un coup franc avec mur (R208) ou envoyé dans la surface (R209), et le
/// marqueur « penalty » (R202 : le plan ne nomme alors que le gardien, les autres joueurs suivent la règle des places à
/// chaque pas). Calculé UNE fois par la Décision au premier pas qui suit le ballon mort, écrit ici par la boucle, il ne
/// change plus jusqu'à la remise (pas d'échange de rôles). La Physique le lit (attendre que chacun soit en place, ne pas
/// repousser une place) et l'efface au premier contact qui suit la frappe, à un nouveau ballon mort ou à la fin de la
/// période. « Pas » : le pas du ballon mort ; « PasDeLaFrappe » : écrit par la Physique au pas où la remise est frappée.
/// Ni dans la trame ni dans le journal : aucune empreinte n'en dépend quand les règles sont éteintes (il est alors vide).
/// </summary>
public sealed record PlanDeRemise(string Sorte, string Equipe, long Pas, IReadOnlyList<PlaceDeRemise> Places)
{
    public const string RoleSurface = "surface", RoleEntree = "entree", RoleCouverture = "couverture";
    public const string RoleDevant = "devant", RoleZone = "zone", RoleMarquage = "marquage", RolePremierPoteau = "premier_poteau", RoleEntreeDeSurface = "entree_de_surface";
    public const string RoleMur = "mur", RoleAppel = "appel", RoleGardien = "gardien", RoleTireur = "tireur";

    public long? PasDeLaFrappe { get; init; }

    /// <summary>Le plan que la Décision a calculé sur la photo (équipe et numéro), récrit avec les joueurs de l'état ; un joueur absent de l'état est laissé hors du plan.</summary>
    public static PlanDeRemise Depuis(PlanVu vu, EtatDuMatch etat)
    {
        JoueurSurLeTerrain? Trouver(string equipe, int numero)
        {
            foreach (JoueurSurLeTerrain j in etat.Joueurs)
                if (j.Equipe == equipe && j.Numero == numero) return j;
            return null;
        }
        var places = new List<PlaceDeRemise>();
        foreach (PlaceVue p in vu.Places)
            if (Trouver(p.Equipe, p.Numero) is { } j)
                places.Add(new PlaceDeRemise(j, p.Role, p.X, p.Y)
                {
                    ArriveeX = p.ArriveeX, ArriveeY = p.ArriveeY,
                    Marque = p.NumeroMarque is int n ? Trouver(p.Equipe == "A" ? "B" : "A", n) : null,
                });
        return new PlanDeRemise(vu.Sorte, vu.Equipe, vu.Pas, places) { PasDeLaFrappe = vu.PasDeLaFrappe };
    }

    public PlaceDeRemise? De(JoueurSurLeTerrain joueur)
    {
        foreach (PlaceDeRemise p in Places)
            if (ReferenceEquals(p.Joueur, joueur)) return p;
        return null;
    }
}

/// <summary>Lot 15 (R210) : un carton reçu dans ce match. « Issue » : « jaune », « deuxieme_jaune » ou « rouge ».</summary>
public sealed record CartonRecu(JoueurSurLeTerrain Joueur, long Pas, string Issue, string Motif);

/// <summary>L'obtention du ballon par son porteur : à quel pas, à quel endroit (R31, R71).</summary>
public sealed record ObtentionDuBallon(JoueurSurLeTerrain Porteur, long Pas, double X, double Y);

/// <summary>
/// Le geste qu'une situation de test a imposé au porteur, et son pas (retouche (d) du 2026-12-15, CTO) : ce geste compte
/// comme la décision du porteur à ce pas. Écrit par la boucle des situations seulement ; jamais dans un match.
/// </summary>
public sealed record GesteImposeAuPorteur(JoueurSurLeTerrain Porteur, long Pas);

/// <summary>
/// R155 (chantier 4, éteinte dans le jeu) : la conduite que la Physique a arrêtée devant un adversaire, et son pas. Le
/// porteur décide au pas suivant, puis à chaque « decision.periode ». Écrite par la Physique seulement quand R155 est allumée.
/// </summary>
public sealed record ConduiteBloquee(JoueurSurLeTerrain Porteur, long Pas);

/// <summary>
/// La désignation du défenseur face au porteur, pour une équipe sans ballon (R75, R76 ; précisions du
/// 2026-12-11). « Pas » : le pas de la désignation. « PorteurVu » : le porteur vu ce pas-là (un joueur
/// de l'autre équipe). « Defenseur » : le défenseur désigné, ou rien : une désignation qui ne retient
/// personne compte quand même, on ne réessaie que « defense.periode » pas plus tard. « Option » : ce
/// qu'il a choisi (<see cref="Options"/>) ; « PartenaireX » : pour une coupe, le partenaire du porteur
/// dont il coupe la ligne de passe.
/// La Décision la calcule (DecisionDesJoueurs.Preparer) et la boucle l'écrit (MoteurAgents.EcrireLesDesignations),
/// jamais la Physique ; la boucle la remet à vide à l'ouverture d'une période. La Décision la relit dans la
/// photo, sans en garder de copie (plan technique, détail de 2.2a, point 6). Calculée par R75 et R76 depuis
/// la tâche 2.2a2 (DecisionDesJoueurs, partie « Le défenseur désigné »).
/// </summary>
public sealed record DesignationDuDefenseur
{
    public const string Cadrage = "cadrage";
    public const string CoupeLigne = "coupe_ligne";
    public const string Pressing = "pressing";

    /// <summary>Les trois options de R76, dans l'ordre de la règle. Ce sont aussi les noms des motifs qu'elles donnent (R87).</summary>
    public static readonly IReadOnlyList<string> Options = new[] { Cadrage, CoupeLigne, Pressing };

    public long Pas { get; }
    public JoueurSurLeTerrain PorteurVu { get; }
    public JoueurSurLeTerrain? Defenseur { get; }
    public string? Option { get; }
    public JoueurSurLeTerrain? PartenaireX { get; }

    /// <summary>R127 (chantier 1, 2026-12-20) : les deux valeurs du drapeau d'une désignation faite pendant le vol d'une passe.</summary>
    public const string Ferme = "ferme", Presse = "presse";

    /// <summary>Les valeurs possibles du drapeau, hors « rien » (modèle de données, domaine « declenchement »).</summary>
    public static readonly IReadOnlyList<string> Declenchements = new[] { Ferme, Presse };

    /// <summary>
    /// R127 : « ferme », « presse », ou rien (désignation ordinaire, ou R127 éteinte). Écrit avec la désignation, jamais
    /// dans la trame ni dans le journal.
    /// </summary>
    public string? Declenchement { get; }

    /// <summary>Une désignation incohérente est un défaut du programme qui l'écrit : elle est refusée ici, jamais rangée.</summary>
    public DesignationDuDefenseur(long pas, JoueurSurLeTerrain porteurVu, JoueurSurLeTerrain? defenseur, string? option, JoueurSurLeTerrain? partenaireX,
        string? declenchement = null)
    {
        if (declenchement != null)
        {
            if (!Declenchements.Contains(declenchement))
                throw new ArgumentException($"Le drapeau de déclenchement d'une désignation doit être l'un de : {string.Join(", ", Declenchements)}, ou rien. Reçu : « {declenchement} ».");
            if (defenseur == null)
                throw new ArgumentException("Une désignation sans défenseur n'a pas de drapeau de déclenchement.");
            if ((declenchement == Presse) != (option == Pressing) || option == CoupeLigne)
                throw new ArgumentException($"Le drapeau « {declenchement} » ne va pas avec l'option « {option ?? "rien"} » : « presse » va avec « pressing », « ferme » avec « cadrage ».");
        }
        Declenchement = declenchement;
        if (defenseur == null)
        {
            if (option != null || partenaireX != null)
                throw new ArgumentException("Une désignation sans défenseur n'a ni option ni partenaire X.");
        }
        else
        {
            if (option == null || !Options.Contains(option))
                throw new ArgumentException($"L'option du défenseur désigné doit être l'une de : {string.Join(", ", Options)}. Reçu : « {option ?? "rien"} ».");
            if (defenseur.Equipe == porteurVu.Equipe)
                throw new ArgumentException($"Le défenseur désigné ({defenseur.Equipe}{defenseur.Numero}) et le porteur vu ({porteurVu.Equipe}{porteurVu.Numero}) sont de la même équipe.");
            if ((option == CoupeLigne) != (partenaireX != null))
                throw new ArgumentException("Le partenaire X va avec l'option « coupe_ligne », et seulement avec elle.");
            if (partenaireX != null && (partenaireX.Equipe != porteurVu.Equipe || ReferenceEquals(partenaireX, porteurVu)))
                throw new ArgumentException($"Le partenaire X ({partenaireX.Equipe}{partenaireX.Numero}) doit être un partenaire du porteur vu ({porteurVu.Equipe}{porteurVu.Numero}), pas lui-même.");
        }
        Pas = pas;
        PorteurVu = porteurVu;
        Defenseur = defenseur;
        Option = option;
        PartenaireX = partenaireX;
    }
}

/// <summary>
/// La marque « en anticipation » d'un joueur (R104, R105, tâche 2.2i ; modèle de données, 5.2) : il est parti vers une
/// passe avant de la voir. « Joueur » : le défenseur J. « Porteur » : P, qu'il a lu. « Receveur » : X, le partenaire de P
/// vers qui il attend la passe. (X ; Y) : son point de coupe C, repère du terrain. « Cause » : « evidente » ou
/// « intuition ». « Pas » : le pas L de la lecture. « DernierPas » : L + N, N étant son nombre de pas de réaction ;
/// sans passe au sol de P vers X d'ici là, l'anticipation est fausse. (DepartX ; DepartY) : où il était au pas L, pour
/// le journal. « PasDeLaFrappe » : rien tant que P n'a pas frappé cette passe ; sinon le pas de la frappe.
/// Une par équipe au plus (« un seul à la fois », tour 4, point (a)).
/// QUI L'ÉCRIT : la Décision la pose et la lève (DecisionDesJoueurs, partie « Anticiper une passe »), la boucle l'écrit
/// ici (MoteurAgents.EcrireLesAnticipations) et la remet à vide à l'ouverture d'une période. La Physique la LIT (reste
/// de réaction nul, R105) et n'y écrit qu'un fait qu'elle seule constate : « PasDeLaFrappe », au pas où P frappe la
/// passe attendue (c'est elle qui dit si le défenseur a eu raison). Ni dans la trame ni dans le journal tant qu'elle
/// tient : l'événement « anticipation » est écrit quand elle tombe.
/// </summary>
public sealed record MarqueDAnticipation(
    JoueurSurLeTerrain Joueur, JoueurSurLeTerrain Porteur, JoueurSurLeTerrain Receveur, double X, double Y, string Cause,
    long Pas, long DernierPas, double DepartX, double DepartY)
{
    public const string Evidente = "evidente";
    public const string Intuition = "intuition";

    /// <summary>Le pas où P a frappé la passe au sol vers X que J attendait, ou rien. Écrit par la Physique, à ce pas.</summary>
    public long? PasDeLaFrappe { get; init; }

    /// <summary>
    /// R105, « juste » : vrai si cette frappe est la passe attendue : une passe au sol de P dont le partenaire visé est X.
    /// Un seul exemplaire du test, pour la Physique (au pas de la frappe).
    /// </summary>
    public bool EstLaPasseAttendue(FrappeEnCours frappe) =>
        frappe.Genre == "passe" && frappe.Trajectoire == "sol" && ReferenceEquals(frappe.Passeur, Porteur) && ReferenceEquals(frappe.Vise, Receveur);
}

/// <summary>
/// R108 et R112 (tâche 2.4, modèle de données 5.2, « Ballon disputé ») : le joueur qu'une équipe envoie à un ballon
/// aérien disputé, et son point d'accès : son point de tête (« PointDeTete » vrai, le ballon y est à la fin du pas
/// « PasDuBallon ») ou, faute de point de tête, le point de chute (« PointDeTete » faux, « PasDuBallon » vide).
/// </summary>
public sealed record EnvoyeAuBallonDispute(JoueurSurLeTerrain Joueur, double X, double Y, bool PointDeTete, long? PasDuBallon);

/// <summary>
/// R108 et R112 (tâche 2.4) : le ballon aérien disputé, écrit par la Physique à chaque pas où il l'est (R57 telle qu'elle
/// est écrite y enverrait un joueur de chaque équipe), avec les deux joueurs choisis et leur point d'accès, que leur
/// réaction soit écoulée ou non. « Trajectoire » et « Retombees » disent de quel vol il s'agit (le pas de la frappe ou de
/// la déviation, et le nombre de retombées) ; « Depuis » est le premier pas où ce vol a été disputé : les points de tête
/// y ont été pris, et sont gardés tant que le vol ne change pas. Vidé au pas où le ballon est joué, contrôlé, mort, ou
/// n'est plus disputé. Ni dans la trame ni dans le journal. La Décision le lit dans la photo, un pas plus tard (R112, la
/// couverture de celui qui va au duel : DecisionDesJoueurs, CouvrirLeDuel.cs).
/// </summary>
public sealed record BallonDispute(long Trajectoire, int Retombees, long Depuis, EnvoyeAuBallonDispute DeA, EnvoyeAuBallonDispute DeB)
{
    public EnvoyeAuBallonDispute De(string equipe) => equipe == Evenement.EquipeA ? DeA : DeB;
}

/// <summary>
/// L'état du match : le terrain, les joueurs présents, le ballon, la possession. Les joueurs sont
/// rangés une fois pour toutes : équipe A puis équipe B, numéros croissants. C'est l'ordre des tirages
/// de hasard dans un pas (R3) et l'ordre d'écriture dans la trame.
/// </summary>
public sealed class EtatDuMatch
{
    public EtatDuMatch(double longueur, double largeur, IEnumerable<JoueurSurLeTerrain> joueurs, BallonSurLeTerrain ballon, string? possession)
    {
        Longueur = longueur;
        Largeur = largeur;
        Joueurs = joueurs
            .OrderBy(j => j.Equipe, StringComparer.Ordinal)
            .ThenBy(j => j.Numero)
            .ToArray();
        Ballon = ballon;
        Possession = possession;
    }

    /// <summary>Le pas dont cet état est la fin. 0 : la mise en place, avant tout pas joué.</summary>
    public long Pas { get; set; }

    /// <summary>Longueur et largeur du terrain, en mètres.</summary>
    public double Longueur { get; }
    public double Largeur { get; }

    public IReadOnlyList<JoueurSurLeTerrain> Joueurs { get; private set; }
    public BallonSurLeTerrain Ballon { get; }

    /// <summary>
    /// R211 (lot 15) : le joueur exclu quitte le terrain. À n'appeler qu'ENTRE deux pas (jamais pendant : la photo et
    /// l'état gardent le même ordre). L'ordre des autres ne change pas. Rend le rang qu'il occupait, ou −1 s'il n'y est pas.
    /// </summary>
    public int Retirer(JoueurSurLeTerrain joueur)
    {
        int rang = -1;
        for (int i = 0; i < Joueurs.Count; i++)
            if (ReferenceEquals(Joueurs[i], joueur)) { rang = i; break; }
        if (rang < 0) return -1;
        var restants = new JoueurSurLeTerrain[Joueurs.Count - 1];
        for (int i = 0, k = 0; i < Joueurs.Count; i++)
            if (i != rang) restants[k++] = Joueurs[i];
        Joueurs = restants;
        return rang;
    }

    /// <summary>« A », « B », ou rien : l'équipe en possession.</summary>
    public string? Possession { get; set; }

    // ---- Ce que la Physique retient et que la Décision doit voir (plan technique, ajout du 2026-12-10).
    // Un seul exemplaire, ici. La Physique écrit les faits de ce bloc (et la mise en place, au départ), sauf
    // les deux désignations plus bas : la Décision les calcule et la boucle les écrit (tâches 2.2a1, 2.2a2). La
    // photo les recopie. Ils n'entrent ni dans la trame ni dans le journal : aucune empreinte n'en dépend.

    /// <summary>Le sens d'attaque de l'équipe A : +1 vers les x croissants, −1 sinon. B attaque dans l'autre sens. +1 dans une situation (« Conventions communes »).</summary>
    public int SensDeA { get; set; } = +1;

    /// <summary>Le numéro de la période en cours : 1 ou 2.</summary>
    public int Periode { get; set; } = 1;

    /// <summary>Vrai quand la période s'est terminée (R4).</summary>
    public bool PeriodeFinie { get; set; }

    /// <summary>La frappe en cours, ou rien.</summary>
    public FrappeEnCours? Frappe { get; set; }

    /// <summary>La remise attendue pendant un ballon mort, ou rien.</summary>
    public RemiseAttendue? RemiseAttendue { get; set; }

    /// <summary>La remise à jouer quand le tireur tient le ballon, ou rien.</summary>
    public RemiseAJouer? RemiseAJouer { get; set; }

    /// <summary>La dernière obtention du ballon ; elle ne vaut que tant que ce joueur le tient.</summary>
    public ObtentionDuBallon? Obtention { get; set; }

    /// <summary>Lot 15 (R202, R205, R208, R209) : le plan de remise en cours, ou rien (toujours rien quand ces règles sont éteintes).</summary>
    public PlanDeRemise? PlanDeRemise { get; set; }

    /// <summary>Lot 15 (R210) : les cartons du match, dans l'ordre où ils sont donnés ; ils passent la mi-temps. Vide quand la règle est éteinte.</summary>
    public List<CartonRecu> Cartons { get; } = new();

    /// <summary>Lot 15 (R211) : les joueurs exclus qui doivent quitter le terrain à la fin de ce pas (la boucle les retire entre deux pas, puis vide la liste).</summary>
    public List<JoueurSurLeTerrain> ExclusASortir { get; } = new();

    /// <summary>Lot 15 (R211) : les joueurs sortis du terrain, dans l'ordre (pour les compteurs et les tests).</summary>
    public List<JoueurSurLeTerrain> Exclus { get; } = new();

    /// <summary>
    /// Le dernier geste imposé par la situation à un porteur, ou rien (jamais écrit dans un match). Il ne vaut que tant que
    /// ce joueur tient le ballon sans l'avoir perdu depuis : la photo le tait sinon (<see cref="PhotoDeLInstant.PasDuGesteImpose"/>).
    /// </summary>
    public GesteImposeAuPorteur? GesteImpose { get; set; }

    /// <summary>
    /// R155 : la dernière conduite arrêtée par un corps, ou rien (toujours rien quand R155 est éteinte). Elle ne vaut que
    /// tant que ce joueur tient le ballon sans l'avoir perdu depuis : la photo la tait sinon.
    /// </summary>
    public ConduiteBloquee? ConduiteBloquee { get; set; }

    // ---- Étape 2 (tâche 2.1). Les deux désignations sont écrites par la boucle, d'après la Décision (tâche
    // 2.2a1), et remises à vide à l'ouverture d'une période ; « ControleRatePar » reste tenu par la Physique.
    // La Décision lit ces trois faits dans la photo depuis la tâche 2.2a2 (R75, R76).

    /// <summary>La dernière désignation du défenseur de l'équipe A (R75), ou rien : elle n'a pas de défenseur désigné et n'attend aucun délai.</summary>
    public DesignationDuDefenseur? DesignationDeA { get; set; }

    /// <summary>La même, pour l'équipe B.</summary>
    public DesignationDuDefenseur? DesignationDeB { get; set; }

    public DesignationDuDefenseur? DesignationDe(string equipe) => equipe == Evenement.EquipeA ? DesignationDeA : DesignationDeB;

    /// <summary>La marque « en anticipation » de l'équipe A (R104, R105), ou rien : aucun de ses joueurs n'anticipe.</summary>
    public MarqueDAnticipation? AnticipationDeA { get; set; }

    /// <summary>La même, pour l'équipe B.</summary>
    public MarqueDAnticipation? AnticipationDeB { get; set; }

    public MarqueDAnticipation? AnticipationDe(string equipe) => equipe == Evenement.EquipeA ? AnticipationDeA : AnticipationDeB;

    /// <summary>
    /// Le joueur qui a raté le dernier contrôle, tant que personne n'a touché le ballon depuis (R75 : il
    /// tient lieu de porteur) ; rien sinon. Tenu par la Physique à la fin de chaque pas.
    /// </summary>
    public JoueurSurLeTerrain? ControleRatePar { get; set; }

    /// <summary>R108, R112 (tâche 2.4) : le ballon aérien disputé et les deux joueurs envoyés, ou rien. Tenu par la Physique.</summary>
    public BallonDispute? BallonDispute { get; set; }

    /// <summary>
    /// La photo de l'instant, en lecture seule, sur laquelle les vingt-deux joueurs décident (règle 3 du
    /// contrat) : aucun joueur ne voit ce qu'un autre vient de décider au même pas.
    /// </summary>
    public PhotoDeLInstant Photographier()
    {
        var joueurs = new JoueurVu[Joueurs.Count];
        for (int i = 0; i < joueurs.Length; i++)
        {
            JoueurSurLeTerrain j = Joueurs[i];
            joueurs[i] = new JoueurVu(j.Equipe, j.Numero, j.Emplacement, j.EstGardien, j.Qualites, j.Ecarts, j.X, j.Y, j.Vx, j.Vy)
            {
                ElimineJusquAuPas = j.ElimineJusquAuPas,
                PasDuDernierDuelAuSol = j.PasDuDernierDuelAuSol,
                Motif = j.DernierMotif,
                EnRetourContre = j.EnRetourContre?.Numero,
            };
        }
        BallonSurLeTerrain b = Ballon;
        var ballon = new BallonVu(b.Etat, b.Porteur?.Equipe, b.Porteur?.Numero, b.X, b.Y, b.Hauteur, b.Vx, b.Vy, b.Vz);
        // La remise d'un ballon mort au pas 0, écrite par la situation, se voit avant que la Physique ait désigné son tireur.
        RemiseVue? attendue = RemiseAttendue != null
            ? new RemiseVue(RemiseAttendue.Sorte, RemiseAttendue.Equipe, RemiseAttendue.X, RemiseAttendue.Y, RemiseAttendue.Pas, RemiseAttendue.Tireur?.Numero) { DeFaute = RemiseAttendue.DeFaute }
            : b.Etat == BallonSurLeTerrain.Mort && b.Remise != null && !PeriodeFinie
                ? new RemiseVue(MiseEnPlace.Champ(b.Remise, "sorte").EnTexte(), MiseEnPlace.Champ(b.Remise, "equipe").EnTexte(), b.X, b.Y, Pas, null)
                : null;
        bool tenu = b.Etat == BallonSurLeTerrain.Tenu && b.Porteur != null;
        return new PhotoDeLInstant(Pas, Longueur, Largeur, joueurs, ballon, Possession)
        {
            SensDeA = SensDeA,
            Periode = Periode,
            PeriodeFinie = PeriodeFinie,
            Frappe = Frappe == null ? null
                : new FrappeVue(Frappe.Genre, Frappe.Passeur.Equipe, Frappe.Passeur.Numero, Frappe.Pas, Frappe.Vise?.Numero, Frappe.PointX, Frappe.PointY, Frappe.Trajectoire),
            RemiseAttendue = attendue,
            RemiseAJouer = tenu && RemiseAJouer != null && ReferenceEquals(RemiseAJouer.Tireur, b.Porteur)
                ? new RemiseAJouerVue(RemiseAJouer.Sorte, RemiseAJouer.Tireur.Equipe, RemiseAJouer.Tireur.Numero) { DeFaute = RemiseAJouer.DeFaute } : null,
            PlanDeRemise = Voir(PlanDeRemise),
            Obtention = tenu && Obtention != null && ReferenceEquals(Obtention.Porteur, b.Porteur)
                ? new ObtentionVue(Obtention.Pas, Obtention.X, Obtention.Y) : null,
            // Un porteur qui a perdu puis repris le ballon a une obtention plus récente que son geste imposé : il ne compte plus.
            PasDuGesteImpose = tenu && GesteImpose != null && ReferenceEquals(GesteImpose.Porteur, b.Porteur)
                && (Obtention == null || !ReferenceEquals(Obtention.Porteur, b.Porteur) || Obtention.Pas <= GesteImpose.Pas)
                ? GesteImpose.Pas : null,
            PasDeLaConduiteBloquee = tenu && ConduiteBloquee != null && ReferenceEquals(ConduiteBloquee.Porteur, b.Porteur)
                && (Obtention == null || !ReferenceEquals(Obtention.Porteur, b.Porteur) || Obtention.Pas <= ConduiteBloquee.Pas)
                ? ConduiteBloquee.Pas : null,
            DesignationDeA = Voir(DesignationDeA),
            DesignationDeB = Voir(DesignationDeB),
            ControleRatePar = ControleRatePar == null ? null : new JoueurNomme(ControleRatePar.Equipe, ControleRatePar.Numero),
            AnticipationDeA = Voir(AnticipationDeA),
            AnticipationDeB = Voir(AnticipationDeB),
            BallonDispute = BallonDispute == null ? null
                : new BallonDisputeVu(BallonDispute.Depuis, Voir(BallonDispute.DeA), Voir(BallonDispute.DeB)),
        };
    }

    private static PlanVu? Voir(PlanDeRemise? p)
    {
        if (p == null) return null;
        var places = new PlaceVue[p.Places.Count];
        for (int i = 0; i < places.Length; i++)
        {
            PlaceDeRemise l = p.Places[i];
            places[i] = new PlaceVue(l.Joueur.Equipe, l.Joueur.Numero, l.Role, l.X, l.Y, l.ArriveeX, l.ArriveeY, l.Marque?.Numero);
        }
        return new PlanVu(p.Sorte, p.Equipe, p.Pas, places) { PasDeLaFrappe = p.PasDeLaFrappe };
    }

    private static EnvoyeVu Voir(EnvoyeAuBallonDispute e) => new(e.Joueur.Numero, e.X, e.Y, e.PointDeTete, e.PasDuBallon);

    private static AnticipationVue? Voir(MarqueDAnticipation? m) =>
        m == null ? null : new AnticipationVue(m.Joueur.Numero, m.Porteur.Numero, m.Receveur.Numero, m.X, m.Y, m.Cause, m.Pas, m.DernierPas, m.DepartX, m.DepartY, m.PasDeLaFrappe);

    private static DesignationVue? Voir(DesignationDuDefenseur? d) =>
        d == null ? null : new DesignationVue(d.Pas, d.PorteurVu.Numero, d.Defenseur?.Numero, d.Option, d.PartenaireX?.Numero) { Declenchement = d.Declenchement };

    /// <summary>Cycle 2.6, lot 1 (R116) : le motif de la fermeture des lignes et le champ de trame qui va avec (modèle de données, section 7).</summary>
    public const string MotifOmbre = "ombre", ChampLigneFermeeDe = "ferme_la_ligne_de";

    /// <summary>
    /// La trame de la fin du pas : positions réelles (jamais visées), et, en champs ajoutés (demande 3),
    /// le motif et le geste de chaque joueur, l'état et le porteur du ballon.
    /// </summary>
    public Trame EnTrame()
    {
        // Un onze par équipe en général : la place est réservée d'avance pour que la liste ne soit pas recopiée en grandissant.
        var a = new List<JoueurDeTrame>(Joueurs.Count / 2 + 1);
        var b = new List<JoueurDeTrame>(Joueurs.Count / 2 + 1);
        foreach (JoueurSurLeTerrain j in Joueurs)
        {
            // Cycle 2.6, lot 1 (R116) : le champ « ferme_la_ligne_de » n'existe que pour le motif « ombre » ; sans lui (le lot
            // éteint, par défaut), la trame est celle d'avant, au caractère près.
            var joueur = new JoueurDeTrame(j.Numero, Geometrie.EnCentimetres(j.X, j.Y),
                j.DernierMotif == MotifOmbre && j.DerniereLigneFermeeDe is int ferme
                    ? new[]
                    {
                        new Champ("motif", Valeur.TexteOuNul(j.DernierMotif)),
                        new Champ("geste", Valeur.TexteOuNul(j.DernierGeste)),
                        new Champ(ChampLigneFermeeDe, Valeur.De(ferme)),
                    }
                    : new[]
                    {
                        new Champ("motif", Valeur.TexteOuNul(j.DernierMotif)),
                        new Champ("geste", Valeur.TexteOuNul(j.DernierGeste)),
                    });
            (j.Equipe == Evenement.EquipeA ? a : b).Add(joueur);
        }
        Valeur porteur = Ballon.Porteur == null
            ? Valeur.Nul
            : Valeur.Objet(new[]
            {
                new Champ("equipe", Valeur.De(Ballon.Porteur.Equipe)),
                new Champ("numero", Valeur.De(Ballon.Porteur.Numero)),
            });
        return new Trame
        {
            Pas = Pas,
            Ballon = new BallonDeTrame(Geometrie.EnCentimetres(Ballon.X, Ballon.Y), Geometrie.EnCentimetres(Ballon.Hauteur), new[]
            {
                new Champ("etat", Valeur.De(Ballon.Etat)),
                new Champ("porteur", porteur),
            }),
            JoueursA = a,
            JoueursB = b,
        };
    }
}
