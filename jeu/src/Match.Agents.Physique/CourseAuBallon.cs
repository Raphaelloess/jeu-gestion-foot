using Jeu.Match.Agents.Etat;
using Jeu.Match.Contrat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Physique;

/// <summary>
/// Tâche 1.4a, R57 : la course au ballon libre. Calculée à chaque pas sur l'état du pas (la photo) :
/// la trajectoire prévue du ballon, pas par pas, avec le même calcul que le ballon joué ; le temps
/// d'accès de chaque joueur ; qui court, vers où. Toujours à l'allure 1. Aucun tirage.
/// Depuis la tâche 2.1e (variante du 2026-12-12, « même règle que le ballon long ») :
/// - Ballon au sol en mouvement : le point d'accès est le premier point de la trajectoire que le joueur
///   atteint à temps en « temps lancé » (R8 rejouée sur une copie de lui, sa vitesse du moment comprise).
///   Au pas où il prend ce point, il choisit une fois : il l'attend (freinage de R8, il se pose sur la
///   trajectoire) s'il peut y être au moins « chasse.marge_attente » avant le ballon, sinon il l'attaque
///   (sans freinage). S'il se voit en retard (déclencheur d), il cherche un nouveau point.
/// - Ballon en l'air (lobé, ou entre deux rebonds) : même choix, même estimation (tâche 2.1d, estimation
///   reprise en 2.1e) : attendre sinon il oscillerait autour du point, attaquer sinon il freinerait et
///   manquerait un ballon qu'il atteint juste.
/// - Ballon à l'arrêt, ou point d'arrêt d'une trajectoire : cible fixe, course avec freinage, pas de choix.
///   Vers le point où le ballon sort du terrain : sans freinage (le ballon mort arrête le jeu).
/// </summary>
public sealed partial class PhysiqueDuPas
{
    /// <summary>Garde-fou de calcul : aucune trajectoire prévue n'a plus de pas (un ballon à 25 m/s s'arrête en 167 pas). Pas une valeur de réglage.</summary>
    private const int PasPrevusMax = 10000;

    /// <summary>
    /// Le point d'accès gardé par un joueur pour une trajectoire au sol (repérée par le pas de sa frappe ou de sa
    /// déviation) : l'instant, en secondes, où il estimait y arriver avec la formule de R57 (il sert à choisir le
    /// joueur au plus petit temps d'accès). Le pas où le ballon doit l'atteindre (variante 2.1e, déclencheur d) est
    /// rangé dans l'état du joueur (JoueurSurLeTerrain.PasDuBallonAuPoint, modèle de données 5.1) ; les deux sont
    /// écrits et effacés ensemble (« GarderLePoint », « OublierLePoint »).
    /// Effacé dès que R57 ne l'envoie plus vers ce point : renvoyé, il en prend un nouveau (cas c).
    /// </summary>
    private (long Trajectoire, double X, double Y, double ArriveeDuJoueur)?[] _pointsDAcces = Array.Empty<(long, double, double, double)?>();

    private void GarderLePoint(EtatDuMatch etat, int i, double x, double y, double arriveeDuJoueur, long pasDuBallon)
    {
        _pointsDAcces[i] = (_pasDeLaTrajectoire, x, y, arriveeDuJoueur);
        etat.Joueurs[i].PasDuBallonAuPoint = pasDuBallon;
    }

    private void OublierLePoint(EtatDuMatch etat, int i)
    {
        _pointsDAcces[i] = null;
        etat.Joueurs[i].PasDuBallonAuPoint = null;
    }

    /// <summary>
    /// Variante 2.1e : le nombre de fois où le déclencheur « en retard » (d) a joué depuis le début du match.
    /// La spécification le garde comme filet et demande de le compter sur un lot ; il n'entre pas dans le journal.
    /// </summary>
    public long DeclenchementsEnRetard { get; private set; }

    /// <summary>
    /// Le vol du ballon en l'air pour lequel les choix « attend » ou « attaque » de l'état ont été faits : la
    /// trajectoire (pas de sa frappe ou de sa déviation) et le nombre de retombées. Quand il change (nouvelle
    /// trajectoire, ou rebond), chaque joueur prend un nouveau point d'accès et choisit de nouveau. On ne compare
    /// jamais des coordonnées : le point de chute recalculé change de dernier chiffre d'un pas à l'autre.
    /// </summary>
    private (long Trajectoire, int Retombees)? _volDesChoix;

    /// <summary>
    /// R57 : la durée de course sur la distance « metres », départ arrêté : racine(2x / a) si x ≤ m² / (2a),
    /// sinon m / a + (x − m² / (2a)) / m. Infinie pour un joueur qui ne peut pas accélérer. Le calcul est rangé
    /// dans Match.Agents.Etat (tâche 2.2a2) : la Décision le lit aussi (R75), sans le recopier.
    /// </summary>
    public static double DureeDeCourse(double metres, double accelerationMax, double vitesseMax) =>
        global::Jeu.Match.Agents.Etat.DureeDeCourse.DepartArrete(metres, accelerationMax, vitesseMax);

    /// <summary>
    /// R57, variante 2.1e (2026-12-12), pour un ballon au sol en mouvement comme pour un ballon en l'air : il attend
    /// si son temps lancé avec freinage (« pasEnAttente », rien s'il n'y arrive jamais) plus la marge
    /// « chasse.marge_attente » est au plus le temps du ballon, à un milliardième de seconde près (la marge de
    /// calcul de R8 : une égalité ne dépend pas du dernier chiffre) ; sinon il attaque.
    /// </summary>
    public static string ChoixDeCourse(int? pasEnAttente, double tempsDuBallon, double margeAttente) =>
        pasEnAttente is int n && n * DureeDuPas + margeAttente <= tempsDuBallon + MargeDeCalcul
            ? JoueurSurLeTerrain.Attend : JoueurSurLeTerrain.Attaque;

    /// <summary>
    /// R57, variante 2.1e : le « temps lancé », en pas. On rejoue R8 puis R9, pas par pas, sur une COPIE du joueur
    /// prise dans l'état du pas (position et vitesse), cible fixe (x ; y), allure 1, avec ou sans le freinage de R8.
    /// Aucune autre règle ne joue dans la copie (ni contact, ni autre joueur). Rend le nombre de pas au bout
    /// duquel la copie est à « controle.rayon » ou moins du point : 0 s'il y est déjà ; rien (« jamais ») s'il
    /// n'y est pas après « limite » pas. Aucune formule continue (leçon du 2026-12-10).
    /// </summary>
    public int? PasLance(EtatDuMatch etat, JoueurVu vu, double x, double y, bool avecFreinage, long limite)
    {
        double d0 = Distance(vu.X, vu.Y, x, y);
        if (d0 <= _controleRayon) return 0;
        if (limite < 1) return null;
        // Raccourci exact : la vitesse de la copie ne dépasse jamais le plus grand de sa vitesse de départ et de sa
        // vitesse maximale (R8 la mène toujours vers une vitesse voulue au plus égale au plafond, R9 ne fait que
        // raccourcir le pas). S'il ne peut pas couvrir la distance en « limite » pas même ainsi, c'est « jamais » :
        // le résultat est le même qu'en jouant les pas, le calcul est seulement plus court.
        double plusVite = PlusGrand(Maths.Racine(vu.Vx * vu.Vx + vu.Vy * vu.Vy), VitesseMaximale(vu));
        if (d0 - _controleRayon > plusVite * DureeDuPas * limite * (1.0 + MargeDeCalcul)) return null;
        var copie = new JoueurSurLeTerrain
        {
            Equipe = vu.Equipe, Numero = vu.Numero, Emplacement = vu.Emplacement, EstGardien = vu.EstGardien,
            Qualites = vu.Qualites, Ecarts = vu.Ecarts, X = vu.X, Y = vu.Y, Vx = vu.Vx, Vy = vu.Vy,
        };
        var course = new Deplacement(x, y, 1.0, null, SansFreinage: !avecFreinage);
        for (int n = 1; n <= limite; n++)
        {
            DeplacerLeJoueur(etat, copie, vu, course);
            if (Distance(copie.X, copie.Y, x, y) <= _controleRayon) return n;
        }
        return null;
    }

    /// <summary>
    /// R57. Remplace le déplacement des joueurs que la règle envoie vers le ballon, parmi ceux qui décident.
    /// Un joueur ne change de cible qu'une fois sa réaction écoulée depuis la frappe ou la déviation ; tant
    /// qu'elle ne l'est pas, ce qu'il en reste compte dans son temps d'accès.
    /// Rend, par rang, les joueurs envoyés à ce pas vers un point d'accès avec un choix de course (ballon en l'air,
    /// ou ballon au sol en mouvement) : ils gardent leur choix ; et si l'un d'eux court vers un ballon en l'air.
    /// </summary>
    private (bool[] AvecChoix, bool EnLAir) CourirAuBallon(EtatDuMatch etat, PhotoDeLInstant photo, IReadOnlyList<Intention> intentions, Deplacement?[] deplacements)
    {
        int n = photo.Joueurs.Count;
        var avecChoix = new bool[n];
        Vol ballon = VolDe(photo.Ballon, etat.Ballon.Retombees);
        double ecoule = (etat.Pas - _pasDeLaTrajectoire) * DureeDuPas;
        var candidat = new bool[n];
        var reaction = new double[n];
        for (int i = 0; i < n; i++)
        {
            candidat[i] = Decide(intentions[i]) && deplacements[i] != null;
            if (candidat[i])
                reaction[i] = PlusGrand(0.0, _reactionMax * (1.0 - photo.Joueurs[i].Attribut("anticipation") / 100.0) - ecoule);
        }
        // La formule de R57 (départ arrêté) : elle reste l'estimation qui choisit le joueur au plus petit temps
        // d'accès (ballon libre, ballon lobé) et celle de « chasse.marge_lobee » (variante 2.1e, « ce qui ne change pas »).
        double Acces(int i, double x, double y)
        {
            JoueurVu j = photo.Joueurs[i];
            return reaction[i] + DureeDeCourse(PlusGrand(0.0, Distance(j.X, j.Y, x, y) - _controleRayon), AccelerationMaximale(j), VitesseMaximale(j));
        }
        // « sansFreinage » n'a pas de valeur par défaut exprès : chaque cas de R57 dit lequel des deux il est.
        bool Envoyer(int i, double x, double y, string motif, bool sansFreinage)
        {
            if (reaction[i] > 0.0) return false;
            deplacements[i] = new Deplacement(x, y, 1.0, motif, SansFreinage: sansFreinage);
            return true;
        }
        // Vers un point d'accès, avec le choix gardé : attaquer, sans freinage ; attendre, avec le freinage de R8.
        void EnvoyerAvecChoix(int i, double x, double y, string motif)
        {
            if (Envoyer(i, x, y, motif, sansFreinage: etat.Joueurs[i].ChoixDeCourseAuBallon == JoueurSurLeTerrain.Attaque))
                avecChoix[i] = true;
        }
        // Le joueur de champ d'une équipe au plus petit temps d'accès (à égalité, le plus petit numéro : l'ordre des rangs).
        (int Rang, double Temps, double X, double Y) Meilleur(string equipe, Func<int, (double Temps, double X, double Y)> acces)
        {
            (int, double, double, double) meilleur = (-1, double.PositiveInfinity, 0.0, 0.0);
            for (int i = 0; i < n; i++)
            {
                JoueurVu j = photo.Joueurs[i];
                if (!candidat[i] || j.EstGardien || j.Equipe != equipe) continue;
                (double temps, double x, double y) = acces(i);
                if (temps < meilleur.Item2) meilleur = (i, temps, x, y);
            }
            return meilleur;
        }

        int rangDuVise = _frappe?.Vise == null ? -1 : RangDe(etat, _frappe.Vise);
        string? reference = _frappe?.Passeur.Equipe ?? _dernierToucheur?.Equipe ?? photo.Possession;

        if (ballon.ALArret)
        {
            // Ballon libre à l'arrêt : dans chaque équipe, le joueur de champ au plus petit temps d'accès y court.
            // Variante 2.1e : c'est une cible fixe, il y court avec le freinage de R8 et se pose dessus ; pas de choix.
            foreach (string equipe in new[] { Evenement.EquipeA, Evenement.EquipeB })
            {
                var m = Meilleur(equipe, i => (Acces(i, ballon.X, ballon.Y), ballon.X, ballon.Y));
                if (m.Rang >= 0) Envoyer(m.Rang, ballon.X, ballon.Y, "ballon_libre", sansFreinage: false);
            }
            return (avecChoix, false);
        }

        if (ballon.EnLAir)
        {
            // Ballon lobé, ou entre deux rebonds : le point d'accès est sa prochaine retombée, ou le point où il sort.
            // Dès la dernière retombée le ballon roule (« EnLAir » est faux) : on passe aux cas du ballon au sol, plus bas.
            double vol = (ballon.Vz + Maths.Racine(ballon.Vz * ballon.Vz + 2.0 * _gravite * PlusGrand(ballon.Hauteur, 0.0))) / _gravite;
            double chuteX = ballon.X + ballon.Vx * vol, chuteY = ballon.Y + ballon.Vy * vol;
            if (ChercherLaSortie(etat.Longueur, etat.Largeur, ballon.X, ballon.Y, chuteX, chuteY) is (_, double sx, double sy, double part))
            {
                chuteX = sx;
                chuteY = sy;
                vol *= part;
            }
            // « Le même point d'accès » : ni nouvelle trajectoire ni rebond depuis le pas d'avant. Un joueur qui
            // n'était pas envoyé au pas d'avant n'a plus de choix (effacé par « OublierLesChoixDeCourse ») : il choisit.
            (long, int) cle = (_pasDeLaTrajectoire, etat.Ballon.Retombees);
            bool memeVol = _volDesChoix == cle;
            _volDesChoix = cle;
            // Le choix, une seule fois (tâche 2.1d) avec l'estimation de la variante 2.1e : son temps lancé avec
            // freinage vers le point, plus la marge, contre le vol restant. La copie n'a pas besoin de courir plus
            // de pas que le vol n'en compte (les pas entiers du vol, plus un pour l'égalité à 10⁻⁹ près) : au-delà, il
            // attaquerait de toute façon. Le vol est positif : la conversion en entier est l'arrondi par défaut.
            long pasDuVol = (long)(vol / DureeDuPas) + 1;
            void EnvoyerEnLAir(int i, string motif)
            {
                if (reaction[i] > 0.0) return;
                JoueurSurLeTerrain joueur = etat.Joueurs[i];
                // Un ballon en l'air n'a pas de « pas du ballon au point » (il sert au sol, déclencheur d).
                OublierLePoint(etat, i);
                if (!memeVol || joueur.ChoixDeCourseAuBallon == null)
                    joueur.ChoixDeCourseAuBallon = ChoixDeCourse(PasLance(etat, photo.Joueurs[i], chuteX, chuteY, true, pasDuVol), vol, _margeAttente);
                EnvoyerAvecChoix(i, chuteX, chuteY, motif);
            }
            if (reference == null)
            {
                foreach (string equipe in new[] { Evenement.EquipeA, Evenement.EquipeB })
                {
                    var m = Meilleur(equipe, i => (Acces(i, chuteX, chuteY), chuteX, chuteY));
                    if (m.Rang >= 0) EnvoyerEnLAir(m.Rang, "ballon_libre");
                }
                return (avecChoix, true);
            }
            if (rangDuVise >= 0)
            {
                if (candidat[rangDuVise]) EnvoyerEnLAir(rangDuVise, "reception");
            }
            else
            {
                var partenaire = Meilleur(reference, i => (Acces(i, chuteX, chuteY), chuteX, chuteY));
                if (partenaire.Rang >= 0) EnvoyerEnLAir(partenaire.Rang, "reception");
            }
            var adversaire = Meilleur(Autre(reference), i => (Acces(i, chuteX, chuteY), chuteX, chuteY));
            if (adversaire.Rang >= 0 && adversaire.Temps <= vol + _margeLobee) EnvoyerEnLAir(adversaire.Rang, "interception");
            return (avecChoix, true);
        }

        // Ballon au sol en mouvement : la trajectoire prévue, pas par pas, jusqu'à l'arrêt ou la sortie.
        // points[k − 1] est le point où le ballon est k pas après l'état du pas.
        var points = new List<(double X, double Y)>();
        bool versLaSortie = false;
        Vol v = ballon;
        for (int k = 1; k <= PasPrevusMax && !v.ALArret; k++)
        {
            Vol suivant = Avancer(v, DureeDuPas, null);
            if (ChercherLaSortie(etat.Longueur, etat.Largeur, v.X, v.Y, suivant.X, suivant.Y) is (_, double sx, double sy, _))
            {
                points.Add((sx, sy));
                versLaSortie = true;
                break;
            }
            points.Add((suivant.X, suivant.Y));
            v = suivant;
        }
        if (points.Count == 0) return (avecChoix, false);
        (double X, double Y) dernier = points[points.Count - 1];
        // Sans point d'accès, il court vers le point d'arrêt (cible fixe : avec freinage, variante 2.1e) ou vers le
        // point de sortie (sans freinage, comme avant : le ballon mort arrête le jeu).
        bool sansFreinageVersLaFin = versLaSortie;
        double maintenant = etat.Pas * DureeDuPas;

        // Le point d'accès (variante 2.1e) : le premier point Q_k de la trajectoire où le temps lancé en attaque
        // n'est pas « jamais » dans les k pas du ballon. Le ballon y est à la fin du pas « photo.Pas + k » : c'est le
        // pas retenu dans l'état du joueur (S22 : choix au pas 2 sur la photo du pas 1, k = 8, ballon au point au pas 9). Comparaison en pas entiers ; la réaction ne s'y ajoute pas.
        // Une fois trouvé, sa réaction écoulée, le joueur GARDE ce point tant que la trajectoire ne change pas (a) et
        // que le ballon n'y est pas passé (b). Il le quitte aussi s'il se voit en retard (d) : à chaque pas, s'il ne
        // peut plus l'atteindre en attaque dans les r pas qui restent au ballon, il en cherche un nouveau au même pas.
        // Calculé une fois par joueur et par pas (il note le point gardé et compte les déclenchements).
        var dejaCherche = new bool[n];
        var trouve = new (double Temps, double X, double Y, long K, bool Nouveau)?[n];
        (double Temps, double X, double Y, long K, bool Nouveau)? PointDAcces(int i)
        {
            if (dejaCherche[i]) return trouve[i];
            dejaCherche[i] = true;
            JoueurVu vu = photo.Joueurs[i];
            if (_pointsDAcces[i] is { } garde && garde.Trajectoire == _pasDeLaTrajectoire
                && etat.Joueurs[i].PasDuBallonAuPoint is long pasDuBallon && photo.Pas <= pasDuBallon)
            {
                // r : les pas qui restent au ballon depuis l'état du pas (la photo porte le numéro du dernier pas joué).
                long r = pasDuBallon - photo.Pas;
                if (r < 1 || PasLance(etat, vu, garde.X, garde.Y, false, r) != null)
                    return trouve[i] = (PlusGrand(0.0, garde.ArriveeDuJoueur - maintenant), garde.X, garde.Y, r, false);
                DeclenchementsEnRetard++;
            }
            OublierLePoint(etat, i);
            for (int k = 1; k <= points.Count; k++)
            {
                (double x, double y) = points[k - 1];
                if (PasLance(etat, vu, x, y, false, k) == null) continue;
                double acces = Acces(i, x, y);
                if (reaction[i] <= 0.0) GarderLePoint(etat, i, x, y, maintenant + acces, photo.Pas + k);
                return trouve[i] = (acces, x, y, k, true);
            }
            return trouve[i] = null;
        }
        // Vers son point d'accès au sol : le choix, au pas où il prend ce point (ou s'il n'en a pas encore).
        void EnvoyerAuPoint(int i, (double Temps, double X, double Y, long K, bool Nouveau) p, string motif)
        {
            if (reaction[i] > 0.0) return;
            JoueurSurLeTerrain joueur = etat.Joueurs[i];
            if (p.Nouveau || joueur.ChoixDeCourseAuBallon == null)
                joueur.ChoixDeCourseAuBallon = ChoixDeCourse(PasLance(etat, photo.Joueurs[i], p.X, p.Y, true, p.K), p.K * DureeDuPas, _margeAttente);
            EnvoyerAvecChoix(i, p.X, p.Y, motif);
        }

        if (rangDuVise >= 0)
        {
            // Passe vers un partenaire : il court à son point d'accès, sinon au point d'arrêt ou de sortie ;
            // tout adversaire de champ qui a un point d'accès y court.
            if (candidat[rangDuVise])
            {
                if (PointDAcces(rangDuVise) is { } p) EnvoyerAuPoint(rangDuVise, p, "reception");
                else Envoyer(rangDuVise, dernier.X, dernier.Y, "reception", sansFreinage: sansFreinageVersLaFin);
            }
            string adverse = Autre(_frappe!.Passeur.Equipe);
            for (int i = 0; i < n; i++)
            {
                JoueurVu j = photo.Joueurs[i];
                if (!candidat[i] || j.EstGardien || j.Equipe != adverse) continue;
                if (PointDAcces(i) is { } p) EnvoyerAuPoint(i, p, "interception");
            }
            return (avecChoix, false);
        }
        // En mouvement sans partenaire visé : dans chaque équipe, le joueur de champ au plus petit temps d'accès y court.
        foreach (string equipe in new[] { Evenement.EquipeA, Evenement.EquipeB })
        {
            var m = Meilleur(equipe, i => PointDAcces(i) is { } p ? (p.Temps, p.X, p.Y) : (Acces(i, dernier.X, dernier.Y), dernier.X, dernier.Y));
            if (m.Rang < 0) continue;
            if (PointDAcces(m.Rang) is { } p) EnvoyerAuPoint(m.Rang, p, "ballon_libre");
            else Envoyer(m.Rang, dernier.X, dernier.Y, "ballon_libre", sansFreinage: sansFreinageVersLaFin);
        }
        return (avecChoix, false);
    }

    /// <summary>
    /// R57, variantes 2.1d et 2.1e : efface le choix de course, et le point d'accès au sol gardé, de tout joueur que
    /// R57 n'a pas envoyé à ce pas vers un point d'accès avec un choix (ballon à l'arrêt, tenu, mort, tir en vol, ou
    /// un autre joueur envoyé à sa place). Renvoyé plus tard, il prendra un nouveau point et choisira de nouveau
    /// (cas c). « avecChoix » vaut null quand R57 n'a pas été calculée à ce pas.
    /// </summary>
    private void OublierLesChoixDeCourse(EtatDuMatch etat, bool[]? avecChoix, bool enLAir)
    {
        for (int i = 0; i < etat.Joueurs.Count; i++)
            if (avecChoix == null || !avecChoix[i])
            {
                etat.Joueurs[i].ChoixDeCourseAuBallon = null;
                OublierLePoint(etat, i);
            }
        if (avecChoix == null || !enLAir || Array.IndexOf(avecChoix, true) < 0) _volDesChoix = null;
    }
}
