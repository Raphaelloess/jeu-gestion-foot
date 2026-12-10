using Jeu.Match.Contrat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Un joueur sur le terrain. Positions et vitesses dans le repère du terrain du journal, en mètres et
/// en mètres par seconde. Seule la Physique (et la mise en place) les change : la Décision ne voit que
/// la photo de l'instant (<see cref="PhotoDeLInstant"/>).
/// </summary>
public sealed class JoueurSurLeTerrain
{
    public required string Equipe { get; init; }
    public required int Numero { get; init; }

    /// <summary>L'emplacement de 1 à 11 qu'il occupe dans la tactique, ou rien si l'équipe n'en a pas.</summary>
    public required int? Emplacement { get; init; }

    /// <summary>Le gardien de l'équipe (champ « gardien » de son fichier d'équipe).</summary>
    public required bool EstGardien { get; init; }

    /// <summary>Ses qualités, telles que le fichier d'équipe les donne.</summary>
    public required Valeur Qualites { get; init; }

    /// <summary>Les écarts aux qualités imposés par une situation de test (« sauf écart écrit ») : un objet, souvent vide.</summary>
    public required Valeur Ecarts { get; init; }

    public double X { get; set; }
    public double Y { get; set; }
    public double Vx { get; set; }
    public double Vy { get; set; }

    /// <summary>Ce qu'il a tenté au dernier pas, pour la trame : son motif (ou rien) et le nom de son geste (ou rien).</summary>
    public string? DernierMotif { get; set; }
    public string? DernierGeste { get; set; }
}

/// <summary>
/// Le ballon. « Etat » : « tenu », « libre » ou « mort » (R11). Un ballon tenu est à la position de son porteur.
/// « absent » n'est pas un état de jeu : c'est une situation de test écrite sans ballon (S01). La trame du
/// journal exige un ballon ; il y est alors écrit « absent », au centre, et aucune règle ne le regarde.
/// </summary>
public sealed class BallonSurLeTerrain
{
    public const string Tenu = "tenu";
    public const string Libre = "libre";
    public const string Mort = "mort";
    public const string Absent = "absent";

    public required string Etat { get; set; }
    public JoueurSurLeTerrain? Porteur { get; set; }
    public double X { get; set; }
    public double Y { get; set; }
    public double Hauteur { get; set; }
    public double Vx { get; set; }
    public double Vy { get; set; }
    public double Vz { get; set; }

    /// <summary>
    /// Le nombre de retombées au sol depuis que ce ballon est libre (R14) : il rebondit aux premières,
    /// puis roule. Seule la Physique le change. Une frappe (tâche 1.4a) le remettra à zéro.
    /// </summary>
    public int Retombees { get; set; }

    /// <summary>
    /// Vrai quand une situation de test déplace elle-même le ballon (S04) : c'est le fichier qui le
    /// porte, pas la physique. Personne ne court alors vers lui et personne ne le contrôle (tâche 1.4a).
    /// Posé par la boucle en lisant la situation ; toujours faux dans un match.
    /// </summary>
    public bool PorteParLaSituation { get; set; }

    /// <summary>La remise en jeu attendue d'un ballon mort (sorte et équipe), telle que la situation l'écrit ; rien sinon.</summary>
    public Valeur? Remise { get; set; }
}

/// <summary>
/// L'état du match : le terrain, les joueurs présents, le ballon, la possession. Les joueurs sont
/// rangés une fois pour toutes : équipe A puis équipe B, numéros croissants. C'est l'ordre des tirages
/// de hasard dans un pas (R3) et l'ordre d'écriture dans la trame.
/// </summary>
public sealed class EtatDuMatch
{
    public EtatDuMatch(double longueur, double largeur, IEnumerable<JoueurSurLeTerrain> joueurs, BallonSurLeTerrain ballon, string? possession)
    {
        Longueur = longueur;
        Largeur = largeur;
        Joueurs = joueurs
            .OrderBy(j => j.Equipe, StringComparer.Ordinal)
            .ThenBy(j => j.Numero)
            .ToArray();
        Ballon = ballon;
        Possession = possession;
    }

    /// <summary>Le pas dont cet état est la fin. 0 : la mise en place, avant tout pas joué.</summary>
    public long Pas { get; set; }

    /// <summary>Longueur et largeur du terrain, en mètres.</summary>
    public double Longueur { get; }
    public double Largeur { get; }

    public IReadOnlyList<JoueurSurLeTerrain> Joueurs { get; }
    public BallonSurLeTerrain Ballon { get; }

    /// <summary>« A », « B », ou rien : l'équipe en possession.</summary>
    public string? Possession { get; set; }

    /// <summary>
    /// La photo de l'instant, en lecture seule, sur laquelle les vingt-deux joueurs décident (règle 3 du
    /// contrat) : aucun joueur ne voit ce qu'un autre vient de décider au même pas.
    /// </summary>
    public PhotoDeLInstant Photographier()
    {
        var joueurs = new JoueurVu[Joueurs.Count];
        for (int i = 0; i < joueurs.Length; i++)
        {
            JoueurSurLeTerrain j = Joueurs[i];
            joueurs[i] = new JoueurVu(j.Equipe, j.Numero, j.Emplacement, j.EstGardien, j.Qualites, j.Ecarts, j.X, j.Y, j.Vx, j.Vy);
        }
        BallonSurLeTerrain b = Ballon;
        var ballon = new BallonVu(b.Etat, b.Porteur?.Equipe, b.Porteur?.Numero, b.X, b.Y, b.Hauteur, b.Vx, b.Vy, b.Vz);
        return new PhotoDeLInstant(Pas, Longueur, Largeur, joueurs, ballon, Possession);
    }

    /// <summary>
    /// La trame de la fin du pas : positions réelles (jamais visées), et, en champs ajoutés (demande 3),
    /// le motif et le geste de chaque joueur, l'état et le porteur du ballon.
    /// </summary>
    public Trame EnTrame()
    {
        var a = new List<JoueurDeTrame>();
        var b = new List<JoueurDeTrame>();
        foreach (JoueurSurLeTerrain j in Joueurs)
        {
            var joueur = new JoueurDeTrame(j.Numero, Geometrie.EnCentimetres(j.X, j.Y), new[]
            {
                new Champ("motif", Valeur.TexteOuNul(j.DernierMotif)),
                new Champ("geste", Valeur.TexteOuNul(j.DernierGeste)),
            });
            (j.Equipe == Evenement.EquipeA ? a : b).Add(joueur);
        }
        Valeur porteur = Ballon.Porteur == null
            ? Valeur.Nul
            : Valeur.Objet(new[]
            {
                new Champ("equipe", Valeur.De(Ballon.Porteur.Equipe)),
                new Champ("numero", Valeur.De(Ballon.Porteur.Numero)),
            });
        return new Trame
        {
            Pas = Pas,
            Ballon = new BallonDeTrame(Geometrie.EnCentimetres(Ballon.X, Ballon.Y), Geometrie.EnCentimetres(Ballon.Hauteur), new[]
            {
                new Champ("etat", Valeur.De(Ballon.Etat)),
                new Champ("porteur", porteur),
            }),
            JoueursA = a,
            JoueursB = b,
        };
    }
}
