namespace Jeu.Match.Agents.Etat;

/// <summary>
/// R7 : la vitesse maximale et l'accélération maximale d'un joueur de champ, d'après son attribut (« vitesse » ou
/// « acceleration », de 0 à 100) : plancher + attribut / 100 × étendue. Un seul exemplaire, ici, parce que trois
/// lecteurs s'en servent : la Physique (R8, R57), le défenseur désigné (R75) et le passeur qui lit la ligne au temps
/// (R37), côté Décision. Ni l'un ni l'autre n'a le droit d'appeler l'autre (comme DureeDeCourse et TempsDeReaction ;
/// retouche (a) du CTO sur la tâche 2.2f). Le plancher et l'étendue viennent du fichier de réglage, jamais d'ici.
/// Le gardien provisoire ne passe pas par cette formule : il lit « gardien_provisoire.vitesse » et
/// « gardien_provisoire.acceleration » (R68), chez celui qui l'appelle.
/// </summary>
public static class CapaciteDeCourse
{
    /// <summary>plancher + attribut / 100 × étendue : en m/s pour la vitesse, en m/s² pour l'accélération.</summary>
    public static double Maximale(double plancher, double etendue, double attribut) => plancher + attribut / 100.0 * etendue;
}
