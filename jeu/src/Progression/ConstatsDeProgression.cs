namespace Jeu.Progression;

/// <summary>
/// Le texte de « ./simu progression » : ce que les simulations de contrôle ont relevé, critère par critère, lisible par
/// Raphaël. Ce sont des constats pour chercher un défaut ; aucun n'est une cible ni un réglage (la spec le dit).
/// </summary>
public static class ConstatsDeProgression
{
    /// <summary>Les blocs allumés pour la simulation complète : tous, sauf l'opération, éteinte par défaut dans la spec (P4, P43).</summary>
    public static readonly string[] BlocsDeLaSimulationComplete =
        Interrupteurs.Noms.Where(n => n != "p_operation").ToArray();

    public static List<string> Rendre(ReglagesDeProgression r, EssaiDeProgression e, int joueurs, int saisons, long graine)
    {
        var l = new List<string>();
        string Pc(double x) => (100.0 * x).ToString("0.0") + " %";
        string N1(double x) => x.ToString("0.0");

        l.Add("Progression des joueurs : simulation de contrôle (specs/progression/01-regles-progression.md, P1 à P45)");
        l.Add($"Graine : {graine}    Joueurs : {joueurs}, tous de {e.AgeDeDepart} ans au départ    Saisons : {saisons}");
        l.Add("Ces chiffres sont des constats pour chercher un défaut, jamais des cibles. Le joueur, lui, ne voit que des mots.");
        l.Add("Les onze interrupteurs restent éteints dans le jeu (donnees/reglages/progression.json) : cette commande les allume pour elle seule.");
        l.Add("");

        ReglagesDeProgression rCourbe = r.AvecInterrupteurs(Interrupteurs.ToutEteint.Avec("p_courbe_age"));
        ReleveDeSimulation courbe = SimulationDEssai.Simuler(rCourbe, e, joueurs, saisons, graine);
        l.Add("1. Courbes moyennes par âge, seul p_courbe_age allumé (critère 1), moyenne de chaque famille au 1er juillet :");
        TableDesCourbes(l, courbe);
        int picVit = Pic(courbe, Famille.Vit);
        int picTech = Pic(courbe, Famille.Tech);
        l.Add($"   Constat : la moyenne VIT culmine à {picVit} ans ; la TECH culmine à {picTech} ans" + TechA33(courbe) + ".");
        l.Add("");

        ReglagesDeProgression rTout = r.AvecInterrupteurs(Interrupteurs.ToutEteint.Avec(BlocsDeLaSimulationComplete));
        ReleveDeSimulation tout = SimulationDEssai.Simuler(rTout, e, joueurs, saisons, graine);
        l.Add("2. Les mêmes courbes, tous les blocs allumés sauf p_operation (entraînement, minutes, aléa, maturité, blessures…) :");
        TableDesCourbes(l, tout);
        l.Add($"   Constat : la moyenne VIT culmine à {Pic(tout, Famille.Vit)} ans ; la TECH culmine à {Pic(tout, Famille.Tech)} ans" + TechA33(tout) + ".");
        l.Add("");

        Planning reference = Planning.DeReference(r);
        Planning deux = e.Semaines.TryGetValue("deux_matchs", out Planning? p2) ? p2 : reference;
        (double feRef, _) = SimulationDEssai.FatigueEnRegime(r, reference);
        (double fe2a, double fe2b) = SimulationDEssai.FatigueEnRegime(r, deux);
        l.Add("3. Fatigue et entraînement (critère 2), après 20 semaines du même planning, professionnalisme 50 :");
        l.Add($"   Semaine de référence : Fe la veille du match = {N1(feRef)} ; l'adjoint dirait « {CeQueLeJoueurVoit.MotDeFatigueSansBruit(r, feRef)} » (repère du calcul à la main de P26 : environ 50).");
        l.Add($"   Semaine à deux matchs (essai.json) : Fe la veille du premier match = {N1(fe2a)}, la veille du second = {N1(fe2b)}.");
        l.Add($"   E moyen des 22 attributs : semaine de référence {SimulationDEssai.MoyenneDeE(r, reference):0.00} ; semaine à deux matchs {SimulationDEssai.MoyenneDeE(r, deux):0.00}.");
        l.Add("");

        double t16 = tout.MaturiteSommes[0, 0] / (tout.MaturiteEffectifs[0] > 0 ? tout.MaturiteEffectifs[0] : 1), p16 = tout.MaturiteSommes[4, 0] / (tout.MaturiteEffectifs[4] > 0 ? tout.MaturiteEffectifs[4] : 1);
        l.Add("4. Tardifs (maturité -2) et précoces (+2), plafonds tirés de la même façon (critère 3), simulation 2 :");
        l.Add($"   À {e.AgeDeDepart} ans : tardifs {N1(t16)}, précoces {N1(p16)}, écart {N1(p16 - t16)} points.");
        if (tout.Tardifs22.Count > 0 && tout.Precoces22.Count > 0 && saisons >= 22 - e.AgeDeDepart)
        {
            double t22 = tout.Tardifs22.Average(), p22 = tout.Precoces22.Average();
            double dessus = tout.Tardifs22.Count(x => x > p22) / (double)tout.Tardifs22.Count;
            l.Add($"   À 22 ans : tardifs {N1(t22)}, précoces {N1(p22)}, écart {N1(p22 - t22)} points ; {Pc(dessus)} des tardifs dépassent la moyenne des précoces.");
        }
        else l.Add("   À 22 ans : pas atteint avec ce nombre de saisons.");
        l.Add("");

        double saisonsJoueur = (double)tout.Joueurs * tout.Saisons;
        int b = tout.Blessures > 0 ? tout.Blessures : 1;
        double recid = tout.Recidives / (double)b;
        l.Add($"5. Blessures, simulation 2 ({tout.Blessures} blessures) (critère 4) :");
        l.Add($"   {N1(tout.BlessuresEnMatch / (tout.HeuresDeMatch / 1000.0))} pour 1 000 h de match (base {r.TauxMatch:0.#}, fiche 02 : 24 à 36) ; " +
              $"{N1((tout.Blessures - tout.BlessuresEnMatch) / (tout.HeuresDEntrainement / 1000.0))} pour 1 000 h d'entraînement (base {r.TauxEntrainement:0.#}, fiche 02 : 3 à 4).");
        l.Add($"   {tout.Blessures / saisonsJoueur:0.00} blessure par joueur et par saison (relevé seulement : sans source, V34).");
        l.Add($"   Légères {Pc(tout.ParGravite[0] / (double)b)}, moyennes {Pc(tout.ParGravite[1] / (double)b)}, graves {Pc(tout.ParGravite[2] / (double)b)} " +
              $"(catalogue : {Pc(PartDuCatalogue(r, Gravite.Legere))}, {Pc(PartDuCatalogue(r, Gravite.Moyenne))}, {Pc(PartDuCatalogue(r, Gravite.Grave))}).");
        bool dansLaPlage = recid >= r.PlausibiliteMin && recid <= r.PlausibiliteMax;
        l.Add($"   Récidives : {Pc(recid)} (plage de plausibilité de P38 : {Pc(r.PlausibiliteMin)} à {Pc(r.PlausibiliteMax)}) : " +
              (dansLaPlage ? "dans la plage." : "HORS DE LA PLAGE : signal à donner au CEO, le défaut se cherche dans P34 à P37."));
        l.Add($"   Durée vraie médiane : légères {Mediane(tout.DureesParGravite[0])} j, moyennes {Mediane(tout.DureesParGravite[1])} j, graves {Mediane(tout.DureesParGravite[2])} j.");
        l.Add("");

        l.Add($"6. Diagnostic du soigneur, {e.DiagnosticBlessures} blessures par niveau (critère 5) :");
        foreach (int n in e.DiagnosticNiveaux)
        {
            (double dedans, double largeur) = SimulationDEssai.Diagnostic(r, n, e.DiagnosticBlessures, graine);
            l.Add($"   Niveau {n,3} : durée vraie dans la fourchette {Pc(dedans)} ; largeur moyenne {N1(largeur)} jours.");
        }
        l.Add("   (Calcul de P39 : environ 90 % aux niveaux 0 et 50, environ 82 % au niveau 100 ; la largeur baisse avec le niveau.)");
        l.Add("");

        SimulationDEssai.ReblessuresApresLeRetour a = SimulationDEssai.RetourAnticipeContreComplet(r, e, true, graine);
        SimulationDEssai.ReblessuresApresLeRetour c = SimulationDEssai.RetourAnticipeContreComplet(r, e, false, graine);
        string nomType = r.Type(e.RetourType).Nom;
        l.Add($"7. Retour anticipé (critère 7) : {e.RetourJoueurs} joueurs de {e.RetourAge} ans, {nomType}, mêmes durées vraies dans les deux groupes :");
        l.Add($"   Pendant les jours qui restaient jusqu'à la guérison (même durée pour les deux groupes) :");
        l.Add($"     rentrés à f = {e.RetourF:0.0#} : {Pc(a.MemeTypeAvantD)} se reblessent au même endroit ({Pc(a.TouteAvantD)} toute blessure) ;");
        l.Add($"     rentrés guéris    : {Pc(c.MemeTypeAvantD)} se reblessent au même endroit ({Pc(c.TouteAvantD)} toute blessure).");
        l.Add($"   Sur les {e.RetourJoursSuivis} jours qui suivent le retour : {Pc(a.MemeType60)} contre {Pc(c.MemeType60)} au même endroit ; {Pc(a.Toute60)} contre {Pc(c.Toute60)} toute blessure.");
        l.Add("");

        bool fige = SimulationDEssai.ToutEteintFige(r, e, (joueurs < 100 ? joueurs : 100), 10, graine);
        l.Add($"8. Tout éteint, 10 saisons (critère 6) : joueurs identiques avant et après (l'âge et les minutes jouées mis à part) : {(fige ? "oui" : "NON : à donner au CEO")}.");
        l.Add("");
        l.Add($"Empreinte : {tout.Empreinte}   (état final des {joueurs} joueurs de la simulation 2 : même graine, même empreinte)");
        return l;
    }

    private static void TableDesCourbes(List<string> l, ReleveDeSimulation s)
    {
        l.Add("   Âge    VIT   ENDU   TECH   MENT");
        for (int rang = 0; rang < s.EffectifsParAge.Length; rang++)
        {
            string ligne = $"   {s.AgeDeDepart + rang,3}";
            for (int f = 0; f < 4; f++) ligne += $"  {s.MoyenneParAge(rang, (Famille)f),5:0.0}";
            l.Add(ligne);
        }
    }

    private static int Pic(ReleveDeSimulation s, Famille f)
    {
        int meilleur = 0;
        for (int rang = 1; rang < s.EffectifsParAge.Length; rang++)
            if (s.MoyenneParAge(rang, f) > s.MoyenneParAge(meilleur, f)) meilleur = rang;
        return s.AgeDeDepart + meilleur;
    }

    private static string TechA33(ReleveDeSimulation s)
    {
        int rang = 33 - s.AgeDeDepart;
        if (rang < 0 || rang >= s.EffectifsParAge.Length) return "";
        double max = s.MoyenneParAge(Pic(s, Famille.Tech) - s.AgeDeDepart, Famille.Tech);
        return $", et vaut à 33 ans {s.MoyenneParAge(rang, Famille.Tech) - max:+0.0;-0.0;0.0} point par rapport à son sommet";
    }

    private static double PartDuCatalogue(ReglagesDeProgression r, Gravite g) => r.Catalogue.Where(c => c.Gravite == g).Sum(c => c.Part) / 100.0;

    private static int Mediane(List<int> durees)
    {
        if (durees.Count == 0) return 0;
        int[] triees = durees.OrderBy(x => x).ToArray();
        return triees[triees.Length / 2];
    }
}
