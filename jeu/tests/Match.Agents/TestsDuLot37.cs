using System.Text.Json.Nodes;
using Jeu.Commande;
using Jeu.Commande.Balayage;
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
/// Lot 37 « le tir de loin est un repli : la surface est encombrée » (R247 : Decision/LeLot37.cs, qui complète R230, Decision/LesTirsDeLoin.cs).
/// Le lot n'a ni fichier de situation ni clé « regles_allumees » : les interrupteurs s'allument par le moteur, et la scène est celle de R230
/// (« s18-tirs-de-loin-1 » : A7 seul porteur en (u ; 0), B1 gardien en place), retouchée dans une copie des données effacée aussitôt.
/// A7 est à 30 m du but (u = 75) avec « tir_loin.probabilite » à 1 : R230 seule le fait tirer à sa première décision. R247 le fait tirer
/// seulement si la surface adverse (u de 88,5 à 105, |v| au plus 20,16) compte au moins « tir_loin.defenseurs_surface_min » (3) adversaires de
/// champ ; le gardien ne compte pas. Les valeurs attendues viennent de la géométrie écrite dans chaque test, pas d'un résultat de match.
/// </summary>
public class TestsDuLot37
{
    private sealed record Partie(List<LigneDuJournal> Lignes)
    {
        public string Empreinte => ((Fin)Lignes[^1]).Empreinte;
        public Evenement[] De(string genre) => Lignes.OfType<Evenement>().Where(e => e.Genre == genre).OrderBy(e => e.Pas).ToArray();
        public Evenement[] TirsDeA => De("tir").Where(e => e.Equipe == "A").ToArray();
    }

    private static Partie Jouer(bool r230, bool r247, Action<JsonObject>? changer = null, long graine = 1)
    {
        string racine = Depot.CopieDesDonnees();
        try
        {
            string chemin = Path.Combine(racine, "donnees", "situations", "s18-tirs-de-loin-1.json");
            JsonObject o = JsonNode.Parse(File.ReadAllText(chemin))!.AsObject();
            changer?.Invoke(o);
            File.WriteAllText(chemin, o.ToJsonString());
            var donnees = new DonneesDuJeu(racine);
            var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus) { AvecTirsDeLoin = r230, AvecTirDeLoinSurfaceEncombree = r247 };
            EntreeDuMatch entree = CommandeSituation.Entree(donnees, m, donnees.LireSituation("s18-tirs-de-loin-1"), graine);
            return new Partie(JournalDuMatch.Jouer(m, entree).Select(l => l.Ligne).ToList());
        }
        finally
        {
            try { Directory.Delete(racine, recursive: true); } catch (IOException) { }
        }
    }

    private static JsonObject JoueurDuFichier(JsonObject situation, string equipe, int numero) =>
        situation["joueurs"]!.AsArray().Select(j => j!.AsObject()).Single(j => (string)j["equipe"]! == equipe && (int)j["numero"]! == numero);

    /// <summary>La scène : A7 en (75 ; 0) (30 m du but), « tir_loin.probabilite » à 1 (et le minimum de défenseurs au besoin), puis des B figés aux places données.</summary>
    private static Action<JsonObject> Scene(double minimum, params (int Numero, double U, double V)[] defenseurs) => o =>
    {
        JoueurDuFichier(o, "A", 7)["position"] = new JsonArray(75, 0);
        foreach ((int numero, double u, double v) in defenseurs)
            o["joueurs"]!.AsArray().Add(JsonNode.Parse($"{{\"equipe\":\"B\",\"numero\":{numero},\"statut\":\"fige\",\"position\":[{u.ToString(System.Globalization.CultureInfo.InvariantCulture)},{v.ToString(System.Globalization.CultureInfo.InvariantCulture)}],\"poste\":null,\"vitesse\":[0,0],\"cible\":null,\"allure\":null,\"geste\":null,\"attributs\":{{}}}}"));
        o["reglages"] = new JsonObject { ["tir_loin.probabilite"] = 1.0, ["tir_loin.defenseurs_surface_min"] = minimum };
    };

    // Trois défenseurs dans la surface (u 88,5 à 105, |v| au plus 20,16) : à plus de 4 m de A7 (pression nulle) ; deux hors de la surface (u 80, devant elle).
    private static readonly (int, double, double)[] TroisDansLaSurface = { (4, 100, -5), (5, 100, 5), (3, 98, 0) };
    private static readonly (int, double, double)[] DeuxDansLaSurface = { (4, 100, -5), (5, 100, 5) };
    private static readonly (int, double, double)[] TroisDevantLaSurface = { (4, 85, -8), (5, 85, 8), (3, 84, 0) };

    [Fact(DisplayName = "R247, la surface vide : A7 libre à 30 m, aucun adversaire de champ dans la surface (le gardien ne compte pas) : R230 seule le fait tirer, avec R247 il ne tire pas et la partie est celle de R230 éteinte")]
    public void SurfaceVide()
    {
        Partie r230 = Jouer(true, false, Scene(3));
        Partie r230EtR247 = Jouer(true, true, Scene(3));
        Partie sansR230 = Jouer(false, false, Scene(3));
        Assert.Single(r230.TirsDeA);
        Assert.Empty(r230EtR247.TirsDeA);
        // Aucun tirage n'est fait quand la surface n'est pas encombrée : la partie est exactement celle sans R230.
        Assert.Equal(sansR230.Empreinte, r230EtR247.Empreinte);
        Assert.NotEqual(r230.Empreinte, r230EtR247.Empreinte);
    }

    [Fact(DisplayName = "R247, la surface encombrée : trois adversaires de champ dans la surface (u 98 à 100, |v| au plus 5) : A7 tire, repli « oui », exactement comme avec R230 seule (même empreinte)")]
    public void SurfaceEncombree()
    {
        Partie r230 = Jouer(true, false, Scene(3, TroisDansLaSurface));
        Partie r230EtR247 = Jouer(true, true, Scene(3, TroisDansLaSurface));
        Assert.Single(r230EtR247.TirsDeA);
        Assert.Equal("oui", r230EtR247.TirsDeA[0].ChampPropre("repli")!.EnTexte());
        Assert.Equal(r230.Empreinte, r230EtR247.Empreinte);
    }

    [Fact(DisplayName = "R247, le compte : deux adversaires dans la surface ne suffisent pas (minimum 3) : pas de tir ; avec « tir_loin.defenseurs_surface_min » à 2 : il tire ; à 0 : il tire même surface vide")]
    public void LeCompteEtLeReglage()
    {
        Assert.Empty(Jouer(true, true, Scene(3, DeuxDansLaSurface)).TirsDeA);
        Assert.Single(Jouer(true, true, Scene(2, DeuxDansLaSurface)).TirsDeA);
        Assert.Single(Jouer(true, true, Scene(0)).TirsDeA);
    }

    [Fact(DisplayName = "R247, seule la surface compte : trois adversaires de champ devant la surface (u 84 à 85, avant la ligne des 16,5 m, u = 88,5) : pas de tir ; le gardien seul ne suffit pas avec un minimum de 1")]
    public void SeuleLaSurfaceCompte()
    {
        Assert.Empty(Jouer(true, true, Scene(3, TroisDevantLaSurface)).TirsDeA);
        Assert.Empty(Jouer(true, true, Scene(1)).TirsDeA);
    }

    [Fact(DisplayName = "R247, sans R230 elle ne fait rien (même empreinte, surface vide ou encombrée) ; éteinte, la partie est celle de R230 seule")]
    public void SansR230RienNeChange()
    {
        Assert.Equal(Jouer(false, false, Scene(3)).Empreinte, Jouer(false, true, Scene(3)).Empreinte);
        Assert.Equal(Jouer(false, false, Scene(3, TroisDansLaSurface)).Empreinte, Jouer(false, true, Scene(3, TroisDansLaSurface)).Empreinte);
    }

    [Fact(DisplayName = "R247, interrupteur, match : la graine 42 éteinte garde l'empreinte d'avant le lot (6adb.4c65.52ef), et R247 allumée sans R230 aussi ; R230 et R247 allumées : une autre empreinte")]
    public void InterrupteurMatchs()
    {
        string Match(bool r230, bool r247)
        {
            PreparationDuMatch preparation = PreparationDuMatch.Preparer(Depot.Racine, null, null);
            var moteur = (MoteurAgents)preparation.Moteur;
            moteur.AvecTirsDeLoin = r230;
            moteur.AvecTirDeLoinSurfaceEncombree = r247;
            return ((Fin)JournalDuMatch.Jouer(moteur, preparation.Entree(42, true)).Select(l => l.Ligne).Last()).Empreinte;
        }
        Assert.Equal("6adb.4c65.52ef", Match(false, false));
        Assert.Equal("6adb.4c65.52ef", Match(false, true));
        Assert.NotEqual(Match(true, false), Match(true, true));
    }

    [Fact(DisplayName = "R247, la clé « r247-tir-de-loin-surface-encombree » allume l'interrupteur seul, le plan « lot-37 » existe, l'interrupteur éteint est celui d'avant, et « tir_loin.defenseurs_surface_min » vaut 3 dans le fichier (lu par la Décision)")]
    public void CleEtPlan()
    {
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Assert.False(m.AvecTirDeLoinSurfaceEncombree);
        Interrupteurs.Appliquer(m, new[] { "r247-tir-de-loin-surface-encombree" });
        Assert.True(m.AvecTirDeLoinSurfaceEncombree);
        Assert.False(m.AvecTirsDeLoin);
        Assert.False(m.AvecInterceptionsManquees);
        Assert.Contains("lot-37", Plans.Noms);
        Assert.Equal(new InterrupteursDuLot37(false), InterrupteursDuLot37.Eteints);
        Assert.Equal(new[] { "tir_loin.defenseurs_surface_min" }, InterrupteursDuLot37.ReglagesLusParLaDecision);
        Assert.All(InterrupteursDuLot37.ReglagesLusParLaDecision, nom => Assert.Contains(nom, NomsDesReglages.Tous));
        var donnees = new DonneesDuJeu(Depot.Racine);
        var lecteur = new LecteurDeReglages(CommandeSituation.Entree(donnees, new MoteurAgents(Moteurs.ReglagesTactiquesNonLus), donnees.LireSituation("s18-tirs-de-loin-1"), 1).ReglagesMoteur);
        Assert.Equal(3.0, lecteur.Demander("tir_loin.defenseurs_surface_min"), 9);
    }

    [Theory(DisplayName = "R247, la valeur refusée : « tir_loin.defenseurs_surface_min » hors de 0 à 10 (négative, ou 11) arrête le match avant de jouer, en français, en nommant la clé et le fichier")]
    [InlineData(-1.0)]
    [InlineData(11.0)]
    public void ValeurRefusee(double valeur)
    {
        ErreurDEntree e = Assert.Throws<ErreurDEntree>(() => Jouer(false, false, o => o["reglages"] = new JsonObject { ["tir_loin.defenseurs_surface_min"] = valeur }));
        Assert.Contains("tir_loin.defenseurs_surface_min", e.Message);
        Assert.Contains("donnees/reglages/agents.json", e.Message);
    }
}
