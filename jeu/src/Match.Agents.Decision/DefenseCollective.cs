using Jeu.Match.Agents.Etat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// Chantier 4 de l'audit du 2026-12-20, « la défense collective » (R149 à R157 ; spécification
/// specs/moteur-de-match/07-chantier-4-defense-collective.md), TOUTES ÉTEINTES PAR DÉFAUT, un interrupteur par règle
/// (<see cref="DefenseCollective"/>). Éteintes, aucune ne se calcule : les empreintes sont celles d'avant, au bit près.
///
/// CE QUE LE CHANTIER REPRODUIT (section 1 de la spécification, fiches de la Recherche citées là) : une défense qui joue
/// ensemble. Le marquage suit la course du coureur, pas sa place du moment (R149) ; le bloc coulisse vers où va le ballon
/// (R150) ; la ligne recule devant un porteur que personne ne presse, jusqu'au bord de sa surface (R151) ; un défenseur
/// couvert va au contact au lieu d'escorter (R152) ; le couvreur est celui qui arrive le premier (R153) ; la ligne se
/// resserre derrière celui qui sort ou couvre (R154). R155 est dans la Physique (CorpsQuiBloque.cs), R156 dans
/// ValeurDuJeu.cs (la défense projetée), R157 dans LeGardienSePlace.cs.
///
/// ORDRE, équipe sans ballon, ballon en jeu, hors mise en place : R21 avec B* (R150), R23, R24, R99 (vL avec B*), u_M,
/// R151 (u_M'), uL de R99 sur u_M', R77, R78 ; en zone : preneurs (R149), couvreur (R153), fermeurs (R100), R154 ; puis
/// R75 avec R98 et R152.
///
/// DÉCISIONS APPLIQUÉES, À VALIDER PAR RAPHAËL (propositions de design-technique dans la note de relecture) :
/// - P4 : porteur pressé, la ligne ne tient plus à u_M quand le porteur passe dessous ; elle vise
///   min(u_M ; max(u_P ; 16,5)) : elle descend avec lui, jamais devant lui de « ligne.ecart_recul ».
/// - P2 : u_L de R119 et R123 (SortirOuTenir.cs) est u_M', calculé avec B* si R150 est allumée.
///
/// MÉMOIRE : aucune pour les règles (tout se recalcule sur la photo). LE HASARD : aucun tirage.
/// CE QUE CES RÈGLES NE LISENT PAS : aucun réglage tactique nouveau ; « serrage_marquage » garde son effet dans la cible
/// du preneur (R149), « effort_pressing » dans le rayon de sortie, « bloc.hauteur_ligne » dans u_M (R151 ne monte jamais).
/// </summary>
public sealed partial class DecisionDesJoueurs
{
    /// <summary>R152 : le motif du défenseur désigné qui, couvert ou dernier, va au contact en zone de danger. N'apparaît que règle allumée.</summary>
    public const string MotifEngagement = "engagement";

    /// <summary>Les neuf interrupteurs du chantier 4, tous éteints dans le jeu (le moteur les règle : MoteurAgents).</summary>
    public InterrupteursDeLaDefenseCollective DefenseCollective { get; init; } = InterrupteursDeLaDefenseCollective.Eteints;

    /// <summary>Chantier 4 : les compteurs hors journal « Défense collective (R149 à R157) » de ce match. Ils ne changent rien au match.</summary>
    public CompteursDeLaDefenseCollective CompteursDeLaDefenseCollective { get; } = new();

    // « ligne.ecart_recul » (R151), demandée au fichier de réglages, règle allumée ou non.
    private double _ecartRecul;

    private void DemanderLesReglagesDeLaDefenseCollective(LecteurDeReglages reglages)
    {
        _ecartRecul = reglages.Demander("ligne.ecart_recul");
        if (!(_ecartRecul >= 0.0))
            throw LecteurDeReglages.MauvaisReglage("ligne.ecart_recul", "une distance en mètres, positive ou nulle (très grande : la ligne recule jusqu'au bord de la surface)");
    }

    /// <summary>Ce que les cibles d'une équipe sans ballon ont calculé à ce pas, pour les compteurs (b) et (c). Jamais lu par une règle.</summary>
    private sealed class DefenseDuPas
    {
        public double? UM, UMRecule;
        public bool? Libre;
        public bool EnZone, EnJeu, AvecUnDesigne, AvecUnCouvreur;
        public int Vues, SansPreneur;
        public readonly List<(int Garde, int Preneur)> Preneurs = new();
    }

    private readonly DefenseDuPas?[] _defenseDuPas = new DefenseDuPas?[2];
    private readonly SortedDictionary<int, int>[] _preneursDAvant = { new(), new() };
    private readonly (int Porteur, bool EnZone, bool Libre, bool LignePassee)?[] _suiviDuPorteur = new (int, bool, bool, bool)?[2];

    // ------------------------------------------------------------------ R150 : le bloc glisse

    /// <summary>
    /// Le joueur adverse qui tient le ballon en jeu, pour R150 et R151 : ballon « tenu », par un joueur de l'autre équipe,
    /// remise jouée (le tireur d'une remise ne joue pas encore). Rien sinon.
    /// </summary>
    private static JoueurVu? AdversaireQuiTientLeBallon(PhotoDeLInstant photo, Equipe e)
    {
        if (photo.Ballon.Etat != BallonSurLeTerrain.Tenu || photo.RemiseAJouer != null) return null;
        return Chercher(photo, photo.Ballon.EquipeDuPorteur, photo.Ballon.NumeroDuPorteur) is JoueurVu p && p.Equipe != e.Nom ? p : null;
    }

    /// <summary>
    /// R150 : B* = B + V_P × τ, τ = « decision.periode » × la durée d'un pas, borné au terrain, dans le repère de l'équipe.
    /// Lu seulement par l'interpolation des photos (R21) et le v de référence de R99. Règle éteinte, équipe en possession,
    /// mise en place, ballon libre ou mort : B tel quel, au bit près.
    /// </summary>
    private (double Ub, double Vb) BallonQuiGlisse(PhotoDeLInstant photo, Equipe e, int sens, double ub, double vb, bool aLeBallon, bool pourLaMiseEnPlace)
    {
        // R198, 2 (lot 14, éteinte dans le jeu) : pendant une passe attendue qui arrive près du but, le ballon du bloc est
        // le point d'arrivée W, même si R150 est éteinte ; dans les cibles du pas comme dans UDeLaLigne (SortirOuTenir.cs).
        if (_lot14.DefenseQuiLitLArrivee && !aLeBallon && !pourLaMiseEnPlace && ArriveeLue(photo, e.Nom) is PasseAttendue arrivee)
            return (U(sens, arrivee.Wx), V(sens, arrivee.Wy));
        if (!DefenseCollective.BlocQuiGlisse || aLeBallon || pourLaMiseEnPlace) return (ub, vb);
        if (AdversaireQuiTientLeBallon(photo, e) is not JoueurVu p) return (ub, vb);
        double tau = _p.Periode * DureeDuPas;
        return (Maths.Borner(ub + sens * p.Vx * tau, 0.0, _longueur), Maths.Borner(vb - sens * p.Vy * tau, -_largeur / 2.0, _largeur / 2.0));
    }

    // ------------------------------------------------------------------ R151 : la ligne recule

    /// <summary>R151 : le porteur est « libre » si aucun joueur de champ de l'équipe n'est à « pression.rayon » ou moins de lui (positions réelles).</summary>
    private bool PorteurLibre(PhotoDeLInstant photo, Equipe e, JoueurVu porteur)
    {
        foreach (JoueurVu j in photo.Joueurs)
            if (j.Equipe == e.Nom && !j.EstGardien && Distance(j.X, j.Y, porteur.X, porteur.Y) <= _p.PressionRayon) return false;
        return true;
    }

    /// <summary>
    /// R151 : u_M' pour un porteur de u « up ». Libre : min(u_M ; max(u_P − « ligne.ecart_recul » ; 16,5)). Pressé (P4,
    /// proposition de design-technique appliquée) : min(u_M ; max(u_P ; 16,5)). Jamais plus haut que u_M.
    /// </summary>
    private double UQuiRecule(double uM, double up, bool libre)
    {
        double bas = libre ? up - _ecartRecul : up;
        // R160, 4 (lot de corrections du diagnostic, éteinte dans le jeu) : porteur pressé entre 16,5 m et 16,5 m +
        // « ligne.ecart_recul », la ligne tient au bord de la surface au lieu de remonter à sa hauteur.
        if (!libre && _correctionsDuDiagnostic.FermetureDuPorteurLibre && up > ProfondeurDeLaSurface && up <= ProfondeurDeLaSurface + _ecartRecul)
            bas = ProfondeurDeLaSurface;
        if (bas < ProfondeurDeLaSurface) bas = ProfondeurDeLaSurface;
        return uM < bas ? uM : bas;
    }

    /// <summary>
    /// R151 pour les cibles du pas : rend u_M' si la règle est allumée et joue (ballon tenu par un adversaire, en jeu),
    /// sinon u_M tel quel. Note dans « bilan » ce que la règle donne, allumée ou non (compteur (b)).
    /// </summary>
    private double LigneQuiRecule(PhotoDeLInstant photo, Equipe e, int sens, double uM, DefenseDuPas? bilan)
    {
        // R198, 3 (lot 14, éteinte dans le jeu) : pendant une passe attendue qui arrive près du but, R* (le receveur posé en
        // W) est lu comme le porteur ; libre ou non selon la distance à W des joueurs de l'équipe à leur place réelle. Sans
        // elle, la ligne remonte à u_M pendant le vol, puis redescend. Le compteur (b) du chantier 4 reste celui du ballon tenu.
        if (_lot14.DefenseQuiLitLArrivee && DefenseCollective.LigneQuiRecule && ArriveeLue(photo, e.Nom) is PasseAttendue arrivee)
            return UQuiRecule(uM, U(sens, arrivee.Wx), PorteurLibre(photo, e, arrivee.Attendu));
        if (AdversaireQuiTientLeBallon(photo, e) is not JoueurVu p) return uM;
        if (!DefenseCollective.LigneQuiRecule && bilan == null) return uM;
        bool libre = PorteurLibre(photo, e, p);
        double recule = UQuiRecule(uM, U(sens, p.X), libre);
        if (bilan != null) { bilan.UM = uM; bilan.UMRecule = recule; bilan.Libre = libre; }
        return DefenseCollective.LigneQuiRecule ? recule : uM;
    }

    // ------------------------------------------------------------------ R149 : la menace sans ballon

    /// <summary>
    /// Le point de marquage de R78 pour un adversaire en (xu ; xv), repère de l'équipe qui défend : à « marquage.distance »
    /// de lui vers le centre du but (0 ; 0) ; ce centre s'il en est plus près. Une seule fonction (retouche du CTO, point 2).
    /// </summary>
    private (double U, double V) PointDeMarquage(double xu, double xv)
    {
        double versLeBut = Distance(xu, xv, 0.0, 0.0);
        if (versLeBut > _d.MarquageDistance)
            return (xu - xu * _d.MarquageDistance / versLeBut, xv - xv * _d.MarquageDistance / versLeBut);
        return (0.0, 0.0);
    }

    /// <summary>
    /// R149, à la place du choix des preneurs de R101 (retouche du 14) quand elle est allumée. Les menaces : tout
    /// adversaire de champ, autre que le porteur, hors-jeu compris, dont le point visé D_X = X + v_X × |X − B| /
    /// « passe.vitesse_estimee » (borné au terrain) est à « axe.distance_danger » ou moins du centre du but ; servies de
    /// la plus proche du but à la plus éloignée (à égalité, le plus petit numéro). Candidats : les joueurs sans rôle qui
    /// peuvent être désignés, autres que le désigné, dont la place visée (après R99 et R77, avant R78) est à
    /// « marquage.rayon » ou moins de D_X. Le preneur : la plus petite durée de course, départ arrêté (mesure de R115),
    /// depuis sa place réelle jusqu'à son point de marquage M_X ; pour un membre de la ligne, jusqu'à (u de sa place ;
    /// v de M_X) : il ne quitte pas la ligne. À égalité, le plus petit numéro. Cible : T + kz × (M_X − T), v seul pour
    /// un membre de la ligne. Joue aussi pendant un ballon mort. Aucune mémoire, aucun tirage.
    /// </summary>
    private void PrendreLesMenaces(List<CibleEnCours> enCours, PhotoDeLInstant photo, Equipe e, int sens, ZoneDeDanger zone, long pasJoue, DefenseDuPas? bilan)
    {
        var menaces = new List<(double D, double U, double V, int Numero)>();
        // R198, 4 (lot 14, éteinte dans le jeu) : le temps du ballon part de W (la zone le porte déjà), et le receveur n'est
        // plus à garder si un désigné sort sur lui. Le passeur reste une menace, comme avant.
        int? dejaPris = _lot14.DefenseQuiLitLArrivee ? ReceveurDejaPris(photo, e) : null;
        for (int i = 0; i < photo.Joueurs.Count; i++)
        {
            JoueurVu a = photo.Joueurs[i];
            if (a.Equipe == e.Nom || a.EstGardien || photo.EstPorteur(a)) continue;
            if (a.Numero == dejaPris) continue;
            // R220 (lot 19, éteinte dans le jeu) : l'attaquant qui a déjà son garde serré n'est plus une menace à prendre.
            if (Lot19.GardeSerree && EstGardeDePres(enCours, a.Numero)) continue;
            double au = U(sens, a.X), av = V(sens, a.Y);
            double duree = Distance(au, av, zone.Ub, zone.Vb) / _p.PasseVitesseEstimee;
            double du = Maths.Borner(au + sens * a.Vx * duree, 0.0, _longueur);
            double dv = Maths.Borner(av - sens * a.Vy * duree, -_largeur / 2.0, _largeur / 2.0);
            // R215 (lot 16, éteinte dans le jeu) : le receveur encore gardé est lu à W (D = W), sans prolonger sa vitesse.
            if (Lot16.ReceveurGarde && _lot14.DefenseQuiLitLArrivee && ArriveeLue(photo, e.Nom) is PasseAttendue pr && pr.Receveur.Numero == a.Numero)
            {
                du = Maths.Borner(U(sens, pr.Wx), 0.0, _longueur);
                dv = Maths.Borner(V(sens, pr.Wy), -_largeur / 2.0, _largeur / 2.0);
            }
            double d = Distance(du, dv, 0.0, 0.0);
            if (d > _axe.DistanceDanger) continue;
            // La photo suit les numéros croissants : l'insertion ne dépasse que les distances strictement plus grandes.
            int rang = menaces.Count;
            while (rang > 0 && menaces[rang - 1].D > d) rang--;
            menaces.Insert(rang, (d, du, dv, a.Numero));
        }
        if (bilan != null) bilan.Vues = menaces.Count;

        foreach ((double _, double xu, double xv, int garde) in menaces)
        {
            (double mu, double mv) = PointDeMarquage(xu, xv);
            int preneur = -1;
            double plusCourte = double.PositiveInfinity;
            for (int n = 0; n < enCours.Count; n++)
            {
                CibleEnCours c = enCours[n];
                if (c.Role != RoleEnZone.Aucun || EstLeDefenseurDesigne(c.Joueur) || !PeutEtreDesigne(c.Joueur, pasJoue)) continue;
                if (Distance(c.U0, c.V0, xu, xv) > _d.MarquageRayon) continue;
                // R214 (lot 16, éteinte dans le jeu) : un membre de la ligne se mesure jusqu'au u qu'il atteindrait (vers le bas seulement).
                double butU = c.MembreDeLaLigne ? (Lot16.MarqueurCoteBut ? c.U0 + zone.H * ((c.U0 < mu ? c.U0 : mu) - c.U0) : c.U0) : mu;
                double duree = DureeDeCourseDe(c.Joueur, Distance(U(sens, c.Joueur.X), V(sens, c.Joueur.Y), butU, mv));
                if (duree < plusCourte) { plusCourte = duree; preneur = n; }
            }
            if (preneur < 0)
            {
                if (bilan != null) bilan.SansPreneur++;
                continue;
            }
            CibleEnCours p = enCours[preneur];
            double k = _d.MarquagePartBase * (1.0 + TactiqueDeLEquipe.S(e.Tactique.Curseur(p.Joueur.Emplacement!.Value, TactiqueDeLEquipe.RoleDefense, CurseurSerrageMarquage)));
            double kz = k + zone.G * _axe.PartPrise * (1.0 - k);
            // R214 (lot 16, éteinte dans le jeu) : le marqueur passe côté but avec l'entrée dans la zone de danger (h) ; un membre de la ligne ne monte jamais.
            if (Lot16.MarqueurCoteBut) kz += zone.H * (1.0 - kz);
            double nu = p.MembreDeLaLigne ? (Lot16.MarqueurCoteBut ? p.U0 + zone.H * ((p.U0 < mu ? p.U0 : mu) - p.U0) : p.U0) : p.U0 + kz * (mu - p.U0);
            double nv = p.V0 + kz * (mv - p.V0);
            enCours[preneur] = p with { U = nu, V = nv, Motif = nu != p.U0 || nv != p.V0 ? MotifMarquage : p.Motif0, Role = RoleEnZone.Preneur, Garde = garde };
            bilan?.Preneurs.Add((garde, p.Joueur.Numero));
        }
    }

    // ------------------------------------------------------------------ R153 : le couvreur, premier arrivé

    /// <summary>R153 : la durée de course, départ arrêté (mesure de R115), d'un joueur depuis sa place réelle jusqu'au point K (repère de l'équipe).</summary>
    private double DureeJusquA(JoueurVu j, int sens, double ku, double kv) =>
        DureeDeCourseDe(j, Distance(U(sens, j.X), V(sens, j.Y), ku, kv));

    /// <summary>Le point K de R101 pour un ballon en (bu ; bv), sans duel : sur le segment ballon – centre du but, à dK du ballon.</summary>
    private (double U, double V) PointKDeLaZone(double bu, double bv)
    {
        double dB = Distance(bu, bv, 0.0, 0.0);
        double dK = _d.DistanceCadrage + _axe.DistanceCouverture;
        double moitie = (_d.DistanceCadrage + dB) / 2.0;
        if (moitie < dK) dK = moitie;
        return dB > dK ? (bu - bu * dK / dB, bv - bv * dK / dB) : (0.0, 0.0);
    }

    // ------------------------------------------------------------------ R154 : la ligne se resserre en zone

    /// <summary>
    /// R154 : en zone de danger, quand le défenseur désigné ou le couvreur est un membre de la ligne, les membres de la
    /// ligne sans rôle se resserrent en v autour du v de K, par la chaîne de R125 : de proche en proche depuis K, de
    /// chaque côté, aucun n'est à plus de « ligne.intervalle_max » du précédent. La chaîne se calcule sur le v entier ;
    /// la cible est v0 + h × (v1 − v0) dans la bande d'entrée. Motif « resserrement ». Après R100 : ni preneur, ni
    /// couvreur, ni fermeur, ni le désigné ne sont touchés. Un membre posé exactement sur v_K est rangé du côté du ballon.
    /// </summary>
    private void ResserrerEnZone(List<CibleEnCours> enCours, ZoneDeDanger zone, int couvreur)
    {
        int designe = RangDuCouvert(enCours, null);
        if (designe < 0) return;
        if (!enCours[designe].MembreDeLaLigne && !(couvreur >= 0 && enCours[couvreur].MembreDeLaLigne)) return;
        (_, double vK) = PointKDeLaZone(zone.Ub, zone.Vb);
        foreach (double signe in new[] { 1.0, -1.0 })
        {
            // Les membres de ce côté, du plus proche de v_K au plus éloigné (à égalité, le plus petit numéro : l'ordre de enCours).
            var cote = new List<int>();
            for (int n = 0; n < enCours.Count; n++)
            {
                CibleEnCours c = enCours[n];
                if (!c.MembreDeLaLigne || c.Role != RoleEnZone.Aucun || n == designe) continue;
                bool haut = c.V > vK || (c.V == vK && zone.Vb >= vK);
                if (haut != (signe > 0.0)) continue;
                int rang = cote.Count;
                while (rang > 0 && Maths.Absolu(enCours[cote[rang - 1]].V - vK) > Maths.Absolu(c.V - vK)) rang--;
                cote.Insert(rang, n);
            }
            double precedent = vK;
            foreach (int n in cote)
            {
                CibleEnCours c = enCours[n];
                double v0 = c.V;
                if (Maths.Absolu(v0 - precedent) > _sortie.IntervalleMax)
                {
                    double v1 = precedent + signe * _sortie.IntervalleMax;
                    enCours[n] = c with { V = zone.H >= 1.0 ? v1 : v0 + zone.H * (v1 - v0), Motif = MotifResserrement };
                    precedent = v1;
                }
                else precedent = v0;
            }
        }
    }

    // ------------------------------------------------------------------ R156 : la défense projetée lit ces règles

    // Le numéro du couvreur de la dernière projection Π (pour les notes du porteur) ; rien, règle éteinte ou sans couvreur.
    private int? _couvreurDePi;
    // Le plus grand recul (m) d'un membre de la ligne dans la dernière projection Π (R156, 3), pour les notes ; rien si la ligne n'y recule pas.
    private double? _reculDePi;

    /// <summary>
    /// R156, 1 : le presseur d'une passe vers « jb » reçue en P (repère du porteur) au temps t, tel que R126 le choisirait
    /// au pas qui suit la frappe : R* est « jb » posé en P à vitesse nulle, k_W le nombre de pas du vol (t moins
    /// « controle.delai »), e la direction porteur → P. Les mesures de R115, R119 et R123 sont gardées par photo pour le
    /// vrai porteur : elles sont mises de côté le temps de ce calcul, puis remises. Rend le rang dans la projection, ou rien
    /// (aucun retenu : le presseur d'avant, le plus petit temps d'accès).
    /// </summary>
    private int? PresseurSelonR126(Scene s, Projection pr, JoueurVu jb, double pu, double pv, double t, JoueurVu? exclu)
    {
        PhotoDeLInstant photo = s.Photo;
        double wx = X(s.Sens, pu), wy = Y(s.Sens, pv);
        double ex = wx - s.Porteur.X, ey = wy - s.Porteur.Y;
        double n = Maths.Racine(ex * ex + ey * ey);
        if (!(n > 0.0)) return null;
        // Le nombre de pas entiers qui couvre t (à 10⁻⁹ pas près), sans la fonction du langage (résultat égal sur toute machine).
        double pasDuVol = t / DureeDuPas - 1e-9;
        long kW = (long)pasDuVol;
        if (kW < pasDuVol) kW++;
        kW -= _p.ControleDelai;
        if (kW < 0) kW = 0;
        string equipe = Autre(s.Equipe.Nom);
        var passe = new PasseAttendue(equipe, jb, jb with { X = wx, Y = wy, Vx = 0.0, Vy = 0.0 }, wx, wy, kW, ex / n, ey / n, photo.Pas + 1);
        OublierSiNouvellePhoto(photo);
        var acces = _acces;
        var rang1 = _peutEtreDeRang1;
        var ecarts = _ecartsDeLaSortie;
        bool parLaProfondeur = _ecarteParLaProfondeur, fauteDeCouverture = _ecarteFauteDeCouverture;
        _acces = new();
        _peutEtreDeRang1 = new();
        _ecartsDeLaSortie = new();
        JoueurVu? choisi;
        try
        {
            choisi = ChoixEnVol(photo, equipe, passe, photo.Pas + 1, exclu?.Numero);
        }
        finally
        {
            _acces = acces;
            _peutEtreDeRang1 = rang1;
            _ecartsDeLaSortie = ecarts;
            _ecarteParLaProfondeur = parLaProfondeur;
            _ecarteFauteDeCouverture = fauteDeCouverture;
        }
        if (choisi == null) return null;
        for (int i = 0; i < pr.Adversaires.Length; i++)
            if (ReferenceEquals(pr.Adversaires[i].Joueur, choisi)) return i;
        return null;
    }

    /// <summary>
    /// R156, 2 et 3 : où Π met le couvreur et la ligne, repère du porteur (le but attaqué en (longueur ; 0)) ; rien, règle
    /// éteinte. Par rang d'adversaire : sa place projetée, ou rien s'il ne bouge pas. Sans presseur : pas de couvreur, le point 3 seul.
    /// 2. Le couvreur : si le porteur garde le ballon et qu'un couvreur est en place dans la photo (motif « couverture »),
    ///    c'est lui. Sinon, en zone de danger (P à « axe.distance_danger » ou moins du but), R153 : la plus petite durée de
    ///    course jusqu'à K de R101 ; hors zone, R121 : le point C(K_P), candidats de la même classe (ligne ou non) que le
    ///    presseur, un membre de la ligne mesuré sur sa projection (son u de la photo ; v de C). Il avance vers ce point
    ///    de course(r, v0, a, v_max, t), sans le dépasser ; r = 0 si le porteur garde le ballon.
    /// 3. Si R151 est allumée et que P est libre dans Π (aucun adversaire de champ, presseur et couvreur projetés, à
    ///    « pression.rayon » ou moins), chaque membre de la ligne autre que le presseur et le couvreur descend, en u
    ///    seulement, vers min(u ; max(u(P) − « ligne.ecart_recul » ; 16,5)), de course(r, 0, a, v_max, t) au plus.
    /// </summary>
    private (double U, double V)?[]? DefenseProjeteeDe(Scene s, Projection pr, double pu, double pv, double t, JoueurVu? exclu,
        int presseur, double reaction, bool garde, out int? numeroDuCouvreur)
    {
        numeroDuCouvreur = null;
        _reculDePi = null;
        if (!DefenseCollective.DefenseProjetee) return null;
        var places = new (double U, double V)?[pr.Adversaires.Length];
        bool Compte(int i) => i != presseur && !pr.Adversaires[i].Joueur.EstGardien && !ReferenceEquals(pr.Adversaires[i].Joueur, exclu) && EstDeChamp(pr.Adversaires[i].Joueur);
        double pressU = 0.0, pressV = 0.0;
        int couvreur = -1;
        // Sans presseur (le porteur garde le ballon et personne n'est désigné sur lui), personne ne sort : pas de couvreur
        // (la défense n'en choisit un que derrière celui qui sort) ; la ligne, elle, recule quand même (point 3).
        if (presseur >= 0)
        {
            AdversaireProjete ap = pr.Adversaires[presseur];
            (double ku, double kv) = PointDeCadrage(pu, pv);
            pressU = ap.U;
            pressV = ap.V;
            double dp = Distance(ap.U, ap.V, ku, kv);
            if (dp > 0.0)
            {
                double x = Course(reaction, garde ? VitesseVers(ap, ku, kv) : 0.0, ap.Acceleration, ap.VitesseMax, t);
                if (x > dp) x = dp;
                pressU = ap.U + x * (ku - ap.U) / dp;
                pressV = ap.V + x * (kv - ap.V) / dp;
            }

            // 2. Le couvreur. Le repère de l'équipe qui défend : u' = longueur − u ; v' = −v.
            bool enZone = !SansProtectionDeLAxe && _axe.DistanceDanger > 0.0 && Distance(pu, pv, _longueur, 0.0) <= _axe.DistanceDanger;
            (double cuDef, double cvDef) = enZone ? PointKDeLaZone(_longueur - pu, -pv) : PointDeCouverture(_longueur - ku, -kv);
            double cu = _longueur - cuDef, cv = -cvDef;
            if (garde)
                for (int i = 0; i < pr.Adversaires.Length && couvreur < 0; i++)
                    if (Compte(i) && pr.Adversaires[i].Joueur.Motif == MotifCouverture) couvreur = i;
            if (couvreur < 0)
            {
                bool ligneDuPresseur = EstMembreDeLaLigne(ap.Joueur);
                double plusTot = double.PositiveInfinity;
                // La projection suit l'ordre de la photo, numéros croissants : « < » garde le plus petit numéro à égalité.
                for (int i = 0; i < pr.Adversaires.Length; i++)
                {
                    if (!Compte(i)) continue;
                    AdversaireProjete a = pr.Adversaires[i];
                    bool ligne = EstMembreDeLaLigne(a.Joueur);
                    if (!enZone && ligne != ligneDuPresseur) continue;
                    double duree = DureeDeCourse.DepartArrete(Distance(a.U, a.V, !enZone && ligne ? a.U : cu, cv), a.Acceleration, a.VitesseMax);
                    if (duree < plusTot) { plusTot = duree; couvreur = i; }
                }
            }
            if (couvreur >= 0)
            {
                AdversaireProjete a = pr.Adversaires[couvreur];
                double butU = !enZone && EstMembreDeLaLigne(a.Joueur) ? a.U : cu;
                double d = Distance(a.U, a.V, butU, cv);
                if (d > 0.0)
                {
                    double x = Course(garde ? 0.0 : a.Reaction, VitesseVers(a, butU, cv), a.Acceleration, a.VitesseMax, t);
                    if (x > d) x = d;
                    places[couvreur] = (a.U + x * (butU - a.U) / d, a.V + x * (cv - a.V) / d);
                }
                numeroDuCouvreur = a.Joueur.Numero;
            }
        }

        // 3. La ligne qui recule devant un lieu libre.
        if (!DefenseCollective.LigneQuiRecule) return places;
        for (int i = 0; i < pr.Adversaires.Length; i++)
        {
            AdversaireProjete a = pr.Adversaires[i];
            if (a.Joueur.EstGardien || ReferenceEquals(a.Joueur, exclu)) continue;
            (double qu, double qv) = i == presseur ? (pressU, pressV) : places[i] ?? (a.U, a.V);
            if (Distance(qu, qv, pu, pv) <= _p.PressionRayon) return places;
        }
        for (int i = 0; i < pr.Adversaires.Length; i++)
        {
            if (!Compte(i) || i == couvreur || !EstMembreDeLaLigne(pr.Adversaires[i].Joueur)) continue;
            AdversaireProjete a = pr.Adversaires[i];
            double uDef = _longueur - a.U;
            double descente = uDef - UQuiRecule(uDef, _longueur - pu, libre: true);
            if (!(descente > 0.0)) continue;
            double x = Course(garde ? 0.0 : a.Reaction, 0.0, a.Acceleration, a.VitesseMax, t);
            if (x > descente) x = descente;
            places[i] = (a.U + x, a.V);
            if (_reculDePi is not double deja || x > deja) _reculDePi = x;
        }
        return places;
    }

    // ------------------------------------------------------------------ les compteurs (b) et (c), hors journal

    /// <summary>
    /// Les compteurs (b), (c) et les pas en « engagement » de (d), une fois par pas, sur la photo et ce que les cibles du
    /// pas ont calculé. Rien ici ne change une décision.
    /// </summary>
    private void CompterLaDefenseCollective(PhotoDeLInstant photo)
    {
        CompteursDeLaDefenseCollective c = CompteursDeLaDefenseCollective;
        c.Regles = DefenseCollective;
        c.DistanceDeDanger = SansProtectionDeLAxe ? 0.0 : _axe.DistanceDanger;
        for (int i = 0; i < _cibles.Length && i < photo.Joueurs.Count; i++)
            if (_cibles[i] is Cible cible && cible.Motif == MotifEngagement) c.PasEnEngagement++;
        foreach (Equipe e in _equipes)
        {
            int r = Rang(e.Nom);
            DefenseDuPas? bilan = _defenseDuPas[r];
            _defenseDuPas[r] = null;
            if (bilan == null) { _suiviDuPorteur[r] = null; _preneursDAvant[r].Clear(); continue; }

            // (c) La zone.
            if (bilan.EnZone)
            {
                c.PasEnZone++;
                c.MenacesVues += bilan.Vues;
                c.MenacesPrises += bilan.Preneurs.Count;
                c.MenacesSansPreneur += bilan.SansPreneur;
                foreach ((int garde, int preneur) in bilan.Preneurs)
                    if (_preneursDAvant[r].TryGetValue(garde, out int avant) && avant != preneur) c.ChangementsDePreneur++;
                if (bilan.EnJeu && bilan.AvecUnDesigne)
                {
                    c.PasEnZoneAvecUnDesigne++;
                    if (!bilan.AvecUnCouvreur) c.PasSansCouvreur++;
                }
            }
            _preneursDAvant[r].Clear();
            if (bilan.EnZone) foreach ((int garde, int preneur) in bilan.Preneurs) _preneursDAvant[r][garde] = preneur;

            // (b) La ligne : seulement face à un joueur de champ qui tient le ballon, avec une ligne et son meneur.
            if (bilan.UM is not double uM || bilan.UMRecule is not double recule || bilan.Libre is not bool libre
                || AdversaireQuiTientLeBallon(photo, e) is not JoueurVu p || p.EstGardien)
            {
                _suiviDuPorteur[r] = null;
                continue;
            }
            int sens = photo.SensDe(e.Nom);
            double up = U(sens, p.X), somme = 0.0;
            int membres = 0;
            bool passee = true;
            foreach (JoueurVu j in photo.Joueurs)
            {
                if (j.Equipe != e.Nom || !EstDeChamp(j) || !e.LigneDefensive.Contains(j.Emplacement!.Value)) continue;
                double uj = U(sens, j.X);
                membres++;
                somme += uj;
                if (!(up < uj)) passee = false;
            }
            if (membres == 0) { _suiviDuPorteur[r] = null; continue; }
            c.PasAvecUnPorteurEtUneLigne++;
            if (libre) c.PasOuLePorteurEstLibre++;
            if (recule < uM) c.PasOuLaLigneBaisse++;
            if (_suiviDuPorteur[r] is (int numero, bool enZoneAvant, bool libreAvant, bool passeeAvant) && numero == p.Numero)
            {
                if (libreAvant != libre)
                {
                    c.BasculesLibrePresse++;
                    // Compteur (a) du lot de corrections : la ligne que R123 lit bascule-t-elle avec le porteur (R151) ? Jamais avec R161.
                    if (AvecProfondeurDeSortie && DefenseCollective.LigneQuiRecule && !SortieGardee && !bilan.EnZone
                        && UQuiRecule(uM, up, true) != UQuiRecule(uM, up, false))
                        CompteursDesCorrectionsDuDiagnostic.BasculesDeLaLigneDeR123++;
                }
                if (!enZoneAvant && bilan.EnZone)
                {
                    c.EntreesEnZone++;
                    c.SommeDesEcartsALEntree += up - somme / membres;
                    if (passee) c.EntreesLignePassee++;
                }
                if (!passeeAvant && passee && !bilan.EnZone) c.PorteursPassantLaLigne++;
            }
            _suiviDuPorteur[r] = (p.Numero, bilan.EnZone, libre, passee);
        }
    }
}
