using Jeu.Donnees;
using Jeu.Noyau;
using Jeu.Progression;
using Xunit;
using static Jeu.Tests.Progression.Outils;

namespace Jeu.Tests.Progression;

/// <summary>Un test par règle numérotée de specs/progression/01-regles-progression.md (P1 à P45).</summary>
public class TestsDesRegles
{
    private const double Pres = 1e-9;

    private static JourneeDuJoueur Journee(int jour, JourDePlanning p, double minutes = 0.0, int? depuis = null) =>
        new(jour, p, minutes, StyleDeJeu.Neutre, depuis, 0.0, 50);

    [Fact(DisplayName = "P1 : l'âge ne change qu'au 1er juillet ; la semaine ne le touche pas")]
    public void P1()
    {
        ReglagesDeProgression r = Tout();
        Joueur j = Joueur(20);
        Cycle.FinDeSemaine(r, j, CreneauxDe(Planning.DeReference(r)), 0.5, Hasard.Flux(1, "f"));
        Assert.Equal(20, j.Age);
        Cycle.PremierJuillet(r, j, Hasard.Flux(1, "a"));
        Assert.Equal(21, j.Age);
    }

    [Fact(DisplayName = "P2 : dans un jour, la blessure du jour n'est pas décomptée le jour même ; une blessure d'avant l'est, après la fatigue")]
    public void P2()
    {
        ReglagesDeProgression r = Avec("p_fatigue", "p_blessures");
        Joueur j = Joueur();
        j.Blessure = new Blessure { Type = "quadriceps", D = 10, E = 10, JoursRestants = 3 };
        BilanDuJour b = Cycle.Jour(r, j, Journee(5, JourDePlanning.Repos), Hasard.Flux(1, "b"));
        Assert.Null(b.Blessure);
        Assert.Equal(2, j.Blessure!.JoursRestants);
        // Une blessure tirée ce jour : forcer le tirage avec un risque énorme (fragilité très haute).
        Joueur k = Joueur();
        k.Fragilite = 1e6;
        BilanDuJour b2 = Cycle.Jour(r, k, Journee(5, new JourDePlanning(Array.Empty<Creneau>(), true), 90), Hasard.Flux(1, "b"));
        Assert.NotNull(b2.Blessure);
        Assert.Equal(k.Blessure!.D, k.Blessure.JoursRestants);
        // La charge du match a été comptée avant la blessure (P2 a, b), puis la fatigue mise à jour (c).
        Assert.True(k.Fatigue > 0.0);
    }

    [Fact(DisplayName = "P3 : attributs réels bornés de 0 à 100 ; le moteur lit l'entier arrondi")]
    public void P3()
    {
        ReglagesDeProgression r = Avec("p_courbe_age");
        Joueur j = Joueur(16, 99.99, 200.0);
        j.VitesseProgression = 1.5;
        for (int w = 0; w < 52; w++) Variation.Semaine(r, j, Enumerable.Repeat(1.3, 22).ToArray(), 1.0);
        Assert.All(j.Valeurs, v => Assert.InRange(v, 0.0, 100.0));
        j.Valeurs[I("passe")] = 63.5;
        Assert.Equal(64, j.AttributPourLeMoteur("passe"));
        j.Valeurs[I("passe")] = 63.49;
        Assert.Equal(63, j.AttributPourLeMoteur("passe"));
    }

    [Fact(DisplayName = "P4 : onze interrupteurs, tous éteints dans le fichier ; tout éteint, une saison ne change rien")]
    public void P4()
    {
        Assert.Equal(11, Interrupteurs.Noms.Length);
        Assert.All(Fichier.Interrupteurs.EnListe(), b => Assert.False(b));
        Assert.Throws<ArgumentException>(() => Interrupteurs.ToutEteint.Avec("p_inconnu"));
        Assert.True(SimulationDEssai.ToutEteintFige(Fichier, Essai, 20, 1, 4));
    }

    [Fact(DisplayName = "P5 : la variation de base est celle du tableau, par famille et tranche d'âge")]
    public void P5()
    {
        ReglagesDeProgression r = Fichier;
        Assert.Equal(3.0, Variation.Base(r, Famille.Vit, 16));
        Assert.Equal(1.5, Variation.Base(r, Famille.Vit, 21));
        Assert.Equal(0.0, Variation.Base(r, Famille.Endu, 25));
        Assert.Equal(0.2, Variation.Base(r, Famille.Tech, 29));
        Assert.Equal(0.0, Variation.Base(r, Famille.Tech, 33));
        Assert.Equal(-2.0, Variation.Base(r, Famille.Vit, 33));
        Assert.Equal(-0.8, Variation.Base(r, Famille.Ment, 36));
        Assert.Equal(-0.8, Variation.Base(r, Famille.Ment, 41)); // âge > 36 : dernière ligne
        Assert.Equal(Famille.Endu, Attributs.FamilleDe(I("volume_de_course")));
        Assert.Equal(Famille.Vit, Attributs.FamilleDe(I("reflexes")));
        Assert.Equal(22, Attributs.Nombre);
    }

    [Fact(DisplayName = "P6 : âge courbe = âge + maturité - gardien, à l'entier inférieur, au moins 16")]
    public void P6()
    {
        ReglagesDeProgression r = Avec("p_courbe_age", "p_maturite");
        Joueur j = Joueur(15);
        Assert.Equal(16, Variation.AgeCourbe(r, j));
        j.Age = 19; j.Maturite = 1; // décalage 1 × (24 - 19) / 6 = 0,83 → 19,83 → 19
        Assert.Equal(19, Variation.AgeCourbe(r, j));
        j.Maturite = -2; // 19 - 1,67 = 17,33 → 17
        Assert.Equal(17, Variation.AgeCourbe(r, j));
    }

    [Fact(DisplayName = "P7 : aucune courbe par poste : le joueur de la progression n'a pas de poste")]
    public void P7()
    {
        Assert.DoesNotContain(typeof(Joueur).GetProperties(), p => p.Name.Contains("Poste", StringComparison.OrdinalIgnoreCase));
    }

    [Fact(DisplayName = "P8 : le gardien décale ses courbes de clamp(âge - 20, 0, 4) ans")]
    public void P8()
    {
        ReglagesDeProgression r = Avec("p_courbe_age");
        Joueur g = Joueur(22); g.Gardien = true;
        Assert.Equal(2.0, Variation.DecalageGardien(r, g));
        g.Age = 33;
        Assert.Equal(4.0, Variation.DecalageGardien(r, g));
        Assert.Equal(29, Variation.AgeCourbe(r, g));
        g.Age = 18;
        Assert.Equal(0.0, Variation.DecalageGardien(r, g));
    }

    [Fact(DisplayName = "P9 : maturité : plein jusqu'à 18 ans, nul à 24 ans ; bloc éteint : aucun décalage")]
    public void P9()
    {
        ReglagesDeProgression r = Avec("p_maturite");
        Joueur j = Joueur(16); j.Maturite = 2;
        Assert.Equal(2.0, Variation.DecalageMaturite(r, j));
        j.Age = 21;
        Assert.Equal(1.0, Variation.DecalageMaturite(r, j), Pres);
        j.Age = 24;
        Assert.Equal(0.0, Variation.DecalageMaturite(r, j));
        j.Age = 16;
        Assert.Equal(0.0, Variation.DecalageMaturite(Avec(), j));
    }

    [Fact(DisplayName = "P10 : le plafond freine les gains, pas les baisses ; au-dessus du plafond, aucun gain")]
    public void P10()
    {
        ReglagesDeProgression r = Avec("p_courbe_age");
        Assert.Equal(0.8, Variation.Frein(r, 82, 70), Pres);
        Joueur jeune = Joueur(18, 90.0, 80.0);
        Assert.Equal(0.0, Variation.DeltaHebdomadaire(r, jeune, I("passe"), 1.0, 0.5));
        Joueur vieux = Joueur(34, 90.0, 80.0);
        Assert.Equal(-2.5 / 52, Variation.DeltaHebdomadaire(r, vieux, I("vitesse"), 1.0, 0.5), Pres);
    }

    [Fact(DisplayName = "P11 : aléa annuel coupé à ± 2,5 alea_annuel, gain freiné par le plafond ; bloc éteint : rien")]
    public void P11()
    {
        Joueur j = Joueur(20, 50.0, 100.0);
        Variation.AleaAnnuel(Avec(), j, Hasard.Flux(1, "a"));
        Assert.All(j.Valeurs, v => Assert.Equal(50.0, v));
        ReglagesDeProgression r = Avec("p_alea");
        var h = Hasard.Flux(7, "a");
        double ecartMax = 0.0;
        for (int n = 0; n < 500; n++)
        {
            Joueur k = Joueur(20, 50.0, 100.0);
            Variation.AleaAnnuel(r, k, h);
            foreach (double v in k.Valeurs) ecartMax = Math.Max(ecartMax, Math.Abs(v - 50.0));
        }
        Assert.InRange(ecartMax, 1.0, 2.5 + Pres);
        // Au-dessus du plafond : le bruit ne peut que baisser.
        for (int n = 0; n < 50; n++)
        {
            Joueur k = Joueur(20, 60.0, 40.0);
            Variation.AleaAnnuel(r, k, h);
            Assert.All(k.Valeurs, v => Assert.True(v <= 60.0));
        }
    }

    [Fact(DisplayName = "P12 : vitesse_progression multiplie les gains seulement")]
    public void P12()
    {
        ReglagesDeProgression r = Avec("p_courbe_age");
        Joueur lent = Joueur(18); lent.VitesseProgression = 0.5;
        Joueur vif = Joueur(18); vif.VitesseProgression = 1.5;
        Assert.Equal(3.0, Variation.DeltaHebdomadaire(r, vif, 0, 1.0, 0.5) / Variation.DeltaHebdomadaire(r, lent, 0, 1.0, 0.5), Pres);
        lent.Age = vif.Age = 34;
        Assert.Equal(Variation.DeltaHebdomadaire(r, lent, 0, 1.0, 0.5), Variation.DeltaHebdomadaire(r, vif, 0, 1.0, 0.5));
    }

    [Fact(DisplayName = "P13 : formule hebdomadaire, gain et déclin")]
    public void P13()
    {
        ReglagesDeProgression r = Avec("p_courbe_age", "p_temps_de_jeu");
        Joueur j = Joueur(19, 60.0, 90.0);
        j.VitesseProgression = 1.2; j.Professionnalisme = 80;
        double attendu = 2.5 / 52 * 1.2 * 1.1 * (0.85 + 0.30 * 0.8) * 1.15 * 1.0;
        Assert.Equal(attendu, Variation.DeltaHebdomadaire(r, j, I("passe"), 1.1, 0.7), Pres);
        j.Age = 33;
        Assert.Equal(-2.0 / 52 * (1.3 - 0.3 * 1.3), Variation.DeltaHebdomadaire(r, j, I("vitesse"), 1.3, 0.7), Pres);
        Assert.Equal(0.91, 1.3 - 0.3 * 1.3, Pres); // « 0,91 à E = 1,3 »
    }

    [Fact(DisplayName = "P14 : ni le professionnalisme ni le coach ne changent le déclin au-delà de P13")]
    public void P14()
    {
        ReglagesDeProgression r = Avec("p_courbe_age");
        Joueur a = Joueur(34); a.Professionnalisme = 0;
        Joueur b = Joueur(34); b.Professionnalisme = 100;
        Assert.Equal(Variation.DeltaHebdomadaire(r, a, 0, 1.0, 0.5), Variation.DeltaHebdomadaire(r, b, 0, 1.0, 0.5));
        // Le volume de course d'un joueur de 33 ans baisse bien moins que sa vitesse (tableau P5).
        Assert.True(Variation.DeltaHebdomadaire(r, a, I("volume_de_course"), 1.0, 0.5) > Variation.DeltaHebdomadaire(r, a, I("vitesse"), 1.0, 0.5));
    }

    [Fact(DisplayName = "P15 : charge d'un créneau = poids du thème × poids de l'intensité")]
    public void P15()
    {
        ReglagesDeProgression r = Fichier;
        Assert.Equal(1.5 * 1.4, TauxDEntrainement.Charge(r, new Creneau(Theme.Physique, Intensite.Forte)), Pres);
        Assert.Equal(0.3 * 0.6, TauxDEntrainement.Charge(r, new Creneau(Theme.Recuperation, Intensite.Legere)), Pres);
        Assert.Equal(0.0, TauxDEntrainement.Charge(r, new Creneau(Theme.Repos, Intensite.Normale)));
        Assert.Equal(1.3, TauxDEntrainement.Charge(r, new Creneau(Theme.Opposition, Intensite.Normale)), Pres);
    }

    [Fact(DisplayName = "P16 : la semaine de référence donne E = 1 ; plancher 0,5, plafond 1,3 ; un bon coach donne E > 1 sans changer REF")]
    public void P16()
    {
        ReglagesDeProgression r = Avec("p_entrainement");
        Creneau[] reference = CreneauxDe(Planning.DeReference(r));
        Assert.All(TauxDEntrainement.Calculer(r, reference, null), e => Assert.Equal(1.0, e, Pres));
        Assert.All(TauxDEntrainement.Calculer(r, Array.Empty<Creneau>(), null), e => Assert.Equal(0.5, e));
        Creneau[] double_ = reference.Concat(reference).ToArray();
        Assert.All(TauxDEntrainement.Calculer(r, double_, null), e => Assert.Equal(1.3, e, Pres));
        Creneau[] bonCoach = reference.Select(c => c with { CoefCoach = 1.1 }).ToArray();
        Assert.All(TauxDEntrainement.Calculer(r, bonCoach, null), e => Assert.Equal(1.1, e, Pres));
        Assert.Equal(2.3, TauxDEntrainement.Reference(r, I("vitesse")), Pres);
        Assert.Equal(0.8, TauxDEntrainement.Reference(r, I("vision")), Pres);
        // Coups de pied arrêtés : passe, tir et timing seulement.
        Assert.Equal(0.3, TauxDEntrainement.Poids(r, Theme.CoupsDePiedArretes, I("tir")));
        Assert.Equal(0.0, TauxDEntrainement.Poids(r, Theme.CoupsDePiedArretes, I("dribble")));
        // Bloc éteint : E = 1 quelle que soit la semaine.
        Assert.All(TauxDEntrainement.Calculer(Avec(), Array.Empty<Creneau>(), null), e => Assert.Equal(1.0, e));
    }

    [Fact(DisplayName = "P17 : semaine à deux matchs : E recule ; un planning hors limites est refusé à la saisie")]
    public void P17()
    {
        ReglagesDeProgression r = Avec("p_entrainement");
        Planning deux = Essai.Semaines["deux_matchs"];
        deux.Valider(r);
        Assert.True(SimulationDEssai.MoyenneDeE(r, deux) < SimulationDEssai.MoyenneDeE(r, Planning.DeReference(r)));
        var n = new Creneau(Theme.Technique, Intensite.Normale);
        var l = new Creneau(Theme.Technique, Intensite.Legere);
        JourDePlanning vide = new(Array.Empty<Creneau>(), false), match = new(Array.Empty<Creneau>(), true);
        Planning Semaine(params JourDePlanning[] j) => new(j);
        Assert.Throws<PlanningRefuse>(() => Semaine(vide, vide, new(new[] { n }, true), vide, vide, vide, vide).Valider(r));
        Assert.Throws<PlanningRefuse>(() => Semaine(vide, new(new[] { l, l }, false), match, vide, vide, vide, vide).Valider(r));
        Assert.Throws<PlanningRefuse>(() => Semaine(vide, new(new[] { n }, false), match, vide, vide, vide, vide).Valider(r));
        var deuxN = new JourDePlanning(new[] { n, n }, false);
        Assert.Throws<PlanningRefuse>(() => Semaine(deuxN, deuxN, deuxN, deuxN, deuxN, deuxN, new(new[] { n, n, n }, false)).Valider(r));
        var opp = new JourDePlanning(new[] { new Creneau(Theme.Opposition, Intensite.Normale) }, false);
        Assert.Throws<PlanningRefuse>(() => Semaine(opp, opp, vide, vide, vide, vide, vide).Valider(r));
        // Le lundi qui suit un match le dimanche d'avant est un lendemain.
        Assert.Throws<PlanningRefuse>(() => Semaine(deuxN, vide, vide, vide, vide, vide, vide).Valider(r, matchAvant: true));
        Semaine(new(new[] { l }, false), match, new(new[] { new Creneau(Theme.Recuperation, Intensite.Normale) }, false), vide, vide, vide, vide).Valider(r);
    }

    [Fact(DisplayName = "P18 : l'axe individuel ajoute 0,3 à E de son attribut (plafond porté à 1,5) et 0,2 UA par semaine")]
    public void P18()
    {
        ReglagesDeProgression r = Avec("p_entrainement");
        Planning reference = Planning.DeReference(r);
        double[] e = TauxDEntrainement.Calculer(r, CreneauxDe(reference), "passe");
        Assert.Equal(1.3, e[I("passe")], Pres);
        Assert.Equal(1.0, e[I("tir")], Pres);
        Creneau[] beaucoup = CreneauxDe(reference).Concat(CreneauxDe(reference)).ToArray();
        Assert.Equal(1.5, TauxDEntrainement.Calculer(r, beaucoup, "passe")[I("passe")], Pres);
        // Cinq jours ont une séance : le vendredi (repos) et le samedi (match) n'en ont pas.
        Assert.Equal(0.2 / 5, reference.PartDeLAxeParJour(r, 0), Pres);
        Assert.Equal(0.0, reference.PartDeLAxeParJour(r, 4));
        Assert.Equal(0.0, reference.PartDeLAxeParJour(r, 5));
    }

    [Fact(DisplayName = "P19 : la présence du manager multiplie le terme de CE créneau par 1,05")]
    public void P19()
    {
        ReglagesDeProgression r = Avec("p_entrainement");
        Creneau[] presents = CreneauxDe(Planning.DeReference(r)).Select(c => c with { ManagerPresent = true }).ToArray();
        Assert.All(TauxDEntrainement.Calculer(r, presents, null), e => Assert.Equal(1.05, e, Pres));
    }

    [Fact(DisplayName = "P20 : m_minutes 0,7 / 1,0 / 1,15, linéaire ; 1 dès 24 ans ; réserve comptée 0,5")]
    public void P20()
    {
        ReglagesDeProgression r = Avec("p_temps_de_jeu");
        Assert.Equal(0.7, Variation.MMinutes(r, 20, 0.0), Pres);
        Assert.Equal(0.85, Variation.MMinutes(r, 20, 0.15), Pres);
        Assert.Equal(1.0, Variation.MMinutes(r, 20, 0.30), Pres);
        Assert.Equal(1.075, Variation.MMinutes(r, 20, 0.45), Pres);
        Assert.Equal(1.15, Variation.MMinutes(r, 23, 0.9), Pres);
        Assert.Equal(1.0, Variation.MMinutes(r, 24, 0.0));
        Assert.Equal(1.0, Variation.MMinutes(Avec(), 20, 0.0));
        Assert.Equal(0.5, Variation.PoidsDUneMinute(r, true));
        Assert.Equal(1.0, Variation.PoidsDUneMinute(r, false));
        Assert.Equal(1.0, Variation.PartDeMinutes(r, 90 * 38, 38), Pres);
        Assert.Equal(0.0, Variation.PartDeMinutes(r, 0, 0));
        // Le temps de jeu ne joue que sur les gains : un déclin n'en dépend pas.
        ReglagesDeProgression rc = Avec("p_courbe_age", "p_temps_de_jeu");
        Joueur j = Joueur(20);
        Assert.True(Variation.DeltaHebdomadaire(rc, j, 0, 1.0, 0.0) < Variation.DeltaHebdomadaire(rc, j, 0, 1.0, 0.6));
    }

    [Fact(DisplayName = "P21 : axe « nouveau poste » : +1 point d'aisance toutes les 6 semaines, jusqu'à 70")]
    public void P21()
    {
        ReglagesDeProgression r = Avec("p_entrainement");
        Joueur j = Joueur(); j.AxeIndividuel = "zone_3"; j.Aisance[2] = 40.0;
        for (int w = 0; w < 6; w++) Variation.Semaine(r, j, Enumerable.Repeat(1.0, 22).ToArray(), 0.5);
        Assert.Equal(41.0, j.Aisance[2], 1e-6);
        j.Aisance[2] = 69.9;
        Variation.Semaine(r, j, Enumerable.Repeat(1.0, 22).ToArray(), 0.5);
        Assert.Equal(70.0, j.Aisance[2]);
        Assert.Null(Variation.ZoneDeLAxe("zone_16"));
        Assert.Null(Variation.ZoneDeLAxe("passe"));
    }

    [Fact(DisplayName = "P22 : le pied faible ne monte que par son axe : +2 par an × frein, jusqu'à 30 ans")]
    public void P22()
    {
        ReglagesDeProgression r = Avec("p_entrainement");
        Joueur j = Joueur(25, 50.0, 80.0); j.AxeIndividuel = "pied_faible";
        for (int w = 0; w < 52; w++) Variation.Semaine(r, j, Enumerable.Repeat(1.0, 22).ToArray(), 0.5);
        Assert.Equal(52.0, j.PiedFaible, 1e-9); // + 2 : le frein vaut 1, le plafond est loin
        Joueur vieux = Joueur(31, 50.0, 80.0); vieux.AxeIndividuel = "pied_faible";
        Variation.Semaine(r, vieux, Enumerable.Repeat(1.0, 22).ToArray(), 0.5);
        Assert.Equal(50.0, vieux.PiedFaible);
        Joueur sansAxe = Joueur(25);
        Variation.Semaine(r, sansAxe, Enumerable.Repeat(1.0, 22).ToArray(), 0.5);
        Assert.Equal(50.0, sansAxe.PiedFaible);
    }

    [Fact(DisplayName = "P23 : taux de blessure d'une séance × 0,7 / 1,0 / 1,4 selon l'intensité, × 1,5 en opposition")]
    public void P23()
    {
        ReglagesDeProgression r = Fichier;
        double b = 3.5 * 1.5 / 1000.0;
        Assert.Equal(b * 0.7, Blessures.PBase(r, Exposition.DeSeance(new Creneau(Theme.Technique, Intensite.Legere))), Pres);
        Assert.Equal(b * 1.4 * 1.5, Blessures.PBase(r, Exposition.DeSeance(new Creneau(Theme.Opposition, Intensite.Forte))), Pres);
        Assert.Equal(0.0, Blessures.PBase(r, Exposition.DeSeance(new Creneau(Theme.Repos, Intensite.Normale))));
    }

    [Fact(DisplayName = "P24 : fatigue aiguë du jour, récupération accrue un jour de repos et avec le professionnalisme")]
    public void P24()
    {
        ReglagesDeProgression r = Avec("p_fatigue");
        Joueur j = Joueur(); j.Fatigue = 40.0; j.Professionnalisme = 50;
        FatigueEtForme.Jour(r, j, 2.5, false);
        Assert.Equal(40.0 * 0.75 + 7 * 2.5, j.Fatigue, Pres);
        Joueur k = Joueur(); k.Fatigue = 40.0; k.Professionnalisme = 100;
        FatigueEtForme.Jour(r, k, 0.0, true);
        Assert.Equal(40.0 * (1 - 0.35 * 1.1), k.Fatigue, Pres);
        Joueur z = Joueur(); z.Fatigue = 40.0;
        FatigueEtForme.Jour(Avec(), z, 5.0, false);
        Assert.Equal(40.0, z.Fatigue);
    }

    [Fact(DisplayName = "P25 : charge d'un match = 4,0 × minutes / 90 × (1 + 0,15 pressing + 0,10 tempo + 0,05 rotation)")]
    public void P25()
    {
        ReglagesDeProgression r = Fichier;
        Assert.Equal(4.0, FatigueEtForme.ChargeDUnMatch(r, 90, StyleDeJeu.Neutre), Pres);
        Assert.Equal(2.0 * 1.3, FatigueEtForme.ChargeDUnMatch(r, 45, new StyleDeJeu(1, 1, 1)), Pres);
    }

    [Fact(DisplayName = "P26 : fatigue de fond lente, Fe = min(100, fatigue + 0,5 × fatigue_fond)")]
    public void P26()
    {
        ReglagesDeProgression r = Avec("p_fatigue");
        Joueur j = Joueur(); j.FatigueFond = 50.0;
        FatigueEtForme.Jour(r, j, 1.0, true);
        Assert.Equal(50.0 * 0.95 + 0.9, j.FatigueFond, Pres);
        j.Fatigue = 90.0; j.FatigueFond = 40.0;
        Assert.Equal(100.0, FatigueEtForme.Fe(r, j));
        j.Fatigue = 20.0;
        Assert.Equal(40.0, FatigueEtForme.Fe(r, j), Pres);
    }

    [Fact(DisplayName = "P27 : attributs effectifs du match : fatigue, forme, bornes, malus VIT du retour anticipé ; 22 attributs seulement")]
    public void P27()
    {
        ReglagesDeProgression r = Avec("p_fatigue", "p_forme", "p_retour_anticipe");
        Joueur j = Joueur(25, 50.0); j.Fatigue = 100.0;
        SortedDictionary<string, double> e = FatigueEtForme.AttributsEffectifs(r, j);
        Assert.Equal(Attributs.Tous.OrderBy(n => n, StringComparer.Ordinal), e.Keys);
        Assert.Equal(50.0 * 0.88, e["vitesse"], Pres);
        Assert.Equal(50.0 * 0.88, e["volume_de_course"], Pres);
        Assert.Equal(50.0 * 0.95, e["sang_froid"], Pres);
        Assert.Equal(50.0, e["passe"], Pres);
        j.Fatigue = 0.0; j.Forme = 10.0;
        e = FatigueEtForme.AttributsEffectifs(r, j);
        Assert.Equal(52.5, e["passe"], Pres);
        j.Valeurs[I("tir")] = 99.0;
        Assert.Equal(100.0, FatigueEtForme.AttributsEffectifs(r, j)["tir"]);
        j.Forme = 0.0;
        j.Blessure = new Blessure { Type = "quadriceps", D = 10, E = 10, JoursRestants = 4, FRetour = 0.6 };
        Assert.Equal(50.0 * (1 - 0.2 * 0.4), FatigueEtForme.AttributsEffectifs(r, j)["vitesse"], Pres);
        Assert.Equal(50.0, FatigueEtForme.AttributsEffectifs(r, j)["passe"], Pres);
        j.Fatigue = 100; j.Forme = 10; j.Valeurs[I("tir")] = 50.0;
        Assert.All(FatigueEtForme.AttributsEffectifs(Avec(), j).Values, v => Assert.Equal(50.0, v));
    }

    [Fact(DisplayName = "P28 : forme bornée à ± 10, tirée chaque semaine, qui tend vers 4 × (rythme - 0,5) ; bloc éteint : rien")]
    public void P28()
    {
        ReglagesDeProgression r = Avec("p_forme");
        Joueur j = Joueur(); j.Minutes28j = 360;
        var h = Hasard.Flux(3, "forme");
        double somme = 0.0;
        for (int w = 0; w < 5000; w++)
        {
            FatigueEtForme.Forme(r, j, h);
            Assert.InRange(j.Forme, -10.0, 10.0);
            somme += j.Forme;
        }
        Assert.InRange(somme / 5000, 1.7, 2.3);
        Joueur k = Joueur(); k.Forme = 3.0;
        FatigueEtForme.Forme(Avec(), k, h);
        Assert.Equal(3.0, k.Forme);
    }

    [Fact(DisplayName = "P29 : dernier match à 4 jours ou moins : risque × 1,3 pour les types muscle seulement")]
    public void P29()
    {
        ReglagesDeProgression r = Avec("p_blessures");
        Joueur j = Joueur(24);
        Assert.Equal(1.3, Blessures.M(r, j, r.Type("ischio_structurel"), 100, 4), Pres);
        Assert.Equal(1.0, Blessures.M(r, j, r.Type("ischio_structurel"), 100, 5), Pres);
        Assert.Equal(1.0, Blessures.M(r, j, r.Type("contusion_cuisse"), 100, 2), Pres);
        Assert.Equal(6, r.Catalogue.Count(c => c.Muscle));
    }

    [Fact(DisplayName = "P30 : m_fatigue = 1 + 0,4 × x_F, jusqu'à × 1,4")]
    public void P30()
    {
        ReglagesDeProgression r = Avec("p_blessures", "p_fatigue");
        Joueur j = Joueur(24); j.Fatigue = 100.0;
        Assert.Equal(1.4, Blessures.M(r, j, r.Type("autre_leger"), 100, null), Pres);
        j.Fatigue = 70.0; // x_F = 0,5
        Assert.Equal(1.2, Blessures.M(r, j, r.Type("autre_leger"), 100, null), Pres);
    }

    [Fact(DisplayName = "P31 : le professionnalisme ne change pas le risque de blessure")]
    public void P31()
    {
        ReglagesDeProgression r = Tout();
        Joueur a = Joueur(); a.Professionnalisme = 0;
        Joueur b = Joueur(); b.Professionnalisme = 100;
        var p = new double[24];
        Assert.Equal(Blessures.PTotal(r, a, Exposition.DeMatch(90), 10, null, p), Blessures.PTotal(r, b, Exposition.DeMatch(90), 10, null, p));
    }

    [Fact(DisplayName = "P32 : risque par exposition : 26 pour 1 000 h de match, 3,5 à l'entraînement, séance de 1,5 h")]
    public void P32()
    {
        ReglagesDeProgression r = Fichier;
        Assert.Equal(0.039, Blessures.PBase(r, Exposition.DeMatch(90)), Pres);
        Assert.Equal(0.0195, Blessures.PBase(r, Exposition.DeMatch(45)), Pres);
        Assert.Equal(0.00525, Blessures.PBase(r, Exposition.DeSeance(new Creneau(Theme.Technique, Intensite.Normale))), Pres);
        Assert.Equal(26.0 / 3.5, 0.039 / 0.00525, 1e-6);
    }

    [Fact(DisplayName = "P33 : tirage : fréquence de blessure = p_total, type tiré selon s_T × M_T ; bloc éteint : aucun tirage")]
    public void P33()
    {
        ReglagesDeProgression r = Avec("p_blessures");
        var h = Hasard.Flux(11, "blessures");
        int n = 200000, blesses = 0, ischio = 0;
        Joueur modele = Joueur(24);
        double p = Blessures.PTotal(r, modele, Exposition.DeMatch(90), 0, 3, new double[24]);
        for (int i = 0; i < n; i++)
        {
            Joueur j = Joueur(24);
            BlessureSurvenue? b = Blessures.Tirer(r, j, Exposition.DeMatch(90), 0, 3, 50, h);
            if (b == null) continue;
            blesses++;
            if (b.Type.Id == "ischio_structurel") ischio++;
        }
        Assert.InRange(blesses / (double)n, p * 0.95, p * 1.05);
        double partIschio = 0.12 * 1.3 / (1.0 + 0.3 * 0.388); // les six types muscle (38,8 %) × 1,3 en période dense
        Assert.InRange(ischio / (double)blesses, partIschio * 0.9, partIschio * 1.1);
        Joueur k = Joueur(24);
        var avant = Hasard.Flux(1, "x");
        Assert.Null(Blessures.Tirer(Avec(), k, Exposition.DeMatch(90), 0, null, 50, avant));
        Assert.Equal(Hasard.Flux(1, "x").Suivant(), avant.Suivant()); // aucun tirage consommé
    }

    [Fact(DisplayName = "P34 : M_T = fragilité × fatigue × densité × âge × récidive × retour ; malus d'âge plafonné à 2 (cas limite : 2,6)")]
    public void P34()
    {
        ReglagesDeProgression r = Avec("p_blessures");
        Joueur j = Joueur(30); j.Fragilite = 1.6;
        Assert.Equal(1.6 * Maths.Puissance(1.1, 5), Blessures.M(r, j, r.Type("mollet"), 0, null), 1e-9);
        Assert.Equal(1.6, Blessures.M(r, j, r.Type("quadriceps"), 0, null), Pres);
        Joueur vieux = Joueur(34);
        Assert.Equal(2.0, Blessures.MAge(r, vieux, r.Type("ischio_structurel")));
        Assert.Equal(2.6, Blessures.M(r, vieux, r.Type("ischio_structurel"), 0, 4), Pres); // cas limite de la spec
        Assert.Equal(1.0, Blessures.MAge(r, Joueur(25), r.Type("ischio_structurel")));
    }

    [Fact(DisplayName = "P35 : catalogue de 24 blessures, parts qui somment à 100 ; légères 39,0 %, moyennes 57,1 %, graves 3,9 %")]
    public void P35()
    {
        ReglagesDeProgression r = Fichier;
        Assert.Equal(24, r.Catalogue.Count);
        Assert.Equal(100.0, r.Catalogue.Sum(c => c.Part), 1e-9);
        Assert.Equal(39.0, r.Catalogue.Where(c => c.Gravite == Gravite.Legere).Sum(c => c.Part), 1e-9);
        Assert.Equal(57.1, r.Catalogue.Where(c => c.Gravite == Gravite.Moyenne).Sum(c => c.Part), 1e-9);
        Assert.Equal(3.9, r.Catalogue.Where(c => c.Gravite == Gravite.Grave).Sum(c => c.Part), 1e-9);
        Assert.Equal(new[] { "autre_grave", "croise", "menisque_externe", "syndesmose" },
            r.Catalogue.Where(c => c.Gravite == Gravite.Grave).Select(c => c.Id).OrderBy(x => x, StringComparer.Ordinal));
        Assert.Equal(Gravite.Legere, r.Type("bas_du_dos").Gravite);
        Assert.Equal(Gravite.Moyenne, r.Type("ischio_structurel").Gravite);
    }

    [Fact(DisplayName = "P36 : durée vraie bornée [min ; max], médiane du type, plus courte pour un joueur professionnel")]
    public void P36()
    {
        ReglagesDeProgression r = Fichier;
        TypeDeBlessure t = r.Type("ischio_structurel");
        var h = Hasard.Flux(5, "duree");
        Joueur pro = Joueur(); pro.Professionnalisme = 100;
        Joueur dilettante = Joueur(); dilettante.Professionnalisme = 0;
        var a = new List<int>(); var b = new List<int>();
        for (int i = 0; i < 4000; i++) { a.Add(Blessures.DureeVraie(r, pro, t, h)); b.Add(Blessures.DureeVraie(r, dilettante, t, h)); }
        Assert.All(a.Concat(b), d => Assert.InRange(d, 6, 60));
        Assert.True(a.Average() < b.Average());
        a.Sort();
        Assert.InRange(a[a.Count / 2], 12, 13); // 13 × 0,95 = 12,35
    }

    [Fact(DisplayName = "P37 : récidive : k au retour, décroît sur 60 jours, pour le dernier type soigné ; durée + « + jours »")]
    public void P37()
    {
        ReglagesDeProgression r = Avec("p_blessures", "p_recidive");
        Joueur j = Joueur(24);
        j.Historique.Add(new AntecedentDeBlessure("ischio_structurel", 100, false));
        Assert.Equal(3.0, Blessures.MRecidive(r, j, r.Type("ischio_structurel"), 100), Pres);
        Assert.Equal(2.0, Blessures.MRecidive(r, j, r.Type("ischio_structurel"), 130), Pres);
        Assert.Equal(1.0, Blessures.MRecidive(r, j, r.Type("ischio_structurel"), 160), Pres);
        Assert.Equal(1.0, Blessures.MRecidive(r, j, r.Type("mollet"), 100), Pres);
        Assert.Equal(1.0, Blessures.MRecidive(Avec("p_blessures"), j, r.Type("ischio_structurel"), 100), Pres);
        BlessureSurvenue b = Blessures.Survenir(r, j, r.Type("ischio_structurel"), Exposition.DeMatch(90), 110, 50, Hasard.Flux(2, "d"));
        Assert.True(b.Recidive);
        int sansRecidive = Blessures.DureeVraie(r, j, r.Type("ischio_structurel"), Hasard.Flux(2, "d"));
        Assert.Equal((int)Maths.Arrondir(sansRecidive + 3.5), b.D);
    }

    [Fact(DisplayName = "P38 : la plage de plausibilité des récidives (8 à 15 %) est lue dans les réglages et signalée par la commande")]
    public void P38()
    {
        Assert.Equal(0.08, Fichier.PlausibiliteMin);
        Assert.Equal(0.15, Fichier.PlausibiliteMax);
        List<string> lignes = ConstatsDeProgression.Rendre(Fichier, Essai, 30, 2, 42);
        string ligne = lignes.Single(l => l.Contains("Récidives :"));
        Assert.True(ligne.Contains("dans la plage") || ligne.Contains("HORS DE LA PLAGE"));
    }

    [Fact(DisplayName = "P39 : estimation tirée une fois, fourchette [E (1 - w) ; E (1 + w)], au moins 1 jour, annoncée en semaines")]
    public void P39()
    {
        ReglagesDeProgression r = Fichier;
        (double bas, double haut) = Blessures.Fourchette(r, 10.0, 0);
        Assert.Equal(2.0, bas, Pres);
        Assert.Equal(18.0, haut, Pres);
        Assert.Equal(1.0, Blessures.Fourchette(r, 1.0, 0).Bas);
        var b = new Blessure { Type = "ischio_structurel", D = 21, E = 13.4, JoursRestants = 21 };
        Assert.Equal("déchirure des ischio-jambiers : 1 à 3 semaines", CeQueLeJoueurVoit.AnnonceDuSoigneur(r, b, 50));
        Assert.DoesNotContain("21", CeQueLeJoueurVoit.AnnonceDuSoigneur(r, b, 50));
    }

    [Fact(DisplayName = "P40 : un absent n'a aucune exposition ; il rejoue à jours_restants = 0 ; sa semaine donne E = plancher")]
    public void P40()
    {
        ReglagesDeProgression r = Avec("p_blessures", "p_entrainement");
        Joueur j = Joueur();
        j.Blessure = new Blessure { Type = "autre_leger", D = 2, E = 2, JoursRestants = 2 };
        Planning p = Planning.DeReference(r);
        BilanDuJour b = Cycle.Jour(r, j, Journee(0, p.Jours[0]), Hasard.Flux(1, "b"));
        Assert.Empty(b.Suivis);
        Assert.Equal(0.0, b.HeuresDEntrainement);
        Assert.Equal(1, j.Blessure!.JoursRestants);
        b = Cycle.Jour(r, j, Journee(1, p.Jours[1]), Hasard.Flux(1, "b"));
        Assert.True(b.Rentre);
        Assert.Null(j.Blessure);
        Assert.Equal(new AntecedentDeBlessure("autre_leger", 2, false), j.Historique.Single());
        Assert.All(TauxDEntrainement.Calculer(r, Array.Empty<Creneau>(), null), e => Assert.Equal(0.5, e));
    }

    [Fact(DisplayName = "P41 : retour anticipé dès f ≥ 0,5 ; m_retour = 1 + 8 (1 - f) ; récidive sous-guéri = D restant + « + jours » × 1,5")]
    public void P41()
    {
        ReglagesDeProgression r = Avec("p_blessures", "p_recidive", "p_retour_anticipe");
        Joueur j = Joueur(24);
        j.Blessure = new Blessure { Type = "ischio_structurel", D = 20, E = 20, JoursRestants = 11 };
        Assert.False(Blessures.RetourAnticipe(r, j, 9));
        j.Blessure.JoursRestants = 10;
        Assert.False(Blessures.RetourAnticipe(Avec("p_blessures"), j, 10));
        Assert.True(Blessures.RetourAnticipe(r, j, 10));
        Assert.Equal(0.5, j.Blessure.FRetour);
        Assert.Equal(5.0, Blessures.MRetour(r, j, r.Type("ischio_structurel")), Pres);
        Assert.Equal(1.0, Blessures.MRetour(r, j, r.Type("mollet")), Pres);
        j.Blessure.JoursRestants = 2; // f = 0,9
        Assert.Equal(1.8, Blessures.MRetour(r, j, r.Type("ischio_structurel")), 1e-9);
        BlessureSurvenue b = Blessures.Survenir(r, j, r.Type("ischio_structurel"), Exposition.DeMatch(90), 18, 50, Hasard.Flux(1, "d"));
        Assert.True(b.SousGueri && b.Recidive);
        Assert.Equal((int)Maths.Arrondir(2 + 3.5 * 1.5), b.D);
        Assert.True(j.Blessure!.Absent);
    }

    [Fact(DisplayName = "P42 : le soigneur dit le risque d'après f' = jours écoulés / E, sans connaître D")]
    public void P42()
    {
        ReglagesDeProgression r = Fichier;
        var b = new Blessure { Type = "ischio_structurel", D = 21, E = 13.4, JoursRestants = 7 }; // 14 jours écoulés
        Assert.Equal("risque faible", CeQueLeJoueurVoit.MotDuRisqueDeRetour(r, b));
        b.E = 17.0; // f' = 0,82
        Assert.Equal("risque net", CeQueLeJoueurVoit.MotDuRisqueDeRetour(r, b));
        b.E = 28.0; // f' = 0,5
        Assert.Equal("risque élevé", CeQueLeJoueurVoit.MotDuRisqueDeRetour(r, b));
    }

    [Fact(DisplayName = "P43 : opération ou repos, éteint par défaut ; l'opération garde le tableau ; le repos est refusé (contrat sans champ)")]
    public void P43()
    {
        ReglagesDeProgression r = Avec("p_blessures", "p_operation");
        Joueur j = Joueur();
        j.Blessure = new Blessure { Type = "menisque_externe", D = 36, E = 36, JoursRestants = 36 };
        Blessures.ChoisirLeTraitement(r, j, ChoixDuTraitement.Operation);
        Assert.Equal(36, j.Blessure.D);
        Blessures.ChoisirLeTraitement(Avec("p_blessures"), j, ChoixDuTraitement.Repos); // éteint : rien
        Assert.Equal(36, j.Blessure.D);
        NonCodable e = Assert.Throws<NonCodable>(() => Blessures.ChoisirLeTraitement(r, j, ChoixDuTraitement.Repos));
        Assert.Contains("P43", e.Message);
        j.Blessure.Type = "croise";
        Assert.Throws<ArgumentException>(() => Blessures.ChoisirLeTraitement(r, j, ChoixDuTraitement.Repos));
        Assert.Equal(Traitement.OperationSeule, r.Type("croise").Traitement);
        Assert.Equal(Traitement.OperationOuRepos, r.Type("syndesmose").Traitement);
        Assert.Equal(Traitement.Aucun, r.Type("cartilage_genou").Traitement);
    }

    [Fact(DisplayName = "P44 : une longue absence ne touche les attributs que par l'entraînement au plancher (P40)")]
    public void P44()
    {
        ReglagesDeProgression r = Avec("p_courbe_age", "p_entrainement", "p_blessures");
        Joueur blesse = Joueur(20);
        blesse.Blessure = new Blessure { Type = "croise", D = 205, E = 205, JoursRestants = 150 };
        Joueur temoin = Joueur(20);
        Cycle.FinDeSemaine(r, blesse, Array.Empty<Creneau>(), 0.5, Hasard.Flux(1, "f"));
        Variation.Semaine(r, temoin, Enumerable.Repeat(0.5, 22).ToArray(), 0.5);
        Assert.Equal(temoin.Valeurs, blesse.Valeurs);
    }

    [Fact(DisplayName = "P45 : jours_restants est exposé dans l'état écrit du joueur, pour la spec du vestiaire")]
    public void P45()
    {
        Joueur j = Joueur();
        j.Blessure = new Blessure { Type = "croise", D = 205, E = 190, JoursRestants = 120 };
        Assert.Contains("\"jours_restants\":120", EcritureDuJoueur.EnJson(j));
    }

    [Fact(DisplayName = "Ce que le joueur voit : quatre mots de fatigue et quatre mots de progression, aux seuils de la spec")]
    public void MotsDuJoueur()
    {
        ReglagesDeProgression r = Fichier;
        Assert.Equal("frais", CeQueLeJoueurVoit.MotDeFatigueSansBruit(r, 39.9));
        Assert.Equal("correct", CeQueLeJoueurVoit.MotDeFatigueSansBruit(r, 50));
        Assert.Equal("fatigué", CeQueLeJoueurVoit.MotDeFatigueSansBruit(r, 70));
        Assert.Equal("à bout", CeQueLeJoueurVoit.MotDeFatigueSansBruit(r, 81));
        Assert.Equal("progresse nettement", CeQueLeJoueurVoit.MotDeProgressionSansBruit(r, 1.5));
        Assert.Equal("progresse", CeQueLeJoueurVoit.MotDeProgressionSansBruit(r, 0.5));
        Assert.Equal("stable", CeQueLeJoueurVoit.MotDeProgressionSansBruit(r, -0.5));
        Assert.Equal("décline", CeQueLeJoueurVoit.MotDeProgressionSansBruit(r, -0.6));
        Assert.Contains(CeQueLeJoueurVoit.MotDeFatigue(r, Joueur(), Hasard.Flux(1, "m")), CeQueLeJoueurVoit.MotsDeFatigue);
        // L'adjoint prévient d'une semaine qui vise « à bout » à 3 jours d'un match.
        ReglagesDeProgression rf = Avec("p_fatigue");
        var dur = new JourDePlanning(new[] { new Creneau(Theme.Physique, Intensite.Forte), new Creneau(Theme.Physique, Intensite.Forte) }, false);
        var p = new Planning(new[] { dur, dur, dur, dur, JourDePlanning.Repos, JourDePlanning.Repos, new JourDePlanning(Array.Empty<Creneau>(), true) });
        Joueur fatigue = Joueur(); fatigue.Fatigue = 60; fatigue.FatigueFond = 60;
        Assert.True(CeQueLeJoueurVoit.AlerteDeFatigue(rf, fatigue, p, 90, StyleDeJeu.Neutre));
        Assert.Equal(60.0, fatigue.Fatigue); // la prévision ne touche pas le joueur
        Assert.False(CeQueLeJoueurVoit.AlerteDeFatigue(rf, Joueur(), Planning.DeReference(rf), 90, StyleDeJeu.Neutre));
    }

    [Fact(DisplayName = "Clubs adverses : retour anticipé seulement si f' (jours écoulés / E de leur soigneur) ≥ 0,85")]
    public void ClubsAdverses()
    {
        ReglagesDeProgression r = Avec("p_retour_anticipe");
        Joueur j = Joueur();
        j.Blessure = new Blessure { Type = "quadriceps", D = 20, E = 14, JoursRestants = 9 }; // 11 jours : f = 0,55 ; f' = 0,79
        Assert.False(Blessures.RetourParLOrdinateur(r, j, 0));
        j.Blessure.JoursRestants = 8; // f' = 0,857
        Assert.True(Blessures.RetourParLOrdinateur(r, j, 0));
    }

    [Fact(DisplayName = "Cas limites : blessure hors catalogue refusée au chargement ; professionnalisme et fragilité absents : 50 et 1,0, signalés")]
    public void CasLimites()
    {
        ReglagesDeProgression r = Fichier;
        Joueur j = Joueur();
        j.Professionnalisme = null; j.Fragilite = null;
        var defauts = new List<string>();
        Joueur relu = EcritureDuJoueur.DepuisJson(EcritureDuJoueur.EnJson(j), r, defauts);
        Assert.Equal(new[] { "fragilite", "professionnalisme" }, defauts);
        Assert.Equal(50.0, relu.ProfessionnalismeLu(r));
        Assert.Equal(1.0, relu.FragiliteLue(r));
        j.Blessure = new Blessure { Type = "jambe_de_bois", D = 3, E = 3, JoursRestants = 3 };
        ErreurDeDonnees e = Assert.Throws<ErreurDeDonnees>(() => EcritureDuJoueur.DepuisJson(EcritureDuJoueur.EnJson(j), r));
        Assert.Contains("jambe_de_bois", e.Message);
    }
}
