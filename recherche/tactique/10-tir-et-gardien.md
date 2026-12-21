# Comportements réels du tir et du gardien (pour réécrire `TirEtGardien.cs`)

RÉPONSE COURTE : on a des sources solides pour la dispersion de la visée (loi vitesse-précision, pied faible), le délai de plongeon, la durée du vol et les conversions par zone. On n'a AUCUNE source chiffrée pour la position du gardien (bissectrice, distance au poteau, avance), sa vitesse latérale en match, ni la part de tirs contrés d'un championnat entier. Ces trous sont listés plus bas : ils restent sans source, à ne pas combler de tête.
ÉTABLI LE : 2026-12-20. Aucune donnée StatsBomb Open Data n'a servi à fixer un repère (les billets StatsBomb vus dans les résultats n'ont pas été utilisés). Tout est à COMPARER après coup, jamais à régler.

Certitude : **F** forte (étude publiée lue, ou deux sources) ; **M** moyenne (une source lue, conditions éloignées du match) ; **f** faible (cité de seconde main, ou calcul de la fiche) ; **SS** sans source.

## 1. Visée du tireur

| Comportement | Valeur | Source (lue) | Cert. |
|---|---|---|---|
| La dispersion augmente avec la vitesse du ballon, en deux dimensions | Variance = α × vitesse^(2δ). Horizontal : exposant ≈ 1,01 (donc écart-type ∝ vitesse^0,5). Vertical : exposant ≈ 4,12 (écart-type ∝ vitesse^2,06). Les tirs rapides au sol montent souvent à plus de 50 cm de hauteur. | Journal of Biomechanics 72, 2018, DOI 10.1016/j.jbiomech.2018.03.003 : 20 joueurs expérimentés, 8 466 tirs, penalty à 11 m, ballon posé, 40 à 100 % de la vitesse max. [texte](https://core.ac.uk/download/156884978.pdf) | M |
| Exemple chiffré de cette loi | Cible à 50 cm à l'intérieur du poteau, tir du côté du pied : probabilité de rester dans le cadre 90 % à 18 m/s, 76 % à 30 m/s | même étude | M |
| Technique : le côté du pied (intérieur) est plus précis que le cou-de-pied (lacets) | α du cou-de-pied environ 50 % plus grand ; vitesse max 30 m/s (côté du pied), jusqu'à 33 m/s (lacets) | même étude | M |
| Le centre de la dispersion se déplace avec la vitesse ; erreur systématique : un droitier rate plutôt vers le bas-gauche ou le haut-droit (un gaucher, l'inverse) | qualitatif | même étude (résumé) | M |
| Pied faible : dispersion nettement plus grande | Ellipse de confiance à 95 % à 11 m, cou-de-pied, ballon posé : 6,2 à 6,6 m² (pied préféré) contre 10,2 à 11,5 m² (non préféré), soit environ +65 à +75 %. Axes : 4,1 × 1,9 m (préféré) contre 5,6 × 2,3 m (non préféré). Vitesse du ballon 21,6 m/s contre 18,7 à 19,5 m/s. | Frontiers in Sports and Active Living, 2024, [article](https://www.frontiersin.org/articles/10.3389/fspor.2024.1434096/full) : 16 joueurs universitaires de niveau récréatif, 20 essais par condition, cible de 0,33 m à 1,6 m de haut | M (joueurs non professionnels ; je ne sais pas si les axes sont des longueurs complètes ou des demi-axes) |
| Ordre de grandeur en angle, pour comparer au moteur (σ = 4°) | Si les axes ci-dessus sont des longueurs complètes de l'ellipse à 95 %, l'écart-type est d'environ 0,8 m (grand axe) et 0,4 m (petit axe) à 11 m, soit environ 4° et 2° (calcul de la fiche, non vérifié) | calcul à partir de l'étude 2024 | f |
| Distance, pression, volée, tir en mouvement, ballon qui roule ou vient de haut | **Aucune dispersion publiée** : toutes les études lues tirent un ballon posé, sans défenseur ni gardien actif, de 11 m | — | SS |

À retenir pour le moteur (comportement, pas valeur) : la précision se dégrade quand le tireur frappe plus fort, plus encore en hauteur qu'en latéral ; le pied faible et le cou-de-pied sont moins précis ; un tireur ne vise pas un point à 1 m du poteau avec 4° quel que soit le contexte. Un effet de la pression ou de la distance doit être posé comme hypothèse marquée « À VALIDER PAR RAPHAËL » (voir fin), pas comme fait.

## 2. Gardien

| Comportement | Valeur | Source (lue) | Cert. |
|---|---|---|---|
| Départ du plongeon sur penalty | Environ 0,22 s AVANT le contact du ballon (écart-type 0,11 s) : le gardien part avant de voir le ballon partir | Frontiers Sports Active Living 2018, [PMC6162804](https://pmc.ncbi.nlm.nih.gov/articles/PMC6162804), 330 penaltys professionnels | M |
| Prévisibilité du tireur | 55 à 64 % de bonnes réponses à 0,4 s avant l'impact (hasard = 50 %) ; environ 80 à 90 % au moment de l'impact ; le ballon rapide n'est pas moins lisible que le lent | même étude (521 observateurs, 10 tireurs) | M |
| Durée du vol d'un penalty | 0,525 s (écart-type 0,064) ; autre étude : ballon à 20,8 m/s, environ 0,6 s | Higueras-Herbada et al. 2020, [PMC7056909](https://pmc.ncbi.nlm.nih.gov/articles/PMC7056909) (gardiens jeunes) ; Frontiers 2019, [PDF](https://www.frontiersin.org/journals/sports-and-active-living/articles/10.3389/fspor.2019.00015/pdf) | M |
| Durée du mouvement de plongeon | Environ 1,0 s de l'amorce au contact (signal lumineux au contact : 0,97 à 1,05 s) ; déplacement horizontal du centre de masse environ 60 à 69 cm (balle haute) et 21 à 33 cm (balle basse) jusqu'à l'appui | Frontiers 2019 (laboratoire, signal lumineux, ballon à 1 m de la ligne), le chiffre de 1,0 s est cité d'Ibrahim et al. 2019 | f (conditions de laboratoire) |
| Délai perceptivo-moteur du gardien | 55 à 130 ms et 80 à 144 ms (citations de Lee 1983 et Franks & Harvey 1997) ; la direction gauche-droite est engagée environ 115 ms avant le contact, la hauteur environ 245 ms après | Higueras-Herbada 2020 (citations de seconde main) | f |
| Arrêts selon la hauteur (tirs de type penalty, gardiens jeunes) | Bas 16,5 %, mi-hauteur 33,5 %, haut 9,1 % (n = 638) ; une autre étude cite 56,6 / 30,4 / 12,9 % de tirs bas / moyens / hauts | Higueras-Herbada 2020 | f (jeunes) |
| Vitesse de déplacement | Sprint 5 m en 1,22 s et 10 m en 2,07 s (gardiens jeunes, âge moyen 14,5 ans) ; plongeon à 4 m/s pour les gardiens habiles contre 3 m/s (Suzuki 1987, cité de seconde main) | Rebelo-Gonçalves et al., J Sports Sci Med 2016, [texte](https://jssm.org/jssm-15-516.xml-Fulltext) | f (jeunes, pas des pros) |
| Activité en match | 36 ± 4 actions par match ; 4 730 ± 835 m ; marche/trot 73 %, course 25 %, sprint 2,5 % ; zone la plus fréquentée : le centre de la surface, près de la ligne ; presque rien sur les côtés | Ekstraklasa 2011-12, 17 gardiens, 15 matchs, vidéo, [PMC6945045](https://pmc.ncbi.nlm.nih.gov/articles/PMC6945045) (erreur de mesure 3 à 5 %) | M |
| Hauteur moyenne du gardien (distance à sa ligne) en jeu ouvert | 13,1 m en 2022 contre 11,8 m en 2018 ; 3,6 m plus haut quand son équipe est en possession dans le dernier tiers ; distance à la ligne défensive 20,4 m. Moyenne de toutes les phases, PAS la position au moment d'un tir. | FIFA Training Centre, Coupe du monde 2022 : [page](https://www.fifatrainingcentre.com/en/fwc2022/technical-and-tactical-analysis/goalkeeper-height-and-connection-with-the-defensive-line.php) | M |
| Sortir ou rester (principes de coachs) | Choisir entre « sortir bloquer » et « rester arrêter » ; à moins de 3 m de l'attaquant, posture basse et fermeture (« smother ») ; au-delà de 3 m, prêt à réagir des pieds ; si l'attaquant contrôle bien, le gardien garde sa position ; ne pas attendre trop longtemps ; éviter le « no man's land » où il ne presse pas assez et ne protège pas le but | FIFA Training Centre, [défendre le but ou l'espace](https://www.fifatrainingcentre.com/en/practice/elite-sessions/goalkeeper/defending_the_goal_or_the_space.php) ; UEFA, [guide du coaching de gardien](https://editorial.uefa.com/resources/0285-190a81f7e091-323e8bfbc968-1000/uefa_goalkeeper_coaching_en.pdf), p. 19 à 23 | M (coaching, qualitatif) |
| Bissectrice, distance à la ligne au moment du tir, distance au poteau proche, avance selon l'angle | **Aucun chiffre lu.** Les guides UEFA et FA ne chiffrent pas ; les pages de coachs privés vues dans les résultats n'ont pas été ouvertes | — | SS |
| Vitesse latérale de pas chassés en match, portée réelle de plongeon d'un pro, taux d'arrêts par distance et angle | **Non trouvés** | — | SS |

## 3. Conversion et tirs cadrés (ordres de grandeur, à COMPARER après coup)

| Situation | Valeur | Source (lue) | Cert. |
|---|---|---|---|
| Tir dans la surface / hors surface, buts par tir | 14,7 % / 4,2 % ; 31,7 % des tirs hors surface | Opta, Premier League 2024-25 jusqu'au 29 mars 2025, [Premier League](https://www.premierleague.com/news/4272809), [The Analyst](https://theanalyst.com/eu/2025/03/premier-league-2024-25-shot-data) | F (deux publications d'une même source Opta) |
| Tirs hors surface, long cours | Environ 3,7 % de réussite depuis 2003-04 (fiche 06) | fiche `06-dribbler-tirer-de-loin.md` | F |
| Tirs cadrés d'une équipe | 37 à 42 % pour les équipes citées (extrêmes) ; pas de moyenne de championnat lue | mêmes articles Opta | M |
| Tous tirs, cinq grands championnats 2017-18 | Environ un but pour dix tirs ; les buts se concentrent entre 60° et 120° d'angle au but, les tirs ratés entre 40° et 140° ; au-delà d'environ 20 m, les buts deviennent peu probables (graphiques, sans table) | Wyscout, [PMC10075453](https://pmc.ncbi.nlm.nih.gov/articles/PMC10075453/) | M |
| Qualité de la chance : clarté du passage et pression | Clarté faible : 42 % contrés, 40 % non cadrés, environ 18 % cadrés, 4 % de buts. Clarté haute : 61 % cadrés, très rarement contrés. Buts selon la pression : élevée 8 %, modérée 9 %, faible 15 % ; pression faible et clarté haute : 33 % | Stats Perform, Premier League (9 328 tirs, saison 2017-18 supposée), [article](https://www.statsperform.com/insights/shots-pressure-clarity-and-the-premier-league/) | M (définitions propres au fournisseur) |
| Bande par bande (0-6 m, 6-12 m, 12-18 m, 18-25 m, 25 m et plus) : taux de buts, part de cadrés par distance ET par angle | **Non trouvés** en table (les articles donnent des graphiques ou deux zones seulement) | — | SS |

## 4. Tirs contrés

| Comportement | Valeur | Source | Cert. |
|---|---|---|---|
| Tir avec passage encombré (clarté faible) | 42 % contrés (voir fiche 08, même source Stats Perform) | ci-dessus | M |
| Part de tirs contrés de TOUS les tirs d'un championnat | **Non trouvée**, ni par Opta ni par Wyscout publiés. Le moteur en produit 28 % (31 sur 112) : ce chiffre n'a donc pas de repère réel à comparer, il ne peut être jugé que par la géométrie (défenseur sur la ligne ballon-but) | — | SS |

## Ce qui varie
Niveau (jeunes, récréatifs, professionnels), ballon posé ou en jeu, saison et fournisseur (« clarté » et « pression » sont des définitions de Stats Perform ; Opta et Wyscout ne coïncident pas).

## Ce que ça implique pour le jeu
- Spécification concernée : chapitre 7 (moteur de match), `TirEtGardien.cs` et la fonction qui estime `p` pour le porteur (audit, S3 : une seule fonction pour les deux).
- Comportement à reproduire, sourcé : (a) la dispersion de la visée grandit avec la vitesse du ballon, davantage en hauteur, et avec le pied faible ; (b) le gardien PART avant le contact sur penalty (délai moyen 0,22 s avant) et ne peut couvrir un coin éloigné dans le temps de vol sans anticipation ; (c) un gardien se rapproche pour fermer à moins de 3 m, reste sur sa ligne si l'attaquant maîtrise ; (d) un tir à passage encombré est contré ; (e) la conversion dépend de la clarté et de la pression plus que de la distance seule.
- Signaux de contrôle (à ne pas régler) : conversion dans la surface de l'ordre de 15 % et hors surface de l'ordre de 4 % (Opta 2024-25) ; environ un but par dix tirs (Wyscout 2017-18) ; 3 à 8 points d'écart entre tirs pressés et dégagés. Le moteur actuel (30 % de buts par tir) s'en écarte de beaucoup : c'est un signal de défaut, pas une cible.

## Ce qu'on n'a pas pu établir
Voir les lignes SS ci-dessus : (1) bissectrice et distances du gardien ; (2) dispersion selon distance, pression, volée ; (3) vitesse latérale et portée de plongeon de professionnels en match ; (4) taux d'arrêts par zone ; (5) conversion et cadrés par bande de distance ET d'angle ; (6) part des tirs contrés d'un championnat. Le seul chiffre de plongeon en jeu (vitesse 3 à 4 m/s) est de seconde main sur des jeunes. Les contradictions : les arrêts par hauteur (16,5 / 33,5 / 9,1 %) et la répartition des tirs par hauteur (31 / 36 / 33 % contre 57 / 30 / 13 % ailleurs) diffèrent selon l'étude ; la source de 2019 hésite sur 3,6 ou 3,8 m pour la hauteur des gardiens en attaque.

## À VALIDER PAR RAPHAËL
Faute de source, le doc ne tranche pas : comment modéliser l'effet de la pression et de la distance sur la visée ? Option proposée : étendre la loi vitesse-précision (mesurée) à toutes les situations, et rendre la dégradation sous pression strictement qualitative jusqu'à une source. Autre option : demander à la Recherche une seconde recherche ciblée (biomécanique du tir en mouvement, tracking Wyscout/SkillCorner).

## Comment Raphaël vérifie
Ouvrir les liens du tableau 1 et 2 (étude de 2018 : tableaux 3 et 4 ; étude de 2024 : tableau des surfaces d'ellipse). Dans la visionneuse, après la réécriture : les tirs puissants doivent être plus dispersés, le pied faible plus imprécis, le gardien doit bouger avant que le ballon ne parte sur penalty, et il doit fermer l'attaquant seul à moins de 3 m.
