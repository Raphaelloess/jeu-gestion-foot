using Jeu.Match.Agents.Etat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// Lot 31 (2026-12-26), ÉTEINT PAR DÉFAUT (<see cref="InterrupteursDuLot31"/>) : éteint, le moteur redonne ses empreintes d'avant, au bit
/// près. Un interrupteur n'éteint que sa règle.
///
/// R238, LE COÛT D'UNE PERTE. Le constat (jeu/LISEZMOI.md, « Le lot 31 ») : la note d'une passe est p × Q(lieu) − w × (1 − p) × Qadv(E),
/// et Qadv(E) = max(Badv(E) ; QtirAdv(E)) (R143), Badv étant la carte de fond vue de l'adversaire, « valeur.plancher » + (menace.max −
/// valeur.plancher) × part². Le plancher est la valeur minimale d'un lieu, posée pour qu'aucun lieu ne vaille zéro ; il n'est pas un
/// danger. Pourtant il entre dans le coût d'une perte : perdre le ballon coûte au moins 0,005 partout, même à 10 m du but adverse, où
/// l'adversaire a tout le terrain à parcourir. Dans le réel (Wyscout, cout_d_une_perte_wyscout.py), la part des passes perdues suivies
/// d'un but adverse dans les 15 s tombe de 1,34 % (devant son but) à 0,04 % (devant le but adverse) ; le rapport gain / coût monte de 0,05
/// à 75,75. Dans le moteur il monte de 0,04 à 7,59 : à 80 à 100 % du terrain, Qadv médian 0,0058 dont 0,005 de plancher. Retiré, il vaut
/// 0,04 ; 0,46 ; 1,62 ; 6,65 ; 57,0 (mesure sans code, mêmes notes).
/// La règle : le coût d'une perte est la menace au-dessus du plancher, Qadv(E) − « valeur.plancher ». Aucune valeur nouvelle : le plancher
/// est celui de la carte de fond. Le gain Q ne change pas. Elle vaut pour toutes les notes qui lisent Qadv (passes, conduites, tir,
/// centre, réception disputée, valeur de la possession), puisque tout passe par <c>ValeurDeLaPerte</c> (ValeurDuJeu.cs).
///
/// R240, LE RETRAIT HORS DU TIERS OFFENSIF. R237 (LeLot30.cs) n'est limitée à aucun tiers ; elle retire des passes vers l'avant du tiers
/// offensif (de 230 à 157 sur huit matchs), où le réel en joue 20,5 % pour 12,4 % dans le moteur. R240 est la même règle, qui ne
/// s'applique pas quand le porteur est dans le tiers offensif : son abscisse vue de son but, au moins « retrait.tiers_offensif_depuis »
/// (une part de la longueur du terrain, 2/3 comme le tiers de la statistique réelle). R240 allumée, R237 l'est ou non : la limite compte.
///
/// À VALIDER PAR RAPHAËL : (1) R238 lit le plancher de la carte de fond comme une valeur de repère et non comme un danger : le doc de
/// conception ne le dit pas ; (2) « retrait.tiers_offensif_depuis » : la définition du tiers de la statistique réelle, sans mesure de ce que
/// le joueur appelle « devant le but » ; (3) l'horizon de Qadv (une à deux secondes) n'est pas celui du réel (15 s) : seul le rapport
/// gain / coût d'une zone à l'autre se compare.
/// </summary>
public sealed partial class DecisionDesJoueurs
{
    /// <summary>Les interrupteurs du lot 31, tels que le moteur les règle. Éteints dans le jeu.</summary>
    public InterrupteursDuLot31 Lot31 { get; init; } = InterrupteursDuLot31.Eteints;

    // R240 : la valeur de donnees/reglages/agents.json, demandée règle allumée ou non.
    private double _retraitTiersOffensifDepuis;

    private void DemanderLesReglagesDuLot31(LecteurDeReglages reglages)
    {
        _retraitTiersOffensifDepuis = reglages.Demander("retrait.tiers_offensif_depuis");
        if (!(_retraitTiersOffensifDepuis > 0.0 && _retraitTiersOffensifDepuis <= 1.0))
            throw LecteurDeReglages.MauvaisReglage("retrait.tiers_offensif_depuis", "une part de la longueur du terrain, de 0 exclu à 1 : le porteur dont l'abscisse, vue de son but, atteint cette part de la longueur n'est pas dans le champ de la passe de retrait de R240");
    }

    /// <summary>R240 : le porteur est dans le tiers offensif (la passe de retrait n'y est pas jouée quand R240 est allumée).</summary>
    private bool DansLeTiersOffensif(Scene s) => s.U >= _retraitTiersOffensifDepuis * _longueur;
}
