using System.Globalization;
using System.Text.Json.Nodes;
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

namespace Jeu.Tests.Decision;

/// <summary>
/// Reprise du 2026-12-21 du lot « valeur de la possession » : le duel prévu « comme le moteur » (DP1 à DP5, R166 et R167
/// réécrites ; specs/moteur-de-match/09-lot-valeur-de-la-possession.md, section « Reprise du 21/12 »), interrupteur
/// « duel_prevu_comme_le_moteur ». Les tests de sens 1 à 5 de R.5, la scène S117, et le compteur (c) réécrit.
///
/// LE TEST PRINCIPAL (DP5, « prévision = journal du moteur ») : sur chaque scène, chaque option du porteur qui garde le
/// ballon est prévue sur la photo de sa décision, puis JOUÉE par le moteur en geste imposé ; le porteur et le défenseur
/// prévus après chaque pas sont ceux des photos du moteur AU BIT PRÈS (égalité de nombres, sans tolérance), le tacle
/// prévu tombe au pas où le journal écrit le duel, avec la chance que la fonction de la Physique donne sur la photo du
/// moteur, et l'arrêt par un corps prévu est celui de la ligne « conduite » du journal. Aucun nombre de ce test n'est
/// écrit à la main : ce sont ceux du moteur. Seuls les nombres de S117 (cas chiffré de la spécification) sont écrits.
/// Aucun test sur un nombre de buts, de tirs ou de passes d'un match : des signaux, jamais des cibles.
/// </summary>
public class TestsDuDuelPrevuCommeLeMoteur
{
    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    private const string R166 = "conduite_comme_le_duel", R167 = "attente_comme_le_duel", DP = "duel_prevu_comme_le_moteur";

    private sealed record Partie(EntreeDuMatch Entree, List<LigneDuJournal> Lignes, List<DecisionNotee> Decisions,
        SortedDictionary<long, PhotoDeLInstant> Photos, MoteurAgents Moteur)
    {
        public string Empreinte => ((Fin)Lignes[^1]).Empreinte;
        public DecisionNotee Premiere => Decisions.OrderBy(d => d.Pas).First();
        public DecisionDesJoueurs Decision => Moteur.DecisionDuDernierMatch!;
        /// <summary>La photo sur laquelle le porteur décide au pas 2 : E_0 du duel prévu.</summary>
        public PhotoDeLInstant Photo => Photos[1];
        public Evenement[] Faits => Lignes.OfType<Evenement>().ToArray();
        public SortedDictionary<string, long> Compteurs => new(Moteur.CompteursDeLaValeurDeLaPossession!.EnEntiers().ToDictionary(c => c.Cle, c => c.Valeur), StringComparer.Ordinal);
    }

    /// <summary>Joue une situation du dépôt, ou la même changée (dans une copie des données) ; « reglages » : un texte du fichier de réglages à remplacer.</summary>
    private static Partie Jouer(string situation, Action<JsonObject>? changer = null, (string Ancien, string Nouveau)? reglages = null, bool sansReductions = false, Action<MoteurAgents>? regler = null)
    {
        string racine = Depot.Racine;
        if (changer != null || reglages != null)
        {
            racine = Depot.CopieDesDonnees();
            if (changer != null)
            {
                string chemin = Path.Combine(racine, "donnees", "situations", situation + ".json");
                JsonObject o = JsonNode.Parse(File.ReadAllText(chemin))!.AsObject();
                changer(o);
                File.WriteAllText(chemin, o.ToJsonString(new System.Text.Json.JsonSerializerOptions { WriteIndented = true }));
            }
            if (reglages is (string ancien, string nouveau)) Depot.Remplacer(racine, "donnees/reglages/agents.json", ancien, nouveau);
        }
        var donnees = new DonneesDuJeu(racine);
        var decisions = new List<DecisionNotee>();
        var photos = new SortedDictionary<long, PhotoDeLInstant>();
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus, null, p => { photos[p.Pas] = p; return null!; }) { NotesDuPorteur = decisions.Add, SansReductionsDeLaPossession = sansReductions };
        regler?.Invoke(m);
        EntreeDuMatch entree = CommandeSituation.Entree(donnees, m, donnees.LireSituation(situation), 1);
        return new Partie(entree, JournalDuMatch.Jouer(m, entree).Select(l => l.Ligne).ToList(), decisions, photos, m);
    }

    private static void Allumer(JsonObject situation, params string[] regles)
    {
        JsonArray allumees = situation["regles_allumees"]!.AsArray();
        foreach (string regle in regles)
            if (!allumees.Any(r => (string)r! == regle)) allumees.Add(regle);
    }

    private static void Retirer(JsonObject situation, params string[] regles)
    {
        JsonArray allumees = situation["regles_allumees"]!.AsArray();
        foreach (string regle in regles)
            if (allumees.FirstOrDefault(r => (string)r! == regle) is JsonNode n) allumees.Remove(n);
    }

    private static JsonObject JoueurDuFichier(JsonObject situation, string equipe, int numero) =>
        situation["joueurs"]!.AsArray().Select(j => j!.AsObject()).Single(j => (string)j["equipe"]! == equipe && (int)j["numero"]! == numero);

    private static OptionNotee Option(DecisionNotee d, string option) => d.Options.Single(o => o.Option == option);

    private static void Proche(double attendu, double obtenu, string quoi, double tolerance = 1e-9) =>
        Assert.True(Math.Abs(attendu - obtenu) <= tolerance, $"{quoi} : attendu {attendu.ToString(Invariant)}, obtenu {obtenu.ToString(Invariant)}");

    private static JoueurVu Vu(PhotoDeLInstant photo, string equipe, int numero) => photo.Joueurs.Single(j => j.Equipe == equipe && j.Numero == numero);

    private static readonly string[] Conduites = { "conduite_but", "conduite_droite", "conduite_gauche" };

    // ================================================================== l'interrupteur

    [Fact(DisplayName = "Reprise, interrupteur : « AvecDuelPrevuCommeLeMoteur » est éteint dans le jeu, se règle seul, et le groupe « AvecValeurDeLaPossession » l'allume et l'éteint avec les six règles ; sa clé de « regles_allumees » est « duel_prevu_comme_le_moteur », la dernière des deux listes ; seul, il n'allume aucune règle (les compteurs disent « lot éteint »)")]
    public void Interrupteur()
    {
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Assert.False(m.AvecDuelPrevuCommeLeMoteur);
        m.AvecValeurDeLaPossession = true;
        Assert.True(m.AvecDuelPrevuCommeLeMoteur && m.AvecConduiteCommeLeDuel && m.AvecAttenteCommeLeDuel);
        m.AvecDuelPrevuCommeLeMoteur = false;
        Assert.False(m.AvecValeurDeLaPossession);
        Assert.True(m.AvecConduiteCommeLeDuel && m.AvecAttenteCommeLeDuel && m.AvecPossessionAPlusieursCoups && m.AvecMemeTirPartout
            && m.AvecTirQuiConsommeLaPossession && m.AvecAttenteSansLeMemeTir);
        m.AvecValeurDeLaPossession = false;
        m.AvecDuelPrevuCommeLeMoteur = true;
        Assert.False(m.AvecConduiteCommeLeDuel || m.AvecAttenteCommeLeDuel || m.AvecValeurDeLaPossession);

        Assert.Equal(DP, MoteurAgents.RegleDuelPrevuCommeLeMoteur);
        // Chantier 5 (2026-12-21) : après lui, la liste porte les quatre règles R170 à R173 (TestsDesContactsEtDuelsChantier5) : il est à son rang, le cinquième depuis la fin.
        // Lot « jeu ouvert » (2026-12-22) : douze noms de plus après lui ; lot 12 (2026-12-22) : sept de plus ; lot 15 (2026-12-23) : neuf de plus.
        Assert.Equal(DP, MoteurAgents.ReglesQuOnPeutAllumer[^42]);
        Assert.Equal(DP, LectureDesSituations.ReglesQuOnPeutAllumer[^42]);
        Assert.True(InterrupteursDeLaValeurDeLaPossession.Allumes.DuelPrevuCommeLeMoteur);
        Assert.False(InterrupteursDeLaValeurDeLaPossession.Eteints.DuelPrevuCommeLeMoteur);
        Assert.False(new InterrupteursDeLaValeurDeLaPossession(DuelPrevuCommeLeMoteur: true).UneRegleAllumee);
    }

    [Fact(DisplayName = "Reprise, test de sens 1 : sans R166 ni R167, l'interrupteur du duel prévu est sans effet (S117, mêmes notes du porteur et même empreinte allumé ou éteint) ; il n'éteint que sa fonction (R166 et R167 allumées, interrupteur éteint : le duel prévu d'avant, qui écrit « contact »)")]
    public void Interrupteur_SansEffetSansR166NiR167()
    {
        Partie avec = Jouer("s117", o => Retirer(o, R166, R167)), sans = Jouer("s117", o => Retirer(o, R166, R167, DP));
        Assert.Equal(sans.Empreinte, avec.Empreinte);
        Assert.Equal(sans.Decisions.Count, avec.Decisions.Count);
        for (int i = 0; i < sans.Decisions.Count; i++)
        {
            Assert.Equal(sans.Decisions[i].Choix, avec.Decisions[i].Choix);
            Assert.Equal(sans.Decisions[i].Options.Select(o => (o.Option, o.Reussite, o.NoteSansBruit, o.Note)), avec.Decisions[i].Options.Select(o => (o.Option, o.Reussite, o.NoteSansBruit, o.Note)));
            Assert.All(avec.Decisions[i].Options, o => Assert.Null(o.Valeur?.Duel));
        }

        Partie ancien = Jouer("s117-ancien-duel");
        Assert.All(ancien.Premiere.Options.Where(o => o.Valeur?.Duel != null), o => Assert.False(o.Valeur!.Duel!.Value.CommeLeMoteur));
        Assert.Equal(ancien.Empreinte, Jouer("s117", o => Retirer(o, DP)).Empreinte);
    }

    // ================================================================== S117, le cas chiffré de la spécification

    [Fact(DisplayName = "Reprise, test de sens 2, S117 (cas chiffré de R.1) : sur la photo de la décision, A7 est à l'arrêt en (75 ; 0), B6 en (76,4 ; 0) court vers lui à 3 m/s, B4 le couvre, l'agressivité de B6 vaut 0 ; pour les trois conduites et pour l'attente, le duel prévu dit : presseur 6, tacle au pas 1, Pdef 0,7250, perte 0,6525, p = 0,3475 ; le moteur donne ce tacle au pas 2, le premier pas joué après la décision")]
    public void S117_NombresDeLaSpecification()
    {
        Partie p = Jouer("s117");
        JoueurVu a7 = Vu(p.Photo, "A", 7), b6 = Vu(p.Photo, "B", 6);
        Assert.Equal((75.0 - 52.5, 0.0, 0.0, 0.0), (a7.X, a7.Y, a7.Vx, a7.Vy));
        Proche(76.4 - 52.5, b6.X, "B6 sur la photo de la décision (u)");
        Proche(-3.0, b6.Vx, "B6 court vers A7 à 3 m/s");
        Assert.Equal((0.0, 0.0), (b6.Y, b6.Vy));
        Assert.Equal(0.0, p.Decision.Agressivite(b6));
        Assert.True(p.Decision.CouvertOuDernier(p.Photo, b6, a7));

        foreach (string option in Conduites.Append(DecisionDesJoueurs.OptionTemporisation))
        {
            OptionNotee o = Option(p.Premiere, option);
            DuelPrevu duel = o.Valeur!.Duel!.Value;
            Assert.True(duel.CommeLeMoteur);
            Assert.Equal(((int?)6, (int?)1, (int?)null, (int?)null), (duel.Presseur, duel.TacleAuPas, duel.ArretPar, duel.Contact));
            Proche(0.7250, duel.Pdef!.Value, $"Pdef, {option}");
            Proche(0.6525, duel.Perte, $"perte, {option}");
            Proche(0.3475, o.Reussite, $"p, {option}");
        }
        Evenement duelJoue = Assert.Single(p.Faits, e => e.Genre == "duel" && e.Pas <= 6);
        Assert.Equal((2L, "\"tacle\"", "7", "6"), (duelJoue.Pas, duelJoue.ChampPropre("declencheur")!.EnJson(), duelJoue.ChampPropre("porteur")!.EnJson(), duelJoue.ChampPropre("defenseur")!.EnJson()));
    }

    [Fact(DisplayName = "Reprise, test de sens 2 (suite), S117 interrupteur éteint : le duel prévu d'avant la reprise se trompe comme la spécification l'écrit : conduites de côté, contact au pas 1, Pdef 0,40 sous le seuil, p = 1,0000 ; attente, Pdef 0,65, perte 0,5850 ; alors que le moteur donne le tacle au pas 2")]
    public void S117_InterrupteurEteint_AncienDuel()
    {
        Partie p = Jouer("s117-ancien-duel");
        foreach (string option in new[] { "conduite_droite", "conduite_gauche" })
        {
            OptionNotee o = Option(p.Premiere, option);
            DuelPrevu duel = o.Valeur!.Duel!.Value;
            Assert.Equal(((int?)6, (int?)1, (int?)null), (duel.Presseur, duel.Contact, duel.TacleAuPas));
            Proche(0.40, duel.Pdef!.Value, $"Pdef, {option}");
            Assert.Equal((0.0, 1.0), (duel.Perte, o.Reussite));
        }
        DuelPrevu attente = Option(p.Premiere, DecisionDesJoueurs.OptionTemporisation).Valeur!.Duel!.Value;
        Proche(0.65, attente.Pdef!.Value, "Pdef, attente");
        Proche(0.585, attente.Perte, "perte, attente");
        Assert.Contains(p.Faits, e => e.Genre == "duel" && e.Pas == 2 && e.ChampPropre("declencheur")!.EnJson() == "\"tacle\"");
    }

    // ================================================================== DP5 : la prévision est le journal du moteur

    /// <summary>Le nombre de pas où le moteur joue sûrement l'option imposée : jusqu'à la décision suivante du porteur (« decision.periode »).</summary>
    private static int Periode(Partie p) => (int)new LecteurDeReglages(p.Entree.ReglagesMoteur).Demander("decision.periode");

    /// <summary>
    /// Sur la scène (R166, R167 et l'interrupteur allumés), chaque option du porteur qui garde le ballon est prévue sur la
    /// photo de la décision, puis jouée par le moteur en geste imposé au pas 2. Rend, par option, ce qui a été comparé.
    /// </summary>
    internal static List<string> ComparerAuMoteur(string situation, int porteur, (string Ancien, string Nouveau)? reglages = null, Action<MoteurAgents>? regler = null)
    {
        // Lot 54 : « regler » allume d'autres règles du moteur (R278 et R279 : le porteur qui conduit court plus vite et sans freiner pour D) ; la prévision doit rester le journal du moteur au bit près.
        Partie libre = Jouer(situation, o => Allumer(o, R166, R167, DP), reglages, false, regler);
        PhotoDeLInstant e0 = libre.Photo;
        JoueurVu p0 = Vu(e0, "A", porteur);
        IReadOnlyList<DecisionDesJoueurs.GardePrevue> gardes = libre.Decision.GardesPrevuesCommeLeMoteur(e0, p0);
        int periode = Periode(libre);
        var constats = new List<string>();

        // Ce que la fonction rend après coup est ce que le porteur a lu pendant la scène (les notes de sa décision).
        foreach (DecisionDesJoueurs.GardePrevue g in gardes)
        {
            DuelPrevu note = Option(libre.Premiere, g.Option).Valeur!.Duel!.Value;
            Assert.Equal((g.Duel.Presseur, g.Duel.TacleAuPas, g.Duel.Pdef, g.Duel.Perte, g.Duel.ArretPar, g.Duel.ArretAuPas),
                (note.Presseur, note.TacleAuPas, note.Pdef, note.Perte, note.ArretPar, note.ArretAuPas));
        }

        var physique = new ChanceDuDuelAuSol(new LecteurDeReglages(libre.Entree.ReglagesMoteur));
        foreach (DecisionDesJoueurs.GardePrevue g in gardes)
        {
            Partie jouee = Jouer(situation, o =>
            {
                Allumer(o, R166, R167, DP);
                JsonObject j = JoueurDuFichier(o, "A", porteur);
                j["statut"] = "force";
                // La direction du geste, repère de A (u ; v) : celle que la Décision écrirait, au bit près (v = −y).
                j["geste"] = g.Direction is (double gx, double gy)
                    ? new JsonObject { ["nom"] = "CONDUIRE", ["parametres"] = new JsonObject { ["direction"] = new JsonArray(gx, -gy) }, ["erreur"] = "sans_erreur", ["tirages"] = null, ["au_pas"] = 2 }
                    : new JsonObject { ["nom"] = "TEMPORISER", ["parametres"] = new JsonObject(), ["erreur"] = "sans_erreur", ["tirages"] = null, ["au_pas"] = 2 };
            }, reglages, false, regler);
            string quoi = $"{situation}, {g.Option}";
            // La photo de la décision est la même dans les deux scènes.
            Assert.Equal(e0.Joueurs.Select(j => (j.Equipe, j.Numero, j.X, j.Y, j.Vx, j.Vy)), jouee.Photo.Joueurs.Select(j => (j.Equipe, j.Numero, j.X, j.Y, j.Vx, j.Vy)));

            int? defenseur = g.Duel.Presseur;
            // Le dernier pas comparé : celui du tacle ou de l'arrêt prévus, au plus la période (au-delà, le porteur redécide).
            // Une conduite prévue finit quand le porteur est posé en D : rien n'est prévu au-delà (ni joué au-delà de la scène).
            int dernierPrevu = g.Duel.TacleAuPas ?? g.Duel.ArretAuPas ?? (g.Etats.Count == 0 ? periode : g.Etats.Max(e => e.Pas));
            int fin = Math.Min(Math.Min(periode, dernierPrevu), (int)jouee.Photos.Keys.Max() - 1);
            Evenement? Tacle(long pas) => jouee.Faits.FirstOrDefault(e => e.Genre == "duel" && e.Pas == pas && e.ChampPropre("porteur")?.EnJson() == porteur.ToString(Invariant));
            Evenement? Arret(long pas) => jouee.Faits.FirstOrDefault(e => e.Genre == "conduite" && e.Joueur == porteur && e.Equipe == "A"
                && e.ChampPropre(PhysiqueDuPas.ChampBloqueePar) != null && e.ChampPropre("pas_fin")!.EnJson() == pas.ToString(Invariant));

            for (int j = 1; j <= fin; j++)
            {
                long pas = 1 + j;
                bool taclePrevu = g.Duel.TacleAuPas == j, arretPrevu = g.Duel.ArretAuPas == j;
                // Le tacle : prévu au pas j, il est dans le journal au pas joué 1 + j, donné par le même défenseur ; sinon aucun.
                if (taclePrevu)
                {
                    Evenement duel = Tacle(pas) ?? throw new Xunit.Sdk.XunitException($"{quoi} : tacle prévu au pas {j}, le journal n'a pas de duel au pas {pas}");
                    Assert.Equal(("\"tacle\"", defenseur!.Value.ToString(Invariant)), (duel.ChampPropre("declencheur")!.EnJson(), duel.ChampPropre("defenseur")!.EnJson()));
                    // Pdef : la fonction de la Physique sur la photo du moteur d'avant ce pas (le journal n'écrit pas la chance).
                    PhotoDeLInstant avant = jouee.Photos[pas - 1];
                    EstimationDuDuel vraie = physique.Estimer(avant, Vu(avant, "A", porteur), Vu(avant, "B", defenseur.Value));
                    Assert.True(vraie.ChanceDuDefenseur == g.Duel.Pdef, $"{quoi} : Pdef prévue {g.Duel.Pdef}, celle du moteur {vraie.ChanceDuDefenseur}");
                    constats.Add($"{g.Option} : tacle au pas {j}, Pdef {g.Duel.Pdef!.Value.ToString("F4", Invariant)}, perte {g.Duel.Perte.ToString("F4", Invariant)}");
                    break;
                }
                Assert.True(Tacle(pas) == null, $"{quoi} : aucun tacle prévu au pas {j}, le journal en a un au pas {pas}");

                // Les places et les vitesses après le pas j : celles de la photo du moteur, au bit près.
                DecisionDesJoueurs.EtatPrevu prevu = g.Etats.Single(e => e.Pas == j);
                PhotoDeLInstant photo = jouee.Photos[pas];
                JoueurVu a = Vu(photo, "A", porteur);
                Assert.True((prevu.X, prevu.Y, prevu.Vx, prevu.Vy) == (a.X, a.Y, a.Vx, a.Vy),
                    $"{quoi}, pas {j} : porteur prévu ({prevu.X:R} ; {prevu.Y:R}) à ({prevu.Vx:R} ; {prevu.Vy:R}), le moteur ({a.X:R} ; {a.Y:R}) à ({a.Vx:R} ; {a.Vy:R})");
                if (defenseur is int d)
                {
                    JoueurVu b = Vu(photo, "B", d);
                    Assert.True(prevu.Defenseur == (b.X, b.Y, b.Vx, b.Vy),
                        $"{quoi}, pas {j} : défenseur prévu {prevu.Defenseur}, le moteur ({b.X:R} ; {b.Y:R}) à ({b.Vx:R} ; {b.Vy:R})");
                }

                // L'arrêt par un corps : prévu au pas j, la ligne « conduite » du journal finit à ce pas, bloquée par le même adversaire.
                if (arretPrevu)
                {
                    Evenement conduite = Arret(pas) ?? throw new Xunit.Sdk.XunitException($"{quoi} : arrêt prévu au pas {j}, le journal n'a pas de conduite bloquée au pas {pas}");
                    Assert.Equal(g.Duel.ArretPar!.Value.ToString(Invariant), conduite.ChampPropre(PhysiqueDuPas.ChampBloqueePar)!.EnJson());
                    Assert.True(g.Arrete && (g.LieuX, g.LieuY) == (a.X, a.Y) && Math.Abs(g.T - 0.1 * j) < 1e-12, $"{quoi} : le lieu de la conduite n'est pas le point d'arrêt");
                    constats.Add($"{g.Option} : arrêt par le corps du {g.Duel.ArretPar} au pas {j}");
                    break;
                }
                Assert.True(g.Direction == null || Arret(pas) == null, $"{quoi} : aucun arrêt prévu au pas {j}, le journal en a un au pas {pas}");
                if (j == fin) constats.Add($"{g.Option} : ni tacle ni arrêt jusqu'au pas {fin}");
            }
        }
        return constats;
    }

    [Theory(DisplayName = "Reprise, test de sens 3 (DP5), « prévision = journal du moteur au bit près » : chaque option du porteur qui garde le ballon, prévue sur la photo de sa décision puis jouée par le moteur en geste imposé : le porteur et le défenseur prévus après chaque pas sont ceux des photos du moteur (égalité des nombres), le tacle prévu est au pas du duel du journal avec la Pdef de la Physique sur la photo du moteur, l'arrêt par un corps prévu est celui de la ligne « conduite »")]
    [InlineData("s117", 7)]
    [InlineData("s117-seul", 7)]
    [InlineData("s112", 7)]
    [InlineData("s112-il-arrive", 7)]
    [InlineData("s112-pas-couvert", 7)]
    [InlineData("s113", 8)]
    [InlineData("s113-pas-couvert", 8)]
    public void DP5_LaPrevisionEstLeJournalDuMoteur(string situation, int porteur)
    {
        List<string> constats = ComparerAuMoteur(situation, porteur);
        Assert.NotEmpty(constats);
        Assert.Contains(constats, c => c.StartsWith(DecisionDesJoueurs.OptionTemporisation, StringComparison.Ordinal));
        Assert.Contains(constats, c => c.StartsWith("conduite_but", StringComparison.Ordinal));
    }

    [Theory(DisplayName = "Lot 54, test de sens (DP5) : R278 (plafond 0,94, accélération 0,76) et R279 (sans freinage vers D) allumées, la prévision de chaque option du porteur est encore le journal du moteur au bit près (positions et vitesses du porteur et du défenseur à chaque pas) ; la Décision prévoit comme la Physique court")]
    [InlineData("s117", 7)]
    [InlineData("s117-seul", 7)]
    [InlineData("s112", 7)]
    [InlineData("s113", 8)]
    public void DP5_AvecLeLot54(string situation, int porteur)
    {
        // Période de 20 pas (PeriodeLongue) : la conduite est suivie jusqu'à D, là où le freinage de R8 (éteint par R279) change la course du porteur ; avec 5 pas, le tacle tombe avant et les deux courses se confondent.
        List<string> constats = ComparerAuMoteur(situation, porteur, PeriodeLongue, m => { m.AvecLaCourseAvecLeBallon = true; m.AvecLePorteurNeFreinePasPourSonPointVise = true; });
        Assert.NotEmpty(constats);
        Assert.Contains(constats, c => c.StartsWith("conduite_but", StringComparison.Ordinal));
    }

    [Theory(DisplayName = "Lot « jeu ouvert », test de sens 6 (DP5) : sur les scènes du lot, règles du lot allumées (R180 l'allure de celui qui retarde, R182 le tacle sur la situation, R183 la faute du retard, R184 le dernier engage, lues par le duel prévu), chaque option du porteur qui garde le ballon est prévue puis jouée par le moteur en geste imposé : la prévision est le journal du moteur au bit près. Hors du test, et dit dans le LISEZMOI : « s130-fort » (le porteur perd le ballon au pas 1, avant de décider) et « s129-contact » (le désigné change pendant l'horizon, par le relais de R181 ou parce qu'il est dépassé : le duel prévu garde le désigné de la photo, la prévision s'écarte du moteur de quelques centimètres dès le pas 2 ou 3, avec R181 comme sans elle)")]
    [InlineData("s128", 4)]
    [InlineData("s128-couvert", 4)]
    [InlineData("s129", 4)]
    [InlineData("s130", 7)]
    [InlineData("s130-fort-de-dos", 7)]
    [InlineData("s130-dernier", 9)]
    public void DP5_AvecLeLotJeuOuvert(string situation, int porteur)
    {
        List<string> constats = ComparerAuMoteur(situation, porteur);
        Assert.NotEmpty(constats);
        Assert.Contains(constats, c => c.StartsWith(DecisionDesJoueurs.OptionTemporisation, StringComparison.Ordinal));
    }

    private static readonly (string, string) PeriodeLongue = ("\"decision.periode\": {\n      \"valeur\": 5,", "\"decision.periode\": {\n      \"valeur\": 20,");

    [Fact(DisplayName = "Reprise, test de sens 4 : pour suivre une conduite jusqu'au bout sans que le porteur redécide, « decision.periode » est portée à 20 pas dans une copie des réglages (le duel prévu et le moteur lisent la même valeur). S112, porteur parti arrêté vers un défenseur couvert, de face : le tacle prévu arrive au pas où le moteur le donne ; « pas-couvert » (ni couvert ni dernier) : aucun tacle prévu, et le moteur n'en donne aucun ; S113 (attente et conduites) : même égalité")]
    public void DP5_TestDeSens4_JusquAuBoutDeLaConduite()
    {
        List<string> couvert = ComparerAuMoteur("s112", 7, PeriodeLongue);
        string versLeBut = Assert.Single(couvert, c => c.StartsWith("conduite_but", StringComparison.Ordinal));
        Assert.Contains(": tacle au pas ", versLeBut);
        List<string> pasCouvert = ComparerAuMoteur("s112-pas-couvert", 7, PeriodeLongue);
        Assert.DoesNotContain(pasCouvert, c => c.Contains(": tacle"));
        Assert.Equal(4, pasCouvert.Count);
        // S113 : B6, dernier défenseur, cadre à « defense.distance_cadrage » du porteur qui attend : hors zone il ne vient pas à
        // « tacle.distance », aucun tacle en 20 pas (prévu comme joué) ; si le porteur conduit, il vient à sa portée : tacle.
        List<string> attendre = ComparerAuMoteur("s113", 8, PeriodeLongue);
        Assert.Contains("ni tacle ni arrêt", Assert.Single(attendre, c => c.StartsWith(DecisionDesJoueurs.OptionTemporisation, StringComparison.Ordinal)));
        Assert.Contains(": tacle au pas ", Assert.Single(attendre, c => c.StartsWith("conduite_but", StringComparison.Ordinal)));
        // Un corps sur le chemin : la conduite vers le but de « pas-couvert » finit contre B6 (R155), prévu comme joué.
        Assert.Contains(ComparerAuMoteur("s113-pas-couvert", 8, PeriodeLongue), c => c.StartsWith("conduite_but : arrêt par le corps du 6", StringComparison.Ordinal));
        Assert.Contains(": tacle au pas ", Assert.Single(ComparerAuMoteur("s112-il-arrive", 7, PeriodeLongue), c => c.StartsWith("conduite_but", StringComparison.Ordinal)));
        Assert.Equal(4, ComparerAuMoteur("s117-seul", 7, PeriodeLongue).Count);
    }

    [Fact(DisplayName = "Reprise, test de sens 3 (suite) : ce que le test d'égalité a trouvé sur S117 et sa variante « seul », écrit par le moteur : S117, tacle au pas 1 pour toute option ; « seul » (B6 ni couvert ni dernier), aucun tacle, et la conduite vers le but arrêtée par le corps de B6 (R155)")]
    public void DP5_CeQueLeMoteurMontreSurS117()
    {
        List<string> couvert = ComparerAuMoteur("s117", 7);
        Assert.Equal(4, couvert.Count);
        Assert.All(couvert, c => Assert.Contains("tacle au pas 1, Pdef 0.7250, perte 0.6525", c));
        List<string> seul = ComparerAuMoteur("s117-seul", 7);
        Assert.DoesNotContain(seul, c => c.Contains(": tacle"));
        Assert.Contains(seul, c => c.StartsWith("conduite_but : arrêt par le corps du 6", StringComparison.Ordinal));
    }

    // ================================================================== DP3 : R8 en un seul exemplaire

    [Fact(DisplayName = "Reprise, test de sens 5 (DP3, modèle P14) : R8 appelée comme la Décision l'appelle (PasDuJoueur.Deplacer, ses réglages et ses capacités de course) donne le même dernier chiffre que la Physique (DeplacerLeJoueur) : sur 3 000 cas tirés au sort (départ arrêté ou lancé, jusqu'au-delà de la vitesse maximale, près des lignes ou au milieu, pleine vitesse ou vitesse de conduite), les distances parcourues pas par pas sont égales")]
    public void DP3_R8_MemeDernierChiffreQueLaPhysique()
    {
        Partie p = Jouer("s117");
        var lecteur = new LecteurDeReglages(p.Entree.ReglagesMoteur);
        var physique = new PhysiqueDuPas(lecteur);
        double r(string nom) => lecteur.Demander(nom);
        EtatDuMatch etat = MiseEnPlace.DepuisLeDepart(p.Entree, out _);
        JoueurVu modele = Vu(p.Photos[0], "A", 7);
        var hasard = new Random(2112);
        double Entre(double a, double b) => a + (b - a) * hasard.NextDouble();
        for (int cas = 0; cas < 3000; cas++)
        {
            double x = hasard.Next(4) == 0 ? (hasard.Next(2) == 0 ? -1 : 1) * Entre(51.0, 52.5) : Entre(-52.5, 52.5);
            double y = hasard.Next(4) == 0 ? (hasard.Next(2) == 0 ? -1 : 1) * Entre(33.0, 34.0) : Entre(-34.0, 34.0);
            double vitesse = hasard.Next(3) == 0 ? 0.0 : Entre(0.0, 11.0), angle = Entre(0.0, 6.283185307179586);
            JoueurVu vu = modele with { X = x, Y = y, Vx = vitesse * Math.Cos(angle), Vy = vitesse * Math.Sin(angle) };
            double distance = hasard.Next(3) == 0 ? Entre(0.0, 3.0) : Entre(0.0, 30.0), cap = Entre(0.0, 6.283185307179586);
            double qx = Math.Clamp(x + distance * Math.Cos(cap), -52.5, 52.5), qy = Math.Clamp(y + distance * Math.Sin(cap), -34.0, 34.0);
            int k = 1 + hasard.Next(30);
            double[] vraies = physique.DistancesParcouruesDeReference(etat, vu, qx, qy, k, sansFreinage: false);
            double cx = vu.X, cy = vu.Y, cvx = vu.Vx, cvy = vu.Vy;
            for (int n = 0; n < k; n++)
            {
                PasDuJoueur.Deplacer(physique.ModeleDuTir.VitesseMaximale(vu), physique.ModeleDuTir.AccelerationMaximale(vu), r("deplacement.part_freinage"),
                    r("deplacement.vitesse_arret_net"), r("deplacement.part_demarrage"), true, qx, qy, 1.0, false, 52.5, 34.0, ref cx, ref cy, ref cvx, ref cvy);
                double dx = cx - vu.X, dy = cy - vu.Y;
                Assert.True(Maths.Racine(dx * dx + dy * dy) == vraies[n], $"cas {cas}, pas {n + 1} : Décision {Maths.Racine(dx * dx + dy * dy)}, Physique {vraies[n]}");
            }
        }
    }

    // ================================================================== le compteur (c) réécrit

    [Fact(DisplayName = "Reprise, compteur (c) réécrit, S117 : la conduite choisie par A7 au pas 2 est suivie jusqu'à sa décision suivante ; sa perte prévue (0,6525) tombe dans la tranche « 0,6 et plus », le tacle du pas 2 est compté comme perte constatée, « un tacle était prévu », « au même pas », « le tacleur est le presseur prévu » ; l'ancienne mesure est la somme de ses quatre parts")]
    public void CompteurC_S117()
    {
        Partie p = Jouer("s117");
        Assert.Equal("conduite_but", p.Premiere.Choix);
        SortedDictionary<string, long> c = p.Compteurs;
        Assert.Equal(1, c["tranche4.gardes.conduite"]);
        Assert.Equal(652_500, c["tranche4.pertes_prevues_millioniemes.conduite"]);
        Assert.Equal(1, c["tranche4.pertes_constatees.conduite"]);
        Assert.Equal(1, c["pertes_avec_tacle_au_meme_pas.conduite"]);
        Assert.Equal(0, c["pertes_avec_tacle_a_un_autre_pas.conduite"]);
        Assert.Equal(1, c["pertes_par_le_presseur_prevu.conduite"]);
        foreach (string type in new[] { "conduite", "attente" })
            Assert.Equal(c["pertes_ancienne_mesure." + type],
                c["pertes_constatees." + type] + c["pertes_apres_la_decision_suivante." + type] + c["pertes_dans_un_dribble." + type] + c["pertes_de_declencheur_inconnu." + type]);
    }
    // ================================================================== les réductions de coût exactes de la reprise (C4)

    private static IEnumerable<object?> CeQueLitLePorteur(DecisionNotee d) =>
        d.Options.Select(o => (object?)(o.Option, o.Cible, o.Reussite, o.NoteSansBruit, o.Note, o.Valeur?.Q, o.Valeur?.V0, o.Valeur?.Composante, o.Valeur?.Duel?.Presseur,
            o.Valeur?.Duel?.TacleAuPas, o.Valeur?.Duel?.Pdef, o.Valeur?.Duel?.Perte, o.Valeur?.Duel?.ArretPar, o.Valeur?.Duel?.ArretAuPas));

    [Theory(DisplayName = "Reprise, réduction exacte C4 (aucun tacle possible : rien n'est déroulé) : chaque scène, jouée avec R166, R167 et le duel prévu « comme le moteur », puis sans aucune réduction : la même empreinte, et à chaque décision du porteur, option par option, la même note, la même valeur, le même presseur, le même pas de tacle, la même Pdef, la même perte, le même arrêt par un corps ; sans les réductions, aucun duel n'est réglé sans être déroulé")]
    [InlineData("s117")]
    [InlineData("s117-seul")]
    [InlineData("s112")]
    [InlineData("s112-pas-couvert")]
    [InlineData("s113")]
    [InlineData("s113-pas-couvert")]
    public void C4_ReductionExacte_Scenes(string situation)
    {
        Partie avec = Jouer(situation, o => Allumer(o, R166, R167, DP)), sans = Jouer(situation, o => Allumer(o, R166, R167, DP), sansReductions: true);
        Assert.Equal(sans.Empreinte, avec.Empreinte);
        Assert.Equal(sans.Decisions.Count, avec.Decisions.Count);
        foreach ((DecisionNotee a, DecisionNotee b) in avec.Decisions.Zip(sans.Decisions))
        {
            Assert.Equal((b.Pas, b.Choix, b.CibleDuChoix), (a.Pas, a.Choix, a.CibleDuChoix));
            Assert.Equal(CeQueLitLePorteur(b), CeQueLitLePorteur(a));
        }
        Assert.Equal(sans.Compteurs["duels_prevus"], avec.Compteurs["duels_prevus"]);
        Assert.Equal(0, sans.Compteurs["duels_regles_sans_derouler"]);
    }

    [Fact(DisplayName = "Reprise, réduction exacte C4, le cas où elle sert : S117 avec B6 à l'arrêt en (100 ; 20), à 32 m du porteur (personne ne peut arriver à portée de tacle avant la fin de la garde) : avec les réductions, des duels prévus sont réglés sans rien dérouler ; sans elles, aucun ; les notes du porteur, option par option, et l'empreinte sont les mêmes ; aucune perte n'est prévue")]
    public void C4_ReductionExacte_PersonneAPortee()
    {
        static void Reculer(JsonObject o)
        {
            JsonObject b6 = JoueurDuFichier(o, "B", 6);
            b6["position"] = new JsonArray(100.0, 20.0);
            b6["vitesse"] = new JsonArray(0.0, 0.0);
            JsonObject b4 = JoueurDuFichier(o, "B", 4);
            b4["position"] = new JsonArray(102.0, 22.0);
        }
        Partie avec = Jouer("s117", Reculer), sans = Jouer("s117", Reculer, sansReductions: true);
        Assert.Equal(sans.Empreinte, avec.Empreinte);
        Assert.Equal(sans.Decisions.Count, avec.Decisions.Count);
        foreach ((DecisionNotee a, DecisionNotee b) in avec.Decisions.Zip(sans.Decisions))
            Assert.Equal(CeQueLitLePorteur(b), CeQueLitLePorteur(a));
        Assert.True(avec.Compteurs["duels_regles_sans_derouler"] > 0, "C4 n'a réglé aucun duel");
        Assert.Equal(0, sans.Compteurs["duels_regles_sans_derouler"]);
        Assert.Equal(sans.Compteurs["duels_prevus"], avec.Compteurs["duels_prevus"]);
        foreach (OptionNotee o in avec.Premiere.Options.Where(o => o.Valeur?.Duel != null))
            Assert.Equal(0.0, o.Valeur!.Duel!.Value.Perte);
    }
    // ================================================================== la portée du dribble, lue comme la Physique la juge

    [Fact(DisplayName = "Reprise, portée du dribble (R47) lue comme la Physique la juge (R81) : sur la photo de S117, B6 est posé à « dribble.distance » de A7 sous des milliers d'angles ; pour certains, la distance des deux places dans le repère du terrain (celle que juge la Physique) n'est pas sous la borne, et le porteur d'avant la reprise propose quand même le dribble (le geste serait refusé : une anomalie technique, relevée 3 fois sur 20 matchs). Avec le duel prévu « comme le moteur », sur ces mêmes photos, le dribble n'est plus proposé ; quand la Physique dit « à portée », il l'est toujours")]
    public void PorteeDuDribble_CommeLaPhysique()
    {
        Partie avant = Jouer("s117-ancien-duel"), reprise = Jouer("s117");
        double borne = new LecteurDeReglages(reprise.Entree.ReglagesMoteur).Demander("dribble.distance");
        PhotoDeLInstant e0 = avant.Photo;
        JoueurVu a7 = Vu(e0, "A", 7), b6 = Vu(e0, "B", 6);
        static bool Propose(Partie p, PhotoDeLInstant photo) =>
            p.Decision.NotesDuPorteur(photo, Vu(photo, "A", 7)).Any(n => n.Option.StartsWith("dribble", StringComparison.Ordinal));
        int surLaBorne = 0, aPortee = 0;
        for (int k = 1; k <= 5000 && (surLaBorne < 3 || aPortee < 3); k++)
        {
            double angle = 0.0001 * k;
            double x = a7.X + borne * Math.Cos(angle), y = a7.Y + borne * Math.Sin(angle);
            double dx = x - a7.X, dy = y - a7.Y;
            bool laPhysiqueDitAPortee = Maths.Racine(dx * dx + dy * dy) < borne;
            if (laPhysiqueDitAPortee && aPortee >= 3) continue;
            PhotoDeLInstant photo = e0 with { Joueurs = e0.Joueurs.Select(j => ReferenceEquals(j, b6) ? b6 with { X = x, Y = y, Vx = 0.0, Vy = 0.0 } : j).ToList() };
            if (!Propose(avant, photo)) continue;
            if (laPhysiqueDitAPortee)
            {
                aPortee++;
                Assert.True(Propose(reprise, photo), $"angle {angle} : à portée pour la Physique, le dribble doit rester proposé");
            }
            else
            {
                surLaBorne++;
                Assert.False(Propose(reprise, photo), $"angle {angle} : hors de portée pour la Physique, le dribble ne doit plus être proposé");
            }
        }
        Assert.True(surLaBorne > 0, "aucun angle n'a donné le cas de la borne : le test ne montre rien");
        Assert.True(aPortee > 0, "aucun angle n'a donné un dribble à portée : le test ne montre rien");
    }
}
