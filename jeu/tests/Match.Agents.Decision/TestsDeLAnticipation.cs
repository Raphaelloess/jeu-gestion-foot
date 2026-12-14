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
/// Tâche 2.2i, « anticiper une passe » (spécification, section J, R104 et R105, avec le tour 4 ; ligne 8 de
/// principes-etape-2.md). Comportement réel reproduit : sur une passe évidente, ou plus rarement sur une intuition, un
/// défenseur part avant de voir la passe ; les meilleurs se trompent moins (recherche/tactique/07-anticiper-la-passe.md).
/// Les numéros entre crochets sont ceux des « Tests de sens » de la spécification. AUCUN TEST NE PORTE SUR UN NOMBRE
/// D'INTERCEPTIONS. Les valeurs attendues viennent de specs/moteur-de-match/calculs/retarder_anticiper-sortie.txt
/// (qui fait foi), jamais du moteur ; quand un test constate le moteur, son nom le dit.
/// Dans tout ce fichier, les positions sont dans le repère de l'équipe A, qui attaque vers u = 105.
/// </summary>
public partial class TestsDuPorteur
{
    // ------------------------------------------------------------------ outils

    private static MoteurAgents MoteurSansAnticipation() => new(Moteurs.ReglagesTactiquesNonLus) { SansAnticipation = true };

    private static List<LigneDuJournal> JouerAvec(MoteurAgents moteur, string situation, long graine = 1, string? racine = null)
    {
        var donnees = new DonneesDuJeu(racine ?? Depot.Racine);
        EntreeDuMatch entree = CommandeSituation.Entree(donnees, Moteur(), donnees.LireSituation(situation), graine);
        return JournalDuMatch.Jouer(moteur, entree).Select(l => l.Ligne).ToList();
    }

    private static string MotifNu(Trame t, string equipe, int numero) => Motif(t, equipe, numero).Trim('"');

    /// <summary>(u ; v) d'un joueur sur une trame, repère de A.</summary>
    private static (double U, double V) Ou(Trame t, string equipe, int numero)
    {
        PointCm p = J(t, equipe, numero).Position;
        return ((p.X + 5250) / 100.0, -p.Y / 100.0);
    }

    private static Evenement[] Anticipations(IEnumerable<LigneDuJournal> lignes) =>
        lignes.OfType<Evenement>().Where(e => e.Genre == MoteurAgents.GenreAnticipation).ToArray();

    /// <summary>Un joueur « posté » d'une scène écrite par un test (statut libre).</summary>
    private static string Poste(string equipe, int numero, double u, double v, string attributs = "{}") =>
        $"{{ \"equipe\": \"{equipe}\", \"numero\": {numero}, \"statut\": \"libre\", \"position\": null, \"poste\": {Pos(u, v)}, \"vitesse\": [0, 0], " +
        $"\"cible\": null, \"allure\": null, \"geste\": null, \"attributs\": {attributs} }}";

    /// <summary>
    /// Une scène comme S55 (mêmes équipes, même tactique base-442, A7 porteur qui décide en (40 ; 0), ballon aux pieds au
    /// pas 0), avec les autres joueurs donnés ; « plus » : des clés de plus à la racine du fichier (« reglages », « regles_eteintes »).
    /// Rend la racine d'une copie des données où elle s'appelle « essai ».
    /// </summary>
    private static string CommeS55(int duree, string attributsDeA7, string? plus, params string[] autres)
    {
        string racine = Depot.CopieDesDonnees();
        File.WriteAllText(Path.Combine(racine, "donnees", "situations", "essai.json"),
            "{ \"version_format\": 1, \"format\": \"situation-de-test\", \"nom\": \"essai\", \"moteur\": \"agents\", \"description\": \"Scène écrite par un test de la tâche 2.2i.\", " +
            "\"equipes\": { \"A\": { \"equipe\": \"equipe-a\", \"tactique\": \"base-442\" }, \"B\": { \"equipe\": \"equipe-b\", \"tactique\": \"base-442\" } }, " +
            $"\"terrain\": {{ \"longueur\": 105, \"largeur\": 68 }}, \"duree\": {duree}, \"possession\": \"A\", \"ballon\": {Tenu("A", 7)}, " +
            $"\"joueurs\": [ {Joueur("A", 7, "libre", "[40, 0]", attributsDeA7)}, {string.Join(", ", autres)} ], " +
            (plus == null ? "" : plus + ", ") +
            "\"deplacements\": [], \"affichage\": { \"pastille\": { \"equipe\": \"B\", \"numero\": 5 }, \"hauteur_du_ballon\": false } }");
        return racine;
    }

    private static string Anticipation(int niveau) => "{ \"anticipation\": " + niveau.ToString(Invariant) + " }";

    /// <summary>Les six tirages qui font lire à coup sûr la passe en tête dans une scène à cinq options (une passe, trois conduites, la temporisation).</summary>
    private static readonly double[] TiragesPasseEvidente = { 0.99, 0.01, 0.01, 0.01, 0.01, 0.99 };

    /// <summary>La part de départs sur « tirages » lectures du pas 1 d'une situation (le hasard du Noyau, graine fixe), et la part « évidente ».</summary>
    private static (double Part, double Evidente) PartDeDeparts(Mise m, int numero, int tirages)
    {
        Hasard flux = Hasard.Flux(20261214, MoteurAgents.FluxDecision);
        int departs = 0, evidentes = 0;
        for (int n = 0; n < tirages; n++)
            foreach (LectureDUnDefenseur l in m.Decision.LecturesDuPas(m.Photo, flux))
            {
                if (l.Numero != numero || l.Cause == null) continue;
                departs++;
                if (l.Cause == MarqueDAnticipation.Evidente) evidentes++;
            }
        return ((double)departs / tirages, (double)evidentes / tirages);
    }

    /// <summary>
    /// La même mise, B5 posé dans la photo en (u ; v) au millimètre près. Les fichiers de situation sont lus au
    /// centimètre (MiseEnPlace.Repere) : les places à trois décimales du programme (test de sens 4, S56) ne s'y écrivent
    /// pas ; elles se posent ici, sur la photo, sans toucher au poste ni aux rôles.
    /// </summary>
    private static Mise AuMillimetre(Mise m, string equipe, int numero, double u, double v) => m with
    {
        Photo = m.Photo with { Joueurs = m.Photo.Joueurs.Select(j => j.Equipe == equipe && j.Numero == numero ? j with { X = u - 52.5, Y = -v } : j).ToArray() },
    };

    // ------------------------------------------------------------------ R104 : les nombres de S55 et de S56

    [Fact(DisplayName = "R104, S55 (programme, places du 2026-12-14) : notes sans bruit de A7 que lit B5 : passe au sol vers A10 0,0653 ; conduite dans l'axe 0,0402 ; conduites de côté 0,0367 ; temporisation 0,0295 ; avance 0,0251. B5 en (54 ; 3) : rencontre de A10 en (56,01 ; 0), à 16,01 m du ballon ; retard à la coupe 0,540 s (0,460 s à 90 d'anticipation), candidat ; point de coupe C = (53,96 ; 0) (point Q_11), en amont de la rencontre")]
    public void R104_S55_NotesEtRetard()
    {
        Mise m = Poser("s55");
        IReadOnlyList<NoteDOption> notes = m.Notes("A", 7);
        Assert.Equal(new[] { "passe_sol", "conduite_but", "conduite_droite", "conduite_gauche", "temporisation" }, notes.Select(n => n.Option));
        foreach ((string option, int? partenaire, double note) in new (string, int?, double)[]
            { ("passe_sol", 10, 0.0653), ("conduite_but", null, 0.0402), ("conduite_droite", null, 0.0367), ("conduite_gauche", null, 0.0367), ("temporisation", null, 0.0295) })
            Assert.Equal(note, Option(notes, option, partenaire).Note, 4);
        Assert.Equal(0.0251, notes[0].Note - notes.Skip(1).Max(n => n.Note), 4);

        (double retard, double reaction, bool candidat) = m.Decision.RetardDeLecture(m.Photo, m.Joueur("A", 7), m.Joueur("B", 5), 10);
        Assert.Equal((0.540, 0.7, true), (Math.Round(retard, 3), Math.Round(reaction, 9), candidat));
        CoupeLue c = m.Decision.Coupe(m.Photo, m.Joueur("A", 7), m.Joueur("B", 5), 10)!;
        Assert.Equal((56.01, 0.0, 16.01), (Math.Round(c.WU, 2), Math.Round(c.WV, 2), Math.Round(c.WS, 2)));
        Assert.Equal((53.96, 0.0), (Math.Round(c.C!.Value.U, 2), Math.Round(c.C!.Value.V, 2)));
        Mise fort = Poser("s55-fort");
        (retard, reaction, candidat) = fort.Decision.RetardDeLecture(fort.Photo, fort.Joueur("A", 7), fort.Joueur("B", 5), 10);
        Assert.Equal((0.460, 0.62, true), (Math.Round(retard, 3), Math.Round(reaction, 9), candidat));
    }

    [Fact(DisplayName = "R104, S56 (programme, places du 2026-12-14) : B5, à 0 d'anticipation en (54 ; 1,464), n'a que 0,182 s de retard : la passe vers A10 tombe à 0,0382, sous la conduite dans l'axe (0,0402) ; candidat (réaction 0,8 s), point de coupe (52,88 ; 0) (Q_10). Variante « fort » (100, en (54 ; 1,987)) : retard 0,182 s, passe 0,038. Le fichier, lu au centimètre (54 ; 1,46) : retard 0,180 s, passe 0,0377, toujours sous la conduite")]
    public void R104_S56_NotesEtRetard()
    {
        Mise m = AuMillimetre(Poser("s56"), "B", 5, 54, 1.464);
        IReadOnlyList<NoteDOption> notes = m.Notes("A", 7);
        Assert.Equal(0.0382, Option(notes, "passe_sol", 10).Note, 4);
        Assert.Equal(0.0402, Option(notes, "conduite_but").Note, 4);
        (double retard, double reaction, bool candidat) = m.Decision.RetardDeLecture(m.Photo, m.Joueur("A", 7), m.Joueur("B", 5), 10);
        Assert.Equal((0.182, 0.8, true), (Math.Round(retard, 3), Math.Round(reaction, 9), candidat));
        CoupeLue c = m.Decision.Coupe(m.Photo, m.Joueur("A", 7), m.Joueur("B", 5), 10)!;
        Assert.Equal((52.88, 0.0, 56.01), (Math.Round(c.C!.Value.U, 2), Math.Round(c.C!.Value.V, 2), Math.Round(c.WU, 2)));

        Mise fort = AuMillimetre(Poser("s56-fort"), "B", 5, 54, 1.987);
        Assert.Equal(0.0382, Option(fort.Notes("A", 7), "passe_sol", 10).Note, 3);
        (retard, reaction, candidat) = fort.Decision.RetardDeLecture(fort.Photo, fort.Joueur("A", 7), fort.Joueur("B", 5), 10);
        Assert.Equal((0.182, 0.6, true), (Math.Round(retard, 3), Math.Round(reaction, 9), candidat));

        // Constat du moteur : le fichier ne garde que le centimètre.
        Mise fichier = Poser("s56");
        Assert.Equal(0.0377, Option(fichier.Notes("A", 7), "passe_sol", 10).Note, 4);
        Assert.Equal(0.180, Math.Round(fichier.Decision.RetardDeLecture(fichier.Photo, fichier.Joueur("A", 7), fichier.Joueur("B", 5), 10).Retard, 3));
    }

    [Fact(DisplayName = "R104, la chance de partir à la lecture du pas 1 (programme, 40 000 lectures avec le hasard du Noyau) : S55 0,6225 dont 0,6027 « évidente » ; S55 « fort » 1 ; S56 (54 ; 1,464) 0,0217 dont 0,0102 « évidente » et 0,0116 « intuition » ; S56 « fort » 0. À 0,01 près pour S55, 0,003 près pour S56")]
    public void R104_LaChanceDePartir()
    {
        (double part, double evidente) = PartDeDeparts(Poser("s55"), 5, 40000);
        Assert.InRange(part, 0.6225 - 0.01, 0.6225 + 0.01);
        Assert.InRange(evidente, 0.6027 - 0.01, 0.6027 + 0.01);
        Assert.Equal((1.0, 1.0), PartDeDeparts(Poser("s55-fort"), 5, 2000));
        (part, evidente) = PartDeDeparts(AuMillimetre(Poser("s56"), "B", 5, 54, 1.464), 5, 40000);
        Assert.InRange(part, 0.0217 - 0.003, 0.0217 + 0.003);
        Assert.InRange(evidente, 0.0102 - 0.003, 0.0102 + 0.003);
        Assert.InRange(part - evidente, 0.0116 - 0.003, 0.0116 + 0.003);
        Assert.Equal((0.0, 0.0), PartDeDeparts(Poser("s56-fort"), 5, 2000));
    }

    // ------------------------------------------------------------------ [1] règle éteinte

    private static Valeur ReferencesAvantLAnticipation() =>
        Valeur.LireJson(File.ReadAllText(Path.Combine(Depot.Racine, "tests", "references", "empreintes-avant-anticipation.json")));

    [Fact(DisplayName = "Anticipation [1], règle éteinte, situations : avec MoteurAgents.SansAnticipation (hors du fichier de réglages), les 80 situations d'avant la tâche retrouvent exactement leur empreinte d'avant (tests/references/empreintes-avant-anticipation.json, relevées avant le code)")]
    public void Anticipation_1_RegleEteinte_Situations()
    {
        var donnees = new DonneesDuJeu(Depot.Racine);
        Valeur situations = ReferencesAvantLAnticipation().Chercher("situations")!;
        Assert.Equal(80, situations.Champs.Count);
        var ecarts = new List<string>();
        foreach (Champ c in situations.Champs)
        {
            EntreeDuMatch entree = CommandeSituation.Entree(donnees, Moteur(), donnees.LireSituation(c.Nom), 1);
            string obtenue = ((Fin)JournalDuMatch.Jouer(MoteurSansAnticipation(), entree).Last().Ligne).Empreinte;
            if (obtenue != c.Valeur.EnTexte()) ecarts.Add($"{c.Nom} : {c.Valeur.EnTexte()} attendue, {obtenue} obtenue");
        }
        Assert.True(ecarts.Count == 0, "Situations changées avec la règle éteinte : " + string.Join(" ; ", ecarts));
    }

    [Theory(DisplayName = "Anticipation [1], règle éteinte, matchs : avec MoteurAgents.SansAnticipation, les matchs des graines 1, 42, 43, 2026 et 18 retrouvent exactement l'empreinte d'avant la tâche (b26e.c395.8c36 pour la graine 42, 1387.191d.1fbc pour la 18) ; avec la règle, le match 42 en a une autre")]
    [InlineData(1L)]
    [InlineData(42L)]
    [InlineData(43L)]
    [InlineData(2026L)]
    [InlineData(18L)]
    public void Anticipation_1_RegleEteinte_Matchs(long graine)
    {
        string attendue = ReferencesAvantLAnticipation().Chercher("graines")!.Chercher(graine.ToString(Invariant))!.EnTexte();
        if (graine == 42) Assert.Equal("b26e.c395.8c36", attendue);
        if (graine == 18) Assert.Equal("1387.191d.1fbc", attendue);
        EntreeDuMatch entree = PreparationDuMatch.Preparer(Depot.Racine, "agents", "base").Entree(graine, false);
        Assert.Equal(attendue, ((Fin)JournalDuMatch.Jouer(MoteurSansAnticipation(), entree).Last().Ligne).Empreinte);
        if (graine == 42) Assert.NotEqual(attendue, ((Fin)JournalDuMatch.Jouer(Moteur(), entree).Last().Ligne).Empreinte);
    }

    [Fact(DisplayName = "Anticipation, l'interrupteur : le moteur du jeu n'éteint jamais la règle (MoteurAgents.SansAnticipation est faux tant qu'un test ne le règle pas) ; « anticipation » porte le même nom dans Données et dans le moteur ; une règle inconnue dans « regles_eteintes » est refusée en français")]
    public void Anticipation_LInterrupteur()
    {
        Assert.False(Moteur().SansAnticipation);
        Assert.Null(Moteur().TiragesDeLaPremiereLecture);
        Assert.Equal(LectureDesSituations.ReglesQuOnPeutEteindre, MoteurAgents.ReglesQuOnPeutEteindre);
        Assert.Contains(MoteurAgents.RegleAnticipation, LectureDesSituations.ReglesQuOnPeutEteindre);
        Assert.Contains("anticipation", ListeDActions.MotifsEtape2Construits);

        string racine = CommeS55(5, "{}", "\"regles_eteintes\": [\"anticipations\"]", Poste("A", 10, 59.21, 0), Poste("B", 5, 59.21, 5));
        ErreurDeDonnees e = Assert.Throws<ErreurDeDonnees>(() => new DonneesDuJeu(racine).LireSituation("essai"));
        Assert.Contains("« anticipations » n'est pas une règle qu'une situation peut éteindre", e.Message);
        Assert.Contains("axe_retouche_du_14, anticipation", e.Message);
    }

    // ------------------------------------------------------------------ [2] pas de départ sans lecture

    [Fact(DisplayName = "Anticipation [2], pas de départ sans lecture : S55, variante « sans-anticipation » (la règle éteinte par le fichier), vingt graines : B5 n'a jamais le motif anticipation, le journal n'a aucun événement « anticipation », et A7 passe à A10 au pas 2")]
    public void Anticipation_2_SansLecture()
    {
        for (long graine = 1; graine <= 20; graine++)
        {
            var lignes = JouerAvec(Moteur(), "s55-sans-anticipation", graine);
            Assert.All(Trames(lignes).Skip(1), t => Assert.NotEqual("anticipation", MotifNu(t, "B", 5)));
            Assert.Empty(Anticipations(lignes));
            Evenement passe = PremierGeste(lignes)!;
            Assert.Equal(("passe", 2L, "10"), (passe.Genre, passe.Pas, Champ(passe, "vise")));
        }
    }

    // ------------------------------------------------------------------ [3] départ avant la frappe

    [Fact(DisplayName = "Anticipation [3], départ avant la frappe : S55, vingt graines : A7 passe au sol à A10 au pas 2 sur toute graine ; quand B5 part, son motif anticipation apparaît au pas 1, AVANT la ligne « passe » (pas 2), et il a bougé de 5 cm au pas 1 (depuis sa place du 2026-12-14, (54 ; 3)) ; il part sur 8 à 17 graines (programme : 12,5 attendues) ; variante « fort » (90 d'anticipation) : 20 sur 20")]
    public void Anticipation_3_DepartAvantLaFrappe()
    {
        int departs = 0;
        for (long graine = 1; graine <= 20; graine++)
        {
            var lignes = JouerAvec(Moteur(), "s55", graine);
            Trame[] t = Trames(lignes);
            Evenement passe = PremierGeste(lignes)!;
            Assert.Equal(("passe", 2L, "10", "\"sol\""), (passe.Genre, passe.Pas, Champ(passe, "vise"), Champ(passe, "trajectoire")));
            if (MotifNu(t[1], "B", 5) != "anticipation")
            {
                Assert.Empty(Anticipations(lignes).Where(e => e.Pas == 1));
                continue;
            }
            departs++;
            Assert.Equal("anticipation", MotifNu(t[2], "B", 5));
            (double u, double v) = Ou(t[1], "B", 5);
            Assert.Equal(0.05, Math.Sqrt((u - 54.0) * (u - 54.0) + (v - 3.0) * (v - 3.0)), 2);
            Evenement a = Assert.Single(Anticipations(lignes), e => e.Pas == 1);
            Assert.Equal((5, "B", "10"), (a.Joueur!.Value, a.Equipe, Champ(a, "receveur")));
        }
        Assert.InRange(departs, 8, 17);

        for (long graine = 1; graine <= 20; graine++)
            Assert.Equal("anticipation", MotifNu(Trames(JouerAvec(Moteur(), "s55-fort", graine))[1], "B", 5));
    }

    // ------------------------------------------------------------------ [4] sens de l'attribut

    [Fact(DisplayName = "Anticipation [4], sens de l'attribut, à retard égal (tour 4, point (d) ; places du 2026-12-14, programme) : B5 posé au millimètre là où son retard vaut 0,182 s et où il est candidat à la coupe, (54 ; 1,464) à 0 d'anticipation, (54 ; 1,677) à 50, (54 ; 1,987) à 100 : mêmes notes de A7 (passe à 0,038), et la chance de partir ne monte jamais quand l'attribut monte : 0,0217 ; 0,0128 ; 0 (40 000 lectures, à 0,003 près)")]
    public void Anticipation_4_SensDeLAttribut()
    {
        var parts = new List<double>();
        foreach ((int niveau, double v, double attendue) in new[] { (0, 1.464, 0.0217), (50, 1.677, 0.0128), (100, 1.987, 0.0) })
        {
            // Posé d'abord au centimètre par le fichier, puis au millimètre sur la photo (voir AuMillimetre).
            Mise m = AuMillimetre(Poser("essai", CommeS55(40, "{ \"qualite_decision\": 100 }", null, Poste("A", 10, 59.21, 0), Poste("B", 5, 54, v, Anticipation(niveau)))), "B", 5, 54, v);
            (double retard, _, bool candidat) = m.Decision.RetardDeLecture(m.Photo, m.Joueur("A", 7), m.Joueur("B", 5), 10);
            Assert.InRange(retard, 0.181, 0.184);
            Assert.True(candidat);
            Assert.Equal(0.0382, Option(m.Notes("A", 7), "passe_sol", 10).Note, 3);
            double part = PartDeDeparts(m, 5, 40000).Part;
            Assert.InRange(part, attendue - 0.003, attendue + 0.003);
            parts.Add(part);
        }
        Assert.True(parts[0] > parts[1] && parts[1] > parts[2] && parts[2] == 0.0, $"Chances de partir à 0, 50, 100 : {string.Join(" ; ", parts)}.");
    }

    // ------------------------------------------------------------------ [5] juste

    [Fact(DisplayName = "Anticipation [5], juste, S55 « fort », graine 1 : la Physique voit A7 frapper la passe attendue au pas 2 ; l'événement « anticipation » est daté du pas 1, joueur B5, position (54 ; 3), receveur 10, cause « evidente », point de coupe (53,96 ; 0) (programme : point Q_11), issue « juste », écrit quand la passe prend fin (pas_fin : le pas qui suit le contrôle)")]
    public void Anticipation_5_Juste_S55()
    {
        var lignes = JouerAvec(Moteur(), "s55-fort");
        Evenement a = Assert.Single(Anticipations(lignes), e => e.Pas == 1);
        Assert.Equal((5, "B", "juste", "10", "\"evidente\""), (a.Joueur!.Value, a.Equipe, a.Issue, Champ(a, "receveur"), Champ(a, "cause")));
        Assert.Equal(new PointCm(150, -300), a.Position);
        // (53,96 ; 0) dans le repère de A, soit x = 1,46 m dans le repère du terrain.
        Assert.Equal("[1.46,0.00]", Champ(a, "point_vise").Replace(" ", ""));
        Evenement passe = PremierGeste(lignes)!;
        Assert.Equal(passe.ChampPropre("pas_fin")!.EnEntier() + 1, a.ChampPropre("pas_fin")!.EnEntier());
        // La ligne est écrite au pas de la chute, parmi les lignes de ce pas (contrat de 6.3) : après la trame du pas d'avant.
        int rang = lignes.IndexOf(a);
        Assert.Equal(a.ChampPropre("pas_fin")!.EnEntier() - 1, lignes.Take(rang).OfType<Trame>().Last().Pas);
    }

    [Fact(DisplayName = "Anticipation [5], juste, R105 « reste de réaction nul » : B5 posté en (55,5 ; 3), plus près du passeur que le receveur, lit la passe (tirages imposés), part au pas 1 ; A7 passe au pas 2 ; B5 a le motif interception dès le pas 3, et non au pas 9 (2 + 7 pas de réaction), et coupe la passe au pas 11 ; la même scène, règle éteinte : aucun motif interception de B5 avant le pas 9, le receveur contrôle")]
    public void Anticipation_5_Juste_ResteDeReactionNul()
    {
        string racine = CommeS55(30, "{ \"qualite_decision\": 100 }", null, Poste("A", 10, 59.21, 0), Poste("B", 5, 55.5, 3));
        Mise m = Poser("essai", racine);
        Assert.True(m.Decision.RetardDeLecture(m.Photo, m.Joueur("A", 7), m.Joueur("B", 5), 10).Candidat);

        var avec = JouerAvec(new MoteurAgents(Moteurs.ReglagesTactiquesNonLus) { TiragesDeLaPremiereLecture = TiragesPasseEvidente }, "essai", 1, racine);
        Trame[] t = Trames(avec);
        Evenement passe = PremierGeste(avec)!;
        Assert.Equal(("passe", 2L, "10"), (passe.Genre, passe.Pas, Champ(passe, "vise")));
        Assert.Equal(("anticipation", "anticipation", "interception"), (MotifNu(t[1], "B", 5), MotifNu(t[2], "B", 5), MotifNu(t[3], "B", 5)));
        Assert.Equal("juste", Assert.Single(Anticipations(avec), e => e.Pas == 1).Issue);
        // Il tente : un contrôle de B5, de nature « interception », clôt la passe.
        Evenement controle = avec.OfType<Evenement>().First(e => e.Genre == "controle");
        Assert.Equal((5, "B", "\"interception\""), (controle.Joueur!.Value, controle.Equipe, Champ(controle, "nature")));
        // Il n'est pas « surpris » (R58) : la passe attendue ne lui coûte aucun reste de réaction.
        Assert.Equal((11L, "0.0000"), (controle.Pas, Champ(controle, "surprise")));

        var sans = JouerAvec(MoteurSansAnticipation(), "essai", 1, racine);
        Trame[] s = Trames(sans);
        Assert.Equal(("passe", 2L), (PremierGeste(sans)!.Genre, PremierGeste(sans)!.Pas));
        for (int pas = 1; pas < 9; pas++) Assert.NotEqual("interception", MotifNu(s[pas], "B", 5));
        // Constat du moteur sur cette scène : sans le départ, c'est le receveur qui contrôle la passe (pas 13).
        Evenement recu = sans.OfType<Evenement>().First(e => e.Genre == "controle");
        Assert.Equal((10, "A", "\"reception\""), (recu.Joueur!.Value, recu.Equipe, Champ(recu, "nature")));
    }

    // ------------------------------------------------------------------ [6] fausse

    /// <summary>
    /// S56 avec A10 au statut « fige » : la scène que le programme de calcul joue (receveur immobile). Dans S56 telle
    /// qu'écrite (A10 libre), A10 se démarque dès le pas 1 (R27 : B5 est dans son rayon de liberté), A7 vise devant lui
    /// et PASSE au pas 2 sur toute graine : la passe vient, l'anticipation est juste. Écart signalé dans le rapport du
    /// 2026-12-14 ; en attendant, la « fausse » se montre ici.
    /// </summary>
    private static string S56ReceveurFige() =>
        CommeS55(40, "{ \"qualite_decision\": 100 }", null, Joueur("A", 10, "fige", "[59.21, 0]"), Poste("B", 5, 54, 1.464, Anticipation(0)));

    [Fact(DisplayName = "Anticipation [6], fausse, S56 receveur figé (A10 au statut « fige », comme le programme ; voir S56ReceveurFige), tirages imposés pour que B5 parte : A7 conduit au pas 2 et ne passe pas ; B5 garde le motif anticipation jusqu'au pas 9 compris (1 + 8 pas de réaction), sans ligne « passe » ; à la fin du pas 9 il est en (52,95 ; 0,10), à 1,72 m de sa place (programme) ; au pas 10 il n'a plus le motif ; l'événement porte l'issue « fausse », le point de coupe (52,88 ; 0), pas_fin 10")]
    public void Anticipation_6_Fausse_S56()
    {
        string racine = S56ReceveurFige();
        var lignes = JouerAvec(new MoteurAgents(Moteurs.ReglagesTactiquesNonLus) { TiragesDeLaPremiereLecture = TiragesPasseEvidente }, "essai", 1, racine);
        Trame[] t = Trames(lignes);
        for (int pas = 1; pas <= 9; pas++) Assert.Equal("anticipation", MotifNu(t[pas], "B", 5));
        Assert.NotEqual("anticipation", MotifNu(t[10], "B", 5));
        Assert.Equal("\"CONDUIRE\"", GesteDe(t[2], "A", 7));
        Assert.DoesNotContain(lignes.OfType<Evenement>(), e => e.Genre == "passe" && e.Pas <= 9);

        (double u9, double v9) = Ou(t[9], "B", 5);
        Assert.Equal((52.95, 0.10), (Math.Round(u9, 2), Math.Round(v9, 2)));
        // Sa place, lue au centimètre : (54 ; 1,46).
        Assert.InRange(Math.Sqrt((u9 - 54.0) * (u9 - 54.0) + (v9 - 1.46) * (v9 - 1.46)), 1.72 - 0.015, 1.72 + 0.015);

        Evenement a = Assert.Single(Anticipations(lignes), e => e.Pas == 1);
        Assert.Equal((5, "B", "fausse", "10", "\"evidente\""), (a.Joueur!.Value, a.Equipe, a.Issue, Champ(a, "receveur"), Champ(a, "cause")));
        Assert.Equal("[0.38,0.00]", Champ(a, "point_vise").Replace(" ", ""));
        Assert.Equal("10", Champ(a, "pas_fin"));
    }

    [Fact(DisplayName = "S56 telle qu'écrite (A10 libre), constat du moteur, écart au programme signalé : A10 se démarque dès le pas 1 (motif « demarquage », R27) et A7 lui passe au sol au pas 2 ; avec les tirages imposés, B5 part au pas 1, la passe attendue vient et l'anticipation est « juste » ; sans eux (graine 1), B5 ne part pas")]
    public void S56_ConstatDuMoteur()
    {
        var lignes = JouerAvec(Moteur(), "s56", 1);
        Trame[] t = Trames(lignes);
        Assert.Equal(("demarquage", "\"PASSER\""), (MotifNu(t[1], "A", 10), GesteDe(t[2], "A", 7)));
        Assert.Empty(Anticipations(lignes));
        var imposes = JouerAvec(new MoteurAgents(Moteurs.ReglagesTactiquesNonLus) { TiragesDeLaPremiereLecture = TiragesPasseEvidente }, "s56");
        Assert.Equal("juste", Assert.Single(Anticipations(imposes)).Issue);
    }

    [Fact(DisplayName = "R104, l'intuition (tirages imposés, S56) : la passe lue en tête avec une avance sous le seuil (0,0015) : B5 part si U_i est sous lecture.chance_intuition (0,05), cause « intuition » ; il ne part pas si U_i est au-dessus ; une conduite lue en tête : il ne part pas, quel que soit U_i")]
    public void R104_LIntuition()
    {
        string? Cause(params double[] tirages)
        {
            Mise m = Poser("s56");
            m.Decision.TiragesDeLaPremiereLecture = tirages;
            LectureDUnDefenseur? l = m.Decision.LecturesDuPas(m.Photo, Hasard.Flux(1, MoteurAgents.FluxDecision)).SingleOrDefault(x => x.Numero == 5);
            return l?.Cause;
        }
        // Passe 0,0377 (fichier lu au centimètre) + 0,2 × 0,02 = 0,0417 ; conduite dans l'axe 0,0402 (tirage 0,5 : note exacte) : avance 0,0015.
        Assert.Equal("intuition", Cause(0.6, 0.5, 0.5, 0.5, 0.5, 0.01));
        Assert.Null(Cause(0.6, 0.5, 0.5, 0.5, 0.5, 0.06));
        Assert.Equal("evidente", Cause(0.99, 0.01, 0.01, 0.01, 0.01, 0.99));
        Assert.Null(Cause(0.5, 0.5, 0.5, 0.5, 0.5, 0.0));
    }

    // ------------------------------------------------------------------ [7] déjà à l'heure, trop loin

    [Theory(DisplayName = "Anticipation [7], déjà à l'heure, trop loin (programme, places du 2026-12-14) : B5 en (54 ; 1), à 1 m de la ligne (retard à la coupe −0,378 s : R57 l'enverra après la frappe) ou en (54 ; 8) (retard à la coupe 1,384 s, au-dessus de sa réaction) : il n'est pas candidat ; aucune lecture, aucun tirage dans le flux « decision », aucun départ sur vingt graines")]
    [InlineData(1.0, -0.378)]
    [InlineData(8.0, 1.384)]
    public void Anticipation_7_DejaALHeureOuTropLoin(double v, double retardAttendu)
    {
        string racine = CommeS55(12, "{}", null, Poste("A", 10, 59.21, 0), Poste("B", 5, 54, v));
        Mise m = Poser("essai", racine);
        (double retard, _, bool candidat) = m.Decision.RetardDeLecture(m.Photo, m.Joueur("A", 7), m.Joueur("B", 5), 10);
        Assert.Equal((retardAttendu, false), (Math.Round(retard, 3), candidat));

        Hasard flux = Hasard.Flux(1, MoteurAgents.FluxDecision), temoin = Hasard.Flux(1, MoteurAgents.FluxDecision);
        Assert.Empty(m.Decision.LecturesDuPas(m.Photo, flux));
        Mise autre = Poser("essai", racine);
        autre.Decision.Preparer(autre.Photo, flux, out _, out IReadOnlyList<AnnonceDAnticipation> annonces);
        Assert.Empty(annonces);
        Assert.Equal(temoin.Unite(), flux.Unite());

        for (long graine = 1; graine <= 20; graine++)
        {
            var lignes = JouerAvec(Moteur(), "essai", graine, racine);
            Assert.All(Trames(lignes).Skip(1).Take(2), t => Assert.NotEqual("anticipation", MotifNu(t, "B", 5)));
        }
    }

    // ------------------------------------------------------------------ [8] réglages

    [Fact(DisplayName = "Réglages : les trois valeurs lecture.* sont dans agents.json (0,02 ; 0,02 ; 0,05, les valeurs de départ de la spécification) avec leur mention « SANS SOURCE » et leur point (64, 66, 67) ; le moteur les demande avant l'en-tête (aucune dans reglages_moteur_non_lus)")]
    public void Reglages_LesTroisValeursDeLecture()
    {
        Assert.Equal(new[] { "lecture.ecart_evident", "lecture.bruit", "lecture.chance_intuition" }, ReglagesDeLaLecture.Lus);
        ReglagesLus lus = new DonneesDuJeu(Depot.Racine).LireReglages("agents", NomsDesReglages.Tous);
        foreach ((string nom, double valeur, string point) in new[] { ("lecture.ecart_evident", 0.02, "64"), ("lecture.bruit", 0.02, "66"), ("lecture.chance_intuition", 0.05, "67") })
        {
            Assert.Contains(nom, NomsDesReglages.Tous);
            var v = lus.Valeurs.Single(x => x.Nom == nom);
            Assert.Equal(valeur, v.Valeur);
            Assert.StartsWith($"SANS SOURCE, point {point}.", v.Mecanisme);
        }
        Entete e = JouerAvec(Moteur(), "s55").OfType<Entete>().Single();
        Assert.DoesNotContain(e.Facultatifs.ReglagesMoteurNonLus!, n => n.StartsWith("lecture.", StringComparison.Ordinal));
    }

    [Theory(DisplayName = "Anticipation [8], réglages refusés : lecture.bruit ou lecture.ecart_evident négatifs, lecture.chance_intuition hors de 0 à 1 : la situation est refusée avant de jouer, en français, en nommant la clé et le fichier")]
    [InlineData("lecture.bruit", "-0.01")]
    [InlineData("lecture.ecart_evident", "-0.02")]
    [InlineData("lecture.chance_intuition", "-0.1")]
    [InlineData("lecture.chance_intuition", "1.5")]
    public void Anticipation_8_ReglagesRefuses(string nom, string valeur)
    {
        string racine = CommeS55(5, "{}", $"\"reglages\": {{ \"{nom}\": {valeur} }}", Poste("A", 10, 59.21, 0), Poste("B", 5, 59.21, 5));
        ErreurDEntree e = Assert.Throws<ErreurDEntree>(() => JouerAvec(Moteur(), "essai", 1, racine));
        Assert.Contains($"« {nom} »", e.Message);
        Assert.Contains("donnees/reglages/agents.json", e.Message);
    }

    [Fact(DisplayName = "R104, les valeurs à zéro : lecture.bruit à 0, tout défenseur lit juste : B5 (50 d'anticipation) part sur les vingt graines de S55 ; lecture.ecart_evident à 1 et lecture.chance_intuition à 0 : aucune passe n'est évidente, aucune intuition, il ne part sur aucune")]
    public void R104_LesValeursAZero()
    {
        string juste = CommeS55(4, "{}", "\"reglages\": { \"lecture.bruit\": 0 }", Poste("A", 10, 59.21, 0), Poste("B", 5, 54, 3));
        string jamais = CommeS55(4, "{}", "\"reglages\": { \"lecture.ecart_evident\": 1, \"lecture.chance_intuition\": 0 }", Poste("A", 10, 59.21, 0), Poste("B", 5, 54, 3));
        for (long graine = 1; graine <= 20; graine++)
        {
            Assert.Equal("anticipation", MotifNu(Trames(JouerAvec(Moteur(), "essai", graine, juste))[1], "B", 5));
            Assert.NotEqual("anticipation", MotifNu(Trames(JouerAvec(Moteur(), "essai", graine, jamais))[1], "B", 5));
        }
    }

    // ------------------------------------------------------------------ R104 : qui lit, un seul, passe lobée

    [Fact(DisplayName = "R104, un seul par lecture : deux défenseurs à 100 d'anticipation, B5 en (54 ; 3) et B6 en (54 ; −3), même retard à la coupe : seul B5, le plus petit numéro, part ; B6 placé un peu plus près (54 ; −2,8), plus petit retard : c'est lui qui part. B3 et B4, loin derrière, ne servent qu'à tenir A10 hors de position de hors-jeu")]
    public void R104_UnSeulParLecture()
    {
        foreach ((double vDeB6, int parti, int reste) in new[] { (-3.0, 5, 6), (-2.8, 6, 5) })
        {
            string racine = CommeS55(6, "{}", null, Poste("A", 10, 59.21, 0), Poste("B", 3, 66, -25), Poste("B", 4, 66, 25),
                Poste("B", 5, 54, 3, Anticipation(100)), Poste("B", 6, 54, vDeB6, Anticipation(100)));
            var lignes = JouerAvec(Moteur(), "essai", 1, racine);
            Trame t1 = Trames(lignes)[1];
            Assert.Equal("anticipation", MotifNu(t1, "B", parti));
            Assert.NotEqual("anticipation", MotifNu(t1, "B", reste));
            // Tous deux lisent la passe évidente (ils lisent juste) ; la règle de départage seule en retient un.
            Mise m = Poser("essai", racine);
            Assert.Equal(new[] { "evidente", "evidente" }, m.Decision.LecturesDuPas(m.Photo, Hasard.Flux(1, MoteurAgents.FluxDecision)).Select(l => l.Cause));
        }
    }

    [Fact(DisplayName = "R104, R105, un seul à la fois par équipe (tour 4, point (a)) : tant que B5 porte la marque, aucun autre joueur de B ne lit ni ne tire : sur la photo du pas suivant, avec la marque de B5, la préparation ne tire rien dans le flux « decision » et B6, pourtant candidat, ne part pas")]
    public void R104_UnSeulALaFois()
    {
        string racine = CommeS55(6, "{}", null, Poste("A", 10, 59.21, 0), Poste("B", 3, 66, -25), Poste("B", 4, 66, 25),
            Poste("B", 5, 54, 3, Anticipation(100)), Poste("B", 6, 54, -3, Anticipation(100)));
        Mise m = Poser("essai", racine);
        Hasard flux = Hasard.Flux(1, MoteurAgents.FluxDecision);
        m.Decision.Preparer(m.Photo, flux, out _, out IReadOnlyList<AnnonceDAnticipation> annonces);
        AnticipationVue marque = Assert.Single(annonces).Marque!;
        Assert.Equal((5, 7, 10, 1L, 7L, "evidente"), (marque.Numero, marque.NumeroDuPorteur, marque.NumeroDuReceveur, marque.Pas, marque.DernierPas, marque.Cause));

        // Le pas de décision suivant de A7 (pas 7) : la lecture aurait lieu au pas 6, sur la photo du pas 5.
        Hasard apres = Hasard.Flux(2, MoteurAgents.FluxDecision), temoin = Hasard.Flux(2, MoteurAgents.FluxDecision);
        PhotoDeLInstant photo = m.Photo with { Pas = 5, AnticipationDeB = marque, Obtention = new ObtentionVue(0, m.Joueur("A", 7).X, m.Joueur("A", 7).Y) };
        m.Decision.Preparer(photo, apres, out _, out annonces);
        Assert.Empty(annonces);
        Assert.Equal(temoin.Unite(), apres.Unite());
        Assert.Equal("anticipation", m.Decision.Decider(photo, m.Joueur("B", 5), apres).Deplacement.Motif);
        Assert.NotEqual("anticipation", m.Decision.Decider(photo, m.Joueur("B", 6), apres).Deplacement.Motif);
    }

    [Fact(DisplayName = "R104, une passe lobée n'est jamais anticipée : A10 posté à 25 m (passe au sol et passe lobée toutes deux évaluées), B5 candidat à la coupe en (62 ; 3,5) ; tirages imposés : la passe LOBÉE lue en tête, U_i à 0 : B5 ne part pas ; la passe AU SOL lue en tête : il part")]
    public void R104_UnePasseLobeeNEstJamaisAnticipee()
    {
        string racine = CommeS55(6, "{}", null, Poste("A", 10, 65, 0), Poste("B", 5, 62, 3.5, Anticipation(0)));
        Mise m = Poser("essai", racine);
        IReadOnlyList<NoteDOption> notes = m.Notes("A", 7);
        Assert.Equal(new[] { "passe_sol", "passe_lobee", "conduite_but", "conduite_droite", "conduite_gauche", "temporisation" }, notes.Select(n => n.Option));
        Assert.True(m.Decision.RetardDeLecture(m.Photo, m.Joueur("A", 7), m.Joueur("B", 5), 10).Candidat);

        string? Cause(params double[] tirages)
        {
            Mise x = Poser("essai", racine);
            x.Decision.TiragesDeLaPremiereLecture = tirages;
            return x.Decision.LecturesDuPas(x.Photo, Hasard.Flux(1, MoteurAgents.FluxDecision)).SingleOrDefault(l => l.Numero == 5)?.Cause;
        }
        // Le bruit de B5 (± 0,02) ne suffit pas toujours à renverser l'ordre des notes : le test lit d'abord qui est en tête.
        double sol = notes[0].Note, lobee = notes[1].Note, autres = notes.Skip(2).Max(n => n.Note);
        Assert.True(lobee + 0.0196 > Math.Max(sol, autres) - 0.0196, "La scène ne permet pas de lire la passe lobée en tête : elle est à revoir.");
        Assert.Null(Cause(0.01, 0.99, 0.01, 0.01, 0.01, 0.01, 0.0));
        Assert.True(sol + 0.0196 > Math.Max(lobee, autres) - 0.0196, "La scène ne permet pas de lire la passe au sol en tête : elle est à revoir.");
        Assert.NotNull(Cause(0.99, 0.01, 0.01, 0.01, 0.01, 0.01, 0.0));
    }

    [Fact(DisplayName = "R104, R105, un joueur en anticipation ne couvre pas et le défenseur désigné ne lit pas : B5 en (54 ; 3), B6 en (62 ; 20), B4 en (66 ; 25) (il tient A10 hors de position de hors-jeu) ; B8, posté en (42 ; −5), est désigné sur A7 ; sans lecture, B5 couvre sa place (motif couverture, R79) ; B5 parti en anticipation (tirages imposés), sa cible est son point de coupe, allure 1, et c'est B6 qui couvre, dès ce pas ; B8, désigné, ne tire rien")]
    public void R105_UnJoueurEnAnticipationNeCouvrePas()
    {
        string racine = CommeS55(6, "{}", null, Poste("A", 10, 59.21, 0), Poste("B", 5, 54, 3, Anticipation(0)), Poste("B", 6, 62, 20), Poste("B", 8, 42, -5), Poste("B", 4, 66, 25));
        // Sans flux, personne ne lit : le placement d'avant la tâche.
        Mise sans = Poser("essai", racine);
        Hasard flux = Hasard.Flux(1, MoteurAgents.FluxDecision);
        Assert.Equal("couverture", sans.Decision.Decider(sans.Photo, sans.Joueur("B", 5), flux).Deplacement.Motif);
        Assert.NotEqual("couverture", sans.Decision.Decider(sans.Photo, sans.Joueur("B", 6), flux).Deplacement.Motif);

        Mise avec = Poser("essai", racine);
        IReadOnlyList<LectureDUnDefenseur> lectures = Poser("essai", racine).Decision.LecturesDuPas(avec.Photo, Hasard.Flux(1, MoteurAgents.FluxDecision));
        Assert.DoesNotContain(lectures, l => l.Numero == 8);
        int options = avec.Notes("A", 7).Count;
        // La passe lue au plus haut, tout le reste au plus bas : B5 (bruit ± 0,02) la lit en tête.
        avec = Poser("essai", racine);
        avec.Decision.TiragesDeLaPremiereLecture = Enumerable.Range(0, options + 1).Select(k => k == 0 ? 0.99 : 0.01).ToArray();
        avec.Decision.Preparer(avec.Photo, flux, out IReadOnlyList<AnnonceDeDesignation> designations, out IReadOnlyList<AnnonceDAnticipation> annonces);
        Assert.Equal(8, Assert.Single(designations, d => d.Equipe == "B").Designation!.NumeroDuDefenseur);
        AnticipationVue marque = Assert.Single(annonces).Marque!;
        Assert.Equal(5, marque.Numero);
        Deplacement b5 = avec.Decision.Decider(avec.Photo, avec.Joueur("B", 5), flux).Deplacement;
        Assert.Equal(("anticipation", 1.0, marque.X, marque.Y, false), (b5.Motif, b5.Allure, b5.CibleX, b5.CibleY, b5.SansFreinage));
        Assert.Equal("couverture", avec.Decision.Decider(avec.Photo, avec.Joueur("B", 6), flux).Deplacement.Motif);
    }

    // ------------------------------------------------------------------ R105 : la fin d'une marque, à la Décision

    /// <summary>La marque de B5 dans S56, posée au pas 1 par tirages imposés, et la Décision qui l'a posée.</summary>
    private static (Mise Mise, AnticipationVue Marque) MarqueDeS56()
    {
        Mise m = Poser("s56");
        m.Decision.TiragesDeLaPremiereLecture = TiragesPasseEvidente;
        m.Decision.Preparer(m.Photo, Hasard.Flux(1, MoteurAgents.FluxDecision), out _, out IReadOnlyList<AnnonceDAnticipation> annonces);
        AnnonceDAnticipation a = Assert.Single(annonces);
        Assert.Equal(("B", null, null), (a.Equipe, a.Tombee, a.Issue));
        return (m, a.Marque!);
    }

    private static AnnonceDAnticipation? Suite(Mise m, PhotoDeLInstant photo)
    {
        m.Decision.Preparer(photo, null, out _, out IReadOnlyList<AnnonceDAnticipation> annonces);
        return annonces.SingleOrDefault();
    }

    [Fact(DisplayName = "R105, la marque de B5 dans S56 : posée au pas 1 (L), point de coupe (52,88 ; 0) (en amont de la rencontre de A10), dernier pas 9 (L + 8 pas de réaction à 0 d'anticipation) ; elle tient jusqu'au pas 9 compris, sans rien annoncer ; au pas 10 elle tombe, issue « fausse »")]
    public void R105_Fausse_ALaFinDuPasLPlusN()
    {
        (Mise m, AnticipationVue marque) = MarqueDeS56();
        Assert.Equal((5, 7, 10, "evidente", 1L, 9L, null), (marque.Numero, marque.NumeroDuPorteur, marque.NumeroDuReceveur, marque.Cause, marque.Pas, marque.DernierPas, marque.PasDeLaFrappe));
        Assert.Equal((0.38, 0.0), (Math.Round(marque.X, 2), Math.Round(marque.Y, 2)));
        for (long pas = 2; pas <= 9; pas++)
            Assert.Null(Suite(m, m.Photo with { Pas = pas - 1, AnticipationDeB = marque }));
        AnnonceDAnticipation fin = Suite(m, m.Photo with { Pas = 9, AnticipationDeB = marque })!;
        Assert.Equal(("B", marque, "fausse", null), (fin.Equipe, fin.Tombee, fin.Issue, fin.Marque));
    }

    [Fact(DisplayName = "R105, fins sans attendre (tour 4, point (b)) : avant d'avoir été jugée, la marque tombe avec l'issue « interrompue » si l'équipe de B5 n'est plus sans ballon, si le ballon est mort, ou si B5 est éliminé (R84) ; un joueur éliminé jusqu'au pas d'avant ne l'interrompt pas")]
    public void R105_Interrompue()
    {
        (Mise m, AnticipationVue marque) = MarqueDeS56();
        Assert.Equal("interrompue", Suite(m, m.Photo with { Pas = 2, AnticipationDeB = marque, Possession = "B" })!.Issue);

        (m, marque) = MarqueDeS56();
        Assert.Equal("interrompue", Suite(m, m.Photo with { Pas = 2, AnticipationDeB = marque, Ballon = m.Photo.Ballon with { Etat = BallonSurLeTerrain.Mort } })!.Issue);

        PhotoDeLInstant Elimine(Mise x, AnticipationVue q, long jusquAu) => x.Photo with
        {
            Pas = 2, AnticipationDeB = q,
            Joueurs = x.Photo.Joueurs.Select(j => j.Equipe == "B" && j.Numero == 5 ? j with { ElimineJusquAuPas = jusquAu } : j).ToArray(),
        };
        (m, marque) = MarqueDeS56();
        Assert.Equal("interrompue", Suite(m, Elimine(m, marque, 3))!.Issue);
        (m, marque) = MarqueDeS56();
        Assert.Null(Suite(m, Elimine(m, marque, 2)));
    }

    [Fact(DisplayName = "R105, juste : une fois que la Physique a écrit le pas de la frappe attendue dans la marque, elle tient tant que cette passe est en cours, même au-delà du pas L + N ; elle tombe, issue « juste », quand la frappe n'est plus en cours, ou qu'une autre frappe l'a remplacée, ou sur un changement de possession (l'interception)")]
    public void R105_Juste()
    {
        (Mise m, AnticipationVue marque) = MarqueDeS56();
        AnticipationVue jugee = marque with { PasDeLaFrappe = 7 };
        var passe = new FrappeVue("passe", "A", 7, 7, 10, 6.71, 0.0, "sol");
        Assert.Null(Suite(m, m.Photo with { Pas = 8, AnticipationDeB = jugee, Frappe = passe }));
        Assert.Null(Suite(m, m.Photo with { Pas = 12, AnticipationDeB = jugee, Frappe = passe, Ballon = m.Photo.Ballon with { Etat = BallonSurLeTerrain.Libre } }));
        Assert.Equal("juste", Suite(m, m.Photo with { Pas = 13, AnticipationDeB = jugee, Frappe = null })!.Issue);

        (m, _) = MarqueDeS56();
        Assert.Equal("juste", Suite(m, m.Photo with { Pas = 9, AnticipationDeB = jugee, Frappe = passe with { Pas = 9 } })!.Issue);
        (m, _) = MarqueDeS56();
        Assert.Equal("juste", Suite(m, m.Photo with { Pas = 9, AnticipationDeB = jugee, Frappe = null, Possession = "B" })!.Issue);
    }

    [Fact(DisplayName = "R105, « la passe attendue » (le test de la Physique, un seul exemplaire) : une passe au sol de P dont le partenaire visé est X, et rien d'autre : ni une passe lobée, ni une passe vers un autre, ni un centre, ni la passe d'un autre joueur")]
    public void R105_LaPasseAttendue()
    {
        JoueurSurLeTerrain Joueur(string equipe, int numero) => new() { Equipe = equipe, Numero = numero, Emplacement = numero, EstGardien = false, Qualites = Valeur.ObjetVide, Ecarts = Valeur.ObjetVide };
        JoueurSurLeTerrain b5 = Joueur("B", 5), a7 = Joueur("A", 7), a10 = Joueur("A", 10), a9 = Joueur("A", 9);
        var marque = new MarqueDAnticipation(b5, a7, a10, 4.49, 0.0, MarqueDAnticipation.Evidente, 1, 9, 6.71, -3.08);
        Assert.True(marque.EstLaPasseAttendue(new FrappeEnCours("passe", a7, 2, 0, 0, a10, 6.71, 0, "sol")));
        Assert.False(marque.EstLaPasseAttendue(new FrappeEnCours("passe", a7, 2, 0, 0, a10, 6.71, 0, "lobee")));
        Assert.False(marque.EstLaPasseAttendue(new FrappeEnCours("passe", a7, 2, 0, 0, a9, 6.71, 0, "sol")));
        Assert.False(marque.EstLaPasseAttendue(new FrappeEnCours("centre", a7, 2, 0, 0, null, 6.71, 0, "sol")));
        Assert.False(marque.EstLaPasseAttendue(new FrappeEnCours("passe", a9, 2, 0, 0, a10, 6.71, 0, "sol")));
    }

    [Fact(DisplayName = "R104, « Quand » : la lecture a lieu un pas avant un pas de décision du porteur (pas 1, 6, 11 dans S56 : A7 décide aux pas 2, 7, 12), jamais aux autres pas ; jamais sur une remise en jeu, ni quand le ballon n'est pas tenu, ni devant le gardien provisoire")]
    public void R104_Quand()
    {
        var pasDeLecture = new List<long>();
        for (long pas = 1; pas <= 12; pas++)
        {
            Mise m = Poser("s56");
            PhotoDeLInstant photo = m.Photo with { Pas = pas - 1, Obtention = new ObtentionVue(0, m.Joueur("A", 7).X, m.Joueur("A", 7).Y) };
            if (m.Decision.LecturesDuPas(photo, Hasard.Flux(1, MoteurAgents.FluxDecision)).Count > 0 || Tire(m, photo)) pasDeLecture.Add(pas);
        }
        Assert.Equal(new long[] { 1, 6, 11 }, pasDeLecture);

        Mise s = Poser("s56");
        Assert.False(Tire(s, s.Photo with { RemiseAJouer = new RemiseAJouerVue("touche", "A", 7) }));
        s = Poser("s56");
        Assert.False(Tire(s, s.Photo with { Ballon = s.Photo.Ballon with { Etat = BallonSurLeTerrain.Libre } }));

        // Le candidat tire toujours le même nombre de fois : un U par option, puis U_i, qu'il parte ou non.
        static bool Tire(Mise m, PhotoDeLInstant photo)
        {
            Hasard flux = Hasard.Flux(3, MoteurAgents.FluxDecision), temoin = Hasard.Flux(3, MoteurAgents.FluxDecision);
            Mise neuve = Poser("s56");
            neuve.Decision.Preparer(photo, flux, out _, out _);
            double suivant = flux.Unite();
            if (suivant == temoin.Unite()) return false;
            for (int n = 0; n < 5; n++) temoin.Unite();
            Assert.Equal(temoin.Unite(), suivant);
            return true;
        }
    }

    [Fact(DisplayName = "Anticipation, S56 sur cent graines (constat du moteur, pas une cible) : B5 part au pas 1 sur 0 à 6 graines (programme : 2,2 attendues, parfois aucune ; fichier lu au centimètre : 0,0198 par lecture) ; variante « fort » : aucun départ au pas 1. Le receveur figé (scène du programme) : A7 conduit au pas 2 sur toute graine")]
    public void Anticipation_S56_CentGraines()
    {
        int departs = 0;
        string fige = S56ReceveurFige();
        for (long graine = 1; graine <= 100; graine++)
        {
            Trame[] t = Trames(JouerAvec(Moteur(), "s56", graine));
            if (MotifNu(t[1], "B", 5) == "anticipation") departs++;
            Assert.NotEqual("anticipation", MotifNu(Trames(JouerAvec(Moteur(), "s56-fort", graine))[1], "B", 5));
            Assert.Equal("\"CONDUIRE\"", GesteDe(Trames(JouerAvec(Moteur(), "essai", graine, fige))[2], "A", 7));
        }
        Assert.InRange(departs, 0, 6);
    }

    // ------------------------------------------------------------------ [9] à [12], correction du 2026-12-14

    [Fact(DisplayName = "Anticipation [9], derrière le receveur, on ne part pas : S55 variante « derriere » (B5 en (59,21 ; 5), la place du 13) : retard de 2.2f 0,477 s, mais retard à la coupe 1,164 s, au-dessus de sa réaction (programme) : pas candidat, aucun point de coupe avant la rencontre ; aucun tirage de lecture, jamais le motif anticipation sur vingt graines ; A10 contrôle (graine 1)")]
    public void Anticipation_9_DerriereLeReceveur()
    {
        Mise m = Poser("s55-derriere");
        CoupeLue c = m.Decision.Coupe(m.Photo, m.Joueur("A", 7), m.Joueur("B", 5), 10)!;
        Assert.Equal(1.164, Math.Round(c.Retard, 3));
        Assert.Null(c.C);
        Assert.False(m.Decision.RetardDeLecture(m.Photo, m.Joueur("A", 7), m.Joueur("B", 5), 10).Candidat);
        Hasard flux = Hasard.Flux(1, MoteurAgents.FluxDecision), temoin = Hasard.Flux(1, MoteurAgents.FluxDecision);
        m.Decision.Preparer(m.Photo, flux, out _, out IReadOnlyList<AnnonceDAnticipation> annonces);
        Assert.Empty(annonces);
        Assert.Equal(temoin.Unite(), flux.Unite());

        for (long graine = 1; graine <= 20; graine++)
        {
            var lignes = JouerAvec(Moteur(), "s55-derriere", graine);
            Assert.All(Trames(lignes).Skip(1), t => Assert.NotEqual("anticipation", MotifNu(t, "B", 5)));
            Assert.Empty(Anticipations(lignes));
            if (graine == 1)
            {
                Evenement controle = lignes.OfType<Evenement>().First(e => e.Genre == "controle");
                Assert.Equal((10, "A", "\"reception\""), (controle.Joueur!.Value, controle.Equipe, Champ(controle, "nature")));
            }
        }
    }

    [Fact(DisplayName = "Anticipation [10], on coupe devant : S55, graine 1 (B5 part) : l'abscisse du point de coupe C sur la trajectoire (13,96 m) est strictement inférieure à celle de la rencontre prévue de A10 (16,01 m) ; B5 touche le ballon au pas 11, avant le contrôle de A10 dans la variante « sans-anticipation » (pas 13). Aucun test sur le nombre de ballons pris")]
    public void Anticipation_10_OnCoupeDevant()
    {
        Mise m = Poser("s55");
        CoupeLue c = m.Decision.Coupe(m.Photo, m.Joueur("A", 7), m.Joueur("B", 5), 10)!;
        Assert.Equal((13.96, 16.01), (Math.Round(c.C!.Value.S, 2), Math.Round(c.WS, 2)));
        Assert.True(c.C!.Value.S < c.WS);

        var avec = JouerAvec(Moteur(), "s55", 1);
        Evenement a = Assert.Single(Anticipations(avec));
        // Le point visé écrit au journal est bien C : (53,96 ; 0), x = 1,46 m.
        Assert.Equal("[1.46,0.00]", Champ(a, "point_vise").Replace(" ", ""));
        Evenement premier = avec.OfType<Evenement>().First(e => e.Genre == "controle");
        Assert.Equal((5, "B", 11L), (premier.Joueur!.Value, premier.Equipe, premier.Pas));
        Evenement recu = JouerAvec(Moteur(), "s55-sans-anticipation", 1).OfType<Evenement>().First(e => e.Genre == "controle");
        Assert.Equal((10, "A", 13L), (recu.Joueur!.Value, recu.Equipe, recu.Pas));
        Assert.True(premier.Pas < recu.Pas);
    }

    /// <summary>
    /// Une scène dans la zone de danger de B (ballon à 23 m du but) : A7 porteur en (82 ; 0), A10 en (92 ; −4), A9 en
    /// (97 ; 8) ; B5 posté en (90 ; 6), B4 et B6 au fond, en (103 ; 0) et (103 ; 12) (ils tiennent A9 et A10 hors de
    /// position de hors-jeu). B5 y est preneur de A9.
    /// </summary>
    private static string ScenePreneur()
    {
        string racine = CommeS55(10, "{ \"qualite_decision\": 100 }", null, Poste("A", 10, 92, -4), Poste("A", 9, 97, 8), Poste("B", 5, 90, 6), Poste("B", 4, 103, 0), Poste("B", 6, 103, 12));
        string chemin = Path.Combine(racine, "donnees", "situations", "essai.json");
        File.WriteAllText(chemin, File.ReadAllText(chemin).Replace("[40, 0]", "[82, 0]"));
        return racine;
    }

    [Fact(DisplayName = "Anticipation [11], preneur (point 97, À VALIDER PAR RAPHAËL) : en zone de danger, B5, preneur de A9, candidat à la coupe pour A9, lit et peut partir (tirages imposés : marque vers A9) ; posé dans la photo en (90 ; −4), toujours preneur de A9 mais candidat pour A10 seulement, il ne lit pas et ne tire rien")]
    public void Anticipation_11_Preneur()
    {
        string racine = ScenePreneur();
        Mise m = Poser("essai", racine);
        Assert.Equal(("preneur", (int?)9), m.Decision.RoleEnZoneLu(m.Photo, m.Joueur("B", 5)));
        Assert.True(m.Decision.RetardDeLecture(m.Photo, m.Joueur("A", 7), m.Joueur("B", 5), 9).Candidat);
        IReadOnlyList<NoteDOption> notes = m.Notes("A", 7);
        int passeVersA9 = notes.Select((n, k) => (n, k)).Single(x => x.n.Option == "passe_sol" && x.n.Partenaire == 9).k;
        m = Poser("essai", racine);
        m.Decision.TiragesDeLaPremiereLecture = Enumerable.Range(0, notes.Count + 1).Select(k => k == passeVersA9 ? 0.99 : 0.01).ToArray();
        m.Decision.Preparer(m.Photo, Hasard.Flux(1, MoteurAgents.FluxDecision), out _, out IReadOnlyList<AnnonceDAnticipation> annonces);
        AnticipationVue marque = Assert.Single(annonces).Marque!;
        Assert.Equal((5, 9), (marque.Numero, marque.NumeroDuReceveur));

        // Même rôle (la place visée ne change pas), mais candidat pour A10 seulement : rien n'est lu, rien n'est tiré.
        Mise ailleurs = AuMillimetre(Poser("essai", racine), "B", 5, 90, -4);
        Assert.Equal(("preneur", (int?)9), ailleurs.Decision.RoleEnZoneLu(ailleurs.Photo, ailleurs.Joueur("B", 5)));
        Assert.True(ailleurs.Decision.RetardDeLecture(ailleurs.Photo, ailleurs.Joueur("A", 7), ailleurs.Joueur("B", 5), 10).Candidat);
        Assert.False(ailleurs.Decision.RetardDeLecture(ailleurs.Photo, ailleurs.Joueur("A", 7), ailleurs.Joueur("B", 5), 9).Candidat);
        Hasard flux = Hasard.Flux(1, MoteurAgents.FluxDecision), temoin = Hasard.Flux(1, MoteurAgents.FluxDecision);
        ailleurs.Decision.Preparer(ailleurs.Photo, flux, out _, out annonces);
        Assert.Empty(annonces);
        Assert.Equal(temoin.Unite(), flux.Unite());
    }

    [Theory(DisplayName = "Anticipation [12], fin de période : S55 « fort » arrêtée au pas 1 (B5 vient de partir) : une ligne « anticipation » d'issue « interrompue », pas 1, pas_fin 1, juste avant « ballon_mort » de fin de période ; arrêtée au pas 2 (A7 vient de frapper la passe attendue) : issue « juste », pas_fin 2")]
    [InlineData(1, "interrompue")]
    [InlineData(2, "juste")]
    public void Anticipation_12_FinDePeriode(int duree, string issue)
    {
        string racine = Depot.CopieDesDonnees();
        string chemin = Path.Combine(racine, "donnees", "situations", "s55-fort.json");
        File.WriteAllText(chemin, File.ReadAllText(chemin).Replace("\"duree\": 40", $"\"duree\": {duree}"));
        var lignes = JouerAvec(Moteur(), "s55-fort", 1, racine);
        Evenement a = Assert.Single(Anticipations(lignes));
        Assert.Equal((1L, issue, duree.ToString(Invariant)), (a.Pas, a.Issue, Champ(a, "pas_fin")));
        // Les lignes qui la suivent dans le journal (la ligne est datée du pas L, pas du pas où elle est écrite).
        var suite = lignes.Skip(lignes.IndexOf(a) + 1).OfType<Evenement>().Take(2).ToArray();
        Assert.Equal(("ballon_mort", "fin_de_periode"), (suite[0].Genre, suite[1].Genre));
        Assert.Equal(duree, suite[0].Pas);
    }

    [Theory(DisplayName = "Anticipation [12], fin de période, match complet : aucun départ ne disparaît du journal ; chaque pas où un joueur a le motif « anticipation » est couvert par une ligne « anticipation » de ce joueur (pas ≤ ce pas ≤ pas_fin), et chaque ligne commence sur un pas où il a ce motif")]
    [InlineData(42L)]
    [InlineData(18L)]
    public void Anticipation_12_MatchComplet(long graine)
    {
        EntreeDuMatch entree = PreparationDuMatch.Preparer(Depot.Racine, "agents", "base").Entree(graine, false);
        var lignes = JournalDuMatch.Jouer(Moteur(), entree).Select(l => l.Ligne).ToList();
        Evenement[] lues = Anticipations(lignes);
        Assert.NotEmpty(lues);
        var parJoueur = lues.GroupBy(e => (e.Equipe!, e.Joueur!.Value)).ToDictionary(g => g.Key, g => g.Select(e => (e.Pas, Fin: e.ChampPropre("pas_fin")!.EnEntier())).ToList());
        var orphelins = new List<string>();
        foreach (Trame t in Trames(lignes))
            foreach (string equipe in new[] { "A", "B" })
                for (int numero = 1; numero <= 11; numero++)
                {
                    if (MotifNu(t, equipe, numero) != "anticipation") continue;
                    if (!parJoueur.TryGetValue((equipe, numero), out var l) || !l.Any(x => x.Pas <= t.Pas && t.Pas <= x.Fin))
                        orphelins.Add($"{equipe}{numero} au pas {t.Pas}");
                }
        Assert.True(orphelins.Count == 0, "Motif « anticipation » sans ligne au journal : " + string.Join(", ", orphelins.Take(10)));
        Trame[] trames = Trames(lignes);
        foreach (Evenement e in lues)
            Assert.Equal("anticipation", MotifNu(trames.First(t => t.Pas == e.Pas), e.Equipe!, e.Joueur!.Value));
    }
}
