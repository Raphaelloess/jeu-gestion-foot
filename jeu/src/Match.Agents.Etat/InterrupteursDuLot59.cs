namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Lot 59 « la décision du porteur en contre-attaque ou sous pression » (R288 et R289, 2026-12-31) : les interrupteurs du lot, hors du fichier de réglages. Faux dans le jeu : le moteur redonne alors ses
/// empreintes d'avant le lot, au bit près. Un interrupteur n'éteint que sa règle.
/// Le constat qui les fait naître (jeu/LISEZMOI.md, « Le lot 59 » ; sorties qualite/balayage/2026-12-23/lot-59-*) : le jugement de Raphaël (31/12) sur l'action 1 de la configuration G, graine 1, pas 25582 : le 7
/// rouge, pressé (0,83), joue en contre-attaque une passe au sol de 26 m vers l'aile dont la réussite estimée est de 0,63, devant la temporisation et les conduites ; l'écart de 0,0001 vient du bonus d'aile de R222
/// (0,0079), et un défenseur lancé à 6,3 m/s la coupe (sa course n'est pas lue : R249 est éteinte).
/// R288 (<see cref="LeBonusNeFaitPasGagnerLePari"/>) : une passe qui ne bat l'option où le porteur garde le ballon que par son bonus d'aile, et dont le risque est plus grand (réussite estimée sous « passe_sure.pari »,
/// ou ligne que la course d'un défenseur ferme et que la Décision lit ouverte), n'est pas jouée : le porteur joue l'option qui la battait sans le bonus. R289 (<see cref="LaContreAttaqueSeConduit"/>) : dans
/// les « transition.duree » pas qui suivent la prise du ballon en jeu, au plus « transition.adversaires_max » adversaires de champ devant le ballon, le porteur qui allait passer ou attendre et dont la conduite la mieux
/// notée a de la place (fermeture d'au plus « transition.fermeture_max ») et vaut presque autant (écart sans bruit au plus égal au bruit de ses propres notes) conduit. Lues par la Décision seule (LeLot59.cs).
/// </summary>
public sealed record InterrupteursDuLot59(bool LeBonusNeFaitPasGagnerLePari = false, bool LaContreAttaqueSeConduit = false)
{
    public static readonly InterrupteursDuLot59 Eteints = new();

    /// <summary>Les réglages du lot demandés au fichier par la Décision, règles allumées ou non.</summary>
    public static readonly IReadOnlyList<string> ReglagesLusParLaDecision = new[] { "transition.duree", "transition.adversaires_max", "transition.fermeture_max" };
}
