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
/// Une passe, un centre, un dégagement ou un tir dont l'issue n'est pas encore connue (plan technique,
/// « Ce que la Décision voit de ce que la Physique retient »). Un tir en vol est une frappe de genre
/// « tir ». Seule la Physique l'écrit ; elle y ajoute ce qu'elle seule lit (signalements, détail du tir).
/// </summary>
public record FrappeEnCours(
    string Genre, JoueurSurLeTerrain Passeur, long Pas, double X0, double Y0, JoueurSurLeTerrain? Vise,
    double PointX, double PointY, string Trajectoire);

/// <summary>La remise attendue pendant un ballon mort (R65, R66) : sorte, équipe, lieu, pas du ballon mort, tireur désigné (ou rien).</summary>
public sealed record RemiseAttendue(string Sorte, string? Equipe, double X, double Y, long Pas, JoueurSurLeTerrain? Tireur);

/// <summary>La remise à jouer (R67) : le tireur tient le ballon, et sa prochaine passe portera cette sorte.</summary>
public sealed record RemiseAJouer(string Sorte, JoueurSurLeTerrain Tireur);

/// <summary>L'obtention du ballon par son porteur : à quel pas, à quel endroit (R31, R71).</summary>
public sealed record ObtentionDuBallon(JoueurSurLeTerrain Porteur, long Pas, double X, double Y);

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

    // ---- Ce que la Physique retient et que la Décision doit voir (plan technique, ajout du 2026-12-10).
    // Un seul exemplaire, ici. Seule la Physique écrit ces faits (et la mise en place, au départ) ; la
    // photo les recopie. Ils n'entrent ni dans la trame ni dans le journal : aucune empreinte n'en dépend.

    /// <summary>Le sens d'attaque de l'équipe A : +1 vers les x croissants, −1 sinon. B attaque dans l'autre sens. +1 dans une situation (« Conventions communes »).</summary>
    public int SensDeA { get; set; } = +1;

    /// <summary>Le numéro de la période en cours : 1 ou 2.</summary>
    public int Periode { get; set; } = 1;

    /// <summary>Vrai quand la période s'est terminée (R4).</summary>
    public bool PeriodeFinie { get; set; }

    /// <summary>La frappe en cours, ou rien.</summary>
    public FrappeEnCours? Frappe { get; set; }

    /// <summary>La remise attendue pendant un ballon mort, ou rien.</summary>
    public RemiseAttendue? RemiseAttendue { get; set; }

    /// <summary>La remise à jouer quand le tireur tient le ballon, ou rien.</summary>
    public RemiseAJouer? RemiseAJouer { get; set; }

    /// <summary>La dernière obtention du ballon ; elle ne vaut que tant que ce joueur le tient.</summary>
    public ObtentionDuBallon? Obtention { get; set; }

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
        // La remise d'un ballon mort au pas 0, écrite par la situation, se voit avant que la Physique ait désigné son tireur.
        RemiseVue? attendue = RemiseAttendue != null
            ? new RemiseVue(RemiseAttendue.Sorte, RemiseAttendue.Equipe, RemiseAttendue.X, RemiseAttendue.Y, RemiseAttendue.Pas, RemiseAttendue.Tireur?.Numero)
            : b.Etat == BallonSurLeTerrain.Mort && b.Remise != null && !PeriodeFinie
                ? new RemiseVue(MiseEnPlace.Champ(b.Remise, "sorte").EnTexte(), MiseEnPlace.Champ(b.Remise, "equipe").EnTexte(), b.X, b.Y, Pas, null)
                : null;
        bool tenu = b.Etat == BallonSurLeTerrain.Tenu && b.Porteur != null;
        return new PhotoDeLInstant(Pas, Longueur, Largeur, joueurs, ballon, Possession)
        {
            SensDeA = SensDeA,
            Periode = Periode,
            PeriodeFinie = PeriodeFinie,
            Frappe = Frappe == null ? null
                : new FrappeVue(Frappe.Genre, Frappe.Passeur.Equipe, Frappe.Passeur.Numero, Frappe.Pas, Frappe.Vise?.Numero, Frappe.PointX, Frappe.PointY, Frappe.Trajectoire),
            RemiseAttendue = attendue,
            RemiseAJouer = tenu && RemiseAJouer != null && ReferenceEquals(RemiseAJouer.Tireur, b.Porteur)
                ? new RemiseAJouerVue(RemiseAJouer.Sorte, RemiseAJouer.Tireur.Equipe, RemiseAJouer.Tireur.Numero) : null,
            Obtention = tenu && Obtention != null && ReferenceEquals(Obtention.Porteur, b.Porteur)
                ? new ObtentionVue(Obtention.Pas, Obtention.X, Obtention.Y) : null,
        };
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
