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

## Tour 2 : le débat, après lecture des autres

DÉSACCORDS :
- CTO, Production, Moneymaker, Vision, Game Director, Supporter : vous mesurez buts ou scores. Le gardien arrive à l'étape 7. Faux d'avance.
- Game Director, Vision, Avocat du diable : « vérités applicables », « une au plus », « huit sur trente ». La liste des trente n'existe pas ; le doc en cite trois.
- Moneymaker, CMO : 25 €, 200 ventes, match montrable. Inventé. Deux étapes sur sept ne se montrent pas.
- Production : trois tours au total, sans base.

CE QUE JE CONCÈDE :
- Avocat du diable : B mêle deux hypothèses, et réussir les étapes 1 et 2 ne garantit pas le pressing.
- CMO : son test par paires, le seul test à l'œil décidable.
- Recherche : sous cinq indicateurs mesurables, le prototype est injugeable.
- Mon plafond de huit cycles : sans base.

POSITION FINALE : B maintenu, modifié par l'Avocat du diable : le socle se valide seul d'abord, ce qui isole la méthode ; le critère d'arrêt reste armé à chaque étape, jusqu'à la septième.

VOTE : B.
- Avant tout code : fiche de tests chiffrés décidables aux étapes 1 et 2, sans buts. Moins de cinq tests : A.
- Raphaël lance : le socle seul ; un match en pastilles ; 1 000 matchs, tableau vert ou rouge ; dix paires à l'aveugle, réglage nommé 8 fois.
- Arrêt : trois cycles consécutifs sans battre le record de tests verts, repli. Trois et non deux : le repli est quasi irréversible.

Hors format : vérifié dans le chapitre 7 : le gardien est à l'étape 7 de l'ordre de construction ; la section Validation annonce « une trentaine » de vérités tactiques mais n'en écrit que trois. Aucun autre chapitre du doc ne les liste. Tous les seuils de mon vote (cinq tests, 8 paires sur 10, trois cycles) sont des propositions, pas des faits du doc : à valider par Raphaël.
