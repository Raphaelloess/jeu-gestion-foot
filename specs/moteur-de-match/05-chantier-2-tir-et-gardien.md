# Chantier 2 : le tir et le gardien (R131 à R139)

> **RELECTURE TECHNIQUE — 2026-12-20** (`design-technique`)
>
> **VERDICT : codable après les points 1 à 4 ci-dessous** (à trancher par `design-tactique`, chacun en une ligne) ; les autres points sont des décisions de code que `tech-moteur-physique` prend seul. Programme de calcul : `calculs/tir_et_gardien.py`, **jamais lancé** (le CEO le lance ; on doit lire « RÉSULTAT : aucun écart »). Les nombres de S81 à S87 et de la section 7 ont été recalculés et corrigés dans ce texte.
>
> **ÉCARTS CORRIGÉS DANS CE TEXTE** : S81 parcours 11,44 m (pas 11,45), hauteurs 0,15 et 0,31 m (pas 0,14 et 0,28), points `franchit` ajoutés (les σ ne sont pas au journal) ; S81 `pression` : position de B4 donnée (93 ; 0) ; S82 : B4 en (94 ; ±2), `franchit` ajoutés ; **S83 : B4 et B1 étaient écrits en y au lieu de (u ; v)** (B4 en (93 ; +0,79), B1 en (103 ; +1,5)) ; S83 et exemple 1 : les p « à la main » (0,43 ; 0,20 ; 0,34 ; 0,32) étaient des probabilités continues ; la grille de 14 donne 0,3786 ; 0,1499 ; ≈ 0,29 ; ≈ 0,25 (sans grille : ≈ 0,40 et ≈ 0,18) ; S85 : pas 14, pas 13, avec A9 déplacé par la situation (un CONDUIRE forcé part arrêté) ; S84 : départ de B1 donné ; exemple 2 : A9 et B1 (pas B9 et A1) ; exemple 3 : C de 4,14 à 4,18 m (pas 4,16), et les 81 candidats à p = 0,05.
>
> **À PRÉCISER (`design-tactique`)** :
> 1. **R134, choix sur p borné ?** p = bornerP(somme) : deux candidats au-dessus de 0,95 (tir à bout portant) ou sous 0,05 (exemple 3 : tous) sont à égalité, et l'ordre fixe décide seul. *Proposition* : choisir sur la somme brute, bornerP seulement pour la note.
> 2. **R133, 6 et R113 (d)** : p0 = `ChanceDuTir` « pour quel point et quelle vitesse » ? *Proposition* : le meilleur des 81 candidats calculé sans contre (R134 éteinte : point de R42, v_max). Conséquence à voir : R133 allumée, la consigne `tirs_de_loin` ne joue plus sur R113 (elle ne touche que la note, que R113 contourne).
> 3. **R138, 2, « temps d'accès plus petit que celui de chaque adversaire, au point d'accès »** : le sien à son point, ou tous au même point ? *Proposition* : comparer les pas où le ballon atteint le point d'accès de chacun (R57, variante 2.1e) ; le gardien sort s'il est strictement le premier, son point dans sa surface. Et **sa réaction (R57)** : `gardien_provisoire.niveau` (0,3 s) ou son attribut `anticipation` avec R139 ? R139 ne le dit pas ; S86 en dépend (le programme suppose la même réaction que A9).
> 4. **R135, 1, gardien sur ou derrière sa ligne (a_G ≤ 0)** : son plan serait derrière la ligne. *Proposition* : a_G borné à 0. Et R138, 1, égalité de distance entre le gardien et un partenaire : *proposition* : « seul » si aucun partenaire n'est **strictement** plus près.
>
> **DÉCISIONS DE CODE (`tech-moteur-physique`, sans changer le comportement)** :
> 5. **Poids entiers** : 135, 486, 1 654, 4 406, 9 185, 14 988, 19 146 (cent-millièmes, somme 100 000 par axe) ; la somme se fait en entiers (long) et p = somme / 10¹⁰. Sans cela, deux coins symétriques diffèrent d'un dernier bit selon l'ordre d'addition et l'égalité de R134 est tirée au sort par l'arrondi. Candidats v_A = m × (2k / 8 − 1), m = 3,66 − `marge_min`, pour une symétrie exacte.
> 6. **Une seule fonction `Trajectoire`** appelée par la Décision et par la Physique, mêmes arguments dans le même ordre (z × σ × degrés-en-radians), `Maths` du Noyau ; le geste TIRER porte `vitesse` et `vise_but` **non arrondis** (au centième seulement dans le journal). Sinon le test exact (196 nœuds) échoue.
> 7. **Coût** : 81 × 196 = 15 876 trajectoires par évaluation du tir, chacune avec un test de contre sur une vingtaine de joueurs (≈ 330 000 tests). Réductions exactes, à mesurer sur `./simu lot` avant et après : (a) tests sans boucle d'abord (cadré, puis arrêt), le contre seulement pour les nœuds restants (B est un « et ») ; (b) le contre au sol ne dépend que de (v_A, vitesse, z1) : 378 directions, pas 15 876 ; l'entrée dans le cercle se calcule une fois, puis la hauteur à l'entrée par z2 ; (c) ne garder que les joueurs de champ dans le cône tireur–but élargi de 3 σ_h + `rayon_contre` ; (d) écarter un candidat dont la somme sans contre (une borne haute) est plus petite que la meilleure somme déjà trouvée, ou égale et perdante à l'ordre fixe. Ne pas toucher à la grille ni aux candidats. La somme sans contre de (d) est aussi le p0 de R113 (point 2).
> 8. **Gardien figé** (section 8) : la photo ne dit pas « figé » ; `ChanceDuTir` compte toujours le gardien présent. Le test exact fige les joueurs de champ, pas le gardien. Vérifier qu'en match le gardien « décide » toujours au pas où le tir atteint la ligne (sinon p est optimiste).
> 9. R135 : h_b = max(0 ; ·) comme `Hauteur` du code ; t_g = (u_G − u_tireur) / v_u, égal à « longueur / v ». Une seule pression (R35) et un seul E pour les deux agents (R135, 8) : **même ordre des opérations** que les deux versions d'aujourd'hui, sinon les empreintes éteintes bougent (test 1). Motifs `fermeture_gardien` et `sortie_gardien` à ajouter aux listes de `ListeDActions` ; la photo porte déjà le motif (lu par R135, 3). Attribut `pied` texte (« droit », « gauche ») : forme au choix de la Technique. `tir.parts_de_vitesse` est une liste : si `agents.json` n'en accepte pas, trois valeurs `tir.part_vitesse_1` à `_3` (à dire à l'Équilibreur). `p_estime` absent (ou `null`) pour un tir forcé par une situation, faute de décision. Le commentaire de `TirerDeLoin.cs` (« tirs_de_loin agit par p0 ») devient faux R133 allumée.
>
> **CONTRADICTIONS** : aucune avec `01-etapes-1-2.md` tant que les interrupteurs sont éteints (S16, S27, S42 inchangées). `gardien_provisoire.portee` (1,2 m, R70) contre r0 (0,9 m) : déjà au point F. Le test de sens 7 (« une taille plus grande ne fait jamais baisser C ») n'est vrai que si `vitesse_laterale` × (`part_extension` − `part_envergure`) < `part_extension` × `plongeon_lent` (3 × 0,2 < 0,7 × 3 : vrai avec ces valeurs). Signal pour 2.6, pas une règle : dans l'axe, dès 25 m environ (à la main : C ≈ 3,75 m contre Δ ≤ 3,59 m), tout tir cadré est arrêté (exemple 3 à 28 m) ; à regarder à côté du repère de 4,2 % de buts hors surface (fiche 10) quand le compteur (a) sera relevé.
>
> **AJOUTS AU MODÈLE DE DONNÉES** (`specs/modele-de-donnees.md`, 2026-12-20) : trois attributs (4.1), 27 valeurs proposées et le domaine `gardien` (4.6), quatre champs de `tir` (6.4), deux motifs et trois listes fermées (7), trois mots à double sens (8). Valeurs ajoutées au tableau de `01-etapes-1-2.md`.

SOURCE : audit du moteur du 2026-12-20 (`memoire/audit-moteur-2026-12-20.md` : partie 1, problème 3 ; chaîne T, étape 8 ; axe 1, cause 3 ; matrice, problème 2 ; S3 ; chantier 2 ; essais « gardien » et « point visé à 2 m ») ; `recherche/tactique/10-tir-et-gardien.md` (sections 1 à 4, lignes SS) ; `recherche/tactique/02-comportements-defensifs.md` (D8, « l'orienter sur son mauvais pied ») ; chapitre 7 du doc (« Exécution » : « l'erreur dépend de la technique, de la pression, de la fatigue, du pied utilisé et de la vitesse de course » ; « Gardien » : « placement sur un arc devant son but, sorties », « l'arrêt dépend des réflexes, de la distance, de la vitesse et du placement du tir » ; « Décision du porteur » : « probabilité de réussite ») ; chapitre 3 (« six attributs pour les gardiens », « pied faible distinct ») ; Lois du jeu, loi 12 (le gardien ne prend le ballon à la main que dans sa surface). Règles voisines : `01-etapes-1-2.md` (R40 à R42, R51, R54 à R56, R68 à R74, R113), `04-chantier-1-pressing-sur-la-passe.md` (R126 à R130).

CE QUE LE JOUEUR CHERCHE À FAIRE : que ses tireurs choisissent un coin et une force de frappe selon ce qu'ils voient, ratent davantage quand ils frappent fort, du mauvais pied ou sous pression ; que son gardien se place, réagisse, plonge, sorte ou tienne comme un vrai gardien, et qu'un bon gardien arrête plus qu'un mauvais.

Écrit le 2026-12-20 par `design-tactique`. Spécification seulement, rien n'est codé. **Aucun chiffre n'est visé** : buts, tirs, cadrés et arrêts sont des signaux à comparer après coup aux sources, jamais des réglages.

## 0. Le défaut et ce que le lot change

| Défaut constaté (audit, code lu) | Règle | En une phrase |
|---|---|---|
| Un σ unique de 4° (direction) et 3° (hauteur) quelle que soit la force du tir (`tir.erreur_angle`, `tir.erreur_hauteur`, R54) | **R131** | La dispersion suit la loi vitesse-précision mesurée : en largeur comme la racine de la vitesse, en hauteur comme son carré, plus large au cou-de-pied. |
| Le pied n'existe pas (R51 : « le pied utilisé vaut 1 ») | **R132** | Le tireur frappe du pied fort, sauf si un adversaire lui ferme ce côté ; le pied faible disperse davantage. |
| Le porteur estime p par une formule (R40) qui n'est pas la physique (R54 à R56, R69) | **R133** | Une seule fonction, `ChanceDuTir`, donne la chance d'un tir : le porteur l'intègre, la Physique la tire au sort. |
| Le tir vise toujours le coin éloigné à 1 m du poteau, à pleine vitesse (R42, R54) | **R134** | Le tireur choisit le point visé et la force qui donnent la meilleure chance, selon l'espace de but et le risque de rater le cadre. |
| Arrêt par une portée en ligne droite, gardien figé, sans attribut (R69) | **R135** | Le gardien arrête dans son propre plan, après un temps de réaction, par un plongeon de portée et de vitesse bornées, et ses réflexes et sa taille comptent. |
| Gardien à 2 m du centre du but, sur la droite centre–ballon (R68) | **R136** | Il se place sur la bissectrice de l'angle de tir, à une avancée qui dépend de la distance du ballon. |
| Gardien toujours collé à son but | **R137** | Ballon loin, il monte jusqu'à la hauteur moyenne mesurée des gardiens. |
| Le gardien ne sort jamais (R70, limite nommée) | **R138** | Il ferme l'attaquant seul à 3 m ou moins, sort sur un ballon libre qu'il atteint le premier dans sa surface, sinon il tient sa place. |
| Le gardien court avec des valeurs fixes (R73) | **R139** | Il court avec ses attributs `vitesse` et `acceleration`, comme un joueur de champ. |

**Hors lot** : penalty (il n'existe pas, audit problème 14), volée et reprise (le moteur ne tire que sur un ballon tenu), relâchement du ballon après un arrêt, prise au pied d'un attaquant par le gardien, centres et jeu haut, gardien qui relance (R71 inchangée), ballon masqué au gardien, effet de courbe. Voir section 9.

## 1. Comportements réels reproduits

| N° | Comportement | Source, fiabilité | Règle |
|---|---|---|---|
| T1 | La dispersion grandit avec la vitesse du ballon, peu en largeur (écart-type ∝ v^0,505), beaucoup en hauteur (∝ v^2,06). | J. Biomech. 72, 2018 (fiche 10, §1) : **M** (20 joueurs, 8 466 tirs, penalty, ballon posé) | R131 |
| T2 | Le cou-de-pied (lacets) est moins précis que l'intérieur (α ≈ +50 %) ; l'intérieur plafonne vers 30 m/s, les lacets vers 33 m/s. | même étude : **M** | R131 |
| T3 | Le pied faible disperse davantage : axes de l'ellipse 4,1 × 1,9 m contre 5,6 × 2,3 m. | Frontiers 2024 (fiche 10, §1) : **M** (joueurs récréatifs) | R132 |
| T4 | Le défenseur oriente le porteur vers son mauvais pied. | Fiche 02, D8 (FIFA) : **M** | R132 |
| T5 | Un tireur ne vise pas un point fixe : il choisit selon le gardien, le cadre et ce qui bouche la ligne. La conversion dépend de la clarté du passage et de la pression plus que de la distance seule. | Fiche 10 §1 (« ne vise pas un point à 1 m avec 4° quel que soit le contexte ») ; Stats Perform (fiche 10, §3) : **M** | R133, R134 |
| T6 | La pression dégrade le tir. | Stats Perform : buts 8 % sous forte pression, 15 % sous faible (fiche 10, §3) : **M pour le résultat, aucune source pour la dispersion** | R131 (facteur E), C2-6 |
| G1 | Délai perceptivo-moteur du gardien : 55 à 144 ms. | Higueras-Herbada 2020, citant Lee 1983 et Franks & Harvey 1997 : **f** | R135 |
| G2 | Plongeon à 4 m/s pour les gardiens habiles, 3 m/s pour les autres. | Suzuki 1987, cité par Rebelo-Gonçalves 2016 : **f** | R135 |
| G3 | Déplacement latéral du centre de masse au plongeon : 60 à 69 cm (ballon haut). | Frontiers 2019 (laboratoire) : **f** | R135 |
| G4 | Le haut du but est le plus dur à arrêter, la mi-hauteur la plus facile (arrêts : bas 16,5 %, mi 33,5 %, haut 9,1 %). | Higueras-Herbada 2020 (jeunes) : **f** | R135 (sens seulement) |
| G5 | Le gardien se place sur un arc devant son but et ferme l'angle. | Chapitre 7 ; FIFA, UEFA (fiche 10, §2) : **M, qualitatif** | R136 |
| G6 | Hauteur moyenne du gardien en jeu ouvert : 13,1 m de sa ligne (2022). | FIFA Training Centre (fiche 10, §2) : **M**, moyenne de toutes les phases | R137 |
| G7 | « Sortir bloquer » ou « rester arrêter » ; à moins de 3 m, il ferme ; si l'attaquant contrôle bien, il garde sa position ; pas de « no man's land ». | FIFA, UEFA (fiche 10, §2) : **M, coaching** | R138 |
| G8 | Le gardien ne prend le ballon à la main que dans sa surface. | Lois du jeu, loi 12 : **F** | R138 |

## 2. Les règles

**Notations.** Repère du tireur (u ; v), comme R40 : u vers le but adverse, but en u = L (105), poteaux en v = ±3,66, barre à 2,44. Un point du but est A = (v_A ; h_A). n(x) = attribut / 100. E est le facteur de R51 sur la photo du pas (pression, course, technique `tir`). « Joueur de champ » exclut les gardiens. Les angles sont en degrés.

**Le modèle du tir** (un module partagé, par exemple `Match.Agents.Etat/ModeleDuTir.cs`, lu par la Décision et par la Physique ; nom au choix de la Technique). Il contient quatre fonctions, et rien d'autre ne calcule un tir :
- `Dispersion(tireur, v, pied, photo)` → (σ_h ; σ_v) : R131 et R132 si allumées, sinon (`tir.erreur_angle` × E ; `tir.erreur_hauteur` × E), comme R54 ;
- `Trajectoire(tireur, A, v, σ_h, σ_v, z1, z2)` → vitesse (vx ; vy ; vz), point `franchit`, durée du vol : **le calcul de R54 tel qu'il est codé** (rotation de z1 × σ_h, élévation tournée de z2 × σ_v) ;
- `Contre(trajectoire, positions)` → le premier joueur de champ autre que le tireur à `tir.rayon_contre` ou moins, ballon à `ballon.hauteur_tete` ou moins (le test de R55) ;
- `Arrete(gardien, trajectoire)` → oui ou non : R135 si allumée, sinon R69.

R131. **Dispersion selon la vitesse du ballon (loi vitesse-précision).** Pour un tir frappé à la vitesse v :

  σ_h = `tir.sigma_h_ref` × (v / `tir.vitesse_ref`)^`tir.exposant_h` × T × F_h × E
  σ_v = `tir.sigma_v_ref` × (v / `tir.vitesse_ref`)^`tir.exposant_v` × T × F_v × E

1. **La surface de frappe T** : intérieur si v ≤ `tir.part_vitesse_interieur` × v_max, sinon cou-de-pied. T = 1 à l'intérieur, `tir.facteur_cou_de_pied` au cou-de-pied. v_max = `tir.vitesse_plancher` + n(tir) × `tir.vitesse_etendue` (R54, inchangé). Le tireur ne choisit pas sa surface : elle découle de la force voulue (T2).
2. **F_h, F_v** : 1 sans R132 ; sinon ceux de R132.
3. **E** : celui de R51, inchangé. La pression (`execution.part_pression`) et la course (`execution.part_course`) agrandissent donc les deux écarts-types dans la même proportion : c'est l'extension retenue de la loi (option du 20/12), **effet qualitatif, ampleur sans source** (C2-6, C2-7).
4. **Dans la Physique**, R54 prend σ_h et σ_v à la place de `tir.erreur_angle` × E et `tir.erreur_hauteur` × E. Les tirages ne changent pas : z1 puis z2, `NormalePlafonnee`, flux `physique`, aucun tirage de plus. La vitesse est celle du geste (paramètre `vitesse`, déjà lu), sinon v_max.
5. **Journal** (R131 allumée seulement) : la ligne `tir` porte `vitesse` (m/s, au centième) et `surface` (« interieur » ou « cou_de_pied »).
- **Sans source** : C2-1 (référence à E = 1, soit attribut `tir` 50 pour les joueurs « expérimentés » de l'étude), C2-2 (hypothèse verticale de `sigma_v_ref`), C2-3 (l'erreur est un angle au pied : la distance n'agit que par la géométrie), C2-6, C2-7.

R132. **Le pied du tir.** Chaque joueur a un pied fort (`pied`, « droit » ou « gauche ») et un attribut `pied_faible` (0 à 100). Au pas du tir, sur la photo :
1. **Le côté fort** est le demi-plan à droite (pied droit) ou à gauche (pied gauche) de la droite tireur → point visé.
2. **Pied faible** si l'adversaire de champ le plus proche du tireur est à `pression.rayon` ou moins **et** du côté fort (T4 : le défenseur ferme le bon pied). Sinon pied fort. À égalité de distance entre deux côtés, pied fort. Exactement sur la droite : pied fort.
3. **Facteurs** : pied fort F_h = F_v = 1. Pied faible :
   F_h = 1 + (`tir.pied_faible_h` − 1) × 2 × (1 − n(pied_faible))
   F_v = 1 + (`tir.pied_faible_v` − 1) × 2 × (1 − n(pied_faible))
   À 50, on retrouve les rapports mesurés (×1,37 et ×1,21) ; à 100, un ambidextre (×1) ; à 0, ×1,74 et ×1,42.
4. Un geste TIRER peut porter un paramètre `pied` (« fort » ou « faible ») : il prime (situations). **Journal** (R132 allumée) : `pied` dans la ligne `tir`.
- Sans effet sans R131. **Sans source** : C2-4 (le déclencheur « adversaire du côté fort »), C2-5 (l'échelle de `pied_faible`, 50 = population de l'étude).

R133. **Une seule fonction pour la chance d'un tir.** `ChanceDuTir(photo, tireur, A, v)` rend p :
1. (σ_h ; σ_v) = `Dispersion(...)` sur la photo, pied de R132 (pied fort si R132 est éteinte).
2. **La grille** : 14 valeurs z_k par axe, avec leur poids w_k (loi normale coupée à ±3, comme `NormalePlafonnee`) : les centres des 12 tranches de 0,5 entre −3 et +3, poids = la masse de la loi normale dans la tranche ; plus ±3, poids = la masse au-delà (que la coupure pose en ±3). Poids d'un côté, du centre vers le bord : 0,19146 ; 0,14988 ; 0,09185 ; 0,04406 ; 0,01654 ; 0,00486 ; puis 0,00135 en ±3. Somme : 1. 196 nœuds (z_i ; z_j).
3. Pour chaque nœud : la trajectoire `Trajectoire(tireur, A, v, σ_h, σ_v, z_i, z_j)` ; B = 1 si elle n'est **pas** contrée (`Contre`, joueurs à leur position de la photo), est cadrée (R56) **et** n'est pas arrêtée (`Arrete`, gardien à sa position de la photo). Sinon B = 0.
4. p = bornerP(Σ w_i × w_j × B).
5. **Ce qui la sépare de la Physique, et rien d'autre** : le porteur fait la somme, la Physique tire un seul nœud quelconque (z1, z2) ; le porteur voit les joueurs figés à la photo, la Physique cherche le contre pas à pas avec les joueurs qui bougent (R55). Le gardien est à sa position de la photo dans les deux (R69, R135).
6. **Où elle sert, R133 allumée** : la note du tir de R41 prend ce p à la place de celui de R40, pour le point A et la vitesse v de R134 (sinon R42 et v_max). R113 (d) prend p0 = `ChanceDuTir` avec E calculé à pression nulle et sans contre. `TirerDeLoin.cs` lit la même fonction.
7. **La consigne `tirs_de_loin`** ne change plus ce que le tireur croit (R41, k) : elle devient une préférence. Note du tir += s(tirs_de_loin) × `tir.bonus_tirs_de_loin` × borner((dbut − 16,5) / (`tir.distance_max` − 16,5), 0, 1). Dans la surface, aucun effet ; à `tir.distance_max`, effet plein.
8. **Journal** (R133 allumée) : `p_estime` (au millième) dans la ligne `tir`, pour la calibration du chantier 0 (c).
- Éteinte : R40 et R41 comme aujourd'hui. **Sans source** : C2-8 (la grille de 14 × 14), C2-9 (la consigne devenue préférence, et `bonus_tirs_de_loin`).
- **Renvoi (2026-12-21)** : `08-lot-de-corrections-du-diagnostic.md` ajoute au point 5 une différence (R158 : le porteur ne connaît ni les réflexes ni l'anticipation du gardien, arrêt estimé entre 0 et 1, somme à l'échelle 10^15), un départ anticipé du gardien (R162) et une montée du ballon avec la vitesse dans `Trajectoire` (R159).

R134. **Le tireur choisit sa visée.** À chaque évaluation de l'option tir (R40), le porteur évalue `ChanceDuTir` pour chaque candidat (A ; v) :
- v_A : `tir.nombre_de_points` valeurs régulières de −(3,66 − `tir.marge_min`) à +(3,66 − `tir.marge_min`) ;
- h_A : 0 (à ras de terre), 1,22 (mi-hauteur), 2,44 − `tir.marge_min` (haut) ;
- v : chaque part de `tir.parts_de_vitesse` × v_max.

  Il garde le candidat de plus grand p. À égalité : la vitesse la plus forte, puis la hauteur la plus basse, puis le v_A le plus grand (ordre fixe, aucun tirage). Le geste TIRER porte ce point (`vise_but`, repère du terrain comme aujourd'hui) et cette vitesse (`vitesse`). Le gardien et les adversaires sont lus sur la photo : un gardien décalé ouvre un côté, un défenseur sur la ligne d'un coin fait choisir l'autre (T5).
- Éteinte : R42 et v_max. **Sans source** : C2-10 (`marge_min` 0,5 m), C2-11 (9 points, 3 hauteurs, 3 vitesses), C2-12 (le tireur connaît sa propre dispersion).
- **Renvoi (2026-12-22)** : R187 (`12-lot-gardien-soutien-visee.md`), allumée, remplace ces 81 points par neuf zones (les tiers du but).

R135. **L'arrêt du gardien (réaction, plongeon, hauteur).** Sur un tir `cadre` non contré, si le gardien décide (comme R69) :
1. **Son plan** : la droite parallèle à la ligne de but qui passe par sa position au pas de la frappe (photo), à la distance a_G de sa ligne. Si le tireur est à a_G ou moins de la ligne de but (il a passé le gardien) : pas d'arrêt.
2. **Le ballon dans ce plan** : le point (v_b ; h_b) où la trajectoire le traverse, et t_g, le temps pour y arriver (longueur parcourue / v).
3. **L'écart** : Δ = racine((v_b − v_G)² + (h_b − h_c)²), avec h_c = `gardien.hauteur_centre`, ou `gardien.hauteur_centre_basse` si son motif de la photo est `fermeture_gardien` (R138 : « posture basse », G7).
4. **Ce qu'il couvre**, avec τ = t_g − t_r :
   - τ ≤ 0 : C = r0 (ce qu'il touche sans bouger) ;
   - 0 < τ ≤ τ_p : C = r0 + v_p × τ (le plongeon) ;
   - τ > τ_p : C = r_p + `gardien.vitesse_laterale` × (τ − τ_p) (il se déplace avant de plonger).
5. **Ses valeurs**, lues sur ses attributs :
   - t_r = `gardien.reaction_lente` − n(reflexes) × (`gardien.reaction_lente` − `gardien.reaction_vive`) ;
   - v_p = `gardien.plongeon_lent` + n(reflexes) × (`gardien.plongeon_vif` − `gardien.plongeon_lent`) ;
   - r0 = `gardien.part_envergure` × taille (en mètres) ;
   - r_p = `gardien.deplacement_plongeon` + `gardien.part_extension` × taille ;
   - τ_p = (r_p − r0) / v_p.
6. **Arrêt** si Δ ≤ C : événement `arret`, issue `capte`, comme R69 (écrit au pas où le ballon atteint la ligne de but ; le gardien tient le ballon). Sinon but. Aucun tirage.
7. R70 (prise d'un ballon libre) garde `gardien_provisoire.portee` (voir À VALIDER F).
8. **Une seule implémentation** de la pression (R35) et de E sert la Décision et la Physique dans ce module (aujourd'hui, chacune a la sienne : `LePorteurDecide.Pression`, `LeBallonJoue.Pression`).
- Éteinte : R69. **Sans source** : C2-13 (échelle des réflexes sur 55-144 ms), C2-14 (échelle sur 3-4 m/s), C2-15 (r0 = demi-taille), C2-16 (extension 0,7 × taille), C2-17 (`hauteur_centre` et `hauteur_centre_basse`), C2-18 (`vitesse_laterale`), C2-19 (enchaînement « se déplacer puis plonger »).

R136. **Le placement sur la bissectrice.** Ballon lu (R66) à d mètres du centre de son but :
1. **La bissectrice** de l'angle poteau gauche – ballon – poteau droit, au ballon. Elle coupe la ligne de but entre les poteaux (théorème de la bissectrice).
2. **L'avancée** : a = `gardien.avancee_tir`. Avec R137 : a = a(d) de R137.
3. **La cible** : le point de la bissectrice à la distance a de la ligne de but (u = a dans le repère du gardien). Si le ballon est à a ou moins de la ligne : le point à a sur la droite centre–ballon (cas de R68). Allure `gardien_provisoire.allure`, motif `gardien`.
- Éteinte : R68. **Sans source** : C2-20 (`avancee_tir`, la valeur de R68 reprise), C2-21 (la bissectrice prise au ballon, sans anticipation de la passe).
- **Renvoi (2026-12-21)** : ballon excentré, la cible à u = a sort des poteaux (ballon en (5 ; 20) : (2 ; 8,38)). R157 (`07-chantier-4-defense-collective.md`) mesure l'avancée le long de la bissectrice depuis son pied et borne la cible entre les poteaux (S101). R163 (`08-lot-de-corrections-du-diagnostic.md`) fait dépendre cette avancée de l'angle de tir, de 2 à 5,5 m (S108).

R137. **Ballon loin, il monte.** a(d) = `gardien.avancee_tir` + (`gardien.avancee_loin` − `gardien.avancee_tir`) × borner((d − `tir.distance_max`) / (`gardien.distance_loin` − `tir.distance_max`), 0, 1). La cible reste sur la bissectrice, bornée à sa surface (loi 12).
- Sans effet sans R136. **Sans source** : C2-22 (la moyenne de toutes phases prise comme hauteur « ballon loin »), C2-23 (`distance_loin`, la moitié du terrain).

R138. **Sortir ou tenir.** Chaque pas, dans cet ordre, la première vraie l'emporte :
1. **Fermer** (G7) : un adversaire tient le ballon à `gardien.distance_fermeture` ou moins du gardien, et le gardien est le joueur de son équipe le plus proche de lui (l'attaquant est « seul »). Cible : le ballon, allure 1, motif `fermeture_gardien`. Il ne prend pas le ballon dans les pieds (hors lot) : il réduit l'angle, et R135 joue sur sa position.
2. **Sortir** (G7) : le ballon est libre, ce n'est ni un tir ni une passe de son équipe, et son temps d'accès (celui de R57, avec ses vitesses) est plus petit que celui de **chaque** adversaire, au point d'accès dans sa surface (G8). Cible : ce point, allure 1, motif `sortie_gardien`. La prise est celle de R70.
3. **Tenir** : R136 (et R137).
   Jamais de cible entre deux : c'est le refus du « no man's land » (G7). Toute cible est bornée à sa surface.
- Éteinte : R68 ou R136 seules. **Sans source** : C2-24 (« seul » = le gardien est le plus proche), C2-25 (sortie seulement s'il est le premier, sans marge).

R139. **Le gardien court avec ses attributs.** Dans R8, R57 et la part de course de R51, ses vitesse et accélération maximales viennent de `vitesse` et `acceleration` (R7), comme pour un joueur de champ, au lieu de `gardien_provisoire.vitesse` et `.acceleration`. Sa relance (R71) ne change pas.
- Éteinte : R73 pour la course. **Sans source** : aucune (c'est R7).

**Ordre dans la Décision** : la cible du gardien (R138, puis R136-R137, sinon R68) se calcule là où R68 se calcule aujourd'hui, avant les cibles de champ. Le choix du tir (R134) se fait dans `Evaluer`, à la place du calcul de p de R40.

## 3. Données

**Attributs nouveaux** (fichiers d'équipe) : `pied` (« droit » ou « gauche », tous), `pied_faible` (0 à 100, tous), `reflexes` (0 à 100, lu seulement pour un gardien ; « réflexes » est le mot du chapitre 7). `taille` (cm) existe déjà. Absent : « droit », 50, 50, et l'en-tête du journal le signale. Tout est caché au joueur.

| Nom dans `agents.json` | Valeur | Unité | Justification de la valeur de départ | Contrôle |
|---|---|---|---|---|
| `tir.vitesse_ref` | 18 | m/s | La vitesse de l'exemple chiffré de l'étude 2018 (M) | > 0 |
| `tir.sigma_h_ref` | 2,0 | ° | Calcul de la spec sur l'exemple 2018 (90 % dans le cadre à 18 m/s, cible à 0,5 m du poteau, 11 m) : 0,5 / 1,2816 = 0,39 m, soit 2,03° (f) | > 0 |
| `tir.sigma_v_ref` | 0,7 | ° | Même exemple à 30 m/s (76 %) : la largeur seule laisse 83,9 % ; la hauteur doit donc garder 90,6 %. Avec une marge de 0,5 m sous la barre (hypothèse SS, C2-2) : 1,98° à 30 m/s, soit 0,69° à 18 m/s | > 0 |
| `tir.exposant_h` | 0,505 | — | 1,01 / 2 (étude 2018, M) | ≥ 0 |
| `tir.exposant_v` | 2,06 | — | 4,12 / 2 (étude 2018, M) | ≥ 0 |
| `tir.facteur_cou_de_pied` | 1,225 | — | √1,5 : α (une variance) 50 % plus grand (M) | ≥ 1 |
| `tir.part_vitesse_interieur` | 0,91 | — | 30 / 33 : plafond de l'intérieur sur celui des lacets (M) | 0 à 1 |
| `tir.pied_faible_h` | 1,37 | — | 5,6 / 4,1, grand axe (étude 2024, M) | ≥ 1 |
| `tir.pied_faible_v` | 1,21 | — | 2,3 / 1,9, petit axe (étude 2024, M) | ≥ 1 |
| `tir.marge_min` | 0,5 | m | La cible du protocole 2018 ; aucune source sur la visée en match (SS, C2-10) | 0 à 1,22 |
| `tir.nombre_de_points` | 9 | — | Écart de 0,79 m entre deux points, du même ordre que σ_h à 16 m (0,56 m à 18 m/s) : une grille plus fine ne déplacerait le choix que de quelques centimètres (SS, C2-11) | ≥ 2 |
| `tir.parts_de_vitesse` | 0,6 ; 0,8 ; 1,0 | — | Dans la plage 40-100 % de l'étude (M), trois crans réguliers (SS, C2-11) | 0 à 1 |
| `tir.bonus_tirs_de_loin` | 0,05 | note | Même échelle que `tir.bonus_role` (SS, C2-9) | ≥ 0 |
| `gardien.reaction_lente` | 0,144 | s | Haut de la fourchette 80-144 ms (f) | > 0 |
| `gardien.reaction_vive` | 0,055 | s | Bas de la fourchette 55-130 ms (f) | ≤ lente |
| `gardien.plongeon_lent` | 3 | m/s | Suzuki 1987 (f) | > 0 |
| `gardien.plongeon_vif` | 4 | m/s | Suzuki 1987, gardiens habiles (f) | ≥ lent |
| `gardien.part_envergure` | 0,5 | — | Envergure ≈ taille : la main tendue est à une demi-envergure du centre du corps (SS, C2-15) | > 0 |
| `gardien.deplacement_plongeon` | 0,65 | m | Centre de masse : 60 à 69 cm (f) | ≥ 0 |
| `gardien.part_extension` | 0,7 | — | Du centre de masse (≈ 0,55 × taille) au bout des doigts bras tendus (≈ 1,25 × taille) (SS, C2-16) | > 0 |
| `gardien.hauteur_centre` | 1,0 | m | Mains à hauteur de taille en position d'attente ; donne l'ordre « haut plus dur que bas, mi-hauteur le plus facile » de G4, sans viser ses pourcentages (SS, C2-17) | 0 à 2,44 |
| `gardien.hauteur_centre_basse` | 0,5 | m | « Posture basse » à moins de 3 m (UEFA, M, qualitatif) : mains vers la hauteur des genoux (≈ 0,28 × 1,80 m) (SS, C2-17) | 0 à `hauteur_centre` |
| `gardien.vitesse_laterale` | 3,0 | m/s | Sous le sprint de 5 m en 1,22 s (4,1 m/s, jeunes, f) : un pas chassé est plus lent qu'un sprint de face (SS, C2-18) | > 0 |
| `gardien.avancee_tir` | 2 | m | La valeur de R68 reprise, pour ne changer qu'une chose à la fois (SS, C2-20) | ≥ 0 |
| `gardien.avancee_loin` | 13,1 | m | Hauteur moyenne 2022 (M), prise comme hauteur « ballon loin » (SS, C2-22) | ≥ avancee_tir |
| `gardien.distance_loin` | 52,5 | m | La moitié du terrain (SS, C2-23) | > `tir.distance_max` |
| `gardien.distance_fermeture` | 3 | m | FIFA, UEFA (M) | ≥ 0 |

Avec un gardien de taille 180 et réflexes 50 : t_r = 0,0995 s, v_p = 3,5 m/s, r0 = 0,90 m, r_p = 1,91 m, τ_p = 0,289 s. Avec un tireur à 50, sans pression, à l'arrêt : σ_h = 2,0° et σ_v = 0,7° à 18 m/s, à l'intérieur ; à 23 m/s (son v_max, donc au cou-de-pied), σ_h = 2,77° et σ_v = 1,42°. Aujourd'hui : 4° et 3° à toute vitesse.

Valeurs réemployées : `tir.vitesse_plancher`, `tir.vitesse_etendue`, `tir.rayon_contre`, `tir.distance_max`, `ballon.hauteur_tete`, `pression.rayon`, `execution.*`, `gardien_provisoire.allure`, `.portee`, `.delai_relance`, `.niveau`. **Aucun réglage tactique nouveau.** Les réglages de R40-R42 et R69 restent chargés pour l'état éteint.

**Interrupteurs** (un par règle, éteints par défaut, clés `regles_allumees`) :

| Règle | Propriété | Clé | Éteinte |
|---|---|---|---|
| R131 | `AvecDispersionDuTir` | `dispersion_du_tir` | 4° × E et 3° × E |
| R132 | `AvecPiedDuTir` | `pied_du_tir` | F = 1. Sans effet sans R131 |
| R133 | `AvecChanceDuTirUnique` | `chance_du_tir_unique` | p de R40, k de R41 |
| R134 | `AvecChoixDeLaVisee` | `choix_de_la_visee` | Point de R42, v_max |
| R135 | `AvecArretDuGardien` | `arret_du_gardien` | R69 |
| R136 | `AvecGardienSurLaBissectrice` | `gardien_bissectrice` | R68 |
| R137 | `AvecGardienQuiMonte` | `gardien_monte` | a = `avancee_tir`. Sans effet sans R136 |
| R138 | `AvecGardienSortOuTient` | `gardien_sort_ou_tient` | Il tient toujours (clé distincte de `sortir_ou_tenir`, R119-R125) |
| R139 | `AvecGardienSelonSesAttributs` | `gardien_attributs_de_course` | Valeurs de `gardien_provisoire` |

Option de match `--avec-tir-et-gardien` (les neuf ; nom au choix de la Technique) ; **`./simu rejouer` accepte la même option**, et un test le vérifie. Le bandeau « GARDIEN PROVISOIRE » tombe quand R135, R136 et R138 sont allumées.

**Compteurs hors journal** (des signaux, jamais des cibles), sous « Tir et gardien (R131 à R139) » :
- (a) **conversion par bande** (0-6, 6-12, 12-18, 18-25, 25 m et plus) et par angle (|v| ≤ 9,16 m ou au-delà), avec, pour chaque case, le p estimé moyen et l'intervalle de Wilson du taux mesuré ;
- (b) tirs cadrés, non cadrés, contrés, par part de vitesse et par surface ; tirs du pied faible ;
- (c) arrêts par hauteur (bas < 0,8 m, mi, haut > 1,6 m), à comparer à l'ordre de G4 ;
- (d) points visés choisis (carte 9 × 3) ;
- (e) distance du gardien à sa ligne au pas de chaque tir (répartition) ; pas en `fermeture_gardien`, en `sortie_gardien`, et ballons pris en sortie.

## 4. Validation : situations et tests

Repère des situations S16 et S42 : l'équipe A attaque vers x = 105, B1 garde ce but, poteaux en y = ±3,66. **Les positions des scènes sont en (u ; v), repère de l'équipe A, v vers la droite du tireur, comme S16 et S17 ; au journal, y = −v** (relecture du 2026-12-20 : S83 mélangeait les deux). Attributs 50, taille 180, pied droit, `pied_faible` 50, réflexes 50. Les nombres viennent de `calculs/tir_et_gardien.py` (écrit le 2026-12-20, à lancer par le CEO), qui fait foi. Si une scène ne montre pas ce qu'elle annonce, on change la scène, jamais le constat.

**S81 « la force disperse » (R131 seule allumée).** A10 en (94 ; 0), TIRER forcé, `vise_but` = coin droit du tireur à 0,5 m du poteau (v = +3,16), h = 1,0 ; parcours au sol 11,44 m. Tirages imposés z1 = −1 (vers la droite du tireur, donc vers l'extérieur ; un z1 positif tourne vers sa gauche, R54) et z2 = +1. Gardien B1 figé hors du but.
- `vitesse` 18 : intérieur, σ_h = 2,0°, σ_v = 0,7° : le ballon franchit 0,42 m plus loin du centre que le point visé et 0,15 m plus haut, `franchit` [−3,58 ; 1,15] : **dans le cadre**.
- `vitesse` 23 : cou-de-pied, σ_h = 2,77°, σ_v = 1,42° : 0,585 m et 0,31 m, `franchit` [−3,74 ; 1,31] (3,745 au millimètre) : **à côté** (la marge est de 0,5 m).
- `sans-regle` : 4° et 3° aux deux vitesses : même point franchi aux deux vitesses, [−4,01 ; 1,64], à côté.
- `pression` : B4 figé en (93 ; 0), à 1 m derrière A10 (hors de la trajectoire), vitesse 18 : pression 0,75, E = 1,75 : écarts multipliés par 1,75, `franchit` [−3,90 ; 1,27], **à côté**.

**S82 « le mauvais pied » (R131 et R132).** S81 à 18 m/s, avec B4 figé en (94 ; +2), à 2 m **à la droite** de A10 (pied fort droit ; y = −2 au journal) : pied faible ; pression 0,5, E = 1,5 ; σ_h = 2,0 × 1,37 × 1,5 = 4,11°, σ_v = 0,7 × 1,21 × 1,5 = 1,27° ; `franchit` [−4,03 ; 1,29] ; ligne `tir` avec `pied` = « faible ». Variante `gauche` : B4 en (94 ; −2) : même E, pied fort, σ_h = 3,0°, `franchit` [−3,79 ; 1,23]. Seul F change entre les deux. Variante `ambidextre` : `pied_faible` 100, B4 à droite : σ_h = 3,0°, même `franchit` que `gauche` (`pied` vaut quand même « faible »). Les σ ne sont pas au journal : le test lit `franchit`.

**S83 « il choisit son coin » (R131 à R135).** A10 en (89 ; 0), libre, attribut 50 ; B1 en (103 ; 0) (bissectrice, a = 2 m), qui décide (pas figé). A10 tire au pas 1 (option tir forcée, visée choisie).
- Trois candidats du coin bas droit (v_A = 3,16, h_A = 0). Dans le plan du gardien : v_b = 2,765, Δ = 2,94 m, parcours 14,27 m.
  - 0,6 × 23 = 13,8 m/s : t_g = 1,03 s, C = 3,85 m : **arrêté** si le tir est exact ;
  - 0,8 × 23 = 18,4 m/s (intérieur) : t_g = 0,78 s, C = 3,07 m : **arrêté** si exact ; but seulement pour un écart vers l'extérieur : p = 0,1499 sur la grille (≈ 0,18 sans grille) ;
  - 23 m/s (cou-de-pied) : t_g = 0,62 s, C = 2,61 m : **but** si exact ; 27 % des tirs à côté ; p = 0,3786 sur la grille (≈ 0,40 sans grille).
- **Ce qu'on voit** : A10 frappe fort, à ras de terre, dans un coin (p = 0,3786 contre ≈ 0,29 en haut et ≈ 0,25 à mi-hauteur, grille ; deux nœuds de ces deux hauteurs sont à moins d'un millimètre de la limite C, le programme fait foi). Les deux coins sont à égalité exacte (sommes entières) : l'ordre de R134 prend le v_A le plus grand, le coin droit du tireur, `vise_but` [−3,16 ; 0] dans le journal. La ligne `tir` porte `vitesse` 23, `surface` « cou_de_pied », `p_estime` 0,379.
- `defenseur` : B4 figé en (93 ; +0,79) (y = −0,79 au journal), sur la ligne de ce coin, à 4,08 m de A10 (hors de `pression.rayon`) : 168 nœuds sur 196 sont contrés ; A10 choisit **l'autre coin** (`vise_but` [3,16 ; 0]).
- `gardien-decale` : B1 en (103 ; +1,5) (y = −1,5 au journal) : A10 choisit le côté ouvert (v_A < 0, `vise_but` en y > 0).
- `reflexes-80` / `reflexes-20` : p du meilleur candidat strictement plus petit à 80 qu'à 20.
- **Test exact de la fonction unique** : pour un candidat donné et chacun des 196 nœuds (z_i ; z_j), la Physique avec ces tirages imposés, tous les joueurs **de champ** figés et le gardien qui décide (un gardien figé ne tente pas ARRETER, R69), donne l'issue B que la somme a comptée (196 cas, aucun écart). À faire sur le coin bas droit à 23 m/s, sans et avec B4 (`defenseur`), pour que le contre soit essayé.

**S84 « le porteur se déplace, le gardien suit la bissectrice » (R136).** A7, déplacé par la situation avec le ballon, va de (90 ; −15) à (90 ; +15) à 5 m/s, 0,5 m par pas (l'autre joueur bouge). B1 libre, posté au pas 0 sur sa cible pour le ballon en (90 ; −15), tous les autres figés. À ballon en (90 ; 0), la cible est en (103 ; 0) et elle glisse de 0,182 m par mètre de ballon, soit 0,91 m/s (calcul pas à pas avec R8, gardien provisoire et R139 allumée : écart à la cible au plus 0,2 m dès le pas 10). **Ce qu'on voit** : après la première seconde, le gardien reste à 0,2 m ou moins de sa cible ; sa cible est toujours entre la droite centre–ballon et le poteau le plus proche du ballon. `sans-regle` : il suit la droite centre–ballon (R68).

**S85 « l'attaquant seul » (R138).** A9, déplacé par la situation avec le ballon, va de (93 ; 0) vers le but à 5,6 m/s (0,8 × 7), 0,56 m par pas (un CONDUIRE forcé partirait arrêté et ferait glisser le pas). B1 tient en (103 ; 0). La photo du pas 13 montre A9 à 3,28 m, celle du pas 14 à 2,72 m : **au pas 14**, motif `fermeture_gardien`, cible = le ballon, allure 1. Avant : motif `gardien`, aucun pas entre les deux. Variante `pas-seul` : B4 suit A9 à 1 m : B1 tient jusqu'au bout. Variante `sans-regle` : B1 reste à sa place de R68.

**S86 « la passe en profondeur » (R138).** Une passe au sol de A6 entre dans la surface de B ; A9 part de 4 m plus loin que B1 du point d'accès. B1 sort (motif `sortie_gardien`) et prend le ballon (R70). Variante `attaquant-devant` : A9 part 4 m plus près : B1 tient. Le programme cale les positions pour que les deux temps d'accès diffèrent d'au moins 0,3 s (3 pas) : A6, le point visé, B1, A9 et B5 (figé, pour le hors-jeu) sont ses lignes « À REPORTER », **à recopier ici après son premier lancement**. Il suppose la même réaction (R57) pour B1 et A9 : voir la note de relecture, point 9.

**S87 « ballon loin » (R137).** Ballon tenu par A en (60 ; 0), soit 45 m du but gardé par B1 : a = 2 + 11,1 × (45 − 35) / 17,5 = 8,34 m, cible de B1 en (96,66 ; 0). Ballon en (40 ; 0) (65 m) : a = 13,1, cible en (91,9 ; 0).

**Tests de sens du développeur** :
1. Tout éteint : les empreintes en vigueur le jour du code, au bit près (au 20/12 : `6adb.4c65.52ef` graine 42 et `6902.564c.223a` graine 18 ; plus celles du chantier 1 si codé). S01 à S80 inchangées.
2. Chaque interrupteur seul allumé ne change que ce qu'il nomme (R132 et R137 seules : aucune différence).
3. Un tir central à 11 m a un p plus grand qu'un tir à 25 m excentré de 15 m (audit, chantier 2).
4. Plus de vitesse donne un σ_h plus grand, et un σ_v plus grand encore en proportion.
5. Le pied faible ne donne jamais un σ plus petit que le pied fort.
6. Un défenseur ajouté sur la ligne du point choisi ne fait jamais monter le p du meilleur candidat.
7. Des réflexes plus élevés ne font jamais baisser C ; une taille plus grande non plus.
8. Le test exact de S83 (196 nœuds).
9. Le gardien n'a jamais de cible hors de sa surface ; jamais de cible entre « tenir » et « fermer » ou « sortir ».
10. Deux photos identiques donnent la même décision ; les deux équipes, en miroir, font les mêmes choix.

**Critères de fin** (audit, chantier 2) : interrupteurs éteints, empreintes d'avant ; S81 à S87 montrent leurs constats aux nombres du programme ; le test exact passe ; aucun fichier de test modifié pour masquer. Sur 20 graines, lot allumé, on relève le compteur (a) à côté des repères de la fiche 10 : 14,7 % dans la surface et 4,2 % hors surface (Opta 2024-25), environ un but pour dix tirs (Wyscout 2017-18). **On les compare, on ne règle rien** : un écart se note pour 2.6 avec le point sans source qu'il met en cause. **Aucun nombre de buts ou de tirs n'est attendu.**

## 5. Ce que le joueur voit

Rien de nouveau dans l'éditeur, aucune vérité affichée : `pied`, `pied_faible`, `reflexes` sont des attributs cachés comme les autres. La consigne `tirs_de_loin` agit toujours (R133, 7), sur la décision seulement. En visionneuse : le gardien glisse sur la bissectrice, monte quand le ballon est loin, se jette sur l'attaquant seul, sort sur une passe trop longue. Les tirs forts partent plus souvent au-dessus. Aucune estimation n'est signée par le staff dans ce lot.

## 6. Ce que font les clubs adverses

Les mêmes règles, pour les deux équipes, sur la même photo, sans tirage dans la Décision. Le tireur adverse lit le même gardien, avec la même fonction ; son p est faux de la même façon que celui du joueur (joueurs figés).

## 7. Trois exemples chiffrés

1. **Cas courant (S83)** : à 16 m face au but, gardien à 2 m de sa ligne. Frapper à 18,4 m/s à l'intérieur, c'est cadrer presque toujours mais se faire arrêter (C = 3,07 m contre Δ = 2,94 m). Frapper à 23 m/s au cou-de-pied, c'est battre le gardien (C = 2,61 m) au prix de 27 % de tirs à côté. Le tireur prend le second : p = 0,38 contre 0,15 sur la grille (≈ 0,40 contre ≈ 0,18 sans grille).
2. **Cas limite, l'autre bouge (S85)** : A9 fonce à 5,6 m/s. Tant qu'il est à plus de 3 m, B1 tient sa place ; au pas où la photo le montre sous 3 m (pas 14), B1 se jette. Un tir pris à 1 m du gardien, 10 m de la ligne, traverse son plan en 0,05 s : τ < 0, C = r0 = 0,90 m. Dans ce plan, le coin bas n'est qu'à 0,32 m de lui en largeur ; en posture basse (centre à 0,5 m), Δ = 0,59 m : arrêté. Sans la posture basse (centre à 1,0 m), Δ = 1,05 m : but. Le gardien qui ferme arrête presque tout ; l'attaquant a intérêt à ne pas tirer (dribble, passe : chantier 3).
3. **Le joueur se trompe** : il met `tirs_de_loin` au cran 5 pour « marquer de loin ». À 28 m dans l'axe, à 23 m/s, le ballon traverse le plan du gardien en 1,13 à 1,14 s : C = 4,14 m (dans l'axe, à ras de terre) à 4,18 m (coin haut), plus que tout Δ du cadre (3,63 m au plus) : tout tir cadré est arrêté. Sur la grille, les 81 candidats valent p = 0,05 (bornerP) : le choix ne se fait plus que par l'ordre fixe de R134 (23 m/s, à ras de terre, v_A = +3,16). Ses joueurs tirent plus souvent de loin (bonus de 0,05), sans marquer davantage. Le cran 5 change la décision, pas la physique.

## 8. Cas limites

- Pas de gardien sur le terrain, ou gardien figé : B ne compte aucun arrêt ; la Physique comme aujourd'hui (R69, précision du 10/12).
- σ = 0 (E = 0 impossible avec `base_technique` 1,5 ; v = 0 refusé par R54) : les 196 nœuds donnent la même trajectoire ; p vaut 0 ou 1, puis bornerP.
- `pied_faible` 100 : F = 1. Absent : 50.
- Tireur dans le plan du gardien ou derrière (a_G ≥ distance du tireur à la ligne) : pas d'arrêt (R135, 1).
- Ballon sur la ligne de but entre les poteaux (d ≤ a) : cible sur la droite centre–ballon (R136, 3).
- Trajectoire parallèle au plan du gardien : elle ne le traverse pas, pas d'arrêt.
- Deux candidats à p égal : ordre fixe de R134.
- `tir.marge_min` ≥ 1,22 : la hauteur « haut » serait sous la mi-hauteur : refusé au chargement.
- Gardien qui ferme et ballon perdu par l'attaquant : la sortie (R138, 2) prend le relais au pas suivant.

## 9. Hors périmètre

Le penalty (le départ du gardien avant le contact, 0,22 s, ne sert qu'à lui : audit problème 14, chantier 5). La volée et la reprise : le moteur ne tire que sur un ballon tenu ; la dispersion d'un ballon qui arrive est sans source (fiche 10, §1, SS), à traiter quand le geste existera. L'erreur systématique du droitier (bas-gauche, haut-droit : qualitative). Le ballon relâché, repoussé ou dévié par le gardien. La prise au pied (chantier 5). Les centres et le jeu haut (chapitre 7 « sorties sur les centres »). La relance (R71). Le ballon masqué par un joueur. La courbe et la gravité du tir (chapitre 7 « Ballon »). La carte de valeur (chantier 3).

## 10. Points sans source et questions pour la Recherche

C2-1 référence E = 1 ; C2-2 marge verticale de 0,5 m ; C2-3 erreur angulaire indépendante de la distance ; C2-4 pied faible déclenché par l'adversaire du côté fort ; C2-5 échelle de `pied_faible` ; C2-6 effet de la pression sur la dispersion ; C2-7 effet de la course ; C2-8 grille 14 × 14 ; C2-9 consigne devenue préférence et 0,05 ; C2-10 marge de 0,5 m ; C2-11 9 × 3 × 3 candidats ; C2-12 le tireur connaît sa dispersion ; C2-13 et C2-14 échelles des réflexes ; C2-15 r0 ; C2-16 extension ; C2-17 hauteur du centre ; C2-18 vitesse latérale ; C2-19 « se déplacer puis plonger » ; C2-20 avancée de 2 m ; C2-21 bissectrice au ballon ; C2-22 hauteur « ballon loin » ; C2-23 52,5 m ; C2-24 définition de « seul » ; C2-25 sortie sans marge ; C2-17 comprend aussi la posture basse (0,5 m).

**Pour `recherche-football`** (rien n'est à combler de tête, fiche 10) :
- (i) La position du gardien au moment d'un tir : distance à sa ligne selon la distance et l'angle (C2-20, C2-21).
- (ii) Portée et vitesse de plongeon de gardiens professionnels en match ; vitesse en pas chassés (C2-14 à C2-19).
- (iii) Dispersion d'un tir en course, sous pression, de loin (C2-3, C2-6, C2-7) : biomécanique du tir en mouvement, données de suivi.
- (iv) Taux d'arrêts par zone du but et par distance (comparaison de C2-17).
- (v) Conversion par bande de distance et d'angle, en table (comparaison du compteur (a)).

## À VALIDER PAR RAPHAËL

A. **La pression agit sur la visée par le facteur existant de R51** (dispersion doublée sous pression maximale) : effet dans le bon sens, ampleur sans source. *Proposition* : garder, c'est l'option retenue le 20/12 ; la question (iii) part à la Recherche.
B. **`tirs_de_loin` devient une préférence**, plus une croyance (R133, 7). Sinon le porteur aurait deux fonctions de chance, contraire à S3. *Proposition* : garder ; un bonus de 0,05 comme les autres curseurs.
C. **Trois attributs nouveaux** : `pied`, `pied_faible` (chapitre 3) et `reflexes` (chapitre 7). Les cinq autres attributs de gardien du chapitre 3 ne sont pas nommés : celui-ci est le seul dont le moteur a besoin aujourd'hui. *Proposition* : les ajouter, 50 par défaut.
D. **Le pied faible seulement quand un adversaire ferme le pied fort** (D8). *Autre choix* : selon le côté du tir. *Proposition* : D8, c'est la source.
E. **Le gardien monte à 13,1 m ballon loin (R137)**, avec un interrupteur à part : il prendra plus de passes en profondeur (R70) et comptera pour le hors-jeu plus haut. *Proposition* : l'allumer après avoir regardé S87 et un match en visionneuse.
F. **R70 garde sa portée de 1,2 m** pour un ballon libre, alors que l'arrêt utilise r0 = 0,9 m. *Proposition* : unifier au chantier 5, avec la prise au pied.
G. **Ordre de travail** : (1) le programme de `design-technique` pour S81 à S87 et la grille ; (2) le code, R131 à R135 d'abord, puis R136 à R139 ; (3) ton regard sur S83 et S85 en visionneuse ; (4) le lot de 20 graines avec le compteur (a), à comparer aux repères sans rien régler.
