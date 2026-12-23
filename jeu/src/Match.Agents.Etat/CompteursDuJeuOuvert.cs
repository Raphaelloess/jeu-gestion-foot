namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Lot « jeu ouvert » (R174 à R185 ; spécification specs/moteur-de-match/11-lot-jeu-ouvert.md, section 5) : les compteurs
/// hors journal « Jeu ouvert » d'un match ou d'une situation. Un seul objet, que le moteur donne à la Décision et à la
/// Physique ; aucun ne change le jeu (les empreintes sont les mêmes qu'on les lise ou non).
///
/// CE QUI EST COMPTÉ ICI : ce que seul le moteur sait (ce qu'une règle a lu, prévu ou changé). Ce qui se lit dans le
/// journal (ballons reçus par joueur, couloirs, conduites longues, tirs par joueur, fautes par équipe, durée) est mesuré
/// par le programme specs/moteur-de-match/calculs/mesure_valeur_de_la_possession, pas ici.
/// </summary>
public sealed class CompteursDuJeuOuvert
{
    public InterrupteursDuJeuOuvert Regles { get; set; } = InterrupteursDuJeuOuvert.Eteints;

    // ---- (c) R174, le duel d'accueil
    /// <summary>Duels d'accueil calculés (un par receveur et par lieu lus, hors mémoire).</summary>
    public long AccueilsCalcules { get; set; }
    /// <summary>Parmi eux, ceux où Π donne un presseur au lieu.</summary>
    public long AccueilsAvecPresseur { get; set; }
    /// <summary>Parmi eux, ceux où un tacle est prévu avant la première décision du receveur (g1 &lt; 1).</summary>
    public long AccueilsAvecTaclePrevu { get; set; }
    /// <summary>Parmi eux, ceux où le tacle est prévu dès le contrôle (g0 &lt; 1).</summary>
    public long AccueilsAvecTacleAuControle { get; set; }
    /// <summary>Passes au sol CHOISIES dont le receveur était prévu disputé (g1 &lt; 1), et les autres.</summary>
    public long PassesChoisiesDisputees { get; set; }
    public long PassesChoisiesLibres { get; set; }

    // ---- R175, l'espace qui vaut
    /// <summary>Courses libres lues avec la règle (hors mémoire).</summary>
    public long CoursesLues { get; set; }
    /// <summary>Parmi elles, celles où la course le long de la ligne vaut plus que la course vers le but.</summary>
    public long CoursesDAileRetenues { get; set; }
    /// <summary>Parmi elles, celles que la règle d'avant ramenait à zéro (arrivée au-delà de « tir.distance_max ») et qui valent maintenant le terrain gagné.</summary>
    public long CoursesHorsDePortee { get; set; }

    // ---- (d) R176, la suite du choc
    /// <summary>Conduites prévues arrêtées par un corps (R155) sans tacle avant, dont la prévision a continué.</summary>
    public long ChocsPrevus { get; set; }
    /// <summary>Parmi elles, celles où un tacle est prévu dans les pas ajoutés.</summary>
    public long ChocsPrevusAvecTacle { get; set; }

    // ---- (e) R177, le centre vers un partenaire
    public long CentresEvalues { get; set; }
    public long CentresSansCandidat { get; set; }
    public long CentresChoisis { get; set; }
    /// <summary>Somme, sur les centres évalués, du nombre de candidats (partenaires dans la surface, en jeu, vus).</summary>
    public long CandidatsDesCentres { get; set; }
    /// <summary>Somme, sur les centres choisis, de p × 1000 (pour la moyenne prévue).</summary>
    public long ReussitePrevueDesCentresChoisis { get; set; }

    // ---- R179, les appels dans la surface
    /// <summary>Pas où la règle a posé au moins un appel, et somme des joueurs envoyés.</summary>
    public long PasAvecAppels { get; set; }
    public long JoueursEnAppel { get; set; }

    // ---- (f) R180 à R184
    /// <summary>R180 : pas où un désigné qui retarde a eu son allure plafonnée.</summary>
    public long RetardsRalentis { get; set; }
    /// <summary>R181 : désignations du cas 1 (porteur que personne ne tient) et du cas 2 (relais au contact).</summary>
    public long DesignationsDuSuivant { get; set; }
    public long RelaisAuContact { get; set; }
    /// <summary>R182 : décisions de tacle que la règle change (elle tacle là où l'ancien test attendait ; elle attend là où il taclait).</summary>
    public long TaclesEnPlus { get; set; }
    public long TaclesEnMoins { get; set; }
    /// <summary>R183 : duels où la chance de faute a été multipliée par ρ ; ρ &gt; 1 ; ρ &lt; 1 ; somme de ρ × 1000.</summary>
    public long FautesLues { get; set; }
    public long FautesPlusProbables { get; set; }
    public long FautesMoinsProbables { get; set; }
    public long SommeDesRho { get; set; }
    /// <summary>R184 : tacles du dernier défenseur que le seuil aurait refusés.</summary>
    public long TaclesDuDernier { get; set; }

    public const string Prefixe = "jeu_ouvert.";

    /// <summary>Tous les compteurs en entiers, pour le lot (clés sans préfixe).</summary>
    public IEnumerable<(string Cle, long Valeur)> EnEntiers()
    {
        yield return ("regles_allumees", Regles.UneRegleAllumee ? 1 : 0);
        foreach ((string nom, bool allumee) in Regles.Liste()) yield return ("regle." + nom.ToLowerInvariant(), allumee ? 1 : 0);
        yield return ("accueils_calcules", AccueilsCalcules);
        yield return ("accueils_avec_presseur", AccueilsAvecPresseur);
        yield return ("accueils_avec_tacle_prevu", AccueilsAvecTaclePrevu);
        yield return ("accueils_avec_tacle_au_controle", AccueilsAvecTacleAuControle);
        yield return ("passes_choisies_disputees", PassesChoisiesDisputees);
        yield return ("passes_choisies_libres", PassesChoisiesLibres);
        yield return ("courses_lues", CoursesLues);
        yield return ("courses_d_aile_retenues", CoursesDAileRetenues);
        yield return ("courses_hors_de_portee", CoursesHorsDePortee);
        yield return ("chocs_prevus", ChocsPrevus);
        yield return ("chocs_prevus_avec_tacle", ChocsPrevusAvecTacle);
        yield return ("centres_evalues", CentresEvalues);
        yield return ("centres_sans_candidat", CentresSansCandidat);
        yield return ("centres_choisis", CentresChoisis);
        yield return ("candidats_des_centres", CandidatsDesCentres);
        yield return ("reussite_prevue_des_centres_choisis_pour_mille", ReussitePrevueDesCentresChoisis);
        yield return ("pas_avec_appels", PasAvecAppels);
        yield return ("joueurs_en_appel", JoueursEnAppel);
        yield return ("retards_ralentis", RetardsRalentis);
        yield return ("designations_du_suivant", DesignationsDuSuivant);
        yield return ("relais_au_contact", RelaisAuContact);
        yield return ("tacles_en_plus", TaclesEnPlus);
        yield return ("tacles_en_moins", TaclesEnMoins);
        yield return ("fautes_lues", FautesLues);
        yield return ("fautes_plus_probables", FautesPlusProbables);
        yield return ("fautes_moins_probables", FautesMoinsProbables);
        yield return ("somme_des_rho_pour_mille", SommeDesRho);
        yield return ("tacles_du_dernier", TaclesDuDernier);
    }
}
