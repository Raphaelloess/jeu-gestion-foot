using Jeu.Match.Agents.Etat;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// Lot 61 (2027-01-01), ÉTEINT PAR DÉFAUT (<see cref="InterrupteursDuLot61"/>) : éteint, le moteur redonne ses empreintes d'avant, au bit près. Un interrupteur n'éteint que sa règle. Aucune des deux règles ne tire
/// de hasard : R292 remplace l'option retenue par une autre option déjà notée (les tirages de R48 tombent aux mêmes endroits) ; R293 retire un terme de la note de la temporisation (aucun tirage dans ce terme).
///
/// Le diagnostic (jeu/LISEZMOI.md, « Le lot 61 » ; programme specs/moteur-de-match/calculs/temporisation_du_porteur_lot_61.py ; graines 1 à 4 de K15 = K14 + R290 + R291, sorties
/// qualite/balayage/2026-12-23/lot-61-*). Jugement de Raphaël (27 et 29/12, 31/12) : « sur les 3 vidéos les joueurs s'arrêtent toujours ou au moins avancent très très lentement avec le ballon ».
/// Mesuré : 11,7 % des décisions de jeu sont une temporisation ; l'adversaire de champ le plus proche est à moins de 2 m dans 35,0 % d'entre elles, à 2 à 4 m dans 56,4 %, à 4 m ou plus dans 8,5 % ;
/// un coéquipier libre devant le porteur dans 64,8 % et un appel (au sens de R292, ci-dessous) dans 51,4 % ; le champ de R292 (adversaire à 2 m ou plus, aucun appel) est de 30,1 % des temporisations ; la temporisation gagne de 0,0025 (médiane) sur la meilleure autre option ; sa note vient de
/// l'attente du démarquage (R144 : la meilleure passe dans une demi-seconde, composante « attente ») dans 64 % des cas, pour un gain médian de 0,028 sur garder le ballon sans attendre : le gain de l'attente décide
/// seul. Les arrêts du porteur (92,0 par match) sont à 88 % avec un adversaire à moins de 2 m (protection) et 61,4 % sont une temporisation.
///
/// R292, LE PORTEUR QUE RIEN NE PRESSE ET QUE PERSONNE N'ATTEND AVANCE. Le comportement reproduit : un joueur ne reste pas en place avec le ballon quand personne ne le presse et qu'aucun coéquipier ne fait de course
/// pour lui : il avance vers l'espace (la possession individuelle réelle dure 2,49 s en moyenne, recherche/statistiques/08, fait 1 ; le regard du porteur se stabilise à 4 m de l'adversaire et baisse sous 1 m, fait 5 ;
/// attendre coûte dans le vrai jeu, fait 6 : « une attente gratuite n'a pas ce comportement »). La « pression » est la définition de Driblab : un défenseur à moins de 2 m
/// (recherche/statistiques/04-passes-controles-choix.md, P13). Règle : quand l'option retenue est la temporisation, qu'aucun adversaire de champ n'est à moins de « protection.rayon » du
/// porteur et qu'aucun coéquipier ne s'offre (<see cref="UnCoequipierSOffre"/>), il joue la conduite la mieux notée dont la réussite est d'au moins « passe_sure.pari » ; sans telle conduite, rien ne change.
/// R260 (lot 44) fait déjà cela à 4 m ou plus, gardien compris, sans regarder les coéquipiers : R292 le fait dès 2 m, et garde l'attente quand un coéquipier fait un appel.
///
/// R293, LA NOTE DE L'ATTENTE SERT À PROTÉGER. Le comportement reproduit : on attend le ballon pour protéger (un adversaire tout près, un ballon à couvrir) ou pour servir un coéquipier qui se démarque, pas pour rien. Règle : la
/// note de la temporisation (R141, 3 et R144) ne compte N*, la meilleure passe dans une demi-seconde, que si un adversaire de champ est à moins de « protection.rayon » du porteur ou si un coéquipier s'offre ;
/// sinon elle vaut garder le ballon (p_t × Q − w × (1 − p_t) × Qadv), sans le gain de l'attente. Les autres options ne changent pas.
///
/// À VALIDER PAR RAPHAËL : (1) « protection.rayon » 2,0 m : la définition de la pression de Driblab (hypothèse pour le porteur, point L61-1) ; (2) ce qu'est un appel (point L61-2) : un coéquipier de champ devant le porteur,
/// à « passe_sure.longueur_max » ou moins de lui, dont l'adversaire le plus proche (gardien compris) est à « occasion.demarque_min » ou plus, qui court vers l'avant à « elan.vitesse_min » ou plus : trois valeurs déjà
/// dans le fichier, aucune mesure réelle d'un appel ; (3) R292 réutilise « passe_sure.pari » (0,7) ; (4) rien dans les sources ne dit combien de temps un porteur réel attend sans pression : le lot ne fixe aucune durée.
/// </summary>
public sealed partial class DecisionDesJoueurs
{
    /// <summary>Les interrupteurs du lot 61, tels que le moteur les règle. Éteints dans le jeu.</summary>
    public InterrupteursDuLot61 Lot61 { get; init; } = InterrupteursDuLot61.Eteints;

    // La valeur de donnees/reglages/agents.json, demandée règles allumées ou non.
    private double _protectionRayon;

    private void DemanderLesReglagesDuLot61(LecteurDeReglages reglages)
    {
        _protectionRayon = reglages.Demander("protection.rayon");
        if (!(_protectionRayon >= 0.0))
            throw LecteurDeReglages.MauvaisReglage("protection.rayon", "une distance en mètres, positive ou nulle : R292 et R293, un adversaire de champ plus près que cela du porteur est une vraie pression (0 : personne ne presse jamais)");
    }

    /// <summary>Lot 61 : la règle qui a remplacé le choix à cette décision (pour les notes du porteur) ; rien sinon.</summary>
    private string? _regleDuLot61;

    /// <summary>Lot 61 : garde le nom de la règle quand elle rend une option, pour les notes du porteur.</summary>
    private NoteDOption? EnRegle61(string regle, NoteDOption? option)
    {
        if (option != null) _regleDuLot61 = regle;
        return option;
    }

    /// <summary>Vrai quand un adversaire de champ (le gardien ne compte pas) est à moins de « protection.rayon » du porteur : il y a un ballon à couvrir.</summary>
    private bool LeBallonEstACouvrir(Scene s)
    {
        foreach ((double au, double av, bool gardien) in s.Adversaires)
            if (!gardien && Distance(au, av, s.U, s.V) < _protectionRayon) return true;
        return false;
    }

    /// <summary>
    /// Vrai quand un coéquipier de champ fait un appel pour le porteur : devant lui, à « passe_sure.longueur_max » ou moins, libre (aucun adversaire, gardien compris, à moins de « occasion.demarque_min » de lui),
    /// et qui court vers l'avant (sa vitesse dans le sens de l'attaque d'au moins « elan.vitesse_min »).
    /// </summary>
    private bool UnCoequipierSOffre(Scene s)
    {
        foreach ((JoueurVu j, double ju, double jv) in s.Partenaires)
        {
            if (j.EstGardien || !(ju > s.U)) continue;
            if (Distance(ju, jv, s.U, s.V) > _passeSureLongueurMax) continue;
            if (!(s.Sens * j.Vx >= _elanVitesseMin)) continue;
            double? plusProche = PlusProcheAdversaire(s, ju, jv);
            if (plusProche == null || plusProche.Value >= _occasionDemarqueMin) return true;
        }
        return false;
    }

    /// <summary>R293 : vrai quand la note de la temporisation garde le gain de l'attente du démarquage (N*) : règle éteinte, ou un ballon à couvrir, ou un coéquipier qui s'offre.</summary>
    private bool LAttenteSeJustifie(Scene s) =>
        !Lot61.LAttenteSertAProteger || LeBallonEstACouvrir(s) || UnCoequipierSOffre(s);

    /// <summary>
    /// R292 : la conduite que le porteur joue à la place de sa temporisation, ou rien : règle éteinte, option retenue qui n'est pas l'attente (une remise et le gardien ne notent que des passes : ils n'ont jamais la temporisation), un adversaire de champ à moins de
    /// « protection.rayon », un coéquipier qui s'offre, ou aucune conduite assez sûre. « retenue » : l'option que R49 ou une règle précédente retient.
    /// </summary>
    private NoteDOption? LePorteurQueRienNePresseAvanceChoisit(Scene s, List<NoteDOption> options, NoteDOption? retenue)
    {
        if (!Lot61.LePorteurQueRienNePresseAvance || retenue == null || retenue.Option != OptionTemporisation) return null;
        if (LeBallonEstACouvrir(s) || UnCoequipierSOffre(s)) return null;
        NoteDOption? conduite = null;
        foreach (NoteDOption o in options)
        {
            if (!(o.Option is OptionConduiteBut or OptionConduiteDroite or OptionConduiteGauche or OptionConduiteAile) || !(o.Reussite >= _passeSurePari)) continue;
            if (conduite == null || o.Note > conduite.Note) conduite = o;
        }
        return conduite;
    }
}
