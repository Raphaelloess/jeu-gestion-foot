using Jeu.Commande;
using Jeu.Match.Agents;
using Jeu.Match.Agents.Decision;
using Jeu.Match.Agents.Etat;
using Jeu.Match.Agents.Physique;
using Jeu.Match.Contrat;
using Jeu.Noyau;
using Xunit;

namespace Jeu.Tests.Agents;

/// <summary>
/// Tâche 1.4c2 : le premier match complet du moteur à agents. La mise en place de chaque période (R5),
/// la fin des périodes et du match (R4), ce que la Décision oublie à la mi-temps, le garde-fou, le poids
/// du journal et les empreintes de référence (tests/references/empreintes-agents.json).
/// Le match de la graine 42 est joué une seule fois pour tous les tests de ce fichier.
/// </summary>
public class TestsDuMatchComplet
{
    private const long Graine = 42;

    private static MoteurAgents Moteur(IDecision? decision = null) => new(Moteurs.ReglagesTactiquesNonLus, decision);

    private static EntreeDuMatch Entree(long graine = Graine) => PreparationDuMatch.Preparer(Depot.Racine, "agents", "base").Entree(graine, true);

    private static readonly Lazy<List<LigneDuJournal>> Match42 =
        new(() => JournalDuMatch.Jouer(Moteur(), Entree()).Select(l => l.Ligne).ToList());

    private static Evenement[] Evenements() => Match42.Value.OfType<Evenement>().ToArray();
    private static Trame[] Trames() => Match42.Value.OfType<Trame>().ToArray();
    private static string Champ(Evenement e, string nom) => e.ChampPropre(nom)?.EnJson() ?? "(absent)";
    private static string EtatDuBallon(Trame t) => t.Ballon.ChampsAjoutes[0].Valeur.EnTexte();
    private static double Reglage(string nom) => Entree().ReglagesMoteur.Demander(nom);

    private static (long Pas, int Sens, string Engagement)[] Ouvertures() =>
        Evenements().Where(e => e.Genre == "debut_de_periode")
            .Select(e => (e.Pas, (int)e.ChampPropre("sens")!.Chercher("A")!.EnEntier(), e.ChampPropre("engagement")!.EnTexte())).ToArray();

    // ------------------------------------------------------------------ R4 : deux périodes, puis la fin

    [Fact(DisplayName = "R4 (1.4c2) : un match complet a deux périodes ; chacune s'arrête au pas où son ballon en jeu atteint « match.jeu_effectif_par_periode », compté sur les trames ; le match s'arrête au « fin_de_periode » de la seconde")]
    public void R4_DeuxPeriodesPuisLaFin()
    {
        Evenement[] e = Evenements();
        Trame[] t = Trames();
        long[] debuts = e.Where(x => x.Genre == "debut_de_periode").Select(x => x.Pas).ToArray();
        Evenement[] fins = e.Where(x => x.Genre == "fin_de_periode").ToArray();
        Assert.Equal(2, debuts.Length);
        Assert.Equal(new[] { "periode_1", "periode_2" }, fins.Select(x => x.Issue));
        Assert.Equal(0L, debuts[0]);

        // Une trame par pas, du pas 0 au dernier, sans trou : le pas d'ouverture de la seconde période a la sienne.
        Assert.Equal(Enumerable.Range(0, t.Length).Select(i => (long)i), t.Select(x => x.Pas));
        var fin = (Fin)Match42.Value[^1];
        Assert.Equal(fins[1].Pas, fin.Pas);
        Assert.Equal(fins[1].Pas, t[^1].Pas);
        Assert.Same(fins[1], e[^1]);

        long attendu = (long)Reglage("match.jeu_effectif_par_periode");
        for (int p = 0; p < 2; p++)
        {
            // R4 : un pas joué compte quand l'état du ballon de la trame précédente est « tenu » ou « libre ».
            long compte = 0;
            for (long pas = debuts[p] + 1; pas <= fins[p].Pas; pas++)
                if (EtatDuBallon(t[pas - 1]) is "tenu" or "libre") compte++;
            Assert.Equal(attendu, compte);
            // La période ne dure pas un pas de plus : au pas d'avant, le compte n'y était pas encore.
            Assert.Contains(EtatDuBallon(t[fins[p].Pas - 1]), new[] { "tenu", "libre" });
            Assert.Equal("mort", EtatDuBallon(t[fins[p].Pas]));
        }
        Assert.DoesNotContain(e, x => x.Genre == PhysiqueDuPas.GenreAnomalie);
    }

    // ------------------------------------------------------------------ R5 : la mise en place d'une période

    [Fact(DisplayName = "R5 (1.4c2) : le pas d'ouverture de la seconde période est le pas qui suit le « fin_de_periode » de la première ; aux deux ouvertures, quatre lignes au même pas, dans l'ordre « debut_de_periode », « possession », « phase », « remise_en_jeu » ; A engage et attaque à droite, puis B engage et A attaque à gauche")]
    public void R5_LesQuatreLignesDeLOuverture()
    {
        Evenement[] e = Evenements();
        var ouvertures = Ouvertures();
        long finDeLaPremiere = e.First(x => x.Genre == "fin_de_periode").Pas;
        Assert.Equal(new[] { (0L, +1, "A"), (finDeLaPremiere + 1, -1, "B") }, ouvertures);

        foreach ((long pas, int sens, string engagement) in ouvertures)
        {
            Evenement[] auPas = e.Where(x => x.Pas == pas).ToArray();
            Assert.Equal(new[] { "debut_de_periode", "possession", "phase", "remise_en_jeu" }, auPas.Select(x => x.Genre));
            Assert.Equal($"{{\"A\":{sens},\"B\":{-sens}}}", Champ(auPas[0], "sens"));
            Assert.Equal((engagement, "remise", "null"), (auPas[1].Equipe, auPas[1].Issue, Champ(auPas[1], "perdue_par")));
            // R18 : le ballon est mort au moment de la ligne « phase » ; la phase qui suit la remise est écrite au premier pas joué.
            Assert.Equal((engagement, DecisionDesJoueurs.PhaseArretee, new PointCm(0, 0)), (auPas[2].Equipe, auPas[2].Issue, auPas[2].Position!.Value));
            Assert.Equal((engagement, "jouee", "\"coup_d_envoi\""), (auPas[3].Equipe, auPas[3].Issue, Champ(auPas[3], "sorte")));
            Evenement suivante = e.First(x => x.Genre == "phase" && x.Pas > pas);
            Assert.Equal((pas + 1, engagement, DecisionDesJoueurs.PhaseAttaquePlacee), (suivante.Pas, suivante.Equipe, suivante.Issue));

            // La première passe de la période est le coup d'envoi (V de R5), frappée au premier pas joué.
            Evenement passe = e.Where(x => x.Genre == "passe" && x.Pas > pas).OrderBy(x => x.Pas).First();
            Assert.Equal((pas + 1, engagement, auPas[3].Joueur, "\"coup_d_envoi\""), (passe.Pas, passe.Equipe, passe.Joueur, Champ(passe, "remise")));
        }
    }

    [Fact(DisplayName = "R5 (1.4c2) : au pas d'ouverture de chaque période, les vingt-deux joueurs sont posés d'office, chacun dans son camp ; le tireur au centre, ballon tenu ; l'équipe qui n'engage pas à « remise.distance_adverse » au moins du ballon ; chaque gardien sur sa cible de R68 ; rien n'est joué à ce pas (aucun motif, aucun geste)")]
    public void R5_VingtDeuxJoueursPosesDansLeurCamp()
    {
        Trame[] t = Trames();
        Evenement[] e = Evenements();
        long distanceAdverseCm = (long)(Reglage("remise.distance_adverse") * 100.0);
        long avanceeCm = (long)(Reglage("gardien_provisoire.avancee") * 100.0);
        foreach ((long pas, int sensDeA, string engagement) in Ouvertures())
        {
            Trame trame = t[pas];
            int tireur = e.Single(x => x.Pas == pas && x.Genre == "remise_en_jeu").Joueur!.Value;
            Assert.Equal(("tenu", new PointCm(0, 0), $"{{\"equipe\":\"{engagement}\",\"numero\":{tireur}}}"),
                (EtatDuBallon(trame), trame.Ballon.Position, trame.Ballon.ChampsAjoutes[1].Valeur.EnJson()));
            foreach ((string equipe, IReadOnlyList<JoueurDeTrame> joueurs, int sens) in new[] { ("A", trame.JoueursA, sensDeA), ("B", trame.JoueursB, -sensDeA) })
            {
                Assert.Equal(11, joueurs.Count);
                foreach (JoueurDeTrame j in joueurs)
                {
                    // Dans son camp : du côté de son propre but, la ligne médiane comprise.
                    Assert.True(sens * j.Position.X <= 0, $"Pas {pas} : {equipe}{j.Numero} est en x = {j.Position.X} cm, hors de son camp (sens {sens}).");
                    Assert.Equal("null null", j.ChampsAjoutes[0].Valeur.EnJson() + " " + j.ChampsAjoutes[1].Valeur.EnJson());
                    bool gardien = j.Numero == 1;
                    if (gardien)
                        // R68, ballon au centre : sur l'axe, à « gardien_provisoire.avancee » du centre de son but.
                        Assert.Equal(new PointCm(-sens * (5250 - avanceeCm), 0), j.Position);
                    else if (equipe == engagement && j.Numero == tireur)
                        Assert.Equal(new PointCm(0, 0), j.Position);
                    else if (equipe != engagement)
                        Assert.True(j.Position.X * j.Position.X + j.Position.Y * j.Position.Y >= distanceAdverseCm * distanceAdverseCm - 2 * distanceAdverseCm,
                            $"Pas {pas} : {equipe}{j.Numero} est à moins de {distanceAdverseCm} cm du ballon.");
                }
            }
            // Le tireur est le joueur de champ de l'équipe qui engage le plus près du centre : aucun autre n'y est.
            Assert.Single((engagement == "A" ? trame.JoueursA : trame.JoueursB), j => j.Position == new PointCm(0, 0));
            // Immobiles : la trame du premier pas joué ne déplace que ceux qui partent, personne n'avait d'élan.
        }
    }

    [Fact(DisplayName = "R5 (1.4c2) : la mise en place de la seconde période ne garde rien de la fin de la première : les équipes échangent exactement leurs places du pas 0 (mêmes tactiques des deux côtés), au centimètre")]
    public void R5_LaSecondePeriodeNeGardeRienDeLaPremiere()
    {
        Trame[] t = Trames();
        var ouvertures = Ouvertures();
        Trame premiere = t[ouvertures[0].Pas], seconde = t[ouvertures[1].Pas], finDePremiere = t[ouvertures[1].Pas - 1];
        Assert.Equal(premiere.JoueursA.Select(j => (j.Numero, j.Position)), seconde.JoueursB.Select(j => (j.Numero, j.Position)));
        Assert.Equal(premiere.JoueursB.Select(j => (j.Numero, j.Position)), seconde.JoueursA.Select(j => (j.Numero, j.Position)));
        // Et ce n'est pas un hasard de positions : à la fin de la première période, ils étaient ailleurs.
        Assert.NotEqual(finDePremiere.JoueursA.Select(j => j.Position), seconde.JoueursA.Select(j => j.Position));
    }

    // ------------------------------------------------------------------ la Décision à la mi-temps (demande du CTO)

    private static DecisionDesJoueurs Decision(EntreeDuMatch entree) =>
        new(new LecteurDeReglages(entree.ReglagesMoteur), 105.0, 68.0,
            new[] { new EquipeDeDecision("A", entree.Equipes.A.Tactique), new EquipeDeDecision("B", entree.Equipes.B.Tactique) },
            Array.Empty<PosteImpose>());

    /// <summary>Les paramètres d'un geste, nombres réels compris, pour les comparer.</summary>
    private static string EnClair(Valeur? v) => v == null ? "(rien)" : v.Sorte switch
    {
        SorteDeValeur.Objet => "{" + string.Join(",", v.Champs.Select(c => c.Nom + ":" + EnClair(c.Valeur))) + "}",
        SorteDeValeur.Liste => "[" + string.Join(",", v.Elements.Select(EnClair)) + "]",
        SorteDeValeur.Reel => v.EnReel().ToString("R", System.Globalization.CultureInfo.InvariantCulture),
        _ => v.EnJson(),
    };

    /// <summary>Vingt-deux joueurs éparpillés, comme à la fin d'une période.</summary>
    private static EtatDuMatch EtatEparpille(EntreeDuMatch entree)
    {
        EtatDuMatch etat = MiseEnPlace.PourUnMatch(entree);
        for (int i = 0; i < etat.Joueurs.Count; i++)
        {
            etat.Joueurs[i].X = -48.0 + 4.3 * i;
            etat.Joueurs[i].Y = -30.0 + 2.7 * ((i * 7) % 22);
        }
        return etat;
    }

    [Fact(DisplayName = "1.4c2, mi-temps : à l'ouverture de la seconde période, la Décision ne garde ni la phase ni la possession de la première. Une Décision qui a vécu une première période (B en relance, puis ballon mort de fin de période) annonce et décide exactement comme une Décision neuve ; sans l'ouverture, elle n'annoncerait rien")]
    public void MiTemps_LaDecisionOublieLaPremierePeriode()
    {
        EntreeDuMatch entree = Entree();
        EtatDuMatch etat = EtatEparpille(entree);
        JoueurSurLeTerrain b4 = etat.Joueurs.Single(j => j.Equipe == "B" && j.Numero == 4);
        JoueurSurLeTerrain b8 = etat.Joueurs.Single(j => j.Equipe == "B" && j.Numero == 8);

        // Fin de première période : B a le ballon devant son but (x = +45 quand B attaque à gauche), donc en relance.
        PhotoDeLInstant base1 = etat.Photographier();
        PhotoDeLInstant enRelance = base1 with { Ballon = new BallonVu("tenu", "B", 4, 45.0, 3.0, 0, 0, 0, 0), Possession = "B", SensDeA = +1, Periode = 1 };
        PhotoDeLInstant finie = enRelance with { Pas = 1, Ballon = new BallonVu("mort", null, null, 45.0, 3.0, 0, 0, 0, 0), PeriodeFinie = true };
        // Coup d'envoi de la seconde : B engage, et attaque maintenant à droite (le sens de A vaut −1 dans la photo).
        PhotoDeLInstant coupDEnvoi = base1 with
        {
            Pas = 2, Periode = 2, SensDeA = -1, PeriodeFinie = false, Possession = "B",
            Ballon = new BallonVu("mort", null, null, 0, 0, 0, 0, 0, 0),
            RemiseAttendue = new RemiseVue("coup_d_envoi", "B", 0, 0, 2, null),
        };
        PhotoDeLInstant premierPasJoue = coupDEnvoi with
        {
            Ballon = new BallonVu("tenu", "B", 8, 0, 0, 0, 0, 0, 0), RemiseAttendue = null,
            RemiseAJouer = new RemiseAJouerVue("coup_d_envoi", "B", 8), Obtention = new ObtentionVue(2, 0, 0),
        };
        _ = b4; _ = b8;

        DecisionDesJoueurs Usee()
        {
            DecisionDesJoueurs d = Decision(entree);
            Assert.Equal(new AnnonceDePhase("B", DecisionDesJoueurs.PhaseRelance), d.Preparer(enRelance));
            Assert.Null(d.Preparer(finie));
            Assert.Equal(new AnnonceDePhase("B", DecisionDesJoueurs.PhaseRelance), d.PhaseEnCours);
            return d;
        }

        // Le témoin : sans l'ouverture, la Décision usée croit continuer la phase arrêtée de B et n'annonce rien.
        Assert.Null(Usee().Preparer(coupDEnvoi));

        DecisionDesJoueurs usee = Usee(), neuve = Decision(entree);
        foreach (DecisionDesJoueurs d in new[] { usee, neuve })
        {
            Assert.Equal(new AnnonceDePhase("B", DecisionDesJoueurs.PhaseArretee), d.OuvrirLaPeriode(coupDEnvoi));
            // La phase qui suivra la remise est celle d'un ballon au centre, pas la relance de la première période.
            Assert.Equal(new AnnonceDePhase("B", DecisionDesJoueurs.PhaseAttaquePlacee), d.PhaseEnCours);
            // La photo du premier pas joué porte le même numéro de pas que l'ouverture : elle est quand même préparée.
            Assert.Equal(new AnnonceDePhase("B", DecisionDesJoueurs.PhaseAttaquePlacee), d.Preparer(premierPasJoue));
        }
        Hasard fluxUsee = Hasard.Flux(Graine, MoteurAgents.FluxDecision), fluxNeuve = Hasard.Flux(Graine, MoteurAgents.FluxDecision);
        foreach (JoueurVu j in premierPasJoue.Joueurs)
        {
            Intention a = usee.Decider(premierPasJoue, j, fluxUsee), b = neuve.Decider(premierPasJoue, j, fluxNeuve);
            Assert.Equal(a.Deplacement, b.Deplacement);
            Assert.Equal((a.Geste?.Nom, EnClair(a.Geste?.Parametres)), (b.Geste?.Nom, EnClair(b.Geste?.Parametres)));
        }
        // Le tireur joue sa remise aussitôt (R50) : il y a bien eu une décision de porteur à comparer.
        Assert.Equal("PASSER", neuve.Decider(premierPasJoue, premierPasJoue.Joueurs.Single(j => j.Equipe == "B" && j.Numero == 8), Hasard.Flux(Graine, MoteurAgents.FluxDecision)).Geste?.Nom);
    }

    [Fact(DisplayName = "1.4c2, mi-temps : la Décision lit le sens dans la photo. Même photo de coup d'envoi, sens de A inversé : les positions visées de l'équipe sans ballon sont exactement de l'autre côté (x et y opposés), gardien et défenseurs devant leur propre but")]
    public void MiTemps_LeSensSeLitDansLaPhoto()
    {
        EntreeDuMatch entree = Entree();
        DecisionDesJoueurs d = Decision(entree);
        PhotoDeLInstant seconde = EtatEparpille(entree).Photographier() with
        {
            Periode = 2, SensDeA = -1, Possession = "B",
            Ballon = new BallonVu("mort", null, null, 0, 0, 0, 0, 0, 0),
            RemiseAttendue = new RemiseVue("coup_d_envoi", "B", 0, 0, 0, null),
        };
        PhotoDeLInstant commeEnPremiere = seconde with { SensDeA = +1 };
        var enSeconde = d.PositionsVisees(seconde);
        var enPremiere = d.PositionsVisees(commeEnPremiere);
        int vus = 0;
        for (int i = 0; i < seconde.Joueurs.Count; i++)
        {
            if (seconde.Joueurs[i].Equipe != "A") continue;
            (double x2, double y2) = enSeconde[i]!.Value;
            (double x1, double y1) = enPremiere[i]!.Value;
            Assert.Equal((Geometrie.EnCentimetres(-x1, -y1)), Geometrie.EnCentimetres(x2, y2));
            // En seconde période, A défend le but de droite : son gardien et ses quatre défenseurs visent x > 0
            // (ses attaquants, sans ballon, peuvent viser au-delà de la ligne médiane ; R66 les ramènera).
            if (seconde.Joueurs[i].Numero <= 5) Assert.True(x2 > 0.0 && x1 < 0.0, $"A{seconde.Joueurs[i].Numero} vise x = {x2} en seconde période.");
            vus++;
        }
        Assert.Equal(11, vus);
    }

    // ------------------------------------------------------------------ R66 rendue appelable (point 1 du détail)

    [Fact(DisplayName = "R66 (1.4c2) : la cible de coup d'envoi, calcul de la Physique appelé par la boucle : ramenée dans son camp ; repoussée à « engagement.rayon_rond » du centre (R5, R95 ; « remise.distance_adverse » avant le 2026-12-11) pour l'équipe qui n'engage pas seulement ; cible sur le ballon : recul vers son but ; le tireur est choisi sur les cibles, le plus petit numéro à égalité")]
    public void R66_CibleDeCoupDEnvoi()
    {
        EntreeDuMatch entree = Entree();
        var physique = new PhysiqueDuPas(new LecteurDeReglages(entree.ReglagesMoteur));
        double d = Reglage("engagement.rayon_rond");
        Assert.Equal(9.15, d);
        // Période 1 : A engage et attaque vers les x croissants ; son camp est x ≤ 0.
        Assert.Equal((0.0, 12.0), physique.CibleDeCoupDEnvoi(1, "A", 14.0, 12.0));
        Assert.Equal((-3.0, 1.0), physique.CibleDeCoupDEnvoi(1, "A", -3.0, 1.0));
        Assert.Equal((20.0, 5.0), physique.CibleDeCoupDEnvoi(1, "B", 20.0, 5.0));
        Assert.Equal((d, 0.0), physique.CibleDeCoupDEnvoi(1, "B", 3.0, 0.0));
        Assert.Equal((0.0, -d), physique.CibleDeCoupDEnvoi(1, "B", -6.0, -4.0));
        Assert.Equal((d, 0.0), physique.CibleDeCoupDEnvoi(1, "B", 0.0, 0.0));
        // Période 2 : les côtés et l'engagement sont échangés.
        Assert.Equal((0.0, 12.0), physique.CibleDeCoupDEnvoi(2, "B", 14.0, 12.0));
        Assert.Equal((d, 0.0), physique.CibleDeCoupDEnvoi(2, "A", 3.0, 0.0));
        // L'équipe qui engage n'est pas repoussée, même tout près du ballon.
        Assert.Equal((-3.0, 0.0), physique.CibleDeCoupDEnvoi(1, "A", -3.0, 0.0));
        Assert.Equal((-3.0, 0.0), physique.CibleDeCoupDEnvoi(2, "B", -3.0, 0.0));

        EtatDuMatch etat = MiseEnPlace.PourUnMatch(entree);
        JoueurSurLeTerrain J(string equipe, int numero) => etat.Joueurs.Single(j => j.Equipe == equipe && j.Numero == numero);
        // Dans l'ordre de l'état (A puis B, numéros croissants), comme la boucle les donne. Le gardien, même sur le centre, n'engage pas.
        var cibles = new[] { (J("A", 1), 0.0, 0.0), (J("A", 7), 0.0, -5.0), (J("A", 9), 0.0, 5.0), (J("A", 10), -8.0, 0.0), (J("B", 8), 0.0, 1.0) };
        Assert.Same(J("A", 7), PhysiqueDuPas.TireurDuCoupDEnvoi(1, cibles));
        Assert.Same(J("B", 8), PhysiqueDuPas.TireurDuCoupDEnvoi(2, cibles));
    }

    // ------------------------------------------------------------------ refus et garde-fou

    [Fact(DisplayName = "1.4c2, refus : les interventions en cours de match restent refusées ; une équipe sans composition, ou un terrain qui n'est pas celui des photos, arrêtent le match avant la moindre ligne, en français")]
    public void Refus()
    {
        EntreeDuMatch entree = Entree();
        ErreurDEntree e = Assert.Throws<ErreurDEntree>(() => JournalDuMatch.Jouer(Moteur(), entree with { Interventions = new[] { Valeur.ObjetVide } }).ToList());
        Assert.Contains("ne connaît pas encore les interventions en cours de match", e.Message);

        var sansComposition = entree with { Equipes = new EquipesDuMatch(entree.Equipes.A with { Composition = null }, entree.Equipes.B) };
        e = Assert.Throws<ErreurDEntree>(() => JournalDuMatch.Jouer(Moteur(), sansComposition).ToList());
        Assert.Contains("L'équipe A (« Équipe A ») n'a pas de composition de onze joueurs", e.Message);
        Assert.Contains("donnees/equipes/", e.Message);

        var gardienAilleurs = entree with { Equipes = new EquipesDuMatch(entree.Equipes.A, entree.Equipes.B with { Composition = new[] { 2, 1, 3, 4, 5, 6, 7, 8, 9, 10, 11 } }) };
        e = Assert.Throws<ErreurDEntree>(() => JournalDuMatch.Jouer(Moteur(), gardienAilleurs).ToList());
        Assert.Contains("La composition de l'équipe B (« Équipe B ») met le numéro 2 à l'emplacement 1", e.Message);

        var petitTerrain = entree with { Conditions = new ConditionsDuMatch(new Terrain(10000, 6400), entree.Conditions.Autres) };
        e = Assert.Throws<ErreurDEntree>(() => JournalDuMatch.Jouer(Moteur(), petitTerrain).ToList());
        Assert.Contains("ne joue un match que sur le terrain entier", e.Message);
        Assert.Contains("\"longueur\": 105, \"largeur\": 68", e.Message);
    }

    /// <summary>Une Décision qui casse le match exprès : le tireur du coup d'envoi dégage en touche, puis plus personne ne décide rien.</summary>
    private sealed class DecisionQuiAbandonne : IDecision
    {
        public Intention Decider(PhotoDeLInstant photo, JoueurVu joueur, Hasard flux) =>
            photo.Pas == 0 && photo.EstPorteur(joueur)
                ? new Intention(new Deplacement(joueur.X, joueur.Y, 0.0, null),
                    new Geste("DEGAGER", Valeur.Objet(new[] { new Champ("direction", Valeur.Liste(new[] { Valeur.Reel(0.0), Valeur.Reel(1.0) })) })))
                : Intention.NeRienFaire(joueur);
    }

    [Fact(DisplayName = "1.4c2, garde-fou : si le ballon ne revient plus en jeu (ici une Décision d'essai : dégagement en touche, puis plus personne ne décide), le moteur s'arrête au plafond de pas de la période par une erreur en français qui dit le pas et l'état du ballon")]
    public void GardeFou_PlafondDePasParPeriode()
    {
        long lignes = 0;
        ErreurDEntree e = Assert.Throws<ErreurDEntree>(() =>
        {
            foreach (LigneDuJournal _ in Moteur(new DecisionQuiAbandonne()).Jouer(Entree())) lignes++;
        });
        Assert.Contains($"la période 1 dure depuis plus de {MoteurAgents.PlafondDePasParPeriode} pas (six heures) sans finir", e.Message);
        Assert.Contains($"Au pas {MoteurAgents.PlafondDePasParPeriode}, le ballon est « mort »", e.Message);
        Assert.Contains("la graine 42", e.Message);
        Assert.Contains("donne-le au CEO", e.Message);
        // Le plafond est bien au-dessus d'une période saine : celle de la graine 42 en est à moins du huitième.
        Assert.True(lignes > MoteurAgents.PlafondDePasParPeriode);
        Assert.True(Ouvertures()[1].Pas * 8 < MoteurAgents.PlafondDePasParPeriode);
    }

    // ------------------------------------------------------------------ références, rejeu, poids

    /// <summary>Un fichier qui ne garde rien : il compte les octets qu'on lui écrit.</summary>
    private sealed class CompteurDOctets : Stream
    {
        public long Octets { get; private set; }
        public override bool CanRead => false;
        public override bool CanSeek => false;
        public override bool CanWrite => true;
        public override long Length => Octets;
        public override long Position { get => Octets; set => throw new NotSupportedException(); }
        public override void Flush() { }
        public override int Read(byte[] buffer, int offset, int count) => throw new NotSupportedException();
        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
        public override void SetLength(long value) => throw new NotSupportedException();
        public override void Write(byte[] buffer, int offset, int count) => Octets += count;
        public override void Write(ReadOnlySpan<byte> buffer) => Octets += buffer.Length;
    }

    private static Valeur Reference() => Valeur.LireJson(File.ReadAllText(Depot.Chemin("tests", "references", "empreintes-agents.json")));

    [Fact(DisplayName = "Références agents (1.4c2) : moteur, version, scénario et fichiers d'entrée sont ceux des références ; le fichier par défaut du dépôt nomme ce moteur et ce scénario")]
    public void References_LesEntrees()
    {
        Valeur reference = Reference();
        PreparationDuMatch parDefaut = PreparationDuMatch.Preparer(Depot.Racine, null, null);
        Assert.Equal((reference.Chercher("moteur")!.EnTexte(), reference.Chercher("scenario")!.EnTexte()), (parDefaut.Moteur.Nom, parDefaut.Scenario));
        Assert.Equal(reference.Chercher("version_du_moteur")!.EnEntier(), parDefaut.Moteur.Version);
        EmpreintesDEntete calculees = EmpreintesDesEntrees.Calculer(parDefaut.Entree(Graine, true));
        Valeur attendues = reference.Chercher("empreintes_des_entrees")!;
        foreach ((string nom, string fichier, string calculee) in new[]
        {
            ("reglages", "donnees/reglages/agents.json", calculees.Reglages),
            ("equipes", "donnees/equipes/equipe-a.json ou equipe-b.json", calculees.Equipes),
            ("tactiques", "donnees/tactiques/base-442.json", calculees.Tactiques),
            ("conditions", "donnees/scenarios/base.json (le terrain)", calculees.Conditions),
        })
            Assert.True(attendues.Chercher(nom)!.EnTexte() == calculee,
                "Les fichiers de données du moteur agents ont été modifiés depuis l'enregistrement des références (tests/references/empreintes-agents.json). " +
                $"Fichier : {fichier}. Empreinte des {nom} attendue : {attendues.Chercher(nom)!.EnTexte()} ; obtenue : {calculee}. " +
                "Si le changement est voulu (un réglage, une tactique), la tâche le dit dans son rapport et donne les nouvelles empreintes.");
    }

    [Theory(DisplayName = "Références agents (1.4c2) : l'empreinte du match complet de la graine est retrouvée, caractère pour caractère, et son journal pèse moins de 150 Mo")]
    [InlineData(1L)]
    [InlineData(42L)]
    [InlineData(43L)]
    [InlineData(2026L)]
    public void References_EmpreinteEtPoids(long graine)
    {
        string attendue = Reference().Chercher("graines")!.Chercher(graine.ToString(System.Globalization.CultureInfo.InvariantCulture))!.EnTexte();
        var compteur = new CompteurDOctets();
        EntreeDuMatch entree = Entree(graine);
        Fin fin = JournalDuMatch.Enregistrer(JournalDuMatch.Jouer(Moteur(), entree), compteur, entree.Options);
        Assert.True(attendue == fin.Empreinte,
            $"Graine {graine} : empreinte de référence {attendue} (créée sous Linux), empreinte obtenue sur cette machine {fin.Empreinte}. " +
            "Si les fichiers de données sont ceux des références (test « Références agents : … fichiers d'entrée »), c'est le code ou la machine qui donne un autre match. " +
            "Copie ce message et donne-le au CEO.");
        // Plan technique, « Le poids » : 150 Mo au plus pour le journal d'un match complet, positions comprises.
        Assert.True(compteur.Octets > 1_000_000, $"Le journal ne pèse que {compteur.Octets} octets : les positions n'y sont pas.");
        Assert.True(compteur.Octets < 150_000_000, $"Le journal du match de la graine {graine} pèse {compteur.Octets} octets : plus que le plafond de 150 Mo.");
    }

    [Fact(DisplayName = "Rejeu (1.4c2) : la même graine rejouée donne le même match, ligne pour ligne ; l'option « sans positions » ne change pas l'empreinte")]
    public void Rejeu()
    {
        string[] premier = JournalDuMatch.Jouer(Moteur(), Entree()).Select(l => l.Texte).ToArray();
        string[] second = JournalDuMatch.Jouer(Moteur(), Entree()).Select(l => l.Texte).ToArray();
        Assert.Equal(premier.Length, second.Length);
        for (int i = 0; i < premier.Length; i++)
            if (premier[i] != second[i]) Assert.Fail($"Ligne {i + 1} différente entre deux matchs de la même graine :\n{premier[i]}\n{second[i]}");
        EntreeDuMatch sansPositions = Entree() with { Options = new OptionsDuMatch(false) };
        Assert.Equal(((Fin)Match42.Value[^1]).Empreinte, JournalDuMatch.Derouler(JournalDuMatch.Jouer(Moteur(), sansPositions)).Empreinte);
    }
}
