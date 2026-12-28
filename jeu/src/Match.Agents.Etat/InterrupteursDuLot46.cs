namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Lot 46 « l'exécution d'une passe » (R264 et R265, 2026-12-28) : les interrupteurs du lot, hors du fichier de réglages. Faux dans le jeu : le
/// moteur redonne alors ses empreintes d'avant le lot, au bit près. Un interrupteur n'éteint que sa règle.
/// Le constat qui les fait naître (jeu/LISEZMOI.md, « Le lot 46 », graines 1 à 4, configuration d'ensemble avec et sans R246 + R252) : l'erreur de
/// direction d'une passe au sol a le même écart-type en degrés à toute vitesse du ballon (2,9° pour des passes de 11 à 17 m/s), donc une passe
/// lancée fort n'est pas plus dispersée qu'une passe lente (R264) ; et une passe au sol de moins de 10 m qui passe à moins d'un mètre d'un
/// adversaire est reçue dans 83 % des cas (52 passes), parce que tout défenseur est « surpris » pendant les 0,7 s de sa réaction, même celui
/// qui presse le passeur depuis deux mètres (R265). R264 et R265 sont lues par la Physique seule (LeLot46.cs).
/// </summary>
public sealed record InterrupteursDuLot46(bool DispersionSelonLaVitesse = false, bool PresseurNonSurpris = false)
{
    public static readonly InterrupteursDuLot46 Eteints = new();

    /// <summary>Les réglages de R264, demandés au fichier par la Physique, règle allumée ou non (R265 ne lit que « pression.rayon », déjà lu).</summary>
    public static readonly IReadOnlyList<string> ReglagesLusParLaPhysique = new[] { "passe.dispersion_vitesse_ref", "passe.dispersion_exposant" };
}
