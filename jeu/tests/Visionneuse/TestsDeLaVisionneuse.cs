using System.Text.RegularExpressions;
using Jeu.Match.Contrat;
using Jeu.Visionneuse;
using Xunit;

namespace Jeu.Tests.PageDuMatch;

/// <summary>
/// La page est fabriquée à partir d'un petit journal écrit ici à la main : terrain réduit, trois
/// joueurs contre deux, des champs et une sorte de ligne que personne ne connaît, des événements
/// écrits hors de l'ordre des pas. Ce que le script de la page fait dans un navigateur (tri, dessin,
/// lecture) ne se contrôle pas ici : ces tests contrôlent ce que la page contient.
/// </summary>
public class TestsDeLaVisionneuse
{
    private const string BandeauDEssai = "MOTEUR FACTICE";

    private static string Entete(string moteur = "factice", int version = 1, string nomA = "Équipe A", string terrain = "\"longueur\":30.00,\"largeur\":20.00") =>
        "{\"type\":\"entete\",\"format\":\"journal-de-match\",\"version_format\":" + version + ",\"moteur\":{\"nom\":\"" + moteur + "\",\"version\":3}," +
        "\"graine\":7,\"pas_par_seconde\":10,\"terrain\":{" + terrain + "}," +
        "\"equipes\":{\"A\":{\"nom\":\"" + nomA + "\",\"joueurs\":[{\"numero\":4},{\"numero\":7,\"role_inconnu\":\"x\"},{\"numero\":9}],\"meneur_ligne\":4}," +
        "\"B\":{\"nom\":\"Équipe B\",\"joueurs\":[{\"numero\":1},{\"numero\":2}]}}," +
        "\"fournit\":\"continues\",\"reglages_tactiques_non_lus\":[],\"empreintes\":{\"reglages\":\"aaaa.aaaa.aaaa\",\"equipes\":\"bbbb.bbbb.bbbb\",\"tactiques\":\"cccc.cccc.cccc\",\"conditions\":\"dddd.dddd.dddd\"}," +
        "\"champ_que_personne_ne_connait\":{\"valeur\":12.50,\"liste\":[1,2]}}";

    private static readonly string[] LignesDuMatch =
    {
        "{\"type\":\"trame\",\"pas\":0,\"ballon\":{\"position\":[1.50,-2.25],\"hauteur\":0.40,\"etat\":\"libre\"},\"joueurs\":{\"A\":[{\"numero\":4,\"position\":[-10.00,0.00],\"motif\":\"m\"},{\"numero\":7,\"position\":[-5.00,3.21]},{\"numero\":9,\"position\":[-1.00,-9.99]}],\"B\":[{\"numero\":1,\"position\":[14.99,0.01]},{\"numero\":2,\"position\":[5.00,5.00]}]}}",
        "{\"type\":\"sorte_de_ligne_inconnue\",\"pas\":0,\"quelque_chose\":true}",
        // Un événement à issue différée : écrit après un événement plus tardif, comme le fait un vrai moteur.
        "{\"type\":\"evenement\",\"pas\":2,\"genre\":\"essai_tardif\",\"joueur\":null,\"equipe\":null,\"position\":[0.00,0.00],\"issue\":\"vu\"}",
        // L'ordre des joueurs de l'équipe A est changé exprès dans cette trame : la page range par numéro.
        "{\"type\":\"trame\",\"pas\":1,\"ballon\":{\"position\":[2.00,-2.00],\"hauteur\":0.00},\"joueurs\":{\"A\":[{\"numero\":9,\"position\":[-1.10,-9.00]},{\"numero\":4,\"position\":[-9.50,0.20]},{\"numero\":7,\"position\":[-5.10,3.00]}],\"B\":[{\"numero\":1,\"position\":[14.00,0.00]},{\"numero\":2,\"position\":[5.50,5.50]}]}}",
        "{\"type\":\"evenement\",\"pas\":0,\"genre\":\"essai_differe\",\"joueur\":7,\"equipe\":\"A\",\"position\":[-5.00,3.21],\"issue\":\"<fini>\",\"pas_fin\":2,\"champ_inconnu\":{\"a\":1}}",
        "{\"type\":\"trame\",\"pas\":2,\"ballon\":{\"position\":[2.50,-1.75],\"hauteur\":1.20},\"joueurs\":{\"A\":[{\"numero\":4,\"position\":[-9.00,0.40]},{\"numero\":7,\"position\":[-5.20,2.80]},{\"numero\":9,\"position\":[-1.20,-8.00]}],\"B\":[{\"numero\":1,\"position\":[13.00,-0.01]},{\"numero\":2,\"position\":[6.00,6.00]}]}}",
        "{\"type\":\"fin\",\"pas\":2,\"trames\":3,\"evenements\":2,\"empreinte\":\"1234.5678.9abc\"}",
    };

    private sealed record Essai(string Journal, string CheminDeLaPage, string Page, PageFabriquee Resume);

    private static Essai Fabriquer(string entete, IEnumerable<string>? lignes = null)
    {
        string dossier = Depot.CopieDesDonnees();
        string journal = Path.Combine(dossier, "petit.journal.jsonl");
        File.WriteAllText(journal, string.Join("\n", new[] { entete }.Concat(lignes ?? LignesDuMatch)) + "\n");
        string chemin = Path.Combine(dossier, "petit.html");
        PageFabriquee resume = FabriqueDePage.Fabriquer(journal, chemin);
        return new Essai(journal, chemin, File.ReadAllText(chemin), resume);
    }

    private static string Bloc(string page, string id)
    {
        System.Text.RegularExpressions.Match m = Regex.Match(page, "<script id=\"" + id + "\"[^>]*>\n(.*?)\n?</script>", RegexOptions.Singleline);
        Assert.True(m.Success, $"Bloc « {id} » introuvable dans la page.");
        return m.Groups[1].Value;
    }

    private static int Attribut(string page, string nom)
    {
        System.Text.RegularExpressions.Match m = Regex.Match(page, nom + "=\"(-?\\d+)\"");
        Assert.True(m.Success, $"Attribut « {nom} » introuvable dans la page.");
        return int.Parse(m.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture);
    }

    /// <summary>Relit les positions rangées dans la page, comme le fait le script : une trame par ligne.</summary>
    private static List<long[]> RelireLesTrames(string page)
    {
        int octets = Attribut(page, FabriqueDePage.AttributOctets);
        var trames = new List<long[]>();
        foreach (string ligne in Bloc(page, "donnees-trames").Split('\n', StringSplitOptions.RemoveEmptyEntries))
        {
            byte[] brut = Convert.FromBase64String(ligne);
            Assert.Equal(0, (brut.Length - 4) % octets);
            var valeurs = new long[1 + (brut.Length - 4) / octets];
            valeurs[0] = BitConverter.ToInt32(brut.AsSpan(0, 4));
            if (!BitConverter.IsLittleEndian) throw new InvalidOperationException("Test écrit pour une machine « petit bout d'abord ».");
            for (int k = 1; k < valeurs.Length; k++)
                valeurs[k] = octets == 2 ? BitConverter.ToInt16(brut.AsSpan(4 + (k - 1) * 2, 2)) : BitConverter.ToInt32(brut.AsSpan(4 + (k - 1) * 4, 4));
            trames.Add(valeurs);
        }
        return trames;
    }

    [Fact(DisplayName = "Visionneuse : le bandeau « MOTEUR FACTICE » est dans la page quand l'en-tête nomme le moteur factice")]
    public void Bandeau_MoteurFactice()
    {
        Essai e = Fabriquer(Entete());
        Assert.Contains("<div id=\"bandeau\" class=\"bandeau bandeau-essai\">MOTEUR FACTICE : ce n'est pas encore du football</div>", e.Page);
        Assert.Contains("<title>Match rejoué, graine 7 : Équipe A (ronds) contre Équipe B (carrés)</title>", e.Page);
    }

    [Fact(DisplayName = "Visionneuse : un journal d'un autre moteur ne montre « MOTEUR FACTICE » nulle part, et porte le nom de son moteur")]
    public void Bandeau_AutreMoteur()
    {
        Essai e = Fabriquer(Entete(moteur: "agents"));
        Assert.DoesNotContain(BandeauDEssai, e.Page, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("<div id=\"bandeau\" class=\"bandeau bandeau-moteur\">Moteur agents, version 3</div>", e.Page);
    }

    [Fact(DisplayName = "Visionneuse : le modèle de la page n'écrit le nom d'aucun moteur")]
    public void Bandeau_PasEcritEnDur()
    {
        foreach (string fichier in Directory.GetFiles(Depot.Chemin("src", "Visionneuse", "modele")))
        {
            string texte = File.ReadAllText(fichier);
            Assert.DoesNotContain("FACTICE", texte, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("agents", texte, StringComparison.OrdinalIgnoreCase);
        }
    }

    [Fact(DisplayName = "Visionneuse : le nombre de joueurs et le terrain viennent de l'en-tête (3 contre 2, terrain de 30 m sur 20 m)")]
    public void NombreDeJoueursEtTerrain()
    {
        Essai e = Fabriquer(Entete());
        Assert.Equal(3, e.Resume.JoueursA);
        Assert.Equal(2, e.Resume.JoueursB);
        Assert.Equal(3, e.Resume.Trames);
        Assert.Equal(2, e.Resume.Evenements);

        // L'en-tête rangé dans la page est celui du journal : c'est lui que le script lit pour dessiner.
        string entete = Bloc(e.Page, "donnees-entete");
        Assert.Contains("\"terrain\":{\"longueur\":30.00,\"largeur\":20.00}", entete);
        Assert.Contains("\"joueurs\":[{\"numero\":4},{\"numero\":7,\"role_inconnu\":\"x\"},{\"numero\":9}]", entete);
        Assert.Contains("\"joueurs\":[{\"numero\":1},{\"numero\":2}]", entete);

        // Chaque trame porte le pas, le ballon (3 valeurs) et 3 + 2 joueurs (2 valeurs chacun).
        List<long[]> trames = RelireLesTrames(e.Page);
        Assert.Equal(3, trames.Count);
        Assert.All(trames, t => Assert.Equal(1 + 3 + 2 * (3 + 2), t.Length));
    }

    [Fact(DisplayName = "Visionneuse : aucune dimension de terrain ni nombre de joueurs en dur dans le script")]
    public void RienEnDurDansLeScript()
    {
        string script = File.ReadAllText(Depot.Chemin("src", "Visionneuse", "modele", "visionneuse.js"));
        string code = Depot.Chemin("src", "Visionneuse", "FabriqueDePage.cs");
        foreach (string texte in new[] { script, File.ReadAllText(code) })
        {
            Assert.DoesNotMatch(new Regex(@"\b(105|68|10500|6800|11|22)\b"), texte);
        }
    }

    [Fact(DisplayName = "Visionneuse : les positions relues depuis la page sont celles du journal, au centimètre")]
    public void PositionsRelues()
    {
        Essai e = Fabriquer(Entete());
        List<long[]> trames = RelireLesTrames(e.Page);
        Assert.Equal(2, e.Resume.OctetsParValeur);

        // D'abord contre des valeurs écrites à la main : pas, ballon x, y, hauteur, puis A (4, 7, 9) et B (1, 2).
        Assert.Equal(new long[] { 0, 150, -225, 40, -1000, 0, -500, 321, -100, -999, 1499, 1, 500, 500 }, trames[0]);
        // La trame du pas 1 est écrite dans le désordre dans le journal : la page la range dans l'ordre de l'en-tête.
        Assert.Equal(new long[] { 1, 200, -200, 0, -950, 20, -510, 300, -110, -900, 1400, 0, 550, 550 }, trames[1]);

        // Puis contre ce que le lecteur du contrat lit dans le même fichier.
        Entete entete = LectureDuJournal.LireFichier(e.Journal).OfType<Entete>().Single();
        Trame[] lues = LectureDuJournal.LireFichier(e.Journal).OfType<Trame>().ToArray();
        Assert.Equal(lues.Length, trames.Count);
        for (int i = 0; i < lues.Length; i++)
        {
            var attendu = new List<long> { lues[i].Pas, lues[i].Ballon.Position.X, lues[i].Ballon.Position.Y, lues[i].Ballon.HauteurCm };
            foreach (JoueurDEntete j in entete.EquipeA.Joueurs)
            {
                JoueurDeTrame t = lues[i].JoueursA.Single(x => x.Numero == j.Numero);
                attendu.Add(t.Position.X);
                attendu.Add(t.Position.Y);
            }
            foreach (JoueurDEntete j in entete.EquipeB.Joueurs)
            {
                JoueurDeTrame t = lues[i].JoueursB.Single(x => x.Numero == j.Numero);
                attendu.Add(t.Position.X);
                attendu.Add(t.Position.Y);
            }
            Assert.Equal(attendu.ToArray(), trames[i]);
        }
    }

    [Fact(DisplayName = "Visionneuse : un terrain trop grand pour deux octets est rangé sur quatre, sans perdre un centimètre")]
    public void PositionsSurQuatreOctets()
    {
        string[] lignes = LignesDuMatch.Select(l => l.Replace("[14.99,0.01]", "[414.99,-400.01]")).ToArray();
        Essai e = Fabriquer(Entete(terrain: "\"longueur\":900.00,\"largeur\":900.00"), lignes);
        Assert.Equal(4, e.Resume.OctetsParValeur);
        List<long[]> trames = RelireLesTrames(e.Page);
        Assert.Equal(new long[] { 0, 150, -225, 40, -1000, 0, -500, 321, -100, -999, 41499, -40001, 500, 500 }, trames[0]);
    }

    [Fact(DisplayName = "Visionneuse : un joueur absent d'une trame est marqué absent, pas placé au hasard")]
    public void JoueurAbsentDUneTrame()
    {
        string[] lignes = LignesDuMatch.Select(l => l.Replace(",{\"numero\":2,\"position\":[5.50,5.50]}", "")).ToArray();
        Essai e = Fabriquer(Entete(), lignes);
        long absent = Attribut(e.Page, FabriqueDePage.AttributAbsent);
        Assert.Equal(short.MinValue, absent);
        List<long[]> trames = RelireLesTrames(e.Page);
        Assert.Equal(new long[] { 1, 200, -200, 0, -950, 20, -510, 300, -110, -900, 1400, 0, absent, absent }, trames[1]);
    }

    [Fact(DisplayName = "Visionneuse : un joueur de trame que l'en-tête ne nomme pas est refusé avec un message clair")]
    public void JoueurInconnuDeLEntete()
    {
        string[] lignes = LignesDuMatch.Select(l => l.Replace("{\"numero\":2,\"position\":[5.50,5.50]}", "{\"numero\":99,\"position\":[5.50,5.50]}")).ToArray();
        JournalIllisible erreur = Assert.Throws<JournalIllisible>(() => Fabriquer(Entete(), lignes));
        Assert.Contains("pas 1", erreur.Message);
        Assert.Contains("équipe B", erreur.Message);
    }

    [Fact(DisplayName = "Visionneuse : les événements sont dans la page tels que le journal les écrit, champs inconnus compris")]
    public void EvenementsRecopies()
    {
        Essai e = Fabriquer(Entete());
        string[] evenements = Bloc(e.Page, "donnees-evenements").Split('\n');
        Assert.Equal(2, evenements.Length);
        // Le signe « plus petit » est écrit par son code : un texte du journal ne peut pas fermer le bloc.
        Assert.Equal(LignesDuMatch[2], evenements[0]);
        Assert.Equal(LignesDuMatch[4].Replace("<", "\\u003c"), evenements[1]);
        // La ligne d'une sorte inconnue est ignorée, sans erreur.
        Assert.DoesNotContain("sorte_de_ligne_inconnue", e.Page);
    }

    [Fact(DisplayName = "Visionneuse : le script trie lui-même les trames et les événements par pas, et ne lit que les champs communs")]
    public void LeScriptTrie()
    {
        // Ce test lit le script : le tri lui-même se contrôle dans un navigateur (voir le rapport de livraison).
        string script = File.ReadAllText(Depot.Chemin("src", "Visionneuse", "modele", "visionneuse.js"));
        Assert.Contains("evenements.sort(", script);
        Assert.Contains("ordre.sort(", script);
        Assert.DoesNotContain("pas_fin", script);
    }

    [Fact(DisplayName = "Visionneuse : le panneau « En-tête » montre tous les champs de l'en-tête tels quels, y compris les inconnus")]
    public void PanneauEntete()
    {
        Essai e = Fabriquer(Entete());
        Assert.Contains("<tr><th>format</th><td>&quot;journal-de-match&quot;</td></tr>", e.Page);
        Assert.Contains("<tr><th>graine</th><td>7</td></tr>", e.Page);
        Assert.Contains("<tr><th>terrain</th><td>{&quot;longueur&quot;:30.00,&quot;largeur&quot;:20.00}</td></tr>", e.Page);
        Assert.Contains("<tr><th>champ_que_personne_ne_connait</th><td>{&quot;valeur&quot;:12.50,&quot;liste&quot;:[1,2]}</td></tr>", e.Page);
        Assert.Contains("&quot;meneur_ligne&quot;:4", e.Page);
        Assert.Contains("&quot;role_inconnu&quot;:&quot;x&quot;", e.Page);
        foreach (string champ in new[] { "version_format", "moteur", "pas_par_seconde", "equipes", "fournit", "reglages_tactiques_non_lus", "empreintes" })
            Assert.Contains("<tr><th>" + champ + "</th><td>", e.Page);
    }

    [Fact(DisplayName = "Visionneuse : la page est autonome, sans aucune adresse internet ni fichier extérieur")]
    public void AucuneAdresse()
    {
        Essai e = Fabriquer(Entete());
        foreach (string interdit in new[] { "http", "www.", "src=", "href=", "@import", "url(", "<link", "<iframe", "fetch(", "XMLHttpRequest", "import " })
            Assert.DoesNotContain(interdit, e.Page, StringComparison.OrdinalIgnoreCase);
        Assert.StartsWith("<!DOCTYPE html>\n<html lang=\"fr\">", e.Page);
        Assert.DoesNotContain("@@", e.Page);
        Assert.DoesNotContain("\r", e.Page);
    }

    [Fact(DisplayName = "Visionneuse : si le script échoue, la page affiche un message en français, jamais une page blanche")]
    public void MessageDErreurDeLaPage()
    {
        Essai e = Fabriquer(Entete());
        Assert.Contains("\"La page a rencontré une erreur : \" + message + \" Copie ce message et donne-le au CEO.\"", e.Page);
        Assert.Contains("window.onerror = function", e.Page);
        Assert.Contains("<div id=\"erreur\" class=\"erreur\" hidden></div>", e.Page);
        Assert.Contains("<noscript>", e.Page);
        // Le filet est posé avant le script de la visionneuse, et celui-ci est entouré d'une reprise d'erreur.
        Assert.True(e.Page.IndexOf("window.onerror", StringComparison.Ordinal) < e.Page.IndexOf("function demarrer()", StringComparison.Ordinal));
        Assert.Contains("window.montrerLErreur(e && e.message ? e.message : String(e));", e.Page);
    }

    [Fact(DisplayName = "Visionneuse : un nom d'équipe qui contient du code ne casse pas la page")]
    public void TexteHostile()
    {
        Essai normal = Fabriquer(Entete());
        Essai e = Fabriquer(Entete(nomA: "A</script><b>&"));
        Assert.DoesNotContain("A</script>", e.Page);
        Assert.Contains("A&lt;/script&gt;&lt;b&gt;&amp; (ronds)", e.Page);
        Assert.Contains("\"nom\":\"A\\u003c/script>\\u003cb>&\"", Bloc(e.Page, "donnees-entete"));
        Assert.Equal(Regex.Matches(normal.Page, "</script>").Count, Regex.Matches(e.Page, "</script>").Count);
    }

    [Fact(DisplayName = "Visionneuse : un journal de version plus grande est refusé avec un message clair, et aucune page n'est écrite")]
    public void VersionPlusGrande()
    {
        string dossier = Depot.CopieDesDonnees();
        string journal = Path.Combine(dossier, "futur.journal.jsonl");
        File.WriteAllText(journal, Entete(version: 2) + "\n" + string.Join("\n", LignesDuMatch) + "\n");
        string page = Path.Combine(dossier, "futur.html");
        JournalIllisible erreur = Assert.Throws<JournalIllisible>(() => FabriqueDePage.Fabriquer(journal, page));
        Assert.Contains("format numéro 2", erreur.Message);
        Assert.Contains("ne sait lire que jusqu'au numéro 1", erreur.Message);
        Assert.False(File.Exists(page));
    }

    [Fact(DisplayName = "Visionneuse : un journal sans positions donne une page sans trame, qui garde ses événements")]
    public void JournalSansPositions()
    {
        Essai e = Fabriquer(Entete(), LignesDuMatch.Where(l => !l.StartsWith("{\"type\":\"trame\"", StringComparison.Ordinal)));
        Assert.Equal(0, e.Resume.Trames);
        Assert.Equal(2, e.Resume.Evenements);
        Assert.Empty(RelireLesTrames(e.Page));
    }

    [Fact(DisplayName = "Visionneuse : même journal, même page, octet pour octet")]
    public void MemeJournalMemePage()
    {
        Assert.Equal(Fabriquer(Entete()).Page, Fabriquer(Entete()).Page);
    }

    [Fact(DisplayName = "Visionneuse : un match complet du moteur factice tient dans une page de moins de vingt mégaoctets")]
    public void PoidsDUnMatchComplet()
    {
        // Les réglages du dépôt : un vrai match de quatre-vingt-dix minutes, joué par la commande.
        string racine = Depot.CopieDesDonnees();
        var sortie = new StringWriter();
        int code = Jeu.Commande.Application.Lancer(new[] { "rejouer", "--graine", "42", "--sans-ouvrir" }, sortie, sortie, racine);
        Assert.True(code == 0, sortie.ToString());
        long page = new FileInfo(Path.Combine(racine, "sorties", "matchs", "match-42.html")).Length;
        Assert.True(page < 20_000_000, $"La page pèse {page} octets : trop lourde pour s'ouvrir d'un double-clic sans attendre.");
    }
}
