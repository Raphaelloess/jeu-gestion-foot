# Évitement du duel : mesure sur 12 matchs (Responsable simulations)

## Tour 1

VERSION DU JEU : moteur à agents, version 1, scénario `base`, code et réglages du 2026-12-15 (aucun changement fait). Empreintes de contrôle retrouvées : graine 1 `b35d.7914.12d3`, graine 42 `024b.b2d3.1bc1`, conformes au LISEZMOI.
GRAINES : 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 42, 18. VOLUME : 12 matchs complets (`./simu match --graine N`), soit 18 302 passes, 4 743 possessions, 623 duels.
SCRIPT : `jeu/outils/mesure_evitement_duel.py` (lecture seule des journaux de `jeu/sorties/matchs/`). Pour rejouer : lancer les 12 `./simu match --graine N`, puis `python3 -I jeu/outils/mesure_evitement_duel.py 1 2 3 4 5 6 7 8 9 10 42 18`.

### Ce que le journal permet, et ne permet pas
- Il écrit chaque passe, tir, conduite, duel, possession (avec la cause du changement) et, à chaque pas, la position de tous les joueurs et le geste du porteur. Les distances aux défenseurs sont donc reconstruites depuis les positions.
- Il n'écrit PAS les valeurs que le porteur donne à chaque option (passe, dribble, tir, conduite), ni les options qu'il a écartées. On ne voit donc jamais pourquoi il a choisi la passe. Le geste `PASSER` de la trame arrive quand le ballon est déjà parti : les décisions sont comptées à partir des événements.

### 1. Possessions (12 matchs, 395 possessions par match)

| Mesure | Valeur |
|---|---|
| Passes tentées par possession | 3,8 en moyenne (médiane 4) ; réussies 3,3 (médiane 3) |
| Possessions sans passe réussie / 1 / 2 / 3 | 26,7 % / 10,6 % / 9,3 % / 9,7 % |
| Possessions à 5 passes réussies ou plus / 10 ou plus | 34,2 % / 2,9 % |
| Passes par équipe et par match | environ 760 (1 525 par match) |

Cause de la perte de possession (part des 4 743 possessions) :

| Cause | Part |
|---|---|
| Passe ratée (interceptée 38,5 ; contrée au départ 2,4 ; ballon libre 1,6 ; sortie 0,8) | 43,3 % |
| Dégagement (intercepté 9,0 ; touche 3,2 ; autres 0,8) | 13,0 % |
| Tir (but 11,5 ; sorti ou contré 10,4 ; arrêté 6,9 ; ballon libre 5,8) | 34,6 % |
| Tacle ou duel | 7,0 % |
| Faute | 1,4 % |
| Contrôle raté | 0,6 % |
| Sortie de ligne autre / fin de période | 0,1 % |

Les tirs finissent près de 35 % des possessions et on compte 45 buts par match : signal déjà connu (doc LISEZMOI), hors sujet ici.

### 2. Passes réussies en jeu (hors coups de pied arrêtés, 14 715 passes)

| Mesure | Valeur |
|---|---|
| Défenseur adverse le plus proche du receveur à la réception : < 2 m / < 4 m / > 8 m | 10,7 % / 47,7 % / 6,3 % |
| Distance moyenne / médiane de ce défenseur | 4,4 m / 4,1 m |
| Passeur avec un défenseur à < 2 m / < 3 m à la frappe | 39,0 % / 69,6 % des passes en jeu |
| Issue de la passe selon la pression sur le passeur (reçue / interceptée / contrée) | < 2 m : 83,3 / 12,1 / 4,5 ; 2-3 m : 92,4 / 6,2 / 1,3 ; > 5 m : 84,2 / 14,9 / 0,5 |
| Adversaires à < 2 m de la ligne passeur-arrivée à la frappe (presseur collé au passeur écarté) | 0,15 en moyenne ; aucun dans 86 % des cas |
| Adversaires à < 3 m de cette ligne | 0,44 en moyenne ; aucun dans 62 % des cas ; deux ou plus dans 6 % |
| Passeur pressé (< 2 m) : coéquipiers « libres » (5 à 40 m, à plus de 4 m de tout adversaire, ligne sans adversaire à < 2 m) | 4,9 en moyenne ; 0 option dans 0,1 % des cas ; 3 options ou plus dans 94,5 % |

Limite : la ligne est mesurée à l'instant de la frappe, avec les positions du moment ; elle ne dit pas qui s'y déplace ensuite. Le journal ne donne pas la « menace » telle que le passeur la juge.

### 3. Décisions du porteur avec un défenseur à moins de 3 m

| Décision | Total (12 matchs) | Dont défenseur < 3 m | Part des décisions prises sous pression |
|---|---|---|---|
| Passe | 16 955 | 11 794 (69,6 %) | 53,9 % |
| Attendre (temporiser) | 21 158 débuts | 7 211 (34,1 %) | 33,0 % |
| Conduite | 10 465 | 1 101 (10,5 %) | 5,0 % |
| Tir | 1 864 | 821 (44,0 %) | 3,8 % |
| Dégagement | 780 | 780 (100 %) | 3,6 % |
| Dribble (`duel` déclencheur `dribble`) | 171 | 171 (100 %) | 0,8 % |

Lecture par épisode (le porteur a un défenseur à < 3 m, jusqu'à ce que cela cesse ; 13 722 épisodes, 0,3 s en moyenne) : 81,0 % finissent par une passe, 5,7 % par un dégagement, 5,4 % par un tir, 5,4 % par une sortie de la zone en gardant le ballon, 1,7 % par un tacle subi, 0,7 % par un dribble.
Rapport dribbles / passes faites sous pression de moins de 3 m : 171 pour 11 794, soit 1,4 %.

### 4. Duels par match (graines 1 à 10, 42, 18) et repère réel

| Mesure | Jeu | Repère réel (fiches `recherche/statistiques/01` et `03`) |
|---|---|---|
| Duels par match | 51,9 (de 47 à 62 selon la graine) | Au sol environ 43 (calcul fragile, définition Opta) ; 70 à 86 avec l'aérien ; autres définitions de 90 à 235 : aucun total unique |
| Tacles (déclencheur `tacle`) | 37,7 par match ; 52 % gagnés par le défenseur, 33 % battus, 15 % faute | Tacles tentés 15 à 18 par équipe, soit 30 à 36 par match, environ 60 % gagnés |
| Dribbles (déclencheur `dribble`) | 13,2 par match, plus 1,1 « tacle et dribble » ; 43 % réussis | Tentatives de dribble 36 à 39 par match, réussite 47 à 52 % (Opta, fiche 01) |
| Dribbles pour 100 passes | 1,0 | 3,5 à 4,5 (calcul de la fiche 04, confiance faible) |
| Passes par équipe | environ 760 | 425 à 475 |
| Interceptions (passes ou dégagements interceptés) par équipe | environ 94 (passes seules : 76) | 7,4 à 9,6 (définition Opta, peut différer de la nôtre) |

Le nombre de duels n'est donc pas bas en soi : ce sont des tacles lancés par le défenseur (73 % des duels). Ce qui manque est le duel voulu par le porteur : 13 dribbles par match contre 36 à 39 réels.

### Ce que les chiffres suggèrent sur (a), (b), (c)
- Le porteur passe très souvent avec un défenseur collé (70 % des passes avec un défenseur à < 3 m, 39 % à < 2 m) et le dribble est choisi dans 0,8 % des décisions sous pression : le comportement décrit par Raphaël existe bien dans les journaux.
- Il y a presque toujours une sortie facile : 4,9 coéquipiers libres en moyenne quand le passeur est pressé, jamais zéro. Un receveur sur deux a plus de 4 m de marge et les lignes de passe sont sans adversaire proche dans 62 à 86 % des cas. Cela va dans le sens de (b) (marquage et fermeture des lignes trop lâches) : l'option libre est là, et ce serait vrai même avec un passeur parfaitement réaliste.
- Pour (a) (capacité à trouver le libre) : le journal ne montre aucune valeur de décision, on ne peut donc ni confirmer ni écarter. La passe sous pression de moins de 2 m réussit 83 % du temps, ce qui rend le choix de la passe rentable dans le jeu, quelle que soit sa cause.
- En sens contraire de (b) : les passes interceptées sont bien plus nombreuses que le repère réel (environ dix fois, définitions possiblement différentes) : les défenseurs coupent beaucoup de passes, mais après leur départ. Ils n'empêchent pas le passeur de jouer et ne rendent pas la passe moins attirante au moment du choix.
- Autre piste, ni (a) ni (b) : l'attente (temporiser) pèse 33 % des décisions sous pression, plus que la conduite et le dribble réunis. Le porteur attend plutôt que de dribbler.
- Verdict : compatible avec (c), un mélange. Rien ne permet de classer (a) devant (b) avec ces journaux.

### Ce qu'on ne peut pas conclure
- Aucun repère réel trouvé dans `recherche/` pour la distance du défenseur le plus proche du receveur, ni pour le nombre d'options libres du porteur : on ne sait pas si 4,4 m et 4,9 options sont trop ou normaux. (StatsBomb non utilisé, comme demandé.)
- La part réelle de passes faites sous pression (une seule valeur, 10,5 % en Serie A, définition différente : passes réussies sous pression rapportées à toutes les passes) n'est pas comparable à notre 39 % de passes avec un défenseur à < 2 m.
- Le choix « dribble contre passe » du porteur réel n'a aucune source chiffrée dans la fiche 04.
- Les interceptions réelles et les nôtres ne sont pas forcément la même définition.
- Douze matchs d'un moteur qui produit 45 buts par match : les ordres de grandeur sont fiables, pas les décimales.
- Longueur moyenne des passes (repère 16,3 m) : pas mesurée ici.

### Retouches candidates pour 2.6 (non codées, non chiffrées, chacune à sourcer avant d'être codée)
1. D'abord un outil de mesure, pas une règle : faire écrire dans le journal les notes que le porteur donne à passe, dribble, conduite, tir et attente à chaque décision, et les défenseurs qui menacent la ligne choisie. Sans cela, (a) et (b) restent indiscernables.
2. Côté (b) : la façon dont le défenseur proche d'un adversaire sans ballon se place et se serre (réglages `marquage.distance`, `marquage.rayon`) ; comportement réel à sourcer : distance de marquage d'un défenseur à son vis-à-vis hors ballon.
3. Côté (a) : le coût que le passeur attribue à une passe jouée sous pression (la passe sous pression de moins de 2 m est contrée 4,5 % du temps contre 0,5 % sans pression) et à la ligne jugée ; comportement réel à sourcer : choix passe ou dribble sous pression.
4. Côté porteur : la valeur de l'attente sous pression (33 % des décisions) et celle du dribble face à un défenseur isolé ; comportement réel : tentatives de dribble 36 à 39 par match, un dribble tenté face à un défenseur seul plutôt qu'une passe de sécurité. Une seule retouche à la fois, pour voir l'effet de chacune (règle de l'équipe).
5. Demande à la Recherche football : distance du défenseur le plus proche au receveur à la réception, et part de passes jouées sous pression (hors StatsBomb).

À VALIDER PAR RAPHAËL : l'ordre des retouches (point 1 d'abord, c'est-à-dire mesurer avant de changer une règle).

Autres signaux, hors de ma mission : 45 buts par match (déjà connu) ; passes par équipe 1,7 fois le repère réel.

Les 12 journaux (environ 0,9 Go) sont restés dans `jeu/sorties/matchs/` ; `./simu nettoyer` les efface, tout se refabrique.
