namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Lot 53 « le porteur ne s'arrête pas, il garde son cap » (R276 et R277, 2026-12-29) : les interrupteurs du lot, hors du fichier de réglages. Faux dans le jeu : le moteur redonne alors ses empreintes
/// d'avant le lot, au bit près. Un interrupteur n'éteint que sa règle.
/// Le constat qui les fait naître (jeu/LISEZMOI.md, « Le lot 53 », graine 1 de la configuration d'ensemble n°2, F ; sorties qualite/balayage/2026-12-23/lot-53-*) : le jugement de Raphaël (27 et 29/12)
/// « les joueurs s'arrêtent avec le ballon ou avancent très très lentement ». Le porteur de champ court à 3,45 m/s en moyenne pour une vitesse de croisière de 5,6 m/s ; les arrêts d'au moins 1 s (41 par match)
/// sont tous des temporisations avec un adversaire à environ 2 m (aucune avec un adversaire à 4 m ou plus : R260 est dans F) ; et la moitié des conduites qui suivent un contrôle demandent un virage de 90° ou plus
/// au cap du receveur, qui fait tomber sa vitesse à 2 m/s pendant 1,5 s.
/// R276 (<see cref="LAttenteNeDureQuUnTemps"/>) : le porteur qui vient d'attendre une seconde de suite joue une autre option. R277 (<see cref="LePorteurLanceGardeSonCap"/>) : le porteur lancé ne choisit pas
/// une conduite qui lui demande un virage de 90° ou plus quand une conduite sûre lui en demande moins. Lues par la Décision seule (LeLot53.cs).
/// </summary>
public sealed record InterrupteursDuLot53(bool LAttenteNeDureQuUnTemps = false, bool LePorteurLanceGardeSonCap = false)
{
    public static readonly InterrupteursDuLot53 Eteints = new();

    /// <summary>Les réglages du lot demandés au fichier par la Décision, règles allumées ou non.</summary>
    public static readonly IReadOnlyList<string> ReglagesLusParLaDecision = new[] { "attente.duree_max", "elan.vitesse_min", "elan.virage_max" };
}
