using Jeu.Donnees;

namespace Jeu.Commande.Commandes;

/// <summary>
/// La commande « situation » : jouera une situation de test avec le moteur à agents. Tant que ce moteur
/// n'existe pas (tâche 1.1), elle lit la situation, la contrôle, puis refuse clairement de la jouer.
/// Elle ne joue rien et n'écrit rien.
/// </summary>
public sealed class CommandeSituation : ICommande
{
    private const string OptionGraine = "--graine";
    private const string DrapeauSansOuvrir = "--sans-ouvrir";

    public string Nom => "situation";
    public string Exemple => "./simu situation immobile --graine 1";
    public string Resume => "Joue une situation de test (moteur à agents). Pas encore jouable : le moteur n'est pas construit.";

    public int Executer(Contexte contexte, string[] arguments)
    {
        // Le nom de la situation est le premier mot, avant les options.
        string? nom = arguments.Length > 0 && !arguments[0].StartsWith("--", StringComparison.Ordinal) ? arguments[0] : null;
        string[] options = nom == null ? arguments : arguments.Skip(1).ToArray();
        var donnees = new DonneesDuJeu(contexte.Racine);
        IReadOnlyList<string> connues = donnees.Situations();
        // Sans situation écrite, aucun exemple : il échouerait lui aussi. Sinon, l'exemple nomme une situation qui existe.
        string liste = connues.Count == 0
            ? "Aucune situation n'est encore écrite dans " + DonneesDuJeu.DossierDesSituations + "/ : les situations arrivent avec le moteur à agents."
            : "Situations écrites : " + string.Join(", ", connues) + ".\nExemple : ./simu situation " + connues[0] + " --graine 1";

        if (nom == null)
            throw new ErreurDeCommande("Il manque le nom de la situation.\n" + liste);
        Arguments lus = Arguments.Lire(Nom, options, new[] { OptionGraine }, new[] { DrapeauSansOuvrir });
        if (!DonneesDuJeu.EstUnNomSimple(nom) || !connues.Contains(nom))
            throw new ErreurDeCommande($"Situation inconnue : « {nom} ».\n" + liste);
        lus.Graine(Nom);

        // Lecture stricte : un fichier de situation abîmé est annoncé ici, avec son fichier et sa ligne.
        SituationLue situation = donnees.LireSituation(nom);
        // Le refus vient du registre des moteurs : il changera tout seul quand « agents » y sera branché.
        Moteurs.Trouver(situation.Moteur, $"écrit dans la situation {nom}", Exemple);
        // À BRANCHER avec le moteur : jouer, écrire sorties/situations/, ouvrir la page, puis Sorties.AvertirSiTropLourd.
        throw new ErreurDeCommande($"Le moteur « {situation.Moteur} » est branché mais cette commande ne sait pas encore le lancer.");
    }
}
