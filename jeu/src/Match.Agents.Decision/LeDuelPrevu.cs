using Jeu.Match.Agents.Etat;
using Jeu.Match.Contrat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// Le duel que le porteur prévoit s'il garde le ballon (lot « valeur de la possession », R166 et R167). « Contact » : le
/// pas (1 à m) où le presseur arrive à « tacle.distance », ou rien ; « Presseur » : son numéro, ou rien ; « Pdef » : la
/// chance du défenseur au contact (R83), ou rien sans contact ; « Perte » : Pdef × (1 − Pfaute) si un tacle est prévu,
/// sinon 0. Pour les tests : la photo de contact (le porteur et le défenseur tels que R83 les lit).
/// </summary>
public readonly record struct DuelPrevu(int? Contact, int? Presseur, double? Pdef, double Perte)
{
    /// <summary>p_garde = 1 − perte, sans bornage (aucun contact : 1, comme dans la Physique).</summary>
    public double PGarde => 1.0 - Perte;
    /// <summary>Vrai si le défenseur était arrivé (à l'arrêt) au contact ; rien sans contact.</summary>
    public bool? Arrive { get; init; }
    /// <summary>La photo de contact : le porteur en X(k) à la vitesse de sa course, le défenseur en Y(k) ; rien sans contact.</summary>
    public JoueurVu? PorteurAuContact { get; init; }
    public JoueurVu? DefenseurAuContact { get; init; }
    /// <summary>
    /// Duel prévu « comme le moteur » (reprise du 21/12, DP1 à DP5) : le pas j (1 à m) où le tacle est donné : le test se
    /// fait sur l'état projeté E_{j−1}, le geste est joué au pas j après la photo de la décision. Rien : aucun tacle prévu,
    /// ou ancien duel prévu (qui dit « Contact »).
    /// </summary>
    public int? TacleAuPas { get; init; }
    /// <summary>Duel prévu « comme le moteur » : le numéro de l'adversaire dont le corps arrête la conduite (R155), et le pas de l'arrêt ; rien sinon.</summary>
    public int? ArretPar { get; init; }
    public int? ArretAuPas { get; init; }
    /// <summary>Vrai : ce duel a été prévu « comme le moteur » (les notes écrivent alors « tacle_au_pas » et « arret_par » à la place de « contact »).</summary>
    public bool CommeLeMoteur { get; init; }
    /// <summary>
    /// Lot 62 (R294 ou R295 allumée seulement) : le premier tacle que la fenêtre du tacle a écarté (son pas, la chance du défenseur, la perte), c'est-à-dire ce que le duel prévu aurait rendu sans la règle. Rien sans règle,
    /// ou quand aucun tacle n'est tombé hors de la fenêtre. Les notes du porteur l'écrivent ; aucune décision ne le lit.
    /// </summary>
    public int? LongTacleAuPas { get; init; }
    public double? LongPdef { get; init; }
    public double? LongPerte { get; init; }
}

/// <summary>
/// LE DUEL PRÉVU (lot « valeur de la possession », spécification specs/moteur-de-match/09-lot-valeur-de-la-possession.md,
/// section 2, « Le duel prévu » ; une seule fonction, lue par R166, la conduite, et par R167, l'attente).
///
/// COMPORTEMENT RÉEL REPRODUIT (P3) : un porteur ne perd le ballon en le gardant que si un défenseur l'engage et gagne le
/// duel ; le défenseur non couvert retarde, le défenseur couvert ou dernier engage (fiche tactique 05, T1 et point 3 ;
/// fiche 04, G2, G3 ; chapitre 7, « Duels et défense »). Le porteur lit donc ce que la défense fera : qui vient, jusqu'où
/// (R102), s'il tacle (R80), et avec quelle chance (R83, la formule même de la Physique, ChanceDuDuelAuSol).
/// SANS SOURCE : PV-5 (il ne connaît pas l'agressivité adverse, A = 0), PV-6 (le presseur vient à « tacle.distance » s'il
/// est couvert ou dernier, sinon à « defense.distance_cadrage »), PV-7 (sans désigné, le premier arrivé au point de
/// cadrage, avec sa réaction), PV-8 (vitesse nulle du défenseur arrivé et du porteur qui attend), PV-9 (un seul contact).
/// Aucun tirage, aucune lecture de la tactique adverse.
///
/// REPRISE DU 2026-12-21 (section « Reprise du 21/12 » de la même spécification, DP1 à DP5), interrupteur
/// « DuelPrevuCommeLeMoteur », ÉTEINT PAR DÉFAUT : le duel prévu ci-dessus se trompait (un seul test, porteur supposé lancé,
/// trajectoire qui traverse le défenseur : erreurs E1 à E7). Allumé, le porteur déroule dans sa tête LES MÊMES PAS QUE LE
/// MOTEUR (<see cref="PrevoirCommeLeMoteur"/>) : le test du tacle à chaque pas sur l'état d'avant le pas (la fonction même
/// du désigné, GesteEtCibleDuDesigne), R8 pour lui et pour le défenseur et le corps qui bloque de R155 (les fonctions mêmes
/// de la Physique, rangées dans l'état commun : PasDuJoueur), les autres joueurs là où Π les met (R156). SANS SOURCE après
/// la reprise : PV-5 (A = 0, la seule différence voulue avec le moteur), PV-7 (le défenseur de la décision garde le rôle),
/// PV-9 (un seul tacle lu), PV-11 (les autres suivent Π, pas la Décision entière), PV-12 (le lieu de la conduite suit le
/// moteur jusqu'en D). Éteint : le duel prévu d'avant, au bit près.
/// </summary>
public sealed partial class DecisionDesJoueurs
{
    /// <summary>
    /// Le duel prévu pour le porteur de la scène, qui suit la trajectoire X(k) = P0 + min(vitesse × 0,1 k ; « distanceMax ») ×
    /// (eu ; ev), k = 1 … m, à la vitesse constante vitesse × (eu ; ev) (une attente : vitesse nulle, X(k) = P0).
    /// 1. Le presseur D : le défenseur désigné en place sur le porteur (réaction nulle, sa vitesse de la photo vers le
    ///    porteur) ; sinon l'adversaire de champ au plus petit temps d'accès au point de cadrage (sa réaction, départ arrêté).
    ///    Jamais le gardien, jamais un éliminé (R84), jamais « exclu ». Personne : aucune perte.
    /// 2. δ_k = « tacle.distance » si D est couvert ou dernier (R102, le porteur en X(k)), sinon « defense.distance_cadrage ».
    /// 3. Pas par pas, D avance de d_k (Π, 5) vers X(k), sans s'approcher à moins de δ_k ; il est « arrivé » s'il s'arrête.
    /// 4. Contact : le premier pas où D est à « tacle.distance » ou moins de X(k), ni l'un ni l'autre dans le délai de R84.
    /// 5. Au contact, Pdef = R83 sur la photo de contact ; tacle prévu si Pdef ≥ « tacle.seuil » (A = 0) et D couvert ou
    ///    dernier. 6. Perte = Pdef × (1 − Pfaute) (R82, A = 0). Un seul contact est lu.
    /// </summary>
    private DuelPrevu PrevoirLeDuel(Scene s, double eu, double ev, double vitesse, double distanceMax, int m, JoueurVu? exclu = null)
    {
        int avant = Chrono(CompteursDeLaValeurDeLaPossession.TempsDuDuel);
        DuelPrevu duel = LeDuelDAvantLaReprise(s, eu, ev, vitesse, distanceMax, m, exclu);
        Chrono(avant);
        return duel;
    }

    private DuelPrevu LeDuelDAvantLaReprise(Scene s, double eu, double ev, double vitesse, double distanceMax, int m, JoueurVu? exclu)
    {
        CompteursDeLaValeurDeLaPossession.DuelsPrevus++;
        long pasJoue = s.Photo.Pas + 1;
        Projection pr = ProjectionDe(s);

        // 1. Le presseur.
        int rang = -1;
        double reaction = 0.0, v0 = 0.0;
        if (pr.Designe >= 0 && !ReferenceEquals(pr.Adversaires[pr.Designe].Joueur, exclu) && !EstElimine(pr.Adversaires[pr.Designe].Joueur, pasJoue))
        {
            rang = pr.Designe;
            v0 = VitesseVers(pr.Adversaires[rang], s.U, s.V);
        }
        else
        {
            (double ku, double kv) = PointDeCadrage(s.U, s.V);
            double plusTot = double.PositiveInfinity;
            for (int i = 0; i < pr.Adversaires.Length; i++)
            {
                AdversaireProjete a = pr.Adversaires[i];
                if (a.Joueur.EstGardien || ReferenceEquals(a.Joueur, exclu) || EstElimine(a.Joueur, pasJoue)) continue;
                double acces = AccesDe(a, ku, kv, a.Reaction);
                if (acces < plusTot) { plusTot = acces; rang = i; }
            }
            if (rang >= 0) reaction = pr.Adversaires[rang].Reaction;
        }
        if (rang < 0) return new DuelPrevu(null, null, null, 0.0);
        AdversaireProjete d = pr.Adversaires[rang];

        double yu = d.U, yv = d.V;
        double parcouru = 0.0;
        for (int k = 1; k <= m; k++)
        {
            double avance = vitesse * DureeDuPas * k;
            if (avance > distanceMax) avance = distanceMax;
            double xu = s.U + avance * eu, xv = s.V + avance * ev;
            JoueurVu porteurEnX = s.Porteur with { X = X(s.Sens, xu), Y = Y(s.Sens, xv), Vx = s.Sens * vitesse * eu, Vy = -s.Sens * vitesse * ev };

            // 2. Jusqu'où il vient (R102, lue sur la photo, le porteur en X(k)).
            bool couvert = CouvertOuDernier(s.Photo, d.Joueur, porteurEnX);
            double delta = couvert ? _duels.TacleDistance : _d.DistanceCadrage;

            // 3. Son pas.
            double jusquIci = Course(reaction, v0, d.Acceleration, d.VitesseMax, DureeDuPas * k);
            double dk = jusquIci - parcouru;
            parcouru = jusquIci;
            double g = Distance(xu, xv, yu, yv);
            double pas, reste;
            bool arrive;
            if (g - delta <= 0.0) { pas = 0.0; reste = g; arrive = dk > 0.0; }
            else if (g - delta < dk) { pas = g - delta; reste = delta; arrive = true; }
            else { pas = dk; reste = g - dk; arrive = false; }
            double du = 0.0, dv = 0.0;
            if (g > 0.0) { du = (xu - yu) / g; dv = (xv - yv) / g; }
            yu += pas * du;
            yv += pas * dv;

            // 4. Le contact.
            long pasDuContact = pasJoue + k;
            if (!(reste <= _duels.TacleDistance) || DansLeDelai(s.Porteur, pasDuContact) || DansLeDelai(d.Joueur, pasDuContact) || EstElimine(d.Joueur, pasDuContact))
                continue;

            // 5. La photo de contact et la chance du duel (R83, la fonction de la Physique).
            double vd = arrive ? 0.0 : dk / DureeDuPas;
            JoueurVu defenseurEnY = d.Joueur with { X = X(s.Sens, yu), Y = Y(s.Sens, yv), Vx = s.Sens * vd * du, Vy = -s.Sens * vd * dv };
            EstimationDuDuel estimation = _duels.Chance.Estimer(s.Photo, porteurEnX, defenseurEnY);
            double pdef = estimation.ChanceDuDefenseur;
            double perte = 0.0;
            if (pdef >= _duels.TacleSeuil && couvert)
            {
                // 6. R82, A = 0 : une faute laisse le ballon à l'équipe du porteur.
                double pfaute = Maths.Borner((_possession.FauteBase + (estimation.Angle == EstimationDuDuel.DeDos ? _possession.FautePartDos : 0.0)) * (JeuOuvert.FauteDuRetard ? estimation.Rho : 1.0),
                    _possession.FauteMin, _possession.FauteMax);
                perte = pdef * (1.0 - pfaute);
            }
            return new DuelPrevu(k, d.Joueur.Numero, pdef, perte) { Arrive = arrive, PorteurAuContact = porteurEnX, DefenseurAuContact = defenseurEnY };
        }
        return new DuelPrevu(null, d.Joueur.Numero, null, 0.0);
    }

    // ------------------------------------------------------------------ reprise du 2026-12-21 : le duel prévu « comme le moteur »

    /// <summary>
    /// La borne de sûreté de l'horizon d'une conduite prévue, en pas (R166 réécrite : « 30 pas, 3 s », jamais atteinte sur
    /// « conduite.distance » = 5 m). Une garde de la spécification contre une boucle sans fin, pas un réglage d'équilibre.
    /// </summary>
    public const int BorneDeSureteDuDuelPrevu = 30;

    /// <summary>Tests (DP5) : le porteur et le défenseur D tels que le duel prévu les place après le pas « Pas » (repère du terrain).</summary>
    public readonly record struct EtatPrevu(int Pas, double X, double Y, double Vx, double Vy, (double X, double Y, double Vx, double Vy)? Defenseur);

    /// <summary>Tests (DP5) seulement : quand elle existe, la liste reçoit les états prévus pas par pas. Rien du jeu ne la lit.</summary>
    private List<EtatPrevu>? _etatsDuDuelPrevu;

    /// <summary>Vrai pendant le duel prévu « comme le moteur » : les lectures gardées par photo (R120) se font sans mémoire sur les états projetés.</summary>
    private bool _enPrevisionDuDuel;

    /// <summary>
    /// DP1, le défenseur D du duel prévu, cherché une fois par scène : le joueur (tel que la photo de la décision le montre),
    /// sa désignation (l'option et le partenaire X que lit CiblerLesDefenseursDesignes), ses rangs dans la photo et dans la
    /// projection Π, et ce qu'il fait au premier pas (le test du tacle sur la photo même de la décision est commun à toutes
    /// les options du porteur qui gardent le ballon : E7).
    /// </summary>
    private sealed class DefenseurDuDuel
    {
        public required JoueurVu Joueur { get; init; }
        public required DesignationVue Designation { get; init; }
        public required int RangDansLaPhoto { get; init; }
        public required int RangDansLaProjection { get; init; }
        public (Geste? Tacle, double X, double Y, double Allure)? PremierPas { get; set; }
    }

    /// <summary>
    /// DP1. Le désigné de la photo de la décision en place sur ce porteur, avec sa désignation (celle du pas, que lit
    /// CiblerLesDefenseursDesignes). Sans désigné : celui que la fonction de désignation du moteur choisirait sur cette
    /// photo (R115 ; R75 si R115 est éteinte), SANS ÉCRIRE D'ÉTAT : ni annonce, ni compteur, les deux marques d'écart
    /// remises comme elles étaient (PV-7 réécrit). Jamais le gardien, jamais un éliminé. Personne : rien.
    /// </summary>
    private DefenseurDuDuel? DefenseurDuDuelDe(Scene s)
    {
        if (s.DefenseurDuDuelCherche) return s.DefenseurDuDuel;
        s.DefenseurDuDuelCherche = true;
        PhotoDeLInstant photo = s.Photo;
        string equipe = Autre(s.Equipe.Nom);
        long pasJoue = photo.Pas + 1;
        // La désignation du pas (faite par Designer sur cette photo) ; hors d'un pas préparé, celle que la photo porte.
        DesignationVue? d = _prepare && _pasPrepare == photo.Pas ? _designationsDuPas[Rang(equipe)] : photo.DesignationDe(equipe);
        if (d == null || d.NumeroDuPorteurVu != s.Porteur.Numero || d.NumeroDuDefenseur == null || d.Option == null)
        {
            bool parLaProfondeur = _ecarteParLaProfondeur, fauteDeCouverture = _ecarteFauteDeCouverture;
            try
            {
                if (AccesAuPointEteint) d = Designation(photo, equipe, s.Porteur, pasJoue, sansCompter: true);
                else
                {
                    (JoueurVu? retenu, int rang) = ChoixDeR115(photo, equipe, s.Porteur, pasJoue, null);
                    d = OptionSelonLeRang(photo, s.Porteur, pasJoue, retenu, rang);
                }
            }
            finally
            {
                _ecarteParLaProfondeur = parLaProfondeur;
                _ecarteFauteDeCouverture = fauteDeCouverture;
            }
        }
        if (d.NumeroDuDefenseur is not int numero || d.Option == null) return null;
        // La projection Π range les adversaires dans l'ordre de la photo.
        int rangDansLaProjection = -1;
        for (int i = 0; i < photo.Joueurs.Count; i++)
        {
            JoueurVu j = photo.Joueurs[i];
            if (j.Equipe != equipe) continue;
            rangDansLaProjection++;
            if (j.Numero != numero) continue;
            if (j.EstGardien || EstElimine(j, pasJoue)) return null;
            return s.DefenseurDuDuel = new DefenseurDuDuel { Joueur = j, Designation = d, RangDansLaPhoto = i, RangDansLaProjection = rangDansLaProjection };
        }
        return null;
    }

    /// <summary>Ce que le porteur prévoit, en plus du duel : où et quand le ballon sera joué ensuite (R166 réécrite, PV-12), repère du terrain.</summary>
    private readonly record struct FinDeLaGarde(double X, double Y, int Pas, bool Arrete);

    /// <summary>
    /// LE DUEL PRÉVU « COMME LE MOTEUR » (DP1 à DP4), une seule fonction pour la conduite (R166 réécrite) et pour l'attente
    /// (R167 réécrite). Le porteur de la scène va, par R8, vers (cibleX ; cibleY) (repère du terrain) : le point D de R44 à
    /// « conduite.part_vitesse » de sa vitesse maximale pour une conduite, sa place de la photo pour une attente (la cible
    /// que la Physique donne à TEMPORISER : il freine depuis sa vitesse de la photo). États : E_0 la photo de la décision,
    /// E_j l'état projeté après j pas. Pas par pas, j = 1 … m, dans l'ordre du moteur :
    /// 1. le test du tacle sur E_{j−1} : exactement ce que fait le désigné (GesteEtCibleDuDesigne : R102 puis R80), avec
    ///    A = 0 (PV-5) ; Pdef est celle de R83 sur E_{j−1}, vitesses de E_{j−1} ;
    /// 2. le geste est donné : perte = Pdef × (1 − Pfaute) (R82, A = 0) ; un seul tacle est lu (PV-9), la prévision du duel
    ///    s'arrête ; le défenseur battu est éliminé (R84) : le porteur finit seul sa course (R8), sans corps devant lui ;
    /// 3. sinon les déplacements du pas : le porteur par R8 ; D par R8 vers sa cible du pas, à son allure (R124 compris) ;
    ///    les autres joueurs à leur place dans Π(F_j ; 0,1 j) avec R156, D étant le presseur de Π, remplacé par sa place et
    ///    sa vitesse calculées ici (PV-11) ; puis R155 sur le porteur, adversaires de E_j ;
    /// 4. arrêt par un corps au pas j_b : une conduite finit là, et sa prévision aussi (le test sur E_{j_b} appartient à la
    ///    décision suivante) ; une attente continue (le moteur ne fait que retenir le porteur).
    /// m : pour une conduite, le premier pas où R8 pose le porteur en D, ou j_b, au plus <see cref="BorneDeSureteDuDuelPrevu"/> ;
    /// pour une attente, « decision.periode ». « fin » : le lieu et le pas où le ballon sera joué ensuite (le point d'arrêt
    /// au pas j_b, sinon D au pas m). Aucun tirage, aucun état écrit, aucune lecture de la tactique adverse.
    /// C4 (réduction exacte, R.3) : si ni D ni aucun corps ne peut arriver à portée du porteur pendant l'horizon, rien n'est
    /// déroulé : aucune perte, aucun arrêt, le porteur va seul en D.
    /// </summary>
    private DuelPrevu PrevoirCommeLeMoteur(Scene s, bool conduite, double cibleX, double cibleY, out FinDeLaGarde fin, int? pasDeLAttente = null)
    {
        CompteursDeLaValeurDeLaPossession c = CompteursDeLaValeurDeLaPossession;
        c.DuelsPrevus++;
        int categorie = Chrono(CompteursDeLaValeurDeLaPossession.TempsDuDuel);
        bool avant = _enPrevisionDuDuel;
        // Ce que Π note pour les notes du porteur (le couvreur, le recul de la ligne) est celui du lieu de l'option, pas
        // celui des états projetés du duel : remis comme il était.
        int? couvreur = _couvreurDePi;
        double? recul = _reculDePi;
        _enPrevisionDuDuel = true;
        try
        {
            return DeroulerLeDuel(s, conduite, cibleX, cibleY, out fin, pasDeLAttente) with { CommeLeMoteur = true };
        }
        finally
        {
            _enPrevisionDuDuel = avant;
            _couvreurDePi = couvreur;
            _reculDePi = recul;
            Chrono(categorie);
        }
    }

    /// <summary>
    /// « pasDeLAttente » (R174, lot « jeu ouvert ») : le nombre de pas d'une attente, à la place de « decision.periode » (le
    /// duel d'accueil dure « controle.delai » + « decision.periode » pas) ; rien : « decision.periode ».
    /// R176 (lot « jeu ouvert », éteinte dans le jeu) : une conduite arrêtée par un corps au pas j_b, sans tacle avant, ne
    /// finit plus sa prévision là : elle continue « decision.periode » pas, porteur arrêté (il attend), mêmes points 1 à 3,
    /// depuis E_{j_b}. Un tacle trouvé là est la perte de la conduite ; le lieu reste le point d'arrêt (PV-12).
    /// </summary>
    private DuelPrevu DeroulerLeDuel(Scene s, bool conduite, double cibleX, double cibleY, out FinDeLaGarde fin, int? pasDeLAttente = null)
    {
        PhotoDeLInstant e0 = s.Photo;
        JoueurVu porteur = s.Porteur;
        DefenseurDuDuel? dd = DefenseurDuDuelDe(s);
        int horizon = conduite ? BorneDeSureteDuDuelPrevu : pasDeLAttente ?? (int)_p.Periode;
        double demiLongueur = _longueur / 2.0, demiLargeur = _largeur / 2.0;
        // R61 : en conduite, la vitesse maximale du porteur est multipliée par « conduite.part_vitesse » (même produit que la Physique).
        double vmaxP = _modeleDuTir.VitesseMaximale(porteur) * (conduite ? PartVitesseDeConduite : 1.0);
        double accP = _modeleDuTir.AccelerationMaximale(porteur);

        // La course du porteur seul (R8), pas par pas : c'est sa course vraie tant qu'aucun corps ne l'arrête. m0 : le pas
        // où il est posé sur sa cible (conduite), ou l'horizon.
        Span<double> xs = stackalloc double[horizon + 1], ys = stackalloc double[horizon + 1], vxs = stackalloc double[horizon + 1], vys = stackalloc double[horizon + 1];
        xs[0] = porteur.X; ys[0] = porteur.Y; vxs[0] = porteur.Vx; vys[0] = porteur.Vy;
        int m0 = horizon;
        for (int j = 1; j <= horizon; j++)
        {
            double x = xs[j - 1], y = ys[j - 1], vx = vxs[j - 1], vy = vys[j - 1];
            // Lot 54 (R278, éteinte dans le jeu) : le porteur qui conduit garde une part de son accélération, comme dans la Physique (1,0 : le calcul d'avant, au dernier chiffre).
            PasDuJoueur.Deplacer(vmaxP, accP, _d.PartFreinage, _d.VitesseArretNet, _d.PartDemarrage, conduite ? PartAccelerationDeConduite : 1.0, true, cibleX, cibleY, 1.0, conduite && ConduiteSansFreinage,
                demiLongueur, demiLargeur, ref x, ref y, ref vx, ref vy);
            xs[j] = x; ys[j] = y; vxs[j] = vx; vys[j] = vy;
            if (conduite && x == cibleX && y == cibleY) { m0 = j; break; }
        }
        fin = new FinDeLaGarde(conduite ? cibleX : xs[m0], conduite ? cibleY : ys[m0], m0, false);
        int? numeroDeD = dd?.Joueur.Numero;
        // Lot 62 (R294 et R295, éteintes dans le jeu) : le dernier pas où le tacle prévu d'une conduite est retenu (LeLot62.cs) ; sans règle, aucune limite (la boucle va au bout comme avant).
        int fenetre = int.MaxValue;
        if (conduite && Lot62.UneRegleAllumee)
            fenetre = FenetreDuTacle(porteur, vmaxP, accP, cibleX, cibleY, demiLongueur, demiLargeur);
        (int Pas, double Pdef, double Perte)? horsFenetre = null;

        // Tests (DP5) : quand les états prévus sont demandés, tout est déroulé, sans raccourci ; le duel rendu est le même.
        bool toutDerouler = _etatsDuDuelPrevu != null;
        // Une attente sans défenseur : rien ne peut lui prendre le ballon, et un corps ne fait que le retenir.
        if (dd == null && !conduite && !toutDerouler) return new DuelPrevu(null, null, null, 0.0);
        bool avecLesCorps = DefenseCollective.CorpsQuiBloque && !porteur.EstGardien;
        if (dd == null && !avecLesCorps && !toutDerouler) return new DuelPrevu(null, null, null, 0.0);

        // C4 (exacte) : personne ne peut arriver à portée. Un joueur ne parcourt pas plus, en un pas de R8 ou dans Π, que
        // 0,1 s × la plus grande de sa vitesse de la photo et de sa vitesse maximale (R8 ne fait que rapprocher la vitesse
        // de la vitesse voulue, bornée par la vitesse maximale ; Π : course ≤ vitesse maximale × t).
        Projection pr = ProjectionDe(s);
        if (!toutDerouler && !SansReductionsDeLaPossession && PersonneAPortee(s, pr, dd, xs, ys, m0, conduite, avecLesCorps))
        {
            CompteursDeLaValeurDeLaPossession.DuelsReglesSansDerouler++;
            return new DuelPrevu(null, numeroDeD, null, 0.0);
        }

        long p0 = e0.Pas;
        int rangDuPorteur = RangDansLaPhoto(e0, porteur);
        PhotoDeLInstant e = e0;
        JoueurVu pj = porteur, dj = dd?.Joueur ?? porteur;
        double dx = dj.X, dy = dj.Y, dvx = dj.Vx, dvy = dj.Vy;
        double vmaxD = dd == null ? 0.0 : _modeleDuTir.VitesseMaximale(dd.Joueur), accD = dd == null ? 0.0 : _modeleDuTir.AccelerationMaximale(dd.Joueur);
        double px = porteur.X, py = porteur.Y, pvx = porteur.Vx, pvy = porteur.Vy;
        double cosDevant = Maths.Cosinus(_duels.DribbleAngleDevant * DegresEnRadians);
        // R176 : « enConduite » tombe au choc ; la prévision continue alors jusqu'à « dernierPas », porteur arrêté.
        bool enConduite = conduite;
        int dernierPas = m0;
        int? chocPar = null, chocAuPas = null;
        for (int j = 1; j <= dernierPas; j++)
        {
            // 1. Le test du tacle sur E_{j−1}, et la cible de D pour ce pas.
            if (dd != null)
            {
                (Geste? tacle, double cx, double cy, double allure) = j == 1
                    ? dd.PremierPas ??= CeQueFaitLeDefenseur(e, dj, pj, dd.Designation)
                    : CeQueFaitLeDefenseur(e, dj, pj, dd.Designation);
                if (tacle != null && !(j > fenetre && horsFenetre != null))
                {
                    // 2. R83 sur E_{j−1} (la fonction de la Physique), puis R82 avec A = 0 : une faute laisse le ballon au porteur.
                    EstimationDuDuel estimation = _duels.Chance.Estimer(e, pj, dj);
                    double pdef = estimation.ChanceDuDefenseur;
                    double pfaute = Maths.Borner((_possession.FauteBase + (estimation.Angle == EstimationDuDuel.DeDos ? _possession.FautePartDos : 0.0)) * (JeuOuvert.FauteDuRetard ? estimation.Rho : 1.0),
                        _possession.FauteMin, _possession.FauteMax);
                    // Lot 62 : un tacle après la fenêtre n'est pas retenu ; le premier est gardé pour les notes (ce que la Décision aurait donné sans la règle), la prévision continue, D poursuit sa course.
                    if (j > fenetre) horsFenetre = (j, pdef, pdef * (1.0 - pfaute));
                    else
                    {
                        if (chocPar != null) CompteursDuJeuOuvert.ChocsPrevusAvecTacle++;
                        return new DuelPrevu(null, numeroDeD, pdef, pdef * (1.0 - pfaute)) { TacleAuPas = j, PorteurAuContact = pj, DefenseurAuContact = dj, ArretPar = chocPar, ArretAuPas = chocAuPas };
                    }
                }
                // 3. D, par R8, vers sa cible du pas, à son allure.
                PasDuJoueur.Deplacer(vmaxD, accD, _d.PartFreinage, _d.VitesseArretNet, _d.PartDemarrage, true, cx, cy, allure, false,
                    demiLongueur, demiLargeur, ref dx, ref dy, ref dvx, ref dvy);
            }
            // Dernier pas d'une attente : plus rien n'est lu après son test.
            if (!enConduite && j == dernierPas && !toutDerouler) break;

            // 3. Le porteur, par R8 (sa course seul, tant qu'aucun corps ne l'a retenu) ; les autres, là où Π les met.
            double sx = px, sy = py;
            if (chocPar != null) { }   // R176 : après le choc, le porteur est arrêté, il attend là.
            else if (px == xs[j - 1] && py == ys[j - 1] && pvx == vxs[j - 1] && pvy == vys[j - 1]) { px = xs[j]; py = ys[j]; pvx = vxs[j]; pvy = vys[j]; }
            else
                PasDuJoueur.Deplacer(vmaxP, accP, _d.PartFreinage, _d.VitesseArretNet, _d.PartDemarrage, conduite ? PartAccelerationDeConduite : 1.0, true, cibleX, cibleY, 1.0, conduite && ConduiteSansFreinage,
                    demiLongueur, demiLargeur, ref px, ref py, ref pvx, ref pvy);
            PhotoDeLInstant pi = Projeter(s, pr, U(s.Sens, px), V(s.Sens, py), DureeDuPas * j, porteur, null, dd?.RangDansLaProjection ?? -1, 0.0, true, out _);
            List<JoueurVu> joueurs = pi.Joueurs as List<JoueurVu> ?? new List<JoueurVu>(pi.Joueurs);
            if (dd != null)
            {
                dj = dd.Joueur with { X = dx, Y = dy, Vx = dvx, Vy = dvy };
                joueurs[dd.RangDansLaPhoto] = dj;
            }

            // R155 : le porteur ne traverse pas un adversaire devant lui (adversaires de E_j, gardien compris, non éliminés).
            int? arretePar = null;
            if (avecLesCorps)
            {
                double ax = px - sx, ay = py - sy;
                double longueur = Maths.Racine(ax * ax + ay * ay);
                if (longueur != 0.0)
                {
                    double premier = double.PositiveInfinity;
                    foreach (JoueurVu a in joueurs)
                    {
                        if (a.Equipe == porteur.Equipe || EstElimine(a, p0 + j)) continue;
                        if (!PasDuJoueur.CorpsQuiArrete(sx, sy, px, py, ax, ay, longueur, a.X, a.Y, _possession.CorpsRayon, cosDevant, out double t)) continue;
                        if (t < premier) { premier = t; arretePar = a.Numero; }
                    }
                    if (arretePar != null)
                    {
                        px = sx + premier * ax;
                        py = sy + premier * ay;
                        pvx = 0.0;
                        pvy = 0.0;
                    }
                }
            }
            // Tests (DP5) : l'état prévu après ce pas, à comparer à la photo du moteur au même pas.
            _etatsDuDuelPrevu?.Add(new EtatPrevu(j, px, py, pvx, pvy, dd == null ? null : (dx, dy, dvx, dvy)));
            // 4. Une conduite arrêtée par un corps finit là, et sa prévision aussi.
            if (arretePar != null && enConduite)
            {
                fin = new FinDeLaGarde(px, py, j, true);
                // R176 : sans défenseur du duel, personne ne peut tacler dans les pas ajoutés : rien de plus à lire.
                if (!JeuOuvert.SuiteDuChoc || dd == null) return AvecLeTacleHorsFenetre(new DuelPrevu(null, numeroDeD, null, 0.0) { ArretPar = arretePar, ArretAuPas = j }, horsFenetre);
                CompteursDuJeuOuvert.ChocsPrevus++;
                enConduite = false;
                chocPar = arretePar;
                chocAuPas = j;
                dernierPas = j + (int)_p.Periode;
            }
            // Posé en D (ou dernier pas de la suite du choc) : le test suivant appartient à la décision suivante.
            if (j == dernierPas) break;
            pj = porteur with { X = px, Y = py, Vx = pvx, Vy = pvy };
            joueurs[rangDuPorteur] = pj;
            e = pi with { Pas = p0 + j, Joueurs = joueurs, Ballon = pi.Ballon with { X = px, Y = py } };
        }
        return AvecLeTacleHorsFenetre(new DuelPrevu(null, numeroDeD, null, 0.0) { ArretPar = chocPar, ArretAuPas = chocAuPas }, horsFenetre);
    }

    /// <summary>Lot 62 : le duel prévu rendu, avec, pour les notes, le premier tacle que la fenêtre a écarté (rien sans règle, ni quand aucun tacle n'est tombé hors fenêtre).</summary>
    private static DuelPrevu AvecLeTacleHorsFenetre(DuelPrevu duel, (int Pas, double Pdef, double Perte)? horsFenetre) =>
        horsFenetre is { } h ? duel with { LongTacleAuPas = h.Pas, LongPdef = h.Pdef, LongPerte = h.Perte } : duel;

    /// <summary>DP2, 1 et 3 : ce que fait le défenseur D sur cet état, face au porteur, avec A = 0 (PV-5) : la fonction même du moteur.</summary>
    private (Geste? Tacle, double X, double Y, double Allure) CeQueFaitLeDefenseur(PhotoDeLInstant e, JoueurVu d, JoueurVu porteur, DesignationVue designation)
    {
        (Geste? tacle, double x, double y, double allure, _) = GesteEtCibleDuDesigne(e, d, porteur, designation, Zone(e, e.SensDe(d.Equipe)), enVol: false, agressiviteSupposee: 0.0);
        return (tacle, x, y, allure);
    }

    private static int RangDansLaPhoto(PhotoDeLInstant photo, JoueurVu joueur)
    {
        for (int i = 0; i < photo.Joueurs.Count; i++)
            if (photo.Joueurs[i].Equipe == joueur.Equipe && photo.Joueurs[i].Numero == joueur.Numero) return i;
        throw new InvalidOperationException($"Le duel prévu : le joueur {joueur.Equipe}{joueur.Numero} n'est pas dans la photo : défaut du moteur.");
    }

    /// <summary>
    /// C4 : vrai si, pendant tout l'horizon, ni D ne peut être à « tacle.distance » du porteur à un test, ni aucun
    /// adversaire à « corps.rayon » de son chemin. Borne VRAIE PAR CONSTRUCTION : après k pas, un joueur est à
    /// k × 0,1 s × max(sa vitesse de la photo ; sa vitesse maximale) au plus de sa place de la photo (R8 : la vitesse d'un
    /// pas est entre la vitesse d'avant et la vitesse voulue, qui ne dépasse pas la vitesse maximale ; R9 ne fait que
    /// raccourcir ; Π : chaque course est bornée par vitesse maximale × t). La marge d'un milliardième couvre l'arrondi.
    /// Le test du pas j lit E_{j−1} (k = j − 1) ; le corps du pas j est lu sur E_j (k = j), contre le segment du pas.
    /// </summary>
    private bool PersonneAPortee(Scene s, Projection pr, DefenseurDuDuel? dd, ReadOnlySpan<double> xs, ReadOnlySpan<double> ys, int m0, bool conduite, bool avecLesCorps)
    {
        const double marge = 1.0 + 1e-9, epsilon = 1e-9;
        if (dd != null)
        {
            JoueurVu d = dd.Joueur;
            double vite = PlusGrandeVitesse(d, _modeleDuTir.VitesseMaximale(d));
            for (int j = 1; j <= m0; j++)
            {
                double atteint = vite * DureeDuPas * (j - 1) * marge + epsilon;
                if (!(Distance(d.X, d.Y, xs[j - 1], ys[j - 1]) - atteint > _duels.TacleDistance)) return false;
            }
        }
        if (!avecLesCorps) return true;
        int dernier = conduite ? m0 : m0 - 1;
        foreach (AdversaireProjete a in pr.Adversaires)
        {
            JoueurVu q = a.Joueur;
            double vmax = _modeleDuTir.VitesseMaximale(q);
            double vite = PlusGrandeVitesse(q, vmax > a.VitesseMax ? vmax : a.VitesseMax);
            for (int j = 1; j <= dernier; j++)
            {
                double atteint = vite * DureeDuPas * j * marge + epsilon;
                double pas = Distance(xs[j - 1], ys[j - 1], xs[j], ys[j]);
                if (!(Distance(q.X, q.Y, xs[j - 1], ys[j - 1]) - atteint - pas * marge > _possession.CorpsRayon)) return false;
            }
        }
        return true;
    }

    private static double PlusGrandeVitesse(JoueurVu j, double vmax)
    {
        double w = Maths.Racine(j.Vx * j.Vx + j.Vy * j.Vy);
        return w > vmax ? w : vmax;
    }

    /// <summary>
    /// R166 réécrite : le duel prévu d'une conduite vers le point D de R44, (du ; dv) dans le repère du porteur. La cible est
    /// celle que la Physique calcule pour le geste CONDUIRE (R61) : place de la photo + « conduite.distance » × direction,
    /// la direction étant celle que le geste portera (mêmes opérations, même ordre). « lu, lv, t » : le lieu et le moment où
    /// le ballon sera joué ensuite (PV-12) : le point d'arrêt B au temps 0,1 j_b s'il y a arrêt, sinon D au temps 0,1 m.
    /// </summary>
    private DuelPrevu DuelDeLaConduiteCommeLeMoteur(Scene s, double du, double dv, out double lu, out double lv, out double t)
    {
        double gx = s.Sens * (du - s.U), gy = -s.Sens * (dv - s.V);
        double longueur = Maths.Racine(gx * gx + gy * gy);
        lu = du;
        lv = dv;
        t = 0.0;
        if (!(longueur > 0.0)) return new DuelPrevu(null, null, null, 0.0);
        DuelPrevu duel = PrevoirCommeLeMoteur(s, true, s.Porteur.X + _p.ConduiteDistance * gx / longueur, s.Porteur.Y + _p.ConduiteDistance * gy / longueur, out FinDeLaGarde fin);
        t = DureeDuPas * fin.Pas;
        if (fin.Arrete)
        {
            lu = U(s.Sens, fin.X);
            lv = V(s.Sens, fin.Y);
        }
        return duel;
    }

    /// <summary>R167 réécrite : le duel prévu d'une attente : le porteur suit R8 vers sa place de la photo (la cible de TEMPORISER), pendant « decision.periode » pas.</summary>
    private DuelPrevu DuelDeLAttenteCommeLeMoteur(Scene s) => PrevoirCommeLeMoteur(s, false, s.Porteur.X, s.Porteur.Y, out _);

    /// <summary>R166 : le duel prévu d'une conduite du porteur de la scène dans la direction (cu ; cv), de longueur 1 : v_c = « conduite.part_vitesse » × sa vitesse maximale, sur « conduite.distance », m = plafond(t_D / 0,1).</summary>
    private DuelPrevu DuelDeLaConduite(Scene s, double cu, double cv)
    {
        double vc = PartVitesseDeConduite * _modeleDuTir.VitesseMaximale(s.Porteur);
        if (!(vc > 0.0)) return new DuelPrevu(null, null, null, 0.0);
        // Le nombre de pas entiers qui couvre t_D (à 10⁻⁹ pas près), sans la fonction du langage (résultat égal sur toute machine).
        double pas = _p.ConduiteDistance / vc / DureeDuPas - 1e-9;
        int m = (int)pas;
        if (m < pas) m++;
        return PrevoirLeDuel(s, cu, cv, vc, _p.ConduiteDistance, m);
    }

    /// <summary>R167 : le duel prévu d'une attente. Interrupteur de la reprise éteint : le porteur reste en P0, à l'arrêt, pendant « decision.periode » pas ; allumé : <see cref="DuelDeLAttenteCommeLeMoteur"/>.</summary>
    private DuelPrevu DuelDeLAttente(Scene s) => DuelCommeLeMoteur ? DuelDeLAttenteCommeLeMoteur(s) : PrevoirLeDuel(s, 0.0, 0.0, 0.0, 0.0, (int)_p.Periode);

    /// <summary>
    /// Tests (S112, S113, S117) : le duel prévu d'une conduite du porteur vers le but (« versLeBut ») ou d'une attente, sur
    /// cette photo ; l'interrupteur de la reprise dit lequel des deux duels prévus répond.
    /// </summary>
    public DuelPrevu DuelPrevuPour(PhotoDeLInstant photo, JoueurVu porteur, bool conduiteVersLeBut)
    {
        Preparer(photo);
        Scene s = Regarder(photo, porteur);
        if (!conduiteVersLeBut) return DuelDeLAttente(s);
        (double bu, double bv) = VersLeBut(s.U, s.V);
        if (DuelCommeLeMoteur) return DuelDeLaConduiteCommeLeMoteur(s, s.U + _p.ConduiteDistance * bu, s.V + _p.ConduiteDistance * bv, out _, out _, out _);
        return DuelDeLaConduite(s, bu, bv);
    }

    /// <summary>
    /// Ce que le duel prévu « comme le moteur » dit d'une option qui garde le ballon, pour les tests (DP5). « Direction » :
    /// celle que le geste CONDUIRE porterait, repère du terrain (rien pour l'attente) ; « Lieu » et « T » : où et quand le
    /// ballon sera joué ensuite (repère du terrain, secondes) ; « Arrete » : le lieu est un point d'arrêt par un corps.
    /// </summary>
    public sealed record GardePrevue(string Option, DuelPrevu Duel, (double X, double Y)? Direction, double LieuX, double LieuY, double T, bool Arrete,
        IReadOnlyList<EtatPrevu> Etats);

    /// <summary>
    /// Tests (DP5) : pour chaque option du porteur qui garde le ballon sur cette photo (les conduites de R44 et de R147 qui
    /// restent sur le terrain, puis la temporisation), le duel prévu « comme le moteur », quel que soit l'interrupteur.
    /// Les mêmes fonctions que la décision : rien n'est recopié.
    /// </summary>
    public IReadOnlyList<GardePrevue> GardesPrevuesCommeLeMoteur(PhotoDeLInstant photo, JoueurVu porteur)
    {
        Preparer(photo);
        Scene s = Regarder(photo, porteur);
        var gardes = new List<GardePrevue>();
        foreach ((string option, double cu, double cv) in DirectionsDeConduite(s))
        {
            double du = s.U + _p.ConduiteDistance * cu, dv = s.V + _p.ConduiteDistance * cv;
            if (du < 0.0 || du > _longueur || dv < -_largeur / 2.0 || dv > _largeur / 2.0) continue;
            double gx = s.Sens * (du - s.U), gy = -s.Sens * (dv - s.V);
            double longueur = Maths.Racine(gx * gx + gy * gy);
            _etatsDuDuelPrevu = new List<EtatPrevu>();
            DuelPrevu duel = PrevoirCommeLeMoteur(s, true, porteur.X + _p.ConduiteDistance * gx / longueur, porteur.Y + _p.ConduiteDistance * gy / longueur, out FinDeLaGarde fin);
            gardes.Add(new GardePrevue(option, duel, (gx, gy), fin.X, fin.Y, DureeDuPas * fin.Pas, fin.Arrete, _etatsDuDuelPrevu));
        }
        _etatsDuDuelPrevu = new List<EtatPrevu>();
        DuelPrevu attente = PrevoirCommeLeMoteur(s, false, porteur.X, porteur.Y, out FinDeLaGarde finDeLAttente);
        gardes.Add(new GardePrevue(OptionTemporisation, attente, null, finDeLAttente.X, finDeLAttente.Y, DureeDuPas * finDeLAttente.Pas, false, _etatsDuDuelPrevu));
        _etatsDuDuelPrevu = null;
        return gardes;
    }
}
