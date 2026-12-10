using Jeu.Commande;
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
/// Tâche 1.2a : la physique minimale. Le déplacement des joueurs (R7, R8 avec le freinage du point 21,
/// R9), le ballon libre (R10, R12, R13, R14, R16), la sortie vue et refusée, et les situations S01, S02,
/// S03 de la spécification. Les valeurs attendues sont recopiées de la « Mise en place détaillée », avec
/// la convention « le premier pas joué est le pas 1 ». Positions du journal : centimètres, origine au
/// centre ; pour l'équipe A, x = u − longueur / 2 et y = −v.
///
/// Là où le moteur ne retrouve pas une valeur de la spécification, le test le dit dans son nom
/// (« ÉCART CONNU ») et fixe ce que le moteur fait réellement : rien n'est arrondi pour tomber juste.
/// </summary>
public class TestsDeLaPhysiqueMinimale
{
    private static Jeu.Match.Agents.MoteurAgents Moteur(IDecision? decision = null) => new(Moteurs.ReglagesTactiquesNonLus, decision);

    private static List<LigneDuJournal> Jouer(string racine, string situation, long graine = 1, IDecision? decision = null)
    {
        var donnees = new DonneesDuJeu(racine);
        EntreeDuMatch entree = CommandeSituation.Entree(donnees, Moteur(), donnees.LireSituation(situation), graine);
        return JournalDuMatch.Jouer(Moteur(decision), entree).Select(l => l.Ligne).ToList();
    }

    private static Trame[] Trames(string racine, string situation) => Jouer(racine, situation).OfType<Trame>().ToArray();

    /// <summary>Le x de A7, en centimètres, à chaque pas (l'indice est le pas).</summary>
    private static long[] XDeA7(Trame[] trames) => trames.Select(t => t.JoueursA.Single(j => j.Numero == 7).Position.X).ToArray();

    private static (int Code, string Sortie, string Erreurs) Lancer(string racine, params string[] args)
    {
        var sortie = new StringWriter { NewLine = "\n" };
        var erreurs = new StringWriter { NewLine = "\n" };
        int code = Application.Lancer(args, sortie, erreurs, racine);
        return (code, sortie.ToString(), erreurs.ToString());
    }

    /// <summary>Change, dans une copie d'agents.json, le nombre d'une valeur de réglage.</summary>
    private static void EcrireReglage(string racine, string nom, string valeur)
    {
        string chemin = Path.Combine(racine, "donnees", "reglages", "agents.json");
        string texte = File.ReadAllText(chemin);
        var motif = new System.Text.RegularExpressions.Regex("(\"" + System.Text.RegularExpressions.Regex.Escape(nom) + "\":\\s*\\{\\s*\"valeur\":\\s*)[^,\\s]+,");
        if (!motif.IsMatch(texte)) throw new InvalidOperationException($"Réglage « {nom} » introuvable dans agents.json : le test est à revoir.");
        File.WriteAllText(chemin, motif.Replace(texte, m => m.Groups[1].Value + valeur + ",", 1));
    }

    // ------------------------------------------------------------------ réglages lus

    [Fact(DisplayName = "1.2a : la Physique demande neuf valeurs de réglage avant l'en-tête ; reglages_moteur_non_lus en liste 174, et aucune des neuf")]
    public void ReglagesLusAvantLEntete()
    {
        Entete e = Jouer(Depot.Racine, "immobile").OfType<Entete>().Single();
        IReadOnlyList<string> nonLus = e.Facultatifs.ReglagesMoteurNonLus!;
        Assert.Equal(9, PhysiqueDuPas.ReglagesLus.Count);
        Assert.Equal(174, nonLus.Count);
        Assert.Equal(NomsDesReglages.Tous.Except(PhysiqueDuPas.ReglagesLus).OrderBy(n => n, StringComparer.Ordinal), nonLus);
        Assert.Contains("ballon.hauteur_pied", nonLus);
    }

    [Fact(DisplayName = "1.2a : un réglage sans sens (frottement nul, rebonds_max à virgule) arrête la situation avant de jouer, en français")]
    public void ReglageSansSens()
    {
        string racine = Depot.CopieDesDonnees();
        EcrireReglage(racine, "ballon.frottement", "0");
        var r = Lancer(racine, "situation", "s02", "--graine", "1", "--sans-ouvrir");
        Assert.Equal(1, r.Code);
        Assert.Contains("Le réglage « ballon.frottement » du moteur agents a une valeur avec laquelle la physique ne peut pas calculer (elle vaut zéro). Attendu : un nombre plus grand que zéro", r.Erreurs);
        Assert.DoesNotContain("   at ", r.Erreurs);

        racine = Depot.CopieDesDonnees();
        EcrireReglage(racine, "ballon.rebonds_max", "1.5");
        Assert.Contains("Le réglage « ballon.rebonds_max » du moteur agents a une valeur avec laquelle la physique ne peut pas calculer. Attendu : un nombre entier entre 0 et 100", Lancer(racine, "situation", "s03", "--graine", "1", "--sans-ouvrir").Erreurs);
    }

    // ------------------------------------------------------------------ S01 : la course (R7, R8, R9)

    [Fact(DisplayName = "R7 : à 50 d'attribut, vitesse maximale 7 m/s et accélération 4 m/s² ; à 90 de vitesse, 8,6 m/s (valeurs utiles de la spécification)")]
    public void R7_VitesseEtAccelerationMaximales()
    {
        var donnees = new DonneesDuJeu(Depot.Racine);
        EntreeDuMatch entree = CommandeSituation.Entree(donnees, Moteur(), donnees.LireSituation("s01-vitesse-90"), 1);
        var physique = new PhysiqueDuPas(new LecteurDeReglages(entree.ReglagesMoteur));
        JoueurVu a7 = MiseEnPlace.DepuisLeDepart(entree).Photographier().Joueurs.Single();
        Assert.Equal(8.6, physique.VitesseMaximale(a7), 12);
        Assert.Equal(4.0, physique.AccelerationMaximale(a7), 12);
        Assert.Equal(7.0, physique.VitesseMaximale(a7 with { Ecarts = Valeur.ObjetVide }), 12);
    }

    [Fact(DisplayName = "R8 (S01) : A7 part de (5 ; 0), gagne 0,4 m/s par pas, atteint 7 m/s au pas 18 et la garde ; il met donc plus d'un pas à atteindre sa vitesse")]
    public void R8_S01_Acceleration()
    {
        Trame[] trames = Trames(Depot.Racine, "s01");
        Assert.Equal(81, trames.Length);
        long[] x = XDeA7(trames);
        Assert.Equal(-1500, x[0]);
        // Pas 1 : 0,4 m/s pendant 0,1 s, soit 4 cm. La distance après k pas vaut 0,04 × (1 + 2 + … + k) mètres.
        for (int k = 1; k <= 17; k++)
            Assert.Equal(-1500 + 2 * k * (k + 1), x[k]);
        // Pas 18 : 7,2 m/s dépasserait la vitesse maximale ; il est à 7 m/s, et y reste (70 cm par pas).
        for (int k = 18; k <= 40; k++)
            Assert.Equal(70, x[k] - x[k - 1]);
        // La course est droite : v reste à 0.
        Assert.All(trames, t => Assert.Equal(0, t.JoueursA.Single().Position.Y));
        Assert.All(trames.Skip(1), t => Assert.Equal("\"placement\"", t.JoueursA.Single().ChampsAjoutes[0].Valeur.EnJson()));
    }

    [Fact(DisplayName = "R8 (S01) : la vitesse de A7 ne change jamais de plus de 0,4 m/s d'un pas au suivant, à l'accélération comme au freinage")]
    public void R8_S01_ChangementDeVitesseBorne()
    {
        long[] x = XDeA7(Trames(Depot.Racine, "s01"));
        for (int k = 2; k < x.Length; k++)
        {
            long changement = Math.Abs((x[k] - x[k - 1]) - (x[k - 1] - x[k - 2]));
            // 0,4 m/s pendant 0,1 s font 4 cm ; chaque position du journal est arrondie au centimètre : 2 cm de marge.
            Assert.True(changement <= 6, $"Au pas {k}, le déplacement change de {changement} cm en un pas.");
        }
    }

    [Fact(DisplayName = "R8 (S01) : A7 finit immobile sur sa cible (35 ; 0), au centimètre, et n'en repart pas jusqu'au pas 80")]
    public void R8_S01_FinitSurLaCible()
    {
        long[] x = XDeA7(Trames(Depot.Racine, "s01"));
        for (int k = 69; k <= 80; k++) Assert.Equal(1500, x[k]);
    }

    [Fact(DisplayName = "ÉCART CONNU avec la spécification (S01, freinage du point 21) : A7 dépasse sa cible de 34 cm au pas 60, revient 6 cm en deçà, et ne s'immobilise qu'au pas 69 (spécification : arrêt sur la cible en 60 à 62 pas)")]
    public void EcartConnu_S01_DepassementDeLaCible()
    {
        long[] x = XDeA7(Trames(Depot.Racine, "s01"));
        Assert.Equal(1534, x.Max());
        Assert.Equal(60, Array.IndexOf(x, x.Max()));
        Assert.Equal(57, Array.FindIndex(x, v => v >= 1500));
        Assert.Equal(1494, x.Skip(60).Min());
        Assert.Equal(69, Enumerable.Range(0, x.Length).First(k => x.Skip(k).All(v => v == 1500)));
        // Au pas 18, il a parcouru 6,82 m (spécification : 6,1 m, calcul sans découpage en pas).
        Assert.Equal(-1500 + 682, x[18]);
    }

    [Fact(DisplayName = "R7 (S01, variante vitesse 90) : A7 monte à 8,6 m/s au pas 22 et s'immobilise sur sa cible 3 pas plus tôt (pas 66 ; spécification : environ 4 pas plus tôt)")]
    public void R7_S01_Vitesse90ArrivePlusTot()
    {
        long[] x = XDeA7(Trames(Depot.Racine, "s01-vitesse-90"));
        for (int k = 22; k <= 30; k++) Assert.Equal(86, x[k] - x[k - 1]);
        Assert.Equal(84, x[21] - x[20]);
        int arret90 = Enumerable.Range(0, x.Length).First(k => x.Skip(k).All(v => v == 1500));
        Assert.Equal(66, arret90);
        // Il passe la cible plus tôt aussi : pas 52, contre 57 à 50 de vitesse.
        Assert.Equal(52, Array.FindIndex(x, v => v >= 1500));
        // ÉCART CONNU : lui aussi dépasse sa cible, de 42 cm.
        Assert.Equal(1542, x.Max());
    }

    [Fact(DisplayName = "R9 (S01, variante cible hors du terrain) : A7 court vers (45 ; 0), s'arrête sur la ligne en (40 ; 0) au pas 59 et n'en sort jamais")]
    public void R9_S01_CibleDehors()
    {
        long[] x = XDeA7(Trames(Depot.Racine, "s01-cible-dehors"));
        Assert.All(x, v => Assert.True(v <= 2000));
        Assert.Equal(59, Array.IndexOf(x, 2000L));
        for (int k = 59; k <= 80; k++) Assert.Equal(2000, x[k]);
    }

    [Fact(DisplayName = "1.2a (S01) : une situation sans ballon se joue ; la trame écrit le ballon « absent », au centre, et aucun événement")]
    public void S01_BallonAbsent()
    {
        List<LigneDuJournal> lignes = Jouer(Depot.Racine, "s01");
        Assert.Empty(lignes.OfType<Evenement>());
        Assert.All(lignes.OfType<Trame>(), t =>
        {
            Assert.Equal(new PointCm(0, 0), t.Ballon.Position);
            Assert.Equal("\"absent\"", t.Ballon.ChampsAjoutes.Single(c => c.Nom == "etat").Valeur.EnJson());
            Assert.Empty(t.JoueursB);
        });
        Entete e = lignes.OfType<Entete>().Single();
        Assert.Equal(new Terrain(4000, 3000), e.Terrain);
        Assert.Equal("{\"pastille\":{\"equipe\":\"A\",\"numero\":7},\"hauteur_du_ballon\":false}", e.Facultatifs.Situation!.Affichage.EnJson());
    }

    [Fact(DisplayName = "R1 (opération 4) : un ballon tenu prend à chaque pas la nouvelle position de son porteur")]
    public void R1_BallonTenuSuitSonPorteur()
    {
        string racine = Depot.CopieDesDonnees();
        Depot.Remplacer(racine, "donnees/situations/s01.json", "\"ballon\": null",
            "\"ballon\": { \"etat\": \"tenu\", \"porteur\": { \"equipe\": \"A\", \"numero\": 7 }, \"position\": null, \"hauteur\": 0, \"vitesse\": [0, 0, 0], \"remise\": null }");
        Trame[] trames = Trames(racine, "s01");
        Assert.All(trames, t => Assert.Equal(t.JoueursA.Single().Position, t.Ballon.Position));
        Assert.Equal(new PointCm(1500, 0), trames[^1].Ballon.Position);
        Assert.All(trames, t => Assert.Equal("\"tenu\"", t.Ballon.ChampsAjoutes.Single(c => c.Nom == "etat").Valeur.EnJson()));
    }

    /// <summary>Une Décision d'essai : court vers la droite au motif « placement », puis, à partir d'un pas, avec un motif qui n'existe pas.</summary>
    private sealed class CourtPuisDemandeLImpossible : IDecision
    {
        public Intention Decider(PhotoDeLInstant photo, JoueurVu joueur, Hasard flux) =>
            new(new Deplacement(joueur.X + 30.0, joueur.Y, 1.0, photo.Pas < 20 ? "placement" : "flanerie"), null);
    }

    [Fact(DisplayName = "Règle 5 du contrat : le déplacement refusé d'un joueur qui court n'est pas remplacé par un autre ; il ne vise plus rien, freine de 0,4 m/s par pas et s'arrête")]
    public void DeplacementRefuseEnPleineCourse()
    {
        string racine = Depot.CopieDesDonnees();
        Depot.Remplacer(racine, "donnees/situations/s01.json", "\"cible\": [35, 0], \"allure\": 1,", "\"cible\": null, \"allure\": null,");
        List<LigneDuJournal> lignes = Jouer(racine, "s01", 1, new CourtPuisDemandeLImpossible());
        long[] x = XDeA7(lignes.OfType<Trame>().ToArray());
        // Pas 1 à 20 : il court (7 m/s dès le pas 18). Pas 21 et suivants : refusé à chaque pas, et compté.
        Assert.Equal(70, x[20] - x[19]);
        Assert.Equal(60, lignes.OfType<Evenement>().Count());
        Assert.Equal(21, lignes.OfType<Evenement>().First().Pas);
        // 7 m/s à perdre à 0,4 m/s par pas : 18 pas. Il est arrêté au pas 38 et ne bouge plus.
        Assert.True(x[37] > x[36]);
        for (int k = 38; k <= 80; k++) Assert.Equal(x[38], x[k]);
    }

    // ------------------------------------------------------------------ S02 : le ballon au sol (R12, R16)

    [Fact(DisplayName = "R12 (S02) : le ballon lancé au sol à 12 m/s de (5 ; 0) s'arrête à 48 mètres de son départ, en (53 ; 0), au pas 80, et n'en bouge plus")]
    public void R12_S02_QuaranteHuitMetres()
    {
        List<LigneDuJournal> lignes = Jouer(Depot.Racine, "s02");
        Trame[] trames = lignes.OfType<Trame>().ToArray();
        Assert.Equal(101, trames.Length);
        Assert.Empty(lignes.OfType<Evenement>());
        long[] x = trames.Select(t => t.Ballon.Position.X).ToArray();
        // Terrain de 60 : (5 ; 0) est en x = −25 m ; (53 ; 0) en x = +23 m.
        Assert.Equal(-2500, x[0]);
        // Pas 1 : la vitesse passe de 12 à 11,85 m/s ; le ballon avance de 0,1 × (12 + 11,85) / 2 = 1,1925 m.
        Assert.Equal(-2500 + 119, x[1]);
        Assert.True(x[79] < 2300);
        for (int k = 80; k <= 100; k++) Assert.Equal(2300, x[k]);
        Assert.Equal(4800, x[100] - x[0]);
        // Il ralentit sans cesse : chaque pas est plus court que le précédent, au centimètre d'arrondi près.
        for (int k = 2; k <= 80; k++) Assert.True(x[k] - x[k - 1] <= x[k - 1] - x[k - 2] + 1, $"Le ballon accélère au pas {k}.");
        Assert.All(trames, t =>
        {
            Assert.Equal(0, t.Ballon.Position.Y);
            Assert.Equal(0, t.Ballon.HauteurCm);
            Assert.Empty(t.JoueursA);
        });
    }

    [Fact(DisplayName = "R12 : au dernier pas, où la baisse amènerait la vitesse sous zéro, le ballon parcourt vitesse² / (2 × frottement) : lancé à 1 m/s, il s'arrête après 33 cm (1 / 3 m)")]
    public void R12_DernierPas()
    {
        string racine = Depot.CopieDesDonnees();
        Depot.Remplacer(racine, "donnees/situations/s02.json", "\"vitesse\": [12, 0, 0]", "\"vitesse\": [1, 0, 0]");
        long[] x = Trames(racine, "s02").Select(t => t.Ballon.Position.X).ToArray();
        // 1 m/s, moins 0,15 par pas : six pas entiers (reste 0,1 m/s), puis le dernier pas, plus court.
        Assert.Equal(-2500 + 33, x[7]);
        Assert.True(x[5] < x[6]);
        Assert.Equal(x[7], x[100]);
    }

    [Fact(DisplayName = "R16 : la trajectoire au sol est droite ; lancé à 5 m/s en biais (3 ; 4), le ballon s'arrête à 25 / 3 m, sur la droite de son départ")]
    public void R16_TrajectoireDroite()
    {
        string racine = Depot.CopieDesDonnees();
        Depot.Remplacer(racine, "donnees/situations/s02.json", "\"vitesse\": [12, 0, 0]", "\"vitesse\": [3, 4, 0]");
        Trame[] trames = Trames(racine, "s02");
        // 8,333 m le long de (0,6 ; 0,8) : 5 m en u, 6,667 m en v. Dans le journal, y = −v.
        Assert.Equal(new PointCm(-2000, -667), trames[^1].Ballon.Position);
        Assert.All(trames, t =>
        {
            // Sur la droite : 4 × (x − x0) = −3 × y, à l'arrondi au centimètre près (4 × 0,5 + 3 × 0,5 cm).
            long ecart = Math.Abs(4 * (t.Ballon.Position.X + 2500) + 3 * t.Ballon.Position.Y);
            Assert.True(ecart <= 4, $"Au pas {t.Pas}, le ballon est à côté de sa droite.");
        });
    }

    [Fact(DisplayName = "Mécanisme du réglage ballon.frottement : même graine, frottement doublé (3 au lieu de 1,5), le ballon de S02 s'arrête à 24 m au lieu de 48")]
    public void MecanismeDuFrottement()
    {
        string racine = Depot.CopieDesDonnees();
        EcrireReglage(racine, "ballon.frottement", "3.0");
        Trame[] trames = Trames(racine, "s02");
        Assert.Equal(-2500 + 2400, trames[^1].Ballon.Position.X);
        Assert.Equal(-2500 + 2400, trames[40].Ballon.Position.X);
    }

    // ------------------------------------------------------------------ S03 : le ballon lobé (R13, R14, R16)

    [Fact(DisplayName = "R13 (S03) : le ballon lobé de 30 mètres vole 2 secondes, passe à 4,9 m de haut au sommet, au-dessus de A8 en (45 ; 0), et retombe en (60 ; 0) au pas 20")]
    public void R13_S03_Vol()
    {
        Trame[] trames = Trames(Depot.Racine, "s03");
        Assert.Equal(81, trames.Length);
        Assert.Equal(new PointCm(-2250, 0), trames[0].Ballon.Position);
        // Vitesse horizontale constante : 1,5 m par pas pendant tout le vol.
        for (int k = 1; k <= 20; k++) Assert.Equal(-2250 + 150 * k, trames[k].Ballon.Position.X);
        // Sommet au pas 10, en (45 ; 0) : 9,81² / (2 × 9,81) = 4,905 m, écrit 4,91 m dans le journal (au centimètre).
        Assert.Equal(491, trames[10].Ballon.HauteurCm);
        Assert.Equal(491, trames.Max(t => t.Ballon.HauteurCm));
        Assert.Equal(new PointCm(-750, 0), trames[10].Ballon.Position);
        Assert.Equal(new PointCm(-750, 0), trames[10].JoueursA.Single(j => j.Numero == 8).Position);
        // La montée et la descente se répondent.
        for (int k = 1; k <= 9; k++) Assert.Equal(trames[k].Ballon.HauteurCm, trames[20 - k].Ballon.HauteurCm);
        // Première retombée : (60 ; 0), soit x = +7,5 m, au pas 20.
        Assert.Equal(new PointCm(750, 0), trames[20].Ballon.Position);
        Assert.Equal(0, trames[20].Ballon.HauteurCm);
    }

    [Fact(DisplayName = "R14 (S03) : deux rebonds de plus en plus bas, à 30 puis 39 mètres du départ (sommets 1,23 m puis 0,31 m) ; à 41,7 mètres le ballon roule, et il s'arrête à 45,2 mètres, en (75,2 ; 0)")]
    public void R14_S03_RebondsPuisRoule()
    {
        List<LigneDuJournal> lignes = Jouer(Depot.Racine, "s03");
        Trame[] trames = lignes.OfType<Trame>().ToArray();
        long X(int pas) => trames[pas].Ballon.Position.X + 2250;
        long H(int pas) => trames[pas].Ballon.HauteurCm;

        // Premier rebond en (60 ; 0) : 15 × 0,6 = 9 m/s, 4,905 m/s vers le haut, vol de 1 s, sommet 1,23 m.
        Assert.Equal(3000, X(20));
        for (int k = 21; k <= 30; k++) Assert.Equal(3000 + 90 * (k - 20), X(k));
        Assert.Equal(123, H(25));
        // Deuxième rebond en (69 ; 0) : 5,4 m/s, 2,45 m/s, vol de 0,5 s.
        Assert.Equal(3900, X(30));
        Assert.Equal(0, H(30));
        for (int k = 31; k <= 35; k++) Assert.Equal(3900 + 54 * (k - 30), X(k));
        // Sommet 0,31 m à 0,25 s du rebond, ENTRE les pas 32 et 33 : le journal, écrit un pas sur un, montre 0,29 m à ces deux pas.
        Assert.Equal(29, H(32));
        Assert.Equal(29, H(33));
        // Troisième retombée en (71,7 ; 0) : le ballon ne remonte plus, il roule à 5,4 × 0,6 = 3,24 m/s.
        Assert.Equal(4170, X(35));
        for (int k = 35; k <= 80; k++) Assert.Equal(0, H(k));
        Assert.Equal(4170 + 32, X(36));
        // Il s'arrête après 3,24² / 3 = 3,4992 m (spécification : 3,5 m), en (75,2 ; 0), au pas 57.
        Assert.True(X(56) >= X(55));
        for (int k = 57; k <= 80; k++) Assert.Equal(4520, X(k));
        // Trajectoire droite (R16) ; les deux joueurs figés n'ont pas bougé ; aucun événement.
        Assert.All(trames, t => Assert.Equal(0, t.Ballon.Position.Y));
        Assert.All(trames, t => Assert.Equal(new PointCm(-2250, 0), t.JoueursA.Single(j => j.Numero == 7).Position));
        Assert.Empty(lignes.OfType<Evenement>());
        Assert.Equal("{\"pastille\":null,\"hauteur_du_ballon\":true}", lignes.OfType<Entete>().Single().Facultatifs.Situation!.Affichage.EnJson());
    }

    [Fact(DisplayName = "R14 : une retombée entre deux pas a lieu à son instant exact ; lancé à 10 m/s pour un vol de 0,75 s, le ballon rebondit à 7,5 m et le pas 8 le montre à 7,8 m, déjà reparti (8 cm de haut)")]
    public void R14_RetombeeEntreDeuxPas()
    {
        string racine = Depot.CopieDesDonnees();
        // Vitesse verticale 9,81 × 0,75 / 2 = 3,67875 m/s : vol de 0,75 s (R13).
        Depot.Remplacer(racine, "donnees/situations/s03.json", "\"vitesse\": [15, 0, 9.81]", "\"vitesse\": [10, 0, 3.67875]");
        Trame[] trames = Trames(racine, "s03");
        Assert.Equal(-2250 + 700, trames[7].Ballon.Position.X);
        // Pas 8 : 0,05 s de vol à 10 m/s (0,5 m), le rebond, puis 0,05 s à 6 m/s (0,3 m).
        Assert.Equal(-2250 + 780, trames[8].Ballon.Position.X);
        // Reparti à 1,839 m/s vers le haut : 1,839 × 0,05 − 9,81 × 0,05² / 2 = 0,0797 m.
        Assert.Equal(8, trames[8].Ballon.HauteurCm);
    }

    [Fact(DisplayName = "R14, mécanisme de ballon.rebonds_max : à 0, le ballon de S03 ne rebondit pas ; il roule dès sa première retombée, à 9 m/s, et s'arrête 27 m plus loin")]
    public void R14_RebondsMaxAZero()
    {
        string racine = Depot.CopieDesDonnees();
        EcrireReglage(racine, "ballon.rebonds_max", "0");
        Depot.Remplacer(racine, "donnees/situations/s03.json", "\"duree\": 80", "\"duree\": 100");
        Trame[] trames = Trames(racine, "s03");
        Assert.All(trames.Skip(20), t => Assert.Equal(0, t.Ballon.HauteurCm));
        // 9² / (2 × 1,5) = 27 m après (60 ; 0) : (87 ; 0), soit x = 34,5 m.
        Assert.Equal(3450, trames[^1].Ballon.Position.X);
    }

    [Fact(DisplayName = "Mécanisme des réglages ballon.rebond et ballon.conservation_rebond : même graine, valeurs changées, le premier rebond de S03 est plus haut et plus long")]
    public void MecanismeDuRebond()
    {
        string racine = Depot.CopieDesDonnees();
        EcrireReglage(racine, "ballon.rebond", "0.8");
        EcrireReglage(racine, "ballon.conservation_rebond", "0.8");
        // 45 pas suffisent, et le ballon, qui rebondit plus loin, ne sort pas du terrain avant la fin.
        Depot.Remplacer(racine, "donnees/situations/s03.json", "\"duree\": 80", "\"duree\": 45");
        Trame[] trames = Trames(racine, "s03");
        // Le ballon repart à 0,8 × 9,81 = 7,848 m/s vers le haut : sommet 7,848² / (2 × 9,81) = 3,14 m (au lieu de 1,23 m),
        // 0,8 s après le rebond, au pas 28. Il avance à 15 × 0,8 = 12 m/s (au lieu de 9) : 9,6 m après (60 ; 0), soit x = 17,1 m.
        Assert.Equal(314, trames[28].Ballon.HauteurCm);
        Assert.Equal(314, trames.Skip(20).Max(t => t.Ballon.HauteurCm));
        Assert.Equal(1710, trames[28].Ballon.Position.X);
    }

    // ------------------------------------------------------------------ hasard et empreintes

    [Theory(DisplayName = "R2 et R3 : S01, S02 et S03 rejouées donnent la même empreinte ; une autre graine aussi, puisqu'aucune règle de la physique minimale ne tire de hasard")]
    [InlineData("s01")]
    [InlineData("s01-vitesse-90")]
    [InlineData("s01-cible-dehors")]
    [InlineData("s02")]
    [InlineData("s03")]
    public void MemeEmpreinte(string situation)
    {
        string Empreinte(long graine) => ((Fin)Jouer(Depot.Racine, situation, graine)[^1]).Empreinte;
        string e1 = Empreinte(1);
        Assert.Equal(e1, Empreinte(1));
        Assert.Equal(e1, Empreinte(7));
    }

    // ------------------------------------------------------------------ la sortie du ballon

    [Fact(DisplayName = "Sortie : le point où le ballon franchit une ligne est trouvé sur le segment du pas ; être sur la ligne n'est pas être sorti")]
    public void Sortie_PointDeFranchissement()
    {
        // Terrain de 60 × 30 : lignes de but en x = ±30, lignes de touche en y = ±15.
        Assert.Null(PhysiqueDuPas.ChercherLaSortie(60, 30, 29.0, 0.0, 30.0, 0.0));
        Assert.Null(PhysiqueDuPas.ChercherLaSortie(60, 30, 0.0, 14.0, 1.0, -15.0));

        var but = PhysiqueDuPas.ChercherLaSortie(60, 30, 29.0, 2.0, 31.0, 4.0)!.Value;
        Assert.Equal((PhysiqueDuPas.LigneDeBut, 30.0, 3.0, 0.5), but);
        var touche = PhysiqueDuPas.ChercherLaSortie(60, 30, 10.0, -14.0, 14.0, -18.0)!.Value;
        Assert.Equal((PhysiqueDuPas.LigneDeTouche, 11.0, -15.0, 0.25), touche);
        // Près d'un coin, la première ligne franchie compte : ici la ligne de touche, avant la ligne de but.
        Assert.Equal(PhysiqueDuPas.LigneDeTouche, PhysiqueDuPas.ChercherLaSortie(60, 30, 29.0, 14.5, 31.0, 16.5)!.Value.Ligne);
        Assert.Equal(PhysiqueDuPas.LigneDeBut, PhysiqueDuPas.ChercherLaSortie(60, 30, 29.5, 13.0, 31.5, 15.5)!.Value.Ligne);
    }

    [Theory(DisplayName = "Sortie : un ballon qui quitte le terrain arrête la situation en disant où, par quelle ligne, et que la suite arrive avec la tâche 1.4a ; aucun journal n'est laissé")]
    [InlineData("[20, 0, 0]", "le ballon sort du terrain par la ligne de but, au point (30.00 ; 0.00)")]
    [InlineData("[0, 12, 0]", "le ballon sort du terrain par la ligne de touche, au point (-25.00 ; -15.00)")]
    public void Sortie_RefuseeEnLeDisant(string vitesse, string attendu)
    {
        string racine = Depot.CopieDesDonnees();
        Depot.Remplacer(racine, "donnees/situations/s02.json", "\"vitesse\": [12, 0, 0]", $"\"vitesse\": {vitesse}");
        var r = Lancer(racine, "situation", "s02", "--graine", "1", "--sans-ouvrir");
        Assert.Equal(1, r.Code);
        Assert.Contains(attendu, r.Erreurs);
        Assert.Contains("n'est pas encore construit dans le moteur agents, version 1 (il arrive avec la tâche 1.4a)", r.Erreurs);
        Assert.DoesNotContain("   at ", r.Erreurs);
        Assert.Equal("", r.Sortie);
        string dossier = Path.Combine(racine, "sorties", "situations");
        Assert.True(!Directory.Exists(dossier) || Directory.GetFiles(dossier).Length == 0);
    }

    [Fact(DisplayName = "1.2a : une situation qui commence ballon mort reste refusée avant toute ligne (les remises arrivent avec la tâche 1.4a)")]
    public void BallonMortAuDepartRefuse()
    {
        string racine = Depot.CopieDesDonnees();
        Depot.Remplacer(racine, "donnees/situations/s02.json",
            "\"hauteur\": 0, \"vitesse\": [12, 0, 0], \"remise\": null",
            "\"hauteur\": 0, \"vitesse\": [0, 0, 0], \"remise\": { \"sorte\": \"touche\", \"equipe\": \"A\" }");
        Depot.Remplacer(racine, "donnees/situations/s02.json", "\"etat\": \"libre\"", "\"etat\": \"mort\"");
        var r = Lancer(racine, "situation", "s02", "--graine", "1", "--sans-ouvrir");
        Assert.Equal(1, r.Code);
        Assert.Contains("Le ballon est mort : le traitement du ballon mort (remise en jeu) n'est pas encore construit", r.Erreurs);
        Assert.Contains("tâche 1.4a", r.Erreurs);
    }

    // ------------------------------------------------------------------ les commandes de la tâche

    [Theory(DisplayName = "Commande 1.2a : « ./simu situation S01 », « S02 », « S03 » (majuscules admises) jouent, deux fois la même empreinte, et écrivent journal et page")]
    [InlineData("S01", "s01", 80)]
    [InlineData("S02", "s02", 100)]
    [InlineData("S03", "s03", 80)]
    public void CommandesDeLaTache(string tape, string fichier, int pas)
    {
        string racine = Depot.CopieDesDonnees();
        var r1 = Lancer(racine, "situation", tape, "--graine", "1", "--sans-ouvrir");
        Assert.True(r1.Code == 0, r1.Erreurs);
        Assert.Contains($"Situation : {fichier.PadRight(24)}(donnees/situations/{fichier}.json)", r1.Sortie);
        Assert.Contains($"Situation jouée : {pas} pas simulés, 0 événements.", r1.Sortie);
        Assert.Contains($"Page écrite dans : sorties/situations/{fichier}-1.html", r1.Sortie);
        string empreinte = r1.Sortie.Split('\n').Single(l => l.StartsWith("Empreinte : ", StringComparison.Ordinal));
        Assert.Contains(empreinte, Lancer(racine, "situation", fichier, "--graine", "1", "--sans-ouvrir").Sortie);
        Assert.True(File.Exists(Path.Combine(racine, "sorties", "situations", $"{fichier}-1.journal.jsonl")));
    }

    [Fact(DisplayName = "Retouche de la Qualité : sous « situation », « il manque la graine », « graine invalide » et « --graine sans valeur » donnent un exemple avec le nom de la situation")]
    public void ExempleAvecLeNomDeLaSituation()
    {
        var sans = Lancer(Depot.Racine, "situation", "immobile");
        Assert.StartsWith("ERREUR : Il manque la graine.", sans.Erreurs);
        Assert.Contains("Exemple : ./simu situation immobile --graine 1", sans.Erreurs);
        var abc = Lancer(Depot.Racine, "situation", "S02", "--graine", "abc");
        Assert.StartsWith("ERREUR : La graine « abc » n'est pas un nombre entier.", abc.Erreurs);
        Assert.Contains("Exemple : ./simu situation s02 --graine 1", abc.Erreurs);
        var vide = Lancer(Depot.Racine, "situation", "s03", "--graine");
        Assert.Contains("Exemple : ./simu situation s03 --graine 1", vide.Erreurs);
        foreach (var r in new[] { sans, abc, vide })
        {
            Assert.Equal(1, r.Code);
            Assert.DoesNotContain("./simu situation --graine", r.Erreurs);
        }
        // Les autres commandes gardent leur exemple.
        Assert.Contains("Exemple : ./simu match --graine 42", Lancer(Depot.Racine, "match").Erreurs);
    }

    [Fact(DisplayName = "Retouche de la Qualité : une valeur retirée d'agents.json est annoncée avec sa forme (valeur, unite, mecanisme), et non « un objet entre accolades »")]
    public void CleManquanteDitLaFormeDUneValeurDeReglage()
    {
        string racine = Depot.CopieDesDonnees();
        string chemin = Path.Combine(racine, "donnees", "reglages", "agents.json");
        string texte = File.ReadAllText(chemin);
        int debut = texte.IndexOf("    \"ballon.gravite\"", StringComparison.Ordinal);
        int fin = texte.IndexOf("    },\n", debut, StringComparison.Ordinal) + "    },\n".Length;
        File.WriteAllText(chemin, texte.Remove(debut, fin - debut));

        var r = Lancer(racine, "situation", "immobile", "--graine", "1", "--sans-ouvrir");
        Assert.Equal(1, r.Code);
        Assert.StartsWith("ERREUR : Clé manquante dans donnees/reglages/agents.json : « valeurs → ballon.gravite »", r.Erreurs);
        Assert.Contains("Attendu : la valeur de réglage « ballon.gravite », que le moteur « agents » exige, écrite comme ses voisines : { \"valeur\": un nombre, \"unite\": \"…\", \"mecanisme\": \"…\" }.", r.Erreurs);
        Assert.DoesNotContain("un objet entre accolades", r.Erreurs);
    }
}
