using Jeu.Match.Agents.Etat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// Les compteurs hors journal du « pressing sur la passe » (chantier 1, R126 à R130 ; section 3 de la spécification,
/// compteurs (a) à (f)). Des signaux, jamais des cibles ; rien n'en est écrit dans le journal, l'empreinte d'un match ne
/// dépend pas d'eux. (a) et (c) ne lisent que ce que le moteur fait déjà : ils sont comptés chantier éteint aussi, pour
/// comparer avant et après avec LA MÊME mesure (relecture, point 9). (b) et (d) ne peuvent valoir que 0 sans R126 ; le
/// compteur nouveau de (e) ne peut valoir que 0 avec R128. Les allers-retours de (e) et la vitesse de (f) sont ceux de R115
/// (compteur (f)) et du lot 2 (compteur (h)), relus tels quels.
/// </summary>
public sealed class CompteursDuPressingSurLaPasse
{
    /// <summary>(a) Les passes au sol vers un partenaire de champ vues en vol par l'équipe qui défend (une fois par frappe).</summary>
    public long PassesAuSol { get; internal set; }

    /// <summary>(a) Parmi elles, celles qui ont eu un défenseur désigné pendant le vol (R126).</summary>
    public long PassesAvecUnDesigne { get; internal set; }

    /// <summary>(b) Les désignations faites pendant un vol (R126) ; parmi elles, par signal vrai au choix (Σ1 à Σ4, plusieurs possibles), et sans aucun signal.</summary>
    public long DesignationsEnVol { get; internal set; }
    public long[] DesignationsParSignal { get; } = new long[4];
    public long DesignationsSansSignal { get; internal set; }

    /// <summary>(b) Les passages de « ferme » à « presse » (R127) : pendant le vol, puis après la réception par Σ4 et par Σ5.</summary>
    public long PassagesEnVol { get; internal set; }
    public long PassagesParSigma4 { get; internal set; }
    public long PassagesParSigma5 { get; internal set; }

    /// <summary>
    /// (c) À la première décision du receveur d'une passe au sol : la distance de l'adversaire le plus proche, gardien
    /// compris (mètres). La même mesure chantier allumé ou éteint.
    /// </summary>
    public Repartition DistancesALaPremiereDecision { get; } = new(1.0, 2.0, 4.0, 6.0, 10.0);

    /// <summary>(c) Parmi ces premières décisions : l'adversaire le plus proche à « DistanceProche » ou moins ; la pression de R35 nulle.</summary>
    public long PremieresDecisionsProches { get; internal set; }
    public long PremieresDecisionsSansPression { get; internal set; }

    /// <summary>La distance de la mesure (c) : une constante de MESURE (spécification, compteur (c)), pas un réglage.</summary>
    public const double DistanceProche = 2.0;

    /// <summary>(d) Les changements de désigné pendant un vol, par cause : il ne pouvait plus l'être (cas (c)) ; il n'était plus à temps ; il n'était plus à portée ou était écarté (R123, R119).</summary>
    public long ChangementsEnVolParLeCasC { get; internal set; }
    public long ChangementsEnVolFauteDeTemps { get; internal set; }
    public long ChangementsEnVolAutres { get; internal set; }

    /// <summary>(e) Les désignations de période où le désigné en place a perdu la sortie faute de couverture (R119) : 0 avec R128.</summary>
    public long ChangementsFauteDeCouverture { get; internal set; }

    /// <summary>Les règles allumées pendant ce match (pour l'affichage) : R126, R127, R128, R129, R130.</summary>
    public bool[] Regles { get; } = new bool[5];

    public bool UneRegleAllumee => Regles.Any(r => r);

    // Pour (a) et (c) seulement, jamais lus par une décision : la dernière frappe comptée (son pas), si elle a déjà un
    // désigné compté, et le receveur attendu de la dernière passe au sol vue (équipe, numéro).
    internal long PasDeLaFrappeComptee = long.MinValue;
    internal bool DesigneCompte;
    internal (string Equipe, int Numero)? ReceveurAttendu;
}

/// <summary>
/// LE PRESSING SUR LA PASSE (chantier 1 de l'audit du 2026-12-20 : spécification
/// specs/moteur-de-match/04-chantier-1-pressing-sur-la-passe.md, R126 à R130, avec la relecture technique du même jour).
/// Le défaut (audit, S1) : pendant le vol d'une passe il n'y a pas de porteur, donc pas de défenseur désigné ; la désignation
/// naît à la réception, deux pas avant la première décision du receveur, et le défenseur arrive après.
/// Comportement réel reproduit (recherche/tactique/08, sujet 4 : A3, A9 ; sujet 1 : A2 à A4 ; fiche 02, question 3 : D3, D7,
/// D10 ; fiche 05 ; principes de Raphaël, collectifs 1 et 3, individuel 1 ; chapitre 7 du doc, « Pressing ») : le défenseur
/// qui voit la passe partir ferme le receveur pendant que le ballon voyage ; il ne sort que s'il arrive avant le contrôle ;
/// sort celui qui laisse le moins d'espace derrière lui ; il presse sur un déclencheur (passe lente, receveur dos au jeu,
/// passe en retrait, receveur isolé, mauvais contrôle), sinon il ferme sans se jeter. Fiabilité moyenne, AUCUNE mesure : les
/// trois valeurs et douze points (C1-1 à C1-12) sont SANS SOURCE.
///
/// LA PASSE ATTENDUE, lue sur la photo, sans mémoire, par l'équipe E qui défend : le ballon est « libre » ; la frappe de la
/// photo est une passe au sol vers un receveur nommé R, joueur de champ présent, frappée par l'autre équipe ; pas de contrôle
/// raté, pas de remise à jouer, ballon qui roule. On en tire : e, la direction du ballon ; d, ce qui reste jusqu'au point visé
/// (projeté sur e ; nul ou négatif : jusqu'à l'arrêt) ; la trajectoire depuis l'état réel (RoulementDuBallon.TrajectoireDepuis) ;
/// W, la rencontre de R sur cette trajectoire (R à sa place de la photo, départ arrêté, sans réaction) ; k_W, le nombre de
/// pas jusqu'à W ; R*, « le porteur attendu » : R placé en W, à vitesse nulle ; K*, le point de cadrage de R* (K_a si R120
/// joue : R120 lit alors R* comme porteur et W comme ballon, R exclu des menaces). Tout est refait à chaque pas.
///
/// - R126 (désigné dès la frappe) : candidats, les joueurs qui peuvent être désignés (R75), mesurés par R115 sur R* ; un
///   candidat est RETENU s'il est (i) à temps, k_J ≤ k_W + « controle.delai » ; (ii) à portée, le rang 1 de R115 ; (iii) non
///   écarté par R123 ou R119. Le choix : parmi les retenus non dépassés par W (R106), le PLUS HAUT (plus grand u ; puis plus
///   petit k, puis plus petit numéro) ; à défaut, parmi les dépassés, le plus petit k, puis la plus courte course, puis le
///   plus petit numéro. Personne : aucune désignation, le choix est refait au pas suivant. Le désigné en place sur le même R
///   est GARDÉ, sans annonce, sauf s'il ne peut plus être désigné (c), ou s'il n'est plus retenu alors qu'un autre l'est.
///   Cible à chaque pas : K*, pour « cadrer » comme pour « presser » (en vol, il ne dispute pas le ballon au chasseur de R57).
///   Aucun tacle en vol. À la réception, R est le porteur : la désignation continue, les cas (c), (e), (d) jouent comme avant.
/// - R127 (déclencheurs) : au choix de R126, « presser » (drapeau « presse ») si un signal est vrai, sinon « cadrer »
///   (« ferme ») ; à chaque pas suivant, même porteur et même désigné, « ferme » passe à « presse » dès qu'un signal lisible
///   est vrai (en vol Σ1 à Σ4 ; après la réception Σ4 et Σ5) ; jamais de retour. Une désignation (e) ou (d) qui garde le
///   désigné recopie l'option et le drapeau. Σ5 lève R102 pour ce pas.
/// - R128 (sortant engagé) : R119 n'est plus appliquée au désigné en place, à une désignation de période et au test
///   « garder » de R126 ; R123 lui reste appliquée.
/// - R129 (marge de maintien) : pour le désigné en place sur le même porteur, le rang 1 se lit avec son rayon de sortie plus
///   « designation.marge_maintien ».
/// - R130 (fuite seule) : dans R124, w_P devient la seule composante de la vitesse du porteur qui l'éloigne du sortant.
///
/// LECTURES PRISES (relecture technique du 2026-12-20 ; 1, 2, 5, 6 par tech-moteur-ia ; 3, 4, 8, 9 à confirmer par
/// design-tactique, voir le rapport de la tâche) :
/// 1. Sans candidat, « plus de désignation » est annoncée si une désignation existe et qu'elle n'est pas sur R, ou que son
///    désigné ne peut plus l'être (cas (c)) : personne ne court vers le passeur, et un désigné parti au ballon n'est pas gardé.
/// 2. « Presser » en vol, déclassé par R102 : l'allure suit le MOTIF (« cadrage » : R124 si elle est allumée), comme après la réception.
/// 3. Σ5 lève R102 pour ce pas, cible ET tacle : « couvert ou dernier » y vaut vrai. R80 garde ses propres conditions (elle
///    ne tacle jamais un ballon qui n'est pas tenu : pendant le contrôle raté il n'y a donc toujours pas de tacle).
/// 4. R128 ne touche que la désignation de période et le test « garder » de R126 ; le test « D de rang 1 » du cas (e) relu
///    n'appliquait déjà aucun filtre au désigné et ne change pas.
/// 5. R129 : la marge s'ajoute aux deux seuils du rang 1, jamais au rang 2.
/// 6. R120 en vol : porteur R*, ballon W, R exclu des menaces.
/// 8. Le cas (c) change toujours de désigné : rien n'est recopié alors.
/// 9. Le compteur (c) se relève avec la même mesure, chantier allumé et éteint (première décision du receveur d'une passe au sol).
///
/// AUCUN rôle « le plus proche » n'est posé d'avance. LE HASARD : aucun tirage. LA MÉMOIRE : aucune (le drapeau vit dans la
/// désignation, que la Décision relit dans la photo ; seuls les compteurs hors journal se souviennent du pas d'avant).
///
/// Quel réglage tactique change quel comportement (tests/Match.Agents.Decision/TestsDuPressingSurLaPasse.cs) :
/// - curseur « effort_pressing » (rôle défense) : jusqu'où un joueur va pendant le vol (condition (ii), le rayon de sortie de
///   R75). Il ne fait PAS sortir un joueur qui ne peut pas arriver avant le contrôle (condition (i) ; S79 « loin-cran-5 »).
///
/// POUR L'ALLUMER (éteint par défaut dans le jeu) : un interrupteur par règle, réglés par le moteur (MoteurAgents), par
/// l'option « --avec-pressing-sur-la-passe » de « ./simu match », « rejouer » et « lot --differencie » (les cinq), ou par la
/// clé « regles_allumees » d'une situation (« pression_sur_la_passe », « declencheurs_de_pression », « sortant_engage »,
/// « marge_de_maintien », « fuite_seule »). Tout éteint : aucune de ces règles ne se calcule, les empreintes sont celles d'avant.
///
/// LOT 14 (2026-12-22, R199, éteinte dans le jeu ; specs/moteur-de-match/14-lot-fermer-le-tireur.md) : quand la passe
/// attendue arrive près du but (u de W à 16,5 m + « ligne.ecart_recul » ou moins), le choix de R126, 2 est remplacé dans
/// ChoixEnVol : le premier arrivé (le plus petit k, puis la plus courte course, puis le plus petit numéro) parmi les
/// joueurs non dépassés par le receveur posé en W dont la mesure de R115 aboutit, sans condition « à temps » ni rayon de
/// sortie, ni R119, ni R123. Aucun candidat : le choix de R126, inchangé. Il reste désigné jusqu'à la réception (sauf s'il
/// ne peut plus l'être, ou s'il devient dépassé alors qu'un non dépassé existe). S'il n'est pas « retenu » au sens de R126,
/// il cadre, drapeau « ferme » : il vise K*, côté but, jamais le ballon. Sans effet sans R126. R156 (la défense projetée
/// par le porteur) passe par la même fonction. Interrupteur : « fermeture_des_la_frappe », option « --avec-lot-14 ».
/// </summary>
public sealed partial class DecisionDesJoueurs
{
    /// <summary>R126, désigné dès la frappe. Éteinte par défaut : personne n'est désigné pendant le vol d'une passe.</summary>
    public bool AvecPressionSurLaPasse { get; init; }

    /// <summary>R127, les déclencheurs. Éteinte par défaut : « cadrer » en vol, puis R76. Sans effet sans R126.</summary>
    public bool AvecDeclencheurs { get; init; }

    /// <summary>R128, le sortant engagé. Éteinte par défaut : R119 s'applique aussi au désigné en place.</summary>
    public bool AvecSortantEngage { get; init; }

    /// <summary>R129, la marge de maintien. Éteinte par défaut : le rayon de sortie nu pour tous.</summary>
    public bool AvecMargeDeMaintien { get; init; }

    /// <summary>R130, la fuite seule. Éteinte par défaut : w_P de R124 est toute la vitesse du porteur. Sans effet sans R124.</summary>
    public bool AvecFuiteSeule { get; init; }

    /// <summary>Les compteurs du chantier depuis la construction de cette Décision (un match, une situation).</summary>
    public CompteursDuPressingSurLaPasse CompteursDuPressingSurLaPasse { get; } = new();

    private readonly ReglagesDuPressingSurLaPasse _pressing;

    // ------------------------------------------------------------------ la passe attendue

    /// <summary>
    /// La passe attendue d'une photo : l'équipe E qui défend, le receveur visé R tel que la photo le montre, R* (R placé en W,
    /// à vitesse nulle), W, k_W (pas depuis la photo), la direction unitaire e du ballon, le pas de la frappe. Repère du terrain.
    /// </summary>
    public sealed record PasseAttendue(string EquipeQuiDefend, JoueurVu Receveur, JoueurVu Attendu, double Wx, double Wy, long KW,
        double Ex, double Ey, long PasDeLaFrappe);

    private PhotoDeLInstant? _photoDeLaPasse;
    private PasseAttendue? _passeDeLaPhoto;

    /// <summary>
    /// Les conditions 1 à 4 de la passe attendue, sans aucun calcul de trajectoire : la frappe et le receveur visé, ou rien.
    /// Sert aussi, chantier éteint, aux compteurs (a) et (c).
    /// </summary>
    private static (FrappeVue Frappe, JoueurVu Receveur)? ReceveurVise(PhotoDeLInstant photo)
    {
        if (photo.Ballon.Etat != BallonSurLeTerrain.Libre) return null;
        if (photo.Frappe is not FrappeVue f || f.Genre != GenrePasse || f.Trajectoire != TrajectoireAuSol || f.NumeroVise is not int vise) return null;
        if (photo.ControleRatePar != null || photo.RemiseAJouer != null) return null;
        if (!(photo.Ballon.Vx != 0.0 || photo.Ballon.Vy != 0.0)) return null;
        if (Chercher(photo, f.Equipe, vise) is not JoueurVu r || r.EstGardien) return null;
        return (f, r);
    }

    private const string GenrePasse = "passe", TrajectoireAuSol = "sol";

    /// <summary>La passe attendue de cette photo (pour l'équipe qui n'a pas frappé), ou rien. Calculée une fois par photo. Pour les tests aussi.</summary>
    public PasseAttendue? LaPasseAttendue(PhotoDeLInstant photo)
    {
        if (ReferenceEquals(photo, _photoDeLaPasse)) return _passeDeLaPhoto;
        _photoDeLaPasse = photo;
        _passeDeLaPhoto = null;
        if (ReceveurVise(photo) is not (FrappeVue f, JoueurVu r)) return null;
        BallonVu b = photo.Ballon;
        double w = Maths.Racine(b.Vx * b.Vx + b.Vy * b.Vy);
        if (!(w > 0.0)) return null;
        double ex = b.Vx / w, ey = b.Vy / w;
        // d : ce qui reste jusqu'au point visé, projeté sur la direction réelle du ballon ; point déjà passé : jusqu'à l'arrêt.
        double d = (f.PointX - b.X) * ex + (f.PointY - b.Y) * ey;
        if (!(d > 0.0)) d = double.PositiveInfinity;
        TrajectoireAuSol trajectoire = _ligne.Roulement.TrajectoireDepuis(d, w);
        (double wx, double wy, _, long k) = LaLigneDePasse.RencontreSur(_ligne, b.X, b.Y, ex, ey, AdversaireDeLaLigne(r, r.X, r.Y), trajectoire, DureeDuPas);
        _passeDeLaPhoto = new PasseAttendue(Autre(f.Equipe), r, r with { X = wx, Y = wy, Vx = 0.0, Vy = 0.0 }, wx, wy, k, ex, ey, f.Pas);
        return _passeDeLaPhoto;
    }

    /// <summary>R126 : la passe attendue que lit cette équipe à ce pas, ou rien (règle éteinte, pas de passe, ou c'est elle qui a frappé).</summary>
    private PasseAttendue? PasseAttenduePour(PhotoDeLInstant photo, string equipe) =>
        AvecPressionSurLaPasse && LaPasseAttendue(photo) is PasseAttendue p && p.EquipeQuiDefend == equipe ? p : null;

    /// <summary>
    /// R126.5 : le porteur d'une désignation, tel que tout le code qui relit la cible du désigné doit le voir : pendant le vol
    /// de la passe attendue vers lui, R* (R placé en W) ; sinon le joueur de la photo. « enVol » : vrai dans le premier cas.
    /// R126 éteinte : toujours le joueur de la photo, comme avant.
    /// </summary>
    private JoueurVu? PorteurDeLaDesignation(PhotoDeLInstant photo, string equipe, DesignationVue d, out bool enVol)
    {
        enVol = false;
        if (PasseAttenduePour(photo, equipe) is PasseAttendue p && p.Receveur.Numero == d.NumeroDuPorteurVu)
        {
            enVol = true;
            return p.Attendu;
        }
        return Chercher(photo, Autre(equipe), d.NumeroDuPorteurVu);
    }

    // ------------------------------------------------------------------ R126 : les candidats retenus

    /// <summary>La mesure d'un candidat pendant le vol : celle de R115 sur R* (k, course, point), puis les trois conditions de R126.</summary>
    public readonly record struct CandidatEnVol(AccesAuPointDeCadrage? Mesure, bool ATemps, bool APortee, char Ecart)
    {
        public bool Retenu => ATemps && APortee && Ecart == '\0';
    }

    /// <summary>
    /// R126.1 : J est-il retenu ? (i) à temps, k_J ≤ k_W + « controle.delai » ; (ii) à portée, le rang 1 de R115 sur R* (avec
    /// la marge de R129 pour le désigné en place) ; (iii) ni écarté par R123 ni par R119 (R128 : R119 n'est pas appliquée au
    /// désigné en place). Pour les tests aussi.
    /// </summary>
    public CandidatEnVol MesurerEnVol(PhotoDeLInstant photo, JoueurVu j, PasseAttendue p, bool enPlace = false)
    {
        AccesAuPointDeCadrage? a = AccesMemorise(photo, j, p.Attendu);
        bool aTemps = a is AccesAuPointDeCadrage m && m.Pas <= p.KW + _p.ControleDelai + MargeDeConstruction(photo, p);
        bool aPortee = EstDeRang1(photo, j, p.Attendu, null, RayonDeSortie(j), enPlace);
        char ecart = EcartDeLaSortie(photo, j, p.Attendu);
        if (enPlace && AvecSortantEngage && ecart == 'c') ecart = '\0';
        return new CandidatEnVol(a, aTemps, aPortee, ecart);
    }

    /// <summary>
    /// R126.2, le choix : la position la plus efficace, pas le plus proche. G1, les retenus non dépassés par W : le plus haut
    /// (plus grand u), puis le plus petit k, puis le plus petit numéro. G1 vide : G2, les dépassés qui reviennent : le plus
    /// petit k, puis la plus courte course, puis le plus petit numéro. Rien si personne n'est retenu.
    /// </summary>
    private JoueurVu? ChoixEnVol(PhotoDeLInstant photo, string equipe, PasseAttendue p, long pasJoue, int? exclu)
    {
        // R199 (lot 14, éteinte dans le jeu) : W près du but, le premier arrivé parmi les non dépassés sort, sans « à temps »,
        // ni rayon, ni R119, ni R123. Aucun candidat : le choix de R126, ci-dessous, inchangé. R156 passe par ici aussi.
        _choixParR199 = false;
        if (_lot14.FermetureDesLaFrappe && FermetureDesLaFrappe(photo, p) && PremierArrive(photo, equipe, p, pasJoue, exclu) is JoueurVu premier)
        {
            _choixParR199 = true;
            return premier;
        }
        int sens = photo.SensDe(equipe);
        JoueurVu? haut = null, revenu = null;
        double uHaut = double.NegativeInfinity, courseRevenu = double.PositiveInfinity;
        long kHaut = long.MaxValue, kRevenu = long.MaxValue;
        // La photo range les joueurs par numéro croissant : une égalité parfaite garde le plus petit numéro.
        foreach (JoueurVu j in photo.Joueurs)
        {
            if (j.Equipe != equipe || j.Numero == exclu || !PeutEtreDesigne(j, pasJoue)) continue;
            CandidatEnVol c = MesurerEnVol(photo, j, p);
            if (c.Ecart == 'p') _ecarteParLaProfondeur = true;
            else if (c.Ecart == 'c') _ecarteFauteDeCouverture = true;
            if (!c.Retenu) continue;
            long k = c.Mesure!.Value.Pas;
            if (!EstDepasse(photo, j, p.Attendu))
            {
                double u = U(sens, j.X);
                if (u > uHaut || (u == uHaut && k < kHaut)) { haut = j; uHaut = u; kHaut = k; }
            }
            else
            {
                double course = c.Mesure.Value.Course;
                if (k < kRevenu || (k == kRevenu && course < courseRevenu)) { revenu = j; kRevenu = k; courseRevenu = course; }
            }
        }
        return haut ?? revenu;
    }

    private bool UnAutreRetenuEnVol(PhotoDeLInstant photo, string equipe, PasseAttendue p, long pasJoue, int sauf)
    {
        foreach (JoueurVu j in photo.Joueurs)
            if (j.Equipe == equipe && j.Numero != sauf && PeutEtreDesigne(j, pasJoue) && MesurerEnVol(photo, j, p).Retenu) return true;
        return false;
    }

    // ------------------------------------------------------------------ R127 : les signaux

    /// <summary>Les quatre signaux lisibles pendant le vol (R127) : passe lente, réception dos au jeu, passe vers l'arrière, receveur isolé.</summary>
    public readonly record struct SignauxEnVol(bool PasseLente, bool DosAuJeu, bool VersLArriere, bool Isole)
    {
        public bool Un => PasseLente || DosAuJeu || VersLArriere || Isole;
    }

    /// <summary>
    /// R127, les signaux Σ1 à Σ4 lus sur la photo pour le désigné D. Σ1 : k_D ≤ k_W. Σ2 : le ballon va vers le but que R
    /// attaque (angle entre e et G − W au plus « declenchement.demi_angle », borne comprise) et R ne court pas dans le sens du
    /// ballon (sa vitesse projetée sur e est négative ou nulle). Σ3 : l'angle entre e et W − G est au plus « demi_angle ».
    /// Σ4 : aucun partenaire de champ de R (le passeur compte) à « declenchement.rayon_soutien » ou moins de W. W sur G :
    /// ni Σ2 ni Σ3 (il n'y a pas d'axe). Pour les tests aussi.
    /// </summary>
    public SignauxEnVol LireLesSignaux(PhotoDeLInstant photo, JoueurVu d, PasseAttendue p)
    {
        bool lente = AccesMemorise(photo, d, p.Attendu) is AccesAuPointDeCadrage a && a.Pas <= p.KW;
        double gx = -photo.SensDe(d.Equipe) * _longueur / 2.0 - p.Wx, gy = 0.0 - p.Wy;
        double ng = Maths.Racine(gx * gx + gy * gy);
        bool dos = false, arriere = false;
        if (ng > 0.0)
        {
            // « Au plus » l'angle : la borne est comprise, avec la marge d'arrondi du cosinus (comme R47).
            double cosMax = Maths.Cosinus(_pressing.DemiAngle * DegresEnRadians) - MargeDAngle;
            double c = (p.Ex * gx + p.Ey * gy) / ng;
            dos = c >= cosMax && p.Receveur.Vx * p.Ex + p.Receveur.Vy * p.Ey <= 0.0;
            arriere = -c >= cosMax;
        }
        return new SignauxEnVol(lente, dos, arriere, EstIsole(photo, p.Receveur, p.Wx, p.Wy));
    }

    /// <summary>Σ4 : aucun partenaire de champ de R n'est à « declenchement.rayon_soutien » ou moins du point (x ; y) : W en vol, P après la réception.</summary>
    private bool EstIsole(PhotoDeLInstant photo, JoueurVu r, double x, double y)
    {
        foreach (JoueurVu j in photo.Joueurs)
            if (j.Equipe == r.Equipe && j.Numero != r.Numero && !j.EstGardien && Distance(j.X, j.Y, x, y) <= _pressing.RayonSoutien) return false;
        return true;
    }

    /// <summary>Σ5, mauvais contrôle : le ballon est « libre » et le dernier contrôle raté est celui du porteur de la désignation.</summary>
    private static bool MauvaisControle(PhotoDeLInstant photo, JoueurVu porteur) =>
        photo.Ballon.Etat == BallonSurLeTerrain.Libre && photo.ControleRatePar is JoueurNomme rate
        && rate.Equipe == porteur.Equipe && rate.Numero == porteur.Numero;

    /// <summary>
    /// R127.4 (lecture 3) : Σ5 lève R102 pour ce pas, pour le désigné d'une désignation au drapeau « presse » : sur une touche
    /// lourde il engage même sans couverture (fiche 05 : « engager si le ballon s'éloigne du pied, si un partenaire couvre, ou
    /// en dernier défenseur »). Faux quand R127 est éteinte ou que la désignation n'a pas le drapeau.
    /// </summary>
    private bool R102Levee(PhotoDeLInstant photo, JoueurVu porteur, DesignationVue d) =>
        AvecDeclencheurs && d.Declenchement == DesignationDuDefenseur.Presse && MauvaisControle(photo, porteur);

    // ------------------------------------------------------------------ R126 et R127 : la désignation pendant le vol

    /// <summary>
    /// R126 (et R127), à un pas où il n'y a pas de porteur et où l'équipe lit une passe attendue : la désignation qui vaut à
    /// ce pas, et « annonce » vrai s'il faut l'annoncer. « cause » : 'a' (première), 'b' (autre receveur, ou désignation sur
    /// le passeur), 'c' (le désigné ne pouvait plus l'être), 't' (il n'était plus retenu et un autre l'était), ' ' (gardé).
    /// </summary>
    private DesignationVue? DesignerEnVol(PhotoDeLInstant photo, string equipe, PasseAttendue p, DesignationVue? avant, long pasJoue,
        out bool annonce, out char cause)
    {
        CompteursDuPressingSurLaPasse c = CompteursDuPressingSurLaPasse;
        annonce = false;
        cause = ' ';
        int? exclu = null;
        bool fauteDeTemps = false;
        _ecarteParLaProfondeur = _ecarteFauteDeCouverture = false;
        // R199 (lot 14, éteinte dans le jeu) joue-t-elle pour cette passe ? (W près du but.)
        bool fermeture = _lot14.FermetureDesLaFrappe && FermetureDesLaFrappe(photo, p);
        if (avant != null && avant.NumeroDuPorteurVu == p.Receveur.Numero && avant.NumeroDuDefenseur is int n)
        {
            // R126.3, garder : D reste, sans annonce, sauf (c), ou s'il n'est plus retenu alors qu'un autre l'est.
            exclu = n;
            cause = 'c';
            if (Chercher(photo, equipe, n) is JoueurVu d && PeutEtreDesigne(d, pasJoue))
            {
                CandidatEnVol m = MesurerEnVol(photo, d, p, enPlace: true);
                // R199, 4 : près du but, il reste jusqu'à la réception, sauf s'il devient dépassé par R* alors qu'un non
                // dépassé existe ; jamais relevé parce qu'un autre arriverait un peu plus tôt (pas d'allers-retours).
                bool garde = fermeture
                    ? !(EstDepasse(photo, d, p.Attendu) && UnAutreCandidatDeR199(photo, equipe, p, pasJoue, n))
                    : m.Retenu || !UnAutreRetenuEnVol(photo, equipe, p, pasJoue, n);
                if (garde)
                {
                    cause = ' ';
                    _ecarteParLaProfondeur = _ecarteFauteDeCouverture = false;
                    return PasserAPresse(photo, d, p, avant, pasJoue, ref annonce);
                }
                cause = 't';
                fauteDeTemps = !fermeture && !m.ATemps;
            }
        }
        else cause = avant == null ? 'a' : 'b';

        JoueurVu? retenu = ChoixEnVol(photo, equipe, p, pasJoue, exclu);
        bool parR199 = _choixParR199;
        if (retenu == null)
        {
            // Personne (lecture 1) : aucune désignation, le choix est refait au pas suivant ; « plus de désignation » n'est
            // annoncée que s'il y en avait une (sur le passeur, sur un autre receveur, ou avec un désigné qui ne peut plus l'être).
            _ecarteParLaProfondeur = _ecarteFauteDeCouverture = false;
            annonce = avant != null;
            return null;
        }
        // Compteur (d) : un changement de désigné pendant le vol, et sa cause (la première condition qui manque).
        if (cause == 'c') c.ChangementsEnVolParLeCasC++;
        else if (cause == 't' && fauteDeTemps) c.ChangementsEnVolFauteDeTemps++;
        else if (cause == 't') c.ChangementsEnVolAutres++;
        // Compteurs (a) et (f) du lot 2 (hors journal), comme à toute désignation qui retient quelqu'un.
        CompterLesEcarts(false);
        annonce = true;
        c.DesignationsEnVol++;
        // R199, 5 : choisi par R199 sans être retenu au sens de R126 (à temps, à portée, non écarté), il ferme sans se jeter.
        // Compteur (f) du lot 14 (hors journal) : les désignations de R199, dont celles que R126 aurait refusées.
        bool refuseParR126 = false;
        if (parR199)
        {
            refuseParR126 = !MesurerEnVol(photo, retenu, p).Retenu;
            CompteursDuLot14.DesignationsParR199++;
            if (refuseParR126) CompteursDuLot14.DesignationsQueR126AuraitRefusees++;
        }
        // R127.1 : l'option au choix. Éteinte : « cadrer », sans drapeau. En zone de danger, ballon entré de toute la marge
        // (h = 1), R98 garde « cadrer » et R127 ne joue pas.
        ZoneDeDanger zone = Zone(photo, photo.SensDe(equipe));
        if (!AvecDeclencheurs || (zone.EnZone && zone.H >= 1.0))
            return new DesignationVue(pasJoue, p.Receveur.Numero, retenu.Numero, DesignationDuDefenseur.Cadrage, null);
        // R199, 5 : « cadrer », drapeau « ferme » : il vise K*, côté but, jamais le ballon ; un signal de R127 lu ensuite
        // peut le faire presser (PasserAPresse), comme aujourd'hui.
        if (refuseParR126)
            return new DesignationVue(pasJoue, p.Receveur.Numero, retenu.Numero, DesignationDuDefenseur.Cadrage, null) { Declenchement = DesignationDuDefenseur.Ferme };
        SignauxEnVol s = LireLesSignaux(photo, retenu, p);
        if (s.PasseLente) c.DesignationsParSignal[0]++;
        if (s.DosAuJeu) c.DesignationsParSignal[1]++;
        if (s.VersLArriere) c.DesignationsParSignal[2]++;
        if (s.Isole) c.DesignationsParSignal[3]++;
        if (!s.Un) c.DesignationsSansSignal++;
        return new DesignationVue(pasJoue, p.Receveur.Numero, retenu.Numero, s.Un ? DesignationDuDefenseur.Pressing : DesignationDuDefenseur.Cadrage, null)
        {
            Declenchement = s.Un ? DesignationDuDefenseur.Presse : DesignationDuDefenseur.Ferme,
        };
    }

    /// <summary>
    /// R127.2, pendant le vol, pour le désigné gardé : si son drapeau vaut « ferme » et qu'un signal Σ1 à Σ4 est vrai, une
    /// annonce passe à « presser », avec le même désigné. Jamais de retour. Sinon la désignation en place, sans annonce.
    /// </summary>
    private DesignationVue PasserAPresse(PhotoDeLInstant photo, JoueurVu d, PasseAttendue p, DesignationVue avant, long pasJoue, ref bool annonce)
    {
        if (!AvecDeclencheurs || avant.Declenchement != DesignationDuDefenseur.Ferme || !LireLesSignaux(photo, d, p).Un) return avant;
        ZoneDeDanger zone = Zone(photo, photo.SensDe(d.Equipe));
        if (zone.EnZone && zone.H >= 1.0) return avant;
        annonce = true;
        CompteursDuPressingSurLaPasse.PassagesEnVol++;
        return avant with { Pas = pasJoue, Option = DesignationDuDefenseur.Pressing, NumeroDuPartenaireX = null, Declenchement = DesignationDuDefenseur.Presse };
    }

    /// <summary>
    /// R127.2 et R127.3, à un pas où le porteur de la désignation tient le ballon (ou vient de rater son contrôle) : « avant »
    /// porte un drapeau, « faite » est la désignation qui vaut à ce pas (la même, ou celle qu'un cas (e) ou (d) vient de
    /// refaire) avec le même porteur et le même désigné. Une désignation refaite recopie l'option et le drapeau (R76 ne les
    /// recalcule pas) ; un drapeau « ferme » passe à « presse » si Σ4 (sur P) ou Σ5 est vrai. Rend la désignation qui vaut,
    /// la même instance que « faite » si rien ne change.
    /// </summary>
    private DesignationVue SuivreLeDeclenchement(PhotoDeLInstant photo, JoueurVu porteur, DesignationVue avant, DesignationVue faite, long pasJoue)
    {
        DesignationVue suite = faite;
        if (!ReferenceEquals(faite, avant))
            suite = faite with { Option = avant.Option, NumeroDuPartenaireX = null, Declenchement = avant.Declenchement };
        if (suite.Declenchement == DesignationDuDefenseur.Ferme)
        {
            ZoneDeDanger zone = Zone(photo, -photo.SensDe(porteur.Equipe));
            bool sigma5 = MauvaisControle(photo, porteur), sigma4 = EstIsole(photo, porteur, porteur.X, porteur.Y);
            if ((sigma4 || sigma5) && !(zone.EnZone && zone.H >= 1.0))
            {
                suite = suite with { Pas = pasJoue, Option = DesignationDuDefenseur.Pressing, NumeroDuPartenaireX = null, Declenchement = DesignationDuDefenseur.Presse };
                if (sigma5) CompteursDuPressingSurLaPasse.PassagesParSigma5++;
                else CompteursDuPressingSurLaPasse.PassagesParSigma4++;
            }
        }
        return suite == faite ? faite : suite;
    }

    // ------------------------------------------------------------------ R130 : la fuite seule

    /// <summary>
    /// R130 : w_fuite = max(0 ; V_P · (P − J) / |P − J|), la composante de la vitesse du porteur qui l'éloigne du sortant J ;
    /// 0 si P et J sont au même point. Pour les tests aussi.
    /// </summary>
    public static double VitesseDeFuite(JoueurVu j, JoueurVu porteur)
    {
        double dx = porteur.X - j.X, dy = porteur.Y - j.Y;
        double d = Maths.Racine(dx * dx + dy * dy);
        if (d == 0.0) return 0.0;
        double w = (porteur.Vx * dx + porteur.Vy * dy) / d;
        return w > 0.0 ? w : 0.0;
    }

    // ------------------------------------------------------------------ les compteurs du pas

    /// <summary>
    /// Les compteurs (a) et les règles allumées, une fois par pas, sur la photo et la désignation du pas. (a) se compte
    /// chantier éteint aussi (alors « avec un désigné » vaut 0). Rien ici ne change une décision.
    /// </summary>
    private void CompterLePressingSurLaPasse(PhotoDeLInstant photo)
    {
        CompteursDuPressingSurLaPasse c = CompteursDuPressingSurLaPasse;
        c.Regles[0] = AvecPressionSurLaPasse; c.Regles[1] = AvecDeclencheurs; c.Regles[2] = AvecSortantEngage;
        c.Regles[3] = AvecMargeDeMaintien; c.Regles[4] = AvecFuiteSeule;
        if (ReceveurVise(photo) is not (FrappeVue f, JoueurVu r))
        {
            // Hors du vol, le receveur attendu n'est gardé que s'il tient le ballon (jusqu'à sa première décision) ou vient de
            // rater son contrôle : une passe coupée, contrée ou sortie ne laisse pas de « premier contrôle » à mesurer.
            if (c.ReceveurAttendu is (string re, int rn))
            {
                BallonVu b = photo.Ballon;
                bool tenuParLui = b.Etat == BallonSurLeTerrain.Tenu && b.EquipeDuPorteur == re && b.NumeroDuPorteur == rn;
                bool rateParLui = b.Etat == BallonSurLeTerrain.Libre && photo.ControleRatePar is JoueurNomme rate && rate.Equipe == re && rate.Numero == rn;
                if (!tenuParLui && !rateParLui) c.ReceveurAttendu = null;
            }
            return;
        }
        if (c.PasDeLaFrappeComptee != f.Pas)
        {
            c.PasDeLaFrappeComptee = f.Pas;
            c.DesigneCompte = false;
            c.PassesAuSol++;
        }
        c.ReceveurAttendu = (r.Equipe, r.Numero);
        if (!c.DesigneCompte && _designationsDuPas[Rang(Autre(f.Equipe))] is DesignationVue d && d.NumeroDuDefenseur != null && d.NumeroDuPorteurVu == r.Numero)
        {
            c.DesigneCompte = true;
            c.PassesAvecUnDesigne++;
        }
    }

    /// <summary>
    /// Compteur (c), à la première décision de jeu d'un porteur (« controle.delai » pas après l'obtention) : s'il est le
    /// receveur attendu de la dernière passe au sol vue, la distance de son adversaire le plus proche (gardien compris), et sa
    /// pression de R35. Ne change aucune décision.
    /// </summary>
    private void CompterLaPremiereDecision(PhotoDeLInstant photo, JoueurVu porteur, double pression)
    {
        CompteursDuPressingSurLaPasse c = CompteursDuPressingSurLaPasse;
        if (c.ReceveurAttendu is not (string equipe, int numero) || equipe != porteur.Equipe || numero != porteur.Numero) return;
        c.ReceveurAttendu = null;
        double plusProche = double.PositiveInfinity;
        foreach (JoueurVu a in photo.Joueurs)
        {
            if (a.Equipe == porteur.Equipe) continue;
            double d = Distance(a.X, a.Y, porteur.X, porteur.Y);
            if (d < plusProche) plusProche = d;
        }
        if (double.IsInfinity(plusProche)) return;
        c.DistancesALaPremiereDecision.Ajouter(plusProche);
        if (plusProche <= CompteursDuPressingSurLaPasse.DistanceProche) c.PremieresDecisionsProches++;
        if (pression <= 0.0) c.PremieresDecisionsSansPression++;
    }
}
