using Jeu.Noyau;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// Les réglages tactiques d'une équipe, tels que la Décision les lit (spécification, « Entrée : les
/// réglages tactiques ») : les quarante photos, les curseurs des rôles, les consignes. Le fichier a déjà
/// été lu strictement par le module Données ; ici, une clé absente est un défaut du programme.
///
/// La position du gardien (emplacement 1) dans les photos n'est JAMAIS lue : elle est déclarée non lue
/// dans l'en-tête (R88, « photos.positions.1 »).
/// </summary>
public sealed class TactiqueDeLEquipe
{
    /// <summary>R20 : quatre hauteurs, cinq couloirs. Des constantes de la règle, pas des valeurs de réglage.</summary>
    public const int Hauteurs = 4, Couloirs = 5;

    /// <summary>Les joueurs de champ occupent les emplacements 2 à 11 ; le 1 est le gardien.</summary>
    public const int PremierEmplacementDeChamp = 2, DernierEmplacement = 11;

    public const string RoleRelance = "relance", RoleAttaquePlacee = "attaque_placee", RoleDefense = "defense";

    private const string EtatAvecBallon = "avec_ballon", EtatSansBallon = "sans_ballon";

    // [état (0 : sans ballon, 1 : avec ballon), hauteur − 1, couloir − 1, emplacement]
    private readonly double[,,,] _u = new double[2, Hauteurs, Couloirs, DernierEmplacement + 1];
    private readonly double[,,,] _v = new double[2, Hauteurs, Couloirs, DernierEmplacement + 1];
    private readonly Valeur _roles;
    private readonly Valeur _consignes;

    public TactiqueDeLEquipe(Valeur reglages)
    {
        var vues = new bool[2, Hauteurs, Couloirs];
        foreach (Valeur photo in Exiger(reglages, "photos").Elements)
        {
            string etat = Exiger(photo, "etat").EnTexte();
            if (etat != EtatAvecBallon && etat != EtatSansBallon)
                throw new InvalidOperationException($"Photo d'état « {etat} » : la lecture des tactiques aurait dû la refuser.");
            int e = etat == EtatAvecBallon ? 1 : 0;
            int h = (int)Exiger(photo, "hauteur").EnEntier() - 1;
            int c = (int)Exiger(photo, "couloir").EnEntier() - 1;
            Valeur positions = Exiger(photo, "positions");
            for (int emplacement = PremierEmplacementDeChamp; emplacement <= DernierEmplacement; emplacement++)
            {
                IReadOnlyList<Valeur> uv = Exiger(positions, Cle(emplacement)).Elements;
                _u[e, h, c, emplacement] = uv[0].EnReel();
                _v[e, h, c, emplacement] = uv[1].EnReel();
            }
            vues[e, h, c] = true;
        }
        foreach (bool vue in vues)
            if (!vue) throw new InvalidOperationException("La tactique n'a pas ses quarante photos : la lecture des tactiques aurait dû la refuser.");
        _roles = Exiger(reglages, "roles");
        _consignes = Exiger(reglages, "consignes");
    }

    /// <summary>La position [u, v] d'un emplacement de champ dans une photo (repère de l'équipe, en mètres).</summary>
    public (double U, double V) Photo(bool avecBallon, int hauteur, int couloir, int emplacement)
    {
        if (emplacement < PremierEmplacementDeChamp || emplacement > DernierEmplacement)
            throw new InvalidOperationException($"L'emplacement {emplacement} n'est pas un emplacement de champ : sa position dans les photos n'est pas lue.");
        int e = avecBallon ? 1 : 0;
        return (_u[e, hauteur - 1, couloir - 1, emplacement], _v[e, hauteur - 1, couloir - 1, emplacement]);
    }

    /// <summary>Le cran (1 à 5) d'un curseur, pour un emplacement, dans un de ses trois rôles (R19).</summary>
    public long Curseur(int emplacement, string role, string curseur) =>
        Exiger(Exiger(Exiger(_roles, Cle(emplacement)), role), curseur).EnEntier();

    /// <summary>Le cran (1 à 5) d'une consigne collective : « bloc », « hauteur ».</summary>
    public long Consigne(string groupe, string nom) => Exiger(Exiger(_consignes, groupe), nom).EnEntier();

    /// <summary>Une consigne collective écrite en toutes lettres : « relance », « type » (« courte », « mixte » ou « longue »).</summary>
    public string ConsigneEnTexte(string groupe, string nom) => Exiger(Exiger(_consignes, groupe), nom).EnTexte();

    /// <summary>Notations : s(cran) = (cran − 3) / 2, soit −1 ; −0,5 ; 0 ; +0,5 ; +1. Le cran 3 est neutre.</summary>
    public static double S(long cran) => (cran - 3) / 2.0;

    private static string Cle(int n) => n switch
    {
        1 => "1", 2 => "2", 3 => "3", 4 => "4", 5 => "5", 6 => "6", 7 => "7", 8 => "8", 9 => "9", 10 => "10", 11 => "11",
        _ => throw new InvalidOperationException($"Emplacement {n} : une tactique en a onze."),
    };

    private static Valeur Exiger(Valeur objet, string nom)
    {
        Valeur? v = objet.Chercher(nom);
        if (v == null || v.EstNul)
            throw new InvalidOperationException($"La tactique n'a pas de valeur à « {nom} » : la lecture des tactiques aurait dû la refuser.");
        return v;
    }
}
