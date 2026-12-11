using Jeu.Donnees;
using Jeu.Noyau;
using Xunit;

namespace Jeu.Tests.LectureDesDonnees;

/// <summary>
/// Tâche 1.0c : la tactique de base « base-442 », sa lecture stricte et la liste R88 des réglages
/// tactiques reçus mais non lus. Les valeurs attendues sont recopiées de la spécification des étapes
/// 1 et 2 (sections « Entrée : les réglages tactiques » et « Le scénario de base »).
/// </summary>
public class TestsDesTactiques
{
    private const string Fichier = "donnees/tactiques/base-442.json";

    private static TactiqueLue Base(string racine) => new DonneesDuJeu(racine).LireTactique("base-442");

    /// <summary>Remplace la n-ième occurrence (à partir de 1) d'un texte dans la copie de la tactique.</summary>
    private static string Abimer(string ancien, string nouveau, int occurrence = 1)
    {
        string racine = Depot.CopieDesDonnees();
        string chemin = Path.Combine(racine, "donnees", "tactiques", "base-442.json");
        string texte = File.ReadAllText(chemin);
        int i = -1;
        for (int k = 0; k < occurrence; k++)
        {
            i = texte.IndexOf(ancien, i + 1, StringComparison.Ordinal);
            Assert.True(i >= 0, $"« {ancien} » (occurrence {occurrence}) absent de {Fichier} : le test est à revoir.");
        }
        File.WriteAllText(chemin, texte.Substring(0, i) + nouveau + texte.Substring(i + ancien.Length));
        return racine;
    }

    // ------------------------------------------------------------------ le fichier de base

    /// <summary>Positions de référence de la zone (2, 3), recopiées du tableau de la spécification.</summary>
    private static readonly (decimal U, decimal V)[] SansBallon =
        { (5, 0), (25, 18), (22, 6), (22, -6), (25, -18), (37, 20), (37, 7), (37, -7), (37, -20), (50, 6), (50, -6) };
    private static readonly (decimal U, decimal V)[] AvecBallon =
        { (8, 0), (38, 28), (28, 10), (28, -10), (38, -28), (55, 26), (45, 8), (45, -8), (55, -26), (65, 8), (65, -8) };

    [Fact(DisplayName = "Tactique (1.0c) : base-442 a ses quarante photos fabriquées par la règle de la spécification, positions au centimètre près")]
    public void QuarantePhotosDeLaRegle()
    {
        Valeur photos = Base(Depot.Racine).Reglages.Chercher("photos")!;
        Assert.Equal(40, photos.Elements.Count);
        var vues = new HashSet<string>();
        foreach (Valeur p in photos.Elements)
        {
            string etat = p.Chercher("etat")!.EnTexte();
            long h = p.Chercher("hauteur")!.EnEntier(), c = p.Chercher("couloir")!.EnEntier();
            Assert.True(vues.Add($"{etat}/{h}/{c}"));
            // R20 : centre de la zone ; puis la règle de fabrication du « scénario de base ».
            decimal uc = 13.125m + 26.25m * (h - 1), vc = -27.2m + 13.6m * (c - 1);
            bool avec = etat == "avec_ballon";
            (decimal U, decimal V)[] reference = avec ? AvecBallon : SansBallon;
            decimal ku = avec ? 0.7m : 0.6m, kv = avec ? 0.3m : 0.5m;
            for (int e = 1; e <= 11; e++)
            {
                decimal u = Math.Clamp(reference[e - 1].U + ku * (uc - 39.375m), 2m, 99m);
                decimal v = Math.Clamp(reference[e - 1].V + kv * vc, -33m, 33m);
                IReadOnlyList<Valeur> lu = p.Chercher("positions")!.Chercher(e.ToString())!.Elements;
                Assert.True(Math.Abs((decimal)lu[0].EnReel() - u) < 0.000001m && Math.Abs((decimal)lu[1].EnReel() - v) < 0.000001m,
                    $"Photo {etat} ({h}, {c}), emplacement {e} : attendu [{u}, {v}], le fichier contient [{lu[0].EnJson()}, {lu[1].EnJson()}].");
            }
            Assert.True(p.Chercher("variantes")!.EstNul);
        }
        Assert.Equal(40, vues.Count);
    }

    [Fact(DisplayName = "Tactique (1.0c) : base-442 a tous ses curseurs au cran 3, relance « mixte », les consignes lues à 3 et tous les réglages non lus à null")]
    public void ValeursDeBase()
    {
        TactiqueLue t = Base(Depot.Racine);
        Assert.Equal("base-442", t.Nom);
        Assert.Equal(Fichier, t.Fichier);
        Valeur roles = t.Reglages.Chercher("roles")!;
        Assert.Equal(11, roles.Champs.Count);
        foreach (Champ emplacement in roles.Champs)
            foreach (string role in LectureDesTactiques.Roles)
            {
                Valeur r = emplacement.Valeur.Chercher(role)!;
                Assert.Equal(LectureDesTactiques.Curseurs, r.Champs.Select(c => c.Nom));
                Assert.All(r.Champs, c => Assert.Equal(3, c.Valeur.EnEntier()));
            }

        Valeur consignes = t.Reglages.Chercher("consignes")!;
        Assert.Equal("mixte", consignes.Chercher("relance")!.Chercher("type")!.EnTexte());
        foreach (string chemin in new[] { "progression.largeur", "dernier_tiers.tirs_de_loin", "bloc.hauteur", "bloc.hauteur_ligne", "bloc.compacite", "bloc.agressivite_tacles" })
        {
            string[] m = chemin.Split('.');
            Assert.Equal(3, consignes.Chercher(m[0])!.Chercher(m[1])!.EnEntier());
        }
        foreach (string chemin in new[] { "relance.cible_gardien", "relance.premiere_ligne", "progression.tempo", "progression.cote_prefere", "progression.recherche", "dernier_tiers.centres", "dernier_tiers.patience", "bloc.piege_hors_jeu" })
        {
            string[] m = chemin.Split('.');
            Assert.True(consignes.Chercher(m[0])!.Chercher(m[1])!.EstNul, $"consignes.{chemin} devrait valoir null.");
        }
        Assert.True(consignes.Chercher("transition_offensive")!.EstNul);
        Assert.True(consignes.Chercher("transition_defensive")!.EstNul);
        Assert.All(LectureDesTactiques.ReglagesNonLusDePremierNiveau, cle => Assert.True(t.Reglages.Chercher(cle)!.EstNul, $"{cle} devrait valoir null."));
    }

    [Fact(DisplayName = "Tactique (1.0c) : pour le moteur à agents, la lecture d'une tactique passe par la lecture stricte de la spécification")]
    public void LectureParLeMoteurAAgents()
    {
        TactiqueLue t = new DonneesDuJeu(Depot.Racine).LireTactique("agents", "base-442", Array.Empty<string>());
        Assert.Equal(Base(Depot.Racine).Reglages.Canonique(), t.Reglages.Canonique());
    }

    // ------------------------------------------------------------------ les tactiques d'essai du lot

    /// <summary>
    /// Les quatre tactiques d'essai de <c>specs/equilibrage/seuils.md</c> passent la lecture stricte.
    /// La preuve qu'elles ne diffèrent de base-442 que par ce qui est voulu, valeur par valeur, est le
    /// programme <c>specs/equilibrage/tactiques_d_essai.py</c> ; ici on en garde le résumé.
    /// </summary>
    [Theory(DisplayName = "Tactiques d'essai du lot : chacune passe la lecture stricte, et ne s'écarte de base-442 que par ses photos sans ballon (large, étroit) ou par la consigne tirs_de_loin")]
    [InlineData("base-442-large", 3)]
    [InlineData("base-442-etroit", 3)]
    [InlineData("base-442-tirs-de-loin-1", 1)]
    [InlineData("base-442-tirs-de-loin-5", 5)]
    public void TactiquesDEssaiDuLot(string nom, long tirsDeLoin)
    {
        var donnees = new DonneesDuJeu(Depot.Racine);
        TactiqueLue t = donnees.LireTactique(nom);
        TactiqueLue reference = Base(Depot.Racine);
        Assert.Equal(nom, t.Nom);
        Assert.Equal(t.Reglages.Canonique(), donnees.LireTactique("agents", nom, Array.Empty<string>()).Reglages.Canonique());
        Assert.Equal(tirsDeLoin, t.Reglages.Chercher("consignes")!.Chercher("dernier_tiers")!.Chercher("tirs_de_loin")!.EnEntier());
        // Même liste R88 que base-442 : aucun réglage non lu n'a été ajouté au passage.
        Assert.Equal(LectureDesTactiques.NonLus(reference, LectureDesTactiques.LusALEtape1), LectureDesTactiques.NonLus(t, LectureDesTactiques.LusALEtape1));

        bool photosChangees = tirsDeLoin == 3;
        Assert.Equal(photosChangees, reference.Reglages.Chercher("photos")!.Canonique() != t.Reglages.Chercher("photos")!.Canonique());
        foreach (string cle in new[] { "roles" }.Concat(LectureDesTactiques.ReglagesNonLusDePremierNiveau))
            Assert.Equal(reference.Reglages.Chercher(cle)!.Canonique(), t.Reglages.Chercher(cle)!.Canonique());
        Assert.Equal(photosChangees, reference.Reglages.Chercher("consignes")!.Canonique() == t.Reglages.Chercher("consignes")!.Canonique());

        // Aucun joueur hors du terrain : la convention M6 ramène v entre -33 et +33 (le bord est à 34 m).
        IReadOnlyList<Valeur> avant = reference.Reglages.Chercher("photos")!.Elements, apres = t.Reglages.Chercher("photos")!.Elements;
        for (int i = 0; i < avant.Count; i++)
        {
            bool sansBallon = avant[i].Chercher("etat")!.EnTexte() == "sans_ballon";
            for (int e = 1; e <= 11; e++)
            {
                IReadOnlyList<Valeur> a = avant[i].Chercher("positions")!.Chercher(e.ToString())!.Elements;
                IReadOnlyList<Valeur> b = apres[i].Chercher("positions")!.Chercher(e.ToString())!.Elements;
                Assert.Equal(a[0].EnReel(), b[0].EnReel());
                Assert.InRange(b[1].EnReel(), -33.0, 33.0);
                // Le gardien et les photos avec ballon ne bougent pas.
                if (!sansBallon || e == 1) Assert.Equal(a[1].EnReel(), b[1].EnReel());
            }
        }
    }

    // ------------------------------------------------------------------ lecture stricte

    [Theory(DisplayName = "Tactique (1.0c) : une tactique mal remplie est refusée avec un message qui nomme le fichier et la clé")]
    [InlineData("\"conduite\": 3", "\"conduite\": 6", 1, "« reglages → roles → 1 → relance → conduite »\nAttendu : un cran de curseur (3 est neutre), nombre entier de 1 à 5. Le fichier contient 6.")]
    [InlineData("\"conduite\": 3, ", "", 4, "Clé manquante dans donnees/tactiques/base-442.json : « reglages → roles → 2 → relance → conduite »")]
    [InlineData("\"tir\": 3", "\"tir\": 3, \"talonnade\": 3", 1, "Clé inconnue dans donnees/tactiques/base-442.json : « reglages → roles → 1 → relance → talonnade »")]
    [InlineData("\"defense\": {", "\"pressing\": {", 3, "Clé manquante dans donnees/tactiques/base-442.json : « reglages → roles → 3 → defense »")]
    [InlineData("\"11\": {", "\"12\": {", 1, "Clé manquante dans donnees/tactiques/base-442.json : « reglages → roles → 11 »")]
    [InlineData("\"type\": \"mixte\"", "\"type\": \"directe\"", 1, "Attendu : l'un de « courte », « mixte », « longue ». Le fichier contient « directe ».")]
    [InlineData("\"largeur\": 3", "\"largeur\": null", 1, "« reglages → consignes → progression → largeur »\nAttendu : un nombre entier")]
    [InlineData("\"tempo\": null, ", "", 1, "Clé manquante dans donnees/tactiques/base-442.json : « reglages → consignes → progression → tempo »")]
    [InlineData("\"liens\": null, ", "", 1, "Clé manquante dans donnees/tactiques/base-442.json : « reglages → liens »")]
    [InlineData("\"liens\": null", "\"liens\": null, \"tiki_taka\": null", 1, "Clé inconnue dans donnees/tactiques/base-442.json : « reglages → tiki_taka »")]
    [InlineData("\"couloir\": 2,", "\"couloir\": 1,", 1, "La photo « sans_ballon », hauteur 1, couloir 1 est écrite deux fois.")]
    [InlineData("\"couloir\": 2,", "\"couloir\": 6,", 1, "Attendu : un couloir de zone, nombre entier de 1 à 5. Le fichier contient 6.")]
    [InlineData("\"etat\": \"sans_ballon\"", "\"etat\": \"au_repos\"", 1, "Attendu : l'un de « sans_ballon », « avec_ballon »")]
    [InlineData("\"2\": [9.25, 4.4]", "\"2\": [109.25, 4.4]", 1, "« reglages → photos[1] → positions → 2 »\nAttendu : u de 0 à 105 et v de -34 à +34, en mètres.")]
    [InlineData("\"2\": [9.25, 4.4]", "\"2\": [9.25]", 1, "« reglages → photos[1] → positions → 2 »\nAttendu : une liste de 2 nombres")]
    [InlineData(", \"11\": [34.25, -19.6] }", " }", 1, "Clé manquante dans donnees/tactiques/base-442.json : « reglages → photos[1] → positions → 11 »")]
    [InlineData("\"nom\": \"base-442\"", "\"nom\": \"base-433\"", 1, "Attendu : « base-442 », comme le nom du fichier.")]
    public void TactiqueMalRemplie(string ancien, string nouveau, int occurrence, string attendu)
    {
        string racine = Abimer(ancien, nouveau, occurrence);
        ErreurDeDonnees e = Assert.Throws<ErreurDeDonnees>(() => Base(racine));
        Assert.Contains(attendu, e.Message);
        Assert.Contains(Fichier, e.Message);
    }

    [Fact(DisplayName = "Tactique (1.0c) : une tactique doit avoir exactement quarante photos")]
    public void QuarantePhotos()
    {
        string racine = Depot.CopieDesDonnees();
        string chemin = Path.Combine(racine, "donnees", "tactiques", "base-442.json");
        string texte = File.ReadAllText(chemin);
        // On retire la première photo (trois lignes, jusqu'à la deuxième).
        int debut = texte.IndexOf("{ \"etat\"", StringComparison.Ordinal);
        int suivante = texte.IndexOf("{ \"etat\"", debut + 1, StringComparison.Ordinal);
        File.WriteAllText(chemin, texte.Substring(0, debut) + texte.Substring(suivante));
        ErreurDeDonnees e = Assert.Throws<ErreurDeDonnees>(() => Base(racine));
        Assert.Contains("Attendu : exactement 40 photos", e.Message);
        Assert.Contains("Le fichier en contient 39.", e.Message);
    }

    [Fact(DisplayName = "Tactique (1.0c) : un nom de tactique avec un dossier est refusé en français")]
    public void NomDeTactiqueRefuse()
    {
        ErreurDeDonnees e = Assert.Throws<ErreurDeDonnees>(() => new DonneesDuJeu(Depot.Racine).LireTactique("../base-442"));
        Assert.Contains("Nom de tactique refusé", e.Message);
    }

    [Fact(DisplayName = "Tactique (1.0c) : un réglage non lu fourni est accepté tel quel, quelle que soit sa forme")]
    public void NonLuFourni()
    {
        string racine = Abimer("\"liens\": null", "\"liens\": [[7, 10], \"court\"]");
        Assert.Equal("court", Base(racine).Reglages.Chercher("liens")!.Elements[1].EnTexte());
    }

    // ------------------------------------------------------------------ R88

    private static readonly string[] HorsDeLaDefense =
        { "agressivite_duel", "decrochage_profondeur", "dribble", "effort_pressing", "entre_les_lignes", "entree_surface", "interieur_largeur", "rigueur_replacement", "serrage_marquage", "soutien" };

    private static readonly string[] HorsDeLAttaque =
        { "agressivite_duel", "centre", "conduite", "decrochage_profondeur", "dribble", "effort_pressing", "entre_les_lignes", "entree_surface", "interieur_largeur", "longueur_passe", "rayon_liberte", "risque_passe", "serrage_marquage", "soutien", "tir" };

    [Fact(DisplayName = "R88 (1.0c) : la liste des réglages non lus de base-442 à l'étape 1, chemins à points triés, sans null")]
    public void R88_ListeDeBase442()
    {
        IReadOnlyList<string> liste = LectureDesTactiques.NonLus(Base(Depot.Racine), LectureDesTactiques.LusALEtape1);
        string[] attendu = new[] { "consignes.bloc.agressivite_tacles", "photos.positions.1", "roles.1" }
            .Concat(HorsDeLaDefense.Select(c => "roles.attaque_placee." + c))
            .Concat(HorsDeLAttaque.Select(c => "roles.defense." + c))
            .Concat(HorsDeLaDefense.Select(c => "roles.relance." + c))
            .ToArray();
        Assert.Equal(attendu, liste);
        Assert.Equal(38, liste.Count);
        Assert.Equal(liste.OrderBy(x => x, StringComparer.Ordinal), liste);
        Assert.Equal(liste.Count, liste.Distinct().Count());
        // Aucun réglage à null : ni les réglages de premier niveau, ni les variantes, ni les consignes vides.
        Assert.DoesNotContain("liens", liste);
        Assert.DoesNotContain("photos.variantes", liste);
        Assert.DoesNotContain("consignes.progression.tempo", liste);
        Assert.DoesNotContain("consignes.transition_offensive", liste);
    }

    [Fact(DisplayName = "R88 (1.0c) : un curseur hors de son rôle figure une seule fois (roles.defense.risque_passe), même porté par dix emplacements")]
    public void R88_CurseurHorsDeSonRoleUneFois()
    {
        // Le moteur lirait tous les curseurs : restent seuls ceux qui sont hors de leur rôle.
        var toutLu = new ReglagesTactiquesLus(LectureDesTactiques.Curseurs, LectureDesTactiques.LusALEtape1.Consignes);
        IReadOnlyList<string> liste = LectureDesTactiques.NonLus(Base(Depot.Racine), toutLu);
        string[] roles = liste.Where(x => x.StartsWith("roles.", StringComparison.Ordinal) && x != "roles.1").ToArray();
        Assert.Equal(1, liste.Count(x => x == "roles.defense.risque_passe"));
        Assert.Equal(4 + 4 + 12, roles.Length);
        Assert.Contains("roles.relance.rigueur_replacement", roles);
        Assert.Contains("roles.defense.rayon_liberte", roles);
        Assert.DoesNotContain("roles.defense.rigueur_replacement", roles);
        Assert.DoesNotContain("roles.relance.risque_passe", roles);
    }

    [Fact(DisplayName = "R88 (1.0c) : l'emplacement 1 (gardien) est déclaré une fois, « roles.1 », et ses curseurs n'ajoutent rien d'autre")]
    public void R88_GardienEnBloc()
    {
        var toutLu = new ReglagesTactiquesLus(LectureDesTactiques.Curseurs, LectureDesTactiques.LusALEtape1.Consignes);
        // Seul le gardien porte un dribble à 5 : rien de plus que « roles.1 » n'apparaît.
        string racine = Abimer("\"dribble\": 3", "\"dribble\": 5", 1);
        Assert.Equal(LectureDesTactiques.NonLus(Base(Depot.Racine), toutLu), LectureDesTactiques.NonLus(Base(racine), toutLu));
        Assert.Contains("roles.1", LectureDesTactiques.NonLus(Base(racine), toutLu));
    }

    [Theory(DisplayName = "R88 (1.0c) : un réglage non lu fourni (non null) entre dans la liste, sous son chemin à points")]
    [InlineData("\"liens\": null", "\"liens\": []", "liens")]
    [InlineData("\"variantes\": null", "\"variantes\": { \"face_au_pressing_haut\": null }", "photos.variantes")]
    [InlineData("\"tempo\": null", "\"tempo\": 4", "consignes.progression.tempo")]
    [InlineData("\"transition_offensive\": null", "\"transition_offensive\": { \"contre_attaque\": 5 }", "consignes.transition_offensive")]
    [InlineData("\"plans_et_scenarios\": null", "\"plans_et_scenarios\": \"plan B\"", "plans_et_scenarios")]
    public void R88_NonLuFourni(string ancien, string nouveau, string chemin)
    {
        IReadOnlyList<string> avant = LectureDesTactiques.NonLus(Base(Depot.Racine), LectureDesTactiques.LusALEtape1);
        Assert.DoesNotContain(chemin, avant);
        IReadOnlyList<string> apres = LectureDesTactiques.NonLus(Base(Abimer(ancien, nouveau)), LectureDesTactiques.LusALEtape1);
        Assert.Equal(avant.Append(chemin).OrderBy(x => x, StringComparer.Ordinal), apres);
    }

    [Fact(DisplayName = "R88 (1.0c) : une consigne que le moteur lit n'entre pas dans la liste ; la même, non lue, y entre")]
    public void R88_ConsigneLueOuNon()
    {
        TactiqueLue t = Base(Depot.Racine);
        Assert.DoesNotContain("consignes.bloc.hauteur", LectureDesTactiques.NonLus(t, LectureDesTactiques.LusALEtape1));
        var sansBloc = new ReglagesTactiquesLus(LectureDesTactiques.LusALEtape1.Curseurs,
            LectureDesTactiques.LusALEtape1.Consignes.Where(c => c != "bloc.hauteur").ToArray());
        Assert.Contains("consignes.bloc.hauteur", LectureDesTactiques.NonLus(t, sansBloc));
    }
}
