using Jeu.Match.Agents.Etat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// Lot 35 (2026-12-26), ÉTEINT PAR DÉFAUT (<see cref="InterrupteursDuLot35"/>) : éteint, le moteur redonne ses empreintes d'avant, au bit
/// près. Un interrupteur n'éteint que sa règle.
///
/// Le diagnostic (jeu/LISEZMOI.md, « Le lot 35 ») : l'hypothèse « le porteur attend trop longtemps devant le but » est REFUTÉE sur les notes des
/// graines 1 à 4 (plus14) : il joue en 1,59 s en moyenne dans le tiers offensif (médiane 0,70 s) ; sur 106 possessions où un partenaire est
/// libre devant lui, 94 % finissent par un geste en 2 s ou moins. Ce qui est mesuré : la temporisation du tiers offensif est notée par N* (R144,
/// la meilleure passe dans une demi-seconde) dans 92 % des cas, et N* est une prédiction trop haute (24 % au-dessus de la meilleure passe
/// réellement notée une demi-seconde plus tard) ; dans 54 décisions sur 722, le porteur attend alors qu'une passe sûre devant un partenaire
/// libre, ou un tir de bonne chance, est déjà sous ses yeux.
///
/// R244, LA PASSE DEVANT SANS ATTENDRE. Le comportement reproduit (recherche/statistiques/08, faits 1, 5 et 6 : un joueur de champ garde le
/// ballon 2,5 s en moyenne, la perte d'une passe monte quand le défenseur le plus rapide est près, le porteur regarde moins ses options
/// quand l'adversaire est à moins de 4 m) : le porteur qui a un partenaire libre devant lui n'attend pas une meilleure passe, il la joue. La
/// règle : dans le tiers offensif (« retrait.tiers_offensif_depuis », comme R240), quand l'option que R49 retient est la temporisation, le
/// porteur joue la passe au sol la mieux notée qui (a) gagne au moins « occasion.gain_min » vers le but adverse, (b) a une réussite attendue
/// d'au moins « passe_sure.pari » (pas un pari : R235), (c) mesure « passe_sure.longueur_max » ou moins, (d) va vers un partenaire dont
/// l'adversaire le plus proche est à « occasion.demarque_min » ou plus, (e) n'est pas un centre de l'ailier (R223). Sans telle passe, R49 reste.
/// Le jeu seulement (ni remise, ni gardien). Aucun tirage.
///
/// R245, LE TIR SANS ATTENDRE. Même porte : R49 retient la temporisation dans le tiers offensif ; le porteur tire si l'option « tir » est
/// notée, que le but est à « occasion.tir_distance_max » ou moins, et que la chance brute du tir (R134) atteint « occasion.tir_chance_min ».
/// R244 et R245 allumées ensemble : la mieux notée des deux options (la passe ou le tir) est jouée ; R245 seule : le tir seul.
///
/// À VALIDER PAR RAPHAËL : (1) les quatre valeurs « occasion.* » sont SANS SOURCE directe (points L35-1 à L35-4) : 4 m est la distance où le
/// regard du porteur se stabilise (Jordet et al., fiche 08, fait 5), pas une mesure de ce que le joueur appelle « libre » ; 10 m est la
/// borne de la classe « avant » (Wyscout) ; 18 m et 0,113 sont la borne et les buts par tir de la zone « 11 à 18 m » (fiche 09c), une convention
/// de classement ; (2) R244 réutilise « passe_sure.pari » (0,70) et « passe_sure.longueur_max » (25 m), sans source (point L29-1) ; (3) R244 et
/// R245 ne remplacent que la temporisation : la conduite (36 % des décisions du tiers offensif) n'est pas touchée.
/// </summary>
public sealed partial class DecisionDesJoueurs
{
    /// <summary>Les interrupteurs du lot 35, tels que le moteur les règle. Éteints dans le jeu.</summary>
    public InterrupteursDuLot35 Lot35 { get; init; } = InterrupteursDuLot35.Eteints;

    // R244 et R245 : les valeurs de donnees/reglages/agents.json, demandées règles allumées ou non.
    private double _occasionGainMin, _occasionDemarqueMin, _occasionTirDistanceMax, _occasionTirChanceMin;

    private void DemanderLesReglagesDuLot35(LecteurDeReglages reglages)
    {
        _occasionGainMin = reglages.Demander("occasion.gain_min");
        if (!(_occasionGainMin >= 0.0))
            throw LecteurDeReglages.MauvaisReglage("occasion.gain_min", "une distance en mètres, positive ou nulle : la passe que R244 joue sans attendre gagne au moins cette distance vers le but adverse");
        _occasionDemarqueMin = reglages.Demander("occasion.demarque_min");
        if (!(_occasionDemarqueMin >= 0.0))
            throw LecteurDeReglages.MauvaisReglage("occasion.demarque_min", "une distance en mètres, positive ou nulle : l'adversaire le plus proche du receveur de R244 est au moins à cette distance");
        _occasionTirDistanceMax = reglages.Demander("occasion.tir_distance_max");
        if (!(_occasionTirDistanceMax > 0.0))
            throw LecteurDeReglages.MauvaisReglage("occasion.tir_distance_max", "une distance en mètres, strictement positive : le but est à cette distance ou moins du porteur que R245 fait tirer");
        _occasionTirChanceMin = reglages.Demander("occasion.tir_chance_min");
        if (!(_occasionTirChanceMin >= 0.0 && _occasionTirChanceMin <= 1.0))
            throw LecteurDeReglages.MauvaisReglage("occasion.tir_chance_min", "une probabilité, de 0 à 1 : la chance brute du tir que R245 fait jouer atteint cette valeur");
    }

    /// <summary>
    /// R244 et R245 : l'option que le porteur joue à la place de la temporisation, ou rien. « meilleure » : l'option que R49 retient.
    /// </summary>
    private NoteDOption? LOccasionSeJoue(Scene s, List<NoteDOption> options, NoteDOption? meilleure)
    {
        if (!(Lot35.PasseDevantSansAttendre || Lot35.TirDevantSansAttendre) || meilleure == null) return null;
        if (meilleure.Option != OptionTemporisation) return null;
        if (s.Gardien || s.Remise != null || !DansLeTiersOffensif(s)) return null;
        NoteDOption? jouee = null;
        if (Lot35.PasseDevantSansAttendre)
        {
            foreach (NoteDOption o in options)
            {
                if (o.Option != OptionPasseAuSol || !(o.Reussite >= _passeSurePari)) continue;
                if (!(o.U - s.U >= _occasionGainMin)) continue;
                if (Distance(s.U, s.V, o.U, o.V) > _passeSureLongueurMax) continue;
                if (EstUnCentreDeLAilier(s, o.U, o.V)) continue;
                if (!RecepteurLibre(s, o.Partenaire)) continue;
                if (jouee == null || o.Note > jouee.Note) jouee = o;
            }
        }
        if (Lot35.TirDevantSansAttendre)
        {
            NoteDOption? tir = options.Find(o => o.Option == OptionTir);
            if (tir != null && Distance(s.U, s.V, _longueur, 0.0) <= _occasionTirDistanceMax && tir.Reussite >= _occasionTirChanceMin
                && (jouee == null || tir.Note > jouee.Note))
                jouee = tir;
        }
        return jouee;
    }

    /// <summary>R244 : le partenaire « numero » a son adversaire le plus proche (gardien compris) à « occasion.demarque_min » ou plus.</summary>
    private bool RecepteurLibre(Scene s, int? numero)
    {
        foreach ((JoueurVu j, double ju, double jv) in s.Partenaires)
        {
            if (j.Numero != numero) continue;
            double? plusProche = PlusProcheAdversaire(s, ju, jv);
            return plusProche == null || plusProche.Value >= _occasionDemarqueMin;
        }
        return false;
    }
}
