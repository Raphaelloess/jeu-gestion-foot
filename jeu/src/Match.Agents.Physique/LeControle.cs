using Jeu.Match.Agents.Etat;
using Jeu.Match.Contrat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Physique;

/// <summary>
/// R59, « Le contrôle raté devient un geste » (tâche 2.2g, 2026-12-13). Le comportement réel reproduit : un receveur
/// perd parfois le ballon à son premier contact, environ 1 fois sur 100 à 200 sur une passe simple, 5 à 8 fois plus
/// sur un ballon haut (comptes Wyscout de recherche/statistiques/04-passes-controles-choix.md, niveau « probable ») ;
/// et un ballon mal contrôlé ne s'arrête pas, il file devant le joueur, ralenti et dévié (le « contrôle lourd »).
///
/// Ce fichier porte les deux calculs, sans tirage ni état : la chance de rater q, et la vitesse du ballon raté.
/// Quatre causes, toutes visibles à l'écran : la hauteur, la vitesse du ballon, la pression, le manque de
/// préparation. Les trois premières multiplient une base (les taux réels sont des rapports) ; la quatrième est une
/// seconde chance de rater, indépendante : sans le temps de réagir, le joueur ne fait pas de geste, le ballon le
/// frappe. Elle remplace l'ancien malus de 0,25 sur tout ballon venu d'un adversaire, qui punissait aussi le
/// défenseur posé sur la ligne de passe. Le contrôle ne passe plus par bornerP : son plafond de 0,95 imposait
/// 5 % de ratés au mieux. Toutes les valeurs viennent du fichier de réglage.
/// </summary>
public sealed partial class PhysiqueDuPas
{
    public const string CauseAucune = "aucune";
    public const string CauseHauteur = "hauteur";
    public const string CauseVitesse = "vitesse";
    public const string CausePression = "pression";
    public const string CauseSurprise = "surprise";

    /// <summary>
    /// Ce que R59 calcule pour une tentative : q (« Q »), sa part due au geste, la surprise S, les trois
    /// multiplicateurs H, V, P et la cause dominante écrite au journal.
    /// </summary>
    public readonly record struct ChanceDeRater(double Q, double QGeste, double Surprise, double H, double V, double P, string Cause)
    {
        /// <summary>Ballon à l'arrêt, ou prise du gardien provisoire : aucun tirage, « chance_rate » 0, cause « aucune ».</summary>
        public static readonly ChanceDeRater SansTirage = new(0.0, 0.0, 0.0, 1.0, 1.0, 1.0, CauseAucune);
    }

    private double _controleRateBase, _controleFacteurAerien, _controleHausseVitesse, _controleHaussePression;
    private double _controleRateSurpris, _controlePartTechnique, _controleVitesseGardee, _controleDeviation;

    /// <summary>
    /// Tests et situations de test seulement (S23 ; tests 4 et 6 sous R59) : le tirage U (de 0 à 1) et le tirage z
    /// (de −3 à +3) imposés au PREMIER contrôle avec tirage ; le flux « physique » n'est alors pas lu pour lui. Remis à
    /// vide dès qu'il a servi : les contrôles suivants tirent dans le flux. Un match ne le règle jamais.
    /// </summary>
    public (double U, double Z)? TiragesDuPremierControle { get; set; }

    /// <summary>Les huit valeurs de la tâche 2.2g, chacune avec sa plage (spécification, sous R59) : hors plage, le match est refusé avant de jouer.</summary>
    private void DemanderLesReglagesDuControle(LecteurDeReglages r)
    {
        _controleRateBase = DansLaPlage(r, "controle.rate_base", 0.0, 0.2, "une part de 0 à 0,2 : la chance de rater un contrôle facile");
        _controleFacteurAerien = DansLaPlage(r, "controle.facteur_aerien", 1.0, 20.0, "un nombre de 1 à 20 : par combien un ballon en l'air multiplie la chance de rater");
        _controleHausseVitesse = DansLaPlage(r, "controle.hausse_vitesse", 0.0, 1.0, "un nombre de 0 à 1 : ce que chaque m/s au-dessus de controle.vitesse_facile ajoute au multiplicateur de vitesse");
        _controleHaussePression = DansLaPlage(r, "controle.hausse_pression", 0.0, 10.0, "un nombre de 0 à 10 : ce que la pression maximale ajoute au multiplicateur de pression");
        _controleRateSurpris = DansLaPlage(r, "controle.rate_surpris", 0.0, 1.0, "une part de 0 à 1 : la chance de rater d'un joueur touché par le ballon au pas même de la frappe");
        _controlePartTechnique = DansLaPlage(r, "controle.part_technique", 0.0, 1.0, "une part de 0 à 1 : au-delà, un joueur à 100 de contrôle ne raterait jamais, ou aurait une chance négative");
        _controleVitesseGardee = DansLaPlage(r, "controle.vitesse_gardee", 0.0, 1.0, "une part de 0 à 1 : un ballon mal contrôlé ne repart pas plus vite qu'il n'est arrivé");
        _controleDeviation = DansLaPlage(r, "controle.deviation", 0.0, 30.0, "un nombre de degrés de 0 à 30 : au-delà, un ballon raté pourrait repartir en arrière");
    }

    private static double DansLaPlage(LecteurDeReglages r, string nom, double min, double max, string attendu)
    {
        double v = r.Demander(nom);
        if (!(v >= min && v <= max)) throw MauvaisReglage(nom, v, attendu);
        return v;
    }

    /// <summary>
    /// R59, cause 4 : la part de sa réaction (R57) qui n'est pas écoulée quand le ballon touche le joueur,
    /// « pasEcoules » pas après P0 (frappe, déviation, contrôle raté, contre) : max(0, N − e) / N, avec N son nombre
    /// de pas de réaction (7 à 50 d'anticipation). Zéro pour le partenaire visé de la frappe en cours : il attend le ballon.
    /// </summary>
    public double ManqueDePreparation(JoueurVu j, long pasEcoules, bool vise)
    {
        if (vise) return 0.0;
        long n = TempsDeReaction.EnPas(ReactionDe(j), DureeDuPas);
        if (n <= 0 || pasEcoules >= n) return 0.0;
        return (double)(n - (pasEcoules > 0 ? pasEcoules : 0)) / n;
    }

    /// <summary>
    /// R59, la formule. « vitesse » : horizontale, au point du contact, en m/s ; « hauteur » : celle du ballon au contact ;
    /// « pression » : R35, de 0 à 1 ; « manque » : de 0 à 1 ; « attributControle » : de 0 à 100.
    /// H = facteur_aerien si le ballon est plus haut que hauteur_rebond, sinon 1 ;
    /// V = 1 + hausse_vitesse × max(0, vitesse − vitesse_facile) ; P = 1 + hausse_pression × pression ;
    /// T = 1 + part_technique × (1 − 2 n(controle)) ;
    /// q_geste = min(1 − probabilite_min, rate_base × H × V × P × T) ;
    /// S = rate_surpris × manque × min(1, vitesse / vitesse_facile) ;
    /// q = min(1 − probabilite_min, 1 − (1 − q_geste) × (1 − S)). q n'a pas de plancher.
    /// Cause : « surprise » si S dépasse q_geste ; sinon le plus grand de H, V, P s'il dépasse 1 (à égalité : hauteur,
    /// puis vitesse, puis pression) ; sinon « aucune ».
    /// </summary>
    public ChanceDeRater ChanceDeRaterUnControle(double vitesse, double hauteur, double pression, double manque, double attributControle)
    {
        double plafond = 1.0 - _probabiliteMin;
        double h = hauteur > _controleHauteurRebond ? _controleFacteurAerien : 1.0;
        double v = 1.0 + _controleHausseVitesse * PlusGrand(0.0, vitesse - _controleVitesseFacile);
        double p = 1.0 + _controleHaussePression * pression;
        double t = 1.0 + _controlePartTechnique * (1.0 - 2.0 * attributControle / 100.0);
        double qGeste = PlusPetit(plafond, _controleRateBase * h * v * p * t);
        double s = _controleRateSurpris * manque * PlusPetit(1.0, vitesse / _controleVitesseFacile);
        double q = PlusPetit(plafond, 1.0 - (1.0 - qGeste) * (1.0 - s));
        string cause = CauseAucune;
        if (s > qGeste) cause = CauseSurprise;
        else if (h > 1.0 && h >= v && h >= p) cause = CauseHauteur;
        else if (v > 1.0 && v >= p) cause = CauseVitesse;
        else if (p > 1.0) cause = CausePression;
        return new ChanceDeRater(q, qGeste, s, h, v, p, cause);
    }

    /// <summary>
    /// R59, « Le raté physique » : la vitesse horizontale du ballon après un contrôle raté : celle du contact,
    /// multipliée par « controle.vitesse_gardee » et tournée de z × « controle.deviation » degrés (angle positif : sens
    /// inverse des aiguilles d'une montre, repère du terrain). Avec z coupé à ±3 et 30 degrés au plus, l'écart ne
    /// dépasse jamais 90 degrés : le ballon raté ne repart jamais en arrière.
    /// </summary>
    public (double Vx, double Vy) VitesseApresUnControleRate(double vx, double vy, double z)
    {
        double angle = z * _controleDeviation * DegresEnRadians;
        double cos = Maths.Cosinus(angle), sin = Maths.Sinus(angle);
        return (_controleVitesseGardee * (vx * cos - vy * sin), _controleVitesseGardee * (vx * sin + vy * cos));
    }

    // ------------------------------------------------------------------ le contrôle d'avant la tâche 2.2g (tests seulement)

    /// <summary>
    /// Les sept valeurs de réglage que la tâche 2.2g a retirées du fichier, et le plafond de bornerP. Elles ne vivent plus
    /// nulle part dans le jeu : seul un test de non-régression les donne, pour rejouer le contrôle d'avant.
    /// </summary>
    public sealed record ControleDAvant(double ReussiteBase, double PerteVitesse, double PertePression, double PerteInterception,
        double PerteRebond, double GainTechnique, double Rebond, double ProbabiliteMax);

    /// <summary>
    /// Tests seulement (tâche 2.2g, non-régression) : s'il est donné, le contrôle se joue comme avant la tâche 2.2g
    /// (réussite bornée à 0,95, malus de tout ballon venu d'un adversaire, ballon raté posé à l'arrêt à « rebond » mètres
    /// dans une direction au hasard, ligne « controle » sans les sept champs nouveaux). La spécification ne laisse aucun
    /// réglage redonner l'ancienne règle : ce moyen-ci vit hors du fichier de réglages, comme FiltreAvantLeReceveur. Le
    /// jeu ne le règle jamais.
    /// </summary>
    public ControleDAvant? ControleALAncienne { get; set; }

    /// <summary>R59 telle qu'écrite avant le 2026-12-13, gardée mot pour mot pour le seul test de non-régression.</summary>
    private void ToucherALAncienne(ControleDAvant avant, EtatDuMatch etat, PhotoDeLInstant photo, int rang, double vitesse, bool enMouvement, bool[] servis, Hasard physique, List<Evenement> evenements)
    {
        JoueurSurLeTerrain j = etat.Joueurs[rang];
        BallonSurLeTerrain b = etat.Ballon;
        Frappe? frappe = _frappe;
        if (frappe != null)
            foreach ((JoueurSurLeTerrain signale, double x, double y) in frappe.Signales)
                if (ReferenceEquals(signale, j))
                {
                    HorsJeu(etat, frappe, j, x, y, evenements);
                    return;
                }

        servis[rang] = true;
        j.DernierGeste = ListeDActions.Controler;
        bool adverse = enMouvement && _dernierToucheur != null && _dernierToucheur.Equipe != j.Equipe;
        bool reussi = true;
        if (!j.EstGardien)
        {
            double pression = Pression(j.Equipe, j.X, j.Y, i => (etat.Joueurs[i].Equipe, etat.Joueurs[i].EstGardien, etat.Joueurs[i].X, etat.Joueurs[i].Y), etat.Joueurs.Count);
            double p = Maths.Borner(
                avant.ReussiteBase
                - avant.PerteVitesse * PlusGrand(0.0, vitesse - _controleVitesseFacile)
                - avant.PertePression * pression
                - (adverse ? avant.PerteInterception : 0.0)
                - (b.Hauteur > _controleHauteurRebond ? avant.PerteRebond : 0.0)
                + avant.GainTechnique * (photo.Joueurs[rang].Attribut("controle") / 100.0 - 0.5),
                _probabiliteMin, avant.ProbabiliteMax);
            reussi = physique.Unite() < p;
        }

        evenements.Add(new Evenement
        {
            Pas = etat.Pas,
            Genre = "controle",
            Joueur = j.Numero,
            Equipe = j.Equipe,
            Position = Geometrie.EnCentimetres(j.X, j.Y),
            Issue = reussi ? "reussi" : "rate",
            ChampsPropres = new[]
            {
                new Champ("nature", Valeur.De(!enMouvement || _dernierToucheur == null ? "ballon_libre" : adverse ? "interception" : "reception")),
            },
        });

        bool passeAdverse = frappe != null && frappe.Passeur.Equipe != j.Equipe;
        if (frappe != null)
        {
            evenements.Add(LigneDeLaFrappe(etat, frappe, passeAdverse ? (reussi ? "interceptee" : "contree") : "recue", b.X, b.Y, j));
            _frappe = null;
        }

        _dernierToucheur = j;
        _contactDuDernierToucheur = reussi ? CompteursDuLot15.ContactAutre : CompteursDuLot15.ContactControleRate;
        _pasDuDernierContact = etat.Pas;
        if (reussi)
        {
            Obtenir(etat, j, j.EstGardien ? "gardien" : passeAdverse ? "interception" : "ballon_libre", evenements);
            return;
        }

        _controlesRates[rang] = etat.Pas;
        _pasDeLaTrajectoire = etat.Pas;
        double angle = physique.Unite() * Maths.DeuxPi;
        double x1 = j.X + avant.Rebond * Maths.Cosinus(angle), y1 = j.Y + avant.Rebond * Maths.Sinus(angle);
        b.X = x1;
        b.Y = y1;
        b.Hauteur = 0.0;
        b.Vx = 0.0;
        b.Vy = 0.0;
        b.Vz = 0.0;
        if (ChercherLaSortie(etat.Longueur, etat.Largeur, j.X, j.Y, x1, y1) is (string ligne, double sx, double sy, _))
            Sortir(etat, ligne, sx, sy, 0.0, evenements);
    }
}
