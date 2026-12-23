namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Lot 12 « gardien, visée, soutien » (R186 à R192 ; spécification specs/moteur-de-match/12-lot-gardien-soutien-visee.md,
/// section 6) : les compteurs hors journal « Lot 12 » d'un match ou d'une situation. Un seul objet, que le moteur donne à
/// la Décision et à la Physique ; aucun ne change le jeu (les empreintes sont les mêmes qu'on les lise ou non).
///
/// CE QUI EST COMPTÉ ICI : ce que seul le moteur sait. (a) le gardien : tirs cadrés qu'il juge, arrêts et buts par bande
/// de distance, et les cas où il n'a pas le temps de réagir ; (b) la visée : zones, vitesses et points, la chance estimée
/// contre les buts par tranche, les non cadrés ; (c) le soutien : pas en R188, courses de R189 et de R190 (nombre, durée,
/// comment elles finissent), coéquipiers dans la surface au tir ; (d) les tirs hors surface et, à part, les tirs de
/// possessions jamais entrées dans la surface ; (e) les ballons perdus pendant une course et les tirs adverses qui suivent.
/// Ce qui se lit dans le journal (tirs, réceptions et temps à moins de 25 m du but, par numéro) est mesuré par le
/// programme specs/moteur-de-match/calculs/mesure_valeur_de_la_possession, pas ici.
/// </summary>
public sealed class CompteursDuLot12
{
    public InterrupteursDuLot12 Regles { get; set; } = InterrupteursDuLot12.Eteints;

    // ---- (a) le gardien
    /// <summary>Les bornes hautes des bandes de distance du tireur au centre du but, en mètres (la dernière bande n'en a pas) : 0-6, 6-12, 12-18, 18-25, 25 et plus. Des bornes de lecture, pas des réglages.</summary>
    public static readonly IReadOnlyList<double> BandesDeDistance = new[] { 6.0, 12.0, 18.0, 25.0 };
    public static readonly IReadOnlyList<string> NomsDesBandes = new[] { "0_6", "6_12", "12_18", "18_25", "25_et_plus" };
    public long[] CadresParBande { get; } = new long[5];
    public long[] ArretsParBande { get; } = new long[5];
    public long[] ButsParBande { get; } = new long[5];
    /// <summary>Tirs cadrés jugés par le gardien où le ballon traverse son plan avant la fin de sa réaction (t_g ≤ t_r : il n'arrête que ce qui touche son corps), et ses arrêts parmi eux.</summary>
    public long CadresSansReaction { get; set; }
    public long ArretsSansReaction { get; set; }

    public static int Bande(double distance)
    {
        int b = 0;
        while (b < BandesDeDistance.Count && distance >= BandesDeDistance[b]) b++;
        return b;
    }

    // ---- (b) la visée
    /// <summary>R187 : les zones choisies, par bande (0 : basse) puis colonne (0 : la gauche du tireur, v &lt; 0), et les vitesses (rang de la part de vitesse).</summary>
    public long[] ZonesChoisies { get; } = new long[9];
    public long[] VitessesChoisies { get; } = new long[3];
    /// <summary>R187 : le point de la zone tiré (0 à 2).</summary>
    public long[] PointsTires { get; } = new long[3];
    /// <summary>Les bornes hautes des tranches de chance estimée (la dernière n'en a pas) : moins de 0,1 ; 0,1 à 0,2 ; 0,2 à 0,4 ; 0,4 à 0,7 ; 0,7 et plus. Celles de l'audit 3.</summary>
    public static readonly IReadOnlyList<double> TranchesDeChance = new[] { 0.1, 0.2, 0.4, 0.7 };
    public static readonly IReadOnlyList<string> NomsDesTranches = new[] { "moins_de_0_1", "0_1_a_0_2", "0_2_a_0_4", "0_4_a_0_7", "0_7_et_plus" };
    public long[] TirsParTranche { get; } = new long[5];
    /// <summary>Somme des chances estimées × 1000, par tranche.</summary>
    public long[] ChancesParTranche { get; } = new long[5];
    public long[] ButsParTranche { get; } = new long[5];
    public long NonCadresACote { get; set; }
    public long NonCadresAuDessus { get; set; }

    public static int Tranche(double p)
    {
        int t = 0;
        while (t < TranchesDeChance.Count && p >= TranchesDeChance[t]) t++;
        return t;
    }

    // ---- (c) le soutien
    /// <summary>R188 : joueurs-pas où la règle a porté l'allure à 1 (elle ne l'était pas sans elle).</summary>
    public long PasEnSoutien { get; set; }
    /// <summary>R189 puis R190 (rang 0 puis 1) : courses commencées, joueurs-pas de course, et comment elles finissent : le coureur reçoit le ballon, un tir part, le ballon est perdu, autre (une passe vers un autre, la condition qui tombe).</summary>
    public long[] Courses { get; } = new long[2];
    public long[] PasDeCourse { get; } = new long[2];
    public long[] CoursesFiniesParUneReception { get; } = new long[2];
    public long[] CoursesFiniesParUnTir { get; } = new long[2];
    public long[] CoursesFiniesParUnePerte { get; } = new long[2];
    public long[] CoursesFiniesAutrement { get; } = new long[2];
    /// <summary>R189, R190 : changements de point en cours de course (un autre point plus ouvert d'au moins « placement.gain_min_demarquage »).</summary>
    public long[] ChangementsDePoint { get; } = new long[2];
    /// <summary>R190 : pas où la règle avait un joueur à envoyer mais ne s'est pas appliquée, pour l'équilibre (plus personne derrière le ballon).</summary>
    public long EntreLesLignesRetenuParLEquilibre { get; set; }
    /// <summary>Au pas de chaque frappe : les coéquipiers de champ du tireur dans la surface adverse (somme), et les tirs sans aucun.</summary>
    public long TirsComptes { get; set; }
    public long CoequipiersDansLaSurfaceAuTir { get; set; }
    public long TirsSansCoequipierDansLaSurface { get; set; }

    // ---- (d) les tirs
    /// <summary>Tirs frappés hors de la surface adverse ; et, à part, tirs de possessions où le ballon n'est jamais entré dans la surface.</summary>
    public long TirsHorsSurface { get; set; }
    public long TirsDePossessionsSansSurface { get; set; }

    // ---- (e) le prix des courses
    /// <summary>Ballons perdus pendant une course de R189 ou de R190, et, parmi eux, ceux que suit un tir adverse dans les 15 secondes.</summary>
    public long PertesPendantUneCourse { get; set; }
    public long PertesSuiviesDUnTirAdverse { get; set; }

    // ---- R191, R192
    /// <summary>R191, R192 : joueurs-pas où la place de photo a été déplacée (cran autre que 3).</summary>
    public long PlacesDecalees { get; set; }
    public long PlacesEcartees { get; set; }

    public const string Prefixe = "lot_12.";

    /// <summary>Tous les compteurs en entiers, pour le lot (clés sans préfixe).</summary>
    public IEnumerable<(string Cle, long Valeur)> EnEntiers()
    {
        yield return ("regles_allumees", Regles.UneRegleAllumee ? 1 : 0);
        foreach ((string nom, bool allumee) in Regles.Liste()) yield return ("regle." + nom.ToLowerInvariant(), allumee ? 1 : 0);
        for (int b = 0; b < NomsDesBandes.Count; b++)
        {
            yield return ("cadres." + NomsDesBandes[b], CadresParBande[b]);
            yield return ("arrets." + NomsDesBandes[b], ArretsParBande[b]);
            yield return ("buts." + NomsDesBandes[b], ButsParBande[b]);
        }
        yield return ("cadres_sans_reaction", CadresSansReaction);
        yield return ("arrets_sans_reaction", ArretsSansReaction);
        for (int z = 0; z < ZonesChoisies.Length; z++) yield return ($"zone.bande_{z / 3}.colonne_{z % 3}", ZonesChoisies[z]);
        for (int v = 0; v < VitessesChoisies.Length; v++) yield return ($"vitesse_choisie.{v}", VitessesChoisies[v]);
        for (int p = 0; p < PointsTires.Length; p++) yield return ($"point_tire.{p}", PointsTires[p]);
        for (int t = 0; t < NomsDesTranches.Count; t++)
        {
            yield return ("tirs_estimes." + NomsDesTranches[t], TirsParTranche[t]);
            yield return ("chances_pour_mille." + NomsDesTranches[t], ChancesParTranche[t]);
            yield return ("buts_estimes." + NomsDesTranches[t], ButsParTranche[t]);
        }
        yield return ("non_cadres_a_cote", NonCadresACote);
        yield return ("non_cadres_au_dessus", NonCadresAuDessus);
        yield return ("pas_en_soutien", PasEnSoutien);
        for (int r = 0; r < 2; r++)
        {
            string regle = r == 0 ? "r189" : "r190";
            yield return ($"courses.{regle}", Courses[r]);
            yield return ($"pas_de_course.{regle}", PasDeCourse[r]);
            yield return ($"courses_finies_par_une_reception.{regle}", CoursesFiniesParUneReception[r]);
            yield return ($"courses_finies_par_un_tir.{regle}", CoursesFiniesParUnTir[r]);
            yield return ($"courses_finies_par_une_perte.{regle}", CoursesFiniesParUnePerte[r]);
            yield return ($"courses_finies_autrement.{regle}", CoursesFiniesAutrement[r]);
            yield return ($"changements_de_point.{regle}", ChangementsDePoint[r]);
        }
        yield return ("entre_les_lignes_retenu_par_l_equilibre", EntreLesLignesRetenuParLEquilibre);
        yield return ("tirs_comptes", TirsComptes);
        yield return ("coequipiers_dans_la_surface_au_tir", CoequipiersDansLaSurfaceAuTir);
        yield return ("tirs_sans_coequipier_dans_la_surface", TirsSansCoequipierDansLaSurface);
        yield return ("tirs_hors_surface", TirsHorsSurface);
        yield return ("tirs_de_possessions_sans_surface", TirsDePossessionsSansSurface);
        yield return ("pertes_pendant_une_course", PertesPendantUneCourse);
        yield return ("pertes_suivies_d_un_tir_adverse", PertesSuiviesDUnTirAdverse);
        yield return ("places_decalees", PlacesDecalees);
        yield return ("places_ecartees", PlacesEcartees);
    }
}
