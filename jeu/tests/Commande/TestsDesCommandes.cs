using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Jeu.Commande;
using Jeu.Commande.Commandes;
using Xunit;

namespace Jeu.Tests.LigneDeCommande;

public class TestsDesCommandes
{
    private sealed record Resultat(int Code, string Sortie, string Erreurs);

    private static Resultat Lancer(string racine, params string[] args)
    {
        var sortie = new StringWriter { NewLine = "\n" };
        var erreurs = new StringWriter { NewLine = "\n" };
        int code = Application.Lancer(args, sortie, erreurs, racine);
        return new Resultat(code, sortie.ToString(), erreurs.ToString());
    }

    /// <summary>Une copie des données où le match ne dure qu'une minute : les tests jouent des matchs courts.</summary>
    private static string RacineCourte()
    {
        string racine = Depot.CopieDesDonneesFactice();
        Depot.EcrireReglage(racine, "temps.duree_du_match", "1,");
        Depot.EcrireReglage(racine, "temps.pas_par_seconde", "10,");
        return racine;
    }

    private static void EstUneErreurPrevue(Resultat r, params string[] morceaux)
    {
        Assert.Equal(Application.CodeErreur, r.Code);
        Assert.StartsWith("ERREUR : ", r.Erreurs);
        foreach (string m in morceaux) Assert.Contains(m, r.Erreurs);
        // Jamais de trace technique brute dans une erreur prévue.
        Assert.DoesNotContain("Exception", r.Erreurs);
        Assert.DoesNotContain("   at ", r.Erreurs);
        Assert.Equal("", r.Sortie);
    }

    [Fact(DisplayName = "Commande match : l'affichage suit la maquette du plan et nomme le MOTEUR FACTICE")]
    public void Match_Affichage()
    {
        string racine = RacineCourte();
        Resultat r = Lancer(racine, "match", "--graine", "42");
        Assert.Equal(0, r.Code);
        Assert.Equal("", r.Erreurs);
        string[] lignes = r.Sortie.TrimEnd('\n').Split('\n');
        // Sept lignes de la maquette, puis une ligne vide et les deux lignes de la défense des tirs (P12) : le moteur factice ne tire jamais.
        Assert.Equal(10, lignes.Length);
        Assert.Equal("", lignes[7]);
        Assert.Equal("Défense des tirs, sur 1 match (0 tirs) : des signaux à lire, pas des seuils.", lignes[8]);
        Assert.Equal("  Aucun tir : rien à mesurer.", lignes[9]);
        Assert.Equal("Moteur    : factice, version 1      (par défaut ; MOTEUR FACTICE : ce n'est pas encore du football)", lignes[0]);
        Assert.Equal("Scénario  : essai                   (par défaut)", lignes[1]);
        Assert.Equal("Graine    : 42", lignes[2]);
        Assert.Equal("Équipes   : Équipe A (ronds) contre Équipe B (carrés)", lignes[3]);
        Assert.Matches(new Regex(@"^Match joué : 600 pas simulés, \d+ événements\.$"), lignes[4]);
        Assert.Matches(new Regex(@"^Empreinte : [0-9a-f]{4}\.[0-9a-f]{4}\.[0-9a-f]{4}$"), lignes[5]);
        Assert.Equal("Journal écrit dans : sorties/matchs/match-42.journal.jsonl", lignes[6]);

        string journal = Path.Combine(racine, "sorties", "matchs", "match-42.journal.jsonl");
        Assert.True(File.Exists(journal));
        string[] contenu = File.ReadAllLines(journal);
        Assert.StartsWith("{\"type\":\"entete\",\"format\":\"journal-de-match\",\"version_format\":1,\"moteur\":{\"nom\":\"factice\",\"version\":1},\"graine\":42,", contenu[0]);
        Assert.StartsWith("{\"type\":\"trame\",\"pas\":0,", contenu[1]);
        Assert.StartsWith("{\"type\":\"fin\",\"pas\":600,\"trames\":601,", contenu[^1]);
        Assert.EndsWith("\"empreinte\":\"" + lignes[5].Substring("Empreinte : ".Length) + "\"}", contenu[^1]);
    }

    [Fact(DisplayName = "Commande match : deux fois la même graine, même affichage ; autre graine, autre empreinte ; sans positions, même empreinte")]
    public void Match_Rejeu()
    {
        string racine = RacineCourte();
        Resultat a = Lancer(racine, "match", "--graine", "42");
        Resultat b = Lancer(racine, "match", "--graine", "42");
        Resultat c = Lancer(racine, "match", "--graine", "43");
        Resultat d = Lancer(racine, "match", "--graine", "42", "--sans-positions");
        string journalSansPositions = File.ReadAllText(Path.Combine(racine, "sorties", "matchs", "match-42.journal.jsonl"));
        Resultat e = Lancer(racine, "match", "--graine", "42", "--moteur", "factice", "--scenario", "essai");
        string Empreinte(Resultat r) => r.Sortie.Split('\n').Single(l => l.StartsWith("Empreinte : "));
        Assert.Equal(a.Sortie, b.Sortie);
        Assert.NotEqual(Empreinte(a), Empreinte(c));
        Assert.Equal(Empreinte(a), Empreinte(d));
        // Le défaut de cette copie est le moteur factice : le nommer redonne le même match.
        Assert.Equal(Empreinte(a), Empreinte(e));
        Assert.Contains("(demandé par --moteur ; MOTEUR FACTICE", e.Sortie);
        Assert.Contains("(demandé par --scenario)", e.Sortie);
        Assert.DoesNotContain("\"type\":\"trame\"", journalSansPositions);
        Assert.Contains("Positions non écrites dans le fichier", d.Sortie);
    }

    [Fact(DisplayName = "Commande match : une valeur changée dans le fichier de réglages change l'empreinte ; la remettre redonne la première")]
    public void Match_ReglageChange()
    {
        string racine = RacineCourte();
        string avant = Lancer(racine, "match", "--graine", "42").Sortie;
        string fichier = Path.Combine(racine, "donnees", "factice", "reglages.json");
        string dOrigine = File.ReadAllText(fichier);
        Depot.EcrireReglage(racine, "ballon.vitesse", "777.25,");
        string change = Lancer(racine, "match", "--graine", "42").Sortie;
        File.WriteAllText(fichier, dOrigine);
        string apres = Lancer(racine, "match", "--graine", "42").Sortie;
        Assert.NotEqual(avant, change);
        Assert.Equal(avant, apres);
    }

    [Fact(DisplayName = "Erreur : commande inconnue, avec la liste des commandes")]
    public void CommandeInconnue() =>
        EstUneErreurPrevue(Lancer(Depot.Racine, "macth"), "Commande inconnue : « macth »", "match, rejouer, lot, situation, banc, balayage, synthese, cas, fiche-d-arret, nettoyer, verifier, aide", "./simu aide");

    [Fact(DisplayName = "Erreur : graine absente")]
    public void GraineAbsente() =>
        EstUneErreurPrevue(Lancer(Depot.Racine, "match"), "Il manque la graine", "./simu match --graine 42");

    [Fact(DisplayName = "Erreur : option --graine sans valeur")]
    public void GraineSansValeur() =>
        EstUneErreurPrevue(Lancer(Depot.Racine, "match", "--graine"), "L'option --graine attend une valeur", "./simu match --graine 42");

    [Theory(DisplayName = "Erreur : graine qui n'est pas un nombre")]
    [InlineData("abc")]
    [InlineData("4,2")]
    [InlineData("4.2")]
    [InlineData("12a")]
    public void GraineQuiNEstPasUnNombre(string graine) =>
        EstUneErreurPrevue(Lancer(Depot.Racine, "match", "--graine", graine), $"La graine « {graine} » n'est pas un nombre entier", "en chiffres");

    [Fact(DisplayName = "Erreur : graine négative")]
    public void GraineNegative() =>
        EstUneErreurPrevue(Lancer(Depot.Racine, "match", "--graine", "-5"), "La graine « -5 » est négative", "entre 0 et 9007199254740991");

    [Theory(DisplayName = "Erreur : graine trop grande")]
    [InlineData("9007199254740992")]
    [InlineData("99999999999999999999999999")]
    public void GraineTropGrande(string graine) =>
        EstUneErreurPrevue(Lancer(Depot.Racine, "match", "--graine", graine), "est trop grande", "entre 0 et 9007199254740991");

    [Fact(DisplayName = "Erreur : option inconnue, avec la liste des options")]
    public void OptionInconnue() =>
        EstUneErreurPrevue(Lancer(Depot.Racine, "match", "--graine", "42", "--vitesse", "3"),
            "Option inconnue : « --vitesse »", "--graine <valeur>, --moteur <valeur>, --scenario <valeur>, --lots <valeur>, --sans-positions");

    [Fact(DisplayName = "Erreur : moteur inconnu, avec la liste des moteurs")]
    public void MoteurInconnu() =>
        EstUneErreurPrevue(Lancer(Depot.Racine, "match", "--graine", "42", "--moteur", "turbo"),
            "Moteur inconnu : « turbo »", "Moteurs construits : factice, agents", "Prévus, pas encore construits : zones");

    [Fact(DisplayName = "Erreur : le moteur zones est connu et répond « pas encore construit »")]
    public void MoteurPasEncoreConstruit() =>
        EstUneErreurPrevue(Lancer(Depot.Racine, "match", "--graine", "42", "--moteur", "zones"),
            "Le moteur « zones » (demandé par --moteur) n'est pas encore construit", "Moteurs construits : factice, agents");

    [Fact(DisplayName = "Erreur (1.4c2) : le scénario d'essai du moteur factice n'est pas un scénario du moteur agents ; le message nomme « base »")]
    public void MoteurAgentsScenarioDuFactice() =>
        EstUneErreurPrevue(Lancer(Depot.Racine, "match", "--graine", "42", "--moteur", "agents", "--scenario", "essai"),
            "Scénario inconnu : « essai »", "Scénarios possibles pour le moteur agents : base,", "Exemple : ./simu match --graine 42 --moteur agents --scenario base");

    [Fact(DisplayName = "Erreur (1.4c2) : le moteur factice nommé sans son scénario : le scénario par défaut « base » n'est pas le sien, le message dit d'écrire --scenario essai")]
    public void MoteurFacticeSansScenario() =>
        EstUneErreurPrevue(Lancer(Depot.Racine, "match", "--graine", "42", "--moteur", "factice"),
            "Scénario inconnu : « base » (écrit dans donnees/par-defaut.json)", "Scénarios possibles pour le moteur factice : essai.", "Exemple : ./simu match --graine 42 --moteur factice --scenario essai");

    [Fact(DisplayName = "Commande match (1.4c2, demande 9) : sans option, le dépôt joue le moteur agents et le scénario base, un match complet de deux périodes, sans anomalie technique ; le moteur factice nommé redonne 2bc9.97be.63b1")]
    public void Match_ParDefautAgents()
    {
        string racine = Depot.CopieDesDonnees();
        Resultat r = Lancer(racine, "match", "--graine", "42");
        Assert.Equal(0, r.Code);
        string[] lignes = r.Sortie.TrimEnd('\n').Split('\n');
        Assert.Equal("Moteur    : agents, version 2       (par défaut)", lignes[0]);
        Assert.Equal("Scénario  : base                    (par défaut)", lignes[1]);
        string[] journal = File.ReadAllLines(Path.Combine(racine, "sorties", "matchs", "match-42.journal.jsonl"));
        Assert.Equal(2, journal.Count(l => l.Contains("\"genre\":\"debut_de_periode\"")));
        Assert.Equal(2, journal.Count(l => l.Contains("\"genre\":\"fin_de_periode\"")));
        Assert.DoesNotContain(journal, l => l.Contains("\"genre\":\"anomalie_technique\""));

        Resultat factice = Lancer(racine, "match", "--graine", "42", "--moteur", "factice", "--scenario", "essai");
        Assert.Contains("Empreinte : 2bc9.97be.63b1", factice.Sortie);
        Assert.Contains("MOTEUR FACTICE", factice.Sortie);
    }

    [Fact(DisplayName = "Erreur : scénario inconnu, avec la liste des scénarios")]
    public void ScenarioInconnu() =>
        EstUneErreurPrevue(Lancer(Depot.Racine, "match", "--graine", "42", "--scenario", "finale"),
            "Scénario inconnu : « finale »", "Scénarios possibles pour le moteur agents : base");

    [Theory(DisplayName = "Erreur (reprise R3) : scénario inconnu, l'exemple affiché est celui de la commande tapée, pas d'une autre")]
    [InlineData("./simu match --graine 42 --scenario base", "match", "--graine", "42")]
    [InlineData("./simu rejouer --graine 42 --scenario base", "rejouer", "--graine", "42")]
    [InlineData("./simu lot --matchs 1000 --scenario base", "lot", "--matchs", "10")]
    public void ScenarioInconnuExempleDeLaCommande(string exempleAttendu, params string[] commande)
    {
        Resultat r = Lancer(Depot.Racine, commande.Concat(new[] { "--scenario", "finale" }).ToArray());
        EstUneErreurPrevue(r, "Scénario inconnu : « finale »", "Exemple : " + exempleAttendu);
        // Une seule ligne d'exemple, et aucune autre commande citée.
        string ligne = Assert.Single(r.Erreurs.Split('\n'), l => l.StartsWith("Exemple : "));
        Assert.Equal("Exemple : " + exempleAttendu, ligne);
    }

    [Fact(DisplayName = "Erreur : moteur inconnu écrit dans le fichier par défaut, le message nomme le fichier")]
    public void MoteurInconnuDansLeFichierParDefaut()
    {
        string racine = Depot.CopieDesDonneesFactice();
        Depot.Remplacer(racine, "donnees/par-defaut.json", "\"factice\"", "\"factise\"");
        EstUneErreurPrevue(Lancer(racine, "match", "--graine", "42"), "Moteur inconnu : « factise » (écrit dans donnees/par-defaut.json)");
    }

    [Fact(DisplayName = "Erreur : fichier de réglages absent")]
    public void FichierDeReglagesAbsent()
    {
        string racine = Depot.CopieDesDonneesFactice();
        File.Delete(Path.Combine(racine, "donnees", "factice", "reglages.json"));
        EstUneErreurPrevue(Lancer(racine, "match", "--graine", "42"), "Fichier introuvable : donnees/factice/reglages.json", "remets-le en place");
    }

    [Fact(DisplayName = "Erreur : fichier de réglages mal formé, avec la ligne")]
    public void FichierDeReglagesMalForme()
    {
        string racine = Depot.CopieDesDonneesFactice();
        Depot.EcrireReglage(racine, "ballon.vitesse", "12");
        EstUneErreurPrevue(Lancer(racine, "match", "--graine", "42"), "Fichier mal formé : donnees/factice/reglages.json, ligne 22", "Corrige cette ligne");
    }

    [Fact(DisplayName = "Erreur : clé inconnue dans le fichier de réglages")]
    public void CleInconnueDansLesReglages()
    {
        string racine = Depot.CopieDesDonneesFactice();
        Depot.Remplacer(racine, "donnees/factice/reglages.json", "\"unite\": \"minutes\",", "\"unite\": \"minutes\", \"note\": 3,");
        EstUneErreurPrevue(Lancer(racine, "match", "--graine", "42"),
            "Clé inconnue dans donnees/factice/reglages.json : « valeurs → temps.duree_du_match → note »", "Clés attendues à cet endroit");
    }

    [Fact(DisplayName = "Erreur : valeur de réglage absurde, le moteur la refuse avec un message en français")]
    public void ReglageAbsurde()
    {
        string racine = Depot.CopieDesDonneesFactice();
        Depot.EcrireReglage(racine, "temps.duree_du_match", "-90,");
        EstUneErreurPrevue(Lancer(racine, "match", "--graine", "42"), "Réglage « temps.duree_du_match » du moteur factice");
    }

    [Fact(DisplayName = "Erreur imprévue : le message commence par « copie ce message et donne-le au CEO », puis le détail")]
    public void ErreurImprevue()
    {
        string racine = RacineCourte();
        // Un fichier à la place du dossier des sorties : le programme ne peut pas y écrire, et rien ne l'a prévu.
        File.WriteAllText(Path.Combine(racine, "sorties"), "obstacle");
        Resultat r = Lancer(racine, "match", "--graine", "42");
        Assert.Equal(Application.CodeErreurImprevue, r.Code);
        string[] lignes = r.Erreurs.Split('\n');
        Assert.Equal("ERREUR IMPRÉVUE : copie ce message et donne-le au CEO.", lignes[0]);
        Assert.Equal("Commande tapée : simu match --graine 42", lignes[1]);
        Assert.Contains("Détail technique :", r.Erreurs);
    }

    [Fact(DisplayName = "Commande aide : la liste des commandes, en français, avec rejouer et lot et le MOTEUR FACTICE")]
    public void Aide()
    {
        Resultat r = Lancer(Depot.Racine, "aide");
        Assert.Equal(0, r.Code);
        foreach (string attendu in new[] { "./simu match --graine 42", "./simu rejouer --graine 42", "./simu lot --matchs 1000", "./simu verifier", "./simu aide", "MOTEUR FACTICE", "--matchs <nombre>", "--premiere-graine <numéro>" })
            Assert.Contains(attendu, r.Sortie);
        // Les cinq commandes sont construites : plus aucune ne doit s'annoncer comme absente.
        Assert.DoesNotContain("PAS ENCORE CONSTRUITE", r.Sortie);
        Assert.Equal(r.Sortie, Lancer(Depot.Racine).Sortie);
    }

    [Fact(DisplayName = "Chaque commande est rangée dans son propre fichier")]
    public void UnFichierParCommande()
    {
        foreach (ICommande c in Application.Commandes)
        {
            string nom = "Commande" + string.Concat(c.Nom.Split('-').Select(m => char.ToUpperInvariant(m[0]) + m.Substring(1))) + ".cs";
            Assert.True(File.Exists(Depot.Chemin("src", "Commande", "Commandes", nom)), $"Fichier attendu : src/Commande/Commandes/{nom}");
        }
    }

    private const string Trx =
        "<TestRun xmlns=\"http://microsoft.com/schemas/VisualStudio/TeamTest/2010\"><Results>" +
        "<UnitTestResult testName=\"Test un\" outcome=\"Passed\" />" +
        "<UnitTestResult testName=\"Test deux\" outcome=\"OUTCOME\"><Output><ErrorInfo><Message>Voici pourquoi.</Message></ErrorInfo></Output></UnitTestResult>" +
        "</Results></TestRun>";

    [Fact(DisplayName = "Commande verifier : le résumé compte les réussites et finit par une ligne sans ambiguïté")]
    public void Verifier_ResumeToutPasse()
    {
        var sortie = new StringWriter { NewLine = "\n" };
        int code = CommandeVerifier.Resumer(XDocument.Parse(Trx.Replace("OUTCOME", "Passed")), sortie);
        Assert.Equal(0, code);
        Assert.Contains("Tests réussis  : 2\n", sortie.ToString());
        Assert.Contains("Tests en échec : 0\n", sortie.ToString());
        Assert.EndsWith("RÉSULTAT : TOUS LES TESTS PASSENT (2 sur 2).\n", sortie.ToString());
    }

    [Fact(DisplayName = "Commande verifier : le résumé nomme les tests en échec et rend un code d'erreur")]
    public void Verifier_ResumeEchec()
    {
        var sortie = new StringWriter { NewLine = "\n" };
        int code = CommandeVerifier.Resumer(XDocument.Parse(Trx.Replace("OUTCOME", "Failed")), sortie);
        Assert.Equal(Application.CodeErreur, code);
        Assert.Contains("Tests réussis  : 1\n", sortie.ToString());
        Assert.Contains("Tests en échec : 1\n", sortie.ToString());
        Assert.Contains("  ÉCHEC : Test deux\n      Voici pourquoi.\n", sortie.ToString());
        Assert.EndsWith("RÉSULTAT : ÉCHEC. 1 test(s) sur 2 ne passent pas. Copie ce message et donne-le au CEO.\n", sortie.ToString());
    }

    [Fact(DisplayName = "Commande verifier : aucun test trouvé est un échec, jamais une réussite")]
    public void Verifier_AucunTest()
    {
        var sortie = new StringWriter { NewLine = "\n" };
        int code = CommandeVerifier.Resumer(XDocument.Parse("<TestRun><Results /></TestRun>"), sortie);
        Assert.Equal(Application.CodeErreur, code);
        Assert.Contains("RÉSULTAT : ÉCHEC. Aucun test n'a été trouvé.", sortie.ToString());
    }

    [Fact(DisplayName = "Erreur : .NET absent, le lanceur le dit en français et renvoie au guide d'installation")]
    public void DotNetAbsent()
    {
        if (OperatingSystem.IsWindows()) return; // Le lanceur sh n'existe pas sous Windows ; simu.cmd n'est pas essayé.
        var demarrage = new ProcessStartInfo("/bin/sh")
        {
            WorkingDirectory = Depot.Racine,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
        };
        demarrage.ArgumentList.Add("./simu");
        demarrage.ArgumentList.Add("aide");
        demarrage.Environment.Clear();
        demarrage.Environment["PATH"] = "/var/empty";
        using Process processus = Process.Start(demarrage)!;
        string sortie = processus.StandardOutput.ReadToEnd();
        string erreurs = processus.StandardError.ReadToEnd();
        processus.WaitForExit();
        Assert.Equal(1, processus.ExitCode);
        Assert.Equal("", sortie);
        Assert.StartsWith("ERREUR : .NET n'est pas installé sur cet ordinateur", erreurs);
        Assert.Contains("operations/guides/01-installer-le-necessaire.md", erreurs);
    }

    [Fact(DisplayName = "Commande (1.0c) : un nom réservé du journal s'affiche comme une erreur en français, sans trace, code 1")]
    public void NomReserveSansTrace()
    {
        var erreurs = new StringWriter { NewLine = "\n" };
        var moteur = new Jeu.Match.Factice.MoteurFactice();
        // Le cas d'un moteur qui ajouterait à l'en-tête un champ au nom réservé : la commande passe par le même filet.
        int code = Application.Proteger(new[] { "match", "--graine", "42" }, erreurs, () =>
        {
            var entete = Jeu.Match.Contrat.Entete.PourUnMatch(moteur, MatchCourt.Entree(), 10, "continues", Array.Empty<string>(),
                champsAjoutes: new[] { new Jeu.Noyau.Champ("graine", Jeu.Noyau.Valeur.De(1)) });
            Jeu.Match.Contrat.EcritureDuJournal.Ecrire(entete);
            return Application.CodeReussite;
        });
        string texte = erreurs.ToString();
        Assert.Equal(Application.CodeErreur, code);
        Assert.StartsWith("ERREUR : Journal refusé : Le champ « graine » est réservé par le contrat dans l'en-tête", texte);
        Assert.Contains("Copie ce message et donne-le au CEO.", texte);
        Assert.DoesNotContain("Exception", texte);
        Assert.DoesNotContain("   at ", texte);
        Assert.DoesNotContain("IMPRÉVUE", texte);
    }
}
