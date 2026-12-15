using System.Text.Json;
using Jeu.Commande;
using Jeu.Commande.Commandes;
using Jeu.Donnees;
using Jeu.Match.Agents;
using Jeu.Match.Agents.Decision;
using Jeu.Match.Contrat;
using Jeu.Noyau;
using Xunit;

namespace Jeu.Tests.Agents;

/// <summary>
/// Les notes du porteur (outil de mesure demandé le 2026-12-15, après la mesure de l'évitement du duel) : à chaque décision
/// du porteur, les notes de toutes les options évaluées et le choix, écrits à part dans sorties/matchs/match-N.decisions.jsonl
/// par « ./simu match --graine N --notes-du-porteur ». Ce n'est pas une règle du jeu : aucun comportement ne change, et
/// surtout pas l'empreinte. Les tests : (1) l'empreinte, avec et sans l'option, sur les graines 42 et 18 ; (2) le format du
/// fichier ; (3) un porteur décide : la décision notée est celle que le journal montre ; (4) symétrie des équipes : les
/// mêmes contrôles valent pour A et pour B, dans les deux périodes (le sens d'attaque change à la mi-temps).
/// </summary>
public class TestsDesNotesDuPorteur
{
    private const string Empreinte42 = "6adb.4c65.52ef"; // depuis R113, tirer de loin faute de mieux (2026-12-15) ; b5b8.face.35d0 depuis R112, fin de la tâche 2.4 ; 8a99.2ff2.31e8 depuis la première moitié de la tâche 2.4, le jeu de tête ; b318.a678.e3f9 depuis R115, 5f64.729b.7f25 avant

    /// <summary>Un match du dépôt, joué par la porte du contrat, avec ou sans observateur des notes.</summary>
    private sealed class Partie
    {
        public required string Empreinte { get; init; }
        public required List<DecisionNotee> Notes { get; init; }
        public required List<Evenement> Evenements { get; init; }
        /// <summary>Les joueurs de chaque trame, rangés par pas (une trame par pas dans un match).</summary>
        public required List<(IReadOnlyList<JoueurDeTrame> A, IReadOnlyList<JoueurDeTrame> B)> Trames { get; init; }
    }

    private static Partie JouerLeMatch(long graine, bool avecNotes, bool garderLesTrames = false)
    {
        PreparationDuMatch preparation = PreparationDuMatch.Preparer(Depot.Racine, null, null);
        var moteur = Assert.IsType<MoteurAgents>(preparation.Moteur);
        var notes = new List<DecisionNotee>();
        if (avecNotes) moteur.NotesDuPorteur = notes.Add;
        var evenements = new List<Evenement>();
        var trames = new List<(IReadOnlyList<JoueurDeTrame>, IReadOnlyList<JoueurDeTrame>)>();
        string empreinte = "";
        foreach (LigneEcrite l in JournalDuMatch.Jouer(moteur, preparation.Entree(graine, ecrireLesPositions: true)))
        {
            if (l.Ligne is Evenement e) evenements.Add(e);
            else if (l.Ligne is Trame t && garderLesTrames)
            {
                Assert.Equal(trames.Count, t.Pas);
                trames.Add((t.JoueursA, t.JoueursB));
            }
            else if (l.Ligne is Fin f) empreinte = f.Empreinte;
        }
        return new Partie { Empreinte = empreinte, Notes = notes, Evenements = evenements, Trames = trames };
    }

    private static readonly Lazy<Partie> Graine42AvecNotes = new(() => JouerLeMatch(42, avecNotes: true, garderLesTrames: true));

    internal static int? Entier(Evenement e, string champ) => e.ChampPropre(champ) is Valeur v && v.Sorte == SorteDeValeur.Entier ? (int)v.EnEntier() : null;

    // ------------------------------------------------------------------ (1) l'empreinte ne bouge pas

    // La graine 18, avec et sans l'option, est jouée par la commande elle-même : TestsDuFichierDesNotesDuPorteur (une autre
    // classe, pour que les deux matchs longs de chaque côté se jouent en même temps).
    [Fact(DisplayName = "Notes du porteur : avec ou sans observateur, la graine 42 donne 6adb.4c65.52ef (depuis R113, tirer de loin faute de mieux ; b5b8.face.35d0 depuis R112, fin de la tâche 2.4 ; 8a99.2ff2.31e8 depuis le jeu de tête ; b318.a678.e3f9 depuis R115, 5f64.729b.7f25 avant) ; avec, des décisions sont notées")]
    public void LEmpreinteNeChangePas()
    {
        Assert.Equal(Empreinte42, JouerLeMatch(42, avecNotes: false).Empreinte);
        Assert.Equal(Empreinte42, Graine42AvecNotes.Value.Empreinte);
        Assert.True(Graine42AvecNotes.Value.Notes.Count > 1000, $"{Graine42AvecNotes.Value.Notes.Count} décisions notées pour la graine 42");
    }

    [Theory(DisplayName = "Notes du porteur : dans une situation, l'observateur ne change pas l'empreinte non plus")]
    [InlineData("s41", 1L)]
    [InlineData("s20-adversaire", 1L)]
    [InlineData("s14-longue", 1L)]
    [InlineData("s40", 1L)]
    public void LEmpreinteDUneSituationNeChangePas(string situation, long graine)
    {
        (string sans, _) = JouerLaSituation(situation, graine, avecNotes: false);
        (string avec, List<DecisionNotee> notes) = JouerLaSituation(situation, graine, avecNotes: true);
        Assert.Equal(sans, avec);
        Assert.NotEmpty(notes);
    }

    private static (string Empreinte, List<DecisionNotee> Notes) JouerLaSituation(string situation, long graine, bool avecNotes, List<Evenement>? evenements = null)
    {
        var donnees = new DonneesDuJeu(Depot.Racine);
        var moteur = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        var notes = new List<DecisionNotee>();
        if (avecNotes) moteur.NotesDuPorteur = notes.Add;
        EntreeDuMatch entree = CommandeSituation.Entree(donnees, new MoteurAgents(Moteurs.ReglagesTactiquesNonLus), donnees.LireSituation(situation), graine);
        string empreinte = "";
        foreach (LigneEcrite l in JournalDuMatch.Jouer(moteur, entree))
        {
            if (l.Ligne is Evenement e) evenements?.Add(e);
            else if (l.Ligne is Fin f) empreinte = f.Empreinte;
        }
        return (empreinte, notes);
    }

    // ------------------------------------------------------------------ (3) un porteur décide

    [Fact(DisplayName = "Notes du porteur : S41, le 7 bleu note les passes au 6 et au 10, les conduites et l'attente, et choisit la passe au 10, la plus haute note, celle du journal")]
    public void UnPorteurDecide()
    {
        var evenements = new List<Evenement>();
        (_, List<DecisionNotee> notes) = JouerLaSituation("s41", 1, avecNotes: true, evenements);
        DecisionNotee d = notes[0];
        Assert.Equal(("A", 7, DecisionDesJoueurs.CasJeu), (d.Equipe, d.Numero, d.Cas));
        Assert.Equal("passe_sol", d.Choix);
        Assert.Equal(10, d.CibleDuChoix);
        Assert.Contains(d.Options, o => o.Option == "passe_sol" && o.Cible == 6);
        Assert.Contains(d.Options, o => o.Option == "conduite_but");
        Assert.Contains(d.Options, o => o.Option == "temporisation");
        OptionNotee passeAu10 = d.Options.Single(o => o.Option == "passe_sol" && o.Cible == 10);
        Assert.All(d.Options, o => Assert.True(o.Note <= passeAu10.Note, $"{o.Option} {o.Cible} : {o.Note} au-dessus de la passe au 10 ({passeAu10.Note})"));
        Assert.NotNull(passeAu10.Fermeture);
        Assert.NotNull(passeAu10.Reception);
        Assert.NotNull(passeAu10.AdversaireDuReceveur);
        // Le journal : la passe du 7 au 10 porte le pas de la décision notée.
        Evenement passe = evenements.Single(e => e.Genre == "passe");
        Assert.Equal((d.Pas, "A", 7, 10), (passe.Pas, passe.Equipe!, passe.Joueur!.Value, Entier(passe, "vise")!.Value));
    }

    [Fact(DisplayName = "Notes du porteur : S20 avec un adversaire, le dribble a la plus haute note, il est choisi, et le duel du journal vise cet adversaire au même pas")]
    public void UnPorteurDribble()
    {
        var evenements = new List<Evenement>();
        (_, List<DecisionNotee> notes) = JouerLaSituation("s20-adversaire", 1, avecNotes: true, evenements);
        DecisionNotee d = notes[0];
        Assert.Equal("dribble", d.Choix);
        OptionNotee dribble = d.Options.Single(o => o.Option == "dribble");
        Assert.Equal(dribble.Cible, d.CibleDuChoix);
        Assert.All(d.Options, o => Assert.True(o.Note <= dribble.Note));
        Evenement duel = evenements.First(e => e.Genre == "duel");
        Assert.Equal(d.Pas, duel.Pas);
        Assert.Equal(dribble.Cible, Entier(duel, "defenseur"));
    }

    [Fact(DisplayName = "Notes du porteur : S40, trois jaunes barrent tout, l'attente a la plus haute note et le 7 temporise")]
    public void UnPorteurAttend()
    {
        (_, List<DecisionNotee> notes) = JouerLaSituation("s40", 1, avecNotes: true);
        Assert.All(notes, d => Assert.Equal("temporisation", d.Choix));
    }

    [Fact(DisplayName = "Notes du porteur : dans le match de la graine 42, chaque choix est la plus haute note (R49), sauf un tir retenu par R113 (faute de mieux), que le journal montre alors avec « repli » : « oui » au même pas ; et chaque passe choisie est la passe du journal, au même pas, vers le même partenaire et le même point")]
    public void LeChoixEstLeMaximumEtLeJournalLeMontre()
    {
        Partie m = Graine42AvecNotes.Value;
        var passes = m.Evenements.Where(e => e.Genre == "passe").ToList();
        var tirs = m.Evenements.Where(e => e.Genre == "tir").ToList();
        int passesChoisies = 0, tirsDeRepli = 0;
        foreach (DecisionNotee d in m.Notes)
        {
            if (d.Options.Count == 0) continue;
            OptionNotee meilleure = d.Options[0];
            foreach (OptionNotee o in d.Options)
                if (o.Note > meilleure.Note) meilleure = o;
            // R113 (2026-12-15) : le tir de repli passe devant R49 ; le journal le dit par « repli » : « oui ». Un tir qui n'est pas
            // la plus haute note est toujours de repli ; un tir qui l'est peut l'être aussi (R113 est lue avant R49 : ses quatre
            // conditions vraies, le tir est « retenu par R113 », même si sa note l'aurait choisi ; lecture à valider).
            Evenement? tir = tirs.SingleOrDefault(e => e.Pas == d.Pas && e.Equipe == d.Equipe && e.Joueur == d.Numero);
            if (d.Choix == "tir" && meilleure.Option != "tir")
            {
                Assert.Equal("oui", tir!.ChampPropre("repli")!.EnTexte());
                tirsDeRepli++;
                continue;
            }
            Assert.Equal(meilleure.Option, d.Choix);
            Assert.Equal(meilleure.Cible, d.CibleDuChoix);
            if (d.Choix is not ("passe_sol" or "passe_lobee")) continue;
            passesChoisies++;
            Evenement passe = passes.Single(e => e.Pas == d.Pas && e.Equipe == d.Equipe && e.Joueur == d.Numero);
            Assert.Equal(d.CibleDuChoix, Entier(passe, "vise"));
            Assert.Equal(d.Choix == "passe_lobee" ? "lobee" : "sol", passe.ChampPropre("trajectoire")!.EnTexte());
            Valeur point = passe.ChampPropre("point_vise")!;
            Assert.Equal(meilleure.X, point.Elements[0].EnReel(), 0.006);
            Assert.Equal(meilleure.Y, point.Elements[1].EnReel(), 0.006);
        }
        Assert.True(passesChoisies > 1000, $"{passesChoisies} passes choisies");
        Assert.True(tirsDeRepli > 0, "aucun tir de repli noté dans le match 42 (R113)");
    }

    // ------------------------------------------------------------------ (4) symétrie des équipes

    [Fact(DisplayName = "Notes du porteur : symétrie des équipes, graine 42 : A et B ont leurs décisions dans les deux périodes, la position du porteur et sa distance à l'adversaire le plus proche sont celles de la trame lue, pour les deux équipes")]
    public void LesDeuxEquipesSontNoteesDeLaMemeFacon()
    {
        Partie m = Graine42AvecNotes.Value;
        long miTemps = m.Evenements.First(e => e.Genre == "fin_de_periode").Pas;
        foreach (string equipe in new[] { "A", "B" })
        {
            DecisionNotee[] siennes = m.Notes.Where(d => d.Equipe == equipe).ToArray();
            Assert.True(siennes.Count(d => d.Pas <= miTemps) > 500, $"équipe {equipe}, première période : {siennes.Count(d => d.Pas <= miTemps)} décisions");
            Assert.True(siennes.Count(d => d.Pas > miTemps) > 500, $"équipe {equipe}, seconde période : {siennes.Count(d => d.Pas > miTemps)} décisions");
            Assert.Contains(siennes, d => d.Options.Any(o => o.Option == "dribble"));
            Assert.Contains(siennes, d => d.Options.Any(o => o.Option == "tir"));
            foreach (DecisionNotee d in siennes)
            {
                // La photo lue est celle de la fin du pas d'avant : la trame de ce pas.
                (IReadOnlyList<JoueurDeTrame> a, IReadOnlyList<JoueurDeTrame> b) = m.Trames[(int)(d.Pas - 1)];
                IReadOnlyList<JoueurDeTrame> miens = equipe == "A" ? a : b, autres = equipe == "A" ? b : a;
                PointCm p = miens.Single(j => j.Numero == d.Numero).Position;
                Assert.Equal(p.X / 100.0, d.X, 0.006);
                Assert.Equal(p.Y / 100.0, d.Y, 0.006);
                double proche = autres.Min(j => Maths.Racine((j.Position.X / 100.0 - d.X) * (j.Position.X / 100.0 - d.X) + (j.Position.Y / 100.0 - d.Y) * (j.Position.Y / 100.0 - d.Y)));
                Assert.Equal(proche, d.AdversaireLePlusProche!.Value, 0.02);
                // La longueur d'une option est la distance du porteur à son point, quel que soit le sens d'attaque.
                foreach (OptionNotee o in d.Options)
                    Assert.Equal(Maths.Racine((o.X - d.X) * (o.X - d.X) + (o.Y - d.Y) * (o.Y - d.Y)), o.Longueur, 1e-6);
            }
        }
    }
}

/// <summary>
/// Les notes du porteur, par la commande « match » : la graine 18 avec et sans « --notes-du-porteur » (même empreinte), le
/// format du fichier match-N.decisions.jsonl, et le refus de l'option avec le moteur factice.
/// </summary>
public class TestsDuFichierDesNotesDuPorteur
{
    private const string Empreinte18 = "6902.564c.223a"; // depuis R113, tirer de loin faute de mieux (2026-12-15) ; f333.a40f.607d depuis R112, fin de la tâche 2.4 ; 2f53.b0d6.98b5 depuis la première moitié de la tâche 2.4, le jeu de tête ; 8708.c627.e00f depuis R115, f75c.e36f.bc40 avant

    // ------------------------------------------------------------------ (2) le format du fichier, par la commande

    private sealed record Resultat(int Code, string Sortie, string Erreurs);

    private static Resultat Lancer(string racine, params string[] arguments)
    {
        var sortie = new StringWriter { NewLine = "\n" };
        var erreurs = new StringWriter { NewLine = "\n" };
        int code = Application.Lancer(arguments, sortie, erreurs, racine);
        return new Resultat(code, sortie.ToString(), erreurs.ToString());
    }

    [Fact(DisplayName = "Notes du porteur : ./simu match --graine 18 sans l'option donne 6902.564c.223a (depuis R113, tirer de loin faute de mieux ; f333.a40f.607d depuis R112, fin de la tâche 2.4 ; 2f53.b0d6.98b5 depuis le jeu de tête ; 8708.c627.e00f depuis R115, f75c.e36f.bc40 avant) et n'écrit pas de fichier de notes ; avec, même empreinte, et le fichier suit son format (en-tête, une ligne par décision, fin avec l'empreinte du journal)")]
    public void LeFichierSuitSonFormat()
    {
        string racine = Depot.CopieDesDonnees();
        string notes = Path.Combine(racine, "sorties", "matchs", "match-18.decisions.jsonl");

        Resultat sans = Lancer(racine, "match", "--graine", "18");
        Assert.Equal(0, sans.Code);
        Assert.Contains($"Empreinte : {Empreinte18}", sans.Sortie);
        Assert.DoesNotContain("Notes du porteur", sans.Sortie);
        Assert.False(File.Exists(notes), "sans l'option, aucun fichier de notes ne doit être écrit");

        Resultat avec = Lancer(racine, "match", "--graine", "18", CommandeMatch.DrapeauNotesDuPorteur);
        Assert.Equal(0, avec.Code);
        Assert.Contains($"Empreinte : {Empreinte18}", avec.Sortie);
        Assert.True(File.Exists(notes));
        string[] lignes = File.ReadAllLines(notes);
        Assert.Contains($"Notes du porteur écrites dans : sorties/matchs/match-18.decisions.jsonl ({lignes.Length - 2} décisions ;", avec.Sortie);

        using (JsonDocument entete = JsonDocument.Parse(lignes[0]))
        {
            JsonElement e = entete.RootElement;
            Assert.Equal("entete", e.GetProperty("genre").GetString());
            Assert.Equal("notes-du-porteur", e.GetProperty("format").GetString());
            Assert.Equal(1, e.GetProperty("version_format").GetInt32());
            Assert.Equal(18, e.GetProperty("graine").GetInt64());
            Assert.Equal("match-18.journal.jsonl", e.GetProperty("journal").GetString());
        }
        using (JsonDocument fin = JsonDocument.Parse(lignes[^1]))
        {
            Assert.Equal("fin", fin.RootElement.GetProperty("genre").GetString());
            Assert.Equal(lignes.Length - 2, fin.RootElement.GetProperty("decisions").GetInt32());
            Assert.Equal(Empreinte18, fin.RootElement.GetProperty("empreinte").GetString());
        }
        string[] champs = { "genre", "pas", "equipe", "numero", "position", "phase", "pression", "adv_proche_m", "possession_pas", "cas", "choix", "choix_cible", "options" };
        string[] champsDOption = { "option", "cible", "point", "p", "note_sans_bruit", "note", "fermeture", "reception", "longueur_m", "adv_receveur_m" };
        long pasPrecedent = 0;
        foreach (string ligne in lignes[1..^1])
        {
            using JsonDocument d = JsonDocument.Parse(ligne);
            JsonElement r = d.RootElement;
            Assert.Equal(champs, r.EnumerateObject().Select(p => p.Name).ToArray());
            Assert.Equal("decision", r.GetProperty("genre").GetString());
            long pas = r.GetProperty("pas").GetInt64();
            Assert.True(pas >= pasPrecedent, "les décisions sont écrites dans l'ordre du match");
            pasPrecedent = pas;
            Assert.Contains(r.GetProperty("equipe").GetString(), new[] { "A", "B" });
            Assert.Contains(r.GetProperty("cas").GetString(), new[] { "jeu", "remise", "gardien" });
            JsonElement[] options = r.GetProperty("options").EnumerateArray().ToArray();
            foreach (JsonElement o in options)
                Assert.Equal(champsDOption, o.EnumerateObject().Select(p => p.Name).ToArray());
            // Le choix est une option notée, ou le repli d'une règle quand aucune ne l'est (R50, R71).
            string? choix = r.GetProperty("choix").GetString();
            if (options.Length > 0) Assert.Contains(options, o => o.GetProperty("option").GetString() == choix);
            else Assert.True(choix is null or DecisionDesJoueurs.RepliPasseAuPlusProche or "degagement", $"choix sans option notée : {choix}");
            // Une option « jeu » évalue toujours l'attente (R45) ; une remise et le gardien n'évaluent que des passes.
            if (r.GetProperty("cas").GetString() == "jeu") Assert.Contains(options, o => o.GetProperty("option").GetString() == "temporisation");
            else Assert.All(options, o => Assert.StartsWith("passe_", o.GetProperty("option").GetString()));
        }

        // Le journal écrit avec l'option est le même, octet pour octet, que sans (la ligne de fin le dit par l'empreinte).
        string journal = File.ReadLines(Path.Combine(racine, "sorties", "matchs", "match-18.journal.jsonl")).Last();
        Assert.Contains($"\"empreinte\":\"{Empreinte18}\"", journal);
    }

    [Fact(DisplayName = "Notes du porteur : avec le moteur factice, l'option est refusée par un message en français, avec un exemple qui marche")]
    public void LeMoteurFacticeRefuseLOption()
    {
        string racine = Depot.CopieDesDonnees();
        Resultat r = Lancer(racine, "match", "--graine", "42", "--moteur", "factice", "--scenario", "essai", CommandeMatch.DrapeauNotesDuPorteur);
        Assert.Equal(Application.CodeErreur, r.Code);
        Assert.StartsWith("ERREUR : ", r.Erreurs);
        Assert.Contains("L'option --notes-du-porteur ne vaut que pour le moteur à agents", r.Erreurs);
        Assert.Contains("Exemple : ./simu match --graine 42 --notes-du-porteur", r.Erreurs);
        Assert.False(Directory.Exists(Path.Combine(racine, "sorties", "matchs")) &&
                     Directory.GetFiles(Path.Combine(racine, "sorties", "matchs")).Length > 0, "rien ne doit être écrit");
    }
}
