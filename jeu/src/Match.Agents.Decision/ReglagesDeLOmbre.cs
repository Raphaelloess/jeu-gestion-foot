using Jeu.Match.Agents.Etat;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// Les deux valeurs de réglage de la fermeture des lignes (cycle 2.6, lot 1, R116 à R118, 2026-12-16). Elles ne sont pas
/// écrites dans le code : elles viennent de donnees/reglages/agents.json et se demandent ici, avant l'en-tête, que le lot
/// soit allumé ou non (une valeur du fichier jamais demandée serait listée « non lue » dans l'en-tête). Éteint, le lot ne
/// s'en sert pas. SANS SOURCE toutes les deux (points 1 et 2 de la spécification) : des valeurs de départ, reprises de
/// « marquage.rayon » et « marquage.distance ». Les autres valeurs que lit le lot existent déjà (« defense.distance_cadrage »,
/// « passe.vitesse_estimee », les « valeur.* » de R34, et la ligne lue au temps de 2.2f pour R118).
/// </summary>
public sealed class ReglagesDeLOmbre
{
    /// <summary>Les noms lus, ceux du tableau de la section 4 de la spécification.</summary>
    public static readonly IReadOnlyList<string> Lus = new[] { "ombre.rayon", "ombre.distance_receveur" };

    /// <summary>R116 : distance entre la place visée T et la partie tenable de la ligne, en deçà de laquelle la ligne « passe dans la zone » du joueur.</summary>
    public double Rayon { get; }

    /// <summary>R116, R118 : distance au point visé D en deçà de laquelle un défenseur ne se pose pas sur la ligne.</summary>
    public double DistanceReceveur { get; }

    public ReglagesDeLOmbre(LecteurDeReglages r)
    {
        Rayon = r.Demander("ombre.rayon");
        DistanceReceveur = r.Demander("ombre.distance_receveur");
        // Section 4 de la spécification : une valeur négative est refusée au chargement.
        if (!(Rayon >= 0.0))
            throw LecteurDeReglages.MauvaisReglage("ombre.rayon", "une distance en mètres, positive ou nulle (0 : personne n'a de ligne dans sa zone)");
        if (!(DistanceReceveur >= 0.0))
            throw LecteurDeReglages.MauvaisReglage("ombre.distance_receveur", "une distance en mètres, positive ou nulle");
    }
}
