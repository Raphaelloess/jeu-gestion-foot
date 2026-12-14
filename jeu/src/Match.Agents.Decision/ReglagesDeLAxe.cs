using Jeu.Match.Agents.Etat;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// Les dix valeurs de réglage « axe.* » de « protéger l'axe et le but » (R97 à R101, 2026-12-13 ; la dixième,
/// « axe.part_prise », vient de la retouche du 2026-12-14, point 91). Aucune
/// n'est écrite dans le code : elles viennent de donnees/reglages/agents.json, et sont toutes demandées ici,
/// avant l'en-tête. TOUTES SONT SANS SOURCE (points 47 à 51, 54, 55 et 91 de la spécification) : ce sont des
/// valeurs de départ, à régler à l'étape 2.6, jamais avant.
/// </summary>
public sealed class ReglagesDeLAxe
{
    /// <summary>Les dix noms, dans l'ordre du tableau des valeurs de la spécification.</summary>
    public static readonly IReadOnlyList<string> Lus = new[]
    {
        "axe.distance_danger", "axe.part_interieur", "axe.part_resserrement", "axe.rayon_fermeture", "axe.nombre_fermeurs",
        "axe.part_cone", "axe.distance_couverture", "axe.marge_entree", "axe.recul_max", "axe.part_prise",
    };

    /// <summary>R97 : la distance du ballon au centre du but en deçà de laquelle l'équipe sans ballon protège l'axe. 0 coupe R97 à R101.</summary>
    public double DistanceDanger { get; }
    /// <summary>R98 : de combien le défenseur désigné se décale vers l'intérieur (0 : centre du but ; 1 : poteau opposé).</summary>
    public double PartInterieur { get; }
    /// <summary>R99 : la part de l'écart en largeur à la ligne ballon-but retirée quand g = 1.</summary>
    public double PartResserrement { get; }
    /// <summary>R100 : l'écart à la ligne de tir en deçà duquel un défenseur vient s'y placer (borne comprise).</summary>
    public double RayonFermeture { get; }
    /// <summary>R100 : le nombre de fermeurs, en plus du défenseur désigné et du couvreur.</summary>
    public int NombreFermeurs { get; }
    /// <summary>R100 : la part de la demi-largeur du but, de chaque côté du centre, que les fermeurs ferment.</summary>
    public double PartCone { get; }
    /// <summary>R101 : la distance entre le point de cadrage et le couvreur, sur la ligne ballon-but.</summary>
    public double DistanceCouverture { get; }
    /// <summary>R97, tour 2 : la profondeur de la bande d'entrée (0 : entrée brusque).</summary>
    public double MargeEntree { get; }
    /// <summary>R100, tours 2 et 3 : de combien un fermeur peut descendre vers son but sous sa position visée.</summary>
    public double ReculMax { get; }
    /// <summary>R101, retouche du 14 : la part du chemin restant vers le point de marquage que le preneur d'un attaquant fait en plus, ballon à 16,5 m ou moins du but (0 : marquage ordinaire de R78 ; 1 : collé).</summary>
    public double PartPrise { get; }

    public ReglagesDeLAxe(LecteurDeReglages r)
    {
        DistanceDanger = PositifOuNul(r, "axe.distance_danger");
        PartInterieur = Part(r, "axe.part_interieur");
        PartResserrement = Part(r, "axe.part_resserrement");
        RayonFermeture = PositifOuNul(r, "axe.rayon_fermeture");
        double nombre = r.Demander("axe.nombre_fermeurs");
        if (!(nombre >= 0 && nombre <= 10 && nombre == (int)nombre))
            throw LecteurDeReglages.MauvaisReglage("axe.nombre_fermeurs", "un nombre entier de joueurs, de 0 à 10 (les défenseurs qui viennent sur la ligne de tir)");
        NombreFermeurs = (int)nombre;
        PartCone = Part(r, "axe.part_cone");
        DistanceCouverture = PositifOuNul(r, "axe.distance_couverture");
        MargeEntree = PositifOuNul(r, "axe.marge_entree");
        ReculMax = PositifOuNul(r, "axe.recul_max");
        PartPrise = Part(r, "axe.part_prise");
    }

    private static double PositifOuNul(LecteurDeReglages r, string nom)
    {
        double v = r.Demander(nom);
        if (!(v >= 0.0)) throw LecteurDeReglages.MauvaisReglage(nom, "une distance en mètres, positive ou nulle");
        return v;
    }

    private static double Part(LecteurDeReglages r, string nom)
    {
        double v = r.Demander(nom);
        if (!(v >= 0.0 && v <= 1.0)) throw LecteurDeReglages.MauvaisReglage(nom, "une part, de 0 à 1");
        return v;
    }
}
