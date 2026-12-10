# Quels effets tactiques réels un moteur limité aux étapes 1 et 2 peut-il montrer ?

Moteur visé : placement par photos interpolées, passes et tirs (étape 1), duels et défense (étape 2). Sans appels, sans plan de pressing ni transitions, sans coups de pied arrêtés, sans vrai gardien (gardien provisoire seulement).

RÉPONSE COURTE : oui, plus de cinq. Treize effets sont observables à ces étapes : trois « effets de forme » (le réglage se lit directement dans la forme de l'équipe) et dix « effets de conséquence » (la forme change les passes, les tirs, les récupérations). Dix s'appuient sur au moins une source lue : huit pour leur sens, deux (F1 et F2) pour leur mesure seulement, leur sens tenant à la définition même du réglage ; trois sont « sens seulement ». L'ampleur n'est établie pour aucun : le football réel donne le sens d'un effet, presque jamais sa taille isolée du reste. Quatorze effets connus sont écartés nommément parce qu'ils exigent les étapes 3 à 7, dont deux des trois vérités tactiques citées par le doc (ligne haute et profondeur ; pressing et faibles relanceurs).

ÉTABLI LE : 2026-12-10 (repris le même jour après relecture du chef et de la Qualité)

Cette fiche ne propose ni test, ni seuil, ni fourchette pour le jeu. Les repères chiffrés du football réel sont rassemblés par `recherche-statistiques` dans `recherche/statistiques/01-reperes-moteur-etapes-1-2.md`. Les seuils du jeu reviennent à l'Équilibreur et la liste des tests à la Conception, dans une mission suivante (fiche de mission, rubrique « Hors mission »). Les chiffres cités ici servent à montrer le sens d'un effet et le cadre de la source, rien d'autre.

## Les faits

### Le cadre : ce que le moteur sait faire aux étapes 1 et 2

Source : `conception/version-independant/07-le-moteur-de-match.md`, sections « Placement sans ballon », « Décision du porteur », « Exécution », « Duels et défense », « Ordre de construction du moteur ».

- **Étape 1** : chaque joueur vise une position interpolée entre les photos voisines selon la position du ballon, corrigée par la compacité demandée et le rayon de liberté du rôle. Le porteur choisit entre passe au sol ou lobée, tir, dribble, conduite, centre, dégagement, temporisation. L'exécution ajoute une erreur.
- **Étape 2** : le défenseur face au porteur choisit entre cadrer, tacler, presser ou couper une ligne de passe. Duel dribble contre tacle, duel aérien.
- **Absent** : les appels et les règles d'occupation (étape 3), le plan de pressing et les transitions (étape 4), les liens, circuits, rotations et règles sur mesure (étape 5), les coups de pied arrêtés (étape 6), le gardien et la propagation des changements (étape 7).

Conséquence pour la lecture de cette fiche : un effet est retenu s'il naît du **placement**, du **choix de passe ou de tir** ou du **duel**. Il est écarté s'il naît d'une **course sans ballon**, d'un **déclenchement collectif**, d'un **changement de possession exploité** ou du **gardien**.

### Les sources lues

Toutes lues le 2026-12-10, par un outil de consultation qui ouvre la page et en rend le contenu. Les passages entre guillemets sont ceux que l'outil a rendus comme citations ; ils sont à relire à la source avant tout usage comme seuil.

| Réf. | Source | Date de la source | Cadre |
|---|---|---|---|
| S1 | FIFA Training Centre, [« Controlling the game without the ball: The mid-block and compactness »](https://www.fifatrainingcentre.com/en/fwc2022/technical-and-tactical-analysis/controlling-the-game-without-the-ball--the-mid-block-and-compactness.php) | 19 mai 2023 | Coupe du monde 2022, 32 équipes, données de positions |
| S2 | FIFA Training Centre, [« Use of wide areas »](https://www.fifatrainingcentre.com/en/fwc2022/technical-and-tactical-analysis/use-of-wide-areas.php) | 19 mai 2023 | Coupe du monde 2022, comparée à 2018 |
| S3 | FIFA Training Centre, [« Technical-tactical overview »](https://www.fifatrainingcentre.com/en/fwc2022/technical-and-tactical-analysis/technical-tactical-overview.php) | 19 mai 2023 | Coupe du monde 2022, comparée à 2018 |
| S4 | UEFA.com, [« Champions League performance insights: Real Madrid's mid-block »](https://www.uefa.com/uefachampionsleague/news/028d-1ad2aace62a4-fd3586ac6b79-1000--insights-madrid-s-mid-block/) | 6 mai 2024 | Un match de Ligue des champions (Bayern Munich contre Real Madrid), avis d'un observateur technique |
| S5 | UEFA.com, [« EURO 2016 technical report: crosses »](https://www.uefa.com/uefaeuro/history/news/0253-0d81b8ee1943-c8779da8cd9d-1000--euro-2016-technical-report-3-crosses) | 21 septembre 2016 | Euro 2016 comparé à l'Euro 2012, avis du panel d'experts |
| S6 | Opta Analyst, [« Opta football stats definitions »](https://theanalyst.com/articles/opta-football-stats-definitions) | 23 juillet 2024 | Définitions des mesures |
| S7 | Opta Analyst, [« Analysing Premier League playing styles 2024-25 »](https://theanalyst.com/articles/analysing-premier-league-playing-styles-2024-25) | 15 avril 2025 | Premier League 2024-25, saison en cours (six journées restantes) |
| S8 | Opta Analyst, [article sur les longs ballons et les erreurs sous pression](https://theanalyst.com/articles/premier-league-long-balls-pressing-errors-stats) | 14 juin 2025 | Premier League, 2006-07 à 2024-25 |
| S9 | Opta Analyst pour premierleague.com, [« Long balls, long throws: Is Premier League becoming more direct? »](https://www.premierleague.com/en/news/4426039/opta-analyst-on-long-balls-long-throws-key-tactical-trends-spotted-in-2025-26-season) | 24 septembre 2025 | Premier League 2025-26, 50 premiers matchs |
| S10 | Opta Analyst, [« How does the style of football change as you journey down the English Football League? »](https://theanalyst.com/eu/2023/06/how-does-the-style-of-football-change-as-you-journey-down-the-english-football-league/) | 21 juin 2023 | Quatre divisions professionnelles anglaises |
| S11 | Opta Analyst, [« What are expected goals (xG)? »](https://theanalyst.com/articles/what-are-expected-goals-xg/) | 8 août 2023 | Description du modèle de buts attendus |
| S12 | StatsBomb, [« Passing Percentages Are Mostly Useless »](https://blogarchive.statsbomb.com/articles/soccer/passing-percentages-are-mostly-useless-quantifying-passing-ability/) | 14 juin 2017 | 20 millions de passes dans le jeu, 30 championnats, 4 saisons |
| S13 | StatsBomb, [« Box Scores: Analysing Bodies In The Box Data »](https://blogarchive.statsbomb.com/articles/soccer/box-scores-analysing-bodies-in-the-box-data/) | 19 avril 2023 | Cinq grands championnats européens, saison en cours à la date de l'article, tirs dans la surface dans le jeu |
| S14 | StatsBomb, [« How To Measure Defense? »](https://blogarchive.statsbomb.com/articles/soccer/how-to-measure-defense/) | 18 novembre 2015 | Championnats européens, saison non précisée (vers 2015) |
| S15 | Driblab, [« xG per Shot received »](https://www.driblab.com/blog/xg-per-shot-received-how-confident-is-your-defending) | 25 mai 2023 | Grands championnats européens, saison non précisée |
| S16 | Anzer et Bauer, [« Expected passes »](https://link.springer.com/article/10.1007/s10618-021-00810-3), Data Mining and Knowledge Discovery, vol. 36 | 2022 | Bundesliga, 918 matchs, 2017-18 à 2019-20, 840 386 passes, données de positions |
| S17 | Hudl StatsBomb, [« xPass 360 »](https://www.hudl.com/blog/xpass-360-upgrading-expected-pass-xpass-models) | 17 juin 2025 | Description d'un modèle de réussite des passes |
| S18 | Moura et collègues, « Quantitative analysis of Brazilian football players' organisation on the pitch », Sports Biomechanics 11(1). **Résumé seul lu**, par [la notice de bibliothèque](https://lida.sport-iat.de/dfb/Record/4024623?lng=de) | 2012 | Football professionnel brésilien, 8 matchs, 223 joueurs, 233 tirs, 1 897 tacles |
| S19 | Castellano et collègues, [article du Journal of Human Kinetics 51](https://pmc.ncbi.nlm.nih.gov/articles/PMC5260558) | 2016 | Jeux réduits à effectif réduit, 24 étudiants : pas du football à onze |
| S20 | Gonçalves et collègues, [article de PLoS ONE 14(8)](https://pmc.ncbi.nlm.nih.gov/articles/PMC6705862) | 22 août 2019 | Une équipe du haut de tableau de Premier League, 12 matchs, 1 413 séquences de possession |
| S21 | Forcher et collègues, « Is a compact organization important for defensive success in elite soccer? », International Journal of Sports Science and Coaching. **Résumé seul lu, tronqué**, par [la notice de l'université](https://publikationen.bibliothek.kit.edu/1000159114) | 2023 | Bundesliga 2020-21, 153 matchs, données de positions |
| S22 | Prieto-González et collègues, [article de Biology of Sport 42(3)](https://www.termedia.pl/doi_ft/10.5114/biolsport.2025.145914) | 14 janvier 2025 | Première division espagnole, dix saisons (2013-14 à 2022-23), données d'événements |
| S23 | American Soccer Analysis, [« Pressing, Defensive Lines, and What Defensive Actions Correlate with Goals »](https://www.americansocceranalysis.com/home/2018/6/13/ny-pressing) | juin 2018 | Championnat nord-américain, nombre de matchs non précisé |
| S25 | Opta Analyst, [« Possessions and sequences in football »](https://theanalyst.com/articles/possessions-and-sequences-in-football) | 24 mars 2021 | Définitions des séquences |
| S26 | Augusto et collègues, [article de Human Movement 24(4)](https://hummov.awf.wroc.pl/Do-contextual-variables-influence-the-spatial-organisations-of-elite-level-Brazilian,167415,0,2.html). **Résumé seul lu** | 28 décembre 2023 | Première division brésilienne 2019, 17 matchs |

Vingt-cinq sources. **La référence S24 a été retirée à la reprise** : c'était un tableau de FBref ouvert seulement sur une adresse miroir, ce qui ne vaut pas lecture d'une source (voir « Ce qu'on n'a pas pu établir »). Les numéros S25 et S26 n'ont pas été décalés, pour que les renvois des autres documents restent justes.

Relues à la reprise du 2026-12-10, avec le même outil : S1 et S7 (rendues sans mention de copie), S10 (rendue depuis une copie enregistrée par l'outil le 8 décembre 2026) et S12. Une page a aussi été rouverte pour trancher un chiffre, sans devenir une source de cette fiche : l'article d'Opta Analyst du 7 mars 2025 que la fiche statistiques cite sous sa référence R10, [comparaison de deux styles de Premier League](https://theanalyst.com/articles/nottingham-forest-vs-man-city-premier-league-playing-styles), rendu depuis une copie enregistrée par l'outil le 6 octobre 2026.

### Vue d'ensemble des effets retenus

| N° | Réglage (chapitre 6) | Mesure observable | Sens attendu | Statut |
|---|---|---|---|---|
| F1 | Hauteur du bloc, hauteur de la ligne | Hauteur moyenne de la ligne défensive sans ballon | Réglage plus haut, ligne plus loin de son but | Mesure sourcée |
| F2 | Compacité ; largeur du bloc dans les photos | Longueur et largeur de l'équipe sans ballon | Plus compact : bloc plus court. Plus étroit : bloc moins large | Mesure sourcée |
| F3 | Largeur en progression ; photos avec et sans ballon | Largeur et surface de l'équipe avec ballon, comparées à sans ballon | Équipe plus étalée avec le ballon que sans | Sens sourcé |
| C1 | Hauteur du bloc | Hauteur moyenne des ballons récupérés | Bloc plus haut, récupérations plus loin de son but | Sens sourcé |
| C2 | Hauteur du bloc | Part du jeu adverse dans le camp de l'équipe qui défend | Bloc bas, plus de terrain cédé | Sens seulement |
| C3 | Hauteur du bloc | Distance des tirs concédés ; défenseurs entre le ballon et le but au moment du tir ; tirs contrés | Bloc bas : tirs de plus loin, plus de corps devant le tir | Sens sourcé en partie, sources partagées |
| C4 | Compacité | Passes adverses reçues entre les lignes ; part de passes adverses latérales ou en retrait | Plus compact : moins de passes entre les lignes, jeu repoussé | Sens sourcé, ampleur contestée |
| C5 | Largeur du bloc | Part du jeu adverse dans les couloirs ; centres adverses tentés | Bloc étroit : plus de jeu adverse par les côtés | Sens sourcé |
| C6 | Relance courte, longue ou mixte ; longueur et risque de passe du rôle | Part de passes longues, réussite des passes, passes par séquence, durée des séquences, vitesse de progression | Jeu long : plus de passes longues, moins de réussite, séquences plus courtes et plus rapides | Sens sourcé |
| C7 | Relance courte ou longue | Lieu des pertes de balle | Jeu court : plus de pertes près de son but | Sens sourcé, effet partiel avant l'étape 4 |
| C8 | Relance courte ou longue | Nombre de duels aériens | Jeu long : plus de duels aériens | Sens seulement |
| C9 | Tirs de loin (dernier tiers) ; curseur de tir du rôle | Distance moyenne des tirs tentés | Consigne active : tirs de plus loin, donc de moindre valeur | Sens sourcé |
| C10 | Agressivité des tacles ; agressivité au duel du rôle | Tacles tentés, défenseurs éliminés, fautes | Plus agressif : plus de tacles tentés et plus de défenseurs éliminés | Sens seulement |

### Les effets de forme : le réglage se lit dans la forme de l'équipe

Ils se mesurent sur les positions des joueurs, sans attendre un événement. Ils prouvent que le moteur exécute le réglage, pas encore que le réglage change le match.

**F1. Hauteur de la ligne défensive.**
- Réglage : hauteur du bloc et hauteur de la ligne (consignes « Bloc »), ou les photos sans ballon elles-mêmes.
- Mesure : distance moyenne entre la ligne défensive et son propre but, quand l'adversaire a le ballon.
- Sens : un réglage plus haut donne une ligne plus éloignée de son but.
- Source : l'UEFA mesure exactement cela : dans le match analysé, hauteur moyenne de la ligne défensive à 35,7 m (S4). La FIFA définit le bloc bas par huit joueurs de champ dans le seul tiers défensif, le bloc médian par huit joueurs de champ dans le tiers médian ou les tiers médian et défensif (S1). L'écart entre la ligne la plus haute et la plus basse d'un championnat a été estimé à environ 11 yards, soit 10 % de la longueur du terrain, à partir du lieu des actions défensives (S23, mesure indirecte, échantillon non précisé).
- Statut : **mesure sourcée, pas sens sourcé.** Ces sources montrent que la grandeur se mesure dans le football réel et dans quel ordre de grandeur. Aucune ne montre qu'un réglage la déplace : le sens tient à la définition du réglage.

**F2. Longueur et largeur du bloc sans ballon.**
- Réglage : compacité (consigne « Bloc ») pour la longueur ; écartement des photos sans ballon pour la largeur.
- Mesure : distance du joueur de champ le plus haut au plus bas (longueur), du plus à gauche au plus à droite (largeur), sans ballon.
- Sens : plus compact, bloc plus court ; photos plus resserrées, bloc moins large.
- Source : la FIFA publie longueur et largeur moyennes de chaque équipe en bloc médian à la Coupe du monde 2022 : de 22,5 m sur 39,6 m pour l'équipe la plus compacte à 29,1 m de longueur pour l'une des moins compactes (S1, relu à la reprise : ce « 39,6 » est une largeur de bloc, sans rapport avec ceux de C1 et C2). L'UEFA relève, sur un match, 21,8 m entre le joueur le plus haut et le dernier défenseur, et 44 m entre les deux latéraux (S4).
- Statut : **mesure sourcée, pas sens sourcé**, pour la même raison que F1.
- À noter, toujours dans S1 : les équipes à quatre défenseurs étaient plus compactes que celles à cinq, et une équipe menée passait moins de temps en bloc médian et occupait plus de surface.

**F3. Une équipe est plus étalée avec le ballon que sans.**
- Réglage : largeur (consigne « Progression ») et l'écart entre les photos avec ballon et sans ballon.
- Mesure : largeur, longueur ou surface occupée par les joueurs de champ, avec le ballon puis sans.
- Sens : valeurs plus grandes avec le ballon ; plus grandes encore quand la largeur demandée augmente.
- Source : dans le football professionnel brésilien (8 matchs), la surface couverte et la dispersion étaient plus grandes en attaque qu'en défense, écart significatif (S18, résumé seul). Même constat en jeux réduits : longueur et largeur plus grandes en attaque dans tous les formats (S19, pas du football à onze). Une équipe du haut de tableau anglais jouait plus large face aux derniers du classement que face aux premiers : 47,75 m contre 43,94 m de largeur de l'espace de jeu (S20, une seule équipe, 12 matchs).

**Sans réglage, mais visible dès l'étape 1 : le coulissement.** « When the ball moves, the team moves » : le bloc se déplace d'un seul tenant vers le côté du ballon (S4, avis de l'observateur technique). Mesure possible : décalage latéral du centre du bloc selon le couloir du ballon. Aucun chiffre lu : sens seulement.

### Les effets de conséquence : la forme change le jeu

**C1. Bloc plus haut, ballons récupérés plus haut.**
- Réglage : hauteur du bloc.
- Mesure : distance moyenne entre son propre but et l'endroit où l'équipe récupère le ballon (interceptions, tacles gagnés, passes adverses ratées). C'est la mesure qu'Opta appelle « start distance » : la distance moyenne à son but du point de départ des séquences dans le jeu (S6).
- Sens : plus le bloc est haut, plus les récupérations sont loin de son but.
- Source : à la Coupe du monde 2022, les ballons regagnés depuis un bloc médian l'étaient plus près du but adverse que ceux regagnés depuis un bloc bas (S1, constat sans chiffre). L'analyse nord-américaine repose sur la même hypothèse, énoncée telle quelle : plus la ligne est haute, plus les actions défensives ont lieu loin de son but (S23). Illustration : en Premier League 2024-25, au 15 avril 2025, les séquences de l'équipe la plus haute partaient en moyenne de 46,2 m de son but, celles de la deuxième équipe la plus basse de 39,6 m, la plus basse étant à 39,5 m (S7, relu à la reprise : « 39,6 » y est bien une distance en mètres).
- Accord avec la fiche statistiques, qui donne 39,3 à 46,2 m : elle cite un autre article d'Opta, du 7 mars 2025 (sa référence R10), où l'équipe la plus basse est à 39,3 m et la suivante à 39,4 m. Même championnat, cinq semaines plus tôt : les deux fiches ne se contredisent pas, elles n'ont pas la même date.
- Limite : dans le football réel, cette mesure mêle le placement et le pressing. Aux étapes 1 et 2, seule la part due au placement apparaîtra. L'écart réel entre équipes (S7) ne peut donc pas servir d'ampleur attendue.

**C2. Bloc bas, terrain cédé.**
- Réglage : hauteur du bloc.
- Mesure : part des passes et des touches de balle adverses jouées dans le camp de l'équipe qui défend ; position moyenne du ballon quand l'adversaire l'a.
- Sens : plus le bloc est bas, plus l'adversaire joue haut et longtemps dans ce camp. C'est la seconde moitié de la vérité tactique du doc : « un bloc bas réduit la qualité des tirs concédés mais cède le terrain ».
- Source : **sens seulement.** Le sens découle de la définition même du bloc bas (S1) et d'une illustration : en Premier League 2024-25, la deuxième équipe la plus basse au départ de ses séquences était aussi la seule sous 40 % de possession, avec 39,6 % (S7, une seule équipe, style direct en plus du bloc bas). Aucune source lue n'isole l'effet.
- Sur « 39,6 », relu à la source à la reprise : la même page donne, pour la même équipe, 39,6 m de point de départ des séquences (voir C1) et 39,6 % de possession. Ce sont deux chiffres distincts qui tombent sur la même valeur, pas une confusion d'unité. La fiche statistiques donne 39,7 % : c'est le chiffre de l'article du 7 mars 2025 (sa référence R10), celui-ci est du 15 avril 2025.
- À ne pas confondre : la possession n'est pas la mesure de C2. La mesure est territoriale (où l'adversaire joue), la possession dit seulement qui a le ballon. La fiche statistiques range sous C2 la possession moyenne par équipe : c'est une illustration indirecte, la seule chiffrée qui ait été lue. Aucun chiffre réel n'a été lu pour la mesure territoriale elle-même.
- À savoir : en première division espagnole sur dix saisons, le nombre de touches de balle adverses dans chaque tiers était lié modérément aux buts encaissés (corrélations de 0,34 à 0,37 selon le tiers, S22). Céder le terrain a donc un prix dans le réel.

**C3. Bloc bas, tirs concédés de plus loin et plus encombrés.**
- Réglage : hauteur du bloc.
- Mesure, sans gardien ni buts : distance moyenne des tirs concédés ; nombre de défenseurs dans le cône entre le tireur et les poteaux au moment du tir ; part des tirs contrés par un défenseur.
- Sens : plus le bloc est bas, plus les tirs concédés partent de loin et plus il y a de défenseurs devant.
- Source : le modèle de buts attendus d'Opta retient parmi ses principaux facteurs la distance au but, l'angle, la vue dégagée du but selon la position des autres joueurs et la pression des défenseurs (S11). Les équipes ont une prise réelle sur la qualité des tirs qu'elles concèdent : la distance des tirs concédés se retrouve d'une saison à l'autre (R² de 0,48), et les tirs pris à moins de 10 yards font 40 % des buts pour 15 % des tirs (S14). Une équipe de Premier League avait en moyenne six défenseurs dans sa surface au moment d'un tir concédé dans la surface ; une autre contrait 42 % des occasions les plus dangereuses de ses adversaires (S13).
- **Les sources se contredisent sur la conclusion.** Driblab observe que des équipes qui défendent bas et luttent pour le maintien ne parviennent pas à empêcher les tirs nets, et qu'une valeur élevée par tir concédé n'est pas forcément liée au fait de défendre haut ou bas (S15). En Espagne sur dix saisons, la distance moyenne des tirs adverses n'avait « aucune relation directe » avec les buts encaissés (S22). StatsBomb attribue la faible qualité des tirs concédés par la meilleure défense de son échantillon à sa forme collective, pas au seul recul (S13).
- Lecture : le lien « bloc bas, tirs de plus loin et plus de corps devant » est mécanique et sourcé. Le lien « bloc bas, tirs concédés de moindre qualité » dépend de la qualité des défenseurs et n'est pas établi comme règle : sens seulement, et uniquement à joueurs égaux.

**C4. Bloc compact, moins de passes entre les lignes.**
- Réglage : compacité.
- Mesure : nombre de passes adverses reçues entre la ligne défensive et la ligne du milieu ; part des passes adverses jouées latéralement ou en retrait ; réussite des passes adverses jouées vers l'intérieur du bloc.
- Sens : plus le bloc est compact, moins l'adversaire trouve de joueurs entre les lignes, et plus il joue autour ou en arrière.
- Source : la FIFA décrit l'intention du bloc médian compact : forcer l'adversaire sur les côtés ou en retrait ; elle oppose un bloc très compact que l'adversaire n'a pas réussi à traverser à un bloc moins compact qui a concédé de l'espace entre ses lignes (S1, exemples de matchs, sans chiffre). L'UEFA : fermer les angles a forcé l'adversaire à jouer en retrait ; « It is very important to block the lines » (S4). Mécanisme confirmé par les modèles de réussite des passes : sur 840 386 passes de Bundesliga, la distance entre le receveur et l'adversaire le plus proche est le deuxième facteur le plus influent, et environ 3,12 % des passes sont bloquées sur leur trajectoire (S16) ; le modèle de StatsBomb compte les défenseurs proches de la ligne de passe et du receveur (S17).
- **Ampleur contestée.** Sur 153 matchs de Bundesliga, la compacité de l'équipe entière ne différait presque pas entre les défenses réussies et ratées ; seule comptait la compacité des cinq défenseurs les plus proches du ballon, avec un effet faible (S21, résumé seul, tronqué). À l'inverse, au Brésil, une équipe qui défend occupait plus de surface au moment où elle concédait un tir qu'au moment où elle réussissait un tacle (S18, résumé seul).
- Lecture : le sens est sourcé pour « où passe le ballon adverse ». Il ne l'est pas pour « une équipe compacte défend mieux ».

**C5. Bloc étroit, jeu adverse par les couloirs.**
- Réglage : largeur du bloc dans les photos sans ballon.
- Mesure : part des passes adverses jouées ou reçues dans les deux couloirs extérieurs ; nombre de centres adverses tentés.
- Sens : plus le bloc est étroit, plus l'adversaire passe par les côtés et tente de centres.
- Source : à l'Euro 2016, le panel technique relie la hausse des centres (26,16 par match en 2012, 40,76 en 2016) à des défenses étroites et bien organisées qu'il fallait contourner (S5). À la Coupe du monde 2022, la FIFA relie l'usage des couloirs à des blocs médians plus fréquents, avec des latéraux très proches de leurs défenseurs centraux pour protéger l'intérieur ; l'axe étant fermé, les équipes attaquantes ont dû exploiter les zones larges (S2, S3).
- Limite : ce sont des tendances de tournoi et des avis d'experts, pas une mesure isolée ; le passage de 16 à 24 équipes entre les deux Euros change aussi l'échantillon. Aux étapes 1 et 2, on peut compter les centres tentés et le jeu dans les couloirs ; ce que deviennent ces centres dépend des appels au premier et au second poteau (étape 3) et des sorties du gardien (étape 7).

**C6. Jeu court ou long : la longueur des passes change la réussite, la longueur des séquences et la vitesse de progression.**
- Réglage : relance courte, longue ou mixte (consigne « Relance ») ; curseurs « longueur de passe » et « risque dans la passe » des rôles.
- Mesures : part de passes longues (Opta : au moins 32 m, hors centres et corners, S8, S9) ; taux de passes réussies ; nombre de passes par séquence ; durée des séquences ; vitesse de progression du ballon vers le but adverse, en mètres par seconde (« direct speed », S6, S25).
- Sens : jeu long, plus de passes longues, taux de réussite plus bas, moins de passes par séquence, séquences plus courtes, progression plus rapide. Jeu court, l'inverse.
- Source : « Long passes are harder to complete than short ones », posé comme une règle de base dans un article qui bâtit un modèle de réussite des passes sur 20 millions de passes dans le jeu ; l'article ne donne aucun taux de réussite par distance (S12, relu à la reprise). En descendant les divisions anglaises, la part de passes longues monte, la précision d'ensemble baisse nettement et la précision des passes longues baisse elle aussi (S10, constats sans chiffre par division, relu à la reprise). « Moins de réussite » repose donc sur ces deux sources, pour le sens et sans chiffre. Le taux de réussite des passes longues comparé à celui des passes courtes, équipe par équipe, n'a été lu dans aucune source : **à vérifier**. En Premier League 2024-25, l'équipe la plus patiente jouait 5,1 passes par séquence à 1,4 m/s, l'équipe la plus directe avançait à 2,1 m/s avec la plus faible possession (39,6 %) et le moins de passes réussies par match (S7). La part de passes longues allait de 6,0 % à 16,3 % selon l'équipe (S8). Plus on descend dans les divisions anglaises, plus la part de passes longues monte et plus la précision baisse (S10).
- Nuance : au début de la saison 2025-26, la Premier League jouait plus de longs ballons (99,7 par match contre 93,4) sans baisse visible de la précision d'ensemble, restée à 82,6 % (S9, 50 matchs seulement). Une précision basse n'est pas un défaut en soi (S10) : l'effet porte sur la mesure, pas sur le résultat du match.

**C7. Jeu court, plus de pertes de balle près de son but.**
- Réglage : relance courte ou longue.
- Mesure : nombre de pertes de balle à moins de 40 m de son propre but.
- Sens : jeu court, plus de pertes dans cette zone ; jeu long, pertes plus loin.
- Source : Opta, Premier League 2024-25 : les équipes qui jouent court perdent plus souvent le ballon à moins de 40 m de leur but que celles qui jouent long, avec des exceptions parmi les meilleures équipes (S8, une seule source).
- Limite : dans le réel, ces pertes sont en grande partie provoquées par le pressing adverse. Sans plan de pressing (étape 4), l'effet sera faible. À observer aux étapes 1 et 2, à juger à l'étape 4.

**C8. Jeu long, plus de duels aériens.**
- Réglage : relance longue ; passes lobées.
- Mesure : nombre de duels aériens par match.
- Sens : plus de passes longues, plus de duels aériens.
- Source : **sens seulement.** Aucune source lue ne donne ce lien ; l'article d'Opta sur les divisions anglaises n'en parle pas (S10).

**C9. Tirs de loin : la distance de tir se règle, et un tir lointain vaut moins.**
- Réglage : tirs de loin (consigne « Dernier tiers ») ; curseur « tir » du rôle.
- Mesure : distance moyenne des tirs tentés ; part des tirs pris hors de la surface.
- Sens : consigne active, plus de tirs, pris de plus loin.
- Source : la distance et l'angle sont en tête des facteurs du modèle de buts attendus (S11) ; les tirs pris à moins de 10 yards font 40 % des buts pour 15 % des tirs (S14).
- Limite : ce que valent ces tirs en buts dépend du gardien (étape 7). On mesure la position des tirs, pas leur conversion.

**C10. Tacles plus agressifs, plus de duels engagés.**
- Réglage : agressivité des tacles (consigne « Bloc ») ; « agressivité au duel » du rôle.
- Mesure : tacles tentés par match, part de tacles gagnés, défenseurs éliminés par un dribble, fautes si elles sont détectées.
- Sens : plus agressif, plus de tacles tentés, donc plus de ballons gagnés mais aussi plus de défenseurs éliminés et de fautes.
- Source : **sens seulement.** Aucune source lue. Les définitions du tacle et du duel sont dans S6.

### Les effets écartés, et l'étape qu'ils exigent

| Effet connu du football réel | Pourquoi il est hors de portée | Étape exigée |
|---|---|---|
| Une ligne haute concède plus de ballons dans son dos face à des attaquants rapides (vérité citée par le doc). Confirmé par la FIFA (S1 : le bloc haut expose l'espace derrière la ligne, surtout face à des attaquants rapides) et l'UEFA (S4 : les courses dans le dos sont la première menace) | Il faut des appels en profondeur et la passe dans la course | 3 |
| Le piège du hors-jeu | Il faut des appels à prendre au piège, et le hors-jeu | 3, plus le hors-jeu, que le doc ne rattache à aucune étape |
| Décrochages, présence entre les lignes, dédoublements | Ce sont des appels | 3 |
| Présence dans la surface, surcharge d'un côté, joueur isolé à l'opposé | Règles d'occupation et appels | 3 |
| Ce que valent les centres : occasions et buts sur centre (S2 : 45 buts sur centre à la Coupe du monde 2022 contre 25 en 2018) | Appels au premier et au second poteau, puis sorties du gardien | 3 et 7 |
| Le pressing récupère plus de ballons face à de faibles relanceurs (vérité citée par le doc) | Plan de pressing et déclencheurs | 4 |
| Intensité du pressing (passes adverses autorisées par action défensive) et récupérations hautes à moins de 40 m du but adverse (définitions dans S6) | Plan de pressing | 4 |
| Pressing contourné, bloc étiré | Plan de pressing | 4 |
| Contre-pressing à la perte du ballon | Fenêtre de transition | 4 |
| Contre-attaques et attaques directes ; nombre de joueurs projetés | Détection de la transition | 4 |
| Structure de sécurité : nombre de joueurs derrière le ballon et contres concédés | Elle ne se juge que sur les transitions adverses | 4 |
| Permutations, couverture d'un latéral monté, circuits, groupes de rotation, variante de photo selon le comportement adverse | Liens, circuits, rotations, reconnaissance du comportement adverse | 5 |
| Corners, coups francs, touches, six mètres, remises en jeu adverses, part des buts sur coups de pied arrêtés | Coups de pied arrêtés | 6 |
| Buts, taux de conversion des tirs, arrêts ; relance du gardien, gardien qui joue haut (S3 : à la Coupe du monde 2022, les gardiens jouaient en moyenne 1,3 m plus haut qu'en 2018) ; désorganisation après un changement tactique | Gardien et propagation des changements | 7 |

Également hors de portée, sans étape nommée par le doc : les effets de la fatigue, de l'intensité par période, de la confiance et de la familiarité tactique.

## Ce qui varie

- **Selon le niveau.** Plus on descend dans les divisions anglaises, plus la part de passes longues monte, plus leur précision baisse, et moins les équipes enchaînent de passes par séquence (S10).
- **Selon l'époque.** En Premier League, la part de passes longues est passée de 19,4 % en 2006-07 à 10,5 % en 2024-25 (S8), puis le jeu est redevenu plus direct au début de 2025-26 (S9). Le nombre de centres par match a augmenté de 56 % entre l'Euro 2012 et l'Euro 2016 (S5).
- **Selon la compétition.** À la Coupe du monde 2022, la part du temps sans ballon passée en bloc médian allait de 9 % à 38 % selon l'équipe (S1). Les dimensions d'un bloc relevées en sélection sur un tournoi court ne valent pas forcément pour un championnat de clubs.
- **Selon le score.** Une équipe menée est moins compacte et occupe plus de surface (S1) ; au Brésil, l'étirement de l'équipe était plus grand dans les défaites (S26, résumé seul). Toute mesure de forme doit donc être comparée à score égal.
- **Selon l'adversaire.** La même équipe joue plus large face à un adversaire faible que face à un adversaire fort (S20).
- **Selon le système.** Les équipes à quatre défenseurs étaient plus compactes que celles à cinq (S1).
- **Selon la qualité des joueurs.** Défendre bas ne suffit pas à dégrader les tirs concédés quand les défenseurs sont faibles (S15). Un effet tactique se compare à effectifs égaux.

## Ce que ça implique pour le jeu

Aucune valeur n'est proposée ici. Ce qui suit dit quoi comparer et dans quel sens, pour `recherche-statistiques` (fiche `recherche/statistiques/01-reperes-moteur-etapes-1-2.md`) puis pour la Conception (liste des tests des étapes 1 et 2).

1. **La méthode de comparaison.** Chaque effet se juge sur deux réglages opposés, tout le reste égal : mêmes effectifs, même adversaire, mêmes graines. Les sources montrent que le score, l'adversaire, le système et la qualité des joueurs déplacent les mêmes mesures : sans cette égalité, le sens d'un effet peut être masqué.
2. **Deux familles à ne pas confondre.** Les effets de forme (F1 à F3) prouvent que le moteur exécute le réglage. Les effets de conséquence (C1 à C10) prouvent que le réglage change le match. Une caricature réussit les premiers ; seuls les seconds répondent à l'objection du board (« reconnaître un bloc haut ou bas, les photos y suffisent »).
3. **Les candidats les plus solides**, parce que leur sens est sourcé et qu'ils ne dépendent ni du pressing ni du gardien : C1 (hauteur des récupérations), C4 (passes entre les lignes), C5 (jeu adverse par les couloirs), C6 (jeu court ou long, cinq mesures), C9 (distance des tirs). Pour C6, la mesure « réussite des passes » tient sans le tableau retiré (S24) : elle repose sur S12 et S10, pour le sens seulement. Ont aussi un sens sourcé : F3, sur des sources minces, C3 en partie et C7, qui attend l'étape 4 ; cela fait huit effets à sens sourcé. F1 et F2 n'en font pas partie : ils ont une mesure sourcée, pas un sens. Les sources montrent que la hauteur de la ligne et les dimensions du bloc se mesurent dans le réel ; qu'un réglage plus haut ou plus compact les déplace tient à la définition du réglage, et c'est justement ce que leur test doit montrer.
4. **La vérité du doc sur le bloc bas** (« réduit la qualité des tirs concédés mais cède le terrain ») est la seule des trois citées qui soit décidable à ces étapes. Elle doit être découpée : « tirs concédés de plus loin et plus encombrés » (C3, sourcé), « terrain cédé » (C2, sens seulement). La « qualité » se mesure par la géométrie du tir (distance, angle, défenseurs dans le cône), jamais par les buts.
5. **Les effets à observer sans les juger** avant une étape ultérieure : C7 (pertes près de son but, étape 4), le devenir des centres de C5 (étapes 3 et 7), la conversion des tirs de C3 et C9 (étape 7).
6. **Les mesures à prévoir dans le journal d'événements**, pour que ces effets soient calculables : position de chaque joueur à chaque passe et à chaque tir ; lieu de départ et d'arrivée de chaque passe ; lieu et cause de chaque changement de possession ; type de duel. C'est un besoin à transmettre à la Technique, pas une décision de cette fiche.
7. **Le vocabulaire des mesures**, tel que les passionnés le connaissent : hauteur de la ligne défensive, longueur et largeur du bloc, hauteur moyenne des récupérations, passes entre les lignes, part de passes longues, passes par séquence, vitesse de progression. Les noms de sources et d'équipes restent dans cette fiche.

## Ce qu'on n'a pas pu établir

- **L'ampleur de chaque effet.** Aucune source lue n'isole l'effet d'un seul réglage, toutes choses égales. Les écarts entre équipes réelles mêlent le réglage, les joueurs, le pressing et le score. Tous les effets de cette fiche sont donc à prendre pour leur sens.
- **Bloc bas et terrain cédé (C2), jeu long et duels aériens (C8), agressivité et tacles ou fautes (C10)** : aucune source lue ne les mesure. Sens seulement.
- **Bloc bas et qualité des tirs concédés** : sources partagées (S13 et S14 d'un côté, S15 et S22 de l'autre).
- **Compacité et réussite défensive** : sources partagées (S1 et S4 d'un côté, S21 de l'autre).
- **Trois études n'ont été lues que par leur résumé** : S18, S21 (tronqué) et S26. Leur texte complet est à lire avant d'en tirer un chiffre.
- **Deux sources n'ont pas pu être ouvertes** et ne sont pas citées comme lues : une étude de l'université du Lancashire sur la forme des équipes avec et sans ballon (accès refusé par le site) et un article de StatsBomb sur les longs ballons (redirection non suivie). À vérifier.
- **Le taux de réussite des passes longues comparé à celui des passes courtes, équipe par équipe** : aucune source lue, **à vérifier**. La première version de cette fiche citait sous la référence S24 un tableau de FBref (passes par équipe, cinq grands championnats 2023-24). Il n'avait été ouvert que sur une adresse miroir du site (aws.fbref.com), jamais à son adresse d'origine, qui a refusé l'accès à `recherche-statistiques` : une page lue sur une adresse miroir n'est pas une source lue. La référence et ses chiffres ont été retirés de cette fiche, qui s'accorde ainsi avec la fiche statistiques (« à vérifier », non repris).
- **Aucune mesure de largeur ou de longueur d'équipe avec et sans ballon sur un grand échantillon de matchs professionnels à onze** n'a été lue en texte intégral : F3 repose sur un résumé (S18), une étude en jeux réduits (S19) et une étude sur une seule équipe (S20).
- **Lecture par outil.** Les pages ont été ouvertes et lues par un outil de consultation qui en rend le contenu. Chaque lien du tableau des sources est l'adresse donnée à l'outil : le site d'origine, sauf S18 et S21 (notices de bibliothèque, résumé seul) et S19 et S20 (archive publique PMC). L'outil rend parfois une copie qu'il a enregistrée de cette même adresse quelques jours ou quelques mois plus tôt, et le signale : à la reprise, c'était le cas de S10. Ce n'est pas une adresse miroir, mais ce n'est pas non plus une lecture à l'œil. Les citations exactes et les chiffres sont à relire à la source avant de servir de seuil.
- **Ce que le doc ne dit pas**, et dont dépend la liste : à quelle étape arrivent la couverture, l'alignement de la ligne et le marquage ; si les consignes collectives (hauteur du bloc, compacité, relance, tirs de loin, agressivité) sont branchées dès les étapes 1 et 2 ou si seules les photos et les curseurs de rôle le sont ; à quelle étape arrivent le hors-jeu et les fautes. Ces points sont à valider par Raphaël.
