# 6. Tactique et philosophie de jeu

La tactique est le premier pilier du jeu. Elle suit une règle de construction : chaque réglage proposé au joueur correspond à un mécanisme que le moteur exécute réellement. La profondeur vient de couches qui s'empilent, de la philosophie jusqu'aux circuits de passes.

### L'objectif : exprimer n'importe quelle tactique

- Le jeu ne fournit aucune tactique toute faite. Il fournit un vocabulaire assez riche pour que le joueur reconstruise celle qu'il a en tête, ou invente la sienne.
- Ce vocabulaire a six couches : où se placent les joueurs, qui occupe quelle place, comment chacun se comporte, quels mouvements se répondent, comment le ballon circule, comment l'équipe défend.
- Méthode de développement : une quinzaine de tactiques réelles bien documentées servent de tests. Chaque fois que l'une ne peut pas être reconstruite avec l'éditeur, l'option manquante est ajoutée.
- Ces tactiques de test ne sont pas livrées avec le jeu.

### La philosophie de jeu

Le manager définit d'abord une identité, sur cinq axes à cinq crans.

- Possession ou verticalité.
- Largeur ou jeu intérieur.
- Pressing haut ou bloc bas.
- Ordre ou liberté de mouvement.
- Risque ou sécurité, c'est-à-dire le nombre de joueurs engagés devant le ballon.

Cette identité a cinq conséquences concrètes.

- Elle préremplit toutes les couches suivantes, que le joueur ajuste ensuite.
- Chaque joueur a une affinité avec chaque axe, calculée à partir de ses attributs et de son caractère. L'adjoint décrit l'écart entre l'effectif et l'identité voulue.
- Elle génère les profils types du recrutement, au chapitre 11.
- Le président embauche sur une philosophie, et le public en attend une.
- La familiarité lui est attachée. Changer de schéma coûte quelques semaines, changer d'identité coûte des mois.

### Structures : quarante photos de l'équipe

- Chaque photo place les onze joueurs, gardien compris, pour une zone de ballon et un état de possession.
- Vingt zones de ballon : quatre hauteurs croisées avec cinq couloirs, les deux ailes, les deux demi-espaces et l'axe. Chacune existe avec et sans ballon.
- Le joueur n'en dessine que deux au minimum. Les autres sont déduites par coulissement et par symétrie, puis retouchables une à une.
- Chaque photo peut avoir deux variantes selon le comportement adverse : face à un pressing haut, ou face à un bloc bas.
- Le moteur interpole entre les photos voisines selon la position exacte du ballon.
- En déplaçant un ballon sur le tableau, le joueur voit son équipe se déformer en direct.
- Cela permet un 4-3-3 qui attaque en 3-2-5, une sentinelle qui descend entre les centraux à la relance, un latéral qui rentre quand le ballon est sur l'aile opposée.

### Structure de sécurité et occupation

- **Structure de sécurité** : nombre et identité des joueurs qui restent derrière le ballon en attaque, par exemple trois défenseurs et deux milieux. Ils défendent en zone ou au marquage des attaquants adverses.
- **Règles d'occupation** : cinq couloirs en phase offensive, avec un nombre minimal et maximal de joueurs par couloir et par ligne. Le moteur écarte un joueur qui en double un autre.
- **Surcharge** : nombre de joueurs voulus du côté du ballon, et joueur laissé seul à l'opposé.
- **Présence dans la surface** : nombre minimal de joueurs à l'arrivée d'un centre.

### Rôles

- Un rôle est un jeu de seize curseurs, en trois groupes.
- **Sans le ballon, équipe en possession** : rayon de liberté, décrochage ou profondeur, intérieur ou largeur, présence entre les lignes, entrée dans la surface, soutien derrière le ballon.
- **Balle au pied** : risque dans la passe, longueur de passe, conduite, dribble, tir, centre.
- **Équipe sans ballon** : effort de pressing, serrage du marquage, agressivité au duel, rigueur du replacement.
- **Un rôle par situation** : un joueur peut recevoir un rôle différent en relance, en attaque placée et en défense. Un latéral peut être milieu à la relance et ailier dans le dernier tiers.
- Vingt rôles servent de points de départ. Tous se modifient curseur par curseur.
- Chaque joueur connaît plus ou moins chaque rôle. Un rôle nouveau s'apprend à l'entraînement et en match.
- L'adjoint décrit en mots l'adéquation de chaque joueur à son rôle.

### Groupes de rotation

- Un groupe réunit deux à quatre joueurs et autant d'emplacements dans les photos.
- À chaque instant, le moteur confie chaque emplacement au joueur du groupe le mieux placé pour l'occuper.
- L'occupation du terrain reste celle voulue par le manager, mais les joueurs qui la remplissent tournent.
- Réglages : fréquence des rotations, et emplacements interdits à certains joueurs.
- C'est l'outil des équipes où ailier, latéral et milieu échangent sans cesse leurs positions.

### Liens entre joueurs

- **Permutation** : si l'un décroche ou rentre, l'autre prend sa place.
- **Couverture** : si le latéral monte, un milieu désigné glisse derrière lui.
- **Appui** : deux joueurs restent à distance de passe courte.
- **Dédoublement** : l'un fixe son adversaire, l'autre passe dans son dos.
- Jusqu'à huit liens par plan. Chacun pèse dans le budget de complexité.

### Circuits préférentiels

- Un circuit est un enchaînement de deux à quatre maillons. Chaque maillon désigne un rôle passeur, un rôle receveur, un type de passe, et l'appel qu'il déclenche chez un troisième joueur.
- Exemples : central vers latéral puis ailier lancé en profondeur, attaquant en remise pour un milieu lancé, renversement vers l'ailier opposé isolé.
- Le moteur favorise les passes qui prolongent un circuit en cours et déclenche l'appel associé. Le porteur reste libre : si la passe est fermée, il choisit autre chose.
- Jusqu'à six circuits par plan, chacun avec un poids.
- Un circuit trop utilisé devient lisible. Les adversaires le repèrent et le coupent.

### Règles sur mesure

Quand aucune option ne couvre un mouvement voulu, le joueur écrit une règle : si un déclencheur se produit, alors un joueur ou un groupe exécute une action.

- **Déclencheurs** : ballon dans une zone, coéquipier désigné en possession, coéquipier désigné qui décroche, monte ou rentre, adversaire qui presse haut ou qui défend bas, perte de balle, récupération dans une zone, centre imminent, adversaire désigné qui reçoit, score, minute.
- **Actions** : rejoindre une zone, appel en profondeur, décrocher, s'écarter, rentrer, se proposer en appui, attaquer la surface, presser une cible, marquer un joueur, couvrir un coéquipier, rester en sécurité, échanger sa place.
- Les liens décrits plus haut sont des règles déjà écrites.
- Les déclencheurs sont des situations que le moteur détecte déjà, et les actions des déplacements qu'il sait exécuter.
- Chaque règle pèse dans le budget de complexité.

### Consignes collectives par phase

Environ vingt-cinq réglages, classés par moment du jeu.

- **Relance** : courte, longue ou mixte, cible de la relance du gardien, nombre de joueurs en première ligne.
- **Progression** : tempo, largeur, côté préféré, recherche des intervalles ou des dédoublements.
- **Dernier tiers** : centres précoces, depuis la ligne de fond ou en retrait, tirs de loin, patience.
- **Transition offensive** : contre direct ou conservation, nombre de joueurs projetés.
- **Transition défensive** : contre-pressing avec une durée, ou repli immédiat. Faute tactique autorisée ou non.
- **Bloc** : hauteur du bloc, hauteur de la ligne, compacité, piège du hors-jeu, agressivité des tacles.

### Plan de pressing

- Un tableau fixe, pour chaque ligne adverse, gardien, centraux, latéraux et sentinelle, quel joueur sort dessus.
- Pour chaque cible, trois comportements : presser, masquer la ligne de passe, ou laisser libre.
- Un adversaire peut être laissé libre exprès, pour tendre un piège.
- Déclencheur parmi quatre, orientation vers l'intérieur ou l'extérieur.
- Variantes selon que l'adversaire relance à trois ou à quatre défenseurs.
- Marquage de zone, individuel sur tout le terrain, ou mixte.
- **Remises en jeu adverses** : un dispositif propre pour les six mètres, les touches et le coup d'envoi adverses.

### Consignes ciblées sur l'adversaire

- Marquer un joueur individuellement, l'orienter sur son pied faible, doubler sur un ailier.
- Presser en priorité un relanceur fragile, viser le dos d'un défenseur lent.
- Chacune s'appuie sur le rapport d'avant-match du chapitre 11, donc sur une information qui peut être fausse.

### Gestion du match

- Intensité par période : début de match appuyé, temps faible assumé, fin de match.
- Gain de temps, coups francs et touches joués vite ou lentement, conservation près du poteau de corner.
- Préréglages de fin de match pour tenir un score ou forcer un but.

### Coups de pied arrêtés

- **Éditeur par emplacements** : chaque joueur reçoit un point de départ et une course parmi huit. Premier poteau, second poteau, point de penalty, écran sur un défenseur, retrait, second ballon, couverture, leurre.
- **Livraison** : zone, trajectoire, tireur. La zone visée peut être la touche ou le corner adverse, pour aller presser la remise en jeu. Variantes courtes en deux temps.
- **Répertoire** : jusqu'à cinq combinaisons par type, chacune avec un poids.
- **Types couverts** : corners, coups francs excentrés, coups francs directs, touches courtes et longues, coups d'envoi, six mètres.
- **En défense** : zone, individuelle ou mixte, joueurs aux poteaux, joueurs laissés devant, composition du mur.
- **Penalties** : tireurs, ordre des tirs au but.
- **Statistiques** par combinaison : occasions créées, buts, contres concédés.

### Plans et scénarios

- Trois plans complets, travaillés séparément.
- Règles conditionnelles : selon le score, la minute, une expulsion, la fatigue moyenne ou un changement de système adverse, basculer de plan ou modifier une consigne.
- Le joueur les applique lui-même ou les confie à l'adjoint.
- Un changement en cours de match met du temps à se propager. Les joueurs proches du banc et les leaders l'appliquent d'abord. Un plan répété à l'entraînement se met en place plus vite.

### Enseigner la tactique

- **Familiarité par famille** : une valeur cachée pour la structure, pour chaque phase de consignes, pour le pressing, pour les liens, pour les circuits et pour les coups de pied arrêtés.
- **Compréhension individuelle** : chaque joueur a la sienne, en plus de sa connaissance des rôles.
- **Effets en match** : retard au replacement, positions approximatives, circuits mal reconnus, mauvais choix plus fréquents.
- **Apprentissage** : le travail tactique de la semaine se règle par famille. Il dépend aussi de l'intelligence des joueurs, de la langue commune avec le staff et de la stabilité.
- **Relais sur le terrain** : un capitaine ou un meneur intelligent réduit les erreurs de placement de ses voisins.
- **Modifier une consigne** ne fait baisser que sa famille.
- **Budget de complexité** : chaque photo retouchée, rôle modifié, groupe de rotation, lien, circuit ou règle ajoute de la complexité. Au-delà d'un seuil fixé par l'intelligence de l'effectif et le temps d'entraînement, la familiarité plafonne plus bas. Un club de quatrième division doit jouer simple.

### Comprendre ce qui s'est passé

- Après chaque match : zones de pertes de balle, origine des occasions concédées, réussite du pressing par cible, réseau de passes, usage et réussite de chaque circuit.
- Écart entre les positions voulues et les positions réelles, joueur par joueur.
- L'adjoint commente, avec une justesse qui dépend de son niveau.
- Sans ce retour, la tactique reste une boîte noire et le joueur règle au hasard.

L'analyse complète, avec l'atelier libre, est décrite au chapitre 29.

### Banc d'essai

- Hors carrière, le joueur oppose deux tactiques sur plusieurs centaines de matchs et lit les statistiques.
- C'est un outil pour apprendre le système. En carrière, seuls les matchs amicaux et les oppositions d'entraînement servent d'essai.

### Cas d'essai : le PSG de Luis Enrique

Le tableau reprend des traits décrits par l'[analyse UEFA de la finale 2025](https://www.uefa.com/uefachampionsleague/news/029a-1de9d126962d-87e708b9adaf-1000--in-the-zone-how-paris-movement-bewildered-inter/) et par un [article sur son coup d'envoi](https://khelnow.com/football/world-football-psg-new-kick-off-tactic-202507), avec le réglage qui exprime chacun.

| Trait observé | Réglage dans le jeu |
| --- | --- |
| L'avant-centre décroche jusque dans son camp pour combiner avec le milieu | Rôle d'attaque placée avec décrochage au maximum, lien d'appui avec la sentinelle |
| La sentinelle descend entre les centraux à la relance, puis se projette | Photos de relance qui la placent entre les centraux, rôle différent en attaque placée |
| Attaquants et milieux échangent leurs positions | Groupe de rotation à trois ou quatre emplacements |
| Surcharge d'un côté avec les milieux et un latéral | Photos des couloirs latéraux, réglage de surcharge côté ballon |
| Latéral droit très haut, tantôt à l'intérieur, tantôt à l'extérieur | Groupe de rotation latéral et ailier sur deux emplacements, l'aile et le demi-espace |
| Pressing mené par l'avant-centre sur le gardien puis les centraux, bloc haut derrière lui | Plan de pressing, hauteur du bloc et de la ligne au maximum |
| Pression immédiate à la perte du ballon | Transition défensive en contre-pressing, durée longue |
| Coup d'envoi joué long vers la touche adverse, puis pressing en bloc vers la ligne | Coup d'envoi livré en touche, dispositif sur touche adverse, pressing orienté vers l'extérieur |

### Ce qui se reproduit, et ce qui ne se reproduit pas

- Le jeu reproduit le plan : structure, rotations, comportements, enchaînements, pressing.
- Il ne reproduit pas les joueurs. Avec un effectif moins doué, la même tactique est mal exécutée.
- Une tactique aussi riche dépasse le budget de complexité d'un effectif ordinaire. Il faut des joueurs intelligents et des mois de travail pour qu'elle tourne.
- La finesse a une limite : vingt zones, seize curseurs, une liste finie de déclencheurs et d'actions. Un détail hors de ce vocabulaire ne s'exprime pas.

### Partager une tactique

- Une tactique s'exporte dans un fichier et s'importe.
- Les joueurs peuvent ainsi s'échanger leurs reconstitutions, sans que le jeu en fournisse aucune.

### Les adversaires

- Chaque entraîneur a sa philosophie sur les mêmes cinq axes, et une flexibilité.
- Il construit sa tactique avec les mêmes couches que le joueur, à partir de sa philosophie, de son effectif et d'une bibliothèque de liens et de circuits.
- Avant le match, il choisit des contre-mesures dans une table de règles. Face à une ligne haute, il cherche la profondeur s'il possède un attaquant rapide.
- Il repère vos circuits les plus utilisés et fait marquer le joueur qui en est le pivot.
- Il ajuste en cours de match selon le score et ce qui fonctionne.

### Pas de tactique miracle

Chaque nuit, un script fait évoluer des tactiques par sélection contre le reste du monde, liens et circuits compris. Une combinaison qui gagne partout signale un défaut du moteur, corrigé avant la sortie.

**Hors périmètre** : les mouvements dessinés image par image, les positions au mètre près, les consignes en langage naturel, les courses de coups de pied arrêtés hors des huit prévues.
