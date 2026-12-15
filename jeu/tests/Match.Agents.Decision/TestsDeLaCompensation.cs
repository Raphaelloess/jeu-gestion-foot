using System.Globalization;
using Jeu.Commande;
using Jeu.Commande.Commandes;
using Jeu.Donnees;
using Jeu.Match.Agents;
using Jeu.Match.Agents.Decision;
using Jeu.Match.Agents.Etat;
using Jeu.Match.Contrat;
using Jeu.Noyau;
using Xunit;

namespace Jeu.Tests.Decision;

/// <summary>
/// R106 et R107, « compenser un partenaire dépassé » (spécification, section J, texte récrit le 2026-12-15 par
/// design-tactique : lecture B du cas (e), sans mémoire ; S57 et sa variante « ligne » reposée ; S62 nouvelle).
/// Un test par règle et par test de sens (7, 9, 10 à 15). Les nombres attendus sont ceux de la sortie du programme
/// specs/moteur-de-match/calculs/compensation_tete_tir-sortie.txt (parties 1 et 1 bis), jamais relevés sur le moteur.
/// Positions : repère de A, qui défend le but en u = 0 ; dans le journal, x = u − 52,5 et y = −v (centimètres).
///
/// Quand une désignation est « faite au pas N » : la boucle l'écrit dans l'état à la fin du pas N, avec son pas N ; la
/// photo prise au début du pas N + 1 la montre. On lit donc les désignations dans les photos, par leur pas propre.
/// </summary>
public class TestsDeLaCompensation
{
    private const double Tolerance = 0.01;
    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    // R115 (2026-12-15) remplace le cas (e) de R106 par le cas (e) relu et choisit le désigné au temps d'accès au point de
    // cadrage : les tests de R106 se jouent R115 éteinte (« sansAcces », MoteurAgents.SansAccesAuPointDeCadrage) quand
    // ils décrivent le choix d'avant ; S57 et S62 relues avec R115 : TestsDeLAccesAuPointDeCadrage (test de sens 22).
    // Tâche 2.4 : « sansTete » éteint le jeu de tête (MoteurAgents.SansJeuDeTete), pour les empreintes d'avant.
    private static MoteurAgents Moteur(bool sansCompensation = false, bool sansTacle = false, Func<PhotoDeLInstant, IReadOnlyList<AnnonceDeDesignation>>? espion = null, bool sansAcces = false, bool sansTete = false) =>
        new(Moteurs.ReglagesTactiquesNonLus, null, espion) { SansCompensation = sansCompensation, SansTacleNiDribble = sansTacle, SansAccesAuPointDeCadrage = sansAcces, SansJeuDeTete = sansTete, SansTirDeRepli = sansTete };

    /// <summary>Une partie jouée : le journal, et les photos que la Décision a lues, rangées par leur pas (photo du pas p : état de la fin du pas p).</summary>
    private sealed record Partie(EntreeDuMatch Entree, List<LigneDuJournal> Lignes, SortedDictionary<long, PhotoDeLInstant> Photos, MoteurAgents Moteur)
    {
        public Trame[] Trames => Lignes.OfType<Trame>().ToArray();
        public string Empreinte => ((Fin)Lignes[^1]).Empreinte;
        public Evenement[] Duels => Lignes.OfType<Evenement>().Where(e => e.Genre == "duel").ToArray();

        /// <summary>Toutes les désignations de l'équipe A, une par pas où elle a été faite : (pas, numéro du défenseur désigné).</summary>
        public (long Pas, int? Defenseur)[] DesignationsDeA =>
            Photos.Values.Select(p => p.DesignationDeA).OfType<DesignationVue>()
                .GroupBy(d => d.Pas).Select(g => (g.Key, g.First().NumeroDuDefenseur)).OrderBy(d => d.Key).ToArray();
    }

    private static Partie Jouer(string situation, bool sansCompensation = false, bool sansTacle = false, bool sansAcces = false, bool sansTete = false)
    {
        var donnees = new DonneesDuJeu(Depot.Racine);
        EntreeDuMatch entree = CommandeSituation.Entree(donnees, Moteur(), donnees.LireSituation(situation), 1);
        var photos = new SortedDictionary<long, PhotoDeLInstant>();
        MoteurAgents moteur = Moteur(sansCompensation, sansTacle, p => { photos[p.Pas] = p; return null!; }, sansAcces, sansTete);
        return new Partie(entree, JournalDuMatch.Jouer(moteur, entree).Select(l => l.Ligne).ToList(), photos, moteur);
    }

    private static JoueurDeTrame J(Trame t, string equipe, int numero) => (equipe == "A" ? t.JoueursA : t.JoueursB).Single(j => j.Numero == numero);

    private static string Motif(Trame t, string equipe, int numero) => J(t, equipe, numero).ChampsAjoutes[0].Valeur.EnJson().Trim('"');

    private static (double U, double V) UV(Trame t, string equipe, int numero)
    {
        PointCm p = J(t, equipe, numero).Position;
        return ((p.X + 5250) / 100.0, -p.Y / 100.0);
    }

    private static JoueurVu Vu(PhotoDeLInstant photo, string equipe, int numero) => photo.Joueurs.Single(j => j.Equipe == equipe && j.Numero == numero);

    private static void Proche((double U, double V) attendu, (double U, double V) obtenu, string quoi) =>
        Assert.True(Math.Abs(attendu.U - obtenu.U) <= Tolerance && Math.Abs(attendu.V - obtenu.V) <= Tolerance,
            $"{quoi} : attendu ({attendu.U} ; {attendu.V}), obtenu ({obtenu.U} ; {obtenu.V}) (à 0,01 près).");

    /// <summary>
    /// Le pas à partir duquel le joueur est posé sur le point (u ; v) jusqu'au dernier pas photographié (positions exactes
    /// de l'état, à 1e-9 m près ; le programme compte de même). Rien s'il n'y est pas au dernier.
    /// </summary>
    private static long? PoseAuPas(Partie p, string equipe, int numero, double u, double v)
    {
        bool Sur(PhotoDeLInstant ph)
        {
            JoueurVu j = Vu(ph, equipe, numero);
            return Math.Abs(j.X + 52.5 - u) <= 1e-9 && Math.Abs(-j.Y - v) <= 1e-9;
        }
        PhotoDeLInstant[] ph = p.Photos.Values.ToArray();
        if (!Sur(ph[^1])) return null;
        int k = ph.Length - 1;
        while (k > 0 && Sur(ph[k - 1])) k--;
        return ph[k].Pas;
    }

    private static string Liste((long Pas, int? Defenseur)[] d) =>
        string.Join(", ", d.Select(x => $"pas {x.Pas} : A{x.Defenseur?.ToString(Invariant) ?? "personne"}"));

    // ------------------------------------------------------------------ garde commune aux tests 7, 10 et 11 (tour 2 du 2026-12-15)

    /// <summary>
    /// Garde commune (tour 2 du 2026-12-15) : S57, S62 et leurs variantes « sans-compensation » et « seul » sont écrites
    /// sans tacle possible (« tacle » 0 pour A4 et A6, « dribble » 100 pour B9 : la chance estimée de R83 vaut au plus 0,15,
    /// sous le seuil le plus bas de R80, 0,30). On vérifie d'abord que la photo porte bien ces attributs, puis qu'aucune
    /// ligne « duel » ni « faute » n'apparaît sur les 40 pas : sinon la mise en place n'est pas lue, et le test échoue là,
    /// avant de comparer les désignations.
    /// </summary>
    private static void SansTaclePossible(Partie p, params int[] defenseurs)
    {
        PhotoDeLInstant depart = p.Photos[0];
        foreach (int n in defenseurs)
            Assert.True(Vu(depart, "A", n).Attribut("tacle") == 0, $"A{n} devrait avoir « tacle » 0 dans la situation (mise en place « sans tacle possible »).");
        Assert.True(Vu(depart, "B", 9).Attribut("dribble") == 100, "B9 devrait avoir « dribble » 100 dans la situation (mise en place « sans tacle possible »).");
        Evenement[] interdits = p.Lignes.OfType<Evenement>().Where(e => e.Genre is "duel" or "faute").ToArray();
        Assert.True(interdits.Length == 0, "Garde « sans tacle possible » : lignes " + string.Join(", ", interdits.Select(e => $"« {e.Genre} » au pas {e.Pas}")) + " ; la mise en place n'est pas lue.");
        Assert.Equal(40, p.Trames[^1].Pas);
    }

    /// <summary>Le défenseur désigné de A pas par pas, de 1 à 39 (photo du pas p : la désignation en place à la fin du pas p).</summary>
    private static int?[] DesigneParPas(Partie p) =>
        Enumerable.Range(1, 39).Select(k => p.Photos[k].DesignationDeA?.NumeroDuDefenseur).ToArray();

    private static string ListeParPas(int?[] d) =>
        string.Join(", ", d.Select((n, k) => $"{k + 1}:A{n?.ToString(Invariant) ?? "-"}"));

    // ------------------------------------------------------------------ test de sens 10 : S62, le relais en course

    [Fact(DisplayName = "R106, test de sens 10, S62 « compensation-en-course » jouée R115 éteinte (MoteurAgents.SansAccesAuPointDeCadrage ; R115 allumée, A4 est désigné dès le pas 2 : TestsDeLAccesAuPointDeCadrage, test de sens 22) (sans tacle possible, tour 2 du 15) : aucune ligne duel ni faute sur les 40 pas ; A6 désigné au pas 1 ; rien aux pas 2 et 3 (A6 dépassé, personne d'autre à portée) ; A4 désigné au pas 4, cas (e), puis aux pas 9, 14, … 39, jamais A6 ; au pas 40, A4 posé en (44,5 ; 0) depuis le pas 17, motif « cadrage », A6 en (45,25 ; 1,5) depuis le pas 20, motif « couverture » (programme, partie 1 bis)")]
    public void Test10_S62_RelaisEnCourse()
    {
        Partie p = Jouer("s62", sansAcces: true);
        SansTaclePossible(p, 4, 6);
        (long, int?)[] attendues = { (1, 6), (4, 4), (9, 4), (14, 4), (19, 4), (24, 4), (29, 4), (34, 4), (39, 4) };
        Assert.True(attendues.SequenceEqual(p.DesignationsDeA), "Désignations obtenues : " + Liste(p.DesignationsDeA));
        // Pas 2 et 3 : A6 est dépassé dans l'état (u > uP + 1), mais personne d'autre n'est candidat : rien n'est refait.
        Assert.Equal(1L, p.Photos[3].DesignationDeA!.Pas);
        Trame[] t = p.Trames;
        Proche((44.5, 0.0), UV(t[^1], "A", 4), "A4 au pas 40");
        Proche((45.25, 1.5), UV(t[^1], "A", 6), "A6 au pas 40");
        Assert.Equal(("cadrage", "couverture"), (Motif(t[^1], "A", 4), Motif(t[^1], "A", 6)));
        Assert.Equal(17L, PoseAuPas(p, "A", 4, 44.5, 0.0));
        Assert.Equal(20L, PoseAuPas(p, "A", 6, 45.25, 1.5));
        Assert.Equal(1L, p.Moteur.CompteursDeLaCompensation!.Relais);
    }

    [Fact(DisplayName = "R106, test de sens 10, variante S62 « sans-compensation » (R106, R107 et R115 éteintes par la clé « regles_eteintes » ; sans tacle possible) : aucune ligne duel ni faute ; désigné pas par pas comme le programme : A6 aux pas 1 à 25, A4 aux pas 26 à 35, A6 à partir du pas 36 (A4 n'est donc pas désigné au pas 4) ; au pas 40, A4 en (44,69 ; 0,39), motif « couverture », A6 en (45,06 ; 1,11), motif « cadrage », aucun des deux posé ; même empreinte que S62 joué avec MoteurAgents.SansCompensation et SansAccesAuPointDeCadrage")]
    public void Test10_S62_SansCompensation()
    {
        Partie p = Jouer("s62-sans-compensation");
        SansTaclePossible(p, 4, 6);
        // Le programme ne liste que les pas où le désigné change (pas 1 : A6 ; pas 26 : A4 ; pas 36 : A6) : on compare le
        // désigné à chaque pas.
        int?[] attendu = Enumerable.Range(1, 39).Select(k => (int?)(k < 26 ? 6 : k < 36 ? 4 : 6)).ToArray();
        int?[] obtenu = DesigneParPas(p);
        Assert.True(attendu.SequenceEqual(obtenu), "Désigné pas par pas : " + ListeParPas(obtenu));
        Assert.Equal((1L, (int?)6), p.DesignationsDeA[0]);
        Assert.DoesNotContain(p.DesignationsDeA, d => d.Pas == 4);
        Trame[] t = p.Trames;
        Proche((44.69, 0.39), UV(t[^1], "A", 4), "A4 au pas 40");
        Proche((45.06, 1.11), UV(t[^1], "A", 6), "A6 au pas 40");
        Assert.Equal(("couverture", "cadrage"), (Motif(t[^1], "A", 4), Motif(t[^1], "A", 6)));
        Assert.Null(PoseAuPas(p, "A", 4, 45.25, 1.5));
        Assert.Null(PoseAuPas(p, "A", 6, 44.5, 0.0));
        Assert.Equal(p.Empreinte, Jouer("s62", sansCompensation: true, sansAcces: true).Empreinte);
        Assert.Equal(0L, p.Moteur.CompteursDeLaCompensation!.Relais);
    }

    // ------------------------------------------------------------------ test de sens 11 : S62 « seul »

    [Fact(DisplayName = "R106, test de sens 11, S62 « seul » (sans A4 ; sans tacle possible, tour 2 du 15) : aucune ligne duel ni faute sur les 40 pas ; A6, dépassé dès le pas 2, reste désigné faute de mieux, aux pas 1, 6, 11, … 36 et à aucun autre pas ; désigné à chacun des 39 pas photographiés")]
    public void Test11_S62_Seul()
    {
        Partie p = Jouer("s62-seul");
        SansTaclePossible(p, 6);
        (long, int?)[] attendues = Enumerable.Range(0, 8).Select(k => (1L + 5L * k, (int?)6)).ToArray();
        Assert.True(attendues.SequenceEqual(p.DesignationsDeA), "Désignations obtenues : " + Liste(p.DesignationsDeA));
        Assert.All(DesigneParPas(p), n => Assert.Equal(6, n));
        // A6 est bien dépassé dans l'état du pas 1 (la variante teste « faute de mieux »).
        PhotoDeLInstant ph = p.Photos[1];
        Assert.True(Vu(ph, "A", 6).X > Vu(ph, "B", 9).X + 1.0);
        Assert.Equal(0L, p.Moteur.CompteursDeLaCompensation!.Relais);
    }

    // ------------------------------------------------------------------ test de sens 7 : S57

    [Fact(DisplayName = "R106, test de sens 7, S57 « compensation-depasse » (sans tacle possible, tour 2 du 15) : aucune ligne duel ni faute sur les 40 pas ; A4 est désigné aux huit désignations, pas 1, 6, 11, … 36, jamais A6 (dépassé au pas 1, puis couvreur écarté aux désignations de période) ; au pas 40, A4 posé en (38 ; 0), motif « cadrage », A6 en (38,5 ; 1,5), motif « couverture », tous deux depuis le pas 17 (programme, partie 1)")]
    public void Test7_S57()
    {
        Partie p = Jouer("s57");
        SansTaclePossible(p, 4, 6);
        (long, int?)[] attendues = Enumerable.Range(0, 8).Select(k => (1L + 5L * k, (int?)4)).ToArray();
        Assert.True(attendues.SequenceEqual(p.DesignationsDeA), "Désignations obtenues : " + Liste(p.DesignationsDeA));
        Assert.All(DesigneParPas(p), n => Assert.Equal(4, n));
        Trame[] t = p.Trames;
        Proche((38.0, 0.0), UV(t[^1], "A", 4), "A4 au pas 40");
        Proche((38.5, 1.5), UV(t[^1], "A", 6), "A6 au pas 40");
        Assert.Equal(("cadrage", "couverture"), (Motif(t[^1], "A", 4), Motif(t[^1], "A", 6)));
        Assert.Equal(17L, PoseAuPas(p, "A", 4, 38.0, 0.0));
        Assert.Equal(17L, PoseAuPas(p, "A", 6, 38.5, 1.5));
        // Dans l'état du pas 10, A6 n'est plus dépassé (u 40,49 au pas 11 selon le programme) : c'est bien l'écart du
        // couvreur qui le tient hors du choix, pas le rang de R106.
        Assert.Contains(p.Photos.Values.Where(ph => ph.Pas >= 1 && ph.Pas <= 35), ph => Vu(ph, "A", 6).X + 52.5 <= 41.0);
    }

    [Fact(DisplayName = "R106, test de sens 7, variante S57 « sans-compensation » (R106, R107 et R115 éteintes ; sans tacle possible, tour 2 du 15) : aucune ligne duel ni faute ; A6, le plus proche, est désigné au pas 1 et à chacun des pas suivants ; au pas 40, A6 posé en (38 ; 0) depuis le pas 18, motif « cadrage », A4 posé en (38,5 ; 1,5) depuis le pas 17, motif « couverture » (programme, partie 1) ; même empreinte que S57 joué avec MoteurAgents.SansCompensation et SansAccesAuPointDeCadrage")]
    public void Test7_S57_SansCompensation()
    {
        Partie p = Jouer("s57-sans-compensation");
        SansTaclePossible(p, 4, 6);
        Assert.Equal((1L, (int?)6), p.DesignationsDeA[0]);
        // Le programme ne liste que les changements (« pas 1 : A6 ») : A6 est donc le désigné à chaque pas.
        Assert.All(DesigneParPas(p), n => Assert.Equal(6, n));
        Trame[] t = p.Trames;
        Proche((38.0, 0.0), UV(t[^1], "A", 6), "A6 au pas 40");
        Proche((38.5, 1.5), UV(t[^1], "A", 4), "A4 au pas 40");
        Assert.Equal(("cadrage", "couverture"), (Motif(t[^1], "A", 6), Motif(t[^1], "A", 4)));
        Assert.Equal(18L, PoseAuPas(p, "A", 6, 38.0, 0.0));
        Assert.Equal(17L, PoseAuPas(p, "A", 4, 38.5, 1.5));
        Assert.Equal(p.Empreinte, Jouer("s57", sansCompensation: true, sansAcces: true).Empreinte);
    }

    // ------------------------------------------------------------------ test de sens 9 : S57 « ligne »

    [Fact(DisplayName = "R107, test de sens 9, S57 « ligne » : A4, membre de la ligne, 11 m plus haut que le ballon, court des pas 1 à 24 (allure 1, motif « alignement » gardé : R107 ne change que l'allure, tour 2 du 15), est à hauteur du ballon (u ≤ 30) à la fin du pas 24, lancé à 6,00 m/s, puis finit à l'allure de R28 et se pose en (27 ; 5) au pas 33 ; sans R107 : à hauteur du ballon à la fin du pas 28, à 4,90 m/s, posé au pas 37 (programme, partie 1, variante « ligne ») ; motif « alignement » à tous les pas dans les deux cas, jamais « retour »")]
    public void Test9_S57_Ligne()
    {
        foreach ((string situation, long hauteur, double vitesse, long pose, bool court) in new[]
                 { ("s57-ligne", 24L, 6.00, 33L, true), ("s57-ligne-sans-compensation", 28L, 4.90, 37L, false) })
        {
            Partie p = Jouer(situation);
            double ub = p.Photos[0].Ballon.X + 52.5;
            Assert.Equal(30.0, ub, 9);
            PhotoDeLInstant premier = p.Photos.Values.First(ph => ph.Pas >= 1 && Vu(ph, "A", 4).X + 52.5 <= ub);
            Assert.Equal(hauteur, premier.Pas);
            JoueurVu a4 = Vu(premier, "A", 4);
            Assert.Equal(vitesse, Math.Sqrt(a4.Vx * a4.Vx + a4.Vy * a4.Vy), 2);
            Assert.Equal(pose, PoseAuPas(p, "A", 4, 27.0, 5.0));
            Trame[] t = p.Trames;
            for (int k = 1; k < t.Length; k++)
                Assert.Equal("alignement", Motif(t[k], "A", 4));
            Assert.DoesNotContain(p.DesignationsDeA, d => d.Defenseur != null);
            // Le compteur se calcule sur les conditions 1 à 5 de R107, jamais sur un motif : un joueur-pas par pas couru.
            Assert.Equal(court ? hauteur : 0L, p.Moteur.CompteursDeLaCompensation!.JoueursPasDeRetourDeLigne);
        }
    }

    // ------------------------------------------------------------------ tests unitaires sur une photo (12, 13, 14)

    /// <summary>
    /// Une Décision construite comme la boucle le fait pour une situation (B9 figé ; postes et lignes imposées de la
    /// situation). R115 y est éteinte : ces tests sur une photo décrivent le cas (e) et le cas (d) de R106 (R115 les remplace ;
    /// ses propres tests sur une photo : TestsDeLAccesAuPointDeCadrage).
    /// </summary>
    private static DecisionDesJoueurs Decision(Partie p, IReadOnlyList<LigneImposee>? lignes = null, bool sansCompensation = false, PosteImpose[]? postes = null) =>
        new(new LecteurDeReglages(p.Entree.ReglagesMoteur), 105.0, 68.0,
            new[] { new EquipeDeDecision("A", p.Entree.Equipes.A.Tactique), new EquipeDeDecision("B", p.Entree.Equipes.B.Tactique) },
            postes ?? Array.Empty<PosteImpose>(), new[] { ("B", 9) }, lignes) { SansCompensation = sansCompensation, SansAccesAuPointDeCadrage = true };

    /// <summary>
    /// La photo du début de S57 (B9 porteur figé en u = 40 ; A4 en (34 ; 2), à 6,32 m, côté but), A6 placé en u donné à
    /// v = 1, avec une désignation en place : A6, faite au pas « designeAuPas ».
    /// </summary>
    private static PhotoDeLInstant S57Avec(Partie s57, double uDeA6, long pas, long designeAuPas)
    {
        PhotoDeLInstant photo = s57.Photos[0];
        return photo with
        {
            Pas = pas,
            Joueurs = photo.Joueurs.Select(j => j.Equipe == "A" && j.Numero == 6 ? j with { X = uDeA6 - 52.5, Y = -1.0, Vx = 0.0, Vy = 0.0 } : j).ToArray(),
            DesignationDeA = new DesignationVue(designeAuPas, 9, 6, DesignationDuDefenseur.Cadrage, null),
        };
    }

    [Fact(DisplayName = "R106, test de sens 12, borne (photo) : porteur en u = 40, compensation.marge 1 m ; le défenseur désigné A6 en u = 41,00, A4 non dépassé à portée : pas de cas (e), rien n'est annoncé ; A6 en u = 41,01 : cas (e), A4 est désigné au pas même ; R106 éteinte : rien")]
    public void Test12_Borne()
    {
        Partie s57 = Jouer("s57");
        PhotoDeLInstant depart = s57.Photos[0];
        Assert.Equal(40.0, Vu(depart, "B", 9).X + 52.5, 12);
        Assert.Equal(1.0, new LecteurDeReglages(s57.Entree.ReglagesMoteur).Demander("compensation.marge"));

        Decision(s57).Preparer(S57Avec(s57, 41.00, 0, 0), out IReadOnlyList<AnnonceDeDesignation> aLaBorne);
        Assert.Empty(aLaBorne);

        DecisionDesJoueurs d = Decision(s57);
        Assert.False(d.EstDepasse(S57Avec(s57, 41.00, 0, 0), Vu(S57Avec(s57, 41.00, 0, 0), "A", 6), Vu(depart, "B", 9)));
        Assert.True(d.EstDepasse(S57Avec(s57, 41.01, 0, 0), Vu(S57Avec(s57, 41.01, 0, 0), "A", 6), Vu(depart, "B", 9)));

        Decision(s57).Preparer(S57Avec(s57, 41.01, 0, 0), out IReadOnlyList<AnnonceDeDesignation> auDela);
        AnnonceDeDesignation relais = Assert.Single(auDela);
        Assert.Equal("A", relais.Equipe);
        Assert.Equal(1L, relais.Designation!.Pas);
        Assert.Equal(4, relais.Designation.NumeroDuDefenseur);

        Decision(s57, sansCompensation: true).Preparer(S57Avec(s57, 41.01, 0, 0), out IReadOnlyList<AnnonceDeDesignation> eteinte);
        Assert.Empty(eteinte);
    }

    [Fact(DisplayName = "R106, test de sens 13, pas de mémoire (photo) : deux Décisions, l'une qui a vu A6 désigné alors qu'il n'était pas dépassé (u 41,00), l'autre qui l'a vu dépassé (u 43, A4 désigné à sa place) ; sur la même photo suivante (A6 désigné, dépassé en u 41,01), elles annoncent la même désignation : A4")]
    public void Test13_PasDeMemoire()
    {
        Partie s57 = Jouer("s57");
        DecisionDesJoueurs non = Decision(s57), oui = Decision(s57);
        non.Preparer(S57Avec(s57, 41.00, 0, 0), out IReadOnlyList<AnnonceDeDesignation> h1);
        oui.Preparer(S57Avec(s57, 43.00, 0, 0), out IReadOnlyList<AnnonceDeDesignation> h2);
        Assert.Empty(h1);
        Assert.Equal(4, Assert.Single(h2).Designation!.NumeroDuDefenseur);

        PhotoDeLInstant suivante = S57Avec(s57, 41.01, 1, 0);
        non.Preparer(suivante, out IReadOnlyList<AnnonceDeDesignation> a1);
        oui.Preparer(suivante, out IReadOnlyList<AnnonceDeDesignation> a2);
        Assert.Equal(a1, a2);
        Assert.Equal(new AnnonceDeDesignation("A", new DesignationVue(2, 9, 4, Assert.Single(a1).Designation!.Option, Assert.Single(a1).Designation!.NumeroDuPartenaireX)), Assert.Single(a2));
    }

    [Fact(DisplayName = "R107, test de sens 14, pas à hauteur (photo de S57 « ligne ») : A4, membre de la ligne, cible (27 ; 5) derrière le ballon ; en u = uB exactement : allure de R28 (0,7) et motif « alignement » ; en u = uB + 0,01 : allure 1 et le même motif « alignement » (R107 ne change que l'allure, tour 2 du 15), même cible ; R107 éteinte : 0,7 et « alignement »")]
    public void Test14_PasAHauteur()
    {
        Partie ligne = Jouer("s57-ligne");
        PhotoDeLInstant photo = ligne.Photos[1];
        int sens = photo.SensDe("A");
        Assert.Equal(1, sens);
        double xb = photo.Ballon.X;
        // Comme le fichier s57-ligne : A3 posté en (27 ; −10), A4 en (41 ; 5) ; ligne A3-A4, menée par A3.
        var postes = new[] { new PosteImpose("A", 3, 27.0 - 52.5, 10.0), new PosteImpose("A", 4, 41.0 - 52.5, -5.0) };
        var lignes = new[] { new LigneImposee("A", new[] { Vu(photo, "A", 3).Emplacement!.Value, Vu(photo, "A", 4).Emplacement!.Value }, Vu(photo, "A", 3).Emplacement) };

        Deplacement Decide(double x, bool sansCompensation = false)
        {
            PhotoDeLInstant p = photo with { Joueurs = photo.Joueurs.Select(j => j.Equipe == "A" && j.Numero == 4 ? j with { X = x } : j).ToArray() };
            return Decision(ligne, lignes, sansCompensation, postes).Decider(p, Vu(p, "A", 4), Hasard.Flux(1, "decision")).Deplacement;
        }

        Deplacement aHauteur = Decide(xb), auDessus = Decide(xb + 0.01), eteinte = Decide(xb + 0.01, sansCompensation: true);
        Assert.Equal((27.0, 5.0), (Math.Round(auDessus.CibleX + 52.5, 9), Math.Round(-auDessus.CibleY, 9)));
        Assert.Equal((0.7, "alignement"), (aHauteur.Allure, aHauteur.Motif));
        Assert.Equal((1.0, "alignement"), (auDessus.Allure, auDessus.Motif));
        Assert.Equal(aHauteur.Motif, auDessus.Motif);
        Assert.Equal((0.7, "alignement"), (eteinte.Allure, eteinte.Motif));
        Assert.Equal((eteinte.CibleX, eteinte.CibleY), (auDessus.CibleX, auDessus.CibleY));
    }

    [Fact(DisplayName = "R107, test de sens 15 (tour 2 du 15), le couvreur de la ligne reste couvreur (photo de S57) : A6, membre de la ligne, choisi couvreur par R79 de A4 désigné, en (40,8 ; 1), plus haut que le ballon (u 40) mais pas dépassé, cible de couverture derrière le ballon : allure 1 et motif « couverture », même cible que R107 éteinte (allure 0,7) ; sur l'état suivant (A6 au motif « couverture »), à la désignation de période du pas 6, la Décision l'écarte comme couvreur et garde A4 ; avec le motif « retour » du premier code, A6 aurait été désigné à sa place")]
    public void Test15_LeCouvreurDeLaLigneResteCouvreur()
    {
        Partie s57 = Jouer("s57");
        // A3 pris dans S57 « ligne » (même équipe, même tactique), posté ici en (38 ; −10) : meneur de la ligne, sous le
        // ballon et hors du rayon de sortie (10,2 m). A6 membre de la ligne : R79 ne lui change que v, son u reste celui
        // du meneur (38), derrière le ballon.
        JoueurVu a3 = Vu(Jouer("s57-ligne").Photos[0], "A", 3) with { X = 38.0 - 52.5, Y = 10.0, Vx = 0.0, Vy = 0.0, Motif = null };
        var postes = new[] { new PosteImpose("A", 3, 38.0 - 52.5, 10.0), new PosteImpose("A", 4, 34.0 - 52.5, -2.0), new PosteImpose("A", 6, 43.0 - 52.5, -1.0) };
        var lignes = new[] { new LigneImposee("A", new[] { a3.Emplacement!.Value, Vu(s57.Photos[0], "A", 6).Emplacement!.Value }, a3.Emplacement) };
        // A4 désigné au pas 1 (S57Avec met A6 désigné : on le remplace) ; A6 en (40,8 ; 1), 0,8 m plus haut que le porteur :
        // pas dépassé (marge 1 m), et le plus près de lui. La course se lit sur la photo du pas 2 (le pas 3 n'est pas une
        // désignation de période) ; la lecture du couvreur, sur celle du pas 5 (le pas 6 en est une).
        var a4Designe = new DesignationVue(1, 9, 4, DesignationDuDefenseur.Cadrage, null);
        PhotoDeLInstant AvecA3(PhotoDeLInstant ph) =>
            ph with { Joueurs = ph.Joueurs.Append(a3).OrderBy(j => j.Equipe, StringComparer.Ordinal).ThenBy(j => j.Numero).ToArray(), DesignationDeA = a4Designe };
        PhotoDeLInstant photo = AvecA3(S57Avec(s57, 40.8, 2, 1)), periode = AvecA3(S57Avec(s57, 40.8, 5, 1));
        PhotoDeLInstant AvecMotif(string? motif) =>
            periode with { Joueurs = periode.Joueurs.Select(j => j.Equipe == "A" && j.Numero == 6 ? j with { Motif = motif } : j).ToArray() };

        (Deplacement Dep, DecisionDesJoueurs D) Decide(PhotoDeLInstant ph, bool sansCompensation = false)
        {
            DecisionDesJoueurs d = Decision(s57, lignes, sansCompensation, postes);
            d.Preparer(ph);
            return (d.Decider(ph, Vu(ph, "A", 6), Hasard.Flux(1, "decision")).Deplacement, d);
        }

        (Deplacement court, DecisionDesJoueurs dCourt) = Decide(photo);
        (Deplacement eteinte, _) = Decide(photo, sansCompensation: true);
        Assert.Equal("couverture", eteinte.Motif);
        Assert.True(eteinte.CibleX + 52.5 <= 40.0, $"La cible de couverture de A6 devrait être derrière le ballon (u {eteinte.CibleX + 52.5}).");
        Assert.True(eteinte.Allure < 1.0);
        Assert.Equal((1.0, "couverture"), (court.Allure, court.Motif));
        Assert.Equal((eteinte.CibleX, eteinte.CibleY), (court.CibleX, court.CibleY));
        Assert.Equal(1L, dCourt.CompteursDeLaCompensation.JoueursPasDeRetourDeLigne);

        // L'état suivant porte le motif décidé : à la désignation de période (pas 6), A4 peut rester désigné, son couvreur
        // A6 est écarté (R106, cas (d)), bien qu'il soit le plus près du porteur.
        Decision(s57, lignes, postes: postes).Preparer(AvecMotif(court.Motif), out IReadOnlyList<AnnonceDeDesignation> lu);
        AnnonceDeDesignation garde = Assert.Single(lu);
        Assert.Equal((6L, (int?)4), (garde.Designation!.Pas, garde.Designation.NumeroDuDefenseur));
        // Témoin : avec le motif « retour » que le premier code écrivait, A6 n'était plus lu comme couvreur et prenait la place.
        Decision(s57, lignes, postes: postes).Preparer(AvecMotif(ListeDActions.MotifRetour), out IReadOnlyList<AnnonceDeDesignation> temoin);
        Assert.Equal(6, Assert.Single(temoin).Designation!.NumeroDuDefenseur);
    }

    [Fact(DisplayName = "R107, test de sens 15 (tour 2 du 15), le fermeur de la ligne reste fermeur (photo de S50 « ballon-bas ») : A4 et A5, membres de la ligne en u = 8, plus haut que le ballon (u 6), cibles de fermeur de R100 en u = 5 : allure 1 et motif « fermeture_axe », mêmes cibles et même motif que R107 éteinte ; R107 compte deux joueurs-pas")]
    public void Test15_LeFermeurDeLaLigneResteFermeur()
    {
        Partie p = Jouer("s50-ballon-bas");
        PhotoDeLInstant photo = p.Photos[0];
        // Comme le fichier s50-ballon-bas : A4 posté en (8 ; −3), A5 en (8 ; 3), ligne A4-A5 menée par A4 ; B9 figé.
        var postes = new[] { new PosteImpose("A", 4, 8.0 - 52.5, 3.0), new PosteImpose("A", 5, 8.0 - 52.5, -3.0) };
        var lignes = new[] { new LigneImposee("A", new[] { Vu(photo, "A", 4).Emplacement!.Value, Vu(photo, "A", 5).Emplacement!.Value }, Vu(photo, "A", 4).Emplacement) };
        Assert.Equal(6.0, photo.Ballon.X + 52.5, 9);
        DecisionDesJoueurs allumee = Decision(p, lignes, postes: postes), eteinte = Decision(p, lignes, sansCompensation: true, postes: postes);
        allumee.Preparer(photo);
        eteinte.Preparer(photo);
        foreach (int n in new[] { 4, 5 })
        {
            Assert.Equal(8.0, Vu(photo, "A", n).X + 52.5, 9);
            Deplacement d = allumee.Decider(photo, Vu(photo, "A", n), Hasard.Flux(1, "decision")).Deplacement;
            Deplacement e = eteinte.Decider(photo, Vu(photo, "A", n), Hasard.Flux(1, "decision")).Deplacement;
            Assert.Equal((1.0, "fermeture_axe"), (d.Allure, d.Motif));
            Assert.Equal(5.0, d.CibleX + 52.5, 2);
            Assert.Equal((e.CibleX, e.CibleY, e.Motif), (d.CibleX, d.CibleY, d.Motif));
        }
        Assert.Equal(2L, allumee.CompteursDeLaCompensation.JoueursPasDeRetourDeLigne);
        Assert.Equal(0L, eteinte.CompteursDeLaCompensation.JoueursPasDeRetourDeLigne);
    }

    // ------------------------------------------------------------------ la valeur

    [Fact(DisplayName = "R106 : compensation.marge est lue dans agents.json (1 m, sans source, point 72) ; une valeur négative est refusée au chargement des réglages")]
    public void LaMarge()
    {
        Partie s57 = Jouer("s57");
        var lecteur = new LecteurDeReglages(s57.Entree.ReglagesMoteur);
        Assert.Equal(1.0, new ReglagesDeLaCompensation(lecteur).Marge);
        // Cas limite 1 de R106 : 0 est accepté (dépassé dès qu'il est plus haut que le porteur), une valeur négative non.
        static ReglagesDuMoteur Seule(double v) => new(new[] { KeyValuePair.Create("compensation.marge", v) });
        Assert.Equal(0.0, new ReglagesDeLaCompensation(new LecteurDeReglages(Seule(0.0))).Marge);
        Exception e = Assert.ThrowsAny<Exception>(() => new ReglagesDeLaCompensation(new LecteurDeReglages(Seule(-0.5))));
        Assert.Contains("compensation.marge", e.Message);
    }

    // ------------------------------------------------------------------ non-régression : l'interrupteur

    private static Valeur ReferencesAvant() =>
        Valeur.LireJson(File.ReadAllText(Depot.Chemin("tests", "references", "empreintes-avant-compensation.json")));

    [Fact(DisplayName = "Interrupteur R106-R107 (hors du fichier de réglages), situations : R106 et R107 éteintes (MoteurAgents.SansCompensation, avec R115 éteinte aussi, SansAccesAuPointDeCadrage, et le jeu de tête de la tâche 2.4, SansJeuDeTete), les 114 situations d'avant la tâche retrouvent leur empreinte (tests/references/empreintes-avant-compensation.json, relevées avant le code, graine 1) ; le jeu ne règle jamais l'interrupteur")]
    public void Interrupteur_Situations()
    {
        Assert.False(new MoteurAgents(Moteurs.ReglagesTactiquesNonLus).SansCompensation);
        Valeur situations = ReferencesAvant().Chercher("situations")!;
        Assert.Equal(114, situations.Champs.Count);
        var ecarts = new List<string>();
        foreach (Champ c in situations.Champs)
        {
            string obtenue = Jouer(c.Nom, sansCompensation: true, sansAcces: true, sansTete: true).Empreinte;
            if (obtenue != c.Valeur.EnTexte()) ecarts.Add($"{c.Nom} : {c.Valeur.EnTexte()} attendue, {obtenue} obtenue");
        }
        Assert.True(ecarts.Count == 0, "Situations changées avec R106 et R107 éteintes : " + string.Join(" ; ", ecarts));
    }

    [Theory(DisplayName = "Interrupteur R106-R107, matchs : éteintes (avec R115 et le jeu de tête de la tâche 2.4 éteints aussi), les matchs des graines 1, 42, 43, 2026 et 18 retrouvent l'empreinte d'avant (a31f.2919.28da pour la 42, e392.8343.3336 pour la 18), et les trois compteurs restent à 0 ; allumées, le match a une autre empreinte. Avec SansTacleNiDribble, qui éteint aussi R106 et R107 (pas R115), voir TestsDuTacleEtDuDribble.Interrupteur_Matchs (23da.9090.8cd2, bb27.28cf.bbce)")]
    [InlineData(1L)]
    [InlineData(42L)]
    [InlineData(43L)]
    [InlineData(2026L)]
    [InlineData(18L)]
    public void Interrupteur_Matchs(long graine)
    {
        string attendue = ReferencesAvant().Chercher("graines")!.Chercher(graine.ToString(Invariant))!.EnTexte();
        if (graine == 42) Assert.Equal("a31f.2919.28da", attendue);
        if (graine == 18) Assert.Equal("e392.8343.3336", attendue);
        EntreeDuMatch entree = PreparationDuMatch.Preparer(Depot.Racine, "agents", "base").Entree(graine, false);
        MoteurAgents eteint = Moteur(sansCompensation: true, sansAcces: true, sansTete: true);
        Assert.Equal(attendue, ((Fin)JournalDuMatch.Jouer(eteint, entree).Last().Ligne).Empreinte);
        CompteursDeLaCompensation c = eteint.CompteursDeLaCompensation!;
        Assert.Equal((0L, 0L, 0L), (c.Relais, c.RangDecisif, c.JoueursPasDeRetourDeLigne));
        if (graine == 42 || graine == 18) Assert.NotEqual(attendue, ((Fin)JournalDuMatch.Jouer(Moteur(), entree).Last().Ligne).Empreinte);
    }

    [Fact(DisplayName = "R106-R107 : SansTacleNiDribble éteint aussi R106 et R107 (choix de tech-moteur-ia : il promet le moteur d'avant la tâche 2.3c) ; sur S62, il donne la même empreinte avec et sans SansCompensation")]
    public void SansTacleEteintAussiLaCompensation()
    {
        Assert.Equal(Jouer("s62", sansTacle: true).Empreinte, Jouer("s62", sansCompensation: true, sansTacle: true).Empreinte);
        Assert.Equal(0L, Jouer("s62", sansTacle: true).Moteur.CompteursDeLaCompensation!.Relais);
    }

    // ------------------------------------------------------------------ les compteurs de ./simu match

    [Fact(DisplayName = "./simu match : la ligne « Retours de ligne en course (R107) » suit les lignes de R115 ; la graine 18 donne 12066 joueurs-pas (1206,6 s ; depuis R113, tirer de loin faute de mieux, 6902.564c.223a ; depuis R112, fin de la tâche 2.4, f333.a40f.607d : 12616 ; depuis le jeu de tête, 2f53.b0d6.98b5 : 10604 ; R115 du 15, 8708.c627.e00f : 10764 ; retouche du va-et-vient éteinte par défaut depuis la décision de Raphaël du 15 ; avec elle, 348f.8056.472f : 8976 ; avant R115, f75c.e36f.bc40 : 8115, avec 228 relais de R106 et 731 désignations où un joueur dépassé a cédé la place ; avant le tour 2 du 15 : 215, 733 et 7827). Depuis R115, la ligne « Relais de compensation (R106, cas (e)) » n'est plus affichée : le cas (e) relu la remplace (TestsDeLAccesAuPointDeCadrage.LesCompteursDuMatch). Un relevé, pas une cible : rien n'a été réglé pour l'obtenir")]
    public void LesCompteursDuMatch()
    {
        string racine = Depot.CopieDesDonnees();
        var sortie = new StringWriter { NewLine = "\n" };
        Assert.Equal(0, Application.Lancer(new[] { "match", "--graine", "18" }, sortie, new StringWriter(), racine));
        string[] l = sortie.ToString().Split('\n');
        int i = Array.FindIndex(l, x => x.StartsWith("Retours de ligne en course (R107)", StringComparison.Ordinal));
        Assert.True(i > 2, sortie.ToString());
        Assert.StartsWith("  Détail de chaque aller-retour (j) écrit dans :", l[i - 1]);
        Assert.Equal("Retours de ligne en course (R107) : 12066 joueurs-pas (1206,6 s de course cumulées)", l[i]);
        Assert.DoesNotContain(l, x => x.StartsWith("Relais de compensation", StringComparison.Ordinal));
        Assert.Contains("Empreinte : 6902.564c.223a", sortie.ToString());
    }
}
