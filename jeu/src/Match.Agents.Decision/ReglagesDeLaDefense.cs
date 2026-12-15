using Jeu.Match.Agents.Etat;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// Les valeurs de réglage que lit le défenseur désigné (R75, R76), tâche 2.2a2. Aucune n'est écrite dans
/// le code : elles viennent de donnees/reglages/agents.json, et sont toutes demandées ici, avant l'en-tête.
/// Treize valeurs « defense.* » commencent à être lues ; les six autres (course de R7 et temps d'accès de
/// R57) l'étaient déjà par la Physique. Tâche 2.2b : quatre de plus, celles du marquage (R78) et de la
/// couverture (R79). R115, retouche du tour 2 (2026-12-15) : trois de plus, celles de R8 que rejoue la copie lancée
/// (part_demarrage, part_freinage, vitesse_arret_net), déjà lues par la Physique.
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

    /// <summary>Les quatre valeurs que la tâche 2.2b commence à lire : le marquage (R78) et la couverture (R79).</summary>
    public static readonly IReadOnlyList<string> NouvellesDe2_2b = new[]
    {
        "marquage.rayon", "marquage.distance", "marquage.part_base", "defense.part_couverture",
    };

    /// <summary>Tous les noms demandés : les treize, les quatre de 2.2b, puis ce que demande le temps d'accès au porteur (R7, R57).</summary>
    public static readonly IReadOnlyList<string> Lus = Nouvelles.Concat(NouvellesDe2_2b).Concat(new[]
    {
        "deplacement.vitesse_plancher", "deplacement.vitesse_etendue", "deplacement.acceleration_plancher",
        "deplacement.acceleration_etendue", "controle.rayon", "anticipation.reaction_moyenne", "anticipation.reaction_ecart",
        // R115, retouche du tour 2 (2026-12-15) : la copie lancée qui se pose sur le point (R8, freinage compris).
        "deplacement.part_demarrage", "deplacement.part_freinage", "deplacement.vitesse_arret_net",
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
    public double MarquageRayon { get; }
    public double MarquageDistance { get; }
    public double MarquagePartBase { get; }
    public double PartCouverture { get; }
    public double VitessePlancher { get; }
    public double VitesseEtendue { get; }
    public double AccelerationPlancher { get; }
    public double AccelerationEtendue { get; }
    public double ControleRayon { get; }
    public double ReactionMoyenne { get; }
    public double ReactionEcart { get; }
    public double PartDemarrage { get; }
    public double PartFreinage { get; }
    public double VitesseArretNet { get; }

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
        MarquageRayon = PositifOuNul(r, "marquage.rayon");
        MarquageDistance = PositifOuNul(r, "marquage.distance");
        MarquagePartBase = r.Demander("marquage.part_base");
        PartCouverture = r.Demander("defense.part_couverture");
        // Les quatre de R7 et « controle.rayon » sont contrôlées par la Physique, qui les lit aussi : un seul message, le sien.
        VitessePlancher = r.Demander("deplacement.vitesse_plancher");
        VitesseEtendue = r.Demander("deplacement.vitesse_etendue");
        AccelerationPlancher = r.Demander("deplacement.acceleration_plancher");
        AccelerationEtendue = r.Demander("deplacement.acceleration_etendue");
        ControleRayon = r.Demander("controle.rayon");
        ReactionMoyenne = r.Demander("anticipation.reaction_moyenne");
        ReactionEcart = r.Demander("anticipation.reaction_ecart");
        // Les plages de la réaction : le même contrôle que la Physique, fait par TempsDeReaction (retouche (b) du CTO sur 2.2e).
        if (TempsDeReaction.PlageRefusee(ReactionMoyenne, ReactionEcart) is (string nom, _, string attendu))
            throw LecteurDeReglages.MauvaisReglage(nom, attendu);
        // R115, retouche du tour 2 : les trois valeurs de R8 que la copie lancée rejoue (CopieQuiSePose). Contrôlées par la
        // Physique, qui les lit aussi : un seul message, le sien.
        PartDemarrage = r.Demander("deplacement.part_demarrage");
        PartFreinage = r.Demander("deplacement.part_freinage");
        VitesseArretNet = r.Demander("deplacement.vitesse_arret_net");
    }

    private static double PositifOuNul(LecteurDeReglages r, string nom)
    {
        double v = r.Demander(nom);
        if (!(v >= 0.0)) throw LecteurDeReglages.MauvaisReglage(nom, "une distance en mètres, positive ou nulle");
        return v;
    }
}
