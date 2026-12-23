namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Lot 13 « le gardien au moment du tir » du 2026-12-22 (R193 à R197 ; spécification
/// specs/moteur-de-match/13-lot-gardien-au-tir.md) : les cinq interrupteurs, un par règle, hors du fichier de réglages.
/// Tous faux dans le jeu : le moteur redonne alors les empreintes d'avant le lot, au bit près. Le moteur (MoteurAgents)
/// les règle et les donne tels quels à la Décision et à la Physique.
/// R193, le gardien va où la passe arrive (pendant le vol d'une passe attendue, il lit le ballon au point de rencontre ;
/// sans effet sans R136 et R157) ; R194, il ne s'avance pas plus que la passe suivante ne le permet (sans effet sans
/// R163) ; R195, il se pose avant la frappe (seule son allure change ; sans effet sans R193) ; R196, pris à contre-pied,
/// il freine avant de plonger (dans le modèle du tir ; sans effet sans R135 et R186) ; R197, la mi-temps efface les
/// suites d'un duel (un défaut de logique, sans valeur ; dans la boucle du match).
/// Lues par la Décision : R193, R194, R195, et R196 (par le modèle du tir, pour la chance). Lue par la Physique : R196
/// (par le modèle du tir, pour l'arrêt réel). Lue par la boucle du match : R197. AUCUNE valeur de réglage nouvelle.
/// </summary>
public sealed record InterrupteursDuLot13(
    bool GardienQuiSuitLaPasse = false, bool GardienQuiGardeLaPasse = false, bool GardienPose = false, bool ContrePiedDuGardien = false,
    bool PauseQuiEffaceLesDuels = false)
{
    public static readonly InterrupteursDuLot13 Eteints = new();

    /// <summary>Les cinq règles allumées (l'option --avec-lot-13).</summary>
    public static readonly InterrupteursDuLot13 Allumes = new(true, true, true, true, true);

    /// <summary>Règle l'interrupteur que le modèle du tir porte (R196).</summary>
    public void Regler(ModeleDuTir modele) => modele.AvecContrePiedDuGardien = ContrePiedDuGardien;

    /// <summary>Vrai si une règle au moins est allumée (pour l'écriture des compteurs).</summary>
    public bool UneRegleAllumee => GardienQuiSuitLaPasse || GardienQuiGardeLaPasse || GardienPose || ContrePiedDuGardien || PauseQuiEffaceLesDuels;

    /// <summary>Les règles, numéro et interrupteur, dans l'ordre.</summary>
    public IReadOnlyList<(string Nom, bool Allumee)> Liste() => new[]
    {
        ("R193", GardienQuiSuitLaPasse), ("R194", GardienQuiGardeLaPasse), ("R195", GardienPose), ("R196", ContrePiedDuGardien),
        ("R197", PauseQuiEffaceLesDuels),
    };

    /// <summary>Les règles allumées, par leur numéro (« R193, R196 »), pour l'écriture des compteurs.</summary>
    public string Noms() => string.Join(", ", Liste().Where(r => r.Allumee).Select(r => r.Nom));
}
