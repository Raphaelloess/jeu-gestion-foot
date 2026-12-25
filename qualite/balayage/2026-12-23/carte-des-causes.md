# Carte des causes (2026-12-23/24)

Chiffres par équipe et par match, 10 graines (1 à 10), mêmes graines partout. Ce sont des signaux, jamais des cibles.
Colonne « candidate retire X » : la configuration candidate (15 lots) privée du lot X (plan tous-sauf-un).

| Candidate retire | tirs | cadrés | buts | penaltys | fautes | passes |
|---|---|---|---|---|---|---|
| (rien : candidate) | 33,0 | 17,2 | 9,4 | 3,0 | 10,2 | 427 |
| lot-15 | 28,4 | 11,2 | 6,1 | 0,0 | 10,2 | 397 |
| lot-14b | 36,0 | 26,8 | 16,1 | 1,6 | 9,7 | 412 |
| lot-14 | 38,8 | 20,1 | 12,3 | 3,9 | 9,8 | 458 |
| lot-13 | 37,1 | 18,3 | 11,3 | 2,6 | 10,2 | 454 |
| lot-12 | 44,1 | 18,8 | 5,5 | 2,0 | 9,2 | 405 |
| jeu-ouvert | 33,3 | 15,6 | 9,2 | 2,4 | 7,7 | 318 |
| contacts-et-duels | 28,8 | 14,0 | 7,3 | 1,9 | 7,3 | 407 |
| corrections-du-diagnostic | 26,0 | 12,2 | 5,5 | 1,9 | 9,6 | 439 |
| defense-collective | 25,6 | 17,3 | 11,3 | 3,8 | 17,4 | 404 |
| pressing-sur-la-passe | 36,0 | 19,6 | 9,8 | 2,7 | 9,1 | 419 |
| valeur-de-la-possession | 37,0 | 17,1 | 8,8 | 2,4 | 6,7 | 804 |
| valeur-du-jeu | 35,0 | 17,2 | 8,0 | 2,4 | 4,7 | 758 |
| fermeture, sortir-ou-tenir | 33,0 | 17,2 | 9,4 | 3,0 | 10,2 | 427 |

(fermeture et sortir-ou-tenir sont allumés par defense-collective : les retirer seuls ne change rien. tir-et-gardien retiré : refusé par le moteur, R140 en dépend.)

## Lectures (hypothèses à vérifier, pas des verdicts)

1. **Penaltys** : seuls, le lot 15 en produit 0 ; avec le candidat 3,0. Ils naissent donc de l'interaction du lot 15 (qui rend le penalty possible) avec les lots qui amènent des dribbles et des contacts dans la surface (contacts-et-duels, jeu-ouvert, lot 14). Entonnoir candidate (6 graines) : 4,3 dribbles dans la surface par équipe et par match pour 3,0 penaltys. Les fautes totales ne bougent pas (10,2) quand on retire le lot 15 : la détection des fautes n'est pas en cause, c'est le nombre de duels de dribble dans la surface.
2. **Buts** : le lot 14b (calibration de précision) divise les cadrés par 1,6 et les buts par 1,7 ; les lots 12 et 13 se compensent (lot 12 : +3,9 buts, moins de tirs). Les buts ne se corrigent pas par un lot seul.
3. **Tirs** : les corrections du diagnostic et la défense collective retirent 7 tirs chacune ; la valeur de la possession retire des tirs sans changer les buts (R164 change la façon de tirer, pas le nombre de buts).
4. **Corners** : 1,1 par équipe, avec 1,4 centre : le manque de corners vient du manque de centres.
5. **Entonnoir** : 23,5 tirs sur 32,2 (73 %) partent de la surface, 13,5 dribbles par équipe dont 4,3 dans la surface.

## Reclassement des 6 lots restants (proposition)

1. Dribbles et contacts dans la surface (penaltys) : décision du porteur dans la surface, source à chercher (taux réel de penalty par dribble dans la surface).
2. Centres et corners : pourquoi 1,4 centre par équipe contre un nombre réel bien plus grand (source à chercher).
3. Défense de la surface et du tir (lot 16, spec seule, non fusionné).
4. Valeur du ballon gardé et circulation 7/8.
5. Où va le ballon quand on défend (dégagements).
6. Cartons et ablation des cadrés.

Indépendants et parallélisables (zones et règles différentes) : 1 et 2 ; 6 (cartons). Liés entre eux : 3, 4 et 5 touchent tous aux tirs et se compensent déjà (lots 12/13) : en série, avec une mesure après chacun.

## Correction du 2026-12-24 : d'où viennent les penaltys (candidate, 6 graines, par équipe et par match)

- Fautes : 9,6, dont **3,2 dans une surface (33 %)** ; penaltys : 3,0. Réel : environ 1 à 1,5 % des fautes sifflées sont des penaltys (0,28 à 0,34 penalty par match pour 22 à 28 fautes, `recherche/statistiques/05-reperes-fiche-d-arret.md`).
- Dribbles : 13,5 (réel 15,7 à 18,8, plausible), dont 4,3 dans la surface ; fautes sur ces dribbles dans la surface : **0,9 seulement**. L'hypothèse du matin (les dribbles font les penaltys) est donc **fausse pour les deux tiers** : environ 2,2 penaltys sur 3 viennent de tacles (ou autres duels) des défenseurs dans leur surface.
- Piste dans le code : R80 (`TaclerEtDribbler.cs`, `TacleSelonR80`) décide le tacle sans regarder si le défenseur est dans sa surface ; R184 (lot jeu ouvert) fait tacler le dernier défenseur sans seuil. Retirer jeu-ouvert fait passer les penaltys de 3,0 à 2,4.
- Comportement réel à reproduire (source encore à établir par la Recherche) : le défenseur dans sa surface évite le tacle risqué et temporise, car la faute coûte un penalty. Une recherche web rapide n'a rien donné d'exploitable : à confier à la Recherche football avant tout code.

## Centres et corners : où ça se joue (2026-12-24, candidate, graine 1, trace `--notes-du-porteur`)

- 5 129 décisions du porteur dans le match ; **19 seulement offrent l'option « centre »** (il faut être à 20 m ou plus de l'axe et dans le dernier tiers) ; 1 centre choisi. Cause : le porteur est presque toujours dans l'axe (2 044 décisions à moins de 7 m de l'axe, 604 seulement à 21 m ou plus). Le défaut vient donc de la progression : le ballon ne va pas sur les côtés, la décision de centrer n'est pas en cause.
- Réel : 17,3 à 18,4 centres par équipe, 4,7 à 5,4 corners (FBref/Opta 2023-24).
- Suite : mesurer où les passes progressives arrivent (axe ou côtés) et lire les rôles d'ailier dans la tactique de base (cibles de placement) ; source à demander à la Recherche : part des attaques menées par les côtés.

## Penaltys règle par règle du lot jeu ouvert (2026-12-24, candidate, 6 graines, par équipe et par match)

Plan `jeu-ouvert` : la candidate avec les dix règles du lot jeu ouvert, puis chacune retirée (fichier `jeu-ouvert-par-regle.csv`). Référence (dix règles) : 32,2 tirs, 9,2 buts, 9,6 fautes, 3,2 fautes dans une surface, 3,0 penaltys.

| Règle retirée | tirs | buts | fautes | fautes en surface | penaltys |
|---|---|---|---|---|---|
| R181 le suivant sort | 30,6 | 7,8 | 6,9 | 2,2 | 1,9 |
| R179 appels dans la surface | 31,5 | 7,5 | 9,2 | 2,5 | 2,2 |
| R184 le dernier engage | 32,7 | 8,3 | 9,8 | 2,8 | 2,5 |
| R174 réception disputée | 29,4 | 9,2 | 11,3 | 4,5 | 4,2 |
| R182, R183 | identique à la référence : sans effet dans ce match |

Lecture (6 graines, bruit d'environ ±0,5 penalty) : R181 est la règle qui fait le plus de fautes et de penaltys (retirée : −1,1 penalty, −2,7 fautes) ; R179 et R184 y contribuent. À l'inverse R174 en retire. Ce sont des règles qui font **engager** un défenseur de plus ou plus tôt : plus de défenseurs au contact dans la surface, donc plus de fautes. Le correctif réel (rester debout, tacler en dernier recours, fiche 13) vise le choix de tacler dans sa surface ; il se code derrière un interrupteur éteint, avec ces mêmes mesures avant/après. Le brancher exige une règle nouvelle (nom dans la liste des règles des situations, ~130 fichiers de situations et plusieurs tests listent les règles du lot) : à faire proprement avec sa spécification.

## Défenseur prudent dans sa surface (2026-12-24, interrupteur `defenseur-prudent`, éteint par défaut ; 6 graines)

Règle (fiche recherche/tactique/13 : jockeying, tacle en dernier recours) : dans sa propre surface, le défenseur ne tacle que s'il est le dernier. Mesure avant → après, par équipe et par match, candidate :

| | tirs | cadrés | buts | fautes | fautes en surface | penaltys |
|---|---|---|---|---|---|---|
| avant | 32,2 | 16,3 | 9,2 | 9,6 | 3,2 | 3,0 |
| après | 35,6 | 20,8 | 16,9 | 9,0 | 2,7 | 2,3 |

Lecture : le comportement réel est reproduit, mais les penaltys baissent peu (3,0 → 2,3) et **les buts presque doublent** : sans tacle, le moteur ne sait pas défendre la surface autrement (pas de blocage de l'angle, pas de retardement efficace). Il reste 2,7 fautes en surface (tacles du dernier défenseur, duels aériens, 1,0 faute de dribble). Verdict : **ne pas allumer** ; c'est la preuve que la défense de la surface et du tir (lot 16, spec seule) vient avant, puis que ce comportement s'y ajoute. Le reste des penaltys vient de R181 et des tacles du dernier.

## Passes par couloir (2026-12-24, candidate, 6 graines, par équipe et par match)

Arrivée des passes : couloir axial (|y| ≤ 11,3 m, le tiers central de la largeur) ou ailes (les deux tiers latéraux).
- 435 passes : 323 vers l'axe, 113 vers les ailes (**26 % aux ailes**).
- Passes arrivant dans l'un des deux tiers d'extrémité (|x| > 17,5 m) : 249, dont 40 aux ailes (**16 %**).
- Repère réel (`recherche/statistiques/06-jeu-par-les-cotes.md`) : chances en jeu ouvert à peu près en tiers (centre 37 %, gauche 34 %, droite 30 %) ; entrée dans le dernier tiers par les ailes 63 à 75 %. **Ne se compare pas directement** (chances et entrées contre arrivées de passes, définitions de largeur différentes) : le signal est que presque rien n'arrive aux ailes dans les tiers d'extrémité (40 passes sur 249), cohérent avec 19 options de centre par match. Mesure à refaire avec la définition « entrée dans le dernier tiers du porteur » avant de toucher aux rôles d'ailier.

## Lot 16 codé et mesuré (2026-12-24 ; candidate, 6 graines, par équipe et par match)

R212 à R217 sont codées derrière six interrupteurs éteints (`InterrupteursDuLot16` ; `--lots lot-16` ou `r212-…` à `r217-…` de `./simu balayage`). Éteintes, le moteur redonne `6adb.4c65.52ef` (graine 42). Mesures : `lot-16.csv`, plan `lot-16` (candidate, lot 16 entier, chaque règle seule, lot 16 privé d'une règle). Le bruit de 6 graines est d'environ ±0,5 penalty et ±1,5 but.

| configuration | n | err | tirs | tirs_cadres | buts | fautes | fautes_surface | penaltys | corners | passes | secondes |
|---|---|---|---|---|---|---|---|---|---|---|---|
| candidate + R213 seule | 6 | 0 | 29.3 | 15.7 | 9.9 | 10.4 | 3.1 | 2.8 | 0.5 | 409.8 | 229.4 |
| candidate + CAND seule | 6 | 0 | 32.2 | 16.2 | 9.2 | 9.6 | 3.2 | 3.0 | 1.1 | 435.4 | 236.3 |
| candidate + R217 seule | 6 | 0 | 31.9 | 15.4 | 9.0 | 10.2 | 3.2 | 3.0 | 1.3 | 416.9 | 237.5 |
| lot 16 sans R214 | 6 | 0 | 34.2 | 19.8 | 14.2 | 8.8 | 2.4 | 2.1 | 0.8 | 423.2 | 256.9 |
| candidate + R214 seule | 6 | 0 | 32.3 | 16.7 | 9.6 | 10.8 | 4.4 | 3.4 | 1.0 | 431.0 | 150.6 |
| lot 16 sans R215 | 6 | 0 | 33.5 | 16.2 | 11.3 | 9.3 | 2.4 | 2.2 | 0.9 | 399.8 | 161.6 |
| lot 16 sans R212 | 6 | 0 | 31.9 | 16.4 | 9.5 | 10.3 | 3.3 | 3.2 | 0.7 | 401.5 | 137.5 |
| candidate + lot 16 (six règles) | 6 | 0 | 34.0 | 17.5 | 12.4 | 9.2 | 2.8 | 2.5 | 0.6 | 388.4 | 157.5 |
| candidate + R215 seule | 6 | 0 | 35.2 | 17.3 | 8.5 | 9.8 | 3.8 | 3.7 | 0.9 | 438.1 | 132.9 |
| lot 16 sans R216 | 6 | 0 | 30.4 | 16.8 | 12.0 | 9.0 | 1.8 | 1.8 | 0.8 | 401.8 | 145.1 |
| lot 16 sans R213 | 6 | 0 | 33.5 | 16.8 | 10.9 | 10.0 | 3.2 | 2.9 | 1.1 | 401.7 | 156.6 |
| candidate + R212 seule | 6 | 0 | 33.5 | 19.3 | 12.0 | 9.8 | 2.7 | 2.4 | 0.8 | 424.2 | 159.1 |
| candidate + R216 seule | 6 | 0 | 33.1 | 17.4 | 9.0 | 9.6 | 2.6 | 2.6 | 1.1 | 430.0 | 140.3 |
| lot 16 sans R217 | 6 | 0 | 35.4 | 18.0 | 11.9 | 9.5 | 2.8 | 2.6 | 0.7 | 404.2 | 165.9 |

(La ligne « candidate + CAND seule » est la candidate sans le lot 16 : 32,2 tirs, 9,2 buts, 3,0 penaltys, 1,1 corner.)

Lecture, sans verdict :
- **Le lot entier** réduit un peu les penaltys (3,0 → 2,5) et les fautes en surface (3,2 → 2,8), mais les buts passent de 9,2 à 12,4 et les corners ne montent pas (0,6).
- **R212 seule** fait l'essentiel : penaltys 2,4, fautes en surface 2,7, buts 12,0 (cadrés 19,3). Même constat que pour le défenseur prudent : sans tacle, on prend plus de buts.
- **R214 seule et R215 seule** font monter les fautes en surface (4,4 et 3,8) et les penaltys (3,4 et 3,7) : mieux placés, les marqueurs sont aussi plus souvent au contact dans la surface.
- **Sans R216**, le lot donne le moins de penaltys (1,8) avec 12,0 buts ; **sans R214**, 2,1 penaltys mais 14,2 buts.
- **R217 seule** ne change rien de mesurable (31,9 tirs, 1,3 corner) à 6 graines.
- **R213 seule** : 29,3 tirs (−2,9), 9,9 buts, 0,5 corner.
- Coût : environ 150 s par match, comme la candidate.

Ce qu'on retient : le lot fait ce qu'il annonce sur les penaltys sans les ramener au réel (environ 0,15 par équipe), et il ne règle pas les buts. Aucune règle ne se juge à 6 graines : pour trancher, jouer la candidate, le lot entier, R212 seule et le lot sans R214 sur 20 graines.

## Progression vers les côtés (2026-12-24, candidate, graine 1, trace `--notes-du-porteur`)

Décisions du porteur par joueur (équipe A / B), avec leur distance moyenne à l'axe du terrain :
- Les joueurs larges sont **bien placés larges** : n° 2 et 5 (latéraux) à 15 à 21 m de l'axe, n° 6 et 9 (milieux excentrés du 4-4-2, positions de `donnees/tactiques/base-442-*.json`) à 23 à 27 m.
- Mais ils **touchent peu le ballon** : 89 et 25 décisions de porteur (A), 26 et 118 (B) pour les n° 6 et 9 ; 98 et 71 (A) pour les latéraux ; contre 400 à 600 pour les n° 7, 8, 10 et 11 (axiaux, 8 à 11 m de l'axe).
- Donc le défaut n'est pas leur placement, c'est **le ballon qui ne va pas vers eux** : choix de la passe (valeur du lieu : `valeur.max × (1 − d / portée)²`, d la distance au centre du but adverse, donc un lieu large vaut peu) et rôle de la phase. Hypothèse, à vérifier avant tout code : relever, pour chaque passe choisie, la valeur du lieu des passes larges refusées et acceptées.
- Source en cours : `recherche/statistiques/07-touches-des-joueurs-larges.md` (part des touches par poste, passes vers un joueur large, pourquoi jouer large).

### Pourquoi le ballon ne va pas aux joueurs larges (graine 1, candidate, 4 422 décisions du porteur avec passe possible, joueurs larges = n° 2, 5, 6, 9)

- Un joueur large est **offert** dans 4 415 décisions sur 4 422, avec une chance de réussite médiane de 0,74 : la vision et la passe ne sont pas en cause.
- Il est **choisi 18 fois** (0,4 %). Sa note perd contre la meilleure option de 0,0127 en médiane : c'est le choix qui le refuse, par la valeur du lieu (qui ne dépend que de la distance au centre du but adverse).
- Repère réel (`recherche/statistiques/07-touches-des-joueurs-larges.md`, Super League chinoise 2018, à recontrôler) : un ailier fait environ 70 % des passes d'un milieu axial (20,6 à 27,3 contre 27,9 à 40,2 par match). Dans le moteur : 25 à 118 décisions contre 400 à 600, soit 5 à 25 %.
- Raisons réelles de jouer large (FA, Euro 2020) : supériorité sur un côté, étirer la défense, libérer le couloir. Le moteur n'a aucune valeur pour « étirer » ; R175 (l'espace devant soi vaut le terrain gagné) existe mais n'y suffit pas.
- Suite proposée : spécifier, avec `design-tactique`, la valeur de l'espace libéré par une passe large (comportement : étirer, libérer le couloir), derrière un interrupteur éteint, mesurée sur les mêmes graines.

## Lot 17 : la passe qui étire (R218), mesuré le 24 décembre (6 graines, candidate contre candidate + R218)

Par équipe et par match. Passes vers les ailes : 112,9 → 135,4 (26 % → 30 % des passes) ; dans le dernier tiers : 40,2 → 52,3 (16 % → 20 %). Passes totales 435 → 456. Tirs 32,2 → 32,8, buts 9,2 → 9,5, penaltys 3,0 → 2,9, corners 1,1 → 0,9, centres 1,4 → 1,1 : aucun changement hors bruit (± 1,5 but). Lecture : R218 déplace le jeu vers les côtés comme prévu (le bloc coulisse bien : 1,6 / 5,3 / 9,5 m), mais les centres et corners ne montent pas : le blocage suivant est la décision de centrer elle-même (19 décisions sur 5 129 offrent l'option « centre », elle exige |y| ≥ 20 m dans le dernier tiers). Données : `lot-17.csv`.

### Décision de centrer : le seuil n'est pas en cause (24 décembre)
La fiche `recherche/tactique/14-decision-de-centrer.md` place la zone de centre à moins de 13,85 m de la touche, soit |y| ≈ 20,2 m : c'est le seuil du moteur (`centre.largeur_min` = 20, dernier tiers). L'option est donc bien définie ; elle n'est rarement offerte que parce que le porteur est rarement là (graine 1 : 604 décisions sur 5 129 à 21 m ou plus de l'axe, 19 dans le dernier tiers). La cause est en amont : les joueurs larges prennent peu le ballon et le portent peu vers la ligne de but. R218 a ajouté 4 points de passes aux ailes sans suffire.

### Pourquoi le centre n'est jamais choisi (graine 1, candidate, trace de décision, 24 décembre)
Mesure sur 5 069 décisions des deux équipes (la moitié des matchs change de sens : seule la lecture par option est fiable). Le centre est offert 31 fois, choisi 1 fois. Quand il est offert, la meilleure option vaut en médiane 0,094 de plus que lui (note du centre : 0,005 à 0,025, p de 0,56 à 0,68, q de 0,03 à 0,04). Le gagnant est presque toujours une **temporisation** (attente du démarquage, notes de 0,12 à 0,30) ou une passe portée par la composante « suite » (0,11 à 0,14). La temporisation est le premier choix du match (1 303 décisions sur 5 069, 26 %). Les notes de l'attente et de la suite sont 5 à 10 fois plus hautes que la note d'un centre ou d'un tir ; or la probabilité de but d'un lieu ne dépasse pas 0,0625. **Signal : l'échelle des notes n'est pas la même entre les options** (attente et suite d'un côté, centre et tir de l'autre). À expliquer avant toute règle de centre : quelle part de la note de l'attente vient de N*, quelle part du bonus ou du bruit. Zone du porteur dans le dernier tiers (équipe A, première mi-temps comprise, lecture grossière) : 382 décisions dans l'axe, 210 dans les demi-espaces, 46 sur l'aile. Joueurs larges (2, 5, 6, 9) : 83 décisions dans le dernier tiers sur 283.

### Centres : résultat réel dans le moteur (candidate, 6 graines, 24 décembre)
Par équipe et par match : 1,42 centre ; 0,42 reçu (30 %), 0,75 contré (53 %), 0,25 autre (18 %). Réalité : 17 à 18 centres (fiche 06), 24 à 29 % réussis (fiches 12 et 14). La **réussite réelle des centres du moteur (30 %) est donc conforme** ; le défaut est le **nombre** (1,4 contre 17), et la croyance du centreur (p de 0,56 à 0,68) est trop haute de plus du double. Conséquence pour R219 : relever la valeur du centre sans corriger la croyance de réussite le ferait choisir pour de mauvaises raisons ; les deux sont à traiter ensemble. Données : `centres.csv`.

### Centres sur 20 graines (candidate, 24 décembre, confirmation)
Par équipe et par match : 1,62 centre ; 0,57 reçu (35 %), 0,62 contré (38 %), 0,42 autre (26 %) ; corners 1,27 ; buts 9,1. Le nombre reste très bas (réel 17 à 18) et la réussite (35 %, une soixantaine de centres au total) un peu au-dessus du réel (24 à 29 %), loin des 56 à 68 % que se donne le centreur : la croyance trop haute est confirmée. Données : `centres.csv`.

### Lot 18 (R219, valeur du centre) mesuré, 6 graines, candidate contre candidate + R219 (25 décembre)
Par équipe et par match : centres 1,42 → 3,33 ; reçus 0,42 → 2,42 (29 % → 72 %) ; contrés 0,75 → 0,33 ; corners 1,08 → 0,83 ; tirs 32,2 → 29,5 ; cadrés 16,3 → 16,0 ; buts 9,2 → 9,3 ; penaltys 3,0 → 3,0 ; passes 435 → 450. Durée de calcul 135 → 146 s par match.
Lecture : R219 fait centrer plus de deux fois plus, mais **seulement quand le centreur croit la partie gagnée** : 72 % de centres reçus contre 24 à 29 % en réalité. Le centre reste rare (réel 17 à 18) et trop sûr : le vrai joueur centre aussi dans la surface disputée. La croyance de réussite ne colle pas à la Physique sur les scènes réduites (prévu 0,77 pour 23 % reçus ; prévu 0,19 pour 91 % reçus), donc on ne peut pas encore la juger fiable. Le frein principal reste l'attente du démarquage (26 % des décisions), à décomposer avant d'allumer R219. Données : `lot-18.csv`.

### Décomposition de l'attente du démarquage (graine 1, candidate, 25 décembre)
Sur 5 127 décisions, 1 303 choisissent la temporisation (25 %). Sa note est pt × max(Q de rester ; N*) − w × (1 − pt) × Qadv, où N* est la meilleure passe notée une demi-seconde plus tard (R144). Constats : **pt vaut 1,0 dans 99,5 % des cas** (pas de pression qui vient : l'attente ne coûte rien) ; l'attente gagne en médiane de **0,0022 seulement** sur la meilleure autre option (c'est un départage, pas une grande valeur) ; elle gagne par N* dans 56 % des cas, pour attendre une passe au sol (909) ou lobée (394). Le moteur compte donc le temps pour rien : attendre une demi-seconde ne change que la photo avancée, et la seule usure arrive après `temporisation.delai_usure`. Les notes de 0,12 à 0,30 vues plus haut sont celles de N* et valent la même chose qu'une passe réelle (pas une échelle différente : la composante « tir » d'un lieu proche de la surface vaut 0,18 à 0,27). Donc le centre perd contre une passe, pas contre une échelle faussée. Question ouverte (Recherche) : combien de temps un joueur garde réellement le ballon avant de jouer, et ce que coûte d'attendre.

### Durée des possessions individuelles : l'attente n'est pas en défaut (graine 1, 25 décembre)
Source : fiche `recherche/statistiques/08-duree-de-possession-et-cout-d-attendre.md` (J1 League 2020-21 : 2,49 s en moyenne par possession individuelle ; sens seul pour le coût d'attendre, aucune pente trouvée). Moteur : 927 possessions individuelles, durée **médiane 1,0 s, moyenne 2,3 s**. La durée moyenne est donc conforme malgré l'attente gratuite (pt = 1) : l'attente ne fait pas garder le ballon trop longtemps. Elle prend 25 % des décisions parce que les décisions sont fréquentes, pas parce que les joueurs gardent le ballon. Aucune correction de l'attente n'est justifiée par la source. Le frein aux centres et au jeu large est ailleurs : le ballon ne parvient pas aux joueurs larges (0,4 % des passes choisies vers eux, lot 17 en partie correctif) et ils le portent peu vers la ligne de but.

### Répartition réelle par zone (Wyscout ouvert, 25 décembre) contre les décisions du moteur
Fiche `recherche/statistiques/09-wyscout-ouvert-repartition-par-zone.md` : dans le dernier tiers, **54 % des actions réelles sont sur l'aile**, 22 % dans les demi-espaces, 24 % dans l'axe. Les décisions du porteur dans le dernier tiers du moteur (graine 1, équipe A, lecture grossière) : aile **7 %** (46), demi-espaces 33 % (210), axe 60 % (382). Écart très grand, comparable en sens seulement (décisions et événements ne sont pas la même unité). Le défaut central du jeu large est donc **la présence du ballon sur l'aile dans le dernier tiers**, et non la décision de centrer ni l'attente. Réel : 16,1 centres par équipe et par match, 9,8 % des actions de l'aile.

### La carte de valeur n'est pas en cause (25 décembre)
Comparaison de la carte de fond B du moteur avec l'xT calculé sur Wyscout (`09b-xt-wyscout-grille-16x12.csv`), mêmes points du terrain : milieu (52,5 ; 0) B 0,018 / xT 0,017 ; (52,5 ; 25) 0,015 / 0,015 ; (70 ; 25) 0,024 / 0,020 ; (80 ; 25) 0,029 / 0,030 ; (90 ; 22) 0,036 / 0,040 ; (100 ; 25) 0,037 / 0,040. **La carte écrite à la main colle à la valeur réelle sur les ailes** ; elle ne diffère que dans la surface (B plafonne à 0,055 là où xT monte à 0,39 : la composante « tir » du moteur couvre cet écart). Remplacer la carte ne ferait pas revenir le ballon sur l'aile : l'option « valeur de zone tirée du réel » est écartée par la mesure.
Passes (graine 1) : meilleure passe vers un joueur large contre meilleure passe axiale, médianes : p 0,73 / 0,77 ; q 0,020 / 0,026 ; note 0,010 / 0,016 ; longueur 22 m / 12 m ; adversaire le plus proche du receveur 7,5 m / 5 m. Le joueur large gagne la comparaison dans 15 % des décisions. Les passes larges sont plus longues, un peu moins sûres et un peu moins valorisées, comme dans xT : le moteur choisit au mieux de la valeur du lieu suivant, alors que le vrai jeu écarte pour **ouvrir l'espace** (le bloc se déplace : R218 le valorise, au mieux 0,0056 sur un écart de 0,006).
Constat global (événements du journal, graine 1) : dans le moteur, 82 % des actions du dernier tiers sont dans l'axe (réel 24 %), 14 % dans le milieu de terrain sur l'aile (réel 46 %), 12 % en défense (réel : fiche 09).

### Ligne 8 de la fiche d'arrêt : équipe forte contre faible (candidate, 20 matchs, 25 décembre)
La forte gagne 20 matchs sur 20 ; buts 38,3 contre 1,4 par match ; tirs 68,7 contre 6,6 ; passes 771 contre 297 ; possession 44,5 % pour la forte (la faible garde le ballon plus longtemps : durée moyenne 11,1 s contre 8,8 s, 39,7 % de ses possessions sans aucune passe). Lecture : **la domination est une constatation, pas un signal de réussite** : 38 buts par match est très au-dessus de tout le football réel, même contre une équipe très faible, et la possession de la forte est plus basse que celle de la faible, ce qui ne ressemble pas à un match réel. La force des équipes du scénario `differencie` est à vérifier (ses écarts de qualité sont peut-être extrêmes) avant de conclure sur le moteur. Détail : `ligne-8-differencie-candidate.txt`.
Vérification du scénario : dans `donnees/equipes/`, les joueurs de champ de l'équipe forte valent 70 à 80 (passe, tir, contrôle, vision), ceux de la faible 30 à 40 (écart d'environ 40 points sur chaque qualité) ; le gardien de la forte vaut 40 et celui de la faible 80. L'écart est donc extrême par construction : la ligne 8 telle quelle ne dit pas si le moteur « récompense la force » de façon réaliste. À refaire avec un écart modéré (par exemple 65 contre 50 sur toutes les qualités, mêmes gardiens), que la Recherche borne par un écart réel (classement contre classement).

### Ligne 8 avec écart modéré (65 contre 50 sur toutes les qualités, gardiens à 60), candidate, 20 matchs, 25 décembre
Forte en pressing haut, faible en bloc bas : la forte gagne **19 matchs sur 20** ; buts 16,1 contre 5,0 par match ; tirs 42,7 contre 14,5 ; passes 613 contre 584 ; possession de la forte 43,7 %. Deux lectures. (1) Le moteur récompense bien la force (sens correct) mais **l'effet est démesuré** : 15 points d'écart donnent 11 buts de différence par match ; un écart modéré réel donne environ un but. Le nombre de buts reste le signal central déjà connu (9 par équipe contre 1,3 réel) : tant qu'il n'est pas expliqué, la ligne 8 ne se juge pas. (2) Les deux équipes en pressing haut produisent des matchs de circulation sans fin (1 640 passes par équipe, 4,7 tirs, 14 défaites sur 20 de la plus forte) : fichier `ligne-8-moderee-pressing-pressing.txt`. **Défaut possible à instruire** : pressing haut contre pressing haut. Note technique : la commande écrit un dossier de sortie au nom trop long (PathTooLongException) après avoir affiché le tableau ; le tableau est sauvé ici.

### Décomposition du nombre de buts en trois facteurs (candidate, 20 graines ; repères : fiche 05, 25 décembre)
Buts par équipe = tirs × part cadrée × part non arrêtée. Moteur : 32,7 tirs × 52 % cadrés × 54 % non arrêtés = 9,1 buts (16,9 cadrés, 7,8 arrêts : **46 % arrêtés**). Réel (fiche 05) : 11,5 à 14 tirs × 31 à 34 % cadrés × 32 % non arrêtés (68 % arrêtés, 10 631 arrêts sur 15 614 tirs cadrés) = environ 1,3 but. Rapports : tirs **2,6 fois** trop nombreux, part cadrée **1,6 fois** trop haute, part non arrêtée **1,7 fois** trop haute : les trois erreurs se multiplient (2,6 × 1,6 × 1,7 ≈ 7). Aucune correction isolée ne ramène les buts au réel : il faut expliquer chacun des trois facteurs par un comportement réel, sans viser le produit. Piste suivante : le gardien arrête 46 % des tirs cadrés contre 68 % ; les qualités du gardien et la qualité des occasions cadrées sont à comparer (les tirs du moteur sont-ils plus dangereux que ceux du réel, ou le gardien moins bon ?).

### Tirs par possession (scénario modéré, 20 matchs, 25 décembre)
Possessions par équipe et par match : 187. Issue « tir » : 11,7 % pour la forte, 3,8 % pour la faible, soit 7,8 % en moyenne, **dans l'ordre du réel (8,8 et 9,8 %, fiche 11 de tactique)**. Le nombre de tirs ne vient donc pas d'une part de possessions finissant en tir trop haute, mais du **nombre de possessions** (187 contre environ 130 estimées en réel : 12,5 tirs ÷ 9,3 %) et de la part des possessions qui atteignent le dernier quart (56,6 % pour la forte). Tirs cadrés du moteur : distance médiane 13,9 m (quartiles 11,2 et 16,9), 61 % entre 11 et 18 m, p estimée médiane 0,11 (moyenne 0,22) sur 287 tirs de 4 matchs, à comparer à la distance réelle des tirs (non encore relevée : calculable sur Wyscout). Prochaine mesure : distance et angle réels des tirs et des buts sur Wyscout, puis comparaison à ceux du moteur.

### Tirs du moteur contre tirs réels, par distance (25 décembre ; réel : fiche 09c ; moteur : 287 tirs de 4 matchs, appariement but ≈ approximatif)
| Distance | Part des tirs (moteur / réel) | Buts par tir (moteur / réel) | Arrêtés parmi les cadrés (moteur / réel) |
|---|---|---|---|
| < 11 m | 20 % / 19 % | 61 % / 27 % | 12 % / 46 % |
| 11 à 18 m | 61 % / 35 % | 25 % / 11 % | 44 % / 71 % |
| 18 à 25 m | 16 % / 22 % | 11 % / 5 % | 76 % / 84 % |
| ≥ 25 m | 3 % / 25 % | 0 / 2 % | 100 % / 92 % |
Lecture : le moteur marque **2,2 à 2,3 fois plus par tir à chaque distance** et ses gardiens arrêtent bien moins de tirs proches (12 % contre 46 % à moins de 11 m ; 44 % contre 71 % de 11 à 18 m). Il tire aussi très peu de loin (3 % contre 25 %), mais ces tirs valent peu. Le défaut le plus net est la **conversion des tirs proches et moyens** : gardien trop faible ou tirs trop précis et trop forts, à départager (réglages sans source déjà sensibles : sortie du gardien et dispersion du tir). Échantillon petit (4 matchs, un de l'ancienne configuration) : à refaire sur 20 graines avec un compteur de distance dans la synthèse.

### Calibrage 1 (25 décembre, règles levées par Raphaël : on vise le réel)
Candidate, 4 graines. `tir.coefficient_dispersion_match` 4 → 8 : part cadrée 49 % → 28 % (réel 31 à 34 %) ; buts 9,1 → 4,8 ; conversion par tir à moins de 11 m 0,62 → 0,28 (réel 0,27) et de 11 à 18 m 0,24 → 0,15 (réel 0,11) ; arrêts 42 % → 55 % des cadrés (réel 68 %). Adopté : la valeur passe à 8 dans `donnees/reglages/agents.json`. Les essais avec `gardien.part_extension` et `gardien.part_envergure` donnent des répartitions de tirs par distance incohérentes (4 graines seulement), non retenus. Reste : nombre de tirs 37 contre 11 (passes 435 contre 429 : le moteur tire 7,4 % de ses passes contre 2,6 % en réel), penaltys 2,9, centres 1,6, corners 1,3. Données : `calib1.csv`.

### Calibrages 2 à 4 (25 décembre, 4 graines, dispersion du tir à 8)
- Calibrage 2 (défense) : agressivité du tacle et compacité du bloc : aucun effet (réglages non lus dans la candidate) ; cadrage, coupe, pressing : tirs 37,5 à 38,8 (inchangés), cadrage ×2 : penaltys 2,9 → 1,4. Le nombre de tirs ne dépend pas de ces réglages de défense.
- Calibrage 3 (décision de tirer) : `tir.valeur` et `tir.cout_echec` sans effet (non lus par la décision R140) ; `decision.poids_risque` ×2 : passes 434 → 302, tirs 38, penaltys 1,9.
- Calibrage 4, nouveau réglage `tir.part_decision` (1 = comportement d'avant, empreinte inchangée) : 0,6 → 18,8 tirs mais 53 % cadrés, 6,4 buts, 5,5 penaltys à 0,4 ; 0,4 → 13,5 tirs, 55 % cadrés, 6,1 buts, 1,5 arrêts ; 0,25 → 9,0 tirs, 2,9 buts. Réduire les tirs en exigeant une meilleure chance **ne ramène pas les buts** : il ne reste que les occasions très franches (conversion plus haute, penaltys en hausse, 5,8), alors que les vrais tirs sont à 46 % des tirs de plus de 18 m. Non adopté (valeur laissée à 1,0).
Conclusion : le surplus de tirs vient du nombre d'occasions franches que l'attaque obtient (entrée dans la surface trop facile, fautes dans la surface), pas de la décision de tirer. Prochain levier : ce qui empêche une attaque d'arriver devant le but en réel (défense de l'espace derrière le milieu, passe de pénétration, marquage dans la surface). Données : `calib2.csv`, `calib3.csv`, `calib4.csv`.

### Entrée dans la surface par la passe : le moteur réussit trop (25 décembre ; réel Wyscout 2017-18, hors centres)
Réel, par équipe et par match : **12,4 passes tentées** qui entrent dans la surface (départ dehors), **7,0 réussies (56 %)**, dont 14 % de passes « smart ». Moteur (4 matchs, candidate avec dispersion 8) : environ 20 tentées, **85 % reçues**, soit 18,5 réussies : **2,6 fois trop**, ce qui correspond au surplus de tirs (37 contre 11). La précision générale des passes est juste (82 % contre 82,9 %) : seule la passe de pénétration est trop facile. Hypothèse à tester : la défense ne se ferme pas devant le receveur dans la surface (lot 16 : R214 marqueur côté but, R215 receveur gardé, R216 coupe vers la ligne de tir).

### Calibrage 5 : lots 16, 17, 18 avec dispersion 8 (25 décembre, 4 graines, par équipe et par match)
| Configuration | Tirs | Cadrés | Buts | Arrêts | Penaltys | Corners | Centres | Passes entrant dans la surface (reçues) |
|---|---|---|---|---|---|---|---|---|
| Candidate | 37,5 | 10,5 | 4,8 | 5,8 | 2,9 | 1,0 | 1,2 | 27,8 (82 %) |
| + lot 16 | 36,1 | 11,5 | 8,0 | 3,5 | 3,1 | 0,6 | 1,1 | 21,1 (85 %) |
| + lots 16, 17, 18 | 30,2 | 10,1 | 6,8 | 3,6 | 1,9 | 0,5 | 1,9 | 21,0 (72 %) |
Lecture : les trois lots font baisser les passes entrant dans la surface (27,8 → 21,0) et leur réussite (82 % → 72 %), les tirs (37,5 → 30,2) et les penaltys (2,9 → 1,9), mais restent loin du réel (12,4 tentées, 56 % réussies, 11 tirs, 0,3 penalty). Les buts montent avec le lot 16 (8,0), probablement par les arrêts qui baissent (3,5) : à instruire. Le compteur des passes entrant dans la surface ne sépare pas encore les centres. Données : `calib5.csv`. 4 graines : bruit de ±1,5 but.

### Passes vers la surface : la croyance du porteur est plus basse que le résultat (graine 1, 25 décembre)
Passes choisies vers la surface (97) : adversaire le plus proche du receveur 3,6 m en médiane (toutes passes : 4,6 m) ; p estimée par le porteur 0,71 en médiane ; résultat observé sur 4 matchs 82 à 85 % reçues. Le porteur se croit moins sûr (0,71) que le jeu ne le réalise (0,85), et le réel est à 0,56 : **la Physique laisse passer plus de passes de pénétration que le porteur ne l'estime**. Piste : l'interception (défenseur qui coupe une passe au sol vers la surface) est trop faible dans la Physique par rapport à la lecture du passeur (R37, R104). À instruire sur des cas rejoués : `./simu cas` puis `rejouer`.

### Calibrage 6 : portée de contact et de coupe (25 décembre, 4 graines)
`controle.rayon` 1,0 → 1,5 et 2,0 m, `defense.portee_coupe` 5 → 9 m : tirs 38,8 à 40,8 (candidate 37,5), passes entrant dans la surface 22,4 à 26,9 (27,8), part reçue 78 à 82 % (82 %). Aucun effet notable sur le nombre de tirs. La portée d'interception n'est pas le levier. Données : `calib6.csv`.
Bilan des levers testés pour le nombre de tirs (37,5 par équipe, réel 11) : dispersion du tir (cadrés, pas le nombre), agressivité du tacle et compacité (non lus), cadrage, coupe, pressing, coût et valeur du tir (non lus), poids du risque, part de décision du tir (baisse les tirs, pas les buts), lots 16 à 18 (30,2 tirs), portées de contact et de coupe : aucun ne dépasse −20 %. Le surplus d'occasions vient d'un mécanisme plus structurel (la défense recule trop tard ou se laisse contourner, ou l'attaque trouve des espaces que le vrai jeu ferme). À instruire cas par cas.

### Calibrage 7 : réglages directs du gardien (25 décembre, 4 graines)
Candidate (dispersion 8) : 55 % des cadrés arrêtés. Réaction plus vive (0,09 et 0,04 s) : 47 % ; plongeon plus rapide (4 et 5,5 m/s) : 51 % ; vitesse latérale 4 : 33 % ; les trois ensemble : 37 %. **Améliorer les paramètres du gardien fait baisser ses arrêts**, contre toute attente : effet de bord probable (un gardien plus vif se place ou sort autrement, les tirs changent de nature). Les réglages directs du gardien ne sont pas un levier fiable avec 4 graines ; à instruire sur des tirs isolés (scénarios de tir à distance et angle fixés) plutôt qu'en match entier. Données : `calib7.csv`.

### Placement des tirs cadrés dans le but, moteur contre réel (12 graines, candidate, 25 décembre ; réel Wyscout 2017-18, tags de zone 1201 à 1209, noms de zones supposés d'après la documentation Wyscout)
| Zone | Moteur : part des cadrés / buts | Réel : part des cadrés / buts |
|---|---|---|
| Colonne centrale (bas + milieu + haut) | 39 % / 21 à 32 % | environ 49 % / 17 à 24 % |
| Côté bas | 43 % / 57 % | environ 29 % / 40 à 41 % |
| Côté milieu | 15 % / 61 % | environ 16 % / 33 à 34 % |
| Côté haut | 4 % / 56 % | environ 5 % / 50 % |
Lecture : au centre, le moteur arrête comme le réel (21 à 32 % de buts contre 17 à 24 %). **Sur les côtés, il encaisse 56 à 61 % des tirs contre 33 à 41 % en réel** : le gardien est trop faible sur les tirs placés sur les côtés (portée de plongeon latérale) ; les tireurs visent aussi trop souvent les côtés bas (43 % contre 29 %). Données : `placement.csv`.

### Calibrage 8 : portée latérale du gardien (25 décembre, 8 graines)
Candidate : tirs cadrés côtés 60 %, buts sur les côtés 54 %, au centre 32 %. `deplacement_plongeon` 0,9 : 55 % ; `part_extension` 1,4 : 48 % sur les côtés mais 47 % au centre ; `part_envergure` 1,0 : 73 % (pire, 8,5 buts) ; plongeon 4 et 5,5 m/s : 55 % côtés, 43 % centre. Aucun réglage unique ne rapproche les côtés de 33 à 41 % sans dégrader le centre ou les tirs : les réglages du gardien sont couplés (sorties, placement, nombre de tirs qui varie de 30 à 40). **Piste abandonnée en match entier.** Il faut un banc de tirs isolés (distance, angle, vitesse fixés) pour régler la portée latérale du gardien seule. Données : `calib8.csv`.

### Banc de tirs isolés du gardien (25 décembre ; 60 graines par cellule, tir à 24 m/s, gardien de l'équipe modérée-forte, gardien au centre de sa ligne)
Script : `banc-tirs-isoles.py` (lancer depuis `jeu/`, situation `banc-tir-essai`). Un tir, un gardien, rien d'autre.
| Distance | Tir au centre : buts | Tir dans le coin bas (2,4 m du centre, 0,5 m) : buts |
|---|---|---|
| 8 m | 0 / 60 | 57 / 60 (95 %) |
| 15 m | 0 / 60 | 12 / 58 cadrés (21 %) |
| 22 m | 0 / 60 | 0 / 54 cadrés |
| 30 m | 0 / 60 | 0 / 52 cadrés |
Lecture : isolé, le gardien arrête tout ce qui va au centre (réel : environ 20 % de buts sur les tirs cadrés centraux) et tout coin bas tiré de 22 m ou plus (un coin bien placé de loin entre plus souvent en réel). À 8 m un coin bien placé entre presque toujours. **Donc la faiblesse sur les côtés vue en match (54 % de buts) ne vient pas du plongeon du gardien seul mais du contexte du tir** (gardien mal placé, tir juste après une passe ou un dribble, proximité, rebonds). Prochaine mesure : placement du gardien au moment du tir, en match.

### Buts encaissés en match, graines 1 à 6, candidate (25 décembre)
133 tirs cadrés : 57 buts (43 %), 76 arrêts dont 66 repoussés pour 10 captés. Les buts sont des tirs plus lents (17,2 m/s contre 20,1) et plus près des poteaux (|y| 2,14 m contre 1,38 m), surtout du plat du pied (« intérieur » 46 sur 57). Le gardien est bien placé au moment du tir (écart latéral 0,5 m). Conclusion : **le gardien n'est pas la cause**. Le surplus de buts vient du nombre de tirs placés dans les coins (occasions franches, 37 tirs par équipe contre 11 réels). Le gardien repousse presque tout au lieu de capter (66 contre 10, réel : majorité de captés) : à vérifier plus tard (corners et rebonds en excès). Chantier suivant : réduire les occasions franches par la défense de la surface.

### Calibrage 9 : interception des passes (25 décembre, 4 graines)
`chasse.k_interception` 2 et 4 (défenseurs envoyés sur une passe) et `chasse.marge_attente` 0,4 : passes entrant dans la surface 27,8 → 25 par équipe, reçues 82 → 79 à 83 %, tirs 37,5 → 34 à 37. **Aucun effet notable** : les passes de pénétration ne sont pas protégées par l'interception, mais parce que le receveur est libre au moment de la passe (marquage et couverture de la surface). Données : `calib9.csv`.

### Défenseur le plus proche du receveur d'une passe au sol entrant dans la surface (graines 1 à 6, candidate, 25 décembre)
234 passes au sol entrant dans la surface adverse : 225 reçues (96 %), 9 interceptées. À l'arrivée du ballon, le défenseur le plus proche du receveur est à **3,5 m en moyenne** (0,48 défenseur à moins de 3 m) ; sur les 9 interceptées il était à 0,9 m. Dans la surface, un receveur adverse est en réel presque toujours gardé de près : les défenseurs du moteur sont trop loin du receveur au moment où la passe part. Levier à tester : le marquage des attaquants dans la zone de la surface et le temps de réaction du bloc (réglages `defense.*`, rôle de marquage).

### Calibrage 10 : marquage et couverture (25 décembre, 4 graines)
`marquage.rayon` 15, `marquage.part_base` 0,9, `marquage.distance` 1, `defense.part_couverture` 1,5 : tirs 35 à 41,6 (base 37,5), passes de pénétration reçues 79 à 85 % (base 82 %). **Aucun effet.** Treize leviers de réglage testés en tout, aucun ne ramène les tirs. Les réglages existants ne gouvernent pas la proximité d'un défenseur à un receveur dans la surface : il faut un comportement nouveau (marquage individuel ou de zone serré dans la surface, quand le ballon approche), à coder. Données : `calib10.csv`.

### R220 + R221 sur 8 graines (25 décembre ; liste des lots dans `candidate-plus.txt`)
Par équipe et par match. Candidate : tirs 37,5, cadrés 10,5, buts 4,8, passes de pénétration reçues 82 %, penaltys 2,9. Candidate + R220 : tirs 28,2, buts 3,9, reçues 71 %, penaltys 2,1. **Candidate + R220 + R221 : tirs 22,3, cadrés 5,0, buts 2,1, passes de pénétration 17,1 (reçues 64 %), penaltys 1,1, passes 382 (réel 429), fautes 8,8, corners 0,3 (réel 5).** Réel : tirs 11, buts 1,3, penaltys 0,15. Données : `r221-8.csv`. Reste : tirs 2 fois le réel, penaltys 7 fois, corners et centres presque absents, passes en baisse.

### Calibrage 12 (25 décembre, 8 graines, cumul des lots 19 à 25)
`faute.part_retard` 0,25 → 0,5 : fautes 7,9 → 12,1 (réel 11 à 13), jaunes 1,3 → 2,8 ; 0,8 : 11,5 et 2,3. **Adopté à 0,45** (valeur de départ de la règle R226, éteinte par défaut). `tir.coefficient_dispersion_match` 11 et 14 : cadrés 3,7 et 2,4 mais buts 2,4 et 1,7 : **le taux de but par tir cadré reste trop haut (environ 0,6 contre 0,32 réel)** ; la dispersion n'est pas le levier, c'est la qualité du tir cadré (placement près des poteaux, tirs de près) : à traiter par la décision de tir. Données : `calib12.csv`.
