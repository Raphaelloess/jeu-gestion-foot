namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Lot de corrections du diagnostic (R158 à R163) : les compteurs hors journal de la section 5 de la spécification
/// (specs/moteur-de-match/08-lot-de-corrections-du-diagnostic.md), (a) à (d). Des SIGNAUX, jamais des cibles : aucune
/// règle ne les lit, ils n'entrent ni dans la trame ni dans le journal, et ils se relèvent règles allumées ou éteintes,
/// avec la même mesure, pour comparer avant et après.
/// (a) dit QUELLE CAUSE fait changer le défenseur désigné sur un même porteur : c'est lui qui se relève avant d'allumer
/// R161 (la cause des échanges entre centraux n'avait pas pu être isolée par le diagnostic).
/// La Décision compte (a) et le début de (b) ; la Physique compte la fin de (b), (c) et (d). Les hauteurs au
/// franchissement, les hauteurs visées et l'avancée du gardien au tir sont déjà dans les compteurs du chantier 2
/// (CompteursDuTirEtDuGardien) : le rapport les relit là.
/// </summary>
public sealed class CompteursDesCorrectionsDuDiagnostic
{
    // ---- (a) Les causes d'un changement de désigné (même porteur, d'un joueur à un autre). Une seule cause par
    // changement, cherchée dans cet ordre ; les quatre premières sont celles que R161 garde, les quatre suivantes
    // n'existent que R161 éteinte.
    public const string CauseC = "cas_c", CauseDepasse = "depasse", CauseR123 = "r123", CauseMieuxPlace = "mieux_place",
        CauseR119 = "r119", CauseRangPerdu = "rang_perdu", CauseCasE = "cas_e", CauseDevanceDePeu = "devance_de_peu",
        CauseEnVol = "en_vol", CauseAutre = "autre";

    /// <summary>Les causes, dans l'ordre d'écriture, avec leur nom en clair.</summary>
    public static readonly IReadOnlyList<(string Cle, string Nom)> Causes = new[]
    {
        (CauseC, "(c) il ne peut plus être désigné"),
        (CauseDepasse, "dépassé"),
        (CauseR123, "R123 (trop loin de sa ligne)"),
        (CauseMieuxPlace, "un autre nettement mieux placé"),
        (CauseR119, "R119 (plus couvert)"),
        (CauseRangPerdu, "rang perdu (période)"),
        (CauseCasE, "cas (e) (rang perdu entre deux périodes)"),
        (CauseDevanceDePeu, "devancé de moins d'une période (période)"),
        (CauseEnVol, "pendant une passe (R126)"),
        (CauseAutre, "autre"),
    };

    /// <summary>(a) : « en 10 pas ou moins ». Une borne de mesure, pas un réglage.</summary>
    public const int PasDUnEchangeRapide = 10;

    /// <summary>(b) : « un défenseur à 2 m ou moins du tireur ». Une borne de mesure, pas un réglage.</summary>
    public const double DistanceDuDefenseurProche = 2.0;

    /// <summary>(b) : les bornes hautes (exclues) des tranches de la distance du défenseur de champ le plus proche du tireur, en mètres ; la dernière tranche est « au-delà ».</summary>
    public static readonly IReadOnlyList<double> TranchesDuDefenseur = new[] { 2.0, 4.0, 6.0, 8.0 };

    /// <summary>(c) : les bornes hautes (exclues) des bandes de distance au but du tireur, en mètres (celles du lot différencié) ; la dernière bande est « au-delà ».</summary>
    public static readonly IReadOnlyList<double> BandesDeDistance = new[] { 6.0, 12.0, 18.0, 25.0 };

    /// <summary>Les règles du lot allumées pour ce match (pour l'écriture).</summary>
    public InterrupteursDesCorrectionsDuDiagnostic Regles { get; set; } = InterrupteursDesCorrectionsDuDiagnostic.Eteints;

    // ---- (a)
    public SortedDictionary<string, long> ChangementsParCause { get; } = new(StringComparer.Ordinal);
    /// <summary>Parmi les changements, ceux où le désigné quitté était dépassé (quelle que soit la cause retenue).</summary>
    public long ChangementsDUnDepasse { get; set; }
    /// <summary>Parmi ceux-là, ceux où le NOUVEAU désigné est lui-même dépassé (un dépassé remplace un dépassé).</summary>
    public long ChangementsDUnDepasseVersUnDepasse { get; set; }
    /// <summary>Changements entre deux membres voisins de la ligne défensive alors que le quitté était désigné depuis 10 pas ou moins.</summary>
    public long EchangesRapidesEntreVoisins { get; set; }
    /// <summary>Tous les changements entre deux membres voisins de la ligne.</summary>
    public long ChangementsEntreVoisins { get; set; }
    /// <summary>
    /// Pas où, hors zone de danger et pour un même porteur, la hauteur de ligne que R123 lit bascule parce que le porteur
    /// passe de libre à pressé ou l'inverse (R151). Toujours 0 quand R161 est allumée (R123 lit alors la ligne tenue).
    /// </summary>
    public long BasculesDeLaLigneDeR123 { get; set; }

    // ---- (b)
    /// <summary>Équipes-pas où la condition de R160 est vraie (porteur libre, à 16,5 m + « ligne.ecart_recul » ou moins de la ligne de but).</summary>
    public long PasAvecUnPorteurLibrePresDeLaSurface { get; set; }
    public long DesignationsDeRang3 { get; set; }
    /// <summary>Porteurs libres près de la surface qui cessent de l'être (un défenseur arrive à « pression.rayon »), et la somme de leur distance à la ligne de but à ce pas.</summary>
    public long PorteursFermes { get; set; }
    public double SommeDesDistancesALaFermeture { get; set; }
    /// <summary>Parmi eux, ceux qui sont déjà dans la surface (16,5 m ou moins).</summary>
    public long PorteursFermesDansLaSurface { get; set; }
    public long Tirs { get; set; }
    public long[] DefenseurLePlusProcheAuTir { get; } = new long[TranchesDuDefenseur.Count + 1];
    public long TirsAvecUnDefenseurProche { get; set; }

    // ---- (c)
    public long NonCadresAuDessus { get; set; }
    public long NonCadres { get; set; }
    public long[] TirsEstimesParBande { get; } = new long[BandesDeDistance.Count + 1];
    public double[] SommeDesPEstimes { get; } = new double[BandesDeDistance.Count + 1];
    public double[] SommeDesPExacts { get; } = new double[BandesDeDistance.Count + 1];

    // ---- (d)
    public long LecturesBonnes { get; set; }
    public long LecturesMauvaises { get; set; }
    public long ArretsSurBonneLecture { get; set; }
    public long ArretsSurMauvaiseLecture { get; set; }
    /// <summary>Tirs cadrés jugés par le gardien sans lecture (R162 éteinte, ou ballon qui vient sur lui), et leurs arrêts.</summary>
    public long TirsJugesSansLecture { get; set; }
    public long ArretsSansLecture { get; set; }

    public void NoterLeChangement(string cause) => ChangementsParCause[cause] = ChangementsParCause.GetValueOrDefault(cause) + 1;

    public static int Tranche(IReadOnlyList<double> bornes, double x)
    {
        int t = 0;
        while (t < bornes.Count && x >= bornes[t]) t++;
        return t;
    }

    /// <summary>Le préfixe des clés de ces compteurs dans les mesures d'un lot.</summary>
    public const string Prefixe = "corrections.";

    /// <summary>Tous les compteurs en nombres entiers, sous leur clé (longueurs en centimètres, probabilités en millionièmes) : la même liste pour l'écran d'un match et pour la somme d'un lot.</summary>
    public IEnumerable<(string Cle, long Valeur)> EnEntiers()
    {
        static long Cm(double metres) => Jeu.Noyau.Maths.Arrondir(metres * 100.0);
        static long Millioniemes(double p) => Jeu.Noyau.Maths.Arrondir(p * 1_000_000.0);
        yield return ("regles_allumees", Regles.UneRegleAllumee ? 1 : 0);
        yield return ("sortie_gardee", Regles.SortieGardee ? 1 : 0);
        foreach ((string cle, _) in Causes) yield return ("changements." + cle, ChangementsParCause.GetValueOrDefault(cle));
        yield return ("changements_d_un_depasse", ChangementsDUnDepasse);
        yield return ("changements_d_un_depasse_vers_un_depasse", ChangementsDUnDepasseVersUnDepasse);
        yield return ("changements_entre_voisins", ChangementsEntreVoisins);
        yield return ("echanges_rapides_entre_voisins", EchangesRapidesEntreVoisins);
        yield return ("bascules_de_la_ligne_de_r123", BasculesDeLaLigneDeR123);
        yield return ("pas_porteur_libre_pres_de_la_surface", PasAvecUnPorteurLibrePresDeLaSurface);
        yield return ("designations_de_rang_3", DesignationsDeRang3);
        yield return ("porteurs_fermes", PorteursFermes);
        yield return ("distances_a_la_fermeture_cm", Cm(SommeDesDistancesALaFermeture));
        yield return ("porteurs_fermes_dans_la_surface", PorteursFermesDansLaSurface);
        yield return ("tirs", Tirs);
        for (int t = 0; t < DefenseurLePlusProcheAuTir.Length; t++) yield return ($"defenseur_au_tir_tranche_{t}", DefenseurLePlusProcheAuTir[t]);
        yield return ("tirs_defenseur_proche", TirsAvecUnDefenseurProche);
        yield return ("non_cadres", NonCadres);
        yield return ("non_cadres_au_dessus", NonCadresAuDessus);
        for (int b = 0; b < TirsEstimesParBande.Length; b++)
        {
            yield return ($"tirs_estimes_bande_{b}", TirsEstimesParBande[b]);
            yield return ($"p_estime_bande_{b}_millioniemes", Millioniemes(SommeDesPEstimes[b]));
            yield return ($"p_exact_bande_{b}_millioniemes", Millioniemes(SommeDesPExacts[b]));
        }
        yield return ("lectures_bonnes", LecturesBonnes);
        yield return ("lectures_mauvaises", LecturesMauvaises);
        yield return ("arrets_bonne_lecture", ArretsSurBonneLecture);
        yield return ("arrets_mauvaise_lecture", ArretsSurMauvaiseLecture);
        yield return ("tirs_juges_sans_lecture", TirsJugesSansLecture);
        yield return ("arrets_sans_lecture", ArretsSansLecture);
    }
}
