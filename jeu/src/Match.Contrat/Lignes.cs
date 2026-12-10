using Jeu.Noyau;

namespace Jeu.Match.Contrat;

/// <summary>Une ligne du journal. Quatre sortes, reconnues dans le fichier par leur champ « type ».</summary>
public abstract class LigneDuJournal
{
    private static readonly Champ[] Aucun = Array.Empty<Champ>();

    /// <summary>Raccourci pour « pas de champ ajouté ».</summary>
    public static IReadOnlyList<Champ> AucunChamp => Aucun;
}

public sealed record MoteurDEntete(string Nom, int Version);

/// <summary>Un joueur dans l'en-tête : son numéro, puis ce que le moteur veut ajouter.</summary>
public sealed record JoueurDEntete(int Numero, IReadOnlyList<Champ> ChampsAjoutes);

/// <summary>
/// Une équipe dans l'en-tête. « ChampsAjoutes » est la place des champs qu'un moteur ajoute
/// (plus tard : gardien, ligne_defensive, meneur_ligne, ligne_du_milieu).
/// </summary>
public sealed record EquipeDEntete(string Nom, IReadOnlyList<JoueurDEntete> Joueurs, IReadOnlyList<Champ> ChampsAjoutes);

public sealed record EmpreintesDEntete(string Reglages, string Equipes, string Tactiques, string Conditions);

public sealed class Entete : LigneDuJournal
{
    public const string FormatAttendu = "journal-de-match";

    /// <summary>Le numéro de version de l'enveloppe que ce code sait écrire et lire.</summary>
    public const int VersionDuFormat = 1;

    public required string Format { get; init; }
    public required int VersionFormat { get; init; }
    public required MoteurDEntete Moteur { get; init; }
    public required long Graine { get; init; }
    public required int PasParSeconde { get; init; }
    public required Terrain Terrain { get; init; }
    public required EquipeDEntete EquipeA { get; init; }
    public required EquipeDEntete EquipeB { get; init; }

    /// <summary>« continues », « par_zone » ou « aucune ».</summary>
    public required string Fournit { get; init; }

    public required IReadOnlyList<string> ReglagesTactiquesNonLus { get; init; }
    public required EmpreintesDEntete Empreintes { get; init; }

    /// <summary>Les champs qu'un moteur ajoute à l'en-tête (plus tard : carte_de_valeur).</summary>
    public IReadOnlyList<Champ> ChampsAjoutes { get; init; } = AucunChamp;

    /// <summary>
    /// Fabrique l'en-tête d'un match : tout ce qui est commun aux moteurs est rempli ici, à partir de
    /// l'entrée. Le moteur ne fournit que ce qui lui est propre.
    /// </summary>
    public static Entete PourUnMatch(
        IMoteurDeMatch moteur,
        EntreeDuMatch entree,
        int pasParSeconde,
        string fournit,
        IReadOnlyList<string> reglagesTactiquesNonLus,
        IReadOnlyList<Champ>? champsAjoutes = null,
        IReadOnlyList<Champ>? champsAjoutesEquipeA = null,
        IReadOnlyList<Champ>? champsAjoutesEquipeB = null)
    {
        return new Entete
        {
            Format = FormatAttendu,
            VersionFormat = VersionDuFormat,
            Moteur = new MoteurDEntete(moteur.Nom, moteur.Version),
            Graine = entree.Graine,
            PasParSeconde = pasParSeconde,
            Terrain = entree.Conditions.Terrain,
            EquipeA = EquipePour(entree.Equipes.A, champsAjoutesEquipeA),
            EquipeB = EquipePour(entree.Equipes.B, champsAjoutesEquipeB),
            Fournit = fournit,
            ReglagesTactiquesNonLus = reglagesTactiquesNonLus,
            Empreintes = EmpreintesDesEntrees.Calculer(entree),
            ChampsAjoutes = champsAjoutes ?? AucunChamp,
        };
    }

    private static EquipeDEntete EquipePour(EquipeDuMatch equipe, IReadOnlyList<Champ>? ajoutes) =>
        new(equipe.Nom,
            equipe.Joueurs.Select(j => new JoueurDEntete(j.Numero, AucunChamp)).ToArray(),
            ajoutes ?? AucunChamp);
}

/// <summary>Le ballon dans une trame. « ChampsAjoutes » : plus tard, son état et le numéro du porteur.</summary>
public sealed record BallonDeTrame(PointCm Position, long HauteurCm, IReadOnlyList<Champ> ChampsAjoutes);

/// <summary>Un joueur dans une trame : un objet par joueur. « ChampsAjoutes » : plus tard, son motif et son geste.</summary>
public sealed record JoueurDeTrame(int Numero, PointCm Position, IReadOnlyList<Champ> ChampsAjoutes);

/// <summary>Les positions à un pas de décision.</summary>
public sealed class Trame : LigneDuJournal
{
    public required long Pas { get; init; }
    public required BallonDeTrame Ballon { get; init; }
    public required IReadOnlyList<JoueurDeTrame> JoueursA { get; init; }
    public required IReadOnlyList<JoueurDeTrame> JoueursB { get; init; }

    /// <summary>
    /// Les champs qu'un moteur ajoute à la trame elle-même, à côté du ballon et des joueurs.
    /// Sans cette place, le lecteur les jetait en silence et relire puis réécrire perdait de l'information.
    /// </summary>
    public IReadOnlyList<Champ> ChampsAjoutes { get; init; } = AucunChamp;
}

/// <summary>
/// Un événement. Les champs communs, puis les champs propres au genre, fixés par la Conception.
/// Un champ propre peut être un nombre, un texte, un objet, une liste ou « null ».
/// Un événement à issue différée porte le pas de son début et un champ propre « pas_fin » : il est
/// écrit quand son issue est connue. Les événements n'arrivent donc PAS dans l'ordre des pas.
/// </summary>
public sealed class Evenement : LigneDuJournal
{
    public const string EquipeA = "A";
    public const string EquipeB = "B";

    public required long Pas { get; init; }
    public required string Genre { get; init; }

    /// <summary>Le numéro du joueur, ou rien si l'événement ne concerne aucun joueur.</summary>
    public int? Joueur { get; init; }

    /// <summary>« A », « B », ou rien. Les deux équipes peuvent avoir les mêmes numéros.</summary>
    public string? Equipe { get; init; }

    public PointCm? Position { get; init; }
    public string? Issue { get; init; }
    public IReadOnlyList<Champ> ChampsPropres { get; init; } = AucunChamp;

    /// <summary>Le champ propre de ce nom, ou rien s'il n'y est pas.</summary>
    public Valeur? ChampPropre(string nom)
    {
        foreach (Champ c in ChampsPropres)
            if (string.Equals(c.Nom, nom, StringComparison.Ordinal)) return c.Valeur;
        return null;
    }
}

/// <summary>La dernière ligne : les comptes et l'empreinte du match. Écrite par le contrat, jamais par un moteur.</summary>
public sealed class Fin : LigneDuJournal
{
    /// <summary>Le dernier pas simulé.</summary>
    public required long Pas { get; init; }
    public required long Trames { get; init; }
    public required long Evenements { get; init; }
    public required string Empreinte { get; init; }
}
