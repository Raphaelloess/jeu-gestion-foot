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

/// <summary>La frappe en cours telle que la Décision la voit : genre (« passe », « centre », « degagement », « tir »), frappeur, pas de la frappe, partenaire visé, point visé, trajectoire.</summary>
public sealed record FrappeVue(string Genre, string Equipe, int Numero, long Pas, int? NumeroVise, double PointX, double PointY, string Trajectoire);

/// <summary>La remise attendue pendant un ballon mort : sorte, équipe qui remet, lieu, pas du ballon mort, tireur désigné (ou rien).</summary>
public sealed record RemiseVue(string Sorte, string? Equipe, double X, double Y, long Pas, int? NumeroDuTireur);

/// <summary>La remise à jouer : le tireur tient le ballon (R50, R67, R71).</summary>
public sealed record RemiseAJouerVue(string Sorte, string Equipe, int NumeroDuTireur);

/// <summary>L'obtention du ballon par le porteur actuel : à quel pas, à quel endroit (R31, R71).</summary>
public sealed record ObtentionVue(long Pas, double X, double Y);

/// <summary>
/// La photo de l'instant : l'état de la fin du pas précédent, figé, que tous les joueurs reçoivent au
/// même pas. Rien de ce qu'elle contient ne peut être changé par celui qui la lit (règle 2 du contrat).
/// </summary>
public sealed record PhotoDeLInstant(
    long Pas, double Longueur, double Largeur, IReadOnlyList<JoueurVu> Joueurs, BallonVu Ballon, string? Possession)
{
    // Ce que la Physique retient et que la Décision voit (plan technique, ajout du 2026-12-10) : des
    // copies en lecture seule, absentes de la trame et du journal.

    /// <summary>Le sens d'attaque de l'équipe A : +1 vers les x croissants, −1 sinon.</summary>
    public int SensDeA { get; init; } = +1;

    /// <summary>Le numéro de la période en cours.</summary>
    public int Periode { get; init; } = 1;

    /// <summary>Vrai quand la période est finie (R18 : aucune ligne « phase » alors).</summary>
    public bool PeriodeFinie { get; init; }

    public FrappeVue? Frappe { get; init; }
    public RemiseVue? RemiseAttendue { get; init; }
    public RemiseAJouerVue? RemiseAJouer { get; init; }

    /// <summary>L'obtention du ballon par son porteur ; rien si le ballon n'est pas tenu.</summary>
    public ObtentionVue? Obtention { get; init; }

    /// <summary>Le sens d'attaque d'une équipe (Notations) : +1 vers les x croissants, −1 vers les x décroissants.</summary>
    public int SensDe(string equipe) => equipe == "A" ? SensDeA : -SensDeA;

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
