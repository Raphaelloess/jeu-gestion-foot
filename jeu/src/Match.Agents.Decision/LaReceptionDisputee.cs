using Jeu.Match.Agents.Etat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// R174, « recevoir n'est pas garder » (lot « jeu ouvert » du 2026-12-22 ; spécification
/// specs/moteur-de-match/11-lot-jeu-ouvert.md, section 3). ÉTEINTE DANS LE JEU ; sans effet sans R141 (la valeur lit la
/// défense) ni le duel prévu « comme le moteur » (DP1 à DP5).
///
/// COMPORTEMENT RÉEL REPRODUIT : un receveur serré par un défenseur ne garde pas le ballon comme un joueur libre ; le
/// passeur le sait et sert le partenaire qui pourra jouer (spécification, section 2). Avant le lot, un lieu valait pareil
/// que le receveur y soit seul ou collé par un adversaire prêt à tacler : la passe vers l'attaquant marqué gagnait.
///
/// LA RÈGLE. Partout où une valeur est lue pour un joueur J qui REÇOIT le ballon en un lieu L au temps t (passe au sol,
/// passe lobée, chaque passe de la suite S_k, la passe attendue N* de R144, la remise du centre) :
/// 1. le duel d'accueil : le duel prévu « comme le moteur », déroulé depuis la photo projetée Σ du moment du contrôle
///    (t − « controle.delai » × 0,1 s), J posé en L à vitesse nulle, tenant le ballon, qui attend ; D est le presseur que
///    Π donne à ce lieu, à sa place de Σ, avec l'option « cadrer » ; pas de presseur : aucune perte ;
/// 2. g0 = 1 − perte si le tacle prévu tombe dans les « controle.delai » premiers pas, sinon 1 ; g1 = 1 − perte s'il tombe
///    dans les « controle.delai » + « decision.periode » premiers pas, sinon 1 ; g1 ≤ g0 ≤ 1 ;
/// 3. net(X ; g) = g × X − (1 − g) × Qadv(L) ; V_0 = max(net(Qtir ; g0) ; net(Qcourse ; g0) ; net(B(L) ; g1)) (ValeurDuJeu.cs,
///    LaValeurLue) ; V_k = max(V_0 ; net(S_k ; g0)) (ValeurDeLaPossession.cs, ValeurAvecSuite) ;
/// 4. la valeur peut être négative ; le porteur qui garde déjà le ballon ne lit pas R174 (R166 et R167 le font) ; le
///    gardien receveur n'a pas de duel d'accueil (R80 ne le tacle pas).
/// SANS SOURCE : J11-1 (un seul adversaire dispute la réception ; receveur à l'arrêt, tourné vers le but).
/// Aucun tirage, aucun état écrit, aucun réglage nouveau.
/// </summary>
public sealed partial class DecisionDesJoueurs
{
    /// <summary>Tests (R174) : les duels d'accueil du dernier calcul demandé, quand la liste est posée : receveur, lieu (repère de l'équipe), temps, g0, g1, pas du tacle prévu.</summary>
    public List<(int Receveur, double U, double V, double T, double G0, double G1, int? TacleAuPas)>? DuelsDAccueilLus { get; set; }

    /// <summary>
    /// R174, 1 et 2 : (g0 ; g1) du receveur « jb » posé en (pu ; pv) au temps t (le temps de sa première décision : le
    /// contrôle est fini), face au presseur de Π de rang « presseur » (−1 : personne).
    /// Réduction exacte (la même borne que C4) : si le presseur ne peut pas être à « tacle.distance » du lieu avant le
    /// dernier test (il ne parcourt pas plus, en un temps τ, que τ × la plus grande de sa vitesse de la photo et de sa
    /// vitesse maximale), rien n'est déroulé : (1 ; 1).
    /// </summary>
    private (double G0, double G1) DuelDAccueil(Scene s, Projection pr, double pu, double pv, double t, JoueurVu jb, JoueurVu? exclu,
        int presseur, double reaction, bool avecSaVitesse)
    {
        if (presseur < 0) return (1.0, 1.0);
        CompteursDuJeuOuvert c = CompteursDuJeuOuvert;
        int delai = (int)_p.ControleDelai, pas = delai + (int)_p.Periode;
        double tc = t - delai * DureeDuPas;
        if (tc < 0.0) tc = 0.0;
        AdversaireProjete a = pr.Adversaires[presseur];
        if (!SansReductionsDeLaPossession && DuelsDAccueilLus == null)
        {
            double vmax = _modeleDuTir.VitesseMaximale(a.Joueur);
            double vite = PlusGrandeVitesse(a.Joueur, vmax > a.VitesseMax ? vmax : a.VitesseMax);
            double atteint = vite * (tc + DureeDuPas * (pas - 1)) * (1.0 + 1e-9) + 1e-9;
            if (Distance(a.U, a.V, pu, pv) - atteint > _duels.TacleDistance) return (1.0, 1.0);
        }
        c.AccueilsCalcules++;
        c.AccueilsAvecPresseur++;
        // Σ au moment du contrôle : J posé en L, le presseur avancé vers le point de cadrage, les autres où Π les met.
        PhotoDeLInstant sigma = Projeter(s, pr, pu, pv, tc, jb, exclu, presseur, reaction, avecSaVitesse, out JoueurVu pose);
        int? couvreur = _couvreurDePi;
        double? recul = _reculDePi;
        // J tient le ballon en L ; aucune remise à jouer (le coup suivant est du jeu courant).
        sigma = sigma with
        {
            RemiseAJouer = null,
            Ballon = sigma.Ballon with { Etat = BallonSurLeTerrain.Tenu, EquipeDuPorteur = pose.Equipe, NumeroDuPorteur = pose.Numero, X = pose.X, Y = pose.Y, Hauteur = 0.0, Vx = 0.0, Vy = 0.0, Vz = 0.0 },
        };
        int rangDansLaPhoto = -1;
        JoueurVu? d = null;
        for (int i = 0; i < sigma.Joueurs.Count; i++)
            if (sigma.Joueurs[i].Equipe == a.Joueur.Equipe && sigma.Joueurs[i].Numero == a.Joueur.Numero) { rangDansLaPhoto = i; d = sigma.Joueurs[i]; break; }
        (double, double) rien = (1.0, 1.0);
        if (d == null || d.EstGardien || EstElimine(d, sigma.Pas + 1))
        {
            DuelsDAccueilLus?.Add((jb.Numero, pu, pv, t, 1.0, 1.0, null));
            return rien;
        }
        Scene vue = Regarder(sigma, pose);
        vue.DefenseurDuDuelCherche = true;
        vue.DefenseurDuDuel = new DefenseurDuDuel
        {
            Joueur = d,
            Designation = new DesignationVue(sigma.Pas + 1, pose.Numero, d.Numero, DesignationDuDefenseur.Cadrage, null),
            RangDansLaPhoto = rangDansLaPhoto,
            RangDansLaProjection = presseur,
        };
        DuelPrevu duel = PrevoirCommeLeMoteur(vue, false, pose.X, pose.Y, out _, pas);
        _couvreurDePi = couvreur;
        _reculDePi = recul;
        double g0 = 1.0, g1 = 1.0;
        if (duel.TacleAuPas is int j && duel.Perte > 0.0)
        {
            g1 = 1.0 - duel.Perte;
            if (j <= delai) g0 = g1;
            c.AccueilsAvecTaclePrevu++;
            if (j <= delai) c.AccueilsAvecTacleAuControle++;
        }
        DuelsDAccueilLus?.Add((jb.Numero, pu, pv, t, g0, g1, duel.TacleAuPas));
        return (g0, g1);
    }

    /// <summary>
    /// R174, réductions exactes : la valeur X sous laquelle net(X ; g0) ne peut pas dépasser « acquis » : (acquis + (1 − g0) ×
    /// Qadv) / g0, prise un milliardième plus bas (l'arrondi ne fait jamais sauter à tort). g0 nul : aucune valeur ne compte
    /// plus qu'une autre, on ne saute rien (l'infini négatif).
    /// </summary>
    private static double SeuilAvantLeDuelDAccueil(double acquis, double g0, double perteAuLieu)
    {
        if (double.IsNegativeInfinity(acquis) || !(g0 > 0.0)) return double.NegativeInfinity;
        double exact = (acquis + (1.0 - g0) * perteAuLieu) / g0;
        return exact - Maths.Absolu(exact) * 1e-9 - 1e-12;
    }
}
