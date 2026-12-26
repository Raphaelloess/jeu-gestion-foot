namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Lot 36 « le défenseur ne touche pas à coup sûr la passe qui file » (R246, 2026-12-26) : l'interrupteur du lot, hors du fichier de
/// réglages. Faux dans le jeu : le moteur redonne alors ses empreintes d'avant le lot, au bit près.
/// Le constat qui la fait naître (jeu/LISEZMOI.md, « Le lot 36 », graines 1 à 4, configuration plus15) : 16,5 % des passes au sol sont
/// interceptées (réel : au moins 5,1 %) ; les défenseurs qui les touchent sont dans l'enveloppe de course réelle (vitesse de pointe
/// 7 m/s, réaction 0,7 s), donc aucun n'est « trop loin » ; en revanche, dès qu'un défenseur est à portée de la trajectoire, le contact est
/// certain (72 % des passes avec un défenseur à portée sont interceptées) et la vitesse de la passe ne compte pas à longueur égale. Un
/// joueur qui voit passer un ballon à 12 m/s dans son rayon d'un mètre n'a qu'un septième de seconde pour le jouer : R246 en fait une
/// chance, pas une certitude. R246 est lue par la Physique seule (LesInterceptionsManquees.cs).
/// </summary>
public sealed record InterrupteursDuLot36(bool InterceptionsManquees = false)
{
    public static readonly InterrupteursDuLot36 Eteints = new();

    /// <summary>Le réglage de R246, demandé au fichier par la Physique, règle allumée ou non.</summary>
    public static readonly IReadOnlyList<string> ReglagesLusParLaPhysique = new[] { "interception.taux" };
}
