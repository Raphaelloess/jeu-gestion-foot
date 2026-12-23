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
using Jeu.Match.Agents.Physique;
using Jeu.Match.Contrat;
using Jeu.Noyau;
using Xunit;

namespace Jeu.Tests.Agents;

/// <summary>
/// Lot « jeu ouvert » du 2026-12-22 (R174 recevoir n'est pas garder, R175 l'espace devant vaut le terrain gagné, R176
/// conduire dans un corps coûte ce qui suit, R177 le centre vise un partenaire, R179 les appels dans la surface, R180
/// retarder c'est ralentir, R181 le suivant sort, R182 on tacle sur la situation, R183 la faute est à celui qui est en
/// retard, R184 le dernier doit engager ; R178 codée depuis par le lot 15, R185 réservée et refusée en clair ; spécification
/// specs/moteur-de-match/11-lot-jeu-ouvert.md). Les scènes S122 à S131, les tests de sens de sa section 6, les
/// interrupteurs, les compteurs et les commandes.
///
/// D'OÙ VIENNENT LES NOMBRES : ceux que le moteur donne sur les scènes, comparés à ceux de la spécification quand elle en
/// écrit. Scènes ajustées (positions, jamais une valeur), chacune dite dans sa description : S122 (passe courte, dans la
/// zone de danger ; « s122-loin » garde les positions de la spécification, où la règle ne change pas la passe au sol),
/// S124 (positions laissées au développeur), S129 (B8 plus loin ; « contact » avec un membre de la ligne). S128 ne montre
/// pas ce que la spécification annonce : le test l'écrit tel quel (même journal avec et sans R180).
/// Aucun test sur un nombre de buts, de tirs ou de passes d'un match : des signaux, jamais des cibles. Les empreintes
/// « allumé » ne sont pas écrites ici.
///
/// Positions : repère de A, qui attaque vers u = 105 ; dans le journal, x = u − 52,5 et y = −v.
/// </summary>
public class TestsDuJeuOuvert
{
    private const string R174 = "reception_disputee", R175 = "espace_qui_vaut", R176 = "suite_du_choc", R177 = "centre_vers_un_partenaire",
        R178 = "tete_au_but", R179 = "appels_dans_la_surface", R180 = "retard_qui_ralentit", R181 = "suivant_qui_sort",
        R182 = "tacle_sur_la_situation", R183 = "faute_du_retard", R184 = "dernier_qui_engage", R185 = "premiere_touche";

    private static readonly string[] Douze = { R174, R175, R176, R177, R178, R179, R180, R181, R182, R183, R184, R185 };

    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    private sealed record Partie(EntreeDuMatch Entree, List<LigneDuJournal> Lignes, List<DecisionNotee> Decisions,
        SortedDictionary<long, PhotoDeLInstant> Photos, MoteurAgents Moteur)
    {
        public string Empreinte => ((Fin)Lignes[^1]).Empreinte;
        public Trame[] Trames => Lignes.OfType<Trame>().ToArray();
        public Trame Au(long pas) => Trames.Single(t => t.Pas == pas);
        public Evenement[] Faits => Lignes.OfType<Evenement>().ToArray();
        public DecisionNotee Premiere => Decisions.OrderBy(d => d.Pas).First();
        public DecisionDesJoueurs Decision => Moteur.DecisionDuDernierMatch!;
        public long Compte(string cle) => Moteur.CompteursDuJeuOuvert!.EnEntiers().Single(x => x.Cle == cle).Valeur;
        public LecteurDeReglages Reglages => new(Entree.ReglagesMoteur);
    }

    private static Partie Jouer(string situation, Action<JsonObject>? changer = null, bool sansReductions = false)
    {
        string racine = Depot.Racine;
        if (changer != null)
        {
            racine = Depot.CopieDesDonnees();
            string chemin = Path.Combine(racine, "donnees", "situations", situation + ".json");
            JsonObject o = JsonNode.Parse(File.ReadAllText(chemin))!.AsObject();
            changer(o);
            File.WriteAllText(chemin, o.ToJsonString());
        }
        var donnees = new DonneesDuJeu(racine);
        var decisions = new List<DecisionNotee>();
        var photos = new SortedDictionary<long, PhotoDeLInstant>();
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus, null, p => { photos[p.Pas] = p; return null!; }) { NotesDuPorteur = decisions.Add, SansReductionsDeLaPossession = sansReductions };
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

    private static OptionNotee Option(DecisionNotee d, string option, int? cible = null) => d.Options.First(o => o.Option == option && o.Cible == cible);

    private static void Proche(double attendu, double obtenu, string quoi, double tolerance = 0.00051) =>
        Assert.True(Math.Abs(attendu - obtenu) <= tolerance, $"{quoi} : attendu {attendu.ToString(Invariant)}, obtenu {obtenu.ToString(Invariant)}");

    private static JoueurVu Vu(PhotoDeLInstant photo, string equipe, int numero) => photo.Joueurs.Single(j => j.Equipe == equipe && j.Numero == numero);

    private static string Champ(Evenement e, string nom) => e.ChampPropre(nom)?.EnJson().Trim('"') ?? "";

    private static (double U, double V) UV(PointCm p) => ((p.X + 5250) / 100.0, -p.Y / 100.0);

    private static JoueurDeTrame J(Trame t, string equipe, int numero) => (equipe == "A" ? t.JoueursA : t.JoueursB).Single(j => j.Numero == numero);

    private static string Motif(Trame t, string equipe, int numero) => J(t, equipe, numero).ChampsAjoutes[0].Valeur.EnJson().Trim('"');

    private static double Ecart(Trame t, (string Equipe, int Numero) a, (string Equipe, int Numero) b)
    {
        (double ua, double va) = UV(J(t, a.Equipe, a.Numero).Position);
        (double ub, double vb) = UV(J(t, b.Equipe, b.Numero).Position);
        return Math.Sqrt((ua - ub) * (ua - ub) + (va - vb) * (va - vb));
    }

    private static (long Pas, string Genre, string? Issue, int? Joueur)[] Resume(Partie p, long jusquA = long.MaxValue) =>
        p.Faits.Where(e => e.Genre != "phase" && e.Pas <= jusquA).Select(e => (e.Pas, e.Genre, e.Issue, e.Joueur)).ToArray();

    // ================================================================== interrupteurs

    [Fact(DisplayName = "Jeu ouvert, interrupteurs : R174 à R185 sont éteintes par défaut dans le jeu ; AvecJeuOuvert allume les dix règles codées (R174 à R177, R179 à R184), ni R178 ni R185, et aucune règle d'un autre chantier ; chacune a son interrupteur (en éteindre une éteint le groupe, pas les autres) ; une situation les allume par « regles_allumees », mêmes noms dans Données et dans le moteur, les douze derniers de la liste ; les compteurs portent le même préfixe dans le moteur et dans le lot")]
    public void Interrupteurs()
    {
        var moteur = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        bool[] Lus() => new[] { moteur.AvecReceptionDisputee, moteur.AvecEspaceQuiVaut, moteur.AvecSuiteDuChoc, moteur.AvecCentreVersUnPartenaire, moteur.AvecTeteAuBut,
            moteur.AvecAppelsDansLaSurface, moteur.AvecRetardQuiRalentit, moteur.AvecSuivantQuiSort, moteur.AvecTacleSurLaSituation, moteur.AvecFauteDuRetard,
            moteur.AvecDernierQuiEngage, moteur.AvecPremiereTouche };
        Assert.All(Lus(), Assert.False);
        Assert.False(moteur.AvecJeuOuvert);
        moteur.AvecJeuOuvert = true;
        Assert.True(moteur.AvecJeuOuvert);
        Assert.Equal(new[] { true, true, true, true, false, true, true, true, true, true, true, false }, Lus());
        Assert.False(moteur.AvecDefenseCollective || moteur.AvecTirEtGardien || moteur.AvecValeurDuJeu || moteur.AvecPressingSurLaPasse || moteur.AvecFermetureDesLignes
            || moteur.AvecSortirOuTenir || moteur.AvecCorrectionsDuDiagnostic || moteur.AvecSortieGardee || moteur.AvecValeurDeLaPossession || moteur.AvecContactsEtDuels);
        moteur.AvecSuivantQuiSort = false;
        Assert.False(moteur.AvecJeuOuvert);
        Assert.Equal(new[] { true, true, true, true, false, true, true, false, true, true, true, false }, Lus());
        moteur.AvecJeuOuvert = false;
        Assert.All(Lus(), Assert.False);
        moteur.AvecFauteDuRetard = true;
        Assert.Equal(1, Lus().Count(x => x));
        Assert.False(moteur.AvecJeuOuvert);

        Assert.Equal(Douze, MoteurAgents.ReglesDuJeuOuvert);
        Assert.Equal(Douze, new[] { MoteurAgents.RegleReceptionDisputee, MoteurAgents.RegleEspaceQuiVaut, MoteurAgents.RegleSuiteDuChoc, MoteurAgents.RegleCentreVersUnPartenaire,
            MoteurAgents.RegleTeteAuBut, MoteurAgents.RegleAppelsDansLaSurface, MoteurAgents.RegleRetardQuiRalentit, MoteurAgents.RegleSuivantQuiSort,
            MoteurAgents.RegleTacleSurLaSituation, MoteurAgents.RegleFauteDuRetard, MoteurAgents.RegleDernierQuiEngage, MoteurAgents.ReglePremiereTouche });
        Assert.Equal(MoteurAgents.ReglesQuOnPeutAllumer, LectureDesSituations.ReglesQuOnPeutAllumer);
        Assert.Equal(Douze, MoteurAgents.ReglesQuOnPeutAllumer.SkipLast(25).TakeLast(12));
        Assert.Equal(MoteurAgents.ReglesQuOnPeutAllumer.Count, MoteurAgents.ReglesQuOnPeutAllumer.Distinct().Count());

        Assert.False(InterrupteursDuJeuOuvert.Eteints.UneRegleAllumee);
        Assert.True(InterrupteursDuJeuOuvert.Allumes.UneRegleAllumee);
        Assert.False(InterrupteursDuJeuOuvert.Allumes.TeteAuBut || InterrupteursDuJeuOuvert.Allumes.PremiereTouche);
        Assert.Equal(new[] { "R174", "R175", "R176", "R177", "R178", "R179", "R180", "R181", "R182", "R183", "R184", "R185" }, InterrupteursDuJeuOuvert.Eteints.Liste().Select(x => x.Nom));
        Assert.Equal(10, InterrupteursDuJeuOuvert.Allumes.Liste().Count(x => x.Allumee));
        Assert.Equal(CompteursDuJeuOuvert.Prefixe, RenduDuLotDifferencie.PrefixeDuJeuOuvert);
        var cles = new CompteursDuJeuOuvert { Regles = InterrupteursDuJeuOuvert.Allumes }.EnEntiers().Select(x => x.Cle).ToArray();
        Assert.Equal(cles.Length, cles.Distinct().Count());
        Assert.Equal("regles_allumees", cles[0]);
        Assert.Equal(Enumerable.Range(174, 12).Select(n => "regle.r" + n), cles.Skip(1).Take(12));
    }

    [Fact(DisplayName = "R185 (le tir en première touche) n'est pas codée : l'allumer dans une situation (« premiere_touche ») ou par le moteur est refusé en clair, avec la règle, ses réglages sans valeur, la question de Recherche attendue et ce qu'il faut retirer ; aucun effet inventé. R178 (la tête au but) n'est plus refusée : le lot 15 (R206) lui a donné ses deux réglages (« tete_but.vitesse », « tete_but.facteur_dispersion ») et l'a codée ; l'allumer dans une situation (« tete_au_but ») ou par le moteur joue")]
    public void R185_Refusee_R178_Codee()
    {
        foreach ((string regle, string numero, string reglage, string question) in new[] { (R185, "R185", "tir.part_premiere_touche", "question 2") })
        {
            ErreurDEntree e = Assert.Throws<ErreurDEntree>(() => Jouer("s125", o => Allumer(o, regle)));
            Assert.Contains(numero, e.Message);
            Assert.Contains("n'est pas encore codée", e.Message);
            Assert.Contains(reglage, e.Message);
            Assert.Contains(question, e.Message);
            Assert.Contains($"Retire « {regle} »", e.Message);
        }
        Assert.Throws<ErreurDEntree>(() => MoteurAgents.RefuserLesReglesPasCodees(InterrupteursDuJeuOuvert.Eteints with { PremiereTouche = true }));
        // R178 : codée par le lot 15 ; ni le moteur ni une situation ne la refusent plus.
        MoteurAgents.RefuserLesReglesPasCodees(InterrupteursDuJeuOuvert.Eteints with { TeteAuBut = true });
        Jouer("s125", o => Allumer(o, R178));
        Assert.Contains("tete_but.vitesse", NomsDesReglages.Tous);
        Assert.Contains("tete_but.facteur_dispersion", NomsDesReglages.Tous);
        MoteurAgents.RefuserLesReglesPasCodees(InterrupteursDuJeuOuvert.Allumes);
    }

    // ================================================================== R174 : recevoir n'est pas garder (S122)

    [Fact(DisplayName = "S122 (R174) : A4 en (80 ; 0), A10 en (88 ; 0) marqué par B4 en (89 ; 0) que B5 couvre, A8 libre en (72 ; −16). Sans la règle la passe au sol vers A10 vaut 0,0315, plus que celle vers A8 (0,0239). Allumée : le duel d'accueil prévoit un tacle après le contrôle : g0 = 1, g1 = 0,4101 ; la note vers A10 tombe à 0,0094, celle vers A8 ne bouge pas (au bit près) : la meilleure passe (N* de la temporisation) passe de A10 à A8. « demarque » : sans B4 ni B5, aucune réception disputée, A10 vaut plus que A8 et les notes sont celles de R141 (mêmes notes avec et sans la règle)")]
    public void S122_R174_LAttaquantMarqueOuLeMilieuLibre()
    {
        Partie avec = Jouer("s122"), sans = Jouer("s122-sans-regle"), demarque = Jouer("s122-demarque");
        OptionNotee a10 = Option(avec.Premiere, "passe_sol", 10), a8 = Option(avec.Premiere, "passe_sol", 8);
        OptionNotee a10Sans = Option(sans.Premiere, "passe_sol", 10), a8Sans = Option(sans.Premiere, "passe_sol", 8);
        Proche(0.0315, a10Sans.NoteSansBruit, "A10 sans la règle");
        Proche(0.0239, a8Sans.NoteSansBruit, "A8 sans la règle");
        Proche(0.0094, a10.NoteSansBruit, "A10 avec la règle");
        Assert.Equal(a8Sans.NoteSansBruit, a8.NoteSansBruit);
        Assert.Equal(1.0, a10.Valeur!.GardeAuControle);
        Proche(0.4101, a10.Valeur!.GardeALaDecision!.Value, "g1 de A10");
        Assert.Null(a10Sans.Valeur!.GardeALaDecision);
        Assert.Null(a8.Valeur!.GardeALaDecision);
        Assert.True(a10Sans.NoteSansBruit > a8Sans.NoteSansBruit && a10.NoteSansBruit < a8.NoteSansBruit);
        Assert.Equal("passe_sol 10", Option(sans.Premiere, "temporisation").Valeur!.AttenteDe);
        Assert.Equal("passe_sol 8", Option(avec.Premiere, "temporisation").Valeur!.AttenteDe);

        Assert.All(demarque.Premiere.Options, o => Assert.Null(o.Valeur?.GardeALaDecision));
        Assert.True(Option(demarque.Premiere, "passe_sol", 10).NoteSansBruit > Option(demarque.Premiere, "passe_sol", 8).NoteSansBruit);
        Partie demarqueSans = Jouer("s122-demarque", o => Retirer(o, R174));
        Assert.Equal(demarqueSans.Premiere.Options.Select(o => (o.Option, o.Cible, o.NoteSansBruit)), demarque.Premiere.Options.Select(o => (o.Option, o.Cible, o.NoteSansBruit)));
        Assert.Equal(demarqueSans.Empreinte, demarque.Empreinte);
    }

    [Fact(DisplayName = "S122 « loin » (R174), l'écart avec la spécification : aux positions qu'elle écrit (A4 en (55 ; 0), A10 en (83 ; 0), B4 à 1,4 m derrière lui), la passe au sol vers A10 garde sa note, 0,0202, avec la règle comme sans elle (le lieu lu est le point de rencontre, 5,6 m devant A10, où le marqueur projeté n'arrive pas à portée de tacle dans les 7 pas) ; seule la passe lobée, reçue à la place de A10, est disputée : g0 = 1, g1 = 0,3986, note 0,0107 sans la règle, 0,0003 avec")]
    public void S122Loin_R174_LaPasseAuSolNEstPasDisputee()
    {
        Partie avec = Jouer("s122-loin"), sans = Jouer("s122-loin", o => Retirer(o, R174));
        Assert.Equal(Option(sans.Premiere, "passe_sol", 10).NoteSansBruit, Option(avec.Premiere, "passe_sol", 10).NoteSansBruit);
        Proche(0.0202, Option(avec.Premiere, "passe_sol", 10).NoteSansBruit, "passe au sol vers A10");
        Assert.Null(Option(avec.Premiere, "passe_sol", 10).Valeur!.GardeALaDecision);
        OptionNotee lobee = Option(avec.Premiere, "passe_lobee", 10);
        Assert.Equal(1.0, lobee.Valeur!.GardeAuControle);
        Proche(0.3986, lobee.Valeur!.GardeALaDecision!.Value, "g1 de la lobée");
        Proche(0.0107, Option(sans.Premiere, "passe_lobee", 10).NoteSansBruit, "lobée sans la règle");
        Proche(0.0003, lobee.NoteSansBruit, "lobée avec la règle");
    }

    [Fact(DisplayName = "R174, test de sens 4 : g1 ≤ g0 ≤ 1 pour toutes les options de S122, S123, S124 et S125 ; approcher le marqueur du receveur ne fait jamais monter la note de la passe (S122, B4 de (92 ; 0) à (89 ; 0), mètre par mètre) ; sans presseur (« demarque ») aucune chance de garder n'est écrite")]
    public void R174_Sens4_Monotonie()
    {
        foreach (string scene in new[] { "s122", "s122-loin", "s123", "s124", "s125" })
            foreach (OptionNotee o in Jouer(scene).Decisions.SelectMany(d => d.Options))
                if (o.Valeur?.GardeALaDecision is double g1)
                {
                    double g0 = o.Valeur!.GardeAuControle!.Value;
                    Assert.True(0.0 <= g1 && g1 <= g0 && g0 <= 1.0, $"{scene}, {o.Option} {o.Cible} : g0 {g0}, g1 {g1}");
                }
        double avant = double.PositiveInfinity;
        foreach (double u in new[] { 92.0, 91.0, 90.0, 89.0 })
        {
            double note = Option(Jouer("s122", o => JoueurDuFichier(o, "B", 4)["position"] = new JsonArray(u, 0.0)).Premiere, "passe_sol", 10).NoteSansBruit;
            Assert.True(note <= avant + 1e-12, $"B4 en ({u} ; 0) : la note monte de {avant} à {note}");
            avant = note;
        }
    }

    // ================================================================== R175 : l'espace devant vaut le terrain gagné (S123)

    [Fact(DisplayName = "S123 (R175) : A8 en (60 ; 0), A6 libre sur l'aile en (72 ; 24), B2 en (78 ; 10). Sans la règle, le lieu de A6 (passe lobée) vaut le fond, 0,0252 : sa course finit à plus de 35 m du but et vaut 0. Allumée : 0,0296, composante « course_aile », course libre de 8 m le long de la touche (la spécification, avec une lobée à 13 m/s, écrivait 6 m et 0,0285). « ferme » (B2 sur la touche, en (75 ; 24)) : course libre 0 m, la valeur retombe au fond. Test de sens 5 : pour chaque passe, Q allumée ≥ Q éteinte ; l'adversaire ajouté sur la touche ne la fait jamais monter")]
    public void S123_R175_LAilierADeLEspace()
    {
        Partie avec = Jouer("s123"), sans = Jouer("s123-sans-regle"), ferme = Jouer("s123-ferme");
        OptionNotee lobee = Option(avec.Premiere, "passe_lobee", 6), lobeeSans = Option(sans.Premiere, "passe_lobee", 6), lobeeFerme = Option(ferme.Premiere, "passe_lobee", 6);
        Proche(0.0252, lobeeSans.Valeur!.Q, "lieu de A6 sans la règle");
        Assert.Equal("fond", lobeeSans.Valeur!.Composante);
        Proche(0.0296, lobee.Valeur!.Q, "lieu de A6 avec la règle");
        Assert.Equal((DecisionDesJoueurs.ComposanteCourseDAile, 8), (lobee.Valeur!.Composante, lobee.Valeur!.CourseLibre));
        Assert.Equal(("fond", 0), (lobeeFerme.Valeur!.Composante, lobeeFerme.Valeur!.CourseLibre));
        Proche(0.0252, lobeeFerme.Valeur!.Q, "lieu de A6, aile fermée");
        foreach (string option in new[] { "passe_sol", "passe_lobee" })
        {
            Assert.True(Option(avec.Premiere, option, 6).Valeur!.Q >= Option(sans.Premiere, option, 6).Valeur!.Q);
            Assert.True(Option(ferme.Premiere, option, 6).Valeur!.Q <= Option(avec.Premiere, option, 6).Valeur!.Q);
        }
        Assert.True(avec.Compte("courses_lues") > 0 && avec.Compte("courses_d_aile_retenues") > 0);
        Assert.Equal(0, sans.Compte("courses_lues"));
    }

    // ================================================================== R176 : conduire dans un corps coûte ce qui suit (S124)

    [Fact(DisplayName = "S124 (R176) : A7 lancé en (83,5 ; 0), le corps B8 figé 3 m devant lui, B6 désigné et couvert derrière B8. Sans la règle, la conduite vers le but est prévue « arrêtée par le corps du 8 au pas 4 », aucun tacle, p = 1 : A7 la choisit et le journal écrit sa conduite « bloquee_par » 8. Allumée : la prévision continue, B6 tacle au pas 8, perte 0,630, p = 0,370 ; A7 choisit une autre conduite. Les autres options ont les mêmes notes")]
    public void S124_R176_ConduireDansUnDefenseur()
    {
        Partie avec = Jouer("s124"), sans = Jouer("s124-sans-regle");
        OptionNotee but = Option(avec.Premiere, "conduite_but"), butSans = Option(sans.Premiere, "conduite_but");
        DuelPrevu d = but.Valeur!.Duel!.Value, dSans = butSans.Valeur!.Duel!.Value;
        Assert.Equal(((int?)8, (int?)4, (int?)null, 0.0), (dSans.ArretPar, dSans.ArretAuPas, dSans.TacleAuPas, dSans.Perte));
        Assert.Equal(1.0, butSans.Reussite);
        Assert.Equal(((int?)8, (int?)4, (int?)8, (int?)6), (d.ArretPar, d.ArretAuPas, d.TacleAuPas, d.Presseur));
        Proche(0.6298, d.Perte, "perte prévue");
        Proche(0.3702, but.Reussite, "p de la conduite vers le but");
        Assert.True(but.NoteSansBruit < butSans.NoteSansBruit);
        foreach (string autre in new[] { "conduite_droite", "conduite_gauche", "temporisation" })
            Assert.Equal(Option(sans.Premiere, autre).NoteSansBruit, Option(avec.Premiere, autre).NoteSansBruit);
        Assert.Equal("conduite_but", sans.Premiere.Choix);
        Assert.NotEqual("conduite_but", avec.Premiere.Choix);
        Evenement conduite = sans.Faits.First(e => e.Genre == "conduite");
        Assert.Equal("8", Champ(conduite, "bloquee_par"));
        Assert.True(avec.Compte("chocs_prevus") > 0 && avec.Compte("chocs_prevus_avec_tacle") > 0);
        Assert.Equal(0, sans.Compte("chocs_prevus"));
    }

    // ================================================================== R177 : le centre vise un partenaire (S125)

    [Fact(DisplayName = "S125 (R177) : A7 en (94 ; 26), A9 en (96 ; 2), B4 au contact, attributs et tailles égaux : l'option « centre » vise A9 au point (96 ; 2), p = vol 0,6796 × contact 0,5000 = 0,3398 (la spécification : 0,340). « seul » (B4 retiré) : contact 1, p = 0,6796. « personne » (A9 hors de la surface) : aucune option centre. Sans la règle : le centre de R36, p = 0,4000, sans partenaire visé. Test de sens 6 : p_contact est la chance que la Physique tire (R85), au bit près, à attributs égaux comme avec un A9 à la détente 80")]
    public void S125_R177_LeCentreViseQuelquUn()
    {
        Partie avec = Jouer("s125"), sans = Jouer("s125-sans-regle"), seul = Jouer("s125-seul"), personne = Jouer("s125-personne");
        OptionNotee centre = Option(avec.Premiere, "centre");
        Assert.Equal(((int?)9, (double?)0.5), (centre.Valeur!.CentreVers, centre.Valeur!.ReussiteDuContact));
        Proche(0.6796, centre.Valeur!.ReussiteDuVol!.Value, "p_vol", 0.00006);
        Proche(0.3398, centre.Reussite, "p du centre", 0.00006);
        Assert.Equal(centre.Valeur!.ReussiteDuVol!.Value * centre.Valeur!.ReussiteDuContact!.Value, centre.Reussite);
        PhotoDeLInstant photo = avec.Photos[1];
        JoueurVu a9 = Vu(photo, "A", 9), b4 = Vu(photo, "B", 4);
        Proche(a9.X, centre.X, "point visé (x)", 1e-9);
        Proche(a9.Y, centre.Y, "point visé (y)", 1e-9);
        Assert.Equal(new ChanceDuDuelAerien(avec.Reglages).Chance(a9, b4), centre.Valeur!.ReussiteDuContact);

        OptionNotee centreSeul = Option(seul.Premiere, "centre");
        Assert.Equal((double?)1.0, centreSeul.Valeur!.ReussiteDuContact);
        Proche(0.6796, centreSeul.Reussite, "p du centre, seul", 0.00006);
        Assert.DoesNotContain(personne.Premiere.Options, o => o.Option == "centre");
        OptionNotee centreSans = Option(sans.Premiere, "centre");
        Proche(0.4, centreSans.Reussite, "p du centre de R36", 1e-9);
        Assert.Null(centreSans.Valeur?.CentreVers);

        Partie haut = Jouer("s125", o => JoueurDuFichier(o, "A", 9)["attributs"] = new JsonObject { ["detente"] = 80 });
        OptionNotee centreHaut = Option(haut.Premiere, "centre");
        JoueurVu a9Haut = Vu(haut.Photos[1], "A", 9), b4Haut = Vu(haut.Photos[1], "B", 4);
        double physique = new ChanceDuDuelAerien(haut.Reglages).Chance(a9Haut, b4Haut);
        Assert.Equal(physique, centreHaut.Valeur!.ReussiteDuContact);
        Assert.True(physique > 0.5);
        Assert.True(avec.Compte("centres_evalues") > 0 && avec.Compte("candidats_des_centres") > 0);
        Assert.True(personne.Compte("centres_sans_candidat") > 0);
    }

    // ================================================================== R179 : les appels dans la surface (S127)

    [Fact(DisplayName = "S127 (R179) : A6 porteur sur l'aile en (92 ; 28), la ligne de B à u = 97. Trois joueurs de A courent avec le motif « appel_surface », un par point : A10 vers (96 ; 3,66), A11 vers (94 ; 0), A8 vers (96 ; −3,66) ; au pas 30, A10 et A11 y sont (à 10 cm) ; aucun joueur de A n'est au-delà de u = 96 ; A4 et A5, la ligne de A, n'y vont pas. Sans la règle, et quand le ballon est en (92 ; 10) (« au-centre »), aucun motif « appel_surface »")]
    public void S127_R179_AttaquerLaSurface()
    {
        Partie avec = Jouer("s127"), sans = Jouer("s127-sans-regle"), centre = Jouer("s127-au-centre");
        foreach (Trame t in avec.Trames.Where(t => t.Pas >= 1))
        {
            Assert.Equal(new[] { 8, 10, 11 }, t.JoueursA.Where(j => j.ChampsAjoutes[0].Valeur.EnJson().Trim('"') == ListeDActions.MotifAppelDeSurface).Select(j => j.Numero).OrderBy(n => n));
            Assert.All(t.JoueursA, j => Assert.True(UV(j.Position).U <= 96.005, $"pas {t.Pas}, A{j.Numero} en u = {UV(j.Position).U}"));
        }
        Trame fin = avec.Trames[^1];
        (double u10, double v10) = UV(J(fin, "A", 10).Position);
        (double u11, double v11) = UV(J(fin, "A", 11).Position);
        (double u8, double v8) = UV(J(fin, "A", 8).Position);
        Proche(96.0, u10, "A10 (u)", 0.1);
        Proche(3.66, v10, "A10 (v)", 0.1);
        Proche(94.0, u11, "A11 (u)", 0.1);
        Proche(0.0, v11, "A11 (v)", 0.1);
        Assert.True(u8 > 90.0 && v8 < 0.0, $"A8 va vers le second poteau : ({u8} ; {v8})");
        Assert.True(avec.Compte("pas_avec_appels") > 0);
        Assert.Equal(3 * avec.Compte("pas_avec_appels"), avec.Compte("joueurs_en_appel"));
        foreach (Partie p in new[] { sans, centre })
            Assert.All(p.Trames, t => Assert.DoesNotContain(t.JoueursA, j => j.ChampsAjoutes[0].Valeur.EnJson().Trim('"') == ListeDActions.MotifAppelDeSurface));
        Assert.Equal(0, centre.Compte("pas_avec_appels"));
    }

    // ================================================================== R180 : retarder, c'est ralentir (S128)

    [Fact(DisplayName = "S128 (R180), l'écart avec la spécification : A4 lancé à 5,6 m/s, B8 désigné 2 m devant lui, ni couvert ni dernier. La règle ne s'applique pas une seule fois (compteur « retards_ralentis » à 0) et l'empreinte est celle de la scène sans la règle : R124 et R130 donnent déjà à B8 une allure sous 0,7 quand le porteur vient sur lui, et R8 le freine vers un point de cadrage tout proche. Sans la règle, B8 ne « garde » donc pas 2 m comme la spécification l'écrit : l'écart est sous 1 m au pas 10 ; il ne tacle pas, A4 le dribble. « couvert » (B4 figé 6 m derrière B8) : B8 finit par gagner le ballon par un tacle. Là où la règle s'applique : B8 lancé à 6,5 m/s en (53 ; 5), à plus de 4 m de son point de cadrage : son allure est plafonnée (compteur > 0) et la scène change")]
    public void S128_R180_RetarderCEstRalentir()
    {
        Partie avec = Jouer("s128"), sans = Jouer("s128-sans-regle"), couvert = Jouer("s128-couvert");
        Assert.Equal((0L, 0L), (avec.Compte("retards_ralentis"), sans.Compte("retards_ralentis")));
        Assert.Equal(sans.Empreinte, avec.Empreinte);
        Proche(2.0, Ecart(sans.Au(1), ("A", 4), ("B", 8)), "écart au pas 1", 0.01);
        Assert.True(Ecart(sans.Au(10), ("A", 4), ("B", 8)) < 1.0);
        Assert.DoesNotContain(avec.Faits, e => e.Genre == "duel" && Champ(e, "declencheur") == "tacle");
        Assert.Contains(avec.Faits, e => e.Genre == "duel" && Champ(e, "declencheur") == "dribble" && e.Issue == "defenseur_elimine");
        Assert.Contains(couvert.Faits, e => e.Genre == "duel" && Champ(e, "declencheur") == "tacle" && e.Issue == "ballon_gagne" && Champ(e, "defenseur") == "8");

        void DeCote(JsonObject o)
        {
            JoueurDuFichier(o, "B", 8)["position"] = new JsonArray(53.0, 5.0);
            JoueurDuFichier(o, "B", 8)["vitesse"] = new JsonArray(6.5, 0.0);
        }
        Partie deCote = Jouer("s128", DeCote), deCoteSans = Jouer("s128", o => { DeCote(o); Retirer(o, R180); });
        Assert.True(deCote.Compte("retards_ralentis") > 0);
        Assert.Equal(0, deCoteSans.Compte("retards_ralentis"));
        Assert.NotEqual(deCoteSans.Empreinte, deCote.Empreinte);
    }

    // ================================================================== R181 : le suivant sort (S129)

    private static int[] QuiCadre(Trame t) => t.JoueursB.Where(j => j.ChampsAjoutes[0].Valeur.EnJson().Trim('"') is "cadrage" or "pressing").Select(j => j.Numero).ToArray();

    [Fact(DisplayName = "S129 (R181) : A4 lancé en (40 ; 0), B9 dépassé derrière lui, B8 en (66 ; 10), la ligne de B à u = 70. Sans la règle le désigné reste B9, dépassé, jusqu'au pas 14, et B8 ne sort qu'au pas 15. Allumée : B8 est désigné dès le pas 1 (motif « cadrage ») et le reste ; la ligne ne sort pas. « contact » : la ligne à u = 42,5, B8 désigné au pas 1 ; au pas 4, A4 est à moins de 1,5 m de B4 (membre de la ligne) alors que B8 est à plus de 10 m : B4 prend le relais au pas même ; sans la règle B4 reste « alignement ». Test de sens 7 : à chaque pas, un seul désigné au plus")]
    public void S129_R181_LeSuivantSort()
    {
        Partie avec = Jouer("s129"), sans = Jouer("s129-sans-regle"), contact = Jouer("s129-contact"), contactSans = Jouer("s129-contact-sans-regle");
        foreach (Trame t in avec.Trames.Where(t => t.Pas >= 1))
            Assert.Equal(new[] { 8 }, QuiCadre(t));
        Assert.All(sans.Trames.Where(t => t.Pas >= 1 && t.Pas <= 14), t => Assert.Equal(new[] { 9 }, QuiCadre(t)));
        Assert.Equal(new[] { 8 }, QuiCadre(sans.Au(15)));
        Assert.True(avec.Compte("designations_du_suivant") > 0);
        Assert.Equal((0L, 0L), (sans.Compte("designations_du_suivant"), sans.Compte("relais_au_contact")));

        Assert.All(contact.Trames.Where(t => t.Pas >= 1 && t.Pas <= 3), t => Assert.Equal(new[] { 8 }, QuiCadre(t)));
        Assert.All(contact.Trames.Where(t => t.Pas >= 4 && t.Pas <= 10), t => Assert.Equal(new[] { 4 }, QuiCadre(t)));
        Assert.True(Ecart(contact.Au(4), ("A", 4), ("B", 4)) <= 1.5 && Ecart(contact.Au(4), ("A", 4), ("B", 8)) > 10.0);
        Assert.True(contact.Compte("relais_au_contact") > 0);
        Assert.All(contactSans.Trames.Where(t => t.Pas >= 1 && t.Pas <= 10), t => Assert.Equal("alignement", Motif(t, "B", 4)));
        foreach (Partie p in new[] { avec, sans, contact, contactSans })
            Assert.All(p.Trames, t => Assert.True(QuiCadre(t).Length <= 1, $"pas {t.Pas} : {QuiCadre(t).Length} désignés"));
    }

    // ================================================================== R182, R183, R184 : le duel (S130)

    private static (EstimationDuDuel Estimation, double Faute) DuelDeS130(Partie p, string porteur, string defenseur, bool avecRho)
    {
        PhotoDeLInstant photo = p.Photos.First().Value;
        EstimationDuDuel e = new ChanceDuDuelAuSol(p.Reglages).Estimer(photo, Vu(photo, "A", int.Parse(porteur, Invariant)), Vu(photo, "B", int.Parse(defenseur, Invariant)));
        return (e, new PhysiqueDuPas(p.Reglages).ChanceDeFaute(e.Angle, 3, avecRho ? e.Rho : null));
    }

    private static Evenement? PremierDuel(Partie p) => p.Faits.FirstOrDefault(e => e.Genre == "duel");

    [Fact(DisplayName = "S130 (R182, R183) : porteur à l'arrêt, défenseur à 1,4 m, couvert. Faible (tacle 40 contre dribble 75), de face : Pdef 0,44, chance de la situation 0,65 : sans les règles il ne tacle pas, allumées il tacle au pas 1, chance de faute 0,10 → 0,160. Fort (70 contre 30), de face : Pdef 0,89, il tacle dans les deux cas, 0,10 → 0,031. Fort, de dos : Pdef 0,59 contre 0,35 pour la situation : il taclait, il attend. Égaux : 0,65 des deux côtés, ρ = 1 : même tacle, même chance de faute 0,10 (R182 exacte à attributs égaux)")]
    public void S130_R182_R183_LeFaibleTacleLeFortAttend()
    {
        Partie faible = Jouer("s130"), faibleSans = Jouer("s130-sans-regle");
        (EstimationDuDuel e, double faute) = DuelDeS130(faible, "7", "6", true);
        Proche(0.44, e.ChanceDuDefenseur, "Pdef du faible", 0.0051);
        Proche(0.65, e.ChanceDeLaSituation, "chance de la situation", 1e-9);
        Proche(0.160, faute, "faute du faible");
        Proche(0.10, DuelDeS130(faibleSans, "7", "6", false).Faute, "faute sans la règle", 1e-9);
        Assert.Equal((1L, "tacle"), (PremierDuel(faible)!.Pas, Champ(PremierDuel(faible)!, "declencheur")));
        Assert.Equal("dribble", Champ(PremierDuel(faibleSans)!, "declencheur"));
        Assert.Equal((1L, 0L), (faible.Compte("tacles_en_plus"), faibleSans.Compte("tacles_en_plus")));

        Partie fort = Jouer("s130-fort"), fortSans = Jouer("s130-fort-sans-regle");
        (e, faute) = DuelDeS130(fort, "7", "6", true);
        Proche(0.89, e.ChanceDuDefenseur, "Pdef du fort", 0.0051);
        Proche(0.031, faute, "faute du fort");
        foreach (Partie p in new[] { fort, fortSans })
            Assert.Equal((1L, "tacle"), (PremierDuel(p)!.Pas, Champ(PremierDuel(p)!, "declencheur")));
        Assert.True(fort.Compte("fautes_moins_probables") > 0 && faible.Compte("fautes_plus_probables") > 0);

        Partie dos = Jouer("s130-fort-de-dos"), dosSans = Jouer("s130-fort-de-dos-sans-regle");
        (e, _) = DuelDeS130(dos, "7", "6", true);
        Proche(0.59, e.ChanceDuDefenseur, "Pdef du fort, de dos", 0.0051);
        Proche(0.35, e.ChanceDeLaSituation, "chance de la situation, de dos", 1e-9);
        Assert.Equal(EstimationDuDuel.DeDos, e.Angle);
        Assert.Null(PremierDuel(dos));
        Assert.Equal((1L, "tacle"), (PremierDuel(dosSans)!.Pas, Champ(PremierDuel(dosSans)!, "declencheur")));
        Assert.True(dos.Compte("tacles_en_moins") > 0);

        Partie egaux = Jouer("s130-egaux"), egauxSans = Jouer("s130-egaux-sans-regle");
        (e, faute) = DuelDeS130(egaux, "7", "6", true);
        Assert.Equal(e.ChanceDeLaSituation, e.ChanceDuDefenseur);
        Assert.Equal(1.0, e.Rho);
        Assert.Equal(DuelDeS130(egauxSans, "7", "6", false).Faute, faute);
        foreach (Partie p in new[] { egaux, egauxSans })
            Assert.Equal((1L, "tacle"), (PremierDuel(p)!.Pas, Champ(PremierDuel(p)!, "declencheur")));
        Assert.Equal((0L, 0L), (egaux.Compte("tacles_en_plus"), egaux.Compte("tacles_en_moins")));
    }

    [Fact(DisplayName = "S130 « dernier » (R184) : A9 lancé à 5,6 m/s, B4 juste derrière lui à 1,4 m, aucun partenaire de B4 entre A9 et le but. Sans les règles : aucun geste de B4, aucun duel. Allumée : B4, dernier, tacle au pas 1 sans condition de seuil (sa chance, de dos, est sous le seuil) ; compteur « tacles_du_dernier » : 1")]
    public void S130Dernier_R184_LeDernierDoitEngager()
    {
        Partie avec = Jouer("s130-dernier"), sans = Jouer("s130-dernier-sans-regle");
        Assert.Null(PremierDuel(sans));
        Evenement duel = PremierDuel(avec)!;
        Assert.Equal((1L, "tacle", "4"), (duel.Pas, Champ(duel, "declencheur"), Champ(duel, "defenseur")));
        (EstimationDuDuel e, _) = DuelDeS130(avec, "9", "4", true);
        Assert.Equal(EstimationDuDuel.DeDos, e.Angle);
        Assert.True(e.ChanceDuDefenseur < 0.5 && e.ChanceDeLaSituation < 0.5);
        Assert.True(avec.Decision.EstLeDernier(avec.Photos.First().Value, Vu(avec.Photos.First().Value, "B", 4), Vu(avec.Photos.First().Value, "A", 9)));
        Assert.True(avec.Compte("tacles_du_dernier") >= 1);
        Assert.Equal(0, sans.Compte("tacles_du_dernier"));
        // R184 seule suffit : sans R182 ni R183, le même tacle.
        Partie seule = Jouer("s130-dernier", o => Retirer(o, R182, R183));
        Assert.Equal((1L, "tacle"), (PremierDuel(seule)!.Pas, Champ(PremierDuel(seule)!, "declencheur")));
    }

    // ================================================================== S131 : les scènes d'avant tiennent

    [Theory(DisplayName = "S131 : les scènes des lots précédents, rejouées avec les dix règles du lot : S88, S90, S110 et S115 gardent tous leurs événements ; S112 garde sa première décision (les mêmes événements jusqu'au pas 11 ; le défenseur est éliminé au pas 18 au lieu du pas 17) ; S117 garde son duel du pas 2 (les mêmes événements jusqu'au pas 6)")]
    [InlineData("s88", long.MaxValue)]
    [InlineData("s90", long.MaxValue)]
    [InlineData("s110", long.MaxValue)]
    [InlineData("s115", long.MaxValue)]
    [InlineData("s112", 11)]
    [InlineData("s117", 6)]
    public void S131_LesScenesDAvantTiennent(string scene, long jusquA)
    {
        Partie avant = Jouer(scene), lot = Jouer("s131-" + scene);
        Assert.NotEmpty(Resume(avant, jusquA));
        Assert.Equal(Resume(avant, jusquA), Resume(lot, jusquA));
        Assert.Equal(avant.Premiere.Choix, lot.Premiere.Choix);
        Assert.Equal(10, Enumerable.Range(174, 12).Sum(n => lot.Compte("regle.r" + n)));
    }

    // ================================================================== un match : chaque interrupteur seul, tests de sens 2, 3 et 8

    private static readonly Lazy<string> RacineDeCinqMinutes = new(() =>
    {
        string racine = Depot.CopieDesDonnees();
        Depot.Remplacer(racine, "donnees/reglages/agents.json", "\"valeur\": 16800", "\"valeur\": 3000");
        return racine;
    });

    private sealed record MatchJoue(List<LigneDuJournal> Lignes, MoteurAgents Moteur)
    {
        public string Empreinte => ((Fin)Lignes[^1]).Empreinte;
        public long Compte(string cle) => Moteur.CompteursDuJeuOuvert!.EnEntiers().Single(x => x.Cle == cle).Valeur;
    }

    /// <summary>Cinq minutes de jeu (3000 pas, dans une copie des données), graine 42, tout ce qui précède le lot allumé (chantiers 1 à 5, corrections, valeur de la possession), plus ce que « regler » allume.</summary>
    private static MatchJoue JouerCinqMinutes(Action<MoteurAgents>? regler = null)
    {
        PreparationDuMatch preparation = PreparationDuMatch.Preparer(RacineDeCinqMinutes.Value, "agents", "base");
        var moteur = (MoteurAgents)preparation.Moteur;
        moteur.AvecPressingSurLaPasse = true;
        moteur.AvecTirEtGardien = true;
        moteur.AvecValeurDuJeu = true;
        CommandeMatch.AllumerLaDefenseCollective(moteur);
        moteur.AvecCorrectionsDuDiagnostic = true;
        moteur.AvecValeurDeLaPossession = true;
        moteur.AvecContactsEtDuels = true;
        regler?.Invoke(moteur);
        return new MatchJoue(JournalDuMatch.Jouer(moteur, preparation.Entree(42, false)).Select(l => l.Ligne).ToList(), moteur);
    }

    private static readonly Lazy<MatchJoue> Eteint = new(() => JouerCinqMinutes());
    private static readonly Lazy<MatchJoue> ToutAllume = new(() => JouerCinqMinutes(m => m.AvecJeuOuvert = true));

    private static readonly (string Regle, Action<MoteurAgents> Allumer, string[] Compteurs)[] ParRegle =
    {
        ("r174", m => m.AvecReceptionDisputee = true, new[] { "accueils_calcules", "accueils_avec_presseur", "accueils_avec_tacle_prevu", "accueils_avec_tacle_au_controle", "passes_choisies_disputees", "passes_choisies_libres" }),
        ("r175", m => m.AvecEspaceQuiVaut = true, new[] { "courses_lues", "courses_d_aile_retenues", "courses_hors_de_portee" }),
        ("r176", m => m.AvecSuiteDuChoc = true, new[] { "chocs_prevus", "chocs_prevus_avec_tacle" }),
        ("r177", m => m.AvecCentreVersUnPartenaire = true, new[] { "centres_evalues", "centres_sans_candidat", "centres_choisis", "candidats_des_centres", "reussite_prevue_des_centres_choisis_pour_mille" }),
        ("r179", m => m.AvecAppelsDansLaSurface = true, new[] { "pas_avec_appels", "joueurs_en_appel" }),
        ("r180", m => m.AvecRetardQuiRalentit = true, new[] { "retards_ralentis" }),
        ("r181", m => m.AvecSuivantQuiSort = true, new[] { "designations_du_suivant", "relais_au_contact" }),
        ("r182", m => m.AvecTacleSurLaSituation = true, new[] { "tacles_en_plus", "tacles_en_moins" }),
        ("r183", m => m.AvecFauteDuRetard = true, new[] { "fautes_lues", "fautes_plus_probables", "fautes_moins_probables", "somme_des_rho_pour_mille" }),
        ("r184", m => m.AvecDernierQuiEngage = true, new[] { "tacles_du_dernier" }),
    };

    [Fact(DisplayName = "R174 à R184, tests de sens 1 et 2 : tout éteint, aucun compteur du lot ne bouge ; chaque interrupteur seul (cinq minutes de la graine 42, tout ce qui précède allumé) n'allume que sa règle et ne fait bouger que ses compteurs ; R174, R175, R180 et R181 ont alors des compteurs au-dessus de zéro ; test de sens 3 : R182 seule, R183 seule, et les deux ensemble, sur « base » (tous les joueurs à 50), donnent l'empreinte de l'état éteint, aucun tacle en plus ni en moins, ρ = 1 à chaque faute lue")]
    public void ChaqueInterrupteurSeul()
    {
        MatchJoue eteint = Eteint.Value;
        Assert.All(eteint.Moteur.CompteursDuJeuOuvert!.EnEntiers(), x => Assert.Equal(0, x.Valeur));
        string[] tous = ParRegle.SelectMany(r => r.Compteurs).ToArray();
        Assert.Equal(eteint.Moteur.CompteursDuJeuOuvert!.EnEntiers().Select(x => x.Cle).Where(c => c != "regles_allumees" && !c.StartsWith("regle.", StringComparison.Ordinal)).OrderBy(c => c, StringComparer.Ordinal),
            tous.OrderBy(c => c, StringComparer.Ordinal));
        foreach ((string regle, Action<MoteurAgents> allumer, string[] compteurs) in ParRegle)
        {
            MatchJoue m = JouerCinqMinutes(allumer);
            Assert.Equal((1L, 1L), (m.Compte("regles_allumees"), m.Compte("regle." + regle)));
            foreach (string autre in tous.Except(compteurs))
                Assert.True(m.Compte(autre) == 0, $"{regle} seule : le compteur « {autre} » d'une autre règle vaut {m.Compte(autre)}");
            if (regle is "r174" or "r175" or "r180" or "r181")
            {
                Assert.True(m.Compte(compteurs[0]) > 0, $"{regle} seule : « {compteurs[0]} » reste à zéro");
            }
            if (regle is "r182")
            {
                Assert.Equal((0L, 0L), (m.Compte("tacles_en_plus"), m.Compte("tacles_en_moins")));
                Assert.Equal(eteint.Empreinte, m.Empreinte);
            }
            if (regle is "r183")
            {
                Assert.Equal((0L, 0L, 1000 * m.Compte("fautes_lues")), (m.Compte("fautes_plus_probables"), m.Compte("fautes_moins_probables"), m.Compte("somme_des_rho_pour_mille")));
                Assert.Equal(eteint.Empreinte, m.Empreinte);
            }
        }
        MatchJoue lesDeux = JouerCinqMinutes(m => { m.AvecTacleSurLaSituation = true; m.AvecFauteDuRetard = true; });
        Assert.Equal(eteint.Empreinte, lesDeux.Empreinte);
    }

    [Fact(DisplayName = "Jeu ouvert, test de sens 8 : le même match joué deux fois, les dix règles allumées, a la même empreinte, différente de l'état éteint ; les réductions exactes de R174 (l'ordre de R32 à la place de la borne C2, la borne d'avant le duel d'accueil) ne changent rien : sans aucune réduction, la même empreinte (trente secondes de la graine 42)")]
    public void DeuxFoisLeMemeMatch_EtReductionsExactes()
    {
        Assert.Equal(ToutAllume.Value.Empreinte, JouerCinqMinutes(m => m.AvecJeuOuvert = true).Empreinte);
        Assert.NotEqual(Eteint.Value.Empreinte, ToutAllume.Value.Empreinte);
        Assert.Equal(10, Enumerable.Range(174, 12).Sum(n => ToutAllume.Value.Compte("regle.r" + n)));

        string racine = Depot.CopieDesDonnees();
        Depot.Remplacer(racine, "donnees/reglages/agents.json", "\"valeur\": 16800", "\"valeur\": 300");
        string Empreinte(bool sansReductions)
        {
            PreparationDuMatch preparation = PreparationDuMatch.Preparer(racine, "agents", "base");
            var moteur = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus) { SansReductionsDeLaPossession = sansReductions };
            moteur.AvecPressingSurLaPasse = true;
            moteur.AvecTirEtGardien = true;
            moteur.AvecValeurDuJeu = true;
            CommandeMatch.AllumerLaDefenseCollective(moteur);
            moteur.AvecCorrectionsDuDiagnostic = true;
            moteur.AvecValeurDeLaPossession = true;
            moteur.AvecContactsEtDuels = true;
            moteur.AvecJeuOuvert = true;
            return ((Fin)JournalDuMatch.Jouer(moteur, preparation.Entree(42, false)).Select(l => l.Ligne).Last()).Empreinte;
        }
        Assert.Equal(Empreinte(false), Empreinte(true));
    }

    // ================================================================== commandes

    private sealed record Resultat(int Code, string Sortie, string Erreurs);

    private static Resultat Lancer(string racine, params string[] args)
    {
        var sortie = new StringWriter { NewLine = "\n" };
        var erreurs = new StringWriter { NewLine = "\n" };
        int code = Application.Lancer(args, sortie, erreurs, racine);
        return new Resultat(code, sortie.ToString(), erreurs.ToString());
    }

    private static readonly string[] Avant = { "--avec-pressing-sur-la-passe", "--avec-tir-et-gardien", "--avec-valeur-du-jeu", "--avec-defense-collective",
        "--avec-corrections-du-diagnostic", "--avec-valeur-de-la-possession", "--avec-contacts-et-duels" };

    private static string EmpreinteDe(Resultat r) => Regex.Match(r.Sortie, @"[0-9a-f]{4}\.[0-9a-f]{4}\.[0-9a-f]{4}").Value;

    [Fact(DisplayName = "Jeu ouvert, commandes : « --avec-jeu-ouvert » sans les options des chantiers 1 à 5, des corrections et de la valeur de la possession est refusée en clair par « match », « rejouer » et « lot --differencie », avec ce qui manque et la commande entière à écrire, et de même s'il en manque une seule ; refusée dans un lot ordinaire (il faut « --differencie ») ; refusée avec le moteur factice ; avec tout, le match se joue, dit que le lot est allumé et écrit ses compteurs, son empreinte n'est pas celle du match sans l'option et se rejoue ; « rejouer » accepte l'option et retrouve le journal ; « lot --differencie » l'accepte, range son rapport dans un dossier à part et écrit le bloc du lot ; l'aide la décrit")]
    public void Commandes()
    {
        string racine = Depot.CopieDesDonnees();
        Depot.Remplacer(racine, "donnees/reglages/agents.json", "\"valeur\": 16800", "\"valeur\": 1500");
        const string option = "--avec-jeu-ouvert";
        Assert.Equal(option, CommandeMatch.DrapeauAvecJeuOuvert);
        Assert.Equal(Avant, CommandeMatch.OptionsExigeesParLeJeuOuvert);
        string entiere = string.Join(" ", Avant) + " " + option;

        foreach (string[] commande in new[] { new[] { "match", "--graine", "5", option }, new[] { "rejouer", "--graine", "5", option }, new[] { "lot", "--matchs", "1", "--differencie", option },
            new[] { "match", "--graine", "5" }.Concat(Avant.Where(a => a != "--avec-contacts-et-duels")).Append(option).ToArray() })
        {
            Resultat refus = Lancer(racine, commande);
            string dit = refus.Sortie + refus.Erreurs;
            Assert.NotEqual(0, refus.Code);
            Assert.Contains($"L'option {option} exige aussi", dit);
            Assert.Contains("Il manque : ", dit);
            Assert.Contains("Commande entière à écrire : ./simu " + (commande[0] == "lot" ? "lot --matchs 20 --differencie " : commande[0] + " --graine 42 ") + entiere, dit);
        }
        Resultat uneSeule = Lancer(racine, new[] { "match", "--graine", "5" }.Concat(Avant.Where(a => a != "--avec-contacts-et-duels")).Append(option).ToArray());
        Assert.Contains("Il manque : --avec-contacts-et-duels.", uneSeule.Sortie + uneSeule.Erreurs);
        Resultat lotOrdinaire = Lancer(racine, new[] { "lot", "--matchs", "1" }.Concat(Avant).Append(option).ToArray());
        Assert.NotEqual(0, lotOrdinaire.Code);
        Assert.Contains("--differencie", lotOrdinaire.Sortie + lotOrdinaire.Erreurs);
        Resultat factice = Lancer(Depot.CopieDesDonneesFactice(), new[] { "match", "--graine", "5" }.Concat(Avant).Append(option).ToArray());
        Assert.NotEqual(0, factice.Code);

        string[] match = new[] { "match", "--graine", "5" }.Concat(Avant).ToArray();
        Resultat sans = Lancer(racine, match);
        Resultat avec = Lancer(racine, match.Append(option).ToArray());
        Assert.Equal((0, 0), (sans.Code, avec.Code));
        string allume = CommandeMatch.LigneDuJeuOuvertAllume("l'empreinte n'est pas celle du jeu.");
        Assert.Contains("R174 à R177, R179 à R184", allume);
        Assert.Contains("R185 pas encore codée", allume);
        Assert.Contains(allume, avec.Sortie);
        Assert.DoesNotContain("Jeu ouvert (R174", sans.Sortie);
        foreach (string regle in new[] { "R174", "R175", "R176", "R177", "R179", "R180", "R181", "R182", "R183", "R184" })
            Assert.Contains("  " + regle + ", ", string.Join("\n", CommandeMatch.LignesDuJeuOuvert(new CompteursDuJeuOuvert { Regles = InterrupteursDuJeuOuvert.Allumes })));
        Assert.Empty(CommandeMatch.LignesDuJeuOuvert(null));
        Assert.Empty(CommandeMatch.LignesDuJeuOuvert(new CompteursDuJeuOuvert { Regles = InterrupteursDuJeuOuvert.Eteints }));
        Assert.NotEqual("", EmpreinteDe(avec));
        Assert.NotEqual(EmpreinteDe(sans), EmpreinteDe(avec));
        Assert.Equal(EmpreinteDe(avec), EmpreinteDe(Lancer(racine, match.Append(option).ToArray())));

        Resultat rejoue = Lancer(racine, new[] { "rejouer", "--graine", "5", "--sans-ouvrir" }.Concat(Avant).Append(option).ToArray());
        Assert.Equal(0, rejoue.Code);
        Assert.Contains(EmpreinteDe(avec), rejoue.Sortie);
        Assert.Contains("Identique au journal enregistré : OUI", rejoue.Sortie);
        Assert.Contains("Jeu ouvert (R174", rejoue.Sortie);
        Resultat rejoueSans = Lancer(racine, new[] { "rejouer", "--graine", "5", "--sans-ouvrir" }.Concat(Avant).ToArray());
        Assert.Contains("Identique au journal enregistré : NON", rejoueSans.Sortie);
        Assert.Contains(option, rejoueSans.Sortie);

        Resultat lot = Lancer(racine, new[] { "lot", "--matchs", "1", "--differencie" }.Concat(Avant).Append(option).ToArray());
        Assert.Equal(0, lot.Code);
        Assert.Contains("Jeu ouvert (R174", lot.Sortie);
        Assert.Contains("-jeu-ouvert-graines-1-a-1", lot.Sortie);
        Resultat lotSans = Lancer(racine, new[] { "lot", "--matchs", "1", "--differencie" }.Concat(Avant).ToArray());
        Assert.Equal(0, lotSans.Code);
        Assert.DoesNotContain("jeu-ouvert", lotSans.Sortie.Split('\n').Single(l => l.StartsWith("Ce rapport est enregistré dans")));

        Resultat aide = Lancer(racine, "aide");
        Assert.Contains(option, aide.Sortie);
        Assert.Contains("R174", aide.Sortie);
    }
}
