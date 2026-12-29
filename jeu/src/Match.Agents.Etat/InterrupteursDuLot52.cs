namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Lot 52 « le porteur libre garde le ballon » (R274 et R275, 2026-12-29) : les interrupteurs du lot, hors du fichier de réglages. Faux dans le jeu : le moteur redonne alors ses empreintes
/// d'avant le lot, au bit près. Un interrupteur n'éteint que sa règle.
/// Le constat qui les fait naître (jeu/LISEZMOI.md, « Le lot 52 », graines 1 à 4 de la configuration d'ensemble n°2, F ; sorties qualite/balayage/2026-12-23/lot-52-*) : F joue 578 passes par équipe et
/// par match (hors centres) pour 409 dans le réel ; la forme des longueurs est proche du réel (médiane 15,1 m contre 16,9 m), l'excès est partout, et le temps entre deux passes d'une même séquence est
/// plus court (médiane 1,70 s contre 2,59 s) ; 38 % des possessions individuelles s'arrêtent à la première décision, 0,2 s après le contrôle (réel : environ 5 %, loi gamma de la J1 League).
/// R274 (<see cref="LePorteurLibreRegarde"/>) : le porteur sans adversaire près de lui ne lâche pas le ballon à la première décision. R275 (<see cref="LaPasseQuiNeRapporteRienResteDansLePied"/>) : le
/// porteur sans adversaire près de lui ne joue pas une passe dont le lieu d'arrivée ne vaut pas plus que celui de sa meilleure conduite sûre. Lues par la Décision seule (LeLot52.cs).
/// </summary>
public sealed record InterrupteursDuLot52(bool LePorteurLibreRegarde = false, bool LaPasseQuiNeRapporteRienResteDansLePied = false)
{
    public static readonly InterrupteursDuLot52 Eteints = new();

    /// <summary>Le réglage de R274, demandé au fichier par la Décision, règle allumée ou non (R275 ne lit que des valeurs déjà lues : « avance.distance_libre » et « passe_sure.pari »).</summary>
    public static readonly IReadOnlyList<string> ReglagesLusParLaDecision = new[] { "regard.duree_min" };
}
