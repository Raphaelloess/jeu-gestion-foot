using Jeu.Match.Agents.Decision;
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
/// LE MOTEUR À AGENTS, VERSION 1 (tâches 1.1 à 1.4c1). La boucle du match, et rien d'autre : à chaque
/// pas, les déplacements datés d'une situation de test, la décision des joueurs sur la même photo, les
/// impositions de la situation, puis la physique (plan technique, module Match.Agents ; spécification, R1).
///
/// Ce que le moteur fait : il joue des situations de test. Les joueurs se placent selon la tactique, le
/// ballon et la possession (tâche 1.3) ; le ballon se joue : passes, contrôles, interceptions, hors-jeu,
/// sorties, ballon mort et remises (1.4a), tirs, contres, arrêts et prise du gardien provisoire (1.4b) ;
/// le porteur choisit lui-même son geste, le gardien provisoire suit le ballon devant son but et relance,
/// le tireur d'une remise la joue, et la phase arrêtée est annoncée (1.4c1, module Match.Agents.Decision).
///
/// Ce qu'il ne fait pas encore, et refuse en le disant : un match complet sans « depart » (mise en place
/// des deux périodes, coup d'envoi : tâche 1.4c2) ; les interventions en cours de match.
///
/// Aucun fichier, aucune horloge, aucun affichage : tout arrive par l'entrée, tout sort par le journal.
/// Le hasard passe par les trois flux de la graine (R3) : « decision » (le bruit des notes du porteur,
/// R48), « physique » (erreurs d'exécution, contrôles, égalités, rebonds), « arbitre » (étape 2).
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
    /// « r88 » : la règle R88 de Données, passée par la commande. « decision » : une Décision d'essai, pour
    /// les tests de la boucle ; elle prend alors la place de la vraie (module Match.Agents.Decision), qui
    /// est construite à chaque match et sert dans tous les cas à l'en-tête (zones, lignes).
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
    /// Les curseurs de rôle et les consignes que ce moteur lit vraiment : ceux du placement (tâche 1.3) et
    /// ceux de la décision du porteur (tâche 1.4c1), déclarés par la Décision. R88 déclare tous les autres non lus.
    /// </summary>
    public IReadOnlyCollection<string> CurseursLus => DecisionDesJoueurs.CurseursLus;
    public IReadOnlyCollection<string> ConsignesLues => DecisionDesJoueurs.ConsignesLues;

    /// <summary>Les chemins R88 lus : les photos, les consignes du bloc et de la largeur, et les deux curseurs du placement dans les rôles où ils ont un sens.</summary>
    public IReadOnlyList<string> ReglagesTactiquesLus { get; } = new[]
    {
        "photos",
        "consignes.bloc.compacite", "consignes.bloc.hauteur", "consignes.bloc.hauteur_ligne", "consignes.progression.largeur",
        "roles.attaque_placee.rayon_liberte", "roles.defense.rigueur_replacement", "roles.relance.rayon_liberte",
        // Tâche 1.4c1 : la décision du porteur, dans les deux rôles de l'équipe en possession (R19).
        "consignes.dernier_tiers.tirs_de_loin", "consignes.relance.type",
        "roles.attaque_placee.centre", "roles.attaque_placee.conduite", "roles.attaque_placee.longueur_passe",
        "roles.attaque_placee.risque_passe", "roles.attaque_placee.tir",
        "roles.relance.centre", "roles.relance.conduite", "roles.relance.longueur_passe",
        "roles.relance.risque_passe", "roles.relance.tir",
    };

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
                "Le moteur agents, version 1, ne joue pas encore de match complet : la mise en place des deux périodes et le coup d'envoi " +
                "arrivent avec la tâche 1.4c2. Il joue les situations de test. Exemple : ./simu situation s41 --graine 1");
        Valeur depart = entree.Depart;

        var reglages = new LecteurDeReglages(entree.ReglagesMoteur);
        EtatDuMatch etat = MiseEnPlace.DepuisLeDepart(entree, out IReadOnlyList<JoueurSurLeTerrain> aPoser);
        var impositions = ImpositionsDeLaSituation.Lire(depart, etat, entree.Conditions.Terrain.LongueurCm);

        // La vraie Décision est construite à chaque match : elle demande ses valeurs de réglage avant
        // l'en-tête, et donne les zones et les lignes. Le sens d'attaque se lit dans l'état : dans une
        // situation, la mise en place y écrit +1 pour A (« Conventions communes »).
        var vraie = new DecisionDesJoueurs(reglages, etat.Longueur, etat.Largeur,
            new[]
            {
                new EquipeDeDecision(Evenement.EquipeA, entree.Equipes.A.Tactique),
                new EquipeDeDecision(Evenement.EquipeB, entree.Equipes.B.Tactique),
            },
            impositions.Postes.Select(p => new PosteImpose(p.Equipe, p.Numero, p.X, p.Y)).ToArray());
        // Le placement joue si au moins un joueur décide lui-même où il va, avec la vraie Décision.
        bool lePlacementJoue = _decision == null && impositions.QuelquUnDecideSansCibleImposee;
        if (lePlacementJoue || aPoser.Count > 0) VerifierQueLePlacementPeutJouer(etat, vraie, impositions);
        PoserSurLesPhotos(etat, aPoser, vraie);
        IDecision decision = _decision ?? vraie;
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
                Zones = Zones(vraie),
                Situation = SituationDuDepart(depart),
            },
            facultatifsEquipeA: ChampsDEquipe(entree.Equipes.A, Evenement.EquipeA, vraie, etat),
            facultatifsEquipeB: ChampsDEquipe(entree.Equipes.B, Evenement.EquipeB, vraie, etat));
        yield return etat.EnTrame();

        var intentions = new Intention[etat.Joueurs.Count];
        for (long pas = 1; pas <= duree; pas++)
        {
            // 0. Les déplacements datés de la situation, au début du pas, avant la Décision (plan 0.4).
            impositions.DeplacerAuDebutDuPas(pas, etat);

            // 1. Décision : tous sur la même photo, celle de la fin du pas précédent ; ordre A puis B, numéros croissants (R3).
            PhotoDeLInstant photo = etat.Photographier();
            etat.Pas = pas;
            // R18 : la Décision annonce la phase quand elle change ; la boucle l'écrit, avant la trame du pas.
            // Seulement quand le placement joue : une situation où personne ne se place n'a pas de phase.
            if (lePlacementJoue && vraie.Preparer(photo) is AnnonceDePhase annonce)
                yield return new Evenement
                {
                    Pas = pas,
                    Genre = GenrePhase,
                    Equipe = annonce.Equipe,
                    Position = Geometrie.EnCentimetres(photo.Ballon.X, photo.Ballon.Y),
                    Issue = annonce.Phase,
                };
            for (int i = 0; i < intentions.Length; i++)
            {
                JoueurVu joueur = photo.Joueurs[i];
                Intention? decidee = impositions.Decide(i) ? decision.Decider(photo, joueur, fluxDecision) : null;
                // 2. Impositions de la situation, entre la Décision et la Physique.
                intentions[i] = impositions.Appliquer(i, pas, joueur, decidee);
            }

            // 3. Physique : ce qui se passe réellement, et les événements du pas, écrits avant sa trame.
            // Au dernier pas de sa durée, une situation se ferme comme une période (Conventions communes) :
            // « sans_suite », fin de conduite, « ballon_mort », « fin_de_periode ». Ce moteur ne joue encore
            // que des situations ; un match complet s'arrêtera par R4, pas par une durée.
            foreach (Evenement e in physique.Appliquer(etat, photo, intentions, fluxPhysique, fluxArbitre, dernierPasDeLaSituation: pas == duree))
                yield return e;
            yield return etat.EnTrame();
        }
    }

    public const string GenrePhase = "phase";

    /// <summary>
    /// Ce sans quoi le placement ne peut pas jouer, refusé avant la moindre ligne, en disant quoi écrire
    /// dans la situation. (Le refus du porteur qui décide lui-même est tombé avec la tâche 1.4c1.)
    /// </summary>
    private static void VerifierQueLePlacementPeutJouer(EtatDuMatch etat, DecisionDesJoueurs vraie, ImpositionsDeLaSituation impositions)
    {
        if (!vraie.TerrainDesPhotos)
            throw new ErreurDEntree(
                "La situation a des joueurs qui se placent eux-mêmes, mais son terrain n'est pas le terrain entier : les photos d'une tactique sont écrites pour 105 m sur 68. " +
                "Écris « terrain »: { \"longueur\": 105, \"largeur\": 68 }, ou impose une cible et une allure à ces joueurs.");
        if (etat.Ballon.Etat == BallonSurLeTerrain.Absent || etat.Possession == null)
            throw new ErreurDEntree(
                "La situation a des joueurs qui se placent eux-mêmes, mais elle n'a pas de ballon ou pas d'équipe en possession : la position visée d'un joueur dépend des deux (R21). " +
                "Écris un ballon et « possession »: \"A\" ou \"B\", ou impose une cible et une allure à ces joueurs.");
    }

    /// <summary>
    /// Pose les joueurs que la situation dit « sur leur photo » (ni position ni poste), avant la moindre
    /// ligne du journal : d'abord ceux de l'équipe sans ballon (leur place ne dépend que du ballon), puis
    /// ceux de l'équipe en possession (la leur dépend aussi des adversaires : R26, R27).
    /// </summary>
    private static void PoserSurLesPhotos(EtatDuMatch etat, IReadOnlyList<JoueurSurLeTerrain> aPoser, DecisionDesJoueurs vraie)
    {
        if (aPoser.Count == 0) return;
        foreach (bool enPossession in new[] { false, true })
        {
            IReadOnlyList<(double X, double Y)?> visees = vraie.PositionsVisees(etat.Photographier());
            for (int i = 0; i < etat.Joueurs.Count; i++)
            {
                JoueurSurLeTerrain j = etat.Joueurs[i];
                if (!aPoser.Contains(j) || (j.Equipe == etat.Possession) != enPossession) continue;
                if (visees[i] is not (double x, double y))
                    throw new ErreurDEntree(
                        $"Joueur {j.Equipe}{j.Numero} : ni « position » ni « poste » ne sont écrits, et le placement ne sait pas où le poser" +
                        " : il n'a pas d'emplacement de champ dans la tactique." +
                        " Écris sa « position » dans la situation.");
                j.X = x;
                j.Y = y;
            }
        }
        if (etat.Ballon.Etat == BallonSurLeTerrain.Tenu && etat.Ballon.Porteur != null)
        {
            etat.Ballon.X = etat.Ballon.Porteur.X;
            etat.Ballon.Y = etat.Ballon.Porteur.Y;
        }
    }

    /// <summary>R20 dans l'en-tête (demande 8) : les limites des zones, quand le terrain est celui des photos. Sinon le champ est absent.</summary>
    private static ZonesDEntete? Zones(DecisionDesJoueurs vraie)
    {
        if (!vraie.TerrainDesPhotos) return null;
        (IReadOnlyList<double> x, IReadOnlyList<double> y) = vraie.LimitesDesZones();
        return new ZonesDEntete(x.Select(m => Geometrie.EnCentimetres(m)).ToArray(), y.Select(m => Geometrie.EnCentimetres(m)).ToArray(), Geometrie.EnCentimetres(vraie.LimiteDeRelance));
    }

    /// <summary>
    /// Les champs d'une équipe dans l'en-tête : son gardien (demande 13), et, calculés par la Décision au
    /// départ (demande 12, R22, R90), sa ligne défensive, son meneur et sa ligne du milieu. Une ligne dont
    /// aucun membre n'est sur le terrain (situation à effectif réduit) est absente, jamais vide.
    /// </summary>
    private static FacultatifsDEquipe ChampsDEquipe(EquipeDuMatch equipe, string cote, DecisionDesJoueurs vraie, EtatDuMatch etat)
    {
        LignesDUneEquipe lignes = vraie.Lignes(cote, etat.Photographier().Joueurs);
        return new FacultatifsDEquipe
        {
            Gardien = Gardien(equipe, cote),
            LigneDefensive = lignes.Defensive.Count > 0 ? lignes.Defensive : null,
            MeneurLigne = lignes.Meneur,
            LigneDuMilieu = lignes.Milieu.Count > 0 ? lignes.Milieu : null,
        };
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
