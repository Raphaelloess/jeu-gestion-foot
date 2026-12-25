using Jeu.Match.Agents.Etat;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// Les valeurs de réglage que lisent la décision du porteur (R31 à R50), la cible du gardien provisoire
/// (R68) et sa relance (R71), tâche 1.4c1. Aucune n'est écrite dans le code : elles viennent de
/// donnees/reglages/agents.json, et sont toutes demandées ici, avant l'en-tête du journal.
/// </summary>
public sealed class ReglagesDuPorteur
{
    /// <summary>Les noms demandés, dans l'ordre de la spécification.</summary>
    public static readonly IReadOnlyList<string> Lus = new[]
    {
        "bornes.probabilite_min", "bornes.probabilite_max", "controle.delai", "decision.periode",
        "vision.portee_plancher", "vision.portee_etendue", "vision.options_plancher", "vision.options_etendue",
        "valeur.max", "valeur.portee", "valeur.plancher", "pression.rayon",
        "decision.poids_risque", "decision.part_risque", "decision.bonus_longueur", "decision.distance_pivot",
        "decision.bruit", "decision.bruit_pression",
        "passe.reussite_base", "passe.perte_par_metre", "passe.perte_ligne", "passe.perte_pression", "passe.gain_technique",
        "passe.marge_ligne", "passe.vitesse_estimee", "passe.lobee_distance_min", "passe.lobee_reussite_base",
        "passe.lobee_perte_par_metre", "passe.lobee_perte_reception", "passe.rayon_reception",
        "tir.distance_max", "tir.reussite_base", "tir.perte_par_metre", "tir.part_tirs_de_loin", "tir.perte_angle",
        "tir.angle_plein", "tir.perte_pression", "tir.perte_cone", "tir.cone_plein", "tir.gain_technique", "tir.valeur",
        "tir.cout_echec", "tir.bonus_role", "tir.marge_poteau", "tir.hauteur_visee",
        "tir.part_decision", "centre.largeur_min", "centre.hauteur_min", "centre.distance_but", "centre.reussite_base", "centre.gain_partenaire",
        "centre.perte_adversaire", "centre.rayon_zone", "centre.bonus_role",
        "conduite.distance", "conduite.angle_lateral", "conduite.perte_fermeture", "conduite.perte_pression",
        "conduite.espace_libre", "conduite.bonus_role",
        "temporisation.perte_pression", "temporisation.usure", "temporisation.delai_usure", "degagement.pression_min", "degagement.note",
        "gardien_provisoire.avancee", "gardien_provisoire.allure", "gardien_provisoire.delai_relance", "gardien_provisoire.niveau",
        // Tâche 2.2f (sous R38, « La ligne lue au temps ») : la trajectoire prévue de la passe (R12, R52) et le temps
        // d'accès des adversaires (R57) ; toutes sont déjà lues et contrôlées par la Physique, sauf « passe.marge_ligne ».
        "ballon.roulement_base", "ballon.roulement_par_vitesse", "ballon.air", "passe.vitesse_arrivee", "passe.vitesse_max",
        "controle.rayon_surpris", "gardien_provisoire.vitesse", "gardien_provisoire.acceleration",
    };

    public double ProbabiliteMin { get; }
    public double ProbabiliteMax { get; }
    public long ControleDelai { get; }
    public long Periode { get; }
    public double VisionPorteePlancher { get; }
    public double VisionPorteeEtendue { get; }
    public double VisionOptionsPlancher { get; }
    public double VisionOptionsEtendue { get; }
    public double ValeurMax { get; }
    public double ValeurPortee { get; }
    public double ValeurPlancher { get; }
    public double PressionRayon { get; }
    public double PoidsRisque { get; }
    public double PartRisque { get; }
    public double BonusLongueur { get; }
    public double DistancePivot { get; }
    public double Bruit { get; }
    public double BruitPression { get; }
    public double TirPartDecision { get; }
    public double PasseReussiteBase { get; }
    public double PassePerteParMetre { get; }
    public double PassePerteLigne { get; }
    public double PassePertePression { get; }
    public double PasseGainTechnique { get; }
    /// <summary>Tâche 2.2f : le retard sur le ballon, en secondes, au-delà duquel un adversaire ne ferme plus une ligne de passe au sol.</summary>
    public double MargeLigne { get; }
    public double PasseVitesseEstimee { get; }
    public double LobeeDistanceMin { get; }
    public double LobeeReussiteBase { get; }
    public double LobeePerteParMetre { get; }
    public double LobeePerteReception { get; }
    public double RayonReception { get; }
    public double TirDistanceMax { get; }
    public double TirReussiteBase { get; }
    public double TirPerteParMetre { get; }
    public double TirPartTirsDeLoin { get; }
    public double TirPerteAngle { get; }
    public double TirAnglePlein { get; }
    public double TirPertePression { get; }
    public double TirPerteCone { get; }
    public double TirConePlein { get; }
    public double TirGainTechnique { get; }
    public double TirValeur { get; }
    public double TirCoutEchec { get; }
    public double TirBonusRole { get; }
    public double TirMargePoteau { get; }
    public double TirHauteurVisee { get; }
    public double CentreLargeurMin { get; }
    public double CentreHauteurMin { get; }
    public double CentreDistanceBut { get; }
    public double CentreReussiteBase { get; }
    public double CentreGainPartenaire { get; }
    public double CentrePerteAdversaire { get; }
    public double CentreRayonZone { get; }
    public double CentreBonusRole { get; }
    public double ConduiteDistance { get; }
    public double ConduiteAngleLateral { get; }
    public double ConduitePerteFermeture { get; }
    public double ConduitePertePression { get; }
    public double ConduiteEspaceLibre { get; }
    public double ConduiteBonusRole { get; }
    public double TemporisationPertePression { get; }
    /// <summary>Usure de la temporisation (sous R45) : perte de note par seconde de possession au-delà du délai.</summary>
    public double TemporisationUsure { get; }
    /// <summary>Usure de la temporisation (sous R45) : pas de possession sans usure, comptés depuis l'obtention (précision sous R31).</summary>
    public long TemporisationDelaiUsure { get; }
    public double DegagementPressionMin { get; }
    public double DegagementNote { get; }
    public double GardienAvancee { get; }
    public double GardienAllure { get; }
    public long GardienDelaiRelance { get; }
    public double GardienNiveau { get; }
    /// <summary>Tâche 2.2f : R12 et R52, le même calcul que la Physique (un seul exemplaire, dans l'État).</summary>
    public RoulementDuBallon Roulement { get; }
    public double PasseVitesseArrivee { get; }
    public double PasseVitesseMax { get; }
    public double ControleRayonSurpris { get; }
    public double GardienVitesse { get; }
    public double GardienAcceleration { get; }

    public ReglagesDuPorteur(LecteurDeReglages r)
    {
        ProbabiliteMin = r.Demander("bornes.probabilite_min");
        ProbabiliteMax = r.Demander("bornes.probabilite_max");
        ControleDelai = EnPas(r, "controle.delai", 0);
        Periode = EnPas(r, "decision.periode", 1);
        VisionPorteePlancher = r.Demander("vision.portee_plancher");
        VisionPorteeEtendue = r.Demander("vision.portee_etendue");
        VisionOptionsPlancher = r.Demander("vision.options_plancher");
        VisionOptionsEtendue = r.Demander("vision.options_etendue");
        ValeurMax = r.Demander("valeur.max");
        ValeurPortee = Positif(r, "valeur.portee", "la valeur d'un lieu se mesure par une distance divisée par cette portée");
        ValeurPlancher = r.Demander("valeur.plancher");
        // « pression.rayon » et « gardien_provisoire.niveau » sont contrôlés par la Physique, qui les lit aussi : un seul message.
        PressionRayon = r.Demander("pression.rayon");
        PoidsRisque = r.Demander("decision.poids_risque");
        PartRisque = r.Demander("decision.part_risque");
        BonusLongueur = r.Demander("decision.bonus_longueur");
        DistancePivot = Positif(r, "decision.distance_pivot", "le bonus de longueur d'une passe divise par cette distance");
        Bruit = r.Demander("decision.bruit");
        BruitPression = r.Demander("decision.bruit_pression");
        TirPartDecision = r.Demander("tir.part_decision");
        PasseReussiteBase = r.Demander("passe.reussite_base");
        PassePerteParMetre = r.Demander("passe.perte_par_metre");
        PassePerteLigne = r.Demander("passe.perte_ligne");
        PassePertePression = r.Demander("passe.perte_pression");
        PasseGainTechnique = r.Demander("passe.gain_technique");
        // Tâche 2.2f : la fermeture divise le retard par cette marge ; au-delà d'une seconde, elle n'aurait plus de sens (spécification, sous R38).
        MargeLigne = r.Demander("passe.marge_ligne");
        if (!(MargeLigne > 0.0 && MargeLigne <= 1.0))
            throw Mauvais("passe.marge_ligne", "un nombre de secondes plus grand que 0 et au plus 1 : la fermeture d'une ligne de passe divise le retard de l'adversaire par cette marge");
        PasseVitesseEstimee = Positif(r, "passe.vitesse_estimee", "le point visé d'une passe divise par cette vitesse");
        LobeeDistanceMin = r.Demander("passe.lobee_distance_min");
        LobeeReussiteBase = r.Demander("passe.lobee_reussite_base");
        LobeePerteParMetre = r.Demander("passe.lobee_perte_par_metre");
        LobeePerteReception = r.Demander("passe.lobee_perte_reception");
        RayonReception = Positif(r, "passe.rayon_reception", "la gêne à la réception d'une passe lobée divise par ce rayon");
        TirDistanceMax = r.Demander("tir.distance_max");
        TirReussiteBase = r.Demander("tir.reussite_base");
        TirPerteParMetre = r.Demander("tir.perte_par_metre");
        TirPartTirsDeLoin = r.Demander("tir.part_tirs_de_loin");
        TirPerteAngle = r.Demander("tir.perte_angle");
        TirAnglePlein = Positif(r, "tir.angle_plein", "la perte d'angle d'un tir divise par cet angle");
        TirPertePression = r.Demander("tir.perte_pression");
        TirPerteCone = r.Demander("tir.perte_cone");
        TirConePlein = Positif(r, "tir.cone_plein", "l'encombrement du cône de tir divise par ce nombre");
        TirGainTechnique = r.Demander("tir.gain_technique");
        TirValeur = r.Demander("tir.valeur");
        TirCoutEchec = r.Demander("tir.cout_echec");
        TirBonusRole = r.Demander("tir.bonus_role");
        TirMargePoteau = r.Demander("tir.marge_poteau");
        TirHauteurVisee = r.Demander("tir.hauteur_visee");
        CentreLargeurMin = r.Demander("centre.largeur_min");
        CentreHauteurMin = r.Demander("centre.hauteur_min");
        CentreDistanceBut = r.Demander("centre.distance_but");
        CentreReussiteBase = r.Demander("centre.reussite_base");
        CentreGainPartenaire = r.Demander("centre.gain_partenaire");
        CentrePerteAdversaire = r.Demander("centre.perte_adversaire");
        CentreRayonZone = r.Demander("centre.rayon_zone");
        CentreBonusRole = r.Demander("centre.bonus_role");
        ConduiteDistance = r.Demander("conduite.distance");
        ConduiteAngleLateral = r.Demander("conduite.angle_lateral");
        ConduitePerteFermeture = r.Demander("conduite.perte_fermeture");
        ConduitePertePression = r.Demander("conduite.perte_pression");
        ConduiteEspaceLibre = Positif(r, "conduite.espace_libre", "la fermeture d'une conduite divise par cet espace");
        ConduiteBonusRole = r.Demander("conduite.bonus_role");
        TemporisationPertePression = r.Demander("temporisation.perte_pression");
        // Usure de la temporisation (sous R45, 2026-12-12) : plage de la spécification, 0 à 0,05 ; 0 éteint la règle.
        TemporisationUsure = r.Demander("temporisation.usure");
        if (!(TemporisationUsure >= 0.0 && double.IsFinite(TemporisationUsure)))
            throw Mauvais("temporisation.usure", "une perte de note par seconde, positive ou nulle (0 éteint l'usure)");
        TemporisationDelaiUsure = EnPas(r, "temporisation.delai_usure", 0);
        DegagementPressionMin = r.Demander("degagement.pression_min");
        DegagementNote = r.Demander("degagement.note");
        GardienAvancee = r.Demander("gardien_provisoire.avancee");
        GardienAllure = r.Demander("gardien_provisoire.allure");
        if (!(GardienAllure >= 0.0 && GardienAllure <= 1.0))
            throw Mauvais("gardien_provisoire.allure", "une allure de 0 à 1 (une part de la vitesse maximale)");
        GardienDelaiRelance = EnPas(r, "gardien_provisoire.delai_relance", 0);
        GardienNiveau = r.Demander("gardien_provisoire.niveau");
        // Tâche 2.2f : demandées en dernier ; la Physique, qui les lit aussi, les contrôle (un seul message, le sien).
        Roulement = new RoulementDuBallon(r.Demander("ballon.roulement_base"), r.Demander("ballon.roulement_par_vitesse"), r.Demander("ballon.air"),
            DecisionDesJoueurs.DureeDuPas);
        PasseVitesseArrivee = r.Demander("passe.vitesse_arrivee");
        PasseVitesseMax = r.Demander("passe.vitesse_max");
        ControleRayonSurpris = r.Demander("controle.rayon_surpris");
        GardienVitesse = r.Demander("gardien_provisoire.vitesse");
        GardienAcceleration = r.Demander("gardien_provisoire.acceleration");
    }

    private static double Positif(LecteurDeReglages r, string nom, string pourquoi)
    {
        double v = r.Demander(nom);
        if (!(v > 0.0)) throw Mauvais(nom, "un nombre plus grand que zéro : " + pourquoi);
        return v;
    }

    private static long EnPas(LecteurDeReglages r, string nom, long min)
    {
        double v = r.Demander(nom);
        if (!(v >= min && v <= 1000000000.0 && v == (long)v)) throw Mauvais(nom, $"un nombre entier de pas, au moins {min}");
        return (long)v;
    }

    private static Exception Mauvais(string nom, string attendu) => LecteurDeReglages.MauvaisReglage(nom, attendu);
}
