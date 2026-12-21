namespace Jeu.Progression;

/// <summary>Les quatre familles de la loi de variation (spec progression, section 1). Pas de courbe par poste (P7).</summary>
public enum Famille { Vit, Endu, Tech, Ment }

/// <summary>
/// Les attributs que la progression fait varier, avec leur famille. Les noms sont ceux du modèle 4.1 et les noms
/// réservés du chapitre 3, recopiés tels quels : aucun n'est ajouté ni renommé. Hors loi : taille, pied, gardien,
/// numéro ; pied_faible suit sa propre règle (P22).
/// </summary>
public static class Attributs
{
    public static readonly string[] Vit = { "vitesse", "acceleration", "detente", "reflexes" };
    public static readonly string[] Endu = { "volume_de_course" };
    public static readonly string[] Tech = { "passe", "tir", "controle", "dribble", "tacle", "timing", "jeu_au_pied", "jeu_haut" };
    public static readonly string[] Ment =
    {
        "vision", "qualite_decision", "sang_froid", "anticipation", "placement_defensif", "placement_offensif",
        "discipline", "creativite", "intelligence_tactique",
    };

    /// <summary>Les vingt-deux attributs des quatre familles, dans un ordre fixe : celui de l'état du joueur.</summary>
    public static readonly string[] Tous = Vit.Concat(Endu).Concat(Tech).Concat(Ment).ToArray();

    public const string PiedFaible = "pied_faible";

    /// <summary>Les trois attributs que les coups de pied arrêtés entraînent (P16, tableau : « passe, tir, timing seulement »).</summary>
    public static readonly string[] EntrainesParLesCoupsDePiedArretes = { "passe", "tir", "timing" };

    /// <summary>Les deux attributs mentaux que la fatigue abîme au match (P27).</summary>
    public static readonly string[] MentauxSensiblesALaFatigue = { "sang_froid", "qualite_decision" };

    private static readonly Famille[] _familles = Tous.Select(FamilleParNom).ToArray();

    public static int Nombre => Tous.Length;

    public static Famille FamilleDe(int indice) => _familles[indice];

    public static int Indice(string nom)
    {
        int i = Array.IndexOf(Tous, nom);
        if (i < 0) throw new ArgumentException($"« {nom} » n'est pas un attribut d'une des quatre familles de la progression.");
        return i;
    }

    public static bool Existe(string nom) => Array.IndexOf(Tous, nom) >= 0;

    private static Famille FamilleParNom(string nom) =>
        Vit.Contains(nom) ? Famille.Vit : Endu.Contains(nom) ? Famille.Endu : Tech.Contains(nom) ? Famille.Tech : Famille.Ment;

    public static string NomDeFamille(Famille f) => f switch
    {
        Famille.Vit => "VIT",
        Famille.Endu => "ENDU",
        Famille.Tech => "TECH",
        _ => "MENT",
    };

    /// <summary>Les indices des attributs d'une famille.</summary>
    public static int[] IndicesDe(Famille f) => Enumerable.Range(0, Nombre).Where(i => _familles[i] == f).ToArray();
}
