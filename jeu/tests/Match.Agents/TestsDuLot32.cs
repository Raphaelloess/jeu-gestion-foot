using System.Text.Json.Nodes;
using Jeu.Commande;
using Jeu.Commande.Balayage;
using Jeu.Commande.Commandes;
using Jeu.Donnees;
using Jeu.Match.Agents;
using Jeu.Match.Agents.Etat;
using Jeu.Match.Agents.Physique;
using Jeu.Match.Contrat;
using Jeu.Noyau;
using Xunit;

namespace Jeu.Tests.Agents;

/// <summary>
/// Lot 32 « la retenue du défenseur proche » (R241 : LaRetenue.cs). Le lot n'a pas de fichier de situation : l'interrupteur s'allume par le
/// moteur, et les scènes sont celles du dépôt, retouchées dans une copie des données :
/// - « s153 » (vingt-deux joueurs posés, A10 porteur) : A10 et tous les autres sont figés, sauf mention ; les coordonnées sont (u ; v) de A,
///   A attaque vers u = 105. A10 tient le ballon en (60 ; 5), au milieu du terrain ; la scène dure 5 pas ;
/// - la surface de B : A10 en (97 ; 5).
///
/// D'OÙ VIENNENT LES NOMBRES : le tirage de l'arbitre n'est pas imposable (R241 prend un tirage du flux « arbitre », pas celui d'un geste
/// forcé) : les scènes règlent « retenue.taux » à 10 par seconde (chance de 1 par pas : le tirage, toujours sous 1, siffle) ou à 0 (jamais),
/// par la clé « reglages » de la situation ; « faute.coefficient_surface » et « retenue.facteur_dos » à 0 ou 1 quand c'est la branche qu'on
/// regarde. Les chances « de tête » du réglage du dépôt (taux 0,012, dos × 2,5) sont vérifiées par un calcul. Un seul test porte sur une
/// fréquence (le nombre de fautes d'un match, 8 graines).
/// </summary>
public class TestsDuLot32
{
    private sealed record Partie(List<LigneDuJournal> Lignes)
    {
        public string Empreinte => ((Fin)Lignes[^1]).Empreinte;
        public Evenement[] De(string genre) => Lignes.OfType<Evenement>().Where(e => e.Genre == genre).OrderBy(e => e.Pas).ToArray();
        public Evenement[] Retenues => De("faute").Where(f => f.ChampPropre(LignesDesDuels.ChampRetenue) != null).ToArray();
    }

    private static Partie Jouer(string situation, bool r241, Action<JsonObject> changer, long graine = 1)
    {
        string racine = Depot.CopieDesDonnees();
        try
        {
            string chemin = Path.Combine(racine, "donnees", "situations", situation + ".json");
            JsonObject o = JsonNode.Parse(File.ReadAllText(chemin))!.AsObject();
            changer(o);
            File.WriteAllText(chemin, o.ToJsonString());
            var donnees = new DonneesDuJeu(racine);
            var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus) { AvecRetenue = r241 };
            EntreeDuMatch entree = CommandeSituation.Entree(donnees, m, donnees.LireSituation(situation), graine);
            return new Partie(JournalDuMatch.Jouer(m, entree).Select(l => l.Ligne).ToList());
        }
        finally
        {
            try { Directory.Delete(racine, recursive: true); } catch (IOException) { }
        }
    }

    private static JsonObject Joueur(JsonObject situation, string equipe, int numero) =>
        situation["joueurs"]!.AsArray().Select(j => j!.AsObject()).Single(j => (string)j["equipe"]! == equipe && (int)j["numero"]! == numero);

    private static void Placer(JsonObject situation, string equipe, int numero, double u, double v) => Joueur(situation, equipe, numero)["position"] = new JsonArray(u, v);

    /// <summary>Tous les joueurs figés, sans geste imposé : personne ne court ni ne décide, seule la Physique joue.</summary>
    private static void Figer(JsonObject situation)
    {
        foreach (JsonNode? n in situation["joueurs"]!.AsArray())
        {
            n!["statut"] = "fige";
            n["geste"] = null;
        }
    }

    private static void Regler(JsonObject situation, params (string Nom, double Valeur)[] valeurs)
    {
        var r = new JsonObject();
        foreach ((string nom, double valeur) in valeurs) r[nom] = valeur;
        situation["reglages"] = r;
    }

    /// <summary>
    /// A10 tient le ballon en (60 ; 5) ; B4 en (60 + du ; 5 + dv) ; tout le monde est figé (personne ne court vers le ballon), la scène dure
    /// « pas » pas. « taux » : « retenue.taux » (10 : chance de 1 par pas), « facteurDos » : « retenue.facteur_dos ».
    /// </summary>
    private static Action<JsonObject> Scene(double du, double dv, double taux = 10.0, double facteurDos = 1.0, int pas = 5, double departU = 60.0, double departV = 5.0) => o =>
    {
        Figer(o);
        o["duree"] = pas;
        Placer(o, "A", 10, departU, departV);
        Placer(o, "B", 4, departU + du, departV + dv);
        Regler(o, ("retenue.taux", taux), ("retenue.facteur_dos", facteurDos));
    };

    private static PhysiqueDuPas PhysiqueDuDepot(bool r241 = true)
    {
        var donnees = new DonneesDuJeu(Depot.Racine);
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        return new PhysiqueDuPas(new LecteurDeReglages(CommandeSituation.Entree(donnees, m, donnees.LireSituation("s125"), 1).ReglagesMoteur))
        {
            Lot32 = new InterrupteursDuLot32(Retenue: r241),
        };
    }

    // ------------------------------------------------------------------ R241, 2 : la chance

    [Theory(DisplayName = "R241, 3, le porteur lancé (calcul de tête) : à « retenue.vitesse_lancee » (4,5 m/s) ou plus, retenir par derrière arrête une course ; en dessous, non")]
    [InlineData(4.5, true)]
    [InlineData(7.0, true)]
    [InlineData(4.49, false)]
    [InlineData(0.0, false)]
    public void R241_LePorteurLance(double vitesse, bool attendu)
    {
        Assert.Equal(attendu, PhysiqueDuDepot().PorteurLance(vitesse));
    }

    [Theory(DisplayName = "R241, 2, la chance d'un pas (calcul de tête) : retenue.taux 0,012 par seconde × 0,1 s = 0,0012 ; × retenue.facteur_dos 2,5 = 0,003 quand le défenseur est dans le dos du porteur")]
    [InlineData(EstimationDuDuel.DeFace, 0.0012)]
    [InlineData(EstimationDuDuel.DeCote, 0.0012)]
    [InlineData(EstimationDuDuel.DeDos, 0.003)]
    public void R241_LaChanceDUnPas(int angle, double attendue)
    {
        Assert.Equal(attendue, PhysiqueDuDepot().ChanceDeRetenue(angle), 12);
    }

    // ------------------------------------------------------------------ R241, 1 : le défenseur, la portée

    [Fact(DisplayName = "R241, 1, le défenseur à portée de bras : B4 à 1,4 m devant A10 (portée 1,5 m), chance 1 : au pas 1, faute de B4 sur A10, ligne « faute » avec le champ « retenue », ballon mort ; la chance est un tirage de l'arbitre : la même graine donne la même faute")]
    public void R241_LeDefenseurAPortee()
    {
        Partie p = Jouer("s153", true, Scene(1.4, 0.0));
        Evenement f = Assert.Single(p.Retenues);
        Assert.Equal((1L, "B", 4), (f.Pas, f.Equipe, f.Joueur));
        Assert.Equal(10L, f.ChampPropre("victime")!.EnEntier());
        Assert.True(f.ChampPropre(LignesDesDuels.ChampRetenue)!.EnBooleen());
        Assert.Contains(p.De("ballon_mort"), e => e.Pas == 1 && e.Issue == "faute");
        Assert.Equal(p.Empreinte, Jouer("s153", true, Scene(1.4, 0.0)).Empreinte);
    }

    [Fact(DisplayName = "R241, 1, hors de portée : B4 à 1,6 m (plus que 1,5 m), chance 1 : aucune faute, et le match est le même qu'éteinte (aucun tirage de l'arbitre n'est pris)")]
    public void R241_HorsDePortee()
    {
        Partie allumee = Jouer("s153", true, Scene(1.6, 0.0));
        Assert.Empty(allumee.De("faute"));
        Assert.Equal(Jouer("s153", false, Scene(1.6, 0.0)).Empreinte, allumee.Empreinte);
    }

    [Fact(DisplayName = "R241, 1, la portée est une valeur du fichier : « retenue.portee » à 2 m, B4 à 1,6 m : faute ; à 1,2 m : plus de faute")]
    public void R241_LaPorteeEstUnReglage()
    {
        Action<JsonObject> Avec(double portee) => o => { Scene(1.6, 0.0)(o); Regler(o, ("retenue.taux", 10.0), ("retenue.facteur_dos", 1.0), ("retenue.portee", portee)); };
        Assert.Single(Jouer("s153", true, Avec(2.0)).Retenues);
        Assert.Empty(Jouer("s153", true, Avec(1.2)).De("faute"));
    }

    [Fact(DisplayName = "R241, 2, un taux nul : B4 à portée, retenue.taux 0 : aucune faute")]
    public void R241_UnTauxNul()
    {
        Assert.Empty(Jouer("s153", true, Scene(1.0, 0.0, taux: 0.0)).De("faute"));
    }

    [Fact(DisplayName = "R241, 1, le plus proche : B4 à 1,4 m et B5 à 1,0 m du porteur (tous deux à portée) : c'est B5 qui retient ; à égalité de distance, le premier dans l'ordre des joueurs (B4 avant B5)")]
    public void R241_LePlusProche()
    {
        Action<JsonObject> Deux(double dv5) => o => { Scene(1.4, 0.0)(o); Placer(o, "B", 5, 60.0, 5.0 + dv5); };
        Assert.Equal(5, Assert.Single(Jouer("s153", true, Deux(1.0)).Retenues).Joueur);
        Assert.Equal(4, Assert.Single(Jouer("s153", true, o => { Scene(1.4, 0.0)(o); Placer(o, "B", 5, 60.0, 6.4); }).Retenues).Joueur);
    }

    [Fact(DisplayName = "R241, 1, le gardien adverse à portée ne retient pas : B1 à 1,0 m du porteur, B4 à 1,4 m : B4 est le fautif")]
    public void R241_LeGardienNeRetientPas()
    {
        Partie p = Jouer("s153", true, o => { Scene(1.4, 0.0)(o); Placer(o, "B", 1, 60.0, 6.0); });
        Assert.Equal(4, Assert.Single(p.Retenues).Joueur);
        Assert.Empty(Jouer("s153", true, o => { Scene(1.4, 0.0)(o); Placer(o, "B", 4, 80.0, 5.0); Placer(o, "B", 1, 60.0, 6.0); }).De("faute"));
    }

    [Fact(DisplayName = "R241, le gardien qui tient le ballon n'est pas retenu : A1 porteur en (60 ; 5), B4 à 1,0 m, chance 1 : aucune faute")]
    public void R241_LeGardienPorteurNEstPasRetenu()
    {
        Partie p = Jouer("s153", true, o =>
        {
            Scene(1.0, 0.0)(o);
            Placer(o, "A", 1, 60.0, 5.0);
            Placer(o, "A", 10, 30.0, -20.0);
            o["ballon"]!["porteur"] = new JsonObject { ["equipe"] = "A", ["numero"] = 1 };
        });
        Assert.Empty(p.De("faute"));
    }

    // ------------------------------------------------------------------ R241, 2 : le dos, la surface

    [Fact(DisplayName = "R241, 2, le dos : A10 attaque vers u = 105. B4 à 1,2 m derrière lui (dos) et retenue.facteur_dos 0 : aucune faute ; B4 à 1,2 m devant lui (face) et facteur 0 : faute (le facteur ne joue que de dos) ; de dos, facteur 1 : faute au pas 1, sans carton sur un porteur à l'arrêt, jaune « par_derriere » si « retenue.vitesse_lancee » vaut 0 ; de face : jamais de carton")]
    public void R241_LeDos()
    {
        Assert.Empty(Jouer("s153", true, Scene(-1.2, 0.0, facteurDos: 0.0)).De("faute"));
        Assert.Single(Jouer("s153", true, Scene(1.2, 0.0, facteurDos: 0.0)).Retenues);
        // De dos avec un facteur de 1 : la chance reste 1, faute au pas 1.
        Partie deDos = Jouer("s153", true, Scene(-1.2, 0.0, facteurDos: 1.0));
        Assert.Equal(1L, Assert.Single(deDos.Retenues).Pas);
        // Le cas « par derrière » de R210 est celui d'un tacle : une retenue de dos n'est avertie que sur un porteur lancé (cartons allumés dans S153).
        // A10 est figé (vitesse 0) : sous le seuil de « retenue.vitesse_lancee » (valeur du fichier), aucun carton ; avec un seuil de 0, jaune « par_derriere ».
        Assert.Empty(deDos.De("carton"));
        Partie lance = Jouer("s153", true, o => { Scene(-1.2, 0.0, facteurDos: 1.0)(o); Regler(o, ("retenue.taux", 10.0), ("retenue.facteur_dos", 1.0), ("retenue.vitesse_lancee", 0.0)); });
        Evenement carton = Assert.Single(lance.De("carton"));
        Assert.Equal(("B", 4, "jaune", "par_derriere"), (carton.Equipe, carton.Joueur, carton.Issue, carton.ChampPropre("motif")!.EnTexte()));
        // De face, même avec un seuil de 0 : pas de carton (il n'arrête pas une course par derrière).
        Assert.Empty(Jouer("s153", true, o => { Scene(1.2, 0.0)(o); Regler(o, ("retenue.taux", 10.0), ("retenue.facteur_dos", 1.0), ("retenue.vitesse_lancee", 0.0)); }).De("carton"));
    }

    [Fact(DisplayName = "R241, 2, dans sa surface : A10 en (97 ; 5), dans la surface de B, B4 à 1,2 m : « faute.coefficient_surface » 1 : faute ; 0 : aucune ; A10 au milieu du terrain, coefficient 0 : faute (le coefficient ne joue que dans la surface)")]
    public void R241_DansSaSurface()
    {
        Action<JsonObject> DansLaSurface(double coefficient, double u) => o =>
        {
            Scene(1.2, 0.0, departU: u)(o);
            Regler(o, ("retenue.taux", 10.0), ("retenue.facteur_dos", 1.0), ("faute.coefficient_surface", coefficient));
        };
        Assert.Single(Jouer("s153", true, DansLaSurface(1.0, 97.0)).Retenues);
        Assert.Empty(Jouer("s153", true, DansLaSurface(0.0, 97.0)).De("faute"));
        Assert.Single(Jouer("s153", true, DansLaSurface(0.0, 60.0)).Retenues);
    }

    // ------------------------------------------------------------------ R241 : ce qui n'est pas une occasion

    [Fact(DisplayName = "R241, le porteur qui frappe n'est pas retenu à ce pas : A10 forcé à passer au sol vers A11 au pas 1, B4 à 1,0 m, chance 1 : pas de faute au pas 1, et la passe part")]
    public void R241_LePorteurQuiFrappe()
    {
        Partie p = Jouer("s153", true, o =>
        {
            Scene(1.0, 0.0)(o);
            JsonObject a10 = Joueur(o, "A", 10);
            a10["statut"] = "force";
            a10["geste"] = JsonNode.Parse("""{"nom":"PASSER","parametres":{"point_vise":[64,5],"partenaire":11,"trajectoire":"sol","vitesse":null},"erreur":"sans_erreur","tirages":null}""");
            Placer(o, "A", 11, 64.0, 5.0);
        });
        Assert.DoesNotContain(p.De("faute"), f => f.Pas == 1);
        Assert.Contains(p.De("passe"), e => e.Pas == 1 && e.Equipe == "A" && e.Joueur == 10);
    }

    [Fact(DisplayName = "R241, le défenseur éliminé ne retient pas : B4 tacle A10 au pas 1 (arbitre 0,9 : pas de faute ; physique 0,99 : B4 est éliminé, jusqu'au pas 10) ; seul à portée, B4 ne retient personne aux pas 1 à 10, et retient A10 au pas 11, quand il joue de nouveau")]
    public void R241_LeDefenseurElimine()
    {
        Partie p = Jouer("s153", true, o => { Scene(1.2, 0.0, pas: 14)(o); B4TacleEtEstElimine(o); });
        Assert.Equal("defenseur_elimine", p.De("duel")[0].Issue);
        Evenement f = Assert.Single(p.Retenues);
        Assert.Equal((11L, 4), (f.Pas, f.Joueur));
        Assert.DoesNotContain(p.De("faute"), e => e.Pas < 11);
    }

    [Fact(DisplayName = "R241, le pas d'un duel est sans retenue : B4 tacle A10 au pas 1 et est éliminé ; B5, à 1,3 m de A10, retient au pas 2 et non au pas 1 (A10 vient de disputer un duel à ce pas)")]
    public void R241_LePasDUnDuel()
    {
        Partie p = Jouer("s153", true, o => { Scene(1.2, 0.0, pas: 14)(o); B4TacleEtEstElimine(o); Placer(o, "B", 5, 58.7, 5.0); });
        Assert.Equal("defenseur_elimine", p.De("duel")[0].Issue);
        Evenement f = Assert.Single(p.Retenues);
        Assert.Equal((2L, 5), (f.Pas, f.Joueur));
    }

    /// <summary>B4 (forcé) tacle A10 au pas 1, cran 3 ; arbitre à 0,9 (aucune faute : chance de 0,10), physique à 0,99 : le défenseur est éliminé.</summary>
    private static void B4TacleEtEstElimine(JsonObject o)
    {
        JsonObject b4 = Joueur(o, "B", 4);
        b4["statut"] = "force";
        b4["geste"] = JsonNode.Parse("""{"nom":"TACLER","parametres":{"adversaire":10,"agressivite":3},"erreur":"imposee","tirages":[0.9,0.99]}""");
    }

    // ------------------------------------------------------------------ le journal, l'interrupteur, les réglages

    [Fact(DisplayName = "R241, la ligne « faute » : le champ « retenue » n'existe que pour une retenue ; une faute ordinaire garde la ligne d'avant")]
    public void R241_LaLigneDeLaFaute()
    {
        JoueurSurLeTerrain Joueur(string equipe, int numero) => new()
        {
            Equipe = equipe, Numero = numero, Emplacement = null, EstGardien = false,
            Qualites = Valeur.Objet(Array.Empty<Champ>()), Ecarts = Valeur.Objet(Array.Empty<Champ>()),
        };
        JoueurSurLeTerrain a = Joueur("A", 7), b = Joueur("B", 4);
        Assert.True(LignesDesDuels.Faute(1, b, a, 0.0, 0.0, retenue: true).ChampPropre(LignesDesDuels.ChampRetenue)!.EnBooleen());
        Assert.Null(LignesDesDuels.Faute(1, b, a, 0.0, 0.0).ChampPropre(LignesDesDuels.ChampRetenue));
        Assert.Equal("retenue", LignesDesDuels.ChampRetenue);
        Assert.Equal("retenue", CompteursDesContactsEtDuels.FauteDeRetenue);
        Assert.Contains(CompteursDesContactsEtDuels.FauteDeRetenue, CompteursDesContactsEtDuels.TypesDeFaute);
    }

    [Fact(DisplayName = "R241, les compteurs : une retenue est comptée « retenue », ni « tacle » ni « dribble »")]
    public void R241_LesCompteurs()
    {
        var c = new CompteursDesContactsEtDuels();
        c.NoterLaFaute(CompteursDesContactsEtDuels.FauteDeRetenue, CompteursDesContactsEtDuels.Milieu, fautifDeA: true, dansLaSurface: false);
        Assert.Equal(1L, c.FautesParType["retenue"]);
        Assert.Equal(0L, c.FautesParType.GetValueOrDefault("tacle"));
        Assert.Equal(0L, c.FautesParType.GetValueOrDefault("dribble"));
    }

    [Fact(DisplayName = "R241, l'interrupteur : éteint par défaut ; la clé « r241-retenue » n'allume que lui ; le plan « lot-32 » existe ; les quatre réglages sont dans le fichier ; éteinte avec des réglages extrêmes, la scène donne l'empreinte de la scène sans eux")]
    public void Interrupteur_()
    {
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Assert.False(m.AvecRetenue);
        Interrupteurs.Appliquer(m, new[] { "r241-retenue" });
        Assert.True(m.AvecRetenue);
        Assert.False(m.AvecFautesDeContact);
        Assert.False(m.AvecRetraitHorsTiersOffensif);
        Assert.Contains("lot-32", Plans.Noms);
        Assert.Equal(new InterrupteursDuLot32(false), InterrupteursDuLot32.Eteints);
        Assert.Equal(new[] { "retenue.portee", "retenue.taux", "retenue.facteur_dos", "retenue.vitesse_lancee" }, InterrupteursDuLot32.ReglagesLusParLaPhysique);
        Assert.All(InterrupteursDuLot32.ReglagesLusParLaPhysique, nom => Assert.Contains(nom, NomsDesReglages.Tous));
        Assert.Equal(Jouer("s153", false, o => Scene(1.0, 0.0, taux: 0.0)(o)).Empreinte, Jouer("s153", false, Scene(1.0, 0.0, taux: 10.0)).Empreinte);
    }

    [Theory(DisplayName = "R241, les réglages : une portée négative, un taux négatif ou au-dessus de 10 par seconde, un facteur négatif ou qui pousse la chance d'un pas au-dessus de 1 arrêtent le match avant de jouer, en français, en nommant la clé")]
    [InlineData("retenue.portee", -0.5)]
    [InlineData("retenue.taux", -0.01)]
    [InlineData("retenue.taux", 11.0)]
    [InlineData("retenue.facteur_dos", -1.0)]
    [InlineData("retenue.facteur_dos", 1000.0)]
    [InlineData("retenue.vitesse_lancee", -1.0)]
    public void ReglageRefuse(string nom, double valeur)
    {
        ErreurDEntree e = Assert.Throws<ErreurDEntree>(() => Jouer("s153", false, o => Regler(o, (nom, valeur))));
        Assert.Contains(nom, e.Message);
        Assert.Contains("donnees/reglages/agents.json", e.Message);
    }
}
