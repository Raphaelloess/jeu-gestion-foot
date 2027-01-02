using Jeu.Match.Agents.Etat;
using Jeu.Match.Contrat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// LOT 15, « coups de pied arrêtés et cartons » (R202 à R211 ; specs/moteur-de-match/15-lot-coups-de-pied-arretes-et-cartons.md),
/// la part de la Décision : le PLAN DE REMISE et ce que le tireur choisit. Tout est éteint dans le jeu.
/// - Le plan (spécification, « Placement de remise ») : calculé UNE fois, au premier pas qui suit le ballon mort
///   (<see cref="PreparerLePlanDeRemise"/>), remis à la boucle (<see cref="PlanDeRemiseDuPas"/>) qui l'écrit dans l'état ;
///   il ne change plus jusqu'à la remise. Les cibles des joueurs nommés sont alors leurs places (<see cref="AvecLePlan"/>).
/// - R202, le penalty : le gardien sur sa ligne, au centre ; tous les autres, leur cible habituelle, puis d = max(d ; 16,5 +
///   « remise.marge_surface »), puis, à moins de 9,15 m du ballon, d = 11 + √(9,15² − v²) ; le tireur TIRE, seule option :
///   colonne tirée dans le flux « decision » (« penalty.part_* »), bande et vitesse de plus grande somme, point tiré comme R187.
/// - R205, le corner : cinq attaquants à leur départ puis en course vers P1 à P5, deux à l'entrée, deux en couverture ;
///   la défense : un devant, trois en zone, quatre au marquage (1 m côté but de l'homme, à sa place réelle à chaque pas),
///   un au premier poteau, un à l'entrée. Le tireur centre vers le point le mieux noté (comme R177), sans bruit.
/// - R208, le mur. R207, le tir direct noté en plus des passes. R209, cinq attaquants à la hauteur de la ligne adverse,
///   et un centre noté par point.
/// LECTURES À VALIDER PAR RAPHAËL (la spécification ne tranche pas) :
/// - le plan est écrit au premier pas qui SUIT le ballon mort (la Décision ne décide pas au pas même où il meurt) ;
/// - R205, marquage : « côté but » est lu « vers le centre du but gardé » ;
/// - R209 : les cinq places de départ (v = σ 9,16 ; σ 3,66 ; 0 ; −σ 3,66 ; −σ 9,16) courent vers P1 à P5 dans l'ordre écrit ;
/// - R207 : la note du tir direct est celle du tir du jeu (R140, R168), avec la chance du vol courbe ; « p_estime » la porte ;
/// - le coefficient du lot 14b (dispersion en match) s'applique au penalty, au coup franc direct et à la tête au but.
/// </summary>
public sealed partial class DecisionDesJoueurs
{
    /// <summary>Les interrupteurs du lot 15, tels que le moteur les règle. Tous éteints dans le jeu.</summary>
    public InterrupteursDuLot15 Lot15 { get; init; } = InterrupteursDuLot15.Eteints;

    /// <summary>Les interrupteurs du lot 16 (R212 à R217), tels que le moteur les règle. Tous éteints dans le jeu.</summary>
    public InterrupteursDuLot16 Lot16 { get; init; } = InterrupteursDuLot16.Eteints;

    /// <summary>Les interrupteurs du lot 17 (R218), tels que le moteur les règle. Éteints dans le jeu.</summary>
    public InterrupteursDuLot17 Lot17 { get; init; } = InterrupteursDuLot17.Eteints;

    /// <summary>Les compteurs hors journal du lot (le même objet que celui de la Physique, si le moteur le donne).</summary>
    public CompteursDuLot15 CompteursDuLot15 { get; init; } = new();

    private ReglagesDuLot15 ReglagesDuLot15 => _modeleDuTir.ReglagesDuLot15;

    /// <summary>Le plan de remise calculé à ce pas, que la boucle écrit dans l'état ; rien si aucun plan n'est né à ce pas.</summary>
    public PlanVu? PlanDeRemiseDuPas => _planDuPas;

    private PlanVu? _planDuPas;
    private long _pasDuPlanCalcule = long.MinValue;

    /// <summary>Les points des Lois du jeu que le plan emploie (spécification, R205, R209) : des constantes, pas des réglages.</summary>
    public const double PoteauEnLargeur = ModeleDuTir.DemiLargeurDuBut, SurfaceDeButEnLargeur = 9.16, CourseDAppel = 5.5, DistanceDuCoupFrancDansLaSurface = 45.0,
        EntreeEnProfondeur = 20.0, MilieuDeTerrain = 52.5, MarquageCoteBut = 1.0, PremierPoteauEnProfondeur = 0.5;

    /// <summary>Le plan que la Décision lit à ce pas : celui qu'elle vient de calculer, sinon celui de la photo.</summary>
    private PlanVu? PlanLu(PhotoDeLInstant photo) => _planDuPas ?? photo.PlanDeRemise;

    /// <summary>
    /// Au début de la préparation du pas : si un ballon mort attend sa remise, que le tireur est connu et qu'aucun plan
    /// n'existe pour lui, la Décision le calcule (une seule fois par ballon mort). Aucun tirage.
    /// </summary>
    private void PreparerLePlanDeRemise(PhotoDeLInstant photo)
    {
        _planDuPas = null;
        if (!Lot15.UneRegleAllumee) return;
        if (photo.RemiseAttendue is not { Equipe: not null, NumeroDuTireur: not null } r || photo.PlanDeRemise != null || r.Pas == _pasDuPlanCalcule) return;
        _pasDuPlanCalcule = r.Pas;
        _planDuPas = CalculerLePlan(photo, r);
    }

    private PlanVu? CalculerLePlan(PhotoDeLInstant photo, RemiseVue r)
    {
        string attaque = r.Equipe!;
        int sens = photo.SensDe(attaque);
        var places = new List<PlaceVue>();
        if (r.Sorte == SortesDeRemise.Penalty)
        {
            if (!Lot15.Penalty) return null;
            places.Add(new PlaceVue(attaque, r.NumeroDuTireur!.Value, PlanDeRemise.RoleTireur, r.X, r.Y, null, null, null));
            foreach (JoueurVu g in photo.Joueurs)
                if (g.EstGardien && g.Equipe != attaque) places.Add(new PlaceVue(g.Equipe, g.Numero, PlanDeRemise.RoleGardien, X(sens, _longueur), 0.0, null, null, null));
        }
        else if (r.Sorte == SortesDeRemise.Corner)
        {
            if (!Lot15.PlacementSurCornerJoue) return null;
            PlacerLeCorner(photo, r, sens, places);
        }
        else if (r.Sorte == SortesDeRemise.CoupFranc)
        {
            double auBut = Distance(U(sens, r.X), V(sens, r.Y), _longueur, 0.0);
            if (Lot15.Mur && r.DeFaute && auBut <= _p.TirDistanceMax) PlacerLeMur(photo, r, sens, places);
            if (Lot15.CoupFrancDansLaSurface && _longueur - U(sens, r.X) <= DistanceDuCoupFrancDansLaSurface)
            {
                PlacerLesAppels(photo, r, sens, places);
                // Lot 63 (R297, éteinte dans le jeu) : chaque attaquant de la surface a son marqueur parmi les défenseurs qui ne font pas le mur (LeLot63.cs).
                if (Lot63.ChaqueAppelDuCoupFrancASonMarqueur) PlacerLesMarqueursDuCoupFranc(photo, r, sens, places);
            }
        }
        return places.Count == 0 ? null : new PlanVu(r.Sorte, attaque, r.Pas, places);
    }

    /// <summary>σ : le signe de v du lieu de la remise dans le repère de l'équipe qui attaque (+1 si v = 0).</summary>
    private static double Sigma(int sens, double y) => V(sens, y) >= 0.0 ? 1.0 : -1.0;

    /// <summary>Le point (d ; v) du repère de l'équipe qui attaque (d : distance à la ligne de but adverse), dans le repère du terrain.</summary>
    private (double X, double Y) Terrain(int sens, double d, double v) => (X(sens, _longueur - d), Y(sens, v));

    /// <summary>
    /// R205 : les joueurs de champ d'une équipe (hors « sauf »), rangés par portée de tête décroissante (R85) ; à égalité,
    /// le plus proche du but adverse de l'équipe qui attaque (« sensDuTri » : son sens), puis le plus petit numéro.
    /// </summary>
    private List<JoueurVu> ParPorteeDeTete(PhotoDeLInstant photo, string equipe, int? sauf, int sensDuTri) =>
        photo.Joueurs.Where(j => j.Equipe == equipe && !j.EstGardien && j.Numero != sauf)
            .OrderByDescending(j => _chanceDuDuelAerien.Portee(j)).ThenByDescending(j => U(sensDuTri, j.X)).ThenBy(j => j.Numero).ToList();

    /// <summary>« Chaque point, dans l'ordre, prend le joueur le plus vite rendu » (méthode de R179 : durée de course départ arrêté) ; à égalité, le plus petit numéro. Rend, pour chaque point servi, son joueur.</summary>
    private List<JoueurVu> LesPlusViteRendus(List<JoueurVu> groupe, IReadOnlyList<(double X, double Y)> points)
    {
        var restants = groupe.OrderBy(j => j.Numero).ToList();
        var choisis = new List<JoueurVu>();
        foreach ((double px, double py) in points)
        {
            if (restants.Count == 0) break;
            JoueurVu meilleur = restants[0];
            double duree = double.PositiveInfinity;
            foreach (JoueurVu j in restants)
            {
                double d = DureeDeCourseDe(j, Distance(j.X, j.Y, px, py));
                if (d < duree) { duree = d; meilleur = j; }
            }
            restants.Remove(meilleur);
            choisis.Add(meilleur);
        }
        return choisis;
    }

    /// <summary>R205 : les cinq points d'arrivée P1 à P5, (d ; v) dans le repère de l'attaque.</summary>
    private static (double D, double V)[] PointsDArrivee(double sigma) => new[]
    {
        (LoisDuJeu.SurfaceDeBut, sigma * PoteauEnLargeur), (LoisDuJeu.SurfaceDeBut, -sigma * PoteauEnLargeur), (LoisDuJeu.DistanceDuPenalty, 0.0),
        (LoisDuJeu.SurfaceDeBut * 1.5, 0.0), (LoisDuJeu.DistanceDuPenalty, -sigma * SurfaceDeButEnLargeur),
    };

    /// <summary>
    /// R205 : le plan d'un corner. Attaque : les neuf joueurs de champ autres que le tireur, par portée de tête ; cinq dans
    /// la surface (départ : le même v, d + 5,5), deux à l'entrée, deux en couverture. Défense : devant, zone, marquage,
    /// premier poteau, entrée, dans cet ordre de choix ; le gardien garde sa règle. Effectif réduit : les rôles se
    /// remplissent dans l'ordre, tant qu'il reste des joueurs.
    /// </summary>
    private void PlacerLeCorner(PhotoDeLInstant photo, RemiseVue r, int sens, List<PlaceVue> places)
    {
        string attaque = r.Equipe!, defense = attaque == "A" ? "B" : "A";
        double sigma = Sigma(sens, r.Y);
        List<JoueurVu> attaquants = ParPorteeDeTete(photo, attaque, r.NumeroDuTireur, sens);
        (double D, double V)[] arrivees = PointsDArrivee(sigma);
        List<JoueurVu> surface = attaquants.Take(5).ToList();
        var departs = arrivees.Select(a => Terrain(sens, a.D + CourseDAppel, a.V)).ToList();
        List<JoueurVu> dansLaSurface = LesPlusViteRendus(surface, departs);
        for (int k = 0; k < dansLaSurface.Count; k++)
        {
            (double ax, double ay) = Terrain(sens, arrivees[k].D, arrivees[k].V);
            places.Add(new PlaceVue(attaque, dansLaSurface[k].Numero, PlanDeRemise.RoleSurface, departs[k].X, departs[k].Y, ax, ay, null));
        }
        var entrees = new[] { Terrain(sens, EntreeEnProfondeur, 0.0), Terrain(sens, EntreeEnProfondeur, sigma * SurfaceDeButEnLargeur) };
        List<JoueurVu> aLEntree = LesPlusViteRendus(attaquants.Skip(5).Take(2).ToList(), entrees);
        for (int k = 0; k < aLEntree.Count; k++) places.Add(new PlaceVue(attaque, aLEntree[k].Numero, PlanDeRemise.RoleEntree, entrees[k].X, entrees[k].Y, null, null, null));
        var couvertures = new[] { Terrain(sens, MilieuDeTerrain, sigma * SurfaceDeButEnLargeur), Terrain(sens, MilieuDeTerrain, -sigma * SurfaceDeButEnLargeur) };
        List<JoueurVu> enCouverture = LesPlusViteRendus(attaquants.Skip(7).Take(2).ToList(), couvertures);
        for (int k = 0; k < enCouverture.Count; k++) places.Add(new PlaceVue(attaque, enCouverture[k].Numero, PlanDeRemise.RoleCouverture, couvertures[k].X, couvertures[k].Y, null, null, null));

        // --- La défense. « Le plus proche du but adverse » : celui qui est le plus loin de la ligne de but qu'il défend.
        List<JoueurVu> defenseurs = ParPorteeDeTete(photo, defense, null, -sens);
        if (defenseurs.Count == 0) return;
        JoueurVu devant = defenseurs.OrderBy(j => U(sens, j.X)).ThenBy(j => j.Numero).First();
        (double dx, double dy) = Terrain(sens, MilieuDeTerrain, 0.0);
        places.Add(new PlaceVue(defense, devant.Numero, PlanDeRemise.RoleDevant, dx, dy, null, null, null));
        defenseurs.Remove(devant);
        var zones = new[] { Terrain(sens, LoisDuJeu.SurfaceDeBut, sigma * PoteauEnLargeur), Terrain(sens, LoisDuJeu.SurfaceDeBut, 0.0), Terrain(sens, LoisDuJeu.SurfaceDeBut, -sigma * PoteauEnLargeur) };
        List<JoueurVu> groupeDeZone = defenseurs.Take(3).ToList();
        List<JoueurVu> enZone = LesPlusViteRendus(groupeDeZone, zones);
        for (int k = 0; k < enZone.Count; k++) places.Add(new PlaceVue(defense, enZone[k].Numero, PlanDeRemise.RoleZone, zones[k].X, zones[k].Y, null, null, null));
        defenseurs.RemoveAll(groupeDeZone.Contains);
        // Les quatre portées suivantes, contre les quatre plus grandes portées des cinq attaquants de surface, dans l'ordre.
        int marques = 0;
        for (int k = 0; k < 4 && k < surface.Count && defenseurs.Count > 0; k++)
        {
            JoueurVu marqueur = defenseurs[0], homme = surface[k];
            (double mx, double my) = CoteBut(sens, homme.X, homme.Y);
            places.Add(new PlaceVue(defense, marqueur.Numero, PlanDeRemise.RoleMarquage, mx, my, null, null, homme.Numero));
            defenseurs.RemoveAt(0);
            marques++;
        }
        if (defenseurs.Count == 0) return;
        (double px, double py) = Terrain(sens, PremierPoteauEnProfondeur, sigma * PoteauEnLargeur);
        JoueurVu auPoteau = defenseurs.OrderBy(j => Distance(j.X, j.Y, px, py)).ThenBy(j => j.Numero).First();
        places.Add(new PlaceVue(defense, auPoteau.Numero, PlanDeRemise.RolePremierPoteau, px, py, null, null, null));
        defenseurs.Remove(auPoteau);
        if (defenseurs.Count == 0) return;
        (double ex, double ey) = Terrain(sens, ModeleDuTir.ProfondeurDeLaSurface, 0.0);
        places.Add(new PlaceVue(defense, defenseurs[0].Numero, PlanDeRemise.RoleEntreeDeSurface, ex, ey, null, null, null));
    }

    /// <summary>R205, marquage : le point à 1 m de l'adversaire, du côté du centre du but que l'équipe qui attaque (de sens « sens ») vise.</summary>
    private (double X, double Y) CoteBut(int sens, double hommeX, double hommeY)
    {
        double butX = X(sens, _longueur);
        double versX = butX - hommeX, versY = -hommeY;
        double distance = Maths.Racine(versX * versX + versY * versY);
        if (!(distance > 0.0)) return (hommeX, hommeY);
        double pas = distance < MarquageCoteBut ? distance : MarquageCoteBut;
        return (hommeX + pas * versX / distance, hommeY + pas * versY / distance);
    }

    /// <summary>
    /// R208 : la taille du mur et ses places, pour un ballon posé en (bx ; by) et une équipe qui attaque dans le sens
    /// « sens ». À 9,15 m du ballon, sur la perpendiculaire à la ligne ballon–centre du but : ℓ, l'écart entre la droite
    /// ballon–poteau proche et la droite ballon–centre ; n = ℓ / « mur.ecartement » arrondi au-dessus, de 2 à 5 ; le premier
    /// homme sur la droite du poteau proche, les autres tous les « mur.ecartement » vers le centre. Poteau proche : le plus
    /// proche du ballon ; à égalité, côté v positif. Une place derrière la ligne de but est ramenée sur la ligne.
    /// </summary>
    public IReadOnlyList<(double X, double Y)> PlacesDuMur(int sens, double bx, double by)
    {
        double butX = X(sens, _longueur);
        double tx = butX - bx, ty = -by;
        double distance = Maths.Racine(tx * tx + ty * ty);
        var places = new List<(double, double)>();
        if (!(distance > 0.0)) return places;
        tx /= distance;
        ty /= distance;
        double nx = -ty, ny = tx;
        // Le poteau le plus proche du ballon ; ballon au centre (égalité) : le poteau des v positifs.
        double yPlus = Y(sens, PoteauEnLargeur), yMoins = Y(sens, -PoteauEnLargeur);
        double poteauY = Distance(bx, by, butX, yMoins) < Distance(bx, by, butX, yPlus) ? yMoins : yPlus;
        double px = butX - bx, py = poteauY - by;
        double enLigne = px * tx + py * ty;
        if (!(enLigne > 0.0)) return places;
        double ecart = LoisDuJeu.DistanceATenir * (px * nx + py * ny) / enLigne;
        double largeur = Maths.Absolu(ecart), cote = ecart >= 0.0 ? 1.0 : -1.0;
        // n = ℓ / « mur.ecartement » arrondi au-dessus, de 2 à 5 (la partie entière, plus un s'il reste quelque chose).
        double hommes = largeur / ReglagesDuLot15.MurEcartement;
        int n = hommes >= 5.0 ? 5 : (int)hommes;
        if (n < hommes) n++;
        if (n < 2) n = 2;
        if (n > 5) n = 5;
        double cx = bx + LoisDuJeu.DistanceATenir * tx, cy = by + LoisDuJeu.DistanceATenir * ty;
        for (int k = 0; k < n; k++)
        {
            double s = cote * (largeur - k * ReglagesDuLot15.MurEcartement);
            double x = cx + s * nx, y = cy + s * ny;
            // d ramené à 0 si la place tombe derrière la ligne de but.
            if (sens * (x - butX) > 0.0) x = butX;
            places.Add((x, y));
        }
        return places;
    }

    /// <summary>R208, 4 : les joueurs de champ de l'équipe qui défend les plus vite rendus, le premier désigné étant le premier homme.</summary>
    private void PlacerLeMur(PhotoDeLInstant photo, RemiseVue r, int sens, List<PlaceVue> places)
    {
        string defense = r.Equipe == "A" ? "B" : "A";
        IReadOnlyList<(double X, double Y)> mur = PlacesDuMur(sens, r.X, r.Y);
        List<JoueurVu> hommes = LesPlusViteRendus(photo.Joueurs.Where(j => j.Equipe == defense && !j.EstGardien).ToList(), mur);
        for (int k = 0; k < hommes.Count; k++) places.Add(new PlaceVue(defense, hommes[k].Numero, PlanDeRemise.RoleMur, mur[k].X, mur[k].Y, null, null, null));
    }

    /// <summary>R209, 1 : la profondeur d de la place de départ des attaquants : la hauteur du dernier défenseur de champ moins « placement.marge_hors_jeu », sans dépasser d = 5,5.</summary>
    private double ProfondeurDesAppels(PhotoDeLInstant photo, string attaque, int sens)
    {
        double dernier = double.NegativeInfinity;
        foreach (JoueurVu j in photo.Joueurs)
            if (j.Equipe != attaque && !j.EstGardien && U(sens, j.X) > dernier) dernier = U(sens, j.X);
        double u = double.IsNegativeInfinity(dernier) ? _longueur - LoisDuJeu.SurfaceDeBut : dernier - _r.MargeHorsJeu;
        double d = _longueur - u;
        return d < LoisDuJeu.SurfaceDeBut ? LoisDuJeu.SurfaceDeBut : d;
    }

    /// <summary>R209, 1 : cinq attaquants, choisis comme en R205, aux v : σ 9,16 ; σ 3,66 ; 0 ; −σ 3,66 ; −σ 9,16 ; à la frappe ils courent vers P1 à P5.</summary>
    private void PlacerLesAppels(PhotoDeLInstant photo, RemiseVue r, int sens, List<PlaceVue> places)
    {
        string attaque = r.Equipe!;
        double sigma = Sigma(sens, r.Y);
        double d = ProfondeurDesAppels(photo, attaque, sens);
        double[] vs = { sigma * SurfaceDeButEnLargeur, sigma * PoteauEnLargeur, 0.0, -sigma * PoteauEnLargeur, -sigma * SurfaceDeButEnLargeur };
        // Lot 64 (R298, éteinte dans le jeu) : chaque attaquant se tient derrière le cercle du mur (LeLot64.cs) ; éteinte, ProfondeurDeDepartDeLAppel rend d.
        var departs = vs.Select(v => Terrain(sens, ProfondeurDeDepartDeLAppel(sens, r.X, r.Y, v, d), v)).ToList();
        (double D, double V)[] arrivees = PointsDArrivee(sigma);
        List<JoueurVu> cinq = LesPlusViteRendus(ParPorteeDeTete(photo, attaque, r.NumeroDuTireur, sens).Take(5).ToList(), departs);
        for (int k = 0; k < cinq.Count; k++)
        {
            (double ax, double ay) = Terrain(sens, arrivees[k].D, arrivees[k].V);
            places.Add(new PlaceVue(attaque, cinq[k].Numero, PlanDeRemise.RoleAppel, departs[k].X, departs[k].Y, ax, ay, null));
        }
    }

    // ------------------------------------------------------------------ les cibles des joueurs du plan

    /// <summary>
    /// Les cibles du pas, corrigées par le plan de remise (jamais à la mise en place d'une période). Avant la frappe : la
    /// place de départ (la Physique impose « remise.allure »). Après la frappe et jusqu'au premier contact : les attaquants
    /// de surface courent vers leur arrivée (allure 1, motif « appel_surface ») ; le marqueur suit son homme ; les autres
    /// tiennent leur place. Penalty, avant la frappe : la règle des places de R202, 2, sur la cible habituelle de chacun.
    /// </summary>
    private Cible?[] AvecLePlan(PhotoDeLInstant photo, Cible?[] cibles, bool pourLaMiseEnPlace)
    {
        if (pourLaMiseEnPlace || PlanLu(photo) is not { } plan) return cibles;
        bool frappee = plan.PasDeLaFrappe != null;
        int sens = photo.SensDe(plan.Equipe);
        if (plan.Sorte == SortesDeRemise.Penalty)
        {
            if (frappee) return cibles;
            for (int i = 0; i < cibles.Length; i++)
            {
                // Sans cible (le tireur qui porte le ballon) : rien à corriger.
                if (cibles[i] is not Cible c) continue;
                JoueurVu j = photo.Joueurs[i];
                PlaceVue? place = plan.De(j.Equipe, j.Numero);
                if (place?.Role == PlanDeRemise.RoleTireur) continue;
                if (place != null) { cibles[i] = c with { X = place.X, Y = place.Y }; continue; }
                (double x, double y) = HorsDeLaSurface(sens, c.X, c.Y);
                cibles[i] = c with { X = x, Y = y };
            }
            return cibles;
        }
        double profondeur = double.NaN;
        for (int i = 0; i < cibles.Length; i++)
        {
            JoueurVu j = photo.Joueurs[i];
            if (cibles[i] is not Cible c || plan.De(j.Equipe, j.Numero) is not { } place) continue;
            switch (place.Role)
            {
                case PlanDeRemise.RoleSurface:
                case PlanDeRemise.RoleAppel:
                    if (frappee) cibles[i] = new Cible(place.ArriveeX!.Value, place.ArriveeY!.Value, 1.0, ListeDActions.MotifAppelDeSurface);
                    else if (place.Role == PlanDeRemise.RoleAppel)
                    {
                        // R209, 1 : la place de départ suit la ligne adverse, relue à chaque pas.
                        if (double.IsNaN(profondeur)) profondeur = ProfondeurDesAppels(photo, plan.Equipe, sens);
                        cibles[i] = c with { X = X(sens, _longueur - ProfondeurDeDepartDeLAppel(sens, photo.Ballon.X, photo.Ballon.Y, V(sens, place.Y), profondeur)), Y = place.Y };
                    }
                    else cibles[i] = c with { X = place.X, Y = place.Y };
                    break;
                case PlanDeRemise.RoleMarquage:
                    JoueurVu? homme = null;
                    foreach (JoueurVu a in photo.Joueurs)
                        if (a.Equipe == plan.Equipe && a.Numero == place.NumeroMarque) homme = a;
                    if (homme == null) break;
                    (double mx, double my) = CoteBut(sens, homme.X, homme.Y);
                    // Lot 63 (R297, éteinte dans le jeu) : avant la frappe, le marqueur reste à 9,15 m du ballon (loi 13 : coup franc et corner) (LeLot63.cs).
                    if (Lot63.ChaqueAppelDuCoupFrancASonMarqueur && !frappee)
                        (mx, my) = HorsDuRondDuBallon(photo.Ballon.X, photo.Ballon.Y, mx, my, sens);
                    cibles[i] = c with { X = mx, Y = my, Allure = 1.0 };
                    break;
                default:
                    cibles[i] = c with { X = place.X, Y = place.Y };
                    break;
            }
        }
        return cibles;
    }

    /// <summary>R202, 2 : d = max(d ; 16,5 + « remise.marge_surface ») ; puis, à moins de 9,15 m du ballon, d = 11 + √(9,15² − v²). v ne change pas.</summary>
    public (double X, double Y) HorsDeLaSurface(int sens, double x, double y)
    {
        double d = _longueur - U(sens, x), v = V(sens, y);
        double minimum = ModeleDuTir.ProfondeurDeLaSurface + ReglagesDuLot15.MargeSurface;
        if (d < minimum) d = minimum;
        if (Distance(d, v, LoisDuJeu.DistanceDuPenalty, 0.0) < LoisDuJeu.DistanceATenir)
            d = LoisDuJeu.DistanceDuPenalty + Maths.Racine(LoisDuJeu.DistanceATenir * LoisDuJeu.DistanceATenir - v * v);
        return (X(sens, _longueur - d), y);
    }

    // ------------------------------------------------------------------ ce que le tireur choisit

    /// <summary>
    /// Le geste du tireur d'une remise quand le lot le fixe sans noter les passes : le penalty (R202, 4 et 5 : TIRER, seule
    /// option) et le centre d'un corner (R205 : le point le mieux noté, sans bruit). Rien sinon : la décision d'avant.
    /// </summary>
    private Geste? GesteDeRemiseDuLot15(Scene s, Hasard? flux)
    {
        if (s.Remise == SortesDeRemise.Penalty && Lot15.Penalty && TirEtGardien.ArretDuGardien) return TirerLePenalty(s, flux);
        if (s.Remise == SortesDeRemise.Corner && Lot15.PlacementSurCornerJoue && PlanLu(s.Photo) is { } plan && plan.Sorte == SortesDeRemise.Corner)
        {
            double w = _p.PoidsRisque * (1.0 - TactiqueDeLEquipe.S(Cran(s, "risque_passe")) * _p.PartRisque);
            double technique = _p.PasseGainTechnique * (N(s, "passe") - 0.5);
            CentreDeRemise? meilleur = null;
            foreach (CentreDeRemise c in CentresDeRemise(s, plan, w, technique, horsJeu: false))
                if (meilleur == null || c.Note > meilleur.Note || (c.Note == meilleur.Note && c.Joueur.Numero < meilleur.Joueur.Numero)) meilleur = c;
            if (meilleur == null) return null;
            CompteursDuLot15.CornersParPoint[meilleur.Point]++;
            return new Geste("CENTRER", Valeur.Objet(new[] { new Champ("point_vise", Point(X(s.Sens, meilleur.U), Y(s.Sens, meilleur.V))) }));
        }
        return null;
    }

    /// <summary>
    /// R202, 5 : la colonne (gauche, centre, droite DU TIREUR) se tire dans le flux « decision » selon « penalty.part_* » ;
    /// dans cette colonne, la bande et la vitesse de plus grande somme ; puis le point, tiré comme dans R187. Sans flux
    /// (tests) : la colonne du centre, le point du milieu. Le geste porte « p_estime », la chance de la zone.
    /// </summary>
    private Geste TirerLePenalty(Scene s, Hasard? flux)
    {
        int colonne = 1;
        if (flux != null)
        {
            double u = flux.Unite();
            colonne = u < ReglagesDuLot15.PenaltyPartGauche ? 0 : u < ReglagesDuLot15.PenaltyPartGauche + ReglagesDuLot15.PenaltyPartCentre ? 1 : 2;
        }
        (ModeleDuTir.ZoneDuTir zone, double chance) = _modeleDuTir.ZoneDuPenalty(s.Photo, s.Porteur, colonne);
        int point = PointDeLaZone(flux, null);
        var champs = new List<Champ>
        {
            new(ListeDActions.ParametreViseBut, Point(zone.ViseY(point), zone.ViseH)),
            new(ListeDActions.ParametreVitesse, Valeur.Reel(zone.Vitesse)),
        };
        if (!SansTirDeRepli) champs.Add(new Champ(ListeDActions.ParametreRepli, Valeur.De(ListeDActions.RepliNon)));
        if (TirEtGardien.ChanceDuTirUnique) champs.Add(new Champ(ListeDActions.ParametrePEstime, Valeur.Reel(BornerP(chance))));
        return new Geste("TIRER", Valeur.Objet(champs));
    }

    /// <summary>Un centre de remise évalué vers un point d'arrivée du plan : le rang du point (0 : P1), le coureur, le point, la réussite, la note sans préférence, le détail.</summary>
    private sealed record CentreDeRemise(int Point, JoueurVu Joueur, double U, double V, double P, double Note, ValeurNotee Valeur);

    /// <summary>
    /// R205 (« Le centre ») et R209, 2 : un centre vers chacun des points d'arrivée du plan, évalué comme R177 (p_vol ×
    /// p_contact, note p × Q − w × (1 − p) × Q_adv), avec Z = le point d'arrivée et sans la condition d'aile. Un gardien
    /// qui peut y être avant le ballon annule ce point (p_contact = 0). « horsJeu » (R209) : un coureur en position de
    /// hors-jeu à ce pas ne compte pas (corner : pas de hors-jeu, R203, 3).
    /// </summary>
    private List<CentreDeRemise> CentresDeRemise(Scene s, PlanVu plan, double w, double technique, bool horsJeu)
    {
        var centres = new List<CentreDeRemise>();
        double limite = horsJeu ? LimiteDuHorsJeuDeLaPasse(s) : double.PositiveInfinity;
        int point = -1;
        foreach (PlaceVue place in plan.Places)
        {
            if (place.Role != PlanDeRemise.RoleSurface && place.Role != PlanDeRemise.RoleAppel) continue;
            point++;
            (JoueurVu Joueur, double U, double V)? coureur = null;
            foreach ((JoueurVu j, double ju, double jv) in s.Partenaires)
                if (j.Numero == place.Numero) coureur = (j, ju, jv);
            if (coureur is not (JoueurVu joueur, double cu, double cv)) continue;
            if (cu > limite) { CompteursDuLot15.PartenairesEcartesPourHorsJeu++; continue; }
            double zu = U(s.Sens, place.ArriveeX!.Value), zv = V(s.Sens, place.ArriveeY!.Value);
            double d = Distance(s.U, s.V, zu, zv);
            if (!(d > 0.0)) continue;
            // R219 (lot 18, éteinte dans le jeu) : p et Q remplacés ensemble ; un point qu'aucun vol ne sert (p = 0) est annulé, comme celui que le gardien couvre.
            if (ValeurDuCentreLue)
            {
                (double pLu, double noteLue, ValeurNotee valeurLue) = NoterLeCentreSelonR219(s, joueur, cu, cv, zu, zv, d, w, limite);
                if (pLu > 0.0) centres.Add(new CentreDeRemise(point, joueur, zu, zv, pLu, noteLue, valeurLue));
                continue;
            }
            double pVol = BornerP(_p.LobeeReussiteBase - _p.LobeePerteParMetre * d - _p.PassePertePression * s.Pression + technique);
            double pContact = ChanceDuPremierContact(s, joueur, zu, zv, d / _valeur.LobeeVitesse);
            if (!(pContact > 0.0)) continue;
            double p = pVol * pContact;
            double qadv = ValeurDeLaPerte(s, zu, zv);
            ValeurNotee valeur = ValeurDeLaRemise(s, zu, zv, qadv, (joueur, cu, cv)) with { CentreVers = joueur.Numero, ReussiteDuVol = pVol, ReussiteDuContact = pContact };
            centres.Add(new CentreDeRemise(point, joueur, zu, zv, p, p * valeur.Q - w * (1.0 - p) * qadv, valeur));
        }
        return centres;
    }

    /// <summary>R207 : le coup franc direct que le tireur a noté à cette décision (la visée, la vitesse, la chance) ; relu quand le tir est retenu.</summary>
    private (PhotoDeLInstant Photo, int Numero, ModeleDuTir.FrappeCourbe Frappe)? _coupFrancNote;

    /// <summary>
    /// R207, 2 et R209, 2 : les options que le tireur d'un coup franc note EN PLUS des passes, avec les mêmes bruits (R48,
    /// par « ajouter »). Le tir direct : coup franc né d'une faute, à « tir.distance_max » ou moins du centre du but (sans
    /// effet sans R133) ; sa note est celle du tir du jeu, avec la chance du vol courbe, mur compris. Les centres : un par
    /// point d'arrivée du plan (R209), le hors-jeu s'appliquant. Règles éteintes : rien, aucun tirage.
    /// </summary>
    private void NoterLesOptionsDuCoupFranc(Scene s, double w, double technique, bool enBut,
        Action<string, int?, double, double, double, double, ValeurNotee?> ajouter)
    {
        _coupFrancNote = null;
        if (s.Remise != SortesDeRemise.CoupFranc) return;
        double dbut = Distance(s.U, s.V, _longueur, 0.0);
        if (Lot15.CoupFrancDirect && TirEtGardien.ChanceDuTirUnique && s.Photo.RemiseAJouer is { DeFaute: true } && dbut <= _p.TirDistanceMax)
        {
            ModeleDuTir.FrappeCourbe frappe = _modeleDuTir.MeilleurCoupFranc(s.Photo, s.Porteur);
            _coupFrancNote = (s.Photo, s.Porteur.Numero, frappe);
            double c = frappe.Chance;
            double role = TactiqueDeLEquipe.S(Cran(s, "tir")) * _note.TirBonusRole;
            if (enBut)
            {
                double valeurDuTir = TirConsommeLaPossession ? ValeurDUnTir(c, CarteDeFond(dbut)) : c - (1.0 - c) * _p.ValeurPlancher;
                ajouter(OptionTir, null, _longueur, 0.0, c, valeurDuTir + role + PreferenceDesTirsDeLoin(s, dbut), null);
            }
            else
            {
                double p = BornerP(c);
                ajouter(OptionTir, null, _longueur, 0.0, p, _p.TirValeur * p - _p.TirCoutEchec * (1.0 - p) + role + PreferenceDesTirsDeLoin(s, dbut), null);
            }
        }
        if (Lot15.CoupFrancDansLaSurface && enBut && PlanLu(s.Photo) is { } plan && plan.Sorte == SortesDeRemise.CoupFranc)
        {
            double bonus = TactiqueDeLEquipe.S(Cran(s, "centre")) * _note.CentreBonusRole;
            foreach (CentreDeRemise centre in CentresDeRemise(s, plan, w, technique, horsJeu: true))
                ajouter(OptionCentre, null, centre.U, centre.V, centre.P, centre.Note + bonus, centre.Valeur);
        }
    }

    /// <summary>R207 : le geste TIRER du coup franc direct retenu : la visée et la vitesse du candidat noté, non arrondies, et « p_estime ». Rien si ce porteur n'a pas noté de coup franc direct sur cette photo.</summary>
    private Geste? GesteDuCoupFrancDirect(Scene s)
    {
        if (_coupFrancNote is not { } note || !ReferenceEquals(note.Photo, s.Photo) || note.Numero != s.Porteur.Numero) return null;
        var champs = new List<Champ>
        {
            new(ListeDActions.ParametreViseBut, Point(note.Frappe.ViseY, note.Frappe.ViseH)),
            new(ListeDActions.ParametreVitesse, Valeur.Reel(note.Frappe.Vitesse)),
        };
        if (!SansTirDeRepli) champs.Add(new Champ(ListeDActions.ParametreRepli, Valeur.De(ListeDActions.RepliNon)));
        champs.Add(new Champ(ListeDActions.ParametrePEstime, Valeur.Reel(BornerP(note.Frappe.Chance))));
        return new Geste("TIRER", Valeur.Objet(champs));
    }

    /// <summary>
    /// Compteur (h), hors journal, règles allumées ou non : à chaque passe choisie par un porteur, le partenaire visé est-il à
    /// moins de 1 m de la limite du hors-jeu ? et combien de partenaires vus cette limite a-t-elle écartés à cette décision ?
    /// </summary>
    private void CompterLaPassePourLeLot15(Scene s, int partenaire)
    {
        CompteursDuLot15 c = CompteursDuLot15;
        c.PassesChoisies++;
        double limite = LimiteDuHorsJeuDeLaPasse(s);
        foreach ((JoueurVu j, double ju, _) in s.Partenaires)
        {
            if (ju > limite) c.PartenairesEcartesPourHorsJeu++;
            else if (j.Numero == partenaire && ju > limite - CompteursDuLot15.PresDeLaLimite) c.PassesPresDeLaLimite++;
        }
    }
}
