# Le Moneymaker (`chef-moneymaker`)

Board du 2026-12-10. Sujet : Que construire en premier : la boucle de saison en mode texte, ou un prototype du moteur de match ?

Ce fichier ne contient que ce que ce membre a dit, mot pour mot. Le compte rendu complet est dans `memoire/decisions/2026-12-10-que-construire-en-premier.md`.

## Tour 1 : position, sans voir les autres

POSITION : B. Le prototype du moteur de match d'abord (étapes 1 et 2), la boucle de saison ensuite.

POURQUOI :
1. C'est le match qui fait sortir la carte. La promesse vendue est « une tactique que le moteur exécute vraiment ». Une saison en texte ne donne ni capture ni vidéo, donc aucune liste de souhaits. Un match montrable tôt, c'est un compteur qui tourne pendant tout le développement.
2. Hypothèses à moi, rien n'est décidé : 25 € affichés, 15 € nets par vente. 250 € par mois, c'est 200 ventes à rattraper par année de travail. Autant savoir tout de suite quel moteur on vend, avant d'empiler le reste dessus.
3. Le calcul rapide se calibre sur le moteur complet (chapitre 7). Construit avant, il repose sur une table provisoire, invérifiable.

RISQUE PRINCIPAL : le piège numéro un du doc, le moteur sans fin, sans rien de jouable à côté.

CONDITIONS :
- À lancer par Raphaël : une commande qui joue 1 000 matchs et affiche un tableau (buts, tirs, passes), plus un match à regarder, même en schéma brut.
- Critère à la place de la date : cinq cycles de correction au plus par étape. Crédible = mesures dans les repères de la Recherche football, et deux réglages opposés donnent un écart visible, dans le sens attendu. Sinon, plan de repli.

CE QUI ME FERAIT CHANGER D'AVIS : la veille Marketing trouve des jeux de gestion sans vue de match vendus à plus de 10 000 exemplaires, à 20 € ou plus. Alors A.

CONFIANCE : moyenne

## Tour 2 : le débat, après lecture des autres

DÉSACCORDS :
- `chef-operations` : un match rejoué « en texte » ne suffit pas. Sans pastilles, Raphaël ne juge rien et je n'ai aucune image à montrer, donc aucune liste de souhaits.
- `chef-production`, `chef-bon-sens` : trois tours fixes ou deux cycles sans progrès déclenchent le repli trop vite. Mon hypothèse, non vérifiée : les vingt-deux agents justifient 25 € ; la grille de zones se vendra moins cher.
- `chef-avocat-du-diable` : A isole la méthode, mais sur une table provisoire, à refaire, qui ne vend rien.

CE QUE JE CONCÈDE :
- `chef-bon-sens`, `chef-recherche` : pas de buts dans les mesures, j'avais tort.
- `chef-avocat-du-diable` : réussir les étapes 1 et 2 ne prouve pas le pilier ; gardien provisoire nécessaire.
- `chef-cto` : la stagnation vaut mieux que mon plafond sec de cinq cycles.

POSITION FINALE : B maintenue. Critère modifié : stagnation (CTO), réappliquée aux étapes 3 à 5 (Avocat du diable).

VOTE : B. Raphaël lance deux commandes : 1 000 matchs avec tableau vert ou rouge (passes réussies, tirs, possession, duels ; fourchettes de la Recherche fixées avant le code) ; un match rejoué en pastilles, gardien provisoire. Test à l'aveugle : dix paires, un seul réglage changé, huit reconnus. Arrêt : trois cycles consécutifs sans test vert supplémentaire, ou huit cycles par étape : plan de repli. Coût de chaque cycle noté en euros. Seuils : mes propositions.

Hors format : ce qui n'est pas un fait du doc : le prix de 25 €, l'idée que le moteur de repli se vendrait moins cher, et tous les seuils (huit sur dix, trois cycles, huit cycles). Le prix reste une question ouverte. Le « gardien provisoire » ajoute un élément que le chapitre 7 place à l'étape 7 : à faire valider par Raphaël.
