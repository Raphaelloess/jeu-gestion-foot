using Jeu.Match.Agents.Etat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// Cycle 2.6, lot 1 (R116 à R118, 2026-12-16) : les compteurs de la fermeture des lignes, comptés pendant le jeu, jamais
/// écrits dans le journal (comme ceux de R115). Des signaux, jamais des cibles. Comptés seulement lot allumé (R116).
/// </summary>
public sealed class CompteursDeLaFermeture
{
    /// <summary>(a) Joueurs-pas dont la cible finale de la Décision porte le motif « ombre », « marquage », « coupe_ligne » (les deux équipes).</summary>
    public long JoueursPasOmbre { get; internal set; }
    public long JoueursPasMarquage { get; internal set; }
    public long JoueursPasCoupeLigne { get; internal set; }

    /// <summary>Le nombre d'équipes-pas où le lot a joué (une équipe sans ballon, ballon en jeu, hors zone ou dans la bande d'entrée).</summary>
    public long EquipesPas { get; internal set; }

    /// <summary>(b) Menaces vues, menaces fermées (prises par un joueur du lot, ou déjà fermées), dont déjà fermées par R118.</summary>
    public long MenacesVues { get; internal set; }
    public long MenacesFermees { get; internal set; }
    public long MenacesDejaFermees { get; internal set; }

    /// <summary>(c) Menaces restées ouvertes faute de candidat (R117).</summary>
    public long MenacesOuvertes { get; internal set; }

    /// <summary>
    /// (d) Relais (précision 7 de la relecture) : une menace prise au pas k − 1 par J et au pas k par J' ≠ J, même équipe.
    /// À côté, la lecture « par joueur » : un joueur du lot dont la menace change d'un pas au suivant (gain ou perte compris).
    /// </summary>
    public long Relais { get; internal set; }
    public long ChangementsParJoueur { get; internal set; }

    /// <summary>Les règles allumées pendant ce match (pour l'affichage).</summary>
    public bool Ombre { get; internal set; }
    public bool Repartition { get; internal set; }
    public bool DejaFermees { get; internal set; }
}

/// <summary>
/// FERMER LES LIGNES DE PASSE (cycle 2.6, lot 1 : spécification specs/moteur-de-match/02-cycle-2-6-lot-1-fermeture-des-lignes.md,
/// R116 à R118, avec les 11 précisions de la relecture technique du 2026-12-16 et la décision de Raphaël sur R118).
/// Comportement réel reproduit (fiche recherche/tactique/08, A1 à A4, A8, A10 ; fiche 02, D5, D6) : un défenseur ferme une
/// passe en se plaçant SUR la ligne qui va du porteur au receveur (ombre de couverture), plutôt que collé au receveur ; les
/// joueurs se partagent les passes vers l'avant, la plus dangereuse d'abord ; une ligne déjà fermée par le corps d'un
/// partenaire n'en demande pas un second. Fiabilité : forte pour le sens, aucune mesure.
///
/// QUI (« les joueurs du lot ») : dans l'équipe sans ballon (R17), ballon en jeu, hors mise en place, ses joueurs de champ
/// qui décident, hors ligne défensive (R22), qui ne sont ni le défenseur désigné, ni son couvreur (celui que R79 choisit à ce
/// pas, même s'il n'a pas bougé), ni le joueur envoyé au ballon disputé (R112), ni envoyés au ballon par R57, ni en
/// anticipation (R105), ni éliminés (R84).
///
/// LES MENACES : tout adversaire de champ autre que celui qui tient le ballon, pas hors-jeu au sens où le passeur l'écarte
/// (R37, R62 : la même limite que LimiteDuHorsJeuDeLaPasse, depuis le ballon), dont le point que viserait le passeur
/// D_X = X + vitesse × |X − B| / « passe.vitesse_estimee » a un gain g = V(D_X) − V(B) &gt; 0, V étant la carte de R34 de
/// l'équipe en possession. B : la position au sol du ballon. Rangées par g décroissant, puis par numéro.
///
/// R116 (le geste) : sur le segment [B, D_X] de longueur L, la partie tenable va de « defense.distance_cadrage » de B à
/// « ombre.distance_receveur » de D_X (aucune si L est plus court que les deux). S0 : son point le plus proche de la place
/// visée T (après R77) ; la ligne passe dans la zone du joueur si |T − S0| ≤ « ombre.rayon ». S1 : le point à
/// « ombre.distance_receveur » de D_X. Point d'ombre S = S0 + σ (S1 − S0), σ = (1 + s(serrage_marquage)) / 2.
/// R117 (le partage), sans mémoire : pour chaque menace, dans l'ordre, si R118 la dit déjà fermée on passe ; sinon elle va au
/// joueur du lot encore libre, qui a la ligne dans sa zone et arrive le PREMIER à son point d'ombre (course départ arrêté,
/// vitesse et accélération maximales de R7, sans réaction : la mesure de R115 du 15 ; à égalité, le plus petit numéro).
/// Aucun rôle « le plus proche » n'est posé d'avance. Les joueurs du lot restés libres visent T, sans R78 (ils équilibrent).
/// R118 (DÉCISION DE RAPHAËL DU 2026-12-16, point G) : une ligne est « déjà fermée » quand le passeur la jugerait fermée,
/// avec la même fonction de lecture que depuis 2.2f (LaLigneDePasse : f = 1 pour ce corps, immobile à sa cible du pas),
/// sans valeur nouvelle. Les corps : le désigné (sa cible finale du pas, R76, R98, R102, calculée d'avance sans la changer),
/// le couvreur (après R79), les membres de la ligne qui décident (après R78), et les joueurs du lot déjà servis (leur S).
/// En zone de danger, bande d'entrée (0 ≤ h &lt; 1) : pas de couvreur exclu (R79 n'y joue pas) ; la cible de base d'un joueur
/// du lot vaut C117 + h (C78 − C117), avant les preneurs, le couvreur de R101 et les fermeurs de R100. À h = 1, le lot ne
/// joue pas : tout est au bit près comme sans lui.
///
/// MOTIF : « ombre » pour un joueur posé sur une ligne ; la trame porte alors « ferme_la_ligne_de » (le numéro de l'adversaire).
/// LE HASARD : aucun tirage. LA MÉMOIRE : aucune (seuls les compteurs hors journal se souviennent du pas d'avant).
///
/// Quel réglage tactique change quel comportement (tests/Match.Agents.Decision/TestsDeLaFermetureDesLignes.cs, S65) :
/// - curseur « serrage_marquage » (rôle défense), pour les joueurs du lot : où, sur la ligne, le joueur se tient : près de
///   sa zone au cran 1 (S0), au milieu au cran 3, à « ombre.distance_receveur » du receveur au cran 5 (S1). Pour la ligne
///   défensive, il garde le sens de R78.
/// - curseur « rigueur_replacement » : l'allure (R28), inchangée.
///
/// POUR L'ALLUMER (éteint par défaut dans le jeu, point B de la spécification) : un interrupteur par règle,
/// <see cref="AvecOmbreDeCouverture"/> (R116), <see cref="AvecRepartitionDesLignes"/> (R117),
/// <see cref="AvecLignesDejaFermees"/> (R118), réglés par le moteur (MoteurAgents), par l'option
/// « --avec-fermeture-des-lignes » de « ./simu match » (les trois), ou par la clé « regles_allumees » d'une situation
/// (« ombre_de_couverture », « repartition_des_lignes », « lignes_deja_fermees »). R117 et R118 sans R116, ou R118 sans
/// R117, n'ont aucun effet. Tout éteint : rien ne se calcule, les empreintes sont celles d'avant.
/// </summary>
public sealed partial class DecisionDesJoueurs
{
    public const string MotifOmbre = EtatDuMatch.MotifOmbre;

    /// <summary>R116, l'ombre de couverture. Éteinte par défaut (le jeu ne l'allume pas) ; R78 pour tous, comme avant.</summary>
    public bool AvecOmbreDeCouverture { get; init; }

    /// <summary>R117, le partage des menaces. Éteinte (avec R116 allumée) : chacun pour soi, chaque joueur du lot ferme la ligne de la menace au plus grand g qui passe dans sa zone.</summary>
    public bool AvecRepartitionDesLignes { get; init; }

    /// <summary>R118, pas de doublon. Éteinte (avec R116 et R117 allumées) : une ligne déjà fermée par un partenaire est fermée une seconde fois.</summary>
    public bool AvecLignesDejaFermees { get; init; }

    /// <summary>Les compteurs du lot depuis la construction de cette Décision (un match, une situation). Rien n'est compté lot éteint.</summary>
    public CompteursDeLaFermeture CompteursDeLaFermeture { get; } = new();

    private readonly ReglagesDeLOmbre _ombre;

    /// <summary>Une menace : l'adversaire X, son point visé D dans le repère de l'équipe qui défend (Du ; Dv), la longueur L de [B, D], son gain g, et ce qu'il faut à R118 (repère de l'équipe du passeur).</summary>
    private sealed record Menace(JoueurVu X, double Du, double Dv, double L, double G, double XuP, double XvP, double DuP, double DvP);

    /// <summary>
    /// Ce que le lot a fait pour une équipe à un pas (pour les compteurs) : menaces vues, déjà fermées, ouvertes, et qui a pris
    /// quoi (numéro de la menace → numéro du joueur). « EnBande » : calculé dans la bande d'entrée de la zone de danger
    /// (0 &lt; h &lt; 1), où les preneurs, le couvreur de R101 et les fermeurs de R100 passent après le lot.
    /// </summary>
    private sealed record BilanDuLot(string Equipe, bool EnBande, int Vues, int DejaFermees, int Ouvertes, SortedDictionary<int, int> Prises);

    private readonly BilanDuLot?[] _bilansDuPas = new BilanDuLot?[2];
    private readonly SortedDictionary<int, int>?[] _prisesDuPasPrecedent = new SortedDictionary<int, int>?[2];
    private readonly long[] _pasDuBilanPrecedent = { long.MinValue, long.MinValue };

    /// <summary>
    /// R116 à R118 pour l'équipe « e » (repère « sens »), sur les cibles en cours : remplace la cible des joueurs du lot. Hors
    /// zone, après R79 (« couvreur » : son rang, ou −1) ; dans la bande d'entrée de la zone de danger, avant les preneurs.
    /// L'appelant ne l'appelle que lot allumé, équipe sans ballon, ballon en jeu, hors mise en place, et pas à h = 1.
    /// </summary>
    private void FermerLesLignes(List<CibleEnCours> enCours, PhotoDeLInstant photo, Equipe e, int sens, ZoneDeDanger zone, int couvreur, EnvoyeVu? duel, long pasJoue)
    {
        // Le lot : rangs dans « enCours ».
        int couvert = RangDuCouvert(enCours, duel);
        var lot = new List<int>(enCours.Count);
        for (int n = 0; n < enCours.Count; n++)
        {
            CibleEnCours c = enCours[n];
            if (c.MembreDeLaLigne || n == couvreur || n == couvert || EstLeDefenseurDesigne(c.Joueur) || !PeutEtreDesigne(c.Joueur, pasJoue)) continue;
            lot.Add(n);
        }

        List<Menace> menaces = LesMenaces(photo, e, sens);
        double bu = U(sens, photo.Ballon.X), bv = V(sens, photo.Ballon.Y);

        // R117 (ou chacun pour soi) : qui ferme quoi. « prises » : rang dans enCours → (menace, point d'ombre).
        var prises = new SortedDictionary<int, (Menace M, double Su, double Sv)>();
        int dejaFermees = 0, ouvertes = 0;
        if (AvecRepartitionDesLignes)
        {
            // R118 : les corps déjà placés, dans le repère de l'équipe du passeur, avec leur joueur (ses attributs : réaction et course, comme le passeur les lit).
            List<(JoueurVu J, double U, double V)>? corps = null;
            if (AvecLignesDejaFermees)
            {
                int sensP = -sens;
                corps = new List<(JoueurVu, double, double)>();
                if (CibleDuDesignePourR118(photo, e.Nom) is (JoueurVu d, double dx, double dy)) corps.Add((d, U(sensP, dx), V(sensP, dy)));
                if (couvreur >= 0) corps.Add(CorpsEnCours(enCours[couvreur], sens));
                for (int n = 0; n < enCours.Count; n++)
                {
                    CibleEnCours c = enCours[n];
                    if (!c.MembreDeLaLigne || n == couvreur || EstLeDefenseurDesigne(c.Joueur) || !PeutEtreDesigne(c.Joueur, pasJoue)) continue;
                    corps.Add(CorpsEnCours(c, sens));
                }
            }
            var libres = new List<int>(lot);
            foreach (Menace m in menaces)
            {
                if (corps != null && DejaFermee(m, photo, sens, corps)) { dejaFermees++; continue; }
                int retenu = -1;
                double plusTot = double.PositiveInfinity, su = 0.0, sv = 0.0;
                // « libres » suit l'ordre de la photo, numéros croissants : « < » garde le plus petit numéro à égalité.
                foreach (int n in libres)
                {
                    if (PointDOmbre(enCours[n], m, bu, bv, e) is not (double pu, double pv)) continue;
                    JoueurVu j = enCours[n].Joueur;
                    double duree = DureeDeCourse.DepartArrete(Distance(U(sens, j.X), V(sens, j.Y), pu, pv),
                        CapaciteDeCourse.Maximale(_d.AccelerationPlancher, _d.AccelerationEtendue, j.Attribut("acceleration")),
                        CapaciteDeCourse.Maximale(_d.VitessePlancher, _d.VitesseEtendue, j.Attribut("vitesse")));
                    if (duree < plusTot) { plusTot = duree; retenu = n; su = pu; sv = pv; }
                }
                if (retenu < 0) { ouvertes++; continue; }
                prises[retenu] = (m, su, sv);
                libres.Remove(retenu);
                if (corps != null)
                {
                    int sensP = -sens;
                    corps.Add((enCours[retenu].Joueur, U(sensP, X(sens, su)), V(sensP, Y(sens, sv))));
                }
            }
        }
        else
        {
            // R117 éteinte : chacun pour soi, la menace au plus grand g qui passe dans sa zone ; R118 n'a plus d'objet.
            foreach (int n in lot)
                foreach (Menace m in menaces)
                    if (PointDOmbre(enCours[n], m, bu, bv, e) is (double pu, double pv)) { prises[n] = (m, pu, pv); break; }
        }

        foreach (int n in lot)
        {
            CibleEnCours c = enCours[n];
            bool prise = prises.TryGetValue(n, out (Menace M, double Su, double Sv) p);
            // C117 : le point d'ombre, ou T (la place visée après R77, sans R78) pour un joueur resté libre.
            double cu = prise ? p.Su : c.U0, cv = prise ? p.Sv : c.V0;
            string motif = prise ? MotifOmbre : c.Motif0;
            if (zone.EnZone && zone.H > 0.0)
            {
                // Bande d'entrée (h < 1, assuré par l'appelant) : C = C117 + h × (C78 − C117).
                cu += zone.H * (c.U - cu);
                cv += zone.H * (c.V - cv);
                if (!prise && (cu != c.U0 || cv != c.V0)) motif = c.Motif;
            }
            enCours[n] = c with { U = cu, V = cv, Motif = motif, Ferme = prise ? p.M.X.Numero : null };
        }

        var parMenace = new SortedDictionary<int, int>();
        foreach (KeyValuePair<int, (Menace M, double Su, double Sv)> kv in prises) parMenace[kv.Value.M.X.Numero] = enCours[kv.Key].Joueur.Numero;
        _bilansDuPas[Rang(e.Nom)] = new BilanDuLot(e.Nom, zone.EnZone && zone.H > 0.0, menaces.Count, dejaFermees, ouvertes, parMenace);
    }

    /// <summary>Un corps de R118 (couvreur, membre de la ligne) : sa cible en cours, du repère de son équipe à celui du passeur, par le repère du terrain.</summary>
    private (JoueurVu J, double U, double V) CorpsEnCours(CibleEnCours c, int sens) =>
        (c.Joueur, U(-sens, X(sens, c.U)), V(-sens, Y(sens, c.V)));

    /// <summary>
    /// Les menaces (section 3 de la spécification), rangées par g décroissant puis numéro croissant. Le point visé et le gain
    /// se calculent dans le repère de l'équipe du passeur, avec les formules mêmes du passeur (PointDeLaPasse, ValeurDuLieu,
    /// LimiteDuHorsJeuDeLaPasse) ; D est aussi donné dans le repère de l'équipe qui défend, pour la géométrie de R116.
    /// </summary>
    private List<Menace> LesMenaces(PhotoDeLInstant photo, Equipe e, int sens, (double X, double Y, int Exclu)? attendu = null)
    {
        int sensP = -sens;
        // « attendu » (R126, lecture 6, pour R120 seulement) : pendant le vol d'une passe attendue, le ballon est lu en W et le
        // receveur visé n'est pas une menace (il sera le porteur). Sans lui : le ballon et le porteur de la photo, comme avant.
        double ballonX = attendu?.X ?? photo.Ballon.X, ballonY = attendu?.Y ?? photo.Ballon.Y;
        double bP = U(sensP, ballonX), bvP = V(sensP, ballonY);
        double bu = U(sens, ballonX), bv = V(sens, ballonY);

        // R62 lue par la fonction même du passeur (LimiteDuHorsJeuDeLaPasse), depuis le ballon : pas de hors-jeu sur une touche
        // ou un six mètres, ni avec moins de deux adversaires (les joueurs de l'équipe qui défend, gardien compris).
        bool sansHorsJeu = photo.RemiseAJouer is RemiseAJouerVue r && r.Sorte is RemiseTouche or RemiseSixMetres;
        double limite = LimiteDuHorsJeuDeLaPasse(bP, sansHorsJeu, photo.Joueurs.Where(j => j.Equipe == e.Nom).Select(j => U(sensP, j.X)));

        var menaces = new List<Menace>();
        double vB = ValeurDuLieu(bP, bvP);
        foreach (JoueurVu x in photo.Joueurs)
        {
            if (x.Equipe == e.Nom || x.EstGardien || photo.EstPorteur(x) || x.Numero == attendu?.Exclu) continue;
            double xu = U(sensP, x.X), xv = V(sensP, x.Y);
            if (xu > limite) continue;
            (double du, double dv) = PointDeLaPasse(bP, bvP, sensP, x, xu, xv);
            double g = ValeurDuLieu(du, dv) - vB;
            if (!(g > 0.0)) continue;
            // Le même D dans le repère de l'équipe qui défend.
            (double ddu, double ddv) = PointDeLaPasse(bu, bv, sens, x, U(sens, x.X), V(sens, x.Y));
            var m = new Menace(x, ddu, ddv, Distance(bu, bv, ddu, ddv), g, xu, xv, du, dv);
            // Rangement par g décroissant, puis par numéro (la photo suit les numéros croissants : on n'insère que devant un g strictement plus petit).
            int rang = menaces.Count;
            while (rang > 0 && menaces[rang - 1].G < g) rang--;
            menaces.Insert(rang, m);
        }
        return menaces;
    }

    /// <summary>
    /// R116 : le point d'ombre S du joueur sur la ligne vers la menace, dans le repère de son équipe, ou rien si la ligne est
    /// trop courte ou ne passe pas dans sa zone. T : sa place visée après R77, sans R78 (U0 ; V0).
    /// </summary>
    private (double U, double V)? PointDOmbre(CibleEnCours c, Menace m, double bu, double bv, Equipe e)
    {
        double dc = _d.DistanceCadrage, dr = _ombre.DistanceReceveur, l = m.L;
        if (l < dc + dr || l <= 0.0) return null;
        double eu = (m.Du - bu) / l, ev = (m.Dv - bv) / l;
        double t = Maths.Borner((c.U0 - bu) * eu + (c.V0 - bv) * ev, dc, l - dr);
        double s0u = bu + eu * t, s0v = bv + ev * t;
        // « ombre.rayon » à 0 : personne n'a de ligne dans sa zone (section 4).
        if (!(_ombre.Rayon > 0.0) || Distance(c.U0, c.V0, s0u, s0v) > _ombre.Rayon) return null;
        double s1u = bu + eu * (l - dr), s1v = bv + ev * (l - dr);
        double sigma = (1.0 + TactiqueDeLEquipe.S(e.Tactique.Curseur(c.Joueur.Emplacement!.Value, TactiqueDeLEquipe.RoleDefense, CurseurSerrageMarquage))) / 2.0;
        return (s0u + sigma * (s1u - s0u), s0v + sigma * (s1v - s0v));
    }

    /// <summary>
    /// R118 (décision de Raphaël du 2026-12-16) : la menace est-elle déjà fermée par l'un de ces corps ? Oui si le passeur, avec
    /// ce corps immobile à sa cible du pas, lirait f = 1 sur la passe au sol vers D (LaLigneDePasse, 2.2f corrigée le 15 : la
    /// même trajectoire, la même rencontre du receveur, les mêmes points lus). Un corps collé au receveur ne ferme rien : il
    /// pèse sur la réception (pr), pas sur la ligne. Repère de l'équipe du passeur.
    /// </summary>
    private bool DejaFermee(Menace m, PhotoDeLInstant photo, int sens, List<(JoueurVu J, double U, double V)> corps)
    {
        if (corps.Count == 0) return false;
        double bP = U(-sens, photo.Ballon.X), bvP = V(-sens, photo.Ballon.Y);
        if (Distance(bP, bvP, m.DuP, m.DvP) <= 0.0) return false;
        PassePrevue passe = LaLigneDePasse.Prevoir(_ligne, bP, bvP, m.DuP, m.DvP, AdversaireDeLaLigne(m.X, m.XuP, m.XvP));
        foreach ((JoueurVu j, double u, double v) in corps)
            if (LaLigneDePasse.FermetureDUnAdversaire(_ligne, passe, AdversaireDeLaLigne(j, u, v)).F >= 1.0) return true;
        return false;
    }

    /// <summary>
    /// R118, test (12) : la lecture d'un corps seul, pour les tests. Vrai si R118 dit la ligne du ballon vers le receveur
    /// « déjà fermée » par le joueur « corps » posé en (x ; y) (repère du terrain).
    /// </summary>
    public bool LigneFermeeParUnCorps(PhotoDeLInstant photo, JoueurVu receveur, JoueurVu corps, double x, double y)
    {
        Equipe defense = Trouver(corps.Equipe);
        int sens = photo.SensDe(corps.Equipe);
        foreach (Menace m in LesMenaces(photo, defense, sens))
            if (m.X.Numero == receveur.Numero)
                return DejaFermee(m, photo, sens, new List<(JoueurVu, double, double)> { (corps, U(-sens, x), V(-sens, y)) });
        // Pas une menace (hors-jeu, g ≤ 0) : le lot ne la regarde pas ; on lit la ligne quand même, D comme le passeur.
        int sensP = -sens;
        double bP = U(sensP, photo.Ballon.X), bvP = V(sensP, photo.Ballon.Y), xu = U(sensP, receveur.X), xv = V(sensP, receveur.Y);
        (double du, double dv) = PointDeLaPasse(bP, bvP, sensP, receveur, xu, xv);
        var hors = new Menace(receveur, 0.0, 0.0, 0.0, 0.0, xu, xv, du, dv);
        return DejaFermee(hors, photo, sens, new List<(JoueurVu, double, double)> { (corps, U(sensP, x), V(sensP, y)) });
    }

    /// <summary>
    /// La cible finale du défenseur désigné de « equipe » à ce pas (R76, R98, R102 : la même que CiblerLesDefenseursDesignes
    /// posera, précision 4 de la relecture), dans le repère du terrain, calculée d'avance sans rien changer ; rien sans désigné.
    /// </summary>
    private (JoueurVu J, double X, double Y)? CibleDuDesignePourR118(PhotoDeLInstant photo, string equipe)
    {
        if (_designationsDuPas[Rang(equipe)] is not DesignationVue d || d.NumeroDuDefenseur is not int numero || d.Option == null) return null;
        // R126.5 : pendant le vol de la passe attendue, le porteur de la désignation est R*.
        if (PorteurDeLaDesignation(photo, equipe, d, out bool enVol) is not JoueurVu porteur) return null;
        if (Chercher(photo, equipe, numero) is not JoueurVu j) return null;
        // L'option du pas : celle de la désignation, sauf qu'un « pressing » ni couvert ni dernier cadre (R102), comme dans
        // CiblerLesDefenseursDesignes ; OptionDuPas fait ce même test (et rien d'autre : ni tacle, ni état changé).
        string option = OptionDuPas(photo, j, porteur, d);
        (double x, double y, _) = CibleDuPas(photo, j, porteur, option, d, Zone(photo, photo.SensDe(equipe)), enVol);
        return (j, x, y);
    }

    /// <summary>Les prises du bilan dont le joueur a, dans sa cible finale du pas, le motif « ombre » sur la même menace.</summary>
    private int PrisesTenuesALaFin(PhotoDeLInstant photo, BilanDuLot b)
    {
        int tenues = 0;
        for (int i = 0; i < photo.Joueurs.Count && i < _cibles.Length; i++)
        {
            JoueurVu j = photo.Joueurs[i];
            if (j.Equipe != b.Equipe || _cibles[i] is not Cible c || c.Motif != MotifOmbre || c.Ferme is not int menace) continue;
            if (b.Prises.TryGetValue(menace, out int qui) && qui == j.Numero) tenues++;
        }
        return tenues;
    }

    /// <summary>Les compteurs (a) à (d), sur les cibles finales du pas et le bilan du dernier calcul des cibles. Lot allumé seulement.</summary>
    private void CompterLaFermeture(PhotoDeLInstant photo)
    {
        CompteursDeLaFermeture c = CompteursDeLaFermeture;
        c.Ombre = true;
        c.Repartition = AvecRepartitionDesLignes;
        c.DejaFermees = AvecRepartitionDesLignes && AvecLignesDejaFermees;
        foreach (Cible? cible in _cibles)
        {
            if (cible is not Cible x) continue;
            if (x.Motif == MotifOmbre) c.JoueursPasOmbre++;
            else if (x.Motif == MotifMarquage) c.JoueursPasMarquage++;
            else if (x.Motif == DesignationDuDefenseur.CoupeLigne) c.JoueursPasCoupeLigne++;
        }
        for (int r = 0; r < 2; r++)
        {
            BilanDuLot? b = _bilansDuPas[r];
            if (b == null) { _prisesDuPasPrecedent[r] = null; continue; }
            c.EquipesPas++;
            c.MenacesVues += b.Vues;
            c.MenacesDejaFermees += b.DejaFermees;
            // Retouche R3 du CTO (2026-12-16) : dans la bande d'entrée, une prise peut être remplacée après le lot (preneurs,
            // couvreur de R101, fermeurs de R100) ; elle ne compte comme fermée que si la cible finale du joueur porte encore
            // le motif « ombre » sur cette menace. Hors zone, le lot passe après R78 et R79 : les prises comptent comme avant.
            c.MenacesFermees += b.DejaFermees + (b.EnBande ? PrisesTenuesALaFin(photo, b) : b.Prises.Count);
            c.MenacesOuvertes += b.Ouvertes;
            if (_prisesDuPasPrecedent[r] is SortedDictionary<int, int> avant && _pasDuBilanPrecedent[r] == photo.Pas - 1)
            {
                foreach (KeyValuePair<int, int> kv in b.Prises)
                    if (avant.TryGetValue(kv.Key, out int qui) && qui != kv.Value) c.Relais++;
                // Par joueur : sa menace (ou rien) au pas d'avant et à ce pas.
                var menaceDe = new SortedDictionary<int, int>();
                foreach (KeyValuePair<int, int> kv in b.Prises) menaceDe[kv.Value] = kv.Key;
                var menaceDAvant = new SortedDictionary<int, int>();
                foreach (KeyValuePair<int, int> kv in avant) menaceDAvant[kv.Value] = kv.Key;
                foreach (KeyValuePair<int, int> kv in menaceDe)
                    if (!menaceDAvant.TryGetValue(kv.Key, out int m) || m != kv.Value) c.ChangementsParJoueur++;
                foreach (KeyValuePair<int, int> kv in menaceDAvant)
                    if (!menaceDe.ContainsKey(kv.Key)) c.ChangementsParJoueur++;
            }
            _prisesDuPasPrecedent[r] = b.Prises;
            _pasDuBilanPrecedent[r] = photo.Pas;
        }
    }
}
