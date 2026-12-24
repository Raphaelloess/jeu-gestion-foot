using Jeu.Match.Agents.Etat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// LOT 18, « valeur du centre » (R219 ; specs/moteur-de-match/18-lot-valeur-du-centre.md, section 3). ÉTEINTE DANS LE JEU ;
/// sans effet sans R141 (le lieu lit la défense), R177 (le centre vise un partenaire) et R206 (« tete_au_but », avec la
/// chance du tir unique). Un seul interrupteur pour les deux parties.
///
/// COMPORTEMENT RÉEL REPRODUIT : le centreur juge son centre sur ce que fera le ballon (un défenseur sous le vol le coupe,
/// un attaquant seul le reçoit), puis sur ce que fera celui qui le reçoit : 59,7 % des centres complétés mènent à un tir
/// direct (fiche 14, fait 7), la tête au but se prend au centre de la surface (fiche 12, T1, T2). Sources : spécification,
/// section 2, C1 à C7.
///
/// PARTIE A, la réussite (<see cref="ReussiteDuCentre"/>). Le centreur fait la somme sur les vols possibles, la Physique
/// en tire un seul.
/// A1. Les 14 × 14 nœuds de R133 (mêmes poids). Pour chaque nœud (z1 ; z2), le vol de R53 : direction tournée de z1 ×
///     « passe.erreur_angle » × « passe.lobee_facteur_erreur » × E, longueur d × (1 + z2 × « passe.lobee_erreur_distance »
///     × E), à « passe.lobee_vitesse » ; E est celui de R51 (un seul exemplaire, le modèle du tir).
/// A2. Où peut être un joueur au temps τ : il continue sa course (place + vitesse × τ), puis corrige après sa réaction avec
///     la course de R57 (départ arrêté) ; sa distance totale ne dépasse jamais vitesse maximale × τ. Il COUVRE un point s'il
///     peut y être, au rayon de contact près : les tests de contact sont ceux de la Physique (<see cref="ContactsDuVol"/>),
///     appelés avec le centre de sa course et un rayon agrandi de ce qu'il peut corriger.
/// A3. Le long du vol, pas par pas, le premier fait termine le vol : pied (R58 ; rayon « surpris » avant la fin de la
///     réaction), tête disputée (R85, R170), tête seule de l'envoyé d'un ballon disputé (R57, R108, R109), gardien adverse
///     (R70), sortie (R63), partenaire signalé hors-jeu qui touche le premier (R62) ; sinon, le premier au point de chute
///     (le plus petit temps d'accès de R57).
/// A4. Les parts : p_tête et p_pied (J le premier), p_autre (un autre partenaire), p_perdu = 1 − les trois ; p = p_tête +
///     p_pied + p_autre. Aucun plancher, aucun plafond, AUCUN COEFFICIENT.
///
/// PARTIE B, la valeur (<see cref="ValeurDuReceveurDuCentre"/>).
/// B1. J de la tête : c_tête, la meilleure tête au but de J posé en Z_J sur Π(Z_J, t), ballon à sa hauteur de tête, erreur
///     lue sur « timing » ; c_remise, la chance de tir de J2 sur la même Π (0 sans J2, ou J2 hors de
///     « duel_aerien.portee_tete ») ; c_tête &gt; c_remise : Q_tête = c_tête + (1 − c_tête) × reste (R168) ; sinon Q_remise.
/// B2. J du pied : la plus grande de Q(Z_J, t + « controle.delai ») (R141, R174 comprise) et de Q_remise.
/// B3. Un autre partenaire : la carte de fond B(Z_J).
/// Note = p_tête × Q_tête + p_pied × Q_pied + p_autre × B(Z_J) − w × p_perdu × Qadv(Z_J).
///
/// LECTURES SIGNALÉES (la spécification ne tranche pas ; À VALIDER) :
/// - A2 : « place + vitesse × τ » est lu pour toute la durée du vol (l'exemple « l'autre bouge » : 5 m plus loin au temps
///   du ballon), la correction s'ajoutant autour ; la réaction compte en pas entiers, comme la Physique la compte ;
/// - A3, tête disputée : dans chaque équipe, le joueur retenu est celui qui a le plus de marge pour être au point (L18-2 :
///   « celui qui atteint le point le premier ») ; à égalité, le premier de la photo ;
/// - A3, égalité de deux équipes au même point (pied) ou au point de chute : moitié chacune (la Physique tire à pile ou face) ;
/// - A3 : seul le gardien ADVERSE est lu (la ligne « Gardien adverse » du tableau) ; le centreur redevient un joueur comme
///   les autres après « controle.delai_passeur » ;
/// - B1 : J2 est celui de R146, 3 (le plus proche de la place de J) ; sa distance à J se mesure depuis Z_J ; sa chance de
///   tir est calculée comme la Physique la calcule pour R206 (les candidats du tir du porteur) ;
/// - B1 : V(c) est écrit avec le reste de R168 même si R168 est éteinte (la spécification l'écrit ainsi).
/// SANS SOURCE : L18-1 à L18-11 de la spécification. Aucun tirage, aucun réglage nouveau, aucune mémoire.
/// </summary>
public sealed partial class DecisionDesJoueurs
{
    /// <summary>L'interrupteur du lot 18 (R219), tel que le moteur le règle. Éteint dans le jeu.</summary>
    public InterrupteursDuLot18 Lot18 { get; init; } = InterrupteursDuLot18.Eteints;

    /// <summary>
    /// R170 telle que la Physique la joue (chantier 5) : le centreur lit la hauteur de tête de chaque joueur comme le moteur
    /// la lira (R219, A3 et B1). Lue seulement par R219 ; éteinte par défaut.
    /// </summary>
    public InterrupteursDesContactsEtDuels ContactsEtDuelsDeLaPhysique { get; init; } = InterrupteursDesContactsEtDuels.Eteints;

    /// <summary>Tests seulement : sans la réduction exacte de la partie A (les joueurs trop loin d'un vol écartés d'avance). Le résultat est le même.</summary>
    public bool SansReductionDuCentre { get; set; }

    /// <summary>R219 allumée et ses trois règles exigées aussi (R141, R177, R206 avec la chance du tir unique).</summary>
    private bool ValeurDuCentreLue =>
        Lot18.ValeurDuCentre && ValeurDuJeu.LitLaDefense && JeuOuvert.CentreVersUnPartenaire && JeuOuvert.TeteAuBut && TirEtGardien.ChanceDuTirUnique;

    /// <summary>Hauteur du but (spécification, « Le terrain ») : une donnée fixe, la même que celle de la Physique (R70).</summary>
    private const double HauteurDuBut = 2.44;

    /// <summary>Les valeurs que R219 relit pour suivre le vol comme la Physique : toutes existent déjà, aucune n'est nouvelle.</summary>
    private sealed class ReglagesDuVolDuCentre
    {
        public static readonly IReadOnlyList<string> ReglagesLus = new[]
        {
            "ballon.gravite", "ballon.hauteur_pied", "ballon.hauteur_tete", "passe.erreur_angle", "passe.lobee_facteur_erreur",
            "passe.lobee_erreur_distance", "gardien_provisoire.portee", "duel_aerien.portee_tete", "chasse.marge_lobee", "controle.delai_passeur",
        };

        public double Gravite { get; }
        public double HauteurPied { get; }
        public double HauteurTete { get; }
        public double ErreurAngle { get; }
        public double LobeeFacteurErreur { get; }
        public double LobeeErreurDistance { get; }
        public double GardienPortee { get; }
        public double PorteeTete { get; }
        public double MargeLobee { get; }
        public long DelaiPasseur { get; }

        public ReglagesDuVolDuCentre(LecteurDeReglages r)
        {
            // Aucun contrôle ici : la Physique contrôle ces réglages et refuse en clair une valeur sans sens.
            Gravite = r.Demander("ballon.gravite");
            HauteurPied = r.Demander("ballon.hauteur_pied");
            HauteurTete = r.Demander("ballon.hauteur_tete");
            ErreurAngle = r.Demander("passe.erreur_angle");
            LobeeFacteurErreur = r.Demander("passe.lobee_facteur_erreur");
            LobeeErreurDistance = r.Demander("passe.lobee_erreur_distance");
            GardienPortee = r.Demander("gardien_provisoire.portee");
            PorteeTete = r.Demander("duel_aerien.portee_tete");
            MargeLobee = r.Demander("chasse.marge_lobee");
            DelaiPasseur = (long)r.Demander("controle.delai_passeur");
        }
    }

    private readonly ReglagesDuVolDuCentre _volDuCentre;

    /// <summary>R219, A4 : les quatre parts d'un centre. « P » = tête + pied + autre : ce que le journal compte « reçu ».</summary>
    public readonly record struct PartsDuCentre(double Tete, double Pied, double Autre, double Perdu)
    {
        public double P => Tete + Pied + Autre;
    }

    /// <summary>Un joueur tel que la partie A le lit, dans le repère du terrain : sa place et sa vitesse de la photo, sa réaction, sa course, sa hauteur de tête.</summary>
    private sealed class JoueurDuVol
    {
        public required JoueurVu Vu { get; init; }
        public required bool Attaque { get; init; }
        public required bool Porteur { get; init; }
        public required double Reaction { get; init; }
        public required long PasDeReaction { get; init; }
        public required double Acceleration { get; init; }
        public required double VitesseMax { get; init; }
        public required double Allure { get; init; }
        public required double Plafond { get; init; }
    }

    /// <summary>R170 comme la Physique : la hauteur jusqu'à laquelle ce joueur joue le ballon de la tête (« ballon.hauteur_tete » pour tous, règle éteinte).</summary>
    private double PlafondDeTeteDe(JoueurVu j)
    {
        if (!ContactsEtDuelsDeLaPhysique.TeteASaPortee) return _volDuCentre.HauteurTete;
        double portee = _chanceDuDuelAerien.Portee(j);
        return _volDuCentre.HauteurTete < portee ? _volDuCentre.HauteurTete : portee;
    }

    private JoueurDuVol[] JoueursDuVol(Scene s)
    {
        if (s.JoueursDuVol is JoueurDuVol[] deja) return deja;
        var joueurs = new JoueurDuVol[s.Photo.Joueurs.Count];
        for (int i = 0; i < joueurs.Length; i++)
        {
            JoueurVu j = s.Photo.Joueurs[i];
            // La réaction et la course : celles que le passeur lit déjà pour une ligne de passe (tâche 2.2f), les mêmes que la Physique.
            AdversaireDeLaLigne lu = AdversaireDeLaLigne(j, 0.0, 0.0);
            joueurs[i] = new JoueurDuVol
            {
                Vu = j, Attaque = j.Equipe == s.Equipe.Nom, Porteur = j.Equipe == s.Porteur.Equipe && j.Numero == s.Porteur.Numero,
                Reaction = lu.Reaction, PasDeReaction = TempsDeReaction.EnPas(lu.Reaction, DureeDuPas),
                Acceleration = lu.Acceleration, VitesseMax = lu.VitesseMax,
                Allure = Maths.Racine(j.Vx * j.Vx + j.Vy * j.Vy), Plafond = PlafondDeTeteDe(j),
            };
        }
        s.JoueursDuVol = joueurs;
        return joueurs;
    }

    /// <summary>R57 : le temps d'accès d'un joueur au point (x ; y), départ arrêté, réaction comprise (la formule de la Physique, au départ du centre).</summary>
    private double AccesDuVol(JoueurDuVol j, double x, double y)
    {
        double reste = Distance(j.Vu.X, j.Vu.Y, x, y) - _d.ControleRayon;
        return j.Reaction + DureeDeCourse.DepartArrete(reste > 0.0 ? reste : 0.0, j.Acceleration, j.VitesseMax);
    }

    /// <summary>
    /// A2 : ce qu'un joueur peut corriger de sa course à la fin du pas « k » du vol (τ = (k + 1) × 0,1 s) : rien avant la fin
    /// de sa réaction ; ensuite la course de R57, départ arrêté ; jamais plus que ce que sa vitesse maximale laisse après
    /// sa course du moment.
    /// </summary>
    private static double Correction(JoueurDuVol j, int k)
    {
        long pasDeCourse = k + 1 - j.PasDeReaction;
        if (pasDeCourse <= 0) return 0.0;
        double tau = (k + 1) * DureeDuPas;
        double rho = Course(0.0, 0.0, j.Acceleration, j.VitesseMax, pasDeCourse * DureeDuPas);
        double plafond = (j.VitesseMax - j.Allure) * tau;
        if (!(plafond > 0.0)) return 0.0;
        return rho < plafond ? rho : plafond;
    }

    /// <summary>Tests : les quatre parts de R219, partie A, pour un centre du porteur vers le point (zu ; zv) où le partenaire « j » est attendu.</summary>
    public PartsDuCentre ReussiteDuCentre(PhotoDeLInstant photo, JoueurVu porteur, JoueurVu j, double zu, double zv)
    {
        Preparer(photo);
        Scene s = Regarder(photo, porteur);
        return ReussiteDuCentre(s, j, zu, zv, LimiteDuHorsJeuDeLaPasse(s));
    }

    /// <summary>
    /// Tests : R219 entière pour le centre du porteur vers « j » attendu en (zu ; zv), que ce partenaire soit ou non le
    /// meilleur candidat de l'option : les parts (A), les chances et les valeurs (B), et la note sans préférence ni bruit.
    /// </summary>
    public (CentreLu Lu, double Note) CentreSelonR219(PhotoDeLInstant photo, JoueurVu porteur, JoueurVu j, double zu, double zv)
    {
        Preparer(photo);
        Scene s = Regarder(photo, porteur);
        double w = _p.PoidsRisque * (1.0 - TactiqueDeLEquipe.S(Cran(s, "risque_passe")) * _p.PartRisque);
        int sens = s.Sens;
        (_, double note, ValeurNotee valeur) = NoterLeCentreSelonR219(s, j, U(sens, j.X), V(sens, j.Y), zu, zv, Distance(s.U, s.V, zu, zv), w, LimiteDuHorsJeuDeLaPasse(s));
        return (valeur.CentreLu!, note);
    }

    /// <summary>Un duel de la tête rencontré sur des vols : l'attaquant, son adversaire, la somme des poids de ces vols.</summary>
    private sealed class DuelDuCentre
    {
        public required JoueurVu Attaquant { get; init; }
        public required JoueurVu Defenseur { get; init; }
        public required bool VersJ { get; init; }
        public long Poids;
    }

    /// <summary>
    /// R219, partie A : les quatre parts du centre du porteur de la scène vers Z = (zu ; zv), où « j » est attendu.
    /// « limite » : la limite du hors-jeu de R62 (l'infini quand il n'y en a pas : corner). Aucun tirage.
    /// Les sommes se font en entiers (les poids de R133, en demi-poids pour les partages à égalité) : deux scènes en miroir
    /// donnent les mêmes parts, au bit près.
    /// </summary>
    private PartsDuCentre ReussiteDuCentre(Scene s, JoueurVu j, double zu, double zv, double limite)
    {
        ReglagesDuVolDuCentre r = _volDuCentre;
        JoueurDuVol[] joueurs = JoueursDuVol(s);
        int n = joueurs.Length;
        double ox = s.Porteur.X, oy = s.Porteur.Y;
        double versX = X(s.Sens, zu) - ox, versY = Y(s.Sens, zv) - oy;
        double d = Maths.Racine(versX * versX + versY * versY);
        if (!(d > 0.0)) return new PartsDuCentre(0.0, 0.0, 0.0, 1.0);
        int rangDeJ = -1;
        var signale = new bool[n];
        for (int i = 0; i < n; i++)
        {
            JoueurDuVol a = joueurs[i];
            if (a.Attaque && a.Vu.Numero == j.Numero) rangDeJ = i;
            // R62 : au pas de la frappe, le partenaire au-delà de la limite est signalé ; s'il touche le premier, le centre est perdu.
            signale[i] = a.Attaque && !a.Porteur && U(s.Sens, a.Vu.X) > limite;
        }
        // R51 : le facteur d'erreur du centreur, pression, course et technique comprises (le même exemplaire que la Physique).
        double e = _modeleDuTir.FacteurDErreur(s.Photo, s.Porteur, "passe");
        double vitesse = _valeur.LobeeVitesse;

        // En demi-poids : un vol entier vaut 2 × son poids, un partage à égalité 1 × son poids pour chaque équipe.
        long tete2 = 0, pied2 = 0, autre2 = 0;
        var duels = new List<DuelDuCentre>();
        var tampon = new TamponDuVol(n);
        for (int i1 = 0; i1 < ModeleDuTir.Z.Count; i1++)
        {
            // R53, comme la Physique : un angle positif tourne dans le sens inverse des aiguilles d'une montre du repère du terrain.
            double angle = ModeleDuTir.Z[i1] * r.ErreurAngle * r.LobeeFacteurErreur * e * DegresEnRadians;
            double cos = Maths.Cosinus(angle), sin = Maths.Sinus(angle);
            double dirX = (versX * cos - versY * sin) / d, dirY = (versX * sin + versY * cos) / d;
            for (int i2 = 0; i2 < ModeleDuTir.Z.Count; i2++)
            {
                long poids = ModeleDuTir.Poids[i1] * ModeleDuTir.Poids[i2];
                double longueur = d * (1.0 + ModeleDuTir.Z[i2] * r.LobeeErreurDistance * e);
                if (longueur < 0.0) longueur = 0.0;
                // R13 : la vitesse verticale qui fait retomber le ballon à cette distance.
                double vz = r.Gravite * (longueur / vitesse) / 2.0;
                // Un vol de longueur nulle (erreur énorme) ne décolle pas : le centreur le compte perdu.
                if (!(vz > 0.0)) continue;
                SuivreLeVol(s, joueurs, tampon, signale, rangDeJ, ox, oy, vitesse * dirX, vitesse * dirY, vz, poids, ref tete2, ref pied2, ref autre2, duels);
            }
        }

        double unite2 = 2.0 * ModeleDuTir.Unite;
        double pTete = tete2 / unite2, pPied = pied2 / unite2, pAutre = autre2 / unite2;
        // Les duels, dans un ordre qui ne dépend ni du nœud ni du côté du terrain : par numéros.
        duels.Sort(static (a, b) => a.Attaquant.Numero != b.Attaquant.Numero ? a.Attaquant.Numero.CompareTo(b.Attaquant.Numero) : a.Defenseur.Numero.CompareTo(b.Defenseur.Numero));
        foreach (DuelDuCentre duel in duels)
        {
            // R85 donne la chance du joueur de l'équipe A ; celle du joueur de B est son complément.
            double chance = duel.Attaquant.Equipe == "A" ? _chanceDuDuelAerien.Chance(duel.Attaquant, duel.Defenseur) : 1.0 - _chanceDuDuelAerien.Chance(duel.Defenseur, duel.Attaquant);
            double part = chance * (duel.Poids / (double)ModeleDuTir.Unite);
            if (duel.VersJ) pTete += part;
            else pAutre += part;
        }
        double pPerdu = 1.0 - pTete - pPied - pAutre;
        if (pPerdu < 0.0) pPerdu = 0.0;
        return new PartsDuCentre(pTete, pPied, pAutre, pPerdu);
    }

    /// <summary>Les tableaux de travail d'un centre, alloués une fois pour ses 196 vols.</summary>
    private sealed class TamponDuVol
    {
        public readonly List<ContactsDuVol.Troncon> Troncons = new();
        /// <summary>La hauteur et la vitesse verticale du ballon à la fin de chaque tronçon.</summary>
        public readonly List<(double Hauteur, double Vz)> Fins = new();
        public readonly ContactsDuVol.JoueurDeTete[] DeTete;
        public readonly double[] Cx, Cy, Rho;
        public readonly bool[] Proche;
        public readonly List<int> Premiers = new();

        public TamponDuVol(int n)
        {
            DeTete = new ContactsDuVol.JoueurDeTete[n];
            Cx = new double[n];
            Cy = new double[n];
            Rho = new double[n];
            Proche = new bool[n];
        }
    }

    /// <summary>
    /// A3 : un vol, pas par pas, jusqu'à son premier fait. Le ballon part des pieds du centreur au pas 0 ; au pas k, les
    /// joueurs sont où ils peuvent être à la fin de ce pas (la Physique déplace les joueurs avant le ballon, R1).
    /// </summary>
    private void SuivreLeVol(Scene s, JoueurDuVol[] joueurs, TamponDuVol tampon, bool[] signale, int rangDeJ, double ox, double oy, double vx, double vy, double vz0,
        long poids, ref long tete2, ref long pied2, ref long autre2, List<DuelDuCentre> duels)
    {
        ReglagesDuVolDuCentre r = _volDuCentre;
        double g = r.Gravite;
        int n = joueurs.Length;

        // --- Le vol : les mêmes pas que la Physique (R13 : vitesse horizontale constante, hauteur soumise à la gravité ;
        //     R14 : la retombée à son instant exact). Il s'arrête à la chute.
        List<ContactsDuVol.Troncon> troncons = tampon.Troncons;
        troncons.Clear();
        tampon.Fins.Clear();
        double x = ox, y = oy, h = 0.0, vz = vz0;
        // Garde-fou de calcul, pas une valeur de réglage : un vol lobé dure quelques secondes.
        for (int k = 0; k < 10000; k++)
        {
            double hauteurALaFin = h + vz * DureeDuPas - g * DureeDuPas * DureeDuPas / 2.0;
            if (hauteurALaFin > 0.0)
            {
                double x1 = x + vx * DureeDuPas, y1 = y + vy * DureeDuPas;
                troncons.Add(new ContactsDuVol.Troncon(x, y, x1, y1, h, vz, DureeDuPas, true));
                x = x1;
                y = y1;
                h = hauteurALaFin;
                vz -= g * DureeDuPas;
                tampon.Fins.Add((h, vz));
                continue;
            }
            double vol = Maths.Borner((vz + Maths.Racine(vz * vz + 2.0 * g * (h > 0.0 ? h : 0.0))) / g, 0.0, DureeDuPas);
            double xc = x + vx * vol, yc = y + vy * vol;
            troncons.Add(new ContactsDuVol.Troncon(x, y, xc, yc, h, vz, vol, true));
            tampon.Fins.Add((0.0, vz - g * vol));
            x = xc;
            y = yc;
            break;
        }
        double chuteX = x, chuteY = y;
        int pas = troncons.Count;

        // --- Réduction exacte : un joueur qui ne peut être à portée d'aucun point de ce vol n'est pas suivi. Pendant le vol,
        //     il reste dans le disque centré au milieu de sa course du moment, de rayon : la moitié de cette course, plus ce
        //     qu'il peut corriger à la fin, plus son plus grand rayon de contact (inégalité du triangle : rien n'est approché).
        double duree = pas * DureeDuPas;
        double plusGrandRayon = _d.ControleRayon > _p.ControleRayonSurpris ? _d.ControleRayon : _p.ControleRayonSurpris;
        if (_chanceDuDuelAerien.Rayon > plusGrandRayon) plusGrandRayon = _chanceDuDuelAerien.Rayon;
        bool unProche = false;
        for (int i = 0; i < n; i++)
        {
            JoueurDuVol a = joueurs[i];
            if (a.Vu.EstGardien && a.Attaque) { tampon.Proche[i] = false; continue; }
            if (SansReductionDuCentre) { tampon.Proche[i] = true; unProche = true; continue; }
            double mx = a.Vu.X + a.Vu.Vx * duree / 2.0, my = a.Vu.Y + a.Vu.Vy * duree / 2.0;
            double portee = a.Allure * duree / 2.0 + Correction(a, pas - 1) + (a.Vu.EstGardien ? r.GardienPortee : plusGrandRayon);
            tampon.Proche[i] = DistanceAuSegment(mx, my, ox, oy, chuteX, chuteY) <= portee;
            unProche |= tampon.Proche[i];
        }

        // --- R57, R108 : les envoyés du ballon disputé, cherchés au premier pas où une tête est possible.
        bool envoyesCherches = false;
        int envoyeDeA = -1, envoyeDeB = -1;

        for (int k = 0; k < pas && unProche; k++)
        {
            ContactsDuVol.Troncon t = troncons[k];
            double tau = (k + 1) * DureeDuPas;
            double partDeSortie = double.PositiveInfinity;
            if (ContactsDuVol.Sortie(_longueur, _largeur, t.X0, t.Y0, t.X1, t.Y1) is (_, _, _, double partie)) partDeSortie = partie;

            // R58, R70 : le pied des joueurs de champ, la prise du gardien adverse.
            List<int> premiers = tampon.Premiers;
            premiers.Clear();
            double partMin = double.PositiveInfinity;
            bool fenetre = ContactsDuVol.FenetreDeTete(t, g, r.HauteurPied, r.HauteurTete) != null;
            for (int i = 0; i < n; i++)
            {
                JoueurDuVol a = joueurs[i];
                tampon.DeTete[i] = default;
                if (!tampon.Proche[i]) continue;
                // R58 : le centreur ne retouche pas son propre centre pendant « controle.delai_passeur ».
                if (a.Porteur && k <= r.DelaiPasseur) continue;
                double cx = a.Vu.X + a.Vu.Vx * tau, cy = a.Vu.Y + a.Vu.Vy * tau, rho = Correction(a, k);
                double? contact;
                if (a.Vu.EstGardien) contact = ContactsDuVol.PremierContact(t, g, cx, cy, r.GardienPortee + rho, HauteurDuBut);
                else
                {
                    // R58 : surpris tant que sa réaction n'est pas écoulée (le pas de la frappe compte pour le premier) ; jamais le passeur.
                    double rayon = !a.Porteur && k < a.PasDeReaction ? _p.ControleRayonSurpris : _d.ControleRayon;
                    contact = ContactsDuVol.PremierContact(t, g, cx, cy, rayon + rho, r.HauteurPied);
                    if (fenetre)
                    {
                        tampon.DeTete[i] = new ContactsDuVol.JoueurDeTete(true, a.Vu.Equipe == "A", cx, cy, _chanceDuDuelAerien.Rayon + rho);
                        tampon.Cx[i] = cx;
                        tampon.Cy[i] = cy;
                        tampon.Rho[i] = rho;
                    }
                }
                if (contact is not double part) continue;
                if (part < partMin) { premiers.Clear(); partMin = part; }
                if (part == partMin) premiers.Add(i);
            }

            // R85, R109 : la tête, le même code que la Physique. Elle a lieu si elle vient avant tout autre contact.
            ContactsDuVol.Tete? tete = null;
            if (fenetre)
            {
                if (!envoyesCherches)
                {
                    (envoyeDeA, envoyeDeB) = EnvoyesAuBallonDispute(joueurs, tampon, ox, oy, vx, vy, vz0, chuteX, chuteY);
                    envoyesCherches = true;
                }
                // R109 ne joue que pour un envoyé encore suivi : écarté par la réduction, il ne peut être dans aucun rayon.
                tete = ContactsDuVol.ChercherLaTete(t, g, r.HauteurPied, r.HauteurTete, tampon.DeTete,
                    ContactsEtDuelsDeLaPhysique.TeteASaPortee ? i => joueurs[i].Plafond : null, duelAerien: true, teteSansDuel: true, envoyeDeA, envoyeDeB);
            }
            if (tete != null && tete.Part < partMin && tete.Part <= partDeSortie)
            {
                if (tete.Duel)
                {
                    double bx = t.X0 + tete.Part * (t.X1 - t.X0), by = t.Y0 + tete.Part * (t.Y1 - t.Y0);
                    int attaquant = LeMieuxPlace(joueurs, tampon, tete, bx, by, attaque: true), defenseur = LeMieuxPlace(joueurs, tampon, tete, bx, by, attaque: false);
                    // R62 : l'attaquant du duel est signalé : hors-jeu, le centre est perdu.
                    if (signale[attaquant]) return;
                    DuelDuCentre? duel = null;
                    foreach (DuelDuCentre connu in duels)
                        if (ReferenceEquals(connu.Attaquant, joueurs[attaquant].Vu) && ReferenceEquals(connu.Defenseur, joueurs[defenseur].Vu)) duel = connu;
                    if (duel == null)
                    {
                        duel = new DuelDuCentre { Attaquant = joueurs[attaquant].Vu, Defenseur = joueurs[defenseur].Vu, VersJ = attaquant == rangDeJ };
                        duels.Add(duel);
                    }
                    duel.Poids += poids;
                    return;
                }
                Donner(joueurs, signale, rangDeJ, tete.Seul, 2 * poids, ref tete2, ref autre2);
                return;
            }
            if (premiers.Count > 0 && partMin <= partDeSortie)
            {
                // R1, opération 6 : au même point, le gardien passe avant ; c'est le gardien adverse : perdu.
                foreach (int i in premiers)
                    if (joueurs[i].Vu.EstGardien) return;
                // Dans chaque équipe, le plus petit numéro ; un joueur de chaque équipe au même point : moitié chacun.
                int deLAttaque = -1, deLaDefense = -1;
                foreach (int i in premiers)
                {
                    if (joueurs[i].Attaque) { if (deLAttaque < 0 || joueurs[i].Vu.Numero < joueurs[deLAttaque].Vu.Numero) deLAttaque = i; }
                    else if (deLaDefense < 0 || joueurs[i].Vu.Numero < joueurs[deLaDefense].Vu.Numero) deLaDefense = i;
                }
                if (deLAttaque >= 0) Donner(joueurs, signale, rangDeJ, deLAttaque, deLaDefense >= 0 ? poids : 2 * poids, ref pied2, ref autre2);
                return;
            }
            // R63 : le ballon sort du terrain : perdu.
            if (!double.IsPositiveInfinity(partDeSortie)) return;
        }

        // --- Rien avant la chute : le ballon est à l'équipe du joueur de champ qui atteint le premier le point de chute (R57).
        if (ContactsDuVol.Sortie(_longueur, _largeur, ox, oy, chuteX, chuteY) != null) return;
        int premierDeLAttaque = -1, premierDeLaDefense = -1;
        double tempsDeLAttaque = double.PositiveInfinity, tempsDeLaDefense = double.PositiveInfinity;
        for (int i = 0; i < n; i++)
        {
            JoueurDuVol a = joueurs[i];
            if (a.Vu.EstGardien) continue;
            double acces = AccesDuVol(a, chuteX, chuteY);
            if (a.Attaque) { if (acces < tempsDeLAttaque) { tempsDeLAttaque = acces; premierDeLAttaque = i; } }
            else if (acces < tempsDeLaDefense) { tempsDeLaDefense = acces; premierDeLaDefense = i; }
        }
        if (premierDeLAttaque < 0 || double.IsPositiveInfinity(tempsDeLAttaque) || tempsDeLAttaque > tempsDeLaDefense) return;
        Donner(joueurs, signale, rangDeJ, premierDeLAttaque, premierDeLaDefense >= 0 && tempsDeLAttaque == tempsDeLaDefense ? poids : 2 * poids, ref pied2, ref autre2);
    }

    /// <summary>A4 : le ballon est au joueur « rang » pour « poids2 » demi-poids : J (la part « versJ » : tête ou pied), un autre partenaire, ou perdu (adversaire, partenaire signalé hors-jeu).</summary>
    private static void Donner(JoueurDuVol[] joueurs, bool[] signale, int rangDeJ, int rang, long poids2, ref long versJ, ref long autre2)
    {
        if (!joueurs[rang].Attaque || signale[rang]) return;
        if (rang == rangDeJ) versJ += poids2;
        else autre2 += poids2;
    }

    /// <summary>
    /// R85 lue par le centreur (L18-2) : dans une équipe, parmi les joueurs qui couvrent le point du duel, celui qui a le
    /// plus de marge pour y être (sa distance au point moins ce qu'il peut corriger) ; à égalité, le premier de la photo.
    /// </summary>
    private static int LeMieuxPlace(JoueurDuVol[] joueurs, TamponDuVol tampon, ContactsDuVol.Tete tete, double bx, double by, bool attaque)
    {
        int meilleur = -1;
        double marge = double.PositiveInfinity;
        for (int i = 0; i < joueurs.Length; i++)
        {
            if (joueurs[i].Attaque != attaque || !tete.Couvre(i, tete.Part)) continue;
            double m = Distance(tampon.Cx[i], tampon.Cy[i], bx, by) - tampon.Rho[i];
            if (m < marge) { marge = m; meilleur = i; }
        }
        return meilleur;
    }

    /// <summary>
    /// R57 puis R108, au départ du centre : le ballon est disputé si chaque équipe y envoie quelqu'un (l'attaque : son joueur
    /// de champ au plus petit temps d'accès au point de chute, un centre n'ayant pas de partenaire visé pour la Physique ; la
    /// défense : le sien, s'il y est au plus « chasse.marge_lobee » après le ballon). Dans chaque équipe, l'envoyé est alors
    /// le joueur dont le point de tête est le plus tôt sur le vol (à égalité, le plus petit temps d'accès à ce point), sinon
    /// celui de R57. Rend leurs rangs dans la photo (équipe A, équipe B), ou (−1 ; −1) si le ballon n'est pas disputé.
    /// </summary>
    private (int DeA, int DeB) EnvoyesAuBallonDispute(JoueurDuVol[] joueurs, TamponDuVol tampon, double ox, double oy, double vx, double vy, double vz0, double chuteX, double chuteY)
    {
        ReglagesDuVolDuCentre r = _volDuCentre;
        // Le point d'accès de R57 : la retombée, ou le point où le ballon sort.
        double vol = (vz0 + Maths.Racine(vz0 * vz0)) / r.Gravite;
        double px = ox + vx * vol, py = oy + vy * vol;
        if (ContactsDuVol.Sortie(_longueur, _largeur, ox, oy, px, py) is (_, double sx, double sy, double part))
        {
            px = sx;
            py = sy;
            vol *= part;
        }
        int deLAttaque = -1, deLaDefense = -1;
        double tempsDeLAttaque = double.PositiveInfinity, tempsDeLaDefense = double.PositiveInfinity;
        for (int i = 0; i < joueurs.Length; i++)
        {
            JoueurDuVol a = joueurs[i];
            if (a.Vu.EstGardien) continue;
            double acces = AccesDuVol(a, px, py);
            if (a.Attaque) { if (acces < tempsDeLAttaque) { tempsDeLAttaque = acces; deLAttaque = i; } }
            else if (acces < tempsDeLaDefense) { tempsDeLaDefense = acces; deLaDefense = i; }
        }
        if (deLAttaque < 0 || deLaDefense < 0 || !(tempsDeLaDefense <= vol + r.MargeLobee)) return (-1, -1);

        // R108 : les points du vol prévu sont ceux de la fin de chaque pas, à partir du deuxième (la Physique voit partir le
        // ballon au pas qui suit la frappe), jusqu'à la retombée ou la sortie, exclues.
        int dernier = tampon.Troncons.Count - 1;
        for (int k = 1; k < dernier; k++)
        {
            ContactsDuVol.Troncon t = tampon.Troncons[k];
            if (ContactsDuVol.Sortie(_longueur, _largeur, t.X0, t.Y0, t.X1, t.Y1) != null) { dernier = k; break; }
        }
        int Choisir(bool attaque, int choixDeR57)
        {
            int meilleur = -1, meilleurPas = int.MaxValue;
            double meilleurAcces = double.PositiveInfinity;
            for (int i = 0; i < joueurs.Length; i++)
            {
                JoueurDuVol a = joueurs[i];
                if (a.Vu.EstGardien || a.Attaque != attaque) continue;
                for (int k = 1; k < dernier && k <= meilleurPas; k++)
                {
                    (double hauteur, double vz) = tampon.Fins[k];
                    if (!ContactsDuVol.DescendAHauteurDeTete(hauteur, vz, r.HauteurPied, a.Plafond)) continue;
                    ContactsDuVol.Troncon t = tampon.Troncons[k];
                    double acces = AccesDuVol(a, t.X1, t.Y1);
                    if (!ContactsDuVol.ArriveATemps(acces, (k + 1) * DureeDuPas, TempsDeReaction.MargeDeCalcul)) continue;
                    if (meilleur < 0 || k < meilleurPas || acces < meilleurAcces) { meilleur = i; meilleurPas = k; meilleurAcces = acces; }
                    break;
                }
            }
            return meilleur < 0 ? choixDeR57 : meilleur;
        }
        int envoyeDeLAttaque = Choisir(true, deLAttaque), envoyeDeLaDefense = Choisir(false, deLaDefense);
        return joueurs[envoyeDeLAttaque].Vu.Equipe == "A" ? (envoyeDeLAttaque, envoyeDeLaDefense) : (envoyeDeLaDefense, envoyeDeLAttaque);
    }

    /// <summary>La distance du point (px ; py) au segment qui va de (x0 ; y0) à (x1 ; y1).</summary>
    private static double DistanceAuSegment(double px, double py, double x0, double y0, double x1, double y1)
    {
        double dx = x1 - x0, dy = y1 - y0;
        double carre = dx * dx + dy * dy;
        double part = carre > 0.0 ? Maths.Borner(((px - x0) * dx + (py - y0) * dy) / carre, 0.0, 1.0) : 0.0;
        return Distance(px, py, x0 + part * dx, y0 + part * dy);
    }

    // ------------------------------------------------------------------ partie B : la valeur

    /// <summary>Ce que R219 garde d'un centre pour la trace : les quatre parts, les deux chances, les deux valeurs (rien pour une part nulle).</summary>
    public sealed record CentreLu(PartsDuCentre Parts, double? ChanceDeTete, double? ChanceDeRemise, double? QTete, double? QPied, double QRemise, double Fond);

    /// <summary>R146, 3 : J2, le partenaire de champ le plus proche de J1 (à sa place « au ; av »), autre que J1 et le porteur ; rien s'il n'y en a pas.</summary>
    private static (JoueurVu Joueur, double U, double V)? PartenaireDeLaRemise(Scene s, JoueurVu premier, double au, double av)
    {
        (JoueurVu Joueur, double U, double V)? j2 = null;
        double plusPres = double.PositiveInfinity;
        foreach ((JoueurVu j, double ju, double jv) in s.Partenaires)
        {
            if (j.EstGardien || j.Numero == premier.Numero) continue;
            double distance = Distance(ju, jv, au, av);
            if (distance < plusPres) { plusPres = distance; j2 = (j, ju, jv); }
        }
        return j2;
    }

    /// <summary>R206, c_remise, comme la Physique la calcule : la chance du tir de ce joueur sur cette photo, sur les candidats du tir du porteur (par zone, lot 12 allumé).</summary>
    private double ChanceDeTirCommeLaPhysique(PhotoDeLInstant photo, JoueurVu tireur) =>
        Lot12.ViseeParZone
            ? _modeleDuTir.ChoisirLaZone(photo, tireur).Somme / (double)_modeleDuTir.UniteDesZones
            : _modeleDuTir.MeilleureSomme(photo, tireur, 0.0, null, out _) / (double)_modeleDuTir.UniteDesSommes;

    /// <summary>
    /// R219, partie B et la note : ce que vaut le centre vers « j » (à sa place « ju ; jv »), attendu en Z = (zu ; zv) à
    /// « d » mètres, pour ces parts. Rend la note sans préférence, et le détail pour la trace. Une part nulle : sa valeur
    /// n'est pas calculée (cas limite 4).
    /// </summary>
    private double ValeurDuReceveurDuCentre(Scene s, JoueurVu j, double ju, double jv, double zu, double zv, double d, double w, double qadv,
        PartsDuCentre parts, ValeurNotee remise, out CentreLu lu)
    {
        double qRemise = remise.Q;
        double fond = CarteDeFond(Distance(zu, zv, _longueur, 0.0));
        double t = d / _valeur.LobeeVitesse;
        double? cTete = null, cRemise = null, qTete = null, qPied = null;
        if (parts.Tete > 0.0)
        {
            // B1 : Π(Z_J, t), J posé en Z_J ; le même choix que la Physique (R206) : la tête au but si elle a plus de chance que la remise.
            Projection pr = ProjectionDe(s);
            int presseur = Presseur(pr, zu, zv, garde: false, null, out double reaction, out bool avecSaVitesse, s, j, t);
            PhotoDeLInstant pi = Projeter(s, pr, zu, zv, t, j, null, presseur, reaction, avecSaVitesse, out JoueurVu pose);
            double chanceDeTete = _modeleDuTir.MeilleureTete(pi, pose, pose.X, pose.Y, PlafondDeTeteDe(j), _modeleDuTir.FacteurDErreur(pi, pose, "timing")).Chance;
            double chanceDeRemise = 0.0;
            if (PartenaireDeLaRemise(s, j, ju, jv) is (JoueurVu second, double bu, double bv) && Distance(bu, bv, zu, zv) < _volDuCentre.PorteeTete)
                foreach (JoueurVu p in pi.Joueurs)
                    if (p.Equipe == second.Equipe && p.Numero == second.Numero) chanceDeRemise = ChanceDeTirCommeLaPhysique(pi, p);
            cTete = chanceDeTete;
            cRemise = chanceDeRemise;
            // V(c) = c + (1 − c) × reste (R168, avec B(Z_J)) : J tire et ne marque pas, le reste est compté une seule fois.
            qTete = chanceDeTete > chanceDeRemise ? ValeurDUnTir(chanceDeTete, fond) : qRemise;
        }
        if (parts.Pied > 0.0)
        {
            // B2 : J contrôle puis joue : la valeur de R141 de son lieu (tir après contrôle, course ou carte de fond, R174 comprise), ou la remise.
            double q = ValeurLue(s, zu, zv, t + _p.ControleDelai * DureeDuPas, j, garde: false).Q;
            qPied = q > qRemise ? q : qRemise;
        }
        lu = new CentreLu(parts, cTete, cRemise, qTete, qPied, qRemise, fond);
        // B3 : un autre partenaire servi vaut la carte de fond (lecture prudente, L18-10).
        return parts.Tete * (qTete ?? 0.0) + parts.Pied * (qPied ?? 0.0) + parts.Autre * fond - w * parts.Perdu * qadv;
    }

    /// <summary>
    /// R219 pour un centre déjà identifié (R177, 1 ; R205, R209) : les parts (A), la valeur (B), la note sans préférence, et le
    /// détail noté : Q est la valeur moyenne d'un centre reçu, les parts et les chances sont dans <see cref="ValeurNotee.CentreLu"/>.
    /// </summary>
    private (double P, double Note, ValeurNotee Valeur) NoterLeCentreSelonR219(Scene s, JoueurVu j, double ju, double jv, double zu, double zv, double d, double w, double limite)
    {
        PartsDuCentre parts = ReussiteDuCentre(s, j, zu, zv, limite);
        double qadv = ValeurDeLaPerte(s, zu, zv);
        ValeurNotee remise = ValeurDeLaRemise(s, zu, zv, qadv, (j, ju, jv));
        double note = ValeurDuReceveurDuCentre(s, j, ju, jv, zu, zv, d, w, qadv, parts, remise, out CentreLu lu);
        double p = parts.P;
        // La valeur d'un centre reçu, pour la trace : ce que la note compte de positif, rapporté à p (la remise, si p est nul).
        double q = p > 0.0 ? (parts.Tete * (lu.QTete ?? 0.0) + parts.Pied * (lu.QPied ?? 0.0) + parts.Autre * lu.Fond) / p : remise.Q;
        return (p, note, remise with { Q = q, CentreVers = j.Numero, CentreLu = lu });
    }
}
