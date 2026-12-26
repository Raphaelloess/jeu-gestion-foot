using Jeu.Match.Agents.Etat;
using Jeu.Match.Contrat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Physique;

/// <summary>
/// Lot 32, R241 « la retenue du défenseur proche » (2026-12-26), ÉTEINTE PAR DÉFAUT (<see cref="InterrupteursDuLot32"/>) :
/// éteinte, le moteur redonne ses empreintes d'avant, au bit près.
///
/// CE QUE LA RÈGLE REPRODUIT. Une équipe commet 11 à 13 fautes par match (recherche/statistiques/03-duels-fautes-tacles.md, section 3)
/// et, dans la définition d'Opta, les fautes sont un cinquième des « duels » (Stats Perform, même fiche, section 2) : la plupart ne
/// sont pas des tacles. Un défenseur collé au porteur le retient par le maillot ou le bras, le charge, le pousse, lui accroche le
/// pied : le contact sans tacle. Le moteur n'en sifflait aucun : sur quatre matchs de la configuration plus11, 8,9 fautes par équipe
/// et par match, dont 6,5 sur un tacle en retard (R226), 1,3 sur un tacle, 0,9 dans un duel aérien, 0,3 sur un dribble (le détail :
/// jeu/LISEZMOI.md, « Le lot 32 »). Le réglage « faute.part_retard » ne pouvait pas combler l'écart : la chance d'un tacle en retard
/// est déjà à 0,55 (0,60 de dos) pour un plafond « faute.max » de 0,6. La recherche du studio ne donne PAS la part des fautes par
/// manière (retenue, charge, bras) : la règle est SANS SOURCE pour ses quatre valeurs (points L32-1 à L32-4), étalonnée sur le nombre de
/// fautes comme R225 et R226.
///
/// LA RÈGLE, allumée. À chaque pas où le porteur tient le ballon, après les duels au sol et avant son geste :
/// 1. LE DÉFENSEUR. L'adversaire de champ le plus proche du porteur (hors gardien, hors joueur éliminé), s'il est à « retenue.portee »
///    mètres ou moins. Il n'y en a pas : rien (aucun tirage).
/// 2. LA CHANCE. « retenue.taux » (par seconde) × la durée du pas, multipliée par « retenue.facteur_dos » si le défenseur est dans le dos
///    du porteur (l'angle a = −1 de R83 : on retient celui qui s'échappe), puis par « faute.coefficient_surface » dans la surface du
///    fautif (le défenseur y joue debout, comme R226, point 2).
/// 3. LE TIRAGE. Un tirage du flux « arbitre » par pas où un défenseur est à portée, dans l'ordre du pas. Sous la chance : faute du
///    défenseur sur le porteur. Lignes : « faute » (champ « retenue » vrai), le carton s'il y en a un (R210, par les mêmes cas que toute
///    faute ; mais « par derrière » seulement si le défenseur est dans le dos d'un porteur qui court à « retenue.vitesse_lancee » ou plus :
///    il arrête une course ; attaque prometteuse arrêtée, occasion nette), « ballon_mort ». Le coup franc (ou le penalty, R202) se joue
///    où était le porteur.
///
/// CE QUI N'EST PAS UNE OCCASION : le porteur qui frappe à ce pas (passe, centre, dégagement, tir) ; le porteur qui vient de disputer un
/// duel au sol à ce pas ; le gardien. (Le tireur d'une remise n'est pas traité à part : le ballon ne lui est donné, par R67, qu'au pas où la remise est jouée.)
/// </summary>
public sealed partial class PhysiqueDuPas
{
    /// <summary>Les interrupteurs du lot 32, tels que le moteur les règle. Éteints dans le jeu.</summary>
    public InterrupteursDuLot32 Lot32 { get; init; } = InterrupteursDuLot32.Eteints;

    // R241 : les quatre valeurs de donnees/reglages/agents.json, demandées règle allumée ou non.
    private double _retenuePortee, _retenueTaux, _retenueFacteurDos, _retenueVitesseLancee;

    private void DemanderLesReglagesDeLaRetenue(LecteurDeReglages r)
    {
        _retenuePortee = r.Demander("retenue.portee");
        if (!(_retenuePortee >= 0.0))
            throw MauvaisReglage("retenue.portee", _retenuePortee, "une distance en mètres, positive ou nulle : le défenseur le plus proche du porteur peut le retenir s'il est à cette distance ou moins (R241)");
        _retenueTaux = r.Demander("retenue.taux");
        if (!(_retenueTaux >= 0.0 && _retenueTaux <= 1.0 / DureeDuPas))
            throw MauvaisReglage("retenue.taux", _retenueTaux, $"une chance par seconde de 0 à {1.0 / DureeDuPas} (l'inverse de la durée du pas : la chance d'un pas reste une probabilité) : la chance qu'un défenseur à portée retienne le porteur pendant une seconde (R241)");
        _retenueFacteurDos = r.Demander("retenue.facteur_dos");
        if (!(_retenueFacteurDos >= 0.0 && _retenueFacteurDos * _retenueTaux * DureeDuPas <= 1.0))
            throw MauvaisReglage("retenue.facteur_dos", _retenueFacteurDos, "un nombre positif ou nul, qui multiplié par « retenue.taux » et la durée du pas ne dépasse pas 1 : ce que le dos du porteur multiplie dans la chance de la retenue (R241)");
        _retenueVitesseLancee = r.Demander("retenue.vitesse_lancee");
        if (!(_retenueVitesseLancee >= 0.0))
            throw MauvaisReglage("retenue.vitesse_lancee", _retenueVitesseLancee, "une vitesse en mètres par seconde, positive ou nulle : à partir d'elle, retenir par derrière un porteur lancé arrête sa course et vaut un carton jaune (R241)");
    }

    /// <summary>R241, 3 : un porteur qui court à cette vitesse (m/s) est-il « lancé » ? Oui à « retenue.vitesse_lancee » ou plus.</summary>
    public bool PorteurLance(double vitesse) => vitesse >= _retenueVitesseLancee;

    /// <summary>
    /// R241, 2 : la chance de retenue d'un pas, avant le lieu : « retenue.taux » × la durée du pas, multipliée par « retenue.facteur_dos »
    /// si le défenseur est dans le dos du porteur.
    /// </summary>
    public double ChanceDeRetenue(int angle) =>
        _retenueTaux * DureeDuPas * (angle == EstimationDuDuel.DeDos ? _retenueFacteurDos : 1.0);

    /// <summary>
    /// R241 : le porteur du pas est-il retenu ? Rend vrai si l'arbitre siffle : les lignes sont écrites, le ballon est mort. Rend faux
    /// sinon : le pas continue comme avant (un tirage de plus a été pris dans le flux « arbitre » si un défenseur était à portée).
    /// </summary>
    private bool JouerLaRetenue(EtatDuMatch etat, PhotoDeLInstant photo, Geste?[] gestes, Hasard arbitre, List<Evenement> evenements)
    {
        BallonSurLeTerrain ballon = etat.Ballon;
        if (!Lot32.Retenue || ballon.Etat != BallonSurLeTerrain.Tenu || ballon.Porteur is not JoueurSurLeTerrain porteur) return false;
        if (porteur.EstGardien || porteur.DeplaceParLaSituation) return false;
        // Le porteur frappe ou vient de disputer un duel à ce pas : pas d'occasion.
        int rangPorteur = RangDe(etat, porteur);
        if (EstUneFrappe(gestes[rangPorteur])) return false;
        if (porteur.PasDuDernierDuelAuSol == etat.Pas) return false;

        // L'adversaire de champ le plus proche, sur les positions du pas (la photo), à égalité le premier dans l'ordre des joueurs.
        JoueurVu p = photo.Joueurs[rangPorteur];
        int rangDefenseur = -1;
        double meilleure = 0.0;
        for (int i = 0; i < photo.Joueurs.Count; i++)
        {
            JoueurVu j = photo.Joueurs[i];
            if (j.Equipe == p.Equipe || j.EstGardien || EstElimine(etat.Joueurs[i].ElimineJusquAuPas, etat.Pas)) continue;
            double d = Distance(p.X, p.Y, j.X, j.Y);
            if (d <= _retenuePortee && (rangDefenseur < 0 || d < meilleure)) { meilleure = d; rangDefenseur = i; }
        }
        if (rangDefenseur < 0) return false;

        JoueurSurLeTerrain defenseur = etat.Joueurs[rangDefenseur];
        JoueurVu v = photo.Joueurs[rangDefenseur];
        EstimationDuDuel estimation = _chanceDuDuel.Estimer(photo, p, v);
        double chance = ChanceDeRetenue(estimation.Angle);
        if (DansLaSurfaceDe(etat, defenseur.Equipe, p.X, p.Y)) chance *= _fauteCoefficientSurface;
        if (!(arbitre.Unite() < chance)) return false;

        // Le carton (R210) : le cas « par derrière » est celui d'un tacle par derrière (le plus fautif, recherche/tactique/13, F3) ; une retenue ne
        // l'est que si elle arrête un porteur lancé (« retenue.vitesse_lancee »). Sinon, seules l'attaque prometteuse et l'occasion nette avertissent.
        bool arreteUneCourse = estimation.Angle == EstimationDuDuel.DeDos && PorteurLance(Maths.Racine(p.Vx * p.Vx + p.Vy * p.Vy));
        CommettreLaFaute(etat, porteur, defenseur, p.X, p.Y, evenements, CompteursDesContactsEtDuels.FauteDeRetenue, deDos: arreteUneCourse, retenue: true);
        return true;
    }
}
