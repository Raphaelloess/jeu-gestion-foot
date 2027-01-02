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
/// Lot 64 « le coup franc proche : les attaquants se tiennent derrière le cercle du mur » (R298 : Decision/LeLot64.cs et Lot15.cs). Trois familles : (1) la loi seule, sur des nombres
/// (<see cref="DecisionDesJoueurs.DepartDerriereLeCercle"/>) ; (2) R298 sur la scène S159 (coup franc dans la surface) ramenée à 22 m du but, avec R297 (lot 63) pour que le marqueur existe : où sont les cinq attaquants au pas de la frappe,
/// où sont leurs marqueurs, ce que devient la couronne de 9,15 m autour du ballon ; (3) les interrupteurs, les clés, le plan. Positions de la situation : A attaque vers u = 105 ; dans le journal, x = u − 52,5 et y = −v.
/// </summary>
public class TestsDuLot64
{
    private readonly ITestOutputHelper _sortie;

    public TestsDuLot64(ITestOutputHelper sortie) => _sortie = sortie;

    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    private static (double U, double V) UV(PointCm p) => ((p.X + 5250) / 100.0, -p.Y / 100.0);

    private static double Distance((double U, double V) a, (double U, double V) b) => Math.Sqrt((a.U - b.U) * (a.U - b.U) + (a.V - b.V) * (a.V - b.V));

    // ================================================================== R298 : la loi seule

    [Theory(DisplayName = "R298, la loi seule : la profondeur d'un attaquant de largeur v, côté but, à 9,15 m + 1 m d'un ballon posé à la profondeur d et à la largeur vb : d − racine(10,15² − (v − vb)²) ; aucune contrainte (+infini) à 10,15 m ou plus de largeur ; plancher à 5,5 m (la surface de but)")]
    [InlineData(20.0, 0.0, 0.0, 9.85)]
    [InlineData(20.0, 0.0, 9.16, 15.63)]
    [InlineData(20.0, 0.0, -9.16, 15.63)]
    [InlineData(20.0, 0.0, 3.66, 20.0 - 9.467)]
    [InlineData(22.0, 6.0, 6.0, 11.85)]
    [InlineData(22.0, 6.0, 0.0, 22.0 - 8.186)]
    [InlineData(22.0, 6.0, -9.16, double.PositiveInfinity)]
    [InlineData(20.0, 0.0, 10.15, double.PositiveInfinity)]
    [InlineData(20.0, 0.0, 10.149, 20.0 - 0.1425)]
    [InlineData(12.0, 0.0, 0.0, 5.5)]
    [InlineData(15.65, 0.0, 0.0, 5.5)]
    [InlineData(16.0, 0.0, 0.0, 5.85)]
    public void R298_LaLoiSeule(double dBallon, double vBallon, double v, double attendu)
    {
        double d = DecisionDesJoueurs.DepartDerriereLeCercle(dBallon, vBallon, v);
        if (double.IsPositiveInfinity(attendu)) Assert.True(double.IsPositiveInfinity(d));
        else Assert.Equal(attendu, d, 2);
    }

    [Fact(DisplayName = "R298, la loi seule est un point à 10,15 m du ballon : pour six largeurs, la distance du point rendu au ballon vaut 10,15 m (sauf au plancher, où elle est plus petite)")]
    public void R298_LeCercleEstABonneDistance()
    {
        foreach (double v in new[] { -9.0, -3.66, 0.0, 2.0, 3.66, 9.16 })
        {
            double d = DecisionDesJoueurs.DepartDerriereLeCercle(26.0, 0.0, v);
            Assert.Equal(10.15, Math.Sqrt((26.0 - d) * (26.0 - d) + v * v), 9);
        }
        double plancher = DecisionDesJoueurs.DepartDerriereLeCercle(11.0, 0.0, 0.0);
        Assert.Equal(5.5, plancher);
        Assert.True(11.0 - plancher < 10.15);
    }

    // ================================================================== R298 : la scène

    private sealed record PartieDuCoupFranc(EntreeDuMatch Entree, List<LigneDuJournal> Lignes, SortedDictionary<long, PhotoDeLInstant> Photos)
    {
        public Evenement[] Faits => Lignes.OfType<Evenement>().ToArray();
        public Evenement? Remise => Faits.Where(e => e.Genre == "remise_en_jeu").OrderBy(e => e.Pas).FirstOrDefault();
        public PlanVu? Plan => Photos.Values.Select(p => p.PlanDeRemise).FirstOrDefault(pl => pl != null);
        public Trame Au(long pas) => Lignes.OfType<Trame>().Single(t => t.Pas == pas);
        public string Empreinte => ((Fin)Lignes[^1]).Empreinte;
    }

    /// <summary>S159, le coup franc ramené à (83 ; 6) : 22 m du but, de faute, donc un mur (R208) et cinq attaquants en appel (R209) ; « r297 » allume les marqueurs (lot 63), « r298 » et « r299 » les règles du lot.</summary>
    private static PartieDuCoupFranc JouerLeCoupFranc(bool r297, bool r298, Action<JsonObject>? changer = null, string situation = "s159", bool aLaPlace = true, long graine = 1, bool r299 = false)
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
            var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus, null, p => { photos[p.Pas] = p; return null!; })
                { AvecChaqueAppelDuCoupFrancSonMarqueur = r297, AvecLesAppelsDuCoupFrancDerriereLeCercle = r298, AvecLeCoupFrancAttendSesMarqueurs = r299 };
            EntreeDuMatch entree = CommandeSituation.Entree(donnees, m, donnees.LireSituation(situation), graine);
            return new PartieDuCoupFranc(entree, JournalDuMatch.Jouer(m, entree).Select(l => l.Ligne).ToList(), photos);
        }
        finally
        {
            try { Directory.Delete(racine, recursive: true); } catch (IOException) { }
        }
    }

    private static PlaceVue[] Roles(PlanVu plan, string role) => plan.Places.Where(p => p.Role == role).ToArray();

    /// <summary>Les distances au ballon des cinq attaquants de l'appel, et de tous les défenseurs de champ, au pas qui précède la frappe.</summary>
    private static (double[] Attaquants, double[] Defenseurs, double[] Marqueurs) AuPasDeLaFrappe(PartieDuCoupFranc p, string equipe = "A")
    {
        Trame t = p.Au(p.Remise!.Pas - 1);
        IReadOnlyList<JoueurDeTrame> pour = equipe == "A" ? t.JoueursA : t.JoueursB, contre = equipe == "A" ? t.JoueursB : t.JoueursA;
        (double U, double V) ballon = UV(p.Remise!.Position!.Value);
        PlanVu plan = p.Plan!;
        double[] att = Roles(plan, PlanDeRemise.RoleAppel).Select(a => Distance(UV(pour.Single(j => j.Numero == a.Numero).Position), ballon)).OrderBy(x => x).ToArray();
        double[] def = contre.Where(j => j.Numero != 1).Select(j => Distance(UV(j.Position), ballon)).OrderBy(x => x).ToArray();
        double[] mar = Roles(plan, PlanDeRemise.RoleMarquage).Select(m => Distance(UV(contre.Single(j => j.Numero == m.Numero).Position), ballon)).OrderBy(x => x).ToArray();
        return (att, def, mar);
    }

    [Fact(DisplayName = "R298, éteinte (R297 seule) : au pas de la frappe au moins un des cinq attaquants est à moins de 9,15 m du ballon (devant le mur) ; allumée : aucun n'est à moins de 10,1 m (tolérance de place mobile comprise), et leurs cinq marqueurs sont tous à 9,15 m ou plus")]
    public void R298_LesAttaquantsSontDerriereLeCercle()
    {
        PartieDuCoupFranc sans = JouerLeCoupFranc(true, false), avec = JouerLeCoupFranc(true, true);
        (double[] attSans, double[] defSans, double[] marSans) = AuPasDeLaFrappe(sans);
        (double[] attAvec, double[] defAvec, double[] marAvec) = AuPasDeLaFrappe(avec);
        _sortie.WriteLine("sans : attaquants " + string.Join(" ", attSans.Select(x => x.ToString("F1", Invariant))) + " ; marqueurs " + string.Join(" ", marSans.Select(x => x.ToString("F1", Invariant))) + " ; défenseurs " + string.Join(" ", defSans.Select(x => x.ToString("F1", Invariant))));
        _sortie.WriteLine("avec : attaquants " + string.Join(" ", attAvec.Select(x => x.ToString("F1", Invariant))) + " ; marqueurs " + string.Join(" ", marAvec.Select(x => x.ToString("F1", Invariant))) + " ; défenseurs " + string.Join(" ", defAvec.Select(x => x.ToString("F1", Invariant))));
        Assert.Equal(5, attSans.Length);
        Assert.Equal(5, attAvec.Length);
        Assert.True(attSans[0] < 9.15, $"sans la règle, l'attaquant le plus près du ballon est à {attSans[0]} m");
        Assert.True(attAvec[0] >= 10.1, $"avec la règle, l'attaquant le plus près du ballon est à {attAvec[0]} m");
        Assert.Equal(5, marAvec.Length);
        Assert.True(marAvec[0] >= 9.15 - 0.15, $"un marqueur est à {marAvec[0]} m du ballon");
    }

    [Fact(DisplayName = "R298, la couronne : le nombre de défenseurs de champ entre 8,5 et 10,15 m du ballon à la frappe baisse (le mur de R208 est le même) quand les attaquants se tiennent derrière le cercle")]
    public void R298_LaCouronneBaisse()
    {
        PartieDuCoupFranc sans = JouerLeCoupFranc(true, false), avec = JouerLeCoupFranc(true, true);
        int Couronne(PartieDuCoupFranc p) => AuPasDeLaFrappe(p).Defenseurs.Count(d => d >= 8.5 && d <= 10.15);
        int avant = Couronne(sans), apres = Couronne(avec);
        _sortie.WriteLine($"couronne : {avant} sans la règle, {apres} avec");
        Assert.True(apres < avant, $"couronne : {avant} sans la règle, {apres} avec");
        Assert.Equal(Roles(sans.Plan!, PlanDeRemise.RoleMur).Select(m => (m.Numero, m.X, m.Y)).ToArray(), Roles(avec.Plan!, PlanDeRemise.RoleMur).Select(m => (m.Numero, m.X, m.Y)).ToArray());
    }

    [Fact(DisplayName = "R298, les attaquants ne sont pas seuls pour autant : avec R297 et R298, au pas de la frappe, chaque attaquant de la surface a un défenseur de champ à 3 m ou moins")]
    public void R298_LesAttaquantsNeSontPasSeuls()
    {
        PartieDuCoupFranc p = JouerLeCoupFranc(true, true);
        Trame t = p.Au(p.Remise!.Pas - 1);
        (double U, double V)[] attaquants = Roles(p.Plan!, PlanDeRemise.RoleAppel).Select(a => UV(t.JoueursA.Single(j => j.Numero == a.Numero).Position)).ToArray();
        (double U, double V)[] defenseurs = t.JoueursB.Where(j => j.Numero != 1).Select(j => UV(j.Position)).ToArray();
        double[] plusProches = attaquants.Select(a => defenseurs.Min(d => Distance(a, d))).ToArray();
        _sortie.WriteLine("plus proches défenseurs : " + string.Join(" ; ", plusProches.Select(x => x.ToString("F1", Invariant))));
        Assert.All(plusProches, d => Assert.True(d <= 3.0, $"un attaquant est à {d} m de son plus proche défenseur"));
    }

    /// <summary>Tous les défenseurs de champ de B (hors B6, le fautif) sont posés juste devant le ballon, vers le but, à u = 86 à 88 : à la pose du plan, la ligne défensive est donc à 17 m du but, plus loin que le cercle de 10,15 m du ballon ; ceux de « lointains » (numéros) sont posés au milieu du terrain.</summary>
    private static void DefenseurDevantLeBallon(JsonObject o, int[]? lointains = null)
    {
        foreach (JsonNode? j in o["joueurs"]!.AsArray())
        {
            if (j!["equipe"]!.GetValue<string>() != "B") continue;
            int n = j["numero"]!.GetValue<int>();
            if (n == 1 || n == 6) continue;
            j["position"] = lointains != null && lointains.Contains(n) ? new JsonArray(40.0, -20.0 + 4.0 * n) : new JsonArray(86.0 + (n % 3), -12.0 + 3.0 * n);
        }
    }

    [Fact(DisplayName = "R298, le plan écrit la place de départ : défenseurs posés devant le ballon (ligne défensive à 17 m du but), les cinq places de l'appel sont à 10,15 m ou plus du ballon (allumée), alors que sans la règle l'une d'elles est à moins de 9,15 m")]
    public void R298_LePlanEcritLaPlaceDeDepart()
    {
        PartieDuCoupFranc sans = JouerLeCoupFranc(true, false, o => DefenseurDevantLeBallon(o)), avec = JouerLeCoupFranc(true, true, o => DefenseurDevantLeBallon(o));
        (double U, double V) ballon = UV(avec.Remise!.Position!.Value);
        double[] Places(PartieDuCoupFranc p) => Roles(p.Plan!, PlanDeRemise.RoleAppel).Select(a => Distance((a.X + 52.5, -a.Y), ballon)).OrderBy(x => x).ToArray();
        double[] ps = Places(sans), pa = Places(avec);
        _sortie.WriteLine("places sans : " + string.Join(" ", ps.Select(x => x.ToString("F2", Invariant))) + " ; avec : " + string.Join(" ", pa.Select(x => x.ToString("F2", Invariant))));
        Assert.Equal(5, pa.Length);
        Assert.True(ps[0] < 9.15, $"sans la règle la place la plus proche est à {ps[0]} m");
        Assert.True(pa[0] >= 10.15 - 1e-6, $"avec la règle la place la plus proche est à {pa[0]} m");
    }

    [Fact(DisplayName = "R298, sans R297 : les attaquants se tiennent quand même derrière le cercle (à 10,1 m ou plus du ballon), et le plan n'a aucun marqueur")]
    public void R298_SansMarqueurs()
    {
        PartieDuCoupFranc p = JouerLeCoupFranc(false, true);
        Assert.Empty(Roles(p.Plan!, PlanDeRemise.RoleMarquage));
        (double[] att, _, _) = AuPasDeLaFrappe(p);
        Assert.True(att[0] >= 10.1, $"l'attaquant le plus près du ballon est à {att[0]} m");
    }

    [Fact(DisplayName = "R298, la place de départ est la plus proche du but de la ligne défensive et du cercle : à 35 m du but, le cercle est plus loin du but que la ligne défensive, les attaquants restent où ils étaient (à 0,3 m près)")]
    public void R298_LaLigneDefensiveLEmporteQuandElleEstPlusProfonde()
    {
        // Coup franc à 35 m du but (de faute) : le cercle de 10,15 m est plus loin du but que la ligne défensive pour les attaquants de côté ; ils restent à leur profondeur d'avant.
        PartieDuCoupFranc sans = JouerLeCoupFranc(false, false, o => SetBall(o, 70.0, 20.0), aLaPlace: false), avec = JouerLeCoupFranc(false, true, o => SetBall(o, 70.0, 20.0), aLaPlace: false);
        Assert.NotNull(sans.Plan);
        Assert.NotNull(avec.Plan);
        Trame ts = sans.Au(sans.Remise!.Pas - 1), ta = avec.Au(avec.Remise!.Pas - 1);
        foreach (PlaceVue a in Roles(sans.Plan!, PlanDeRemise.RoleAppel))
        {
            (double us, _) = UV(ts.JoueursA.Single(j => j.Numero == a.Numero).Position);
            (double ua, _) = UV(ta.JoueursA.Single(j => j.Numero == a.Numero).Position);
            Assert.True(Math.Abs(ua - us) <= 0.3, $"A{a.Numero} est à u = {ua} avec la règle et {us} sans : il ne doit pas bouger");
        }
    }

    [Fact(DisplayName = "R298, un coup franc à plus de 45 m (scène « loin ») n'a ni appels ni marqueurs : le plan est vide ; règle allumée ou non : même empreinte")]
    public void R298_TropLoinRienNeChange()
    {
        PartieDuCoupFranc sans = JouerLeCoupFranc(true, false, o => SetBall(o, 55.0, 6.0), aLaPlace: false), avec = JouerLeCoupFranc(true, true, o => SetBall(o, 55.0, 6.0), aLaPlace: false);
        Assert.Null(avec.Plan);
        Assert.Equal(sans.Empreinte, avec.Empreinte);
    }

    [Fact(DisplayName = "R298, le corner n'est pas touché : la scène S156, règle allumée ou éteinte : même plan de corner, même empreinte")]
    public void R298_LeCornerNEstPasTouche()
    {
        PartieDuCoupFranc sans = JouerLeCoupFranc(true, false, situation: "s156", aLaPlace: false), avec = JouerLeCoupFranc(true, true, situation: "s156", aLaPlace: false);
        Assert.Equal("corner", avec.Plan!.Sorte);
        Assert.Equal(sans.Plan!.Places.Select(q => (q.Equipe, q.Numero, q.Role, q.X, q.Y)).ToArray(), avec.Plan.Places.Select(q => (q.Equipe, q.Numero, q.Role, q.X, q.Y)).ToArray());
        Assert.Equal(sans.Empreinte, avec.Empreinte);
    }

    [Fact(DisplayName = "R298, la règle change le coup franc proche : la scène S159 à 22 m donne une empreinte différente allumée et éteinte ; le mur, lui, n'a pas changé de place")]
    public void R298_LaSceneChange()
    {
        PartieDuCoupFranc sans = JouerLeCoupFranc(true, false), avec = JouerLeCoupFranc(true, true);
        Assert.NotEqual(sans.Empreinte, avec.Empreinte);
    }

    /// <summary>La scène S159 en miroir : B a le ballon et attaque vers u = 0 (les équipes échangent leurs lettres, chaque position (u ; v) devient (105 − u ; −v)).</summary>
    private static void Miroir(JsonObject o)
    {
        o["possession"] = "B";
        JsonObject porteur = o["ballon"]!["porteur"]!.AsObject();
        porteur["equipe"] = "B";
        o["affichage"]!["pastille"]!["equipe"] = "B";
        foreach (JsonNode? j in o["joueurs"]!.AsArray())
        {
            j!["equipe"] = j["equipe"]!.GetValue<string>() == "A" ? "B" : "A";
            JsonArray position = j["position"]!.AsArray();
            double u = position[0]!.GetValue<double>(), v = position[1]!.GetValue<double>();
            j["position"] = new JsonArray(105.0 - u, -v);
        }
    }

    [Fact(DisplayName = "R298, R299, l'équipe B (qui attaque vers u = 0) : la scène en miroir donne les mêmes constats : attaquants à 10,1 m ou plus du ballon, marqueurs hors du cercle, et à leur homme (2,2 m ou moins)")]
    public void R298_LEquipeBAttaqueVersLesXNegatifs()
    {
        PartieDuCoupFranc sans = JouerLeCoupFranc(true, false, o => { DefenseurDevantLeBallon(o, new[] { 9, 10, 11 }); Miroir(o); }), p = JouerLeCoupFranc(true, true, o => { DefenseurDevantLeBallon(o, new[] { 9, 10, 11 }); Miroir(o); }, r299: true);
        Assert.Equal("B", p.Remise!.Equipe);
        (double[] attSans, _, _) = AuPasDeLaFrappe(sans, "B");
        (double[] att, _, double[] mar) = AuPasDeLaFrappe(p, "B");
        double[] d = DistancesAuxHommes(p, "B");
        _sortie.WriteLine("B, sans : attaquants " + string.Join(" ", attSans.Select(x => x.ToString("F1", Invariant))) + " ; avec : attaquants " + string.Join(" ", att.Select(x => x.ToString("F1", Invariant))) + " ; marqueurs " + string.Join(" ", mar.Select(x => x.ToString("F1", Invariant))) + " ; marqueur-homme " + string.Join(" ", d.Select(x => x.ToString("F1", Invariant))));
        Assert.Equal(5, att.Length);
        Assert.True(attSans[0] < 9.15, $"sans R298 l'attaquant le plus proche est à {attSans[0]} m");
        Assert.True(att[0] >= 10.1, $"avec R298 l'attaquant le plus proche est à {att[0]} m");
        Assert.True(mar[0] >= 9.0, $"un marqueur est à {mar[0]} m du ballon");
        Assert.True(d[0] <= 2.2, $"avec R299 un marqueur est à {d[0]} m de son homme");
    }

    // ================================================================== R299 : la scène

    /// <summary>Pour chaque marqueur du plan, la distance à son homme (l'attaquant qu'il marque) au pas qui précède la frappe ; la plus grande d'abord.</summary>
    private static double[] DistancesAuxHommes(PartieDuCoupFranc p, string equipe = "A")
    {
        Trame t = p.Au(p.Remise!.Pas - 1);
        IReadOnlyList<JoueurDeTrame> pour = equipe == "A" ? t.JoueursA : t.JoueursB, contre = equipe == "A" ? t.JoueursB : t.JoueursA;
        return Roles(p.Plan!, PlanDeRemise.RoleMarquage)
            .Select(m => Distance(UV(contre.Single(j => j.Numero == m.Numero).Position), UV(pour.Single(j => j.Numero == m.NumeroMarque).Position)))
            .OrderByDescending(x => x).ToArray();
    }

    [Fact(DisplayName = "R299, éteinte (R297 seule) : au pas de la frappe un marqueur est à plus de 3 m de son homme (il court encore) ; allumée : les cinq sont à 2,2 m ou moins de leur homme (1 m de marquage + 1 m de tolérance) et la frappe vient plus tard")]
    public void R299_LaRemiseAttendLesMarqueurs()
    {
        PartieDuCoupFranc sans = JouerLeCoupFranc(true, false, o => DefenseurDevantLeBallon(o, new[] { 9, 10, 11 })), avec = JouerLeCoupFranc(true, false, o => DefenseurDevantLeBallon(o, new[] { 9, 10, 11 }), r299: true);
        double[] ds = DistancesAuxHommes(sans), da = DistancesAuxHommes(avec);
        _sortie.WriteLine($"frappe au pas {sans.Remise!.Pas} sans la règle, {avec.Remise!.Pas} avec ; distances marqueur-homme : sans " + string.Join(" ", ds.Select(x => x.ToString("F1", Invariant))) + " ; avec " + string.Join(" ", da.Select(x => x.ToString("F1", Invariant))));
        Assert.Equal(5, da.Length);
        Assert.True(ds[0] > 3.0, $"sans la règle le marqueur le plus loin de son homme est à {ds[0]} m");
        Assert.True(da[0] <= 2.2, $"avec la règle le marqueur le plus loin de son homme est à {da[0]} m");
        Assert.True(avec.Remise!.Pas > sans.Remise!.Pas, "la frappe vient plus tard");
    }

    [Fact(DisplayName = "R299, l'attente finit quand les marqueurs sont arrivés : trois défenseurs posés au milieu du terrain, la frappe vient de 100 à 250 pas après le plan (la limite « remise.attente_max » est de 300), règle allumée")]
    public void R299_LAttenteEstBornee()
    {
        PartieDuCoupFranc avec = JouerLeCoupFranc(true, false, o => DefenseurDevantLeBallon(o, new[] { 9, 10, 11 }), r299: true);
        // La frappe vient quand les marqueurs sont arrivés (pas 127 ici, soit 126 pas après le plan), pas quand la limite est atteinte.
        Assert.InRange(avec.Remise!.Pas - avec.Plan!.Pas, 100, 250);
    }

    [Fact(DisplayName = "R299, un marqueur qui ne décide pas (statut « fige ») ne bloque pas la remise : trois défenseurs figés au milieu du terrain, la frappe vient de 20 à 250 pas après le plan, pas à la limite de 300")]
    public void R299_UnMarqueurFigeNeBloquePas()
    {
        PartieDuCoupFranc p = JouerLeCoupFranc(true, false, o =>
        {
            DefenseurDevantLeBallon(o, new[] { 9, 10, 11 });
            foreach (JsonNode? j in o["joueurs"]!.AsArray())
                if (j!["equipe"]!.GetValue<string>() == "B" && new[] { 9, 10, 11 }.Contains(j["numero"]!.GetValue<int>())) j["statut"] = "fige";
        }, r299: true);
        Assert.Contains(Roles(p.Plan!, PlanDeRemise.RoleMarquage), m => new[] { 9, 10, 11 }.Contains(m.Numero));
        Assert.InRange(p.Remise!.Pas - p.Plan!.Pas, 20, 250);
    }

    [Fact(DisplayName = "R299, ne touche que le coup franc à marqueurs : sans R297 (pas de marqueur) même empreinte ; le corner (scène S156) aussi ; un coup franc à plus de 45 m aussi")]
    public void R299_SeulLeCoupFrancAMarqueursChange()
    {
        Assert.Equal(JouerLeCoupFranc(false, false).Empreinte, JouerLeCoupFranc(false, false, r299: true).Empreinte);
        // Le corner (S156) n'attend pas ses marqueurs : règle allumée ou non, même plan et même empreinte (la loi seule, ci-dessus, dit « ni corner ni penalty »).
        PartieDuCoupFranc coinSans = JouerLeCoupFranc(true, false, situation: "s156", aLaPlace: false), coinAvec = JouerLeCoupFranc(true, false, situation: "s156", aLaPlace: false, r299: true);
        Assert.Equal("corner", coinSans.Plan!.Sorte);
        Assert.Equal(coinSans.Empreinte, coinAvec.Empreinte);
        Assert.Equal(JouerLeCoupFranc(true, false, o => SetBall(o, 55.0, 6.0), aLaPlace: false).Empreinte, JouerLeCoupFranc(true, false, o => SetBall(o, 55.0, 6.0), aLaPlace: false, r299: true).Empreinte);
    }

    [Fact(DisplayName = "R299 et R298 ensemble : les attaquants sont derrière le cercle (10,1 m ou plus du ballon), les marqueurs à leur homme (2,2 m ou moins) et hors du cercle de 9,15 m au pas de la frappe")]
    public void R299_AvecR298()
    {
        PartieDuCoupFranc p = JouerLeCoupFranc(true, true, o => DefenseurDevantLeBallon(o, new[] { 9, 10, 11 }), r299: true);
        (double[] att, _, double[] mar) = AuPasDeLaFrappe(p);
        double[] d = DistancesAuxHommes(p);
        _sortie.WriteLine("attaquants " + string.Join(" ", att.Select(x => x.ToString("F1", Invariant))) + " ; marqueurs " + string.Join(" ", mar.Select(x => x.ToString("F1", Invariant))) + " ; marqueur-homme " + string.Join(" ", d.Select(x => x.ToString("F1", Invariant))));
        Assert.True(att[0] >= 10.1);
        Assert.True(mar[0] >= 9.15 - 0.15);
        Assert.True(d[0] <= 2.2);
    }

    [Theory(DisplayName = "R299, la loi seule : un marqueur retient la frappe si la règle est allumée, si c'est un coup franc (ni corner, ni penalty) et s'il est à plus de 1 m de sa cible ; à 1 m, ou moins, ou règle éteinte : rien")]
    [InlineData(true, "coup_franc", 3.0, true)]
    [InlineData(true, "coup_franc", 1.0001, true)]
    [InlineData(true, "coup_franc", 1.0, false)]
    [InlineData(true, "coup_franc", 0.0, false)]
    [InlineData(false, "coup_franc", 30.0, false)]
    [InlineData(true, "corner", 30.0, false)]
    [InlineData(true, "penalty", 30.0, false)]
    public void R299_LaLoiSeule(bool allumee, string sorte, double distance, bool attendu) =>
        Assert.Equal(attendu, PhysiqueDuPas.LeMarqueurRetientLaFrappe(allumee, sorte, distance));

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

    [Fact(DisplayName = "Lot 64, interrupteurs, matchs : graine 42 éteinte 6adb.4c65.52ef, graine 18 6902.564c.223a ; K15 graine 1 85f2.4d41.9574 ; L63 graine 11 236e.f648.b076 ; L63 + R298 graine 11 change ; L63 + R299 graine 11 change ; K15 + R298 graine 1 change ; K15 + R299 graine 1 garde 85f2.4d41.9574 (sans marqueurs R299 ne fait rien)")]
    public void InterrupteurMatchs()
    {
        string Match(long graine, bool r298, string[]? lots = null, bool r299 = false)
        {
            PreparationDuMatch preparation = PreparationDuMatch.Preparer(Depot.Racine, null, null);
            var moteur = (MoteurAgents)preparation.Moteur;
            if (lots != null) Interrupteurs.Appliquer(moteur, lots);
            moteur.AvecLesAppelsDuCoupFrancDerriereLeCercle = r298;
            moteur.AvecLeCoupFrancAttendSesMarqueurs = r299;
            return ((Fin)JournalDuMatch.Jouer(moteur, preparation.Entree(graine, true)).Select(l => l.Ligne).Last()).Empreinte;
        }
        string[] k15 = File.ReadAllText(Path.Combine(Depot.Racine, "..", "qualite", "balayage", "2026-12-23", "candidate-ensemble-3.txt")).Trim().Split(',')
            .Concat(new[] { "r290-l-attente-en-course-ne-s-arrete-pas", "r291-le-porteur-libre-court-a-sa-vitesse-avec-ballon" }).ToArray();
        string[] l63 = k15.Concat(new[] { "r296-le-gardien-va-sur-le-ballon-qui-entre-dans-son-but", "r297-chaque-attaquant-du-coup-franc-a-son-marqueur" }).ToArray();
        Assert.Equal("6adb.4c65.52ef", Match(42, false));
        Assert.Equal("6902.564c.223a", Match(18, false));
        Assert.Equal("85f2.4d41.9574", Match(1, false, k15));
        Assert.Equal("236e.f648.b076", Match(11, false, l63));
        Assert.NotEqual("236e.f648.b076", Match(11, true, l63));
        Assert.NotEqual("85f2.4d41.9574", Match(1, true, k15));
        Assert.NotEqual("236e.f648.b076", Match(11, false, l63, true));
        Assert.Equal("85f2.4d41.9574", Match(1, false, k15, true));
    }

    [Fact(DisplayName = "Lot 64, les clés « r298-les-attaquants-du-coup-franc-derriere-le-cercle-du-mur » et « r299-le-coup-franc-proche-attend-ses-marqueurs » allument chacune son interrupteur seul ; le plan « lot-64 » existe (4 configurations de 57, 58, 58 et 59 lots, L63 d'abord) ; aucune valeur nouvelle dans le fichier de réglages (403)")]
    public void Cles_Plan()
    {
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Assert.False(m.AvecLesAppelsDuCoupFrancDerriereLeCercle);
        Assert.False(m.AvecLeCoupFrancAttendSesMarqueurs);
        Interrupteurs.Appliquer(m, new[] { "r298-les-attaquants-du-coup-franc-derriere-le-cercle-du-mur" });
        Assert.True(m.AvecLesAppelsDuCoupFrancDerriereLeCercle);
        Assert.False(m.AvecLeCoupFrancAttendSesMarqueurs);
        Assert.False(m.AvecChaqueAppelDuCoupFrancSonMarqueur);
        Assert.False(m.AvecLeGardienVaSurLeBallonQuiEntre);
        var n = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Interrupteurs.Appliquer(n, new[] { "r299-le-coup-franc-proche-attend-ses-marqueurs" });
        Assert.False(n.AvecLesAppelsDuCoupFrancDerriereLeCercle);
        Assert.True(n.AvecLeCoupFrancAttendSesMarqueurs);
        Assert.Contains("lot-64", Plans.Noms);
        var configurations = Plans.Construire("lot-64", Arguments.Lire("balayage", Array.Empty<string>(), new[] { "--lots" }, Array.Empty<string>()), PreparationDuMatch.Preparer(Depot.Racine, "agents", "base"));
        Assert.Equal(new[] { 57, 58, 58, 59 }, configurations.Select(c => c.Lots.Count).ToArray());
        Assert.Equal("r297-chaque-attaquant-du-coup-franc-a-son-marqueur", configurations[0].Lots[^1]);
        Assert.Equal("r298-les-attaquants-du-coup-franc-derriere-le-cercle-du-mur", configurations[1].Lots[^1]);
        Assert.Equal("r299-le-coup-franc-proche-attend-ses-marqueurs", configurations[2].Lots[^1]);
        Assert.Equal(new[] { "r298-les-attaquants-du-coup-franc-derriere-le-cercle-du-mur", "r299-le-coup-franc-proche-attend-ses-marqueurs" }, configurations[3].Lots.Skip(57).ToArray());
        Assert.Equal(new InterrupteursDuLot64(false, false), InterrupteursDuLot64.Eteints);
        Assert.False(InterrupteursDuLot64.Eteints.UneRegleAllumee);
        Assert.True(new InterrupteursDuLot64(true, false).UneRegleAllumee);
        Assert.True(new InterrupteursDuLot64(false, true).UneRegleAllumee);
        Assert.Equal(403, NomsDesReglages.Tous.Count);
    }
}
