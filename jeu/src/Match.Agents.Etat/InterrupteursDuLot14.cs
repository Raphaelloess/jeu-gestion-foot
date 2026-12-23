namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Lot 14 « fermer le tireur » du 2026-12-22 (R198 à R201 ; spécification
/// specs/moteur-de-match/14-lot-fermer-le-tireur.md) : les quatre interrupteurs, un par règle, hors du fichier de réglages.
/// Tous faux dans le jeu : le moteur redonne alors les empreintes d'avant le lot, au bit près. Le moteur (MoteurAgents)
/// les règle et les donne tels quels à la Décision et à la Physique.
/// R198, la défense se place où la passe arrive (pendant le vol d'une passe attendue qui arrive à « axe.distance_danger »
/// ou moins du but, la zone de danger, le ballon du bloc, le recul de la ligne et les menaces lisent le point de rencontre ;
/// sans effet sans R97) ; R199, près du but, le premier arrivé sort dès la frappe (à la place du choix de R126 ; sans
/// effet sans R126) ; R200, on gêne le tireur de face (dans le modèle du tir : la pression lue par un tir et son pied ne
/// comptent que les adversaires placés devant lui) ; R201, les dépassés reviennent en courant (un joueur hors de la ligne
/// défensive, dépassé par le ballon dans sa moitié de terrain ; sans effet sans R107).
/// Lues par la Décision : R198, R199, R201, et R200 (par le modèle du tir, pour la chance). Lue par la Physique : R200
/// (par le modèle du tir, pour la frappe réelle). AUCUNE valeur de réglage nouvelle pour ces quatre règles.
///
/// LOT 14b, « étalonnage de la précision » (décision de Raphaël du 2026-12-23) : un cinquième interrupteur,
/// « PrecisionEtalonnee », à part des quatre règles (il n'est ni dans <see cref="Allumes"/>, ni dans <see cref="Liste"/>,
/// ni dans <see cref="UneRegleAllumee"/> : l'option --avec-lot-14 et ses compteurs ne changent pas). Allumé, la dispersion
/// de R131 est multipliée par « tir.coefficient_dispersion_match », une valeur ÉTALONNÉE sur la part de tirs cadrés
/// réelle, pas sur les buts, sans source publiée. Il voyage ici pour arriver, par <see cref="Regler"/>, au modèle du tir
/// de la Décision et à celui de la Physique sans une ligne de plus dans ces deux modules. Sans effet sans R131.
/// </summary>
public sealed record InterrupteursDuLot14(
    bool DefenseQuiLitLArrivee = false, bool FermetureDesLaFrappe = false, bool PressionDeFace = false, bool RetourDefensif = false,
    bool PrecisionEtalonnee = false)
{
    public static readonly InterrupteursDuLot14 Eteints = new();

    /// <summary>Les quatre règles allumées (l'option --avec-lot-14).</summary>
    public static readonly InterrupteursDuLot14 Allumes = new(true, true, true, true);

    /// <summary>Le seul réglage du lot 14b, demandé au fichier interrupteur allumé ou non (par le modèle du tir).</summary>
    public static readonly IReadOnlyList<string> ReglagesLus = new[] { ModeleDuTir.ReglageDuCoefficientDeDispersion };

    /// <summary>Règle les interrupteurs que le modèle du tir porte (R200, et l'étalonnage de la précision du lot 14b).</summary>
    public void Regler(ModeleDuTir modele)
    {
        modele.AvecPressionDeFace = PressionDeFace;
        modele.AvecPrecisionEtalonnee = PrecisionEtalonnee;
    }

    /// <summary>Vrai si une règle au moins est allumée (pour l'écriture des compteurs).</summary>
    public bool UneRegleAllumee => DefenseQuiLitLArrivee || FermetureDesLaFrappe || PressionDeFace || RetourDefensif;

    /// <summary>Les règles, numéro et interrupteur, dans l'ordre.</summary>
    public IReadOnlyList<(string Nom, bool Allumee)> Liste() => new[]
    {
        ("R198", DefenseQuiLitLArrivee), ("R199", FermetureDesLaFrappe), ("R200", PressionDeFace), ("R201", RetourDefensif),
    };

    /// <summary>Les règles allumées, par leur numéro (« R198, R200 »), pour l'écriture des compteurs.</summary>
    public string Noms() => string.Join(", ", Liste().Where(r => r.Allumee).Select(r => r.Nom));
}
