# Configuration d'ensemble n°2 : lots 36 à 50, laquelle allumer par défaut ? (2026-12-28 et 29)

Auteur : `design-equilibrage`. Rien n'est réglé, aucun code touché : ce sont des mesures et des propositions. Scénario `base`, **16 graines (1 à 16)**, par équipe et par match, moteur à agents, lots éteints par défaut (empreintes 42 et 18 non touchées, jamais lancées avec les lots).
Cibles réelles : celles de la consigne (tirs 11,5-14 ; buts 1,3 ; < 11 m 2,1 ; 11-18 m 3,9 ; 25 m et + 2,8 ; centres 17-18 ; corners 4,7-5,4 ; précision 84,7 % ; fautes 11-13 ; jaunes 1,6-2,4 ; penaltys 0,15 ; tacles 15-18 ; dribbles 13,7 ; passes ~409) et, pour deux indicateurs que le CSV ne compte pas, les journaux (interceptées au moins 5,1 % ; passes du tiers défensif 30 %).

## 1. Réponse courte

**Configuration retenue : F = plus15 + R247 + R253 + R254 + R258 + R260 + R261 + R263 + R271, sans R246 et sans R248** (46 lots ; liste : `candidate-ensemble-2.txt`). **Repli : O = F sans R254** (45 lots ; `candidate-ensemble-2-repli.txt`). Référence statistique seule : l'ensemble n°1 (A).

- **Statistique** : F est à **7 indicateurs hors cible sur 14** (comme l'ensemble n°1 A, 7 sur 14 ; les 14 autres configurations sont à 8 ou plus) et à 3 écarts d'au moins x1,5.
- **Visuel** : F corrige **les 4 défauts relevés par Raphaël** (immobilité R260, pressing à la perte R258, dégagement malgré un libre R261, dribbles R271 : 11,1 par équipe dans les journaux, 10,3 dans le CSV pour 13,7) ; l'ensemble n°1 en corrige **0 sur 4**.
- **Le prix du visuel** (F moins A, écart apparié, * = l'intervalle ne contient pas zéro) : tirs +3,38 * (12,4 -> 15,8), tirs de 25 m et plus +0,88 *, passes +117 * (500 -> 616, cible 409), centres -6,8 * (25,3 -> 18,5 : R253, c'est un gain), fautes -3,1 * (12,8 -> 9,7, sous la cible), buts +0,38 (pas distinguable de zéro), visites dans la zone de 31,3 à 39,6 (réel 22,3).
- **Aucune configuration avec R246 n'est retenable** : les 8 configurations avec R246 (G à N) sont à 10 à 12 sur 14, tirs 19,6 à 26,7, buts 2,5 à 4,5 (réel 1,3). Elles seules ramènent les interceptées sous 7 % (6,3 % pour I, journal) ; sans R246 elles sont à 14 à 16 %.

## 2. Ce que j'ai mesuré

16 configurations, chacune à 16 graines : **3 reprises** des CSV gardés (A = `ens-b-r247-r248.csv` ; G et H = les CSV des lots 44 à 50, `lot-NN.csv` et `lot-NN-graines-9-16.csv`), **13 jouées** (`ens2-c01` à `ens2-c15`, 8 à 10 minutes chacune, une après l'autre, `./simu balayage --plan lots --lots <liste> --graines 1-16 --nom ens2-<nom> --coeurs 4`). Chaque configuration est reconnue par l'**ensemble de ses lots**, pas par le nom du fichier ; si deux fichiers donnent la même (configuration, graine), les empreintes doivent être égales : le programme n'a affiché aucune ligne `DIVERGENCE`.

Les configurations (R246 + R252 vont ensemble : R252 seule ne change rien, mesuré au n°1) :

| Lettre | Famille | Lots ajoutés à plus15 |
|---|---|---|
| A | n°1 | R247, R248 |
| B | visuel léger, sans R246 | A + R258, R260, R261, R271 |
| C | visuel complet, sans R246 | A + R253, R254, R258, R260, R261, R263, R271 |
| D | C + défense | C + R256, R257 |
| E | C + jeu de passes | C + R266, R267, R270 |
| **F** | **C sans R248** | R247 + R253, R254, R258, R260, R261, R263, R271 |
| G | R246 visuel (lots 44-45) | R246, R247, R248, R252, R258, R260, R261 |
| H | G + dribbles | G + R271 |
| I | R246 visuel complet | R246, R247, R248, R252 + R253, R254, R258, R260, R261, R263, R271 |
| J | I + appels | I + R255 |
| K | I + défense | I + R256, R257 |
| L | I + jeu de passes | I + R266, R267, R270 |
| M | I + cas 1 à 3 de Raphaël | I + R249, R250, R251 |
| N | tout | M + R255, R256, R257, R266, R267, R270 |
| **O** | **F sans R254** | R247 + R253, R258, R260, R261, R263, R271 |
| P | F + appels | F + R255 |

Non retenus dans aucune configuration, avec la raison déjà mesurée : R259 (ne change pas les longues possessions), R262 (touches 52,6 % pour 39,7 %), R264-R265 (pas un levier des tirs ; R265 +2,6 fautes), R268-R269 (aucun effet sur les visites et les tirs).

## 3. Le tableau (14 indicateurs du CSV)

Lecture : case sans parenthèse = dans la cible (l'intervalle à 95 % de la moyenne des 16 graines touche la cible, 1,96 écart-type / racine de 16) ; `(x1.4)` = hors cible, de ce facteur à la borne la plus proche. « Hors cible /14 » est un compte ; « dont >= x1,5 » compte les gros écarts ; « visuel noyau /4 » = défauts de Raphaël corrigés (immobilité, pressing, dégagement, dribbles) ; « visuel étendu /6 » = défenseur qui rate (R246), cas 3 (R246 + R249), cas 1-2 (R251), centre estimé (R253), défenseurs dans la surface sur centre (R256), 2e défenseur (R263). Précision : colonne `erreur_passes` = % de passes non reçues (réel 15,3). Programme : `tableau-ensemble-2.py`.

| Configuration | tirs | buts | tirs_d1 | tirs_d2 | tirs_d4 | centres | corners | erreur_passes | fautes | jaunes | penaltys | tacles | dribbles | passes | hors cible /14 | dont >= x1,5 | visuel noyau /4 | visuel étendu /6 |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| A  ensemble n°1 (R247+R248) | 12.38 | 1.56 | 1.97 | 5.81 (x1.5) | 2.34 (x1.2) | 25.28 (x1.4) | 2.12 (x2.2) | 20.98 (x1.4) | 12.75 | 2.44 | 0.09 | 15.44 | 2.84 (x4.8) | 499.56 (x1.2) | 7 | 2 | 0 | 0 |
| B  visuel léger sans R246 (A+R258,R260,R261,R271) | 16.72 (x1.2) | 2.16 (x1.7) | 2.69 (x1.3) | 8.47 (x2.2) | 2.75 | 29.31 (x1.6) | 2.72 (x1.7) | 19.70 (x1.3) | 11.31 | 2.78 | 0.28 | 14.19 | 13.44 | 498.41 (x1.2) | 8 | 4 | 4 | 0 |
| C  visuel complet sans R246 (A+R253,R254,R258,R260,R261,R263,R271) | 16.41 (x1.2) | 2.00 (x1.5) | 2.81 (x1.3) | 8.09 (x2.1) | 3.00 | 20.84 (x1.2) | 2.53 (x1.9) | 17.42 (x1.1) | 9.62 (x1.1) | 2.00 | 0.19 | 14.66 | 10.41 (x1.3) | 622.56 (x1.5) | 10 | 4 | 4 | 2 |
| D  C + défense (R256,R257) | 20.19 (x1.4) | 3.31 (x2.5) | 4.47 (x2.1) | 8.69 (x2.2) | 4.19 (x1.5) | 25.31 (x1.4) | 3.06 (x1.5) | 17.69 (x1.2) | 10.03 | 2.44 | 0.31 | 15.34 | 9.94 (x1.4) | 592.00 (x1.4) | 10 | 4 | 4 | 3 |
| E  C + jeu de passes (R266,R267,R270) | 17.62 (x1.3) | 2.41 (x1.9) | 2.84 (x1.4) | 8.69 (x2.2) | 2.84 | 20.31 (x1.1) | 2.22 (x2.1) | 17.88 (x1.2) | 9.09 (x1.2) | 2.09 | 0.16 | 15.78 | 9.75 (x1.4) | 605.12 (x1.5) | 10 | 3 | 4 | 2 |
| F  C sans R248 | 15.75 | 1.94 (x1.5) | 2.59 | 6.88 (x1.8) | 3.22 | 18.47 | 2.50 (x1.9) | 17.55 (x1.1) | 9.66 (x1.1) | 2.38 | 0.28 | 16.62 | 10.31 (x1.3) | 616.34 (x1.5) | 7 | 3 | 4 | 2 |
| G  R246+R252 + R258,R260,R261 | 22.34 (x1.6) | 3.16 (x2.4) | 3.44 (x1.6) | 11.59 (x3.0) | 3.84 (x1.4) | 35.28 (x2.0) | 3.41 (x1.4) | 11.07 (x1.4) | 12.06 | 2.50 | 0.47 (x3.1) | 16.00 | 4.66 (x2.9) | 497.88 (x1.2) | 11 | 7 | 3 | 1 |
| H  G + R271 | 22.31 (x1.6) | 3.19 (x2.5) | 3.75 (x1.8) | 12.09 (x3.1) | 3.12 | 34.28 (x1.9) | 3.31 (x1.4) | 11.12 (x1.4) | 13.19 | 3.12 (x1.3) | 0.69 (x4.6) | 16.22 | 14.47 | 496.81 (x1.2) | 10 | 6 | 4 | 1 |
| I  R246+R252 + visuel complet | 21.75 (x1.6) | 2.50 (x1.9) | 3.53 (x1.7) | 10.66 (x2.7) | 4.38 (x1.6) | 24.34 (x1.4) | 3.47 (x1.4) | 9.23 (x1.7) | 9.19 (x1.2) | 1.84 | 0.31 | 17.75 | 10.44 (x1.3) | 597.94 (x1.5) | 11 | 6 | 4 | 3 |
| J  I + appels (R255) | 19.56 (x1.4) | 2.81 (x2.2) | 3.06 (x1.5) | 8.50 (x2.2) | 3.59 | 22.03 (x1.2) | 2.97 (x1.6) | 9.22 (x1.7) | 8.81 (x1.2) | 2.38 | 0.41 (x2.7) | 16.03 | 9.72 (x1.4) | 646.34 (x1.6) | 11 | 6 | 4 | 3 |
| K  I + défense (R256,R257) | 23.62 (x1.7) | 3.56 (x2.7) | 4.69 (x2.2) | 11.22 (x2.9) | 4.88 (x1.7) | 29.69 (x1.6) | 3.88 | 9.62 (x1.6) | 8.81 (x1.2) | 1.94 | 0.44 (x2.9) | 16.16 | 10.28 (x1.3) | 577.31 (x1.4) | 11 | 8 | 4 | 4 |
| L  I + jeu de passes (R266,R267,R270) | 21.81 (x1.6) | 2.97 (x2.3) | 3.50 (x1.7) | 10.78 (x2.8) | 3.88 (x1.4) | 26.47 (x1.5) | 3.94 | 9.64 (x1.6) | 9.78 (x1.1) | 3.03 | 0.41 (x2.7) | 16.94 | 11.69 (x1.2) | 587.09 (x1.4) | 11 | 6 | 4 | 3 |
| M  I + cas 1 à 3 (R249,R250,R251) | 25.88 (x1.8) | 3.53 (x2.7) | 4.94 (x2.4) | 11.91 (x3.1) | 4.94 (x1.8) | 30.28 (x1.7) | 3.69 (x1.3) | 5.66 (x2.7) | 7.84 (x1.4) | 1.78 | 0.34 (x2.3) | 16.81 | 13.72 | 567.88 (x1.4) | 11 | 8 | 4 | 5 |
| N  tout (M + R255,R256,R257,R266,R267,R270) | 26.72 (x1.9) | 4.53 (x3.5) | 5.78 (x2.8) | 11.06 (x2.8) | 5.62 (x2.0) | 34.62 (x1.9) | 3.69 (x1.3) | 5.66 (x2.7) | 8.22 (x1.3) | 1.97 | 0.56 (x3.8) | 14.72 | 12.06 (x1.1) | 605.25 (x1.5) | 12 | 8 | 4 | 6 |
| O  F sans R254 (R247+R253,R258,R260,R261,R263,R271) | 17.00 (x1.2) | 1.84 (x1.4) | 2.69 (x1.3) | 8.09 (x2.1) | 3.69 (x1.3) | 20.62 (x1.1) | 2.81 (x1.7) | 19.32 (x1.3) | 11.88 | 3.00 (x1.2) | 0.09 | 17.59 | 13.59 | 519.84 (x1.3) | 10 | 2 | 4 | 2 |
| P  F + appels (R255) | 16.25 (x1.2) | 2.75 (x2.1) | 2.59 | 7.12 (x1.8) | 3.25 | 18.16 | 2.25 (x2.1) | 17.32 (x1.1) | 8.25 (x1.3) | 2.06 | 0.34 | 15.25 | 9.25 (x1.5) | 661.50 (x1.6) | 8 | 4 | 4 | 2 |

**Ce que la colonne « hors cible » ne dit pas** : à 16 graines elle bouge de 2 à 3 colonnes entre deux configurations quasi identiques (F 7, C 10, O 10 : voir 4). Lire les écarts appariés, pas le seul rang.

## 4. Les trois meilleurs et les trois pires de la configuration retenue F (et de ses voisines)

| | Meilleurs (dans la cible ou au bord) | Pires |
|---|---|---|
| **F** (retenue) | centres 18,47 (cible 17-18) ; jaunes 2,38 ; tacles 16,62 ; tirs 15,75 dedans mais à +13 % (intervalle +/-2) | **corners 2,50 (x1,9)** ; **tirs de 11 à 18 m 6,88 (x1,8)** ; **passes 616 (x1,5)**, buts 1,94 (x1,5) |
| A (n°1) | tirs 12,38 ; fautes 12,75 ; tacles 15,44 | dribbles 2,84 (x4,8) ; corners 2,12 (x2,2) ; centres 25,3 (x1,4) |
| O (repli) | fautes 11,88 ; tacles 17,59 ; dribbles 13,59 | tirs de 11 à 18 m 8,09 (x2,1) ; corners 2,81 (x1,7) ; passes 520 (x1,3) |
| B | dribbles 13,44 ; fautes 11,31 ; tirs de 25 m et plus 2,75 | tirs de 11 à 18 m 8,47 (x2,2) ; buts 2,16 (x1,7) ; corners 2,72 (x1,7) |

## 5. Les indicateurs des journaux (8 graines, empreintes identiques au CSV : 8 sur 8 pour A, B, F, O, I)

Fichier : `ensemble-2-journaux.txt`. Par équipe et par match.

| | A (n°1) | B | **F** | **O** | I (R246) | Cible |
|---|---|---|---|---|---|---|
| Passes interceptées (part) | 16,3 % | 15,5 % | 14,1 % | 15,0 % | **6,3 %** | au moins 5,1 % |
| Passes du tiers défensif (part) | 9,3 % | 10,4 % | **27,1 %** | 9,6 % | 27,9 % | 30 % |
| Visites dans la zone de moins de 25 m | 31,3 | 41,4 | **39,6** | 38,6 | 46,2 | 22,3 |
| Dribbles tentés | 2,4 | 15,2 | 11,1 | 13,4 | 10,5 | 13,7 |
| Possessions longues entourées (par match) | 83 | 75,5 | 37 | 72 | 29 | |
| Temps pressé ou engagé pendant elles | 2,5 % | 52 % | 45 % | 52 % | 28 % | |

(La dernière ligne : le programme `resume_du_lot_50.py` l'appelle « pas de pressing ou d'engagement », mais la lecture du code, `diagnostic_lot_44.py` l. 189-193, montre que c'est la part du temps **avec** pressing ou engagement ; je l'ai relue ainsi. C'est la seule mesure de « le porteur n'est jamais pressé » : dans A le porteur entouré n'est pressé que 2,5 % du temps, dans F 45 %.)

- **Le tiers défensif** : seul R254 le fait passer de 9 à 27 % (F et I) ; O, qui n'a pas R254, reste à 9,6 %. C'est le seul levier connu de la cause du lot 49. Son prix : 616 passes au lieu de 520 (O) et 9,7 fautes au lieu de 11,9.
- **Les interceptées sont au-dessus du plancher partout** (le plancher de 5,1 % n'est un plafond nulle part) ; seul R246 les met à 6 %. Le doc ne dit pas si 16 % est trop (point 2 de « À valider »).

## 6. R248 et R254 : ce que les écarts appariés autorisent à dire

- **R248 (geste de frappe, sans source)** : C moins F (R248 allumée moins éteinte) : tirs +0,66 [-1,75 ; +3,06], buts +0,06, tirs de 11 à 18 m +1,22 [-0,65 ; +3,09] ; seuls centres +2,38 * et tacles -1,97 * sortent. **C et F ne sont pas séparés** sur les tirs et les buts ; F est un peu plus près sur les centres et les tacles et n'embarque pas de valeur sans source (`tir.geste` = 2 pas, L38-1). C'est la raison de la préférence pour F, pas une mesure.
- **R254 (relance du défenseur pressé)** : O moins F (R254 éteinte moins allumée) : passes -96,5 *, fautes +2,2 *, dégagements +3,3 *, dribbles +3,3 *, penaltys -0,19 *, tirs +1,25 [-1,16 ; +3,66] (pas distinguable de zéro). Donc R254 : tiers défensif x2,8 (9,6 -> 27,1 %), passes +19 %, fautes -18 % ; **pas d'effet distinguable sur les tirs, les buts, les visites**.
- **R255 (appels)** : P moins F : buts +0,81 * (1,94 -> 2,75), passes +45 *, tirs +0,50 (pas distinguable). P est à 8 sur 14 : l'abaissement des tirs vu au n°1 (12,4 -> 10,0) ne se retrouve pas au-dessus du visuel.
- **Défense R256 + R257** (D moins C ; K moins I) : buts +1,31 * et +1,06 *, centres +4,5 * et +5,3 *, tirs +3,78 * (D) : confirmé, les défenseurs dans la surface coûtent des buts. Aucune configuration retenue ne les contient.
- **Jeu de passes R266 + R267 + R270** (E moins C ; L moins I) : tirs +1,22 et +0,06, buts +0,41 et +0,47, aucun écart distinguable de zéro sauf les passes (-17 * pour E). Inertes sur les statistiques, comme au lot 47.
- **Cas 1 à 3 de Raphaël, R249 + R250 + R251** (M moins I) : tirs +4,12 *, centres +5,94 *, dribbles +3,28 *, précision 94,3 % (passes non reçues 5,7 % pour 15,3 réel), buts +1,03 (limite) : M est à 11 sur 14 et 8 gros écarts. Le cas 3 se corrige (R246 + R249) **au prix** de buts x2,7 et de passes trop précises.
- **R246 sur le visuel complet** (I moins C) : tirs +5,34 *, tacles +3,09 *, centres +3,50 *, tirs de 11 à 18 m +2,56 * ; ce que R246 apporte (interceptées 6,3 %) et ce qu'il coûte se chiffrent ici.

## 7. Ce qui reste dans la configuration retenue F, et la règle qui le traiterait (rien n'est codé ni réglé)

| Défaut restant | Mesure | Ce qui le traiterait |
|---|---|---|
| **Tirs** 15,75 (cible 11,5-14), buts 1,94 (x1,5), tirs de 11 à 18 m 6,88 (x1,8) | +3,4 tirs sur le n°1 : le visuel (R258, R260 : lot 44 +4,19 *) fait gagner du temps au porteur, donc des visites | **Règle de Décision** (`tech-moteur-ia` + `design-equilibrage`) : la valeur d'arrivée de la conduite et de la passe vers l'avant (note de la conduite 1,00 sous pression : lots 41, 42 et 49 ; la conduite a la note la plus haute dans 90 % des cas) ; pas un réglage |
| **Visites dans la zone** 39,6 (réel 22,3 ; n°1 : 31,3) | x1,8 ; les lots 47 à 50 ont écarté la durée du séjour, l'entrée, la relance, le dribble comme causes | même règle : choix entre passer vers l'avant et conduire hors du tiers défensif ; **première cause à mesurer sur F : les 25-35 m (lot 49)** |
| **Passes totales** 616 (cible 409, x1,5) | R254 ajoute 117 passes ; défensif vers défensif 97 pour 58 au réel (lot 41) | **Règle de Décision** : « un défenseur pressé joue court sur place » est remplacé par « se dégage vers un espace libre » ; Raphaël a dit « la passe doit se faire plus tôt », pas « plus souvent » ; ou repli O |
| **Corners** 2,50 (cible 4,7-5,4, x1,9) | aucune configuration sans R246 ne dépasse 3,1 ; avec R246 3,3 à 3,9 | **Règle de Physique** (`tech-moteur-physique`) sur l'issue d'un ballon contré ou dévié par un défenseur (R242, lot 33) et sur le dégagement sous pression (erreur d'angle jusqu'à 90 degrés, lot 44) ; fiche `lot-36-origine-des-corners-wyscout.txt`. R261 retire des dégagements (12,5 -> 5,4) : moins de ballons sortis |
| **Interceptées 14 %** (plancher 5,1 %), défenseur « trop parfait », cas 3 non corrigé | R246 les ramène à 6 % mais coûte x1,6 en tirs | **Décision de Raphaël** (point 1) ; à rejouer seulement après la règle de choix de la passe vers l'avant ci-dessus |
| **Dribbles** 10,3 (CSV) / 11,1 (journaux) pour 13,7 | l'étalonnage de R271 donnait 14,5 sur la configuration R246 | pas à retoucher ici ; R271 est étalonnée sur le compte réel (L50-1) |
| **Porteur entouré** : 45 % du temps pressé, 37 possessions longues par match | amélioré sur A (2,5 %, 83) mais pas fermé | **Règle de Décision / Physique** : un deuxième joueur qui engage (lots 44 à 46 : la limite est le seuil 0,7 de R228 plus R102) |
| Fautes 9,7 (x1,1 sous la cible), penaltys 0,28 (dans la cible, intervalle large) | R254 -3,1 fautes | rien : le signal change avec R254 |

## 8. À valider par Raphaël

1. **Quelle configuration allumer par défaut** : recommandation **F**, repli **O**. À lui de voir à l'écran (section 9) : les quatre défauts qu'il a relevés sont-ils corrigés, et le jeu court du défenseur (R254, 27 % de passes du tiers défensif) lui plaît-il ? S'il préfère moins de passes de relance, O.
2. **R246 (le défenseur qui rate) : oui ou non ?** C'est le vrai choix. Sans R246 : tirs 15-17, buts 1,9-2,2, mais 14 % de passes interceptées et le cas 3 non corrigé. Avec R246 + R249 (M) : cas 3 corrigé, interceptées 6 %, mais tirs 26, buts 3,5. Le doc ne tranche pas ; **Raphaël a dit que le cas 3 est « absolument pas réaliste »** : c'est un coût visuel que F laisse en place.
3. **Passes interceptées : plancher ou plafond ?** 5,1 % Wyscout est un plancher ; la fiche 03 (Opta) donne environ 2 % (7 à 10 interceptions par équipe et par match) ; le moteur est à 14-16 % sans R246. Pas de plafond sourcé.
4. **R248 (geste de frappe, `tir.geste` = 2 pas, sans source)** : F l'omet ; l'ajouter donne C (aucun écart distinguable sur les tirs et les buts, tacles -2,0 *, centres +2,4 *).
5. **Passes millimétrées rares, par les meilleurs seulement (cas 1 et 2)** : R251 est dans M seule ; tous les joueurs ont `passe` = 50 ; aucune configuration retenue ne la contient (déjà signalé aux lots 39 et 40).
6. **Valeurs sans source embarquées par F** : L41-1 (un tiers de la longueur), L41-2 (plafonds de centre issus d'une hypothèse sur le tag 801), L44-1 à L44-6 (contre-pressing, course, porteur libre), L45-1 (4 m), R263 (hypothèse sans source ; tacles 16,6, dans la bande), L50-1 (parts de dribble étalonnées sur le compte du réel).
7. Le dessin du « visuel noyau » (4 défauts) est le mien : à lire comme une liste de règles allumées dont l'effet est vu en journal (dribbles, dégagements, temps pressé), pas comme un jugement de réalisme (pas vu à l'écran).

## 9. Comment le vérifier

1. `cat qualite/balayage/2026-12-23/candidate-ensemble-2.txt` : 46 lots séparés par des virgules (les 38 de plus15, `r247-...`, puis `r253` `r254` `r258` `r260` `r261` `r263` `r271`) ; pas de `r248`, pas de `r246`.
2. Le tableau : `python3 -I qualite/balayage/2026-12-23/tableau-ensemble-2.py qualite/balayage/2026-12-23/*.csv` : 16 lignes, la ligne F finit par `| 7 | 3 | 4 | 2 |` et la ligne A par `| 7 | 2 | 0 | 0 |` ; aucune ligne `DIVERGENCE`. Le fichier `ensemble-2-tableau.txt` en est la copie.
3. Refaire F (10 minutes) : `cd jeu && ./simu balayage --plan lots --lots "$(cat ../qualite/balayage/2026-12-23/candidate-ensemble-2.txt)" --graines 1-16 --nom controle-f --coeurs 4` ; l'empreinte de la graine 1 doit être `ebe4.e6ed.25ba` (graine 2 : `d682.44e5.30b6`) ; pour le repli O : graine 1 `cd83.f89b.04cd`.
4. **Voir F à l'écran** : `cd jeu && ./simu rejouer --graine 1 --lots "$(cat ../qualite/balayage/2026-12-23/candidate-ensemble-2.txt)"` ; ce qu'il doit voir : le porteur libre qui avance sans s'arrêter (R260), des rouges qui pressent à la perte (R258), des dégagements remplacés par une passe courte quand un coéquipier est libre (R261), des dribbles (R271). Ce qu'il doit voir **encore** : une passe coupée par l'élan d'un défenseur (cas 3), trop de tirs de 11 à 18 m, peu de corners.
5. Les journaux : `ensemble-2-journaux.txt` (8 graines, 5 configurations) ; la commande de chaque mesure est dans son en-tête.

## 10. Ce que cette mesure ne dit pas

- 16 graines, une valeur de chaque réglage ; intervalles de +/-1 à 2 tirs, +/-0,7 but ; le **rang** par nombre de colonnes dans la cible bouge de 2 à 3 colonnes entre deux configurations non séparées (F 7, C 10).
- Les journaux sont sur 8 graines et 5 configurations seulement (A, B, F, O, I).
- Non jouées : R262, R264, R265, R268, R269, R259 ; B sans R248, E sans R248, F + R256/R257 ; R246 sans R248 ; pas de cinquante saisons, pas de scénario autre que `base`.
- Le « visuel » n'est pas jugé à l'écran : seul Raphaël le peut ; aucun clip n'a été produit.
- `./simu match` a **écrasé** `jeu/sorties/matchs/match-1` à `match-8` (journaux et pages, refabricables) ; la graine 42 n'a pas été touchée.
