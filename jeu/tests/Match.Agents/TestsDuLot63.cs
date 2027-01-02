using System.Globalization;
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
using Xunit.Abstractions;

namespace Jeu.Tests.Agents;

/// <summary>
/// Lot 63 « le ballon qui entre dans le but et le coup franc que personne ne marque » (R296 : Physique/LeLot63.cs et SortieDuGardien.cs ; R297 : Decision/LeLot63.cs et Lot15.cs).
/// Trois familles : (1) les lois seules, sur des nombres (<see cref="PhysiqueDuPas.EntreDansLeCadre"/>, <see cref="PhysiqueDuPas.HauteurApres"/>) ; (2) R296 sur une scène « essai » écrite ici : un centre lobé, sans erreur, part de loin
/// et franchit la ligne de but entre les poteaux, sous la barre (le cas du pas 28600 de la graine 1 de K15), le gardien de l'équipe qui défend est posé à 3 m à côté du point d'entrée, tous les autres joueurs restent où ils sont ;
/// R297 sur la scène S159 (coup franc dans la surface), ramenée à 23 m du but pour qu'un mur se place ; (3) les interrupteurs, les clés, le plan. Les nombres de la scène viennent du journal, jamais relevés à la main.
/// Positions de la situation : A attaque vers u = 105 ; dans le journal, x = u − 52,5 et y = −v.
/// </summary>
public class TestsDuLot63
{
    private readonly ITestOutputHelper _sortie;

    public TestsDuLot63(ITestOutputHelper sortie) => _sortie = sortie;

    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    private static string F(double x) => x.ToString("R", Invariant);

    private static string Champ(Evenement e, string nom) => e.ChampPropre(nom)?.EnJson().Trim('"') ?? "";

    private static (double U, double V) UV(PointCm p) => ((p.X + 5250) / 100.0, -p.Y / 100.0);

    private static double Distance((double U, double V) a, (double U, double V) b) => Math.Sqrt((a.U - b.U) * (a.U - b.U) + (a.V - b.V) * (a.V - b.V));

    private sealed class DecisionDEssai : IDecision
    {
        public Intention Decider(PhotoDeLInstant photo, JoueurVu joueur, Hasard flux) => new(new Deplacement(joueur.X, joueur.Y, 0.0, "placement"), null);
    }

    // ================================================================== R296 : les lois seules

    [Theory(DisplayName = "R296, la loi seule : un ballon entre dans le but que garde une équipe de sens d'attaque -1 s'il franchit une ligne de but, du côté x > 0, entre les poteaux (|y| < 3,66) et sous la barre (moins de 2,44 m) ; ligne de touche, autre but, poteau (3,66 m, exclu), barre (2,44 m, exclue), un centimètre en deçà : admis")]
    [InlineData("ligne de but", 52.5, 0.95, 0.97, -1, true)]
    [InlineData("ligne de but", 52.5, -3.65, 0.0, -1, true)]
    [InlineData("ligne de but", 52.5, 3.65, 2.43, -1, true)]
    [InlineData("ligne de but", 52.5, 3.66, 1.0, -1, false)]
    [InlineData("ligne de but", 52.5, -3.66, 1.0, -1, false)]
    [InlineData("ligne de but", 52.5, 0.0, 2.44, -1, false)]
    [InlineData("ligne de but", 52.5, 0.0, 6.0, -1, false)]
    [InlineData("ligne de but", -52.5, 0.95, 0.97, -1, false)]
    [InlineData("ligne de but", -52.5, 0.95, 0.97, 1, true)]
    [InlineData("ligne de but", 52.5, 0.95, 0.97, 1, false)]
    [InlineData("ligne de touche", 20.0, 34.0, 0.5, -1, false)]
    [InlineData("ligne de touche", 20.0, 1.0, 0.5, -1, false)]
    public void R296_LaLoiSeule(string ligne, double x, double y, double hauteur, int sensDuGardien, bool attendu) =>
        Assert.Equal(attendu, PhysiqueDuPas.EntreDansLeCadre(ligne, x, y, hauteur, sensDuGardien));

    [Fact(DisplayName = "R296, la hauteur d'un ballon en l'air à un instant : h + vz × t − g × t² / 2 (la gravité seule), à l'instant 0 elle est h ; une montée puis une descente redonnent le sol")]
    public void R296_LaHauteur()
    {
        Assert.Equal(1.5, PhysiqueDuPas.HauteurApres(1.5, 8.0, 9.81, 0.0));
        Assert.Equal(1.5 + 8.0 * 0.5 - 9.81 * 0.25 / 2.0, PhysiqueDuPas.HauteurApres(1.5, 8.0, 9.81, 0.5), 12);
        Assert.Equal(0.0, PhysiqueDuPas.HauteurApres(0.0, 9.81, 9.81, 2.0), 12);
    }

    // ================================================================== R296 : la scène

    private sealed record Partie(List<LigneDuJournal> Lignes, SortedDictionary<long, Trame> Trames)
    {
        public Evenement[] Faits => Lignes.OfType<Evenement>().ToArray();
        public string Empreinte => ((Fin)Lignes[^1]).Empreinte;
        public Evenement[] De(string genre) => Faits.Where(e => e.Genre == genre).OrderBy(e => e.Pas).ToArray();
        public bool But => Faits.Any(e => e.Genre == "but");
        public Evenement Centre => De("centre").First();
        public (double U, double V) Ou(long pas, string equipe, int numero) =>
            UV((equipe == "A" ? Trames[pas].JoueursA : Trames[pas].JoueursB).Single(j => j.Numero == numero).Position);
    }

    /// <summary>
    /// Un centre lobé, sans erreur, de « tireur » (équipe A : n° 6, ou B : n° 6) posé en (tx ; ty) vers (vx ; vy), et le gardien de B (n° 1) posé en (gx ; gy) ; tous les joueurs restent où ils sont (décision d'essai).
    /// Pour un centre de B (« enContreSonCamp ») le tireur est B6 et le but visé est celui de B lui-même.
    /// </summary>
    private static Partie Jouer(bool r296, double tx, double ty, double vx, double vy, double gx, double gy, bool enContreSonCamp = false, long graine = 1, string? geste = null)
    {
        string racine = Depot.CopieDesDonnees();
        try
        {
            string tireur = enContreSonCamp ? "B" : "A";
            File.WriteAllText(Path.Combine(racine, "donnees", "situations", "essai.json"),
                "{ \"version_format\": 1, \"format\": \"situation-de-test\", \"nom\": \"essai\", \"moteur\": \"agents\", \"description\": \"Situation écrite par un test du lot 63.\", " +
                "\"equipes\": { \"A\": { \"equipe\": \"equipe-a\", \"tactique\": \"base-442\" }, \"B\": { \"equipe\": \"equipe-b\", \"tactique\": \"base-442\" } }, " +
                $"\"regles_allumees\": [\"gardien_sort_ou_tient\"], \"terrain\": {{ \"longueur\": 105, \"largeur\": 68 }}, \"duree\": 60, \"possession\": \"{tireur}\", " +
                $"\"ballon\": {{ \"etat\": \"tenu\", \"porteur\": {{ \"equipe\": \"{tireur}\", \"numero\": 6 }}, \"position\": null, \"hauteur\": 0, \"vitesse\": [0, 0, 0], \"remise\": null }}, " +
                "\"joueurs\": [ " +
                $"{{ \"equipe\": \"{tireur}\", \"numero\": 6, \"statut\": \"force_puis_fige\", \"position\": [{F(tx)}, {F(ty)}], \"poste\": null, \"vitesse\": [0, 0], \"cible\": null, \"allure\": null, " +
                $"\"geste\": {geste ?? $"{{ \"nom\": \"CENTRER\", \"parametres\": {{ \"point_vise\": [{F(vx)}, {F(vy)}] }}, \"erreur\": \"sans_erreur\", \"tirages\": null }}"}, \"attributs\": {{}} }}, " +
                $"{{ \"equipe\": \"B\", \"numero\": 1, \"statut\": \"libre\", \"position\": [{F(gx)}, {F(gy)}], \"poste\": null, \"vitesse\": [0, 0], \"cible\": null, \"allure\": null, \"geste\": null, \"attributs\": {{}} }}" +
                " ], \"deplacements\": [], \"affichage\": { \"pastille\": null, \"hauteur_du_ballon\": true } }");
            var donnees = new DonneesDuJeu(racine);
            var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus, new DecisionDEssai()) { SansJeuDeTete = true, AvecLeGardienVaSurLeBallonQuiEntre = r296 };
            EntreeDuMatch entree = CommandeSituation.Entree(donnees, m, donnees.LireSituation("essai"), graine);
            List<LigneDuJournal> lignes = JournalDuMatch.Jouer(m, entree).Select(l => l.Ligne).ToList();
            var trames = new SortedDictionary<long, Trame>();
            foreach (Trame t in lignes.OfType<Trame>()) trames[t.Pas] = t;
            return new Partie(lignes, trames);
        }
        finally
        {
            try { Directory.Delete(racine, recursive: true); } catch (IOException) { }
        }
    }

    // Le centre de la graine 1 de K15 (pas 28600) : de (34,8 ; −28,6) du journal, soit (87,3 ; −28,6) de la situation, vers un point derrière la ligne de but ; le gardien (51,4 ; −2,4) du journal.
    private const double DepartU = 87.3, DepartV = -28.6, GardienU = 103.0, GardienV = -2.7, VisU = 106.0, VisV = 1.0;

    [Fact(DisplayName = "R296, éteinte : le centre lobé franchit la ligne de but entre les poteaux, sous la barre, à 2 m et plus du gardien, qui ne bouge pas : but (ligne « but » de A, centre d'issue « sortie », aucun toucheur), comme au pas 28600 de la graine 1 de K15")]
    public void R296_EteinteLeGardienNeBougePas()
    {
        Partie p = Jouer(false, DepartU, DepartV, VisU, VisV, GardienU, GardienV);
        Evenement centre = p.Centre;
        Assert.Equal("sortie", centre.Issue);
        Assert.True(p.But, string.Join("\n", p.Faits.Select(e => e.Pas + " " + e.Genre + " " + e.Issue)));
        Evenement but = p.De("but").Single();
        Assert.Equal("A", but.Equipe);
        Assert.InRange(but.Pas, centre.Pas + 21, centre.Pas + 24);
        (double u, double v) = p.Ou(centre.Pas, "B", 1);
        (double u2, double v2) = p.Ou(but.Pas, "B", 1);
        Assert.True(Distance((u, v), (u2, v2)) < 0.3, $"le gardien a bougé de {Distance((u, v), (u2, v2))} m");
    }

    [Fact(DisplayName = "R296, allumée : le gardien court vers le point où le ballon franchit la ligne et le prend (« controle » réussi du gardien, possession de cause « gardien ») : aucun but, le centre est « interceptee » par B n° 1 ; il a bougé de plus de 3 m, vers le point d'entrée")]
    public void R296_AllumeeLeGardienPrendLeBallon()
    {
        Partie sans = Jouer(false, DepartU, DepartV, VisU, VisV, GardienU, GardienV);
        Partie p = Jouer(true, DepartU, DepartV, VisU, VisV, GardienU, GardienV);
        Assert.False(p.But);
        Evenement centre = p.Centre;
        Assert.Equal("interceptee", centre.Issue);
        Assert.Contains("\"equipe\":\"B\"", Champ(centre, "touche_par"));
        Assert.Contains("\"numero\":1", Champ(centre, "touche_par"));
        Evenement prise = p.De("controle").First(e => e.Equipe == "B" && e.Joueur == 1);
        Assert.Equal("reussi", prise.Issue);
        Assert.True(prise.Pas >= centre.Pas + 10 && prise.Pas <= centre.Pas + 23, $"prise au pas {prise.Pas}, centre au pas {centre.Pas}");
        // Il est parti vers le point d'entrée : de 3,7 m de lui (v −2,7 → +1,0), il en est à moins de 1,3 m (« gardien_provisoire.portee » 1,2 m, plus la marge du pas).
        (double u0, double v0) = p.Ou(centre.Pas, "B", 1);
        (double u1, double v1) = p.Ou(prise.Pas, "B", 1);
        Assert.True(Distance((u0, v0), (u1, v1)) > 2.0, $"le gardien n'a bougé que de {Distance((u0, v0), (u1, v1))} m");
        Assert.True(v1 > v0 + 2.0, $"v : {v0} puis {v1}");
        Assert.Equal(sans.Centre.Pas, centre.Pas);
        // Il se jette : il ne freine pas en arrivant (vitesse de plus de 4 m/s au pas 16 après le centre, 4,24 m/s mesurés ; freiné, 2,97).
        (double ua, double va) = p.Ou(centre.Pas + 15, "B", 1);
        (double ub, double vb) = p.Ou(centre.Pas + 16, "B", 1);
        Assert.True(Distance((ua, va), (ub, vb)) * 10.0 > 4.0, $"vitesse {Distance((ua, va), (ub, vb)) * 10.0} m/s");
    }

    [Fact(DisplayName = "R296, la difficulté vient de la distance et du temps : le même centre (2,2 s de vol), le gardien de B à 6,5 m du point d'entrée y arrive à pleine course et le prend ; à 8 m (sa réaction, puis 8 m à courir) il n'y est pas et le ballon entre quand même ; à 2,3 m, il le prend")]
    public void R296_TropLoinLeGardienNArrivePas()
    {
        Assert.False(Jouer(true, DepartU, DepartV, VisU, VisV, 103.0, -6.5).But, "à 6,5 m il y est");
        Assert.True(Jouer(true, DepartU, DepartV, VisU, VisV, 103.0, -8.0).But, "à 8 m il n'y est pas");
        Assert.False(Jouer(true, DepartU, DepartV, VisU, VisV, GardienU, GardienV).But);
        // Éteinte, jamais : le gardien à 6,5 m ne bouge pas, le ballon entre.
        Assert.True(Jouer(false, DepartU, DepartV, VisU, VisV, 103.0, -6.5).But);
    }

    [Fact(DisplayName = "R296, hors du cadre : un ballon qui passe la ligne de but à 9 m de l'axe (à côté des poteaux) ou à 3 m du sol (au-dessus de la barre) ne déplace pas le gardien : même journal, même empreinte, règle allumée ou éteinte, et pas de but")]
    public void R296_HorsDuCadreRienNeChange()
    {
        // À côté : le point visé à 9 m de l'axe ; au-dessus : le ballon franchit la ligne à 3,1 m du sol, entre les poteaux (visée 107,5 ; 1,0).
        Partie cote = Jouer(false, DepartU, DepartV, VisU, 9.0, GardienU, GardienV), coteAllumee = Jouer(true, DepartU, DepartV, VisU, 9.0, GardienU, GardienV);
        Assert.False(cote.But);
        Assert.Equal(cote.Empreinte, coteAllumee.Empreinte);
        Partie haut = Jouer(false, DepartU, DepartV, 107.5, VisV, GardienU, GardienV), hautAllumee = Jouer(true, DepartU, DepartV, 107.5, VisV, GardienU, GardienV);
        Assert.False(haut.But);
        Assert.Equal("sortie", haut.Centre.Issue);
        Assert.Equal(haut.Empreinte, hautAllumee.Empreinte);
    }

    [Fact(DisplayName = "R296, le ballon d'un équipier compte aussi : un centre de B n° 6 qui va dans son propre but (déviation, dégagement raté) entre règle éteinte (but pour A), et le gardien de B le prend règle allumée")]
    public void R296_LeBallonDeSonEquipier()
    {
        // B6 en (80 ; −20) lobe vers (107,5 ; 1) : le but que B garde.
        Partie sans = Jouer(false, 80.0, -20.0, VisU, VisV, GardienU, GardienV, enContreSonCamp: true);
        Assert.True(sans.But);
        Assert.Equal("A", Champ(sans.De("but").Single(), "pour"));
        Partie avec = Jouer(true, 80.0, -20.0, VisU, VisV, GardienU, GardienV, enContreSonCamp: true);
        Assert.False(avec.But);
        Assert.Contains(avec.De("controle"), e => e.Equipe == "B" && e.Joueur == 1 && e.Issue == "reussi");
    }

    [Fact(DisplayName = "R296, la passe au sol de son équipier reste à R138 : B n° 6 passe au sol vers la surface de B, le gardien de B ne bouge pas plus, règle allumée ou éteinte : même empreinte")]
    public void R296_LaPasseAuSolDeSonEquipier()
    {
        string sol = "{ \"nom\": \"PASSER\", \"parametres\": { \"point_vise\": [100.0, -2.0], \"partenaire\": null, \"trajectoire\": \"sol\", \"vitesse\": 12 }, \"erreur\": \"sans_erreur\", \"tirages\": null }";
        Partie sans = Jouer(false, 80.0, -20.0, 0.0, 0.0, GardienU, GardienV, true, 1, sol), avec = Jouer(true, 80.0, -20.0, 0.0, 0.0, GardienU, GardienV, true, 1, sol);
        Assert.Equal("passe", sans.Faits.First(e => e.Pas < 5).Genre);
        Assert.Equal(sans.Empreinte, avec.Empreinte);
    }

    [Fact(DisplayName = "R296, le centre lobé de son équipier qui retombe dans la surface reste à R138 (qui écarte le ballon de son équipe) : B n° 6 lobe vers (98 ; 3), le gardien de B ne bouge pas plus, règle allumée ou éteinte : même empreinte")]
    public void R296_LeCentreDeSonEquipierQuiRetombeDansSaSurface()
    {
        string lob = "{ \"nom\": \"CENTRER\", \"parametres\": { \"point_vise\": [98.0, 3.0] }, \"erreur\": \"sans_erreur\", \"tirages\": null }";
        Partie sans = Jouer(false, 80.0, -20.0, 0.0, 0.0, GardienU, GardienV, true, 1, lob), avec = Jouer(true, 80.0, -20.0, 0.0, 0.0, GardienU, GardienV, true, 1, lob);
        Assert.Equal("centre", sans.Faits.First(e => e.Pas < 5).Genre);
        Assert.Equal(sans.Empreinte, avec.Empreinte);
    }

    [Fact(DisplayName = "R296, le gardien de l'autre équipe ne bouge pas pour un ballon qui entre dans le but adverse : un centre de A vers le but de A (derrière lui), le gardien de B reste, règle allumée ou non : même empreinte")]
    public void R296_LeButDeLAutre()
    {
        // A6 en (40 ; −20) lobe vers (−2,5 ; 1) : le ballon franchit la ligne de but de A (x < 0) ; le gardien de B, loin, ne doit pas bouger.
        Partie sans = Jouer(false, 40.0, -20.0, -2.5, 1.0, GardienU, GardienV), avec = Jouer(true, 40.0, -20.0, -2.5, 1.0, GardienU, GardienV);
        Assert.Equal(sans.Empreinte, avec.Empreinte);
    }


    // ================================================================== R297 : la scène

    private sealed record PartieDuCoupFranc(EntreeDuMatch Entree, List<LigneDuJournal> Lignes, SortedDictionary<long, PhotoDeLInstant> Photos)
    {
        public Evenement[] Faits => Lignes.OfType<Evenement>().ToArray();
        public Evenement? Remise => Faits.Where(e => e.Genre == "remise_en_jeu").OrderBy(e => e.Pas).FirstOrDefault();
        public PlanVu? Plan => Photos.Values.Select(p => p.PlanDeRemise).FirstOrDefault(pl => pl != null);
        public Trame Au(long pas) => Lignes.OfType<Trame>().Single(t => t.Pas == pas);
        public string Empreinte => ((Fin)Lignes[^1]).Empreinte;
    }

    /// <summary>S159, le coup franc ramené à (83 ; 6) : 23 m du but, de faute, donc un mur (R208) et cinq attaquants en appel (R209) ; « changer » modifie la scène ; « r297 » allume la règle.</summary>
    private static PartieDuCoupFranc JouerLeCoupFranc(bool r297, Action<JsonObject>? changer = null, string situation = "s159", bool aLaPlace = true, long graine = 1)
    {
        string racine = Depot.CopieDesDonnees();
        try
        {
            string chemin = Path.Combine(racine, "donnees", "situations", situation + ".json");
            JsonObject o = JsonNode.Parse(File.ReadAllText(chemin))!.AsObject();
            if (aLaPlace)
                foreach (JsonNode? j in o["joueurs"]!.AsArray())
                {
                    string eq = j!["equipe"]!.GetValue<string>();
                    int n = j["numero"]!.GetValue<int>();
                    if (eq == "A" && n == 8) j["position"] = new JsonArray(83.0, 6.0);
                    if (eq == "B" && n == 6) j["position"] = new JsonArray(84.0, 6.0);
                }
            changer?.Invoke(o);
            File.WriteAllText(chemin, o.ToJsonString());
            var donnees = new DonneesDuJeu(racine);
            var photos = new SortedDictionary<long, PhotoDeLInstant>();
            var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus, null, p => { photos[p.Pas] = p; return null!; }) { AvecChaqueAppelDuCoupFrancSonMarqueur = r297 };
            EntreeDuMatch entree = CommandeSituation.Entree(donnees, m, donnees.LireSituation(situation), graine);
            return new PartieDuCoupFranc(entree, JournalDuMatch.Jouer(m, entree).Select(l => l.Ligne).ToList(), photos);
        }
        finally
        {
            try { Directory.Delete(racine, recursive: true); } catch (IOException) { }
        }
    }

    private static PlaceVue[] Roles(PlanVu plan, string role) => plan.Places.Where(p => p.Role == role).ToArray();

    // Les points de marquage se lisent dans le repère de A : (u ; v) = (x + 52,5 ; −y) ; les places du plan sont dans le repère du terrain de la situation (x de 0 à 105, y de −34 à 34) du journal.
    private static (double U, double V) PlaceUV(PlaceVue p) => (p.X + 52.5, -p.Y);

    [Fact(DisplayName = "R297, éteinte : le plan du coup franc à 23 m a un mur (R208) et cinq attaquants en appel (R209) mais aucun marqueur ; allumée : un marqueur par attaquant, pris parmi les défenseurs de champ qui ne sont ni gardien ni dans le mur, le mur est le même")]
    public void R297_UnMarqueurParAttaquant()
    {
        PartieDuCoupFranc sans = JouerLeCoupFranc(false), avec = JouerLeCoupFranc(true);
        PlanVu planSans = sans.Plan!, plan = avec.Plan!;
        Assert.Equal("coup_franc", plan.Sorte);
        PlaceVue[] mur = Roles(plan, PlanDeRemise.RoleMur), appels = Roles(plan, PlanDeRemise.RoleAppel), marqueurs = Roles(plan, PlanDeRemise.RoleMarquage);
        Assert.Equal(3, mur.Length);
        Assert.Equal(5, appels.Length);
        Assert.Empty(Roles(planSans, PlanDeRemise.RoleMarquage));
        Assert.Equal(mur.Select(m => (m.Numero, m.X, m.Y)).ToArray(), Roles(planSans, PlanDeRemise.RoleMur).Select(m => (m.Numero, m.X, m.Y)).ToArray());
        Assert.Equal(Roles(planSans, PlanDeRemise.RoleAppel).Select(m => (m.Numero, m.X, m.Y)).ToArray(), appels.Select(m => (m.Numero, m.X, m.Y)).ToArray());
        Assert.Equal(5, marqueurs.Length);
        Assert.All(marqueurs, m => Assert.Equal("B", m.Equipe));
        Assert.DoesNotContain(marqueurs, m => m.Numero == 1);
        Assert.Empty(marqueurs.Select(m => m.Numero).Intersect(mur.Select(m => m.Numero)));
        Assert.Equal(marqueurs.Length, marqueurs.Select(m => m.Numero).Distinct().Count());
        Assert.Equal(marqueurs.Length, marqueurs.Select(m => m.NumeroMarque).Distinct().Count());
        Assert.All(marqueurs, m => Assert.Contains(appels, a => a.Numero == m.NumeroMarque));
        // Le plan n'a qu'une place par joueur.
        Assert.Equal(plan.Places.Count, plan.Places.Select(p => (p.Equipe, p.Numero)).Distinct().Count());
    }

    [Fact(DisplayName = "R297, le point de marquage est celui de R205 : à 1 m de l'attaquant, sur la droite qui va de lui au centre du but ; et les attaquants sont marqués du plus proche de l'axe du but au plus écarté (|v| croissant)")]
    public void R297_UnMetreCoteButEtLOrdre()
    {
        PartieDuCoupFranc avec = JouerLeCoupFranc(true);
        PlanVu plan = avec.Plan!;
        PlaceVue[] appels = Roles(plan, PlanDeRemise.RoleAppel), marqueurs = Roles(plan, PlanDeRemise.RoleMarquage);
        // Dans le plan, les places sont dans l'ordre où elles ont été ajoutées : le mur, puis les appels, puis les marqueurs, du plus proche de l'axe au plus écarté.
        double[] v = marqueurs.Select(m => Math.Abs(PlaceUV(appels.Single(a => a.Numero == m.NumeroMarque)).V)).ToArray();
        Assert.Equal(v.OrderBy(x => x).ToArray(), v);
        Assert.True(v[0] < 0.01, "le premier attaquant marqué est celui de l'axe (v = 0)");
        // À égalité de |v| (les deux extrémités, ±9,16 m), le plus petit numéro d'abord.
        (double V, int N)[] cles = marqueurs.Select(m => (Math.Round(Math.Abs(PlaceUV(appels.Single(a => a.Numero == m.NumeroMarque)).V), 6), m.NumeroMarque!.Value)).ToArray();
        Assert.Equal(cles.OrderBy(c => c.V).ThenBy(c => c.N).ToArray(), cles);
        Assert.Equal(2, cles.Count(c => c.V > 9.0));
        // Le premier attaquant marqué (l'axe) a le défenseur libre le plus proche de son point ; les défenseurs de mur et le gardien ne comptent pas.
        PhotoDeLInstant photo = avec.Photos.Values.First(ph => ph.PlanDeRemise != null);
        PlaceVue premier = marqueurs[0];
        JoueurVu sonMarqueur = photo.Joueurs.Single(j => j.Equipe == premier.Equipe && j.Numero == premier.Numero);
        double d0 = Math.Sqrt((sonMarqueur.X - premier.X) * (sonMarqueur.X - premier.X) + (sonMarqueur.Y - premier.Y) * (sonMarqueur.Y - premier.Y));
        JoueurVu[] libres = photo.Joueurs.Where(j => j.Equipe == "B" && !j.EstGardien && !Roles(plan, PlanDeRemise.RoleMur).Any(m => m.Numero == j.Numero)).ToArray();
        Assert.True(libres.Length > marqueurs.Length, "il y a plus de défenseurs libres que de marqueurs : le choix compte");
        Assert.All(libres, j => Assert.True(d0 <= Math.Sqrt((j.X - premier.X) * (j.X - premier.X) + (j.Y - premier.Y) * (j.Y - premier.Y)) + 1e-9, $"B{j.Numero} est plus près du premier point que B{premier.Numero}"));
        foreach (PlaceVue m in marqueurs)
        {
            (double au, double av) = PlaceUV(appels.Single(a => a.Numero == m.NumeroMarque));
            (double mu, double mv) = PlaceUV(m);
            Assert.Equal(1.0, Distance((au, av), (mu, mv)), 9);
            // Côté but : le marqueur est plus près du centre du but (105 ; 0) que l'attaquant.
            Assert.True(Distance((mu, mv), (105.0, 0.0)) < Distance((au, av), (105.0, 0.0)));
        }
    }

    [Fact(DisplayName = "R297, au coup franc joué (sans mur ni marqueur, puis avec) : le nombre d'attaquants de la surface sans défenseur de champ à 3 m ou moins baisse ; chaque marqueur est plus près de son homme qu'à la pose (il court dès le ballon mort)")]
    public void R297_LesAttaquantsNeSontPlusSeuls()
    {
        PartieDuCoupFranc sans = JouerLeCoupFranc(false), avec = JouerLeCoupFranc(true);
        int Seuls(PartieDuCoupFranc p)
        {
            Evenement remise = p.Remise!;
            Trame t = p.Au(remise.Pas - 1);
            (double U, double V)[] attaquants = t.JoueursA.Where(j => j.Numero != 1 && j.Numero != 8).Select(j => UV(j.Position)).Where(a => a.U >= 88.5 && Math.Abs(a.V) <= 20.16).ToArray();
            (double U, double V)[] defenseurs = t.JoueursB.Where(j => j.Numero != 1).Select(j => UV(j.Position)).ToArray();
            _sortie.WriteLine($"pas {remise.Pas} : {attaquants.Length} attaquants dans la surface, plus proches défenseurs " + string.Join(" ; ", attaquants.Select(a => defenseurs.Min(d => Distance(a, d)).ToString("F1", Invariant))));
            return attaquants.Count(a => defenseurs.All(d => Distance(a, d) > 3.0));
        }
        int avant = Seuls(sans), apres = Seuls(avec);
        Assert.True(apres < avant, $"attaquants seuls : {avant} sans la règle, {apres} avec");
    }

    [Fact(DisplayName = "R297, plus d'attaquants que de défenseurs libres : avec un mur de trois hommes et quatre défenseurs de champ en tout, le seul défenseur libre marque l'attaquant de l'axe ; aucun autre n'est marqué")]
    public void R297_PlusDAttaquantsQueDeDefenseurs()
    {
        // B garde B1, B2, B4, B5, B6 (le fautif) : trois au mur, un libre (B2).
        PlanVu plan = JouerLeCoupFranc(true, o =>
        {
            JsonArray joueurs = o["joueurs"]!.AsArray();
            foreach (JsonNode? j in joueurs.ToArray())
                if (j!["equipe"]!.GetValue<string>() == "B" && new[] { 3, 7, 8, 9, 10, 11 }.Contains(j["numero"]!.GetValue<int>())) joueurs.Remove(j);
        }).Plan!;
        PlaceVue[] mur = Roles(plan, PlanDeRemise.RoleMur), appels = Roles(plan, PlanDeRemise.RoleAppel), marqueurs = Roles(plan, PlanDeRemise.RoleMarquage);
        Assert.Equal(3, mur.Length);
        Assert.Equal(5, appels.Length);
        Assert.Single(marqueurs);
        Assert.True(Math.Abs(PlaceUV(appels.Single(a => a.Numero == marqueurs[0].NumeroMarque)).V) < 0.01);
    }

    [Theory(DisplayName = "R297, la loi seule : un point à moins de 9,15 m du ballon est reporté sur le cercle de 9,15 m, sur la droite du ballon à ce point ; à 9,15 m ou plus il ne bouge pas ; confondu avec le ballon, il est poussé dans le sens de l'attaque")]
    [InlineData(10.0, 20.0, 13.0, 24.0, 1, 10.0 + 3.0 * 9.15 / 5.0, 20.0 + 4.0 * 9.15 / 5.0)]
    [InlineData(10.0, 20.0, 13.0, 24.0, -1, 10.0 + 3.0 * 9.15 / 5.0, 20.0 + 4.0 * 9.15 / 5.0)]
    [InlineData(0.0, 0.0, -9.0, 0.0, 1, -9.15, 0.0)]
    [InlineData(0.0, 0.0, 0.0, 9.15, 1, 0.0, 9.15)]
    [InlineData(0.0, 0.0, -9.2, 0.0, 1, -9.2, 0.0)]
    [InlineData(5.0, 5.0, 5.0, 5.0, 1, 14.15, 5.0)]
    [InlineData(5.0, 5.0, 5.0, 5.0, -1, -4.15, 5.0)]
    public void R297_HorsDuRondDuBallon(double bx, double by, double x, double y, int sens, double attenduX, double attenduY)
    {
        (double rx, double ry) = DecisionDesJoueurs.HorsDuRondDuBallon(bx, by, x, y, sens);
        Assert.Equal(attenduX, rx, 9);
        Assert.Equal(attenduY, ry, 9);
    }

    [Fact(DisplayName = "R297, les adversaires restent à 9,15 m du ballon avant la frappe : coup franc à (83 ; 6), les défenseurs sont posés près du ballon et R209 relit la ligne adverse à chaque pas (les attaquants reculent avec elle) : du pas 55 au pas de la frappe, aucun des cinq marqueurs n'est à moins de 8 m du ballon (sans le report : 5,7 m) ; et à la frappe aucun n'est à moins de 9 m")]
    public void R297_AuMoinsNeufMetresQuinzeDuBallon()
    {
        PartieDuCoupFranc p = JouerLeCoupFranc(true);
        PlanVu plan = p.Plan!;
        PlaceVue[] marqueurs = Roles(plan, PlanDeRemise.RoleMarquage);
        Assert.Equal(5, Roles(plan, PlanDeRemise.RoleAppel).Length);
        Assert.Equal(5, marqueurs.Length);
        (double U, double V) ballon = UV(p.Remise!.Position!.Value);
        double plusProche = double.PositiveInfinity;
        for (long k = plan.Pas + 54; k < p.Remise!.Pas; k++)
        {
            Trame t = p.Au(k);
            foreach (PlaceVue m in marqueurs) plusProche = Math.Min(plusProche, Distance(UV(t.JoueursB.Single(j => j.Numero == m.Numero).Position), ballon));
        }
        Assert.True(plusProche >= 8.0, $"un marqueur est venu à {plusProche} m du ballon avant la frappe");
        Trame frappe = p.Au(p.Remise!.Pas - 1);
        foreach (PlaceVue m in marqueurs)
            Assert.True(Distance(UV(frappe.JoueursB.Single(j => j.Numero == m.Numero).Position), ballon) >= 9.0, $"le marqueur B{m.Numero} est trop près du ballon à la frappe");
    }

    [Fact(DisplayName = "R297, après la frappe le marqueur suit son homme jusqu'au premier contact, et ne fuit plus le ballon : dans les 3 s qui suivent la frappe, un marqueur arrive à 1 m du ballon ou moins (il le prend à l'attaquant qui reçoit)")]
    public void R297_ApresLaFrappeLeMarqueurVaAuBallon()
    {
        PartieDuCoupFranc p = JouerLeCoupFranc(true);
        PlaceVue[] marqueurs = Roles(p.Plan!, PlanDeRemise.RoleMarquage);
        double plusProche = double.PositiveInfinity;
        for (long k = p.Remise!.Pas; k < p.Remise!.Pas + 30; k++)
        {
            Trame t = p.Au(k);
            (double U, double V) ballon = UV(t.Ballon.Position);
            foreach (PlaceVue m in marqueurs) plusProche = Math.Min(plusProche, Distance(UV(t.JoueursB.Single(j => j.Numero == m.Numero).Position), ballon));
        }
        Assert.True(plusProche <= 1.0, $"le marqueur le plus proche du ballon est à {plusProche} m");
    }

    [Fact(DisplayName = "R297, sans R209 il n'y a pas d'attaquants en appel donc pas de marqueurs, règle allumée : le plan n'a que le mur ; un coup franc de hors-jeu (pas de mur) a ses marqueurs")]
    public void R297_SansAppelsPasDeMarqueursEtSansMurTous()
    {
        PlanVu sansAppels = JouerLeCoupFranc(true, o =>
        {
            JsonArray r = o["regles_allumees"]!.AsArray();
            foreach (JsonNode? n in r.ToArray()) if ((string)n! == "coup_franc_dans_la_surface") r.Remove(n);
        }).Plan!;
        Assert.Empty(Roles(sansAppels, PlanDeRemise.RoleMarquage));
        Assert.Empty(Roles(sansAppels, PlanDeRemise.RoleAppel));
        Assert.NotEmpty(Roles(sansAppels, PlanDeRemise.RoleMur));
        PlanVu horsJeu = JouerLeCoupFranc(true, situation: "s159-hors-jeu", aLaPlace: false).Plan!;
        Assert.Empty(Roles(horsJeu, PlanDeRemise.RoleMur));
        Assert.True(Roles(horsJeu, PlanDeRemise.RoleMarquage).Length >= 3);
    }

    [Fact(DisplayName = "R297, un coup franc à plus de 45 m (scène « loin ») n'a ni appels ni marqueurs : le plan est vide ; avec la règle allumée ou non")]
    public void R297_TropLoinRienNeChange()
    {
        PartieDuCoupFranc sans = JouerLeCoupFranc(false, o => SetBall(o, 55.0, 6.0), aLaPlace: false), avec = JouerLeCoupFranc(true, o => SetBall(o, 55.0, 6.0), aLaPlace: false);
        Assert.Null(avec.Plan);
        Assert.Equal(sans.Empreinte, avec.Empreinte);
    }

    [Fact(DisplayName = "R297, le corner n'est pas touché (ses marqueurs sont ceux de R205) : la scène S156, règle allumée ou éteinte : même plan de corner, même empreinte")]
    public void R297_LeCornerNEstPasTouche()
    {
        PartieDuCoupFranc sans = JouerLeCoupFranc(false, situation: "s156", aLaPlace: false), avec = JouerLeCoupFranc(true, situation: "s156", aLaPlace: false);
        Assert.Equal("corner", avec.Plan!.Sorte);
        Assert.NotEmpty(Roles(avec.Plan, PlanDeRemise.RoleMarquage));
        Assert.Equal(sans.Plan!.Places.Select(q => (q.Equipe, q.Numero, q.Role, q.X, q.Y)).ToArray(), avec.Plan.Places.Select(q => (q.Equipe, q.Numero, q.Role, q.X, q.Y)).ToArray());
        Assert.Equal(sans.Empreinte, avec.Empreinte);
    }

    private static void SetBall(JsonObject o, double u, double v)
    {
        foreach (JsonNode? j in o["joueurs"]!.AsArray())
        {
            string eq = j!["equipe"]!.GetValue<string>();
            int n = j["numero"]!.GetValue<int>();
            if (eq == "A" && n == 8) j["position"] = new JsonArray(u, v);
            if (eq == "B" && n == 6) j["position"] = new JsonArray(u + 1.0, v);
        }
    }

    // ================================================================== les interrupteurs

    [Fact(DisplayName = "Lot 63, interrupteurs, matchs : la graine 42 éteinte garde l'empreinte d'avant le lot (6adb.4c65.52ef), la 18 aussi (6902.564c.223a) ; avec K15 la graine 1 garde 85f2.4d41.9574 ; K15 + R296 seule donne 96ec.225b.8a35, K15 + R297 seule et les deux 0f9c.3932.c731")]
    public void InterrupteurMatchs()
    {
        string Match(long graine, bool r296, bool r297, string[]? lots = null)
        {
            PreparationDuMatch preparation = PreparationDuMatch.Preparer(Depot.Racine, null, null);
            var moteur = (MoteurAgents)preparation.Moteur;
            if (lots != null) Interrupteurs.Appliquer(moteur, lots);
            moteur.AvecLeGardienVaSurLeBallonQuiEntre = r296;
            moteur.AvecChaqueAppelDuCoupFrancSonMarqueur = r297;
            return ((Fin)JournalDuMatch.Jouer(moteur, preparation.Entree(graine, true)).Select(l => l.Ligne).Last()).Empreinte;
        }
        string[] k15 = File.ReadAllText(Path.Combine(Depot.Racine, "..", "qualite", "balayage", "2026-12-23", "candidate-ensemble-3.txt")).Trim().Split(',')
            .Concat(new[] { "r290-l-attente-en-course-ne-s-arrete-pas", "r291-le-porteur-libre-court-a-sa-vitesse-avec-ballon" }).ToArray();
        Assert.Equal("6adb.4c65.52ef", Match(42, false, false));
        Assert.Equal("6902.564c.223a", Match(18, false, false));
        Assert.Equal("85f2.4d41.9574", Match(1, false, false, k15));
        Assert.Equal("96ec.225b.8a35", Match(1, true, false, k15));
        Assert.Equal("0f9c.3932.c731", Match(1, false, true, k15));
        Assert.Equal("0f9c.3932.c731", Match(1, true, true, k15));
    }

    [Fact(DisplayName = "Lot 63, les clés « r296-le-gardien-va-sur-le-ballon-qui-entre-dans-son-but » et « r297-chaque-attaquant-du-coup-franc-a-son-marqueur » allument chacune son interrupteur seul ; le plan « lot-63 » existe (4 configurations de 55, 56, 56 et 57 lots, K15 d'abord) ; aucune valeur nouvelle dans le fichier de réglages (403)")]
    public void Cles_Plan()
    {
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Assert.False(m.AvecLeGardienVaSurLeBallonQuiEntre);
        Assert.False(m.AvecChaqueAppelDuCoupFrancSonMarqueur);
        Interrupteurs.Appliquer(m, new[] { "r296-le-gardien-va-sur-le-ballon-qui-entre-dans-son-but" });
        Assert.True(m.AvecLeGardienVaSurLeBallonQuiEntre);
        Assert.False(m.AvecChaqueAppelDuCoupFrancSonMarqueur);
        var n = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Interrupteurs.Appliquer(n, new[] { "r297-chaque-attaquant-du-coup-franc-a-son-marqueur" });
        Assert.False(n.AvecLeGardienVaSurLeBallonQuiEntre);
        Assert.True(n.AvecChaqueAppelDuCoupFrancSonMarqueur);
        Assert.Contains("lot-63", Plans.Noms);
        var configurations = Plans.Construire("lot-63", Arguments.Lire("balayage", Array.Empty<string>(), new[] { "--lots" }, Array.Empty<string>()), PreparationDuMatch.Preparer(Depot.Racine, "agents", "base"));
        Assert.Equal(new[] { 55, 56, 56, 57 }, configurations.Select(c => c.Lots.Count).ToArray());
        Assert.Equal("r296-le-gardien-va-sur-le-ballon-qui-entre-dans-son-but", configurations[1].Lots[^1]);
        Assert.Equal("r297-chaque-attaquant-du-coup-franc-a-son-marqueur", configurations[2].Lots[^1]);
        Assert.Equal(new[] { "r296-le-gardien-va-sur-le-ballon-qui-entre-dans-son-but", "r297-chaque-attaquant-du-coup-franc-a-son-marqueur" }, configurations[3].Lots.Skip(55).ToArray());
        Assert.Equal(new InterrupteursDuLot63(false, false), InterrupteursDuLot63.Eteints);
        Assert.False(InterrupteursDuLot63.Eteints.UneRegleAllumee);
        Assert.True(new InterrupteursDuLot63(true, false).UneRegleAllumee);
        Assert.True(new InterrupteursDuLot63(false, true).UneRegleAllumee);
        Assert.Equal(403, NomsDesReglages.Tous.Count);
    }
}
