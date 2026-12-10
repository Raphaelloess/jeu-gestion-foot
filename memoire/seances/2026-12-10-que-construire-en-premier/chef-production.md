# Le Directeur de production (`chef-production`)

Board du 2026-12-10. Sujet : Que construire en premier : la boucle de saison en mode texte, ou un prototype du moteur de match ?

Ce fichier ne contient que ce que ce membre a dit, mot pour mot. Le compte rendu complet est dans `memoire/decisions/2026-12-10-que-construire-en-premier.md`.

## Tour 1 : position, sans voir les autres

POSITION : B, en série : plan technique, puis étapes 1 et 2 du moteur, puis choix agents ou repli, puis boucle de saison.

POURQUOI :
1. Dépendance : le calcul rapide (chapitre 7) lit une table calibrée sur le moteur complet. En A, il repose sur une table provisoire, à refaire ensuite.
2. Chemin critique : le choix agents ou repli conditionne le calcul rapide, l'éditeur tactique et tout l'aval. On tranche la bifurcation avant de construire derrière.
3. Goulot : Raphaël valide seul. C ouvre deux files de validation alors qu'aucune mission complète n'a encore tourné.

RISQUE PRINCIPAL : rien de jouable avant la décision, et l'hypothèse « Claude code, Raphaël teste » est éprouvée d'abord sur l'objet le plus difficile. Signal : un tour de correction sans nouvelle ligne validée.

CONDITIONS :
1. Avant tout code : le plan technique, et une fiche « crédible » (Conception et Qualité) avec cibles chiffrées (buts, tirs, passes réussies) et vérités tactiques applicables aux étapes 1 et 2.
2. Ce que Raphaël lance : une commande qui joue 1 000 matchs et affiche la fiche ligne par ligne, réussi ou raté ; un match rejoué à l'identique par sa graine.
3. Critère remplaçant la date : un budget de tours, pas de temps. Trois tours de correction après la première livraison complète (chiffres proposés par moi, absents du doc, à valider par Raphaël). Fiche non passée au troisième : plan de repli.

CE QUI ME FERAIT CHANGER D'AVIS : un plan technique établissant que la boucle de saison ne reçoit du match qu'une table de format identique pour agents et repli. A passerait alors devant, sans reprise.

CONFIANCE : moyenne
