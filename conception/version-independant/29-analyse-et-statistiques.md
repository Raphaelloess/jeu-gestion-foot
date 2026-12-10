# 29. Analyse et statistiques

Le jeu enregistre tout ce que le moteur produit et l'ouvre au joueur, selon une règle : l'analyse est un avantage pour qui s'y plonge, jamais une obligation pour les autres.

### Les deux garanties

- **Les chiffres sont vrais** : chaque statistique vient d'un événement réellement simulé. Une conclusion bien tirée des données est donc exacte, et agir dessus change les résultats.
- **Personne n'est pénalisé** : le jeu est équilibré pour un joueur qui n'ouvre jamais le centre d'analyse. L'analyste lui apporte l'essentiel en quelques phrases.
- L'analyse ne donne aucun bonus. Elle aide seulement à mieux décider.
- L'écart visé entre un joueur qui exploite tout et un joueur qui se fie à son staff est de quelques points par saison. Des tests automatiques le vérifient.
- Seuls certains entraîneurs adverses exploitent les données, selon un trait de caractère. Le monde n'est pas réglé contre celui qui les ignore.

### Trois niveaux de lecture

1. **Synthèse de l'analyste** : trois constats en mots après chaque match et un bilan mensuel. C'est le niveau par défaut, et sa justesse dépend de l'analyste.
2. **Tableaux de bord prêts** : une page par match, par mois, par saison et par joueur.
3. **Atelier libre** : le joueur construit ses propres analyses.

### Ce qui est enregistré

- **Événements** : chaque passe, tir, duel, perte, récupération et faute, avec le lieu, l'instant, les joueurs, la phase de jeu, la pression subie et le score du moment. Pour tous les matchs du championnat.
- **Positions** : les vingt-deux joueurs, plusieurs fois par seconde, pour les matchs de son équipe pendant la saison en cours. Elles sont résumées ensuite.
- **État tactique** : photo active, circuit en cours, règle déclenchée, écart à la position voulue.
- **Marqueurs** : chaque changement de tactique, de composition ou d'entraînement est daté, pour comparer avant et après.

### Le catalogue : plus de deux cents mesures

Toutes sont calculées à partir des événements et des positions. Chacune se décline par match, par période, par joueur, par zone et par état du score.

- **Relance** : sorties de balle réussies sous pression, pertes dans son propre tiers, part de relances courtes et longues, seconds ballons gagnés après un jeu long, implication du gardien, joueur le plus cherché.
- **Progression** : passes et conduites progressives, passes qui cassent une ligne, adversaires éliminés par passe, valeur de terrain gagnée par action, entrées dans le dernier tiers par couloir, renversements, réceptions entre les lignes et dans les demi-espaces.
- **Rythme** : passes par minute, touches par possession, longueur moyenne des passes, part de passes vers l'avant, vitesse de progression vers le but, durée des séquences.
- **Création** : passes clés, passes décisives attendues, centres par type avec leur rendement, passes en retrait depuis la ligne de fond, touches et entrées dans la surface selon leur origine, joueurs présents dans la surface à l'arrivée d'un centre.
- **Finition** : buts attendus, qualité moyenne des tirs, buts attendus après le tir selon son placement, tirs par zone, grosses occasions, écart entre buts marqués et buts attendus.
- **Transitions offensives** : contre-attaques et leur rendement, délai entre récupération et tir, récupérations hautes suivies d'un tir.
- **Transitions défensives** : ballons repris dans les cinq secondes après la perte, contres concédés et leur danger, nombre de joueurs derrière le ballon au moment de la perte, fautes tactiques.
- **Pressing** : passes adverses autorisées avant une action défensive, pressions par zone et leur réussite, hauteur des récupérations, relances adverses forcées au jeu long, sorties de balle adverses réussies, rendement par déclencheur et par cible.
- **Bloc défensif** : buts attendus concédés, qualité des tirs concédés, entrées concédées par couloir, passes adverses qui cassent une ligne, réceptions adverses entre les lignes, ballons concédés dans le dos, hors-jeu provoqués, centres concédés et leur issue.
- **Structure** : position moyenne de chaque joueur par phase, hauteur de la ligne, distance entre les lignes, largeur, occupation des cinq couloirs, zones où l'équipe se retrouve en infériorité numérique, équilibre entre la gauche et la droite.
- **Duels** : au sol, aériens, un contre un offensifs et défensifs, par zone, seconds ballons.
- **Coups de pied arrêtés** : rendement par combinaison et par zone de livraison, premier contact gagné, seconds ballons, contres concédés, mêmes mesures en défense, touches conservées.
- **Gardien** : buts évités par rapport au danger des tirs cadrés, arrêts par zone, sorties aériennes, interventions hors de la surface, relances courtes et longues sous pression.
- **Physique** : distance, courses à haute intensité, sprints, accélérations, par quart d'heure, baisse entre les deux périodes, charge cumulée.
- **Discipline et gestion** : fautes par zone, cartons, temps de jeu effectif, comportement selon le score.

### Mesures propres à la tactique du jeu

- **Exécution** : écart entre position voulue et position réelle, par joueur, par photo et par famille de principes.
- **Circuits** : tentés, aboutis, interceptés, valeur de terrain générée par chacun.
- **Règles et liens** : nombre de déclenchements, effet sur la suite de l'action.
- **Groupes de rotation** : nombre de permutations, temps passé avec un emplacement vide.
- **Plan de pressing** : réussite cible par cible, pièges qui ont fonctionné.
- **Plans et variantes** : rendement de chacun selon la philosophie de l'adversaire.

### Mesures individuelles

- Toutes les mesures du catalogue existent par joueur, ramenées à 90 minutes et corrigées de la possession de l'équipe.
- Valeur ajoutée, détaillée entre passes, conduites, réceptions et actions défensives.
- Choix de jeu : valeur de l'option choisie, comparée aux options disponibles au même instant.
- Pertes de balle par type, touches, part des possessions de l'équipe.
- Courbe d'intensité au fil du match, qui montre quand un joueur s'éteint.
- Rendement par rôle, par zone et par partenaire.
- Duos et trios qui fonctionnent, résultats de l'équipe avec et sans le joueur, corrigés de la force des adversaires.
- Tendance : moyenne glissante comparée au niveau habituel du joueur.

### Adversaires

- Les mêmes mesures, pour chaque équipe du championnat.
- Leur philosophie, mesurée sur les cinq axes à partir de leurs matchs.
- Zones d'attaque préférées, circuits repérés, joueur fragile sous pression, habitudes sur coups de pied arrêtés.
- Côtés préférés des tireurs de penalty et du gardien.
- **Confrontation** : un tableau croise nos points forts et leurs points faibles, couloir par couloir et phase par phase.

### Le marché en données

- Indice des prix par poste, par âge et par championnat, tiré du registre des transactions.
- Recherche de transactions comparables, pour estimer un prix ou un salaire.
- Contrats classés par date de fin, dans son club et ailleurs.
- Écart entre le rendement mesuré d'un joueur et son prix estimé, pour repérer les joueurs sous-cotés et ceux qu'il est temps de vendre.
- Valeur comptable, coût annuel et valeur estimée de chaque joueur de l'effectif.

### L'atelier

- **Requêtes** : filtrer par joueur, type d'action, zone, minute, phase, score et adversaire.
- **Vues** : carte du terrain, carte de tirs, réseau de passes, courbe avec moyenne glissante, nuage de points, classement en centiles, comparaison de deux joueurs ou de deux périodes.
- **Retour à l'image** : cliquer sur un événement rejoue l'action dans le moteur.
- **Vues enregistrées et alertes** : le joueur garde ses tableaux et demande à être prévenu quand un seuil est franchi.
- **Export** en tableur.

### Des données à la tactique

- **Liens dans les deux sens** : dans l'éditeur tactique, chaque réglage affiche les mesures qu'il influence et leur valeur récente. Dans le centre d'analyse, chaque mesure renvoie aux réglages qui agissent sur elle.
- **Diagnostic guidé** : le joueur part d'un symptôme, par exemple trop d'occasions concédées. Il le décompose par origine, puis par zone, puis par mécanisme, jusqu'au réglage en cause.
- **Journal des changements** : chaque modification tactique est datée. Une comparaison avant et après indique si l'effet est fiable.
- **Essai alterné** : deux variantes jouées en alternance, avec une correction selon la force des adversaires rencontrés.
- Pour le joueur qui ne veut pas l'ouvrir, l'analyste parcourt le même diagnostic à sa place.

### Données en direct pendant le match

- Un panneau se met à jour toutes les quelques minutes : buts attendus cumulés, danger créé par tranche de cinq minutes, réussite du pressing, zones de pertes, couloir par lequel l'adversaire progresse, intensité de chaque joueur.
- Des alertes signalent un adversaire qui reçoit seul de façon répétée, un circuit systématiquement coupé, un joueur dont l'intensité s'effondre.
- Chaque alerte ouvre le réglage concerné.
- À la mi-temps, une page de synthèse.
- En début de match, l'échantillon est trop mince pour conclure, et le panneau le dit.

### Le jeu voulu contre le jeu produit

Pour chaque axe de la philosophie, des indicateurs mesurés disent si l'équipe joue réellement comme prévu.

| Axe de la philosophie | Indicateurs mesurés |
| --- | --- |
| Possession ou verticalité | Part de possession, longueur des passes, vitesse de progression |
| Largeur ou jeu intérieur | Entrées par couloir, réceptions dans les demi-espaces, centres |
| Pressing haut ou bloc bas | Hauteur des récupérations, passes adverses autorisées, hauteur de la ligne |
| Ordre ou liberté | Écart aux positions voulues, permutations, dribbles tentés |
| Risque ou sécurité | Joueurs devant le ballon, joueurs derrière lui à la perte, contres concédés |

Le président, le public et les médias jugent le style sur ces mêmes indicateurs.

### Mesures personnalisées

- Le joueur combine des mesures existantes par des opérations simples : rapport, somme, filtre, moyenne glissante.
- Ses mesures s'enregistrent, s'affichent dans ses tableaux et servent aux alertes.
- Il peut fixer une cible chiffrée à l'équipe ou à un joueur, et la suivre.

### Signal et bruit

- Chaque chiffre s'affiche avec sa marge d'incertitude, qui se resserre avec le nombre de matchs.
- Une comparaison indique si la différence est fiable ou si elle peut venir du hasard.
- Prendre les données au sérieux, c'est aussi attendre un échantillon suffisant. L'affichage l'enseigne sans le dire.

### Ce que l'analyse aide à décider

| Domaine | Exemple |
| --- | --- |
| Tactique | Repérer le circuit qui ne passe plus, ou la zone d'où viennent les occasions concédées |
| Composition | Voir quel duo fonctionne, et à quelle minute remplacer un joueur qui s'éteint |
| Entraînement | Travailler la famille de principes où l'écart d'exécution est le plus grand |
| Adversaire | Fonder les consignes ciblées sur des faits plutôt que sur un avis |
| Recrutement et contrats | Détecter un déclin avant le marché, repérer un joueur sous-coté |
| Santé | Ménager un joueur dont l'intensité chute |
| Président | Défendre son bilan quand le jeu produit vaut mieux que les résultats |
| Vestiaire | Appuyer une décision sur des chiffres, ce qui convainc certains caractères et en braque d'autres |

### Où se loge l'avantage

- Sans les données, un problème se voit quand les résultats chutent. Avec elles, il se voit plusieurs matchs plus tôt.
- Le staff finit par remarquer la même chose. L'avantage tient à l'avance et à la précision, pas à un secret inaccessible.

**Hors périmètre** : les modèles d'apprentissage automatique entraînés par le joueur, un langage de script, les positions de tous les matchs du monde, la vidéo.
