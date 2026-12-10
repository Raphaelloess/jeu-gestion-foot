using Jeu.Match.Agents.Etat;
using Jeu.Match.Agents.Physique;
using Jeu.Match.Contrat;
using Jeu.Noyau;

namespace Jeu.Match.Agents;

/// <summary>
/// La règle R88 appliquée à une tactique : les chemins des réglages présents qu'un moteur ne lit pas,
/// triés, sans doublon. Elle vit dans le module Données (tâche 1.0c), que ce moteur n'a pas le droit
/// d'appeler (plan, « Modules ») : la commande, qui relie les modules, la lui passe à sa construction.
/// </summary>
public delegate IReadOnlyList<string> ReglesR88(Valeur reglagesTactiques, IReadOnlyCollection<string> curseursLus, IReadOnlyCollection<string> consignesLues);

/// <summary>
/// LE MOTEUR À AGENTS, VERSION 1 (tâches 1.1 et 1.2a). La boucle du match, et rien d'autre : à chaque
/// pas, la décision des joueurs sur la même photo, puis les impositions d'une situation de test, puis
/// la physique (plan technique, module Match.Agents ; spécification, R1).
///
/// Ce que la version 1 ne fait pas encore, et refuse en le disant : un match complet (coup d'envoi,
/// placement, décision : tâches 1.3 à 1.4c) ; un geste, un ballon mort ou qui sort (1.4a, 1.4b).
/// Elle joue des situations de test : des joueurs qui courent vers une cible imposée, un ballon libre
/// qui roule ou rebondit (tâche 1.2a).
///
/// Aucun fichier, aucune horloge, aucun affichage : tout arrive par l'entrée, tout sort par le journal.
/// Le hasard passe par les trois flux de la graine (R3), même quand aucune règle n'y tire encore.
/// </summary>
public sealed class MoteurAgents : IMoteurDeMatch
{
    public const string NomDuMoteur = "agents";

    /// <summary>
    /// Dix pas par seconde (spécification R1 ; doc, chapitre 7). Une constante du moteur, pas une valeur
    /// d'équilibrage : la changer change toutes les empreintes (décision du CTO, 2026-12-10). Elle n'est
    /// donc pas dans agents.json.
    /// </summary>
    public const int PasParSeconde = 10;

    public const string FluxDecision = "decision";
    public const string FluxPhysique = "physique";
    public const string FluxArbitre = "arbitre";

    private static readonly string[] Aucun = Array.Empty<string>();

    private readonly ReglesR88 _r88;
    private readonly IDecision? _decision;

    /// <summary>
    /// « r88 » : la règle R88 de Données, passée par la commande. « decision » : la Décision des joueurs ;
    /// rien tant que le module Match.Agents.Decision n'est pas construit (tâche 1.3). Sans elle, seuls
    /// les joueurs qui ne décident rien (figés) peuvent être sur le terrain.
    /// </summary>
    public MoteurAgents(ReglesR88 r88, IDecision? decision = null)
    {
        _r88 = r88;
        _decision = decision;
    }

    public string Nom => NomDuMoteur;
    public int Version => 1;

    /// <summary>Les 186 valeurs du fichier : Données les exige toutes. Celles qu'aucun mécanisme ne demande sont déclarées non lues dans l'en-tête.</summary>
    public IReadOnlyList<string> ReglagesDemandes => NomsDesReglages.Tous;

    /// <summary>
    /// Les curseurs de rôle et les consignes que ce moteur lit vraiment. Version 1 : aucun, puisqu'aucune
    /// règle de placement ni de décision n'est construite. Changer un réglage tactique ne change donc
    /// pas l'empreinte, et R88 les déclare tous non lus.
    /// </summary>
    public IReadOnlyCollection<string> CurseursLus => Aucun;
    public IReadOnlyCollection<string> ConsignesLues => Aucun;

    /// <summary>Les chemins R88 lus (« consignes.bloc.hauteur », « roles.defense.rigueur_replacement »…) : aucun en version 1.</summary>
    public IReadOnlyList<string> ReglagesTactiquesLus => Aucun;

    /// <summary>
    /// Vide : pour ce moteur, la tactique est lue entièrement par Données (format de la spécification),
    /// et les non-lus sont calculés sur la tactique reçue, par R88.
    /// </summary>
    public IReadOnlyList<string> ReglagesTactiquesConnusNonLus => Aucun;

    public IEnumerable<LigneDuJournal> Jouer(EntreeDuMatch entree)
    {
        // --- Ce que la version 1 refuse, avant d'écrire la moindre ligne.
        if (entree.Interventions.Count > 0)
            throw new ErreurDEntree("Le moteur agents ne connaît pas encore les interventions en cours de match : la liste doit être vide.");
        if (entree.Depart == null)
            throw new ErreurDEntree(
                "Le moteur agents, version 1, ne joue pas encore de match complet : le coup d'envoi, le placement et la décision des joueurs " +
                "arrivent avec les tâches 1.3 à 1.4c. Il joue les situations de test. Exemple : ./simu situation immobile --graine 1");
        Valeur depart = entree.Depart;

        var reglages = new LecteurDeReglages(entree.ReglagesMoteur);
        EtatDuMatch etat = MiseEnPlace.DepuisLeDepart(entree);
        var impositions = ImpositionsDeLaSituation.Lire(depart, etat, entree.Conditions.Terrain.LongueurCm);
        if (_decision == null && impositions.QuelquUnDecideSansCibleImposee)
            throw new ErreurDEntree(
                "La situation a des joueurs qui décident eux-mêmes (statut « force », ou « libre » sans cible imposée), mais la décision des joueurs n'est pas encore construite " +
                "(tâche 1.3). Le moteur agents, version 1, ne joue que des joueurs figés et des joueurs libres dont la situation impose la cible et l'allure.");
        IDecision decision = _decision ?? new DecisionPasEncoreConstruite();
        PhysiqueDuPas.VerifierLeDepart(etat);
        // Toutes les valeurs de réglage de la Physique se demandent ici, avant l'en-tête.
        var physique = new PhysiqueDuPas(reglages);
        long duree = MiseEnPlace.Champ(depart, "duree").EnEntier();

        // --- Trois flux séparés (R3) : un tirage de plus dans l'un ne décale pas les autres.
        Hasard fluxDecision = Hasard.Flux(entree.Graine, FluxDecision);
        Hasard fluxPhysique = Hasard.Flux(entree.Graine, FluxPhysique);
        Hasard fluxArbitre = Hasard.Flux(entree.Graine, FluxArbitre);

        // --- L'en-tête. Toutes les valeurs de réglage ont été demandées : la liste des non-lus est juste.
        yield return Entete.PourUnMatch(this, entree, PasParSeconde, "continues", TactiquesNonLues(entree),
            facultatifs: new FacultatifsDEntete
            {
                // À l'étape 1, le gardien est toujours provisoire (spécification, section I).
                GardienProvisoire = true,
                ReglagesMoteurNonLus = reglages.Fermer(),
                Situation = SituationDuDepart(depart),
            },
            facultatifsEquipeA: new FacultatifsDEquipe { Gardien = Gardien(entree.Equipes.A, "A") },
            facultatifsEquipeB: new FacultatifsDEquipe { Gardien = Gardien(entree.Equipes.B, "B") });
        yield return etat.EnTrame();

        var intentions = new Intention[etat.Joueurs.Count];
        for (long pas = 1; pas <= duree; pas++)
        {
            // 1. Décision : tous sur la même photo, celle de la fin du pas précédent ; ordre A puis B, numéros croissants (R3).
            PhotoDeLInstant photo = etat.Photographier();
            etat.Pas = pas;
            for (int i = 0; i < intentions.Length; i++)
            {
                JoueurVu joueur = photo.Joueurs[i];
                Intention? decidee = impositions.Decide(i) ? decision.Decider(photo, joueur, fluxDecision) : null;
                // 2. Impositions de la situation, entre la Décision et la Physique.
                intentions[i] = impositions.Appliquer(i, pas, joueur, decidee);
            }

            // 3. Physique : ce qui se passe réellement, et les événements du pas, écrits avant sa trame.
            foreach (Evenement e in physique.Appliquer(etat, photo, intentions, fluxPhysique, fluxArbitre))
                yield return e;
            yield return etat.EnTrame();
        }
    }

    /// <summary>
    /// Ce qui tient lieu de Décision tant que le module Match.Agents.Decision n'existe pas (tâche 1.3) :
    /// le joueur ne décide que de rester où il est, sans geste, au motif « placement ». Elle ne sert
    /// qu'à un joueur libre dont la situation impose la cible et l'allure (S01) : l'imposition remplace
    /// alors le déplacement, et son motif devient « impose » (R87). Elle ne tire aucun hasard.
    /// </summary>
    private sealed class DecisionPasEncoreConstruite : IDecision
    {
        public Intention Decider(PhotoDeLInstant photo, JoueurVu joueur, Hasard flux) =>
            new(new Deplacement(joueur.X, joueur.Y, 0.0, "placement"), null);
    }

    /// <summary>R88 sur les deux tactiques reçues, réunies : triées dans l'ordre des caractères, sans doublon.</summary>
    private IReadOnlyList<string> TactiquesNonLues(EntreeDuMatch entree)
    {
        var tous = new SortedSet<string>(StringComparer.Ordinal);
        foreach (EquipeDuMatch e in new[] { entree.Equipes.A, entree.Equipes.B })
            foreach (string chemin in _r88(e.Tactique, CurseursLus, ConsignesLues))
                tous.Add(chemin);
        return tous.ToArray();
    }

    /// <summary>Le numéro du gardien de l'équipe (demande 13) : le joueur dont le champ « gardien » vaut oui. Un seul.</summary>
    private static int? Gardien(EquipeDuMatch equipe, string cote)
    {
        int[] gardiens = equipe.Joueurs.Where(MiseEnPlace.EstGardien).Select(j => j.Numero).ToArray();
        if (gardiens.Length > 1)
            throw new ErreurDEntree($"L'équipe {cote} (« {equipe.Nom} ») a {gardiens.Length} joueurs marqués gardien : {string.Join(", ", gardiens)}. Il en faut un seul.");
        return gardiens.Length == 1 ? gardiens[0] : null;
    }

    /// <summary>
    /// Le champ « situation » de l'en-tête : nom, empreinte du fichier, affichage. La commande les range
    /// dans le départ, sous « situation », avec ce que la situation impose.
    /// </summary>
    private static SituationDEntete? SituationDuDepart(Valeur depart)
    {
        Valeur? s = depart.Chercher("situation");
        if (s == null || s.EstNul) return null;
        return new SituationDEntete(
            MiseEnPlace.Champ(s, "nom").EnTexte(),
            MiseEnPlace.Champ(s, "empreinte").EnTexte(),
            MiseEnPlace.Champ(s, "affichage"));
    }
}
