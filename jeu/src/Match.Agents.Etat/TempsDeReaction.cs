namespace Jeu.Match.Agents.Etat;

/// <summary>
/// R57, « Le temps de réaction » (tâche 2.2e) : le temps qu'il faut à un joueur pour partir vers un ballon après
/// l'avoir vu partir (frappe, déviation, contrôle raté, contre). Un seul exemplaire, ici, parce que trois lecteurs
/// s'en servent : la course au ballon (R57) et le joueur surpris (R58), côté Physique, et le temps d'accès au porteur
/// du défenseur désigné (R75), côté Décision. Ni l'un ni l'autre n'a le droit d'appeler l'autre.
///
/// Pourquoi cette forme : un vrai joueur réagit en 0,65 à 0,75 s (fiche de la Recherche
/// recherche/tactique/03-passes-coupees-en-route.md, repère 1, « probable ») ; l'anticipation ne fait que déplacer
/// ce temps autour de la moyenne (« sans source », point 44), sans jamais l'annuler avec les valeurs de départ.
/// Les deux valeurs viennent du fichier de réglage, jamais d'ici.
/// </summary>
public static class TempsDeReaction
{
    /// <summary>
    /// Ce qui évite qu'un arrondi de la machine fasse attendre un pas de trop : 0,7 / 0,1 vaut 6,999…9 en machine,
    /// et doit donner 7 pas (spécification, « En pas »).
    /// </summary>
    public const double MargeDeCalcul = 1e-9;

    /// <summary>
    /// Les plages des deux valeurs de réglage (spécification, sous R57) : la moyenne, plus grande que 0 et au plus 2 s ;
    /// l'écart, de 0 à la moyenne (sinon la réaction d'un joueur d'anticipation 100 serait négative). Rien si les deux sont
    /// admises ; sinon le premier réglage refusé, sa valeur et ce qui est attendu. Le contrôle vit ici, avec la formule,
    /// pour que chaque lecteur (Physique, défenseur désigné, passeur) refuse les mêmes valeurs ; chacun lève l'erreur
    /// avec son propre message (retouche (b) du CTO sur la tâche 2.2e).
    /// </summary>
    public static (string Nom, double Valeur, string Attendu)? PlageRefusee(double moyenne, double ecart)
    {
        if (!(moyenne > 0.0 && moyenne <= 2.0))
            return ("anticipation.reaction_moyenne", moyenne, "un nombre de secondes plus grand que 0 et au plus 2 : un joueur met toujours un peu de temps à partir après avoir vu partir le ballon");
        if (!(ecart >= 0.0 && ecart <= moyenne))
            return ("anticipation.reaction_ecart", ecart, "un nombre de secondes de 0 à la valeur de anticipation.reaction_moyenne : la réaction d'un joueur d'anticipation 100 ne peut pas être négative");
        return null;
    }

    /// <summary>R = moyenne + écart × (1 − 2 × anticipation / 100), en secondes.</summary>
    public static double EnSecondes(double moyenne, double ecart, double anticipation) =>
        moyenne + ecart * (1.0 - 2.0 * anticipation / 100.0);

    /// <summary>N = plafond(R / durée du pas − 10⁻⁹) : le joueur peut changer de cible au pas P0 + N.</summary>
    public static long EnPas(double reaction, double dureeDuPas)
    {
        // Le plafond à la main (troncature puis un de plus si on n'est pas tombé juste) : les fonctions du langage
        // autres que la racine sont interdites dans le moteur (tests d'architecture).
        double x = reaction / dureeDuPas - MargeDeCalcul;
        if (!(x > 0.0)) return 0;
        long n = (long)x;
        return n < x ? n + 1 : n;
    }

    /// <summary>
    /// Ce qu'il reste de la réaction, en secondes, « pasEcoules » pas après P0 : zéro dès le pas P0 + N, sinon
    /// R − écoulé. Le temps d'accès de R57 compte ce reste en secondes ; la décision « peut-il partir ? » se lit
    /// sur le nombre de pas, pour que le reste ne soit jamais un « presque zéro » né d'un arrondi.
    /// </summary>
    public static double Reste(double reaction, long pasEcoules, double dureeDuPas)
    {
        if (pasEcoules >= EnPas(reaction, dureeDuPas)) return 0.0;
        double reste = reaction - pasEcoules * dureeDuPas;
        return reste > 0.0 ? reste : 0.0;
    }
}
