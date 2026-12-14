using Jeu.Match.Agents.Etat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// Ce que le passeur sait d'un adversaire pour juger une ligne de passe (tâche 2.2f) : sa position dans le repère de
/// l'équipe du passeur (u ; v), sa réaction en secondes (R57, TempsDeReaction) et sa course (R7, ou R68 et R73 pour le
/// gardien provisoire). Ni sa vitesse du moment ni son intention : il part arrêté, comme dans l'estimation de R57.
/// </summary>
public sealed record AdversaireDeLaLigne(double U, double V, double Reaction, double Acceleration, double VitesseMax);

/// <summary>Les valeurs de réglage que lit la ligne lue au temps (tâche 2.2f). Un test peut en changer une sans toucher au fichier.</summary>
public sealed record ReglagesDeLaLigne(RoulementDuBallon Roulement, double VitesseArrivee, double VitesseMax, double Marge,
    double ControleRayon, double RayonSurpris);

/// <summary>
/// R37, f lue au temps (spécification, sous R38, « La ligne lue au temps (tâche 2.2f) »). Comportement réel reproduit :
/// un passeur choisit une ligne qu'aucun défenseur ne peut atteindre à temps, ou il renonce ; pour chaque ligne, il
/// compare le temps d'arrivée des défenseurs (réaction + course) au temps du ballon, avec une marge
/// (recherche/tactique/03-passes-coupees-en-route.md, repère 3, « probable » ; la marge, elle, est sans source, point 45).
///
/// La fermeture f d'une passe au sol vers D est le plus grand, sur tous les adversaires (gardien compris, R72), de f_J :
/// - « dans ses jambes » : J à au plus « controle.rayon_surpris » du segment [ballon, D] : f_J = 1 (R58 lui donne ce contact) ;
/// - sinon f_J = borner01(1 − e_J / « passe.marge_ligne »), e_J étant son retard : le plus petit, sur les points de la
///   trajectoire prévue (fin de chaque pas, puis l'arrivée), de son temps d'accès moins le temps du ballon. À l'arrivée
///   seulement, la distance est la plus petite de sa distance à D et de sa distance au partenaire visé (le marqueur qui
///   suit le receveur se voit près de lui).
/// Elle n'est qu'une estimation qui sert à choisir (R36) : seule la Physique décide de ce qui arrive au ballon.
/// </summary>
public static class LaLigneDePasse
{
    /// <summary>
    /// f d'une passe au sol du porteur vers D ; « receveur » : la position du partenaire visé sur la photo. Toutes
    /// les positions dans le même repère. La trajectoire n'est calculée qu'une fois pour tous les adversaires.
    /// </summary>
    public static double Fermeture(ReglagesDeLaLigne r, double pu, double pv, double du, double dv, double ru, double rv,
        IEnumerable<AdversaireDeLaLigne> adversaires)
    {
        TrajectoireAuSol? trajectoire = null;
        double f = 0.0;
        foreach (AdversaireDeLaLigne a in adversaires)
        {
            double fj = FermetureDUnAdversaire(r, pu, pv, du, dv, ru, rv, a, ref trajectoire).F;
            if (fj > f) f = fj;
        }
        return f;
    }

    /// <summary>
    /// f_J d'un seul adversaire, et son retard e_J en secondes (NaN s'il est « dans ses jambes », où le retard ne se
    /// calcule pas). Pour les tests et pour expliquer un choix.
    /// </summary>
    public static (double F, double Retard) FermetureDUnAdversaire(ReglagesDeLaLigne r, double pu, double pv, double du, double dv,
        double ru, double rv, AdversaireDeLaLigne a)
    {
        TrajectoireAuSol? trajectoire = null;
        return FermetureDUnAdversaire(r, pu, pv, du, dv, ru, rv, a, ref trajectoire);
    }

    /// <summary>
    /// Le même calcul, la trajectoire prévue gardée d'un appel à l'autre (« trajectoire » : rien au premier appel pour
    /// cette passe). La Décision du porteur s'en sert ; R104 (tâche 2.2i, corrigée le 2026-12-14) partage la même
    /// trajectoire et le même parcours de ses points, mais prend le retard À LA COUPE (<see cref="RetardALaCoupe"/>).
    /// </summary>
    public static (double F, double Retard) FermetureDUnAdversaire(ReglagesDeLaLigne r, double pu, double pv, double du, double dv,
        double ru, double rv, AdversaireDeLaLigne a, ref TrajectoireAuSol? trajectoire)
    {
        // Dans ses jambes : le ballon passerait sur lui pendant sa réaction, et R58 lui donne ce contact.
        if (Placement.DistanceAuSegment(a.U, a.V, pu, pv, du, dv) <= r.RayonSurpris) return (1.0, double.NaN);

        double d = Distance(pu, pv, du, dv);
        trajectoire ??= r.Roulement.TrajectoirePrevue(d, r.VitesseArrivee, r.VitesseMax);
        double eu = (du - pu) / d, ev = (dv - pv) / d;
        // Sans borne : tous les points, 2.2f telle qu'elle est (même empreinte).
        double retard = PlusPetitRetard(r, a, trajectoire, pu, pv, eu, ev, double.PositiveInfinity);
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
    /// R104, « Pour quel receveur » (correction du 2026-12-14) : le retard à la coupe e_J d'un défenseur, le plus petit,
    /// sur les seuls points de la trajectoire prévue d'abscisse strictement inférieure à « borne » (l'abscisse de la
    /// rencontre du receveur), de son temps d'accès (réaction comprise, comme 2.2f) moins le temps du ballon. Ni
    /// l'arrivée D, ni la clause « à l'arrivée, le receveur » : après la rencontre il n'y a plus rien à couper.
    /// NaN s'il est « dans ses jambes » (lu, comme en 2.2f, sur tout le segment [ballon, D]) ; +∞ s'il n'y a aucun
    /// point avant la rencontre (receveur tout près du passeur : personne n'est candidat).
    /// </summary>
    public static double RetardALaCoupe(ReglagesDeLaLigne r, double pu, double pv, double du, double dv,
        AdversaireDeLaLigne a, ref TrajectoireAuSol? trajectoire, double borne)
    {
        if (Placement.DistanceAuSegment(a.U, a.V, pu, pv, du, dv) <= r.RayonSurpris) return double.NaN;
        double d = Distance(pu, pv, du, dv);
        trajectoire ??= r.Roulement.TrajectoirePrevue(d, r.VitesseArrivee, r.VitesseMax);
        return PlusPetitRetard(r, a, trajectoire, pu, pv, (du - pu) / d, (dv - pv) / d, borne);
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
    /// points d'abscisse strictement inférieure à « borne », du temps d'accès de J moins le temps du ballon ; +∞ s'il n'y
    /// en a aucun. Sans borne (+∞), tous les points : 2.2f inchangée.
    /// </summary>
    private static double PlusPetitRetard(ReglagesDeLaLigne r, AdversaireDeLaLigne a, TrajectoireAuSol trajectoire,
        double pu, double pv, double eu, double ev, double borne)
    {
        double retard = double.PositiveInfinity;
        foreach ((double t, double s) in trajectoire.Points)
        {
            if (!(s < borne)) continue;
            double e = Acces(r, a, Distance(a.U, a.V, pu + s * eu, pv + s * ev)) - t;
            if (e < retard) retard = e;
        }
        return retard;
    }

    /// <summary>R57 : réaction + durée de course départ arrêté sur la distance moins « controle.rayon ».</summary>
    private static double Acces(ReglagesDeLaLigne r, AdversaireDeLaLigne a, double distance)
    {
        double x = distance - r.ControleRayon;
        return a.Reaction + DureeDeCourse.DepartArrete(x > 0.0 ? x : 0.0, a.Acceleration, a.VitesseMax);
    }

    private static double Distance(double u0, double v0, double u1, double v1) =>
        Maths.Racine((u1 - u0) * (u1 - u0) + (v1 - v0) * (v1 - v0));
}
