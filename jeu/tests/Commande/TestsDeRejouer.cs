using System.Text.RegularExpressions;
using Jeu.Commande;
using Jeu.Commande.Commandes;
using Xunit;

namespace Jeu.Tests.LigneDeCommande;

/// <summary>
/// La commande rejouer. Tous ces tests passent --sans-ouvrir ou un faux « ouvreur » : lancer
/// « ./simu verifier » n'ouvre jamais de fenêtre de navigateur.
/// </summary>
public class TestsDeRejouer
{
    private sealed record Resultat(int Code, string Sortie, string Erreurs)
    {
        public string[] Lignes => Sortie.TrimEnd('\n').Split('\n');
    }

    private const string LigneMoteur = "Moteur    : factice, version 1      (par défaut ; MOTEUR FACTICE : ce n'est pas encore du football)";
    private const string LigneScenario = "Scénario  : essai                   (par défaut)";
    private static readonly Regex LigneEmpreinte = new(@"^Empreinte : [0-9a-f]{4}\.[0-9a-f]{4}\.[0-9a-f]{4}$");

    private static Resultat Lancer(string racine, params string[] args)
    {
        var sortie = new StringWriter { NewLine = "\n" };
        var erreurs = new StringWriter { NewLine = "\n" };
        int code = Application.Lancer(args, sortie, erreurs, racine);
        return new Resultat(code, sortie.ToString(), erreurs.ToString());
    }

    private static Resultat Rejouer(string racine, Func<string, bool> ouvrir, params string[] options)
    {
        var sortie = new StringWriter { NewLine = "\n" };
        var erreurs = new StringWriter { NewLine = "\n" };
        int code = new CommandeRejouer(ouvrir).Executer(new Contexte(racine, sortie, erreurs), new[] { "--graine", "42" }.Concat(options).ToArray());
        return new Resultat(code, sortie.ToString(), erreurs.ToString());
    }

    /// <summary>Une copie des données où le match ne dure qu'une minute.</summary>
    private static string RacineCourte()
    {
        string racine = Depot.CopieDesDonneesFactice();
        Depot.EcrireReglage(racine, "temps.duree_du_match", "1,");
        Depot.EcrireReglage(racine, "temps.pas_par_seconde", "10,");
        return racine;
    }

    private static string Journal(string racine) => Path.Combine(racine, "sorties", "matchs", "match-42.journal.jsonl");
    private static string Page(string racine) => Path.Combine(racine, "sorties", "matchs", "match-42.html");
    private static string Ancien(string racine) => Path.Combine(racine, "sorties", "matchs", "match-42.journal.ancien.jsonl");

    [Fact(DisplayName = "Rejouer, cas 2 de la maquette : aucun journal enregistré, « rien à comparer », ni OUI ni NON")]
    public void AucunJournal()
    {
        string racine = RacineCourte();
        Resultat r = Lancer(racine, "rejouer", "--graine", "42", "--sans-ouvrir");
        Assert.Equal(0, r.Code);
        Assert.Equal("", r.Erreurs);
        string[] l = r.Lignes;
        Assert.Equal(9, l.Length);
        Assert.Equal(LigneMoteur, l[0]);
        Assert.Equal(LigneScenario, l[1]);
        Assert.Equal("Match rejoué à partir de la graine 42.", l[2]);
        Assert.Equal("Aucun journal enregistré pour cette graine : rien à comparer.", l[3]);
        Assert.Equal("Le match vient d'être joué. Journal écrit dans : sorties/matchs/match-42.journal.jsonl", l[4]);
        Assert.Matches(LigneEmpreinte, l[5]);
        Assert.Equal("Page écrite dans : sorties/matchs/match-42.html", l[6]);
        Assert.Equal("Page non ouverte (option --sans-ouvrir). Pour la voir, double-clique sur ce fichier :", l[7]);
        Assert.Equal(Page(racine), l[8]);
        Assert.DoesNotContain("OUI", r.Sortie);
        Assert.DoesNotContain("NON", r.Sortie);

        Assert.True(File.Exists(Journal(racine)));
        Assert.False(File.Exists(Journal(racine) + ".en-cours"));
        // La page vient du fichier du journal : le bandeau du moteur factice, et le match de la graine 42.
        string page = File.ReadAllText(Page(racine));
        Assert.Contains("MOTEUR FACTICE", page);
        Assert.Contains("<title>Match rejoué, graine 42 : Équipe A (ronds) contre Équipe B (carrés)</title>", page);
        Assert.Equal(601, Regex.Match(page, "<script id=\"donnees-trames\"[^>]*>\n(.*?)\n</script>", RegexOptions.Singleline).Groups[1].Value.Split('\n').Length);
    }

    [Fact(DisplayName = "Rejouer, cas 1 de la maquette : la seconde fois, « Identique au journal enregistré : OUI » et la même empreinte")]
    public void DeuxFois_Identique()
    {
        string racine = RacineCourte();
        Resultat premier = Lancer(racine, "rejouer", "--graine", "42", "--sans-ouvrir");
        byte[] journal = File.ReadAllBytes(Journal(racine));
        byte[] page = File.ReadAllBytes(Page(racine));
        Resultat second = Lancer(racine, "rejouer", "--graine", "42", "--sans-ouvrir");
        Assert.Equal(0, second.Code);
        string[] l = second.Lignes;
        Assert.Equal(8, l.Length);
        Assert.Equal(LigneMoteur, l[0]);
        Assert.Equal(LigneScenario, l[1]);
        Assert.Equal("Match rejoué à partir de la graine 42.", l[2]);
        Assert.Equal("Identique au journal enregistré : OUI", l[3]);
        Assert.Equal(premier.Lignes[5], l[4]);
        Assert.Equal("Page écrite dans : sorties/matchs/match-42.html", l[5]);
        // Rejoué à l'identique : le journal et la page sont les mêmes, octet pour octet.
        Assert.Equal(journal, File.ReadAllBytes(Journal(racine)));
        Assert.Equal(page, File.ReadAllBytes(Page(racine)));
        Assert.False(File.Exists(Ancien(racine)));
    }

    [Fact(DisplayName = "Rejouer après match : OUI, avec l'empreinte affichée par match ; après match --sans-positions : OUI, et la commande dit sur quoi porte la comparaison")]
    public void ApresMatch()
    {
        string racine = RacineCourte();
        Resultat match = Lancer(racine, "match", "--graine", "42");
        Resultat r = Lancer(racine, "rejouer", "--graine", "42", "--sans-ouvrir");
        Assert.Equal("Identique au journal enregistré : OUI", r.Lignes[3]);
        Assert.Equal(match.Lignes[5], r.Lignes[4]);

        Lancer(racine, "match", "--graine", "42", "--sans-positions");
        Resultat sans = Lancer(racine, "rejouer", "--graine", "42", "--sans-ouvrir");
        Assert.Equal("Identique au journal enregistré : OUI", sans.Lignes[3]);
        Assert.Contains("n'avait pas les positions", sans.Lignes[4]);
        Assert.Equal(match.Lignes[5], sans.Lignes[5]);
        // Le journal réécrit par rejouer a les positions : la page en a besoin.
        Assert.Contains("{\"type\":\"trame\",\"pas\":0,", File.ReadAllText(Journal(racine)));
    }

    [Fact(DisplayName = "Rejouer, troisième cas : journal enregistré avec d'autres réglages, « ce n'est pas le même match », jamais NON")]
    public void AutresReglages()
    {
        string racine = RacineCourte();
        Lancer(racine, "match", "--graine", "42");
        Depot.EcrireReglage(racine, "ballon.vitesse", "17,");
        Resultat r = Lancer(racine, "rejouer", "--graine", "42", "--sans-ouvrir");
        Assert.Equal(0, r.Code);
        string[] l = r.Lignes;
        Assert.Equal("Match rejoué à partir de la graine 42.", l[2]);
        Assert.Equal("Le journal enregistré pour cette graine vient d'un autre moteur ou d'autres réglages : ce n'est pas le même match, rien à comparer.", l[3]);
        Assert.StartsWith("Ce qui diffère : les réglages du moteur (empreinte enregistrée : ", l[4]);
        Assert.Equal("Le match vient d'être joué. Journal écrit dans : sorties/matchs/match-42.journal.jsonl (il remplace l'ancien)", l[5]);
        Assert.Matches(LigneEmpreinte, l[6]);
        Assert.DoesNotContain("NON", r.Sortie);
        Assert.DoesNotContain("OUI", r.Sortie);
        // La fois suivante, avec les mêmes réglages : c'est de nouveau le même match.
        Assert.Equal("Identique au journal enregistré : OUI", Lancer(racine, "rejouer", "--graine", "42", "--sans-ouvrir").Lignes[3]);
    }

    [Fact(DisplayName = "Rejouer, troisième cas : journal enregistré par un autre moteur, « ce n'est pas le même match », et le moteur est nommé")]
    public void AutreMoteur()
    {
        string racine = RacineCourte();
        Lancer(racine, "match", "--graine", "42");
        string texte = File.ReadAllText(Journal(racine));
        File.WriteAllText(Journal(racine), texte.Replace("\"moteur\":{\"nom\":\"factice\",\"version\":1}", "\"moteur\":{\"nom\":\"ancien\",\"version\":7}"));
        Resultat r = Lancer(racine, "rejouer", "--graine", "42", "--sans-ouvrir");
        Assert.Equal(0, r.Code);
        Assert.Contains("ce n'est pas le même match", r.Lignes[3]);
        Assert.Equal("Ce qui diffère : le moteur (enregistré : ancien, version 7 ; aujourd'hui : factice, version 1).", r.Lignes[4]);
        Assert.DoesNotContain("NON", r.Sortie);
    }

    [Fact(DisplayName = "Rejouer : même match mais journal enregistré différent, « Identique : NON », code d'erreur, et l'ancien journal est gardé")]
    public void Different()
    {
        string racine = RacineCourte();
        Lancer(racine, "match", "--graine", "42");
        string[] lignes = File.ReadAllLines(Journal(racine));
        int i = Array.FindIndex(lignes, x => x.StartsWith("{\"type\":\"evenement\"", StringComparison.Ordinal));
        Assert.True(i > 0, "Le match court n'a produit aucun événement : le test est à revoir.");
        lignes[i] = lignes[i].Replace("\"genre\":\"", "\"genre\":\"autre_");
        File.WriteAllText(Journal(racine), string.Join("\n", lignes) + "\n");
        string abime = File.ReadAllText(Journal(racine));

        Resultat r = Lancer(racine, "rejouer", "--graine", "42", "--sans-ouvrir");
        Assert.Equal(Application.CodeErreur, r.Code);
        string[] l = r.Lignes;
        Assert.Equal("Identique au journal enregistré : NON", l[3]);
        Assert.StartsWith("Empreinte écrite à la fin du journal enregistré : ", l[4]);
        Assert.StartsWith("Empreinte du match rejoué : ", l[5]);
        Assert.Contains("copie ces lignes et donne-les au CEO", l[6]);
        Assert.Equal("L'ancien journal est gardé dans : sorties/matchs/match-42.journal.ancien.jsonl", l[7]);
        Assert.Equal(abime, File.ReadAllText(Ancien(racine)));
        Assert.True(File.Exists(Page(racine)));
        Assert.DoesNotContain("autre_", File.ReadAllText(Journal(racine)));
    }

    [Fact(DisplayName = "Rejouer : une trame changée dans le journal enregistré suffit à donner NON")]
    public void Different_UneTrame()
    {
        string racine = RacineCourte();
        Lancer(racine, "match", "--graine", "42");
        string[] lignes = File.ReadAllLines(Journal(racine));
        Assert.StartsWith("{\"type\":\"trame\",\"pas\":5,", lignes[6]);
        lignes[6] = lignes[6].Replace("\"hauteur\":", "\"hauteur\":1");
        File.WriteAllText(Journal(racine), string.Join("\n", lignes) + "\n");
        Resultat r = Lancer(racine, "rejouer", "--graine", "42", "--sans-ouvrir");
        Assert.Equal(Application.CodeErreur, r.Code);
        Assert.Equal("Identique au journal enregistré : NON", r.Lignes[3]);
    }

    [Theory(DisplayName = "Rejouer : un journal enregistré inutilisable (pas un journal, coupé, ou d'un format plus récent) : « rien à comparer », pas NON")]
    [InlineData("texte")]
    [InlineData("coupe")]
    [InlineData("version")]
    public void AncienInutilisable(string cas)
    {
        string racine = RacineCourte();
        Lancer(racine, "match", "--graine", "42");
        string[] lignes = File.ReadAllLines(Journal(racine));
        switch (cas)
        {
            case "texte": File.WriteAllText(Journal(racine), "ceci n'est pas un journal\n"); break;
            case "coupe": File.WriteAllText(Journal(racine), string.Join("\n", lignes.Take(lignes.Length / 2)) + "\n"); break;
            default: File.WriteAllText(Journal(racine), string.Join("\n", lignes).Replace("\"version_format\":1,", "\"version_format\":2,") + "\n"); break;
        }
        Resultat r = Lancer(racine, "rejouer", "--graine", "42", "--sans-ouvrir");
        Assert.Equal(0, r.Code);
        Assert.Equal("Un journal est enregistré pour cette graine, mais il est inutilisable : rien à comparer.", r.Lignes[3]);
        Assert.StartsWith("Raison : ", r.Lignes[4]);
        Assert.DoesNotContain("NON", r.Sortie);
        Assert.DoesNotContain("OUI", r.Sortie);
        Assert.Equal("Identique au journal enregistré : OUI", Lancer(racine, "rejouer", "--graine", "42", "--sans-ouvrir").Lignes[3]);
    }

    [Fact(DisplayName = "Rejouer : quand le navigateur s'ouvre, la commande reçoit le chemin de la page et dit « Ouverture dans le navigateur… »")]
    public void Ouverture_Reussie()
    {
        string racine = RacineCourte();
        var recus = new List<string>();
        Resultat r = Rejouer(racine, chemin => { recus.Add(chemin); return true; });
        Assert.Equal(0, r.Code);
        Assert.Equal(new[] { Page(racine) }, recus);
        Assert.Equal("Ouverture dans le navigateur…", r.Lignes[^1]);
        Assert.Equal("Page écrite dans : sorties/matchs/match-42.html", r.Lignes[^2]);
    }

    [Fact(DisplayName = "Rejouer : quand rien ne peut s'ouvrir, la commande ne plante pas, donne le chemin de la page et dit de l'ouvrir à la main")]
    public void Ouverture_Impossible()
    {
        string racine = RacineCourte();
        Resultat r = Rejouer(racine, _ => false);
        Assert.Equal(0, r.Code);
        Assert.Equal("", r.Erreurs);
        Assert.Equal("Le navigateur n'a pas pu être ouvert depuis ici. Ouvre la page à la main : double-clique sur ce fichier :", r.Lignes[^2]);
        Assert.Equal(Page(racine), r.Lignes[^1]);
        Assert.True(File.Exists(Page(racine)));
    }

    [Fact(DisplayName = "Rejouer : avec --sans-ouvrir, rien n'est ouvert")]
    public void SansOuvrir()
    {
        string racine = RacineCourte();
        int appels = 0;
        Resultat r = Rejouer(racine, _ => { appels++; return true; }, "--sans-ouvrir");
        Assert.Equal(0, r.Code);
        Assert.Equal(0, appels);
        Assert.DoesNotContain("Ouverture dans le navigateur", r.Sortie);
    }

    [Fact(DisplayName = "Rejouer : « open » sur macOS, « xdg-open » sur Linux s'il existe, sinon rien")]
    public void ProgrammeDOuverture()
    {
        Assert.Equal("open", OuvertureDuNavigateur.ProgrammeDOuverture(macOs: true, linux: false, _ => true));
        Assert.Equal("xdg-open", OuvertureDuNavigateur.ProgrammeDOuverture(macOs: false, linux: true, nom => nom == "xdg-open"));
        Assert.Null(OuvertureDuNavigateur.ProgrammeDOuverture(macOs: false, linux: true, _ => false));
        Assert.Null(OuvertureDuNavigateur.ProgrammeDOuverture(macOs: false, linux: false, _ => true));
    }

    [Fact(DisplayName = "Rejouer : les erreurs de graine, d'option et de moteur sont celles des autres commandes, avec l'exemple de rejouer")]
    public void Erreurs()
    {
        Resultat abc = Lancer(Depot.Racine, "rejouer", "--graine", "abc");
        Assert.Equal(Application.CodeErreur, abc.Code);
        Assert.StartsWith("ERREUR : La graine « abc » n'est pas un nombre entier.", abc.Erreurs);
        Assert.Contains("Exemple : ./simu rejouer --graine 42", abc.Erreurs);
        Assert.Equal("", abc.Sortie);

        Resultat sans = Lancer(Depot.Racine, "rejouer");
        Assert.StartsWith("ERREUR : Il manque la graine.", sans.Erreurs);

        Resultat option = Lancer(Depot.Racine, "rejouer", "--graine", "42", "--vitesse", "3");
        Assert.Contains("Options possibles pour la commande rejouer : --graine <valeur>, --moteur <valeur>, --scenario <valeur>, --sans-ouvrir, --avec-fermeture-des-lignes, --avec-sortir-ou-tenir, --avec-pressing-sur-la-passe, --avec-tir-et-gardien, --avec-valeur-du-jeu, --avec-defense-collective, --avec-corrections-du-diagnostic, --avec-sortie-gardee, --avec-valeur-de-la-possession, --avec-contacts-et-duels, --avec-jeu-ouvert, --avec-lot-12, --avec-lot-13, --avec-lot-14, --avec-lot-14b, --avec-lot-15.", option.Erreurs);

        Resultat moteur = Lancer(Depot.Racine, "rejouer", "--graine", "42", "--moteur", "zones");
        Assert.Contains("n'est pas encore construit", moteur.Erreurs);
    }

    [Fact(DisplayName = "Rejouer : l'aide ne dit plus « pas encore construite » pour rejouer, et présente --sans-ouvrir")]
    public void Aide()
    {
        Resultat r = Lancer(Depot.Racine, "aide");
        string ligne = r.Sortie.Split('\n').Single(l => l.Contains("./simu rejouer --graine 42"));
        Assert.DoesNotContain("PAS ENCORE", ligne);
        Assert.Contains("--sans-ouvrir", r.Sortie);
    }

    private static string RacineAgentsCourte()
    {
        string racine = Depot.CopieDesDonnees();
        Depot.EcrireReglage(racine, "temps.duree_du_match", "1,");
        return racine;
    }

    [Fact(DisplayName = "Rejouer, options de lot : après match avec --avec-fermeture-des-lignes (puis avec les deux, puis avec les trois, --avec-pressing-sur-la-passe compris), rejouer avec les mêmes options dit OUI et la même empreinte ; sans l'option, NON, avec la piste des options ; les lots sont rendus éteints après")]
    public void OptionsDeLot()
    {
        foreach (string[] options in new[] { new[] { "--avec-fermeture-des-lignes" }, new[] { "--avec-fermeture-des-lignes", "--avec-sortir-ou-tenir" },
            new[] { "--avec-fermeture-des-lignes", "--avec-sortir-ou-tenir", "--avec-pressing-sur-la-passe" } })
        {
            string racine = RacineAgentsCourte();
            Resultat match = Lancer(racine, new[] { "match", "--graine", "42" }.Concat(options).ToArray());
            Assert.Equal(0, match.Code);
            string empreinte = match.Lignes.Single(l => l.StartsWith("Empreinte : "));

            Resultat meme = Lancer(racine, new[] { "rejouer", "--graine", "42", "--sans-ouvrir" }.Concat(options).ToArray());
            Assert.Equal(0, meme.Code);
            Assert.Contains("Identique au journal enregistré : OUI", meme.Lignes);
            Assert.Contains(empreinte, meme.Lignes);
            Assert.Contains(meme.Lignes, l => l.Contains("allumée par l'option --avec-fermeture-des-lignes"));

            Resultat sans = Lancer(racine, "rejouer", "--graine", "42", "--sans-ouvrir");
            Assert.Equal(Application.CodeErreur, sans.Code);
            Assert.Contains("Identique au journal enregistré : NON", sans.Lignes);
            Assert.Contains(sans.Lignes, l => l.StartsWith("Piste la plus courante : ") && l.Contains("--avec-fermeture-des-lignes"));
            Assert.DoesNotContain(empreinte, sans.Lignes);

            // Le moteur est rendu éteint : un match sans option, puis rejouer sans option, redonnent OUI.
            Lancer(racine, "match", "--graine", "42");
            Assert.Contains("Identique au journal enregistré : OUI", Lancer(racine, "rejouer", "--graine", "42", "--sans-ouvrir").Lignes);
        }
    }

    [Fact(DisplayName = "Rejouer, options de lot : sur le moteur factice, l'option est refusée en français, avec un Exemple qui marche")]
    public void OptionsDeLotSurLeFactice()
    {
        string racine = RacineCourte();
        Resultat r = Lancer(racine, "rejouer", "--graine", "42", "--moteur", "factice", "--scenario", "essai", "--avec-sortir-ou-tenir");
        Assert.Equal(Application.CodeErreur, r.Code);
        Assert.Contains("ne vaut que pour le moteur à agents", r.Erreurs);
        Assert.Contains("Exemple : ./simu rejouer --graine 42 --avec-sortir-ou-tenir", r.Erreurs);
    }
}
