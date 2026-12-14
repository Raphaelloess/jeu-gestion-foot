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
    /// cette passe). R104 (tâche 2.2i) s'en sert : le défenseur qui lit une passe prend SON retard exactement comme le
    /// porteur le calcule, un seul exemplaire de la formule.
    /// </summary>
    public static (double F, double Retard) FermetureDUnAdversaire(ReglagesDeLaLigne r, double pu, double pv, double du, double dv,
        double ru, double rv, AdversaireDeLaLigne a, ref TrajectoireAuSol? trajectoire)
    {
        // Dans ses jambes : le ballon passerait sur lui pendant sa réaction, et R58 lui donne ce contact.
        if (Placement.DistanceAuSegment(a.U, a.V, pu, pv, du, dv) <= r.RayonSurpris) return (1.0, double.NaN);

        double d = Distance(pu, pv, du, dv);
        trajectoire ??= r.Roulement.TrajectoirePrevue(d, r.VitesseArrivee, r.VitesseMax);
        double eu = (du - pu) / d, ev = (dv - pv) / d;
        double retard = double.PositiveInfinity;
        foreach ((double t, double s) in trajectoire.Points)
        {
            double e = Acces(r, a, Distance(a.U, a.V, pu + s * eu, pv + s * ev)) - t;
            if (e < retard) retard = e;
        }
        // L'arrivée : D, ou le point d'arrêt si le ballon s'arrête avant ; le marqueur du receveur compte comme proche de D.
        double sa = trajectoire.DistanceDArrivee;
        double aArrivee = Distance(a.U, a.V, pu + sa * eu, pv + sa * ev);
        double aReceveur = Distance(a.U, a.V, ru, rv);
        double eArrivee = Acces(r, a, aArrivee < aReceveur ? aArrivee : aReceveur) - trajectoire.TempsDArrivee;
        if (eArrivee < retard) retard = eArrivee;
        return (Maths.Borner(1.0 - retard / r.Marge, 0.0, 1.0), retard);
    }

    /// <summary>
    /// R104, « le départ » : le point de coupe d'un défenseur sur la passe au sol prévue du porteur (pu ; pv) vers D.
    /// Le premier point de la trajectoire prévue (fin de chaque pas) où sa durée de course, départ arrêté, SANS réaction,
    /// sur la distance moins « controle.rayon », est au plus le temps du ballon ; à défaut, l'arrivée (D, ou le point
    /// d'arrêt du ballon). Le temps du ballon se compte depuis la frappe : le pas d'avance du défenseur n'est pas compté
    /// (précision de lecture de R104). « a.Reaction » n'est pas lue.
    /// </summary>
    public static (double U, double V) PointDeCoupe(ReglagesDeLaLigne r, double pu, double pv, double du, double dv,
        AdversaireDeLaLigne a, ref TrajectoireAuSol? trajectoire)
    {
        double d = Distance(pu, pv, du, dv);
        trajectoire ??= r.Roulement.TrajectoirePrevue(d, r.VitesseArrivee, r.VitesseMax);
        double eu = (du - pu) / d, ev = (dv - pv) / d;
        foreach ((double t, double s) in trajectoire.Points)
        {
            double qu = pu + s * eu, qv = pv + s * ev;
            double x = Distance(a.U, a.V, qu, qv) - r.ControleRayon;
            if (DureeDeCourse.DepartArrete(x > 0.0 ? x : 0.0, a.Acceleration, a.VitesseMax) <= t) return (qu, qv);
        }
        double sa = trajectoire.DistanceDArrivee;
        return (pu + sa * eu, pv + sa * ev);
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
