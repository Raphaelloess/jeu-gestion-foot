# Consigne de design-technique, tour 2 : relecture de R106 à R113 et calculs (2026-12-13)

Toute la liste des principes est maintenant spécifiée dans `specs/moteur-de-match/01-etapes-1-2.md`. À relire et à contrôler par le calcul (skill `revue-technique-de-spec`) :
- R106, R107 (compensation sans duel, S57) et R108 à R112 (jeu de tête, S58, et S35 qui change) : rapport « Tour 3 » de `memoire/seances/2026-12-13-principes-suivants/design-tactique.md`, ligne 10 pour ce qu'il attend de la Technique (point de tête dans R57, ballon lobé partant d'une hauteur non nulle, événement `tete`).
- Tour 4 du même fichier : nombres de S55 et S56 repris du programme, points (a) à (d) tranchés, S53 changée (le presseur qui retarde vise le point de cadrage), R113 (tir de loin, S59).
À faire :
1. Vérifie que R106 à R113 sont codables avec le moteur actuel (`jeu/src/`) ; corrige les petites ambiguïtés, signale les problèmes de fond sans les trancher. Ajoute à `specs/modele-de-donnees.md` ce que les tours 3 et 4 demandent (événement `tete`, issue `interrompue`, champ `repli`, marques).
2. Mets à jour `specs/moteur-de-match/calculs/retarder_anticiper.py` (S53 changée, S56 nouveaux attendus, test de sens 4 à retard égal) et écris `specs/moteur-de-match/calculs/compensation_tete_tir.py` pour S57, S58, S35 relue et S59. Tu ne peux pas les lancer : le CEO les lance.

Format du rapport (imposé) : 12 lignes au plus, numérotées : VERDICT, RETOUCHES FAITES, PROBLÈMES DE FOND, CE QUE LES SORTIES DOIVENT MONTRER, FICHIERS. Ajoute ton rapport mot pour mot en section « Tour 2 » de `memoire/seances/2026-12-13-principes-suivants/design-technique.md`.
