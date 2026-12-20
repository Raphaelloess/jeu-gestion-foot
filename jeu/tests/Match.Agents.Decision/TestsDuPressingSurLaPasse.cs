using System.Globalization;
using System.Text.Json.Nodes;
using Jeu.Commande;
using Jeu.Commande.Commandes;
using Jeu.Donnees;
using Jeu.Match.Agents;
using Jeu.Match.Agents.Decision;
using Jeu.Match.Agents.Etat;
using Jeu.Match.Contrat;
using Jeu.Noyau;
using Xunit;

namespace Jeu.Tests.Decision;

/// <summary>
/// Chantier 1 de l'audit du 2026-12-20, « pressing sur la passe » (R126 désigné dès la frappe, R127 déclencheurs, R128 sortant
/// engagé, R129 marge de maintien, R130 fuite seule ; spécification specs/moteur-de-match/04-chantier-1-pressing-sur-la-passe.md
/// et sa relecture technique du même jour). Les tests de sens (1) à (12) de la section 4, les scènes S79, S80 et les variantes
/// « engage », et les tests unitaires (interrupteurs, réglages, trajectoire, commandes).
///
/// D'OÙ VIENNENT LES NOMBRES : les positions de départ, W, k_W, K* et les mesures du pas 2 sont ceux du programme
/// specs/moteur-de-match/calculs/pression_sur_la_passe.py. Les nombres relevés sur le moteur (distances à la première décision,
/// pas des changements, vitesses de S80) sont dits « relevés » : ils décrivent ce que la scène montre aujourd'hui, ce ne sont
/// pas des cibles. Trois calages de la spécification ont été changés d'après le moteur (S79, « retrait », et la lecture de
/// S80) : voir chaque test et le rapport de la tâche. « s79-en-retard » garde un DÉFAUT CONNU de R126 (le test « à temps »
/// mesure le désigné en place comme s'il repartait arrêté), signalé à design-tactique.
///
/// Positions : repère de A, qui défend le but en u = 0 ; dans la photo et le journal, x = u − 52,5 et y = −v.
/// </summary>
public class TestsDuPressingSurLaPasse
{
    private const double Tolerance = 0.01;
    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    private sealed record Partie(EntreeDuMatch Entree, List<LigneDuJournal> Lignes, SortedDictionary<long, PhotoDeLInstant> Photos,
        List<DecisionNotee> Notes, MoteurAgents Moteur)
    {
        public Trame[] Trames => Lignes.OfType<Trame>().ToArray();
        public Trame Au(long pas) => Trames.Single(t => t.Pas == pas);
        public string Empreinte => ((Fin)Lignes[^1]).Empreinte;
        public CompteursDuPressingSurLaPasse Compteurs => Moteur.CompteursDuPressingSurLaPasse!;

        public DecisionNotee PremiereDecision(string equipe, int numero) =>
            Notes.Where(n => n.Equipe == equipe && n.Numero == numero && n.Cas == "jeu").OrderBy(n => n.Pas).First();
    }

    /// <summary>Les cinq règles du chantier, puis celles du lot 2 qu'elles retouchent ; une situation en allume de plus par « regles_allumees ».</summary>
    private sealed record Regles(bool R126 = false, bool R127 = false, bool R128 = false, bool R129 = false, bool R130 = false,
        bool R119 = false, bool R123 = false, bool R124 = false);

    private static readonly Regles Vol = new(R126: true, R127: true);

    private static Partie Jouer(string situation, Regles? r = null, string? racine = null)
    {
        r ??= new Regles();
        var donnees = new DonneesDuJeu(racine ?? Depot.Racine);
        var photos = new SortedDictionary<long, PhotoDeLInstant>();
        var notes = new List<DecisionNotee>();
        var moteur = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus, null, p => { photos[p.Pas] = p; return null!; })
        {
            AvecPressionSurLaPasse = r.R126, AvecDeclencheurs = r.R127, AvecSortantEngage = r.R128, AvecMargeDeMaintien = r.R129,
            AvecFuiteSeule = r.R130, AvecSortieCouverte = r.R119, AvecProfondeurDeSortie = r.R123, AvecApprocheFreinee = r.R124,
        };
        moteur.NotesDuPorteur = notes.Add;
        EntreeDuMatch entree = CommandeSituation.Entree(donnees, moteur, donnees.LireSituation(situation), 1);
        return new Partie(entree, JournalDuMatch.Jouer(moteur, entree).Select(l => l.Ligne).ToList(), photos, notes, moteur);
    }

    private static JoueurDeTrame J(Trame t, string equipe, int numero) => (equipe == "A" ? t.JoueursA : t.JoueursB).Single(j => j.Numero == numero);

    private static string Motif(Trame t, string equipe, int numero) => J(t, equipe, numero).ChampsAjoutes[0].Valeur.EnJson().Trim('"');

    private static (double U, double V) UV(Trame t, string equipe, int numero)
    {
        PointCm p = J(t, equipe, numero).Position;
        return ((p.X + 5250) / 100.0, -p.Y / 100.0);
    }

    private static double Distance((double U, double V) a, (double U, double V) b) => Math.Sqrt((a.U - b.U) * (a.U - b.U) + (a.V - b.V) * (a.V - b.V));

    private static void Proche(double attendu, double obtenu, string quoi, double tolerance = Tolerance) =>
        Assert.True(Math.Abs(attendu - obtenu) <= tolerance, $"{quoi} : attendu {attendu.ToString(Invariant)}, obtenu {obtenu.ToString(Invariant)} (à {tolerance.ToString(Invariant)} près).");

    /// <summary>Toutes les trames, joueur par joueur (position, motif, champs) : deux parties identiques au bit près.</summary>
    private static string[] Image(Partie p) =>
        p.Trames.Select(t => string.Join(" ", t.JoueursA.Concat(t.JoueursB).Select(j =>
            $"{j.Numero}:{j.Position.X},{j.Position.Y}:{string.Join(",", j.ChampsAjoutes.Select(c => c.Nom + "=" + c.Valeur.EnJson()))}"))
            + $" ballon {t.Ballon.Position.X},{t.Ballon.Position.Y}").ToArray();

    /// <summary>Une variante d'une scène du dépôt, écrite dans une copie des données sous le même nom.</summary>
    private static string Variante(string situation, Action<JsonObject> changer)
    {
        string racine = Depot.CopieDesDonnees();
        string chemin = Path.Combine(racine, "donnees", "situations", situation + ".json");
        JsonObject o = JsonNode.Parse(File.ReadAllText(chemin))!.AsObject();
        changer(o);
        File.WriteAllText(chemin, o.ToJsonString(new System.Text.Json.JsonSerializerOptions { WriteIndented = true }));
        return racine;
    }

    private static void Reglage(JsonObject o, string nom, double valeur)
    {
        if (o["reglages"] is not JsonObject r) o["reglages"] = r = new JsonObject();
        r[nom] = valeur;
    }

    private static JoueurVu Vu(PhotoDeLInstant photo, string equipe, int numero) => photo.Joueurs.Single(j => j.Equipe == equipe && j.Numero == numero);

    /// <summary>La photo, avec un joueur changé (un seul changement).</summary>
    private static PhotoDeLInstant Avec(PhotoDeLInstant photo, string equipe, int numero, Func<JoueurVu, JoueurVu> changer) =>
        photo with { Joueurs = photo.Joueurs.Select(j => j.Equipe == equipe && j.Numero == numero ? changer(j) : j).ToArray() };

    /// <summary>La photo, sans ce joueur.</summary>
    private static PhotoDeLInstant Sans(PhotoDeLInstant photo, string equipe, int numero) =>
        photo with { Joueurs = photo.Joueurs.Where(j => !(j.Equipe == equipe && j.Numero == numero)).ToArray() };

    /// <summary>Un point (u ; v) du repère de A, dans le repère de la photo.</summary>
    private static (double X, double Y) Photo(double u, double v) => (u - 52.5, -v);

    /// <summary>La Décision de la scène telle que la boucle la construit (ligne imposée comprise), règles données.</summary>
    private static DecisionDesJoueurs DecisionDe(Partie p, Regles r, int[] ligne, string equipeDeLaLigne = "A")
    {
        EtatDuMatch etat = MiseEnPlace.DepuisLeDepart(p.Entree);
        var impositions = ImpositionsDeLaSituation.Lire(p.Entree.Depart!, etat, p.Entree.Conditions.Terrain.LongueurCm);
        int Emplacement(int n) => etat.Joueurs.Single(j => j.Equipe == equipeDeLaLigne && j.Numero == n).Emplacement!.Value;
        return new DecisionDesJoueurs(new LecteurDeReglages(p.Entree.ReglagesMoteur), 105.0, 68.0,
            new[] { new EquipeDeDecision("A", p.Entree.Equipes.A.Tactique), new EquipeDeDecision("B", p.Entree.Equipes.B.Tactique) },
            impositions.Postes.Select(x => new PosteImpose(x.Equipe, x.Numero, x.X, x.Y)).ToArray(),
            impositions.SansDecision(etat), new[] { new LigneImposee(equipeDeLaLigne, ligne.Select(Emplacement).ToArray(), Emplacement(ligne[0])) },
            impositions.AGesteImpose(etat))
        {
            AvecPressionSurLaPasse = r.R126, AvecDeclencheurs = r.R127, AvecSortantEngage = r.R128, AvecMargeDeMaintien = r.R129,
            AvecFuiteSeule = r.R130, AvecSortieCouverte = r.R119, AvecProfondeurDeSortie = r.R123, AvecApprocheFreinee = r.R124,
        };
    }

    /// <summary>La désignation que l'équipe A annonce sur cette photo (Décision neuve) : (annoncée ?, la désignation).</summary>
    private static (bool Annoncee, DesignationVue? Designation) Annonce(Partie p, Regles r, PhotoDeLInstant photo, int[]? ligne = null)
    {
        DecisionDesJoueurs d = DecisionDe(p, r, ligne ?? new[] { 4 });
        d.Preparer(photo, out IReadOnlyList<AnnonceDeDesignation> annonces);
        AnnonceDeDesignation? a = annonces.SingleOrDefault(x => x.Equipe == "A");
        return (a != null, a?.Designation);
    }

    private static Deplacement Decide(DecisionDesJoueurs d, PhotoDeLInstant photo, int numero) =>
        d.Decider(photo, Vu(photo, "A", numero), Hasard.Flux(1, "decision")).Deplacement;

    /// <summary>Le défenseur désigné de A sur la photo de chaque pas de « du » à « au » (0 : personne).</summary>
    private static int[] Designes(Partie p, long du, long au) =>
        Enumerable.Range((int)du, (int)(au - du + 1)).Select(k => p.Photos[k].DesignationDeA?.NumeroDuDefenseur ?? 0).ToArray();

    private static int[] Tous(int numero, int combien) => Enumerable.Repeat(numero, combien).ToArray();

    // ================================================================== interrupteurs, données, trajectoire

    [Fact(DisplayName = "Chantier 1, interrupteurs (hors du fichier de réglages) : les cinq règles R126 à R130 sont éteintes par défaut dans le jeu ; AvecPressingSurLaPasse (l'option --avec-pressing-sur-la-passe) les allume toutes et n'allume ni le lot 1 ni le lot 2 ; chacune a son interrupteur ; une situation les allume par « regles_allumees », mêmes noms dans Données et dans le moteur ; aucune ne s'éteint par « regles_eteintes »")]
    public void Interrupteurs_EteintsParDefaut()
    {
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        bool[] Cinq() => new[] { m.AvecPressionSurLaPasse, m.AvecDeclencheurs, m.AvecSortantEngage, m.AvecMargeDeMaintien, m.AvecFuiteSeule };
        Assert.All(Cinq(), Assert.False);
        Assert.False(m.AvecPressingSurLaPasse);
        m.AvecPressingSurLaPasse = true;
        Assert.All(Cinq(), Assert.True);
        Assert.True(m.AvecPressingSurLaPasse);
        Assert.False(m.AvecFermetureDesLignes);
        Assert.False(m.AvecSortirOuTenir);
        // Un interrupteur n'éteint que sa règle : le groupe n'est « allumé » que si les cinq le sont.
        m.AvecFuiteSeule = false;
        Assert.Equal(new[] { true, true, true, true, false }, Cinq());
        Assert.False(m.AvecPressingSurLaPasse);
        m.AvecPressingSurLaPasse = false;
        Assert.All(Cinq(), Assert.False);

        string[] noms = { "pression_sur_la_passe", "declencheurs_de_pression", "sortant_engage", "marge_de_maintien", "fuite_seule" };
        Assert.Equal(noms, new[] { MoteurAgents.ReglePressionSurLaPasse, MoteurAgents.RegleDeclencheursDePression, MoteurAgents.RegleSortantEngage,
            MoteurAgents.RegleMargeDeMaintien, MoteurAgents.RegleFuiteSeule });
        Assert.Equal(LectureDesSituations.ReglesQuOnPeutAllumer, MoteurAgents.ReglesQuOnPeutAllumer);
        foreach (string n in noms)
        {
            Assert.Contains(n, MoteurAgents.ReglesQuOnPeutAllumer);
            Assert.DoesNotContain(n, MoteurAgents.ReglesQuOnPeutEteindre);
        }
    }

    [Fact(DisplayName = "Chantier 1, réglages : les trois valeurs sont lues dans agents.json, sans source (declenchement.demi_angle 45°, declenchement.rayon_soutien 10 m, designation.marge_maintien 1 m) ; un demi-angle de 0 ou de 90 et une marge de 0 sont acceptés ; un demi-angle hors de 0 à 90, un rayon nul ou négatif, une marge négative sont refusés, avec le nom du réglage")]
    public void Reglages()
    {
        var r = new ReglagesDuPressingSurLaPasse(new LecteurDeReglages(Jouer("s79").Entree.ReglagesMoteur));
        Assert.Equal((45.0, 10.0, 1.0), (r.DemiAngle, r.RayonSoutien, r.MargeMaintien));
        Assert.Equal(new[] { "declenchement.demi_angle", "declenchement.rayon_soutien", "designation.marge_maintien" }, ReglagesDuPressingSurLaPasse.Lus);
        Assert.Subset(NomsDesReglages.Tous.ToHashSet(), ReglagesDuPressingSurLaPasse.Lus.ToHashSet());

        static ReglagesDuMoteur Avec(string nom, double valeur)
        {
            var v = new Dictionary<string, double>
            {
                ["declenchement.demi_angle"] = 45.0, ["declenchement.rayon_soutien"] = 10.0, ["designation.marge_maintien"] = 1.0,
            };
            v[nom] = valeur;
            return new ReglagesDuMoteur(v.Select(x => KeyValuePair.Create(x.Key, x.Value)));
        }
        foreach ((string nom, double bon) in new[] { ("declenchement.demi_angle", 0.0), ("declenchement.demi_angle", 90.0), ("designation.marge_maintien", 0.0) })
            _ = new ReglagesDuPressingSurLaPasse(new LecteurDeReglages(Avec(nom, bon)));
        foreach ((string nom, double mauvais) in new[] { ("declenchement.demi_angle", -1.0), ("declenchement.demi_angle", 91.0),
                     ("declenchement.rayon_soutien", 0.0), ("declenchement.rayon_soutien", -2.0), ("designation.marge_maintien", -0.1) })
            Assert.Contains(nom, Assert.ThrowsAny<Exception>(() => new ReglagesDuPressingSurLaPasse(new LecteurDeReglages(Avec(nom, mauvais)))).Message);
    }

    [Fact(DisplayName = "Chantier 1, trajectoire : TrajectoireDepuis(d, w0) est la boucle de TrajectoirePrevue, la vitesse de départ donnée : avec la vitesse de frappe de TrajectoirePrevue, les deux trajectoires sont les mêmes au bit près (5, 15 et 30 m) ; une vitesse plus basse arrive plus tard ; sans point visé (distance infinie), le ballon roule jusqu'à l'arrêt")]
    public void TrajectoireDepuis()
    {
        var l = new LecteurDeReglages(Jouer("s79").Entree.ReglagesMoteur);
        var r = new RoulementDuBallon(l.Demander("ballon.roulement_base"), l.Demander("ballon.roulement_par_vitesse"), l.Demander("ballon.air"), 0.1);
        double arrivee = l.Demander("passe.vitesse_arrivee"), max = l.Demander("passe.vitesse_max");
        foreach (double d in new[] { 5.0, 15.0, 30.0 })
        {
            TrajectoireAuSol prevue = r.TrajectoirePrevue(d, arrivee, max);
            TrajectoireAuSol depuis = r.TrajectoireDepuis(d, r.VitesseDeFrappe(d, arrivee, max));
            Assert.Equal(prevue.VitesseDeDepart, depuis.VitesseDeDepart);
            Assert.Equal(prevue.Points, depuis.Points);
            Assert.Equal((prevue.TempsDArrivee, prevue.DistanceDArrivee), (depuis.TempsDArrivee, depuis.DistanceDArrivee));
            Assert.True(r.TrajectoireDepuis(d, 0.8 * prevue.VitesseDeDepart).TempsDArrivee > prevue.TempsDArrivee);
        }
        TrajectoireAuSol libre = r.TrajectoireDepuis(double.PositiveInfinity, 10.0);
        Assert.True(libre.DistanceDArrivee > 0.0 && !double.IsInfinity(libre.DistanceDArrivee) && !double.IsInfinity(libre.TempsDArrivee));
        Assert.True(libre.DistanceDArrivee > r.TrajectoireDepuis(5.0, 10.0).DistanceDArrivee);
    }

    // ================================================================== (1) et (11) : les matchs

    [Theory(DisplayName = "Chantier 1, test (1), matchs : tout éteint (le jeu), les graines 42 et 18 gardent l'empreinte d'avant (6adb.4c65.52ef, 6902.564c.223a), personne n'est désigné pendant une passe, et les relevés (a) et (c) sont tout de même comptés, pour comparer ; les cinq règles allumées, l'empreinte change (bed3.477c.ffda, 4be9.b6ca.24b6, relevées), des défenseurs sont désignés pendant des passes, le test 23 de R115 reste à 0 ; test (11) : un désigné que R57 envoie au ballon, ou qui anticipe, n'est plus le désigné au pas suivant")]
    [InlineData(42L, "6adb.4c65.52ef", "bed3.477c.ffda")]
    [InlineData(18L, "6902.564c.223a", "4be9.b6ca.24b6")]
    public void Test1_Matchs(long graine, string eteint, string allume)
    {
        EntreeDuMatch entree = PreparationDuMatch.Preparer(Depot.Racine, "agents", "base").Entree(graine, false);
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Assert.Equal(eteint, ((Fin)JournalDuMatch.Jouer(m, entree).Last().Ligne).Empreinte);
        CompteursDuPressingSurLaPasse c = m.CompteursDuPressingSurLaPasse!;
        Assert.False(c.UneRegleAllumee);
        Assert.True(c.PassesAuSol > 500 && c.DistancesALaPremiereDecision.Nombre > 500);
        Assert.Equal(0L, c.PassesAvecUnDesigne + c.DesignationsEnVol + c.PassagesEnVol + c.PassagesParSigma4 + c.PassagesParSigma5
            + c.ChangementsEnVolParLeCasC + c.ChangementsEnVolFauteDeTemps + c.ChangementsEnVolAutres + c.ChangementsFauteDeCouverture);
        long sansPression = c.PremieresDecisionsSansPression, premieres = c.DistancesALaPremiereDecision.Nombre;

        // Les cinq règles allumées. Test (11), sur chaque photo : un désigné pendant un vol que R57 a envoyé au ballon ou qui
        // est parti en anticipation (son motif dans la photo) n'est plus le désigné sur la photo suivante.
        (string Equipe, int Numero)? aRetirer = null;
        long retires = 0;
        var fautes = new List<string>();
        var avec = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus, null, photo =>
        {
            if (aRetirer is (string e0, int n0))
            {
                if (photo.DesignationDe(e0)?.NumeroDuDefenseur == n0 && photo.Ballon.Etat == BallonSurLeTerrain.Libre) fautes.Add($"pas {photo.Pas} : {e0}{n0} encore désigné");
                else retires++;
                aRetirer = null;
            }
            if (photo.Ballon.Etat == BallonSurLeTerrain.Libre && photo.Frappe is { Genre: "passe", Trajectoire: "sol" } f)
            {
                string e = f.Equipe == "A" ? "B" : "A";
                if (photo.DesignationDe(e)?.NumeroDuDefenseur is int n
                    && photo.Joueurs.Single(j => j.Equipe == e && j.Numero == n).Motif is "interception" or "ballon_libre" or "anticipation")
                    aRetirer = (e, n);
            }
            return null!;
        }) { AvecPressingSurLaPasse = true };
        Assert.Equal(allume, ((Fin)JournalDuMatch.Jouer(avec, entree).Last().Ligne).Empreinte);
        Assert.Empty(fautes);
        Assert.True(retires > 0, "Aucun désigné n'est devenu chasseur pendant un vol dans ce match : le test (11) ne voit rien.");
        CompteursDuPressingSurLaPasse k = avec.CompteursDuPressingSurLaPasse!;
        Assert.Equal(new[] { true, true, true, true, true }, k.Regles);
        Assert.True(k.PassesAvecUnDesigne > 100 && k.PassesAvecUnDesigne < k.PassesAuSol, $"passes avec un désigné : {k.PassesAvecUnDesigne} sur {k.PassesAuSol}");
        Assert.True(k.DesignationsEnVol >= k.PassesAvecUnDesigne);
        // Chaque désignation en vol a au moins un signal ou aucun : les signaux se recouvrent, d'où deux bornes.
        Assert.True(k.DesignationsSansSignal < k.DesignationsEnVol && k.DesignationsParSignal.Sum() >= k.DesignationsEnVol - k.DesignationsSansSignal);
        Assert.All(k.DesignationsParSignal, x => Assert.True(x <= k.DesignationsEnVol - k.DesignationsSansSignal));
        Assert.Equal(0L, k.ChangementsFauteDeCouverture);
        Assert.Equal(0L, CompteursDeLaDesignation.Match(avec.CompteursDeLaDesignation!.PasIllogiques));
        // Le sens attendu, sans seuil : avec un désigné pendant le vol, moins de premières décisions sans aucune pression.
        Assert.True((double)k.PremieresDecisionsSansPression / k.DistancesALaPremiereDecision.Nombre < (double)sansPression / premieres,
            $"pression nulle : {k.PremieresDecisionsSansPression} sur {k.DistancesALaPremiereDecision.Nombre} allumé, {sansPression} sur {premieres} éteint");
    }

    // ================================================================== S79 et ses variantes : R126 et R127

    [Fact(DisplayName = "Chantier 1, tests (2), (4), (7), (11), (12), S79 : sur la photo qui suit la frappe, A7 est désigné sur B9 (le receveur, pas le passeur) ; W (42,29 ; 0), k_W 10, K* (40,29 ; 0) (programme) ; A4 y serait le premier (7 pas, 0,91 m) mais c'est A7, le plus haut, qui sort (8 pas, 1,00 m) ; il presse (dos au jeu, passe lente), motif « pressing », A4 en « couverture » ; il reste le désigné pendant tout le vol, au contrôle (pas 11) et jusqu'à la passe de B9 (pas 13), drapeau « presse » recopié à la désignation de période du pas 12 ; aucun changement de désigné en vol ; aucun geste des défenseurs pendant le vol ; aucun motif « anticipation » au pas 1 ; deux parties, mêmes trames ; à la première décision de B9, A7 est à 2,33 m (relevé)")]
    public void S79()
    {
        Partie p = Jouer("s79");
        Assert.Equal("62de.0a92.2d46", p.Empreinte);
        Assert.Equal(Image(p), Image(Jouer("s79")));
        // Relecture, point 10 : la frappe est forcée au pas 1, personne ne part en anticipation.
        Assert.DoesNotContain(p.Trames, t => t.JoueursA.Concat(t.JoueursB).Any(j => j.ChampsAjoutes[0].Valeur.EnJson().Trim('"') == "anticipation"));

        // La passe attendue et les candidats, sur la photo du pas 1 (celle qui suit la frappe).
        DecisionDesJoueurs d = DecisionDe(p, Vol, new[] { 4 });
        PhotoDeLInstant photo = p.Photos[1];
        DecisionDesJoueurs.PasseAttendue passe = d.LaPasseAttendue(photo)!;
        Assert.Equal(("A", 9, 10L), (passe.EquipeQuiDefend, passe.Receveur.Numero, passe.KW));
        Proche(42.29, passe.Wx + 52.5, "u de W");
        Proche(0.0, passe.Wy, "v de W");
        Assert.Equal((0.0, 0.0), (passe.Attendu.Vx, passe.Attendu.Vy));
        DecisionDesJoueurs.CandidatEnVol a4 = d.MesurerEnVol(photo, Vu(photo, "A", 4), passe), a7 = d.MesurerEnVol(photo, Vu(photo, "A", 7), passe);
        Assert.True(a4.Retenu && a7.Retenu);
        Assert.Equal((7L, 8L), (a4.Mesure!.Value.Pas, a7.Mesure!.Value.Pas));
        Proche(0.91, a4.Mesure.Value.Course, "course de A4");
        Proche(1.00, a7.Mesure.Value.Course, "course de A7");
        Proche(40.29, a7.Mesure.Value.X + 52.5, "u de K*");
        Assert.Equal(new DecisionDesJoueurs.SignauxEnVol(PasseLente: true, DosAuJeu: true, VersLArriere: false, Isole: false), d.LireLesSignaux(photo, Vu(photo, "A", 7), passe));

        // Test (2) : sur la photo qui suit la frappe, un désigné existe et son porteur est le receveur.
        DesignationVue des = p.Photos[2].DesignationDeA!;
        Assert.Equal((2L, 9, 7, DesignationDuDefenseur.Pressing, DesignationDuDefenseur.Presse), (des.Pas, des.NumeroDuPorteurVu, des.NumeroDuDefenseur, des.Option, des.Declenchement));
        // Tests (4) et (7) : A7 du pas 2 au pas 13, toujours « presse » ; la désignation de période du pas 12 recopie l'option et le drapeau.
        Assert.Equal(Tous(7, 12), Designes(p, 2, 13));
        Assert.All(Enumerable.Range(2, 12), k => Assert.Equal((DesignationDuDefenseur.Pressing, DesignationDuDefenseur.Presse), (p.Photos[k].DesignationDeA!.Option, p.Photos[k].DesignationDeA!.Declenchement)));
        Assert.Equal(12L, p.Photos[13].DesignationDeA!.Pas);
        Assert.All(Enumerable.Range(2, 12), k => Assert.Equal(("pressing", "couverture"), (Motif(p.Au(k), "A", 7), Motif(p.Au(k), "A", 4))));
        Assert.Equal(11L, p.Lignes.OfType<Evenement>().Single(e => e.Genre == "controle").Pas);

        CompteursDuPressingSurLaPasse c = p.Compteurs;
        Assert.Equal((1L, 1L, 0L), (c.PassesAvecUnDesigne, c.DesignationsEnVol, c.ChangementsEnVolParLeCasC + c.ChangementsEnVolFauteDeTemps + c.ChangementsEnVolAutres));
        Assert.Equal(new long[] { 1, 1, 0, 0 }, c.DesignationsParSignal);
        Assert.Equal(0L, p.Moteur.CompteursDeLaDesignation!.Changements(0));

        // Test (11) : aucun geste d'un défenseur pendant le vol (photos 1 à 10), et aucun duel dans la scène.
        foreach (long k in Enumerable.Range(1, 10))
            foreach (int n in new[] { 4, 7 })
                Assert.Null(d.Decider(p.Photos[k], Vu(p.Photos[k], "A", n), Hasard.Flux(1, "decision")).Geste);
        Assert.DoesNotContain(p.Lignes.OfType<Evenement>(), e => e.Genre.Contains("duel"));

        // Relevé : la première décision de B9.
        DecisionNotee n1 = p.PremiereDecision("B", 9);
        Assert.Equal(13L, n1.Pas);
        Proche(2.33, n1.AdversaireLePlusProche!.Value, "adversaire le plus proche de B9");
        Assert.Equal((1L, 0L), (c.DistancesALaPremiereDecision.Nombre, c.PremieresDecisionsProches));
    }

    [Fact(DisplayName = "Chantier 1, S79 « sans-regle » (le jeu d'aujourd'hui) : personne n'est désigné du pas 2 au pas 11, pendant que le ballon roule ; A7 l'est au pas 12, après le contrôle, motif « cadrage » ; à la première décision de B9, A7 est à 1,99 m (relevé) ; un interrupteur n'allume que sa règle : R127 seule ne change rien (elle est sans effet sans R126), R128, R129 et R130 seules non plus dans cette scène ; R126 seule désigne A7 au pas 2 en « cadrage », sans drapeau")]
    public void S79_SansRegle_EtUnInterrupteurALaFois()
    {
        Partie p = Jouer("s79-sans-regle");
        Assert.Equal("5b32.9c1f.6cdb", p.Empreinte);
        Assert.Equal(Tous(0, 10), Designes(p, 2, 11));
        DesignationVue des = p.Photos[12].DesignationDeA!;
        Assert.Equal((9, 7, DesignationDuDefenseur.Cadrage, (string?)null), (des.NumeroDuPorteurVu, des.NumeroDuDefenseur, des.Option, des.Declenchement));
        Assert.All(Enumerable.Range(2, 10), k => Assert.DoesNotContain(Motif(p.Au(k), "A", 7), new[] { "cadrage", "pressing" }));
        Proche(1.99, p.PremiereDecision("B", 9).AdversaireLePlusProche!.Value, "adversaire le plus proche de B9");
        Assert.Equal((1L, 0L, 0L), (p.Compteurs.PassesAuSol > 0 ? 1L : 0L, p.Compteurs.PassesAvecUnDesigne, p.Compteurs.DesignationsEnVol));

        foreach (Regles seule in new[] { new Regles(R127: true), new Regles(R128: true), new Regles(R129: true), new Regles(R130: true) })
            Assert.Equal(Image(p), Image(Jouer("s79-sans-regle", seule)));
        Partie r126 = Jouer("s79-sans-regle", new Regles(R126: true));
        DesignationVue seul = r126.Photos[2].DesignationDeA!;
        Assert.Equal((9, 7, DesignationDuDefenseur.Cadrage, (string?)null), (seul.NumeroDuPorteurVu, seul.NumeroDuDefenseur, seul.Option, seul.Declenchement));
        Assert.Equal("cadrage", Motif(r126.Au(2), "A", 7));
        Assert.Equal(0L, r126.Compteurs.DesignationsParSignal.Sum() + r126.Compteurs.DesignationsSansSignal);
    }

    [Fact(DisplayName = "Chantier 1, S79 « en-retard », DÉFAUT CONNU de R126 (calage écrit par la spécification, A7 en (42 ; 1,5)) : A7 est désigné au pas 2 (11 pas et 2,23 m, à temps : limite 12 ; dos au jeu seul, il presse), puis remplacé au pas 5 par A4, le central : mesuré départ arrêté alors qu'il court, A7 n'est « plus à temps » (12 pas, limite 10) et A4 l'est ; compteur (d) « plus à temps » = 1 ; à la réception le désigné change encore (A7 au pas 12), et là le drapeau est vide : c'est R76 qui donne l'option (test (7))")]
    public void S79_EnRetard_DefautConnu()
    {
        Partie p = Jouer("s79-en-retard");
        Assert.Equal("fcf0.9ad5.6356", p.Empreinte);
        DecisionDesJoueurs d = DecisionDe(p, Vol, new[] { 4 });
        DecisionDesJoueurs.PasseAttendue passe = d.LaPasseAttendue(p.Photos[1])!;
        DecisionDesJoueurs.CandidatEnVol a7 = d.MesurerEnVol(p.Photos[1], Vu(p.Photos[1], "A", 7), passe);
        Assert.Equal((10L, 11L, true), (passe.KW, a7.Mesure!.Value.Pas, a7.Retenu));
        Proche(2.23, a7.Mesure.Value.Course, "course de A7");
        Assert.Equal(new DecisionDesJoueurs.SignauxEnVol(false, true, false, false), d.LireLesSignaux(p.Photos[1], Vu(p.Photos[1], "A", 7), passe));

        Assert.Equal(new[] { 7, 7, 7, 4, 4, 4, 4, 4, 4, 4, 7, 7 }, Designes(p, 2, 13));
        // La photo du pas 4, sur laquelle le pas 5 est décidé : A7 n'est plus à temps, A4 l'est.
        DecisionDesJoueurs.PasseAttendue au4 = d.LaPasseAttendue(p.Photos[4])!;
        DecisionDesJoueurs.CandidatEnVol tard = d.MesurerEnVol(p.Photos[4], Vu(p.Photos[4], "A", 7), au4, enPlace: true);
        Assert.Equal((8L, 12L, false, true), (au4.KW, tard.Mesure!.Value.Pas, tard.ATemps, tard.APortee));
        Assert.True(d.MesurerEnVol(p.Photos[4], Vu(p.Photos[4], "A", 4), au4).Retenu);
        Assert.Equal((0L, 1L, 0L), (p.Compteurs.ChangementsEnVolParLeCasC, p.Compteurs.ChangementsEnVolFauteDeTemps, p.Compteurs.ChangementsEnVolAutres));
        Assert.Equal(1L, p.Moteur.CompteursDeLaDesignation!.ChangementsEnVol[0]);

        // Test (7) : le désigné change à la réception : drapeau vide, option de R76.
        DesignationVue apres = p.Photos[12].DesignationDeA!;
        Assert.Equal((12L, 7, DesignationDuDefenseur.Cadrage, (string?)null), (apres.Pas, apres.NumeroDuDefenseur, apres.Option, apres.Declenchement));
    }

    [Fact(DisplayName = "Chantier 1, S79 « laterale » : W (43 ; 4,54), k_W 9 ; A7 (10 pas, 1,87 m) est à temps, A4 (15 pas) non ; aucun signal : A7 est désigné au pas 2 et ferme sans se jeter (option « cadrer », drapeau « ferme », motif « cadrage ») jusqu'à la passe de B9, désignation de période comprise ; à la première décision de B9 (pas 12) il est à 2,11 m de lui et à 0,42 m de son point de cadrage (relevés), sans tacle ; avec R124 en plus il arrive moins vite : 2,27 m de B9, 0,27 m du point ; « isolee » (sans B10) : le receveur est isolé, A7 presse")]
    public void S79_Laterale_EtIsolee()
    {
        Partie p = Jouer("s79-laterale");
        Assert.Equal("c75b.1807.2e83", p.Empreinte);
        DecisionDesJoueurs d = DecisionDe(p, Vol, new[] { 4 });
        PhotoDeLInstant photo = p.Photos[1];
        DecisionDesJoueurs.PasseAttendue passe = d.LaPasseAttendue(photo)!;
        Assert.Equal(9L, passe.KW);
        Proche(43.0, passe.Wx + 52.5, "u de W");
        Proche(4.54, -passe.Wy, "v de W");
        DecisionDesJoueurs.CandidatEnVol a4 = d.MesurerEnVol(photo, Vu(photo, "A", 4), passe), a7 = d.MesurerEnVol(photo, Vu(photo, "A", 7), passe);
        Assert.Equal((15L, false, 10L, true), (a4.Mesure!.Value.Pas, a4.ATemps, a7.Mesure!.Value.Pas, a7.Retenu));
        Proche(1.87, a7.Mesure.Value.Course, "course de A7");
        Assert.False(d.LireLesSignaux(photo, Vu(photo, "A", 7), passe).Un);

        foreach ((Partie q, double aB9, double auPoint) in new[] { (p, 2.11, 0.42), (Jouer("s79-laterale", new Regles(R124: true)), 2.27, 0.27) })
        {
            Assert.Equal(Tous(7, 11), Designes(q, 2, 12));
            Assert.All(Enumerable.Range(2, 11), k => Assert.Equal((DesignationDuDefenseur.Cadrage, DesignationDuDefenseur.Ferme), (q.Photos[k].DesignationDeA!.Option, q.Photos[k].DesignationDeA!.Declenchement)));
            Assert.All(Enumerable.Range(2, 11), k => Assert.Equal("cadrage", Motif(q.Au(k), "A", 7)));
            Assert.Equal((1L, 0L, 0L), (q.Compteurs.DesignationsSansSignal, q.Compteurs.DesignationsParSignal.Sum(), q.Compteurs.PassagesEnVol + q.Compteurs.PassagesParSigma4 + q.Compteurs.PassagesParSigma5));
            DecisionNotee n1 = q.PremiereDecision("B", 9);
            Assert.Equal(12L, n1.Pas);
            Proche(aB9, n1.AdversaireLePlusProche!.Value, "A7 à B9");
            // Le point de cadrage de B9 sur la photo de sa première décision : 2 m devant lui, vers le but de A.
            (double U, double V) b9 = UV(q.Au(11), "B", 9), a = UV(q.Au(11), "A", 7);
            double n = Math.Sqrt(b9.U * b9.U + b9.V * b9.V);
            Proche(auPoint, Distance(a, (b9.U - 2.0 * b9.U / n, b9.V - 2.0 * b9.V / n)), "A7 à son point de cadrage");
            Assert.DoesNotContain(q.Lignes.OfType<Evenement>(), e => e.Genre.Contains("duel"));
        }
        // R124 ralentit bien l'approche : au pas 9, A7 va moins vite.
        Assert.True(Distance(UV(Jouer("s79-laterale", new Regles(R124: true)).Au(9), "A", 7), UV(p.Au(9), "A", 7)) > 0.3);

        Partie iso = Jouer("s79-isolee");
        Assert.Equal("3321.3fee.2540", iso.Empreinte);
        Assert.Equal(Tous(7, 11), Designes(iso, 2, 12));
        Assert.Equal((DesignationDuDefenseur.Pressing, DesignationDuDefenseur.Presse), (iso.Photos[2].DesignationDeA!.Option, iso.Photos[2].DesignationDeA!.Declenchement));
        Assert.Equal("pressing", Motif(iso.Au(2), "A", 7));
        Assert.Equal(new long[] { 0, 0, 0, 1 }, iso.Compteurs.DesignationsParSignal);
        Proche(2.08, iso.PremiereDecision("B", 9).AdversaireLePlusProche!.Value, "A7 à B9");
    }

    [Fact(DisplayName = "Chantier 1, S79 « retrait » (calage changé d'après le moteur : passe en diagonale, de (42 ; −9) vers (52 ; 0)) : W (50,41 ; −1,43), k_W 9 ; A7 (11 pas, 2,06 m, limite 11) est désigné au pas 2 ; seul signal : la passe va vers l'arrière ; il presse, motif « pressing », couvert par A4, jusqu'à la passe de B9 ; à la première décision de B9 il est à 1,59 m (relevé) ; avec le calage écrit par la spécification (passe dans l'axe, A7 en (47,5 ; 1,5)), le point de cadrage est sur le trajet du ballon et A7 coupe la passe (R57) : le ballon est à A")]
    public void S79_Retrait()
    {
        Partie p = Jouer("s79-retrait");
        Assert.Equal("6bc5.8314.6c7c", p.Empreinte);
        DecisionDesJoueurs d = DecisionDe(p, Vol, new[] { 4 });
        PhotoDeLInstant photo = p.Photos[1];
        DecisionDesJoueurs.PasseAttendue passe = d.LaPasseAttendue(photo)!;
        Assert.Equal(9L, passe.KW);
        Proche(50.41, passe.Wx + 52.5, "u de W");
        Proche(-1.43, -passe.Wy, "v de W");
        DecisionDesJoueurs.CandidatEnVol a7 = d.MesurerEnVol(photo, Vu(photo, "A", 7), passe);
        Assert.Equal((11L, true), (a7.Mesure!.Value.Pas, a7.Retenu));
        Proche(2.06, a7.Mesure.Value.Course, "course de A7");
        Assert.False(d.MesurerEnVol(photo, Vu(photo, "A", 4), passe).ATemps);
        Assert.Equal(new DecisionDesJoueurs.SignauxEnVol(false, false, true, false), d.LireLesSignaux(photo, Vu(photo, "A", 7), passe));

        Assert.Equal(Tous(7, 11), Designes(p, 2, 12));
        Assert.All(Enumerable.Range(2, 11), k => Assert.Equal(("pressing", "couverture"), (Motif(p.Au(k), "A", 7), Motif(p.Au(k), "A", 4))));
        Assert.Equal(new long[] { 0, 0, 1, 0 }, p.Compteurs.DesignationsParSignal);
        Assert.Equal("B", p.Lignes.OfType<Evenement>().Single(e => e.Genre == "controle").Equipe);
        Proche(1.59, p.PremiereDecision("B", 9).AdversaireLePlusProche!.Value, "A7 à B9");
        Proche(0.60, p.PremiereDecision("B", 9).Pression, "pression de B9 à sa première décision");

        // Le calage écrit par la spécification : la passe dans l'axe traverse le point de cadrage, le désigné la coupe.
        string racine = Variante("s79-retrait", o =>
        {
            foreach (JsonObject j in o["joueurs"]!.AsArray().Select(x => x!.AsObject()))
            {
                (string e, int n) = ((string)j["equipe"]!, (int)j["numero"]!);
                if ((e, n) == ("B", 6)) j["position"] = new JsonArray(40.0, 0.0);
                if ((e, n) == ("A", 7)) j["poste"] = new JsonArray(47.5, 1.5);
                if ((e, n) == ("A", 4)) j["poste"] = new JsonArray(39.5, 0.5);
            }
        });
        Partie axe = Jouer("s79-retrait", racine: racine);
        Assert.Equal(7, axe.Photos[2].DesignationDeA!.NumeroDuDefenseur);
        Evenement controle = axe.Lignes.OfType<Evenement>().Where(e => e.Genre == "controle").OrderBy(e => e.Pas).First();
        Assert.Equal(("A", 7), (controle.Equipe, controle.Joueur));
        Assert.Contains(axe.Trames, t => Motif(t, "A", 7) == "interception");
    }

    [Fact(DisplayName = "Chantier 1, test (3), S79 « loin » et « loin-cran-5 » : un candidat qui n'est pas à temps n'est jamais désigné pendant le vol, quel que soit effort_pressing : personne du pas 2 au pas 11, au cran 3 comme au cran 5 (rayon de sortie 12 m : A7 est à portée, pas à temps) ; à la réception, R115 joue comme aujourd'hui (A7 au pas 12) ; à la première décision de B9, personne à moins de 7,53 m (relevé)")]
    public void Test3_S79_Loin()
    {
        foreach ((string s, string empreinte) in new[] { ("s79-loin", "5b40.ff09.0034"), ("s79-loin-cran-5", "2d99.8630.814b") })
        {
            Partie p = Jouer(s);
            Assert.Equal(empreinte, p.Empreinte);
            Assert.Equal(Tous(0, 10), Designes(p, 2, 11));
            Assert.Equal(7, p.Photos[12].DesignationDeA!.NumeroDuDefenseur);
            Assert.Equal((0L, 0L), (p.Compteurs.PassesAvecUnDesigne, p.Compteurs.DesignationsEnVol));
            DecisionDesJoueurs d = DecisionDe(p, Vol, new[] { 4 });
            foreach (long k in Enumerable.Range(1, 10))
            {
                DecisionDesJoueurs.PasseAttendue passe = d.LaPasseAttendue(p.Photos[k])!;
                foreach (int n in new[] { 4, 7 }) Assert.False(d.MesurerEnVol(p.Photos[k], Vu(p.Photos[k], "A", n), passe).ATemps);
            }
            DecisionNotee n1 = p.PremiereDecision("B", 9);
            Proche(7.53, n1.AdversaireLePlusProche!.Value, "adversaire le plus proche de B9");
            Assert.Equal(0.0, n1.Pression);
            Assert.Equal(1L, p.Compteurs.PremieresDecisionsSansPression);
        }
        // Au cran 5, A7 est bien à portée pendant le vol (le réglage du joueur a son effet) : c'est le temps qui manque.
        Partie cran5 = Jouer("s79-loin-cran-5");
        DecisionDesJoueurs d5 = DecisionDe(cran5, Vol, new[] { 4 });
        Assert.Equal(12.0, d5.RayonDeSortie(Vu(cran5.Photos[1], "A", 7)), 9);
        Assert.True(d5.MesurerEnVol(cran5.Photos[1], Vu(cran5.Photos[1], "A", 7), d5.LaPasseAttendue(cran5.Photos[1])!).APortee);
    }

    // ================================================================== (5), (6), (11) : sur la photo

    [Fact(DisplayName = "Chantier 1, test (5), sur une passe plus longue (S79 avec B6 en (70 ; 0), pour qu'un joueur dépassé puisse être à temps), photo du pas 1 : A7 mis 1,6 m plus loin de son but que le point de réception W (plus que compensation.marge) est retenu (groupe G2, les dépassés qui reviennent) et il est plus haut que A4 ; c'est pourtant A4 (G1, non dépassé) qui est désigné : un dépassé n'est pris que si G1 est vide ; sans A4, c'est A7")]
    public void Test5_G2SeulementSiG1EstVide()
    {
        string racine = Variante("s79", o =>
        {
            foreach (JsonObject j in o["joueurs"]!.AsArray().Select(x => x!.AsObject()))
                if (((string)j["equipe"]!, (int)j["numero"]!) == ("B", 6)) j["position"] = new JsonArray(70.0, 0.0);
        });
        Partie p = Jouer("s79", racine: racine);
        DecisionDesJoueurs d = DecisionDe(p, Vol, new[] { 4 });
        DecisionDesJoueurs.PasseAttendue lue = d.LaPasseAttendue(p.Photos[1])!;
        // Un seul changement de la photo : la place de A7, derrière W (le but de A est en x = −52,5).
        PhotoDeLInstant photo = Avec(p.Photos[1], "A", 7, j => j with { X = lue.Wx + 1.6, Y = lue.Wy - 0.6, Vx = 0.0, Vy = 0.0 });
        d = DecisionDe(p, Vol, new[] { 4 });
        DecisionDesJoueurs.PasseAttendue passe = d.LaPasseAttendue(photo)!;
        Assert.Equal((lue.Wx, lue.Wy, lue.KW), (passe.Wx, passe.Wy, passe.KW));
        JoueurVu a4 = Vu(photo, "A", 4), a7 = Vu(photo, "A", 7);
        Assert.True(d.EstDepasse(photo, a7, passe.Attendu));
        Assert.False(d.EstDepasse(photo, a4, passe.Attendu));
        DecisionDesJoueurs.CandidatEnVol m7 = d.MesurerEnVol(photo, a7, passe), m4 = d.MesurerEnVol(photo, a4, passe);
        Assert.True(m7.Retenu && m4.Retenu, $"k_W {passe.KW}, W ({passe.Wx + 52.5} ; {-passe.Wy}) ; A7 {m7} ; A4 {m4}");
        Assert.True(a7.X > a4.X);
        Assert.Equal(4, Annonce(p, Vol, photo).Designation!.NumeroDuDefenseur);
        Assert.Equal(7, Annonce(p, Vol, Sans(photo, "A", 4)).Designation!.NumeroDuDefenseur);
    }

    [Fact(DisplayName = "Chantier 1, test (6) : chaque signal change l'option par un seul changement. Σ1 (passe lente) : sur la photo du pas 1 de « laterale », A7 rapproché de son point : « cadrer » devient « presser ». Σ4 (isolé) : la même photo sans B10 : « presser ». Σ2 (dos au jeu) : sur la photo du pas 1 de « en-retard », B9 qui court dans le sens du ballon : « presser » devient « cadrer ». Σ3 (vers l'arrière) : la direction du ballon seule, à 45° de l'axe but – receveur (borne comprise) : vrai ; à 46° : faux. Σ5 (mauvais contrôle) : après la réception, sur la photo du pas 11 de « laterale », le contrôle de B9 raté : « ferme » passe à « presse », même désigné. Sans signal : « cadrer », drapeau « ferme »")]
    public void Test6_ChaqueSignal()
    {
        Partie lat = Jouer("s79-laterale");
        PhotoDeLInstant photo = lat.Photos[1];
        // Sans signal.
        (bool annoncee, DesignationVue? sans) = Annonce(lat, Vol, photo);
        Assert.True(annoncee);
        Assert.Equal((7, DesignationDuDefenseur.Cadrage, DesignationDuDefenseur.Ferme), (sans!.NumeroDuDefenseur, sans.Option, sans.Declenchement));
        // Σ1 : A7 à 0,3 m de K* (41,01 ; 4,33) : il y est avant le ballon.
        DesignationVue s1 = Annonce(lat, Vol, Avec(photo, "A", 7, j => j with { X = Photo(40.8, 4.5).X, Y = Photo(40.8, 4.5).Y })).Designation!;
        Assert.Equal((7, DesignationDuDefenseur.Pressing, DesignationDuDefenseur.Presse), (s1.NumeroDuDefenseur, s1.Option, s1.Declenchement));
        // Σ4 : plus de soutien.
        DesignationVue s4 = Annonce(lat, Vol, Sans(photo, "B", 10)).Designation!;
        Assert.Equal((7, DesignationDuDefenseur.Pressing, DesignationDuDefenseur.Presse), (s4.NumeroDuDefenseur, s4.Option, s4.Declenchement));
        // R127 éteinte : « cadrer », sans drapeau, quel que soit le signal.
        DesignationVue r126 = Annonce(lat, new Regles(R126: true), Sans(photo, "B", 10)).Designation!;
        Assert.Equal((7, DesignationDuDefenseur.Cadrage, (string?)null), (r126.NumeroDuDefenseur, r126.Option, r126.Declenchement));

        // Σ2 : « en-retard », photo du pas 1 : dos au jeu seul. B9 qui court dans le sens du ballon (vers −x) ne l'est plus.
        Partie retard = Jouer("s79-en-retard");
        DesignationVue dos = Annonce(retard, Vol, retard.Photos[1]).Designation!;
        Assert.Equal((7, DesignationDuDefenseur.Pressing, DesignationDuDefenseur.Presse), (dos.NumeroDuDefenseur, dos.Option, dos.Declenchement));
        DesignationVue face = Annonce(retard, Vol, Avec(retard.Photos[1], "B", 9, j => j with { Vx = -1.0, Vy = 0.0 })).Designation!;
        Assert.Equal((7, DesignationDuDefenseur.Cadrage, DesignationDuDefenseur.Ferme), (face.NumeroDuDefenseur, face.Option, face.Declenchement));

        // Σ3 et Σ2 par la seule direction du ballon (la passe lue, un seul champ changé), receveur à l'arrêt.
        DecisionDesJoueurs d = DecisionDe(lat, Vol, new[] { 4 });
        DecisionDesJoueurs.PasseAttendue passe = d.LaPasseAttendue(photo)!;
        JoueurVu a7 = Vu(photo, "A", 7);
        // L'axe du but de A (x = −52,5) vers W, et sa perpendiculaire.
        double ax = passe.Wx + 52.5, ay = passe.Wy, na = Math.Sqrt(ax * ax + ay * ay);
        (ax, ay) = (ax / na, ay / na);
        DecisionDesJoueurs.PasseAttendue Vers(double degres, int sens)
        {
            double a = degres * Math.PI / 180.0, c = Math.Cos(a), s = Math.Sin(a);
            return passe with { Ex = sens * (c * ax - s * ay), Ey = sens * (s * ax + c * ay) };
        }
        Assert.Equal(new DecisionDesJoueurs.SignauxEnVol(false, false, false, false), d.LireLesSignaux(photo, a7, passe));
        foreach (double angle in new[] { 0.0, 30.0, 45.0, -45.0 })
        {
            Assert.Equal(new DecisionDesJoueurs.SignauxEnVol(false, false, true, false), d.LireLesSignaux(photo, a7, Vers(angle, +1)));
            Assert.Equal(new DecisionDesJoueurs.SignauxEnVol(false, true, false, false), d.LireLesSignaux(photo, a7, Vers(angle, -1)));
        }
        foreach (double angle in new[] { 46.0, 90.0, -46.0 })
        {
            Assert.False(d.LireLesSignaux(photo, a7, Vers(angle, +1)).Un);
            Assert.False(d.LireLesSignaux(photo, a7, Vers(angle, -1)).Un);
        }

        // Σ5 : après la réception. La photo du pas 11 : B9 tient le ballon, A7 désigné, « ferme ». Rien n'est annoncé au pas 12
        // sans signal ; le contrôle raté de B9 fait passer à « presse », même désigné.
        PhotoDeLInstant tenu = lat.Photos[11];
        Assert.Equal((BallonSurLeTerrain.Tenu, 7, DesignationDuDefenseur.Ferme), (tenu.Ballon.Etat, tenu.DesignationDeA!.NumeroDuDefenseur, tenu.DesignationDeA.Declenchement));
        PhotoDeLInstant rate = tenu with
        {
            Ballon = tenu.Ballon with { Etat = BallonSurLeTerrain.Libre, EquipeDuPorteur = null, NumeroDuPorteur = null },
            ControleRatePar = new JoueurNomme("B", 9),
        };
        DesignationVue s5 = Annonce(lat, Vol, rate).Designation!;
        Assert.Equal((9, 7, DesignationDuDefenseur.Pressing, DesignationDuDefenseur.Presse, 12L), (s5.NumeroDuPorteurVu, s5.NumeroDuDefenseur, s5.Option, s5.Declenchement, s5.Pas));
        // Jamais de retour : une désignation « presse » ne redevient pas « ferme » sans signal.
        PhotoDeLInstant presse = tenu with { DesignationDeA = tenu.DesignationDeA with { Option = DesignationDuDefenseur.Pressing, Declenchement = DesignationDuDefenseur.Presse } };
        (bool encore, DesignationVue? suite) = Annonce(lat, Vol, presse);
        Assert.True(!encore || suite!.Declenchement == DesignationDuDefenseur.Presse);
    }

    [Fact(DisplayName = "Chantier 1, R127.4 (lecture 3 de la relecture) : le mauvais contrôle lève R102 pour ce pas. Sur la photo du pas 11 de « laterale », désignation « presse », A4 reculé à plus de 8 m : A7, ni couvert ni dernier, vise le point de cadrage (motif « cadrage ») ; le contrôle de B9 raté : il vise le porteur (motif « pressing »), sans tacle tant que le ballon n'est pas tenu ; R127 éteinte : R102 n'est pas levée")]
    public void R127_SigmaCinqLeveR102()
    {
        Partie lat = Jouer("s79-laterale");
        PhotoDeLInstant tenu = Avec(lat.Photos[11], "A", 4, j => j with { X = Photo(30.0, 3.0).X, Y = Photo(30.0, 3.0).Y });
        tenu = tenu with { DesignationDeA = tenu.DesignationDeA! with { Option = DesignationDuDefenseur.Pressing, Declenchement = DesignationDuDefenseur.Presse } };
        PhotoDeLInstant rate = tenu with
        {
            Ballon = tenu.Ballon with { Etat = BallonSurLeTerrain.Libre, EquipeDuPorteur = null, NumeroDuPorteur = null },
            ControleRatePar = new JoueurNomme("B", 9),
        };
        Assert.Equal("cadrage", Decide(DecisionDe(lat, Vol, new[] { 4 }), tenu, 7).Motif);
        DecisionDesJoueurs d = DecisionDe(lat, Vol, new[] { 4 });
        Assert.Equal("pressing", Decide(d, rate, 7).Motif);
        Assert.Null(d.Decider(rate, Vu(rate, "A", 7), Hasard.Flux(1, "decision")).Geste);
        Assert.Equal("cadrage", Decide(DecisionDe(lat, new Regles(R126: true), new[] { 4 }), rate, 7).Motif);
    }

    [Fact(DisplayName = "Chantier 1, test (11), sur la photo du pas 3 de S79 (A7 désigné) : si R57 l'a envoyé au ballon (motif « interception » ou « ballon_libre » dans la photo), A7 ne peut plus être désigné : A4 prend la sortie (compteur (d), « il ne pouvait plus l'être ») ; sans A4, plus de désignation est annoncée (lecture 1 de la relecture)")]
    public void Test11_LeChasseurNEstJamaisDesigne()
    {
        Partie p = Jouer("s79");
        Assert.Equal(7, p.Photos[3].DesignationDeA!.NumeroDuDefenseur);
        foreach (string motif in new[] { "interception", "ballon_libre" })
        {
            PhotoDeLInstant chasseur = Avec(p.Photos[3], "A", 7, j => j with { Motif = motif });
            DecisionDesJoueurs d = DecisionDe(p, Vol, new[] { 4 });
            d.Preparer(chasseur, out IReadOnlyList<AnnonceDeDesignation> annonces);
            Assert.Equal(4, annonces.Single(a => a.Equipe == "A").Designation!.NumeroDuDefenseur);
            Assert.Equal(1L, d.CompteursDuPressingSurLaPasse.ChangementsEnVolParLeCasC);
            (bool annoncee, DesignationVue? seul) = Annonce(p, Vol, Sans(chasseur, "A", 4));
            Assert.True(annoncee);
            Assert.Null(seul);
        }
        // Gardé : sur la photo telle quelle, rien n'est annoncé.
        Assert.False(Annonce(p, Vol, p.Photos[3]).Annoncee);
    }

    [Fact(DisplayName = "Chantier 1, lecture 1 de la relecture, S79 « loin-cran-5 » : au pas 1, A7 est désigné sur le passeur B6 ; à la frappe personne n'est à temps : « plus de désignation » est annoncée (pas 2), A7 ne court pas vers le passeur")]
    public void Lecture1_PlusDeDesignationSurLePasseur()
    {
        Partie p = Jouer("s79-loin-cran-5");
        Assert.Equal((6, 7), (p.Photos[1].DesignationDeA!.NumeroDuPorteurVu, p.Photos[1].DesignationDeA!.NumeroDuDefenseur));
        Assert.Null(p.Photos[2].DesignationDeA);
        Assert.All(Enumerable.Range(2, 10), k => Assert.DoesNotContain(Motif(p.Au(k), "A", 7), new[] { "cadrage", "pressing" }));
    }

    // ================================================================== (8) R128, (9) R129

    [Theory(DisplayName = "Chantier 1, test (8), R128, variantes « engage » : le désigné en place n'est plus écarté faute de couverture : le compteur « désignations de période où il perd la sortie faute de couverture » vaut 0 (2, 3 et 1 sans R128) ; « s76-sans-regle-engage » et « s78-conduite-engage » : A3 garde la sortie jusqu'à la fin ; « s76-il-avance-engage » : A3 la garde du pas 26 au pas 55, puis A4 la prend par une désignation de période ordinaire (une autre cause que la couverture) ; les scènes d'origine ne changent pas")]
    [InlineData("s76-sans-regle", "deb7.2761.cbd1", 2L, 3L, "3f79.2ddb.64d6", 0L)]
    [InlineData("s76-il-avance", "15c9.3a31.4a20", 3L, 3L, "a33c.e444.cadb", 1L)]
    [InlineData("s78-conduite", "ec19.ea67.fcc6", 1L, 1L, "dfd3.ca21.5720", 0L)]
    public void Test8_SortantEngage(string scene, string empreinte, long fauteDeCouverture, long changements, string empreinteEngage, long changementsEngage)
    {
        Partie sans = Jouer(scene);
        Assert.Equal(empreinte, sans.Empreinte);
        Assert.Equal(fauteDeCouverture, sans.Compteurs.ChangementsFauteDeCouverture);
        Assert.Equal(changements, sans.Moteur.CompteursDeLaDesignation!.Changements(0));

        Partie avec = Jouer(scene + "-engage");
        Assert.Equal(empreinteEngage, avec.Empreinte);
        Assert.Equal(0L, avec.Compteurs.ChangementsFauteDeCouverture);
        Assert.Equal(changementsEngage, avec.Moteur.CompteursDeLaDesignation!.Changements(0));
        Assert.Equal(0L, avec.Moteur.CompteursDeLaDesignation!.AllersRetours[0]);
        // La variante est la scène d'origine avec l'interrupteur de R128 : les mêmes trames par l'interrupteur du moteur.
        Assert.Equal(Image(avec), Image(Jouer(scene, new Regles(R128: true))));

        long dernier = avec.Photos.Keys.Max();
        int[] designes = avec.Photos.Where(x => x.Value.DesignationDeA?.NumeroDuDefenseur != null).Select(x => x.Value.DesignationDeA!.NumeroDuDefenseur!.Value).ToArray();
        if (changementsEngage == 0) Assert.All(designes, n => Assert.Equal(3, n));
        else
        {
            Assert.Equal(Tous(3, 30), Designes(avec, 26, 55));
            Assert.Equal(Tous(4, (int)(dernier - 55)), Designes(avec, 56, dernier));
        }
    }

    [Fact(DisplayName = "Chantier 1, test (9), R129, sur une photo de S79 « loin » après la réception (B9 porteur à l'arrêt, A7 désigné, A4 de rang 1 à 2,2 m du point de cadrage) : A7 à rayon + 0,5 m de son point (8,5 m) est gardé, rien n'est annoncé ; à rayon + 1,5 m (9,5 m), A4 prend la sortie (cas (e) relu) ; R129 éteinte, ou « designation.marge_maintien » à 0 : A4 la prend dès 8,5 m ; à 7,5 m, A7 est gardé sans R129 ; la marge ne vaut que pour le désigné en place : un autre joueur à 8,5 m n'est pas de rang 1")]
    public void Test9_MargeDeMaintien()
    {
        Partie p = Jouer("s79-loin");
        PhotoDeLInstant b = p.Photos[12];
        Assert.Equal((BallonSurLeTerrain.Tenu, 9, 7), (b.Ballon.Etat, b.DesignationDeA!.NumeroDuPorteurVu, b.DesignationDeA.NumeroDuDefenseur));
        JoueurVu b9 = Vu(b, "B", 9);
        // Le point de cadrage de B9 à l'arrêt : 2 m devant lui, vers le but de A (x = −52,5).
        double gx = -52.5 - b9.X, gy = -b9.Y, ng = Math.Sqrt(gx * gx + gy * gy);
        (double kx, double ky) = (b9.X + 2.0 * gx / ng, b9.Y + 2.0 * gy / ng);
        PhotoDeLInstant Photo9(double distanceDeA7, int? designe = 7)
        {
            PhotoDeLInstant q = Avec(b, "B", 9, j => j with { Vx = 0.0, Vy = 0.0 });
            q = Avec(q, "A", 4, j => j with { X = kx - 2.2, Y = ky, Vx = 0.0, Vy = 0.0 });
            q = Avec(q, "A", 7, j => j with { X = kx, Y = ky + distanceDeA7, Vx = 0.0, Vy = 0.0 });
            return q with { DesignationDeA = b.DesignationDeA! with { Pas = b.Pas, NumeroDuDefenseur = designe } };
        }
        Regles r129 = new(R129: true);
        Assert.Equal(8.0, DecisionDe(p, r129, new[] { 4 }).RayonDeSortie(Vu(b, "A", 7)), 9);

        Assert.False(Annonce(p, r129, Photo9(8.5)).Annoncee);
        Assert.Equal(4, Annonce(p, r129, Photo9(9.5)).Designation!.NumeroDuDefenseur);
        Assert.Equal(4, Annonce(p, new Regles(), Photo9(8.5)).Designation!.NumeroDuDefenseur);
        Assert.False(Annonce(p, new Regles(), Photo9(7.5)).Annoncee);

        string racine = Variante("s79-loin", o => Reglage(o, "designation.marge_maintien", 0.0));
        Partie zero = Jouer("s79-loin", racine: racine);
        Assert.Equal(4, Annonce(zero, r129, Photo9(8.5)).Designation!.NumeroDuDefenseur);
        Assert.Equal(Image(Jouer("s79-loin", racine: racine)), Image(Jouer("s79-loin", r129, racine)));

        // La marge est pour le désigné en place seulement : A4 désigné, posé sur son point ; A7 à 8,5 m n'est pas de rang 1,
        // et quand A4 ne peut plus être désigné (R57 l'a pris), A7 n'est retenu qu'au rang 2 ou pas du tout, jamais au rang 1.
        DecisionDesJoueurs d = DecisionDe(p, r129, new[] { 4 });
        PhotoDeLInstant autre = Photo9(8.5, designe: 4);
        d.Preparer(autre, out IReadOnlyList<AnnonceDeDesignation> rien);
        Assert.DoesNotContain(rien, a => a.Equipe == "A");
        Assert.Equal(0L, CompteursDeLaDesignation.Match(d.CompteursDeLaDesignation.DesignationsAuRang2));
    }

    // ================================================================== (10) R130, S80

    [Fact(DisplayName = "Chantier 1, test (10), R130 : la fuite est la part de la vitesse du porteur qui l'éloigne du sortant : porteur latéral 0 ; fuite dans l'axe sortant – porteur, toute la vitesse (on retrouve R124) ; porteur qui vient au sortant 0 ; au même point 0 ; en biais, la projection. Le plafond de R124 à 2 m du point, porteur à 3 m/s qui vient au sortant : 2/6 + 3/7 = 0,762 (5,33 m/s) avec R124 seule, 2/6 = 0,333 (2,33 m/s) avec R130 ; porteur qui fuit dans l'axe : 0,762 avec ou sans R130 ; porteur latéral : 0,333 avec R130 (R130 sans R124 : voir S80)")]
    public void Test10_FuiteSeule()
    {
        Partie p = Jouer("s80");
        PhotoDeLInstant photo = p.Photos[10];
        JoueurVu Pose(JoueurVu j, double u, double v, double vu, double vv) => j with { X = Photo(u, v).X, Y = Photo(u, v).Y, Vx = vu, Vy = -vv };
        JoueurVu a3 = Pose(Vu(photo, "A", 3), 28.0, 0.0, 0.0, 0.0);
        JoueurVu Porteur(double vu, double vv) => Pose(Vu(photo, "B", 8), 35.0, 0.0, vu, vv);
        Assert.Equal(0.0, DecisionDesJoueurs.VitesseDeFuite(a3, Porteur(0.0, 3.0)), 12);
        Assert.Equal(3.0, DecisionDesJoueurs.VitesseDeFuite(a3, Porteur(3.0, 0.0)), 12);
        Assert.Equal(0.0, DecisionDesJoueurs.VitesseDeFuite(a3, Porteur(-3.0, 0.0)), 12);
        Assert.Equal(3.0 * Math.Cos(Math.PI / 4), DecisionDesJoueurs.VitesseDeFuite(a3, Porteur(3.0 * Math.Cos(Math.PI / 4), 3.0 * Math.Sin(Math.PI / 4))), 12);
        Assert.Equal(0.0, DecisionDesJoueurs.VitesseDeFuite(a3, Pose(Vu(photo, "B", 8), 28.0, 0.0, 3.0, 0.0)), 12);

        // Le plafond de R124 : A3 à 2 m de sa cible (30 ; 0).
        DecisionDesJoueurs r124 = DecisionDe(p, new Regles(R124: true), new[] { 3 }), r130 = DecisionDe(p, new Regles(R124: true, R130: true), new[] { 3 });
        (double cx, double cy) = Photo(30.0, 0.0);
        Assert.Equal(2.0 / 6.0 + 3.0 / 7.0, r124.AllureDApproche(a3, Porteur(-3.0, 0.0), cx, cy), 9);
        Assert.Equal(2.0 / 6.0, r130.AllureDApproche(a3, Porteur(-3.0, 0.0), cx, cy), 9);
        Assert.Equal(5.33, 7.0 * r124.AllureDApproche(a3, Porteur(-3.0, 0.0), cx, cy), 2);
        Assert.Equal(2.33, 7.0 * r130.AllureDApproche(a3, Porteur(-3.0, 0.0), cx, cy), 2);
        Assert.Equal(2.0 / 6.0 + 3.0 / 7.0, r130.AllureDApproche(a3, Porteur(3.0, 0.0), cx, cy), 9);
        Assert.Equal(2.0 / 6.0, r130.AllureDApproche(a3, Porteur(0.0, 3.0), cx, cy), 9);
    }

    [Fact(DisplayName = "Chantier 1, S80 « le porteur vient vers le sortant » : A3 est désigné au pas 6 dans les deux scènes (avant, le porteur est hors de son rayon de sortie). Avec R130 : il ne dépasse pas 4,4 m/s, reste toujours devant le porteur (au plus près, 0,27 m au pas 30), est en (32,15 ; 0) au pas 23 et finit en (29 ; 0), à 2 m du porteur arrêté. Sans R130 (« sans-regle », R124 seule) : il monte à 4,8 m/s et, au pas 24, il est en (33,20 ; 0), derrière le porteur (33,10 ; 0) qu'il a croisé (relevés). R130 sans R124 ne change rien. « il-fuit » : le porteur fuit dans l'axe, R130 ne change rien : les trames de « s77-il-fuit », A3 à 3,28 m au pas 36")]
    public void S80()
    {
        Partie avec = Jouer("s80"), sans = Jouer("s80-sans-regle");
        Assert.Equal(("e30d.2d97.51f8", "8346.62a1.f743"), (avec.Empreinte, sans.Empreinte));
        foreach (Partie p in new[] { avec, sans })
        {
            Assert.Equal(Tous(0, 5), Designes(p, 1, 5));
            Assert.Equal(Tous(3, 34), Designes(p, 6, 39));
            Assert.All(Enumerable.Range(6, 34), k => Assert.Equal("cadrage", Motif(p.Au(k), "A", 3)));
        }
        double VitesseMax(Partie p) => Enumerable.Range(1, 40).Max(k => Distance(UV(p.Au(k), "A", 3), UV(p.Au(k - 1), "A", 3)) / 0.1);
        Assert.InRange(VitesseMax(avec), 4.2, 4.4);
        Assert.InRange(VitesseMax(sans), 4.7, 4.9);
        // Avec R130, A3 reste devant le porteur (plus près de son but) à tous les pas ; sans, il le croise.
        Assert.All(Enumerable.Range(1, 40), k => Assert.True(UV(avec.Au(k), "A", 3).U < UV(avec.Au(k), "B", 8).U));
        Proche(32.15, UV(avec.Au(23), "A", 3).U, "A3 au pas 23, avec R130");
        Proche(0.27, Enumerable.Range(6, 35).Min(k => Distance(UV(avec.Au(k), "A", 3), UV(avec.Au(k), "B", 8))), "le plus près du porteur, avec R130");
        Proche(29.0, UV(avec.Au(40), "A", 3).U, "A3 à la fin, avec R130");
        Proche(33.20, UV(sans.Au(24), "A", 3).U, "A3 au pas 24, sans R130");
        Proche(33.10, UV(sans.Au(24), "B", 8).U, "B8 au pas 24");
        Assert.Contains(Enumerable.Range(1, 40), k => UV(sans.Au(k), "A", 3).U > UV(sans.Au(k), "B", 8).U);

        // R130 est sans effet sans R124 : la scène sans aucune des deux, puis avec R130 seule.
        string racine = Variante("s80", o => o.Remove("regles_allumees"));
        Assert.Equal(Image(Jouer("s80", racine: racine)), Image(Jouer("s80", new Regles(R130: true), racine)));

        Partie fuit = Jouer("s80-il-fuit"), origine = Jouer("s77-il-fuit");
        Assert.Equal("668e.980a.f22c", fuit.Empreinte);
        Assert.Equal(Image(origine), Image(fuit));
        Proche(3.28, Distance(UV(fuit.Au(36), "A", 3), UV(fuit.Au(36), "B", 8)), "A3 au porteur au pas 36");
        Assert.All(fuit.Photos.Values.Where(x => x.DesignationDeA?.NumeroDuDefenseur != null), x => Assert.Equal(3, x.DesignationDeA!.NumeroDuDefenseur));
    }

    // ================================================================== (12) miroir et mémoire

    [Fact(DisplayName = "Chantier 1, test (12) : S79 jouée par l'autre équipe (B défend le but en u = 105, positions tournées d'un demi-tour) : B7 est désigné au pas 2 et presse, B4 couvre, aux places en miroir de S79 à chaque pas ; aucune mémoire : sur la photo du pas 6, une Décision neuve et une Décision qui a d'abord décidé sur les photos 1 à 5 donnent les mêmes cibles")]
    public void Test12_MiroirEtMemoire()
    {
        Partie p = Jouer("s79");
        string racine = Variante("s79", o =>
        {
            foreach (JsonObject j in o["joueurs"]!.AsArray().Select(x => x!.AsObject()))
            {
                j["equipe"] = (string)j["equipe"]! == "A" ? "B" : "A";
                foreach (string cle in new[] { "position", "poste" })
                    if (j[cle] is JsonArray a) j[cle] = new JsonArray(105.0 - (double)a[0]!, -(double)a[1]!);
                if (j["geste"] is JsonObject g)
                {
                    JsonArray v = g["parametres"]!["point_vise"]!.AsArray();
                    g["parametres"]!["point_vise"] = new JsonArray(105.0 - (double)v[0]!, -(double)v[1]!);
                }
            }
            o["possession"] = "A";
            o["ballon"]!["porteur"]!["equipe"] = "A";
            o["lignes_defensives"] = new JsonObject { ["B"] = new JsonObject { ["membres"] = new JsonArray(4), ["meneur"] = 4 } };
            o["affichage"]!["pastille"]!["equipe"] = "B";
        });
        Partie m = Jouer("s79", racine: racine);
        Assert.Equal(Tous(7, 12), Enumerable.Range(2, 12).Select(k => m.Photos[k].DesignationDeB?.NumeroDuDefenseur ?? 0).ToArray());
        Assert.Equal((DesignationDuDefenseur.Pressing, DesignationDuDefenseur.Presse), (m.Photos[2].DesignationDeB!.Option, m.Photos[2].DesignationDeB!.Declenchement));
        foreach (long k in Enumerable.Range(1, 13))
            foreach (int n in new[] { 4, 7 })
            {
                (double U, double V) a = UV(p.Au(k), "A", n), b = UV(m.Au(k), "B", n);
                Assert.True(Math.Abs(a.U - (105.0 - b.U)) <= Tolerance && Math.Abs(a.V + b.V) <= Tolerance, $"pas {k}, joueur {n} : A ({a.U} ; {a.V}), B ({b.U} ; {b.V})");
                Assert.Equal(Motif(p.Au(k), "A", n), Motif(m.Au(k), "B", n));
            }

        DecisionDesJoueurs neuve = DecisionDe(p, Vol, new[] { 4 }), usee = DecisionDe(p, Vol, new[] { 4 });
        for (long k = 1; k < 6; k++)
            foreach (int n in new[] { 4, 7 }) Decide(usee, p.Photos[k], n);
        foreach (int n in new[] { 4, 7 })
        {
            Deplacement a = Decide(neuve, p.Photos[6], n), b = Decide(usee, p.Photos[6], n);
            Assert.Equal((a.CibleX, a.CibleY, a.Allure, a.Motif), (b.CibleX, b.CibleY, b.Allure, b.Motif));
        }
    }

    // ================================================================== les commandes

    private sealed record Resultat(int Code, string Sortie, string Erreurs)
    {
        public string[] Lignes => Sortie.Split('\n');
    }

    private static Resultat Lancer(string racine, params string[] args)
    {
        var sortie = new StringWriter { NewLine = "\n" };
        var erreurs = new StringWriter { NewLine = "\n" };
        int code = Application.Lancer(args, sortie, erreurs, racine);
        return new Resultat(code, sortie.ToString(), erreurs.ToString());
    }

    /// <summary>Des matchs d'une minute de jeu effectif : tout le circuit tourne, en une seconde.</summary>
    private static string RacineCourte()
    {
        string racine = Depot.CopieDesDonnees();
        Depot.Remplacer(racine, "donnees/reglages/agents.json", "\"valeur\": 16800", "\"valeur\": 600");
        return racine;
    }

    [Fact(DisplayName = "Chantier 1, commandes : « match --avec-pressing-sur-la-passe » dit que l'option est allumée, change l'empreinte, et son bloc « Pressing sur la passe » donne les compteurs (a) à (f) avec les règles allumées ; sans l'option, le bloc dit « éteint par défaut » et donne l'option, avec les relevés (a) et (c) ; « rejouer » avec la même option dit OUI et la même empreinte (l'outil voit ce qu'il juge), sans elle NON ; le moteur est rendu éteint après ; l'aide cite l'option")]
    public void Commandes_MatchEtRejouer()
    {
        string racine = RacineCourte();
        const string option = "--avec-pressing-sur-la-passe";
        Assert.Equal(option, CommandeMatch.DrapeauAvecPressingSurLaPasse);
        Resultat sans = Lancer(racine, "match", "--graine", "42");
        Assert.Equal(0, sans.Code);
        Assert.Contains(sans.Lignes, l => l == $"Pressing sur la passe (R126 à R130) : des signaux, pas des cibles ; éteint par défaut ; pour l'allumer : {option}.");
        Assert.Contains(sans.Lignes, l => l.StartsWith("  (a) Passes au sol vers un joueur de champ vues en vol : ") && l.Contains("avec un défenseur désigné pendant le vol (R126) : 0 "));
        Assert.Contains(sans.Lignes, l => l.StartsWith("  (c) À la première décision du receveur d'une passe au sol : "));
        Assert.DoesNotContain(sans.Lignes, l => l.Contains("allumé par l'option"));

        Resultat avec = Lancer(racine, "match", "--graine", "42", option);
        Assert.Equal(0, avec.Code);
        Assert.Contains($"Pressing sur la passe (R126 à R130) allumé par l'option {option} : éteint dans le jeu, l'empreinte n'est pas celle du jeu.", avec.Lignes);
        Assert.Contains("Pressing sur la passe (R126 à R130) : des signaux, pas des cibles ; règles allumées : R126, R127, R128, R129, R130.", avec.Lignes);
        foreach (string debut in new[] { "  (a) ", "  (b) Désignations en vol : ", "  (c) ", "  (d) Changements de désigné pendant un vol : ", "  (e) ", "  (f) " })
            Assert.Contains(avec.Lignes.SkipWhile(l => !l.StartsWith("Pressing sur la passe (R126 à R130) : ")), l => l.StartsWith(debut));
        Assert.Contains(avec.Lignes, l => l.Contains("pendant le vol d'une passe (R126) "));
        string Empreinte(Resultat r) => r.Lignes.Single(l => l.StartsWith("Empreinte : "));
        Assert.NotEqual(Empreinte(sans), Empreinte(avec));

        Resultat meme = Lancer(racine, "rejouer", "--graine", "42", "--sans-ouvrir", option);
        Assert.Equal(0, meme.Code);
        Assert.Contains("Identique au journal enregistré : OUI", meme.Lignes);
        Assert.Contains(Empreinte(avec), meme.Lignes);
        Assert.Contains(meme.Lignes, l => l.Contains($"allumé par l'option {option}"));
        Resultat autre = Lancer(racine, "rejouer", "--graine", "42", "--sans-ouvrir");
        Assert.Equal(Application.CodeErreur, autre.Code);
        Assert.Contains("Identique au journal enregistré : NON", autre.Lignes);
        // Rendu éteint : le match sans option redonne l'empreinte du jeu.
        Assert.Equal(Empreinte(sans), Empreinte(Lancer(racine, "match", "--graine", "42")));

        Resultat aide = Lancer(racine, "aide");
        Assert.Contains(aide.Lignes, l => l.TrimStart().StartsWith(option) && l.Contains("R126 à R130"));
    }

    [Theory(DisplayName = "Chantier 1, commandes : sur le moteur factice l'option est refusée en français, pour match comme pour rejouer, avec un Exemple")]
    [InlineData("match", "Exemple : ./simu match --graine 42 --avec-pressing-sur-la-passe")]
    [InlineData("rejouer", "Exemple : ./simu rejouer --graine 42 --avec-pressing-sur-la-passe")]
    public void Commandes_RefusSurLeFactice(string commande, string exemple)
    {
        string racine = Depot.CopieDesDonnees();
        Resultat r = Lancer(racine, commande, "--graine", "42", "--moteur", "factice", "--scenario", "essai", "--avec-pressing-sur-la-passe");
        Assert.Equal(Application.CodeErreur, r.Code);
        Assert.Contains("ne vaut que pour le moteur à agents", r.Erreurs);
        Assert.Contains(exemple, r.Erreurs);
        Assert.DoesNotContain("Exception", r.Erreurs);
    }

    [Fact(DisplayName = "Chantier 1, commandes : « lot --differencie --avec-pressing-sur-la-passe » joue les mêmes graines règles allumées, le dit en tête, écrit dans un autre dossier que le lot du jeu, et ses matchs ont d'autres empreintes ; le rapport donne les compteurs du pressing sur la passe dans les deux cas (des passes avec un désigné seulement avec l'option) ; sans --differencie, l'option est refusée et l'Exemple du message marche tel quel")]
    public void Commandes_LotDifferencie()
    {
        string racine = RacineCourte();
        const string option = "--avec-pressing-sur-la-passe";
        Resultat sans = Lancer(racine, "lot", "--matchs", "2", "--differencie");
        Resultat avec = Lancer(racine, "lot", "--matchs", "2", "--differencie", option);
        Assert.Equal((0, 0), (sans.Code, avec.Code));
        Assert.Contains(avec.Lignes, l => l.StartsWith($"Pressing sur la passe (R126 à R130) allumé par l'option {option} : éteint dans le jeu"));
        Assert.DoesNotContain(sans.Lignes, l => l.Contains("allumé par l'option"));
        Assert.Contains("Ce rapport est enregistré dans : sorties/lots/lot-agents-differencie-graines-1-a-2/rapport.txt", sans.Lignes);
        Assert.Contains("Ce rapport est enregistré dans : sorties/lots/lot-agents-differencie-pressing-sur-la-passe-graines-1-a-2/rapport.txt", avec.Lignes);
        Assert.Equal(LotDifferencie.Dossier(1, 2), "sorties/lots/lot-agents-differencie-graines-1-a-2");
        string Detail(string dossier) => File.ReadAllText(Path.Combine(racine, "sorties", "lots", dossier, "matchs.csv"));
        string[] e1 = Detail("lot-agents-differencie-graines-1-a-2").Split('\n').Skip(1).Where(l => l.Length > 0).Select(l => l.Split(';')[1]).ToArray();
        string[] e2 = Detail("lot-agents-differencie-pressing-sur-la-passe-graines-1-a-2").Split('\n').Skip(1).Where(l => l.Length > 0).Select(l => l.Split(';')[1]).ToArray();
        Assert.Equal(2, e1.Length);
        Assert.All(e1.Zip(e2), x => Assert.NotEqual(x.First, x.Second));
        const string ligne = "    Passes au sol vers un joueur de champ avec un défenseur désigné pendant le vol : ";
        Assert.Contains(" (0 sur ", sans.Lignes.Single(l => l.StartsWith(ligne)));
        Assert.DoesNotContain(" (0 sur ", avec.Lignes.Single(l => l.StartsWith(ligne)));
        foreach (Resultat r in new[] { sans, avec })
            Assert.Contains(r.Lignes, l => l.StartsWith("    Première décision du receveur d'une passe au sol, pression nulle : "));

        Resultat refus = Lancer(racine, "lot", "--matchs", "2", option);
        Assert.Equal(Application.CodeErreur, refus.Code);
        Assert.StartsWith("ERREUR : ", refus.Erreurs);
        Assert.Contains("--differencie", refus.Erreurs);
        string exemple = refus.Erreurs.Split('\n').Single(l => l.StartsWith("Exemple : ")).Substring("Exemple : ".Length);
        Assert.Equal($"./simu lot --matchs 20 --differencie {option}", exemple);
        Resultat marche = Lancer(racine, exemple.Split(' ').Skip(1).ToArray());
        Assert.Equal(0, marche.Code);
        Assert.Contains("Lot différencié : 20 matchs", marche.Sortie);
    }
}
