# Consigne de design-technique : relecture de R102 à R105 et calcul de contrôle (2026-12-13)

design-tactique a spécifié dans `specs/moteur-de-match/01-etapes-1-2.md` : R102 (retarder avant de tacler) et R103 (le défenseur battu revient côté but), situations S53 et S54 (rapport : section « Tour 2 » de `memoire/seances/2026-12-13-principes-suivants/design-tactique.md`) ; R104 et R105 (anticiper une passe), situations S55 et S56 (rapport : `memoire/seances/2026-12-13-anticiper-la-passe/design-tactique.md`). Un autre agent (`design-tactique`) écrit en même temps la compensation sans duel et le jeu de tête dans le même fichier : ne touche qu'aux blocs R102 à R105, à leurs situations, valeurs et points.

Ce que tu fais (skill `revue-technique-de-spec`) :
1. Vérifie que R102 à R105 sont codables sans ambiguïté avec le moteur actuel (`jeu/src/`) : état et photo nécessaires, ordre avec R57, R75 à R80, R84, R97 à R101, flux de tirage, coût de calcul de la lecture de R104.
2. Écris un programme de calcul `specs/moteur-de-match/calculs/retarder_anticiper.py` (Python standard) qui recalcule S53 à S56, en CONFORME / ÉCART sur les nombres écrits, et qui compte les graines de S55 et S56 (approchées à la main par design-tactique). Tu ne peux pas le lancer : le CEO le lance.
3. Corrige directement les petites ambiguïtés ; signale les problèmes de fond sans les trancher.

Format du rapport (imposé) : 12 lignes au plus, numérotées : VERDICT, RETOUCHES FAITES, PROBLÈMES DE FOND, CE QUE LA SORTIE DOIT MONTRER, FICHIERS. Écris ton rapport mot pour mot dans `memoire/seances/2026-12-13-principes-suivants/design-technique.md`, sous un titre `# design-technique : principes suivants (2026-12-13)` puis `## Tour 1`.
