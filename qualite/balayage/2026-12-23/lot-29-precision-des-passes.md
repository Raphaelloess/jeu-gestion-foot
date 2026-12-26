# Lot 29 : précision des passes par direction, tiers et longueur (journaux des graines 1 à 8, référence candidate-plus8 et configurations du lot)

Produit par : python3 -I specs/moteur-de-match/calculs/comparer_lot_29.py journaux ref=… r235=… r236=… both=…  (journaux rejoués avec ./simu rejouer, sens d'attaque lu dans le journal).


## ref (8 journaux)

Passes hors centres par équipe et par match : 382 (réel 409) ; précision 72.3 % [71.1 ; 73.4] (réel 84,7) ; part de passes lobées 26.8 % (réel 11,1) ; précision des lobées 62.5 % (réel 55,9)

| Direction | Part des passes | (réel) | Précision | Wilson 95 % | (réel) | Lobées |
|---|---|---|---|---|---|---|
| avant | 53.6 % | 35.7 % | 65.4 % | 63.8 à 67.1 | 75.3 % | 45.2 % |
| latérale | 44.1 % | 51.5 % | 80.1 % | 78.6 à 81.6 | 88.5 % | 5.6 % |
| arrière | 2.3 % | 12.8 % | 80.7 % | 73.4 à 86.4 | 96.0 % | 4.3 % |

| Tiers x direction | Passes | Précision | Wilson 95 % |
|---|---|---|---|
| 1 défensif / avant | 594 | 68.0 % | 64.2 à 71.6 |
| 1 défensif / latérale | 238 | 94.1 % | 90.4 à 96.5 |
| 2 médian / avant | 2389 | 67.3 % | 65.4 à 69.1 |
| 2 médian / latérale | 1507 | 86.5 % | 84.6 à 88.1 |
| 2 médian / arrière | 71 | 85.9 % | 76.0 à 92.2 |
| 3 offensif / avant | 290 | 45.2 % | 39.5 à 50.9 |
| 3 offensif / latérale | 950 | 66.6 % | 63.6 à 69.6 |
| 3 offensif / arrière | 69 | 75.4 % | 64.0 à 84.0 |

| Longueur | Passes | Part lobée | Précision au sol | Précision lobée |
|---|---|---|---|---|
| < 15 m | 1644 | 0.0 % | 84.7 % | 0.0 % |
| 15 à 30 m | 3083 | 25.7 % | 75.9 % | 61.2 % |
| > 30 m | 1381 | 61.0 % | 48.5 % | 63.7 % |

## r235 (8 journaux)

Passes hors centres par équipe et par match : 440 (réel 409) ; précision 77.1 % [76.1 ; 78.1] (réel 84,7) ; part de passes lobées 14.6 % (réel 11,1) ; précision des lobées 57.2 % (réel 55,9)

| Direction | Part des passes | (réel) | Précision | Wilson 95 % | (réel) | Lobées |
|---|---|---|---|---|---|---|
| avant | 42.6 % | 35.7 % | 66.6 % | 64.8 à 68.2 | 75.3 % | 30.9 % |
| latérale | 53.8 % | 51.5 % | 84.7 % | 83.5 à 85.8 | 88.5 % | 2.5 % |
| arrière | 3.6 % | 12.8 % | 89.8 % | 85.4 à 92.9 | 96.0 % | 1.6 % |

| Tiers x direction | Passes | Précision | Wilson 95 % |
|---|---|---|---|
| 1 défensif / avant | 519 | 67.1 % | 62.9 à 71.0 |
| 1 défensif / latérale | 224 | 95.1 % | 91.4 à 97.2 |
| 2 médian / avant | 2236 | 67.8 % | 65.8 à 69.7 |
| 2 médian / latérale | 2468 | 89.0 % | 87.7 à 90.2 |
| 2 médian / arrière | 164 | 91.5 % | 86.2 à 94.8 |
| 3 offensif / avant | 244 | 54.5 % | 48.2 à 60.6 |
| 3 offensif / latérale | 1093 | 72.8 % | 70.1 à 75.4 |
| 3 offensif / arrière | 90 | 86.7 % | 78.1 à 92.2 |

| Longueur | Passes | Part lobée | Précision au sol | Précision lobée |
|---|---|---|---|---|
| < 15 m | 2837 | 0.0 % | 90.1 % | 0.0 % |
| 15 à 30 m | 3202 | 15.5 % | 76.3 % | 54.6 % |
| > 30 m | 999 | 53.2 % | 47.0 % | 59.5 % |

## r236 (8 journaux)

Passes hors centres par équipe et par match : 385 (réel 409) ; précision 71.7 % [70.6 ; 72.8] (réel 84,7) ; part de passes lobées 22.3 % (réel 11,1) ; précision des lobées 57.7 % (réel 55,9)

| Direction | Part des passes | (réel) | Précision | Wilson 95 % | (réel) | Lobées |
|---|---|---|---|---|---|---|
| avant | 50.6 % | 35.7 % | 64.0 % | 62.3 à 65.7 | 75.3 % | 40.4 % |
| latérale | 46.9 % | 51.5 % | 79.2 % | 77.7 à 80.7 | 88.5 % | 3.8 % |
| arrière | 2.5 % | 12.8 % | 86.0 % | 79.7 à 90.6 | 96.0 % | 3.2 % |

| Tiers x direction | Passes | Précision | Wilson 95 % |
|---|---|---|---|
| 1 défensif / avant | 573 | 71.9 % | 68.1 à 75.4 |
| 1 défensif / latérale | 249 | 91.6 % | 87.5 à 94.4 |
| 2 médian / avant | 2246 | 64.5 % | 62.5 à 66.5 |
| 2 médian / latérale | 1638 | 85.2 % | 83.4 à 86.8 |
| 2 médian / arrière | 81 | 90.1 % | 81.7 à 94.9 |
| 3 offensif / avant | 298 | 45.0 % | 39.4 à 50.6 |
| 3 offensif / latérale | 1002 | 66.5 % | 63.5 à 69.3 |
| 3 offensif / arrière | 76 | 81.6 % | 71.4 à 88.7 |

| Longueur | Passes | Part lobée | Précision au sol | Précision lobée |
|---|---|---|---|---|
| < 15 m | 1720 | 0.0 % | 84.7 % | 0.0 % |
| 15 à 30 m | 3039 | 16.0 % | 75.8 % | 51.8 % |
| > 30 m | 1404 | 63.2 % | 45.5 % | 61.0 % |

## both (8 journaux)

Passes hors centres par équipe et par match : 436 (réel 409) ; précision 76.7 % [75.7 ; 77.7] (réel 84,7) ; part de passes lobées 11.8 % (réel 11,1) ; précision des lobées 55.3 % (réel 55,9)

| Direction | Part des passes | (réel) | Précision | Wilson 95 % | (réel) | Lobées |
|---|---|---|---|---|---|---|
| avant | 41.3 % | 35.7 % | 67.2 % | 65.5 à 68.9 | 75.3 % | 26.3 % |
| latérale | 55.1 % | 51.5 % | 83.1 % | 81.9 à 84.3 | 88.5 % | 1.6 % |
| arrière | 3.5 % | 12.8 % | 88.6 % | 84.0 à 92.0 | 96.0 % | 0.8 % |

| Tiers x direction | Passes | Précision | Wilson 95 % |
|---|---|---|---|
| 1 défensif / avant | 549 | 71.6 % | 67.7 à 75.2 |
| 1 défensif / latérale | 297 | 95.6 % | 92.7 à 97.4 |
| 1 défensif / arrière | 3 | 100.0 % | 43.8 à 100.0 |
| 2 médian / avant | 2112 | 67.6 % | 65.5 à 69.5 |
| 2 médian / latérale | 2505 | 87.5 % | 86.1 à 88.7 |
| 2 médian / arrière | 132 | 88.6 % | 82.1 à 93.0 |
| 3 offensif / avant | 221 | 52.9 % | 46.4 à 59.4 |
| 3 offensif / latérale | 1042 | 69.1 % | 66.2 à 71.8 |
| 3 offensif / arrière | 111 | 88.3 % | 81.0 à 93.0 |

| Longueur | Passes | Part lobée | Précision au sol | Précision lobée |
|---|---|---|---|---|
| < 15 m | 2835 | 0.0 % | 88.4 % | 0.0 % |
| 15 à 30 m | 3137 | 9.6 % | 76.1 % | 50.3 % |
| > 30 m | 1000 | 52.1 % | 48.2 % | 58.2 % |

Réel : part lobée 1,2 % (< 15 m), 5,4 % (15 à 30 m), 52,0 % (> 30 m) ; précision au sol et autres 86,8 / 90,6 / 85,1 % ; lobée 37,9 / 54,0 / 57,5 %.

# Diagnostic des passes au sol perdues (référence, graines 1 à 8)

4474 passes au sol lues avec leur trame

| Classe | Passes | Perdues | Pression médiane (reçues / perdues) | Receveur libre médian (reçues / perdues) | Adversaire à moins de 3 m du segment : reçues / perdues |
|---|---|---|---|---|---|
| 1 défensif / avant | 429 | 29 % | 4.8 m / 4.1 m | 7.7 m / 6.0 m | 55 % / 84 % |
| 1 défensif / latérale | 238 | 6 % | 4.5 m / 4.1 m | 7.6 m / 6.5 m | 35 % / 100 % |
| 2 médian / arrière | 70 | 13 % | 4.3 m / 6.8 m | 11.8 m / 10.1 m | 41 % / 89 % |
| 2 médian / avant | 1262 | 32 % | 4.2 m / 3.1 m | 6.3 m / 6.0 m | 62 % / 89 % |
| 2 médian / latérale | 1450 | 12 % | 3.6 m / 3.6 m | 8.6 m / 6.4 m | 57 % / 89 % |
| 3 offensif / arrière | 64 | 20 % | 3.8 m / 2.1 m | 11.5 m / 10.7 m | 75 % / 100 % |
| 3 offensif / avant | 104 | 61 % | 3.3 m / 2.4 m | 4.7 m / 5.1 m | 88 % / 90 % |
| 3 offensif / latérale | 857 | 32 % | 2.7 m / 2.3 m | 5.0 m / 4.0 m | 78 % / 95 % |
| toutes | 4474 | 24 % | 3.8 m / 3.1 m | 7.2 m / 5.8 m | 61 % / 90 % |

Passes au sol perdues touchées par un adversaire : 1052
Motif de l'adversaire qui touche le ballon (au départ de la passe) : {'ombre': 298, 'cadrage': 176, 'couverture': 138, 'placement': 130, 'marquage': 114, 'coupe_ligne': 77, 'anticipation': 68, 'engagement': 21, 'resserrement': 15, 'alignement': 6, 'fermeture_gardien': 5, 'fermeture_axe': 2, 'retour': 1, 'pressing': 1}
Distance médiane de ce joueur au passeur : 13.0 m ; au segment : 1.5 m
Part des perdues dont l'adversaire était à moins de 3 m du passeur au départ : 15 %
Part des perdues dont l'adversaire était à moins de 2 m du segment au départ : 58 %
Issues : {'contree': 107, 'hors_jeu': 19, 'interceptee': 945, 'recue': 3394, 'sans_suite': 2, 'sortie': 7}
