# Liste fermée des principes de l'étape 2 (défense, et tir quand il touche la défense)

SOURCE : chapitre 7 du doc (moteur de match) ; décision du board du 2026-12-13, propositions P16 et P9 (`memoire/decisions/2026-12-13-methode-etape-2.md`) ; inventaire de `recherche/tactique/04-proteger-l-axe.md` ; diagnostic du match 42 (`memoire/seances/2026-12-13-defense-de-l-axe/diagnostic-ceo.md`). Les règles citées (R…) sont celles de `specs/moteur-de-match/01-etapes-1-2.md`.

À QUOI SERT CE FICHIER : c'est le registre de ce que la défense du moteur doit savoir faire avant qu'on règle le moindre chiffre (étape 2.6). Une ligne = un geste de vrai joueur, sa source, la règle qui le porte, la tâche qui le code, et la scène où Raphaël le voit. Écrit le 2026-12-13 par `design-tactique`. Aucun code, aucune règle nouvelle ici.

## Comment lire le tableau

- **Liste fermée** : une fois validée par Raphaël, on n'ajoute un principe que par une ligne explicite, datée, dans la section « Ajouts » en bas.
- **Source et fiabilité** : le fichier de `recherche/` et la référence dans ce fichier (G1, D4…). « Bonne », « moyenne », « faible » : le jugement de la fiche de recherche, recopié. « Sans source » veut dire qu'aucune page lue ne le dit.
- **État**, quatre valeurs seulement :
  - *codé* : le moteur le fait aujourd'hui ;
  - *spécifié* : la règle est écrite, le code ne l'est pas ;
  - *à spécifier* : le comportement réel est connu, la règle reste à écrire ;
  - *à rechercher* : la Recherche doit d'abord dire ce que fait le vrai joueur (fiche `recherche/tactique/05-jeu-de-tete-tacle-compensation.md`, en cours).
- **Scène** : ce qu'on lance et ce qu'on doit voir. « À créer » : la scène n'existe pas encore.
- Aucune ligne ne vise un chiffre. Les nombres du match 42 cités ici sont des signaux, jamais des cibles.

## Le tableau

| N° | Principe | Ce que fait le vrai joueur | Source et fiabilité | Règle(s) | Tâche | Ce qu'on doit voir à l'écran | État |
|---|---|---|---|---|---|---|---|
| 1 | Un seul défenseur sort sur le porteur | Le plus proche va au ballon ; les autres ne se jettent pas tous dessus | `tactique/02`, D1, D4 ; bonne | R75 | 2.2a | `./simu situation s29 --graine 1` : un seul défenseur sort ; variante à 15 m : personne ne sort | codé |
| 2 | Cadrer, presser ou couper une passe | Celui qui sort choisit : se tenir devant le porteur, courir sur lui, ou se mettre sur sa ligne de passe | `tactique/02`, D1, D6, D8 ; bonne pour les rôles | R76 | 2.2a | `s30` : au cran 1 il reste à 2 m, au cran 5 il court sur le porteur ; variante (b) : il se met sur la ligne de passe | codé |
| 3 | Tenir la ligne | La ligne défensive avance et recule d'un seul tenant | `tactique/04`, G5 ; `tactique/01`, F2 ; bonne pour le sens | R77 (avec R23, R24) | 2.2b | `s36` : les quatre défenseurs sont à la même hauteur | codé |
| 4 | Coulisser avec le ballon | Quand le ballon change de côté, tout le bloc se décale vers lui | `tactique/01` (« when the ball moves, the team moves ») ; `tactique/02`, D5 ; sens seulement, aucune mesure | R21 (les photos de placement) | étape 1 | `s04`, calque des zones : le bloc suit le ballon d'un côté à l'autre | codé |
| 5 | Marquer côté but | Le défenseur se tient près de son adversaire, entre lui et le but | `tactique/02`, D5 ; `tactique/04`, G4 ; moyenne | R78 | 2.2b | `s37` : au cran 5 le milieu se rapproche de l'attaquant, côté but ; au cran 1 il reste à sa place | codé |
| 6 | Couvrir le partenaire qui sort | Un second défenseur se rapproche de la place laissée par celui qui sort | `tactique/04`, G3, G1 ; `tactique/02`, D1, D2, D4 ; bonne | R79 | 2.2b | `s38` : le voisin glisse à mi-chemin vers la place quittée | codé |
| 7 | Équilibrer | Les joueurs loin du ballon gardent leur place et protègent l'espace ; ils ne suivent pas tous le ballon | `tactique/04`, G3 ; `tactique/02`, D1 ; bonne | Pas de règle propre : c'est le placement de base (R21), et R75 (« le bloc reste en place ») | étape 1 et 2.2a | `s38` : hors du sortant et du couvreur, personne ne quitte sa place. À confirmer à l'œil sur un match | codé |
| 8 | Intercepter une passe, et l'anticiper | Un défenseur part vers une passe après l'avoir vue partir, s'il peut y arriver à temps. **Changé par Raphaël le 2026-12-13** : quand la passe est évidente (le porteur montre tout ce qu'il va faire) ou, plus rarement, sur une simple intuition, il peut partir avant la passe pour l'intercepter ; les meilleurs défenseurs se trompent moins dans leur anticipation | `tactique/03` ; temps de réaction 0,65 à 0,75 s, probable ; anticipation : `tactique/07` (H1, H2, H3, H6) : établi pour « les meilleurs se trompent moins », probable pour les signes (tête levée, pied en arrière : un défenseur cité), mesuré jusqu'à 80 à 160 ms avant la frappe seulement ; fréquence et coût d'une erreur : sans source | R57 (réaction) ; R104, R105 (anticipation) | étape 1, puis 2.2e ; anticipation : tâche « 2.2i » proposée, après la fiche 2.2g + 2.2h et après l'axe | `s22` : une interception écrit une ligne `possession`, issue `interception` ; anticipation : `s55` (à créer) : sur une passe évidente, le défenseur part une image avant le ballon, motif `anticipation`, et coupe ; `s56` (à créer), cent graines : le défenseur faible part parfois alors que le porteur ne passe pas, le fort jamais | codé (réaction) ; spécifié (anticipation) |
| 9 | Contrer un tir | Un défenseur placé sur la trajectoire arrête le tir avec son corps | `statistiques/01` (définition du tir contré) ; `tactique/04`, G7 ; faible pour la fréquence | R55 | étape 1 | `s17` : le tir est arrêté par le défenseur placé devant. Signal du match 42 : 1 tir contré sur 155, parce que personne n'est sur la ligne (lignes 10 à 14) | codé |
| 10 | Se placer côté but | Celui qui sort se tient entre le porteur et le but, pas à côté de lui | `tactique/04`, G1, G2 ; moyenne | R98 (et « cadrer » de R76) | axe | `s49` : le défenseur vient se poser entre le porteur et le but, dans le triangle porteur-poteaux | spécifié |
| 11 | Orienter le porteur vers l'extérieur | Il se tient un peu à l'intérieur, pour laisser le couloir et fermer l'axe | `tactique/04`, G2 ; `tactique/02`, D8 ; moyenne | R98 (décalage vers l'intérieur) ; l'effet sur le porteur passe par R44 (il conduit là où c'est ouvert) | axe | `s49` pour le placement. **Scène à créer** : même scène, porteur libre de bouger : il part vers la touche, pas vers l'axe. Si on ne le voit pas, une ligne est ajoutée ici | spécifié |
| 12 | Se resserrer devant le but | Ballon près de la surface, les joueurs des côtés rentrent vers la ligne ballon-but | `tactique/04`, G1, G5 ; bonne pour le sens, ampleur sans source | R97, R99 | axe | `s50` : les deux centraux partent de 7 m de l'axe et sont d'abord ramenés à 4,9 m | spécifié |
| 13 | Fermer l'angle de tir | Les défenseurs proches de la ligne de tir viennent s'y mettre : le tireur voit des corps devant le but | `tactique/04` : déduit de G2 et G6, écrit dans aucune source ; faible à moyenne | R100 | axe | `s50` : les deux centraux se posent côte à côte entre le porteur et le but ; variante `sans-axe` : ils restent sur les côtés. Puis `./simu rejouer --graine 42`, case « Cône du tir » | spécifié |
| 14 | Couvrir côté but près de la surface | Le couvreur se place derrière celui qui sort, sur la ligne ballon-but | `tactique/04`, G3 ; bonne pour le rôle, distance sans source | R101 | axe | `s51` : porteur, sortant et couvreur sont presque alignés vers le but | spécifié |
| 15 | Compenser un partenaire battu en duel | Le plus proche vient fermer, un autre prend sa place | `tactique/04`, G1 ; moyenne | R75 (c) et R101, sans règle nouvelle | axe, vérifiable après 2.3a-b | `s52` (à créer quand les duels sont codés) : le couvreur sort à son tour, un troisième couvre | spécifié |
| 16 | Duel au sol | Tacle contre dribble : le ballon est gagné, ou le défenseur est passé | `statistiques/03` ; fréquences « à vérifier » | R81, R83, R84 | 2.3a-b | `s31` sur vingt graines : ballon gagné, défenseur éliminé, plus rarement faute | spécifié |
| 17 | Faute | Un tacle peut faire faute, plus souvent de dos ou quand il est agressif ; coup franc | `statistiques/03` ; « à vérifier » | R82, R65 | 2.3a-b | `s34` : faute, ballon arrêté, coup franc ; `s32` : plus de fautes en taclant de dos | spécifié |
| 18 | Tenter un tacle | Le défenseur ne tacle que s'il est à portée et s'il estime avoir sa chance ; plus tôt s'il est agressif | `tactique/04`, G2 ; `statistiques/03` | R80 | 2.3c | `s32` : cran 1, aucun tacle ; cran 5, il tacle | spécifié |
| 19 | Dribbler un défenseur | Le porteur tente de passer le défenseur qui est devant lui | Chapitre 7 du doc ; pas de fiche de recherche propre | R47 | 2.3c | `s33` : le porteur passe le plus souvent un défenseur plus faible, jamais de faute | spécifié |
| 20 | Retarder avant de tacler | Il freine, reste en équilibre et attend le soutien ; le tacle est le dernier recours, surtout s'il est seul | `tactique/05`, T1, T2, T3 ; `tactique/04`, G2, G3 ; moyenne pour la touche lourde, faible pour la couverture et le dernier défenseur | R102 (condition ajoutée à R80) : il ne tacle que couvert par un partenaire, ou s'il est le dernier défenseur. La touche lourde n'est pas écrite : le ballon ne quitte pas le pied du porteur dans le moteur ; le contrôle raté est déjà traité (R57, R76) | 2.3c | `s53` (à créer) : avec un partenaire loin derrière lui, le défenseur vient au porteur et ne tacle pas ; variante `couvert` (partenaire à moins de 8 m) : il tacle ; variante `dernier` (personne derrière) : il tacle | spécifié |
| 21 | Le défenseur battu revient côté but | Passé par le porteur, il se retourne et court se replacer entre le ballon et son but | `tactique/04`, G1 (« get back goal-side ») ; `tactique/05`, C1 (« sprint back ») ; `tactique/02`, D4 ; moyenne pour le sens, faible à moyenne pour la course | R103 (suite de R84) : après sa seconde d'arrêt, il court, et sa cible est ramenée 2 m derrière le ballon, jusqu'à ce que celui qui l'a battu n'ait plus le ballon | après 2.3c | `s54` (à créer) : le défenseur battu court se poser derrière le ballon, motif `retour` ; variante `sans-retour` : il trottine et reste plus haut que le ballon | spécifié |
| 22 | Compenser un partenaire battu sans duel | Battu par une passe, un appel ou pris de vitesse : qui prend sa place, comment la ligne se reforme | `tactique/04`, G1 ; seuil sans source. **Fiche 05 en cours** | Aucune (renvoyé sous R101) | après l'axe | **Scène à créer**, quand la règle existera | à rechercher |
| 23 | Duel aérien | Sur un ballon haut, un joueur de chaque équipe saute ; le plus grand et le mieux placé gagne plus souvent | `statistiques/03` (48 à 52 % gagnés par équipe, « à vérifier »). **Fiche 05 en cours** : qui y va | R85 (écrite avant la recherche, à relire après) | 2.4 | `s35` : le joueur de 190 cm gagne environ quatre duels sur cinq contre celui de 170 cm | à rechercher |
| 24 | Jouer de la tête : dégager ou remettre | Le défenseur dégage loin de son but ou remet à un partenaire, selon l'endroit | **Fiche 05 en cours** ; rien dans les fiches 01 à 04 | R86 (la tête va toujours vers le partenaire le plus proche : à relire après la recherche) | 2.4 | `s35` : après le duel, le ballon part vers un partenaire. **Scène à créer** pour la tête défensive devant son but | à rechercher |
| 25 | Le second ballon | Pendant le duel aérien, les autres se placent autour pour le ballon qui retombe | **Fiche 05 en cours** | Aucune (après une tête, R57 envoie un joueur par équipe) | 2.4 | **Scène à créer** | à rechercher |
| 26 | Tirer de loin | Une part des tirs part de l'extérieur de la surface (quand et pourquoi : non trouvé) | `statistiques/01`, C9 ; `tactique/04`, G9 (8,3 tirs par match hors de la surface, une ligue, une saison) ; établi pour ce cadre | R40, R41 : le tir est permis jusqu'à 35 m, mais sur le match 42 les 155 tirs partent tous de la surface | diagnostic après l'axe, sans code | `s18` (la consigne « tirs de loin »). **À regarder après l'axe** sur le match 42 : un porteur cadré devant une surface fermée tire-t-il de loin ? Si non, la règle est à écrire | à spécifier |
| 27 | Précision du tir | Un tir part moins droit sous pression ; une part seulement des tirs est cadrée | `statistiques/01`, indicateur 4 (35 à 41 % de tirs cadrés) ; établi | R42, R54, R56 | étape 1 ; l'écart relevé (65 % de tirs cadrés) est un chiffre de lot : étape 2.6 | `s42` : le même tir, sous pression, part plus loin du point visé | codé |

**Le compte** (mis à jour le 2026-12-13, après la fiche 05 et l'écriture de R102 et R103) : 27 principes. 10 codés (1 à 9, 27), 12 spécifiés (10 à 21), 1 à spécifier (26), 4 à rechercher (22 à 25).

## Vérification demandée sur les duels, le tacle et la faute (R80 à R84)

Ces règles sont écrites. Relues contre les fiches `tactique/02`, `tactique/04` et `statistiques/03`, il leur manque deux principes réels, mis dans le tableau :
- **ligne 20, retarder avant de tacler** : R80 fait tacler dès que le défenseur est à 1,5 m et croit en sa chance ; elle ne regarde ni s'il est seul, ni s'il est le dernier défenseur. Les sources disent l'inverse d'un défenseur seul : il retarde.
- **ligne 21, le retour côté but du défenseur battu** : R84 dit seulement qu'il ne bouge plus pendant une seconde.

*Suite du 2026-12-13* : les deux sont écrits, R102 (ligne 20) et R103 (ligne 21), dans `01-etapes-1-2.md`, après R101 ; leurs valeurs sans source sont aux points 58 à 63 de ce fichier-là.

Rien d'autre ne manque à ce niveau : l'angle du tacle (de face, de côté, de dos), l'agressivité et le délai entre deux duels sont déjà dans R80 à R84. L'avantage et les cartons sont écartés par R82 jusqu'à une étape suivante : ce sont des règles d'arbitrage, pas des principes de défense.

## Ce qui n'est pas dans la liste, et pourquoi

- **Le plan de pressing et ses déclencheurs** : étape 4 (R76).
- **Le gardien** (placement, sorties, arrêts) : étape 6 ; il reste provisoire. Il pèse sur les buts du match 42 (54 buts pour 100 tirs cadrés) : à ne pas attendre de la défense.
- **Les coups de pied arrêtés et le mur** : plus tard. Seul le placement du bloc pendant un coup franc près du but est traité (R97, point 57).
- **Le tireur qui vise à côté des défenseurs** (R42 ne regarde que le gardien) : sans source, signalé, non ajouté.
- **Répartir les marquages** (deux défenseurs sur le même attaquant) : étape 4 (précision sous R78).

## Ordre de travail proposé

Le board a mis l'axe en premier, avec un point d'arrêt à l'œil. La suite proposée garde les numéros de tâche du suivi.

1. **L'axe** (lignes 10 à 14, et la part simple de 15), après la fiche 2.2g + 2.2h. Point d'arrêt : sur le match 42, case « Cône du tir », des défenseurs sont-ils entre le tireur et le but ? Oui ou non, sans seuil de buts.
2. **Regard sur le tir de loin** (ligne 26), sur ce même match, sans code : l'axe fermé fait-il apparaître des tirs de l'extérieur ? La réponse dit si une règle est à écrire.
3. **2.3a-b, duel au sol et faute** (lignes 16, 17). La scène `s52` devient possible : elle vérifie la ligne 15.
4. **Spécification des lignes 20 et 21** (retarder, retour côté but), dès que la fiche 05 est rendue ; puis **2.3c, tacler et dribbler** (lignes 18, 19, 20), codée avec « retarder » dedans, pour ne pas coder un tacle qu'il faudrait défaire.
5. **Lignes 21 et 22** (le défenseur battu, avec ou sans duel) : une tâche à part, après 2.3c.
6. **2.4, jeu de tête** (lignes 23 à 25), après relecture de R85 et R86 contre la fiche 05.
7. **2.6** : tous les chiffres, dont la part de tirs cadrés (ligne 27).

Après chaque numéro : les scènes de la ligne rejouées, un relevé noté sur le match 42 (jamais visé), et la fiche de Raphaël.

## Critères d'acceptation

Ce que Raphaël peut constater lui-même :
- chaque ligne à l'état « codé » a une scène qu'il lance par `./simu situation <nom> --graine 1`, et il y voit ce que dit la colonne « Ce qu'on doit voir » ;
- aucune tâche de code de l'étape 2 ne démarre sur un principe absent de ce tableau ;
- quand une tâche est finie, l'état de sa ligne passe à « codé » dans ce fichier, le même jour.

## Ajouts après validation

- **2026-12-13, Raphaël** : liste validée, avec un seul changement, la ligne 8. Le défenseur peut anticiper une passe évidente (ou, plus rarement, sur intuition) au lieu d'attendre de la voir partir ; les meilleurs se trompent moins. Le délai de 0,7 s reste la réaction à une passe non anticipée ; l'anticipation est un geste en plus, à rechercher (signes qui annoncent une passe, part d'anticipations ratées) puis à spécifier.
- **2026-12-13, `design-tactique`** : l'anticipation de la ligne 8 est écrite, R104 et R105 dans `01-etapes-1-2.md` (après R103), sur la fiche `recherche/tactique/07-anticiper-la-passe.md`. État de la ligne 8 : « codé (réaction) ; spécifié (anticipation) ». Le compte du tableau ne change pas (la ligne 8 reste comptée parmi les codées, pour sa part « réaction »). Valeurs sans source : points 64 à 70 de ce fichier-là. Ordre de travail proposé : une tâche « 2.2i », après la fiche de Raphaël sur 2.2g + 2.2h et après l'axe (numéro 1 de l'ordre ci-dessus), avant 2.3a-b.

## À VALIDER PAR RAPHAËL

1. **La liste elle-même** : ces 27 lignes sont-elles les principes de défense de l'étape 2 ? Une fois validée, tout ajout passe par une ligne datée dans « Ajouts après validation ».
2. **L'ordre de travail** ci-dessus, en particulier le point 4 : attendre la fiche 05 et écrire « retarder » avant de coder le tacle (2.3c). *Autre choix* : coder 2.3c tel qu'écrit, puis ajouter « retarder » ensuite.
3. **Ligne 21, le retour côté but du défenseur battu** : c'est un ajout de `design-tactique`, absent de l'inventaire de la Recherche. *Proposition* : le garder. *Autre choix* : le laisser au placement de base.
4. **Ligne 26, tirer de loin** : *proposition* : ne rien écrire avant d'avoir regardé le match 42 avec l'axe fermé. *Autre choix* : faire lire la règle du tir tout de suite par la Technique.
5. **Ligne 27, précision du tir** : *proposition* : la classer « chiffre de lot », donc 2.6, selon la phrase de frontière validée le 13. *Autre choix* : la traiter avant, comme un défaut.
6. **Lignes 7 et 11** : aucune règle propre ne les porte (l'équilibre vient du placement de base, l'effet « vers l'extérieur » vient de la conduite du porteur). *Proposition* : les garder dans la liste et les vérifier à l'œil ; si on ne les voit pas, écrire une règle.
7. **Lignes 19 et 26** : aucune source de la Recherche ne décrit quand un vrai joueur dribble, ni quand il tire de loin plutôt que de passer. *Proposition* : le demander à la Recherche avant 2.3c.
