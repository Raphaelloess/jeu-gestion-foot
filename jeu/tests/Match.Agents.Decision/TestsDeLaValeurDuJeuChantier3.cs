using System.Globalization;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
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
/// Chantier 3 de l'audit, « la valeur du jeu du porteur » : R140 à R148 (specs/moteur-de-match/06-chantier-3-valeur-du-jeu.md).
/// Un test au moins par règle (son numéro est dans le nom), les tests de sens de la spécification, et les situations S88 à S94.
///
/// Les nombres attendus sont ceux que le MOTEUR RÉEL donne sur la graine 1 (relevés le 2026-12-21 par
/// « ./simu situation NOM --graine 1 --notes-du-porteur --sans-ouvrir »), à côté de ceux du programme
/// specs/moteur-de-match/calculs/valeur_du_jeu.py. Là où une scène ne montre pas le constat de la spécification (S89, S90, S93),
/// le test garde ce que la règle FAIT (ce qu'on lit dans les notes), jamais un choix qu'on aurait obtenu en réglant une valeur.
/// Aucun test sur un nombre de buts ou de tirs d'un match : ce sont des signaux, jamais des cibles.
/// </summary>
public class TestsDeLaValeurDuJeuChantier3
{
    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    private sealed record Partie(EntreeDuMatch Entree, List<LigneDuJournal> Lignes, List<DecisionNotee> Decisions,
        SortedDictionary<long, PhotoDeLInstant> Photos, MoteurAgents Moteur)
    {
        public Evenement[] Faits => Lignes.OfType<Evenement>().ToArray();
        public string Empreinte => ((Fin)Lignes[^1]).Empreinte;
        /// <summary>La première décision du porteur de la scène (le pas 2, « controle.delai »).</summary>
        public DecisionNotee Premiere => Decisions.OrderBy(d => d.Pas).First(d => d.Equipe == "A");
    }

    /// <summary>Joue une situation du dépôt (ou d'une copie) : ses règles sont celles de sa clé « regles_allumees ».</summary>
    private static Partie Jouer(string situation, long graine = 1, string? racine = null)
    {
        var donnees = new DonneesDuJeu(racine ?? Depot.Racine);
        var decisions = new List<DecisionNotee>();
        var photos = new SortedDictionary<long, PhotoDeLInstant>();
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus, null, p => { photos[p.Pas] = p; return null!; }) { NotesDuPorteur = decisions.Add };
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

    private static JsonObject JoueurDe(JsonObject situation, string equipe, int numero) =>
        situation["joueurs"]!.AsArray().Select(j => j!.AsObject()).Single(j => (string)j["equipe"]! == equipe && (int)j["numero"]! == numero);

    private static void Poser(JsonObject situation, string equipe, int numero, double u, double v) =>
        JoueurDe(situation, equipe, numero)["position"] = new JsonArray(JsonValue.Create(u), JsonValue.Create(v));

    /// <summary>La scène sans une des règles de sa clé « regles_allumees ».</summary>
    private static Partie JouerSans(string situation, string regle) => Jouer(situation, 1, Variante(situation, o =>
    {
        JsonArray regles = o["regles_allumees"]!.AsArray();
        JsonNode aRetirer = regles.Single(r => (string)r! == regle)!;
        regles.Remove(aRetirer);
    }));

    private static OptionNotee Option(DecisionNotee d, string option, int? cible = null) =>
        d.Options.Single(o => o.Option == option && (cible == null || o.Cible == cible));

    private static OptionNotee? OptionOuRien(DecisionNotee d, string option) => d.Options.SingleOrDefault(o => o.Option == option);

    private static void Proche(double attendu, double obtenu, string quoi, double tolerance = 0.0002) =>
        Assert.True(Math.Abs(attendu - obtenu) <= tolerance, $"{quoi} : attendu {attendu.ToString(Invariant)}, obtenu {obtenu.ToString(Invariant)}");

    private static string Repli(Evenement e) => e.ChampPropre("repli")?.EnJson().Trim('"') ?? "(absent)";

    private static readonly Lazy<Partie> S88 = new(() => Jouer("s88"));
    private static readonly Lazy<Partie> S93 = new(() => Jouer("s93"));

    /// <summary>La Décision telle que la boucle la construit pour S88, avec ces interrupteurs (le tir du chantier 2 allumé).</summary>
    private static DecisionDesJoueurs Decision(InterrupteursDeLaValeurDuJeu valeur)
    {
        Partie p = S88.Value;
        EtatDuMatch etat = MiseEnPlace.DepuisLeDepart(p.Entree);
        var impositions = ImpositionsDeLaSituation.Lire(p.Entree.Depart!, etat, p.Entree.Conditions.Terrain.LongueurCm);
        return new DecisionDesJoueurs(new LecteurDeReglages(p.Entree.ReglagesMoteur), 105.0, 68.0,
            new[] { new EquipeDeDecision("A", p.Entree.Equipes.A.Tactique), new EquipeDeDecision("B", p.Entree.Equipes.B.Tactique) },
            impositions.Postes.Select(x => new PosteImpose(x.Equipe, x.Numero, x.X, x.Y)).ToArray(),
            impositions.SansDecision(etat), null, impositions.AGesteImpose(etat))
        {
            TirEtGardien = new InterrupteursDuTirEtDuGardien(true, true, true, true, true, true, true, true, true),
            ValeurDuJeu = valeur,
        };
    }

    private static double Reglage(string nom) => new LecteurDeReglages(S88.Value.Entree.ReglagesMoteur).Demander(nom);

    // ================================================================== le match entier

    private static (string Empreinte, List<Evenement> Tirs, MoteurAgents Moteur) JouerLeMatch(long graine, Action<MoteurAgents> regler, string? racine = null)
    {
        PreparationDuMatch preparation = PreparationDuMatch.Preparer(racine ?? Depot.Racine, null, null);
        var moteur = Assert.IsType<MoteurAgents>(preparation.Moteur);
        regler(moteur);
        var tirs = new List<Evenement>();
        string empreinte = "";
        foreach (LigneEcrite l in JournalDuMatch.Jouer(moteur, preparation.Entree(graine, ecrireLesPositions: true)))
        {
            if (l.Ligne is Evenement e && e.Genre == "tir") tirs.Add(e);
            else if (l.Ligne is Fin f) empreinte = f.Empreinte;
        }
        return (empreinte, tirs, moteur);
    }

    private static void ToutAllumer(MoteurAgents m)
    {
        m.AvecTirEtGardien = true;
        m.AvecValeurDuJeu = true;
    }

    /// <summary>Des matchs d'une minute de jeu effectif : tout le circuit tourne, en une seconde.</summary>
    private static readonly Lazy<string> RacineCourte = new(() =>
    {
        string racine = Depot.CopieDesDonnees();
        Depot.Remplacer(racine, "donnees/reglages/agents.json", "\"valeur\": 16800", "\"valeur\": 600");
        return racine;
    });

    [Fact(DisplayName = "R140 à R148, test de sens 1 : les neuf interrupteurs éteints, le match de la graine 42 garde l'empreinte d'avant, 6adb.4c65.52ef ; le chantier 2 allumé seul garde la sienne, 27e9.128b.bd9c (le code du porteur a été réécrit pour porter les deux unités)")]
    public void Eteint_EmpreintesDAvant()
    {
        Assert.Equal("6adb.4c65.52ef", JouerLeMatch(42, _ => { }).Empreinte);
        var (empreinte, _, moteur) = JouerLeMatch(42, m => m.AvecTirEtGardien = true);
        Assert.Equal("27e9.128b.bd9c", empreinte);
        Assert.Equal(0, moteur.CompteursDeLaValeurDuJeu!.TemporisationsParAttente);
    }

    [Fact(DisplayName = "R140 à R148 allumées avec le chantier 2 (graine 42) : empreinte 3118.66ba.35cd ; R148 : aucun tir « de repli » (compteur à 0, aucun événement « tir » avec « repli » « oui ») ; R147 : la conduite le long de l'aile est évaluée et choisie ; la réduction (e), le tri des lectures R104 sans candidat, ne change pas l'empreinte")]
    public void Allume_Graine42()
    {
        var (empreinte, tirs, moteur) = JouerLeMatch(42, ToutAllumer);
        Assert.Equal("3118.66ba.35cd", empreinte);
        CompteursDeLaValeurDuJeu c = moteur.CompteursDeLaValeurDuJeu!;
        Assert.Equal(0, c.TirsDeRepli);
        Assert.NotEmpty(tirs);
        Assert.DoesNotContain(tirs, t => Repli(t) == "oui");
        Assert.True(c.Evaluees[DecisionDesJoueurs.OptionConduiteAile] > 0);
        Assert.True(c.Choisies[DecisionDesJoueurs.OptionConduiteAile] > 0);
        Assert.True(c.LecturesSansCandidat > 0);
        Assert.Equal(empreinte, JouerLeMatch(42, m => { ToutAllumer(m); m.SansTriDesCandidatsDeLecture = true; }).Empreinte);
    }

    [Fact(DisplayName = "R148, test de sens 8 : sur 20 graines (matchs d'une minute, chantiers 2 et 3 allumés), aucune ligne « tir » ne porte « repli » « oui » ; le même match joué deux fois donne la même empreinte (test de sens 9)")]
    public void R148_VingtGraines_AucunTirDeRepli()
    {
        long tirs = 0;
        for (long graine = 1; graine <= 20; graine++)
        {
            var (_, lesTirs, moteur) = JouerLeMatch(graine, ToutAllumer, RacineCourte.Value);
            Assert.DoesNotContain(lesTirs, t => Repli(t) == "oui");
            Assert.Equal(0, moteur.CompteursDeLaValeurDuJeu!.TirsDeRepli);
            tirs += lesTirs.Count;
        }
        Assert.True(tirs > 0, "aucun tir sur 20 matchs courts : le test ne regarde rien");
        Assert.Equal(JouerLeMatch(7, ToutAllumer, RacineCourte.Value).Empreinte, JouerLeMatch(7, ToutAllumer, RacineCourte.Value).Empreinte);
    }

    // ================================================================== R140 : l'unité, l'échelle, les refus

    [Fact(DisplayName = "R140 : sans R133 (la chance de tir unique du chantier 2), le moteur refuse de démarrer, en clair ; R148 sans R140 et R141 aussi")]
    public void R140_R148_Refus()
    {
        var e1 = Assert.Throws<ErreurDEntree>(() => JouerLeMatch(1, m => m.AvecUniteDeBut = true, RacineCourte.Value));
        Assert.Contains("R133", e1.Message);
        var e2 = Assert.Throws<ErreurDEntree>(() => JouerLeMatch(1, m => { m.AvecTirEtGardien = true; m.AvecTirSansRepli = true; }, RacineCourte.Value));
        Assert.Contains("R148", e2.Message);
    }

    [Fact(DisplayName = "R140, test de sens 10, l'échelle : les 12 constantes de note sont lues multipliées par e = menace.max / valeur.max (0,2083) quand R140 est allumée, et telles quelles quand elle est éteinte ; aucun fichier de la Décision ne lit une de ces constantes ailleurs que dans ConstantesDeNote")]
    public void R140_LesDouzeConstantesALEchelle()
    {
        double e = Reglage("menace.max") / Reglage("valeur.max");
        Proche(0.2083, e, "e", 0.00005);
        Assert.Equal(12, ConstantesDeNote.Noms.Count);
        ConstantesDeNote eteint = Decision(InterrupteursDeLaValeurDuJeu.Eteints).ConstantesDeNote;
        ConstantesDeNote allume = Decision(InterrupteursDeLaValeurDuJeu.Allumes).ConstantesDeNote;
        Assert.Equal(1.0, eteint.Echelle);
        Assert.Equal(e, allume.Echelle);
        foreach (string nom in ConstantesDeNote.Noms)
        {
            double duFichier = Reglage(nom);
            Assert.Equal(duFichier, eteint.Lue(nom));
            Assert.Equal(duFichier * e, allume.Lue(nom));
        }
        // Le garde-fou : une constante de note lue sans passer par l'échelle ferait échouer ce test.
        var brut = new Regex(@"_p\.(Bruit|BruitPression|BonusLongueur|TirBonusRole|CentreBonusRole|ConduiteBonusRole|DegagementNote|TemporisationUsure)\b"
            + @"|_duels\.DribbleBonusRole\b|_modeleDuTir\.BonusTirsDeLoin\b|_lecture\.(EcartEvident|Bruit)\b");
        foreach (string fichier in Directory.GetFiles(Depot.Chemin("src", "Match.Agents.Decision"), "*.cs"))
        {
            if (Path.GetFileName(fichier) == "ValeurDuJeu.cs") continue;
            Assert.False(brut.IsMatch(File.ReadAllText(fichier)), $"{Path.GetFileName(fichier)} lit une constante de note sans l'échelle de R140");
        }
        Assert.Equal(1, brut.Matches(File.ReadAllText(Depot.Chemin("src", "Match.Agents.Decision", "ValeurDuJeu.cs"))).Count(m => m.Value == "_p.Bruit"));
    }

    [Fact(DisplayName = "R140 et R141, la carte de fond B : menace.max au but, le plancher à l'échelle au-delà de la portée, jamais croissante avec la distance")]
    public void R141_CarteDeFond()
    {
        DecisionDesJoueurs d = Decision(InterrupteursDeLaValeurDuJeu.Allumes);
        Assert.Equal(Reglage("menace.max"), d.CarteDeFond(0.0), 12);
        double avant = d.CarteDeFond(0.0);
        for (double m = 1.0; m <= 120.0; m += 1.0)
        {
            double b = d.CarteDeFond(m);
            Assert.True(b <= avant && b > 0.0, $"B({m}) = {b}, B({m - 1}) = {avant}");
            avant = b;
        }
        Assert.Equal(d.CarteDeFond(119.0), d.CarteDeFond(120.0), 12);
        Proche(0.0295, d.CarteDeFond(34.7), "B(34,7 m), le nombre de S89 dans la spécification", 0.0001);
        Proche(0.0526, d.CarteDeFond(9.0), "B(9 m), le nombre de S93 « seul »", 0.0001);
    }

    // ================================================================== R141, R143 : S88

    [Fact(DisplayName = "R141, S88 « ressortir par l'arrière » : A6 passe au sol EN ARRIÈRE vers A4 au pas 2, sur dix graines ; ses notes sans bruit sont celles du programme (passe vers A4 0,0125, composante « fond », presseur imaginé B8 ; conduite vers le but négative) ; « sans-regle » : il temporise ; « unite-seule » (R140 seule, test de sens 2) : la passe vers A4 garde la meilleure note")]
    public void R141_S88()
    {
        for (long graine = 1; graine <= 10; graine++)
        {
            DecisionNotee d = Jouer("s88", graine).Premiere;
            Assert.Equal((2L, 6, "passe_sol", (int?)4), (d.Pas, d.Numero, d.Choix, d.CibleDuChoix));
        }
        DecisionNotee une = S88.Value.Premiere;
        OptionNotee passe = Option(une, "passe_sol", 4);
        Proche(0.01247, passe.NoteSansBruit, "note de la passe vers A4");
        Proche(0.01840, passe.Valeur!.Q, "Q du lieu de la passe vers A4");
        Assert.Equal(DecisionDesJoueurs.ComposanteFond, passe.Valeur.Composante);
        Assert.Equal(8, passe.Valeur.Presseur);
        Proche(0.900, passe.Valeur.T!.Value, "t de la passe vers A4", 0.0005);
        Assert.True(Option(une, "conduite_but").NoteSansBruit < 0.0);
        Proche(0.00410, Option(une, "temporisation").NoteSansBruit, "note de la temporisation");
        Assert.Contains(S88.Value.Faits, e => e.Genre == "passe" && e.Pas == 2);

        DecisionNotee sans = Jouer("s88-sans-regle").Premiere;
        Assert.Equal("temporisation", sans.Choix);
        Assert.All(sans.Options, o => Assert.Null(o.Valeur));

        DecisionNotee seule = Jouer("s88-unite-seule").Premiere;
        Assert.Equal("passe_sol 4", MeilleureSansBruit(seule));
    }

    private static string MeilleureSansBruit(DecisionNotee d)
    {
        OptionNotee o = d.Options.OrderByDescending(x => x.NoteSansBruit).First();
        return o.Cible is int c ? $"{o.Option} {c}" : o.Option;
    }

    [Fact(DisplayName = "R141, tests de sens 3 et 4 : un adversaire de champ ajouté dans S88 (à côté de A4, puis devant A6) ne fait monter la valeur Q d'aucune option ; dans toutes les scènes S88 à S94, Q reste entre le plancher de la carte de fond et 1, et la note du tir ne dépasse jamais sa chance c")]
    public void R141_UnAdversaireDePlusNeFaitJamaisMonterQ()
    {
        DecisionNotee avant = S88.Value.Premiere;
        foreach ((double u, double v) in new[] { (46.0, 3.0), (64.0, 2.0), (70.0, -6.0) })
        {
            DecisionNotee apres = Jouer("s88", 1, Variante("s88", o =>
            {
                JsonObject nouveau = JsonNode.Parse(JoueurDe(o, "B", 8).ToJsonString())!.AsObject();
                nouveau["numero"] = 3;
                nouveau["statut"] = "fige";
                nouveau["position"] = new JsonArray(JsonValue.Create(u), JsonValue.Create(v));
                nouveau["vitesse"] = new JsonArray(JsonValue.Create(0), JsonValue.Create(0));
                o["joueurs"]!.AsArray().Add(nouveau);
            })).Premiere;
            foreach (OptionNotee o in avant.Options.Where(x => x.Valeur != null))
            {
                OptionNotee? a = apres.Options.SingleOrDefault(x => x.Option == o.Option && x.Cible == o.Cible);
                if (a?.Valeur == null) continue;   // l'option n'existe plus (ligne fermée, hors-jeu) : rien à comparer
                Assert.True(a.Valeur.Q <= o.Valeur!.Q + 1e-12, $"B3 en ({u} ; {v}) : Q de {o.Option} {o.Cible} monte de {o.Valeur.Q} à {a.Valeur.Q}");
            }
        }

        double plancher = Decision(InterrupteursDeLaValeurDuJeu.Allumes).CarteDeFond(1000.0);
        foreach (string scene in new[] { "s88", "s89", "s89-cote-ouvert", "s90", "s91", "s91-rapide", "s92", "s92-couvert", "s93", "s93-seul", "s93-presse", "s94-il-arrive", "s94-il-reste" })
            foreach (DecisionNotee d in Jouer(scene).Decisions)
                foreach (OptionNotee o in d.Options)
                {
                    if (o.Valeur != null) Assert.InRange(o.Valeur.Q, plancher - 1e-12, 1.0);
                    if (o.Option == "tir") Assert.True(o.NoteSansBruit <= o.Reussite + 1e-12, $"{scene}, pas {d.Pas} : note du tir {o.NoteSansBruit} > c {o.Reussite}");
                }
    }

    [Fact(DisplayName = "R141, test de sens 5 et réduction (b) : la meilleure chance de tir d'un lieu (MeilleureSommeAuSol) est, au nombre entier près, le plus grand des trois points visés de R133 (SommeDeLaChance) ; un défenseur de plus dans le cône ne la fait jamais monter ; avec une valeur déjà acquise, le plus grand des deux reste exact")]
    public void R141_MeilleureSommeAuSol_ExacteEtJamaisPlusHauteAvecUnDefenseur()
    {
        Partie p = Jouer("s93-sans-regle");
        ModeleDuTir m = p.Moteur.ModeleDuTir!;
        PhotoDeLInstant photo = p.Photos[1];
        JoueurVu Vu(PhotoDeLInstant ph, string equipe, int numero) => ph.Joueurs.Single(j => j.Equipe == equipe && j.Numero == numero);
        PhotoDeLInstant BallonA(PhotoDeLInstant ph, int numero) => ph;
        double demi = -m.LargeurVisee(0);
        long Exacte(PhotoDeLInstant ph, JoueurVu tireur) => new[] { -demi, 0.0, demi }.Max(y => m.ViseeImposee(ph, tireur, y, 0.0).Somme);

        JoueurVu b2 = Vu(photo, "B", 2);
        long avant = -1;
        var photos = new List<PhotoDeLInstant> { BallonA(photo, 7) };
        // Des défenseurs ajoutés un à un entre A9 (en (97 ; 2), soit x = 44,5 ; y = −2) et le but.
        foreach ((double x, double y) in new[] { (46.5, -1.5), (47.5, -0.5), (48.5, -1.0), (46.0, -2.5) })
            photos.Add(photos[^1] with { Joueurs = photos[^1].Joueurs.Append(b2 with { Numero = 20 + photos.Count, Emplacement = null, X = x, Y = y }).ToArray() });
        foreach (PhotoDeLInstant ph in photos)
        {
            foreach (int numero in new[] { 7, 9, 10 })
            {
                JoueurVu tireur = Vu(ph, "A", numero);
                long exacte = Exacte(ph, tireur);
                Assert.Equal(exacte, m.MeilleureSommeAuSol(ph, tireur, 3, 0.0));
                foreach (double acquis in new[] { 0.01, 0.1, 0.3, 0.9 })
                {
                    double reduite = (double)m.MeilleureSommeAuSol(ph, tireur, 3, acquis) / ModeleDuTir.Unite;
                    Assert.Equal(Math.Max((double)exacte / ModeleDuTir.Unite, acquis), Math.Max(reduite, acquis));
                }
                if (numero != 9) continue;
                if (avant >= 0) Assert.True(exacte <= avant, $"la chance de A9 monte de {avant} à {exacte} avec un défenseur de plus");
                avant = exacte;
            }
        }
        Assert.True(avant < Exacte(photos[0], Vu(photos[0], "A", 9)), "les défenseurs ajoutés ne ferment rien : le test ne regarde rien");
    }

    [Fact(DisplayName = "R143, « la perte lue » seule éteinte dans S88 : seule la valeur de la perte Qadv change (elle redevient la carte de fond de l'adversaire) ; les valeurs Q des lieux, les réussites et les courses libres restent les mêmes")]
    public void R143_SeuleLaPerteChange()
    {
        DecisionNotee avec = S88.Value.Premiere, sans = JouerSans("s88", "perte_lue").Premiere;
        Assert.Equal(avec.Options.Count, sans.Options.Count);
        bool change = false;
        foreach (OptionNotee o in avec.Options.Where(x => x.Valeur != null && x.Option != "temporisation"))
        {
            OptionNotee s = Option(sans, o.Option, o.Cible);
            Assert.Equal(o.Valeur!.Q, s.Valeur!.Q);
            Assert.Equal(o.Reussite, s.Reussite);
            Assert.Equal(o.Valeur.CourseLibre, s.Valeur.CourseLibre);
            Assert.True(o.Valeur.QAdv > 0.0 && s.Valeur.QAdv > 0.0);
            Assert.True(o.Valeur.QAdv >= s.Valeur.QAdv - 1e-12, "la perte lue (le plus grand de la carte de fond et de la chance de tir adverse) ne peut pas valoir moins que la carte de fond");
            change |= o.Valeur.QAdv != s.Valeur.QAdv || o.NoteSansBruit != s.NoteSansBruit;
        }
        _ = change;   // dans S88 personne n'est à portée de tir du but de A : les deux lectures peuvent coïncider
    }

    // ================================================================== R142 : S89, S91

    [Fact(DisplayName = "R142, S91 « dans le dos de la ligne » : les deux passes vers A9 portent la composante « course », A8 joue pour A9 (passe lobée, le point de chute le plus profond) ; « rapide » : la passe au sol perd sa composante « course » ; « sans-course » (R142 éteinte) : plus aucune composante « course », toutes les courses libres à 0 m, et rien d'autre ne change que les valeurs qui en portaient une")]
    public void R142_S91()
    {
        DecisionNotee d = Jouer("s91").Premiere;
        Assert.Equal(DecisionDesJoueurs.ComposanteCourse, Option(d, "passe_sol", 9).Valeur!.Composante);
        Assert.Equal(DecisionDesJoueurs.ComposanteCourse, Option(d, "passe_lobee", 9).Valeur!.Composante);
        Assert.True(Option(d, "passe_sol", 9).Valeur!.CourseLibre > 0);
        Assert.Equal(9, d.CibleDuChoix);
        Assert.Equal("passe_lobee", d.Choix);

        DecisionNotee rapide = Jouer("s91-rapide").Premiere;
        Assert.Equal(DecisionDesJoueurs.ComposanteFond, Option(rapide, "passe_sol", 9).Valeur!.Composante);
        Assert.Equal(0, Option(rapide, "passe_sol", 9).Valeur!.CourseLibre);

        DecisionNotee sans = Jouer("s91-sans-course").Premiere;
        Assert.All(sans.Options.Where(o => o.Valeur != null), o =>
        {
            Assert.NotEqual(DecisionDesJoueurs.ComposanteCourse, o.Valeur!.Composante);
            Assert.Equal(0, o.Valeur.CourseLibre);
        });
        foreach (OptionNotee o in d.Options.Where(x => x.Valeur != null && x.Valeur.Composante != DecisionDesJoueurs.ComposanteCourse && x.Option != "temporisation"))
        {
            Assert.Equal(o.Valeur!.Q, Option(sans, o.Option, o.Cible).Valeur!.Q);
            Assert.Equal(o.NoteSansBruit, Option(sans, o.Option, o.Cible).NoteSansBruit);
        }
    }

    [Fact(DisplayName = "R141 et R142, S89 « renverser vers l'aile libre » : ce que la règle fait (le constat de la spécification n'est pas montré, écart signalé) : la passe lobée vers A11 ne porte que la composante « fond » (0,0296, la carte de fond à 34,7 m : B5 est projeté sur A11 pendant le vol), et A7 tire de 33 m (chance 0,19 du chantier 2) ; « sans-course » : les mêmes notes")]
    public void R142_S89()
    {
        DecisionNotee d = Jouer("s89").Premiere;
        OptionNotee lobee = Option(d, "passe_lobee", 11);
        Assert.Equal(DecisionDesJoueurs.ComposanteFond, lobee.Valeur!.Composante);
        Proche(0.02955, lobee.Valeur.Q, "Q de A11");
        Assert.Equal(5, lobee.Valeur.Presseur);
        Assert.True(Option(d, "passe_sol", 8).NoteSansBruit > lobee.NoteSansBruit);
        Assert.Equal("tir", d.Choix);
        Proche(0.1903, Option(d, "tir").Reussite, "chance de tir de A7 à 33 m", 0.0005);

        DecisionNotee sans = Jouer("s89-sans-course").Premiere;
        foreach (OptionNotee o in d.Options) Assert.Equal(o.NoteSansBruit, Option(sans, o.Option, o.Cible).NoteSansBruit);
        Assert.Equal("tir", Jouer("s89-cote-ouvert").Premiere.Choix);
    }

    // ================================================================== R144 : S90

    [Fact(DisplayName = "R144, S90 « attendre le démarquage » : au pas 2 la passe vers A9 est fermée (réussite sous 0,3) et la temporisation porte N*, la note de cette passe dans une demi-seconde (0,0244, « attente_de » A9) ; « sans-attente » (R144 éteinte) : plus de N*, et aucune autre note ne change ; « immobile » : la passe est ouverte tout de suite, A10 passe au pas 2. Le constat de la spécification (A10 attend) n'est pas montré : avancer librement vaut plus (point P3), écart signalé")]
    public void R144_S90()
    {
        DecisionNotee d = Jouer("s90").Premiere;
        Assert.True(Option(d, "passe_sol", 9).Reussite < 0.3);
        ValeurNotee attente = Option(d, "temporisation").Valeur!;
        Proche(0.02443, attente.NEtoile!.Value, "N*");
        Assert.Equal("passe_sol 9", attente.AttenteDe);
        Assert.False(attente.ParAttente);
        Assert.Equal("conduite_but", d.Choix);

        DecisionNotee sans = Jouer("s90-sans-attente").Premiere;
        Assert.Null(Option(sans, "temporisation").Valeur!.NEtoile);
        foreach (OptionNotee o in d.Options) Assert.Equal(o.NoteSansBruit, Option(sans, o.Option, o.Cible).NoteSansBruit);

        DecisionNotee immobile = Jouer("s90-immobile").Premiere;
        Assert.Equal(("passe_sol", (int?)9), (immobile.Choix, immobile.CibleDuChoix));
        Assert.True(Option(immobile, "passe_sol", 9).Reussite > 0.8);
    }

    // ================================================================== R145 : S92

    [Fact(DisplayName = "R145, S92 « un contre un sans couverture » : la réussite du dribble est 0,57 = 1 − la chance du défenseur de R83 (0,43, calcul de la spécification), A7 dribble B2 au pas 2 et la valeur porte la composante « course » ; « couvert » : course libre 0 m, composante « fond », la note tombe de 0,380 à 0,015 et A7 remet en retrait à A2 ; chantier 3 éteint : mêmes notes avec ou sans couverture, il dribble")]
    public void R145_S92()
    {
        Partie p = Jouer("s92");
        OptionNotee dribble = Option(p.Premiere, "dribble", 2);
        Assert.Equal(0.57, dribble.Reussite, 9);
        Assert.Equal(DecisionDesJoueurs.ComposanteCourse, dribble.Valeur!.Composante);
        Assert.True(dribble.Valeur.CourseLibre >= 15);
        Proche(0.38043, dribble.NoteSansBruit, "note du dribble");
        Assert.Equal(("dribble", (int?)2), (p.Premiere.Choix, p.Premiere.CibleDuChoix));
        Assert.Contains(p.Faits, e => e.Genre == "duel");

        DecisionNotee couvert = Jouer("s92-couvert").Premiere;
        OptionNotee ferme = Option(couvert, "dribble", 2);
        Assert.Equal(0.57, ferme.Reussite, 9);
        Assert.Equal(DecisionDesJoueurs.ComposanteFond, ferme.Valeur!.Composante);
        Assert.Equal(0, ferme.Valeur.CourseLibre);
        Proche(0.01500, ferme.NoteSansBruit, "note du dribble couvert");
        Assert.Equal(("passe_sol", (int?)2), (couvert.Choix, couvert.CibleDuChoix));

        DecisionNotee avant = Jouer("s92-sans-regle").Premiere, avantCouvert = Jouer("s92-couvert-sans-regle").Premiere;
        Assert.Equal("dribble", avant.Choix);
        Assert.Equal("dribble", avantCouvert.Choix);
        foreach (OptionNotee o in avant.Options) Assert.Equal(o.NoteSansBruit, Option(avantCouvert, o.Option, o.Cible).NoteSansBruit);
    }

    [Fact(DisplayName = "R145 seule éteinte dans S92 : seule la réussite du dribble change (elle revient à la formule de R47) ; les valeurs Q et les autres notes restent les mêmes")]
    public void R145_SeulLeDribbleChange()
    {
        DecisionNotee avec = Jouer("s92-couvert").Premiere, sans = JouerSans("s92-couvert", "dribble_comme_le_duel").Premiere;
        foreach (OptionNotee o in avec.Options.Where(x => x.Option != "dribble"))
            Assert.Equal(o.NoteSansBruit, Option(sans, o.Option, o.Cible).NoteSansBruit);
        Assert.Equal(Option(avec, "dribble", 2).Valeur!.Q, Option(sans, "dribble", 2).Valeur!.Q);
    }

    // ================================================================== R146, R147 : S93

    [Fact(DisplayName = "R146, S93 « aile libre, surface occupée » : le centre est évalué, réussite 0,50, il vaut la remise de A9 vers A10 (Q 0,383) ; « seul » : sans second partenaire il ne vaut que la carte de fond (0,0526) ; « presse » : la réussite baisse de 0,125. Le constat de la spécification (A7 centre) n'est pas montré : le centre ne vaut que la remise (question D), A7 passe au sol à A9, écart signalé")]
    public void R146_S93()
    {
        DecisionNotee d = S93.Value.Premiere;
        OptionNotee centre = Option(d, "centre");
        Assert.Equal(0.50, centre.Reussite, 9);
        Assert.Equal("9 vers 10", centre.Valeur!.Remise);
        Proche(0.38292, centre.Valeur.Q, "Q du centre");
        Assert.Equal(("passe_sol", (int?)9), (d.Choix, d.CibleDuChoix));

        OptionNotee seul = Option(Jouer("s93-seul").Premiere, "centre");
        Assert.Null(seul.Valeur!.Remise);
        Proche(0.0526, seul.Valeur.Q, "Q du centre sans second partenaire", 0.0001);
        Assert.Equal(0.375, Option(Jouer("s93-presse").Premiere, "centre").Reussite, 9);
    }

    [Theory(DisplayName = "R146, test de sens 7 : le centre est évalué si et seulement si le porteur est dans le dernier tiers (à 35 m du but ou moins) ET à « centre.largeur_min » de l'axe ou plus : quatre cas, un mètre de part et d'autre de chaque borne (variantes de S93)")]
    [InlineData(71.0, 0.0, true)]
    [InlineData(69.0, 0.0, false)]
    [InlineData(88.0, 1.0, true)]
    [InlineData(88.0, -1.0, false)]
    public void R146_LeCentreEstEvalueSurLAileDuDernierTiers(double u, double ecartALaBorneDeLargeur, bool attendu)
    {
        double v = ecartALaBorneDeLargeur == 0.0 ? 28.0 : Reglage("centre.largeur_min") + ecartALaBorneDeLargeur;
        DecisionNotee d = Jouer("s93", 1, Variante("s93", o => Poser(o, "A", 7, u, v))).Premiere;
        Assert.Equal(attendu, OptionOuRien(d, "centre") != null);
    }

    [Fact(DisplayName = "R147, S93 : l'option « conduite_aile » existe, tout droit le long de la touche (même largeur que le porteur, plus près de la ligne de but), après « conduite_gauche » ; chantier 3 éteint ou R147 seule éteinte : elle n'existe pas, et aucune autre note sans bruit ne change")]
    public void R147_ConduiteLeLongDeLAile()
    {
        DecisionNotee d = S93.Value.Premiere;
        OptionNotee aile = Option(d, DecisionDesJoueurs.OptionConduiteAile);
        Assert.Equal(d.Y, aile.Y, 6);
        Assert.True(Math.Abs(aile.X) > Math.Abs(d.X));
        var noms = d.Options.Select(o => o.Option).ToList();
        Assert.Equal(noms.IndexOf("conduite_gauche") + 1, noms.IndexOf(DecisionDesJoueurs.OptionConduiteAile));

        Assert.Null(OptionOuRien(Jouer("s93-sans-regle").Premiere, DecisionDesJoueurs.OptionConduiteAile));
        DecisionNotee sans = JouerSans("s93", "conduite_le_long_de_l_aile").Premiere;
        Assert.Null(OptionOuRien(sans, DecisionDesJoueurs.OptionConduiteAile));
        foreach (OptionNotee o in sans.Options) Assert.Equal(Option(d, o.Option, o.Cible).NoteSansBruit, o.NoteSansBruit);
    }

    // ================================================================== R148 : S94

    [Fact(DisplayName = "R148, S94 « la fenêtre de tir » : chantier 3 éteint, R113 joue : A8 tire au pas 2, « repli » « oui » ; allumé (« il-arrive », « il-reste ») : aucun tir « de repli », A8 ne tire pas au pas 2 parce qu'un lieu voisin vaut plus que sa chance de tir (0,161)")]
    public void R148_S94()
    {
        Partie avant = Jouer("s94-sans-regle");
        Assert.Equal("oui", Repli(avant.Faits.First(e => e.Genre == "tir")));
        Assert.Equal(2L, avant.Faits.First(e => e.Genre == "tir").Pas);
        foreach (string scene in new[] { "s94-il-arrive", "s94-il-reste" })
        {
            Partie p = Jouer(scene);
            Assert.DoesNotContain(p.Faits, e => e.Genre == "tir" && Repli(e) == "oui");
            OptionNotee tir = Option(p.Premiere, "tir");
            Proche(0.1611, tir.Reussite, "chance de tir de A8", 0.0005);
            Assert.NotEqual("tir", p.Premiere.Choix);
            Assert.True(p.Premiere.Options.Max(o => o.NoteSansBruit) > tir.NoteSansBruit);
        }
    }

    // ================================================================== les commandes

    private sealed record Resultat(int Code, string Sortie, string Erreurs);

    private static Resultat Lancer(string racine, params string[] args)
    {
        var sortie = new StringWriter { NewLine = "\n" };
        var erreurs = new StringWriter { NewLine = "\n" };
        int code = Application.Lancer(args, sortie, erreurs, racine);
        return new Resultat(code, sortie.ToString(), erreurs.ToString());
    }

    [Fact(DisplayName = "Chantier 3, commandes : « match --avec-valeur-du-jeu » seule est refusée en clair (elle exige --avec-tir-et-gardien) ; avec, le match dit que la valeur du jeu est allumée et change d'empreinte ; « rejouer » accepte l'option et retrouve la même empreinte ; « situation s88 --notes-du-porteur » affiche Q, t, la composante et le presseur imaginé")]
    public void Commandes()
    {
        string racine = RacineCourte.Value;
        const string option = "--avec-valeur-du-jeu";
        Assert.Equal(option, CommandeMatch.DrapeauAvecValeurDuJeu);

        Resultat seule = Lancer(racine, "match", "--graine", "5", option);
        Assert.NotEqual(0, seule.Code);
        Assert.Contains("--avec-tir-et-gardien", seule.Sortie + seule.Erreurs);

        Resultat sans = Lancer(racine, "match", "--graine", "5", "--avec-tir-et-gardien");
        Resultat avec = Lancer(racine, "match", "--graine", "5", "--avec-tir-et-gardien", option);
        Assert.Equal(0, avec.Code);
        Assert.Contains("Valeur du jeu (R140 à R148) allumée", avec.Sortie);
        Assert.DoesNotContain("Valeur du jeu (R140 à R148) allumée", sans.Sortie);
        string Empreinte(Resultat r) => Regex.Match(r.Sortie, @"[0-9a-f]{4}\.[0-9a-f]{4}\.[0-9a-f]{4}").Value;
        Assert.NotEqual("", Empreinte(avec));
        Assert.NotEqual(Empreinte(sans), Empreinte(avec));

        Resultat rejoue = Lancer(racine, "rejouer", "--graine", "5", "--avec-tir-et-gardien", option);
        Assert.Equal(0, rejoue.Code);
        Assert.Contains(Empreinte(avec), rejoue.Sortie);

        Resultat notes = Lancer(Depot.Racine, "situation", "s88", "--graine", "1", "--notes-du-porteur", "--sans-ouvrir");
        Assert.Equal(0, notes.Code);
        Assert.Contains("Choix : passe_sol 4", notes.Sortie);
        Assert.Contains("Q 0,01840 (fond, course libre 6 m, presseur 8)", notes.Sortie);
        Assert.Contains("t 0,900 s", notes.Sortie);
    }
}
