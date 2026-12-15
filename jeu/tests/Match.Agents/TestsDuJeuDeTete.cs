using System.Globalization;
using Jeu.Commande;
using Jeu.Commande.Commandes;
using Jeu.Donnees;
using Jeu.Match.Agents;
using Jeu.Match.Agents.Decision;
using Jeu.Match.Agents.Etat;
using Jeu.Match.Agents.Physique;
using Jeu.Match.Contrat;
using Jeu.Noyau;
using Xunit;

namespace Jeu.Tests.Agents;

/// <summary>
/// Tâche 2.4, première moitié : le jeu de tête (spécification des étapes 1 et 2, « Jeu de tête », R108 à R111, et la
/// relecture technique du 13). R85 : le duel aérien (codé ici pour la première fois) ; R108 : le point de tête ; R109 : la
/// tête sans duel ; R110 et R111 : le dégagement de la tête dans la zone de danger, sinon la remise (R86).
/// Tests de sens 1 à 9 de la spécification : 1 à 5 et 8 ici ; 6 (couvrir, R112) est dans TestsDeLaCouvertureDuDuel ; 7 et 9 (S57) sont ceux de R106 et R107 (TestsDeLaCompensation), que la tâche 2.4 ne touche pas.
/// Les nombres attendus viennent du programme specs/moteur-de-match/calculs/compensation_tete_tir.py (relancé le
/// 2026-12-15 : « RÉSULTAT : aucun écart »), jamais relevés sur le moteur ; là où le moteur s'en écarte, le test le dit.
/// Positions : repère de A, qui défend le but en u = 0 ; dans le journal, x = u − 52,5 et y = −v (centimètres).
/// </summary>
public class TestsDuJeuDeTete
{
    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    internal static MoteurAgents Moteur(bool sansDuel = false, bool sansPoint = false, bool sansTete = false, bool sansDegagement = false,
        Func<PhotoDeLInstant, IReadOnlyList<AnnonceDeDesignation>>? espion = null, bool sansCouverture = false, bool sansTirDeRepli = false) =>
        new(Moteurs.ReglagesTactiquesNonLus, null, espion)
        {
            SansDuelAerien = sansDuel, SansPointDeTete = sansPoint, SansTeteSansDuel = sansTete, SansDegagementDeLaTete = sansDegagement,
            SansCouvertureDuDuel = sansCouverture, SansTirDeRepli = sansTirDeRepli,
        };

    /// <summary>
    /// Les cinq règles du jeu de tête éteintes (R85, R108 à R112), et R113 (le tir de repli, codée après la tâche 2.4) : le
    /// moteur d'avant la tâche 2.4.
    /// </summary>
    private static MoteurAgents ToutEteint() => Moteur(true, true, true, true, sansCouverture: true, sansTirDeRepli: true);

    internal sealed record Partie(List<LigneDuJournal> Lignes, SortedDictionary<long, PhotoDeLInstant> Photos)
    {
        public Trame[] Trames => Lignes.OfType<Trame>().ToArray();
        public Evenement[] Evenements => Lignes.OfType<Evenement>().ToArray();
        public string Empreinte => ((Fin)Lignes[^1]).Empreinte;
        public Evenement[] Tetes => Evenements.Where(e => e.Genre == "tete").ToArray();
        public Evenement[] DuelsAeriens => Evenements.Where(e => e.Genre == "duel" && Texte(e, "sorte") == "aerien").ToArray();
    }

    internal static Partie Jouer(string situation, long graine = 1, MoteurAgents? moteur = null, bool sansDuel = false, bool sansPoint = false,
        bool sansTete = false, bool sansDegagement = false)
    {
        var donnees = new DonneesDuJeu(Depot.Racine);
        var photos = new SortedDictionary<long, PhotoDeLInstant>();
        MoteurAgents m = moteur ?? Moteur(sansDuel, sansPoint, sansTete, sansDegagement, p => { photos[p.Pas] = p; return null!; });
        EntreeDuMatch entree = CommandeSituation.Entree(donnees, m, donnees.LireSituation(situation), graine);
        return new Partie(JournalDuMatch.Jouer(m, entree).Select(l => l.Ligne).ToList(), photos);
    }

    internal static string? Texte(Evenement e, string champ) => e.ChampPropre(champ)?.EnTexte();

    private static Valeur References(string fichier) => Valeur.LireJson(File.ReadAllText(Depot.Chemin("tests", "references", fichier)));

    // ------------------------------------------------------------------ les interrupteurs

    [Fact(DisplayName = "Jeu de tête, interrupteurs (hors du fichier de réglages), situations : les cinq éteints (SansDuelAerien, SansPointDeTete, SansTeteSansDuel, SansDegagementDeLaTete, SansCouvertureDuDuel), les 128 situations d'avant la tâche retrouvent leur empreinte (tests/references/empreintes-avant-jeu-aerien.json, relevées avant le code, graine 1) ; le jeu ne règle jamais les interrupteurs")]
    public void Interrupteurs_Situations()
    {
        var defaut = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Assert.False(defaut.SansDuelAerien || defaut.SansPointDeTete || defaut.SansTeteSansDuel || defaut.SansDegagementDeLaTete || defaut.SansCouvertureDuDuel);
        Valeur situations = References("empreintes-avant-jeu-aerien.json").Chercher("situations")!;
        Assert.Equal(128, situations.Champs.Count);
        var ecarts = new List<string>();
        foreach (Champ c in situations.Champs)
        {
            string obtenue = Jouer(c.Nom, moteur: ToutEteint()).Empreinte;
            if (obtenue != c.Valeur.EnTexte()) ecarts.Add($"{c.Nom} : {c.Valeur.EnTexte()} attendue, {obtenue} obtenue");
        }
        Assert.True(ecarts.Count == 0, "Situations changées avec le jeu de tête éteint : " + string.Join(" ; ", ecarts));
    }

    [Theory(DisplayName = "Jeu de tête, interrupteurs, matchs : les cinq éteints, les graines 1, 42, 43, 2026 et 18 retrouvent l'empreinte d'avant (b318.a678.e3f9 pour la 42, 8708.c627.e00f pour la 18) ; allumés, une autre empreinte")]
    [InlineData(1L)]
    [InlineData(42L)]
    [InlineData(43L)]
    [InlineData(2026L)]
    [InlineData(18L)]
    public void Interrupteurs_Matchs(long graine)
    {
        string g = graine.ToString(Invariant);
        string avant = References("empreintes-avant-jeu-aerien.json").Chercher("graines")!.Chercher(g)!.EnTexte();
        if (graine == 42) Assert.Equal("b318.a678.e3f9", avant);
        if (graine == 18) Assert.Equal("8708.c627.e00f", avant);
        EntreeDuMatch entree = PreparationDuMatch.Preparer(Depot.Racine, "agents", "base").Entree(graine, false);
        Assert.Equal(avant, ((Fin)JournalDuMatch.Jouer(ToutEteint(), entree).Last().Ligne).Empreinte);
        Assert.NotEqual(avant, ((Fin)JournalDuMatch.Jouer(Moteur(), entree).Last().Ligne).Empreinte);
    }

    // ------------------------------------------------------------------ lectures du journal

    private const double Tolerance = 0.01;

    /// <summary>Un point du journal (mètres, origine au centre) en (u ; v), repère de A.</summary>
    private static (double U, double V) UV(PointCm p) => ((p.X + 5250) / 100.0, -p.Y / 100.0);

    private static (double U, double V) UV(Valeur point) => (point.Elements[0].EnReel() + 52.5, -point.Elements[1].EnReel());

    private static (double U, double V) PointVise(Evenement e) => UV(e.ChampPropre("point_vise")!);

    private static double Hauteur(Evenement e) => e.ChampPropre("hauteur")!.EnReel();

    private static Trame TrameDu(Partie p, long pas) => p.Trames.Single(t => t.Pas == pas);

    private static double HauteurDuBallon(Partie p, long pas) => TrameDu(p, pas).Ballon.HauteurCm / 100.0;

    private static JoueurDeTrame J(Trame t, string equipe, int numero) => (equipe == "A" ? t.JoueursA : t.JoueursB).Single(j => j.Numero == numero);

    private static string Motif(Trame t, string equipe, int numero) => J(t, equipe, numero).ChampsAjoutes[0].Valeur.EnJson().Trim('"');

    private static double DistanceAuBut((double U, double V) p, double butU) => Math.Sqrt((p.U - butU) * (p.U - butU) + p.V * p.V);

    private static void Proche((double U, double V) attendu, (double U, double V) obtenu, string quoi) =>
        Assert.True(Math.Abs(attendu.U - obtenu.U) <= Tolerance && Math.Abs(attendu.V - obtenu.V) <= Tolerance,
            $"{quoi} : attendu ({attendu.U.ToString(Invariant)} ; {attendu.V.ToString(Invariant)}), obtenu ({obtenu.U.ToString(Invariant)} ; {obtenu.V.ToString(Invariant)}) (à 0,01 près).");

    // ------------------------------------------------------------------ test 1 : un interrupteur par règle

    [Fact(DisplayName = "Jeu de tête, test de sens 1 bis : chaque règle a son interrupteur, et chacun, seul, change ce qu'il doit. S58 : R108 éteinte (SansPointDeTete), A5 est envoyé au point de chute, aucune tête, contrôle du pied de A5 ; R109 éteinte (SansTeteSansDuel), A4 va à son point de tête mais ne joue pas le ballon seul ; R110-R111 éteintes (SansDegagementDeLaTete), la tête de A4 est une remise. S58 « duel » : R85 éteinte (SansDuelAerien), aucune ligne duel, et pas de tête seule non plus (B9 est dans le rayon)")]
    public void Test1_UnInterrupteurParRegle()
    {
        Partie sansPoint = Jouer("s58", sansPoint: true);
        Assert.Empty(sansPoint.Tetes);
        Evenement controle = sansPoint.Evenements.First(e => e.Genre == "controle");
        Assert.Equal(("A", 5), (controle.Equipe, controle.Joueur!.Value));

        Partie sansTete = Jouer("s58", sansTete: true);
        Assert.Empty(sansTete.Tetes);
        Assert.Equal("interception", Motif(TrameDu(sansTete, 14), "A", 4));
        Assert.True(sansTete.Photos[2].BallonDispute is { } d && d.De("A") is { Numero: 4, PointDeTete: true }, "S58, R109 éteinte : A4 reste envoyé, avec son point de tête (R108)");

        Partie sansDegagement = Jouer("s58", sansDegagement: true);
        Assert.Equal("remise", Assert.Single(sansDegagement.Tetes).Issue);

        Partie sansDuel = Jouer("s58-duel", sansDuel: true);
        Assert.Empty(sansDuel.DuelsAeriens);
        Assert.Empty(sansDuel.Tetes);

        // La clé « regles_eteintes » de s58-sans-regle éteint les quatre mêmes règles (R108 à R112) que les quatre interrupteurs du moteur.
        Assert.Equal(Jouer("s58", moteur: Moteur(sansPoint: true, sansTete: true, sansDegagement: true, sansCouverture: true)).Empreinte, Jouer("s58-sans-regle").Empreinte);
        Assert.False(new MoteurAgents(Moteurs.ReglagesTactiquesNonLus).SansJeuDeTete);
        Assert.True(ToutEteint().SansJeuDeTete && new MoteurAgents(Moteurs.ReglagesTactiquesNonLus) { SansJeuDeTete = true } is
            { SansDuelAerien: true, SansPointDeTete: true, SansTeteSansDuel: true, SansDegagementDeLaTete: true, SansCouvertureDuDuel: true });
    }

    // ------------------------------------------------------------------ test 2 : le centre, joué de la tête

    [Fact(DisplayName = "Jeu de tête, test de sens 2 (R108, R109), S58 « tete-centre » : une tête de A4 avant que le ballon touche le sol, pendant le pas 15, ballon en (9,61 ; 5,47) à 2,60 m (programme) ; variante « sans-regle » : aucune tête, contrôle du pied de A5 pendant le pas 18")]
    public void Test2_LeCentre()
    {
        Partie p = Jouer("s58");
        Evenement tete = Assert.Single(p.Tetes);
        Assert.Equal((15L, "A", 4), (tete.Pas, tete.Equipe, tete.Joueur!.Value));
        Proche((9.61, 5.47), UV(tete.Position!.Value), "point du contact C");
        Assert.Equal(2.60, Hauteur(tete), 2);
        Assert.All(p.Trames.Where(t => t.Pas >= 1 && t.Pas < 15), t => Assert.True(t.Ballon.HauteurCm > 0, $"pas {t.Pas} : le ballon a touché le sol avant la tête"));
        Evenement centre = p.Evenements.Single(e => e.Genre == "centre");
        Assert.Equal(("contree", 15L), (centre.Issue, centre.ChampPropre("pas_fin")!.EnEntier()));

        Partie sans = Jouer("s58-sans-regle");
        Assert.Empty(sans.Tetes);
        Evenement controle = sans.Evenements.First(e => e.Genre == "controle");
        Assert.Equal((18L, "A", 5), (controle.Pas, controle.Equipe, controle.Joueur!.Value));
    }

    // ------------------------------------------------------------------ test 3 : seul ou à deux

    [Fact(DisplayName = "Jeu de tête, test de sens 3 (R109, R85), S58 : aucune ligne duel, la tête porte duel « non » ; variante « duel » (B9 à 1,38 m de A4), vingt graines : une ligne duel, sorte « aerien », au pas 15, au même point, suivie de la ligne tete (duel « oui ») ; chacun des deux gagne au moins une fois (une chance sur deux chacun, tailles égales). A4 vainqueur dégage ; B9 vainqueur remet, au sol, vers le centre du but de A (aucun partenaire à moins de 15 m)")]
    public void Test3_SeulOuADeux()
    {
        Partie seul = Jouer("s58");
        Assert.Empty(seul.DuelsAeriens);
        Assert.Equal("non", Texte(Assert.Single(seul.Tetes), "duel"));

        var vainqueurs = new HashSet<string>();
        for (long graine = 1; graine <= 20; graine++)
        {
            Partie p = Jouer("s58-duel", graine);
            Evenement duel = Assert.Single(p.DuelsAeriens);
            Evenement tete = p.Tetes.First();
            Assert.Equal((15L, "tete_gagnee", "tete"), (duel.Pas, duel.Issue, Texte(duel, "declencheur")));
            Proche((9.61, 5.47), UV(duel.Position!.Value), $"graine {graine}, point du duel");
            Assert.Equal((duel.Pas, duel.Equipe, duel.Joueur, "oui"), (tete.Pas, tete.Equipe, tete.Joueur, Texte(tete, "duel")));
            int i = p.Lignes.IndexOf(duel);
            Assert.True(i >= 0 && p.Lignes.IndexOf(tete) == i + 1, "la ligne tete suit la ligne duel du même pas");
            if (duel.Equipe == "A")
            {
                Assert.Equal(("degagement", 4, 9L), (tete.Issue, duel.Joueur!.Value, duel.ChampPropre("perdant")!.EnEntier()));
            }
            else
            {
                Assert.Equal(("remise", 9, 4L), (tete.Issue, duel.Joueur!.Value, duel.ChampPropre("perdant")!.EnEntier()));
                Proche((0.0, 0.0), PointVise(tete), $"graine {graine}, remise de B9");
                Assert.Equal(0.0, HauteurDuBallon(p, 16));
            }
            vainqueurs.Add(duel.Equipe!);
        }
        Assert.Equal(new[] { "A", "B" }, vainqueurs.OrderBy(e => e, StringComparer.Ordinal));
    }

    // ------------------------------------------------------------------ test 4 : dégager

    [Fact(DisplayName = "Jeu de tête, test de sens 4 (R110, R111), S58 : C est à 11,06 m du but de A, A4 dégage. point_vise D = (17,15 ; 18,44) (programme) ; le ballon repart de 2,60 m et monte (sommet du programme 5,71 m : les trames, au dixième de seconde, en voient entre 5,60 et 5,71) ; il retombe 1,875 s plus tard, pendant le pas 34, plus loin du but de A et plus loin de l'axe que C")]
    public void Test4_Degager()
    {
        Partie p = Jouer("s58");
        Evenement tete = Assert.Single(p.Tetes);
        Assert.Equal("degagement", tete.Issue);
        (double U, double V) c = UV(tete.Position!.Value);
        Assert.Equal(11.06, DistanceAuBut(c, 0.0), 2);
        Proche((17.15, 18.44), PointVise(tete), "point de chute D, avant l'erreur");

        Assert.Equal(2.60, HauteurDuBallon(p, 15), 2);
        Assert.True(HauteurDuBallon(p, 16) > 2.60, "au pas 16, le ballon monte");
        double sommet = p.Trames.Where(t => t.Pas > 15 && t.Pas < 34).Max(t => t.Ballon.HauteurCm) / 100.0;
        Assert.InRange(sommet, 5.60, 5.71);
        Assert.True(HauteurDuBallon(p, 33) > 0.0, "au pas 33, le ballon vole encore");
        // Le ballon retombe pendant le pas 34 : 1,875 s après son départ, au début du pas 16 (il part au pas suivant la tête).
        Trame chute = p.Trames.First(t => t.Pas > 15 && t.Ballon.HauteurCm < TrameDu(p, t.Pas - 1).Ballon.HauteurCm && TrameDu(p, t.Pas + 1).Ballon.HauteurCm > t.Ballon.HauteurCm);
        Assert.Equal(34L, chute.Pas);
        (double U, double V) d = UV(chute.Ballon.Position);
        Assert.True(DistanceAuBut(d, 0.0) > DistanceAuBut(c, 0.0), $"retombée à {DistanceAuBut(d, 0.0)} m du but, contre {DistanceAuBut(c, 0.0)} m pour C");
        Assert.True(Math.Abs(d.V) > Math.Abs(c.V), $"retombée à {Math.Abs(d.V)} m de l'axe, contre {Math.Abs(c.V)} m pour C");
        // Comme en R86 : ce n'est pas une ligne « degagement » (celle du pied, R46).
        Assert.DoesNotContain(p.Evenements, e => e.Genre == "degagement");
    }

    // ------------------------------------------------------------------ test 5 : remettre ou dégager

    [Fact(DisplayName = "Jeu de tête, test de sens 5 (R110, tour 5), S35, quarante graines : duel au pas 29, ballon en (82,17 ; 0) à 2,60 m (programme). Graines où A10 gagne (82,2 m de son but) : la tête reste au sol, vers un partenaire (A11) ; graines où B4 gagne (22,8 m de son but, zone de danger) : point_vise (71,57 ; −10,61), à 35,1 m de son but, et le ballon repart en l'air. Les deux cas se présentent")]
    public void Test5_RemettreOuDegager()
    {
        int gagneParA = 0, gagneParB = 0;
        for (long graine = 1; graine <= 40; graine++)
        {
            Partie p = Jouer("s35", graine);
            Evenement duel = Assert.Single(p.DuelsAeriens);
            Evenement tete = p.Tetes.First();
            Assert.Equal(29L, duel.Pas);
            Proche((82.17, 0.0), UV(duel.Position!.Value), $"graine {graine}, point du duel");
            Assert.Equal(2.60, Hauteur(tete), 2);
            if (duel.Equipe == "A")
            {
                gagneParA++;
                Assert.Equal(("remise", 10), (tete.Issue, tete.Joueur!.Value));
                Assert.Equal(0.0, HauteurDuBallon(p, 30));
                (double U, double V) a11 = UV(J(TrameDu(p, 29), "A", 11).Position);
                Proche(a11, PointVise(tete), $"graine {graine}, la remise vise A11");
            }
            else
            {
                gagneParB++;
                Assert.Equal(("degagement", 4), (tete.Issue, tete.Joueur!.Value));
                Proche((71.57, -10.61), PointVise(tete), $"graine {graine}, point de chute du dégagement de B4");
                Assert.Equal(35.1, DistanceAuBut(PointVise(tete), 105.0), 1);
                Assert.True(HauteurDuBallon(p, 30) > 2.60, "le ballon repart en l'air");
            }
        }
        Assert.True(gagneParA > 0 && gagneParB > 0, $"A10 gagne {gagneParA} fois, B4 {gagneParB} fois sur 40");
    }

    [Fact(DisplayName = "Jeu de tête, S35 et ses variantes (programme, tour 5) : sans B, aucune tête, contrôle du pied de A10 ; gardien seul, prise du gardien, aucune tête ; gardien, A10 et B4, duel au pas 29 en (99,67 ; 0) à 2,60 m, gardien à 3,33 m ; passe de 30 m, tête sans duel de A10 au pas 17, ballon en (65,28 ; 0) à 2,60 m, remise, et B4, envoyé, n'a pas de point de tête")]
    public void S35_LesVariantes()
    {
        Partie sansB = Jouer("s35-sans-b");
        Assert.Empty(sansB.Tetes);
        Assert.Empty(sansB.DuelsAeriens);
        Evenement controle = sansB.Evenements.First(e => e.Genre == "controle");
        Assert.Equal(("A", 10, "reussi"), (controle.Equipe, controle.Joueur!.Value, controle.Issue));

        Partie gardien = Jouer("s35-gardien");
        Assert.Empty(gardien.Tetes);
        Evenement prise = gardien.Evenements.First(e => e.Genre == "controle");
        Assert.Equal(("B", 1, "reussi"), (prise.Equipe, prise.Joueur!.Value, prise.Issue));

        Partie duel = Jouer("s35-gardien-duel");
        Evenement d = Assert.Single(duel.DuelsAeriens);
        Assert.Equal(29L, d.Pas);
        Proche((99.67, 0.0), UV(d.Position!.Value), "point du duel devant le gardien");
        (double U, double V) b1 = UV(J(TrameDu(duel, 28), "B", 1).Position);
        Assert.Equal(3.33, Math.Sqrt((b1.U - 99.67) * (b1.U - 99.67) + b1.V * b1.V), 1);

        Partie trente = Jouer("s35-30m");
        Assert.Empty(trente.DuelsAeriens);
        Evenement tete = Assert.Single(trente.Tetes);
        Assert.Equal((17L, "A", 10, "non", "remise"), (tete.Pas, tete.Equipe, tete.Joueur!.Value, Texte(tete, "duel"), tete.Issue));
        Proche((65.28, 0.0), UV(tete.Position!.Value), "point de la tête de A10");
        Assert.Equal(2.60, Hauteur(tete), 2);
        BallonDisputeVu dispute = trente.Photos[2].BallonDispute!;
        Assert.Equal((10, true, 4, false), (dispute.DeA.Numero, dispute.DeA.PointDeTete, dispute.DeB.Numero, dispute.DeB.PointDeTete));
    }

    // ------------------------------------------------------------------ test 8 : qui va au ballon

    [Fact(DisplayName = "Jeu de tête, test de sens 8 (R108, tour 5), S58 : dès que le ballon est disputé, A4 est l'envoyé de A, vers son point de tête (9,52 ; 4,64), pas 15 (programme) ; B9, sans point de tête, est l'envoyé de B vers Z ; A4 court vers ce point (motif interception) ; A5 ne porte jamais le motif interception ni ballon_libre pendant le vol du centre. Variante « sans-regle » : c'est A5 qui y va")]
    public void Test8_QuiVaAuBallon()
    {
        Partie p = Jouer("s58");
        long premier = p.Photos.First(kv => kv.Value.BallonDispute != null).Key;
        BallonDisputeVu d = p.Photos[premier].BallonDispute!;
        Assert.Equal(premier, d.Depuis);
        Assert.Equal((4, true, 15L), (d.DeA.Numero, d.DeA.PointDeTete, d.DeA.PasDuBallon!.Value));
        Proche((9.52, 4.64), (d.DeA.X + 52.5, -d.DeA.Y), "point de tête de A4");
        Assert.Equal((9, false), (d.DeB.Numero, d.DeB.PointDeTete));
        Proche((9.0, 0.0), (d.DeB.X + 52.5, -d.DeB.Y), "point d'accès de B9 (Z)");
        // Gardé jusqu'à la tête : le choix et le point de tête de A4 ne changent plus ; B9, sans point de tête, garde le point de
        // chute, que R57 recalcule à chaque pas depuis le ballon (à 10⁻¹⁴ m près).
        Assert.All(p.Photos.Where(kv => kv.Key >= premier && kv.Key < 15), kv =>
            Assert.Equal((premier, d.DeA, 9, false), (kv.Value.BallonDispute!.Depuis, kv.Value.BallonDispute.DeA, kv.Value.BallonDispute.DeB.Numero, kv.Value.BallonDispute.DeB.PointDeTete)));
        Assert.Null(p.Photos[15].BallonDispute);

        Assert.Contains(p.Trames.Where(t => t.Pas < 15), t => Motif(t, "A", 4) == "interception");
        Assert.All(p.Trames.Where(t => t.Pas <= 15), t => Assert.DoesNotContain(Motif(t, "A", 5), new[] { "interception", "ballon_libre" }));
        // A4 se rapproche de son point de tête : à la tête, il en est à moins de 0,05 m.
        (double U, double V) a4 = UV(J(TrameDu(p, 15), "A", 4).Position);
        Assert.True(Math.Sqrt((a4.U - 9.52) * (a4.U - 9.52) + (a4.V - 4.64) * (a4.V - 4.64)) < 0.05, $"A4 en ({a4.U} ; {a4.V}) à la tête");

        Partie sans = Jouer("s58-sans-regle");
        Assert.Contains(sans.Trames.Where(t => t.Pas < 18), t => Motif(t, "A", 5) == "interception");
        Assert.DoesNotContain(sans.Trames.Where(t => t.Pas < 18), t => Motif(t, "A", 4) == "interception");
    }

    // ------------------------------------------------------------------ branches que les situations n'atteignent pas

    [Fact(DisplayName = "Jeu de tête, hors-jeu (précision de R85, valable pour R109) : S35 sans le gardien B1, B5 (u = 80) est l'avant-dernier défenseur et A10 est signalé ; au pas où il jouerait le ballon de la tête, le jeu s'arrête : lignes hors_jeu et ballon_mort, aucune ligne duel ni tete, la passe finit « hors_jeu »")]
    public void HorsJeu_AvantLaTete()
    {
        string racine = Depot.CopieDesDonnees();
        string chemin = Path.Combine(racine, "donnees", "situations", "s35.json");
        var situation = System.Text.Json.Nodes.JsonNode.Parse(File.ReadAllText(chemin))!;
        var joueurs = situation["joueurs"]!.AsArray();
        joueurs.Remove(joueurs.Single(j => (string)j!["equipe"]! == "B" && (int)j!["numero"]! == 1));
        File.WriteAllText(chemin, situation.ToJsonString());
        var donnees = new DonneesDuJeu(racine);
        MoteurAgents m = Moteur();
        EntreeDuMatch entree = CommandeSituation.Entree(donnees, m, donnees.LireSituation("s35"), 1);
        Evenement[] evenements = JournalDuMatch.Jouer(m, entree).Select(l => l.Ligne).OfType<Evenement>().ToArray();
        Assert.DoesNotContain(evenements, e => e.Genre == "duel" || e.Genre == "tete");
        Evenement horsJeu = evenements.Single(e => e.Genre == "hors_jeu");
        Assert.Equal((29L, "A", 10), (horsJeu.Pas, horsJeu.Equipe, horsJeu.Joueur!.Value));
        Assert.Equal("hors_jeu", evenements.Single(e => e.Genre == "passe").Issue);
    }

    [Theory(DisplayName = "Jeu de tête, R111, la direction d (repère de l'équipe qui dégage) : C hors de l'axe, w vers la touche la plus proche ; C dans l'axe, w du côté d'où vient le ballon (nul : +1) ; C au centre de son but, d0 = (1 ; 0) ; le mélange est à parts égales")]
    [InlineData(1, -42.5, -10.0, 0.0, 1)]   // A, u = 10, v = 10 : vers v > 0
    [InlineData(1, -42.5, 10.0, 0.0, -1)]   // A, u = 10, v = −10 : vers v < 0
    [InlineData(1, -42.5, 0.0, 3.0, 1)]     // A, dans l'axe, ballon venant vers y > 0 (v < 0) : w = +1
    [InlineData(1, -42.5, 0.0, -3.0, -1)]   // A, dans l'axe, ballon venant vers y < 0 (v > 0) : w = −1
    [InlineData(1, -42.5, 0.0, 0.0, 1)]     // A, dans l'axe, ballon sans vitesse de côté : w = +1
    [InlineData(-1, 42.5, 0.0, 0.0, 1)]     // B (sens −1), dans l'axe, même règle dans son repère
    public void R111_LaDirection(int sens, double cx, double cy, double vy, int signeDeW)
    {
        (double u, double v) = PhysiqueDuPas.DirectionDuDegagement(105.0, sens, cx, cy, vy);
        double cu = 52.5 + sens * cx, cv = -sens * cy;
        double n = Math.Sqrt(cu * cu + cv * cv);
        double su = cu / n, sv = cv / n + signeDeW, norme = Math.Sqrt(su * su + sv * sv);
        Assert.Equal(su / norme, u, 12);
        Assert.Equal(sv / norme, v, 12);
        // C au centre de son propre but : d0 = (1 ; 0), w = +1 (ballon sans vitesse de côté) : d = (1 ; 1) / √2.
        (double u0, double v0) = PhysiqueDuPas.DirectionDuDegagement(105.0, sens, -sens * 52.5, 0.0, 0.0);
        Assert.Equal(1 / Math.Sqrt(2), u0, 12);
        Assert.Equal(1 / Math.Sqrt(2), v0, 12);
    }

    [Theory(DisplayName = "Jeu de tête, réglages sans sens : duel_aerien.distance_degagement ou duel_aerien.vitesse_tete à 0 (la durée du vol d'un dégagement de la tête, R111, serait nulle ou infinie), duel_aerien.rayon négatif, arrêtent la situation avant de jouer, en français, sans trace de pile")]
    [InlineData("duel_aerien.distance_degagement", "0", "(elle vaut zéro). Attendu : un nombre plus grand que zéro : c'est la longueur visée d'un dégagement de la tête (R111)")]
    [InlineData("duel_aerien.vitesse_tete", "0", "(elle vaut zéro). Attendu : un nombre plus grand que zéro : la durée du vol d'un dégagement de la tête est sa longueur divisée par cette vitesse (R111)")]
    [InlineData("duel_aerien.rayon", "-1", "(elle est négative). Attendu : un nombre positif ou nul")]
    public void ReglagesSansSens(string nom, string valeur, string attendu)
    {
        string racine = Depot.CopieDesDonnees();
        string chemin = Path.Combine(racine, "donnees", "reglages", "agents.json");
        string texte = File.ReadAllText(chemin);
        var motif = new System.Text.RegularExpressions.Regex("(\"" + System.Text.RegularExpressions.Regex.Escape(nom) + "\":\\s*\\{\\s*\"valeur\":\\s*)[^,\\s]+,");
        Assert.Matches(motif, texte);
        File.WriteAllText(chemin, motif.Replace(texte, m => m.Groups[1].Value + valeur + ",", 1));
        var sortie = new StringWriter { NewLine = "\n" };
        var erreurs = new StringWriter { NewLine = "\n" };
        Assert.Equal(1, Application.Lancer(new[] { "situation", "s58", "--graine", "1", "--sans-ouvrir" }, sortie, erreurs, racine));
        Assert.Contains($"Le réglage « {nom} » du moteur agents a une valeur avec laquelle la physique ne peut pas calculer {attendu}. Corrige la valeur dans donnees/reglages/agents.json, puis relance.", erreurs.ToString());
        Assert.DoesNotContain("   at ", erreurs.ToString());
    }
}
