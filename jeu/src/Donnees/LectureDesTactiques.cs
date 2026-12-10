using System.Globalization;
using Jeu.Noyau;

namespace Jeu.Donnees;

/// <summary>
/// Ce que le moteur lit d'une tactique : les curseurs de rôle et les consignes qu'il consulte.
/// C'est le moteur (ou l'appelant qui le sert) qui le dit : Données ne connaît aucun moteur.
/// Les noms sont ceux de la spécification : un curseur (« rayon_liberte »), une consigne avec son
/// groupe (« bloc.hauteur »).
/// </summary>
public sealed record ReglagesTactiquesLus(IReadOnlyCollection<string> Curseurs, IReadOnlyCollection<string> Consignes);

/// <summary>
/// La lecture stricte d'une tactique du moteur à agents (tâche 1.0c), au format de la spécification
/// des étapes 1 et 2, section « Entrée : les réglages tactiques ». Toute clé est obligatoire ;
/// un réglage que le moteur ne lit pas encore vaut « null », ou une forme quelconque, transmise
/// sans contrôle (sa forme sera fixée par la spécification de son étape).
///
/// Les bornes ci-dessous sont celles du format (ce qu'un fichier peut contenir), pas des valeurs
/// d'équilibrage.
/// </summary>
public static class LectureDesTactiques
{
    public const int Emplacements = 11;
    public const int PhotosAttendues = 40;

    public static readonly IReadOnlyList<string> Etats = new[] { "sans_ballon", "avec_ballon" };
    public const int Hauteurs = 4;
    public const int Couloirs = 5;

    /// <summary>Les trois rôles d'un emplacement (R19).</summary>
    public static readonly IReadOnlyList<string> Roles = new[] { "relance", "attaque_placee", "defense" };

    /// <summary>Sans le ballon, équipe en possession (spécification, « Les seize curseurs d'un rôle »).</summary>
    public static readonly IReadOnlyList<string> CurseursSansBallonEnPossession = new[]
        { "rayon_liberte", "decrochage_profondeur", "interieur_largeur", "entre_les_lignes", "entree_surface", "soutien" };

    /// <summary>Balle au pied.</summary>
    public static readonly IReadOnlyList<string> CurseursBalleAuPied = new[]
        { "risque_passe", "longueur_passe", "conduite", "dribble", "tir", "centre" };

    /// <summary>Équipe sans ballon.</summary>
    public static readonly IReadOnlyList<string> CurseursEquipeSansBallon = new[]
        { "effort_pressing", "serrage_marquage", "agressivite_duel", "rigueur_replacement" };

    /// <summary>Les seize curseurs d'un rôle, dans l'ordre de la spécification.</summary>
    public static IReadOnlyList<string> Curseurs { get; } =
        CurseursSansBallonEnPossession.Concat(CurseursBalleAuPied).Concat(CurseursEquipeSansBallon).ToArray();

    /// <summary>Les consignes, par groupe, dans l'ordre de la spécification.</summary>
    private static readonly (string Groupe, string[] Cles)[] GroupesDeConsignes =
    {
        ("relance", new[] { "type", "cible_gardien", "premiere_ligne" }),
        ("progression", new[] { "tempo", "largeur", "cote_prefere", "recherche" }),
        ("dernier_tiers", new[] { "centres", "tirs_de_loin", "patience" }),
        ("bloc", new[] { "hauteur", "hauteur_ligne", "compacite", "piege_hors_jeu", "agressivite_tacles" }),
    };

    /// <summary>Les deux groupes de consignes que le moteur ne lit pas encore en entier (étape 4).</summary>
    private static readonly string[] GroupesNonLus = { "transition_offensive", "transition_defensive" };

    /// <summary>
    /// Les consignes au cran de 1 à 5 que le moteur lit à une étape ou à une autre (tableau « Les réglages
    /// lus », étapes 1 et 2). Les autres consignes ne sont pas encore lues : leur valeur n'est pas contrôlée.
    /// </summary>
    private static readonly string[] ConsignesACran =
        { "progression.largeur", "dernier_tiers.tirs_de_loin", "bloc.hauteur", "bloc.hauteur_ligne", "bloc.compacite", "bloc.agressivite_tacles" };

    public const string ConsigneTypeDeRelance = "relance.type";
    public static readonly IReadOnlyList<string> TypesDeRelance = new[] { "courte", "mixte", "longue" };

    /// <summary>Les réglages de premier niveau qu'aucune étape 1 ou 2 ne lit, dans l'ordre de la spécification.</summary>
    public static readonly IReadOnlyList<string> ReglagesNonLusDePremierNiveau = new[]
    {
        "philosophie", "structure_de_securite", "occupation", "groupes_de_rotation", "liens", "circuits",
        "regles_sur_mesure", "plan_de_pressing", "consignes_ciblees", "gestion_du_match",
        "coups_de_pied_arretes", "plans_et_scenarios",
    };

    private const long CranMin = 1, CranMax = 5;
    private const double UMin = 0.0, UMax = 105.0, VMin = -34.0, VMax = 34.0;

    /// <summary>
    /// Ce que lit le moteur de l'étape 1 (tableau « Les réglages lus », lignes marquées 1). Recopié de la
    /// spécification : le moteur à agents le déclarera, et R88 s'en sert pour la liste des non-lus.
    /// </summary>
    public static ReglagesTactiquesLus LusALEtape1 { get; } = new(
        new[] { "rayon_liberte", "risque_passe", "longueur_passe", "conduite", "tir", "centre", "rigueur_replacement" },
        new[] { "relance.type", "progression.largeur", "dernier_tiers.tirs_de_loin", "bloc.hauteur", "bloc.hauteur_ligne", "bloc.compacite" });

    private static string Cle(int n) => n.ToString(CultureInfo.InvariantCulture);

    private static string Texte(double x) => x.ToString(CultureInfo.InvariantCulture);

    public static TactiqueLue Lire(string racine, string fichier, string nom)
    {
        ObjetStrict o = ObjetStrict.LireFichier(racine, fichier, $"la tactique « {nom} »");
        o.ExigerVersion(1);
        string nomEcrit = o.Texte("nom");
        if (nomEcrit != nom)
            throw o.Erreur("nom", $"Attendu : « {nom} », comme le nom du fichier. Le fichier contient « {nomEcrit} ».");

        ObjetStrict r = o.Objet("reglages");
        LirePhotos(r);
        LireRoles(r.Objet("roles"));
        LireConsignes(r.Objet("consignes"));
        foreach (string cle in ReglagesNonLusDePremierNiveau) r.Brut(cle);
        r.Fermer();
        o.Fermer();
        return new TactiqueLue(fichier, nomEcrit, o.Contenu.Chercher("reglages")!);
    }

    private static void LirePhotos(ObjetStrict r)
    {
        IReadOnlyList<ObjetStrict> photos = r.ListeDObjets("photos");
        if (photos.Count != PhotosAttendues)
            throw r.Erreur("photos", $"Attendu : exactement {PhotosAttendues} photos, une par état (avec ou sans ballon), hauteur (1 à {Hauteurs}) et couloir (1 à {Couloirs}). Le fichier en contient {photos.Count}.");
        var vues = new HashSet<(string, long, long)>();
        foreach (ObjetStrict p in photos)
        {
            string etat = p.TexteParmi("etat", Etats);
            long hauteur = Cran(p, "hauteur", 1, Hauteurs, "une hauteur de zone");
            long couloir = Cran(p, "couloir", 1, Couloirs, "un couloir de zone");
            if (!vues.Add((etat, hauteur, couloir)))
                throw p.Erreur("etat", $"La photo « {etat} », hauteur {hauteur}, couloir {couloir} est écrite deux fois. Chaque photo n'apparaît qu'une fois.");
            ObjetStrict positions = p.Objet("positions");
            for (int e = 1; e <= Emplacements; e++)
            {
                IReadOnlyList<Valeur> uv = positions.Nombres(Cle(e), 2, "u et v, en mètres, dans le repère de l'équipe");
                double u = uv[0].EnReel(), v = uv[1].EnReel();
                if (!(u >= UMin && u <= UMax && v >= VMin && v <= VMax))
                    throw positions.Erreur(Cle(e), $"Attendu : u de {Texte(UMin)} à {Texte(UMax)} et v de {Texte(VMin)} à +{Texte(VMax)}, en mètres. Le fichier contient [{uv[0].EnJson()}, {uv[1].EnJson()}].");
            }
            positions.Fermer();
            p.Brut("variantes");
            p.Fermer();
        }
    }

    private static void LireRoles(ObjetStrict roles)
    {
        for (int e = 1; e <= Emplacements; e++)
        {
            ObjetStrict emplacement = roles.Objet(Cle(e));
            foreach (string role in Roles)
            {
                ObjetStrict curseurs = emplacement.Objet(role);
                foreach (string c in Curseurs) Cran(curseurs, c, CranMin, CranMax, "un cran de curseur (3 est neutre)");
                curseurs.Fermer();
            }
            emplacement.Fermer();
        }
        roles.Fermer();
    }

    private static void LireConsignes(ObjetStrict consignes)
    {
        foreach ((string groupe, string[] cles) in GroupesDeConsignes)
        {
            ObjetStrict g = consignes.Objet(groupe);
            foreach (string cle in cles)
            {
                string chemin = groupe + "." + cle;
                if (chemin == ConsigneTypeDeRelance) g.TexteParmi(cle, TypesDeRelance);
                else if (ConsignesACran.Contains(chemin)) Cran(g, cle, CranMin, CranMax, "un cran de consigne (3 est neutre)");
                else g.Brut(cle);
            }
            g.Fermer();
        }
        foreach (string groupe in GroupesNonLus) consignes.Brut(groupe);
        consignes.Fermer();
    }

    private static long Cran(ObjetStrict o, string cle, long min, long max, string quoi)
    {
        long n = o.Entier(cle);
        if (n < min || n > max)
            throw o.Erreur(cle, $"Attendu : {quoi}, nombre entier de {min} à {max}. Le fichier contient {n}.");
        return n;
    }

    /// <summary>
    /// R88 : les réglages présents dans la tactique que le moteur ne lit pas. Forme (réponse à P14) :
    /// des chemins à points à partir de « reglages », triés, sans doublon ; un réglage à « null » n'y
    /// figure pas ; un curseur non lu figure une fois par rôle (« roles.defense.risque_passe »), quel que
    /// soit le nombre d'emplacements qui le portent ; l'emplacement 1 (gardien) est déclaré en bloc,
    /// « roles.1 », et sa position dans les photos sous « photos.positions.1 ».
    /// La tactique doit avoir été lue par <see cref="Lire"/> : sa forme n'est pas recontrôlée ici.
    /// </summary>
    public static IReadOnlyList<string> NonLus(TactiqueLue tactique, ReglagesTactiquesLus lus)
    {
        Valeur r = tactique.Reglages;
        var nonLus = new SortedSet<string>(StringComparer.Ordinal);

        // Photos : le gardien provisoire ne lit pas sa position ; les variantes arrivent à l'étape 5.
        foreach (Valeur photo in r.Chercher("photos")!.Elements)
        {
            if (!photo.Chercher("positions")!.Chercher("1")!.EstNul) nonLus.Add("photos.positions.1");
            if (!photo.Chercher("variantes")!.EstNul) nonLus.Add("photos.variantes");
        }

        // Rôles : l'emplacement 1 en bloc ; pour les autres, un curseur n'est lu que si le moteur le lit
        // et que le rôle lui donne un sens.
        Valeur roles = r.Chercher("roles")!;
        if (!roles.Chercher("1")!.EstNul) nonLus.Add("roles.1");
        for (int e = 2; e <= Emplacements; e++)
        {
            Valeur emplacement = roles.Chercher(Cle(e))!;
            foreach (string role in Roles)
                foreach (Champ c in emplacement.Chercher(role)!.Champs)
                    if (!c.Valeur.EstNul && !(lus.Curseurs.Contains(c.Nom) && ALeSensDansLeRole(c.Nom, role)))
                        nonLus.Add($"roles.{role}.{c.Nom}");
        }

        // Consignes : une par une dans les groupes connus ; un groupe non lu en bloc.
        foreach (Champ groupe in r.Chercher("consignes")!.Champs)
        {
            if (groupe.Valeur.EstNul) continue;
            if (GroupesNonLus.Contains(groupe.Nom))
            {
                nonLus.Add("consignes." + groupe.Nom);
                continue;
            }
            foreach (Champ c in groupe.Valeur.Champs)
                if (!c.Valeur.EstNul && !lus.Consignes.Contains(groupe.Nom + "." + c.Nom))
                    nonLus.Add($"consignes.{groupe.Nom}.{c.Nom}");
        }

        foreach (string cle in ReglagesNonLusDePremierNiveau)
            if (!r.Chercher(cle)!.EstNul) nonLus.Add(cle);

        return nonLus.ToArray();
    }

    /// <summary>
    /// Spécification, « Un curseur n'est lu que dans le rôle où il a un sens » : balle au pied et
    /// rayon_liberte en relance et en attaque placée ; équipe sans ballon en défense. Les cinq autres
    /// curseurs « sans le ballon, équipe en possession » sont rangés avec l'équipe en possession
    /// (proposition, À VALIDER : la spécification ne le dit pas ; sans effet à l'étape 1, qui ne les lit pas).
    /// </summary>
    private static bool ALeSensDansLeRole(string curseur, string role) =>
        role == "defense" ? CurseursEquipeSansBallon.Contains(curseur) : !CurseursEquipeSansBallon.Contains(curseur);
}
