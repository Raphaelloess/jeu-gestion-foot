using Jeu.Match.Agents.Etat;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// Lot 54, côté Décision (R278 « la course du porteur avec le ballon », 2026-12-29), ÉTEINT PAR DÉFAUT (<see cref="InterrupteursDuLot54"/>) : éteint, le moteur redonne ses empreintes d'avant, au bit près.
/// La loi est celle de la Physique (Match.Agents.Physique/LeLot54.cs) ; la Décision ne fait que PRÉVOIR COMME LE MOTEUR : quand le porteur évalue une conduite (durée de la course, duel prévu), il lit la même vitesse
/// maximale et la même accélération que la Physique donnera au porteur qui conduit. Elle ne choisit rien de plus : aucune note ne change, sinon par ces durées.
/// </summary>
public sealed partial class DecisionDesJoueurs
{
    /// <summary>Les interrupteurs du lot 54, tels que le moteur les règle. Éteints dans le jeu.</summary>
    public InterrupteursDuLot54 Lot54 { get; init; } = InterrupteursDuLot54.Eteints;

    // Les valeurs de donnees/reglages/agents.json, demandées règle allumée ou non.
    private double _courseBallonPartVitesse, _courseBallonPartAcceleration;

    private void DemanderLesReglagesDuLot54(LecteurDeReglages reglages)
    {
        _courseBallonPartVitesse = reglages.Demander("course_ballon.part_vitesse");
        if (!(_courseBallonPartVitesse > 0.0 && _courseBallonPartVitesse <= 1.0))
            throw LecteurDeReglages.MauvaisReglage("course_ballon.part_vitesse", "une part de la vitesse maximale, de plus de 0 à 1 : R278, le plafond du porteur qui conduit le ballon");
        _courseBallonPartAcceleration = reglages.Demander("course_ballon.part_acceleration");
        if (!(_courseBallonPartAcceleration > 0.0 && _courseBallonPartAcceleration <= 1.0))
            throw LecteurDeReglages.MauvaisReglage("course_ballon.part_acceleration", "une part de l'accélération maximale, de plus de 0 à 1 : R278, ce que le porteur qui conduit le ballon garde de son accélération");
    }

    /// <summary>La part de sa vitesse maximale que le porteur garde en conduite : « conduite.part_vitesse » (R61), ou « course_ballon.part_vitesse » avec R278.</summary>
    private double PartVitesseDeConduite => Lot54.LaCourseAvecLeBallon ? _courseBallonPartVitesse : _valeur.PartVitesseDeConduite;

    /// <summary>La part de son accélération que le porteur garde en conduite : 1 (rien ne change), ou « course_ballon.part_acceleration » avec R278.</summary>
    private double PartAccelerationDeConduite => Lot54.LaCourseAvecLeBallon ? _courseBallonPartAcceleration : 1.0;

    /// <summary>R279 : le porteur qui conduit court sans freinage vers son point D ; la Décision le prévoit ainsi.</summary>
    private bool ConduiteSansFreinage => Lot54.LePorteurNeFreinePasPourSonPointVise;
}
