using Jeu.Match.Agents.Etat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// Lot 47 (2026-12-28), ÉTEINT PAR DÉFAUT (<see cref="InterrupteursDuLot47"/>) : éteint, le moteur redonne ses empreintes d'avant, au bit près. Un interrupteur n'éteint que sa règle.
/// Aucune des deux règles ne tire de hasard : elles ne font que refuser une option et jouer la mieux notée de celles qui restent.
///
/// Le diagnostic (jeu/LISEZMOI.md, « Le lot 47 » ; programmes sequences_dans_la_zone_lot_47.py, actions_dans_la_zone_lot_47.py et passes_de_la_zone_lot_47.py ; graines 1 à 4 de la configuration d'ensemble
/// + R246 + R252 + R258 + R260 + R261, contre Wyscout ouvert 2017-18, 1 826 matchs ; sorties dans qualite/balayage/2026-12-23/lot-47-*.txt). À moins de 25 m du but, par équipe et par match : le moteur joue
/// 25,75 passes d'une zone à la zone (réel 5,11), dont 7,4 de moins de 5 m (réel 0,83) ; sur 9,50 paires de passes dont la première va de la zone à la zone, 2,38 sont un retour au passeur (25,0 %) ; réel :
/// 0,03 sur 0,68 (3,7 %). Le journal des notes montre pourquoi : deux attaquants collés à un adversaire (pression 1,0, adversaire à 0,5 m) se rendent le ballon à 1,5 m de distance, parce que la valeur de la
/// course libre (R142, q = 0,12 à 0,14) est créditée à un partenaire qui est dans la même pression que le porteur.
///
/// R266, PAS DE RETOUR SANS APPEL. Le comportement reproduit : un un-deux (une passe au partenaire qui part dans le dos du défenseur, puis la passe en retour) se joue quand le premier passeur a COURU ;
/// rendre le ballon à celui qui vient de le donner, resté sur place, n'ouvre rien (HYPOTHÈSE, point L47-1 ; ce que le réel dit : le délai entre une passe et son retour est de 1,55 s en médiane et de 0,68 s au dixième centile, contre 0,80 s et
/// 0,20 s dans le moteur, sur tout le terrain ; passes_de_la_zone_lot_47.py). La règle : à moins de « passe_inutile.zone » du but adverse, hors remise et hors gardien, le porteur qui a pris le ballon à un partenaire il y a
/// « passe_inutile.retour_duree » pas ou moins ne lui joue pas de passe tant que celui-ci est resté à moins de « passe_inutile.retour_deplacement » de l'endroit où il l'a donnée ; il joue la mieux notée des
/// autres options. Le un-deux d'un joueur parti de plus de 3 m reste possible.
///
/// R267, PAS DE PASSE DE CONTACT. Le comportement reproduit : une passe de moins de quelques mètres qui ne rapproche pas du but ne résout rien devant la surface : le réel en joue 0,72 par équipe et par match
/// dans la zone (passes de moins de 5 m qui avancent de moins de 3 m ; le moteur : 7,1). La règle : à moins de « passe_inutile.zone » du but adverse, hors remise et hors gardien, le porteur ne joue pas une passe
/// (ni le centre de l'ailier de R223) dont la longueur est de « passe_inutile.contact_longueur » ou moins et qui le rapproche du but de moins de « passe_inutile.contact_gain » ; il joue la mieux notée des autres
/// options (HYPOTHÈSE : les deux bornes sont celles des classes de la mesure, point L47-2).
///
/// À VALIDER PAR RAPHAËL : (1) les cinq valeurs « passe_inutile.* » (25 m : la zone de toutes les mesures des lots 38 à 47 ; 3 m : ce que le passeur court en 0,68 s à 4,5 m/s ; 20 pas : la durée de la boucle du lot 30 ;
/// 5 m et 3 m : les bornes de classe de la mesure) sont SANS SOURCE directe (points L47-1 et L47-2) ; (2) R266 et R267 ne touchent que la zone : hors de la zone, le moteur rend aussi le ballon trop vite (6,5 % des
/// passes précises suivies d'un retour contre 3,1 % dans le réel).
/// </summary>
public sealed partial class DecisionDesJoueurs
{
    /// <summary>Les interrupteurs du lot 47, tels que le moteur les règle. Éteints dans le jeu.</summary>
    public InterrupteursDuLot47 Lot47 { get; init; } = InterrupteursDuLot47.Eteints;

    // Les valeurs de donnees/reglages/agents.json, demandées règles allumées ou non.
    private double _passeInutileZone, _passeInutileRetourDeplacement, _passeInutileContactLongueur, _passeInutileContactGain;
    private long _passeInutileRetourDuree;

    /// <summary>
    /// La dernière passe reçue de chaque équipe (rang 0 : A, 1 : B) : le passeur, le partenaire qui a pris le ballon, le pas de cette prise et la place du passeur au dernier pas où il le tenait (repère du terrain).
    /// De la comptabilité : aucune règle n'en dépend éteinte, et rien ne tire de hasard.
    /// </summary>
    private readonly (int Passeur, int Vise, long Pas, double X, double Y)?[] _lot47DernierePasse = new (int, int, long, double, double)?[2];

    /// <summary>Le dernier porteur vu, et la place où il tenait le ballon au dernier pas où il l'a tenu (repère du terrain).</summary>
    private (string Equipe, int Numero, double X, double Y)? _lot47Porteur;

    private void DemanderLesReglagesDuLot47(LecteurDeReglages reglages)
    {
        _passeInutileZone = reglages.Demander("passe_inutile.zone");
        if (!(_passeInutileZone > 0.0))
            throw LecteurDeReglages.MauvaisReglage("passe_inutile.zone", "une distance en mètres, strictement positive : R266 et R267 ne jouent qu'à cette distance du but adverse ou moins");
        _passeInutileRetourDeplacement = reglages.Demander("passe_inutile.retour_deplacement");
        if (!(_passeInutileRetourDeplacement >= 0.0))
            throw LecteurDeReglages.MauvaisReglage("passe_inutile.retour_deplacement", "une distance en mètres, positive ou nulle : le passeur qui n'a pas bougé de cette distance ne reçoit pas le ballon en retour (R266)");
        _passeInutileRetourDuree = (long)reglages.Demander("passe_inutile.retour_duree");
        if (!(_passeInutileRetourDuree >= 0))
            throw LecteurDeReglages.MauvaisReglage("passe_inutile.retour_duree", "un nombre de pas, positif ou nul : R266 ne vaut que dans ce temps après la passe reçue");
        _passeInutileContactLongueur = reglages.Demander("passe_inutile.contact_longueur");
        if (!(_passeInutileContactLongueur >= 0.0))
            throw LecteurDeReglages.MauvaisReglage("passe_inutile.contact_longueur", "une distance en mètres, positive ou nulle : une passe de cette longueur ou moins peut être une passe de contact (R267)");
        _passeInutileContactGain = reglages.Demander("passe_inutile.contact_gain");
        if (!(_passeInutileContactGain >= 0.0))
            throw LecteurDeReglages.MauvaisReglage("passe_inutile.contact_gain", "une distance en mètres, positive ou nulle : une passe qui rapproche du but de moins que cela est une passe de contact (R267)");
    }

    /// <summary>La Décision oublie, à l'ouverture d'une période, la dernière passe de chaque équipe.</summary>
    private void OublierLeLot47()
    {
        _lot47DernierePasse[0] = null;
        _lot47DernierePasse[1] = null;
        _lot47Porteur = null;
    }

    /// <summary>
    /// Retenir la passe reçue (R266), une fois par pas : quand un partenaire prend le ballon que tenait un autre joueur de son équipe, ce joueur est le passeur ; sa place est celle où il l'a tenu en dernier.
    /// On lit le porteur et non la frappe : une passe de deux mètres est reçue au pas même de la frappe, aucune photo ne la montre en vol. Un ballon mort efface le souvenir.
    /// </summary>
    private void SuivreLeLot47(PhotoDeLInstant photo)
    {
        if (photo.Ballon.Etat == BallonSurLeTerrain.Mort) { _lot47Porteur = null; return; }
        JoueurVu? porteur = PorteurPourLaDefense(photo);
        if (porteur == null) return;
        if (_lot47Porteur is { } avant && avant.Equipe == porteur.Equipe && avant.Numero != porteur.Numero)
            _lot47DernierePasse[Rang(porteur.Equipe)] = (avant.Numero, porteur.Numero, photo.Pas, avant.X, avant.Y);
        _lot47Porteur = (porteur.Equipe, porteur.Numero, porteur.X, porteur.Y);
    }

    /// <summary>
    /// R266 et R267 : l'option que le porteur joue à la place de celle qu'il allait jouer (« candidate » : celle que R49 ou une règle précédente retient), ou rien : règles éteintes, candidate qui n'est pas une
    /// passe refusée, ou aucune autre option. Le jeu seulement : ni remise, ni gardien ; seulement à « passe_inutile.zone » du but adverse ou moins.
    /// </summary>
    private NoteDOption? LaPasseQuiNeChangeRienEstRefusee(Scene s, List<NoteDOption> options, NoteDOption? candidate)
    {
        if (!(Lot47.PasDeRetourSansAppel || Lot47.PasDePasseDeContact) || candidate == null) return null;
        if (s.Gardien || s.Remise != null) return null;
        if (!(candidate.Option is OptionPasseAuSol or OptionPasseLobee) || !PasseRefusee(s, candidate)) return null;
        NoteDOption? autre = null;
        foreach (NoteDOption o in options)
        {
            if ((o.Option is OptionPasseAuSol or OptionPasseLobee) && PasseRefusee(s, o)) continue;
            if (autre == null || o.Note > autre.Note) autre = o;
        }
        return autre;
    }

    /// <summary>R266 ou R267 refuse cette passe (au sol ou lobée), pour le porteur de la scène, à ce pas.</summary>
    private bool PasseRefusee(Scene s, NoteDOption o)
    {
        if (Distance(s.U, s.V, _longueur, 0.0) > _passeInutileZone) return false;
        if (Lot47.PasDePasseDeContact && !EstUnCentreDeLAilier(s, o.U, o.V))
        {
            double longueur = Distance(s.U, s.V, o.U, o.V);
            double gain = Distance(s.U, s.V, _longueur, 0.0) - Distance(o.U, o.V, _longueur, 0.0);
            if (longueur <= _passeInutileContactLongueur && gain < _passeInutileContactGain) return true;
        }
        if (Lot47.PasDeRetourSansAppel && o.Partenaire is int visee && RetourSansAppel(s, visee)) return true;
        return false;
    }

    /// <summary>
    /// R266 : le partenaire « visee » est celui qui a donné le ballon au porteur il y a « passe_inutile.retour_duree » pas ou moins, et il est resté à moins de « passe_inutile.retour_deplacement » de l'endroit
    /// où il l'a donné.
    /// </summary>
    private bool RetourSansAppel(Scene s, int visee)
    {
        if (_lot47DernierePasse[Rang(s.Equipe.Nom)] is not { } passe) return false;
        if (passe.Vise != s.Porteur.Numero || passe.Passeur != visee) return false;
        if (s.Photo.Pas - passe.Pas > _passeInutileRetourDuree) return false;
        foreach ((JoueurVu j, _, _) in s.Partenaires)
            if (j.Numero == visee) return Distance(j.X, j.Y, passe.X, passe.Y) < _passeInutileRetourDeplacement;
        return false;
    }
}
