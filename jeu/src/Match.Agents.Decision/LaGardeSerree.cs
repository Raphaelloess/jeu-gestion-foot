using Jeu.Match.Agents.Etat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// LOT 19, « garde serrée dans la surface » (R220, 2026-12-25 ; consigne du CTO, pas encore de fichier dans specs/). Éteinte
/// dans le jeu (<see cref="InterrupteursDuLot19"/>) : le moteur redonne alors ses empreintes d'avant, au bit près.
///
/// LE COMPORTEMENT REPRODUIT : devant son but, un défenseur garde de près l'attaquant qui est dans la surface ou à son bord ;
/// il se tient contre lui, entre lui et le but, décalé du côté du ballon. LE CONSTAT (qualite/balayage/2026-12-23/
/// carte-des-causes.md, sections de fin) : à l'arrivée d'une passe au sol dans la surface, le défenseur le plus proche du
/// receveur est à 3,5 m en moyenne, 96 % de ces passes sont reçues (réel : 56 % environ), et aucun des réglages du marquage
/// existant (R78, R101, R149) ne rapproche le défenseur : ces règles ne font qu'une PART du chemin vers un point à
/// « marquage.distance », depuis une place visée qui doit déjà être à « marquage.rayon » de l'attaquant, et un membre de la
/// ligne n'y change que son v.
///
/// LA RÈGLE, pour l'équipe SANS ballon, à chaque pas où le ballon est en jeu (jamais à la mise en place, jamais pendant
/// un ballon mort) :
/// 1. Elle joue quand le ballon est à « garde.portee_ballon » ou moins du centre du but défendu.
/// 2. À garder : tout adversaire de champ, autre que le porteur, dont la place réelle est dans la surface de réparation
///    défendue ou à « garde.rayon_surface » ou moins d'elle. Ils sont servis du plus dangereux au moins dangereux : du plus
///    proche du centre du but au plus éloigné (à égalité, le plus petit numéro).
/// 3. Les gardes : les joueurs de champ qui peuvent être désignés (ils décident, R57 ne les envoie pas au ballon, ni
///    éliminés ni en anticipation), autres que le défenseur désigné (il a le porteur). Un garde par attaquant, un
///    attaquant par garde, les paires prises de la plus courte à la plus longue (places RÉELLES) : la paire garde –
///    attaquant la plus proche d'abord, puis la plus proche parmi ceux qui restent, et ainsi de suite ; à distance égale,
///    l'attaquant le plus dangereux, puis le plus petit numéro. Celui qui tient déjà son attaquant le garde donc au pas
///    suivant, sans mémoire. Moins de gardes que d'attaquants : les paires les plus longues ne se font pas.
/// 4. Sa cible : le point à « garde.distance » de l'attaquant, côté but et côté ballon (<see cref="PointDeGardeSerree"/>),
///    en entier, en u comme en v, même pour un membre de la ligne. L'attaquant qui court est lu en avance, de la distance
///    qu'il faut au garde, lancé à sa vitesse, pour s'arrêter (<see cref="PlaceLueDeLAttaquant"/>) : sans cela, le
///    freinage de R8 le laisse toujours en retard de cette distance. Allure 1, motif « marquage » (un motif nouveau serait inconnu du journal). Elle REMPLACE
///    ce que R78, R79, R116 et la suite lui donnaient.
/// 5. Le garde a le rôle de preneur de R101 : il n'est plus ni couvreur ni fermeur (marquer avant de couvrir), et, pour
///    R104, le seul receveur qu'il lit est l'attaquant qu'il garde. En zone de danger, R220 passe AVANT les preneurs de
///    R101 ou de R149, qui ne reprennent ni ses gardes ni ses attaquants ; le couvreur et les fermeurs se choisissent
///    ensuite parmi les joueurs restés libres. Hors zone, elle passe après R79 et R116.
///
/// MÉMOIRE : aucune, tout se recalcule à chaque pas sur la photo. LE HASARD : aucun tirage.
/// CE QUE LA RÈGLE NE LIT PAS : aucun réglage tactique, aucun attribut (comme R97 à R101 : un comportement de base).
///
/// LECTURES À VALIDER PAR RAPHAËL (la consigne ne les tranche pas) :
/// - « le plus dangereux » est lu « le plus proche du centre du but » ; il ne départage que les paires de même longueur.
///   Servir d'abord le plus dangereux a été essayé (2026-12-25, graines 1 à 4) : les comptes du match ne se distinguent
///   pas à 4 graines ; les paires les plus courtes sont gardées parce qu'un garde en place n'y change pas d'attaquant ;
/// - l'avance donnée à un attaquant qui court (point 4) n'est pas dans la consigne : sans elle, à 4 m/s, le garde reste
///   à 1,5 m derrière son point de garde (la distance d'arrêt de R8) ;
/// - « côté but et côté ballon » : la direction attaquant → but, à laquelle s'ajoute la part de la direction attaquant →
///   ballon qui lui est perpendiculaire (ballon dans le dos de l'attaquant : plein côté but ; ballon sur l'aile, à angle
///   droit : à mi-chemin entre le but et le ballon). Aucun nombre de plus que « garde.distance » ;
/// - un attaquant en position de hors-jeu est gardé comme un autre ; le gardien ne garde personne ;
/// - la règle ne joue PAS pendant un ballon mort : les remises ont leur placement (lot 15), et, essayée ballon mort
///   (2026-12-25, graine 1, coup franc de la minute 5), elle fait reculer la défense pas à pas jusqu'à 5,5 m de sa ligne :
///   les gardes passent côté but, la ligne descend, les attaquants de R209, posés à la hauteur de la ligne, la suivent, et
///   ainsi de suite. Elle reprend au pas qui suit la frappe.
/// </summary>
public sealed partial class DecisionDesJoueurs
{
    /// <summary>L'interrupteur du lot 19 (R220), tel que le moteur le règle. Éteint dans le jeu.</summary>
    public InterrupteursDuLot19 Lot19 { get; init; } = InterrupteursDuLot19.Eteints;

    // R220 : les trois valeurs de donnees/reglages/agents.json, demandées règle allumée ou non.
    private double _gardeDistance, _gardeRayonSurface, _gardePorteeBallon;

    private void DemanderLesReglagesDeLaGardeSerree(LecteurDeReglages reglages)
    {
        _gardeDistance = reglages.Demander("garde.distance");
        if (!(_gardeDistance >= 0.0))
            throw LecteurDeReglages.MauvaisReglage("garde.distance", "une distance en mètres, positive ou nulle : celle où le garde se tient de l'attaquant qu'il garde (R220)");
        _gardeRayonSurface = reglages.Demander("garde.rayon_surface");
        if (!(_gardeRayonSurface >= 0.0))
            throw LecteurDeReglages.MauvaisReglage("garde.rayon_surface", "une distance en mètres, positive ou nulle : jusqu'où, hors de la surface, un attaquant est encore gardé de près (R220)");
        _gardePorteeBallon = reglages.Demander("garde.portee_ballon");
        if (!(_gardePorteeBallon >= 0.0))
            throw LecteurDeReglages.MauvaisReglage("garde.portee_ballon", "une distance en mètres, positive ou nulle : celle du ballon au but défendu en deçà de laquelle la garde serrée joue (R220)");
    }

    /// <summary>
    /// R220, 4 : le point de garde, dans le repère de l'équipe qui défend (son but au centre (0 ; 0)), pour un attaquant en
    /// (xu ; xv) et un ballon en (bu ; bv). À « distance » de l'attaquant, dans la direction g + l : g, l'unité qui va de
    /// l'attaquant au centre du but ; l, la part de l'unité attaquant → ballon perpendiculaire à g. g et l sont à angle
    /// droit : la somme n'est jamais nulle dès que l'attaquant n'est pas sur le centre du but. Attaquant sur le centre du but :
    /// la direction du ballon seule ; ballon sur lui aussi : sa propre place.
    /// </summary>
    public static (double U, double V) PointDeGardeSerree(double xu, double xv, double bu, double bv, double distance)
    {
        double versLeBut = Maths.Racine(xu * xu + xv * xv);
        double gu = 0.0, gv = 0.0;
        if (versLeBut > 0.0) { gu = -xu / versLeBut; gv = -xv / versLeBut; }
        double eu = bu - xu, ev = bv - xv;
        double versLeBallon = Maths.Racine(eu * eu + ev * ev);
        double lu = 0.0, lv = 0.0;
        if (versLeBallon > 0.0)
        {
            double tu = eu / versLeBallon, tv = ev / versLeBallon;
            double enLigne = tu * gu + tv * gv;
            lu = tu - enLigne * gu;
            lv = tv - enLigne * gv;
        }
        double du = gu + lu, dv = gv + lv;
        double norme = Maths.Racine(du * du + dv * dv);
        if (!(norme > 0.0)) return (xu, xv);
        return (xu + distance * du / norme, xv + distance * dv / norme);
    }

    /// <summary>
    /// R220, 2 : la distance d'un point (u ; v) du repère de l'équipe qui défend à sa surface de réparation (le rectangle
    /// u de 0 à 16,5, |v| au plus 20,16 : des constantes du terrain) ; 0 dedans.
    /// </summary>
    public static double DistanceALaSurface(double u, double v)
    {
        double horsU = u > ModeleDuTir.ProfondeurDeLaSurface ? u - ModeleDuTir.ProfondeurDeLaSurface : 0.0;
        double cote = Maths.Absolu(v);
        double horsV = cote > ModeleDuTir.DemiLargeurDeLaSurface ? cote - ModeleDuTir.DemiLargeurDeLaSurface : 0.0;
        return Maths.Racine(horsU * horsU + horsV * horsV);
    }

    /// <summary>R220, 5 : vrai si cet attaquant a déjà son garde à ce pas (les preneurs de R101 et de R149 ne le reprennent pas).</summary>
    private static bool EstGardeDePres(List<CibleEnCours> enCours, int numero)
    {
        for (int n = 0; n < enCours.Count; n++)
            if (enCours[n].Serree && enCours[n].Garde == numero) return true;
        return false;
    }

    /// <summary>
    /// R220, 4 : la place où le garde lit son attaquant, dans le repère de l'équipe qui défend. Un attaquant arrêté : sa
    /// place. Un attaquant qui court à la vitesse (wu ; wv), de grandeur w : sa place avancée, dans le sens de sa course, de
    /// w × (la durée d'un pas) + w² / (2 × f), f étant le freinage du garde (R8 : son accélération ×
    /// « deplacement.part_freinage »). C'est le retard qu'aurait le garde en visant la place même de l'attaquant : R8 le
    /// fait ralentir à l'approche de sa cible, et il ne tient la vitesse w qu'à la distance où il peut encore jouer un pas à
    /// cette vitesse puis s'arrêter (la « vitesse d'approche » de R8, lue ici sans ses pas entiers). Aucun réglage nouveau.
    /// </summary>
    public static (double U, double V) PlaceLueDeLAttaquant(double xu, double xv, double wu, double wv, double freinage)
    {
        if (!(freinage > 0.0)) return (xu, xv);
        double w = Maths.Racine(wu * wu + wv * wv);
        double avance = PasDuJoueur.DureeDuPas + w / (2.0 * freinage);
        return (xu + wu * avance, xv + wv * avance);
    }

    /// <summary>
    /// R220 pour l'équipe sans ballon « e », ballon en jeu (celui qui appelle le garantit) : choisit les gardes et remplace
    /// leur cible. (ub ; vb) : le ballon, dans le repère de l'équipe. Rien, règle éteinte ou ballon plus loin que « garde.portee_ballon ».
    /// </summary>
    private void GarderDePres(List<CibleEnCours> enCours, PhotoDeLInstant photo, Equipe e, int sens, double ub, double vb, long pasJoue)
    {
        if (!Lot19.GardeSerree) return;
        if (Distance(ub, vb, 0.0, 0.0) > _gardePorteeBallon) return;

        // Les attaquants à garder, rangés par distance au centre du but. La photo suit les numéros croissants : une
        // insertion qui ne dépasse que les distances strictement plus grandes garde le plus petit numéro à égalité.
        var aGarder = new List<(double D, double U, double V, JoueurVu Joueur)>();
        for (int i = 0; i < photo.Joueurs.Count; i++)
        {
            JoueurVu a = photo.Joueurs[i];
            if (a.Equipe == e.Nom || a.EstGardien || photo.EstPorteur(a)) continue;
            double au = U(sens, a.X), av = V(sens, a.Y);
            if (DistanceALaSurface(au, av) > _gardeRayonSurface) continue;
            double d = Distance(au, av, 0.0, 0.0);
            int rang = aGarder.Count;
            while (rang > 0 && aGarder[rang - 1].D > d) rang--;
            aGarder.Insert(rang, (d, au, av, a));
        }
        if (aGarder.Count == 0) return;

        // Ceux qui peuvent garder, dans l'ordre de la photo (numéros croissants).
        var libres = new List<int>(enCours.Count);
        for (int n = 0; n < enCours.Count; n++)
            if (!EstLeDefenseurDesigne(enCours[n].Joueur) && PeutEtreDesigne(enCours[n].Joueur, pasJoue)) libres.Add(n);

        // Les paires, de la plus courte à la plus longue : celui qui tient déjà son attaquant le garde au pas suivant (sa
        // paire est la plus courte), sans mémoire. « < » : à distance égale, l'attaquant le plus dangereux, puis le plus petit numéro.
        while (aGarder.Count > 0 && libres.Count > 0)
        {
            int attaquant = -1, garde = -1;
            double plusPetite = double.PositiveInfinity;
            for (int k = 0; k < aGarder.Count; k++)
                for (int m = 0; m < libres.Count; m++)
                {
                    JoueurVu g = enCours[libres[m]].Joueur;
                    double d = Distance(U(sens, g.X), V(sens, g.Y), aGarder[k].U, aGarder[k].V);
                    if (d < plusPetite) { plusPetite = d; attaquant = k; garde = m; }
                }
            (double _, double xu, double xv, JoueurVu x) = aGarder[attaquant];
            int rang = libres[garde];
            JoueurVu j = enCours[rang].Joueur;
            double freinage = CapaciteDeCourse.Maximale(_d.AccelerationPlancher, _d.AccelerationEtendue, j.Attribut("acceleration")) * _d.PartFreinage;
            // La vitesse de l'attaquant dans le repère de l'équipe : u = longueur / 2 + sens × x ; v = −sens × y.
            (double lueU, double lueV) = PlaceLueDeLAttaquant(xu, xv, sens * x.Vx, -sens * x.Vy, freinage);
            lueU = Maths.Borner(lueU, 0.0, _longueur);
            lueV = Maths.Borner(lueV, -_largeur / 2.0, _largeur / 2.0);
            (double gu, double gv) = PointDeGardeSerree(lueU, lueV, ub, vb, _gardeDistance);
            enCours[rang] = enCours[rang] with { U = gu, V = gv, Motif = MotifMarquage, Role = RoleEnZone.Preneur, Garde = x.Numero, Ferme = null, Serree = true };
            aGarder.RemoveAt(attaquant);
            libres.RemoveAt(garde);
        }
    }
}
