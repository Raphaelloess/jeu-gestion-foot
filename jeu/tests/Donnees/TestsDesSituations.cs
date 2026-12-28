using Jeu.Donnees;
using Jeu.Noyau;
using Xunit;

namespace Jeu.Tests.LectureDesDonnees;

/// <summary>
/// Tâche 1.0a (demande 4) : la lecture stricte des situations de test. Les fichiers d'essai sont écrits
/// ici, dans une copie des données, à côté de la seule situation livrée, « immobile » (tâche 1.1).
/// </summary>
public class TestsDesSituations
{
    /// <summary>S01 de la spécification : un joueur seul, une cible et une allure imposées, pas de ballon.</summary>
    internal const string Course = """
        {
          "version_format": 1,
          "format": "situation-de-test",
          "nom": "course",
          "moteur": "agents",
          "description": "S01. A7 seul court vers une cible à 30 mètres.",
          "equipes": {
            "A": { "equipe": "equipe-a", "tactique": "base-442" },
            "B": { "equipe": "equipe-b", "tactique": "base-442" }
          },
          "terrain": { "longueur": 40, "largeur": 30 },
          "duree": 80,
          "possession": null,
          "ballon": null,
          "joueurs": [
            { "equipe": "A", "numero": 7, "statut": "libre", "position": [5, 0], "poste": null, "vitesse": [0, 0],
              "cible": [35, 0], "allure": 1, "geste": null, "attributs": {} }
          ],
          "deplacements": [],
          "affichage": { "pastille": { "equipe": "A", "numero": 7 }, "hauteur_du_ballon": false }
        }
        """;

    /// <summary>
    /// Une situation qui emploie tout le vocabulaire : un porteur forcé puis figé avec tirages imposés,
    /// un joueur posté, un joueur déplacé par la situation, un écart d'attribut.
    /// </summary>
    private const string Complete = """
        {
          "version_format": 1,
          "format": "situation-de-test",
          "nom": "complete",
          "moteur": "agents",
          "description": "Essai de lecture : tout le vocabulaire.",
          "equipes": {
            "A": { "equipe": "equipe-a", "tactique": "base-442" },
            "B": { "equipe": "equipe-b", "tactique": "base-442" }
          },
          "terrain": { "longueur": 105, "largeur": 68 },
          "duree": 120,
          "possession": "A",
          "ballon": { "etat": "tenu", "porteur": { "equipe": "A", "numero": 7 }, "position": null,
                      "hauteur": 0, "vitesse": [0, 0, 0], "remise": null },
          "joueurs": [
            { "equipe": "A", "numero": 7, "statut": "force_puis_fige", "position": [88.5, 6], "poste": null, "vitesse": [0, 0],
              "cible": null, "allure": null,
              "geste": { "nom": "TIRER", "parametres": { "vise_but": [-2.66, 1.0], "vitesse": null },
                         "erreur": "imposee", "tirages": [0.5, 1.0] },
              "attributs": { "tir": 80, "taille": 190 } },
            { "equipe": "A", "numero": 10, "statut": "libre", "position": null, "poste": [60, 0], "vitesse": [0, 0],
              "cible": null, "allure": null, "geste": null, "attributs": {} },
            { "equipe": "B", "numero": 4, "statut": "deplace", "position": [95, 3], "poste": null, "vitesse": [0, 0],
              "cible": null, "allure": null, "geste": null, "attributs": {} },
            { "equipe": "B", "numero": 1, "statut": "fige", "position": [103, 0], "poste": null, "vitesse": [0, 0],
              "cible": null, "allure": null, "geste": null, "attributs": {} }
          ],
          "deplacements": [
            { "qui": { "equipe": "B", "numero": 4 }, "du_pas": 0, "au_pas": 50, "depart": [95, 3], "arrivee": [90, 3] },
            { "qui": "ballon", "du_pas": 60, "au_pas": 60, "depart": [80, 0], "arrivee": [80, 0] }
          ],
          "affichage": { "pastille": null, "hauteur_du_ballon": true }
        }
        """;

    private static string Ecrire(string racine, string nom, string texte)
    {
        string dossier = Path.Combine(racine, "donnees", "situations");
        Directory.CreateDirectory(dossier);
        File.WriteAllText(Path.Combine(dossier, nom + ".json"), texte);
        return racine;
    }

    private static SituationLue Lire(string texte, string nom = "course") =>
        new DonneesDuJeu(Ecrire(Depot.CopieDesDonnees(), nom, texte)).LireSituation(nom);

    [Fact(DisplayName = "Situations (1.0a) : une situation se lit ; son départ, son affichage, son terrain et sa durée sont rendus")]
    public void SituationSimple()
    {
        string racine = Ecrire(Depot.CopieDesDonnees(), "course", Course);
        var donnees = new DonneesDuJeu(racine);
        // « immobile » est livrée avec la tâche 1.1, S01 à S03 avec la tâche 1.2a, S04 à S10 et S36 avec la tâche 1.3, s03-b et S22 à S26 avec la tâche 1.4a, S16, S17, S25, S27, S28 et S42 avec la tâche 1.4b, S11 à S15, S18 à S21, S40 et S41 avec la tâche 1.4c1, S29 et S30 avec la tâche 2.2a2, S37 et S38 avec la tâche 2.2b, S61 et ses huit variantes avec R114 (2026-12-15), S63 et ses quatre variantes avec R115 (2026-12-15), S35 et ses quatre variantes, S58 et ses deux variantes avec la tâche 2.4, S65 à S70 et leurs variantes avec le lot 1 du cycle 2.6, S71 à S78 et leurs variantes avec le lot 2 (2026-12-16) : la liste est rangée par ordre alphabétique.
        Assert.Equal(new[] { "banc-tir-essai", "course", "immobile", "s01", "s01-cible-dehors", "s01-vitesse-90", "s02", "s03", "s03-b", "s04", "s05-hauteur-1", "s05-hauteur-5", "s05-ligne-1", "s05-ligne-5", "s06-compacite-1", "s06-compacite-5", "s07-largeur-1", "s07-largeur-5", "s08", "s09-rayon-1", "s09-rayon-5", "s10-rigueur-1", "s10-rigueur-5", "s100", "s100-passe", "s100-sans-regle", "s101", "s101-axe", "s101-ligne", "s101-loin", "s101-sans-regle", "s102", "s102-retour", "s102-sans-regle", "s103", "s103-reflexes-20", "s103-reflexes-80", "s104", "s104-haut", "s104-haut-sans-regle", "s104-sans-regle", "s104-vitesse-18", "s104-vitesse-18-sans-regle", "s104-z2", "s104-z2-sans-regle", "s105", "s105-aile", "s105-aile-sans-regle", "s105-cran-5", "s105-sans-regle", "s106", "s106-il-file", "s106-il-file-sans-regle", "s106-ligne", "s106-ligne-sans-regle", "s106-sans-regle", "s107-bon", "s107-mauvais", "s107-sans-regle", "s108", "s108-11", "s108-4", "s108-8", "s108-cote", "s108-il-avance", "s108-loin", "s109", "s109-gardien-fort", "s11", "s110", "s110-aile-fermee", "s110-sans-suite", "s111-attendre", "s111-ressortir", "s112", "s112-dribbleur", "s112-il-arrive", "s112-pas-couvert", "s112-sans-regle", "s113", "s113-pas-couvert", "s113-sans-regle", "s114", "s114-sans-regle", "s115", "s115-sans-mur", "s115-sans-regle", "s116", "s116-sans-regle", "s117", "s117-ancien-duel", "s117-seul", "s118", "s118-grand", "s118-petit", "s118-sans-regle", "s118-tous-grands", "s118-tous-grands-sans-regle", "s119", "s119-miroir", "s119-sans-regle", "s119-trop-loin", "s119-trop-loin-sans-regle", "s12-qualite-10", "s12-qualite-90", "s120", "s120-de-dos", "s120-de-face", "s120-il-arrive", "s120-pas-de-faute", "s120-sans-regle", "s120-surface", "s121", "s121-dans-sa-surface", "s121-pas-de-faute", "s121-sans-regle", "s122", "s122-demarque", "s122-loin", "s122-sans-regle", "s123", "s123-ferme", "s123-sans-regle", "s124", "s124-sans-regle", "s125", "s125-personne", "s125-sans-regle", "s125-seul", "s127", "s127-au-centre", "s127-sans-regle", "s128", "s128-couvert", "s128-sans-regle", "s129", "s129-contact", "s129-contact-sans-regle", "s129-sans-regle", "s13-risque-1", "s13-risque-5", "s130", "s130-dernier", "s130-dernier-sans-regle", "s130-egaux", "s130-egaux-sans-regle", "s130-fort", "s130-fort-de-dos", "s130-fort-de-dos-sans-regle", "s130-fort-sans-regle", "s130-sans-regle", "s131-s110", "s131-s112", "s131-s115", "s131-s117", "s131-s88", "s131-s90", "s132", "s132-sans-regle", "s133", "s133-exterieur", "s133-sans-regle", "s134", "s134-gardien-decale", "s134-impose", "s134-sans-regle", "s135", "s135-cran-1", "s135-cran-5", "s135-sans-regle", "s136", "s136-aile", "s136-cran-1", "s136-il-le-suit", "s136-sans-regle", "s137", "s137-ballon-passe", "s137-cran-1", "s137-sans-regle", "s137-seul", "s138", "s138-decrochage", "s138-defense", "s138-interieur", "s138-largeur", "s138-profondeur", "s138-sans-regle", "s139-s108", "s139-s122", "s139-s123", "s139-s127", "s139-s85", "s14-courte", "s14-longue", "s140", "s140-en-retrait", "s140-sans-regle", "s140-seul", "s141", "s141-coupee", "s141-r193-seule", "s141-sans-regle", "s142", "s142-sans-regle", "s143", "s143-pret", "s143-sans-regle", "s143-vers-le-ballon", "s144", "s144-sans-regle", "s146-s101", "s146-s108", "s146-s132", "s146-s133", "s146-s85", "s146-s86", "s146-s87", "s147", "s147-coupee", "s147-en-retrait", "s147-en-retrait-sans-regle", "s147-sans-regle", "s148", "s148-depasse", "s148-depasse-sans-regle", "s148-loin-du-but", "s148-sans-regle", "s149", "s149-sans-regle", "s15-vision-10", "s15-vision-90", "s151", "s151-camp-adverse", "s151-cran-1", "s151-cran-1-sans-regle", "s151-cran-5", "s151-cran-5-sans-regle", "s151-reste-devant", "s151-sans-regle", "s152-s100", "s152-s101", "s152-s102", "s152-s105", "s152-s127", "s152-s128", "s152-s129", "s152-s140", "s152-s141", "s152-s142", "s152-s50", "s152-s79", "s152-s85", "s152-s86", "s152-s87", "s152-s95", "s152-s96", "s152-s97", "s152-s98", "s152-s99", "s153", "s153-dehors", "s153-limite", "s153-sans-regle", "s154", "s154-attaquant", "s154-autre-cote", "s154-gardien", "s154-personne", "s154-sans-regle", "s155", "s155-repousse", "s155-repousse-sans-regle", "s155-revient", "s156", "s156-presse", "s156-sans-regle", "s157", "s157-loin", "s157-sa-surface", "s157-sans-regle", "s158", "s158-hors-jeu", "s158-loin", "s158-partenaires", "s158-sans-mur", "s158-sans-regle", "s159", "s159-hors-jeu", "s159-sans-regle", "s16", "s160", "s160-de-dos", "s160-deuxieme", "s160-prometteuse", "s160-rien", "s160-sans-regle", "s160-surface", "s161", "s161-sans-regle", "s17", "s18-tirs-de-loin-1", "s18-tirs-de-loin-5", "s19-centre-1", "s19-centre-5", "s20", "s20-adversaire", "s21", "s21-un-adversaire", "s22", "s23", "s24", "s25", "s25-passe", "s26", "s27", "s27-engagement", "s28", "s29", "s29-loin", "s30-coupe", "s30-pressing-1", "s30-pressing-5", "s31", "s31-force", "s31-force-gagne", "s32-agressivite-1", "s32-agressivite-5", "s33", "s33-force", "s33-force-perdu", "s34", "s34-force", "s34-force-surface", "s34-surface", "s35", "s35-30m", "s35-gardien", "s35-gardien-duel", "s35-sans-b", "s36", "s37-serrage-1", "s37-serrage-5", "s38", "s40", "s41", "s42", "s42-arret", "s42-non-cadre", "s42-pression", "s43", "s43-blocage-sans-usure", "s44", "s45", "s46", "s47", "s48", "s49", "s50", "s50-ballon-bas", "s50-cran-3", "s50-sans-axe", "s51", "s53", "s53-couvert", "s53-dernier", "s54", "s54-sans-retour", "s55", "s55-derriere", "s55-fort", "s55-sans-anticipation", "s56", "s56-fort", "s56-part", "s57", "s57-ligne", "s57-ligne-sans-compensation", "s57-sans-compensation", "s58", "s58-duel", "s58-sans-regle", "s59", "s59-axe-ouvert", "s59-cran-1", "s59-sans-regle", "s60", "s60-passe", "s60-passe-sans-prise", "s60-sans-prise", "s61", "s61-avant", "s61-avant-faute", "s61-centre", "s61-conduite", "s61-degagement", "s61-jambes", "s61-sans-tacle", "s61-tir", "s62", "s62-sans-compensation", "s62-seul", "s63", "s63-arret", "s63-arret-sans-regle", "s63-miroir", "s63-sans-regle", "s64", "s64-regle-du-15", "s65", "s65-appel", "s65-sans-regle", "s65-serrage-1", "s65-serrage-5", "s66", "s66-chacun-pour-soi", "s66-sans-regle", "s67", "s67-doublon", "s67-sans-regle", "s68", "s68-sans-regle", "s69", "s69-seul", "s70", "s70-sans-regle", "s71", "s71-seul", "s71-seul-sans-regle", "s72", "s72-appel", "s72-cote", "s72-cote-sans-regle", "s72-deux-menaces", "s72-sans-regle", "s73", "s73-conduite", "s73-sans-regle", "s74", "s74-appel", "s74-appel-sans-regle", "s74-sans-regle", "s75", "s75-lot-1-seul", "s75-sans-profondeur", "s76", "s76-effort-5", "s76-il-avance", "s76-il-avance-engage", "s76-il-avance-sans-regle", "s76-sans-regle", "s76-sans-regle-engage", "s77", "s77-il-fuit", "s77-il-fuit-sans-regle", "s77-sans-regle", "s78", "s78-ailier", "s78-ailier-sans-regle", "s78-conduite", "s78-conduite-engage", "s78-cote", "s78-cote-sans-regle", "s78-sans-regle", "s79", "s79-en-retard", "s79-isolee", "s79-laterale", "s79-loin", "s79-loin-cran-5", "s79-retrait", "s79-sans-regle", "s80", "s80-il-fuit", "s80-sans-regle",
            // Chantier 2 de l'audit (R131 à R139, le tir et le gardien, 2026-12-20) : vingt-quatre situations, S81 à S87 et leurs variantes.
            "s81", "s81-pression", "s81-sans-regle", "s81-vitesse-23", "s81-vitesse-23-sans-regle", "s82", "s82-ambidextre", "s82-gauche", "s83", "s83-defenseur", "s83-gardien-decale", "s83-reflexes-20", "s83-reflexes-80", "s84", "s84-entre-poteaux", "s84-sans-regle", "s85", "s85-pas-seul", "s85-sans-regle", "s86", "s86-attaquant-devant", "s86-sans-regle", "s87", "s87-loin", "s87-sans-monter",
            // Chantier 3 de l'audit (R140 à R148, la valeur du jeu du porteur, 2026-12-21) : vingt-trois situations, S88 à S94 et leurs variantes.
            "s88", "s88-sans-regle", "s88-unite-seule", "s89", "s89-cote-ouvert", "s89-sans-course", "s90", "s90-immobile", "s90-sans-attente", "s91", "s91-rapide", "s91-sans-course", "s92", "s92-couvert", "s92-couvert-sans-regle", "s92-sans-regle", "s93", "s93-presse", "s93-sans-regle", "s93-seul", "s94-il-arrive", "s94-il-reste", "s94-sans-regle",
            // Chantier 4 de l'audit (R149 à R157, la défense collective, 2026-12-21) : trente situations, S95 à S102 et leurs variantes (S100 à S102 sont rangées plus haut, après « s10-rigueur-5 »), et « s84-entre-poteaux ».
            "s95", "s95-presse", "s95-sans-regle", "s96", "s96-dernier", "s96-il-conduit", "s96-il-conduit-vite", "s96-sans-regle", "s96-seul", "s97", "s97-il-repart", "s97-sans-regle", "s98", "s98-sans-regle", "s99", "s99-de-cote", "s99-elimine", "s99-sans-regle" }, donnees.Situations());
        SituationLue s = donnees.LireSituation("course");
        Assert.Equal("donnees/situations/course.json", s.Fichier);
        Assert.Equal("agents", s.Moteur);
        Assert.Equal(4000, s.LongueurDuTerrainCm);
        Assert.Equal(3000, s.LargeurDuTerrainCm);
        Assert.Equal(80, s.DureeEnPas);
        Assert.Equal(("equipe-a", "base-442", "equipe-b", "base-442"), (s.EquipeA, s.TactiqueA, s.EquipeB, s.TactiqueB));
        Assert.Equal(new[] { "duree", "possession", "ballon", "joueurs", "deplacements" }, s.Depart.Champs.Select(c => c.Nom));
        Assert.True(s.Depart.Chercher("ballon")!.EstNul);
        Assert.Equal(35, s.Depart.Chercher("joueurs")!.Elements[0].Chercher("cible")!.Elements[0].EnEntier());
        Assert.Equal(7, s.Affichage.Chercher("pastille")!.Chercher("numero")!.EnEntier());
        Assert.Matches("^[0-9a-f]{4}\\.[0-9a-f]{4}\\.[0-9a-f]{4}$", s.Empreinte);
    }

    [Fact(DisplayName = "Situations (1.0a) : tout le vocabulaire de la demande 4 se lit (forcé puis figé, tirages imposés, posté, déplacé, ballon tenu)")]
    public void SituationComplete()
    {
        SituationLue s = Lire(Complete, "complete");
        Valeur joueurs = s.Depart.Chercher("joueurs")!;
        Assert.Equal(4, joueurs.Elements.Count);
        Valeur geste = joueurs.Elements[0].Chercher("geste")!;
        Assert.Equal("TIRER", geste.Chercher("nom")!.EnTexte());
        Assert.Equal(1.0, geste.Chercher("tirages")!.Elements[1].EnReel());
        Assert.Equal(2, s.Depart.Chercher("deplacements")!.Elements.Count);
        Assert.Equal("A", s.Depart.Chercher("possession")!.EnTexte());
    }

    [Fact(DisplayName = "Situations (1.0a) : l'empreinte suit les valeurs du fichier, pas ses espaces ni ses fins de ligne")]
    public void EmpreinteSurLesValeurs()
    {
        string reference = Lire(Course).Empreinte;
        Assert.Equal(reference, Lire(Course.Replace("\n", "\r\n").Replace("  ", " ")).Empreinte);
        Assert.NotEqual(reference, Lire(Course.Replace("\"duree\": 80", "\"duree\": 81")).Empreinte);
    }

    [Fact(DisplayName = "Situations (1.0a) : une situation absente ou un nom avec un dossier sont refusés avec un message qui dit quoi faire")]
    public void SituationAbsente()
    {
        var donnees = new DonneesDuJeu(Depot.CopieDesDonnees());
        ErreurDeDonnees e = Assert.Throws<ErreurDeDonnees>(() => donnees.LireSituation("inconnue"));
        Assert.Contains("Fichier introuvable : donnees/situations/inconnue.json", e.Message);
        ErreurDeDonnees e2 = Assert.Throws<ErreurDeDonnees>(() => donnees.LireSituation("../reglages/agents"));
        Assert.Contains("Nom de situation refusé", e2.Message);
        Assert.Contains("Exemple : course", e2.Message);
    }

    [Theory(DisplayName = "Situations (1.0a) : une situation mal écrite est refusée avec un message qui nomme le fichier, la clé et ce qui était attendu")]
    // Le fichier lui-même.
    [InlineData("course", "\"nom\": \"course\"", "\"nom\": \"autre\"", "Attendu : « course », comme le nom du fichier")]
    [InlineData("course", "\"situation-de-test\"", "\"scenario\"", "ce n'est pas une situation de test")]
    [InlineData("course", "\"duree\": 80", "\"duree\": 0", "au moins 1 pas")]
    [InlineData("course", "\"possession\": null,", "", "Clé manquante dans donnees/situations/course.json : « possession »")]
    [InlineData("course", "\"deplacements\": [],", "\"deplacements\": [], \"graines\": [1],", "Clé inconnue dans donnees/situations/course.json : « graines »")]
    [InlineData("course", "\"longueur\": 40", "\"longueur\": 40,5", "Fichier mal formé : donnees/situations/course.json")]
    // Les joueurs.
    [InlineData("course", "\"statut\": \"libre\"", "\"statut\": \"immobile\"", "Attendu : l'un de « libre », « fige », « force », « force_puis_fige », « deplace »")]
    [InlineData("course", "\"position\": [5, 0]", "\"position\": [45, 0]", "Le point (45.00 ; 0.00) est hors du terrain : u va de 0 à 40.00, v de -15.00 à 15.00")]
    [InlineData("course", "\"allure\": 1,", "\"allure\": null,", "Une cible imposée et une allure imposée vont ensemble")]
    [InlineData("course", "\"allure\": 1,", "\"allure\": 1.5,", "« joueurs[1] → allure »")]
    [InlineData("course", "\"statut\": \"libre\"", "\"statut\": \"force\"", "a un premier geste imposé : écris-le ici")]
    [InlineData("course", "\"attributs\": {}", "\"attributs\": { \"vitesse\": 90, \"creativite\": 50 }", "« creativite » n'est pas un attribut qu'une situation peut changer")]
    [InlineData("course", "\"attributs\": {}", "\"attributs\": { \"vitesse\": 190 }", "un nombre entier de 0 à 100")]
    [InlineData("course", "\"vitesse\": [0, 0]", "\"vitesse\": [0]", "une liste de 2 nombres entre crochets")]
    [InlineData("course", "\"pastille\": { \"equipe\": \"A\", \"numero\": 7 }", "\"pastille\": { \"equipe\": \"B\", \"numero\": 7 }", "« pastille » désigne le joueur 7 de l'équipe B, qui n'est pas posé dans « joueurs »")]
    // Le geste forcé et les tirages imposés.
    [InlineData("complete", "\"nom\": \"TIRER\"", "\"nom\": \"FRAPPER\"", "Attendu : l'un de « PASSER », « TIRER »")]
    [InlineData("complete", "\"vise_but\": [-2.66, 1.0], ", "", "Clé manquante dans donnees/situations/complete.json : « joueurs[1] → geste → parametres → vise_but »")]
    [InlineData("complete", "\"tirages\": [0.5, 1.0]", "\"tirages\": [0.5, 3.5]", "chacun de −3 à +3")]
    [InlineData("complete", "\"erreur\": \"imposee\"", "\"erreur\": \"sans_erreur\"", "Des tirages imposés ne vont qu'avec « erreur »: \"imposee\"")]
    [InlineData("complete", "\"statut\": \"fige\"", "\"statut\": \"deplace\"", "le joueur 1 de l'équipe B a le statut « deplace », mais aucun déplacement ne le nomme")]
    // Le ballon et les déplacements.
    [InlineData("complete", "\"numero\": 7 }, \"position\": null,", "\"numero\": 7 }, \"position\": [80, 0],", "Un ballon « tenu » est à la position de son porteur : écris null.")]
    [InlineData("complete", "\"possession\": \"A\"", "\"possession\": \"B\"", "La possession imposée est « B », mais le porteur est de l'équipe A.")]
    [InlineData("complete", "\"etat\": \"tenu\"", "\"etat\": \"mort\"", "Un ballon « mort » n'a pas de porteur : écris null.")]
    [InlineData("complete", "\"qui\": { \"equipe\": \"B\", \"numero\": 4 }", "\"qui\": { \"equipe\": \"A\", \"numero\": 10 }", "n'a pas le statut « deplace »")]
    [InlineData("complete", "\"au_pas\": 50", "\"au_pas\": 500", "au_pas ≤ la durée (120)")]
    public void SituationMalEcrite(string nom, string ancien, string nouveau, string attendu)
    {
        string texte = nom == "course" ? Course : Complete;
        int i = texte.IndexOf(ancien, StringComparison.Ordinal);
        Assert.True(i >= 0, $"« {ancien} » absent de la situation d'essai : le test est à revoir.");
        texte = texte.Substring(0, i) + nouveau + texte.Substring(i + ancien.Length);
        ErreurDeDonnees e = Assert.Throws<ErreurDeDonnees>(() => Lire(texte, nom));
        Assert.Contains(attendu, e.Message);
    }

    [Fact(DisplayName = "Situations (1.0a) : un ballon mort au pas 0 se lit avec sa remise ; sans remise, il est refusé")]
    public void BallonMortEtRemise()
    {
        string mort = Course
            .Replace("\"ballon\": null,", "\"ballon\": { \"etat\": \"mort\", \"porteur\": null, \"position\": [5.5, 0], \"hauteur\": 0, \"vitesse\": [0, 0, 0], \"remise\": { \"sorte\": \"six_metres\", \"equipe\": \"A\" } },");
        Assert.Equal("six_metres", Lire(mort).Depart.Chercher("ballon")!.Chercher("remise")!.Chercher("sorte")!.EnTexte());

        string sansRemise = mort.Replace("{ \"sorte\": \"six_metres\", \"equipe\": \"A\" }", "null");
        Assert.Contains("attend sa remise en jeu", Assert.Throws<ErreurDeDonnees>(() => Lire(sansRemise)).Message);

        // Lot 15 (2026-12-23) : « corner » et « penalty » sont des sortes de remise (R203, R202) ; une sorte inconnue reste refusée, et le message nomme les six.
        foreach (string sorte in new[] { "corner", "penalty" })
            Assert.Equal(sorte, Lire(mort.Replace("\"six_metres\"", "\"" + sorte + "\"")).Depart.Chercher("ballon")!.Chercher("remise")!.Chercher("sorte")!.EnTexte());
        string mauvaiseSorte = mort.Replace("\"six_metres\"", "\"rentree\"");
        Assert.Contains("« coup_d_envoi », « touche », « six_metres », « coup_franc », « corner », « penalty »", Assert.Throws<ErreurDeDonnees>(() => Lire(mauvaiseSorte)).Message);
    }

    [Fact(DisplayName = "Situations (1.0a) : une situation sans ballon ne peut pas déplacer le ballon")]
    public void PasDeBallonADeplacer()
    {
        string texte = Course.Replace("\"deplacements\": [],",
            "\"deplacements\": [ { \"qui\": \"ballon\", \"du_pas\": 0, \"au_pas\": 10, \"depart\": [1, 0], \"arrivee\": [2, 0] } ],");
        Assert.Contains("n'a pas de ballon", Assert.Throws<ErreurDeDonnees>(() => Lire(texte)).Message);
    }
}
