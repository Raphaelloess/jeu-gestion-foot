using System.Text;
using System.Text.RegularExpressions;
using Jeu.Match.Contrat;
using Jeu.Noyau;

namespace Jeu.Visionneuse;

/// <summary>Ce que la fabrique a mis dans la page : de quoi l'annoncer et la contrôler.</summary>
public sealed record PageFabriquee(
    string Chemin, long Octets, long Trames, long Evenements, int JoueursA, int JoueursB, int OctetsParValeur)
{
    /// <summary>
    /// Ce que la ligne de présentation annonce : les joueurs de chaque équipe vus dans au moins une trame
    /// (et non ceux de la feuille d'équipe de l'en-tête), et si le ballon y est mentionné.
    /// </summary>
    public int JoueursPresentesA { get; init; }
    public int JoueursPresentesB { get; init; }
    public bool BallonPresente { get; init; } = true;
}

/// <summary>
/// Fabrique la page HTML d'un match à partir du FICHIER de son journal, et de rien d'autre.
/// Elle ne reçoit jamais le match en mémoire, ne connaît aucun moteur et ne simule rien : tout ce
/// que la page montre a été lu dans le journal.
/// </summary>
public static class FabriqueDePage
{
    /// <summary>
    /// Le nom que porte, dans l'en-tête d'un journal, le moteur d'essai du socle. C'est tout ce que
    /// la visionneuse sait de lui : ce nom déclenche le grand bandeau rouge. Tout autre moteur a un
    /// bandeau discret à son propre nom.
    /// </summary>
    public const string NomDuMoteurDEssai = "factice";

    public const string AttributOctets = "data-octets-par-valeur";
    public const string AttributAbsent = "data-valeur-absente";
    public const string AttributJoueursA = "data-joueurs-a";
    public const string AttributJoueursB = "data-joueurs-b";
    public const string AttributBallon = "data-ballon";
    public const string BallonMontre = "montre";
    public const string BallonAbsent = "absent";

    private const string Modele = "modele/page.html";
    private const string Style = "modele/style.css";
    private const string Script = "modele/visionneuse.js";

    private static readonly Regex Repere = new("@@([A-Z_]+)@@", RegexOptions.CultureInvariant);

    /// <summary>Le texte du bandeau : il vient du nom du moteur écrit dans l'en-tête, jamais d'un texte fixe.</summary>
    public static string TexteDuBandeau(MoteurDEntete moteur) =>
        moteur.Nom == NomDuMoteurDEssai
            ? $"MOTEUR {moteur.Nom.ToUpperInvariant()} : ce n'est pas encore du football"
            : $"Moteur {moteur.Nom}, version {moteur.Version}";

    public static PageFabriquee Fabriquer(string cheminDuJournal, string cheminDeLaPage)
    {
        // ---- Lecture du journal. Le lecteur du contrat refuse de lui-même une version plus grande.
        Entete? entete = null;
        var trames = new List<int[]>();
        var details = new DetailsDesTrames();
        var evenements = new List<string>();
        int[] numerosA = Array.Empty<int>(), numerosB = Array.Empty<int>();
        long plusPetit = 0, plusGrand = 0;
        // Pour la ligne de présentation : qui est vraiment sur le terrain, et le ballon y est-il.
        var vusA = new HashSet<int>();
        var vusB = new HashSet<int>();
        bool ballonToujoursAbsent = true;

        foreach (LigneDuJournal ligne in LectureDuJournal.LireFichier(cheminDuJournal))
        {
            switch (ligne)
            {
                case Entete e:
                    entete = e;
                    numerosA = e.EquipeA.Joueurs.Select(j => j.Numero).ToArray();
                    numerosB = e.EquipeB.Joueurs.Select(j => j.Numero).ToArray();
                    break;
                case Trame t:
                    trames.Add(Ranger(t, numerosA, numerosB, details, ref plusPetit, ref plusGrand));
                    foreach (JoueurDeTrame j in t.JoueursA) vusA.Add(j.Numero);
                    foreach (JoueurDeTrame j in t.JoueursB) vusB.Add(j.Numero);
                    if (!EtatDuBallonAbsent(t)) ballonToujoursAbsent = false;
                    break;
                case Evenement ev:
                    // Les événements sont recopiés tels que le journal les écrit, champs propres compris :
                    // c'est la page qui choisit ce qu'elle lit et qui les trie.
                    evenements.Add(EcritureDuJournal.Ecrire(ev));
                    break;
            }
        }
        if (entete == null) throw new JournalIllisible("Journal illisible : il n'a pas d'en-tête.");

        // ---- Le rangement des positions : deux octets par valeur quand tout tient (±327 mètres), quatre sinon.
        // La plus petite valeur du format est réservée : elle veut dire « ce joueur n'est pas dans cette trame ».
        int octets = plusPetit > short.MinValue && plusGrand <= short.MaxValue ? 2 : 4;
        long absent = octets == 2 ? short.MinValue : int.MinValue;
        if (plusPetit <= int.MinValue || plusGrand > int.MaxValue)
            throw new JournalIllisible("Journal illisible pour la visionneuse : une position dépasse vingt mille kilomètres.");

        // Une situation de test porte son nom en titre ; un match garde le titre du socle.
        string suite = $"graine {entete.Graine} : {entete.EquipeA.Nom} (ronds) contre {entete.EquipeB.Nom} (carrés)";
        string titre = entete.Facultatifs.Situation is { } situationJouee
            ? $"Situation {situationJouee.Nom}, {suite}"
            : $"Match rejoué, {suite}";
        Entete enteteLu = entete;

        // La ligne de présentation se déduit du journal : les joueurs vus dans au moins une trame (une
        // situation peut n'en poser qu'un, alors que l'en-tête porte la feuille d'équipe entière), et pas
        // de mention du ballon quand toutes les trames l'écrivent « absent ». Sans aucune trame, rien ne
        // contredit l'en-tête : la page annonce ses joueurs, et dit plus bas qu'elle n'a aucune position.
        int presentesA = trames.Count == 0 ? numerosA.Length : vusA.Count;
        int presentesB = trames.Count == 0 ? numerosB.Length : vusB.Count;
        bool ballonPresente = trames.Count == 0 || !ballonToujoursAbsent;

        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(cheminDeLaPage))!);
        using (var fichier = new FileStream(cheminDeLaPage, FileMode.Create, FileAccess.Write))
        using (var sortie = new StreamWriter(fichier, new UTF8Encoding(false), 1 << 16) { NewLine = "\n" })
        {
            // Le modèle est parcouru une seule fois, et seul le modèle : un texte venu du journal qui
            // ressemblerait à un repère n'est jamais remplacé.
            string modele = Ressource(Modele);
            int position = 0;
            foreach (System.Text.RegularExpressions.Match repere in Repere.Matches(modele))
            {
                sortie.Write(modele.AsSpan(position, repere.Index - position));
                position = repere.Index + repere.Length;
                switch (repere.Groups[1].Value)
                {
                    case "TITRE": sortie.Write(EnHtml(titre)); break;
                    case "STYLE": sortie.Write(Ressource(Style).TrimEnd('\n')); break;
                    case "BANDEAU": EcrireLeBandeau(sortie, enteteLu.Moteur); break;
                    case "BANDEAU_GARDIEN": EcrireLeBandeauDuGardien(sortie, enteteLu); break;
                    case "PANNEAU_ENTETE": EcrireLePanneau(sortie, enteteLu); break;
                    case "DONNEES_ENTETE": sortie.Write(PourUnBlocDeScript(EcritureDuJournal.Ecrire(enteteLu))); break;
                    case "DONNEES_EVENEMENTS":
                        for (int i = 0; i < evenements.Count; i++)
                        {
                            if (i > 0) sortie.Write('\n');
                            sortie.Write(PourUnBlocDeScript(evenements[i]));
                        }
                        break;
                    case "ATTRIBUTS_LEGENDE":
                        sortie.Write($"{AttributJoueursA}=\"{presentesA}\" {AttributJoueursB}=\"{presentesB}\" {AttributBallon}=\"{(ballonPresente ? BallonMontre : BallonAbsent)}\"");
                        break;
                    case "ATTRIBUTS_TRAMES":
                        sortie.Write($"{AttributOctets}=\"{octets}\" {AttributAbsent}=\"{absent}\"");
                        break;
                    case "DONNEES_TRAMES": EcrireLesTrames(sortie, trames, octets, absent); break;
                    case "DONNEES_DETAILS": sortie.Write(PourUnBlocDeScript(details.Ecrire())); break;
                    case "SCRIPT": sortie.Write(LeScript()); break;
                    default:
                        throw new InvalidOperationException($"Repère inconnu dans le modèle de la page : {repere.Value}.");
                }
            }
            sortie.Write(modele.AsSpan(position));
        }

        return new PageFabriquee(cheminDeLaPage, new FileInfo(cheminDeLaPage).Length, trames.Count, evenements.Count,
            numerosA.Length, numerosB.Length, octets)
        {
            JoueursPresentesA = presentesA,
            JoueursPresentesB = presentesB,
            BallonPresente = ballonPresente,
        };
    }

    /// <summary>Vrai si la trame écrit l'état du ballon, et que cet état est « absent » (situation sans ballon).</summary>
    private static bool EtatDuBallonAbsent(Trame t)
    {
        foreach (Champ c in t.Ballon.ChampsAjoutes)
            if (c.Nom == "etat") return c.Valeur.Sorte == SorteDeValeur.Texte && c.Valeur.EnTexte() == BallonAbsent;
        return false;
    }

    /// <summary>
    /// Une trame en entiers : le pas, puis en centimètres le ballon (x, y, hauteur) et chaque joueur
    /// (x, y) dans l'ordre de l'en-tête, équipe A puis équipe B. « Absent » marque un joueur qui n'est pas dans la trame.
    /// </summary>
    private static int[] Ranger(Trame t, int[] numerosA, int[] numerosB, DetailsDesTrames details, ref long plusPetit, ref long plusGrand)
    {
        if (t.Pas < 0 || t.Pas > int.MaxValue)
            throw new JournalIllisible($"Journal illisible pour la visionneuse : la trame porte le pas {t.Pas}, hors de ce qu'elle sait ranger.");
        var valeurs = new int[1 + 3 + 2 * (numerosA.Length + numerosB.Length)];
        valeurs[0] = (int)t.Pas;
        int k = 1;
        valeurs[k++] = Mesurer(t.Ballon.Position.X, ref plusPetit, ref plusGrand);
        valeurs[k++] = Mesurer(t.Ballon.Position.Y, ref plusPetit, ref plusGrand);
        valeurs[k++] = Mesurer(t.Ballon.HauteurCm, ref plusPetit, ref plusGrand);
        var ligneDeDetails = new List<byte>();
        details.RangerLeBallon(t.Ballon.ChampsAjoutes, ligneDeDetails);
        RangerUneEquipe(t, "A", t.JoueursA, numerosA, valeurs, details, ligneDeDetails, ref k, ref plusPetit, ref plusGrand);
        RangerUneEquipe(t, "B", t.JoueursB, numerosB, valeurs, details, ligneDeDetails, ref k, ref plusPetit, ref plusGrand);
        details.AjouterLaLigne(ligneDeDetails);
        return valeurs;
    }

    /// <summary>Le marqueur provisoire d'un joueur absent d'une trame, remplacé à l'écriture par la valeur réservée du format.</summary>
    private const int Absent = int.MinValue;

    private static void RangerUneEquipe(
        Trame t, string equipe, IReadOnlyList<JoueurDeTrame> joueurs, int[] numeros, int[] valeurs,
        DetailsDesTrames details, List<byte> ligneDeDetails, ref int k, ref long plusPetit, ref long plusGrand)
    {
        int trouves = 0;
        for (int i = 0; i < numeros.Length; i++)
        {
            // Le cas courant : la trame suit l'ordre de l'en-tête. Sinon on cherche le numéro.
            JoueurDeTrame? joueur = i < joueurs.Count && joueurs[i].Numero == numeros[i]
                ? joueurs[i]
                : joueurs.FirstOrDefault(j => j.Numero == numeros[i]);
            if (joueur == null)
            {
                valeurs[k++] = Absent;
                valeurs[k++] = Absent;
                details.RangerUnJoueur(null, ligneDeDetails);
            }
            else
            {
                trouves++;
                valeurs[k++] = Mesurer(joueur.Position.X, ref plusPetit, ref plusGrand);
                valeurs[k++] = Mesurer(joueur.Position.Y, ref plusPetit, ref plusGrand);
                details.RangerUnJoueur(joueur.ChampsAjoutes, ligneDeDetails);
            }
        }
        // Un joueur que l'en-tête ne connaît pas ne serait pas dessiné : mieux vaut le dire que le cacher.
        if (trouves != joueurs.Count)
            throw new JournalIllisible(
                $"Journal illisible pour la visionneuse : à la trame du pas {t.Pas}, l'équipe {equipe} a un joueur que l'en-tête ne nomme pas, ou deux fois le même numéro.");
    }

    private static int Mesurer(long centimetres, ref long plusPetit, ref long plusGrand)
    {
        if (centimetres < plusPetit) plusPetit = centimetres;
        if (centimetres > plusGrand) plusGrand = centimetres;
        // Hors de ces bornes, « Fabriquer » refuse le journal : la valeur rendue ici ne sert pas.
        return centimetres <= int.MinValue || centimetres > int.MaxValue ? 0 : (int)centimetres;
    }

    /// <summary>Une trame par ligne, en base 64 : le pas sur quatre octets, puis chaque valeur, petit bout d'abord.</summary>
    private static void EcrireLesTrames(TextWriter sortie, List<int[]> trames, int octets, long absent)
    {
        if (trames.Count == 0) return;
        var tampon = new byte[4 + (trames[0].Length - 1) * octets];
        for (int i = 0; i < trames.Count; i++)
        {
            int[] valeurs = trames[i];
            int o = 0;
            Poser(tampon, ref o, valeurs[0], 4);
            for (int k = 1; k < valeurs.Length; k++)
                Poser(tampon, ref o, valeurs[k] == Absent ? absent : valeurs[k], octets);
            if (i > 0) sortie.Write('\n');
            sortie.Write(Convert.ToBase64String(tampon));
        }
    }

    private static void Poser(byte[] tampon, ref int o, long valeur, int octets)
    {
        for (int i = 0; i < octets; i++) tampon[o++] = (byte)(valeur >> (8 * i));
    }

    private static void EcrireLeBandeau(TextWriter sortie, MoteurDEntete moteur)
    {
        string classe = moteur.Nom == NomDuMoteurDEssai ? "bandeau bandeau-essai" : "bandeau bandeau-moteur";
        sortie.Write($"<div id=\"bandeau\" class=\"{classe}\">{EnHtml(TexteDuBandeau(moteur))}</div>");
    }

    /// <summary>
    /// Le bandeau « GARDIEN PROVISOIRE » : seulement si l'en-tête dit que le gardien l'est. Rien n'est écrit sinon.
    /// </summary>
    private static void EcrireLeBandeauDuGardien(TextWriter sortie, Entete entete)
    {
        if (entete.Facultatifs.GardienProvisoire != true) return;
        sortie.Write("<div id=\"bandeau-gardien\" class=\"bandeau-gardien\">GARDIEN PROVISOIRE : le gardien de ce match est un gardien d'essai, " +
            "que le gardien complet remplacera plus tard.</div>");
    }

    /// <summary>
    /// Le panneau « En-tête » : chaque champ de la ligne d'en-tête, tel qu'il est écrit dans le journal,
    /// y compris ceux que ni la page ni ce programme ne connaissent.
    /// </summary>
    private static void EcrireLePanneau(TextWriter sortie, Entete entete)
    {
        Valeur ligne = Valeur.LireJson(EcritureDuJournal.Ecrire(entete));
        bool premier = true;
        foreach (Champ champ in ligne.Champs)
        {
            if (champ.Nom == "type") continue; // la sorte de ligne, pas un champ de l'en-tête
            if (!premier) sortie.Write('\n');
            premier = false;
            sortie.Write($"    <tr><th>{EnHtml(champ.Nom)}</th><td>{EnHtml(champ.Valeur.EnJson())}</td></tr>");
        }
    }

    private static string LeScript()
    {
        string script = Ressource(Script).TrimEnd('\n');
        if (script.Contains("</script", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Le script de la visionneuse contient une fin de bloc de script : la page serait coupée.");
        return script;
    }

    /// <summary>
    /// Un texte JSON posé dans un bloc de script ne doit jamais pouvoir le fermer : le signe « plus petit »
    /// n'existe en JSON que dans un texte entre guillemets, où il peut s'écrire par son code.
    /// </summary>
    private static string PourUnBlocDeScript(string json) => json.Replace("<", "\\u003c");

    private static string EnHtml(string texte) =>
        texte.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("\"", "&quot;");

    private static string Ressource(string nom)
    {
        using Stream? flux = typeof(FabriqueDePage).Assembly.GetManifestResourceStream(nom)
            ?? throw new InvalidOperationException($"Le modèle « {nom} » manque dans le programme : la préparation est à refaire.");
        using var lecteur = new StreamReader(flux, Encoding.UTF8);
        // Les fins de ligne du modèle sont ramenées au saut de ligne seul : la page est la même sur tous les systèmes.
        return lecteur.ReadToEnd().Replace("\r\n", "\n");
    }

    /// <summary>
    /// Ce que le moteur à agents ajoute aux trames (état du ballon, porteur, motif et geste de chaque joueur),
    /// rangé en octets : une ligne par trame, dans le même ordre que les positions. Un texte est rangé par son
    /// numéro dans une table : 0 veut dire « le journal n'a pas ce champ », 1 veut dire « le champ vaut null »
    /// (un joueur figé n'a pas de motif : la page écrit « aucun »), 2 et plus désignent un texte de la table.
    /// Si aucune trame ne porte rien de cela (moteur factice), le bloc reste vide.
    /// </summary>
    private sealed class DetailsDesTrames
    {
        private const int PremierTexte = 2;
        private const int PlusGrandCode = 255;
        private readonly List<string> _textes = new();
        private readonly Dictionary<string, int> _numeros = new(StringComparer.Ordinal);
        private readonly List<byte[]> _lignes = new();
        private bool _present;

        public void RangerLeBallon(IReadOnlyList<Champ> champs, List<byte> ligne)
        {
            ligne.Add(Code(champs, "etat"));
            Valeur? porteur = Chercher(champs, "porteur");
            byte equipe = 0, numero = 0;
            if (porteur != null)
            {
                _present = true;
                equipe = 1;
                if (porteur.Sorte == SorteDeValeur.Objet)
                {
                    Valeur? e = porteur.Chercher("equipe");
                    Valeur? n = porteur.Chercher("numero");
                    if (e is { Sorte: SorteDeValeur.Texte } && n is { Sorte: SorteDeValeur.Entier } && n.EnEntier() is >= 0 and <= 255
                        && e.EnTexte() is "A" or "B")
                    {
                        equipe = e.EnTexte() == "A" ? (byte)2 : (byte)3;
                        numero = (byte)n.EnEntier();
                    }
                }
            }
            ligne.Add(equipe);
            ligne.Add(numero);
        }

        public void RangerUnJoueur(IReadOnlyList<Champ>? champs, List<byte> ligne)
        {
            champs ??= Array.Empty<Champ>();
            ligne.Add(Code(champs, "motif"));
            ligne.Add(Code(champs, "geste"));
        }

        public void AjouterLaLigne(List<byte> ligne) => _lignes.Add(ligne.ToArray());

        private static Valeur? Chercher(IReadOnlyList<Champ> champs, string nom)
        {
            foreach (Champ c in champs) if (c.Nom == nom) return c.Valeur;
            return null;
        }

        private byte Code(IReadOnlyList<Champ> champs, string nom)
        {
            Valeur? v = Chercher(champs, nom);
            if (v == null) return 0;
            _present = true;
            if (v.EstNul) return 1;
            string texte = v.Sorte == SorteDeValeur.Texte ? v.EnTexte() : v.EnJson();
            if (!_numeros.TryGetValue(texte, out int numero))
            {
                numero = PremierTexte + _textes.Count;
                if (numero > PlusGrandCode)
                    throw new JournalIllisible("Journal illisible pour la visionneuse : les trames portent plus de 250 textes différents (états, motifs, gestes).");
                _numeros[texte] = numero;
                _textes.Add(texte);
            }
            return (byte)numero;
        }

        /// <summary>La table des textes sur la première ligne (en JSON), puis une ligne en base 64 par trame.</summary>
        public string Ecrire()
        {
            if (!_present) return "";
            var sb = new StringBuilder();
            sb.Append(Valeur.Liste(_textes.Select(t => Valeur.De(t))).EnJson());
            foreach (byte[] ligne in _lignes) sb.Append('\n').Append(Convert.ToBase64String(ligne));
            return sb.ToString();
        }
    }
}
