using Jeu.Match.Agents.Etat;

namespace Jeu.Match.Agents.Physique;

/// <summary>
/// LOT 20, « disputer la réception dans la surface » (R221, 2026-12-25 ; consigne du CTO, pas encore de fichier dans
/// specs/). Éteinte dans le jeu (<see cref="InterrupteursDuLot20"/>) : le moteur redonne alors ses empreintes d'avant.
///
/// LE COMPORTEMENT REPRODUIT : dans sa surface, le défenseur qui garde un attaquant ne regarde pas la passe lui arriver ;
/// il part au ballon en même temps que lui, passe devant s'il le peut, et sinon le gêne au moment du contrôle. Dans le
/// vrai football, une passe qui entre dans la surface n'est réussie qu'environ 56 fois sur 100 (Wyscout 2017-18, hors
/// centres ; qualite/balayage/2026-12-23/carte-des-causes.md). LE CONSTAT (jeu/LISEZMOI.md, « Le lot 19 », constat (b)) :
/// avec la garde serrée (R220), 78 % de ces passes sont encore reçues, même avec un défenseur à 1,7 m ou 2,7 m du
/// receveur : le garde attend sa réaction (R57), il est « surpris » si le ballon passe près de lui (R58), et rien ne
/// gêne le contrôle d'un receveur serré, sauf la pression de R35 (une chance de rater de 0,5 % qui devient 1,5 %).
///
/// LA RÈGLE, pour une PASSE (au sol ou lobée ; ni centre, ni dégagement, ni tir) qui vise un partenaire de champ X :
/// 1. LE DISPUTEUR est choisi une fois, au pas de la frappe, sur la photo de ce pas (celle sur laquelle le passeur a
///    décidé) ; pour une frappe posée par une situation de test, au premier pas où R57 se calcule.
///    Il n'y en a un que si X est dans la surface de réparation de l'équipe qui défend ou à
///    « reception_surface.portee » ou moins d'elle. C'est le garde de X (R220 : le joueur dont le déplacement de ce pas dit
///    qu'il garde X), s'il est à « reception_surface.distance_defenseur » ou moins de X ; à défaut, le joueur de champ de
///    l'équipe qui défend le plus proche de X, à cette distance ou moins (à égalité, le plus petit numéro). Seuls comptent
///    les joueurs que R57 peut envoyer (ils décident, ils ne sont pas éliminés). Il le reste jusqu'au premier contact.
/// 2. IL PART DÈS LA FRAPPE : pour cette passe, il n'attend pas sa réaction (R57), comme le partenaire visé (tâche 2.2h)
///    et comme celui qui a anticipé juste (R105). R57 l'envoie donc dès le pas qui suit la frappe (elle ne se calcule pas
///    au pas de la frappe, pour personne).
/// 3. OÙ IL VA, ballon au sol : à son point d'interception (son point d'accès de R57) si le ballon y passe avant le point
///    d'accès de X, même si R57 a déjà envoyé « chasse.k_interception » adversaires (il vient en plus) ; sinon au point de
///    réception (le point d'accès de X), sans freinage : il attaque le ballon ; X sans point d'accès : au point d'arrêt ou
///    de sortie, comme X. Motif « interception ». Ballon en l'air : R57 choisit comme avant le joueur au plus petit temps
///    d'accès au point de chute (le disputeur, sans réaction, y est mieux classé) ; si elle n'envoie personne de son
///    équipe, c'est lui qui y va.
/// 4. LE BALLON PASSE À SA PORTÉE, à partir du pas qui suit la frappe : il n'est pas « surpris » (R58 : « controle.rayon », pas « controle.rayon_surpris »)
///    et son manque de préparation est nul (R59, cause 4). Il touche donc le ballon s'il passe à sa portée avant
///    d'arriver à X : la passe est « interceptee », ou « contree » s'il rate son contrôle.
/// 5. X TOUCHE LE BALLON LE PREMIER, le disputeur à « tacle.distance » ou moins de lui (places d'après l'opération 4,
///    comme la pression de R35 ; c'est la distance d'où un tacle est possible) : le contrôle est un duel. Une chance de rater de plus, indépendante des
///    autres (comme la surprise de R59) : C = « reception_surface.part_duel » × la chance du défenseur de R83
///    (<see cref="ChanceDuDuelAuSol"/>, lue sur la photo du pas, X tenant lieu de porteur). q devient
///    1 − (1 − q) × (1 − C), plafonnée comme avant. Raté, c'est le « raté physique » de R59 : le ballon file, ralenti et
///    dévié. La cause écrite au journal est « dispute » quand C dépasse les autres parts.
///
/// CE QUI NE CHANGE PAS : qui est visé, la trajectoire, l'issue de la passe (R60 : « recue » dès que X touche, même s'il
/// rate son contrôle), les duels au sol et les fautes (la dispute n'est pas un tacle : aucune faute n'en sort).
/// MÉMOIRE : le disputeur de la frappe en cours, dans la Physique (comme les points d'accès de R57). LE HASARD : aucun
/// tirage de plus ; le tirage du contrôle de X se compare à une chance plus grande.
///
/// LECTURES À VALIDER PAR RAPHAËL (la consigne ne les tranche pas) :
/// - « dès que la passe est jouée » : il est choisi au pas de la frappe et part au pas suivant. Le choisir au pas suivant
///   a été essayé d'abord (2026-12-25) : à ce pas, R126 (le pressing sur la passe) a parfois déjà désigné le garde pour
///   cadrer le receveur, il n'est plus « le garde », et un autre défenseur, plus près, partait à sa place ;
/// - le garde n'est le disputeur que s'il est lui aussi à « distance_defenseur » de X (un garde parti de loin ne dispute rien) ;
/// - « il arrive en même temps ou avant » : il est à « tacle.distance » de X quand X touche le ballon. La distance au
///   ballon a été essayée d'abord (2026-12-25) : le garde placé côté but suit X qui vient au ballon, reste à 1,1 m ou
///   1,3 m derrière lui, donc à plus de 2 m du ballon que X touche à 1 m devant lui ; il ne disputait jamais rien ;
/// - « le contrôle devient plus difficile » : la chance du défenseur du duel au sol (R83 : le tacle du défenseur contre
///   le dribble du receveur, l'angle, les vitesses), multipliée par « part_duel » ; un centre n'est pas une passe ;
/// - le passeur ne lit pas R221 (ses notes comptent encore la réaction du garde) : il donne des passes que le garde coupe.
/// </summary>
public sealed partial class PhysiqueDuPas
{
    public const string CauseDispute = "dispute";

    /// <summary>L'interrupteur du lot 20 (R221), tel que le moteur le règle. Éteint dans le jeu.</summary>
    public InterrupteursDuLot20 Lot20 { get; init; } = InterrupteursDuLot20.Eteints;

    // R221 : les trois valeurs de donnees/reglages/agents.json, demandées règle allumée ou non.
    private double _receptionPortee, _receptionDistanceDefenseur, _receptionPartDuel;

    /// <summary>R221, 1 : le disputeur de la frappe dont le pas est « _frappeDuDisputeur » (rien : personne) ; relu tant que cette frappe est en cours.</summary>
    private JoueurSurLeTerrain? _disputeur;
    private long? _frappeDuDisputeur;

    private void DemanderLesReglagesDeLaReceptionDisputee(LecteurDeReglages r)
    {
        _receptionPortee = r.Demander("reception_surface.portee");
        if (!(_receptionPortee >= 0.0))
            throw MauvaisReglage("reception_surface.portee", _receptionPortee, "une distance en mètres, positive ou nulle : jusqu'où, hors de la surface, la réception d'un attaquant visé est disputée (R221)");
        _receptionDistanceDefenseur = r.Demander("reception_surface.distance_defenseur");
        if (!(_receptionDistanceDefenseur >= 0.0))
            throw MauvaisReglage("reception_surface.distance_defenseur", _receptionDistanceDefenseur, "une distance en mètres, positive ou nulle : celle du défenseur à l'attaquant visé au-delà de laquelle il ne dispute pas la réception (R221)");
        _receptionPartDuel = r.Demander("reception_surface.part_duel");
        if (!(_receptionPartDuel >= 0.0 && _receptionPartDuel <= 1.0))
            throw MauvaisReglage("reception_surface.part_duel", _receptionPartDuel, "une part de 0 à 1 : ce que la chance du défenseur du duel au sol (R83) pèse dans la chance de rater un contrôle disputé (R221)");
    }

    /// <summary>R221 : la frappe en cours si c'est une passe vers un partenaire de champ, la règle allumée ; sinon rien.</summary>
    private Frappe? PasseDisputable() =>
        Lot20.ReceptionDisputeeSurface && _frappe is { Genre: "passe", Tir: null, Vise: { EstGardien: false } } frappe ? frappe : null;

    /// <summary>R221 : vrai si ce joueur est le disputeur de la passe en cours, à partir du pas qui suit sa frappe.</summary>
    private bool EstLeDisputeur(EtatDuMatch etat, JoueurSurLeTerrain j) =>
        _disputeur != null && ReferenceEquals(j, _disputeur) && PasseDisputable() is { } frappe && _frappeDuDisputeur == frappe.Pas && etat.Pas > frappe.Pas;

    /// <summary>
    /// R221, 1, au pas de la frappe, juste après elle (opération 3) : le disputeur de la passe qui vient de partir, choisi
    /// sur la photo et les intentions de ce pas. Rien si la règle est éteinte ou si aucune passe ne vient de partir.
    /// </summary>
    private void ChoisirLeDisputeurALaFrappe(EtatDuMatch etat, PhotoDeLInstant photo, IReadOnlyList<Intention> intentions, Deplacement?[] deplacements)
    {
        if (PasseDisputable() is not { } frappe || frappe.Pas != etat.Pas || _frappeDuDisputeur == frappe.Pas) return;
        // Ceux que R57 pourra envoyer : le même test que le sien (ils décident, leur déplacement n'est pas refusé, ils ne sont pas éliminés).
        var candidat = new bool[intentions.Count];
        for (int i = 0; i < candidat.Length; i++) candidat[i] = Decide(intentions[i]) && deplacements[i] != null;
        Choisir(etat, photo, intentions, candidat, frappe);
    }

    private void Choisir(EtatDuMatch etat, PhotoDeLInstant photo, IReadOnlyList<Intention> intentions, bool[] candidat, Frappe frappe)
    {
        _frappeDuDisputeur = frappe.Pas;
        int choisi = ChoisirLeDisputeur(etat, photo, intentions, candidat, frappe);
        _disputeur = choisi < 0 ? null : etat.Joueurs[choisi];
    }

    /// <summary>
    /// R221, appelée par R57 à chaque pas où le ballon est libre : le rang du disputeur de la passe en cours, s'il peut
    /// encore être envoyé à ce pas (« candidat ») ; −1 sinon. Une frappe posée par une situation de test (aucun pas de
    /// frappe n'a été joué) : il est choisi ici, au premier appel.
    /// </summary>
    private int RangDuDisputeur(EtatDuMatch etat, PhotoDeLInstant photo, IReadOnlyList<Intention> intentions, bool[] candidat)
    {
        if (PasseDisputable() is not { } frappe) return -1;
        if (_frappeDuDisputeur != frappe.Pas) Choisir(etat, photo, intentions, candidat, frappe);
        int rang = RangDuDisputeurDansLEtat(etat);
        return rang >= 0 && candidat[rang] ? rang : -1;
    }

    /// <summary>Le rang du disputeur dans l'état ; −1 s'il n'y en a pas, ou s'il n'est plus sur le terrain (exclu, R211).</summary>
    private int RangDuDisputeurDansLEtat(EtatDuMatch etat)
    {
        if (_disputeur == null) return -1;
        for (int i = 0; i < etat.Joueurs.Count; i++)
            if (ReferenceEquals(etat.Joueurs[i], _disputeur)) return i;
        return -1;
    }

    /// <summary>
    /// R221, 1, le choix, sur la photo du pas : rien si le visé est à plus de « reception_surface.portee » de la surface de
    /// l'équipe qui défend. Sinon, parmi les joueurs de champ de cette équipe que R57 peut envoyer, à
    /// « reception_surface.distance_defenseur » ou moins du visé : le plus proche de ceux qui le gardent (R220) ; à défaut
    /// le plus proche. La photo suit les numéros croissants : « &lt; » garde le plus petit numéro à distance égale.
    /// </summary>
    private int ChoisirLeDisputeur(EtatDuMatch etat, PhotoDeLInstant photo, IReadOnlyList<Intention> intentions, bool[] candidat, Frappe frappe)
    {
        JoueurSurLeTerrain vise = frappe.Vise!;
        JoueurVu x = photo.Joueurs[RangDe(etat, vise)];
        string equipe = Autre(frappe.Passeur.Equipe);
        // La place du visé dans le repère de l'équipe qui défend (son but en (0 ; 0)) ; seule la grandeur de v compte.
        if (SurfaceDeReparation.Distance(U(etat, equipe, x.X), x.Y) > _receptionPortee) return -1;
        int garde = -1, proche = -1;
        double distanceDuGarde = double.PositiveInfinity, distanceDuProche = double.PositiveInfinity;
        for (int i = 0; i < photo.Joueurs.Count; i++)
        {
            JoueurVu j = photo.Joueurs[i];
            if (!candidat[i] || j.EstGardien || j.Equipe != equipe) continue;
            double d = Distance(j.X, j.Y, x.X, x.Y);
            if (d > _receptionDistanceDefenseur) continue;
            if (d < distanceDuProche) { proche = i; distanceDuProche = d; }
            if (intentions[i].Deplacement.Garde == vise.Numero && d < distanceDuGarde) { garde = i; distanceDuGarde = d; }
        }
        return garde >= 0 ? garde : proche;
    }

    /// <summary>
    /// R221, 5 : la chance de rater de plus, C, du visé (rang « rangDuVise ») qui touche le ballon ; rien si la règle ne
    /// joue pas, s'il n'y a pas de disputeur, ou s'il est à plus de « tacle.distance » du visé (places d'après l'opération 4).
    /// </summary>
    private double? ChanceDeLaDispute(EtatDuMatch etat, PhotoDeLInstant photo, int rangDuVise)
    {
        if (_disputeur is not { } d || !EstLeDisputeur(etat, d)) return null;
        int rang = RangDuDisputeurDansLEtat(etat);
        if (rang < 0) return null;
        JoueurSurLeTerrain x = etat.Joueurs[rangDuVise];
        if (Distance(d.X, d.Y, x.X, x.Y) > _tacleDistance) return null;
        return _receptionPartDuel * _chanceDuDuel.Estimer(photo, photo.Joueurs[rangDuVise], photo.Joueurs[rang]).ChanceDuDefenseur;
    }

    /// <summary>
    /// R221, 5, la formule : q' = min(1 − probabilite_min, 1 − (1 − q) × (1 − C)). La cause devient « dispute » si C dépasse
    /// la part du geste et la surprise ; sinon elle reste celle de R59.
    /// </summary>
    public ChanceDeRater AvecLaDispute(ChanceDeRater chance, double dispute)
    {
        double q = PlusPetit(1.0 - _probabiliteMin, 1.0 - (1.0 - chance.Q) * (1.0 - dispute));
        return chance with { Q = q, Cause = dispute > chance.QGeste && dispute > chance.Surprise ? CauseDispute : chance.Cause };
    }
}
