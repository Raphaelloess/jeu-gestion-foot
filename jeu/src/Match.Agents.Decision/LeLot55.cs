using Jeu.Match.Agents.Etat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// Lot 55 (2026-12-29), ÉTEINT PAR DÉFAUT (<see cref="InterrupteursDuLot55"/>) : éteint, le moteur redonne ses empreintes d'avant, au bit près. Un interrupteur n'éteint que sa règle. Aucune des deux règles
/// ne tire de hasard : R280 ne change que le choix, sur des notes qui restent les mêmes ; R281 ne change que la cible de défenseurs de l'équipe sans ballon.
///
/// Le diagnostic (jeu/LISEZMOI.md, « Le lot 55 » ; programme specs/moteur-de-match/calculs/conduite_du_porteur_lot_55.py ; graines 1 à 4 de la configuration d'ensemble n°2, F ; sorties
/// qualite/balayage/2026-12-23/lot-55-*). Jugement de Raphaël (27 et 29/12, vidéos) : « les joueurs s'arrêtent avec le ballon ou avancent très très lentement », « le 9 bleu ne se fait jamais presser et remonte
/// le terrain trop facilement ». Mesuré sur les possessions de plus de 3 s : (1) le porteur redécide toutes les 0,5 s et change d'option de conduite (but, aile, gauche, droite) dans 54,6 % des couples
/// de décisions consécutives (52,9 % quand il court à 3 m/s ou plus) ; la nouvelle option ne vaut qu'un cheveu de plus que l'ancienne (88 % des changements ont moins de 0,0115 de note d'écart, soit deux fois le bruit
/// maximal de R48 d'un joueur d'attributs 50 ; sans le bruit, l'ancienne option valait autant ou plus dans 37 % des cas) ; la vitesse de la demi-seconde qui suit un changement est de 4,55 m/s contre 5,20 m/s
/// quand l'option est gardée (4,72 sous 60°, 4,01 de 60 à 90°, 3,46 de 90° ou plus). (2) Le porteur qui avance à 3 m/s ou plus a un adversaire de champ devant lui (cône de 45°, 12 m) dans 34 % des trames, et ce
/// plus proche adversaire de devant ne s'approche pas (moins de 0,5 m/s) dans 66,5 % des cas (motifs : coupe_ligne 29 %, couverture 28 %, cadrage 21 %) ; les duels au sol du journal sont 33,9 par équipe et par match
/// contre 72,7 duels offensifs au sol dans le réel (Wyscout ouvert 2017-18).
///
/// R280, LE PORTEUR GARDE SON AXE. Le comportement reproduit (hypothèse, points L55-1 et L55-2 : aucune source ne chiffre la persistance de la direction d'un porteur ; le vrai football : une conduite utile est
/// longue, 24 m en médiane pour les conduites que Wyscout marque, 14 à 39 m de p10 à p90, et le joueur qui court ne change pas d'axe à chaque demi-seconde pour un écart de note que son propre bruit produit) :
/// en jeu (ni remise, ni gardien), quand l'option retenue est une conduite, que le porteur court à « axe.vitesse_min » ou plus et que sa décision d'avant, une période plus tôt, était une conduite d'une autre
/// option, il garde l'option de cette conduite si elle est toujours sûre (réussite d'au moins « passe_sure.pari ») et si la nouvelle ne la dépasse pas de plus de « axe.ecart_net » points de note (« une raison nette » :
/// un écart que le bruit ne produit pas). Aucun tirage : les notes, bruit compris, sont celles de R32.
///
/// R281, LE DÉFENSEUR DE DEVANT SORT SUR LE PORTEUR QUI AVANCE. Le comportement reproduit (recherche/tactique/08-comportements-defense-attaque.md, sujet 1, A1 et A4 : « un presse, ses voisins couvrent » ; le
/// « double press », recherche/tactique/02, D3 et D4 ; face à un porteur lancé on le retarde en se plaçant devant, recherche/tactique/13, F1) : l'équipe sans ballon, ballon en jeu, hors zone de danger, le porteur
/// adverse tient le ballon depuis « presse.duree » pas ou plus et court à « axe.vitesse_min » ou plus : les « presse.nombre » défenseurs de champ les plus proches qui sont devant lui (dans le sens de sa course), à
/// « presse.rayon » m ou moins, ni désignés (R75 garde la main), ni éliminés, ni déjà envoyés par R258 ou R259, courent (allure 1) vers le point à « defense.distance_cadrage » du porteur, du côté d'où ils
/// viennent, motif « pressing » (qui existe déjà : le journal ne change pas de forme). Le défenseur de la ligne y compris : c'est lui qui est devant quand le porteur arrive.
///
/// À VALIDER PAR RAPHAËL : (1) 0,0115 point de note d'écart net (L55-1 : deux fois le bruit maximal de R48 à 50 d'attribut, sans source réelle) ; (2) 3 m/s (L55-2, la valeur de « elan.vitesse_min », lot 53) ;
/// (3) 2 défenseurs, 1 s de possession, 12 m (L55-3 à L55-5 : le nombre vient de la consigne ; sans source chiffrée).
/// </summary>
public sealed partial class DecisionDesJoueurs
{
    /// <summary>Les interrupteurs du lot 55, tels que le moteur les règle. Éteints dans le jeu.</summary>
    public InterrupteursDuLot55 Lot55 { get; init; } = InterrupteursDuLot55.Eteints;

    // Les valeurs de donnees/reglages/agents.json, demandées règles allumées ou non.
    private double _axeEcartNet, _axeVitesseMin, _presseNombre, _presseRayon;
    private long _presseDuree;

    // La conduite que le porteur vient de choisir (R280) : à qui, à quelle durée de possession a eu lieu sa décision, et quelle option. Rien de tout cela ne se lit règle éteinte.
    private string? _axeEquipe;
    private int _axeNumero;
    private long _axePossession;
    private string? _axeOption;

    private void DemanderLesReglagesDuLot55(LecteurDeReglages reglages)
    {
        _axeEcartNet = reglages.Demander("axe.ecart_net");
        if (!(_axeEcartNet >= 0.0))
            throw LecteurDeReglages.MauvaisReglage("axe.ecart_net", "un écart de note, positif ou nul : R280, la conduite que le porteur vient de choisir est gardée tant que la nouvelle ne la dépasse pas de plus que cet écart (0 : la meilleure note gagne, comme avant)");
        _axeVitesseMin = reglages.Demander("axe.vitesse_min");
        if (!(_axeVitesseMin >= 0.0))
            throw LecteurDeReglages.MauvaisReglage("axe.vitesse_min", "une vitesse en mètres par seconde, positive ou nulle : R280 et R281, le porteur qui court à cette vitesse ou plus garde son axe et le défenseur de devant sort sur lui");
        _presseNombre = reglages.Demander("presse.nombre");
        if (!(_presseNombre >= 0.0))
            throw LecteurDeReglages.MauvaisReglage("presse.nombre", "un nombre de défenseurs, positif ou nul : R281, combien de défenseurs de devant sortent sur le porteur qui avance (0 : aucun)");
        _presseDuree = (long)reglages.Demander("presse.duree");
        if (!(_presseDuree >= 0))
            throw LecteurDeReglages.MauvaisReglage("presse.duree", "un nombre de pas, positif ou nul : R281, le temps pendant lequel le porteur doit avoir tenu le ballon pour que des défenseurs sortent sur lui");
        _presseRayon = reglages.Demander("presse.rayon");
        if (!(_presseRayon > 0.0))
            throw LecteurDeReglages.MauvaisReglage("presse.rayon", "une distance en mètres, strictement positive : R281, jusqu'où un défenseur de devant sort sur le porteur qui avance");
    }

    /// <summary>L'option de la conduite que ce porteur a choisie à sa décision d'avant (une période plus tôt, à la durée de possession « possession » moins une période), rien sinon.</summary>
    private string? LAxeDeSuite(Scene s, long possession) =>
        _axeEquipe == s.Porteur.Equipe && _axeNumero == s.Porteur.Numero && possession == _axePossession + _p.Periode ? _axeOption : null;

    private static bool EstUneConduiteDuPorteur(string option) => option is OptionConduiteBut or OptionConduiteDroite or OptionConduiteGauche or OptionConduiteAile;

    /// <summary>R280 : à la fin d'une décision de jeu, la conduite que le porteur a choisie (rien s'il a choisi autre chose). Règle éteinte : rien n'est gardé.</summary>
    private void NoterLAxe(Scene s, long possession, NoteDOption? choisie)
    {
        if (!Lot55.LePorteurGardeSonAxe) return;
        _axeOption = choisie != null && EstUneConduiteDuPorteur(choisie.Option) ? choisie.Option : null;
        _axeEquipe = s.Porteur.Equipe;
        _axeNumero = s.Porteur.Numero;
        _axePossession = possession;
    }

    /// <summary>
    /// R280 : la conduite que le porteur garde à la place de la nouvelle, ou rien : règle éteinte, option retenue qui n'est pas une conduite, remise ou gardien, porteur trop lent, pas de conduite à la décision d'avant
    /// (ou la même option), l'ancienne n'est plus sûre ou plus dans les options, ou la nouvelle la dépasse nettement.
    /// </summary>
    private NoteDOption? LePorteurGardeSonAxeChoisit(Scene s, List<NoteDOption> options, NoteDOption? retenue, long possession)
    {
        if (!Lot55.LePorteurGardeSonAxe || retenue == null || !EstUneConduiteDuPorteur(retenue.Option)) return null;
        if (s.Gardien || s.Remise != null) return null;
        double vitesse = Maths.Racine(s.Porteur.Vx * s.Porteur.Vx + s.Porteur.Vy * s.Porteur.Vy);
        if (!(vitesse >= _axeVitesseMin)) return null;
        if (LAxeDeSuite(s, possession) is not { } ancienne || ancienne == retenue.Option) return null;
        foreach (NoteDOption o in options)
        {
            if (o.Option != ancienne) continue;
            if (!(o.Reussite >= _passeSurePari)) return null;
            return retenue.Note - o.Note > _axeEcartNet ? null : o;
        }
        return null;
    }

    /// <summary>
    /// R281 : les « presse.nombre » défenseurs de champ les plus proches, devant le porteur qui avance, courent sur lui. Modifie les cibles de l'équipe sans ballon « e » dans « enCours » et marque les envoyés.
    /// Rien quand le porteur n'est pas un joueur de champ adverse, qu'il n'a pas tenu le ballon « presse.duree » pas, ou qu'il court sous « axe.vitesse_min ».
    /// </summary>
    private void LeDefenseurDeDevantSortSurLePorteur(List<CibleEnCours> enCours, Equipe e, PhotoDeLInstant photo, int sens, bool[] envoyes)
    {
        JoueurVu? porteur = PorteurPourLaDefense(photo);
        if (porteur == null || porteur.EstGardien || porteur.Equipe == e.Nom || _lot44Prise is not (string equipe, int numero) || equipe != porteur.Equipe || numero != porteur.Numero) return;
        if (photo.Pas - _lot44PasDeLaPrise < _presseDuree) return;
        if (!(Distance(0.0, 0.0, porteur.Vx, porteur.Vy) >= _axeVitesseMin)) return;
        var candidats = new List<(int Rang, double Distance)>();
        for (int i = 0; i < enCours.Count; i++)
        {
            CibleEnCours c = enCours[i];
            if (EstLeDefenseurDesigne(c.Joueur) || envoyes[c.Indice] || EstElimine(c.Joueur, photo.Pas + 1)) continue;
            double dx = c.Joueur.X - porteur.X, dy = c.Joueur.Y - porteur.Y;
            if (!(dx * porteur.Vx + dy * porteur.Vy > 0.0)) continue;   // devant lui, dans le sens de sa course
            double d = Distance(c.Joueur.X, c.Joueur.Y, porteur.X, porteur.Y);
            if (d <= _presseRayon) candidats.Add((i, d));
        }
        candidats.Sort((a, b) => a.Distance != b.Distance ? a.Distance.CompareTo(b.Distance) : enCours[a.Rang].Joueur.Numero.CompareTo(enCours[b.Rang].Joueur.Numero));
        for (int k = 0; k < candidats.Count && k < _presseNombre; k++)
        {
            CibleEnCours c = enCours[candidats[k].Rang];
            double d = candidats[k].Distance;
            // Le point à « defense.distance_cadrage » du porteur, du côté d'où il vient ; déjà plus près, il garde sa place.
            double tx = c.Joueur.X, ty = c.Joueur.Y;
            if (d > _d.DistanceCadrage)
            {
                tx = porteur.X + _d.DistanceCadrage * (c.Joueur.X - porteur.X) / d;
                ty = porteur.Y + _d.DistanceCadrage * (c.Joueur.Y - porteur.Y) / d;
            }
            enCours[candidats[k].Rang] = c with { U = U(sens, tx), V = V(sens, ty), Motif = DesignationDuDefenseur.Pressing };
            envoyes[c.Indice] = true;
        }
    }
}
