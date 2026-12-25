using Jeu.Match.Agents.Etat;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// LA LIGNE, LE MARQUAGE, LA COUVERTURE, tâche 2.2b (spécification, section J, R77, R78 et R79, avec leurs
/// précisions du 2026-12-11, réponse à T3). Trois corrections de la position visée de l'équipe SANS ballon,
/// appliquées dans l'ordre de R29 : R21, R23, R24, puis R77 (alignement), R78 (marquage), R79 (couverture),
/// enfin R75 (le défenseur désigné). Chacune part du résultat de la précédente ; le motif d'un joueur est
/// celui de la dernière qui a RÉELLEMENT déplacé sa cible (sinon « placement »).
///
/// - R77 : chaque membre de la ligne défensive (R22) vise le u visé du meneur, calculé après R23 et R24 (pas
///   sa position réelle, même s'il est le défenseur désigné). Le meneur lui-même ne bouge pas : « placement ».
/// - R78 : un joueur qui n'est pas le défenseur désigné prend pour X l'adversaire de champ (pas le porteur)
///   le plus proche de sa cible T, s'il est à « marquage.rayon » ou moins ; il fait la part k du chemin vers
///   M, le point à « marquage.distance » de X du côté de son propre but. Membre de la ligne : seul v change.
/// - R79 : le partenaire du défenseur désigné le plus proche de T0 (la place visée que le désigné a quittée,
///   après R77, sans R78) fait la part « defense.part_couverture » du chemin vers T0. Membre de la ligne :
///   seul v change (proposition de la spécification, pour que la ligne reste alignée).
///
/// Ballon mort (R66) : R77 et R78 s'appliquent, aux cibles calculées « comme si le ballon était au lieu de
/// la remise » ; R79 non, puisqu'il n'y a pas de défenseur désigné.
///
/// À la MISE EN PLACE (pas 0 d'une situation, coup d'envoi d'une période), seule R77 joue : elle ne lit que
/// la tactique de l'équipe. R78 lit la position réelle des adversaires, qui ne sont pas encore posés quand
/// l'équipe sans ballon l'est (elle l'est la première) ; R79 suit R75, qui n'y joue pas non plus. Choix de
/// lecture, noté dans le rapport de la tâche 2.2b.
///
/// LE HASARD : aucun tirage. Deux joueurs peuvent marquer le même adversaire : rien ne les répartit avant
/// l'étape 4 (précision de R78).
///
/// Quel réglage tactique change quel comportement (un test par ligne, tests/Match.Agents.Decision) :
/// - curseur « serrage_marquage » (rôle défense) → la part du chemin faite vers le point de marquage :
///   k = « marquage.part_base » × (1 + s(serrage_marquage)), 0 au cran 1 (pas de marquage), le double de la
///   part de base au cran 5 (R78, S37).
/// </summary>
public sealed partial class DecisionDesJoueurs
{
    public const string MotifAlignement = "alignement", MotifMarquage = "marquage", MotifCouverture = "couverture";

    /// <summary>Le curseur de rôle lu par le marquage (R78).</summary>
    public const string CurseurSerrageMarquage = "serrage_marquage";

    /// <summary>
    /// R77 : l'emplacement du meneur de la ligne défensive parmi les joueurs présents de l'équipe (R22 : le
    /// plus haut « placement_defensif », à égalité le plus petit numéro), ou rien si aucun membre n'est sur le
    /// terrain. Les mêmes joueurs que <see cref="Lignes"/>, qui l'écrit dans l'en-tête.
    /// </summary>
    private static int? EmplacementDuMeneur(PhotoDeLInstant photo, Equipe e)
    {
        // Une situation qui impose la ligne impose aussi son meneur (s'il est sur le terrain).
        if (e.LigneImposee)
        {
            foreach (JoueurVu j in photo.Joueurs)
                if (j.Equipe == e.Nom && EstDeChamp(j) && j.Emplacement == e.MeneurImpose) return e.MeneurImpose;
            return null;
        }
        int? meneur = null;
        long meilleur = long.MinValue;
        // La photo range les joueurs par numéro croissant : « > » garde le plus petit numéro à égalité.
        foreach (JoueurVu j in photo.Joueurs)
        {
            if (j.Equipe != e.Nom || !EstDeChamp(j) || !e.LigneDefensive.Contains(j.Emplacement!.Value)) continue;
            long niveau = j.Attribut("placement_defensif");
            if (niveau > meilleur) { meilleur = niveau; meneur = j.Emplacement; }
        }
        return meneur;
    }

    /// <summary>
    /// R77 : chaque membre de la ligne défensive vise le u de la ligne : celui du meneur d'après R23 et R24 ; en zone
    /// de danger depuis la retouche du 14, le uL de R99 (jamais plus haut que le ballon), meneur compris.
    /// </summary>
    private static void Aligner(double[] u, Equipe e, double uDeLaLigne)
    {
        foreach (int k in e.LigneDefensive) u[k] = uDeLaLigne;
    }

    /// <summary>Vrai si ce joueur est le défenseur désigné de son équipe à ce pas (R75).</summary>
    private bool EstLeDefenseurDesigne(JoueurVu j) =>
        _designationsDuPas[Rang(j.Equipe)] is DesignationVue d && d.NumeroDuDefenseur == j.Numero;

    /// <summary>
    /// R78, dans le repère de l'équipe du marqueur « j » : sa cible (cu ; cv) après R77 devient T + k × (M − T).
    /// X : l'adversaire de champ, autre que le porteur, le plus proche de T (position réelle, état du pas ; à
    /// distance égale, le plus petit numéro), s'il est à « marquage.rayon » ou moins. M : le point à
    /// « marquage.distance » de X sur le segment X – centre du but du marqueur (ce centre, si X en est plus
    /// près). Pour un membre de la ligne, seule la composante v change. Rend la cible, changée ou non.
    /// </summary>
    private (double U, double V) Marquer(PhotoDeLInstant photo, Equipe e, JoueurVu j, int sens, double cu, double cv, bool membreDeLaLigne)
    {
        double k = _d.MarquagePartBase * (1.0 + TactiqueDeLEquipe.S(e.Tactique.Curseur(j.Emplacement!.Value, TactiqueDeLEquipe.RoleDefense, CurseurSerrageMarquage)));
        if (k == 0.0) return (cu, cv);

        bool trouve = false;
        double xu = 0.0, xv = 0.0, plusPetite = double.PositiveInfinity;
        // Parcours par rang, sans énumérateur (mesure du 2026-12-13, P14).
        for (int i = 0; i < photo.Joueurs.Count; i++)
        {
            JoueurVu a = photo.Joueurs[i];
            if (a.Equipe == e.Nom || a.EstGardien || photo.EstPorteur(a)) continue;
            double au = U(sens, a.X), av = V(sens, a.Y);
            // Exact : la racine carrée est croissante et sqrt(x × x) = x ; un carré qui n'est pas plus petit que celui de la
            // plus petite distance donne une distance qui n'est pas plus petite. On ne prend la racine que dans l'autre cas.
            double carre = (cu - au) * (cu - au) + (cv - av) * (cv - av);
            if (carre >= plusPetite * plusPetite) continue;
            double d = Jeu.Noyau.Maths.Racine(carre);
            if (d < plusPetite) { plusPetite = d; xu = au; xv = av; trouve = true; }
        }
        if (!trouve || plusPetite > _d.MarquageRayon) return (cu, cv);

        // Le centre du propre but est (0 ; 0) dans le repère de l'équipe.
        // Le point de marquage : une seule fonction pour R78, R101, R122 et R149 (retouche du CTO, point 2).
        (double mu, double mv) = PointDeMarquage(xu, xv);
        return (membreDeLaLigne ? cu : cu + k * (mu - cu), cv + k * (mv - cv));
    }

    /// <summary>
    /// Une cible de l'équipe sans ballon (ou en possession) avant la dernière étape : ramenée dans le terrain,
    /// mise dans le repère du terrain, avec son allure (R28). Les cibles de l'équipe sans ballon attendent ici
    /// que R79 ait choisi le partenaire qui couvre, puisqu'il faut toutes les connaître.
    /// « Motif0 » : le motif d'avant R78 ; « Role » : le rôle reçu en zone de danger (retouche du 14 ; voir ProtegerLAxe.cs) ;
    /// « Garde » : pour un preneur, le numéro de l'attaquant qu'il garde (R104, point 97 : le seul receveur qu'il lit).
    /// « Serree » : vrai pour le garde de R220 (lot 19, LaGardeSerree.cs) : il court, et aucune règle d'après ne le reprend.
    /// </summary>
    private record struct CibleEnCours(int Indice, JoueurVu Joueur, double U, double V, string Motif, long? Rigueur, bool MembreDeLaLigne, double U0, double V0,
        string Motif0, RoleEnZone Role = RoleEnZone.Aucun, int? Garde = null, int? Ferme = null, bool Serree = false);

    /// <summary>
    /// R79 : si l'équipe a un défenseur désigné parmi ces joueurs, son partenaire de champ qui décide le plus
    /// proche de T0 (sa cible après R78 mesurée jusqu'à T0 ; à égalité, le plus petit numéro) fait la part
    /// « defense.part_couverture » du chemin vers T0. T0 : la cible du désigné après R77, sans R78.
    /// Tâche 2.3c (consigne du CTO, R84) : un joueur éliminé au pas joué n'est pas candidat ; il le redevient quand il redécide.
    /// R112 (tâche 2.4) : « duel », le joueur envoyé au ballon disputé, tient lieu de défenseur désigné (voir CouvrirLeDuel.cs) ;
    /// le défenseur désigné, s'il en existe un, ne couvre pas plus qu'avant. Sans « duel », R79 telle qu'avant, au bit près.
    /// Rend le rang du partenaire choisi dans « enCours », même si sa cible n'a pas bougé, ou −1 (cycle 2.6, lot 1 : le
    /// couvreur n'est pas un joueur du lot, précision 3 de la relecture).
    /// </summary>
    private int Couvrir(List<CibleEnCours> enCours, long pasJoue, EnvoyeVu? duel = null)
    {
        int designe = RangDuCouvert(enCours, duel);
        if (designe < 0) return -1;
        double t0u = enCours[designe].U0, t0v = enCours[designe].V0;

        int partenaire = -1;
        double plusPetite = double.PositiveInfinity;
        // Les cibles en cours suivent l'ordre de la photo, numéros croissants : « < » garde le plus petit à égalité.
        for (int n = 0; n < enCours.Count; n++)
        {
            CibleEnCours c = enCours[n];
            if (n == designe || _sansDecision.Contains((c.Joueur.Equipe, c.Joueur.Numero))) continue;
            // R112 : le défenseur désigné reste exclu (exclusions de R79) ; sans R112, c'est « n == designe » ci-dessus.
            if (duel != null && EstLeDefenseurDesigne(c.Joueur)) continue;
            if (!SansTacleNiDribble && EstElimine(c.Joueur, pasJoue)) continue;
            double d = Distance(c.U, c.V, t0u, t0v);
            if (d < plusPetite) { plusPetite = d; partenaire = n; }
        }
        if (partenaire < 0) return -1;

        CibleEnCours p = enCours[partenaire];
        double nu = p.MembreDeLaLigne ? p.U : p.U + _d.PartCouverture * (t0u - p.U);
        double nv = p.V + _d.PartCouverture * (t0v - p.V);
        if (nu != p.U || nv != p.V) enCours[partenaire] = p with { U = nu, V = nv, Motif = MotifCouverture };
        return partenaire;
    }
}
