using Jeu.Noyau;
using Jeu.Progression;
using Xunit;
using static Jeu.Tests.Progression.Outils;

namespace Jeu.Tests.Progression;

/// <summary>Les trois exemples chiffrés et les sept critères d'acceptation de specs/progression/01-regles-progression.md.</summary>
public class TestsDesExemplesEtDesCriteres
{
    [Fact(DisplayName = "Exemple 1 (courant) : ailier de 21 ans, gain hebdomadaire 0,028, environ +1,5 sur l'année, l'adjoint dit « progresse »")]
    public void Exemple1()
    {
        ReglagesDeProgression r = Avec("p_courbe_age", "p_temps_de_jeu");
        Joueur j = Joueur(21, 50.0, 82.0);
        j.Valeurs[I("vitesse")] = 70.0; j.VitesseProgression = 1.1; j.Professionnalisme = 60;
        Assert.Equal(1.03, Variation.CoefPro(r, j), 1e-12);
        Assert.Equal(1.075, Variation.MMinutes(r, 21, 0.45), 1e-12);
        Assert.Equal(0.8, Variation.Frein(r, 82, 70), 1e-12);
        double hebdo = Variation.DeltaHebdomadaire(r, j, I("vitesse"), 1.0, 0.45);
        Assert.Equal(1.5 / 52 * 1.1 * 1.03 * 1.075 * 0.8, hebdo, 1e-12);
        Assert.Equal(0.028, hebdo, 3);
        var e = Enumerable.Repeat(1.0, Attributs.Nombre).ToArray();
        for (int w = 0; w < 52; w++) Variation.Semaine(r, j, e, 0.45);
        double gain = j.Attribut("vitesse") - 70.0;
        Assert.InRange(gain, 1.35, 1.5); // le frein baisse un peu à mesure que l'attribut monte
        Assert.Equal("progresse", CeQueLeJoueurVoit.MotDeProgressionSansBruit(r, gain));
    }

    [Fact(DisplayName = "Exemple 2 (limite) : gardien de 33 ans, âge courbe 29, réflexes -0,6 par an contre -2,0, jeu_haut +0,2 ; au-dessus du plafond, gain nul")]
    public void Exemple2()
    {
        ReglagesDeProgression r = Avec("p_courbe_age");
        Joueur g = Joueur(33, 60.0, 90.0); g.Gardien = true;
        Joueur champ = Joueur(33, 60.0, 90.0);
        Assert.Equal(4.0, Variation.DecalageGardien(r, g));
        Assert.Equal(29, Variation.AgeCourbe(r, g));
        Assert.Equal(-0.6 / 52, Variation.DeltaHebdomadaire(r, g, I("reflexes"), 1.0, 0.5), 1e-12);
        Assert.Equal(-2.0 / 52, Variation.DeltaHebdomadaire(r, champ, I("reflexes"), 1.0, 0.5), 1e-12);
        Assert.Equal(0.2, Variation.Base(r, Famille.Tech, Variation.AgeCourbe(r, g)));
        Assert.True(Variation.DeltaHebdomadaire(r, g, I("jeu_haut"), 1.0, 0.5) > 0.0);
        g.Valeurs[I("jeu_haut")] = 95.0;
        Assert.Equal(0.0, Variation.DeltaHebdomadaire(r, g, I("jeu_haut"), 1.0, 0.5));
    }

    [Fact(DisplayName = "Exemple 3 (le joueur se trompe) : D = 21, E = 13,4, « 1 à 3 semaines », rappel à 14 jours « risque faible », risque par match 8,6 % dont 60 % d'ischio")]
    public void Exemple3()
    {
        ReglagesDeProgression r = Avec("p_blessures", "p_recidive", "p_retour_anticipe");
        double e = 21 * Maths.Exponentielle(-0.45);
        Assert.Equal(13.4, e, 1);
        (double bas, double haut) = Blessures.Fourchette(r, e, 50);
        Assert.Equal(6.7, bas, 1);
        Assert.Equal(20.1, haut, 1);
        Joueur j = Joueur(24);
        j.Blessure = new Blessure { Type = "ischio_structurel", D = 21, E = e, JoursRestants = 21 };
        Assert.Equal("déchirure des ischio-jambiers : 1 à 3 semaines", CeQueLeJoueurVoit.AnnonceDuSoigneur(r, j.Blessure, 50));
        j.Blessure.JoursRestants = 7; // 14 jours écoulés
        Assert.InRange(Blessures.FPrime(j.Blessure), 1.04, 1.05); // 14 / 13,4 = 1,04 (la spec arrondit E)
        Assert.Equal("risque faible", CeQueLeJoueurVoit.MotDuRisqueDeRetour(r, j.Blessure));
        Assert.True(Blessures.RetourAnticipe(r, j, 14));
        Assert.Equal(0.67, j.Blessure!.FRetour, 2);
        var poids = new double[24];
        double p = Blessures.PTotal(r, j, Exposition.DeMatch(90), 14, null, poids);
        TypeDeBlessure ischio = r.Type("ischio_structurel");
        Assert.Equal(11.0, Blessures.M(r, j, ischio, 14, null), 9);
        Assert.Equal(0.039 * 2.2, p, 9);
        Assert.Equal(0.6, poids[ischio.Indice] / poids.Sum(), 9);
        Assert.InRange(p * 0.6, 0.051, 0.0525); // « 5,2 % au lieu de 0,47 % » (la spec arrondit 8,6 % × 60 %)
        BlessureSurvenue b = Blessures.Survenir(r, j, ischio, Exposition.DeMatch(90), 14, 50, Hasard.Flux(3, "b"));
        Assert.Equal((int)Maths.Arrondir(7 + 3.5 * 1.5), b.D);
    }

    [Fact(DisplayName = "Critère 1 : seul p_courbe_age allumé, la moyenne VIT monte jusque vers 25 ans puis baisse ; la TECH tient jusqu'à 33 ans")]
    public void Critere1()
    {
        ReleveDeSimulation s = SimulationDEssai.Simuler(Avec("p_courbe_age"), Essai, 300, 20, 42);
        double V(int age, Famille f) => s.MoyenneParAge(age - 16, f);
        for (int age = 17; age <= 25; age++) Assert.True(V(age, Famille.Vit) > V(age - 1, Famille.Vit), $"VIT doit monter à {age} ans");
        for (int age = 30; age <= 36; age++) Assert.True(V(age, Famille.Vit) < V(age - 1, Famille.Vit), $"VIT doit baisser à {age} ans");
        double maxVit = Enumerable.Range(16, 21).Max(a => V(a, Famille.Vit));
        Assert.True(V(25, Famille.Vit) > maxVit - 1.0, "VIT est déjà près de son sommet à 25 ans (plateau de 24 à 29 ans)");
        double maxTech = Enumerable.Range(16, 21).Max(a => V(a, Famille.Tech));
        Assert.True(V(33, Famille.Tech) > maxTech - 0.2, "TECH tient jusqu'à 33 ans");
        Assert.True(V(36, Famille.Tech) < V(33, Famille.Tech), "TECH décline ensuite");
    }

    [Fact(DisplayName = "Critère 2 : semaine de référence, Fe la veille du match proche de 50, mot « correct » ; à deux matchs, E baisse")]
    public void Critere2()
    {
        ReglagesDeProgression r = Fichier;
        (double fe, double feAussi) = SimulationDEssai.FatigueEnRegime(r, Planning.DeReference(r));
        Assert.Equal(fe, feAussi);
        Assert.InRange(fe, 40.0, 60.0);
        Assert.Equal("correct", CeQueLeJoueurVoit.MotDeFatigueSansBruit(r, fe));
        double eRef = SimulationDEssai.MoyenneDeE(r, Planning.DeReference(r));
        double eDeux = SimulationDEssai.MoyenneDeE(r, Essai.Semaines["deux_matchs"]);
        Assert.Equal(1.0, eRef, 9);
        Assert.True(eDeux < eRef);
    }

    [Fact(DisplayName = "Critère 3 : le tardif, plus faible à 16 ans, réduit l'écart avec le précoce à 22 ans, sans le dépasser toujours")]
    public void Critere3()
    {
        ReleveDeSimulation s = SimulationDEssai.Simuler(Avec(ConstatsDeProgression.BlocsDeLaSimulationComplete), Essai, 1000, 6, 42);
        double t16 = s.MaturiteSommes[0, 0] / s.MaturiteEffectifs[0], p16 = s.MaturiteSommes[4, 0] / s.MaturiteEffectifs[4];
        double t22 = s.Tardifs22.Average(), p22 = s.Precoces22.Average();
        Assert.True(p16 > t16);
        Assert.True(p22 - t22 < p16 - t16, "l'écart moyen se réduit entre 16 et 22 ans");
        double dessus = s.Tardifs22.Count(x => x > p22) / (double)s.Tardifs22.Count;
        Assert.InRange(dessus, 0.001, 0.999); // certains tardifs dépassent, pas tous
    }

    [Fact(DisplayName = "Critère 4 : 39 % légères, 57 % moyennes, 3,9 % graves par construction ; récidives et blessures par saison relevées")]
    public void Critere4()
    {
        ReglagesDeProgression r = Avec(ConstatsDeProgression.BlocsDeLaSimulationComplete);
        ReleveDeSimulation s = SimulationDEssai.Simuler(r, Essai, 200, 20, 42);
        double n = s.Blessures;
        Assert.True(n > 5000);
        // Le tirage par type suit s_T × M_T : les multiplicateurs muscle et âge déplacent un peu les parts du catalogue.
        Assert.InRange(s.ParGravite[0] / n, 0.39 - 0.03, 0.39 + 0.03);
        Assert.InRange(s.ParGravite[1] / n, 0.571 - 0.03, 0.571 + 0.03);
        Assert.InRange(s.ParGravite[2] / n, 0.039 - 0.015, 0.039 + 0.015);
        // Récidives : relevé (signal de P38, pas une cible) ; la commande dit s'il sort de la plage 8 à 15 %.
        Assert.InRange(s.Recidives / n, 0.0, 1.0);
        Assert.True(s.Recidives > 0);
        Assert.True(s.Blessures / (200.0 * 20) > 0.0);
    }

    [Fact(DisplayName = "Critère 5 : 10 000 blessures par niveau, D dans la fourchette environ 90 % aux niveaux 0 et 50, 82 % au niveau 100 ; la largeur baisse")]
    public void Critere5()
    {
        ReglagesDeProgression r = Fichier;
        var d0 = SimulationDEssai.Diagnostic(r, 0, 10000, 42);
        var d50 = SimulationDEssai.Diagnostic(r, 50, 10000, 42);
        var d100 = SimulationDEssai.Diagnostic(r, 100, 10000, 42);
        Assert.InRange(d0.Dedans, 0.88, 0.92);
        Assert.InRange(d50.Dedans, 0.88, 0.92);
        Assert.InRange(d100.Dedans, 0.80, 0.84);
        Assert.True(d0.Largeur > d50.Largeur && d50.Largeur > d100.Largeur);
    }

    [Fact(DisplayName = "Critère 6 : tout éteint, des joueurs identiques avant et après 10 saisons")]
    public void Critere6()
    {
        Assert.True(SimulationDEssai.ToutEteintFige(Fichier, Essai, 50, 10, 42));
    }

    [Fact(DisplayName = "Critère 7 : un retour anticipé à f = 0,6 se blesse nettement plus que le retour complet")]
    public void Critere7()
    {
        var a = SimulationDEssai.RetourAnticipeContreComplet(Fichier, Essai, true, 42);
        var c = SimulationDEssai.RetourAnticipeContreComplet(Fichier, Essai, false, 42);
        Assert.True(a.MemeTypeAvantD > 1.5 * c.MemeTypeAvantD, $"même endroit : {a.MemeTypeAvantD} contre {c.MemeTypeAvantD}");
        Assert.True(a.TouteAvantD > c.TouteAvantD);
        Assert.True(a.MemeType60 > c.MemeType60);
    }

    [Fact(DisplayName = "Hasard : même graine, même effectif final ; autre graine, autre empreinte ; empreinte de référence de la graine 42 (50 joueurs, 3 saisons)")]
    public void Determinisme()
    {
        ReglagesDeProgression r = Avec(ConstatsDeProgression.BlocsDeLaSimulationComplete);
        string a = SimulationDEssai.Simuler(r, Essai, 50, 3, 42).Empreinte;
        Assert.Equal(a, SimulationDEssai.Simuler(r, Essai, 50, 3, 42).Empreinte);
        Assert.NotEqual(a, SimulationDEssai.Simuler(r, Essai, 50, 3, 43).Empreinte);
        Assert.Equal(EmpreinteDeReference, a);
    }

    /// <summary>Relevée sous Linux le 2026-12-21. Elle change si une règle, un réglage ou le fichier d'essai change : c'est voulu.</summary>
    private const string EmpreinteDeReference = "1d3a.e04d.cf6f";
}
