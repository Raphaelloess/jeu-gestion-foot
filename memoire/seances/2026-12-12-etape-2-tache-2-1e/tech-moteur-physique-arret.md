# tech-moteur-physique : 2.1e, étape 2, arrêt sur écart (2026-12-12, lancé sur Opus)

Suite donnée par le CEO : écart confirmé (commande de l'agent : `9 61.97 attend 9`). Option (a) retenue : `cas S22` de course_sol.py corrigé pour faire courir B6 à partir du pas 2 ; spec mise à jour (S22 : point pas 9, u = 61,97, attend, contact pas 9, 0,42 m ; la marge 0,1 s se justifie désormais par B11) ; « RÉSULTAT : aucun écart ».

Rapport rendu (mot pour mot) :

FAIT : je me suis arrêté, comme le demande la consigne. Avec la variante 2.1e codée, le moteur s'écarte de la spec sur S22 : le contact arrive au pas 9 au lieu du pas 8, et le point est en u = 61,97 au lieu de 60,81. Le code est fiable, c'est la valeur de référence qui ne l'est pas : `course_sol.py` ne compte pas le pas de retard qu'a le moteur après une frappe.
Le dépôt est revenu à l'état de départ : graine 42 = `7964.a4e2.508c`, 977 tests sur 977. Mon code est gardé dans un patch qui se réapplique.

(Suite du rapport : voir le message de l'agent ; points clés recopiés ci-dessous.)
- S23 : empreinte inchangée (`5bfd.47d2.6b16`), contact au pas 4, A10 en u = 59,95.
- Match 42 avec la variante : `f325.cc4c.2559` (44 594 pas, 7 940 événements).
- `diagnostic_passes_sol.py`, « prises par le visé » : 453 sur 1 100 (41,2 %) avant, 498 sur 1 124 (44,3 %) après ; classement A/B à adapter.
- Patch : `tech-moteur-physique-variante-inachevee.patch` (cinq fichiers, tests pas écrits, 6 appels de l'ancien `ChoixDeCourse` à reprendre).
- À reprendre en Match.Agents.État : nom `ChoixDeCourseEnLAir` (porte aussi le sol) ; pas d'arrivée du ballon gardé dans la Physique alors que 5.1 le range dans l'état.
- Proposé : vers le point d'arrêt d'un ballon libre sans partenaire visé, course avec freinage (R8).
