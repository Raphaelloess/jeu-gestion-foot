# Consigne de design-technique : relecture de la retouche de l'axe et calcul (2026-12-14)

design-tactique a écrit la retouche unique de l'axe (bloc « Retouche du point d'arrêt (2026-12-14) » avant R97 dans `specs/moteur-de-match/01-etapes-1-2.md` ; R97, R99, R100, R101 retouchées ; S60 et variante `ballon-bas` de S50). Son rapport : `memoire/seances/2026-12-14-retouche-de-l-axe/design-tactique.md`. Le code actuel de l'axe : `jeu/src/Match.Agents.Decision/ProtegerLAxe.cs` (R97 à R101 du 13).

1. Vérifie que la retouche est codable sans ambiguïté avec ce code (ordre des rôles désigné, preneurs, couvreur, fermeurs ; allure ; ligne qui descend ; condition uT < uB retirée) ; corrige les petites ambiguïtés, signale les problèmes de fond sans les trancher.
2. Mets `specs/moteur-de-match/calculs/proteger_axe.py` à jour : S60 et ses variantes, `ballon-bas`, S49 à S51 avec l'allure 1 (positions inchangées, pas de pose nouveaux), cas à chiffrer existants. Tu ne peux pas le lancer : le CEO le lance.

Format du rapport (imposé) : 10 lignes au plus, numérotées : VERDICT, RETOUCHES FAITES, PROBLÈMES DE FOND, CE QUE LA SORTIE DOIT MONTRER, FICHIERS. Écris ton rapport mot pour mot dans `memoire/seances/2026-12-14-retouche-de-l-axe/design-technique.md`, sous un titre `# design-technique : retouche de l'axe (2026-12-14)` puis `## Tour 1`.
