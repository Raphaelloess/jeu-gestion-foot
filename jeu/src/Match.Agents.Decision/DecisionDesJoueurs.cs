using Jeu.Match.Agents.Etat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Decision;

/// <summary>Une équipe, telle que la Décision la reçoit : son nom (« A » ou « B »), son sens d'attaque (+1 vers les x croissants, −1 sinon) et les réglages de sa tactique.</summary>
public sealed record EquipeDeDecision(string Nom, int Sens, Valeur ReglagesTactiques);

/// <summary>
/// Un joueur « posté en P » par une situation de test (« Conventions communes ») : sa position de photo
/// (le résultat de R21) est remplacée par le point P, donné ici dans le repère du terrain. Toutes les
/// autres règles s'appliquent à lui.
/// </summary>
public sealed record PosteImpose(string Equipe, int Numero, double X, double Y);

/// <summary>R18 : la phase annoncée d'une équipe en possession (« relance » ou « attaque_placee ») ; l'autre équipe est en bloc défensif.</summary>
public sealed record AnnonceDePhase(string Equipe, string Phase);

/// <summary>R22, R90 : les numéros de la ligne défensive, son meneur et les numéros de la ligne du milieu d'une équipe.</summary>
public sealed record LignesDUneEquipe(IReadOnlyList<int> Defensive, int? Meneur, IReadOnlyList<int> Milieu);

/// <summary>
/// LA DÉCISION DES JOUEURS, tâche 1.3 : le placement sans ballon (spécification, sections D et E).
/// À chaque pas, pour chaque joueur : où il veut aller, à quelle allure, pour quel motif. Rien d'autre
/// encore : la décision du porteur, la course au ballon et la cible du gardien provisoire arrivent avec
/// les tâches 1.4a à 1.4c. Un joueur que cette version ne sait pas faire décider reste où il est.
///
/// Elle ne lit que la photo de l'instant, ne change rien à l'état, ne tire aucun hasard (le placement
/// n'en a pas) et n'écrit aucun événement : elle ANNONCE la phase, et la boucle l'écrit dans le journal.
///
/// Quel réglage tactique change quel comportement (un test par ligne, tests/Match.Agents.Decision) :
/// - les quarante photos → la position visée selon la zone du ballon et la possession (R21, S04) ;
/// - consigne « bloc.hauteur » → la hauteur de tout le bloc sans ballon (R23, S05) ;
/// - consigne « bloc.hauteur_ligne » → la hauteur de la seule ligne défensive (R23, S05) ;
/// - consigne « bloc.compacite » → la longueur du bloc sans ballon (R24, S06) ;
/// - consigne « progression.largeur » → l'écartement en attaque placée (R25, S07) ;
/// - curseur « rayon_liberte » (rôles relance et attaque placée) → la distance dont un partenaire
///   s'écarte pour ouvrir une ligne de passe (R27, S09) ;
/// - curseur « rigueur_replacement » (rôle défense) → l'allure du retour à sa position (R28, S10).
/// </summary>
public sealed class DecisionDesJoueurs : IDecision
{
    public const string PhaseRelance = "relance", PhaseAttaquePlacee = "attaque_placee";

    /// <summary>Le terrain pour lequel les photos d'une tactique sont écrites (spécification, « Le terrain » : données fixes, pas des valeurs de réglage).</summary>
    public const double LongueurDesPhotos = 105.0, LargeurDesPhotos = 68.0;

    /// <summary>Les curseurs de rôle et les consignes que le placement lit (R88) ; les photos sont lues aussi, sauf la position du gardien.</summary>
    public static readonly IReadOnlyList<string> CurseursLus = new[] { "rayon_liberte", "rigueur_replacement" };
    public static readonly IReadOnlyList<string> ConsignesLues = new[] { "progression.largeur", "bloc.hauteur", "bloc.hauteur_ligne", "bloc.compacite" };

    private const string MotifPlacement = "placement", MotifDemarquage = "demarquage", MotifGardien = "gardien";

    private sealed class Equipe
    {
        public required string Nom { get; init; }
        public required int Sens { get; init; }
        public required TactiqueDeLEquipe Tactique { get; init; }
        public required IReadOnlyList<int> LigneDefensive { get; init; }
        public required IReadOnlyList<int> LigneDuMilieu { get; init; }
    }

    /// <summary>Ce qu'un joueur veut à ce pas : la cible dans le repère du terrain, l'allure, le motif.</summary>
    private readonly record struct Cible(double X, double Y, double Allure, string Motif);

    private readonly ReglagesDuPlacement _r;
    private readonly double _longueur, _largeur;
    private readonly Equipe[] _equipes;
    private readonly IReadOnlyList<PosteImpose> _postes;

    // L'état propre à la Décision : la phase en cours (R18 a une mémoire, la marge) et les cibles du pas.
    private string? _equipeEnPossession;
    private string? _phase;
    private bool _prepare;
    private long _pasPrepare;
    private Cible?[] _cibles = Array.Empty<Cible?>();

    /// <summary>
    /// Toutes les valeurs de réglage se demandent ici, avant l'en-tête du journal. « postes » : les joueurs
    /// « postés en P » d'une situation de test ; vide pour un match.
    /// </summary>
    public DecisionDesJoueurs(LecteurDeReglages reglages, double longueur, double largeur,
        IReadOnlyList<EquipeDeDecision> equipes, IReadOnlyList<PosteImpose> postes)
    {
        _r = new ReglagesDuPlacement(reglages);
        _longueur = longueur;
        _largeur = largeur;
        _postes = postes;
        _equipes = equipes.Select(e =>
        {
            var tactique = new TactiqueDeLEquipe(e.ReglagesTactiques);
            (IReadOnlyList<int> defensive, IReadOnlyList<int> milieu) = Placement.Lignes(tactique, _r.ToleranceDeLigne);
            return new Equipe { Nom = e.Nom, Sens = e.Sens, Tactique = tactique, LigneDefensive = defensive, LigneDuMilieu = milieu };
        }).ToArray();
    }

    /// <summary>Vrai si le terrain est celui pour lequel les photos sont écrites : le placement ne se joue que sur lui.</summary>
    public bool TerrainDesPhotos => _longueur == LongueurDesPhotos && _largeur == LargeurDesPhotos;

    // ------------------------------------------------------------------ R20 : les zones, pour l'en-tête

    /// <summary>R20 : les cinq limites des quatre hauteurs, en x, et les six limites des cinq couloirs, en y (repère du terrain, mètres).</summary>
    public (IReadOnlyList<double> X, IReadOnlyList<double> Y) LimitesDesZones()
    {
        var x = new double[TactiqueDeLEquipe.Hauteurs + 1];
        for (int i = 0; i < x.Length; i++) x[i] = -_longueur / 2.0 + i * Placement.LongueurDeHauteur(_longueur);
        var y = new double[TactiqueDeLEquipe.Couloirs + 1];
        for (int i = 0; i < y.Length; i++) y[i] = -_largeur / 2.0 + i * Placement.LargeurDeCouloir(_largeur);
        return (x, y);
    }

    /// <summary>R18 : « phase.limite_relance », la distance à son but en deçà de laquelle l'équipe en possession est en relance.</summary>
    public double LimiteDeRelance => _r.LimiteRelance;

    // ------------------------------------------------------------------ R22, R90 : les lignes, pour l'en-tête

    /// <summary>
    /// R22 et R90 : les lignes d'une équipe, en numéros de joueurs. Les emplacements viennent de la photo
    /// « sans ballon » de la zone (2, 3) ; seuls les joueurs présents sur le terrain sont nommés (dans une
    /// situation à effectif réduit, une ligne peut être vide). Le meneur est le membre de la ligne
    /// défensive qui a le plus haut « placement_defensif » ; à égalité, le plus petit numéro.
    /// </summary>
    public LignesDUneEquipe Lignes(string equipe, IReadOnlyList<JoueurVu> joueurs)
    {
        Equipe e = Trouver(equipe);
        JoueurVu[] presents = joueurs.Where(j => j.Equipe == equipe && !j.EstGardien && j.Emplacement != null).OrderBy(j => j.Numero).ToArray();
        JoueurVu[] defensive = presents.Where(j => e.LigneDefensive.Contains(j.Emplacement!.Value)).ToArray();
        JoueurVu[] milieu = presents.Where(j => e.LigneDuMilieu.Contains(j.Emplacement!.Value)).ToArray();
        int? meneur = null;
        long meilleur = long.MinValue;
        foreach (JoueurVu j in defensive)
        {
            long niveau = j.Attribut("placement_defensif");
            if (niveau > meilleur) { meilleur = niveau; meneur = j.Numero; }
        }
        return new LignesDUneEquipe(defensive.Select(j => j.Numero).ToArray(), meneur, milieu.Select(j => j.Numero).ToArray());
    }

    // ------------------------------------------------------------------ R17, R18 : possession et phase

    /// <summary>
    /// R18, au début d'une possession (réponse à P10) : la marge ne joue pas encore. L'équipe est en
    /// relance si le ballon est à moins de « phase.limite_relance » de sa ligne de but, en attaque placée
    /// à cette distance ou au-delà.
    /// </summary>
    public string PhaseAuDebut(double uDuBallon) => uDuBallon < _r.LimiteRelance ? PhaseRelance : PhaseAttaquePlacee;

    /// <summary>
    /// R18, tant que la même équipe garde la possession : elle passe en attaque placée au premier pas où le
    /// ballon est à « limite_relance » + « hysteresis » ou plus de sa ligne de but, et revient en relance au
    /// premier pas où il est à moins de « limite_relance » − « hysteresis ».
    /// </summary>
    public string PhaseSuivante(string phase, double uDuBallon)
    {
        if (phase == PhaseRelance && uDuBallon >= _r.LimiteRelance + _r.Hysteresis) return PhaseAttaquePlacee;
        if (phase == PhaseAttaquePlacee && uDuBallon < _r.LimiteRelance - _r.Hysteresis) return PhaseRelance;
        return phase;
    }

    /// <summary>La phase en cours de l'équipe en possession (R18), ou rien tant qu'aucune possession n'a été vue.</summary>
    public AnnonceDePhase? PhaseEnCours => _equipeEnPossession == null || _phase == null ? null : new AnnonceDePhase(_equipeEnPossession, _phase);

    /// <summary>
    /// Prépare le pas : la possession (R17, lue sur la photo : seule la Physique la change), la phase (R18)
    /// et la cible de chaque joueur. Tous les joueurs décident ainsi sur la même photo. Rend la phase à
    /// annoncer quand elle vient de changer (changement de possession, ou changement de nom), sinon rien.
    /// Appelée une fois par pas par la boucle ; <see cref="Decider"/> l'appelle elle-même si ce n'est pas fait.
    /// Le ballon mort (« phase_arretee ») n'existe pas encore : il arrive avec la tâche 1.4a.
    /// </summary>
    public AnnonceDePhase? Preparer(PhotoDeLInstant photo)
    {
        if (_prepare && _pasPrepare == photo.Pas) return null;
        _prepare = true;
        _pasPrepare = photo.Pas;

        AnnonceDePhase? annonce = null;
        Equipe? enPossession = PossessionLisible(photo);
        if (enPossession == null)
        {
            _equipeEnPossession = null;
            _phase = null;
        }
        else
        {
            double ub = U(enPossession, photo.Ballon.X);
            bool nouvellePossession = _equipeEnPossession != enPossession.Nom || _phase == null;
            string phase = nouvellePossession ? PhaseAuDebut(ub) : PhaseSuivante(_phase!, ub);
            if (nouvellePossession || phase != _phase) annonce = new AnnonceDePhase(enPossession.Nom, phase);
            _equipeEnPossession = enPossession.Nom;
            _phase = phase;
        }
        _cibles = Cibles(photo, _phase);
        return annonce;
    }

    /// <summary>
    /// Les positions visées au tout début d'une situation, pour y poser les joueurs que le fichier dit
    /// « sur leur photo » : les mêmes règles que pendant le jeu, sur l'état du pas 0. Ne change rien à
    /// l'état de la Décision. Rend, pour chaque joueur de la photo, sa cible dans le repère du terrain,
    /// ou rien si cette version ne sait pas le placer (gardien, porteur, pas de possession).
    /// </summary>
    public IReadOnlyList<(double X, double Y)?> PositionsVisees(PhotoDeLInstant photo)
    {
        Equipe? enPossession = PossessionLisible(photo);
        string? phase = enPossession == null ? null : PhaseAuDebut(U(enPossession, photo.Ballon.X));
        return Cibles(photo, phase, pourLaMiseEnPlace: true).Select(c => c == null ? ((double, double)?)null : (c.Value.X, c.Value.Y)).ToArray();
    }

    // ------------------------------------------------------------------ la décision d'un joueur

    public Intention Decider(PhotoDeLInstant photo, JoueurVu joueur, Hasard flux)
    {
        Preparer(photo);
        for (int i = 0; i < photo.Joueurs.Count; i++)
        {
            JoueurVu j = photo.Joueurs[i];
            if (j.Equipe != joueur.Equipe || j.Numero != joueur.Numero) continue;
            if (_cibles[i] is Cible c) return new Intention(new Deplacement(c.X, c.Y, c.Allure, c.Motif), null);
            break;
        }
        // Ce que cette version ne sait pas faire décider : il reste où il est (allure 0).
        return new Intention(new Deplacement(joueur.X, joueur.Y, 0.0, joueur.EstGardien ? MotifGardien : MotifPlacement), null);
    }

    // ------------------------------------------------------------------ les cibles d'un pas (R21 à R29)

    /// <summary>L'équipe en possession, si la photo permet de placer : un ballon présent et une possession connue.</summary>
    private Equipe? PossessionLisible(PhotoDeLInstant photo)
    {
        if (photo.Possession == null || photo.Ballon.Etat == BallonSurLeTerrain.Absent) return null;
        foreach (Equipe e in _equipes)
            if (e.Nom == photo.Possession) return e;
        return null;
    }

    private Cible?[] Cibles(PhotoDeLInstant photo, string? phase, bool pourLaMiseEnPlace = false)
    {
        var cibles = new Cible?[photo.Joueurs.Count];
        Equipe? enPossession = PossessionLisible(photo);
        if (enPossession == null || phase == null) return cibles;

        foreach (Equipe e in _equipes)
        {
            bool aLeBallon = e == enPossession;
            double ub = U(e, photo.Ballon.X), vb = V(e, photo.Ballon.Y);

            // R21 : la position de photo des dix emplacements de champ ; un joueur « posté en P » y met P.
            var u = new double[TactiqueDeLEquipe.DernierEmplacement + 1];
            var v = new double[TactiqueDeLEquipe.DernierEmplacement + 1];
            for (int k = TactiqueDeLEquipe.PremierEmplacementDeChamp; k <= TactiqueDeLEquipe.DernierEmplacement; k++)
                (u[k], v[k]) = Placement.PositionDePhoto(e.Tactique, aLeBallon, k, ub, vb, _longueur, _largeur);
            foreach (JoueurVu j in photo.Joueurs)
            {
                if (j.Equipe != e.Nom || !EstDeChamp(j)) continue;
                foreach (PosteImpose p in _postes)
                    if (p.Equipe == j.Equipe && p.Numero == j.Numero)
                    {
                        u[j.Emplacement!.Value] = U(e, p.X);
                        v[j.Emplacement!.Value] = V(e, p.Y);
                    }
            }

            double limite = _longueur;
            var adversairesDeChamp = new List<(double U, double V)>();
            if (!aLeBallon)
            {
                // R29, équipe sans ballon : R21, R23, R24 (R77, R78, R79 et R75 arrivent à l'étape 2).
                Placement.DecalerLeBloc(u, e.LigneDefensive, e.Tactique, _r);
                Placement.Compacter(u, e.Tactique, _r);
            }
            else
            {
                // R29, équipe en possession : R21, R25, R26, puis R27 joueur par joueur.
                if (phase == PhaseAttaquePlacee) Placement.Ecarter(v, e.Tactique, _r);
                var uDesAdversaires = new List<double>();
                foreach (JoueurVu a in photo.Joueurs)
                {
                    if (a.Equipe == e.Nom) continue;
                    uDesAdversaires.Add(U(e, a.X));
                    if (!a.EstGardien) adversairesDeChamp.Add((U(e, a.X), V(e, a.Y)));
                }
                limite = Placement.LimiteDuHorsJeu(ub, uDesAdversaires, _longueur);
                for (int k = TactiqueDeLEquipe.PremierEmplacementDeChamp; k <= TactiqueDeLEquipe.DernierEmplacement; k++)
                    if (u[k] > limite) u[k] = limite - _r.MargeHorsJeu;
            }

            for (int i = 0; i < photo.Joueurs.Count; i++)
            {
                JoueurVu j = photo.Joueurs[i];
                if (j.Equipe != e.Nom || !EstDeChamp(j) || photo.EstPorteur(j)) continue;
                int k = j.Emplacement!.Value;
                double cu = u[k], cv = v[k];
                string motif = MotifPlacement;
                long? rigueur = null;
                if (aLeBallon)
                {
                    // R19 : le rôle lu est celui de la phase. R27 : se rendre disponible.
                    string role = phase == PhaseRelance ? TactiqueDeLEquipe.RoleRelance : TactiqueDeLEquipe.RoleAttaquePlacee;
                    (double du, double dv, bool demarque) = Placement.SeDemarquer(cu, cv, e.Tactique.Curseur(k, role, "rayon_liberte"),
                        ub, vb, limite, adversairesDeChamp, _longueur, _largeur, _r);
                    if (demarque) { cu = du; cv = dv; motif = MotifDemarquage; }
                }
                else
                {
                    rigueur = e.Tactique.Curseur(k, TactiqueDeLEquipe.RoleDefense, "rigueur_replacement");
                }
                // R29 : enfin, toute cible est ramenée dans le terrain.
                cu = Maths.Borner(cu, 0.0, _longueur);
                cv = Maths.Borner(cv, -_largeur / 2.0, _largeur / 2.0);
                double x = X(e, cu), y = Y(e, cv);
                double ex = x - j.X, ey = y - j.Y;
                // R28 : l'allure. À la mise en place, personne ne court encore : seule la position compte.
                double allure = pourLaMiseEnPlace ? 0.0 : Placement.Allure(rigueur, Maths.Racine(ex * ex + ey * ey), _r);
                cibles[i] = new Cible(x, y, allure, motif);
            }
        }
        return cibles;
    }

    /// <summary>Un joueur de champ que le placement sait placer : pas le gardien, et un emplacement de 2 à 11 dans la tactique.</summary>
    private static bool EstDeChamp(JoueurVu j) =>
        !j.EstGardien && j.Emplacement is int k && k >= TactiqueDeLEquipe.PremierEmplacementDeChamp && k <= TactiqueDeLEquipe.DernierEmplacement;

    private Equipe Trouver(string nom)
    {
        foreach (Equipe e in _equipes)
            if (e.Nom == nom) return e;
        throw new InvalidOperationException($"La Décision ne connaît pas l'équipe « {nom} ».");
    }

    // Notations : u = longueur / 2 + sens × x ; v = −sens × y ; et dans l'autre sens x = sens × (u − longueur / 2) ; y = −sens × v.
    private double U(Equipe e, double x) => _longueur / 2.0 + e.Sens * x;
    private static double V(Equipe e, double y) => -e.Sens * y;
    private double X(Equipe e, double u) => e.Sens * (u - _longueur / 2.0);
    private static double Y(Equipe e, double v) => -e.Sens * v;
}
