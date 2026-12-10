using Jeu.Noyau;

namespace Jeu.Match.Contrat;

/// <summary>Un joueur tel que le moteur le reçoit. Ses qualités sont un arbre que le contrat ne regarde pas.</summary>
public sealed record JoueurDuMatch(int Numero, Valeur Qualites);

/// <summary>
/// Une équipe : son effectif et ses réglages tactiques. Les réglages sont un arbre opaque pour le contrat.
/// « Composition » (spécification des étapes 1 et 2, « Entrée : une équipe ») : pour chaque emplacement
/// de 1 à 11 (case 0 = emplacement 1), le numéro du joueur qui l'occupe ; rien pour le moteur factice.
/// </summary>
public sealed record EquipeDuMatch(string Nom, IReadOnlyList<JoueurDuMatch> Joueurs, Valeur Tactique, IReadOnlyList<int>? Composition = null);

public sealed record EquipesDuMatch(EquipeDuMatch A, EquipeDuMatch B);

/// <summary>Les dimensions du terrain, en centimètres. Elles viennent toujours de l'entrée, jamais du code.</summary>
public sealed record Terrain(long LongueurCm, long LargeurCm);

/// <summary>Le terrain, puis pelouse, météo, arbitre (« Autres » : un objet vide tant qu'elles sont neutres).</summary>
public sealed record ConditionsDuMatch(Terrain Terrain, Valeur Autres);

/// <summary>Une option ne change jamais le déroulement du match, ni son empreinte.</summary>
public sealed record OptionsDuMatch(bool EcrireLesPositions);

/// <summary>
/// L'entrée d'un match : les sept champs du plan technique. Tout ce dont le moteur a besoin est ici,
/// et rien n'entre par un autre chemin (ni fichier, ni horloge, ni réglage de la machine).
/// « Depart » (plan 0.4, demande 4) : rien (null) pour un match ; pour une situation de test, tout ce
/// qu'elle impose, lu et contrôlé par le module Données dans le fichier de la situation. Le contrat ne
/// regarde pas son contenu, comme pour une tactique : c'est le moteur qui le lit, ou qui le refuse.
/// </summary>
public sealed record EntreeDuMatch(
    long Graine,
    EquipesDuMatch Equipes,
    ConditionsDuMatch Conditions,
    ReglagesDuMoteur ReglagesMoteur,
    IReadOnlyList<Valeur> Interventions,
    OptionsDuMatch Options,
    Valeur? Depart = null);

/// <summary>Les valeurs d'équilibrage d'un moteur, demandées par leur nom. Un nom absent arrête tout.</summary>
public sealed class ReglagesDuMoteur
{
    // Rangés par nom : l'ordre de parcours est le même sur toute machine.
    private readonly SortedDictionary<string, double> _valeurs = new(StringComparer.Ordinal);

    public ReglagesDuMoteur(IEnumerable<KeyValuePair<string, double>> valeurs)
    {
        foreach (var paire in valeurs)
        {
            if (!_valeurs.TryAdd(paire.Key, paire.Value))
                throw new ErreurDEntree($"Le réglage « {paire.Key} » est donné deux fois.");
        }
    }

    public double Demander(string nom)
    {
        if (_valeurs.TryGetValue(nom, out double v)) return v;
        throw new ErreurDEntree(
            $"Le moteur demande le réglage « {nom} », qui n'est pas dans son fichier de réglages. Ajoute-le au fichier, ou donne ce message au CEO.");
    }

    public IEnumerable<KeyValuePair<string, double>> ParNom => _valeurs;
}

/// <summary>Une entrée que le moteur ne peut pas jouer. Le message est en français et dit quoi faire.</summary>
public sealed class ErreurDEntree : Exception
{
    public ErreurDEntree(string message) : base(message) { }
}
