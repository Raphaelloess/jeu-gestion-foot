using Jeu.Match.Agents.Etat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// LOT 21, « le jeu sur les ailes » (R222, 2026-12-25 ; consigne du CTO, pas encore de fichier dans specs/). Éteinte dans le
/// jeu (<see cref="InterrupteursDuLot21"/>) : le moteur redonne alors ses empreintes d'avant, au bit près.
///
/// LE COMPORTEMENT REPRODUIT : serré de près, ou devant un bloc regroupé dans l'axe, le porteur écarte le jeu : il sert le
/// partenaire démarqué dans un couloir (l'ailier sur son côté, le latéral qui déborde), au sol ou par-dessus. Dans le vrai
/// football, 54 % des actions du dernier tiers et 46 % de celles du milieu de terrain se jouent sur l'aile
/// (recherche/statistiques/09-wyscout-ouvert-repartition-par-zone.md), et une équipe entre dans le dernier tiers par les
/// couloirs 63 à 75 fois sur 100 (recherche/statistiques/06-jeu-par-les-cotes.md, fait 3).
///
/// LE CONSTAT (mesure du 2026-12-25, graine 1, configuration « candidate-plus », notes du porteur et journal ; le
/// programme est specs/moteur-de-match/calculs/jeu_sur_les_ailes.py) : dans la moitié adverse, le porteur a presque
/// toujours un partenaire dans un couloir (2 128 décisions sur 2 243), libre quatre fois sur cinq (aucun adversaire à
/// moins de 5 m), à 24 m de lui en médiane, sans adversaire sur la ligne de passe ; il lui donne le ballon 7 fois sur
/// 4 466 occasions. Deux causes :
/// (a) il ne le voit pas : R33 ne lui montre que ses six partenaires les plus proches, et le joueur large est par
///     construction l'un des plus loin (aucune passe notée vers lui dans 42 % des occasions) ;
/// (b) quand il le voit, la passe vaut moins que garder le ballon : elle est longue (réussite crue 0,67 à 0,75, contre 1
///     pour une conduite ou une attente), et le couloir ne vaut pas plus que l'axe (Q 0,023 contre 0,025 au milieu, 0,033
///     contre 0,040 dans le dernier tiers). Sa note est à moins de 0,002 de la meilleure 25 fois sur 2 578.
/// Ni la liberté du joueur large, ni la distance, ni la ligne de passe ne sont en cause.
///
/// LA RÈGLE, pour le porteur, dans le jeu (jamais sur une remise en jeu) :
/// 1. LARGE ET LIBRE : un joueur de champ dont la place est à « centre.largeur_min » ou plus de l'axe (le couloir d'où
///    l'on centre, R43), sans adversaire de champ à moins de « ailes.liberte_min » de lui.
/// 2. IL EST VU : le porteur voit, en plus des partenaires de R33, tout partenaire large et libre à portée de sa vue
///    (la portée de R33, qui grandit avec « vision » ; le nombre de R33 ne le limite pas).
/// 3. IL EST SERVI : pour un porteur qui n'est pas lui-même dans un couloir, la passe (au sol et lobée) vers un
///    partenaire large et libre reçoit une préférence, ajoutée à sa note comme celles de R39 :
///    p × « ailes.preference » × B × le BESOIN d'écarter. p : la réussite crue de cette passe (une passe risquée est
///    peu préférée) ; B : la valeur du lieu DU PORTEUR (la carte de fond avec R140, la valeur de R34 sans). Écarter garde
///    ainsi, à la mesure de « ailes.preference », ce que valait l'attaque là où elle était : la préférence pèse autant
///    devant la surface qu'au milieu de terrain.
/// 4. LE BESOIN D'ÉCARTER, de 0 à 1 : le plus grand de la pression sur le porteur (R35) et du bloc dans l'axe (le nombre
///    d'adversaires de champ placés entre le ballon et leur but, dans le tiers axial de la largeur, divisé par
///    « ailes.bloc_plein », plafonné à 1). Sans adversaire devant lui dans l'axe ni pression, le porteur n'écarte pas.
///
/// CE QUE LA RÈGLE NE CHANGE PAS : la réussite crue de la passe, la valeur des lieux, les autres options, l'attente du
/// démarquage (R144 : N* ne lit pas la préférence, sinon attendre vaudrait autant que donner) ni la suite de R164.
/// MÉMOIRE : aucune. LE HASARD : aucun tirage nouveau (R48 tire deux nombres par option notée ; un partenaire vu de plus
/// fait une ou deux options de plus). CE QUE LA RÈGLE NE LIT PAS : aucun réglage tactique, aucun attribut autre que
/// « vision » (par la portée de R33).
///
/// TROIS ÉCRITURES ESSAYÉES ET ABANDONNÉES (2026-12-25, graines 1 et 2 ; jeu/LISEZMOI.md, « Le lot 21 ») : la
/// préférence donnée aussi au porteur placé dans un couloir (46 % des passes vont alors d'un joueur de couloir à un autre
/// du même côté, en va-et-vient) ; une préférence fixe, sans p ni B (elle pèse trois fois plus au milieu que devant la
/// surface : 59 % des actions du milieu sur l'aile, 27 % dans le dernier tiers) ; « ailes.bloc_plein » à 4 (devant la
/// surface, il ne reste que deux ou trois défenseurs entre le ballon et le but : le besoin y tombait à 0,5).
///
/// LECTURES À VALIDER PAR RAPHAËL (la consigne ne les tranche pas) :
/// - « large » se lit sur le seuil du centre (« centre.largeur_min », 20 m de l'axe) : pas de réglage de plus ;
/// - « libre » : aucun adversaire de champ à moins de « ailes.liberte_min » de sa place du pas (pas du point visé) ;
/// - le bloc compte les adversaires de champ plus près de leur but que le ballon, dans le tiers axial (le M de R218) ;
/// - la préférence est la même au sol et lobée : la meilleure des deux notes l'emporte comme avant ;
/// - le porteur placé dans un couloir n'a pas de préférence (il n'« écarte » pas), mais il voit les partenaires larges
///   et libres ;
/// - le gardien qui a le ballon en jeu suit la règle (il relance sur son latéral libre) ; une remise en jeu, non.
/// </summary>
public sealed partial class DecisionDesJoueurs
{
    /// <summary>L'interrupteur du lot 21 (R222), tel que le moteur le règle. Éteint dans le jeu.</summary>
    public InterrupteursDuLot21 Lot21 { get; init; } = InterrupteursDuLot21.Eteints;

    // R222 : les trois valeurs de donnees/reglages/agents.json, demandées règle allumée ou non.
    private double _ailesLiberteMin, _ailesBlocPlein, _ailesPreference;

    private void DemanderLesReglagesDuJeuSurLesAiles(LecteurDeReglages reglages)
    {
        _ailesLiberteMin = reglages.Demander("ailes.liberte_min");
        if (!(_ailesLiberteMin >= 0.0))
            throw LecteurDeReglages.MauvaisReglage("ailes.liberte_min", "une distance en mètres, positive ou nulle : celle sans adversaire autour d'un partenaire large pour qu'il soit libre (R222)");
        _ailesBlocPlein = reglages.Demander("ailes.bloc_plein");
        if (!(_ailesBlocPlein > 0.0))
            throw LecteurDeReglages.MauvaisReglage("ailes.bloc_plein", "un nombre d'adversaires plus grand que 0 : celui du bloc dans l'axe à partir duquel le besoin d'écarter est entier (R222)");
        _ailesPreference = reglages.Demander("ailes.preference");
        if (!(_ailesPreference >= 0.0))
            throw LecteurDeReglages.MauvaisReglage("ailes.preference", "une part positive ou nulle de la valeur du meilleur lieu : la préférence donnée à la passe vers un partenaire large et libre (R222)");
    }

    /// <summary>R222 joue pour cette scène : allumée, et le ballon est en jeu (jamais sur une remise).</summary>
    private bool JeuSurLesAilesLu(Scene s) => Lot21.JeuSurLesAiles && s.Remise == null;

    /// <summary>
    /// R222, 1 : la place (u ; v), repère de l'équipe, est large (à « largeurMin » ou plus de l'axe) et libre (aucun
    /// adversaire de champ à moins de « liberteMin » ; à cette distance juste, il est libre).
    /// </summary>
    public static bool LargeEtLibre(double u, double v, double largeurMin, double liberteMin, IReadOnlyList<(double U, double V, bool Gardien)> adversaires)
    {
        if (Maths.Absolu(v) < largeurMin) return false;
        foreach ((double au, double av, bool gardien) in adversaires)
            if (!gardien && Distance(au, av, u, v) < liberteMin) return false;
        return true;
    }

    private bool EstLargeEtLibre(Scene s, double u, double v) => LargeEtLibre(u, v, _p.CentreLargeurMin, _ailesLiberteMin, s.Adversaires);

    /// <summary>
    /// R222, 4 : le besoin d'écarter, de 0 à 1. « pression » : R35, sur le porteur. Le bloc : les adversaires de champ
    /// entre le ballon et leur but (u ≥ celui du porteur) dans le tiers axial (|v| ≤ largeur / 6), divisés par « blocPlein »,
    /// plafonné à 1. Le plus grand des deux.
    /// </summary>
    public static double BesoinDEcarter(double pu, double pression, double largeur, double blocPlein, IReadOnlyList<(double U, double V, bool Gardien)> adversaires)
    {
        int dansLAxe = 0;
        double tiers = largeur / 6.0;
        foreach ((double au, double av, bool gardien) in adversaires)
            if (!gardien && au >= pu && Maths.Absolu(av) <= tiers) dansLAxe++;
        double bloc = Borner01(dansLAxe / blocPlein);
        return pression > bloc ? pression : bloc;
    }

    /// <summary>
    /// R222, 3 et 4 : ce que le lieu d'un partenaire large et libre vaut de plus pour le porteur de cette scène :
    /// « ailes.preference » × la valeur du lieu du porteur (la carte de fond avec R140, la valeur de R34 sans) × le besoin
    /// d'écarter. 0 : règle éteinte, remise en jeu, ou porteur lui-même dans un couloir. Elle ne dépend pas du partenaire :
    /// <see cref="PreferenceDuJeuSurLesAiles"/> dit lesquels la reçoivent, et la multiplie par la réussite de la passe.
    /// </summary>
    private double PreferenceDEcarter(Scene s, bool enBut)
    {
        if (!JeuSurLesAilesLu(s) || Maths.Absolu(s.V) >= _p.CentreLargeurMin) return 0.0;
        double ici = enBut ? CarteDeFond(Distance(s.U, s.V, _longueur, 0.0)) : ValeurDuLieu(s.U, s.V);
        return _ailesPreference * ici * BesoinDEcarter(s.U, s.Pression, _largeur, _ailesBlocPlein, s.Adversaires);
    }

    /// <summary>R222, 3 : p × « preference » si le partenaire en (ju ; jv) est de champ, large et libre ; 0 sinon. « p » : la réussite crue de la passe.</summary>
    private double PreferenceDuJeuSurLesAiles(Scene s, JoueurVu j, double ju, double jv, double p, double preference) =>
        preference > 0.0 && !j.EstGardien && EstLargeEtLibre(s, ju, jv) ? p * preference : 0.0;

    /// <summary>
    /// R222, 2 : ajoute aux partenaires vus (R33) ceux qui sont de champ, larges et libres, à moins de « portee » du
    /// porteur. Rien, règle éteinte ou remise en jeu.
    /// </summary>
    private void VoirLesPartenairesLargesEtLibres(Scene s, double portee, List<(JoueurVu Joueur, double U, double V)> vus)
    {
        if (!JeuSurLesAilesLu(s)) return;
        foreach ((JoueurVu j, double ju, double jv) in s.Partenaires)
        {
            if (j.EstGardien || !(Distance(ju, jv, s.U, s.V) < portee) || !EstLargeEtLibre(s, ju, jv)) continue;
            bool dejaVu = false;
            foreach ((JoueurVu autre, _, _) in vus)
                if (autre.Numero == j.Numero) { dejaVu = true; break; }
            if (!dejaVu) vus.Add((j, ju, jv));
        }
    }
}
