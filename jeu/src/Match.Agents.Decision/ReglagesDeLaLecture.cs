using Jeu.Match.Agents.Etat;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// Les trois valeurs de réglage « lecture.* » de « anticiper une passe » (R104, tâche 2.2i, 2026-12-14). Aucune n'est
/// écrite dans le code : elles viennent de donnees/reglages/agents.json, et sont toutes demandées ici, avant l'en-tête.
/// TOUTES SONT SANS SOURCE (points 64, 66 et 67 de la spécification ; fiche recherche/tactique/07-anticiper-la-passe.md,
/// question 3) : ce sont des valeurs de départ, à régler à l'étape 2.6, jamais avant, et jamais sur un nombre d'interceptions.
/// </summary>
public sealed class ReglagesDeLaLecture
{
    /// <summary>Les trois noms, dans l'ordre du tableau des valeurs de la spécification.</summary>
    public static readonly IReadOnlyList<string> Lus = new[] { "lecture.ecart_evident", "lecture.bruit", "lecture.chance_intuition" };

    /// <summary>R104 : l'avance lue, sur toute autre option du porteur, à partir de laquelle une passe au sol est « évidente ».</summary>
    public double EcartEvident { get; }
    /// <summary>R104 : l'erreur de lecture, par note, d'un défenseur à 0 d'anticipation (la moitié à 50, rien à 100).</summary>
    public double Bruit { get; }
    /// <summary>R104 : la chance qu'un défenseur parte sur une passe qu'il lit comme la meilleure sans qu'elle soit évidente.</summary>
    public double ChanceIntuition { get; }

    private ReglagesDeLaLecture(double ecartEvident, double bruit, double chanceIntuition)
    {
        EcartEvident = ecartEvident;
        Bruit = bruit;
        ChanceIntuition = chanceIntuition;
    }

    /// <summary>
    /// R140 (chantier 3), « L'échelle » : les mêmes réglages quand les notes lues sont des probabilités de but : les deux
    /// seuils exprimés en « note », « lecture.ecart_evident » et « lecture.bruit », multipliés par e ; la chance d'intuition,
    /// qui n'est pas une note, inchangée.
    /// </summary>
    public ReglagesDeLaLecture ALEchelle(double e) => new(EcartEvident * e, Bruit * e, ChanceIntuition);

    public ReglagesDeLaLecture(LecteurDeReglages r)
    {
        EcartEvident = r.Demander("lecture.ecart_evident");
        if (!(EcartEvident >= 0.0))
            throw LecteurDeReglages.MauvaisReglage("lecture.ecart_evident", "un écart de note positif ou nul (l'avance à partir de laquelle un défenseur juge une passe évidente)");
        Bruit = r.Demander("lecture.bruit");
        if (!(Bruit >= 0.0))
            throw LecteurDeReglages.MauvaisReglage("lecture.bruit", "un écart de note positif ou nul (0 : tous les défenseurs lisent juste)");
        ChanceIntuition = r.Demander("lecture.chance_intuition");
        if (!(ChanceIntuition >= 0.0 && ChanceIntuition <= 1.0))
            throw LecteurDeReglages.MauvaisReglage("lecture.chance_intuition", "une part, de 0 (jamais) à 1 (toujours)");
    }
}
