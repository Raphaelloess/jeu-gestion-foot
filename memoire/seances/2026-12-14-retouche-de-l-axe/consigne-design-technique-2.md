# Consigne de design-technique, tour 2 : calcul après la correction de R100 (2026-12-14)

design-tactique a corrigé R100 (« Décision du tour 2 de la retouche » dans `specs/moteur-de-match/01-etapes-1-2.md` ; rapport, section « Tour 2 » de `memoire/seances/2026-12-14-retouche-de-l-axe/design-tactique.md`) : F redevient le point de la ligne de tir le plus proche, avec un plancher de `defense.distance_cadrage` (2 m) au lieu de dK.
Retouche ciblée : mets `specs/moteur-de-match/calculs/proteger_axe.py` à jour, de façon que la sortie contrôle (CONFORME / ÉCART) ses nombres de la ligne 5 (ligne proche du ballon de 6 à 1 m, « même côté », `ballon-bas` A5 (5,00 ; 5,61)), et que le reste ne bouge pas. Vérifie en lisant que le texte est codable. Tu ne peux pas lancer le programme : le CEO le lance.

Format du rapport (imposé) : 6 lignes au plus, numérotées : VERDICT, RETOUCHES, PROBLÈMES, CE QUE LA SORTIE DOIT MONTRER, FICHIERS. Ajoute ton rapport mot pour mot en section « Tour 2 » de `memoire/seances/2026-12-14-retouche-de-l-axe/design-technique.md`.
