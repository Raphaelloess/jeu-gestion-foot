namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Chantier 5, « contacts et duels » (R170 à R173) : les compteurs hors journal de la section 5 de la spécification
/// (specs/moteur-de-match/10-chantier-5-contacts-et-duels.md), (a) à (d). Des SIGNAUX, jamais des cibles : aucune règle
/// ne les lit, ils n'entrent ni dans la trame ni dans le journal, et ils se relèvent règles allumées ou éteintes, avec la
/// même mesure, pour comparer avant et après. Le compteur (e), le coût, est la durée du match : il se lit à la commande.
/// La Physique les remplit seule (JeuDeTete.cs, CourseAuBallon.cs, DuelsAuSol.cs).
/// </summary>
public sealed class CompteursDesContactsEtDuels
{
    public const string FauteDeTacle = "tacle", FauteDeDribble = "dribble", FauteAerienne = "aerienne", FauteDeRetenue = "retenue";

    /// <summary>Les types de faute, dans l'ordre d'écriture.</summary>
    public static readonly IReadOnlyList<string> TypesDeFaute = new[] { FauteDeTacle, FauteDeDribble, FauteAerienne, FauteDeRetenue };

    public const string TiersDefensif = "tiers_defensif", Milieu = "milieu", TiersOffensif = "tiers_offensif";

    /// <summary>Les zones d'une faute, vues de l'équipe du FAUTIF (son tiers défensif est celui de son but), dans l'ordre d'écriture.</summary>
    public static readonly IReadOnlyList<string> Zones = new[] { TiersDefensif, Milieu, TiersOffensif };

    /// <summary>Les règles du chantier allumées pour ce match (pour l'écriture).</summary>
    public InterrupteursDesContactsEtDuels Regles { get; set; } = InterrupteursDesContactsEtDuels.Eteints;

    // ---- (a) Têtes
    public long TetesAvecDuel { get; set; }
    public long TetesSansDuel { get; set; }
    /// <summary>La somme des hauteurs du ballon aux têtes jouées (avec ou sans duel), en mètres.</summary>
    public double SommeDesHauteurs { get; set; }
    /// <summary>
    /// R170 allumée seulement : les vols où un contact de la tête qui aurait eu lieu sous « ballon.hauteur_tete » pour
    /// tous n'a pas lieu à ce point, parce que le ballon y est au-dessus de la portée d'un joueur (compté une fois par vol).
    /// </summary>
    public long ContactsRefusesParLaPortee { get; set; }

    // ---- (b) Premier contact
    /// <summary>Les vols disputés (R108 : un joueur envoyé par chaque équipe), comptés à leur premier pas.</summary>
    public long VolsDisputes { get; set; }
    /// <summary>R171 : les envoyés dont le point devient celui du premier contact.</summary>
    public long EnvoyesDeplaces { get; set; }
    /// <summary>Parmi eux, ceux qui prennent part à un duel aérien sur ce vol.</summary>
    public long EnvoyesDeplacesEnDuel { get; set; }

    // ---- (c) Fautes
    public SortedDictionary<string, long> FautesParType { get; } = new(StringComparer.Ordinal);
    public SortedDictionary<string, long> FautesParZone { get; } = new(StringComparer.Ordinal);
    /// <summary>Les fautes commises dans la surface du fautif : le coup franc est ramené sur sa limite (aucun penalty).</summary>
    public long FautesDansLaSurface { get; set; }
    /// <summary>Les fautes par équipe du fautif (A puis B).</summary>
    public long[] FautesParEquipe { get; } = new long[2];
    /// <summary>Les duels au sol nés d'un dribble seul (R172 peut y siffler), et ceux qui contiennent un tacle (R82).</summary>
    public long DribblesSeuls { get; set; }
    public long DuelsAvecTacle { get; set; }

    // ---- (d) Duels aériens
    /// <summary>Les duels aériens (lignes « duel », sorte « aerien »), faute comprise, et ceux gagnés par A et par B.</summary>
    public long DuelsAeriens { get; set; }
    public long[] DuelsAeriensGagnes { get; } = new long[2];

    /// <summary>Une faute de plus : son type, sa zone (vue du fautif), son équipe, et si elle est commise dans la surface du fautif.</summary>
    public void NoterLaFaute(string type, string zone, bool fautifDeA, bool dansLaSurface)
    {
        FautesParType[type] = FautesParType.GetValueOrDefault(type) + 1;
        FautesParZone[zone] = FautesParZone.GetValueOrDefault(zone) + 1;
        FautesParEquipe[fautifDeA ? 0 : 1]++;
        if (dansLaSurface) FautesDansLaSurface++;
    }

    /// <summary>La zone d'un point à « u » mètres de la ligne de but du fautif, sur un terrain de « longueur » mètres : par tiers.</summary>
    public static string Zone(double u, double longueur) => u < longueur / 3.0 ? TiersDefensif : u <= 2.0 * longueur / 3.0 ? Milieu : TiersOffensif;

    /// <summary>Le préfixe des clés de ces compteurs dans les mesures d'un lot.</summary>
    public const string Prefixe = "contacts.";

    /// <summary>Tous les compteurs en nombres entiers, sous leur clé (hauteurs en centimètres) : la même liste pour l'écran d'un match et pour la somme d'un lot.</summary>
    public IEnumerable<(string Cle, long Valeur)> EnEntiers()
    {
        yield return ("regles_allumees", Regles.UneRegleAllumee ? 1 : 0);
        yield return ("regle.r170", Regles.TeteASaPortee ? 1 : 0);
        yield return ("regle.r171", Regles.PremierContactDispute ? 1 : 0);
        yield return ("regle.r172", Regles.FauteSurDribble ? 1 : 0);
        yield return ("regle.r173", Regles.FauteAerienne ? 1 : 0);
        yield return ("tetes_avec_duel", TetesAvecDuel);
        yield return ("tetes_sans_duel", TetesSansDuel);
        yield return ("hauteurs_des_tetes_cm", Jeu.Noyau.Maths.Arrondir(SommeDesHauteurs * 100.0));
        yield return ("contacts_refuses_par_la_portee", ContactsRefusesParLaPortee);
        yield return ("vols_disputes", VolsDisputes);
        yield return ("envoyes_deplaces", EnvoyesDeplaces);
        yield return ("envoyes_deplaces_en_duel", EnvoyesDeplacesEnDuel);
        foreach (string type in TypesDeFaute) yield return ("fautes." + type, FautesParType.GetValueOrDefault(type));
        foreach (string zone in Zones) yield return ("fautes_zone." + zone, FautesParZone.GetValueOrDefault(zone));
        yield return ("fautes_dans_la_surface", FautesDansLaSurface);
        yield return ("fautes_de.A", FautesParEquipe[0]);
        yield return ("fautes_de.B", FautesParEquipe[1]);
        yield return ("dribbles_seuls", DribblesSeuls);
        yield return ("duels_avec_tacle", DuelsAvecTacle);
        yield return ("duels_aeriens", DuelsAeriens);
        yield return ("duels_aeriens_gagnes.A", DuelsAeriensGagnes[0]);
        yield return ("duels_aeriens_gagnes.B", DuelsAeriensGagnes[1]);
    }
}
