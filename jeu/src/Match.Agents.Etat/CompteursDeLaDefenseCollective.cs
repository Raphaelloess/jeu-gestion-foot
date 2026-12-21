namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Chantier 4 (R149 à R157) : les compteurs hors journal « Défense collective », section 5 de la spécification
/// (specs/moteur-de-match/07-chantier-4-defense-collective.md), (a) à (g). Des signaux, jamais des cibles : ils disent si
/// la chaîne « la ligne ne recule pas, le porteur traverse, personne n'est dans le triangle au tir » est la bonne.
/// Ils se relèvent règles allumées ou éteintes, avec la même mesure, pour comparer avant et après. Rien ici ne change un
/// match : aucune règle ne les lit, ils n'entrent ni dans la trame ni dans le journal.
/// La Décision compte (b), (c) et les pas en « engagement » de (d) ; la Physique compte (a), les tacles de (d), (e) et (g).
/// Le compteur (f) est celui de R115 (CompteursDeLaDesignation) ; (h), la durée de calcul, est la durée du lot.
/// </summary>
public sealed class CompteursDeLaDefenseCollective
{
    /// <summary>(a) : la distance au centre du but (m) en deçà de laquelle un tir est « de 12 m ou moins » (les bandes 0-6 et 6-12 du chantier 2). Une borne de mesure, pas un réglage.</summary>
    public const double DistanceDesTirsProches = 12.0;

    /// <summary>(a) : la fenêtre « les 3 dernières secondes », en pas (10 pas par seconde). Une borne de mesure, pas un réglage.</summary>
    public const int PasDeLaFenetre = 30;

    /// <summary>(a) : « un défenseur à 2 m ou moins du tireur au tir ». Une borne de mesure, pas un réglage.</summary>
    public const double DistanceDuDefenseurProche = 2.0;

    /// <summary>Les règles du chantier allumées pour ce match (pour l'écriture).</summary>
    public InterrupteursDeLaDefenseCollective Regles { get; set; } = InterrupteursDeLaDefenseCollective.Eteints;

    /// <summary>« axe.distance_danger », donnée par la Décision à la Physique pour ranger les tacles « en zone » (d). 0 : pas de zone.</summary>
    public double DistanceDeDanger { get; set; }

    // ---- (a) Les tirs de 12 m ou moins.
    public long Tirs { get; set; }
    public long TirsProches { get; set; }
    /// <summary>Somme, sur les tirs proches, des mètres parcourus ballon au pied par le tireur dans les 3 s d'avant.</summary>
    public double MetresConduitsAvantLeTir { get; set; }
    public long TirsProchesAvecUnDefenseurProche { get; set; }
    public long TaclesTentesAvantLeTir { get; set; }
    public long TirsProchesApresUnTacle { get; set; }
    public long ConduitesArreteesAvantLeTir { get; set; }
    public long DefenseursDansLeTriangle { get; set; }
    public long TirsProchesAvecUnDefenseurDansLeTriangle { get; set; }

    // ---- (b) La ligne.
    public long EntreesEnZone { get; set; }
    /// <summary>Somme des écarts u_P − u moyen de la ligne (positions réelles) à l'entrée du porteur dans la zone ; positif : la ligne est entre lui et le but.</summary>
    public double SommeDesEcartsALEntree { get; set; }
    /// <summary>Entrées où le porteur est plus bas que tous les membres de la ligne : il l'a déjà passée.</summary>
    public long EntreesLignePassee { get; set; }
    /// <summary>Équipes-pas : une équipe sans ballon, ballon tenu par un adversaire de champ, en jeu, avec une ligne et un meneur.</summary>
    public long PasAvecUnPorteurEtUneLigne { get; set; }
    /// <summary>Parmi eux, ceux où R151 baisse la ligne (u_M' &lt; u_M) ; règle éteinte : ceux où elle la baisserait.</summary>
    public long PasOuLaLigneBaisse { get; set; }
    public long PasOuLePorteurEstLibre { get; set; }
    public long BasculesLibrePresse { get; set; }
    public long PorteursPassantLaLigne { get; set; }

    // ---- (c) La zone.
    public long PasEnZone { get; set; }
    public long MenacesVues { get; set; }
    public long MenacesPrises { get; set; }
    public long MenacesSansPreneur { get; set; }
    public long ChangementsDePreneur { get; set; }
    public long PasEnZoneAvecUnDesigne { get; set; }
    public long PasSansCouvreur { get; set; }

    // ---- (d) Engagements.
    public long PasEnEngagement { get; set; }
    public long TaclesTentesEnZone { get; set; }
    public long TaclesGagnesEnZone { get; set; }
    public long TaclesTentesHorsZone { get; set; }
    public long TaclesGagnesHorsZone { get; set; }

    // ---- (e) Corps qui bloquent.
    public long ConduitesArretees { get; set; }
    /// <summary>Pas où le porteur, sans conduite en cours, est retenu par un corps (R155) : comptés à part des conduites arrêtées.</summary>
    public long PasRetenusSansConduite { get; set; }
    /// <summary>Ce que le porteur fait à sa décision suivante : dribble, passe, tir, conduite, temporisation, perte.</summary>
    public SortedDictionary<string, long> ApresLArret { get; } = new(StringComparer.Ordinal);

    // ---- (g) Le gardien.
    public long TirsAvecUneCibleDuGardien { get; set; }
    public double SommeDesVDeLaCibleDuGardien { get; set; }
    public long CiblesDuGardienHorsDesPoteaux { get; set; }

    public void NoterApresLArret(string suite) => ApresLArret[suite] = ApresLArret.GetValueOrDefault(suite) + 1;

    /// <summary>Le préfixe des clés de ces compteurs dans les mesures d'un lot.</summary>
    public const string Prefixe = "defense_collective.";

    /// <summary>
    /// Tous les compteurs en nombres entiers, sous leur clé (les longueurs en centimètres) : la même liste pour l'écran
    /// d'un match et pour la somme d'un lot.
    /// </summary>
    public IEnumerable<(string Cle, long Valeur)> EnEntiers()
    {
        static long Cm(double metres) => Jeu.Noyau.Maths.Arrondir(metres * 100.0);
        yield return ("regles_allumees", Regles.UneRegleAllumee ? 1 : 0);
        yield return ("tirs", Tirs);
        yield return ("tirs_proches", TirsProches);
        yield return ("metres_conduits_cm", Cm(MetresConduitsAvantLeTir));
        yield return ("tirs_proches_defenseur_proche", TirsProchesAvecUnDefenseurProche);
        yield return ("tacles_avant_le_tir", TaclesTentesAvantLeTir);
        yield return ("tirs_proches_apres_un_tacle", TirsProchesApresUnTacle);
        yield return ("conduites_arretees_avant_le_tir", ConduitesArreteesAvantLeTir);
        yield return ("defenseurs_dans_le_triangle", DefenseursDansLeTriangle);
        yield return ("tirs_proches_triangle_occupe", TirsProchesAvecUnDefenseurDansLeTriangle);
        yield return ("entrees_en_zone", EntreesEnZone);
        yield return ("ecarts_a_l_entree_cm", Cm(SommeDesEcartsALEntree));
        yield return ("entrees_ligne_passee", EntreesLignePassee);
        yield return ("pas_avec_porteur_et_ligne", PasAvecUnPorteurEtUneLigne);
        yield return ("pas_ligne_baisse", PasOuLaLigneBaisse);
        yield return ("pas_porteur_libre", PasOuLePorteurEstLibre);
        yield return ("bascules_libre_presse", BasculesLibrePresse);
        yield return ("porteurs_passant_la_ligne", PorteursPassantLaLigne);
        yield return ("pas_en_zone", PasEnZone);
        yield return ("menaces_vues", MenacesVues);
        yield return ("menaces_prises", MenacesPrises);
        yield return ("menaces_sans_preneur", MenacesSansPreneur);
        yield return ("changements_de_preneur", ChangementsDePreneur);
        yield return ("pas_en_zone_avec_un_designe", PasEnZoneAvecUnDesigne);
        yield return ("pas_sans_couvreur", PasSansCouvreur);
        yield return ("pas_en_engagement", PasEnEngagement);
        yield return ("tacles_en_zone", TaclesTentesEnZone);
        yield return ("tacles_gagnes_en_zone", TaclesGagnesEnZone);
        yield return ("tacles_hors_zone", TaclesTentesHorsZone);
        yield return ("tacles_gagnes_hors_zone", TaclesGagnesHorsZone);
        yield return ("conduites_arretees", ConduitesArretees);
        yield return ("pas_retenus_sans_conduite", PasRetenusSansConduite);
        foreach ((string suite, long fois) in ApresLArret) yield return ("apres_l_arret." + suite, fois);
        yield return ("tirs_avec_cible_du_gardien", TirsAvecUneCibleDuGardien);
        yield return ("v_cible_du_gardien_cm", Cm(SommeDesVDeLaCibleDuGardien));
        yield return ("cibles_du_gardien_hors_poteaux", CiblesDuGardienHorsDesPoteaux);
    }
}
