using Jeu.Match.Agents.Etat;
using Jeu.Match.Contrat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Physique;

/// <summary>
/// Lot 24, R226 « le tacle en retard, et la prudence dans sa surface » (2026-12-25), ÉTEINTE PAR DÉFAUT
/// (<see cref="InterrupteursDuLot24"/>) : éteinte, le moteur redonne ses empreintes d'avant, au bit près.
///
/// CE QUE LA RÈGLE REPRODUIT. Une équipe commet 11 à 13 fautes par match (recherche/statistiques/03-duels-fautes-tacles.md,
/// section 3). Le défenseur qui se jette une fraction de seconde trop tard, quand le ballon vient de partir, ne touche
/// plus que le joueur : c'est la faute la plus banale du jeu, et la plus fautive des manières de tacler (17,4 % des
/// tacles sont des fautes, de 10,3 % à 35,4 % selon la manière : recherche/tactique/13-defenseur-dans-sa-surface.md, F3).
/// Dans sa propre surface, le même défenseur reste debout, retarde et ne se jette qu'en dernier recours, parce qu'une
/// faute y coûte un penalty (même fiche, F1) : environ 1 faute sur 80 est un penalty (F2, calcul de la fiche), 0,15
/// penalty par équipe et par match.
///
/// LE DIAGNOSTIC (quatre matchs de la configuration de référence, graines 1 à 4 ; specs/moteur-de-match/calculs/
/// hors_jeu_et_fautes.py) : 6,5 fautes par équipe et par match : 3,75 sur un tacle (R82), 2,0 dans un duel aérien (R173),
/// 0,75 sur un dribble seul (R172). Les duels au sol finissent en faute 11 fois sur 100 (réel : 28, fiche 03, section 2).
/// Et 41 tacles par match (20 par équipe) sont lancés au pas même où le porteur frappe : R114 les déclare « sans objet »,
/// sans contact, sans coup de sifflet, sans trace. C'est le tacle en retard, et il manque. À l'inverse, 12 % des fautes
/// sont commises dans la surface du fautif (6 sur 52), dix fois la part réelle : toutes donnent un penalty (R202).
///
/// LA RÈGLE, allumée :
/// 1. LE TACLE EN RETARD. Un TACLER « à portée » dont le porteur visé frappe à ce pas (R114) n'est plus sans suite :
///    l'arbitre tire (flux « arbitre », un U par tacle en retard, dans l'ordre des joueurs). Chance de faute :
///    borner((faute.base + faute.part_retard + faute.part_dos × [de dos] + faute.part_agressivite × A) × ρ ; faute.min ;
///    faute.max), la loi de R82 avec « faute.part_retard » en plus (ρ de R183, 1 quand elle est éteinte). Sous cette
///    chance : faute du tacleur sur le porteur. Lignes : « duel » (sol, déclencheur « tacle », issue « faute », champ
///    « en_retard » vrai), « faute », le carton s'il y en a un (R210), « ballon_mort ». Le ballon est mort avant
///    l'opération 3 : la frappe n'a pas lieu, le coup franc (ou le penalty, R202) se joue où était le porteur. Sans
///    faute : rien, comme R114 (ni ligne, ni élimination, ni délai) ; les autres tacles en retard du pas tirent à leur tour.
/// 2. LA PRUDENCE DANS SA SURFACE. Pour un contact dans la surface de réparation du fautif (lignes comprises), la chance
///    de faute, quelle qu'en soit la loi (R82, R172, R173, et le point 1), est multipliée par « faute.coefficient_surface »
///    après avoir été bornée : le défenseur y joue debout. Le nombre de tirages ne change pas.
///
/// 3. LE CARTON DU TACLE EN RETARD (R210, sans tirage). Le porteur avait joué : la faute d'un tacle en retard n'entre
///    jamais dans le cas « occasion nette détruite » (ni rouge, ni jaune à ce titre) ; elle est jugée « par derrière » ou
///    « attaque prometteuse arrêtée » comme une autre. Si elle ne remplit aucun cas et que le tacleur allait à
///    « faute.vitesse_imprudente » ou plus au pas de la frappe (il s'est jeté en pleine course), le tacle est imprudent :
///    carton jaune, motif « tacle_en_retard » (deuxième jaune et exclusion comme tout jaune, R211). Sans effet sans R210.
///
/// CE QUI NE CHANGE PAS : le tireur du coup franc (R65, R207), le penalty (R202), l'issue d'un duel sans faute (R83), les
/// cartons des autres fautes. Aucun avantage n'est laissé : le moteur n'a pas cette loi (voir « À VALIDER » dans
/// jeu/LISEZMOI.md, « Le lot 24 »).
/// </summary>
public sealed partial class PhysiqueDuPas
{
    /// <summary>Les interrupteurs du lot 24, tels que le moteur les règle. Éteints dans le jeu. La Physique ne lit que R226.</summary>
    public InterrupteursDuLot24 Lot24 { get; init; } = InterrupteursDuLot24.Eteints;

    // R226 : les trois valeurs de donnees/reglages/agents.json, demandées règle allumée ou non.
    private double _fautePartRetard, _fauteCoefficientSurface, _fauteVitesseImprudente;

    /// <summary>R226, 3 : le motif du carton jaune d'un tacle en retard imprudent (champ « motif » de la ligne « carton »).</summary>
    public const string MotifTacleEnRetard = "tacle_en_retard";

    private void DemanderLesReglagesDesFautesDeContact(LecteurDeReglages r)
    {
        _fautePartRetard = r.Demander("faute.part_retard");
        if (!(_fautePartRetard >= 0.0 && _fautePartRetard <= 1.0))
            throw MauvaisReglage("faute.part_retard", _fautePartRetard, "une part de 0 à 1 : ce qu'un tacle lancé quand le ballon part ajoute à la chance de faute d'un tacle (R226)");
        _fauteCoefficientSurface = r.Demander("faute.coefficient_surface");
        if (!(_fauteCoefficientSurface >= 0.0 && _fauteCoefficientSurface <= 1.0))
            throw MauvaisReglage("faute.coefficient_surface", _fauteCoefficientSurface, "une part de 0 à 1 : ce qui reste de la chance de faute quand le contact a lieu dans la surface du fautif (R226)");
        _fauteVitesseImprudente = r.Demander("faute.vitesse_imprudente");
        if (!(_fauteVitesseImprudente >= 0.0))
            throw MauvaisReglage("faute.vitesse_imprudente", _fauteVitesseImprudente, "une vitesse en mètres par seconde, positive ou nulle : à partir d'elle, un tacle en retard est imprudent et vaut un carton jaune (R226)");
    }

    /// <summary>R226, 3 : un tacle en retard lancé à cette vitesse (m/s) est-il imprudent ? Oui à « faute.vitesse_imprudente » ou plus.</summary>
    public bool TacleImprudent(double vitesse) => vitesse >= _fauteVitesseImprudente;

    /// <summary>
    /// R226, 1 : la chance de faute d'un tacle en retard, avant le lieu : la loi de R82 (et de R183 quand « rho » est donné)
    /// avec « faute.part_retard » ajoutée à la somme avant la borne.
    /// </summary>
    public double ChanceDeFauteEnRetard(int angle, long cran, double? rho)
    {
        double somme = _fauteBase + _fautePartRetard + (angle == EstimationDuDuel.DeDos ? _fautePartDos : 0.0) + _fautePartAgressivite * ((cran - 3) / 2.0);
        return Maths.Borner(rho is double r ? somme * r : somme, _fauteMin, _fauteMax);
    }

    /// <summary>
    /// R226, 2 : la chance de faute « chance » d'un contact en (x ; y), le fautif étant de l'équipe « equipeDuFautif ».
    /// Éteinte, ou hors de sa surface : « chance », telle quelle. Allumée, dans sa surface : chance × « faute.coefficient_surface ».
    /// </summary>
    public double ChanceDeFauteAuLieu(EtatDuMatch etat, string equipeDuFautif, double x, double y, double chance) =>
        Lot24.FautesDeContact && DansLaSurfaceDe(etat, equipeDuFautif, x, y) ? chance * _fauteCoefficientSurface : chance;

    /// <summary>
    /// R226, 1 : le tacle « tacle » du joueur de rang « rangDefenseur », lancé au pas où le porteur de rang « rangPorteur »
    /// frappe. L'arbitre tire (un tirage imposé par une situation de test n'est pas pris dans le flux). Rend vrai s'il
    /// siffle : les lignes sont écrites, le ballon est mort. Rend faux sinon : rien n'a changé, sauf le rang du flux.
    /// </summary>
    private bool SifflerLeTacleEnRetard(EtatDuMatch etat, PhotoDeLInstant photo, int rangPorteur, int rangDefenseur, Geste tacle, Hasard arbitre, List<Evenement> evenements)
    {
        JoueurSurLeTerrain porteur = etat.Joueurs[rangPorteur], defenseur = etat.Joueurs[rangDefenseur];
        JoueurVu p = photo.Joueurs[rangPorteur], d = photo.Joueurs[rangDefenseur];
        EstimationDuDuel estimation = _chanceDuDuel.Estimer(photo, p, d);
        long cran = LireParametre(tacle, ListeDActions.ParametreAgressivite)!.EnEntier();
        double chance = ChanceDeFauteAuLieu(etat, defenseur.Equipe, p.X, p.Y, ChanceDeFauteEnRetard(estimation.Angle, cran, RhoDuRetard(estimation)));
        double u = tacle is { Erreur: ErreurImposee, Tirages: { } t } && t.Count > 0 ? t[0] : arbitre.Unite();
        if (!(u < chance)) return false;

        long pas = etat.Pas;
        // La trame montre ce tacle-là : il a touché le joueur (R114 n'efface que le tacle sans suite).
        defenseur.DernierGeste = tacle.Nom;
        CompterLeTacle(etat, photo, rangPorteur, gagne: false);
        CompteursDesContactsEtDuels.DuelsAvecTacle++;
        evenements.Add(LignesDesDuels.DuelAuSol(pas, porteur, defenseur, LignesDesDuels.DeclencheurTacle, LignesDesDuels.IssueFaute, p.X, p.Y, enRetard: true));
        porteur.PasDuDernierDuelAuSol = pas;
        defenseur.PasDuDernierDuelAuSol = pas;
        // T13 (précision sous R84) : le déplacement imposé par une situation de test prend fin au pas du duel.
        porteur.DeplaceParLaSituation = false;
        defenseur.DeplaceParLaSituation = false;
        CommettreLaFaute(etat, porteur, defenseur, p.X, p.Y, evenements, CompteursDesContactsEtDuels.FauteDeTacle, deDos: estimation.Angle == EstimationDuDuel.DeDos,
            enRetard: true, imprudent: TacleImprudent(Maths.Racine(d.Vx * d.Vx + d.Vy * d.Vy)));
        return true;
    }
}
