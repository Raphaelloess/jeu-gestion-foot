namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Lot 15 « coups de pied arrêtés et cartons » du 2026-12-23 (R202 à R211 ; spécification
/// specs/moteur-de-match/15-lot-coups-de-pied-arretes-et-cartons.md) : les interrupteurs, un par règle, hors du fichier de
/// réglages. Tous faux dans le jeu : le moteur redonne alors les empreintes d'avant le lot, au bit près. Le moteur
/// (MoteurAgents) les règle et les donne tels quels à la Décision et à la Physique.
///
/// R202, le penalty (une faute dans la surface du fautif se tire à 11 m, tout le monde dehors ; sans effet sans R135) ;
/// R203, le corner (ballon sorti derrière la ligne de but après un défenseur ou son gardien) ;
/// R204, l'arrêt au bout des bras repousse le ballon (sans effet sans R135) ;
/// R205, se placer, courir, centrer sur corner (sans effet sans R203) ;
/// R206, la tête au but : c'est R178 du lot « jeu ouvert », avec SON interrupteur (« tete_au_but »,
///       <see cref="InterrupteursDuJeuOuvert.TeteAuBut"/>) ; elle est RAPPELÉE ici par <see cref="TeteAuBut"/> pour
///       l'écriture des compteurs, pas dupliquée : cette propriété ne commande rien ;
/// R207, tirer directement un coup franc né d'une faute, à « tir.distance_max » ou moins du but (sans effet sans R133) ;
/// R208, le mur ; R209, le coup franc envoyé dans la surface ;
/// R210, le carton suit la nature de la faute (aucun tirage) ; R211, l'exclu sort (sans effet sans R210).
/// </summary>
public sealed record InterrupteursDuLot15(
    bool Penalty = false, bool Corner = false, bool ArretRepousse = false, bool PlacementSurCorner = false,
    bool CoupFrancDirect = false, bool Mur = false, bool CoupFrancDansLaSurface = false, bool Cartons = false, bool Exclusion = false)
{
    public static readonly InterrupteursDuLot15 Eteints = new();

    /// <summary>Les neuf règles propres au lot allumées (l'option --avec-lot-15 allume aussi R178, dans le lot « jeu ouvert »).</summary>
    public static readonly InterrupteursDuLot15 Allumes = new(true, true, true, true, true, true, true, true, true);

    /// <summary>R206 : le rappel de l'interrupteur de R178 (lot « jeu ouvert »), pour l'écriture seulement. Il ne commande rien.</summary>
    public bool TeteAuBut { get; init; }

    /// <summary>Les huit réglages du lot (spécification, section 4), demandés au fichier règles allumées ou non.</summary>
    public static readonly IReadOnlyList<string> ReglagesLus = new[]
    {
        "penalty.part_gauche", "penalty.part_centre", "remise.marge_surface", "remise.attente_max", "arret.part_vitesse",
        "tete_but.vitesse", "tete_but.facteur_dispersion", "mur.ecartement",
    };

    /// <summary>R205 est sans effet sans R203.</summary>
    public bool PlacementSurCornerJoue => PlacementSurCorner && Corner;

    /// <summary>R211 est sans effet sans R210.</summary>
    public bool ExclusionJoue => Exclusion && Cartons;

    /// <summary>Vrai si une règle au moins est allumée (pour l'écriture des compteurs).</summary>
    public bool UneRegleAllumee => Penalty || Corner || ArretRepousse || PlacementSurCorner || TeteAuBut || CoupFrancDirect || Mur
        || CoupFrancDansLaSurface || Cartons || Exclusion;

    /// <summary>Les règles, numéro et interrupteur, dans l'ordre.</summary>
    public IReadOnlyList<(string Nom, bool Allumee)> Liste() => new[]
    {
        ("R202", Penalty), ("R203", Corner), ("R204", ArretRepousse), ("R205", PlacementSurCorner), ("R206", TeteAuBut),
        ("R207", CoupFrancDirect), ("R208", Mur), ("R209", CoupFrancDansLaSurface), ("R210", Cartons), ("R211", Exclusion),
    };

    /// <summary>Les règles allumées, par leur numéro (« R202, R204 »), pour l'écriture des compteurs.</summary>
    public string Noms() => string.Join(", ", Liste().Where(r => r.Allumee).Select(r => r.Nom));
}

/// <summary>
/// Lot 15 : les sortes de remise et ce qui se lit sur elles, en UN SEUL exemplaire pour la Décision et la Physique
/// (spécification, R203, 3 : « une seule fonction commune, pour que Décision et Physique ne divergent pas »).
/// </summary>
public static class SortesDeRemise
{
    public const string Touche = "touche", SixMetres = "six_metres", CoupFranc = "coup_franc", CoupDEnvoi = "coup_d_envoi";

    /// <summary>R203 : le corner. R202 : le penalty. N'existent que règle allumée (ou écrits par une situation).</summary>
    public const string Corner = "corner", Penalty = "penalty";

    /// <summary>
    /// R62, R203, 3 : pas de hors-jeu sur la frappe d'une touche, d'un six mètres ni d'un corner. Règle R203 éteinte,
    /// aucune remise ne porte la sorte « corner » : ce test rend alors ce que « touche ou six mètres » rendait.
    /// </summary>
    public static bool SansHorsJeu(string? sorte) => sorte is Touche or SixMetres or Corner;
}

/// <summary>
/// Lot 15 : les huit valeurs du lot (spécification, section 4), lues et contrôlées à la mise en place, règles allumées
/// ou non (une valeur du fichier jamais demandée serait listée « non lue »). Éteint, aucune ne sert.
/// </summary>
public sealed class ReglagesDuLot15
{
    /// <summary>R202 : les parts des colonnes d'un penalty, gauche et centre DU TIREUR ; la droite est le reste.</summary>
    public double PenaltyPartGauche { get; }
    public double PenaltyPartCentre { get; }
    /// <summary>R202 : la marge derrière la ligne de la surface, en mètres.</summary>
    public double MargeSurface { get; }
    /// <summary>R202, R205, R208, R209 : le nombre de pas après lequel une remise qui attend ses joueurs part quand même.</summary>
    public long AttenteMax { get; }
    /// <summary>R204 : la part de la vitesse du tir que garde un ballon repoussé.</summary>
    public double ArretPartVitesse { get; }
    /// <summary>R206 (R178) : la vitesse d'une tête au but et le facteur de sa dispersion.</summary>
    public double TeteVitesse { get; }
    public double TeteFacteurDispersion { get; }
    /// <summary>R208 : la place d'un homme dans le mur, en mètres.</summary>
    public double MurEcartement { get; }

    public ReglagesDuLot15(LecteurDeReglages r)
    {
        PenaltyPartGauche = r.Demander("penalty.part_gauche");
        PenaltyPartCentre = r.Demander("penalty.part_centre");
        if (!(PenaltyPartGauche >= 0.0 && PenaltyPartGauche <= 1.0))
            throw LecteurDeReglages.MauvaisReglage("penalty.part_gauche", "une part de 0 à 1");
        if (!(PenaltyPartCentre >= 0.0 && PenaltyPartGauche + PenaltyPartCentre <= 1.0))
            throw LecteurDeReglages.MauvaisReglage("penalty.part_centre", "une part de 0 à 1, telle que penalty.part_gauche + penalty.part_centre ne dépasse pas 1 (la droite est le reste)");
        MargeSurface = r.Demander("remise.marge_surface");
        if (!(MargeSurface >= 0.0))
            throw LecteurDeReglages.MauvaisReglage("remise.marge_surface", "une distance en mètres, positive ou nulle");
        double attente = r.Demander("remise.attente_max");
        double delai = r.Demander("remise.delai");
        if (!(attente >= delai && attente <= 1e9 && attente == (long)attente))
            throw LecteurDeReglages.MauvaisReglage("remise.attente_max", "un nombre entier de pas, au moins égal à remise.delai");
        AttenteMax = (long)attente;
        ArretPartVitesse = r.Demander("arret.part_vitesse");
        if (!(ArretPartVitesse >= 0.0 && ArretPartVitesse <= 1.0))
            throw LecteurDeReglages.MauvaisReglage("arret.part_vitesse", "une part de 0 à 1 de la vitesse du tir");
        TeteVitesse = r.Demander("tete_but.vitesse");
        if (!(TeteVitesse > 0.0))
            throw LecteurDeReglages.MauvaisReglage("tete_but.vitesse", "une vitesse en mètres par seconde, plus grande que 0");
        TeteFacteurDispersion = r.Demander("tete_but.facteur_dispersion");
        if (!(TeteFacteurDispersion >= 1.0))
            throw LecteurDeReglages.MauvaisReglage("tete_but.facteur_dispersion", "un facteur d'au moins 1 (1 : une tête aussi précise qu'un tir du pied)");
        MurEcartement = r.Demander("mur.ecartement");
        if (!(MurEcartement > 0.0))
            throw LecteurDeReglages.MauvaisReglage("mur.ecartement", "une distance en mètres, plus grande que 0");
    }
}

/// <summary>Lot 15 : les distances des Lois du jeu que le lot emploie. Des constantes nommées, pas des réglages (spécification, section 4).</summary>
public static class LoisDuJeu
{
    /// <summary>Le point de penalty, à 11 m de la ligne de but ; la distance à tenir sur un coup franc ou un penalty, 9,15 m ; la surface de but, 5,5 m.</summary>
    public const double DistanceDuPenalty = 11.0, DistanceATenir = 9.15, SurfaceDeBut = 5.5;
}
