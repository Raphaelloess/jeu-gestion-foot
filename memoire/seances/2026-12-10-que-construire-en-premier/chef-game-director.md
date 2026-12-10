# Le Game Director (`chef-game-director`)

Board du 2026-12-10. Sujet : Que construire en premier : la boucle de saison en mode texte, ou un prototype du moteur de match ?

Ce fichier ne contient que ce que ce membre a dit, mot pour mot. Le compte rendu complet est dans `memoire/decisions/2026-12-10-que-construire-en-premier.md`.

## Tour 1 : position, sans voir les autres

POSITION : B. Prototype du moteur d'abord (étapes 1 et 2), avec un visionneur 2D minimal ; boucle de saison ensuite.

POURQUOI :
1. La boucle, c'est préparer, regarder le match, comprendre. Sans moteur, la saison en texte est un tableur : le calcul rapide se calibre sur le moteur complet (chapitre 7), donc aucun choix tactique n'y a d'effet lisible.
2. La fantaisie promise aux passionnés : « mon réglage se voit sur le terrain ». C'est le seul test qui dit si le jeu est bon ; il départage aussi agents et plan de repli.
3. C partage l'attention de Raphaël, seul testeur, entre deux chantiers jugés à moitié.

RISQUE PRINCIPAL : le moteur sans fin. On polit des pastilles, rien ne se joue, et le « encore un match » reste longtemps non testé.

CONDITIONS : Raphaël lance un match entre deux équipes écrites à la main, le regarde, le rejoue à l'identique. Critère d'arrêt (seuils que je propose, à valider) : sur 10 matchs vus à l'aveugle, il reconnaît le plan de chaque équipe (bloc haut ou bas, jeu court ou long) au moins 8 fois ; les vérités tactiques applicables aux étapes 1 et 2 passent sur 1 000 matchs ; buts et tirs plausibles. Trois cycles de correction sans progrès sur ces mesures : plan de repli.

CE QUI ME FERAIT CHANGER D'AVIS : le CTO établit qu'un visionneur 2D n'est pas livrable à cette étape. Un moteur que Raphaël ne peut pas regarder ne se juge pas : je passerais à A.

CONFIANCE : moyenne

## Tour 2 : le débat, après lecture des autres

DÉSACCORDS :
- Avocat du diable : A « isole la méthode » sur un tableur aux résultats inventés ; y réussir n'apprend rien sur le jeu. Et hauteur du bloc, compacité, jeu court ou long relèvent du placement et des passes (ma lecture du chapitre 7) : testables dès l'étape 1.
- Opérations : un match rejoué « en texte » ne se juge pas. Pastilles obligatoires.
- Production : fiche purement chiffrée, plafond de trois tours. Un moteur juste en chiffres peut être mort à l'œil ; un plafond fixe condamne un moteur qui progresse.

CE QUE JE CONCÈDE :
- Bon Sens, Recherche : pas de buts dans les cibles, le gardien arrive à l'étape 7. Mon critère était faux.
- Avocat du diable : gardien provisoire, tests écrits avant le code ; réussir B ne garantit pas les étapes 4 et 5.
- CMO : ses paires à graine identique, un seul réglage changé, testent mieux que mes dix matchs.

POSITION FINALE : B maintenue ; critère modifié par Bon Sens, CMO et l'Avocat du diable.

VOTE : B, avec pastilles et gardien provisoire. Raphaël lance : un match rejoué par graine ; 1 000 matchs, tableau vert ou rouge (passes, tirs, possession, duels ; fourchettes Recherche fixées avant le code) ; dix paires à l'aveugle, réglage nommé 8 fois sur 10. Arrêt : trois cycles consécutifs sans test supplémentaire réussi, plan de repli ; règle reconduite aux étapes suivantes. Seuils proposés, à valider par Raphaël.
