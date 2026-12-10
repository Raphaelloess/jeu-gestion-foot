# Le Directeur des opérations (`chef-operations`)

Board du 2026-12-10. Sujet : Que construire en premier : la boucle de saison en mode texte, ou un prototype du moteur de match ?

Ce fichier ne contient que ce que ce membre a dit, mot pour mot. Le compte rendu complet est dans `memoire/decisions/2026-12-10-que-construire-en-premier.md`.

## Tour 1 : position, sans voir les autres

POSITION : B seul, en séquence : plan technique et guide d'installation, puis étapes 1 et 2 du moteur ; boucle de saison ensuite.

POURQUOI :
1. La chaîne n'a tourné qu'une fois, sans code ; dans le cloud, le CEO lance chaque sous-agent. C double missions, contrôles Qualité et tests de Raphaël, alors qu'aucun coût de mission n'est mesuré.
2. B vérifie deux des trois hypothèses de `memoire/questions-ouvertes.md`, A une seule. Le calcul rapide de A se calibre sur un moteur inexistant : travail à refaire.
3. B a ses porteurs (`tech-moteur-ia`, `tech-moteur-physique`, `qualite-simulation`), mais aucun skill ne dit comment juger « crédible » ni quand passer au repli : `moteur-de-match` n'en parle pas.

RISQUE PRINCIPAL : Raphaël reste longtemps sans rien qui ressemble à un jeu, et le moteur absorbe le budget mensuel.

CONDITIONS :
- Avant tout code : `technique/plan-technique.md`, `specs/equilibrage/seuils.md` (absents, exigés par `simulation-en-lot`) et un guide de `ops-poste`.
- Raphaël lance deux commandes : un match rejoué par graine, en texte ; un rapport de simulation en lot (mesure, seuil, verdict).
- Critère remplaçant la date : fiche de test écrite avant le code ; deux cycles de correction consécutifs sans contrôle supplémentaire validé déclenchent le repli. À inscrire dans le skill.

CE QUI ME FERAIT CHANGER D'AVIS : une première mission de code complète coûtant moins de 10 % du budget mensuel et vérifiée par Raphaël sans aide : C devient tenable.

CONFIANCE : moyenne

## Tour 2 : le débat, après lecture des autres

DÉSACCORDS :
- `chef-avocat-du-diable` : A n'isole pas mieux la méthode : trois systèmes sur une table inventée. Le socle du CTO l'éprouve en une mission.
- `chef-moneymaker`, `chef-direction-artistique`, `chef-supporter` : cinq cycles sans coût mesuré par cycle, c'est un chèque en blanc.
- `chef-cto`, `chef-production`, `chef-vision-long-terme` : cibler les buts. Sans gardien (étape 7), ce seuil reste rouge et fausse le compteur.

CE QUE JE CONCÈDE :
- `chef-game-director`, `chef-bon-sens` : un rejeu en texte n'est pas jugeable par Raphaël. Pastilles jetables, par `tech-affichage-match`.
- Avocat du diable : un échec de B confondrait moteur et méthode ; sans plafond, rien ne déclenche le repli.
- `chef-recherche` : `recherche/` est vide ; pas de seuils sans sa fiche.

POSITION FINALE : B, modifiée : socle jugé à part pour tester la méthode (avocat du diable), pastilles, plafond de cycles (`chef-bon-sens`).

VOTE : B.
- Avant tout code : fiche Recherche, plan technique, `specs/equilibrage/seuils.md` sans buts, guide `ops-poste`.
- Étape 0 : Raphaël installe et lance seul le socle. Échec : on corrige la chaîne, pas le moteur.
- Deux commandes : match rejoué en pastilles ; 1 000 matchs, tableau vert ou rouge.
- Mesuré : tests verts et coût par cycle.
- Arrêt (chiffres à valider par Raphaël) : deux cycles consécutifs sans test vert supplémentaire, ou huit cycles : repli. Un mois au-dessus de 300 € : retour au board.

Hors format : les dossiers `recherche/`, `specs/` et `technique/` sont vides : les quatre documents préalables n'existent pas. Aucun skill ne contient de règle de stagnation ou de passage au repli. Si le board retient un critère d'arrêt, il faudra l'y inscrire (proposition Opérations, à appliquer par le CEO après accord de Raphaël).
