using Jeu.Donnees;
using Jeu.Match.Contrat;
using Jeu.Noyau;

namespace Jeu.Commande;

/// <summary>
/// Ce qui précède tout match, pour les commandes match, rejouer et lot : choisir le moteur et le
/// scénario (par une option, sinon par donnees/par-defaut.json), lire les fichiers par le module
/// Données, et fabriquer l'entrée du match. Rien n'est choisi en silence : « AfficherLeChoix » le dit.
/// </summary>
public sealed class PreparationDuMatch
{
    public const string OptionMoteur = "--moteur";
    public const string OptionScenario = "--scenario";

    public required IMoteurDeMatch Moteur { get; init; }
    public required string Scenario { get; init; }
    public required bool MoteurParDefaut { get; init; }
    public required bool ScenarioParDefaut { get; init; }
    public required EquipesDuMatch Equipes { get; init; }
    public required ConditionsDuMatch Conditions { get; init; }
    public required ReglagesDuMoteur Reglages { get; init; }

    /// <summary>Le fichier de réglages lu, tel qu'il s'affiche (relatif à jeu/).</summary>
    public required string FichierDesReglages { get; init; }

    /// <summary>L'exemple montré quand l'appelant n'est pas une commande (les tests, par exemple).</summary>
    public const string ExempleParDefaut = "./simu match --graine 42";

    /// <summary>« exemple » est la ligne d'exemple de la commande qui appelle : un message d'erreur doit montrer la commande que la personne a tapée, pas une autre.</summary>
    public static PreparationDuMatch Preparer(Contexte contexte, Arguments arguments, string exemple) =>
        Preparer(contexte.Racine, arguments.Valeur(OptionMoteur), arguments.Valeur(OptionScenario), exemple);

    /// <summary>
    /// Le scénario d'un outil de mesure (donnees/mesure/, ex. « differencie ») : mêmes équipes, tactiques et réglages que pour un
    /// match ordinaire, le moteur à agents, et rien du jeu ne change.
    /// </summary>
    public static PreparationDuMatch PreparerUnScenarioDeMesure(string racine, string scenario, string exemple) =>
        Preparer(racine, Jeu.Match.Agents.MoteurAgents.NomDuMoteur, scenario, exemple, deMesure: true);

    public static PreparationDuMatch Preparer(string racine, string? moteurDemande, string? scenarioDemande, string exemple = ExempleParDefaut, bool deMesure = false)
    {
        var donnees = new DonneesDuJeu(racine);
        ParDefautLu? parDefaut = moteurDemande == null || scenarioDemande == null ? donnees.LireParDefaut() : null;

        string nomDuMoteur = moteurDemande ?? parDefaut!.Moteur;
        IMoteurDeMatch moteur = Moteurs.Trouver(nomDuMoteur,
            moteurDemande != null ? "demandé par " + OptionMoteur : "écrit dans " + DonneesDuJeu.FichierParDefaut, exemple);

        string scenario = scenarioDemande ?? parDefaut!.Scenario;
        IReadOnlyList<string> scenarios = deMesure ? donnees.ScenariosDeMesure() : donnees.Scenarios(moteur.Nom);
        if (!scenarios.Contains(scenario))
            throw new ErreurDeCommande(
                $"Scénario inconnu : « {scenario} » ({(scenarioDemande != null ? "demandé par " + OptionScenario : "écrit dans " + DonneesDuJeu.FichierParDefaut)}).\n" +
                $"Scénarios possibles pour le moteur {moteur.Nom} : {(scenarios.Count == 0 ? "aucun" : string.Join(", ", scenarios))}.\n" +
                // L'exemple doit marcher tel quel : si le moteur a été demandé par une option, il la garde
                // (depuis la tâche 1.4c2, « essai » n'est plus un scénario du moteur par défaut).
                $"Exemple : {exemple}{(moteurDemande != null ? " " + OptionMoteur + " " + moteur.Nom : "")}{(scenarios.Count == 0 ? "" : " " + OptionScenario + " " + scenarios[0])}");

        ScenarioLu s = deMesure ? donnees.LireScenarioDeMesure(moteur.Nom, scenario) : donnees.LireScenario(moteur.Nom, scenario);
        ReglagesLus reglages = donnees.LireReglages(moteur.Nom, moteur.ReglagesDemandes);
        string[] clesTactiques = moteur.ReglagesTactiquesLus.Concat(moteur.ReglagesTactiquesConnusNonLus).ToArray();

        EquipeDuMatch Equipe(string fichierEquipe, string fichierTactique)
        {
            EquipeLue e = donnees.LireEquipe(moteur.Nom, fichierEquipe);
            TactiqueLue t = donnees.LireTactique(moteur.Nom, fichierTactique, clesTactiques);
            return new EquipeDuMatch(e.Nom, e.Joueurs.Select(j => new JoueurDuMatch(j.Numero, j.Qualites)).ToArray(), t.Reglages, e.Composition);
        }

        return new PreparationDuMatch
        {
            Moteur = moteur,
            Scenario = scenario,
            MoteurParDefaut = moteurDemande == null,
            ScenarioParDefaut = scenarioDemande == null,
            Equipes = new EquipesDuMatch(Equipe(s.EquipeA, s.TactiqueA), Equipe(s.EquipeB, s.TactiqueB)),
            Conditions = new ConditionsDuMatch(new Terrain(s.LongueurDuTerrainCm, s.LargeurDuTerrainCm), s.AutresConditions),
            Reglages = new ReglagesDuMoteur(reglages.Valeurs.Select(v => new KeyValuePair<string, double>(v.Nom, v.Valeur))),
            FichierDesReglages = reglages.Fichier,
        };
    }

    /// <summary>L'entrée d'un match de ce scénario, pour une graine. Les options ne changent jamais le match.</summary>
    public EntreeDuMatch Entree(long graine, bool ecrireLesPositions) =>
        new(graine, Equipes, Conditions, Reglages, Array.Empty<Valeur>(), new OptionsDuMatch(ecrireLesPositions));

    /// <summary>Les deux premières lignes de toute commande qui joue un match : quel moteur, quel scénario, et d'où ils viennent.</summary>
    public void AfficherLeChoix(TextWriter sortie)
    {
        string mention = Moteurs.Mention(Moteur);
        string origineMoteur = MoteurParDefaut ? "par défaut" : "demandé par " + OptionMoteur;
        if (mention.Length > 0) origineMoteur += " ; " + mention;
        sortie.WriteLine($"Moteur    : {($"{Moteur.Nom}, version {Moteur.Version}").PadRight(24)}({origineMoteur})");
        sortie.WriteLine($"Scénario  : {Scenario.PadRight(24)}({(ScenarioParDefaut ? "par défaut" : "demandé par " + OptionScenario)})");
    }
}
