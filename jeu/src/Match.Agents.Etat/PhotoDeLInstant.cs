using Jeu.Noyau;

namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Un joueur tel que la Décision le voit : une copie, en lecture seule. Ce que le joueur PERÇOIT de
/// cette photo (portée de vue, partenaires vus) est l'affaire de la Décision.
/// </summary>
public sealed record JoueurVu(
    string Equipe, int Numero, int? Emplacement, bool EstGardien, Valeur Qualites, Valeur Ecarts,
    double X, double Y, double Vx, double Vy)
{
    /// <summary>Un attribut (0 à 100, ou la taille en centimètres) : l'écart de la situation s'il y en a un, sinon le fichier d'équipe.</summary>
    public long Attribut(string nom)
    {
        Valeur? v = Ecarts.Chercher(nom) ?? Qualites.Chercher(nom);
        return v?.EnEntier() ?? throw new InvalidOperationException($"Le joueur {Numero} de l'équipe {Equipe} n'a pas d'attribut « {nom} ».");
    }
}

/// <summary>Le ballon tel que la Décision le voit. Le porteur est désigné par son équipe et son numéro.</summary>
public sealed record BallonVu(
    string Etat, string? EquipeDuPorteur, int? NumeroDuPorteur,
    double X, double Y, double Hauteur, double Vx, double Vy, double Vz);

/// <summary>
/// La photo de l'instant : l'état de la fin du pas précédent, figé, que tous les joueurs reçoivent au
/// même pas. Rien de ce qu'elle contient ne peut être changé par celui qui la lit (règle 2 du contrat).
/// </summary>
public sealed record PhotoDeLInstant(
    long Pas, double Longueur, double Largeur, IReadOnlyList<JoueurVu> Joueurs, BallonVu Ballon, string? Possession)
{
    /// <summary>Vrai si ce joueur tient le ballon.</summary>
    public bool EstPorteur(JoueurVu joueur) =>
        Ballon.Etat == BallonSurLeTerrain.Tenu && Ballon.EquipeDuPorteur == joueur.Equipe && Ballon.NumeroDuPorteur == joueur.Numero;
}

/// <summary>
/// Ce que la Décision (module Match.Agents.Decision, `tech-moteur-ia`) offre à la boucle : pour un
/// joueur, sur la photo de l'instant, une intention. « Flux » est le flux de hasard « decision » du
/// match (R3) ; la boucle interroge les joueurs dans l'ordre A puis B, numéros croissants.
/// </summary>
public interface IDecision
{
    Intention Decider(PhotoDeLInstant photo, JoueurVu joueur, Hasard flux);
}
