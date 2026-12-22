using Jeu.Noyau;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// Les règles du placement (spécification, section E : R20 à R28), une fonction par règle, sans état
/// et sans hasard. Tout est écrit dans le repère d'une équipe : u est la distance à sa propre ligne de
/// but, v la largeur, positive à sa droite. Les tableaux « u » et « v » sont rangés par emplacement
/// (cases 2 à 11 : les dix joueurs de champ ; les cases 0 et 1 ne servent pas).
///
/// LOT 12 (2026-12-22, R188 à R192, éteintes par défaut ; code dans Lot12.cs, appelé par DecisionDesJoueurs.Cibles) :
/// l'ordre des règles du placement pour l'équipe en possession devient R21, R25, R191 (décrocher ou prendre la
/// profondeur : u de la place), R192 (rentrer ou s'écarter : |v| de la place), R26, R179, R189 (arriver de la deuxième
/// ligne), R190 (se montrer entre les lignes), sinon R27 ; puis R28 et R188 (suivre l'action : l'allure). R189 et R190
/// lisent <see cref="Ouverture"/> (R27) pour choisir leur point. Les fonctions de ce fichier ne changent pas.
/// </summary>
public static class Placement
{
    /// <summary>R27 : huit candidats, tous les 45 degrés. Constantes fixes de la règle, pas des valeurs de réglage.</summary>
    public const int CandidatsDeDemarquage = 8;

    // ------------------------------------------------------------------ R20 : les zones

    /// <summary>R20 : la longueur d'une des quatre hauteurs (26,25 m sur le terrain entier).</summary>
    public static double LongueurDeHauteur(double longueur) => longueur / TactiqueDeLEquipe.Hauteurs;

    /// <summary>R20 : la largeur d'un des cinq couloirs (13,6 m sur le terrain entier).</summary>
    public static double LargeurDeCouloir(double largeur) => largeur / TactiqueDeLEquipe.Couloirs;

    /// <summary>R20 : le u du centre de la hauteur h (1 à 4) : 13,125 + 26,25 × (h − 1).</summary>
    public static double CentreDeHauteur(int h, double longueur) =>
        LongueurDeHauteur(longueur) / 2.0 + LongueurDeHauteur(longueur) * (h - 1);

    /// <summary>R20 : le v du centre du couloir c (1 à 5) : −27,2 + 13,6 × (c − 1).</summary>
    public static double CentreDeCouloir(int c, double largeur) =>
        -largeur / 2.0 + LargeurDeCouloir(largeur) / 2.0 + LargeurDeCouloir(largeur) * (c - 1);

    // ------------------------------------------------------------------ R21 : la photo interpolée

    /// <summary>
    /// R21 : la position de photo d'un emplacement de champ, interpolée entre les quatre photos voisines
    /// selon la position au sol du ballon (ub ; vb) dans le repère de l'équipe.
    /// </summary>
    public static (double U, double V) PositionDePhoto(
        TactiqueDeLEquipe tactique, bool avecBallon, int emplacement, double ub, double vb, double longueur, double largeur)
    {
        double pasU = LongueurDeHauteur(longueur), pasV = LargeurDeCouloir(largeur);
        int h0 = (int)Maths.Borner(PartieEntiere((ub - CentreDeHauteur(1, longueur)) / pasU) + 1, 1, TactiqueDeLEquipe.Hauteurs - 1);
        double tu = Maths.Borner((ub - CentreDeHauteur(h0, longueur)) / pasU, 0.0, 1.0);
        int c0 = (int)Maths.Borner(PartieEntiere((vb - CentreDeCouloir(1, largeur)) / pasV) + 1, 1, TactiqueDeLEquipe.Couloirs - 1);
        double tv = Maths.Borner((vb - CentreDeCouloir(c0, largeur)) / pasV, 0.0, 1.0);

        (double u00, double v00) = tactique.Photo(avecBallon, h0, c0, emplacement);
        (double u10, double v10) = tactique.Photo(avecBallon, h0 + 1, c0, emplacement);
        (double u01, double v01) = tactique.Photo(avecBallon, h0, c0 + 1, emplacement);
        (double u11, double v11) = tactique.Photo(avecBallon, h0 + 1, c0 + 1, emplacement);
        double p00 = (1.0 - tu) * (1.0 - tv), p10 = tu * (1.0 - tv), p01 = (1.0 - tu) * tv, p11 = tu * tv;
        return (p00 * u00 + p10 * u10 + p01 * u01 + p11 * u11, p00 * v00 + p10 * v10 + p01 * v01 + p11 * v11);
    }

    /// <summary>La partie entière au sens de la règle : le plus grand entier qui ne dépasse pas x (−0,5 donne −1).</summary>
    public static double PartieEntiere(double x)
    {
        long n = (long)x;
        return n > x ? n - 1 : n;
    }

    // ------------------------------------------------------------------ R22, R90 : les lignes

    /// <summary>
    /// R22 et R90 : les emplacements de la ligne défensive et de la ligne du milieu, lus sur la photo
    /// « sans ballon » de la zone (2, 3). Ligne défensive : les joueurs de champ dont le u est au plus
    /// celui du plus bas + « ligne.tolerance ». Ligne du milieu : la même méthode, parmi les autres.
    /// </summary>
    public static (IReadOnlyList<int> Defensive, IReadOnlyList<int> Milieu) Lignes(TactiqueDeLEquipe tactique, double tolerance)
    {
        const int hauteurDeReference = 2, couloirDeReference = 3;
        var restants = new List<int>();
        for (int e = TactiqueDeLEquipe.PremierEmplacementDeChamp; e <= TactiqueDeLEquipe.DernierEmplacement; e++) restants.Add(e);
        double U(int e) => tactique.Photo(false, hauteurDeReference, couloirDeReference, e).U;

        List<int> Prendre()
        {
            var ligne = new List<int>();
            if (restants.Count == 0) return ligne;
            double plusBas = restants.Min(U);
            foreach (int e in restants)
                if (U(e) <= plusBas + tolerance) ligne.Add(e);
            restants.RemoveAll(ligne.Contains);
            return ligne;
        }

        List<int> defensive = Prendre();
        List<int> milieu = Prendre();
        return (defensive, milieu);
    }

    // ------------------------------------------------------------------ R23 à R25 : les consignes du bloc

    /// <summary>
    /// R23, équipe sans ballon. Consigne « bloc.hauteur » : le u de chaque joueur de champ augmente de
    /// s × « bloc.decalage_hauteur ». Consigne « bloc.hauteur_ligne » : celui des membres de la ligne
    /// défensive augmente en plus de s × « bloc.decalage_ligne ».
    /// </summary>
    public static void DecalerLeBloc(double[] u, IReadOnlyList<int> ligneDefensive, TactiqueDeLEquipe tactique, ReglagesDuPlacement r)
    {
        double bloc = TactiqueDeLEquipe.S(tactique.Consigne("bloc", "hauteur")) * r.DecalageHauteur;
        double ligne = TactiqueDeLEquipe.S(tactique.Consigne("bloc", "hauteur_ligne")) * r.DecalageLigne;
        for (int e = TactiqueDeLEquipe.PremierEmplacementDeChamp; e <= TactiqueDeLEquipe.DernierEmplacement; e++)
        {
            u[e] += bloc;
            if (ligneDefensive.Contains(e)) u[e] += ligne;
        }
    }

    /// <summary>
    /// R24, équipe sans ballon, consigne « bloc.compacite » : chaque u devient ū + (u − ū) × (1 − s ×
    /// « bloc.part_compacite »), ū étant la moyenne des u des dix joueurs de champ après R23. La
    /// compacité agit sur la longueur du bloc ; sa largeur vient des photos.
    /// </summary>
    public static void Compacter(double[] u, TactiqueDeLEquipe tactique, ReglagesDuPlacement r)
    {
        double somme = 0.0;
        int nombre = 0;
        for (int e = TactiqueDeLEquipe.PremierEmplacementDeChamp; e <= TactiqueDeLEquipe.DernierEmplacement; e++, nombre++) somme += u[e];
        double moyenne = somme / nombre;
        double facteur = 1.0 - TactiqueDeLEquipe.S(tactique.Consigne("bloc", "compacite")) * r.PartCompacite;
        for (int e = TactiqueDeLEquipe.PremierEmplacementDeChamp; e <= TactiqueDeLEquipe.DernierEmplacement; e++)
            u[e] = moyenne + (u[e] - moyenne) * facteur;
    }

    /// <summary>
    /// R25, équipe en possession, phase « attaque_placee », consigne « progression.largeur » : chaque v
    /// devient v × (1 + s × « progression.part_largeur »).
    /// </summary>
    public static void Ecarter(double[] v, TactiqueDeLEquipe tactique, ReglagesDuPlacement r)
    {
        double facteur = 1.0 + TactiqueDeLEquipe.S(tactique.Consigne("progression", "largeur")) * r.PartLargeur;
        for (int e = TactiqueDeLEquipe.PremierEmplacementDeChamp; e <= TactiqueDeLEquipe.DernierEmplacement; e++)
            v[e] *= facteur;
    }

    // ------------------------------------------------------------------ R26 : le hors-jeu, côté placement

    /// <summary>
    /// R26 : L, le plus grand de trois nombres : le u du ballon, le u de l'avant-dernier joueur adverse
    /// (gardien compris), la ligne médiane. « uDesAdversaires » : les u de tous les adversaires présents,
    /// dans le repère de l'équipe en possession.
    /// Avec moins de deux adversaires sur le terrain (situations de test à effectif réduit), il n'y a pas
    /// d'avant-dernier adversaire : la règle ne dit rien, et la mise en place de S09 calcule sans limite.
    /// On rend alors la longueur du terrain : aucun recul. (À VALIDER, noté dans le rapport de la tâche 1.3.)
    /// </summary>
    public static double LimiteDuHorsJeu(double uDuBallon, IReadOnlyList<double> uDesAdversaires, double longueur)
    {
        if (uDesAdversaires.Count < 2) return longueur;
        double dernier = double.NegativeInfinity, avantDernier = double.NegativeInfinity;
        foreach (double u in uDesAdversaires)
        {
            if (u > dernier) { avantDernier = dernier; dernier = u; }
            else if (u > avantDernier) avantDernier = u;
        }
        double limite = longueur / 2.0;
        if (uDuBallon > limite) limite = uDuBallon;
        if (avantDernier > limite) limite = avantDernier;
        return limite;
    }

    // ------------------------------------------------------------------ R27 : se rendre disponible

    /// <summary>
    /// La distance du point J au point le plus proche du segment [A, B] (Notations, « dseg »). Ouverture en recopie les
    /// opérations pour ne pas recalculer le segment à chaque adversaire : toute retouche ici se reporte là-bas ; le test P14
    /// (« Ouverture égale le plus petit DistanceAuSegment ») échoue si elles divergent.
    /// </summary>
    public static double DistanceAuSegment(double ju, double jv, double au, double av, double bu, double bv)
    {
        double du = bu - au, dv = bv - av;
        double carre = du * du + dv * dv;
        double t = carre > 0.0 ? Maths.Borner(((ju - au) * du + (jv - av) * dv) / carre, 0.0, 1.0) : 0.0;
        double pu = au + t * du - ju, pv = av + t * dv - jv;
        return Maths.Racine(pu * pu + pv * pv);
    }

    /// <summary>
    /// R27 : l'ouverture d'un point C : la plus petite des distances d'un adversaire de champ au segment
    /// [ballon, C], sans dépasser « passe.couloir_ouvert ».
    /// </summary>
    public static double Ouverture(double cu, double cv, double uDuBallon, double vDuBallon,
        IReadOnlyList<(double U, double V)> adversairesDeChamp, double couloirOuvert)
    {
        // Parcourir par l'interface fabrique un énumérateur à chaque appel (mesure du 2026-12-13, P14) : on lit la mémoire directement.
        ReadOnlySpan<(double U, double V)> adversaires = adversairesDeChamp switch
        {
            List<(double U, double V)> liste => System.Runtime.InteropServices.CollectionsMarshal.AsSpan(liste),
            (double U, double V)[] tableau => tableau,
            _ => adversairesDeChamp.ToArray(),
        };
        // Le segment [ballon, C] ne dépend pas de l'adversaire : ses grandeurs se calculent une fois. Ce sont, dans le même
        // ordre, les opérations de DistanceAuSegment(adversaire, ballon, C), donc les mêmes nombres.
        double du = cu - uDuBallon, dv = cv - vDuBallon;
        double carre = du * du + dv * dv;
        double ouverture = couloirOuvert;
        foreach ((double ju, double jv) in adversaires)
        {
            double t = carre > 0.0 ? Maths.Borner(((ju - uDuBallon) * du + (jv - vDuBallon) * dv) / carre, 0.0, 1.0) : 0.0;
            double pu = uDuBallon + t * du - ju, pv = vDuBallon + t * dv - jv;
            // Exact : la racine carrée est croissante et sqrt(x × x) = x ; un carré qui n'est pas plus petit que celui de
            // l'ouverture donne une distance qui n'est pas plus petite. On ne prend la racine que dans l'autre cas.
            double carreDeLaDistance = pu * pu + pv * pv;
            if (carreDeLaDistance >= ouverture * ouverture) continue;
            double d = Maths.Racine(carreDeLaDistance);
            if (d < ouverture) ouverture = d;
        }
        return ouverture;
    }

    // Le cosinus et le sinus des huit angles de R27 : les mêmes à chaque appel, calculés une seule fois (même expression, mêmes nombres).
    private static readonly double[] CosinusDesCandidats = new double[CandidatsDeDemarquage];
    private static readonly double[] SinusDesCandidats = new double[CandidatsDeDemarquage];

    static Placement()
    {
        for (int k = 0; k < CandidatsDeDemarquage; k++)
        {
            double a = -k * Maths.DeuxPi / CandidatsDeDemarquage;
            CosinusDesCandidats[k] = Maths.Cosinus(a);
            SinusDesCandidats[k] = Maths.Sinus(a);
        }
    }

    /// <summary>
    /// R27 : le point où un partenaire du porteur se rend disponible. Les candidats sont sa position
    /// visée P0 et huit points à la distance r de P0, tous les 45 degrés à partir de la direction du but
    /// adverse, en tournant vers sa droite (d'abord vers les v positifs). Un candidat hors du terrain ou
    /// au-delà de la limite du hors-jeu est écarté. Il garde P0, sauf si le meilleur candidat a une
    /// ouverture supérieure d'au moins « placement.gain_min_demarquage » ; à égalité, le premier dans
    /// l'ordre des angles. « Demarque » : il a quitté P0 (motif « demarquage »).
    /// </summary>
    public static (double U, double V, bool Demarque) SeDemarquer(
        double u0, double v0, long cranDuRayon, double uDuBallon, double vDuBallon, double limiteDuHorsJeu,
        IReadOnlyList<(double U, double V)> adversairesDeChamp, double longueur, double largeur, ReglagesDuPlacement r)
    {
        const long cranMin = 1, cranMax = 5;
        double rayon = r.RayonLiberteMax * (cranDuRayon - cranMin) / (cranMax - cranMin);
        if (!(rayon > 0.0)) return (u0, v0, false);

        // La direction du but adverse : de P0 au centre du but adverse (u = longueur, v = 0).
        double du = longueur - u0, dv = -v0;
        double distance = Maths.Racine(du * du + dv * dv);
        if (distance > 0.0) { du /= distance; dv /= distance; }
        else { du = 1.0; dv = 0.0; }

        double ouvertureDeP0 = Ouverture(u0, v0, uDuBallon, vDuBallon, adversairesDeChamp, r.CouloirOuvert);
        double meilleure = double.NegativeInfinity, mu = u0, mv = v0;
        for (int k = 0; k < CandidatsDeDemarquage; k++)
        {
            // L'angle −45 × k degrés : un angle positif tourne vers la gauche du joueur (Notations).
            double cos = CosinusDesCandidats[k], sin = SinusDesCandidats[k];
            double cu = u0 + rayon * (du * cos + dv * sin);
            double cv = v0 + rayon * (-du * sin + dv * cos);
            if (cu < 0.0 || cu > longueur || cv < -largeur / 2.0 || cv > largeur / 2.0 || cu > limiteDuHorsJeu) continue;
            double ouverture = Ouverture(cu, cv, uDuBallon, vDuBallon, adversairesDeChamp, r.CouloirOuvert);
            if (ouverture > meilleure) { meilleure = ouverture; mu = cu; mv = cv; }
        }
        return meilleure - ouvertureDeP0 >= r.GainMinDemarquage ? (mu, mv, true) : (u0, v0, false);
    }

    // ------------------------------------------------------------------ R28 : l'allure de placement

    /// <summary>
    /// R28. Équipe en possession : « placement.allure_base ». Équipe sans ballon : cette allure plus
    /// s(rigueur_replacement) × « placement.part_replacement », gardée entre « placement.allure_min » et 1.
    /// Dans les deux cas, 1 si la cible est à plus de « placement.distance_sprint ».
    /// « cranDeRigueur » : rien pour l'équipe en possession.
    /// </summary>
    public static double Allure(long? cranDeRigueur, double distanceALaCible, ReglagesDuPlacement r)
    {
        if (distanceALaCible > r.DistanceSprint) return 1.0;
        if (cranDeRigueur == null) return r.AllureBase;
        return Maths.Borner(r.AllureBase + TactiqueDeLEquipe.S(cranDeRigueur.Value) * r.PartReplacement, r.AllureMin, 1.0);
    }
}
