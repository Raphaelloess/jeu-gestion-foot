using Jeu.Match.Agents.Etat;
using Jeu.Match.Contrat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Physique;

/// <summary>
/// Tâche 1.4a, R57 : la course au ballon libre. Calculée à chaque pas sur l'état du pas (la photo) :
/// la trajectoire prévue du ballon, pas par pas, avec le même calcul que le ballon joué ; le temps
/// d'accès de chaque joueur ; qui court, vers où. Toujours à l'allure 1.
/// Ballon au sol (en mouvement ou à l'arrêt) : « course sans freinage » de R8, le joueur rejoint le ballon
/// lui-même ou un point où le ballon passe en même temps que lui.
/// Ballon en l'air (lobé, ou entre deux rebonds) : le joueur choisit une fois, au pas où il prend son point
/// d'accès (R57, variante validée par Raphaël le 2026-12-11, tâche 2.1d). S'il estime y arriver avant le
/// ballon, il l'attend : course avec le freinage de R8 (tâche 2.1c), sinon il oscillerait autour du point.
/// Sinon il l'attaque : course sans freinage, sinon il freinerait et manquerait un ballon qu'il atteint juste.
/// Aucun tirage.
/// </summary>
public sealed partial class PhysiqueDuPas
{
    /// <summary>Garde-fou de calcul : aucune trajectoire prévue n'a plus de pas (un ballon à 25 m/s s'arrête en 167 pas). Pas une valeur de réglage.</summary>
    private const int PasPrevusMax = 10000;

    /// <summary>Le point d'accès gardé par un joueur pour une trajectoire au sol (repérée par le pas de sa frappe ou de sa déviation), avec les instants, en secondes, où lui et le ballon y arrivent.</summary>
    private (long Trajectoire, double X, double Y, double ArriveeDuJoueur, double ArriveeDuBallon)?[] _pointsDAcces = Array.Empty<(long, double, double, double, double)?>();

    /// <summary>
    /// Le vol du ballon en l'air pour lequel les choix « attend » ou « attaque » de l'état ont été faits : la
    /// trajectoire (pas de sa frappe ou de sa déviation) et le nombre de retombées. Quand il change (nouvelle
    /// trajectoire, ou rebond), chaque joueur prend un nouveau point d'accès et choisit de nouveau. On ne compare
    /// jamais des coordonnées : le point de chute recalculé change de dernier chiffre d'un pas à l'autre.
    /// </summary>
    private (long Trajectoire, int Retombees)? _volDesChoix;

    /// <summary>
    /// R57 : la durée de course sur la distance « metres », départ arrêté : racine(2x / a) si x ≤ m² / (2a),
    /// sinon m / a + (x − m² / (2a)) / m. Infinie pour un joueur qui ne peut pas accélérer.
    /// </summary>
    public static double DureeDeCourse(double metres, double accelerationMax, double vitesseMax)
    {
        if (!(metres > 0.0)) return 0.0;
        if (!(accelerationMax > 0.0) || !(vitesseMax > 0.0)) return double.PositiveInfinity;
        double lancement = vitesseMax * vitesseMax / (2.0 * accelerationMax);
        return metres <= lancement
            ? Maths.Racine(2.0 * metres / accelerationMax)
            : vitesseMax / accelerationMax + (metres - lancement) / vitesseMax;
    }

    /// <summary>
    /// R57, variante du 2026-12-11 : le choix de course vers un ballon en l'air. Il attend s'il estime arriver au
    /// point avant le ballon, ou en même temps, à un milliardième de seconde près (la marge de calcul de R8 :
    /// une égalité ne dépend pas du dernier chiffre) ; sinon il attaque. Aucun réglage.
    /// </summary>
    public static string ChoixDeCourse(double tempsDuJoueur, double tempsDuBallon) =>
        tempsDuJoueur <= tempsDuBallon + MargeDeCalcul ? JoueurSurLeTerrain.Attend : JoueurSurLeTerrain.Attaque;

    /// <summary>
    /// R57. Remplace le déplacement des joueurs que la règle envoie vers le ballon, parmi ceux qui décident.
    /// Un joueur ne change de cible qu'une fois sa réaction écoulée depuis la frappe ou la déviation ; tant
    /// qu'elle ne l'est pas, ce qu'il en reste compte dans son temps d'accès.
    /// Rend, par rang, les joueurs envoyés vers un ballon en l'air à ce pas (ils gardent leur choix de course).
    /// </summary>
    private bool[] CourirAuBallon(EtatDuMatch etat, PhotoDeLInstant photo, IReadOnlyList<Intention> intentions, Deplacement?[] deplacements)
    {
        int n = photo.Joueurs.Count;
        var versUnBallonEnLAir = new bool[n];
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
        double Acces(int i, double x, double y)
        {
            JoueurVu j = photo.Joueurs[i];
            return reaction[i] + DureeDeCourse(PlusGrand(0.0, Distance(j.X, j.Y, x, y) - _controleRayon), AccelerationMaximale(j), VitesseMaximale(j));
        }
        // « sansFreinage » n'a pas de valeur par défaut exprès : chaque cas de R57 dit lequel des deux il est.
        void Envoyer(int i, double x, double y, string motif, bool sansFreinage)
        {
            if (reaction[i] > 0.0) return;
            deplacements[i] = new Deplacement(x, y, 1.0, motif, SansFreinage: sansFreinage);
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
            foreach (string equipe in new[] { Evenement.EquipeA, Evenement.EquipeB })
            {
                var m = Meilleur(equipe, i => (Acces(i, ballon.X, ballon.Y), ballon.X, ballon.Y));
                if (m.Rang >= 0) Envoyer(m.Rang, ballon.X, ballon.Y, "ballon_libre", sansFreinage: true);
            }
            return versUnBallonEnLAir;
        }

        if (ballon.EnLAir)
        {
            // Ballon lobé, ou entre deux rebonds : le point d'accès est sa prochaine retombée, ou le point où il sort.
            // Les trois motifs y courent avec ou sans le freinage de R8 selon le choix du joueur (« EnvoyerEnLAir »).
            // Dès la dernière retombée le ballon roule (« EnLAir » est faux) : on passe aux cas du ballon au sol,
            // plus bas, la course est sans freinage et les choix s'effacent.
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
            // Le choix, une seule fois (R57, variante du 2026-12-11) : temps du joueur (son temps d'accès de R57, départ
            // arrêté) contre temps du ballon (vol restant jusqu'au point). À égalité, à un milliardième de seconde près,
            // il attend. Ensuite il le garde, même si, lancé, il arriverait désormais plus tôt qu'il ne l'a estimé.
            void EnvoyerEnLAir(int i, string motif)
            {
                if (reaction[i] > 0.0) return;
                JoueurSurLeTerrain joueur = etat.Joueurs[i];
                if (!memeVol || joueur.ChoixDeCourseEnLAir == null)
                    joueur.ChoixDeCourseEnLAir = ChoixDeCourse(Acces(i, chuteX, chuteY), vol);
                versUnBallonEnLAir[i] = true;
                Envoyer(i, chuteX, chuteY, motif, sansFreinage: joueur.ChoixDeCourseEnLAir == JoueurSurLeTerrain.Attaque);
            }
            if (reference == null)
            {
                foreach (string equipe in new[] { Evenement.EquipeA, Evenement.EquipeB })
                {
                    var m = Meilleur(equipe, i => (Acces(i, chuteX, chuteY), chuteX, chuteY));
                    if (m.Rang >= 0) EnvoyerEnLAir(m.Rang, "ballon_libre");
                }
                return versUnBallonEnLAir;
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
            return versUnBallonEnLAir;
        }

        // Ballon au sol en mouvement : la trajectoire prévue, pas par pas, jusqu'à l'arrêt ou la sortie.
        var points = new List<(double X, double Y, double Temps)>();
        Vol v = ballon;
        for (int k = 1; k <= PasPrevusMax && !v.ALArret; k++)
        {
            Vol suivant = Avancer(v, DureeDuPas, null);
            if (ChercherLaSortie(etat.Longueur, etat.Largeur, v.X, v.Y, suivant.X, suivant.Y) is (_, double sx, double sy, _))
            {
                points.Add((sx, sy, k * DureeDuPas));
                break;
            }
            points.Add((suivant.X, suivant.Y, k * DureeDuPas));
            v = suivant;
        }
        if (points.Count == 0) return versUnBallonEnLAir;
        (double X, double Y, double Temps) dernier = points[points.Count - 1];
        // Le point d'accès : le premier point où le temps d'accès du joueur est au plus le temps du ballon.
        // Une fois trouvé, sa réaction écoulée, le joueur GARDE ce point tant que la trajectoire ne change pas
        // et que le ballon n'y est pas passé : la formule de R57 suppose un départ arrêté, et recalculée à
        // chaque pas pour un joueur déjà lancé, elle lui ferait croire qu'il arrive trop tard (constaté sur S22).
        double maintenant = etat.Pas * DureeDuPas;
        (double Temps, double X, double Y)? PointDAcces(int i)
        {
            if (_pointsDAcces[i] is { } garde && garde.Trajectoire == _pasDeLaTrajectoire && maintenant <= garde.ArriveeDuBallon)
                return (PlusGrand(0.0, garde.ArriveeDuJoueur - maintenant), garde.X, garde.Y);
            _pointsDAcces[i] = null;
            foreach ((double x, double y, double temps) in points)
            {
                double acces = Acces(i, x, y);
                if (acces > temps) continue;
                if (reaction[i] <= 0.0) _pointsDAcces[i] = (_pasDeLaTrajectoire, x, y, maintenant + acces, maintenant + temps);
                return (acces, x, y);
            }
            return null;
        }

        if (rangDuVise >= 0)
        {
            // Passe vers un partenaire : il court à son point d'accès, sinon au point d'arrêt ou de sortie ;
            // tout adversaire de champ qui a un point d'accès y court.
            if (candidat[rangDuVise])
            {
                (double, double X, double Y) cible = PointDAcces(rangDuVise) ?? (0.0, dernier.X, dernier.Y);
                Envoyer(rangDuVise, cible.X, cible.Y, "reception", sansFreinage: true);
            }
            string adverse = Autre(_frappe!.Passeur.Equipe);
            for (int i = 0; i < n; i++)
            {
                JoueurVu j = photo.Joueurs[i];
                if (!candidat[i] || j.EstGardien || j.Equipe != adverse) continue;
                if (PointDAcces(i) is (_, double x, double y)) Envoyer(i, x, y, "interception", sansFreinage: true);
            }
            return versUnBallonEnLAir;
        }
        // En mouvement sans partenaire visé : dans chaque équipe, le joueur de champ au plus petit temps d'accès y court.
        foreach (string equipe in new[] { Evenement.EquipeA, Evenement.EquipeB })
        {
            var m = Meilleur(equipe, i => PointDAcces(i) ?? (Acces(i, dernier.X, dernier.Y), dernier.X, dernier.Y));
            if (m.Rang >= 0) Envoyer(m.Rang, m.X, m.Y, "ballon_libre", sansFreinage: true);
        }
        return versUnBallonEnLAir;
    }

    /// <summary>
    /// R57, variante du 2026-12-11 : efface le choix de course de tout joueur que R57 n'a pas envoyé vers un ballon
    /// en l'air à ce pas (ballon au sol, tenu, mort, tir en vol, ou un autre joueur envoyé à sa place). Renvoyé plus
    /// tard, il choisira de nouveau. « versUnBallonEnLAir » vaut null quand R57 n'a pas été calculée à ce pas.
    /// </summary>
    private void OublierLesChoixDeCourse(EtatDuMatch etat, bool[]? versUnBallonEnLAir)
    {
        for (int i = 0; i < etat.Joueurs.Count; i++)
            if (versUnBallonEnLAir == null || !versUnBallonEnLAir[i]) etat.Joueurs[i].ChoixDeCourseEnLAir = null;
        if (versUnBallonEnLAir == null || Array.IndexOf(versUnBallonEnLAir, true) < 0) _volDesChoix = null;
    }
}
