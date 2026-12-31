using System.Globalization;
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
using Xunit.Abstractions;

namespace Jeu.Tests.Agents;

/// <summary>
/// Lot 58 « le ballon vite et haut ne se contrôle pas, et le geste qui suit n'est pas parfait » (R286 et R287 : Physique/LeLot58.cs).
/// Trois familles : (1) les lois seules, sur des nombres (<see cref="PhysiqueDuPas.DifficulteDuBallon"/>, <see cref="PhysiqueDuPas.PartDeLaDifficulteGardee"/>,
/// <see cref="PhysiqueDuPas.ChanceDuDefenseurAvecLaDifficulte"/>, <see cref="PhysiqueDuPas.FacteurDErreurAvecLaDifficulte"/>) ; (2) la Physique sur une scène « essai » écrite ici : A6, en (60 ; 0), fait une passe lobée sans erreur
/// vers A10, posté en (90 ; 0) (la scène S46 du banc du contrôle, 15 m/s à l'arrivée, ballon pris à 0,6 m du sol), et B4, figé à 1 m derrière le point de contact, le presse ; le premier contrôle de A10 a ses tirages imposés
/// (U = 0,5 : le contrôle réussit tant que la chance de rater reste sous 0,5) ; (3) les interrupteurs, les clés, le plan, les valeurs refusées. Les nombres de la scène viennent du journal (vitesse, hauteur, pression du contrôle),
/// jamais relevés à la main : le test recalcule la loi sur ces nombres.
/// </summary>
public class TestsDuLot58
{
    private readonly ITestOutputHelper _sortie;

    public TestsDuLot58(ITestOutputHelper sortie) => _sortie = sortie;

    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    private static string F(double x) => x.ToString("R", Invariant);

    private static string[] LotsDeLEnsemble() =>
        File.ReadAllText(Path.Combine(Depot.Racine, "..", "qualite", "balayage", "2026-12-23", "candidate-ensemble-2.txt")).Trim().Split(',');

    private static double Reglage(string nom)
    {
        ReglagesLus lus = new DonneesDuJeu(Depot.Racine).LireReglages("agents", NomsDesReglages.Tous);
        return lus.Valeurs.Single(v => v.Nom == nom).Valeur;
    }

    // ------------------------------------------------------------------ la scène

    /// <summary>Le point (repère du journal) où A10 va chercher le ballon lobé : un peu avant son point d'arrivée.</summary>
    private const double CibleX = -36.3;

    private sealed class DecisionDEssai : IDecision
    {
        private readonly Func<PhotoDeLInstant, JoueurVu, Intention> _intention;
        public DecisionDEssai(Func<PhotoDeLInstant, JoueurVu, Intention> intention) { _intention = intention; }
        public Intention Decider(PhotoDeLInstant photo, JoueurVu joueur, Hasard flux) => _intention(photo, joueur);
    }

    private static Intention Rester(JoueurVu j, Geste? geste = null) => new(new Deplacement(j.X, j.Y, 0.0, "placement"), geste);

    private static Geste Dribbler(int adversaire, params double[] tirages) =>
        new("DRIBBLER", Valeur.Objet(new[] { new Champ("adversaire", Valeur.De(adversaire)) }), PhysiqueDuPas.ErreurImposee, tirages);

    private static Geste Tirer(double y, double h, params double[] tirages) =>
        new("TIRER", Valeur.Objet(new[]
        {
            new Champ("vise_but", Valeur.Liste(new[] { Valeur.Reel(y), Valeur.Reel(h) })),
            new Champ("vitesse", Valeur.Nul),
        }), PhysiqueDuPas.ErreurImposee, tirages);

    /// <summary>Une partie de la scène : les lignes du journal, les photos (une par pas) et l'empreinte.</summary>
    private sealed record Partie(List<LigneDuJournal> Lignes, SortedDictionary<long, PhotoDeLInstant> Photos, EntreeDuMatch Entree)
    {
        public Evenement[] Evenements => Lignes.OfType<Evenement>().ToArray();
        public string Empreinte => ((Fin)Lignes[^1]).Empreinte;
        public Evenement Controle => Evenements.First(e => e.Genre == "controle" && e.Joueur == 10);
        public double Nombre(Evenement e, string champ) => double.Parse(e.ChampPropre(champ)!.EnJson().Trim('"'), Invariant);
        public string Texte(Evenement e, string champ) => e.ChampPropre(champ)!.EnJson().Trim('"');
    }

    /// <summary>
    /// La scène, jouée par le moteur avec les interrupteurs du lot donnés. « geste » : ce que A10 tente à chaque pas où il tient le ballon (rien : il reste) ; « reglages » : des réglages de la situation ;
    /// « presse » : B4 est posté à 1 m derrière le contact ; « u » : le tirage U du premier contrôle (z = 0).
    /// </summary>
    private static Partie Jouer(bool r286, bool r287, bool presse = true, double u = 0.5, string trajectoire = "lobee", bool centre = false, double posteB4 = 14.7, Func<JoueurVu, long, Geste?>? geste = null, int duree = 60, long graine = 1,
        params (string Nom, double Valeur)[] reglages)
    {
        string racine = Depot.CopieDesDonnees();
        try
        {
            string r = reglages.Length == 0 ? "" : ", \"reglages\": { " + string.Join(", ", reglages.Select(g => $"\"{g.Nom}\": {F(g.Valeur)}")) + " }";
            File.WriteAllText(Path.Combine(racine, "donnees", "situations", "essai.json"),
                "{ \"version_format\": 1, \"format\": \"situation-de-test\", \"nom\": \"essai\", \"moteur\": \"agents\", \"description\": \"Situation écrite par un test du lot 58.\"" + r + ", " +
                $"\"tirages_du_premier_controle\": [{F(u)}, 0.0], " +
                "\"equipes\": { \"A\": { \"equipe\": \"equipe-a\", \"tactique\": \"base-442\" }, \"B\": { \"equipe\": \"equipe-b\", \"tactique\": \"base-442\" } }, " +
                $"\"terrain\": {{ \"longueur\": 105, \"largeur\": 68 }}, \"duree\": {duree}, \"possession\": \"A\", " +
                "\"ballon\": { \"etat\": \"tenu\", \"porteur\": { \"equipe\": \"A\", \"numero\": 6 }, \"position\": null, \"hauteur\": 0, \"vitesse\": [0, 0, 0], \"remise\": null }, " +
                "\"joueurs\": [ " +
                "{ \"equipe\": \"A\", \"numero\": 6, \"statut\": \"force_puis_fige\", \"position\": [45, 0], \"poste\": null, \"vitesse\": [0, 0], \"cible\": null, \"allure\": null, " +
                (centre
                    ? "\"geste\": { \"nom\": \"CENTRER\", \"parametres\": { \"point_vise\": [15, 0] }, \"erreur\": \"sans_erreur\", \"tirages\": null }, \"attributs\": {} }, "
                    : "\"geste\": { \"nom\": \"PASSER\", \"parametres\": { \"point_vise\": [15, 0], \"partenaire\": 10, \"trajectoire\": \"" + trajectoire + "\", \"vitesse\": null }, \"erreur\": \"sans_erreur\", \"tirages\": null }, \"attributs\": {} }, ") +
                "{ \"equipe\": \"A\", \"numero\": 10, \"statut\": \"libre\", \"position\": null, \"poste\": [17, 0], \"vitesse\": [0, 0], \"cible\": null, \"allure\": null, \"geste\": null, \"attributs\": {} }" +
                (presse ? ", { \"equipe\": \"B\", \"numero\": 4, \"statut\": \"libre\", \"position\": null, \"poste\": [" + F(posteB4) + ", 0], \"vitesse\": [0, 0], \"cible\": null, \"allure\": null, \"geste\": null, \"attributs\": {} }" : "") +
                " ], \"deplacements\": [], \"affichage\": { \"pastille\": null, \"hauteur_du_ballon\": true } }");
            var donnees = new DonneesDuJeu(racine);
            var photos = new SortedDictionary<long, PhotoDeLInstant>();
            var decision = new DecisionDEssai((photo, j) =>
            {
                photos[photo.Pas] = photo;
                if (j.Equipe == "A" && j.Numero == 10 && !photo.EstPorteur(j) && photo.Ballon.Etat != BallonSurLeTerrain.Tenu)
                    return new Intention(new Deplacement(CibleX, 0.0, 1.0, "placement"), null);
                return Rester(j, photo.EstPorteur(j) ? geste?.Invoke(j, photo.Pas) : null);
            });
            var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus, decision)
            {
                SansJeuDeTete = true,
                AvecLeBallonViteEtHautNeSeControlePas = r286, AvecLeGesteSuivantNEstPasParfait = r287,
            };
            EntreeDuMatch entree = CommandeSituation.Entree(donnees, m, donnees.LireSituation("essai"), graine);
            return new Partie(JournalDuMatch.Jouer(m, entree).Select(l => l.Ligne).ToList(), photos, entree);
        }
        finally
        {
            try { Directory.Delete(racine, recursive: true); } catch (IOException) { }
        }
    }

    private static Partie JouerLeCorner(bool r286, bool r287)
    {
        string racine = Depot.CopieDesDonnees();
        try
        {
            string chemin = Path.Combine(racine, "donnees", "situations", "s154.json");
            JsonObject o = JsonNode.Parse(File.ReadAllText(chemin))!.AsObject();
            foreach (JsonNode? j in o["joueurs"]!.AsArray())
                if (j!["equipe"]!.GetValue<string>() == "A" && j["numero"]!.GetValue<int>() == 9) j["position"] = new JsonArray(60, 25);
            o["tirages_du_premier_controle"] = new JsonArray(0.5, 0.0);
            File.WriteAllText(chemin, o.ToJsonString());
            var donnees = new DonneesDuJeu(racine);
            var photos = new SortedDictionary<long, PhotoDeLInstant>();
            var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus, null, p => { photos[p.Pas] = p; return null!; })
            {
                SansDuelAerien = true, SansPointDeTete = true, SansTeteSansDuel = true,
                AvecLeBallonViteEtHautNeSeControlePas = r286, AvecLeGesteSuivantNEstPasParfait = r287,
            };
            EntreeDuMatch entree = CommandeSituation.Entree(donnees, m, donnees.LireSituation("s154"), 1);
            return new Partie(JournalDuMatch.Jouer(m, entree).Select(l => l.Ligne).ToList(), photos, entree);
        }
        finally
        {
            try { Directory.Delete(racine, recursive: true); } catch (IOException) { }
        }
    }

    // ------------------------------------------------------------------ outils de lecture

    private static string Resume(Evenement e) => $"{e.Pas} {e.Genre} {e.Joueur} {e.Issue} " + string.Join(" ", e.ChampsPropres.Select(c => c.Nom + "=" + c.Valeur.EnJson()));

    private static Evenement PremierControle(Partie p) => p.Evenements.First(e => e.Genre == "controle");

    private static Evenement Duel(Partie p) => p.Evenements.First(e => e.Genre == "duel");

    private static Evenement TirDe(Partie p, int numero) => p.Evenements.First(e => e.Genre == "tir" && e.Joueur == numero);

    private static double Rebond => Reglage("controle.hauteur_rebond");

    /// <summary>La difficulté D du ballon d'un contrôle, recalculée sur les nombres écrits au journal (la loi du lot, hors corner).</summary>
    private static double DDuControle(Partie p, Evenement c, double vMin = 10.0, double vPleine = 15.0) =>
        PhysiqueDuPas.DifficulteDuBallon(p.Nombre(c, "vitesse"), p.Nombre(c, "hauteur"), Rebond, p.Nombre(c, "pression"), false, vMin, vPleine);

    // ------------------------------------------------------------------ les lois seules

    [Fact(DisplayName = "R286, la difficulté du ballon, fonction seule : corner centré, 1 quelle que soit la vitesse, la hauteur et la pression ; ballon à 0,2 m ou moins (« controle.hauteur_rebond ») : 0 ; ballon en l'air à 10 m/s (« vitesse_min ») : 0 ; à 12,5 m/s : 0,5 × la pression ; à 15 m/s ou plus : la pression ; pression hors de 0 à 1 bornée ; vitesse_pleine ≤ vitesse_min : tout ou rien")]
    public void R286_LaDifficulte()
    {
        const double rebond = 0.2;
        Assert.Equal(1.0, PhysiqueDuPas.DifficulteDuBallon(0.0, 0.0, rebond, 0.0, true, 10.0, 15.0));
        Assert.Equal(1.0, PhysiqueDuPas.DifficulteDuBallon(30.0, 3.0, rebond, 1.0, true, 10.0, 15.0));
        Assert.Equal(0.0, PhysiqueDuPas.DifficulteDuBallon(30.0, 0.2, rebond, 1.0, false, 10.0, 15.0));
        Assert.Equal(0.0, PhysiqueDuPas.DifficulteDuBallon(30.0, 0.0, rebond, 1.0, false, 10.0, 15.0));
        Assert.Equal(0.0, PhysiqueDuPas.DifficulteDuBallon(10.0, 1.0, rebond, 1.0, false, 10.0, 15.0));
        Assert.Equal(0.0, PhysiqueDuPas.DifficulteDuBallon(4.0, 1.0, rebond, 1.0, false, 10.0, 15.0));
        Assert.Equal(0.5, PhysiqueDuPas.DifficulteDuBallon(12.5, 1.0, rebond, 1.0, false, 10.0, 15.0), 12);
        Assert.Equal(0.25, PhysiqueDuPas.DifficulteDuBallon(12.5, 1.0, rebond, 0.5, false, 10.0, 15.0), 12);
        Assert.Equal(0.0, PhysiqueDuPas.DifficulteDuBallon(15.0, 0.6, rebond, 0.0, false, 10.0, 15.0));
        Assert.Equal(0.7, PhysiqueDuPas.DifficulteDuBallon(15.0, 0.6, rebond, 0.7, false, 10.0, 15.0), 12);
        Assert.Equal(0.7, PhysiqueDuPas.DifficulteDuBallon(40.0, 0.21, rebond, 0.7, false, 10.0, 15.0), 12);
        Assert.Equal(1.0, PhysiqueDuPas.DifficulteDuBallon(15.0, 0.6, rebond, 3.0, false, 10.0, 15.0), 12);
        Assert.Equal(0.0, PhysiqueDuPas.DifficulteDuBallon(15.0, 0.6, rebond, -1.0, false, 10.0, 15.0), 12);
        // Bornes confondues : un ballon plus lent que la borne ne gêne pas, un ballon aussi rapide ou plus gêne tout.
        Assert.Equal(0.0, PhysiqueDuPas.DifficulteDuBallon(9.9, 1.0, rebond, 1.0, false, 10.0, 10.0));
        Assert.Equal(1.0, PhysiqueDuPas.DifficulteDuBallon(10.0, 1.0, rebond, 1.0, false, 10.0, 10.0));
    }

    private static PhysiqueDuPas PhysiqueDuDepot()
    {
        var donnees = new DonneesDuJeu(Depot.Racine);
        return new PhysiqueDuPas(new LecteurDeReglages(CommandeSituation.Entree(donnees, new MoteurAgents(Moteurs.ReglagesTactiquesNonLus), donnees.LireSituation("s44"), 1).ReglagesMoteur));
    }

    [Fact(DisplayName = "R286, la chance de rater, fonction seule : q' = q + (1 − q) × part_max × D ; D nul ou part_max nulle : la chance de R59 telle quelle, cause comprise ; plafonnée à 0,95 (1 − « bornes.probabilite_min ») ; la cause devient « ballon_dur » quand l'ajout dépasse q, et reste celle de R59 sinon")]
    public void R286_LaChance()
    {
        PhysiqueDuPas physique = PhysiqueDuDepot();
        var q = new PhysiqueDuPas.ChanceDeRater(0.0938, 0.0938, 0.0, 5.0, 1.25, 3.0, "hauteur");
        PhysiqueDuPas.ChanceDeRater a = physique.AvecLeBallonDur(q, 1.0, 0.9);
        Assert.Equal(0.0938 + (1.0 - 0.0938) * 0.9, a.Q, 12);
        Assert.Equal((PhysiqueDuPas.CauseBallonDur, 0.0938, 5.0, 1.25, 3.0), (a.Cause, a.QGeste, a.H, a.V, a.P));
        Assert.Equal(0.0938 + (1.0 - 0.0938) * 0.9 * 0.5, physique.AvecLeBallonDur(q, 0.5, 0.9).Q, 12);
        // D nul, D négatif ou part_max nulle : rien, au bit près.
        Assert.Equal(q, physique.AvecLeBallonDur(q, 0.0, 0.9));
        Assert.Equal(q, physique.AvecLeBallonDur(q, -0.3, 0.9));
        Assert.Equal(q, physique.AvecLeBallonDur(q, 1.0, 0.0));
        // Plafond : part_max 1 et D 1 donneraient 1 ; le plafond est 1 − 0,05.
        Assert.Equal(0.95, physique.AvecLeBallonDur(q, 1.0, 1.0).Q, 12);
        // La cause : un ajout de 0,0453 (D 0,5 × part_max 0,1 × 0,9062) ne dépasse pas q = 0,0938 : la cause de R59 reste ; un ajout plus grand que q la change.
        Assert.Equal("hauteur", physique.AvecLeBallonDur(q, 0.5, 0.1).Cause);
        Assert.Equal(PhysiqueDuPas.CauseBallonDur, physique.AvecLeBallonDur(q, 0.5, 0.3).Cause);
    }

    [Fact(DisplayName = "R287, ce que le receveur garde, fonction seule : D' × (1 − pas écoulés / durée) de 0 à durée − 1 pas écoulés (20 pas : 1, 0,95, 0,5 puis 0,05) ; 0 au pas « durée », avant le contrôle (écoulés négatifs) et pour D' nul")]
    public void R287_CeQuiEstGarde()
    {
        Assert.Equal(1.0, PhysiqueDuPas.PartDeLaDifficulteGardee(1.0, 0, 20), 12);
        Assert.Equal(0.95, PhysiqueDuPas.PartDeLaDifficulteGardee(1.0, 1, 20), 12);
        Assert.Equal(0.25, PhysiqueDuPas.PartDeLaDifficulteGardee(0.5, 10, 20), 12);
        Assert.Equal(0.05, PhysiqueDuPas.PartDeLaDifficulteGardee(1.0, 19, 20), 12);
        Assert.Equal(0.0, PhysiqueDuPas.PartDeLaDifficulteGardee(1.0, 20, 20));
        Assert.Equal(0.0, PhysiqueDuPas.PartDeLaDifficulteGardee(1.0, 99, 20));
        Assert.Equal(0.0, PhysiqueDuPas.PartDeLaDifficulteGardee(1.0, -1, 20));
        Assert.Equal(0.0, PhysiqueDuPas.PartDeLaDifficulteGardee(0.0, 3, 20));
        Assert.Equal(0.0, PhysiqueDuPas.PartDeLaDifficulteGardee(-0.4, 3, 20));
    }

    [Fact(DisplayName = "R287, les deux effets, fonctions seules : la chance du défenseur c + (1 − c) × part_dribble × D' (c 0,35, D' 0,8, part 0,5 : 0,35 + 0,65 × 0,4 = 0,61) ; l'erreur du tir × (1 + part_tir × D') (1 + 1 × 0,8 = 1,8) ; D' nul : c et 1 tels quels ; part nulle : rien")]
    public void R287_LesDeuxEffets()
    {
        Assert.Equal(0.61, PhysiqueDuPas.ChanceDuDefenseurAvecLaDifficulte(0.35, 0.8, 0.5), 12);
        Assert.Equal(0.35, PhysiqueDuPas.ChanceDuDefenseurAvecLaDifficulte(0.35, 0.0, 0.5));
        Assert.Equal(0.35, PhysiqueDuPas.ChanceDuDefenseurAvecLaDifficulte(0.35, 0.8, 0.0));
        Assert.Equal(1.0, PhysiqueDuPas.ChanceDuDefenseurAvecLaDifficulte(0.35, 1.0, 1.0), 12);
        Assert.Equal(1.8, PhysiqueDuPas.FacteurDErreurAvecLaDifficulte(0.8, 1.0), 12);
        Assert.Equal(1.0, PhysiqueDuPas.FacteurDErreurAvecLaDifficulte(0.0, 1.0));
        Assert.Equal(1.0, PhysiqueDuPas.FacteurDErreurAvecLaDifficulte(0.8, 0.0));
        Assert.Equal(1.4, PhysiqueDuPas.FacteurDErreurAvecLaDifficulte(0.8, 0.5), 12);
    }

    // ------------------------------------------------------------------ R286 sur la scène

    [Fact(DisplayName = "R286, la scène : A6 lobe à 15 m/s vers A10, B4 presse (pression 1,0), B4 prend le ballon à 0,63 m du sol. Éteinte : contrôle réussi, chance de rater 0,0938 (cause « hauteur »), passe « interceptee » ; allumée : contrôle raté, cause « ballon_dur », chance q + (1 − q) × 0,9 × D avec D = 1 recalculé sur le journal, passe « contree », A10 reprend le ballon libre (contrôle réussi au pas suivant)")]
    public void R286_BallonViteEtHautSousPression()
    {
        Partie eteinte = Jouer(false, false), allumee = Jouer(true, false);
        Evenement e = PremierControle(eteinte), a = PremierControle(allumee);
        Assert.Equal((4, 20L, "reussi", "hauteur"), (e.Joueur!.Value, e.Pas, e.Issue, eteinte.Texte(e, "cause")));
        Assert.Equal(0.0938, eteinte.Nombre(e, "chance_rate"), 4);
        Assert.Equal((4, 20L, "rate", PhysiqueDuPas.CauseBallonDur), (a.Joueur!.Value, a.Pas, a.Issue, allumee.Texte(a, "cause")));
        double d = DDuControle(allumee, a);
        Assert.Equal(1.0, d, 4);
        double q = eteinte.Nombre(e, "chance_rate");
        Assert.Equal(q + (1.0 - q) * 0.9 * d, allumee.Nombre(a, "chance_rate"), 3);
        Assert.Equal(("interceptee", "contree"), (eteinte.Evenements.First(x => x.Genre == "passe").Issue, allumee.Evenements.First(x => x.Genre == "passe").Issue));
        Evenement reprise = allumee.Evenements.First(x => x.Genre == "controle" && x.Joueur == 10);
        Assert.Equal((21L, "reussi"), (reprise.Pas, reprise.Issue));
        Assert.NotEqual(eteinte.Empreinte, allumee.Empreinte);
    }

    [Fact(DisplayName = "R286, la difficulté entre les bornes : « controle_dur.vitesse_min » 5 et « vitesse_pleine » 25 font D = 0,5 × la pression pour le ballon à 15 m/s ; la chance de rater est q + (1 − q) × 0,9 × D ; avec « part_max » 0,05 l'ajout (0,0227) ne dépasse pas q (0,0938) : la cause reste « hauteur »")]
    public void R286_EntreLesBornes()
    {
        Partie eteinte = Jouer(false, false), p = Jouer(true, false, reglages: new[] { ("controle_dur.vitesse_min", 5.0), ("controle_dur.vitesse_pleine", 25.0) });
        Evenement c = PremierControle(p);
        double d = DDuControle(p, c, 5.0, 25.0), q = eteinte.Nombre(PremierControle(eteinte), "chance_rate");
        Assert.Equal(0.5 * p.Nombre(c, "pression"), d, 4);
        Assert.Equal(q + (1.0 - q) * 0.9 * d, p.Nombre(c, "chance_rate"), 3);
        Assert.Equal(PhysiqueDuPas.CauseBallonDur, p.Texte(c, "cause"));
        Partie faible = Jouer(true, false, reglages: new[] { ("controle_dur.part_max", 0.05) });
        Evenement f = PremierControle(faible);
        Assert.Equal(q + (1.0 - q) * 0.05 * 1.0, faible.Nombre(f, "chance_rate"), 3);
        Assert.Equal(("reussi", "hauteur"), (f.Issue, faible.Texte(f, "cause")));
    }

    [Fact(DisplayName = "R286, un centre du jeu n'est pas un corner : A6 centre (CENTRER) vers A10 sous la pression de B4, « controle_dur.vitesse_pleine » à 25 : D = (15 − 10) / (25 − 10) × la pression = un tiers (pas 1), la chance de rater est q + (1 − q) × 0,9 × D = 0,3656 (le corner ferait 0,9094) ; la passe au sol, elle, n'est pas touchée")]
    public void R286_UnCentreDuJeuNEstPasUnCorner()
    {
        var reglages = new[] { ("controle_dur.vitesse_pleine", 25.0) };
        Partie eteinte = Jouer(false, false, centre: true, reglages: reglages), allumee = Jouer(true, false, centre: true, reglages: reglages);
        Evenement e = PremierControle(eteinte), a = PremierControle(allumee);
        Assert.Equal("centre", eteinte.Evenements.First(x => x.Genre == "centre").Genre);
        double q = eteinte.Nombre(e, "chance_rate"), d = DDuControle(allumee, a, 10.0, 25.0);
        Assert.Equal(allumee.Nombre(a, "pression") / 3.0, d, 3);
        Assert.Equal(q + (1.0 - q) * 0.9 * d, allumee.Nombre(a, "chance_rate"), 3);
        Assert.InRange(allumee.Nombre(a, "chance_rate"), 0.3, 0.45);
    }

    [Fact(DisplayName = "R286, ce qui l'arrête : sans pression (B4 absent, D = 0), avec « controle_dur.part_max » à 0, ou pour une passe au sol (ballon à 0 m, sous « controle.hauteur_rebond »), la chance de rater et l'empreinte sont celles de la règle éteinte, au bit près ; « controle_dur.vitesse_min » à 20 (ballon à 15 m/s plus lent que la borne) aussi")]
    public void R286_CeQuiLArrete()
    {
        foreach ((string nom, Func<bool, Partie> jouer) in new (string, Func<bool, Partie>)[]
        {
            ("sans pression", r => Jouer(r, false, presse: false)),
            ("part_max 0", r => Jouer(r, false, reglages: new[] { ("controle_dur.part_max", 0.0) })),
            ("passe au sol", r => Jouer(r, false, trajectoire: "sol")),
            ("ballon plus lent que la borne", r => Jouer(r, false, reglages: new[] { ("controle_dur.vitesse_min", 20.0), ("controle_dur.vitesse_pleine", 25.0) })),
        })
        {
            Partie eteinte = jouer(false), allumee = jouer(true);
            Assert.True(eteinte.Empreinte == allumee.Empreinte, nom + " : l'empreinte change");
            Assert.Equal(Resume(PremierControle(eteinte)), Resume(PremierControle(allumee)));
        }
    }

    [Fact(DisplayName = "R286, le corner (S154 : A7 tire le corner, le premier contact est celui de B5 à 15 m/s, 0,71 m, pression 0,92) : éteinte, B5 contrôle (chance de rater 0,0886, cause « hauteur ») ; allumée, la difficulté d'un corner est 1 (pas la pression 0,92) : chance 0,0886 + 0,9114 × 0,9 = 0,9089, contrôle raté, cause « ballon_dur » ; A8 reprend le ballon libre ; le contrôle suivant (A9, ballon au sol) n'est pas touché (0,005)")]
    public void R286_LeCorner()
    {
        Partie eteinte = JouerLeCorner(false, false), allumee = JouerLeCorner(true, false);
        Evenement e = eteinte.Evenements.First(x => x.Genre == "controle"), a = allumee.Evenements.First(x => x.Genre == "controle");
        Assert.Equal((163L, 5, "reussi", "hauteur"), (e.Pas, e.Joueur!.Value, e.Issue, eteinte.Texte(e, "cause")));
        Assert.Equal((163L, 5, "rate", PhysiqueDuPas.CauseBallonDur), (a.Pas, a.Joueur!.Value, a.Issue, allumee.Texte(a, "cause")));
        double q = eteinte.Nombre(e, "chance_rate"), pression = allumee.Nombre(a, "pression");
        Assert.InRange(pression, 0.9, 0.95);
        Assert.Equal(q + (1.0 - q) * 0.9, allumee.Nombre(a, "chance_rate"), 3);
        Assert.True(Math.Abs(allumee.Nombre(a, "chance_rate") - (q + (1.0 - q) * 0.9 * pression)) > 0.05, "le corner doit valoir 1, pas la pression");
        Evenement reprise = allumee.Evenements.First(x => x.Genre == "controle" && x.Joueur == 8);
        Assert.Equal((164L, "A", "reussi"), (reprise.Pas, reprise.Equipe, reprise.Issue));
        Evenement suivant = allumee.Evenements.First(x => x.Genre == "controle" && x.Joueur == 9);
        Assert.Equal((0.005, "aucune"), (allumee.Nombre(suivant, "chance_rate"), allumee.Texte(suivant, "cause")));
    }

    // ------------------------------------------------------------------ R287 sur la scène

    /// <summary>
    /// Le duel de B4 qui dribble A10 au pas « pasDuDribble » (le premier pas où il tient le ballon, quand 0), avec R287 allumée ou non et le tirage imposé « u ».
    /// </summary>
    private static Partie Dribble(bool r287, double u, long pasDuDribble = 0, string trajectoire = "lobee", double posteB4 = 14.7, params (string Nom, double Valeur)[] reglages) =>
        Jouer(false, r287, trajectoire: trajectoire, posteB4: posteB4, geste: (j, pas) => j.Equipe == "B" && pas >= pasDuDribble ? Dribbler(10, u) : null, reglages: reglages);

    /// <summary>La chance du défenseur c (la formule de R83 sur la photo du pas d'avant le duel : la Décision a vu cette photo, le duel se joue au pas suivant) et celle de R287 c' (D' = le plus grand de D et part_lobee × p, pondéré par ce qui reste).</summary>
    private static (double C, double CPrime, long Ecoules) Chances(Partie p, double vMin = 10.0, double vPleine = 15.0, double partLobee = 0.5, double partDribble = 0.5, long duree = 20)
    {
        Evenement c = PremierControle(p), duel = Duel(p);
        PhotoDeLInstant photo = p.Photos[duel.Pas - 1];
        JoueurVu porteur = photo.Joueurs.Single(j => j.Equipe == "B" && j.Numero == 4), defenseur = photo.Joueurs.Single(j => j.Equipe == "A" && j.Numero == 10);
        double chance = new ChanceDuDuelAuSol(new LecteurDeReglages(p.Entree.ReglagesMoteur)).Estimer(photo, porteur, defenseur).ChanceDuDefenseur;
        double d = DDuControle(p, c, vMin, vPleine), dPrime = Math.Max(d, partLobee * p.Nombre(c, "pression"));
        long ecoules = duel.Pas - c.Pas;
        return (chance, PhysiqueDuPas.ChanceDuDefenseurAvecLaDifficulte(chance, PhysiqueDuPas.PartDeLaDifficulteGardee(dPrime, ecoules, duree), partDribble), ecoules);
    }

    [Fact(DisplayName = "R287, le duel : B4 contrôle le lob à 15 m/s sous pression 1,0 (D = 1) puis dribble A10 un pas après (D' × 0,95), c = 0,5. Le tirage imposé juste au-dessous de c' (c' lu par les lois sur la formule de R83 et le journal) : éteinte, B4 passe (« defenseur_elimine ») ; allumée, A10 gagne le ballon (« ballon_gagne ») ; juste au-dessus de c' : B4 passe dans les deux cas")]
    public void R287_LeDuel()
    {
        Partie sonde = Dribble(false, 0.5);
        (double c, double cPrime, long ecoules) = Chances(sonde);
        _sortie.WriteLine($"c = {c:F4}, c' = {cPrime:F4}, pas écoulés = {ecoules}");
        Assert.Equal(1L, ecoules);
        Assert.Equal(0.5, c, 4);
        Assert.True(cPrime > c + 0.2, "c' doit dépasser c de presque la moitié de ce qui manque");
        Assert.Equal(c + (1.0 - c) * 0.5 * 0.95, cPrime, 3);
        Assert.Equal("defenseur_elimine", Duel(Dribble(false, cPrime - 0.001)).Issue);
        Assert.Equal("ballon_gagne", Duel(Dribble(true, cPrime - 0.001)).Issue);
        Assert.Equal("defenseur_elimine", Duel(Dribble(true, cPrime + 0.001)).Issue);
        Assert.Equal("defenseur_elimine", Duel(Dribble(false, cPrime + 0.001)).Issue);
        // Juste au-dessus de c : éteinte rien de changé, allumée le duel bascule.
        Assert.Equal("defenseur_elimine", Duel(Dribble(false, c + 0.01)).Issue);
        Assert.Equal("ballon_gagne", Duel(Dribble(true, c + 0.01)).Issue);
    }

    [Fact(DisplayName = "R287, la difficulté du ballon lobé : « controle_dur.vitesse_pleine » à 100 rend D faible (0,06 × la pression) ; le contrôle d'un ballon venu d'une passe lobée vaut alors « controle_suite.part_lobee » × p = 0,5 (le plus grand des deux) ; avec part_lobee à 0, D' = D et le duel ne bascule plus au tirage de la scène précédente")]
    public void R287_LaPartDuBallonLobe()
    {
        var reglages = new[] { ("controle_dur.vitesse_pleine", 100.0) };
        Partie sonde = Dribble(false, 0.5, reglages: reglages);
        (_, double cPrime, _) = Chances(sonde, vPleine: 100.0);
        double cSansLob = Chances(sonde, vPleine: 100.0, partLobee: 0.0).CPrime;
        Assert.True(cPrime > cSansLob + 0.1, "la part « lobée » doit peser plus que la difficulté du ballon");
        Assert.Equal("ballon_gagne", Duel(Dribble(true, cPrime - 0.001, reglages: reglages)).Issue);
        Assert.Equal("defenseur_elimine", Duel(Dribble(true, cPrime + 0.001, reglages: reglages)).Issue);
        // part_lobee à 0 : D' = D = 0,06 × p, c' = cSansLob (bien plus bas) ; le tirage de c'(lobée) − 0,001 est au-dessus : B4 passe.
        var sansLob = new[] { ("controle_dur.vitesse_pleine", 100.0), ("controle_suite.part_lobee", 0.0) };
        Assert.Equal("defenseur_elimine", Duel(Dribble(true, cPrime - 0.001, reglages: sansLob)).Issue);
        Assert.Equal("ballon_gagne", Duel(Dribble(true, cSansLob - 0.001, reglages: sansLob)).Issue);
    }

    [Fact(DisplayName = "R287, ce que le temps efface : le dribble de B4 décidé au pas 28 (le duel est au pas 29, 9 pas après le contrôle) garde 0,55 de D' ; avec « controle_suite.duree » à 5 (9 ≥ 5) il ne garde rien : au tirage c + 0,01, allumée avec durée 20, A10 gagne le ballon ; allumée avec durée 5, B4 passe comme éteinte")]
    public void R287_LeTempsEfface()
    {
        Partie sonde = Dribble(false, 0.5, 28);
        (double c, double cPrime, long ecoules) = Chances(sonde);
        Assert.Equal((29L, 9L), (Duel(sonde).Pas, ecoules));
        Assert.Equal(c + (1.0 - c) * 0.5 * 0.55, cPrime, 3);
        double u = c + 0.01;
        Assert.Equal("defenseur_elimine", Duel(Dribble(false, u, 28)).Issue);
        Assert.Equal("ballon_gagne", Duel(Dribble(true, u, 28)).Issue);
        Partie courte = Dribble(true, u, 28, reglages: new[] { ("controle_suite.duree", 5.0) });
        Assert.Equal("defenseur_elimine", Duel(courte).Issue);
        Assert.Equal(Dribble(false, u, 28).Empreinte, courte.Empreinte);
        // La limite : 9 pas écoulés, durée 9 → plus rien (le pas « durée » n'est plus dans la fenêtre) ; durée 10 → il reste 0,1 de D', c' = c + (1 − c) × 0,5 × 0,1 (= c + 0,025 > u) : A10 gagne.
        Assert.Equal("defenseur_elimine", Duel(Dribble(true, u, 28, reglages: new[] { ("controle_suite.duree", 9.0) })).Issue);
        Assert.Equal("ballon_gagne", Duel(Dribble(true, u, 28, reglages: new[] { ("controle_suite.duree", 10.0) })).Issue);
    }

    [Fact(DisplayName = "R287, ce qui l'arrête : « controle_suite.part_dribble » à 0, une passe au sol (B4 sous pression, ballon à 0 m, pas de lob) laissent le duel, l'issue et l'empreinte de la règle éteinte, au tirage c + 0,01")]
    public void R287_CeQuiLArrete()
    {
        double c = Chances(Dribble(false, 0.5)).C;
        double u = c + 0.01;
        Partie eteinte = Dribble(false, u);
        Partie sansPart = Dribble(true, u, reglages: new[] { ("controle_suite.part_dribble", 0.0) });
        Assert.Equal((eteinte.Empreinte, "defenseur_elimine"), (sansPart.Empreinte, Duel(sansPart).Issue));
        // Une passe au sol interceptée par B4 à 11,6 m/s sous pression 0,64 (B4 posté en u = 21) : D = 0 (ballon à 0 m) et ce n'est pas un ballon lobé : rien n'est gardé, même au tirage c + 0,01.
        Partie sol = Dribble(false, 0.5, trajectoire: "sol", posteB4: 21.0);
        Evenement controleSol = PremierControle(sol);
        Assert.Equal((4, 0.0), (controleSol.Joueur!.Value, sol.Nombre(controleSol, "hauteur")));
        Assert.InRange(sol.Nombre(controleSol, "pression"), 0.5, 0.8);
        double cSol = Chances(sol).C, uSol = cSol + 0.01;
        Partie solEteinte = Dribble(false, uSol, trajectoire: "sol", posteB4: 21.0), solAllumee = Dribble(true, uSol, trajectoire: "sol", posteB4: 21.0);
        Assert.Equal((solEteinte.Empreinte, "defenseur_elimine"), (solAllumee.Empreinte, Duel(solAllumee).Issue));
    }

    [Fact(DisplayName = "R287, le tir : B4 tire (erreur imposée z1 = 1, z2 = 0) un pas après son contrôle ; le franchissement s'écarte de la visée de 1 + « controle_suite.part_tir » × D' (D' 0,95 : × 1,95, à 4 % près) de plus qu'éteinte ; « part_tir » à 0, ou une passe au sol : le franchissement est celui de la règle éteinte, au bit près")]
    public void R287_LeTir()
    {
        static Partie Tire(bool r287, string trajectoire = "lobee", params (string Nom, double Valeur)[] reglages) =>
            Jouer(false, r287, trajectoire: trajectoire, geste: (j, pas) => Tirer(0.0, 1.0, 1.0, 0.0), reglages: reglages);
        static double Ecart(Partie p)
        {
            Evenement t = p.Evenements.First(x => x.Genre == "tir");
            return Math.Abs(double.Parse(t.ChampPropre("franchit")!.Elements[0].EnJson().Trim('"'), Invariant) - double.Parse(t.ChampPropre("vise_but")!.Elements[0].EnJson().Trim('"'), Invariant));
        }
        Partie eteinte = Tire(false), allumee = Tire(true);
        Evenement controle = PremierControle(allumee), tir = TirDe(allumee, 4);
        Assert.Equal(1L, tir.Pas - controle.Pas);
        double dPrime = PhysiqueDuPas.PartDeLaDifficulteGardee(Math.Max(DDuControle(allumee, controle), 0.5 * allumee.Nombre(controle, "pression")), 1, 20);
        Assert.Equal(0.95, dPrime, 3);
        double rapport = Ecart(allumee) / Ecart(eteinte);
        _sortie.WriteLine($"écart éteinte {Ecart(eteinte):F3} m, allumée {Ecart(allumee):F3} m, rapport {rapport:F4} (attendu 1 + D' = {1.0 + dPrime:F3})");
        Assert.InRange(rapport, (1.0 + dPrime) * 0.96, (1.0 + dPrime) * 1.04);
        Assert.Equal(Ecart(eteinte), Ecart(Tire(true, reglages: new[] { ("controle_suite.part_tir", 0.0) })), 12);
        Assert.Equal(Ecart(Tire(false, "sol")), Ecart(Tire(true, "sol")), 12);
    }

    // ------------------------------------------------------------------ chaque règle son interrupteur

    [Fact(DisplayName = "Lot 58, chaque règle n'agit que sur son point : R286 seule ne change pas le duel de B4 (le contrôle est raté, A10 joue), R287 seule ne change pas la chance de rater du contrôle (0,0938, cause « hauteur »)")]
    public void ChaqueRegleSeulementSonPoint()
    {
        Partie base1 = Jouer(false, false), r287 = Jouer(false, true), r286 = Jouer(true, false);
        Assert.Equal(Resume(PremierControle(base1)), Resume(PremierControle(r287)));
        Assert.Equal(base1.Empreinte, r287.Empreinte);
        Assert.NotEqual(Resume(PremierControle(base1)), Resume(PremierControle(r286)));
        // R287 allumée avec R286 : B4 rate son contrôle, il n'a rien gardé ; son dribble n'est pas touché (même empreinte que R286 seule).
        Func<JoueurVu, long, Geste?> geste = (j, pas) => j.Equipe == "B" ? Dribbler(10, 0.5) : null;
        Assert.Equal(Jouer(true, false, geste: geste).Empreinte, Jouer(true, true, geste: geste).Empreinte);
    }

    // ------------------------------------------------------------------ les interrupteurs, les clés, le plan, les valeurs

    [Fact(DisplayName = "Lot 58, interrupteurs, matchs : la graine 42 éteinte garde l'empreinte d'avant le lot (6adb.4c65.52ef), la 18 aussi (6902.564c.223a) ; avec F (46 lots) la graine 1 garde ebe4.e6ed.25ba ; avec G (F + R276 + R277 + R282 + R283) elle garde 0d1f.71c5.7d19 ; G + R286 + R287 la change")]
    public void InterrupteurMatchs()
    {
        string Match(long graine, bool r286, bool r287, string[]? lots = null)
        {
            PreparationDuMatch preparation = PreparationDuMatch.Preparer(Depot.Racine, null, null);
            var moteur = (MoteurAgents)preparation.Moteur;
            if (lots != null) Interrupteurs.Appliquer(moteur, lots);
            moteur.AvecLeBallonViteEtHautNeSeControlePas = r286;
            moteur.AvecLeGesteSuivantNEstPasParfait = r287;
            return ((Fin)JournalDuMatch.Jouer(moteur, preparation.Entree(graine, true)).Select(l => l.Ligne).Last()).Empreinte;
        }
        string[] f = LotsDeLEnsemble();
        string[] g = f.Concat(new[] { "r276-l-attente-ne-dure-pas", "r277-le-porteur-lance-garde-son-cap", "r282-le-receveur-lance-garde-sa-vitesse", "r283-la-reprise-part-deja-vers-l-avant" }).ToArray();
        Assert.Equal("6adb.4c65.52ef", Match(42, false, false));
        Assert.Equal("6902.564c.223a", Match(18, false, false));
        Assert.Equal("ebe4.e6ed.25ba", Match(1, false, false, f));
        Assert.Equal("0d1f.71c5.7d19", Match(1, false, false, g));
        Assert.Equal("4eef.57ea.782b", Match(1, true, false, g));
        Assert.Equal("67fd.e81d.e5c9", Match(1, false, true, g));
        Assert.Equal("0791.7753.51ea", Match(1, true, true, g));
    }

    [Fact(DisplayName = "Lot 58, les clés « r286-le-ballon-vite-et-haut-ne-se-controle-pas » et « r287-le-geste-suivant-n-est-pas-parfait » allument chacune son interrupteur seul ; le plan « lot-58 » existe (4 configurations) ; les sept valeurs sont lues dans le fichier (10 ; 15 ; 0,9 ; 20 ; 0,5 ; 1 ; 0,5)")]
    public void Cles_Plan_Reglages()
    {
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Assert.False(m.AvecLeBallonViteEtHautNeSeControlePas);
        Assert.False(m.AvecLeGesteSuivantNEstPasParfait);
        Interrupteurs.Appliquer(m, new[] { "r286-le-ballon-vite-et-haut-ne-se-controle-pas" });
        Assert.True(m.AvecLeBallonViteEtHautNeSeControlePas);
        Assert.False(m.AvecLeGesteSuivantNEstPasParfait);
        var n = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Interrupteurs.Appliquer(n, new[] { "r287-le-geste-suivant-n-est-pas-parfait" });
        Assert.False(n.AvecLeBallonViteEtHautNeSeControlePas);
        Assert.True(n.AvecLeGesteSuivantNEstPasParfait);
        Assert.False(n.AvecLeDefenseurDeDevantEngage);
        Assert.Contains("lot-58", Plans.Noms);
        Assert.Equal(4, Plans.Construire("lot-58", Arguments.Lire("balayage", Array.Empty<string>(), new[] { "--lots" }, Array.Empty<string>()), PreparationDuMatch.Preparer(Depot.Racine, "agents", "base")).Count);
        Assert.Equal(new InterrupteursDuLot58(false, false), InterrupteursDuLot58.Eteints);
        Assert.Equal(new[] { "controle_dur.vitesse_min", "controle_dur.vitesse_pleine", "controle_dur.part_max", "controle_suite.duree", "controle_suite.part_dribble", "controle_suite.part_tir", "controle_suite.part_lobee" },
            InterrupteursDuLot58.ReglagesLusParLaPhysique);
        Assert.All(InterrupteursDuLot58.ReglagesLusParLaPhysique, nom => Assert.Contains(nom, NomsDesReglages.Tous));
        Assert.Equal(new[] { 10.0, 15.0, 0.9, 20.0, 0.5, 1.0, 0.5 }, InterrupteursDuLot58.ReglagesLusParLaPhysique.Select(Reglage).ToArray());
    }

    [Theory(DisplayName = "Lot 58, les valeurs refusées arrêtent le match avant de jouer, en français, en nommant la clé et le fichier : vitesse_min négative, vitesse_pleine au plus égale à vitesse_min, part_max, part_dribble ou part_lobee hors de 0 à 1, part_tir négative, durée à 0 ou à 1,5")]
    [InlineData("controle_dur.vitesse_min", -1.0)]
    [InlineData("controle_dur.vitesse_pleine", 10.0)]
    [InlineData("controle_dur.vitesse_pleine", 4.0)]
    [InlineData("controle_dur.part_max", -0.1)]
    [InlineData("controle_dur.part_max", 1.1)]
    [InlineData("controle_suite.duree", 0.0)]
    [InlineData("controle_suite.duree", 1.5)]
    [InlineData("controle_suite.part_dribble", -0.1)]
    [InlineData("controle_suite.part_dribble", 1.1)]
    [InlineData("controle_suite.part_tir", -1.0)]
    [InlineData("controle_suite.part_lobee", -0.1)]
    [InlineData("controle_suite.part_lobee", 1.1)]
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

    [Theory(DisplayName = "Lot 58, les bornes des valeurs sont admises : vitesse_min 0, part_max 0 et 1, part_dribble 0 et 1, part_lobee 0 et 1, part_tir 0, durée 1 : la situation se joue")]
    [InlineData("controle_dur.vitesse_min", 0.0)]
    [InlineData("controle_dur.part_max", 0.0)]
    [InlineData("controle_dur.part_max", 1.0)]
    [InlineData("controle_suite.duree", 1.0)]
    [InlineData("controle_suite.part_dribble", 0.0)]
    [InlineData("controle_suite.part_dribble", 1.0)]
    [InlineData("controle_suite.part_tir", 0.0)]
    [InlineData("controle_suite.part_lobee", 0.0)]
    [InlineData("controle_suite.part_lobee", 1.0)]
    public void ValeurAdmise(string cle, double valeur)
    {
        Partie p = Jouer(true, true, reglages: new[] { (cle, valeur) });
        Assert.NotEmpty(p.Evenements);
    }
}
