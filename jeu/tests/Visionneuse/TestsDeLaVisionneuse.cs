using System.Text.RegularExpressions;
using Jeu.Match.Contrat;
using Jeu.Noyau;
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
        // Le moteur factice est nommé : depuis la tâche 1.4c2, le défaut du dépôt est le moteur à agents.
        string racine = Depot.CopieDesDonnees();
        var sortie = new StringWriter();
        int code = Jeu.Commande.Application.Lancer(new[] { "rejouer", "--graine", "42", "--moteur", "factice", "--scenario", "essai", "--sans-ouvrir" }, sortie, sortie, racine);
        Assert.True(code == 0, sortie.ToString());
        long page = new FileInfo(Path.Combine(racine, "sorties", "matchs", "match-42.html")).Length;
        Assert.True(page < 20_000_000, $"La page pèse {page} octets : trop lourde pour s'ouvrir d'un double-clic sans attendre.");
    }

    // ------------------------------------------------------------------ tâche 1.2b : ce que la page montre en plus

    private static readonly string[] LignesSansAjouts =
    {
        "{\"type\":\"trame\",\"pas\":0,\"ballon\":{\"position\":[0.00,0.00],\"hauteur\":0.00},\"joueurs\":{\"A\":[{\"numero\":4,\"position\":[-10.00,0.00]},{\"numero\":7,\"position\":[-5.00,3.00]},{\"numero\":9,\"position\":[-1.00,-9.00]}],\"B\":[{\"numero\":1,\"position\":[14.00,0.00]},{\"numero\":2,\"position\":[5.00,5.00]}]}}",
    };

    private static string EnteteAvec(string ajout)
    {
        string e = Entete(moteur: "agents");
        return e.Substring(0, e.Length - 1) + "," + ajout + "}";
    }

    [Fact(DisplayName = "Visionneuse 1.2b : un en-tête de situation titre la page « Situation <nom> », un match garde « Match rejoué »")]
    public void TitreDUneSituation()
    {
        Essai situation = Fabriquer(EnteteAvec("\"situation\":{\"nom\":\"s01\",\"empreinte\":\"aaaa.bbbb.cccc\",\"affichage\":{\"pastille\":{\"equipe\":\"A\",\"numero\":7},\"hauteur_du_ballon\":false}}"));
        Assert.Contains("<title>Situation s01, graine 7 :", situation.Page);
        Assert.Contains("<h1>Situation s01, graine 7 :", situation.Page);
        Assert.DoesNotContain("Match rejoué", situation.Page.Substring(0, situation.Page.IndexOf("<script>", StringComparison.Ordinal)));
        // La demande « ce que la visionneuse affiche » est dans l'en-tête rangé dans la page : c'est lui que le script lit.
        Assert.Contains("\"affichage\":{\"pastille\":{\"equipe\":\"A\",\"numero\":7},\"hauteur_du_ballon\":false}", Bloc(situation.Page, "donnees-entete"));

        Essai match = Fabriquer(Entete());
        Assert.Contains("<h1>Match rejoué, graine 7 :", match.Page);
    }

    [Fact(DisplayName = "Visionneuse 1.2b : le bandeau « GARDIEN PROVISOIRE » vient de l'en-tête, et n'existe pas sans lui")]
    public void BandeauDuGardienProvisoire()
    {
        Essai avec = Fabriquer(EnteteAvec("\"gardien_provisoire\":true"));
        Assert.Contains("<div id=\"bandeau-gardien\" class=\"bandeau-gardien\">GARDIEN PROVISOIRE :", avec.Page);
        Essai sans = Fabriquer(Entete());
        Assert.DoesNotContain("GARDIEN PROVISOIRE", sans.Page);
        Essai faux = Fabriquer(EnteteAvec("\"gardien_provisoire\":false"));
        Assert.DoesNotContain("GARDIEN PROVISOIRE", faux.Page);
    }

    /// <summary>Relit le bloc des détails comme le script : la table des textes, puis une ligne d'octets par trame.</summary>
    private static (List<string> Textes, List<byte[]> Lignes) RelireLesDetails(string page)
    {
        string[] lignes = Bloc(page, "donnees-details").Split('\n', StringSplitOptions.RemoveEmptyEntries);
        if (lignes.Length == 0) return (new List<string>(), new List<byte[]>());
        var textes = Valeur.LireJson(lignes[0]).Elements.Select(v => v.EnTexte()).ToList();
        return (textes, lignes.Skip(1).Select(Convert.FromBase64String).ToList());
    }

    [Fact(DisplayName = "Visionneuse 1.2b : l'état du ballon, son porteur, le motif et le geste de chaque joueur sont rangés dans la page")]
    public void DetailsDesTrames()
    {
        Essai e = Fabriquer(Entete(moteur: "agents"));
        (List<string> textes, List<byte[]> lignes) = RelireLesDetails(e.Page);
        Assert.Equal(3, lignes.Count);
        Assert.All(lignes, l => Assert.Equal(3 + 2 * 5, l.Length));
        // Trame 0 (écrite en premier) : état « libre », pas de porteur dans le journal, motif « m » pour le 4 seulement.
        Assert.Equal("libre", textes[lignes[0][0] - 2]);
        Assert.Equal(0, lignes[0][1]);
        Assert.Equal("m", textes[lignes[0][3] - 2]);
        Assert.Equal(0, lignes[0][4]);   // pas de geste dans le journal : champ absent, la page n'en dira rien
        Assert.Equal(0, lignes[0][5]);   // le 7 n'a pas de motif non plus
        // Trame 1 : aucun champ ajouté du tout.
        Assert.All(lignes[1], octet => Assert.Equal(0, octet));
    }

    [Fact(DisplayName = "Visionneuse 1.2b : un motif à null (joueur figé) et un porteur à null se distinguent d'un champ absent")]
    public void NullEtAbsent()
    {
        string[] lignes =
        {
            "{\"type\":\"trame\",\"pas\":0,\"ballon\":{\"position\":[0.00,0.00],\"hauteur\":0.00,\"etat\":\"mort\",\"porteur\":null},\"joueurs\":{\"A\":[{\"numero\":4,\"position\":[-10.00,0.00],\"motif\":null,\"geste\":null},{\"numero\":7,\"position\":[-5.00,3.00]},{\"numero\":9,\"position\":[-1.00,-9.00]}],\"B\":[{\"numero\":1,\"position\":[14.00,0.00]},{\"numero\":2,\"position\":[5.00,5.00]}]}}",
            "{\"type\":\"trame\",\"pas\":1,\"ballon\":{\"position\":[0.00,0.00],\"hauteur\":0.00,\"etat\":\"tenu\",\"porteur\":{\"equipe\":\"B\",\"numero\":2}},\"joueurs\":{\"A\":[{\"numero\":4,\"position\":[-10.00,0.00],\"motif\":\"placement\",\"geste\":null},{\"numero\":7,\"position\":[-5.00,3.00]},{\"numero\":9,\"position\":[-1.00,-9.00]}],\"B\":[{\"numero\":1,\"position\":[14.00,0.00]},{\"numero\":2,\"position\":[5.00,5.00]}]}}",
        };
        (List<string> textes, List<byte[]> d) = RelireLesDetails(Fabriquer(Entete(moteur: "agents"), lignes).Page);
        Assert.Equal(1, d[0][3]);   // motif du 4 : null, la page écrit « aucun »
        Assert.Equal(1, d[0][4]);   // geste du 4 : null
        Assert.Equal(0, d[0][5]);   // motif du 7 : champ absent, rien d'écrit
        Assert.Equal(1, d[0][1]);   // porteur : null
        Assert.Equal("mort", textes[d[0][0] - 2]);
        Assert.Equal("placement", textes[d[1][3] - 2]);
        Assert.Equal(3, d[1][1]);   // porteur de l'équipe B
        Assert.Equal(2, d[1][2]);   // numéro 2
        Assert.Equal("tenu", textes[d[1][0] - 2]);
    }

    [Fact(DisplayName = "Visionneuse 1.2b : un journal sans aucun ajout (moteur factice) laisse le bloc des détails vide")]
    public void SansAjoutsLeBlocEstVide()
    {
        Essai e = Fabriquer(Entete(), LignesSansAjouts);
        Assert.Equal("", Bloc(e.Page, "donnees-details"));
        Assert.DoesNotContain("id=\"bandeau-gardien\"", e.Page.Substring(0, e.Page.IndexOf("<script>", StringComparison.Ordinal)));
    }

    [Fact(DisplayName = "Visionneuse 1.2b : une anomalie technique est recopiée avec son action et sa raison, que la page lit en clair")]
    public void AnomalieTechnique()
    {
        string anomalie = "{\"type\":\"evenement\",\"pas\":3,\"genre\":\"anomalie_technique\",\"joueur\":7,\"equipe\":\"A\",\"position\":[0.00,0.00],\"issue\":\"refusee\",\"action\":\"PASSER\",\"raison\":\"le joueur n'a pas le ballon\"}";
        Essai e = Fabriquer(Entete(moteur: "agents"), LignesDuMatch.Concat(new[] { anomalie }));
        Assert.Contains("\"genre\":\"anomalie_technique\"", Bloc(e.Page, "donnees-evenements"));
        Assert.Contains("\"action\":\"PASSER\"", Bloc(e.Page, "donnees-evenements"));
        Assert.Contains("\"raison\":\"le joueur n'a pas le ballon\"", Bloc(e.Page, "donnees-evenements"));
        Assert.Contains("ANOMALIE TECHNIQUE", e.Page);
        Assert.Contains("raison : ", e.Page);
    }

    [Fact(DisplayName = "Visionneuse 1.2b : les textes de la page pour l'état du ballon, la phase, les calques et la pastille désignée y sont")]
    public void TextesDeLaPage()
    {
        string page = Fabriquer(Entete(moteur: "agents")).Page;
        foreach (string texte in new[] { "Jeu effectif : ", "Phase : ", "Ballon : ", "Pastille désignée : ", "\"Zones\"", "\"Ligne défensive\"", "\"Valeur du terrain\"",
                     "Ligne défensive \" + ld.nom", "meneur : n° " })
            Assert.Contains(texte, page);
    }

    [Fact(DisplayName = "Visionneuse P11 : le calque « Cône du tir » est dans la page, coupé par défaut, et ne lit que des événements « tir » et des positions")]
    public void ConeDuTirDansLaPage()
    {
        string page = Fabriquer(Entete(moteur: "agents")).Page;
        // Le calque et son texte d'explication (la forme dit le sens : pointillé et contour épais, pas la couleur seule).
        foreach (string texte in new[] { "\"Cône du tir\"", "id: \"calque-cone\", display: \"none\"", "contour épais noir et blanc", "triangle en pointillé", "stroke-dasharray" })
            Assert.Contains(texte, page);
        // Il ne lit que ce que la page reçoit déjà : les tirs viennent des événements, le gardien de l'en-tête.
        Assert.Contains("tirLu.genre === \"tir\"", page);
        Assert.Contains(".gardien", page);
        // Rien de caché affiché : aucune note ni valeur lue dans le journal pour ce calque.
        Assert.DoesNotContain("note_", page.Substring(page.IndexOf("le cône du tir (outil de diagnostic)", StringComparison.Ordinal)));
    }

    [Fact(DisplayName = "Visionneuse, ligne de présentation : elle annonce les joueurs vus dans les trames, pas la feuille d'équipe ; S01 (un seul joueur, ballon absent) : 1 et 0, sans mention du ballon")]
    public void LigneDePresentationDeduiteDuJournal()
    {
        // Le journal de S01, joué par le moteur : l'en-tête porte onze joueurs par équipe, les trames un seul, sans ballon.
        string racine = Depot.CopieDesDonnees();
        var sortie = new StringWriter();
        var erreurs = new StringWriter();
        Assert.True(Jeu.Commande.Application.Lancer(new[] { "situation", "s01", "--graine", "1", "--sans-ouvrir" }, sortie, erreurs, racine) == 0, erreurs.ToString());
        string dossier = Path.Combine(racine, "sorties", "situations");
        PageFabriquee s01 = FabriqueDePage.Fabriquer(Path.Combine(dossier, "s01-1.journal.jsonl"), Path.Combine(dossier, "relue.html"));
        Assert.True(s01.JoueursA > 1, "L'en-tête de S01 devrait porter la feuille d'équipe entière : le test est à revoir.");
        Assert.Equal(1, s01.JoueursPresentesA);
        Assert.Equal(0, s01.JoueursPresentesB);
        Assert.False(s01.BallonPresente);
        Assert.Contains("<p id=\"legende\" class=\"legende\" data-joueurs-a=\"1\" data-joueurs-b=\"0\" data-ballon=\"absent\"></p>", File.ReadAllText(Path.Combine(dossier, "s01-1.html")));

        // Un match du petit journal d'essai : 3 contre 2 dans les trames, un ballon sans état écrit : il est annoncé.
        Essai match = Fabriquer(Entete());
        Assert.Equal((3, 2, true), (match.Resume.JoueursPresentesA, match.Resume.JoueursPresentesB, match.Resume.BallonPresente));
        Assert.Contains("data-joueurs-a=\"3\" data-joueurs-b=\"2\" data-ballon=\"montre\"", match.Page);

        // Un joueur absent d'une trame mais vu dans une autre compte : il est sur le terrain.
        string[] lignes = LignesDuMatch.Select(l => l.Replace(",{\"numero\":2,\"position\":[5.50,5.50]}", "")).ToArray();
        Assert.Equal(2, Fabriquer(Entete(), lignes).Resume.JoueursPresentesB);
        // Un joueur de l'en-tête qu'aucune trame ne montre ne compte pas.
        lignes = LignesDuMatch.Select(l => Regex.Replace(l, ",\\{\"numero\":2,\"position\":\\[[^\\]]*\\]\\}", "")).ToArray();
        Essai sansLe2 = Fabriquer(Entete(), lignes);
        Assert.Equal(1, sansLe2.Resume.JoueursPresentesB);
        Assert.Contains("data-joueurs-b=\"1\"", sansLe2.Page);

        // Un ballon « absent » à une trame seulement reste annoncé ; « absent » à toutes, il ne l'est plus.
        lignes = LignesDuMatch.Select(l => l.Replace("\"hauteur\":0.00}", "\"hauteur\":0.00,\"etat\":\"absent\"}")).ToArray();
        Assert.True(Fabriquer(Entete(), lignes).Resume.BallonPresente);
        lignes = LignesDuMatch.Select(l => Regex.Replace(l.Replace(",\"etat\":\"libre\"", ""), "(\"hauteur\":\\d+\\.\\d+)\\}", "$1,\"etat\":\"absent\"}")).ToArray();
        Essai sansBallon = Fabriquer(Entete(), lignes);
        Assert.False(sansBallon.Resume.BallonPresente);
        Assert.Contains("data-ballon=\"absent\"", sansBallon.Page);

        // Le script écrit la ligne à partir de ces trois attributs, et ne compte plus la feuille d'équipe.
        string script = File.ReadAllText(Depot.Chemin("src", "Visionneuse", "modele", "visionneuse.js"));
        Assert.Contains("joueursPresentes(\"data-joueurs-a\")", script);
        Assert.Contains("getAttribute(\"data-ballon\") === \"absent\" ? \"\" : \"Ballon : rond blanc. \"", script);
        Assert.DoesNotContain("pluriel(equipes[0].numeros.length", script);
    }

    [Fact(DisplayName = "Visionneuse, ligne de présentation : la page de la graine 42 (moteur factice) annonce toujours 11 joueurs par équipe et le ballon ; un journal sans positions annonce la feuille d'équipe")]
    public void LigneDePresentationDUnMatch()
    {
        string racine = Depot.CopieDesDonnees();
        var sortie = new StringWriter();
        var erreurs = new StringWriter();
        Assert.True(Jeu.Commande.Application.Lancer(new[] { "rejouer", "--graine", "42", "--sans-ouvrir" }, sortie, erreurs, racine) == 0, erreurs.ToString());
        string page = File.ReadAllText(Path.Combine(racine, "sorties", "matchs", "match-42.html"));
        int onze = 10 + 1;
        Assert.Contains($"data-joueurs-a=\"{onze}\" data-joueurs-b=\"{onze}\" data-ballon=\"montre\"", page);

        // Sans aucune trame, rien ne contredit l'en-tête : 3 contre 2, ballon annoncé (la page dit plus bas qu'elle n'a pas de positions).
        Essai sansPositions = Fabriquer(Entete(), LignesDuMatch.Where(l => !l.Contains("\"type\":\"trame\"")));
        Assert.Equal((0L, 3, 2, true), (sansPositions.Resume.Trames, sansPositions.Resume.JoueursPresentesA, sansPositions.Resume.JoueursPresentesB, sansPositions.Resume.BallonPresente));
    }

    [Fact(DisplayName = "Visionneuse 1.2b : le journal d'essai écrit à la main donne une page avec tous les champs de la demande 8 (ouvrir sorties/essai-visionneuse/page-du-journal-d-essai.html)")]
    public void JournalDEssaiEcritALaMain()
    {
        string journal = Depot.Chemin("tests", "Visionneuse", "journal-d-essai.journal.jsonl");
        string page = Depot.Chemin("sorties", "essai-visionneuse", "page-du-journal-d-essai.html");
        PageFabriquee r = FabriqueDePage.Fabriquer(journal, page);
        string texte = File.ReadAllText(page);
        Assert.Equal(31, r.Trames);
        Assert.Equal(7, r.Evenements);
        string entete = Bloc(texte, "donnees-entete");
        foreach (string champ in new[] { "\"gardien_provisoire\":true", "\"zones\":{\"x\":[", "\"limite_relance\":35.00", "\"carte_de_valeur\":{\"max\":100,\"portee\":40.00,\"plancher\":1}",
                     "\"ligne_defensive\":[2,3,4]", "\"meneur_ligne\":3", "\"situation\":{\"nom\":\"essai-a-la-main\"", "\"pastille\":{\"equipe\":\"A\",\"numero\":7}" })
            Assert.Contains(champ, entete);
        Assert.Contains("<title>Situation essai-a-la-main, graine 1 :", texte);
        Assert.Contains("GARDIEN PROVISOIRE", texte);
        (List<string> textes, List<byte[]> lignes) = RelireLesDetails(texte);
        Assert.Equal(31, lignes.Count);
        Assert.Contains("mort", textes);
        Assert.Contains("tenu", textes);
        Assert.Contains("placement", textes);
        string evenements = Bloc(texte, "donnees-evenements");
        Assert.Contains("\"genre\":\"phase\"", evenements);
        Assert.Contains("\"genre\":\"anomalie_technique\"", evenements);
        Assert.Contains("\"sens\":{\"A\":1,\"B\":-1}", evenements);
    }
}
