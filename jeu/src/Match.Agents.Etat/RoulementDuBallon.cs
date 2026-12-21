using Jeu.Noyau;

namespace Jeu.Match.Agents.Etat;

/// <summary>
/// R12 et R52 : le ballon qui roule, pas par pas, et la vitesse de frappe d'une passe au sol. Un seul exemplaire,
/// ici, parce que deux modules en ont besoin et qu'aucun n'a le droit d'appeler l'autre (comme DureeDeCourse et
/// TempsDeReaction) : la Physique (le pas joué, la frappe de R52, la trajectoire prévue de R57, le renvoi de R94) et,
/// depuis la tâche 2.2f, la Décision (la trajectoire prévue par le passeur, « La ligne lue au temps », sous R38).
/// Le calcul suit specs/moteur-de-match/calculs/ballon.py et passeur_ligne.py ligne à ligne : même ordre des
/// opérations, donc mêmes nombres. Les valeurs viennent du fichier de réglage, par ceux qui construisent cet objet.
/// </summary>
public sealed class RoulementDuBallon
{
    /// <summary>Ce qui évite qu'un arrondi de la machine laisse au ballon un « presque zéro » de vitesse (même valeur que la Physique).</summary>
    public const double MargeDeCalcul = 1e-9;

    /// <summary>Une borne de sécurité : aucune passe ne roule si longtemps (le ballon s'arrête bien avant, R12).</summary>
    public const int PasPrevusMax = 10000;

    private readonly double _base, _parVitesse, _air, _dureeDuPas;

    /// <summary>« ballon.roulement_base », « ballon.roulement_par_vitesse », « ballon.air » ; la durée d'un pas en secondes.</summary>
    public RoulementDuBallon(double roulementBase, double roulementParVitesse, double air, double dureeDuPas)
    {
        _base = roulementBase;
        _parVitesse = roulementParVitesse;
        _air = air;
        _dureeDuPas = dureeDuPas;
    }

    /// <summary>R12 : le ralentissement d'un ballon qui roule à la vitesse « w » : part fixe + part par m/s + air × w².</summary>
    public double Ralentissement(double w) => _base + _parVitesse * w + _air * w * w;

    /// <summary>
    /// R12, un pas (ou un reste de pas) de roulement : le ralentissement est calculé une seule fois, avec la vitesse
    /// du début ; au dernier pas le ballon parcourt w² / (2 × r) et s'arrête.
    /// </summary>
    public (double Distance, double Apres, double Ralentissement) PasDeRoulement(double w, double duree)
    {
        double r = Ralentissement(w);
        double baisse = r * duree;
        if (baisse >= w * (1.0 - MargeDeCalcul)) return (w * w / (2.0 * r), 0.0, r);
        double apres = w - baisse;
        return (duree * (w + apres) / 2.0, apres, r);
    }

    /// <summary>
    /// R52, « vitesse à d pour un départ w0 » : on rejoue les pas de R12 jusqu'à celui où le ballon atteint la
    /// distance « d », et on lit sa vitesse en ce point ; 0 s'il s'arrête avant. Il n'y a plus de formule d'ensemble (R12).
    /// </summary>
    public double VitesseALaDistance(double d, double w0)
    {
        double cumul = 0.0, w = w0;
        for (int k = 0; k < PasPrevusMax; k++)
        {
            if (w <= 0.0) return 0.0;
            (double distance, double apres, double r) = PasDeRoulement(w, _dureeDuPas);
            if (cumul + distance >= d) return Maths.Racine(PlusGrand(0.0, w * w - 2.0 * r * (d - cumul)));
            cumul += distance;
            w = apres;
        }
        return 0.0;
    }

    /// <summary>
    /// R52 : la vitesse de frappe d'une passe au sol de « d » mètres, sans erreur : juste assez fort pour arriver à
    /// « arrivee » (passe.vitesse_arrivee), sans dépasser « max » (passe.vitesse_max). Recherche par moitiés, trente
    /// tours exactement (le même calcul sur toute machine), aucun tirage.
    /// </summary>
    public double VitesseDeFrappe(double d, double arrivee, double max)
    {
        if (arrivee >= max) return max;
        if (VitesseALaDistance(d, max) <= arrivee) return max;
        double bas = arrivee, haut = max;
        for (int tour = 0; tour < 30; tour++)
        {
            double milieu = (bas + haut) / 2.0;
            if (VitesseALaDistance(d, milieu) < arrivee) bas = milieu;
            else haut = milieu;
        }
        return haut;
    }

    /// <summary>
    /// Sous R38, « La ligne lue au temps » (tâche 2.2f) : la trajectoire prévue d'une passe au sol sans erreur de
    /// « d » mètres. « Points » : la distance parcourue à la fin de chaque pas k (temps k × durée du pas), tant que
    /// le ballon n'a pas atteint « d » ; puis l'arrivée : « d », au temps où le ballon l'atteint (formule « à
    /// l'intérieur d'un pas » de R12). S'il s'arrête avant, l'arrivée est le point d'arrêt, au pas de l'arrêt (et ce
    /// point n'est pas répété dans « Points »). Aucun point après l'arrivée : par R58, le receveur touche le premier.
    /// </summary>
    public TrajectoireAuSol TrajectoirePrevue(double d, double arrivee, double max) =>
        TrajectoireDepuis(d, VitesseDeFrappe(d, arrivee, max));

    /// <summary>
    /// R126 (chantier 1, pressing sur la passe, 2026-12-20) : la même trajectoire, pour un ballon qui roule DÉJÀ à « w0 »
    /// (sa vitesse dans la photo) au lieu de la vitesse de frappe de R52 : la boucle de TrajectoirePrevue, au bit près, w0
    /// donné. « d » : la distance qui reste jusqu'au point visé ; infinie, le ballon est suivi jusqu'à son arrêt. Un ballon
    /// arrêté (w0 ≤ 0) n'a aucun point : son arrivée est là où il est, à la fin du premier pas.
    /// </summary>
    public TrajectoireAuSol TrajectoireDepuis(double d, double w0)
    {
        var points = new List<(double Temps, double Distance)>();
        double cumul = 0.0, w = w0, t = 0.0;
        for (int k = 0; k < PasPrevusMax; k++)
        {
            (double distance, double apres, double r) = PasDeRoulement(w, _dureeDuPas);
            if (cumul + distance >= d)
            {
                double v = Maths.Racine(PlusGrand(0.0, w * w - 2.0 * r * (d - cumul)));
                return new TrajectoireAuSol(w0, points, t + (w - v) / r, d);
            }
            cumul += distance;
            w = apres;
            t += _dureeDuPas;
            if (w <= 0.0) return new TrajectoireAuSol(w0, points, t, cumul);
            points.Add((t, cumul));
        }
        return new TrajectoireAuSol(w0, points, t, cumul);
    }

    /// <summary>
    /// Sous R38, « Correction du tour 2 » (2026-12-15) : les POINTS LUS d'une passe au sol sans erreur de « d » mètres,
    /// frappée à « w0 » (la vitesse de départ de TrajectoirePrevue). Dans le pas k, aux temps t_(k−1) + τ, τ = j × durée
    /// du pas / « parPas » (j = 1 à « parPas »), à la distance w × τ − a × τ² / 2 de Q_(k−1), w étant la vitesse au début du
    /// pas et a son ralentissement de R12 (le mouvement de la formule « à l'intérieur d'un pas ») ; le dernier point du pas
    /// est Q_k, tel que TrajectoirePrevue le calcule. Si le ballon s'arrête dans le pas, les points s'arrêtent au point
    /// d'arrêt. Seuls les points d'abscisse strictement inférieure à « d » sont rendus. « parPas » = 1 : les seuls Q_k.
    /// Le calcul suit specs/moteur-de-match/calculs/passeur_ligne.py (points_lus) ligne à ligne.
    /// </summary>
    public IReadOnlyList<(double Temps, double Distance)> PointsLus(double d, double w0, int parPas)
    {
        var points = new List<(double Temps, double Distance)>();
        double cumul = 0.0, w = w0, t0 = 0.0;
        for (int k = 0; k < PasPrevusMax; k++)
        {
            double a = Ralentissement(w);
            (double distance, double apres, _) = PasDeRoulement(w, _dureeDuPas);
            // Le ballon s'arrête dans ce pas (même test que PasDeRoulement) : au temps w / a depuis le début du pas.
            double arret = a * _dureeDuPas >= w * (1.0 - MargeDeCalcul) ? w / a : double.PositiveInfinity;
            for (int j = 1; j <= parPas; j++)
            {
                double tau = j * _dureeDuPas / parPas, s;
                bool fin = false;
                if (tau >= arret)
                {
                    tau = arret;
                    s = cumul + distance;
                    fin = true;
                }
                else if (j == parPas) s = cumul + distance;
                else s = cumul + w * tau - a * tau * tau / 2.0;
                if (s >= d) return points;
                points.Add((t0 + tau, s));
                if (fin) return points;
            }
            cumul += distance;
            w = apres;
            t0 += _dureeDuPas;
            if (w <= 0.0) return points;
        }
        return points;
    }

    private static double PlusGrand(double a, double b) => a > b ? a : b;
}

/// <summary>
/// La trajectoire prévue d'une passe au sol (tâche 2.2f) : sa vitesse de départ, les points de fin de pas
/// (temps en secondes depuis la frappe, distance parcourue en mètres), puis l'arrivée.
/// </summary>
public sealed record TrajectoireAuSol(double VitesseDeDepart, IReadOnlyList<(double Temps, double Distance)> Points, double TempsDArrivee, double DistanceDArrivee);
