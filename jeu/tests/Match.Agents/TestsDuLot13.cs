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
/// Lot 13 « le gardien au moment du tir » du 2026-12-22 (R193 pendant la passe il se place face à l'endroit où elle
/// arrive, R194 il ne s'avance pas plus que la passe suivante ne le permet, R195 il se pose avant la frappe, R196 pris à
/// contre-pied, R197 la mi-temps efface les suites d'un duel ; spécification
/// specs/moteur-de-match/13-lot-gardien-au-tir.md). Les scènes S140 à S146, les tests de sens de sa section 6, les
/// interrupteurs, les compteurs et les commandes.
///
/// D'OÙ VIENNENT LES NOMBRES : ceux que le moteur donne sur les scènes, comparés à ceux de la spécification. Scènes
/// ajustées (positions, jamais une valeur), chacune dite dans sa description : S141 et S142 (le receveur A10 est libre et
/// posé en (20 ; 10,35) : un joueur figé ne contrôle pas le ballon, et libre il vient à sa rencontre), « s141-coupee » (B6
/// libre sur la ligne de passe), S144 (B1 part en retard sur sa place, pour qu'on voie le plafond des pas chassés).
/// Aucun test sur un nombre de buts, de tirs ou de passes d'un match : des signaux, jamais des cibles. Les empreintes
/// « allumé » ne sont pas écrites ici.
///
/// Positions : la spécification écrit ces scènes dans le repère du but gardé (profondeur depuis la ligne ; v) ; les
/// situations sont en (u ; v) de A, u = 105 − profondeur ; dans le journal et la photo, x = u − 52,5 et y = −v.
/// La photo de numéro p est l'état à la fin du pas p : la décision et la frappe du pas p + 1 la lisent.
/// </summary>
public class TestsDuLot13
{
    private const string R193 = "gardien_suit_la_passe", R194 = "gardien_garde_la_passe", R195 = "gardien_pose", R196 = "contre_pied_du_gardien",
        R197 = "pause_efface_les_duels";

    private static readonly string[] Cinq = { R193, R194, R195, R196, R197 };

    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    private sealed record Partie(EntreeDuMatch Entree, List<LigneDuJournal> Lignes, SortedDictionary<long, PhotoDeLInstant> Photos, MoteurAgents Moteur)
    {
        public string Empreinte => ((Fin)Lignes[^1]).Empreinte;
        public Trame[] Trames => Lignes.OfType<Trame>().ToArray();
        public Evenement[] Faits => Lignes.OfType<Evenement>().ToArray();
        public Evenement? Tir => Faits.SingleOrDefault(e => e.Genre == "tir");
        public bool But => Faits.Any(e => e.Genre == "but");
        public Evenement? Arret => Faits.SingleOrDefault(e => e.Genre == "arret");
        public DecisionDesJoueurs Decision => Moteur.DecisionDuDernierMatch!;
        public long Compte(string cle) => Moteur.CompteursDuLot13!.EnEntiers().Single(x => x.Cle == cle).Valeur;
        /// <summary>Le gardien B1 sur la photo de la fin du pas « pas », dans le repère du but gardé : (profondeur ; v), et sa vitesse.</summary>
        public (double P, double V, double Vitesse) B1(long pas)
        {
            JoueurVu g = Vu(Photos[pas], "B", 1);
            return (52.5 - g.X, -g.Y, Math.Sqrt(g.Vx * g.Vx + g.Vy * g.Vy));
        }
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

    private static JsonObject JoueurDuFichier(JsonObject situation, string equipe, int numero) =>
        situation["joueurs"]!.AsArray().Select(j => j!.AsObject()).Single(j => (string)j["equipe"]! == equipe && (int)j["numero"]! == numero);

    private static void Proche(double attendu, double obtenu, string quoi, double tolerance = 0.0051) =>
        Assert.True(Math.Abs(attendu - obtenu) <= tolerance, $"{quoi} : attendu {attendu.ToString(Invariant)}, obtenu {obtenu.ToString(Invariant)}");

    private static JoueurVu Vu(PhotoDeLInstant photo, string equipe, int numero) => photo.Joueurs.Single(j => j.Equipe == equipe && j.Numero == numero);

    private static string Champ(Evenement e, string nom) => e.ChampPropre(nom)?.EnJson().Trim('"') ?? "";

    private static JoueurDeTrame J(Trame t, string equipe, int numero) => (equipe == "A" ? t.JoueursA : t.JoueursB).Single(j => j.Numero == numero);

    private static string Motif(JoueurDeTrame j) => j.ChampsAjoutes[0].Valeur.EnJson().Trim('"');

    /// <summary>Le pas de la réception de la passe par A10 (l'événement « controle » de nature « reception »).</summary>
    private static long PasDeLaReception(Partie p) => p.Faits.Single(e => e.Genre == "controle" && e.Equipe == "A" && e.Joueur == 10).Pas;

    // ================================================================== interrupteurs

    [Fact(DisplayName = "Lot 13, interrupteurs : R193 à R197 sont éteintes par défaut dans le jeu ; AvecLot13 allume les cinq règles et aucune règle d'un autre lot ; chacune a son interrupteur (en éteindre une éteint le groupe, pas les autres) ; une situation les allume par « regles_allumees » (cinq clés, juste avant les quatre du lot 14 dans la liste) ; les compteurs ont le préfixe « lot_13. » et des clés toutes différentes")]
    public void Interrupteurs()
    {
        var moteur = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        bool[] Lus() => new[] { moteur.AvecGardienQuiSuitLaPasse, moteur.AvecGardienQuiGardeLaPasse, moteur.AvecGardienPose, moteur.AvecContrePiedDuGardien, moteur.AvecPauseQuiEffaceLesDuels };
        Assert.All(Lus(), Assert.False);
        Assert.False(moteur.AvecLot13);
        moteur.AvecLot13 = true;
        Assert.True(moteur.AvecLot13);
        Assert.All(Lus(), Assert.True);
        Assert.False(moteur.AvecDefenseCollective || moteur.AvecTirEtGardien || moteur.AvecValeurDuJeu || moteur.AvecPressingSurLaPasse || moteur.AvecFermetureDesLignes
            || moteur.AvecSortirOuTenir || moteur.AvecCorrectionsDuDiagnostic || moteur.AvecSortieGardee || moteur.AvecValeurDeLaPossession || moteur.AvecContactsEtDuels
            || moteur.AvecJeuOuvert || moteur.AvecLot12 || moteur.AvecGardienQuiReagit);
        moteur.AvecGardienPose = false;
        Assert.False(moteur.AvecLot13);
        Assert.Equal(new[] { true, true, false, true, true }, Lus());
        moteur.AvecLot13 = false;
        Assert.All(Lus(), Assert.False);
        moteur.AvecContrePiedDuGardien = true;
        Assert.Equal(1, Lus().Count(x => x));
        Assert.False(moteur.AvecLot13);

        Assert.Equal(Cinq, MoteurAgents.ReglesDuLot13);
        Assert.Equal(Cinq, new[] { MoteurAgents.RegleGardienQuiSuitLaPasse, MoteurAgents.RegleGardienQuiGardeLaPasse, MoteurAgents.RegleGardienPose,
            MoteurAgents.RegleContrePiedDuGardien, MoteurAgents.ReglePauseQuiEffaceLesDuels });
        Assert.Equal(MoteurAgents.ReglesQuOnPeutAllumer, LectureDesSituations.ReglesQuOnPeutAllumer);
        Assert.Equal(Cinq, MoteurAgents.ReglesQuOnPeutAllumer.SkipLast(13).TakeLast(5));
        Assert.Equal(MoteurAgents.ReglesQuOnPeutAllumer.Count, MoteurAgents.ReglesQuOnPeutAllumer.Distinct().Count());

        Assert.False(InterrupteursDuLot13.Eteints.UneRegleAllumee);
        Assert.True(InterrupteursDuLot13.Allumes.UneRegleAllumee);
        Assert.Equal(new[] { "R193", "R194", "R195", "R196", "R197" }, InterrupteursDuLot13.Eteints.Liste().Select(x => x.Nom));
        Assert.Equal(5, InterrupteursDuLot13.Allumes.Liste().Count(x => x.Allumee));
        Assert.Equal("R193, R196", new InterrupteursDuLot13(GardienQuiSuitLaPasse: true, GardienQuiGardeLaPasse: false, GardienPose: false, ContrePiedDuGardien: true, PauseQuiEffaceLesDuels: false).Noms());
        Assert.Equal(CompteursDuLot13.Prefixe, RenduDuLotDifferencie.PrefixeDuLot13);
        Assert.Equal("lot_13.", CompteursDuLot13.Prefixe);
        var cles = new CompteursDuLot13 { Regles = InterrupteursDuLot13.Allumes }.EnEntiers().Select(x => x.Cle).ToArray();
        Assert.Equal(cles.Length, cles.Distinct().Count());
        Assert.Equal("regles_allumees", cles[0]);
        Assert.Equal(Enumerable.Range(193, 5).Select(n => "regle.r" + n), cles.Skip(1).Take(5));
        Assert.Equal(9, CompteursDuLot13.AvanceesEssayees);
    }

    // ================================================================== R194 : il ne s'avance pas plus que la passe suivante ne le permet (S140)

    [Fact(DisplayName = "S140 (R194) « seul, il sort ; à deux, il garde » : A10 tient le ballon en (20 ; 0), A9 en (14 ; 12), en jeu. Allumée : B1 se pose en (2 ; 0), le plus grand danger y est la passe à A9 (0,80 m de but ouvert, contre 3,38 m s'il s'avançait à 5,5 m ; le tir immédiat de A10 : 0,16 m à 2 m, 0 à 5,5 m) ; « sans-regle » : (5,5 ; 0) ; « seul » (A9 retiré) et « en-retrait » (A9 en (33 ; 0)) : (5,5 ; 0), aucun danger ne le retient")]
    public void S140_R194_SeulIlSortADeuxIlGarde()
    {
        Partie avec = Jouer("s140"), sans = Jouer("s140-sans-regle"), seul = Jouer("s140-seul"), enRetrait = Jouer("s140-en-retrait");
        (double p, double v, double w) = avec.B1(39);
        Proche(2.0, p, "allumée, profondeur"); Proche(0.0, v, "allumée, v"); Assert.Equal(0.0, w);
        foreach ((Partie partie, string nom) in new[] { (sans, "sans-regle"), (seul, "seul"), (enRetrait, "en-retrait") })
        {
            (double pp, double vv, double ww) = partie.B1(39);
            Proche(5.5, pp, nom + ", profondeur"); Proche(0.0, vv, nom + ", v"); Assert.Equal(0.0, ww);
        }
        // Les nombres de la spécification, par le calcul même de la règle.
        PhotoDeLInstant photo = avec.Photos[0];
        JoueurVu g = Vu(photo, "B", 1), a10 = Vu(photo, "A", 10);
        DecisionDesJoueurs d = avec.Decision;
        Proche(1.032, Math.Sqrt(6 * 6 + 12 * 12) / 13.0, "T", 0.001);
        Proche(1.28, d.TrajetPossible(g, Math.Sqrt(6 * 6 + 12 * 12) / 13.0), "R");
        (double tir2, double passe2, double plafond) = d.DangersALAvancee(photo, g, a10, 2.0);
        (double tir55, double passe55, _) = d.DangersALAvancee(photo, g, a10, 5.5);
        Proche(5.5, plafond, "a_max");
        Proche(0.16, tir2, "tir immédiat à 2 m"); Proche(0.80, passe2, "passe suivante à 2 m");
        Assert.Equal(0.0, tir55); Proche(3.38, passe55, "passe suivante à 5,5 m");
        Proche(0.16, d.ButOuvert(g, 2.0, 0.0, 20.0, 0.0), "O(G ; Y) à 2 m");
        // Compteurs (c) : 40 pas, rang 0 (« gardien.avancee_tir ») chaque fois, la passe décide ; seul : rang 8 (le plafond), aucun danger.
        Assert.Equal((40L, 40L, 0L, 8000L, 22000L), (avec.Compte("avancee_choisie.0"), avec.Compte("pas_ou_la_passe_decide"), avec.Compte("pas_sans_danger"), avec.Compte("avancees_choisies_cm"), avec.Compte("plafonds_cm")));
        Assert.Equal((40L, 0L, 40L), (seul.Compte("avancee_choisie.8"), seul.Compte("pas_ou_la_passe_decide"), seul.Compte("pas_sans_danger")));
        Assert.Equal(0L, Enumerable.Range(0, 9).Sum(i => sans.Compte($"avancee_choisie.{i}")));
    }

    [Fact(DisplayName = "R194, test de sens 3 : les neuf avancées essayées vont de « gardien.avancee_tir » au plafond de R163 et R137, bornes comprises, en croissant ; sur S140, à chacune des neuf avancées, ajouter le partenaire A9 ne fait jamais baisser le plus grand danger calculé (et le tir immédiat ne change pas) ; sur cinq minutes de match, la somme des avancées choisies ne dépasse pas celle des plafonds")]
    public void R194_JamaisMoinsJamaisPlus()
    {
        for (int i = 0; i < 9; i++)
        {
            double a = DecisionDesJoueurs.AvanceeEssayee(2.0, 5.5, i);
            Assert.InRange(a, 2.0, 5.5);
            if (i > 0) Assert.True(a > DecisionDesJoueurs.AvanceeEssayee(2.0, 5.5, i - 1));
        }
        Assert.Equal((2.0, 5.5), (DecisionDesJoueurs.AvanceeEssayee(2.0, 5.5, 0), DecisionDesJoueurs.AvanceeEssayee(2.0, 5.5, 8)));
        Partie avec = Jouer("s140"), seul = Jouer("s140-seul");
        JoueurVu g = Vu(avec.Photos[0], "B", 1);
        for (int i = 0; i < 9; i++)
        {
            double a = DecisionDesJoueurs.AvanceeEssayee(2.0, 5.5, i);
            var deux = avec.Decision.DangersALAvancee(avec.Photos[0], g, Vu(avec.Photos[0], "A", 10), a);
            var un = seul.Decision.DangersALAvancee(seul.Photos[0], Vu(seul.Photos[0], "B", 1), Vu(seul.Photos[0], "A", 10), a);
            Assert.Equal(un.Tir, deux.Tir);
            Assert.Equal(0.0, un.Passe);
            Assert.True(Math.Max(deux.Tir, deux.Passe) >= Math.Max(un.Tir, un.Passe), $"avancée {a}");
        }
        MatchJoue m = ToutAllume.Value;
        long choix = Enumerable.Range(0, 9).Sum(i => m.Compte($"avancee_choisie.{i}"));
        Assert.True(choix > 0);
        Assert.True(m.Compte("avancees_choisies_cm") <= m.Compte("plafonds_cm"));
        Assert.True(m.Compte("avancees_choisies_cm") >= 200 * choix - choix, "jamais moins de 2 m en moyenne (au centimètre d'arrondi près)");
    }

    // ================================================================== R193 : il va où la passe arrive (S141)

    [Fact(DisplayName = "S141 (R193 et R194) « il part avec la passe » : A7 en (20 ; −8) passe au sol à A10, qui vient au ballon et le reçoit vers (20 ; 7,3). Allumées : B1 part de sa place (1,86 ; −0,95) dès le premier pas du vol, freine, et il est à l'arrêt (vitesse 0) sur la photo où le ballon arrive, à 0,05 m de sa place ; « sans-regle » : parti de (5,13 ; −2,22), il court encore à plus de 3 m/s à la réception, à plus d'un mètre de sa place ; « r193-seule » : il part du bon côté mais court encore, à 0,95 m de sa place ; « coupee » : B6 intercepte, il n'y a plus de passe attendue et B1 revient au vrai ballon")]
    public void S141_R193_IlPartAvecLaPasse()
    {
        Partie avec = Jouer("s141"), sans = Jouer("s141-sans-regle"), seule = Jouer("s141-r193-seule"), coupee = Jouer("s141-coupee");
        long arrivee = PasDeLaReception(avec);
        Assert.Equal(13L, arrivee);
        Assert.Equal(arrivee, PasDeLaReception(sans));
        // Allumées : arrêté à l'arrivée, à sa place.
        (double p, double v, double w) = avec.B1(arrivee);
        Assert.Equal(0.0, w);
        Proche(1.87, p, "allumées, profondeur à l'arrivée", 0.02); Proche(0.93, v, "allumées, v à l'arrivée", 0.02);
        Assert.Equal((1L, 1L, 1L, 5L), (avec.Compte("arrivees_a_portee_de_tir"), avec.Compte("arrivees_gardien_a_l_arret"), avec.Compte("arrivees_gardien_pret"), avec.Compte("distances_manquantes_cm")));
        Assert.True(avec.Compte("pas_de_freinage") > 0);
        // Dès le premier pas du vol, la passe attendue est lue (W, pas le ballon) : il part vers les v croissants pendant que le ballon est encore à v < 0.
        Assert.NotNull(avec.Decision.LaPasseAttendue(avec.Photos[1]));
        Assert.True(avec.B1(4).V > avec.B1(1).V + 0.2 && avec.Photos[4].Ballon.Y > 0.0, "il part avant que le ballon ait passé l'axe");
        // Sans les règles : sa place file, il court encore à la réception.
        (_, _, double wSans) = sans.B1(arrivee);
        Assert.True(wSans > 3.0, $"sans-regle : {wSans} m/s à la réception");
        Assert.Equal((1L, 0L, 0L), (sans.Compte("arrivees_a_portee_de_tir"), sans.Compte("arrivees_gardien_a_l_arret"), sans.Compte("arrivees_gardien_pret")));
        Assert.True(sans.Compte("distances_manquantes_cm") > 100);
        // R193 seule : il part du bon côté, mais 4,4 m à faire : il n'arrive pas.
        (_, _, double wSeule) = seule.B1(arrivee);
        Assert.True(wSeule > 3.0, $"r193-seule : {wSeule} m/s à la réception");
        Assert.Equal((1L, 0L, 95L), (seule.Compte("arrivees_a_portee_de_tir"), seule.Compte("arrivees_gardien_a_l_arret"), seule.Compte("distances_manquantes_cm")));
        Assert.True(seule.B1(6).V > sans.B1(6).V, "R193 seule : il est parti plus tôt du bon côté que sans la règle");
        // Coupée : après l'interception, plus de passe attendue, il quitte la course vers W.
        Evenement interception = coupee.Faits.Single(e => e.Genre == "possession" && e.Issue == "interception");
        Assert.Equal(("B", 6), (interception.Equipe, interception.Joueur));
        Assert.Null(coupee.Decision.LaPasseAttendue(coupee.Photos[interception.Pas]));
        Assert.Equal(0L, coupee.Compte("arrivees_a_portee_de_tir"));
        Assert.True(Math.Abs(coupee.B1(25).V) < 1.0 && coupee.B1(25).P > 5.0, "le ballon est à B6, dans l'axe : B1 se replace sur lui");
    }

    // ================================================================== R195 : il se pose avant la frappe (S142, S144)

    [Fact(DisplayName = "S142 (R195) « en retard, il se pose quand même » : S141, B1 posté en (5 ; −3), à 5 m de sa place. Allumée : il court, freine cinq pas, et sur la photo où le ballon arrive il est à 0,60 m/s, sous la vitesse d'arrêt net (1,2 m/s) : prêt, à 2,41 m de sa place (la passe était attendue un pas plus tard : le receveur est venu au ballon) ; « sans-regle » : il est lancé à 4 m/s à la réception")]
    public void S142_R195_EnRetardIlSePoseQuandMeme()
    {
        Partie avec = Jouer("s142"), sans = Jouer("s142-sans-regle");
        long arrivee = PasDeLaReception(avec);
        Assert.Equal(13L, arrivee);
        (_, _, double w) = avec.B1(arrivee);
        ModeleDuTir m = avec.Decision.ModeleDuTir;
        double s = m.VitesseDArretNet(Vu(avec.Photos[0], "B", 1));
        Proche(1.2, s, "s");
        Proche(0.60, w, "allumée, vitesse à l'arrivée", 0.01);
        Assert.True(w <= s);
        Assert.Equal((1L, 0L, 1L, 241L, 5L), (avec.Compte("arrivees_a_portee_de_tir"), avec.Compte("arrivees_gardien_a_l_arret"), avec.Compte("arrivees_gardien_pret"), avec.Compte("distances_manquantes_cm"), avec.Compte("pas_de_freinage")));
        // Il a couru avant de freiner : plus de 3 m/s en route.
        Assert.True(Enumerable.Range(1, (int)arrivee).Max(k => avec.B1(k).Vitesse) > 3.0);
        (_, _, double wSans) = sans.B1(arrivee);
        Proche(4.0, wSans, "sans-regle, vitesse à l'arrivée", 0.05);
        Assert.Equal((1L, 0L, 0L, 0L), (sans.Compte("arrivees_a_portee_de_tir"), sans.Compte("arrivees_gardien_a_l_arret"), sans.Compte("arrivees_gardien_pret"), sans.Compte("pas_de_freinage")));
    }

    [Fact(DisplayName = "S144 (R195, 2) « il suit le dribble » : A7, seul, porte le ballon de (15 ; −15) à (15 ; +15) à 5 m/s ; B1 part de (2 ; −2), en retard sur sa place. Allumée : il ne dépasse jamais 3 m/s (les pas chassés), et au centre il suit sa place à 1,7 à 2,0 m/s ; « sans-regle » : il la rattrape à 3,6 m/s, puis la suit de même")]
    public void S144_R195_IlSuitLeDribble()
    {
        Partie avec = Jouer("s144"), sans = Jouer("s144-sans-regle");
        double Max(Partie p) => p.Photos.Keys.Max(k => p.B1(k).Vitesse);
        Assert.True(Max(avec) <= 3.0 + 1e-9, $"allumée : {Max(avec)} m/s");
        Proche(3.0, Max(avec), "allumée, vitesse la plus haute", 0.001);
        Proche(3.59, Max(sans), "sans-regle, vitesse la plus haute", 0.01);
        double[] auCentre = avec.Photos.Where(x => Math.Abs(x.Value.Ballon.Y) <= 5.0).Select(x => avec.B1(x.Key).Vitesse).ToArray();
        Assert.True(auCentre.Min() > 1.7 && auCentre.Max() < 2.0, $"au centre : de {auCentre.Min()} à {auCentre.Max()} m/s");
        Assert.True(avec.Compte("pas_chasses") > 50);
        Assert.Equal(0L, sans.Compte("pas_chasses"));
    }

    [Fact(DisplayName = "R195, 1 : N(x), le nombre de pas pour s'arrêter (s = 1,2 m/s, 0,6 m/s perdus par pas) : 0 à l'arrêt ; 1 jusqu'à 1,2 m/s ; 2 à 1,75 ; 3 à 1,85 ; 5 à 3,55 ; 6 à 3,7 ; sans freinage possible, sans fin")]
    public void R195_PasPourSArreter()
    {
        Assert.Equal(new long[] { 0, 1, 1, 2, 2, 3, 5, 6 }, new[] { 0.0, 0.5, 1.2, 1.21, 1.75, 1.85, 3.55, 3.7 }.Select(x => DecisionDesJoueurs.PasPourSArreter(x, 1.2, 0.6)));
        Assert.Equal(long.MaxValue, DecisionDesJoueurs.PasPourSArreter(3.0, 1.2, 0.0));
    }

    // ================================================================== R196 : pris à contre-pied (S143)

    private static (GardienAuTir G, double Tg, double Delta, double Tau, double C, bool ContrePied, bool Arrete) AuTir(Partie p)
    {
        PhotoDeLInstant photo = p.Photos[0];
        JoueurVu a10 = Vu(photo, "A", 10);
        ModeleDuTir m = p.Decision.ModeleDuTir;
        GardienAuTir g = m.GardienAdverse(photo, "A")!;
        DispersionDuTir d = m.Dispersion(a10, 23.0, m.PiedDuTir(photo, a10, -3.16), m.FacteurDErreur(photo, a10, "tir"));
        TrajectoireDeTir t = ModeleDuTir.Trajectoire(a10.X, a10.Y, 52.5, 1, -3.16, 0.0, 23.0, d, 0.0, 0.0);
        Assert.True(ModeleDuTir.AuPlanDuGardien(g, a10.X, a10.Y, 52.5, 1, t, out double tg, out double ey, out double delta, out double eh));
        double tau = tg - g.Reaction;
        bool contrePied = false;
        if (g.ExcesDeVitesse > 0.0) ModeleDuTir.CourseAuMomentDuTir(g, tg, ey, eh, g.Reaction, out delta, out tau, out contrePied);
        Assert.Equal(contrePied, m.AContrePied(g, a10.X, a10.Y, 52.5, 1, t));
        return (g, tg, delta, tau, m.Couverture(g, tau + g.Reaction), contrePied, m.Arrete(g, a10.X, a10.Y, 52.5, 1, t));
    }

    [Fact(DisplayName = "S143 (R196) « à contre-pied » : le tir de S132 (23 m, 23 m/s, v = +3,16, sans erreur), B1 à 5,5 m, t_g = 0,768 s. B1 court à 3 m/s à l'opposé du ballon : 0,18 m de dérive, 0,30 s de freinage, Δ = 2,64 m contre C = 2,15 m : but (compteur : 1 tir à contre-pied, 1 but) ; « vers-le-ballon » : Δ = 2,29 m contre C = 3,05 m, arrêté ; « pret » (1,2 m/s : x = 0) : Δ = 2,46 m contre C = 3,05 m, arrêté ; « sans-regle » : arrêté, sa vitesse n'est pas lue")]
    public void S143_R196_AContrePied()
    {
        Partie avec = Jouer("s143"), vers = Jouer("s143-vers-le-ballon"), pret = Jouer("s143-pret"), sans = Jouer("s143-sans-regle");
        Assert.True(avec.But);
        Assert.Null(avec.Arret);
        foreach (Partie p in new[] { vers, pret, sans })
        {
            Assert.False(p.But);
            Assert.Equal("capte", p.Arret!.Issue);
        }
        var a = AuTir(avec);
        Proche(0.768, a.Tg, "t_g", 0.001);
        Proche(1.8, a.G.ExcesDeVitesse, "x"); Proche(6.0, a.G.Freinage, "f");
        Proche(0.18, a.G.ExcesDeVitesse * a.G.Reaction, "dérive"); Proche(0.30, a.G.ExcesDeVitesse / a.G.Freinage, "freinage");
        Proche(2.64, a.Delta, "Δ à l'opposé"); Proche(2.15, a.C, "C à l'opposé");
        Assert.True(a.ContrePied && !a.Arrete);
        var b = AuTir(vers);
        Proche(2.29, b.Delta, "Δ vers le ballon"); Proche(3.05, b.C, "C vers le ballon");
        Assert.True(!b.ContrePied && b.Arrete);
        var c = AuTir(pret);
        Assert.Equal(0.0, c.G.ExcesDeVitesse);
        Proche(2.46, c.Delta, "Δ prêt"); Proche(3.05, c.C, "C prêt");
        Assert.True(c.Arrete);
        var e = AuTir(sans);
        Assert.Equal((0.0, 0.0), (e.G.ExcesDeVitesse, e.G.VitesseEnLargeur));
        Proche(2.46, e.Delta, "Δ sans la règle"); Proche(3.05, e.C, "C sans la règle");
        // Compteurs (a), (b), (e) : la vitesse du gardien se lit règle allumée ou non ; le contre-pied, règle allumée seulement.
        Assert.Equal((1L, 300L, 550L, 0L, 0L), (avec.Compte("frappes.18_25"), avec.Compte("vitesse_cm_par_s.18_25"), avec.Compte("avancee_cm.18_25"), avec.Compte("gardien_arrete.18_25"), avec.Compte("gardien_pret.18_25")));
        Assert.Equal((1L, 1L, 1L, 1L), (avec.Compte("cadres.en_course.pres.18_25"), avec.Compte("buts.en_course.pres.18_25"), avec.Compte("tirs_a_contre_pied"), avec.Compte("buts_a_contre_pied")));
        Assert.Equal((1L, 0L, 0L), (vers.Compte("cadres.en_course.pres.18_25"), vers.Compte("buts.en_course.pres.18_25"), vers.Compte("tirs_a_contre_pied")));
        Assert.Equal((1L, 1L, 1L), (pret.Compte("cadres.pret.pres.18_25"), pret.Compte("gardien_arrete.18_25"), pret.Compte("gardien_pret.18_25")));
        Assert.Equal((300L, 1L, 0L), (sans.Compte("vitesse_cm_par_s.18_25"), sans.Compte("cadres.en_course.pres.18_25"), sans.Compte("tirs_a_contre_pied")));
    }

    [Fact(DisplayName = "R196, test de sens 5 : à la vitesse d'arrêt net ou moins, le même arrêt que R135 au bit près (« s143-pret » avec et sans la règle : la même empreinte) ; à contre-pied, jamais plus couvert qu'à l'arrêt, et vers le ballon jamais moins (course en largeur de 0 à 7 m/s, des deux côtés, t_g de 0,2 à 1,5 s) ; sans R186 ou sans R135, la règle ne change rien (même empreinte)")]
    public void R196_PretCommeR135_ContrePiedJamaisPlusCouvert()
    {
        Partie pret = Jouer("s143-pret");
        Assert.Equal(pret.Empreinte, Jouer("s143-pret", o => Retirer(o, R196)).Empreinte);
        Partie sans186 = Jouer("s143", o => Retirer(o, "gardien_qui_reagit")), sans186ni196 = Jouer("s143", o => Retirer(o, "gardien_qui_reagit", R196));
        Assert.Equal(sans186ni196.Empreinte, sans186.Empreinte);
        Partie sans135 = Jouer("s143", o => Retirer(o, "arret_du_gardien")), sans135ni196 = Jouer("s143", o => Retirer(o, "arret_du_gardien", R196));
        Assert.Equal(sans135ni196.Empreinte, sans135.Empreinte);

        Partie p = Jouer("s143");
        ModeleDuTir m = p.Decision.ModeleDuTir;
        GardienAuTir arrete = m.GardienAdverse(p.Photos[0], "A")! with { VitesseEnLargeur = 0.0, ExcesDeVitesse = 0.0, Freinage = 0.0 };
        double s = m.VitesseDArretNet(Vu(p.Photos[0], "B", 1));
        foreach (double ecartY in new[] { -3.5, -2.4, -1.0, -0.5, 0.5, 1.0, 2.4, 3.5 })
            for (int dixieme = 0; dixieme <= 70; dixieme += 5)
                foreach (int cote in new[] { -1, 1 })
                    for (double tg = 0.2; tg <= 1.5; tg += 0.1)
                    {
                        double wv = cote * dixieme / 10.0, x = Math.Max(0.0, Math.Abs(wv) - s);
                        if (!(x > 0.0)) continue;
                        GardienAuTir g = arrete with { VitesseEnLargeur = wv, ExcesDeVitesse = x, Freinage = 6.0 };
                        ModeleDuTir.CourseAuMomentDuTir(g, tg, ecartY, 0.0, g.Reaction, out double delta, out double tau, out bool contrePied);
                        double marge = m.Couverture(g, tau + g.Reaction) - delta, margeArrete = m.Couverture(arrete, tg) - Math.Abs(ecartY);
                        bool versLeBallon = wv * ecartY > 0.0;
                        if (contrePied) Assert.True(marge <= margeArrete + 1e-12, $"à contre-pied plus couvert : écart {ecartY}, w_v {wv}, t_g {tg}");
                        if (versLeBallon && !contrePied) Assert.True(marge >= margeArrete - 1e-12, $"vers le ballon moins couvert : écart {ecartY}, w_v {wv}, t_g {tg}");
                        if (contrePied) Assert.False(versLeBallon && Math.Abs(ecartY) > x * g.Reaction);
                    }
    }

    [Theory(DisplayName = "R196, test de sens 5, le test exact des 196 nœuds rejoué avec un gardien à 3 m/s (règles du tir de R131 à R135, R162, R186 et R196) : pour chacun des 196 nœuds (z1 ; z2), la Physique, avec ces tirages imposés, donne l'issue que la somme du porteur compte avec le gardien en course ; la somme des poids des buts est la somme de la chance, la même avec et sans les réductions exactes ; et elle n'est pas celle du gardien arrêté quand il court à l'opposé")]
    [InlineData("s143")]
    [InlineData("s143-vers-le-ballon")]
    public void R196_TestExact_196Noeuds(string scene)
    {
        string racine = Depot.CopieDesDonnees();
        string[] regles = { "dispersion_du_tir", "pied_du_tir", "chance_du_tir_unique", "choix_de_la_visee", "arret_du_gardien", "gardien_qui_anticipe", "gardien_qui_reagit", R196 };
        void Regler(JsonObject o) => o["regles_allumees"] = new JsonArray(regles.Select(r => (JsonNode)r!).ToArray());
        Partie reference = Jouer(scene, Regler, racine: racine);
        PhotoDeLInstant photo = reference.Photos[0];
        JoueurVu a10 = Vu(photo, "A", 10);
        ModeleDuTir m = reference.Decision.ModeleDuTir;
        Assert.True(m.ContrePiedDuGardien);
        const double vise = -3.16;
        DispersionDuTir d = m.Dispersion(a10, 23.0, m.PiedDuTir(photo, a10, vise), m.FacteurDErreur(photo, a10, "tir"));
        GardienAuTir gardien = m.GardienAdverse(photo, "A")!;
        Proche(1.8, gardien.ExcesDeVitesse, "x");
        long somme = 0;
        var ecarts = new List<string>();
        for (int i = 0; i < 14; i++)
            for (int k = 0; k < 14; k++)
            {
                double z1 = ModeleDuTir.Z[i], z2 = ModeleDuTir.Z[k];
                Partie p = Jouer(scene, o =>
                {
                    Regler(o);
                    JsonObject geste = JoueurDuFichier(o, "A", 10)["geste"]!.AsObject();
                    geste["erreur"] = "imposee";
                    geste["tirages"] = new JsonArray(z1, z2);
                }, racine: racine);
                TrajectoireDeTir t = ModeleDuTir.Trajectoire(a10.X, a10.Y, 52.5, 1, vise, 0.0, 23.0, d, z1, z2);
                bool compte = !m.Contre(photo, a10, t) && ModeleDuTir.Cadre(t) && !m.Arrete(gardien, a10.X, a10.Y, 52.5, 1, t);
                if (compte != p.But) ecarts.Add($"({z1} ; {z2}) : compté {compte}, Physique {(p.But ? "but" : p.Tir!.Issue)}");
                if (p.But) somme += ModeleDuTir.Poids[i] * ModeleDuTir.Poids[k];
            }
        Assert.Empty(ecarts);
        Assert.Equal(somme, m.SommeDeLaChance(photo, a10, vise, 0.0, 23.0));
        Assert.Equal(somme, m.SommeDeReference(photo, a10, vise, 0.0, 23.0));
        // Le même tir, le gardien arrêté au même endroit : la chance du tireur n'est pas la même quand il court à l'opposé.
        PhotoDeLInstant arrete = photo with { Joueurs = photo.Joueurs.Select(j => j.EstGardien ? j with { Vx = 0.0, Vy = 0.0 } : j).ToArray() };
        long sommeArrete = m.SommeDeLaChance(arrete, Vu(arrete, "A", 10), vise, 0.0, 23.0);
        if (scene == "s143") Assert.True(somme > sommeArrete, $"à l'opposé : {somme} contre {sommeArrete} gardien arrêté");
        else Assert.True(somme <= sommeArrete, $"vers le ballon : {somme} contre {sommeArrete} gardien arrêté");
    }

    [Fact(DisplayName = "R196, R158 et test de sens 6 : la chance estimée par le tireur (réflexes du gardien inconnus, marges M0 et M1) est la même avec et sans les réductions exactes pour les neuf zones, gardien en course des deux côtés ; miroir gauche-droite et miroir des deux équipes : les mêmes sommes ; deux photos identiques : la même somme")]
    public void R196_EstimeeReductionsMiroir()
    {
        foreach (string scene in new[] { "s143", "s143-vers-le-ballon" })
        {
            Partie p = Jouer(scene);
            ModeleDuTir m = p.Decision.ModeleDuTir;
            Assert.True(m.ContrePiedDuGardien && m.AvecPorteeEstimee);
            PhotoDeLInstant photo = p.Photos[0];
            JoueurVu a10 = Vu(photo, "A", 10);
            PhotoDeLInstant copie = photo with { Joueurs = photo.Joueurs.ToArray() };
            PhotoDeLInstant gaucheDroite = photo with
            {
                Joueurs = photo.Joueurs.Select(j => j with { Y = -j.Y, Vy = -j.Vy }).ToArray(),
                Ballon = photo.Ballon with { Y = -photo.Ballon.Y },
            };
            PhotoDeLInstant equipes = photo with
            {
                SensDeA = -photo.SensDeA,
                Joueurs = photo.Joueurs.Select(j => j with { X = -j.X, Y = -j.Y, Vx = -j.Vx, Vy = -j.Vy }).ToArray(),
                Ballon = photo.Ballon with { X = -photo.Ballon.X, Y = -photo.Ballon.Y },
            };
            foreach (double y in new[] { -3.16, -1.0, 0.0, 1.0, 3.16 })
                foreach (double h in new[] { 0.0, 1.2, 2.0 })
                {
                    long somme = m.SommeDeLaChance(photo, a10, y, h, 23.0);
                    Assert.True(somme == m.SommeDeReference(photo, a10, y, h, 23.0), $"{scene}, réductions, visée ({y} ; {h})");
                    Assert.True(somme == m.SommeDeLaChance(copie, Vu(copie, "A", 10), y, h, 23.0), $"{scene}, copie, visée ({y} ; {h})");
                    long gd = m.SommeDeLaChance(gaucheDroite, Vu(gaucheDroite, "A", 10), -y, h, 23.0), eq = m.SommeDeLaChance(equipes, Vu(equipes, "A", 10), -y, h, 23.0);
                    Assert.True(somme == gd, $"{scene}, miroir gauche-droite, visée ({y} ; {h}) : {somme} contre {gd}");
                    Assert.True(somme == eq, $"{scene}, miroir des équipes, visée ({y} ; {h}) : {somme} contre {eq}");
                }
        }
    }

    // ================================================================== test de sens 6 : miroirs des scènes

    private static void Miroir(JsonObject o)
    {
        static void Point(JsonNode? n)
        {
            if (n is JsonArray a && a.Count >= 2) a[1] = -(double)a[1]!;
        }
        foreach (JsonObject j in o["joueurs"]!.AsArray().Select(j => j!.AsObject()))
        {
            Point(j["position"]); Point(j["vitesse"]); Point(j["cible"]);
            if (j["geste"] is JsonObject geste && geste["parametres"] is JsonObject parametres)
            {
                Point(parametres["point_vise"]);
                if (parametres["vise_but"] is JsonArray vise) vise[0] = -(double)vise[0]!;
            }
        }
        if (o["deplacements"] is JsonArray deplacements)
            foreach (JsonObject d in deplacements.Select(d => d!.AsObject())) { Point(d["depart"]); Point(d["arrivee"]); }
    }

    [Theory(DisplayName = "Lot 13, test de sens 6, miroir gauche-droite : la même scène, tous les v changés de signe, donne à chaque pas le gardien B1 à la place symétrique (au centimètre du journal) et les mêmes événements, jusqu'à la frappe quand le tireur décide son tir (son tirage ne se met pas en miroir) ; rejouée telle quelle, la même empreinte")]
    [InlineData("s140")]
    [InlineData("s141")]
    [InlineData("s142")]
    [InlineData("s143")]
    [InlineData("s144")]
    public void MiroirGaucheDroite(string scene)
    {
        Partie un = Jouer(scene), miroir = Jouer(scene, Miroir);
        Assert.Equal(un.Empreinte, Jouer(scene).Empreinte);
        Trame[] a = un.Trames, b = miroir.Trames;
        Assert.Equal(a.Length, b.Length);
        // Le tirage d'un tir que le tireur décide (son point dans la zone, sa dispersion) ne se met pas en miroir : on compare jusqu'à la frappe.
        long jusqua = un.Tir is Evenement tir && scene != "s143" ? tir.Pas : long.MaxValue;
        Assert.Equal(un.Tir?.Pas, miroir.Tir?.Pas);
        for (int k = 0; k < a.Length && a[k].Pas <= jusqua; k++)
        {
            PointCm pa = J(a[k], "B", 1).Position, pb = J(b[k], "B", 1).Position;
            Assert.True(pa.X == pb.X && pa.Y == -pb.Y, $"{scene}, pas {a[k].Pas} : ({pa.X} ; {pa.Y}) contre ({pb.X} ; {pb.Y}) en miroir");
            Assert.Equal(Motif(J(a[k], "B", 1)), Motif(J(b[k], "B", 1)));
        }
        Assert.Equal(un.Faits.Where(e => e.Pas <= jusqua).Select(e => (e.Pas, e.Genre)), miroir.Faits.Where(e => e.Pas <= jusqua).Select(e => (e.Pas, e.Genre)));
        if (jusqua == long.MaxValue)
            foreach ((string cle, long valeur) in un.Moteur.CompteursDuLot13!.EnEntiers()) Assert.True(valeur == miroir.Compte(cle), $"{scene}, compteur « {cle} »");
    }

    // ================================================================== S146 : les scènes d'avant tiennent

    [Fact(DisplayName = "S146 « les scènes d'avant tiennent » : S85, S86, S87, S132 et S133 rejouées avec les cinq règles du lot donnent la même empreinte qu'avant (le gardien y ferme, sort, monte ou arrête comme avant) ; S101 et S108 gardent leur constat (le gardien A1 se pose en (1,44 ; 1,83) et en (5,5 ; 0)) : seule son allure change dans le dernier mètre (les pas chassés de R195)")]
    public void S146_LesScenesDAvantTiennent()
    {
        foreach (string scene in new[] { "s85", "s86", "s87", "s132", "s133" })
            Assert.True(Jouer(scene).Empreinte == Jouer("s146-" + scene).Empreinte, scene);
        foreach ((string scene, double profondeur, double v) in new[] { ("s101", 1.44, 1.83), ("s108", 5.5, 0.0) })
        {
            Partie avant = Jouer(scene), avec = Jouer("s146-" + scene);
            Assert.NotEqual(avant.Empreinte, avec.Empreinte);
            foreach (Partie p in new[] { avant, avec })
            {
                PointCm fin = J(p.Trames[^1], "A", 1).Position;
                Proche(profondeur, (fin.X + 5250) / 100.0, scene + ", profondeur"); Proche(v, Math.Abs(fin.Y) / 100.0, scene + ", v");
            }
            Assert.True(avec.Compte("pas_chasses") > 0);
            // Sans R195, la scène rejouée est la scène d'avant.
            Assert.Equal(avant.Empreinte, Jouer("s146-" + scene, o => Retirer(o, R195)).Empreinte);
        }
    }

    // ================================================================== R197 : la mi-temps efface les suites d'un duel (S145)

    private static readonly Lazy<string> RacineDeCinqMinutes = new(() =>
    {
        string racine = Depot.CopieDesDonnees();
        Depot.Remplacer(racine, "donnees/reglages/agents.json", "\"valeur\": 16800", "\"valeur\": 3000");
        return racine;
    });

    private sealed record MatchJoue(List<LigneEcrite> Ecrites, SortedDictionary<long, PhotoDeLInstant> Photos, MoteurAgents Moteur)
    {
        public string Empreinte => ((Fin)Ecrites[^1].Ligne).Empreinte;
        public Evenement[] Faits => Ecrites.Select(l => l.Ligne).OfType<Evenement>().ToArray();
        public long Compte(string cle) => Moteur.CompteursDuLot13!.EnEntiers().Single(x => x.Cle == cle).Valeur;
        /// <summary>Le dernier pas de la première période.</summary>
        public long Pause => Faits.First(e => e.Genre == "fin_de_periode").Pas;
    }

    /// <summary>Cinq minutes de jeu (dans une copie des données), le moteur tel que « regler » le règle ; « lots » : tout ce qui précède le lot 13 allumé (chantiers 1 à 5, corrections, valeur de la possession, jeu ouvert, lot 12).</summary>
    private static MatchJoue JouerCinqMinutes(Action<MoteurAgents>? regler = null, long graine = 42, bool lots = true)
    {
        PreparationDuMatch preparation = PreparationDuMatch.Preparer(RacineDeCinqMinutes.Value, "agents", "base");
        var photos = new SortedDictionary<long, PhotoDeLInstant>();
        var moteur = lots ? (MoteurAgents)preparation.Moteur : new MoteurAgents(Moteurs.ReglagesTactiquesNonLus, null, p => { photos[p.Pas] = p; return null!; });
        if (lots)
        {
            moteur.AvecPressingSurLaPasse = true;
            moteur.AvecTirEtGardien = true;
            moteur.AvecValeurDuJeu = true;
            CommandeMatch.AllumerLaDefenseCollective(moteur);
            moteur.AvecCorrectionsDuDiagnostic = true;
            moteur.AvecValeurDeLaPossession = true;
            moteur.AvecContactsEtDuels = true;
            moteur.AvecJeuOuvert = true;
            moteur.AvecLot12 = true;
        }
        regler?.Invoke(moteur);
        return new MatchJoue(JournalDuMatch.Jouer(moteur, preparation.Entree(graine, false)).ToList(), photos, moteur);
    }

    private static readonly Lazy<MatchJoue> Eteint = new(() => JouerCinqMinutes());
    private static readonly Lazy<MatchJoue> ToutAllume = new(() => JouerCinqMinutes(m => m.AvecLot13 = true));

    [Fact(DisplayName = "S145 (R197), test direct (cinq minutes de la graine 52, le jeu tel qu'il est réglé) : éteinte, à l'ouverture de la seconde période un joueur est encore « éliminé » par un duel de la première et deux sont encore dans le délai entre deux duels (compteurs 1 et 2) ; allumée, plus aucun joueur ne porte ces marques sur la photo du coup d'envoi ; la première période est la même ligne pour ligne, la seconde non ; graine 18, règle allumée : un joueur éliminé juste avant une sortie de but en cours de période le reste (seule la pause efface) ; graine 1, sans élimination ni duel à la pause : la même empreinte")]
    public void S145_R197_LaMiTempsEffaceLeDuel()
    {
        MatchJoue sans = JouerCinqMinutes(graine: 52, lots: false), avec = JouerCinqMinutes(m => m.AvecPauseQuiEffaceLesDuels = true, graine: 52, lots: false);
        long pause = sans.Pause;
        Assert.Equal(pause, avec.Pause);
        Assert.Equal((1L, 2L, 0L), (sans.Compte("elimines_a_la_pause"), sans.Compte("en_delai_de_duel_a_la_pause"), sans.Compte("regles_allumees")));
        // Les compteurs disent ce qu'il y avait à effacer, règle allumée ou non.
        Assert.Equal((1L, 2L, 1L, 1L), (avec.Compte("elimines_a_la_pause"), avec.Compte("en_delai_de_duel_a_la_pause"), avec.Compte("regles_allumees"), avec.Compte("regle.r197")));
        // La photo du coup d'envoi de la seconde période (celle que lit le premier pas joué).
        // Le pas pause + 1 est le pas d'ouverture (ni décision ni physique, R5) : le premier pas joué est pause + 2, sur la photo de numéro pause + 1.
        PhotoDeLInstant ouvertureSans = sans.Photos[pause + 1], ouvertureAvec = avec.Photos[pause + 1];
        Assert.Equal(1, ouvertureSans.Joueurs.Count(j => j.ElimineJusquAuPas is long fin && fin >= pause + 2));
        Assert.True(ouvertureSans.Joueurs.Count(j => j.PasDuDernierDuelAuSol != null) >= 2);
        Assert.All(ouvertureAvec.Joueurs, j => Assert.True(j.ElimineJusquAuPas == null && j.PasDuDernierDuelAuSol == null, $"{j.Equipe}{j.Numero} porte encore une marque de duel"));
        // Seulement entre deux périodes : la première période est la même, ligne pour ligne.
        int fin1 = sans.Ecrites.FindIndex(l => l.Ligne is Evenement { Genre: "fin_de_periode" });
        Assert.Equal(sans.Ecrites.Take(fin1 + 1).Select(l => l.Texte), avec.Ecrites.Take(fin1 + 1).Select(l => l.Texte));
        Assert.NotEqual(sans.Empreinte, avec.Empreinte);
        // … et, règle allumée, un joueur éliminé juste avant un ballon mort en cours de période le reste (graine 18 : A3 est encore
        // éliminé quand le ballon sort au pas 4399, et aux pas suivants, jusqu'au pas 4402).
        MatchJoue autre = JouerCinqMinutes(m => m.AvecPauseQuiEffaceLesDuels = true, graine: 18, lots: false);
        Evenement mort = autre.Faits.Single(e => e.Genre == "ballon_mort" && e.Pas == 4399);
        Assert.Equal("sortie_de_but", mort.Issue);
        Assert.True(mort.Pas > autre.Pause + 1);
        foreach (long pas in new[] { 4399L, 4400L, 4401L })
            Assert.Equal(4402L, autre.Photos[pas].Joueurs.Single(j => j.Equipe == "A" && j.Numero == 3).ElimineJusquAuPas);
        Assert.All(autre.Photos[autre.Pause + 1].Joueurs, j => Assert.True(j.ElimineJusquAuPas == null && j.PasDuDernierDuelAuSol == null));

        MatchJoue calme = JouerCinqMinutes(graine: 1, lots: false), calmeAvec = JouerCinqMinutes(m => m.AvecPauseQuiEffaceLesDuels = true, graine: 1, lots: false);
        Assert.Equal((0L, 0L), (calme.Compte("elimines_a_la_pause"), calme.Compte("en_delai_de_duel_a_la_pause")));
        Assert.Equal(calme.Empreinte, calmeAvec.Empreinte);
    }

    // ================================================================== un match : chaque interrupteur seul, tests de sens 1, 2 et 4

    private static readonly string[] CompteursDeR194 = Enumerable.Range(0, 9).Select(i => $"avancee_choisie.{i}").Concat(new[] { "avancees_choisies_cm", "plafonds_cm", "pas_ou_la_passe_decide", "pas_sans_danger" }).ToArray();
    private static readonly string[] CompteursDeR195 = { "pas_de_freinage", "pas_chasses" };
    private static readonly string[] CompteursDeR196 = { "tirs_a_contre_pied", "buts_a_contre_pied" };

    [Fact(DisplayName = "R193 à R197, tests de sens 1 et 2 (cinq minutes de la graine 42 sur « base », tout jusqu'au lot 12 allumé) : lot éteint, aucun compteur propre à une règle ne bouge ; chaque interrupteur seul n'allume que sa règle et ne fait bouger que ses compteurs ; R195 sans R193 ne change rien (même empreinte) ; R193 sans R136, R194 sans R163 : même empreinte que sans elles ; R197 seule : même empreinte si personne n'est éliminé ni en délai de duel à la pause ; les cinq ensemble : une autre empreinte, la même d'un match à l'autre")]
    public void ChaqueInterrupteurSeul()
    {
        MatchJoue eteint = Eteint.Value;
        string[] propres = CompteursDeR194.Concat(CompteursDeR195).Concat(CompteursDeR196).ToArray();
        Assert.Equal(0L, eteint.Compte("regles_allumees"));
        foreach (string cle in propres) Assert.True(eteint.Compte(cle) == 0, $"lot éteint : « {cle} » vaut {eteint.Compte(cle)}");
        // Lot éteint, les compteurs d'« avant » se lisent : les frappes, et les arrivées de passe (R126 allumée).
        Assert.True(Enumerable.Range(0, 5).Sum(b => eteint.Compte("frappes." + new[] { "0_6", "6_12", "12_18", "18_25", "25_et_plus" }[b])) > 0);
        Assert.True(eteint.Compte("arrivees_a_portee_de_tir") > 0);

        (string Regle, Action<MoteurAgents> Allumer, string[] Compteurs)[] parRegle =
        {
            ("r193", m => m.AvecGardienQuiSuitLaPasse = true, Array.Empty<string>()),
            ("r194", m => m.AvecGardienQuiGardeLaPasse = true, CompteursDeR194),
            ("r195", m => m.AvecGardienPose = true, Array.Empty<string>()),
            ("r196", m => m.AvecContrePiedDuGardien = true, CompteursDeR196),
            ("r197", m => m.AvecPauseQuiEffaceLesDuels = true, Array.Empty<string>()),
        };
        foreach ((string regle, Action<MoteurAgents> allumer, string[] compteurs) in parRegle)
        {
            MatchJoue m = JouerCinqMinutes(allumer);
            Assert.Equal((1L, 1L), (m.Compte("regles_allumees"), m.Compte("regle." + regle)));
            Assert.Equal(1L, Enumerable.Range(193, 5).Sum(n => m.Compte("regle.r" + n)));
            foreach (string autre in propres.Except(compteurs))
                Assert.True(m.Compte(autre) == 0, $"{regle} seule : le compteur « {autre} » d'une autre règle vaut {m.Compte(autre)}");
            switch (regle)
            {
                case "r193":
                case "r194":
                    Assert.NotEqual(eteint.Empreinte, m.Empreinte);
                    if (compteurs.Length > 0) Assert.True(compteurs.Sum(m.Compte) > 0, $"{regle} seule : ses compteurs restent à zéro");
                    break;
                case "r195":
                    // Sans R193, R195 est sans effet.
                    Assert.Equal(eteint.Empreinte, m.Empreinte);
                    break;
                case "r196":
                    // La règle ne change un match que si un gardien en course en largeur juge un tir cadré dont l'issue en dépend.
                    if (m.Compte("tirs_a_contre_pied") == 0 && m.Empreinte != eteint.Empreinte)
                        Assert.True(Enumerable.Range(0, 5).Sum(b => m.Compte("frappes." + new[] { "0_6", "6_12", "12_18", "18_25", "25_et_plus" }[b]) - m.Compte("gardien_pret." + new[] { "0_6", "6_12", "12_18", "18_25", "25_et_plus" }[b])) > 0);
                    break;
                case "r197":
                    if (eteint.Compte("elimines_a_la_pause") + eteint.Compte("en_delai_de_duel_a_la_pause") == 0) Assert.Equal(eteint.Empreinte, m.Empreinte);
                    break;
            }
        }
        MatchJoue r193EtR195 = JouerCinqMinutes(m => { m.AvecGardienQuiSuitLaPasse = true; m.AvecGardienPose = true; });
        Assert.True(CompteursDeR195.Sum(r193EtR195.Compte) > 0);
        Assert.NotEqual(JouerCinqMinutes(m => m.AvecGardienQuiSuitLaPasse = true).Empreinte, r193EtR195.Empreinte);

        static void SansR136(MoteurAgents m) => m.AvecGardienSurLaBissectrice = false;
        static void SansR163(MoteurAgents m) => m.AvecGardienQuiFermeLAngle = false;
        Assert.Equal(JouerCinqMinutes(SansR136).Empreinte, JouerCinqMinutes(m => { SansR136(m); m.AvecGardienQuiSuitLaPasse = true; m.AvecGardienPose = true; }).Empreinte);
        MatchJoue sansR163 = JouerCinqMinutes(SansR163), r194SansR163 = JouerCinqMinutes(m => { SansR163(m); m.AvecGardienQuiGardeLaPasse = true; });
        Assert.Equal(sansR163.Empreinte, r194SansR163.Empreinte);
        Assert.Equal(0L, CompteursDeR194.Sum(r194SansR163.Compte));

        Assert.Equal(ToutAllume.Value.Empreinte, JouerCinqMinutes(m => m.AvecLot13 = true).Empreinte);
        Assert.NotEqual(eteint.Empreinte, ToutAllume.Value.Empreinte);
        Assert.Equal(5L, Enumerable.Range(193, 5).Sum(n => ToutAllume.Value.Compte("regle.r" + n)));
    }

    [Fact(DisplayName = "R195, test de sens 4 et contrôle du comportement (cinq minutes de la graine 42, tout allumé contre lot éteint) : à l'arrivée d'une passe attendue à portée de tir, le gardien est plus souvent à la vitesse d'arrêt net ou moins avec le lot que sans ; au pas d'une frappe, sa vitesse moyenne est plus basse avec le lot (des constats sur ce match, pas des cibles)")]
    public void R195_PlusSouventPoseAvecLeLot()
    {
        MatchJoue eteint = Eteint.Value, allume = ToutAllume.Value;
        long arriveesAvant = eteint.Compte("arrivees_a_portee_de_tir"), arriveesApres = allume.Compte("arrivees_a_portee_de_tir");
        Assert.True(arriveesAvant > 0 && arriveesApres > 0);
        double pretAvant = (double)eteint.Compte("arrivees_gardien_pret") / arriveesAvant, pretApres = (double)allume.Compte("arrivees_gardien_pret") / arriveesApres;
        Assert.True(pretApres > pretAvant, $"prêt à l'arrivée : {pretAvant:P0} sans le lot, {pretApres:P0} avec");
        string[] bandes = { "0_6", "6_12", "12_18", "18_25", "25_et_plus" };
        double Vitesse(MatchJoue m) => (double)bandes.Sum(b => m.Compte("vitesse_cm_par_s." + b)) / Math.Max(1, bandes.Sum(b => m.Compte("frappes." + b)));
        Assert.True(bandes.Sum(b => eteint.Compte("frappes." + b)) > 0 && bandes.Sum(b => allume.Compte("frappes." + b)) > 0);
        Assert.True(Vitesse(allume) < Vitesse(eteint), $"vitesse à la frappe : {Vitesse(eteint):F0} cm/s sans le lot, {Vitesse(allume):F0} avec");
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
        "--avec-corrections-du-diagnostic", "--avec-valeur-de-la-possession", "--avec-contacts-et-duels", "--avec-jeu-ouvert", "--avec-lot-12" };

    private static string EmpreinteDe(Resultat r) => Regex.Match(r.Sortie, @"[0-9a-f]{4}\.[0-9a-f]{4}\.[0-9a-f]{4}").Value;

    [Fact(DisplayName = "Lot 13, commandes : « --avec-lot-13 » sans les neuf options d'avant (chantiers 1 à 5, corrections, valeur de la possession, jeu ouvert, lot 12) est refusée en clair par « match », « rejouer » et « lot --differencie », avec ce qui manque et la commande entière à écrire, et de même s'il en manque une seule ; refusée dans un lot ordinaire et pour un autre moteur ; avec elles, « match » dit que le lot est allumé et écrit le bloc « Lot 13 », l'empreinte change et se répète ; « rejouer » accepte l'option et retrouve le match ; « lot --differencie » l'accepte et range son rapport dans un dossier « -lot-13 » ; « aide » la décrit")]
    public void Commandes()
    {
        string racine = Depot.CopieDesDonnees();
        Depot.Remplacer(racine, "donnees/reglages/agents.json", "\"valeur\": 16800", "\"valeur\": 1500");
        const string option = "--avec-lot-13";
        Assert.Equal(option, CommandeMatch.DrapeauAvecLot13);
        Assert.Equal(Avant, CommandeMatch.OptionsExigeesParLeLot13);
        Assert.DoesNotContain("--avec-sortie-gardee", CommandeMatch.OptionsExigeesParLeLot13);
        string entiere = string.Join(" ", Avant) + " " + option;

        foreach (string[] commande in new[] { new[] { "match", "--graine", "5", option }, new[] { "rejouer", "--graine", "5", option }, new[] { "lot", "--matchs", "1", "--differencie", option },
            new[] { "match", "--graine", "5" }.Concat(Avant.Where(a => a != "--avec-lot-12")).Append(option).ToArray() })
        {
            Resultat refus = Lancer(racine, commande);
            string dit = refus.Sortie + refus.Erreurs;
            Assert.NotEqual(0, refus.Code);
            Assert.Contains($"L'option {option} exige aussi", dit);
            Assert.Contains("Il manque : ", dit);
            Assert.Contains("Commande entière à écrire : ./simu " + (commande[0] == "lot" ? "lot --matchs 20 --differencie " : commande[0] + " --graine 42 ") + entiere, dit);
        }
        Resultat uneSeule = Lancer(racine, new[] { "match", "--graine", "5" }.Concat(Avant.Where(a => a != "--avec-lot-12")).Append(option).ToArray());
        Assert.Contains("Il manque : --avec-lot-12.", uneSeule.Sortie + uneSeule.Erreurs);
        Resultat lotOrdinaire = Lancer(racine, new[] { "lot", "--matchs", "1" }.Concat(Avant).Append(option).ToArray());
        Assert.NotEqual(0, lotOrdinaire.Code);
        Assert.Contains("--differencie", lotOrdinaire.Sortie + lotOrdinaire.Erreurs);
        Resultat factice = Lancer(Depot.CopieDesDonneesFactice(), new[] { "match", "--graine", "5" }.Concat(Avant).Append(option).ToArray());
        Assert.NotEqual(0, factice.Code);

        string[] match = new[] { "match", "--graine", "5" }.Concat(Avant).ToArray();
        Resultat sans = Lancer(racine, match);
        Resultat avec = Lancer(racine, match.Append(option).ToArray());
        Assert.Equal((0, 0), (sans.Code, avec.Code));
        string allume = CommandeMatch.LigneDuLot13Allume("l'empreinte n'est pas celle du jeu.");
        Assert.Contains("R193 à R197", allume);
        Assert.Contains(allume, avec.Sortie);
        Assert.DoesNotContain("Lot 13 (R193", sans.Sortie);
        Assert.NotEmpty(CommandeMatch.LignesDuLot13(new CompteursDuLot13 { Regles = InterrupteursDuLot13.Allumes }));
        Assert.Empty(CommandeMatch.LignesDuLot13(null));
        Assert.Empty(CommandeMatch.LignesDuLot13(new CompteursDuLot13 { Regles = InterrupteursDuLot13.Eteints }));
        Assert.Contains(CommandeMatch.LignesDuLot13(new CompteursDuLot13 { Regles = InterrupteursDuLot13.Allumes })[0], avec.Sortie);
        Assert.NotEqual("", EmpreinteDe(avec));
        Assert.NotEqual(EmpreinteDe(sans), EmpreinteDe(avec));
        Assert.Equal(EmpreinteDe(avec), EmpreinteDe(Lancer(racine, match.Append(option).ToArray())));

        Resultat rejoue = Lancer(racine, new[] { "rejouer", "--graine", "5", "--sans-ouvrir" }.Concat(Avant).Append(option).ToArray());
        Assert.Equal(0, rejoue.Code);
        Assert.Contains(EmpreinteDe(avec), rejoue.Sortie);
        Assert.Contains("Identique au journal enregistré : OUI", rejoue.Sortie);
        Assert.Contains("Lot 13 (R193", rejoue.Sortie);
        Resultat rejoueSans = Lancer(racine, new[] { "rejouer", "--graine", "5", "--sans-ouvrir" }.Concat(Avant).ToArray());
        Assert.NotEqual(0, rejoueSans.Code);
        Assert.Contains("Identique au journal enregistré : NON", rejoueSans.Sortie);
        Assert.Contains(option, rejoueSans.Sortie);

        Resultat lot = Lancer(racine, new[] { "lot", "--matchs", "1", "--differencie" }.Concat(Avant).Append(option).ToArray());
        Assert.Equal(0, lot.Code);
        Assert.Contains("Lot 13 (R193", lot.Sortie);
        Assert.Contains("-lot-12-lot-13-graines-1-a-1", lot.Sortie);
        Resultat lotSans = Lancer(racine, new[] { "lot", "--matchs", "1", "--differencie" }.Concat(Avant).ToArray());
        Assert.Equal(0, lotSans.Code);
        Assert.DoesNotContain("lot-13", lotSans.Sortie.Split('\n').Single(l => l.StartsWith("Ce rapport est enregistré dans")));
        Assert.DoesNotContain("Lot 13 (R193", lotSans.Sortie);

        Resultat aide = Lancer(racine, "aide");
        Assert.Contains(option, aide.Sortie);
        Assert.Contains("R193", aide.Sortie);
    }
}
