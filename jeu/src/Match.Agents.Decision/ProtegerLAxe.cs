using Jeu.Match.Agents.Etat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// PROTÉGER L'AXE ET LE BUT (spécification, section J, R97 à R101, 2026-12-13, avec les décisions des tours 2 et 3
/// et les précisions de relecture). Quand le ballon est près du but de l'équipe SANS ballon, elle met des joueurs
/// entre le ballon et le but :
///
/// - R97 : la « zone de danger ». Le ballon est à « axe.distance_danger » ou moins du centre du but de l'équipe.
///   Deux parts : g (0 à l'entrée, 1 quand le ballon est à 16,5 m ou moins) pour R99 ; h (0 à l'entrée, 1 quand le
///   ballon est entré de « axe.marge_entree ») pour R98, R100 et R101, dont la cible vaut C0 + h × (C1 − C0).
/// - R98 : le défenseur désigné (R75, inchangée) « cadre » côté but, un peu à l'intérieur : sur le segment qui va
///   du porteur au point Gi de sa ligne de but, décalé vers le poteau opposé (« axe.part_interieur »).
/// - R99 : chaque joueur de champ resserre son v autour de la droite ballon – centre du but
///   (« axe.part_resserrement » × g). Fait partie du placement : aucun motif propre.
/// - R100 : les fermeurs. Les « axe.nombre_fermeurs » joueurs les plus proches d'une ligne de tir (à
///   « axe.rayon_fermeture » ou moins) s'y placent, sans reculer de plus de « axe.recul_max » ; deux fermeurs
///   prennent chacun une moitié du but. Motif « fermeture_axe ».
/// - R101 : le couvreur. Le partenaire le plus proche du point K, derrière le défenseur désigné sur la ligne
///   ballon – centre du but, s'y place en entier. Remplace R79 dans la zone. Motif « couverture ».
///
/// ORDRE dans la zone (complète R29) : R21, R23, R24, R99, R77, R78, R101, R100, puis R75 avec la cible de R98.
///
/// MÉMOIRE : aucune. Tout se recalcule à chaque pas sur la photo ; ni les fermeurs ni le couvreur ne sont gardés.
/// Au changement de possession, l'équipe n'est plus « sans ballon » : les règles cessent seules.
/// LE HASARD : aucun tirage.
/// BALLON MORT (tour 2) : la zone se teste depuis le lieu de la remise ; R99 et R100 jouent, R98 et R101 non
/// (pas de porteur). Jamais à la mise en place.
///
/// CE QUE CES RÈGLES NE LISENT PAS : aucun réglage tactique, aucun attribut. C'est un comportement de base, le même
/// pour les deux équipes (point 53 de la spécification) : aucun curseur de l'éditeur ne le change.
///
/// RETOUCHE DU 2026-12-14 (point d'arrêt de l'axe ; le constat : un central sort, l'autre couvre, le second
/// attaquant reste seul). Tout ce qui suit s'éteint d'un bloc par <see cref="SansLaRetoucheDu14"/> (« le moteur du 13 ») :
/// - R101, les PRENEURS : chaque attaquant de la zone, autre que le porteur, est gardé par le défenseur dont la
///   position visée (après R77, avant R78) est la plus proche, à « marquage.rayon » au plus. Le preneur le serre de
///   plus près (kz = k + g × « axe.part_prise » × (1 − k)) et n'est plus ni couvreur ni fermeur : marquer avant de couvrir.
/// - R101, le couvreur se choisit parmi les joueurs libres (ni désigné ni preneur) ; sans joueur libre, personne ne couvre.
/// - R99, la ligne ne reste pas plus haut que le ballon : uL = uM − h × (uM − min(uM ; max(uB ; 5,5))).
/// - R100 : la condition « uT &lt; uB » est retirée ; F est pris à « defense.distance_cadrage » ou plus du ballon ; le
///   recul q se mesure depuis la ligne (uMin = min(uT ; uL) − « axe.recul_max »).
/// - R97, l'allure : preneur, couvreur, fermeur et membre de la ligne qui redescend courent (a = aR28 + h × (1 − aR28)) ;
///   pas pendant un ballon mort.
/// Rôles, dans l'ordre : défenseur désigné, preneur, couvreur, fermeur ; un joueur a au plus un rôle, sans mémoire.
/// ORDRE dans la zone depuis le 14 : R21, R23, R24, R99, R77 (avec uL), R78, preneurs, couvreur, R100, R75 avec R98, allure.
/// Quel réglage tactique y garde son effet : « serrage_marquage » (par k, dans la cible du preneur) et
/// « rigueur_replacement » (pour les joueurs sans rôle) ; « bloc.hauteur_ligne » cède quand le ballon est sous la ligne.
///
/// POUR L'ÉTEINDRE : « axe.distance_danger » à 0 dans le fichier de réglages (ou dans la clé « reglages » d'une
/// situation : S50, variante « sans-axe »), ou <see cref="SansProtectionDeLAxe"/> pour les tests.
///
/// LOT 14 (2026-12-22, R198, éteinte dans le jeu ; specs/moteur-de-match/14-lot-fermer-le-tireur.md) : pendant une passe au
/// sol attendue de l'autre équipe qui arrive à « axe.distance_danger » ou moins du but, <see cref="Zone"/> lit le point
/// d'arrivée W au lieu du ballon en vol (la zone, g, h, dB, donc R99, le point K de R101, le segment de R100 et le plancher
/// de la ligne) ; tous ceux qui l'appellent suivent, aucun ne choisit sa lecture. Le receveur n'est plus à prendre si un
/// désigné sort sur lui. Passe coupée, déviée ou contrôlée : on relit le ballon au pas suivant. La lecture est dans Lot14.cs
/// (ArriveeLue). Interrupteur : « defense_lit_l_arrivee » (situations), option « --avec-lot-14 ». Éteinte : le ballon.
/// </summary>
public sealed partial class DecisionDesJoueurs
{
    public const string MotifFermetureDeLAxe = "fermeture_axe";

    /// <summary>La profondeur de la surface de réparation : une constante du terrain, pas un réglage (R97).</summary>
    public const double ProfondeurDeLaSurface = 16.5;

    /// <summary>
    /// Tests seulement (non-régression de la tâche « protéger l'axe ») : vrai, R97 à R101 ne jouent pas, comme avant
    /// la tâche, sans toucher au fichier de réglages. Le jeu ne le règle jamais ; seul le moteur le règle, à la
    /// demande d'un test (MoteurAgents.SansProtectionDeLAxe).
    /// </summary>
    public bool SansProtectionDeLAxe { get; init; }

    /// <summary>
    /// Tests et situations « sans-prise » seulement (retouche du 2026-12-14, précision 9) : vrai, tout ce qui est daté
    /// du 14 est éteint (preneurs, uL, allure, plancher de F, q mesuré depuis la ligne) et la condition « uT &lt; uB »
    /// est remise : c'est le moteur du 13, à l'empreinte près. Jamais une option du jeu.
    /// </summary>
    public bool SansLaRetoucheDu14 { get; init; }

    /// <summary>La profondeur de la surface de but : une constante du terrain, pas un réglage (R99, retouche du 14 : le plancher de la ligne).</summary>
    public const double ProfondeurDeLaSurfaceDeBut = 5.5;

    /// <summary>Le rôle d'un joueur en zone de danger à ce pas (R97, retouche du 14), hors défenseur désigné. Recalculé à chaque pas.</summary>
    private enum RoleEnZone : byte { Aucun, Preneur, Couvreur, Fermeur }

    /// <summary>
    /// R99, retouche du 14 : le u visé de la ligne défensive, uL = uM − h × (uM − min(uM ; max(uB ; 5,5))). Ballon plus
    /// haut que la ligne : uM tel quel, au bit près (la différence est nulle).
    /// </summary>
    private static double UDeLaLigne(double uMeneur, ZoneDeDanger zone)
    {
        double bas = zone.Ub > ProfondeurDeLaSurfaceDeBut ? zone.Ub : ProfondeurDeLaSurfaceDeBut;
        double vise = uMeneur < bas ? uMeneur : bas;
        return uMeneur - zone.H * (uMeneur - vise);
    }

    /// <summary>
    /// R101, retouche du 14 : les preneurs. « À garder » : tout adversaire de champ, autre que le porteur (lu comme en
    /// R78 : celui qui tient le ballon), dont la position réelle est à « axe.distance_danger » ou moins du centre du but
    /// défendu ; pris du plus proche de ce centre au plus éloigné (à égalité, le plus petit numéro). Son preneur : le
    /// joueur qui peut être désigné (il décide, R57 ne l'envoie pas au ballon, non éliminé), autre que le défenseur
    /// désigné, pas déjà preneur, dont la position visée d'avant R78 (U0 ; V0) est la plus proche de lui, à
    /// « marquage.rayon » au plus (à égalité, le plus petit numéro). Sa cible : (U0 ; V0) + kz × (M − (U0 ; V0)), M étant
    /// le point de marquage de R78 ; pour un membre de la ligne, seul v change. Elle REMPLACE celle de R78.
    /// Joue aussi pendant un ballon mort (comme R99 et R100). Aucune mémoire, aucun tirage.
    /// </summary>
    private void Prendre(List<CibleEnCours> enCours, PhotoDeLInstant photo, Equipe e, int sens, ZoneDeDanger zone, long pasJoue, DefenseDuPas? bilan = null)
    {
        // Les attaquants à garder, rangés par distance au centre du but (0 ; 0). La photo suit les numéros croissants :
        // une insertion qui ne dépasse que les distances strictement plus grandes garde le plus petit numéro à égalité.
        var aGarder = new List<(double D, double U, double V, int Numero)>();
        // R198, 4 (lot 14, éteinte dans le jeu) : le receveur d'une passe dont on lit l'arrivée n'est plus à garder si un désigné sort sur lui.
        int? dejaPris = _lot14.DefenseQuiLitLArrivee ? ReceveurDejaPris(photo, e) : null;
        for (int i = 0; i < photo.Joueurs.Count; i++)
        {
            JoueurVu a = photo.Joueurs[i];
            if (a.Equipe == e.Nom || a.EstGardien || photo.EstPorteur(a)) continue;
            if (a.Numero == dejaPris) continue;
            // R220 (lot 19, éteinte dans le jeu) : l'attaquant qui a déjà son garde serré n'est plus à prendre.
            if (Lot19.GardeSerree && EstGardeDePres(enCours, a.Numero)) continue;
            double au = U(sens, a.X), av = V(sens, a.Y);
            double d = Distance(au, av, 0.0, 0.0);
            if (d > _axe.DistanceDanger) continue;
            int rang = aGarder.Count;
            while (rang > 0 && aGarder[rang - 1].D > d) rang--;
            aGarder.Insert(rang, (d, au, av, a.Numero));
        }
        // Chantier 4, compteur (c), hors journal : les attaquants à garder vus à ce pas.
        if (bilan != null) bilan.Vues = aGarder.Count;

        foreach ((double _, double xu, double xv, int garde) in aGarder)
        {
            int preneur = -1;
            double plusPetite = double.PositiveInfinity;
            for (int n = 0; n < enCours.Count; n++)
            {
                CibleEnCours c = enCours[n];
                if (c.Role != RoleEnZone.Aucun || EstLeDefenseurDesigne(c.Joueur) || !PeutEtreDesigne(c.Joueur, pasJoue)) continue;
                double d = Distance(c.U0, c.V0, xu, xv);
                if (d <= _d.MarquageRayon && d < plusPetite) { plusPetite = d; preneur = n; }
            }
            if (preneur < 0)
            {
                if (bilan != null) bilan.SansPreneur++;
                continue;
            }
            bilan?.Preneurs.Add((garde, enCours[preneur].Joueur.Numero));

            CibleEnCours p = enCours[preneur];
            double k = _d.MarquagePartBase * (1.0 + TactiqueDeLEquipe.S(e.Tactique.Curseur(p.Joueur.Emplacement!.Value, TactiqueDeLEquipe.RoleDefense, CurseurSerrageMarquage)));
            double kz = k + zone.G * _axe.PartPrise * (1.0 - k);
            // M : comme en R78, à « marquage.distance » de X vers le centre du but ; ce centre si X en est plus près.
            (double mu, double mv) = PointDeMarquage(xu, xv);
            double nu = p.MembreDeLaLigne ? p.U0 : p.U0 + kz * (mu - p.U0);
            double nv = p.V0 + kz * (mv - p.V0);
            // Le motif : « marquage » si sa cible a bougé depuis (U0 ; V0) ; sinon celui d'avant R78.
            enCours[preneur] = p with { U = nu, V = nv, Motif = nu != p.U0 || nv != p.V0 ? MotifMarquage : p.Motif0, Role = RoleEnZone.Preneur, Garde = garde };
        }
    }

    /// <summary>
    /// R97, pour une équipe à un pas : est-elle en zone de danger, avec quelles parts g et h. (Ub ; Vb) : le ballon B
    /// dans le repère de l'équipe ; DB : sa distance au centre de son but.
    /// </summary>
    private readonly record struct ZoneDeDanger(bool EnZone, double G, double H, double Ub, double Vb, double DB);

    private static readonly ZoneDeDanger HorsDeLaZone = new(false, 0.0, 0.0, 0.0, 0.0, 0.0);

    /// <summary>
    /// R97 : la zone de danger de l'équipe qui attaque dans le sens « sens », si elle est sans ballon. B est la
    /// position au sol du ballon, qu'il soit tenu ou libre ; pendant un ballon mort, le lieu de la remise (R66). Un
    /// ballon mort sans remise attendue (fin de période) n'a pas de lieu : pas de zone.
    /// </summary>
    private ZoneDeDanger Zone(PhotoDeLInstant photo, int sens)
    {
        if (SansProtectionDeLAxe || _axe.DistanceDanger <= 0.0) return HorsDeLaZone;
        if (photo.Ballon.Etat == BallonSurLeTerrain.Absent) return HorsDeLaZone;
        if (photo.Ballon.Etat == BallonSurLeTerrain.Mort && photo.RemiseAttendue == null) return HorsDeLaZone;
        (double bx, double by) = BallonLu(photo);
        // R198 (lot 14, éteinte dans le jeu) : pendant une passe attendue qui arrive à « axe.distance_danger » ou moins du
        // but, B est le point d'arrivée W. Tous ceux qui appellent Zone() suivent. Éteinte : la position du ballon.
        if (_lot14.DefenseQuiLitLArrivee && ArriveeLue(photo, EquipeDeSens(photo, sens)) is PasseAttendue arrivee) (bx, by) = (arrivee.Wx, arrivee.Wy);
        double ub = U(sens, bx), vb = V(sens, by);
        double dB = Distance(ub, vb, 0.0, 0.0);
        if (dB > _axe.DistanceDanger) return HorsDeLaZone;
        double g = _axe.DistanceDanger <= ProfondeurDeLaSurface
            ? 1.0
            : Maths.Borner((_axe.DistanceDanger - dB) / (_axe.DistanceDanger - ProfondeurDeLaSurface), 0.0, 1.0);
        double h = _axe.MargeEntree <= 0.0 ? 1.0 : Maths.Borner((_axe.DistanceDanger - dB) / _axe.MargeEntree, 0.0, 1.0);
        return new ZoneDeDanger(true, g, h, ub, vb, dB);
    }

    /// <summary>
    /// R99 : le v de chaque emplacement de champ se rapproche de la droite ballon – centre du but, au même u (celui
    /// d'après R23 et R24). Le u ne change pas. Un joueur plus haut que le ballon se resserre autour du v du ballon.
    /// </summary>
    private void Resserrer(double[] u, double[] v, ZoneDeDanger zone)
    {
        double garde = 1.0 - _axe.PartResserrement * zone.G;
        for (int k = TactiqueDeLEquipe.PremierEmplacementDeChamp; k <= TactiqueDeLEquipe.DernierEmplacement; k++)
        {
            double vLigne = zone.Ub == 0.0 ? zone.Vb : zone.Vb * Maths.Borner(u[k] / zone.Ub, 0.0, 1.0);
            v[k] = vLigne + (v[k] - vLigne) * garde;
        }
    }

    /// <summary>
    /// R98 : le point où le défenseur désigné cadre en zone de danger, dans le repère du terrain. Le point à
    /// « defense.distance_cadrage » du porteur, sur le segment porteur – Gi ; Gi lui-même si le porteur en est plus
    /// près. Gi = (0 ; −borner(vp, −3,66, +3,66) × « axe.part_interieur ») dans le repère du défenseur : face au
    /// but, le centre ; porteur excentré, un point du côté du poteau opposé.
    /// </summary>
    private (double X, double Y) CadrageInterieur(PhotoDeLInstant photo, JoueurVu defenseur, JoueurVu porteur, double? distance = null)
    {
        // R152 (chantier 4) : « distance » remplace « defense.distance_cadrage » (le point à « tacle.distance ») ; sans elle, R98 telle quelle.
        double dc = distance ?? _d.DistanceCadrage;
        int sens = photo.SensDe(defenseur.Equipe);
        double pu = U(sens, porteur.X), pv = V(sens, porteur.Y);
        double giV = -Maths.Borner(pv, -DemiLargeurDuBut, DemiLargeurDuBut) * _axe.PartInterieur;
        double d = Distance(pu, pv, 0.0, giV);
        if (d <= dc) return (X(sens, 0.0), Y(sens, giV));
        return (X(sens, pu - pu * dc / d), Y(sens, pv + (giV - pv) * dc / d));
    }

    /// <summary>
    /// R101 : le couvreur. K : le point du segment [B, centre du but] à la distance dK de B, dK étant le plus petit de
    /// « defense.distance_cadrage » + « axe.distance_couverture » et de (« defense.distance_cadrage » + dB) / 2 ; le
    /// centre du but si dK dépasse dB. Le couvreur : le partenaire de champ qui décide, que R57 n'envoie pas au ballon,
    /// non éliminé, autre que le défenseur désigné, dont la position visée (après R78) est la plus proche de K ; à
    /// égalité, le plus petit numéro. Sa cible : C0 + h × (K − C0), C0 étant ce que R79 lui donnerait ; K en entier
    /// quand h = 1, en u comme en v, même pour un membre de la ligne. Rend son rang dans « enCours », ou −1.
    /// Retouche du 14 : le couvreur est pris parmi les joueurs LIBRES (pas un preneur) ; s'il n'en reste aucun, personne
    /// ne couvre.
    /// R112 (tâche 2.4) : « duel », le joueur envoyé au ballon disputé, tient lieu de défenseur désigné ; B est alors son
    /// point d'accès A (dans le repère de l'équipe, « sens ») et « defense.distance_cadrage » vaut 0 : dK = min(« axe.
    /// distance_couverture », dA / 2). Le défenseur désigné, s'il en existe un, reste exclu. Sans « duel », R101 telle
    /// qu'avant, au bit près (mêmes opérations sur les mêmes nombres).
    /// </summary>
    private int CouvrirSurLaLigne(List<CibleEnCours> enCours, ZoneDeDanger zone, long pasJoue, EnvoyeVu? duel = null, int sens = 1)
    {
        int designe = RangDuCouvert(enCours, duel);
        if (designe < 0) return -1;

        double cadrage = _d.DistanceCadrage, bu = zone.Ub, bv = zone.Vb, dB = zone.DB;
        if (duel != null)
        {
            cadrage = 0.0;
            bu = U(sens, duel.X);
            bv = V(sens, duel.Y);
            dB = Distance(bu, bv, 0.0, 0.0);
        }
        double dK = cadrage + _axe.DistanceCouverture;
        double moitie = (cadrage + dB) / 2.0;
        if (moitie < dK) dK = moitie;
        double ku = 0.0, kv = 0.0;
        if (dB > dK)
        {
            ku = bu - bu * dK / dB;
            kv = bv - bv * dK / dB;
        }

        int couvreur = -1;
        double plusPetite = double.PositiveInfinity;
        // Les cibles en cours suivent l'ordre de la photo, numéros croissants : « < » garde le plus petit à égalité.
        for (int n = 0; n < enCours.Count; n++)
        {
            // Retouche du 14 : un preneur ne couvre pas (son rôle est « Aucun » pour tous quand la retouche est éteinte).
            if (n == designe || enCours[n].Role != RoleEnZone.Aucun || !PeutEtreDesigne(enCours[n].Joueur, pasJoue)) continue;
            if (duel != null && EstLeDefenseurDesigne(enCours[n].Joueur)) continue;
            // R153 (chantier 4, éteinte dans le jeu ; pas pendant un duel, R112) : le premier arrivé, par la durée de course
            // depuis sa place réelle, à la place du joueur dont la place visée est la plus proche de K.
            double d = DefenseCollective.CouvreurPremierArrive && duel == null
                ? DureeJusquA(enCours[n].Joueur, sens, ku, kv)
                : Distance(enCours[n].U, enCours[n].V, ku, kv);
            if (d < plusPetite) { plusPetite = d; couvreur = n; }
        }
        if (couvreur < 0) return -1;

        CibleEnCours p = enCours[couvreur];
        double nu = ku, nv = kv;
        if (zone.H < 1.0)
        {
            // Bande d'entrée (tour 2) : C0 est la cible de R79 appliquée à lui, ligne défensive comprise.
            double t0u = enCours[designe].U0, t0v = enCours[designe].V0;
            double c0u = p.MembreDeLaLigne ? p.U : p.U + _d.PartCouverture * (t0u - p.U);
            double c0v = p.V + _d.PartCouverture * (t0v - p.V);
            nu = c0u + zone.H * (ku - c0u);
            nv = c0v + zone.H * (kv - c0v);
        }
        enCours[couvreur] = p with { U = nu, V = nv, Motif = nu != p.U || nv != p.V ? MotifCouverture : p.Motif, Role = RoleEnZone.Couvreur };
        return couvreur;
    }

    /// <summary>Un candidat de R100 : son rang dans « enCours », le point F, son écart, le v de G*, la part q, et son vT avant bornage.</summary>
    private record struct Fermeur(int Rang, double Fu, double Fv, double Ecart, double VDeG, double Q, double VVise);

    /// <summary>
    /// R100 pour une position visée T : G* = (0 ; vG), F le point du segment [B, G*] le plus proche de T, l'écart de T
    /// à F, et q, la part du trajet permise par « axe.recul_max ».
    /// Moteur du 13 : F sans plancher ; q = 1 si aller en F ne fait pas reculer de plus que la limite (ou fait monter),
    /// sinon limite / recul (le recul est alors strictement positif).
    /// Retouche du 14 : F est pris parmi les points à « defense.distance_cadrage » ou plus de B (G* si le segment est
    /// plus court) ; le recul se mesure depuis la ligne : pour un joueur visé plus haut que uL, uMin = uL − limite,
    /// q = 1 si uF ≥ uMin, sinon (uT − uMin) / (uT − uF) (uF &lt; uMin ≤ uL &lt; uT : jamais de division par zéro). Sans
    /// ligne, ou visé à sa hauteur ou plus bas, c'est la formule du 13, gardée telle quelle (aucun arrondi nouveau).
    /// </summary>
    private Fermeur LigneDeTir(int rang, double tu, double tv, double vDeG, double vVise, ZoneDeDanger zone, double? uLigne)
    {
        double du = -zone.Ub, dv = vDeG - zone.Vb;
        double carre = du * du + dv * dv;
        double bas = 0.0;
        bool segmentCourt = false;
        if (!SansLaRetoucheDu14 && _d.DistanceCadrage > 0.0)
        {
            double longueur = Maths.Racine(carre);
            if (longueur <= _d.DistanceCadrage) segmentCourt = true;
            else bas = _d.DistanceCadrage / longueur;
        }
        double fu = 0.0, fv = vDeG;
        if (!segmentCourt)
        {
            double t = carre > 0.0 ? Maths.Borner(((tu - zone.Ub) * du + (tv - zone.Vb) * dv) / carre, bas, 1.0) : 0.0;
            fu = zone.Ub + t * du;
            fv = zone.Vb + t * dv;
        }
        double q;
        if (!SansLaRetoucheDu14 && uLigne is double uL && tu > uL)
        {
            double uMin = uL - _axe.ReculMax;
            q = fu >= uMin ? 1.0 : (tu - uMin) / (tu - fu);
        }
        else
        {
            double recul = tu - fu;
            q = recul <= _axe.ReculMax ? 1.0 : _axe.ReculMax / recul;
        }
        return new Fermeur(rang, fu, fv, Distance(tu, tv, fu, fv), vDeG, q, vVise);
    }

    /// <summary>
    /// R100 : les fermeurs. Candidats : les joueurs de champ qui décident, autres que le défenseur désigné et le
    /// couvreur, que R57 n'envoie pas au ballon, non éliminés, dont la position visée T (après R99, R77, R78) est plus
    /// près de leur ligne de but que le ballon. Sont fermeurs les « axe.nombre_fermeurs » candidats de plus petit
    /// écart, parmi ceux dont l'écart est au plus « axe.rayon_fermeture » ; à égalité, le plus petit numéro. Si les
    /// deux premiers visent la même moitié du but, le second prend la borne de l'autre moitié (son écart n'est pas
    /// testé une seconde fois). Cible : T + h × q × (F − T), en u comme en v, même pour un membre de la ligne.
    /// Retouche du 14 : les preneurs ne sont pas candidats ; la condition « plus près de sa ligne de but que le ballon »
    /// est retirée : un joueur visé à hauteur du ballon ou plus haut ferme la moitié du but de son côté du ballon
    /// (vT = ±3,66, ou 0 à v égal). « uLigne » : le u visé de la ligne (R99), ou rien sans meneur.
    /// </summary>
    private void FermerLAxe(List<CibleEnCours> enCours, ZoneDeDanger zone, int couvreur, long pasJoue, double? uLigne)
    {
        // À h = 0 (le ballon juste sur le bord de la zone), personne ne bouge : rien à choisir.
        if (_axe.NombreFermeurs == 0 || zone.H <= 0.0) return;
        double borne = DemiLargeurDuBut * _axe.PartCone;
        var candidats = new List<Fermeur>(enCours.Count);
        for (int n = 0; n < enCours.Count; n++)
        {
            CibleEnCours c = enCours[n];
            if (n == couvreur || c.Role != RoleEnZone.Aucun || EstLeDefenseurDesigne(c.Joueur) || !PeutEtreDesigne(c.Joueur, pasJoue)) continue;
            bool plusBas = c.U < zone.Ub;
            if (SansLaRetoucheDu14 && !plusBas) continue;
            // L'endroit de sa ligne de but que le ballon viserait en passant par lui ; visé à hauteur du ballon ou plus
            // haut (retouche du 14), le poteau de son côté du ballon.
            double vVise = plusBas ? zone.Vb + (c.V - zone.Vb) * zone.Ub / (zone.Ub - c.U)
                : c.V > zone.Vb ? DemiLargeurDuBut : c.V < zone.Vb ? -DemiLargeurDuBut : 0.0;
            Fermeur f = LigneDeTir(n, c.U, c.V, Maths.Borner(vVise, -borne, borne), vVise, zone, uLigne);
            if (f.Ecart <= _axe.RayonFermeture) candidats.Add(f);
        }

        var retenus = new List<Fermeur>(_axe.NombreFermeurs);
        while (retenus.Count < _axe.NombreFermeurs && candidats.Count > 0)
        {
            // Les candidats sont rangés par numéro croissant : « < » garde le plus petit numéro à égalité.
            int meilleur = 0;
            for (int n = 1; n < candidats.Count; n++)
                if (candidats[n].Ecart < candidats[meilleur].Ecart) meilleur = n;
            retenus.Add(candidats[meilleur]);
            candidats.RemoveAt(meilleur);
        }

        // Deux fermeurs, deux moitiés du but (tour 2) : au-delà de deux, les suivants gardent leur G* (limite connue).
        if (retenus.Count >= 2)
        {
            double v1 = retenus[0].VDeG, v2 = retenus[1].VDeG;
            if (v1 * v2 > 0.0 || (v1 == 0.0 && v2 == 0.0))
            {
                Fermeur second = retenus[1];
                // vG*1 nul : la borne du côté d'où vient le second (signe de son vT avant bornage ; nul, la borne négative).
                double autre = v1 > 0.0 ? -borne : v1 < 0.0 ? borne : second.VVise > 0.0 ? borne : -borne;
                CibleEnCours c = enCours[second.Rang];
                retenus[1] = LigneDeTir(second.Rang, c.U, c.V, autre, second.VVise, zone, uLigne);
            }
        }

        foreach (Fermeur f in retenus)
        {
            CibleEnCours c = enCours[f.Rang];
            double part = zone.H * f.Q;
            // F tel quel quand h = 1 et q = 1 : aucun arrondi de plus.
            double nu = part >= 1.0 ? f.Fu : c.U + part * (f.Fu - c.U);
            double nv = part >= 1.0 ? f.Fv : c.V + part * (f.Fv - c.V);
            // Le rôle compte pour l'allure (R97, retouche du 14), même si la cible n'a pas bougé ; le motif, lui, ne change que si elle a bougé.
            enCours[f.Rang] = c with { U = nu, V = nv, Motif = nu != c.U || nv != c.V ? MotifFermetureDeLAxe : c.Motif, Role = RoleEnZone.Fermeur };
        }
    }
}
