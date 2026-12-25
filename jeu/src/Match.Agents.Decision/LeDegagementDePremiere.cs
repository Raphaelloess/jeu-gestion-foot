using Jeu.Match.Agents.Etat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// Lot 25, R227 « le dégagement de première » (2026-12-25), ÉTEINTE PAR DÉFAUT (<see cref="InterrupteursDuLot25"/>) :
/// éteinte, le moteur redonne ses empreintes d'avant, au bit près.
///
/// CE QUE LA RÈGLE REPRODUIT. Dans sa surface, un défenseur qui reçoit un centre ou un ballon en l'air avec un attaquant
/// sur lui ne le contrôle pas : il le frappe aussitôt, n'importe où hors du danger. Le ballon finit en touche, derrière sa
/// ligne de but (corner) ou loin devant. Sources : recherche/tactique/05-jeu-de-tete-tacle-compensation.md, H2 (« clear
/// back the way the ball came, or into space ») et H1 (le dégagement vise la hauteur, la largeur, la distance) ;
/// recherche/tactique/13-defenseur-dans-sa-surface.md, F1 (dans sa surface, le défenseur défend d'abord le but). Une équipe
/// obtient 4,7 à 5,4 corners par match (recherche/statistiques/05-reperes-fiche-d-arret.md). SANS SOURCE : la part des
/// corners qui naît d'un dégagement, et la distance à partir de laquelle un défenseur se sent pressé (point L25-1).
///
/// LE DIAGNOSTIC (jeu/LISEZMOI.md, « Le lot 23 » et « Le lot 25 ») : sur 152 centres du jeu, 57 (38 %) finissent dans les
/// pieds d'un défenseur, contrôle réussi ; il temporise ensuite « controle.delai » pas, puis choisit comme un meneur de jeu.
/// Une équipe obtient 0,1 à 0,25 corner par match.
///
/// LA RÈGLE, allumée. Au pas qui suit son contrôle (là où il temporiserait, R31), le joueur DÉGAGE si tout est vrai :
/// 1. il est joueur de champ, dans le jeu (pas une remise), dans SA surface de réparation (lignes comprises) ;
/// 2. le ballon qu'il vient de contrôler était, sur la photo d'avant, un centre adverse (au sol ou en l'air) ou un ballon
///    en l'air (hauteur plus grande que zéro), de quelque frappe qu'il vienne ;
/// 3. un adversaire de champ est à « premiere.distance_adversaire » ou moins de lui.
/// OÙ PART LE BALLON (aucun tirage ; la Physique fixe la longueur et l'erreur d'un dégagement, R53). Une frappe de première
/// ne tourne pas le ballon : il repart D'OÙ IL VIENT (H2) ou CONTINUE SA ROUTE, celle des deux directions qui s'éloigne le
/// plus de l'adversaire le plus proche (« into space ») ; à égalité, d'où il vient. Jamais vers son propre but : si la
/// direction retenue coupe sa ligne de but à la largeur de la surface de but ou moins de l'axe (9,16 m), il prend l'autre.
/// Ballon sans vitesse au sol sur la photo d'avant (tombé droit) : vers la touche la plus proche. Un centre venu de l'aile
/// repart donc vers sa touche, ou file derrière la ligne de but de l'autre côté (corner) ; un long ballon repart loin devant.
///
/// CE QUI NE CHANGE PAS : le contrôle lui-même (R58, R59 : la Physique ; il peut encore le rater), le jeu de tête (R110,
/// R224), le gardien, un défenseur seul (il contrôle et relance comme avant), le dégagement choisi sur sa note (R53).
///
/// À VALIDER PAR RAPHAËL (voir jeu/LISEZMOI.md, « Le lot 25 ») : « de première » est joué comme un contrôle suivi d'une
/// frappe au pas d'après (un dixième de seconde), parce que la Décision ne frappe qu'un ballon tenu ; le journal écrit donc
/// une ligne « controle » puis une ligne « degagement ».
/// </summary>
public sealed partial class DecisionDesJoueurs
{
    /// <summary>Les interrupteurs du lot 25, tels que le moteur les règle. Éteints dans le jeu.</summary>
    public InterrupteursDuLot25 Lot25 { get; init; } = InterrupteursDuLot25.Eteints;

    // R227 et R228 : les deux valeurs de donnees/reglages/agents.json, demandées règles allumées ou non.
    private double _premiereDistanceAdversaire, _tacleMesureSeuil;

    /// <summary>R227 : le ballon hors des pieds vu sur la dernière photo où il n'était pas tenu (le pas, sa hauteur, sa vitesse au sol, la frappe en cours). Mémoire propre à la Décision ; tenue seulement règle allumée.</summary>
    private (long Pas, double Hauteur, double Vx, double Vy, string? Genre, string? Equipe)? _ballonVuEnRoute;

    private void DemanderLesReglagesDuLot25(LecteurDeReglages reglages)
    {
        _premiereDistanceAdversaire = reglages.Demander("premiere.distance_adversaire");
        if (!(_premiereDistanceAdversaire >= 0.0))
            throw LecteurDeReglages.MauvaisReglage("premiere.distance_adversaire", "une distance en mètres, positive ou nulle : l'adversaire qui fait dégager de première un défenseur dans sa surface est à cette distance ou moins de lui (R227)");
        _tacleMesureSeuil = reglages.Demander("tacle_mesure.seuil");
        if (!(_tacleMesureSeuil >= 0.0 && _tacleMesureSeuil <= 1.0))
            throw LecteurDeReglages.MauvaisReglage("tacle_mesure.seuil", "une part de 0 à 1 : la chance de gagner le ballon à partir de laquelle le défenseur désigné tacle (R228)");
    }

    /// <summary>R227 : à chaque pas préparé, règle allumée, retient le ballon qui n'est pas tenu (en vol, au sol, libre).</summary>
    private void RetenirLeBallonEnRoute(PhotoDeLInstant photo)
    {
        if (!Lot25.DegagementDePremiere) return;
        BallonVu b = photo.Ballon;
        if (b.Etat != BallonSurLeTerrain.Libre) return;
        _ballonVuEnRoute = (photo.Pas, b.Hauteur, b.Vx, b.Vy, photo.Frappe?.Genre, photo.Frappe?.Equipe);
    }

    /// <summary>
    /// R227, 2, sans l'interrupteur : le ballon vu sur la photo d'avant le contrôle fait-il dégager de première ? Oui pour un
    /// centre adverse (« genre » : celui de la frappe en cours, « adverse » : frappée par l'autre équipe), oui pour tout
    /// ballon en l'air (hauteur plus grande que zéro).
    /// </summary>
    public static bool BallonADegagerDePremiere(string? genre, bool adverse, double hauteur) => genre == "centre" && adverse || hauteur > 0.0;

    /// <summary>
    /// R227, la direction, sans l'interrupteur, dans le repère de l'équipe du défenseur (son but en u = 0, v = 0 dans l'axe).
    /// (u ; v) : sa place. (wu ; wv) : la vitesse au sol du ballon avant le contrôle. (au ; av) : la place de l'adversaire le
    /// plus proche. Rend un vecteur de longueur 1 : d'où vient le ballon, ou sa route prolongée, la plus éloignée de
    /// l'adversaire (à égalité, d'où il vient) ; jamais vers sa surface de but ; ballon sans vitesse : la touche la plus proche.
    /// </summary>
    public static (double U, double V) DirectionDuDegagementDePremiere(double u, double v, double wu, double wv, double au, double av)
    {
        double w = Maths.Racine(wu * wu + wv * wv);
        // Ballon tombé droit : la touche la plus proche (dans l'axe : celle des v positifs).
        if (!(w > 0.0)) return (0.0, v < 0.0 ? -1.0 : 1.0);
        double retourU = -wu / w, retourV = -wv / w;
        double versU = au - u, versV = av - v;
        // « Dans l'espace » : l'adversaire est du côté d'où vient le ballon (produit positif), le ballon continue sa route ;
        // sinon, ou à égalité (produit nul), il repart d'où il vient.
        bool prolonge = retourU * versU + retourV * versV > 0.0;
        (double du, double dv) = prolonge ? (-retourU, -retourV) : (retourU, retourV);
        if (VersSaSurfaceDeBut(u, v, du, dv)) (du, dv) = (-du, -dv);
        return (du, dv);
    }

    /// <summary>R227 : la demi-droite partie de (u ; v) dans la direction (du ; dv) coupe-t-elle sa propre ligne de but (u = 0) à 9,16 m de l'axe ou moins (la largeur de la surface de but, une donnée du terrain) ?</summary>
    private static bool VersSaSurfaceDeBut(double u, double v, double du, double dv)
    {
        if (!(du < 0.0)) return false;
        double vAuBut = v + dv * (u / -du);
        return Maths.Absolu(vAuBut) <= DemiLargeurDeLaSurfaceDeBut;
    }

    /// <summary>
    /// R227 : le geste DEGAGER du porteur qui vient de contrôler, au pas qui suit son contrôle, ou rien (il temporise alors
    /// comme avant, R31). « attente » : les pas écoulés depuis l'obtention (1 au pas qui la suit).
    /// </summary>
    private Geste? DegagerDePremiere(Scene s, PhotoDeLInstant photo, long attente)
    {
        if (!Lot25.DegagementDePremiere || attente != 1 || s.Gardien || s.Remise != null) return null;
        // 1. Dans sa surface de réparation, lignes comprises.
        if (SurfaceDeReparation.Distance(s.U, s.V) > 0.0) return null;
        // 2. La photo d'avant le contrôle : le ballon y était un centre adverse, ou en l'air.
        if (_ballonVuEnRoute is not { } vu || vu.Pas != photo.Pas - 1) return null;
        if (!BallonADegagerDePremiere(vu.Genre, vu.Equipe != null && vu.Equipe != s.Porteur.Equipe, vu.Hauteur)) return null;
        // 3. L'adversaire de champ le plus proche, à « premiere.distance_adversaire » ou moins (à égalité, le premier de la photo).
        double plusPres = double.PositiveInfinity, au = 0.0, av = 0.0;
        foreach ((double u, double v, bool gardien) in s.Adversaires)
        {
            if (gardien) continue;
            double d = Distance(s.U, s.V, u, v);
            if (d < plusPres) { plusPres = d; au = u; av = v; }
        }
        if (!(plusPres <= _premiereDistanceAdversaire)) return null;
        (double du, double dv) = DirectionDuDegagementDePremiere(s.U, s.V, s.Sens * vu.Vx, -s.Sens * vu.Vy, au, av);
        return new Geste("DEGAGER", Valeur.Objet(new[] { new Champ("direction", Point(s.Sens * du, -s.Sens * dv)) }));
    }
}
