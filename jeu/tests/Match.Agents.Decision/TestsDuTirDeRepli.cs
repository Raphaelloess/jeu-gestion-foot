using System.Globalization;
using Jeu.Commande;
using Jeu.Commande.Commandes;
using Jeu.Donnees;
using Jeu.Match.Agents;
using Jeu.Match.Agents.Decision;
using Jeu.Match.Contrat;
using Jeu.Noyau;
using Xunit;

namespace Jeu.Tests.Decision;

/// <summary>
/// R113, « tirer de loin, faute de mieux » (spécification des étapes 1 et 2, R113 et S59, 2026-12-13 ; précisions de lecture de
/// `design-technique`). Les tests de sens de la spécification : (1) règle éteinte, même empreinte qu'avant ; (2) S59, ligne « tir »
/// au pas 2 avec « repli » : « oui », sur toute graine ; (3) chaque condition rendue fausse seule : aucun tir au pas 2 ; (4) la plus
/// grande distance d'où part le tir de repli ne baisse jamais quand le cran de « tirs_de_loin » monte. Aucun test sur un nombre de
/// tirs d'un match : ce sont des signaux, jamais des cibles.
///
/// Les nombres attendus viennent du programme specs/moteur-de-match/calculs/compensation_tete_tir.py, partie 4 (relancé le
/// 2026-12-15, « aucun écart ») : notes de A8, fD = 0,5, p0 = 0,107, vise_but [−2,66 ; 1,00], et les distances limites dans l'axe
/// (cran 1 : 17,40 m ; cran 3 : 21,96 m ; cran 5 : 31,78 m). Positions : repère de A, qui attaque vers u = 105 ; x = u − 52,5, y = −v.
/// </summary>
public class TestsDuTirDeRepli
{
    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    private sealed record Partie(List<LigneDuJournal> Lignes, List<DecisionNotee> Decisions)
    {
        public Evenement[] Evenements => Lignes.OfType<Evenement>().ToArray();
        public Evenement[] Tirs => Evenements.Where(e => e.Genre == "tir").ToArray();
        public string Empreinte => ((Fin)Lignes[^1]).Empreinte;
        /// <summary>La décision de A8 jouée au pas « pas » (sa première : le pas 2, « controle.delai »).</summary>
        public DecisionNotee DeA8(long pas = 2) => Decisions.Single(d => d.Pas == pas && d.Equipe == "A" && d.Numero == 8);
    }

    private static MoteurAgents Moteur(bool sansTirDeRepli = false) => new(Moteurs.ReglagesTactiquesNonLus) { SansTirDeRepli = sansTirDeRepli };

    /// <summary>Joue une situation du dépôt (ou d'une copie), avec les notes du porteur (elles ne changent rien au match).</summary>
    private static Partie Jouer(string situation, long graine = 1, bool sansTirDeRepli = false, string? racine = null)
    {
        var donnees = new DonneesDuJeu(racine ?? Depot.Racine);
        var decisions = new List<DecisionNotee>();
        MoteurAgents m = Moteur(sansTirDeRepli);
        m.NotesDuPorteur = decisions.Add;
        EntreeDuMatch entree = CommandeSituation.Entree(donnees, m, donnees.LireSituation(situation), graine);
        return new Partie(JournalDuMatch.Jouer(m, entree).Select(l => l.Ligne).ToList(), decisions);
    }

    private static int _numero;

    /// <summary>
    /// Une variante de S59 écrite dans une copie des données : « changer » reçoit le texte de s59.json et rend celui de la
    /// variante. Rend la racine de la copie et le nom de la variante.
    /// </summary>
    private static (string Racine, string Nom) Variante(Func<string, string> changer, string? racine = null)
    {
        racine ??= Depot.CopieDesDonnees();
        string nom = "s59-essai-" + Interlocked.Increment(ref _numero).ToString(Invariant);
        string texte = File.ReadAllText(Path.Combine(Depot.Racine, "donnees", "situations", "s59.json"));
        Assert.Contains("\"nom\": \"s59\"", texte);
        string variante = changer(texte.Replace("\"nom\": \"s59\"", $"\"nom\": \"{nom}\""));
        File.WriteAllText(Path.Combine(racine, "donnees", "situations", nom + ".json"), variante);
        return (racine, nom);
    }

    /// <summary>Remplace une position [u, v] écrite dans s59.json ; elle doit y être une seule fois.</summary>
    private static string Remplacer(string texte, string avant, string apres)
    {
        Assert.Equal(1, texte.Split(avant).Length - 1);
        return texte.Replace(avant, apres);
    }

    private static string F(double x) => x.ToString("0.###", Invariant);

    private static Valeur Champ(Evenement e, string nom) => e.ChampPropre(nom)!;

    private static Valeur References() =>
        Valeur.LireJson(File.ReadAllText(Depot.Chemin("tests", "references", "empreintes-avant-tir-de-repli.json")));

    // ------------------------------------------------------------------ test 1 : l'interrupteur

    [Fact(DisplayName = "R113, test 1, interrupteur (hors du fichier de réglages), situations : éteinte (SansTirDeRepli), les 136 situations d'avant retrouvent leur empreinte (tests/references/empreintes-avant-tir-de-repli.json, relevées avant le code, graine 1) ; le jeu ne règle jamais l'interrupteur ; il n'éteint que R113 (pas le jeu de tête), et SansJeuDeTete ne l'éteint pas")]
    public void Test1_Interrupteur_Situations()
    {
        Assert.False(new MoteurAgents(Moteurs.ReglagesTactiquesNonLus).SansTirDeRepli);
        Assert.False(new MoteurAgents(Moteurs.ReglagesTactiquesNonLus) { SansJeuDeTete = true }.SansTirDeRepli);
        MoteurAgents seul = Moteur(true);
        Assert.False(seul.SansDuelAerien || seul.SansPointDeTete || seul.SansTeteSansDuel || seul.SansDegagementDeLaTete || seul.SansCouvertureDuDuel);
        Valeur situations = References().Chercher("situations")!;
        Assert.Equal(136, situations.Champs.Count);
        var ecarts = new List<string>();
        foreach (Champ c in situations.Champs)
        {
            string obtenue = Jouer(c.Nom, sansTirDeRepli: true).Empreinte;
            if (obtenue != c.Valeur.EnTexte()) ecarts.Add($"{c.Nom} : {c.Valeur.EnTexte()} attendue, {obtenue} obtenue");
        }
        Assert.True(ecarts.Count == 0, "Situations changées avec R113 éteinte : " + string.Join(" ; ", ecarts));
    }

    [Theory(DisplayName = "R113, test 1, interrupteur, matchs : éteinte, les graines 1, 42, 43, 2026 et 18 retrouvent l'empreinte d'avant R113 (b5b8.face.35d0 pour la 42, f333.a40f.607d pour la 18) ; allumée, une autre empreinte")]
    [InlineData(1L)]
    [InlineData(42L)]
    [InlineData(43L)]
    [InlineData(2026L)]
    [InlineData(18L)]
    public void Test1_Interrupteur_Matchs(long graine)
    {
        string avant = References().Chercher("graines")!.Chercher(graine.ToString(Invariant))!.EnTexte();
        if (graine == 42) Assert.Equal("b5b8.face.35d0", avant);
        if (graine == 18) Assert.Equal("f333.a40f.607d", avant);
        EntreeDuMatch entree = PreparationDuMatch.Preparer(Depot.Racine, "agents", "base").Entree(graine, false);
        Assert.Equal(avant, ((Fin)JournalDuMatch.Jouer(Moteur(true), entree).Last().Ligne).Empreinte);
        Assert.NotEqual(avant, ((Fin)JournalDuMatch.Jouer(Moteur(false), entree).Last().Ligne).Empreinte);
    }

    [Theory(DisplayName = "R113, tout couper : le jeu de tête (SansJeuDeTete) et R113 (SansTirDeRepli) éteints, les graines 42 et 18 retrouvent l'empreinte de main d'avant la tâche 2.4 (b318.a678.e3f9 et 8708.c627.e00f)")]
    [InlineData(42L, "b318.a678.e3f9")]
    [InlineData(18L, "8708.c627.e00f")]
    public void ToutCouper(long graine, string main)
    {
        EntreeDuMatch entree = PreparationDuMatch.Preparer(Depot.Racine, "agents", "base").Entree(graine, false);
        var moteur = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus) { SansJeuDeTete = true, SansTirDeRepli = true };
        Assert.Equal(main, ((Fin)JournalDuMatch.Jouer(moteur, entree).Last().Ligne).Empreinte);
    }

    [Fact(DisplayName = "R113, interrupteur dans une situation : le nom « tir_de_repli » de la clé « regles_eteintes » fait la même chose que SansTirDeRepli ; « s59-sans-regle » : aucun tir au pas 2, A8 conduit sur le côté (vers les v positifs, première des deux conduites de côté à égalité), et aucune ligne « tir » n'a de champ « repli »")]
    public void Test1_Interrupteur_DansUneSituation()
    {
        Assert.Equal("tir_de_repli", MoteurAgents.RegleTirDeRepli);
        Assert.Contains(MoteurAgents.RegleTirDeRepli, LectureDesSituations.ReglesQuOnPeutEteindre);
        Partie sans = Jouer("s59-sans-regle");
        Assert.Equal(Jouer("s59-sans-regle", sansTirDeRepli: true).Empreinte, sans.Empreinte);
        Assert.DoesNotContain(sans.Tirs, t => t.Pas == 2);
        Assert.All(sans.Tirs, t => Assert.Null(t.ChampPropre("repli")));
        Assert.Contains(sans.DeA8().Choix, new[] { DecisionDesJoueurs.OptionConduiteDroite, DecisionDesJoueurs.OptionConduiteGauche });
        Evenement conduite = sans.Evenements.Single(e => e.Genre == "conduite" && e.Pas == 2);
        // Vers les v positifs : y = −v négatif.
        Assert.True(Champ(conduite, "arrivee").Elements[1].EnReel() < -1.0, conduite.ChampPropre("arrivee")!.EnJson());
    }

    // ------------------------------------------------------------------ test 2 : S59

    [Fact(DisplayName = "R113, test 2, S59 (graine 1) : notes de A8 au pas 2 comme le programme (tir 0,0025 ; conduite vers le but 0,1497 avec fD = 0,5 ; conduites de côté 0,1968 ; temporisation 0,1821 ; passe en retrait vers A6 0,1352), pression 0 ; il retient le tir alors que sa note est la plus basse : ligne « tir » de A8 au pas 2, « repli » : « oui », vise_but [−2,66 ; 1,00]")]
    public void Test2_S59_LesNotesEtLeTir()
    {
        Partie p = Jouer("s59");
        DecisionNotee d = p.DeA8();
        Assert.Equal(0.0, d.Pression);
        double Note(string option) => d.Options.Single(o => o.Option == option).NoteSansBruit;
        Assert.Equal(0.0025, Note(DecisionDesJoueurs.OptionTir), 4);
        Assert.Equal(0.1497, Note(DecisionDesJoueurs.OptionConduiteBut), 4);
        Assert.Equal(0.5, d.Options.Single(o => o.Option == DecisionDesJoueurs.OptionConduiteBut).Fermeture!.Value, 9);
        Assert.Equal(0.1968, Note(DecisionDesJoueurs.OptionConduiteDroite), 4);
        Assert.Equal(0.1968, Note(DecisionDesJoueurs.OptionConduiteGauche), 4);
        Assert.Equal(0.1821, Note(DecisionDesJoueurs.OptionTemporisation), 4);
        Assert.Equal(0.1352, d.Options.Single(o => o.Option == DecisionDesJoueurs.OptionPasseAuSol && o.Cible == 6).NoteSansBruit, 4);
        // Le tir a la note la plus basse : seul R113 peut le faire retenir.
        Assert.All(d.Options.Where(o => o.Option != DecisionDesJoueurs.OptionTir), o => Assert.True(o.Note > Note(DecisionDesJoueurs.OptionTir)));
        Assert.Equal(DecisionDesJoueurs.OptionTir, d.Choix);

        Evenement tir = p.Tirs.Single(t => t.Pas == 2);
        Assert.Equal(("A", 8), (tir.Equipe, tir.Joueur!.Value));
        Assert.Equal("oui", Champ(tir, "repli").EnTexte());
        Assert.Equal(-2.66, Champ(tir, "vise_but").Elements[0].EnReel(), 2);
        Assert.Equal(1.00, Champ(tir, "vise_but").Elements[1].EnReel(), 2);
    }

    [Fact(DisplayName = "R113, test 2, S59 sur toute graine (1 à 20) : ligne « tir » de A8 au pas 2, « repli » : « oui » ; l'issue dépend de l'erreur de frappe (arrêt, but, non cadré ou contre) : plusieurs issues différentes sur ces graines")]
    public void Test2_S59_SurToutesLesGraines()
    {
        var issues = new HashSet<string>();
        for (long graine = 1; graine <= 20; graine++)
        {
            Evenement tir = Jouer("s59", graine).Tirs.First();
            Assert.Equal((2L, "A", 8, "oui"), (tir.Pas, tir.Equipe, tir.Joueur!.Value, Champ(tir, "repli").EnTexte()));
            issues.Add(tir.Issue!);
        }
        Assert.True(issues.Count >= 2, "une seule issue sur 20 graines : " + string.Join(", ", issues));
    }

    // ------------------------------------------------------------------ test 3 : chaque condition seule

    [Fact(DisplayName = "R113, test 3 (a) il a le temps : B6 rapproché à 3 m, en (88 ; 0) : pression 0,25 à la décision du pas 2, aucun tir au pas 2")]
    public void Test3a_Pression()
    {
        (string racine, string nom) = Variante(t => Remplacer(t, "\"position\": [\n        92,\n        0\n      ]", "\"position\": [\n        88,\n        0\n      ]"));
        Partie p = Jouer(nom, racine: racine);
        Assert.Equal(0.25, p.DeA8().Pression, 9);
        Assert.NotEqual(DecisionDesJoueurs.OptionTir, p.DeA8().Choix);
        Assert.DoesNotContain(p.Tirs, t => t.Pas == 2);
    }

    [Fact(DisplayName = "R113, test 3 (b) il ne peut plus avancer : variante « axe-ouvert » (sans B6) : la conduite vers le but est libre (fD = 0, note 0,2056), A8 avance au pas 2, aucun tir au pas 2")]
    public void Test3b_AxeOuvert()
    {
        Partie p = Jouer("s59-axe-ouvert");
        OptionNotee conduite = p.DeA8().Options.Single(o => o.Option == DecisionDesJoueurs.OptionConduiteBut);
        Assert.Equal(0.0, conduite.Fermeture!.Value);
        Assert.Equal(0.2056, conduite.NoteSansBruit, 4);
        Assert.Equal(DecisionDesJoueurs.OptionConduiteBut, p.DeA8().Choix);
        Assert.DoesNotContain(p.Tirs, t => t.Pas == 2);
    }

    [Fact(DisplayName = "R113, test 3 (c) personne à servir devant : un partenaire A9 posté en (95 ; 10), plus près du but, à ligne ouverte (f = 0) : aucun tir au pas 2")]
    public void Test3c_UnPartenaireDevant()
    {
        string a9 = "    {\n      \"equipe\": \"A\",\n      \"numero\": 9,\n      \"statut\": \"libre\",\n      \"position\": null,\n      \"poste\": [\n        95,\n        10\n      ],\n" +
                    "      \"vitesse\": [\n        0,\n        0\n      ],\n      \"cible\": null,\n      \"allure\": null,\n      \"geste\": null,\n      \"attributs\": {}\n    },\n";
        (string racine, string nom) = Variante(t => Remplacer(t, "  \"joueurs\": [\n", "  \"joueurs\": [\n" + a9));
        Partie p = Jouer(nom, racine: racine);
        DecisionNotee d = p.DeA8();
        OptionNotee passe = d.Options.Single(o => o.Option == DecisionDesJoueurs.OptionPasseAuSol && o.Cible == 9);
        Assert.Equal(0.0, passe.Fermeture!.Value);
        Assert.NotEqual(DecisionDesJoueurs.OptionTir, d.Choix);
        Assert.DoesNotContain(p.Tirs, t => t.Pas == 2);
    }

    [Fact(DisplayName = "R113, test 3 (d) il y croit : variante « cran-1 » (dernier_tiers.tirs_de_loin au cran 1, p0 = −0,053) : aucun tir au pas 2")]
    public void Test3d_Cran1()
    {
        Partie p = Jouer("s59-cran-1");
        Assert.NotEqual(DecisionDesJoueurs.OptionTir, p.DeA8().Choix);
        Assert.DoesNotContain(p.Tirs, t => t.Pas == 2);
    }

    // ------------------------------------------------------------------ test 4 : sens de la consigne

    /// <summary>
    /// La plus grande distance au but (pas de 0,5 m, de 15 à 33 m, dans l'axe) d'où A8 tire de repli à sa première décision, pour
    /// une tactique de A : A8 en (105 − d ; 0), B6 figé 7 m devant lui, A6 posté 5 m derrière lui et 12 m sur le côté, B4 et B5
    /// figés à leur place (fermeurs) ; rien si jamais.
    /// </summary>
    private static double? PlusGrandeDistance(string tactique)
    {
        string racine = Depot.CopieDesDonnees();
        double? plusGrande = null;
        for (double d = 15.0; d <= 33.0; d += 0.5)
        {
            double u = 105.0 - d;
            (string _, string nom) = Variante(t =>
            {
                t = Remplacer(t, "\"position\": [\n        85,\n        0\n      ]", $"\"position\": [\n        {F(u)},\n        0\n      ]");
                t = Remplacer(t, "\"position\": [\n        92,\n        0\n      ]", $"\"position\": [\n        {F(u + 7.0)},\n        0\n      ]");
                t = Remplacer(t, "\"poste\": [\n        80,\n        12\n      ]", $"\"poste\": [\n        {F(u - 5.0)},\n        12\n      ]");
                t = Remplacer(t, "\"duree\": 30", "\"duree\": 3");
                return Remplacer(t, "\"tactique\": \"base-442\"\n    },\n    \"B\"", $"\"tactique\": \"{tactique}\"\n    }},\n    \"B\"");
            }, racine);
            Partie p = Jouer(nom, racine: racine);
            if (p.Tirs.Any(t => t.Pas == 2 && t.Joueur == 8 && Champ(t, "repli").EnTexte() == "oui")) plusGrande = d;
        }
        return plusGrande;
    }

    [Fact(DisplayName = "R113, test 4, sens de la consigne : la plus grande distance d'où le tir de repli part (dans l'axe, au demi-mètre) ne baisse jamais quand le cran de dernier_tiers.tirs_de_loin monte (1, 3, 5) ; elle est au demi-mètre sous les limites du programme (17,40 ; 21,96 ; 31,78 m) : 17 ; 21,5 ; 31,5 m")]
    public void Test4_SensDeLaConsigne()
    {
        double? cran1 = PlusGrandeDistance("base-442-tirs-de-loin-1"), cran3 = PlusGrandeDistance("base-442"), cran5 = PlusGrandeDistance("base-442-tirs-de-loin-5");
        Assert.True(cran1 <= cran3 && cran3 <= cran5, $"cran 1 : {cran1} m ; cran 3 : {cran3} m ; cran 5 : {cran5} m");
        Assert.Equal((17.0, 21.5, 31.5), (cran1!.Value, cran3!.Value, cran5!.Value));
    }

    // ------------------------------------------------------------------ le journal

    [Fact(DisplayName = "R113, journal : dans le match de la graine 42, chaque ligne « tir » porte « repli » (« oui » ou « non »), et il y a des deux ; R113 éteinte, aucune ne le porte ; un tir forcé par une situation (S42) porte « non »")]
    public void LeChampRepli()
    {
        EntreeDuMatch entree = PreparationDuMatch.Preparer(Depot.Racine, "agents", "base").Entree(42, false);
        Evenement[] tirs = JournalDuMatch.Jouer(Moteur(false), entree).Select(l => l.Ligne).OfType<Evenement>().Where(e => e.Genre == "tir").ToArray();
        Assert.All(tirs, t => Assert.Contains(Champ(t, "repli").EnTexte(), new[] { "oui", "non" }));
        Assert.Contains(tirs, t => Champ(t, "repli").EnTexte() == "oui");
        Assert.Contains(tirs, t => Champ(t, "repli").EnTexte() == "non");
        Evenement[] sans = JournalDuMatch.Jouer(Moteur(true), entree).Select(l => l.Ligne).OfType<Evenement>().Where(e => e.Genre == "tir").ToArray();
        Assert.All(sans, t => Assert.Null(t.ChampPropre("repli")));
        Assert.Equal("non", Champ(Jouer("s42").Tirs.Single(), "repli").EnTexte());
    }
}
