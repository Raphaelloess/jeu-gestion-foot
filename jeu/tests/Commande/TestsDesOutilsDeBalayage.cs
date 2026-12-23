using Jeu.Commande;
using Jeu.Commande.Balayage;
using Jeu.Commande.Commandes;
using Jeu.Match.Agents;
using Jeu.Match.Contrat;
using Xunit;

namespace Jeu.Tests.LigneDeCommande;

/// <summary>
/// Les outils décidés par le board du 2026-12-23 : la liste unique des interrupteurs, le balayage, « choisir les cas ».
/// Aucun ne touche une règle du moteur : ces tests le prouvent par les empreintes de référence.
/// </summary>
public class TestsDesOutilsDeBalayage
{
    private static (int Code, string Sortie, string Erreurs) Lancer(string racine, params string[] args)
    {
        var sortie = new StringWriter { NewLine = "\n" };
        var erreurs = new StringWriter { NewLine = "\n" };
        int code = Application.Lancer(args, sortie, erreurs, racine);
        return (code, sortie.ToString(), erreurs.ToString());
    }

    [Fact(DisplayName = "Interrupteurs : seize lots, clés et options uniques, et chaque option est une option de « match »")]
    public void SeizeLotsUniques()
    {
        Assert.Equal(16, Interrupteurs.Lots.Count);
        Assert.Equal(16, Interrupteurs.Lots.Select(l => l.Cle).Distinct().Count());
        Assert.Equal(16, Interrupteurs.Lots.Select(l => l.Option).Distinct().Count());
        string[] optionsDeMatch =
        {
            CommandeMatch.DrapeauAvecRetoucheDuVaEtVient, CommandeMatch.DrapeauAvecFermetureDesLignes, CommandeMatch.DrapeauAvecSortirOuTenir, CommandeMatch.DrapeauAvecPressingSurLaPasse,
            CommandeMatch.DrapeauAvecTirEtGardien, CommandeMatch.DrapeauAvecValeurDuJeu, CommandeMatch.DrapeauAvecDefenseCollective, CommandeMatch.DrapeauAvecCorrectionsDuDiagnostic,
            CommandeMatch.DrapeauAvecValeurDeLaPossession, CommandeMatch.DrapeauAvecContactsEtDuels, CommandeMatch.DrapeauAvecJeuOuvert, CommandeMatch.DrapeauAvecLot12,
            CommandeMatch.DrapeauAvecLot13, CommandeMatch.DrapeauAvecLot14, CommandeMatch.DrapeauAvecLot14b, CommandeMatch.DrapeauAvecLot15,
        };
        Assert.Equal(optionsDeMatch.OrderBy(x => x), Interrupteurs.Lots.Select(l => l.Option).OrderBy(x => x));
    }

    [Fact(DisplayName = "Interrupteurs : la candidate est celle des treize options que le lot 15 exige, plus fermeture et sortir")]
    public void CandidateEgaleLesOptionsDuLot15()
    {
        var exigees = CommandeMatch.OptionsExigeesParLeLot15.Append(CommandeMatch.DrapeauAvecLot15).ToHashSet();
        var candidate = Interrupteurs.Candidate.Select(c => Interrupteurs.Trouver(c).Option).ToHashSet();
        Assert.Equal(exigees.Count + 2, candidate.Count);
        Assert.True(exigees.IsSubsetOf(candidate));
        Assert.Equal(new[] { CommandeMatch.DrapeauAvecFermetureDesLignes, CommandeMatch.DrapeauAvecSortirOuTenir }.OrderBy(x => x), candidate.Except(exigees).OrderBy(x => x));
    }

    [Fact(DisplayName = "Interrupteurs : la défense collective allume aussi les lots 1 et 2, comme l'option du même nom")]
    public void DefenseCollectiveAllumeLesLots1Et2()
    {
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Interrupteurs.Appliquer(m, new[] { "defense-collective" });
        Assert.True(m.AvecDefenseCollective && m.AvecFermetureDesLignes && m.AvecSortirOuTenir);
        Assert.False(m.AvecLot15);
        Assert.Throws<ErreurDeCommande>(() => Interrupteurs.Appliquer(new MoteurAgents(Moteurs.ReglagesTactiquesNonLus), new[] { "lot-99" }));
    }

    [Fact(DisplayName = "Balayage : les plans ont le nombre de configurations décidé par le board (17, 16, 105, 16)")]
    public void LesPlans()
    {
        PreparationDuMatch prep = PreparationDuMatch.Preparer(Depot.Racine, "agents", "base");
        var vide = Arguments.Lire("balayage", Array.Empty<string>(), new[] { "--lots" }, Array.Empty<string>());
        Assert.Equal(17, Plans.Construire("seuls", vide, prep).Count);
        Assert.Equal(16, Plans.Construire("tous-sauf-un", vide, prep).Count);
        Assert.Equal(105, Plans.Construire("paires", vide, prep).Count);
        Assert.Equal(16, Plans.Construire("bissection", vide, prep).Count);
        var sansSource = Plans.Construire("sans-source", vide, prep);
        Assert.True(sansSource.Count > 100, "72 réglages sans source, deux valeurs chacun (moins ceux dont la valeur ne change pas)");
        Assert.All(sansSource.Skip(1), c => Assert.Single(c.Reglages!));
        Assert.Equal(sansSource.Count, sansSource.Select(c => c.Nom).Distinct().Count());
    }

    [Fact(DisplayName = "Balayage : lots éteints, la graine 1 donne l'empreinte de référence et des comptes")]
    public void LaBaseRetrouveLEmpreinte()
    {
        PreparationDuMatch prep = PreparationDuMatch.Preparer(Depot.Racine, "agents", "base");
        Resultat r = Partie.Jouer(prep, Configuration.De(Array.Empty<string>()), 1);
        Assert.Null(r.Erreur);
        Assert.True(r.AuBout);
        Assert.Equal("87bd.115b.0fcb", r.Empreinte);
        Assert.True(r.Compte("tirs") > 0 && r.Compte("tirs") == r.Compte("tirs_A") + r.Compte("tirs_B"));
    }

    [Fact(DisplayName = "Balayage : un réglage inconnu est refusé en français, et une configuration refusée par le moteur se range comme erreur, sans arrêter le reste")]
    public void LesRefusSeRangent()
    {
        PreparationDuMatch prep = PreparationDuMatch.Preparer(Depot.Racine, "agents", "base");
        Resultat inconnu = Partie.Jouer(prep, new Configuration("x", Array.Empty<string>(), new Dictionary<string, double> { ["nexiste.pas"] = 1 }), 1);
        Assert.Contains("Réglage inconnu", inconnu.Erreur);
        Resultat sansPrerequis = Partie.Jouer(prep, Configuration.De(new[] { "valeur-du-jeu" }), 1);
        Assert.Contains("R133", sansPrerequis.Erreur);
    }

    [Fact(DisplayName = "Cas : un journal rangé en cas (tir cadré, penalty, tir pressé, attaque dans la surface)")]
    public void ExtraireDesCas()
    {
        var lignes = new List<LigneDuJournal>
        {
            new Trame { Pas = 99, Ballon = default!, JoueursA = new[] { new JoueurDeTrame(9, new Jeu.Noyau.PointCm(4400, 100), Array.Empty<Jeu.Noyau.Champ>()) },
                JoueursB = new[] { new JoueurDeTrame(4, new Jeu.Noyau.PointCm(4500, 150), Array.Empty<Jeu.Noyau.Champ>()) } },
            new Evenement { Pas = 100, Genre = "tir", Joueur = 9, Equipe = "A", Position = new Jeu.Noyau.PointCm(4400, 100), Issue = "cadre" },
            new Evenement { Pas = 300, Genre = "carton", Joueur = 4, Equipe = "B", Issue = "rouge" },
        };
        var cas = ExtractionDesCas.Extraire(lignes, "base", 7).ToList();
        Assert.Contains(cas, c => c.Type == "tir_cadre" && c.Pas == 100 && c.Graine == 7);
        Assert.Contains(cas, c => c.Type == "attaque_surface");
        Assert.Contains(cas, c => c.Type == "tir_presse" && c.Detail.Contains("1.1"));
        Assert.Contains(cas, c => c.Type == "rouge" && c.Equipe == "B");
        Assert.Equal(cas[0], UnCas.Lire(cas[0].Ligne()));
    }

    [Fact(DisplayName = "Rejouer : --candidate et --lots donnent les lots du moteur ; --a et --cas ouvrent la page 5 s avant (leçon du 20/12 : rejouer accepte la configuration candidate)")]
    public void RejouerAccepteLaCandidate()
    {
        var ctx = new Contexte(Depot.Racine, TextWriter.Null, TextWriter.Null);
        (string[] reste, ChoixDeLaPage choix) = ChoixDeLaPage.Lire(ctx, new[] { "--graine", "42", "--candidate", "--a", "34:12", "--sans-ouvrir" });
        Assert.Equal(new[] { "--graine", "42", "--sans-ouvrir" }, reste);
        Assert.Equal(Interrupteurs.Candidate.OrderBy(x => x), choix.Lots.OrderBy(x => x));
        Assert.Equal((34 * 60 + 12) * 10 - 50, choix.PasInitial);
        (_, ChoixDeLaPage deux) = ChoixDeLaPage.Lire(ctx, new[] { "--lots", "lot-12,lot-15" });
        Assert.Equal(new[] { "lot-12", "lot-15" }, deux.Lots);
        Assert.Throws<ErreurDeCommande>(() => ChoixDeLaPage.Lire(ctx, new[] { "--a", "34" }));
    }

    [Fact(DisplayName = "Cas : « ./simu cas » liste, numérote, garde la liste ; « rejouer --cas » rejoue la bonne graine et ouvre la page à la bonne minute, empreinte inchangée")]
    public void CasPuisRejouer()
    {
        string racine = Depot.CopieDesDonnees();
        var (code, sortie, erreurs) = Lancer(racine, "cas", "--sans-lots", "--graines", "1-1", "--types", "tir_cadre,penalty", "--hasard", "3");
        Assert.True(code == 0, erreurs + sortie);
        Assert.Contains("tir_cadre :", sortie);
        Assert.Contains("penalty : 0 cas", sortie);
        Assert.Contains("moins de 5 cas", sortie);
        string[] liste = File.ReadAllLines(Path.Combine(racine, "sorties", "cas", "liste.tsv"));
        Assert.Equal(3, liste.Length);
        UnCas premier = UnCas.Lire(liste[0]);
        var (code2, sortie2, erreurs2) = Lancer(racine, "rejouer", "--cas", "1", "--sans-ouvrir");
        Assert.True(code2 == 0, erreurs2 + sortie2);
        Assert.Contains("Empreinte : 87bd.115b.0fcb", sortie2);
        string page = File.ReadAllText(Path.Combine(racine, "sorties", "matchs", "match-1.html"));
        Assert.Contains($"window.PAS_INITIAL = {Math.Max(0, premier.Pas - 50)};", page);
        var (code3, _, erreurs3) = Lancer(racine, "rejouer", "--cas", "9", "--sans-ouvrir");
        Assert.Equal(1, code3);
        Assert.Contains("n'existe pas", erreurs3);
    }
}
