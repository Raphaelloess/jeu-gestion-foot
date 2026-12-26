using System.Text.Json.Nodes;
using Jeu.Commande;
using Jeu.Commande.Balayage;
using Jeu.Commande.Commandes;
using Jeu.Donnees;
using Jeu.Match.Agents;
using Jeu.Match.Agents.Decision;
using Jeu.Match.Agents.Etat;
using Jeu.Match.Agents.Physique;
using Jeu.Match.Contrat;
using Jeu.Noyau;
using Xunit;

namespace Jeu.Tests.Agents;

/// <summary>
/// Lot 24 « le hors-jeu et les fautes » (R225 : LeHorsJeuDuComportement.cs ; R226 : LesFautesDeContact.cs). Le lot n'a ni
/// fichier de situation ni clé « regles_allumees » : les interrupteurs s'allument par le moteur, comme R218 à R224. Les
/// scènes sont celles du dépôt, retouchées dans une copie des données :
/// - « s125 » (A7 porteur libre, A9 et B4 figés, gardien B1 figé en (103 ; 0)) : le passeur et la limite du hors-jeu ;
/// - « s08 » (R26 : la ligne de B remonte de u = 80 à u = 60 à 2 m/s, les attaquants de A la suivent) ;
/// - « s61 » et ses variantes (R114 : B4 tacle A7 au pas même où A7 frappe) : le tacle en retard ;
/// - « s153 » (R82), « s120-surface » (R172), « s121-dans-sa-surface » (R173) : la faute dans la surface du fautif.
///
/// D'OÙ VIENNENT LES NOMBRES : les chances se calculent de tête avec les réglages du dépôt (faute.base 0,10, faute.part_dos
/// 0,15, faute.part_agressivite 0,08, faute.max 0,6, faute.part_retard 0,45 (0,25 au lot 24, 0,45 depuis le calibrage 12), faute.coefficient_surface 0,2,
/// faute.vitesse_imprudente 5 m/s, hors_jeu.lecture_passeur 0,02) ; les tirages de l'arbitre sont imposés juste sous et juste au-dessus de la chance. Les
/// tests relisent ces réglages dans le fichier : un réglage qui change les fait échouer, c'est voulu. Un seul test porte
/// sur une fréquence (200 graines, intervalle à 95 %).
/// </summary>
public class TestsDuLot24
{
    private sealed record Partie(List<LigneDuJournal> Lignes, List<DecisionNotee> Decisions, SortedDictionary<long, PhotoDeLInstant> Photos)
    {
        public string Empreinte => ((Fin)Lignes[^1]).Empreinte;
        public Evenement[] Faits => Lignes.OfType<Evenement>().ToArray();
        public Evenement[] De(string genre) => Faits.Where(e => e.Genre == genre).OrderBy(e => e.Pas).ToArray();
        /// <summary>La première décision « jeu » de A7, avec ses options.</summary>
        public DecisionNotee PremiereDecisionDeA7 => Decisions.Where(d => d.Equipe == "A" && d.Numero == 7 && d.Cas == "jeu").OrderBy(d => d.Pas).First();
        /// <summary>u du joueur (repère de A, qui attaque vers u = 105 : u = x + 52,5) dans la photo du pas.</summary>
        public double U(long pas, string equipe, int numero) => Photos[pas].Joueurs.Single(j => j.Equipe == equipe && j.Numero == numero).X + 52.5;
    }

    private static Partie JouerDans(string racine, string situation, bool r225, bool r226, long graine)
    {
        var donnees = new DonneesDuJeu(racine);
        var decisions = new List<DecisionNotee>();
        var photos = new SortedDictionary<long, PhotoDeLInstant>();
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus, null, p => { photos[p.Pas] = p; return null!; })
        {
            AvecHorsJeuDuComportement = r225, AvecFautesDeContact = r226, NotesDuPorteur = decisions.Add,
        };
        EntreeDuMatch entree = CommandeSituation.Entree(donnees, m, donnees.LireSituation(situation), graine);
        return new Partie(JournalDuMatch.Jouer(m, entree).Select(l => l.Ligne).ToList(), decisions, photos);
    }

    /// <summary>Joue « situation », retouchée par « changer » dans une copie des données (effacée aussitôt), sur chaque graine.</summary>
    private static List<Partie> Jouer(string situation, bool r225, bool r226, Action<JsonObject>? changer, IEnumerable<long> graines)
    {
        string racine = changer == null ? Depot.Racine : Depot.CopieDesDonnees();
        try
        {
            if (changer != null)
            {
                string chemin = Path.Combine(racine, "donnees", "situations", situation + ".json");
                JsonObject o = JsonNode.Parse(File.ReadAllText(chemin))!.AsObject();
                changer(o);
                File.WriteAllText(chemin, o.ToJsonString());
            }
            return graines.Select(g => JouerDans(racine, situation, r225, r226, g)).ToList();
        }
        finally
        {
            // Une copie des données par scène jouée : effacée aussitôt (consigne : ne rien laisser dans /tmp).
            if (changer != null)
                try { Directory.Delete(racine, recursive: true); } catch (IOException) { }
        }
    }

    private static Partie Jouer(string situation, bool r225 = false, bool r226 = false, Action<JsonObject>? changer = null, long graine = 1) =>
        Jouer(situation, r225, r226, changer, new[] { graine })[0];

    private static JsonObject JoueurDuFichier(JsonObject situation, string equipe, int numero) =>
        situation["joueurs"]!.AsArray().Select(j => j!.AsObject()).Single(j => (string)j["equipe"]! == equipe && (int)j["numero"]! == numero);

    /// <summary>Pose le joueur en (u ; v) : par sa clé « position » s'il en a une, sinon par sa clé « poste ».</summary>
    private static void Placer(JsonObject situation, string equipe, int numero, double u, double v)
    {
        JsonObject j = JoueurDuFichier(situation, equipe, numero);
        j[j["position"] == null ? "poste" : "position"] = new JsonArray(u, v);
    }

    /// <summary>Impose les tirages du geste forcé du joueur (le premier est celui de l'arbitre, pour un TACLER).</summary>
    private static void Imposer(JsonObject situation, string equipe, int numero, params double[] tirages)
    {
        JsonObject geste = JoueurDuFichier(situation, equipe, numero)["geste"]!.AsObject();
        geste["erreur"] = "imposee";
        geste["tirages"] = new JsonArray(tirages.Select(t => (JsonNode)t).ToArray());
    }

    private static PhysiqueDuPas PhysiqueDuDepot(bool r226 = true)
    {
        var donnees = new DonneesDuJeu(Depot.Racine);
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        return new PhysiqueDuPas(new LecteurDeReglages(CommandeSituation.Entree(donnees, m, donnees.LireSituation("s125"), 1).ReglagesMoteur))
        {
            Lot24 = new InterrupteursDuLot24(FautesDeContact: r226),
        };
    }

    // ------------------------------------------------------------------ R225, 2 : le passeur lit la ligne de loin

    [Theory(DisplayName = "R225, 2, l'erreur de lecture (calcul de tête) : lecture × distance ; à 0,02, 40 cm à 20 m, 60 cm à 30 m ; rien à bout portant, rien quand la lecture vaut 0")]
    [InlineData(20.0, 0.02, 0.4)]
    [InlineData(30.0, 0.02, 0.6)]
    [InlineData(0.0, 0.02, 0.0)]
    [InlineData(25.0, 0.0, 0.0)]
    public void R225_ErreurDeLecture(double distance, double lecture, double attendue)
    {
        Assert.Equal(attendue, DecisionDesJoueurs.ErreurDeLectureDuPasseur(distance, lecture), 12);
    }

    /// <summary>
    /// A7, porteur libre, en (60 ; 0) ; A9 en (80 + e ; 10), figé (ou libre) ; B4 figé en (80 ; −12) : l'avant-dernier
    /// adversaire, la limite du hors-jeu est u = 80 ; le gardien B1 figé en (103 ; 0). A9 est à √((20 + e)² + 10²) m de A7 :
    /// 22,7 m pour e = 0,4 (erreur de lecture 0,45 m), 23,1 m pour e = 0,8 (0,46 m). « entoure » : trois défenseurs figés
    /// à 4,5 m de A7 (devant, à gauche, à droite) : il ne peut pas conduire, il lui reste la passe.
    /// </summary>
    private static Action<JsonObject> SceneDuPasseur(double e, bool a9Libre = false, bool entoure = false) => o =>
    {
        o["duree"] = 100;
        Placer(o, "A", 7, 60, 0);
        Placer(o, "A", 9, 80 + e, 10);
        JoueurDuFichier(o, "A", 9)["statut"] = a9Libre ? "libre" : "fige";
        Placer(o, "B", 4, 80, -12);
        if (!entoure) return;
        foreach ((int numero, double u, double v) in new[] { (5, 64.5, 0.0), (6, 60.0, 4.5), (8, 60.0, -4.5) })
        {
            JsonObject copie = JsonNode.Parse(JoueurDuFichier(o, "B", 4).ToJsonString())!.AsObject();
            copie["numero"] = numero;
            copie["position"] = new JsonArray(u, v);
            o["joueurs"]!.AsArray().Add(copie);
        }
    };

    [Fact(DisplayName = "R225, 2, le passeur : A9 dépasse la limite de 40 cm, à 22,7 m de A7 (erreur de lecture 0,45 m) : éteinte, A7 n'a aucune passe vers lui dans ses options ; allumée, il en a ; à 80 cm (plus que 0,46 m), il est écarté même allumée")]
    public void R225_LePasseurNeVoitPasUnHorsJeuDePeu()
    {
        Partie sans = Jouer("s125", changer: SceneDuPasseur(0.4)), avec = Jouer("s125", r225: true, changer: SceneDuPasseur(0.4));
        Assert.DoesNotContain(sans.PremiereDecisionDeA7.Options, o => o.Cible == 9 && o.Option.StartsWith("passe"));
        Assert.Contains(avec.PremiereDecisionDeA7.Options, o => o.Cible == 9 && o.Option == "passe_sol");

        Partie loin = Jouer("s125", r225: true, changer: SceneDuPasseur(0.8));
        Assert.DoesNotContain(loin.PremiereDecisionDeA7.Options, o => o.Cible == 9 && o.Option.StartsWith("passe"));
    }

    [Fact(DisplayName = "R225, 2, un partenaire en jeu : A9 à 50 cm sous la limite : la règle ne change rien, même empreinte allumée et éteinte, et la passe vers lui est dans les options des deux côtés")]
    public void R225_UnPartenaireEnJeuNeChangePas()
    {
        Partie sans = Jouer("s125", changer: SceneDuPasseur(-0.5)), avec = Jouer("s125", r225: true, changer: SceneDuPasseur(-0.5));
        Assert.Contains(sans.PremiereDecisionDeA7.Options, o => o.Cible == 9 && o.Option == "passe_sol");
        Assert.Contains(avec.PremiereDecisionDeA7.Options, o => o.Cible == 9 && o.Option == "passe_sol");
        Assert.Equal(sans.Empreinte, avec.Empreinte);
    }

    [Fact(DisplayName = "R225 et R62, la passe que le passeur se croit permise est sifflée : même scène, A9 libre à 40 cm au-delà de la limite, A7 forcé à lui passer au pas 1, règle allumée : lignes « hors_jeu » de A9, « ballon_mort », passe d'issue « hors_jeu » ; A9 à 50 cm sous la limite : il contrôle, aucun hors-jeu")]
    public void R225_LaPasseVersLeHorsJeuDePeuEstSifflee()
    {
        // Le choix de A7 dépend de ses notes (il préfère souvent conduire) : la passe est forcée, pour ne juger que la loi.
        Action<JsonObject> Forcee(double e) => o =>
        {
            SceneDuPasseur(e, a9Libre: true)(o);
            JsonObject a7 = JoueurDuFichier(o, "A", 7);
            a7["statut"] = "force";
            a7["geste"] = new JsonObject
            {
                ["nom"] = "PASSER",
                ["parametres"] = new JsonObject { ["point_vise"] = new JsonArray(80 + e, 10), ["partenaire"] = 9, ["trajectoire"] = "sol", ["vitesse"] = null },
                ["erreur"] = "sans_erreur",
                ["tirages"] = null,
            };
        };
        Partie auDela = Jouer("s125", r225: true, changer: Forcee(0.4));
        Evenement h = Assert.Single(auDela.De("hors_jeu"));
        Assert.Equal(("A", 9), (h.Equipe, h.Joueur));
        Evenement passe = auDela.De("passe").First(e => e.Equipe == "A" && e.Joueur == 7);
        Assert.Equal((1L, "hors_jeu"), (passe.Pas, passe.Issue));
        Assert.Equal(9L, passe.ChampPropre("vise")!.EnEntier());
        Assert.Contains(auDela.De("ballon_mort"), e => e.Pas == h.Pas && e.Issue == "hors_jeu");

        Partie enJeu = Jouer("s125", r225: true, changer: Forcee(-0.5));
        Assert.Empty(enJeu.De("hors_jeu"));
        Assert.Contains(enJeu.De("controle"), e => e.Equipe == "A" && e.Joueur == 9);
    }

    // ------------------------------------------------------------------ R225, 1 : l'attaquant joue sur la ligne

    [Fact(DisplayName = "R225, 1, S08 : la ligne de B remonte de u = 80 à u = 60 puis s'arrête. Éteinte : A10 reste à 1 m ou plus sous la limite et finit à u = 59 ; allumée : il vise la limite, se retrouve au-delà pendant qu'elle remonte, et finit à u = 60, sur la ligne, en jeu")]
    public void R225_LAttaquantJoueSurLaLigne()
    {
        Partie sans = Jouer("s08"), avec = Jouer("s08", r225: true);
        // La limite du pas : l'avant-dernier adversaire (la ligne de B, portée par la situation), jamais sous la médiane ni sous le ballon (52,5).
        double Limite(Partie p, long pas) => p.U(pas, "B", 3);
        long dernier = sans.Photos.Keys.Max();
        Assert.Equal(60.0, Limite(sans, dernier), 6);
        Assert.Equal(59.0, sans.U(dernier, "A", 10), 2);
        Assert.Equal(60.0, avec.U(dernier, "A", 10), 2);
        Assert.True(avec.U(dernier, "A", 10) <= Limite(avec, dernier), "à l'arrêt, A10 est sur la ligne : en jeu (R62 : strictement au-delà)");
        // Pendant la remontée (pas 20 à 100) : éteinte, jamais au-delà ; allumée, au-delà à plus d'un pas sur deux.
        List<long> remontee = sans.Photos.Keys.Where(pas => pas >= 20 && pas <= 100).ToList();
        Assert.All(remontee, pas => Assert.True(sans.U(pas, "A", 10) <= Limite(sans, pas), $"éteinte, pas {pas} : A10 en jeu"));
        int auDela = remontee.Count(pas => avec.U(pas, "A", 10) > Limite(avec, pas));
        Assert.True(auDela > remontee.Count / 2, $"allumée : A10 au-delà de la limite à {auDela} pas sur {remontee.Count} de la remontée");
    }

    // ------------------------------------------------------------------ R226, 1 : le tacle en retard

    [Theory(DisplayName = "R226, 1, la chance d'un tacle en retard (calcul de tête) : faute.base 0,10 + faute.part_retard 0,45 = 0,55 de face ou de côté, cran 3 ; + 0,15 de dos ; ± 0,08 aux crans 5 et 1 ; × ρ avant la borne ; jamais au-dessus de faute.max, 0,6")]
    // Avec 0,45 la somme dépasse vite le plafond : les cas « 0,60 » prouvent la borne, les autres (cran 1, ρ sous 1) la somme elle-même.
    [InlineData(0, 3, null, 0.55)]
    [InlineData(1, 3, null, 0.55)]
    [InlineData(-1, 3, null, 0.60)]   // 0,55 + 0,15 = 0,70, ramené à faute.max
    [InlineData(0, 5, null, 0.60)]    // 0,55 + 0,08 = 0,63, ramené à faute.max
    [InlineData(0, 1, null, 0.47)]    // 0,55 - 0,08
    [InlineData(0, 3, 1.5, 0.60)]     // 0,55 × 1,5 = 0,825, ramené à faute.max
    [InlineData(0, 3, 0.8, 0.44)]     // 0,55 × 0,8
    [InlineData(-1, 3, 0.5, 0.35)]    // (0,55 + 0,15) × 0,5 : la part de dos est dans la somme, avant ρ
    [InlineData(0, 5, 0.8, 0.504)]    // (0,55 + 0,08) × 0,8
    [InlineData(-1, 5, 2.0, 0.60)]
    public void R226_ChanceEnRetard(int angle, long cran, double? rho, double attendue)
    {
        Assert.Equal(-1, EstimationDuDuel.DeDos);
        Assert.Equal(attendue, PhysiqueDuDepot().ChanceDeFauteEnRetard(angle, cran, rho), 12);
    }

    [Fact(DisplayName = "R226, 1, S61 : B4 tacle A7 au pas où A7 passe. Éteinte : le tacle est sans objet (R114), la passe part. Allumée, arbitre à 0,54 (sous 0,55) : au pas 1, « duel » (tacle, faute, en_retard), « faute » de B4 sur A7, « ballon_mort » ; la passe ne part pas, coup franc pour A en (50 ; 0)")]
    public void R226_LeTacleEnRetardEstSiffle()
    {
        Action<JsonObject> sous = o => Imposer(o, "B", 4, 0.54, 0.5);
        Partie sans = Jouer("s61", changer: sous), avec = Jouer("s61", r226: true, changer: sous);
        // Éteinte : le journal de S61, tirage imposé ou non (il n'est pas lu).
        Assert.Equal(Jouer("s61").Empreinte, sans.Empreinte);
        Assert.Empty(sans.De("duel"));
        Assert.Single(sans.De("passe"));

        Evenement duel = Assert.Single(avec.De("duel"));
        Assert.Equal((1L, "faute", "A", 7), (duel.Pas, duel.Issue, duel.Equipe, duel.Joueur));
        Assert.Equal("tacle", duel.ChampPropre("declencheur")!.EnTexte());
        Assert.Equal(4L, duel.ChampPropre("defenseur")!.EnEntier());
        Assert.True(duel.ChampPropre(LignesDesDuels.ChampEnRetard)!.EnBooleen());
        Evenement faute = Assert.Single(avec.De("faute"));
        Assert.Equal((1L, "B", 4), (faute.Pas, faute.Equipe, faute.Joueur));
        Assert.Equal(7L, faute.ChampPropre("victime")!.EnEntier());
        Assert.Equal(new PointCm(-250, 0), faute.Position);
        Assert.Contains(avec.De("ballon_mort"), e => e.Pas == 1 && e.Issue == "faute");
        Assert.Empty(avec.De("passe"));
        Assert.Empty(avec.De("anomalie_technique"));
        // La trame montre le tacle qui a touché le joueur.
        JoueurDeTrame b4 = avec.Lignes.OfType<Trame>().First(t => t.Pas == 1).JoueursB.Single(j => j.Numero == 4);
        Assert.Equal("TACLER", b4.ChampsAjoutes.Single(c => c.Nom == "geste").Valeur.EnTexte());
        JoueurDeTrame sansTrace = sans.Lignes.OfType<Trame>().First(t => t.Pas == 1).JoueursB.Single(j => j.Numero == 4);
        Assert.True(sansTrace.ChampsAjoutes.Single(c => c.Nom == "geste").Valeur.EstNul, "éteinte : la trame ne montre pas le tacle sans objet (R114)");
    }

    [Fact(DisplayName = "R226, 1, S61, arbitre à 0,56 (au-dessus de 0,55) : pas de faute ; le tacle reste sans objet, sans ligne ni élimination, et la partie est celle de la règle éteinte (même empreinte : le tirage imposé n'est pas pris dans le flux)")]
    public void R226_LeTacleEnRetardSansFauteNeLaisseAucuneTrace()
    {
        Action<JsonObject> dessus = o => Imposer(o, "B", 4, 0.56, 0.5);
        Partie sans = Jouer("s61", changer: dessus), avec = Jouer("s61", r226: true, changer: dessus);
        Assert.Empty(avec.De("duel"));
        Assert.Empty(avec.De("faute"));
        Assert.Equal(sans.Empreinte, avec.Empreinte);
    }

    [Theory(DisplayName = "R226, 1, les autres frappes : le tacle lancé au pas d'un centre, d'un dégagement ou d'un tir est en retard lui aussi : arbitre imposé à 0, faute de B4 au pas 1, et la frappe n'a pas lieu")]
    [InlineData("s61-centre", "centre")]
    [InlineData("s61-degagement", "degagement")]
    [InlineData("s61-tir", "tir")]
    public void R226_LeTacleEnRetardSurLesAutresFrappes(string situation, string genre)
    {
        Action<JsonObject> zero = o => Imposer(o, "B", 4, 0.0, 0.5);
        Partie sans = Jouer(situation, changer: zero), avec = Jouer(situation, r226: true, changer: zero);
        Assert.Single(sans.De(genre));
        Assert.Empty(sans.De("faute"));
        Assert.Empty(avec.De(genre));
        Evenement faute = Assert.Single(avec.De("faute"));
        Assert.Equal((1L, "B", 4), (faute.Pas, faute.Equipe, faute.Joueur));
    }

    [Fact(DisplayName = "R226, 1, un tacle à l'heure n'est pas en retard : S61 « conduite » (A7 conduit, B4 tacle : un vrai duel de R82, au milieu du terrain) : même empreinte allumée et éteinte, et la ligne « duel » ne porte pas le champ « en_retard »")]
    public void R226_UnTacleALHeureNeChangePas()
    {
        Partie sans = Jouer("s61-conduite"), avec = Jouer("s61-conduite", r226: true);
        Assert.Equal(sans.Empreinte, avec.Empreinte);
        Assert.Null(avec.De("duel")[0].ChampPropre(LignesDesDuels.ChampEnRetard));
    }

    [Fact(DisplayName = "R226, 1, deux tacles en retard au même pas (B4 et B5 sur A7) : chacun tire à son tour, dans l'ordre des joueurs. B4 sans faute (0,99), B5 fautif (0) : faute de B5. B4 fautif : une seule faute, celle de B4 ; le tacle de B5 est retiré sans anomalie")]
    public void R226_DeuxTaclesEnRetard()
    {
        Action<JsonObject> Deux(double u4, double u5) => o =>
        {
            JsonObject b5 = JsonNode.Parse(JoueurDuFichier(o, "B", 4).ToJsonString())!.AsObject();
            b5["numero"] = 5;
            b5["poste"] = new JsonArray(50.5, -1.2);
            o["joueurs"]!.AsArray().Add(b5);
            Imposer(o, "B", 4, u4, 0.5);
            Imposer(o, "B", 5, u5, 0.5);
        };
        Partie second = Jouer("s61", r226: true, changer: Deux(0.99, 0.0));
        Assert.Equal(5, Assert.Single(second.De("faute")).Joueur);
        Partie premier = Jouer("s61", r226: true, changer: Deux(0.0, 0.0));
        Assert.Equal(4, Assert.Single(premier.De("faute")).Joueur);
        Assert.Single(premier.De("duel"));
        Assert.Empty(premier.De("anomalie_technique"));
        Assert.Empty(premier.De("passe"));
    }

    [Fact(DisplayName = "R226, 1, la fréquence, S61 sur 200 graines, arbitre tiré dans son flux : la part de fautes est dans l'intervalle à 95 % d'une chance de 0,55 (0,55 ± 1,96 × √(0,55 × 0,45 / 200) = 0,481 à 0,619) ; éteinte : aucune faute")]
    public void R226_LaFrequenceDuTacleEnRetard()
    {
        IEnumerable<long> graines = Enumerable.Range(1, 200).Select(g => (long)g);
        int fautes = Jouer("s61", false, true, null, graines).Count(p => p.De("faute").Length == 1);
        Assert.InRange(fautes / 200.0, 0.481, 0.619);
        Assert.All(Jouer("s61", false, false, null, Enumerable.Range(1, 20).Select(g => (long)g)), p => Assert.Empty(p.De("faute")));
    }

    // ------------------------------------------------------------------ R226, 2 : la prudence dans sa surface

    /// <summary>S61 portée dans la surface de B : A7 en (94 ; 0), A10 en (100 ; 8), B4 en (94,5 ; 1,2) ; A7 passe vers A10.</summary>
    private static Action<JsonObject> S61DansLaSurface(double arbitre) => o =>
    {
        Placer(o, "A", 7, 94, 0);
        Placer(o, "A", 10, 100, 8);
        Placer(o, "B", 4, 94.5, 1.2);
        JoueurDuFichier(o, "A", 7)["geste"]!["parametres"]!["point_vise"] = new JsonArray(100, 8);
        Imposer(o, "B", 4, arbitre, 0.5);
    };

    [Fact(DisplayName = "R226, 2, le tacle en retard dans sa surface : chance 0,55 × 0,2 = 0,11. Arbitre à 0,109 : faute de B4 ; à 0,111 : pas de faute, la passe part ; le même 0,111 au milieu du terrain (S61) donne la faute")]
    public void R226_LeTacleEnRetardDansSaSurface()
    {
        Assert.Single(Jouer("s61", r226: true, changer: S61DansLaSurface(0.109)).De("faute"));
        Partie debout = Jouer("s61", r226: true, changer: S61DansLaSurface(0.111));
        Assert.Empty(debout.De("faute"));
        Assert.Single(debout.De("passe"));
        Assert.Single(Jouer("s61", r226: true, changer: o => Imposer(o, "B", 4, 0.111, 0.5)).De("faute"));
    }

    [Fact(DisplayName = "R226, 2, le tacle (R82) dans sa surface, S153 : B4 tacle A10 en (94 ; 5), cran 5 : chance 0,18, et 0,036 dans sa surface. Arbitre à 0,04 : éteinte, faute et penalty ; allumée, pas de faute, le duel se joue (0,5). Arbitre à 0,035 : faute et penalty, allumée aussi")]
    public void R226_LeTacleDansSaSurface()
    {
        Action<JsonObject> Arbitre(double u) => o => Imposer(o, "B", 4, u, 0.5);
        Partie sans = Jouer("s153", changer: Arbitre(0.04)), avec = Jouer("s153", r226: true, changer: Arbitre(0.04));
        Assert.Single(sans.De("faute"));
        Assert.Contains(sans.De("remise_en_jeu"), e => e.ChampPropre("sorte")!.EnTexte() == "penalty");
        // Le tacle de B4 est au pas 1 ; la scène continue ensuite, et un autre tacle en retard peut siffler plus tard (A10 au pas 11
        // avec la graine 1 depuis que faute.part_retard vaut 0,45) : seule la faute du pas 1 est ce que ce test regarde.
        Assert.DoesNotContain(avec.De("faute"), f => f.Pas == 1);
        Assert.NotEqual("faute", avec.De("duel")[0].Issue);
        Assert.DoesNotContain(avec.De("remise_en_jeu"), e => e.ChampPropre("sorte")!.EnTexte() == "penalty");

        Partie dessous = Jouer("s153", r226: true, changer: Arbitre(0.035));
        Assert.Single(dessous.De("faute"));
        Assert.Contains(dessous.De("remise_en_jeu"), e => e.ChampPropre("sorte")!.EnTexte() == "penalty");
    }

    [Fact(DisplayName = "R226, 2, le dribble seul (R172) dans sa surface, S120 « surface » (arbitre 0,05, chance 0,10) : éteinte, faute de B6 ; allumée (chance 0,02), pas de faute, B6 est éliminé. Au milieu du terrain (S120) : même empreinte allumée et éteinte")]
    public void R226_LeDribbleDansSaSurface()
    {
        Assert.Single(Jouer("s120-surface").De("faute"));
        Partie avec = Jouer("s120-surface", r226: true);
        Assert.Empty(avec.De("faute"));
        Assert.Equal("defenseur_elimine", avec.De("duel")[0].Issue);
        Assert.Equal(Jouer("s120").Empreinte, Jouer("s120", r226: true).Empreinte);
    }

    [Fact(DisplayName = "R226, 2, le duel aérien (R173) dans sa surface, S121 « dans sa surface » (arbitre 0,05, chance 0,10, A4 perdant dans sa surface) : éteinte, faute de A4 ; allumée (chance 0,02), pas de faute, B9 joue sa tête. Au milieu du terrain (S121) : même empreinte")]
    public void R226_LeDuelAerienDansSaSurface()
    {
        Assert.Single(Jouer("s121-dans-sa-surface").De("faute"));
        Partie avec = Jouer("s121-dans-sa-surface", r226: true);
        Assert.Empty(avec.De("faute"));
        Evenement tete = avec.De("tete")[0];
        Assert.Equal(("B", 9), (tete.Equipe, tete.Joueur));
        Assert.Equal(Jouer("s121").Empreinte, Jouer("s121", r226: true).Empreinte);
    }

    // ------------------------------------------------------------------ R226, 3 : le carton du tacle en retard

    /// <summary>
    /// S153 (lot 15 allumé : cartons, penalty), A10 forcé à passer au sol vers A11 au pas 1 pendant que B4 le tacle (arbitre
    /// imposé à 0 : faute). A10 en (u ; 5), B4 en (u + 0,5 ; 6,2), lancé à « vitesse » m/s vers A10.
    /// </summary>
    private static Action<JsonObject> S153EnRetard(double u, double vitesse) => o =>
    {
        JsonObject a10 = JoueurDuFichier(o, "A", 10);
        a10["position"] = new JsonArray(u, 5);
        a10["statut"] = "force";
        a10["geste"] = JsonNode.Parse("""{"nom":"PASSER","parametres":{"point_vise":[88,6],"partenaire":11,"trajectoire":"sol","vitesse":null},"erreur":"sans_erreur","tirages":null}""");
        JsonObject b4 = JoueurDuFichier(o, "B", 4);
        b4["position"] = new JsonArray(u + 0.5, 6.2);
        b4["vitesse"] = new JsonArray(0, -vitesse);
        Imposer(o, "B", 4, 0.0, 0.5);
    };

    [Fact(DisplayName = "R226, 3, le tacle en retard imprudent : faute de B4 sur A10 en (60 ; 5), à 45 m du but de B (aucun cas de R210). B4 lancé à 6 m/s (5 ou plus) : carton jaune, motif « tacle_en_retard » ; à 4 m/s : faute sans carton ; règle éteinte : ni faute ni carton")]
    public void R226_LeCartonDuTacleEnRetardImprudent()
    {
        Partie vite = Jouer("s153", r226: true, changer: S153EnRetard(60, 6.0));
        Assert.Single(vite.De("faute"));
        Evenement carton = Assert.Single(vite.De("carton"));
        Assert.Equal(("B", 4, "jaune"), (carton.Equipe, carton.Joueur, carton.Issue));
        Assert.Equal(PhysiqueDuPas.MotifTacleEnRetard, carton.ChampPropre("motif")!.EnTexte());
        Assert.Equal("tacle_en_retard", PhysiqueDuPas.MotifTacleEnRetard);

        Partie lent = Jouer("s153", r226: true, changer: S153EnRetard(60, 4.0));
        Assert.Single(lent.De("faute"));
        Assert.Empty(lent.De("carton"));

        Partie eteinte = Jouer("s153", changer: S153EnRetard(60, 6.0));
        Assert.Empty(eteinte.De("faute"));
        Assert.Empty(eteinte.De("carton"));
    }

    [Fact(DisplayName = "R226, 3, un tacle en retard ne détruit pas une occasion nette : S153, faute de B4 en (94 ; 5), dans sa surface, aucun défenseur derrière. À l'heure (A10 garde le ballon) : jaune « occasion_nette » et penalty. En retard (A10 passait) : jaune « attaque_prometteuse », penalty, jamais « occasion_nette »")]
    public void R226_UnTacleEnRetardNEstPasUneOccasionNette()
    {
        Partie aLHeure = Jouer("s153", r226: true, changer: o => Imposer(o, "B", 4, 0.0, 0.5));
        Assert.Equal("occasion_nette", Assert.Single(aLHeure.De("carton")).ChampPropre("motif")!.EnTexte());

        Partie enRetard = Jouer("s153", r226: true, changer: S153EnRetard(94, 0.0));
        Assert.True(enRetard.De("duel")[0].ChampPropre(LignesDesDuels.ChampEnRetard)!.EnBooleen());
        Evenement carton = Assert.Single(enRetard.De("carton"));
        Assert.Equal("jaune", carton.Issue);
        Assert.Equal("attaque_prometteuse", carton.ChampPropre("motif")!.EnTexte());
        Assert.Contains(enRetard.De("remise_en_jeu"), e => e.ChampPropre("sorte")!.EnTexte() == "penalty");
    }

    [Theory(DisplayName = "R226, 3, le seuil (calcul de tête) : à « faute.vitesse_imprudente » (5 m/s) ou plus, le tacle en retard est imprudent ; en dessous, non")]
    [InlineData(5.0, true)]
    [InlineData(7.2, true)]
    [InlineData(4.99, false)]
    [InlineData(0.0, false)]
    public void R226_LeSeuilDuTacleImprudent(double vitesse, bool attendu)
    {
        Assert.Equal(attendu, PhysiqueDuDepot().TacleImprudent(vitesse));
    }

    // ------------------------------------------------------------------ la ligne du journal, les interrupteurs, les réglages

    [Fact(DisplayName = "R226, la ligne « duel » en retard : seul un tacle qui finit en faute peut porter « en_retard » ; un duel gagné ou un dribble « en retard » est refusé, en français")]
    public void R226_LaLigneEnRetard()
    {
        JoueurSurLeTerrain Joueur(string equipe, int numero) => new()
        {
            Equipe = equipe, Numero = numero, Emplacement = null, EstGardien = false,
            Qualites = Valeur.Objet(Array.Empty<Champ>()), Ecarts = Valeur.Objet(Array.Empty<Champ>()),
        };
        JoueurSurLeTerrain a = Joueur("A", 7), b = Joueur("B", 4);
        Evenement ligne = LignesDesDuels.DuelAuSol(1, a, b, LignesDesDuels.DeclencheurTacle, LignesDesDuels.IssueFaute, 0.0, 0.0, enRetard: true);
        Assert.True(ligne.ChampPropre(LignesDesDuels.ChampEnRetard)!.EnBooleen());
        Assert.Null(LignesDesDuels.DuelAuSol(1, a, b, LignesDesDuels.DeclencheurTacle, LignesDesDuels.IssueFaute, 0.0, 0.0).ChampPropre(LignesDesDuels.ChampEnRetard));
        ArgumentException e = Assert.Throws<ArgumentException>(() => LignesDesDuels.DuelAuSol(1, a, b, LignesDesDuels.DeclencheurTacle, LignesDesDuels.BallonGagne, 0.0, 0.0, enRetard: true));
        Assert.Contains("en retard", e.Message);
        Assert.Throws<ArgumentException>(() => LignesDesDuels.DuelAuSol(1, a, b, LignesDesDuels.DeclencheurDribble, LignesDesDuels.IssueFaute, 0.0, 0.0, fauteSurDribble: true, enRetard: true));
    }

    [Fact(DisplayName = "R225 et R226, les interrupteurs : éteints par défaut dans le moteur ; les clés « r225-hors-jeu » et « r226-fautes » du balayage n'allument chacune que le sien ; le plan « lot-24 » existe ; les cinq réglages du lot")]
    public void Interrupteurs_()
    {
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Assert.False(m.AvecHorsJeuDuComportement);
        Assert.False(m.AvecFautesDeContact);
        Interrupteurs.Appliquer(m, new[] { "r225-hors-jeu" });
        Assert.True(m.AvecHorsJeuDuComportement);
        Assert.False(m.AvecFautesDeContact);
        var n = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Interrupteurs.Appliquer(n, new[] { "r226-fautes" });
        Assert.True(n.AvecFautesDeContact);
        Assert.False(n.AvecHorsJeuDuComportement);
        Assert.False(n.AvecSortiesDeLaDefense);
        Assert.False(n.AvecCentresDeLAilier);
        Assert.False(n.AvecDefenseCollective);
        Assert.Contains("lot-24", Plans.Noms);
        Assert.Equal(new InterrupteursDuLot24(false, false), InterrupteursDuLot24.Eteints);
        Assert.Equal(new[] { "hors_jeu.marge_attaquant", "hors_jeu.lecture_passeur" }, InterrupteursDuLot24.ReglagesLusParLaDecision);
        Assert.Equal(new[] { "faute.part_retard", "faute.coefficient_surface", "faute.vitesse_imprudente" }, InterrupteursDuLot24.ReglagesLusParLaPhysique);
        Assert.All(InterrupteursDuLot24.ReglagesLusParLaDecision.Concat(InterrupteursDuLot24.ReglagesLusParLaPhysique), nom => Assert.Contains(nom, NomsDesReglages.Tous));
    }

    [Theory(DisplayName = "R225 et R226, les réglages : une marge ou une lecture négative, une part de retard ou un coefficient de surface hors de 0 à 1, une vitesse imprudente négative arrêtent le match avant de jouer, en français, en nommant la clé")]
    [InlineData("hors_jeu.marge_attaquant", -0.5)]
    [InlineData("hors_jeu.lecture_passeur", -0.01)]
    [InlineData("faute.part_retard", -0.1)]
    [InlineData("faute.part_retard", 1.5)]
    [InlineData("faute.coefficient_surface", -0.1)]
    [InlineData("faute.coefficient_surface", 1.5)]
    [InlineData("faute.vitesse_imprudente", -1.0)]
    public void ReglageRefuse(string nom, double valeur)
    {
        ErreurDEntree e = Assert.Throws<ErreurDEntree>(() => Jouer("s61", changer: o => o["reglages"] = new JsonObject { [nom] = valeur }));
        Assert.Contains(nom, e.Message);
        Assert.Contains("donnees/reglages/agents.json", e.Message);
    }
}
