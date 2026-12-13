# chef-cto (Tour 1, 2026-12-13, lancé sur Opus)

POSITION : A, avec ses valeurs prises dans des données d'événements gratuites (StatsBomb Open Data, jeu Wyscout publié par Pappalardo et al. en 2019). On ne paie aucun fournisseur. La formule actuelle (C) reste en service jusqu'au remplacement.

POURQUOI :
1. Le moteur connaît déjà l'essentiel. Dans `jeu/src/Match.Agents.Physique/LeBallonJoue.cs`, `Toucher` (lignes 799 à 874) dispose de la vitesse horizontale du ballon au contact, de sa hauteur, de sa direction (la trajectoire), de la course du receveur (Vx, Vy), de la pression (R35), de la qualité « controle », du destinataire visé ou non (`frappe.Vise`) et du joueur surpris (R58, `_controleRayonSurpris`). Il manque cinq choses :
   - l'orientation du corps : seule la course existe, donc à l'arrêt on ne sait pas où le joueur regarde ;
   - le temps de préparation entre le moment où il voit le ballon et le contact ;
   - la direction voulue pour un contrôle orienté, que la Décision doit choisir avant le contact ;
   - la surface de contact (pied, poitrine, tête), qu'on peut déduire de la hauteur ;
   - un raté physique : aujourd'hui le ballon est posé à l'arrêt à 2 m, dans une direction tirée au hasard (lignes 860 à 870). Un contrôle lourd devrait garder une partie de la vitesse du ballon et partir dans sa direction.
2. Une source chiffrée gratuite existe sans doute, et la Recherche peut la lire. StatsBomb Open Data (sur GitHub, en JSON) contient des événements « Miscontrol » et des réceptions marquées « Incomplete », avec la hauteur de passe, la pression (`under_pressure`) et parfois les positions de tous les joueurs (données 360). Le jeu Wyscout publié (licence CC BY 4.0) a une étiquette « missed ball ». Je cite ces contenus de mémoire, sans les avoir vérifiés dans cette séance. Si c'est confirmé, on compte des taux de contrôle raté par contexte (pression, hauteur, longueur de passe) sans dépenser un euro. Opta ou Wyscout en commercial coûtent plusieurs milliers d'euros par an : hors budget.
3. L'option A se teste cause par cause. Avec un tirage unique, un mauvais chiffre ne dit pas quelle cause est fausse.

RISQUE PRINCIPAL : l'orientation du corps est un état nouveau, que la Décision et la Physique liront toutes les deux. Toutes les situations de test et les empreintes des étapes 1 et 2 vont changer de résultat : il faudra les recalculer, et on risque de confondre une régression avec l'effet voulu. Second risque : le malus de −0,25 sur un ballon venu d'un adversaire produit 43 % de ratés après interception. En le remplaçant par des causes physiques, on déplace les pertes de balle, donc les buts.

CONDITIONS :
- Ordre de construction :
  1. La Recherche télécharge et compte les données ouvertes (taux par contexte), et vérifie la licence. On n'utilise que des taux agrégés, aucun nom.
  2. On remplace le raté au hasard par un ballon qui garde une part de sa vitesse dans sa direction : petit changement, sans dépendance.
  3. On ajoute l'orientation et le temps de préparation à l'état du match.
  4. On écrit la nouvelle formule, avec une spécification relue par `design-technique` avant le code.
  5. Un lot de matchs compare nos taux à ceux des données ouvertes.
- Vérification par Raphaël : un banc d'essai qui joue la même passe 1 000 fois, à 10, 15, 20 et 25 m/s, au sol puis en l'air, receveur de face puis de dos, avec et sans adversaire. Il lit un tableau et vérifie que le taux de raté monte avec chaque cause. Dans l'affichage 2D, un contrôle raté doit filer dans le sens du ballon, et non plus sauter n'importe où.
- Coût mensuel : 0 €.

CE QUI ME FERAIT CHANGER D'AVIS : si la Recherche constate que les données ouvertes n'ont pas l'événement de contrôle raté, ou en ont moins d'environ 500 sur l'ensemble des matchs (trop peu pour séparer pression et hauteur), ou si leur licence interdit l'usage dans un produit payant. Je passerais alors à A avec des valeurs signalées « sans source » (C), et l'option payante resterait écartée pour son coût.

CONFIANCE : moyenne. Forte sur l'inventaire du code, faible sur le contenu exact des jeux de données ouverts, à vérifier.

Fichiers lus : `memoire/seances/2026-12-13-board-controles-sans-source/fiche.md`, `jeu/src/Match.Agents.Physique/LeBallonJoue.cs`, `jeu/src/Match.Agents.Etat/EtatDuMatch.cs` (classe JoueurSurLeTerrain, sans champ d'orientation).

À noter pour la mémoire : StatsBomb Open Data et le jeu Wyscout de Pappalardo sont des pistes gratuites à faire vérifier par la Recherche. Elles viennent de mes connaissances générales, pas d'une recherche faite ou d'une source lue dans le dépôt.

# chef-cto (Tour 2, lancé sur Opus)

DÉSACCORDS :
- **chef-bon-sens** : sa condition préalable (corriger R58 d'abord) est déjà remplie. Les 43 % sont mesurés après la correction, et les passes touchées au départ restent à 9,9 % (27,5 % pour les lobées), loin des 3 à 5 % qu'il fixait. D'après son propre critère, R59 est donc en cause. Sa proposition « C maintenant » garde le malus de −0,25, qui produit justement ces 43 %. C ne peut servir que d'étiquette sur des valeurs, pas de formule à garder.
- **chef-avocat-du-diable** : il dit que « A, c'est C avec plus de chiffres inventés ». C'est faux sur un point qui compte : un tirage unique ne dit pas quelle cause est fausse, alors que des causes séparées se comparent une par une à des taux réels par condition (pression, hauteur, longueur), si les données ouvertes les donnent. Le malus « ballon venu d'un adversaire » compte en plus deux fois la même chose : la physique sait déjà qu'un ballon contré arrive vite, de travers et sans préparation. Le remplacer par ces causes réelles corrige le défaut à la source.
- **chef-game-director** : il suppose que les « interceptions » sont surtout des déviations. Les faits montrent 263 interceptions et 191 contres. Le mélange est réel, mais ce n'est pas surtout de la déviation.

CE QUE JE CONCÈDE :
- **Avocat du diable et chef-recherche** : les sources de coaching donnent le sens de chaque cause, pas sa taille. Tout coefficient sans donnée est marqué « sans source ». L'acceptation porte sur le sens des effets, pas sur un total.
- **Avocat du diable**, confirmé par les faits du CEO : seulement 13 % des pertes liées aux passes viennent d'un contrôle raté du receveur. 321 passes sont perdues en route. Le défaut principal des « passes manquées » est dans le choix et la trajectoire de la passe et dans la défense, pas dans le contrôle.
- **chef-recherche** : il faut d'abord aligner les définitions. Dans le jeu, un raté est un ballon à 2 m ; chez les fournisseurs, un miscontrol est une perte de balle.
- **chef-moneymaker** : un achat unique de moins de 50 € avec usage commercial autorisé serait acceptable.

POSITION FINALE : modifiée sur la priorité, à cause des 13 %. A reste la cible pour le contrôle. Mais le contrôle n'est pas le levier principal contre les passes manquées, et le 43 % après interception est un problème à part (le malus de −0,25).

VOTE : A, avec des valeurs tirées de données gratuites et C comme étiquette. B payant rejeté (0 €). Ordre des étapes :
1. En parallèle :
   - La Recherche vérifie StatsBomb Open Data et le jeu Wyscout de Pappalardo (contenu, licence) et écrit la définition de la mesure.
   - `tech-outils` écrit un compteur des pertes par cause sur un lot de graines (passe perdue en route, contrée au départ, contrôle raté du receveur, reprise après contre).
2. Le raté devient physique : une touche lourde qui garde une part de la vitesse et de la direction du ballon. Comportement sourcé par le coaching (D3, D10).
3. On supprime le −0,25. On le remplace par le temps de préparation, puis on ajoute l'orientation du corps. Une spécification est relue par `design-technique` avant le code, et les empreintes sont recalculées en isolant chaque changement.
4. On compare les taux par condition aux données ouvertes, comme signal et non comme cible.

Ce que Raphaël vérifie :
- le tableau des pertes par cause, avant et après ;
- un banc d'essai qui joue la même passe 1 000 fois, en faisant varier la vitesse, la hauteur, l'orientation et la pression : le taux de raté doit monter avec chaque cause ;
- en 2D, un raté doit filer dans le sens du ballon.

Fichiers lus : /home/user/jeu-gestion-foot/memoire/seances/2026-12-13-board-controles-sans-source/fiche.md, /home/user/jeu-gestion-foot/memoire/seances/2026-12-13-board-controles-sans-source/tour-1-assemble.md. Rien ne vient de la mémoire utilisateur.
