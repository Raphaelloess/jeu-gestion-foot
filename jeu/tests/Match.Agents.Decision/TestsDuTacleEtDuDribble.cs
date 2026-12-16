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
/// Tâche 2.3c : le défenseur désigné tacle (R80, retouche du 2026-12-13), il retarde s'il n'est ni couvert ni dernier
/// (R102), le porteur dribble (R47, tests dans TestsDuPorteurQuiDribble.cs), le défenseur battu revient côté but (R103),
/// et les joueurs éliminés (R84) ne sont ni désignés (R75), ni couvreurs (R79), ni comptés par R102. Un test par règle.
/// Nombres attendus : spécification (specs/moteur-de-match/01-etapes-1-2.md, S29 à S34, S53, S54) et programmes
/// (specs/moteur-de-match/calculs/defense-sortie.txt, retarder_anticiper-sortie.txt), jamais relevés sur le moteur.
/// Positions du journal : centimètres, origine au centre ; pour l'équipe A, x = u − 52,5 et y = −v.
/// </summary>
public class TestsDuTacleEtDuDribble
{
    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    /// <summary>« sansAcces » : R115 éteinte (MoteurAgents.SansAccesAuPointDeCadrage) : la désignation de R75 et R106, celle des nombres du programme de la tâche 2.3c.</summary>
    /// « sansTete » : le jeu de tête de la tâche 2.4 éteint (MoteurAgents.SansJeuDeTete), pour les empreintes d'avant.
    private static MoteurAgents Moteur(bool sansTacle = false, Func<PhotoDeLInstant, IReadOnlyList<AnnonceDeDesignation>>? espion = null, bool sansAcces = false, bool sansTete = false) =>
        new(Moteurs.ReglagesTactiquesNonLus, null, espion) { SansTacleNiDribble = sansTacle, SansAccesAuPointDeCadrage = sansAcces, SansJeuDeTete = sansTete, SansTirDeRepli = sansTete };

    /// <summary>Une partie jouée : le journal, et les photos que la Décision a lues, rangées par le pas joué (photo du pas p − 1 pour le pas p).</summary>
    private sealed record Partie(EntreeDuMatch Entree, List<LigneDuJournal> Lignes, SortedDictionary<long, PhotoDeLInstant> Photos)
    {
        public Evenement[] Evenements => Lignes.OfType<Evenement>().Where(e => e.Genre != "phase").ToArray();
        public Evenement[] Duels => Evenements.Where(e => e.Genre == "duel").ToArray();
        public Trame Trame(long pas) => Lignes.OfType<Trame>().Single(t => t.Pas == pas);
        public string Empreinte => ((Fin)Lignes[^1]).Empreinte;
        public IEnumerable<Trame> Trames => Lignes.OfType<Trame>();
    }

    private static Partie Jouer(string situation, long graine = 1, string? racine = null, bool sansTacle = false, bool sansAcces = false, bool sansTete = false)
    {
        var donnees = new DonneesDuJeu(racine ?? Depot.Racine);
        EntreeDuMatch entree = CommandeSituation.Entree(donnees, Moteur(), donnees.LireSituation(situation), graine);
        var photos = new SortedDictionary<long, PhotoDeLInstant>();
        MoteurAgents moteur = Moteur(sansTacle, p => { photos[p.Pas + 1] = p; return null!; }, sansAcces, sansTete);
        return new Partie(entree, JournalDuMatch.Jouer(moteur, entree).Select(l => l.Ligne).ToList(), photos);
    }

    private static JoueurDeTrame J(Trame t, string equipe, int numero) => (equipe == "A" ? t.JoueursA : t.JoueursB).Single(j => j.Numero == numero);

    private static string Motif(Trame t, string equipe, int numero) => J(t, equipe, numero).ChampsAjoutes[0].Valeur.EnJson().Trim('"');

    private static string Geste(Trame t, string equipe, int numero) => J(t, equipe, numero).ChampsAjoutes[1].Valeur.EnJson().Trim('"');

    private static (double U, double V) UV(Trame t, string equipe, int numero)
    {
        PointCm p = J(t, equipe, numero).Position;
        return (Math.Round(p.X / 100.0 + 52.5, 2), Math.Round(-p.Y / 100.0, 2));
    }

    private static string Champ(Evenement e, string nom) => e.ChampPropre(nom)!.EnJson().Trim('"');

    /// <summary>Les pas où ce joueur tente TACLER, d'après les trames.</summary>
    private static long[] PasDuTacle(Partie p, string equipe, int numero) =>
        p.Trames.Where(t => t.Pas > 0 && Geste(t, equipe, numero) == ListeDActions.Tacler).Select(t => t.Pas).ToArray();

    private static ChanceDuDuelAuSol Formule(Partie p) => new(new LecteurDeReglages(p.Entree.ReglagesMoteur));

    private static JoueurVu Vu(PhotoDeLInstant photo, string equipe, int numero) => photo.Joueurs.Single(j => j.Equipe == equipe && j.Numero == numero);

    /// <summary>Ce que le défenseur voyait au pas où il a décidé de tacler : distance au porteur, vitesse, angle, chance estimée (R83).</summary>
    private static (double Distance, double Vitesse, int Angle, double Chance) Vision(Partie p, long pas, string def, int numDef, string porteur, int numPorteur)
    {
        PhotoDeLInstant photo = p.Photos[pas];
        JoueurVu d = Vu(photo, def, numDef), a = Vu(photo, porteur, numPorteur);
        EstimationDuDuel e = Formule(p).Estimer(photo, a, d);
        return (Math.Round(Math.Sqrt((d.X - a.X) * (d.X - a.X) + (d.Y - a.Y) * (d.Y - a.Y)), 3), Math.Round(Math.Sqrt(d.Vx * d.Vx + d.Vy * d.Vy), 3), e.Angle, Math.Round(e.ChanceDuDefenseur, 3));
    }

    /// <summary>Le compte des issues du premier duel sur les graines 1 à 20 : (faute, ballon_gagne, defenseur_elimine).</summary>
    private static (int Faute, int Gagne, int Elimine) VingtGraines(string situation, long pasAttendu, bool sansAcces = false)
    {
        int f = 0, g = 0, el = 0;
        for (long graine = 1; graine <= 20; graine++)
        {
            Evenement duel = Jouer(situation, graine, sansAcces: sansAcces).Duels.First();
            Assert.Equal(pasAttendu, duel.Pas);
            switch (duel.Issue)
            {
                case "faute": f++; break;
                case "ballon_gagne": g++; break;
                case "defenseur_elimine": el++; break;
                default: Assert.Fail($"{situation}, graine {graine} : issue {duel.Issue}"); break;
            }
        }
        return (f, g, el);
    }

    // ------------------------------------------------------------------ R80 et R102 : S30 (a), S31, S32

    [Fact(DisplayName = "R80, R102 b, S30 (a), effort_pressing au cran 5 (s30-pressing-5) : B4 presse (motif « pressing ») ; seul défenseur, il est le dernier ; TACLER visant A7 au pas 6, porteur vu à 1,278 m, B4 à 2,361 m/s, de face, chance estimée 0,709 ≥ seuil 0,50 ; une ligne « duel » au pas 6 (sorte sol, déclencheur tacle, défenseur 4, porteur 7) ; aucun TACLER avant. La tâche éteinte : il presse, ne tacle pas, aucun duel")]
    public void R80_S30_Pressing5()
    {
        Partie p = Jouer("s30-pressing-5");
        Assert.Equal(new[] { 6L }, PasDuTacle(p, "B", 4));
        Assert.Equal((1.278, 2.361, EstimationDuDuel.DeFace, 0.709), Vision(p, 6, "B", 4, "A", 7));
        Assert.Equal("pressing", Motif(p.Trame(1), "B", 4));
        Evenement duel = p.Duels.First();
        Assert.Equal((6L, "sol", "tacle", "4", "7"), (duel.Pas, Champ(duel, "sorte"), Champ(duel, "declencheur"), Champ(duel, "defenseur"), Champ(duel, "porteur")));

        Partie sans = Jouer("s30-pressing-5", sansTacle: true);
        Assert.Empty(sans.Duels);
        Assert.Empty(PasDuTacle(sans, "B", 4));
        Assert.Equal("pressing", Motif(sans.Trame(10), "B", 4));
    }

    [Fact(DisplayName = "R80, S30 (a), vingt graines : les issues du duel du pas 6 tombent dans les intervalles du programme (faute 0 à 5, ballon_gagne 8 à 17, defenseur_elimine 2 à 9)")]
    public void R80_S30_VingtGraines()
    {
        (int f, int g, int el) = VingtGraines("s30-pressing-5", 6);
        Assert.InRange(f, 0, 5);
        Assert.InRange(g, 8, 17);
        Assert.InRange(el, 2, 9);
    }

    [Fact(DisplayName = "R80, S31, R115 éteinte (désignation de R75, celle du programme) : B4 cadre puis tacle au pas 14, porteur vu à 1,419 m, B4 à 2,597 m/s, de face, chance estimée 0,590 ≥ 0,50 ; ligne « duel » (sol, tacle) au pas 14. Sur vingt graines, les trois issues apparaissent, chacune dans l'intervalle du programme (faute 0 à 5, ballon_gagne 6 à 15, defenseur_elimine 3 à 12). Depuis R115, B4 sort dès le pas 1 et tacle au pas 12")]
    public void R80_S31()
    {
        // R115 éteinte : les nombres sont ceux du programme de la tâche 2.3c, B4 désigné au pas 6 (R75). Depuis R115, B4 sort
        // dès le pas 1 (le porteur vient vers lui) et tacle au pas 12.
        Assert.Equal(12L, PasDuTacle(Jouer("s31"), "B", 4).First());
        Partie p = Jouer("s31", sansAcces: true);
        Assert.Equal(14L, PasDuTacle(p, "B", 4).First());
        Assert.Equal((1.419, 2.597, EstimationDuDuel.DeFace, 0.590), Vision(p, 14, "B", 4, "A", 7));
        Assert.Equal("cadrage", Motif(p.Trame(13), "B", 4));
        (int f, int g, int el) = VingtGraines("s31", 14, sansAcces: true);
        Assert.InRange(f, 0, 5);
        Assert.InRange(g, 6, 15);
        Assert.InRange(el, 3, 12);
        Assert.True(g > 0 && el > 0, "les deux issues sans faute apparaissent");
    }

    [Fact(DisplayName = "R80, consigne bloc.agressivite_tacles et curseur agressivite_duel, S32 : au cran 1 (seuil 0,70), aucun TACLER, aucune ligne « duel » en 60 pas, et la plus grande chance estimée à portée (1,5 m) est sous 0,70 ; au cran 5 (seuil 0,30), TACLER de dos au pas 30, porteur vu à 1,342 m, B6 à 6,269 m/s, chance estimée 0,407 ; sur vingt graines, faute 3 à 11 fois. À graine égale, le réglage change le comportement")]
    public void R80_S32_Agressivite()
    {
        Partie cran1 = Jouer("s32-agressivite-1");
        Assert.Empty(PasDuTacle(cran1, "B", 6));
        Assert.Empty(cran1.Duels);
        double plusGrande = cran1.Photos.Where(kv => kv.Key <= 60).Select(kv => (kv.Key, Vision(cran1, kv.Key, "B", 6, "A", 7)))
            .Where(x => x.Item2.Distance <= 1.5).Select(x => x.Item2.Chance).DefaultIfEmpty(0.0).Max();
        Assert.True(plusGrande < 0.70, $"plus grande chance estimée à portée : {plusGrande}");

        Partie cran5 = Jouer("s32-agressivite-5");
        Assert.Equal(30L, PasDuTacle(cran5, "B", 6).First());
        Assert.Equal((1.342, 6.269, EstimationDuDuel.DeDos, 0.407), Vision(cran5, 30, "B", 6, "A", 7));
        (int f, _, _) = VingtGraines("s32-agressivite-5", 30);
        Assert.InRange(f, 3, 11);
    }

    [Fact(DisplayName = "R80, S29 (agressivité de B au cran 1, tactique base-442-agressivite-1) : B4 cadre et ne tacle jamais (seuil 0,70, chance estimée 0,633 au plus à portée) ; aucune ligne « duel »")]
    public void R80_S29_PasDeTacle()
    {
        Partie p = Jouer("s29");
        Assert.Empty(PasDuTacle(p, "B", 4));
        Assert.Empty(p.Duels);
        double plusGrande = p.Photos.Where(kv => kv.Key <= 60).Select(kv => Vision(p, kv.Key, "B", 4, "A", 7)).Where(v => v.Distance <= 1.5).Select(v => v.Chance).Max();
        Assert.Equal(0.633, plusGrande, 3);
    }

    // ------------------------------------------------------------------ R80, R82, R65 : S34

    [Fact(DisplayName = "R80, R82, S34 (graine 3, la première des graines 1 à 20 dont la ligne « duel » porte l'issue faute) : faute au pas 30 en (67 ; 0) ; lignes « duel » (faute), « faute », « ballon_mort » ; A7 cesse d'être déplacé, tire le coup franc : « remise_en_jeu » coup_franc au pas 80 en (67 ; 0). Variante surface : faute en (97 ; 0), coup franc en (88,5 ; 0), soit [36.00, 0.00]")]
    public void R80_S34_Faute()
    {
        for (long graine = 1; graine < 3; graine++)
            Assert.NotEqual("faute", Jouer("s34", graine).Duels.First().Issue);
        foreach ((string situation, long x, long xFranc) in new[] { ("s34", 1450L, 1450L), ("s34-surface", 4450L, 3600L) })
        {
            Partie p = Jouer(situation, 3);
            Evenement[] au30 = p.Evenements.Where(e => e.Pas == 30).ToArray();
            Assert.Equal(new[] { "duel", "faute", "ballon_mort" }, au30.Select(e => e.Genre).ToArray());
            Assert.Equal(("faute", new PointCm(x, 0)), (au30[0].Issue, au30[0].Position!.Value));
            Evenement remise = p.Evenements.Single(e => e.Genre == "remise_en_jeu");
            Assert.Equal((80L, "coup_franc", 7, new PointCm(xFranc, 0)), (remise.Pas, Champ(remise, "sorte"), remise.Joueur!.Value, remise.Position!.Value));
        }
    }

    // ------------------------------------------------------------------ R47 dans le match : S33

    [Fact(DisplayName = "R47, S33 : A7 temporise au pas 1 (R31) et tente DRIBBLER visant B4 à sa première décision, au pas 2 ; ligne « duel » (déclencheur dribble), jamais de ligne « faute » ; sur vingt graines, defenseur_elimine 9 à 17 fois (13 en moyenne). La tâche éteinte : A7 conduit, aucun duel")]
    public void R47_S33()
    {
        Partie p = Jouer("s33");
        Assert.Equal(ListeDActions.Dribbler, Geste(p.Trame(2), "A", 7));
        Evenement duel = p.Duels.Single();
        Assert.Equal((2L, "dribble"), (duel.Pas, Champ(duel, "declencheur")));
        int elimine = 0;
        for (long graine = 1; graine <= 20; graine++)
        {
            Partie g = Jouer("s33", graine);
            Assert.DoesNotContain(g.Evenements, e => e.Genre == "faute");
            if (g.Duels.First().Issue == "defenseur_elimine") elimine++;
        }
        Assert.InRange(elimine, 9, 17);

        Partie sans = Jouer("s33", sansTacle: true);
        Assert.Empty(sans.Duels);
        Assert.NotEqual(ListeDActions.Dribbler, Geste(sans.Trame(2), "A", 7));
    }

    // ------------------------------------------------------------------ R102 : S53

    [Fact(DisplayName = "R102, S53 : A4 désigné au pas 1, presser 0,41 plus haut que cadrer 0,325 ; ni couvert (A5 à 11,66 m) ni dernier (A5 côté but) : il retarde, sa cible est le point de cadrage (48 ; 0), motif « cadrage » à chaque pas ; il reste à 2 m du porteur pendant les 40 pas ; aucun TACLER, aucune ligne « duel »")]
    public void R102_S53_Retarder()
    {
        Partie p = Jouer("s53");
        Assert.Equal((1L, 9, (int?)4), (p.Photos[2].DesignationDeA!.Pas, p.Photos[2].DesignationDeA!.NumeroDuPorteurVu, p.Photos[2].DesignationDeA!.NumeroDuDefenseur));
        Assert.Equal(DesignationDuDefenseur.Pressing, p.Photos[2].DesignationDeA!.Option);
        foreach (Trame t in p.Trames.Where(t => t.Pas >= 1))
        {
            Assert.Equal("cadrage", Motif(t, "A", 4));
            Assert.Equal((48.0, 0.0), UV(t, "A", 4));
        }
        Assert.Empty(PasDuTacle(p, "A", 4));
        Assert.Empty(p.Duels);
    }

    [Theory(DisplayName = "R102 a et b, S53 : variante « couvert » (A5 figé en (45 ; 3), à 5,83 m du porteur) et variante « dernier » (pas de A5) : A4 presse (motif « pressing ») et tacle au pas 6, porteur vu à 1,278 m, chance estimée 0,709, comme S30 (a)")]
    [InlineData("s53-couvert")]
    [InlineData("s53-dernier")]
    public void R102_S53_CouvertOuDernier(string situation)
    {
        Partie p = Jouer(situation);
        Assert.Equal("pressing", Motif(p.Trame(1), "A", 4));
        Assert.Equal(new[] { 6L }, PasDuTacle(p, "A", 4));
        Assert.Equal((1.278, EstimationDuDuel.DeFace, 0.709), (Vision(p, 6, "A", 4, "B", 9).Distance, Vision(p, 6, "A", 4, "B", 9).Angle, Vision(p, 6, "A", 4, "B", 9).Chance));
        Assert.Equal(6L, p.Duels.First().Pas);
    }

    [Fact(DisplayName = "R102, retard.distance_couverture (8 m, borne comprise) : dans S53, A5 figé à 8,00 m du porteur, côté but, couvre (A4 tacle au pas 6) ; à 8,01 m il ne couvre plus (A4 retarde, aucun TACLER)")]
    public void R102_LaBorneDeLaCouverture()
    {
        string racine = Depot.CopieDesDonnees();
        Depot.Remplacer(racine, Path.Combine("donnees", "situations", "s53.json"), "\"position\": [\n        40,\n        6\n      ]", "\"position\": [\n        42,\n        0\n      ]");
        Assert.Equal(new[] { 6L }, PasDuTacle(Jouer("s53", racine: racine), "A", 4));
        Depot.Remplacer(racine, Path.Combine("donnees", "situations", "s53.json"), "\"position\": [\n        42,\n        0\n      ]", "\"position\": [\n        41.99,\n        0\n      ]");
        Partie loin = Jouer("s53", racine: racine);
        Assert.Empty(PasDuTacle(loin, "A", 4));
        Assert.Equal("cadrage", Motif(loin.Trame(10), "A", 4));
    }

    [Fact(DisplayName = "R102, option « couper » (décision de design-tactique, 2026-12-15 : seule l'option « presser » prend le point de cadrage) : S30 (b) avec un B5 figé côté but en (90 ; 10), à 36,4 m du porteur : B4, ni couvert ni dernier, retarde sans quitter sa ligne : il garde l'option « coupe_ligne » de sa désignation, sa cible et son motif « coupe_ligne » à chaque pas, et se pose en (62 ; 0) ; aucun TACLER. Tâche éteinte : la même chose")]
    public void R102_CouperGardeSaLigne()
    {
        string racine = Depot.CopieDesDonnees();
        Depot.Remplacer(racine, Path.Combine("donnees", "situations", "s30-coupe.json"), "\"joueurs\": [",
            "\"joueurs\": [ { \"equipe\": \"B\", \"numero\": 5, \"statut\": \"fige\", \"position\": [90, 10], \"poste\": null, \"vitesse\": [0, 0], \"cible\": null, \"allure\": null, \"geste\": null, \"attributs\": {} },");
        Partie p = Jouer("s30-coupe", racine: racine);
        Assert.All(p.Photos.Values.Where(ph => ph.Pas >= 1), ph => Assert.Equal((4, DesignationDuDefenseur.CoupeLigne),
            (ph.DesignationDeB!.NumeroDuDefenseur ?? 0, ph.DesignationDeB!.Option)));
        foreach (Trame t in p.Trames.Where(t => t.Pas >= 1)) Assert.Equal("coupe_ligne", Motif(t, "B", 4));
        Assert.Equal((62.0, 0.0), UV(p.Trame(40), "B", 4));
        Assert.Empty(PasDuTacle(p, "B", 4));
        Assert.Empty(p.Duels);

        Partie avant = Jouer("s30-coupe", racine: racine, sansTacle: true);
        Assert.Equal("coupe_ligne", Motif(avant.Trame(14), "B", 4));
        Assert.Equal((62.0, 0.0), UV(avant.Trame(40), "B", 4));
    }

    // ------------------------------------------------------------------ R84 : les éliminés ne comptent pas (R75, R79, R102)

    [Fact(DisplayName = "R84 et R102 (consigne du CTO) : un partenaire éliminé ne couvre pas et n'empêche pas d'être le dernier. S53 « couvert » avec A5 éliminé du pas 1 au pas 40 : A4 est le dernier, il tacle au pas 6 ; avec A5 éliminé et un A6 figé côté but à 11,66 m, A4 retarde (A6 seul compte)")]
    public void R84_R102_LEliminePasCompte()
    {
        string racine = Depot.CopieDesDonnees();
        Depot.Remplacer(racine, Path.Combine("donnees", "situations", "s53-couvert.json"), "\"deplacements\": [],",
            "\"elimines_au_depart\": [ { \"joueur\": { \"equipe\": \"A\", \"numero\": 5 }, \"jusqu_au_pas\": 40, \"battu_par\": null } ],\n  \"deplacements\": [],");
        Partie p = Jouer("s53-couvert", racine: racine);
        Assert.Equal("elimine", Motif(p.Trame(5), "A", 5));
        Assert.Equal(new[] { 6L }, PasDuTacle(p, "A", 4));

        Depot.Remplacer(racine, Path.Combine("donnees", "situations", "s53-couvert.json"), "\"joueurs\": [",
            "\"joueurs\": [ { \"equipe\": \"A\", \"numero\": 6, \"statut\": \"fige\", \"position\": [40, 6], \"poste\": null, \"vitesse\": [0, 0], \"cible\": null, \"allure\": null, \"geste\": null, \"attributs\": {} },");
        Partie avecA6 = Jouer("s53-couvert", racine: racine);
        Assert.Empty(PasDuTacle(avecA6, "A", 4));
        Assert.Equal("cadrage", Motif(avecA6.Trame(10), "A", 4));
    }

    [Fact(DisplayName = "R84 et R75 (consigne du CTO) : un joueur éliminé n'est jamais désigné. S31, graine 1, R115 éteinte : B4 éliminé au pas 14 (defenseur_elimine) ; tant qu'il l'est (pas 14 à 23), la désignation de B ne le nomme pas et il n'a que le motif « elimine » ; il est de nouveau désigné après")]
    public void R84_R75_LEliminePasDesigne()
    {
        Partie p = Jouer("s31", 1, sansAcces: true);
        Assert.Equal("defenseur_elimine", p.Duels.First().Issue);
        for (long pas = 15; pas <= 23; pas++)
        {
            Assert.NotEqual(4, p.Photos[pas + 1].DesignationDeB?.NumeroDuDefenseur);
            Assert.Equal("elimine", Motif(p.Trame(pas), "B", 4));
        }
        Assert.Contains(p.Photos.Where(kv => kv.Key > 24), kv => kv.Value.DesignationDeB?.NumeroDuDefenseur == 4);
    }

    [Fact(DisplayName = "R84 et R79 (consigne du CTO) : un joueur éliminé ne couvre pas. S54 « sans-retour » : pendant les pas 1 à 10, A4 éliminé garde le motif « elimine », jamais « couverture » ; il couvre au pas 11, élimination finie")]
    public void R84_R79_LEliminePasCouvreur()
    {
        Partie p = Jouer("s54-sans-retour");
        for (long pas = 1; pas <= 10; pas++) Assert.Equal("elimine", Motif(p.Trame(pas), "A", 4));
        Assert.Equal("couverture", Motif(p.Trame(11), "A", 4));
    }

    // ------------------------------------------------------------------ R103 : S54

    [Fact(DisplayName = "R103, S54 : A4, en retour contre B9, ne bouge pas des pas 1 à 10 (motif « elimine ») ; au pas 11 R79 lui donne (51 ; 5), R103 la ramène en (48 ; 5), 2 m derrière le ballon : il y court (allure 1), motif « retour », et s'y pose au pas 33, à 5,39 m du porteur, côté but ; A5 reste désigné et cadre en (48 ; 0)")]
    public void R103_S54_Retour()
    {
        Partie p = Jouer("s54");
        for (long pas = 1; pas <= 10; pas++) Assert.Equal(((54.0, 10.0), "elimine"), (UV(p.Trame(pas), "A", 4), Motif(p.Trame(pas), "A", 4)));
        for (long pas = 11; pas <= 40; pas++) Assert.Equal("retour", Motif(p.Trame(pas), "A", 4));
        Assert.Equal((48.0, 5.0), UV(p.Trame(33), "A", 4));
        Assert.NotEqual((48.0, 5.0), UV(p.Trame(32), "A", 4));
        Assert.Equal((48.0, 5.0), UV(p.Trame(40), "A", 4));
        Assert.Equal(((48.0, 0.0), "cadrage"), (UV(p.Trame(40), "A", 5), Motif(p.Trame(40), "A", 5)));
        Assert.All(p.Photos.Values.Where(ph => ph.Pas >= 1), ph => Assert.Equal(5, ph.DesignationDeA!.NumeroDuDefenseur));
        // Allure 1 : à mi-course, il va plus vite qu'au trot de la variante sans retour.
        Partie sans = Jouer("s54-sans-retour");
        Assert.True(Vitesse(p, 18, "A", 4) > Vitesse(sans, 18, "A", 4));
    }

    private static double Vitesse(Partie p, long pas, string equipe, int numero)
    {
        JoueurVu j = Vu(p.Photos[pas + 1], equipe, numero);
        return Math.Sqrt(j.Vx * j.Vx + j.Vy * j.Vy);
    }

    [Fact(DisplayName = "R103, S54 « sans-retour » (A4 éliminé sans la marque) : au pas 11, R79 seule, il trottine (allure 0,7) jusqu'en (51 ; 5), motif « couverture », s'y pose au pas 30 et reste plus haut que le ballon")]
    public void R103_S54_SansRetour()
    {
        Partie p = Jouer("s54-sans-retour");
        Assert.Equal((51.0, 5.0), UV(p.Trame(30), "A", 4));
        Assert.NotEqual((51.0, 5.0), UV(p.Trame(29), "A", 4));
        Assert.Equal(((51.0, 5.0), "couverture"), (UV(p.Trame(40), "A", 4), Motif(p.Trame(40), "A", 4)));
    }

    [Fact(DisplayName = "R103, fin de la marque : la marque « en retour » tombe dès que le porteur qui a battu le joueur ne tient plus le ballon. S31, graine 1, R115 éteinte : B4, battu par A7 au pas 14, est en retour tant que A7 tient le ballon ; la photo le dit (EnRetourContre = 7) ; dans S34 (graine 3), aucune marque après la faute (pas de défenseur battu) ; marque posée seulement sur defenseur_elimine")]
    public void R103_LaMarque()
    {
        Partie p = Jouer("s31", 1, sansAcces: true);
        Assert.Equal(7, Vu(p.Photos[16], "B", 4).EnRetourContre);
        Assert.All(p.Photos.Where(kv => kv.Key <= 14), kv => Assert.Null(Vu(kv.Value, "B", 4).EnRetourContre));
        Partie faute = Jouer("s34", 3);
        Assert.All(faute.Photos.Values, ph => Assert.All(ph.Joueurs, j => Assert.Null(j.EnRetourContre)));
    }

    [Fact(DisplayName = "R103, fin de la marque, passe : dans S54 où B9 n'est plus figé mais passe au pas 1 (geste forcé vers B10), la marque de A4 tombe au pas qui suit la frappe ; A4 n'a jamais le motif « retour »")]
    public void R103_LaMarqueTombeALaPasse()
    {
        string racine = Depot.CopieDesDonnees();
        string fichier = Path.Combine("donnees", "situations", "s54.json");
        Depot.Remplacer(racine, fichier, "\"statut\": \"fige\"", "\"statut\": \"force_puis_fige\"");
        Depot.Remplacer(racine, fichier, "\"geste\": null,\n      \"attributs\": {}\n    }\n  ],",
            "\"geste\": { \"nom\": \"PASSER\", \"parametres\": { \"point_vise\": [60, -10], \"partenaire\": 10, \"trajectoire\": \"sol\", \"vitesse\": null }, \"erreur\": \"sans_erreur\", \"tirages\": null },\n      \"attributs\": {}\n    },\n" +
            "    { \"equipe\": \"B\", \"numero\": 10, \"statut\": \"fige\", \"position\": [60, -10], \"poste\": null, \"vitesse\": [0, 0], \"cible\": null, \"allure\": null, \"geste\": null, \"attributs\": {} }\n  ],");
        Partie p = Jouer("s54", racine: racine);
        Assert.Contains(p.Evenements, e => e.Genre == "passe" && e.Pas == 1);
        Assert.Equal(9, Vu(p.Photos[1], "A", 4).EnRetourContre);
        Assert.All(p.Photos.Where(kv => kv.Key >= 3), kv => Assert.Null(Vu(kv.Value, "A", 4).EnRetourContre));
        Assert.DoesNotContain(p.Trames, t => Motif(t, "A", 4) == "retour");
    }

    // ------------------------------------------------------------------ les réglages et la clé de situation

    [Fact(DisplayName = "Réglages (tâche 2.3c) : la Décision demande avant l'en-tête tacle.seuil, tacle.part_agressivite, dribble.angle_devant, dribble.reussite_base, dribble.poids_attributs, dribble.bonus_role, et deux valeurs nouvelles, retard.distance_couverture (8 m) et retour.marge (2 m), toutes deux sans source ; aucune n'est dans reglages_moteur_non_lus ; le curseur agressivite_duel, la consigne bloc.agressivite_tacles et le curseur dribble des rôles relance et attaque placée quittent reglages_tactiques_non_lus ; le motif « retour » est accepté")]
    public void Reglages()
    {
        Partie p = Jouer("s31");
        Entete e = p.Lignes.OfType<Entete>().Single();
        foreach (string n in ReglagesDesDuels.Nouvelles)
            Assert.DoesNotContain(n, e.Facultatifs.ReglagesMoteurNonLus!);
        Assert.Equal(new[] { "tacle.seuil", "tacle.part_agressivite", "dribble.angle_devant", "dribble.reussite_base", "dribble.poids_attributs", "dribble.bonus_role", "retard.distance_couverture", "retour.marge" },
            ReglagesDesDuels.Nouvelles.ToArray());
        ReglagesLus lus = new DonneesDuJeu(Depot.Racine).LireReglages("agents", NomsDesReglages.Tous);
        Assert.Equal(8.0, lus.Valeurs.Single(v => v.Nom == "retard.distance_couverture").Valeur);
        Assert.Equal(2.0, lus.Valeurs.Single(v => v.Nom == "retour.marge").Valeur);
        foreach (string t in new[] { "consignes.bloc.agressivite_tacles", "roles.defense.agressivite_duel", "roles.attaque_placee.dribble", "roles.relance.dribble" })
            Assert.DoesNotContain(t, e.ReglagesTactiquesNonLus);
        Assert.Contains(ListeDActions.MotifRetour, ListeDActions.MotifsEtape2Construits);
    }

    [Fact(DisplayName = "Clé de situation « elimines_au_depart » (S54) : même nom lu par Données et par le moteur ; un joueur absent, un pas hors de la durée ou une liste vide sont refusés avant le match, le message nomme la clé et donne un exemple")]
    public void CleDesElimines()
    {
        Assert.Equal(LectureDesSituations.CleDesElimines, MoteurAgents.CleDesElimines);
        foreach ((string ancien, string nouveau) in new[]
        {
            ("\"jusqu_au_pas\": 10", "\"jusqu_au_pas\": 41"),
            ("\"jusqu_au_pas\": 10", "\"jusqu_au_pas\": 0"),
            ("\"numero\": 4\n      },\n      \"jusqu_au_pas\"", "\"numero\": 8\n      },\n      \"jusqu_au_pas\""),
        })
        {
            string racine = Depot.CopieDesDonnees();
            Depot.Remplacer(racine, Path.Combine("donnees", "situations", "s54.json"), ancien, nouveau);
            Exception ex = Assert.ThrowsAny<Exception>(() => new DonneesDuJeu(racine).LireSituation("s54"));
            Assert.Contains("elimines_au_depart", ex.Message);
        }
    }

    // ------------------------------------------------------------------ l'interrupteur et les empreintes

    private static Valeur ReferencesAvant() =>
        Valeur.LireJson(File.ReadAllText(Depot.Chemin("tests", "references", "empreintes-avant-tacle.json")));

    [Fact(DisplayName = "Interrupteur 2.3c (hors du fichier de réglages), situations : la tâche éteinte (MoteurAgents.SansTacleNiDribble, avec SansAccesAuPointDeCadrage empilé depuis R115, qu'il n'éteint pas, et SansJeuDeTete depuis la tâche 2.4), les 93 situations d'avant la tâche retrouvent leur empreinte (tests/references/empreintes-avant-tacle.json, relevées avant le code), les six situations forcées s31-force, s31-force-gagne, s33-force, s33-force-perdu, s34-force, s34-force-surface comprises ; le jeu ne règle jamais l'interrupteur")]
    public void Interrupteur_Situations()
    {
        Assert.False(new MoteurAgents(Moteurs.ReglagesTactiquesNonLus).SansTacleNiDribble);
        Valeur situations = ReferencesAvant().Chercher("situations")!;
        Assert.Equal(93, situations.Champs.Count);
        var ecarts = new List<string>();
        foreach (Champ c in situations.Champs)
        {
            string obtenue = Jouer(c.Nom, sansTacle: true, sansAcces: true, sansTete: true).Empreinte;
            if (obtenue != c.Valeur.EnTexte()) ecarts.Add($"{c.Nom} : {c.Valeur.EnTexte()} attendue, {obtenue} obtenue");
        }
        Assert.True(ecarts.Count == 0, "Situations changées avec la tâche 2.3c éteinte : " + string.Join(" ; ", ecarts));
    }

    [Theory(DisplayName = "Interrupteur 2.3c, matchs : la tâche éteinte (SansTacleNiDribble, et SansAccesAuPointDeCadrage empilé depuis R115, SansJeuDeTete depuis la tâche 2.4), les matchs des graines 1, 42, 43, 2026 et 18 retrouvent l'empreinte d'avant (23da.9090.8cd2 pour la 42, bb27.28cf.bbce pour la 18) ; la tâche allumée, le match 42 en a une autre")]
    [InlineData(1L)]
    [InlineData(42L)]
    [InlineData(43L)]
    [InlineData(2026L)]
    [InlineData(18L)]
    public void Interrupteur_Matchs(long graine)
    {
        string attendue = ReferencesAvant().Chercher("graines")!.Chercher(graine.ToString(Invariant))!.EnTexte();
        if (graine == 42) Assert.Equal("23da.9090.8cd2", attendue);
        if (graine == 18) Assert.Equal("bb27.28cf.bbce", attendue);
        EntreeDuMatch entree = PreparationDuMatch.Preparer(Depot.Racine, "agents", "base").Entree(graine, false);
        Assert.Equal(attendue, ((Fin)JournalDuMatch.Jouer(Moteur(sansTacle: true, sansAcces: true, sansTete: true), entree).Last().Ligne).Empreinte);
        if (graine == 42) Assert.NotEqual(attendue, ((Fin)JournalDuMatch.Jouer(Moteur(), entree).Last().Ligne).Empreinte);
    }
}
