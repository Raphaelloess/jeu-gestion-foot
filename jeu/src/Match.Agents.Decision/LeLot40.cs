using Jeu.Match.Agents.Etat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// Lot 40 (2026-12-26), ÉTEINT PAR DÉFAUT (<see cref="InterrupteursDuLot40"/>) : éteint, le moteur redonne ses empreintes d'avant, au bit près. Un interrupteur
/// n'éteint que sa règle.
///
/// R251, LA PASSE RISQUÉE EST RARE ET MILLIMÉTRÉE. Le comportement reproduit (jugement de Raphaël du 26/12 sur quatre passes de la graine 1, puis sa
/// précision de 19 h : « des fois un joueur tente quand même la passe même avec un défenseur sur la ligne, s'il est vraiment confiant, mais c'est rare et
/// ça ne passe que si la passe est millimétrée » ; la lobée au-dessus d'un défenseur collé au passeur : « une excellente passe, très rare, par les
/// meilleurs joueurs du monde »). Réel : Wyscout ne donne pas la position des défenseurs ; le repère le plus proche, les passes en profondeur (« Smart pass »),
/// est un MAJORANT : 7,78 par équipe et par match, 1,90 % des passes, 40,0 % précises (1 826 matchs ; `passes_en_profondeur_wyscout_lot_40.py`).
/// La règle : quand l'option que le porteur allait jouer est « risquée », il la joue seulement s'il est confiant ET assez précis ; sinon il joue la meilleure
/// option qui n'est pas une passe risquée. Une option est risquée : une passe au sol dont la fermeture f de R37 est d'au moins « risque.fermeture_min »
/// (ni un centre de l'ailier, R223), ou une passe lobée avec un adversaire de champ collé au passeur sur sa ligne (l'écran de R250, lu ici sans l'interrupteur
/// de R250). Confiant : un tirage u < « risque.confiance_base » + « risque.confiance_passe » × (note de passe − 0,5) (le moteur n'a pas d'état de forme ni de
/// dernier résultat : hypothèse). Assez précis : l'écart-type de l'erreur de visée à l'arrivée, distance × tan(« passe.erreur_angle » × E) (× « passe.lobee_facteur_erreur »
/// pour une lobée), au plus « risque.ecart_max » ; E est le facteur d'erreur de R51 du passeur à cet instant (le même exemplaire que la Physique) : note de passe,
/// pression, course. La Décision ne change PAS la réussite de la passe : c'est la Physique, avec cette erreur de visée, qui la fait passer ou non.
/// Tire d'abord, refuse ensuite : le tirage de confiance est fait à chaque décision dont l'option retenue est risquée (un seul), puis les deux conditions sont lues ;
/// les tirages du bruit de R48 sont faits avant, comme sans la règle. Jeu seulement (ni remise, ni gardien).
///
/// R252, LE MARQUEUR DU RECEVEUR NE COUPE PAS LA LIGNE (voir LaLigneDePasse.cs, « ZoneDuReceveur ») : avec R249, un défenseur lancé qui court vers la rencontre du
/// receveur y arrive juste après le ballon et ferme la ligne (cas 4 de Raphaël : f 0 → 0,51 avec R249, à cause du marqueur du receveur B2, pas de B3 qui
/// court à côté de la ligne). Les points du ballon à moins de « pression.rayon » de la rencontre ne comptent plus pour un défenseur lancé qui y arrive après le ballon : à cette distance le
/// receveur a le ballon à ses pieds, le défenseur dispute la réception, que le terme de réception de R37 (point 98) pèse déjà. Sans valeur à elle (elle lit « pression.rayon »).
///
/// À VALIDER PAR RAPHAËL : (1) les quatre valeurs « risque.* » sont SANS SOURCE (points L40-1 à L40-3) ; (2) ce qui rend un passeur « confiant » : le moteur n'a ni forme
/// ni dernier résultat, seulement la note de passe et un tirage ; (3) R251 écarte aussi la passe lobée sous écran des passeurs moyens, même à 10 m.
/// </summary>
public sealed partial class DecisionDesJoueurs
{
    /// <summary>Les interrupteurs du lot 40, tels que le moteur les règle. Éteints dans le jeu.</summary>
    public InterrupteursDuLot40 Lot40 { get; init; } = InterrupteursDuLot40.Eteints;

    /// <summary>Ce que R251 a fait à la décision en cours (« tente », « refuse »), pour les notes du porteur seulement ; rien n'en dépend.</summary>
    private string? _pariRisque;

    private double _risqueFermetureMin, _risqueConfianceBase, _risqueConfiancePasse, _risqueEcartMax, _risqueErreurAngle, _risqueFacteurLobee;

    private void DemanderLesReglagesDuLot40(LecteurDeReglages reglages)
    {
        _risqueFermetureMin = reglages.Demander("risque.fermeture_min");
        if (!(_risqueFermetureMin > 0.0 && _risqueFermetureMin <= 1.0))
            throw LecteurDeReglages.MauvaisReglage("risque.fermeture_min", "une fermeture de ligne, de 0 exclu à 1 : à partir d'elle la passe au sol est risquée (R251)");
        _risqueConfianceBase = reglages.Demander("risque.confiance_base");
        if (!(_risqueConfianceBase >= 0.0 && _risqueConfianceBase <= 1.0))
            throw LecteurDeReglages.MauvaisReglage("risque.confiance_base", "une probabilité, de 0 à 1 : celle qu'un passeur de note de passe 50 tente la passe risquée (R251)");
        _risqueConfiancePasse = reglages.Demander("risque.confiance_passe");
        if (!(_risqueConfiancePasse >= 0.0))
            throw LecteurDeReglages.MauvaisReglage("risque.confiance_passe", "positive ou nulle : ce que la note de passe ajoute à la probabilité d'être confiant (R251)");
        _risqueEcartMax = reglages.Demander("risque.ecart_max");
        if (!(_risqueEcartMax >= 0.0))
            throw LecteurDeReglages.MauvaisReglage("risque.ecart_max", "une distance en mètres, positive ou nulle : l'erreur de visée à l'arrivée au-delà de laquelle une passe risquée n'est pas tentée (R251)");
        // Deux valeurs de la Physique, lues aussi ici : le passeur connaît sa propre précision (la même formule que la frappe).
        _risqueErreurAngle = reglages.Demander("passe.erreur_angle");
        _risqueFacteurLobee = reglages.Demander("passe.lobee_facteur_erreur");
    }

    /// <summary>R251 : vrai si l'option est une passe risquée (voir le résumé). « fermeture » : celle de R37 pour une passe au sol.</summary>
    private bool EstUnePasseRisquee(Scene s, NoteDOption o, DetailDOption detail)
    {
        if (o.Option == OptionPasseAuSol)
            return detail.Fermeture is double f && f >= _risqueFermetureMin && !EstUnCentreDeLAilier(s, o.U, o.V);
        if (o.Option == OptionPasseLobee)
            return UnEcranDevantLePasseur(s, o.U, o.V) && !EstUnCentreDeLAilier(s, o.U, o.V);
        return false;
    }

    /// <summary>R251 : l'écart-type, en mètres, de l'erreur de visée de la passe vers (u ; v) à l'arrivée, pour ce passeur à cet instant.</summary>
    private double EcartDeVisee(Scene s, NoteDOption o)
    {
        double e = _modeleDuTir.FacteurDErreur(s.Photo, s.Porteur, "passe");
        double angle = _risqueErreurAngle * e * DegresEnRadians * (o.Option == OptionPasseLobee ? _risqueFacteurLobee : 1.0);
        return Distance(s.U, s.V, o.U, o.V) * Maths.Sinus(angle) / Maths.Cosinus(angle);
    }

    /// <summary>
    /// R251 : l'option que le porteur joue à la place de « retenue » (la meilleure option qui n'est pas une passe risquée), ou rien : règle éteinte, option
    /// retenue qui n'est pas risquée, ou risquée mais tentée (confiant et assez précis), ou aucune autre option. Le tirage de confiance se fait avant tout refus.
    /// </summary>
    private NoteDOption? LaPasseRisqueeEstRare(Scene s, List<NoteDOption> options, List<DetailDOption> details, NoteDOption? retenue, Hasard flux)
    {
        if (!Lot40.PasseRisqueeRare || retenue == null) return null;
        if (s.Gardien || s.Remise != null) return null;
        int rang = options.IndexOf(retenue);
        if (rang < 0 || !EstUnePasseRisquee(s, retenue, details[rang])) return null;
        double confiance = Maths.Borner(_risqueConfianceBase + _risqueConfiancePasse * (N(s, "passe") - 0.5), 0.0, 1.0);
        bool confiant = flux.Unite() < confiance;
        if (confiant && EcartDeVisee(s, retenue) <= _risqueEcartMax)
        {
            _pariRisque = "tente";
            return null;
        }
        _pariRisque = "refuse";
        NoteDOption? autre = null;
        for (int i = 0; i < options.Count; i++)
        {
            if (EstUnePasseRisquee(s, options[i], details[i])) continue;
            if (autre == null || options[i].Note > autre.Note) autre = options[i];
        }
        return autre;
    }
}
