using Jeu.Match.Agents.Etat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Physique;

/// <summary>
/// Lot 46, R264 « la passe se disperse avec la vitesse du ballon » et R265 « celui qui presse le passeur lit sa passe » (2026-12-28),
/// ÉTEINTES PAR DÉFAUT (<see cref="InterrupteursDuLot46"/>) : éteintes, le moteur redonne ses empreintes d'avant, au bit près.
///
/// R264. COMPORTEMENT. Plus un ballon part vite, plus sa direction de départ est dispersée : écart-type en largeur proportionnel à la vitesse
/// élevée à la puissance 0,505 (Journal of Biomechanics 72, 2018 : 20 joueurs, 8 466 tirs au but, loi vitesse-précision ; fiche
/// recherche/tactique/10, déjà lue par R131 pour les tirs). L'étude mesure des tirs au but, pas des passes : l'ÉTENDRE À LA PASSE EST UNE
/// HYPOTHÈSE (point L46-1), la même variabilité du geste du pied. Le moteur donnait à toute passe le même écart-type d'angle
/// (« passe.erreur_angle » × E), quelle que soit la vitesse (mesuré : 2,9° pour des passes de 11 à 17 m/s). RÈGLE : l'angle d'erreur d'une
/// passe, d'un centre (pas d'un dégagement, qui a son propre écart) est multiplié par (v / « passe.dispersion_vitesse_ref »)^« passe.dispersion_exposant »,
/// v étant la vitesse horizontale voulue du ballon (celle de la frappe au sol, ou la vitesse du lob), avant l'erreur de force.
/// « passe.dispersion_vitesse_ref » (13,7 m/s) est la médiane des vitesses de départ des passes au sol du moteur (graines 1 à 4, configuration
/// d'ensemble : 13,71 m/s) : à cette vitesse l'erreur est celle d'avant, plus lente elle est plus petite, plus rapide plus grande.
/// LE HASARD : aucun tirage de plus ; les tirages z1 et z2 sont les mêmes qu'avant, seul l'angle qu'ils tournent change.
///
/// R265. COMPORTEMENT. Un défenseur qui presse le passeur à quelques mètres lit son geste (hanches, pied d'appui) : il n'est pas surpris par la
/// passe et peut tendre la jambe sur la ligne (recherche/tactique/07-anticiper-la-passe.md, H2 : des défenseurs de bon niveau prévoient la passe
/// suivante dans 65,5 % des cas avec 120 ms d'avance, contre 35,0 % pour des amateurs ; jugement de Raphaël du 2026-12-26 : « une passe qui
/// passe à côté d'un défenseur ne doit passer que si elle est millimétrée »). Le moteur laissait le presseur « surpris » pendant les 0,7 s de
/// sa réaction : il ne touchait que le ballon passé à « controle.rayon_surpris » (0,4 m) de lui, donc presque jamais une passe courte (R58).
/// RÈGLE : l'adversaire de champ le plus proche du passeur à la frappe, s'il est à « pression.rayon » ou moins de lui (la distance de R35 :
/// SANS SOURCE pour cet usage, point L46-2), n'est pas surpris par cette passe au sol : son rayon de contact est « controle.rayon » dès la
/// frappe, comme celui du partenaire visé ou de celui qui a anticipé juste (R105). Il n'y a ni geste, ni course, ni temps de réaction de plus :
/// seul le rayon change ; la chance de toucher reste celle de R246 si elle est allumée. LE HASARD : aucun tirage de plus.
/// </summary>
public sealed partial class PhysiqueDuPas
{
    /// <summary>Les interrupteurs du lot 46, tels que le moteur les règle. Éteints dans le jeu.</summary>
    public InterrupteursDuLot46 Lot46 { get; init; } = InterrupteursDuLot46.Eteints;

    // R264 : les valeurs de donnees/reglages/agents.json, demandées règle allumée ou non.
    private double _passeDispersionVitesseRef, _passeDispersionExposant;

    private void DemanderLesReglagesDuLot46(LecteurDeReglages r)
    {
        _passeDispersionVitesseRef = r.Demander("passe.dispersion_vitesse_ref");
        if (!(_passeDispersionVitesseRef > 0.0))
            throw MauvaisReglage("passe.dispersion_vitesse_ref", _passeDispersionVitesseRef, "une vitesse en m/s strictement positive : la vitesse de passe à laquelle l'erreur de direction est « passe.erreur_angle » × E (R264)");
        _passeDispersionExposant = r.Demander("passe.dispersion_exposant");
        if (!(_passeDispersionExposant >= 0.0 && _passeDispersionExposant <= 3.0))
            throw MauvaisReglage("passe.dispersion_exposant", _passeDispersionExposant, "un exposant de 0 à 3 (0 : la vitesse ne change pas l'erreur de direction ; 0,505 : celui des tirs de l'étude de 2018) (R264)");
    }

    /// <summary>R264, la formule seule : (vitesse / référence)^exposant ; 1 pour une vitesse nulle ou négative (aucune erreur de plus, aucun tirage).</summary>
    public static double FacteurDeVitesse(double vitesse, double reference, double exposant) =>
        vitesse > 0.0 ? Maths.Puissance(vitesse / reference, exposant) : 1.0;

    /// <summary>R264 : le facteur de l'angle d'erreur d'une passe lancée à la vitesse horizontale « vitesse » (m/s) ; 1 règle éteinte.</summary>
    public double FacteurDeVitesseDeLaPasse(double vitesse) =>
        Lot46.DispersionSelonLaVitesse ? FacteurDeVitesse(vitesse, _passeDispersionVitesseRef, _passeDispersionExposant) : 1.0;

    /// <summary>
    /// R265 : l'adversaire de champ le plus proche de (x ; y), à « pression.rayon » ou moins ; à égale distance le premier de la liste (rang le plus bas) ;
    /// personne si aucun n'est assez près ou si la règle est éteinte.
    /// </summary>
    private JoueurSurLeTerrain? LePresseurDuPasseur(EtatDuMatch etat, string equipeDuPasseur, double x, double y)
    {
        if (!Lot46.PresseurNonSurpris) return null;
        JoueurSurLeTerrain? meilleur = null;
        double distanceMin = _pressionRayon;
        foreach (JoueurSurLeTerrain j in etat.Joueurs)
        {
            if (j.Equipe == equipeDuPasseur || j.EstGardien) continue;
            double d = Distance(x, y, j.X, j.Y);
            if (d <= distanceMin && (meilleur == null || d < distanceMin)) { meilleur = j; distanceMin = d; }
        }
        return meilleur;
    }
}
