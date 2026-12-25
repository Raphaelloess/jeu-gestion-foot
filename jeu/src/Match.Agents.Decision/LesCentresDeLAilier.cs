using Jeu.Match.Agents.Etat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// LOT 22, « les centres de l'ailier » (R223, 2026-12-25 ; consigne du CTO, pas encore de fichier dans specs/). Éteinte dans
/// le jeu (<see cref="InterrupteursDuLot22"/>) : le moteur redonne alors ses empreintes d'avant, au bit près.
///
/// LE COMPORTEMENT REPRODUIT : le joueur de côté qui a le ballon dans le dernier tiers et un partenaire dans la surface
/// centre, à ras de terre ou en l'air. Un centre n'est pas une passe : il est envoyé dans une zone que l'attaquant et les
/// défenseurs attaquent ensemble, et il n'arrive qu'une fois sur quatre : 16,1 centres par équipe et par match (Wyscout,
/// recherche/statistiques/09-wyscout-ouvert-repartition-par-zone.md, fait 4), dont 24 à 29 % réussis (la consigne ; 23,6 %
/// et 28,9 % dans recherche/tactique/14-decision-de-centrer.md, faits 11 et 7). Dans la zone large du dernier tiers, 31 %
/// des possessions du porteur finissent par un centre (même fiche, fait 1, un club).
///
/// LE CONSTAT (mesure du 2026-12-25, graines 1 à 4, configuration de référence « candidate-plus2 » ; le programme est
/// specs/moteur-de-match/calculs/centres_de_l_ailier.py) : C'EST D'ABORD UN PROBLÈME DE COMPTAGE.
/// (a) Le joueur large envoie déjà le ballon dans la surface : 19,6 fois par équipe et par match (réel : 16), et 38 % de
///     ses possessions dans la zone finissent ainsi (réel : 31 %). Mais ce sont des « passes » (13,0 lobées, 6,5 au sol),
///     pas l'option « centre » : le journal ne compte que 0,1 centre.
/// (b) L'option « centre » (R177) est notée dans 565 décisions sur 1 257 et n'est la meilleure qu'une fois : pour le même
///     partenaire et la même réussite (0,58 contre 0,59), elle ne vaut que la remise de la tête (Q médian 0,037), quand la
///     passe lobée vaut ce que fera le receveur balle au pied (Q médian 0,128). La lobée est au-dessus 96 fois sur 100.
/// (c) Ces passes sont jouées comme des passes : le partenaire visé part au ballon sans attendre (R57), n'est jamais surpris
///     (R58) et contrôle sans manque de préparation (R59). Elles sont reçues 43 fois sur 100 [35 ; 50] : c'est trop.
/// (d) L'attente n'est pas en cause : le joueur large temporise à une décision sur deux, mais une possession dans la zone
///     dure 1,0 seconde en moyenne (3,1 décisions). Ni la présence d'un receveur : l'option est notée 93 fois sur 100
///     quand un partenaire est dans la surface.
/// (e) La distance à la ligne de but, elle, est en cause, et la règle ne la corrige pas : 96 % des décisions du joueur
///     large se prennent à plus de 16,5 m de la ligne de but, aucune à moins de 5,5 m (il ne déborde pas).
///
/// LA RÈGLE, pour le porteur de champ, dans le jeu (jamais sur une remise en jeu) :
/// 1. LE CENTREUR : il est sur l'aile, dans le dernier tiers (R146, 1 : à « centre.largeur_min » ou plus de l'axe, à un
///    tiers de la longueur ou moins de la ligne de but adverse).
/// 2. SON BALLON VERS LA SURFACE EST UN CENTRE : quand l'option qu'il retient (R49) est une passe, au sol ou lobée, dont le
///    point visé D est dans la surface de réparation adverse, le geste est CENTRER vers D, avec la trajectoire de l'option
///    (« sol » : un centre à ras de terre ; « lobee » : un centre aérien). Les notes, les tirages et le choix ne changent pas.
/// 3. PERSONNE N'EST DÉSIGNÉ : le geste ne porte pas de partenaire. La Physique joue donc ce ballon comme tout centre du
///    moteur : chacun, partenaire compris, attend sa réaction avant d'y courir (R57), peut être surpris (R58) et contrôle
///    avec son manque de préparation (R59) ; R126 (presser le receveur d'une passe) et R221 (disputer la réception d'une
///    passe) ne jouent pas, le jeu de tête (R85) oui. Le journal écrit une ligne « centre », avec sa trajectoire.
///
/// CE QUE LA RÈGLE NE CHANGE PAS : l'option « centre » de R43, R146 et R177 (elle reste notée, et lobée) ; les passes du
/// joueur large qui ne vont pas dans la surface ; les centres des coups de pied arrêtés (lot 15).
/// MÉMOIRE : aucune. LE HASARD : aucun tirage nouveau. RÉGLAGE : aucun (la zone est celle de R146, 1 ; la surface est une
/// donnée du terrain). CE QUE LA RÈGLE NE LIT PAS : aucun réglage tactique, aucun attribut.
///
/// UNE ÉCRITURE ESSAYÉE ET ABANDONNÉE (2026-12-25, graines 1 à 4 ; jeu/LISEZMOI.md, « Le lot 22 ») : le centre qui garde
/// son partenaire désigné (le même ballon qu'une passe, écrit « centre ») : 20,6 centres, reçus 43 fois sur 100 [36 ; 51],
/// comme avant ; sans partenaire désigné : 19,0 centres, reçus 24 fois sur 100 [18 ; 32].
///
/// LECTURES À VALIDER PAR RAPHAËL (la consigne ne les tranche pas) :
/// - « dans la surface » se lit sur le point visé D de la passe (la place du partenaire plus sa course, R37), comme R177 ;
/// - le centreur note encore ce ballon comme une passe (réussite médiane 0,59), alors qu'il n'arrive qu'une fois sur
///   quatre : il centre autant qu'un vrai joueur (31 %, fiche 14), mais il se trompe sur sa réussite. Corriger la note
///   demanderait de régler ensuite une préférence pour retrouver le nombre de centres ;
/// - aucune préférence « centrer plutôt qu'attendre » n'est ajoutée : le nombre de centres dépasse déjà le réel (19 pour
///   16) ;
/// - le gardien qui a le ballon ne centre pas ; une remise en jeu non plus (les corners et coups francs ont leurs règles).
/// </summary>
public sealed partial class DecisionDesJoueurs
{
    /// <summary>L'interrupteur du lot 22 (R223), tel que le moteur le règle. Éteint dans le jeu.</summary>
    public InterrupteursDuLot22 Lot22 { get; init; } = InterrupteursDuLot22.Eteints;

    /// <summary>Le paramètre « trajectoire » du geste CENTRER (R223, 2) : « sol » ou « lobee », comme celui de PASSER.</summary>
    public const string ParametreTrajectoire = "trajectoire";

    /// <summary>
    /// R223, 1 et 2, sans l'interrupteur : le porteur placé en (pu ; pv) est sur l'aile dans le dernier tiers, et le point
    /// (du ; dv) est dans la surface de réparation adverse (bords compris). Repère de l'équipe : son but en u = 0.
    /// </summary>
    public static bool CentreDeLAilier(double pu, double pv, double du, double dv, double longueur, double largeurMin) =>
        Maths.Absolu(pv) >= largeurMin && longueur - pu <= longueur / 3.0
        && du >= longueur - ModeleDuTir.ProfondeurDeLaSurface && du <= longueur && Maths.Absolu(dv) <= ModeleDuTir.DemiLargeurDeLaSurface;

    /// <summary>R223 joue pour la passe que le porteur de cette scène retient vers (du ; dv) : allumée, dans le jeu, joueur de champ, centreur, vers la surface.</summary>
    private bool EstUnCentreDeLAilier(Scene s, double du, double dv) =>
        Lot22.CentresDeLAilier && s.Remise == null && !s.Gardien && CentreDeLAilier(s.U, s.V, du, dv, _longueur, _p.CentreLargeurMin);

    /// <summary>R223, 2 et 3 : le geste CENTRER vers D, avec sa trajectoire, sans partenaire désigné.</summary>
    private Geste GesteDuCentreDeLAilier(Scene s, double du, double dv, bool lobee) =>
        new("CENTRER", Valeur.Objet(new[]
        {
            new Champ("point_vise", Point(X(s.Sens, du), Y(s.Sens, dv))),
            new Champ(ParametreTrajectoire, Valeur.De(lobee ? "lobee" : "sol")),
        }));
}
