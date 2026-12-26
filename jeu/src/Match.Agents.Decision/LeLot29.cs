using Jeu.Match.Agents.Etat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// Lot 29 (2026-12-26), ÉTEINT PAR DÉFAUT (<see cref="InterrupteursDuLot29"/>) : éteint, le moteur redonne ses empreintes d'avant,
/// au bit près. Un interrupteur n'éteint que sa règle.
///
/// Le diagnostic (jeu/LISEZMOI.md, « Le lot 29 ») : la passe du moteur n'est pas perdue par un défaut de la Physique mais choisie
/// trop risquée. La réussite que le passeur attend (« p » des notes du porteur) est juste (58,5 % attendus, 58,5 % obtenus pour les
/// lobées ; 77,6 % et 76,3 % pour les passes au sol) : il maximise p × V(D) avec un coût de la perte faible (Qadv 0,006), donc il
/// prend des paris. Sans pression, 25 % de ses passes ont une réussite attendue sous 70 %, et une passe à 85 % existait dans neuf cas
/// sur dix. Le réel : 84,7 % des passes précises (Wyscout), 11,1 % de passes hautes seulement.
///
/// R235, LA PASSE SÛRE. Le comportement reproduit : un joueur qui a une passe franche ne tente pas le pari. Quand l'option que R49
/// retient est une passe (hors centre de l'ailier, R223) dont la réussite attendue est sous « passe_sure.pari », et qu'une passe
/// au sol d'au moins « passe_sure.reussite » existe à « passe_sure.longueur_max » ou moins du porteur, il joue cette passe sûre (la
/// mieux notée, à note égale la première de R32). Sans passe sûre (sous forte pression, p baisse pour toutes les passes), R49
/// reste. Le jeu seulement (ni remise, ni gardien). Aucun tirage. R234 passe devant. Le sens de la passe sûre n'est pas imposé :
/// c'est la note qui départage les passes sûres. SANS SOURCE pour les trois valeurs (point L29-1) : la moyenne réelle (84,7 %) et la
/// borne de 25 m (la consigne du CTO) ancrent « sûre » et « courte » ; « pari » est le seuil où le moteur est en dessous du réel.
///
/// R236, LE CHOIX DU LOB. Le comportement reproduit : la passe haute passe par-dessus ce qui ferme la ligne, ou couvre une longue
/// distance ; une passe courte dont la ligne au sol est ouverte se joue au sol. Réel (Wyscout, 1 493 587 passes,
/// `specs/moteur-de-match/calculs/passes_hautes_wyscout.py`) : passes hautes ou longues balles : 1,2 % sous 15 m, 5,4 % de 15 à 30 m,
/// 52,0 % au-delà de 30 m ; réussite 54 % (15 à 30 m) contre 90,6 % au sol. Moteur : 26 % de 15 à 30 m. La règle : vers un partenaire à
/// moins de « lobee.longueur_libre » du porteur, l'option lobée n'est pas notée (aucun tirage) quand la fermeture de la ligne au sol
/// vers lui (la même que R37) est sous « lobee.fermeture_min ». Les mêmes cibles sont écartées de « la meilleure passe suivante »
/// (R144 et R164) : une passe que le porteur ne jouera pas ne vaut pas dans la valeur d'un lieu. SANS SOURCE pour la fermeture
/// minimale (point L29-2) ; la distance de 30 m est la borne « longue » de la fiche Wyscout.
///
/// À VALIDER PAR RAPHAËL : (1) « passe_sure.pari » (0,70), « passe_sure.reussite » (0,85) et « passe_sure.longueur_max » (25 m) ; (2) « lobee.fermeture_min »
/// (0,5) ; (3) R235 ne remplace pas un centre de l'ailier ni une conduite ou un tir : seulement un pari de passe.
/// </summary>
public sealed partial class DecisionDesJoueurs
{
    /// <summary>Les interrupteurs du lot 29, tels que le moteur les règle. Éteints dans le jeu.</summary>
    public InterrupteursDuLot29 Lot29 { get; init; } = InterrupteursDuLot29.Eteints;

    // R235 et R236 : les cinq valeurs de donnees/reglages/agents.json, demandées règles allumées ou non.
    private double _passeSurePari, _passeSureReussite, _passeSureLongueurMax, _lobeeLongueurLibre, _lobeeFermetureMin;

    private void DemanderLesReglagesDuLot29(LecteurDeReglages reglages)
    {
        _passeSurePari = reglages.Demander("passe_sure.pari");
        if (!(_passeSurePari > 0.0 && _passeSurePari <= 1.0))
            throw LecteurDeReglages.MauvaisReglage("passe_sure.pari", "une réussite attendue, de 0 exclu à 1 : sous elle, la passe que le porteur retient est un pari (R235)");
        _passeSureReussite = reglages.Demander("passe_sure.reussite");
        if (!(_passeSureReussite > 0.0 && _passeSureReussite <= 1.0))
            throw LecteurDeReglages.MauvaisReglage("passe_sure.reussite", "une réussite attendue, de 0 exclu à 1 : à partir d'elle, une passe au sol est sûre (R235)");
        _passeSureLongueurMax = reglages.Demander("passe_sure.longueur_max");
        if (!(_passeSureLongueurMax > 0.0))
            throw LecteurDeReglages.MauvaisReglage("passe_sure.longueur_max", "une distance en mètres, positive : la passe sûre est jouée à cette distance du porteur ou moins (R235)");
        _lobeeLongueurLibre = reglages.Demander("lobee.longueur_libre");
        if (!(_lobeeLongueurLibre >= 0.0))
            throw LecteurDeReglages.MauvaisReglage("lobee.longueur_libre", "une distance en mètres, positive ou nulle : à partir d'elle la passe lobée est une option comme avant (R236)");
        _lobeeFermetureMin = reglages.Demander("lobee.fermeture_min");
        if (!(_lobeeFermetureMin > 0.0 && _lobeeFermetureMin <= 1.0))
            throw LecteurDeReglages.MauvaisReglage("lobee.fermeture_min", "une fermeture de ligne, de 0 exclu à 1 : à partir d'elle la ligne au sol est fermée et la passe peut passer par-dessus (R236)");
    }

    /// <summary>
    /// R236 : la passe lobée de longueur « d » n'est pas une option quand elle est courte (sous « lobee.longueur_libre ») et que la ligne
    /// au sol vers la même cible, de fermeture « fermeture », est ouverte (sous « lobee.fermeture_min »). Faux règle éteinte.
    /// </summary>
    private bool LobeEcartee(double d, double fermeture) =>
        Lot29.ChoixDuLob && d < _lobeeLongueurLibre && fermeture < _lobeeFermetureMin;

    /// <summary>
    /// R235 : l'option que le porteur retient à la place de son pari, ou rien. « meilleure » : l'option que R49 retient.
    /// </summary>
    private NoteDOption? LaPasseSure(Scene s, List<NoteDOption> options, NoteDOption? meilleure)
    {
        if (!Lot29.PasseSure || meilleure == null) return null;
        if (meilleure.Option != OptionPasseAuSol && meilleure.Option != OptionPasseLobee) return null;
        if (s.Gardien || s.Remise != null) return null;
        if (!(meilleure.Reussite < _passeSurePari)) return null;
        // Un centre de l'ailier (R223) est un pari par nature : il garde sa place (31 % de centres précis dans le réel).
        if (EstUnCentreDeLAilier(s, meilleure.U, meilleure.V)) return null;
        NoteDOption? sure = null;
        foreach (NoteDOption o in options)
        {
            if (o.Option != OptionPasseAuSol || !(o.Reussite >= _passeSureReussite)) continue;
            if (Distance(s.U, s.V, o.U, o.V) > _passeSureLongueurMax) continue;
            if (EstUnCentreDeLAilier(s, o.U, o.V)) continue;
            if (sure == null || o.Note > sure.Note) sure = o;
        }
        return sure;
    }
}
