namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Chantier 4 de l'audit du 2026-12-20, « la défense collective » (R149 à R157 ; spécification
/// specs/moteur-de-match/07-chantier-4-defense-collective.md) : les neuf interrupteurs, un par règle, hors du fichier de
/// réglages. Tous faux dans le jeu : le moteur redonne alors les empreintes d'avant le chantier, au bit près. Le moteur
/// (MoteurAgents) les règle et les donne tels quels à la Décision (R149 à R154, R156, R157) et à la Physique (R155).
/// Sans effet seules : R156 (sans R141, chantier 3) et R157 (sans R136, chantier 2).
/// </summary>
public sealed record InterrupteursDeLaDefenseCollective(
    bool MenaceSansBallon = false, bool BlocQuiGlisse = false, bool LigneQuiRecule = false, bool EngagementCouvert = false,
    bool CouvreurPremierArrive = false, bool ResserrementEnZone = false, bool CorpsQuiBloque = false, bool DefenseProjetee = false,
    bool GardienEntreSesPoteaux = false)
{
    public static readonly InterrupteursDeLaDefenseCollective Eteints = new();
    public static readonly InterrupteursDeLaDefenseCollective Allumes = new(true, true, true, true, true, true, true, true, true);

    /// <summary>
    /// Les deux réglages que le chantier demande au fichier, règles allumées ou non (aucune valeur « non lue » dans l'en-tête) :
    /// « ligne.ecart_recul » (la Décision, R151) et « corps.rayon » (la Physique, R155).
    /// </summary>
    public static readonly IReadOnlyList<string> ReglagesLus = new[] { "ligne.ecart_recul", "corps.rayon" };

    /// <summary>Vrai si une règle au moins est allumée (pour l'écriture des compteurs).</summary>
    public bool UneRegleAllumee => MenaceSansBallon || BlocQuiGlisse || LigneQuiRecule || EngagementCouvert || CouvreurPremierArrive
        || ResserrementEnZone || CorpsQuiBloque || DefenseProjetee || GardienEntreSesPoteaux;

    /// <summary>Les règles allumées, par leur numéro (« R149, R151 »), pour l'écriture des compteurs.</summary>
    public string Noms()
    {
        (bool Allumee, string Nom)[] regles =
        {
            (MenaceSansBallon, "R149"), (BlocQuiGlisse, "R150"), (LigneQuiRecule, "R151"), (EngagementCouvert, "R152"),
            (CouvreurPremierArrive, "R153"), (ResserrementEnZone, "R154"), (CorpsQuiBloque, "R155"), (DefenseProjetee, "R156"),
            (GardienEntreSesPoteaux, "R157"),
        };
        return string.Join(", ", regles.Where(r => r.Allumee).Select(r => r.Nom));
    }
}
