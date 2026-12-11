using Jeu.Match.Agents.Etat;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// Les valeurs de réglage que lit le défenseur désigné (R75, R76), tâche 2.2a2. Aucune n'est écrite dans
/// le code : elles viennent de donnees/reglages/agents.json, et sont toutes demandées ici, avant l'en-tête.
/// Treize valeurs « defense.* » commencent à être lues ; les six autres (course de R7 et temps d'accès de
/// R57) l'étaient déjà par la Physique.
/// </summary>
public sealed class ReglagesDeLaDefense
{
    /// <summary>Les treize valeurs « defense.* » que la tâche 2.2a2 commence à lire, dans l'ordre de la spécification.</summary>
    public static readonly IReadOnlyList<string> Nouvelles = new[]
    {
        "defense.rayon_sortie", "defense.part_sortie", "defense.periode", "defense.cadrer_base", "defense.cadrer_danger",
        "defense.distance_cadrage", "defense.couper_base", "defense.couper_valeur", "defense.portee_coupe",
        "defense.presser_base", "defense.presser_curseur", "defense.presser_par_metre", "defense.presser_ballon_libre",
    };

    /// <summary>Tous les noms demandés : les treize, puis ce que demande le temps d'accès au porteur (R7, R57).</summary>
    public static readonly IReadOnlyList<string> Lus = Nouvelles.Concat(new[]
    {
        "deplacement.vitesse_plancher", "deplacement.vitesse_etendue", "deplacement.acceleration_plancher",
        "deplacement.acceleration_etendue", "controle.rayon", "anticipation.reaction_max",
    }).ToArray();

    public double RayonSortie { get; }
    public double PartSortie { get; }
    public long Periode { get; }
    public double CadrerBase { get; }
    public double CadrerDanger { get; }
    public double DistanceCadrage { get; }
    public double CouperBase { get; }
    public double CouperValeur { get; }
    public double PorteeCoupe { get; }
    public double PresserBase { get; }
    public double PresserCurseur { get; }
    public double PresserParMetre { get; }
    public double PresserBallonLibre { get; }
    public double VitessePlancher { get; }
    public double VitesseEtendue { get; }
    public double AccelerationPlancher { get; }
    public double AccelerationEtendue { get; }
    public double ControleRayon { get; }
    public double ReactionMax { get; }

    public ReglagesDeLaDefense(LecteurDeReglages r)
    {
        RayonSortie = PositifOuNul(r, "defense.rayon_sortie");
        PartSortie = r.Demander("defense.part_sortie");
        double periode = r.Demander("defense.periode");
        if (!(periode >= 1 && periode <= 1000000000.0 && periode == (long)periode))
            throw LecteurDeReglages.MauvaisReglage("defense.periode", "un nombre entier de pas, au moins 1 (l'intervalle entre deux désignations du défenseur)");
        Periode = (long)periode;
        CadrerBase = r.Demander("defense.cadrer_base");
        CadrerDanger = r.Demander("defense.cadrer_danger");
        DistanceCadrage = PositifOuNul(r, "defense.distance_cadrage");
        CouperBase = r.Demander("defense.couper_base");
        CouperValeur = r.Demander("defense.couper_valeur");
        PorteeCoupe = PositifOuNul(r, "defense.portee_coupe");
        PresserBase = r.Demander("defense.presser_base");
        PresserCurseur = r.Demander("defense.presser_curseur");
        PresserParMetre = r.Demander("defense.presser_par_metre");
        PresserBallonLibre = r.Demander("defense.presser_ballon_libre");
        // Déjà contrôlées par la Physique, qui les lit aussi : un seul message, le sien.
        VitessePlancher = r.Demander("deplacement.vitesse_plancher");
        VitesseEtendue = r.Demander("deplacement.vitesse_etendue");
        AccelerationPlancher = r.Demander("deplacement.acceleration_plancher");
        AccelerationEtendue = r.Demander("deplacement.acceleration_etendue");
        ControleRayon = r.Demander("controle.rayon");
        ReactionMax = r.Demander("anticipation.reaction_max");
    }

    private static double PositifOuNul(LecteurDeReglages r, string nom)
    {
        double v = r.Demander(nom);
        if (!(v >= 0.0)) throw LecteurDeReglages.MauvaisReglage(nom, "une distance en mètres, positive ou nulle");
        return v;
    }
}
