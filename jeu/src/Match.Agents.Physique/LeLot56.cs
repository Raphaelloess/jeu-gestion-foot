using Jeu.Match.Agents.Etat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Physique;

/// <summary>
/// Lot 56, R282 « le receveur lancé garde sa vitesse en contrôlant » et R283 « la reprise de course part déjà vers l'avant » (2026-12-29), ÉTEINTES PAR DÉFAUT (<see cref="InterrupteursDuLot56"/>) :
/// éteintes, le moteur redonne ses empreintes d'avant, au bit près.
///
/// LE CONSTAT (jeu/LISEZMOI.md, « Le lot 56 » ; programme specs/moteur-de-match/calculs/reception_du_receveur_lot_56.py ; sorties qualite/balayage/2026-12-23/lot-56-*). Raphaël (27 et 29/12) : « les
/// joueurs s'arrêtent toujours ou avancent très très lentement avec le ballon ». Le lot 55 avait situé la lenteur dans la première seconde après la réception. Mesuré pas à pas sur les réceptions de
/// la configuration F (graines 1 à 4) : le receveur qui court à 3 m/s ou plus arrive à 4,85 m/s ; au pas du contrôle il a 0,95 de cette vitesse, au pas suivant 0,82 (la Décision donne TEMPORISER
/// à ce pas, R31, et R8 le fait freiner pour s'arrêter sur place), au deuxième 0,73, une demi-seconde après 0,59 ; et 45 % de ces receveurs reprennent leur course par un virage de 90° ou plus
/// (vitesse à 0,5 s : 2,1 à 2,5 m/s contre 4,6 m/s pour un virage de moins de 45°).
///
/// LE RÉEL. AUCUNE SOURCE dans le dépôt (recherche/statistiques, recherche/tactique, fiches enregistrées) ne chiffre la vitesse d'un receveur avant, pendant et après son premier contrôle, ni la
/// perte de vitesse d'un contrôle orienté (fiche 04, section 2 : « aucun chiffre » sur le contrôle). Le comportement visé est celui du football : un joueur qui reçoit en mouvement ne s'arrête pas à
/// son premier contact, il le joue dans le sens où il veut repartir (contrôle orienté) et garde l'essentiel de sa vitesse. TOUT CE QUI SUIT EST UNE HYPOTHÈSE de modèle (points L56-1 à L56-4).
///
/// R282. COMPORTEMENT. Le receveur lancé ne se met pas à l'arrêt pendant son contrôle. LOI : pendant les « controle.delai » pas qui suivent l'obtention, le receveur qui court à
/// « reception.vitesse_min » ou plus et à qui la Décision donne TEMPORISER (ou le laisse temporiser, R31) continue sa course en ligne droite à sa vitesse, sans freiner ; sans la règle, la
/// temporisation de R31 vise l'endroit où il se trouve et R8 le fait freiner de 0,6 m/s à chaque pas. Aucun tirage.
///
/// R283. COMPORTEMENT. Le premier contact oriente la course : le receveur repart déjà dans la direction qu'il veut. LOI : à la première décision qui suit le contrôle (au pas « controle.delai » de la
/// possession), si c'est une conduite et que le receveur court à « reception.vitesse_min » ou plus, sa vitesse est tournée vers la direction demandée, d'au plus « reception.angle_max » degrés, et
/// multipliée par un facteur qui va de 1 (aucune rotation) à « reception.vitesse_gardee » (rotation de « reception.angle_max ») : 1 − (1 − part) × (1 − cos α) / (1 − cos angle_max), α étant l'angle tourné.
/// R8 reprend ensuite de cette vitesse : la loi de virage (zigzag de Preissler, lot 54) n'est pas touchée pour le reste de la course. Aucun tirage. La Décision ne prévoit pas cette rotation dans
/// son duel prévu (LeDuelPrevu.cs : module de tech-moteur-ia, non touché) ; elle prévoit la première conduite un peu plus lente que le moteur ne la joue.
///
/// VALEURS (agents.json, toutes SANS SOURCE) : « reception.vitesse_min » 3 m/s (la même que « elan.vitesse_min » du lot 53) ; « reception.angle_max » 45° (un demi-tour sur le premier contact,
/// pas plus ; HYPOTHÈSE) ; « reception.vitesse_gardee » 0,9 (10 % de la vitesse perdue pour la rotation maximale ; HYPOTHÈSE).
/// </summary>
public sealed partial class PhysiqueDuPas
{
    /// <summary>Les interrupteurs du lot 56, tels que le moteur les règle. Éteints dans le jeu.</summary>
    public InterrupteursDuLot56 Lot56 { get; init; } = InterrupteursDuLot56.Eteints;

    // Les valeurs de donnees/reglages/agents.json et de « controle.delai », demandées règle allumée ou non.
    private double _receptionVitesseMin, _receptionAngleMax, _receptionVitesseGardee, _receptionCosAngleMax, _receptionSinAngleMax;
    private long _receptionDelai;

    private void DemanderLesReglagesDuLot56(LecteurDeReglages r)
    {
        _receptionVitesseMin = r.Demander("reception.vitesse_min");
        if (!(_receptionVitesseMin >= 0.0))
            throw MauvaisReglage("reception.vitesse_min", _receptionVitesseMin, "une vitesse en m/s, positive ou nulle : R282 et R283, la vitesse à partir de laquelle un receveur est « lancé »");
        _receptionAngleMax = r.Demander("reception.angle_max");
        if (!(_receptionAngleMax >= 0.0 && _receptionAngleMax <= 180.0))
            throw MauvaisReglage("reception.angle_max", _receptionAngleMax, "un angle de 0 à 180 degrés : R283, ce dont le premier contact peut tourner la course (0 : rien ne tourne)");
        _receptionVitesseGardee = r.Demander("reception.vitesse_gardee");
        if (!(_receptionVitesseGardee > 0.0 && _receptionVitesseGardee <= 1.0))
            throw MauvaisReglage("reception.vitesse_gardee", _receptionVitesseGardee, "une part de plus de 0 à 1 : R283, ce que le receveur garde de sa vitesse quand le premier contact tourne sa course de l'angle maximal");
        _receptionDelai = EnPas(r, "controle.delai", 0);
        double angle = _receptionAngleMax * DegresEnRadians;
        _receptionCosAngleMax = Maths.Cosinus(angle);
        _receptionSinAngleMax = Maths.Sinus(angle);
    }

    /// <summary>
    /// Les pas écoulés depuis l'obtention, comptés comme la Décision (R31) : 1 au pas qui suit l'obtention (celui où elle donne TEMPORISER), « controle.delai » au pas de sa première décision.
    /// Vide si la photo ne dit pas d'obtention (photo fabriquée à la main), et pour un gardien.
    /// </summary>
    private long? PasDepuisLObtention(PhotoDeLInstant photo, JoueurSurLeTerrain porteur) =>
        !porteur.EstGardien && photo.Obtention is ObtentionVue obtention ? photo.Pas + 1 - obtention.Pas : null;

    /// <summary>
    /// R282 : le déplacement du receveur lancé pendant son contrôle, ou rien si la règle ne s'applique pas (éteinte, plus dans le contrôle, ou trop lent). Une course sans freinage (R8) vers un point
    /// à « conduite.distance » devant lui, dans le sens de sa vitesse, à l'allure qui donne exactement sa vitesse : sa vitesse ne change pas.
    /// </summary>
    private Deplacement? LeControleSansFreiner(PhotoDeLInstant photo, JoueurSurLeTerrain porteur, JoueurVu vu)
    {
        if (!Lot56.LeReceveurLanceGardeSaVitesse) return null;
        if (PasDepuisLObtention(photo, porteur) is not long ecoules || ecoules >= _receptionDelai) return null;
        double w = Maths.Racine(porteur.Vx * porteur.Vx + porteur.Vy * porteur.Vy);
        double maximale = VitesseMaximale(vu);
        if (!(w > 0.0 && w >= _receptionVitesseMin && maximale > 0.0)) return null;
        double allure = w < maximale ? w / maximale : 1.0;
        return new Deplacement(vu.X + _conduiteDistance * porteur.Vx / w, vu.Y + _conduiteDistance * porteur.Vy / w, allure, "temporisation", SansFreinage: true);
    }

    /// <summary>
    /// R283, la loi seule : la vitesse (vx ; vy), non nulle, tournée vers la direction (dx ; dy) d'au plus l'angle dont on donne le cosinus et le sinus (« cosMax », « sinMax », de 0 à 180 degrés), du côté de
    /// (dx ; dy) ; sa grandeur est multipliée par 1 − (1 − « partGardee ») × (1 − cos α) / (1 − cosMax), α étant l'angle tourné (0 : rien ne change ; l'angle maximal : « partGardee »).
    /// À cosMax égal à 1 (angle maximal nul), la vitesse ne change pas.
    /// </summary>
    public static (double Vx, double Vy) VitesseApresLePremierContact(double vx, double vy, double dx, double dy, double cosMax, double sinMax, double partGardee)
    {
        double w = Maths.Racine(vx * vx + vy * vy);
        double longueur = Maths.Racine(dx * dx + dy * dy);
        if (!(w > 0.0 && longueur > 0.0 && cosMax < 1.0)) return (vx, vy);
        double ux = vx / w, uy = vy / w, ex = dx / longueur, ey = dy / longueur;
        double cos = ux * ex + uy * ey, sin = ux * ey - uy * ex;
        double nx, ny, cosTourne;
        if (cos >= cosMax)
        {
            // La direction demandée est dans le cône : la course part droit vers elle.
            nx = ex;
            ny = ey;
            cosTourne = cos;
        }
        else
        {
            // Au-delà, le premier contact tourne la course de l'angle maximal, du côté de la direction demandée.
            double s = sin >= 0.0 ? sinMax : -sinMax;
            nx = ux * cosMax - uy * s;
            ny = ux * s + uy * cosMax;
            cosTourne = cosMax;
        }
        double part = 1.0 - (1.0 - partGardee) * (1.0 - cosTourne) / (1.0 - cosMax);
        return (w * part * nx, w * part * ny);
    }

    /// <summary>
    /// R283 : à la première décision qui suit le contrôle, si elle est une conduite vers (dx ; dy), la vitesse du receveur tourne vers cette direction (<see cref="VitesseApresLePremierContact"/>).
    /// Rien si la règle est éteinte, si ce n'est pas le pas de la première décision, ou si le joueur est plus lent que « reception.vitesse_min ». Rend vrai si la vitesse a été changée.
    /// </summary>
    private bool OrienterLaReprise(PhotoDeLInstant photo, JoueurSurLeTerrain porteur, double dx, double dy)
    {
        if (!Lot56.LaReprisePartDejaVersLAvant) return false;
        if (PasDepuisLObtention(photo, porteur) is not long ecoules || ecoules != _receptionDelai) return false;
        double w = Maths.Racine(porteur.Vx * porteur.Vx + porteur.Vy * porteur.Vy);
        if (!(w > 0.0 && w >= _receptionVitesseMin)) return false;
        (porteur.Vx, porteur.Vy) = VitesseApresLePremierContact(porteur.Vx, porteur.Vy, dx, dy, _receptionCosAngleMax, _receptionSinAngleMax, _receptionVitesseGardee);
        return true;
    }
}
