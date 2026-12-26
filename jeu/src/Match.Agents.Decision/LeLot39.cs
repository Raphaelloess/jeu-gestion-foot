using Jeu.Match.Agents.Etat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// Lot 39 (2026-12-26), ÉTEINT PAR DÉFAUT (<see cref="InterrupteursDuLot39"/>) : éteint, le moteur redonne ses empreintes d'avant, au bit près.
/// Aucune des deux règles ne retire un tirage ni n'en ajoute : elles changent seulement la réussite estimée d'une passe (le « p » des notes
/// du porteur), donc ce que R49 retient ; les tirages du bruit de R48 tombent aux mêmes endroits (deux par option évaluée).
///
/// R249, L'ÉLAN DU DÉFENSEUR (LaLigneDePasse.cs, « RetardAvecElan » ; branchée ici dans la scène). Le comportement reproduit
/// (recherche/tactique/03-passes-coupees-en-route.md, 2.3 et 3, point 3) : le passeur choisit une ligne qu'aucun défenseur n'atteint à
/// temps, et un défenseur déjà lancé couvre nettement plus qu'un défenseur arrêté. Le moteur lisait chaque défenseur arrêté, parti après sa
/// réaction (« passe.marge_ligne » de marge) : une passe jouée entre deux défenseurs qui courent vers sa ligne passait pour sûre. Allumée,
/// la scène donne à chaque adversaire sa vitesse du moment ; la fermeture f des passes au sol en tient compte. Pas de valeur nouvelle.
///
/// R250, L'ÉCRAN SUR LA PASSE LOBÉE. Le comportement reproduit (jugement de Raphaël du 26/12 sur deux passes lobées de la graine 1 : « une
/// fois que le défenseur est sur la ligne de passe, peu de joueurs la tenteraient » ; physique : un ballon lobé est encore bas près du pied
/// du passeur, un défenseur planté sur la ligne à quelques mètres le gêne) : l'estimation de R38 ne regardait que l'adversaire le plus proche du point
/// d'arrivée. Allumée, la réussite estimée d'une passe lobée baisse de « lobee.perte_ecran » quand un adversaire de champ est à
/// « lobee.ecran_distance » du passeur ou moins, devant lui, et à « lobee.ecran_largeur » de la ligne ou moins. Les trois valeurs sont SANS SOURCE
/// DANS LE RÉEL (point L39-1) : elles viennent de la mesure du moteur (graines 1 à 4 de plus17, voir le LISEZMOI) et d'un jugement, pas d'une
/// donnée de matchs.
///
/// À VALIDER PAR RAPHAËL : les trois valeurs de R250 ; que la passe lobée avec un défenseur sur sa ligne reste jouable (moins notée), plutôt
/// qu'interdite.
/// </summary>
public sealed partial class DecisionDesJoueurs
{
    /// <summary>Les interrupteurs du lot 39, tels que le moteur les règle. Éteints dans le jeu.</summary>
    public InterrupteursDuLot39 Lot39 { get; init; } = InterrupteursDuLot39.Eteints;

    // R250 : les trois valeurs de donnees/reglages/agents.json, demandées règles allumées ou non.
    private double _lobeeEcranDistance, _lobeeEcranLargeur, _lobeePerteEcran;

    private void DemanderLesReglagesDuLot39(LecteurDeReglages reglages)
    {
        _lobeeEcranDistance = reglages.Demander("lobee.ecran_distance");
        if (!(_lobeeEcranDistance >= 0.0))
            throw LecteurDeReglages.MauvaisReglage("lobee.ecran_distance", "une distance en mètres, positive ou nulle : un adversaire à cette distance du passeur ou moins, sur la ligne de la passe lobée, la gêne (R250)");
        _lobeeEcranLargeur = reglages.Demander("lobee.ecran_largeur");
        if (!(_lobeeEcranLargeur >= 0.0))
            throw LecteurDeReglages.MauvaisReglage("lobee.ecran_largeur", "une distance en mètres, positive ou nulle : un adversaire à cette distance de la ligne de la passe lobée ou moins est sur sa ligne (R250)");
        _lobeePerteEcran = reglages.Demander("lobee.perte_ecran");
        if (!(_lobeePerteEcran >= 0.0 && _lobeePerteEcran <= 1.0))
            throw LecteurDeReglages.MauvaisReglage("lobee.perte_ecran", "une part de réussite, de 0 à 1 : ce que la réussite estimée d'une passe lobée perd quand un adversaire est sur sa ligne tout près du passeur (R250)");
    }

    /// <summary>
    /// R250 : vrai si un adversaire de champ (le gardien exclu) est devant le passeur (sur le sens de la passe), à « lobee.ecran_distance » de lui ou
    /// moins et à « lobee.ecran_largeur » du segment du passeur au point visé ou moins. Faux règle éteinte.
    /// </summary>
    private bool UnEcranSurLaLobee(Scene s, double du, double dv) => Lot39.EcranSurLaLobee && UnEcranDevantLePasseur(s, du, dv);

    /// <summary>L'écran de R250 sans lire l'interrupteur (le lot 40, R251, le lit aussi) : un adversaire de champ devant le passeur, près de lui, sur la ligne.</summary>
    private bool UnEcranDevantLePasseur(Scene s, double du, double dv)
    {
        double eu = du - s.U, ev = dv - s.V;
        foreach ((double au, double av, bool gardien) in s.Adversaires)
        {
            if (gardien) continue;
            if (Distance(s.U, s.V, au, av) > _lobeeEcranDistance) continue;
            if ((au - s.U) * eu + (av - s.V) * ev <= 0.0) continue;
            if (Placement.DistanceAuSegment(au, av, s.U, s.V, du, dv) <= _lobeeEcranLargeur) return true;
        }
        return false;
    }

    /// <summary>R250 : ce que la réussite estimée d'une passe lobée perd à cause de l'écran ; zéro règle éteinte ou sans écran.</summary>
    private double PerteDeLEcran(Scene s, double du, double dv) => UnEcranSurLaLobee(s, du, dv) ? _lobeePerteEcran : 0.0;

    /// <summary>
    /// R249 : l'adversaire tel que le passeur le lit sur cette photo, avec sa vitesse du moment (dans le repère de l'équipe du passeur, comme
    /// pour la défense projetée : sens × vx, −sens × vy) quand la règle est allumée ; sinon le calcul d'avant.
    /// </summary>
    private AdversaireDeLaLigne AdversaireLuAvecSonElan(JoueurVu j, double u, double v, int sens)
    {
        AdversaireDeLaLigne lu = AdversaireDeLaLigne(j, u, v);
        if (!Lot39.ElanDuDefenseur) return lu;
        // R252 (lot 40, éteinte dans le jeu) : le rayon de la pression de réception (R37, point 98) borne la zone où ce défenseur, s'il arrive après le ballon, ne coupe plus la ligne.
        return lu with { Vu = sens * j.Vx, Vv = -sens * j.Vy, ZoneDuReceveur = Lot40.MarqueurDuReceveur ? _p.PressionRayon : 0.0 };
    }
}
