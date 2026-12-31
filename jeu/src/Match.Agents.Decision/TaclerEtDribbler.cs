using Jeu.Match.Agents.Etat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// TACLER, RETARDER, DRIBBLER, REVENIR CÔTÉ BUT, tâche 2.3c (spécification, section J : R80 et ses précisions du
/// 2026-12-11, R102 corrigée au tour 4 du 2026-12-13, R47, R103 ; plan technique, ligne 2.3c et détail de 2.3a à 2.3c).
///
/// - R80 : le défenseur désigné tente TACLER au pas où il est à « tacle.distance » ou moins du porteur (état du pas, borne
///   comprise), hors délai de R84, si la chance qu'il estime par R83 est au moins « tacle.seuil » − A × « tacle.part_agressivite ».
///   Le test est refait à chaque pas, quelle que soit son option. Jamais sur le gardien provisoire, jamais sur un ballon
///   qui n'est pas « tenu ». La chance estimée est celle de <see cref="ChanceDuDuelAuSol"/>, la fonction de la Physique.
/// - R102 : il ne tente le geste que si (a) un partenaire de champ non éliminé, plus près de son but que le porteur
///   (u plus petit), est à « retard.distance_couverture » ou moins du porteur, ou (b) aucun partenaire de champ non
///   éliminé n'est plus près de son but que le porteur (il est le dernier ; le gardien ne compte pas). Sinon il RETARDE :
///   aucun geste ; s'il presse, sa cible devient le point de cadrage, motif « cadrage » (correction du tour 4) ; s'il
///   coupe, il garde sa cible et son motif « coupe_ligne » (fermer la ligne retarde déjà sans s'engager : décision de
///   design-tactique, 2026-12-15). Son option et son partenaire X restent ceux de la désignation (R75, R76).
/// - R47 : le dribble est une option du porteur, dans l'ordre de R32, entre les conduites et le dégagement (voir
///   LePorteurDecide.cs) ; elle devient le geste DRIBBLER.
/// - R103 : le défenseur battu (marque « en retour », posée par la Physique au pas du duel perdu) court, et sa cible
///   passe à « retour.marge » derrière le ballon ; motif « retour ». La marque tombe dès que le porteur qui l'a battu ne
///   tient plus le ballon (passe, tir, perte, ballon mort, équipe en possession) : la Décision le dit, la boucle l'efface.
/// - Joueurs éliminés (R84, consigne du CTO) : ils ne sont ni désignés (R75), ni couvreurs (R79), et ne couvrent pas au
///   sens de R102 ni n'empêchent d'être « dernier ».
///
/// LE HASARD : aucun tirage nouveau pour le défenseur (R80, R102, R103 sont des calculs). Le dribble est une option du
/// porteur : comme toute option évaluée, il tire Ua puis Ub dans le flux « decision » (R48), à sa place dans R32.
///
/// Quel réglage tactique change quel comportement (un test par ligne, tests/Match.Agents.Decision/TestsDuTacleEtDuDribble.cs) :
/// - curseur « agressivite_duel » (rôle défense) et consigne « bloc.agressivite_tacles » → A, donc le seuil du tacle (R80 ;
///   S32 : aucun tacle au cran 1, tacle de dos au cran 5) et la chance de faute que la Physique tire (R82, par le geste) ;
/// - curseur « dribble » (rôles relance et attaque placée) → le bonus de l'option dribble (R47 ; S33).
/// R102 et R103 ne lisent aucun réglage tactique : comportement de base, le même pour les deux équipes.
///
/// LOT « JEU OUVERT » (2026-12-22, éteint dans le jeu) : R182, le test de R80 se fait sur la chance de la SITUATION
/// (R83 sans le terme des attributs : EstimationDuDuel.ChanceDeLaSituation) ; l'issue du duel garde Pdef. R184 : le
/// désigné qui est le DERNIER (R102, (b) seule : EstLeDernier) et à « tacle.distance » ou moins tacle sans condition de
/// seuil. À attributs égaux R182 rend la même décision qu'éteinte, au bit près.
/// </summary>
public sealed partial class DecisionDesJoueurs
{
    public const string OptionDribble = "dribble";

    /// <summary>
    /// R47 : la marge de calcul sur le cosinus de « dribble.angle_devant », pour que la borne « au plus » soit comprise malgré
    /// l'arrondi de la machine. Pas un réglage : un milliardième sur un cosinus, très loin de toute position jouée.
    /// </summary>
    public const double MargeDAngle = 1e-9;

    /// <summary>Le curseur de rôle et la consigne lus par le tacle (R80).</summary>
    public const string CurseurAgressiviteDuel = "agressivite_duel", CurseurDribble = "dribble", ConsigneAgressiviteTacles = "bloc.agressivite_tacles";

    /// <summary>
    /// Tests seulement (tâche 2.3c, interrupteur de non-régression) : vrai, la Décision ne tacle ni ne dribble, ne retarde
    /// pas, ne fait pas revenir le défenseur battu (R80, R102, R47, R103), et R79 ne regarde pas l'élimination : c'est la
    /// Décision d'avant la tâche, à l'empreinte près. Hors du fichier de réglages : ces règles n'ont pas de valeur qui les
    /// éteigne. Le jeu ne le change jamais ; seul le moteur le règle, à la demande d'un test (MoteurAgents.SansTacleNiDribble).
    /// </summary>
    public bool SansTacleNiDribble { get; init; }

    /// <summary>Le geste TACLER du défenseur désigné de chaque équipe à ce pas (A puis B), calculé avec sa cible ; rien sinon.</summary>
    private readonly (int Numero, Geste Geste)?[] _taclesDuPas = new (int, Geste)?[2];

    private readonly List<(string Equipe, int Numero)> _retoursLeves = new();

    /// <summary>
    /// R103 : les joueurs dont la marque « en retour » tombe à ce pas (calculé par <see cref="Preparer(PhotoDeLInstant)"/>) ;
    /// la boucle les efface de l'état juste après la préparation, comme elle écrit la désignation.
    /// </summary>
    public IReadOnlyList<(string Equipe, int Numero)> RetoursLeves => _retoursLeves;

    // ------------------------------------------------------------------ R84 : élimination et délai, lus dans la photo

    /// <summary>R84, borne comprise : éliminé au pas joué si « éliminé jusqu'au pas » est ce pas ou plus tard.</summary>
    private static bool EstElimine(JoueurVu j, long pasJoue) => j.ElimineJusquAuPas is long fin && fin >= pasJoue;

    /// <summary>R84, le délai compté par joueur (précision du 2026-12-11) : un duel au sol au pas q, pas d'autre avant q + « duel_sol.delai ».</summary>
    private bool DansLeDelai(JoueurVu j, long pasJoue) => j.PasDuDernierDuelAuSol is long q && pasJoue < q + _duels.DelaiDuel;

    // ------------------------------------------------------------------ R80 : A, le seuil, le geste

    /// <summary>R80 : A = borner(s(agressivite_duel) + s(bloc.agressivite_tacles), −1, 1), lu dans la tactique du défenseur.</summary>
    public double Agressivite(JoueurVu defenseur)
    {
        TactiqueDeLEquipe t = Trouver(defenseur.Equipe).Tactique;
        double a = TactiqueDeLEquipe.S(t.Curseur(defenseur.Emplacement!.Value, TactiqueDeLEquipe.RoleDefense, CurseurAgressiviteDuel))
            + TactiqueDeLEquipe.S(t.Consigne("bloc", "agressivite_tacles"));
        return Maths.Borner(a, -1.0, 1.0);
    }

    /// <summary>R80 : le seuil du tacle de ce défenseur, « tacle.seuil » − A × « tacle.part_agressivite ».</summary>
    public double SeuilDeTacle(JoueurVu defenseur) => BaseDuSeuilDeTacle - Agressivite(defenseur) * _duels.TaclePartAgressivite;

    /// <summary>
    /// R80 seule (sans R102), sur la photo : rend le geste TACLER que le défenseur tenterait sur ce porteur, ou rien.
    /// Le geste porte l'adversaire visé et l'agressivité en cran, 3 + 2 × A (précision T6 ; A ne vaut que −1, −0,5, 0,
    /// +0,5 ou +1, le cran est donc un entier exact).
    /// </summary>
    /// « agressiviteSupposee » (duel prévu « comme le moteur », reprise du 2026-12-21, PV-5) : le porteur qui prévoit ce geste
    /// ne connaît pas l'agressivité de la défense d'en face ; il fait le même test avec la valeur qu'il suppose (A = 0).
    /// Rien (le moteur) : A lue dans la tactique du défenseur.
    public Geste? TacleSelonR80(PhotoDeLInstant photo, JoueurVu defenseur, JoueurVu porteur, double? agressiviteSupposee = null)
    {
        long pasJoue = photo.Pas + 1;
        if (!photo.EstPorteur(porteur) || porteur.EstGardien || photo.RemiseAJouer != null || defenseur.EstGardien) return null;
        if (Distance(defenseur.X, defenseur.Y, porteur.X, porteur.Y) > _duels.TacleDistance) return null;
        if (EstElimine(defenseur, pasJoue) || DansLeDelai(defenseur, pasJoue) || DansLeDelai(porteur, pasJoue)) return null;
        double a = agressiviteSupposee ?? Agressivite(defenseur);
        EstimationDuDuel estimation = _duels.Chance.Estimer(photo, porteur, defenseur);
        // R228 (lot 25, éteinte dans le jeu) : la base du seuil est « tacle_mesure.seuil » au lieu de « tacle.seuil » (LesTaclesMesures.cs).
        // R284 (lot 57, éteinte dans le jeu) : le défenseur qui tient le porteur qui avance DEVANT lui teste avec « engage.seuil » à la place de la base de R228.
        double seuil = (LePorteurAvanceSurLeDefenseur(defenseur, porteur) ? _engageSeuil : BaseDuSeuilDeTacle) - a * _duels.TaclePartAgressivite;
        bool passe = estimation.ChanceDuDefenseur >= seuil;
        if (JeuOuvert.TacleSurLaSituation)
        {
            // R182 (lot « jeu ouvert ») : le test se fait sur la chance de la situation, sans les attributs ; l'issue garde Pdef.
            bool surLaSituation = estimation.ChanceDeLaSituation >= seuil;
            if (!_enPrevisionDuDuel && surLaSituation != passe) { if (surLaSituation) CompteursDuJeuOuvert.TaclesEnPlus++; else CompteursDuJeuOuvert.TaclesEnMoins++; }
            passe = surLaSituation;
        }
        if (!passe)
        {
            // R184 (lot « jeu ouvert ») : le dernier défenseur (R102, (b)), à portée, tacle sans condition de seuil.
            if (!(JeuOuvert.DernierQuiEngage && EstLeDernier(photo, defenseur, porteur))) return null;
            if (!_enPrevisionDuDuel) CompteursDuJeuOuvert.TaclesDuDernier++;
        }
        // R212 (lot 16, éteinte dans le jeu) : dans sa surface, on ne tacle que si ça vaut le penalty. Elle ne fait que retirer.
        if (Lot16.TacleQuiVautLePenalty && !TacleVautLePenalty(photo, defenseur, porteur, estimation)) return null;
        long cran = (long)(3.0 + 2.0 * a);
        return new Geste(ListeDActions.Tacler, Valeur.Objet(new[]
        {
            new Champ(ListeDActions.ParametreAdversaire, Valeur.De(porteur.Numero)),
            new Champ(ListeDActions.ParametreAgressivite, Valeur.De(cran)),
        }));
    }

    /// <summary>La valeur que le défenseur craint d'un penalty : le xG historique d'un penalty (fiche recherche/tactique/12, P1). Constante, pas un réglage : un réglage non lu changerait l'en-tête des matchs.</summary>
    private const double ValeurCrainteDuPenalty = 0.78;

    /// <summary>
    /// R212 : le porteur est dans la surface du défenseur ; le tacle est rendu seulement si T &lt; C. C = p(P), la chance de but d'un tir
    /// de P sur la photo telle quelle ; T = Pf × π + (1 − Pf) × (1 − Ps) × p₋(P), p₋ la même chance sans le défenseur, Pf la chance de
    /// faute de R82 à agressivité neutre, Ps la chance de gagner le duel sur la situation. Égalité : il contient. Hors de sa surface : vrai.
    /// Le calcul ne laisse aucune trace dans la mémoire des visées gagnantes du porteur.
    /// </summary>
    private bool TacleVautLePenalty(PhotoDeLInstant photo, JoueurVu defenseur, JoueurVu porteur, EstimationDuDuel estimation)
    {
        int sens = photo.SensDe(defenseur.Equipe);
        if (!(U(sens, porteur.X) <= 16.5 && Maths.Absolu(V(sens, porteur.Y)) <= 20.16)) return true;
        int memoire = _viseesGagnantes.Count;
        double c = ChanceDeTirLue(photo, porteur);
        var sans = photo with { Joueurs = photo.Joueurs.Where(j => !(j.Equipe == defenseur.Equipe && j.Numero == defenseur.Numero)).ToList() };
        double pMoins = ChanceDeTirLue(sans, porteur);
        if (_viseesGagnantes.Count > memoire) _viseesGagnantes.RemoveRange(memoire, _viseesGagnantes.Count - memoire);
        double pf = Maths.Borner(_duels.FauteBase + (estimation.Angle == EstimationDuDuel.DeDos ? _duels.FautePartDos : 0.0), _duels.FauteMin, _duels.FauteMax);
        double t = pf * ValeurCrainteDuPenalty + (1.0 - pf) * (1.0 - estimation.ChanceDeLaSituation) * pMoins;
        return t < c;
    }

    // ------------------------------------------------------------------ R102 : couvert ou dernier

    /// <summary>
    /// R102, lue sur les positions réelles de la photo, dans le repère de l'équipe du défenseur : vrai si (a) un partenaire
    /// le couvre, ou (b) il est le dernier défenseur. Partenaire : joueur de champ de son équipe, autre que lui, non éliminé
    /// (figé, posté ou « en retour » compris). « Côté but » : u strictement plus petit que celui du porteur.
    /// </summary>
    public bool CouvertOuDernier(PhotoDeLInstant photo, JoueurVu defenseur, JoueurVu porteur)
    {
        long pasJoue = photo.Pas + 1;
        int sens = photo.SensDe(defenseur.Equipe);
        double up = U(sens, porteur.X);
        bool quelquUnCoteBut = false;
        for (int i = 0; i < photo.Joueurs.Count; i++)
        {
            JoueurVu x = photo.Joueurs[i];
            if (x.Equipe != defenseur.Equipe || x.Numero == defenseur.Numero || x.EstGardien || EstElimine(x, pasJoue)) continue;
            if (!(U(sens, x.X) < up)) continue;
            quelquUnCoteBut = true;
            if (Distance(x.X, x.Y, porteur.X, porteur.Y) <= _duels.DistanceCouverture) return true;      // (a)
        }
        return !quelquUnCoteBut;                                                                            // (b)
    }

    /// <summary>
    /// R102, (b), seule (lue par R184, lot « jeu ouvert ») : vrai si aucun partenaire de champ non éliminé du défenseur n'est
    /// plus près de son but que le porteur (u strictement plus petit). Les mêmes joueurs et le même test que
    /// <see cref="CouvertOuDernier"/>, sans le cas (a).
    /// </summary>
    public bool EstLeDernier(PhotoDeLInstant photo, JoueurVu defenseur, JoueurVu porteur)
    {
        long pasJoue = photo.Pas + 1;
        int sens = photo.SensDe(defenseur.Equipe);
        double up = U(sens, porteur.X);
        for (int i = 0; i < photo.Joueurs.Count; i++)
        {
            JoueurVu x = photo.Joueurs[i];
            if (x.Equipe != defenseur.Equipe || x.Numero == defenseur.Numero || x.EstGardien || EstElimine(x, pasJoue)) continue;
            if (U(sens, x.X) < up) return false;
        }
        return true;
    }

    /// <summary>Le geste du défenseur désigné à ce pas (R80 avec R102), calculé par <see cref="CiblerLesDefenseursDesignes"/> ; rien pour un autre joueur.</summary>
    private Geste? TacleDuJoueur(JoueurVu joueur) =>
        _taclesDuPas[Rang(joueur.Equipe)] is (int numero, Geste g) && numero == joueur.Numero ? g : null;

    // ------------------------------------------------------------------ R103 : le défenseur battu

    /// <summary>
    /// R103 : vrai si la marque « en retour » de ce joueur tient encore à ce pas : le porteur qui l'a battu tient toujours le
    /// ballon. C'est le complément exact des fins écrites (P ne tient plus le ballon, son équipe n'est plus « sans ballon »,
    /// ballon mort) ; un nouveau duel perdu remplace la marque (Physique).
    /// </summary>
    private static bool RetourTient(PhotoDeLInstant photo, JoueurVu j) =>
        j.EnRetourContre is int p && photo.Ballon.Etat == BallonSurLeTerrain.Tenu
        && photo.Ballon.EquipeDuPorteur == Autre(j.Equipe) && photo.Ballon.NumeroDuPorteur == p;

    /// <summary>R103 : les marques qui tombent sur cette photo (la boucle les efface de l'état). Rien quand la tâche est éteinte.</summary>
    private void LeverLesRetours(PhotoDeLInstant photo)
    {
        _retoursLeves.Clear();
        if (SansTacleNiDribble) return;
        foreach (JoueurVu j in photo.Joueurs)
            if (j.EnRetourContre != null && !RetourTient(photo, j)) _retoursLeves.Add((j.Equipe, j.Numero));
    }

    /// <summary>
    /// R103, après toutes les corrections de son équipe (R29, ou l'ordre de la zone de danger) et avant R75 : pour un joueur
    /// en retour qui redécide (élimination finie), allure 1 ; cible ramenée à u = uB − « retour.marge » si elle est plus
    /// haute (jamais sous 0), v inchangé, même pour un membre de la ligne ; motif « retour ». Une cible de couvreur (R101) ou
    /// de fermeur (R100) n'est pas touchée et garde son motif : ces points sont déjà côté but ; il y court.
    /// Rend (u, allure, motif), changés ou non.
    /// </summary>
    private (double U, double Allure, string Motif) Revenir(PhotoDeLInstant photo, CibleEnCours c, double cu, double ub, double allure)
    {
        if (SansTacleNiDribble || !RetourTient(photo, c.Joueur) || EstElimine(c.Joueur, photo.Pas + 1)) return (cu, allure, c.Motif);
        if (c.Role is RoleEnZone.Couvreur or RoleEnZone.Fermeur) return (cu, 1.0, c.Motif);
        double plafond = ub - _duels.MargeDeRetour;
        if (plafond < 0.0) plafond = 0.0;
        return (cu > plafond ? plafond : cu, 1.0, ListeDActions.MotifRetour);
    }

    // ------------------------------------------------------------------ R47 : l'option dribble

    /// <summary>
    /// R47 : l'adversaire X que le porteur peut dribbler, ou rien. Un adversaire de champ à moins de « dribble.distance »
    /// (borne exclue) et devant lui : angle entre la direction du but adverse (du porteur au centre du but) et la direction
    /// de X d'au plus « dribble.angle_devant » degrés. Le plus proche ; à égalité, le plus petit numéro. Hors délai de R84 :
    /// un porteur qui vient de disputer un duel au sol n'évalue pas le dribble ; un adversaire qui vient d'en disputer un
    /// ne peut pas être dribblé.
    /// </summary>
    private JoueurVu? AdversaireADribbler(PhotoDeLInstant photo, JoueurVu porteur, double pu, double pv, int sens)
    {
        long pasJoue = photo.Pas + 1;
        if (DansLeDelai(porteur, pasJoue)) return null;
        (double bu, double bv) = VersLeBut(pu, pv);
        // « Au plus » l'angle : la borne est comprise. Le cosinus de la machine n'est pas exact (cos 90° vaut 6e-17 et non 0) ;
        // sans la marge, un adversaire pile sur la borne serait exclu par un arrondi.
        double cosDevant = Maths.Cosinus(_duels.DribbleAngleDevant * DegresEnRadians) - MargeDAngle;
        JoueurVu? x = null;
        double plusPetite = double.PositiveInfinity;
        // La photo range les joueurs par numéro croissant : « < » garde le plus petit numéro à égalité.
        foreach (JoueurVu a in photo.Joueurs)
        {
            if (a.Equipe == porteur.Equipe || a.EstGardien || DansLeDelai(a, pasJoue)) continue;
            double au = U(sens, a.X) - pu, av = V(sens, a.Y) - pv;
            double d = Maths.Racine(au * au + av * av);
            if (!(d < _duels.DribbleDistance) || !(d > 0.0)) continue;
            // Reprise du 2026-12-21 (avec le duel prévu « comme le moteur » et R166 ou R167 : éteint, rien ne change, au bit
            // près). La Physique juge « à portée » dans le repère du terrain (R81, JugerLeDribble : la distance des deux
            // places de la photo). Sur la borne même (un défenseur qui cadre, arrêté pile à « dribble.distance » d'un porteur
            // qui attend), le repère de l'équipe peut donner un rien de moins et le terrain la borne juste : le geste
            // serait refusé (une anomalie technique, relevée 3 fois sur 20 matchs). Les deux lectures doivent dire « à portée ».
            if (PorteeDuDribbleCommeLeMoteur)
            {
                double dx = a.X - porteur.X, dy = a.Y - porteur.Y;
                if (!(Maths.Racine(dx * dx + dy * dy) < _duels.DribbleDistance)) continue;
            }
            if ((au * bu + av * bv) / d < cosDevant) continue;
            if (d < plusPetite) { plusPetite = d; x = a; }
        }
        return x;
    }
}
