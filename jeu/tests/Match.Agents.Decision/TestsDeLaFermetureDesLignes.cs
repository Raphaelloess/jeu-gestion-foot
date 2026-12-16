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
/// Cycle 2.6, lot 1 (R116 ombre de couverture, R117 partage des menaces, R118 pas de doublon ; spécification
/// specs/moteur-de-match/02-cycle-2-6-lot-1-fermeture-des-lignes.md, relecture technique du 2026-12-16 et décision de Raphaël
/// sur le point G). Les tests de sens (1) à (12) de la spécification : (1) lot éteint, les empreintes d'avant ; (2) S65 à S70
/// et leurs variantes ; (3) une menace hors-jeu n'est jamais fermée ; (4) ni une menace à g ≤ 0 ; (5) jamais deux joueurs sur
/// la même menace ; (6) ni le gardien, ni la ligne, ni le désigné, ni le couvreur en « ombre » ; (7) ballon mort : rien ;
/// (8) zone de danger à h = 1 : rien (S49, S50, S51, S60) ; (9) aucune mémoire ; (10) miroir ; (11) les quatre états des
/// interrupteurs ; (12) R118 dit une ligne fermée par un corps exactement quand le passeur y lit f = 1.
///
/// Les nombres attendus viennent du programme specs/moteur-de-match/calculs/fermeture_des_lignes.py (2026-12-16), jamais
/// relevés sur le moteur (S68 : scène reprise le 16, le programme ne donne plus aucun écart).
/// Positions : repère de A, qui défend le but en u = 0 ; dans le journal, x = u − 52,5 et y = −v.
/// </summary>
public class TestsDeLaFermetureDesLignes
{
    private const double Tolerance = 0.01;
    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    private sealed record Partie(EntreeDuMatch Entree, List<LigneDuJournal> Lignes, SortedDictionary<long, PhotoDeLInstant> Photos,
        List<DecisionNotee> Notes, MoteurAgents Moteur)
    {
        public Trame[] Trames => Lignes.OfType<Trame>().ToArray();
        public Trame Au(long pas) => Trames.Single(t => t.Pas == pas);
        public string Empreinte => ((Fin)Lignes[^1]).Empreinte;

        /// <summary>La première décision de jeu du porteur (après un « puis_libre » : celle qui tombe sur le rythme de R31).</summary>
        public DecisionNotee PremiereDecision(string equipe, int numero) =>
            Notes.Where(n => n.Equipe == equipe && n.Numero == numero && n.Cas == "jeu").OrderBy(n => n.Pas).First();
    }

    /// <summary>Les interrupteurs du moteur ; une situation peut en allumer de plus par sa clé « regles_allumees ».</summary>
    private sealed record Interrupteurs(bool Ombre = false, bool Repartition = false, bool DejaFermees = false);

    private static Partie Jouer(string situation, Interrupteurs? i = null, string? racine = null)
    {
        i ??= new Interrupteurs();
        var donnees = new DonneesDuJeu(racine ?? Depot.Racine);
        var photos = new SortedDictionary<long, PhotoDeLInstant>();
        var notes = new List<DecisionNotee>();
        var moteur = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus, null, p => { photos[p.Pas] = p; return null!; })
        {
            AvecOmbreDeCouverture = i.Ombre, AvecRepartitionDesLignes = i.Repartition, AvecLignesDejaFermees = i.DejaFermees,
        };
        moteur.NotesDuPorteur = notes.Add;
        EntreeDuMatch entree = CommandeSituation.Entree(donnees, moteur, donnees.LireSituation(situation), 1);
        return new Partie(entree, JournalDuMatch.Jouer(moteur, entree).Select(l => l.Ligne).ToList(), photos, notes, moteur);
    }

    private static JoueurDeTrame J(Trame t, string equipe, int numero) => (equipe == "A" ? t.JoueursA : t.JoueursB).Single(j => j.Numero == numero);

    private static string Motif(Trame t, string equipe, int numero) => J(t, equipe, numero).ChampsAjoutes[0].Valeur.EnJson().Trim('"');

    /// <summary>Le champ « ferme_la_ligne_de » de la trame (le numéro de l'adversaire), ou rien.</summary>
    private static int? Ferme(Trame t, string equipe, int numero) => Ferme(J(t, equipe, numero));

    private static int? Ferme(JoueurDeTrame j)
    {
        foreach (Champ c in j.ChampsAjoutes)
            if (c.Nom == EtatDuMatch.ChampLigneFermeeDe) return int.Parse(c.Valeur.EnJson(), Invariant);
        return null;
    }

    private static (double U, double V) UV(Trame t, string equipe, int numero)
    {
        PointCm p = J(t, equipe, numero).Position;
        return ((p.X + 5250) / 100.0, -p.Y / 100.0);
    }

    private static void Proche((double U, double V) attendu, (double U, double V) obtenu, string quoi) =>
        Assert.True(Math.Abs(attendu.U - obtenu.U) <= Tolerance && Math.Abs(attendu.V - obtenu.V) <= Tolerance,
            $"{quoi} : attendu ({attendu.U.ToString(Invariant)} ; {attendu.V.ToString(Invariant)}), obtenu ({obtenu.U.ToString(Invariant)} ; {obtenu.V.ToString(Invariant)}) (à 0,01 près).");

    /// <summary>Le joueur « numero » de « equipe » est en « (u ; v) », motif « motif », ligne fermée « ferme », au pas « pas ».</summary>
    private static void Voit(Partie p, long pas, string equipe, int numero, (double U, double V) place, string motif, int? ferme)
    {
        Trame t = p.Au(pas);
        Proche(place, UV(t, equipe, numero), $"{equipe}{numero} au pas {pas}");
        Assert.Equal((motif, ferme), (Motif(t, equipe, numero), Ferme(t, equipe, numero)));
    }

    /// <summary>Le premier pas depuis lequel le joueur ne bouge plus jusqu'à la fin (posé), ou −1.</summary>
    private static long PoseDepuis(Partie p, string equipe, int numero)
    {
        Trame[] t = p.Trames;
        PointCm fin = J(t[^1], equipe, numero).Position;
        long pas = -1;
        for (int k = t.Length - 1; k >= 0 && J(t[k], equipe, numero).Position == fin; k--) pas = t[k].Pas;
        return pas;
    }

    /// <summary>Toutes les trames, joueur par joueur (position, motif, champs) : deux parties identiques au bit près.</summary>
    private static string[] Image(Partie p) =>
        p.Trames.Select(t => string.Join(" ", t.JoueursA.Concat(t.JoueursB).Select(j =>
            $"{j.Numero}:{j.Position.X},{j.Position.Y}:{string.Join(",", j.ChampsAjoutes.Select(c => c.Nom + "=" + c.Valeur.EnJson()))}"))
            + $" ballon {t.Ballon.Position.X},{t.Ballon.Position.Y}").ToArray();

    private static int _numero;

    /// <summary>
    /// Une variante d'une scène du dépôt écrite dans une copie des données, sous le même nom : « changer » reçoit l'arbre JSON
    /// et le modifie. Deux copies d'une même scène (avec et sans « regles_allumees ») ont ainsi des empreintes comparables.
    /// </summary>
    private static string Variante(string situation, Action<JsonObject> changer)
    {
        string racine = Depot.CopieDesDonnees();
        string chemin = Path.Combine(racine, "donnees", "situations", situation + ".json");
        JsonObject o = JsonNode.Parse(File.ReadAllText(chemin))!.AsObject();
        changer(o);
        File.WriteAllText(chemin, o.ToJsonString(new System.Text.Json.JsonSerializerOptions { WriteIndented = true }));
        Interlocked.Increment(ref _numero);
        return racine;
    }

    private static JsonObject Joueur(JsonObject o, string equipe, int numero) =>
        o["joueurs"]!.AsArray().Select(j => j!.AsObject()).Single(j => (string)j["equipe"]! == equipe && (int)j["numero"]! == numero);

    private static void Placer(JsonObject o, string equipe, int numero, double u, double v) =>
        Joueur(o, equipe, numero)["position"] = new JsonArray(u, v);

    private static void Eteindre(JsonObject o) => o.Remove("regles_allumees");

    // ================================================================== (11) les interrupteurs

    [Fact(DisplayName = "Lot 1 du cycle 2.6, interrupteurs (hors du fichier de réglages) : les trois règles sont éteintes par défaut dans le jeu (point B) ; AvecFermetureDesLignes (l'option --avec-fermeture-des-lignes) les allume toutes ; une situation les allume par « regles_allumees » (ombre_de_couverture, repartition_des_lignes, lignes_deja_fermees)")]
    public void Interrupteurs_EteintsParDefaut()
    {
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Assert.False(m.AvecOmbreDeCouverture || m.AvecRepartitionDesLignes || m.AvecLignesDejaFermees || m.AvecFermetureDesLignes);
        m.AvecFermetureDesLignes = true;
        Assert.True(m.AvecOmbreDeCouverture && m.AvecRepartitionDesLignes && m.AvecLignesDejaFermees);
        m.AvecFermetureDesLignes = false;
        Assert.False(m.AvecOmbreDeCouverture || m.AvecRepartitionDesLignes || m.AvecLignesDejaFermees);
        Assert.Equal(("ombre_de_couverture", "repartition_des_lignes", "lignes_deja_fermees"),
            (MoteurAgents.RegleOmbreDeCouverture, MoteurAgents.RegleRepartitionDesLignes, MoteurAgents.RegleLignesDejaFermees));
        Assert.Equal(LectureDesSituations.ReglesQuOnPeutAllumer, MoteurAgents.ReglesQuOnPeutAllumer);
        foreach (string n in new[] { "ombre_de_couverture", "repartition_des_lignes", "lignes_deja_fermees" })
            Assert.DoesNotContain(n, MoteurAgents.ReglesQuOnPeutEteindre);
    }

    [Theory(DisplayName = "Lot 1, test (1) : tout éteint (le jeu), les graines 42 et 18 gardent l'empreinte d'avant le lot (6adb.4c65.52ef, 6902.564c.223a) ; lot allumé, une autre empreinte (relevée, jamais visée) ; rien n'est compté lot éteint")]
    [InlineData(42L, "6adb.4c65.52ef")]
    [InlineData(18L, "6902.564c.223a")]
    public void Test1_ToutEteint_Matchs(long graine, string avant)
    {
        EntreeDuMatch entree = PreparationDuMatch.Preparer(Depot.Racine, "agents", "base").Entree(graine, false);
        var eteint = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Assert.Equal(avant, ((Fin)JournalDuMatch.Jouer(eteint, entree).Last().Ligne).Empreinte);
        Assert.False(eteint.CompteursDeLaFermeture!.Ombre);
        Assert.Equal(0L, eteint.CompteursDeLaFermeture.EquipesPas + eteint.CompteursDeLaFermeture.JoueursPasOmbre);
        var allume = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus) { AvecFermetureDesLignes = true };
        Assert.NotEqual(avant, ((Fin)JournalDuMatch.Jouer(allume, entree).Last().Ligne).Empreinte);
        Assert.True(allume.CompteursDeLaFermeture!.Ombre && allume.CompteursDeLaFermeture.JoueursPasOmbre > 0);
    }

    [Fact(DisplayName = "Lot 1, test (11) : R117, R118, ou les deux, sans R116 : aucun effet (S66 « sans-regle », au bit près) ; R118 sans R117 : aucun effet (R116 seule = R116 et R118) ; R116 seule, c'est « chacun pour soi » (A7 et A8 sur la ligne vers B10, en (41,51 ; 2,84) et (40,91 ; 2,97)) ; R116 et R117 dans S66 : A8 sur B10, A7 sur B11")]
    public void Test11_QuatreEtats_S66()
    {
        string[] rien = Image(Jouer("s66-sans-regle"));
        Assert.Equal(rien, Image(Jouer("s66-sans-regle", new Interrupteurs(Repartition: true))));
        Assert.Equal(rien, Image(Jouer("s66-sans-regle", new Interrupteurs(DejaFermees: true))));
        Assert.Equal(rien, Image(Jouer("s66-sans-regle", new Interrupteurs(Repartition: true, DejaFermees: true))));

        Partie seule = Jouer("s66-sans-regle", new Interrupteurs(Ombre: true));
        Assert.Equal(Image(seule), Image(Jouer("s66-sans-regle", new Interrupteurs(Ombre: true, DejaFermees: true))));
        Voit(seule, 30, "A", 7, (41.51, 2.84), "ombre", 10);
        Voit(seule, 30, "A", 8, (40.91, 2.97), "ombre", 10);

        Partie deux = Jouer("s66-sans-regle", new Interrupteurs(Ombre: true, Repartition: true));
        Voit(deux, 30, "A", 8, (40.91, 2.97), "ombre", 10);
        Voit(deux, 30, "A", 7, (43.83, -7.45), "ombre", 11);
    }

    [Fact(DisplayName = "Lot 1, test (11) : dans S67 (lot éteint par la scène), R116 et R117 sans R118 donnent le doublon (A8 en (43,04 ; 0,40), sur la ligne vers B10 que A6 ferme déjà) ; les trois règles, A8 ferme B11 en (44,44 ; −8,45)")]
    public void Test11_QuatreEtats_S67()
    {
        Voit(Jouer("s67-sans-regle", new Interrupteurs(Ombre: true, Repartition: true)), 30, "A", 8, (43.04, 0.40), "ombre", 10);
        Voit(Jouer("s67-sans-regle", new Interrupteurs(Ombre: true, Repartition: true, DejaFermees: true)), 30, "A", 8, (44.44, -8.45), "ombre", 11);
    }

    // ================================================================== (2) les scènes

    [Fact(DisplayName = "Lot 1, S65 « ombre » (R116) : A8 vise (42,90 ; 5,69) dès le pas 1, sur le trait ballon – B10, motif « ombre », ferme_la_ligne_de 10 ; il y est posé depuis le pas 20 ; « sans-regle » : A8 reste en (44 ; 0), motif « placement », sans le champ")]
    public void S65()
    {
        Partie p = Jouer("s65");
        Assert.Equal(("ombre", (int?)10), (Motif(p.Au(1), "A", 8), Ferme(p.Au(1), "A", 8)));
        Voit(p, 30, "A", 8, (42.90, 5.69), "ombre", 10);
        Assert.Equal(20L, PoseDepuis(p, "A", 8));
        // Sur le trait : (B6 (55 ; 0), B10 (38 ; 8)) ; la distance du point au segment, à moins d'un centimètre.
        (double u, double v) = UV(p.Au(30), "A", 8);
        double l = Math.Sqrt(17.0 * 17.0 + 8.0 * 8.0);
        Assert.True(Math.Abs((u - 55.0) * 8.0 / l + v * 17.0 / l) < 0.01);

        Partie sans = Jouer("s65-sans-regle");
        // Pas 0 : la trame de départ, sans motif (personne n'a encore décidé).
        foreach (Trame t in sans.Trames.Where(t => t.Pas >= 1))
        {
            Proche((44.0, 0.0), UV(t, "A", 8), $"A8 au pas {t.Pas} (sans-regle)");
            Assert.Equal(("placement", (int?)null), (Motif(t, "A", 8), Ferme(t, "A", 8)));
        }
    }

    [Fact(DisplayName = "Lot 1, S65, curseur « serrage_marquage » de A8 (rôle défense) : au cran 1, A8 se pose en (45,99 ; 4,24), près de sa place ; au cran 5, en (39,81 ; 7,15), à 2 m de B10 ; toujours sur le trait")]
    public void S65_Serrage()
    {
        Voit(Jouer("s65-serrage-1"), 30, "A", 8, (45.99, 4.24), "ombre", 10);
        Partie cinq = Jouer("s65-serrage-5");
        Voit(cinq, 30, "A", 8, (39.81, 7.15), "ombre", 10);
        (double u, double v) = UV(cinq.Au(30), "A", 8);
        Assert.Equal(2.00, Math.Round(Math.Sqrt((u - 38.0) * (u - 38.0) + (v - 8.0) * (v - 8.0)), 2));
    }

    [Fact(DisplayName = "Lot 1, S65 « appel » (l'autre joueur bouge) : au pas 1 (B10 encore arrêté) et au pas 2 (B10 lancé à 5 m/s), A8 ferme la ligne vers B10 ; sa cible du pas 2 (38,52 ; 5,30) est 4,4 m plus près de son but que celle de S65 ; au pas 30, B10 est hors-jeu et A8, motif « placement », court vers sa place, en (37,97 ; 2,88)")]
    public void S65_Appel()
    {
        Partie p = Jouer("s65-appel");
        foreach (long pas in new[] { 1L, 2L })
            Assert.Equal(("ombre", (int?)10), (Motif(p.Au(pas), "A", 8), Ferme(p.Au(pas), "A", 8)));
        // La cible du pas 2 se lit sur la Décision (la trame ne garde que la position) : photo du pas 1, déplacement du pas 2.
        Deplacement d = DecisionDe(p, new Interrupteurs(true, true, true)).Decider(p.Photos[1], Vu(p.Photos[1], "A", 8), Hasard.Flux(1, "decision")).Deplacement;
        Proche((38.52, 5.30), (d.CibleX + 52.5, -d.CibleY), "cible de A8 au pas 2");
        Voit(p, 30, "A", 8, (37.97, 2.88), "placement", null);
    }

    [Fact(DisplayName = "Lot 1, S66 « deux milieux, deux menaces » (R117) : A8 ferme la ligne vers B10 en (40,91 ; 2,97), posé depuis le pas 14 ; A7 celle vers B11 en (43,83 ; −7,45), posé depuis le pas 17 ; « chacun-pour-soi » : tous deux sur B10, à 0,62 m, B11 seul ; « sans-regle » : ni l'un ni l'autre ne bouge")]
    public void S66()
    {
        Partie p = Jouer("s66");
        Voit(p, 30, "A", 8, (40.91, 2.97), "ombre", 10);
        Voit(p, 30, "A", 7, (43.83, -7.45), "ombre", 11);
        Assert.Equal((14L, 17L), (PoseDepuis(p, "A", 8), PoseDepuis(p, "A", 7)));

        Partie chacun = Jouer("s66-chacun-pour-soi");
        Voit(chacun, 30, "A", 7, (41.51, 2.84), "ombre", 10);
        Voit(chacun, 30, "A", 8, (40.91, 2.97), "ombre", 10);
        (double u7, double v7) = UV(chacun.Au(30), "A", 7);
        (double u8, double v8) = UV(chacun.Au(30), "A", 8);
        // 0,62 m pour le programme ; chaque position étant juste à 0,01 près, l'écart l'est à 0,02 près.
        Assert.True(Math.Abs(Math.Sqrt((u7 - u8) * (u7 - u8) + (v7 - v8) * (v7 - v8)) - 0.62) <= 0.02);

        Partie sans = Jouer("s66-sans-regle");
        foreach (Trame t in sans.Trames)
        {
            Proche((44.0, -3.0), UV(t, "A", 7), $"A7 au pas {t.Pas}");
            Proche((44.0, 3.0), UV(t, "A", 8), $"A8 au pas {t.Pas}");
        }
    }

    [Fact(DisplayName = "Lot 1, S67 « le sortant ferme déjà » (R118, lecture du passeur) : A6 cadre en (53 ; 0), A7 couvre en (51 ; 2,5) ; la ligne vers B10 est déjà fermée par A6, A8 ferme celle vers B11 en (44,44 ; −8,45), posé depuis le pas 21 ; « doublon » : A8 derrière A6, en (43,04 ; 0,40) ; « sans-regle » : A8 marque B10 en (42,20 ; −1,26)")]
    public void S67()
    {
        Partie p = Jouer("s67");
        Voit(p, 30, "A", 6, (53.0, 0.0), "cadrage", null);
        Voit(p, 30, "A", 7, (51.0, 2.5), "couverture", null);
        Voit(p, 30, "A", 8, (44.44, -8.45), "ombre", 11);
        Assert.Equal(21L, PoseDepuis(p, "A", 8));
        Voit(Jouer("s67-doublon"), 30, "A", 8, (43.04, 0.40), "ombre", 10);
        Voit(Jouer("s67-sans-regle"), 30, "A", 8, (42.20, -1.26), "marquage", null);
    }

    [Fact(DisplayName = "Lot 1, S68 « les dix autour de l'intervention » (scène reprise le 16) : A8 cadre à toutes les trames, A6 couvre ; au pas 1, A7 ferme B9, A10 B10, A11 B11, A9 sans ligne (placement) ; jamais deux joueurs du lot sur une même ligne ; au pas 40, les trois lignes sont toujours tenues (motif « ombre ») et A5 marque B9 ; lot allumé, B8 lit les lignes vers B10 et B11 fermées (f = 1, notes des passes du programme) et ne joue ni B10 ni B11 ; lot éteint, il joue au sol vers B10 (f = 0)")]
    public void S68()
    {
        Partie p = Jouer("s68");
        Trame t1 = p.Au(1);
        Assert.Equal(("cadrage", "couverture"), (Motif(t1, "A", 8), Motif(t1, "A", 6)));
        Assert.Equal(((int?)9, (int?)10, (int?)11), (Ferme(t1, "A", 7), Ferme(t1, "A", 10), Ferme(t1, "A", 11)));
        Assert.Equal(("placement", (int?)null), (Motif(t1, "A", 9), Ferme(t1, "A", 9)));
        foreach (Trame t in p.Trames)
        {
            int[] fermees = t.JoueursA.Select(Ferme).OfType<int>().ToArray();
            Assert.True(fermees.Distinct().Count() == fermees.Length, $"pas {t.Pas} : deux joueurs sur la même ligne ({string.Join(", ", fermees)})");
            foreach (int n in new[] { 1, 2, 3, 4, 5 }) Assert.NotEqual("ombre", Motif(t, "A", n));
            // Le sortant ne passe jamais à « couper » : V(X) < 0,1229 pour B9, B10 et B11 (seuil de R76, programme).
            if (t.Pas >= 1 && t.Pas <= 40) Assert.True(Motif(t, "A", 8) == "cadrage", $"pas {t.Pas} : A8 en « {Motif(t, "A", 8)} »");
        }
        Trame t40 = p.Au(40);
        Assert.Equal(("cadrage", "marquage"), (Motif(t40, "A", 8), Motif(t40, "A", 5)));
        Assert.Equal(((int?)9, (int?)10, (int?)11), (Ferme(t40, "A", 7), Ferme(t40, "A", 10), Ferme(t40, "A", 11)));
        foreach (int n in new[] { 7, 10, 11 }) Assert.Equal("ombre", Motif(t40, "A", n));

        // Lot allumé : lignes vers B10 et B11 fermées (f = 1) et B8 ne les joue pas. Les notes des passes sont celles du
        // programme (figé 40, pas 41). Le programme ne note pas le dribble (A8 à 2 m) : le choix exact n'est donc pas testé
        // (graine 1 : dribble 0,0467 contre passe vers B7 0,0407, écart sous le bruit ; signalé à design-technique).
        DecisionNotee d = p.PremiereDecision("B", 8);
        foreach (int r in new[] { 10, 11 })
            Assert.Equal(1.0, d.Options.Single(o => o.Option == "passe_sol" && o.Cible == r).Fermeture);
        foreach ((string option, int cible, double note) in new[] { ("passe_sol", 7, 0.0407), ("passe_sol", 10, 0.0038),
                     ("passe_sol", 11, -0.0170), ("passe_lobee", 11, 0.0184) })
            Assert.Equal(note, d.Options.Single(o => o.Option == option && o.Cible == cible).NoteSansBruit, 4);
        Assert.False(d.Choix is "passe_sol" or "passe_lobee" && d.CibleDuChoix is 10 or 11, $"B8 joue {d.Choix} vers B{d.CibleDuChoix}");

        // Lot éteint : la ligne vers B10 est libre (f = 0), B8 y joue au sol. B9 n'est pas parmi ses options (7e partenaire).
        DecisionNotee e = Jouer("s68-sans-regle").PremiereDecision("B", 8);
        Assert.Equal(0.0, e.Options.Single(o => o.Option == "passe_sol" && o.Cible == 10).Fermeture);
        Assert.Equal(("passe_sol", (int?)10), (e.Choix, e.CibleDuChoix));
        Assert.DoesNotContain(d.Options.Concat(e.Options), o => o.Cible == 9);
    }

    [Fact(DisplayName = "Lot 1, S69 « l'attaquant bouge, la défense suit » : A8 ferme la ligne vers B10 au pas 1, A7 la reprend au pas 2 et la garde jusqu'au pas 60 ; jamais deux joueurs, jamais personne ; un seul relais ; « seul » (sans A7) : A8 la lâche au pas 21 et revient en (44 ; 0)")]
    public void S69()
    {
        Partie p = Jouer("s69");
        Assert.Equal(((int?)10, (int?)null), (Ferme(p.Au(1), "A", 8), Ferme(p.Au(1), "A", 7)));
        foreach (Trame t in p.Trames.Where(t => t.Pas >= 2))
            Assert.True(Ferme(t, "A", 7) == 10 && Ferme(t, "A", 8) == null, $"pas {t.Pas}");
        Assert.Equal(1L, p.Moteur.CompteursDeLaFermeture!.Relais);

        Partie seul = Jouer("s69-seul");
        foreach (Trame t in seul.Trames.Where(t => t.Pas >= 1))
            Assert.True((Ferme(t, "A", 8) == 10) == (t.Pas <= 20), $"pas {t.Pas} : {Ferme(t, "A", 8)}");
        Voit(seul, 60, "A", 8, (44.0, 0.0), "placement", null);
    }

    [Fact(DisplayName = "Lot 1, S70 « on pousse le jeu en retrait » (C5) : B6, libéré au pas 31, décide au pas 32 (rythme de R31) ; lot allumé, il lit les deux passes vers l'avant fermées (f = 1) et ne joue ni B10 ni B11 (il conduit) ; lot éteint, il passe à B11 (f = 0 vers B11, f = 1 vers B10)")]
    public void S70()
    {
        DecisionNotee avec = Jouer("s70").PremiereDecision("B", 6);
        Assert.Equal(32L, avec.Pas);
        Assert.Equal((1.0, 1.0), (avec.Options.Single(o => o.Option == "passe_sol" && o.Cible == 10).Fermeture!.Value,
            avec.Options.Single(o => o.Option == "passe_sol" && o.Cible == 11).Fermeture!.Value));
        Assert.False(avec.CibleDuChoix is 10 or 11, $"lot allumé : {avec.Choix} {avec.CibleDuChoix}");
        Assert.Equal("conduite_but", avec.Choix);

        DecisionNotee sans = Jouer("s70-sans-regle").PremiereDecision("B", 6);
        Assert.Equal(32L, sans.Pas);
        Assert.Equal((1.0, 0.0), (sans.Options.Single(o => o.Option == "passe_sol" && o.Cible == 10).Fermeture!.Value,
            sans.Options.Single(o => o.Option == "passe_sol" && o.Cible == 11).Fermeture!.Value));
        Assert.Equal(("passe_sol", (int?)11), (sans.Choix, sans.CibleDuChoix));
    }

    // ================================================================== (3) à (10)

    [Fact(DisplayName = "Lot 1, test (3) : une menace hors-jeu n'est jamais fermée (S65, B10 en (28 ; 8), derrière A4 figé en u = 30 : lot allumé, au bit près comme éteint) ; test (4) : ni une menace à g ≤ 0 (B10 en (62 ; 8), derrière le porteur)")]
    public void Tests3et4_HorsJeuEtGainNul()
    {
        foreach ((double u, double v) in new[] { (28.0, 8.0), (62.0, 8.0) })
        {
            Partie allume = Jouer("s65", racine: Variante("s65", o => Placer(o, "B", 10, u, v)));
            Partie eteint = Jouer("s65", racine: Variante("s65", o => { Placer(o, "B", 10, u, v); Eteindre(o); }));
            Assert.Equal(eteint.Empreinte, allume.Empreinte);
            Assert.DoesNotContain(allume.Trames, t => Motif(t, "A", 8) == "ombre");
        }
    }

    /// <summary>Le match de la graine 42, lot allumé (partagé par les tests (5), (6), (7) et le journal).</summary>
    private static readonly Lazy<List<LigneDuJournal>> Match42 = new(() =>
    {
        EntreeDuMatch entree = PreparationDuMatch.Preparer(Depot.Racine, "agents", "base").Entree(42, false);
        return JournalDuMatch.Jouer(new MoteurAgents(Moteurs.ReglagesTactiquesNonLus) { AvecFermetureDesLignes = true }, entree).Select(x => x.Ligne).ToList();
    });

    [Fact(DisplayName = "Lot 1, tests (5) et (6), match de la graine 42 lot allumé : une menace n'a jamais deux joueurs en « ombre » (même équipe, même pas) ; le gardien et les membres de la ligne défensive ne portent jamais « ombre » ; le champ « ferme_la_ligne_de » est là exactement avec le motif « ombre »")]
    public void Tests5et6_Match42()
    {
        List<LigneDuJournal> lignes = Match42.Value;
        int ombres = 0;
        foreach (Trame t in lignes.OfType<Trame>())
            foreach (IReadOnlyList<JoueurDeTrame> equipe in new[] { t.JoueursA, t.JoueursB })
            {
                var vues = new HashSet<int>();
                foreach (JoueurDeTrame j in equipe)
                {
                    bool ombre = j.ChampsAjoutes[0].Valeur.EnJson().Trim('"') == "ombre";
                    Assert.True(ombre == (Ferme(j) != null), $"pas {t.Pas}, joueur {j.Numero}");
                    if (!ombre) continue;
                    ombres++;
                    // Gardien (1) et ligne défensive (2 à 5, l'en-tête du match) : jamais.
                    Assert.True(j.Numero > 5, $"pas {t.Pas} : le joueur {j.Numero} en « ombre »");
                    Assert.True(vues.Add(Ferme(j)!.Value), $"pas {t.Pas} : deux joueurs sur la ligne vers {Ferme(j)}");
                }
            }
        Assert.True(ombres > 0);
    }

    [Fact(DisplayName = "Lot 1, test (7), match de la graine 42 lot allumé : une décision prise sur un ballon mort (la trame d'avant le montre mort) ne donne jamais « ombre » ; le désigné et le couvreur non plus (leur motif est le leur)")]
    public void Test7_BallonMort()
    {
        Trame[] t = Match42.Value.OfType<Trame>().ToArray();
        int vus = 0;
        for (int k = 1; k < t.Length; k++)
        {
            if (t[k - 1].Ballon.ChampsAjoutes[0].Valeur.EnTexte() != "mort") continue;
            vus++;
            Assert.DoesNotContain(t[k].JoueursA.Concat(t[k].JoueursB), j => Ferme(j) != null);
        }
        Assert.True(vus > 0);
    }

    [Theory(DisplayName = "Lot 1, test (8) : en zone de danger à h = 1, rien ne change : S49, S50, S51 et S60 gardent leur empreinte, lot allumé")]
    [InlineData("s49", "8abb.7bb0.b06c")]
    [InlineData("s50", "e1aa.37c7.34ee")]
    [InlineData("s51", "0e92.682c.94d4")]
    [InlineData("s60", "9ddb.673b.2016")]
    public void Test8_ZoneDeDanger(string situation, string empreinte)
    {
        Assert.Equal(empreinte, Jouer(situation).Empreinte);
        Assert.Equal(empreinte, Jouer(situation, new Interrupteurs(true, true, true)).Empreinte);
    }

    /// <summary>
    /// S65 déplacée dans la bande d'entrée de la zone de danger : B6, porteur, en (20 ; 14), à 24,41 m du centre du but
    /// (axe.distance_danger 25 m) ; B10 en (22 ; 4) ; A8 posté en (uA8 ; vA8) ; « axe.marge_entree » donnée, fermeurs de R100
    /// à 0 (personne ne vient sur la ligne de tir). A4 figé en (30 ; 0) : le hors-jeu de B10 se lit au ballon (u ≥ 20).
    /// </summary>
    private static string DansLaBande(double uA8, double vA8, double marge) => Variante("s65", o =>
    {
        Placer(o, "B", 6, 20, 14);
        Placer(o, "B", 10, 22, 4);
        Joueur(o, "A", 8)["poste"] = new JsonArray(uA8, vA8);
        o["reglages"] = new JsonObject { ["axe.nombre_fermeurs"] = 0, ["axe.marge_entree"] = marge };
    });

    [Fact(DisplayName = "Lot 1, bande d'entrée de la zone de danger (0 < h < 1 ; retouches R4 et R3 du CTO) : ballon en (20 ; 14), à 24,41 m du but ; A8, posté en (28 ; 11), ferme la ligne vers B10 (22 ; 4) ; sa cible est C117 + h × (C78 − C117), C78 étant sa cible lot éteint : avec axe.marge_entree à 3 m (h = 0,196) et à 6 m (h = 0,098), on retrouve le même C117, sur le trait ballon – B10, à 2 m au moins de B10 ; compteur (b) : A8 posté en (23 ; 6) prend la ligne puis devient le preneur de B10 : sa prise n'est jamais comptée « fermée »")]
    public void BandeDEntree()
    {
        double dB = Math.Sqrt(20.0 * 20.0 + 14.0 * 14.0);
        (double U, double V)? c117 = null;
        foreach (double marge in new[] { 3.0, 6.0 })
        {
            double h = (25.0 - dB) / marge;
            Assert.True(h > 0.0 && h < 1.0, $"h = {h}");
            Partie p = Jouer("s65", racine: DansLaBande(28, 11, marge));
            PhotoDeLInstant photo = p.Photos[1];
            Deplacement allume = DecisionDe(p, new Interrupteurs(true, true, true)).Decider(photo, Vu(photo, "A", 8), Hasard.Flux(1, "decision")).Deplacement;
            Deplacement eteint = DecisionDe(p, new Interrupteurs()).Decider(photo, Vu(photo, "A", 8), Hasard.Flux(1, "decision")).Deplacement;
            Assert.Equal(("ombre", (int?)10), (allume.Motif, allume.LigneFermeeDe));
            (double U, double V) c = (allume.CibleX + 52.5, -allume.CibleY), c78 = (eteint.CibleX + 52.5, -eteint.CibleY);
            Assert.True(Math.Abs(c.U - c78.U) + Math.Abs(c.V - c78.V) > 0.5, "Le lot doit avoir déplacé la cible.");
            // C = C117 + h × (C78 − C117), donc C117 = C78 + (C − C78) / (1 − h).
            (double U, double V) s = (c78.U + (c.U - c78.U) / (1.0 - h), c78.V + (c.V - c78.V) / (1.0 - h));
            if (c117 is (double U, double V) premier) Proche(premier, s, $"C117 retrouvé à h = {h.ToString("0.000", Invariant)}");
            c117 = s;
        }
        // C117 est le point d'ombre de R116 : sur le trait ballon (20 ; 14) – B10 (22 ; 4), à 2 m au moins de B10.
        (double su, double sv) = c117!.Value;
        double l = Math.Sqrt(2.0 * 2.0 + 10.0 * 10.0);
        Assert.True(Math.Abs((su - 20.0) * 10.0 / l + (sv - 14.0) * 2.0 / l) < 0.01, $"C117 ({su} ; {sv}) hors du trait");
        Assert.True(Math.Sqrt((su - 22.0) * (su - 22.0) + (sv - 4.0) * (sv - 4.0)) >= 2.0 - Tolerance);

        // Compteur (b) : A8 tout près de B10 ferme d'abord la ligne (le lot), puis les preneurs (après le lot, en zone) lui
        // donnent B10 à marquer. Sa cible finale n'a jamais le motif « ombre » : la menace n'est pas comptée fermée.
        Partie preneur = Jouer("s65", racine: DansLaBande(23, 6, 3.0));
        Assert.DoesNotContain(preneur.Trames.Where(t => t.Pas >= 1), t => Motif(t, "A", 8) == "ombre");
        CompteursDeLaFermeture k = preneur.Moteur.CompteursDeLaFermeture!;
        Assert.True(k.MenacesVues > 0 && k.MenacesOuvertes == 0, $"vues {k.MenacesVues}, ouvertes {k.MenacesOuvertes}");
        Assert.Equal((0L, 0L), (k.MenacesFermees, k.MenacesDejaFermees));
    }

    /// <summary>La Décision de la scène telle que la boucle la construit, pour lire la cible décidée d'un joueur sur une photo.</summary>
    private static DecisionDesJoueurs DecisionDe(Partie p, Interrupteurs i)
    {
        EtatDuMatch etat = MiseEnPlace.DepuisLeDepart(p.Entree);
        var impositions = ImpositionsDeLaSituation.Lire(p.Entree.Depart!, etat, p.Entree.Conditions.Terrain.LongueurCm);
        return new DecisionDesJoueurs(new LecteurDeReglages(p.Entree.ReglagesMoteur), 105.0, 68.0,
            new[] { new EquipeDeDecision("A", p.Entree.Equipes.A.Tactique), new EquipeDeDecision("B", p.Entree.Equipes.B.Tactique) },
            impositions.Postes.Select(x => new PosteImpose(x.Equipe, x.Numero, x.X, x.Y)).ToArray(),
            impositions.SansDecision(etat), new[] { new LigneImposee("A", Array.Empty<int>(), null) }, impositions.AGesteImpose(etat))
        { AvecOmbreDeCouverture = i.Ombre, AvecRepartitionDesLignes = i.Repartition, AvecLignesDejaFermees = i.DejaFermees };
    }

    private static JoueurVu Vu(PhotoDeLInstant photo, string equipe, int numero) => photo.Joueurs.Single(j => j.Equipe == equipe && j.Numero == numero);

    [Fact(DisplayName = "Lot 1, test (9) : aucune mémoire : la cible de A7 et de A8 sur la photo du pas 5 de S66 est la même pour une Décision neuve et pour une Décision qui a d'abord décidé sur les photos 1 à 20")]
    public void Test9_AucuneMemoire()
    {
        Partie p = Jouer("s66");
        var tous = new Interrupteurs(true, true, true);
        DecisionDesJoueurs neuve = DecisionDe(p, tous), usee = DecisionDe(p, tous);
        for (long k = 1; k <= 20; k++)
            foreach (int n in new[] { 7, 8 }) usee.Decider(p.Photos[k], Vu(p.Photos[k], "A", n), Hasard.Flux(1, "decision"));
        foreach (int n in new[] { 7, 8 })
        {
            Deplacement a = neuve.Decider(p.Photos[5], Vu(p.Photos[5], "A", n), Hasard.Flux(1, "decision")).Deplacement;
            Deplacement b = usee.Decider(p.Photos[5], Vu(p.Photos[5], "A", n), Hasard.Flux(1, "decision")).Deplacement;
            Assert.Equal((a.CibleX, a.CibleY, a.Motif, a.LigneFermeeDe), (b.CibleX, b.CibleY, b.Motif, b.LigneFermeeDe));
        }
    }

    [Fact(DisplayName = "Lot 1, test (10) : S66 jouée par l'autre équipe (B défend le but en u = 105, positions tournées d'un demi-tour) : B8 et B7 se posent en miroir de A8 et A7, sur les lignes vers A10 et A11")]
    public void Test10_Miroir()
    {
        string racine = Variante("s66", o =>
        {
            foreach (JsonObject j in o["joueurs"]!.AsArray().Select(x => x!.AsObject()))
            {
                j["equipe"] = (string)j["equipe"]! == "A" ? "B" : "A";
                foreach (string cle in new[] { "position", "poste" })
                    if (j[cle] is JsonArray a) j[cle] = new JsonArray(105.0 - (double)a[0]!, -(double)a[1]!);
            }
            o["possession"] = "A";
            o["ballon"]!["porteur"]!["equipe"] = "A";
            o["lignes_defensives"] = new JsonObject { ["B"] = new JsonObject { ["membres"] = new JsonArray(), ["meneur"] = null } };
            o["affichage"]!["pastille"]!["equipe"] = "B";
        });
        Partie p = Jouer("s66", racine: racine);
        Voit(p, 30, "B", 8, (105.0 - 40.91, -2.97), "ombre", 10);
        Voit(p, 30, "B", 7, (105.0 - 43.83, 7.45), "ombre", 11);
    }

    [Fact(DisplayName = "Lot 1, test (12), R118 (décision de Raphaël, point G) : un corps ferme une ligne pour R118 exactement quand le passeur y lit f = 1 : S70 au pas de la décision de B6, lot éteint (A8 à sa place ferme B10, pas B11) et lot allumé (A8 ferme B10, A7 ferme B11)")]
    public void Test12_LaLectureDuPasseur()
    {
        foreach ((string situation, bool allume) in new[] { ("s70-sans-regle", false), ("s70", true) })
        {
            Partie p = Jouer(situation);
            DecisionNotee d = p.PremiereDecision("B", 6);
            PhotoDeLInstant photo = p.Photos[d.Pas - 1];
            DecisionDesJoueurs dec = DecisionDe(p, new Interrupteurs(allume, allume, allume));
            foreach (int r in new[] { 10, 11 })
            {
                bool passeur = d.Options.Single(o => o.Option == "passe_sol" && o.Cible == r).Fermeture == 1.0;
                bool parUnCorps = photo.Joueurs.Where(j => j.Equipe == "A" && !j.EstGardien)
                    .Any(j => dec.LigneFermeeParUnCorps(photo, Vu(photo, "B", r), j, j.X, j.Y));
                Assert.True(passeur == parUnCorps, $"{situation}, ligne vers B{r} : passeur f = 1 {passeur}, R118 {parUnCorps}");
            }
            Assert.True(dec.LigneFermeeParUnCorps(photo, Vu(photo, "B", 10), Vu(photo, "A", 8), Vu(photo, "A", 8).X, Vu(photo, "A", 8).Y));
            Assert.Equal(allume, dec.LigneFermeeParUnCorps(photo, Vu(photo, "B", 11), Vu(photo, "A", 7), Vu(photo, "A", 7).X, Vu(photo, "A", 7).Y));
        }
    }

    // ================================================================== journal et réglages

    [Fact(DisplayName = "Lot 1, journal : le champ « ferme_la_ligne_de » n'apparaît qu'avec le motif « ombre » (S65) ; lot éteint, jamais (S65 « sans-regle », et le texte du journal de la graine 42 ne le contient pas)")]
    public void Journal()
    {
        foreach (Trame t in Jouer("s65").Trames)
            foreach (JoueurDeTrame j in t.JoueursA.Concat(t.JoueursB))
                Assert.Equal(j.ChampsAjoutes[0].Valeur.EnJson().Trim('"') == "ombre", Ferme(j) != null);
        Assert.DoesNotContain(Jouer("s65-sans-regle").Trames, t => t.JoueursA.Concat(t.JoueursB).Any(j => Ferme(j) != null));
    }

    [Fact(DisplayName = "Lot 1, réglages : ombre.rayon (8 m) et ombre.distance_receveur (2 m) sont lus dans agents.json, sans source ; 0 est accepté, une valeur négative est refusée au chargement")]
    public void Reglages()
    {
        Partie p = Jouer("s65");
        var r = new ReglagesDeLOmbre(new LecteurDeReglages(p.Entree.ReglagesMoteur));
        Assert.Equal((8.0, 2.0), (r.Rayon, r.DistanceReceveur));
        static ReglagesDuMoteur Deux(double rayon, double receveur) =>
            new(new[] { KeyValuePair.Create("ombre.rayon", rayon), KeyValuePair.Create("ombre.distance_receveur", receveur) });
        Assert.Equal(0.0, new ReglagesDeLOmbre(new LecteurDeReglages(Deux(0.0, 0.0))).Rayon);
        Assert.Contains("ombre.rayon", Assert.ThrowsAny<Exception>(() => new ReglagesDeLOmbre(new LecteurDeReglages(Deux(-1.0, 2.0)))).Message);
        Assert.Contains("ombre.distance_receveur", Assert.ThrowsAny<Exception>(() => new ReglagesDeLOmbre(new LecteurDeReglages(Deux(8.0, -0.5)))).Message);
    }
}
