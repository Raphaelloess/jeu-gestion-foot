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

namespace Jeu.Tests.Agents;

/// <summary>
/// Chantier 2 de l'audit du 2026-12-20, « le tir et le gardien » (R131 dispersion selon la vitesse, R132 pied du tir, R133
/// chance du tir unique, R134 choix de la visée, R135 arrêt du gardien, R136 bissectrice, R137 le gardien monte, R138 il
/// sort ou il tient, R139 il court selon ses attributs ; spécification specs/moteur-de-match/05-chantier-2-tir-et-gardien.md
/// et sa note de relecture). Les dix tests de sens de la section 4, les scènes S81 à S87 et leurs variantes, et les tests
/// unitaires (interrupteurs, réglages, puissance du Noyau, modèle sans réduction de coût, commandes).
///
/// D'OÙ VIENNENT LES NOMBRES : ceux des scènes sont ceux du programme specs/moteur-de-match/calculs/tir_et_gardien.py, qui
/// fait foi. Les empreintes « allumé » et les compteurs d'un match sont « relevés » : ils décrivent ce que le moteur
/// montre aujourd'hui, ce ne sont pas des cibles.
///
/// Positions : repère de A, qui attaque vers u = 105 ; dans la photo et le journal, x = u − 52,5 et y = −v.
/// </summary>
public class TestsDuTirEtDuGardienChantier2
{
    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    /// <summary>Les neuf règles du chantier ; une situation en allume de plus par « regles_allumees ».</summary>
    private sealed record Regles(bool R131 = false, bool R132 = false, bool R133 = false, bool R134 = false, bool R135 = false,
        bool R136 = false, bool R137 = false, bool R138 = false, bool R139 = false)
    {
        public static readonly Regles Toutes = new(true, true, true, true, true, true, true, true, true);
        public InterrupteursDuTirEtDuGardien Interrupteurs => new(R131, R132, R133, R134, R135, R136, R137, R138, R139);
    }

    private sealed record Partie(EntreeDuMatch Entree, List<LigneDuJournal> Lignes, SortedDictionary<long, PhotoDeLInstant> Photos, MoteurAgents Moteur)
    {
        public Trame[] Trames => Lignes.OfType<Trame>().ToArray();
        public Trame Au(long pas) => Trames.Single(t => t.Pas == pas);
        public string Empreinte => ((Fin)Lignes[^1]).Empreinte;
        public Entete Entete => (Entete)Lignes[0];
        public Evenement[] Faits => Lignes.OfType<Evenement>().ToArray();
        public Evenement Tir => Faits.Single(e => e.Genre == "tir");
        public bool But => Faits.Any(e => e.Genre == "but");
        public ModeleDuTir Modele => Moteur.ModeleDuTir!;
        public CompteursDuTirEtDuGardien Compteurs => Moteur.CompteursDuTirEtDuGardien!;
    }

    private static MoteurAgents Moteur(Regles r, Func<PhotoDeLInstant, IReadOnlyList<AnnonceDeDesignation>>? observateur = null) =>
        new(Moteurs.ReglagesTactiquesNonLus, null, observateur)
        {
            AvecDispersionDuTir = r.R131, AvecPiedDuTir = r.R132, AvecChanceDuTirUnique = r.R133, AvecChoixDeLaVisee = r.R134,
            AvecArretDuGardien = r.R135, AvecGardienSurLaBissectrice = r.R136, AvecGardienQuiMonte = r.R137,
            AvecGardienSortOuTient = r.R138, AvecGardienSelonSesAttributs = r.R139,
        };

    private static Partie Jouer(string situation, Regles? r = null, string? racine = null)
    {
        var donnees = new DonneesDuJeu(racine ?? Depot.Racine);
        var photos = new SortedDictionary<long, PhotoDeLInstant>();
        MoteurAgents moteur = Moteur(r ?? new Regles(), p => { photos[p.Pas] = p; return null!; });
        EntreeDuMatch entree = CommandeSituation.Entree(donnees, moteur, donnees.LireSituation(situation), 1);
        return new Partie(entree, JournalDuMatch.Jouer(moteur, entree).Select(l => l.Ligne).ToList(), photos, moteur);
    }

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

    /// <summary>La scène du dépôt, avec exactement ces règles allumées (à la place de celles du fichier).</summary>
    private static Partie JouerAvec(string situation, params string[] regles) =>
        Jouer(situation, null, Variante(situation, o => o["regles_allumees"] = new JsonArray(regles.Select(r => (JsonNode)JsonValue.Create(r)!).ToArray())));

    private static JsonObject JoueurDe(JsonObject situation, string equipe, int numero) =>
        situation["joueurs"]!.AsArray().Select(j => j!.AsObject()).Single(j => (string)j["equipe"]! == equipe && (int)j["numero"]! == numero);

    private static JoueurDeTrame J(Trame t, string equipe, int numero) => (equipe == "A" ? t.JoueursA : t.JoueursB).Single(j => j.Numero == numero);

    private static string Motif(Trame t, string equipe, int numero) => J(t, equipe, numero).ChampsAjoutes[0].Valeur.EnJson().Trim('"');

    private static (double U, double V) UV(Trame t, string equipe, int numero)
    {
        PointCm p = J(t, equipe, numero).Position;
        return ((p.X + 5250) / 100.0, -p.Y / 100.0);
    }

    private static string Champ(Evenement e, string nom) => e.ChampPropre(nom)?.EnJson() ?? "(absent)";

    private static JoueurVu Vu(PhotoDeLInstant photo, string equipe, int numero) => photo.Joueurs.Single(j => j.Equipe == equipe && j.Numero == numero);

    /// <summary>La photo, avec un joueur changé (un seul changement).</summary>
    private static PhotoDeLInstant Avec(PhotoDeLInstant photo, string equipe, int numero, Func<JoueurVu, JoueurVu> changer) =>
        photo with { Joueurs = photo.Joueurs.Select(j => j.Equipe == equipe && j.Numero == numero ? changer(j) : j).ToArray() };

    /// <summary>La photo, avec un joueur de plus : la copie d'un autre, renumérotée et posée ailleurs.</summary>
    private static PhotoDeLInstant Plus(PhotoDeLInstant photo, JoueurVu modele, int numero, double x, double y) =>
        photo with { Joueurs = photo.Joueurs.Append(modele with { Numero = numero, Emplacement = null, X = x, Y = y }).ToArray() };

    private static JoueurVu AvecAttribut(JoueurVu j, string nom, long valeur) =>
        j with { Ecarts = Valeur.Objet(new[] { new Champ(nom, Valeur.De(valeur)) }) };

    private static void Proche(double attendu, double obtenu, string quoi, double tolerance = 0.005) =>
        Assert.True(Math.Abs(attendu - obtenu) <= tolerance, $"{quoi} : attendu {attendu.ToString(Invariant)}, obtenu {obtenu.ToString(Invariant)} (à {tolerance.ToString(Invariant)} près).");

    /// <summary>Toutes les trames, joueur par joueur (position, motif, geste) : deux parties identiques au bit près.</summary>
    private static string[] Image(Partie p) =>
        p.Trames.Select(t => string.Join(" ", t.JoueursA.Concat(t.JoueursB).Select(j =>
            $"{j.Numero}:{j.Position.X},{j.Position.Y}:{string.Join(",", j.ChampsAjoutes.Select(c => c.Nom + "=" + c.Valeur.EnJson()))}"))
            + $" ballon {t.Ballon.Position.X},{t.Ballon.Position.Y},{t.Ballon.HauteurCm}").ToArray();

    /// <summary>Un modèle du tir neuf, lu dans les réglages du dépôt, avec ces règles.</summary>
    private static ModeleDuTir Modele(Regles r, ReglagesDuMoteur? reglages = null)
    {
        var m = new ModeleDuTir(new LecteurDeReglages(reglages ?? ReglagesDuDepot.Value));
        r.Interrupteurs.Regler(m);
        return m;
    }

    private static readonly Lazy<ReglagesDuMoteur> ReglagesDuDepot = new(() => Jouer("s83").Entree.ReglagesMoteur);

    /// <summary>La photo du pas 1 de S83 (A10 en (89 ; 0), B1 en (103 ; 0)), base des photos fabriquées.</summary>
    private static readonly Lazy<PhotoDeLInstant> PhotoDeS83 = new(() => Jouer("s83").Photos[1]);

    private static readonly Regles Tir = new(R131: true, R132: true, R133: true, R134: true, R135: true);

    /// <summary>La Décision d'une scène telle que la boucle la construit, avec ces règles.</summary>
    private static DecisionDesJoueurs DecisionDe(Partie p, Regles r)
    {
        EtatDuMatch etat = MiseEnPlace.DepuisLeDepart(p.Entree);
        var impositions = ImpositionsDeLaSituation.Lire(p.Entree.Depart!, etat, p.Entree.Conditions.Terrain.LongueurCm);
        return new DecisionDesJoueurs(new LecteurDeReglages(p.Entree.ReglagesMoteur), 105.0, 68.0,
            new[] { new EquipeDeDecision("A", p.Entree.Equipes.A.Tactique), new EquipeDeDecision("B", p.Entree.Equipes.B.Tactique) },
            impositions.Postes.Select(x => new PosteImpose(x.Equipe, x.Numero, x.X, x.Y)).ToArray(),
            impositions.SansDecision(etat), null, impositions.AGesteImpose(etat))
        { TirEtGardien = r.Interrupteurs };
    }

    private static Deplacement Decide(DecisionDesJoueurs d, PhotoDeLInstant photo, string equipe, int numero) =>
        d.Decider(photo, Vu(photo, equipe, numero), Hasard.Flux(1, "decision")).Deplacement;

    // ================================================================== interrupteurs, réglages, Noyau

    [Fact(DisplayName = "Chantier 2, interrupteurs (hors du fichier de réglages) : les neuf règles R131 à R139 sont éteintes par défaut dans le jeu ; AvecTirEtGardien (l'option --avec-tir-et-gardien) les allume toutes et n'allume ni le chantier 1 ni les lots 1 et 2 ; chacune a son interrupteur ; une situation les allume par « regles_allumees », mêmes noms dans Données et dans le moteur ; aucune ne s'éteint par « regles_eteintes » ; le bandeau « gardien provisoire » ne tombe qu'avec R135, R136 et R138 ensemble")]
    public void Interrupteurs_EteintsParDefaut()
    {
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        bool[] Neuf() => new[] { m.AvecDispersionDuTir, m.AvecPiedDuTir, m.AvecChanceDuTirUnique, m.AvecChoixDeLaVisee, m.AvecArretDuGardien,
            m.AvecGardienSurLaBissectrice, m.AvecGardienQuiMonte, m.AvecGardienSortOuTient, m.AvecGardienSelonSesAttributs };
        Assert.All(Neuf(), Assert.False);
        Assert.False(m.AvecTirEtGardien);
        m.AvecTirEtGardien = true;
        Assert.All(Neuf(), Assert.True);
        Assert.True(m.AvecTirEtGardien);
        Assert.False(m.AvecPressingSurLaPasse);
        Assert.False(m.AvecFermetureDesLignes);
        Assert.False(m.AvecSortirOuTenir);
        // Un interrupteur n'éteint que sa règle : le groupe n'est « allumé » que si les neuf le sont.
        m.AvecGardienQuiMonte = false;
        Assert.Equal(new[] { true, true, true, true, true, true, false, true, true }, Neuf());
        Assert.False(m.AvecTirEtGardien);
        m.AvecTirEtGardien = false;
        Assert.All(Neuf(), Assert.False);

        string[] noms = { "dispersion_du_tir", "pied_du_tir", "chance_du_tir_unique", "choix_de_la_visee", "arret_du_gardien",
            "gardien_bissectrice", "gardien_monte", "gardien_sort_ou_tient", "gardien_attributs_de_course" };
        Assert.Equal(noms, new[] { MoteurAgents.RegleDispersionDuTir, MoteurAgents.ReglePiedDuTir, MoteurAgents.RegleChanceDuTirUnique,
            MoteurAgents.RegleChoixDeLaVisee, MoteurAgents.RegleArretDuGardien, MoteurAgents.RegleGardienBissectrice, MoteurAgents.RegleGardienMonte,
            MoteurAgents.RegleGardienSortOuTient, MoteurAgents.RegleGardienAttributsDeCourse });
        Assert.Equal(LectureDesSituations.ReglesQuOnPeutAllumer, MoteurAgents.ReglesQuOnPeutAllumer);
        foreach (string n in noms)
        {
            Assert.Contains(n, MoteurAgents.ReglesQuOnPeutAllumer);
            Assert.DoesNotContain(n, MoteurAgents.ReglesQuOnPeutEteindre);
        }

        Assert.True(InterrupteursDuTirEtDuGardien.Eteints.GardienEncoreProvisoire);
        Assert.False(InterrupteursDuTirEtDuGardien.Allumes.GardienEncoreProvisoire);
        Assert.True(new InterrupteursDuTirEtDuGardien(ArretDuGardien: true, GardienSurLaBissectrice: true).GardienEncoreProvisoire);
        Assert.False(new InterrupteursDuTirEtDuGardien(ArretDuGardien: true, GardienSurLaBissectrice: true, GardienSortOuTient: true).GardienEncoreProvisoire);
        Assert.False(InterrupteursDuTirEtDuGardien.Eteints.LitLesAttributsNouveaux);
        Assert.False(new InterrupteursDuTirEtDuGardien(PiedDuTir: true).LitLesAttributsNouveaux);
        Assert.True(new InterrupteursDuTirEtDuGardien(DispersionDuTir: true, PiedDuTir: true).LitLesAttributsNouveaux);
        Assert.True(new InterrupteursDuTirEtDuGardien(ArretDuGardien: true).LitLesAttributsNouveaux);
    }

    private static readonly (string Nom, double Valeur)[] ValeursDuChantier =
    {
        ("tir.vitesse_ref", 18), ("tir.sigma_h_ref", 2.0), ("tir.sigma_v_ref", 0.7), ("tir.exposant_h", 0.505), ("tir.exposant_v", 2.06),
        ("tir.facteur_cou_de_pied", 1.225), ("tir.part_vitesse_interieur", 0.91), ("tir.pied_faible_h", 1.37), ("tir.pied_faible_v", 1.21),
        ("tir.marge_min", 0.5), ("tir.nombre_de_points", 9), ("tir.part_vitesse_basse", 0.6), ("tir.part_vitesse_moyenne", 0.8), ("tir.part_vitesse_haute", 1.0),
        ("tir.bonus_tirs_de_loin", 0.05), ("gardien.reaction_lente", 0.144), ("gardien.reaction_vive", 0.055), ("gardien.plongeon_lent", 3),
        ("gardien.plongeon_vif", 4), ("gardien.part_envergure", 0.5), ("gardien.deplacement_plongeon", 0.65), ("gardien.part_extension", 0.7),
        ("gardien.hauteur_centre", 1.0), ("gardien.hauteur_centre_basse", 0.5), ("gardien.vitesse_laterale", 3.0), ("gardien.avancee_tir", 2),
        ("gardien.avancee_loin", 13.1), ("gardien.distance_loin", 52.5), ("gardien.distance_fermeture", 3),
    };

    private static ReglagesDuMoteur ReglagesAvec(string nom, double valeur) =>
        new(ReglagesDuDepot.Value.ParNom.Select(x => KeyValuePair.Create(x.Key, x.Key == nom ? valeur : x.Value)));

    [Fact(DisplayName = "Chantier 2, réglages : les 29 valeurs sont lues dans agents.json aux valeurs de la spécification (section 3), elles sont dans la liste des noms du moteur, et le modèle les demande toutes même éteint (aucune « non lue » dans l'en-tête) ; les valeurs limites admises passent ; une valeur hors de sa plage est refusée avec le nom du réglage (dont tir.marge_min à 1,22 : la hauteur « haut » passerait sous la mi-hauteur)")]
    public void Reglages()
    {
        ReglagesDuMoteur depot = ReglagesDuDepot.Value;
        Assert.Equal(ValeursDuChantier.Select(v => v.Nom), ModeleDuTir.ReglagesLus);
        Assert.Subset(NomsDesReglages.Tous.ToHashSet(), ModeleDuTir.ReglagesLus.ToHashSet());
        foreach ((string nom, double valeur) in ValeursDuChantier) Assert.Equal(valeur, depot.Demander(nom));
        Assert.Empty(Jouer("s81-sans-regle").Entete.Facultatifs.ReglagesMoteurNonLus!);

        ModeleDuTir m = Modele(new Regles());
        Assert.Equal((18.0, 2.0, 0.7, 0.505, 2.06, 1.225, 0.91, 1.37, 1.21), (m.VitesseRef, m.SigmaHRef, m.SigmaVRef, m.ExposantH, m.ExposantV, m.FacteurCouDePied, m.PartVitesseInterieur, m.PiedFaibleH, m.PiedFaibleV));
        Assert.Equal((0.5, 9, 0.05), (m.MargeMin, m.NombreDePoints, m.BonusTirsDeLoin));
        Assert.Equal(new[] { 0.6, 0.8, 1.0 }, m.PartsDeVitesse);
        Assert.Equal((0.144, 0.055, 3.0, 4.0, 0.5, 0.65, 0.7), (m.ReactionLente, m.ReactionVive, m.PlongeonLent, m.PlongeonVif, m.PartEnvergure, m.DeplacementPlongeon, m.PartExtension));
        Assert.Equal((1.0, 0.5, 3.0, 2.0, 13.1, 52.5, 3.0), (m.HauteurCentre, m.HauteurCentreBasse, m.VitesseLaterale, m.AvanceeTir, m.AvanceeLoin, m.DistanceLoin, m.DistanceFermeture));

        // Les bornes admises.
        foreach ((string nom, double bon) in new[] { ("tir.exposant_h", 0.0), ("tir.exposant_v", 0.0), ("tir.facteur_cou_de_pied", 1.0), ("tir.part_vitesse_interieur", 0.0),
                     ("tir.part_vitesse_interieur", 1.0), ("tir.pied_faible_h", 1.0), ("tir.pied_faible_v", 1.0), ("tir.marge_min", 0.0), ("tir.nombre_de_points", 2.0),
                     ("tir.nombre_de_points", 99.0), ("tir.part_vitesse_basse", 1.0), ("tir.bonus_tirs_de_loin", 0.0), ("gardien.reaction_vive", 0.0), ("gardien.reaction_vive", 0.144),
                     ("gardien.plongeon_vif", 3.0), ("gardien.deplacement_plongeon", 0.0), ("gardien.hauteur_centre", 2.44), ("gardien.hauteur_centre_basse", 0.0),
                     ("gardien.hauteur_centre_basse", 1.0), ("gardien.avancee_tir", 0.0), ("gardien.avancee_loin", 2.0), ("gardien.distance_fermeture", 0.0) })
            _ = new ModeleDuTir(new LecteurDeReglages(ReglagesAvec(nom, bon)));
        // Hors de la plage : refusé, le message nomme le réglage.
        foreach ((string nom, double mauvais) in new[] { ("tir.vitesse_ref", 0.0), ("tir.sigma_h_ref", 0.0), ("tir.sigma_v_ref", -1.0), ("tir.exposant_h", -0.1), ("tir.exposant_v", -0.1),
                     ("tir.facteur_cou_de_pied", 0.9), ("tir.part_vitesse_interieur", 1.1), ("tir.part_vitesse_interieur", -0.1), ("tir.pied_faible_h", 0.99), ("tir.pied_faible_v", 0.99),
                     ("tir.marge_min", 1.22), ("tir.marge_min", -0.1), ("tir.nombre_de_points", 1.0), ("tir.nombre_de_points", 4.5), ("tir.nombre_de_points", 100.0),
                     ("tir.part_vitesse_basse", 0.0), ("tir.part_vitesse_moyenne", 1.1), ("tir.part_vitesse_haute", -0.5), ("tir.bonus_tirs_de_loin", -0.01),
                     ("gardien.reaction_lente", 0.0), ("gardien.reaction_vive", -0.01), ("gardien.reaction_vive", 0.2), ("gardien.plongeon_lent", 0.0), ("gardien.plongeon_vif", 2.9),
                     ("gardien.part_envergure", 0.0), ("gardien.deplacement_plongeon", -0.1), ("gardien.part_extension", 0.0), ("gardien.part_extension", 0.1),
                     ("gardien.hauteur_centre", 2.5), ("gardien.hauteur_centre", -0.1), ("gardien.hauteur_centre_basse", 1.1), ("gardien.hauteur_centre_basse", -0.1),
                     ("gardien.vitesse_laterale", 0.0), ("gardien.avancee_tir", -1.0), ("gardien.avancee_loin", 1.9), ("gardien.distance_loin", 35.0), ("gardien.distance_fermeture", -1.0) })
            Assert.Contains(nom, Assert.ThrowsAny<Exception>(() => new ModeleDuTir(new LecteurDeReglages(ReglagesAvec(nom, mauvais)))).Message);
    }

    [Fact(DisplayName = "Chantier 2, Noyau : Maths.Exponentielle et Maths.Puissance (la loi vitesse-précision de R131 élève un rapport à une puissance non entière) : e^0 = 1 exactement, e^1, e^−1, e^10 et e^±700 à 1e-13 près en relatif ; 2^10 = 1024, 9^0,5 = 3, (23/18)^0,505 et (23/18)^2,06 aux valeurs du programme ; x^0 = 1, 0^e = 0, 1^e = 1 ; croissante en x ; refus d'un exposant hors de ±700, d'un nombre négatif, infini ou non numérique, et de 0 à une puissance négative")]
    public void Noyau_ExponentielleEtPuissance()
    {
        static void Relatif(double attendu, double obtenu) => Assert.True(Math.Abs(obtenu - attendu) <= 1e-13 * Math.Abs(attendu), $"attendu {attendu:R}, obtenu {obtenu:R}");
        Assert.Equal(1.0, Maths.Exponentielle(0.0));
        Relatif(2.718281828459045, Maths.Exponentielle(1.0));
        Relatif(0.36787944117144233, Maths.Exponentielle(-1.0));
        Relatif(22026.465794806718, Maths.Exponentielle(10.0));
        Relatif(1.0142320547350045e304, Maths.Exponentielle(700.0));
        Relatif(9.85967654375977e-305, Maths.Exponentielle(-700.0));
        Relatif(1024.0, Maths.Puissance(2.0, 10.0));
        Relatif(3.0, Maths.Puissance(9.0, 0.5));
        Relatif(Math.Pow(23.0 / 18.0, 0.505), Maths.Puissance(23.0 / 18.0, 0.505));
        Relatif(Math.Pow(23.0 / 18.0, 2.06), Maths.Puissance(23.0 / 18.0, 2.06));
        Assert.Equal(1.0, Maths.Puissance(5.0, 0.0));
        Assert.Equal(1.0, Maths.Puissance(0.0, 0.0));
        Assert.Equal(0.0, Maths.Puissance(0.0, 2.5));
        Assert.Equal(1.0, Maths.Puissance(1.0, 2.06));
        double avant = 0.0;
        for (double x = 0.1; x < 3.0; x += 0.1)
        {
            double p = Maths.Puissance(x, 2.06);
            Assert.True(p > avant);
            avant = p;
        }
        Assert.Throws<ArgumentOutOfRangeException>(() => Maths.Exponentielle(700.1));
        Assert.Throws<ArgumentOutOfRangeException>(() => Maths.Exponentielle(-700.1));
        Assert.Throws<ArgumentOutOfRangeException>(() => Maths.Exponentielle(double.NaN));
        Assert.Throws<ArgumentOutOfRangeException>(() => Maths.Puissance(-1.0, 2.0));
        Assert.Throws<ArgumentOutOfRangeException>(() => Maths.Puissance(double.PositiveInfinity, 2.0));
        Assert.Throws<ArgumentOutOfRangeException>(() => Maths.Puissance(double.NaN, 2.0));
        Assert.Throws<ArgumentOutOfRangeException>(() => Maths.Puissance(0.0, -1.0));
    }

    // ================================================================== outils des scènes

    private static readonly string[] ReglesDuTir = { "dispersion_du_tir", "pied_du_tir", "chance_du_tir_unique", "choix_de_la_visee", "arret_du_gardien" };

    /// <summary>La scène du dépôt changée par le test, avec exactement ces règles (aucune : la clé est retirée).</summary>
    private static Partie JouerChange(string situation, Action<JsonObject> changer, string[]? regles = null, IDecision? decision = null, Action<DecisionNotee>? notes = null, string? racine = null)
    {
        racine ??= Depot.CopieDesDonnees();
        string chemin = Path.Combine(racine, "donnees", "situations", situation + ".json");
        JsonObject o = JsonNode.Parse(File.ReadAllText(chemin))!.AsObject();
        changer(o);
        if (regles != null)
        {
            o.Remove("regles_allumees");
            if (regles.Length > 0) o["regles_allumees"] = new JsonArray(regles.Select(r => (JsonNode)JsonValue.Create(r)!).ToArray());
        }
        File.WriteAllText(chemin, o.ToJsonString());
        var donnees = new DonneesDuJeu(racine);
        var photos = new SortedDictionary<long, PhotoDeLInstant>();
        var moteur = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus, decision, p => { photos[p.Pas] = p; return null!; }) { NotesDuPorteur = notes };
        EntreeDuMatch entree = CommandeSituation.Entree(donnees, moteur, donnees.LireSituation(situation), 1);
        return new Partie(entree, JournalDuMatch.Jouer(moteur, entree).Select(l => l.Ligne).ToList(), photos, moteur);
    }

    private static Partie JouerLesRegles(string situation, params string[] regles) => JouerChange(situation, _ => { }, regles);

    private static JsonArray Nombres(params double[] v) => new(v.Select(x => (JsonNode)JsonValue.Create(x)!).ToArray());

    /// <summary>Un joueur de champ de B de plus sur la photo (la copie de A10, passée dans l'autre équipe).</summary>
    private static PhotoDeLInstant AvecDefenseur(PhotoDeLInstant photo, double x, double y, int numero = 4) =>
        Plus(photo, Vu(photo, "A", 10) with { Equipe = "B", EstGardien = false, Vx = 0.0, Vy = 0.0 }, numero, x, y);

    private static JoueurVu AvecAttributs(JoueurVu j, params (string Nom, long Valeur)[] attributs) =>
        j with { Ecarts = Valeur.Objet(attributs.Select(a => new Champ(a.Nom, Valeur.De(a.Valeur)))) };

    private static PhotoDeLInstant BallonTenuEn(PhotoDeLInstant photo, string equipe, int numero, double x, double y) =>
        Avec(photo, equipe, numero, j => j with { X = x, Y = y }) with { Ballon = photo.Ballon with { X = x, Y = y } };

    private static (double X, double Y) Place(Trame t, string equipe, int numero)
    {
        PointCm p = J(t, equipe, numero).Position;
        return (p.X / 100.0, p.Y / 100.0);
    }

    private static double Ecart((double X, double Y) a, (double X, double Y) b) => Math.Sqrt((a.X - b.X) * (a.X - b.X) + (a.Y - b.Y) * (a.Y - b.Y));

    private static double P(long somme) => (double)somme / ModeleDuTir.Unite;

    // ================================================================== R131, R132 : la dispersion, le pied (S81, S82)

    [Theory(DisplayName = "R131, S81 « la force disperse » (R131 seule allumée ; nombres de calculs/tir_et_gardien.py) : A10 en (94 ; 0) vise le coin à 0,5 m du poteau, tirages −1 et +1. À 18 m/s (intérieur, 2,0° et 0,7°) le ballon franchit en [−3,58 ; 1,15], dans le cadre : but ; à 23 m/s (cou-de-pied, 2,77° et 1,42°) en [−3,74 ; 1,31], à côté ; sans la règle, 4° et 3° aux deux vitesses : [−4,01 ; 1,64] ; sous pression (B4 à 1 m, E = 1,75) : [−3,90 ; 1,27]. La ligne « tir » porte « vitesse » et « surface » seulement règle allumée, jamais « pied_du_tir » ni « p_estime »")]
    [InlineData("s81", "[-3.58,1.15]", "cadre", "18.00", "\"interieur\"")]
    [InlineData("s81-vitesse-23", "[-3.74,1.31]", "non_cadre", "23.00", "\"cou_de_pied\"")]
    [InlineData("s81-sans-regle", "[-4.01,1.64]", "non_cadre", "(absent)", "(absent)")]
    [InlineData("s81-vitesse-23-sans-regle", "[-4.01,1.64]", "non_cadre", "(absent)", "(absent)")]
    [InlineData("s81-pression", "[-3.90,1.27]", "non_cadre", "18.00", "\"interieur\"")]
    public void R131_S81_LaForceDisperse(string situation, string franchit, string issue, string vitesse, string surface)
    {
        Partie p = Jouer(situation);
        Evenement tir = p.Tir;
        Assert.Equal((franchit, issue, vitesse, surface), (Champ(tir, "franchit"), tir.Issue, Champ(tir, "vitesse"), Champ(tir, "surface")));
        Assert.Equal(("[-3.16,1.00]", "(absent)", "(absent)"), (Champ(tir, "vise_but"), Champ(tir, "pied_du_tir"), Champ(tir, "p_estime")));
        Assert.Equal(issue == "cadre", p.But);
    }

    [Theory(DisplayName = "R132, S82 « le mauvais pied » (R131 et R132 ; nombres du programme) : B4 à 2 m à la droite du droitier A10 ferme son pied fort : pied faible, 4,11° et 1,27°, « franchit » [−4,03 ; 1,29], « pied_du_tir » faible ; B4 à sa gauche : pied fort, [−3,79 ; 1,23] ; « pied_faible » 100 : le même point que le pied fort, « pied_du_tir » quand même faible")]
    [InlineData("s82", "[-4.03,1.29]", "\"faible\"")]
    [InlineData("s82-gauche", "[-3.79,1.23]", "\"fort\"")]
    [InlineData("s82-ambidextre", "[-3.79,1.23]", "\"faible\"")]
    public void R132_S82_LeMauvaisPied(string situation, string franchit, string pied)
    {
        Evenement tir = Jouer(situation).Tir;
        Assert.Equal((franchit, pied, "18.00", "\"interieur\"", "non_cadre"), (Champ(tir, "franchit"), Champ(tir, "pied_du_tir"), Champ(tir, "vitesse"), Champ(tir, "surface"), tir.Issue));
    }

    [Fact(DisplayName = "R131, R132, test de sens 2 sur les scènes : R132 seule allumée ne change rien (S82 sans aucune règle, même empreinte, pas de champ « pied_du_tir ») ; R131 seule sur S82 donne le point du pied fort, sans champ « pied_du_tir » ; R132, 4 : un « pied_du_tir » écrit par la situation passe avant la photo (S81, personne autour : « faible » imposé, le ballon franchit plus loin que du pied fort) ; un « pied_du_tir » inconnu rendu par une Décision factice : anomalie technique, aucun tir")]
    public void R132_Interrupteurs_EtPiedImpose()
    {
        Partie rien = JouerLesRegles("s82"), seule = JouerLesRegles("s82", "pied_du_tir"), r131 = JouerLesRegles("s82", "dispersion_du_tir");
        Assert.Equal(rien.Empreinte, seule.Empreinte);
        Assert.Equal(Image(rien), Image(seule));
        Assert.Equal(("(absent)", "(absent)"), (Champ(seule.Tir, "pied_du_tir"), Champ(seule.Tir, "surface")));
        Assert.NotEqual(rien.Empreinte, r131.Empreinte);
        Assert.Equal(("[-3.79,1.23]", "(absent)"), (Champ(r131.Tir, "franchit"), Champ(r131.Tir, "pied_du_tir")));

        Partie impose = JouerChange("s81", o => JoueurDe(o, "A", 10)["geste"]!["parametres"]!["pied_du_tir"] = "faible", new[] { "dispersion_du_tir", "pied_du_tir" });
        // σ_h = 2,0 × 1,37 = 2,74° : 0,58 m d'écart au lieu de 0,42 m.
        Assert.Equal(("\"faible\"", "non_cadre"), (Champ(impose.Tir, "pied_du_tir"), impose.Tir.Issue));
        Partie libre = JouerChange("s81", _ => { }, new[] { "dispersion_du_tir", "pied_du_tir" });
        Assert.Equal(("\"fort\"", "[-3.58,1.15]"), (Champ(libre.Tir, "pied_du_tir"), Champ(libre.Tir, "franchit")));

        // La branche de la Physique qu'on n'atteint qu'avec une Décision factice (Données refuse le mot à la lecture).
        var factice = new DecisionFactice((photo, j) => new Intention(new Deplacement(j.X, j.Y, 0.0, "placement"),
            j.Equipe == "A" && photo.Pas == 0 ? new Geste("TIRER", Valeur.Objet(new[] { new Champ("vise_but", Valeur.Liste(new[] { Valeur.Reel(-3.16), Valeur.Reel(1.0) })), new Champ("pied_du_tir", Valeur.De("gauche")) })) : null));
        Partie refus = JouerChange("s81", o => { JsonObject a10 = JoueurDe(o, "A", 10); a10["statut"] = "libre"; a10["geste"] = null; }, new[] { "dispersion_du_tir", "pied_du_tir" }, factice);
        Assert.DoesNotContain(refus.Faits, e => e.Genre == "tir");
        Evenement anomalie = Assert.Single(refus.Faits, e => e.Genre == "anomalie_technique");
        Assert.Contains("« pied_du_tir » du geste vaut « gauche » : on attend « fort » ou « faible »", Champ(anomalie, "raison"));
    }

    private sealed class DecisionFactice : IDecision
    {
        private readonly Func<PhotoDeLInstant, JoueurVu, Intention> _intention;
        public DecisionFactice(Func<PhotoDeLInstant, JoueurVu, Intention> intention) { _intention = intention; }
        public Intention Decider(PhotoDeLInstant photo, JoueurVu joueur, Hasard flux) => _intention(photo, joueur);
    }

    [Fact(DisplayName = "R131, R132, tests de sens 4 et 5 sur le modèle : valeurs de la section 3 (tireur à 50, E = 1 : 2,0° et 0,7° à 18 m/s à l'intérieur ; 2,77° et 1,42° à 23 m/s au cou-de-pied ; seuil 20,93 m/s) ; plus de vitesse donne un σ_h plus grand et un σ_v plus grand encore en proportion ; le pied faible ne donne jamais un σ plus petit (×1,37 et ×1,21 à 50, ×1 à 100, ×1,74 et ×1,42 à 0) ; R131 éteinte : 4° et 3° à toute vitesse, sans surface ; R132 sans R131 : sans effet")]
    public void R131_R132_Dispersion()
    {
        JoueurVu a10 = Vu(PhotoDeS83.Value, "A", 10);
        ModeleDuTir m = Modele(new Regles(R131: true, R132: true));
        Assert.Equal(23.0, m.VitesseMaximaleDuTir(a10));
        DispersionDuTir d18 = m.Dispersion(a10, 18.0, ModeleDuTir.PiedFort, 1.0), d23 = m.Dispersion(a10, 23.0, ModeleDuTir.PiedFort, 1.0);
        Assert.Equal((2.0, 0.7, "interieur"), (d18.SigmaH, d18.SigmaV, d18.Surface));
        Proche(2.773, d23.SigmaH, "σ_h à 23 m/s", 0.0005);
        Proche(1.421, d23.SigmaV, "σ_v à 23 m/s", 0.0005);
        Assert.Equal("cou_de_pied", d23.Surface);
        Assert.Equal("interieur", m.Dispersion(a10, 0.91 * 23.0, ModeleDuTir.PiedFort, 1.0).Surface);
        Assert.Equal("cou_de_pied", m.Dispersion(a10, 20.94, ModeleDuTir.PiedFort, 1.0).Surface);

        double avantH = 0.0, avantV = 0.0, avantRapport = 0.0;
        for (double v = 8.0; v <= 23.0; v += 0.5)
        {
            DispersionDuTir d = m.Dispersion(a10, v, ModeleDuTir.PiedFort, 1.0);
            Assert.True(d.SigmaH > avantH && d.SigmaV > avantV && d.SigmaV / d.SigmaH > avantRapport, $"à {v} m/s");
            (avantH, avantV, avantRapport) = (d.SigmaH, d.SigmaV, d.SigmaV / d.SigmaH);
            foreach ((long pf, double fh, double fv) in new[] { (0L, 1.74, 1.42), (50L, 1.37, 1.21), (100L, 1.0, 1.0) })
            {
                DispersionDuTir faible = m.Dispersion(AvecAttributs(a10, ("pied_faible", pf)), v, ModeleDuTir.PiedFaible, 1.0);
                Assert.True(faible.SigmaH >= d.SigmaH && faible.SigmaV >= d.SigmaV);
                Proche(fh, faible.SigmaH / d.SigmaH, "F_h", 1e-9);
                Proche(fv, faible.SigmaV / d.SigmaV, "F_v", 1e-9);
            }
        }

        ModeleDuTir eteint = Modele(new Regles()), sansR131 = Modele(new Regles(R132: true)), sansR132 = Modele(new Regles(R131: true));
        foreach (ModeleDuTir x in new[] { eteint, sansR131 })
            foreach (double v in new[] { 10.0, 18.0, 23.0 })
                Assert.Equal(new DispersionDuTir(4.0, 3.0, 1.5, null), x.Dispersion(a10, v, ModeleDuTir.PiedFaible, 1.5));
        Assert.Equal(sansR132.Dispersion(a10, 18.0, ModeleDuTir.PiedFort, 1.0), sansR132.Dispersion(a10, 18.0, ModeleDuTir.PiedFaible, 1.0));
    }

    [Fact(DisplayName = "R132, 1 et 2, le pied sur la photo : « faible » seulement si l'adversaire de champ le plus proche est à « pression.rayon » (4 m) ou moins ET du côté du pied fort ; au-delà du rayon, de l'autre côté, exactement sur la droite tireur – point visé, ou deux adversaires à égale distance de part et d'autre : « fort » ; un gaucher : l'inverse ; le gardien adverse et un partenaire ne comptent pas ; attributs absents : droitier, 50")]
    public void R132_PiedDuTir()
    {
        PhotoDeLInstant photo = PhotoDeS83.Value;
        ModeleDuTir m = Modele(new Regles(R131: true, R132: true));
        string Pied(PhotoDeLInstant p, double viseY = 0.0) => m.PiedDuTir(p, Vu(p, "A", 10), viseY);
        // A attaque vers x = +52,5 : la droite du tireur est du côté des y négatifs.
        Assert.Equal("fort", Pied(photo));
        Assert.Equal("faible", Pied(AvecDefenseur(photo, 36.5, -2.0)));
        Assert.Equal("fort", Pied(AvecDefenseur(photo, 36.5, 2.0)));
        Assert.Equal("faible", Pied(AvecDefenseur(photo, 36.5, -4.0)));
        Assert.Equal("fort", Pied(AvecDefenseur(photo, 36.5, -4.01)));
        Assert.Equal("fort", Pied(AvecDefenseur(photo, 38.5, 0.0)));
        Assert.Equal("fort", Pied(AvecDefenseur(AvecDefenseur(photo, 36.5, -2.0), 36.5, 2.0, 5)));
        Assert.Equal("faible", Pied(AvecDefenseur(AvecDefenseur(photo, 36.5, -2.0), 36.5, 3.0, 5)));
        // Le point visé déplace la droite : un adversaire devant, un peu à gauche de l'axe, est à droite de la droite vers le coin gauche.
        Assert.Equal("fort", Pied(AvecDefenseur(photo, 38.5, 0.1), 0.0));
        Assert.Equal("faible", Pied(AvecDefenseur(photo, 38.5, 0.1), 3.16));
        // Un gaucher.
        PhotoDeLInstant gaucher = Avec(photo, "A", 10, j => j with { Ecarts = Valeur.Objet(new[] { new Champ("pied", Valeur.De("gauche")) }) });
        Assert.Equal("gauche", ModeleDuTir.PiedFortDe(Vu(gaucher, "A", 10)));
        Assert.Equal("faible", Pied(AvecDefenseur(gaucher, 36.5, 2.0)));
        Assert.Equal("fort", Pied(AvecDefenseur(gaucher, 36.5, -2.0)));
        // Ni le gardien adverse ni un partenaire.
        Assert.Equal("fort", Pied(Avec(photo, "B", 1, j => j with { X = 36.5, Y = -1.0 })));
        Assert.Equal("fort", Pied(Plus(photo, Vu(photo, "A", 10), 9, 36.5, -1.0)));
        Assert.Equal(("droit", 50L, 50L), (ModeleDuTir.PiedFortDe(Vu(photo, "A", 10)), ModeleDuTir.AttributOuDefaut(Vu(photo, "A", 10), "pied_faible"), ModeleDuTir.AttributOuDefaut(Vu(photo, "B", 1), "reflexes")));
    }

    // ================================================================== R133, R134, R135 : la chance du tir, la visée, l'arrêt (S83)

    [Theory(DisplayName = "R133, R134, R135, S83 « il choisit son coin » (R131 à R135 ; nombres du programme) : A10 à 16 m face au but, B1 sur la bissectrice à 2 m de sa ligne. Il frappe fort (23 m/s, cou-de-pied), à ras de terre, dans un coin ; les deux coins sont à égalité exacte, l'ordre fixe prend sa droite : « vise_but » [−3,16 ; 0], « p_estime » 0,379, et le tir exact est un but. Un défenseur sur la ligne de ce coin : l'autre coin. Gardien décalé : le côté ouvert, moins fort (18,40 m/s, intérieur), 0,904. Réflexes 80 : 0,287 ; réflexes 20 : 0,458")]
    [InlineData("s83", "[-3.16,0.00]", "23.00", "\"cou_de_pied\"", "0.379")]
    [InlineData("s83-defenseur", "[3.16,0.00]", "23.00", "\"cou_de_pied\"", "0.379")]
    [InlineData("s83-gardien-decale", "[2.37,0.00]", "18.40", "\"interieur\"", "0.904")]
    [InlineData("s83-reflexes-80", "[-3.16,0.00]", "23.00", "\"cou_de_pied\"", "0.287")]
    [InlineData("s83-reflexes-20", "[-3.16,0.00]", "23.00", "\"cou_de_pied\"", "0.458")]
    public void R134_S83_IlChoisitSonCoin(string situation, string vise, string vitesse, string surface, string pEstime)
    {
        Partie p = Jouer(situation);
        Evenement tir = p.Tir;
        Assert.Equal((vise, vitesse, surface, pEstime, "\"fort\""), (Champ(tir, "vise_but"), Champ(tir, "vitesse"), Champ(tir, "surface"), Champ(tir, "p_estime"), Champ(tir, "pied_du_tir")));
        // Le tir est exact (sans erreur) : il franchit là où il vise, et c'est un but.
        Assert.Equal((vise, "cadre"), (Champ(tir, "franchit"), tir.Issue));
        Assert.True(p.But);
        Assert.DoesNotContain(p.Faits, e => e.Genre == "arret");
    }

    [Fact(DisplayName = "R133, R134, S83 sur le modèle (nombres du programme) : coin bas à 23 m/s, somme entière 3 785 642 850 (p = 0,3786), la même pour les deux coins ; à 18,4 m/s, 0,1499 ; le meilleur en haut 0,292, à mi-hauteur 0,252 : bas > haut > mi-hauteur ; le choix est le rang (largeur 8, hauteur 0, vitesse la plus forte) ; R134 choisit sur la somme brute et rend la plus grande somme sans contre (p0 de R113) ; R134 éteinte (R133 seule avec R131, R132, R135) : le point de R42 à pleine force, avec son « p_estime » ; R133 éteinte : pas de « p_estime », la visée choisie reste")]
    public void R133_R134_S83_SurLeModele()
    {
        PhotoDeLInstant photo = PhotoDeS83.Value;
        JoueurVu a10 = Vu(photo, "A", 10);
        ModeleDuTir m = Modele(Tir);
        double coin = -m.LargeurVisee(8);
        Assert.Equal(3.16, m.LargeurVisee(8), 12);
        Assert.Equal((-m.LargeurVisee(0), 0.0), (m.LargeurVisee(8), m.LargeurVisee(4)));
        Assert.Equal((0.0, 1.22, 1.94), (m.HauteurVisee(0), m.HauteurVisee(1), Math.Round(m.HauteurVisee(2), 12)));
        Assert.Equal(3785642850L, m.SommeDeLaChance(photo, a10, coin, 0.0, 23.0));
        Assert.Equal(3785642850L, m.SommeDeLaChance(photo, a10, -coin, 0.0, 23.0));
        Proche(0.1499, P(m.SommeDeLaChance(photo, a10, coin, 0.0, 0.8 * 23.0)), "p à 18,4 m/s", 0.00005);
        long Meilleur(int hauteur) => Enumerable.Range(0, 9).SelectMany(k => new[] { 0.6, 0.8, 1.0 }.Select(part => m.SommeDeLaChance(photo, a10, -m.LargeurVisee(k), m.HauteurVisee(hauteur), part * 23.0))).Max();
        Proche(0.3786, P(Meilleur(0)), "meilleur p à ras de terre", 0.00005);
        Proche(0.2920, P(Meilleur(2)), "meilleur p en haut", 0.00005);
        Proche(0.2517, P(Meilleur(1)), "meilleur p à mi-hauteur", 0.00005);

        ViseeDuTir v = m.ChoisirLaVisee(photo, a10);
        Assert.Equal((coin, 0.0, 23.0, 3785642850L, 8, 0, 2), (v.ViseY, v.ViseH, v.Vitesse, v.Somme, v.RangDuPoint, v.RangDeLaHauteur, v.RangDeLaVitesse));
        Assert.Equal(3785642850L, v.SommeSansContre);
        // Le défenseur de S83 « defenseur » sur la ligne du coin droit : la somme avec contre tombe, la somme sans contre reste.
        PhotoDeLInstant bouche = AvecDefenseur(photo, 40.5, -0.79);
        ViseeDuTir autre = m.ChoisirLaVisee(bouche, Vu(bouche, "A", 10));
        Assert.Equal((-coin, 3785642850L, 3785642850L, 0), (autre.ViseY, autre.Somme, autre.SommeSansContre, autre.RangDuPoint));
        Assert.Equal(0L, m.SommeDeLaChance(bouche, Vu(bouche, "A", 10), coin, 0.0, 23.0));
        Assert.Equal(3785642850L, m.SommeDeLaChance(bouche, Vu(bouche, "A", 10), coin, 0.0, 23.0, sansContre: true));

        // R134 éteinte : le point de R42 (le coin éloigné du gardien, à 1 m du poteau) à pleine force ; R133 le note.
        Partie sansChoix = JouerLesRegles("s83", "dispersion_du_tir", "pied_du_tir", "chance_du_tir_unique", "arret_du_gardien");
        Assert.Equal("23.00", Champ(sansChoix.Tir, "vitesse"));
        Assert.NotEqual("[-3.16,0.00]", Champ(sansChoix.Tir, "vise_but"));
        Assert.Equal(Champ(JouerLesRegles("s83").Tir, "vise_but"), Champ(sansChoix.Tir, "vise_but"));
        Assert.NotEqual("(absent)", Champ(sansChoix.Tir, "p_estime"));
        // R133 éteinte : la visée de R134 reste (la même fonction la choisit), sans « p_estime ».
        Partie sansChance = JouerLesRegles("s83", "dispersion_du_tir", "pied_du_tir", "choix_de_la_visee", "arret_du_gardien");
        Assert.Equal(("[-3.16,0.00]", "23.00", "(absent)"), (Champ(sansChance.Tir, "vise_but"), Champ(sansChance.Tir, "vitesse"), Champ(sansChance.Tir, "p_estime")));
        // Tout éteint : ni visée choisie, ni champ nouveau.
        Partie rien = JouerLesRegles("s83");
        Assert.Equal(("(absent)", "(absent)", "(absent)", "(absent)"), (Champ(rien.Tir, "vitesse"), Champ(rien.Tir, "surface"), Champ(rien.Tir, "pied_du_tir"), Champ(rien.Tir, "p_estime")));
    }

    [Theory(DisplayName = "R133, test de sens 8, le test exact de la fonction unique (S83, coin bas droit à 23 m/s, sans puis avec le défenseur B4) : pour chacun des 196 nœuds (z1 ; z2) de la grille, la Physique, avec ces tirages imposés, les joueurs de champ figés et le gardien qui décide, donne l'issue que la somme du porteur a comptée (but ou non), aucun écart ; la somme des poids des buts est la somme du modèle, celle du programme (3 785 642 850 ; 0 avec B4, 140 nœuds contrés), et celle du calcul sans réduction de coût")]
    [InlineData("s83", 3785642850L, 0)]
    [InlineData("s83-defenseur", 0L, 140)]
    public void R133_TestExact_196Noeuds(string situation, long sommeAttendue, int contresAttendus)
    {
        string racine = Depot.CopieDesDonnees();
        Partie reference = Jouer(situation);
        PhotoDeLInstant photo = reference.Photos[1];
        JoueurVu a10 = Vu(photo, "A", 10);
        ModeleDuTir m = Modele(Tir);
        double coin = -m.LargeurVisee(8);
        DispersionDuTir d = m.Dispersion(a10, 23.0, m.PiedDuTir(photo, a10, coin), m.FacteurDErreur(photo, a10, "tir"));
        GardienAuTir? gardien = m.GardienAdverse(photo, "A");
        long somme = 0;
        int contres = 0;
        var ecarts = new List<string>();
        for (int i = 0; i < 14; i++)
            for (int k = 0; k < 14; k++)
            {
                double z1 = ModeleDuTir.Z[i], z2 = ModeleDuTir.Z[k];
                Partie p = JouerChange(situation, o =>
                {
                    JsonObject geste = JoueurDe(o, "A", 10)["geste"]!.AsObject();
                    geste["parametres"]!["vise_but"] = Nombres(coin, 0.0);
                    geste["parametres"]!["vitesse"] = 23.0;
                    geste["erreur"] = "imposee";
                    geste["tirages"] = Nombres(z1, z2);
                }, racine: racine);
                TrajectoireDeTir t = ModeleDuTir.Trajectoire(a10.X, a10.Y, 52.5, 1, coin, 0.0, 23.0, d, z1, z2);
                bool compte = !m.Contre(photo, a10, t) && ModeleDuTir.Cadre(t) && !m.Arrete(gardien, a10.X, a10.Y, 52.5, 1, t);
                if (compte != p.But) ecarts.Add($"({z1} ; {z2}) : compté {compte}, Physique {(p.But ? "but" : p.Tir.Issue)}");
                if (p.But) somme += ModeleDuTir.Poids[i] * ModeleDuTir.Poids[k];
                if (p.Tir.Issue == "contre") contres++;
            }
        Assert.Empty(ecarts);
        Assert.Equal(sommeAttendue, somme);
        Assert.Equal(somme, m.SommeDeLaChance(photo, a10, coin, 0.0, 23.0));
        Assert.Equal(somme, m.SommeDeReference(photo, a10, coin, 0.0, 23.0));
        Assert.Equal(contresAttendus, contres);
    }

    [Fact(DisplayName = "R133, réductions de coût sans effet sur les résultats (relecture, point 7) : sur des photos variées (tireur dans l'axe, excentré, près, loin, sous pression, pied faible, défenseurs dans le cône et hors du cône, gardien décalé, avancé, absent), la somme de chacun des 81 candidats est celle du calcul sans réduction, nœud par nœud ; et le choix de R134 est le candidat de plus grande somme, dans l'ordre fixe (vitesse la plus forte, hauteur la plus basse, largeur la plus grande dans le repère du tireur)")]
    public void R133_ReductionsDeCout_SansEffet()
    {
        PhotoDeLInstant b = PhotoDeS83.Value;
        var photos = new List<PhotoDeLInstant>
        {
            b,
            Avec(b, "A", 10, j => j with { X = 30.0, Y = 12.0 }),
            Avec(b, "A", 10, j => j with { X = 44.0, Y = -6.0, Vx = 4.0, Vy = 1.0 }),
            Avec(b, "A", 10, j => j with { X = 20.0, Y = -3.0 }),
            AvecDefenseur(b, 36.5, -2.0),
            AvecDefenseur(AvecDefenseur(b, 40.5, -0.79), 42.0, 0.5, 5),
            AvecDefenseur(AvecDefenseur(AvecDefenseur(b, 45.0, 1.2), 48.0, -2.5, 5), 39.0, 9.0, 6),
            Avec(b, "B", 1, j => j with { Y = -1.5 }),
            Avec(b, "B", 1, j => j with { X = 44.0, Y = 0.5 }),
            Avec(b, "B", 1, j => j with { X = 53.0 }),
            b with { Joueurs = b.Joueurs.Where(j => !j.EstGardien).ToArray() },
        };
        ModeleDuTir m = Modele(Tir);
        foreach (PhotoDeLInstant photo in photos)
        {
            JoueurVu a10 = Vu(photo, "A", 10);
            (long Somme, int V, int H, int Y)? meilleur = null;
            for (int iv = 2; iv >= 0; iv--)
                for (int ih = 0; ih < 3; ih++)
                    for (int iy = 8; iy >= 0; iy--)
                    {
                        double y = -m.LargeurVisee(iy), h = m.HauteurVisee(ih), v = m.PartsDeVitesse[iv] * 23.0;
                        long somme = m.SommeDeLaChance(photo, a10, y, h, v);
                        Assert.Equal(m.SommeDeReference(photo, a10, y, h, v), somme);
                        if (meilleur == null || somme > meilleur.Value.Somme) meilleur = (somme, iv, ih, iy);
                    }
            ViseeDuTir choix = m.ChoisirLaVisee(photo with { Pas = photo.Pas }, a10);
            Assert.Equal(meilleur!.Value, (choix.Somme, choix.RangDeLaVitesse, choix.RangDeLaHauteur, choix.RangDuPoint));
        }
    }

    [Fact(DisplayName = "R133, R134, tests de sens 3, 6 et 10 : un tir central à 11 m a un p plus grand qu'un tir à 25 m excentré de 15 m, gardien sur la bissectrice (0,8116 contre une somme nulle) ; un défenseur ajouté sur la ligne du point choisi ne fait jamais monter le p du meilleur candidat ; deux photos identiques donnent la même visée ; les deux équipes, en miroir, font le même choix (même somme, mêmes rangs, point opposé)")]
    public void R133_R134_TestsDeSens()
    {
        PhotoDeLInstant b = PhotoDeS83.Value;
        ModeleDuTir m = Modele(Tir);
        DecisionDesJoueurs decision = DecisionDe(Jouer("s83"), Regles.Toutes with { R137 = false, R138 = false, R139 = false });
        // Sens 3. À 11 m dans l'axe ; à 25 m excentré de 15 m (20 m de la ligne) ; le gardien sur sa cible de R136.
        PhotoDeLInstant Tireur(double profondeur, double y)
        {
            (double cp, double cy) = decision.CibleSurLaBissectrice(profondeur, y);
            return Avec(Avec(b, "A", 10, j => j with { X = 52.5 - profondeur, Y = y }), "B", 1, j => j with { X = 52.5 - cp, Y = cy });
        }
        PhotoDeLInstant pres = Tireur(11.0, 0.0), loin = Tireur(20.0, 15.0);
        long sommePres = m.ChoisirLaVisee(pres, Vu(pres, "A", 10)).Somme, sommeLoin = m.ChoisirLaVisee(loin, Vu(loin, "A", 10)).Somme;
        Assert.True(sommePres > sommeLoin);
        Proche(0.8116, P(sommePres), "p à 11 m", 0.00005);
        Assert.Equal(0L, sommeLoin);

        // Sens 6.
        ViseeDuTir libre = m.ChoisirLaVisee(b, Vu(b, "A", 10));
        for (double part = 0.1; part < 1.0; part += 0.1)
            foreach (double decalage in new[] { -0.6, 0.0, 0.6 })
            {
                PhotoDeLInstant avec = AvecDefenseur(b, 36.5 + part * 16.0, part * libre.ViseY + decalage);
                Assert.True(m.ChoisirLaVisee(avec, Vu(avec, "A", 10)).Somme <= libre.Somme, $"défenseur à {part:0.0} de la ligne, décalé de {decalage}");
            }

        // Sens 10. La même photo, refaite : même réponse. Le miroir (symétrie par rapport au centre du terrain, l'équipe attaque dans l'autre sens).
        PhotoDeLInstant scene = AvecDefenseur(Avec(b, "B", 1, j => j with { Y = -1.5 }), 36.5, -2.0);
        PhotoDeLInstant copie = scene with { Joueurs = scene.Joueurs.ToArray() };
        ViseeDuTir un = m.ChoisirLaVisee(scene, Vu(scene, "A", 10)), deux = m.ChoisirLaVisee(copie, Vu(copie, "A", 10));
        Assert.Equal(un, deux);
        PhotoDeLInstant miroir = scene with
        {
            SensDeA = -scene.SensDeA,
            Joueurs = scene.Joueurs.Select(j => j with { X = -j.X, Y = -j.Y, Vx = -j.Vx, Vy = -j.Vy }).ToArray(),
            Ballon = scene.Ballon with { X = -scene.Ballon.X, Y = -scene.Ballon.Y },
        };
        ViseeDuTir enMiroir = m.ChoisirLaVisee(miroir, Vu(miroir, "A", 10));
        Assert.Equal((-un.ViseY, un.ViseH, un.Vitesse, un.Somme, un.SommeSansContre, un.RangDuPoint, un.RangDeLaHauteur, un.RangDeLaVitesse),
            (enMiroir.ViseY, enMiroir.ViseH, enMiroir.Vitesse, enMiroir.Somme, enMiroir.SommeSansContre, enMiroir.RangDuPoint, enMiroir.RangDeLaHauteur, enMiroir.RangDeLaVitesse));
        Assert.Equal("faible", m.PiedDuTir(miroir, Vu(miroir, "A", 10), -un.ViseY));
    }

    [Fact(DisplayName = "R135, l'arrêt du gardien (valeurs de la section 3 et de S83, programme) : gardien de 180 cm, réflexes 50 : t_r = 0,0995 s, v_p = 3,5 m/s, r0 = 0,90 m, r_p = 1,91 m, τ_p = 0,289 s ; les trois branches de ce qu'il couvre (sans bouger, plongeon, déplacement puis plongeon) ; coin bas de S83, Δ = 2,94 m : arrêté à 13,8 m/s (C = 3,85) et à 18,4 m/s (3,07), but à 23 m/s (2,61) ; test de sens 7 : des réflexes plus élevés ou une taille plus grande ne font jamais baisser C ; plan du gardien borné à sa ligne (derrière sa ligne, il arrête sur la ligne) ; tireur dans ce plan ou derrière, trajectoire qui ne coupe pas le plan du but, pas de gardien : pas d'arrêt ; posture basse en « fermeture_gardien » (exemple 2 : Δ = 0,59 m, arrêté ; debout, 1,05 m, but) ; R135 éteinte : R69, la portée en largeur")]
    public void R135_Arret()
    {
        PhotoDeLInstant photo = PhotoDeS83.Value;
        JoueurVu a10 = Vu(photo, "A", 10);
        ModeleDuTir m = Modele(Tir);
        GardienAuTir g = m.GardienAdverse(photo, "A")!;
        Proche(0.0995, g.Reaction, "t_r", 1e-9);
        Proche(3.5, g.VitesseDePlongeon, "v_p", 1e-9);
        Proche(0.90, g.PorteeSansBouger, "r0", 1e-9);
        Proche(1.91, g.PorteeDePlongeon, "r_p", 1e-9);
        Proche(0.2886, g.DureeDuPlongeon, "τ_p", 0.0001);
        Assert.Equal((50.5, 2.0, 1.0), (g.PlanX, g.Avancee, g.HauteurDuCentre));
        // Les trois branches.
        Assert.Equal(g.PorteeSansBouger, m.Couverture(g, 0.05));
        Assert.Equal(g.PorteeSansBouger, m.Couverture(g, g.Reaction));
        Proche(0.90 + 3.5 * 0.1, m.Couverture(g, g.Reaction + 0.1), "plongeon", 1e-9);
        Proche(1.91, m.Couverture(g, g.Reaction + g.DureeDuPlongeon), "fin du plongeon", 1e-9);
        Proche(1.91 + 3.0 * 0.5, m.Couverture(g, g.Reaction + g.DureeDuPlongeon + 0.5), "déplacement puis plongeon", 1e-9);

        double coin = -m.LargeurVisee(8);
        DispersionDuTir exact = m.Dispersion(a10, 23.0, "fort", 1.0);
        TrajectoireDeTir Frappe(double vitesse, JoueurVu? tireur = null, double viseY = double.NaN) =>
            ModeleDuTir.Trajectoire((tireur ?? a10).X, (tireur ?? a10).Y, 52.5, 1, double.IsNaN(viseY) ? coin : viseY, 0.0, vitesse, exact, 0.0, 0.0);
        foreach ((double vitesse, double tg, double c, bool arrete) in new[] { (13.8, 1.03, 3.85, true), (18.4, 0.78, 3.07, true), (23.0, 0.62, 2.61, false) })
        {
            TrajectoireDeTir t = Frappe(vitesse);
            double temps = (g.PlanX - a10.X) / t.Vx;
            Proche(tg, temps, $"t_g à {vitesse}", 0.005);
            Proche(c, m.Couverture(g, temps), $"C à {vitesse}", 0.005);
            Assert.Equal(arrete, m.Arrete(g, a10.X, a10.Y, 52.5, 1, t));
        }

        // Sens 7.
        foreach (double temps in new[] { 0.0, 0.08, 0.12, 0.2, 0.3, 0.4, 0.6, 1.0, 1.5 })
        {
            double C(long reflexes, long taille) => m.Couverture(m.GardienAdverse(Avec(photo, "B", 1, j => AvecAttributs(j, ("reflexes", reflexes), ("taille", taille))), "A")!, temps);
            for (long r = 0; r < 100; r += 10)
                foreach (long taille in new[] { 150L, 180L, 210L })
                    Assert.True(C(r + 10, taille) >= C(r, taille), $"réflexes {r}, taille {taille}, t = {temps}");
            for (long taille = 150; taille < 210; taille += 10)
                foreach (long r in new[] { 0L, 50L, 100L })
                    Assert.True(C(r, taille + 10) >= C(r, taille), $"taille {taille}, réflexes {r}, t = {temps}");
        }

        // Derrière sa ligne : son plan est la ligne, son avancée 0.
        GardienAuTir derriere = m.GardienAdverse(Avec(photo, "B", 1, j => j with { X = 53.0 }), "A")!;
        Assert.Equal((52.5, 0.0, 53.0), (derriere.PlanX, derriere.Avancee, derriere.X));
        Assert.True(m.Arrete(derriere, a10.X, a10.Y, 52.5, 1, Frappe(13.8)));
        // Tireur dans le plan du gardien, ou derrière lui : pas d'arrêt, même à bout portant sur lui.
        JoueurVu passe = a10 with { X = 50.5, Y = 3.0 }, derriereLui = a10 with { X = 51.5, Y = 0.0 };
        Assert.False(m.Arrete(g, passe.X, passe.Y, 52.5, 1, Frappe(13.8, passe, 0.0)));
        Assert.False(m.Arrete(g, derriereLui.X, derriereLui.Y, 52.5, 1, Frappe(13.8, derriereLui, 0.0)));
        // Juste devant ce plan (0,2 m), un tir vers le haut du but le traverse à 0,22 m de haut, à 0,78 m de son centre : il le
        // touche sans bouger (r0 = 0,90 m). Le même tir à ras de terre passe à 1,0 m de son centre : but (exemple 2 de la spécification).
        JoueurVu devant = a10 with { X = 50.3, Y = 0.0 };
        Assert.True(m.Arrete(g, devant.X, devant.Y, 52.5, 1, ModeleDuTir.Trajectoire(devant.X, devant.Y, 52.5, 1, 0.0, 2.4, 13.8, exact, 0.0, 0.0)));
        Assert.False(m.Arrete(g, devant.X, devant.Y, 52.5, 1, Frappe(13.8, devant, 0.0)));
        // Trajectoire qui ne coupe pas le plan du but ; pas de gardien.
        TrajectoireDeTir enArriere = ModeleDuTir.Vol(0.0, 16.0, 1, 23.0, -1.0, 0.0, 1.0, 0.0);
        Assert.False(enArriere.Coupe);
        Assert.False(m.Arrete(g, a10.X, a10.Y, 52.5, 1, enArriere));
        Assert.False(ModeleDuTir.Cadre(enArriere));
        Assert.False(m.Arrete(null, a10.X, a10.Y, 52.5, 1, Frappe(13.8)));
        Assert.Null(m.GardienAdverse(photo with { Joueurs = photo.Joueurs.Where(j => !j.EstGardien).ToArray() }, "A"));
        Assert.Null(m.GardienAdverse(photo, "B"));

        // Exemple 2 : A9 en (95 ; 0), B1 en (96 ; 0), tir exact au coin bas droit, 23 m/s.
        JoueurVu a9 = a10 with { X = 42.5 };
        PhotoDeLInstant ferme = Avec(photo, "B", 1, j => j with { X = 43.5, Motif = "fermeture_gardien" }), debout = Avec(photo, "B", 1, j => j with { X = 43.5, Motif = "gardien" });
        GardienAuTir bas = m.GardienAdverse(ferme, "A")!, haut = m.GardienAdverse(debout, "A")!;
        Assert.Equal((0.5, 1.0), (bas.HauteurDuCentre, haut.HauteurDuCentre));
        TrajectoireDeTir boutPortant = Frappe(23.0, a9);
        Assert.True(m.Arrete(bas, a9.X, a9.Y, 52.5, 1, boutPortant));
        Assert.False(m.Arrete(haut, a9.X, a9.Y, 52.5, 1, boutPortant));

        // R135 éteinte : R69. Portée 1,2 m + 6 m/s × (durée du vol − 0,3 s), en largeur seulement, au plan du but.
        ModeleDuTir r69 = Modele(new Regles());
        GardienAuTir g69 = r69.GardienAdverse(photo, "A")!;
        Assert.Equal((50.5, 0.0, 0.0), (g69.X, g69.Y, g69.Reaction));
        Assert.False(r69.Arrete(g69, a10.X, a10.Y, 52.5, 1, Frappe(23.0)));   // 1,2 + 4 × (0,709 − 0,35) = 2,64 m, moins que 3,16 m
        Assert.True(r69.Arrete(g69, a10.X, a10.Y, 52.5, 1, Frappe(13.8)));    // 1,2 + 4 × (1,182 − 0,35) = 4,53 m
        // R69 ne lit pas la hauteur : le même tir vers le haut du coin est arrêté de même.
        Assert.True(r69.Arrete(g69, a10.X, a10.Y, 52.5, 1, ModeleDuTir.Trajectoire(a10.X, a10.Y, 52.5, 1, coin, 2.3, 13.8, exact, 0.0, 0.0)));
    }

    [Fact(DisplayName = "R135, 6, en scène (S83, tir exact imposé vers le coin bas droit) : à 13,8 m/s le gardien qui décide arrête (événement « arret », issue « capte », au pas où le ballon atteint la ligne ; il tient le ballon), à 23 m/s c'est un but ; un gardien figé ne tente pas l'arrêt (R69, précision du 10/12) : but même à 13,8 m/s ; R135 éteinte, le même tir à 13,8 m/s est arrêté par R69 comme avant")]
    public void R135_S83_ArretEnScene()
    {
        Partie Scene(double vitesse, bool fige = false, string[]? regles = null) => JouerChange("s83", o =>
        {
            JsonObject geste = JoueurDe(o, "A", 10)["geste"]!.AsObject();
            geste["parametres"]!["vise_but"] = Nombres(-3.16, 0.0);
            geste["parametres"]!["vitesse"] = vitesse;
            if (fige) JoueurDe(o, "B", 1)["statut"] = "fige";
        }, regles);
        Partie lent = Scene(13.8);
        Evenement arret = Assert.Single(lent.Faits, e => e.Genre == "arret");
        Assert.Equal(("capte", 1, "B", (long)int.Parse(Champ(lent.Tir, "pas_fin"), Invariant)), (arret.Issue, arret.Joueur!.Value, arret.Equipe, arret.Pas));
        Assert.False(lent.But);
        Assert.Equal(new long[] { 1, 0, 0 }, lent.Compteurs.ArretsParHauteur);
        Assert.True(Scene(23.0).But);
        Partie fige = Scene(13.8, fige: true);
        Assert.True(fige.But);
        Assert.DoesNotContain(fige.Faits, e => e.Genre == "arret");
        Partie r69 = Scene(13.8, regles: Array.Empty<string>());
        Assert.Single(r69.Faits, e => e.Genre == "arret");
    }

    // ================================================================== R136 à R139 : le gardien (S84 à S87)

    private static readonly Regles Gardien = new(R136: true, R137: true, R138: true, R139: true);

    [Fact(DisplayName = "R136, la bissectrice (nombres du programme) : ballon en (90 ; 0), cible (103 ; 0) ; elle glisse de 0,182 m par mètre de ballon ; pour tout ballon, la cible est le point de la bissectrice à 2 m de la ligne (théorème de la bissectrice refait dans le test) ; ballon à 12,5 m de la ligne ou plus et à 15 m de l'axe ou moins (S84) : elle est entre la droite centre du but – ballon et le poteau le plus proche du ballon ; ÉCART SIGNALÉ : ballon près de la ligne et sur le côté, elle sort des poteaux (9,36 m de l'axe pour un ballon à 4 m de la ligne et 18 m de l'axe) ; ballon à 2 m ou moins de la ligne : le point à 2 m sur la droite centre – ballon, et dans l'axe si le ballon est sur le centre du but (R136, 3) ; R137 : a(45) = 8,34 m, a(65) = 13,1 m, a(35) = a(15) = 2 m, 2 m partout sans R137 (« sans effet sans R136 » : voir S87) ; test de sens 9 : la cible ne sort jamais de la surface (16,5 m ; ±20,16 m)")]
    public void R136_R137_LaCible()
    {
        Partie scene = Jouer("s84");
        DecisionDesJoueurs r136 = DecisionDe(scene, new Regles(R136: true)), r137 = DecisionDe(scene, new Regles(R136: true, R137: true));
        Assert.Equal((2.0, 0.0), r136.CibleSurLaBissectrice(15.0, 0.0));
        Proche(0.182, r136.CibleSurLaBissectrice(15.0, 0.5).Y - r136.CibleSurLaBissectrice(15.0, -0.5).Y, "glissement par mètre", 0.002);
        for (double profondeur = 2.5; profondeur <= 50.0; profondeur += 2.5)
            for (double y = -30.0; y <= 30.0; y += 2.5)
            {
                (double cp, double cy) = r136.CibleSurLaBissectrice(profondeur, y);
                Assert.Equal(2.0, cp);
                // R136, 1 et 2, refaits ici par le théorème de la bissectrice : elle coupe la ligne de but au point qui partage
                // le but dans le rapport des distances du ballon aux deux poteaux ; la cible est sur elle, à 2 m de la ligne.
                double versGauche = Math.Sqrt(profondeur * profondeur + (y + 3.66) * (y + 3.66)), versDroite = Math.Sqrt(profondeur * profondeur + (y - 3.66) * (y - 3.66));
                double pied = -3.66 + 7.32 * versGauche / (versGauche + versDroite);
                Proche(Math.Clamp(pied + (y - pied) * 2.0 / profondeur, -20.16, 20.16), cy, $"ballon ({profondeur} ; {y})", 1e-9);
                Assert.True(Math.Abs(pied) < 3.66 && cy * y >= 0.0);
                // Le constat de S84 (« entre la droite centre du but – ballon et le poteau le plus proche ») : vrai sur le trajet de S84
                // et, plus largement, tant que le ballon est à 12,5 m de la ligne ou plus et à 15 m de l'axe ou moins.
                if (profondeur >= 12.5 && Math.Abs(y) <= 15.0)
                    Assert.True(Math.Abs(cy) < 3.66 && Math.Abs(cy) >= Math.Abs(y * 2.0 / profondeur) - 1e-9, $"ballon ({profondeur} ; {y}) : cible y = {cy}");
                (double mp, double my) = r137.CibleSurLaBissectrice(profondeur, y);
                Assert.True(mp >= 2.0 && mp <= 13.1 + 1e-9 && Math.Abs(my) <= 20.16, $"R137, ballon ({profondeur} ; {y}) : cible ({mp} ; {my})");
            }
        // ÉCART AVEC LE CONSTAT DE LA SPÉCIFICATION, SIGNALÉ (pas une cible) : ballon près de la ligne de but et loin de l'axe, le
        // point « à 2 m de la ligne sur la bissectrice » est HORS des poteaux. Relevé au match 42, pas 10937 : ballon à 4,04 m
        // de la ligne et 18,19 m de l'axe, cible à 9,36 m de l'axe (5,7 m hors du poteau ; le gardien, en route, était à 8,1 m). R136 est
        // codée telle qu'elle est écrite ; la correction (rester entre ses poteaux) est une décision de design-tactique.
        Proche(9.36, r136.CibleSurLaBissectrice(4.04, 18.19).Y, "cible pour un ballon près de la ligne, sur le côté", 0.005);
        // R136, 3 : ballon à a ou moins de la ligne.
        (double p3, double y3) = r136.CibleSurLaBissectrice(1.0, 1.0);
        Proche(Math.Sqrt(2.0), p3, "profondeur", 1e-9);
        Proche(Math.Sqrt(2.0), y3, "largeur", 1e-9);
        Assert.Equal((2.0, 0.0), r136.CibleSurLaBissectrice(0.0, 0.0));
        (double p4, double y4) = r136.CibleSurLaBissectrice(0.0, 10.0);
        Assert.Equal((0.0, 2.0), (p4, y4));
        // R137.
        Proche(8.343, r137.AvanceeDuGardien(45.0), "a(45)", 0.0005);
        Assert.Equal((13.1, 13.1, 2.0, 2.0), (r137.AvanceeDuGardien(65.0), r137.AvanceeDuGardien(52.5), r137.AvanceeDuGardien(35.0), r137.AvanceeDuGardien(15.0)));
        Assert.Equal(2.0, r136.AvanceeDuGardien(65.0));
        (double loinP, double loinY) = r137.CibleSurLaBissectrice(65.0, 0.0);
        Assert.Equal((13.1, 0.0), (loinP, loinY));
        // Sens 9, y compris avec des réglages qui pousseraient la cible dehors (avancée de 30 m ballon loin).
        ModeleDuTir large = Modele(new Regles(), ReglagesAvec("gardien.avancee_loin", 30.0));
        Assert.Equal(30.0, large.AvanceeLoin);
        var pousse = new DecisionDesJoueurs(new LecteurDeReglages(ReglagesAvec("gardien.avancee_loin", 30.0)), 105.0, 68.0,
            new[] { new EquipeDeDecision("A", scene.Entree.Equipes.A.Tactique), new EquipeDeDecision("B", scene.Entree.Equipes.B.Tactique) }, Array.Empty<PosteImpose>())
        { TirEtGardien = new Regles(R136: true, R137: true).Interrupteurs };
        Assert.Equal((16.5, 0.0), pousse.CibleSurLaBissectrice(80.0, 0.0));
    }

    [Fact(DisplayName = "R136, S84 « le porteur se déplace, le gardien suit la bissectrice » : A7 porte le ballon de (90 ; −15) à (90 ; +15) à 5 m/s ; après la première seconde, B1 reste à 0,2 m ou moins de sa cible de R136 (lue sur le ballon de la photo), à 2 m de sa ligne, motif « gardien » ; « sans-regle » : il suit la droite centre du but – ballon (R68), à 2 m du centre du but, plus près de l'axe ; R139 allumée en plus (il court avec ses attributs) : toujours à 0,2 m ou moins")]
    public void R136_S84_LeGardienSuitLaBissectrice()
    {
        Partie avec = Jouer("s84"), sans = Jouer("s84-sans-regle"), r139 = JouerLesRegles("s84", "gardien_bissectrice", "gardien_attributs_de_course");
        DecisionDesJoueurs d = DecisionDe(avec, new Regles(R136: true));
        foreach (Partie p in new[] { avec, r139 })
            for (long pas = 10; pas <= 60; pas++)
            {
                (double bx, double by) = (p.Au(pas - 1).Ballon.Position.X / 100.0, p.Au(pas - 1).Ballon.Position.Y / 100.0);
                (double cp, double cy) = d.CibleSurLaBissectrice(52.5 - bx, by);
                Assert.True(Ecart(Place(p.Au(pas), "B", 1), (52.5 - cp, cy)) <= 0.2, $"pas {pas}");
                Proche(50.5, Place(p.Au(pas), "B", 1).X, "à 2 m de sa ligne", 0.2);
                Assert.Equal("gardien", Motif(p.Au(pas), "B", 1));
            }
        for (long pas = 10; pas <= 60; pas++)
        {
            (double bx, double by) = (sans.Au(pas - 1).Ballon.Position.X / 100.0, sans.Au(pas - 1).Ballon.Position.Y / 100.0);
            double distance = Math.Sqrt((52.5 - bx) * (52.5 - bx) + by * by);
            Assert.True(Ecart(Place(sans.Au(pas), "B", 1), (52.5 - 2.0 * (52.5 - bx) / distance, 2.0 * by / distance)) <= 0.2, $"sans la règle, pas {pas}");
        }
        // Ballon sur le côté (pas 60, ballon en (90 ; +15), y = −15) : R68 le laisse plus près de l'axe que la bissectrice.
        Assert.True(Math.Abs(Place(sans.Au(60), "B", 1).Y) < Math.Abs(Place(avec.Au(60), "B", 1).Y) - 0.3);
        Assert.NotEqual(avec.Empreinte, sans.Empreinte);
    }

    [Fact(DisplayName = "R137, S87 « ballon loin » (R136 et R137 ; nombres du programme) : ballon tenu à 45 m du but, B1 monte et se pose à 8,34 m de sa ligne, en (96,66 ; 0) ; à 65 m, à 13,1 m, en (91,9 ; 0) ; « sans-monter » (R137 éteinte) : il reste à 2 m, en (103 ; 0) ; R137 seule allumée (sans R136) : sans effet, la même partie que sans aucune règle")]
    public void R137_S87_BallonLoin()
    {
        Partie p45 = Jouer("s87"), p65 = Jouer("s87-loin"), sans = Jouer("s87-sans-monter");
        Proche(96.66 - 52.5, Place(p45.Trames[^1], "B", 1).X, "ballon à 45 m", 0.02);
        Proche(91.9 - 52.5, Place(p65.Trames[^1], "B", 1).X, "ballon à 65 m", 0.02);
        Proche(103.0 - 52.5, Place(sans.Trames[^1], "B", 1).X, "sans monter", 0.02);
        foreach (Partie p in new[] { p45, p65, sans })
            Assert.All(p.Trames.Skip(1), t => Assert.Equal(("gardien", 0.0), (Motif(t, "B", 1), Place(t, "B", 1).Y)));
        Partie seule = JouerLesRegles("s87", "gardien_monte"), rien = JouerLesRegles("s87");
        Assert.Equal(rien.Empreinte, seule.Empreinte);
        Assert.Equal(Image(rien), Image(seule));
        Assert.NotEqual(rien.Empreinte, p45.Empreinte);
    }

    [Fact(DisplayName = "R138, 1, S85 « l'attaquant seul » (R136 et R138 ; nombres du programme) : A9 fonce à 5,6 m/s sur B1 qui tient en (103 ; 0) ; la photo du pas 13 le montre à 3,28 m, celle du pas 14 à 2,72 m : au pas 14, et à chaque pas ensuite, motif « fermeture_gardien », B1 avance vers le ballon ; avant, motif « gardien », aucun pas entre les deux ; « pas-seul » (B4 suit A9 à 1 m) : B1 tient jusqu'au bout ; « sans-regle » : il reste à sa place ; compteur (e) : 4 pas en fermeture")]
    public void R138_S85_LAttaquantSeul()
    {
        Partie p = Jouer("s85");
        Proche(3.28, Ecart(Place(p.Au(13), "A", 9), Place(p.Au(12), "B", 1)), "photo du pas 13", 0.005);
        Proche(2.72, Ecart(Place(p.Au(14), "A", 9), Place(p.Au(13), "B", 1)), "photo du pas 14", 0.005);
        for (long pas = 1; pas <= 17; pas++)
            Assert.Equal(pas >= 14 ? "fermeture_gardien" : "gardien", Motif(p.Au(pas), "B", 1));
        Assert.Equal((50.5, 0.0), Place(p.Au(13), "B", 1));
        for (long pas = 14; pas <= 17; pas++)
            Assert.True(Place(p.Au(pas), "B", 1).X < Place(p.Au(pas - 1), "B", 1).X, $"pas {pas} : il avance vers le ballon");
        Assert.Equal((4L, 0L), (p.Compteurs.PasEnFermeture, p.Compteurs.PasEnSortie));

        foreach (Partie q in new[] { Jouer("s85-pas-seul"), Jouer("s85-sans-regle") })
        {
            Assert.All(q.Trames.Skip(1), t => Assert.Equal("gardien", Motif(t, "B", 1)));
            Assert.Equal(0L, q.Compteurs.PasEnFermeture);
            Proche(50.5, Place(q.Trames[^1], "B", 1).X, "il tient sa place", 0.05);
        }
    }

    [Fact(DisplayName = "R138, 1, la Décision sur la photo (C2-24 et lecture retenue de l'égalité) : le gardien ferme si un adversaire tient le ballon à 3 m ou moins de lui (3,00 m : oui ; 3,01 m : non) et qu'aucun partenaire n'est STRICTEMENT plus près du porteur (à égale distance : il ferme ; plus près : il tient) ; cible : le ballon, allure 1 ; ballon tenu par son équipe, ou libre : il tient ; porteur hors de la surface : la cible est ramenée dans la surface (loi 12, test de sens 9) ; jamais de cible entre les deux : c'est soit le ballon, soit sa cible de R136 ; R138 éteinte : il tient ; à la mise en place : il tient")]
    public void R138_Fermer_SurLaPhoto()
    {
        Partie scene = Jouer("s85");
        PhotoDeLInstant photo = scene.Photos[5];
        Assert.Equal(("tenu", "A"), (photo.Ballon.Etat, photo.Ballon.EquipeDuPorteur));
        DecisionDesJoueurs d = DecisionDe(scene, new Regles(R136: true, R138: true)), sans = DecisionDe(scene, new Regles(R136: true));
        // Chaque photo fabriquée a son propre pas : la Décision calcule les cibles une fois par pas.
        long pasFabrique = 1000;
        Deplacement Cible(PhotoDeLInstant p, DecisionDesJoueurs? decision = null) { PhotoDeLInstant q = p with { Pas = ++pasFabrique }; return Decide(decision ?? d, q, "B", 1); }
        (double X, double Y) Tenir(PhotoDeLInstant p)
        {
            (double cp, double cy) = d.CibleSurLaBissectrice(52.5 - p.Ballon.X, p.Ballon.Y);
            return (52.5 - cp, cy);
        }
        void Ferme(PhotoDeLInstant p) { Deplacement c = Cible(p); Assert.Equal((p.Ballon.X, p.Ballon.Y, 1.0, "fermeture_gardien"), (c.CibleX, c.CibleY, c.Allure, c.Motif)); }
        void Tient(PhotoDeLInstant p, DecisionDesJoueurs? decision = null)
        {
            Deplacement c = Cible(p, decision);
            Assert.Equal("gardien", c.Motif);
            Assert.True(Ecart((c.CibleX, c.CibleY), Tenir(p)) < 1e-9, $"cible ({c.CibleX} ; {c.CibleY}), attendue {Tenir(p)}");
        }
        // B1 est en (50,5 ; 0).
        Ferme(BallonTenuEn(photo, "A", 9, 47.5, 0.0));
        Tient(BallonTenuEn(photo, "A", 9, 47.49, 0.0));
        Ferme(BallonTenuEn(photo, "A", 9, 49.0, 2.0));
        Tient(BallonTenuEn(photo, "A", 9, 49.0, 2.0), sans);
        // Un partenaire de B1 : à égale distance du porteur (2,5 m), B1 ferme ; plus près, il tient.
        PhotoDeLInstant pres = BallonTenuEn(photo, "A", 9, 48.0, 0.0);
        Ferme(Plus(pres, Vu(pres, "A", 9) with { Equipe = "B" }, 4, 48.0, 2.5));
        Tient(Plus(pres, Vu(pres, "A", 9) with { Equipe = "B" }, 4, 48.0, 2.4));
        Ferme(Plus(pres, Vu(pres, "A", 9) with { Equipe = "B" }, 4, 48.0, 2.6));
        // Un autre attaquant près du porteur ne change rien : seuls ses partenaires comptent.
        Ferme(Plus(pres, Vu(pres, "A", 9), 7, 48.0, 1.0));
        // Ballon libre, ou tenu par son équipe : il tient.
        Tient(pres with { Ballon = pres.Ballon with { Etat = "libre", EquipeDuPorteur = null, NumeroDuPorteur = null } });
        // Le gardien sorti au bord de sa surface, le porteur juste dehors : la cible reste dans la surface.
        PhotoDeLInstant auBord = BallonTenuEn(Avec(photo, "B", 1, j => j with { X = 37.0, Y = 0.0 }), "A", 9, 35.0, 0.0);
        Deplacement borne = Cible(auBord);
        Assert.Equal((36.0, 0.0, "fermeture_gardien"), (borne.CibleX, borne.CibleY, borne.Motif));
        PhotoDeLInstant surLeCote = BallonTenuEn(Avec(photo, "B", 1, j => j with { X = 45.0, Y = 19.5 }), "A", 9, 45.0, 21.0);
        Deplacement cote = Cible(surLeCote);
        Assert.Equal((45.0, 20.16, "fermeture_gardien"), (cote.CibleX, cote.CibleY, cote.Motif));
        // Sens 9 : partout, la cible est dans la surface, et c'est soit le ballon (ramené dans la surface), soit la cible de R136.
        for (double x = 20.0; x <= 52.0; x += 4.0)
            for (double y = -30.0; y <= 30.0; y += 5.0)
            {
                PhotoDeLInstant p = BallonTenuEn(photo, "A", 9, x, y);
                Deplacement c = Cible(p);
                Assert.True(c.CibleX >= 36.0 - 1e-9 && c.CibleX <= 52.5 && Math.Abs(c.CibleY) <= 20.16, $"porteur ({x} ; {y}) : cible ({c.CibleX} ; {c.CibleY})");
                if (c.Motif == "fermeture_gardien") Assert.Equal((Math.Max(x, 36.0), Math.Clamp(y, -20.16, 20.16)), (c.CibleX, c.CibleY));
                else Assert.True(Ecart((c.CibleX, c.CibleY), Tenir(p)) < 1e-9);
            }
    }

    [Fact(DisplayName = "R138, 2, S86 « la passe en profondeur » (lecture retenue : on compare les pas où le ballon atteint le point d'accès de chacun, R57) : A6 passe au sol dans la surface de B ; A9 part 4 m plus loin que B1 de son point d'accès : sa réaction écoulée (7 pas, comme A9), B1 sort (motif « sortie_gardien » du pas 8 à la prise), prend le ballon (R70, possession « gardien »), et ne sort plus ensuite ; « attaquant-devant » : A9 est le premier, B1 tient ; « sans-regle » : B1 ne sort pas et A9 prend le ballon ; compteur (e) : pas en sortie, un ballon pris en sortie")]
    public void R138_S86_LaPasseEnProfondeur()
    {
        Partie p = Jouer("s86");
        Evenement prise = Assert.Single(p.Faits, e => e.Genre == "possession");
        Assert.Equal(("B", 1, "gardien"), (prise.Equipe, prise.Joueur!.Value, prise.Issue));
        for (long pas = 1; pas <= 45; pas++)
            if (pas <= prise.Pas) Assert.Equal(pas >= 8 ? "sortie_gardien" : "gardien", Motif(p.Au(pas), "B", 1));
            else Assert.NotEqual("sortie_gardien", Motif(p.Au(pas), "B", 1));
        Assert.Equal("ballon_libre", Motif(p.Au(8), "A", 9));
        Assert.Equal((prise.Pas - 7, 1L, 0L), (p.Compteurs.PasEnSortie, p.Compteurs.BallonsPrisEnSortie, p.Compteurs.PasEnFermeture));
        // Il prend le ballon dans sa surface (à 16,5 m de sa ligne ou moins).
        Assert.True(prise.Position!.Value.X >= 3600);

        foreach (string variante in new[] { "s86-attaquant-devant", "s86-sans-regle" })
        {
            Partie q = Jouer(variante);
            Assert.All(q.Trames.Skip(1), t => Assert.NotEqual("sortie_gardien", Motif(t, "B", 1)));
            Assert.All(q.Trames.Skip(1).Take(30), t => Assert.Equal("gardien", Motif(t, "B", 1)));
            Assert.Equal((0L, 0L), (q.Compteurs.PasEnSortie, q.Compteurs.BallonsPrisEnSortie));
            Assert.Contains(q.Faits, e => e.Genre == "controle" && e.Equipe == "A" && e.Joueur == 9);
        }
    }

    [Fact(DisplayName = "R138, 2, les autres branches de la sortie (S86 changée) : ballon à l'arrêt dans la surface, B1 plus près que A9 : il sort et le prend ; A9 plus près : il tient ; passe lobée qui retombe dans la surface : A9 est le premier au point de chute, B1 tient ; après le rebond, B1 est le premier au nouveau point de chute : il sort, ballon en l'air ; passe d'un partenaire de B1 : il ne sort pas (ce n'est pas un ballon à disputer) ; passe qui s'arrête hors de la surface : il tient (loi 12)")]
    public void R138_Sortir_AutresBranches()
    {
        void BallonALArret(JsonObject o)
        {
            JsonObject a6 = JoueurDe(o, "A", 6);
            a6["statut"] = "fige";
            a6["geste"] = null;
            o["ballon"] = JsonNode.Parse("{\"etat\":\"libre\",\"porteur\":null,\"position\":[99,-2],\"hauteur\":0,\"vitesse\":[0,0,0],\"remise\":null}");
        }
        Partie arret = JouerChange("s86", BallonALArret);
        Assert.Contains(arret.Trames, t => Motif(t, "B", 1) == "sortie_gardien");
        Assert.Contains(arret.Faits, e => e.Genre == "possession" && e.Equipe == "B" && e.Joueur == 1);
        Assert.Equal(1L, arret.Compteurs.BallonsPrisEnSortie);
        Partie arretDevant = JouerChange("s86-attaquant-devant", BallonALArret);
        Assert.DoesNotContain(arretDevant.Trames, t => Motif(t, "B", 1) == "sortie_gardien");

        Partie lobee = JouerChange("s86", o => JoueurDe(o, "A", 6)["geste"]!["parametres"]!["trajectoire"] = "lobee");
        // A9, le plus près du premier point de chute, y va : B1 tient. Après le rebond, B1 est le premier au nouveau point de chute.
        Assert.Contains(lobee.Trames, t => Motif(t, "B", 1) == "sortie_gardien" && t.Ballon.HauteurCm > 0);
        Assert.All(lobee.Trames.Skip(1).Take(15), t => Assert.Equal("gardien", Motif(t, "B", 1)));
        Assert.Contains(lobee.Faits, e => e.Genre == "possession" && e.Equipe == "B" && e.Joueur == 1);

        Partie partenaire = JouerChange("s86", o =>
        {
            JsonObject a6 = JoueurDe(o, "A", 6);
            a6["equipe"] = "B";
            o["ballon"]!["porteur"]!["equipe"] = "B";
            o["possession"] = "B";
        });
        Assert.Contains(partenaire.Faits, e => e.Genre == "passe" && e.Equipe == "B");
        Assert.DoesNotContain(partenaire.Trames, t => Motif(t, "B", 1) == "sortie_gardien");

        Partie dehors = JouerChange("s86", o => JoueurDe(o, "A", 6)["geste"]!["parametres"]!["point_vise"] = Nombres(84.0, -10.0));
        Assert.DoesNotContain(dehors.Trames, t => Motif(t, "B", 1) == "sortie_gardien");
    }

    [Fact(DisplayName = "R139, le gardien court avec ses attributs : éteinte, sa vitesse et son accélération maximales sont « gardien_provisoire.vitesse » (5 m/s) et « .acceleration » (4 m/s²), et sa réaction se lit sur « gardien_provisoire.niveau » ; allumée, sur ses attributs « vitesse », « acceleration » et « anticipation », comme un joueur de champ (7 m/s à 50 ; plus vite à 90) ; un joueur de champ ne change pas ; lecture retenue pour la réaction de R57 : son attribut « anticipation » quand R139 est allumée ; en scène (S87 « loin ») il monte plus vite avec R139")]
    public void R139_LeGardienCourtAvecSesAttributs()
    {
        PhotoDeLInstant photo = PhotoDeS83.Value;
        JoueurVu b1 = Vu(photo, "B", 1), a10 = Vu(photo, "A", 10);
        ModeleDuTir eteint = Modele(new Regles()), allume = Modele(new Regles(R139: true));
        Assert.Equal((5.0, 4.0, 50.0), (eteint.VitesseMaximale(b1), eteint.AccelerationMaximale(b1), eteint.AnticipationLue(b1)));
        Assert.Equal((7.0, allume.VitesseMaximale(a10), allume.AccelerationMaximale(a10)), (allume.VitesseMaximale(b1), allume.VitesseMaximale(b1), allume.AccelerationMaximale(b1)));
        Assert.Equal((eteint.VitesseMaximale(a10), eteint.AccelerationMaximale(a10)), (allume.VitesseMaximale(a10), allume.AccelerationMaximale(a10)));
        JoueurVu vif = AvecAttributs(b1, ("vitesse", 90), ("acceleration", 90), ("anticipation", 90));
        Assert.True(allume.VitesseMaximale(vif) > 7.0 && allume.AccelerationMaximale(vif) > allume.AccelerationMaximale(b1));
        Assert.Equal((5.0, 4.0, 50.0, 90.0), (eteint.VitesseMaximale(vif), eteint.AccelerationMaximale(vif), eteint.AnticipationLue(vif), allume.AnticipationLue(vif)));
        Assert.Equal(a10.Attribut("anticipation"), eteint.AnticipationLue(a10));

        // En scène : le même trajet (S87 « loin », 11,1 m à faire), plus vite avec ses attributs (7 m/s contre 5).
        Partie sans = Jouer("s87-loin"), avec = JouerLesRegles("s87-loin", "gardien_bissectrice", "gardien_monte", "gardien_attributs_de_course");
        long Arrivee(Partie p) => p.Trames.First(t => Place(t, "B", 1).X <= 91.9 - 52.5 + 0.05).Pas;
        Assert.True(Arrivee(avec) < Arrivee(sans), $"avec R139 : pas {Arrivee(avec)} ; sans : pas {Arrivee(sans)}");
        Assert.NotEqual(sans.Empreinte, avec.Empreinte);
    }

    // ================================================================== R133, 6 et 7 : la consigne, le tir de repli ; l'en-tête ; les compteurs

    [Fact(DisplayName = "R133, 7, la consigne « tirs_de_loin » devient une préférence (même scène, consigne changée, comportement différent) : A10 libre à 28 m dans l'axe, R131 à R135 allumées ; du cran 3 au cran 5, la chance qu'il donne à son tir ne change pas (0,05 : tout tir cadré est arrêté, exemple 3), sa note monte de 0,05 × (28 − 16,5) / (35 − 16,5) = 0,0311 ; à 16 m (dans la surface) : aucun effet ; R133 éteinte : la consigne change ce qu'il croit (R41), comme avant")]
    public void R133_7_TirsDeLoin_UnePreference()
    {
        (double Reussite, double Note) Tir(double u, long cran, string[] regles)
        {
            string racine = Depot.CopieDesDonnees();
            Depot.Remplacer(racine, "donnees/tactiques/base-442.json", "\"tirs_de_loin\": 3", $"\"tirs_de_loin\": {cran}");
            var notes = new List<DecisionNotee>();
            JouerChange("s83", o =>
            {
                JsonObject a10 = JoueurDe(o, "A", 10);
                a10["statut"] = "libre";
                a10["geste"] = null;
                a10["position"] = Nombres(u, 0.0);
            }, regles, notes: notes.Add, racine: racine);
            OptionNotee tir = notes.First(n => n.Numero == 10).Options.Single(o => o.Option == "tir");
            return (tir.Reussite, tir.NoteSansBruit);
        }
        (double p3, double n3) = Tir(77.0, 3, ReglesDuTir);
        (double p5, double n5) = Tir(77.0, 5, ReglesDuTir);
        Assert.Equal((0.05, 0.05), (p3, p5));
        Proche(0.05 * (28.0 - 16.5) / (35.0 - 16.5), n5 - n3, "le bonus à 28 m", 1e-9);
        (double q3, double m3) = Tir(89.0, 3, ReglesDuTir);
        (double q5, double m5) = Tir(89.0, 5, ReglesDuTir);
        Proche(0.3786, q3, "p à 16 m", 0.00005);
        Assert.Equal((q3, m3), (q5, m5));
        // R133 éteinte : R40 et R41, la consigne change la réussite estimée.
        Assert.True(Tir(77.0, 5, Array.Empty<string>()).Reussite > Tir(77.0, 3, Array.Empty<string>()).Reussite);
    }

    [Fact(DisplayName = "R133, 6, le tir de repli (R113, condition (d)) avec R133 allumée (S59, R131 à R135 en plus) : p0 est la chance du modèle du tir sans contre pour le meilleur candidat ; au-dessus du plancher (0,05), A8 tire au pas 2, « repli » oui, avec son « p_estime » ; contre un gardien aux réflexes de 100, p0 tombe au plancher ou dessous : il ne tire pas au pas 2")]
    public void R133_6_TirDeRepli()
    {
        ModeleDuTir m = Modele(Tir);
        Partie p = JouerLesRegles("s59", ReglesDuTir);
        Evenement tir = p.Faits.First(e => e.Genre == "tir");
        Assert.Equal((2L, 8, "\"oui\""), (tir.Pas, tir.Joueur!.Value, Champ(tir, "repli")));
        Assert.NotEqual("(absent)", Champ(tir, "p_estime"));
        Assert.True(P(m.ChoisirLaVisee(p.Photos[1], Vu(p.Photos[1], "A", 8)).SommeSansContre) > 0.05);

        Partie q = JouerChange("s59", o => JoueurDe(o, "B", 1)["attributs"] = JsonNode.Parse("{\"reflexes\":100}"), ReglesDuTir);
        Assert.DoesNotContain(q.Faits, e => e.Genre == "tir" && e.Pas == 2);
        Assert.True(P(m.ChoisirLaVisee(q.Photos[1], Vu(q.Photos[1], "A", 8)).SommeSansContre) <= 0.05);
        // Chantier éteint : S59 comme avant (le tir de repli du pas 2, sans champ nouveau).
        Evenement avant = Jouer("s59").Faits.First(e => e.Genre == "tir");
        Assert.Equal((2L, "\"oui\"", "(absent)"), (avant.Pas, Champ(avant, "repli"), Champ(avant, "p_estime")));
    }

    [Fact(DisplayName = "En-tête et compteurs (chantier 2) : une scène où R132 (avec R131) et R135 lisent des attributs que les fichiers d'équipe n'écrivent pas le signale dans l'en-tête (« attributs_par_defaut » : pied, pied_faible, reflexes) ; R135 seule : reflexes ; chantier éteint, ou attributs inutiles : rien ; compteurs hors journal de S83 : un tir, part 1 au cou-de-pied, cadré, visée au rang (ras de terre, largeur 8), gardien entre 1 et 2,5 m de sa ligne ; S82 : un tir du pied faible ; un tir forcé hors des candidats : « hors de la carte », part « autre » ; le texte des parts (0,6 ; 0,85 ; 1) ; les lignes du bloc « Tir et gardien » de la commande match")]
    public void EnTete_EtCompteurs()
    {
        string Defauts(Partie p) => p.Entete.ChampsAjoutes.Where(c => c.Nom == "attributs_par_defaut").Select(c => c.Valeur.EnJson()).SingleOrDefault() ?? "(absent)";
        Assert.Equal("[\"pied\",\"pied_faible\",\"reflexes\"]", Defauts(Jouer("s83")));
        Assert.Equal("[\"reflexes\"]", Defauts(JouerLesRegles("s83", "arret_du_gardien")));
        Assert.Equal("[\"pied\",\"pied_faible\"]", Defauts(Jouer("s82")));
        Assert.Equal("(absent)", Defauts(JouerLesRegles("s83")));
        Assert.Equal("(absent)", Defauts(JouerLesRegles("s83", "pied_du_tir", "gardien_bissectrice")));
        Assert.Equal("(absent)", Defauts(Jouer("s81")));

        CompteursDuTirEtDuGardien c = Jouer("s83").Compteurs;
        Assert.Equal((1L, 0L, 0L, 0L), (c.Tirs, c.TirsDuPiedFaible, c.ViseesHorsCarte, c.TirsSansGardien));
        Assert.Equal(1L, c.TirsParVitesseEtSurface[("1", "cou_de_pied", "cadre")]);
        Assert.Single(c.TirsParVitesseEtSurface);
        Assert.Equal((1L, 1L), (c.CarteDesVisees[0][8], c.CarteDesVisees.Sum(l => l.Sum())));
        Assert.Equal(new long[] { 0, 1, 0, 0, 0, 0 }, c.AvanceeDuGardien);
        Assert.Equal(new long[] { 1, 0, 0 }, c.CadresParHauteur);
        Assert.Equal(new long[] { 0, 0, 0 }, c.ArretsParHauteur);
        Assert.Equal(1L, Jouer("s83-gardien-decale").Compteurs.TirsParVitesseEtSurface[("0,8", "interieur", "cadre")]);
        CompteursDuTirEtDuGardien s82 = Jouer("s82").Compteurs;
        Assert.Equal((1L, 1L, 1L), (s82.Tirs, s82.TirsDuPiedFaible, s82.ViseesHorsCarte));
        Assert.Equal(1L, s82.TirsParVitesseEtSurface[("autre", "interieur", "non_cadre")]);
        Assert.Equal(1L, Jouer("s81-sans-regle").Compteurs.TirsParVitesseEtSurface[("autre", "sans_surface", "non_cadre")]);
        Assert.Equal(1L, Jouer("s83-defenseur").Compteurs.CarteDesVisees[0][0]);
        Assert.Equal(("0,6", "0,85", "1", "0,05"), (CompteursDuTirEtDuGardien.TexteDeLaPart(0.6), CompteursDuTirEtDuGardien.TexteDeLaPart(0.85), CompteursDuTirEtDuGardien.TexteDeLaPart(1.0), CompteursDuTirEtDuGardien.TexteDeLaPart(0.05)));

        Partie p = Jouer("s83");
        IReadOnlyList<string> lignes = CommandeMatch.LignesDuTirEtDuGardien(p.Compteurs, p.Modele, allume: true);
        Assert.Equal("Tir et gardien (R131 à R139), compteurs hors journal (des signaux, jamais des cibles) : allumés par l'option --avec-tir-et-gardien", lignes[0]);
        Assert.Equal("  (b) Tirs frappés : 1, dont 0 du pied faible. Par part de la vitesse maximale et par surface : part 1, cou_de_pied : 1 cadrés, 0 non cadrés, 0 contrés.", lignes[1]);
        Assert.Equal("  (c) Arrêts sur tirs cadrés, par hauteur au plan du but : bas (moins de 0,8 m) 0 sur 1 ; mi-hauteur 0 sur 0 ; haut (plus de 1,6 m) 0 sur 0.", lignes[2]);
        Assert.Equal("  (d) Points visés (de la gauche du tireur à sa droite, 9 points) : ras de terre [0 0 0 0 0 0 0 0 1] ; mi-hauteur [0 0 0 0 0 0 0 0 0] ; haut [0 0 0 0 0 0 0 0 0] ; hors de la carte (R134 éteinte, ou tir forcé) : 0.", lignes[3]);
        Assert.Equal("  (e) Distance du gardien à sa ligne au pas du tir : moins de 1 m : 0 ; 1 à 2,5 m : 1 ; 2,5 à 4 m : 0 ; 4 à 6 m : 0 ; 6 à 10 m : 0 ; 10 m et plus : 0 ; tirs sans gardien adverse : 0. Pas en fermeture_gardien : 0 ; en sortie_gardien : 0 ; ballons pris en sortie : 0.", lignes[4]);
        Assert.Equal(5, lignes.Count);
        Assert.Equal(new[] { "Tir et gardien (R131 à R139), compteurs hors journal (des signaux, jamais des cibles) : éteints par défaut ; pour les allumer : --avec-tir-et-gardien" },
            CommandeMatch.LignesDuTirEtDuGardien(null, null, allume: false));
        Assert.Contains("(d) Points visés : aucun tir.", CommandeMatch.LignesDuTirEtDuGardien(Jouer("s85").Compteurs, Jouer("s85").Modele, allume: true)[3]);
    }

    // ================================================================== le match entier, les commandes

    private static (string Empreinte, Entete Entete, List<Trame> Trames, MoteurAgents Moteur) JouerLeMatch(long graine, Action<MoteurAgents> regler, bool garderLesTrames = false)
    {
        PreparationDuMatch preparation = PreparationDuMatch.Preparer(Depot.Racine, null, null);
        var moteur = Assert.IsType<MoteurAgents>(preparation.Moteur);
        regler(moteur);
        var trames = new List<Trame>();
        Entete? entete = null;
        string empreinte = "";
        foreach (LigneEcrite l in JournalDuMatch.Jouer(moteur, preparation.Entree(graine, ecrireLesPositions: true)))
        {
            if (l.Ligne is Entete e) entete = e;
            else if (l.Ligne is Trame t && garderLesTrames) trames.Add(t);
            else if (l.Ligne is Fin f) empreinte = f.Empreinte;
        }
        return (empreinte, entete!, trames, moteur);
    }

    [Theory(DisplayName = "Tests de sens 1 et 2 sur un match entier (graine 42) : R132 seule allumée (sans R131), puis R137 seule (sans R136) : aucune différence, l'empreinte du jeu 6adb.4c65.52ef, et l'en-tête garde « gardien provisoire »")]
    [InlineData(true)]
    [InlineData(false)]
    public void Match42_R132SeuleEtR137Seule_SansEffet(bool r132)
    {
        var (empreinte, entete, _, _) = JouerLeMatch(42, m => { if (r132) m.AvecPiedDuTir = true; else m.AvecGardienQuiMonte = true; });
        Assert.Equal("6adb.4c65.52ef", empreinte);
        Assert.True(entete.Facultatifs.GardienProvisoire);
        Assert.DoesNotContain(entete.ChampsAjoutes, c => c.Nom == "attributs_par_defaut");
    }

    [Fact(DisplayName = "Chantier 2 allumé, match de la graine 42 (les neuf règles ; empreinte relevée 27e9.128b.bd9c, pas une cible) : l'en-tête ne dit plus « gardien provisoire » et signale les trois attributs lus par défaut ; test de sens 9 : à chaque pas, un gardien en « gardien », « fermeture_gardien » ou « sortie_gardien » est dans sa surface de réparation (à 2 m près derrière sa ligne, quand il court sur un ballon qui sort) ; il sort (« sortie_gardien »), toutes les visées sont sur la carte des candidats ; rejoué, le même match (même empreinte)")]
    public void Match42_ToutAllume()
    {
        var (empreinte, entete, trames, moteur) = JouerLeMatch(42, m => m.AvecTirEtGardien = true, garderLesTrames: true);
        Assert.Equal("27e9.128b.bd9c", empreinte);
        Assert.NotEqual(true, entete.Facultatifs.GardienProvisoire);
        Assert.Equal("[\"pied\",\"pied_faible\",\"reflexes\"]", entete.ChampsAjoutes.Single(c => c.Nom == "attributs_par_defaut").Valeur.EnJson());
        var motifs = new HashSet<string>();
        foreach (Trame t in trames)
            foreach ((JoueurDeTrame g, int sens) in new[] { (t.JoueursA.Single(j => j.Numero == 1), 1), (t.JoueursB.Single(j => j.Numero == 1), -1) })
            {
                string motif = g.ChampsAjoutes[0].Valeur.EnJson().Trim('"');
                if (motif is not ("gardien" or "fermeture_gardien" or "sortie_gardien")) continue;
                motifs.Add(motif);
                // La surface du but qu'il garde : l'un des deux bouts du terrain (les équipes changent de côté à la mi-temps).
                // Derrière sa ligne : jusqu'à 2 m, lancé sur un ballon qui sort (relevé : 1,37 m au plus) ; sa cible, elle, n'y est jamais.
                Assert.True(Math.Abs(g.Position.X) >= 5250 - 1650 - 1 && Math.Abs(g.Position.X) <= 5250 + 200 && Math.Abs(g.Position.Y) <= 2016 + 1, $"pas {t.Pas}, {motif} : ({g.Position.X} ; {g.Position.Y}) cm");
            }
        Assert.Contains("gardien", motifs);
        Assert.Contains("sortie_gardien", motifs);
        CompteursDuTirEtDuGardien c = moteur.CompteursDuTirEtDuGardien!;
        Assert.Equal((123L, 0L, 0L), (c.Tirs, c.ViseesHorsCarte, c.TirsSansGardien));
        Assert.Equal(c.Tirs, c.CarteDesVisees.Sum(l => l.Sum()));
        Assert.Equal(empreinte, JouerLeMatch(42, m => m.AvecTirEtGardien = true).Empreinte);
    }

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

    [Fact(DisplayName = "Chantier 2, commandes : « match --avec-tir-et-gardien » dit que l'option est allumée, change l'empreinte, et son bloc « Tir et gardien » donne les compteurs (b) à (e) ; sans l'option, le bloc dit « éteints par défaut » et donne l'option ; « rejouer » avec la même option dit OUI et la même empreinte (l'outil voit ce qu'il juge) ; sans elle, il ne dit pas OUI et donne la piste de l'option ; le moteur est rendu éteint après ; l'aide cite l'option pour match, rejouer et lot")]
    public void Commandes_MatchEtRejouer()
    {
        string racine = RacineCourte();
        const string option = "--avec-tir-et-gardien";
        Assert.Equal(option, CommandeMatch.DrapeauAvecTirEtGardien);
        Resultat sans = Lancer(racine, "match", "--graine", "42");
        Assert.Equal(0, sans.Code);
        Assert.Contains($"Tir et gardien (R131 à R139), compteurs hors journal (des signaux, jamais des cibles) : éteints par défaut ; pour les allumer : {option}", sans.Lignes);
        Assert.DoesNotContain(sans.Lignes, l => l.Contains("allumés par l'option"));

        Resultat avec = Lancer(racine, "match", "--graine", "42", option);
        Assert.Equal(0, avec.Code);
        Assert.Contains($"Tir et gardien (R131 à R139) allumés par l'option {option} : éteints dans le jeu, l'empreinte n'est pas celle du jeu.", avec.Lignes);
        Assert.Contains($"Tir et gardien (R131 à R139), compteurs hors journal (des signaux, jamais des cibles) : allumés par l'option {option}", avec.Lignes);
        foreach (string debut in new[] { "  (b) Tirs frappés : ", "  (c) Arrêts sur tirs cadrés, par hauteur au plan du but : ", "  (d) Points visés", "  (e) Distance du gardien à sa ligne au pas du tir : " })
            Assert.Contains(avec.Lignes.SkipWhile(l => !l.StartsWith("Tir et gardien (R131 à R139), compteurs")), l => l.StartsWith(debut));
        string Empreinte(Resultat r) => r.Lignes.Single(l => l.StartsWith("Empreinte : "));
        Assert.NotEqual(Empreinte(sans), Empreinte(avec));
        string entete = File.ReadLines(Path.Combine(racine, "sorties", "matchs", "match-42.journal.jsonl")).First();
        Assert.Contains("\"attributs_par_defaut\":[\"pied\",\"pied_faible\",\"reflexes\"]", entete);

        Resultat meme = Lancer(racine, "rejouer", "--graine", "42", "--sans-ouvrir", option);
        Assert.Equal(0, meme.Code);
        Assert.Contains("Identique au journal enregistré : OUI", meme.Lignes);
        Assert.Contains(Empreinte(avec), meme.Lignes);
        Assert.Contains(meme.Lignes, l => l.Contains($"allumés par l'option {option}"));
        Resultat autre = Lancer(racine, "rejouer", "--graine", "42", "--sans-ouvrir");
        Assert.DoesNotContain("Identique au journal enregistré : OUI", autre.Lignes);
        Assert.Contains(option, autre.Sortie + autre.Erreurs);
        // Rendu éteint : le match sans option redonne l'empreinte du jeu.
        Assert.Equal(Empreinte(sans), Empreinte(Lancer(racine, "match", "--graine", "42")));

        Resultat aide = Lancer(racine, "aide");
        Assert.Contains(aide.Lignes, l => l.TrimStart().StartsWith(option) && l.Contains("R131 à R139"));
        Assert.Equal(2, aide.Lignes.Count(l => l.Contains("Accepte aussi") && l.Contains(option) || l.Contains("accepte aussi") && l.Contains(option)));
    }

    [Theory(DisplayName = "Chantier 2, commandes : sur le moteur factice l'option est refusée en français, pour match comme pour rejouer, avec un Exemple")]
    [InlineData("match", "Exemple : ./simu match --graine 42 --avec-tir-et-gardien")]
    [InlineData("rejouer", "Exemple : ./simu rejouer --graine 42 --avec-tir-et-gardien")]
    public void Commandes_RefusSurLeFactice(string commande, string exemple)
    {
        string racine = Depot.CopieDesDonnees();
        Resultat r = Lancer(racine, commande, "--graine", "42", "--moteur", "factice", "--scenario", "essai", "--avec-tir-et-gardien");
        Assert.Equal(Application.CodeErreur, r.Code);
        Assert.Contains("ne vaut que pour le moteur à agents", r.Erreurs);
        Assert.Contains(exemple, r.Erreurs);
        Assert.DoesNotContain("Exception", r.Erreurs);
    }

    [Fact(DisplayName = "Chantier 2, commandes : « lot --differencie --avec-tir-et-gardien » joue les mêmes graines règles allumées, le dit en tête, écrit dans un autre dossier que le lot du jeu, et ses matchs ont d'autres empreintes ; le rapport donne les compteurs du tir et du gardien dans les deux cas (points visés sur la carte seulement avec l'option) ; sans --differencie, l'option est refusée et l'Exemple du message marche tel quel")]
    public void Commandes_LotDifferencie()
    {
        string racine = RacineCourte();
        const string option = "--avec-tir-et-gardien";
        Resultat sans = Lancer(racine, "lot", "--matchs", "2", "--differencie");
        Resultat avec = Lancer(racine, "lot", "--matchs", "2", "--differencie", option);
        Assert.Equal((0, 0), (sans.Code, avec.Code));
        Assert.Contains(avec.Lignes, l => l.StartsWith($"Tir et gardien (R131 à R139) allumés par l'option {option} : éteints dans le jeu"));
        Assert.DoesNotContain(sans.Lignes, l => l.Contains("allumés par l'option"));
        Assert.Contains("Ce rapport est enregistré dans : sorties/lots/lot-agents-differencie-graines-1-a-2/rapport.txt", sans.Lignes);
        Assert.Contains("Ce rapport est enregistré dans : sorties/lots/lot-agents-differencie-tir-et-gardien-graines-1-a-2/rapport.txt", avec.Lignes);
        Assert.Equal("sorties/lots/lot-agents-differencie-tir-et-gardien-graines-1-a-2", LotDifferencie.Dossier(1, 2, avecTirEtGardien: true));
        Assert.Equal("sorties/lots/lot-agents-differencie-pressing-sur-la-passe-tir-et-gardien-graines-1-a-2", LotDifferencie.Dossier(1, 2, true, true));
        string Detail(string dossier) => File.ReadAllText(Path.Combine(racine, "sorties", "lots", dossier, "matchs.csv"));
        string[] e1 = Detail("lot-agents-differencie-graines-1-a-2").Split('\n').Skip(1).Where(l => l.Length > 0).Select(l => l.Split(';')[1]).ToArray();
        string[] e2 = Detail("lot-agents-differencie-tir-et-gardien-graines-1-a-2").Split('\n').Skip(1).Where(l => l.Length > 0).Select(l => l.Split(';')[1]).ToArray();
        Assert.Equal(2, e1.Length);
        Assert.All(e1.Zip(e2), x => Assert.NotEqual(x.First, x.Second));
        foreach (Resultat r in new[] { sans, avec })
        {
            Assert.Contains("  Tir et gardien (R131 à R139 ; compteurs de la Physique, hors journal ; des signaux, jamais des cibles) :", r.Lignes);
            Assert.Contains(r.Lignes, l => l.StartsWith("    Tirs cadrés : "));
            Assert.Contains(r.Lignes, l => l.StartsWith("    Arrêts par hauteur au plan du but : "));
        }
        Assert.Contains(sans.Lignes, l => l.StartsWith("    Points visés hors de la carte (R134 éteinte) : ") && !l.EndsWith(" : 0"));
        Assert.Contains("    Points visés hors de la carte (R134 éteinte) : 0", avec.Lignes);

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
