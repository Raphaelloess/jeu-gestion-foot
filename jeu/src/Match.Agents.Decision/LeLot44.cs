using Jeu.Match.Agents.Etat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// Lot 44 (2026-12-27), ÉTEINT PAR DÉFAUT (<see cref="InterrupteursDuLot44"/>) : éteint, le moteur redonne ses empreintes d'avant, au bit près. Un interrupteur
/// n'éteint que sa règle. Aucune des trois règles ne tire de hasard.
///
/// Le diagnostic (jeu/LISEZMOI.md, « Le lot 44 » ; programmes diagnostic_lot_44.py et diagnostic_lot_44_passes.py ; graines 1 à 4 de la configuration d'ensemble) :
/// à la perte du ballon, les quatre joueurs les plus proches s'éloignent du ballon (de 2,8 m en 5 s sur toutes les pertes, 3,8 m dans le tiers offensif, 6,9 m dans la surface adverse), un seul sur quatre a un motif de
/// presseur, le ballon est repris dans les 6 s dans 19,1 % des pertes (12 % dans le tiers offensif) ; le porteur qui avance entouré (un adversaire à 3 m ou moins pendant 70 % d'une possession de 5 s ou plus)
/// n'est engagé que 3,4 % du temps ; le porteur sans adversaire proche qui allait temporiser s'arrête dans 78 % de ses arrêts (médiane 1,4 s, 98 arrêts d'au moins 1 s par match).
///
/// R258, LE CONTRE-PRESSING. Le comportement reproduit : après la perte du ballon, l'équipe qui l'a perdu presse tout de suite au lieu de se replacer (The FA, « Spotlight on:
/// pressing » : un objectif de récupérer le ballon dans les cinq secondes après sa perte, présenté comme un défi d'entraînement et non comme une règle ; le « double press » :
/// quand le ballon passe un défenseur, celui-ci se retourne et presse de nouveau ; recherche/tactique/02-comportements-defensifs.md, D3 et D4). La règle : dans les
/// « contre.duree » pas qui suivent le moment où l'adversaire a pris le ballon EN JEU (jamais une remise, jamais un gardien qui tient le ballon), l'équipe qui l'a perdu envoie
/// vers lui les « contre.nombre » joueurs de champ les plus proches, à « contre.rayon » × (1 + s(effort_pressing) × « defense.part_sortie ») ou moins du ballon, hors du
/// défenseur désigné (R75, qui garde la main), hors de la ligne défensive (elle garde la structure) et hors des éliminés ; ils courent (allure 1) vers le point à
/// « defense.distance_cadrage » du ballon, du côté d'où ils viennent, motif « pressing » (un motif qui existe déjà : le journal n'en gagne pas). Pas en zone de danger de
/// l'équipe qui défend (R97 à R101 y ont la main). Valeurs : « contre.duree » = 50 pas = 5 s, de la FA ; « contre.nombre » et « contre.rayon » SANS SOURCE (points L44-1, L44-2).
///
/// R259, LE DÉFENSEUR DE DEVANT CADRE LE PORTEUR QUI AVANCE ENTOURÉ. Le comportement reproduit : un presse, ses voisins couvrent, et le bloc se décale « comme un groupe » derrière
/// celui qui sort (recherche/tactique/08-comportements-defense-attaque.md, sujet 1, A1 et A4) ; face à un porteur lancé, le défenseur retarde en se plaçant entre le ballon et le but
/// (recherche/tactique/13-defenseur-dans-sa-surface.md, F1 ; recherche/tactique/05, « retarder puis engager »). La règle : l'équipe sans ballon, ballon en jeu, hors zone de danger,
/// le porteur adverse tient le ballon depuis « course.duree » pas ou plus, a un défenseur à « course.escorte » m ou moins de lui (il est entouré), et avance (sa vitesse n'est pas
/// nulle) : le défenseur de champ le plus proche qui est devant lui (dans le sens de sa course), à « course.rayon » m ou moins, qui n'est ni le désigné ni déjà envoyé par R258,
/// va au point de cadrage du porteur (celui du défenseur désigné : un seul exemplaire, CibleDuDesigne), allure 1, motif « cadrage ». Valeurs SANS SOURCE (points L44-3 à L44-5).
///
/// R260, LE PORTEUR LIBRE N'ATTEND PAS. Le comportement reproduit : un joueur qui a de l'espace ne reste pas immobile avec le ballon : la possession individuelle dure 2,49 s en
/// moyenne (recherche/tactique/02-comportements-defensifs.md, D14, J1 League) ; le moteur, lui, a 97,8 arrêts d'au moins 1 s par match avec décision (102 au total), dont 78 % choisis par la temporisation, avec un
/// adversaire médian à 6,3 m. La règle : quand l'option que R49 retient est la temporisation et que l'adversaire le plus proche du porteur (gardien compris) est à
/// « avance.distance_libre » ou plus, il joue la conduite la mieux notée dont la réussite estimée atteint « passe_sure.pari » (jamais une conduite dans le trafic) ; sans telle
/// conduite, R49 reste. Le jeu seulement (ni remise, ni gardien). Valeur SANS SOURCE (point L44-6), la même que « occasion.demarque_min » (4 m, le regard du porteur se
/// stabilise à cette distance, recherche/statistiques/08).
/// </summary>
public sealed partial class DecisionDesJoueurs
{
    /// <summary>Les interrupteurs du lot 44, tels que le moteur les règle. Éteints dans le jeu.</summary>
    public InterrupteursDuLot44 Lot44 { get; init; } = InterrupteursDuLot44.Eteints;

    // Les valeurs de donnees/reglages/agents.json, demandées règles allumées ou non.
    private long _contreDuree, _courseDuree;
    private double _contreNombre, _contreRayon, _courseEscorte, _courseRayon, _avanceDistanceLibre;

    // La mémoire du lot : seulement ce qu'il faut pour dater la perte du ballon et la prise du porteur. Rien ici ne change une décision éteinte.
    private string? _lot44Possession;
    private readonly long[] _lot44PasDeLaPerte = { long.MinValue, long.MinValue };
    private (string Equipe, int Numero)? _lot44Prise;
    private long _lot44PasDeLaPrise;

    private void DemanderLesReglagesDuLot44(LecteurDeReglages reglages)
    {
        _contreDuree = (long)reglages.Demander("contre.duree");
        if (!(_contreDuree >= 0))
            throw LecteurDeReglages.MauvaisReglage("contre.duree", "un nombre de pas, positif ou nul : le temps après la perte du ballon pendant lequel les joueurs les plus proches le pressent (0 : jamais)");
        _contreNombre = reglages.Demander("contre.nombre");
        if (!(_contreNombre >= 0.0))
            throw LecteurDeReglages.MauvaisReglage("contre.nombre", "un nombre de joueurs, positif ou nul : combien de joueurs de champ pressent le ballon à la perte, en plus du défenseur désigné");
        _contreRayon = reglages.Demander("contre.rayon");
        if (!(_contreRayon > 0.0))
            throw LecteurDeReglages.MauvaisReglage("contre.rayon", "une distance en mètres, strictement positive : à quelle distance du ballon un joueur presse à la perte (avant le curseur effort_pressing)");
        _courseDuree = (long)reglages.Demander("course.duree");
        if (!(_courseDuree >= 0))
            throw LecteurDeReglages.MauvaisReglage("course.duree", "un nombre de pas, positif ou nul : depuis combien de temps le porteur tient le ballon pour qu'un défenseur de devant le cadre");
        _courseEscorte = reglages.Demander("course.escorte");
        if (!(_courseEscorte >= 0.0))
            throw LecteurDeReglages.MauvaisReglage("course.escorte", "une distance en mètres, positive ou nulle : un défenseur à cette distance ou moins du porteur l'escorte");
        _courseRayon = reglages.Demander("course.rayon");
        if (!(_courseRayon > 0.0))
            throw LecteurDeReglages.MauvaisReglage("course.rayon", "une distance en mètres, strictement positive : jusqu'où un défenseur de devant sort cadrer le porteur qui avance");
        _avanceDistanceLibre = reglages.Demander("avance.distance_libre");
        if (!(_avanceDistanceLibre >= 0.0))
            throw LecteurDeReglages.MauvaisReglage("avance.distance_libre", "une distance en mètres, positive ou nulle : le porteur dont l'adversaire le plus proche est à cette distance ou plus ne temporise pas, il conduit");
    }

    /// <summary>La Décision oublie, à l'ouverture d'une période, ce que le lot 44 retenait de la période d'avant.</summary>
    private void OublierLeLot44()
    {
        _lot44Possession = null;
        _lot44PasDeLaPerte[0] = long.MinValue;
        _lot44PasDeLaPerte[1] = long.MinValue;
        _lot44Prise = null;
    }

    /// <summary>
    /// Dater la perte du ballon (R258) et la prise du porteur (R259), une fois par pas. Une perte : l'équipe en possession change alors que le ballon n'est pas mort ;
    /// un ballon mort (remise à venir) ne date rien, il fixe seulement l'équipe qui remettra. Aucune règle n'en dépend éteinte : c'est de la comptabilité.
    /// </summary>
    private void SuivreLeLot44(PhotoDeLInstant photo, Equipe? enPossession)
    {
        if (enPossession == null) { _lot44Possession = null; _lot44Prise = null; return; }
        bool mort = photo.Ballon.Etat == BallonSurLeTerrain.Mort;
        if (!mort && _lot44Possession != null && _lot44Possession != enPossession.Nom) _lot44PasDeLaPerte[Rang(_lot44Possession)] = photo.Pas;
        _lot44Possession = enPossession.Nom;
        JoueurVu? porteur = PorteurPourLaDefense(photo);
        if (porteur == null) { if (mort) _lot44Prise = null; return; }
        if (_lot44Prise is not (string equipe, int numero) || equipe != porteur.Equipe || numero != porteur.Numero)
        {
            _lot44Prise = (porteur.Equipe, porteur.Numero);
            _lot44PasDeLaPrise = photo.Pas;
        }
    }

    /// <summary>
    /// R258 puis R259 : modifie les cibles de l'équipe sans ballon « e » dans « enCours » et rend un tableau (une case par joueur de la photo, vrai pour ceux qui courent, allure 1) ; rien (null) quand les
    /// règles sont éteintes, que le ballon est mort ou que l'équipe est en zone de danger.
    /// </summary>
    private bool[]? LesDefenseursPressent(List<CibleEnCours> enCours, Equipe e, PhotoDeLInstant photo, int sens, ZoneDeDanger zone)
    {
        if (!(Lot44.ContrePressing || Lot44.FermeLaCourse || Lot55.LeDefenseurDeDevantSort) || photo.Ballon.Etat == BallonSurLeTerrain.Mort || zone.EnZone) return null;
        var envoyes = new bool[photo.Joueurs.Count];
        if (Lot44.ContrePressing) ContrePresser(enCours, e, photo, sens, envoyes);
        if (Lot44.FermeLaCourse) FermerLaCourse(enCours, e, photo, sens, zone, envoyes);
        // R281 (lot 55, éteinte dans le jeu) : après R258 et R259, les défenseurs de devant les plus proches sortent sur le porteur qui avance.
        if (Lot55.LeDefenseurDeDevantSort) LeDefenseurDeDevantSortSurLePorteur(enCours, e, photo, sens, envoyes);
        return Array.IndexOf(envoyes, true) < 0 ? null : envoyes;
    }

    /// <summary>R258 : les joueurs les plus proches du ballon pressent, pendant « contre.duree » pas après la perte.</summary>
    private void ContrePresser(List<CibleEnCours> enCours, Equipe e, PhotoDeLInstant photo, int sens, bool[] envoyes)
    {
        long perte = _lot44PasDeLaPerte[Rang(e.Nom)];
        // Une équipe qui n'a pas encore perdu le ballon dans la période n'a rien à contre-presser (la soustraction avec « jamais » déborderait).
        if (perte == long.MinValue || photo.Pas - perte > _contreDuree) return;
        JoueurVu? tenant = Chercher(photo, photo.Ballon.EquipeDuPorteur, photo.Ballon.NumeroDuPorteur);
        if (tenant != null && (tenant.EstGardien || tenant.Equipe == e.Nom)) return;
        double bx = photo.Ballon.X, by = photo.Ballon.Y;
        var candidats = new List<(int Rang, double Distance)>();
        for (int i = 0; i < enCours.Count; i++)
        {
            CibleEnCours c = enCours[i];
            if (c.MembreDeLaLigne || EstLeDefenseurDesigne(c.Joueur) || EstElimine(c.Joueur, photo.Pas + 1)) continue;
            double d = Distance(c.Joueur.X, c.Joueur.Y, bx, by);
            double rayon = _contreRayon * (1.0 + TactiqueDeLEquipe.S(EffortPressing(c.Joueur)) * _d.PartSortie);
            if (d <= rayon) candidats.Add((i, d));
        }
        candidats.Sort((a, b) => a.Distance != b.Distance ? a.Distance.CompareTo(b.Distance) : enCours[a.Rang].Joueur.Numero.CompareTo(enCours[b.Rang].Joueur.Numero));
        for (int k = 0; k < candidats.Count && k < _contreNombre; k++)
        {
            CibleEnCours c = enCours[candidats[k].Rang];
            double d = candidats[k].Distance;
            // Le point à « defense.distance_cadrage » du ballon, du côté d'où il vient ; déjà plus près, il garde sa place.
            double tx = c.Joueur.X, ty = c.Joueur.Y;
            if (d > _d.DistanceCadrage)
            {
                tx = bx + _d.DistanceCadrage * (c.Joueur.X - bx) / d;
                ty = by + _d.DistanceCadrage * (c.Joueur.Y - by) / d;
            }
            enCours[candidats[k].Rang] = c with { U = U(sens, tx), V = V(sens, ty), Motif = DesignationDuDefenseur.Pressing };
            envoyes[c.Indice] = true;
        }
    }

    /// <summary>R259 : un défenseur de devant cadre le porteur qui avance entouré.</summary>
    private void FermerLaCourse(List<CibleEnCours> enCours, Equipe e, PhotoDeLInstant photo, int sens, ZoneDeDanger zone, bool[] envoyes)
    {
        JoueurVu? porteur = PorteurPourLaDefense(photo);
        if (porteur == null || porteur.Equipe == e.Nom || _lot44Prise is not (string equipe, int numero) || equipe != porteur.Equipe || numero != porteur.Numero) return;
        if (photo.Pas - _lot44PasDeLaPrise < _courseDuree) return;
        double vitesse = Distance(0.0, 0.0, porteur.Vx, porteur.Vy);
        if (!(vitesse > 0.0)) return;
        bool entoure = false;
        foreach (CibleEnCours c in enCours)
            if (Distance(c.Joueur.X, c.Joueur.Y, porteur.X, porteur.Y) <= _courseEscorte) { entoure = true; break; }
        if (!entoure) return;
        int choisi = -1;
        double meilleure = double.PositiveInfinity;
        for (int i = 0; i < enCours.Count; i++)
        {
            CibleEnCours c = enCours[i];
            if (EstLeDefenseurDesigne(c.Joueur) || envoyes[c.Indice] || EstElimine(c.Joueur, photo.Pas + 1)) continue;
            double dx = c.Joueur.X - porteur.X, dy = c.Joueur.Y - porteur.Y;
            if (!(dx * porteur.Vx + dy * porteur.Vy > 0.0)) continue;   // devant lui, dans le sens de sa course
            double d = Distance(c.Joueur.X, c.Joueur.Y, porteur.X, porteur.Y);
            if (d <= _courseRayon && d < meilleure) { meilleure = d; choisi = i; }
        }
        if (choisi < 0) return;
        CibleEnCours defenseur = enCours[choisi];
        (double x, double y, _) = CibleDuDesigne(photo, defenseur.Joueur, porteur, DesignationDuDefenseur.Cadrage, null, zone);
        enCours[choisi] = defenseur with { U = U(sens, x), V = V(sens, y), Motif = DesignationDuDefenseur.Cadrage };
        envoyes[defenseur.Indice] = true;
    }

    /// <summary>
    /// R260 : l'option que le porteur joue à la place de sa temporisation quand personne n'est près de lui, ou rien : règle éteinte, option retenue qui n'est pas l'attente,
    /// remise ou gardien, adversaire à moins de « avance.distance_libre », ou aucune conduite assez sûre.
    /// </summary>
    private NoteDOption? LePorteurLibreAvance(Scene s, List<NoteDOption> options, NoteDOption? meilleure)
    {
        if (!Lot44.PorteurLibreAvance || meilleure == null) return null;
        if (meilleure.Option != OptionTemporisation) return null;
        if (s.Gardien || s.Remise != null) return null;
        double? plusProche = PlusProcheAdversaire(s, s.U, s.V);
        if (plusProche != null && plusProche.Value < _avanceDistanceLibre) return null;
        NoteDOption? conduite = null;
        foreach (NoteDOption o in options)
        {
            if (!(o.Option is OptionConduiteBut or OptionConduiteDroite or OptionConduiteGauche or OptionConduiteAile) || !(o.Reussite >= _passeSurePari)) continue;
            if (conduite == null || o.Note > conduite.Note) conduite = o;
        }
        return conduite;
    }
}
