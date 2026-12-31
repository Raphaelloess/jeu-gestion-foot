using Jeu.Match.Agents.Etat;
using Jeu.Match.Contrat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Physique;

/// <summary>
/// Tâches 2.3a et 2.3b : le duel au sol (R81, R83, R84) et la faute (R82, ligne « faute » de R65). Opération 2 du pas
/// (R1) : les gestes TACLER et DRIBBLER sont résolus sur l'état du pas, avant les frappes.
///
/// Ce que fait un duel. Il naît d'un TACLER, d'un DRIBBLER, ou des deux au même pas l'un visant l'autre ; il est résolu
/// en une fois et écrit UNE ligne « duel ». L'arbitre tire d'abord la faute (flux « arbitre ») :
/// - si le duel contient un tacle, toujours (R82) : Pfaute = borner(faute.base + faute.part_dos si le tacle vient de dos
///   + faute.part_agressivite × A ; faute.min ; faute.max), A porté par le geste TACLER ;
/// - s'il naît d'un DRIBBLER seul, seulement quand R172 est allumée (chantier 5, « le dribble peut finir en faute »,
///   éteinte dans le jeu ; ContactsEtDuels.cs) : la même loi à agressivité neutre (A = 0 : le geste DRIBBLER ne porte pas
///   l'agressivité du défenseur), soit 0,10 de face et 0,25 de dos aux valeurs de départ ; le fautif est le défenseur
///   dribblé, la victime le porteur. R172 éteinte, un dribble seul ne tire jamais l'arbitre et ne finit jamais en faute.
/// Sans faute, le flux « physique » tire l'issue (chance du défenseur de R83, calculée par <see cref="ChanceDuDuelAuSol"/>,
/// la même fonction que la Décision emploie pour estimer avant de tacler, R80). Suites (R84) : le défenseur gagne le ballon (« possession »,
/// issue « tacle ») ; ou il est éliminé une seconde (motif « elimine ») et le dribbleur conduit vers D ; ou c'est une
/// faute, coup franc à la victime (R65), ramené sur la limite de la surface si elle y est commise (pas de penalty).
///
/// Ce que la Physique contrôle (« à portée », précision de R81) : un geste hors de portée est refusé et compté
/// (« anomalie_technique »), jamais corrigé. Le geste est entièrement traité ici : il ne passe pas aux opérations suivantes.
///
/// Depuis la tâche 2.3c, la Décision écrit elle-même TACLER (R80, R102) et DRIBBLER (R47) : un match a des duels et des fautes.
///
/// LOT « JEU OUVERT » (2026-12-22, éteint dans le jeu) : R183, la chance de faute de R82 (et celle de R172, dans
/// ContactsEtDuels.cs) est multipliée, avant les bornes, par ρ = (1 − Pdef) / (1 − chance de la situation)
/// (EstimationDuDuel.Rho ; 1 à attributs égaux ou si la chance de la situation vaut 1). Aucun tirage de plus. Le duel
/// prévu de la Décision (LeDuelPrevu.cs) lit le même ρ.
///
/// Lot 15 (2026-12-23, éteint par défaut ; le code est dans Lot15.cs) : « CommettreLaFaute » reste le seul point d'entrée
/// des fautes (R82, R172, R173). R202 : une faute dans la surface du fautif donne un penalty au lieu du coup franc ramené
/// sur la limite ; R207 : le coup franc de faute à « tir.distance_max » ou moins est tiré par le meilleur « tir » ; R210 :
/// la ligne « carton » suit la ligne « faute », sans tirage ; R211 : l'exclu sort à la fin du pas.
/// </summary>
public sealed partial class PhysiqueDuPas
{
    /// <summary>
    /// Tests seulement (tâches 2.3a et 2.3b, interrupteur de non-régression) : faux, les duels au sol et les fautes ne
    /// jouent pas ; TACLER et DRIBBLER sont acceptés et sans effet, comme à la tâche 2.1, et personne n'est éliminé. La
    /// règle n'a pas de réglage qui l'éteigne : ce moyen-ci vit hors du fichier de réglages. Le jeu ne le change jamais ;
    /// seul le moteur le règle, à la demande d'un test (MoteurAgents.SansDuelsAuSol).
    /// </summary>
    public bool DuelsAuSol { get; set; } = true;

    // R65 : la surface de réparation, « Le terrain » de la spécification. Des dimensions du terrain, pas des réglages.
    public const double ProfondeurDeLaSurface = 16.5;
    public const double DemiLargeurDeLaSurface = 20.16;

    private ChanceDuDuelAuSol _chanceDuDuel = null!;
    private long _dureeElimination, _delaiDuel;
    private double _tacleDistance, _dribbleDistance, _dribbleDistanceGagnee;
    private double _fauteBase, _fautePartDos, _fautePartAgressivite, _fauteMin, _fauteMax;

    /// <summary>
    /// Les valeurs que la Physique demande pour les duels au sol et la faute, dans l'ordre où elle les demande (après celles
    /// de la formule commune). Une propriété et non un champ : « ReglagesLus », écrit dans un autre fichier de la classe,
    /// la lit à son initialisation, et l'ordre d'initialisation des champs entre deux fichiers n'est pas garanti.
    /// </summary>
    internal static IReadOnlyList<string> ReglagesDesDuels => new[]
    {
        "duel_sol.duree_elimination", "duel_sol.delai",
        // R81, « à portée » : les mêmes bornes que la Décision (R47, R80). Lues ici dès 2.3a, voir le rapport de la tâche.
        "tacle.distance", "dribble.distance", "dribble.distance_gagnee",
        "faute.base", "faute.part_dos", "faute.part_agressivite", "faute.min", "faute.max",
    };

    private void DemanderLesReglagesDesDuels(LecteurDeReglages r)
    {
        _chanceDuDuel = new ChanceDuDuelAuSol(r);
        _dureeElimination = EnPas(r, "duel_sol.duree_elimination", 1);
        _delaiDuel = EnPas(r, "duel_sol.delai", 0);
        _tacleDistance = PositifOuNul(r, "tacle.distance");
        _dribbleDistance = PositifOuNul(r, "dribble.distance");
        _dribbleDistanceGagnee = PositifOuNul(r, "dribble.distance_gagnee");
        _fauteBase = r.Demander("faute.base");
        _fautePartDos = r.Demander("faute.part_dos");
        _fautePartAgressivite = r.Demander("faute.part_agressivite");
        _fauteMin = r.Demander("faute.min");
        _fauteMax = r.Demander("faute.max");
        foreach ((string nom, double v) in new[] { ("faute.base", _fauteBase), ("faute.part_dos", _fautePartDos), ("faute.part_agressivite", _fautePartAgressivite) })
            if (!double.IsFinite(v)) throw MauvaisReglage(nom, v, "un nombre (R82)");
        if (!(_fauteMin >= 0.0 && _fauteMin <= _fauteMax && _fauteMax <= 1.0))
            throw MauvaisReglage(!(_fauteMin >= 0.0) ? "faute.min" : "faute.max", !(_fauteMin >= 0.0) ? _fauteMin : _fauteMax,
                "deux parts de 0 à 1, faute.min au plus égale à faute.max : ce sont le plancher et le plafond de la chance de faute (R82)");
    }

    /// <summary>Vrai si ce joueur est éliminé au pas « pas » (R84, borne comprise : « éliminé jusqu'au pas » est le dernier pas de l'élimination).</summary>
    private static bool EstElimine(long? elimineJusquAuPas, long pas) => elimineJusquAuPas is long fin && pas <= fin;

    /// <summary>R84, le délai compté par joueur : vrai s'il a pris part à un duel au sol moins de « duel_sol.delai » pas avant « pas ».</summary>
    private bool DansLeDelai(long? pasDuDernierDuel, long pas) => pasDuDernierDuel is long q && pas < q + _delaiDuel;

    /// <summary>Lot 13, compteur de R197 (hors journal) : au pas joué « pas », un joueur dont le dernier duel au sol date du pas donné est-il encore dans le délai de R84 ? Le même test que celui des duels.</summary>
    public bool DansLeDelaiDUnDuel(long pasDuDernierDuel, long pas) => DansLeDelai(pasDuDernierDuel, pas);

    private static int? Adversaire(Geste g) =>
        LireParametre(g, ListeDActions.ParametreAdversaire) is { Sorte: SorteDeValeur.Entier } v ? (int)v.EnEntier() : null;

    private static int Rang(PhotoDeLInstant photo, string equipe, int numero)
    {
        for (int i = 0; i < photo.Joueurs.Count; i++)
            if (photo.Joueurs[i].Equipe == equipe && photo.Joueurs[i].Numero == numero) return i;
        return -1;
    }

    /// <summary>Un geste de duel au sol jugé « à portée », avec ce qu'il vise.</summary>
    private sealed record GesteDeDuel(int Rang, int RangVise, Geste Geste);

    /// <summary>
    /// Opération 2 (R1) : les duels au sol du pas, sur l'état du pas (la photo). Chaque TACLER et chaque DRIBBLER est
    /// contrôlé dans l'ordre des joueurs (A puis B, numéros croissants), puis retiré des gestes : il ne sert à rien d'autre.
    /// Un porteur ne dispute qu'un duel par pas (précision de R81). R114 : un TACLER « à portée » dont le porteur visé frappe
    /// à ce pas est sans objet (aucun duel, aucun tirage, aucune ligne) ; les frappes, jouées à l'opération 3, sont lues ici
    /// dans les gestes déjà acceptés du pas, sans rien tirer. Tirages, dans cet ordre et seulement s'ils servent :
    /// U du flux « arbitre » (R82, s'il y a un tacle ; R172 allumée, aussi pour un dribble seul), puis U du flux
    /// « physique » (R83, s'il n'y a pas faute).
    /// </summary>
    private void JouerLesDuelsAuSol(EtatDuMatch etat, PhotoDeLInstant photo, Geste?[] gestes, Hasard physique, Hasard arbitre, List<Evenement> evenements)
    {
        int n = gestes.Length;
        GesteDeDuel? tacle = null, dribble = null;
        for (int i = 0; i < n; i++)
        {
            Geste? g = gestes[i];
            if (g == null || (g.Nom != ListeDActions.Tacler && g.Nom != ListeDActions.Dribbler)) continue;
            gestes[i] = null;
            JoueurSurLeTerrain joueur = etat.Joueurs[i];
            (string? raison, int vise) = g.Nom == ListeDActions.Tacler ? JugerLeTacle(photo, etat.Pas, i, g) : JugerLeDribble(photo, etat.Pas, i, g);
            if (raison == null && g.Nom == ListeDActions.Tacler && tacle != null)
                raison = $"le porteur est déjà taclé à ce pas par le n° {etat.Joueurs[tacle.Rang].Numero} : un seul duel par porteur et par pas (R81)";
            if (raison != null)
            {
                evenements.Add(Anomalie(etat.Pas, joueur, g.Nom, raison));
                continue;
            }
            // R114 (2026-12-15) : on ne tacle pas un ballon déjà parti. Si le porteur visé frappe à ce même pas (geste de
            // frappe accepté par le contrôle des actions, joué à l'opération 3), le tacle est sans objet : ni duel, ni
            // ligne, ni tirage, ni faute, ni élimination, ni marque « en retour », ni délai de R84, ni anomalie. Le geste
            // est retiré (fait plus haut) ; le déplacement décidé du défenseur s'applique à l'opération 4. « Aucune
            // trace » (test 2 de R114) : la trame ne montre pas ce TACLER. Il est compté hors du journal (point 102).
            if (g.Nom == ListeDActions.Tacler && EstUneFrappe(gestes[vise]))
            {
                joueur.DernierGeste = null;
                CompteursDesDuels.TaclesSansObjet++;
                // R226, 1 (lot 24, éteinte dans le jeu) : ce tacle en retard est un contact que l'arbitre peut siffler. S'il
                // siffle, le ballon est mort : les gestes de duel qui restent à ce pas sont retirés sans suite (aucun autre
                // duel n'a pu naître avant : le porteur frappe, tout tacle sur lui est en retard, et il ne dribble pas).
                if (Lot24.FautesDeContact && SifflerLeTacleEnRetard(etat, photo, vise, i, g, arbitre, evenements))
                {
                    for (int k = i + 1; k < n; k++)
                        if (gestes[k]?.Nom is ListeDActions.Tacler or ListeDActions.Dribbler) gestes[k] = null;
                    return;
                }
                continue;
            }
            if (g.Nom == ListeDActions.Tacler) tacle = new GesteDeDuel(i, vise, g);
            else dribble = new GesteDeDuel(i, vise, g);
        }
        if (tacle == null && dribble == null) return;

        // Précision de R81 : si le porteur dribble X pendant que Y le tacle, seul le tacle fait un duel ; le dribble est
        // sans objet (ni résolu, ni compté comme anomalie, pas de conduite vers D).
        int rangPorteur = tacle?.RangVise ?? dribble!.Rang;
        int rangDefenseur = tacle?.Rang ?? dribble!.RangVise;
        bool avecDribble = dribble != null && dribble.RangVise == rangDefenseur;
        string declencheur = tacle == null ? LignesDesDuels.DeclencheurDribble
            : avecDribble ? LignesDesDuels.DeclencheurTacleEtDribble : LignesDesDuels.DeclencheurTacle;
        ResoudreLeDuel(etat, photo, rangPorteur, rangDefenseur, declencheur, tacle?.Geste, avecDribble ? dribble!.Geste : null, physique, arbitre, evenements);
    }

    /// <summary>
    /// R114 : vrai si ce geste, accepté par le contrôle des actions, est une frappe du porteur (PASSER, CENTRER, DEGAGER,
    /// TIRER). Une frappe acceptée qui ne s'exécute pas ensuite (paramètre manquant, cas limite 4 de R114) compte aussi :
    /// l'opération 2 ne dépend pas de l'opération 3.
    /// </summary>
    private static bool EstUneFrappe(Geste? g) => g?.Nom is "PASSER" or "CENTRER" or "DEGAGER" or "TIRER";

    /// <summary>
    /// Compteurs hors journal des duels au sol (R114, point 102 : un compteur, pas de ligne de journal) : ils ne changent
    /// rien au match ni au journal. Lus par « ./simu match » à la fin du match.
    /// </summary>
    public CompteursDesDuelsAuSol CompteursDesDuels { get; } = new();

    /// <summary>R81, « à portée », pour TACLER : rend la raison du refus (ou rien) et le rang du joueur visé.</summary>
    private (string? Raison, int Vise) JugerLeTacle(PhotoDeLInstant photo, long pas, int rang, Geste g)
    {
        JoueurVu j = photo.Joueurs[rang];
        if (Adversaire(g) is not int numero)
            return ($"le geste TACLER ne précise pas son « {ListeDActions.ParametreAdversaire} » (le numéro de l'adversaire visé, un nombre entier)", -1);
        if (j.EstGardien) return ("le gardien provisoire ne dispute aucun duel (R72)", -1);
        if (EstElimine(j.ElimineJusquAuPas, pas))
            return ($"ce joueur est éliminé jusqu'au pas {j.ElimineJusquAuPas} : il ne tacle pas (R81, R84)", -1);
        string autre = Autre(j.Equipe);
        int vise = Rang(photo, autre, numero);
        if (vise < 0) return ($"l'adversaire visé, le n° {numero} de l'équipe {autre}, n'est pas sur le terrain", -1);
        JoueurVu v = photo.Joueurs[vise];
        if (!photo.EstPorteur(v)) return ($"l'adversaire visé, le n° {numero}, ne tient pas le ballon : on ne tacle que le porteur (R81)", -1);
        if (v.EstGardien) return ("l'adversaire visé est le gardien provisoire : il ne peut pas être taclé (R71)", -1);
        double d = Distance(j.X, j.Y, v.X, v.Y);
        if (d > _tacleDistance)
            return ($"l'adversaire visé est à {EnTexte(d)} m, plus loin que « tacle.distance » ({EnTexte(_tacleDistance)} m) (R81)", -1);
        if (Delai(pas, j, v) is string delai) return (delai, -1);
        return (null, vise);
    }

    /// <summary>R81, « à portée », pour DRIBBLER : rend la raison du refus (ou rien) et le rang de l'adversaire dribblé.</summary>
    private (string? Raison, int Vise) JugerLeDribble(PhotoDeLInstant photo, long pas, int rang, Geste g)
    {
        JoueurVu j = photo.Joueurs[rang];
        if (Adversaire(g) is not int numero)
            return ($"le geste DRIBBLER ne précise pas son « {ListeDActions.ParametreAdversaire} » (le numéro de l'adversaire visé, un nombre entier)", -1);
        if (!photo.EstPorteur(j)) return ("le geste DRIBBLER est réservé au porteur, et ce joueur n'a pas le ballon (R81)", -1);
        if (j.EstGardien) return ("le gardien provisoire ne dribble pas (R72)", -1);
        string autre = Autre(j.Equipe);
        int vise = Rang(photo, autre, numero);
        if (vise < 0) return ($"l'adversaire visé, le n° {numero} de l'équipe {autre}, n'est pas sur le terrain", -1);
        JoueurVu v = photo.Joueurs[vise];
        if (v.EstGardien) return ("l'adversaire visé est le gardien provisoire : on ne dribble qu'un joueur de champ (R47, R72)", -1);
        double d = Distance(j.X, j.Y, v.X, v.Y);
        if (!(d < _dribbleDistance))
            return ($"l'adversaire visé est à {EnTexte(d)} m : il faut moins que « dribble.distance » ({EnTexte(_dribbleDistance)} m) (R81)", -1);
        if (Delai(pas, j, v) is string delai) return (delai, -1);
        return (null, vise);
    }

    /// <summary>R84, le délai compté par joueur : aucun des deux ne doit avoir disputé un duel au sol dans les « duel_sol.delai » derniers pas.</summary>
    private string? Delai(long pas, JoueurVu auteur, JoueurVu vise)
    {
        foreach ((JoueurVu j, string qui) in new[] { (auteur, "ce joueur"), (vise, $"l'adversaire visé (n° {vise.Numero})") })
            if (DansLeDelai(j.PasDuDernierDuelAuSol, pas))
                return $"{qui} a disputé un duel au sol au pas {j.PasDuDernierDuelAuSol} : pas d'autre duel avant le pas {j.PasDuDernierDuelAuSol + _delaiDuel} (R84, « duel_sol.delai »)";
        return null;
    }

    /// <summary>
    /// R82, R83, R84 : le duel est résolu en une fois. « tacle » : le geste TACLER du duel, s'il y en a un (il porte A) ;
    /// « dribble » : le geste DRIBBLER du porteur, s'il vise le défenseur. Tirages imposés (situations de test) : ceux du
    /// tacle (U arbitre, U physique), sinon celui du dribble (U physique) ; un tirage imposé n'est pas pris dans le flux.
    /// R172 allumée (chantier 5), dribble seul : l'arbitre tire d'abord, et les tirages imposés du dribble deviennent
    /// (U arbitre, U physique), dans cet ordre.
    /// </summary>
    private void ResoudreLeDuel(EtatDuMatch etat, PhotoDeLInstant photo, int rangPorteur, int rangDefenseur, string declencheur,
        Geste? tacle, Geste? dribble, Hasard physique, Hasard arbitre, List<Evenement> evenements)
    {
        JoueurSurLeTerrain porteur = etat.Joueurs[rangPorteur], defenseur = etat.Joueurs[rangDefenseur];
        JoueurVu p = photo.Joueurs[rangPorteur], d = photo.Joueurs[rangDefenseur];
        EstimationDuDuel estimation = _chanceDuDuel.Estimer(photo, p, d);
        double? Impose(Geste? g, int k) => g is { Erreur: ErreurImposee, Tirages: { } t } && t.Count > k ? t[k] : null;

        string? issue = null;
        // R172 (chantier 5, éteinte dans le jeu) : un duel né d'un dribble seul est un contact que l'arbitre peut siffler.
        bool fauteSurDribble = ContactsEtDuels.FauteSurDribble && tacle == null && dribble != null;
        if (tacle != null)
        {
            // R226, 2 (lot 24, éteinte dans le jeu) : dans la surface du défenseur, la chance est multipliée par « faute.coefficient_surface ».
            double pFaute = ChanceDeFauteAuLieu(etat, defenseur.Equipe, p.X, p.Y,
                ChanceDeFaute(estimation.Angle, LireParametre(tacle, ListeDActions.ParametreAgressivite)!.EnEntier(), RhoDuRetard(estimation)));
            double u = Impose(tacle, 0) ?? arbitre.Unite();
            if (u < pFaute) issue = LignesDesDuels.IssueFaute;
        }
        else if (fauteSurDribble)
        {
            // Tiré même si la chance est nulle, comme R82 : le rang du flux « arbitre » ne dépend pas des réglages.
            double u = Impose(dribble, 0) ?? arbitre.Unite();
            if (u < ChanceDeFauteAuLieu(etat, defenseur.Equipe, p.X, p.Y, ChanceDeFauteDUnDribble(estimation.Angle, RhoDuRetard(estimation)))) issue = LignesDesDuels.IssueFaute;
        }
        if (issue == null)
        {
            double u = Impose(tacle, 1) ?? Impose(dribble, fauteSurDribble ? 1 : 0) ?? physique.Unite();
            // Lot 58 (R287, éteinte dans le jeu) : le porteur qui vient de contrôler un ballon difficile dribble moins sûrement (LeLot58.cs).
            issue = u < ChanceDuDefenseurApresUnControleDifficile(etat, rangPorteur, estimation.ChanceDuDefenseur) ? LignesDesDuels.BallonGagne : LignesDesDuels.DefenseurElimine;
        }

        long pas = etat.Pas;
        // Chantier 4, compteurs (a) et (d), hors journal : un tacle tenté sur ce porteur, gagné ou non.
        if (tacle != null) CompterLeTacle(etat, photo, rangPorteur, issue == LignesDesDuels.BallonGagne);
        // Chantier 5, compteur (c), hors journal : les duels où R82 ou R172 peut siffler.
        if (tacle != null) CompteursDesContactsEtDuels.DuelsAvecTacle++;
        else CompteursDesContactsEtDuels.DribblesSeuls++;
        evenements.Add(LignesDesDuels.DuelAuSol(pas, porteur, defenseur, declencheur, issue, p.X, p.Y, fauteSurDribble));
        porteur.PasDuDernierDuelAuSol = pas;
        defenseur.PasDuDernierDuelAuSol = pas;
        // T13 (précision sous R84) : le déplacement imposé par une situation de test prend fin au pas du duel, quelle que soit
        // l'issue. Dès l'opération 3 de ce pas, le joueur est ordinaire : la Physique le déplace (R8), lancé à la vitesse
        // qu'il avait ; la boucle le fait décider dès le pas suivant. Sans effet dans un match, où personne n'est déplacé.
        porteur.DeplaceParLaSituation = false;
        defenseur.DeplaceParLaSituation = false;

        if (issue == LignesDesDuels.IssueFaute)
        {
            CommettreLaFaute(etat, porteur, defenseur, p.X, p.Y, evenements,
                tacle != null ? CompteursDesContactsEtDuels.FauteDeTacle : CompteursDesContactsEtDuels.FauteDeDribble, deDos: estimation.Angle == EstimationDuDuel.DeDos);
        }
        else if (issue == LignesDesDuels.BallonGagne)
        {
            // R84 et précision : la conduite de l'ancien porteur se termine (R61) ; le ballon saute au défenseur, qui le tient
            // et attend « controle.delai » (R31) comme tout porteur qui vient de l'obtenir.
            if (_conduite != null && ReferenceEquals(_conduite.Porteur, porteur)) FinirLaConduite(etat, p.X, p.Y, evenements);
            if (_temporisation is (JoueurSurLeTerrain qui, _, _) && ReferenceEquals(qui, porteur)) _temporisation = null;
            if (_remiseAJouer != null && ReferenceEquals(_remiseAJouer.Tireur, porteur)) _remiseAJouer = null;
            Obtenir(etat, defenseur, "tacle", evenements);
        }
        else
        {
            // R84 : éliminé du pas p au pas p + durée − 1 ; il redécide au pas p + durée (AppliquerLesEliminations).
            defenseur.ElimineJusquAuPas = pas + _dureeElimination - 1;
            // R103 (tâche 2.3c) : le battu est marqué « en retour », avec le porteur qui l'a battu ; la Décision lit la marque
            // quand il redécide, et la lève. Un nouveau duel perdu pose une nouvelle marque.
            defenseur.EnRetourContre = porteur;
            if (dribble != null)
            {
                // R47, R84 : le dribbleur conduit vers D, le point à « dribble.distance_gagnee » au-delà de l'adversaire, sur
                // la droite porteur – adversaire ; c'est une conduite de R61, commencée à ce pas si aucune n'était en cours.
                double dx = d.X - p.X, dy = d.Y - p.Y, l = Maths.Racine(dx * dx + dy * dy);
                if (!(l > 0.0))
                {
                    // Positions confondues : aucune droite. Aucune règle ne le dit ; la direction du but adverse, celle de R83.
                    dx = SensDe(porteur.Equipe) * etat.Longueur / 2.0 - p.X;
                    dy = -p.Y;
                    l = Maths.Racine(dx * dx + dy * dy);
                }
                _temporisation = null;
                _conduite ??= new Conduite(porteur, pas, p.X, p.Y);
                _conduite.CibleX = l > 0.0 ? d.X + _dribbleDistanceGagnee * dx / l : d.X;
                _conduite.CibleY = l > 0.0 ? d.Y + _dribbleDistanceGagnee * dy / l : d.Y;
            }
        }
    }

    /// <summary>
    /// R82 : Pfaute = borner(faute.base + faute.part_dos (si le tacle vient de dos, a = −1 dans R83) + faute.part_agressivite × A,
    /// faute.min, faute.max). A arrive dans le geste TACLER, en cran de 1 à 5 (contrôlé par ControleDesActions) : A = (cran − 3) / 2.
    /// </summary>
    public double ChanceDeFaute(int angle, long cran) =>
        Maths.Borner(_fauteBase + (angle == EstimationDuDuel.DeDos ? _fautePartDos : 0.0) + _fautePartAgressivite * ((cran - 3) / 2.0), _fauteMin, _fauteMax);

    /// <summary>
    /// R183 (lot « jeu ouvert », éteinte dans le jeu) : la même loi, la somme multipliée par ρ avant d'être bornée :
    /// borner((faute.base + faute.part_dos × [a = −1] + faute.part_agressivite × A) × ρ ; faute.min ; faute.max).
    /// « rho » absent (règle éteinte) : la loi de R82, au bit près. ρ = 1 (attributs égaux) : le même nombre, au bit près.
    /// </summary>
    public double ChanceDeFaute(int angle, long cran, double? rho) =>
        rho is double r
            ? Maths.Borner((_fauteBase + (angle == EstimationDuDuel.DeDos ? _fautePartDos : 0.0) + _fautePartAgressivite * ((cran - 3) / 2.0)) * r, _fauteMin, _fauteMax)
            : ChanceDeFaute(angle, cran);

    /// <summary>
    /// R183 : ρ = (1 − Pdef) / (1 − P_sit) du duel de ce pas quand la règle est allumée (compté, hors journal) ; rien quand
    /// elle est éteinte. Un seul exemplaire du calcul : <see cref="EstimationDuDuel.Rho"/>, que le duel prévu de la Décision lit aussi.
    /// </summary>
    private double? RhoDuRetard(EstimationDuDuel estimation)
    {
        if (!JeuOuvert.FauteDuRetard) return null;
        double rho = estimation.Rho;
        CompteursDuJeuOuvert c = CompteursDuJeuOuvert;
        c.FautesLues++;
        if (rho > 1.0) c.FautesPlusProbables++;
        else if (rho < 1.0) c.FautesMoinsProbables++;
        c.SommeDesRho += Maths.Arrondir(rho * 1000.0);
        return rho;
    }

    /// <summary>Lot « jeu ouvert » : les interrupteurs tels que le moteur les règle (la Physique ne lit que R183). Tous éteints dans le jeu.</summary>
    public InterrupteursDuJeuOuvert JeuOuvert { get; init; } = InterrupteursDuJeuOuvert.Eteints;

    /// <summary>Lot « jeu ouvert » : les compteurs hors journal (le même objet que celui de la Décision, si le moteur le donne).</summary>
    public CompteursDuJeuOuvert CompteursDuJeuOuvert { get; init; } = new();

    /// <summary>
    /// R82, R65 (ligne « faute »), R91, R93 : la faute du défenseur sur le porteur. Lignes, dans l'ordre de la précision
    /// de R82 : « duel » (déjà écrite), « faute », la fin de la conduite en cours, « ballon_mort » (issue « faute »). Le
    /// ballon est laissé au sol, à l'arrêt, aux pieds de la victime (R91). Coup franc à l'équipe de la victime, tiré par
    /// elle, au lieu de la faute, ou au point le plus proche de la limite de la surface du fautif si elle y est commise
    /// (pas de penalty avant l'étape 6). Pas de ligne « possession » : l'équipe de la victime l'a déjà.
    /// Chantier 5 : la faute d'un dribble seul (R172) passe par ici sans changement ; celle d'un duel aérien (R173) aussi,
    /// (x ; y) étant le point au sol du contact : le ballon y est posé au sol, à l'arrêt, et une ligne « possession » est
    /// écrite si l'équipe de la victime ne l'avait pas. « type » : pour le compteur (c), hors journal.
    /// </summary>
    private void CommettreLaFaute(EtatDuMatch etat, JoueurSurLeTerrain victime, JoueurSurLeTerrain fautif, double x, double y, List<Evenement> evenements,
        string type = CompteursDesContactsEtDuels.FauteDeTacle, bool deDos = false, bool enRetard = false, bool imprudent = false, bool retenue = false)
    {
        CompterLaFaute(etat, fautif, x, y, type);
        evenements.Add(LignesDesDuels.Faute(etat.Pas, fautif, victime, x, y, retenue));
        // Lot 15 (spécification, 3.6) : après la ligne « faute », le carton (R210), puis la sorte et le lieu (R202), le tireur (R207).
        // Règles éteintes : seuls des compteurs hors journal ; le coup franc d'avant, tiré par la victime.
        bool penalty = JugerLaFaute(etat, victime, fautif, x, y, type == CompteursDesContactsEtDuels.FauteAerienne, deDos, evenements, enRetard, imprudent);
        if (_conduite != null) FinirLaConduite(etat, x, y, evenements);
        _temporisation = null;
        _remiseAJouer = null;
        if (penalty)
        {
            (double pointX, double pointY) = PointDePenalty(etat, victime.Equipe);
            Mourir(etat, "faute", x, y, SortesDeRemise.Penalty, victime.Equipe, pointX, pointY, evenements, null,
                MeilleurTireur(etat, victime.Equipe, "tir", pointX, pointY) ?? victime);
        }
        else
        {
            (double lieuX, double lieuY) = LieuDuCoupFranc(etat.Longueur, SensDe(fautif.Equipe), x, y);
            Mourir(etat, "faute", x, y, "coup_franc", victime.Equipe, lieuX, lieuY, evenements, null, TireurDuCoupFranc(etat, victime, lieuX, lieuY));
        }
        // Lot 15 (R207, R208) : ce coup franc est né d'une faute (direct). Ni dans la trame ni dans le journal.
        if (_attente != null) _attente = _attente with { DeFaute = true };
        DonnerLaPossession(etat, victime.Equipe, evenements);
    }

    /// <summary>
    /// R65, ligne « faute », et précision de R82 : si (x ; y) est dans la surface de réparation de l'équipe fautive (de sens d'attaque « sensDeLEquipeFautive »)
    /// (limites comprises), le point le plus proche sur ses trois côtés tracés dans le terrain (la ligne de but n'en est
    /// pas un) ; sinon (x ; y). À égalité, le côté de devant, puis celui des y positifs. Pas de penalty avant l'étape 6.
    /// </summary>
    public static (double X, double Y) LieuDuCoupFranc(double longueur, int sensDeLEquipeFautive, double x, double y)
    {
        // u : la distance à la ligne de but de l'équipe fautive (Notations), celle qui défend cette surface.
        double u = longueur / 2.0 + sensDeLEquipeFautive * x;
        if (u > ProfondeurDeLaSurface || Maths.Absolu(y) > DemiLargeurDeLaSurface) return (x, y);
        double devant = ProfondeurDeLaSurface - u, haut = DemiLargeurDeLaSurface - y, bas = DemiLargeurDeLaSurface + y;
        if (devant <= haut && devant <= bas) return (sensDeLEquipeFautive * (ProfondeurDeLaSurface - longueur / 2.0), y);
        return haut <= bas ? (x, DemiLargeurDeLaSurface) : (x, -DemiLargeurDeLaSurface);
    }

    /// <summary>
    /// R84, après les duels du pas : un joueur éliminé ne bouge plus et ne tente rien, du pas du duel à son dernier pas
    /// d'élimination compris. « Ne bouge plus » : allure 0 dans R8, il freine au plus fort et s'arrête (proposition de la
    /// spécification, point 38) ; motif « elimine ». Un geste qu'il tente encore est refusé et compté. Il ne compte ni pour
    /// la course au ballon (R57), ni pour un contrôle (R58), ni pour une remise : pour la suite du pas il est traité comme
    /// un joueur qui ne décide rien (son intention est remplacée dans la liste rendue). Il compte dans les calculs des
    /// autres (pression, hors-jeu), comme un joueur figé. Sans joueur éliminé, rend la liste reçue, telle quelle.
    /// </summary>
    private IReadOnlyList<Intention> AppliquerLesEliminations(EtatDuMatch etat, IReadOnlyList<Intention> intentions, Geste?[] gestes, Deplacement?[] deplacements, List<Evenement> evenements)
    {
        Intention[]? effectives = null;
        for (int i = 0; i < intentions.Count; i++)
        {
            JoueurSurLeTerrain j = etat.Joueurs[i];
            if (!EstElimine(j.ElimineJusquAuPas, etat.Pas)) continue;
            if (gestes[i] is Geste g)
            {
                evenements.Add(Anomalie(etat.Pas, j, g.Nom, $"ce joueur est éliminé jusqu'au pas {j.ElimineJusquAuPas} : il ne tente aucun geste (R84)"));
                gestes[i] = null;
            }
            deplacements[i] = new Deplacement(j.X, j.Y, 0.0, ListeDActions.MotifElimine);
            effectives ??= intentions.ToArray();
            effectives[i] = new Intention(new Deplacement(j.X, j.Y, 0.0, null), null);
        }
        return effectives ?? intentions;
    }
}

/// <summary>
/// Compteurs hors journal des duels au sol d'un match ou d'une situation (R114, 2026-12-15 ; point 102 : un compteur,
/// pas de ligne de journal, format à confirmer par le CTO). Des signaux, jamais des cibles.
/// </summary>
public sealed class CompteursDesDuelsAuSol
{
    /// <summary>R114 : les TACLER sans objet, parce que le porteur visé frappait au même pas (ballon parti).</summary>
    public long TaclesSansObjet { get; set; }
}
