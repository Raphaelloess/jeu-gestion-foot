using Jeu.Match.Agents.Etat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// TIRER DE LOIN, FAUTE DE MIEUX (spécification des étapes 1 et 2, R113, 2026-12-13, avec les précisions de lecture de
/// `design-technique`). À un pas de décision du porteur où le tir est évalué (R40 : le ballon à « tir.distance_max » ou
/// moins du centre du but adverse), si les quatre conditions suivantes sont vraies sur l'état du pas, il retient le tir,
/// quelle que soit la note des autres options (exception à R49, comme R50) :
/// - (a) il a le temps : sa pression (R35) vaut exactement 0 ;
/// - (b) il ne peut plus avancer : la conduite vers le centre du but adverse (R44, première direction) a une fermeture fD
///   strictement positive ; si R44 l'a écartée (son point D sort du terrain), (b) est fausse (proposition de lecture) ;
/// - (c) il n'a personne à servir devant : aucune passe au sol évaluée (partenaire vu, pas hors-jeu : R33, R37) dont le
///   point D est strictement plus près du centre du but adverse que le porteur n'a une ligne ouverte (f = 0) ;
/// - (d) il y croit : p0 > « bornes.probabilite_min » (borne exclue), p0 étant la réussite estimée de R40 sans les termes
///   de pression et de cône et sans bornage.
///
/// POURQUOI : la carte de valeur provisoire (R34) ne lit que la distance au but ; garder le ballon à 20 m y « vaut » trois
/// fois un tir, même devant un bloc fermé : le moteur ne tirait jamais de loin. R113 est une règle locale qui tombera le
/// jour où la carte lira la défense. Comportement réel : le tir hors de la surface est un choix de repli, plus rare et bien
/// moins efficace que le tir dans la surface (fiche recherche/tactique/06, S1 : 31,7 % des tirs, 4,2 % de buts contre
/// 14,7 %), qui vient quand l'espace devant le tireur est libre et la surface encombrée (S4, S5) ; et un tireur tire aussi
/// quand un défenseur est sur la trajectoire, il n'attend pas un tir parfaitement ouvert (fiche 08, sujet 6). Fiabilité :
/// bonne pour les chiffres, faible pour les causes. Sans source : « il tire à chaque fois », le seuil de (d), les deux
/// distances de (a) et (b). Aucun chiffre n'est visé.
///
/// HASARD : aucun tirage nouveau. Les notes et leur bruit (R48) sont calculés comme d'habitude, dans le même ordre, puis
/// R113 passe devant. CE QUE R113 NE LIT PAS : le score, le temps restant, le poste, le curseur de rôle « tir » (il
/// n'agit que par la note de R41). La consigne « dernier_tiers.tirs_de_loin » et l'attribut « tir » agissent par p0 ;
/// R133 allumée (chantier 2), ce n'est plus vrai de la consigne : elle ne touche que la note du tir (R133, 7), que R113
/// contourne ; p0 est alors la chance du modèle du tir sans contre, où l'attribut « tir » agit par la dispersion.
/// R104 (la lecture d'un défenseur) ne connaît pas R113 : c'est voulu par la spécification.
///
/// LE JOURNAL : avec R113 allumée, tout geste TIRER de la Décision porte le paramètre « repli » (« oui » : retenu par
/// R113 ; « non » : retenu par sa note), que la Physique recopie dans la ligne « tir » (champ « repli », « non » pour un
/// tir forcé par une situation).
///
/// POUR L'ÉTEINDRE : <see cref="SansTirDeRepli"/> (tests), ou le nom « tir_de_repli » dans la clé « regles_eteintes »
/// d'une situation. Éteinte, ni la règle ni le paramètre « repli » n'existent : le moteur redonne les empreintes d'avant
/// R113, au bit près.
/// </summary>
public sealed partial class DecisionDesJoueurs
{
    /// <summary>
    /// Tests et situations seulement (R113, interrupteur de non-régression) : vrai, le porteur ne tire jamais « faute de
    /// mieux », et le geste TIRER ne porte pas de « repli ». Hors du fichier de réglages ; le jeu ne le règle jamais
    /// (MoteurAgents.SansTirDeRepli).
    /// </summary>
    public bool SansTirDeRepli { get; init; }

    /// <summary>
    /// R113 : vrai si les quatre conditions sont vraies à cette décision. « details » : au même rang que chaque option, la
    /// gêne lue (fD de la conduite, f de la passe au sol), tirée de la même évaluation : rien n'est recalculé.
    /// </summary>
    private bool TirDeRepli(Scene s, List<NoteDOption> options, List<DetailDOption> details)
    {
        if (SansTirDeRepli || s.Gardien) return false;
        // Le tir n'est pas évalué (au-delà de « tir.distance_max », remise en jeu : R50) : pas de R113.
        if (!options.Exists(o => o.Option == OptionTir)) return false;
        // (a) Il a le temps : « vaut 0 » est une égalité exacte, la somme de R35 n'ayant aucun terme négatif.
        if (s.Pression != 0.0) return false;
        // (b) Il ne peut plus avancer : la conduite vers le but est fermée (fD > 0) ; écartée par R44, (b) est fausse.
        int conduite = options.FindIndex(o => o.Option == OptionConduiteBut);
        if (conduite < 0 || !(details[conduite].Fermeture is double fd && fd > 0.0)) return false;
        // (c) Personne à servir devant : une passe au sol vers un point D plus près du but que lui, à ligne ouverte, l'en empêche.
        double dbut = Distance(s.U, s.V, _longueur, 0.0);
        for (int i = 0; i < options.Count; i++)
            if (options[i].Option == OptionPasseAuSol && Distance(options[i].U, options[i].V, _longueur, 0.0) < dbut && details[i].Fermeture == 0.0)
                return false;
        // (d) Il y croit : p0 au-dessus du plancher, borne exclue. R133 allumée (chantier 2) : p0 est la chance du modèle du
        // tir sans contre, pour le meilleur des candidats de R134 (R134 éteinte : le point de R42, à pleine force). La
        // pression est nulle ici (condition (a)) : le facteur E de la photo est déjà celui « à pression nulle ».
        // R187 (lot 12, éteinte dans le jeu) : la même lecture sur les zones, la plus grande moyenne sans contre.
        if (ViseeParZoneLue) return (double)ZoneDuTir(s).SommeSansContre / _modeleDuTir.UniteDesZones > _p.ProbabiliteMin;
        if (TirEtGardien.ChanceDuTirUnique) return (double)ViseeDuTir(s).SommeSansContre / _modeleDuTir.UniteDesSommes > _p.ProbabiliteMin;
        return ReussiteSansLaDefense(s) > _p.ProbabiliteMin;
    }

    /// <summary>
    /// R113 (d) : p0 = « tir.reussite_base » − k × dbut − « tir.perte_angle » × (1 − θ / « tir.angle_plein ») +
    /// « tir.gain_technique » × (n(tir) − 0,5), k et θ étant ceux de R40 et R41 : la réussite estimée du tir sans les termes
    /// de pression et de cône, et sans bornage. Calculée à part : la note du tir de R40 garde son expression, au bit près.
    /// </summary>
    private double ReussiteSansLaDefense(Scene s)
    {
        double dbut = Distance(s.U, s.V, _longueur, 0.0);
        double k = _p.TirPerteParMetre * (1.0 - TactiqueDeLEquipe.S(s.Equipe.Tactique.Consigne("dernier_tiers", "tirs_de_loin")) * _p.TirPartTirsDeLoin);
        double theta = AngleDuBut(s.U, s.V);
        if (theta > _p.TirAnglePlein) theta = _p.TirAnglePlein;
        return _p.TirReussiteBase - k * dbut - _p.TirPerteAngle * (1.0 - theta / _p.TirAnglePlein) + _p.TirGainTechnique * (N(s, "tir") - 0.5);
    }

    /// <summary>
    /// R133, R134 (chantier 2) : la visée du tir de ce porteur sur la photo du pas, avec sa somme (R133) et la plus grande
    /// somme sans contre. R134 allumée : le meilleur des candidats (largeurs × hauteurs × vitesses). Éteinte : le point de
    /// R42, à pleine force. Le modèle garde la dernière réponse : la note, R113 et le geste lisent le même calcul.
    /// </summary>
    private ViseeDuTir ViseeDuTir(Scene s) => TirEtGardien.ChoixDeLaVisee
        ? _modeleDuTir.ChoisirLaVisee(s.Photo, s.Porteur)
        : _modeleDuTir.ViseeImposee(s.Photo, s.Porteur, Y(s.Sens, s.VDuTir), _p.TirHauteurVisee);

    /// <summary>
    /// R133 : la chance du tir, somme entière des nœuds de la grille rapportée à 10¹⁰ (10¹⁵ avec R158 ou R162 : arrêt estimé ou lu) ; non bornée (celui qui appelle borne).
    /// R187 (lot 12, éteinte dans le jeu) : la moyenne des chances des trois points de la zone choisie (la somme de la zone sur 3 × l'unité).
    /// </summary>
    private double ChanceDuTir(Scene s) => ViseeParZoneLue
        ? (double)ZoneDuTir(s).Somme / _modeleDuTir.UniteDesZones
        : (double)ViseeDuTir(s).Somme / _modeleDuTir.UniteDesSommes;

    /// <summary>
    /// R133, 7 : s(tirs_de_loin) × « tir.bonus_tirs_de_loin » × borner((dbut − 16,5) / (« tir.distance_max » − 16,5), 0, 1) :
    /// aucun effet dans la surface, effet plein à « tir.distance_max ».
    /// </summary>
    private double PreferenceDesTirsDeLoin(Scene s, double dbut) =>
        TactiqueDeLEquipe.S(s.Equipe.Tactique.Consigne("dernier_tiers", "tirs_de_loin")) * _note.TirBonusTirsDeLoin
        * Maths.Borner((dbut - ModeleDuTir.ProfondeurDeLaSurface) / (_p.TirDistanceMax - ModeleDuTir.ProfondeurDeLaSurface), 0.0, 1.0);

    /// <summary>
    /// R42 : le geste TIRER, « vise_but » = [y ; h], y dans le repère du terrain, comme dans le journal. Avec R113 allumée,
    /// il porte aussi « repli » (« oui » ou « non »), que la Physique recopie dans la ligne « tir » ; éteinte, rien de plus.
    /// Chantier 2 : R134 allumée, le point et la vitesse sont ceux du candidat choisi, NON ARRONDIS (la Physique doit
    /// refaire exactement le calcul du porteur) ; R133 allumée, le geste porte « p_estime », la chance que le porteur donne
    /// à ce tir, que la Physique recopie dans la ligne « tir » sans en tirer aucun effet.
    /// R187 (lot 12, éteinte dans le jeu) : le point est l'un des trois de la zone choisie, tiré ICI dans le flux
    /// « decision » (le tir est retenu : tous les bruits des notes sont déjà tirés) ; « pointDeZone » : le point imposé par
    /// une situation (aucun tirage). « p_estime » est alors la moyenne de la zone. La Physique ne change pas.
    /// </summary>
    private Geste GesteTirer(Scene s, bool repli, Hasard? flux, int? pointDeZone = null)
    {
        var champs = new List<Champ>();
        if (ViseeParZoneLue)
        {
            ModeleDuTir.ZoneDuTir zone = ZoneDuTir(s);
            int point = PointDeLaZone(flux, pointDeZone);
            champs.Add(new Champ(ListeDActions.ParametreViseBut, Point(zone.ViseY(point), zone.ViseH)));
            champs.Add(new Champ(ListeDActions.ParametreVitesse, Valeur.Reel(zone.Vitesse)));
            // Compteur (b) du lot 12, hors journal.
            CompteursDuLot12.ZonesChoisies[zone.Bande * ModeleDuTir.ColonnesDeZone + zone.Colonne]++;
            CompteursDuLot12.VitessesChoisies[zone.RangDeLaVitesse]++;
            CompteursDuLot12.PointsTires[point]++;
        }
        else if (TirEtGardien.ChoixDeLaVisee)
        {
            ViseeDuTir visee = ViseeDuTir(s);
            champs.Add(new Champ(ListeDActions.ParametreViseBut, Point(visee.ViseY, visee.ViseH)));
            champs.Add(new Champ(ListeDActions.ParametreVitesse, Valeur.Reel(visee.Vitesse)));
        }
        else champs.Add(new Champ(ListeDActions.ParametreViseBut, Point(Y(s.Sens, s.VDuTir), _p.TirHauteurVisee)));
        if (!SansTirDeRepli) champs.Add(new Champ(ListeDActions.ParametreRepli, Valeur.De(repli ? ListeDActions.RepliOui : ListeDActions.RepliNon)));
        if (TirEtGardien.ChanceDuTirUnique) champs.Add(new Champ(ListeDActions.ParametrePEstime, Valeur.Reel(BornerP(ChanceDuTir(s)))));
        return new Geste("TIRER", Valeur.Objet(champs));
    }

    /// <summary>
    /// Situations de test seulement (S83, chantier 2) : un TIRER forcé dont le fichier laisse « vise_but » à null. Le
    /// tireur choisit alors sa visée comme s'il avait retenu le tir lui-même (R134 : le meilleur candidat ; éteinte : le
    /// point de R42), avec le « p_estime » de R133 si elle est allumée. Ce que le fichier écrit par ailleurs reste : une
    /// « vitesse » ou un « pied_du_tir » non nuls, l'erreur et ses tirages. Jamais dans un match.
    /// R187, 7 : le paramètre « point_de_zone » (0 à 2) dit le point de la zone ; absent, 1 (le milieu), sans tirage. Il
    /// n'est pas recopié dans le geste : la Physique ne le connaît pas.
    /// </summary>
    public Geste TirForceAViseeChoisie(PhotoDeLInstant photo, JoueurVu tireur, Geste impose)
    {
        int pointDeZone = impose.Parametres.Chercher(ListeDActions.ParametrePointDeZone) is { EstNul: false } ecrit
            ? (int)ecrit.EnEntier()
            : ListeDActions.PointDeZoneParDefaut;
        Geste choisi = GesteTirer(Regarder(photo, tireur), repli: false, flux: null, pointDeZone);
        var duFichier = impose.Parametres.Champs.Where(c => c.Nom != ListeDActions.ParametreViseBut && c.Nom != ListeDActions.ParametrePointDeZone && !c.Valeur.EstNul).ToList();
        var champs = choisi.Parametres.Champs.Where(c => c.Nom != ListeDActions.ParametreRepli && duFichier.All(f => f.Nom != c.Nom)).Concat(duFichier);
        return new Geste(impose.Nom, Valeur.Objet(champs), impose.Erreur, impose.Tirages);
    }
}
