using System.Globalization;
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
/// Tâche 2.4, seconde moitié : R112, « couvrir celui qui va au duel » (spécification des étapes 1 et 2, « Jeu de tête », R112,
/// avec le point 5 du tour 5 : la Décision lit l'envoyé que la Physique a écrit dans l'état au pas d'avant). Test de sens 6
/// (S58), l'interrupteur (SansCouvertureDuDuel, nom « couverture_du_duel » dans une situation), et « l'équipe en possession
/// ne reçoit aucune règle » (S35).
///
/// Les nombres attendus viennent de la spécification (programme calculs/compensation_tete_tir.py, tour 5) : le point de tête
/// de A4, (9,52 ; 4,64), et le point de couverture K = (5,92 ; 2,89), 4 m derrière lui sur la ligne point de tête – but.
/// ÉCART CONNU, dit tel quel (rapport de tech-moteur-ia, 2026-12-15) : le programme fait couvrir A5 pendant tout le vol, depuis
/// (6 ; 0) ; dans le moteur, A5 marque d'abord B9 (R78, ballon à plus de 25 m) puis, à certains pas, il en est le PRENEUR (retouche
/// du 14 de R101, « marquer avant de couvrir » : B9 est à 8 m ou moins de la place visée de A5), et un preneur ne couvre pas.
/// A5 couvre donc par intermittence et n'atteint pas K avant la tête. Le test vérifie ce que les règles écrites donnent ; il ne
/// règle rien pour retrouver le chiffrage du programme.
/// Positions : repère de A, qui défend le but en u = 0 ; dans l'état, x = u − 52,5 et y = −v.
/// </summary>
public class TestsDeLaCouvertureDuDuel
{
    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    private sealed record Partie(List<LigneDuJournal> Lignes, SortedDictionary<long, PhotoDeLInstant> Photos, EntreeDuMatch Entree)
    {
        public Trame[] Trames => Lignes.OfType<Trame>().ToArray();
        public string Empreinte => ((Fin)Lignes[^1]).Empreinte;
        public Trame Trame(long pas) => Trames.Single(t => t.Pas == pas);
    }

    // « sansTirDeRepli » : R113, codée après R112, éteinte avec elle pour retrouver les empreintes d'avant R112.
    private static MoteurAgents Moteur(bool sansCouverture, Func<PhotoDeLInstant, IReadOnlyList<AnnonceDeDesignation>>? espion = null, bool sansTirDeRepli = false) =>
        new(Moteurs.ReglagesTactiquesNonLus, null, espion) { SansCouvertureDuDuel = sansCouverture, SansTirDeRepli = sansTirDeRepli };

    /// <summary>Joue une situation ; les photos de chaque pas sont gardées (l'espion ne change aucune désignation).</summary>
    private static Partie Jouer(string situation, bool sansCouverture = false, long graine = 1)
    {
        var donnees = new DonneesDuJeu(Depot.Racine);
        var photos = new SortedDictionary<long, PhotoDeLInstant>();
        MoteurAgents m = Moteur(sansCouverture, p => { photos[p.Pas] = p; return null!; });
        EntreeDuMatch entree = CommandeSituation.Entree(donnees, m, donnees.LireSituation(situation), graine);
        return new Partie(JournalDuMatch.Jouer(m, entree).Select(l => l.Ligne).ToList(), photos, entree);
    }

    private static Valeur References() =>
        Valeur.LireJson(File.ReadAllText(Depot.Chemin("tests", "references", "empreintes-avant-couverture-du-duel.json")));

    private static JoueurDeTrame J(Trame t, string equipe, int numero) => (equipe == "A" ? t.JoueursA : t.JoueursB).Single(j => j.Numero == numero);

    private static string? Motif(Trame t, string equipe, int numero) => J(t, equipe, numero).ChampsAjoutes[0].Valeur.EnJson().Trim('"');

    private static (double U, double V) UV(PointCm p) => ((p.X + 5250) / 100.0, -p.Y / 100.0);

    private static double Distance((double U, double V) a, (double U, double V) b) => Math.Sqrt((a.U - b.U) * (a.U - b.U) + (a.V - b.V) * (a.V - b.V));

    private static void Proche((double U, double V) attendu, (double U, double V) obtenu, double tolerance, string quoi) =>
        Assert.True(Math.Abs(attendu.U - obtenu.U) <= tolerance && Math.Abs(attendu.V - obtenu.V) <= tolerance,
            $"{quoi} : attendu ({attendu.U.ToString(Invariant)} ; {attendu.V.ToString(Invariant)}), obtenu ({obtenu.U.ToString(Invariant)} ; {obtenu.V.ToString(Invariant)}) (à {tolerance.ToString(Invariant)} près).");

    /// <summary>
    /// La Décision de S58 telle que la boucle la construit (postes, joueurs sans décision, ligne défensive de A imposée vide,
    /// geste imposé de B7), pour lire la cible décidée d'un joueur sur une photo : la trame ne garde que la position et le motif.
    /// </summary>
    private static DecisionDesJoueurs DecisionDeLaSituation(Partie p, bool sansCouverture)
    {
        EtatDuMatch etat = MiseEnPlace.DepuisLeDepart(p.Entree);
        var impositions = ImpositionsDeLaSituation.Lire(p.Entree.Depart!, etat, p.Entree.Conditions.Terrain.LongueurCm);
        return new DecisionDesJoueurs(new LecteurDeReglages(p.Entree.ReglagesMoteur), 105.0, 68.0,
            new[] { new EquipeDeDecision("A", p.Entree.Equipes.A.Tactique), new EquipeDeDecision("B", p.Entree.Equipes.B.Tactique) },
            impositions.Postes.Select(x => new PosteImpose(x.Equipe, x.Numero, x.X, x.Y)).ToArray(),
            impositions.SansDecision(etat), new[] { new LigneImposee("A", Array.Empty<int>(), null) }, impositions.AGesteImpose(etat))
        { SansCouvertureDuDuel = sansCouverture };
    }

    /// <summary>Le déplacement décidé de A5 sur la photo du pas k (celui du pas k + 1), cible en (u ; v).</summary>
    private static ((double U, double V) Cible, string Motif) CibleDeA5(Partie p, long k, bool sansCouverture = false)
    {
        PhotoDeLInstant ph = p.Photos[k];
        Deplacement d = DecisionDeLaSituation(p, sansCouverture).Decider(ph, ph.Joueurs.Single(j => j.Equipe == "A" && j.Numero == 5), Hasard.Flux(1, "decision")).Deplacement;
        return ((d.CibleX + 52.5, -d.CibleY), d.Motif!);
    }

    /// <summary>La distance du ballon de la photo au centre du but de A (u = 0), pour R97.</summary>
    private static double DistanceDuBallonAuBut(PhotoDeLInstant ph) => Distance((ph.Ballon.X + 52.5, -ph.Ballon.Y), (0.0, 0.0));

    // ------------------------------------------------------------------ l'interrupteur

    [Fact(DisplayName = "R112, interrupteur (hors du fichier de réglages), situations : éteinte (SansCouvertureDuDuel), les 136 situations retrouvent l'empreinte d'avant R112 (tests/references/empreintes-avant-couverture-du-duel.json, relevées avant le code, graine 1) ; le jeu ne règle jamais l'interrupteur ; SansJeuDeTete l'éteint aussi")]
    public void Interrupteur_Situations()
    {
        Assert.False(new MoteurAgents(Moteurs.ReglagesTactiquesNonLus).SansCouvertureDuDuel);
        Assert.True(new MoteurAgents(Moteurs.ReglagesTactiquesNonLus) { SansJeuDeTete = true }.SansCouvertureDuDuel);
        // Un interrupteur n'éteint que sa règle : SansCouvertureDuDuel seul ne fait pas « SansJeuDeTete ».
        Assert.False(Moteur(true).SansJeuDeTete);
        Valeur situations = References().Chercher("situations")!;
        Assert.Equal(136, situations.Champs.Count);
        var ecarts = new List<string>();
        foreach (Champ c in situations.Champs)
        {
            var donnees = new DonneesDuJeu(Depot.Racine);
            MoteurAgents m = Moteur(true, sansTirDeRepli: true);
            string obtenue = ((Fin)JournalDuMatch.Jouer(m, CommandeSituation.Entree(donnees, m, donnees.LireSituation(c.Nom), 1)).Last().Ligne).Empreinte;
            if (obtenue != c.Valeur.EnTexte()) ecarts.Add($"{c.Nom} : {c.Valeur.EnTexte()} attendue, {obtenue} obtenue");
        }
        Assert.True(ecarts.Count == 0, "Situations changées avec R112 éteinte : " + string.Join(" ; ", ecarts));
    }

    [Theory(DisplayName = "R112, interrupteur, matchs : éteinte, les graines 1, 42, 43, 2026 et 18 retrouvent l'empreinte d'avant R112, R85 et R108 à R111 allumées (8a99.2ff2.31e8 pour la 42, 2f53.b0d6.98b5 pour la 18) ; allumée, une autre empreinte")]
    [InlineData(1L)]
    [InlineData(42L)]
    [InlineData(43L)]
    [InlineData(2026L)]
    [InlineData(18L)]
    public void Interrupteur_Matchs(long graine)
    {
        string avant = References().Chercher("graines")!.Chercher(graine.ToString(Invariant))!.EnTexte();
        if (graine == 42) Assert.Equal("8a99.2ff2.31e8", avant);
        if (graine == 18) Assert.Equal("2f53.b0d6.98b5", avant);
        EntreeDuMatch entree = PreparationDuMatch.Preparer(Depot.Racine, "agents", "base").Entree(graine, false);
        Assert.Equal(avant, ((Fin)JournalDuMatch.Jouer(Moteur(true, sansTirDeRepli: true), entree).Last().Ligne).Empreinte);
        Assert.NotEqual(avant, ((Fin)JournalDuMatch.Jouer(Moteur(false), entree).Last().Ligne).Empreinte);
    }

    [Fact(DisplayName = "R112, interrupteur dans une situation : le nom « couverture_du_duel » de la clé « regles_eteintes » fait la même chose que SansCouvertureDuDuel ; « s58-sans-regle » (R108 à R112 éteintes) garde son empreinte d'avant, 265b.f9cf.07c5")]
    public void Interrupteur_DansUneSituation()
    {
        Assert.Equal("couverture_du_duel", MoteurAgents.RegleCouvertureDuDuel);
        Assert.Contains(MoteurAgents.RegleCouvertureDuDuel, LectureDesSituations.ReglesQuOnPeutEteindre);
        Assert.Equal("265b.f9cf.07c5", Jouer("s58-sans-regle").Empreinte);
        Assert.Equal(Jouer("s58-sans-regle", sansCouverture: true).Empreinte, Jouer("s58-sans-regle").Empreinte);
    }

    // ------------------------------------------------------------------ test de sens 6 : couvrir

    [Fact(DisplayName = "R112, test de sens 6, S58 : A4 va au duel (écrit par la Physique au pas 2, lu par la Décision au pas 3) ; A5 porte le motif couverture pendant le vol, d'abord hors zone (R79 : à mi-chemin de la place quittée par A4, (9,39 ; 3,48)), puis dans la zone (R101 avec le point de tête A = (9,52 ; 4,64) : sa cible est K = (5,92 ; 2,89), 4 m derrière A sur la ligne A – but) et s'en rapproche ; aux autres pas du vol, il est preneur de B9 (motif marquage, « marquer avant de couvrir ») ; plus de couverture après la tête ; R112 éteinte : jamais de couverture")]
    public void Test6_Couvrir()
    {
        Partie p = Jouer("s58");
        long tete = 15;
        Assert.Contains(p.Lignes.OfType<Evenement>(), e => e.Genre == "tete" && e.Pas == tete && e.Equipe == "A" && e.Joueur == 4);

        // Qui va au duel, vu par la Décision : l'envoyé que la Physique écrit dans l'état, lu un pas plus tard (tour 5, point 5).
        Assert.Null(p.Photos[1].BallonDispute);
        EnvoyeVu a4 = p.Photos[2].BallonDispute!.De("A");
        Assert.Equal((4, true), (a4.Numero, a4.PointDeTete));
        (double U, double V) pointDeTete = (a4.X + 52.5, -a4.Y);
        Proche((9.52, 4.64), pointDeTete, 0.01, "point de tête de A4");
        // K : à min(« axe.distance_couverture » = 4, dA / 2) de A, vers le centre du but (0 ; 0) ; R101 avec B = A et cadrage 0.
        double dA = Distance(pointDeTete, (0.0, 0.0));
        double dK = Math.Min(4.0, dA / 2.0);
        (double U, double V) k = (pointDeTete.U * (1.0 - dK / dA), pointDeTete.V * (1.0 - dK / dA));
        Proche((5.92, 2.89), k, 0.01, "K, point de couverture de la spécification");

        int horsZone = 0, dansLaZone = 0;
        var distancesAK = new List<double>();
        for (long pas = 2; pas <= tete; pas++)
        {
            // Au pas 2, la Décision lit la photo du pas 1 : rien n'y est encore écrit (le ballon n'est disputé qu'au pas 2).
            if (pas > 2) Assert.Equal(4, p.Photos[pas - 1].BallonDispute!.De("A").Numero);
            string? motif = Motif(p.Trame(pas), "A", 5);
            ((double U, double V) cible, string motifDecide) = CibleDeA5(p, pas - 1);
            // La Décision reconstruite donne le motif que le journal porte (A5 n'est pas envoyé : la Physique ne le change pas).
            Assert.Equal(motif, motifDecide);
            if (pas == 2)
            {
                Assert.NotEqual(DecisionDesJoueurs.MotifCouverture, motif);
                continue;
            }
            // Pendant le vol : couverture (R112), ou preneur de B9 (motif marquage), jamais autre chose.
            Assert.True(motif == DecisionDesJoueurs.MotifCouverture || motif == DecisionDesJoueurs.MotifMarquage, $"pas {pas} : A5 a le motif {motif}");
            if (motif != DecisionDesJoueurs.MotifCouverture) continue;
            double dB = DistanceDuBallonAuBut(p.Photos[pas - 1]);
            if (dB > 25.0)
            {
                // R79, T0 = la place visée que A4 a quittée (il est posté : son poste) ; T = la cible de A5 sans R112 (marquage de B9).
                ((double U, double V) t, _) = CibleDeA5(p, pas - 1, sansCouverture: true);
                (double U, double V) attendue = (t.U + 0.5 * (9.39 - t.U), t.V + 0.5 * (3.48 - t.V));
                Proche(attendue, cible, 1e-9, $"pas {pas}, hors zone : cible de A5 (R79)");
                horsZone++;
            }
            else if (dB <= 22.0)
            {
                // h = 1 (ballon entré de « axe.marge_entree » = 3 m) : K en entier.
                Proche(k, cible, 1e-9, $"pas {pas}, dans la zone : cible de A5 (R101 avec A)");
                distancesAK.Add(Distance(UV(J(p.Trame(pas), "A", 5).Position), k));
                dansLaZone++;
            }
        }
        Assert.True(horsZone > 0, "A5 ne couvre jamais hors de la zone (R79)");
        Assert.True(dansLaZone > 0, "A5 ne couvre jamais dans la zone (R101 avec le point de tête)");
        // Il se rapproche de K : plus près à la dernière couverture qu'à la première (vitesse de départ comprise).
        Assert.True(distancesAK[^1] < distancesAK[0] - 0.5, $"A5 ne se rapproche pas de K : {distancesAK[0]} puis {distancesAK[^1]} m");

        // La couverture cesse avec le ballon disputé : vidé au pas de la tête, plus aucune couverture de A5 ensuite.
        Assert.Null(p.Photos[tete].BallonDispute);
        for (long pas = tete + 1; pas <= tete + 10; pas++)
            Assert.NotEqual(DecisionDesJoueurs.MotifCouverture, Motif(p.Trame(pas), "A", 5));

        // R112 éteinte : A5 ne couvre jamais pendant le vol ; la tête de A4 ne change pas.
        Partie sans = Jouer("s58", sansCouverture: true);
        for (long pas = 1; pas <= tete; pas++)
            Assert.NotEqual(DecisionDesJoueurs.MotifCouverture, Motif(sans.Trame(pas), "A", 5));
        Assert.Contains(sans.Lignes.OfType<Evenement>(), e => e.Genre == "tete" && e.Pas == tete && e.Equipe == "A" && e.Joueur == 4);
    }

    [Fact(DisplayName = "R112, S35 (passe lobée de 45 m de A7 vers A10, ballon disputé) : seule l'équipe SANS ballon couvre son envoyé ; pendant le vol, B5 porte le motif couverture (il couvre B4, qui va au duel) et aucun joueur de A (en possession) ne le porte ; R112 éteinte, personne ne couvre pendant le vol ; le duel du pas 29 ne change pas")]
    public void S35_SeuleLEquipeSansBallonCouvre()
    {
        foreach (bool sansCouverture in new[] { false, true })
        {
            Partie p = Jouer("s35", sansCouverture);
            Evenement duel = p.Lignes.OfType<Evenement>().Single(e => e.Genre == "duel");
            Assert.Equal(29L, duel.Pas);
            Assert.Equal(4, p.Photos[duel.Pas - 1].BallonDispute!.De("B").Numero);
            var couvreurs = new HashSet<string>();
            for (long pas = 1; pas <= duel.Pas; pas++)
            {
                Trame t = p.Trame(pas);
                foreach (JoueurDeTrame j in t.JoueursA) Assert.NotEqual(DecisionDesJoueurs.MotifCouverture, Motif(t, "A", j.Numero));
                foreach (JoueurDeTrame j in t.JoueursB)
                    if (Motif(t, "B", j.Numero) == DecisionDesJoueurs.MotifCouverture) couvreurs.Add($"B{j.Numero}");
            }
            if (sansCouverture) Assert.Empty(couvreurs);
            else Assert.Equal(new[] { "B5" }, couvreurs.ToArray());
        }
    }
}
