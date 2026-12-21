using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Jeu.Commande;
using Jeu.Commande.Commandes;
using Jeu.Donnees;
using Jeu.Match.Agents;
using Jeu.Match.Agents.Decision;
using Jeu.Match.Agents.Etat;
using Jeu.Match.Agents.Physique;
using Jeu.Match.Contrat;
using Jeu.Noyau;
using Xunit;

namespace Jeu.Tests.Agents;

/// <summary>
/// Chantier 4 de l'audit du 2026-12-20, « la défense collective » (R149 la menace sans ballon, R150 le bloc glisse, R151 la
/// ligne recule, R152 couvert il engage, R153 le couvreur premier arrivé, R154 la ligne se resserre en zone, R155 on ne
/// traverse pas un adversaire, R156 la défense projetée lit ces règles, R157 le gardien entre ses poteaux ; spécification
/// specs/moteur-de-match/07-chantier-4-defense-collective.md et sa note de relecture). Les tests de sens de la section 6,
/// les scènes S95 à S99, S101, S102 et leurs variantes, et les tests unitaires (interrupteurs, réglages, commandes).
///
/// D'OÙ VIENNENT LES NOMBRES : ceux des scènes sont ceux du programme specs/moteur-de-match/calculs/defense_collective.py,
/// qui fait foi. Les empreintes « allumé » ne sont pas écrites ici : ce ne sont pas des cibles.
///
/// Positions : repère de A, qui défend le but en u = 0 ; dans le journal, x = u − 52,5 et y = −v.
/// </summary>
public class TestsDeLaDefenseCollectiveChantier4
{
    private sealed record Partie(EntreeDuMatch Entree, List<LigneDuJournal> Lignes, List<DecisionNotee> Notes, MoteurAgents Moteur,
        SortedDictionary<long, PhotoDeLInstant> Photos)
    {
        public Trame[] Trames => Lignes.OfType<Trame>().ToArray();
        public Trame Au(long pas) => Trames.Single(t => t.Pas == pas);
        public string Empreinte => ((Fin)Lignes[^1]).Empreinte;
        public Entete Entete => (Entete)Lignes[0];
        public Evenement[] Faits => Lignes.OfType<Evenement>().ToArray();
        public Evenement[] Duels => Faits.Where(e => e.Genre == "duel").ToArray();
    }

    /// <summary>La scène du dépôt telle qu'elle est écrite, ou changée ; « regles » : exactement ces règles allumées, à la place de celles du fichier.</summary>
    private static Partie Jouer(string situation, string[]? regles = null, Action<JsonObject>? changer = null)
    {
        string racine = Depot.Racine;
        if (regles != null || changer != null)
        {
            racine = Depot.CopieDesDonnees();
            string chemin = Path.Combine(racine, "donnees", "situations", situation + ".json");
            JsonObject o = JsonNode.Parse(File.ReadAllText(chemin))!.AsObject();
            changer?.Invoke(o);
            if (regles != null)
            {
                o.Remove("regles_allumees");
                if (regles.Length > 0) o["regles_allumees"] = new JsonArray(regles.Select(r => (JsonNode)JsonValue.Create(r)!).ToArray());
            }
            File.WriteAllText(chemin, o.ToJsonString());
        }
        var donnees = new DonneesDuJeu(racine);
        var notes = new List<DecisionNotee>();
        // Les photos de chaque pas, gardées pour lire une désignation (la fonction ne remplace aucune annonce : elle rend rien).
        var photos = new SortedDictionary<long, PhotoDeLInstant>();
        var moteur = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus, null, p => { photos[p.Pas] = p; return null!; }) { NotesDuPorteur = notes.Add };
        EntreeDuMatch entree = CommandeSituation.Entree(donnees, moteur, donnees.LireSituation(situation), 1);
        return new Partie(entree, JournalDuMatch.Jouer(moteur, entree).Select(l => l.Ligne).ToList(), notes, moteur, photos);
    }

    private static JoueurDeTrame J(Trame t, string equipe, int numero) => (equipe == "A" ? t.JoueursA : t.JoueursB).Single(j => j.Numero == numero);

    private static string Motif(Trame t, string equipe, int numero) => J(t, equipe, numero).ChampsAjoutes[0].Valeur.EnJson().Trim('"');

    private static (double U, double V) UV(Trame t, string equipe, int numero)
    {
        PointCm p = J(t, equipe, numero).Position;
        return ((p.X + 5250) / 100.0, -p.Y / 100.0);
    }

    private static void Proche(double attendu, double obtenu, string quoi, double tolerance = 0.011) =>
        Assert.True(Math.Abs(attendu - obtenu) <= tolerance, $"{quoi} : attendu {attendu}, obtenu {obtenu}");

    private static readonly string[] NomsDesRegles =
    {
        "menace_sans_ballon", "bloc_qui_glisse", "ligne_qui_recule", "engagement_couvert", "couvreur_premier_arrive", "resserrement_en_zone",
        "corps_qui_bloque", "defense_projetee", "gardien_entre_ses_poteaux",
    };

    // ================================================================== interrupteurs, réglages

    [Fact(DisplayName = "Chantier 4, interrupteurs : les neuf règles R149 à R157 sont éteintes par défaut dans le jeu ; AvecDefenseCollective les allume toutes et n'allume ni les lots 1 et 2 ni les chantiers 1 à 3 ; chacune a son interrupteur ; une situation les allume par « regles_allumees », mêmes noms dans Données et dans le moteur ; « engagement » est un motif accepté ; les compteurs portent le même préfixe dans le moteur et dans le lot")]
    public void Interrupteurs()
    {
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Assert.False(m.AvecMenaceSansBallon || m.AvecBlocQuiGlisse || m.AvecLigneQuiRecule || m.AvecEngagementCouvert || m.AvecCouvreurPremierArrive
            || m.AvecResserrementEnZone || m.AvecCorpsQuiBloque || m.AvecDefenseProjetee || m.AvecGardienEntreSesPoteaux);
        m.AvecDefenseCollective = true;
        Assert.True(m.AvecMenaceSansBallon && m.AvecBlocQuiGlisse && m.AvecLigneQuiRecule && m.AvecEngagementCouvert && m.AvecCouvreurPremierArrive
            && m.AvecResserrementEnZone && m.AvecCorpsQuiBloque && m.AvecDefenseProjetee && m.AvecGardienEntreSesPoteaux);
        Assert.False(m.AvecFermetureDesLignes || m.AvecSortirOuTenir || m.AvecPressingSurLaPasse || m.AvecTirEtGardien || m.AvecValeurDuJeu);
        m.AvecCorpsQuiBloque = false;
        Assert.False(m.AvecDefenseCollective);
        Assert.True(m.AvecLigneQuiRecule);

        Assert.Equal(LectureDesSituations.ReglesQuOnPeutAllumer, MoteurAgents.ReglesQuOnPeutAllumer);
        foreach (string nom in NomsDesRegles) Assert.Contains(nom, MoteurAgents.ReglesQuOnPeutAllumer);
        Assert.Equal(9, new InterrupteursDeLaDefenseCollective(true, true, true, true, true, true, true, true, true).Noms().Split(", ").Length);
        Assert.False(InterrupteursDeLaDefenseCollective.Eteints.UneRegleAllumee);
        Assert.Contains(DecisionDesJoueurs.MotifEngagement, ListeDActions.MotifsEtape2Construits);
        Assert.Equal(CompteursDeLaDefenseCollective.Prefixe, Jeu.Lot.RenduDuLotDifferencie.PrefixeDeLaDefenseCollective);
    }

    [Fact(DisplayName = "Chantier 4, réglages : « ligne.ecart_recul » (8 m) et « corps.rayon » (0,5 m) sont lus dans agents.json aux valeurs de la spécification (section 4), ils sont dans la liste des noms du moteur, et le moteur les demande même éteint (aucune valeur « non lue » dans l'en-tête) ; une valeur hors de sa plage est refusée avec le nom du réglage")]
    public void Reglages()
    {
        Partie p = Jouer("s95-sans-regle");
        ReglagesDuMoteur r = p.Entree.ReglagesMoteur;
        Assert.Equal(8.0, r.Demander("ligne.ecart_recul"));
        Assert.Equal(0.5, r.Demander("corps.rayon"));
        Assert.Contains("ligne.ecart_recul", NomsDesReglages.Tous);
        Assert.Contains("corps.rayon", NomsDesReglages.Tous);
        Assert.Empty(p.Entete.Facultatifs.ReglagesMoteurNonLus!);

        ReglagesDuMoteur Avec(string nom, double valeur) => new(r.ParNom.Select(x => KeyValuePair.Create(x.Key, x.Key == nom ? valeur : x.Value)));
        Assert.Contains("corps.rayon", Assert.ThrowsAny<Exception>(() => new PhysiqueDuPas(new LecteurDeReglages(Avec("corps.rayon", 0.0)))).Message);
        _ = new PhysiqueDuPas(new LecteurDeReglages(Avec("corps.rayon", 0.01)));
        var equipes = new[] { new EquipeDeDecision("A", p.Entree.Equipes.A.Tactique), new EquipeDeDecision("B", p.Entree.Equipes.B.Tactique) };
        Assert.Contains("ligne.ecart_recul", Assert.ThrowsAny<Exception>(() =>
            new DecisionDesJoueurs(new LecteurDeReglages(Avec("ligne.ecart_recul", -1.0)), 105.0, 68.0, equipes, Array.Empty<PosteImpose>())).Message);
        _ = new DecisionDesJoueurs(new LecteurDeReglages(Avec("ligne.ecart_recul", 0.0)), 105.0, 68.0, equipes, Array.Empty<PosteImpose>());
    }

    [Fact(DisplayName = "R149 à R157, tests de sens 1 et 2 : une scène sans règle allumée ne montre ni motif « engagement » ni champ « bloquee_par » ; R157 sans R136 et R156 sans R141 ne changent rien (même empreinte) ; chaque règle allumée seule sur une scène qui ne la concerne pas ne change rien non plus (R150, R155, R157 sur S96 « sans-regle » : porteur figé, personne sur son chemin, gardien figé)")]
    public void EteintOuSansObjet_RienNeChange()
    {
        Partie sans = Jouer("s96-sans-regle");
        Assert.DoesNotContain(sans.Trames, t => t.JoueursA.Any(j => Motif(t, "A", j.Numero) == "engagement"));
        Assert.DoesNotContain(sans.Faits, e => e.ChampPropre(PhysiqueDuPas.ChampBloqueePar) != null);
        foreach (string seule in new[] { "bloc_qui_glisse", "corps_qui_bloque", "gardien_entre_ses_poteaux", "defense_projetee" })
            Assert.Equal(sans.Empreinte, Jouer("s96-sans-regle", new[] { seule }).Empreinte);

        // R157 sans R136 : la cible du gardien reste celle de R68.
        Assert.Equal(Jouer("s101", Array.Empty<string>()).Empreinte, Jouer("s101", new[] { "gardien_entre_ses_poteaux" }).Empreinte);
        // R156 sans R141 : S88 « unite-seule » (R140 sans R141) ne change pas.
        Partie unite = Jouer("s88-unite-seule");
        string[] regles = unite.Entree.Depart!.Chercher("regles_allumees") is Valeur v ? v.Elements.Select(x => x.EnTexte()).ToArray() : Array.Empty<string>();
        Assert.DoesNotContain("lieu_lit_la_defense", regles);
        Assert.Equal(unite.Empreinte, Jouer("s88-unite-seule", regles.Append("defense_projetee").ToArray()).Empreinte);
    }

    // ================================================================== S95 : R151

    [Fact(DisplayName = "S95 (R151, l'autre bouge) : devant B9 que personne ne presse, la ligne A2 à A5 recule ; elle reste entre lui et le but à chaque pas jusqu'à l'entrée dans la zone (pas 31), motif « alignement », à l'allure 1 ; « sans-regle » : elle tient en u = 30 et B9 l'a passée au pas 22 ; test de sens 3 : la règle ne fait jamais monter la ligne (jamais plus haut que 30)")]
    public void S95_LaLigneRecule()
    {
        Partie avec = Jouer("s95"), sans = Jouer("s95-sans-regle");
        int[] ligne = { 2, 3, 4, 5 };
        for (int pas = 1; pas <= 31; pas++)
        {
            Trame t = avec.Au(pas);
            double uP = UV(t, "B", 9).U;
            foreach (int n in ligne)
            {
                Assert.True(UV(t, "A", n).U < uP, $"pas {pas} : A{n} doit être entre B9 et le but");
                Assert.True(UV(t, "A", n).U <= 30.0 + 1e-9, $"pas {pas} : la ligne ne monte jamais");
            }
        }
        Assert.Equal("alignement", Motif(avec.Au(17), "A", 3));
        // Au pas 17 la photo montre B9 en u = 32,5 : la cible est 24,5 ; la ligne, partie arrêtée, court encore vers elle.
        Assert.InRange(UV(avec.Au(17), "A", 3).U, 24.5, 30.0);
        // Sans la règle : la ligne ne bouge pas avant la zone, et B9 est plus bas qu'elle au pas 22.
        for (int pas = 1; pas <= 30; pas++)
            foreach (int n in ligne) Proche(30.0, UV(sans.Au(pas), "A", n).U, $"sans-regle, pas {pas}, A{n}");
        Assert.True(UV(sans.Au(21), "B", 9).U >= 30.0 && UV(sans.Au(22), "B", 9).U < 30.0, "sans-regle : B9 passe la ligne au pas 22");
    }

    [Fact(DisplayName = "S95 « presse » (R151, proposition P4 appliquée, À VALIDER) : A7 suit B9 à 2 m, B9 n'est jamais libre ; la ligne ne recule pas en avance (elle tient en u = 30 tant que B9 est plus haut qu'elle), puis descend avec lui au lieu de rester en u = 30 ; test de sens 3 : jamais plus haut que 30")]
    public void S95_Presse()
    {
        Partie p = Jouer("s95-presse");
        for (int pas = 1; pas <= 20; pas++) Proche(30.0, UV(p.Au(pas), "A", 3).U, $"pas {pas} : la ligne tient tant que B9 est au-dessus d'elle");
        Assert.True(UV(p.Au(31), "A", 3).U < 29.0, "P4 : la ligne descend avec le porteur pressé qui passe dessous");
        foreach (Trame t in p.Trames) Assert.True(UV(t, "A", 3).U <= 30.0 + 1e-9);
    }

    // ================================================================== S96 : R152

    [Fact(DisplayName = "S96 (R152) : couvert par A3, A4 vise le point à 1,5 m de B9, (18,5 ; 0), motif « engagement », et tacle au pas 10 ; « sans-regle » : il reste en (18 ; 0), motif « cadrage », aucun tacle en 30 pas ; « seul » (ni couvert ni dernier) : il retarde en (18 ; 0) ; « dernier » : il engage ; test de sens 6 : « engagement » seulement quand il est couvert ou dernier")]
    public void S96_CouvertIlEngage()
    {
        Partie avec = Jouer("s96");
        Assert.Equal("engagement", Motif(avec.Au(2), "A", 4));
        Evenement tacle = avec.Duels.First();
        Assert.Equal(10, tacle.Pas);
        Assert.Equal("\"tacle\"", tacle.ChampPropre("declencheur")!.EnJson());
        Proche(18.5, UV(avec.Au(9), "A", 4).U, "A4 à 1,5 m de B9 avant le tacle", 0.06);

        foreach (string nom in new[] { "s96-sans-regle", "s96-seul" })
        {
            Partie p = Jouer(nom);
            Assert.Empty(p.Duels);
            Assert.All(p.Trames.Where(t => t.Pas >= 1), t => Assert.Equal("cadrage", Motif(t, "A", 4)));
            Proche(18.0, UV(p.Au(29), "A", 4).U, nom + " : A4 reste à 2 m");
        }
        Partie dernier = Jouer("s96-dernier");
        Assert.Equal("engagement", Motif(dernier.Au(2), "A", 4));
        Assert.Equal(10, dernier.Duels.First().Pas);
    }

    [Fact(DisplayName = "S96 « il-conduit » (R152, l'autre bouge) : B9 avance à 1 m/s ; avec R152, A4 tacle au pas 5 ; sans elle, il l'escorte à environ 1,9 m et ne tacle jamais en 60 pas ; « il-conduit-vite » (3 m/s) : A4 tacle dans les deux cas")]
    public void S96_IlConduit()
    {
        Partie avec = Jouer("s96-il-conduit");
        Assert.Equal(5, avec.Duels.First().Pas);
        Partie sans = Jouer("s96-il-conduit", Array.Empty<string>());
        Assert.Empty(sans.Duels);
        // Ce que A4 voit au début d'un pas : B9 à sa place de ce pas (la situation le déplace), lui à celle du pas d'avant.
        // Les nombres du programme (« écart A4 – B9 vu au début des pas ») : 2,00 ; 1,90 ; 1,85 ; 1,85 ; 1,87 ; 1,89 ; puis 1,90.
        double[] vus = { 2.00, 1.90, 1.85, 1.85, 1.87, 1.89 };
        for (int pas = 1; pas <= 60; pas++)
        {
            double vu = UV(sans.Au(pas), "B", 9).U - UV(sans.Au(pas - 1), "A", 4).U;
            Proche(pas <= vus.Length ? vus[pas - 1] : 1.90, vu, $"sans R152, écart vu au début du pas {pas}", 0.021);
            Assert.True(vu > 1.5, $"pas {pas} : hors de portée de tacle");
        }

        Assert.Contains(Jouer("s96-il-conduit-vite").Duels, d => d.ChampPropre("declencheur")!.EnJson() == "\"tacle\"");
        Assert.Contains(Jouer("s96-il-conduit-vite", Array.Empty<string>()).Duels, d => d.ChampPropre("declencheur")!.EnJson() == "\"tacle\"");
    }

    // ================================================================== S97 : R153, R154

    [Fact(DisplayName = "S97 (R153, R154) : A3 sort ; avec R153, A2 (course 6,3 m) couvre et finit en K = (16 ; 0), A5 ferme en (14,83 ; 0,60) ; A6, seul membre de la ligne sans rôle, se resserre à v = −10, motif « resserrement » ; « sans-regle » : A5 couvre (il finit en K) alors qu'il part de 10,4 m, et A6 reste à v = −17,88 ; chaque règle seule ne change que ce qu'elle nomme")]
    public void S97_LeRelaisEtLaLigne()
    {
        Partie avec = Jouer("s97"), sans = Jouer("s97-sans-regle");
        Assert.Equal("couverture", Motif(avec.Au(1), "A", 2));
        Assert.Equal("fermeture_axe", Motif(avec.Au(1), "A", 5));
        Assert.Equal("resserrement", Motif(avec.Au(1), "A", 6));
        Proche(16.0, UV(avec.Au(29), "A", 2).U, "A2 en K (u)");
        Proche(0.0, UV(avec.Au(29), "A", 2).V, "A2 en K (v)");
        Proche(14.83, UV(avec.Au(29), "A", 5).U, "A5 fermeur (u)");
        Proche(0.60, UV(avec.Au(29), "A", 5).V, "A5 fermeur (v)");
        Proche(-10.0, UV(avec.Au(29), "A", 6).V, "A6 resserré");

        Assert.Equal("couverture", Motif(sans.Au(1), "A", 5));
        Assert.Equal("placement", Motif(sans.Au(1), "A", 6));
        Proche(16.0, UV(sans.Au(29), "A", 5).U, "sans-regle : A5 en K");
        Proche(-17.88, UV(sans.Au(29), "A", 6).V, "sans-regle : A6 à sa place de R99");

        // R153 seule : le couvreur change, A6 ne se resserre pas. R154 seule : le couvreur reste A5 (pas un membre de la
        // ligne) mais le désigné A3 en est un : A6 se resserre.
        Partie r153 = Jouer("s97", new[] { "couvreur_premier_arrive" }), r154 = Jouer("s97", new[] { "resserrement_en_zone" });
        Assert.Equal("couverture", Motif(r153.Au(1), "A", 2));
        Proche(-17.88, UV(r153.Au(29), "A", 6).V, "R153 seule : A6 ne bouge pas");
        Assert.Equal("couverture", Motif(r154.Au(1), "A", 5));
        Assert.Equal("resserrement", Motif(r154.Au(1), "A", 6));
    }

    // ================================================================== S98 : R149

    [Fact(DisplayName = "S98 (R149, l'autre bouge) : avec la règle, A4 prend B10 dès le pas 2 (motif « marquage ») parce que le point que vise sa course est à moins de 25 m du but ; au pas 1, B10 est arrêté dans la photo : A4 couvre encore ; « sans-regle » : A4 couvre A3 jusqu'au pas 12 et ne prend B10 qu'au pas 13 ; A5 marque B11 dans les deux cas ; test de sens 5 : un défenseur a au plus une menace (A3 désigné n'en prend pas)")]
    public void S98_LeCoureurQuiEntre()
    {
        Partie avec = Jouer("s98"), sans = Jouer("s98-sans-regle");
        Assert.Equal("couverture", Motif(avec.Au(1), "A", 4));
        for (int pas = 2; pas <= 20; pas++)
        {
            Assert.Equal("marquage", Motif(avec.Au(pas), "A", 4));
            Assert.Equal("marquage", Motif(avec.Au(pas), "A", 5));
            Assert.Equal("cadrage", Motif(avec.Au(pas), "A", 3));
        }
        for (int pas = 1; pas <= 12; pas++) Assert.Equal("couverture", Motif(sans.Au(pas), "A", 4));
        Assert.Equal("marquage", Motif(sans.Au(13), "A", 4));
        Assert.Equal("marquage", Motif(sans.Au(2), "A", 5));
        // Compteur (c) : avec la règle, deux menaces vues et prises par pas ; aucune ne change de preneur.
        CompteursDeLaDefenseCollective c = avec.Moteur.CompteursDeLaDefenseCollective!;
        Assert.True(c.MenacesPrises > 0 && c.MenacesVues >= c.MenacesPrises);
        Assert.True(c.Regles.MenaceSansBallon);
    }

    // ================================================================== S99 : R155

    [Fact(DisplayName = "S99 (R155, l'autre bouge) : B9 s'arrête au pas 4 en (27,40 ; 0), à 0,50 m de A6, et n'avance plus à ce pas ; la ligne « conduite » porte « bloquee_par » = 6 et « pas_fin » = 4 ; il décide au pas 5, sans attendre sa période (pas 6) ; test de sens 4 : il ne finit aucun pas à moins de 0,5 m de A6 tant que A6 n'est pas éliminé ; « sans-regle » : il passe au travers (0,30 m) et ne redécide qu'au pas 6 ; « de-cote » et « elimine » : il n'est pas arrêté")]
    public void S99_OnNeTraversePasUnAdversaire()
    {
        Partie avec = Jouer("s99");
        Proche(27.40, UV(avec.Au(4), "B", 9).U, "arrêt (u)");
        Proche(0.0, UV(avec.Au(4), "B", 9).V, "arrêt (v)");
        Evenement conduite = avec.Faits.First(e => e.Genre == "conduite");
        Assert.Equal("6", conduite.ChampPropre(PhysiqueDuPas.ChampBloqueePar)!.EnJson());
        Assert.Equal("4", conduite.ChampPropre("pas_fin")!.EnJson());
        Assert.Contains(avec.Notes, n => n.Equipe == "B" && n.Numero == 9 && n.Pas == 5);
        Assert.Equal(1, avec.Moteur.CompteursDeLaDefenseCollective!.ConduitesArretees);
        // Test 4, jusqu'au duel qui élimine A6 (le dribble du pas 5 le fait passer).
        long finDuTest = avec.Duels.Select(d => d.Pas).DefaultIfEmpty(40).First();
        foreach (Trame t in avec.Trames.Where(t => t.Pas >= 1 && t.Pas < finDuTest))
        {
            (double u, double v) = UV(t, "B", 9);
            Assert.True(Math.Sqrt((u - 27.0) * (u - 27.0) + (v - 0.3) * (v - 0.3)) >= 0.5 - 0.011, $"pas {t.Pas} : B9 à moins de 0,5 m de A6");
        }

        foreach (string nom in new[] { "s99-sans-regle", "s99-de-cote", "s99-elimine" })
        {
            Partie p = Jouer(nom);
            Assert.DoesNotContain(p.Faits, e => e.ChampPropre(PhysiqueDuPas.ChampBloqueePar) != null);
            Assert.True(UV(p.Au(5), "B", 9).U < 27.0, nom + " : B9 a dépassé A6 au pas 5");
            Assert.DoesNotContain(p.Notes, n => n.Equipe == "B" && n.Numero == 9 && n.Pas == 5);
            Assert.Equal(0, p.Moteur.CompteursDeLaDefenseCollective!.ConduitesArretees);
        }
    }

    // ================================================================== S100 : R156

    private static DecisionNotee PremiereDecision(Partie p, string equipe, int numero) =>
        p.Notes.Where(n => n.Equipe == equipe && n.Numero == numero && n.Cas == "jeu").OrderBy(n => n.Pas).First();

    [Fact(DisplayName = "S100 (R156) : à sa première décision (pas 2), A10 lit pour la conduite vers le but, au temps t = 0,893 s, le presseur B4 et le couvreur B3 (B3 et B5 sont à égale durée de course du point de couverture (93 ; 0) : le plus petit numéro), Q = 0,0437 (le nombre du programme) ; pour la conduite du côté de B5, le couvreur est B5 ; « sans-regle » : aucun couvreur dans les notes, le même presseur, la même Q (le programme l'annonce : 0,0437 avec et sans)")]
    public void S100_LePorteurPrevoitLeCouvreur()
    {
        Partie avec = Jouer("s100"), sans = Jouer("s100-sans-regle");
        DecisionNotee d = PremiereDecision(avec, "A", 10), dSans = PremiereDecision(sans, "A", 10);
        Assert.Equal((2L, 2L), (d.Pas, dSans.Pas));
        ValeurNotee but = d.Options.Single(o => o.Option == "conduite_but").Valeur!;
        Assert.Equal((4, 3), (but.Presseur, but.CouvreurDePi));
        Proche(0.893, but.T!.Value, "t de la conduite", 0.001);
        Proche(0.0437, but.Q, "Q de la conduite vers le but, avec R156", 0.0001);
        Assert.Contains(d.Options, o => o.Valeur is { CouvreurDePi: 5 });

        ValeurNotee butSans = dSans.Options.Single(o => o.Option == "conduite_but").Valeur!;
        Assert.Equal(4, butSans.Presseur);
        Proche(0.0437, butSans.Q, "Q de la conduite vers le but, sans R156", 0.0001);
        Assert.All(sans.Notes.SelectMany(n => n.Options), o => Assert.Null(o.Valeur?.CouvreurDePi));
    }

    [Fact(DisplayName = "S100 « passe » (R156, test de sens 9, la symétrie) : pour la passe au sol de A10 vers A9, le presseur que le porteur imagine (notes du pas 2) est B7, le défenseur que la défense désigne sur A9 au pas qui suit la frappe (R126 : le plus haut des défenseurs à temps), quand A10 fait cette passe au pas 2 (geste imposé sur la même scène) ; sans R156, le porteur imaginait B8, le premier arrivé")]
    public void S100_LePresseurDeLaPasseEstCeluiDeR126()
    {
        Partie lue = Jouer("s100-passe");
        DecisionNotee d = PremiereDecision(lue, "A", 10);
        Assert.Equal(2L, d.Pas);
        OptionNotee passe = d.Options.Single(o => o.Option == "passe_sol" && o.Cible == 9);
        int presseur = passe.Valeur!.Presseur!.Value;
        // B7 est le plus haut des deux défenseurs à temps (le choix de R126) ; B8 est le premier arrivé au point de cadrage :
        // c'est lui que Π nommait avant R156 (le plus petit temps d'accès).
        Assert.Equal(7, presseur);
        Partie avant = Jouer("s100-passe", changer: o =>
        {
            JsonArray regles = o["regles_allumees"]!.AsArray();
            regles.Remove(regles.Single(x => (string)x! == "defense_projetee"));
        });
        Assert.Equal(8, PremiereDecision(avant, "A", 10).Options.Single(o => o.Option == "passe_sol" && o.Cible == 9).Valeur!.Presseur);

        Partie jouee = Jouer("s100-passe", changer: o =>
        {
            JsonObject a10 = o["joueurs"]!.AsArray().Select(x => x!.AsObject()).Single(j => (string)j["equipe"]! == "A" && (int)j["numero"]! == 10);
            a10["statut"] = "force";
            a10["geste"] = new JsonObject
            {
                ["nom"] = "PASSER",
                ["parametres"] = new JsonObject { ["point_vise"] = new JsonArray(passe.X + 52.5, -passe.Y), ["partenaire"] = 9, ["trajectoire"] = "sol", ["vitesse"] = null },
                ["erreur"] = "sans_erreur", ["tirages"] = null, ["au_pas"] = 2,
            };
        });
        Evenement frappe = jouee.Faits.Where(e => e.Genre == "passe").OrderBy(e => e.Pas).First();
        Assert.Equal(2L, frappe.Pas);
        // La photo du pas 3 porte la désignation faite au pas qui suit la frappe, pendant le vol.
        string vues = string.Join(" ; ", jouee.Photos.Where(x => x.Key <= 8).Select(x => $"{x.Key}: {x.Value.Ballon.Etat} {x.Value.DesignationDeB?.NumeroDuPorteurVu}/{x.Value.DesignationDeB?.NumeroDuDefenseur}"));
        DesignationVue? enVol = jouee.Photos[3].DesignationDeB;
        Assert.True(((int?)9, (int?)presseur) == (enVol?.NumeroDuPorteurVu, enVol?.NumeroDuDefenseur), $"presseur des notes {presseur} ; désignations par photo : {vues}");
    }

    [Fact(DisplayName = "R156, 3 (la ligne qui recule dans la défense projetée) : S100 sans B4 ni B6, A10 en (78 ; 0), la ligne B3-B5 libre en (87 ; 0,3) et (87 ; −6), à 18 m de son but, B3 sur la ligne de tir, « effort_pressing » au cran 1, R151 allumée ; personne n'est désigné sur A10 (pas de presseur, donc pas de couvreur) et le lieu visé (83 ; 0) est libre : avec R156, le porteur prévoit que la ligne aura reculé de 1,5 m, jusqu'au bord de sa surface (notes du porteur, « ligne reculée de ») ; sans R156, ou sans R151, aucun recul n'est prévu")]
    public void R156_LaLigneQuiReculeDansLaDefenseProjetee()
    {
        Partie Scene(bool r156, bool r151) => Jouer("s100", changer: o =>
        {
            JsonArray joueurs = o["joueurs"]!.AsArray();
            foreach (JsonObject j in joueurs.Select(x => x!.AsObject()).ToList())
            {
                (string equipe, int numero) = ((string)j["equipe"]!, (int)j["numero"]!);
                if (equipe == "B" && numero is 4 or 6) { joueurs.Remove(j); continue; }
                if (equipe == "A") j["position"] = new JsonArray(78.0, 0.0);
                if (equipe == "B" && numero is 3 or 5)
                {
                    j["statut"] = "libre";
                    j["position"] = new JsonArray(87.0, numero == 3 ? 0.3 : -6.0);
                    j["poste"] = new JsonArray(87.0, numero == 3 ? 0.3 : -6.0);
                }
            }
            o["lignes_defensives"] = new JsonObject { ["B"] = new JsonObject { ["membres"] = new JsonArray(3, 5), ["meneur"] = 3 } };
            // « effort_pressing » au cran 1 pour B (rayon de sortie 4 m) : personne ne sort sur A10.
            o["equipes"]!["B"]!["tactique"] = "base-442-pressing-1";
            JsonArray regles = o["regles_allumees"]!.AsArray();
            if (!r156) regles.Remove(regles.Single(x => (string)x! == "defense_projetee"));
            if (r151) regles.Add("ligne_qui_recule");
        });
        ValeurNotee But(Partie p) => PremiereDecision(p, "A", 10).Options.Single(o => o.Option == "conduite_but").Valeur!;
        ValeurNotee avec = But(Scene(true, true)), sans = But(Scene(false, true));
        Assert.Equal(((int?)null, (int?)null), (avec.Presseur, avec.CouvreurDePi));
        // La ligne, à 18 m de son but, vise min(18 ; max(22 − 8 ; 16,5)) = 16,5 m : 1,5 m de recul, moins que les 1,59 m
        // qu'un défenseur parcourt en 0,893 s départ arrêté (0,5 × 4 × 0,893²).
        Proche(1.5, avec.ReculDeLaLigneDePi!.Value, "recul de la ligne dans la défense projetée", 0.01);
        Assert.Null(sans.ReculDeLaLigneDePi);
        // Sans R151, la ligne ne recule pas dans Π : R156 ne change rien ici (ni presseur, ni couvreur, ni recul).
        ValeurNotee sansR151 = But(Scene(true, false));
        Assert.Null(sansR151.ReculDeLaLigneDePi);
        Assert.Equal(But(Scene(false, false)).Q, sansR151.Q);
    }

    // ================================================================== le miroir (test de sens 10)

    /// <summary>La même scène jouée par l'autre équipe : équipes échangées, positions tournées d'un demi-tour.</summary>
    private static void Miroir(JsonObject o)
    {
        static string Autre(JsonNode? e) => (string)e! == "A" ? "B" : "A";
        static JsonArray Tourne(JsonArray a) => new(105.0 - (double)a[0]!, -(double)a[1]!);
        static JsonArray Oppose(JsonArray a) => new(-(double)a[0]!, -(double)a[1]!);
        foreach (JsonObject j in o["joueurs"]!.AsArray().Select(x => x!.AsObject()))
        {
            j["equipe"] = Autre(j["equipe"]);
            foreach (string cle in new[] { "position", "poste" })
                if (j[cle] is JsonArray a) j[cle] = Tourne(a);
            if (j["vitesse"] is JsonArray v) j["vitesse"] = Oppose(v);
            if (j["geste"] is JsonObject g && g["parametres"] is JsonObject p && p["direction"] is JsonArray d) p["direction"] = Oppose(d);
        }
        o["possession"] = Autre(o["possession"]);
        o["ballon"]!["porteur"]!["equipe"] = Autre(o["ballon"]!["porteur"]!["equipe"]);
        if (o["lignes_defensives"] is JsonObject lignes)
            o["lignes_defensives"] = new JsonObject(lignes.Select(l => KeyValuePair.Create(Autre(l.Key), l.Value?.DeepClone())));
        foreach (JsonObject d in o["deplacements"]!.AsArray().Select(x => x!.AsObject()))
        {
            d["qui"]!["equipe"] = Autre(d["qui"]!["equipe"]);
            d["depart"] = Tourne(d["depart"]!.AsArray());
            d["arrivee"] = Tourne(d["arrivee"]!.AsArray());
        }
        if (o["elimines_au_depart"] is JsonArray elimines)
            foreach (JsonObject e in elimines.Select(x => x!.AsObject())) e["joueur"]!["equipe"] = Autre(e["joueur"]!["equipe"]);
        (JsonNode a, JsonNode b) tactiques = (o["equipes"]!["A"]!["tactique"]!.DeepClone(), o["equipes"]!["B"]!["tactique"]!.DeepClone());
        o["equipes"]!["A"]!["tactique"] = tactiques.b;
        o["equipes"]!["B"]!["tactique"] = tactiques.a;
        o["affichage"]!["pastille"]!["equipe"] = Autre(o["affichage"]!["pastille"]!["equipe"]);
    }

    [Theory(DisplayName = "R149 à R157, test de sens 10 (le miroir) : la scène jouée par l'autre équipe (B défend le but en u = 105, positions tournées d'un demi-tour) donne à chaque pas les mêmes places, au centimètre, et les mêmes motifs, jusqu'au premier duel (son issue se tire au sort) ; deux fois la même scène : la même empreinte")]
    [InlineData("s95")]
    [InlineData("s95-presse")]
    [InlineData("s96")]
    [InlineData("s96-il-conduit")]
    [InlineData("s97")]
    [InlineData("s97-il-repart")]
    [InlineData("s98")]
    [InlineData("s99")]
    [InlineData("s101-ligne")]
    [InlineData("s102")]
    public void Miroir_LesDeuxEquipesFontLesMemesChoix(string situation)
    {
        Partie p = Jouer(situation), m = Jouer(situation, changer: Miroir);
        Assert.Equal(p.Empreinte, Jouer(situation).Empreinte);
        long premierDuel = p.Duels.Select(d => d.Pas).DefaultIfEmpty(long.MaxValue).Min();
        Assert.Equal(premierDuel, m.Duels.Select(d => d.Pas).DefaultIfEmpty(long.MaxValue).Min());
        foreach (Trame t in p.Trames.Where(t => t.Pas < premierDuel))
        {
            Trame tm = m.Au(t.Pas);
            foreach ((string equipe, IReadOnlyList<JoueurDeTrame> joueurs) in new[] { ("A", t.JoueursA), ("B", t.JoueursB) })
                foreach (JoueurDeTrame j in joueurs)
                {
                    JoueurDeTrame jm = J(tm, equipe == "A" ? "B" : "A", j.Numero);
                    Assert.True(Math.Abs(j.Position.X + jm.Position.X) <= 1 && Math.Abs(j.Position.Y + jm.Position.Y) <= 1,
                        $"{situation}, pas {t.Pas}, {equipe}{j.Numero} : ({j.Position.X} ; {j.Position.Y}) contre ({jm.Position.X} ; {jm.Position.Y}) en miroir");
                    if (t.Pas >= 1) Assert.Equal(Motif(t, equipe, j.Numero), Motif(tm, equipe == "A" ? "B" : "A", j.Numero));
                }
        }
    }

    // ================================================================== S101 : R157

    [Theory(DisplayName = "S101 (R157) : la cible « tenir » du gardien A1, où il se pose, pour quatre places du ballon : (16 ; 0) → (2 ; 0) ; (15 ; 15) → (1,44 ; 1,83) ; (5 ; 20) → (0,50 ; 2,57), entre ses poteaux ; (30 ; 30) avec R137 → (4,76 ; 3,66) ; « sans-regle », ballon en (5 ; 20) : (2 ; 8,38), à 4,7 m hors du poteau (le défaut de R136)")]
    [InlineData("s101-axe", 2.0, 0.0)]
    [InlineData("s101", 1.44, 1.83)]
    [InlineData("s101-ligne", 0.50, 2.57)]
    [InlineData("s101-loin", 4.76, 3.66)]
    [InlineData("s101-sans-regle", 2.0, 8.38)]
    public void S101_LeGardienEntreSesPoteaux(string situation, double u, double v)
    {
        Partie p = Jouer(situation);
        Proche(u, UV(p.Au(39), "A", 1).U, situation + " (u)");
        Proche(v, UV(p.Au(39), "A", 1).V, situation + " (v)");
    }

    [Fact(DisplayName = "S84 « entre-poteaux » (R157, test de sens 8) : le porteur glisse de v = −15 à +15 ; le gardien ne sort jamais de ses poteaux (|v| ≤ 3,66 à chaque pas) ; S84 sans R157 garde son empreinte ; le calcul direct donne |v| ≤ 3,66 pour toute place du ballon")]
    public void S84_EntrePoteaux()
    {
        Partie p = Jouer("s84-entre-poteaux");
        foreach (Trame t in p.Trames) Assert.True(Math.Abs(UV(t, "B", 1).V) <= 3.66 + 1e-9, $"pas {t.Pas}");
        Assert.Equal(Jouer("s84").Empreinte, Jouer("s84", new[] { "gardien_bissectrice" }).Empreinte);

        var equipes = new[] { new EquipeDeDecision("A", p.Entree.Equipes.A.Tactique), new EquipeDeDecision("B", p.Entree.Equipes.B.Tactique) };
        var d = new DecisionDesJoueurs(new LecteurDeReglages(p.Entree.ReglagesMoteur), 105.0, 68.0, equipes, Array.Empty<PosteImpose>())
        {
            TirEtGardien = new InterrupteursDuTirEtDuGardien(GardienSurLaBissectrice: true, GardienQuiMonte: true),
            DefenseCollective = new InterrupteursDeLaDefenseCollective(GardienEntreSesPoteaux: true),
        };
        for (double profondeur = 0.0; profondeur <= 60.0; profondeur += 2.5)
            for (double y = -34.0; y <= 34.0; y += 2.0)
            {
                (double cp, double cy) = d.CibleSurLaBissectrice(profondeur, y);
                Assert.True(Math.Abs(cy) <= 3.66 + 1e-9 && cp >= 0.0 && cp <= 16.5, $"ballon ({profondeur} ; {y}) : cible ({cp} ; {cy})");
            }
        // Ballon dans l'axe : la même cible que R136.
        var r136 = new DecisionDesJoueurs(new LecteurDeReglages(p.Entree.ReglagesMoteur), 105.0, 68.0, equipes, Array.Empty<PosteImpose>())
        { TirEtGardien = new InterrupteursDuTirEtDuGardien(GardienSurLaBissectrice: true) };
        Assert.Equal(r136.CibleSurLaBissectrice(16.0, 0.0), d.CibleSurLaBissectrice(16.0, 0.0));
    }

    // ================================================================== S102 : R150

    [Fact(DisplayName = "S102 (R150, l'autre bouge) : au pas 31, B8 est en v = 0 et court vers v positif ; avec la règle, le bloc de A (v moyen des dix joueurs de champ) est plus loin du côté où va le ballon que sans elle (plus d'un demi-mètre) ; « retour » : le trajet inverse donne le v moyen opposé ; sans la règle, la scène est la même qu'avant le chantier")]
    public void S102_LeBlocGlisse()
    {
        double VMoyen(Partie p) => Enumerable.Range(2, 10).Average(n => UV(p.Au(31), "A", n).V);
        Partie avec = Jouer("s102"), sans = Jouer("s102-sans-regle"), retour = Jouer("s102-retour");
        Proche(0.0, UV(avec.Au(31), "B", 8).V, "B8 au pas 31");
        Assert.True(VMoyen(avec) - VMoyen(sans) > 0.5, $"avec {VMoyen(avec)}, sans {VMoyen(sans)}");
        Proche(-VMoyen(avec), VMoyen(retour), "retour : le décalage opposé", 0.02);
    }

    // ================================================================== les commandes

    private sealed record Resultat(int Code, string Sortie, string Erreurs);

    private static Resultat Lancer(string racine, params string[] args)
    {
        var sortie = new StringWriter { NewLine = "\n" };
        var erreurs = new StringWriter { NewLine = "\n" };
        int code = Application.Lancer(args, sortie, erreurs, racine);
        return new Resultat(code, sortie.ToString(), erreurs.ToString());
    }

    private static readonly Lazy<string> RacineCourte = new(() =>
    {
        string racine = Depot.CopieDesDonnees();
        Depot.Remplacer(racine, "donnees/reglages/agents.json", "\"valeur\": 16800", "\"valeur\": 600");
        return racine;
    });

    [Fact(DisplayName = "Chantier 4, commandes : « match --avec-defense-collective » seule est refusée en clair, avec la commande à écrire (elle exige --avec-pressing-sur-la-passe) ; avec, le match dit que la défense collective est allumée, change d'empreinte et affiche le bloc des compteurs ; « rejouer » accepte l'option et retrouve la même empreinte ; « lot --differencie » l'accepte aussi, la refuse sans le pressing, et écrit dans un autre dossier ; deux fois le même match allumé : la même empreinte")]
    public void Commandes()
    {
        string racine = RacineCourte.Value;
        const string option = "--avec-defense-collective", pressing = "--avec-pressing-sur-la-passe";
        Assert.Equal(option, CommandeMatch.DrapeauAvecDefenseCollective);

        foreach (string[] commande in new[] { new[] { "match", "--graine", "5", option }, new[] { "rejouer", "--graine", "5", option }, new[] { "lot", "--matchs", "1", "--differencie", option } })
        {
            Resultat seule = Lancer(racine, commande);
            Assert.NotEqual(0, seule.Code);
            Assert.Contains("Ajoute " + pressing, seule.Sortie + seule.Erreurs);
            Assert.Contains("Exemple : ./simu", seule.Sortie + seule.Erreurs);
            Assert.Contains(pressing + " " + option, seule.Sortie + seule.Erreurs);
        }
        Resultat lotOrdinaire = Lancer(racine, "lot", "--matchs", "1", pressing, option);
        Assert.NotEqual(0, lotOrdinaire.Code);
        Assert.Contains("--differencie", lotOrdinaire.Sortie + lotOrdinaire.Erreurs);

        Resultat sans = Lancer(racine, "match", "--graine", "5", pressing);
        Resultat avec = Lancer(racine, "match", "--graine", "5", pressing, option);
        Assert.Equal(0, avec.Code);
        Assert.Contains("Défense collective (R149 à R157, avec les lots 1 et 2, R116 à R125) allumée", avec.Sortie);
        Assert.DoesNotContain("Défense collective (R149 à R157, avec les lots 1 et 2, R116 à R125) allumée", sans.Sortie);
        Assert.Contains("Règles allumées : R149, R150, R151, R152, R153, R154, R155, R156, R157.", avec.Sortie);
        Assert.Contains("Pour allumer le chantier : " + pressing + " " + option, sans.Sortie);
        Assert.Contains("(a) Tirs de 12 m ou moins", sans.Sortie);
        string Empreinte(Resultat r) => Regex.Match(r.Sortie, @"[0-9a-f]{4}\.[0-9a-f]{4}\.[0-9a-f]{4}").Value;
        Assert.NotEqual("", Empreinte(avec));
        Assert.NotEqual(Empreinte(sans), Empreinte(avec));
        Assert.Equal(Empreinte(avec), Empreinte(Lancer(racine, "match", "--graine", "5", pressing, option)));

        Resultat rejoue = Lancer(racine, "rejouer", "--graine", "5", "--sans-ouvrir", pressing, option);
        Assert.Equal(0, rejoue.Code);
        Assert.Contains(Empreinte(avec), rejoue.Sortie);

        Resultat lot = Lancer(racine, "lot", "--matchs", "1", "--differencie", pressing, option);
        Assert.Equal(0, lot.Code);
        Assert.Contains("règles du chantier allumées", lot.Sortie);
        Assert.Contains("-defense-collective-graines-1-a-1", lot.Sortie);
        Assert.NotEqual(LotDifferencie.Dossier(1, 1, true), LotDifferencie.Dossier(1, 1, true, avecDefenseCollective: true));
    }
}
