using Jeu.Match.Agents.Etat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// Lot « jeu ouvert » du 2026-12-22 (R174 à R185 ; spécification specs/moteur-de-match/11-lot-jeu-ouvert.md), côté
/// Décision. TOUTES ÉTEINTES DANS LE JEU : un interrupteur par règle (<see cref="InterrupteursDuJeuOuvert"/>), éteint =
/// le code d'avant, au bit près. Aucun réglage nouveau, aucun tirage nouveau.
///
/// Où chaque règle est écrite :
/// - R174, la réception disputée (le duel d'accueil) : LaReceptionDisputee.cs, lue par ValeurDuJeu.cs et ValeurDeLaPossession.cs ;
/// - R175, l'espace devant soi vaut le terrain gagné : ValeurDuJeu.cs (CourseLibre) ;
/// - R176, la suite du choc : LeDuelPrevu.cs (DeroulerLeDuel) ;
/// - R177, le centre vers un partenaire : LeCentreVersUnPartenaire.cs, lue par LePorteurDecide.cs et ValeurDeLaPossession.cs ;
/// - R179, les appels dans la surface : ce fichier (<see cref="AppelsDansLaSurface"/>), lue par DecisionDesJoueurs.Cibles ;
/// - R180, le défenseur qui retarde ralentit : ce fichier (<see cref="RetardQuiRalentit"/>), lue par GesteEtCibleDuDesigne ;
/// - R181, le suivant sort : ce fichier (<see cref="LeSuivantSort"/>), lue par Designer (cas « g ») ;
/// - R182, le tacle sur la situation, et R184, le dernier engage : TaclerEtDribbler.cs (TacleSelonR80) ;
/// - R183, la faute du retard : la Physique (DuelsAuSol.cs) et, pour la prévision, LeDuelPrevu.cs.
/// R178 (la tête au but) et R185 (le tir en première touche) NE SONT PAS CODÉES : leurs réglages n'ont pas de valeur
/// (questions 1 et 2 posées à la Recherche). Le moteur refuse de les allumer.
/// </summary>
public sealed partial class DecisionDesJoueurs
{
    /// <summary>Les interrupteurs du lot « jeu ouvert », tels que le moteur les règle. Tous éteints dans le jeu.</summary>
    public InterrupteursDuJeuOuvert JeuOuvert { get; init; } = InterrupteursDuJeuOuvert.Eteints;

    /// <summary>Les compteurs hors journal du lot (le même objet que celui de la Physique, si le moteur le donne).</summary>
    public CompteursDuJeuOuvert CompteursDuJeuOuvert { get; init; } = new();

    // ------------------------------------------------------------------ R180 : retarder, c'est ralentir le porteur

    /// <summary>
    /// R180, les conditions lues sur la photo, pour le désigné « j » qui retarde déjà (ni couvert ni dernier, R102) : il
    /// n'est pas dépassé (R106), il est à « approche.distance » ou moins du porteur (borne comprise), et le porteur avance
    /// vers lui (sa vitesse projetée sur la direction porteur → j est strictement positive). Son allure est alors plafonnée
    /// à « placement.allure_base » par <see cref="GesteEtCibleDuDesigne"/>.
    /// </summary>
    public bool RetardQuiRalentit(PhotoDeLInstant photo, JoueurVu j, JoueurVu porteur)
    {
        if (EstDepasse(photo, j, porteur)) return false;
        double dx = j.X - porteur.X, dy = j.Y - porteur.Y;
        if (Distance(j.X, j.Y, porteur.X, porteur.Y) > _sortie.ApprocheDistance) return false;
        return porteur.Vx * dx + porteur.Vy * dy > 0.0;
    }

    // ------------------------------------------------------------------ R181 : quand le désigné est battu, le suivant sort

    /// <summary>R181, 3 : le joueur que le cas « g » a désigné en dernier, par équipe (A, B), et le porteur qu'il tenait ; rien sinon.</summary>
    private readonly (int Porteur, int Defenseur)?[] _sortiParLeCasG = new (int, int)?[2];

    /// <summary>
    /// R181, le cas « g » de la désignation, lu après les cas (a) à (f), (e) et (d) du pas, sur la désignation « faite » qu'ils
    /// laissent (rien, personne, ou un désigné D), pour l'équipe « equipe » face au porteur de champ « porteur » qui TIENT le
    /// ballon. Rend la désignation nouvelle, ou rien si rien ne change.
    /// 2. Relais au contact : un joueur J qui peut être désigné, non dépassé, est à « tacle.distance » ou moins du porteur
    ///    (borne comprise) alors que D manque, est dépassé ou est plus loin que cette distance : J devient le désigné, à ce
    ///    pas (le plus proche ; à égalité, le plus petit numéro).
    /// 1. Porteur que personne ne tient (aucun désigné, ou désigné dépassé) : parmi les joueurs qui peuvent être désignés
    ///    (R75) et ne sont PAS dépassés (R106), sur la mesure de R115 (point de cadrage), SANS rayon de sortie : le plus
    ///    petit k ; à égalité, le désigné en place, puis la plus courte course, puis le plus petit numéro. Hors de la ligne
    ///    défensive d'abord ; un membre de la ligne seulement si aucun autre n'a de mesure, et s'il respecte R123 (R119 ne lui
    ///    est pas appliquée). Personne : rien ne change.
    /// 3. Un désigné que ce cas a choisi, toujours non dépassé et que la désignation du pas vient de lâcher, est gardé.
    /// Option « cadrage », sans partenaire X, dans les deux cas. Jamais un dépassé, jamais un éliminé (R75), un seul désigné.
    /// Sans effet quand R115 est éteinte (la mesure manque).
    /// LECTURE (signalée au rapport) : la spécification écrit le cas « g » après (f) ; il est lu ici sur le résultat du pas,
    /// pour que le porteur soit tenu dès le premier pas (S129) même quand le cas (a), (b) ou (c) n'a trouvé personne.
    /// </summary>
    private DesignationVue? LeSuivantSort(PhotoDeLInstant photo, string equipe, JoueurVu porteur, DesignationVue? faite, DesignationVue? avant, long pasJoue)
    {
        if (AccesAuPointEteint || !photo.EstPorteur(porteur) || porteur.EstGardien) return null;
        JoueurVu? d = faite?.NumeroDuDefenseur is int n ? Chercher(photo, equipe, n) : null;
        if (d != null && !PeutEtreDesigne(d, pasJoue)) d = null;
        bool tenu = d != null && !EstDepasse(photo, d, porteur);
        // 2. Le relais au contact.
        if (!(tenu && Distance(d!.X, d.Y, porteur.X, porteur.Y) <= _duels.TacleDistance))
        {
            JoueurVu? relais = null;
            double plusPres = double.PositiveInfinity;
            foreach (JoueurVu j in photo.Joueurs)
            {
                if (j.Equipe != equipe || j.Numero == d?.Numero || !PeutEtreDesigne(j, pasJoue) || EstDepasse(photo, j, porteur)) continue;
                double distance = Distance(j.X, j.Y, porteur.X, porteur.Y);
                if (distance <= _duels.TacleDistance && distance < plusPres) { relais = j; plusPres = distance; }
            }
            if (relais != null)
            {
                CompteursDuJeuOuvert.RelaisAuContact++;
                return new DesignationVue(pasJoue, porteur.Numero, relais.Numero, DesignationDuDefenseur.Cadrage, null);
            }
        }
        if (tenu) return null;
        // 3. Celui que ce cas avait sorti sur ce porteur, lâché par la désignation du pas et toujours non dépassé, est gardé.
        if (_sortiParLeCasG[Rang(equipe)] is (int p0, int d0) && p0 == porteur.Numero && avant?.NumeroDuDefenseur == d0 && avant.NumeroDuPorteurVu == porteur.Numero
            && Chercher(photo, equipe, d0) is JoueurVu garde && PeutEtreDesigne(garde, pasJoue) && !EstDepasse(photo, garde, porteur))
            return new DesignationVue(pasJoue, porteur.Numero, d0, DesignationDuDefenseur.Cadrage, null);
        // 1. Le suivant : hors de la ligne d'abord.
        int? enPlace = avant?.NumeroDuPorteurVu == porteur.Numero ? avant.NumeroDuDefenseur : null;
        JoueurVu? retenu = null;
        foreach (bool deLaLigne in new[] { false, true })
        {
            long kRetenu = long.MaxValue;
            double courseRetenue = double.PositiveInfinity;
            // La photo range les joueurs par numéro croissant : un ex aequo parfait garde le plus petit numéro.
            foreach (JoueurVu j in photo.Joueurs)
            {
                if (j.Equipe != equipe || !PeutEtreDesigne(j, pasJoue) || EstMembreDeLaLigne(j) != deLaLigne || EstDepasse(photo, j, porteur)) continue;
                if (AccesMemorise(photo, j, porteur) is not AccesAuPointDeCadrage a) continue;
                if (deLaLigne && EcartDeLaSortie(photo, j, porteur) == 'p') continue;        // R123
                bool mieux;
                if (retenu == null) mieux = true;
                else if (a.Pas != kRetenu) mieux = a.Pas < kRetenu;
                else if ((j.Numero == enPlace) != (retenu.Numero == enPlace)) mieux = j.Numero == enPlace;
                else mieux = a.Course < courseRetenue;
                if (!mieux) continue;
                retenu = j;
                kRetenu = a.Pas;
                courseRetenue = a.Course;
            }
            if (retenu != null) break;
        }
        if (retenu == null) return null;
        CompteursDuJeuOuvert.DesignationsDuSuivant++;
        return new DesignationVue(pasJoue, porteur.Numero, retenu.Numero, DesignationDuDefenseur.Cadrage, null);
    }

    // ------------------------------------------------------------------ R179 : attaquer la surface

    /// <summary>R179, 1 : les repères des Lois du jeu que visent les appels : la profondeur de la surface de but (5,5 m), le point de penalty (11 m), le demi-écart des poteaux (3,66 m). Pas des réglages.</summary>
    public const double DistanceDuPointDePenalty = 11.0;

    /// <summary>
    /// R179, « attaquer la surface » : quand un joueur de champ de l'équipe « e » TIENT le ballon sur l'aile, dans le dernier
    /// tiers (la condition de R146, 1, lue sur la place du ballon (ub ; vb), repère de l'équipe), trois points sont visés,
    /// σ étant le signe de v du ballon : le premier poteau (L − 5,5 ; σ × 3,66), le retrait (L − 11 ; 0), le second poteau
    /// (L − 5,5 ; −σ × 3,66) ; chaque u est plafonné par R26 (« limite » : la ligne de hors-jeu moins
    /// « placement.marge_hors_jeu »). Dans cet ordre, chaque point prend, parmi les joueurs de champ restants, celui qui a
    /// la plus courte durée de course jusqu'à lui (R7, départ arrêté) ; à égalité, le plus petit numéro. Exclus : le
    /// porteur, les membres de sa ligne défensive, un joueur sans décision. Moins de trois joueurs : les premiers points
    /// seulement. Relu à chaque pas, sans mémoire. Rend, par rang de la photo, le point du joueur (repère de l'équipe) ;
    /// rien si la condition est fausse.
    /// COMPORTEMENT RÉEL REPRODUIT : sur un ballon d'aile, les attaquants occupent le premier poteau, le point de penalty
    /// et le second poteau (spécification, section 2). SANS SOURCE : J11-6 (trois joueurs, ces trois points, la ligne
    /// défensive qui reste).
    /// </summary>
    private (double U, double V)?[]? AppelsDansLaSurface(PhotoDeLInstant photo, Equipe e, int sens, double ub, double vb, double limite)
    {
        // Le ballon de référence des appels : celui que tient le joueur large (R179) ; avec R255, aussi celui d'une passe en vol vers l'aile (point visé), dont le passeur et le
        // receveur ne sont pas appelés. « exclu » : le porteur ; « exclu2 » : le partenaire visé par la passe en vol, ou -1.
        int exclu, exclu2 = -1;
        if (photo.Ballon.Etat == BallonSurLeTerrain.Tenu && photo.Ballon.EquipeDuPorteur == e.Nom && photo.RemiseAJouer == null)
        {
            // R255 (lot 42, éteinte dans le jeu) : le joueur large qui tient le ballon un peu avant le dernier tiers lance déjà les appels.
            if (!SurLAileDansLeDernierTiers(ub, vb) && !(Lot42.AppelsAnticipes && SurLAileAvantLeDernierTiers(ub, vb))) return null;
            if (Chercher(photo, e.Nom, photo.Ballon.NumeroDuPorteur) is not JoueurVu porteur || porteur.EstGardien) return null;
            exclu = porteur.Numero;
        }
        else if (Lot42.AppelsAnticipes && PasseVersLAile(photo, e, sens) is (double pu, double pv, int passeur, int vise))
        {
            // R255 : la passe est en l'air vers un joueur large du dernier tiers (ou à « appel.avance_m » avant) : les attaquants partent sans attendre qu'il ait le ballon.
            ub = pu;
            vb = pv;
            exclu = passeur;
            exclu2 = vise;
        }
        else return null;
        double sigma = vb > 0.0 ? 1.0 : -1.0;
        (double U, double V)[] points =
        {
            (_longueur - ProfondeurDeLaSurfaceDeBut, sigma * DemiLargeurDuBut),
            (_longueur - DistanceDuPointDePenalty, 0.0),
            (_longueur - ProfondeurDeLaSurfaceDeBut, -sigma * DemiLargeurDuBut),
        };
        (double U, double V)?[]? appels = null;
        int envoyes = 0;
        foreach ((double pu0, double pv) in points)
        {
            double pu = pu0 > limite ? limite : pu0;
            double px = X(sens, pu), py = Y(sens, pv);
            int retenu = -1;
            double plusCourte = double.PositiveInfinity;
            // La photo range les joueurs par numéro croissant : « < » garde le plus petit numéro à égalité.
            for (int i = 0; i < photo.Joueurs.Count; i++)
            {
                JoueurVu j = photo.Joueurs[i];
                if (j.Equipe != e.Nom || !EstDeChamp(j) || j.Numero == exclu || j.Numero == exclu2 || appels?[i] != null) continue;
                if (e.LigneDefensive.Contains(j.Emplacement!.Value) || _sansDecision.Contains((j.Equipe, j.Numero))) continue;
                double duree = DureeDeCourseDe(j, Distance(j.X, j.Y, px, py));
                if (duree < plusCourte) { plusCourte = duree; retenu = i; }
            }
            if (retenu < 0) break;
            (appels ??= new (double, double)?[photo.Joueurs.Count])[retenu] = (pu, pv);
            envoyes++;
        }
        if (envoyes > 0)
        {
            CompteursDuJeuOuvert.PasAvecAppels++;
            CompteursDuJeuOuvert.JoueursEnAppel += envoyes;
        }
        return appels;
    }
}
