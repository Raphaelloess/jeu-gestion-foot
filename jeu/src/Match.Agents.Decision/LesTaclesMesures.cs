using Jeu.Match.Agents.Etat;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// Lot 25, R228 « les tacles mesurés » (2026-12-25), ÉTEINTE PAR DÉFAUT (<see cref="InterrupteursDuLot25"/>) : éteinte, le
/// moteur redonne ses empreintes d'avant, au bit près.
///
/// CE QUE LA RÈGLE REPRODUIT. Un vrai défenseur retarde et n'engage que quand il pense gagner le ballon : une équipe tente
/// 15 à 18 tacles par match et en gagne environ 60 % (recherche/statistiques/03-duels-fautes-tacles.md, section 1). Il
/// retarde par défaut, et engage quand le ballon s'éloigne du pied, quand un partenaire le couvre, ou quand il est le
/// dernier (recherche/tactique/05-jeu-de-tete-tacle-compensation.md, question 2, T1 ; 13-defenseur-dans-sa-surface.md, F1).
///
/// LE DIAGNOSTIC (graines 1 à 4 de la configuration de référence ; specs/moteur-de-match/calculs/tacles_et_degagements.py ;
/// jeu/LISEZMOI.md, « Le lot 25 ») : une équipe tente 44 tacles par match et en gagne la moitié. La cause est le seuil de
/// R80 : « tacle.seuil » vaut 0,5, et la chance que le défenseur estime (R83) vaut 0,5 de côté à vitesses égales : il se
/// jette donc à pile ou face, dès qu'il est à « tacle.distance » du porteur, une fois par seconde (R84). Les tacles du
/// dernier défenseur sans condition de seuil (R184) ne pèsent que 2 par équipe et par match ; les tacles lancés au pas de
/// la frappe (R114) ne sont pas des tacles de trop mais des tacles en retard, comptés à part.
///
/// LA RÈGLE, allumée : dans le test de R80, « tacle_mesure.seuil » remplace « tacle.seuil ». Le défenseur désigné ne tacle
/// que si la chance qu'il estime atteint « tacle_mesure.seuil » − A × « tacle.part_agressivite ». Rien d'autre ne change :
/// la chance (R83, ou celle de la situation, R182), couvert ou dernier (R102), le dernier qui engage (R184), le tacle qui
/// vaut le penalty (R212), l'agressivité, l'issue du duel. Quand il ne tacle pas, il garde son option (presser, cadrer,
/// couper). Le porteur qui prévoit ce tacle (duel prévu « comme le moteur ») fait le même test. Aucun tirage.
/// </summary>
public sealed partial class DecisionDesJoueurs
{
    /// <summary>R80, R228 : la base du seuil du tacle. Éteinte : « tacle.seuil ». Allumée : « tacle_mesure.seuil ».</summary>
    public double BaseDuSeuilDeTacle => Lot25.TaclesMesures ? _tacleMesureSeuil : _duels.TacleSeuil;
}
