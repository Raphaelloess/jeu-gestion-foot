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

namespace Jeu.Tests.Agents;

/// <summary>
/// Lot 14 « fermer le tireur » du 2026-12-22 (R198 la défense se place où la passe arrive, R199 près du but le premier
/// arrivé sort dès la frappe, R200 on gêne le tireur de face, R201 les dépassés reviennent en courant ; spécification
/// specs/moteur-de-match/14-lot-fermer-le-tireur.md). Les scènes S147 à S152, les tests de sens de sa section 6, les
/// interrupteurs, les compteurs et les commandes.
///
/// D'OÙ VIENNENT LES NOMBRES : ceux que le moteur donne sur les scènes, comparés à ceux de la spécification. Scènes
/// ajustées (positions, jamais une valeur), chacune dite dans sa description : S151 (reculée de 18 m, hors de la zone de
/// danger, sinon le milieu y reçoit un rôle et court déjà), « s148-depasse » (A5 en (17,5 ; 3) et un gardien figé, sinon
/// hors-jeu puis passe coupée). Écarts avec la spécification, dits dans les descriptions et au LISEZMOI : S147
/// « sans-regle » (A4 marque le receveur au lieu de couvrir du côté du passeur), S148 (A5 est à 2,0 m du tireur, pas à
/// 2,9 m, et il contre le tir). S150 est un test direct du modèle du tir, sans fichier.
/// Aucun test sur un nombre de buts, de tirs ou de passes d'un match : des signaux, jamais des cibles. Les empreintes
/// « allumé » d'un match ne sont pas écrites ici.
///
/// Positions : la spécification écrit ces scènes dans le repère du but que garde A, (profondeur depuis la ligne ; v) :
/// c'est le repère (u ; v) de A, celui des situations ; dans le journal et la photo, x = u − 52,5 et y = −v.
/// La photo de numéro p est l'état à la fin du pas p : la décision et la frappe du pas p + 1 la lisent.
/// </summary>
public class TestsDuLot14
{
    private const string R198 = "defense_lit_l_arrivee", R199 = "fermeture_des_la_frappe", R200 = "pression_de_face", R201 = "retour_defensif";

    private static readonly string[] Quatre = { R198, R199, R200, R201 };

    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    private sealed record Partie(EntreeDuMatch Entree, List<LigneDuJournal> Lignes, SortedDictionary<long, PhotoDeLInstant> Photos, MoteurAgents Moteur)
    {
        public string Empreinte => ((Fin)Lignes[^1]).Empreinte;
        public Trame[] Trames => Lignes.OfType<Trame>().ToArray();
        public Evenement[] Faits => Lignes.OfType<Evenement>().ToArray();
        /// <summary>Le premier tir de la scène, ou rien.</summary>
        public Evenement? Tir => Faits.Where(e => e.Genre == "tir").OrderBy(e => e.Pas).FirstOrDefault();
        public bool But => Faits.Any(e => e.Genre == "but");
        public DecisionDesJoueurs Decision => Moteur.DecisionDuDernierMatch!;
        public long Compte(string cle) => Moteur.CompteursDuLot14!.EnEntiers().Single(x => x.Cle == cle).Valeur;
        public Trame Au(long pas) => Trames.Single(t => t.Pas == pas);
        /// <summary>La place d'un joueur à la fin du pas, en (u ; v) de A, au centimètre du journal.</summary>
        public (double U, double V) Ou(long pas, string equipe, int numero) => UV(J(Au(pas), equipe, numero).Position);
        public string Motif(long pas, string equipe, int numero) => TestsDuLot14.Motif(J(Au(pas), equipe, numero));
        /// <summary>Le pas où B10 reçoit la passe de B7 (l'événement « controle » de nature « reception »).</summary>
        public long Reception => Faits.First(e => e.Genre == "controle" && e.Equipe == "B" && e.Joueur == 10 && Champ(e, "nature") == "reception").Pas;
        /// <summary>Les joueurs de A qui portent ce motif à la fin du pas.</summary>
        public int[] QuiA(long pas, string motif) => Au(pas).JoueursA.Where(j => TestsDuLot14.Motif(j) == motif).Select(j => j.Numero).OrderBy(n => n).ToArray();
    }

    private static Partie Jouer(string situation, Action<JsonObject>? changer = null, long graine = 1, string? racine = null)
    {
        racine ??= Depot.Racine;
        if (changer != null)
        {
            if (racine == Depot.Racine) racine = Depot.CopieDesDonnees();
            string chemin = Path.Combine(racine, "donnees", "situations", situation + ".json");
            JsonObject o = JsonNode.Parse(File.ReadAllText(chemin))!.AsObject();
            changer(o);
            File.WriteAllText(chemin, o.ToJsonString());
        }
        var donnees = new DonneesDuJeu(racine);
        var photos = new SortedDictionary<long, PhotoDeLInstant>();
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus, null, p => { photos[p.Pas] = p; return null!; });
        EntreeDuMatch entree = CommandeSituation.Entree(donnees, m, donnees.LireSituation(situation), graine);
        return new Partie(entree, JournalDuMatch.Jouer(m, entree).Select(l => l.Ligne).ToList(), photos, m);
    }

    private static void Retirer(JsonObject situation, params string[] regles)
    {
        JsonArray allumees = situation["regles_allumees"]!.AsArray();
        foreach (string regle in regles)
            if (allumees.FirstOrDefault(r => (string)r! == regle) is JsonNode n) allumees.Remove(n);
    }

    private static Action<JsonObject> Sans(params string[] regles) => o => Retirer(o, regles);

    private static JsonObject JoueurDuFichier(JsonObject situation, string equipe, int numero) =>
        situation["joueurs"]!.AsArray().Select(j => j!.AsObject()).Single(j => (string)j["equipe"]! == equipe && (int)j["numero"]! == numero);

    private static void Proche(double attendu, double obtenu, string quoi, double tolerance = 0.0051) =>
        Assert.True(Math.Abs(attendu - obtenu) <= tolerance, $"{quoi} : attendu {attendu.ToString(Invariant)}, obtenu {obtenu.ToString(Invariant)}");

    private static JoueurVu Vu(PhotoDeLInstant photo, string equipe, int numero) => photo.Joueurs.Single(j => j.Equipe == equipe && j.Numero == numero);

    private static string Champ(Evenement e, string nom) => e.ChampPropre(nom)?.EnJson().Trim('"') ?? "";

    private static (double U, double V) UV(PointCm p) => ((p.X + 5250) / 100.0, -p.Y / 100.0);

    private static JoueurDeTrame J(Trame t, string equipe, int numero) => (equipe == "A" ? t.JoueursA : t.JoueursB).Single(j => j.Numero == numero);

    private static string Motif(JoueurDeTrame j) => j.ChampsAjoutes[0].Valeur.EnJson().Trim('"');

    private static double Distance((double U, double V) a, (double U, double V) b) => Math.Sqrt((a.U - b.U) * (a.U - b.U) + (a.V - b.V) * (a.V - b.V));

    /// <summary>Vrai si ce joueur est dans le triangle que font le tireur et les deux poteaux du but de A (u = 0, v = ±3,66), bords exclus.</summary>
    private static bool DansLeTriangle((double U, double V) tireur, (double U, double V) joueur)
    {
        if (!(joueur.U > 0.0 && joueur.U < tireur.U)) return false;
        double part = joueur.U / tireur.U;
        double centre = tireur.V * part, demiLargeur = ModeleDuTir.DemiLargeurDuBut * (1.0 - part);
        return Math.Abs(joueur.V - centre) < demiLargeur;
    }

    /// <summary>Le numéro du joueur qui contre ce tir, ou rien.</summary>
    private static int? ContrePar(Evenement tir) =>
        tir.ChampPropre("contre_par") is { } c && JsonNode.Parse(c.EnJson()) is JsonObject o ? (int)o["numero"]! : null;

    // ================================================================== interrupteurs

    [Fact(DisplayName = "Lot 14, interrupteurs : R198 à R201 sont éteintes par défaut dans le jeu ; AvecLot14 allume les quatre règles et aucune règle d'un autre lot ; chacune a son interrupteur (en éteindre une éteint le groupe, pas les autres) ; une situation les allume par « regles_allumees » (quatre clés, les dernières de la liste, mêmes noms dans Données et dans le moteur, sans doublon) ; R200 règle le modèle du tir, commun à la Décision et à la Physique ; les compteurs ont le préfixe « lot_14. » et des clés toutes différentes")]
    public void Interrupteurs()
    {
        var moteur = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        bool[] Lus() => new[] { moteur.AvecDefenseQuiLitLArrivee, moteur.AvecFermetureDesLaFrappe, moteur.AvecPressionDeFace, moteur.AvecRetourDefensif };
        Assert.All(Lus(), Assert.False);
        Assert.False(moteur.AvecLot14);
        moteur.AvecLot14 = true;
        Assert.True(moteur.AvecLot14);
        Assert.All(Lus(), Assert.True);
        Assert.False(moteur.AvecDefenseCollective || moteur.AvecTirEtGardien || moteur.AvecValeurDuJeu || moteur.AvecPressingSurLaPasse || moteur.AvecFermetureDesLignes
            || moteur.AvecSortirOuTenir || moteur.AvecCorrectionsDuDiagnostic || moteur.AvecSortieGardee || moteur.AvecValeurDeLaPossession || moteur.AvecContactsEtDuels
            || moteur.AvecJeuOuvert || moteur.AvecLot12 || moteur.AvecLot13);
        moteur.AvecPressionDeFace = false;
        Assert.False(moteur.AvecLot14);
        Assert.Equal(new[] { true, true, false, true }, Lus());
        moteur.AvecLot14 = false;
        Assert.All(Lus(), Assert.False);
        moteur.AvecRetourDefensif = true;
        Assert.Equal(1, Lus().Count(x => x));
        Assert.False(moteur.AvecLot14);

        Assert.Equal(Quatre, MoteurAgents.ReglesDuLot14);
        Assert.Equal(Quatre, new[] { MoteurAgents.RegleDefenseQuiLitLArrivee, MoteurAgents.RegleFermetureDesLaFrappe, MoteurAgents.ReglePressionDeFace, MoteurAgents.RegleRetourDefensif });
        Assert.Equal(MoteurAgents.ReglesQuOnPeutAllumer, LectureDesSituations.ReglesQuOnPeutAllumer);
        Assert.Equal(Quatre, MoteurAgents.ReglesQuOnPeutAllumer.SkipLast(9).TakeLast(4));
        Assert.Equal(MoteurAgents.ReglesQuOnPeutAllumer.Count, MoteurAgents.ReglesQuOnPeutAllumer.Distinct().Count());

        Assert.False(InterrupteursDuLot14.Eteints.UneRegleAllumee);
        Assert.True(InterrupteursDuLot14.Allumes.UneRegleAllumee);
        Assert.Equal(new[] { "R198", "R199", "R200", "R201" }, InterrupteursDuLot14.Eteints.Liste().Select(x => x.Nom));
        Assert.Equal(4, InterrupteursDuLot14.Allumes.Liste().Count(x => x.Allumee));
        Assert.Equal("R198, R201", new InterrupteursDuLot14(DefenseQuiLitLArrivee: true, FermetureDesLaFrappe: false, PressionDeFace: false, RetourDefensif: true).Noms());
        Assert.Equal(CompteursDuLot14.Prefixe, RenduDuLotDifferencie.PrefixeDuLot14);
        Assert.Equal("lot_14.", CompteursDuLot14.Prefixe);
        var cles = new CompteursDuLot14 { Regles = InterrupteursDuLot14.Allumes }.EnEntiers().Select(x => x.Cle).ToArray();
        Assert.Equal(cles.Length, cles.Distinct().Count());
        Assert.Equal("regles_allumees", cles[0]);
        Assert.Equal(Enumerable.Range(198, 4).Select(n => "regle.r" + n), cles.Skip(1).Take(4));

        // R200 : une scène qui l'allume règle le modèle du tir que lisent la Décision et la Physique ; sans elle, non.
        Assert.True(Jouer("s148").Decision.ModeleDuTir.AvecPressionDeFace);
        Assert.False(Jouer("s148", Sans(R200)).Decision.ModeleDuTir.AvecPressionDeFace);
        Assert.False(Jouer("s95").Decision.ModeleDuTir.AvecPressionDeFace);
    }

    // ================================================================== R198 : la défense se place où la passe arrive (S147)

    [Fact(DisplayName = "S147 (R198) « le couvreur va où la passe arrive » : B7 en (20 ; −12) passe au sol vers (16 ; 0) pour B10, qui vient au ballon et le reçoit au pas 12 en (15,84 ; 0,48) ; A5 est désigné (« cadrage ») du pas 2 à la réception, règle allumée ou non. Allumée : A4 porte « couverture » du pas 2 au pas 14 et va vers (10 ; 0), le point de couverture de l'arrivée ; aux pas 13 et 14 (le premier où B10 peut frapper) il est dans le triangle de B10 et des poteaux, en (10,18 ; −0,64) au pas 14. « sans-regle » : A4 porte « marquage » du pas 3 au pas 12, il est plus loin de (10 ; 0) à chaque pas, et hors du triangle aux pas 13 et 14 (ÉCART avec la spécification, qui l'annonçait courant vers (14,9 ; −8,9) : le constat tient, pas le mécanisme). « coupee » : A6 intercepte au pas 6, A4 couvrait pendant le vol, et dès le pas 7 la défense relit le vrai ballon (plus de couverture, A relance). « en-retrait » (arrivée à plus de 25 m) : le même journal avec et sans la règle")]
    public void S147_R198_LeCouvreurVaOuLaPasseArrive()
    {
        Partie avec = Jouer("s147"), sans = Jouer("s147-sans-regle");
        (double, double) k = (10.0, 0.0);
        foreach (Partie p in new[] { avec, sans })
        {
            Assert.Equal(12L, p.Reception);
            (double u, double v) = p.Ou(12, "B", 10);
            Proche(15.84, u, "réception, u"); Proche(0.48, v, "réception, v");
            for (long pas = 2; pas <= 12; pas++) Assert.Equal("cadrage", p.Motif(pas, "A", 5));
            Assert.Null(p.Tir);
        }
        for (long pas = 2; pas <= 14; pas++) Assert.Equal("couverture", avec.Motif(pas, "A", 4));
        for (long pas = 3; pas <= 12; pas++) Assert.Equal("marquage", sans.Motif(pas, "A", 4));
        for (long pas = 3; pas <= 14; pas++)
            Assert.True(Distance(avec.Ou(pas, "A", 4), k) < Distance(sans.Ou(pas, "A", 4), k), $"pas {pas} : avec la règle, A4 est plus près de (10 ; 0)");
        (double u4, double v4) = avec.Ou(14, "A", 4);
        Proche(10.18, u4, "A4 au pas 14, u"); Proche(-0.64, v4, "A4 au pas 14, v");
        Assert.True(Distance(avec.Ou(16, "A", 4), k) < 0.15, "avec la règle, A4 arrive en (10 ; 0)");
        foreach (long pas in new[] { 13L, 14L })
        {
            Assert.True(DansLeTriangle(avec.Ou(pas, "B", 10), avec.Ou(pas, "A", 4)), $"pas {pas} : avec la règle, A4 est dans le triangle");
            Assert.False(DansLeTriangle(sans.Ou(pas, "B", 10), sans.Ou(pas, "A", 4)), $"pas {pas} : sans la règle, A4 est hors du triangle");
        }
        // Compteur (e) : l'arrivée de la passe près du but est comptée, règle allumée ou non ; un désigné pendant le vol.
        Assert.Equal((1L, 1L), (avec.Compte("arrivees_pres_du_but"), avec.Compte("arrivees_avec_un_designe_en_vol")));
        Assert.Equal((1L, 1L), (sans.Compte("arrivees_pres_du_but"), sans.Compte("arrivees_avec_un_designe_en_vol")));
        // À l'arrivée, un couvreur dans les deux cas (il est nommé dès que B10 tient le ballon) ; avec la règle il est déjà plus près de son point K.
        Assert.Equal((1L, 1L), (avec.Compte("arrivees_avec_un_couvreur"), sans.Compte("arrivees_avec_un_couvreur")));
        Assert.True(avec.Compte("couvreur_a_k_cm") < sans.Compte("couvreur_a_k_cm"), "le couvreur est plus près de K à l'arrivée avec la règle");

        Partie coupee = Jouer("s147-coupee");
        Evenement interception = coupee.Faits.Single(e => e.Genre == "controle");
        Assert.Equal((6L, "A", 6, "interception"), (interception.Pas, interception.Equipe, interception.Joueur!.Value, Champ(interception, "nature")));
        for (long pas = 2; pas <= 6; pas++) Assert.Equal("couverture", coupee.Motif(pas, "A", 4));
        for (long pas = 7; pas <= 16; pas++) Assert.Empty(coupee.QuiA(pas, "couverture"));
        Assert.Contains(coupee.Faits, e => e.Genre == "phase" && e.Pas == 7 && e.Equipe == "A");
        Assert.Equal(0L, coupee.Compte("arrivees_pres_du_but"));

        Partie enRetrait = Jouer("s147-en-retrait"), enRetraitSans = Jouer("s147-en-retrait-sans-regle");
        Assert.Equal(enRetraitSans.Empreinte, enRetrait.Empreinte);
        Assert.NotEqual(avec.Empreinte, sans.Empreinte);
    }

    [Fact(DisplayName = "R198, test de sens 3 : sans passe attendue (S151, S152-S96) ou avec une arrivée à plus de 25 m du but (« s147-en-retrait », « s148-loin-du-but »), le même journal avec et sans la règle, au bit près ; avec une passe attendue, le couvreur va où irait celui d'un ballon tenu au point d'arrivée : sur S147, A4 au pas 14 est à moins de 0,3 m de la place qu'a, au pas 13, le couvreur de la même scène où B10 tient le ballon en (16 ; 0) (il part un pas plus tard : la passe se frappe au pas 1) ; sans la règle il en est à plus de 1 m ; sans la protection de l'axe (R97), la règle ne change rien")]
    public void R198_TestDeSens3()
    {
        foreach (string scene in new[] { "s151", "s152-s96", "s147-en-retrait", "s148-loin-du-but" })
            Assert.True(Jouer(scene).Empreinte == Jouer(scene, Sans(R198)).Empreinte, scene);

        Partie tenu = Jouer("s147", o =>
        {
            o["ballon"]!["porteur"] = new JsonObject { ["equipe"] = "B", ["numero"] = 10 };
            JsonObject b7 = JoueurDuFichier(o, "B", 7), b10 = JoueurDuFichier(o, "B", 10);
            b7["statut"] = "fige"; b7["geste"] = null;
            b10["statut"] = "fige"; b10["position"] = new JsonArray(16.0, 0.0); b10["poste"] = null;
        });
        for (long pas = 1; pas <= 13; pas++) Assert.Equal("couverture", tenu.Motif(pas, "A", 4));
        (double U, double V) place = tenu.Ou(13, "A", 4);
        Assert.True(Distance(Jouer("s147").Ou(14, "A", 4), place) < 0.3, "avec la règle");
        Assert.True(Distance(Jouer("s147-sans-regle").Ou(14, "A", 4), place) > 1.0, "sans la règle");

        // Sans la protection de l'axe (R97 éteinte : interrupteur de non-régression du moteur), R198 n'a rien à relire.
        static MoteurAgents SansAxe() => new(Moteurs.ReglagesTactiquesNonLus) { SansProtectionDeLAxe = true };
        Assert.Equal(JouerCinqMinutes(fabrique: SansAxe).Empreinte, JouerCinqMinutes(m => m.AvecDefenseQuiLitLArrivee = true, fabrique: SansAxe).Empreinte);
    }

    // ================================================================== R199 : près du but, le premier arrivé sort dès la frappe (S148)

    [Fact(DisplayName = "S148 (R199) « personne n'est à temps, quelqu'un sort » : le décor de S147, A5 posté en (13 ; 4,5), trop loin pour être à temps. Allumée : A5 est désigné (« cadrage ») du pas 2 à la réception (pas 12), A4 porte « couverture » ; B10 reçoit sous pression (0,37) ; quand il tire au pas 14, A5 est à 2,0 m devant lui (2,9 m dans la spécification) et contre le tir ; compteurs : une désignation par R199, que R126 aurait refusée, aucun changement de désigné en vol. « sans-regle » : aucun désigné ni couvreur pendant le vol, réception sans pression, A5 à 5,1 m au tir (le tir est contré par A4, resté dans l'axe). « loin-du-but » (arrivée à 30 m) : personne ne sort en vol, le même journal que sans la règle. « depasse » (A5 plus haut que le receveur) : c'est A4, non dépassé, qui sort, et A5 couvre ; « depasse-sans-regle » : personne ne sort")]
    public void S148_R199_PersonneNEstATempsQuelquUnSort()
    {
        Partie avec = Jouer("s148"), sans = Jouer("s148-sans-regle");
        Assert.Equal((12L, 12L), (avec.Reception, sans.Reception));
        for (long pas = 2; pas <= 12; pas++)
        {
            Assert.Equal(new[] { 5 }, avec.QuiA(pas, "cadrage"));
            Assert.Equal(new[] { 4 }, avec.QuiA(pas, "couverture"));
            Assert.Empty(sans.QuiA(pas, "cadrage"));
            Assert.Empty(sans.QuiA(pas, "couverture"));
            Assert.Empty(avec.QuiA(pas, "engagement"));
        }
        Evenement Controle(Partie p) => p.Faits.First(e => e.Genre == "controle" && e.Pas == 12);
        Proche(0.3724, double.Parse(Champ(Controle(avec), "pression"), Invariant), "pression à la réception, allumée", 0.00051);
        Assert.Equal(0.0, double.Parse(Champ(Controle(sans), "pression"), Invariant));

        Evenement tir = avec.Tir!, tirSans = sans.Tir!;
        Assert.Equal((14L, 14L), (tir.Pas, tirSans.Pas));
        (double U, double V) a5 = avec.Ou(14, "A", 5), b10 = avec.Ou(13, "B", 10);
        Proche(2.03, Distance(a5, b10), "A5 au tireur, allumée", 0.011);
        Assert.True(a5.U < b10.U, "A5 est devant le tireur, côté but");
        Assert.Equal(("contre", 5), (tir.Issue, ContrePar(tir)));
        Proche(5.10, Distance(sans.Ou(14, "A", 5), sans.Ou(13, "B", 10)), "A5 au tireur, sans la règle", 0.011);
        Assert.Equal(("contre", 4), (tirSans.Issue, ContrePar(tirSans)));

        Assert.Equal((1L, 1L, 0L), (avec.Compte("designations_par_r199"), avec.Compte("designations_que_r126_aurait_refusees"), avec.Compte("changements_en_vol_pres_du_but")));
        Assert.Equal((0L, 0L), (sans.Compte("designations_par_r199"), sans.Compte("designations_que_r126_aurait_refusees")));
        Assert.Equal((1L, 1L), (avec.Compte("arrivees_pres_du_but"), avec.Compte("arrivees_avec_un_designe_en_vol")));
        Assert.Equal((1L, 0L, 1L), (sans.Compte("arrivees_pres_du_but"), sans.Compte("arrivees_avec_un_designe_en_vol"), sans.Compte("arrivees_sans_designe.pas_a_temps")));

        Partie loin = Jouer("s148-loin-du-but");
        Assert.Equal(Jouer("s148-loin-du-but", Sans(R199)).Empreinte, loin.Empreinte);
        for (long pas = 2; pas <= loin.Reception; pas++) Assert.Empty(loin.QuiA(pas, "cadrage"));
        Assert.Equal((0L, 0L), (loin.Compte("designations_par_r199"), loin.Compte("arrivees_pres_du_but")));

        Partie depasse = Jouer("s148-depasse"), depasseSans = Jouer("s148-depasse-sans-regle");
        Assert.Equal((12L, 12L), (depasse.Reception, depasseSans.Reception));
        for (long pas = 2; pas <= 12; pas++)
        {
            Assert.Equal(new[] { 4 }, depasse.QuiA(pas, "cadrage"));
            Assert.Equal(new[] { 5 }, depasse.QuiA(pas, "couverture"));
            Assert.Empty(depasseSans.QuiA(pas, "cadrage"));
        }
        // Au départ du vol, A5 est dépassé par le receveur posé à l'arrivée (16 ; 0) : plus haut que lui de plus d'un mètre.
        Assert.True(depasse.Ou(2, "A", 5).U > 16.0 + 1.0);
        Assert.Equal(1L, depasse.Compte("designations_par_r199"));
    }

    [Fact(DisplayName = "R199, test de sens 4 : jamais un dépassé si un non-dépassé est mesurable (sur « s148-depasse », A5 posté de 17,2 à 19 m du but, plus près du receveur que A4 : c'est toujours A4 qui sort) ; aucun candidat (A4 figé, A5 parti de (21 ; 3) reste dépassé pendant tout le vol) : le choix de R126, inchangé (le même journal que sans la règle, aucune désignation par R199) ; jamais de tacle en vol (sur S148, S149 et « s148-depasse », du pas 2 à la réception : aucun duel, le désigné « cadre », personne n'« engage ») ; arrivée à plus de 24,5 m : le choix de R126 au bit près (« s148-loin-du-but » et S147 « en-retrait », avec et sans la règle) ; sans R126, la règle ne change rien (S148 sans « pression_sur_la_passe » : le même journal avec et sans R199)")]
    public void R199_TestDeSens4()
    {
        foreach (double u in new[] { 17.2, 17.5, 18.0, 19.0 })
        {
            Partie p = Jouer("s148-depasse", o => { JsonObject a5 = JoueurDuFichier(o, "A", 5); a5["position"] = new JsonArray(u, 3.0); a5["poste"] = new JsonArray(u, 3.0); });
            Assert.Equal("recue", p.Faits.First(e => e.Genre == "passe" && e.Pas == 1).Issue);
            Assert.True(Distance(p.Ou(1, "A", 5), (16.0, 0.0)) < Distance(p.Ou(1, "A", 4), (16.0, 0.0)), $"u = {u} : A5 part plus près de l'arrivée que A4");
            for (long pas = 2; pas < p.Reception; pas++)
                Assert.True(p.QuiA(pas, "cadrage").SequenceEqual(new[] { 4 }), $"u = {u}, pas {pas} : A4 sort, pas A5 le dépassé (désignés : {string.Join(", ", p.QuiA(pas, "cadrage"))})");
        }
        // Aucun candidat (A4 figé ne peut pas être désigné ; A5, parti de (21 ; 3), reste dépassé pendant tout le vol) : le choix de R126, inchangé.
        static void SeulUnDepasse(JsonObject o)
        {
            JsonObject a4 = JoueurDuFichier(o, "A", 4), a5 = JoueurDuFichier(o, "A", 5);
            a4["statut"] = "fige"; a4["poste"] = null;
            a5["position"] = new JsonArray(21.0, 3.0); a5["poste"] = new JsonArray(21.0, 3.0);
        }
        Partie seul = Jouer("s148-depasse", SeulUnDepasse);
        for (long pas = 2; pas < seul.Reception; pas++) Assert.True(seul.Ou(pas, "A", 5).U > 17.0, $"pas {pas} : A5 reste dépassé");
        Assert.Equal(0L, seul.Compte("designations_par_r199"));
        Assert.Equal(Jouer("s148-depasse", o => { SeulUnDepasse(o); Retirer(o, R199); }).Empreinte, seul.Empreinte);

        foreach (string scene in new[] { "s148", "s149", "s148-depasse" })
        {
            Partie p = Jouer(scene);
            Assert.DoesNotContain(p.Faits, e => e.Genre == "duel" && e.Pas <= p.Reception);
            for (long pas = 2; pas < p.Reception; pas++)
            {
                Assert.Single(p.QuiA(pas, "cadrage"));
                Assert.Empty(p.QuiA(pas, "engagement"));
            }
        }
        foreach (string scene in new[] { "s148-loin-du-but", "s147-en-retrait" })
            Assert.True(Jouer(scene).Empreinte == Jouer(scene, Sans(R199)).Empreinte, scene);
        Assert.Equal(Jouer("s148", Sans("pression_sur_la_passe", R199)).Empreinte, Jouer("s148", Sans("pression_sur_la_passe")).Empreinte);
    }

    // ================================================================== R198 et R199 ensemble (S149)

    [Fact(DisplayName = "S149 (R198 et R199) « l'autre s'échappe » : S148, mais B10 court déjà vers (16 ; 6) à 5 m/s quand la passe part vers ce point ; il reçoit au pas 13 en (17,00 ; 3,98). Allumées : A5, désigné au pas 2, le reste jusqu'à la réception (compteur des changements en vol : 0), A4 porte « couverture » pendant tout le vol ; au tir (pas 15), A5 est à 2,3 m de B10, devant lui. « sans-regle » : aucun désigné ni couvreur pendant le vol, A5 est à 6 m au tir")]
    public void S149_LAutreSEchappe()
    {
        Partie avec = Jouer("s149"), sans = Jouer("s149-sans-regle");
        Assert.Equal((13L, 13L), (avec.Reception, sans.Reception));
        (double u, double v) = avec.Ou(13, "B", 10);
        Proche(17.00, u, "réception, u"); Proche(3.98, v, "réception, v");
        for (long pas = 2; pas <= 13; pas++)
        {
            Assert.Equal(new[] { 5 }, avec.QuiA(pas, "cadrage"));
            Assert.Equal(new[] { 4 }, avec.QuiA(pas, "couverture"));
            Assert.Empty(sans.QuiA(pas, "cadrage"));
            Assert.Empty(sans.QuiA(pas, "couverture"));
        }
        Assert.Equal((1L, 0L), (avec.Compte("designations_par_r199"), avec.Compte("changements_en_vol_pres_du_but")));
        Assert.Equal((15L, 15L), (avec.Tir!.Pas, sans.Tir!.Pas));
        (double U, double V) a5 = avec.Ou(15, "A", 5), b10 = avec.Ou(15, "B", 10);
        Proche(2.31, Distance(a5, b10), "A5 au tireur, allumées", 0.011);
        Assert.True(a5.U < b10.U);
        Assert.True(Distance(sans.Ou(15, "A", 5), sans.Ou(15, "B", 10)) > 5.9);
    }

    // ================================================================== R200 : on gêne le tireur de face (S150)

    /// <summary>La photo de S150 : B10 à l'arrêt en (14 ; 0) dans le repère du but de A, et un seul adversaire de champ, A5, en (u ; v).</summary>
    private static PhotoDeLInstant PhotoDeS150(PhotoDeLInstant modele, double u, double v)
    {
        JoueurVu b10 = Vu(modele, "B", 10) with { X = 14.0 - 52.5, Y = 0.0, Vx = 0.0, Vy = 0.0 };
        JoueurVu a5 = Vu(modele, "A", 5) with { X = u - 52.5, Y = -v, Vx = 0.0, Vy = 0.0 };
        return modele with { Joueurs = new[] { b10, a5 } };
    }

    [Fact(DisplayName = "S150 (R200) « de face, de dos », test direct du modèle du tir : tireur B10 en (14 ; 0), technique du tir 50, à l'arrêt ; un seul adversaire, à 2 m. Devant, sur la ligne du but : pression 0,50, E = 1,50 ; à 45° devant (des deux côtés) : 0,35 et 1,35 ; de côté (90°, des deux côtés) : 0 et 1,00 ; derrière : 0 et 1,00 ; « sans-regle » : E = 1,50 aux quatre places. Derrière et du côté du pied fort : pied fort (allumée), pied faible (« sans-regle ») ; devant et du côté du pied fort : pied faible dans les deux cas ; du côté du pied faible : pied fort dans les deux cas. Une passe frappée dans les mêmes places : la même erreur (1,50) dans les deux cas. Sur le tireur (d = 0) : 1, comme R35")]
    public void S150_R200_DeFaceDeDos()
    {
        Partie p = Jouer("s148");
        ModeleDuTir m = p.Decision.ModeleDuTir;
        PhotoDeLInstant modele = p.Photos[1];
        double r = Math.Sqrt(2.0);
        (string Place, double U, double V, double Pression)[] places =
        {
            ("devant", 12.0, 0.0, 0.50), ("45° devant, côté v > 0", 14.0 - r, r, 0.3536), ("45° devant, côté v < 0", 14.0 - r, -r, 0.3536),
            ("de côté, v > 0", 14.0, 2.0, 0.0), ("de côté, v < 0", 14.0, -2.0, 0.0), ("derrière", 16.0, 0.0, 0.0), ("45° derrière", 14.0 + r, r, 0.0),
        };
        foreach ((string place, double u, double v, double pression) in places)
        {
            PhotoDeLInstant photo = PhotoDeS150(modele, u, v);
            JoueurVu b10 = Vu(photo, "B", 10);
            Proche(0.50, m.Pression(photo, b10), place + ", R35", 1e-9);
            Proche(pression, m.PressionDeFace(photo, b10), place + ", pression de face", 0.0001);
            m.AvecPressionDeFace = true;
            Proche(1.0 + pression, m.FacteurDErreur(photo, b10, "tir"), place + ", E allumée", 0.0001);
            Proche(1.50, m.FacteurDErreur(photo, b10, "passe"), place + ", passe, allumée", 1e-9);
            m.AvecPressionDeFace = false;
            Proche(1.50, m.FacteurDErreur(photo, b10, "tir"), place + ", E sans la règle", 1e-9);
            Proche(1.50, m.FacteurDErreur(photo, b10, "passe"), place + ", passe, sans la règle", 1e-9);
        }
        Assert.Equal("tir", ModeleDuTir.AttributDuTir);

        // Le pied (R132) : B10 attaque vers u = 0 ; visée au centre du but. Le côté de son pied fort est celui où, sans R200, un adversaire proche donne « faible ».
        string Pied(double u, double v, bool allumee)
        {
            PhotoDeLInstant photo = PhotoDeS150(modele, u, v);
            m.AvecPressionDeFace = allumee;
            string pied = m.PiedDuTir(photo, Vu(photo, "B", 10), 0.0);
            m.AvecPressionDeFace = false;
            return pied;
        }
        double fort = Pied(12.5, 1.2, false) == ModeleDuTir.PiedFaible ? 1.0 : -1.0;
        Assert.Equal((ModeleDuTir.PiedFaible, ModeleDuTir.PiedFort), (Pied(12.5, 1.2 * fort, false), Pied(12.5, -1.2 * fort, false)));
        // Derrière, du côté du pied fort.
        Assert.Equal((ModeleDuTir.PiedFaible, ModeleDuTir.PiedFort), (Pied(15.5, 1.2 * fort, false), Pied(15.5, 1.2 * fort, true)));
        // Devant, du côté du pied fort : il ferme le bon pied dans les deux cas.
        Assert.Equal((ModeleDuTir.PiedFaible, ModeleDuTir.PiedFaible), (Pied(12.5, 1.2 * fort, false), Pied(12.5, 1.2 * fort, true)));
        // Du côté du pied faible, devant ou derrière : pied fort dans les deux cas.
        foreach (double u in new[] { 12.5, 15.5 })
            Assert.Equal((ModeleDuTir.PiedFort, ModeleDuTir.PiedFort), (Pied(u, -1.2 * fort, false), Pied(u, -1.2 * fort, true)));

        // d = 0 : cos φ = 1 (R200, 1) ; le tireur sur le centre du but : tout adversaire compte comme avec R35.
        Assert.Equal(1.0, ModeleDuTir.CosinusDeFace(-38.5, 0.0, -52.5, -38.5, 0.0));
        Assert.Equal(1.0, ModeleDuTir.CosinusDeFace(-52.5, 0.0, -52.5, -50.0, 1.0));
        PhotoDeLInstant dessus = PhotoDeS150(modele, 14.0, 0.0);
        Proche(1.0, m.PressionDeFace(dessus, Vu(dessus, "B", 10)), "sur le tireur", 1e-9);
    }

    [Fact(DisplayName = "R200, test de sens 5 et 7 : (a) la pression de face n'est jamais plus grande que celle de R35 (2 000 places tirées d'une graine fixe, de un à quatre adversaires autour du tireur, et les deux gardiens ne comptent pas) ; (b) miroir gauche-droite : la même pression ; miroir des deux équipes (la scène tournée d'un demi-tour, équipes échangées) : la même pression, le même pied, le même E ; deux photos identiques : les mêmes nombres ; (c) la chance du tir est la même avec et sans les réductions exactes, règle allumée, avec un adversaire derrière le tireur et un autre devant")]
    public void R200_JamaisPlusQueR35_Miroirs_Reductions()
    {
        Partie p = Jouer("s148");
        ModeleDuTir m = p.Decision.ModeleDuTir;
        PhotoDeLInstant modele = p.Photos[1];
        JoueurVu b10 = Vu(modele, "B", 10) with { X = 14.0 - 52.5, Y = 0.0, Vx = 0.0, Vy = 0.0 };
        JoueurVu a = Vu(modele, "A", 5);
        var hasard = new Random(14);
        for (int essai = 0; essai < 2000; essai++)
        {
            int nombre = 1 + essai % 4;
            var joueurs = new List<JoueurVu> { b10 };
            for (int n = 0; n < nombre; n++)
                joueurs.Add(a with { Numero = 2 + n, Emplacement = null, X = b10.X + (hasard.NextDouble() - 0.5) * 10.0, Y = b10.Y + (hasard.NextDouble() - 0.5) * 10.0, Vx = 0.0, Vy = 0.0 });
            PhotoDeLInstant photo = modele with { Joueurs = joueurs };
            double r35 = m.Pression(photo, b10), deFace = m.PressionDeFace(photo, b10);
            Assert.True(deFace <= r35 && deFace >= 0.0 && deFace <= 1.0, $"essai {essai} : de face {deFace.ToString(Invariant)}, R35 {r35.ToString(Invariant)}");

            // Miroir gauche-droite.
            PhotoDeLInstant miroir = photo with { Joueurs = joueurs.Select(j => j with { Y = -j.Y }).ToArray() };
            Assert.Equal(deFace, m.PressionDeFace(miroir, Vu(miroir, "B", 10)));
            // Miroir des deux équipes : un demi-tour, équipes échangées.
            PhotoDeLInstant autre = photo with { Joueurs = joueurs.Select(j => j with { Equipe = j.Equipe == "A" ? "B" : "A", X = -j.X, Y = -j.Y }).ToArray() };
            JoueurVu a10 = Vu(autre, "A", 10);
            Assert.Equal(deFace, m.PressionDeFace(autre, a10), 12);
            m.AvecPressionDeFace = true;
            Assert.Equal(m.PiedDuTir(photo, b10, 0.0), m.PiedDuTir(autre, a10, 0.0));
            Assert.Equal(m.FacteurDErreur(photo, b10, "tir"), m.FacteurDErreur(autre, a10, "tir"), 12);
            Assert.Equal(m.FacteurDErreur(photo, b10, "tir"), m.FacteurDErreur(photo with { Joueurs = joueurs.ToArray() }, b10, "tir"));
            m.AvecPressionDeFace = false;
        }
    }

    [Fact(DisplayName = "R200, test de sens 5, le test exact des 196 nœuds rejoué (S83, coin bas droit à 23 m/s, règles du tir de R131 à R135, R162, R186, plus R200 ; B4 figé à 2 m derrière A10 du côté de son pied fort, B5 figé à 3 m devant lui, à 45°, de l'autre côté) : la Décision et la Physique lisent le même E (1,18 : seul B5 compte, pour 0,18) et le même pied (fort) ; pour chacun des 196 nœuds (z1 ; z2), la Physique, avec ces tirages imposés, donne l'issue que la somme du porteur compte ; la somme des poids des buts est la somme de la chance, la même avec et sans les réductions exactes. Sans R200, la même scène : E = 1,75 et pied faible")]
    public void R200_TestExact_196Noeuds()
    {
        string racine = Depot.CopieDesDonnees();
        string[] regles = { "dispersion_du_tir", "pied_du_tir", "chance_du_tir_unique", "choix_de_la_visee", "arret_du_gardien", "gardien_qui_anticipe", "gardien_qui_reagit", R200 };
        // A attaque vers u = 105 : derrière A10 (89 ; 0), c'est u < 89 ; le côté du pied fort se lit plus bas sur le modèle.
        void Decor(JsonObject o, double cote)
        {
            JsonArray joueurs = o["joueurs"]!.AsArray();
            if (joueurs.Any(j => (string)j!["equipe"]! == "B" && (int)j["numero"]! == 4)) return; // la copie est déjà décorée
            JsonObject Fige(int numero, double u, double v)
            {
                JsonObject j = JsonNode.Parse(JoueurDuFichier(o, "B", 1).ToJsonString())!.AsObject();
                j["numero"] = numero; j["statut"] = "fige"; j["position"] = new JsonArray(u, v);
                return j;
            }
            joueurs.Add(Fige(4, 87.5, 1.3 * cote));
            joueurs.Add(Fige(5, 89.0 + 2.12, -2.12 * cote)); // à 45°, à 3,00 m (2,12 m en profondeur et en largeur : des centimètres entiers)
        }
        void Regler(JsonObject o, double cote, bool avecR200)
        {
            o["regles_allumees"] = new JsonArray(regles.Where(r => avecR200 || r != R200).Select(r => (JsonNode)r!).ToArray());
            Decor(o, cote);
        }
        // Le côté du pied fort de A10 : celui où, sans R200, B4 (le plus proche) donne « faible ».
        double coin = 0.0, cote = 0.0;
        foreach (double essai in new[] { 1.0, -1.0 })
        {
            Partie sansR200 = Jouer("s83", o => Regler(o, essai, false), racine: racine);
            ModeleDuTir ms = sansR200.Decision.ModeleDuTir;
            PhotoDeLInstant ps = sansR200.Photos[1];
            coin = -ms.LargeurVisee(8);
            if (ms.PiedDuTir(ps, Vu(ps, "A", 10), coin) != ModeleDuTir.PiedFaible) continue;
            cote = essai;
            Proche(1.75, ms.FacteurDErreur(ps, Vu(ps, "A", 10), "tir"), "E sans R200", 0.006);
        }
        Assert.NotEqual(0.0, cote);

        Partie reference = Jouer("s83", o => Regler(o, cote, true), racine: racine);
        PhotoDeLInstant photo = reference.Photos[1];
        JoueurVu a10 = Vu(photo, "A", 10);
        ModeleDuTir m = reference.Decision.ModeleDuTir;
        Assert.True(m.AvecPressionDeFace && m.AvecGardienQuiReagit);
        string pied = m.PiedDuTir(photo, a10, coin);
        double e = m.FacteurDErreur(photo, a10, "tir");
        Assert.Equal(ModeleDuTir.PiedFort, pied);
        // Seul B5 compte : (1 − d / 4) × cos 45°, d = 2,12 × √2.
        Proche(1.0 + (1.0 - 2.12 * Math.Sqrt(2.0) / 4.0) / Math.Sqrt(2.0), e, "E avec R200", 1e-6);
        DispersionDuTir d = m.Dispersion(a10, 23.0, pied, e);
        GardienAuTir? gardien = m.GardienAdverse(photo, "A");
        long somme = 0;
        var ecarts = new List<string>();
        for (int i = 0; i < 14; i++)
            for (int k = 0; k < 14; k++)
            {
                double z1 = ModeleDuTir.Z[i], z2 = ModeleDuTir.Z[k];
                Partie p = Jouer("s83", o =>
                {
                    Regler(o, cote, true);
                    JsonObject geste = JoueurDuFichier(o, "A", 10)["geste"]!.AsObject();
                    geste["parametres"]!["vise_but"] = new JsonArray(coin, 0.0);
                    geste["parametres"]!["vitesse"] = 23.0;
                    geste["erreur"] = "imposee";
                    geste["tirages"] = new JsonArray(z1, z2);
                }, racine: racine);
                TrajectoireDeTir t = ModeleDuTir.Trajectoire(a10.X, a10.Y, 52.5, 1, coin, 0.0, 23.0, d, z1, z2);
                bool compte = !m.Contre(photo, a10, t) && ModeleDuTir.Cadre(t) && !m.Arrete(gardien, a10.X, a10.Y, 52.5, 1, t);
                if (compte != p.But) ecarts.Add($"({z1} ; {z2}) : compté {compte}, Physique {(p.But ? "but" : p.Tir!.Issue)}");
                if (p.But) somme += ModeleDuTir.Poids[i] * ModeleDuTir.Poids[k];
                Assert.Equal(ModeleDuTir.PiedFort, Champ(p.Tir!, "pied_du_tir"));
            }
        Assert.Empty(ecarts);
        Assert.True(somme > 0);
        Assert.Equal(somme, m.SommeDeLaChance(photo, a10, coin, 0.0, 23.0));
        Assert.Equal(somme, m.SommeDeReference(photo, a10, coin, 0.0, 23.0));
    }

    // ================================================================== R201 : les dépassés reviennent en courant (S151)

    /// <summary>La vitesse de A8 pendant le pas, en m/s, lue sur deux trames qui se suivent.</summary>
    private static double VitesseDeA8(Partie p, long pas) => Distance(p.Ou(pas, "A", 8), p.Ou(pas - 1, "A", 8)) * 10.0;

    /// <summary>Le premier pas où A8 n'est plus plus haut que le ballon (ou 0 s'il le reste jusqu'au bout).</summary>
    private static long RetourDeA8(Partie p) =>
        p.Trames.Where(t => UV(J(t, "A", 8).Position).U <= UV(t.Ballon.Position).U).Select(t => t.Pas).DefaultIfEmpty(0L).First();

    [Fact(DisplayName = "S151 (R201, l'autre bouge) « le milieu revient » : B10, déplacé avec le ballon, avance de (40 ; 3) à (36 ; 3) (scène reculée de 18 m, hors de la zone de danger) ; A8, milieu, part arrêté de (48 ; −6), sa place est en (34 ; −5), derrière le ballon. Allumée, cran 3 : il revient à 7 m/s (motif « placement », cible inchangée) et il est à la hauteur du ballon au pas 25 ; « sans-regle » : 4,9 m/s, au pas 30. « cran-1 » : 4,9 m/s, le même journal que « sans-regle » au cran 3 (contre 2,8 m/s sans la règle : il est encore plus haut que le ballon au pas 40) ; « cran-5 » : 7 m/s avec et sans la règle, le même journal. « reste-devant » (sa place est plus haut que le ballon) et « camp-adverse » (le ballon dans l'autre moitié) : la règle ne joue pas, le même journal que sans elle. Compteur : des joueurs-pas de retour défensif dans les scènes où la règle joue, aucun dans les deux dernières")]
    public void S151_R201_LeMilieuRevient()
    {
        Partie avec = Jouer("s151"), sans = Jouer("s151-sans-regle");
        foreach (long pas in new[] { 18L, 19L, 20L, 21L })
        {
            Proche(7.0, VitesseDeA8(avec, pas), $"allumée, pas {pas}", 0.16);
            Proche(4.9, VitesseDeA8(sans, pas), $"sans-regle, pas {pas}", 0.11);
            Assert.Equal(("placement", "placement"), (avec.Motif(pas, "A", 8), sans.Motif(pas, "A", 8)));
        }
        Assert.Equal((25L, 30L), (RetourDeA8(avec), RetourDeA8(sans)));
        Assert.True(avec.Compte("joueurs_pas_de_retour_defensif") > 0 && sans.Compte("joueurs_pas_de_retour_defensif") > 0, "le compteur (g) dit où la règle joue, allumée ou non");
        Assert.Equal((1L, 0L), (avec.Compte("regle.r201"), sans.Compte("regle.r201")));

        Partie cran1 = Jouer("s151-cran-1"), cran1Sans = Jouer("s151-cran-1-sans-regle");
        Assert.Equal(sans.Empreinte, cran1.Empreinte);
        Proche(2.8, VitesseDeA8(cran1Sans, 20), "cran 1, sans la règle", 0.11);
        Assert.Equal(0L, RetourDeA8(cran1Sans));
        Partie cran5 = Jouer("s151-cran-5"), cran5Sans = Jouer("s151-cran-5-sans-regle");
        Assert.Equal(cran5Sans.Empreinte, cran5.Empreinte);
        Assert.Equal(avec.Empreinte, cran5.Empreinte);
        Assert.Equal(0L, cran5.Compte("joueurs_pas_de_retour_defensif"));

        foreach (string scene in new[] { "s151-reste-devant", "s151-camp-adverse" })
        {
            Partie p = Jouer(scene);
            Assert.True(p.Empreinte == Jouer(scene, Sans(R201)).Empreinte, scene);
            Assert.Equal(0L, p.Compte("joueurs_pas_de_retour_defensif"));
        }
        Partie campAdverse = Jouer("s151-camp-adverse");
        Proche(4.9, VitesseDeA8(campAdverse, 20), "camp adverse", 0.11);
        (double u, double v) = Jouer("s151-reste-devant").Ou(40, "A", 8);
        Proche(53.0, u, "reste-devant, u"); Proche(0.0, v, "reste-devant, v");
    }

    [Fact(DisplayName = "R201, test de sens 6 : l'allure ne baisse jamais (sur S151, aux crans 1, 3 et 5, à chaque pas jusqu'à ce que A8 soit à la hauteur du ballon, il n'est jamais plus haut avec la règle que sans) ; un cran plus haut n'est jamais plus lent (au pas 20, de cran en cran, A8 n'est jamais plus haut) ; un membre de la ligne n'est jamais touché (S151 où le joueur qui revient est A3, défenseur de la ligne : le même journal avec et sans la règle) ; sans R107 (interrupteur de non-régression du moteur), la règle ne change rien (cinq minutes de match)")]
    public void R201_TestDeSens6()
    {
        (string Avec, string Sans)[] crans = { ("s151-cran-1", "s151-cran-1-sans-regle"), ("s151", "s151-sans-regle"), ("s151-cran-5", "s151-cran-5-sans-regle") };
        double avant = double.PositiveInfinity, avantSans = double.PositiveInfinity;
        foreach ((string nomAvec, string nomSans) in crans)
        {
            Partie avec = Jouer(nomAvec), sans = Jouer(nomSans);
            long retour = RetourDeA8(avec);
            for (long pas = 1; pas <= (retour == 0 ? 40 : retour); pas++)
                Assert.True(avec.Ou(pas, "A", 8).U <= sans.Ou(pas, "A", 8).U, $"{nomAvec}, pas {pas} : A8 est plus haut avec la règle que sans");
            double u = avec.Ou(20, "A", 8).U, uSans = sans.Ou(20, "A", 8).U;
            Assert.True(u <= avant && uSans <= avantSans, $"{nomAvec} : un cran plus haut n'est jamais plus lent");
            (avant, avantSans) = (u, uSans);
        }
        static void A3Revient(JsonObject o) { JoueurDuFichier(o, "A", 8)["numero"] = 3; o["affichage"]!["pastille"]!["numero"] = 3; }
        Partie ligne = Jouer("s151", A3Revient), ligneSans = Jouer("s151", o => { A3Revient(o); Retirer(o, R201); });
        Assert.Equal(ligneSans.Empreinte, ligne.Empreinte);
        Assert.NotEqual(Jouer("s151").Empreinte, ligne.Empreinte);

        static MoteurAgents SansR107() => new(Moteurs.ReglagesTactiquesNonLus) { SansCompensation = true };
        Assert.Equal(JouerCinqMinutes(fabrique: SansR107).Empreinte, JouerCinqMinutes(m => m.AvecRetourDefensif = true, fabrique: SansR107).Empreinte);
    }

    // ================================================================== miroir, et le même match deux fois

    private static void Miroir(JsonObject o)
    {
        static void Point(JsonNode? n)
        {
            if (n is JsonArray a && a.Count >= 2) a[1] = -(double)a[1]!;
        }
        foreach (JsonObject j in o["joueurs"]!.AsArray().Select(j => j!.AsObject()))
        {
            Point(j["position"]); Point(j["vitesse"]); Point(j["cible"]); Point(j["poste"]);
            if (j["geste"] is JsonObject geste && geste["parametres"] is JsonObject parametres)
            {
                Point(parametres["point_vise"]);
                if (parametres["vise_but"] is JsonArray vise) vise[0] = -(double)vise[0]!;
            }
        }
        if (o["deplacements"] is JsonArray deplacements)
            foreach (JsonObject d in deplacements.Select(d => d!.AsObject())) { Point(d["depart"]); Point(d["arrivee"]); }
    }

    [Theory(DisplayName = "Lot 14, test de sens 7, miroir gauche-droite : la même scène, tous les v changés de signe, donne à chaque pas les défenseurs de A aux places symétriques (à un centimètre près, l'arrondi du journal), avec les mêmes motifs, et les mêmes événements, jusqu'à la réception de la passe (ensuite le receveur décide avec son tirage, qui ne se met pas en miroir ; S151, sans tirage : jusqu'au bout ; S149 n'est pas dans la liste : B10 y court sans être posté, sa place de tactique ne se met pas en miroir) ; rejouée telle quelle, la même empreinte et les mêmes compteurs")]
    [InlineData("s147")]
    [InlineData("s148")]
    [InlineData("s148-depasse")]
    [InlineData("s151")]
    public void MiroirGaucheDroite(string scene)
    {
        Partie un = Jouer(scene), deux = Jouer(scene), miroir = Jouer(scene, Miroir);
        Assert.Equal(un.Empreinte, deux.Empreinte);
        Assert.Equal(un.Moteur.CompteursDuLot14!.EnEntiers(), deux.Moteur.CompteursDuLot14!.EnEntiers());
        Trame[] a = un.Trames, b = miroir.Trames;
        Assert.Equal(a.Length, b.Length);
        // Après la réception, B10 décide avec son tirage, qui ne se met pas en miroir : on compare jusqu'à la réception. S151 (aucun tirage) : jusqu'au bout.
        long jusqua = scene == "s151" ? long.MaxValue : un.Reception;
        if (scene != "s151") Assert.Equal(un.Reception, miroir.Reception);
        for (int k = 0; k < a.Length && a[k].Pas <= jusqua; k++)
            foreach (JoueurDeTrame j in a[k].JoueursA)
            {
                JoueurDeTrame autre = J(b[k], "A", j.Numero);
                Assert.True(Math.Abs(j.Position.X - autre.Position.X) <= 1 && Math.Abs(j.Position.Y + autre.Position.Y) <= 1, $"{scene}, pas {a[k].Pas}, A{j.Numero} : ({j.Position.X} ; {j.Position.Y}) contre ({autre.Position.X} ; {autre.Position.Y}) en miroir");
                Assert.Equal(Motif(j), Motif(autre));
            }
        Assert.Equal(un.Faits.Where(e => e.Pas <= jusqua).Select(e => (e.Pas, e.Genre)), miroir.Faits.Where(e => e.Pas <= jusqua).Select(e => (e.Pas, e.Genre)));
    }

    // ================================================================== S152 : les scènes d'avant tiennent

    [Fact(DisplayName = "S152 « les scènes d'avant tiennent » : S50, S79, S85 à S87, S96 à S99, S101, S102, S105, S127, S128 et S140 à S142, rejouées avec les quatre règles du lot, donnent la même empreinte qu'avant (S126 n'a pas de fichier : elle attend R178). S95 garde son constat (la ligne recule devant B9 : les mêmes trames jusqu'au pas 56, puis le tir du pas 57, mêmes événements) : seule la dispersion de ce tir change, par R200 seule (A3, éliminé, est derrière le tireur) ; S100 garde le sien (la même conduite décidée au pas 2, le même journal jusqu'au pas 11) : A10 tire ensuite au pas 12, par R200 seule (B4, éliminé, est dans son dos) ; S129 garde le sien (B8 « cadrage », B9 « couverture », B4 « alignement », aux mêmes places pour B8 et B4) : B9, couvreur dépassé, revient plus vite quand le ballon entre dans sa moitié, par R201 seule. Chaque fois, sans la règle nommée, le journal d'origine au bit près")]
    public void S152_LesScenesDAvantTiennent()
    {
        foreach (string scene in new[] { "s50", "s79", "s85", "s86", "s87", "s96", "s97", "s98", "s99", "s101", "s102", "s105", "s127", "s128", "s140", "s141", "s142" })
            Assert.True(Jouer(scene).Empreinte == Jouer("s152-" + scene).Empreinte, scene);

        static void MemesTrames(Partie avant, Partie avec, long jusqua, string scene)
        {
            foreach (Trame t in avant.Trames.Where(t => t.Pas <= jusqua))
            {
                Trame u = avec.Au(t.Pas);
                Assert.True(t.JoueursA.Select(j => (j.Numero, j.Position, Motif(j))).SequenceEqual(u.JoueursA.Select(j => (j.Numero, j.Position, Motif(j))))
                    && t.JoueursB.Select(j => (j.Numero, j.Position, Motif(j))).SequenceEqual(u.JoueursB.Select(j => (j.Numero, j.Position, Motif(j))))
                    && t.Ballon.Position == u.Ballon.Position, $"{scene}, pas {t.Pas}");
            }
        }

        // S95 : R200 seule.
        Partie s95 = Jouer("s95"), s95Avec = Jouer("s152-s95");
        Assert.NotEqual(s95.Empreinte, s95Avec.Empreinte);
        Assert.Equal(57L, s95.Tir!.Pas);
        MemesTrames(s95, s95Avec, 56, "s95");
        Assert.Equal(s95.Faits.Select(e => (e.Pas, e.Genre, e.Issue)), s95Avec.Faits.Select(e => (e.Pas, e.Genre, e.Issue)));
        Assert.NotEqual(Champ(s95.Tir!, "franchit"), Champ(s95Avec.Tir!, "franchit"));
        Assert.Equal(s95.Empreinte, Jouer("s152-s95", Sans(R200)).Empreinte);
        Assert.Equal(s95Avec.Empreinte, Jouer("s152-s95", Sans(R198, R199, R201)).Empreinte);

        // S100 : R200 seule.
        Partie s100 = Jouer("s100"), s100Avec = Jouer("s152-s100");
        Assert.NotEqual(s100.Empreinte, s100Avec.Empreinte);
        MemesTrames(s100, s100Avec, 11, "s100");
        Assert.Contains(s100Avec.Faits, e => e.Genre == "conduite" && e.Pas == 2 && e.Joueur == 10);
        Assert.Null(s100.Tir);
        Assert.Equal(12L, s100Avec.Tir!.Pas);
        Assert.Equal(s100.Empreinte, Jouer("s152-s100", Sans(R200)).Empreinte);
        Assert.Equal(s100Avec.Empreinte, Jouer("s152-s100", Sans(R198, R199, R201)).Empreinte);

        // S129 : R201 seule.
        Partie s129 = Jouer("s129"), s129Avec = Jouer("s152-s129");
        Assert.NotEqual(s129.Empreinte, s129Avec.Empreinte);
        foreach (Trame t in s129.Trames.Where(t => t.Pas >= 1))
        {
            Trame u = s129Avec.Au(t.Pas);
            Assert.Equal(("cadrage", "couverture", "alignement"), (Motif(J(u, "B", 8)), Motif(J(u, "B", 9)), Motif(J(u, "B", 4))));
            Assert.Equal((J(t, "B", 8).Position, J(t, "B", 4).Position), (J(u, "B", 8).Position, J(u, "B", 4).Position));
            // B défend le but en u = 105 : revenir, c'est avoir un x (et un u de A) plus grand.
            Assert.True(J(u, "B", 9).Position.X >= J(t, "B", 9).Position.X, $"s129, pas {t.Pas} : B9 ne revient jamais moins vite");
        }
        Proche(0.93, (J(s129Avec.Au(30), "B", 9).Position.X - J(s129.Au(30), "B", 9).Position.X) / 100.0, "s129, B9 au pas 30", 0.011);
        Assert.Equal(s129.Empreinte, Jouer("s152-s129", Sans(R201)).Empreinte);
        Assert.Equal(s129Avec.Empreinte, Jouer("s152-s129", Sans(R198, R199, R200)).Empreinte);
    }

    // ================================================================== un match : chaque interrupteur seul, tests de sens 1 et 2

    private static readonly Lazy<string> RacineDeCinqMinutes = new(() =>
    {
        string racine = Depot.CopieDesDonnees();
        Depot.Remplacer(racine, "donnees/reglages/agents.json", "\"valeur\": 16800", "\"valeur\": 3000");
        return racine;
    });

    private sealed record MatchJoue(List<LigneEcrite> Ecrites, MoteurAgents Moteur)
    {
        public string Empreinte => ((Fin)Ecrites[^1].Ligne).Empreinte;
        public Evenement[] Faits => Ecrites.Select(l => l.Ligne).OfType<Evenement>().ToArray();
        public long Compte(string cle) => Moteur.CompteursDuLot14!.EnEntiers().Single(x => x.Cle == cle).Valeur;
        public long Somme(string cle) => Moteur.CompteursDuLot14!.EnEntiers().Where(x => x.Cle.StartsWith(cle + ".", StringComparison.Ordinal)).Sum(x => x.Valeur);
    }

    /// <summary>
    /// Cinq minutes de jeu (dans une copie des données), tout ce qui précède le lot 14 allumé (chantiers 1 à 5, corrections,
    /// valeur de la possession, jeu ouvert, lots 12 et 13), puis le moteur tel que « regler » le règle. « fabrique » : un
    /// moteur construit avec un interrupteur de non-régression (R97 ou R107 éteinte).
    /// </summary>
    private static MatchJoue JouerCinqMinutes(Action<MoteurAgents>? regler = null, long graine = 42, Func<MoteurAgents>? fabrique = null)
    {
        PreparationDuMatch preparation = PreparationDuMatch.Preparer(RacineDeCinqMinutes.Value, "agents", "base");
        MoteurAgents moteur = fabrique?.Invoke() ?? (MoteurAgents)preparation.Moteur;
        moteur.AvecPressingSurLaPasse = true;
        moteur.AvecTirEtGardien = true;
        moteur.AvecValeurDuJeu = true;
        CommandeMatch.AllumerLaDefenseCollective(moteur);
        moteur.AvecCorrectionsDuDiagnostic = true;
        moteur.AvecValeurDeLaPossession = true;
        moteur.AvecContactsEtDuels = true;
        moteur.AvecJeuOuvert = true;
        moteur.AvecLot12 = true;
        moteur.AvecLot13 = true;
        regler?.Invoke(moteur);
        return new MatchJoue(JournalDuMatch.Jouer(moteur, preparation.Entree(graine, false)).ToList(), moteur);
    }

    private static readonly Lazy<MatchJoue> Eteint = new(() => JouerCinqMinutes());
    private static readonly Lazy<MatchJoue> ToutAllume = new(() => JouerCinqMinutes(m => m.AvecLot14 = true));

    private static readonly string[] CompteursDeR199 = { "designations_par_r199", "designations_que_r126_aurait_refusees" };

    [Fact(DisplayName = "R198 à R201, tests de sens 1 et 2 (cinq minutes de la graine 42 sur « base », tout jusqu'au lot 13 allumé) : lot éteint, les compteurs de R199 restent à zéro et ceux d'« avant » se lisent (frappes, arrivées près du but, joueurs-pas où R201 jouerait) ; chaque interrupteur seul n'allume que sa règle, donne une autre empreinte que l'état éteint, et seule R199 fait bouger les compteurs de R199 ; R199 sans R126 (« pression sur la passe » éteinte) ne change rien ; les quatre ensemble : une autre empreinte, la même d'un match à l'autre")]
    public void ChaqueInterrupteurSeul()
    {
        MatchJoue eteint = Eteint.Value;
        Assert.Equal(0L, eteint.Compte("regles_allumees"));
        foreach (string cle in CompteursDeR199) Assert.True(eteint.Compte(cle) == 0, $"lot éteint : « {cle} » vaut {eteint.Compte(cle)}");
        Assert.True(eteint.Somme("frappes") > 0);
        Assert.True(eteint.Compte("arrivees_pres_du_but") > 0);
        Assert.True(eteint.Compte("joueurs_pas_de_retour_defensif") > 0);
        Assert.Equal(eteint.Somme("frappes"), eteint.Somme("corps_0.tirs") + eteint.Somme("corps_1.tirs") + eteint.Somme("corps_2.tirs"));

        (string Regle, Action<MoteurAgents> Allumer)[] parRegle =
        {
            ("r198", m => m.AvecDefenseQuiLitLArrivee = true),
            ("r199", m => m.AvecFermetureDesLaFrappe = true),
            ("r200", m => m.AvecPressionDeFace = true),
            ("r201", m => m.AvecRetourDefensif = true),
        };
        var empreintes = new List<string> { eteint.Empreinte };
        foreach ((string regle, Action<MoteurAgents> allumer) in parRegle)
        {
            MatchJoue m = JouerCinqMinutes(allumer);
            Assert.Equal((1L, 1L), (m.Compte("regles_allumees"), m.Compte("regle." + regle)));
            Assert.Equal(1L, Enumerable.Range(198, 4).Sum(n => m.Compte("regle.r" + n)));
            Assert.True(m.Empreinte != eteint.Empreinte, $"{regle} seule : la même empreinte que l'état éteint");
            if (regle == "r199") Assert.True(m.Compte("designations_par_r199") > 0, "R199 seule : aucune désignation");
            else foreach (string cle in CompteursDeR199) Assert.True(m.Compte(cle) == 0, $"{regle} seule : « {cle} » vaut {m.Compte(cle)}");
            empreintes.Add(m.Empreinte);
        }
        Assert.Equal(empreintes.Count, empreintes.Distinct().Count());

        static void SansR126(MoteurAgents m) => m.AvecPressionSurLaPasse = false;
        MatchJoue sansR126 = JouerCinqMinutes(SansR126), r199SansR126 = JouerCinqMinutes(m => { SansR126(m); m.AvecFermetureDesLaFrappe = true; });
        Assert.Equal(sansR126.Empreinte, r199SansR126.Empreinte);
        Assert.Equal(0L, CompteursDeR199.Sum(r199SansR126.Compte));

        Assert.Equal(ToutAllume.Value.Empreinte, JouerCinqMinutes(m => m.AvecLot14 = true).Empreinte);
        Assert.DoesNotContain(ToutAllume.Value.Empreinte, empreintes);
        Assert.Equal(4L, Enumerable.Range(198, 4).Sum(n => ToutAllume.Value.Compte("regle.r" + n)));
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
        "--avec-corrections-du-diagnostic", "--avec-valeur-de-la-possession", "--avec-contacts-et-duels", "--avec-jeu-ouvert", "--avec-lot-12", "--avec-lot-13" };

    private static string EmpreinteDe(Resultat r) => Regex.Match(r.Sortie, @"[0-9a-f]{4}\.[0-9a-f]{4}\.[0-9a-f]{4}").Value;

    [Fact(DisplayName = "Lot 14, commandes : « --avec-lot-14 » sans les dix options d'avant (chantiers 1 à 5, corrections, valeur de la possession, jeu ouvert, lots 12 et 13) est refusée en clair par « match », « rejouer » et « lot --differencie », avec ce qui manque et la commande entière à écrire, et de même s'il en manque une seule ; « --avec-sortie-gardee » n'est pas exigée ; refusée dans un lot ordinaire et pour un autre moteur ; avec elles, « match » dit que le lot est allumé et écrit le bloc « Lot 14 », l'empreinte change et se répète ; sans l'option, le bloc n'est pas écrit ; « rejouer » accepte l'option et retrouve le match ; « lot --differencie » l'accepte et range son rapport dans un dossier « -lot-13-lot-14 » ; « aide » la décrit")]
    public void Commandes()
    {
        string racine = Depot.CopieDesDonnees();
        Depot.Remplacer(racine, "donnees/reglages/agents.json", "\"valeur\": 16800", "\"valeur\": 1500");
        const string option = "--avec-lot-14";
        Assert.Equal(option, CommandeMatch.DrapeauAvecLot14);
        Assert.Equal(Avant, CommandeMatch.OptionsExigeesParLeLot14);
        Assert.DoesNotContain("--avec-sortie-gardee", CommandeMatch.OptionsExigeesParLeLot14);
        string entiere = string.Join(" ", Avant) + " " + option;

        foreach (string[] commande in new[] { new[] { "match", "--graine", "5", option }, new[] { "rejouer", "--graine", "5", option }, new[] { "lot", "--matchs", "1", "--differencie", option },
            new[] { "match", "--graine", "5" }.Concat(Avant.Where(a => a != "--avec-lot-13")).Append(option).ToArray() })
        {
            Resultat refus = Lancer(racine, commande);
            string dit = refus.Sortie + refus.Erreurs;
            Assert.NotEqual(0, refus.Code);
            Assert.Contains($"L'option {option} exige aussi", dit);
            Assert.Contains("Il manque : ", dit);
            Assert.Contains("Commande entière à écrire : ./simu " + (commande[0] == "lot" ? "lot --matchs 20 --differencie " : commande[0] + " --graine 42 ") + entiere, dit);
        }
        Resultat uneSeule = Lancer(racine, new[] { "match", "--graine", "5" }.Concat(Avant.Where(a => a != "--avec-lot-13")).Append(option).ToArray());
        Assert.Contains("Il manque : --avec-lot-13.", uneSeule.Sortie + uneSeule.Erreurs);
        Resultat lotOrdinaire = Lancer(racine, new[] { "lot", "--matchs", "1" }.Concat(Avant).Append(option).ToArray());
        Assert.NotEqual(0, lotOrdinaire.Code);
        Assert.Contains("--differencie", lotOrdinaire.Sortie + lotOrdinaire.Erreurs);
        Resultat factice = Lancer(Depot.CopieDesDonneesFactice(), new[] { "match", "--graine", "5" }.Concat(Avant).Append(option).ToArray());
        Assert.NotEqual(0, factice.Code);

        string[] match = new[] { "match", "--graine", "5" }.Concat(Avant).ToArray();
        Resultat sans = Lancer(racine, match);
        Resultat avec = Lancer(racine, match.Append(option).ToArray());
        Assert.Equal((0, 0), (sans.Code, avec.Code));
        string allume = CommandeMatch.LigneDuLot14Allume("l'empreinte n'est pas celle du jeu.");
        Assert.Contains("R198 à R201", allume);
        Assert.Contains(allume, avec.Sortie);
        Assert.DoesNotContain("Lot 14 (R198", sans.Sortie);
        Assert.NotEmpty(CommandeMatch.LignesDuLot14(new CompteursDuLot14 { Regles = InterrupteursDuLot14.Allumes }));
        Assert.Empty(CommandeMatch.LignesDuLot14(null));
        Assert.Empty(CommandeMatch.LignesDuLot14(new CompteursDuLot14 { Regles = InterrupteursDuLot14.Eteints }));
        Assert.Contains(CommandeMatch.LignesDuLot14(new CompteursDuLot14 { Regles = InterrupteursDuLot14.Allumes })[0], avec.Sortie);
        Assert.NotEqual("", EmpreinteDe(avec));
        Assert.NotEqual(EmpreinteDe(sans), EmpreinteDe(avec));
        Assert.Equal(EmpreinteDe(avec), EmpreinteDe(Lancer(racine, match.Append(option).ToArray())));

        Resultat rejoue = Lancer(racine, new[] { "rejouer", "--graine", "5", "--sans-ouvrir" }.Concat(Avant).Append(option).ToArray());
        Assert.Equal(0, rejoue.Code);
        Assert.Contains(EmpreinteDe(avec), rejoue.Sortie);
        Assert.Contains("Identique au journal enregistré : OUI", rejoue.Sortie);
        Assert.Contains("Lot 14 (R198", rejoue.Sortie);
        Resultat rejoueSans = Lancer(racine, new[] { "rejouer", "--graine", "5", "--sans-ouvrir" }.Concat(Avant).ToArray());
        Assert.NotEqual(0, rejoueSans.Code);
        Assert.Contains("Identique au journal enregistré : NON", rejoueSans.Sortie);

        Resultat lot = Lancer(racine, new[] { "lot", "--matchs", "1", "--differencie" }.Concat(Avant).Append(option).ToArray());
        Assert.Equal(0, lot.Code);
        Assert.Contains("Lot 14 (R198", lot.Sortie);
        Assert.Contains("-lot-13-lot-14-graines-1-a-1", lot.Sortie);
        Resultat lotSans = Lancer(racine, new[] { "lot", "--matchs", "1", "--differencie" }.Concat(Avant).ToArray());
        Assert.Equal(0, lotSans.Code);
        Assert.DoesNotContain("lot-14", lotSans.Sortie.Split('\n').Single(l => l.StartsWith("Ce rapport est enregistré dans")));
        Assert.DoesNotContain("Lot 14 (R198", lotSans.Sortie);

        Resultat aide = Lancer(racine, "aide");
        Assert.Contains(option, aide.Sortie);
        Assert.Contains("R198", aide.Sortie);
    }
}
