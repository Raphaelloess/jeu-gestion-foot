using Jeu.Match.Agents.Etat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// Lot 24, R225 « le hors-jeu vient du comportement » (2026-12-25), ÉTEINTE PAR DÉFAUT (<see cref="InterrupteursDuLot24"/>) :
/// éteinte, le moteur redonne ses empreintes d'avant, au bit près.
///
/// CE QUE LA RÈGLE REPRODUIT. Dans le vrai football, une équipe est sifflée hors-jeu 2,3 à 3,2 fois par match
/// (recherche/statistiques/05-table-de-reference-du-moteur.md, ligne 25). L'attaquant joue « sur la ligne » : il se tient à
/// la hauteur de l'avant-dernier défenseur, pas un mètre derrière, et part dans son dos ; quand la ligne remonte, il met
/// un temps à la suivre et se retrouve au-delà (recherche/tactique/08-comportements-defense-attaque.md : « partir tard
/// ou de loin », les appels dans le dos ; 01-effets-tactiques-etapes-1-2.md : « le piège du hors-jeu : il faut des appels
/// à prendre au piège »). Le passeur, lui, n'a pas l'œil de l'arbitre assistant : à vingt ou trente mètres, il ne voit pas
/// si son partenaire dépasse la ligne d'un demi-mètre, et il donne le ballon. SANS SOURCE pour les deux grandeurs (la
/// marge que garde un attaquant, l'erreur de lecture d'un passeur) : points L24-1 et L24-2.
///
/// LE DIAGNOSTIC (quatre matchs de la configuration de référence, graines 1 à 4 ; specs/moteur-de-match/calculs/
/// hors_jeu_et_fautes.py). La loi est codée et branchée (R62, Physique : « Signaler » à la frappe, « HorsJeu » au premier
/// contact du joueur signalé) ; elle ne se déclenche jamais, parce que la Décision la connaît au centimètre :
/// - le passeur écarte de ses options tout partenaire au-delà de la limite, calculée sur le même état, avec le même test
///   que l'arbitre (R37) : sur 3 840 passes et centres, un partenaire est au-delà 79 fois (2 %), il n'est jamais servi ;
/// - l'attaquant vise au plus haut « la limite moins placement.marge_hors_jeu » (1 m, R26) : il se tient un mètre en jeu.
///   Le partenaire visé est à moins d'un mètre de la limite pour 2 % des passes seulement ;
/// - la ligne défensive, elle, est bien haute (l'avant-dernier défenseur à 42 m de sa ligne de but en médiane quand le
///   ballon est dans le camp adverse, 28 m quand il est entre le milieu et 35 m du but) : elle n'est pas en cause.
///
/// LA RÈGLE, allumée :
/// 1. L'ATTAQUANT JOUE SUR LA LIGNE (R26, R27) : la marge de recul devient « hors_jeu.marge_attaquant » (0 m) au lieu de
///    « placement.marge_hors_jeu » (1 m). Il vise la limite elle-même ; il est en jeu tant qu'il la tient, et au-delà
///    pendant qu'il la rattrape quand elle remonte (R8 : il freine, se retourne, repart).
/// 2. LE PASSEUR LIT LA LIGNE DE LOIN (R37) : un partenaire vu n'est écarté pour hors-jeu que s'il dépasse la limite de
///    plus de « hors_jeu.lecture_passeur » × sa distance au passeur. En deçà, le passeur le croit en jeu : il note la
///    passe comme une autre, et s'il la joue, la Physique siffle (R62) quand ce partenaire touche le ballon le premier.
/// Rien d'autre ne change : la loi (R62), les remises sans hors-jeu (touche, six mètres, corner), le placement sur coup
/// franc (R209, qui garde sa marge), le tireur d'une remise sans partenaire vu (R50), ce que la défense lit (R116).
/// Aucun tirage.
///
/// À VALIDER PAR RAPHAËL (voir jeu/LISEZMOI.md, « Le lot 24 ») : l'erreur du passeur ne va que dans un sens (il sert un
/// partenaire hors-jeu de peu, il ne prive jamais d'un ballon un partenaire en jeu de peu) ; un dégagement reste sans
/// hors-jeu (R62), alors que la loi du jeu n'en exempte que la touche, le coup de pied de but et le corner.
/// </summary>
public sealed partial class DecisionDesJoueurs
{
    /// <summary>Les interrupteurs du lot 24, tels que le moteur les règle. Éteints dans le jeu. La Décision ne lit que R225.</summary>
    public InterrupteursDuLot24 Lot24 { get; init; } = InterrupteursDuLot24.Eteints;

    // R225 : les deux valeurs de donnees/reglages/agents.json, demandées règle allumée ou non.
    private double _horsJeuMargeAttaquant, _horsJeuLecturePasseur;

    private void DemanderLesReglagesDuHorsJeu(LecteurDeReglages reglages)
    {
        _horsJeuMargeAttaquant = reglages.Demander("hors_jeu.marge_attaquant");
        if (!(_horsJeuMargeAttaquant >= 0.0))
            throw LecteurDeReglages.MauvaisReglage("hors_jeu.marge_attaquant", "une distance en mètres, positive ou nulle : le recul que garde un attaquant sous la limite du hors-jeu (R225)");
        _horsJeuLecturePasseur = reglages.Demander("hors_jeu.lecture_passeur");
        if (!(_horsJeuLecturePasseur >= 0.0))
            throw LecteurDeReglages.MauvaisReglage("hors_jeu.lecture_passeur", "une part positive ou nulle : les mètres de hors-jeu que le passeur ne voit pas, par mètre qui le sépare de son partenaire (R225)");
    }

    /// <summary>R26, R225, 1 : le recul de l'attaquant sous la limite du hors-jeu. Éteinte : « placement.marge_hors_jeu ». Allumée : « hors_jeu.marge_attaquant ».</summary>
    public double MargeDeLAttaquant => Lot24.HorsJeuDuComportement ? _horsJeuMargeAttaquant : _r.MargeHorsJeu;

    /// <summary>
    /// R225, 2, sans l'interrupteur : ce que le passeur ne voit pas, en mètres, pour un partenaire à « distance » mètres de
    /// lui : « lecture » × distance.
    /// </summary>
    public static double ErreurDeLectureDuPasseur(double distance, double lecture) => lecture * distance;

    /// <summary>
    /// R37, R225, 2 : le passeur placé en (pu ; pv) écarte-t-il pour hors-jeu le partenaire placé en (ju ; jv), la limite
    /// de R62 étant « limite » ? Éteinte : dès qu'il la dépasse (ju &gt; limite). Allumée : seulement s'il la dépasse de plus
    /// que l'erreur de lecture.
    /// </summary>
    private bool EcartePourHorsJeu(double pu, double pv, double ju, double jv, double limite) =>
        Lot24.HorsJeuDuComportement
            ? ju > limite + ErreurDeLectureDuPasseur(Distance(pu, pv, ju, jv), _horsJeuLecturePasseur)
            : ju > limite;
}
