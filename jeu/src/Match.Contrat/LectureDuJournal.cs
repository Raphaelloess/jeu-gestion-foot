using Jeu.Noyau;

namespace Jeu.Match.Contrat;

/// <summary>Un journal que le lecteur refuse. Le message est en français et nomme la ligne.</summary>
public sealed class JournalIllisible : Exception
{
    public JournalIllisible(string message) : base(message) { }
}

/// <summary>
/// Le lecteur du journal. Il ignore ce qu'il ne connaît pas (sorte de ligne ou champ ajouté : les
/// champs inconnus sont gardés dans « ChampsAjoutes » ou « ChampsPropres »), et il s'arrête sur un
/// numéro de version plus grand que le sien. Il ne suppose jamais que les événements arrivent dans
/// l'ordre des pas.
/// </summary>
public static class LectureDuJournal
{
    public static IEnumerable<LigneDuJournal> LireFichier(string chemin)
    {
        using var lecteur = new StreamReader(chemin, new System.Text.UTF8Encoding(false));
        foreach (LigneDuJournal ligne in Lire(lecteur)) yield return ligne;
    }

    public static IEnumerable<LigneDuJournal> Lire(TextReader source)
    {
        long numero = 0;
        bool enteteVu = false;
        string? texte;
        while ((texte = source.ReadLine()) != null)
        {
            numero++;
            if (texte.Length == 0) continue;
            LigneDuJournal? ligne = LireLigne(texte, numero);
            if (!enteteVu)
            {
                if (ligne is not Entete)
                    throw new JournalIllisible($"Journal illisible, ligne {numero} : la première ligne doit être l'en-tête (type « entete »).");
                enteteVu = true;
            }
            if (ligne != null) yield return ligne;
        }
        if (!enteteVu) throw new JournalIllisible("Journal illisible : le fichier est vide.");
    }

    /// <summary>Lit une ligne. Rend « null » pour une sorte de ligne que ce lecteur ne connaît pas.</summary>
    public static LigneDuJournal? LireLigne(string texte, long numero)
    {
        Valeur v;
        try { v = Valeur.LireJson(texte); }
        catch (ErreurDeJson e)
        {
            throw new JournalIllisible($"Journal illisible, ligne {numero} : {e.Defaut}. Le fichier a peut-être été coupé ou modifié : rejoue le match pour le refabriquer.");
        }
        try
        {
            if (v.Sorte != SorteDeValeur.Objet) throw new InvalidOperationException("un objet était attendu");
            string type = Exiger(v, "type").EnTexte();
            switch (type)
            {
                case "entete": return LireEntete(v, numero);
                case "trame": return LireTrame(v);
                case "evenement": return LireEvenement(v);
                case "fin": return LireFin(v);
                default: return null;
            }
        }
        catch (InvalidOperationException e)
        {
            throw new JournalIllisible($"Journal illisible, ligne {numero} : {e.Message}.");
        }
    }

    private static Valeur Exiger(Valeur objet, string nom) =>
        objet.Chercher(nom) ?? throw new InvalidOperationException($"le champ « {nom} » manque");

    private static IReadOnlyList<Champ> Autres(Valeur objet, params string[] connus) =>
        objet.Champs.Where(c => Array.IndexOf(connus, c.Nom) < 0).ToArray();

    private static long EnCm(Valeur v)
    {
        switch (v.Sorte)
        {
            case SorteDeValeur.Entier: return checked(v.EnEntier() * 100);
            case SorteDeValeur.Fixe when v.Decimales == 2: return v.Mantisse;
            default: return Geometrie.EnCentimetres(v.EnReel());
        }
    }

    private static PointCm EnPoint(Valeur v)
    {
        if (v.Elements.Count != 2) throw new InvalidOperationException("une position est une liste de deux nombres");
        return new PointCm(EnCm(v.Elements[0]), EnCm(v.Elements[1]));
    }

    private static Entete LireEntete(Valeur v, long numero)
    {
        string format = Exiger(v, "format").EnTexte();
        if (format != Entete.FormatAttendu)
            throw new JournalIllisible($"Journal illisible, ligne {numero} : ce fichier n'est pas un journal de match (format « {format} »).");
        long version = Exiger(v, "version_format").EnEntier();
        if (version > Entete.VersionDuFormat)
            throw new JournalIllisible(
                $"Ce journal est au format numéro {version} ; ce programme ne sait lire que jusqu'au numéro {Entete.VersionDuFormat}. " +
                "Il a été écrit par une version plus récente du programme : mets le dépôt à jour, ou rejoue le match par sa graine.");

        Valeur moteur = Exiger(v, "moteur");
        Valeur terrain = Exiger(v, "terrain");
        Valeur equipes = Exiger(v, "equipes");
        Valeur empreintes = Exiger(v, "empreintes");
        return new Entete
        {
            Format = format,
            VersionFormat = (int)version,
            Moteur = new MoteurDEntete(Exiger(moteur, "nom").EnTexte(), (int)Exiger(moteur, "version").EnEntier()),
            Graine = Exiger(v, "graine").EnEntier(),
            PasParSeconde = (int)Exiger(v, "pas_par_seconde").EnEntier(),
            Terrain = new Terrain(EnCm(Exiger(terrain, "longueur")), EnCm(Exiger(terrain, "largeur"))),
            EquipeA = LireEquipe(Exiger(equipes, "A")),
            EquipeB = LireEquipe(Exiger(equipes, "B")),
            Fournit = Exiger(v, "fournit").EnTexte(),
            ReglagesTactiquesNonLus = Exiger(v, "reglages_tactiques_non_lus").Elements.Select(e => e.EnTexte()).ToArray(),
            Empreintes = new EmpreintesDEntete(
                Exiger(empreintes, "reglages").EnTexte(), Exiger(empreintes, "equipes").EnTexte(),
                Exiger(empreintes, "tactiques").EnTexte(), Exiger(empreintes, "conditions").EnTexte()),
            Facultatifs = LireFacultatifs(v),
            ChampsAjoutes = Autres(v, "type", "format", "version_format", "moteur", "graine", "pas_par_seconde",
                "terrain", "equipes", "fournit", "reglages_tactiques_non_lus", "empreintes",
                "carte_de_valeur", "gardien_provisoire", "zones", "reglages_moteur_non_lus", "situation"),
        };
    }

    /// <summary>Les champs facultatifs du plan 0.4 : un champ absent reste « null ».</summary>
    private static FacultatifsDEntete LireFacultatifs(Valeur v)
    {
        Valeur? carte = v.Chercher("carte_de_valeur");
        Valeur? provisoire = v.Chercher("gardien_provisoire");
        Valeur? zones = v.Chercher("zones");
        Valeur? nonLus = v.Chercher("reglages_moteur_non_lus");
        Valeur? situation = v.Chercher("situation");
        return new FacultatifsDEntete
        {
            CarteDeValeur = carte == null ? null : new CarteDeValeur(
                Nombre(Exiger(carte, "max"), "max"), Nombre(Exiger(carte, "portee"), "portee"), Nombre(Exiger(carte, "plancher"), "plancher")),
            GardienProvisoire = provisoire?.EnBooleen(),
            Zones = zones == null ? null : new ZonesDEntete(
                Exiger(zones, "x").Elements.Select(EnCm).ToArray(),
                Exiger(zones, "y").Elements.Select(EnCm).ToArray(),
                EnCm(Exiger(zones, "limite_relance"))),
            ReglagesMoteurNonLus = nonLus?.Elements.Select(e => e.EnTexte()).ToArray(),
            Situation = situation == null ? null : new SituationDEntete(
                Exiger(situation, "nom").EnTexte(), Exiger(situation, "empreinte").EnTexte(), Exiger(situation, "affichage")),
        };
    }

    private static Valeur Nombre(Valeur v, string nom) =>
        v.Sorte is SorteDeValeur.Entier or SorteDeValeur.Fixe ? v : throw new InvalidOperationException($"« {nom} » doit être un nombre");

    private static EquipeDEntete LireEquipe(Valeur v)
    {
        Valeur? gardien = v.Chercher("gardien");
        Valeur? ligne = v.Chercher("ligne_defensive");
        Valeur? meneur = v.Chercher("meneur_ligne");
        Valeur? milieu = v.Chercher("ligne_du_milieu");
        return new EquipeDEntete(
            Exiger(v, "nom").EnTexte(),
            Exiger(v, "joueurs").Elements
                .Select(j => new JoueurDEntete((int)Exiger(j, "numero").EnEntier(), Autres(j, "numero")))
                .ToArray(),
            Autres(v, "nom", "joueurs", "gardien", "ligne_defensive", "meneur_ligne", "ligne_du_milieu"))
        {
            Facultatifs = new FacultatifsDEquipe
            {
                Gardien = gardien == null ? null : (int)gardien.EnEntier(),
                LigneDefensive = ligne?.Elements.Select(e => (int)e.EnEntier()).ToArray(),
                MeneurLigne = meneur == null ? null : (int)meneur.EnEntier(),
                LigneDuMilieu = milieu?.Elements.Select(e => (int)e.EnEntier()).ToArray(),
            },
        };
    }

    private static Trame LireTrame(Valeur v)
    {
        Valeur ballon = Exiger(v, "ballon");
        Valeur joueurs = Exiger(v, "joueurs");
        return new Trame
        {
            Pas = Exiger(v, "pas").EnEntier(),
            Ballon = new BallonDeTrame(EnPoint(Exiger(ballon, "position")), EnCm(Exiger(ballon, "hauteur")),
                Autres(ballon, "position", "hauteur")),
            JoueursA = LireJoueurs(Exiger(joueurs, "A")),
            JoueursB = LireJoueurs(Exiger(joueurs, "B")),
            ChampsAjoutes = Autres(v, "type", "pas", "ballon", "joueurs"),
        };
    }

    private static IReadOnlyList<JoueurDeTrame> LireJoueurs(Valeur v) =>
        v.Elements
            .Select(j => new JoueurDeTrame((int)Exiger(j, "numero").EnEntier(), EnPoint(Exiger(j, "position")),
                Autres(j, "numero", "position")))
            .ToArray();

    private static Evenement LireEvenement(Valeur v)
    {
        // Seuls « pas » et « genre » sont exigés : un champ commun absent vaut « rien ».
        Valeur? joueur = v.Chercher("joueur");
        Valeur? equipe = v.Chercher("equipe");
        Valeur? position = v.Chercher("position");
        Valeur? issue = v.Chercher("issue");
        return new Evenement
        {
            Pas = Exiger(v, "pas").EnEntier(),
            Genre = Exiger(v, "genre").EnTexte(),
            Joueur = joueur == null || joueur.EstNul ? null : (int)joueur.EnEntier(),
            Equipe = equipe == null || equipe.EstNul ? null : equipe.EnTexte(),
            Position = position == null || position.EstNul ? null : EnPoint(position),
            Issue = issue == null || issue.EstNul ? null : issue.EnTexte(),
            ChampsPropres = Autres(v, "type", "pas", "genre", "joueur", "equipe", "position", "issue"),
        };
    }

    private static Fin LireFin(Valeur v) => new()
    {
        Pas = Exiger(v, "pas").EnEntier(),
        Trames = Exiger(v, "trames").EnEntier(),
        Evenements = Exiger(v, "evenements").EnEntier(),
        Empreinte = Exiger(v, "empreinte").EnTexte(),
    };
}
