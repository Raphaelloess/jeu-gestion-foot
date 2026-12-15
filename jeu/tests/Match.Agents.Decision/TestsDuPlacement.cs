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
/// Tâche 1.3 : le placement sans ballon (spécification, sections D et E). Un test par règle, qui porte
/// son numéro. Les valeurs attendues sont celles de la spécification (« Mise en place détaillée des
/// situations »), jamais des valeurs relevées sur le moteur. Les positions sont lues dans le journal et
/// rendues dans le repère de l'équipe A, en centimètres : u = x + 5250, v = −y.
/// </summary>
public class TestsDuPlacement
{
    private static MoteurAgents Moteur() => new(Moteurs.ReglagesTactiquesNonLus);

    private static List<LigneDuJournal> Jouer(string racine, string situation, long graine = 1)
    {
        var donnees = new DonneesDuJeu(racine);
        EntreeDuMatch entree = CommandeSituation.Entree(donnees, Moteur(), donnees.LireSituation(situation), graine);
        return JournalDuMatch.Jouer(Moteur(), entree).Select(l => l.Ligne).ToList();
    }

    private static Trame[] Trames(string situation, string? racine = null) => Jouer(racine ?? Depot.Racine, situation).OfType<Trame>().ToArray();

    private static string Empreinte(string racine, string situation, long graine = 1) => ((Fin)Jouer(racine, situation, graine)[^1]).Empreinte;

    private static JoueurDeTrame Joueur(Trame t, string equipe, int numero) => (equipe == "A" ? t.JoueursA : t.JoueursB).Single(j => j.Numero == numero);

    /// <summary>La position d'un joueur dans le repère de l'équipe A, en centimètres.</summary>
    private static (long U, long V) UV(Trame t, string equipe, int numero)
    {
        PointCm p = Joueur(t, equipe, numero).Position;
        return (p.X + 5250, -p.Y);
    }

    private static string? Motif(Trame t, string equipe, int numero) =>
        Joueur(t, equipe, numero).ChampsAjoutes.Single(c => c.Nom == "motif").Valeur is { EstNul: false } v ? v.EnTexte() : null;

    private static long[] UDesJoueursDeChamp(Trame t) => Enumerable.Range(2, 10).Select(n => UV(t, "A", n).U).ToArray();

    private static void EgalAUnCentimetre(long attendu, long obtenu, string quoi) =>
        Assert.True(Math.Abs(attendu - obtenu) <= 1, $"{quoi} : attendu {attendu} cm (à 1 cm près, l'arrondi du journal), obtenu {obtenu} cm.");

    // Les outils des tests de fonctions : la tactique de base et les réglages du fichier.
    private static TactiqueDeLEquipe Base442(string? racine = null, string nom = "base-442") =>
        new(new DonneesDuJeu(racine ?? Depot.Racine).LireTactique(nom).Reglages);

    private static LecteurDeReglages Lecteur()
    {
        ReglagesLus lus = new DonneesDuJeu(Depot.Racine).LireReglages("agents", NomsDesReglages.Tous);
        return new LecteurDeReglages(new ReglagesDuMoteur(lus.Valeurs.Select(v => new KeyValuePair<string, double>(v.Nom, v.Valeur))));
    }

    private static ReglagesDuPlacement Reglages() => new(Lecteur());

    private static DecisionDesJoueurs Decision() => new(Lecteur(), 105.0, 68.0,
        new[]
        {
            new EquipeDeDecision("A", new DonneesDuJeu(Depot.Racine).LireTactique("base-442").Reglages),
            new EquipeDeDecision("B", new DonneesDuJeu(Depot.Racine).LireTactique("base-442").Reglages),
        }, Array.Empty<PosteImpose>());

    private static void Proche(double attendu, double obtenu, double tolerance = 1e-9) =>
        Assert.True(Math.Abs(attendu - obtenu) <= tolerance, $"Attendu {attendu}, obtenu {obtenu}.");

    // ------------------------------------------------------------------ D. Possession et phases

    [Fact(DisplayName = "R17 : l'équipe en possession lit la photo « avec ballon », l'autre la photo « sans ballon » ; changer la possession imposée déplace le bloc")]
    public void R17_PossessionEtPhoto()
    {
        // S04 : B (absente) a la possession, A7 est sur la photo « sans ballon » de la zone (2, 3) : (37 ; 7).
        Assert.Equal((3700L, 700L), UV(Trames("s04")[0], "A", 7));
        // La même situation, possession à A : photo « avec ballon » de la même zone, (45 ; 8).
        string racine = Depot.CopieDesDonnees();
        Depot.Remplacer(racine, "donnees/situations/s04.json", "\"possession\": \"B\"", "\"possession\": \"A\"");
        Assert.Equal((4500L, 800L), UV(Trames("s04", racine)[0], "A", 7));
    }

    [Fact(DisplayName = "R18 : au début d'une possession, relance à moins de 35 m de son but, attaque placée à 35 m ou plus ; ensuite la marge : attaque placée à 37 m ou plus, retour en relance à moins de 33 m")]
    public void R18_BornesDeLaPhase()
    {
        DecisionDesJoueurs d = Decision();
        Assert.Equal("relance", d.PhaseAuDebut(34.99));
        Assert.Equal("attaque_placee", d.PhaseAuDebut(35.0));
        Assert.Equal("relance", d.PhaseSuivante("relance", 36.99));
        Assert.Equal("attaque_placee", d.PhaseSuivante("relance", 37.0));
        Assert.Equal("attaque_placee", d.PhaseSuivante("attaque_placee", 33.0));
        Assert.Equal("relance", d.PhaseSuivante("attaque_placee", 32.99));
    }

    [Fact(DisplayName = "R18 : une ligne « phase » au premier pas (équipe en possession, lieu du ballon), puis une autre quand le ballon franchit 37 m ; aucune autre")]
    public void R18_EvenementsDePhase()
    {
        // S04 avec la possession à A et un ballon qui va de u = 30 à u = 40 en 100 pas : 37 m au pas 120.
        string racine = Depot.CopieDesDonnees();
        Depot.Remplacer(racine, "donnees/situations/s04.json", "\"possession\": \"B\"", "\"possession\": \"A\"");
        Depot.Remplacer(racine, "donnees/situations/s04.json", "\"position\": [39.375, 0], \"hauteur\"", "\"position\": [30, 0], \"hauteur\"");
        Depot.Remplacer(racine, "donnees/situations/s04.json", "\"depart\": [39.375, 0], \"arrivee\": [65.625, 0]", "\"depart\": [30, 0], \"arrivee\": [40, 0]");
        Depot.Remplacer(racine, "donnees/situations/s04.json", "\"depart\": [65.625, 0], \"arrivee\": [65.625, 13.6]", "\"depart\": [40, 0], \"arrivee\": [40, 13.6]");
        Evenement[] phases = FermetureDeSituation.EvenementsAvant(Jouer(racine, "s04"));
        Assert.All(phases, e => Assert.Equal("phase", e.Genre));
        Assert.Equal(new[] { (1L, "relance"), (120L, "attaque_placee") }, phases.Select(e => (e.Pas, e.Issue!)));
        Assert.All(phases, e => { Assert.Equal("A", e.Equipe); Assert.Null(e.Joueur); });
        Assert.Equal(new PointCm(-2250, 0), phases[0].Position);
        Assert.Equal(new PointCm(-1550, 0), phases[1].Position);
    }

    [Fact(DisplayName = "R19 : le curseur rayon_liberte est lu dans le rôle de la phase ; au cran 5 dans le seul rôle « relance », A10 ne se démarque pas en attaque placée (S09)")]
    public void R19_RoleDeLaPhase()
    {
        string racine = Depot.CopieDesDonnees();
        string tactique = File.ReadAllText(Path.Combine(racine, "donnees", "tactiques", "base-442-rayon-1-le-10-a-5.json"));
        string[] lignes = tactique.Split('\n');
        int dix = Array.FindIndex(lignes, l => l.TrimEnd() == "      \"10\": {");
        Assert.Contains("\"relance\": { \"rayon_liberte\": 1", lignes[dix + 1]);
        Assert.Contains("\"attaque_placee\": { \"rayon_liberte\": 5", lignes[dix + 2]);
        lignes[dix + 1] = lignes[dix + 1].Replace("\"rayon_liberte\": 1", "\"rayon_liberte\": 5");
        lignes[dix + 2] = lignes[dix + 2].Replace("\"rayon_liberte\": 5", "\"rayon_liberte\": 1");
        File.WriteAllText(Path.Combine(racine, "donnees", "tactiques", "base-442-rayon-1-le-10-a-5.json"), string.Join("\n", lignes));
        Assert.All(Trames("s09-rayon-5", racine), t => Assert.Equal((6500L, 0L), UV(t, "A", 10)));
    }

    // ------------------------------------------------------------------ E. Placement

    [Fact(DisplayName = "R20 : vingt zones ; centre de la zone (h, c) : u = 13,125 + 26,25 × (h − 1), v = −27,2 + 13,6 × (c − 1) ; l'en-tête porte leurs limites et la limite de relance")]
    public void R20_Zones()
    {
        Proche(13.125, Placement.CentreDeHauteur(1, 105.0));
        Proche(39.375, Placement.CentreDeHauteur(2, 105.0));
        Proche(91.875, Placement.CentreDeHauteur(4, 105.0));
        Proche(-27.2, Placement.CentreDeCouloir(1, 68.0));
        Proche(0.0, Placement.CentreDeCouloir(3, 68.0));
        Proche(27.2, Placement.CentreDeCouloir(5, 68.0));

        Entete e = Jouer(Depot.Racine, "s04").OfType<Entete>().Single();
        Assert.Equal(new long[] { -5250, -2625, 0, 2625, 5250 }, e.Facultatifs.Zones!.LimitesXCm);
        Assert.Equal(new long[] { -3400, -2040, -680, 680, 2040, 3400 }, e.Facultatifs.Zones.LimitesYCm);
        Assert.Equal(3500, e.Facultatifs.Zones.LimiteRelanceCm);
        // Sur un terrain réduit (S01), les zones des photos n'existent pas : le champ est absent.
        Assert.Null(Jouer(Depot.Racine, "s01").OfType<Entete>().Single().Facultatifs.Zones);
    }

    [Fact(DisplayName = "R21 : au centre d'une zone, la position est celle de la photo ; entre deux centres, elle est interpolée ; hors des centres extrêmes, elle ne bouge plus")]
    public void R21_Interpolation()
    {
        TactiqueDeLEquipe t = Base442();
        (double u, double v) = Placement.PositionDePhoto(t, false, 7, 39.375, 0.0, 105.0, 68.0);
        Proche(37.0, u); Proche(7.0, v);
        (u, v) = Placement.PositionDePhoto(t, false, 7, 65.625, 13.6, 105.0, 68.0);
        Proche(52.75, u); Proche(13.8, v);
        // Ballon au centre du terrain : à mi-chemin des zones (2, 3) et (3, 3) : 37 + 0,6 × 13,125 = 44,875.
        (u, v) = Placement.PositionDePhoto(t, false, 7, 52.5, 0.0, 105.0, 68.0);
        Proche(44.875, u); Proche(7.0, v);
        // Avec ballon, emplacement 10 : 65 + 0,7 × 13,125 = 74,1875.
        Proche(74.1875, Placement.PositionDePhoto(t, true, 10, 52.5, 0.0, 105.0, 68.0).U);
        // Derrière le centre de la première hauteur et au-delà du dernier couloir : la photo de la zone (1, 5).
        Assert.Equal(t.Photo(false, 1, 5, 7), Placement.PositionDePhoto(t, false, 7, 2.0, 33.0, 105.0, 68.0));
        Assert.Equal(-1.0, Placement.PartieEntiere(-0.5));
        Assert.Equal(2.0, Placement.PartieEntiere(2.0));
    }

    [Fact(DisplayName = "R21, S04 : le ballon glisse d'un centre de zone au suivant ; A7 est en (37 ; 7), puis en (52,75 ; 7), puis en (52,75 ; 13,8), et glisse en ligne droite de l'un à l'autre")]
    public void R21_S04()
    {
        Trame[] t = Trames("s04");
        Assert.Equal(351, t.Length);
        Assert.Equal((3700L, 700L), UV(t[0], "A", 7));
        Assert.Equal((3700L, 700L), UV(t[50], "A", 7));
        Assert.Equal((5275L, 700L), UV(t[200], "A", 7));
        Assert.Equal((5275L, 1380L), UV(t[350], "A", 7));
        // En ligne droite : pendant le premier glissement v ne change pas, pendant le second u ne change pas ; jamais de recul.
        for (int p = 1; p <= 200; p++)
        {
            Assert.Equal(700L, UV(t[p], "A", 7).V);
            Assert.True(UV(t[p], "A", 7).U >= UV(t[p - 1], "A", 7).U);
        }
        for (int p = 201; p <= 350; p++)
        {
            Assert.Equal(5275L, UV(t[p], "A", 7).U);
            Assert.True(UV(t[p], "A", 7).V >= UV(t[p - 1], "A", 7).V);
        }
        // Tout le bloc glisse : les dix joueurs de champ ont avancé de 0,6 × 26,25 = 15,75 m.
        foreach (int n in Enumerable.Range(2, 10))
            Assert.Equal(1575L, UV(t[200], "A", n).U - UV(t[0], "A", n).U);
        // Le ballon est déplacé par la situation, pas par la physique : il est au centre de la zone (3, 3) au pas 150.
        Assert.Equal(new PointCm(1313, 0), t[150].Ballon.Position);
        Assert.Equal("placement", Motif(t[100], "A", 7));
    }

    [Fact(DisplayName = "R22, R90 : avec base-442, ligne défensive = 2, 3, 4, 5, meneur = le 2, ligne du milieu = 6, 7, 8, 9 ; S36 les écrit dans l'en-tête")]
    public void R22_R90_Lignes()
    {
        (IReadOnlyList<int> defensive, IReadOnlyList<int> milieu) = Placement.Lignes(Base442(), 4.0);
        Assert.Equal(new[] { 2, 3, 4, 5 }, defensive);
        Assert.Equal(new[] { 6, 7, 8, 9 }, milieu);
        // Sans tolérance, seuls les deux centraux (u = 22) sont les plus bas.
        Assert.Equal(new[] { 3, 4 }, Placement.Lignes(Base442(), 0.0).Defensive);

        Entete e = Jouer(Depot.Racine, "s36").OfType<Entete>().Single();
        Assert.Equal(new[] { 2, 3, 4, 5 }, e.EquipeA.Facultatifs.LigneDefensive);
        Assert.Equal(2, e.EquipeA.Facultatifs.MeneurLigne);
        Assert.Equal(new[] { 6, 7, 8, 9 }, e.EquipeA.Facultatifs.LigneDuMilieu);
        // B n'a que son numéro 7 sur le terrain : pas de ligne défensive, donc pas de meneur (champs absents, jamais vides).
        Assert.Null(e.EquipeB.Facultatifs.LigneDefensive);
        Assert.Null(e.EquipeB.Facultatifs.MeneurLigne);
    }

    [Fact(DisplayName = "R22 : le meneur est le membre de la ligne au plus haut « placement_defensif » ; à égalité, le plus petit numéro")]
    public void R22_Meneur()
    {
        string racine = Depot.CopieDesDonnees();
        Depot.Remplacer(racine, "donnees/situations/s36.json",
            "{ \"equipe\": \"A\", \"numero\": 4, \"statut\": \"libre\", \"position\": null, \"poste\": null, \"vitesse\": [0, 0],\n      \"cible\": null, \"allure\": null, \"geste\": null, \"attributs\": {} }",
            "{ \"equipe\": \"A\", \"numero\": 4, \"statut\": \"libre\", \"position\": null, \"poste\": null, \"vitesse\": [0, 0],\n      \"cible\": null, \"allure\": null, \"geste\": null, \"attributs\": { \"placement_defensif\": 90 } }");
        Assert.Equal(4, Jouer(racine, "s36").OfType<Entete>().Single().EquipeA.Facultatifs.MeneurLigne);
    }

    [Fact(DisplayName = "R23, S05 : bloc.hauteur au cran 1 puis au cran 5, tout le bloc est décalé de 20 m ; sans consigne, les quatre défenseurs à 32,88 (alignés sur le meneur, R77, tâche 2.2b ; avant : centraux à 29,88), milieux à 44,88, attaquants à 57,88")]
    public void R23_S05_Hauteur()
    {
        long[] neutre = UDesJoueursDeChamp(Trames("s36")[^1]);
        long[] attendu = { 3288, 3288, 3288, 3288, 4488, 4488, 4488, 4488, 5788, 5788 };
        long[] bas = UDesJoueursDeChamp(Trames("s05-hauteur-1")[^1]), haut = UDesJoueursDeChamp(Trames("s05-hauteur-5")[^1]);
        for (int i = 0; i < 10; i++)
        {
            EgalAUnCentimetre(attendu[i], neutre[i], $"cran 3, numéro {i + 2}");
            EgalAUnCentimetre(attendu[i] - 1000, bas[i], $"cran 1, numéro {i + 2}");
            EgalAUnCentimetre(attendu[i] + 1000, haut[i], $"cran 5, numéro {i + 2}");
            // 20 m à 1 cm près : le journal arrondit chaque position au centimètre (39,875 et 19,875 tombent sur un demi-centimètre).
            EgalAUnCentimetre(2000, haut[i] - bas[i], $"écart entre les deux variantes, numéro {i + 2}");
        }
    }

    [Fact(DisplayName = "R23, S05 : bloc.hauteur_ligne au cran 1 puis au cran 5, les quatre défenseurs seuls sont décalés de 12 m ; les six autres ne bougent pas")]
    public void R23_S05_Ligne()
    {
        long[] neutre = UDesJoueursDeChamp(Trames("s36")[^1]);
        long[] bas = UDesJoueursDeChamp(Trames("s05-ligne-1")[^1]), haut = UDesJoueursDeChamp(Trames("s05-ligne-5")[^1]);
        for (int i = 0; i < 4; i++)
        {
            Assert.Equal(1200L, haut[i] - bas[i]);
            Assert.Equal(600L, haut[i] - neutre[i]);
        }
        for (int i = 4; i < 10; i++)
        {
            Assert.Equal(neutre[i], bas[i]);
            Assert.Equal(neutre[i], haut[i]);
        }
    }

    [Fact(DisplayName = "R24, S06 : distance entre le joueur de champ le plus haut et le plus bas : 25 m au cran 3, 32,5 m au cran 1, 17,5 m au cran 5 (la ligne alignée sur le meneur, R77, tâche 2.2b ; avant : 28 m, 36,4 m, 19,6 m)")]
    public void R24_S06_Compacite()
    {
        long Longueur(string situation) { long[] u = UDesJoueursDeChamp(Trames(situation)[^1]); return u.Max() - u.Min(); }
        EgalAUnCentimetre(2500, Longueur("s36"), "cran 3");
        EgalAUnCentimetre(3250, Longueur("s06-compacite-1"), "cran 1");
        EgalAUnCentimetre(1750, Longueur("s06-compacite-5"), "cran 5");

        // La règle, à la main : la moyenne ne bouge pas, les écarts à la moyenne sont multipliés par 1,3.
        var u = new double[12];
        for (int k = 2; k <= 11; k++) u[k] = 10.0 * k;
        Placement.Compacter(u, Base442(nom: "base-442-compacite-1"), Reglages());
        Proche(65.0 + (20.0 - 65.0) * 1.3, u[2]);
        Proche(65.0 + (110.0 - 65.0) * 1.3, u[11]);
    }

    [Fact(DisplayName = "R25, S07 : écart entre les deux joueurs les plus excentrés : 44,8 m au cran 1, 67,2 m au cran 5 ; la largeur ne joue pas en relance")]
    public void R25_S07_Largeur()
    {
        long Ecart(Trame t) { long[] v = Enumerable.Range(2, 10).Select(n => UV(t, "A", n).V).ToArray(); return v.Max() - v.Min(); }
        Assert.Equal(4480L, Ecart(Trames("s07-largeur-1")[^1]));
        Assert.Equal(6720L, Ecart(Trames("s07-largeur-5")[^1]));

        // En relance (porteur à u = 20), la consigne n'est pas lue : les deux variantes donnent les mêmes positions.
        string racine = Depot.CopieDesDonnees();
        foreach (string s in new[] { "s07-largeur-1", "s07-largeur-5" })
            Depot.Remplacer(racine, $"donnees/situations/{s}.json", "\"statut\": \"fige\", \"position\": [52.5, 0]", "\"statut\": \"fige\", \"position\": [20, 0]");
        Evenement phase = FermetureDeSituation.EvenementsAvant(Jouer(racine, "s07-largeur-1")).Single();
        Assert.Equal("relance", phase.Issue);
        Assert.Equal(Ecart(Trames("s07-largeur-1", racine)[^1]), Ecart(Trames("s07-largeur-5", racine)[^1]));
    }

    [Fact(DisplayName = "R26 : L est le plus grand du u du ballon, du u de l'avant-dernier adversaire et de la ligne médiane ; avec moins de deux adversaires, aucune limite")]
    public void R26_Limite()
    {
        Proche(80.0, Placement.LimiteDuHorsJeu(52.5, new[] { 103.0, 80.0, 80.0, 60.0 }, 105.0));
        Proche(70.0, Placement.LimiteDuHorsJeu(70.0, new[] { 103.0, 60.0 }, 105.0));
        Proche(52.5, Placement.LimiteDuHorsJeu(40.0, new[] { 103.0, 45.0 }, 105.0));
        Proche(105.0, Placement.LimiteDuHorsJeu(40.0, new[] { 57.5 }, 105.0));
    }

    [Fact(DisplayName = "R26, S08 : la ligne de B monte de u = 80 à u = 60 ; A10 et A11 reculent avant qu'elle ne les atteigne et visent le u de la ligne − 1,0 (placement.marge_hors_jeu, réglage validé le 2026-12-10) : à la fin, 59,0 ; ils ne sont jamais au-delà de la ligne ; motif « placement »")]
    public void R26_S08()
    {
        Trame[] t = Trames("s08");
        // Tant que la ligne est plus haute que leur position de photo, ils y restent.
        Assert.Equal(UV(t[0], "A", 10), UV(t[20], "A", 10));
        Assert.Equal((5900L, 800L), UV(t[150], "A", 10));
        Assert.Equal((5900L, -800L), UV(t[150], "A", 11));
        // Avec l'ancienne écriture et la marge de 0,5, A10 dépassait la ligne de 0,30 m pendant sept pas : plus jamais.
        Assert.All(t, x => Assert.True(UV(x, "A", 10).U <= UV(x, "B", 3).U && UV(x, "A", 11).U <= UV(x, "B", 3).U));
        Assert.Equal((6000L, 600L), UV(t[150], "B", 3));
        Assert.Equal("impose", Motif(t[50], "B", 3));
        Assert.Equal("placement", Motif(t[50], "A", 10));
        // Une fois la ligne arrêtée et rejointe, ils sont 1 m devant elle, pas plus haut.
        for (int p = 120; p <= 150; p++)
            Assert.Equal(-100L, UV(t[p], "A", 10).U - UV(t[p], "B", 3).U);
    }

    [Fact(DisplayName = "R27 : les candidats de S09 et leur ouverture, à la main : P0 0 ; candidat 1 en (70,66 ; 5,66) : 1,98 ; candidat 2 en (65 ; 8) : 3 (plafonné) ; candidat 4 en (57 ; 0) : 0,5")]
    public void R27_Candidats()
    {
        var b4 = new[] { (57.5, 0.0) };
        Proche(0.0, Placement.Ouverture(65.0, 0.0, 50.0, 0.0, b4, 3.0));
        Proche(1.98, Placement.Ouverture(65.0 + 8.0 * 0.7071067811865476, 8.0 * 0.7071067811865476, 50.0, 0.0, b4, 3.0), 0.005);
        Proche(3.0, Placement.Ouverture(65.0, 8.0, 50.0, 0.0, b4, 3.0));
        Proche(0.5, Placement.Ouverture(57.0, 0.0, 50.0, 0.0, b4, 3.0));
        Proche(7.5 * 8.0 / 17.0, Placement.DistanceAuSegment(57.5, 0.0, 50.0, 0.0, 65.0, 8.0));

        ReglagesDuPlacement r = Reglages();
        (double u, double v, bool demarque) = Placement.SeDemarquer(65.0, 0.0, 5, 50.0, 0.0, 105.0, b4, 105.0, 68.0, r);
        Assert.True(demarque);
        Proche(65.0, u, 1e-9); Proche(8.0, v, 1e-9);
        // Cran 1 : rayon nul, il reste. Sans adversaire : aucune ouverture à gagner, il reste.
        Assert.Equal((65.0, 0.0, false), Placement.SeDemarquer(65.0, 0.0, 1, 50.0, 0.0, 105.0, b4, 105.0, 68.0, r));
        Assert.False(Placement.SeDemarquer(65.0, 0.0, 5, 50.0, 0.0, 105.0, Array.Empty<(double, double)>(), 105.0, 68.0, r).Demarque);
        // Un candidat au-delà de la limite du hors-jeu est écarté : limite à 65, les candidats 0, 1 et 7 tombent ; le 2 reste le premier.
        Assert.Equal((65.0, 8.0), ((Func<(double, double)>)(() => { var c = Placement.SeDemarquer(65.0, 0.0, 5, 50.0, 0.0, 65.0, b4, 105.0, 68.0, r); return (Math.Round(c.U, 9), Math.Round(c.V, 9)); }))());
    }

    [Fact(DisplayName = "R27, S09 : au cran 1, A10 ne bouge pas ; au cran 5, il s'écarte de 8 m sur sa droite, de (65 ; 0) à (65 ; 8), motif « demarquage », et s'y arrête")]
    public void R27_S09()
    {
        Trame[] un = Trames("s09-rayon-1");
        Assert.All(un, t => Assert.Equal((6500L, 0L), UV(t, "A", 10)));
        Assert.Equal("placement", Motif(un[10], "A", 10));

        Trame[] cinq = Trames("s09-rayon-5");
        Assert.Equal((6500L, 0L), UV(cinq[0], "A", 10));
        Assert.Equal((6500L, 800L), UV(cinq[^1], "A", 10));
        Assert.Equal("demarquage", Motif(cinq[10], "A", 10));
        // Tout droit vers sa droite (v croissant), sans dépasser 8 m, puis immobile.
        for (int p = 1; p < cinq.Length; p++)
        {
            Assert.Equal(6500L, UV(cinq[p], "A", 10).U);
            Assert.InRange(UV(cinq[p], "A", 10).V, UV(cinq[p - 1], "A", 10).V, 800L);
        }
    }

    [Fact(DisplayName = "R28 : allure 0,7 en possession ; sans ballon 0,4 au cran 1, 0,7 au cran 3, 1 au cran 5 ; toujours 1 à plus de 15 m de la cible")]
    public void R28_Allure()
    {
        ReglagesDuPlacement r = Reglages();
        Proche(0.7, Placement.Allure(null, 5.0, r));
        Proche(0.4, Placement.Allure(1, 5.0, r));
        Proche(0.55, Placement.Allure(2, 5.0, r));
        Proche(0.7, Placement.Allure(3, 5.0, r));
        Proche(1.0, Placement.Allure(5, 5.0, r));
        Proche(0.4, Placement.Allure(1, 15.0, r));
        Proche(1.0, Placement.Allure(1, 15.01, r));
        Proche(1.0, Placement.Allure(null, 20.0, r));
    }

    [Theory(DisplayName = "R28, S10 : A6, à 12 m de sa position, y revient à l'allure 0,4 au cran 1 (posé au pas 47) et à l'allure 1 au cran 5 (posé au pas 30), sans la dépasser")]
    [InlineData("s10-rigueur-1", 47, 280)]
    [InlineData("s10-rigueur-5", 30, 700)]
    public void R28_S10(string situation, int pasDeLaPose, long vitesseMaxEnCmParSeconde)
    {
        Trame[] t = Trames(situation);
        Assert.Equal((4000L, 1200L), UV(t[0], "A", 6));
        int pose = Array.FindIndex(t, x => UV(x, "A", 6) == (4000L, 0L));
        Assert.Equal(pasDeLaPose, pose);
        long plusVite = 0;
        for (int p = 1; p < t.Length; p++)
        {
            (long u, long v) = UV(t[p], "A", 6);
            Assert.Equal(4000L, u);
            // Jamais de dépassement, jamais de retour en arrière ; posé, il n'en bouge plus.
            Assert.InRange(v, 0L, UV(t[p - 1], "A", 6).V);
            if (p > pose) Assert.Equal(0L, v);
            plusVite = Math.Max(plusVite, (UV(t[p - 1], "A", 6).V - v) * 10);
        }
        Assert.Equal(vitesseMaxEnCmParSeconde, plusVite);
        Assert.Equal("placement", Motif(t[5], "A", 6));
    }

    [Fact(DisplayName = "R28, S10 : les vitesses de la spécification, pas par pas : au cran 1, 2,8 m/s au pas 7, puis 2,496, 1,896, 1,296 et 0,696 aux pas 44 à 47 ; au cran 5, 7 m/s au pas 18, 6,636 au pas 20")]
    public void R28_S10_Vitesses()
    {
        // Les trames sont au centimètre : une vitesse lue sur deux trames est juste à 0,1 m/s près (1 cm sur 0,1 s).
        double Vitesse(Trame[] t, int pas) => (UV(t[pas - 1], "A", 6).V - UV(t[pas], "A", 6).V) / 10.0;
        Trame[] un = Trames("s10-rigueur-1");
        Proche(2.8, Vitesse(un, 7), 0.1); Proche(2.8, Vitesse(un, 43), 0.1);
        Proche(2.496, Vitesse(un, 44), 0.1); Proche(1.896, Vitesse(un, 45), 0.1); Proche(1.296, Vitesse(un, 46), 0.1); Proche(0.696, Vitesse(un, 47), 0.1);
        // Recalculé en pas de 0,1 s (R8) : 2,361 m/s au pas 5, 2,794 au pas 6, 2,8 au pas 7. Le pas 6 ne se distingue pas du pas 7 au centimètre.
        Proche(2.361, Vitesse(un, 5), 0.1);
        Trame[] cinq = Trames("s10-rigueur-5");
        Assert.True(Vitesse(cinq, 17) < 6.95, "7 m/s ne sont atteints qu'au pas 18.");
        Proche(7.0, Vitesse(cinq, 18), 0.1); Proche(7.0, Vitesse(cinq, 19), 0.1); Proche(6.636, Vitesse(cinq, 20), 0.1);
    }

    [Fact(DisplayName = "R29 : une cible est ramenée dans le terrain ; un joueur que seules R23 à R26 ont déplacé garde le motif « placement »")]
    public void R29_DansLeTerrain()
    {
        // S05 au cran 5 avec un décalage de hauteur de 80 m : les attaquants viseraient u = 137,9 ; ils s'arrêtent sur la ligne de but adverse.
        string racine = Depot.CopieDesDonnees();
        string chemin = Path.Combine(racine, "donnees", "reglages", "agents.json");
        string texte = File.ReadAllText(chemin);
        string ancien = "\"bloc.decalage_hauteur\": {\n      \"valeur\": 10,";
        Assert.Contains(ancien, texte);
        File.WriteAllText(chemin, texte.Replace(ancien, "\"bloc.decalage_hauteur\": {\n      \"valeur\": 80,"));
        Trame derniere = Trames("s05-hauteur-5", racine)[^1];
        Assert.Equal(10500L, UV(derniere, "A", 10).U);
        Assert.Equal("placement", Motif(derniere, "A", 10));
    }

    [Fact(DisplayName = "R30 : le placement ne tire aucun hasard : deux graines donnent la même empreinte, et la même situation jouée deux fois aussi")]
    public void R30_AucunHasard()
    {
        foreach (string s in new[] { "s04", "s08", "s09-rayon-5", "s10-rigueur-1" })
        {
            string e = Empreinte(Depot.Racine, s, 1);
            Assert.Equal(e, Empreinte(Depot.Racine, s, 1));
            Assert.Equal(e, Empreinte(Depot.Racine, s, 2));
        }
    }

    // ------------------------------------------------------------------ K. Contrat

    [Fact(DisplayName = "R88 : bloc.hauteur a quitté reglages_tactiques_non_lus, avec les trois autres consignes et les deux curseurs du placement ; depuis la tâche 1.4c1, relance.type, tirs_de_loin et les cinq curseurs du porteur aussi (rôles relance et attaque_placee) ; depuis la tâche 2.2a2, effort_pressing du rôle défense ; depuis la tâche 2.2b, serrage_marquage du rôle défense (roles.defense.serrage_marquage) ; depuis la tâche 2.3c, agressivite_duel du rôle défense, bloc.agressivite_tacles et dribble des rôles relance et attaque_placee ; ce qui reste de l'étape 2 y reste")]
    public void R88_NonLus()
    {
        IReadOnlyList<string> nonLus = Jouer(Depot.Racine, "s36").OfType<Entete>().Single().ReglagesTactiquesNonLus;
        foreach (string lu in new[] { "consignes.bloc.hauteur", "consignes.bloc.hauteur_ligne", "consignes.bloc.compacite", "consignes.progression.largeur",
                     "roles.relance.rayon_liberte", "roles.attaque_placee.rayon_liberte", "roles.defense.rigueur_replacement",
                     "consignes.relance.type", "consignes.dernier_tiers.tirs_de_loin",
                     "roles.relance.risque_passe", "roles.relance.longueur_passe", "roles.relance.tir", "roles.relance.centre", "roles.relance.conduite",
                     "roles.attaque_placee.risque_passe", "roles.attaque_placee.longueur_passe", "roles.attaque_placee.tir", "roles.attaque_placee.centre", "roles.attaque_placee.conduite",
                     "roles.defense.effort_pressing", "roles.defense.serrage_marquage",
                     "roles.defense.agressivite_duel", "consignes.bloc.agressivite_tacles", "roles.attaque_placee.dribble", "roles.relance.dribble" })
            Assert.DoesNotContain(lu, nonLus);
        foreach (string nonLu in new[] { "photos.positions.1", "roles.1", "roles.defense.rayon_liberte", "roles.relance.rigueur_replacement", "roles.attaque_placee.rigueur_replacement",
                     "roles.attaque_placee.effort_pressing", "roles.attaque_placee.serrage_marquage", "roles.relance.serrage_marquage", "roles.relance.agressivite_duel", "roles.attaque_placee.agressivite_duel", "roles.defense.risque_passe", "roles.defense.conduite", "roles.defense.dribble", "roles.defense.soutien" })
            Assert.Contains(nonLu, nonLus);
        Assert.Equal(nonLus.OrderBy(n => n, StringComparer.Ordinal), nonLus);
    }

    [Fact(DisplayName = "R88 : changer un réglage lu (bloc.hauteur ; depuis la tâche 2.2a2, effort_pressing) change l'empreinte de S36 ; changer un réglage non lu (soutien ; agressivite_duel jusqu'à la tâche 2.3c ; serrage_marquage jusqu'à la tâche 2.2b ; position du gardien dans une photo) ne la change pas")]
    public void R88_LuEtNonLu()
    {
        string avant = Empreinte(Depot.Racine, "s36");
        string racine = Depot.CopieDesDonnees();
        string tactique = "donnees/tactiques/base-442-pressing-1.json";
        Depot.Remplacer(racine, tactique, "\"1\": [5.0, 0.0]", "\"1\": [9.0, 3.0]");
        string texte = File.ReadAllText(Path.Combine(racine, tactique));
        File.WriteAllText(Path.Combine(racine, tactique), texte.Replace("\"soutien\": 3", "\"soutien\": 5"));
        Assert.Equal(avant, Empreinte(racine, "s36"));
        // effort_pressing au cran 4 : rayon de sortie de 10 m, les attaquants de A (à 8,06 m de B7) sortent sur lui (R75).
        string lu = File.ReadAllText(Path.Combine(racine, tactique));
        File.WriteAllText(Path.Combine(racine, tactique), lu.Replace("\"effort_pressing\": 1", "\"effort_pressing\": 4"));
        string pressing4 = Empreinte(racine, "s36");
        Assert.NotEqual(avant, pressing4);
        Depot.Remplacer(racine, tactique, "\"bloc\": { \"hauteur\": 3,", "\"bloc\": { \"hauteur\": 4,");
        Assert.NotEqual(pressing4, Empreinte(racine, "s36"));
    }

    // ------------------------------------------------------------------ ce que la situation impose

    [Fact(DisplayName = "Situation : une cible imposée garde la priorité sur la Décision (motif « impose ») ; un joueur « posté en P » sans position écrite est en P au pas 0")]
    public void CibleImposeeEtPoste()
    {
        string racine = Depot.CopieDesDonnees();
        Depot.Remplacer(racine, "donnees/situations/s10-rigueur-1.json",
            "\"position\": [40, 12], \"poste\": [40, 0], \"vitesse\": [0, 0],\n      \"cible\": null, \"allure\": null,",
            "\"position\": null, \"poste\": [40, 0], \"vitesse\": [0, 0],\n      \"cible\": [45, 0], \"allure\": 1,");
        Trame[] t = Trames("s10-rigueur-1", racine);
        Assert.Equal((4000L, 0L), UV(t[0], "A", 6));
        Assert.Equal((4500L, 0L), UV(t[^1], "A", 6));
        Assert.Equal("impose", Motif(t[5], "A", 6));
    }

    [Fact(DisplayName = "R68, S04 : le gardien provisoire A1, écrit en (5 ; 0), vient à 2 m du centre de son but sur le segment qui va de ce centre au ballon (ballon dans l'axe : en (2 ; 0), atteint avant le pas 20), au plus à 5 m/s (allure 1) ; puis il suit le ballon en restant à 2 m du centre du but ; motif « gardien »")]
    public void R68_S04_GardienDevantSonBut()
    {
        Trame[] t = Trames("s04");
        Assert.Equal((500L, 0L), UV(t[0], "A", 1));
        Assert.Equal((200L, 0L), UV(t[20], "A", 1));
        Assert.Equal("gardien", Motif(t[100], "A", 1));
        for (int p = 1; p < t.Length; p++)
        {
            (long u, long v) = UV(t[p], "A", 1);
            (long u0, long v0) = UV(t[p - 1], "A", 1);
            // gardien_provisoire.vitesse 5 m/s × gardien_provisoire.allure 1 : au plus 50 cm par pas.
            Assert.True(Math.Sqrt((u - u0) * (u - u0) + (v - v0) * (v - v0)) <= 50.5, $"pas {p}");
            // Une fois en place, il reste à 2 m du centre de son but (à 2 cm près : il suit un ballon qui bouge).
            if (p >= 20) Assert.InRange(Math.Sqrt((double)(u * u + v * v)), 198.0, 202.0);
        }
        // À la fin, il est sur le segment centre du but → ballon : même direction, à un degré près.
        (long gu, long gv) = UV(t[^1], "A", 1);
        long bu = t[^1].Ballon.Position.X + 5250, bv = -t[^1].Ballon.Position.Y;
        double sinus = (gu * bv - gv * bu) / (Math.Sqrt((double)(gu * gu + gv * gv)) * Math.Sqrt((double)(bu * bu + bv * bv)));
        Assert.InRange(sinus, -0.02, 0.02);
        Assert.True(gu * bu + gv * bv > 0);
    }

    [Fact(DisplayName = "R68, mise en place : un gardien provisoire sans position écrite est posé au pas 0 à sa place de R68 (S04 : en (2 ; 0)) ; un porteur « libre » n'est plus refusé (S09) : il décide lui-même")]
    public void R68_GardienPoseEtPorteurLibre()
    {
        string racine = Depot.CopieDesDonnees();
        Depot.Remplacer(racine, "donnees/situations/s04.json", "{ \"equipe\": \"A\", \"numero\": 1, \"statut\": \"libre\", \"position\": [5, 0]", "{ \"equipe\": \"A\", \"numero\": 1, \"statut\": \"libre\", \"position\": null");
        Trame[] t = Trames("s04", racine);
        // Posé au pas 0 à sa place, il n'en bouge pas tant que le ballon reste dans l'axe.
        Assert.All(t[..21], x => Assert.Equal((200L, 0L), UV(x, "A", 1)));

        Depot.Remplacer(racine, "donnees/situations/s09-rayon-5.json", "{ \"equipe\": \"A\", \"numero\": 7, \"statut\": \"fige\"", "{ \"equipe\": \"A\", \"numero\": 7, \"statut\": \"libre\"");
        Evenement[] faits = FermetureDeSituation.EvenementsAvant(Jouer(racine, "s09-rayon-5"));
        // A7 n'est plus figé : il joue le ballon (une passe ou une conduite), au lieu de le garder sans rien tenter.
        Assert.Contains(faits, e => e.Joueur == 7 && e.Equipe == "A" && e.Genre is "passe" or "conduite" or "tir" or "degagement");
    }

    [Theory(DisplayName = "Situation : ce que le placement ne sait pas jouer est refusé en français avant toute ligne, en disant quoi écrire")]
    [InlineData("s10-rigueur-1", "\"terrain\": { \"longueur\": 105, \"largeur\": 68 }", "\"terrain\": { \"longueur\": 80, \"largeur\": 68 }", "son terrain n'est pas le terrain entier")]
    [InlineData("s07-largeur-1", "\"statut\": \"fige\", \"position\": [52.5, 0]", "\"statut\": \"fige\", \"position\": null", "Joueur A7 : il porte le ballon")]
    public void Refus(string situation, string ancien, string nouveau, string message)
    {
        string racine = Depot.CopieDesDonnees();
        Depot.Remplacer(racine, $"donnees/situations/{situation}.json", ancien, nouveau);
        var erreurs = new StringWriter { NewLine = "\n" };
        int code = Application.Lancer(new[] { "situation", situation, "--graine", "1", "--sans-ouvrir" }, new StringWriter(), erreurs, racine);
        Assert.Equal(1, code);
        Assert.StartsWith("ERREUR : ", erreurs.ToString());
        Assert.Contains(message, erreurs.ToString());
        Assert.DoesNotContain("   at ", erreurs.ToString());
        Assert.False(File.Exists(Path.Combine(racine, "sorties", "situations", situation + "-1.journal.jsonl")));
    }

    [Fact(DisplayName = "Commande 1.3 : « situation S36 --graine 1 » joue S36 ; sa page porte la ligne défensive et son meneur ; chaque situation de placement se lit et se joue")]
    public void CommandeS36EtToutesLesSituations()
    {
        string racine = Depot.CopieDesDonnees();
        var sortie = new StringWriter { NewLine = "\n" };
        var erreurs = new StringWriter { NewLine = "\n" };
        Assert.True(Application.Lancer(new[] { "situation", "S36", "--graine", "1", "--sans-ouvrir" }, sortie, erreurs, racine) == 0, erreurs.ToString());
        Assert.Contains("Situation jouée : 100 pas simulés, 3 événements.", sortie.ToString());
        string journal = File.ReadAllText(Path.Combine(racine, "sorties", "situations", "s36-1.journal.jsonl"));
        Assert.Contains("\"ligne_defensive\":[2,3,4,5],\"meneur_ligne\":2,\"ligne_du_milieu\":[6,7,8,9]", journal);

        foreach (string s in new DonneesDuJeu(Depot.Racine).Situations().Where(n => n.StartsWith("s0", StringComparison.Ordinal) || n.StartsWith("s1", StringComparison.Ordinal) || n == "s36"))
            Assert.True(((Fin)Jouer(Depot.Racine, s)[^1]).Pas > 0, s);
    }
}
