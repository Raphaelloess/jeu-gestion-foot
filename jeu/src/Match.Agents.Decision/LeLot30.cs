using Jeu.Match.Agents.Etat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// Lot 30 (2026-12-26), ÉTEINT PAR DÉFAUT (<see cref="InterrupteursDuLot30"/>) : éteint, le moteur redonne ses empreintes d'avant,
/// au bit près. Un interrupteur n'éteint que sa règle.
///
/// Le diagnostic (jeu/LISEZMOI.md, « Le lot 30 ») : avec le lot 29, le moteur joue 3,2 % de ses passes vers l'arrière (moins de
/// 10 m de gain) pour 12,8 % dans le réel (Wyscout, 1 493 587 passes, précises à 96,0 %). Ce n'est pas que l'option manque à la liste :
/// 65 % des décisions ont une passe de retrait à 25 m ou moins (10 m ou plus derrière le porteur) ; le porteur la retient dans 0,6 %
/// d'entre elles, parce qu'elle est notée sous la conduite ou l'attente et que sa réussite attendue passe rarement 0,85 (le coût d'une perte, lui, pèse trop dans le dernier
/// cinquième du terrain : voir le lot 31, R238, qui le corrige, éteinte par défaut).
///
/// R237, LA PASSE DE RETRAIT. Le comportement reproduit (recherche/tactique/02, D9 et D10 : « le premier passeur sous pression joue
/// souvent court, en retrait ou sur le côté, à quelques mètres ») : le porteur qui n'a qu'un pari à jouer rend le ballon à un
/// partenaire derrière lui. La règle : quand l'option que R49 retient (après R234 et R235) n'est ni un tir, ni un centre, ni un
/// dribble, ni un dégagement, et que la réussite qu'il en attend est sous « passe_sure.pari » (le pari de R235 : une passe, ou une conduite
/// ou une attente dont le duel prévu, R166, est perdu trop souvent ; dans les notes de la graine 3 : 240 passes, 5 conduites), il joue la passe au sol la mieux notée vers un
/// partenaire dont le point visé est au moins « retrait.recul_min » derrière lui, à « passe_sure.longueur_max » ou moins, et qui
/// n'est pas elle-même un pari (réussite d'au moins « passe_sure.pari »). Sans telle passe, R49 reste. Le jeu seulement (ni remise,
/// ni gardien). Aucun tirage. R234 et R235 passent devant. « retrait.recul_min » (10 m) est la borne de la classe « arrière » des
/// passes réelles (Wyscout, fiche 10) : un recul moindre est une passe latérale.
///
/// À VALIDER PAR RAPHAËL : (1) « retrait.recul_min » (10 m) : une convention de classement, pas une mesure de ce que le joueur appelle
/// « derrière lui » ; (2) R237 réutilise le seuil du pari de R235 (« passe_sure.pari », 0,70, sans source) et la longueur de la passe
/// sûre (25 m) : un seul seuil pour « pas de pari » ; (3) R237 ne remplace ni un tir, ni un centre, ni un dribble : seulement ce
/// que le porteur tente faute de mieux.
/// </summary>
public sealed partial class DecisionDesJoueurs
{
    /// <summary>Les interrupteurs du lot 30, tels que le moteur les règle. Éteints dans le jeu.</summary>
    public InterrupteursDuLot30 Lot30 { get; init; } = InterrupteursDuLot30.Eteints;

    // R237 : la valeur de donnees/reglages/agents.json, demandée règle allumée ou non.
    private double _retraitReculMin;

    private void DemanderLesReglagesDuLot30(LecteurDeReglages reglages)
    {
        _retraitReculMin = reglages.Demander("retrait.recul_min");
        if (!(_retraitReculMin >= 0.0))
            throw LecteurDeReglages.MauvaisReglage("retrait.recul_min", "une distance en mètres, positive ou nulle : le point visé d'une passe de retrait est au moins à cette distance derrière le porteur (R237)");
    }

    /// <summary>
    /// R237 : l'option que le porteur retient à la place de son pari, ou rien. « meilleure » : l'option que R49 retient.
    /// </summary>
    private NoteDOption? LePasseDeRetrait(Scene s, List<NoteDOption> options, NoteDOption? meilleure)
    {
        // R240 (lot 31, éteinte dans le jeu) : la même règle, sauf dans le tiers offensif ; elle suffit à allumer le retrait, R237 ou non.
        if (!(Lot30.PasseDeRetrait || Lot31.RetraitHorsTiersOffensif) || meilleure == null) return null;
        if (Lot31.RetraitHorsTiersOffensif && DansLeTiersOffensif(s)) return null;
        if (s.Gardien || s.Remise != null) return null;
        if (meilleure.Option is OptionTir or OptionCentre or OptionDribble or OptionDegagement) return null;
        if (!(meilleure.Reussite < _passeSurePari)) return null;
        // Un centre de l'ailier (R223) est un pari par nature : il garde sa place, comme pour R235.
        if ((meilleure.Option == OptionPasseAuSol || meilleure.Option == OptionPasseLobee) && EstUnCentreDeLAilier(s, meilleure.U, meilleure.V)) return null;
        NoteDOption? retrait = null;
        foreach (NoteDOption o in options)
        {
            if (o.Option != OptionPasseAuSol || !(o.Reussite >= _passeSurePari)) continue;
            if (!(s.U - o.U >= _retraitReculMin)) continue;
            if (Distance(s.U, s.V, o.U, o.V) > _passeSureLongueurMax) continue;
            if (EstUnCentreDeLAilier(s, o.U, o.V)) continue;
            if (retrait == null || o.Note > retrait.Note) retrait = o;
        }
        return retrait;
    }
}
