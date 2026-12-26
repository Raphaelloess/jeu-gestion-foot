using Jeu.Match.Agents.Etat;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// Lot 27 (R231 le gardien lit le tireur, R232 la dispersion par distance ; 2026-12-25), ÉTEINTS PAR DÉFAUT
/// (<see cref="InterrupteursDuLot27"/>). La Décision n'a rien de nouveau à décider : elle règle son modèle du tir, pour que la
/// chance qu'un tireur estime (R133) compte la lecture du gardien (R231) et la dispersion de la distance (R232) comme la
/// Physique les joue : un seul exemplaire dans <c>Etat/ModeleDuTir.cs</c>.
/// </summary>
public sealed partial class DecisionDesJoueurs
{
    public InterrupteursDuLot27 Lot27
    {
        get => _lot27;
        init
        {
            _lot27 = value;
            value.Regler(_modeleDuTir);
        }
    }
    private readonly InterrupteursDuLot27 _lot27 = InterrupteursDuLot27.Eteints;
}
