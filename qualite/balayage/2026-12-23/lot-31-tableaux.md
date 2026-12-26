# Lot 31 : tableaux gardés (2026-12-26)

Fabriqués par : `python3 -I specs/moteur-de-match/calculs/comparer_lot_31.py resume qualite/balayage/2026-12-23/lot-31-passes.csv qualite/balayage/2026-12-23/lot-31.csv` (résumé), puis `python3 -I specs/moteur-de-match/calculs/comparer_lot_30.py passes qualite/balayage/2026-12-23/lot-31-passes.csv` (détail par configuration).

## Résumé

| | plus11 | plus11 + R238 | plus11 (R240 à la place de R237) + R238 | plus11 (R240 à la place de R237) | Réel |
|---|---|---|---|---|---|
| Passes hors centres | 469 | 562 | 561 | 455 | 409 |
| Précision totale | 78.3 % [77.4 ; 79.2] | 79.7 % [78.8 ; 80.5] | 80.2 % [79.3 ; 81.0] | 78.2 % [77.2 ; 79.1] | 84,7 % |
| avant : part, précision | 35.2 %, 66.7 % [64.9 ; 68.5] | 36.4 %, 68.5 % [66.9 ; 70.1] | 36.0 %, 69.2 % [67.6 ; 70.8] | 35.9 %, 67.9 % [66.1 ; 69.7] | 35,7 %, 75,3 % |
| latérale : part, précision | 53.5 %, 84.4 % [83.3 ; 85.5] | 52.1 %, 85.7 % [84.6 ; 86.6] | 53.1 %, 85.8 % [84.8 ; 86.7] | 54.7 %, 83.1 % [81.9 ; 84.2] | 51,5 %, 88,5 % |
| arrière : part, précision | 11.4 %, 85.3 % [82.7 ; 87.5] | 11.4 %, 87.9 % [85.8 ; 89.8] | 10.9 %, 89.0 % [86.9 ; 90.8] | 9.4 %, 88.6 % [86.0 ; 90.8] | 12,8 %, 96,0 % |
| 1 défensif : part des passes ; arrière, latérale, avant | 9.3 % ; 1.0 %, 34.3 %, 64.7 % | 11.7 % ; 1.3 %, 33.6 %, 65.0 % | 12.6 % ; 2.1 %, 34.9 %, 63.0 % | 9.4 % ; 0.7 %, 32.9 %, 66.4 % | 30,0 % ; 8,0 %, 45,4 %, 46,6 % |
| 2 médian : part des passes ; arrière, latérale, avant | 73.9 % ; 11.5 %, 51.9 %, 36.6 % | 75.4 % ; 11.9 %, 51.7 %, 36.4 % | 74.1 % ; 12.6 %, 52.4 %, 35.0 % | 71.5 % ; 11.3 %, 51.7 %, 37.0 % | 50,1 % ; 14,6 %, 50,2 %, 35,2 % |
| 3 offensif : part des passes ; arrière, latérale, avant | 16.8 % ; 16.6 %, 70.9 %, 12.4 % | 13.0 % ; 17.5 %, 71.4 %, 11.1 % | 13.3 % ; 10.0 %, 74.0 %, 16.0 % | 19.0 % ; 6.8 %, 76.6 %, 16.7 % | 19,9 % ; 15,2 %, 64,2 %, 20,5 % |
| Tiers offensif, latérale : passes, précision | 895, 70.7 % [67.7 ; 73.6] | 833, 73.5 % [70.4 ; 76.4] | 885, 73.7 % [70.7 ; 76.5] | 1061, 69.6 % [66.7 ; 72.3] | 82,6 % |
| Tiers offensif, avant : passes, précision | 157, 48.4 % [40.7 ; 56.2] | 129, 46.5 % [38.1 ; 55.1] | 191, 47.1 % [40.2 ; 54.2] | 231, 55.4 % [49.0 ; 61.7] | 74,2 % |
| Interceptées (part des passes) | 16.7 % | 15.4 % | 15.6 % | 16.8 % | au moins 5,1 % |
| Tirs | 12.62 | 13.56 | 15.50 | 14.75 | 11,5 à 14 |
| Cadrés | 3.62 | 4.62 | 4.44 | 4.62 |  |
| Buts | 1.06 | 1.81 | 1.31 | 1.62 | 1,3 |
| Penaltys | 0.12 | 0.38 | 0.44 | 0.75 | 0,15 |
| Corners | 1.12 | 1.44 | 1.81 | 1.44 | ~5 |
| Fautes | 9.00 | 8.31 | 7.31 | 9.75 |  |

## Détail par configuration (precision_des_passes_moteur.py)

## plus11 (8 matchs)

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

## plus11 + R238 (8 matchs)

Par équipe et par match : passes hors centres 562
Précision totale 79.7 % [78.8 ; 80.5] (réel 84,7) ; passes interceptées 15.4 % des passes (réel : au moins 5,1 %, `interceptions_wyscout.py`)

| Direction | Passes | Part | (réel) | Précision | Wilson 95 % | (réel) |
|---|---|---|---|---|---|---|
| avant | 3274 | 36.4 % | 35.7 % | 68.5 % | 66.9 à 70.1 | 75.3 % |
| latérale | 4684 | 52.1 % | 51.5 % | 85.7 % | 84.6 à 86.6 | 88.5 % |
| arrière | 1027 | 11.4 % | 12.8 % | 87.9 % | 85.8 à 89.8 | 96.0 % |

| Tiers, direction | Passes | Précision | Wilson 95 % | (réel) |
|---|---|---|---|---|
| 1 défensif, arrière | 14 | 100.0 % | 78.5 à 100.0 | 96.7 % |
| 1 défensif, latérale | 352 | 95.7 % | 93.1 à 97.4 | 89.4 % |
| 1 défensif, avant | 681 | 72.8 % | 69.4 à 76.0 | 74.3 % |
| 2 médian, arrière | 809 | 88.4 % | 86.0 à 90.4 | 96.8 % |
| 2 médian, latérale | 3499 | 87.6 % | 86.4 à 88.6 | 90.9 % |
| 2 médian, avant | 2464 | 68.5 % | 66.6 à 70.3 | 76.3 % |
| 3 offensif, arrière | 204 | 85.3 % | 79.8 à 89.5 | 93.5 % |
| 3 offensif, latérale | 833 | 73.5 % | 70.4 à 76.4 | 82.6 % |
| 3 offensif, avant | 129 | 46.5 % | 38.1 à 55.1 | 74.2 % |

| Tiers de départ | Part des passes | arrière | latérale | avant | (réel : part, arrière, latérale, avant) |
|---|---|---|---|---|---|
| 1 défensif | 11.7 % | 1.3 % | 33.6 % | 65.0 % | 30,0 % ; 8,0 % ; 45,4 % ; 46,6 % |
| 2 médian | 75.4 % | 11.9 % | 51.7 % | 36.4 % | 50,1 % ; 14,6 % ; 50,2 % ; 35,2 % |
| 3 offensif | 13.0 % | 17.5 % | 71.4 % | 11.1 % | 19,9 % ; 15,2 % ; 64,2 % ; 20,5 % |

| Longueur (au sol) | Passes | Précision | Wilson 95 % | (réel) |
|---|---|---|---|---|
| < 15 m | 3676 | 90.6 % | 89.6 à 91.5 | 86.8 % |
| 15 à 30 m | 4292 | 77.2 % | 76.0 à 78.5 | 90.6 % |
| > 30 m | 481 | 51.4 % | 46.9 à 55.8 | 85.1 % |

Part de passes lobées 6.0 % (réel 11,1).

## plus11 (R240 à la place de R237) + R238 (8 matchs)

Par équipe et par match : passes hors centres 561
Précision totale 80.2 % [79.3 ; 81.0] (réel 84,7) ; passes interceptées 15.6 % des passes (réel : au moins 5,1 %, `interceptions_wyscout.py`)

| Direction | Passes | Part | (réel) | Précision | Wilson 95 % | (réel) |
|---|---|---|---|---|---|---|
| avant | 3232 | 36.0 % | 35.7 % | 69.2 % | 67.6 à 70.8 | 75.3 % |
| latérale | 4761 | 53.1 % | 51.5 % | 85.8 % | 84.8 à 86.7 | 88.5 % |
| arrière | 980 | 10.9 % | 12.8 % | 89.0 % | 86.9 à 90.8 | 96.0 % |

| Tiers, direction | Passes | Précision | Wilson 95 % | (réel) |
|---|---|---|---|---|
| 1 défensif, arrière | 24 | 100.0 % | 86.2 à 100.0 | 96.7 % |
| 1 défensif, latérale | 394 | 95.4 % | 92.9 à 97.1 | 89.4 % |
| 1 défensif, avant | 711 | 73.8 % | 70.5 à 76.9 | 74.3 % |
| 2 médian, arrière | 836 | 90.0 % | 87.7 à 91.8 | 96.8 % |
| 2 médian, latérale | 3482 | 87.8 % | 86.6 à 88.8 | 90.9 % |
| 2 médian, avant | 2330 | 69.6 % | 67.7 à 71.4 | 76.3 % |
| 3 offensif, arrière | 120 | 80.0 % | 72.0 à 86.2 | 93.5 % |
| 3 offensif, latérale | 885 | 73.7 % | 70.7 à 76.5 | 82.6 % |
| 3 offensif, avant | 191 | 47.1 % | 40.2 à 54.2 | 74.2 % |

| Tiers de départ | Part des passes | arrière | latérale | avant | (réel : part, arrière, latérale, avant) |
|---|---|---|---|---|---|
| 1 défensif | 12.6 % | 2.1 % | 34.9 % | 63.0 % | 30,0 % ; 8,0 % ; 45,4 % ; 46,6 % |
| 2 médian | 74.1 % | 12.6 % | 52.4 % | 35.0 % | 50,1 % ; 14,6 % ; 50,2 % ; 35,2 % |
| 3 offensif | 13.3 % | 10.0 % | 74.0 % | 16.0 % | 19,9 % ; 15,2 % ; 64,2 % ; 20,5 % |

| Longueur (au sol) | Passes | Précision | Wilson 95 % | (réel) |
|---|---|---|---|---|
| < 15 m | 3744 | 90.2 % | 89.2 à 91.1 | 86.8 % |
| 15 à 30 m | 4154 | 78.2 % | 76.9 à 79.4 | 90.6 % |
| > 30 m | 533 | 52.7 % | 48.5 à 56.9 | 85.1 % |

Part de passes lobées 6.0 % (réel 11,1).

## plus11 (R240 à la place de R237) (8 matchs)

Par équipe et par match : passes hors centres 455
Précision totale 78.2 % [77.2 ; 79.1] (réel 84,7) ; passes interceptées 16.8 % des passes (réel : au moins 5,1 %, `interceptions_wyscout.py`)

| Direction | Passes | Part | (réel) | Précision | Wilson 95 % | (réel) |
|---|---|---|---|---|---|---|
| avant | 2615 | 35.9 % | 35.7 % | 67.9 % | 66.1 à 69.7 | 75.3 % |
| latérale | 3979 | 54.7 % | 51.5 % | 83.1 % | 81.9 à 84.2 | 88.5 % |
| arrière | 686 | 9.4 % | 12.8 % | 88.6 % | 86.0 à 90.8 | 96.0 % |

| Tiers, direction | Passes | Précision | Wilson 95 % | (réel) |
|---|---|---|---|---|
| 1 défensif, arrière | 5 | 100.0 % | 56.6 à 100.0 | 96.7 % |
| 1 défensif, latérale | 226 | 92.9 % | 88.8 à 95.6 | 89.4 % |
| 1 défensif, avant | 456 | 70.2 % | 65.8 à 74.2 | 74.3 % |
| 2 médian, arrière | 587 | 89.4 % | 86.7 à 91.7 | 96.8 % |
| 2 médian, latérale | 2692 | 87.6 % | 86.3 à 88.8 | 90.9 % |
| 2 médian, avant | 1928 | 68.9 % | 66.8 à 70.9 | 76.3 % |
| 3 offensif, arrière | 94 | 83.0 % | 74.1 à 89.2 | 93.5 % |
| 3 offensif, latérale | 1061 | 69.6 % | 66.7 à 72.3 | 82.6 % |
| 3 offensif, avant | 231 | 55.4 % | 49.0 à 61.7 | 74.2 % |

| Tiers de départ | Part des passes | arrière | latérale | avant | (réel : part, arrière, latérale, avant) |
|---|---|---|---|---|---|
| 1 défensif | 9.4 % | 0.7 % | 32.9 % | 66.4 % | 30,0 % ; 8,0 % ; 45,4 % ; 46,6 % |
| 2 médian | 71.5 % | 11.3 % | 51.7 % | 37.0 % | 50,1 % ; 14,6 % ; 50,2 % ; 35,2 % |
| 3 offensif | 19.0 % | 6.8 % | 76.6 % | 16.7 % | 19,9 % ; 15,2 % ; 64,2 % ; 20,5 % |

| Longueur (au sol) | Passes | Précision | Wilson 95 % | (réel) |
|---|---|---|---|---|
| < 15 m | 3053 | 88.7 % | 87.5 à 89.7 | 86.8 % |
| 15 à 30 m | 3323 | 76.6 % | 75.1 à 78.0 | 90.6 % |
| > 30 m | 376 | 46.0 % | 41.0 à 51.1 | 85.1 % |

Part de passes lobées 7.3 % (réel 11,1).
