# Comment défendent et se démarquent de vrais joueurs sur une passe au sol, face à un porteur qui temporise, et sur une passe contrée ?

Moteur visé : étapes 1 et 2 (passes au sol, duels, défense). Principe du studio : chaque règle reproduit un comportement observé ; les buts et les tirs en découlent, ils ne servent jamais de cible.

RÉPONSE COURTE :
1. Sur une passe, un seul défenseur est désigné pour aller au ballon (le plus proche) ; les autres couvrent, équilibrent ou ferment les lignes. Aucune source lue ne donne un nombre moyen de défenseurs qui bougent : les manuels décrivent des rôles, pas des comptes.
2. Le receveur prépare son appel avant la passe et se rend disponible ; « venir au ballon plutôt que l'attendre » est un point de coaching constant, mais aucune source lue ne chiffre le moment ou la distance.
3. La possession individuelle dure en moyenne 2,49 s (première division japonaise, 95 matchs, gardiens exclus). Les déclencheurs de pressing sont décrits de façon concordante par des sources de coaching. Aucune durée maximale n'est publiée.
4. Une passe est touchée par l'adversaire dans les 0,4 s dans environ 3 % des cas (3,12 % annoncé, 3,0 % dans le jeu de données d'entraînement du modèle). Le repère R19 est confirmé, avec une précision de définition (voir 4). Comment le passeur évite la jambe du presseur : peu de sources, confiance basse.

ÉTABLI LE : 2026-12-12

Les pages ont été ouvertes par un outil qui en rend un résumé, parfois depuis une copie enregistrée (indiqué dans « Sources lues »). Les formulations entre guillemets sont à relire à la source avant tout usage comme seuil. Cette fiche ne fixe aucun seuil de jeu : les valeurs reviennent à l'Équilibreur.

## Sources lues

| Réf. | Source | Date | Cadre | Lecture |
|---|---|---|---|---|
| D1 | The FA, [« How to defend like England: roles and responsibilities »](https://www.thefa.com/bootroom/resources/coaching/how-to-defend-like-england-roles-and-responsibilities) | non datée | Manuel de formation de la fédération anglaise | rendue par l'outil, copie non signalée |
| D2 | The FA, [« The big six: pressing »](https://www.thefa.com/bootroom/resources/coaching/the-big-six-pressing) | non datée | Manuel de formation | idem |
| D3 | The FA, [« Spotlight on: pressing »](https://www.thefa.com/bootroom/resources/coaching/spotlight-on-pressing) | non datée | Manuel de formation | idem |
| D4 | UEFA.com, [« Champions League performance insights: setting the press »](https://www.uefa.com/uefachampionsleague/news/028a-1a1bf5c2d303-4a5106d81f09-1000--champions-league-performance-insights-setting-the-press) | non datée | Analyse d'observateurs techniques, exemples de matchs, aucune statistique | copie enregistrée le 2026-12-12 |
| D5 | Coaches' Voice, [« Zonal marking: football tactics explained »](https://learning.coachesvoice.com/cv/zonal-marking-football-tactics-explained-mourinho-conte-simeone/) | non datée | Article d'entraîneurs, sans chiffre | rendue par l'outil |
| D6 | FourFourTwo, [« Cover shadow: football tactics explained »](https://www.fourfourtwo.com/us/features/cover-shadow-football-tactics-explained) | non datée | Analyse tactique, exemples de clubs | rendue par l'outil |
| D7 | Breaking The Lines, [« Pressing triggers in elite football »](https://breakingthelines.com/@btl/pressing-triggers-in-elite-football-and-how-they-shape-defensive-strategy) | non datée | Analyse tactique, sans chiffre | rendue par l'outil |
| D8 | FIFA Training Centre, [« Zonal defending »](https://www.fifatrainingcentre.com/en/practice/talent-coach-programme/zonal-defending/zonal-defending-1.php) | non datée | Programme de formation de la fédération internationale | page lue : individuel seulement (cadrer, retarder, refuser), pas de principes collectifs |
| D9 | FIFA Training Centre, [« Passing the press »](https://www.fifatrainingcentre.com/en/game/game-analysis/transition-to-attacking/passing-the-press.php) | 8 novembre 2021 | Analyse de jeu | copie enregistrée |
| D10 | FIFA Training Centre, [« Duenker: passing under pressure »](https://www.fifatrainingcentre.com/en/practice/elite-sessions/in-possession/duenker-passing-under-pressure.php) | non datée | Séance d'un entraîneur de haut niveau | rendue par l'outil |
| D11 | The FA, [« How preparing off the ball can improve receiving »](https://www.thefa.com/bootroom/resources/coaching/how-preparing-off-the-ball-can-improve-receiving) | non datée | Manuel de formation | copie enregistrée le 2026-12-08 |
| D12 | Sportplan, [« Coming to the ball and not waiting »](https://www.sportplan.net/drills/answers/Football/General/Coming-to-the-ball-and-not-waiting.jsp) | non datée | Conseil d'un entraîneur pour les moins de 9 ans : faible poids | rendue par l'outil |
| D13 | Anzer et Bauer, [« Expected passes »](https://link.springer.com/article/10.1007/s10618-021-00810-3), Data Mining and Knowledge Discovery 36 | 2022 | Bundesliga, données de positions à 25 Hz (S16 de la fiche 01) | page lue de nouveau pour la définition du « bloqué » |
| D14 | Narizuka et collègues, [« Theory and data analysis of player and team ball possession time in football »](https://arxiv.org/pdf/2308.05460) | prépublication, 2023 | 95 matchs de la première division japonaise (45 en 2020, 50 en 2021), données de suivi et d'événements d'un fournisseur de données | lue ; auteurs lus par l'outil seulement via le texte, noms non vérifiés : à vérifier |
| D15 | Prépublication [« Pressing Intensity »](https://arxiv.org/html/2501.04712v1) | 2025 | Modèle de pression par probabilité d'atteindre le porteur | lue : paramètres du modèle seulement, pas de comptage de défenseurs |

## Question 1. Sur une passe adverse au sol, combien de défenseurs partent vers le ballon, et que font les autres ?

### Ce que disent les sources

- **Un seul défenseur est désigné pour presser le ballon : le plus proche.** « The nearest player has to sprint towards the ball to put the opposition under pressure » (D1). Dans les séances montrées par l'UEFA, le défenseur le plus proche presse et le suivant ajuste sa distance (D4).
- **Les autres ont trois tâches, nommées** : couvrir le presseur (« the surrounding players provide cover and prevent the team from being played through »), équilibrer (« the three players away from the ball provide balance », qui empêche le renversement de jeu), et rester compacts autour du ballon (D1, D2). Les rôles changent pendant une même action : un latéral qui presse peut couvrir ensuite son partenaire (D1). Le « one in, all in » de la fédération anglaise dit que les partenaires soutiennent le premier presseur et réagissent aux mêmes signaux (D3).
- **Fermer les lignes** : le presseur peut se placer entre le porteur et un receveur possible (« cover shadow », « mark the space between the two opposition players »), ce qui force des passes en retrait sans courir au porteur (D6). Limites relevées : le défenseur ne voit pas ce qui est derrière lui, et un joueur qui s'intercale entre deux adversaires peut être exploité par un long ballon (D6).
- **Défense de zone.** Les défenseurs sont responsables d'espaces, pas d'adversaires ; l'équipe garde un bloc compact et se décale d'un seul tenant selon le ballon. Le joueur de la zone où arrive le ballon est prêt à l'attaquer ; il peut quitter sa zone pour un adversaire précis mais ne le suit pas partout. Peu de pression sur le ballon tant qu'il est hors du bloc (D5). Dans les séances de zone, le plus proche presse, le suivant ajuste sa distance (D4).
- **Défense individuelle.** Chaque défenseur a un adversaire et le suit sur le terrain, pour des duels longs ; il ne quitte son homme que près de zones dangereuses (D5). Le pressing individuel à l'homme existe au plus haut niveau (deux clubs en exemple contre un même adversaire, avec des défenseurs laissés en un contre un derrière), souvent à l'homme à partir de la ligne médiane avec un défenseur de plus devant sa surface (D4). Le marquage à l'homme pur est rare au plus haut niveau (D6).
- **Premier presseur et receveur.** La page FIFA sur le cadrage individuel dit : fermer vite le receveur, l'orienter sur son mauvais pied, sans s'engager au-delà du ballon (D8, individuel seulement).

### Niveau de confiance

- Rôles (un presseur, couverture, équilibre) : **bonne**, trois sources de formation et d'analyse concordantes (D1, D2, D4), mais ce sont des principes de coaching et non des mesures.
- Nombre de défenseurs qui bougent en réalité : **aucune source**. La prépublication D15 modélise la pression par la probabilité d'atteindre le porteur en 1,5 s mais ne compte pas les défenseurs. Un défenseur qui ne peut pas atteindre le porteur en 1,5 s est traité comme sans pression (D15, paramètres du modèle, pas une observation).
- Distinction zone / individuel : **moyenne** (D5, D4, un article de formation chacun).

### Repère pour le moteur

- Comportement : à chaque passe, **un défenseur** (le plus proche du ballon ou de la ligne de passe à l'arrivée, selon le cas) passe en mode pression ; un **second** vient en couverture derrière lui ; les autres **gardent leur place dans le bloc** (zone) et **coulissent** avec le ballon, ou **suivent leur joueur** (individuel) sauf quand le ballon est dans une zone dangereuse.
- Chiffre : aucun. **Ne pas inventer** « 1 sur 11 » ni « 2 sur 3 » : la source dit « le plus proche » et « les autres couvrent et équilibrent ». Le compte découle de la règle de rôles, il n'est pas une donnée. À VALIDER PAR RAPHAËL : si le doc de conception (chapitre 6, rôles et marquage) tranche zone et individuel dans la même règle ou par réglage.

## Question 2. Le receveur « vient au ballon »

### Ce que disent les sources

- **Préparer avant la passe.** La fédération anglaise demande au receveur de préparer l'espace idéalement avant que le ballon parte, de lire où est l'espace et quand la passe est prête (D11). Il peut se placer « blindside », hors du champ de vision du défenseur, ce qui peut aller contre le sens du jeu, ou couper devant le défenseur vers l'espace intérieur (D11). Le contact visuel et le langage du corps lient passeur et receveur (D11).
- **Venir au ballon plutôt qu'attendre.** Un entraîneur donne comme point constant « rencontrer le ballon plutôt que de l'attendre », avec un défenseur qui court vers le ballon sans forcément le gagner pour ajouter de la pression (D12, source de faible poids, moins de 9 ans).
- **Se rendre disponible.** Face à un pressing, le receveur de la première passe doit « make themselves available » ; pour une passe plus longue, un joueur plus avancé fait une course (D9). Ouvrir le corps pour recevoir sur l'un ou l'autre pied et montrer à ses partenaires le pied voulu (D10).
- **Premier contrôle.** Ferme et proche, pour sortir de ses pieds dans la direction de la passe suivante (D10).

### Niveau de confiance

**Faible à moyenne.** Les sources sont de coaching ; deux disent « préparer avant » (D11) et « se rendre disponible » (D9). Aucune ne dit quand attendre, ni à quelle distance du défenseur se fait l'appel, ni comment régler la vitesse de la course. Un lien du manuel sur la réception n'a donné que ces éléments.

### Repère pour le moteur

- Comportement : le receveur désigné **se déplace vers la ligne de passe avant que le ballon parte**, ajuste son arrivée pour **rencontrer** le ballon plutôt que s'arrêter et attendre, et se place de façon à **ne pas être dans l'ombre** d'un défenseur (hors de sa ligne de vue ou de sa ligne de couverture). Il **attend** quand un défenseur est collé et que venir au ballon réduirait sa marge.
- Chiffre : aucun. **Ce qui reste sans source** : la distance de l'appel, le moment, la vitesse d'ajustement. Si le moteur doit les fixer, ce sera une proposition de la Conception marquée « sans source », jamais un chiffre présenté comme réel.

## Question 3. Porteur arrêté ou qui temporise : quand presser, combien de temps garde-t-il le ballon ?

### Ce que disent les sources

**Déclencheurs, décrits de façon concordante** par D7, D3, D10, D2, D4 :
- une passe en retrait, une passe latérale devant la ligne arrière, une passe lente dans les pieds sous pression (D7) ;
- un mauvais premier contrôle ou une passe imprécise (D3) ; « poor touch and telegraphed passes » (D10) ; un contrôle lourd (D7) ;
- un porteur dos au but adverse (face à son propre but) ou le corps fermé (D7) ;
- un ballon près de la ligne de touche ou qui entre dans la zone de pressing prévue (D7) ;
- un latéral isolé sans soutien, ou des défenseurs centraux écartés laissant un trou central (D7) ;
- le « double press » : quand le ballon passe un défenseur, celui-ci se retourne et presse de nouveau (D4).
La fédération anglaise ajoute un objectif : récupérer le ballon dans les cinq secondes après sa perte, présenté comme un défi d'entraînement, pas comme une règle générale (D3).

**Quand ne pas presser** : D3 dit qu'il faut du soutien (les partenaires couvrent) ; D2 dit que le soutien évite les tentatives isolées. D3 note que le premier presseur ne gagne pas forcément le ballon, surtout face à des joueurs techniques.

**Durée de possession individuelle (mesure).** Dans la première division japonaise (95 matchs, 2020 et 2021), la possession d'un joueur commence au contact et dure jusqu'au contact d'un autre joueur ou à l'arrêt du jeu. Moyenne : **2,49 s** (gardiens exclus ; gardiens : 4,61 s). Distribution : loi gamma avec β = 2,29 et τ = 1,09 s, unimodale. Possession d'équipe : moyenne 7,24 s. Nombre de joueurs qui touchent le ballon par possession : 2,91 en moyenne, soit environ 1,91 passe (D14). Environ 1 225 possessions individuelles par match (D14). Cet article cite d'autres travaux avec β de 2,6 à 4,2 et τ de 0,68 à 1,06 s (D14, cité, non relu à la source).

### Niveau de confiance

- Déclencheurs : **moyenne** : cinq sources qui se recoupent, aucune n'est une mesure ; D7 et D3 sont des sources secondaires.
- Durée moyenne : **bonne pour une ligue, un fournisseur, deux saisons** (une seule étude, prépublication non revue au moment de la lecture : le statut est à vérifier). Les mentions de β et τ d'autres études sont cohérentes.
- **Durée maximale réaliste : sans source.** D14 ne publie pas de maximum ; la loi gamma donne la forme de la queue, pas une borne. Un calcul à partir de cette loi serait un calcul du studio, pas une donnée. Le signalement vaut aussi pour la durée moyenne par poste : D14 ne donne pas de détail par poste.

### Repère pour le moteur

- Comportement : un porteur **ne garde pas** le ballon longtemps ; il le joue en 2 à 3 s en moyenne. Quand il temporise (défenseur central sans solution), le **pressing se déclenche sur les déclencheurs** ci-dessus, pas sur le seul temps passé. Un porteur sans pression peut garder le ballon plus longtemps que la moyenne ; une possession très longue reste rare (queue de la loi gamma).
- Chiffre : moyenne **environ 2,5 s** par possession individuelle (D14), distribution avec queue, gardien à part (environ 4,6 s). À utiliser comme repère de comparaison à la sortie du moteur, pas comme durée imposée au joueur. Une durée maximale : **sans source** ; à ne pas fixer sans proposition marquée « sans source ».
- À VALIDER PAR RAPHAËL : la liste des déclencheurs que le moteur doit reconnaître à l'étape 2 (le doc place le plan de pressing et les déclencheurs à l'étape 4) : à l'étape 2, seuls « porteur dos au jeu », « mauvais contrôle » et « porteur près de la touche » ont un sens sans plan de pressing.

## Question 4. Passes contrées au départ

### Ce que disent les sources

- **Source de R19 : D13 (fiche 01, S16).** Définition exacte de l'article : « a blocked pass is a pass where an opposing player touches it within the first 0.4 seconds ». Fréquence : « environ 3,12 % » des passes (section 5 de l'article). Le jeu de données du modèle de blocage contient 9 372 passes bloquées sur 312 413, soit environ 3,0 %. L'article ne donne pas de seuil de calcul : une passe ne peut être bloquée que si un adversaire est dans la direction de la passe et peut atteindre le ballon en 0,4 s (approché par un rayon de 5 m autour de l'origine de la passe). **Parmi ces passes exposées, environ 6 % sont bloquées** (ligne de base du modèle : 6,5 %).
- **Ce qui augmente la probabilité** : proximité de l'adversaire le plus proche dans les ±90° de la direction de la passe ; position sur le terrain ; temps de possession ; distance de la passe voulue (D13).
- **Correction de la fiche 01** : elle écrit que « environ 3,12 % des passes sont bloquées sur leur trajectoire ». La définition est plus étroite : touchée par un adversaire dans les 0,4 premières secondes, pas sur toute la trajectoire. Le chiffre de R19 est bon, sa formulation est à resserrer.
- **Comment le passeur évite la jambe du presseur.** Peu de sources : ouvrir le corps pour jouer vers l'espace voulu, premier contrôle ferme et proche pour sortir du pied du presseur, passe ferme et précise, et éviter de « télégraphier » la passe, parce que les défenseurs lisent ce signal pour presser (D10). Le premier passeur sous pression joue souvent court, en retrait ou sur le côté, « à quelques mètres » ; un contrôle ou un virage de plus augmente le risque de perte (D9). Il fait sortir au moins deux ou trois pressants par la combinaison (D9).

### Niveau de confiance

- Fréquence : **bonne** pour une ligue (Bundesliga, trois saisons, 840 386 passes selon la fiche 01) ; **une seule source** pour le 0,4 s, donc à ne pas utiliser comme seuil strict avant un second recoupement.
- Évitement de la jambe : **faible** : sources de coaching, aucune mesure de l'effet.

### Repère pour le moteur

- Comportement : une passe est **contrée** quand un adversaire peut toucher le ballon dans les 0,4 s après la frappe : il doit être **dans la direction de la passe** et **à portée** (rayon d'environ 5 m autour de l'origine selon D13). Avec cette condition, la part de passes contrées est de l'ordre de **6 % des passes exposées**, soit environ **3 % de toutes les passes**. Un passeur sous pression **joue plus court, ouvre le corps et évite l'axe du presseur**.
- Chiffre : environ 3 % de toutes les passes (3,0 à 3,12 %), environ 6 % des passes dont l'axe croise un adversaire à moins de 5 m. Le moteur doit obtenir ces taux **par la géométrie** (adversaire dans l'axe et à portée), pas en tirant 3 % au hasard : le chiffre ne sert que de signal de contrôle.
- Confirmation de R19 : 3,12 % en 0,4 s est confirmé par D13, avec la réserve de définition ci-dessus et le chiffre légèrement plus bas (3,0 %) du jeu d'entraînement.

## Ce qui varie

- **Selon le niveau** : D14 et D13 portent sur une ligue chacune, première division uniquement ; rien pour les divisions inférieures.
- **Selon le système de pressing** : individuel à l'homme ou de zone (D4, D5) ; le comportement des « autres » défenseurs en dépend.
- **Selon l'adversaire** : le pressing se règle aussi sur l'adversaire (D7), ce que le moteur ne sait pas faire avant l'étape 4.
- **Selon le poste** : la durée de possession par poste n'est pas publiée (D14) ; le gardien est à part (4,61 s).

## Ce que ça implique pour le jeu

Spécification concernée : `specs/moteur-de-match/01-etapes-1-2.md` (défense, passes, R19). Rien n'est modifié ici.

1. **Rôles défensifs sur une passe** : un presseur, un couvreur, les autres en bloc ou en marquage. Aucun compte fixé (Q1).
2. **Receveur** : appel avant la passe, arrivée qui rencontre le ballon, hors de l'ombre d'un défenseur (Q2). Réglages sans source.
3. **Déclencheurs de pressing** (Q3) et **durée de possession** : repère de contrôle d'environ 2,5 s, pas une consigne.
4. **Passes contrées** : par géométrie ; contrôle de plausibilité à environ 3 % des passes (Q4).
5. **Vérification par Raphaël** : une fois le moteur réglé sur ces comportements, regarder un match en visionneuse : à chaque passe au sol, un défenseur doit se détacher vers le ballon, un second le suivre, les autres rester en bloc ; un porteur sans solution doit être pressé dès que le ballon est près de la touche, ou qu'il est dos au jeu. Le chiffre de passes contrées sort du journal d'événements ; il sert à repérer un défaut (par exemple 0 % ou 15 %), jamais à régler le moteur.

## Ce qu'on n'a pas pu établir

- **Le nombre de défenseurs qui partent vers le ballon** sur une passe, par type de défense : aucune mesure lue.
- **Le moment et la distance de l'appel du receveur**, et la vitesse de sa course : aucune source lue.
- **La durée maximale d'une possession individuelle** et la durée par poste : D14 ne les donne pas.
- **La fréquence réelle de chaque déclencheur de pressing** et le délai entre le déclencheur et le pressing : sources descriptives seulement.
- **L'efficacité de chaque technique du passeur contre un presseur** : aucune mesure.
- **Le 0,4 s de D13 n'est confirmé que par cette seule étude.**
- **Pages ouvertes sans réponse** : D8 (zonal defending) ne traite que le un-contre-un ; D12 est pour les moins de 9 ans.
- **Les lectures sont faites par un outil qui résume la page** : les citations exactes et les chiffres sont à relire à la source avant de servir de seuil.
