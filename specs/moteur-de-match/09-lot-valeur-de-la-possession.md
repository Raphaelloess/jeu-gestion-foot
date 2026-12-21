# Lot « valeur de la possession » : ce qu'un lieu peut devenir, le même tir partout, garder lu dans le duel, le tir qui consomme la possession, la patience (R164 à R169)

## Reprise du 21/12 : le duel prévu devient celui du moteur (DP1 à DP5), le coût, la place de R164 et R165

Écrit le 2026-12-21 par `design-tactique`, après la mesure du lot (LISEZMOI, « La valeur de la possession »). **Spécification seulement, rien n'est codé.** Cette section **remplace**, quand son interrupteur est allumé, le bloc « Le duel prévu » de la section 2 et le texte de R166 et R167 ; le reste du lot (R164, R165, R168, R169) ne change pas. **Aucun chiffre n'est visé** : ni les 72 buts, ni les 6,5 % de pertes, ni les 1816 arrêts ne sont des cibles ; on demande que le porteur prévoie **ce que le moteur fera**, avec les mêmes fonctions, et on regarde après ce qui en sort.

**En bref, pour Raphaël.** Le porteur croyait ne presque jamais perdre le ballon en conduisant (0,1 %), alors que le moteur le lui prend 6,5 fois sur 100. Il voyait le bon défenseur et le bon contact, mais il calculait la chance du tacle **une seule fois, au premier contact, en se croyant lancé à pleine vitesse** : le défenseur lui paraissait « de côté » ou « de dos », donc trop faible pour tacler. Dans le moteur, le porteur part de l'arrêt, ou se fait arrêter net par le corps du défenseur (R155), et le défenseur retente le tacle à chaque dixième de seconde : il finit par se trouver de face, porteur à l'arrêt, et tacle. La règle réécrite fait jouer au porteur, dans sa tête, **les mêmes pas que le moteur** : même façon de courir, même corps qui bloque, même cible du défenseur, même test du tacle à chaque pas. Une seule différence reste voulue : le porteur ne connaît pas l'agressivité de la défense d'en face (À VALIDER C, inchangé).

### R.1 Pourquoi le duel prévu se trompe : ses hypothèses face au moteur

Lu dans `LeDuelPrevu.cs` (le duel prévu), `TaclerEtDribbler.cs` et `LeDefenseurDesigne.cs` (R80, R102, `CiblerLesDefenseursDesignes`), `PhysiqueDuPas.cs` (R8, `DeplacerLeJoueur`), `CorpsQuiBloque.cs` (R155), `ChanceDuDuelAuSol.cs` (R83), `LePorteurDecide.cs` (calendrier des décisions). Réglages lus dans `agents.json` : `tacle.distance` 1,5 ; `tacle.seuil` 0,50 ; `duel_sol.base` 0,50, `poids_angle` 0,15 (face 60°, dos 120°), `poids_vitesse` 0,10, `ecart_vitesse` 4, `vitesse_direction` 0,5 m/s ; `corps.rayon` 0,5 ; `decision.periode` 5 ; `deplacement.part_demarrage` 0,25.

| N° | Le duel prévu supposait | Le moteur fait | Effet sur la chance du défenseur Pdef |
|---|---|---|---|
| E1 | **Un seul test**, au premier pas où l'écart passe sous 1,5 m (PV-9) ; sous le seuil à ce pas, « aucune perte » pour toute la conduite. | R80, précision du 2026-12-11 : « le test est refait **à chaque pas** », tant que le désigné est à 1,5 m ou moins, hors délai de R84. | Le premier pas est le plus défavorable au défenseur (porteur lancé) ; les suivants ne sont jamais lus. **Cause principale** de « contact prévu 73,7 %, tacle prévu 1,0 % ». |
| E2 | Le porteur est **à la vitesse de conduite dès le premier pas** (vP = v_c constant, 5,6 m/s). | R8 : il accélère depuis sa vitesse de la photo, de 0,5 m/s par pas au départ arrêté (attributs 50 : a = 4 m/s², × 1,25 de démarrage) ; sous 0,5 m/s, R83 prend pour direction de jeu **la direction du but**, pas celle de la course. | Prévu : e = −1 (−0,10) et l'angle lu sur la course (une conduite de côté met le défenseur « de côté », 0, ou « de dos », −0,15). Joué : porteur lent, e proche de 0 ou positif, défenseur côté but donc « de face » (+0,15). Écart de 0,25 à 0,40 sur Pdef aux mêmes places. |
| E3 | La trajectoire **traverse** le défenseur. | R155 : le porteur s'arrête à 0,5 m d'un adversaire devant, **vitesse nulle**, sa conduite finit, il redécide au pas suivant (1816 arrêts par match avec le lot). | Porteur arrêté face au défenseur : Pdef de face, e ≥ 0, soit 0,65 et plus (attributs égaux) : le tacle part. Le duel prévu ne voit jamais cet état. |
| E4 | Le défenseur « arrivé » est **à l'arrêt** (PV-8). | R8 : il a la vitesse que sa course lui laisse ; R152 le fait suivre le porteur à 1,5 m, R124 le freine hors zone. | e prévu trop bas quand il arrive lancé (jusqu'à −0,175 sur Pdef pour un défenseur à 3 m/s face à un porteur arrêté). |
| E5 | Le défenseur va **en ligne droite** vers le porteur, ne recule jamais, s'arrête à 1,5 m s'il est couvert, sinon à 2 m (PV-6). | `CibleDuDesigne`, à chaque pas : le cadrage côté but, intérieur (R98, R120), l'engagement à 1,5 m s'il est couvert en zone (R152), le cadrage s'il presse sans couverture (R102), le freinage d'approche (R124). | Positions fausses, donc angle et contact faux. |
| E6 | La couverture se lit sur les partenaires **figés** de la photo. | Le couvreur court vers son point (R153 en zone, R121 hors zone : R156 le prévoit déjà dans Π) ; la ligne recule (R151) ; R127.4 lève R102 après un mauvais contrôle (`R102Levee`). | Un défenseur « seul » à la décision est couvert trois pas plus tard : le moteur tacle, le duel prévu non (« pas couvert : aucune perte »). |
| E7 | Le test du pas k se fait sur X(k), Y(k), **après** le k-ième déplacement. | Le tacle d'un pas se décide sur la photo du début du pas ; le premier se décide sur **la photo même de la décision** du porteur (il est commun à la conduite et à l'attente ; seule une frappe le rend sans objet, R114). | Un pas de décalage ; le tacle immédiat d'un défenseur déjà à 1,5 m n'est pas lu au bon état. |

**Ce que le compteur (c) mesurait mal** (à corriger avant toute conclusion, R.5) :
- M1. **L'horizon de 9 pas dépasse la conduite** : le porteur redécide au pas 5 (`decision.periode`), ou au pas qui suit un arrêt par un corps. Une perte dans un **dribble** que le porteur a choisi après l'arrêt (R47) est comptée comme perte de la conduite d'avant. La part de ces pertes n'est pas connue : elle se mesure (R.5).
- M2. **Biais de sélection** : seules les options choisies sont suivies, et le porteur choisit justement celles que sa prévision croit sûres ; une prévision fausse se concentre donc dans les options choisies. La comparaison doit se lire aussi par tranches de perte prévue (R.5).

**Cas chiffré, l'autre bouge (S117, nouvelle scène).** A7 porteur en (75 ; 0), **arrêté** (vitesse nulle : il vient d'être bloqué par R155 ou de recevoir). B6 désigné en (76,4 ; 0), à 1,4 m, **court vers A7 à 3 m/s**. B4 en (80 ; 3), figé : il couvre (u 80 > 75, à 5,83 m ≤ 8). Attributs 50, consignes au cran 3 (A = 0). Option étudiée : conduite de côté, direction (0 ; −1).
- **Ancien duel prévu (conduite)** : X(1) = (75 ; −0,56), porteur supposé à 5,6 m/s ; B6 n'avance que de 0,008 m (il s'arrête à 1,5 m), « arrivé », vitesse nulle. Direction de jeu (0 ; −1), défenseur vu à 111,8° : **de côté**, a = 0 ; e = borner(−5,6 / 4) = −1. **Pdef = 0,50 − 0,10 = 0,40 < 0,50 : aucun tacle, p = 1.**
- **Ancien duel prévu (attente)** : contact au pas 1, B6 supposé à l'arrêt : de face, e = 0 : Pdef 0,65 ; perte 0,65 × 0,90 = **0,585**.
- **Le moteur (et DP1 à DP5)** : le tacle se décide sur la photo de la décision. A7 à 0 m/s (sous 0,5 m/s : direction du but) ; B6 dans l'axe du but : **de face**, a = +1 ; e = (3 − 0) / 4 = 0,75. **Pdef = 0,50 + 0,15 + 0,075 = 0,725 ≥ 0,50**, B6 couvert : TACLER au premier pas, quelle que soit l'option du porteur (sauf une frappe, R114). Pfaute de face 0,10. **Perte = 0,725 × 0,90 = 0,6525**, pour la conduite **et** pour l'attente.
- Variante `seul` (B4 retiré, un partenaire de B6 posé en (95 ; 15), loin) : B6 n'est ni couvert ni dernier : aucun geste au premier pas ; la suite dépend de sa cible (R102 : cadrage) et du couvreur qui vient (R153 si la scène est en zone) : **les nombres de la suite se lisent dans le journal du moteur, pas à la main** (DP5).

### R.2 Les règles réécrites

**Notations.** E_0 : la photo de la décision (porteur P0, sa vitesse de la photo). E_j : l'état projeté après j pas. « La fonction du moteur » : la même fonction de code, appelée sur E_j, ou une copie tenue identique au dernier chiffre par un test (comme `PasDeLaCopie` de `CourseAuBallon.cs`, test P14).

**Le duel prévu, version moteur** (une fonction, lue par R166 et R167 ; remplace les points 1 à 7 du bloc « Le duel prévu » de la section 2).

DP1. **Le défenseur D.** Le désigné de E_0 en place sur le porteur, avec l'option et le partenaire X de sa désignation (ceux que lit `CiblerLesDefenseursDesignes`). Sans désigné : celui que la fonction de désignation du moteur (R75, R115, R126) choisirait sur E_0, sans écrire d'état (PV-7 réécrit). Jamais le gardien, jamais un éliminé, jamais l'adversaire exclu par un dribble. Personne : aucune perte. D reste le même pendant tout l'horizon (PV-7 : un changement de désigné n'est pas prévu ; c'était juste 74,5 fois sur 100).

DP2. **Pas par pas**, j = 1 … m, dans l'ordre du moteur :
1. **Le test du tacle, sur E_{j−1}** (E7) : exactement la condition de `CiblerLesDefenseursDesignes` : (`R102Levee` ou `CouvertOuDernier`) **et** `TacleSelonR80`, avec **A = 0** (PV-5 : la seule différence voulue). Pdef est celle de `ChanceDuDuelAuSol.Estimer` sur E_{j−1}, avec les vitesses de E_{j−1} (plus de vitesse imposée : PV-8 retiré). Distance, délai de R84 et élimination : ceux de R80, au pas joué correspondant.
2. **Si le geste est donné** : perte = Pdef × (1 − Pfaute), Pfaute de R82 avec A = 0 ; la prévision s'arrête (le délai de R84, 10 pas, protège le porteur du reste de l'horizon ou presque ; un second tacle n'est pas lu : PV-9 réécrit).
3. **Sinon, les déplacements du pas** : le porteur par **R8** vers la cible de son geste (conduite : D de R44, part de vitesse `conduite.part_vitesse` ; attente : la cible que la Physique donne à TEMPORISER), depuis sa place et sa vitesse de E_{j−1} ; D par **R8** vers `CibleDuDesigne`(E_{j−1}) avec l'allure que `CiblerLesDefenseursDesignes` lui donne (R124 compris) ; puis **R155** sur le porteur (même géométrie que `CorpsQuiBloque`, adversaires de E_j). Les autres joueurs : leurs places dans Π(X_j, 0,1 j) de R141 avec R156 (couvreur, ligne qui recule), D étant exclu de Π et remplacé par sa place et sa vitesse calculées ici (PV-11, nouveau).
4. **Arrêt par un corps** (R155 au pas j_b) : la conduite finit là (E3) ; la prévision de **cette** option s'arrête après le pas j_b (le test sur E_{j_b} appartient à la décision suivante, qui le lira dans sa propre attente ou conduite).

DP3. **R8 et R155 hors de la Physique** : la Décision n'a pas le droit d'appeler la Physique. Les deux calculs passent dans l'état commun (`Match.Agents.Etat`), en un seul exemplaire appelé par la Physique et par la Décision, comme `ChanceDuDuelAuSol` ; à défaut, une copie gardée identique par un test (modèle P14). Aucun changement de résultat pour la Physique : les empreintes éteintes restent au bit près.

DP4. **p_garde = 1 − perte**, sans `bornerP` ; aucun geste dans l'horizon : 1. Aucun tirage. Notes du porteur : `presseur_du_duel`, `tacle_au_pas` (j, ou rien), `pdef`, `perte`, et `arret_par` (numéro de l'adversaire de R155, ou rien).

DP5. **Exactitude** (test, R.5) : sur une scène où ne bougent que le porteur, D et des joueurs que Π place à leur vraie place (les autres figés), consignes au cran 3 (A = 0), le geste imposé au porteur étant l'option prévue, le pas du tacle, Pdef et l'arrêt R155 prévus sont **ceux du journal du moteur, au bit près**.

**R166 (réécrite).** Allumée avec l'interrupteur DP (ci-dessous) : pour chaque conduite (R44 ; `conduite_aile` de R147), p = p_garde de DP1 à DP4, porteur conduit vers D de R44. **Horizon et lieu, comme le moteur** : m = le premier pas où R8 amène le porteur en D, ou j_b s'il est arrêté par un corps ; borne de sûreté 30 pas (3 s ; non atteinte à 5 m : parti arrêté, attributs 50, R8 donne 0,50 ; 0,98 ; 1,44 ; 1,88 m/s… et 5 m au 16e pas environ, un peu plus avec le freinage d'arrivée ; au-delà de 10 pas, un second tacle reste non lu, PV-9). **Le lieu de la conduite** (R141, 2 ; et V_n de R164) devient le point d'arrêt B au temps 0,1 j_b s'il y a arrêt, sinon D au temps 0,1 m (au lieu de t_D = `conduite.distance` / v_c, qui supposait la pleine vitesse dès le départ : E2). Plus de `conduite.perte_fermeture` ni `conduite.perte_pression` dans la note (chargées pour l'état éteint).

**R167 (réécrite).** Même fonction pour la temporisation : le porteur suit R8 vers la cible de TEMPORISER (il freine depuis sa vitesse de la photo, il ne s'arrête pas d'un coup), m = `decision.periode`. Remplace p_t de R141, 3 dans R141, R144 et R169.

**Interrupteur.** Un seul, pour la fonction : propriété `AvecDuelPrevuCommeLeMoteur`, clé `duel_prevu_comme_le_moteur`, exige R166 ou R167 (sans elles, sans effet). Éteint : le duel prévu du 21/12 (section 2), au bit près, pour comparer. `--avec-valeur-de-la-possession` l'allume avec les six autres.

**Comportement réel reproduit** : P3 (fiche 05, T1 et point 3 : « retarder ; engager si un partenaire couvre ou si l'on est le dernier » ; T1 décrit aussi un défenseur qui attend son moment pour engager ; chapitre 7, « Duels et défense » : attributs, angle, écart de vitesse). Lecture **tranchée sur source** (pas renvoyée à Raphaël) : « le défenseur engage » se lit « R80 à chaque pas », puisque c'est ce que le moteur fait déjà et que la fiche décrit un défenseur qui attend son moment, pas un test unique.

**Points sans source après la reprise** : PV-5 (A = 0, inchangé, À VALIDER C) ; PV-7 réécrit (le désigné de E_0 garde le rôle) ; PV-9 réécrit (un seul tacle lu, au lieu d'un seul contact) ; **PV-11** (les joueurs autres que D suivent Π avec R156, pas la Décision complète du moteur) ; **PV-12** (pour la conduite, le lieu suit le moteur jusqu'en D même si le porteur redécide au pas 5 : la note de R141, 2 vaut l'arrivée en D). **Retirés** : PV-6 (remplacé par `CibleDuDesigne`), PV-8 (remplacé par R8).

### R.3 Le coût : le réduire sans changer un seul résultat

Constat (LISEZMOI) : 50 s → 35 min 18 s pour 20 matchs différenciés (26 fois en temps de calcul, deux matchs ayant tourné seuls) ; lieux évalués × 25 (3,35 millions par match) ; 2,97 millions de chances du même tir ; ablations : 188 s avec tout, 80 s sans R165, 88 s sans R164. La mémoire des valeurs ne sert jamais (0 relecture) : elle ne garde que V_k pour k ≥ 1, c'est-à-dire les lieux des options, qui sont tous différents ; les V_0 des passes suivantes ne sont pas gardés, et deux options ont deux photos projetées Σ différentes (le presseur n'y est pas au même endroit) : aucune V_0 n'est partagée à l'identique. Une part du coût vient aussi de l'erreur du duel prévu (trois fois plus de conduites, donc de décisions près du but) : elle tombera avec R.2, mais ce n'est pas une réduction « à résultat égal ».

**Réductions exactes proposées** (chacune avec son test : mêmes notes, mêmes empreintes avec et sans, comme `SansReductionsDeLaPossession`) :
- C1. **Borne vraie avant V_0 dans S_k.** Pour chaque passe de suite, p_j et Qadv(E_j) sont déjà connus avant la valeur du lieu ; calculer d'abord une **borne haute vraie par construction** de V_0 du receveur : max(chance de tir majorée ; Qcourse majorée ; B), la chance majorée étant la formule de `ChanceDuTir` où chaque facteur que la défense ou le gardien ne peut que baisser est pris à sa valeur la plus haute (à écrire par `tech-moteur-ia` la formule sous les yeux). Si p_j × borne − perte ≤ meilleure note déjà trouvée, la passe est écartée sans calculer ni Σ', ni Π, ni les 81 visées. **Si aucune borne vraie ne s'écrit, ne rien faire** : une borne « presque toujours vraie » est interdite.
- C2. **Ordre des passes par borne décroissante**, pour que le seuil monte vite : le maximum ne dépend pas de l'ordre ; à égalité de note, garder la passe que l'ordre d'origine donnait la première (R49), pour que `SuiteDe` ne change pas.
- C3. **Ordre des 81 visées** : commencer par la visée qui a gagné au lieu le plus proche déjà calculé pour ce tireur dans la même décision ; « acquis » monte plus tôt, `MeilleureSomme` coupe plus tôt. La somme rendue (la plus grande) ne dépend pas de l'ordre.
- C4. **Duel prévu sans simulation quand aucun tacle n'est possible** : si |Y_0 − P0| − course maximale de D sur m pas − course maximale du porteur sur m pas > `tacle.distance`, perte = 0 sans dérouler DP2 (exact : D ne peut pas arriver à portée).
- C5. **Les options d'une décision en parallèle** (plusieurs cœurs pour un match) : exact si chaque option a sa propre mémoire et ses compteurs, additionnés dans l'ordre des options ; aucun tirage n'a lieu dans ces calculs. À ne faire que si C1 à C4 ne suffisent pas.
- **Rien d'autre** : ni moins de visées, ni profondeur baissée, ni horizon raccourci (À VALIDER D, inchangé).

**Ce qu'il faut mesurer** (compteur (f) élargi, hors journal) : temps passé par fonction (V_0 hors tir, chance du même tir, Π et Σ, S_k, duel prévu) ; décisions du porteur par match (E3, E4) pour séparer « plus de décisions » de « plus cher par décision » ; lieux par décision ; visées réellement calculées par chance de tir ; passes de suite écartées par C1 ; duels prévus réglés par C4 ; puis la durée d'un match `base` et du lot de 20 graines, avant et après chaque réduction, avec l'empreinte des graines 42 et 18 inchangée.

### R.4 R164 et R165 restent-elles dans le groupe ?

**Oui, toutes les deux, mais elles ne se jugent qu'après R.2, et une à une.** Raisons :
- **R165** applique la même règle d'or que la reprise : la valeur d'un lieu lit la fonction même du tir (P2). Éteinte, elle change peu le jeu dans les ablations (buts 71,5 contre 76,0 ; tirs à la première décision 30,1 % contre 23,5 %, quatre graines) ; son seul défaut mesuré est le coût (80 s sans elle, 188 s avec) : c'est R.3 qui le traite.
- **R164** porte la cause 1 du diagnostic (P1, xT et VAEP) et la lecture tranchée de la cause 2 c : le coût d'un tir qui consomme la possession est porté par la suite que les autres options comptent ; sans R164, R168 n'a plus ce contrepoids. Sa prévision n'est pas celle du moteur (Π enchaînée, un presseur par coup : PV-1, PV-2), et c'est connu, écrit et sans source : on ne peut pas simuler deux coups du moteur à ce prix. Elle reste, mais elle est mesurée en dernier.
- **Ce que les ablations ne disent pas** : avec le duel prévu faux, aucun effet propre de R164 ou R165 ne se lit (sans R166 ni R167, les tirs à la première décision montent de 49 % à 77 %, sans qu'on sache laquelle des quatre règles le fait). D'où l'ordre de mesure de R.5.

### R.5 Compteur (c) corrigé, tests, ordre de travail

**Compteur (c), réécrit** (signal, jamais une cible) : une conduite ou une attente choisie est suivie **jusqu'à la décision suivante du porteur** (5 pas, ou le pas qui suit un arrêt par un corps), plus jusqu'à 9 pas. Une perte n'est comptée que si le duel est né d'un **TACLER** (déclencheur `tacle` ou `tacle_et_dribble`) ; les pertes dans un dribble du porteur sont comptées à part. Lignes en plus : pertes par tranche de perte prévue (0 ; moins de 0,1 ; 0,1 à 0,3 ; 0,3 à 0,6 ; plus de 0,6), prévue et constatée côte à côte (M2) ; parmi les pertes : tacle prévu au même pas, à un autre pas, pas prévu ; désigné changé dans l'horizon (PV-7) ; arrêt par un corps prévu et constaté (R155).

**Tests de sens du développeur** (en plus de ceux de la section 6) :
1. Interrupteur DP éteint : le duel prévu du 21/12 au bit près (S112, S113 et leurs nombres de la section 6 inchangés) ; tout éteint : les empreintes du LISEZMOI.
2. **S117** (R.1, cas chiffré) : conduite (0 ; −1) et attente, perte 0,6525, tacle au premier pas, Pdef 0,7250 ; avec l'interrupteur éteint : conduite p 1,0000, attente perte 0,5850.
3. **Égalité au moteur (DP5)** : S112, S113, S117 et la variante `seul`, chaque option prévue jouée en geste imposé, autres joueurs figés : pas du tacle, Pdef, perte attendue et arrêt R155 égaux au journal, au bit près. Les nombres de S112 et S113 sous DP sont **ceux du moteur**, écrits par le test, pas à la main.
4. Un porteur parti arrêté vers un défenseur couvert, de face : le tacle prévu arrive au pas où le moteur le donne ; sans couverture ni dernier : aucun tacle prévu, et le moteur n'en donne aucun.
5. DP3 : R8 et R155 appelés par la Physique et la Décision donnent le même dernier chiffre (test du modèle P14).

**Ordre de travail** (`tech-moteur-ia`, avec `tech-moteur-physique` pour DP3) : compteur (c) réécrit d'abord, relevé sur E4 tel qu'il est (pour savoir quelle part des 6,5 % venait de M1) ; DP3 ; DP1, DP2, DP4 ; R166, R167 réécrites ; tests 1 à 5 ; réductions C1 à C4 avec leur preuve d'empreinte ; puis **mesure par étapes, 20 graines, scénario différencié et `base`** : E3 ; E3 + R166 + R167 réécrites ; + R168 + R169 ; + R165 ; + R164 (= E4 réécrit). Chaque étape relève les compteurs (a) à (f) et la durée. **Fini quand** : tests verts, `./simu verifier` passe en entier, le tableau des cinq étapes est écrit dans le LISEZMOI ; un écart entre perte prévue et constatée (compteur c corrigé) de plus du simple au double, par tranche, est signalé avec le point sans source qu'il met en cause (PV-5, PV-7, PV-9, PV-11, PV-12) ; **rien n'est réglé pour le réduire**.

**À VALIDER PAR RAPHAËL (reprise)** : F. Les joueurs autres que le défenseur et le porteur suivent, dans la tête du porteur, la défense projetée Π (couvreur, ligne), pas toute la Décision du moteur (PV-11). *Proposition* : garder ; simuler toute la défense à chaque option coûterait des dizaines de fois plus. G. Si, après R.3, le lot de 20 graines reste trop long, le choix reste celui de À VALIDER D (attendre ou baisser la profondeur), jamais une réduction approchée.

SOURCE : diagnostic du 2026-12-21 sur les tirs (`memoire/seances/2026-12-21-diagnostic-tirs/qualite-realisme.md`, causes 1 à 4) ; `recherche/tactique/11-valeur-de-la-possession.md` (§1 : xT, « probabilité de marquer dans les n prochaines actions », 4 à 5 itérations ; VAEP, 10 actions ; §4 : une séquence s'arrête sur un tir ; §5 : « Leaving Goals on the Pitch », « Finishing Space Value ») ; `recherche/tactique/08-comportements-defense-attaque.md` (sujet 5 : A10, A11, A19 « dribbler, combiner ou attendre une meilleure supériorité » ; sujet 6 : A20, A23 « il n'attend pas un tir parfaitement ouvert » ; sujet 8 : A13, le ballon donné quand la ligne s'ouvre) ; `recherche/tactique/05-jeu-de-tete-tacle-compensation.md` (T1 : le dernier défenseur « doit engager » ; point 3 du « ce que ça implique » : « par défaut retarder ; engager si un partenaire couvre ou si le défenseur est le dernier ») ; `recherche/statistiques/04-passes-controles-choix.md` (P6 : passes en arrière 30 à 37 %, définition inconnue ; P10 : xT et VAEP, principe seul) ; `recherche/tactique/10-tir-et-gardien.md` (§3 : cadrés 37 à 42 %) ; chapitre 7 du doc (« Décision du porteur » : gain attendu × probabilité de réussite, « carte de valeur [...] probabilité de marquer dans les secondes qui suivent » ; « Duels et défense » : le duel se résout par les attributs, l'angle et l'écart de vitesse). Règles voisines : `06-chantier-3-valeur-du-jeu.md` (R140 à R148, Π, B, e), `05-chantier-2-tir-et-gardien.md` (R133, R134), `07-chantier-4-defense-collective.md` (R152, R155, R156), `08-lot-de-corrections-du-diagnostic.md` (R158), `01-etapes-1-2.md` (R37, R38, R44, R45, R80, R82 à R84, R102, R104). Code lu : `ValeurDuJeu.cs` (`ValeurLue`, `NoteEnBut`, `NoteEnButDeLaTemporisation`, `MeilleurePasseDansUneDemiSeconde`), `LePorteurDecide.cs` (`Evaluer`), `ModeleDuTir.cs` (`MeilleureSommeAuSol`, `ChoisirLaVisee`), `ChanceDuDuelAuSol.cs`.

CE QUE LE JOUEUR CHERCHE À FAIRE : que son attaquant, arrivé près du but avec une mauvaise chance de tir, ressorte le ballon, change d'aile ou attende le partenaire qui se démarque, au lieu de tirer à la première touche ; qu'il tire quand la chance est réelle ; et qu'il sache qu'un défenseur seul qui retarde ne lui prendra pas le ballon s'il le garde.

Écrit le 2026-12-21 par `design-tactique`. Spécification seulement, rien n'est codé. **Aucun chiffre n'est visé** : les 121 tirs par match, les 0,55 tir par possession arrivée à moins de 25 m et les 5,9 % de passes en arrière du diagnostic sont des signaux qui ont servi à trouver les défauts, jamais des cibles ni des conditions d'arrêt. **Aucun programme de calcul séparé** : chaque nombre écrit ci-dessous est fait à la main et peut être refait par le développeur ; les constats sans nombre se lisent dans les notes du porteur de la scène (`--notes-du-porteur`).

## En bref, pour Raphaël

| Ce que le diagnostic a vu | Règle | En une phrase |
|---|---|---|
| Une passe ne vaut que le tir que le receveur aura ensuite ; rien ne vaut « la possession continue » | **R164** | Un lieu vaut aussi la meilleure passe que le joueur pourra y faire ensuite : ressortir vers un partenaire qui peut renverser vaut ce renversement. |
| Le tir est jugé sur 81 visées, la valeur d'un lieu sur 3 : le même tir vaut plus quand on le prend que quand on l'imagine | **R165** | La chance de tir d'un lieu se calcule avec la même fonction et les mêmes visées que le tir. |
| Conduire « réussit » 59 fois sur 100 dans la tête du porteur, alors que le moteur ne le dépossède que 2 à 3 fois sur 100 par seconde | **R166** | La réussite d'une conduite se lit dans le duel : le défenseur peut-il l'atteindre, tacle-t-il, et gagne-t-il le duel. |
| Garder le ballon « réussit » 61 fois sur 100 ; le moteur le perd 8 fois sur 100 par seconde | **R167** | Même lecture pour attendre : un défenseur qui retarde à 2 m ne prend pas le ballon. |
| Un tir raté coûte presque rien et rien ne dit qu'il met fin à la possession | **R168** | Le tir écrit ce qui reste après lui : le plus souvent l'adversaire relance, parfois l'équipe reprend le ballon. |
| Attendre ne vaut que le même tir un peu plus tard : le porteur attend puis tire | **R169** | Attendre vaut ce qui peut s'ouvrir (un partenaire, de l'espace), pas le même tir : le tir doit battre la meilleure suite. |

Six interrupteurs, éteints par défaut. Une option de match, `--avec-valeur-de-la-possession`, les allume ensemble. Les « arrivées trop faciles » (cause 3) ne reçoivent pas de règle dans ce lot : section 0, dernier point.

## 0. Ce que le lot change, et ce qu'il ne change pas

- **Cause 1 (le plus fort) : une seule monnaie, le prochain tir.** Lu dans le code : `ValeurLue` donne Q = max(Qtir ; Qcourse ; B) au lieu d'arrivée ; la note d'une passe est p × Q − w (1 − p) Qadv. C'est l'itération 1 du modèle xT, que sa source décrit comme « un simple modèle de buts attendus » (fiche 11, §1). R164 ajoute l'itération suivante : ce que le receveur peut faire du ballon par une passe. R169 retire de l'attente la seule valeur qu'elle avait en trop : le même tir plus tard.
- **Cause 2 (trois avantages de structure du tir).** (a) 81 visées contre 3 : R165. (b) p de garder et de conduire sans rapport avec ce que fait le moteur : R166 et R167, comme R145 l'a fait pour le dribble. (c) Le tir qui ne coûte presque rien : R168 écrit sa branche d'échec ; **lecture tranchée sur source** (VAEP, fiche 11, §1 : la valeur d'une action est la *variation* de la chance de marquer moins celle de concéder) : la possession d'avant le choix est la même pour toutes les options et s'annule ; ce qu'un tir « consomme », c'est la suite que les autres options gardent et qu'il n'a plus. Ce coût est porté par la comparaison elle-même, à condition que les autres options comptent cette suite (R164) ; le tir n'en reçoit pas une seconde fois (sinon il serait compté deux fois, ce que l'essai « perdre coûte la chance qu'on avait » du diagnostic a montré : 137 tirs).
- **Cause 4 (la chance c gonflée × 2).** Hors lot : R158 et R159 (lot précédent) la traitent ; le diagnostic montre qu'elle ne fait pas le nombre de tirs. Ce lot ne touche pas au modèle du tir.
- **Cause 3 (les arrivées trop faciles : porteur dépossédé 2,4 à 4,7 % par seconde).** **Aucune règle proposée.** Raison : le comportement de la fiche 05 (T1) est « retarder par défaut ; engager si un partenaire couvre ou si l'on est le dernier » ; il est déjà dans le moteur (R102, R152) et R160 ferme le porteur libre avant la surface. Une règle « retarder avant la surface » ferait tacler **moins**, pas plus : elle ne répond pas au signal. Et aucune source ne dit combien de fois par seconde un vrai porteur est dépossédé près de la surface : le 2 à 5 % n'a pas de repère. Questions pour la Recherche (section 12, iii à v). Ce lot rend seulement le porteur **conscient** de ce que fait la défense (R166, R167) ; il ne change rien à la défense.

**Hors lot** : le modèle du tir, la défense, les appels (chantier 6), les consignes `tempo` et `patience` de l'éditeur (étape 4 : non lues), la carte « précalculée par simulation » du chapitre 7. Voir section 11.

## 1. Comportements réels reproduits

| N° | Comportement réel | Source, fiabilité | Règle |
|---|---|---|---|
| P1 | Un lieu vaut la chance de marquer dans les actions qui suivent, pas seulement par un tir immédiat ; les joueurs recyclent, changent d'aile et attendent la supériorité ; une part notable des passes va vers l'arrière. | xT (Singh) et VAEP (Decroos et coll.), fiche 11 §1 : **principe établi, aucune valeur par zone lisible** ; fiche 08 sujets 5 et 8 (A10, A11, A13, A19) : **M, qualitatif** ; P6 (InStat, 30 à 37 %) : **f**, signal seulement | R164 |
| P2 | Le porteur juge un tir avec la même lecture qu'il le prenne maintenant ou qu'il l'imagine chez un partenaire : lieu, espace libre, défenseur le plus proche. | Fiche 11 §5 (Finishing Space Value : ce que lisent les coaches) ; chapitre 7 (« probabilité de réussite » estimée) ; principe de R133 (une seule fonction) : **M** ; c'est une règle de cohérence plus qu'un comportement mesuré | R165 |
| P3 | Un porteur ne perd le ballon en le gardant que si un défenseur l'engage et gagne le duel ; le défenseur non couvert retarde, le défenseur couvert ou dernier engage. | Fiche 05 (T1 ; point 3) ; fiche 04 (G2, G3) ; chapitre 7 (« Duels et défense ») : **M** | R166, R167 |
| P4 | Un tir met fin à la séquence ; la plupart des tirs rendent le ballon à l'adversaire (moins de la moitié sont cadrés, le gardien garde ou le ballon sort) ; quelques-uns reviennent à l'attaque (contre, ballon repoussé). | Fiche 11 §4 (« une séquence s'arrête sur [...] un tir », The Analyst) ; fiche 10 §3 (cadrés 37 à 42 %) : **F pour la fin de séquence** ; part de reprise : **sans source** | R168 |
| P5 | Le joueur tire quand la chance dépasse un seuil, sinon il continue ; il n'attend pas un tir parfaitement ouvert, et il n'attend pas pour reprendre le même tir : il attend qu'un partenaire ou un espace s'ouvre. | Fiche 11 §5 (« Leaving Goals » : tirer devant le centre est souvent meilleur que déplacer ; Finishing Space Value : la règle « tire si la valeur dépasse un seuil » colle mieux aux coaches) ; fiche 08 sujet 6 (A23) et sujet 5 (A19) : **M** | R169 |

**Lectures tranchées sur source** (pas renvoyées à Raphaël) :
- **Horizon.** Les sources donnent 4 à 5 itérations (xT) et 10 actions (VAEP). Le jeu en compte trois : l'option du porteur, la passe suivante, le tir (ou la course libre) au bout ; au-delà, la carte de fond B, déjà ancrée sur la conversion des tirs hors surface (C3-1), tient lieu de suite. C'est une simplification, **sans source** (PV-1), choisie pour deux raisons dites : chaque passe de plus multiplie le calcul par une dizaine, et la défense que le porteur imagine (Π : un presseur, les autres figés, C3-3) devient fausse au-delà d'une seconde et demie à deux secondes. La profondeur est une valeur de réglage (`possession.passes_suivantes`) : on peut la remonter sans récrire la règle.
- **« Le tir consomme la possession »** se lit comme la branche d'échec du tir (R168), pas comme un retrait de la valeur d'avant (voir section 0, cause 2 c).
- **« Patience »** se lit comme R169 : l'attente vaut ce qui peut s'ouvrir, pas le même tir. Un porteur non pressé dont la chance est bonne tire tout de suite (Leaving Goals) ; si elle est faible, ses suites (R164) le font jouer autrement. Ce n'est pas une « valeur de la patience » chiffrée, que personne n'a mesurée (fiche 11, §5).

## 2. Les règles

**Notations.** Celles du chantier 3 : repère (u ; v) de l'équipe du porteur, G = (L ; 0), L = 105, d(P) = |G − P| ; B(P) carte de fond ; Badv ; e ; Π(P, t) ; Q(J, P, t) de R141 (avec R142, R143, R156 si allumées) ; Δ = `decision.periode` × 0,1 s ; « brut » : sans `bornerP`. w = `decision.poids_risque` × (1 − s(`risque_passe`) × `passe.part_risque`) de l'équipe du porteur (R37). Pas : 0,1 s. Course(r, v0, a, v_max, t) : Π, 5.

R164. **Un lieu vaut aussi la passe qu'on y fera ensuite.** Allumée (sans effet sans R141). Soit n = `possession.passes_suivantes` (0, 1 ou 2 ; 1 au départ).
1. **Valeur à n passes.** Pour un joueur J de l'équipe du porteur, posé en P au temps t sur une photo projetée Σ (Π(P, t), celle que Q(J, P, t) construit ; construite aussi quand Q n'en a pas besoin, lieu à plus de `tir.distance_max`) :
   - V_0(J, P, t) = Q(J, P, t), la valeur de R141 (R165, R168 compris si allumées) ;
   - V_k(J, P, t) = max( V_0(J, P, t) ; S_k(J, P, t) ), pour k ≥ 1 ;
   - **S_k(J, P, t)**, la meilleure suite : sur la scène vue par J dans Σ (`Regarder(Σ, J)` : J porteur, en P, vitesse nulle), pour chaque passe au sol et chaque passe lobée de J vers un partenaire vu (R33 avec la `vision` de J, R37 pour le hors-jeu lu sur Σ ; le porteur de la décision est un partenaire comme un autre, à sa place de Σ), la note p_j × V_{k−1}(J_j, L_j, t_j) − w × (1 − p_j) × Qadv(E_j), avec p_j de R37 ou R38, L_j, E_j et t_j de R141, 2 (passe au sol : la rencontre W, E = W, t_j = vol jusqu'à W + `controle.delai` × 0,1 ; lobée : D, d / `passe.lobee_vitesse` + `controle.delai` × 0,1), Qadv de R143. S_k est la plus haute de ces notes ; aucune passe possible : S_k = −∞.
   - **La photo du coup suivant** : V_{k−1}(J_j, L_j, t_j) se calcule sur Π appliquée à Σ (et non à la photo du pas) : Σ tient lieu de photo, J_j y est posé en L_j, le presseur de cette passe (Π, 2, cas « sinon ») part de sa place dans Σ, le gardien aussi, et t_j est le temps **de ce coup seulement**. Les places s'enchaînent ainsi d'un coup à l'autre ; chaque coup a son presseur, les autres restent où le coup d'avant les a mis (PV-2).
   - Aucune préférence tactique, aucun bruit, aucun tirage dans S_k (comme N* de R144) ; rien n'entre dans les options, ni dans `prevues`, ni dans `details` : R48 et R104 ne se décalent pas.
2. **Ce que lisent les options du porteur** (R140, 2 ; à la place de Q) :
   - passes au sol et lobées : V_n(J, L, t_D) au lieu de Q(J, L, t_D) ;
   - conduites (R44, R147) et dribble (R145) : V_n(P0, D, t_D), le porteur posé en D (avec X exclu de Π et de tous les coups suivants pour le dribble) ;
   - centre (R146) : inchangé (Q_centre = Q de J2 ; la remise de la tête est déjà un coup) (PV-3) ;
   - temporisation : N* de R144 se calcule avec V_n au receveur, comme les passes du porteur ; la part « rester » est celle de R141, 3 ou de R169.
3. **Seules des passes** comptent comme suite (au sol et lobées : le recyclage, le changement d'aile). La conduite du receveur est déjà lue par R142 (course libre) ; son dribble et son centre ne sont pas lus (PV-3).
4. **Ce que le porteur lit** : les mêmes positions, la même vision, les mêmes fonctions que pour ses propres passes ; il ne voit pas les courses futures de ses partenaires dans les coups suivants (ils sont posés à vitesse nulle dans Σ, R144 seule lit les vitesses).
5. **Réductions exactes** (aucune option écartée par une estimation) : (a) mémoire de V_k par (joueur, lieu, temps, k, photo projetée), pour une même décision ; (b) dans S_k, pour chaque passe, p_j et Qadv(E_j) d'abord ; la chance de tir du lieu reçoit comme « acquis » le seuil (meilleure note déjà trouvée + w (1 − p_j) Qadv(E_j)) / p_j : une visée dont la somme sans contre est sous ce seuil n'a pas besoin de son contre (sa note ne peut pas devenir la plus haute) ; (c) au-delà de `tir.distance_max`, Qtir = 0 sans calcul (R141, 1).
6. **Notes du porteur** : composante « suite » quand S_n > V_0 ; champs `V0`, `Suite`, `SuiteDe` (« passe_lobee 7 ») pour chaque option qui lit V_n.
- Éteinte : Q de R141 partout, au bit près. *Comportement réel* : P1. **Sans source** : PV-1 (n = 1), PV-2 (un presseur par coup), PV-3 (passes seules comme suite ; centre inchangé).

R165. **Le même tir partout.** Allumée (sans effet sans R141 ; exige R133). Partout où une valeur lit une chance de tir — Qtir de R141, la chance au bout de la course libre (R142), QtirAdv (R143) —, la chance est **c(J, Σ)**, la plus grande somme brute de `ChanceDuTir` sur **les candidats de R134** (`tir.nombre_de_points` largeurs × 3 hauteurs × 3 vitesses ; R134 éteinte : le seul point de R42 à pleine vitesse), avec la lecture estimée de R158 si elle est allumée : exactement la fonction qui donne c au tir du porteur (R140, 1).
1. `menace.points_de_tir` n'est plus lue quand la règle est allumée (elle reste chargée pour l'état éteint).
2. Code : une fonction `ModeleDuTir.MeilleureSomme(photo, tireur, acquis)` qui parcourt les candidats de `ChoisirLaVisee` (ou le point de `ViseeImposee`, R134 éteinte) et rend la plus grande somme, avec la réduction exacte de `MeilleureSommeAuSol` (contre non cherché pour une visée dont la somme sans contre est sous « acquis »). Le cache de `ChoisirLaVisee` n'est pas touché.
3. **Test exact** : avec acquis = 0, `MeilleureSomme` = `ChoisirLaVisee(...).Somme`, au bit près, sur trois photos (S83, `s59`, S116).
- Éteinte : 3 points au sol (R141, 1). *Comportement réel* : P2. **Sans source** : aucune de plus (C3-6 est retiré par la règle).

> **Reprise du 21/12** : ce bloc, R166 et R167 sont remplacés par DP1 à DP5 et R166, R167 réécrites (section « Reprise du 21/12 », en tête) quand `duel_prevu_comme_le_moteur` est allumé ; ils restent l'état éteint de cet interrupteur. Leurs erreurs face au moteur : E1 à E7 de la reprise.

**Le duel prévu** (une seule fonction, lue par R166 et R167). Pour le porteur P0, une trajectoire X(0) = P0, X(1), …, X(m) (une position par pas) et sa vitesse vP (vecteur, constante) :
1. **Le presseur D** : le défenseur désigné en place sur le porteur dans la photo (comme Π quand le porteur garde le ballon), réaction r = 0, v0 = sa vitesse de la photo projetée sur la direction D → P0, bornée à 0. Sans désigné en place : l'adversaire de champ au plus petit temps d'accès (2.2f) au point de cadrage K(P0), réaction r = la sienne, v0 = 0 (PV-7). Jamais le gardien, jamais un éliminé (R84), jamais l'adversaire exclu par un dribble. Personne : aucune perte.
2. **Jusqu'où il vient** : δ_k = `tacle.distance` si CouvertOuDernier(D) (R102 : (a) un partenaire de champ non éliminé plus près de son but que X(k), à `retard.distance_couverture` ou moins de X(k) ; (b) aucun partenaire de champ plus près de son but que X(k)), lu sur la photo (D à Y(k − 1)) ; sinon `defense.distance_cadrage` (il retarde, R102 corrigé). PV-6.
3. **Pas par pas**, k = 1 … m : d_k = Course(r, v0, a, v_max, 0,1 k) − Course(r, v0, a, v_max, 0,1 (k − 1)) (a et v_max de D, R7) ; g = |X(k) − Y(k − 1)| ; s_k = min(d_k ; max(0 ; g − δ_k)) ; Y(k) = Y(k − 1) + s_k × (X(k) − Y(k − 1)) / g (Y(0) = place de D dans la photo). D est **arrivé** au pas k si s_k < d_k.
4. **Contact** : le premier k tel que |X(k) − Y(k)| ≤ `tacle.distance` et que ni P0 ni D ne sont dans le délai de R84 à ce pas. Aucun contact jusqu'à m : aucune perte. **Un seul contact** est lu dans l'horizon (le délai de R84, 10 pas, le couvre ; PV-9).
5. **Au contact** : une photo de contact (P0 en X(k), vitesse vP ; D en Y(k), vitesse nulle s'il est arrivé, sinon d_k / 0,1 dans la direction de son pas (PV-8) ; les autres à leur place). Pdef = `ChanceDuDuelAuSol.Estimer`(photo de contact, P0, D).ChanceDuDefenseur, la formule de R83 que la Physique emploie. **Tacle prévu** si Pdef ≥ `tacle.seuil` (A = 0 : le porteur ne connaît pas l'agressivité adverse, PV-5) **et** CouvertOuDernier(D) au contact (R102). Sinon, aucune perte (il retarde).
6. **Perte** = Pdef × (1 − Pfaute), Pfaute = borner(`faute.base` + `faute.part_dos` × [a = −1] ; `faute.min` ; `faute.max`) (A = 0 ; une faute laisse le ballon à l'équipe du porteur, R82). **p_garde = 1 − perte**, sans `bornerP` (aucun contact : p = 1, comme dans la Physique).
7. Aucun tirage. Notes du porteur : `contact` (pas, ou rien), `presseur_du_duel`, `pdef`, `perte`.

R166. **La conduite lue dans le duel.** Allumée (sans effet sans R140). Pour chaque conduite (R44 ; `conduite_aile` de R147), p = p_garde du duel prévu avec X(k) = P0 + min(v_c × 0,1 k ; `conduite.distance`) × u (u : la direction de la conduite), vP = v_c × u, m = plafond(t_D / 0,1), t_D = `conduite.distance` / v_c (R141, 2). Plus de `conduite.perte_fermeture` ni de `conduite.perte_pression` dans la note (chargées pour l'état éteint). D, Q, E, la note de R140, 2 ne changent pas.
- Éteinte : p de R44. *Comportement réel* : P3. **Sans source** : PV-5 à PV-9.

R167. **Attendre lu dans le duel.** Allumée (sans effet sans R141). La temporisation : p_t = p_garde du duel prévu avec X(k) = P0 pour tout k, vP = 0 (il s'arrête pour attendre ; PV-8), m = `decision.periode`. Elle remplace p_t de R141, 3 dans la note de R141 et dans celle de R144 (et de R169).
- Éteinte : p_t = bornerP(1 − `temporisation.perte_pression` × π(P0, Δ)). *Comportement réel* : P3. **Sans source** : PV-5 à PV-9.

R168. **Le tir écrit ce qui reste après lui.** Allumée (sans effet sans R140). r = `tir.part_reprise`.
1. **Note du tir** (à la place de R140, 1) : c + (1 − c) × ( r × B(P0) − (1 − r) × `valeur.plancher` ) + préférences × e. La branche d'échec : une part r où l'équipe du tireur reprend le ballon près du lieu du tir (contre qui revient, ballon repoussé), valant la carte de fond de ce lieu ; le reste, l'adversaire relance de son camp (C3-8 : la valeur de sa possession au plancher).
2. **Même écriture pour un tir imaginé** : partout où une chance de tir c_L devient une valeur (Qtir de R141, la chance au bout de la course libre de R142, et QtirAdv de R143 vue par l'adversaire, avec Badv), elle devient c_L + (1 − c_L) × (r × B(lieu) − (1 − r) × `valeur.plancher`) ; puis Q = max(…) comme avant.
3. La ligne `tir` du journal ne change pas (`p_estime` = bornerP(c)).
- Éteinte : c − (1 − c) × `valeur.plancher` ; chances de lieu brutes. *Comportement réel* : P4. **Sans source** : PV-4.

R169. **Attendre ne vaut pas le même tir.** Allumée (sans effet sans R141). Dans la note de la temporisation (R141, 3 et R144), la part « rester » n'est plus Q(P0, Δ) mais **max(Qcourse(P0, Δ) ; B(P0))** : la chance du tir que le porteur a déjà n'y entre pas. La note devient :

  p_t × max( Qcourse(P0, Δ) ; B(P0) ; N* ) − w × (1 − p_t) × Qadv(P0) − usure × e

1. Le tir de maintenant est une option à part (R140, 1, ou R168) : il est comparé aux **suites** (passes et conduites lues par R164, dribble, centre, et l'attente de ce qui peut s'ouvrir : N*, l'espace devant), pas à lui-même retardé.
2. Composante notée de la temporisation : « course », « fond » ou « attente » (N*) ; jamais « tir ».
3. Sans R144 : N* n'existe pas, max(Qcourse ; B).
- Éteinte : Q(P0, Δ) de R141. *Comportement réel* : P5. **Sans source** : PV-10 (l'exclusion du même tir, lecture de P5).

**Ordre dans `Evaluer`** : celui de R32, inchangé ; aucune option nouvelle, aucun tirage nouveau. **R104** lit les notes d'`Evaluer` : avec ce lot, les mêmes notes (V_n compris), sans changement de ses seuils (déjà × e). Les règles défensives qui lisent R34 ne changent pas.

**Ordre dans le code** (`tech-moteur-ia`) : R165 dans `ModeleDuTir` (fonction nouvelle) et `ValeurDuJeu.ChanceDeTirDuLieu`, `ValeurDeLaPerte` ; R168 dans `LePorteurDecide.Evaluer` (note du tir) et `ValeurLue`, `CourseLibre`, `ValeurDeLaPerte` ; R164 dans `ValeurDuJeu` (une fonction `ValeurAvecSuite`, appelée par `NoteEnBut`, `NoteEnButDeLaPasseAuSol`, `NoteEnButDeLaPasseLobee`, `MeilleurePasseDansUneDemiSeconde`) ; le duel prévu dans un fichier à lui (`LeDuelPrevu.cs`), appelé par R166 (boucle des conduites d'`Evaluer`) et R167 (`NoteEnButDeLaTemporisation`) ; R169 dans `NoteEnButDeLaTemporisation`. Aucun fichier de la Physique n'est touché.

## 3. Données

| Nom dans `agents.json` | Valeur | Unité | Justification de la valeur de départ | Contrôle |
|---|---|---|---|---|
| `possession.passes_suivantes` | 1 | passes | Trois actions comptées (l'option, la passe suivante, le tir) contre 4-5 itérations pour xT et 10 actions pour VAEP (fiche 11, §1, F pour les modèles) ; la carte B tient lieu du reste ; une de plus multiplie le calcul par une dizaine et lit une défense imaginée au-delà de 2 s (SS, PV-1) | entier de 0 à 2 ; 0 = R164 sans effet |
| `tir.part_reprise` | 0,15 | part | La plupart des tirs rendent le ballon : 37 à 42 % seulement sont cadrés (fiche 10, F) et le gardien garde ceux qu'il arrête (R135) ; seuls un contre ou un ballon repoussé reviennent ; la part des tirs contrés n'est connue que pour les tirs encombrés (42 %, A20), et celle des contres repris par l'attaque n'est pas connue : un tir sur quatre contré et un sur deux repris en donne environ 0,12, les ballons repoussés en ajoutent un peu (SS, PV-4) | 0 à 1 ; 0 = aucune reprise |

Valeurs réemployées : `tir.nombre_de_points`, `tacle.distance`, `tacle.seuil`, `defense.distance_cadrage`, `retard.distance_couverture`, `faute.base`, `faute.part_dos`, `faute.min`, `faute.max`, `duel_sol.*`, `conduite.distance`, `conduite.part_vitesse`, `decision.periode`, `valeur.plancher`, `controle.delai`, `passe.lobee_vitesse`, `deplacement.*`, `anticipation.reaction_*`. **Aucun réglage tactique nouveau.** Tout est caché au joueur. `menace.points_de_tir`, `conduite.perte_fermeture`, `conduite.perte_pression`, `temporisation.perte_pression` restent chargées pour l'état éteint.

Avec les valeurs de départ (attributs 50 : v_max 7 m/s, a 4 m/s² ; v_c = 5,6 m/s) : B(11) = 0,0506 ; B(15) = 0,0465 ; B(16) = 0,0456 ; B(20) = 0,0418 ; B(25) = 0,0373 ; B(30) = 0,0332 ; t_D d'une conduite = 0,893 s, m = 9 pas ; Pdef d'un tacle de face sur un porteur à l'arrêt, défenseur arrivé, attributs égaux : 0,65 ; sur un porteur qui conduit à 5,6 m/s : 0,55 (e = −1) ; Pfaute de face 0,10, de dos 0,25.

**Interrupteurs** (un par règle, éteints par défaut, clés `regles_allumees`) :

| Règle | Propriété | Clé | Éteinte | Exige |
|---|---|---|---|---|
| R164 | `AvecPossessionAPlusieursCoups` | `possession_a_plusieurs_coups` | Q de R141 | R141 |
| R165 | `AvecMemeTirPartout` | `meme_tir_partout` | 3 points au sol | R141, R133 |
| R166 | `AvecConduiteCommeLeDuel` | `conduite_comme_le_duel` | p de R44 | R140 |
| R167 | `AvecAttenteCommeLeDuel` | `attente_comme_le_duel` | p_t de R141, 3 | R141 |
| R168 | `AvecTirQuiConsommeLaPossession` | `tir_consomme_la_possession` | c − (1 − c) × plancher | R140 |
| R169 | `AvecAttenteSansLeMemeTir` | `attente_sans_le_meme_tir` | Q(P0, Δ) dans l'attente | R141 |

« Exige » : sans la règle exigée, aucune différence (pas de refus).

**Option de match** `--avec-valeur-de-la-possession` : R164 à R169. Refusée sans `--avec-pressing-sur-la-passe --avec-tir-et-gardien --avec-valeur-du-jeu --avec-defense-collective --avec-corrections-du-diagnostic`, avec un message qui donne la commande entière. `./simu rejouer` et `./simu lot --differencie` acceptent la même option, et un test le vérifie (règle du 20/12 : un outil de jugement doit voir ce qu'il juge).

## 4. Ce que le joueur voit

Rien de nouveau dans l'éditeur, aucune vérité affichée, aucune estimation signée par le staff. Les curseurs `risque_passe`, `tir`, `conduite` et la consigne `tirs_de_loin` gardent leur place : `risque_passe` agit aussi sur les passes imaginées des coups suivants (w est celui de l'équipe) ; les préférences (`tir`, `conduite`…) ne jouent que sur l'option du porteur, jamais dans une suite. En visionneuse : un attaquant qui, devant un mur, ressort vers un milieu libre qui renverse ; un porteur qui garde le ballon face à un défenseur seul qui recule ; moins de tirs pris à la première touche quand la chance est mauvaise, et toujours un tir immédiat quand elle est bonne.

## 5. Compteurs (des signaux, jamais des cibles)

Hors journal, sous « Valeur de la possession (R164 à R169) » :
- (a) **Suites** : options choisies dont la composante est « suite » ; parmi elles, passes vers l'arrière (Δu < −3 m) et changements d'aile (|Δv| > 25 m) ; passes vers l'arrière de tout le match (à comparer, après coup, à P6 : 30 à 37 %, définition inconnue).
- (b) **Tirs** : tirs choisis ; à la première décision après l'obtention ; part des possessions arrivées à moins de 25 m qui finissent en tir (signal du diagnostic : 0,55 ; repère **non équivalent** : 27,5 à 29,5 % des possessions commencées en zone d'attaque, fiche 11, 2b) ; part des décisions à 12-18 m où le tir est choisi.
- (c) **Le duel prévu face au moteur** : pour les conduites et les attentes choisies, perte prévue moyenne (1 − p_garde) et perte constatée (le porteur a perdu le ballon par un duel avant la fin de l'horizon : 0,9 s pour une conduite, 0,5 s pour une attente), par type d'option. **Réécrit par la reprise du 21/12 (R.4)** : suivi jusqu'à la décision suivante, pertes par TACLER seulement, tranches de perte prévue. C'est la même lecture que « passes : 19,7 % constatées, 19,3 % estimées » du diagnostic.
- (d) **Après un tir non marqué** : part où l'équipe du tireur tient de nouveau le ballon dans les 3 s (à comparer à `tir.part_reprise`).
- (e) **Boucles de passes** : passes qui reviennent au passeur précédent en moins de 2 s (remarque du diagnostic, graine 7, 1:35) ; une suite R164 peut être un une-deux, ce compteur dit si elle en fait une boucle.
- (f) **Coût** : durée d'un match, lieux évalués, suites évaluées (S_k), chances de tir sautées par la réduction (b) ; avant et après.

## 6. Validation : situations S110 à S116

Repère : A attaque vers u = 105, positions en (u ; v) de A. Attributs 50 (vitesse 7 m/s, accélération 4 m/s²), crans 3, phase « attaque placée », gardiens B taille 180, réflexes 50, en (103 ; 0) sauf mention. Les joueurs non cités sont à plus de 15 m de tout point de la scène et hors de vue. Chantiers 1 à 4 et corrections du diagnostic allumés. **Les nombres écrits sont faits à la main** ; les constats sans nombre se lisent dans les notes du porteur. Si une scène ne montre pas ce qu'elle annonce, on change la scène (positions), jamais le constat ni une valeur.

**S110 « ressortir pour renverser » (R164 ; R165, R168, R169 allumées).** A10 porteur en (86 ; 6), à l'arrêt, première décision. Mur dans son cône : B3 en (89 ; 7,5), B4 en (89,5 ; 4), B5 en (90 ; 1). A9 en (96 ; 2) marqué par B6 en (95 ; 2,5) ; A11 en (96 ; −6) marqué par B2 en (96,5 ; −5,5). A6 en (76 ; 2), libre (aucun adversaire à moins de 10 m). A7 en (88 ; −24), seul côté faible ; B7 en (87 ; −10), sur la ligne A10 → A7 (la passe directe est fermée). Tous figés, aucun désigné.
- **Ce qu'on voit** : A10 passe à A6 ; la note de cette passe porte la composante « suite », `SuiteDe` vers A7 ; elle dépasse la note du tir.
- `sans-suite` (R164 éteinte) : la passe vers A6 ne vaut que Q(A6) (B(27,3 m) = 0,0353 au moins) ; A10 ne passe pas à A6 (constat : une autre option a la plus haute note).
- `aile-fermee` : B7 déplacé en (88 ; −21,5), à 2,5 m de A7 : la suite vers A7 tombe ; la passe vers A6 perd sa composante « suite » (ou la garde vers un autre partenaire, nommé dans `SuiteDe`).
- Test : V_1 ≥ V_0 pour chaque option ; `possession.passes_suivantes` = 0 donne les notes de `sans-suite` au bit près.

**S111 « les scènes du chantier 3 tiennent » (R164 à R169 allumées).** S88 (ressortir vers A4) et S90 (attendre le démarquage, l'autre bouge : A9 court à 6 m/s) rejouées. **Constat** : S88, A6 passe vers A4 ; S90, A10 temporise au pas 2 avec composante « attente », puis passe vers A9 au pas 7. Si l'une change, les notes du porteur disent quelle règle l'a changée (ablation par interrupteur), et la scène est relue avec `design-tactique` avant tout code de plus.

**S112 « conduire face à un défenseur » (R166 ; l'autre bouge).** A7 porteur en (70 ; 0), conduite vers le but (u = (1 ; 0)), D = (75 ; 0). B6 désigné en (78 ; 0), tacle 50. B4 en (80 ; 3). Gardien figé. Aucun autre joueur.
- `couvert` (B6 à l'arrêt) : X(k) = 70 + 0,56 k ; Y(k) = 78 − 0,02 k² (2 t², départ arrêté). Écarts : 7,42 ; 6,80 ; 6,14 ; 5,44 ; 4,70 ; 3,92 ; 3,10 ; 2,24 (pas 1 à 8). Pas 9 : X = 75,00 (D atteint), B6 ne peut avancer que de 0,22 m (il s'arrête à 1,5 m) : **contact au pas 9**, B6 arrivé (vitesse nulle). B4 couvre (u 80 > 75, à 5,83 m ≤ 8). De face (a = +1), e = borner((0 − 5,6) / 4) = −1 : **Pdef = 0,55** ≥ 0,5 : tacle prévu ; Pfaute 0,10 ; **perte 0,495, p = 0,505**.
- `il-arrive` (B6 court vers A7 à 3 m/s : Y(k) = 78 − (0,3 k + 0,02 k²)) : écart 2,12 après le pas 6 ; au pas 7, X = 73,92 et B6 n'avance que de 0,06 m : **contact au pas 7**, arrivé ; **p = 0,505**. Le contact vient deux pas plus tôt, la chance du duel est la même.
- `pas-couvert` : B4 retiré, B3 posé en (95 ; 15) (B6 n'est ni couvert ni dernier) : δ = 2 m ; au pas 9, X = 75,00, B6 en 76,72 ne bouge plus (1,72 m < 2 m) : 1,72 > 1,5, **aucun contact, p = 1**.
- `dribbleur` (`couvert`, A7 `dribble` 70) : Pdef = 0,55 − 0,6 × 0,2 = 0,43 < 0,5 : pas de tacle prévu, **p = 1**.
- `sans-regle` (R44) : B6 à 3 m de D : fD = 0,25 ; pression nulle (8 m) : **p = 0,85** dans les quatre variantes.
- Test exact : au pas du contact prévu, la photo de contact donne à la Physique la même Pdef (même fonction, au bit près).

**S113 « attendre face à un défenseur » (R167 ; l'autre bouge).** A8 porteur en (80 ; 0), à l'arrêt. B6 désigné en (83 ; 0), court vers A8 à 3 m/s (Y = 83 − (0,3 t' + 2 t'²), t' = 0,1 k). Gardien figé. m = 5.
- `seul-devant` (B6 dernier : aucun autre joueur de champ B au-delà de u = 80) : δ = 1,5 ; il doit faire 1,5 m : 1,08 m au pas 3, puis 0,42 m au pas 4 (il s'arrête) : **contact au pas 4**, arrivé. A8 à l'arrêt : direction du but, B6 devant : a = +1 ; e = 0 : **Pdef = 0,65**, Pfaute 0,10 : **perte 0,585, p_t = 0,415**.
- `pas-couvert` : B4 posé en (95 ; 10) (à 18 m de A8 : ne couvre pas ; B6 n'est plus dernier) : δ = 2 : il s'arrête à 2 m au pas 3 : **aucun contact, p_t = 1**.
- `sans-regle` (R141, 3) : π(P0, Δ) = 1 − 2 / 4 = 0,5 : **p_t = 0,5** dans les deux variantes.

**S114 « le tir écrit ce qui reste » (R168 ; test de la note).** Porteur à 16 m dans l'axe, c imposée à 0,10, préférences nulles : **note = 0,10 + 0,9 × (0,15 × 0,04557 − 0,85 × 0,005) = 0,10233** ; `sans-regle` : 0,10 − 0,9 × 0,005 = **0,0955** ; c = 0 : 0,15 × 0,04557 − 0,85 × 0,005 = **0,00259** ; c = 1 : **1**. Même test sur une chance de lieu c_L = 0,10 au même point : 0,10233, puis Q = max(…).

**S115 « attendre ne vaut pas le même tir » (R169 ; R164 à R168 allumées).** A10 porteur en (89 ; 0), à l'arrêt, première décision, libre (aucun adversaire à 4 m ou moins), aucun désigné. B4 en (93 ; −1), B5 en (93 ; 1,5), dans son cône. A9 en (93 ; 9), adversaire le plus proche B3 en (98 ; 8). Tous figés.
- **Ce qu'on voit** : la temporisation a une composante « course », « fond » ou « attente », jamais « tir » ; A10 ne tire pas à la première décision ; il passe à A9 (ou conduit) selon les notes.
- `sans-mur` : B4 et B5 retirés : A10 **tire à la première décision** (la chance est bonne : Leaving Goals).
- `sans-regle` (R169 éteinte, R167 allumée : p_t = 1, personne ne vient) : la temporisation vaut Q(P0, Δ) avec la composante « tir » et égale ou dépasse la note du tir ; c'est le défaut du diagnostic (« il attend puis tire »), montré pour mémoire.

**S116 « le même tir partout » (R165).** La photo de S83 (A10 en (89 ; 0), gardien B en (103 ; 0), tous figés, aucun désigné), A10 à l'arrêt, gardien posé sur sa cible « tenir », à l'arrêt, avec le motif que Π lui donne (R135, 3 lit le motif) : **Qtir(A10, P0, 0) = c du tir de A10, au bit près** (Π ne déplace personne). `sans-regle` : Qtir ≤ c (les 3 points au sol sont 3 des 81 candidats : largeurs de rangs 0, 4 et 8, hauteur 0, pleine vitesse) ; égalité seulement si la meilleure visée est l'un d'eux.

**Tests de sens du développeur** :
1. Tout éteint : les empreintes du LISEZMOI en vigueur le jour du code, au bit près (au 21/12 : graine 42 `6adb.4c65.52ef`, graine 18 `6902.564c.223a`) et celles des lots précédents avec leurs options ; S01 à S109 et leurs variantes inchangées. Aucun test existant affaibli.
2. Chaque interrupteur seul (avec ce qu'il exige) ne change que ce qu'il nomme ; R164 avec `possession.passes_suivantes` = 0 : aucune différence ; R168 avec `tir.part_reprise` = 0 : note = c − (1 − c) × plancher, au bit près de l'état éteint.
3. R164 : V_n ≥ V_{n−1} ≥ V_0 ≥ B ; aucun tirage nouveau (rang du flux identique avant et après une décision) ; S_k ne dépend d'aucune préférence tactique sauf `risque_passe`.
4. R165 : test exact (section 2, R165, 3).
5. Le duel prévu : p_garde ∈ [0,05 ; 1] ; = 1 sans désigné et sans adversaire pouvant venir ; un défenseur plus loin ne fait jamais monter la perte ; R83 au bit près à la photo de contact (S112).
6. R167 : un défenseur à `defense.distance_cadrage` qui n'est ni couvert ni dernier ne donne jamais de perte.
7. R169 : la composante de la temporisation n'est jamais « tir ».
8. Deux photos identiques donnent la même décision ; les deux équipes, en miroir, font les mêmes choix.

## 7. Ordre de travail et critères de fin

1. **Code** : R165 et son test exact ; le duel prévu, R166, R167 et S112, S113 ; R168 et S114 ; R169 et S115 ; R164 et S110, S111, S116 ; compteurs (a) à (f). `cd jeu && ./simu verifier` passe en entier.
2. **Mesure** (lot différencié, 20 graines) : E3 = `--avec-pressing-sur-la-passe --avec-tir-et-gardien --avec-valeur-du-jeu --avec-defense-collective --avec-corrections-du-diagnostic` ; E4 = E3 + `--avec-valeur-de-la-possession` ; ablations de E4 : sans R164 ; sans R165 ; sans R166 et R167 ; sans R168 ; sans R169. Le lot `base` (10 graines) avec et sans l'option.

**Fini quand** :
- interrupteurs éteints, empreintes d'avant (test 1) ; le LISEZMOI relu pour les empreintes et les textes que le lot rend faux (le commentaire « 3 points au sol » de `MeilleureSommeAuSol`, l'en-tête de `ValeurDuJeu.cs`) ;
- S110 à S116 montrent leurs constats, aux nombres écrits pour S112, S113, S114, S116 ;
- les compteurs (a) à (f) sont relevés sur E3, E4 et les ablations ; le compteur (c) est lu : un écart de plus du simple au double entre perte prévue et perte constatée, pour un type d'option, est signalé avec le point sans source qu'il met en cause (PV-5 à PV-9) ; **rien n'est réglé pour le faire baisser** ;
- **aucun nombre de tirs, de buts, de passes ni de possessions n'est attendu.** On les compare après coup aux repères (fiche 11 : 8,8 à 9,8 % des possessions finissent en tir ; 6 à 15 s et 2,5 à 5,4 passes par séquence ; fiche stat. 04, P6 : 30 à 37 % de passes en arrière) ; un écart se note pour 2.6 avec le point sans source qu'il met en cause. **À ne pas casser** (diagnostic, « réussi ») : passes interceptées, distance des tirs, la durée de possession dans sa plage ; une casse se signale, elle ne se règle pas.
- la durée d'un lot de 20 graines avant et après est notée (compteur f) ; si elle rend le lot inutilisable, le CEO le remonte (voir À VALIDER D), sans baisser `possession.passes_suivantes` de son propre chef.

## 8. Ce que font les clubs adverses

Les mêmes règles, pour les deux équipes, sur la même photo, sans tirage de plus. Le porteur adverse imagine les suites de ses partenaires et le duel avec les défenseurs du joueur exactement comme le porteur du joueur ; il ignore lui aussi l'agressivité de la défense d'en face (A = 0). Aucune information de plus pour l'ordinateur.

## 9. Trois exemples chiffrés

1. **Cas courant (S112)** : A7 conduit 5 m vers un défenseur arrêté à 8 m, couvert. Aujourd'hui il croit perdre le ballon 15 fois sur 100 (R44, la fermeture du chemin). Avec R166, il voit le contact au bout de sa course (pas 9), un défenseur qui tacle (0,55 ≥ 0,5) et gagne une fois sur deux, faute comprise : 49,5 fois sur 100. Si personne ne couvre le défenseur, celui-ci retarde à 2 m, ne tacle pas : 0 sur 100. C'est ce que la Physique fera.
2. **Cas limite, l'autre bouge (S113)** : B6 arrive sur A8 à 3 m/s depuis 3 m. Dernier défenseur, il vient jusqu'à 1,5 m en 0,4 s et tacle (0,65) : attendre ne réussit que 41,5 fois sur 100. S'il n'est ni couvert ni dernier, il s'arrête à 2 m en 0,3 s et attend : attendre réussit à coup sûr. Aujourd'hui, 50 sur 100 dans les deux cas.
3. **Le joueur se trompe** : il met le curseur `tir` au cran 5 pour que son avant-centre « tire plus ». Dans une situation de S110 où le tir vaut c = 0,10 (note R168 : 0,1023) et la passe en retrait vers un milieu libre p = 0,85, avec une suite qui vaut V = 0,14 et une perte au plancher adverse (Badv à 90 m de son but : 0,0056) : passe 0,85 × 0,14 − 0,15 × 0,0056 = **0,1182**. Le cran 5 ajoute 0,05 × 0,2083 = **0,0104** au tir seulement : 0,1127, toujours sous 0,1182. Il ressort quand même : le curseur ne fait tirer que quand le tir et la suite sont proches.

## 10. Cas limites

- Aucun partenaire vu depuis le lieu (S_k = −∞) : V_k = V_0.
- Le receveur d'une suite hors-jeu dans Σ : pas de passe (R37).
- `possession.passes_suivantes` = 0 : R164 sans effet ; = 2 : la récursion à deux étages, mêmes règles (coût × 10 environ).
- Le duel prévu : défenseur éliminé (R84) ou dans son délai : pas de contact au pas concerné ; porteur dans son délai pendant tout l'horizon : aucune perte. Défenseur déjà à `tacle.distance` ou moins au pas 0 : contact au pas 1 (si ni l'un ni l'autre n'est dans le délai). Positions confondues : a = 0 (R83).
- Conduite plus courte que l'horizon (D atteint avant m) : X reste en D pour les pas restants.
- `tir.part_reprise` = 1 : un tir raté vaut B(P0), comme garder sans rien faire ; refusé au-delà de 1.
- c = 0 et r = 0 : note du tir = −`valeur.plancher` (R140, cas limite).
- Lieu à plus de `tir.distance_max` : Qtir = 0 (R141), la suite peut quand même valoir (R164).
- Temporisation sans R144 et sans course libre : max(B(P0)) seul ; un porteur loin du but, sans suite ouverte, garde le ballon à la valeur du fond.

## 11. Hors périmètre

La chance du tir elle-même et sa précision (cause 4 : R158, R159, et la question (i) du lot précédent). La défense, les tacles, la fermeture du porteur avant la surface (cause 3 : R102, R152, R160 ; aucune règle de plus faute de source). Les appels et le démarquage (`Placement.SeDemarquer`, chantier 6) : R164 lit les partenaires où ils sont. Le centre au deuxième coup et la tête au but (R110). La consigne `patience` de l'éditeur (étape 4 : non lue ; elle pourrait un jour régler la profondeur ou l'usure, à concevoir). La carte « précalculée par simulation » du chapitre 7 (À VALIDER B du chantier 3). Le surcoût d'une perte en transition (C3-10). La boucle de passes 9↔5 du diagnostic : seulement comptée (compteur e).

## 12. Points sans source et questions pour la Recherche

PV-1 profondeur d'une passe (trois actions comptées, la carte B au-delà) ; PV-2 un presseur par coup, Π enchaînée d'un coup à l'autre ; PV-3 seules les passes comme suite, centre inchangé ; PV-4 `tir.part_reprise` 0,15 et la reprise valant B au lieu du tir ; PV-5 agressivité adverse inconnue (A = 0) ; PV-6 le presseur vient à `tacle.distance` s'il est couvert ou dernier, sinon à `defense.distance_cadrage` (le porteur ne connaît pas son option) ; PV-7 sans désigné, le premier arrivé au point de cadrage, avec sa réaction ; PV-8 vitesse nulle du défenseur arrivé et du porteur qui attend ; PV-9 un seul contact dans l'horizon ; PV-10 l'attente sans le même tir. **Reprise du 21/12** : PV-6 et PV-8 retirés, PV-7 et PV-9 réécrits, PV-11 (les autres joueurs suivent Π avec R156) et PV-12 (le lieu de la conduite suit le moteur jusqu'en D) ajoutés ; voir la section en tête.

**Pour `recherche-football`** (lire d'abord `recherche/index-recherches-web.md`) :
- (i) Valeurs xT par zone en chiffres (Singh, ou recalcul sur les données Wyscout ouvertes, licence CC BY 4.0) : comparer B et la suite à un coup (PV-1, C3-1).
- (ii) Après un tir non marqué : part des cas où l'équipe du tireur récupère le ballon (contre, ballon repoussé, corner) dans les secondes qui suivent (PV-4).
- (iii) Taux de dépossession d'un porteur par seconde de conduite, près de la surface et ailleurs ; duels défensifs par possession dans le dernier tiers (cause 3 ; PV-6).
- (iv) Entrées dans la surface par match et par équipe ; tirs par possession atteignant les 30 derniers mètres (déjà « sans source », fiche 11, 2c).
- (v) Dans quels cas un défenseur non couvert engage quand même près de la surface (cause 3 : fiche 05, T1, « le risque du tacle augmente quand l'attaquant accélère vers la surface »).

## À VALIDER PAR RAPHAËL

A. **Le porteur compte une passe de plus** (R164, `possession.passes_suivantes` = 1), pas les 4 à 10 actions des modèles publiés. *Proposition* : garder ; on la remonte si le coût le permet et si les scènes le demandent.
B. **Un tir raté rend le ballon à l'équipe qui tire 15 fois sur 100** (R168, sans source). *Proposition* : garder, et le remplacer par la mesure de la Recherche (question ii) ; le compteur (d) dit ce que fait le moteur.
C. **Le porteur ne connaît pas l'agressivité de la défense adverse** (R166, R167 : il la suppose moyenne), comme il ne connaît pas les réflexes du gardien (R158). *Proposition* : garder.
D. **Le coût de calcul** : R164 et R165 multiplient le calcul des valeurs dans le dernier tiers (de l'ordre de dix fois plus de lieux, chacun sur 81 visées au lieu de 3, avec des réductions exactes). *Proposition* : mesurer (compteur f) avant de décider quoi que ce soit ; si le lot de 20 graines devient trop long, choisir entre attendre et baisser la profondeur, jamais une approximation silencieuse.
E. **Ordre de travail** (section 7), puis ton regard sur S110, S112 et S115 en visionneuse.
