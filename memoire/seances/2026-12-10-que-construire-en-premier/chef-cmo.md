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
