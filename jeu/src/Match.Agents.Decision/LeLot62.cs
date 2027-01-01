using Jeu.Match.Agents.Etat;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// Lot 62 (2027-01-01), ÉTEINT PAR DÉFAUT (<see cref="InterrupteursDuLot62"/>) : éteint, le moteur redonne ses empreintes d'avant, au bit près. Un interrupteur n'éteint que sa règle. Aucune des deux règles ne tire de hasard
/// et aucune ne lit une valeur nouvelle du fichier de réglages.
///
/// LE CONSTAT (jeu/LISEZMOI.md, « Le lot 62 » ; programme specs/moteur-de-match/calculs/horizon_du_duel_lot_62.py ; graines 1 à 4 de K15 = K14 + R290 + R291, qualite/balayage/2026-12-23/lot-62-*). Jugement de Raphaël (27, 29,
/// 31/12 et 1/1) : « les joueurs s'arrêtent ou avancent très très lentement avec le ballon ». Le lot 61 a montré que le porteur est puni par l'horizon du duel qu'il prévoit : pour juger une conduite vers D (5 m devant lui),
/// la Décision déroule le duel pas par pas jusqu'à ce que le porteur prévu soit posé sur D en freinant (R8) ou arrêté par un corps, au plus 30 pas (3 s), et retient le PREMIER tacle du défenseur désigné sur tout ce temps.
/// Mesuré sur K15 : horizon prévu de 11 à 30 pas pour 91,9 % des options de conduite (1,1 à 3 s), tacle prévu pour 12,7 % des options dont 87,9 % APRÈS le pas 5, et parmi les conduites RETENUES au plus 0,5 % ont un tacle prévu :
/// la Décision ne conduit que si le défenseur ne peut pas toucher le porteur dans les trois secondes qui suivent, alors que le moteur redécide toutes les 5 pas (0,5 s).
///
/// « PRÉVOIR COMME LE MOTEUR » (DP1 à DP4) veut que la prévision rejoue ce que le moteur fera ; or le moteur ne fait pas tenir une conduite 3 s : à chaque période de décision le porteur regarde de nouveau, et peut passer, dribbler
/// ou changer de cap. Le tacle que la prévision trouve au pas 12 est un tacle que la décision du pas 5 ou du pas 10 aura le temps d'éviter. La fenêtre du tacle prévu est donc celle que le porteur engage. Le reste du duel prévu ne
/// change pas : le lieu et le moment où le ballon sera joué ensuite (D au pas m, ou le point où un corps l'arrête), la course du défenseur et celle des autres joueurs sont déroulés en entier ; seul le test du tacle est borné.
///
/// R294, LE DUEL PRÉVU NE JUGE QUE L'ENGAGEMENT. Le comportement reproduit : un porteur qui conduit ne s'engage que jusqu'à son prochain regard ; il écarte le défenseur qui l'atteindrait plus tard (sa décision suivante le
/// verra venir : passe, dribble, changement de cap). Source : le moteur redécide toutes les « decision.periode » pas (5 pas, 0,5 s ; lot 60 : 3 275 intervalles sur 3 322 à exactement 5 pas) ; que le vrai porteur juge le duel sur
/// une durée donnée n'a pas de source lue dans le dépôt : HYPOTHÈSE (point L62-1). Règle : le tacle prévu à un pas supérieur à « decision.periode » n'est pas retenu (ni perte, ni fin de la prévision) ; la prévision continue et
/// le lieu de la conduite se lit comme pour une conduite sans tacle prévu.
///
/// R295, LE DUEL PRÉVU JUGE LA DURÉE JUSQU'À D. Le comportement reproduit : un porteur qui court vers un point ne craint pas un défenseur qui ne le toucherait qu'après ce point, puisqu'il y sera arrivé et aura regardé. Règle :
/// le tacle prévu n'est retenu que jusqu'au pas où le porteur, lancé vers D SANS freiner (R8, « sansFreinage », la course de R279 et de R291) à sa vitesse de conduite, atteint ou dépasse D ; ce pas est au plus 30. Sans R279,
/// la prévision elle-même freine pour s'arrêter sur D (elle dure 1,1 à 3 s) : R295 la borne au temps qu'il faut pour y arriver en courant. Les deux règles ensemble : la plus petite des deux fenêtres.
///
/// Les notes du porteur, quand une règle est allumée et que la fenêtre a écarté un tacle, écrivent ce que la Décision aurait donné sans elle (« long_tacle_au_pas », « long_pdef », « long_perte » : le premier tacle hors fenêtre) ; la
/// note longue s'en déduit (voir le programme de mesure) : elle ne change pas le jeu, les champs sont écrits seulement quand une règle est allumée.
///
/// À VALIDER PAR RAPHAËL : (1) L62-1 : que le porteur ne juge le duel que sur la période de décision est une hypothèse (aucune source sur l'horizon de prévision du porteur) ; (2) L62-2 : la fenêtre de R295 (le temps de course
/// jusqu'à D) est un choix de la règle, non mesuré sur de vrais joueurs.
/// </summary>
public sealed partial class DecisionDesJoueurs
{
    /// <summary>Les interrupteurs du lot 62, tels que le moteur les règle. Éteints dans le jeu.</summary>
    public InterrupteursDuLot62 Lot62 { get; init; } = InterrupteursDuLot62.Eteints;

    /// <summary>
    /// Le dernier pas (1 à 30) où le tacle prévu d'une conduite est retenu : aucune limite (la borne de sûreté du duel) règles éteintes ; R294 : « decision.periode » ; R295 : le pas où le porteur, sans freiner, atteint ou dépasse D
    /// (<see cref="PasJusquaDSansFreiner"/>) ; les deux : le plus petit.
    /// </summary>
    private int FenetreDuTacle(JoueurVu porteur, double vmaxP, double accP, double cibleX, double cibleY, double demiLongueur, double demiLargeur)
    {
        int fenetre = BorneDeSureteDuDuelPrevu;
        if (Lot62.LeDuelNeJugeQueLEngagement && (int)_p.Periode < fenetre) fenetre = (int)_p.Periode;
        if (Lot62.LeDuelJugeLaDureeJusquaD)
        {
            int jusquaD = PasJusquaDSansFreiner(porteur, vmaxP, accP, cibleX, cibleY, demiLongueur, demiLargeur);
            if (jusquaD < fenetre) fenetre = jusquaD;
        }
        return fenetre;
    }

    /// <summary>Tests (lot 62) : le pas de R295 pour ce porteur de la photo vers (cibleX ; cibleY), repère du terrain, avec la vitesse et l'accélération de conduite du duel prévu. Rien du jeu ne l'appelle.</summary>
    public int PasJusquaDPourLesTests(JoueurVu porteur, double cibleX, double cibleY) =>
        PasJusquaDSansFreiner(porteur, _modeleDuTir.VitesseMaximale(porteur) * PartVitesseDeConduite, _modeleDuTir.AccelerationMaximale(porteur), cibleX, cibleY, _longueur / 2.0, _largeur / 2.0);

    /// <summary>
    /// R295 : le premier pas où le porteur, lancé vers D sans freiner (R8, course sans freinage : il vise la vitesse qui le pose sur D s'il le peut, sinon son plafond), atteint ou dépasse D : le pas où il est posé sur D, ou celui où son
    /// déplacement de ce pas couvre ce qui lui restait (il repart alors vers D, ou le dépasse). Au plus <see cref="BorneDeSureteDuDuelPrevu"/> ; au moins 1. Le plafond, l'accélération et la part d'accélération sont ceux de la conduite du duel prévu.
    /// </summary>
    private int PasJusquaDSansFreiner(JoueurVu porteur, double vmaxP, double accP, double cibleX, double cibleY, double demiLongueur, double demiLargeur)
    {
        double x = porteur.X, y = porteur.Y, vx = porteur.Vx, vy = porteur.Vy;
        for (int j = 1; j <= BorneDeSureteDuDuelPrevu; j++)
        {
            double avantX = x, avantY = y;
            PasDuJoueur.Deplacer(vmaxP, accP, _d.PartFreinage, _d.VitesseArretNet, _d.PartDemarrage, PartAccelerationDeConduite, true, cibleX, cibleY, 1.0, true,
                demiLongueur, demiLargeur, ref x, ref y, ref vx, ref vy);
            double restait = Distance(avantX, avantY, cibleX, cibleY);
            double parcouru = Distance(avantX, avantY, x, y);
            // Un milliardième de marge : arrivé « exactement », le pas couvre ce qui restait au dernier chiffre près.
            if (parcouru * (1.0 + PasDuJoueur.MargeDeCalcul) >= restait) return j;
        }
        return BorneDeSureteDuDuelPrevu;
    }
}
