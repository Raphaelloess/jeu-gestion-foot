using Jeu.Match.Agents.Etat;
using Jeu.Match.Contrat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Physique;

/// <summary>
/// Tâche 2.4, première moitié : le jeu de tête. R85 (duel aérien), R86 (la tête remise au sol), R108 (aller à la rencontre
/// d'un ballon aérien disputé : le point de tête), R109 (tête sans duel), R110 (dégager ou remettre), R111 (le dégagement
/// de la tête : haut, large, loin). R112 (couvrir celui qui va au duel) est une règle de la Décision, codée par
/// tech-moteur-ia : la Physique ne fait qu'écrire dans l'état le « ballon disputé » qu'elle lira (EtatDuMatch.BallonDispute).
///
/// Où cela se joue dans le pas (R1). R108 : dans la course au ballon (CourseAuBallon.cs, ballon en l'air), sur l'état du pas.
/// R85, R109 à R111 : à l'opération 6, le long du chemin du ballon (LeBallonJoue.cs, JouerLeBallonLibre) : le premier
/// contact rencontré a lieu, qu'il soit de la tête, du pied, du gardien provisoire, ou une sortie.
///
/// La hauteur de tête. Dans le jeu, tout joueur de champ joue de la tête un ballon qui descend entre « ballon.hauteur_pied »
/// (exclue) et « ballon.hauteur_tete » (comprise) : la même fenêtre pour tous. Chantier 5, R170 (éteinte dans le jeu ;
/// ContactsEtDuels.cs) : LA FENÊTRE EST CELLE DU JOUEUR. Son plafond est H_J, le plus petit de « ballon.hauteur_tete » et de
/// sa portée de R85 (taille, détente, timing : <see cref="PlafondDeTete"/>). Le point de tête de R108 se cherche sous H_J ;
/// à l'opération 6, un joueur ne compte en un point que s'il est dans le rayon ET si le ballon y est dans sa fenêtre : le
/// grand touche le ballon plus haut, donc plus tôt ; un joueur dont la portée ne dépasse pas « ballon.hauteur_pied » ne joue
/// jamais de la tête. La chance du duel (R85) et les champs de la ligne « tete » ne changent pas.
///
/// La faute aérienne. Dans le jeu, un duel aérien ne finit jamais en faute. Chantier 5, R173 (éteinte dans le jeu) : après
/// le contrôle du hors-jeu et le tirage du gagnant, l'arbitre tire (flux « arbitre ») ; sous borner(faute.base ; faute.min ;
/// faute.max), le PERDANT du duel est fautif et le gagnant victime : lignes « duel », la frappe en cours s'il y en a une
/// (« recue » si la victime est un partenaire du frappeur, « contree » sinon), « faute », « ballon_mort » ; coup franc à
/// l'équipe de la victime au point au sol du contact, ramené sur la limite si c'est la surface du fautif (pas de penalty).
/// Il n'y a alors PAS de tête : ni tirage z, ni ligne « tete », ni remise, ni dégagement ; les deux joueurs sont « servis ».
///
/// Hasard, seulement si la tête a lieu : U du duel (flux « physique », R85, s'il y a duel) ; R173 allumée, U de la faute
/// (flux « arbitre », s'il y a duel) ; puis, sans faute, z (flux « physique » : direction, R86 ou R111).
///
/// POUR LES ÉTEINDRE (tests et variantes de situation seulement ; aucune valeur du fichier de réglages ne les éteint) :
/// <see cref="DuelAerien"/> (R85), <see cref="PointDeTete"/> (R108), <see cref="TeteSansDuel"/> (R109),
/// <see cref="DegagementDeLaTete"/> (R110 et R111 : R111 est le geste que R110 choisit, elles n'ont pas de sens l'une sans
/// l'autre). R86 n'a pas d'interrupteur propre : c'est la tête de toute tête hors de la zone de danger, elle ne joue que si
/// R85 ou R109 joue. Tous éteints : le moteur d'avant la tâche, à l'empreinte près (aucune tête, aucun tirage de plus).
/// POUR ALLUMER R170 et R173 (test, option --avec-contacts-et-duels, situation) : <see cref="ContactsEtDuels"/>.
/// LOT « JEU OUVERT » (2026-12-22) : la portée de tête et la chance du duel aérien (R85) sont calculées par
/// <see cref="ChanceDuDuelAerien"/> (Match.Agents.Etat), un seul exemplaire que la Décision lit aussi pour la chance du
/// premier contact d'un centre (R177) : mêmes formules, mêmes réglages, mêmes nombres au bit près. La tête au but (R178)
/// n'est pas codée : elle attend la réponse de la Recherche.
///
/// Lot 15 (2026-12-23) : R206, qui est R178 (interrupteur « tete_au_but », éteint par défaut) : hors de la zone de
/// dégagement, une tête dont la chance de but dépasse celle du partenaire que la remise viserait part au but (Lot15.cs,
/// « TirerDeLaTeteSIlLeFaut »). Sinon la remise et le dégagement d'avant, inchangés.
/// </summary>
public sealed partial class PhysiqueDuPas
{
    /// <summary>R85 (tests seulement) : faux, pas de duel aérien ; un ballon à hauteur de tête descend jusqu'aux pieds.</summary>
    public bool DuelAerien { get; set; } = true;

    /// <summary>R108 (tests seulement) : faux, les joueurs envoyés à un ballon disputé vont au point de chute, choisis par R57 seule.</summary>
    public bool PointDeTete { get; set; } = true;

    /// <summary>R109 (tests seulement) : faux, un joueur seul sous un ballon disputé ne le joue pas de la tête.</summary>
    public bool TeteSansDuel { get; set; } = true;

    /// <summary>R110 et R111 (tests seulement) : faux, toute tête est une remise (R86), même devant son but.</summary>
    public bool DegagementDeLaTete { get; set; } = true;

    public const string GenreTete = "tete";
    public const string TeteDegagement = "degagement";
    public const string TeteRemise = "remise";

    private double _duelRayon, _duelBase, _duelDetente, _duelTiming, _duelPente, _vitesseTete, _porteeTete, _teteErreurAngle;
    private double _distanceDegagement, _distanceDanger, _probabiliteMaxTete;

    /// <summary>
    /// Les valeurs que la Physique demande pour le jeu de tête, dans l'ordre où elle les demande (après celles des duels au
    /// sol). « axe.distance_danger » : la zone de danger de R97, que R110 reprend (la Décision la lit aussi). Une propriété,
    /// pour la même raison que ReglagesDesDuels. « bornes.probabilite_max » est redemandée (bornerP de R85) mais déjà comptée.
    /// </summary>
    internal static IReadOnlyList<string> ReglagesDuJeuDeTete => new[]
    {
        "duel_aerien.rayon", "duel_aerien.base", "duel_aerien.detente", "duel_aerien.timing", "duel_aerien.pente",
        "duel_aerien.vitesse_tete", "duel_aerien.portee_tete", "duel_aerien.erreur_angle", "duel_aerien.distance_degagement",
        "axe.distance_danger",
    };

    private void DemanderLesReglagesDuJeuDeTete(LecteurDeReglages r)
    {
        _duelRayon = PositifOuNul(r, "duel_aerien.rayon");
        _duelBase = r.Demander("duel_aerien.base");
        _duelDetente = r.Demander("duel_aerien.detente");
        _duelTiming = r.Demander("duel_aerien.timing");
        _duelPente = r.Demander("duel_aerien.pente");
        foreach ((string nom, double v) in new[] { ("duel_aerien.base", _duelBase), ("duel_aerien.detente", _duelDetente), ("duel_aerien.timing", _duelTiming), ("duel_aerien.pente", _duelPente) })
            if (!double.IsFinite(v)) throw MauvaisReglage(nom, v, "un nombre (R85)");
        _vitesseTete = Positif(r, "duel_aerien.vitesse_tete", "la durée du vol d'un dégagement de la tête est sa longueur divisée par cette vitesse (R111)");
        _porteeTete = PositifOuNul(r, "duel_aerien.portee_tete");
        _teteErreurAngle = PositifOuNul(r, "duel_aerien.erreur_angle");
        _distanceDegagement = Positif(r, "duel_aerien.distance_degagement", "c'est la longueur visée d'un dégagement de la tête (R111)");
        _distanceDanger = PositifOuNul(r, "axe.distance_danger");
        _probabiliteMaxTete = r.Demander("bornes.probabilite_max");
        // Lot « jeu ouvert » (R177) : la chance du duel aérien est rangée dans l'état commun, un seul exemplaire, que la Décision lit aussi.
        _chanceDuDuelAerien = new ChanceDuDuelAerien(r);
    }

    /// <summary>R85 : la chance du duel aérien, l'exemplaire unique de l'état commun (les mêmes opérations qu'avant, au bit près).</summary>
    private ChanceDuDuelAerien _chanceDuDuelAerien = null!;

    // ------------------------------------------------------------------ R108 : le point de tête

    /// <summary>Un point de la trajectoire prévue d'un ballon en l'air, à la fin du pas « K » compté depuis l'état du pas.</summary>
    internal readonly record struct PointPrevu(long K, double X, double Y, double Hauteur, double Vz);

    /// <summary>
    /// R108, « découpe » : la trajectoire prévue du ballon en l'air, pas par pas (les Q_k de R57), jusqu'à sa prochaine
    /// retombée ou sa sortie du terrain (exclues) : au-delà, ce n'est plus le même vol. Le même calcul que le ballon joué.
    /// </summary>
    internal List<PointPrevu> VolPrevu(EtatDuMatch etat, Vol ballon)
    {
        var points = new List<PointPrevu>();
        Vol v = ballon;
        for (int k = 1; k <= PasPrevusMax; k++)
        {
            Vol suivant = Avancer(v, DureeDuPas, null);
            if (suivant.Retombees != ballon.Retombees || !suivant.EnLAir) break;
            if (ChercherLaSortie(etat.Longueur, etat.Largeur, v.X, v.Y, suivant.X, suivant.Y) != null) break;
            points.Add(new PointPrevu(k, suivant.X, suivant.Y, suivant.Hauteur, suivant.Vz));
            v = suivant;
        }
        return points;
    }

    /// <summary>
    /// R108, « point de tête » : dans la descente seulement, le premier point de la découpe où le ballon est à hauteur de
    /// tête (au-dessus de « ballon.hauteur_pied », au plus « plafond ») et où le temps d'accès du joueur (formule
    /// de R57, réaction comprise, « acces ») est au plus le temps que le ballon met à y arriver (k pas), à un milliardième
    /// près. Rien s'il n'en a aucun. Le vol prévu ne quitte pas le terrain (VolPrevu).
    /// « plafond » : « ballon.hauteur_tete » dans le jeu ; R170 allumée, la hauteur de tête du joueur (PlafondDeTete).
    /// </summary>
    internal PointPrevu? PointDeTeteDe(IReadOnlyList<PointPrevu> vol, Func<double, double, double> acces) => PointDeTeteDe(vol, acces, _hauteurTete);

    internal PointPrevu? PointDeTeteDe(IReadOnlyList<PointPrevu> vol, Func<double, double, double> acces, double plafond)
    {
        foreach (PointPrevu q in vol)
        {
            if (!(q.Vz < 0.0) || !(q.Hauteur > _hauteurPied) || !(q.Hauteur <= plafond)) continue;
            if (acces(q.X, q.Y) <= q.K * DureeDuPas + MargeDeCalcul) return q;
        }
        return null;
    }

    // ------------------------------------------------------------------ R85, R109 : le contact de la tête

    /// <summary>
    /// Ce que l'opération 6 retient d'une tête le long d'un tronçon : la part du tronçon où elle a lieu, et soit les deux
    /// joueurs d'un duel aérien (R85 : le plus proche de chaque équipe, rangs dans l'état), soit le joueur seul (R109).
    /// </summary>
    private sealed record ContactDeTete(double Part, int RangDeA, int RangDeB, int RangSeul)
    {
        public bool Duel => RangSeul < 0;
    }

    /// <summary>
    /// R85 et R109 : la fenêtre du tronçon (en parts, de 0 à 1) où le ballon descend et est à hauteur de tête : au plus
    /// « plafond » et strictement au-dessus de « ballon.hauteur_pied ». Rien si elle est vide. La fin est exclue
    /// (le ballon y est à hauteur du pied). Un tronçon au sol n'en a pas.
    /// « plafond » : « ballon.hauteur_tete » dans le jeu ; R170 allumée, la hauteur de tête d'un joueur (PlafondDeTete).
    /// </summary>
    private (double Debut, double Fin)? FenetreDeTete(Troncon t, double plafond)
    {
        if (!t.EnLAir || !(t.Duree > 0.0)) return null;
        double g = _gravite;
        // Sous la hauteur du pied pendant tout le vol, ou déjà en dessous en descendant : pas de fenêtre.
        double sousLePied = t.Vz0 * t.Vz0 + 2.0 * g * (t.H0 - _hauteurPied);
        if (sousLePied < 0.0) return null;
        double finPied = (t.Vz0 + Maths.Racine(sousLePied)) / g;
        double debut = PlusGrand(0.0, t.Vz0 / g);
        double sousLaTete = t.Vz0 * t.Vz0 + 2.0 * g * (t.H0 - plafond);
        // Le sommet dépasse la hauteur de tête : la fenêtre commence quand il y redescend.
        if (sousLaTete > 0.0 && t.H0 + t.Vz0 * t.Vz0 / (2.0 * g) > plafond) debut = PlusGrand(debut, (t.Vz0 + Maths.Racine(sousLaTete)) / g);
        double fin = PlusPetit(t.Duree, finPied);
        if (!(debut < fin)) return null;
        return (debut / t.Duree, fin / t.Duree);
    }

    /// <summary>Les parts du tronçon (de 0 à 1) où le ballon, au sol, est à « rayon » ou moins du point ; rien s'il n'y passe pas.</summary>
    private static (double Entree, double Sortie)? DansLeRayon(Troncon t, double px, double py, double rayon)
    {
        double dx = t.X1 - t.X0, dy = t.Y1 - t.Y0;
        double fx = t.X0 - px, fy = t.Y0 - py;
        double a = dx * dx + dy * dy;
        double c = fx * fx + fy * fy - rayon * rayon;
        if (a == 0.0) return c > 0.0 ? null : (0.0, 1.0);
        double demiB = fx * dx + fy * dy;
        double discriminant = demiB * demiB - a * c;
        if (discriminant < 0.0) return null;
        double racine = Maths.Racine(discriminant);
        double entree = (-demiB - racine) / a, sortie = (-demiB + racine) / a;
        if (sortie < 0.0 || entree > 1.0) return null;
        return (PlusGrand(entree, 0.0), PlusPetit(sortie, 1.0));
    }

    /// <summary>
    /// R85 puis R109, le long du tronçon « t » (le premier du pas : celui du vol que R57 a vu) : le premier point de la
    /// descente, à hauteur de tête, où (R85) un joueur de champ de chaque équipe est à « duel_aerien.rayon » ou moins du
    /// ballon au sol, envoyé ou non ; sinon (R109) où un joueur que R57 envoie à ce ballon disputé y est. « peut » : les
    /// joueurs qui peuvent toucher le ballon à ce pas (R58 : ils décident, hors délai) ; jamais le gardien (R72).
    /// R85 éteinte et R109 allumée (tests seulement) : la tête sans duel n'a lieu que si aucun joueur de l'autre équipe
    /// n'est dans le rayon à ce point ; sinon il n'y a pas de tête à ce point.
    /// R170 (chantier 5, éteinte dans le jeu) : la fenêtre se calcule PAR JOUEUR, avec sa hauteur de tête H_J à la place de
    /// « ballon.hauteur_tete » ; un joueur ne compte en un point que s'il est dans le rayon et si le ballon y est dans sa
    /// fenêtre. « memePlafondPourTous » (compteur (a) seulement) : la recherche comme si R170 était éteinte.
    /// </summary>
    private ContactDeTete? ChercherLaTete(EtatDuMatch etat, PhotoDeLInstant photo, Troncon t, bool[] peut, bool premierTroncon, bool memePlafondPourTous = false)
    {
        if (!DuelAerien && !TeteSansDuel) return null;
        // La fenêtre la plus large, celle de « ballon.hauteur_tete » : vide, personne n'a de fenêtre (H_J ne la dépasse jamais).
        if (FenetreDeTete(t, _hauteurTete) is not (double debut, double fin)) return null;
        bool parJoueur = ContactsEtDuels.TeteASaPortee && !memePlafondPourTous;
        int n = etat.Joueurs.Count;
        // « Entree » : le début de la part du tronçon où le joueur est dans le rayon ET le ballon dans sa fenêtre.
        var intervalles = new (double Entree, double Sortie)?[n];
        var premiers = new double[n];
        for (int i = 0; i < n; i++)
        {
            premiers[i] = double.PositiveInfinity;
            JoueurSurLeTerrain j = etat.Joueurs[i];
            if (!peut[i] || j.EstGardien) continue;
            if (DansLeRayon(t, j.X, j.Y, _duelRayon) is not (double e, double s)) continue;
            double debutDuJoueur = debut, finDuJoueur = fin;
            if (parJoueur)
            {
                double plafond = PlafondDeTete(photo.Joueurs[i]);
                // Une portée d'au moins « ballon.hauteur_tete » : la fenêtre de tous, au bit près.
                if (plafond < _hauteurTete)
                {
                    // R170, point 4 : une portée au plus égale à la hauteur du pied, il ne joue jamais de la tête.
                    if (!(plafond > _hauteurPied) || FenetreDeTete(t, plafond) is not (double d, double f)) continue;
                    debutDuJoueur = d;
                    finDuJoueur = f;
                }
            }
            double p = PlusGrand(e, debutDuJoueur);
            if (p > s || !(p < finDuJoueur)) continue;
            // Règle éteinte, « debutDuJoueur » est le même pour tous et aucun point cherché n'est avant lui : même test qu'avant.
            intervalles[i] = (parJoueur ? p : e, s);
            premiers[i] = p;
        }
        bool Couvre(int i, double p) => intervalles[i] is (double e, double s) && e <= p && p <= s;
        bool EquipeCouvre(string equipe, double p)
        {
            for (int i = 0; i < n; i++) if (etat.Joueurs[i].Equipe == equipe && Couvre(i, p)) return true;
            return false;
        }

        // R85 : le premier point où les deux équipes sont dans le rayon. Il est le début de l'un des intervalles.
        double pDuel = double.PositiveInfinity;
        if (DuelAerien)
            for (int i = 0; i < n; i++)
                if (premiers[i] < pDuel && EquipeCouvre(Evenement.EquipeA, premiers[i]) && EquipeCouvre(Evenement.EquipeB, premiers[i])) pDuel = premiers[i];

        // R109 : les joueurs envoyés à ce ballon disputé (écrits dans l'état à ce pas par R57), sur le vol qu'ils visaient.
        double pSeul = double.PositiveInfinity;
        int seul = -1;
        if (TeteSansDuel && premierTroncon && etat.BallonDispute is { } dispute)
            foreach (string equipe in new[] { Evenement.EquipeA, Evenement.EquipeB })
            {
                int r = RangDe(etat, dispute.De(equipe).Joueur);
                if (!(premiers[r] < pSeul)) continue;
                if (!DuelAerien && EquipeCouvre(Autre(equipe), premiers[r])) continue;
                pSeul = premiers[r];
                seul = r;
            }

        if (double.IsPositiveInfinity(pDuel) && seul < 0) return null;
        if (pDuel <= pSeul)
            return new ContactDeTete(pDuel, LePlusProche(etat, t, pDuel, Evenement.EquipeA, Couvre), LePlusProche(etat, t, pDuel, Evenement.EquipeB, Couvre), -1);
        return new ContactDeTete(pSeul, -1, -1, seul);
    }

    /// <summary>R85, « le plus proche de chaque équipe » au point du contact (ballon au sol) ; à égalité, le plus petit numéro.</summary>
    private static int LePlusProche(EtatDuMatch etat, Troncon t, double p, string equipe, Func<int, double, bool> couvre)
    {
        double bx = t.X0 + p * (t.X1 - t.X0), by = t.Y0 + p * (t.Y1 - t.Y0);
        int meilleur = -1;
        double distance = double.PositiveInfinity;
        for (int i = 0; i < etat.Joueurs.Count; i++)
        {
            JoueurSurLeTerrain j = etat.Joueurs[i];
            if (j.Equipe != equipe || !couvre(i, p)) continue;
            double d = Distance(j.X, j.Y, bx, by);
            // Les joueurs sont rangés par numéros croissants : « plus petit » garde le premier à égalité.
            if (d < distance) { distance = d; meilleur = i; }
        }
        return meilleur;
    }

    /// <summary>R85 : la portée d'un joueur : taille / 100 + duel_aerien.detente × n(detente) + duel_aerien.timing × (n(timing) − 0,5).</summary>
    public double PorteeDeTete(JoueurVu j) => _chanceDuDuelAerien.Portee(j);

    /// <summary>R85 : la chance du joueur de l'équipe A : bornerP(duel_aerien.base + duel_aerien.pente × (RA − RB)).</summary>
    public double ChanceDuDuelAerien(JoueurVu deA, JoueurVu deB) => _chanceDuDuelAerien.Chance(deA, deB);

    // ------------------------------------------------------------------ R85, R86, R109 à R111 : la tête jouée

    /// <summary>
    /// Opération 6 : la tête a lieu au point « c.Part » du tronçon « t ». Dans l'ordre : le ballon est posé au point du
    /// contact ; hors-jeu (précision de R85, valable aussi pour R109) : le joueur de l'équipe du frappeur qui toucherait
    /// le ballon est signalé, le jeu s'arrête, sans tirage ni ligne « duel » ; sinon, s'il y a duel, U (R85) et la ligne
    /// « duel » ; z (direction) ; R110 : dégagement (R111) dans sa zone de danger, remise (R86) ailleurs ; la ligne « tete »,
    /// puis l'issue de la frappe en cours (R60 : « recue » pour un partenaire du frappeur, « contree » sinon).
    /// R173 (chantier 5, éteinte dans le jeu) : dans un duel, après la ligne « duel », l'arbitre tire U (flux « arbitre ») ;
    /// sous la chance de faute, le perdant est fautif : la frappe en cours reçoit son issue, puis « faute » et
    /// « ballon_mort » (CommettreLaFaute), et il n'y a pas de tête (ni z, ni ligne « tete »).
    /// Tirages imposés d'une situation de test (TiragesDuPremierDuelAerien) : U physique, U arbitre, z, pour le premier duel.
    /// </summary>
    private void JouerLaTete(EtatDuMatch etat, PhotoDeLInstant photo, ContactDeTete c, Troncon t, bool[] servis, Hasard physique, Hasard arbitre, List<Evenement> evenements)
    {
        BallonSurLeTerrain b = etat.Ballon;
        double instant = c.Part * t.Duree;
        double cx = t.X0 + c.Part * (t.X1 - t.X0), cy = t.Y0 + c.Part * (t.Y1 - t.Y0);
        double h = PlusGrand(0.0, t.H0 + t.Vz0 * instant - _gravite * instant * instant / 2.0);
        double vbx = (t.X1 - t.X0) / t.Duree, vby = (t.Y1 - t.Y0) / t.Duree;
        b.X = cx;
        b.Y = cy;
        b.Hauteur = h;

        Frappe? frappe = _frappe;
        int[] touchent = c.Duel ? new[] { c.RangDeA, c.RangDeB } : new[] { c.RangSeul };
        if (frappe != null)
            foreach (int r in touchent)
                foreach ((JoueurSurLeTerrain signale, double x, double y) in frappe.Signales)
                    if (ReferenceEquals(signale, etat.Joueurs[r]))
                    {
                        HorsJeu(etat, frappe, signale, x, y, evenements);
                        return;
                    }

        int rang = c.RangSeul;
        // Les tirages imposés par une situation de test ne valent que pour son premier duel aérien.
        TiragesDUnDuelAerien? imposes = c.Duel ? TiragesDuPremierDuelAerien : null;
        if (c.Duel) TiragesDuPremierDuelAerien = null;
        bool fauteAerienne = false;
        int perdant = -1;
        if (c.Duel)
        {
            double p = ChanceDuDuelAerien(photo.Joueurs[c.RangDeA], photo.Joueurs[c.RangDeB]);
            bool aGagne = (imposes?.UPhysique ?? physique.Unite()) < p;
            rang = aGagne ? c.RangDeA : c.RangDeB;
            perdant = aGagne ? c.RangDeB : c.RangDeA;
            evenements.Add(LignesDesDuels.DuelAerien(etat.Pas, etat.Joueurs[rang], etat.Joueurs[perdant], cx, cy));
            // Chantier 5, compteurs (b) et (d), hors journal.
            CompteursDesContactsEtDuels.DuelsAeriens++;
            CompteursDesContactsEtDuels.DuelsAeriensGagnes[etat.Joueurs[rang].Equipe == Evenement.EquipeA ? 0 : 1]++;
            CompterLeDuelDuDeplace(etat, etat.Joueurs[c.RangDeA], etat.Joueurs[c.RangDeB]);
            // R173 : le duel aérien est un contact que l'arbitre peut siffler. Tiré même si la chance est nulle, comme R82.
            if (ContactsEtDuels.FauteAerienne)
                fauteAerienne = (imposes?.UArbitre ?? arbitre.Unite()) < ChanceDeFauteAerienne();
        }
        foreach (int r in touchent)
        {
            servis[r] = true;
            etat.Joueurs[r].DernierGeste = ListeDActions.DisputerDeLaTete;
        }
        JoueurSurLeTerrain j = etat.Joueurs[rang];
        if (fauteAerienne)
        {
            // R173 : le perdant est fautif, le gagnant victime. La frappe en cours est close comme par une tête de la
            // victime ; puis la faute et le ballon mort, au point au sol du contact. Pas de tête : aucun z n'est tiré.
            JoueurSurLeTerrain fautif = etat.Joueurs[perdant];
            if (frappe != null)
            {
                evenements.Add(LigneDeLaFrappe(etat, frappe, frappe.Passeur.Equipe == j.Equipe ? "recue" : "contree", cx, cy, j));
                _frappe = null;
            }
            // La ligne de la frappe dit « touche_par » la victime : la ligne « ballon_mort » la nomme aussi (dernier toucheur).
            _dernierToucheur = j;
            _contactDuDernierToucheur = CompteursDuLot15.ContactTete;
            CommettreLaFaute(etat, j, fautif, cx, cy, evenements, CompteursDesContactsEtDuels.FauteAerienne);
            etat.BallonDispute = null;
            return;
        }
        double z = imposes?.Z ?? physique.NormalePlafonnee();

        int sens = SensDe(j.Equipe);
        double butX = -sens * etat.Longueur / 2.0;
        bool degage = DegagementDeLaTete && Distance(cx, cy, butX, 0.0) <= _distanceDanger;
        double viseX, viseY;
        // R206 (lot 15 ; R178 du lot « jeu ouvert », éteinte dans le jeu) : hors de sa zone de dégagement, la tête va au but
        // si elle y a plus de chance que le partenaire que la remise viserait. « z » devient z1 ; un tirage de plus, z2.
        if (!degage && TirerDeLaTeteSIlLeFaut(etat, photo, rang, cx, cy, h, z, c.Duel, frappe, physique, evenements)) return;
        if (degage)
            (viseX, viseY) = DegagerDeLaTete(etat, j, cx, cy, h, vbx, vby, z);
        else
            (viseX, viseY) = RemettreDeLaTete(etat, j, cx, cy, z);

        evenements.Add(new Evenement
        {
            Pas = etat.Pas,
            Genre = GenreTete,
            Joueur = j.Numero,
            Equipe = j.Equipe,
            Position = Geometrie.EnCentimetres(cx, cy),
            Issue = degage ? TeteDegagement : TeteRemise,
            ChampsPropres = new[]
            {
                new Champ("hauteur", Valeur.Fixe(Maths.Arrondir(h * 100.0), 2)),
                new Champ("duel", Valeur.De(c.Duel ? "oui" : "non")),
                new Champ("point_vise", Valeur.Point(Geometrie.EnCentimetres(viseX, viseY))),
            },
        });
        // Chantier 5, compteur (a), hors journal : les têtes jouées, avec ou sans duel, et leur hauteur.
        if (c.Duel) CompteursDesContactsEtDuels.TetesAvecDuel++;
        else CompteursDesContactsEtDuels.TetesSansDuel++;
        CompteursDesContactsEtDuels.SommeDesHauteurs += h;
        if (frappe != null)
        {
            evenements.Add(LigneDeLaFrappe(etat, frappe, frappe.Passeur.Equipe == j.Equipe ? "recue" : "contree", cx, cy, j));
            _frappe = null;
        }
        // R86, R111 : le joueur devient le dernier à avoir touché le ballon (délai de R58) ; c'est une nouvelle trajectoire
        // (P0 de R57). Le ballon part au pas suivant, comme après un contrôle raté. La possession ne change que par R17.
        _dernierToucheur = j;
        _contactDuDernierToucheur = CompteursDuLot15.ContactTete;
        _pasDuDernierContact = etat.Pas;
        _pasDeLaTrajectoire = etat.Pas;
        b.Retombees = 0;
        etat.BallonDispute = null;
    }

    /// <summary>
    /// R86, la remise : le ballon part au sol, de la position au sol du ballon au contact, à « duel_aerien.vitesse_tete »,
    /// vers le partenaire de champ le plus proche du joueur (lui exclu, distance depuis sa position, à égalité le plus petit
    /// numéro), ou vers le centre du but adverse s'il n'y en a aucun à moins de « duel_aerien.portee_tete » ; direction
    /// tournée de z × « duel_aerien.erreur_angle » degrés. Rend le point visé avant l'erreur.
    /// Un partenaire posé exactement au point du contact ne donne pas de direction : la tête va alors vers le but adverse.
    /// </summary>
    private (double X, double Y) RemettreDeLaTete(EtatDuMatch etat, JoueurSurLeTerrain j, double cx, double cy, double z)
    {
        double butX = SensDe(j.Equipe) * etat.Longueur / 2.0;
        double viseX = butX, viseY = 0.0;
        double plusPres = double.PositiveInfinity;
        // Les joueurs sont rangés par numéros croissants : « < » garde le plus petit numéro à égalité.
        foreach (JoueurSurLeTerrain p in etat.Joueurs)
        {
            if (ReferenceEquals(p, j) || p.Equipe != j.Equipe || p.EstGardien) continue;
            double d = Distance(j.X, j.Y, p.X, p.Y);
            if (d < _porteeTete && d < plusPres)
            {
                plusPres = d;
                viseX = p.X;
                viseY = p.Y;
            }
        }
        double versX = viseX - cx, versY = viseY - cy;
        double longueur = Maths.Racine(versX * versX + versY * versY);
        if (!(longueur > 0.0))
        {
            viseX = butX;
            viseY = 0.0;
            versX = viseX - cx;
            versY = -cy;
            longueur = Maths.Racine(versX * versX + versY * versY);
        }
        (double dirX, double dirY) = Tourner(versX / longueur, versY / longueur, z * _teteErreurAngle);
        BallonSurLeTerrain b = etat.Ballon;
        b.Hauteur = 0.0;
        b.Vx = _vitesseTete * dirX;
        b.Vy = _vitesseTete * dirY;
        b.Vz = 0.0;
        return (viseX, viseY);
    }

    /// <summary>
    /// R111 : la direction d (« loin du but » et « large » à parts égales : d0 du centre de son but vers C, w vers la touche
    /// la plus proche, ou, dans l'axe, du côté d'où vient le ballon), tournée de z × « duel_aerien.erreur_angle » degrés ; le
    /// ballon part lobé de la hauteur du contact h0, à « duel_aerien.vitesse_tete », et retombe à
    /// « duel_aerien.distance_degagement » de C après T = distance / vitesse : vitesse verticale g × T / 2 − h0 / T.
    /// Rend le point de chute D avant l'erreur. Tout se calcule dans le repère de l'équipe (u, v), puis revient au terrain.
    /// </summary>
    private (double X, double Y) DegagerDeLaTete(EtatDuMatch etat, JoueurSurLeTerrain j, double cx, double cy, double h0, double vbx, double vby, double z)
    {
        (double du, double dv) = DirectionDuDegagement(etat.Longueur, SensDe(j.Equipe), cx, cy, vby);
        int sens = SensDe(j.Equipe);
        double dx = sens * du, dy = -sens * dv;
        (double rx, double ry) = Tourner(dx, dy, z * _teteErreurAngle);
        double duree = _distanceDegagement / _vitesseTete;
        BallonSurLeTerrain b = etat.Ballon;
        b.Hauteur = h0;
        b.Vx = _vitesseTete * rx;
        b.Vy = _vitesseTete * ry;
        b.Vz = _gravite * duree / 2.0 - h0 / duree;
        return (cx + _distanceDegagement * dx, cy + _distanceDegagement * dy);
    }

    /// <summary>
    /// R111, la direction d dans le repère de l'équipe qui dégage (u : distance à sa ligne de but ; v = −sens × y) : vecteur
    /// unité de d0 + w. d0 va du centre de son but vers C ((1 ; 0) si C est ce centre). w = (0 ; +1) si vC &gt; 0, (0 ; −1) si
    /// vC &lt; 0 ; si vC = 0, le signe opposé à la composante v de la vitesse du ballon au contact, et +1 si elle est nulle.
    /// </summary>
    public static (double U, double V) DirectionDuDegagement(double longueurDuTerrain, int sens, double cx, double cy, double vitesseY)
    {
        double u = longueurDuTerrain / 2.0 + sens * cx, v = -sens * cy;
        double longueur = Maths.Racine(u * u + v * v);
        (double d0u, double d0v) = longueur > 0.0 ? (u / longueur, v / longueur) : (1.0, 0.0);
        double vBallon = -sens * vitesseY;
        double w = v > 0.0 ? 1.0 : v < 0.0 ? -1.0 : vBallon > 0.0 ? -1.0 : 1.0;
        double su = d0u, sv = d0v + w;
        double norme = Maths.Racine(su * su + sv * sv);
        return norme > 0.0 ? (su / norme, sv / norme) : (1.0, 0.0);
    }

    /// <summary>Un vecteur tourné de « degres » degrés, dans le sens inverse des aiguilles d'une montre du repère du terrain (comme R51).</summary>
    private static (double X, double Y) Tourner(double x, double y, double degres)
    {
        double angle = degres * DegresEnRadians;
        double cos = Maths.Cosinus(angle), sin = Maths.Sinus(angle);
        return (x * cos - y * sin, x * sin + y * cos);
    }
}
