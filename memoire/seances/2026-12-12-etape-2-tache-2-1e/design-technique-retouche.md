# design-technique : retouche de la règle 2.1e (2026-12-12, lancé sur Opus)

Suite donnée par le CEO : course_sol.py lancé, « RÉSULTAT : aucun écart » (A9 reste au pas 15) ; valeurs des cas 6 et 7 recopiées dans la spec. Relecture de design-tactique non relancée : la retouche ne change que l'estimation (élan) et le test de contact, pas le comportement tactique déjà relu.

Rapport rendu (points principaux) :

FAIT : la variante 2.1e de R57 est retouchée selon la consigne du CTO, et le programme de calcul est mis à jour avec deux cas nouveaux (n = 0 avec élan, copie qui tourne à 1,01 m). Les quatre écarts signalés sont corrigés : test 8, ligne « Marge » de S22, compte des réglages, et le nombre de pas N d'un vol.
- Défaut 1 : on regarde où est la copie au pas k, quand le ballon arrive en Q_k. Le temps en attente (n_attente) compte la copie avec freinage à `controle.rayon` de Q à chaque pas, de n jusqu'à k.
- Défaut 2 : un point est accepté si la copie sans freinage a, au pas k, le contact de R58 (même segment du ballon, même position de fin de pas), ou si la copie avec freinage y est. Celle-ci ne peut pas tourner autour du point : elle se pose. Cohérent avec R58. Écarté : « distance au segment parcouru par la copie ».
- Le choix a maintenant trois cas : il attend s'il a l'avance avec la marge, sinon il attaque si la copie sans freinage est là au pas k, sinon il attend.
- Le filet rejoue la course choisie, avec pour cible zéro déclenchement.
- La prévision « attaque le plus souvent » est retirée, sans nouvelle proportion.

FICHIERS : specs/moteur-de-match/01-etapes-1-2.md (note en tête ; sous R57 « Retouche du 2026-12-12 » ; tests 8 et 12 à 15 ; compte 192 ; point 40) ; calculs/course_sol.py ; specs/modele-de-donnees.md (4.6 : 192 valeurs, domaine `chasse` à 2 ; 5.1 : « début du segment du ballon avant son point d'accès »).

À VALIDER PAR RAPHAËL : un défenseur qui presse près de la trajectoire ne s'arrête plus à côté du ballon, emporté par son élan ; troisième cas du choix (rare) : un joueur qui ne peut être là qu'en freinant, sans avance, attend ; la minute 0:12 du match 42 n'existe plus.

CE QUI RESTE : durée du lot à `tech-performance` après la retouche ; exemple 3 (ancien ballon) ; alerte SOU-C4a pour `qualite-simulation`.
