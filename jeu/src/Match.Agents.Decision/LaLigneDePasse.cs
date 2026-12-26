using Jeu.Match.Agents.Etat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// Ce que le passeur sait d'un adversaire pour juger une ligne de passe (tâche 2.2f) : sa position dans le repère de
/// l'équipe du passeur (u ; v), sa réaction en secondes (R57, TempsDeReaction) et sa course (R7, ou R68 et R73 pour le
/// gardien provisoire). Ni son intention : il part arrêté, comme dans l'estimation de R57, SAUF quand le lot 39 (R249, éteinte dans le jeu)
/// renseigne « Vu » et « Vv », sa vitesse du moment dans le même repère : il garde alors cette vitesse pendant sa réaction (voir
/// <see cref="LaLigneDePasse"/>, « RetardAvecElan »). Les deux à zéro (toujours le cas règle éteinte, et pour un défenseur à l'arrêt) :
/// le calcul d'avant, au bit près. Lot 40 (R252, éteinte dans le jeu) : « ZoneDuReceveur » (zéro, règle éteinte) est la distance à la rencontre du receveur en deçà de
/// laquelle un défenseur lancé n'est plus lu sur la ligne : il vient sur le receveur, ce que le terme de réception de R37 pèse déjà.
/// </summary>
public sealed record AdversaireDeLaLigne(double U, double V, double Reaction, double Acceleration, double VitesseMax, double Vu = 0.0, double Vv = 0.0,
    double ZoneDuReceveur = 0.0);

/// <summary>Les valeurs de réglage que lit la ligne lue au temps (tâche 2.2f). Un test peut en changer une sans toucher au fichier.</summary>
public sealed record ReglagesDeLaLigne(RoulementDuBallon Roulement, double VitesseArrivee, double VitesseMax, double Marge,
    double ControleRayon, double RayonSurpris);

/// <summary>
/// Une passe au sol évaluée par le porteur, calculée UNE FOIS et partagée (correction du 2026-12-15 sous R38, « un seul
/// exemplaire ») : la trajectoire prévue (R52, R12, sans erreur), la rencontre W du receveur (R104, « La rencontre ») et,
/// à la demande, les points lus au centième. La fermeture f (2.2f), le terme de réception (point 98) et la lecture du
/// défenseur (R104) la lisent tous les trois. Positions dans le repère de l'équipe du porteur.
/// </summary>
public sealed class PassePrevue
{
    /// <summary>Le ballon à la frappe (Pu ; Pv), le point visé D (Du ; Dv), la distance d, la direction unitaire (Eu ; Ev).</summary>
    public double Pu { get; }
    public double Pv { get; }
    public double Du { get; }
    public double Dv { get; }
    public double Longueur { get; }
    public double Eu { get; }
    public double Ev { get; }
    /// <summary>Le receveur X : sa position sur la photo et sa course (R7).</summary>
    public AdversaireDeLaLigne Receveur { get; }
    public TrajectoireAuSol Trajectoire { get; }
    /// <summary>R104, « La rencontre » : le contact prévu du receveur, un point Q_k (à défaut l'arrivée), et son abscisse S.</summary>
    public (double U, double V, double S) Rencontre { get; }

    private IReadOnlyList<(double Temps, double Distance)>? _pointsLus;

    internal PassePrevue(ReglagesDeLaLigne r, double pu, double pv, double du, double dv, AdversaireDeLaLigne receveur)
    {
        Pu = pu; Pv = pv; Du = du; Dv = dv;
        Longueur = LaLigneDePasse.Distance(pu, pv, du, dv);
        Eu = (du - pu) / Longueur;
        Ev = (dv - pv) / Longueur;
        Receveur = receveur;
        TrajectoireAuSol? t = null;
        Rencontre = LaLigneDePasse.Rencontre(r, pu, pv, du, dv, receveur, ref t);
        Trajectoire = t!;
    }

    /// <summary>Les points lus au pas de LaLigneDePasse.LecturesParPas (calculés au premier besoin, puis gardés).</summary>
    public IReadOnlyList<(double Temps, double Distance)> PointsLus(ReglagesDeLaLigne r) =>
        _pointsLus ??= r.Roulement.PointsLus(Longueur, Trajectoire.VitesseDeDepart, LaLigneDePasse.LecturesParPas);
}

/// <summary>
/// R37, f lue au temps (spécification, sous R38, « La ligne lue au temps (tâche 2.2f) », corrigée le 2026-12-15 : bloc
/// « Correction du 2026-12-15 » et « Correction du tour 2 »). Comportement réel reproduit : un passeur choisit une ligne
/// qu'aucun défenseur ne peut atteindre à temps, ou il renonce ; pour chaque ligne, il compare le temps d'arrivée des
/// défenseurs (réaction + course) au temps du ballon, avec une marge (recherche/tactique/03-passes-coupees-en-route.md,
/// repère 3, « probable » ; la marge, elle, est sans source, point 45). Le receveur vient au-devant du ballon (fiche 02,
/// question 2) : il le touche à sa rencontre W, et par R58 plus personne ne le touche après.
///
/// La fermeture f d'une passe au sol est le plus grand, sur tous les adversaires (gardien compris, R72), de f_J :
/// - « dans ses jambes » : J à au plus « controle.rayon_surpris » du segment [ballon, W] : f_J = 1 (R58 lui donne ce contact) ;
/// - sinon f_J = borner01(1 − e_J / « passe.marge_ligne »), e_J étant son retard : le plus petit, sur les POINTS LUS de
///   la trajectoire prévue (le ballon tous les centièmes de seconde) d'abscisse strictement inférieure à celle de W, de
///   son temps d'accès moins le temps du ballon. Ni l'arrivée D ni la clause « à l'arrivée, le receveur » : un marqueur
///   collé au receveur ne ferme plus la ligne, il pèse par le terme de réception (point 98, dans LePorteurDecide).
/// Le même retard est le retard à la coupe de R104 (un seul calcul) ; le point de coupe C, lui, reste cherché sur les Q_k.
/// Elle n'est qu'une estimation qui sert à choisir (R36) : seule la Physique décide de ce qui arrive au ballon.
///
/// La lecture d'avant le 2026-12-15 (jusqu'à D, aux seuls Q_k, avec la clause) reste ici, sous les noms « …JusquaD » et
/// « …SurLesQk », pour le seul test de non-régression (DecisionDesJoueurs.LectureDuPasseurJusquaD) ; le jeu ne s'en sert jamais.
/// </summary>
public static class LaLigneDePasse
{
    /// <summary>
    /// Le nombre de points lus par pas de 0,1 s : un tous les centièmes de seconde (« Correction du tour 2 »). Un pas de
    /// calcul, pas une valeur de réglage : il n'entre pas dans le fichier de réglages. Les tests (test de sens (g)) le
    /// comparent au millième.
    /// </summary>
    public const int LecturesParPas = 10;

    /// <summary>La passe au sol du porteur (pu ; pv) vers D, vers ce receveur : trajectoire et rencontre, une fois par passe évaluée.</summary>
    public static PassePrevue Prevoir(ReglagesDeLaLigne r, double pu, double pv, double du, double dv, AdversaireDeLaLigne receveur) =>
        new(r, pu, pv, du, dv, receveur);

    /// <summary>f de cette passe : le plus grand des f_J sur tous les adversaires.</summary>
    public static double Fermeture(ReglagesDeLaLigne r, PassePrevue passe, IEnumerable<AdversaireDeLaLigne> adversaires)
    {
        double f = 0.0;
        foreach (AdversaireDeLaLigne a in adversaires)
        {
            double fj = FermetureDUnAdversaire(r, passe, a).F;
            if (fj > f) f = fj;
        }
        return f;
    }

    /// <summary>
    /// f_J d'un seul adversaire et son retard e_J en secondes : NaN s'il est « dans ses jambes » (sur [ballon, W]), +∞
    /// s'il n'y a aucun point lu avant la rencontre (receveur tout près du passeur : f_J = 0). C'est aussi le retard à
    /// la coupe de R104. « lecturesParPas » : pour les tests de sens (e) et (g) seulement (1 : les seuls Q_k ; 100 : le millième).
    /// </summary>
    public static (double F, double Retard) FermetureDUnAdversaire(ReglagesDeLaLigne r, PassePrevue passe, AdversaireDeLaLigne a,
        int lecturesParPas = LecturesParPas)
    {
        (double wu, double wv, double ws) = passe.Rencontre;
        if (Placement.DistanceAuSegment(a.U, a.V, passe.Pu, passe.Pv, wu, wv) <= r.RayonSurpris) return (1.0, double.NaN);
        IReadOnlyList<(double Temps, double Distance)> points = lecturesParPas == LecturesParPas
            ? passe.PointsLus(r)
            : r.Roulement.PointsLus(passe.Longueur, passe.Trajectoire.VitesseDeDepart, lecturesParPas);
        double retard = PlusPetitRetard(r, a, points, passe.Pu, passe.Pv, passe.Eu, passe.Ev, ws);
        return (Maths.Borner(1.0 - retard / r.Marge, 0.0, 1.0), retard);
    }

    /// <summary>
    /// R104, « Le départ » : le point de coupe C d'un défenseur, le premier des Q_k d'abscisse strictement inférieure à
    /// celle de la rencontre où sa durée de course, départ arrêté, SANS réaction, sur la distance moins « controle.rayon »,
    /// est au plus le temps du ballon ; rien s'il n'y en a aucun (depuis le tour 2 du 15, il n'est alors pas candidat).
    /// </summary>
    public static (double U, double V, double S)? PointDeCoupe(ReglagesDeLaLigne r, PassePrevue passe, AdversaireDeLaLigne a)
    {
        TrajectoireAuSol? t = passe.Trajectoire;
        return PremierPointATemps(r, passe.Pu, passe.Pv, passe.Du, passe.Dv, a, ref t, passe.Rencontre.S);
    }

    /// <summary>
    /// Lecture d'avant le 2026-12-15, pour le seul test de non-régression : le retard à la coupe de R104 du 14, aux
    /// seuls Q_k en amont de la rencontre, « dans ses jambes » lu sur tout le segment [ballon, D].
    /// </summary>
    public static double RetardALaCoupeSurLesQk(ReglagesDeLaLigne r, PassePrevue passe, AdversaireDeLaLigne a)
    {
        TrajectoireAuSol? t = passe.Trajectoire;
        return RetardALaCoupe(r, passe.Pu, passe.Pv, passe.Du, passe.Dv, a, ref t, passe.Rencontre.S);
    }

    // ------------------------------------------------------------------ la lecture d'avant le 2026-12-15 (non-régression)

    /// <summary>
    /// Lecture d'avant le 2026-12-15 (2.2f du 13), pour le seul test de non-régression : f d'une passe au sol vers D,
    /// « receveur » : la position du partenaire visé sur la photo. Points : fin de chaque pas puis l'arrivée, avec la
    /// clause « à l'arrivée, le receveur » ; « dans ses jambes » sur [ballon, D].
    /// </summary>
    public static double FermetureJusquaD(ReglagesDeLaLigne r, double pu, double pv, double du, double dv, double ru, double rv,
        IEnumerable<AdversaireDeLaLigne> adversaires)
    {
        TrajectoireAuSol? trajectoire = null;
        double f = 0.0;
        foreach (AdversaireDeLaLigne a in adversaires)
        {
            double fj = FermetureDUnAdversaireJusquaD(r, pu, pv, du, dv, ru, rv, a, ref trajectoire).F;
            if (fj > f) f = fj;
        }
        return f;
    }

    /// <summary>f_J et e_J d'un adversaire, lecture d'avant le 2026-12-15 (NaN : « dans ses jambes » sur [ballon, D]).</summary>
    public static (double F, double Retard) FermetureDUnAdversaireJusquaD(ReglagesDeLaLigne r, double pu, double pv, double du, double dv,
        double ru, double rv, AdversaireDeLaLigne a)
    {
        TrajectoireAuSol? trajectoire = null;
        return FermetureDUnAdversaireJusquaD(r, pu, pv, du, dv, ru, rv, a, ref trajectoire);
    }

    private static (double F, double Retard) FermetureDUnAdversaireJusquaD(ReglagesDeLaLigne r, double pu, double pv, double du, double dv,
        double ru, double rv, AdversaireDeLaLigne a, ref TrajectoireAuSol? trajectoire)
    {
        // Dans ses jambes : le ballon passerait sur lui pendant sa réaction, et R58 lui donne ce contact.
        if (Placement.DistanceAuSegment(a.U, a.V, pu, pv, du, dv) <= r.RayonSurpris) return (1.0, double.NaN);

        double d = Distance(pu, pv, du, dv);
        trajectoire ??= r.Roulement.TrajectoirePrevue(d, r.VitesseArrivee, r.VitesseMax);
        double eu = (du - pu) / d, ev = (dv - pv) / d;
        // Sans borne : tous les points de fin de pas.
        double retard = PlusPetitRetard(r, a, trajectoire.Points, pu, pv, eu, ev, double.PositiveInfinity);
        // L'arrivée : D, ou le point d'arrêt si le ballon s'arrête avant ; le marqueur du receveur compte comme proche de D.
        double sa = trajectoire.DistanceDArrivee;
        double aArrivee = Distance(a.U, a.V, pu + sa * eu, pv + sa * ev);
        double aReceveur = Distance(a.U, a.V, ru, rv);
        double eArrivee = Acces(r, a, aArrivee < aReceveur ? aArrivee : aReceveur) - trajectoire.TempsDArrivee;
        if (eArrivee < retard) retard = eArrivee;
        return (Maths.Borner(1.0 - retard / r.Marge, 0.0, 1.0), retard);
    }

    /// <summary>
    /// R104, « La rencontre » (correction du 2026-12-14) : le contact prévu du receveur X sur la passe au sol du porteur
    /// (pu ; pv) vers D, tel que R57 le lui donnera après la frappe (2.2h : réaction nulle). C'est le calcul du point de
    /// coupe d'avant le 14, appliqué au receveur : le premier point de la trajectoire prévue (fin de chaque pas) où sa
    /// durée de course, départ arrêté, sans réaction, sur la distance moins « controle.rayon », tient dans le temps du
    /// ballon ; à défaut, l'arrivée (D, ou le point d'arrêt du ballon). « S » : son abscisse sur la trajectoire, la
    /// borne des points de coupe possibles. Une estimation du défenseur, sur les positions du pas L : la recherche lancée
    /// de la Physique (variante 2.1e) reste seule juge après la frappe. « receveur.Reaction » n'est pas lue.
    /// Ne dépend pas du défenseur : à calculer une fois par passe évaluée, et à garder avec la trajectoire.
    /// </summary>
    public static (double U, double V, double S) Rencontre(ReglagesDeLaLigne r, double pu, double pv, double du, double dv,
        AdversaireDeLaLigne receveur, ref TrajectoireAuSol? trajectoire)
    {
        if (PremierPointATemps(r, pu, pv, du, dv, receveur, ref trajectoire, double.PositiveInfinity) is (double, double, double) w) return w;
        double d = Distance(pu, pv, du, dv);
        double sa = trajectoire!.DistanceDArrivee;
        return (pu + sa * (du - pu) / d, pv + sa * (dv - pv) / d, sa);
    }

    /// <summary>
    /// R126 (chantier 1, pressing sur la passe, 2026-12-20) : la rencontre W du receveur sur une trajectoire DONNÉE, celle du
    /// ballon qui roule déjà (RoulementDuBallon.TrajectoireDepuis), depuis le ballon (bx ; by) dans la direction unitaire
    /// (ex ; ey). Le même parcours que <see cref="Rencontre"/> : le premier point Q_k où la course du receveur, départ
    /// arrêté, sans réaction, sur la distance moins « controle.rayon », tient dans le temps du ballon ; à défaut, l'arrivée.
    /// « K » : le nombre de pas depuis la photo, le k du point Q_k retenu, ou plafond(temps d'arrivée / durée du pas) pour
    /// l'arrivée (à un milliardième près : un temps d'arrivée qui tombe sur une fin de pas ne compte pas un pas de plus).
    /// N'importe quel repère : seules des distances sont lues.
    /// </summary>
    public static (double X, double Y, double S, long K) RencontreSur(ReglagesDeLaLigne r, double bx, double by, double ex, double ey,
        AdversaireDeLaLigne receveur, TrajectoireAuSol trajectoire, double dureeDuPas)
    {
        for (int i = 0; i < trajectoire.Points.Count; i++)
        {
            (double t, double s) = trajectoire.Points[i];
            double qx = bx + s * ex, qy = by + s * ey;
            double x = Distance(receveur.U, receveur.V, qx, qy) - r.ControleRayon;
            if (DureeDeCourse.DepartArrete(x > 0.0 ? x : 0.0, receveur.Acceleration, receveur.VitesseMax) <= t) return (qx, qy, s, i + 1);
        }
        double sa = trajectoire.DistanceDArrivee;
        double pas = trajectoire.TempsDArrivee / dureeDuPas - MargeDuPlafond;
        long k = (long)pas;
        if (k < pas) k++;
        return (bx + sa * ex, by + sa * ey, sa, k < 0 ? 0 : k);
    }

    /// <summary>La marge de calcul du plafond de RencontreSur (un milliardième de pas) : pas une valeur de réglage.</summary>
    public const double MargeDuPlafond = 1e-9;

    /// <summary>
    /// LECTURE D'AVANT LE 2026-12-15 (non-régression seulement, par RetardALaCoupeSurLesQk).
    /// R104, « Pour quel receveur » (correction du 2026-12-14) : le retard à la coupe e_J d'un défenseur, le plus petit,
    /// sur les seuls points de la trajectoire prévue d'abscisse strictement inférieure à « borne » (l'abscisse de la
    /// rencontre du receveur), de son temps d'accès (réaction comprise, comme 2.2f) moins le temps du ballon. Ni
    /// l'arrivée D, ni la clause « à l'arrivée, le receveur » : après la rencontre il n'y a plus rien à couper.
    /// NaN s'il est « dans ses jambes » (lu, comme en 2.2f, sur tout le segment [ballon, D]) ; +∞ s'il n'y a aucun
    /// point avant la rencontre (receveur tout près du passeur : personne n'est candidat).
    /// </summary>
    private static double RetardALaCoupe(ReglagesDeLaLigne r, double pu, double pv, double du, double dv,
        AdversaireDeLaLigne a, ref TrajectoireAuSol? trajectoire, double borne)
    {
        if (Placement.DistanceAuSegment(a.U, a.V, pu, pv, du, dv) <= r.RayonSurpris) return double.NaN;
        double d = Distance(pu, pv, du, dv);
        trajectoire ??= r.Roulement.TrajectoirePrevue(d, r.VitesseArrivee, r.VitesseMax);
        return PlusPetitRetard(r, a, trajectoire.Points, pu, pv, (du - pu) / d, (dv - pv) / d, borne);
    }

    /// <summary>
    /// R104, « Le départ » (correction du 2026-12-14) : le point de coupe C d'un défenseur, le premier des points de la
    /// trajectoire prévue d'abscisse strictement inférieure à « borne » (celle de la rencontre du receveur) où sa durée
    /// de course, départ arrêté, SANS réaction, sur la distance moins « controle.rayon », est au plus le temps du ballon.
    /// Plus de « à défaut » : rien s'il n'y en a aucun (pour un candidat, 0 &lt; e ≤ réaction garantit qu'il y en a un).
    /// Le temps du ballon se compte depuis la frappe : le pas d'avance du défenseur n'est pas compté. « S » : l'abscisse
    /// de C sur la trajectoire (test de sens 10). « a.Reaction » n'est pas lue.
    /// </summary>
    public static (double U, double V, double S)? PointDeCoupe(ReglagesDeLaLigne r, double pu, double pv, double du, double dv,
        AdversaireDeLaLigne a, ref TrajectoireAuSol? trajectoire, double borne) =>
        PremierPointATemps(r, pu, pv, du, dv, a, ref trajectoire, borne);

    /// <summary>
    /// Le premier des deux parcours de la trajectoire prévue (un seul exemplaire, pour la rencontre et le point de
    /// coupe) : le premier point d'abscisse strictement inférieure à « borne » où la course départ arrêté, sans
    /// réaction, sur la distance moins « controle.rayon », tient dans le temps du ballon ; rien s'il n'y en a aucun.
    /// </summary>
    private static (double U, double V, double S)? PremierPointATemps(ReglagesDeLaLigne r, double pu, double pv, double du, double dv,
        AdversaireDeLaLigne a, ref TrajectoireAuSol? trajectoire, double borne)
    {
        double d = Distance(pu, pv, du, dv);
        trajectoire ??= r.Roulement.TrajectoirePrevue(d, r.VitesseArrivee, r.VitesseMax);
        double eu = (du - pu) / d, ev = (dv - pv) / d;
        foreach ((double t, double s) in trajectoire.Points)
        {
            if (!(s < borne)) continue;
            double qu = pu + s * eu, qv = pv + s * ev;
            double x = Distance(a.U, a.V, qu, qv) - r.ControleRayon;
            if (DureeDeCourse.DepartArrete(x > 0.0 ? x : 0.0, a.Acceleration, a.VitesseMax) <= t) return (qu, qv, s);
        }
        return null;
    }

    /// <summary>
    /// Le second parcours (un seul exemplaire, pour 2.2f et pour le retard à la coupe de R104) : le plus petit, sur les
    /// points (points lus, ou Q_k pour la lecture d'avant le 15) d'abscisse strictement inférieure à « borne », du temps
    /// d'accès de J moins le temps du ballon ; +∞ s'il n'y en a aucun. Sans borne (+∞), tous les points.
    /// </summary>
    private static double PlusPetitRetard(ReglagesDeLaLigne r, AdversaireDeLaLigne a, IReadOnlyList<(double Temps, double Distance)> points,
        double pu, double pv, double eu, double ev, double borne)
    {
        double retard = double.PositiveInfinity;
        // R249 (lot 39) : un défenseur dont on connaît la vitesse du moment est lu avec elle ; à l'arrêt (ou règle éteinte : les deux à zéro),
        // le calcul d'avant, au bit près.
        bool lance = a.Vu != 0.0 || a.Vv != 0.0;
        // R252 (lot 40) : les points du ballon à moins de « ZoneDuReceveur » de la rencontre du receveur ne comptent pas pour un défenseur lancé qui y arrive après le ballon.
        double finDeLaLigne = lance && a.ZoneDuReceveur > 0.0 ? borne - a.ZoneDuReceveur : double.PositiveInfinity;
        foreach ((double t, double s) in points)
        {
            // Les points vont dans le sens de la passe : passé la borne, plus aucun ne compte.
            if (!(s < borne)) break;
            double e = lance
                ? RetardAvecElan(r, a, t, pu + s * eu, pv + s * ev)
                : Acces(r, a, Distance(a.U, a.V, pu + s * eu, pv + s * ev)) - t;
            // R252 : dans la zone du receveur, un défenseur qui arrive APRÈS le ballon (e > 0) vient sur le receveur ; seul celui qui y est avant lui le coupe.
            if (s > finDeLaLigne && e > 0.0) continue;
            if (e < retard) retard = e;
        }
        return retard;
    }

    /// <summary>
    /// R249, « l'élan du défenseur » (lot 39) : le retard d'un défenseur déjà lancé sur le point (qu ; qv) que le ballon atteint au temps « t ».
    /// Le comportement reproduit (recherche/tactique/03-passes-coupees-en-route.md, 2.3 : « un défenseur déjà lancé à 5 à 6 m/s couvre
    /// nettement plus » ; 3, point 3 : le passeur compare le temps d'arrivée des défenseurs et celui du ballon) : pendant sa réaction, le
    /// défenseur garde sa vitesse en ligne droite (la Physique lui laisse sa course tant qu'il n'a pas changé de cible) ; la réaction écoulée,
    /// il court vers le point depuis l'endroit où il est arrivé, avec la part de sa vitesse qui va vers le point (le reste est perdu : il doit
    /// tourner), puis accélère jusqu'à sa pointe. Si le ballon passe sur lui pendant sa réaction (à « RayonSurpris »), il le touche à cet
    /// instant : retard nul (R58 lui donne ce contact). Hypothèse, non mesurée côté Physique : sa trajectoire pendant la réaction est une droite.
    /// </summary>
    private static double RetardAvecElan(ReglagesDeLaLigne r, AdversaireDeLaLigne a, double t, double qu, double qv)
    {
        if (t < a.Reaction && Distance(a.U + a.Vu * t, a.V + a.Vv * t, qu, qv) <= r.RayonSurpris) return 0.0;
        double pu = a.U + a.Vu * a.Reaction, pv = a.V + a.Vv * a.Reaction;
        double d = Distance(pu, pv, qu, qv);
        double vers = 0.0;
        if (d > 0.0)
        {
            vers = (a.Vu * (qu - pu) + a.Vv * (qv - pv)) / d;
            if (!(vers > 0.0)) vers = 0.0;
        }
        double x = d - r.ControleRayon;
        return a.Reaction + DureeDeCourse.Lancee(x > 0.0 ? x : 0.0, vers, a.Acceleration, a.VitesseMax) - t;
    }

    /// <summary>R57 : réaction + durée de course départ arrêté sur la distance moins « controle.rayon ».</summary>
    private static double Acces(ReglagesDeLaLigne r, AdversaireDeLaLigne a, double distance)
    {
        double x = distance - r.ControleRayon;
        return a.Reaction + DureeDeCourse.DepartArrete(x > 0.0 ? x : 0.0, a.Acceleration, a.VitesseMax);
    }

    internal static double Distance(double u0, double v0, double u1, double v1) =>
        Maths.Racine((u1 - u0) * (u1 - u0) + (v1 - v0) * (v1 - v0));
}
