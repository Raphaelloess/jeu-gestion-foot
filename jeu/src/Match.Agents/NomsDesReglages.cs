namespace Jeu.Match.Agents;

/// <summary>
/// Les noms des 290 valeurs de réglage du moteur à agents (spécification des étapes 1 et 2, « Les valeurs
/// de réglage du moteur »), dans l'ordre du fichier donnees/reglages/agents.json. Des NOMS seulement :
/// les valeurs vivent dans le fichier, que le module Données lit strictement à partir de cette liste.
/// Un test vérifie que cette liste et le fichier ont les mêmes noms, dans le même ordre.
/// </summary>
public static class NomsDesReglages
{
    public static readonly IReadOnlyList<string> Tous = new[]
    {
        "match.jeu_effectif_par_periode", "bornes.probabilite_min", "bornes.probabilite_max",
        "deplacement.vitesse_plancher", "deplacement.vitesse_etendue", "deplacement.acceleration_plancher",
        "deplacement.acceleration_etendue", "deplacement.part_demarrage", "deplacement.part_freinage",
        "deplacement.vitesse_arret_net", "ballon.roulement_base", "ballon.roulement_par_vitesse", "ballon.air", "ballon.gravite", "ballon.rebond",
        "ballon.conservation_rebond", "ballon.rebonds_max", "ballon.hauteur_pied", "ballon.hauteur_tete",
        "phase.limite_relance", "phase.hysteresis", "ligne.tolerance", "bloc.decalage_hauteur",
        "bloc.decalage_ligne", "bloc.part_compacite", "progression.part_largeur", "placement.marge_hors_jeu",
        "placement.rayon_liberte_max", "placement.gain_min_demarquage", "placement.allure_base",
        "placement.allure_min", "placement.part_replacement", "placement.distance_sprint", "controle.delai",
        "decision.periode", "vision.portee_plancher", "vision.portee_etendue", "vision.options_plancher",
        "vision.options_etendue", "valeur.max", "valeur.portee", "valeur.plancher", "pression.rayon",
        "decision.poids_risque", "decision.part_risque", "decision.bonus_longueur", "decision.distance_pivot",
        "decision.bruit", "decision.bruit_pression", "passe.reussite_base", "passe.perte_par_metre",
        "passe.perte_ligne", "passe.perte_pression", "passe.gain_technique", "passe.couloir_ouvert", "passe.marge_ligne",
        "passe.vitesse_estimee", "passe.lobee_distance_min", "passe.lobee_reussite_base",
        "passe.lobee_perte_par_metre", "passe.lobee_perte_reception", "passe.rayon_reception", "passe.erreur_angle",
        "passe.erreur_vitesse", "passe.vitesse_arrivee", "passe.vitesse_max", "passe.lobee_facteur_erreur",
        "passe.lobee_erreur_distance", "passe.lobee_vitesse", "execution.part_pression", "execution.part_course",
        "execution.base_technique", "tir.distance_max", "tir.reussite_base", "tir.perte_par_metre",
        "tir.part_tirs_de_loin", "tir.perte_angle", "tir.angle_plein", "tir.perte_pression", "tir.perte_cone",
        "tir.cone_plein", "tir.gain_technique", "tir.part_decision", "tir.valeur", "tir.cout_echec", "tir.bonus_role", "tir.marge_poteau",
        "tir.hauteur_visee", "tir.vitesse_plancher", "tir.vitesse_etendue", "tir.erreur_angle", "tir.erreur_hauteur",
        "tir.rayon_contre", "tir.rebond_contre", "tir.eventail_contre", "centre.largeur_min", "centre.hauteur_min",
        "centre.distance_but", "centre.reussite_base", "centre.gain_partenaire", "centre.perte_adversaire",
        "centre.rayon_zone", "centre.bonus_role", "conduite.distance", "conduite.angle_lateral",
        "conduite.perte_fermeture", "conduite.perte_pression", "conduite.espace_libre", "conduite.bonus_role",
        "conduite.part_vitesse", "temporisation.perte_pression", "temporisation.usure", "temporisation.delai_usure",
        "degagement.pression_min", "degagement.note",
        "degagement.distance", "degagement.erreur_angle", "dribble.distance", "dribble.angle_devant",
        "dribble.distance_gagnee", "dribble.reussite_base", "dribble.poids_attributs", "dribble.bonus_role",
        "controle.rayon", "controle.rayon_surpris", "controle.vitesse_facile", "controle.hauteur_rebond",
        // Tâche 2.2g (R59, « Le contrôle raté devient un geste ») : huit valeurs à la place de sept.
        "controle.rate_base", "controle.facteur_aerien", "controle.hausse_vitesse", "controle.hausse_pression",
        "controle.rate_surpris", "controle.part_technique", "controle.vitesse_gardee", "controle.deviation",
        "controle.delai_apres_echec", "controle.delai_passeur",
        "anticipation.reaction_moyenne", "anticipation.reaction_ecart", "chasse.marge_lobee", "chasse.marge_attente", "chasse.k_interception", "remise.distance_adverse", "remise.delai",
        "remise.allure", "hors_terrain.marge", "hors_terrain.profondeur_filet", "engagement.rayon_rond",
        "gardien_provisoire.avancee", "gardien_provisoire.vitesse",
        "gardien_provisoire.acceleration", "gardien_provisoire.allure", "gardien_provisoire.portee",
        "gardien_provisoire.vitesse_plongeon", "gardien_provisoire.reaction", "gardien_provisoire.delai_relance",
        "gardien_provisoire.niveau", "defense.rayon_sortie", "defense.part_sortie", "defense.periode",
        "defense.cadrer_base", "defense.cadrer_danger", "defense.distance_cadrage", "defense.couper_base",
        "defense.couper_valeur", "defense.portee_coupe", "defense.presser_base", "defense.presser_curseur",
        "defense.presser_par_metre", "defense.presser_ballon_libre", "defense.part_couverture", "marquage.rayon",
        "marquage.distance", "marquage.part_base",
        // Tâche « protéger l'axe et le but » (R97 à R101, 2026-12-13) : neuf valeurs, toutes sans source.
        "axe.distance_danger", "axe.part_interieur", "axe.part_resserrement", "axe.rayon_fermeture", "axe.nombre_fermeurs",
        "axe.part_cone", "axe.distance_couverture", "axe.marge_entree", "axe.recul_max",
        // Retouche du 2026-12-14 (R101, les preneurs) : une dixième valeur, sans source elle aussi (point 91).
        "axe.part_prise",
        // Tâche 2.2i, « anticiper une passe » (R104, 2026-12-14) : trois valeurs, toutes sans source (points 64, 66, 67).
        "lecture.ecart_evident", "lecture.bruit", "lecture.chance_intuition",
        // Tâche 2.3c, « retarder avant de tacler, revenir côté but » (R102, R103) : deux valeurs, sans source (points 59, 63).
        "retard.distance_couverture", "retour.marge",
        // R106 et R107, « compenser un partenaire dépassé » (2026-12-15) : une valeur, sans source (point 72).
        "compensation.marge",
        // Cycle 2.6, lot 1 (R116 à R118, fermeture des lignes, 2026-12-16) : deux valeurs, sans source (points 1 et 2).
        "ombre.rayon", "ombre.distance_receveur",
        // Cycle 2.6, lot 2 (R119 à R125, sortir ou tenir, 2026-12-16) : sept valeurs, sans source (points 1, 11 à 14).
        "sortie.profondeur_ligne", "sortie.angle_max", "sortie.angle_interieur", "sortie.demi_largeur_axe",
        "approche.distance", "approche.allure_min", "ligne.intervalle_max",
        // Chantier 1, pressing sur la passe (R126 à R130, 2026-12-20) : trois valeurs, sans source (points C1-5, C1-6, C1-11).
        "declenchement.demi_angle", "declenchement.rayon_soutien", "designation.marge_maintien",
        "tacle.distance", "tacle.seuil", "tacle.part_agressivite",
        "faute.base", "faute.part_dos", "faute.part_agressivite", "faute.min", "faute.max", "duel_sol.base",
        "duel_sol.poids_attributs", "duel_sol.poids_angle", "duel_sol.angle_face", "duel_sol.angle_dos",
        "duel_sol.poids_vitesse", "duel_sol.ecart_vitesse", "duel_sol.vitesse_direction",
        "duel_sol.duree_elimination", "duel_sol.delai", "duel_aerien.rayon", "duel_aerien.base",
        "duel_aerien.detente", "duel_aerien.timing", "duel_aerien.pente", "duel_aerien.vitesse_tete",
        "duel_aerien.portee_tete", "duel_aerien.erreur_angle", "duel_aerien.distance_degagement",
        // Chantier 2, tir et gardien (R131 à R139, 2026-12-20) : vingt-neuf valeurs, en fin de fichier. « tir.parts_de_vitesse » de la
        // spécification s'écrit en trois valeurs, « basse », « moyenne », « haute » (le fichier ne porte pas de liste, et un nom de réglage n'a pas de chiffre). Sources et points sans source : le fichier.
        "tir.vitesse_ref", "tir.sigma_h_ref", "tir.sigma_v_ref", "tir.exposant_h", "tir.exposant_v",
        "tir.facteur_cou_de_pied", "tir.part_vitesse_interieur", "tir.pied_faible_h", "tir.pied_faible_v", "tir.marge_min",
        "tir.nombre_de_points", "tir.part_vitesse_basse", "tir.part_vitesse_moyenne", "tir.part_vitesse_haute", "tir.bonus_tirs_de_loin",
        "gardien.reaction_lente", "gardien.reaction_vive", "gardien.plongeon_lent", "gardien.plongeon_vif", "gardien.part_envergure",
        "gardien.deplacement_plongeon", "gardien.part_extension", "gardien.hauteur_centre", "gardien.hauteur_centre_basse", "gardien.vitesse_laterale",
        "gardien.avancee_tir", "gardien.avancee_loin", "gardien.distance_loin", "gardien.distance_fermeture",
        // Chantier 3, la valeur du jeu (R140 à R148, 2026-12-21) : trois valeurs, en fin de fichier. Sources et points sans source : le fichier.
        "menace.max", "menace.points_de_tir", "course.distance_arret",
        // Chantier 4, la défense collective (R149 à R157, 2026-12-21) : deux valeurs, en fin de fichier, sans source (points C4-6 et C4-12).
        "ligne.ecart_recul", "corps.rayon",
        // Lot de corrections du diagnostic (R158 à R163, 2026-12-21) : six valeurs, en fin de fichier. Sources et points sans source (CD-3, CD-8, CD-10, CD-11, CD-15) : le fichier.
        "tir.montee_ref", "gardien.depart_anticipe", "gardien.lecture_lente", "gardien.lecture_vive", "gardien.avancee_max_tir",
        "designation.marge_relais",
        // Lot « valeur de la possession » (R164 à R169, 2026-12-21) : deux valeurs, en fin de fichier, sans source (points PV-1 et PV-4).
        "possession.passes_suivantes", "tir.part_reprise",
        // Lot 12 (R189, R190, 2026-12-22) : une valeur, en fin de fichier, sans source (point L12-4).
        "appel.course_max",
        // Lot 14b, étalonnage de la précision (2026-12-23) : une valeur, en fin de fichier, ÉTALONNÉE sur la part de tirs cadrés réelle, pas sur les buts, sans source publiée.
        "tir.coefficient_dispersion_match",
        // Lot 15, coups de pied arrêtés et cartons (R202 à R211, 2026-12-23) : huit valeurs, en fin de fichier. Sources et points sans source (L15-1, L15-4, L15-5, L15-7, L15-9) : le fichier.
        "penalty.part_gauche", "penalty.part_centre", "remise.marge_surface", "remise.attente_max", "arret.part_vitesse",
        "tete_but.vitesse", "tete_but.facteur_dispersion", "mur.ecartement",
        // Lot 19, la garde serrée dans la surface (R220, 2026-12-25) : trois valeurs, en fin de fichier, sans source (points L19-1 à L19-3).
        "garde.distance", "garde.rayon_surface", "garde.portee_ballon",
        // Lot 20, disputer la réception dans la surface (R221, 2026-12-25) : trois valeurs, en fin de fichier, sans source (points L20-1 à L20-3).
        "reception_surface.portee", "reception_surface.distance_defenseur", "reception_surface.part_duel",
        // Lot 21, le jeu sur les ailes (R222, 2026-12-25) : trois valeurs, en fin de fichier, sans source (points L21-1 à L21-3).
        "ailes.liberte_min", "ailes.bloc_plein", "ailes.preference",
        // Lot 23, les sorties de la défense (R224, 2026-12-25) : trois valeurs, en fin de fichier, sans source (points L23-1 à L23-3).
        "sorties.tete_erreur_angle", "sorties.vitesse_captee", "sorties.vitesse_repoussee",
        // Lot 24, le hors-jeu et les fautes (R225, R226, 2026-12-25) : cinq valeurs, en fin de fichier, sans source (points L24-1 à L24-5).
        "hors_jeu.marge_attaquant", "hors_jeu.lecture_passeur", "faute.part_retard", "faute.coefficient_surface", "faute.vitesse_imprudente",
        // Lot 25, le dégagement de première et les tacles mesurés (R227, R228, 2026-12-25) : trois valeurs, en fin de fichier. Les deux premières sans source (points L25-1 et L25-2) ; la troisième est le nombre que R217 (lot 16) portait en dur dans la Physique (point L25-3).
        "premiere.distance_adversaire", "tacle_mesure.seuil", "tir_devie.part_vitesse",
        // Lot 26, le gardien de près et les tirs de loin (R229, R230, 2026-12-25) : quatre valeurs, en fin de fichier, sans source (points L26-1 à L26-4).
        "gardien.part_bloc", "tir_loin.distance_min", "tir_loin.probabilite", "tir_loin.part_reglage",
        // Lot 27, le gardien lit le tireur, la dispersion par distance (R231, R232, 2026-12-25) : quatre valeurs, en fin de fichier, sans source (points L27-1 et L27-2).
        "gardien_lit.distance_max", "tir_distance.proche", "tir_distance.lointaine", "tir_distance.facteur_lointain",
        // Lot 28, la pression de construction et l'ailier jusqu'à la ligne (R233, R234, 2026-12-26) : deux valeurs, en fin de fichier, sans source (points L28-1 et L28-2).
        "pression_construction.marge_temps", "debordement.zone",
        // Lot 29, la passe sûre et le choix du lob (R235, R236, 2026-12-26) : cinq valeurs, en fin de fichier, sans source (points L29-1 et L29-2).
        "passe_sure.pari", "passe_sure.reussite", "passe_sure.longueur_max", "lobee.longueur_libre", "lobee.fermeture_min",
        // Lot 30, la passe de retrait (R237, 2026-12-26) : une valeur, en fin de fichier, sans source (point L30-1).
        "retrait.recul_min",
        // Lot 31, la passe de retrait hors du tiers offensif (R240, 2026-12-26) : une valeur, en fin de fichier (point L31-1).
        "retrait.tiers_offensif_depuis",
        // Lot 32, la retenue du défenseur proche (R241, 2026-12-26) : quatre valeurs, en fin de fichier, sans source (points L32-1 à L32-4).
        "retenue.portee", "retenue.taux", "retenue.facteur_dos", "retenue.vitesse_lancee",
        // Lot 33, le ballon contré garde sa vitesse et sa direction déviée (R242, 2026-12-26) : une valeur, en fin de fichier, sans source (point L33-1).
        "ballon_contre.restitution",
        // Lot 34, les têtes de dégagement (R243, 2026-12-26) : six valeurs, en fin de fichier, sans source (points L34-1 à L34-4).
        "tetes.vitesse_min", "tetes.part_arrivee", "tetes.part_elan", "tetes.vitesse_max", "tetes.vitesse_verticale", "tetes.erreur_angle",
        // Lot 35, l'occasion devant le but (R244, R245, 2026-12-26) : quatre valeurs, en fin de fichier, sans source directe (points L35-1 à L35-4).
        "occasion.gain_min", "occasion.demarque_min", "occasion.tir_distance_max", "occasion.tir_chance_min",
        // Lot 36, le défenseur ne touche pas à coup sûr la passe qui file (R246, 2026-12-26) : une valeur, en fin de fichier, source « probable » (point L36-1).
        "interception.taux",
        // Lot 37, le tir de loin est un repli : la surface est encombrée (R247, 2026-12-26) : une valeur, en fin de fichier, sans source (point L37-1).
        "tir_loin.defenseurs_surface_min",
        // Lot 38, le tireur a un geste (R248, 2026-12-26) : une valeur, en fin de fichier, sans source directe (point L38-1).
        "tir.geste",
        // Lot 39, le passeur lit ce qui ferme sa ligne (R250, 2026-12-26) : trois valeurs, en fin de fichier, sans source dans le réel (point L39-1).
        "lobee.ecran_distance", "lobee.ecran_largeur", "lobee.perte_ecran",
        "risque.fermeture_min", "risque.confiance_base", "risque.confiance_passe", "risque.ecart_max",
        // Lot 41, le défenseur pressé joue court (R254, 2026-12-27) : une valeur, en fin de fichier, sans source comme seuil (point L41-1).
        "relance.tiers_jusqu_a",
        // Lot 41, le centre s'estime comme un centre (R253, 2026-12-27) : deux valeurs, en fin de fichier, tirées du réel (Wyscout, centres arrivant dans la surface, point L41-2).
        "centre.reussite_haut", "centre.reussite_sol",
        // Lot 42, les attaquants partent avant le centre (R255, 2026-12-27) : une valeur, en fin de fichier, sans source (point L42-1).
        "appel.avance_m",
        // Lot 43, le bloc se replie dans sa surface (R256, 2026-12-27) : une valeur, en fin de fichier, sans source pour sa valeur exacte (point L43-1).
        "repli.profondeur",
        // Lot 44, le contre-pressing, le porteur entouré, le porteur libre (R258 à R260, 2026-12-27) : sept valeurs, en fin de fichier, six sans source (points L44-1 à L44-6).
        "contre.duree", "contre.nombre", "contre.rayon", "course.duree", "course.escorte", "course.rayon", "avance.distance_libre",
        // Lot 45, le dégagement en dernier recours et vers la touche, le deuxième défenseur qui tacle (R261 à R263, 2026-12-27) : deux valeurs, en fin de fichier (la 2e vient de Wyscout, la 1re est sans source, point L45-1).
        "degagement.libre_distance", "degagement.angle_touche",
        // Lot 46, la passe se disperse avec la vitesse du ballon (R264, 2026-12-28) : deux valeurs, en fin de fichier (la référence est lue sur les journaux du moteur, l'exposant sur l'étude de 2018 : voir agents.json).
        "passe.dispersion_vitesse_ref", "passe.dispersion_exposant",
        // Lot 47, la passe qui ne change rien devant le but (R266 et R267, 2026-12-28) : cinq valeurs, en fin de fichier (toutes sans source directe, points L47-1 et L47-2).
        "passe_inutile.zone", "passe_inutile.retour_deplacement", "passe_inutile.retour_duree", "passe_inutile.contact_longueur", "passe_inutile.contact_gain",
        // Lot 48, les entrées dans la zone de moins de 25 m (R268 et R269, 2026-12-28) : trois valeurs, en fin de fichier (la première lue sur Wyscout, les deux autres sans source directe, points L48-1 et L48-2).
        "centre_proche.distance_max", "entree_marquee.zone", "entree_marquee.rayon",
        // Lot 49, la relance ne s'éternise pas (R270, 2026-12-28) : deux valeurs, en fin de fichier (la première lue sur Wyscout, la seconde sans source directe, points L49-1 et L49-2).
        "relance.duree_max", "relance.receveur_franc",
        // Lot 50, le dribble s'engage (R271, 2026-12-28) : trois valeurs, en fin de fichier (la part de chaque tiers étalonnée sur le taux réel de dribbles tentés, point L50-1).
        "dribble.engage_defensif", "dribble.engage_median", "dribble.engage_offensif",
        // Lot 51, le ballon repoussé est dévié par la main (R272, 2026-12-29) : une valeur, en fin de fichier, sans source (point L51-1).
        "arret.angle_main_max",
        // Lot 52, le porteur libre garde le ballon (R274, 2026-12-29) : une valeur, en fin de fichier (5e centile de la possession individuelle réelle, point L52-1).
        "regard.duree_min",
        // Lot 53, le porteur ne s'arrête pas et garde son cap (R276, R277, 2026-12-29) : trois valeurs, en fin de fichier (toutes sans source chiffrée, points L53-1 à L53-3).
        "attente.duree_max", "elan.vitesse_min", "elan.virage_max",
        // Lot 54, la course du porteur avec le ballon (R278, 2026-12-29) : deux valeurs, en fin de fichier (sources : recherche/statistiques/12-vitesse-avec-ballon-professionnels-2026.md).
        "course_ballon.part_vitesse", "course_ballon.part_acceleration",
        // Lot 55, le porteur garde son axe et le défenseur de devant sort (R280, R281, 2026-12-29) : cinq valeurs, en fin de fichier (sans source chiffrée, points L55-1 à L55-5).
        "axe.ecart_net", "axe.vitesse_min", "presse.nombre", "presse.duree", "presse.rayon",
        // Lot 56, la réception et la reprise de course (R282, R283, 2026-12-29) : trois valeurs, en fin de fichier (sans source chiffrée, points L56-1 à L56-3).
        "reception.vitesse_min", "reception.angle_max", "reception.vitesse_gardee",
        // Lot 57, la pression sur le porteur (R284, R285, 2026-12-31) : deux valeurs, en fin de fichier (sans source chiffrée, points L57-1 et L57-2).
        "engage.seuil", "trajectoire.angle_max",
        // Lot 58, le ballon vite et haut ne se contrôle pas, et le geste qui suit n'est pas parfait (R286, R287, 2026-12-31) : sept valeurs, en fin de fichier (sans source chiffrée, points L58-1 à L58-4).
        "controle_dur.vitesse_min", "controle_dur.vitesse_pleine", "controle_dur.part_max",
        "controle_suite.duree", "controle_suite.part_dribble", "controle_suite.part_tir", "controle_suite.part_lobee",
        // Lot 59, la décision du porteur en contre-attaque ou sous pression (R288, R289, 2026-12-31) : trois valeurs, en fin de fichier (sans source chiffrée, points L59-1 à L59-3).
        "transition.duree", "transition.adversaires_max", "transition.fermeture_max",
        // Lot 60, la course du porteur avec le ballon, suite (R290, R291, 2027-01-01) : trois valeurs, en fin de fichier (sans source chiffrée, points L60-1 et L60-2).
        "attente_course.trot", "attente_course.protection", "course_libre.rayon",
        // Lot 61, la temporisation du porteur (R292, R293, 2027-01-01) : une valeur, en fin de fichier (hypothèse appuyée sur une définition, point L61-1).
        "protection.rayon",
    };
}
