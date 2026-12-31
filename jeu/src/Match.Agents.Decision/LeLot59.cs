using Jeu.Match.Agents.Etat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// Lot 59 (2026-12-31), ÉTEINT PAR DÉFAUT (<see cref="InterrupteursDuLot59"/>) : éteint, le moteur redonne ses empreintes d'avant, au bit près. Un interrupteur n'éteint que sa règle. Aucune des deux règles ne
/// tire de hasard : elles ne lisent que des notes déjà tirées (R48) et remplacent l'option retenue par une autre option déjà notée ; les tirages du bruit tombent aux mêmes endroits.
///
/// Le diagnostic (jeu/LISEZMOI.md, « Le lot 59 » ; programmes specs/moteur-de-match/calculs/decision_en_contre_attaque_lot_59.py et contre_attaque_wyscout_lot_59.py ; graines 1 à 4 de la configuration G, sorties
/// qualite/balayage/2026-12-23/lot-59-*). Jugement de Raphaël (31/12, action 1, graine 1, pas 25582) : « la perte de balle du 7 rouge est une énorme erreur : dans une contre-attaque comme celle-là le choix du 7 est
/// incompréhensible, en plus du fait qu'il loupe sa passe ». La décision lue : B7, pressé (0,83), joue une passe au sol de 26 m vers l'aile (réussite estimée 0,63) ; sa note devance de 0,0001 celle de la
/// temporisation ; sans le bonus d'aile de R222 (0,0079) elle serait derrière de 0,0078 ; un défenseur lancé à 6,3 m/s ferme la ligne (retard 0,20 s sur le ballon avec sa course, 0,86 s départ arrêté) et la coupe.
/// Sur G (graines 1 à 4) : les passes que le bonus d'aile fait gagner ET dont la réussite estimée est sous 0,7 sont perdues dans 33,7 % des cas (18,0 % pour les autres) ; 60,7 % des passes dont la ligne est fermée
/// par la course d'un défenseur que la Décision lit ouverte sont perdues (11,4 % pour les autres).
///
/// R288, LE BONUS NE FAIT PAS GAGNER LE PARI. Le comportement reproduit : un joueur ne tente pas une passe plus risquée que de garder le ballon parce qu'un bonus de lot (ici la préférence d'écarter le jeu, R222)
/// la pousse : la préférence d'écarter est une inclination, pas un gain, et R222 le dit déjà (R144 ne lit pas la préférence : « sinon attendre vaudrait autant que donner »). Règle : quand l'option retenue est une passe
/// (hors centre de l'ailier, R223) qui porte un bonus d'aile, que son risque est plus grand que celui de garder le ballon (réussite estimée sous « passe_sure.pari », R235 ; ou, pour une passe au sol, ligne qui devient
/// plus fermée quand chaque adversaire garde sa vitesse du moment pendant sa réaction, la lecture de R249 appliquée à cette seule passe), et qu'une option où il garde le ballon (temporisation ou conduite, réussite
/// d'au moins « passe_sure.pari ») la bat une fois le bonus retiré de la passe, il joue la mieux notée de ces options. Aucune valeur de réglage propre ; le bonus est lu dans la valeur de R140 (allumée dans
/// la configuration d'ensemble). Source du comportement : Wyscout ouvert 2017-18, 82,8 % de passes précises ; première passe d'une possession 78,2 % ; recherche/statistiques/08, fait 6 (la perte monte quand le temps
/// d'arrivée du défenseur baisse) et fait 9 (74 % de pertes du porteur pressé qui vient de récupérer le ballon) ; le « pari » de R235 est déjà la borne de 0,7.
///
/// R289, LA CONTRE-ATTAQUE SE CONDUIT. Le comportement reproduit : après une récupération, l'équipe sort le ballon en le portant autant qu'en le passant. Wyscout ouvert 2017-18 (1 826 matchs ;
/// qualite/balayage/2026-12-23/lot-59-contre-attaque-wyscout.txt) : parmi les gestes avec ballon des événements étiquetés « contre-attaque » (tag 1901), la passe pèse 67,0 % (85,3 % hors contre-attaque), la conduite
/// (« Acceleration ») 12,2 % (1,1 %), le dribble 14,6 % (11,5 %), le tir 6,1 % (2,1 %). Le moteur, lui, choisit pareil en contre-attaque et ailleurs (passe 27,8 % contre 27,5 % des décisions de jeu). Règle : dans les
/// « transition.duree » pas qui suivent la prise du ballon en jeu par son équipe (le pas de la prise est daté par SuivreLeLot44 ; jamais une remise), avec au plus « transition.adversaires_max » adversaires de
/// champ devant le ballon (la moitié des dix : « lignes ouvertes »), le porteur dont l'option retenue est une passe (hors centre de l'ailier) ou la temporisation joue à la place la conduite la mieux notée dont la
/// réussite est d'au moins « passe_sure.pari » et dont la fermeture est d'au plus « transition.fermeture_max » (de la place devant lui), quand l'avantage sans bruit de l'option retenue sur cette conduite ne dépasse pas
/// deux fois l'amplitude du bruit de ses propres notes (R48 : « decision.bruit » × (1 − qualité) + « decision.bruit_pression » × pression × (1 − sang-froid)) : un écart que son propre bruit de jugement renverse
/// déjà. Sans telle conduite, rien ne change.
///
/// À VALIDER PAR RAPHAËL : (1) « transition.duree » 80 pas (8 s : la médiane des suites étiquetées contre-attaque est de 6,2 s, le centile 75 de 10,3 s ; sans source plus précise, point L59-1) ;
/// (2) « transition.adversaires_max » 5 (la moitié des adversaires de champ ; point L59-2, sans source) ; (3) « transition.fermeture_max » 0,5 (l'adversaire le plus proche de la conduite à la moitié de
/// « conduite.espace_libre » au moins ; point L59-3, sans source) ; (4) R288 et R289 réutilisent « passe_sure.pari » (0,7) ; (5) R288 ne lit le bonus que dans la valeur de R140 (le chemin d'avant R140 n'a pas
/// de bonus noté) ; (6) la « contre-attaque » du moteur est définie par le temps depuis la prise du ballon et les adversaires devant, sans la direction de la prise.
/// </summary>
public sealed partial class DecisionDesJoueurs
{
    /// <summary>Les interrupteurs du lot 59, tels que le moteur les règle. Éteints dans le jeu.</summary>
    public InterrupteursDuLot59 Lot59 { get; init; } = InterrupteursDuLot59.Eteints;

    // Les valeurs de donnees/reglages/agents.json, demandées règles allumées ou non.
    private long _transitionDuree;
    private double _transitionAdversairesMax, _transitionFermetureMax;

    private void DemanderLesReglagesDuLot59(LecteurDeReglages reglages)
    {
        _transitionDuree = (long)reglages.Demander("transition.duree");
        if (!(_transitionDuree >= 0))
            throw LecteurDeReglages.MauvaisReglage("transition.duree", "un nombre de pas, positif ou nul : R289, le temps après la prise du ballon en jeu pendant lequel le porteur de la contre-attaque conduit (0 : jamais)");
        _transitionAdversairesMax = reglages.Demander("transition.adversaires_max");
        if (!(_transitionAdversairesMax >= 0.0))
            throw LecteurDeReglages.MauvaisReglage("transition.adversaires_max", "un nombre d'adversaires de champ, positif ou nul : R289, au plus combien sont devant le ballon pour que les lignes adverses soient ouvertes");
        _transitionFermetureMax = reglages.Demander("transition.fermeture_max");
        if (!(_transitionFermetureMax >= 0.0 && _transitionFermetureMax <= 1.0))
            throw LecteurDeReglages.MauvaisReglage("transition.fermeture_max", "une fermeture de 0 à 1 : R289, la fermeture au plus de la conduite qui a de la place devant elle (0 : seulement une conduite sans aucun adversaire à portée)");
    }

    /// <summary>Vrai pour l'option où le porteur garde le ballon : la temporisation ou une conduite.</summary>
    private static bool EstUnGarder(string option) => option == OptionTemporisation || option is OptionConduiteBut or OptionConduiteDroite or OptionConduiteGauche or OptionConduiteAile;

    /// <summary>
    /// R288 : vrai quand la ligne de cette passe au sol est plus fermée avec la vitesse du moment de chaque adversaire (R249) que dans la lecture de la Décision (adversaires arrêtés pendant leur réaction).
    /// Calculé sur cette seule passe, sans lire l'interrupteur du lot 39 : allumé, la scène donne déjà aux adversaires leur vitesse et la comparaison est nulle.
    /// </summary>
    private bool LaCourseFermeLaLigne(Scene s, NoteDOption passe)
    {
        if (passe.Option != OptionPasseAuSol || passe.Partenaire is not int numero) return false;
        foreach ((JoueurVu j, double ju, double jv) in s.Partenaires)
        {
            if (j.Numero != numero) continue;
            PassePrevue prevue = LaLigneDePasse.Prevoir(_ligne, s.U, s.V, passe.U, passe.V, AdversaireDeLaLigne(j, ju, jv));
            double auRepos = LaLigneDePasse.Fermeture(_ligne, prevue, s.AdversairesDeLaLigne);
            var lances = new List<AdversaireDeLaLigne>(s.AdversairesDeLaLigne.Count);
            foreach (JoueurVu a in s.Photo.Joueurs)
            {
                if (a.Equipe == s.Equipe.Nom) continue;
                lances.Add(AdversaireDeLaLigne(a, U(s.Sens, a.X), V(s.Sens, a.Y)) with { Vu = s.Sens * a.Vx, Vv = -s.Sens * a.Vy });
            }
            return LaLigneDePasse.Fermeture(_ligne, prevue, lances) > auRepos;
        }
        return false;
    }

    /// <summary>
    /// R288 : l'option où le porteur garde le ballon à la place de la passe retenue que seul son bonus d'aile faisait gagner, ou rien. « details » est au même rang que « options » ; sans lui, rien ne change.
    /// </summary>
    private NoteDOption? LeBonusNeFaitPasGagnerLePariChoisit(Scene s, List<NoteDOption> options, List<DetailDOption>? details, NoteDOption? retenue)
    {
        if (!Lot59.LeBonusNeFaitPasGagnerLePari || retenue == null || details == null) return null;
        if (s.Gardien || s.Remise != null) return null;
        if (!EstUnePasseDeChamp(s, retenue)) return null;
        int rang = options.IndexOf(retenue);
        if (rang < 0 || rang >= details.Count) return null;
        double bonus = details[rang].Valeur?.PreferenceDAile ?? 0.0;
        if (!(bonus > 0.0)) return null;
        if (!(retenue.Reussite < _passeSurePari) && !LaCourseFermeLaLigne(s, retenue)) return null;
        double sansBonus = retenue.Note - bonus;
        NoteDOption? garder = null;
        foreach (NoteDOption o in options)
        {
            if (!EstUnGarder(o.Option) || !(o.Reussite >= _passeSurePari) || !(o.Note > sansBonus)) continue;
            if (garder == null || o.Note > garder.Note) garder = o;
        }
        return garder;
    }

    /// <summary>R289 : vrai quand l'équipe du porteur a pris le ballon en jeu depuis « transition.duree » pas ou moins et qu'au plus « transition.adversaires_max » adversaires de champ sont devant le ballon.</summary>
    private bool EnContreAttaque(Scene s)
    {
        long prise = _lot44PasDeLaPerte[Rang(Autre(s.Equipe.Nom))];
        if (prise == long.MinValue || s.Photo.Pas - prise > _transitionDuree) return false;
        int devant = 0;
        foreach ((double au, _, bool gardien) in s.Adversaires)
            if (!gardien && au > s.U) devant++;
        return devant <= _transitionAdversairesMax;
    }

    /// <summary>
    /// R289 : la conduite que le porteur joue à la place d'une passe ou d'une attente dont l'avantage est dans son propre bruit, en contre-attaque, ou rien.
    /// </summary>
    private NoteDOption? LaContreAttaqueSeConduitChoisit(Scene s, List<NoteDOption> options, List<DetailDOption>? details, NoteDOption? retenue)
    {
        if (!Lot59.LaContreAttaqueSeConduit || retenue == null || details == null) return null;
        if (s.Gardien || s.Remise != null) return null;
        bool passe = retenue.Option is OptionPasseAuSol or OptionPasseLobee;
        if (!passe && retenue.Option != OptionTemporisation) return null;
        if (passe && EstUnCentreDeLAilier(s, retenue.U, retenue.V)) return null;
        int rang = options.IndexOf(retenue);
        if (rang < 0 || rang >= details.Count) return null;
        if (!EnContreAttaque(s)) return null;
        int meilleur = -1;
        for (int i = 0; i < options.Count && i < details.Count; i++)
        {
            NoteDOption o = options[i];
            if (!(o.Option is OptionConduiteBut or OptionConduiteDroite or OptionConduiteGauche or OptionConduiteAile) || !(o.Reussite >= _passeSurePari)) continue;
            if (!(details[i].Fermeture is double f && f <= _transitionFermetureMax)) continue;
            if (meilleur < 0 || o.Note > options[meilleur].Note) meilleur = i;
        }
        if (meilleur < 0) return null;
        // L'amplitude du bruit de R48 sur une note de ce porteur ; deux notes bruitées peuvent s'inverser d'au plus le double.
        double bruit = _note.Bruit * (1.0 - N(s, "qualite_decision")) + _note.BruitPression * s.Pression * (1.0 - N(s, "sang_froid"));
        double avantage = details[rang].NoteSansBruit - details[meilleur].NoteSansBruit;
        return avantage <= 2.0 * bruit ? options[meilleur] : null;
    }
}
