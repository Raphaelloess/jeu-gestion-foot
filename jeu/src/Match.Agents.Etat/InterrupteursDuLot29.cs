namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Lot 29 « la passe sûre et le choix du lob » (R235 et R236, 2026-12-26) : les deux interrupteurs du lot, hors du fichier de
/// réglages. Faux tous les deux dans le jeu : le moteur redonne alors ses empreintes d'avant le lot, au bit près. Un
/// interrupteur n'éteint que sa règle.
/// Les constats qui les font naître (jeu/LISEZMOI.md, « Le lot 29 », le diagnostic, graines 1 à 9 de la configuration de
/// référence « candidate-plus8 », sens d'attaque lu dans les lignes « debut_de_periode ») : 27 % des passes du moteur sont lobées
/// (réel 11 %) et 26 % de celles de 15 à 30 m (réel 5,4 %) ; 25 % des passes que le porteur joue sans pression sont des paris
/// (réussite attendue sous 70 %) alors qu'une passe sûre (85 % et plus, à 25 m ou moins) existait dans neuf cas sur dix.
/// Les deux règles sont lues par la Décision seule (LeLot29.cs) : R235 dans le choix du porteur, R236 dans ses options (et dans
/// les deux lectures de « la meilleure passe suivante », R144 et R164).
/// </summary>
public sealed record InterrupteursDuLot29(bool PasseSure = false, bool ChoixDuLob = false)
{
    public static readonly InterrupteursDuLot29 Eteints = new();

    /// <summary>Les cinq réglages du lot demandés au fichier par la Décision, règles allumées ou non : R235 (trois) puis R236 (deux).</summary>
    public static readonly IReadOnlyList<string> ReglagesLusParLaDecision = new[]
    {
        "passe_sure.pari", "passe_sure.reussite", "passe_sure.longueur_max", "lobee.longueur_libre", "lobee.fermeture_min",
    };
}
