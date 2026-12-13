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
/// POUR L'ÉTEINDRE : « axe.distance_danger » à 0 dans le fichier de réglages (ou dans la clé « reglages » d'une
/// situation : S50, variante « sans-axe »), ou <see cref="SansProtectionDeLAxe"/> pour les tests.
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
    private (double X, double Y) CadrageInterieur(PhotoDeLInstant photo, JoueurVu defenseur, JoueurVu porteur)
    {
        int sens = photo.SensDe(defenseur.Equipe);
        double pu = U(sens, porteur.X), pv = V(sens, porteur.Y);
        double giV = -Maths.Borner(pv, -DemiLargeurDuBut, DemiLargeurDuBut) * _axe.PartInterieur;
        double d = Distance(pu, pv, 0.0, giV);
        if (d <= _d.DistanceCadrage) return (X(sens, 0.0), Y(sens, giV));
        return (X(sens, pu - pu * _d.DistanceCadrage / d), Y(sens, pv + (giV - pv) * _d.DistanceCadrage / d));
    }

    /// <summary>
    /// R101 : le couvreur. K : le point du segment [B, centre du but] à la distance dK de B, dK étant le plus petit de
    /// « defense.distance_cadrage » + « axe.distance_couverture » et de (« defense.distance_cadrage » + dB) / 2 ; le
    /// centre du but si dK dépasse dB. Le couvreur : le partenaire de champ qui décide, que R57 n'envoie pas au ballon,
    /// non éliminé, autre que le défenseur désigné, dont la position visée (après R78) est la plus proche de K ; à
    /// égalité, le plus petit numéro. Sa cible : C0 + h × (K − C0), C0 étant ce que R79 lui donnerait ; K en entier
    /// quand h = 1, en u comme en v, même pour un membre de la ligne. Rend son rang dans « enCours », ou −1.
    /// </summary>
    private int CouvrirSurLaLigne(List<CibleEnCours> enCours, ZoneDeDanger zone, long pasJoue)
    {
        int designe = -1;
        for (int n = 0; n < enCours.Count; n++)
            if (EstLeDefenseurDesigne(enCours[n].Joueur)) { designe = n; break; }
        if (designe < 0) return -1;

        double dK = _d.DistanceCadrage + _axe.DistanceCouverture;
        double moitie = (_d.DistanceCadrage + zone.DB) / 2.0;
        if (moitie < dK) dK = moitie;
        double ku = 0.0, kv = 0.0;
        if (zone.DB > dK)
        {
            ku = zone.Ub - zone.Ub * dK / zone.DB;
            kv = zone.Vb - zone.Vb * dK / zone.DB;
        }

        int couvreur = -1;
        double plusPetite = double.PositiveInfinity;
        // Les cibles en cours suivent l'ordre de la photo, numéros croissants : « < » garde le plus petit à égalité.
        for (int n = 0; n < enCours.Count; n++)
        {
            if (n == designe || !PeutEtreDesigne(enCours[n].Joueur, pasJoue)) continue;
            double d = Distance(enCours[n].U, enCours[n].V, ku, kv);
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
        if (nu != p.U || nv != p.V) enCours[couvreur] = p with { U = nu, V = nv, Motif = MotifCouverture };
        return couvreur;
    }

    /// <summary>Un candidat de R100 : son rang dans « enCours », le point F, son écart, le v de G*, la part q, et son vT avant bornage.</summary>
    private record struct Fermeur(int Rang, double Fu, double Fv, double Ecart, double VDeG, double Q, double VVise);

    /// <summary>
    /// R100 pour une position visée T (uT &lt; uB) : G* = (0 ; vG), F le point du segment [B, G*] le plus proche de T,
    /// l'écart de T à F, et q, la part du trajet permise par « axe.recul_max » (1 si aller en F ne fait pas reculer
    /// de plus que la limite, ou fait monter ; sinon limite / recul : le recul est alors strictement positif).
    /// </summary>
    private Fermeur LigneDeTir(int rang, double tu, double tv, double vDeG, double vVise, ZoneDeDanger zone)
    {
        double du = -zone.Ub, dv = vDeG - zone.Vb;
        double carre = du * du + dv * dv;
        double t = carre > 0.0 ? Maths.Borner(((tu - zone.Ub) * du + (tv - zone.Vb) * dv) / carre, 0.0, 1.0) : 0.0;
        double fu = zone.Ub + t * du, fv = zone.Vb + t * dv;
        double recul = tu - fu;
        double q = recul <= _axe.ReculMax ? 1.0 : _axe.ReculMax / recul;
        return new Fermeur(rang, fu, fv, Distance(tu, tv, fu, fv), vDeG, q, vVise);
    }

    /// <summary>
    /// R100 : les fermeurs. Candidats : les joueurs de champ qui décident, autres que le défenseur désigné et le
    /// couvreur, que R57 n'envoie pas au ballon, non éliminés, dont la position visée T (après R99, R77, R78) est plus
    /// près de leur ligne de but que le ballon. Sont fermeurs les « axe.nombre_fermeurs » candidats de plus petit
    /// écart, parmi ceux dont l'écart est au plus « axe.rayon_fermeture » ; à égalité, le plus petit numéro. Si les
    /// deux premiers visent la même moitié du but, le second prend la borne de l'autre moitié (son écart n'est pas
    /// testé une seconde fois). Cible : T + h × q × (F − T), en u comme en v, même pour un membre de la ligne.
    /// </summary>
    private void FermerLAxe(List<CibleEnCours> enCours, ZoneDeDanger zone, int couvreur, long pasJoue)
    {
        // À h = 0 (le ballon juste sur le bord de la zone), personne ne bouge : rien à choisir.
        if (_axe.NombreFermeurs == 0 || zone.H <= 0.0) return;
        double borne = DemiLargeurDuBut * _axe.PartCone;
        var candidats = new List<Fermeur>(enCours.Count);
        for (int n = 0; n < enCours.Count; n++)
        {
            CibleEnCours c = enCours[n];
            if (n == couvreur || EstLeDefenseurDesigne(c.Joueur) || !PeutEtreDesigne(c.Joueur, pasJoue) || !(c.U < zone.Ub)) continue;
            // L'endroit de sa ligne de but que le ballon viserait en passant par lui.
            double vVise = zone.Vb + (c.V - zone.Vb) * zone.Ub / (zone.Ub - c.U);
            Fermeur f = LigneDeTir(n, c.U, c.V, Maths.Borner(vVise, -borne, borne), vVise, zone);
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
                retenus[1] = LigneDeTir(second.Rang, c.U, c.V, autre, second.VVise, zone);
            }
        }

        foreach (Fermeur f in retenus)
        {
            CibleEnCours c = enCours[f.Rang];
            double part = zone.H * f.Q;
            // F tel quel quand h = 1 et q = 1 : aucun arrondi de plus.
            double nu = part >= 1.0 ? f.Fu : c.U + part * (f.Fu - c.U);
            double nv = part >= 1.0 ? f.Fv : c.V + part * (f.Fv - c.V);
            if (nu != c.U || nv != c.V) enCours[f.Rang] = c with { U = nu, V = nv, Motif = MotifFermetureDeLAxe };
        }
    }
}
