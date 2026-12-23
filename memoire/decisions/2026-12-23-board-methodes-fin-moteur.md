# Board complet : toutes les méthodes pour finir le moteur (2026-12-23)

Formation : board complet (12 chefs), tour 1 seul : 11 votants sur 11 convergent, l'Avocat du diable ne vote pas. Fiche et positions : `memoire/seances/2026-12-23-board-methodes-moteur/`.

**Recommandation : C resserrée précédée d'une « carte des causes ».**
1. Corriger les unités du lot 14 et assembler les lots acquis (mesure d'ensemble, 20 graines, mêmes graines ensuite).
2. Coder l'outil « choisir les cas » (spec faite) et l'outil de balayage : matrice des interrupteurs (lots seuls, tous sauf un, paires) + réglages « sans source » × 2 valeurs. Environ 2 h de calcul, aucun chiffre visé. Bissection des 16 lots pour trouver l'origine du yo-yo (R164).
3. Reclasser les 6 lots selon la carte ; coder en parallèle seulement ceux que la carte dit indépendants ; contrôle allégé pour les petits lots.
4. Remesurer l'ensemble tous les 2 lots ; Raphaël regarde des matchs par paliers (5 matchs, résumé texte).
5. Fiche d'arrêt (12 sur 14 dont 12, 13, 14 obligatoires ; la fiche peut passer à 6 lignes obligatoires si Raphaël l'accepte : 3, 8, 11 en plus) ; allumage par Raphaël ; puis gel.
Secours : issue du tir par probabilités sourcées (6 étroite) si deux lots de suite n'améliorent pas la fiche ; calage automatique (5) seulement sur amendement écrit de la règle du 12/12 et sur les 5 à 8 réglages influents.
Écartés : statu quo, réglages globaux, moteur par zones, apprentissage automatique, moteur open source, données payantes (sauf jeu ouvert Wyscout 2019 après contrôle de licence).
Gain de temps : estimation, non mesurée : 6 tours de lots ramenés à 3 ou 4 si la carte fusionne ou parallélise ; chaque couplage détecté avant codage évite une reprise.
Statut : ADOPTÉE par Raphaël le 2026-12-23 (carte « Oui, carte + 6 obligatoires »). Fiche d'arrêt : lignes obligatoires 3, 8, 11, 12, 13, 14.
