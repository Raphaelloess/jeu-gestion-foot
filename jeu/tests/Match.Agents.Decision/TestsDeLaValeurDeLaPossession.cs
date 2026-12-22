using System.Globalization;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Jeu.Commande;
using Jeu.Commande.Commandes;
using Jeu.Donnees;
using Jeu.Lot;
using Jeu.Match.Agents;
using Jeu.Match.Agents.Decision;
using Jeu.Match.Agents.Etat;
using Jeu.Match.Contrat;
using Jeu.Noyau;
using Xunit;

namespace Jeu.Tests.Decision;

/// <summary>
/// Lot « valeur de la possession » : R164 à R169 (specs/moteur-de-match/09-lot-valeur-de-la-possession.md).
/// Un test au moins par règle (son numéro est dans le nom), les tests de sens de la section 6 et les situations S110 à S116.
///
/// Les nombres attendus sont ceux de la spécification quand elle en écrit (S112, S113, S114, S116), relus sur des photos
/// fabriquées aux places exactes de la spécification (dans une scène jouée, un défenseur « libre » a déjà fait un pas quand
/// le porteur décide) ; les autres constats sont ceux que le MOTEUR RÉEL donne sur la graine 1 (relevés le 2026-12-21 par
/// « ./simu situation NOM --graine 1 --notes-du-porteur --sans-ouvrir »). Là où une scène ne montre pas le constat de la
/// spécification (S111 « ressortir », S115 « sans-mur »), le test garde ce que la règle FAIT, jamais un choix obtenu en
/// réglant une valeur. Aucun test sur un nombre de buts, de tirs ou de passes d'un match : des signaux, jamais des cibles.
/// </summary>
public class TestsDeLaValeurDeLaPossession
{
    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    private sealed record Partie(EntreeDuMatch Entree, List<LigneDuJournal> Lignes, List<DecisionNotee> Decisions,
        SortedDictionary<long, PhotoDeLInstant> Photos, MoteurAgents Moteur)
    {
        public string Empreinte => ((Fin)Lignes[^1]).Empreinte;
        /// <summary>La première décision du porteur de la scène (le pas 2, « controle.delai »).</summary>
        public DecisionNotee Premiere => Decisions.OrderBy(d => d.Pas).First();
        /// <summary>La Décision de la scène, pour relire après coup ce que le porteur lit sur une photo.</summary>
        public DecisionDesJoueurs Decision => Moteur.DecisionDuDernierMatch!;
        /// <summary>La photo sur laquelle le porteur décide au pas 2.</summary>
        public PhotoDeLInstant Photo => Photos[1];
    }

    /// <summary>Joue une situation du dépôt (ou d'une copie) : ses règles sont celles de sa clé « regles_allumees ».</summary>
    private static Partie Jouer(string situation, long graine = 1, string? racine = null, bool sansReductions = false)
    {
        var donnees = new DonneesDuJeu(racine ?? Depot.Racine);
        var decisions = new List<DecisionNotee>();
        var photos = new SortedDictionary<long, PhotoDeLInstant>();
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus, null, p => { photos[p.Pas] = p; return null!; }) { NotesDuPorteur = decisions.Add, SansReductionsDeLaPossession = sansReductions };
        EntreeDuMatch entree = CommandeSituation.Entree(donnees, m, donnees.LireSituation(situation), graine);
        return new Partie(entree, JournalDuMatch.Jouer(m, entree).Select(l => l.Ligne).ToList(), decisions, photos, m);
    }

    /// <summary>Une variante d'une scène du dépôt, écrite dans une copie des données sous le même nom.</summary>
    private static string Variante(string situation, Action<JsonObject> changer)
    {
        string racine = Depot.CopieDesDonnees();
        string chemin = Path.Combine(racine, "donnees", "situations", situation + ".json");
        JsonObject o = JsonNode.Parse(File.ReadAllText(chemin))!.AsObject();
        changer(o);
        File.WriteAllText(chemin, o.ToJsonString(new System.Text.Json.JsonSerializerOptions { WriteIndented = true }));
        return racine;
    }

    private static void Retirer(JsonObject situation, params string[] regles)
    {
        JsonArray allumees = situation["regles_allumees"]!.AsArray();
        foreach (string regle in regles) allumees.Remove(allumees.Single(r => (string)r! == regle)!);
    }

    private static OptionNotee Option(DecisionNotee d, string option, int? cible = null) =>
        d.Options.Single(o => o.Option == option && (cible == null || o.Cible == cible));

    private static void Proche(double attendu, double obtenu, string quoi, double tolerance = 1e-9) =>
        Assert.True(Math.Abs(attendu - obtenu) <= tolerance, $"{quoi} : attendu {attendu.ToString(Invariant)}, obtenu {obtenu.ToString(Invariant)}");

    private static JoueurVu Vu(PhotoDeLInstant photo, string equipe, int numero) => photo.Joueurs.Single(j => j.Equipe == equipe && j.Numero == numero);

    /// <summary>La photo, avec un joueur changé. Repère du journal : x = u − 52,5 ; y = −v.</summary>
    private static PhotoDeLInstant Avec(PhotoDeLInstant photo, string equipe, int numero, Func<JoueurVu, JoueurVu> changer) =>
        photo with { Joueurs = photo.Joueurs.Select(j => j.Equipe == equipe && j.Numero == numero ? changer(j) : j).ToArray() };

    private static double Reglage(Partie p, string nom) => new LecteurDeReglages(p.Entree.ReglagesMoteur).Demander(nom);

    private const string R164 = "possession_a_plusieurs_coups", R165 = "meme_tir_partout", R166 = "conduite_comme_le_duel",
        R167 = "attente_comme_le_duel", R168 = "tir_consomme_la_possession", R169 = "attente_sans_le_meme_tir";
    private static readonly string[] Lot = { R164, R165, R166, R167, R168, R169 };

    // ================================================================== interrupteurs et réglages

    [Fact(DisplayName = "R164 à R169, interrupteurs : six règles, six interrupteurs, tous éteints dans le jeu ; le groupe « AvecValeurDeLaPossession » les allume et les éteint tous les six, chacun se règle seul ; leurs clés de « regles_allumees » sont les six dernières avant celle du duel prévu « comme le moteur », dans la liste du moteur et dans celle des Données, dans le même ordre")]
    public void Interrupteurs()
    {
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Assert.False(m.AvecValeurDeLaPossession);
        Assert.False(m.AvecPossessionAPlusieursCoups || m.AvecMemeTirPartout || m.AvecConduiteCommeLeDuel || m.AvecAttenteCommeLeDuel
            || m.AvecTirQuiConsommeLaPossession || m.AvecAttenteSansLeMemeTir);
        m.AvecValeurDeLaPossession = true;
        Assert.True(m.AvecPossessionAPlusieursCoups && m.AvecMemeTirPartout && m.AvecConduiteCommeLeDuel && m.AvecAttenteCommeLeDuel
            && m.AvecTirQuiConsommeLaPossession && m.AvecAttenteSansLeMemeTir);
        m.AvecMemeTirPartout = false;
        Assert.False(m.AvecValeurDeLaPossession);
        Assert.True(m.AvecPossessionAPlusieursCoups && m.AvecAttenteSansLeMemeTir);
        m.AvecValeurDeLaPossession = false;
        Assert.False(m.AvecPossessionAPlusieursCoups || m.AvecConduiteCommeLeDuel || m.AvecAttenteCommeLeDuel || m.AvecTirQuiConsommeLaPossession || m.AvecAttenteSansLeMemeTir);

        Assert.Equal(Lot, new[] { MoteurAgents.ReglePossessionAPlusieursCoups, MoteurAgents.RegleMemeTirPartout, MoteurAgents.RegleConduiteCommeLeDuel,
            MoteurAgents.RegleAttenteCommeLeDuel, MoteurAgents.RegleTirConsommeLaPossession, MoteurAgents.RegleAttenteSansLeMemeTir });
        // Reprise du 2026-12-21 : après les six règles, la liste porte l'interrupteur du duel prévu « comme le moteur » (TestsDuDuelPrevuCommeLeMoteur).
        // Chantier 5 (2026-12-21) : puis les quatre règles R170 à R173 (TestsDesContactsEtDuelsChantier5) : cinq noms après les six du lot.
        Assert.Equal(Lot, MoteurAgents.ReglesQuOnPeutAllumer.SkipLast(24).TakeLast(6));
        Assert.Equal(Lot, LectureDesSituations.ReglesQuOnPeutAllumer.SkipLast(24).TakeLast(6));
        Assert.Equal(InterrupteursDeLaValeurDeLaPossession.Eteints, new InterrupteursDeLaValeurDeLaPossession(false, false, false, false, false, false, false));
        Assert.True(InterrupteursDeLaValeurDeLaPossession.Allumes.UneRegleAllumee);
        Assert.False(InterrupteursDeLaValeurDeLaPossession.Eteints.UneRegleAllumee);
    }

    [Theory(DisplayName = "R164, R168, réglages : « possession.passes_suivantes » hors de 0, 1, 2 (ou pas entier) et « tir.part_reprise » hors de 0 à 1 sont refusés en clair, avec le nom du réglage ; les bornes sont acceptées")]
    [InlineData("\"possession.passes_suivantes\": {\n      \"valeur\": 1,", "\"possession.passes_suivantes\": {\n      \"valeur\": 3,", "possession.passes_suivantes")]
    [InlineData("\"possession.passes_suivantes\": {\n      \"valeur\": 1,", "\"possession.passes_suivantes\": {\n      \"valeur\": 1.5,", "possession.passes_suivantes")]
    [InlineData("\"possession.passes_suivantes\": {\n      \"valeur\": 1,", "\"possession.passes_suivantes\": {\n      \"valeur\": -1,", "possession.passes_suivantes")]
    [InlineData("\"tir.part_reprise\": {\n      \"valeur\": 0.15,", "\"tir.part_reprise\": {\n      \"valeur\": 1.2,", "tir.part_reprise")]
    [InlineData("\"tir.part_reprise\": {\n      \"valeur\": 0.15,", "\"tir.part_reprise\": {\n      \"valeur\": -0.1,", "tir.part_reprise")]
    [InlineData("\"possession.passes_suivantes\": {\n      \"valeur\": 1,", "\"possession.passes_suivantes\": {\n      \"valeur\": 2,", null)]
    [InlineData("\"possession.passes_suivantes\": {\n      \"valeur\": 1,", "\"possession.passes_suivantes\": {\n      \"valeur\": 0,", null)]
    [InlineData("\"tir.part_reprise\": {\n      \"valeur\": 0.15,", "\"tir.part_reprise\": {\n      \"valeur\": 1,", null)]
    [InlineData("\"tir.part_reprise\": {\n      \"valeur\": 0.15,", "\"tir.part_reprise\": {\n      \"valeur\": 0,", null)]
    public void Reglages_Refus(string ancien, string nouveau, string? nomRefuse)
    {
        string racine = Depot.CopieDesDonnees();
        Depot.Remplacer(racine, "donnees/reglages/agents.json", ancien, nouveau);
        if (nomRefuse == null)
        {
            Assert.NotEqual("", Jouer("s114", 1, racine).Empreinte);
            return;
        }
        Exception e = Assert.ThrowsAny<Exception>(() => Jouer("s114", 1, racine));
        Assert.Contains(nomRefuse, e.Message);
        Assert.Contains("donnees/reglages/agents.json", e.Message);
    }

    // ================================================================== R164 : S110, la suite

    private static readonly Lazy<Partie> S110 = new(() => Jouer("s110"));

    [Fact(DisplayName = "R164, S110 « ressortir pour renverser » : A10, devant un mur, passe en retrait à A6 ; la note de cette passe porte la composante « suite », « SuiteDe » vers A7 (passe_sol 7), V_1 (la suite) au-dessus de V_0 (le fond du lieu), et elle dépasse la note du tir ; pour chaque option qui lit V_n : V_1 ≥ V_0")]
    public void R164_S110_RessortirPourRenverser()
    {
        DecisionNotee d = S110.Value.Premiere;
        Assert.Equal(("A", 10, 2L), (d.Equipe, d.Numero, d.Pas));
        Assert.Equal(("passe_sol", (int?)6), (d.Choix, d.CibleDuChoix));
        OptionNotee passe = Option(d, "passe_sol", 6), tir = Option(d, "tir");
        ValeurNotee v = passe.Valeur!;
        Assert.Equal(DecisionDesJoueurs.ComposanteSuite, v.Composante);
        Assert.Equal("passe_sol 7", v.SuiteDe);
        Assert.True(v.Suite > v.V0, "la suite dépasse la valeur du lieu");
        Assert.Equal(v.Suite, v.Q);
        Assert.True(passe.NoteSansBruit > tir.NoteSansBruit, "la passe vers A6 dépasse le tir");
        foreach (OptionNotee o in d.Options.Where(o => o.Valeur?.V0 != null))
            Assert.True(o.Valeur!.Q >= o.Valeur.V0, $"{o.Option} {o.Cible} : V_1 {o.Valeur.Q} sous V_0 {o.Valeur.V0}");
        // Un événement « passe » vers A6 au pas 2 : le choix est joué.
        Evenement joue = S110.Value.Lignes.OfType<Evenement>().First(e => e.Genre == "passe");
        Assert.Equal((2L, (int?)10), (joue.Pas, joue.Joueur));
    }

    [Fact(DisplayName = "R164, S110 « sans-suite » (R164 éteinte) : la passe vers A6 ne vaut que Q(A6), la carte de fond du lieu (0,0354 à 27 m), aucun champ V0, Suite ni SuiteDe ; A10 ne passe pas à A6 ; les options qui ne lisent pas la suite (le tir) gardent leur note au bit près")]
    public void R164_S110_SansSuite()
    {
        DecisionNotee avec = S110.Value.Premiere, sans = Jouer("s110-sans-suite").Premiere;
        ValeurNotee v = Option(sans, "passe_sol", 6).Valeur!;
        Assert.Equal("fond", v.Composante);
        Assert.Null(v.V0);
        Assert.Null(v.Suite);
        Assert.Null(v.SuiteDe);
        Proche(0.0354, v.Q, "Q(A6), le fond", 0.0005);
        Assert.Equal(Option(avec, "passe_sol", 6).Valeur!.V0, v.Q);
        Assert.NotEqual(("passe_sol", (int?)6), (sans.Choix, sans.CibleDuChoix));
        Assert.Equal(Option(avec, "tir").NoteSansBruit, Option(sans, "tir").NoteSansBruit);
    }

    [Fact(DisplayName = "R164, S110 « aile-fermee » (B7 à 2,5 m de A7) : la suite vers A7 tombe ; la passe vers A6 garde une suite plus faible, vers un autre partenaire nommé dans « SuiteDe » (le une-deux avec A10), et A10 ne passe plus à A6")]
    public void R164_S110_AileFermee()
    {
        DecisionNotee ouverte = S110.Value.Premiere, fermee = Jouer("s110-aile-fermee").Premiere;
        ValeurNotee v = Option(fermee, "passe_sol", 6).Valeur!;
        Assert.NotEqual("passe_sol 7", v.SuiteDe);
        Assert.Equal("passe_sol 10", v.SuiteDe);
        Assert.True(v.Q < Option(ouverte, "passe_sol", 6).Valeur!.Q, "la suite vaut moins, l'aile fermée");
        Assert.NotEqual(("passe_sol", (int?)6), (fermee.Choix, fermee.CibleDuChoix));
    }

    [Fact(DisplayName = "R164, test de sens 2 : « possession.passes_suivantes » = 0, la règle allumée ne change rien : S110 donne les notes de « sans-suite » au bit près, et la même empreinte")]
    public void R164_ZeroPasseSuivante_AucuneDifference()
    {
        string racine = Depot.CopieDesDonnees();
        Depot.Remplacer(racine, "donnees/reglages/agents.json", "\"possession.passes_suivantes\": {\n      \"valeur\": 1,", "\"possession.passes_suivantes\": {\n      \"valeur\": 0,");
        Partie zero = Jouer("s110", 1, racine), sans = Jouer("s110-sans-suite", 1, racine);
        Assert.Equal(sans.Empreinte, zero.Empreinte);
        Assert.Equal(sans.Decisions.Count, zero.Decisions.Count);
        foreach ((DecisionNotee a, DecisionNotee b) in zero.Decisions.Zip(sans.Decisions))
            Assert.Equal(b.Options.Select(o => (o.Option, o.Cible, o.NoteSansBruit, o.Note)), a.Options.Select(o => (o.Option, o.Cible, o.NoteSansBruit, o.Note)));
    }

    [Fact(DisplayName = "R164, test de sens 3 : aucun tirage nouveau : avec ou sans la règle, la scène S110 tire le même nombre de fois dans le flux « decision » jusqu'à la première décision (le bruit de chaque option, dans l'ordre de R32) : les options sont les mêmes, dans le même ordre, et le bruit ajouté à chacune est le même")]
    public void R164_AucunTirageNouveau()
    {
        DecisionNotee avec = S110.Value.Premiere, sans = Jouer("s110-sans-suite").Premiere;
        Assert.Equal(sans.Options.Select(o => (o.Option, o.Cible)), avec.Options.Select(o => (o.Option, o.Cible)));
        foreach ((OptionNotee a, OptionNotee s) in avec.Options.Zip(sans.Options))
            Proche(s.Note - s.NoteSansBruit, a.Note - a.NoteSansBruit, $"bruit de {a.Option} {a.Cible}", 1e-12);
    }

    // ================================================================== S111 : les scènes du chantier 3

    [Fact(DisplayName = "S111 « ressortir » (S88 rejouée, R164 à R169 allumées) : le constat de la spécification (A6 passe vers A4) N'EST PAS tenu : A6 conduit de côté (conduite_gauche, duel prévu sans tacle : Pdef 0,40 sous le seuil, p = 1). L'ablation par interrupteur dit quelle règle le change : sans R166 seule, A6 passe vers A4 comme dans S88 ; sans chacune des cinq autres, il conduit toujours. Signalé à design-tactique, rien n'est réglé")]
    public void S111_Ressortir_R166ChangeLeChoix()
    {
        DecisionNotee tout = Jouer("s111-ressortir").Premiere;
        Assert.Equal("conduite_gauche", tout.Choix);
        DuelPrevu duel = Option(tout, "conduite_gauche").Valeur!.Duel!.Value;
        Assert.Equal(8, duel.Presseur);
        Assert.NotNull(duel.Contact);
        Proche(0.40, duel.Pdef!.Value, "Pdef au contact");
        Assert.Equal(0.0, duel.Perte);
        DecisionNotee sansR166 = Jouer("s111-ressortir", 1, Variante("s111-ressortir", o => Retirer(o, R166))).Premiere;
        Assert.Equal(("passe_sol", (int?)4), (sansR166.Choix, sansR166.CibleDuChoix));
        foreach (string regle in new[] { R164, R165, R167, R168, R169 })
            Assert.Equal("conduite_gauche", Jouer("s111-ressortir", 1, Variante("s111-ressortir", o => Retirer(o, regle))).Premiere.Choix);
    }

    [Fact(DisplayName = "S111 « attendre » (S90 rejouée, R164 à R169 allumées) : comme S90 avant le lot (point P3 de sa relecture), A10 conduit au lieu d'attendre ; avec le lot la temporisation n'a jamais la composante « tir » (R169) et personne ne vient (R167 : p_t = 1) ; la suite (R164) change la conduite choisie (gauche au lieu de but), ce que l'ablation montre")]
    public void S111_Attendre()
    {
        Partie p = Jouer("s111-attendre");
        Assert.Equal("conduite_gauche", p.Premiere.Choix);
        foreach (DecisionNotee d in p.Decisions)
        {
            OptionNotee t = Option(d, "temporisation");
            Assert.NotEqual("tir", t.Valeur!.Composante);
            Assert.Equal(1.0, t.Reussite);
        }
        Assert.Equal("conduite_but", Jouer("s111-attendre", 1, Variante("s111-attendre", o => Retirer(o, R164))).Premiere.Choix);
        Assert.Equal("conduite_but", Jouer("s111-attendre", 1, Variante("s111-attendre", o => Retirer(o, Lot))).Premiere.Choix);
    }

    // ================================================================== R165 : le même tir partout

    [Theory(DisplayName = "R165, test exact : sans rien d'acquis, ModeleDuTir.MeilleureSomme rend la somme de ChoisirLaVisee, au bit près (sommes entières), avec ou sans ses réductions exactes, sur trois photos : S83, s59 et S116 ; avec un acquis au-dessus de la vraie chance elle ne rend jamais plus que la vraie somme, et avec un acquis juste dessous elle rend la vraie somme")]
    [InlineData("s83")]
    [InlineData("s59")]
    [InlineData("s116")]
    [InlineData("s110")]
    [InlineData("s115")]
    public void R165_MeilleureSomme_EgaleLeChoixDeLaVisee(string situation)
    {
        Partie p = Jouer(situation);
        ModeleDuTir modele = p.Decision.ModeleDuTir;
        foreach (PhotoDeLInstant photo in new[] { p.Photos[1], p.Photos[p.Photos.Keys.Max() / 2] })
            foreach (JoueurVu tireur in photo.Joueurs.Where(j => !j.EstGardien))
            {
                // Une copie de la photo : le cache de ChoisirLaVisee (même photo, même tireur) ne sert pas.
                long attendue = modele.ChoisirLaVisee(photo with { Pas = photo.Pas }, tireur).Somme;
                Assert.Equal(attendue, modele.MeilleureSomme(photo, tireur, 0.0, null, out _));
                Assert.Equal(attendue, modele.MeilleureSomme(photo, tireur, 0.0, null, out _, sansReductions: true));
                double chance = (double)attendue / modele.UniteDesSommes;
                Assert.True(modele.MeilleureSomme(photo, tireur, chance + 0.01, null, out _) <= attendue);
                Assert.Equal(attendue, modele.MeilleureSomme(photo, tireur, chance - 0.01, null, out _));
                Assert.Equal(attendue, modele.MeilleureSomme(photo, tireur, chance + 0.01, null, out _, sansReductions: true));
            }
    }

    [Fact(DisplayName = "R165, S116 « le même tir partout » : sur la photo de S83 (A10 à 16 m dans l'axe, gardien en place), la chance de tir du lieu de A10, Qtir(A10, P0, 0), est la chance c de son tir, au bit près (la somme du choix de la visée) ; « sans-regle » (3 points au sol) : Qtir ≤ c")]
    public void R165_S116_LeMemeTirPartout()
    {
        Partie avec = Jouer("s116"), sans = Jouer("s116-sans-regle");
        JoueurVu a10 = Vu(avec.Photo, "A", 10);
        ModeleDuTir modele = avec.Decision.ModeleDuTir;
        double c = (double)modele.ChoisirLaVisee(avec.Photo with { Pas = avec.Photo.Pas }, a10).Somme / modele.UniteDesSommes;
        Assert.Equal(c, avec.Decision.ChanceDeTirLue(avec.Photo, a10));
        Proche(c, Option(avec.Premiere, "tir").Reussite, "la chance du tir de A10 dans ses notes", 1e-12);
        double auSol = sans.Decision.ChanceDeTirLue(sans.Photo, Vu(sans.Photo, "A", 10));
        Assert.True(auSol <= c, $"3 points au sol : {auSol} au-dessus de c = {c}");
        // La règle ne change pas le tir du porteur : sa note est la même dans les deux scènes.
        Assert.Equal(Option(sans.Premiere, "tir").NoteSansBruit, Option(avec.Premiere, "tir").NoteSansBruit);
    }

    // ================================================================== le duel prévu, R166, R167 : S112, S113

    /// <summary>La photo de la décision de la scène, le défenseur B6 remis à la place exacte de la spécification (u ; 0), à la vitesse « versLePorteur » (m/s) vers le porteur.</summary>
    private static PhotoDeLInstant AvecB6(Partie p, double u, double versLePorteur) =>
        Avec(p.Photo, "B", 6, j => j with { X = u - 52.5, Y = 0.0, Vx = -versLePorteur, Vy = 0.0 });

    private static DuelPrevu DuelDeLaConduite(string situation, double vitesseDeB6 = 0.0)
    {
        Partie p = Jouer(situation);
        PhotoDeLInstant photo = AvecB6(p, 78.0, vitesseDeB6);
        return p.Decision.DuelPrevuPour(photo, Vu(photo, "A", 7), conduiteVersLeBut: true);
    }

    [Fact(DisplayName = "R166, S112 « conduire face à un défenseur », nombres de la spécification, sur la photo à ses places exactes (A7 en (70 ; 0), B6 désigné en (78 ; 0), B4 en (80 ; 3) qui couvre) : B6 à l'arrêt, contact au pas 9, défenseur arrivé, Pdef = 0,55, perte 0,495, p = 0,505 ; « il-arrive » (B6 à 3 m/s) : contact au pas 7, même chance ; « pas-couvert » : aucun contact, p = 1 ; « dribbleur » (dribble 70) : Pdef = 0,43 sous le seuil, pas de tacle prévu, p = 1")]
    public void R166_S112_NombresDeLaSpecification()
    {
        DuelPrevu couvert = DuelDeLaConduite("s112");
        Assert.Equal(((int?)9, (int?)6), (couvert.Contact, couvert.Presseur));
        Assert.True(couvert.Arrive == true);
        Proche(0.55, couvert.Pdef!.Value, "Pdef, couvert");
        Proche(0.495, couvert.Perte, "perte, couvert");
        Proche(0.505, couvert.PGarde, "p, couvert");

        DuelPrevu ilArrive = DuelDeLaConduite("s112-il-arrive", 3.0);
        Assert.Equal(7, ilArrive.Contact);
        Assert.True(ilArrive.Arrive == true);
        Proche(0.505, ilArrive.PGarde, "p, il arrive");

        DuelPrevu pasCouvert = DuelDeLaConduite("s112-pas-couvert");
        Assert.Null(pasCouvert.Contact);
        Assert.Equal(6, pasCouvert.Presseur);
        Assert.Equal(1.0, pasCouvert.PGarde);

        DuelPrevu dribbleur = DuelDeLaConduite("s112-dribbleur");
        Assert.Equal(9, dribbleur.Contact);
        Proche(0.43, dribbleur.Pdef!.Value, "Pdef, dribbleur");
        Assert.Equal(1.0, dribbleur.PGarde);
    }

    [Fact(DisplayName = "R166, test de sens 5 (R83 au bit près) : à la photo de contact du duel prévu de S112, la fonction de la Physique (ChanceDuDuelAuSol.Estimer) donne la même Pdef, au bit près ; le porteur y est en (75 ; 0) à sa vitesse de conduite, le défenseur à 1,5 m, à l'arrêt")]
    public void R166_S112_MemeChanceQueLaPhysique()
    {
        Partie p = Jouer("s112");
        PhotoDeLInstant photo = AvecB6(p, 78.0, 0.0);
        DuelPrevu duel = p.Decision.DuelPrevuPour(photo, Vu(photo, "A", 7), conduiteVersLeBut: true);
        JoueurVu porteur = duel.PorteurAuContact!, defenseur = duel.DefenseurAuContact!;
        Proche(75.0 - 52.5, porteur.X, "le porteur au contact");
        Proche(5.6, porteur.Vx, "sa vitesse de conduite");
        Proche(1.5, defenseur.X - porteur.X, "la distance du tacle");
        Assert.Equal((0.0, 0.0), (defenseur.Vx, defenseur.Vy));
        var physique = new ChanceDuDuelAuSol(new LecteurDeReglages(p.Entree.ReglagesMoteur));
        PhotoDeLInstant contact = photo with { Joueurs = photo.Joueurs.Select(j => j.Equipe == "A" && j.Numero == 7 ? porteur : j.Equipe == "B" && j.Numero == 6 ? defenseur : j).ToArray() };
        Assert.Equal(duel.Pdef, physique.Estimer(contact, porteur, defenseur).ChanceDuDefenseur);
    }

    [Fact(DisplayName = "R166, S112 jouée : dans les notes du porteur, la conduite vers le but porte le duel prévu (presseur 6, contact, Pdef 0,55, perte 0,495) et p = 0,505 ; « pas-couvert » et « dribbleur » : p = 1 ; « sans-regle » (R44) : p = 0,8425 (0,85 à la main : B6, libre, a déjà fait un pas), sans duel prévu ; R166 ne change ni D, ni Q, ni la valeur de la perte de l'option")]
    public void R166_S112_NotesDuPorteur()
    {
        OptionNotee avec = Option(Jouer("s112").Premiere, "conduite_but"), sans = Option(Jouer("s112-sans-regle").Premiere, "conduite_but");
        DuelPrevu duel = avec.Valeur!.Duel!.Value;
        Assert.Equal(((int?)9, (int?)6), (duel.Contact, duel.Presseur));
        Proche(0.55, duel.Pdef!.Value, "Pdef");
        Proche(0.505, avec.Reussite, "p de la conduite");
        Proche(0.505, Option(Jouer("s112-il-arrive").Premiere, "conduite_but").Reussite, "p, il arrive");
        Assert.Equal(1.0, Option(Jouer("s112-pas-couvert").Premiere, "conduite_but").Reussite);
        Assert.Equal(1.0, Option(Jouer("s112-dribbleur").Premiere, "conduite_but").Reussite);
        Assert.Null(sans.Valeur!.Duel);
        Proche(0.8425, sans.Reussite, "p de R44", 0.0001);
        Assert.Equal((sans.X, sans.Y, sans.Valeur.Q, sans.Valeur.QAdv), (avec.X, avec.Y, avec.Valeur.Q, avec.Valeur.QAdv));
    }

    private static DuelPrevu DuelDeLAttente(string situation, double uDeB6 = 83.0, double vitesseDeB6 = 3.0)
    {
        Partie p = Jouer(situation);
        PhotoDeLInstant photo = AvecB6(p, uDeB6, vitesseDeB6);
        return p.Decision.DuelPrevuPour(photo, Vu(photo, "A", 8), conduiteVersLeBut: false);
    }

    [Fact(DisplayName = "R167, S113 « attendre face à un défenseur », nombres de la spécification, sur la photo à ses places exactes (A8 en (80 ; 0) à l'arrêt, B6 désigné en (83 ; 0) qui vient à 3 m/s) : B6 dernier défenseur, contact au pas 4, arrivé, Pdef = 0,65, perte 0,585, p_t = 0,415 ; « pas-couvert » (B4 en (95 ; 10) : B6 n'est ni couvert ni dernier) : il s'arrête à 2 m, aucun contact, p_t = 1")]
    public void R167_S113_NombresDeLaSpecification()
    {
        DuelPrevu seul = DuelDeLAttente("s113");
        Assert.Equal(((int?)4, (int?)6), (seul.Contact, seul.Presseur));
        Assert.True(seul.Arrive == true);
        Proche(0.65, seul.Pdef!.Value, "Pdef");
        Proche(0.585, seul.Perte, "perte");
        Proche(0.415, seul.PGarde, "p_t");

        DuelPrevu pasCouvert = DuelDeLAttente("s113-pas-couvert");
        Assert.Null(pasCouvert.Contact);
        Assert.Equal(1.0, pasCouvert.PGarde);
    }

    [Fact(DisplayName = "R167, S113 jouée : dans les notes du porteur, la temporisation porte le duel prévu (presseur 6, contact au pas 4, Pdef 0,65) et p_t = 0,415 ; « pas-couvert » : aucun contact, p_t = 1 ; « sans-regle » (R141, 3) : p_t = 0,5 dans les deux cas, sans duel prévu")]
    public void R167_S113_NotesDuPorteur()
    {
        OptionNotee avec = Option(Jouer("s113").Premiere, "temporisation");
        DuelPrevu duel = avec.Valeur!.Duel!.Value;
        Assert.Equal(((int?)4, (int?)6), (duel.Contact, duel.Presseur));
        Proche(0.65, duel.Pdef!.Value, "Pdef");
        Proche(0.415, avec.Reussite, "p_t");
        OptionNotee pasCouvert = Option(Jouer("s113-pas-couvert").Premiere, "temporisation");
        Assert.Null(pasCouvert.Valeur!.Duel!.Value.Contact);
        Assert.Equal(1.0, pasCouvert.Reussite);
        OptionNotee sans = Option(Jouer("s113-sans-regle").Premiere, "temporisation");
        Assert.Null(sans.Valeur!.Duel);
        Proche(0.5, sans.Reussite, "p_t de R141, 3", 1e-6);
        // Sans le duel prévu, la couverture de B6 ne change rien à p_t : la même scène sans R167, avec B4 posé, garde 0,5.
        OptionNotee sansPasCouvert = Option(Jouer("s113-pas-couvert", 1, Variante("s113-pas-couvert", o => Retirer(o, R167))).Premiere, "temporisation");
        Proche(0.5, sansPasCouvert.Reussite, "p_t de R141, 3, pas couvert", 1e-6);
    }

    [Fact(DisplayName = "Le duel prévu, tests de sens 5 et 6 : p_garde reste entre 0,05 et 1 ; il vaut 1 sans adversaire de champ (S114 : personne ne peut venir) ; un défenseur plus loin ne fait jamais monter la perte (S112, B6 de 76 à 90 m ; S113, B6 de 81,5 à 90 m) ; un défenseur à « defense.distance_cadrage » qui n'est ni couvert ni dernier ne donne jamais de perte, à l'arrêt comme lancé (R167)")]
    public void DuelPrevu_TestsDeSens()
    {
        Partie seul = Jouer("s114");
        JoueurVu a10 = Vu(seul.Photo, "A", 10);
        foreach (bool conduite in new[] { true, false })
        {
            DuelPrevu d = seul.Decision.DuelPrevuPour(seul.Photo, a10, conduite);
            Assert.Equal(((int?)null, (int?)null, 1.0), (d.Contact, d.Presseur, d.PGarde));
        }

        Partie s112 = Jouer("s112"), s113 = Jouer("s113"), pasCouvert = Jouer("s113-pas-couvert");
        double avant = double.PositiveInfinity;
        for (double u = 76.0; u <= 90.0; u += 0.5)
        {
            PhotoDeLInstant photo = AvecB6(s112, u, 0.0);
            DuelPrevu d = s112.Decision.DuelPrevuPour(photo, Vu(photo, "A", 7), conduiteVersLeBut: true);
            Assert.InRange(d.PGarde, 0.05, 1.0);
            Assert.True(d.Perte <= avant, $"S112, B6 en {u} : la perte monte de {avant} à {d.Perte}");
            avant = d.Perte;
        }
        Assert.Equal(0.0, avant);
        avant = double.PositiveInfinity;
        for (double u = 81.5; u <= 90.0; u += 0.5)
        {
            PhotoDeLInstant photo = AvecB6(s113, u, 3.0);
            DuelPrevu d = s113.Decision.DuelPrevuPour(photo, Vu(photo, "A", 8), conduiteVersLeBut: false);
            Assert.InRange(d.PGarde, 0.05, 1.0);
            Assert.True(d.Perte <= avant, $"S113, B6 en {u} : la perte monte de {avant} à {d.Perte}");
            avant = d.Perte;
        }
        Assert.Equal(0.0, avant);

        double cadrage = Reglage(pasCouvert, "defense.distance_cadrage");
        foreach (double vitesse in new[] { 0.0, 3.0, 7.0 })
        {
            PhotoDeLInstant photo = AvecB6(pasCouvert, 80.0 + cadrage, vitesse);
            DuelPrevu d = pasCouvert.Decision.DuelPrevuPour(photo, Vu(photo, "A", 8), conduiteVersLeBut: false);
            Assert.Equal(((int?)null, 0.0), (d.Contact, d.Perte));
        }
    }

    // ================================================================== R168 : S114, le tir écrit ce qui reste

    [Fact(DisplayName = "R168, S114 « le tir écrit ce qui reste », nombres de la spécification : à 16 m dans l'axe la carte de fond vaut 0,04557 ; un tir de chance 0,10 vaut 0,10 + 0,9 × (0,15 × 0,04557 − 0,85 × 0,005) = 0,10233 ; de chance 0 : 0,00259 ; de chance 1 : 1 ; la même écriture pour une chance de lieu ; règle éteinte : 0,10 − 0,9 × 0,005 = 0,0955")]
    public void R168_S114_NombresDeLaSpecification()
    {
        Partie p = Jouer("s114");
        DecisionDesJoueurs d = p.Decision;
        double fond = d.CarteDeFond(16.0);
        Proche(0.04557, fond, "B(16 m)", 0.00001);
        Proche(0.10233, d.ValeurDUnTir(0.10, fond), "tir de chance 0,10", 0.00001);
        Proche(0.00259, d.ValeurDUnTir(0.0, fond), "tir de chance 0", 0.00001);
        Assert.Equal(1.0, d.ValeurDUnTir(1.0, fond));
        Assert.Equal(0.15 * fond - 0.85 * 0.005, d.ResteApresLeTir(fond));
        Proche(0.0955, 0.10 - 0.9 * Reglage(p, "valeur.plancher"), "règle éteinte");
    }

    [Fact(DisplayName = "R168, S114 jouée : la note du tir de A10 (seul à 16 m dans l'axe, crans 3 : préférences nulles) est c + (1 − c) × (r × B(P0) − (1 − r) × plancher), c lue dans ses notes ; « sans-regle » : c − (1 − c) × plancher ; la chance c et la ligne « tir » du journal (p_estime) ne changent pas")]
    public void R168_S114_NoteDuTir()
    {
        Partie avec = Jouer("s114"), sans = Jouer("s114-sans-regle");
        OptionNotee tir = Option(avec.Premiere, "tir"), tirSans = Option(sans.Premiere, "tir");
        double c = tir.Reussite, plancher = Reglage(avec, "valeur.plancher");
        Assert.Equal(c, tirSans.Reussite);
        Proche(avec.Decision.ValeurDUnTir(c, avec.Decision.CarteDeFond(16.0)), tir.NoteSansBruit, "note du tir, R168", 1e-12);
        Proche(c - (1.0 - c) * plancher, tirSans.NoteSansBruit, "note du tir, règle éteinte", 1e-12);
        Assert.True(tir.NoteSansBruit > tirSans.NoteSansBruit);
    }

    [Fact(DisplayName = "R168, test de sens 2 : « tir.part_reprise » = 0, la règle allumée donne au tir du porteur la note c − (1 − c) × plancher, celle de « sans-regle » au bit près (S114) ; les tirs imaginés, eux, restent écrits par R168, 2 (c_L − (1 − c_L) × plancher au lieu de la chance brute) : les lieux valent un peu moins que règle éteinte")]
    public void R168_PartDeRepriseNulle_AucuneDifference()
    {
        string racine = Depot.CopieDesDonnees();
        Depot.Remplacer(racine, "donnees/reglages/agents.json", "\"tir.part_reprise\": {\n      \"valeur\": 0.15,", "\"tir.part_reprise\": {\n      \"valeur\": 0,");
        Partie zero = Jouer("s114", 1, racine), sans = Jouer("s114-sans-regle", 1, racine);
        OptionNotee tir = Option(zero.Premiere, "tir"), tirSans = Option(sans.Premiere, "tir");
        Assert.Equal((tirSans.Reussite, tirSans.NoteSansBruit, tirSans.Note), (tir.Reussite, tir.NoteSansBruit, tir.Note));
        Assert.Equal(tir.Reussite - (1.0 - tir.Reussite) * Reglage(zero, "valeur.plancher"), tir.NoteSansBruit);
        Assert.Equal(-Reglage(zero, "valeur.plancher"), zero.Decision.ResteApresLeTir(0.04557));
        OptionNotee conduite = Option(zero.Premiere, "conduite_but"), conduiteSans = Option(sans.Premiere, "conduite_but");
        Assert.True(conduite.Valeur!.Q < conduiteSans.Valeur!.Q, "R168, 2 : un tir imaginé raté rend le ballon");
    }

    // ================================================================== R169 : S115, attendre ne vaut pas le même tir

    [Fact(DisplayName = "R169, S115 « attendre ne vaut pas le même tir » : devant le mur, la temporisation de A10 a la composante « attente » (N*, la passe vers A9 dans une demi-seconde), jamais « tir » ; A10 ne tire pas à la première décision ; « sans-regle » (R169 éteinte, R167 allumée : personne ne vient, p_t = 1) : la part « rester » de la temporisation est Q(P0, Δ) avec la composante « tir », au-dessus de celle de la règle (le défaut du diagnostic, montré pour mémoire) ; aucune autre option ne change de note")]
    public void R169_S115_AttendreNeVautPasLeMemeTir()
    {
        Partie avec = Jouer("s115"), sans = Jouer("s115-sans-regle");
        OptionNotee attente = Option(avec.Premiere, "temporisation"), attenteSans = Option(sans.Premiere, "temporisation");
        Assert.Equal(DecisionDesJoueurs.ComposanteAttente, attente.Valeur!.Composante);
        Assert.StartsWith("passe_sol 9", attente.Valeur.AttenteDe);
        Assert.NotEqual("tir", avec.Premiere.Choix);
        Assert.Equal("tir", attenteSans.Valeur!.Composante);
        Assert.True(attenteSans.Valeur.Q > attente.Valeur.Q, "sans la règle, rester vaut le tir de maintenant");
        Assert.Equal(1.0, attente.Reussite);
        foreach (OptionNotee o in avec.Premiere.Options.Where(o => o.Option != "temporisation"))
            Assert.Equal(o.NoteSansBruit, Option(sans.Premiere, o.Option, o.Cible).NoteSansBruit);
    }

    [Theory(DisplayName = "R169, test de sens 7 : la composante de la temporisation n'est jamais « tir », à aucune décision des scènes S110, S111, S115 (R169 allumée)")]
    [InlineData("s110")]
    [InlineData("s110-aile-fermee")]
    [InlineData("s111-ressortir")]
    [InlineData("s111-attendre")]
    [InlineData("s115")]
    [InlineData("s115-sans-mur")]
    public void R169_JamaisLaComposanteTir(string situation)
    {
        Partie p = Jouer(situation);
        Assert.NotEmpty(p.Decisions);
        foreach (DecisionNotee d in p.Decisions)
            foreach (OptionNotee o in d.Options.Where(o => o.Option == "temporisation"))
                Assert.Contains(o.Valeur!.Composante, new[] { "course", "fond", DecisionDesJoueurs.ComposanteAttente });
    }

    [Fact(DisplayName = "R169, S115 « sans-mur » : le constat de la spécification (A10 tire à la première décision) N'EST PAS tenu : libre à 16 m, A10 conduit vers le but (la conduite, que personne ne peut arrêter, vaut le lieu 5 m plus près et la passe vers A9 qui suit : note au-dessus du tir, chance 0,19). C'est le cas déjà avant le lot (S114 « sans-regle » : il conduit). Signalé à design-tactique, rien n'est réglé ; la temporisation n'a pas la composante « tir »")]
    public void R169_S115_SansMur_IlConduit()
    {
        DecisionNotee d = Jouer("s115-sans-mur").Premiere;
        Assert.Equal("conduite_but", d.Choix);
        OptionNotee conduite = Option(d, "conduite_but"), tir = Option(d, "tir");
        Assert.Equal(1.0, conduite.Reussite);
        Assert.Null(conduite.Valeur!.Duel!.Value.Contact);
        Assert.True(conduite.Valeur.V0 > tir.Reussite, "le lieu 5 m plus près vaut plus que le tir de maintenant");
        Assert.NotEqual("tir", Jouer("s114-sans-regle").Premiere.Choix);
    }

    // ================================================================== le miroir, la répétition, les réductions exactes

    private static void Miroir(JsonObject o)
    {
        static string Autre(JsonNode? e) => (string)e! == "A" ? "B" : "A";
        static JsonArray Tourne(JsonArray a) => new(105.0 - (double)a[0]!, -(double)a[1]!);
        static JsonArray Oppose(JsonArray a) => new(-(double)a[0]!, -(double)a[1]!);
        foreach (JsonObject j in o["joueurs"]!.AsArray().Select(x => x!.AsObject()))
        {
            j["equipe"] = Autre(j["equipe"]);
            if (j["position"] is JsonArray a) j["position"] = Tourne(a);
            if (j["vitesse"] is JsonArray v) j["vitesse"] = Oppose(v);
        }
        o["possession"] = Autre(o["possession"]);
        o["ballon"]!["porteur"]!["equipe"] = Autre(o["ballon"]!["porteur"]!["equipe"]);
        foreach (JsonObject d in o["deplacements"]!.AsArray().Select(x => x!.AsObject()))
        {
            d["qui"]!["equipe"] = Autre(d["qui"]!["equipe"]);
            d["depart"] = Tourne(d["depart"]!.AsArray());
            d["arrivee"] = Tourne(d["arrivee"]!.AsArray());
        }
        (JsonNode a, JsonNode b) tactiques = (o["equipes"]!["A"]!["tactique"]!.DeepClone(), o["equipes"]!["B"]!["tactique"]!.DeepClone());
        o["equipes"]!["A"]!["tactique"] = tactiques.b;
        o["equipes"]!["B"]!["tactique"] = tactiques.a;
        o["affichage"]!["pastille"]!["equipe"] = Autre(o["affichage"]!["pastille"]!["equipe"]);
    }

    [Theory(DisplayName = "R164 à R169, test de sens 8 : deux fois la même scène, la même empreinte et les mêmes notes ; la scène jouée par l'autre équipe (positions tournées d'un demi-tour) : à la première décision, le porteur d'en face note les mêmes options, avec les mêmes notes sans bruit (à 10⁻⁹ près), et la même plus haute note")]
    [InlineData("s110")]
    [InlineData("s112")]
    [InlineData("s113")]
    [InlineData("s115")]
    public void Miroir_Et_Repetition(string situation)
    {
        Partie p = Jouer(situation), encore = Jouer(situation);
        Assert.Equal(p.Empreinte, encore.Empreinte);
        Assert.Equal(p.Premiere.Options.Select(o => (o.Option, o.Cible, o.Note)), encore.Premiere.Options.Select(o => (o.Option, o.Cible, o.Note)));
        DecisionNotee d = p.Premiere, m = Jouer(situation, 1, Variante(situation, Miroir)).Premiere;
        Assert.Equal("B", m.Equipe);
        Assert.Equal(d.Numero, m.Numero);
        // Le demi-tour garde la main : la droite reste la droite. Les options se retrouvent sous le même nom.
        foreach (OptionNotee o in d.Options)
        {
            OptionNotee om = m.Options.Single(x => x.Option == o.Option && x.Cible == o.Cible);
            Proche(o.NoteSansBruit, om.NoteSansBruit, $"{situation}, {o.Option} {o.Cible} en miroir");
        }
        OptionNotee meilleure = d.Options.OrderByDescending(o => o.NoteSansBruit).First(), meilleureEnMiroir = m.Options.OrderByDescending(o => o.NoteSansBruit).First();
        Assert.Equal((meilleure.Option, meilleure.Cible), (meilleureEnMiroir.Option, meilleureEnMiroir.Cible));
    }

    private static readonly Lazy<string> RacineCourte = new(() =>
    {
        string racine = Depot.CopieDesDonnees();
        Depot.Remplacer(racine, "donnees/reglages/agents.json", "\"valeur\": 16800", "\"valeur\": 600");
        return racine;
    });

    private static void ToutAvant(MoteurAgents m)
    {
        m.AvecPressingSurLaPasse = true;
        m.AvecTirEtGardien = true;
        m.AvecValeurDuJeu = true;
        CommandeMatch.AllumerLaDefenseCollective(m);
        m.AvecCorrectionsDuDiagnostic = true;
    }

    private static (string Empreinte, MoteurAgents Moteur) JouerLeMatch(long graine, Func<MoteurAgents, MoteurAgents> regler, string? racine = null, bool differencie = false)
    {
        PreparationDuMatch preparation = differencie
            ? PreparationDuMatch.PreparerUnScenarioDeMesure(racine ?? Depot.Racine, "differencie", "x")
            : PreparationDuMatch.Preparer(racine ?? Depot.Racine, null, null);
        MoteurAgents moteur = regler(new MoteurAgents(Moteurs.ReglagesTactiquesNonLus));
        string empreinte = "";
        foreach (LigneEcrite l in JournalDuMatch.Jouer(moteur, preparation.Entree(graine, ecrireLesPositions: true)))
            if (l.Ligne is Fin f) empreinte = f.Empreinte;
        return (empreinte, moteur);
    }

    private static MoteurAgents Regle(MoteurAgents m, bool lot)
    {
        ToutAvant(m);
        m.AvecValeurDeLaPossession = lot;
        return m;
    }

    [Fact(DisplayName = "R164 à R169, test de sens 1 : lot éteint, la graine 42 jouée avec les chantiers 1 à 4 et les corrections du diagnostic (sans R161) garde son empreinte d'avant le lot, fa94.50ba.c2cc (les empreintes du jeu, graines 42 et 18, et celle des chantiers 1 à 4 sont gardées par leurs propres tests)")]
    public void ToutEteint_EmpreinteDAvant()
    {
        Assert.Equal("fa94.50ba.c2cc", JouerLeMatch(42, m => Regle(m, lot: false)).Empreinte);
    }

    /// <summary>Un match de quinze secondes de jeu effectif : pour la preuve des réductions exactes (sans elles, chaque chance de tir lit ses 81 visées nœud par nœud).</summary>
    private static readonly Lazy<string> RacineTresCourte = new(() =>
    {
        string racine = Depot.CopieDesDonnees();
        Depot.Remplacer(racine, "donnees/reglages/agents.json", "\"valeur\": 16800", "\"valeur\": 150");
        return racine;
    });

    [Theory(DisplayName = "R164 à R169, réductions exactes (R164, 5 ; R165, 2), sur les scènes : jouée sans aucune réduction (ni seuil, ni mémoire, ni nœud écarté d'avance, ni disque du gardien), la scène garde la même empreinte et chaque décision du porteur garde, option par option, la même note, la même valeur, la même suite et le même duel prévu, au bit près ; les réductions ont bien servi (des candidats de tir écourtés) et, sans elles, aucun ne l'est")]
    [InlineData("s110")]
    [InlineData("s110-aile-fermee")]
    [InlineData("s111-attendre")]
    [InlineData("s111-ressortir")]
    [InlineData("s115")]
    [InlineData("s115-sans-mur")]
    public void ReductionsExactes_Scenes(string situation)
    {
        Partie avec = Jouer(situation), sans = Jouer(situation, sansReductions: true);
        Assert.Equal(sans.Empreinte, avec.Empreinte);
        Assert.Equal(sans.Decisions.Count, avec.Decisions.Count);
        foreach ((DecisionNotee a, DecisionNotee b) in avec.Decisions.Zip(sans.Decisions))
        {
            Assert.Equal((b.Pas, b.Choix, b.CibleDuChoix), (a.Pas, a.Choix, a.CibleDuChoix));
            Assert.Equal(b.Options.Select(o => (o.Option, o.Cible, o.Reussite, o.NoteSansBruit, o.Note, o.Valeur?.Q, o.Valeur?.V0, o.Valeur?.Suite, o.Valeur?.SuiteDe, o.Valeur?.Composante, o.Valeur?.NEtoile, o.Valeur?.Duel?.Contact, o.Valeur?.Duel?.Presseur, o.Valeur?.Duel?.Pdef, o.Valeur?.Duel?.Perte)),
                a.Options.Select(o => (o.Option, o.Cible, o.Reussite, o.NoteSansBruit, o.Note, o.Valeur?.Q, o.Valeur?.V0, o.Valeur?.Suite, o.Valeur?.SuiteDe, o.Valeur?.Composante, o.Valeur?.NEtoile, o.Valeur?.Duel?.Contact, o.Valeur?.Duel?.Presseur, o.Valeur?.Duel?.Pdef, o.Valeur?.Duel?.Perte)));
        }
        CompteursDeLaValeurDeLaPossession c = avec.Moteur.CompteursDeLaValeurDeLaPossession!, cSans = sans.Moteur.CompteursDeLaValeurDeLaPossession!;
        Assert.True(c.CandidatsEcourtes > 0);
        Assert.Equal(0L, cSans.CandidatsEcourtes);
        Assert.Equal((cSans.SuitesEvaluees, cSans.DuelsPrevus), (c.SuitesEvaluees, c.DuelsPrevus));
    }

    [Fact(DisplayName = "R164 à R169, réductions exactes, sur un match : quinze secondes de jeu, lot allumé, jouées sans aucune réduction : la même empreinte ; lot allumé, l'empreinte n'est pas celle du lot éteint ; deux fois le même match : la même empreinte ; reprise du 2026-12-21 : les réductions C1 (borne vraie), C3 (visée gagnante lue la première) et C4 (duel sans rien dérouler) servent pendant ce match, et jamais sans les réductions")]
    public void ReductionsExactes_MemeEmpreinte()
    {
        string racine = RacineTresCourte.Value;
        var (avec, moteur) = JouerLeMatch(7, m => Regle(m, lot: true), racine);
        var (sans, moteurSans) = JouerLeMatch(7, m => Regle(new MoteurAgents(Moteurs.ReglagesTactiquesNonLus) { SansReductionsDeLaPossession = true }, lot: true), racine);
        Assert.Equal(sans, avec);
        Assert.True(moteur.CompteursDeLaValeurDeLaPossession!.SuitesEvaluees > 0);
        Assert.Equal(moteurSans.CompteursDeLaValeurDeLaPossession!.SuitesEvaluees, moteur.CompteursDeLaValeurDeLaPossession.SuitesEvaluees);
        Assert.Equal(0L, moteurSans.CompteursDeLaValeurDeLaPossession.CandidatsEcourtes);
        // Reprise du 2026-12-21, réductions C1 à C4 : elles servent pendant ce match, et jamais quand les réductions sont coupées.
        CompteursDeLaValeurDeLaPossession avecReductions = moteur.CompteursDeLaValeurDeLaPossession, sansReductions = moteurSans.CompteursDeLaValeurDeLaPossession;
        Assert.True(avecReductions.PassesEcarteesParLaBorne > 0, "C1 n'a écarté aucune passe de suite");
        Assert.True(avecReductions.ChancesAvecViseeEnPremier > 0, "C3 n'a jamais lu d'abord une visée gagnante");
        Assert.True(avecReductions.DuelsReglesSansDerouler > 0, "C4 n'a réglé aucun duel");
        Assert.Equal((0L, 0L, 0L), (sansReductions.PassesEcarteesParLaBorne, sansReductions.ChancesAvecViseeEnPremier, sansReductions.DuelsReglesSansDerouler));
        Assert.Equal((sansReductions.PassesDeSuite, sansReductions.DuelsPrevus), (avecReductions.PassesDeSuite, avecReductions.DuelsPrevus));
        Assert.NotEqual(JouerLeMatch(7, m => Regle(m, lot: false), racine).Empreinte, avec);
        Assert.Equal(avec, JouerLeMatch(7, m => Regle(m, lot: true), racine).Empreinte);
        // Le scénario différencié (d'autres joueurs, d'autres tactiques), lot allumé : deux fois la même empreinte.
        Assert.Equal(JouerLeMatch(7, m => Regle(m, lot: true), racine, differencie: true).Empreinte, JouerLeMatch(7, m => Regle(m, lot: true), racine, differencie: true).Empreinte);
    }

    [Fact(DisplayName = "R164 à R169, un interrupteur n'éteint que sa règle : sur un match d'une minute (chantiers 1 à 4 et corrections allumés), chaque règle allumée seule : les compteurs disent que c'est la seule allumée ; R164 seule évalue des suites, les autres aucune ; R165 seule lit des chances du même tir, les autres aucune ; R166 et R167 seules prévoient des duels, les autres aucun ; R164, R165 et R166 seules changent le match (une autre empreinte que le lot éteint)")]
    public void ChaqueInterrupteurSeul()
    {
        string racine = RacineCourte.Value;
        string eteint = JouerLeMatch(7, m => Regle(m, lot: false), racine).Empreinte;
        var seules = new (string Nom, Action<MoteurAgents> Allumer)[]
        {
            ("R164", m => m.AvecPossessionAPlusieursCoups = true), ("R165", m => m.AvecMemeTirPartout = true), ("R166", m => m.AvecConduiteCommeLeDuel = true),
            ("R167", m => m.AvecAttenteCommeLeDuel = true), ("R168", m => m.AvecTirQuiConsommeLaPossession = true), ("R169", m => m.AvecAttenteSansLeMemeTir = true),
        };
        foreach ((string nom, Action<MoteurAgents> allumer) in seules)
        {
            var (empreinte, moteur) = JouerLeMatch(7, m => { Regle(m, lot: false); allumer(m); return m; }, racine);
            CompteursDeLaValeurDeLaPossession c = moteur.CompteursDeLaValeurDeLaPossession!;
            if (nom is "R164" or "R165" or "R166") Assert.True(empreinte != eteint, $"{nom} seule ne change pas le match");
            var allumees = c.EnEntiers().Where(x => x.Cle.StartsWith("regle.") && x.Valeur == 1).Select(x => x.Cle).ToArray();
            Assert.Equal(new[] { "regle." + nom.ToLowerInvariant() }, allumees);
            Assert.Equal(nom == "R164", c.SuitesEvaluees > 0);
            Assert.Equal(nom == "R165", c.ChancesDuMemeTir > 0);
            Assert.Equal(nom is "R166" or "R167", c.DuelsPrevus > 0);
        }
    }

    // ================================================================== commandes, compteurs

    private sealed record Resultat(int Code, string Sortie, string Erreurs);

    private static Resultat Lancer(string racine, params string[] args)
    {
        var sortie = new StringWriter { NewLine = "\n" };
        var erreurs = new StringWriter { NewLine = "\n" };
        int code = Application.Lancer(args, sortie, erreurs, racine);
        return new Resultat(code, sortie.ToString(), erreurs.ToString());
    }

    private static readonly string[] Avant = { "--avec-pressing-sur-la-passe", "--avec-tir-et-gardien", "--avec-valeur-du-jeu", "--avec-defense-collective", "--avec-corrections-du-diagnostic" };

    private static string EmpreinteDe(Resultat r) => Regex.Match(r.Sortie, @"[0-9a-f]{4}\.[0-9a-f]{4}\.[0-9a-f]{4}").Value;

    [Fact(DisplayName = "Valeur de la possession, commandes : « --avec-valeur-de-la-possession » sans les options des chantiers 1 à 4 et des corrections du diagnostic est refusée en clair par « match », « rejouer » et « lot --differencie », avec ce qui manque et la commande entière à écrire, et de même s'il n'en manque qu'une ; la commande entière du message marche telle quelle ; avec les cinq, le match dit que le lot est allumé (R164 à R169), change d'empreinte et affiche le bloc des compteurs (a) à (f) ; éteint, le bloc est là aussi, « lot éteint », avec la commande pour l'allumer ; « rejouer » accepte l'option et retrouve la même empreinte ; « lot --differencie » l'accepte, la refuse hors du lot différencié, et écrit dans un dossier à part ; deux fois le même match : la même empreinte")]
    public void Commandes()
    {
        string racine = Depot.CopieDesDonnees();
        Depot.Remplacer(racine, "donnees/reglages/agents.json", "\"valeur\": 16800", "\"valeur\": 300");
        const string option = "--avec-valeur-de-la-possession";
        Assert.Equal(option, CommandeMatch.DrapeauAvecValeurDeLaPossession);
        Assert.Equal(Avant, CommandeMatch.OptionsExigeesParLaValeurDeLaPossession);
        string entiere = string.Join(" ", Avant) + " " + option;

        foreach (string[] commande in new[] { new[] { "match", "--graine", "5", option }, new[] { "rejouer", "--graine", "5", option }, new[] { "lot", "--matchs", "1", "--differencie", option },
            new[] { "match", "--graine", "5", Avant[0], Avant[1], Avant[2], Avant[3], option }, new[] { "match", "--graine", "5", Avant[0], Avant[2], Avant[3], Avant[4], option } })
        {
            Resultat refus = Lancer(racine, commande);
            Assert.NotEqual(0, refus.Code);
            string texte = refus.Sortie + refus.Erreurs;
            Assert.Contains("Il manque : ", texte);
            Assert.Contains(entiere, texte);
            // La commande entière du message marche telle quelle.
            string ecrite = texte.Split('\n').Single(l => l.StartsWith("Commande entière à écrire : ./simu ")).Substring("Commande entière à écrire : ./simu ".Length);
            // (« rejouer » relit un match déjà joué : on le joue d'abord ; la page n'est pas ouverte ; le lot du test n'a qu'un match, pour sa durée.)
            string[] mots = ecrite.Replace("--matchs 20", "--matchs 1").Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (mots[0] == "rejouer")
            {
                Assert.Equal(0, Lancer(racine, mots.Skip(1).Prepend("match").ToArray()).Code);
                mots = mots.Append("--sans-ouvrir").ToArray();
            }
            Resultat telleQuelle = Lancer(racine, mots);
            Assert.True(telleQuelle.Code == 0, $"« {ecrite} » : {telleQuelle.Sortie}{telleQuelle.Erreurs}");
        }
        Resultat lotOrdinaire = Lancer(racine, new[] { "lot", "--matchs", "1" }.Concat(Avant).Append(option).ToArray());
        Assert.NotEqual(0, lotOrdinaire.Code);
        Assert.Contains("--differencie", lotOrdinaire.Sortie + lotOrdinaire.Erreurs);
        Assert.Contains("Commande entière à écrire : ./simu lot", lotOrdinaire.Sortie + lotOrdinaire.Erreurs);

        string[] match = new[] { "match", "--graine", "5" }.Concat(Avant).ToArray();
        Resultat sans = Lancer(racine, match);
        Resultat avec = Lancer(racine, match.Append(option).ToArray());
        Assert.Equal(0, avec.Code);
        const string allumee = "Valeur de la possession (R164 à R169) allumée par l'option --avec-valeur-de-la-possession";
        Assert.Contains(allumee, avec.Sortie);
        Assert.DoesNotContain(allumee, sans.Sortie);
        Assert.Contains("règles allumées : R164, R165, R166, R167, R168, R169 ; passes suivantes comptées : 1", avec.Sortie);
        Assert.Contains("lot éteint (par défaut), mêmes mesures", sans.Sortie);
        Assert.Contains("Pour allumer le lot : " + entiere, sans.Sortie);
        foreach (string bloc in new[] { "(a) Suites (R164)", "(b) Tirs.", "(c) Le duel prévu face au moteur.", "(d) Après un tir non marqué", "(e) Boucles de passes", "(f) Coût, par match" })
        {
            Assert.Contains(bloc, avec.Sortie);
            Assert.Contains(bloc, sans.Sortie);
        }
        Assert.Contains("duel prévu éteint", sans.Sortie);
        Assert.Contains("parmi les pertes constatées", avec.Sortie);
        Assert.NotEqual("", EmpreinteDe(avec));
        Assert.NotEqual(EmpreinteDe(sans), EmpreinteDe(avec));
        Assert.Equal(EmpreinteDe(avec), EmpreinteDe(Lancer(racine, match.Append(option).ToArray())));

        Resultat rejoue = Lancer(racine, new[] { "rejouer", "--graine", "5", "--sans-ouvrir" }.Concat(Avant).Append(option).ToArray());
        Assert.Equal(0, rejoue.Code);
        Assert.Contains(EmpreinteDe(avec), rejoue.Sortie);
        Assert.Contains("Identique au journal enregistré : OUI", rejoue.Sortie);

        Resultat lot = Lancer(racine, new[] { "lot", "--matchs", "1", "--differencie" }.Concat(Avant).Append(option).ToArray());
        Assert.Equal(0, lot.Code);
        Assert.Contains("-valeur-de-la-possession-graines-1-a-1", lot.Sortie);
        Assert.Contains("règles allumées : R164, R165, R166, R167, R168, R169", lot.Sortie);
        Assert.NotEqual(LotDifferencie.Dossier(1, 1, true, true, true, avecDefenseCollective: true, avecCorrectionsDuDiagnostic: true),
            LotDifferencie.Dossier(1, 1, true, true, true, avecDefenseCollective: true, avecCorrectionsDuDiagnostic: true, avecValeurDeLaPossession: true));
    }

    [Fact(DisplayName = "Valeur de la possession, compteurs : le préfixe des clés est le même dans la Décision et dans le rapport du lot ; chaque clé n'est écrite qu'une fois ; le bloc du rapport lit des clés qui existent toutes ; les compteurs se relèvent lot éteint (mêmes mesures : possessions, tirs choisis, gardes suivies) comme lot allumé")]
    public void Compteurs()
    {
        Assert.Equal(CompteursDeLaValeurDeLaPossession.Prefixe, RenduDuLotDifferencie.PrefixeDeLaValeurDeLaPossession);
        var (_, eteint) = JouerLeMatch(7, m => Regle(m, lot: false), RacineCourte.Value);
        var (_, allume) = JouerLeMatch(7, m => Regle(m, lot: true), RacineCourte.Value);
        foreach (MoteurAgents m in new[] { eteint, allume })
        {
            var cles = m.CompteursDeLaValeurDeLaPossession!.EnEntiers().ToArray();
            Assert.Equal(cles.Length, cles.Select(c => c.Cle).Distinct().Count());
            var valeurs = cles.ToDictionary(c => c.Cle, c => c.Valeur);
            var lues = new List<string>();
            IReadOnlyList<string> lignes = RenduDuLotDifferencie.ValeurDeLaPossession(cle => { lues.Add(cle); return valeurs[cle]; }, 1, 1000);
            // Reprise du 2026-12-21 : le compteur (c) réécrit prend trois lignes par sorte de garde (la mesure, les tranches, ce qui l'entoure) au lieu d'une.
            Assert.Equal(14, lignes.Count);
            foreach (string type in new[] { "conduite", "attente" })
            {
                Assert.Equal(valeurs["gardes_suivies." + type], Enumerable.Range(0, CompteursDeLaValeurDeLaPossession.Tranches).Sum(k => valeurs[$"tranche{k}.gardes.{type}"]));
                Assert.Equal(valeurs["pertes_constatees." + type], Enumerable.Range(0, CompteursDeLaValeurDeLaPossession.Tranches).Sum(k => valeurs[$"tranche{k}.pertes_constatees.{type}"]));
                Assert.Equal(valeurs["pertes_ancienne_mesure." + type], valeurs["pertes_constatees." + type] + valeurs["pertes_apres_la_decision_suivante." + type]
                    + valeurs["pertes_dans_un_dribble." + type] + valeurs["pertes_de_declencheur_inconnu." + type]);
                Assert.Equal(valeurs["pertes_avec_tacle_prevu." + type], valeurs["pertes_avec_tacle_au_meme_pas." + type] + valeurs["pertes_avec_tacle_a_un_autre_pas." + type]);
            }
            Assert.True(valeurs["possessions.A"] > 0 && valeurs["possessions.B"] > 0);
            Assert.True(valeurs["gardes_suivies.conduite"] > 0);
            Assert.True(valeurs["pertes_constatees.conduite"] <= valeurs["gardes_suivies.conduite"]);
            Assert.True(valeurs["pertes_par_le_presseur_prevu.conduite"] <= valeurs["pertes_constatees.conduite"]);
            Assert.True(valeurs["tirs_non_marques_repris"] <= valeurs["tirs_non_marques"]);
            Assert.True(valeurs["passes_en_boucle"] <= valeurs["passes_frappees"]);
        }
        Assert.Equal(0L, eteint.CompteursDeLaValeurDeLaPossession!.SuitesEvaluees + eteint.CompteursDeLaValeurDeLaPossession.ChancesDuMemeTir + eteint.CompteursDeLaValeurDeLaPossession.DuelsPrevus);
        Assert.True(allume.CompteursDeLaValeurDeLaPossession!.SuitesEvaluees > 0 && allume.CompteursDeLaValeurDeLaPossession.DuelsPrevus > 0);
    }
}
