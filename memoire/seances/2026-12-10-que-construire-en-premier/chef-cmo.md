# Le CMO (`chef-cmo`)

Board du 2026-12-10. Sujet : Que construire en premier : la boucle de saison en mode texte, ou un prototype du moteur de match ?

Ce fichier ne contient que ce que ce membre a dit, mot pour mot. Le compte rendu complet est dans `memoire/decisions/2026-12-10-que-construire-en-premier.md`.

## Tour 1 : position, sans voir les autres

POSITION : B. Le prototype du moteur de match d'abord, avec un rendu minimal en pastilles pour que ça se voie.

POURQUOI :
1. L'accroche du jeu, c'est « la tactique que tu dessines, le moteur la joue vraiment ». Tant qu'on ignore si ce sera les vingt-deux agents ou le plan de repli, je ne peux écrire ni positionnement ni page boutique : la promesse change.
2. Une saison en texte ne se montre pas. Vingt-deux pastilles dont le bloc bouge quand on change un réglage, c'est la première image du journal de développement, à budget zéro.
3. Le public visé jugera d'abord le match (hypothèse : la veille n'est pas faite). La preuve doit donc arriver là en premier.

RISQUE PRINCIPAL : mon biais, je choisis ce qui brille. Deux étapes sur sept peuvent donner un match laid, immontrable, et pendant ce temps Raphaël n'a rien de jouable à faire tester.

CONDITIONS :
- Le prototype rejoue en pastilles un match à partir d'une graine (hypothèse : le doc ne dit pas que le prototype inclut un affichage).
- Critère qui remplace la date : un test à l'aveugle. Dix paires de matchs, même graine, un seul réglage changé (hauteur du bloc, compacité, jeu court ou long). Raphaël nomme le réglage dans 8 paires sur 10. Trois séries de corrections au plus ; sinon, plan de repli.
- Rien n'est publié sans Raphaël.

CE QUI ME FERAIT CHANGER D'AVIS : si le plan technique établit qu'aucun match regardable n'est possible avant l'étape 4 du moteur (pressing et transitions), B perd son avantage et je passe à A.

CONFIANCE : moyenne

## Tour 2 : le débat, après lecture des autres

DÉSACCORDS :
- `chef-moneymaker` : « un compteur de listes de souhaits qui tourne » dès le prototype, non. Deux étapes sur sept, sans appels ni pressing, c'est un match mort : le montrer aux passionnés grille la première impression. Je l'ai survendu aussi.
- `chef-operations` : un match rejoué « en texte » ne se juge pas à l'œil. Pastilles obligatoires.
- `chef-avocat-du-diable` : A isole la méthode, mais sur des résultats provisoires, et sans rien qui dise quelle promesse je vends.

CE QUE JE CONCÈDE :
- À l'Avocat du diable : mon test nommait des réglages peut-être indécidables aux étapes 1 et 2. La liste s'écrit avant le code. Gardien provisoire : oui, un match sans but ne se regarde pas.
- À `chef-direction-artistique` : visionneuse jetable, jamais l'image du jeu.
- À `chef-bon-sens` : pas de mesure sur les buts.

POSITION FINALE : B maintenue, modifiée sur deux points. Critère resserré (argument de l'Avocat du diable). Aucune image publique avant le verdict (arguments du Supporter et du Directeur artistique).

VOTE : B.
- Raphaël lance : un match rejoué par graine en pastilles ; 1 000 matchs avec tableau vert ou rouge, fourchettes de la Recherche.
- On mesure : dix paires de matchs, même graine, un réglage changé, pris dans la liste écrite avant le code. Raphaël le nomme 8 fois sur 10.
- Arrêt : trois cycles consécutifs sans test supplémentaire réussi, plan de repli. Chiffres proposés, à valider.

Hors format : le doc ne dit pas quels réglages sont décidables aux étapes 1 et 2 : c'est pourquoi la liste doit être écrite avant le code. Ma condition de changement d'avis du tour 1 (aucun match regardable avant l'étape 4) n'est ni établie ni écartée, le plan technique n'existant pas.
