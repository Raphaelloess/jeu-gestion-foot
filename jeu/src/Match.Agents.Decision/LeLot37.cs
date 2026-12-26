using Jeu.Match.Agents.Etat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// Lot 37 (2026-12-26), ÉTEINT PAR DÉFAUT (<see cref="InterrupteursDuLot37"/>) : éteint, le moteur redonne ses empreintes d'avant, au bit près.
///
/// R247, LE TIR DE LOIN EST UN REPLI : LA SURFACE EST ENCOMBRÉE. Le comportement reproduit (recherche/tactique/06-dribbler-tirer-de-loin.md,
/// « Ce que ça implique pour le jeu » ; S4 et S5) : « le tir hors surface est un choix de repli, plus rare que le tir dans la surface (...) il
/// apparaît surtout chez les milieux, quand l'espace devant le tireur est libre et que la surface est encombrée » ; S5 : on tire de loin
/// contre un bloc compact dans la surface, on ne tire pas de loin devant une surface vide (on avance, on passe). R230 n'avait codé que
/// « l'espace libre » (sa pression R35 nulle) ; sa propre en-tête le notait (« la règle ne regarde ni la ligne de passe vers l'avant ni la
/// fermeture de la conduite »). Mesuré (LISEZMOI, « Le lot 37 ») : au moment des tirs de R230, aucun adversaire de champ n'est dans la
/// surface dans 34 cas sur 57.
///
/// LA RÈGLE, allumée avec R230 : à la décision où R230 ferait son tirage, le porteur ne tire de loin que si au moins
/// « tir_loin.defenseurs_surface_min » adversaires de champ (le gardien exclu) sont dans la surface qu'il attaque (profondeur 16,5 m, demi-largeur
/// 20,16 m : Lois du jeu). Sinon R230 ne joue pas et ne tire rien du flux « decision » (le porteur garde ce que R49 choisit). Sans R230, R247 ne
/// fait rien.
///
/// À VALIDER PAR RAPHAËL : « encombrée » n'a pas de nombre dans la source ; la valeur de départ (3 adversaires de champ dans la surface) est
/// SANS SOURCE (point L37-1), prise au « tir.cone_plein » (3 joueurs : le cône de tir est plein) du moteur ; le doc de conception ne dit pas
/// combien de défenseurs font une surface encombrée.
/// </summary>
public sealed partial class DecisionDesJoueurs
{
    /// <summary>Les interrupteurs du lot 37, tels que le moteur les règle. Éteints dans le jeu.</summary>
    public InterrupteursDuLot37 Lot37 { get; init; } = InterrupteursDuLot37.Eteints;

    private double _tirLoinDefenseursSurfaceMin;

    private void DemanderLesReglagesDuLot37(LecteurDeReglages reglages)
    {
        _tirLoinDefenseursSurfaceMin = reglages.Demander("tir_loin.defenseurs_surface_min");
        if (!(_tirLoinDefenseursSurfaceMin >= 0.0 && _tirLoinDefenseursSurfaceMin <= 10.0))
            throw LecteurDeReglages.MauvaisReglage("tir_loin.defenseurs_surface_min", "un nombre de joueurs de champ de 0 à 10 : le porteur ne tente un tir de loin (R230) que si au moins ce nombre d'adversaires de champ sont dans la surface qu'il attaque (R247)");
    }

    /// <summary>R247 : le nombre d'adversaires de champ (le gardien exclu) dans la surface que le porteur attaque.</summary>
    private int AdversairesDeChampDansLaSurface(Scene s)
    {
        int n = 0;
        foreach ((double u, double v, bool gardien) in s.Adversaires)
        {
            if (gardien) continue;
            if (u >= _longueur - ModeleDuTir.ProfondeurDeLaSurface && u <= _longueur && Maths.Absolu(v) <= ModeleDuTir.DemiLargeurDeLaSurface) n++;
        }
        return n;
    }

    /// <summary>R247 : vrai si la surface est assez encombrée pour que le tir de loin soit un repli (toujours vrai règle éteinte).</summary>
    private bool LaSurfaceEstEncombree(Scene s) =>
        !Lot37.TirDeLoinSurfaceEncombree || AdversairesDeChampDansLaSurface(s) >= _tirLoinDefenseursSurfaceMin;
}
