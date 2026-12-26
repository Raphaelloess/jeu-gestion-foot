using Jeu.Noyau;

namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Lot 15 : ce que le modèle du tir ajoute pour les coups de pied arrêtés, en UN exemplaire pour la Décision et la
/// Physique (spécification 15, R202, R204, R206, R207).
/// - Le VOL GÉNÉRAL d'une frappe au but : départ à la hauteur h0 (R206, la tête : h0 = la hauteur du contact, sans
///   gravité, R178) ou vol avec gravité (R207, le coup franc direct : h0 = 0). La hauteur à l'instant t est
///   h0 + vz × t − g × t² / 2, jamais sous 0. Avec h0 = 0 et g = 0 c'est le tir droit d'avant, au bit près.
///   À VALIDER PAR RAPHAËL : un ballon qui retombe avant la ligne est tenu au sol (il roule jusqu'au but) : la
///   spécification ne dit pas s'il rebondit.
/// - La chance d'une telle frappe : la somme de R133 sur la même grille de 14 × 14 nœuds, écrite sans les réductions
///   exactes du tir droit (elles supposent une hauteur qui ne fait que monter). Contre (R55) : pour CHAQUE joueur de
///   champ dont le cercle est traversé, la hauteur se lit sur la courbe à l'entrée du cercle.
/// - L'arrêt détaillé (R204 : Δ, r0 et la portée C qui a décidé l'arrêt) et l'arrêt d'un penalty (R202, 6).
/// </summary>
public sealed partial class ModeleDuTir
{
    /// <summary>« ballon.gravite », relue pour le vol de R207.</summary>
    public double GraviteDuBallon { get; }

    /// <summary>La hauteur du ballon d'un tir à l'instant « temps » de son vol, jamais sous 0. Sans hauteur de départ ni gravité : vz × t, le calcul d'avant.</summary>
    public static double HauteurDuVol(in TrajectoireDeTir t, double temps)
    {
        double h = t.H0 == 0.0 && t.Gravite == 0.0 ? t.Vz * temps : t.H0 + t.Vz * temps - 0.5 * t.Gravite * temps * temps;
        return h > 0.0 ? h : 0.0;
    }

    /// <summary>La vitesse verticale du ballon d'un tir à l'instant « temps » de son vol.</summary>
    public static double VitesseVerticaleDuVol(in TrajectoireDeTir t, double temps) => t.Gravite == 0.0 ? t.Vz : t.Vz - t.Gravite * temps;

    /// <summary>R54 généralisé (R206, R207) : le vol parti de la hauteur h0, sous la gravité g ; le point où il coupe le plan de la ligne de but visée.</summary>
    public static TrajectoireDeTir VolCourbe(double y0, double versX, int sens, double vitesse, double dirX, double dirY, double cosElevation, double sinElevation, double h0, double g)
    {
        double vx = vitesse * cosElevation * dirX, vy = vitesse * cosElevation * dirY, vz = vitesse * sinElevation;
        if (sens * vx > 0.0)
        {
            double duree = versX / vx;
            double h = h0 + vz * duree - 0.5 * g * duree * duree;
            return new TrajectoireDeTir(vx, vy, vz, true, y0 + vy * duree, 0.0 > h ? 0.0 : h, duree, dirX, dirY, cosElevation, sinElevation) { H0 = h0, Gravite = g };
        }
        return new TrajectoireDeTir(vx, vy, vz, false, 0.0, 0.0, double.PositiveInfinity, dirX, dirY, cosElevation, sinElevation) { H0 = h0, Gravite = g };
    }

    /// <summary>
    /// R207, 3 : la tangente de l'angle de départ le plus bas qui fait passer le ballon, frappé à « vitesse », à la hauteur
    /// « hauteur » (au-dessus de son départ) à la distance au sol « distance » :
    /// tan θ = [V² − √(V⁴ − g (g D² + 2 H V²))] / (g D). Rien si la racine est négative : cette vitesse n'atteint pas ce
    /// point. Sans gravité : H / D, la droite.
    /// </summary>
    public static double? TangenteDeDepart(double vitesse, double distance, double hauteur, double g)
    {
        if (!(g > 0.0)) return hauteur / distance;
        double v2 = vitesse * vitesse;
        double sousLaRacine = v2 * v2 - g * (g * distance * distance + 2.0 * hauteur * v2);
        if (sousLaRacine < 0.0) return null;
        return (v2 - Maths.Racine(sousLaRacine)) / (g * distance);
    }

    /// <summary>
    /// La trajectoire d'une frappe au but partie de (x0 ; y0), à la hauteur h0, vers le point (viseY ; viseH) du but, sous
    /// la gravité g : l'angle au sol décalé de z1 × σ_h × E, l'angle de départ de z2 × σ_v × E (plus la montée de R159),
    /// comme R54. Rien si la vitesse n'atteint pas le point (R207, 3) ou si le point est à la verticale du départ.
    /// </summary>
    public static TrajectoireDeTir? TrajectoireCourbe(double x0, double y0, double h0, double xDuBut, int sens, double viseY, double viseH, double vitesse,
        DispersionDuTir d, double z1, double z2, double g)
    {
        double versX = xDuBut - x0, versY = viseY - y0;
        double auSol = Maths.Racine(versX * versX + versY * versY);
        if (!(auSol > 0.0) || TangenteDeDepart(vitesse, auSol, viseH - h0, g) is not double tangente) return null;
        double angle = z1 * d.SigmaH * d.E * DegresEnRadians;
        (double dirX, double dirY) = Direction(versX, versY, auSol, Maths.Cosinus(angle), Maths.Sinus(angle));
        double ecart = EcartDElevation(d, z2);
        (double cosElevation, double sinElevation) = Elevation(1.0, tangente, Maths.Racine(1.0 + tangente * tangente), Maths.Cosinus(ecart), Maths.Sinus(ecart));
        return VolCourbe(y0, versX, sens, vitesse, dirX, dirY, cosElevation, sinElevation, h0, g);
    }

    /// <summary>Les joueurs de champ de la photo autres que « sauf » : ceux qui peuvent contrer une frappe (R55).</summary>
    public static List<(double X, double Y)> Contreurs(PhotoDeLInstant photo, JoueurVu sauf)
    {
        var joueurs = new List<(double, double)>();
        foreach (JoueurVu j in photo.Joueurs)
            if (!j.EstGardien && !(j.Equipe == sauf.Equipe && j.Numero == sauf.Numero)) joueurs.Add((j.X, j.Y));
        return joueurs;
    }

    /// <summary>
    /// R55 sur une courbe (R207, 5) : la frappe est contrée si, avant la ligne de but, elle entre à « tir.rayon_contre » ou
    /// moins d'un joueur de champ, le ballon à « ballon.hauteur_tete » ou moins À CETTE ENTRÉE (hauteur lue sur la courbe).
    /// Rend aussi la distance au sol de la première entrée qui contre (l'infini sinon).
    /// </summary>
    public bool ContreSurLaCourbe(IReadOnlyList<(double X, double Y)> joueurs, double x0, double y0, double xDuBut, in TrajectoireDeTir t, out double entree)
    {
        entree = double.PositiveInfinity;
        if (!t.Coupe) return false;
        double jusqua = (xDuBut - x0) / t.DirX;
        double vitesseAuSol = Maths.Racine(t.Vx * t.Vx + t.Vy * t.Vy);
        foreach ((double px, double py) in joueurs)
        {
            double s = EntreeDansLeRayon(x0, y0, t.DirX, t.DirY, px, py, _tirRayonContre);
            if (s <= jusqua && s < entree && HauteurDuVol(t, s / vitesseAuSol) <= _hauteurTete) entree = s;
        }
        return !double.IsPositiveInfinity(entree);
    }

    /// <summary>Compteur (g) du lot 15 : vrai si la droite au sol de cette frappe traverse, avant la ligne de but, le cercle d'un de ces joueurs (le ballon y passe alors au-dessus, s'il n'est pas contré).</summary>
    public bool PasseAuDessus(IReadOnlyList<(double X, double Y)> joueurs, double x0, double y0, double xDuBut, in TrajectoireDeTir t)
    {
        if (!t.Coupe) return false;
        double jusqua = (xDuBut - x0) / t.DirX;
        foreach ((double px, double py) in joueurs)
            if (EntreeDansLeRayon(x0, y0, t.DirX, t.DirY, px, py, _tirRayonContre) <= jusqua) return true;
        return false;
    }

    /// <summary>
    /// R133 pour une frappe courbe : la chance (de 0 à 1) qu'elle soit un but, sur la grille de 14 × 14 nœuds : cadrée, non
    /// contrée, non arrêtée (l'arrêt partiel de R158 et R162 compris, comme pour un tir). 0 si la vitesse n'atteint pas le point.
    /// </summary>
    public double ChanceCourbe(PhotoDeLInstant photo, JoueurVu tireur, double x0, double y0, double h0, double viseY, double viseH, double vitesse,
        DispersionDuTir d, double g, IReadOnlyList<(double X, double Y)> contreurs, GardienAuTir? gardien, bool? estimee = null)
    {
        int sens = photo.SensDe(tireur.Equipe);
        double xDuBut = sens * photo.Longueur / 2.0;
        double versX = xDuBut - x0, versY = viseY - y0;
        double auSol = Maths.Racine(versX * versX + versY * versY);
        if (!(auSol > 0.0) || TangenteDeDepart(vitesse, auSol, viseH - h0, g) is not double tangente) return 0.0;
        double enLigne = Maths.Racine(1.0 + tangente * tangente);
        bool est = estimee ?? AvecPorteeEstimee;
        Span<double> dirX = stackalloc double[Noeuds], dirY = stackalloc double[Noeuds];
        for (int i = 0; i < Noeuds; i++)
        {
            double angle = Z[i] * d.SigmaH * d.E * DegresEnRadians;
            (dirX[i], dirY[i]) = Direction(versX, versY, auSol, Maths.Cosinus(angle), Maths.Sinus(angle));
        }
        long somme = 0;
        for (int k = 0; k < Noeuds; k++)
        {
            double ecart = EcartDElevation(d, Z[k]);
            (double cosElevation, double sinElevation) = Elevation(1.0, tangente, enLigne, Maths.Cosinus(ecart), Maths.Sinus(ecart));
            for (int i = 0; i < Noeuds; i++)
            {
                TrajectoireDeTir t = VolCourbe(y0, versX, sens, vitesse, dirX[i], dirY[i], cosElevation, sinElevation, h0, g);
                if (!Cadre(t)) continue;
                int a = PartDArret(gardien, x0, y0, xDuBut, sens, t, est);
                if (a >= ArretCertain) continue;
                if (ContreSurLaCourbe(contreurs, x0, y0, xDuBut, t, out _)) continue;
                somme += Poids[i] * Poids[k] * (ArretCertain - a);
            }
        }
        return somme / (double)UniteAvecArretPartiel;
    }

    /// <summary>Une frappe courbe choisie : sa chance, son point visé (repère du terrain), sa vitesse, sa dispersion.</summary>
    public readonly record struct FrappeCourbe(double Chance, double ViseY, double ViseH, double Vitesse, DispersionDuTir Dispersion);

    /// <summary>R206 (R178, 1) : la dispersion d'une tête au but : celle de R131 à « tete_but.vitesse », × « tete_but.facteur_dispersion » ; E se lit sur l'attribut « timing ».</summary>
    public DispersionDuTir DispersionDeLaTete(JoueurVu joueur, double e)
    {
        DispersionDuTir d = Dispersion(joueur, ReglagesDuLot15.TeteVitesse, PiedFort, e);
        double f = ReglagesDuLot15.TeteFacteurDispersion;
        return d with { SigmaH = d.SigmaH * f, SigmaV = d.SigmaV * f };
    }

    /// <summary>
    /// R206 (R178, 1) : la meilleure tête au but de ce joueur depuis (x0 ; y0), ballon à la hauteur h0 : la plus grande
    /// chance sur les « tir.nombre_de_points » largeurs et les trois hauteurs de R134, à la seule vitesse
    /// « tete_but.vitesse », sans gravité (R178). À égalité, le premier candidat dans l'ordre du tireur (gauche d'abord, bas d'abord).
    /// </summary>
    public FrappeCourbe MeilleureTete(PhotoDeLInstant photo, JoueurVu joueur, double x0, double y0, double h0, double e)
    {
        int sens = photo.SensDe(joueur.Equipe);
        DispersionDuTir d = DispersionDeLaTete(joueur, e);
        List<(double, double)> contreurs = Contreurs(photo, joueur);
        GardienAuTir? gardien = GardienAdverse(photo, joueur.Equipe);
        var meilleure = new FrappeCourbe(0.0, 0.0, HauteurVisee(0), ReglagesDuLot15.TeteVitesse, d);
        bool trouvee = false;
        for (int rang = 0; rang < NombreDePoints; rang++)
            for (int hauteur = 0; hauteur < 3; hauteur++)
            {
                double viseY = -sens * LargeurVisee(rang), viseH = HauteurVisee(hauteur);
                double p = ChanceCourbe(photo, joueur, x0, y0, h0, viseY, viseH, ReglagesDuLot15.TeteVitesse, d, 0.0, contreurs, gardien);
                if (!trouvee || p > meilleure.Chance) { meilleure = new FrappeCourbe(p, viseY, viseH, ReglagesDuLot15.TeteVitesse, d); trouvee = true; }
            }
        return meilleure;
    }

    /// <summary>
    /// R207, 2 à 5 : le meilleur coup franc direct de ce tireur, ballon posé à ses pieds : la plus grande chance sur les
    /// largeurs et les hauteurs de R134 et les trois vitesses « tir.part_vitesse_* » × v_max, vol avec gravité, mur compris
    /// (les joueurs de la photo). Pression et course nulles, pied fort. Chance 0 : aucun candidat n'atteint le but.
    /// </summary>
    public FrappeCourbe MeilleurCoupFranc(PhotoDeLInstant photo, JoueurVu tireur)
    {
        int sens = photo.SensDe(tireur.Equipe);
        double e = FacteurDErreur(photo, tireur, "tir", sansPression: true);
        List<(double, double)> contreurs = Contreurs(photo, tireur);
        GardienAuTir? gardien = GardienAdverse(photo, tireur.Equipe);
        double vMax = VitesseMaximaleDuTir(tireur);
        var meilleure = new FrappeCourbe(0.0, 0.0, HauteurVisee(0), vMax, Dispersion(tireur, vMax, PiedFort, e));
        bool trouvee = false;
        foreach (double part in PartsDeVitesse)
        {
            double vitesse = part * vMax;
            DispersionDuTir d = Dispersion(tireur, vitesse, PiedFort, e);
            for (int rang = 0; rang < NombreDePoints; rang++)
                for (int hauteur = 0; hauteur < 3; hauteur++)
                {
                    double viseY = -sens * LargeurVisee(rang), viseH = HauteurVisee(hauteur);
                    double p = ChanceCourbe(photo, tireur, tireur.X, tireur.Y, 0.0, viseY, viseH, vitesse, d, GraviteDuBallon, contreurs, gardien);
                    if (!trouvee || p > meilleure.Chance) { meilleure = new FrappeCourbe(p, viseY, viseH, vitesse, d); trouvee = true; }
                }
        }
        return meilleure;
    }

    // ------------------------------------------------------------------ R204 : l'arrêt détaillé

    /// <summary>
    /// R204, 2 : pour un tir que le gardien ARRÊTE (le test de <see cref="Arrete"/>, refait à l'identique), l'écart Δ entre
    /// le ballon et son centre, r0 (ses bras) et la portée C qui a décidé l'arrêt (R135, R162 ou R196), et le côté du
    /// ballon (signe de v_b − v_G, repère du terrain). Rien si R135 est éteinte (R204 est alors sans effet) ou sans gardien.
    /// </summary>
    public (double Delta, double R0, double Portee, double EcartY, double TempsAuPlan)? ArretDetaille(GardienAuTir? g, double x0, double y0, double xDuBut, int sens,
        in TrajectoireDeTir t, bool? bonneLecture = null)
    {
        if (g == null || !t.Coupe || !AvecArretDuGardien) return null;
        if (!AuPlanDuGardien(g, x0, y0, xDuBut, sens, t, out double tempsAuPlan, out double ecartY, out double delta, out double ecartH)) return null;
        double portee;
        if ((GardienQuiDevine || AvecLectureDuTireur) && bonneLecture is bool bon && Maths.Absolu(ecartY) > g.PorteeSansBouger)
            portee = CouvertureLue(g, tempsAuPlan, bon);
        else if (g.ExcesDeVitesse > 0.0)
        {
            CourseAuMomentDuTir(g, tempsAuPlan, ecartY, ecartH, g.Reaction, out delta, out double tau, out _);
            portee = CouvertureApres(tau, g.PorteeSansBouger, g.PorteeDePlongeon, g.VitesseDePlongeon, g.DureeDuPlongeon);
        }
        else portee = Couverture(g, tempsAuPlan);
        return (delta, g.PorteeSansBouger, portee, ecartY, tempsAuPlan);
    }

    // ------------------------------------------------------------------ R202 : l'arrêt d'un penalty

    /// <summary>Ce que donne l'arrêt d'un penalty (R202, 6) : arrêté ou non ; le côté choisi (« bon », « mauvais », ou « centre » quand le ballon venait dans ses bras) ; Δ, r0 et la portée C (pour R204).</summary>
    public readonly record struct ArretDePenalty(bool Arrete, string Cote, double Delta, double R0, double Portee, double EcartY);

    public const string CoteBon = "bon", CoteMauvais = "mauvais", CoteCentre = "centre";

    /// <summary>
    /// R202, 6 : le gardien choisit un côté AVANT la frappe ; « u » est son tirage (flux « physique », au pas de la frappe).
    /// Notations de R135 (t_g, t_r, r0, r_p, v_p) et δ = « gardien.depart_anticipe ».
    /// - Ballon hors des bras (|v_b − v_G| &gt; r0) : bon côté si u &lt; q (q de R162, lu sur son « anticipation »). Bon :
    ///   τ = t_g + δ ; mauvais : τ = t_g − t_r − δ. C = r0 si τ ≤ 0, sinon min(r_p ; r0 + v_p × τ). Arrêt si Δ ≤ C.
    /// - Ballon au centre (|v_b − v_G| ≤ r0) : un côté, à une chance sur deux (u &lt; 0,5 : vers les y croissants du repère
    ///   DU GARDIEN, c'est-à-dire −sens du tireur × y, pour que le miroir des équipes reste exact). Son corps, de
    ///   demi-longueur r0, s'est déplacé de min(r_p − r0 ; v_p × (t_g + δ)) de ce côté. Arrêt si le ballon est à r0 ou moins
    ///   de ce nouveau centre (largeur et hauteur).
    /// La course latérale de R135 ne joue pas (un gardien qui plonge a quitté le sol), ni R196 (il est à l'arrêt).
    /// </summary>
    public ArretDePenalty ArretDuPenalty(GardienAuTir? g, double x0, double y0, double xDuBut, int sens, in TrajectoireDeTir t, double u, bool? coteImpose = null)
    {
        if (g == null || !t.Coupe || !AvecArretDuGardien) return new ArretDePenalty(false, CoteCentre, 0.0, 0.0, 0.0, 0.0);
        if (!AuPlanDuGardien(g, x0, y0, xDuBut, sens, t, out double tg, out double ecartY, out double delta, out double ecartH))
            return new ArretDePenalty(false, CoteCentre, 0.0, 0.0, 0.0, 0.0);
        double r0 = g.PorteeSansBouger, rp = g.PorteeDePlongeon, vp = g.VitesseDePlongeon;
        if (Maths.Absolu(ecartY) > r0)
        {
            double q = ChanceDeLecture(g.AnticipationPourLePenalty);
            bool bon = coteImpose ?? u < q;
            double tau = bon ? tg + DepartAnticipe : tg - g.Reaction - DepartAnticipe;
            double portee = tau <= 0.0 ? r0 : (r0 + vp * tau < rp ? r0 + vp * tau : rp);
            return new ArretDePenalty(delta <= portee, bon ? CoteBon : CoteMauvais, delta, r0, portee, ecartY);
        }
        // Ballon au centre : le gardien est parti d'un côté ; son corps s'est déplacé.
        double deplacement = vp * (tg + DepartAnticipe);
        if (deplacement > rp - r0) deplacement = rp - r0;
        // Le côté se tire dans le repère de l'équipe du tireur (v = −sens × y) : u < 0,5, vers les v décroissants. Le miroir des deux équipes reste exact.
        double versY = (coteImpose ?? u < 0.5) ? sens : -sens;
        double ecart = ecartY - versY * deplacement;
        double deltaDeplace = Maths.Racine(ecart * ecart + ecartH * ecartH);
        return new ArretDePenalty(deltaDeplace <= r0, CoteCentre, deltaDeplace, r0, r0, ecart);
    }

    /// <summary>R202, 6 : le gardien adverse du tireur d'un penalty, comme <see cref="GardienAdverse"/>, avec son n(anticipation) (R162 est « rallumée pour cette seule sorte », même si R186 est allumée).</summary>
    public GardienAuTir? GardienDuPenalty(PhotoDeLInstant photo, string equipeDuTireur)
    {
        GardienAuTir? g = GardienAdverse(photo, equipeDuTireur);
        if (g == null) return null;
        foreach (JoueurVu j in photo.Joueurs)
            if (j.EstGardien && j.Equipe == g.Equipe && j.Numero == g.Numero)
                // Il est à l'arrêt sur sa ligne (R202, 6 : R196 ne joue pas).
                return g with { AnticipationPourLePenalty = j.Attribut("anticipation") / 100.0, VitesseEnLargeur = 0.0, ExcesDeVitesse = 0.0, Freinage = 0.0 };
        return g;
    }

    /// <summary>
    /// R202, 6, pour le tireur qui choisit (R202, 5) : la part d'arrêt d'un nœud de la grille d'un penalty, en
    /// cent-millièmes. Ballon hors des bras : q × arrêt(bon côté) + (1 − q) × arrêt(mauvais côté) ; au centre : la moyenne
    /// des deux côtés. Le tireur lit le vrai gardien (CD-11 : q interpolé) ; R158 n'entre pas ici (à signaler).
    /// </summary>
    public int PartDArretDuPenalty(GardienAuTir? g, double x0, double y0, double xDuBut, int sens, in TrajectoireDeTir t)
    {
        ArretDePenalty a = ArretDuPenalty(g, x0, y0, xDuBut, sens, t, 0.0, true), b = ArretDuPenalty(g, x0, y0, xDuBut, sens, t, 0.0, false);
        double q = a.Cote == CoteCentre ? 0.5 : ChanceDeLecture(g?.AnticipationPourLePenalty ?? 0.5);
        return (int)Maths.Arrondir(ArretCertain * (q * (a.Arrete ? 1.0 : 0.0) + (1.0 - q) * (b.Arrete ? 1.0 : 0.0)));
    }

    /// <summary>
    /// R202, 5 : dans la colonne tirée (0 gauche, 1 centre, 2 droite DU TIREUR), la bande et la vitesse de plus grande
    /// somme (les trois bandes et les trois vitesses de R187), le point de zone étant le milieu de la colonne ; le
    /// gardien est celui du penalty. Pression et course nulles. À égalité, comme R187 : la vitesse la plus forte, puis la
    /// bande la plus basse. Rend la zone (pour tirer ensuite le point comme R187) et sa chance.
    /// </summary>
    public (ZoneDuTir Zone, double Chance) ZoneDuPenalty(PhotoDeLInstant photo, JoueurVu tireur, int colonne)
    {
        int sens = photo.SensDe(tireur.Equipe);
        double xDuBut = sens * photo.Longueur / 2.0;
        double e = FacteurDErreur(photo, tireur, "tir", sansPression: true);
        GardienAuTir? gardien = GardienDuPenalty(photo, tireur.Equipe);
        double vMax = VitesseMaximaleDuTir(tireur);
        ZoneDuTir meilleure = default;
        long meilleureSomme = -1;
        for (int v = PartsDeVitesse.Count - 1; v >= 0; v--)
            for (int bande = 0; bande < BandesDeZone; bande++)
            {
                double vitesse = PartsDeVitesse[v] * vMax, viseH = HauteurDeZone(bande);
                DispersionDuTir d = Dispersion(tireur, vitesse, PiedFort, e);
                long somme = 0;
                // Les trois points de la colonne (R187, 3 : le point est tiré à parts égales parmi eux).
                for (int point = 0; point < PointsParZone; point++)
                {
                    double viseY = -sens * LargeurDeZone(PointsParZone * colonne + point);
                    for (int k = 0; k < Noeuds; k++)
                        for (int i = 0; i < Noeuds; i++)
                        {
                            TrajectoireDeTir t = Trajectoire(tireur.X, tireur.Y, xDuBut, sens, viseY, viseH, vitesse, d, Z[i], Z[k]);
                            if (!Cadre(t)) continue;
                            somme += Poids[i] * Poids[k] * (ArretCertain - PartDArretDuPenalty(gardien, tireur.X, tireur.Y, xDuBut, sens, t));
                        }
                }
                if (somme > meilleureSomme)
                {
                    meilleureSomme = somme;
                    meilleure = new ZoneDuTir(colonne, bande, v, vitesse, viseH, sens, somme, somme);
                }
            }
        return (meilleure, meilleureSomme / (double)(UniteAvecArretPartiel * PointsParZone));
    }
}
