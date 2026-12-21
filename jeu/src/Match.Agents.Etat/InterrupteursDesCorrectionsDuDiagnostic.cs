namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Lot de corrections du diagnostic du 2026-12-21 (R158 à R163 ; spécification
/// specs/moteur-de-match/08-lot-de-corrections-du-diagnostic.md) : les six interrupteurs, un par règle, hors du fichier de
/// réglages. Tous faux dans le jeu : le moteur redonne alors les empreintes d'avant le lot, au bit près. Le moteur
/// (MoteurAgents) les règle et les donne tels quels à la Décision (R158, R159, R160, R161, R162 pour la chance, R163) et
/// à la Physique (R159, R162).
/// Sans effet seules (aucun refus) : R158 sans R133 et R135 ; R159 sans R131 ; R160, point 4, sans R151 ; R162 sans R135 ;
/// R163 sans R157.
/// </summary>
public sealed record InterrupteursDesCorrectionsDuDiagnostic(
    bool PorteeEstimee = false, bool FrappeQuiMonte = false, bool FermetureDuPorteurLibre = false, bool SortieGardee = false,
    bool GardienQuiAnticipe = false, bool GardienQuiFermeLAngle = false)
{
    public static readonly InterrupteursDesCorrectionsDuDiagnostic Eteints = new();
    /// <summary>Les six, R161 comprise (tests et mesures de la règle seulement).</summary>
    public static readonly InterrupteursDesCorrectionsDuDiagnostic Allumes = new(true, true, true, true, true, true);
    /// <summary>
    /// Ce que l'option --avec-corrections-du-diagnostic allume depuis le 2026-12-21 : les cinq règles sans R161 (sortie
    /// gardée), sortie du groupe parce qu'elle ne tient pas son critère (les allers-retours montent ; voir
    /// MoteurAgents.AvecSortieGardee). R161 s'allume à part (--avec-sortie-gardee, ou « sortie_gardee » dans une situation).
    /// </summary>
    public static readonly InterrupteursDesCorrectionsDuDiagnostic AllumesParLOption = new(true, true, true, false, true, true);

    /// <summary>
    /// Les six réglages que le lot demande au fichier, règles allumées ou non (aucune valeur « non lue » dans l'en-tête) :
    /// cinq lus par le modèle du tir (R159, R162, R163), « designation.marge_relais » par la Décision (R161).
    /// </summary>
    public static readonly IReadOnlyList<string> ReglagesLus = new[]
    {
        "tir.montee_ref", "gardien.depart_anticipe", "gardien.lecture_lente", "gardien.lecture_vive", "gardien.avancee_max_tir",
        "designation.marge_relais",
    };

    /// <summary>Règle les trois interrupteurs que le modèle du tir porte (R158, R159, R162).</summary>
    public void Regler(ModeleDuTir modele)
    {
        modele.AvecPorteeEstimee = PorteeEstimee;
        modele.AvecFrappeQuiMonte = FrappeQuiMonte;
        modele.AvecGardienQuiAnticipe = GardienQuiAnticipe;
    }

    /// <summary>Vrai si une règle au moins est allumée (pour l'écriture des compteurs).</summary>
    public bool UneRegleAllumee => PorteeEstimee || FrappeQuiMonte || FermetureDuPorteurLibre || SortieGardee || GardienQuiAnticipe || GardienQuiFermeLAngle;

    /// <summary>Les règles allumées, par leur numéro (« R158, R160 »), pour l'écriture des compteurs.</summary>
    public string Noms()
    {
        (bool Allumee, string Nom)[] regles =
        {
            (PorteeEstimee, "R158"), (FrappeQuiMonte, "R159"), (FermetureDuPorteurLibre, "R160"), (SortieGardee, "R161"),
            (GardienQuiAnticipe, "R162"), (GardienQuiFermeLAngle, "R163"),
        };
        return string.Join(", ", regles.Where(r => r.Allumee).Select(r => r.Nom));
    }
}
