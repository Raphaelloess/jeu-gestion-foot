namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Lot 15 « coups de pied arrêtés et cartons » (R202 à R211 ; spécification
/// specs/moteur-de-match/15-lot-coups-de-pied-arretes-et-cartons.md, section 5) : les compteurs hors journal « Lot 15 »
/// d'un match ou d'une situation. Un seul objet, que le moteur donne à la Décision et à la Physique ; aucun ne change le
/// jeu (les empreintes sont les mêmes qu'on les lise ou non). Des signaux, jamais des cibles.
///
/// COMPTÉS AUSSI LOT ÉTEINT (marqués * dans la spécification : ils disent d'abord ce que les règles trouveront) :
/// (a)* les fautes commises dans la surface du fautif ; (b)* les fautes par cas de R210 (occasion nette, de dos, attaque
/// prometteuse, le reste), calculés comme la règle les lirait ; (c)* les sorties derrière la ligne de but selon le dernier
/// joueur à avoir touché le ballon (attaquant ; défenseur, avec la nature de son contact ; gardien ; personne) ; (d)* les
/// arrêts à Δ ≤ r0 (dans les bras) et au-delà (au bout des bras), R135 allumée ; (h)* les passes choisies vers un
/// partenaire à moins de 1 m de la limite du hors-jeu, et les partenaires écartés des options parce qu'ils sont hors-jeu.
/// COMPTÉS RÈGLE ALLUMÉE : (a) les penaltys tirés (colonne, côté du gardien, but, arrêt, à côté) ; (b) les cartons ;
/// (d) la suite d'un ballon repoussé ; (e) les corners ; (f) les têtes au but ; (g) les coups francs à 35 m ou moins ;
/// (i) les pas joués à dix, les joueurs l'un sur l'autre à la frappe d'un penalty ou d'un corner.
/// </summary>
public sealed class CompteursDuLot15
{
    public InterrupteursDuLot15 Regles { get; set; } = InterrupteursDuLot15.Eteints;

    // ---- (a) fautes dans la surface, penaltys
    /// <summary>(a)* : toutes les fautes ; celles commises dans la surface du fautif (lignes comprises).</summary>
    public long Fautes { get; set; }
    public long FautesDansLaSurface { get; set; }
    /// <summary>Penaltys accordés (R202) ; frappés ; par colonne du tireur (gauche, centre, droite) ; buts, arrêts (captés ou repoussés), à côté (non cadrés) ; fin de période avant la frappe.</summary>
    public long PenaltysAccordes { get; set; }
    public long PenaltysTires { get; set; }
    public long[] PenaltysParColonne { get; } = new long[3];
    public long PenaltysMarques { get; set; }
    public long PenaltysArretes { get; set; }
    public long PenaltysACote { get; set; }
    /// <summary>Le gardien sur penalty : ballon hors de ses bras, bon côté ou mauvais ; ballon au centre, parti du côté du ballon ou de l'autre.</summary>
    public long PenaltysBonCote { get; set; }
    public long PenaltysMauvaisCote { get; set; }
    public long PenaltysAuCentre { get; set; }

    // ---- (b) fautes par cas de R210, cartons
    public const int Cas = 4;
    public const int CasOccasionNette = 0, CasDeDos = 1, CasAttaquePrometteuse = 2, CasReste = 3;
    public static readonly IReadOnlyList<string> NomsDesCas = new[] { "occasion_nette", "par_derriere", "attaque_prometteuse", "reste" };
    /// <summary>(b)* : les fautes par cas (le premier rempli, dans l'ordre de la règle), calculé règle allumée ou non.</summary>
    public long[] FautesParCas { get; } = new long[Cas];
    /// <summary>Les fautes d'occasion nette qui donnent (ou donneraient) un penalty : jaune au lieu de rouge.</summary>
    public long OccasionsNettesDansLaSurface { get; set; }
    public long Jaunes { get; set; }
    public long DeuxiemesJaunes { get; set; }
    public long RougesDirects { get; set; }
    /// <summary>Jaunes et rouges (directs ou par deuxième jaune) par équipe : rang 0 pour A, 1 pour B.</summary>
    public long[] JaunesParEquipe { get; } = new long[2];
    public long[] RougesParEquipe { get; } = new long[2];

    // ---- (c) sorties derrière la ligne de but (hors but), selon le dernier toucheur
    public const int Toucheurs = 4;
    public const int ToucheurAttaquant = 0, ToucheurDefenseur = 1, ToucheurGardien = 2, ToucheurAucun = 3;
    public long[] SortiesDeButPar { get; } = new long[Toucheurs];
    /// <summary>Pour un défenseur de champ : la nature de son dernier contact (rangs de <see cref="NomsDesContacts"/>).</summary>
    public const int Contacts = 6;
    public const int ContactTete = 0, ContactControleRate = 1, ContactContre = 2, ContactFrappe = 3, ContactTacle = 4, ContactAutre = 5;
    public static readonly IReadOnlyList<string> NomsDesContacts = new[] { "tete", "controle_rate", "tir_contre", "frappe", "tacle", "autre" };
    public long[] SortiesDuDefenseurPar { get; } = new long[Contacts];
    /// <summary>Corners accordés (R203), joués (remise frappée), par équipe (rang 0 : A, 1 : B) ; six mètres joués.</summary>
    public long CornersAccordes { get; set; }
    public long[] CornersParEquipe { get; } = new long[2];
    public long CornersJoues { get; set; }

    // ---- (d) arrêts dans les bras et au bout des bras ; suite d'un ballon repoussé
    public long ArretsDansLesBras { get; set; }
    public long ArretsAuBoutDesBras { get; set; }
    /// <summary>Somme de e × 1000 (e = (Δ − r0) / (C − r0)) des arrêts au bout des bras.</summary>
    public long SommeDesE { get; set; }
    public long Repousses { get; set; }
    /// <summary>Après un ballon repoussé : sorti derrière la ligne (corner si R203), repris par l'équipe qui tirait, par celle qui défendait, touche ou autre fin ; but dans les 5 s.</summary>
    public long RepoussesEnCorner { get; set; }
    public long RepoussesReprisParLAttaque { get; set; }
    public long RepoussesReprisParLaDefense { get; set; }
    public long RepoussesAutres { get; set; }
    public long ButsApresRepousse { get; set; }

    // ---- (e) corners (R205)
    /// <summary>Corners frappés d'un centre vers un point (P1 à P5) ; d'une passe (aucun point possible, ou R205 éteinte).</summary>
    public long[] CornersParPoint { get; } = new long[5];
    public long CornersEnPasse { get; set; }
    /// <summary>Corners partis à « remise.attente_max » (quelqu'un n'était pas en place).</summary>
    public long CornersPartisALAttente { get; set; }
    /// <summary>Le premier contact d'un corner centré : attaque, défense, gardien, personne (sortie, fin de période).</summary>
    public long[] PremierContactDuCorner { get; } = new long[4];
    public const int ContactAttaque = 0, ContactDefense = 1, ContactGardien = 2, ContactPersonne = 3;
    /// <summary>Le premier contact est disputé (une ligne « duel » aérien).</summary>
    public long CornersDisputes { get; set; }
    /// <summary>Un tir (tête au but comprise) au premier contact ; un tir, un but de l'équipe qui tire le corner dans les 10 s ; ballon obtenu par la défense dans les 10 s.</summary>
    public long CornersAvecTirAuPremierContact { get; set; }
    public long CornersAvecTir { get; set; }
    public long CornersAvecBut { get; set; }
    public long CornersRecuperesParLaDefense { get; set; }

    // ---- (f) têtes au but (R206)
    public long TetesJugees { get; set; }
    public long TetesAuBut { get; set; }
    public long SommeDesDistancesDesTetes { get; set; }
    public long TetesCadrees { get; set; }
    public long ButsDeLaTete { get; set; }
    /// <summary>Têtes au but selon l'origine du ballon : corner, coup franc, jeu.</summary>
    public long[] TetesAuButParOrigine { get; } = new long[3];
    public const int OrigineCorner = 0, OrigineCoupFranc = 1, OrigineJeu = 2;

    // ---- (g) coups francs à 35 m ou moins du but (nés d'une faute)
    public long CoupsFrancsProches { get; set; }
    public long CoupsFrancsTires { get; set; }
    public long CoupsFrancsCentres { get; set; }
    public long CoupsFrancsPasses { get; set; }
    /// <summary>Coups francs à 45 m ou moins (faute ou hors-jeu) : joués d'un centre dans la surface (R209).</summary>
    public long CoupsFrancsLointainsCentres { get; set; }
    /// <summary>Murs posés (R208) ; somme de leurs tailles.</summary>
    public long Murs { get; set; }
    public long SommeDesTaillesDesMurs { get; set; }
    /// <summary>Tirs de coup franc : contrés (par le mur ou un autre joueur), passés par-dessus le mur, passés à côté ; cadrés ; buts par bande de distance (moins de 20, 20 à 25, 25 à 30, 30 m et plus).</summary>
    public long TirsDeCoupFrancContres { get; set; }
    public long TirsDeCoupFrancParDessus { get; set; }
    public long TirsDeCoupFrancACote { get; set; }
    public long TirsDeCoupFrancCadres { get; set; }
    public const int BandesDeCoupFranc = 4;
    public long[] TirsDeCoupFrancParBande { get; } = new long[BandesDeCoupFranc];
    public long[] ButsDeCoupFrancParBande { get; } = new long[BandesDeCoupFranc];
    public static int BandeDeCoupFranc(double distance) => distance < 20.0 ? 0 : distance < 25.0 ? 1 : distance < 30.0 ? 2 : 3;

    // ---- (h) hors-jeu
    /// <summary>(h)* : passes choisies (au sol ou lobées) ; celles dont le partenaire visé est à moins de 1 m de la limite du hors-jeu ; partenaires vus écartés des options parce qu'ils sont en position de hors-jeu (un par décision et par partenaire).</summary>
    public long PassesChoisies { get; set; }
    public long PassesPresDeLaLimite { get; set; }
    public long PartenairesEcartesPourHorsJeu { get; set; }
    public const double PresDeLaLimite = 1.0;

    // ---- (i) à dix ; joueurs l'un sur l'autre
    /// <summary>Pas de ballon en jeu où une équipe au moins a un joueur exclu ; joueurs sortis (R211).</summary>
    public long PasJouesADix { get; set; }
    public long JoueursSortis { get; set; }
    /// <summary>À la frappe d'un penalty ou d'un corner : les paires de joueurs à moins de 0,5 m l'un de l'autre (mur exclu) ; les remises ainsi regardées.</summary>
    public long RemisesRegardees { get; set; }
    public long PairesLUnSurLAutre { get; set; }
    public const double LUnSurLAutre = 0.5;
    /// <summary>Penaltys frappés avec un joueur (hors tireur et gardien) dans la surface : doit rester à zéro (test de sens 3).</summary>
    public long PenaltysAvecUnJoueurDansLaSurface { get; set; }
    /// <summary>Penaltys tirés après « remise.attente_max » pas d'attente, des joueurs n'ayant pas pu se placer (garde-fou hors spécification).</summary>
    public long PenaltysPartisALAttente { get; set; }

    /// <summary>Le rang d'une équipe dans les tableaux par équipe.</summary>
    public static int Rang(string equipe) => equipe == "A" ? 0 : 1;

    /// <summary>Le préfixe des clés de ces compteurs dans le détail d'un lot (le même que RenduDuLotDifferencie.PrefixeDuLot15 ; un test les compare).</summary>
    public const string Prefixe = "lot_15.";

    private static readonly string[] NomsDesToucheurs = { "attaquant", "defenseur", "gardien", "aucun" };
    private static readonly string[] NomsDesColonnes = { "gauche", "centre", "droite" };
    private static readonly string[] NomsDesPremiersContacts = { "attaque", "defense", "gardien", "personne" };
    private static readonly string[] NomsDesOrigines = { "corner", "coup_franc", "jeu" };

    /// <summary>Tous les compteurs en entiers, pour le lot (clés sans préfixe).</summary>
    public IEnumerable<(string Cle, long Valeur)> EnEntiers()
    {
        yield return ("regles_allumees", Regles.UneRegleAllumee ? 1 : 0);
        foreach ((string nom, bool allumee) in Regles.Liste()) yield return ("regle." + nom.ToLowerInvariant(), allumee ? 1 : 0);
        yield return ("fautes", Fautes);
        yield return ("fautes_dans_la_surface", FautesDansLaSurface);
        yield return ("penaltys.accordes", PenaltysAccordes);
        yield return ("penaltys.tires", PenaltysTires);
        for (int k = 0; k < 3; k++) yield return ("penaltys.colonne." + NomsDesColonnes[k], PenaltysParColonne[k]);
        yield return ("penaltys.marques", PenaltysMarques);
        yield return ("penaltys.arretes", PenaltysArretes);
        yield return ("penaltys.a_cote", PenaltysACote);
        yield return ("penaltys.bon_cote", PenaltysBonCote);
        yield return ("penaltys.mauvais_cote", PenaltysMauvaisCote);
        yield return ("penaltys.au_centre", PenaltysAuCentre);
        yield return ("penaltys.avec_un_joueur_dans_la_surface", PenaltysAvecUnJoueurDansLaSurface);
        yield return ("penaltys.partis_a_l_attente", PenaltysPartisALAttente);
        for (int k = 0; k < Cas; k++) yield return ("fautes_par_cas." + NomsDesCas[k], FautesParCas[k]);
        yield return ("occasions_nettes_dans_la_surface", OccasionsNettesDansLaSurface);
        yield return ("cartons.jaunes", Jaunes);
        yield return ("cartons.deuxiemes_jaunes", DeuxiemesJaunes);
        yield return ("cartons.rouges_directs", RougesDirects);
        yield return ("jaunes.a", JaunesParEquipe[0]);
        yield return ("jaunes.b", JaunesParEquipe[1]);
        yield return ("rouges.a", RougesParEquipe[0]);
        yield return ("rouges.b", RougesParEquipe[1]);
        for (int k = 0; k < Toucheurs; k++) yield return ("sorties_de_but." + NomsDesToucheurs[k], SortiesDeButPar[k]);
        for (int k = 0; k < Contacts; k++) yield return ("sorties_du_defenseur." + NomsDesContacts[k], SortiesDuDefenseurPar[k]);
        yield return ("corners.accordes", CornersAccordes);
        yield return ("corners.a", CornersParEquipe[0]);
        yield return ("corners.b", CornersParEquipe[1]);
        yield return ("corners.joues", CornersJoues);
        yield return ("arrets.dans_les_bras", ArretsDansLesBras);
        yield return ("arrets.au_bout_des_bras", ArretsAuBoutDesBras);
        yield return ("arrets.somme_des_e", SommeDesE);
        yield return ("repousses", Repousses);
        yield return ("repousses.en_corner", RepoussesEnCorner);
        yield return ("repousses.repris_par_l_attaque", RepoussesReprisParLAttaque);
        yield return ("repousses.repris_par_la_defense", RepoussesReprisParLaDefense);
        yield return ("repousses.autres", RepoussesAutres);
        yield return ("repousses.buts", ButsApresRepousse);
        for (int k = 0; k < 5; k++) yield return ("corners.point." + (k + 1), CornersParPoint[k]);
        yield return ("corners.en_passe", CornersEnPasse);
        yield return ("corners.partis_a_l_attente", CornersPartisALAttente);
        for (int k = 0; k < 4; k++) yield return ("corners.premier_contact." + NomsDesPremiersContacts[k], PremierContactDuCorner[k]);
        yield return ("corners.disputes", CornersDisputes);
        yield return ("corners.tir_au_premier_contact", CornersAvecTirAuPremierContact);
        yield return ("corners.avec_tir", CornersAvecTir);
        yield return ("corners.avec_but", CornersAvecBut);
        yield return ("corners.recuperes", CornersRecuperesParLaDefense);
        yield return ("tetes.jugees", TetesJugees);
        yield return ("tetes.au_but", TetesAuBut);
        yield return ("tetes.distance_cm", SommeDesDistancesDesTetes);
        yield return ("tetes.cadrees", TetesCadrees);
        yield return ("tetes.buts", ButsDeLaTete);
        for (int k = 0; k < 3; k++) yield return ("tetes.origine." + NomsDesOrigines[k], TetesAuButParOrigine[k]);
        yield return ("coups_francs.proches", CoupsFrancsProches);
        yield return ("coups_francs.tires", CoupsFrancsTires);
        yield return ("coups_francs.centres", CoupsFrancsCentres);
        yield return ("coups_francs.passes", CoupsFrancsPasses);
        yield return ("coups_francs.lointains_centres", CoupsFrancsLointainsCentres);
        yield return ("murs", Murs);
        yield return ("murs.taille", SommeDesTaillesDesMurs);
        yield return ("cf_tirs.contres", TirsDeCoupFrancContres);
        yield return ("cf_tirs.par_dessus", TirsDeCoupFrancParDessus);
        yield return ("cf_tirs.a_cote", TirsDeCoupFrancACote);
        yield return ("cf_tirs.cadres", TirsDeCoupFrancCadres);
        for (int k = 0; k < BandesDeCoupFranc; k++)
        {
            yield return ("cf_tirs.bande." + k, TirsDeCoupFrancParBande[k]);
            yield return ("cf_buts.bande." + k, ButsDeCoupFrancParBande[k]);
        }
        yield return ("passes.choisies", PassesChoisies);
        yield return ("passes.pres_de_la_limite", PassesPresDeLaLimite);
        yield return ("passes.partenaires_ecartes", PartenairesEcartesPourHorsJeu);
        yield return ("dix.pas", PasJouesADix);
        yield return ("dix.sortis", JoueursSortis);
        yield return ("remises.regardees", RemisesRegardees);
        yield return ("remises.paires", PairesLUnSurLAutre);
    }
}
