namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Lot 26 « le gardien de près et les tirs de loin » (R229 et R230, 2026-12-25) : les deux interrupteurs du lot, hors du
/// fichier de réglages. Faux tous les deux dans le jeu : le moteur redonne alors ses empreintes d'avant le lot, au bit
/// près. Un interrupteur n'éteint que sa règle.
/// Les constats qui les font naître (jeu/LISEZMOI.md, « Le lot 26 », le diagnostic) : à moins de 11 m, 78 % des tirs
/// cadrés sont des buts (réel : 54 %) parce que le gardien, sorti sur le porteur, ne bloque rien ; et seulement 5 % des
/// tirs partent de 25 m ou plus (réel : 25 %) parce que la chance qu'un porteur estime d'un tir de cette distance est
/// nulle, donc que ni sa note ni R113 ne le retiennent jamais.
/// R229 est lue par le modèle du tir (Etat/ModeleDuTir.cs), un seul exemplaire pour la Décision (la chance qu'estime le
/// tireur) et la Physique (l'arrêt réel) ; R230 par la Décision seule (Decision/LesTirsDeLoin.cs).
/// </summary>
public sealed record InterrupteursDuLot26(bool GardienQuiBloque = false, bool TirsDeLoin = false)
{
    public static readonly InterrupteursDuLot26 Eteints = new();

    /// <summary>Règle l'interrupteur que le modèle du tir porte (R229).</summary>
    public void Regler(ModeleDuTir modele) => modele.AvecBlocDuGardien = GardienQuiBloque;

    /// <summary>Le réglage de R229, demandé au fichier par le modèle du tir, règle allumée ou non.</summary>
    public static readonly IReadOnlyList<string> ReglagesLusParLeModele = new[] { ModeleDuTir.ReglageDuBloc };

    /// <summary>Les trois réglages de R230, demandés au fichier par la Décision, règle allumée ou non.</summary>
    public static readonly IReadOnlyList<string> ReglagesLusParLaDecision = new[] { "tir_loin.distance_min", "tir_loin.probabilite", "tir_loin.part_reglage" };
}
