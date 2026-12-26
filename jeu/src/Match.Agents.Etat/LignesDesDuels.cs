using Jeu.Match.Contrat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Les lignes « duel » et « faute » du journal (spécification, « Sortie : les événements du journal » ;
/// R81, R82, R85). Tâche 2.1 : elles peuvent être écrites et relues ; aucune règle ne les écrit avant les
/// tâches 2.3a (duel au sol), 2.3b (faute) et 2.4 (duel aérien). Elles sont rangées ici, dans l'état commun,
/// pour que la forme d'une ligne ne soit écrite qu'à un seul endroit.
///
/// Formes communes de la spécification : « equipe » est toujours l'équipe de « joueur » ; un joueur nommé
/// dans un champ propre l'est par son numéro seul, son équipe se déduit de la ligne ; vide = null.
/// </summary>
public static class LignesDesDuels
{
    public const string GenreDuel = "duel";
    public const string GenreFaute = "faute";

    public const string SorteSol = "sol";
    public const string SorteAerien = "aerien";

    public const string BallonGagne = "ballon_gagne";
    public const string DefenseurElimine = "defenseur_elimine";
    public const string IssueFaute = "faute";
    public const string TeteGagnee = "tete_gagnee";

    /// <summary>Les issues d'un duel au sol (R84) : le défenseur gagne le ballon, le porteur l'élimine, ou le porteur obtient la faute.</summary>
    public static readonly IReadOnlyList<string> IssuesAuSol = new[] { BallonGagne, DefenseurElimine, IssueFaute };

    public const string DeclencheurTacle = "tacle";
    public const string DeclencheurDribble = "dribble";
    public const string DeclencheurTacleEtDribble = "tacle_et_dribble";
    public const string DeclencheurTete = "tete";

    /// <summary>Ce qui fait naître un duel au sol (R81) : un tacle, un dribble, ou les deux au même pas, l'un visant l'autre.</summary>
    public static readonly IReadOnlyList<string> DeclencheursAuSol = new[] { DeclencheurTacle, DeclencheurDribble, DeclencheurTacleEtDribble };

    /// <summary>L'issue de la ligne « faute » : la seule suite d'une faute à ces étapes (R65 : pas de penalty avant l'étape 6).</summary>
    public const string CoupFranc = "coup_franc";

    /// <summary>
    /// La ligne d'un duel au sol (R81). « joueur » est le vainqueur : le défenseur si l'issue est
    /// « ballon_gagne », le porteur si elle est « defenseur_elimine » ou « faute » (il obtient le coup
    /// franc). « x ; y » : le lieu du duel, la position du porteur dans l'état du pas (R81), en mètres.
    /// Une faute ne naît que d'un tacle (R82) : l'issue « faute » avec le déclencheur « dribble » est refusée, sauf si
    /// « fauteSurDribble » est vrai (R172, chantier 5, éteinte dans le jeu : un dribble seul peut finir en faute du défenseur).
    /// « enRetard » (R226, lot 24, éteinte dans le jeu) : le tacle a été lancé au pas où le porteur frappait ; la ligne porte
    /// alors le champ « en_retard », vrai. Seule une faute née d'un tacle peut l'être ; sans lui, la ligne est celle d'avant.
    /// </summary>
    public static Evenement DuelAuSol(long pas, JoueurSurLeTerrain porteur, JoueurSurLeTerrain defenseur, string declencheur, string issue, double x, double y,
        bool fauteSurDribble = false, bool enRetard = false)
    {
        if (enRetard && (issue != IssueFaute || declencheur != DeclencheurTacle))
            throw new ArgumentException($"Un duel « en retard » (R226) est un tacle seul qui finit en faute : déclencheur « {DeclencheurTacle} », issue « {IssueFaute} ». Reçu : déclencheur « {declencheur} », issue « {issue} ».");
        if (!IssuesAuSol.Contains(issue))
            throw new ArgumentException($"L'issue d'un duel au sol doit être l'une de : {string.Join(", ", IssuesAuSol)}. Reçu : « {issue} ».");
        if (!DeclencheursAuSol.Contains(declencheur))
            throw new ArgumentException($"Le déclencheur d'un duel au sol doit être l'un de : {string.Join(", ", DeclencheursAuSol)}. Reçu : « {declencheur} ».");
        if (porteur.Equipe == defenseur.Equipe)
            throw new ArgumentException($"Le porteur ({porteur.Equipe}{porteur.Numero}) et le défenseur ({defenseur.Equipe}{defenseur.Numero}) d'un duel sont d'équipes opposées.");
        if (issue == IssueFaute && declencheur == DeclencheurDribble && !fauteSurDribble)
            throw new ArgumentException("Une faute ne naît que d'un tacle (R82) : un duel de déclencheur « dribble » ne peut pas avoir l'issue « faute ».");

        bool leDefenseurGagne = issue == BallonGagne;
        JoueurSurLeTerrain vainqueur = leDefenseurGagne ? defenseur : porteur;
        JoueurSurLeTerrain perdant = leDefenseurGagne ? porteur : defenseur;
        Evenement ligne = Duel(pas, vainqueur, perdant, SorteSol, porteur.Numero, defenseur.Numero, declencheur, issue, x, y);
        if (!enRetard) return ligne;
        return new Evenement
        {
            Pas = ligne.Pas,
            Genre = ligne.Genre,
            Joueur = ligne.Joueur,
            Equipe = ligne.Equipe,
            Position = ligne.Position,
            Issue = ligne.Issue,
            ChampsPropres = ligne.ChampsPropres.Append(new Champ(ChampEnRetard, Valeur.De(true))).ToArray(),
        };
    }

    /// <summary>R226 (lot 24) : le champ propre de la ligne « duel » d'un tacle en retard.</summary>
    public const string ChampEnRetard = "en_retard";

    /// <summary>
    /// La ligne d'un duel aérien (R85) : « joueur » est le vainqueur, l'issue « tete_gagnee », le déclencheur
    /// « tete ». « x ; y » : la position au sol du ballon au point du duel. « porteur » et « defenseur »
    /// sont vides : personne ne tient le ballon.
    /// </summary>
    public static Evenement DuelAerien(long pas, JoueurSurLeTerrain vainqueur, JoueurSurLeTerrain perdant, double x, double y)
    {
        if (vainqueur.Equipe == perdant.Equipe)
            throw new ArgumentException($"Le vainqueur ({vainqueur.Equipe}{vainqueur.Numero}) et le perdant ({perdant.Equipe}{perdant.Numero}) d'un duel sont d'équipes opposées.");
        return Duel(pas, vainqueur, perdant, SorteAerien, null, null, DeclencheurTete, TeteGagnee, x, y);
    }

    private static Evenement Duel(long pas, JoueurSurLeTerrain vainqueur, JoueurSurLeTerrain perdant, string sorte, int? porteur, int? defenseur,
        string declencheur, string issue, double x, double y) => new()
    {
        Pas = pas,
        Genre = GenreDuel,
        Joueur = vainqueur.Numero,
        Equipe = vainqueur.Equipe,
        Position = Geometrie.EnCentimetres(x, y),
        Issue = issue,
        ChampsPropres = new[]
        {
            new Champ("sorte", Valeur.De(sorte)),
            new Champ("perdant", Valeur.De(perdant.Numero)),
            new Champ("porteur", Valeur.EntierOuNul(porteur)),
            new Champ("defenseur", Valeur.EntierOuNul(defenseur)),
            new Champ("declencheur", Valeur.De(declencheur)),
        },
    };

    /// <summary>
    /// La ligne d'une faute (R82) : « joueur » est le fautif, « equipe » la sienne, « victime » le numéro du
    /// joueur de l'autre équipe qui la subit. « x ; y » : le lieu de la faute, la position de la victime
    /// dans l'état du pas. Issue : « coup_franc ». « retenue » (R241, lot 32, éteinte dans le jeu) : la faute est un contact sans tacle ; la ligne
    /// porte alors le champ « retenue », vrai ; sans lui, la ligne est celle d'avant.
    /// </summary>
    public static Evenement Faute(long pas, JoueurSurLeTerrain fautif, JoueurSurLeTerrain victime, double x, double y, bool retenue = false)
    {
        if (fautif.Equipe == victime.Equipe)
            throw new ArgumentException($"Le fautif ({fautif.Equipe}{fautif.Numero}) et la victime ({victime.Equipe}{victime.Numero}) d'une faute sont d'équipes opposées.");
        return new Evenement
        {
            Pas = pas,
            Genre = GenreFaute,
            Joueur = fautif.Numero,
            Equipe = fautif.Equipe,
            Position = Geometrie.EnCentimetres(x, y),
            Issue = CoupFranc,
            ChampsPropres = retenue
                ? new[] { new Champ("victime", Valeur.De(victime.Numero)), new Champ(ChampRetenue, Valeur.De(true)) }
                : new[] { new Champ("victime", Valeur.De(victime.Numero)) },
        };
    }

    /// <summary>R241 (lot 32) : le champ propre de la ligne « faute » d'une retenue (contact sans tacle) ; absent des autres fautes.</summary>
    public const string ChampRetenue = "retenue";
}
