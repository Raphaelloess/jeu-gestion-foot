using Jeu.Donnees;
using Jeu.Match.Factice;
using Jeu.Noyau;
using Xunit;

namespace Jeu.Tests.LectureDesDonnees;

/// <summary>
/// Tâche 1.0a : les fichiers ouverts du moteur à agents. Les 197 valeurs de réglage (demande 11 : 183 ; demande 18 du 2026-12-10 : trois de plus ; ballon naturel du 2026-12-11 : une retirée, six ajoutées ; tâche 2.1e : « chasse.marge_attente » ; usure de la temporisation, 2026-12-12 : deux de plus ; tâche 2.2, étape 3 : « chasse.k_interception » et « controle.rayon_surpris » ; tâche 2.2e : « anticipation.reaction_ecart » de plus), les
/// équipes à dix-sept champs (demande 10), les réglages tactiques non lus (demande 5).
/// Le compte de 197 est celui de la spécification des étapes 1 et 2 ; la Qualité contrôle les noms
/// et les valeurs contre la spécification (un test ne lit pas specs/).
/// </summary>
public class TestsDesDonneesDuMoteurAgents
{
    private const int ValeursDeLaSpecification = 403;

    private static IReadOnlyList<string> NomsDansLeFichier(string racine)
    {
        string chemin = Path.Combine(racine, "donnees", "reglages", "agents.json");
        return Valeur.LireJson(File.ReadAllText(chemin)).Chercher("valeurs")!.Champs.Select(c => c.Nom).ToArray();
    }

    [Fact(DisplayName = "Données (1.0a, demande 11) : agents.json a les 403 valeurs (402, plus la valeur du lot 61, R292 et R293, 2027-01-01 : protection.rayon ; 399, plus les trois valeurs du lot 60, R290 et R291, 2027-01-01 : attente_course.trot, attente_course.protection, course_libre.rayon ; 396, plus les trois valeurs du lot 59, R288 et R289, 2026-12-31 : transition.duree, transition.adversaires_max, transition.fermeture_max ; 389, plus les sept valeurs du lot 58, R286 et R287, 2026-12-31 : controle_dur.vitesse_min, controle_dur.vitesse_pleine, controle_dur.part_max, controle_suite.duree, controle_suite.part_dribble, controle_suite.part_tir, controle_suite.part_lobee ; 387, plus les deux valeurs du lot 57, R284 et R285, 2026-12-31 : engage.seuil, trajectoire.angle_max ; 384, plus les trois valeurs du lot 56, R282 et R283, 2026-12-29 : reception.vitesse_min, reception.angle_max, reception.vitesse_gardee ; 379, plus les cinq valeurs du lot 55, R280 et R281, 2026-12-29 : axe.ecart_net, axe.vitesse_min, presse.nombre, presse.duree, presse.rayon ; 377, plus les deux valeurs du lot 54, R278 et R279, 2026-12-29 : course_ballon.part_vitesse, course_ballon.part_acceleration ; 374, plus les trois valeurs du lot 53, R276 et R277, 2026-12-29 : attente.duree_max, elan.vitesse_min, elan.virage_max ; 373, plus la valeur du lot 52, R274, 2026-12-29 : regard.duree_min ; 372, plus la valeur du lot 51, R272, 2026-12-29 : arret.angle_main_max ; 369, plus les trois valeurs du lot 50, R271, 2026-12-28 : dribble.engage_defensif, dribble.engage_median, dribble.engage_offensif ; 367, plus les deux valeurs du lot 49, R270, 2026-12-28 : relance.duree_max, relance.receveur_franc ; 364, plus les trois valeurs du lot 48, R268 et R269, 2026-12-28 : centre_proche.distance_max, entree_marquee.zone, entree_marquee.rayon ; 359, plus les cinq valeurs du lot 47, R266 et R267, 2026-12-28 : passe_inutile.* ; 357, plus les deux valeurs du lot 46, R264, 2026-12-28 : passe.dispersion_vitesse_ref, passe.dispersion_exposant ; 355, plus les deux valeurs du lot 45, R261 et R262, 2026-12-27 : degagement.libre_distance, degagement.angle_touche ; 348, plus les sept valeurs du lot 44, R258 à R260, 2026-12-27 : contre.*, course.*, avance.distance_libre ; 347, plus la « repli.profondeur » du lot 43, R256, 2026-12-27 ; 346, plus la « appel.avance_m » du lot 42, R255, 2026-12-27 ; 343, plus la « relance.tiers_jusqu_a », la « centre.reussite_haut » et la « centre.reussite_sol » du lot 41, R253 et R254, 2026-12-27 ; 339, plus les quatre « risque.fermeture_min », « risque.confiance_base », « risque.confiance_passe » et « risque.ecart_max » du lot 40, R251, 2026-12-26 ; 336, plus les trois « lobee.ecran_distance », « lobee.ecran_largeur » et « lobee.perte_ecran » du lot 39, R249 et R250, 2026-12-26 ; 335, plus la « tir.geste » du lot 38, R248, 2026-12-26 ; 334, plus la « tir_loin.defenseurs_surface_min » du lot 37, R247, 2026-12-26 ; 333, plus la « interception.taux » du lot 36, R246, 2026-12-26 ; 329, plus les quatre « occasion.* » du lot 35, R244 et R245, 2026-12-26 ; 323, plus les six « tetes.* » du lot 34, R243, 2026-12-26 ; 322, plus la « ballon_contre.restitution » du lot 33, R242, 2026-12-26 ; 318, plus les quatre « retenue.* » du lot 32, R241, 2026-12-26 ; 317, plus la « retrait.tiers_offensif_depuis » du lot 31, R240, 2026-12-26 ; 316, plus la « retrait.recul_min » du lot 30, R237, 2026-12-26 ; 311, plus les cinq du lot 29, « passe_sure.pari », « passe_sure.reussite », « passe_sure.longueur_max », « lobee.longueur_libre » et « lobee.fermeture_min », R235 et R236, 2026-12-26 ; 309, plus les deux du lot 28, « pression_construction.marge_temps » et « debordement.zone », R233 et R234, 2026-12-26 ; 309 : 305, plus les quatre du lot 27, « gardien_lit.distance_max », « tir_distance.proche », « tir_distance.lointaine » et « tir_distance.facteur_lointain » ; 301, plus les quatre du lot 26, « gardien.part_bloc », « tir_loin.distance_min », « tir_loin.probabilite » et « tir_loin.part_reglage », R229 et R230, 2026-12-25 ; 301 : 298, plus les trois du lot 25, « premiere.distance_adversaire », « tacle_mesure.seuil » et « tir_devie.part_vitesse », R227, R228 et R217, 2026-12-25 ; 298 : 293, plus les cinq du lot 24, « hors_jeu.marge_attaquant », « hors_jeu.lecture_passeur », « faute.part_retard », « faute.coefficient_surface » et « faute.vitesse_imprudente », R225 et R226, 2026-12-25 ; 293 : 290, plus les trois du lot 23, « sorties.tete_erreur_angle », « sorties.vitesse_captee » et « sorties.vitesse_repoussee », R224, 2026-12-25 ; 290 : 287, plus les trois du lot 21, « ailes.liberte_min », « ailes.bloc_plein » et « ailes.preference », R222, 2026-12-25 ; 287 : 284, plus les trois du lot 20, « reception_surface.portee », « reception_surface.distance_defenseur » et « reception_surface.part_duel », R221, 2026-12-25 ; 284 : 281, plus les trois du lot 19, « garde.distance », « garde.rayon_surface » et « garde.portee_ballon », R220, 2026-12-25 ; 281 : 280, plus « tir.part_decision » du calibrage 4, 2026-12-25 ; 280 : 272, plus les huit du lot 15, « penalty.part_gauche », « penalty.part_centre », « remise.marge_surface », « remise.attente_max », « arret.part_vitesse », « tete_but.vitesse », « tete_but.facteur_dispersion » et « mur.ecartement », R202 à R209, 2026-12-23 ; 272 : 271, plus celle du lot 14b, « tir.coefficient_dispersion_match », l'étalonnage de la précision, 2026-12-23 ; 271 : 270, plus celle du lot 12, « appel.course_max », R189 et R190, 2026-12-22 ; 270 : 268, plus les deux du lot « valeur de la possession », « possession.passes_suivantes » et « tir.part_reprise », R164 et R168, 2026-12-21 ; 268 : 262, plus les six du lot de corrections du diagnostic, « tir.montee_ref », « gardien.depart_anticipe », « gardien.lecture_lente », « gardien.lecture_vive », « gardien.avancee_max_tir » et « designation.marge_relais », R159, R161, R162 et R163, 2026-12-21 ; 262 : 260, plus les deux de la défense collective, « ligne.ecart_recul » et « corps.rayon », R151 et R155, chantier 4 de l'audit, 2026-12-21 ; 260 : 257, plus les trois de la valeur du jeu du porteur, « menace.max », « menace.points_de_tir » et « course.distance_arret », R140 à R142, chantier 3 de l'audit, 2026-12-21 ; 257 : 228, plus les vingt-neuf du tir et du gardien, quinze « tir.* » et quatorze « gardien.* », R131 à R138, chantier 2 de l'audit, 2026-12-20 ; 228 : 225, plus les trois du pressing sur la passe, « declenchement.demi_angle », « declenchement.rayon_soutien » et « designation.marge_maintien », R127 et R129, chantier 1 de l'audit, 2026-12-20 ; 225 : 218, plus les sept de « sortir ou tenir », « sortie.profondeur_ligne », « sortie.angle_max », « sortie.angle_interieur », « sortie.demi_largeur_axe », « approche.distance », « approche.allure_min » et « ligne.intervalle_max », R119 à R125, cycle 2.6, lot 2, 2026-12-16 ; 218 : 216, plus « ombre.rayon » et « ombre.distance_receveur », R116, cycle 2.6, lot 1, 2026-12-16 ; 216 : 215, plus « duel_aerien.distance_degagement », R111, tâche 2.4, 2026-12-15 ; 215 : 214, plus « compensation.marge », R106, 2026-12-15 ; 214 : 212, plus « retard.distance_couverture » et « retour.marge », R102 et R103, tâche 2.3c, 2026-12-15 ; 212 : 209, plus les trois « lecture.* » de « anticiper une passe », R104, tâche 2.2i, 2026-12-14 ; 209 : 208, plus « axe.part_prise », retouche de l'axe du 2026-12-14 ; 208 : 199, plus les neuf « axe.* » de « protéger l'axe », R97 à R101, 2026-12-13 ; 199 depuis la tâche 2.2g : sept « controle » retirées, huit ajoutées ; avant, 198 : 186, moins « ballon.frottement », plus les six du ballon naturel, 2026-12-11, plus « chasse.marge_attente », tâche 2.1e, plus « temporisation.usure » et « temporisation.delai_usure », 2026-12-12, plus « chasse.k_interception » et « controle.rayon_surpris », tâche 2.2 étape 3, plus « anticipation.reaction_ecart », « anticipation.reaction_max » devenue « anticipation.reaction_moyenne », tâche 2.2e, plus « passe.marge_ligne », tâche 2.2f), chacune avec une valeur, une unité et un mécanisme en clair")]
    public void LesCentQuatreVingtTroisValeurs()
    {
        IReadOnlyList<string> noms = NomsDansLeFichier(Depot.Racine);
        Assert.True(noms.Count == ValeursDeLaSpecification,
            $"donnees/reglages/agents.json contient {noms.Count} valeurs ; la spécification en compte {ValeursDeLaSpecification} " +
            "(specs/moteur-de-match/01-etapes-1-2.md, section « Les valeurs de réglage du moteur »). " +
            "Regarde quelle valeur a été ajoutée ou retirée du fichier, et compare-la au tableau de la spécification.");
        string[] doublons = noms.GroupBy(n => n).Where(g => g.Count() > 1).Select(g => g.Key).ToArray();
        Assert.True(doublons.Length == 0,
            $"donnees/reglages/agents.json donne deux fois : {string.Join(", ", doublons)}. Garde une seule ligne par nom, celle dont la valeur est celle de la spécification.");

        // Lecture stricte, comme le moteur la fera : chaque valeur a exactement valeur, unite, mecanisme.
        ReglagesLus lus = new DonneesDuJeu(Depot.Racine).LireReglages("agents", noms);
        Assert.Equal("donnees/reglages/agents.json", lus.Fichier);
        Assert.True(lus.Valeurs.Count == ValeursDeLaSpecification,
            $"La lecture d'agents.json rend {lus.Valeurs.Count} valeurs au lieu de {ValeursDeLaSpecification} : regarde le module Données (LireReglages), pas le fichier.");
        Assert.All(lus.Valeurs, v =>
        {
            Assert.False(string.IsNullOrWhiteSpace(v.Unite), $"« {v.Nom} » n'a pas d'unité.");
            Assert.True(v.Mecanisme.Length >= 15, $"« {v.Nom} » n'a pas de mécanisme en une phrase.");
            Assert.True(double.IsFinite(v.Valeur), $"« {v.Nom} » n'a pas une valeur finie.");
            // Un nom de domaine, un point, un nom de valeur : « passe.vitesse_max ».
            Assert.Matches("^[a-z_]+\\.[a-z_]+$", v.Nom);
        });
    }

    [Fact(DisplayName = "Données (1.0a) : agents.json garde les quatre valeurs ajoutées à la reprise de la spécification")]
    public void LesQuatreValeursDeLaReprise()
    {
        IReadOnlyList<string> noms = NomsDansLeFichier(Depot.Racine);
        foreach (string nom in new[] { "remise.allure", "gardien_provisoire.allure", "tir.eventail_contre", "duel_aerien.base" })
            Assert.Contains(nom, noms);
    }

    [Fact(DisplayName = "Données (1.0a) : une valeur d'agents.json sans mécanisme, ou une valeur en trop, arrête la lecture avec le nom de la clé")]
    public void AgentsStrict()
    {
        string racine = Depot.CopieDesDonnees();
        IReadOnlyList<string> noms = NomsDansLeFichier(racine);
        Depot.Remplacer(racine, "donnees/reglages/agents.json", "\"valeurs\": {",
            "\"valeurs\": {\n    \"essai.en_trop\": { \"valeur\": 1, \"unite\": \"u\", \"mecanisme\": \"m\" },");
        ErreurDeDonnees e = Assert.Throws<ErreurDeDonnees>(() => new DonneesDuJeu(racine).LireReglages("agents", noms));
        Assert.Contains("Clé inconnue dans donnees/reglages/agents.json : « valeurs → essai.en_trop »", e.Message);

        string racine2 = Depot.CopieDesDonnees();
        string texte = File.ReadAllText(Path.Combine(racine2, "donnees", "reglages", "agents.json"));
        int debut = texte.IndexOf("\"mecanisme\"", texte.IndexOf("\"ballon.roulement_base\"", StringComparison.Ordinal), StringComparison.Ordinal);
        int fin = texte.IndexOf('\n', debut);
        File.WriteAllText(Path.Combine(racine2, "donnees", "reglages", "agents.json"),
            texte.Substring(0, debut) + "\"commentaire\": \"x\"" + texte.Substring(fin));
        ErreurDeDonnees e2 = Assert.Throws<ErreurDeDonnees>(() => new DonneesDuJeu(racine2).LireReglages("agents", noms));
        Assert.Contains("ballon.roulement_base → mecanisme", e2.Message);
    }

    // ------------------------------------------------------------------ équipes à dix-sept champs

    [Fact(DisplayName = "Données (1.0a, demande 10) : un joueur d'équipe d'essai porte exactement les dix-sept champs de la spécification")]
    public void DixSeptChamps()
    {
        Assert.Equal(17, LectureDesEquipes.ChampsDUnJoueur.Count);
        Assert.Equal(
            new[]
            {
                "numero", "gardien", "vision", "qualite_decision", "sang_froid", "anticipation", "placement_defensif",
                "vitesse", "acceleration", "passe", "tir", "controle", "dribble", "tacle", "taille", "detente", "timing",
            },
            LectureDesEquipes.ChampsDUnJoueur);
    }

    [Fact(DisplayName = "Données (1.0a) : les équipes de base se lisent : onze joueurs, le 1 gardien, attributs à 50, taille 180, emplacement k pour le numéro k")]
    public void EquipesDeBase()
    {
        var donnees = new DonneesDuJeu(Depot.Racine);
        foreach (string nom in new[] { "equipe-a", "equipe-b" })
        {
            EquipeLue e = donnees.LireEquipe("agents", nom);
            Assert.Equal($"donnees/equipes/{nom}.json", e.Fichier);
            Assert.Equal(Enumerable.Range(1, 11), e.Joueurs.Select(j => j.Numero));
            Assert.Equal(Enumerable.Range(1, 11), e.Composition!);
            foreach (JoueurLu j in e.Joueurs)
            {
                Assert.Equal(16, j.Qualites.Champs.Count);
                Assert.Equal(j.Numero == 1, j.Qualites.Chercher("gardien")!.EnBooleen());
                Assert.Equal(180, j.Qualites.Chercher("taille")!.EnEntier());
                Assert.All(j.Qualites.Champs.Where(c => c.Nom is not ("gardien" or "taille")), c => Assert.Equal(50, c.Valeur.EnEntier()));
            }
        }
        Assert.Equal("Équipe A", donnees.LireEquipe("agents", "equipe-a").Nom);

        // Les équipes du moteur factice, elles, restent à un seul champ (numero), sans composition.
        EquipeLue factice = donnees.LireEquipe("factice", "equipe-a");
        Assert.Null(factice.Composition);
        Assert.All(factice.Joueurs, j => Assert.Empty(j.Qualites.Champs));
    }

    private const string Joueur2 = "{ \"numero\": 2, \"gardien\": false, \"vision\": 50,";

    [Theory(DisplayName = "Données (1.0a) : une équipe d'essai mal remplie est refusée avec un message qui nomme le fichier et la clé")]
    [InlineData("\"timing\": 50 },", "\"timing\": 50, \"placement_offensif\": 50 },", "Clé inconnue dans donnees/equipes/equipe-a.json : « joueurs[1] → placement_offensif »")]
    [InlineData(", \"timing\": 50 },", " },", "Clé manquante dans donnees/equipes/equipe-a.json : « joueurs[1] → timing »")]
    [InlineData(Joueur2, "{ \"numero\": 2, \"gardien\": false, \"vision\": 101,", "« joueurs[2] → vision »\nAttendu : un nombre entier de 0 à 100. Le fichier contient 101.")]
    [InlineData(Joueur2, "{ \"numero\": 2, \"gardien\": false, \"vision\": 50.5,", "Attendu : un nombre entier")]
    [InlineData(Joueur2, "{ \"numero\": 2, \"gardien\": \"non\", \"vision\": 50,", "Attendu : true ou false")]
    [InlineData(Joueur2, "{ \"numero\": 2, \"gardien\": true, \"vision\": 50,", "un seul joueur avec « gardien »: true. Le fichier en compte 2")]
    [InlineData("\"numero\": 2, \"gardien\": false, \"vision\": 50, \"qualite_decision\": 50, \"sang_froid\": 50, \"anticipation\": 50, \"placement_defensif\": 50, \"vitesse\": 50, \"acceleration\": 50, \"passe\": 50, \"tir\": 50, \"controle\": 50, \"dribble\": 50, \"tacle\": 50, \"taille\": 180",
        "\"numero\": 2, \"gardien\": false, \"vision\": 50, \"qualite_decision\": 50, \"sang_froid\": 50, \"anticipation\": 50, \"placement_defensif\": 50, \"vitesse\": 50, \"acceleration\": 50, \"passe\": 50, \"tir\": 50, \"controle\": 50, \"dribble\": 50, \"tacle\": 50, \"taille\": 140",
        "« joueurs[2] → taille »\nAttendu : un nombre entier de 150 à 210 centimètres")]
    [InlineData("\"11\": 11 }", "\"11\": 1 }", "« composition → 11 »\nLe numéro 1 occupe déjà un autre emplacement.")]
    [InlineData("\"11\": 11 }", "\"11\": 12 }", "Le numéro 12 n'est porté par aucun joueur de cette équipe.")]
    [InlineData(", \"11\": 11 }", " }", "Clé manquante dans donnees/equipes/equipe-a.json : « composition → 11 »")]
    public void EquipeMalRemplie(string ancien, string nouveau, string attendu)
    {
        string racine = Depot.CopieDesDonnees();
        string chemin = Path.Combine(racine, "donnees", "equipes", "equipe-a.json");
        string texte = File.ReadAllText(chemin);
        int i = texte.IndexOf(ancien, StringComparison.Ordinal);
        Assert.True(i >= 0, $"« {ancien} » absent du fichier : le test est à revoir.");
        File.WriteAllText(chemin, texte.Substring(0, i) + nouveau + texte.Substring(i + ancien.Length));
        ErreurDeDonnees e = Assert.Throws<ErreurDeDonnees>(() => new DonneesDuJeu(racine).LireEquipe("agents", "equipe-a"));
        Assert.Contains(attendu, e.Message);
        Assert.Contains("donnees/equipes/equipe-a.json", e.Message);
    }

    [Fact(DisplayName = "Données (1.0a) : une équipe d'essai du moteur à agents a exactement onze joueurs")]
    public void OnzeJoueurs()
    {
        string racine = Depot.CopieDesDonnees();
        string chemin = Path.Combine(racine, "donnees", "equipes", "equipe-b.json");
        string[] lignes = File.ReadAllLines(chemin);
        // On retire la ligne du numéro 11 et la virgule de la ligne d'avant.
        int onze = Array.FindIndex(lignes, l => l.Contains("\"numero\": 11,"));
        lignes[onze - 1] = lignes[onze - 1].TrimEnd(',');
        File.WriteAllLines(chemin, lignes.Where((_, k) => k != onze));
        ErreurDeDonnees e = Assert.Throws<ErreurDeDonnees>(() => new DonneesDuJeu(racine).LireEquipe("agents", "equipe-b"));
        Assert.Contains("exactement 11 joueurs", e.Message);
        Assert.Contains("en contient 10", e.Message);
    }

    // ------------------------------------------------------------------ réglages tactiques non lus (demande 5)

    [Fact(DisplayName = "Données (1.0a, demande 5) : un réglage tactique non lu est obligatoire, peut valoir null, et sa forme n'est pas contrôlée")]
    public void ReglagesNonLusANull()
    {
        var moteur = new MoteurFactice();
        string[] cles = moteur.ReglagesTactiquesLus.Concat(moteur.ReglagesTactiquesConnusNonLus).ToArray();
        Assert.Contains("essai.inutilise", moteur.ReglagesTactiquesConnusNonLus);

        // null : accepté (c'est le fichier du dépôt).
        Assert.True(new DonneesDuJeu(Depot.Racine).LireTactique("factice", "tactique-essai", cles).Reglages.Chercher("essai.inutilise")!.EstNul);

        // Une forme quelconque : transmise telle quelle, sans contrôle.
        string racine = Depot.CopieDesDonnees();
        Depot.Remplacer(racine, "donnees/factice/tactique-essai.json", "\"essai.inutilise\": null",
            "\"essai.inutilise\": { \"liens\": [1, \"deux\", null], \"cran\": 4.5 }");
        Valeur v = new DonneesDuJeu(racine).LireTactique("factice", "tactique-essai", cles).Reglages.Chercher("essai.inutilise")!;
        Assert.Equal("deux", v.Chercher("liens")!.Elements[1].EnTexte());

        // Absente : refusée, avec ce qui était attendu.
        string racine2 = Depot.CopieDesDonnees();
        Depot.Remplacer(racine2, "donnees/factice/tactique-essai.json", ",\n    \"essai.inutilise\": null", "");
        ErreurDeDonnees e = Assert.Throws<ErreurDeDonnees>(() => new DonneesDuJeu(racine2).LireTactique("factice", "tactique-essai", cles));
        Assert.Contains("Clé manquante dans donnees/factice/tactique-essai.json : « reglages → essai.inutilise »", e.Message);
        Assert.Contains("une valeur (ou null)", e.Message);
    }
}
