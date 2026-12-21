# Que vaut garder le ballon, et comment un vrai joueur décide de tirer ou de continuer à 12-18 m ?

RÉPONSE COURTE :
1. **Valeur d'un lieu** : les modèles publiés (xT, VAEP) donnent à un lieu la chance de marquer **dans les actions suivantes**, pas seulement par le tir immédiat (xT : à l'itération n, probabilité de marquer dans les n prochaines actions ; 4 à 5 itérations suffisent ; VAEP : 10 actions). Aucune valeur par zone n'a pu être lue en chiffres : **sans source** pour l'ordre de grandeur par zone.
2. **Tirs par possession** : 8,8 à 9,8 % des possessions finissent par un tir (deux études, fournisseurs et niveaux différents). Tirs par possession atteignant les 30 derniers mètres, entrées dans la surface par match : **sans source**.
3. **Passes en arrière par zone** : **sans source**. Seul repère : 30 à 37 % de passes en arrière par championnat, 24 à 41,6 % par équipe (InStat, définition inconnue).
4. **Durée d'une possession** : 6,3 à 14,8 s par séquence selon l'équipe (Premier League 2019-20, Stats Perform), 2,5 à 5,4 passes par séquence. Environ 306 possessions par match pour les deux équipes (Wyscout 2017-18, avec au moins 3 passes).
5. **Tir ou continuer à 12-18 m** : le choix n'est pas mesuré. Ce qui est publié : le tir de loin vaut 3,7 à 6,5 % de buts, les équipes en prennent « trop peu » selon un modèle (mais le modèle compare tir et déplacement dans un état de jeu, pas une règle de joueur) ; le tir dépend de l'espace libre autour du tireur et de la distance du défenseur le plus proche (coaches).

ÉTABLI LE : 2026-12-21. Outil de consultation : résumés de pages ; chaque chiffre à relire à la source avant de servir de seuil. Les chiffres sont des signaux de défaut, jamais des cibles. Aucun StatsBomb Open Data utilisé pour régler le jeu (les articles cités publient leurs résultats ; aucune donnée brute n'est reprise). Aucun calcul sur les données Wyscout brutes n'a été possible dans cette séance (pas d'outil d'exécution).

## Tableau des repères

| # | Question | Valeur | Source | Certitude |
|---|---|---|---|---|
| 1a | Horizon du modèle xT | xT à l'itération n = probabilité de marquer dans les n prochaines actions ; 4-5 itérations suffisent | Singh, Premier League 2017/18, grille 16×12 | bonne (modèle, lu) |
| 1b | Horizon du VAEP | 10 actions suivantes (choix « par connaissance du domaine ») | Decroos et coll., Wyscout 2012/13-2017/18, 7 championnats | bonne |
| 1c | Valeur d'une action (un but) | passe +0,09 ; dribble +0,05 ; tir +0,83 (un seul exemple : but de Barcelone) | Decroos et coll. | faible (un cas) |
| 1d | Valeur par zone | **sans source** (tableau non lisible ; deux valeurs sans zone nommée : 0,077 puis 0,158 après une passe) | Singh | sans source |
| 2a | Possessions finissant en tir | 8,8 % (437 sur 4 971 ; 20 matchs 2017/18, Premier League et Liga) ; 9,8 % (808 sur 8 249 ; Premier League 2 U21, 2021-22, codage manuel) | Univ. de Chichester ; Univ. John Moores Liverpool | moyenne (deux cadres, fournisseur du premier non relevé) |
| 2b | Possession commencée en zone d'attaque | tirs 27,5 à 29,5 % des possessions, buts 2,5 à 4 % ; commencée en zone de défense : tirs 2 à 3,4 % | idem (Chichester) | moyenne (définition de « zone » non lue) |
| 2c | Tirs par possession atteignant les 30 derniers mètres ; entrées dans la surface par match | **sans source** | | sans source |
| 2d | Possessions par match | environ 306 pour les deux équipes (au moins 3 passes ; 1 826 matchs, cinq championnats 2017-18) ; 206 dans l'étude U21 (8 249 / 40, calcul de la fiche) | Wyscout (article JSA) ; Liverpool | faible à moyenne |
| 3a | Passes en arrière (toutes zones) | 36,5 % en Premier League, 29,6 % en Autriche, équipes de 24,0 à 41,6 % | CIES lettre 327, InStat, 2020/21 | faible (définition inconnue) |
| 3b | Passes en arrière, latérales, par zone | **sans source** | | sans source |
| 4a | Durée d'une séquence | 6,26 s (Burnley) à 14,78 s (Man City) ; 15,7 s pour Man City en 2024-25, « plus de 3 s » au-dessus de toute autre équipe | Stats Perform 2019-20 ; Opta 2024-25 | bonne (deux saisons, même sens) |
| 4b | Passes par séquence | 2,55 (Burnley) à 5,41 (Man City) ; 2024-25 : Man City 5,1, deuxième 4,4 | idem | bonne |
| 4c | Possessions plus longues que 12 s | 36,5 % (Premier League), 37,3 % (Liga) ; moins de 5 s : 24,7 % et 28,0 % | Chichester | moyenne |
| 5a | Tirs hors surface | 31,7 % des tirs, 8,3 par match, 4,2 % de buts (Premier League 2024-25) | Opta, fiche 06 S1 | bonne (déjà établi) |
| 5b | Tireurs de loin | 6,5 % de buts sur 416 tirs (sept tireurs à fort volume) ; leurs équipes marquent 2,1 % des possessions où ils touchent le ballon loin sans tirer | Rapport « Leaving Goals », StatsBomb 2017-19 (article publié) | moyenne (17 équipes, deux saisons) |
| 5c | Ce que lisent les coaches pour tirer | lieu (distance, angle), espace libre autour du tireur, distance du défenseur le plus proche ; à moins de 1 m d'un adversaire, la valeur du tir tombe à 0 dans le modèle | Finishing Space Value, Ligue 1 et Ligue des champions 2016-2020, 5 294 tirs | moyenne (accord des coaches faible : AC1 0,39) |

## Les faits

### 1. Valeur d'un lieu, au-delà du tir immédiat
- **xT** ([Singh](https://karun.in/blog/expected-threat.html)) : xT(x,y) = s·g + m·Σ T·xT(z,w), où s est la probabilité de tirer depuis la zone, g la probabilité de but sachant le tir, m = 1 − s la probabilité de déplacer le ballon, T la matrice des déplacements. À l'itération 1, c'est un modèle de buts attendus ; à l'itération n, la probabilité de marquer dans les n prochaines actions ; 4 à 5 itérations suffisent à converger. Le lieu vaut donc le tir qu'on peut y faire **plus** ce que la possession peut y devenir. Les valeurs par zone existent en graphique interactif, pas en texte ; la [documentation socceraction](https://socceraction.readthedocs.io/en/latest/documentation/valuing_actions/xT.html) le dit aussi : la chance de marquer ne dépend que du lieu du ballon, et le modèle ne note que les actions réussies qui font progresser en gardant le ballon.
- **VAEP** ([Decroos et coll.](https://arxiv.org/pdf/1802.07127)) : valeur d'une action = variation de la probabilité de marquer moins variation de la probabilité de concéder, sur les 10 actions suivantes ; 11 565 matchs Wyscout. Valeurs d'un seul but donnés en exemple (passe +0,09, dribble +0,05, tir +0,83). Conséquence : une passe vaut peu, un tir vaut beaucoup *quand il aboutit*, mais le calcul ne dit pas combien de passes valent un tir.
- La comparaison KU Leuven (fiche statistiques 04, P10) donne une similarité faible entre xT et VAEP : les deux modèles ne s'accordent pas sur la valeur d'une action.
- **Écart avec la consigne** : la consigne parlait d'un horizon de 2 à 3 actions ; les sources lues donnent 4-5 itérations (xT) et 10 actions (VAEP). Un horizon de 2 à 3 est un choix de simplification du jeu, pas un chiffre publié.

### 2. Tirs par possession
- [Chichester](https://eprints.chi.ac.uk/5037/3/The%20impact%20of%20ball%20recovery%20type%20location%20of%20ball%20recovery%20and%20duration%20of%20possession%20on%20the%20outcomes%20of%20possessions%20in%20the%20English%20Premier%20League.pdf) : 20 matchs de 2017/18, 4 971 possessions : buts 1,1 %, tirs 8,8 %. Possessions de moins de 5 s : tirs 14,4 % (Premier League) et 11,6 % (Liga) ; la durée longue n'améliore pas la part de tirs de façon nette dans ce que j'ai lu.
- [Liverpool JM](https://researchonline.ljmu.ac.uk/id/eprint/28575/7/2026SmithMPhil.pdf) : 808 tirs pour 8 249 possessions, 9,8 % ; 1 161 possessions sans passe et 863 avec 10 passes ou plus (pas de moyenne donnée). Jeunes de moins de 21 ans, codage manuel : poids faible.
- Marqueur indirect : une possession qui commence déjà en zone d'attaque finit en tir 27,5 à 29,5 % du temps. C'est le seul repère « arrivée près du but ». Ce n'est pas « tirs par possession atteignant les 30 derniers mètres ».
- Des tirs à partir de récupérations hautes : 10,7 à 21,3 % selon l'équipe (Opta, Premier League 2024-25, [analyse des styles](https://theanalyst.com/articles/analysing-premier-league-playing-styles-2024-25)) ; récupération à moins de 40 m du but adverse. À lire comme : même une récupération haute ne finit en tir qu'une fois sur 5 à 10.

### 3. Passes en arrière
- Une seule lecture : InStat 2020/21 (voir tableau). La page ne définit pas « arrière » et ne donne aucune zone.
- Le même article (titre : reculer pour avancer) dit que les championnats les plus compétitifs ont plus de passes en arrière : une partie du jeu réel consiste à recycler.
- Études en tracking ou en événements par zone : aucune lue (une étude de formation de 923 possessions de réserve néo-zélandaise ne donne pas de parts).

### 4. Durée d'une possession, séquences
- Stats Perform 2019-20 ([saison](https://www.statsperform.com/wp-content/uploads/2020/08/8-2019-season-review-3.html)) : séquence en jeu ouvert de 6,26 s et 2,55 passes (Burnley) à 14,78 s et 5,41 passes (Man City). Opta 2024-25 : même ordre, mêmes équipes en tête. Définitions : une séquence s'arrête sur une action défensive, un arrêt de jeu ou un tir ; une possession regroupe une ou plusieurs séquences ([The Analyst](https://theanalyst.com/articles/possessions-and-sequences-in-football)).
- Moyenne de championnat de la durée : **non lue** (seules les équipes extrêmes). Étude Wyscout ([JSA](https://content.iospress.com/articles/journal-of-sports-analytics/jsa200581)) : environ 5,5 événements par possession (avec au moins 3 passes), environ 306 possessions par match ; unité à vérifier (match entier ou équipe).
- Contradiction possible avec fiche 02 (possession individuelle 2,49 s, D14) : ce n'est pas la même mesure (porteur seul contre équipe).

### 5. Tirer ou continuer à 12-18 m
- Part et efficacité du tir lointain : voir fiche 06 (31,7 %, 4,2 %).
- **[Leaving Goals on the Pitch](https://arxiv.org/pdf/2104.03252)** (StatsBomb, Premier League 2017/18 et 2018/19, article publié) : modèle de décision tir contre déplacement sur une grille ; conclusion : tirer maintenant est souvent meilleur devant le centre et le long de la surface, parce que déplacer d'abord, surtout vers l'aile, **baisse** la chance de but plus tard ; les équipes tirent probablement trop peu de loin (tirs hors surface en baisse d'environ 20 % de 2013/14 à 2018/19). Tirer 10 % de plus des bonnes zones : environ un demi-but par saison par équipe. Limite : modèle sur un état de jeu simplifié, erreur relative de 11 % ; c'est une recommandation d'analystes, pas un comportement observé de joueur.
- **[Finishing Space Value](https://mdpi.com/2075-4663/12/8/208)** : les coaches jugent la chance d'un tir selon le lieu, l'espace libre (surface de Voronoï) et la distance au défenseur le plus proche ; une règle « tire si la valeur dépasse un seuil » colle mieux aux coaches qu'un classement des options.
- **Patience, valeur de garder le ballon** : **aucune mesure** de ce qu'un joueur réel gagne en continuant. Les sources de coaching de la fiche 08 (sujets 5 et 8) décrivent recycler, changer d'aile, attendre la supériorité, sans chiffre.
- Tir de loin en réalité : décidé surtout par des milieux (près de 75 % des buts hors surface, fiche 06 S3), à l'espace devant eux, pas par une règle de distance seule.

## Ce qui varie
- La durée et le nombre de passes par séquence : de 2,5 à 5,4 passes et de 6 à 15 s selon l'équipe ; une équipe de possession et une équipe directe ne se ressemblent pas.
- La part de tirs hors surface selon l'époque (48,2 % en 2005-06, 31,7 % en 2024-25).
- La part de passes en arrière selon le championnat (29,6 à 36,5 %) et l'équipe (24,0 à 41,6 %).

## Ce que ça implique pour le jeu
Principe de Raphaël : reproduire le comportement ; les chiffres sont des signaux de défaut.
- **Comportement 1 : le lieu vaut ce qu'il permet ensuite, pas seulement le tir.** Source : xT (4-5 itérations) et VAEP (10 actions). Le diagnostic du 21 décembre (cause 1) dit que le jeu n'a que la chance du prochain tir : c'est exactement l'itération 1 du xT, que Singh décrit comme un simple modèle de buts attendus. Piste : donner au lieu une valeur à deux ou trois coups (probabilité de tirer, de déplacer, puis valeur du lieu atteint). Valeurs par zone à calculer par le jeu lui-même, jamais copiées : **sans source**.
- **Comportement 2 : la patience a une valeur seulement si le tir immédiat est mauvais.** Source : « Leaving Goals » (tirer devant le centre est souvent meilleur que déplacer à l'aile) et Finishing Space Value (espace libre, adversaire proche). Donc : à 12-18 m, axe central, espace devant le tireur et défenseur à plus de 1 m : tirer est réaliste ; avec défenseur à moins de 1 m ou tireur en bout de course : continuer. Un porteur seul qui tire à la première décision sur 35 % des décisions : signal de défaut, car la patience n'est pas un choix mesuré mais est décrite par les coaches (fiche 08).
- **Signal de défaut : 0,55 tir par possession arrivée à moins de 25 m (diagnostic).** Repère réel indirect : 8,8 à 9,8 % des possessions finissent en tir, 27,5 à 29,5 % si elles commencent en zone d'attaque. Le moteur est donc environ cinq fois au-dessus pour les possessions arrivées, mais **la comparaison n'est pas équivalente** (« arrivée à moins de 25 m » n'est pas « commencée en zone d'attaque »). À ne pas lire comme une cible.
- **Signal de défaut : 5,9 % de passes en arrière** contre 30-37 % de moyenne de championnat (définition inconnue, peut-être latérales incluses). 0 % serait un défaut ; 25-40 % par équipe est le contrôle de plausibilité.
- **Durée de possession** : 6 à 15 s par séquence selon l'équipe ; le moteur à 8 s et 3 passes (diagnostic) est dans la plage, il ne faut pas le casser.
- Spécification concernée : `specs/moteur-de-match/principes-etape-2.md` (choix du porteur) et `specs/equilibrage/seuils.md` (aucun seuil ajouté ici : sources insuffisantes).
- **À VALIDER PAR RAPHAËL** : (a) horizon de la valeur du lieu (2-3 actions, simplification du jeu, ou 4-5 comme xT) ; (b) si la perte de la possession après un tir doit coûter (sans source : seule la remarque que les récupérations hautes finissent en tir 10 à 21 % du temps).

## Ce qu'on n'a pas pu établir
- Valeurs xT par zone en chiffres (le graphique de Singh et la documentation socceraction n'ont pas de tableau lisible) ; à relire sur la page de Singh ou recalculer avec les données Wyscout ouvertes (licence CC BY 4.0, fiche statistiques 04 §E) : un travail pour un agent qui peut exécuter du code.
- Tirs par possession atteignant les 30 derniers mètres, entrées dans la surface et possessions par match d'une équipe en valeur de championnat complet (recherche sans résultat ; la durée de possession moyenne de championnat non plus).
- Parts de passes vers l'arrière et latérales par zone.
- Le choix tir/continuer chez un vrai joueur, en fréquence : seulement des modèles d'analystes et des évaluations de coaches.
- Contradictions : horizon 2-3 (consigne) contre 4-5 et 10 (sources) ; 306 possessions par match (Wyscout, avec filtre) contre 206 (U21) contre 226 (moteur) : définitions différentes.
- Les valeurs de l'étude de Chichester viennent d'un fournisseur non relevé, sur 20 matchs seulement.
