using Jeu.Noyau;

namespace Jeu.Donnees;

/// <summary>
/// La lecture d'une équipe d'essai du moteur à agents (plan 0.4, demande 10) : un joueur porte
/// exactement les dix-sept champs du tableau « Entrée : un joueur » de la spécification des étapes 1
/// et 2, ni plus ni moins. Les bornes ci-dessous sont celles du format de ce tableau, pas des valeurs
/// d'équilibrage : elles disent ce qu'un fichier peut contenir, pas comment le jeu se comporte.
/// </summary>
public static class LectureDesEquipes
{
    /// <summary>Onze joueurs à ces étapes : pas de remplaçant (spécification, « Entrée : une équipe »).</summary>
    public const int JoueursParEquipe = 11;

    /// <summary>Les attributs notés de 0 à 100, dans l'ordre du tableau de la spécification.</summary>
    public static readonly IReadOnlyList<string> Attributs = new[]
    {
        "vision", "qualite_decision", "sang_froid", "anticipation", "placement_defensif",
        "vitesse", "acceleration", "passe", "tir", "controle", "dribble", "tacle",
    };

    /// <summary>Les deux attributs du duel aérien, notés de 0 à 100, qui suivent la taille dans le tableau.</summary>
    public static readonly IReadOnlyList<string> AttributsAeriens = new[] { "detente", "timing" };

    /// <summary>
    /// Chantier 2 (R132, R135 ; 2026-12-20) : trois attributs FACULTATIFS, après les dix-sept champs. « pied » : le pied
    /// fort, « droit » ou « gauche » ; « pied_faible » et « reflexes » : de 0 à 100 (« reflexes » n'est lu que pour un
    /// gardien). Absents du fichier, ils ne sont pas dans les qualités données au moteur, qui lit alors « droit », 50 et
    /// 50 et le signale dans l'en-tête du journal (« attributs_par_defaut »). Les fichiers d'équipe d'avant restent valides.
    /// </summary>
    public const string AttributPied = "pied";
    public static readonly IReadOnlyList<string> Pieds = new[] { "droit", "gauche" };
    public static readonly IReadOnlyList<string> AttributsFacultatifs = new[] { "pied_faible", "reflexes" };

    /// <summary>Les dix-sept champs d'un joueur, dans l'ordre du tableau « Entrée : un joueur ».</summary>
    public static IReadOnlyList<string> ChampsDUnJoueur { get; } =
        new[] { "numero", "gardien" }.Concat(Attributs).Append("taille").Concat(AttributsAeriens).ToArray();

    private const long AttributMin = 0, AttributMax = 100;
    private const long TailleMin = 150, TailleMax = 210;
    private const long NumeroMin = 1, NumeroMax = 99;

    public static EquipeLue Lire(string racine, string fichier, string nom)
    {
        ObjetStrict o = ObjetStrict.LireFichier(racine, fichier, $"l'équipe d'essai « {nom} »");
        o.ExigerVersion(1);
        string nomDEquipe = o.Texte("nom");

        IReadOnlyList<ObjetStrict> liste = o.ListeDObjets("joueurs");
        if (liste.Count != JoueursParEquipe)
            throw o.Erreur("joueurs", $"Attendu : exactement {JoueursParEquipe} joueurs (pas de remplaçant à ces étapes). Le fichier en contient {liste.Count}.");

        var joueurs = new List<JoueurLu>();
        int gardiens = 0;
        foreach (ObjetStrict j in liste)
        {
            long numero = j.Entier("numero");
            if (numero < NumeroMin || numero > NumeroMax)
                throw j.Erreur("numero", $"Attendu : un numéro entre {NumeroMin} et {NumeroMax}.");
            if (joueurs.Any(x => x.Numero == numero))
                throw j.Erreur("numero", $"Le numéro {numero} est porté par deux joueurs de la même équipe.");

            // Les qualités sont gardées dans l'ordre du tableau : c'est l'arbre que le moteur reçoit.
            var qualites = new List<Champ>();
            bool gardien = j.Booleen("gardien");
            if (gardien) gardiens++;
            qualites.Add(new Champ("gardien", Valeur.De(gardien)));
            foreach (string a in Attributs) qualites.Add(new Champ(a, Valeur.De(Borne(j, a, AttributMin, AttributMax, ""))));
            qualites.Add(new Champ("taille", Valeur.De(Borne(j, "taille", TailleMin, TailleMax, " centimètres"))));
            foreach (string a in AttributsAeriens) qualites.Add(new Champ(a, Valeur.De(Borne(j, a, AttributMin, AttributMax, ""))));
            // Chantier 2 : les trois attributs facultatifs, dans cet ordre, seulement s'ils sont écrits.
            if (j.Cles.Contains(AttributPied)) qualites.Add(new Champ(AttributPied, Valeur.De(j.TexteParmi(AttributPied, Pieds))));
            foreach (string a in AttributsFacultatifs)
                if (j.Cles.Contains(a)) qualites.Add(new Champ(a, Valeur.De(Borne(j, a, AttributMin, AttributMax, ""))));
            j.Fermer();
            joueurs.Add(new JoueurLu((int)numero, Valeur.Objet(qualites)));
        }
        if (gardiens != 1)
            throw o.Erreur("joueurs", $"Attendu : un seul joueur avec « gardien »: true. Le fichier en compte {gardiens}.");

        IReadOnlyList<int> composition = LireComposition(o, joueurs);
        o.Fermer();
        return new EquipeLue(fichier, nomDEquipe, joueurs, composition);
    }

    private static long Borne(ObjetStrict j, string cle, long min, long max, string unite)
    {
        long v = j.Entier(cle);
        if (v < min || v > max)
            throw j.Erreur(cle, $"Attendu : un nombre entier de {min} à {max}{unite}. Le fichier contient {v}.");
        return v;
    }

    /// <summary>
    /// « composition » : pour chaque emplacement de "1" à "11", le numéro du joueur qui l'occupe.
    /// Chaque joueur de l'équipe occupe un emplacement et un seul.
    /// </summary>
    private static IReadOnlyList<int> LireComposition(ObjetStrict o, IReadOnlyList<JoueurLu> joueurs)
    {
        ObjetStrict c = o.Objet("composition");
        var numeros = new List<int>();
        for (int emplacement = 1; emplacement <= JoueursParEquipe; emplacement++)
        {
            string cle = emplacement.ToString(System.Globalization.NumberFormatInfo.InvariantInfo);
            long numero = c.Entier(cle);
            if (!joueurs.Any(j => j.Numero == numero))
                throw c.Erreur(cle, $"Le numéro {numero} n'est porté par aucun joueur de cette équipe.");
            if (numeros.Contains((int)numero))
                throw c.Erreur(cle, $"Le numéro {numero} occupe déjà un autre emplacement.");
            numeros.Add((int)numero);
        }
        c.Fermer();
        return numeros;
    }
}
