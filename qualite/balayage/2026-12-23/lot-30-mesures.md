# Lot 30 : les mesures gardées (2026-12-26)

Tout se recalcule depuis les fichiers de ce dossier ou depuis les commandes écrites devant chaque tableau. Configuration de référence : `candidate-plus10.txt` (la candidate avec R220 à R236, contenue dans `candidate-plus9.txt`, qui l'avait déjà), graines 1 à 8.

## 1. Le réel : la valeur d'une passe et le coût d'une perte, par zone (Wyscout 2017-18)

`python3 -I specs/moteur-de-match/calculs/cout_d_une_perte_wyscout.py /tmp/wyscout` (données figshare 7770599, cinq championnats ; 18 secondes)

### Fenêtre de 10 s après la passe

| Arrivée (x vu du passeur) | Passes réussies | tir de l'équipe | but de l'équipe | Passes perdues | tir de l'adversaire | but de l'adversaire |
|---|---|---|---|---|---|---|
| 0 à 20 | 75375 | 0.11 % [0.09 ; 0.14] | 0.01 % [0.01 ; 0.02] | 7686 | 11.07 % [10.39 ; 11.79] | 1.24 % [1.01 ; 1.51] |
| 20 à 40 | 344410 | 0.39 % [0.37 ; 0.41] | 0.05 % [0.04 ; 0.05] | 34748 | 6.94 % [6.68 ; 7.21] | 0.53 % [0.46 ; 0.61] |
| 40 à 60 | 354932 | 1.60 % [1.56 ; 1.64] | 0.18 % [0.17 ; 0.20] | 45581 | 1.92 % [1.80 ; 2.05] | 0.21 % [0.17 ; 0.25] |
| 60 à 80 | 381564 | 7.61 % [7.53 ; 7.70] | 0.64 % [0.61 ; 0.66] | 89756 | 0.31 % [0.27 ; 0.34] | 0.04 % [0.03 ; 0.06] |
| 80 à 100 | 109110 | 21.88 % [21.64 ; 22.13] | 2.82 % [2.72 ; 2.92] | 50425 | 0.04 % [0.02 ; 0.06] | 0.01 % [0.00 ; 0.02] |

### Fenêtre de 15 s après la passe

| Arrivée (x vu du passeur) | Passes réussies | tir de l'équipe | but de l'équipe | Passes perdues | tir de l'adversaire | but de l'adversaire |
|---|---|---|---|---|---|---|
| 0 à 20 | 75375 | 0.64 % [0.59 ; 0.70] | 0.07 % [0.06 ; 0.10] | 7686 | 12.01 % [11.30 ; 12.75] | 1.34 % [1.11 ; 1.62] |
| 20 à 40 | 344410 | 1.73 % [1.68 ; 1.77] | 0.19 % [0.18 ; 0.21] | 34748 | 9.09 % [8.79 ; 9.40] | 0.77 % [0.69 ; 0.87] |
| 40 à 60 | 354932 | 3.82 % [3.76 ; 3.88] | 0.43 % [0.41 ; 0.46] | 45581 | 3.72 % [3.55 ; 3.90] | 0.39 % [0.34 ; 0.45] |
| 60 à 80 | 381564 | 10.47 % [10.37 ; 10.56] | 0.91 % [0.88 ; 0.94] | 89756 | 1.31 % [1.23 ; 1.38] | 0.19 % [0.16 ; 0.22] |
| 80 à 100 | 109110 | 24.33 % [24.08 ; 24.59] | 3.03 % [2.93 ; 3.13] | 50425 | 0.30 % [0.26 ; 0.35] | 0.04 % [0.03 ; 0.06] |

## 2. Les passes du réel par tiers et par direction

`python3 -I specs/moteur-de-match/calculs/parts_par_tiers_wyscout.py /tmp/wyscout`

Passes : 1493587

| Tiers de départ | Part des passes | arrière | latérale | avant |
|---|---|---|---|---|
| 1 défensif | 30.0 % | 8.0 % | 45.4 % | 46.6 % |
| 2 médian | 50.1 % | 14.6 % | 50.2 % | 35.2 % |
| 3 offensif | 19.9 % | 15.2 % | 64.2 % | 20.5 % |

## 3. Les passes interceptées du réel

`python3 -I specs/moteur-de-match/calculs/interceptions_wyscout.py /tmp/wyscout`

```
Passes : 1492289 ; imprécises : 226898 (15.2 %) ; interceptées (tag 1401 de l'événement suivant, 3 s) : 76513 (5.1 % des passes, 33.7 % des imprécises)
```

## 4. Le coût d'une perte dans la note du moteur, par zone, contre le réel (R238)

**Correction du 2026-12-26 (lot 31).** Ce tableau montre un rapport gain / coût de 7,59 pour 75,75 dans la dernière zone : le moteur pèse la perte dix fois trop devant le but adverse. Le lot 30 en avait conclu « aucun défaut mesuré » : c'était faux. Voir `jeu/LISEZMOI.md`, « Le lot 31 » (cause : le plancher de la carte de fond, 0,005, entre dans le coût ; R238).

Notes du porteur de la graine 3, configuration plus10 : `cd jeu; L=$(tr -d '\n' < ../qualite/balayage/2026-12-23/candidate-plus10.txt); ./simu match --graine 3 --lots "$L" --notes-du-porteur` puis `python3 -I ../specs/moteur-de-match/calculs/valeur_de_la_perte_par_zone.py sorties/matchs/match-3.decisions.jsonl`

| Zone (vue du passeur) | Options notées | Q moteur | Qadv moteur | Q / Qadv moteur | Q réel (but, 15 s) | Qadv réel | Q / Qadv réel |
|---|---|---|---|---|---|---|---|
| 0 à 20 % (son but) | 2461 | 0.0060 | 0.1565 | 0.04 | 0.0007 | 0.0134 | 0.05 |
| 20 à 40 % | 6797 | 0.0104 | 0.0278 | 0.37 | 0.0019 | 0.0077 | 0.25 |
| 40 à 60 % | 10029 | 0.0187 | 0.0165 | 1.13 | 0.0043 | 0.0039 | 1.10 |
| 60 à 80 % | 7951 | 0.0289 | 0.0094 | 3.09 | 0.0091 | 0.0019 | 4.79 |
| 80 à 100 % (but adverse) | 1536 | 0.0438 | 0.0058 | 7.59 | 0.0303 | 0.0004 | 75.75 |

## 5. Pourquoi si peu de passes de retrait (R237)

Mêmes notes : `python3 -I ../specs/moteur-de-match/calculs/diagnostic_du_retrait.py sorties/matchs/match-3.decisions.jsonl`

4457 décisions du jeu

- une passe de retrait à 25 m ou moins est une option : 2916 décisions (65 %) ; de réussite attendue d'au moins 0,70 : 1827 (41 %) ; d'au moins 0,85 : 327 (7.3 %)
- réussite attendue de la meilleure passe de retrait (quand il y en a une) : quartiles 0.65 ; 0.74 ; 0.82
- le porteur retient une passe de retrait : 26 décisions (0.6 %)
- l'option retenue est un pari (réussite sous 0,70) : 245 décisions (5.5 %) : {'pari : passe': 240, 'pari : conduite_but': 4, 'pari : conduite_aile': 1}
- parmi elles, une passe de retrait d'au moins 0,70 existait : 79 (32 %) : ce que R237 remplace

## 6. Un receveur qui vient au ballon aurait-il évité l'interception ? (R239)

Journaux plus10 des graines 1 à 4 : `python3 -I specs/moteur-de-match/calculs/receveur_et_interception.py match-1.journal.jsonl … match-4.journal.jsonl`

513 passes au sol interceptées, lues avec leur trame

- fraction de la passe où le ballon est touché : médiane 0.62 ; moins de 0,3 : 17 % ; de 0,3 à 0,7 : 57 % ; plus de 0,7 : 26 %
- temps du ballon jusqu'au point touché : médiane 0.80 s
- distance du receveur à ce point : médiane 8.2 m ; de l'adversaire : 3.7 m
- à portée du receveur (il y serait en courant à 8 m/s ou moins, ballon compris) : 42.5 % [38.3 ; 46.8] (218 sur 513)

| Motif de l'adversaire | Passes | Fraction médiane | Distance du receveur au point (m) | À portée du receveur |
|---|---|---|---|---|
| ombre | 141 | 0.68 | 6.0 | 78 % |
| couverture | 78 | 0.48 | 8.7 | 26 % |
| placement | 69 | 0.70 | 10.9 | 32 % |
| cadrage | 66 | 0.43 | 11.9 | 24 % |
| marquage | 55 | 0.68 | 4.0 | 64 % |
| anticipation | 44 | 0.58 | 10.9 | 23 % |
| coupe_ligne | 41 | 0.30 | 13.1 | 7 % |
| resserrement | 8 | 0.68 | 12.4 | 25 % |
| engagement | 6 | 0.19 | 8.6 | 0 % |
| alignement | 3 | 0.61 | 13.6 | 0 % |
| fermeture_axe | 1 | 0.41 | 4.8 | 0 % |
| pressing | 1 | 0.21 | 7.6 | 0 % |

## 7. Les passes du moteur, plus10 puis plus10 + R237 (graines 1 à 8)

`python3 -I specs/moteur-de-match/calculs/comparer_lot_30.py passes qualite/balayage/2026-12-23/lot-30-passes.csv`

## plus10 (8 matchs)

Par équipe et par match : passes hors centres 431
Précision totale 75.9 % [74.9 ; 76.9] (réel 84,7) ; passes interceptées 17.7 % des passes (réel : au moins 5,1 %, `interceptions_wyscout.py`)

| Direction | Passes | Part | (réel) | Précision | Wilson 95 % | (réel) |
|---|---|---|---|---|---|---|
| avant | 2919 | 42.4 % | 35.7 % | 65.2 % | 63.5 à 66.9 | 75.3 % |
| latérale | 3751 | 54.4 % | 51.5 % | 83.4 % | 82.1 à 84.5 | 88.5 % |
| arrière | 222 | 3.2 % | 12.8 % | 90.1 % | 85.5 à 93.4 | 96.0 % |

| Tiers, direction | Passes | Précision | Wilson 95 % | (réel) |
|---|---|---|---|---|
| 1 défensif, arrière | 1 | 100.0 % | 20.7 à 100.0 | 96.7 % |
| 1 défensif, latérale | 267 | 93.6 % | 90.0 à 96.0 | 89.4 % |
| 1 défensif, avant | 549 | 71.4 % | 67.5 à 75.0 | 74.3 % |
| 2 médian, arrière | 128 | 93.0 % | 87.2 à 96.3 | 96.8 % |
| 2 médian, latérale | 2307 | 87.3 % | 85.9 à 88.6 | 90.9 % |
| 2 médian, avant | 2140 | 65.3 % | 63.3 à 67.3 | 76.3 % |
| 3 offensif, arrière | 93 | 86.0 % | 77.5 à 91.6 | 93.5 % |
| 3 offensif, latérale | 1177 | 73.3 % | 70.7 à 75.8 | 82.6 % |
| 3 offensif, avant | 230 | 49.6 % | 43.2 à 56.0 | 74.2 % |

| Tiers de départ | Part des passes | arrière | latérale | avant | (réel : part, arrière, latérale, avant) |
|---|---|---|---|---|---|
| 1 défensif | 11.9 % | 0.1 % | 32.7 % | 67.2 % | 30,0 % ; 8,0 % ; 45,4 % ; 46,6 % |
| 2 médian | 66.4 % | 2.8 % | 50.4 % | 46.8 % | 50,1 % ; 14,6 % ; 50,2 % ; 35,2 % |
| 3 offensif | 21.8 % | 6.2 % | 78.5 % | 15.3 % | 19,9 % ; 15,2 % ; 64,2 % ; 20,5 % |

| Longueur (au sol) | Passes | Précision | Wilson 95 % | (réel) |
|---|---|---|---|---|
| < 15 m | 2752 | 88.7 % | 87.5 à 89.8 | 86.8 % |
| 15 à 30 m | 2775 | 74.5 % | 72.8 à 76.1 | 90.6 % |
| > 30 m | 490 | 49.2 % | 44.8 à 53.6 | 85.1 % |

Part de passes lobées 12.7 % (réel 11,1).

## plus10+R237 (8 matchs)

Par équipe et par match : passes hors centres 469
Précision totale 78.3 % [77.4 ; 79.2] (réel 84,7) ; passes interceptées 16.7 % des passes (réel : au moins 5,1 %, `interceptions_wyscout.py`)

| Direction | Passes | Part | (réel) | Précision | Wilson 95 % | (réel) |
|---|---|---|---|---|---|---|
| avant | 2641 | 35.2 % | 35.7 % | 66.7 % | 64.9 à 68.5 | 75.3 % |
| latérale | 4015 | 53.5 % | 51.5 % | 84.4 % | 83.3 à 85.5 | 88.5 % |
| arrière | 855 | 11.4 % | 12.8 % | 85.3 % | 82.7 à 87.5 | 96.0 % |

| Tiers, direction | Passes | Précision | Wilson 95 % | (réel) |
|---|---|---|---|---|
| 1 défensif, arrière | 7 | 100.0 % | 64.6 à 100.0 | 96.7 % |
| 1 défensif, latérale | 240 | 94.2 % | 90.4 à 96.5 | 89.4 % |
| 1 défensif, avant | 452 | 69.0 % | 64.6 à 73.1 | 74.3 % |
| 2 médian, arrière | 638 | 87.3 % | 84.5 à 89.7 | 96.8 % |
| 2 médian, latérale | 2880 | 87.9 % | 86.6 à 89.0 | 90.9 % |
| 2 médian, avant | 2032 | 67.6 % | 65.6 à 69.6 | 76.3 % |
| 3 offensif, arrière | 210 | 78.6 % | 72.5 à 83.6 | 93.5 % |
| 3 offensif, latérale | 895 | 70.7 % | 67.7 à 73.6 | 82.6 % |
| 3 offensif, avant | 157 | 48.4 % | 40.7 à 56.2 | 74.2 % |

| Tiers de départ | Part des passes | arrière | latérale | avant | (réel : part, arrière, latérale, avant) |
|---|---|---|---|---|---|
| 1 défensif | 9.3 % | 1.0 % | 34.3 % | 64.7 % | 30,0 % ; 8,0 % ; 45,4 % ; 46,6 % |
| 2 médian | 73.9 % | 11.5 % | 51.9 % | 36.6 % | 50,1 % ; 14,6 % ; 50,2 % ; 35,2 % |
| 3 offensif | 16.8 % | 16.6 % | 70.9 % | 12.4 % | 19,9 % ; 15,2 % ; 64,2 % ; 20,5 % |

| Longueur (au sol) | Passes | Précision | Wilson 95 % | (réel) |
|---|---|---|---|---|
| < 15 m | 3149 | 89.5 % | 88.3 à 90.5 | 86.8 % |
| 15 à 30 m | 3506 | 75.8 % | 74.4 à 77.2 | 90.6 % |
| > 30 m | 343 | 44.6 % | 39.4 à 49.9 | 85.1 % |

Part de passes lobées 6.8 % (réel 11,1).

## 8. Les comptes par équipe et par match (balayage lot-30, graines 1 à 8)

`./simu balayage --plan lot-30 --graines 1-8 --nom lot-30` (7 minutes sur quatre cœurs) puis `python3 -I specs/moteur-de-match/calculs/comparer_lot_30.py csv qualite/balayage/2026-12-23/lot-30.csv`

| Configuration | Matchs | Tirs | Cadrés | Buts | Penaltys | Corners | Fautes | Passes (centres compris) | Reçues |
|---|---|---|---|---|---|---|---|---|---|
| plus10 + R237 | 8 | 12.6 | 3.62 | 1.06 | 0.12 | 1.12 | 9.00 | 495 | 78.6 % [77.7 ; 79.5] |
| plus10 | 8 | 21.4 | 7.12 | 1.81 | 0.31 | 2.62 | 10.31 | 463 | 76.6 % [75.7 ; 77.6] |

Réel (fiches 09 et 10) : tirs 11,5 à 14 ; buts 1,3 ; penaltys 0,15 ; corners ~5 ; passes 429 (centres compris), 83 % reçues.

## 9. Les boucles de passes (retour au passeur en moins de 2 s)

`python3 -I specs/moteur-de-match/calculs/boucles_de_passes.py match-*.journal.jsonl` sur les journaux des graines 1 à 8 de chaque configuration (les journaux ne sont pas gardés : `./simu match --graine N --lots <liste>`)

- plus10 : 8 journaux : 5231 passes du jeu reçues, dont 942 suivies d'un retour au passeur en moins de 2 s : 18.0 % [17.0 ; 19.1]
- plus10 + R237 : 8 journaux : 5881 passes du jeu reçues, dont 989 suivies d'un retour au passeur en moins de 2 s : 16.8 % [15.9 ; 17.8]

## 10. Le poids de la perte : `decision.poids_risque` à 2 au lieu de 1 (R238, expérience sans code)

`./simu balayage --plan calibrage --lots "$L" --valeurs "decision.poids_risque=2" --graines 1-8 --nom l30-poids-risque` (8 minutes) : fichier `lot-30-poids-risque.csv` ; `python3 -I specs/moteur-de-match/calculs/comparer_lot_30.py csv qualite/balayage/2026-12-23/lot-30-poids-risque.csv`. Le fichier porte plus10 puis plus10 avec le poids de la perte à 2.

| Configuration | Matchs | Tirs | Buts | Corners | Passes (centres compris) | Reçues |
|---|---|---|---|---|---|---|
| plus10 | 8 | 21.4 | 1.81 | 2.62 | 463 | 76.6 % [75.7 ; 77.6] |
| plus10, poids de la perte 2 | 8 | 17.1 | 1.81 | 1.44 | 294 | 68.6 % [67.3 ; 69.9] |
