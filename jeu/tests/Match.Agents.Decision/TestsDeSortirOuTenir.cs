using System.Collections.Concurrent;
using System.Globalization;
using System.Text.Json.Nodes;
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
/// Cycle 2.6, lot 2, « sortir ou tenir » (R119 sortie couverte, R120 angle de sortie, R121 couvreur au point, R122 partage de
/// la ligne, R123 profondeur de sortie, R124 approche freinée, R125 resserrement de la ligne ; spécification
/// specs/moteur-de-match/03-cycle-2-6-lot-2-declenchement-de-la-pression.md et sa relecture technique du 2026-12-16). Les
/// tests de sens (1) à (11) de la section 6 : (1) lot éteint, les empreintes d'avant ; (2) S71 à S78 et leurs variantes ;
/// (3) zone de danger : rien ne change ; (4) angles nuls = R120 éteinte ; (5) R119 : aucun membre de la ligne désigné sans
/// couverture ; (6) R122 : compteur (e) = 0 ; (7) aucune mémoire ; (8) miroir ; (9) R123 : aucune sortie au-delà de la
/// profondeur, profondeur très grande = R123 éteinte ; (10) R124 : approche.distance = 0 = R124 éteinte, jamais sous
/// approche.allure_min ; (11) R125 : intervalles des cibles, rien d'écarté du point d'appui, intervalle très grand = R125 éteinte.
///
/// Les nombres attendus viennent du programme specs/moteur-de-match/calculs/declenchement_pression.py (2026-12-16, « aucun
/// écart »), jamais relevés sur le moteur ; les trames du moteur suivent celles du programme à 6 mm près, pas par pas, dans
/// les 35 scènes. Positions : repère de A, qui défend le but en u = 0 ; dans le journal, x = u − 52,5 et y = −v.
/// </summary>
public class TestsDeSortirOuTenir
{
    private const double Tolerance = 0.01;
    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    private sealed record Partie(EntreeDuMatch Entree, List<LigneDuJournal> Lignes, SortedDictionary<long, PhotoDeLInstant> Photos,
        List<DecisionNotee> Notes, MoteurAgents Moteur)
    {
        public Trame[] Trames => Lignes.OfType<Trame>().ToArray();
        public Trame Au(long pas) => Trames.Single(t => t.Pas == pas);
        public string Empreinte => ((Fin)Lignes[^1]).Empreinte;

        public DecisionNotee PremiereDecision(string equipe, int numero) =>
            Notes.Where(n => n.Equipe == equipe && n.Numero == numero && n.Cas == "jeu").OrderBy(n => n.Pas).First();
    }

    /// <summary>Les sept règles du lot (R119 à R125), dans l'ordre ; une situation en allume de plus par « regles_allumees ».</summary>
    private sealed record Regles(bool R119 = false, bool R120 = false, bool R121 = false, bool R122 = false, bool R123 = false,
        bool R124 = false, bool R125 = false, bool Lot1 = false)
    {
        public static Regles Tout => new(true, true, true, true, true, true, true, true);
    }

    private static Partie Jouer(string situation, Regles? r = null, string? racine = null)
    {
        r ??= new Regles();
        var donnees = new DonneesDuJeu(racine ?? Depot.Racine);
        var photos = new SortedDictionary<long, PhotoDeLInstant>();
        var notes = new List<DecisionNotee>();
        var moteur = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus, null, p => { photos[p.Pas] = p; return null!; })
        {
            AvecSortieCouverte = r.R119, AvecAngleDeSortie = r.R120, AvecCouvreurAuPoint = r.R121, AvecPartageDeLaLigne = r.R122,
            AvecProfondeurDeSortie = r.R123, AvecApprocheFreinee = r.R124, AvecResserrementDeLaLigne = r.R125,
            AvecFermetureDesLignes = r.Lot1,
        };
        moteur.NotesDuPorteur = notes.Add;
        EntreeDuMatch entree = CommandeSituation.Entree(donnees, moteur, donnees.LireSituation(situation), 1);
        return new Partie(entree, JournalDuMatch.Jouer(moteur, entree).Select(l => l.Ligne).ToList(), photos, notes, moteur);
    }

    private static JoueurDeTrame J(Trame t, string equipe, int numero) => (equipe == "A" ? t.JoueursA : t.JoueursB).Single(j => j.Numero == numero);

    private static string Motif(Trame t, string equipe, int numero) => J(t, equipe, numero).ChampsAjoutes[0].Valeur.EnJson().Trim('"');

    private static (double U, double V) UV(Trame t, string equipe, int numero)
    {
        PointCm p = J(t, equipe, numero).Position;
        return ((p.X + 5250) / 100.0, -p.Y / 100.0);
    }

    private static double Distance((double U, double V) a, (double U, double V) b) => Math.Sqrt((a.U - b.U) * (a.U - b.U) + (a.V - b.V) * (a.V - b.V));

    private static void Proche((double U, double V) attendu, (double U, double V) obtenu, string quoi) =>
        Assert.True(Math.Abs(attendu.U - obtenu.U) <= Tolerance && Math.Abs(attendu.V - obtenu.V) <= Tolerance,
            $"{quoi} : attendu ({attendu.U.ToString(Invariant)} ; {attendu.V.ToString(Invariant)}), obtenu ({obtenu.U.ToString(Invariant)} ; {obtenu.V.ToString(Invariant)}) (à 0,01 près).");

    /// <summary>Le joueur « numero » de A est en « (u ; v) », motif « motif », au pas « pas ».</summary>
    private static void Voit(Partie p, long pas, int numero, (double U, double V) place, string motif, string equipe = "A")
    {
        Trame t = p.Au(pas);
        Proche(place, UV(t, equipe, numero), $"{equipe}{numero} au pas {pas}");
        Assert.Equal(motif, Motif(t, equipe, numero));
    }

    /// <summary>Le premier pas depuis lequel le joueur ne bouge plus jusqu'à la fin (posé), ou −1.</summary>
    private static long PoseDepuis(Partie p, int numero, string equipe = "A")
    {
        Trame[] t = p.Trames;
        PointCm fin = J(t[^1], equipe, numero).Position;
        long pas = -1;
        for (int k = t.Length - 1; k >= 0 && J(t[k], equipe, numero).Position == fin; k--) pas = t[k].Pas;
        return pas;
    }

    /// <summary>Les pas (à partir de 1) où le joueur de A a le motif « cadrage ».</summary>
    private static long[] PasEnCadrage(Partie p, int numero) =>
        p.Trames.Where(t => t.Pas >= 1 && Motif(t, "A", numero) == DesignationDuDefenseur.Cadrage).Select(t => t.Pas).ToArray();

    /// <summary>Toutes les trames, joueur par joueur (position, motif, champs) : deux parties identiques au bit près.</summary>
    private static string[] Image(Partie p) =>
        p.Trames.Select(t => string.Join(" ", t.JoueursA.Concat(t.JoueursB).Select(j =>
            $"{j.Numero}:{j.Position.X},{j.Position.Y}:{string.Join(",", j.ChampsAjoutes.Select(c => c.Nom + "=" + c.Valeur.EnJson()))}"))
            + $" ballon {t.Ballon.Position.X},{t.Ballon.Position.Y}").ToArray();

    /// <summary>Une variante d'une scène du dépôt, écrite dans une copie des données sous le même nom (voir le lot 1).</summary>
    private static string Variante(string situation, Action<JsonObject> changer)
    {
        string racine = Depot.CopieDesDonnees();
        string chemin = Path.Combine(racine, "donnees", "situations", situation + ".json");
        JsonObject o = JsonNode.Parse(File.ReadAllText(chemin))!.AsObject();
        changer(o);
        File.WriteAllText(chemin, o.ToJsonString(new System.Text.Json.JsonSerializerOptions { WriteIndented = true }));
        return racine;
    }

    private static void Reglage(JsonObject o, string nom, double valeur)
    {
        if (o["reglages"] is not JsonObject r) o["reglages"] = r = new JsonObject();
        r[nom] = valeur;
    }

    private static void SansLaRegle(JsonObject o, string regle)
    {
        JsonArray a = o["regles_allumees"]!.AsArray();
        a.Remove(a.Single(x => (string)x! == regle));
    }

    private static JoueurVu Vu(PhotoDeLInstant photo, string equipe, int numero) => photo.Joueurs.Single(j => j.Equipe == equipe && j.Numero == numero);

    /// <summary>La Décision de la scène telle que la boucle la construit (ligne imposée comprise), règles données.</summary>
    private static DecisionDesJoueurs DecisionDe(Partie p, Regles r, int[] ligne, int meneur)
    {
        EtatDuMatch etat = MiseEnPlace.DepuisLeDepart(p.Entree);
        var impositions = ImpositionsDeLaSituation.Lire(p.Entree.Depart!, etat, p.Entree.Conditions.Terrain.LongueurCm);
        int Emplacement(int n) => etat.Joueurs.Single(j => j.Equipe == "A" && j.Numero == n).Emplacement!.Value;
        return new DecisionDesJoueurs(new LecteurDeReglages(p.Entree.ReglagesMoteur), 105.0, 68.0,
            new[] { new EquipeDeDecision("A", p.Entree.Equipes.A.Tactique), new EquipeDeDecision("B", p.Entree.Equipes.B.Tactique) },
            impositions.Postes.Select(x => new PosteImpose(x.Equipe, x.Numero, x.X, x.Y)).ToArray(),
            impositions.SansDecision(etat), new[] { new LigneImposee("A", ligne.Select(Emplacement).ToArray(), Emplacement(meneur)) },
            impositions.AGesteImpose(etat))
        {
            AvecSortieCouverte = r.R119, AvecAngleDeSortie = r.R120, AvecCouvreurAuPoint = r.R121, AvecPartageDeLaLigne = r.R122,
            AvecProfondeurDeSortie = r.R123, AvecApprocheFreinee = r.R124, AvecResserrementDeLaLigne = r.R125,
            AvecOmbreDeCouverture = r.Lot1, AvecRepartitionDesLignes = r.Lot1, AvecLignesDejaFermees = r.Lot1,
        };
    }

    private static Deplacement Decide(DecisionDesJoueurs d, PhotoDeLInstant photo, int numero) =>
        d.Decider(photo, Vu(photo, "A", numero), Hasard.Flux(1, "decision")).Deplacement;

    private static readonly int[] Ligne2345 = { 2, 3, 4, 5 };
    private static readonly Regles R78 = new(R119: true, R121: true, R125: true);

    // ================================================================== interrupteurs, données, journal

    [Fact(DisplayName = "Lot 2 du cycle 2.6, interrupteurs (hors du fichier de réglages) : les sept règles R119 à R125 sont éteintes par défaut dans le jeu ; AvecSortirOuTenir (l'option --avec-sortir-ou-tenir) les allume toutes et n'allume pas le lot 1 ; une situation les allume par « regles_allumees » (sortie_couverte, angle_de_sortie, couvreur_au_point, partage_de_la_ligne, profondeur_de_sortie, approche_freinee, resserrement_de_la_ligne), mêmes noms dans Données et dans le moteur")]
    public void Interrupteurs_EteintsParDefaut()
    {
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        bool[] Sept() => new[] { m.AvecSortieCouverte, m.AvecAngleDeSortie, m.AvecCouvreurAuPoint, m.AvecPartageDeLaLigne,
            m.AvecProfondeurDeSortie, m.AvecApprocheFreinee, m.AvecResserrementDeLaLigne };
        Assert.All(Sept(), Assert.False);
        Assert.False(m.AvecSortirOuTenir);
        m.AvecSortirOuTenir = true;
        Assert.All(Sept(), Assert.True);
        Assert.False(m.AvecFermetureDesLignes);
        m.AvecSortirOuTenir = false;
        Assert.All(Sept(), Assert.False);
        string[] noms = { "sortie_couverte", "angle_de_sortie", "couvreur_au_point", "partage_de_la_ligne", "profondeur_de_sortie",
            "approche_freinee", "resserrement_de_la_ligne" };
        Assert.Equal(noms, new[] { MoteurAgents.RegleSortieCouverte, MoteurAgents.RegleAngleDeSortie, MoteurAgents.RegleCouvreurAuPoint,
            MoteurAgents.ReglePartageDeLaLigne, MoteurAgents.RegleProfondeurDeSortie, MoteurAgents.RegleApprocheFreinee,
            MoteurAgents.RegleResserrementDeLaLigne });
        Assert.Equal(LectureDesSituations.ReglesQuOnPeutAllumer, MoteurAgents.ReglesQuOnPeutAllumer);
        foreach (string n in noms)
        {
            Assert.Contains(n, MoteurAgents.ReglesQuOnPeutAllumer);
            Assert.DoesNotContain(n, MoteurAgents.ReglesQuOnPeutEteindre);
        }
    }

    [Fact(DisplayName = "Lot 2, réglages : les sept valeurs sont lues dans agents.json, sans source (sortie.profondeur_ligne 5 m, sortie.angle_max 45°, sortie.angle_interieur 20°, sortie.demi_largeur_axe 9,16 m, approche.distance 6 m, approche.allure_min 0,3, ligne.intervalle_max 10 m) ; 0 est accepté (angles, profondeur, distance) ; une valeur hors bornes est refusée au chargement, avec son nom")]
    public void Reglages()
    {
        var r = new ReglagesDeLaSortie(new LecteurDeReglages(Jouer("s71").Entree.ReglagesMoteur));
        Assert.Equal((5.0, 45.0, 20.0, 9.16, 6.0, 0.3, 10.0),
            (r.ProfondeurLigne, r.AngleMax, r.AngleInterieur, r.DemiLargeurAxe, r.ApprocheDistance, r.AllureMin, r.IntervalleMax));
        Assert.Equal(7, ReglagesDeLaSortie.Lus.Count);
        Assert.Subset(NomsDesReglages.Tous.ToHashSet(), ReglagesDeLaSortie.Lus.ToHashSet());

        static ReglagesDuMoteur Avec(string nom, double valeur)
        {
            var v = new Dictionary<string, double>
            {
                ["sortie.profondeur_ligne"] = 5.0, ["sortie.angle_max"] = 45.0, ["sortie.angle_interieur"] = 20.0,
                ["sortie.demi_largeur_axe"] = 9.16, ["approche.distance"] = 6.0, ["approche.allure_min"] = 0.3, ["ligne.intervalle_max"] = 10.0,
            };
            v[nom] = valeur;
            return new ReglagesDuMoteur(v.Select(x => KeyValuePair.Create(x.Key, x.Value)));
        }
        foreach (string nom in new[] { "sortie.profondeur_ligne", "sortie.angle_max", "sortie.angle_interieur", "approche.distance" })
            _ = new ReglagesDeLaSortie(new LecteurDeReglages(Avec(nom, 0.0)));
        foreach ((string nom, double mauvais) in new[] { ("sortie.profondeur_ligne", -1.0), ("sortie.angle_max", 91.0), ("sortie.angle_max", -1.0),
                     ("sortie.angle_interieur", 95.0), ("sortie.demi_largeur_axe", -0.5), ("approche.distance", -1.0),
                     ("approche.allure_min", 1.2), ("approche.allure_min", -0.1), ("ligne.intervalle_max", 0.0) })
            Assert.Contains(nom, Assert.ThrowsAny<Exception>(() => new ReglagesDeLaSortie(new LecteurDeReglages(Avec(nom, mauvais)))).Message);
    }

    [Fact(DisplayName = "Lot 2, journal : le motif « resserrement » n'apparaît qu'avec R125 (S78 : A2 et A5 ; S78 « sans-regle » : jamais) ; aucun champ nouveau dans les trames (le lot n'ajoute qu'un motif)")]
    public void Journal()
    {
        Partie avec = Jouer("s78"), sans = Jouer("s78-sans-regle");
        Assert.Equal(("resserrement", "resserrement"), (Motif(avec.Au(1), "A", 2), Motif(avec.Au(1), "A", 5)));
        Assert.DoesNotContain(sans.Trames, t => t.JoueursA.Concat(t.JoueursB).Any(j => j.ChampsAjoutes[0].Valeur.EnJson().Trim('"') == "resserrement"));
        string[] champs(Partie p) => p.Trames.SelectMany(t => t.JoueursA.Concat(t.JoueursB)).SelectMany(j => j.ChampsAjoutes.Select(c => c.Nom)).Distinct().OrderBy(x => x).ToArray();
        Assert.Equal(champs(sans), champs(avec));
    }

    // ================================================================== (1) le lot éteint : les empreintes d'avant

    /// <summary>Les matchs de la graine, joués une fois : lot 1 et lot 2 allumés (partagés par (1), (6), (9) et le bloc de la commande).</summary>
    private static readonly ConcurrentDictionary<long, Lazy<(string Empreinte, CompteursDeSortirOuTenir Compteurs)>> ToutAllume = new();

    private static (string Empreinte, CompteursDeSortirOuTenir Compteurs) MatchToutAllume(long graine) => ToutAllume.GetOrAdd(graine, g => new(() =>
    {
        EntreeDuMatch entree = PreparationDuMatch.Preparer(Depot.Racine, "agents", "base").Entree(g, false);
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus) { AvecFermetureDesLignes = true, AvecSortirOuTenir = true };
        return (((Fin)JournalDuMatch.Jouer(m, entree).Last().Ligne).Empreinte, m.CompteursDeSortirOuTenir!);
    })).Value;

    [Theory(DisplayName = "Lot 2, test (1) : tout éteint (le jeu), les graines 42 et 18 gardent l'empreinte d'avant (6adb.4c65.52ef, 6902.564c.223a) ; lot 1 seul allumé aussi (abde.a9d4.c182, fdfb.dd82.ccba) ; lot 2 éteint, rien des règles n'est compté (écartés, angles, resserrement) ; lots 1 et 2 allumés : une autre empreinte (relevée, jamais visée)")]
    [InlineData(42L, "6adb.4c65.52ef", "abde.a9d4.c182")]
    [InlineData(18L, "6902.564c.223a", "fdfb.dd82.ccba")]
    public void Test1_LotEteint_Matchs(long graine, string eteint, string lot1)
    {
        EntreeDuMatch entree = PreparationDuMatch.Preparer(Depot.Racine, "agents", "base").Entree(graine, false);
        foreach ((bool avecLot1, string attendue) in new[] { (false, eteint), (true, lot1) })
        {
            var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus) { AvecFermetureDesLignes = avecLot1 };
            Assert.Equal(attendue, ((Fin)JournalDuMatch.Jouer(m, entree).Last().Ligne).Empreinte);
            CompteursDeSortirOuTenir c = m.CompteursDeSortirOuTenir!;
            Assert.False(c.UneRegleAllumee);
            Assert.Equal(0L, c.EcartesFauteDeCouverture + c.EcartesParLaProfondeur + c.PasSurUnePasse + c.PasTourneVersLInterieur
                + c.ResserrementCentraux + c.ResserrementLateraux);
        }
        (string tout, CompteursDeSortirOuTenir k) = MatchToutAllume(graine);
        Assert.NotEqual(lot1, tout);
        Assert.True(k.UneRegleAllumee && k.EcartesParLaProfondeur > 0 && k.EcartesFauteDeCouverture > 0);
    }

    [Fact(DisplayName = "Lot 2, commande match : le bloc « Sortir ou tenir » donne ses compteurs (a) à (j), signaux et non cibles (graine 42, lots allumés)")]
    public void BlocDeLaCommande()
    {
        IReadOnlyList<string> lignes = CommandeMatch.LignesDeSortirOuTenir(MatchToutAllume(42).Compteurs);
        Assert.Contains("Sortir ou tenir", lignes[0]);
        foreach (string lettre in new[] { "(a)", "(b)", "(c)", "(d)", "(e)", "(f)", "(g)", "(h)", "(i)", "(j)" })
            Assert.Contains(lignes, l => l.TrimStart().StartsWith(lettre, StringComparison.Ordinal));
        Assert.Empty(CommandeMatch.LignesDeSortirOuTenir(null));
    }

    // ================================================================== (2) les scènes

    [Fact(DisplayName = "Lot 2, S71 « le central tient la ligne faute de couverture » (R119) : A3 sort au pas 1 et cadre en (33 ; 0), posé depuis le pas 23 ; A4 le couvre en (28 ; 0), posé depuis le pas 20 ; A6 ne sort pas ; « seul » (sans A4) : A3 jamais en cadrage, il couvre en (28 ; 3), posé depuis le pas 14, A6 sort et cadre en (33 ; 0), posé depuis le pas 25 ; « seul-sans-regle » : A3 sort, A2 couvre en (28 ; 13), un trou de 33 m")]
    public void S71()
    {
        Partie p = Jouer("s71");
        Assert.Equal(DesignationDuDefenseur.Cadrage, Motif(p.Au(1), "A", 3));
        Voit(p, 30, 3, (33.0, 0.0), "cadrage");
        Voit(p, 30, 4, (28.0, 0.0), "couverture");
        Assert.Equal((23L, 20L), (PoseDepuis(p, 3), PoseDepuis(p, 4)));
        Assert.Empty(PasEnCadrage(p, 6));

        Partie seul = Jouer("s71-seul");
        Assert.Empty(PasEnCadrage(seul, 3));
        Assert.All(seul.Trames, t => Assert.Equal(28.0, UV(t, "A", 3).U, 2));
        Voit(seul, 30, 3, (28.0, 3.0), "couverture");
        Voit(seul, 30, 6, (33.0, 0.0), "cadrage");
        Assert.Equal((14L, 25L), (PoseDepuis(seul, 3), PoseDepuis(seul, 6)));

        Partie sans = Jouer("s71-seul-sans-regle");
        Voit(sans, 30, 3, (33.0, 0.0), "cadrage");
        Voit(sans, 30, 2, (28.0, 13.0), "couverture");
        Assert.Equal(33.0, UV(sans.Au(30), "A", 2).V - UV(sans.Au(30), "A", 5).V, 2);
    }

    [Fact(DisplayName = "Lot 2, S71 note : R123 allumée aussi, la sortie de A3 (5,00 m, à la borne) passe : mêmes trames que S71")]
    public void S71_ProfondeurALaBorne()
    {
        string racine = Variante("s71", o => o["regles_allumees"]!.AsArray().Add("profondeur_de_sortie"));
        Assert.Equal(Image(Jouer("s71")), Image(Jouer("s71", racine: racine)));
    }

    [Fact(DisplayName = "Lot 2, S72 « l'angle choisit le sortant » (R120) : A6 sort et se pose en (53,19 ; 0,85) depuis le pas 17, sur le trait ballon – B10 (à 1 cm), A7 couvre en (50 ; 0,10) ; « sans-regle » : A7 sort en (53 ; 0), posé depuis le pas 18 ; « deux-menaces » (lot 1) : A8 ferme B11 en (44,18 ; −7,21), motif « ombre »")]
    public void S72()
    {
        Partie p = Jouer("s72");
        Voit(p, 30, 6, (53.19, 0.85), "cadrage");
        Voit(p, 30, 7, (50.0, 0.10), "couverture");
        Assert.Equal((17L, 16L), (PoseDepuis(p, 6), PoseDepuis(p, 7)));
        (double u, double v) = UV(p.Au(30), "A", 6);
        double l = Math.Sqrt(17.0 * 17.0 + 8.0 * 8.0);
        Assert.True(Math.Abs((u - 55.0) * 8.0 / l + v * 17.0 / l) < 0.01);

        Partie sans = Jouer("s72-sans-regle");
        Voit(sans, 30, 7, (53.0, 0.0), "cadrage");
        Voit(sans, 30, 6, (50.0, 0.10), "couverture");
        Assert.Equal(18L, PoseDepuis(sans, 7));

        Partie dm = Jouer("s72-deux-menaces");
        Voit(dm, 30, 6, (53.19, 0.85), "cadrage");
        Voit(dm, 30, 8, (44.18, -7.21), "ombre");
        Assert.Equal(17L, PoseDepuis(dm, 8));
    }

    [Fact(DisplayName = "Lot 2, S72 « appel » (l'autre joueur bouge) : A6 cadre à tous les pas ; jusqu'au pas 8, sa cible est à 2 m du porteur et tournée vers B10 ; au pas 9 (photo du pas 8), la ligne vers B10 sort de l'angle : il vise (53 ; 0), un saut de 1,53 m ; posé en (53 ; 0) depuis le pas 20")]
    public void S72_Appel()
    {
        Partie p = Jouer("s72-appel");
        Assert.All(p.Trames.Where(t => t.Pas >= 1), t => Assert.Equal("cadrage", Motif(t, "A", 6)));
        DecisionDesJoueurs d = DecisionDe(p, new Regles(R120: true), new[] { 4 }, 4);
        Deplacement avant = Decide(d, p.Photos[7], 6), apres = Decide(d, p.Photos[8], 6);
        (double U, double V) ca = (avant.CibleX + 52.5, -avant.CibleY), cb = (apres.CibleX + 52.5, -apres.CibleY);
        Assert.Equal(2.0, Distance(ca, UV(p.Au(7), "B", 6)), 2);
        Assert.True(ca.V > 0.1, $"cible du pas 8 : v = {ca.V}");
        Proche((53.0, 0.0), cb, "cible de A6 au pas 9");
        Assert.Equal(1.53, Distance(ca, cb), 2);
        Voit(p, 40, 6, (53.0, 0.0), "cadrage");
        Assert.Equal(20L, PoseDepuis(p, 6));
    }

    [Fact(DisplayName = "Lot 2, S72 « cote » (rotation vers l'intérieur, « dribble » de B6 à 0) : A6 se pose en (53,37 ; 13,85), 0,69 m plus près de l'axe que (53,07 ; 14,47), depuis le pas 16 ; libéré, B6 conduit vers la touche (graine 1) ; « cote-sans-regle » : A6 en (53,07 ; 14,47), B6 conduit vers l'axe (graine 1 ; choix « selon la graine » pour le programme)")]
    public void S72_Cote()
    {
        Partie p = Jouer("s72-cote");
        Voit(p, 20, 6, (53.37, 13.85), "cadrage");
        // Posé depuis le pas 16 (jusqu'au départ de B6) : la même place du pas 16 au pas 20, pas encore au pas 15.
        Assert.All(new[] { 16L, 17L, 18L, 19L }, k => Assert.Equal(J(p.Au(20), "A", 6).Position, J(p.Au(k), "A", 6).Position));
        Assert.NotEqual(J(p.Au(20), "A", 6).Position, J(p.Au(15), "A", 6).Position);
        DecisionNotee d = p.PremiereDecision("B", 6);
        Assert.Equal(22L, d.Pas);
        Assert.StartsWith("conduite", d.Choix);
        Assert.True(UV(p.Au(40), "B", 6).V > 15.0, $"B6 finit en v = {UV(p.Au(40), "B", 6).V}");

        Partie sans = Jouer("s72-cote-sans-regle");
        Voit(sans, 20, 6, (53.07, 14.47), "cadrage");
        Assert.Equal(0.69, Distance(UV(p.Au(20), "A", 6), UV(sans.Au(20), "A", 6)), 2);
        // Éteinte : pour le programme, temporiser et conduire de côté sont à 0,0005 l'un de l'autre, sous le bruit (« selon la
        // graine ») ; avec la graine 1, B6 conduit vers l'axe, puis élimine A6 en dribble en route (ligne « duel » au pas 27).
        DecisionNotee e = sans.PremiereDecision("B", 6);
        Assert.Equal(22L, e.Pas);
        Assert.StartsWith("conduite", e.Choix);
        Assert.True(UV(sans.Au(40), "B", 6).V < 15.0, $"B6 finit en v = {UV(sans.Au(40), "B", 6).V}");
    }

    [Fact(DisplayName = "Lot 2, S73 « qui couvre le milieu qui sort » (R121) : A7 cadre en (43,05 ; 9,57) ; A6 couvre en (39,14 ; 8,70), sur le segment K – but, posé depuis le pas 21 ; A8 ne bouge pas ; « sans-regle » : A8 couvre en (40 ; 16), à côté de A7 ; « conduite » : A6 couvre à tous les pas, aucun changement de couvreur (compteur (d)), posé en (39,52 ; 17,56) depuis le pas 53")]
    public void S73()
    {
        Partie p = Jouer("s73");
        Voit(p, 30, 7, (43.05, 9.57), "cadrage");
        Voit(p, 30, 6, (39.14, 8.70), "couverture");
        Voit(p, 30, 8, (40.0, 20.0), "placement");
        Assert.Equal(21L, PoseDepuis(p, 6));
        // Sur le segment K – G (G = (0 ; 0)) : le produit vectoriel, normé par |K|.
        Assert.True(Math.Abs(39.14 * 9.57 - 8.70 * 43.05) / Math.Sqrt(43.05 * 43.05 + 9.57 * 9.57) < 0.02);

        Partie sans = Jouer("s73-sans-regle");
        Voit(sans, 30, 8, (40.0, 16.0), "couverture");
        Voit(sans, 30, 6, (34.0, 5.0), "placement");

        Partie cd = Jouer("s73-conduite");
        Assert.All(cd.Trames.Where(t => t.Pas >= 1), t => Assert.Equal("couverture", Motif(t, "A", 6)));
        Assert.Equal(0L, cd.Moteur.CompteursDeSortirOuTenir!.ChangementsDeCouvreur);
        Voit(cd, 60, 6, (39.52, 17.56), "couverture");
        Voit(cd, 60, 7, (43.17, 19.19), "cadrage");
        Assert.Equal(53L, PoseDepuis(cd, 6));
    }

    [Fact(DisplayName = "Lot 2, S74 « personne en double dans la ligne » (R122) : personne ne cadre ; A3 prend B9 en (30 ; 1,6), posé depuis le pas 12 ; A4 prend B10 en (30 ; −8,02), posé depuis le pas 15 ; A2 et A5 restent à leur place ; compteur (e) à 0 ; « sans-regle » : A4 aussi sur B9, en (30 ; −1,8), compteur (e) au-dessus de 0 ; « appel » : A4 garde B10 dès le pas 15, A3 suit B9 et s'arrête avec lui en (30 ; 7,24), au pas 51 ; « appel-sans-regle » : A4 n'est posé sur B10 qu'au pas 41")]
    public void S74()
    {
        Partie p = Jouer("s74");
        foreach (int n in Ligne2345) Assert.Empty(PasEnCadrage(p, n));
        Voit(p, 30, 3, (30.0, 1.6), "marquage");
        Voit(p, 30, 4, (30.0, -8.02), "marquage");
        Voit(p, 30, 2, (30.0, 20.0), "placement");
        Voit(p, 30, 5, (30.0, -22.0), "placement");
        Assert.Equal((12L, 15L), (PoseDepuis(p, 3), PoseDepuis(p, 4)));
        Assert.Equal(0L, p.Moteur.CompteursDeSortirOuTenir!.PasAvecUnDoublon);

        Partie sans = Jouer("s74-sans-regle");
        Voit(sans, 30, 4, (30.0, -1.8), "marquage");
        Assert.Equal(13L, PoseDepuis(sans, 4));
        Assert.True(sans.Moteur.CompteursDeSortirOuTenir!.PasAvecUnDoublon > 0);

        Partie app = Jouer("s74-appel");
        Assert.All(app.Trames.Where(t => t.Pas >= 15), t => Proche((30.0, -8.02), UV(t, "A", 4), $"A4 au pas {t.Pas}"));
        Voit(app, 60, 3, (30.0, 7.24), "marquage");
        // Sur sa cible (qui suit B9) dès le pas 31 pour le programme ; immobile quand B9 s'arrête, au pas 51.
        Assert.Equal(51L, PoseDepuis(app, 3));
        Assert.Equal(0L, app.Moteur.CompteursDeSortirOuTenir!.PasAvecUnDoublon);

        Partie app0 = Jouer("s74-appel-sans-regle");
        Voit(app0, 60, 4, (30.0, -8.02), "marquage");
        Assert.Equal(41L, PoseDepuis(app0, 4));
    }

    [Fact(DisplayName = "Lot 2, S75 « l'avant-centre décroche » (lots 1 et 2) : tout allumé, A3 tient en (28 ; 5), A6 cadre en (34 ; 1,89) depuis le pas 28, A7 couvre en (30,01 ; 1,67) depuis le pas 34, A2 garde B10 en (28 ; 14,59) ; au pas 42, B9 passe au sol à B10 ; « sans-profondeur » : A3 sort, A4 couvre en (28 ; 1,67), A6 ferme B10 en (33,87 ; 9,12), A2 et A5 resserrés à 11,67 et −8,33 ; B9 ne joue pas B10 ; « lot-1-seul » : A3 sort, A6 couvre en (31,62 ; 7,35), B9 passe à B10")]
    public void S75()
    {
        Partie tout = Jouer("s75");
        Assert.Empty(PasEnCadrage(tout, 3));
        Voit(tout, 40, 3, (28.0, 5.0), "placement");
        Voit(tout, 40, 6, (34.0, 1.89), "cadrage");
        Voit(tout, 40, 7, (30.01, 1.67), "couverture");
        Voit(tout, 40, 2, (28.0, 14.59), "marquage");
        Assert.All(new[] { 2, 3, 4, 5 }, n => Assert.Equal(28.0, UV(tout.Au(40), "A", n).U, 2));
        DecisionNotee d = tout.PremiereDecision("B", 9);
        Assert.Equal((42L, "passe_sol", (int?)10), (d.Pas, d.Choix, d.CibleDuChoix));

        Partie sp = Jouer("s75-sans-profondeur");
        Voit(sp, 40, 3, (34.0, 1.89), "cadrage");
        Voit(sp, 40, 4, (28.0, 1.67), "couverture");
        Voit(sp, 40, 6, (33.87, 9.12), "ombre");
        Voit(sp, 40, 2, (28.0, 11.67), "resserrement");
        Voit(sp, 40, 5, (28.0, -8.33), "resserrement");
        DecisionNotee e = sp.PremiereDecision("B", 9);
        Assert.Equal(1.0, e.Options.Single(o => o.Option == "passe_sol" && o.Cible == 10).Fermeture);
        Assert.False(e.CibleDuChoix == 10, $"sans-profondeur : {e.Choix} vers B{e.CibleDuChoix}");

        Partie l1 = Jouer("s75-lot-1-seul");
        Voit(l1, 40, 3, (34.0, 1.89), "cadrage");
        Voit(l1, 40, 6, (31.62, 7.35), "couverture");
        Assert.Equal(("passe_sol", (int?)10), (l1.PremiereDecision("B", 9).Choix, l1.PremiereDecision("B", 9).CibleDuChoix));
    }

    [Fact(DisplayName = "Lot 2, S76 « trop tôt, ou tenu » (R123 avec R119) : la ligne reste à u = 28 toute la scène, A3 et A4 ne cadrent jamais ; A6 sort par-derrière et se pose en (35,01 ; 2,84) depuis le pas 26 ; A4 couvre en (28 ; −0,5) ; « sans-regle » (R123 éteinte) : A3 sort au pas 1, A4 couvre ; « effort-5 » : A3 sort aussi (7,01 ≤ 7,5), mêmes trames que « sans-regle »")]
    public void S76()
    {
        Partie p = Jouer("s76");
        Assert.All(p.Trames, t => Assert.All(Ligne2345, n => Assert.Equal(28.0, UV(t, "A", n).U, 2)));
        Assert.Empty(PasEnCadrage(p, 3));
        Assert.Empty(PasEnCadrage(p, 4));
        Voit(p, 40, 6, (35.01, 2.84), "cadrage");
        Voit(p, 40, 4, (28.0, -0.5), "couverture");
        Assert.Equal(26L, PoseDepuis(p, 6));

        Partie sans = Jouer("s76-sans-regle");
        Assert.Equal(("cadrage", "couverture"), (Motif(sans.Au(1), "A", 3), Motif(sans.Au(1), "A", 4)));
        Partie e5 = Jouer("s76-effort-5");
        Assert.Equal("cadrage", Motif(e5.Au(1), "A", 3));
        Assert.Equal(Image(sans), Image(e5));
    }

    [Fact(DisplayName = "Lot 2, S76 « il-avance » (sans A6, l'autre joueur bouge) : personne de la ligne ne cadre avant le pas 26 ; au pas 26, quand le porteur vient à elle, A3 sort (rencontre à 3,21 m devant la ligne) ; « il-avance-sans-regle » : A3 sort dès le pas 1")]
    public void S76_IlAvance()
    {
        Partie p = Jouer("s76-il-avance");
        foreach (int n in Ligne2345) Assert.DoesNotContain(PasEnCadrage(p, n), k => k < 26);
        Assert.Equal("cadrage", Motif(p.Au(26), "A", 3));
        Assert.Equal("cadrage", Motif(Jouer("s76-il-avance-sans-regle").Au(1), "A", 3));
    }

    [Fact(DisplayName = "Lot 2, S77 « cadrer sans se jeter » (R124) : posé au pas 29 avec la règle, 23 sans ; au premier pas à 4 m du porteur ou moins, A3 va à 3,05 m/s (pas 17) avec la règle, 5,31 m/s (pas 16) sans ; « il-fuit » (sans A6) : A3 cadre à tous les pas et ne décroche pas (distance au porteur jamais au-dessus de celle du pas 12, 3,28 m au pas 36) ; R124 ne le freine pas : mêmes trames que « il-fuit-sans-regle »")]
    public void S77()
    {
        Partie on = Jouer("s77"), off = Jouer("s77-sans-regle");
        Assert.Equal((29L, 23L), (PoseDepuis(on, 3), PoseDepuis(off, 3)));
        static (long Pas, double Vitesse) Approche(Partie p)
        {
            foreach ((long k, PhotoDeLInstant ph) in p.Photos)
            {
                JoueurVu a = Vu(ph, "A", 3), b = Vu(ph, "B", 8);
                if (Math.Sqrt((a.X - b.X) * (a.X - b.X) + (a.Y - b.Y) * (a.Y - b.Y)) <= 4.0) return (k, Math.Sqrt(a.Vx * a.Vx + a.Vy * a.Vy));
            }
            return (-1, double.NaN);
        }
        (long kOn, double vOn) = Approche(on);
        (long kOff, double vOff) = Approche(off);
        Assert.Equal((17L, 3.05), (kOn, Math.Round(vOn, 2)));
        Assert.Equal((16L, 5.31), (kOff, Math.Round(vOff, 2)));

        Partie fuit = Jouer("s77-il-fuit");
        Assert.All(fuit.Trames.Where(t => t.Pas >= 1), t => Assert.Equal("cadrage", Motif(t, "A", 3)));
        double d12 = Distance(UV(fuit.Au(12), "A", 3), UV(fuit.Au(12), "B", 8));
        Assert.All(fuit.Trames.Where(t => t.Pas >= 12 && t.Pas <= 36), t => Assert.True(Distance(UV(t, "A", 3), UV(t, "B", 8)) <= d12 + 1e-9));
        Assert.Equal(3.28, Distance(UV(fuit.Au(36), "A", 3), UV(fuit.Au(36), "B", 8)), 2);
        Assert.Equal(Image(Jouer("s77-il-fuit-sans-regle")), Image(fuit));
    }

    [Fact(DisplayName = "Lot 2, S78 « les latéraux se resserrent » (R125 avec R119 et R121) : A3 cadre en (33 ; 0), A4 couvre en (28 ; 0), A2 et A5 se posent en (28 ; 10) et (28 ; −10), motif « resserrement », depuis le pas 28 ; « sans-regle » : A2 et A5 restent à ±20 ; « ailier » : A2 ramené à (28 ; 10), l'ailier B7 à 11,18 m ; « ailier-sans-regle » : A2 sur B7, (28 ; 19,96)")]
    public void S78()
    {
        Partie p = Jouer("s78");
        Voit(p, 30, 3, (33.0, 0.0), "cadrage");
        Voit(p, 30, 4, (28.0, 0.0), "couverture");
        Voit(p, 30, 2, (28.0, 10.0), "resserrement");
        Voit(p, 30, 5, (28.0, -10.0), "resserrement");
        Assert.Equal((28L, 28L), (PoseDepuis(p, 2), PoseDepuis(p, 5)));

        Partie sans = Jouer("s78-sans-regle");
        Voit(sans, 30, 2, (28.0, 20.0), "placement");
        Voit(sans, 30, 5, (28.0, -20.0), "placement");

        Partie ail = Jouer("s78-ailier");
        Voit(ail, 30, 2, (28.0, 10.0), "resserrement");
        Voit(ail, 30, 3, (33.0, 0.0), "cadrage");
        Assert.Equal(11.18, Distance(UV(ail.Au(30), "A", 2), (30.0, 21.0)), 2);
        Voit(Jouer("s78-ailier-sans-regle"), 30, 2, (28.0, 19.96), "marquage");
    }

    [Fact(DisplayName = "Lot 2, S78 « cote » (le latéral couvre) : A3 cadre en (33,11 ; 11,35) depuis le pas 23 ; A2 couvre en (28 ; 10,05) depuis le pas 22 ; A4 glisse à (28 ; 0,05), A5 à (28 ; −9,95), motif « resserrement » ; « cote-sans-regle » : A2 couvre en (28 ; 11,5) et A4 reste à −6, un trou de 17,5 m")]
    public void S78_Cote()
    {
        Partie p = Jouer("s78-cote");
        Voit(p, 30, 3, (33.11, 11.35), "cadrage");
        Voit(p, 30, 2, (28.0, 10.05), "couverture");
        Voit(p, 30, 4, (28.0, 0.05), "resserrement");
        Voit(p, 30, 5, (28.0, -9.95), "resserrement");
        Assert.Equal((23L, 22L, 20L, 29L), (PoseDepuis(p, 3), PoseDepuis(p, 2), PoseDepuis(p, 4), PoseDepuis(p, 5)));

        Partie sans = Jouer("s78-cote-sans-regle");
        Voit(sans, 30, 2, (28.0, 11.5), "couverture");
        Voit(sans, 30, 4, (28.0, -6.0), "placement");
    }

    [Fact(DisplayName = "Lot 2, S78 « conduite » (l'autre joueur bouge) : ce que montrent le programme et le moteur (et non la spécification) : A3 cadre aux pas 1 à 5 et la ligne se resserre ; à la désignation du pas 6, A3 ne passe plus R119 et A6 prend la sortie par-derrière ; la ligne reprend ses places (28 ; ±20), (28 ; ±6), posée depuis le pas 17 ; A6 posé en (33,08 ; 9,45) depuis le pas 53")]
    public void S78_Conduite()
    {
        Partie p = Jouer("s78-conduite");
        Assert.Equal(new long[] { 1, 2, 3, 4, 5 }, PasEnCadrage(p, 3));
        Assert.Equal("resserrement", Motif(p.Au(1), "A", 2));
        Assert.Equal(Enumerable.Range(6, 55).Select(k => (long)k).ToArray(), PasEnCadrage(p, 6));
        Voit(p, 60, 2, (28.0, 20.0), "placement");
        Voit(p, 60, 3, (28.0, 6.0), "placement");
        Voit(p, 60, 4, (28.0, -6.0), "placement");
        Voit(p, 60, 5, (28.0, -20.0), "placement");
        Assert.All(Ligne2345, n => Assert.Equal(17L, PoseDepuis(p, n)));
        Voit(p, 60, 6, (33.08, 9.45), "cadrage");
        Assert.Equal(53L, PoseDepuis(p, 6));
    }

    // ================================================================== les précisions P1, P2 et P10 de la relecture technique

    [Fact(DisplayName = "Lot 2, précision P1 (R119 et R123 jouent aussi dans le test « un autre de rang 1 » du cas (e)) : dans S76, A3 et A4, écartés par la profondeur, ne font jamais jouer le cas (e) contre A6, désigné au rang 2 : aucun relais en 40 pas, et les seules désignations sont celles du pas 1 et des sept périodes (compteur (f) à 8)")]
    public void P1_UnEcarteNEstPasUnAutreDeRang1()
    {
        Partie p = Jouer("s76");
        Assert.Equal(0L, p.Moteur.CompteursDeLaDesignation!.RelaisDuCasE[0]);
        // Pas 1, puis une désignation de période tous les 5 pas (6, 11, … 36) : 8 désignations, chacune écarte A3 et A4.
        Assert.Equal(8L, p.Moteur.CompteursDeSortirOuTenir!.EcartesParLaProfondeur);
        Assert.Equal(Enumerable.Range(1, 40).Select(k => (long)k).ToArray(), PasEnCadrage(p, 6));
    }

    [Fact(DisplayName = "Lot 2, précision P2 (R119 et R123 quand R115 est éteinte : la mesure au départ arrêté, pour ces deux filtres seulement) : S76 avec le porteur en (35 ; 3), « acces_au_point_de_cadrage » éteinte ; R123 : la rencontre de A3 serait à 5,01 m devant la ligne, personne ne cadre ; sans R123 (R119 seule), A3 sort, couvert par A4 ; sans A4, R119 seule : personne ne peut le couvrir, A3 ne sort pas")]
    public void P2_FiltresQuandR115EstEteinte()
    {
        static void Scene(JsonObject o, bool sansA4 = false)
        {
            o["regles_eteintes"] = new JsonArray("acces_au_point_de_cadrage");
            JsonArray joueurs = o["joueurs"]!.AsArray();
            joueurs.Single(j => (string)j!["equipe"]! == "B" && (int)j["numero"]! == 8)!["position"] = new JsonArray(35.0, 3.0);
            if (!sansA4) return;
            joueurs.Remove(joueurs.Single(j => (string)j!["equipe"]! == "A" && (int)j["numero"]! == 4));
            o["lignes_defensives"]!["A"]!["membres"] = new JsonArray(2, 3, 5);
        }
        // R119 et R123 : A3 est le seul candidat de R75 (porteur à 7 m), et la profondeur l'écarte.
        Partie tenu = Jouer("s76", racine: Variante("s76", o => Scene(o)));
        foreach (int n in new[] { 2, 3, 4, 5, 6 }) Assert.Empty(PasEnCadrage(tenu, n));
        Assert.True(tenu.Moteur.CompteursDeSortirOuTenir!.EcartesParLaProfondeur > 0);
        // R119 seule : A3 sort au pas 1, couvert par A4.
        Partie sort = Jouer("s76", racine: Variante("s76", o => { Scene(o); SansLaRegle(o, "profondeur_de_sortie"); }));
        Assert.Equal("cadrage", Motif(sort.Au(1), "A", 3));
        Assert.Equal(0L, sort.Moteur.CompteursDeSortirOuTenir!.EcartesParLaProfondeur);
        // R119 seule, sans A4 : A2 et A5 sont trop loin pour couvrir à temps, A3 tient.
        Partie seul = Jouer("s76", racine: Variante("s76", o => { Scene(o, sansA4: true); SansLaRegle(o, "profondeur_de_sortie"); }));
        foreach (int n in new[] { 2, 3, 5, 6 }) Assert.Empty(PasEnCadrage(seul, n));
        Assert.True(seul.Moteur.CompteursDeSortirOuTenir!.EcartesFauteDeCouverture > 0);
    }

    [Fact(DisplayName = "Lot 2, précision P10 (R121 ne joue pas pendant un duel, R112 et R79 gardées) : S58 (centre, A4 envoyé au duel, A5 le couvre par R79 hors zone, « couverture » au pas 3) garde son empreinte, R121 allumée")]
    public void P10_PasDeCouvreurAuPointPendantUnDuel()
    {
        Partie sans = Jouer("s58"), avec = Jouer("s58", new Regles(R121: true));
        Assert.Equal("couverture", Motif(sans.Au(3), "A", 5));
        Assert.Equal("couverture", Motif(avec.Au(3), "A", 5));
        Assert.Equal(sans.Empreinte, avec.Empreinte);
        Assert.Equal(Image(sans), Image(avec));
    }

    // ================================================================== (3) à (11)

    [Theory(DisplayName = "Lot 2, test (3) : en zone de danger, rien ne change : S49, S50, S51 et S60 gardent leur empreinte, les sept règles allumées")]
    [InlineData("s49", "8abb.7bb0.b06c")]
    [InlineData("s50", "e1aa.37c7.34ee")]
    [InlineData("s51", "0e92.682c.94d4")]
    [InlineData("s60", "9ddb.673b.2016")]
    public void Test3_ZoneDeDanger(string situation, string empreinte)
    {
        Assert.Equal(empreinte, Jouer(situation).Empreinte);
        Assert.Equal(empreinte, Jouer(situation, new Regles(true, true, true, true, true, true, true)).Empreinte);
    }

    [Fact(DisplayName = "Lot 2, test (4) : sortie.angle_max = 0 et sortie.angle_interieur = 0, R120 allumée : mêmes trames que R120 éteinte (S72 et S72 « cote »)")]
    public void Test4_AnglesNuls()
    {
        foreach (string s in new[] { "s72", "s72-cote" })
        {
            Partie nuls = Jouer(s, racine: Variante(s, o => { Reglage(o, "sortie.angle_max", 0.0); Reglage(o, "sortie.angle_interieur", 0.0); }));
            Partie eteinte = Jouer(s, racine: Variante(s, o => o.Remove("regles_allumees")));
            Assert.Equal(Image(eteinte), Image(nuls));
        }
    }

    [Fact(DisplayName = "Lot 2, test (5), R119 : aucun membre de la ligne n'est désigné hors zone sans couverture : S71 « seul » (A3, que personne ne couvre, ne cadre jamais) ; S71 : A3 sort, couvert")]
    public void Test5_SansCouverture()
    {
        Assert.Empty(PasEnCadrage(Jouer("s71-seul"), 3));
        Partie seulSansRegle = Jouer("s71-seul-sans-regle");
        Assert.NotEmpty(PasEnCadrage(seulSansRegle, 3));
        Assert.Equal(0L, seulSansRegle.Moteur.CompteursDeSortirOuTenir!.EcartesFauteDeCouverture);
        Assert.True(Jouer("s71-seul").Moteur.CompteursDeSortirOuTenir!.EcartesFauteDeCouverture > 0);
    }

    [Theory(DisplayName = "Lot 2, test (6), R122, matchs des graines 42 et 18, lots allumés : le compteur (e) (deux membres de la ligne sur un même adversaire) reste à 0 ; test (9), R123 : la profondeur de chaque nouvelle sortie d'un membre de la ligne, hors zone (compteur (g)), ne dépasse jamais 5 m (effort_pressing au cran 3 partout)")]
    [InlineData(42L)]
    [InlineData(18L)]
    public void Tests6et9_Matchs(long graine)
    {
        CompteursDeSortirOuTenir c = MatchToutAllume(graine).Compteurs;
        Assert.Equal(0L, c.PasAvecUnDoublon);
        Assert.True(c.Profondeurs.Nombre > 0);
        Assert.True(c.Profondeurs.Plus <= 5.0 + 1e-9, $"profondeur la plus grande {c.Profondeurs.Plus}");
    }

    [Fact(DisplayName = "Lot 2, test (7) : aucune mémoire : sur la photo du pas 10 de S78 « conduite » et du pas 30 de S74 « appel », les cibles de la ligne sont les mêmes pour une Décision neuve et pour une Décision qui a d'abord décidé sur les photos d'avant")]
    public void Test7_AucuneMemoire()
    {
        foreach ((string s, Regles r, long pas) in new[] { ("s78-conduite", R78, 10L), ("s74-appel", new Regles(R122: true), 30L) })
        {
            Partie p = Jouer(s);
            DecisionDesJoueurs neuve = DecisionDe(p, r, Ligne2345, 2), usee = DecisionDe(p, r, Ligne2345, 2);
            for (long k = 1; k < pas; k++)
                foreach (int n in Ligne2345) Decide(usee, p.Photos[k], n);
            foreach (int n in Ligne2345)
            {
                Deplacement a = Decide(neuve, p.Photos[pas], n), b = Decide(usee, p.Photos[pas], n);
                Assert.Equal((a.CibleX, a.CibleY, a.Allure, a.Motif), (b.CibleX, b.CibleY, b.Allure, b.Motif));
            }
        }
    }

    [Fact(DisplayName = "Lot 2, test (8) : S78 jouée par l'autre équipe (B défend le but en u = 105, positions tournées d'un demi-tour) : B3 cadre, B4 couvre, B2 et B5 se resserrent, en miroir de S78")]
    public void Test8_Miroir()
    {
        string racine = Variante("s78", o =>
        {
            foreach (JsonObject j in o["joueurs"]!.AsArray().Select(x => x!.AsObject()))
            {
                j["equipe"] = (string)j["equipe"]! == "A" ? "B" : "A";
                foreach (string cle in new[] { "position", "poste" })
                    if (j[cle] is JsonArray a) j[cle] = new JsonArray(105.0 - (double)a[0]!, -(double)a[1]!);
            }
            o["possession"] = "A";
            o["ballon"]!["porteur"]!["equipe"] = "A";
            o["lignes_defensives"] = new JsonObject { ["B"] = new JsonObject { ["membres"] = new JsonArray(2, 3, 4, 5), ["meneur"] = 2 } };
            o["affichage"]!["pastille"]!["equipe"] = "B";
        });
        Partie p = Jouer("s78", racine: racine);
        Voit(p, 30, 3, (105.0 - 33.0, 0.0), "cadrage", "B");
        Voit(p, 30, 4, (105.0 - 28.0, 0.0), "couverture", "B");
        Voit(p, 30, 2, (105.0 - 28.0, -10.0), "resserrement", "B");
        Voit(p, 30, 5, (105.0 - 28.0, 10.0), "resserrement", "B");
        Assert.Equal(28L, PoseDepuis(p, 2, "B"));
    }

    [Fact(DisplayName = "Lot 2, test (9), R123 : sortie.profondeur_ligne très grand = R123 éteinte (S76, au bit près) ; dans S76 et « il-avance », aucun membre de la ligne ne cadre tant que sa sortie le mènerait à plus de 5 m de la ligne")]
    public void Test9_ProfondeurTresGrande()
    {
        Partie grand = Jouer("s76", racine: Variante("s76", o => Reglage(o, "sortie.profondeur_ligne", 1e9)));
        Partie eteinte = Jouer("s76", racine: Variante("s76", o => SansLaRegle(o, "profondeur_de_sortie")));
        Assert.Equal(Image(eteinte), Image(grand));
        Assert.True(Jouer("s76").Moteur.CompteursDeSortirOuTenir!.EcartesParLaProfondeur > 0);
    }

    [Fact(DisplayName = "Lot 2, test (10), R124 : approche.distance = 0 donne les trames de R124 éteinte (S77) ; l'allure de A3 ne descend jamais sous approche.allure_min (0,3) et descend sous 1 en approchant")]
    public void Test10_Approche()
    {
        Partie zero = Jouer("s77", racine: Variante("s77", o => Reglage(o, "approche.distance", 0.0)));
        Assert.Equal(Image(Jouer("s77-sans-regle")), Image(zero));
        Partie p = Jouer("s77");
        DecisionDesJoueurs d = DecisionDe(p, new Regles(R124: true), Ligne2345, 2);
        double[] allures = p.Photos.Where(x => x.Key < 30).Select(x => Decide(d, x.Value, 3)).Where(x => x.Motif == "cadrage").Select(x => x.Allure).ToArray();
        Assert.NotEmpty(allures);
        Assert.True(allures.Min() >= 0.3 - 1e-12, $"allure la plus basse {allures.Min()}");
        Assert.True(allures.Min() < 1.0);
    }

    [Fact(DisplayName = "Lot 2, test (11), R125 : ligne.intervalle_max très grand = R125 éteinte (S78) ; dans S78, S78 « cote », S78 « conduite » et S75 « sans-profondeur », à chaque pas où un membre de la ligne sort, aucun intervalle entre les cibles des autres membres au-delà de 10 m, et aucune cible n'est plus loin du point d'appui (le v du couvreur) qu'avec R125 éteinte")]
    public void Test11_Resserrement()
    {
        Partie grand = Jouer("s78", racine: Variante("s78", o => Reglage(o, "ligne.intervalle_max", 1e9)));
        Assert.Equal(Image(Jouer("s78-sans-regle")), Image(grand));

        foreach ((string s, Regles r) in new[] { ("s78", R78), ("s78-cote", R78), ("s78-conduite", R78),
                     ("s75-sans-profondeur", Regles.Tout with { R123 = false }) })
        {
            Partie p = Jouer(s);
            DecisionDesJoueurs on = DecisionDe(p, r, Ligne2345, 2), off = DecisionDe(p, r with { R125 = false }, Ligne2345, 2);
            int vus = 0;
            foreach ((long k, PhotoDeLInstant photo) in p.Photos.Where(x => x.Key < p.Trames[^1].Pas))
            {
                var cibles = Ligne2345.ToDictionary(n => n, n => Decide(on, photo, n));
                if (!cibles.Values.Any(x => x.Motif == "cadrage")) continue;
                vus++;
                double[] v = cibles.Values.Where(x => x.Motif != "cadrage").Select(x => -x.CibleY).OrderBy(x => x).ToArray();
                for (int i = 1; i < v.Length; i++) Assert.True(v[i] - v[i - 1] <= 10.0 + 1e-9, $"{s}, photo {k} : intervalle {v[i] - v[i - 1]}");
                if (cibles.Values.FirstOrDefault(x => x.Motif == "couverture") is not Deplacement c) continue;
                double appui = -c.CibleY;
                foreach (int n in Ligne2345.Where(n => cibles[n].Motif == "resserrement"))
                    Assert.True(Math.Abs(-cibles[n].CibleY - appui) <= Math.Abs(-Decide(off, photo, n).CibleY - appui) + 1e-9, $"{s}, photo {k}, A{n}");
            }
            Assert.True(vus > 0, s);
        }
    }
}
