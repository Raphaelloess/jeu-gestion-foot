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
/// Tâche 1.2a : la physique minimale. Le déplacement des joueurs (R7, R8 récrite le 2026-12-10 :
/// démarrage plus vif, freinage en pas entiers, arrêt net sur la cible ; R9), le ballon libre (R10, R12, R13, R14, R16), la sortie vue et refusée, et les situations S01, S02,
/// S03 de la spécification. Les valeurs attendues sont recopiées de la « Mise en place détaillée », avec
/// la convention « le premier pas joué est le pas 1 ». Positions du journal : centimètres, origine au
/// centre ; pour l'équipe A, x = u − longueur / 2 et y = −v.
///
/// Les valeurs de la course viennent du programme specs/moteur-de-match/calculs/course.py (lancé le
/// 2026-12-10 : « aucun écart »), recopiées ici : les tests ne lancent pas Python.
///
/// Là où le moteur ne retrouverait pas une valeur de la spécification, le test le dirait dans son nom
/// (« ÉCART CONNU ») et fixerait ce que le moteur fait réellement : rien n'est arrondi pour tomber juste.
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

    [Fact(DisplayName = "1.2a, demande 18, puis 1.4a à 1.4c1 : puis ballon naturel, puis 2.1b, puis 2.2a2, puis 2.2b, puis 2.1e, puis 2.2 étape 3, puis 2.2e, puis 2.2f, puis 2.2g (sept valeurs « controle » et « bornes.probabilite_max » de moins, huit « controle » de plus) : la Physique demande 71 valeurs de réglage avant l'en-tête, le placement 15, la décision du porteur 76 (dont 13 déjà lues par les autres), la défense 24 (dont 7 déjà lues), puis « protéger l'axe » 10 (axe.*, dont « axe.part_prise » depuis la retouche du 2026-12-14), puis « anticiper une passe » 3 (lecture.*, tâche 2.2i) ; puis, tâches 2.3a et 2.3b, la Physique 90 (dix duel_sol.*, cinq faute.*, tacle.distance, dribble.distance, dribble.distance_gagnee et, de nouveau, bornes.probabilite_max) ; puis, tâche 2.3c, la Décision 14 (ReglagesDesDuels : six tacle.* et dribble.* de plus, les deux nouvelles retard.distance_couverture et retour.marge, et des valeurs déjà lues) ; puis, R106 (2026-12-15), la Décision 1 (ReglagesDeLaCompensation : compensation.marge) ; puis, tâche 2.4 (le jeu de tête), la Physique 100 (les neuf duel_aerien.*, dont duel_aerien.distance_degagement, nouvelle, et axe.distance_danger, la zone de R110, déjà lue par la Décision) ; puis, cycle 2.6, lot 1 (R116 à R118), la Décision 2 (ReglagesDeLOmbre : ombre.rayon et ombre.distance_receveur, nouvelles, lues même règles éteintes) ; puis, cycle 2.6, lot 2 (R119 à R125), la Décision 7 (ReglagesDeLaSortie : sortie.*, approche.* et ligne.intervalle_max, nouvelles, lues même règles éteintes) ; puis, chantier 1 (R126 à R130), la Décision 3 (ReglagesDuPressingSurLaPasse) ; puis, chantier 2 (R131 à R139), le modèle du tir 29 (ModeleDuTir : quinze tir.* et quatorze gardien.*, nouvelles, lues même règles éteintes) ; puis, chantier 3 (R140 à R148), la Décision 3 (ReglagesDeLaValeurDuJeu) ; puis, chantier 4 (R149 à R157), 2 (« ligne.ecart_recul » pour la Décision, « corps.rayon » pour la Physique, nouvelles, lues même règles éteintes) ; puis, lot de corrections du diagnostic (R158 à R163), 6 (« tir.montee_ref », « gardien.depart_anticipe », « gardien.lecture_lente », « gardien.lecture_vive » et « gardien.avancee_max_tir » pour le modèle du tir, « designation.marge_relais » pour la Décision, nouvelles, lues même règles éteintes) ; puis, lot « valeur de la possession » (R164 à R169), la Décision 2 (ReglagesDeLaValeurDeLaPossession : « possession.passes_suivantes » et « tir.part_reprise », nouvelles, lues même règles éteintes) ; puis, lot 12 (R186 à R192), la Décision 1 (InterrupteursDuLot12.ReglagesLus : « appel.course_max », nouvelle, lue même règles éteintes) ; puis, lot 14b (étalonnage de la précision), le modèle du tir 1 (InterrupteursDuLot14.ReglagesLus : « tir.coefficient_dispersion_match », nouvelle, lue même interrupteur éteint) ; reglages_moteur_non_lus (0 sur 272) n'en liste aucune")]
    public void ReglagesLusAvantLEntete()
    {
        Entete e = Jouer(Depot.Racine, "immobile").OfType<Entete>().Single();
        IReadOnlyList<string> nonLus = e.Facultatifs.ReglagesMoteurNonLus!;
        // Tâche 2.4 : dix de plus pour le jeu de tête (JeuDeTete.cs, ReglagesDuJeuDeTete).
        Assert.Equal(100, PhysiqueDuPas.ReglagesLus.Count);
        Assert.Empty(nonLus);
        // R106 (2026-12-15) : « compensation.marge » de plus, lue par la Décision (ReglagesDeLaCompensation). Tâche 2.4 :
        // « duel_aerien.distance_degagement » de plus (R111), lue par la Physique.
        // Cycle 2.6, lot 1 (R116, 2026-12-16) : « ombre.rayon » et « ombre.distance_receveur » de plus, lues par la Décision (ReglagesDeLOmbre).
        // Cycle 2.6, lot 2 (R119 à R125, 2026-12-16) : sept de plus, lues par la Décision (ReglagesDeLaSortie), même règles éteintes.
        // Chantier 1 (R126 à R130, 2026-12-20) : trois de plus, lues par la Décision (ReglagesDuPressingSurLaPasse), même règles éteintes.
        // Chantier 2 (R131 à R139, 2026-12-20) : vingt-neuf de plus (quinze « tir.* », quatorze « gardien.* »), lues par le modèle du tir (ModeleDuTir), même règles éteintes.
        // Chantier 3 (R140 à R148, 2026-12-21) : trois de plus (« menace.max », « menace.points_de_tir », « course.distance_arret »), lues par la Décision (ReglagesDeLaValeurDuJeu), même règles éteintes.
        // Chantier 4 (R149 à R157, 2026-12-21) : deux de plus, « ligne.ecart_recul » (la Décision, R151) et « corps.rayon » (la Physique, R155), même règles éteintes.
        // Lot 12 (R186 à R192, 2026-12-22) : une de plus, « appel.course_max » (R189, R190), lue par la Décision, même règles éteintes.
        // Lot 14b (étalonnage de la précision, 2026-12-23) : une de plus, « tir.coefficient_dispersion_match », lue par le modèle du tir, même interrupteur éteint.
        // Lot 15 (R202 à R211, 2026-12-23) : huit de plus, lues par le modèle du tir (ReglagesDuLot15), même règles éteintes.
        // Calibrage 4 (2026-12-25) : une de plus, « tir.part_decision », lue par la Décision (le compte d'ici était resté à 280).
        // Lot 19 (R220, 2026-12-25) : trois de plus, « garde.* », lues par la Décision (LaGardeSerree.cs), même règle éteinte.
        // Lot 20 (R221, 2026-12-25) : trois de plus, « reception_surface.* », lues par la Physique (LaReceptionDisputeeDansLaSurface.cs), même règle éteinte.
        // Lot 21 (R222, 2026-12-25) : trois de plus, « ailes.* », lues par la Décision (LeJeuSurLesAiles.cs), même règle éteinte.
        // Lot 23 (R224, 2026-12-25) : trois de plus, « sorties.* », lues par la Physique (LesSortiesDeLaDefense.cs), même règle éteinte.
        // Lot 24 (R225, R226, 2026-12-25) : cinq de plus, « hors_jeu.* » lues par la Décision (LeHorsJeuDuComportement.cs) et « faute.part_retard », « faute.coefficient_surface », « faute.vitesse_imprudente » lues par la Physique (LesFautesDeContact.cs), même règles éteintes.
        // Lot 25 (R227, R228, 2026-12-25) : trois de plus, « premiere.distance_adversaire » et « tacle_mesure.seuil » lues par la Décision (LeDegagementDePremiere.cs) et « tir_devie.part_vitesse », le nombre de R217 sorti du code, lue par la Physique (TirEtGardien.cs), même règles éteintes.
        // Lot 28 (R233, R234, 2026-12-26) : deux de plus, « pression_construction.marge_temps » et « debordement.zone », lues par la Décision (LeLot28.cs), même règles éteintes.
        // Lot 29 (R235, R236, 2026-12-26) : cinq de plus, « passe_sure.* » et « lobee.* », lues par la Décision (LeLot29.cs), même règles éteintes.
        // Lot 30 (R237, 2026-12-26) : une de plus, « retrait.recul_min », lue par la Décision (LeLot30.cs), même règle éteinte.
        // Lot 31 (R240, 2026-12-26) : une de plus, « retrait.tiers_offensif_depuis », lue par la Décision (LeLot31.cs), même règle éteinte.
        // Lot 32 (R241, 2026-12-26) : quatre de plus, « retenue.* », lues par la Physique (LaRetenue.cs), même règle éteinte.
        // Lot 33 (R242, 2026-12-26) : une de plus, « ballon_contre.restitution », lue par la Physique (LeBallonContre.cs), même règle éteinte.
        // Lot 34 (R243, 2026-12-26) : six de plus, « tetes.* », lues par la Physique (LesTetesDeDegagement.cs), même règle éteinte.
        // Lot 36 (R246, 2026-12-26) : une de plus, « interception.taux », lue par la Physique (LesInterceptionsManquees.cs), même règle éteinte (333 avant).
        // Lot 37 (R247, 2026-12-26) : une de plus, « tir_loin.defenseurs_surface_min », lue par la Décision (LeLot37.cs), même règle éteinte (334 avant).
        // Lot 38 (R248, 2026-12-26) : une de plus, « tir.geste », lue par la Physique (LeGesteDeFrappe.cs), même règle éteinte (335 avant).
        // Lot 39 (R249 et R250, 2026-12-26) : trois de plus, « lobee.ecran_distance », « lobee.ecran_largeur » et « lobee.perte_ecran », lues par la Décision (LeLot39.cs), même règle éteinte (336 avant).
        // Lot 40 (R251, 2026-12-26) : quatre de plus, « risque.fermeture_min », « risque.confiance_base », « risque.confiance_passe » et « risque.ecart_max », lues par la Décision (LeLot40.cs), même règle éteinte (339 avant).
        // Lot 41 (R253 et R254, 2026-12-27) : trois de plus, « relance.tiers_jusqu_a », « centre.reussite_haut » et « centre.reussite_sol », lues par la Décision (LeLot41.cs), même règle éteinte (343 avant).
        // Lot 42 (R255, 2026-12-27) : une de plus, « appel.avance_m », lue par la Décision (LeLot42.cs), même règle éteinte (346 avant).
        // Lot 43 (R256, 2026-12-27) : une de plus, « repli.profondeur », lue par la Décision (LeLot43.cs), même règle éteinte (347 avant).
        // Lot 45 (R261 et R262, 2026-12-27) : deux de plus, « degagement.libre_distance » et « degagement.angle_touche », lues par la Décision (LeLot45.cs), même règle éteinte (355 avant).
        // Lot 46 (R264, 2026-12-28) : deux de plus, « passe.dispersion_vitesse_ref » et « passe.dispersion_exposant », lues par la Physique (LeLot46.cs), même règle éteinte (357 avant).
        // Lot 47 (R266 et R267, 2026-12-28) : cinq de plus, « passe_inutile.* », lues par la Décision (LeLot47.cs), même règles éteintes (359 avant).
        // Lot 48 (R268 et R269, 2026-12-28) : trois de plus, « centre_proche.distance_max », « entree_marquee.zone » et « entree_marquee.rayon », lues par la Décision (LeLot48.cs), même règles éteintes (364 avant).
        // Lot 49 (R270, 2026-12-28) : deux de plus, « relance.duree_max » et « relance.receveur_franc », lues par la Décision (LeLot49.cs), même règle éteinte (367 avant).
        // Lot 50 (R271, 2026-12-28) : trois de plus, « dribble.engage_defensif », « dribble.engage_median » et « dribble.engage_offensif », lues par la Décision (LeLot50.cs), même règle éteinte (369 avant).
        // Lot 51 (R272, 2026-12-29) : une de plus, « arret.angle_main_max », lue par la Physique (LeLot51.cs), même règle éteinte (372 avant).
        // Lot 52 (R274, 2026-12-29) : une de plus, « regard.duree_min », lue par la Décision (LeLot52.cs), même règle éteinte (373 avant).
        // Lot 53 (R276 et R277, 2026-12-29) : trois de plus, « attente.duree_max », « elan.vitesse_min » et « elan.virage_max », lues par la Décision (LeLot53.cs), même règles éteintes (374 avant).
        // Lot 54 (R278 et R279, 2026-12-29) : deux de plus, « course_ballon.part_vitesse » et « course_ballon.part_acceleration », lues par la Physique (LeLot54.cs) et par la Décision (son LeLot54.cs), mêmes règles éteintes (377 avant).
        // Lot 55 (R280 et R281, 2026-12-29) : cinq de plus, « axe.ecart_net », « axe.vitesse_min », « presse.nombre », « presse.duree » et « presse.rayon », lues par la Décision (LeLot55.cs), mêmes règles éteintes (379 avant).
        // Lot 56 (R282 et R283, 2026-12-29) : trois de plus, « reception.vitesse_min », « reception.angle_max » et « reception.vitesse_gardee », lues par la Physique (LeLot56.cs), mêmes règles éteintes (384 avant).
        // Lot 57 (R284 et R285, 2026-12-31) : deux de plus, « engage.seuil » et « trajectoire.angle_max », lues par la Décision (LeLot57.cs), mêmes règles éteintes (387 avant).
        // Lot 58 (R286 et R287, 2026-12-31) : sept de plus, « controle_dur.* » (trois) et « controle_suite.* » (quatre), lues par la Physique (LeLot58.cs), mêmes règles éteintes (389 avant).
        // Lot 59 (R288 et R289, 2026-12-31) : trois de plus, « transition.duree », « transition.adversaires_max » et « transition.fermeture_max », lues par la Décision (LeLot59.cs), mêmes règles éteintes (396 avant).
        // Lot 60 (R290 et R291, 2027-01-01) : trois de plus, « attente_course.trot », « attente_course.protection » et « course_libre.rayon », lues par la Physique (LeLot60.cs), mêmes règles éteintes (399 avant).
        // Lot 61 (R292 et R293, 2027-01-01) : une de plus, « protection.rayon », lue par la Décision (LeLot61.cs), mêmes règles éteintes (402 avant).
        Assert.Equal(403, NomsDesReglages.Tous.Count);
        Assert.Empty(Jeu.Match.Agents.Etat.InterrupteursDuLot46.ReglagesLusParLaPhysique.Intersect(nonLus));
        Assert.Empty(Jeu.Match.Agents.Etat.InterrupteursDuLot42.ReglagesLusParLaDecision.Intersect(nonLus));
        Assert.Empty(Jeu.Match.Agents.Etat.InterrupteursDuLot43.ReglagesLusParLaDecision.Intersect(nonLus));
        Assert.Empty(Jeu.Match.Agents.Etat.InterrupteursDuLot44.ReglagesLusParLaDecision.Intersect(nonLus));
        Assert.Empty(Jeu.Match.Agents.Etat.InterrupteursDuLot45.ReglagesLusParLaDecision.Intersect(nonLus));
        Assert.Empty(Jeu.Match.Agents.Etat.InterrupteursDuLot47.ReglagesLusParLaDecision.Intersect(nonLus));
        Assert.Empty(Jeu.Match.Agents.Etat.InterrupteursDuLot48.ReglagesLusParLaDecision.Intersect(nonLus));
        Assert.Empty(Jeu.Match.Agents.Etat.InterrupteursDuLot49.ReglagesLusParLaDecision.Intersect(nonLus));
        Assert.Empty(Jeu.Match.Agents.Etat.InterrupteursDuLot50.ReglagesLusParLaDecision.Intersect(nonLus));
        Assert.Empty(Jeu.Match.Agents.Etat.InterrupteursDuLot51.ReglagesLusParLaPhysique.Intersect(nonLus));
        Assert.Empty(Jeu.Match.Agents.Etat.InterrupteursDuLot52.ReglagesLusParLaDecision.Intersect(nonLus));
        Assert.Empty(Jeu.Match.Agents.Etat.InterrupteursDuLot53.ReglagesLusParLaDecision.Intersect(nonLus));
        Assert.Empty(Jeu.Match.Agents.Etat.InterrupteursDuLot54.ReglagesLus.Intersect(nonLus));
        Assert.Empty(Jeu.Match.Agents.Etat.InterrupteursDuLot55.ReglagesLusParLaDecision.Intersect(nonLus));
        Assert.Empty(Jeu.Match.Agents.Etat.InterrupteursDuLot56.ReglagesLusParLaPhysique.Intersect(nonLus));
        Assert.Empty(Jeu.Match.Agents.Etat.InterrupteursDuLot57.ReglagesLusParLaDecision.Intersect(nonLus));
        Assert.Empty(Jeu.Match.Agents.Etat.InterrupteursDuLot58.ReglagesLusParLaPhysique.Intersect(nonLus));
        Assert.Empty(Jeu.Match.Agents.Etat.InterrupteursDuLot60.ReglagesLusParLaPhysique.Intersect(nonLus));
        Assert.Empty(Jeu.Match.Agents.Etat.InterrupteursDuLot59.ReglagesLusParLaDecision.Intersect(nonLus));
        Assert.Empty(Jeu.Match.Agents.Etat.InterrupteursDuLot61.ReglagesLusParLaDecision.Intersect(nonLus));
        Assert.Empty(Jeu.Match.Agents.Etat.InterrupteursDuLot41.ReglagesLusParLaDecision.Intersect(nonLus));
        Assert.Empty(Jeu.Match.Agents.Etat.InterrupteursDuLot40.ReglagesLusParLaDecision.Intersect(nonLus));
        Assert.Empty(Jeu.Match.Agents.Etat.InterrupteursDuLot39.ReglagesLusParLaDecision.Intersect(nonLus));
        Assert.Empty(Jeu.Match.Agents.Etat.InterrupteursDuLot38.ReglagesLusParLaPhysique.Intersect(nonLus));
        Assert.Empty(Jeu.Match.Agents.Etat.InterrupteursDuLot37.ReglagesLusParLaDecision.Intersect(nonLus));
        Assert.Empty(Jeu.Match.Agents.Etat.InterrupteursDuLot36.ReglagesLusParLaPhysique.Intersect(nonLus));
        Assert.Empty(Jeu.Match.Agents.Etat.InterrupteursDuLot34.ReglagesLusParLaPhysique.Intersect(nonLus));
        Assert.Empty(Jeu.Match.Agents.Etat.InterrupteursDuLot33.ReglagesLusParLaPhysique.Intersect(nonLus));
        Assert.Empty(Jeu.Match.Agents.Etat.InterrupteursDuLot31.ReglagesLusParLaDecision.Intersect(nonLus));
        Assert.Empty(Jeu.Match.Agents.Etat.InterrupteursDuLot35.ReglagesLusParLaDecision.Intersect(nonLus));
        Assert.Empty(Jeu.Match.Agents.Etat.InterrupteursDuLot32.ReglagesLusParLaPhysique.Intersect(nonLus));
        Assert.Empty(Jeu.Match.Agents.Etat.InterrupteursDuLot30.ReglagesLusParLaDecision.Intersect(nonLus));
        Assert.Empty(Jeu.Match.Agents.Etat.InterrupteursDuLot29.ReglagesLusParLaDecision.Intersect(nonLus));
        Assert.Empty(Jeu.Match.Agents.Etat.InterrupteursDuLot28.ReglagesLusParLaDecision.Intersect(nonLus));
        Assert.Empty(Jeu.Match.Agents.Etat.InterrupteursDuLot24.ReglagesLusParLaDecision.Concat(Jeu.Match.Agents.Etat.InterrupteursDuLot24.ReglagesLusParLaPhysique).Intersect(nonLus));
        // Lot 26 (R229, R230, 2026-12-25) : quatre de plus, « gardien.part_bloc » lue par le modèle du tir et « tir_loin.* » lues par la Décision (LesTirsDeLoin.cs), même règles éteintes.
        Assert.Empty(Jeu.Match.Agents.Etat.InterrupteursDuLot26.ReglagesLusParLeModele.Concat(Jeu.Match.Agents.Etat.InterrupteursDuLot26.ReglagesLusParLaDecision).Concat(Jeu.Match.Agents.Etat.InterrupteursDuLot27.ReglagesLusParLeModele).Intersect(nonLus));
        Assert.Empty(Jeu.Match.Agents.Etat.InterrupteursDuLot25.ReglagesLusParLaDecision.Concat(Jeu.Match.Agents.Etat.InterrupteursDuLot25.ReglagesLusParLaPhysique).Intersect(nonLus));
        Assert.Equal(new[] { "sorties.tete_erreur_angle", "sorties.vitesse_captee", "sorties.vitesse_repoussee" }, Jeu.Match.Agents.Etat.InterrupteursDuLot23.ReglagesLus);
        Assert.Empty(Jeu.Match.Agents.Etat.InterrupteursDuLot23.ReglagesLus.Intersect(nonLus));
        Assert.Equal(new[] { "ailes.liberte_min", "ailes.bloc_plein", "ailes.preference" }, Jeu.Match.Agents.Etat.InterrupteursDuLot21.ReglagesLus);
        Assert.Empty(Jeu.Match.Agents.Etat.InterrupteursDuLot21.ReglagesLus.Intersect(nonLus));
        Assert.Equal(new[] { "garde.distance", "garde.rayon_surface", "garde.portee_ballon" }, Jeu.Match.Agents.Etat.InterrupteursDuLot19.ReglagesLus);
        Assert.Empty(Jeu.Match.Agents.Etat.InterrupteursDuLot19.ReglagesLus.Intersect(nonLus));
        Assert.Equal(new[] { "reception_surface.portee", "reception_surface.distance_defenseur", "reception_surface.part_duel" }, Jeu.Match.Agents.Etat.InterrupteursDuLot20.ReglagesLus);
        Assert.Empty(Jeu.Match.Agents.Etat.InterrupteursDuLot20.ReglagesLus.Intersect(nonLus));
        Assert.Empty(Jeu.Match.Agents.Etat.InterrupteursDuLot15.ReglagesLus.Intersect(nonLus));
        Assert.Equal(8, Jeu.Match.Agents.Etat.InterrupteursDuLot15.ReglagesLus.Count);
        Assert.Equal(new[] { "tir.coefficient_dispersion_match" }, Jeu.Match.Agents.Etat.InterrupteursDuLot14.ReglagesLus);
        Assert.Empty(Jeu.Match.Agents.Etat.InterrupteursDuLot14.ReglagesLus.Intersect(nonLus));
        Assert.Contains("tir.coefficient_dispersion_match", NomsDesReglages.Tous);
        Assert.Equal(new[] { "appel.course_max" }, Jeu.Match.Agents.Etat.InterrupteursDuLot12.ReglagesLus);
        Assert.Empty(Jeu.Match.Agents.Etat.InterrupteursDuLot12.ReglagesLus.Intersect(nonLus));
        Assert.Contains("appel.course_max", NomsDesReglages.Tous);
        Assert.Equal(new[] { "ligne.ecart_recul", "corps.rayon" }, Jeu.Match.Agents.Etat.InterrupteursDeLaDefenseCollective.ReglagesLus);
        Assert.Empty(Jeu.Match.Agents.Etat.InterrupteursDeLaDefenseCollective.ReglagesLus.Intersect(nonLus));
        Assert.Empty(Jeu.Match.Agents.Decision.ReglagesDeLaValeurDuJeu.Lus.Intersect(nonLus));
        Assert.Equal(29, Jeu.Match.Agents.Etat.ModeleDuTir.ReglagesLus.Count);
        Assert.Empty(Jeu.Match.Agents.Etat.ModeleDuTir.ReglagesLus.Intersect(nonLus));
        Assert.Equal(new[] { "declenchement.demi_angle", "declenchement.rayon_soutien", "designation.marge_maintien" }, Jeu.Match.Agents.Decision.ReglagesDuPressingSurLaPasse.Lus);
        Assert.Empty(Jeu.Match.Agents.Decision.ReglagesDuPressingSurLaPasse.Lus.Intersect(nonLus));
        Assert.Equal(new[] { "sortie.profondeur_ligne", "sortie.angle_max", "sortie.angle_interieur", "sortie.demi_largeur_axe",
            "approche.distance", "approche.allure_min", "ligne.intervalle_max" }, Jeu.Match.Agents.Decision.ReglagesDeLaSortie.Lus);
        Assert.Empty(Jeu.Match.Agents.Decision.ReglagesDeLaSortie.Lus.Intersect(nonLus));
        Assert.Equal(new[] { "compensation.marge" }, Jeu.Match.Agents.Decision.ReglagesDeLaCompensation.Lus);
        Assert.Equal(new[] { "ombre.rayon", "ombre.distance_receveur" }, Jeu.Match.Agents.Decision.ReglagesDeLOmbre.Lus);
        Assert.Empty(Jeu.Match.Agents.Decision.ReglagesDeLOmbre.Lus.Intersect(nonLus));
        // Tâche 2.2i (R104) : trois valeurs « lecture.* » de plus, toutes lues par la Décision avant l'en-tête.
        Assert.Equal(3, Jeu.Match.Agents.Decision.ReglagesDeLaLecture.Lus.Count);
        Assert.Empty(Jeu.Match.Agents.Decision.ReglagesDeLaLecture.Lus.Intersect(nonLus));
        // Tâche 2.2e (R57, « Le temps de réaction ») : « anticipation.reaction_max » remplacée par deux valeurs, lues par la Physique et la défense.
        Assert.DoesNotContain("anticipation.reaction_max", NomsDesReglages.Tous);
        foreach (string n in new[] { "anticipation.reaction_moyenne", "anticipation.reaction_ecart" })
        {
            Assert.Contains(n, PhysiqueDuPas.ReglagesLus);
            Assert.Contains(n, Jeu.Match.Agents.Decision.ReglagesDeLaDefense.Lus);
            Assert.DoesNotContain(n, nonLus);
        }
        // Tâche 2.2, étape 3 (R57 « au plus k », R58 « joueur surpris ») : deux valeurs ajoutées au fichier et lues par la Physique.
        foreach (string n in new[] { "chasse.k_interception", "controle.rayon_surpris" })
        {
            Assert.Contains(n, PhysiqueDuPas.ReglagesLus);
            Assert.DoesNotContain(n, nonLus);
        }
        // Tâche 2.1e (R57, variante du 2026-12-12) : « chasse.marge_attente », ajoutée au fichier et lue par la Physique.
        Assert.Contains("chasse.marge_attente", PhysiqueDuPas.ReglagesLus);
        Assert.DoesNotContain("chasse.marge_attente", nonLus);
        foreach (string n in new[] { "deplacement.part_demarrage", "deplacement.part_freinage", "deplacement.vitesse_arret_net" })
            Assert.DoesNotContain(n, nonLus);
        // Ballon naturel (2026-12-11) : « ballon.frottement » retiré ; trois valeurs de roulement, deux des abords et le rond central ajoutées, toutes lues.
        foreach (string n in new[] { "ballon.roulement_base", "ballon.roulement_par_vitesse", "ballon.air", "hors_terrain.marge", "hors_terrain.profondeur_filet", "engagement.rayon_rond" })
        {
            Assert.Contains(n, PhysiqueDuPas.ReglagesLus);
            Assert.DoesNotContain(n, nonLus);
        }
        Assert.DoesNotContain("ballon.frottement", NomsDesReglages.Tous);
        // 197 − 71 (Physique : douze de plus en 1.4b, cinq de plus avec le ballon naturel, deux de plus à la tâche 2.1b, une de plus à la tâche 2.1e, deux de plus à la tâche 2.2 étape 3, une de plus à la tâche 2.2e) − 15 (placement, tâche 1.3)
        // − 62 (décision du porteur, tâche 1.4c1 : 66 valeurs, plus les deux de l'usure, dont 6 que la Physique ou le placement lisent aussi).
        // Usure de la temporisation (sous R45, 2026-12-12) : deux valeurs de plus, lues par le porteur : 68.
        // Tâche 2.2f (sous R38, la ligne lue au temps) : « passe.couloir_ouvert » n'est plus lue par le porteur (le placement la
        // lit toujours, R27) ; « passe.marge_ligne », nouvelle, et huit valeurs déjà lues par la Physique le sont aussi : 76.
        // Calibrage 4 (2026-12-25) : « tir.part_decision » de plus, lue par le porteur : 77 (le compte d'ici était resté à 76).
        Assert.Equal(77, Jeu.Match.Agents.Decision.ReglagesDuPorteur.Lus.Count);
        Assert.Contains("passe.marge_ligne", Jeu.Match.Agents.Decision.ReglagesDuPorteur.Lus);
        Assert.DoesNotContain("passe.couloir_ouvert", Jeu.Match.Agents.Decision.ReglagesDuPorteur.Lus);
        Assert.Contains("passe.couloir_ouvert", Jeu.Match.Agents.Decision.ReglagesDuPlacement.Lus);
        Assert.DoesNotContain("passe.marge_ligne", nonLus);
        // Tâche 2.2a2 (R75, R76) : treize valeurs « defense.* » de plus, et aucune autre : 49 − 13 = 36.
        Assert.Equal(13, Jeu.Match.Agents.Decision.ReglagesDeLaDefense.Nouvelles.Count);
        // Tâche 2.2b (R78, R79) : la liste perd exactement ces quatre noms, et aucun autre : 36 − 4 = 32.
        Assert.Equal(new[] { "marquage.rayon", "marquage.distance", "marquage.part_base", "defense.part_couverture" },
            Jeu.Match.Agents.Decision.ReglagesDeLaDefense.NouvellesDe2_2b);
        foreach (string n in Jeu.Match.Agents.Decision.ReglagesDeLaDefense.NouvellesDe2_2b)
        {
            Assert.Contains(n, NomsDesReglages.Tous);
            Assert.DoesNotContain(n, nonLus);
        }
        // Tâches 2.3a et 2.3b : dix-huit noms de moins (les quinze duel_sol.* et faute.*, et les trois portées de R81 et R84 ; bornes.probabilite_max n'y était pas) : 14.
        // Lot 24 (R226) : trois « faute.* » de plus (part_retard, coefficient_surface, vitesse_imprudente), lues par la Physique à
        // part (InterrupteursDuLot24.ReglagesLusParLaPhysique) : hors de ce compte, qui reste celui des tâches 2.3a et 2.3b.
        string[] nouvellesDe2_3 = NomsDesReglages.Tous.Where(n => n.StartsWith("duel_sol.", StringComparison.Ordinal) || n.StartsWith("faute.", StringComparison.Ordinal))
            .Except(InterrupteursDuLot24.ReglagesLusParLaPhysique)
            .Concat(new[] { "tacle.distance", "dribble.distance", "dribble.distance_gagnee" }).ToArray();
        Assert.Equal(18, nouvellesDe2_3.Length);
        Assert.Empty(nouvellesDe2_3.Except(PhysiqueDuPas.ReglagesLus));
        Assert.Contains("bornes.probabilite_max", PhysiqueDuPas.ReglagesLus);
        // Tâche 2.3c (R80, R102, R47, R103) : six noms de moins (tacle.seuil, tacle.part_agressivite, dribble.angle_devant,
        // dribble.reussite_base, dribble.poids_attributs, dribble.bonus_role) ; les deux nouvelles sont lues : 8, les duel_aerien.*.
        // Tâche 2.4 (le jeu de tête) : la Physique les lit toutes, et la nouvelle (duel_aerien.distance_degagement) : 0.
        Assert.Empty(Jeu.Match.Agents.Decision.ReglagesDesDuels.Lus.Intersect(nonLus));
        Assert.Empty(NomsDesReglages.Tous.Where(n => n.StartsWith("duel_aerien.", StringComparison.Ordinal)).Except(PhysiqueDuPas.ReglagesLus));
        Assert.Equal(9, NomsDesReglages.Tous.Count(n => n.StartsWith("duel_aerien.", StringComparison.Ordinal)));
        Assert.Empty(nonLus);
        Assert.Empty(Jeu.Match.Agents.Decision.ReglagesDeLaDefense.Lus.Intersect(nonLus));
        Assert.Empty(Jeu.Match.Agents.Decision.ReglagesDeLaDefense.Lus.Except(Jeu.Match.Agents.Decision.ReglagesDeLaDefense.Nouvelles)
            .Except(Jeu.Match.Agents.Decision.ReglagesDeLaDefense.NouvellesDe2_2b).Except(PhysiqueDuPas.ReglagesLus));
        // Tâche 2.1b (R68) : la liste perd exactement ces deux noms, et aucun autre.
        foreach (string n in new[] { "gardien_provisoire.vitesse", "gardien_provisoire.acceleration" })
        {
            Assert.Contains(n, PhysiqueDuPas.ReglagesLus);
            Assert.DoesNotContain(n, nonLus);
        }
        Assert.DoesNotContain(nonLus, n => n.StartsWith("gardien_provisoire."));
        Assert.Equal(NomsDesReglages.Tous.Except(PhysiqueDuPas.ReglagesLus).Except(Jeu.Match.Agents.Decision.ReglagesDuPlacement.Lus)
            .Except(Jeu.Match.Agents.Decision.ReglagesDuPorteur.Lus).Except(Jeu.Match.Agents.Decision.ReglagesDeLaDefense.Lus).Except(Jeu.Match.Agents.Decision.ReglagesDeLAxe.Lus).Except(Jeu.Match.Agents.Decision.ReglagesDeLaLecture.Lus).Except(Jeu.Match.Agents.Decision.ReglagesDesDuels.Lus).Except(Jeu.Match.Agents.Decision.ReglagesDeLaCompensation.Lus).Except(Jeu.Match.Agents.Decision.ReglagesDeLOmbre.Lus).Except(Jeu.Match.Agents.Decision.ReglagesDeLaSortie.Lus).Except(Jeu.Match.Agents.Decision.ReglagesDuPressingSurLaPasse.Lus).Except(Jeu.Match.Agents.Etat.ModeleDuTir.ReglagesLus).Except(Jeu.Match.Agents.Decision.ReglagesDeLaValeurDuJeu.Lus).Except(Jeu.Match.Agents.Etat.InterrupteursDeLaDefenseCollective.ReglagesLus).Except(Jeu.Match.Agents.Etat.InterrupteursDesCorrectionsDuDiagnostic.ReglagesLus).Except(Jeu.Match.Agents.Decision.ReglagesDeLaValeurDeLaPossession.Lus).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot12.ReglagesLus).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot14.ReglagesLus).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot15.ReglagesLus).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot19.ReglagesLus).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot20.ReglagesLus).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot21.ReglagesLus).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot23.ReglagesLus).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot24.ReglagesLusParLaDecision).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot24.ReglagesLusParLaPhysique).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot25.ReglagesLusParLaDecision).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot25.ReglagesLusParLaPhysique).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot26.ReglagesLusParLeModele).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot26.ReglagesLusParLaDecision).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot27.ReglagesLusParLeModele).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot28.ReglagesLusParLaDecision).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot29.ReglagesLusParLaDecision).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot30.ReglagesLusParLaDecision).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot31.ReglagesLusParLaDecision).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot35.ReglagesLusParLaDecision).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot32.ReglagesLusParLaPhysique).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot33.ReglagesLusParLaPhysique).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot34.ReglagesLusParLaPhysique).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot36.ReglagesLusParLaPhysique).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot37.ReglagesLusParLaDecision).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot38.ReglagesLusParLaPhysique).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot39.ReglagesLusParLaDecision).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot40.ReglagesLusParLaDecision).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot41.ReglagesLusParLaDecision).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot42.ReglagesLusParLaDecision).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot43.ReglagesLusParLaDecision).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot44.ReglagesLusParLaDecision).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot45.ReglagesLusParLaDecision).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot46.ReglagesLusParLaPhysique).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot47.ReglagesLusParLaDecision).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot48.ReglagesLusParLaDecision).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot49.ReglagesLusParLaDecision).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot50.ReglagesLusParLaDecision).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot51.ReglagesLusParLaPhysique).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot52.ReglagesLusParLaDecision).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot53.ReglagesLusParLaDecision).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot54.ReglagesLus).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot55.ReglagesLusParLaDecision).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot56.ReglagesLusParLaPhysique).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot57.ReglagesLusParLaDecision).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot58.ReglagesLusParLaPhysique).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot59.ReglagesLusParLaDecision).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot61.ReglagesLusParLaDecision).Except(Jeu.Match.Agents.Etat.InterrupteursDuLot60.ReglagesLusParLaPhysique).OrderBy(n => n, StringComparer.Ordinal), nonLus);
        // Ce qui reste non lu est de l'étape 2 (duels, dribble, fautes, tacles) ou de la fatigue : rien de la décision du porteur.
        Assert.DoesNotContain(nonLus, n => n.StartsWith("decision.") || n.StartsWith("passe.") || n.StartsWith("tir.") || n.StartsWith("conduite.") || n.StartsWith("centre."));
        // Le tir contré est construit depuis la tâche 1.4b (R55) : la hauteur de tête est lue.
        Assert.DoesNotContain("ballon.hauteur_tete", nonLus);
        Assert.DoesNotContain("ballon.hauteur_pied", nonLus);
    }

    [Fact(DisplayName = "1.2a, R12 : un réglage sans sens (roulement_base nul, roulement_par_vitesse ou air négatif, rebonds_max à virgule) arrête la situation avant de jouer, en français")]
    public void ReglageSansSens()
    {
        string racine = Depot.CopieDesDonnees();
        EcrireReglage(racine, "ballon.roulement_base", "0");
        var r = Lancer(racine, "situation", "s02", "--graine", "1", "--sans-ouvrir");
        Assert.Equal(1, r.Code);
        Assert.Contains("Le réglage « ballon.roulement_base » du moteur agents a une valeur avec laquelle la physique ne peut pas calculer (elle vaut zéro). Attendu : un nombre plus grand que zéro : le ballon qui roule doit finir par s'arrêter", r.Erreurs);
        Assert.DoesNotContain("   at ", r.Erreurs);

        // R12, « réglages refusés avant le match » : les deux autres parts du ralentissement ne peuvent pas être négatives.
        foreach (string nom in new[] { "ballon.roulement_par_vitesse", "ballon.air" })
        {
            racine = Depot.CopieDesDonnees();
            EcrireReglage(racine, nom, "-0.01");
            r = Lancer(racine, "situation", "s02", "--graine", "1", "--sans-ouvrir");
            Assert.Equal(1, r.Code);
            Assert.Contains($"Le réglage « {nom} » du moteur agents a une valeur avec laquelle la physique ne peut pas calculer (elle est négative). Attendu : un nombre positif ou nul", r.Erreurs);
        }
        // À zéro, en revanche, elles sont admises : le ballon ne freine plus que de la part fixe.
        racine = Depot.CopieDesDonnees();
        EcrireReglage(racine, "ballon.roulement_par_vitesse", "0");
        EcrireReglage(racine, "ballon.air", "0");
        Assert.Equal(0, Lancer(racine, "situation", "s02", "--graine", "1", "--sans-ouvrir").Code);

        racine = Depot.CopieDesDonnees();
        EcrireReglage(racine, "ballon.rebonds_max", "1.5");
        Assert.Contains("Le réglage « ballon.rebonds_max » du moteur agents a une valeur avec laquelle la physique ne peut pas calculer. Attendu : un nombre entier entre 0 et 100", Lancer(racine, "situation", "s03", "--graine", "1", "--sans-ouvrir").Erreurs);
    }

    // ------------------------------------------------------------------ S01 : la course (R7, R8, R9)

    [Fact(DisplayName = "R7 : à 50 d'attribut, vitesse maximale 7 m/s, accélération 4 m/s² et freinage 6 m/s² (une fois et demie l'accélération) ; à 90 de vitesse, 8,6 m/s")]
    public void R7_VitesseEtAccelerationMaximales()
    {
        var donnees = new DonneesDuJeu(Depot.Racine);
        EntreeDuMatch entree = CommandeSituation.Entree(donnees, Moteur(), donnees.LireSituation("s01-vitesse-90"), 1);
        var physique = new PhysiqueDuPas(new LecteurDeReglages(entree.ReglagesMoteur));
        JoueurVu a7 = MiseEnPlace.DepuisLeDepart(entree).Photographier().Joueurs.Single();
        Assert.Equal(8.6, physique.VitesseMaximale(a7), 12);
        Assert.Equal(4.0, physique.AccelerationMaximale(a7), 12);
        Assert.Equal(6.0, physique.FreinageMaximal(a7), 12);
        Assert.Equal(7.0, physique.VitesseMaximale(a7 with { Ecarts = Valeur.ObjetVide }), 12);
    }

    /// <summary>
    /// S01 « APRÈS », recopié de l'affichage de course.py : pas, vitesse (mm/s), distance depuis le départ (mm).
    /// Ce sont toutes les lignes que le programme affiche pour S01 (pas 1 à 20, puis 44 à 60).
    /// </summary>
    private static readonly (int Pas, int VitesseMm, int DistanceMm)[] S01SelonCoursePy =
    {
        (1, 500, 50), (2, 986, 149), (3, 1458, 294), (4, 1916, 486), (5, 2361, 722), (6, 2794, 1001), (7, 3214, 1323),
        (8, 3622, 1685), (9, 4019, 2087), (10, 4404, 2527), (11, 4778, 3005), (12, 5141, 3519), (13, 5495, 4069),
        (14, 5838, 4652), (15, 6171, 5269), (16, 6494, 5919), (17, 6809, 6600), (18, 7000, 7300), (19, 7000, 8000),
        (20, 7000, 8700), (44, 7000, 25500), (45, 7000, 26200), (46, 6500, 26850), (47, 5900, 27440), (48, 5300, 27970),
        (49, 4700, 28440), (50, 4100, 28850), (51, 3500, 29200), (52, 2900, 29490), (53, 2300, 29720), (54, 1700, 29890),
        (55, 1100, 30000), (56, 0, 30000), (57, 0, 30000), (58, 0, 30000), (59, 0, 30000), (60, 0, 30000),
    };

    [Fact(DisplayName = "R8 (S01) contre course.py, pas par pas : à chacun des 37 pas que le programme affiche, la distance du journal est la sienne au centimètre, et la vitesse lue sur deux trames aussi")]
    public void R8_S01_PasParPasCommeCoursePy()
    {
        long[] x = XDeA7(Trames(Depot.Racine, "s01"));
        foreach ((int pas, int vitesseMm, int distanceMm) in S01SelonCoursePy)
        {
            // Le journal arrondit au centimètre : au plus 5 mm entre sa position et celle du programme.
            long ecart = Math.Abs((x[pas] + 1500) * 10 - distanceMm);
            Assert.True(ecart <= 5, $"Pas {pas} : le journal donne {(x[pas] + 1500) * 10} mm depuis le départ, course.py {distanceMm} mm.");
            // La vitesse ne s'écrit pas dans le journal : elle se lit sur deux trames (deux arrondis : 1 cm, soit 0,1 m/s).
            long ecartDeVitesse = Math.Abs((x[pas] - x[pas - 1]) * 100 - vitesseMm);
            Assert.True(ecartDeVitesse <= 100, $"Pas {pas} : le journal donne {(x[pas] - x[pas - 1]) * 100} mm/s, course.py {vitesseMm} mm/s.");
        }
    }

    [Fact(DisplayName = "R8 (S01) : A7 part de (5 ; 0) au motif « impose », démarre vivement (5 cm au pas 1, au lieu de 4), atteint 7 m/s au pas 18 après 7,30 m et la garde jusqu'au pas 45")]
    public void R8_S01_Acceleration()
    {
        Trame[] trames = Trames(Depot.Racine, "s01");
        Assert.Equal(81, trames.Length);
        long[] x = XDeA7(trames);
        Assert.Equal(-1500, x[0]);
        // Pas 1 : 5 m/s² pendant 0,1 s font 0,5 m/s, soit 5 cm. Avant la retouche : 4 cm.
        Assert.Equal(-1495, x[1]);
        // L'accélération baisse à mesure qu'il va vite : il met plus d'un pas, et chaque pas gagne moins que le précédent.
        for (int k = 2; k <= 17; k++)
        {
            long gain = (x[k] - x[k - 1]) - (x[k - 1] - x[k - 2]);
            Assert.True(gain >= 2 && gain <= 6, $"Au pas {k}, le déplacement gagne {gain} cm.");
        }
        Assert.True((x[2] - x[1]) - (x[1] - x[0]) > (x[17] - x[16]) - (x[16] - x[15]), "Le démarrage devrait être plus vif que la fin de l'accélération.");
        // Pas 18 : 7 m/s, après 7,30 m (6,82 m avant la retouche). Il y reste jusqu'au pas 45 (70 cm par pas).
        Assert.Equal(-1500 + 730, x[18]);
        Assert.True(x[17] - x[16] < 70);
        for (int k = 18; k <= 45; k++)
            Assert.Equal(70, x[k] - x[k - 1]);
        // Premier pas de freinage : le pas 46 (6,5 m/s).
        Assert.Equal(65, x[46] - x[45]);
        // La course est droite : v reste à 0.
        Assert.All(trames, t => Assert.Equal(0, t.JoueursA.Single().Position.Y));
    }

    [Fact(DisplayName = "R87 (S01) : un joueur à la cible imposée porte le motif « impose » à chaque trame jouée, et non « placement »")]
    public void R87_S01_MotifImpose()
    {
        Trame[] trames = Trames(Depot.Racine, "s01");
        Assert.Equal("null", trames[0].JoueursA.Single().ChampsAjoutes[0].Valeur.EnJson());
        Assert.All(trames.Skip(1), t => Assert.Equal("\"impose\"", t.JoueursA.Single().ChampsAjoutes[0].Valeur.EnJson()));
        Assert.DoesNotContain("impose", ListeDActions.MotifsEtape1);
    }

    [Fact(DisplayName = "R8 (S01) : la vitesse de A7 ne gagne jamais plus de 0,5 m/s et ne perd jamais plus de 0,6 m/s d'un pas au suivant, sauf l'arrêt net, sous 1,2 m/s")]
    public void R8_S01_ChangementDeVitesseBorne()
    {
        long[] x = XDeA7(Trames(Depot.Racine, "s01"));
        int arretsNets = 0;
        for (int k = 2; k < x.Length; k++)
        {
            long avant = x[k - 1] - x[k - 2], apres = x[k] - x[k - 1];
            // Chaque position du journal est arrondie au centimètre : 2 cm de marge sur un changement.
            if (apres >= avant)
                Assert.True(apres - avant <= 5 + 2, $"Au pas {k}, le déplacement gagne {apres - avant} cm en un pas.");
            else if (apres == 0 && avant <= 12)
                arretsNets++;
            else
                Assert.True(avant - apres <= 6 + 2, $"Au pas {k}, le déplacement perd {avant - apres} cm en un pas.");
        }
        Assert.Equal(1, arretsNets);
    }

    [Fact(DisplayName = "R8 (S01) : A7 est posé sur sa cible (35 ; 0) au pas 55, au centimètre, après un dernier pas de 11 cm (1,1 m/s : arrêt sec), et n'en bouge plus jusqu'au pas 80")]
    public void R8_S01_FinitSurLaCible()
    {
        long[] x = XDeA7(Trames(Depot.Racine, "s01"));
        Assert.Equal(1489, x[54]);
        for (int k = 55; k <= 80; k++) Assert.Equal(1500, x[k]);
    }

    /// <summary>S01 avec un autre départ : vitesse de départ (m/s, vers la cible) et cible à « distance » mètres de (5 ; 0).</summary>
    private static long[] CourseDeS01(double vitesseDeDepart, int distance)
    {
        string racine = Depot.CopieDesDonnees();
        Depot.Remplacer(racine, "donnees/situations/s01.json", "\"vitesse\": [0, 0]", $"\"vitesse\": [{vitesseDeDepart.ToString(System.Globalization.CultureInfo.InvariantCulture)}, 0]");
        Depot.Remplacer(racine, "donnees/situations/s01.json", "\"cible\": [35, 0]", $"\"cible\": [{5 + distance}, 0]");
        return XDeA7(Trames(racine, "s01"));
    }

    [Theory(DisplayName = "R8 : ne dépasse jamais la cible, n'en repart pas. S01 (posé au pas 55), variante vitesse 90 (pas 51), départ lancé à 7 m/s vers une cible à 12 m (pas 22)")]
    [InlineData("s01", 0.0, 30, 55)]
    [InlineData("s01-vitesse-90", 0.0, 30, 51)]
    [InlineData("s01", 7.0, 12, 22)]
    public void R8_NeDepasseJamaisLaCibleNEnRepartPas(string situation, double vitesseDeDepart, int distance, int pasDePose)
    {
        long[] x = vitesseDeDepart == 0.0 ? XDeA7(Trames(Depot.Racine, situation)) : CourseDeS01(vitesseDeDepart, distance);
        long cible = -1500 + distance * 100;
        // Jamais plus loin que la cible, à aucun pas.
        Assert.Equal(cible, x.Max());
        // Jamais de recul : il avance à chaque pas jusqu'à la cible.
        for (int k = 1; k <= pasDePose; k++) Assert.True(x[k] > x[k - 1], $"Au pas {k}, le joueur n'avance pas.");
        // Posé au pas annoncé, pas avant ; il n'en repart pas.
        Assert.True(x[pasDePose - 1] < cible);
        for (int k = pasDePose; k < x.Length; k++) Assert.Equal(cible, x[k]);
    }

    [Fact(DisplayName = "R8, cas limite voulu : lancé à 7 m/s vers une cible à 3 m, trop proche pour s'arrêter, A7 la dépasse de 74 cm (pas 11), fait demi-tour, se pose dessus au pas 18 sans repasser de l'autre côté")]
    public void R8_CibleTropProche()
    {
        long[] x = CourseDeS01(7.0, 3);
        long cible = -1500 + 300;
        Assert.Equal(cible + 74, x.Max());
        Assert.Equal(11, Array.IndexOf(x, x.Max()));
        // Au retour, il ne repasse pas de l'autre côté de la cible.
        for (int k = 11; k < x.Length; k++) Assert.True(x[k] >= cible);
        Assert.True(x[17] > cible);
        for (int k = 18; k < x.Length; k++) Assert.Equal(cible, x[k]);
    }

    [Fact(DisplayName = "R8, vitesse d'approche : plafond loin de la cible ; 6,5 m/s à 3,8 m (premier pas de freinage de S01) ; « d'arrivée » à 11 cm (1,1 m/s) ; nulle sans freinage possible")]
    public void R8_VitesseDApproche()
    {
        // b = 0,6 m/s par pas, s = 1,2 m/s, plafond 7 m/s : les valeurs de S01.
        Assert.Equal((7.0, false), PhysiqueDuPas.VitesseDApproche(30.0, 0.6, 1.2, 7.0));
        (double v, bool arrive) = PhysiqueDuPas.VitesseDApproche(3.8, 0.6, 1.2, 7.0);
        Assert.Equal(6.5, v, 9);
        Assert.False(arrive);
        // Partir à 6,5 m/s puis perdre 0,6 par pas jusqu'à 1,1 m/s : 0,65 + 0,59 + … + 0,11 = 3,8 m tout juste.
        double parcouru = 0.0;
        for (double w = 6.5; w > 1.0; w -= 0.6) parcouru += w * 0.1;
        Assert.Equal(3.8, parcouru, 9);
        (v, arrive) = PhysiqueDuPas.VitesseDApproche(0.11, 0.6, 1.2, 7.0);
        Assert.Equal(1.1, v, 9);
        Assert.True(arrive);
        // Un plafond bas (allure réduite) joue avant l'arrivée : ce n'est pas une vitesse d'arrivée.
        Assert.Equal((0.5, false), PhysiqueDuPas.VitesseDApproche(0.11, 0.6, 1.2, 0.5));
        Assert.Equal((0.0, false), PhysiqueDuPas.VitesseDApproche(30.0, 0.0, 1.2, 7.0));
    }

    [Fact(DisplayName = "Mécanisme de deplacement.part_demarrage : à 0, même graine, l'accélération de S01 redevient constante (0,4 m/s par pas, 6,82 m au pas 18) ; A7 se pose au pas 56 au lieu de 55")]
    public void MecanismeDeLaPartDeDemarrage()
    {
        string racine = Depot.CopieDesDonnees();
        EcrireReglage(racine, "deplacement.part_demarrage", "0");
        long[] x = XDeA7(Trames(racine, "s01"));
        // La distance après k pas vaut 0,04 × (1 + 2 + … + k) mètres.
        for (int k = 1; k <= 17; k++) Assert.Equal(-1500 + 2 * k * (k + 1), x[k]);
        Assert.Equal(-1500 + 682, x[18]);
        Assert.Equal(1500, x.Max());
        Assert.Equal(56, Array.IndexOf(x, 1500L));
    }

    [Fact(DisplayName = "Mécanisme de deplacement.part_freinage : à 1 (freinage égal à l'accélération), même graine, A7 freine plus tôt dans S01 et se pose au pas 57 au lieu de 55, toujours sans dépasser")]
    public void MecanismeDeLaPartDeFreinage()
    {
        string racine = Depot.CopieDesDonnees();
        EcrireReglage(racine, "deplacement.part_freinage", "1.0");
        long[] x = XDeA7(Trames(racine, "s01"));
        // Il freine dès le pas 43 (67 cm au lieu de 70) ; avec 1,5 il court encore à 7 m/s au pas 45.
        Assert.Equal(70, x[42] - x[41]);
        Assert.Equal(67, x[43] - x[42]);
        Assert.Equal(1500, x.Max());
        Assert.Equal(57, Array.IndexOf(x, 1500L));
        Assert.Equal(1500, x[80]);
    }

    [Fact(DisplayName = "Mécanisme de deplacement.vitesse_arret_net : à 0, même graine, l'arrêt de S01 est moins sec (dernier pas de 5 cm au lieu de 11) et A7 se pose au pas 56 au lieu de 55")]
    public void MecanismeDeLaVitesseDArretNet()
    {
        string racine = Depot.CopieDesDonnees();
        EcrireReglage(racine, "deplacement.vitesse_arret_net", "0");
        long[] x = XDeA7(Trames(racine, "s01"));
        Assert.Equal(1500, x.Max());
        Assert.Equal(56, Array.IndexOf(x, 1500L));
        Assert.Equal(5, x[56] - x[55]);
        Assert.Equal(1500, x[80]);
    }

    [Theory(DisplayName = "R8 : un réglage de course impossible arrête la situation avant de jouer, en français (part_demarrage à 1, part_freinage à 0, vitesse_arret_net négative)")]
    [InlineData("deplacement.part_demarrage", "1", "un nombre de 0 inclus à 1 exclu")]
    [InlineData("deplacement.part_demarrage", "-0.1", "un nombre de 0 inclus à 1 exclu")]
    [InlineData("deplacement.part_freinage", "0", "un nombre plus grand que zéro")]
    [InlineData("deplacement.vitesse_arret_net", "-1", "un nombre positif ou nul")]
    public void R8_ReglageDeCourseImpossible(string nom, string valeur, string attendu)
    {
        string racine = Depot.CopieDesDonnees();
        EcrireReglage(racine, nom, valeur);
        var r = Lancer(racine, "situation", "s01", "--graine", "1", "--sans-ouvrir");
        Assert.Equal(1, r.Code);
        Assert.Contains($"Le réglage « {nom} » du moteur agents a une valeur avec laquelle la physique ne peut pas calculer", r.Erreurs);
        Assert.Contains($"Attendu : {attendu}", r.Erreurs);
        Assert.DoesNotContain("   at ", r.Erreurs);
        Assert.Equal("", r.Sortie);
    }

    [Fact(DisplayName = "R7 (S01, variante vitesse 90) : A7 monte à 8,6 m/s au pas 22 après 10,80 m, freine au pas 38, fait un petit pas final de 6 cm et se pose au pas 51, quatre pas plus tôt qu'à 50")]
    public void R7_S01_Vitesse90ArrivePlusTot()
    {
        long[] x = XDeA7(Trames(Depot.Racine, "s01-vitesse-90"));
        Assert.Equal(84, x[21] - x[20]);
        Assert.Equal(-1500 + 1080, x[22]);
        for (int k = 22; k <= 37; k++) Assert.Equal(86, x[k] - x[k - 1]);
        // Premier pas de freinage : 8,4 m/s. Puis 0,6 m/s de moins par pas, jusqu'à 1,2 m/s au pas 50.
        Assert.Equal(84, x[38] - x[37]);
        Assert.Equal(12, x[50] - x[49]);
        // Le petit pas final (R8) : 5,8 cm pour se poser exactement, écrit 6 cm dans le journal.
        Assert.Equal(6, x[51] - x[50]);
        Assert.Equal(51, Array.IndexOf(x, 1500L));
        Assert.Equal(1500, x.Max());
        for (int k = 51; k <= 80; k++) Assert.Equal(1500, x[k]);
    }

    [Fact(DisplayName = "R9 (S01, variante cible hors du terrain) : A7 court vers (45 ; 0), est arrêté sur la ligne en (40 ; 0) au pas 58 et n'en sort jamais")]
    public void R9_S01_CibleDehors()
    {
        long[] x = XDeA7(Trames(Depot.Racine, "s01-cible-dehors"));
        Assert.All(x, v => Assert.True(v <= 2000));
        Assert.Equal(58, Array.IndexOf(x, 2000L));
        for (int k = 58; k <= 80; k++) Assert.Equal(2000, x[k]);
    }

    [Fact(DisplayName = "1.2a (S01) : une situation sans ballon se joue ; la trame écrit le ballon « absent », au centre, et aucun événement avant la fermeture (sans ballon : la seule ligne « fin_de_periode »)")]
    public void S01_BallonAbsent()
    {
        List<LigneDuJournal> lignes = Jouer(Depot.Racine, "s01");
        Assert.Empty(FermetureDeSituation.EvenementsAvant(lignes));
        Evenement fermeture = Assert.Single(lignes.OfType<Evenement>());
        Assert.Equal((FermetureDeSituation.FinDePeriode, 80L), (fermeture.Genre, fermeture.Pas));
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

    /// <summary>Une Décision d'essai qui ne tente aucun geste : le porteur garde le ballon (depuis la tâche 1.4c1, la vraie Décision le ferait jouer).</summary>
    private sealed class SansGeste : IDecision
    {
        public Intention Decider(PhotoDeLInstant photo, JoueurVu joueur, Hasard flux) => Intention.NeRienFaire(joueur);
    }

    [Fact(DisplayName = "R1 (opération 4) : un ballon tenu prend à chaque pas la nouvelle position de son porteur")]
    public void R1_BallonTenuSuitSonPorteur()
    {
        string racine = Depot.CopieDesDonnees();
        Depot.Remplacer(racine, "donnees/situations/s01.json", "\"ballon\": null",
            "\"ballon\": { \"etat\": \"tenu\", \"porteur\": { \"equipe\": \"A\", \"numero\": 7 }, \"position\": null, \"hauteur\": 0, \"vitesse\": [0, 0, 0], \"remise\": null }");
        // Le porteur ne tente aucun geste : seul son déplacement, imposé par la situation, joue.
        Trame[] trames = Jouer(racine, "s01", 1, new SansGeste()).OfType<Trame>().ToArray();
        Assert.All(trames, t => Assert.Equal(t.JoueursA.Single().Position, t.Ballon.Position));
        Assert.Equal(new PointCm(1500, 0), trames[^1].Ballon.Position);
        // Tenu jusqu'à la fermeture de la situation, qui le rend mort à la dernière trame, sans le déplacer.
        Assert.All(trames[..^1], t => Assert.Equal("\"tenu\"", t.Ballon.ChampsAjoutes.Single(c => c.Nom == "etat").Valeur.EnJson()));
        Assert.Equal("\"mort\"", trames[^1].Ballon.ChampsAjoutes.Single(c => c.Nom == "etat").Valeur.EnJson());
    }

    /// <summary>Une Décision d'essai : court vers la droite au motif « placement », puis, à partir d'un pas, avec un motif qui n'existe pas.</summary>
    private sealed class CourtPuisDemandeLImpossible : IDecision
    {
        public Intention Decider(PhotoDeLInstant photo, JoueurVu joueur, Hasard flux) =>
            new(new Deplacement(joueur.X + 30.0, joueur.Y, 1.0, photo.Pas < 20 ? "placement" : "flanerie"), null);
    }

    [Fact(DisplayName = "Règle 5 du contrat : le déplacement refusé d'un joueur qui court n'est pas remplacé par un autre ; il ne vise plus rien, freine de 0,6 m/s par pas et s'arrête net sous 1,2 m/s")]
    public void DeplacementRefuseEnPleineCourse()
    {
        string racine = Depot.CopieDesDonnees();
        Depot.Remplacer(racine, "donnees/situations/s01.json", "\"cible\": [35, 0], \"allure\": 1,", "\"cible\": null, \"allure\": null,");
        List<LigneDuJournal> lignes = Jouer(racine, "s01", 1, new CourtPuisDemandeLImpossible());
        long[] x = XDeA7(lignes.OfType<Trame>().ToArray());
        // Pas 1 à 20 : il court (7 m/s dès le pas 18). Pas 21 et suivants : refusé à chaque pas, et compté.
        Assert.Equal(70, x[20] - x[19]);
        Assert.Equal(60, FermetureDeSituation.EvenementsAvant(lignes).Length);
        Assert.Equal(21, lignes.OfType<Evenement>().First().Pas);
        // 7 m/s, moins 0,6 par pas : 6,4 au pas 21, 1,0 au pas 30. Sous 1,2 m/s, arrêt net : il ne bouge plus dès le pas 31.
        Assert.Equal(64, x[21] - x[20]);
        Assert.Equal(10, x[30] - x[29]);
        for (int k = 31; k <= 80; k++) Assert.Equal(x[30], x[k]);
    }

    // ------------------------------------------------------------------ S02 : le ballon au sol (R12, R16)

    [Fact(DisplayName = "R12 (S02), récrite le 2026-12-11 : le ballon lancé au sol à 12 m/s de (5 ; 0) s'arrête à 35,59 mètres de son départ, en (40,59 ; 0), au pas 93 (avant : 48 m au pas 80), et n'en bouge plus ; il freine fort d'abord, doucement à la fin")]
    public void R12_S02_TrenteCinqMetresCinquanteNeuf()
    {
        List<LigneDuJournal> lignes = Jouer(Depot.Racine, "s02");
        Trame[] trames = lignes.OfType<Trame>().ToArray();
        Assert.Equal(121, trames.Length);
        Assert.Empty(FermetureDeSituation.EvenementsAvant(lignes));
        long[] x = trames.Select(t => t.Ballon.Position.X).ToArray();
        // Terrain de 60 : (5 ; 0) est en x = −25 m ; (40,59 ; 0) en x = +10,59 m.
        Assert.Equal(-2500, x[0]);
        // Pas 1 : r = 0,4 + 0,17 × 12 + 0,009 × 144 = 3,736 m/s² ; la vitesse passe de 12 à 11,6264 m/s ;
        // le ballon avance de 0,1 × (12 + 11,6264) / 2 = 1,1813 m.
        Assert.Equal(-2500 + 118, x[1]);
        // Valeurs de specs/moteur-de-match/calculs/ballon.py (« VALEURS À REPORTER ») : 35,59 m, pas 93.
        for (int k = 93; k <= 120; k++) Assert.Equal(1059, x[k]);
        Assert.Equal(3559, x[120] - x[0]);
        // Il ralentit sans cesse : chaque pas est plus court que le précédent, au centimètre d'arrondi près.
        for (int k = 2; k <= 93; k++) Assert.True(x[k] - x[k - 1] <= x[k - 1] - x[k - 2] + 1, $"Le ballon accélère au pas {k}.");
        // « Il freine fort quand il va vite, doucement à la fin » : il perd 3,6 m/s pendant la première seconde
        // (12 → 8,8 m/s : 10,3 m parcourus), et il lui faut encore plus de trois secondes pour finir ses deux derniers mètres.
        Assert.InRange(x[10] - x[0], 1020, 1040);
        Assert.True(x[60] < 1059 - 200 + 100 && x[60] > 1059 - 300, $"Au pas 60 le ballon est en x = {x[60]} cm.");
        Assert.All(trames, t =>
        {
            Assert.Equal(0, t.Ballon.Position.Y);
            Assert.Equal(0, t.Ballon.HauteurCm);
            Assert.Empty(t.JoueursA);
        });
    }

    [Fact(DisplayName = "R12 : au dernier pas, où la baisse amènerait la vitesse sous zéro, le ballon parcourt vitesse² / (2 × ralentissement) et s'arrête : lancé à 1 m/s, il s'arrête après 96 cm, au pas 21")]
    public void R12_DernierPas()
    {
        string racine = Depot.CopieDesDonnees();
        Depot.Remplacer(racine, "donnees/situations/s02.json", "\"vitesse\": [12, 0, 0]", "\"vitesse\": [1, 0, 0]");
        long[] x = Trames(racine, "s02").Select(t => t.Ballon.Position.X).ToArray();
        // calculs/ballon.py : 0,9638 m en 21 pas ; le dernier pas, plus court que 0,1 s, ajoute 0,6 mm.
        Assert.Equal(-2500 + 96, x[21]);
        Assert.True(x[10] < x[11]);
        Assert.Equal(x[21], x[120]);
    }

    [Fact(DisplayName = "R12, le calcul d'un pas : ralentissement lu sur la vitesse du début (0,4 + 0,17 w + 0,009 w²), moyenne des vitesses, et dernier pas ; la vitesse à une distance et la vitesse de frappe de R52 retrouvent calculs/ballon.py")]
    public void R12_R52_CalculDUnPas()
    {
        var donnees = new DonneesDuJeu(Depot.Racine);
        EntreeDuMatch entree = CommandeSituation.Entree(donnees, Moteur(), donnees.LireSituation("s02"), 1);
        var physique = new PhysiqueDuPas(new LecteurDeReglages(entree.ReglagesMoteur));
        Assert.Equal(3.736, physique.Ralentissement(12.0), 9);
        (double distance, double apres, double r) = physique.PasDeRoulement(12.0, 0.1);
        Assert.Equal(11.6264, apres, 9);
        Assert.Equal(1.18132, distance, 9);
        Assert.Equal(3.736, r, 9);
        // Dernier pas : à 0,05 m/s, r = 0,4085225 ; la baisse (0,0409) dépasse presque toute la vitesse… non : elle est plus petite, le ballon roule encore.
        Assert.True(physique.PasDeRoulement(0.05, 0.1).Apres > 0.0);
        // À 0,04 m/s, la baisse (0,04068) dépasse la vitesse : il parcourt 0,04² / (2 × 0,4068144) et s'arrête.
        (distance, apres, r) = physique.PasDeRoulement(0.04, 0.1);
        Assert.Equal(0.0, apres);
        Assert.Equal(0.04 * 0.04 / (2.0 * r), distance, 12);
        // R52, « vitesse à d pour un départ w0 » : 0 si le ballon s'arrête avant.
        Assert.Equal(0.0, physique.VitesseALaDistance(40.0, 12.0));
        Assert.InRange(physique.VitesseALaDistance(35.0, 12.0), 0.1, 1.0);
        // R52, vitesse de frappe (valeurs du programme) : 10 m → 12,08 ; 15 m → 13,70 ; 17 m → 14,37 ; 20 m → 15,38 ; 25 m → 17,13.
        Assert.Equal(12.0847, physique.VitesseDeFrappe(10.0), 3);
        Assert.Equal(13.7028, physique.VitesseDeFrappe(15.0), 3);
        Assert.Equal(14.3672, physique.VitesseDeFrappe(17.0), 3);
        Assert.Equal(15.3819, physique.VitesseDeFrappe(20.0), 3);
        Assert.Equal(17.1272, physique.VitesseDeFrappe(25.0), 3);
        // Garantie de R52 : frappée ainsi, la passe arrive à « passe.vitesse_arrivee » (9 m/s), jamais plus vite.
        foreach (double d in new[] { 5.0, 10.0, 20.0, 30.0, 40.0 })
            Assert.Equal(9.0, physique.VitesseALaDistance(d, physique.VitesseDeFrappe(d)), 6);
        // Passe très longue : le plafond « passe.vitesse_max » (25 m/s), atteint à partir de 46 m ; le ballon arrive moins vite, ou s'arrête avant.
        Assert.True(physique.VitesseDeFrappe(45.0) < 25.0);
        Assert.Equal(25.0, physique.VitesseDeFrappe(46.0));
        Assert.Equal(25.0, physique.VitesseDeFrappe(60.0));
        Assert.Equal(25.0, physique.VitesseDeFrappe(80.0));
        Assert.Equal(0.0, physique.VitesseALaDistance(71.2, 25.0));
        Assert.True(physique.VitesseALaDistance(71.0, 25.0) > 0.0);
    }

    [Fact(DisplayName = "R16 : la trajectoire au sol est droite ; lancé à 5 m/s en biais (3 ; 4), le ballon s'arrête à 12,35 m, sur la droite de son départ")]
    public void R16_TrajectoireDroite()
    {
        string racine = Depot.CopieDesDonnees();
        Depot.Remplacer(racine, "donnees/situations/s02.json", "\"vitesse\": [12, 0, 0]", "\"vitesse\": [3, 4, 0]");
        Trame[] trames = Trames(racine, "s02");
        // calculs/ballon.py : 12,3536 m le long de (0,6 ; 0,8) : 7,41 m en u, 9,88 m en v. Dans le journal, y = −v.
        Assert.Equal(new PointCm(-2500 + 741, -988), trames[^1].Ballon.Position);
        Assert.All(trames, t =>
        {
            // Sur la droite : 4 × (x − x0) = −3 × y, à l'arrondi au centimètre près (4 × 0,5 + 3 × 0,5 cm).
            long ecart = Math.Abs(4 * (t.Ballon.Position.X + 2500) + 3 * t.Ballon.Position.Y);
            Assert.True(ecart <= 4, $"Au pas {t.Pas}, le ballon est à côté de sa droite.");
        });
    }

    [Theory(DisplayName = "Mécanisme des trois réglages du roulement (R12) : même graine, une valeur changée, le ballon de S02 lancé à 8 m/s ne s'arrête plus à 22,51 m")]
    // Valeurs de calculs/ballon.py avec la valeur changée. Sans changement : 22,51 m. Part fixe doublée : 17,03 m.
    // Sans la part par vitesse : 49,34 m. Sans l'air : 26,33 m.
    [InlineData(null, null, 2251)]
    [InlineData("ballon.roulement_base", "0.8", 1703)]
    [InlineData("ballon.roulement_par_vitesse", "0", 4934)]
    [InlineData("ballon.air", "0", 2633)]
    public void MecanismeDuRoulement(string? nom, string? valeur, long arret)
    {
        string racine = Depot.CopieDesDonnees();
        if (nom != null) EcrireReglage(racine, nom, valeur!);
        Depot.Remplacer(racine, "donnees/situations/s02.json", "\"vitesse\": [12, 0, 0]", "\"vitesse\": [8, 0, 0]");
        Depot.Remplacer(racine, "donnees/situations/s02.json", "\"duree\": 120", "\"duree\": 160");
        Trame[] trames = Trames(racine, "s02");
        Assert.Equal(arret, trames[^1].Ballon.Position.X + 2500);
    }

    // ------------------------------------------------------------------ S03 : le ballon lobé (R13, R14, R16)

    [Fact(DisplayName = "R13 (S03) : le ballon lobé de 30 mètres vole 2 secondes, passe à 4,9 m de haut au sommet, au-dessus de A8 en (45 ; 0), et retombe en (60 ; 0) au pas 20")]
    public void R13_S03_Vol()
    {
        Trame[] trames = Trames(Depot.Racine, "s03");
        Assert.Equal(121, trames.Length);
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

    [Fact(DisplayName = "R14 (S03) : deux rebonds de plus en plus bas, à 30 puis 39 mètres du départ (sommets 1,23 m puis 0,31 m) ; à 41,7 mètres le ballon roule, et il s'arrête à 48,36 mètres, en (78,36 ; 0), au pas 84 (avant le 2026-12-11 : 45,20 m)")]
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
        for (int k = 35; k <= 120; k++) Assert.Equal(0, H(k));
        Assert.Equal(4170 + 32, X(36));
        // R12 récrite : lent, il freine doucement et roule 6,66 m (3,50 m avant), jusqu'en (78,36 ; 0), au pas 84
        // (valeur de calculs/ballon.py : 48,36 m du départ ; les hauteurs, elles, n'ont pas changé).
        Assert.True(X(56) > X(55));
        for (int k = 84; k <= 120; k++) Assert.Equal(4836, X(k));
        // Trajectoire droite (R16) ; les deux joueurs figés n'ont pas bougé ; aucun événement.
        Assert.All(trames, t => Assert.Equal(0, t.Ballon.Position.Y));
        Assert.All(trames, t => Assert.Equal(new PointCm(-2250, 0), t.JoueursA.Single(j => j.Numero == 7).Position));
        Assert.Empty(FermetureDeSituation.EvenementsAvant(lignes));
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

    [Fact(DisplayName = "R14, mécanisme de ballon.rebonds_max : à 0, le ballon de S03 ne rebondit pas ; il roule dès sa première retombée, à 9 m/s, et s'arrête 25,86 m plus loin")]
    public void R14_RebondsMaxAZero()
    {
        string racine = Depot.CopieDesDonnees();
        EcrireReglage(racine, "ballon.rebonds_max", "0");
        Trame[] trames = Trames(racine, "s03");
        Assert.All(trames.Skip(20), t => Assert.Equal(0, t.Ballon.HauteurCm));
        // calculs/ballon.py : lancé à 9 m/s, il roule 25,86 m après (60 ; 0) : (85,86 ; 0), soit x = 33,36 m, au pas 20 + 83.
        Assert.Equal(750 + 2586, trames[^1].Ballon.Position.X);
        Assert.Equal(750 + 2586, trames[103].Ballon.Position.X);
    }

    [Fact(DisplayName = "Mécanisme des réglages ballon.rebond et ballon.conservation_rebond : même graine, valeurs changées, le premier rebond de S03 est plus haut et plus long")]
    public void MecanismeDuRebond()
    {
        string racine = Depot.CopieDesDonnees();
        EcrireReglage(racine, "ballon.rebond", "0.8");
        EcrireReglage(racine, "ballon.conservation_rebond", "0.8");
        // 45 pas suffisent, et le ballon, qui rebondit plus loin, ne sort pas du terrain avant la fin.
        Depot.Remplacer(racine, "donnees/situations/s03.json", "\"duree\": 120", "\"duree\": 45");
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

    // Les deux tests qui affirmaient ici « la sortie et le ballon mort arrivent avec la tâche 1.4a » sont
    // remplacés par ceux de TestsDuBallonJoue (R63, R66) : la tâche 1.4a les a construits.

    // ------------------------------------------------------------------ les commandes de la tâche

    [Theory(DisplayName = "Commande 1.2a : « ./simu situation S01 », « S02 », « S03 » (majuscules admises) jouent, deux fois la même empreinte, et écrivent journal et page")]
    // Les événements comptés sont ceux de la fermeture : « fin_de_periode », précédée de « ballon_mort » s'il y a un ballon.
    [InlineData("S01", "s01", 80, 1)]
    [InlineData("S02", "s02", 120, 2)]
    [InlineData("S03", "s03", 120, 2)]
    public void CommandesDeLaTache(string tape, string fichier, int pas, int evenements)
    {
        string racine = Depot.CopieDesDonnees();
        var r1 = Lancer(racine, "situation", tape, "--graine", "1", "--sans-ouvrir");
        Assert.True(r1.Code == 0, r1.Erreurs);
        Assert.Contains($"Situation : {fichier.PadRight(24)}(donnees/situations/{fichier}.json)", r1.Sortie);
        Assert.Contains($"Situation jouée : {pas} pas simulés, {evenements} événements.", r1.Sortie);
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
