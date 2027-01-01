using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jeu.Commande;
using Jeu.Commande.Balayage;
using Jeu.Commande.Commandes;
using Jeu.Donnees;
using Jeu.Match.Agents;
using Jeu.Match.Agents.Decision;
using Jeu.Match.Agents.Etat;
using Jeu.Match.Contrat;
using Jeu.Noyau;
using Xunit;
using Xunit.Abstractions;

namespace Jeu.Tests.Agents;

/// <summary>
/// Lot 62 « l'horizon du duel que le porteur prévoit » (R294 : le tacle prévu d'une conduite ne compte que dans la période de décision ; R295 : il ne compte que jusqu'au pas où le porteur atteint D en courant sans freiner ;
/// Decision/LeLot62.cs et LeDuelPrevu.cs). Les scènes sont S117 (A7 porteur en (75 ; 0) à l'arrêt, B6 désigné, B4 qui le couvre, gardien B1) où B6 est reposé à « d » mètres devant A7, à « v » m/s vers lui : le tacle que la Décision
/// prévoit tombe alors à un pas connu (écrit dans chaque test, vérifié par lui) ; les pas 1 à 5 sont dans la période, les pas 6 et au-delà hors d'elle. Le duel est lu dans les notes du porteur (le pas 2, la première décision).
/// </summary>
public class TestsDuLot62
{
    private readonly ITestOutputHelper _sortie;

    public TestsDuLot62(ITestOutputHelper sortie) => _sortie = sortie;

    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    private sealed record Partie(List<DecisionNotee> Decisions, SortedDictionary<long, PhotoDeLInstant> Photos, MoteurAgents Moteur, string Empreinte)
    {
        public DecisionNotee Premiere => Decisions.OrderBy(d => d.Pas).First();
        /// <summary>La photo sur laquelle le porteur décide au pas 2 : E_0 du duel prévu.</summary>
        public PhotoDeLInstant Photo => Photos[1];
    }

    /// <summary>Une situation changée : « changer » modifie son fichier, « regler » le moteur ; « reglages » : des valeurs du fichier de réglages, posées dans la situation.</summary>
    private static Partie Jouer(string situation, Action<JsonObject>? changer, Action<MoteurAgents>? regler, params (string Nom, double Valeur)[] reglages)
    {
        string racine = Depot.CopieDesDonnees();
        try
        {
            string chemin = Path.Combine(racine, "donnees", "situations", situation + ".json");
            JsonObject o = JsonNode.Parse(File.ReadAllText(chemin))!.AsObject();
            changer?.Invoke(o);
            if (reglages.Length > 0)
            {
                var r = new JsonObject();
                foreach ((string nom, double valeur) in reglages) r[nom] = valeur;
                o["reglages"] = r;
            }
            File.WriteAllText(chemin, o.ToJsonString());
            var donnees = new DonneesDuJeu(racine);
            var decisions = new List<DecisionNotee>();
            var photos = new SortedDictionary<long, PhotoDeLInstant>();
            var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus, null, p => { photos[p.Pas] = p; return null!; }) { NotesDuPorteur = decisions.Add };
            regler?.Invoke(m);
            EntreeDuMatch entree = CommandeSituation.Entree(donnees, m, donnees.LireSituation(situation), 1);
            List<LigneDuJournal> lignes = JournalDuMatch.Jouer(m, entree).Select(l => l.Ligne).ToList();
            return new Partie(decisions, photos, m, ((Fin)lignes[^1]).Empreinte);
        }
        finally
        {
            try { Directory.Delete(racine, recursive: true); } catch (IOException) { }
        }
    }

    private static JsonObject Joueur(JsonObject s, string equipe, int numero) =>
        s["joueurs"]!.AsArray().Select(j => j!.AsObject()).Single(j => (string)j["equipe"]! == equipe && (int)j["numero"]! == numero);

    /// <summary>S117 avec B6 à « d » mètres devant A7, qui court vers lui à « v » m/s (A7 reste à l'arrêt en (75 ; 0)).</summary>
    private static Action<JsonObject> Scene(double d, double v) => o =>
    {
        JsonObject b6 = Joueur(o, "B", 6);
        b6["position"] = new JsonArray(75.0 + d, 0.0);
        b6["vitesse"] = new JsonArray(-v, 0.0);
    };

    private static Partie Essai(double d, double v, bool r294, bool r295, params (string Nom, double Valeur)[] reglages) =>
        Jouer("s117", Scene(d, v), m => { m.AvecLeDuelNeJugeQueLEngagement = r294; m.AvecLeDuelJugeLaDureeJusquaD = r295; }, reglages);

    private static DuelPrevu Duel(Partie p, string option) => p.Premiere.Options.Single(o => o.Option == option).Valeur!.Duel!.Value;

    private static IEnumerable<string> Conduites(Partie p) => p.Premiere.Options.Where(o => o.Option.StartsWith("conduite", StringComparison.Ordinal)).Select(o => o.Option);

    private static string Resume(Partie p) =>
        string.Join(" ; ", Conduites(p).Select(c => { DuelPrevu d = Duel(p, c); return $"{c} tacle {d.TacleAuPas?.ToString(Invariant) ?? "-"} arrêt {d.ArretAuPas?.ToString(Invariant) ?? "-"} perte {d.Perte.ToString("F4", Invariant)} long {d.LongTacleAuPas?.ToString(Invariant) ?? "-"}"; }));

    /// <summary>
    /// Ce qu'une fenêtre de « fenetre » pas doit faire sur un duel prévu sans règle, pour chaque conduite : un tacle prévu jusqu'au pas « fenetre » est gardé tel quel (et rien n'est écrit pour les notes) ; un tacle prévu plus tard n'est pas
    /// retenu (aucun tacle, perte nulle, p = 1) et le premier tacle écarté est gardé pour les notes (pas, chance du défenseur, perte : ceux du duel sans règle). Les options qui ne sont pas des conduites gardent leurs notes.
    /// </summary>
    private void VerifierLaFenetre(Partie sans, Partie avec, int fenetre, string quoi)
    {
        _sortie.WriteLine($"{quoi} : sans règle {Resume(sans)} | avec {Resume(avec)}");
        Assert.Equal(Conduites(sans).ToArray(), Conduites(avec).ToArray());
        foreach (string c in Conduites(sans))
        {
            DuelPrevu e = Duel(sans, c), a = Duel(avec, c);
            Assert.Null(e.LongTacleAuPas);
            if (e.TacleAuPas is not int pas || pas <= fenetre)
            {
                Assert.Equal((e.TacleAuPas, e.Pdef, e.Perte, e.ArretAuPas, e.ArretPar), (a.TacleAuPas, a.Pdef, a.Perte, a.ArretAuPas, a.ArretPar));
                Assert.Null(a.LongTacleAuPas);
                Assert.Null(a.LongPdef);
                Assert.Null(a.LongPerte);
            }
            else
            {
                Assert.Null(a.TacleAuPas);
                Assert.Equal(0.0, a.Perte);
                Assert.Equal(1.0, a.PGarde);
                Assert.Null(a.Pdef);
                Assert.Equal(e.TacleAuPas, a.LongTacleAuPas);
                Assert.Equal(e.Pdef, a.LongPdef);
                Assert.Equal(e.Perte, a.LongPerte);
                Assert.Equal(1.0, avec.Premiere.Options.Single(o => o.Option == c).Reussite);
            }
        }
        foreach (OptionNotee o in sans.Premiere.Options.Where(o => !o.Option.StartsWith("conduite", StringComparison.Ordinal)))
            Assert.Equal(o.NoteSansBruit, avec.Premiere.Options.Single(x => x.Option == o.Option && x.Cible == o.Cible).NoteSansBruit);
    }

    // ------------------------------------------------------------------ R294, le duel prévu ne juge que l'engagement

    [Theory(DisplayName = "R294, le tacle prévu après la période de décision (pas 6 et plus) n'est pas retenu : aucun tacle, perte 0, p = 1, et ce que le duel aurait donné sans la règle est gardé pour les notes (pas, chance, perte) ; B6 reposé devant A7 : le tacle éteint tombe au pas 7 (B6 à 3,0 m), 6 (2,4 m, il court à 2 m/s), 6 (3,2 m, 4 m/s), 8 (4,0 m)")]
    [InlineData(3.0, 0.0, 7)]
    [InlineData(2.4, 2.0, 6)]
    [InlineData(3.2, 4.0, 6)]
    [InlineData(4.0, 0.0, 8)]
    public void R294_LeTacleApresLaPeriodeNEstPasRetenu(double d, double v, int pasDuTacle)
    {
        Partie sans = Essai(d, v, false, false), avec = Essai(d, v, true, false);
        Assert.Equal(pasDuTacle, Duel(sans, "conduite_but").TacleAuPas);
        VerifierLaFenetre(sans, avec, 5, $"B6 à {d} m, {v} m/s");
        Assert.Equal(pasDuTacle, Duel(avec, "conduite_but").LongTacleAuPas);
    }

    [Theory(DisplayName = "R294, le tacle prévu dans la période (pas 1 à 5) est retenu tel quel, au pas 5 compris : B6 à 1,6 m à 4 m/s (pas 1), 2,0 m à 2 m/s (pas 5), 2,4 m à 3 m/s (pas 5), 2,8 m à 4 m/s (pas 5) ; rien n'est écrit pour les notes")]
    [InlineData(1.6, 4.0, 1)]
    [InlineData(2.0, 2.0, 5)]
    [InlineData(2.4, 3.0, 5)]
    [InlineData(2.8, 4.0, 5)]
    public void R294_LeTacleDansLaPeriodeEstRetenu(double d, double v, int pasDuTacle)
    {
        Partie sans = Essai(d, v, false, false), avec = Essai(d, v, true, false);
        Assert.Equal(pasDuTacle, Duel(sans, "conduite_but").TacleAuPas);
        VerifierLaFenetre(sans, avec, 5, $"B6 à {d} m, {v} m/s");
        Assert.Equal(pasDuTacle, Duel(avec, "conduite_but").TacleAuPas);
    }

    [Fact(DisplayName = "R294, la fenêtre est « decision.periode » : à 8 pas les tacles des pas 7 et 8 sont retenus ; à 3 pas le tacle du pas 5 ne l'est plus et celui du pas 1 l'est encore")]
    public void R294_LaFenetreEstLaPeriodeDeDecision()
    {
        foreach ((double d, double v, int pas) in new[] { (3.0, 0.0, 7), (4.0, 0.0, 8) })
        {
            Partie sans = Essai(d, v, false, false, ("decision.periode", 8.0)), avec = Essai(d, v, true, false, ("decision.periode", 8.0));
            Assert.Equal(pas, Duel(sans, "conduite_but").TacleAuPas);
            VerifierLaFenetre(sans, avec, 8, $"période 8, B6 à {d} m");
            Assert.Equal(pas, Duel(avec, "conduite_but").TacleAuPas);
        }
        Partie s5 = Essai(2.0, 2.0, false, false, ("decision.periode", 3.0)), a5 = Essai(2.0, 2.0, true, false, ("decision.periode", 3.0));
        Assert.Equal(5, Duel(s5, "conduite_but").TacleAuPas);
        VerifierLaFenetre(s5, a5, 3, "période 3, B6 à 2,0 m, 2 m/s");
        Assert.Null(Duel(a5, "conduite_but").TacleAuPas);
        Assert.Equal(5, Duel(a5, "conduite_but").LongTacleAuPas);
        Partie s1 = Essai(1.6, 4.0, false, false, ("decision.periode", 3.0)), a1 = Essai(1.6, 4.0, true, false, ("decision.periode", 3.0));
        VerifierLaFenetre(s1, a1, 3, "période 3, B6 à 1,6 m, 4 m/s");
        Assert.Equal(1, Duel(a1, "conduite_but").TacleAuPas);
    }

    [Fact(DisplayName = "R294 ne touche que la conduite : l'attente prévue (tacle au pas 4, B6 à 2,4 m à 4 m/s) garde son tacle, sa chance et sa perte ; les passes, le tir et la temporisation gardent leurs notes")]
    public void R294_SeulementLesConduites()
    {
        Partie sans = Essai(2.4, 4.0, false, false), avec = Essai(2.4, 4.0, true, false);
        DuelPrevu e = Duel(sans, "temporisation"), a = Duel(avec, "temporisation");
        Assert.Equal(4, e.TacleAuPas);
        Assert.Equal((e.TacleAuPas, e.Pdef, e.Perte, (int?)null), (a.TacleAuPas, a.Pdef, a.Perte, a.LongTacleAuPas));
        VerifierLaFenetre(sans, avec, 5, "B6 à 2,4 m, 4 m/s");
    }

    // ------------------------------------------------------------------ R295, le duel prévu juge la durée jusqu'à D

    /// <summary>A7 sur la photo de la décision et le point D de sa conduite vers le but (repère du terrain), 5 m devant lui.</summary>
    private static (JoueurVu A7, double X, double Y) PointD(Partie p, string option = "conduite_but")
    {
        JoueurVu a7 = p.Photo.Joueurs.Single(j => j.Equipe == "A" && j.Numero == 7);
        DecisionDesJoueurs.GardePrevue g = p.Moteur.DecisionDuDernierMatch!.GardesPrevuesCommeLeMoteur(p.Photo, a7).Single(x => x.Option == option);
        double l = Math.Sqrt(g.Direction!.Value.X * g.Direction.Value.X + g.Direction.Value.Y * g.Direction.Value.Y);
        return (a7, a7.X + 5.0 * g.Direction.Value.X / l, a7.Y + 5.0 * g.Direction.Value.Y / l);
    }

    [Fact(DisplayName = "R295, depuis l'arrêt le porteur atteint D (5 m devant lui) sans freiner au pas 15, et lancé à 5 m/s au pas 9 : la fenêtre du tacle est ce pas ; le tacle du pas 15 (B6 à 9 m) est retenu, celui du pas 16 (B6 à 10 m) ne l'est pas ; un tacle au pas 7 (B6 à 3 m) est retenu")]
    public void R295_LeTacleApresLArriveeEnDNEstPasRetenu()
    {
        Partie sans9 = Essai(9.0, 0.0, false, false), avec9 = Essai(9.0, 0.0, false, true);
        (JoueurVu a7, double dx, double dy) = PointD(sans9);
        DecisionDesJoueurs decision = sans9.Moteur.DecisionDuDernierMatch!;
        Assert.Equal(15, decision.PasJusquaDPourLesTests(a7, dx, dy));
        Assert.Equal(9, decision.PasJusquaDPourLesTests(a7 with { Vx = 5.0 }, dx, dy));
        Assert.Equal(15, Duel(sans9, "conduite_but").TacleAuPas);
        VerifierLaFenetre(sans9, avec9, 15, "B6 à 9 m");
        Assert.Equal(15, Duel(avec9, "conduite_but").TacleAuPas);

        Partie sans10 = Essai(10.0, 0.0, false, false), avec10 = Essai(10.0, 0.0, false, true);
        Assert.Equal(16, Duel(sans10, "conduite_but").TacleAuPas);
        VerifierLaFenetre(sans10, avec10, 15, "B6 à 10 m");
        Assert.Null(Duel(avec10, "conduite_but").TacleAuPas);
        Assert.Equal(16, Duel(avec10, "conduite_but").LongTacleAuPas);

        Partie sans3 = Essai(3.0, 0.0, false, false), avec3 = Essai(3.0, 0.0, false, true);
        Assert.Equal(7, Duel(sans3, "conduite_but").TacleAuPas);
        VerifierLaFenetre(sans3, avec3, 15, "B6 à 3 m");
    }

    [Fact(DisplayName = "R295 ne touche que la conduite : l'attente prévue (tacle au pas 4, B6 à 2,4 m à 4 m/s) garde son tacle, sa chance et sa perte, alors que son « pas jusqu'à D » serait 1 (le porteur qui attend est déjà sur son point)")]
    public void R295_SeulementLesConduites()
    {
        Partie sans = Essai(2.4, 4.0, false, false), avec = Essai(2.4, 4.0, false, true);
        DuelPrevu e = Duel(sans, "temporisation"), a = Duel(avec, "temporisation");
        Assert.Equal(4, e.TacleAuPas);
        Assert.Equal((e.TacleAuPas, e.Pdef, e.Perte, (int?)null), (a.TacleAuPas, a.Pdef, a.Perte, a.LongTacleAuPas));
        JoueurVu a7 = avec.Photo.Joueurs.Single(j => j.Equipe == "A" && j.Numero == 7);
        Assert.Equal(1, avec.Moteur.DecisionDuDernierMatch!.PasJusquaDPourLesTests(a7, a7.X, a7.Y));
    }

    [Fact(DisplayName = "R294 et R295 ensemble : la plus petite des deux fenêtres ; B6 à 3 m (tacle au pas 7) : écarté par R294 (5), retenu par R295 (15), écarté par les deux ; avec « decision.periode » à 20, B6 à 10 m (tacle au pas 16) : retenu par R294 (20), écarté par R295 (15), écarté par les deux")]
    public void R294EtR295_LaPlusPetiteFenetre()
    {
        Partie sans = Essai(3.0, 0.0, false, false), seule294 = Essai(3.0, 0.0, true, false), seule295 = Essai(3.0, 0.0, false, true), les2 = Essai(3.0, 0.0, true, true);
        Assert.Equal(7, Duel(sans, "conduite_but").TacleAuPas);
        Assert.Null(Duel(seule294, "conduite_but").TacleAuPas);
        Assert.Equal(7, Duel(seule295, "conduite_but").TacleAuPas);
        Assert.Null(Duel(les2, "conduite_but").TacleAuPas);
        Assert.Equal(Resume(seule294), Resume(les2));
        Assert.Equal(seule294.Empreinte, les2.Empreinte);

        Partie s = Essai(10.0, 0.0, false, false, ("decision.periode", 20.0)), r294 = Essai(10.0, 0.0, true, false, ("decision.periode", 20.0)),
            r295 = Essai(10.0, 0.0, false, true, ("decision.periode", 20.0)), deux = Essai(10.0, 0.0, true, true, ("decision.periode", 20.0));
        Assert.Equal(16, Duel(s, "conduite_but").TacleAuPas);
        Assert.Equal(16, Duel(r294, "conduite_but").TacleAuPas);
        Assert.Null(Duel(r295, "conduite_but").TacleAuPas);
        Assert.Null(Duel(deux, "conduite_but").TacleAuPas);
        Assert.Equal(16, Duel(deux, "conduite_but").LongTacleAuPas);
    }

    /// <summary>S117 où A7 est forcé à conduire dans le cap « angle » (repère de A : (cos ; sin) en (u ; v)), à partir de la vitesse « vx », avec la course sans freinage de R279 (celle que R295 prévoit), B6 loin de lui. « decision.periode » à 30 : le porteur ne redécide pas avant la fin de la scène, son geste forcé dure jusqu'au bout.</summary>
    private static Partie ConduiteForcee(double angle, double vx, bool r278)
    {
        double gx = Math.Cos(angle * Math.PI / 180.0), gv = Math.Sin(angle * Math.PI / 180.0);
        return Jouer("s117", o =>
        {
            JsonObject b6 = Joueur(o, "B", 6);
            b6["position"] = new JsonArray(95.0, 25.0);
            b6["vitesse"] = new JsonArray(0.0, 0.0);
            JsonObject a7 = Joueur(o, "A", 7);
            a7["vitesse"] = new JsonArray(vx, 0.0);
            a7["statut"] = "force";
            a7["geste"] = new JsonObject { ["nom"] = "CONDUIRE", ["parametres"] = new JsonObject { ["direction"] = new JsonArray(gx, gv) }, ["erreur"] = "sans_erreur", ["tirages"] = null, ["au_pas"] = 2 };
        }, m => { m.AvecLePorteurNeFreinePasPourSonPointVise = true; m.AvecLaCourseAvecLeBallon = r278; }, ("decision.periode", 30.0));
    }

    [Theory(DisplayName = "R295, le pas jusqu'à D est celui du moteur : A7 forcé à conduire (course sans freinage, R279) dans un cap de 0, 30, 60, −45 ou 100 degrés, depuis l'arrêt ou lancé à 3 ou 5 m/s, avec ou sans R278 (le porteur qui conduit plus vite et accélère moins) ; le premier pas où le porteur du journal a couvert ce qui lui restait jusqu'à D (5 m) est celui que la Décision calcule")]
    [InlineData(0.0, 0.0, false)]
    [InlineData(30.0, 0.0, false)]
    [InlineData(60.0, 0.0, false)]
    [InlineData(-45.0, 3.0, false)]
    [InlineData(100.0, 0.0, false)]
    [InlineData(0.0, 5.0, false)]
    [InlineData(30.0, 5.0, false)]
    [InlineData(60.0, 3.0, false)]
    [InlineData(0.0, 0.0, true)]
    [InlineData(30.0, 0.0, true)]
    [InlineData(-45.0, 3.0, true)]
    [InlineData(60.0, 5.0, true)]
    public void R295_LePasJusquaDEstCeluiDuMoteur(double angle, double vx, bool r278)
    {
        Partie p = ConduiteForcee(angle, vx, r278);
        JoueurVu a7 = p.Photo.Joueurs.Single(j => j.Equipe == "A" && j.Numero == 7);
        // Le repère du terrain a y = −v : le cap (u ; v) du geste donne la cible (x ; y) = position + 5 m × (cos ; −sin).
        double dx = a7.X + 5.0 * Math.Cos(angle * Math.PI / 180.0), dy = a7.Y - 5.0 * Math.Sin(angle * Math.PI / 180.0);
        int calcule = p.Moteur.DecisionDuDernierMatch!.PasJusquaDPourLesTests(a7, dx, dy);
        int lu = 0;
        for (int j = 1; j <= 25 && lu == 0; j++)
        {
            JoueurVu avant = p.Photos[j].Joueurs.Single(x => x.Equipe == "A" && x.Numero == 7), apres = p.Photos[1 + j].Joueurs.Single(x => x.Equipe == "A" && x.Numero == 7);
            double reste = Math.Sqrt((dx - avant.X) * (dx - avant.X) + (dy - avant.Y) * (dy - avant.Y));
            double pas = Math.Sqrt((apres.X - avant.X) * (apres.X - avant.X) + (apres.Y - avant.Y) * (apres.Y - avant.Y));
            if (pas * (1.0 + 1e-9) >= reste) lu = j;
        }
        _sortie.WriteLine($"cap {angle}°, {vx} m/s, R278 {r278} : la Décision calcule le pas {calcule}, le journal du moteur a couvert le reste au pas {lu}");
        // Un porteur qui ne couvre pas ce qui lui reste en 25 pas (R278 et R279 : il court vite, tourne peu et ne revient pas) : la Décision, qui ne va pas plus loin que la borne de 30 pas, rend plus de 25.
        if (lu == 0) Assert.True(calcule > 25, $"le journal n'atteint pas D en 25 pas, la Décision donne {calcule}");
        else Assert.Equal(lu, calcule);
    }

    // ------------------------------------------------------------------ la prévision reste celle du moteur, les notes, les interrupteurs

    [Theory(DisplayName = "Lot 62, « prévoir comme le moteur » reste vrai : avec R294 et R295 allumées, chaque option du porteur, prévue sur la photo de sa décision puis jouée par le moteur en geste imposé, a ses places, ses vitesses et son tacle prévus égaux à ceux du journal au bit près, jusqu'à la décision suivante (5 pas)")]
    [InlineData("s117", 7)]
    [InlineData("s117-seul", 7)]
    public void LaPrevisionEstLeJournalDuMoteur(string situation, int porteur)
    {
        List<string> constats = Jeu.Tests.Decision.TestsDuDuelPrevuCommeLeMoteur.ComparerAuMoteur(situation, porteur, null, m => { m.AvecLeDuelNeJugeQueLEngagement = true; m.AvecLeDuelJugeLaDureeJusquaD = true; });
        Assert.NotEmpty(constats);
        foreach (string c in constats) _sortie.WriteLine(c);
    }

    [Fact(DisplayName = "Lot 62, les notes du porteur : « long_tacle_au_pas », « long_pdef » et « long_perte » sont écrits pour la conduite quand une règle a écarté un tacle (ceux du duel sans règle), et jamais sinon (la ligne d'avant) ; « tacle_au_pas » est alors nul")]
    public void LesNotesEcriventLeTacleEcarte()
    {
        Partie sans = Essai(3.0, 0.0, false, false), avec = Essai(3.0, 0.0, true, false), dansLaPeriode = Essai(2.0, 2.0, true, false);
        string ligneSans = NotesDuPorteurEnFichier.Ligne(sans.Premiere), ligneAvec = NotesDuPorteurEnFichier.Ligne(avec.Premiere), ligneDansLaPeriode = NotesDuPorteurEnFichier.Ligne(dansLaPeriode.Premiere);
        Assert.DoesNotContain("long_", ligneSans);
        Assert.DoesNotContain("long_", ligneDansLaPeriode);
        DuelPrevu e = Duel(sans, "conduite_but");
        JsonObject option = JsonNode.Parse(ligneAvec)!["options"]!.AsArray().Select(o => o!.AsObject()).First(o => (string)o["option"]! == "conduite_but");
        Assert.Equal(7, (int)option["long_tacle_au_pas"]!);
        Assert.Equal(Math.Round(e.Pdef!.Value, 4), (double)option["long_pdef"]!, 9);
        Assert.Equal(Math.Round(e.Perte, 4), (double)option["long_perte"]!, 9);
        Assert.Null(option["tacle_au_pas"]);
        Assert.True(option.ContainsKey("tacle_au_pas"));
    }

    [Fact(DisplayName = "Lot 62, interrupteurs, matchs : la graine 42 éteinte garde l'empreinte d'avant le lot (6adb.4c65.52ef), la 18 aussi (6902.564c.223a) ; avec K15 la graine 1 garde 85f2.4d41.9574 ; K15 + R294 seule donne 7b19.ff49.ebca, + R295 seule 1daf.a97b.f3f9, les deux 7b19.ff49.ebca (R294 est la plus petite des deux fenêtres)")]
    public void InterrupteurMatchs()
    {
        string Match(long graine, bool r294, bool r295, string[]? lots = null)
        {
            PreparationDuMatch preparation = PreparationDuMatch.Preparer(Depot.Racine, null, null);
            var moteur = (MoteurAgents)preparation.Moteur;
            if (lots != null) Interrupteurs.Appliquer(moteur, lots);
            moteur.AvecLeDuelNeJugeQueLEngagement = r294;
            moteur.AvecLeDuelJugeLaDureeJusquaD = r295;
            return ((Fin)JournalDuMatch.Jouer(moteur, preparation.Entree(graine, true)).Select(l => l.Ligne).Last()).Empreinte;
        }
        string[] k15 = File.ReadAllText(Path.Combine(Depot.Racine, "..", "qualite", "balayage", "2026-12-23", "candidate-ensemble-3.txt")).Trim().Split(',')
            .Concat(new[] { "r290-l-attente-en-course-ne-s-arrete-pas", "r291-le-porteur-libre-court-a-sa-vitesse-avec-ballon" }).ToArray();
        Assert.Equal("6adb.4c65.52ef", Match(42, false, false));
        Assert.Equal("6902.564c.223a", Match(18, false, false));
        Assert.Equal("85f2.4d41.9574", Match(1, false, false, k15));
        Assert.Equal("7b19.ff49.ebca", Match(1, true, false, k15));
        Assert.Equal("1daf.a97b.f3f9", Match(1, false, true, k15));
        Assert.Equal("7b19.ff49.ebca", Match(1, true, true, k15));
    }

    [Fact(DisplayName = "Lot 62, les clés « r294-le-duel-prevu-ne-juge-que-l-engagement » et « r295-le-duel-prevu-juge-la-duree-jusqu-a-d » allument chacune son interrupteur seul ; le plan « lot-62 » existe (6 configurations de 55, 56, 56, 57, 57 et 59 lots, K15 d'abord) ; aucune valeur nouvelle dans le fichier de réglages (403)")]
    public void Cles_Plan()
    {
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Assert.False(m.AvecLeDuelNeJugeQueLEngagement);
        Assert.False(m.AvecLeDuelJugeLaDureeJusquaD);
        Interrupteurs.Appliquer(m, new[] { "r294-le-duel-prevu-ne-juge-que-l-engagement" });
        Assert.True(m.AvecLeDuelNeJugeQueLEngagement);
        Assert.False(m.AvecLeDuelJugeLaDureeJusquaD);
        var n = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Interrupteurs.Appliquer(n, new[] { "r295-le-duel-prevu-juge-la-duree-jusqu-a-d" });
        Assert.False(n.AvecLeDuelNeJugeQueLEngagement);
        Assert.True(n.AvecLeDuelJugeLaDureeJusquaD);
        Assert.Contains("lot-62", Plans.Noms);
        var configurations = Plans.Construire("lot-62", Arguments.Lire("balayage", Array.Empty<string>(), new[] { "--lots" }, Array.Empty<string>()), PreparationDuMatch.Preparer(Depot.Racine, "agents", "base"));
        Assert.Equal(new[] { 55, 56, 56, 57, 57, 59 }, configurations.Select(c => c.Lots.Count).ToArray());
        Assert.Equal("r294-le-duel-prevu-ne-juge-que-l-engagement", configurations[1].Lots[^1]);
        Assert.Equal("r295-le-duel-prevu-juge-la-duree-jusqu-a-d", configurations[2].Lots[^1]);
        Assert.Equal(new[] { "r294-le-duel-prevu-ne-juge-que-l-engagement", "r295-le-duel-prevu-juge-la-duree-jusqu-a-d" }, configurations[3].Lots.Skip(55).ToArray());
        Assert.Equal(new[] { "r292-le-porteur-que-rien-ne-presse-avance", "r293-l-attente-sert-a-proteger" }, configurations[4].Lots.Skip(55).ToArray());
        Assert.Equal(configurations[4].Lots.Concat(new[] { "r294-le-duel-prevu-ne-juge-que-l-engagement", "r295-le-duel-prevu-juge-la-duree-jusqu-a-d" }).ToArray(), configurations[5].Lots.ToArray());
        Assert.Equal(new InterrupteursDuLot62(false, false), InterrupteursDuLot62.Eteints);
        Assert.False(InterrupteursDuLot62.Eteints.UneRegleAllumee);
        Assert.True(new InterrupteursDuLot62(true, false).UneRegleAllumee);
        Assert.True(new InterrupteursDuLot62(false, true).UneRegleAllumee);
        Assert.Equal(403, NomsDesReglages.Tous.Count);
    }
}
