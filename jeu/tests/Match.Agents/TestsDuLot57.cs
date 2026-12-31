using System.Globalization;
using System.Text.Json.Nodes;
using Jeu.Commande;
using Jeu.Commande.Balayage;
using Jeu.Commande.Commandes;
using Jeu.Donnees;
using Jeu.Match.Agents;
using Jeu.Match.Agents.Decision;
using Jeu.Match.Agents.Etat;
using Jeu.Match.Contrat;
using Jeu.Noyau;
using Xunit;
using Xunit.Abstractions;

namespace Jeu.Tests.Agents;

/// <summary>
/// Lot 57 « la pression sur le porteur » (R284 et R285 : Decision/LeLot57.cs). Les deux règles se testent sur la scène S117 du dépôt (A7 tient le ballon en (75 ; 0), à l'arrêt ; B6, le défenseur désigné de A, est en (76,4 ; 0) ;
/// B4 le couvre) : on joue la situation, on prend la photo du pas 1 (celle où B6 est désigné, option « cadrage »), on y change la vitesse de A7 (et de B6) et on appelle la Décision du moteur, celle de la partie jouée :
/// le test du tacle de R80 (<c>TacleSelonR80</c>, le même appel que le moteur) et la cible que B6 décide (<c>Decider</c>). Rien n'est lu à la main : les chances viennent de la fonction de la Physique (<c>ChanceDuDuelAuSol</c>).
/// R284 : la configuration est F (R228 allumée : le seuil du tacle est de 0,7) ; la règle remplace 0,7 par « engage.seuil » pour le défenseur qui a devant lui un porteur qui court à « axe.vitesse_min » ou plus.
/// R285 : la cible du désigné qui cadre passe de la ligne qui va au centre de son but à la trajectoire du porteur.
/// </summary>
public class TestsDuLot57
{
    private readonly ITestOutputHelper _sortie;

    public TestsDuLot57(ITestOutputHelper sortie) => _sortie = sortie;

    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    private static string[] LotsDeLEnsemble() =>
        File.ReadAllText(Path.Combine(Depot.Racine, "..", "qualite", "balayage", "2026-12-23", "candidate-ensemble-2.txt")).Trim().Split(',');

    /// <summary>Une partie de S117 : la photo du pas 1 (désignation de B6 faite), la Décision du moteur et l'entrée (pour la fonction de chance).</summary>
    private sealed record Partie(EntreeDuMatch Entree, SortedDictionary<long, PhotoDeLInstant> Photos, MoteurAgents Moteur, string Empreinte)
    {
        public PhotoDeLInstant Photo => Photos[1];
        public DecisionDesJoueurs Decision => Moteur.DecisionDuDernierMatch!;
        public ChanceDuDuelAuSol Formule => new(new LecteurDeReglages(Entree.ReglagesMoteur));
    }

    /// <summary>S117 jouée avec R228 allumée, R284 et R285 réglées, et des valeurs de réglage de la situation.</summary>
    private static Partie JouerS117(bool r284, bool r285, params (string Nom, double Valeur)[] reglages)
    {
        string racine = Depot.CopieDesDonnees();
        try
        {
            string chemin = Path.Combine(racine, "donnees", "situations", "s117.json");
            JsonObject o = JsonNode.Parse(File.ReadAllText(chemin))!.AsObject();
            if (reglages.Length > 0)
            {
                var r = new JsonObject();
                foreach ((string nom, double valeur) in reglages) r[nom] = valeur;
                o["reglages"] = r;
            }
            File.WriteAllText(chemin, o.ToJsonString());
            var donnees = new DonneesDuJeu(racine);
            var photos = new SortedDictionary<long, PhotoDeLInstant>();
            var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus, null, p => { photos[p.Pas] = p; return null!; });
            Interrupteurs.Appliquer(m, new[] { "r228-tacles-mesures" });
            m.AvecLeDefenseurDeDevantEngage = r284;
            m.AvecLeDefenseurCadreSurLaTrajectoire = r285;
            EntreeDuMatch entree = CommandeSituation.Entree(donnees, m, donnees.LireSituation("s117"), 1);
            var lignes = JournalDuMatch.Jouer(m, entree).Select(l => l.Ligne).ToList();
            return new Partie(entree, photos, m, ((Fin)lignes[^1]).Empreinte);
        }
        finally
        {
            try { Directory.Delete(racine, recursive: true); } catch (IOException) { }
        }
    }

    private static double Reglage(string nom)
    {
        ReglagesLus lus = new DonneesDuJeu(Depot.Racine).LireReglages("agents", NomsDesReglages.Tous);
        return lus.Valeurs.Single(v => v.Nom == nom).Valeur;
    }

    /// <summary>La photo où A7 court à (vx ; vy) et B6 à (ux ; 0) m/s : le reste est celui du pas 1.</summary>
    private static PhotoDeLInstant Course(Partie p, double vx, double vy, double b6vx = 0.0)
    {
        PhotoDeLInstant ph = p.Photo;
        return ph with
        {
            Joueurs = ph.Joueurs.Select(j =>
                j.Equipe == "A" && j.Numero == 7 ? j with { Vx = vx, Vy = vy } :
                j.Equipe == "B" && j.Numero == 6 ? j with { Vx = b6vx } : j).ToList(),
        };
    }

    private static JoueurVu Vu(PhotoDeLInstant photo, string equipe, int numero) => photo.Joueurs.Single(j => j.Equipe == equipe && j.Numero == numero);

    private static bool Tacle(Partie p, PhotoDeLInstant photo) =>
        p.Decision.TacleSelonR80(photo, Vu(photo, "B", 6), Vu(photo, "A", 7)) is { Nom: ListeDActions.Tacler };

    private static double Chance(Partie p, PhotoDeLInstant photo) => p.Formule.Estimer(photo, Vu(photo, "A", 7), Vu(photo, "B", 6)).ChanceDuDefenseur;

    // ------------------------------------------------------------------ R284

    [Fact(DisplayName = "R284, le défenseur de devant engage le porteur qui avance sur lui : S117 (pas 1), B6 est désigné (cadrage), couvert par B4, à 1,4 m de A7 ; A7 court vers lui à 5 m/s, B6 est arrêté ; la chance estimée est de 0,55, sous le 0,7 de R228 : éteinte, B6 ne tacle pas ; allumée (« engage.seuil » 0,5), il tacle")]
    public void R284LeDefenseurDeDevantEngage()
    {
        Partie eteinte = JouerS117(false, false), allumee = JouerS117(true, false);
        PhotoDeLInstant photo = Course(allumee, 5.0, 0.0);
        double chance = Chance(allumee, photo);
        _sortie.WriteLine($"chance estimée de B6 : {chance:F3} ; seuil de R228 {Reglage("tacle_mesure.seuil")}, « engage.seuil » {Reglage("engage.seuil")}");
        Assert.True(chance >= Reglage("engage.seuil") && chance < Reglage("tacle_mesure.seuil"), $"la scène doit être entre les deux seuils : {chance}");
        Assert.True(allumee.Decision.CouvertOuDernier(photo, Vu(photo, "B", 6), Vu(photo, "A", 7)));
        Assert.Equal(1.4, Math.Sqrt(Math.Pow(Vu(photo, "B", 6).X - Vu(photo, "A", 7).X, 2) + Math.Pow(Vu(photo, "B", 6).Y - Vu(photo, "A", 7).Y, 2)), 3);
        Assert.False(Tacle(eteinte, Course(eteinte, 5.0, 0.0)));
        Assert.True(Tacle(allumee, photo));
    }

    [Fact(DisplayName = "R284, ce qui l'arrête : A7 à l'arrêt, ou à 2,5 m/s (sous « axe.vitesse_min » 3), ou « axe.vitesse_min » à 100 m/s, ou « engage.seuil » à 0,6 (au-dessus de la chance de 0,55) : B6 ne tacle pas comme éteinte")]
    public void R284CeQuiLArrete()
    {
        Partie allumee = JouerS117(true, false);
        foreach (double vitesse in new[] { 0.0, 2.5 })
            Assert.False(Tacle(allumee, Course(allumee, vitesse, 0.0)), $"A7 à {vitesse} m/s");
        Assert.True(Tacle(allumee, Course(allumee, 3.0, 0.0)));
        Partie lente = JouerS117(true, false, ("axe.vitesse_min", 100.0));
        Assert.False(Tacle(lente, Course(lente, 5.0, 0.0)));
        Partie haute = JouerS117(true, false, ("engage.seuil", 0.6));
        Assert.False(Tacle(haute, Course(haute, 5.0, 0.0)));
    }

    [Fact(DisplayName = "R284, seulement le défenseur de devant : « engage.seuil » à 0 (le seuil ne retient plus personne), B6 tacle A7 qui court vers lui à 5 m/s, pas A7 qui court en s'éloignant de lui à 5 m/s (B6 est derrière) ni de côté (A7 court à 90° de B6, produit scalaire nul)")]
    public void R284SeulementDeDevant()
    {
        Partie p = JouerS117(true, false, ("engage.seuil", 0.0));
        Assert.True(Tacle(p, Course(p, 5.0, 0.0)));
        Assert.False(Tacle(p, Course(p, -5.0, 0.0)));
        Assert.False(Tacle(p, Course(p, 0.0, 5.0)));
        Partie eteinte = JouerS117(false, false, ("engage.seuil", 0.0));
        Assert.False(Tacle(eteinte, Course(eteinte, 5.0, 0.0)));
    }

    [Fact(DisplayName = "R284, l'agressivité baisse « engage.seuil » comme elle baissait celui de R228 : « engage.seuil » à 0,7, B6 ne tacle pas (chance 0,55) ; avec une agressivité de 1, le seuil tombe à 0,5 (0,7 − 1 × « tacle.part_agressivite » 0,2) et il tacle")]
    public void R284GardeLAgressivite()
    {
        Partie p = JouerS117(true, false, ("engage.seuil", 0.7));
        PhotoDeLInstant photo = Course(p, 5.0, 0.0);
        Assert.Null(p.Decision.TacleSelonR80(photo, Vu(photo, "B", 6), Vu(photo, "A", 7)));
        Assert.Equal(0.2, Reglage("tacle.part_agressivite"), 9);
        Assert.NotNull(p.Decision.TacleSelonR80(photo, Vu(photo, "B", 6), Vu(photo, "A", 7), 1.0));
    }

    // ------------------------------------------------------------------ R285

    /// <summary>La cible décidée par B6, le désigné, sur la photo (repère du journal : mètres, origine au centre) : (x ; y) et son motif.</summary>
    private static (double X, double Y, string Motif) CibleDeB6(Partie p, PhotoDeLInstant photo)
    {
        Deplacement d = p.Decision.Decider(photo, Vu(photo, "B", 6), Hasard.Flux(1, "decision")).Deplacement;
        return (d.CibleX, d.CibleY, d.Motif!);
    }

    [Fact(DisplayName = "R285, le désigné cadre sur la trajectoire du porteur : S117 (pas 1), A7 court à 5 m/s à 45° de la ligne de but de B ; éteinte, B6 vise le point à 2 m de A7 sur la ligne qui va au centre de son but (but de B en (105 ; 0)) ; allumée, il vise le point à 2 m de A7 sur sa trajectoire ; le motif reste « cadrage »")]
    public void R285CadreSurLaTrajectoire()
    {
        Partie eteinte = JouerS117(false, false), allumee = JouerS117(false, true);
        double c = 5.0 / Math.Sqrt(2.0);
        PhotoDeLInstant photo = Course(allumee, c, c);
        JoueurVu a7 = Vu(photo, "A", 7);
        var (xe, ye, me) = CibleDeB6(eteinte, Course(eteinte, c, c));
        var (xa, ya, ma) = CibleDeB6(allumee, photo);
        _sortie.WriteLine($"A7 ({a7.X:F2} ; {a7.Y:F2}) ; cible éteinte ({xe:F3} ; {ye:F3}) {me} ; allumée ({xa:F3} ; {ya:F3}) {ma}");
        double distanceDuBut = Math.Sqrt(Math.Pow(52.5 - a7.X, 2) + Math.Pow(0.0 - a7.Y, 2));
        Assert.Equal("cadrage", me);
        Assert.Equal("cadrage", ma);
        Assert.Equal(a7.X + 2.0 * (52.5 - a7.X) / distanceDuBut, xe, 3);
        Assert.Equal(a7.Y + 2.0 * (0.0 - a7.Y) / distanceDuBut, ye, 3);
        Assert.Equal(a7.X + 2.0 * c / 5.0, xa, 3);
        Assert.Equal(a7.Y + 2.0 * c / 5.0, ya, 3);
        Assert.True(ya > ye + 1.0, "la cible allumée est sur la course de A7 (y croissant), pas sur la ligne du but");
    }

    [Fact(DisplayName = "R285, ce qui l'arrête : A7 qui court à 2,5 m/s (sous « axe.vitesse_min »), ou à 90° de la ligne du but (au-delà de « trajectoire.angle_max » 60°), ou en s'éloignant du but de B, ou « axe.vitesse_min » à 100 m/s, ou « trajectoire.angle_max » à 20° pour une course à 45° : la cible est celle d'éteinte")]
    public void R285CeQuiLArrete()
    {
        Partie eteinte = JouerS117(false, false), allumee = JouerS117(false, true);
        double c = 5.0 / Math.Sqrt(2.0);
        foreach ((string nom, double vx, double vy) in new[] { ("lent", 1.7, 1.7), ("à 90°", 0.0, 5.0), ("vers son propre but", -5.0, 0.0) })
        {
            var (xe, ye, _) = CibleDeB6(eteinte, Course(eteinte, vx, vy));
            var (xa, ya, _) = CibleDeB6(allumee, Course(allumee, vx, vy));
            Assert.True(xe == xa && ye == ya, $"{nom} : éteinte ({xe} ; {ye}), allumée ({xa} ; {ya})");
        }
        Partie lente = JouerS117(false, true, ("axe.vitesse_min", 100.0)), etroite = JouerS117(false, true, ("trajectoire.angle_max", 20.0));
        var (x0, y0, _) = CibleDeB6(eteinte, Course(eteinte, c, c));
        foreach (Partie p in new[] { lente, etroite })
        {
            var (x, y, _) = CibleDeB6(p, Course(p, c, c));
            Assert.True(x0 == x && y0 == y);
        }
    }

    [Fact(DisplayName = "R285, seulement pour cadrer : B6 désigné pour COUPER la ligne vers A8 (option « coupe_ligne », A8 comme partenaire X) garde, A7 courant à 45°, la même cible qu'éteinte (et pas la trajectoire de A7)")]
    public void R285SeulementPourCadrer()
    {
        Partie eteinte = JouerS117(false, false), allumee = JouerS117(false, true);
        double c = 5.0 / Math.Sqrt(2.0);
        PhotoDeLInstant Coupe(Partie p)
        {
            PhotoDeLInstant ph = Course(p, c, c);
            return ph with { DesignationDeB = ph.DesignationDeB! with { Option = DesignationDuDefenseur.CoupeLigne, NumeroDuPartenaireX = 8 } };
        }
        var (xe, ye, me) = CibleDeB6(eteinte, Coupe(eteinte));
        var (xa, ya, ma) = CibleDeB6(allumee, Coupe(allumee));
        _sortie.WriteLine($"coupe_ligne : éteinte ({xe:F3} ; {ye:F3}) {me}, allumée ({xa:F3} ; {ya:F3}) {ma}");
        Assert.Equal("coupe_ligne", me);
        Assert.Equal((xe, ye, me), (xa, ya, ma));
        // Une Décision neuve : la précédente a gardé la désignation modifiée.
        Partie neuve = JouerS117(false, true);
        var (xc, yc, _) = CibleDeB6(neuve, Course(neuve, c, c));
        Assert.NotEqual((xe, ye), (xc, yc));
    }

    [Fact(DisplayName = "R285, pas dans la zone de danger : A7 court à 45° à 23,5 m du centre du but de B (la bande d'entrée de R98 : « axe.distance_danger » 25 m, « axe.marge_entree » 3 m, h = 0,5) ; la cible de B6 est celle d'éteinte, R98 garde la main")]
    public void R285PasEnZoneDeDanger()
    {
        double c = 5.0 / Math.Sqrt(2.0);
        Assert.Equal(25.0, Reglage("axe.distance_danger"), 9);
        Assert.Equal(3.0, Reglage("axe.marge_entree"), 9);
        PhotoDeLInstant EnZone(Partie p)
        {
            PhotoDeLInstant ph = Course(p, c, c);
            return ph with
            {
                Joueurs = ph.Joueurs.Select(j =>
                    j.Equipe == "A" && j.Numero == 7 ? j with { X = 29.0, Y = 0.0 } :
                    j.Equipe == "B" && j.Numero == 6 ? j with { X = 30.4, Y = 0.0 } : j).ToList(),
                Ballon = ph.Ballon with { X = 29.0, Y = 0.0 },
            };
        }
        Partie eteinte = JouerS117(false, false), allumee = JouerS117(false, true);
        var (xe, ye, me) = CibleDeB6(eteinte, EnZone(eteinte));
        var (xa, ya, ma) = CibleDeB6(allumee, EnZone(allumee));
        _sortie.WriteLine($"en zone : éteinte ({xe:F3} ; {ye:F3}) {me}, allumée ({xa:F3} ; {ya:F3}) {ma}");
        Assert.Equal((xe, ye, me), (xa, ya, ma));
    }

    [Fact(DisplayName = "Lot 57, chaque règle n'agit que sur son point : R284 allumée seule ne change pas la cible de B6 (A7 à 45°) ; R285 allumée seule ne donne pas le tacle de B6 sur A7 qui court vers lui (chance 0,55, sous le 0,7 de R228)")]
    public void ChaqueRegleSeulementSonPoint()
    {
        Partie r284 = JouerS117(true, false), r285 = JouerS117(false, true), eteinte = JouerS117(false, false);
        double c = 5.0 / Math.Sqrt(2.0);
        Assert.Equal(CibleDeB6(eteinte, Course(eteinte, c, c)), CibleDeB6(r284, Course(r284, c, c)));
        Assert.False(Tacle(r285, Course(r285, 5.0, 0.0)));
    }

    // ------------------------------------------------------------------ les interrupteurs, les clés, le plan, les valeurs

    [Fact(DisplayName = "Lot 57, interrupteurs, matchs : la graine 42 éteinte garde l'empreinte d'avant le lot (6adb.4c65.52ef), la 18 aussi (6902.564c.223a) ; avec F (46 lots) la graine 1 garde ebe4.e6ed.25ba ; avec G (F + R276 + R277 + R282 + R283) elle garde 0d1f.71c5.7d19 ; G + R284 + R285 la change (e365.1390.1144)")]
    public void InterrupteurMatchs()
    {
        string Match(long graine, bool r284, bool r285, string[]? lots = null)
        {
            PreparationDuMatch preparation = PreparationDuMatch.Preparer(Depot.Racine, null, null);
            var moteur = (MoteurAgents)preparation.Moteur;
            if (lots != null) Interrupteurs.Appliquer(moteur, lots);
            moteur.AvecLeDefenseurDeDevantEngage = r284;
            moteur.AvecLeDefenseurCadreSurLaTrajectoire = r285;
            return ((Fin)JournalDuMatch.Jouer(moteur, preparation.Entree(graine, true)).Select(l => l.Ligne).Last()).Empreinte;
        }
        string[] f = LotsDeLEnsemble();
        string[] g = f.Concat(new[] { "r276-l-attente-ne-dure-pas", "r277-le-porteur-lance-garde-son-cap", "r282-le-receveur-lance-garde-sa-vitesse", "r283-la-reprise-part-deja-vers-l-avant" }).ToArray();
        Assert.Equal("6adb.4c65.52ef", Match(42, false, false));
        Assert.Equal("6902.564c.223a", Match(18, false, false));
        Assert.Equal("ebe4.e6ed.25ba", Match(1, false, false, f));
        Assert.Equal("0d1f.71c5.7d19", Match(1, false, false, g));
        Assert.Equal("e365.1390.1144", Match(1, true, true, g));
    }

    [Fact(DisplayName = "Lot 57, les clés « r284-le-defenseur-de-devant-engage » et « r285-le-defenseur-cadre-sur-la-trajectoire » allument chacune son interrupteur seul ; le plan « lot-57 » existe (4 configurations) ; les deux valeurs sont lues dans le fichier (0,5 ; 60°)")]
    public void Cles_Plan_Reglages()
    {
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Assert.False(m.AvecLeDefenseurDeDevantEngage);
        Assert.False(m.AvecLeDefenseurCadreSurLaTrajectoire);
        Interrupteurs.Appliquer(m, new[] { "r284-le-defenseur-de-devant-engage" });
        Assert.True(m.AvecLeDefenseurDeDevantEngage);
        Assert.False(m.AvecLeDefenseurCadreSurLaTrajectoire);
        var n = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Interrupteurs.Appliquer(n, new[] { "r285-le-defenseur-cadre-sur-la-trajectoire" });
        Assert.False(n.AvecLeDefenseurDeDevantEngage);
        Assert.True(n.AvecLeDefenseurCadreSurLaTrajectoire);
        Assert.False(n.AvecLaReprisePartDejaVersLAvant);
        Assert.Contains("lot-57", Plans.Noms);
        Assert.Equal(4, Plans.Construire("lot-57", Arguments.Lire("balayage", Array.Empty<string>(), new[] { "--lots" }, Array.Empty<string>()), PreparationDuMatch.Preparer(Depot.Racine, "agents", "base")).Count);
        Assert.Equal(new InterrupteursDuLot57(false, false), InterrupteursDuLot57.Eteints);
        Assert.Equal(new[] { "engage.seuil", "trajectoire.angle_max" }, InterrupteursDuLot57.ReglagesLusParLaDecision);
        Assert.All(InterrupteursDuLot57.ReglagesLusParLaDecision, nom => Assert.Contains(nom, NomsDesReglages.Tous));
        Assert.Equal(0.5, Reglage("engage.seuil"), 9);
        Assert.Equal(60.0, Reglage("trajectoire.angle_max"), 9);
    }

    [Theory(DisplayName = "Lot 57, les valeurs refusées : « engage.seuil » à −0,1 ou à 1,1, « trajectoire.angle_max » à −1 ou à 181 arrêtent le match avant de jouer, en français, en nommant la clé et le fichier")]
    [InlineData("engage.seuil", -0.1)]
    [InlineData("engage.seuil", 1.1)]
    [InlineData("trajectoire.angle_max", -1.0)]
    [InlineData("trajectoire.angle_max", 181.0)]
    public void ValeurRefusee(string cle, double valeur)
    {
        string racine = Depot.CopieDesDonnees();
        try
        {
            string chemin = Path.Combine(racine, "donnees", "situations", "s125.json");
            JsonObject o = JsonNode.Parse(File.ReadAllText(chemin))!.AsObject();
            o["reglages"] = new JsonObject { [cle] = valeur };
            File.WriteAllText(chemin, o.ToJsonString());
            var donnees = new DonneesDuJeu(racine);
            var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
            ErreurDEntree e = Assert.Throws<ErreurDEntree>(() => JournalDuMatch.Jouer(m, CommandeSituation.Entree(donnees, m, donnees.LireSituation("s125"), 1)).Select(l => l.Ligne).ToList());
            Assert.Contains(cle, e.Message);
            Assert.Contains("donnees/reglages/agents.json", e.Message);
        }
        finally
        {
            try { Directory.Delete(racine, recursive: true); } catch (IOException) { }
        }
    }
}
