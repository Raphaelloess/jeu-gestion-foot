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
/// Tâche 1.1 : l'état du match, la liste d'actions, la boucle « décision, impositions, physique », le
/// moteur « agents » version 1 et la situation « immobile ». La version 1 ne sait rien faire bouger :
/// ces tests vérifient qu'elle laisse immobile ce qui l'est, qu'elle refuse et compte une action
/// impossible, et qu'elle refuse en français ce qui n'est pas encore construit.
/// </summary>
public class TestsDuMoteurAgents
{
    private static Jeu.Match.Agents.MoteurAgents Moteur(IDecision? decision = null) =>
        new(Moteurs.ReglagesTactiquesNonLus, decision);

    private static (EntreeDuMatch Entree, SituationLue Situation) Situation(string racine, string nom, long graine, IMoteurDeMatch moteur)
    {
        var donnees = new DonneesDuJeu(racine);
        SituationLue s = donnees.LireSituation(nom);
        return (CommandeSituation.Entree(donnees, moteur, s, graine), s);
    }

    private static List<LigneDuJournal> Jouer(IMoteurDeMatch moteur, EntreeDuMatch entree) =>
        JournalDuMatch.Jouer(moteur, entree).Select(l => l.Ligne).ToList();

    private static string Texte(Valeur? v) => v == null ? "(absent)" : v.EnJson();

    /// <summary>Une copie des données où certains joueurs d'« immobile » ne sont plus figés.</summary>
    private static string ImmobileAvec(params (string Equipe, int Numero, string Statut)[] changements)
    {
        string racine = Depot.CopieDesDonnees();
        // Tâche 1.4a : un ballon libre à l'arrêt attire désormais le joueur le plus proche qui décide (R57). Ces
        // tests ne portent pas sur le ballon : il est donné à B11, figé, pour que rien d'autre ne se passe.
        Depot.Remplacer(racine, "donnees/situations/immobile.json",
            "\"ballon\": { \"etat\": \"libre\", \"porteur\": null, \"position\": [52.5, 0],",
            "\"ballon\": { \"etat\": \"tenu\", \"porteur\": { \"equipe\": \"B\", \"numero\": 11 }, \"position\": null,");
        foreach (var (equipe, numero, statut) in changements)
            Depot.Remplacer(racine, "donnees/situations/immobile.json",
                $"{{ \"equipe\": \"{equipe}\", \"numero\": {numero}, \"statut\": \"fige\"",
                $"{{ \"equipe\": \"{equipe}\", \"numero\": {numero}, \"statut\": \"{statut}\"");
        return racine;
    }

    /// <summary>Une Décision d'essai : rend, pour chaque joueur interrogé, l'intention que le test lui donne, et note ce qu'elle a reçu.</summary>
    private sealed class DecisionDEssai : IDecision
    {
        private readonly Func<JoueurVu, Intention> _intention;
        public readonly List<(long Pas, PhotoDeLInstant Photo, string Joueur, Hasard Flux, double Tirage)> Appels = new();
        public bool Tirer { get; init; }

        public DecisionDEssai(Func<JoueurVu, Intention> intention) { _intention = intention; }

        public Intention Decider(PhotoDeLInstant photo, JoueurVu joueur, Hasard flux)
        {
            Appels.Add((photo.Pas, photo, joueur.Equipe + joueur.Numero, flux, Tirer ? flux.Unite() : double.NaN));
            return _intention(joueur);
        }
    }

    private static Intention Rester(JoueurVu j, string? motif = "placement", Geste? geste = null) =>
        new(new Deplacement(j.X, j.Y, 0.0, motif), geste);

    // ------------------------------------------------------------------ la situation « immobile »

    [Fact(DisplayName = "Agents 1.1 : « immobile » se joue 50 pas, 51 trames, aucun événement, et rien ne bouge d'une trame à l'autre")]
    public void ImmobileRienNeBouge()
    {
        var (entree, _) = Situation(Depot.Racine, "immobile", 1, Moteur());
        List<LigneDuJournal> lignes = Jouer(Moteur(), entree);
        Fin fin = (Fin)lignes[^1];
        Assert.Equal(50, fin.Pas);
        Assert.Equal(51, fin.Trames);
        // Les deux seuls événements sont ceux de la fermeture, au pas 50.
        Assert.Equal(2, fin.Evenements);
        Assert.Empty(FermetureDeSituation.EvenementsAvant(lignes));

        Trame[] trames = lignes.OfType<Trame>().ToArray();
        Assert.Equal(Enumerable.Range(0, 51).Select(p => (long)p), trames.Select(t => t.Pas));
        // Toutes les trames sont celle du pas 0, au numéro de pas près.
        string premiere = EcritureDuJournal.Ecrire(trames[0]).Replace("\"pas\":0,", "");
        // Sauf la dernière : la fermeture y rend le ballon mort, et rien d'autre ne change.
        foreach (Trame t in trames[..^1])
            Assert.Equal(premiere, EcritureDuJournal.Ecrire(t).Replace($"\"pas\":{t.Pas},", ""));
        Assert.Equal(premiere.Replace("\"etat\":\"libre\"", "\"etat\":\"mort\""), EcritureDuJournal.Ecrire(trames[^1]).Replace("\"pas\":50,", ""));

        Trame t0 = trames[0];
        Assert.Equal(11, t0.JoueursA.Count);
        Assert.Equal(11, t0.JoueursB.Count);
        // A7 est en (37 ; 7) dans le repère de A : x = 37 − 52,5, y = −7. B1 est en (100 ; 0) : x = 47,5.
        Assert.Equal(new PointCm(-1550, -700), t0.JoueursA.Single(j => j.Numero == 7).Position);
        Assert.Equal(new PointCm(4750, 0), t0.JoueursB.Single(j => j.Numero == 1).Position);
        Assert.Equal(new PointCm(0, 0), t0.Ballon.Position);
        Assert.Equal(0, t0.Ballon.HauteurCm);
        Assert.Equal("[{\"etat\":\"libre\"},{\"porteur\":null}]",
            "[" + string.Join(",", t0.Ballon.ChampsAjoutes.Select(c => "{\"" + c.Nom + "\":" + c.Valeur.EnJson() + "}")) + "]");
        // Un joueur figé ne décide rien : ni motif, ni geste (demande 3 : champs écrits quand même).
        Assert.All(t0.JoueursA.Concat(t0.JoueursB), j =>
        {
            Assert.Equal(new[] { "motif", "geste" }, j.ChampsAjoutes.Select(c => c.Nom));
            Assert.All(j.ChampsAjoutes, c => Assert.True(c.Valeur.EstNul));
        });
    }

    [Fact(DisplayName = "Agents 1.1 (R2) : « immobile » joué deux fois donne la même empreinte ; une autre graine aussi, puisqu'aucun hasard n'est tiré")]
    public void ImmobileMemeEmpreinte()
    {
        string Empreinte(long graine)
        {
            var (entree, _) = Situation(Depot.Racine, "immobile", graine, Moteur());
            return JournalDuMatch.Derouler(JournalDuMatch.Jouer(Moteur(), entree)).Empreinte;
        }
        string e1 = Empreinte(1);
        Assert.Equal(e1, Empreinte(1));
        Assert.Matches("^[0-9a-f]{4}\\.[0-9a-f]{4}\\.[0-9a-f]{4}$", e1);
        Assert.Equal(e1, Empreinte(2));
    }

    [Fact(DisplayName = "Agents 1.1 : l'en-tête d'« immobile » porte agents version 2 (version 1 jusqu'à la fin de la tâche 2.4, plan technique), 10 pas par seconde, le gardien de chaque équipe, gardien_provisoire, la situation et les deux listes de non-lus")]
    public void EnteteDImmobile()
    {
        var (entree, situation) = Situation(Depot.Racine, "immobile", 1, Moteur());
        Entete e = Jouer(Moteur(), entree).OfType<Entete>().Single();
        Assert.Equal(new MoteurDEntete("agents", 2), e.Moteur);
        Assert.Equal(10, e.PasParSeconde);
        Assert.Equal(new Terrain(10500, 6800), e.Terrain);
        Assert.Equal("continues", e.Fournit);
        Assert.Equal(1, e.EquipeA.Facultatifs.Gardien);
        Assert.Equal(1, e.EquipeB.Facultatifs.Gardien);
        Assert.True(e.Facultatifs.GardienProvisoire);
        // Ce que les tâches suivantes apportent est absent, pas vide. Depuis la tâche 1.3, l'en-tête porte les
        // zones (R20) et les lignes (R22, R90), calculées par la Décision même quand tous les joueurs sont figés.
        Assert.Null(e.Facultatifs.CarteDeValeur);
        Assert.Equal(new long[] { -5250, -2625, 0, 2625, 5250 }, e.Facultatifs.Zones!.LimitesXCm);
        Assert.Equal(new long[] { -3400, -2040, -680, 680, 2040, 3400 }, e.Facultatifs.Zones.LimitesYCm);
        Assert.Equal(3500, e.Facultatifs.Zones.LimiteRelanceCm);
        Assert.Equal(new[] { 2, 3, 4, 5 }, e.EquipeA.Facultatifs.LigneDefensive);
        Assert.Equal(2, e.EquipeB.Facultatifs.MeneurLigne);
        Assert.Equal(new[] { 6, 7, 8, 9 }, e.EquipeB.Facultatifs.LigneDuMilieu);

        Assert.Equal("immobile", e.Facultatifs.Situation!.Nom);
        Assert.Equal(situation.Empreinte, e.Facultatifs.Situation.Empreinte);
        Assert.Equal("{\"pastille\":null,\"hauteur_du_ballon\":false}", e.Facultatifs.Situation.Affichage.EnJson());

        // La Physique lit 71 valeurs sur 197 (douze en 1.2a, trente-six de plus en 1.4a, douze de plus en 1.4b, cinq de plus avec le ballon naturel, deux de plus à la tâche 2.1b, une de plus à la tâche 2.1e, deux de plus à la tâche 2.2 étape 3, une de plus à la tâche 2.2e), le placement quinze (tâche 1.3), la décision du porteur soixante de plus (tâche 1.4c1) et deux de plus pour l'usure de la temporisation (2026-12-12), le défenseur désigné treize de plus (tâche 2.2a2), le marquage et la couverture quatre de plus (tâche 2.2b), la Physique dix-neuf de plus pour les duels au sol et la faute (tâches 2.3a, 2.3b ; dix-huit nouvelles pour la liste), la Décision six de plus et deux nouvelles pour le tacle, le dribble, le retard et le retour (tâche 2.3c), la Physique dix de plus pour le jeu de tête (tâche 2.4 : les neuf duel_aerien.*, dont une nouvelle, et axe.distance_danger) : il n'en reste aucune de non lue (il en restait 8, les duel_aerien.*, avant la tâche 2.4).
        IReadOnlyList<string> nonLus = e.Facultatifs.ReglagesMoteurNonLus!;
        Assert.Equal(NomsDesReglages.Tous.Except(PhysiqueDuPas.ReglagesLus).Except(Jeu.Match.Agents.Decision.ReglagesDuPlacement.Lus)
            .Except(Jeu.Match.Agents.Decision.ReglagesDuPorteur.Lus).Except(Jeu.Match.Agents.Decision.ReglagesDeLaDefense.Lus).Except(Jeu.Match.Agents.Decision.ReglagesDeLAxe.Lus).Except(Jeu.Match.Agents.Decision.ReglagesDeLaLecture.Lus).Except(Jeu.Match.Agents.Decision.ReglagesDesDuels.Lus).Except(Jeu.Match.Agents.Decision.ReglagesDeLaCompensation.Lus).Except(Jeu.Match.Agents.Decision.ReglagesDeLOmbre.Lus).Except(Jeu.Match.Agents.Decision.ReglagesDeLaSortie.Lus).Except(Jeu.Match.Agents.Decision.ReglagesDuPressingSurLaPasse.Lus).Except(Jeu.Match.Agents.Etat.ModeleDuTir.ReglagesLus).Except(Jeu.Match.Agents.Decision.ReglagesDeLaValeurDuJeu.Lus).Except(Jeu.Match.Agents.Etat.InterrupteursDeLaDefenseCollective.ReglagesLus).Except(Jeu.Match.Agents.Etat.InterrupteursDesCorrectionsDuDiagnostic.ReglagesLus).Except(Jeu.Match.Agents.Decision.ReglagesDeLaValeurDeLaPossession.Lus).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot12.ReglagesLus).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot14.ReglagesLus).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot15.ReglagesLus).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot19.ReglagesLus).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot20.ReglagesLus).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot21.ReglagesLus).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot23.ReglagesLus).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot24.ReglagesLusParLaDecision).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot24.ReglagesLusParLaPhysique).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot25.ReglagesLusParLaDecision).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot25.ReglagesLusParLaPhysique).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot26.ReglagesLusParLeModele).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot26.ReglagesLusParLaDecision).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot27.ReglagesLusParLeModele).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot28.ReglagesLusParLaDecision).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot29.ReglagesLusParLaDecision).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot30.ReglagesLusParLaDecision).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot31.ReglagesLusParLaDecision).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot35.ReglagesLusParLaDecision).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot32.ReglagesLusParLaPhysique).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot33.ReglagesLusParLaPhysique).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot34.ReglagesLusParLaPhysique).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot36.ReglagesLusParLaPhysique).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot37.ReglagesLusParLaDecision).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot38.ReglagesLusParLaPhysique).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot39.ReglagesLusParLaDecision).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot40.ReglagesLusParLaDecision).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot41.ReglagesLusParLaDecision).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot42.ReglagesLusParLaDecision).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot43.ReglagesLusParLaDecision).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot44.ReglagesLusParLaDecision).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot45.ReglagesLusParLaDecision).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot46.ReglagesLusParLaPhysique).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot47.ReglagesLusParLaDecision).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot48.ReglagesLusParLaDecision).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot49.ReglagesLusParLaDecision).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot50.ReglagesLusParLaDecision).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot51.ReglagesLusParLaPhysique).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot52.ReglagesLusParLaDecision).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot53.ReglagesLusParLaDecision).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot54.ReglagesLus).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot55.ReglagesLusParLaDecision).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot56.ReglagesLusParLaPhysique).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot57.ReglagesLusParLaDecision).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot58.ReglagesLusParLaPhysique).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot59.ReglagesLusParLaDecision).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot61.ReglagesLusParLaDecision).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot60.ReglagesLusParLaPhysique).OrderBy(n => n, StringComparer.Ordinal), nonLus);
        Assert.Empty(nonLus);

        // Les réglages tactiques non lus : la fonction R88 de Données, sur base-442, avec ce que le placement lit (tâche 1.3).
        TactiqueLue base442 = new DonneesDuJeu(Depot.Racine).LireTactique("base-442");
        IReadOnlyList<string> attendu = LectureDesTactiques.NonLus(base442, new ReglagesTactiquesLus(
            Jeu.Match.Agents.Decision.DecisionDesJoueurs.CurseursLus, Jeu.Match.Agents.Decision.DecisionDesJoueurs.ConsignesLues));
        Assert.Equal(attendu, e.ReglagesTactiquesNonLus);
        Assert.DoesNotContain("consignes.bloc.hauteur", e.ReglagesTactiquesNonLus);
        // Depuis la tâche 1.4c1, la consigne de relance et les cinq curseurs du porteur sont lus ; ce qui est de l'étape 2 reste non lu.
        Assert.DoesNotContain("consignes.relance.type", e.ReglagesTactiquesNonLus);
        // Depuis la tâche 2.3c, la consigne « bloc.agressivite_tacles » est lue (R80) ; ce qui reste de l'étape 2 reste non lu.
        Assert.DoesNotContain("consignes.bloc.agressivite_tacles", e.ReglagesTactiquesNonLus);
        Assert.Contains("roles.relance.agressivite_duel", e.ReglagesTactiquesNonLus);
        Assert.Contains("roles.1", e.ReglagesTactiquesNonLus);
        Assert.Equal(e.ReglagesTactiquesNonLus.OrderBy(n => n, StringComparer.Ordinal).Distinct(), e.ReglagesTactiquesNonLus);
    }

    [Fact(DisplayName = "Agents 1.1 (R88) : changer un réglage tactique que la version 1 ne lit pas ne change pas l'empreinte")]
    public void ReglageTactiqueNonLu()
    {
        string racine = Depot.CopieDesDonnees();
        string avant = Empreinte(racine);
        // Depuis la tâche 1.3, « bloc.hauteur » est lu (test R88 de TestsDuPlacement), et depuis la tâche 2.3c « bloc.agressivite_tacles »
        // aussi : on change ici le curseur « soutien » des trois rôles, qu'aucune tâche ne lit encore.
        Depot.Remplacer(racine, "donnees/tactiques/base-442.json", "\"soutien\": 3", "\"soutien\": 5");
        Assert.Equal(avant, Empreinte(racine));

        static string Empreinte(string r)
        {
            var (entree, _) = Situation(r, "immobile", 1, Moteur());
            return JournalDuMatch.Derouler(JournalDuMatch.Jouer(Moteur(), entree)).Empreinte;
        }
    }

    // ------------------------------------------------------------------ réglages

    [Fact(DisplayName = "Agents 1.1 : le moteur exige les 214 noms d'agents.json, dans l'ordre du fichier ; pas_par_seconde n'y est pas, c'est une constante égale à 10")]
    public void NomsDesReglagesEtPasParSeconde()
    {
        string chemin = Path.Combine(Depot.Racine, "donnees", "reglages", "agents.json");
        string[] dansLeFichier = Valeur.LireJson(File.ReadAllText(chemin)).Chercher("valeurs")!.Champs.Select(c => c.Nom).ToArray();
        Assert.True(dansLeFichier.SequenceEqual(NomsDesReglages.Tous),
            "La liste NomsDesReglages (src/Match.Agents) et donnees/reglages/agents.json n'ont plus les mêmes noms dans le même ordre : " +
            "un nom ajouté au fichier doit l'être aussi à la liste, et inversement.");
        Assert.Same(NomsDesReglages.Tous, Moteur().ReglagesDemandes);
        Assert.DoesNotContain(dansLeFichier, n => n.Contains("pas_par_seconde"));
        Assert.Equal(10, Jeu.Match.Agents.MoteurAgents.PasParSeconde);
    }

    private static ReglagesDuMoteur Reglages(params string[] noms) =>
        new(noms.Select(n => new KeyValuePair<string, double>(n, 1.0)));

    [Fact(DisplayName = "Agents 1.1 : une valeur demandée absente des réglages arrête le match avec un message en français qui la nomme")]
    public void CleManquanteDansLesReglages()
    {
        var lecteur = new LecteurDeReglages(Reglages("ballon.roulement_base"));
        ErreurDEntree e = Assert.Throws<ErreurDEntree>(() => lecteur.Demander("ballon.gravite"));
        Assert.Contains("Le moteur demande le réglage « ballon.gravite », qui n'est pas dans son fichier de réglages", e.Message);
    }

    [Fact(DisplayName = "Agents 1.1 : une clé retirée d'agents.json arrête « situation immobile » avant de jouer, en français, avec le nom de la clé")]
    public void CleManquanteDansAgentsJson()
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
        Assert.Equal("", r.Sortie);
        Assert.False(File.Exists(Path.Combine(racine, "sorties", "situations", "immobile-1.journal.jsonl")));
    }

    [Fact(DisplayName = "Agents 1.1 : reglages_moteur_non_lus = les clés jamais demandées, triées ; demander après l'en-tête est refusé")]
    public void NonLusEtFermeture()
    {
        var lecteur = new LecteurDeReglages(Reglages("c.trois", "a.un", "b.deux"));
        Assert.Equal(1.0, lecteur.Demander("b.deux"));
        Assert.Equal(new[] { "a.un", "c.trois" }, lecteur.Fermer());
        Assert.Throws<InvalidOperationException>(() => lecteur.Demander("a.un"));
    }

    // ------------------------------------------------------------------ la boucle

    [Fact(DisplayName = "Agents 1.1 : un joueur figé n'est jamais interrogé ; un joueur libre l'est à chaque pas, sur la photo de la fin du pas précédent")]
    public void BoucleEtPhoto()
    {
        string racine = ImmobileAvec(("A", 7, "libre"), ("B", 4, "libre"));
        var decision = new DecisionDEssai(j => Rester(j));
        var (entree, _) = Situation(racine, "immobile", 1, Moteur());
        List<LigneDuJournal> lignes = Jouer(Moteur(decision), entree);

        Assert.Equal(100, decision.Appels.Count);
        Assert.Equal(Enumerable.Range(0, 50).SelectMany(_ => new[] { "A7", "B4" }), decision.Appels.Select(a => a.Joueur));
        for (int pas = 1; pas <= 50; pas++)
        {
            var duPas = decision.Appels.Skip(2 * (pas - 1)).Take(2).ToArray();
            // Les deux joueurs décident sur LA MÊME photo (règle 3 du contrat), celle de la fin du pas précédent.
            Assert.Same(duPas[0].Photo, duPas[1].Photo);
            Assert.Equal(pas - 1, duPas[0].Pas);
        }
        // Le motif décidé est écrit dans la trame ; les figés restent sans motif.
        Trame t = lignes.OfType<Trame>().Last();
        Assert.Equal("\"placement\"", Texte(t.JoueursA.Single(j => j.Numero == 7).ChampsAjoutes[0].Valeur));
        Assert.Equal("null", Texte(t.JoueursA.Single(j => j.Numero == 6).ChampsAjoutes[0].Valeur));
        Assert.Empty(FermetureDeSituation.EvenementsAvant(lignes));
    }

    [Fact(DisplayName = "Agents 1.1 (R3) : la Décision reçoit le flux « decision » de la graine, interrogée dans l'ordre A puis B, numéros croissants")]
    public void FluxDeDecision()
    {
        string racine = ImmobileAvec(("B", 2, "libre"), ("A", 9, "libre"));
        var decision = new DecisionDEssai(j => Rester(j)) { Tirer = true };
        var (entree, _) = Situation(racine, "immobile", 42, Moteur());
        Jouer(Moteur(decision), entree);

        Assert.Equal(new[] { "A9", "B2" }, decision.Appels.Take(2).Select(a => a.Joueur));
        Hasard temoin = Hasard.Flux(42, "decision");
        Assert.Equal(decision.Appels.Select(_ => temoin.Unite()), decision.Appels.Select(a => a.Tirage));
        Assert.All(decision.Appels, a => Assert.Same(decision.Appels[0].Flux, a.Flux));
    }

    // ------------------------------------------------------------------ actions impossibles

    [Theory(DisplayName = "Agents 1.1 (règle 5 du contrat) : une action impossible est refusée et comptée par un événement anomalie_technique, sans effet ; le match continue")]
    [InlineData("PASSER", "placement", 0.0, "PASSER", "réservé au porteur")]
    // Depuis la tâche 2.1, TACLER n'est plus refusé pour son étape : sans agressivité (R80), il l'est pour cela.
    [InlineData("TACLER", "placement", 0.0, "TACLER", "ne précise pas son « agressivite »")]
    [InlineData("ARRETER", "placement", 0.0, "ARRETER", "gardien provisoire")]
    // Depuis la tâche 2.2a2, « cadrage », « coupe_ligne » et « pressing » sont acceptés ; depuis la tâche 2.2b, « alignement », « marquage »
    // et « couverture » aussi ; depuis la tâche 2.3a, « elimine » (R84) : tous les motifs de l'étape 2 sont construits, plus aucun n'est refusé pour son étape.
    [InlineData(null, "flanerie", 0.0, "deplacement", "liste fermée de R87")]
    [InlineData(null, "placement", 1.5, "deplacement", "entre 0 et 1")]
    [InlineData(null, null, 1.0, "deplacement", "sans motif")]
    public void ActionImpossible(string? geste, string? motif, double allure, string action, string raison)
    {
        string racine = ImmobileAvec(("A", 7, "libre"));
        var decision = new DecisionDEssai(j => new Intention(new Deplacement(j.X + 10.0, j.Y, allure, motif),
            geste == null ? null : new Geste(geste, Valeur.ObjetVide)));
        var (entree, _) = Situation(racine, "immobile", 1, Moteur());
        List<LigneDuJournal> lignes = Jouer(Moteur(decision), entree);

        Evenement[] anomalies = FermetureDeSituation.EvenementsAvant(lignes);
        Assert.Equal(50, anomalies.Length);
        Assert.Equal(Enumerable.Range(1, 50).Select(p => (long)p), anomalies.Select(a => a.Pas));
        Assert.All(anomalies, a =>
        {
            Assert.Equal(PhysiqueDuPas.GenreAnomalie, a.Genre);
            Assert.Equal(7, a.Joueur);
            Assert.Equal("A", a.Equipe);
            Assert.Equal(new PointCm(-1550, -700), a.Position);
            Assert.Equal("refusee", a.Issue);
            Assert.Equal(action, a.ChampPropre("action")!.EnTexte());
            Assert.Contains(raison, a.ChampPropre("raison")!.EnTexte());
        });
        // Sans effet : A7 n'a pas bougé (un déplacement refusé n'est jamais « corrigé » en un autre).
        Assert.All(lignes.OfType<Trame>(), t => Assert.Equal(new PointCm(-1550, -700), t.JoueursA.Single(j => j.Numero == 7).Position));
        // Chaque anomalie est écrite avant la trame de son pas.
        int i = lignes.FindIndex(l => l is Evenement);
        Assert.Equal(1, ((Trame)lignes[i + 1]).Pas);
    }

    [Fact(DisplayName = "Agents 1.4b : plus aucun geste de l'étape 1 n'arrête le match « pas encore construit » ; ARRETER tenté sans tir cadré est refusé et compté à chaque pas (règle 5), et la situation se joue jusqu'au bout")]
    public void ArreterSansTir()
    {
        // A1 est le gardien de son équipe : lui seul peut tenter ARRETER. Jusqu'à la tâche 1.4b, ce geste arrêtait le match.
        string racine = ImmobileAvec(("A", 1, "libre"));
        var decision = new DecisionDEssai(j => new Intention(new Deplacement(j.X, j.Y, 0.0, "gardien"), new Geste("ARRETER", Valeur.ObjetVide)));
        var (entree, _) = Situation(racine, "immobile", 1, Moteur());
        List<LigneDuJournal> lignes = Jouer(Moteur(decision), entree);
        Evenement[] anomalies = lignes.OfType<Evenement>().Where(e => e.Genre == PhysiqueDuPas.GenreAnomalie).ToArray();
        Assert.Equal(50, anomalies.Length);
        Assert.All(anomalies, a =>
        {
            Assert.Equal(("A", 1, "refusee", "ARRETER"), (a.Equipe, a.Joueur!.Value, a.Issue, a.ChampPropre("action")!.EnTexte()));
            Assert.Equal("aucun tir cadré n'a atteint sa ligne de but à ce pas (R69)", a.ChampPropre("raison")!.EnTexte());
        });
        Assert.Equal(50, ((Fin)lignes[^1]).Pas);
    }

    // ------------------------------------------------------------------ refus de la version 1

    [Fact(DisplayName = "Agents 1.3 : un joueur libre d'« immobile » (aucune équipe en possession) est refusé avant toute ligne, en disant quoi écrire ; avec une possession, il se joue")]
    public void JoueurLibreSansPossession()
    {
        // En 1.1, ce test attendait « la décision des joueurs n'est pas encore construite (tâche 1.3) » : elle l'est.
        string racine = ImmobileAvec(("A", 7, "libre"));
        // Ce test porte sur le ballon libre sans possession d'« immobile » : on le remet tel que le fichier l'écrit.
        Depot.Remplacer(racine, "donnees/situations/immobile.json",
            "\"ballon\": { \"etat\": \"tenu\", \"porteur\": { \"equipe\": \"B\", \"numero\": 11 }, \"position\": null,",
            "\"ballon\": { \"etat\": \"libre\", \"porteur\": null, \"position\": [52.5, 0],");
        var (entree, _) = Situation(racine, "immobile", 1, Moteur());
        ErreurDEntree e = Assert.Throws<ErreurDEntree>(() => Jouer(Moteur(), entree));
        Assert.Contains("elle n'a pas de ballon ou pas d'équipe en possession", e.Message);
        Assert.Contains("« possession »: \"A\" ou \"B\"", e.Message);

        Depot.Remplacer(racine, "donnees/situations/immobile.json", "\"possession\": null", "\"possession\": \"B\"");
        var (avecPossession, _) = Situation(racine, "immobile", 1, Moteur());
        Assert.Equal(50, ((Fin)Jouer(Moteur(), avecPossession)[^1]).Pas);
    }

    [Fact(DisplayName = "Agents 1.1, 1.4c2 : les interventions en cours de match sont refusées, dans une situation aussi ; le refus du match complet est tombé (tests/Match.Agents/TestsDuMatchComplet.cs)")]
    public void InterventionsRefusees()
    {
        var (entree, _) = Situation(Depot.Racine, "immobile", 1, Moteur());
        ErreurDEntree e = Assert.Throws<ErreurDEntree>(() => Jouer(Moteur(), entree with { Interventions = new[] { Valeur.ObjetVide } }));
        Assert.Contains("ne connaît pas encore les interventions en cours de match", e.Message);
    }

    [Fact(DisplayName = "Agents 1.2a : la situation « course » de l'essai de lecture (sans ballon, joueur libre à la cible imposée), refusée en 1.1, se joue maintenant")]
    public void CourseJouee()
    {
        string racine = Depot.CopieDesDonnees();
        File.WriteAllText(Path.Combine(racine, "donnees", "situations", "course.json"), Jeu.Tests.LectureDesDonnees.TestsDesSituations.Course);
        var r = Lancer(racine, "situation", "course", "--graine", "1", "--sans-ouvrir");
        Assert.True(r.Code == 0, r.Erreurs);
        Assert.Contains("Situation jouée : 80 pas simulés, 1 événements.", r.Sortie);
    }

    // ------------------------------------------------------------------ la commande

    private static (int Code, string Sortie, string Erreurs) Lancer(string racine, params string[] args)
    {
        var sortie = new StringWriter { NewLine = "\n" };
        var erreurs = new StringWriter { NewLine = "\n" };
        int code = Application.Lancer(args, sortie, erreurs, racine);
        return (code, sortie.ToString(), erreurs.ToString());
    }

    [Fact(DisplayName = "Commande 1.1 : « situation immobile --graine 1 » joue, écrit le journal et la page au bandeau « Moteur agents, version 2 » (version 1 jusqu'à la fin de la tâche 2.4), deux fois la même empreinte")]
    public void CommandeImmobile()
    {
        string racine = Depot.CopieDesDonnees();
        var r1 = Lancer(racine, "situation", "immobile", "--graine", "1", "--sans-ouvrir");
        Assert.True(r1.Code == 0, r1.Erreurs);
        Assert.Contains("Moteur    : agents, version 2", r1.Sortie);
        Assert.Contains("Situation : immobile                (donnees/situations/immobile.json)", r1.Sortie);
        Assert.Contains("Situation jouée : 50 pas simulés, 2 événements.", r1.Sortie);
        Assert.Contains("Journal écrit dans : sorties/situations/immobile-1.journal.jsonl", r1.Sortie);
        Assert.Contains("Page écrite dans : sorties/situations/immobile-1.html", r1.Sortie);
        string ligne = r1.Sortie.Split('\n').Single(l => l.StartsWith("Empreinte : ", StringComparison.Ordinal));

        var r2 = Lancer(racine, "situation", "immobile", "--graine", "1", "--sans-ouvrir");
        Assert.Contains(ligne, r2.Sortie);

        string page = File.ReadAllText(Path.Combine(racine, "sorties", "situations", "immobile-1.html"));
        Assert.Contains("Moteur agents, version 2", page);
        Assert.DoesNotContain("MOTEUR FACTICE", page);
        Assert.False(File.Exists(Path.Combine(racine, "sorties", "situations", "immobile-1.journal.jsonl.en-cours")));
    }

    [Fact(DisplayName = "Commande 1.1 : sans --sans-ouvrir, « situation » ouvre la page qu'elle vient d'écrire")]
    public void CommandeOuvreLaPage()
    {
        string racine = Depot.CopieDesDonnees();
        string? ouverte = null;
        var sortie = new StringWriter { NewLine = "\n" };
        int code = new CommandeSituation(p => { ouverte = p; return true; })
            .Executer(new Contexte(racine, sortie, new StringWriter()), new[] { "immobile", "--graine", "3" });
        Assert.Equal(0, code);
        Assert.Equal(Path.Combine(racine, "sorties", "situations", "immobile-3.html"), ouverte);
        Assert.Contains("Ouverture dans le navigateur…", sortie.ToString());
    }
}
