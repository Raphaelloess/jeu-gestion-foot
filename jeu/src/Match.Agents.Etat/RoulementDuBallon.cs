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
    public TrajectoireAuSol TrajectoirePrevue(double d, double arrivee, double max)
    {
        double w0 = VitesseDeFrappe(d, arrivee, max);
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

    private static double PlusGrand(double a, double b) => a > b ? a : b;
}

/// <summary>
/// La trajectoire prévue d'une passe au sol (tâche 2.2f) : sa vitesse de départ, les points de fin de pas
/// (temps en secondes depuis la frappe, distance parcourue en mètres), puis l'arrivée.
/// </summary>
public sealed record TrajectoireAuSol(double VitesseDeDepart, IReadOnlyList<(double Temps, double Distance)> Points, double TempsDArrivee, double DistanceDArrivee);
