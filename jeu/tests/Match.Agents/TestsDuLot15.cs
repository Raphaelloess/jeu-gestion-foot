using System.Globalization;
using System.Text.Json.Nodes;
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
/// Lot 15 « coups de pied arrêtés et cartons » du 2026-12-23 (R202 penalty, R203 corner, R204 arrêt repoussé, R205 placement
/// et centre sur corner, R206 tête au but (R178), R207 coup franc direct, R208 mur, R209 coup franc envoyé dans la surface,
/// R210 cartons, R211 exclusion ; spécification specs/moteur-de-match/15-lot-coups-de-pied-arretes-et-cartons.md). Les scènes
/// S153 à S161, S162 (les scènes d'avant rejouées avec le lot, sans fichier), des tests de sens de sa section 6, les
/// interrupteurs, les compteurs et les commandes.
///
/// D'OÙ VIENNENT LES NOMBRES : ceux que le moteur donne sur les scènes (relevés le 2026-12-23), comparés à ceux de la
/// spécification. Scènes ajustées (positions, jamais une valeur), chacune dite dans sa description : S155 « revient » (A9 en
/// (98 ; 8) : plus loin, R57 ne l'envoie qu'une fois le ballon au sol), S157 (un adversaire envoyé au point de chute, comme
/// dans S118 : un receveur que personne ne dispute contrôle au pied au lieu de jouer de la tête), S158 (le tireur n'a aucun
/// partenaire devant lui et R209 y est éteinte : avec des partenaires dans la surface, la passe vaut plus que le tir ; la
/// variante « partenaires » le montre). Aucun test sur un nombre de buts, de corners ou de cartons d'un match : des signaux,
/// jamais des cibles. Les empreintes « allumé » d'un match ne sont pas écrites ici.
///
/// Positions : A attaque vers u = 105 ; dans le journal, x = u − 52,5 et y = −v.
/// </summary>
public partial class TestsDuLot15
{
    private const string R202 = "penalty", R203 = "corner", R204 = "arret_repousse", R205 = "placement_sur_corner", R206 = "tete_au_but",
        R207 = "coup_franc_direct", R208 = "mur", R209 = "coup_franc_dans_la_surface", R210 = "cartons", R211 = "exclusion";

    private static readonly string[] Dix = { R202, R203, R204, R205, R206, R207, R208, R209, R210, R211 };

    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    private sealed record Partie(EntreeDuMatch Entree, List<LigneDuJournal> Lignes, SortedDictionary<long, PhotoDeLInstant> Photos, MoteurAgents Moteur, List<DecisionNotee> Notes)
    {
        public string Empreinte => ((Fin)Lignes[^1]).Empreinte;
        public Trame[] Trames => Lignes.OfType<Trame>().ToArray();
        public Evenement[] Faits => Lignes.OfType<Evenement>().ToArray();
        public Evenement[] De(string genre) => Faits.Where(e => e.Genre == genre).OrderBy(e => e.Pas).ToArray();
        public Evenement? Premier(string genre) => De(genre).FirstOrDefault();
        public bool But => Faits.Any(e => e.Genre == "but");
        public long Compte(string cle) => Moteur.CompteursDuLot15!.EnEntiers().Single(x => x.Cle == cle).Valeur;
        public Trame Au(long pas) => Trames.Single(t => t.Pas == pas);
        /// <summary>La place d'un joueur à la fin du pas, en (u ; v) de A, au centimètre du journal.</summary>
        public (double U, double V) Ou(long pas, string equipe, int numero) => UV(J(Au(pas), equipe, numero).Position);
        /// <summary>La remise en jeu de la scène (la première), ou rien.</summary>
        public Evenement? Remise => Premier("remise_en_jeu");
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
        var notes = new List<DecisionNotee>();
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus, null, p => { photos[p.Pas] = p; return null!; }) { NotesDuPorteur = notes.Add };
        EntreeDuMatch entree = CommandeSituation.Entree(donnees, m, donnees.LireSituation(situation), graine);
        return new Partie(entree, JournalDuMatch.Jouer(m, entree).Select(l => l.Ligne).ToList(), photos, m, notes);
    }

    private static void Retirer(JsonObject situation, params string[] regles)
    {
        JsonArray allumees = situation["regles_allumees"]!.AsArray();
        foreach (string regle in regles)
            if (allumees.FirstOrDefault(r => (string)r! == regle) is JsonNode n) allumees.Remove(n);
    }

    private static Action<JsonObject> Sans(params string[] regles) => o => Retirer(o, regles);

    private static void Proche(double attendu, double obtenu, string quoi, double tolerance = 0.0051) =>
        Assert.True(Math.Abs(attendu - obtenu) <= tolerance, $"{quoi} : attendu {attendu.ToString(Invariant)}, obtenu {obtenu.ToString(Invariant)}");

    private static string Champ(Evenement e, string nom) => e.ChampPropre(nom)?.EnJson().Trim('"') ?? "";

    private static (double U, double V) UV(PointCm p) => ((p.X + 5250) / 100.0, -p.Y / 100.0);

    private static JoueurDeTrame J(Trame t, string equipe, int numero) => (equipe == "A" ? t.JoueursA : t.JoueursB).Single(j => j.Numero == numero);

    private static double Distance((double U, double V) a, (double U, double V) b) => Math.Sqrt((a.U - b.U) * (a.U - b.U) + (a.V - b.V) * (a.V - b.V));

    private static (double U, double V) Lieu(Evenement e) => UV(e.Position!.Value);

    private static bool DansLaSurfaceDeB((double U, double V) p) => p.U >= 88.5 - 1e-9 && Math.Abs(p.V) <= 20.16 + 1e-9;

    /// <summary>Tous les joueurs d'une trame, avec leur équipe.</summary>
    private static IEnumerable<(string Equipe, int Numero, (double U, double V) Ou)> Tous(Trame t) =>
        t.JoueursA.Select(j => ("A", j.Numero, UV(j.Position))).Concat(t.JoueursB.Select(j => ("B", j.Numero, UV(j.Position))));

    // ================================================================== interrupteurs, commandes

    [Fact(DisplayName = "Lot 15, interrupteurs : R202 à R211 sont éteintes par défaut dans le jeu ; AvecLot15 allume les dix règles (R206 est R178, « tete_au_but ») et aucune règle d'un autre lot ; chacune a son interrupteur")]
    public void Interrupteurs()
    {
        var moteur = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        bool[] Lus() => new[] { moteur.AvecPenalty, moteur.AvecCorner, moteur.AvecArretRepousse, moteur.AvecPlacementSurCorner, moteur.AvecTeteAuBut,
            moteur.AvecCoupFrancDirect, moteur.AvecMur, moteur.AvecCoupFrancDansLaSurface, moteur.AvecCartons, moteur.AvecExclusion };
        Assert.All(Lus(), Assert.False);
        Assert.False(moteur.AvecLot15);
        moteur.AvecLot15 = true;
        Assert.True(moteur.AvecLot15);
        Assert.All(Lus(), Assert.True);
        Assert.False(moteur.AvecLot14 || moteur.AvecLot13 || moteur.AvecLot12 || moteur.AvecPrecisionEtalonnee || moteur.AvecTirEtGardien || moteur.AvecContactsEtDuels);
        moteur.AvecMur = false;
        Assert.False(moteur.AvecLot15);
        Assert.Equal(9, Lus().Count(x => x));
        moteur.AvecLot15 = false;
        Assert.All(Lus(), Assert.False);
        Assert.Equal(Dix.OrderBy(x => x), MoteurAgents.ReglesDuLot15.Append(R206).Distinct().OrderBy(x => x));
        Assert.Equal(MoteurAgents.ReglesDuLot15, MoteurAgents.ReglesQuOnPeutAllumer.TakeLast(9));
        Assert.Equal(MoteurAgents.ReglesQuOnPeutAllumer, LectureDesSituations.ReglesQuOnPeutAllumer);
        Assert.Equal(LectureDesSituations.CleDesAvertis, MoteurAgents.CleDesAvertis);
        Assert.Equal(CompteursDuLot15.Prefixe, RenduDuLotDifferencie.PrefixeDuLot15);
    }

    [Fact(DisplayName = "Lot 15, option --avec-lot-15 : refusée sans les douze options des lots précédents, avec la commande entière à écrire ; « match », « rejouer » et « lot --differencie » portent le même refus")]
    public void OptionRefuseeSansLesLotsPrecedents()
    {
        Assert.Equal(12, CommandeMatch.OptionsExigeesParLeLot15.Count);
        Assert.Equal(CommandeMatch.DrapeauAvecLot14b, CommandeMatch.OptionsExigeesParLeLot15[^1]);
        ErreurDeCommande e = Assert.Throws<ErreurDeCommande>(() => CommandeMatch.ExigerCeQueLeLot15Exige(true, true, true, true, true, true, true, true, true, true, true, true, false, "./simu match --graine 42"));
        Assert.Contains("Il manque : --avec-lot-14b.", e.Message);
        Assert.Contains("Commande entière à écrire : ./simu match --graine 42 " + string.Join(" ", CommandeMatch.OptionsExigeesParLeLot15) + " --avec-lot-15", e.Message);
        CommandeMatch.ExigerCeQueLeLot15Exige(true, true, true, true, true, true, true, true, true, true, true, true, true, "x");
        CommandeMatch.ExigerCeQueLeLot15Exige(false, false, false, false, false, false, false, false, false, false, false, false, false, "x");
        Assert.Contains("R202 à R211", CommandeMatch.LigneDuLot15Allume("x"));
        Assert.Empty(CommandeMatch.LignesDuLot15(new CompteursDuLot15 { Regles = InterrupteursDuLot15.Eteints }));
        Assert.NotEmpty(CommandeMatch.LignesDuLot15(new CompteursDuLot15 { Regles = InterrupteursDuLot15.Allumes }));
    }

    // ================================================================== R202, S153

    [Fact(DisplayName = "R202, S153 : une faute dans la surface du fautif donne un penalty en (94 ; 0), tiré par le meilleur « tir » (A9, pas la victime) ; à la frappe les vingt autres sont hors de la surface, à 9,15 m ou plus ; ligne « tir » avec « remise » = « penalty » ; « limite » : sur la ligne de la surface, penalty ; « dehors » : coup franc ; « sans-regle » : coup franc sur la limite")]
    public void R202_S153_Penalty()
    {
        Partie p = Jouer("s153");
        Evenement remise = p.Remise!;
        Assert.Equal(("penalty", "A", 9), (Champ(remise, "sorte"), remise.Equipe, remise.Joueur));
        Proche(94.0, Lieu(remise).U, "u du penalty");
        Proche(0.0, Lieu(remise).V, "v du penalty");
        Evenement tir = p.Premier("tir")!;
        Assert.Equal((remise.Pas + 1, 9, "penalty"), (tir.Pas, tir.Joueur!.Value, Champ(tir, "remise")));
        // À la frappe : personne dans la surface ni à moins de 9,15 m du ballon, hors le tireur et le gardien.
        foreach ((string equipe, int numero, (double U, double V) ou) in Tous(p.Au(remise.Pas)))
        {
            if ((equipe, numero) is ("A", 9) or ("B", 1)) continue;
            Assert.False(DansLaSurfaceDeB(ou), $"{equipe}{numero} est dans la surface à la frappe : ({ou.U} ; {ou.V})");
            Assert.True(Distance(ou, (94.0, 0.0)) >= 9.15 - 0.011, $"{equipe}{numero} est à moins de 9,15 m du ballon à la frappe");
            Assert.True(ou.U <= 94.0 + 0.011, $"{equipe}{numero} est devant le ballon à la frappe");
        }
        Proche(105.0, p.Ou(remise.Pas, "B", 1).U, "le gardien est sur sa ligne", 0.3);
        Assert.Equal(0, p.Compte("penaltys.avec_un_joueur_dans_la_surface"));
        // Le carton de R210 : occasion nette, mais la faute donne un penalty : jaune.
        Assert.Equal("jaune", p.Premier("carton")!.Issue);

        Partie limite = Jouer("s153-limite");
        Assert.Equal("penalty", Champ(limite.Remise!, "sorte"));
        Partie dehors = Jouer("s153-dehors");
        Assert.Equal("coup_franc", Champ(dehors.Remise!, "sorte"));
        Proche(88.4, Lieu(dehors.Remise!).U, "u du coup franc, faute hors de la surface");
        Partie sans = Jouer("s153-sans-regle");
        Assert.Equal("coup_franc", Champ(sans.Remise!, "sorte"));
        Proche(88.5, Lieu(sans.Remise!).U, "u du coup franc ramené sur la limite");
        Proche(5.0, Lieu(sans.Remise!).V, "v du coup franc ramené sur la limite");
        Assert.DoesNotContain(sans.De("tir"), t => Champ(t, "remise") == "penalty");
    }

    [Fact(DisplayName = "R202, sens 3 : à tirages égaux (mêmes graines), un gardien aux meilleurs réflexes et à la meilleure anticipation n'arrête jamais moins de penaltys")]
    public void R202_MeilleurGardienJamaisMoinsDArrets()
    {
        int Arrets(int niveau, long graine)
        {
            Partie p = Jouer("s153", o =>
            {
                o["duree"] = 100;
                JsonObject b1 = o["joueurs"]!.AsArray().Select(j => j!.AsObject()).Single(j => (string)j["equipe"]! == "B" && (int)j["numero"]! == 1);
                b1["attributs"] = new JsonObject { ["reflexes"] = niveau, ["anticipation"] = niveau };
            }, graine);
            Assert.Equal("penalty", Champ(p.Remise!, "sorte"));
            return p.De("arret").Length;
        }
        int faibles = 0, forts = 0;
        for (long graine = 1; graine <= 5; graine++)
        {
            int f = Arrets(10, graine), F = Arrets(95, graine);
            Assert.True(F >= f, $"graine {graine} : le gardien à 95 arrête moins ({F}) que le gardien à 10 ({f})");
            faibles += f;
            forts += F;
        }
        Assert.True(forts >= faibles);
    }

    // ================================================================== R203, S154

    [Theory(DisplayName = "R203, S154 : ballon sorti derrière la ligne de but de B en v = 12 : dernier toucheur un défenseur ou le gardien de B, corner pour A au coin du même côté ; un attaquant ou personne, six mètres ; règle éteinte, six mètres")]
    [InlineData("s154", "A", "corner", 105.0, 34.0)]
    [InlineData("s154-gardien", "A", "corner", 105.0, 34.0)]
    [InlineData("s154-autre-cote", "A", "corner", 105.0, -34.0)]
    [InlineData("s154-attaquant", "B", "six_metres", 99.5, 0.0)]
    [InlineData("s154-personne", "B", "six_metres", 99.5, 0.0)]
    [InlineData("s154-sans-regle", "B", "six_metres", 99.5, 0.0)]
    public void R203_S154_CornerOuSixMetres(string scene, string equipe, string sorte, double u, double v)
    {
        Partie p = Jouer(scene);
        Evenement mort = p.Premier("ballon_mort")!;
        Assert.Equal("sortie_de_but", mort.Issue);
        Assert.Equal(equipe, Champ(mort, "equipe_remise"));
        Evenement remise = p.Remise!;
        Assert.Equal((sorte, equipe), (Champ(remise, "sorte"), remise.Equipe));
        Proche(u, Lieu(remise).U, "u de la remise");
        Proche(v, Lieu(remise).V, "v de la remise");
    }

    // ================================================================== R204, S155

    [Fact(DisplayName = "R204, S155 : le tir dans les bras est capté ; au bout des bras il est repoussé et file derrière la ligne (corner pour A, avec R203) ; un contact plus franc le renvoie en jeu et A9 court dessus ; règle éteinte, tout est capté ; sens 4 : le même arrêt au même pas, seule l'issue change, et jamais de but par le ballon repoussé")]
    public void R204_S155_CapteOuRepousse()
    {
        Partie capte = Jouer("s155");
        Assert.Equal("capte", capte.Premier("arret")!.Issue);

        Partie repousse = Jouer("s155-repousse");
        Evenement arret = repousse.Premier("arret")!;
        Assert.Equal("repousse", arret.Issue);
        Evenement mort = repousse.De("ballon_mort").First(e => e.Pas > arret.Pas);
        Assert.Equal(("sortie_de_but", "A"), (mort.Issue, Champ(mort, "equipe_remise")));
        Assert.True(Math.Abs(Lieu(mort).V) > 3.66 + 0.5 - 0.011, "le ballon repoussé coupe la ligne hors du but et de sa marge");
        Assert.False(repousse.But);

        Partie sans = Jouer("s155-repousse-sans-regle");
        Evenement ancien = sans.Premier("arret")!;
        Assert.Equal(("capte", arret.Pas, 1, 1), (ancien.Issue, ancien.Pas, sans.De("arret").Length, repousse.De("arret").Length));

        Partie revient = Jouer("s155-revient");
        Evenement second = revient.Premier("arret")!;
        Assert.Equal("repousse", second.Issue);
        Evenement suite = revient.De("controle").First(e => e.Pas > second.Pas);
        Assert.Equal(("A", 9), (suite.Equipe, suite.Joueur!.Value));
        Assert.DoesNotContain(revient.De("but"), b => b.Pas <= suite.Pas);
    }

    // ================================================================== R205, S156

    [Fact(DisplayName = "R205, S156 : sur corner, cinq attaquants à leur départ dans la surface, trois défenseurs en zone, un au premier poteau, un au rond central, quatre marqueurs à 1 m côté but ; le tireur centre vers un point d'arrivée ; premier contact de la tête ; « sans-regle » : une passe ; « presse » : un attaquant figé loin, la remise part à « remise.attente_max »")]
    public void R205_S156_LeCorner()
    {
        Partie p = Jouer("s156");
        Evenement remise = p.Remise!;
        Assert.Equal("corner", Champ(remise, "sorte"));
        Trame t = p.Au(remise.Pas);
        (double, double)[] departs = { (94.0, 3.66), (94.0, -3.66), (88.5, 0.0), (91.25, 0.0), (88.5, -9.16) };
        foreach ((double U, double V) d in departs)
            Assert.Contains(t.JoueursA, j => Distance(UV(j.Position), d) <= 0.5);
        foreach ((double U, double V) z in new[] { (99.5, 3.66), (99.5, 0.0), (99.5, -3.66), (104.5, 3.66), (52.5, 0.0) })
            Assert.Contains(t.JoueursB, j => Distance(UV(j.Position), z) <= 0.5);
        // Quatre marqueurs : un défenseur à 1 m, côté but, de quatre des cinq attaquants de surface.
        int marques = departs.Count(d => t.JoueursB.Any(j => { var b = UV(j.Position); double e = Distance(b, d); return e > 0.5 && e <= 1.2 && b.U > d.Item1; }));
        Assert.Equal(4, marques);
        Evenement centre = p.Premier("centre")!;
        Assert.Equal((remise.Pas + 1, "corner"), (centre.Pas, Champ(centre, "remise")));
        Evenement contact = p.Faits.Where(e => e.Pas > centre.Pas && e.Genre is "tete" or "duel" or "tir" or "controle").OrderBy(e => e.Pas).First();
        Assert.True(contact.Genre is "duel" or "tete" || Champ(contact, "partie") == "tete", $"premier contact : {contact.Genre}");
        Assert.Equal(1, p.Compte("corners.joues"));

        Partie sans = Jouer("s156-sans-regle");
        Assert.Empty(sans.De("centre").Where(c => Champ(c, "remise") == "corner"));
        Assert.Contains(sans.De("passe"), c => Champ(c, "remise") == "corner");

        Partie presse = Jouer("s156-presse");
        Assert.Equal(300, presse.Remise!.Pas);
        Assert.True(remise.Pas < 300);
    }

    // ================================================================== R206, S157

    [Fact(DisplayName = "R206 (R178), S157 : une tête à 9 m du but, sans partenaire mieux placé, part au but : ligne « tir » avec « partie » = « tete », à « tete_but.vitesse » ; « loin » : remise de la tête vers le partenaire ; « sa-surface » : le défenseur dégage, inchangé ; « sans-regle » : la remise d'avant")]
    public void R206_S157_LaTeteAuBut()
    {
        Partie p = Jouer("s157");
        Evenement tir = p.Premier("tir")!;
        Assert.Equal(("tete", "A", 9), (Champ(tir, "partie"), tir.Equipe, tir.Joueur!.Value));
        Proche(15.0, double.Parse(Champ(tir, "vitesse"), Invariant), "vitesse de la tête au but");
        Proche(96.0, Lieu(tir).U, "u de la tête", 0.2);
        Assert.Empty(p.De("tete"));
        Assert.Equal(1, p.Compte("tetes.au_but"));

        Partie sans = Jouer("s157-sans-regle");
        Assert.Equal("remise", sans.Premier("tete")!.Issue);
        Assert.DoesNotContain(sans.De("tir"), t => Champ(t, "partie") == "tete");

        Partie loin = Jouer("s157-loin");
        Assert.Equal("remise", loin.Premier("tete")!.Issue);
        Assert.DoesNotContain(loin.De("tir"), t => Champ(t, "partie") == "tete");

        Partie surface = Jouer("s157-sa-surface");
        Evenement tete = surface.Premier("tete")!;
        Assert.Equal(("degagement", "B", 4), (tete.Issue, tete.Equipe, tete.Joueur!.Value));
    }

    // ================================================================== R207, R208, S158

    [Fact(DisplayName = "R208, S158 : coup franc de faute à 22 m, de face : un mur de quatre à 9,15 m du ballon, en v = 1,52 ; 1,02 ; 0,52 ; 0,02 ; « sans-mur », « loin » (40 m) et « hors-jeu » (coup franc qui ne vient pas d'une faute) : pas de mur ; sens 6 : le mur ne grandit jamais quand le ballon recule dans l'axe au-delà de 17 m (17 m : 4 ; 22 m : 4 ; 30 m : 3)")]
    public void R208_S158_LeMur()
    {
        (double, double)[] mur = { (92.15, 1.52), (92.15, 1.02), (92.15, 0.52), (92.15, 0.02) };
        int AuMur(Partie x) { Trame t = x.Au(x.Remise!.Pas); return mur.Count(m => t.JoueursB.Any(j => Distance(UV(j.Position), m) <= 0.05)); }
        Partie p = Jouer("s158");
        Assert.Equal(4, AuMur(p));
        // Le mur est sur la perpendiculaire à la ligne ballon–centre du but, à 9,15 m du ballon (posé en (83 ; 0)).
        Proche(9.15, 92.15 - 83.0, "distance de la ligne du mur au ballon", 1e-9);
        Assert.Equal((1, 4), (p.Compte("murs"), p.Compte("murs.taille")));
        Assert.Equal(0, AuMur(Jouer("s158-sans-mur")));
        Assert.Equal(0, AuMur(Jouer("s158-hors-jeu")));
        Partie loin = Jouer("s158-loin");
        Assert.Equal(0, loin.Compte("murs"));

        DecisionDesJoueurs d = p.Moteur.DecisionDuDernierMatch!;
        int avant = int.MaxValue;
        for (double recul = 17.0; recul <= 35.0; recul += 0.5)
        {
            int n = d.PlacesDuMur(1, 52.5 - recul, 0.0).Count;
            Assert.InRange(n, 2, 5);
            Assert.True(n <= avant, $"le mur grandit quand le ballon recule à {recul} m");
            avant = n;
        }
        Assert.Equal((4, 4, 3), (d.PlacesDuMur(1, 52.5 - 17.0, 0.0).Count, d.PlacesDuMur(1, 52.5 - 22.0, 0.0).Count, d.PlacesDuMur(1, 52.5 - 30.0, 0.0).Count));
    }

    [Fact(DisplayName = "R207, S158 : le coup franc de faute à 35 m ou moins est tiré par le meilleur « tir » (A10, pas la victime), qui peut tirer directement : ligne « tir » avec « remise » = « coup_franc » ; « sans-regle » : la victime joue une passe ; « loin » : la victime, pas de tir ; « hors-jeu » : pas de tir direct ; « partenaires » : avec cinq attaquants dans la surface (R209), la passe est mieux notée que le tir (constat du moteur)")]
    public void R207_S158_LeCoupFrancDirect()
    {
        Partie p = Jouer("s158");
        Evenement remise = p.Remise!;
        Assert.Equal(("coup_franc", "A", 10), (Champ(remise, "sorte"), remise.Equipe, remise.Joueur!.Value));
        Evenement tir = p.Premier("tir")!;
        Assert.Equal((remise.Pas + 1, 10, "coup_franc"), (tir.Pas, tir.Joueur!.Value, Champ(tir, "remise")));
        Assert.Equal(1, p.Compte("coups_francs.tires"));

        Partie sans = Jouer("s158-sans-regle");
        Assert.Equal(8, sans.Remise!.Joueur!.Value);
        Assert.Equal(sans.Remise!.Pas + 1, sans.Premier("passe")!.Pas);
        Assert.DoesNotContain(sans.De("tir"), t => Champ(t, "remise") == "coup_franc");

        Partie loin = Jouer("s158-loin");
        Assert.Equal(8, loin.Remise!.Joueur!.Value);
        Assert.DoesNotContain(loin.De("tir"), t => Champ(t, "remise") == "coup_franc");

        Partie horsJeu = Jouer("s158-hors-jeu");
        Assert.DoesNotContain(horsJeu.De("tir"), t => Champ(t, "remise") == "coup_franc");

        Partie partenaires = Jouer("s158-partenaires");
        Assert.Equal(10, partenaires.Remise!.Joueur!.Value);
        DecisionNotee note = partenaires.Notes.Last(n => n.Pas == partenaires.Remise!.Pas + 1 && n.Equipe == "A" && n.Numero == 10);
        OptionNotee direct = note.Options.Single(o => o.Option == "tir");
        Assert.StartsWith("passe", note.Choix);
        Assert.True(direct.Reussite > 0.0 && direct.NoteSansBruit < note.Options.Where(o => o.Option.StartsWith("passe")).Max(o => o.NoteSansBruit));
    }

    [Fact(DisplayName = "R207, sens 5 : le vol avec gravité de la spécification : de face, visée à 2,03 m ; 22 m à 23 m/s : 2,05 m au mur ; 22 m à 18,4 m/s : 2,95 m ; 17 m à 18,4 m/s : 2,31 m ; 25 m à 18,4 m/s : 3,49 m ; 22 m à 13,8 m/s : le point n'est pas atteint ; g → 0 redonne le tir droit")]
    public void R207_VolAvecGravite()
    {
        const double g = 9.81, h = 2.03;
        double AuMur(double distance, double vitesse)
        {
            double tan = ModeleDuTir.TangenteDeDepart(vitesse, distance, h, g)!.Value;
            double cos2 = 1.0 / (1.0 + tan * tan);
            return 9.15 * tan - g * 9.15 * 9.15 / (2.0 * vitesse * vitesse * cos2);
        }
        Proche(2.05, AuMur(22.0, 23.0), "hauteur au mur, 22 m à 23 m/s", 0.01);
        Proche(2.95, AuMur(22.0, 18.4), "hauteur au mur, 22 m à 18,4 m/s", 0.01);
        Proche(2.31, AuMur(17.0, 18.4), "hauteur au mur, 17 m à 18,4 m/s", 0.01);
        Proche(3.49, AuMur(25.0, 18.4), "hauteur au mur, 25 m à 18,4 m/s", 0.01);
        Assert.Null(ModeleDuTir.TangenteDeDepart(13.8, 22.0, h, g));
        Proche(h / 22.0, ModeleDuTir.TangenteDeDepart(23.0, 22.0, h, 1e-9)!.Value, "tangente quand g tend vers 0", 1e-6);
    }

    // ================================================================== R209, S159

    [Fact(DisplayName = "R209, S159 : coup franc à 40 m du but (pas de tir) : cinq attaquants à la hauteur du dernier défenseur moins la marge, en jeu ; le tireur note des centres vers les points d'arrivée en plus des passes ; « sans-regle » : aucun centre noté ; « hors-jeu » : un attaquant figé hors-jeu n'ajoute aucun centre, et la remise part à « remise.attente_max »")]
    public void R209_S159_LeCoupFrancDansLaSurface()
    {
        Partie p = Jouer("s159");
        Evenement remise = p.Remise!;
        Assert.Equal(("coup_franc", 8), (Champ(remise, "sorte"), remise.Joueur!.Value));
        Trame t = p.Au(remise.Pas);
        double ligne = t.JoueursB.Where(j => j.Numero != 1).Max(j => UV(j.Position).U);
        (double U, double V)[] cinq = t.JoueursA.Select(j => UV(j.Position)).Where(a => Math.Abs(a.U - (ligne - 1.0)) <= 0.5).ToArray();
        Assert.True(cinq.Length >= 4, $"attaquants à la hauteur de la ligne : {cinq.Length}");
        Assert.All(cinq, a => Assert.True(a.U <= ligne));
        DecisionNotee note = p.Notes.Last(n => n.Pas == remise.Pas + 1 && n.Equipe == "A" && n.Numero == 8);
        int centres = note.Options.Count(o => o.Option == "centre");
        Assert.True(centres >= 1);
        Assert.DoesNotContain(note.Options, o => o.Option == "tir");

        Partie sans = Jouer("s159-sans-regle");
        DecisionNotee noteSans = sans.Notes.Last(n => n.Pas == sans.Remise!.Pas + 1 && n.Equipe == "A" && n.Numero == 8);
        Assert.DoesNotContain(noteSans.Options, o => o.Option == "centre");

        Partie horsJeu = Jouer("s159-hors-jeu");
        Assert.Equal(301, horsJeu.Remise!.Pas);
        DecisionNotee noteHorsJeu = horsJeu.Notes.Last(n => n.Pas == horsJeu.Remise!.Pas + 1 && n.Equipe == "A" && n.Numero == 8);
        Assert.True(noteHorsJeu.Options.Count(o => o.Option == "centre") <= centres);
    }

    // ================================================================== R210, S160

    [Theory(DisplayName = "R210, S160 : le carton suit la nature de la faute : occasion nette détruite, rouge (jaune si elle donne un penalty) ; par derrière, jaune ; attaque prometteuse arrêtée, jaune ; le reste, rien ; deuxième jaune du même joueur, « deuxieme_jaune » ; règle éteinte, aucun carton")]
    [InlineData("s160", "rouge", "occasion_nette", "coup_franc")]
    [InlineData("s160-surface", "jaune", "occasion_nette", "penalty")]
    [InlineData("s160-de-dos", "jaune", "par_derriere", "coup_franc")]
    [InlineData("s160-prometteuse", "jaune", "attaque_prometteuse", "coup_franc")]
    [InlineData("s160-rien", null, null, "coup_franc")]
    [InlineData("s160-deuxieme", "deuxieme_jaune", "par_derriere", "coup_franc")]
    [InlineData("s160-sans-regle", null, null, "coup_franc")]
    public void R210_S160_LeCarton(string scene, string? issue, string? motif, string sorte)
    {
        Partie p = Jouer(scene);
        Evenement faute = p.Premier("faute")!;
        Assert.Equal(("B", 4), (faute.Equipe, faute.Joueur!.Value));
        Assert.Equal(sorte, Champ(p.Remise!, "sorte"));
        Evenement[] cartons = p.De("carton");
        if (issue == null) { Assert.Empty(cartons); return; }
        Evenement carton = Assert.Single(cartons);
        Assert.Equal((issue, motif, "B", 4, faute.Pas), (carton.Issue, Champ(carton, "motif"), carton.Equipe, carton.Joueur!.Value, carton.Pas));
    }

    [Fact(DisplayName = "R210, sens 7 : aucun tirage consommé : sans carton à donner, la scène a la même empreinte règle allumée ou éteinte ; avec un jaune, le journal est le même aux lignes « carton » près")]
    public void R210_AucunTirage()
    {
        Assert.Equal(Jouer("s160-rien", Sans(R210)).Empreinte, Jouer("s160-rien").Empreinte);
        string[] Lignes(Partie p) => p.Lignes.Where(l => l is not Fin && !(l is Evenement { Genre: "carton" })).Select(l => l.ToString()!).ToArray();
        Partie avec = Jouer("s160-de-dos"), sans = Jouer("s160-de-dos", Sans(R210));
        Assert.Single(avec.De("carton"));
        Assert.Equal(Lignes(sans).Length, Lignes(avec).Length);
        Assert.Equal(Tous(sans.Trames[^1]), Tous(avec.Trames[^1]));
        Assert.Equal(sans.Trames[^1].Ballon.Position, avec.Trames[^1].Ballon.Position);
        Assert.Equal(sans.Faits.Select(e => (e.Pas, e.Genre, e.Equipe, e.Joueur, e.Issue, e.Position)), avec.Faits.Where(e => e.Genre != "carton").Select(e => (e.Pas, e.Genre, e.Equipe, e.Joueur, e.Issue, e.Position)));
    }

    // ================================================================== R211, S161

    [Fact(DisplayName = "R211, S161 : après le rouge de B4, B joue à dix dès la trame du pas de la faute et jusqu'au bout ; B4 n'est plus dans aucune trame, personne ne prend sa place, le jeu continue (remise, passes, tirs) ; « sans-regle » : le carton est écrit, le joueur reste")]
    public void R211_S161_ADix()
    {
        Partie p = Jouer("s161");
        Evenement carton = p.Premier("carton")!;
        Assert.Equal(("rouge", "B", 4), (carton.Issue, carton.Equipe, carton.Joueur!.Value));
        Assert.Equal(11, p.Au(carton.Pas - 1).JoueursB.Count);
        Trame[] apres = p.Trames.Where(t => t.Pas >= carton.Pas).ToArray();
        Assert.Equal(400 - carton.Pas + 1, apres.Length);
        Assert.All(apres, t => Assert.Equal((11, 10), (t.JoueursA.Count, t.JoueursB.Count)));
        Assert.All(apres, t => Assert.DoesNotContain(t.JoueursB, j => j.Numero == 4));
        Assert.NotNull(p.Remise);
        Assert.Contains(p.Faits, e => e.Pas > p.Remise!.Pas + 50 && e.Genre is "passe" or "controle" or "tir");
        Assert.DoesNotContain(p.Faits, e => e.Pas > carton.Pas && e.Equipe == "B" && e.Joueur == 4 && e.Genre != "faute");
        // Après le but de A, B donne le coup d'envoi à dix : la mise en place d'une remise tient avec un joueur de moins.
        Assert.Contains(p.De("remise_en_jeu"), r => Champ(r, "sorte") == "coup_d_envoi" && r.Equipe == "B");
        Assert.Equal(1, p.Compte("dix.sortis"));
        Assert.True(p.Compte("dix.pas") > 0);

        Partie sans = Jouer("s161-sans-regle");
        Assert.Equal("rouge", sans.Premier("carton")!.Issue);
        Assert.All(sans.Trames, t => Assert.Equal(11, t.JoueursB.Count));
        Assert.Equal(0, sans.Compte("dix.sortis"));
    }

    // ================================================================== S162

    /// <summary>Les scènes d'avant que la spécification nomme (S126 n'avait pas de fichier : elle est devenue S157).</summary>
    public static IEnumerable<object[]> ScenesDAvant() =>
        new[] { "s24", "s25", "s26", "s27", "s34", "s34-force", "s34-force-surface", "s42", "s50", "s79", "s85", "s86", "s87", "s95", "s96", "s97", "s98", "s99", "s100", "s101", "s102",
                "s127", "s128", "s129", "s140", "s141", "s142", "s147", "s148", "s149", "s151" }
            .Where(n => File.Exists(Path.Combine(Depot.Racine, "donnees", "situations", n + ".json"))).Select(n => new object[] { n });

    [Theory(DisplayName = "S162 : les scènes d'avant, rejouées avec les règles du lot ajoutées aux leurs, gardent leur empreinte, sauf les deux fautes forcées de S34, qui reçoivent le carton de R210 (jaune par derrière ; rouge dans la surface, sans penalty : la scène n'allume pas R135) ; S25 ne change pas (son dernier toucheur est l'attaquant : six mètres)")]
    [MemberData(nameof(ScenesDAvant))]
    public void S162_LesScenesDAvantTiennent(string scene)
    {
        Partie avant = Jouer(scene);
        Partie avec = Jouer(scene, o =>
        {
            JsonArray allumees = o["regles_allumees"] as JsonArray ?? new JsonArray();
            if (o["regles_allumees"] == null) o["regles_allumees"] = allumees;
            foreach (string r in Dix)
                if (!allumees.Any(x => (string)x! == r)) allumees.Add(r);
        });
        if (ScenesQuiChangent.TryGetValue(scene, out string? pourquoi))
        {
            Assert.True(avant.Empreinte != avec.Empreinte, $"{scene} devait changer ({pourquoi}) et ne change pas");
            // Ce qui change est le carton de R210, et rien d'autre : le journal est le même aux lignes « carton » près jusqu'à la remise.
            Assert.Single(avec.De("carton"));
            Assert.Empty(avant.De("carton"));
            Assert.Equal(Champ(avant.Remise!, "sorte"), Champ(avec.Remise!, "sorte"));
            return;
        }
        Assert.Equal(avant.Empreinte, avec.Empreinte);
    }

    /// <summary>Les scènes d'avant dont le journal change avec le lot, et la règle du lot qui y joue.</summary>
    private static readonly Dictionary<string, string> ScenesQuiChangent = new()
    {
        // R210 : B6 tacle A7 par derrière : jaune. Rien d'autre ne change avant la remise.
        ["s34-force"] = "R210, tacle par derrière : carton jaune",
        // R210 : occasion nette détruite, aucun défenseur derrière : rouge. Pas de penalty : la scène n'allume pas R135, que R202 exige.
        ["s34-force-surface"] = "R210, occasion nette détruite : carton rouge (pas de penalty : R202 est sans effet sans R135, que cette scène n'allume pas)",
    };
}

