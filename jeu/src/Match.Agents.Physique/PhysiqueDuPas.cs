using Jeu.Match.Agents.Etat;
using Jeu.Match.Contrat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Physique;

/// <summary>
/// Ce qui se passe réellement pendant un pas : la Physique reçoit les intentions et décide de leur
/// effet. VERSION 1 (tâche 1.1) : elle ne sait que deux choses.
/// 1. Refuser et compter une action impossible (règle 5 du contrat) : un événement
///    « anomalie_technique » par action refusée ; l'action n'a aucun effet, rien n'est corrigé.
/// 2. Laisser immobile ce qui l'est : un joueur à l'arrêt qui ne cherche pas à bouger, un ballon
///    arrêté au sol ou tenu par un porteur immobile.
/// Tout le reste (courir, frapper, contrôler, le ballon qui roule) n'est PAS construit : le match
/// s'arrête alors avec un message qui dit quelle tâche l'apportera. Rien n'est simulé à moitié.
/// </summary>
public sealed class PhysiqueDuPas
{
    public const string GenreAnomalie = "anomalie_technique";
    public const string IssueRefusee = "refusee";

    /// <summary>
    /// « reglages » : le passage vers les valeurs de réglage. La version 1 n'en lit aucune : aucune règle
    /// qu'elle applique n'en a besoin. Les mécanismes de la tâche 1.2a les demanderont ici, avant l'en-tête.
    /// </summary>
    public PhysiqueDuPas(LecteurDeReglages reglages) { _ = reglages; }

    /// <summary>
    /// Refuse dès la mise en place ce que cette version ne sait pas faire, avant que la moindre ligne
    /// du journal soit écrite.
    /// </summary>
    public static void VerifierLeDepart(EtatDuMatch etat)
    {
        foreach (JoueurSurLeTerrain j in etat.Joueurs)
            if (j.Vx != 0.0 || j.Vy != 0.0)
                throw PasEncoreConstruit($"Le joueur {j.Equipe}{j.Numero} part avec une vitesse", "le déplacement des joueurs", "1.2a");
        VerifierLeBallon(etat.Ballon);
    }

    /// <summary>
    /// Applique les intentions d'un pas (une par joueur, dans l'ordre de <see cref="EtatDuMatch.Joueurs"/>,
    /// décidées sur « photo ») et rend les événements du pas. Les flux « physique » et « arbitre » sont
    /// reçus ici pour que leur ordre de tirage soit fixé par la boucle (R3) ; la version 1 n'y tire rien.
    /// </summary>
    public IReadOnlyList<Evenement> Appliquer(EtatDuMatch etat, PhotoDeLInstant photo, IReadOnlyList<Intention> intentions, Hasard physique, Hasard arbitre)
    {
        if (intentions.Count != etat.Joueurs.Count)
            throw new InvalidOperationException("La Physique attend une intention par joueur présent.");
        var evenements = new List<Evenement>();

        for (int i = 0; i < intentions.Count; i++)
        {
            JoueurSurLeTerrain joueur = etat.Joueurs[i];
            Intention intention = intentions[i];
            // La trame dit ce que le joueur a TENTÉ, même refusé : l'anomalie dit pourquoi rien ne s'est passé.
            joueur.DernierMotif = intention.Deplacement.Motif;
            joueur.DernierGeste = intention.Geste?.Nom;

            ControleDesActions.Refus refus = ControleDesActions.Controler(photo, photo.Joueurs[i], intention);
            if (refus.RaisonDuDeplacement != null)
                evenements.Add(Anomalie(etat.Pas, joueur, "deplacement", refus.RaisonDuDeplacement));
            if (refus.RaisonDuGeste != null)
                evenements.Add(Anomalie(etat.Pas, joueur, intention.Geste!.Nom, refus.RaisonDuGeste));

            if (refus.RaisonDuGeste == null && intention.Geste != null)
                throw PasEncoreConstruit($"Le joueur {joueur.Equipe}{joueur.Numero} tente {intention.Geste.Nom}",
                    "l'exécution des gestes", intention.Geste.Nom is "TIRER" or "ARRETER" ? "1.4b" : "1.4a");

            // Un déplacement refusé n'a aucun effet : le joueur ne tente rien, il ne fait rien (règle 4).
            if (refus.RaisonDuDeplacement == null && VeutBouger(joueur, intention.Deplacement))
                throw PasEncoreConstruit($"Le joueur {joueur.Equipe}{joueur.Numero} veut se déplacer", "le déplacement des joueurs", "1.2a");
        }

        VerifierLeBallon(etat.Ballon);
        return evenements;
    }

    private static bool VeutBouger(JoueurSurLeTerrain j, Deplacement d) =>
        j.Vx != 0.0 || j.Vy != 0.0 || (d.Allure > 0.0 && (d.CibleX != j.X || d.CibleY != j.Y));

    private static void VerifierLeBallon(BallonSurLeTerrain b)
    {
        if (b.Etat == BallonSurLeTerrain.Mort)
            throw PasEncoreConstruit("Le ballon est mort", "les remises en jeu", "1.4a");
        if (b.Etat == BallonSurLeTerrain.Libre && (b.Vx != 0.0 || b.Vy != 0.0 || b.Vz != 0.0 || b.Hauteur != 0.0))
            throw PasEncoreConstruit("Le ballon est en mouvement ou en l'air", "la physique du ballon", "1.2a");
    }

    private static Evenement Anomalie(long pas, JoueurSurLeTerrain joueur, string action, string raison) => new()
    {
        Pas = pas,
        Genre = GenreAnomalie,
        Joueur = joueur.Numero,
        Equipe = joueur.Equipe,
        Position = Geometrie.EnCentimetres(joueur.X, joueur.Y),
        Issue = IssueRefusee,
        ChampsPropres = new[]
        {
            new Champ("action", Valeur.De(action)),
            new Champ("raison", Valeur.De(raison)),
        },
    };

    private static ErreurDEntree PasEncoreConstruit(string quoi, string mecanisme, string tache) =>
        new($"{quoi} : {mecanisme} n'est pas encore construit dans le moteur agents, version 1 (il arrive avec la tâche {tache}). " +
            "Rien n'est simulé à moitié : le match s'arrête ici.");
}
