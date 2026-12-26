namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Lot 27 « le gardien lit le tireur, la dispersion par distance » (R231 et R232, 2026-12-25) : les deux interrupteurs du
/// lot, hors du fichier de réglages. Pas de R233 (les corners) : la mesure (jeu/LISEZMOI.md, « Le lot 27 ») n'a pas trouvé de
/// règle à coder sans source. Faux dans le jeu : le moteur redonne alors ses empreintes d'avant le
/// lot, au bit près. Un interrupteur n'éteint que sa règle.
/// Les constats qui les font naître (jeu/LISEZMOI.md, « Le lot 27 », le diagnostic) : à moins de 11 m, le gardien arrête 32 %
/// des tirs cadrés (réel : 46 %) ; à 25 m et plus, 4 % des tirs sont cadrés (réel : 25 %) ; une équipe obtient 1 corner par
/// match (réel : 5).
/// R231 et R232 sont lues par le modèle du tir (Etat/ModeleDuTir.cs), un seul exemplaire pour la Décision (la chance
/// qu'estime le tireur) et la Physique (le tir réel).
/// </summary>
public sealed record InterrupteursDuLot27(bool GardienLitLeTireur = false, bool DispersionParDistance = false)
{
    public static readonly InterrupteursDuLot27 Eteints = new();

    /// <summary>Règle les interrupteurs que le modèle du tir porte (R231 et R232).</summary>
    public void Regler(ModeleDuTir modele)
    {
        modele.AvecLectureDuTireur = GardienLitLeTireur;
        modele.AvecDispersionParDistance = DispersionParDistance;
    }

    /// <summary>Les quatre réglages de R231 et R232, demandés au fichier par le modèle du tir, règles allumées ou non.</summary>
    public static readonly IReadOnlyList<string> ReglagesLusParLeModele = new[]
    {
        ModeleDuTir.ReglageDeLaDistanceDeLecture, ModeleDuTir.ReglageDeLaDistanceProche, ModeleDuTir.ReglageDeLaDistanceLointaine, ModeleDuTir.ReglageDuFacteurLointain,
    };
}
