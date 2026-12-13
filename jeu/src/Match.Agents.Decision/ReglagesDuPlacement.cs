using Jeu.Match.Agents.Etat;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// Les valeurs de réglage que lit le placement (tâche 1.3). Aucune n'est écrite dans le code : elles
/// viennent de donnees/reglages/agents.json, et sont toutes demandées ici, avant l'en-tête du journal.
/// </summary>
public sealed class ReglagesDuPlacement
{
    /// <summary>Les noms demandés, dans l'ordre de la spécification.</summary>
    public static readonly IReadOnlyList<string> Lus = new[]
    {
        "phase.limite_relance", "phase.hysteresis", "ligne.tolerance", "bloc.decalage_hauteur", "bloc.decalage_ligne",
        "bloc.part_compacite", "progression.part_largeur", "placement.marge_hors_jeu", "placement.rayon_liberte_max",
        "placement.gain_min_demarquage", "placement.allure_base", "placement.allure_min", "placement.part_replacement",
        "placement.distance_sprint", "passe.couloir_ouvert",
    };

    public double LimiteRelance { get; }
    public double Hysteresis { get; }
    public double ToleranceDeLigne { get; }
    public double DecalageHauteur { get; }
    public double DecalageLigne { get; }
    public double PartCompacite { get; }
    public double PartLargeur { get; }
    public double MargeHorsJeu { get; }
    public double RayonLiberteMax { get; }
    public double GainMinDemarquage { get; }
    public double AllureBase { get; }
    public double AllureMin { get; }
    public double PartReplacement { get; }
    public double DistanceSprint { get; }
    public double CouloirOuvert { get; }

    public ReglagesDuPlacement(LecteurDeReglages r)
    {
        LimiteRelance = r.Demander("phase.limite_relance");
        Hysteresis = r.Demander("phase.hysteresis");
        ToleranceDeLigne = r.Demander("ligne.tolerance");
        DecalageHauteur = r.Demander("bloc.decalage_hauteur");
        DecalageLigne = r.Demander("bloc.decalage_ligne");
        PartCompacite = r.Demander("bloc.part_compacite");
        PartLargeur = r.Demander("progression.part_largeur");
        MargeHorsJeu = r.Demander("placement.marge_hors_jeu");
        RayonLiberteMax = r.Demander("placement.rayon_liberte_max");
        GainMinDemarquage = r.Demander("placement.gain_min_demarquage");
        AllureBase = r.Demander("placement.allure_base");
        AllureMin = r.Demander("placement.allure_min");
        PartReplacement = r.Demander("placement.part_replacement");
        DistanceSprint = r.Demander("placement.distance_sprint");
        // R27 : l'ouverture d'un point se mesure jusqu'à cette distance. À zéro ou moins, tous les points auraient la même
        // ouverture et aucun joueur ne se démarquerait plus, sans que rien ne le dise (retouche (c) du CTO sur la tâche 2.2f :
        // le contrôle « strictement positif » était parti avec la lecture de R37).
        CouloirOuvert = r.Demander("passe.couloir_ouvert");
        if (!(CouloirOuvert > 0.0))
            throw LecteurDeReglages.MauvaisReglage("passe.couloir_ouvert", "un nombre de mètres plus grand que zéro : c'est la distance d'un adversaire à la ligne au-delà de laquelle un joueur se sait démarqué (R27)");
    }
}
