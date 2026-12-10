# Le Head of Common Sense (`chef-bon-sens`)

Board du 2026-12-10. Sujet : Que construire en premier : la boucle de saison en mode texte, ou un prototype du moteur de match ?

Ce fichier ne contient que ce que ce membre a dit, mot pour mot. Le compte rendu complet est dans `memoire/decisions/2026-12-10-que-construire-en-premier.md`.

## Tour 1 : position, sans voir les autres

POSITION : B réduit : prototype du moteur d'abord (étapes 1 et 2), avec afficheur à pastilles et banc de mesure. Boucle de saison ensuite.

POURQUOI :
1. C'est la seule inconnue qui peut faire tomber le projet. Ce prototype teste les deux hypothèses non vérifiées. A n'en teste qu'une.
2. A construit sur du provisoire : selon le chapitre 7, le calcul rapide vient d'une table calibrée sur le moteur complet. Sans moteur, c'est une formule inventée, à refaire.
3. C divise l'attention du seul vérificateur. Le goulot est Raphaël, pas le code.

RISQUE PRINCIPAL : le premier piège du doc. On s'enlise, rien de jouable, et « crédible » reste une impression.

CONDITIONS :
- Raphaël lance deux commandes : un match rejoué en pastilles ; 1 000 matchs avec un tableau vert ou rouge.
- Mesures limitées à ce que les étapes 1 et 2 produisent : réussite des passes, tirs, possession, duels. Pas les buts : le gardien n'arrive qu'à l'étape 7.
- Fourchettes fixées par la Recherche football avant le premier code.
- Critère d'arrêt : la convergence, par cycles « Raphaël constate, Claude corrige ». Deux cycles de suite sans test vert supplémentaire, ou des corrections qui cassent autant qu'elles réparent : plan de repli. Plafond : huit cycles (hypothèse à valider).

CE QUI ME FERAIT CHANGER D'AVIS : Raphaël, avec une fiche de dix points, n'arrive pas à juger dix matchs en pastilles en une séance. Alors le moteur à agents n'est pas vérifiable par lui : A, avec le plan de repli.

CONFIANCE : moyenne
