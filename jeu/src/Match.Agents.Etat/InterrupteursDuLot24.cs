namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Lot 24 « le hors-jeu et les fautes » (R225 et R226, 2026-12-25) : les deux interrupteurs du lot, hors du fichier de
/// réglages. Faux tous les deux dans le jeu : le moteur redonne alors ses empreintes d'avant le lot, au bit près.
/// Le constat qui les fait naître (jeu/LISEZMOI.md, « Le lot 24 », le diagnostic) : sur douze matchs de la configuration
/// de référence, aucun hors-jeu sifflé (réel : 2,3 à 3,2 par équipe et par match) et 6,1 fautes (réel : 11 à 13).
/// R225, le hors-jeu, est lue par la Décision seule (LeHorsJeuDuComportement.cs) : la loi (R62) est déjà jouée par la
/// Physique, c'est le comportement qui ne la faisait jamais siffler. R226, les fautes, est lue par la Physique seule
/// (LesFautesDeContact.cs).
/// </summary>
public sealed record InterrupteursDuLot24(bool HorsJeuDuComportement = false, bool FautesDeContact = false)
{
    public static readonly InterrupteursDuLot24 Eteints = new();

    /// <summary>Les deux réglages de R225, demandés au fichier par la Décision, règle allumée ou non.</summary>
    public static readonly IReadOnlyList<string> ReglagesLusParLaDecision = new[] { "hors_jeu.marge_attaquant", "hors_jeu.lecture_passeur" };

    /// <summary>Les trois réglages de R226, demandés au fichier par la Physique, règle allumée ou non.</summary>
    public static readonly IReadOnlyList<string> ReglagesLusParLaPhysique = new[] { "faute.part_retard", "faute.coefficient_surface", "faute.vitesse_imprudente" };
}
