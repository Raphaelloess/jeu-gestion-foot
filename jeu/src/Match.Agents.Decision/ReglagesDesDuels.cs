using Jeu.Match.Agents.Etat;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// Les valeurs de réglage que la Décision lit pour les duels au sol, tâche 2.3c : tenter un tacle (R80), retarder avant
/// de tacler (R102), l'option dribble du porteur (R47), le défenseur battu qui revient côté but (R103). Aucune n'est
/// écrite dans le code : elles viennent de donnees/reglages/agents.json, et sont toutes demandées ici, avant l'en-tête.
/// La chance du défenseur (R83) n'a qu'un exemplaire, <see cref="ChanceDuDuelAuSol"/>, dans l'état commun : la Décision
/// l'estime avec la même fonction que la Physique, qui tire (plan technique, détail de 2.3a à 2.3c, point 4).
/// </summary>
public sealed class ReglagesDesDuels
{
    /// <summary>
    /// Les valeurs que la tâche 2.3c commence à lire (celles que personne ne lisait avant elle), dans l'ordre de la
    /// spécification : six des neuf de la ligne 2.3c du plan (les trois autres, « tacle.distance », « dribble.distance »
    /// et « dribble.distance_gagnee », sont lues par la Physique depuis 2.3a), puis les deux valeurs de R102 et R103.
    /// </summary>
    public static readonly IReadOnlyList<string> Nouvelles = new[]
    {
        "tacle.seuil", "tacle.part_agressivite",
        "dribble.angle_devant", "dribble.reussite_base", "dribble.poids_attributs", "dribble.bonus_role",
        "retard.distance_couverture", "retour.marge",
    };

    /// <summary>Tous les noms demandés : les nouvelles, puis celles que la Physique lit aussi (portées de R81, délai de R84), puis la formule de R83.</summary>
    public static readonly IReadOnlyList<string> Lus = Nouvelles.Concat(new[]
    {
        "tacle.distance", "dribble.distance", "dribble.distance_gagnee", "duel_sol.delai",
    }).Concat(ChanceDuDuelAuSol.ReglagesLus).ToArray();

    public double TacleDistance { get; }
    public double TacleSeuil { get; }
    public double TaclePartAgressivite { get; }
    public double DribbleDistance { get; }
    public double DribbleAngleDevant { get; }
    public double DribbleDistanceGagnee { get; }
    public double DribbleReussiteBase { get; }
    public double DribblePoidsAttributs { get; }
    public double DribbleBonusRole { get; }
    public long DelaiDuel { get; }

    /// <summary>R82 (lues par R212, lot 16) : la chance de faute d'un tacle ; la Physique les lit aussi.</summary>
    public double FauteBase { get; }
    public double FautePartDos { get; }
    public double FauteMin { get; }
    public double FauteMax { get; }
    public double DistanceCouverture { get; }
    public double MargeDeRetour { get; }

    /// <summary>R83 : la chance du défenseur, la même fonction que celle de la Physique (Match.Agents.Etat).</summary>
    public ChanceDuDuelAuSol Chance { get; }

    public ReglagesDesDuels(LecteurDeReglages r)
    {
        TacleSeuil = r.Demander("tacle.seuil");
        TaclePartAgressivite = r.Demander("tacle.part_agressivite");
        DribbleAngleDevant = r.Demander("dribble.angle_devant");
        if (!(DribbleAngleDevant >= 0.0 && DribbleAngleDevant <= 180.0))
            throw LecteurDeReglages.MauvaisReglage("dribble.angle_devant", "un angle en degrés de 0 à 180 : jusqu'à cet angle, un adversaire est « devant » le porteur (R47)");
        DribbleReussiteBase = r.Demander("dribble.reussite_base");
        DribblePoidsAttributs = r.Demander("dribble.poids_attributs");
        DribbleBonusRole = r.Demander("dribble.bonus_role");
        foreach ((string nom, double v) in new[] { ("tacle.seuil", TacleSeuil), ("tacle.part_agressivite", TaclePartAgressivite), ("dribble.reussite_base", DribbleReussiteBase), ("dribble.poids_attributs", DribblePoidsAttributs), ("dribble.bonus_role", DribbleBonusRole) })
            if (!double.IsFinite(v)) throw LecteurDeReglages.MauvaisReglage(nom, "un nombre (R47, R80)");
        DistanceCouverture = PositifOuNul(r, "retard.distance_couverture");
        MargeDeRetour = PositifOuNul(r, "retour.marge");
        // Lues aussi par la Physique, qui les contrôle (R81, R84) : un seul message, le sien.
        TacleDistance = r.Demander("tacle.distance");
        DribbleDistance = r.Demander("dribble.distance");
        DribbleDistanceGagnee = r.Demander("dribble.distance_gagnee");
        DelaiDuel = (long)r.Demander("duel_sol.delai");
        FauteBase = r.Demander("faute.base");
        FautePartDos = r.Demander("faute.part_dos");
        FauteMin = r.Demander("faute.min");
        FauteMax = r.Demander("faute.max");
        Chance = new ChanceDuDuelAuSol(r);
    }

    private static double PositifOuNul(LecteurDeReglages r, string nom)
    {
        double v = r.Demander(nom);
        if (!(v >= 0.0)) throw LecteurDeReglages.MauvaisReglage(nom, "une distance en mètres, positive ou nulle");
        return v;
    }
}
