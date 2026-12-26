# Configuration d'ensemble : lots 19 à 40, laquelle garder ? (2026-12-26)

Auteur : `design-equilibrage`. Rien n'est réglé : aucun réglage n'a été changé, aucun code touché. Tout ce qui suit se recalcule (section 7).
Par équipe et par match, scénario `base`, **16 graines (1 à 16)**, moteur à agents, lots éteints par défaut (empreintes 42 et 18 non touchées).

## 1. Réponse courte

**Configuration retenue : plus15 + R247 + R248** (40 lots ; liste : `candidate-ensemble.txt`), c'est-à-dire les lots 19 à 35, le tir de loin selon la surface encombrée, le geste de frappe, **sans R246, R249, R250, R251, R252**.

Pourquoi, en une phrase : sur 23 configurations mesurées (plus15 et 22 sous-ensembles des lots 36 à 40), c'est celle qui a le moins d'indicateurs hors cible (5 sur 12, à égalité avec plus15 et R247 seule) et la plus petite somme d'écarts ; **toutes les configurations qui contiennent R246 sont à 7 hors cible ou plus, avec des tirs à 17-27 et des buts à 1,9-3,7** (réel 11,5-14 et 1,3), et elles sont pires sur les passes (trop précises : 88 à 94 % de passes reçues selon le CSV, contre 84,7 %).

**Mais ce n'est pas une victoire** : la configuration retenue garde le défenseur « trop parfait » (16,5 % des passes interceptées, 3 fois le plancher réel de 5,1 %), une précision trop basse (79,0 %), des centres 1,4 fois trop nombreux, des corners 2,2 fois trop rares, et elle **laisse intact le cas 3 de Raphaël** (passe jouée à travers un défenseur lancé). Les lots 36 à 40 ne se combinent pas en une configuration qui ferme ces défauts : **le blocage est le choix des passes à moins de 25 m du but, une règle de Décision** (section 5).

Trois meilleurs indicateurs de la retenue : tirs 12,38 (cible 11,5 à 14, dedans), fautes 12,75 (11 à 13, dedans), tirs de moins de 11 m 1,97 (cible 2,1, à 6 %). Trois pires : **corners 2,12 (cible 4,7 à 5,4, ×2,2)**, **passes réussies arrivant à moins de 25 m du but 29,8 (cible 18,85, ×1,6)**, **tirs de 11 à 18 m 5,81 (cible 3,9, ×1,5)**. Le détail est en section 4.

## 2. Ce qui a été mesuré, et comment on le relit

- **13 configurations déjà mesurées** (CSV des lots 36 à 40, copiés dans ce dossier ou dans `jeu/sorties/balayage/`) : je les ai **reprises, pas rejouées**, après avoir vérifié que chaque couple (configuration, graine) présent dans deux fichiers a la **même empreinte** (aucune divergence). La clé d'une configuration est l'ensemble de ses lots, pas son nom.
- **10 configurations nouvelles**, 16 graines chacune, `./simu balayage --plan lots --lots <liste> --graines 1-16 --nom <nom> --coeurs 4` (6 à 8 minutes chacune) : `ens-a-r247`, `ens-b-r247-r248`, `ens-c-r248`, `ens-d-r246-r247-r249-r252`, `ens-e-r246-r247-r248-r249-r252`, `ens-f-r246-r247-r248-r249`, `ens-g-tout` (R246 à R252), `ens-h-r246-r247-r248-r251`, `ens-j-r246-r248-r249-r252`, `ens-k-r246-r249-r252`, plus une vérification à 2 graines, `ens-z-r246-r248-r252-2graines` (voir 6). Les CSV sont `ens-*.csv` dans ce dossier.
- **Indicateurs de journaux** (interceptées, précision hors centres, passes à moins de 25 m, séries) pour **cinq** configurations seulement (celles qui comptent) : 16 matchs rejoués par configuration (`./simu match --graine N --lots <liste>`), **empreinte de chaque match identique à celle du CSV du balayage** (80 sur 80), puis `comparer_lot_30.py extraire`, `comparer_lot_36.py`, `passes_dans_la_zone_lot_38.py`, `series_dans_la_zone_lot_38.py`. Copies : `ensemble-passes.csv`, `ensemble-passes-16-graines.md`, `ensemble-passes-dans-la-zone.txt`, `ensemble-series-dans-la-zone.txt`.
- **Écart à la cible** (programme `tableau-ensemble.py`, gardé dans ce dossier) : facteur multiplicatif entre la valeur du moteur et la borne la plus proche de la cible (×1,0 = dans la cible ; rien n'est affiché quand l'intervalle à 95 % des 16 graines touche la cible). Pour la précision des passes, le facteur porte sur la part de passes **ratées** (15,3 % réel) ; le chiffre du CSV est `passes_recues / passes` (centres compris), il suit le chiffre des journaux à moins de 1 point près (plus15 : 80,0 contre 79,4). **Aucune moyenne ne masque rien** : la table donne les 12 colonnes, la colonne « hors cible » est un compte, pas une note.
- **Cibles** (par équipe et par match ; ce sont les repères de la consigne, tirés des fiches `recherche/statistiques/03, 05, 09, 09c, 10` et de la fiche 10 pour l'interception) : tirs 11,5 à 14 ; buts 1,3 ; tirs de moins de 11 m 2,1 ; de 11 à 18 m 3,9 ; de 25 m et plus 2,8 ; centres 17 à 18 ; corners 4,7 à 5,4 ; précision 84,7 % ; fautes 11 à 13 ; jaunes 1,6 à 2,4 ; penaltys 0,15 ; tacles 15 à 18 ; interceptées « au moins 5,1 % » (un plancher, pas une cible) ; passes réussies arrivant à moins de 25 m 18,85 (14,36 + 4,49, `lot-38-passes-dans-la-zone.txt`).

## 3. Le tableau : plus15 et 22 sous-ensembles des lots 36 à 40, du moins mauvais au plus mauvais, du moins mauvais au plus mauvais

Lecture : une case sans parenthèse est dans la cible (l'intervalle à 95 % de la moyenne des 16 graines la touche) ; `(x1.4)` = hors cible, de ce facteur. Colonne « hors cible » : nombre de colonnes avec parenthèse, sur 12. « Somme des log » : somme des logarithmes des facteurs, un seul chiffre pour départager, **à ne pas lire seul**. `d1`, `d2`, `d4` = tirs de moins de 11 m, de 11 à 18 m, de 25 m et plus. `erreur_passes` = % de passes non reçues (réel 15,3).

| Configuration (lots ajoutés à plus15) | tirs | buts | tirs_d1 | tirs_d2 | tirs_d4 | centres | corners | erreur_passes | fautes | jaunes | penaltys | tacles | hors cible | somme des log(facteur) |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| r247+r248 | 12.38 | 1.56 | 1.97 | 5.81 (x1.5) | 2.34 (x1.2) | 25.28 (x1.4) | 2.12 (x2.2) | 20.98 (x1.4) | 12.75 | 2.44 | 0.09 | 15.44 | 5 / 12 | 2.76 |
| r247 | 13.16 | 1.78 (x1.4) | 1.97 | 6.47 (x1.7) | 3.12 | 25.47 (x1.4) | 2.00 (x2.4) | 21.07 (x1.4) | 13.34 | 2.72 | 0.09 | 16.53 | 5 / 12 | 3.14 |
| plus15 | 15.25 | 1.59 | 1.78 | 5.75 (x1.5) | 6.19 (x2.2) | 24.78 (x1.4) | 2.38 (x2.0) | 20.05 (x1.3) | 12.38 | 2.62 | 0.19 | 15.06 | 5 / 12 | 3.22 |
| r248 | 16.34 (x1.2) | 1.69 | 2.28 | 5.19 (x1.3) | 7.03 (x2.5) | 24.41 (x1.4) | 3.09 (x1.5) | 20.75 (x1.4) | 11.81 | 2.81 | 0.25 | 14.94 | 6 / 12 | 3.41 |
| r246+r247+r251 | 16.94 (x1.2) | 2.25 (x1.7) | 3.00 (x1.4) | 8.06 (x2.1) | 3.50 | 35.53 (x2.0) | 3.19 (x1.5) | 9.98 (x1.5) | 11.91 | 2.47 | 0.19 | 17.97 | 7 / 12 | 3.79 |
| r246+r247+r249+r252 | 18.75 (x1.3) | 3.69 (x2.8) | 3.75 (x1.8) | 9.09 (x2.3) | 3.06 | 41.41 (x2.3) | 3.53 (x1.3) | 8.52 (x1.8) | 11.03 | 2.69 | 0.25 | 14.28 | 7 / 12 | 5.23 |
| r246 | 23.38 (x1.7) | 2.06 (x1.6) | 2.69 | 8.66 (x2.2) | 8.41 (x3.0) | 31.72 (x1.8) | 4.06 | 11.08 (x1.4) | 12.03 | 2.78 | 0.41 (x2.7) | 17.47 | 7 / 12 | 5.30 |
| r246+r247+r248+r249 | 21.38 (x1.5) | 3.47 (x2.7) | 4.16 (x2.0) | 10.88 (x2.8) | 3.09 | 40.69 (x2.3) | 3.88 (x1.2) | 7.72 (x2.0) | 10.69 | 2.81 | 0.34 | 14.19 | 7 / 12 | 5.98 |
| r246+r247+r249 | 20.31 (x1.5) | 3.34 (x2.6) | 3.84 (x1.8) | 9.47 (x2.4) | 3.53 | 44.78 (x2.5) | 4.50 | 7.32 (x2.1) | 10.44 | 2.75 | 0.50 (x3.3) | 14.03 | 7 / 12 | 6.19 |
| r246+r247+r249+r250+r251+r252 | 22.44 (x1.6) | 3.34 (x2.6) | 3.91 (x1.9) | 11.59 (x3.0) | 3.50 | 43.88 (x2.4) | 3.91 | 7.13 (x2.1) | 10.25 | 2.28 | 0.47 (x3.1) | 14.16 | 7 / 12 | 6.46 |
| r246+r249+r252 | 26.81 (x1.9) | 3.38 (x2.6) | 3.25 (x1.5) | 11.22 (x2.9) | 9.12 (x3.3) | 37.59 (x2.1) | 3.97 | 8.39 (x1.8) | 11.91 | 2.56 | 0.28 | 15.00 | 7 / 12 | 6.48 |
| r246+r247 | 19.34 (x1.4) | 2.69 (x2.1) | 3.06 (x1.5) | 9.75 (x2.5) | 3.78 (x1.4) | 32.75 (x1.8) | 2.44 (x1.9) | 11.18 (x1.4) | 11.78 | 3.00 | 0.22 | 15.38 | 8 / 12 | 4.81 |
| r246+r248 | 22.88 (x1.6) | 1.91 (x1.5) | 2.31 | 9.22 (x2.4) | 8.69 (x3.1) | 32.03 (x1.8) | 3.47 (x1.4) | 11.09 (x1.4) | 11.47 | 3.16 (x1.3) | 0.31 | 15.50 | 8 / 12 | 5.17 |
| r246+r248+r249+r252 | 23.38 (x1.7) | 2.00 (x1.5) | 3.03 (x1.4) | 9.56 (x2.5) | 7.88 (x2.8) | 37.31 (x2.1) | 3.75 (x1.3) | 8.26 (x1.9) | 10.25 | 2.38 | 0.19 | 13.97 | 8 / 12 | 5.18 |
| r246+r247+r248+r251 | 19.66 (x1.4) | 2.06 (x1.6) | 3.53 (x1.7) | 9.47 (x2.4) | 3.69 (x1.3) | 35.16 (x2.0) | 2.81 (x1.7) | 9.88 (x1.5) | 12.09 | 3.00 | 0.44 | 16.88 | 8 / 12 | 5.40 |
| r246+r247+r250 | 21.91 (x1.6) | 2.97 (x2.3) | 3.84 (x1.8) | 10.66 (x2.7) | 3.75 (x1.3) | 35.78 (x2.0) | 4.28 | 10.23 (x1.5) | 10.44 | 2.81 | 0.47 (x3.1) | 14.06 | 8 / 12 | 5.77 |
| r246+r247+r249+r251+r252 | 20.62 (x1.5) | 3.53 (x2.7) | 3.75 (x1.8) | 9.88 (x2.5) | 3.75 | 42.88 (x2.4) | 3.06 (x1.5) | 6.34 (x2.4) | 10.03 | 2.50 | 0.34 (x2.3) | 14.72 | 8 / 12 | 6.35 |
| r246+r247+r248+r249+r250+r251+r252 | 24.25 (x1.7) | 3.50 (x2.7) | 4.09 (x1.9) | 11.84 (x3.0) | 4.38 (x1.6) | 42.50 (x2.4) | 4.41 | 6.80 (x2.2) | 10.44 | 2.75 | 0.38 (x2.5) | 13.97 | 8 / 12 | 6.67 |
| r246+r247+r249+r250+r251 | 22.44 (x1.6) | 3.22 (x2.5) | 4.31 (x2.1) | 10.84 (x2.8) | 3.72 (x1.3) | 44.81 (x2.5) | 5.06 | 6.61 (x2.3) | 10.34 | 2.66 | 0.56 (x3.8) | 14.38 | 8 / 12 | 6.68 |
| r246+r247+r248 | 18.72 (x1.3) | 2.47 (x1.9) | 3.12 (x1.5) | 9.28 (x2.4) | 3.78 (x1.4) | 31.16 (x1.7) | 2.38 (x2.0) | 11.56 (x1.3) | 13.41 | 3.00 (x1.2) | 0.28 | 16.78 | 9 / 12 | 4.89 |
| r246+r247+r249+r250 | 21.34 (x1.5) | 3.22 (x2.5) | 4.50 (x2.1) | 10.25 (x2.6) | 3.50 (x1.2) | 46.09 (x2.6) | 5.50 | 6.82 (x2.2) | 10.44 | 2.53 | 0.31 (x2.1) | 14.03 (x1.1) | 9 / 12 | 5.95 |
| r246+r247+r249+r250+r252 | 22.62 (x1.6) | 3.19 (x2.5) | 3.81 (x1.8) | 10.81 (x2.8) | 4.22 (x1.5) | 43.00 (x2.4) | 4.19 | 7.06 (x2.2) | 10.78 | 2.66 | 0.56 (x3.8) | 13.81 (x1.1) | 9 / 12 | 6.69 |
| r246+r247+r248+r249+r252 | 21.72 (x1.6) | 3.03 (x2.3) | 4.00 (x1.9) | 10.03 (x2.6) | 4.16 (x1.5) | 39.81 (x2.2) | 3.56 (x1.3) | 8.13 (x1.9) | 10.12 (x1.1) | 2.44 | 0.47 (x3.1) | 14.81 | 10 / 12 | 6.22 |

Ce que le tableau dit, sans moyenne :
- **Aucune configuration n'a moins de 5 indicateurs hors cible sur 12.** Trois sont à 5 : plus15, plus15 + R247, plus15 + R247 + R248 ; les 20 autres sont à 6 ou plus.
- **R246 fait entrer toutes les configurations dans les 7 à 10 hors cible** : tirs de 16,9 à 26,8, buts de 1,9 à 3,7 (un facteur 1,5 à 2,8), tirs de 11 à 18 m de 8,1 à 11,8 (réel 3,9). Le défenseur réaliste ne se paie pas par les seuls lots 36 à 40 : voir 5.
- **R249 (le passeur lit l'élan) fait monter les buts et les centres** dans toutes les combinaisons où elle est allumée : centres de 37,3 à 46,1 (réel 17 à 18), buts de 2,0 à 3,7 (de 3,0 à 3,7 dès que R247 est allumée). Écart apparié `r246+r247+r249+r252` moins `r246+r247` (16 graines) : buts +1,00 [+0,32 ; +1,68], centres +8,66 [+5,58 ; +11,73], corners +1,09 [+0,19 ; +2,00] ; tirs −0,59 [−2,65 ; +1,46] (pas distinguable de zéro).
- **R250 (écran devant la lobée) n'améliore rien** : au-dessus de `r246+r247`, tirs +2,6, penaltys 0,22 → 0,47 ; les 6 configurations qui la contiennent sont à 7 à 9 hors cible, jamais mieux que sans elle.
- **R251 (passe risquée rare)** : seule combinaison utile, au-dessus de `r246+r247` (écart apparié : tirs −2,41 [−5,12 ; +0,31], tirs de 11 à 18 m −1,69 [−3,31 ; −0,06] *, centres +2,78 [+0,31 ; +5,26] *, tacles +2,59 *). Au-dessus de R249 elle est quasi inerte (lot 40).
- **R252 sans R249 est inerte, et on l'a vérifié** : `plus15 + R246 + R248 + R252`, graines 1 et 2, empreintes **identiques bit pour bit** à `plus15 + R246 + R248` (`7e6e.f692.4364`, `615e.64b8.c76f` ; fichier `ens-z-r246-r248-r252-2graines.csv`). Donc `{R246, R248, R252}` est la ligne `r246+r248` du tableau.
- **R248 (geste de frappe) est sans effet sur le nombre de tirs** (r247+r248 moins r247 : tirs −0,78 [−2,61 ; +1,05]) ; son seul effet distinguable de zéro au-dessus de R247 : tirs de 25 m et plus −0,78 [−1,51 ; −0,05] *. Elle rapproche les contrés du réel (voir 4).
- **R247 (tir de loin selon la surface encombrée) est le seul lot de 36 à 40 qui fait baisser les tirs sans rien casser** quand R246 est éteinte : r247 moins plus15, tirs −2,09 [−3,58 ; −0,61] *, tirs de 25 m et plus −3,06 [−4,17 ; −1,96] *, le seul autre écart distinguable de zéro est celui des tacles (+1,47 [+0,03 ; +2,90] : 15,06 → 16,53, toujours dans 15-18) ; les buts : +0,19 [−0,45 ; +0,83]. Rappel du lot 37 : R247 ne consomme pas le tirage quand elle interdit un tir, donc les matchs ne sont pas de vraies paires.

## 4. Les cinq configurations qui comptent, avec les indicateurs de journaux

Journaux de 16 matchs chacune (empreintes identiques à celles du CSV : 80 sur 80). `×` = facteur à la borne la plus proche ; « dedans » = l'intervalle touche la cible.

| Indicateur (par équipe et par match) | Cible | plus15 | plus15 + R247 | **plus15 + R247 + R248 (retenue)** | plus15 + R246 + R247 + R251 | plus15 + R246 + R247 + R249 + R252 |
|---|---|---|---|---|---|---|
| Tirs | 11,5 à 14 | 15,25 (dedans, ×1,09 en valeur) | 13,16 | **12,38** | 16,94 (×1,2) | 18,75 (×1,3) |
| Buts | 1,3 | 1,59 | 1,78 (×1,4) | **1,56** | 2,25 (×1,7) | 3,69 (×2,8) |
| Tirs < 11 m | 2,1 | 1,78 | 1,97 | **1,97** | 3,00 (×1,4) | 3,75 (×1,8) |
| Tirs de 11 à 18 m | 3,9 | 5,75 (×1,5) | 6,47 (×1,7) | **5,81 (×1,5)** | 8,06 (×2,1) | 9,09 (×2,3) |
| Tirs de 25 m et plus | 2,8 | 6,19 (×2,2) | 3,12 | **2,34 (×1,2)** | 3,50 | 3,06 |
| Centres | 17 à 18 | 24,78 (×1,4) | 25,47 (×1,4) | **25,28 (×1,4)** | 35,53 (×2,0) | 41,41 (×2,3) |
| Corners | 4,7 à 5,4 | 2,38 (×2,0) | 2,00 (×2,4) | **2,12 (×2,2)** | 3,19 (×1,5) | 3,53 (×1,3) |
| Précision des passes, hors centres (journal) | 84,7 % | 79,4 % | 78,7 % | **78,7 %** | 89,9 % | 91,6 % |
| Passes interceptées (journal) | ≥ 5,1 % (plancher) | 16,1 % | 16,1 % | **16,5 %** | 7,5 % | **4,0 % (sous le plancher)** |
| Fautes | 11 à 13 | 12,38 | 13,34 | **12,75** | 11,91 | 11,03 |
| Jaunes | 1,6 à 2,4 | 2,62 | 2,72 | **2,44** | 2,47 | 2,69 |
| Penaltys | 0,15 | 0,19 | 0,09 | **0,09** | 0,19 | 0,25 |
| Tacles | 15 à 18 | 15,06 | 16,53 | **15,44** | 17,97 | 14,28 |
| Passes réussies arrivant à moins de 25 m | 18,85 | 31,3 (×1,7) | 30,6 (×1,6) | **29,8 (×1,6)** | 44,8 (×2,4) | 42,4 (×2,2) |
| dont de la zone à la zone (réel 4,49) | 4,49 | 8,69 | 8,56 | **7,31** | 16,19 | 13,62 |
| Séries d'au moins 3 passes à moins de 25 m (réel 0,07) | 0,07 | 0,69 | 0,59 | **0,25** | 0,88 | 0,72 |
| Part des passes qui partent du tiers défensif | 30 % | 9,4 % | 8,9 % | **8,8 %** | 8,1 % | 8,3 % |
| Tirs contrés, part des tirs | 23,6 % (lot 38) | 13,9 % | 17,6 % | **22,5 %** | 16,2 % | 17,3 % |
| Buts par tir cadré | environ 32 % (calibrage 12) | 32,9 % | 42,5 % | **42,7 %** | 41,6 % | 56,7 % |

**Trois meilleurs indicateurs de la configuration retenue** (les plus proches de la cible, intervalle compris) : tirs 12,38 ; fautes 12,75 ; tirs de moins de 11 m 1,97 (le penalty 0,09, les tacles 15,4, les jaunes 2,44 sont dedans mais au bord ou sur un petit nombre). **Trois pires** : corners ×2,2 ; passes réussies à moins de 25 m ×1,6 (dont séries de 3 passes ×3,6 : 0,25 pour 0,07) ; tirs de 11 à 18 m ×1,5. Viennent ensuite précision et centres (×1,4 chacun), et la conversion (42,7 % des cadrés pour environ 32 %).

## 5. Ce qui reste, par indicateur, et ce qui demande une règle de Décision

| Défaut restant (retenue) | Cause connue ou non | Voie |
|---|---|---|
| Centres 25,3 pour 17-18 (×1,4) | Mesuré au lot 40 (plus19, 4 graines) : 98,5 % viennent du **centre de l'ailier (R223)**, une passe vers la surface que le geste transforme en centre ; l'ailier la choisit quand la ligne au sol est coupée et que la lobée est estimée entre 0,5 et 0,7. **Non mesuré pour la retenue**, où R249 est éteinte (la cause y est peut-être la même, hypothèse). | **Règle de Décision** (`tech-moteur-ia` + `design-tactique`) : le centre de l'ailier estimé comme un centre, pas comme une passe ; aucune source ne donne la part de centres jouée « par défaut ». |
| Passes réussies à moins de 25 m 29,8 pour 18,85, séries de 3 passes 0,25 pour 0,07, tiers défensif 8,8 % pour 30 % | Mesuré au lot 38 : le surplus de tirs de 11 à 18 m **suit le nombre de passes qui arrivent à moins de 25 m**, pas la Physique du tir. Le tiers défensif joue 9 % des passes pour 30 % réel : le moteur construit trop haut, trop vite, et enchaîne les passes courtes devant le but. | **Règle de Décision** (jeu de construction, séries de passes courtes) ; c'est le défaut qui, une fois corrigé, devrait aussi baisser les tirs de 11 à 18 m (×1,5) sans rien régler. |
| Interceptées 16,5 % (plancher réel 5,1 %), précision 79,0 % (réel 84,7) | Le défenseur touche presque toute passe qui file (lot 36). **R246 corrige cela mais coûte les tirs** (de 12,4 à 16,9-18,8 avec R251 ou R249+R252, buts ×1,7 à ×2,8) : les lots 19 à 35 ont été étalonnés avec un défenseur trop parfait. Le réel est un plancher ; **il n'y a pas de plafond sourcé** (voir « À valider », point 2). | Décision : après la règle de choix des passes ci-dessus, **rejouer R246** ; ne pas l'allumer avant. |
| Corners 2,12 pour 4,7-5,4 (×2,2) | Non établie ici. Les configurations avec R246 en donnent 3,2 à 4,5 : le mécanisme est lié au défenseur qui rate sa touche (lot 36 : 2,4 → 4,1). Source de comparaison pour l'origine des corners : `lot-36-origine-des-corners-wyscout.txt`. | À instruire avec R246 (ci-dessus), pas isolément. Aucun réglage. |
| Conversion 42,7 % des cadrés pour ~32 % | R247 la fait monter (32,9 → 42,5 %, lot 37) : en retirant les tirs de loin, on garde les tirs de près, plus dangereux. Elle n'est pas à corriger par un réglage du gardien (lot 26 : le gardien isolé est bon). | Signal pour la suite ; ne pas la traiter avant les passes. |
| Cas 3 de Raphaël (passe coupée par l'élan du défenseur, « pas réaliste ») | **Laissé tel quel** : R249 est éteinte. R249 le corrige (240 → 18 passes sur 4 graines, lot 39) mais, au prix de +1,0 but et +8,7 centres par équipe et par match (écart apparié ci-dessus). Sa fréquence dans la retenue n'est pas mesurée. | Recoder la passe de l'ailier (ligne ci-dessus) avant R249 ; ne pas l'allumer seule. |
| Cas 1, 2 et 4 de Raphaël | R251 (passe risquée rare) est la règle écrite pour eux ; elle ne change rien de net dans la retenue (non mesurée : R251 sans R249 ne voit pas l'élan, lot 40). La note de passe de tous les joueurs est 50 : « seuls les meilleurs tentent la passe à travers un défenseur » n'est pas codable tant que les notes sont toutes égales. | À valider par Raphaël (point 3). |

## 6. Ce que cette mesure ne dit pas

- **16 graines, une seule valeur de chaque réglage** : les intervalles sont larges (tirs ± 1 à 2, buts ± 0,6 à 0,7) ; une différence de 0,2 but ne dit rien. Les classements 5/12 ex æquo (plus15, R247, R247 + R248) ne sont **pas séparés** sur les buts et sur les centres ; ils le sont sur les tirs de 25 m et plus et les tirs totaux (écarts appariés ci-dessus).
- **Les indicateurs de journaux ne sont donnés que pour 5 configurations** ; les 18 autres n'ont que les colonnes du CSV.
- **Les 11 à 18 m et les passes < 25 m ont des définitions Wyscout** (fiches 09c, lot 38) ; les cibles « 2,1 / 3,9 / 2,8 » sont des chiffres de la consigne.
- **Le tableau est un tri par nombre de colonnes dans la cible, pas un classement de réalisme** : trois lots (R249, R252, R251) corrigent des cas que Raphaël a jugés ; le tableau ne mesure pas ces cas. C'est pourquoi la configuration retenue est une **décision à deux temps** (section 8).
- **Pas de 200 graines**, pas de dérive sur cinquante saisons (hors mission).
- Les journaux des 5 configurations ont été fabriqués par `./simu match`, qui **écrase** `jeu/sorties/matchs/match-N.*` pour N de 1 à 16 (sorties refabricables) ; la graine 42 n'a pas été touchée.

## 7. Comment le vérifier (Raphaël ou un agent)

1. `cat qualite/balayage/2026-12-23/candidate-ensemble.txt` : 40 lots séparés par des virgules (les 38 de plus15, puis `r247-tir-de-loin-surface-encombree`, `r248-geste-de-frappe`).
2. Refaire la mesure de la retenue (8 minutes) : `cd jeu && ./simu balayage --plan lots --lots "$(cat ../qualite/balayage/2026-12-23/candidate-ensemble.txt)" --graines 1-16 --nom ensemble-controle --coeurs 4` ; les 16 empreintes doivent être celles de `ens-b-r247-r248.csv` (colonne `empreinte`, première ligne graine 1 : `e717.89fa.101e`).
3. Le tableau : `python3 -I qualite/balayage/2026-12-23/tableau-ensemble.py --apparie=r247+r248,plus15 qualite/balayage/2026-12-23/*.csv` : doit afficher 23 lignes, la première `r247+r248 | 12.38 | 1.56 | ...| 5 / 12`, et aucune ligne `DIVERGENCE`.
4. Les journaux : `./simu match --graine 1 --lots "$(cat ../qualite/balayage/2026-12-23/candidate-ensemble.txt)"` donne `Empreinte : e717.89fa.101e`, puis, depuis la racine du dépôt, `python3 -I specs/moteur-de-match/calculs/passes_dans_la_zone_lot_38.py moteur jeu/sorties/matchs/match-1.journal.jsonl` (une graine seule : à comparer au fichier `ensemble-passes-dans-la-zone.txt` seulement sur seize).

## 8. À valider par Raphaël

1. **Un choix à deux temps, pas une victoire.** La configuration retenue est la plus proche du réel **en chiffres**, mais elle **garde** le défenseur qui touche presque toutes les passes et le cas 3. La configuration qui corrige le visuel (R246 + R249 + R252) coûte des buts ×2,8 et des centres ×2,3 aujourd'hui. Raphaël tranche : (a) garder la retenue comme référence de travail jusqu'à la règle de Décision sur les passes de la zone, puis rejouer R246 et R249 ; ou (b) allumer R246 + R251 dès maintenant (`plus15 + R246 + R247 + R251`, 7 hors cible, tirs 16,9, buts 2,25) pour voir des défenseurs qui ratent leur touche, en acceptant des centres ×2 et une précision à 89,9 %.
2. **Que veut dire « interceptées ≥ 5,1 % » ?** C'est un plancher Wyscout (`interceptions_wyscout.py`, cité au lot 36 ; la fiche 10 n'a pas été relue pour ce rapport) ; la fiche 03 (Opta) donne 7,4 à 9,6 interceptions par équipe et par match, soit environ 2 % des passes, **en dessous** de ce plancher. Deux sources divergent par un facteur 2,5 ; le moteur est à 16,5 % (retenue), 7,5 % (R246) ou 4,0 % (R246 + R249 + R252). Le doc ne tranche pas.
3. **Passe à travers un défenseur « seulement par les meilleurs »** (cas 1 et 2) : les 22 joueurs ont `passe` = 50 ; la règle demanderait des notes qui diffèrent. À valider : de quelle note, et si Raphaël veut cette règle (déjà signalé au lot 39).
4. **Deux valeurs sans source** restent dans la retenue : `tir_loin.defenseurs_surface_min` = 3 (L37-1) et `tir.geste` = 2 pas (L38-1). R248 ne change rien de significatif au nombre de tirs ; si Raphaël préfère n'embarquer aucune valeur sans source, **plus15 + R247 seule** est à égalité (5/12) : un peu moins bonne sur les buts (1,78, hors cible, contre 1,56) et les contrés (17,6 % contre 22,5 %), un peu meilleure sur les tirs de 25 m et plus (3,12, dedans, contre 2,34). **R248 ajoute donc peu** (une seule différence distinguable de zéro, les tirs de 25 m et plus) ; c'est un choix de goût, pas de mesure.

## 9. Ce qui n'est pas fait

- Aucun réglage changé ni proposé pour viser un chiffre. Si un réglage existant devait changer, c'est après la règle de Décision sur les passes de la zone : le comportement visé est « le moteur ne joue pas 1,6 à 2,4 fois trop de passes réussies à moins de 25 m du but, ni de séries de 3 passes », la source est Wyscout (`lot-38-passes-dans-la-zone.txt`, `lot-38-series-dans-la-zone.txt`) ; **hypothèse** : la cause est le choix de la passe dans la zone (lot 38), non la Physique.
- Pas de recherche du comportement du porteur : hors spécialité (`tech-moteur-ia`, `design-tactique`).
- Les 128 sous-ensembles possibles de R246 à R252 n'ont pas tous été joués ; ont été jouées 23 configurations (13 déjà mesurées, 10 nouvelles) ; R252 sans R249 est inerte (vérifié, 2 graines). **Non jouées** : R249, R250, R251 ou R252 sans R246 (sauf R251 avec R246 et R247), et `plus15 + R247 + R249` : elles retirent les passes coupées sans changer le défenseur ; **hypothèse non mesurée** : R249 y ferait monter centres et buts comme dans les 12 configurations mesurées où elle est allumée.
- Pas de passage des indicateurs de journaux sur les 18 autres configurations (coût : 7 minutes chacune).
