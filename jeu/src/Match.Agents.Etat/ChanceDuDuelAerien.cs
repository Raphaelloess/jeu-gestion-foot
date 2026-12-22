using Jeu.Noyau;

namespace Jeu.Match.Agents.Etat;

/// <summary>
/// R85, la chance d'un duel aérien : UN SEUL EXEMPLAIRE, rangé dans l'état commun depuis le lot « jeu ouvert » du
/// 2026-12-22 (R177 ; spécification specs/moteur-de-match/11-lot-jeu-ouvert.md), comme la chance du duel au sol
/// (<see cref="ChanceDuDuelAuSol"/>) : la Physique la tire (JeuDeTete.cs), et le porteur qui évalue un centre vers un
/// partenaire la lit (Décision, LeCentreVersUnPartenaire.cs) ; la Décision n'appelle pas la Physique.
/// Portée d'un joueur : taille / 100 + « duel_aerien.detente » × n(detente) + « duel_aerien.timing » × (n(timing) − 0,5).
/// Chance du joueur de l'équipe A : bornerP(« duel_aerien.base » + « duel_aerien.pente » × (R_A − R_B)).
/// Les opérations et leur ordre sont ceux que la Physique avait : ses résultats ne changent pas, au bit près.
/// </summary>
public sealed class ChanceDuDuelAerien
{
    /// <summary>Les réglages lus (les mêmes clés que la Physique lit pour R85).</summary>
    public static readonly IReadOnlyList<string> ReglagesLus = new[]
    {
        "duel_aerien.rayon", "duel_aerien.base", "duel_aerien.detente", "duel_aerien.timing", "duel_aerien.pente",
        "bornes.probabilite_min", "bornes.probabilite_max",
    };

    private readonly double _base, _detente, _timing, _pente, _probabiliteMin, _probabiliteMax;

    /// <summary>« duel_aerien.rayon » : la distance du point de contact sous laquelle un joueur dispute la tête (R85).</summary>
    public double Rayon { get; }

    public ChanceDuDuelAerien(LecteurDeReglages r)
    {
        Rayon = r.Demander("duel_aerien.rayon");
        _base = r.Demander("duel_aerien.base");
        _detente = r.Demander("duel_aerien.detente");
        _timing = r.Demander("duel_aerien.timing");
        _pente = r.Demander("duel_aerien.pente");
        _probabiliteMin = r.Demander("bornes.probabilite_min");
        _probabiliteMax = r.Demander("bornes.probabilite_max");
        // Aucun contrôle ici : la Physique contrôle ces réglages (R85, JeuDeTete.cs) et refuse en clair une valeur sans sens,
        // avec son message ; la Décision, construite avant elle, ne fait que lire le même exemplaire.
    }

    /// <summary>R85 : la portée d'un joueur : taille / 100 + duel_aerien.detente × n(detente) + duel_aerien.timing × (n(timing) − 0,5).</summary>
    public double Portee(JoueurVu j) =>
        j.Attribut("taille") / 100.0 + _detente * j.Attribut("detente") / 100.0 + _timing * (j.Attribut("timing") / 100.0 - 0.5);

    /// <summary>R85 : la chance du joueur de l'équipe A : bornerP(duel_aerien.base + duel_aerien.pente × (RA − RB)).</summary>
    public double Chance(JoueurVu deA, JoueurVu deB) =>
        Maths.Borner(_base + _pente * (Portee(deA) - Portee(deB)), _probabiliteMin, _probabiliteMax);
}
