# Performance : mesures et budgets

Tenu par `tech-performance`. Chaque mesure est datée, avec sa machine. On ne change rien au jeu pour mesurer.

## Mesure du 2026-12-11 (tâche 1.5a, moteur à agents, scénario base)

SCÉNARIO : moteur agents version 1, scénario `base`, graines 1, 42, 43, 2026 pour un match ; graines 1 à 100 pour le lot. Trois mesures, médiane gardée.
MACHINE : Linux, Intel Xeon 2,1 GHz, **4 cœurs**, 16 Go, kit .NET 10.0.115, build Release. **Ce n'est pas le Mac de Raphaël** (puce Apple, 8 cœurs) : rien n'a été mesuré sur le Mac.
OUTIL : un petit programme provisoire sous `/tmp/perf/` (hors du dépôt, perdu au redémarrage). Il appelle le même code que `./simu` (`LotDeMatchs.JouerLesGraines`, `JournalDuMatch`), car `./simu lot` ne sait pas encore jouer le moteur agents (seuils : tâche 1.5b). Pour la part de chaque étape, il tourne sur une copie du jeu dans `/tmp/perf/jeu/` où des chronomètres ont été ajoutés ; le jeu lui-même n'a pas été touché.

### Un match (par `./simu match`, qui écrit les 76 Mo de journal)

| Graine | Durée (3 mesures) | Empreinte | Référence |
|---|---|---|---|
| 1 | 3,00 s, 3,00 s, 3,10 s | `a5f6.65e2.3a67` | identique |
| 42 | 3,05 s, 3,08 s, 3,30 s | `2aa2.640e.cc02` | identique |
| 43 | 3,03 s, 3,08 s, 3,10 s | `ba3d.95b0.56fc` | identique |
| 2026 | 3,11 s, 3,14 s, 3,16 s | `49a2.628d.905d` | identique |

Médiane : environ 3,1 s par match, démarrage du programme compris (`time ./simu match --graine 42` : 3,29 s).

### Où part le temps (graine 42, médiane de trois, 2,9 s au total)

| Étape | Durée | Part |
|---|---|---|
| Placement et phase de jeu (`Preparer`, une fois par pas) | 987 ms | 34 % |
| Physique | 841 ms | 29 % |
| Décision du porteur (les 22 joueurs) | 278 ms | 10 % |
| Texte du journal (écrire chaque ligne en JSON) | 314 ms | 11 % |
| Empreinte (le calcul sur ce texte) | 77 ms | 3 % |
| Écriture du fichier | 66 ms | 2 % |
| Trames, photo du pas | 153 ms | 5 % |
| Reste (démarrage du code, divers) | environ 180 ms | 6 % |

Lecture : le texte de l'empreinte, texte plus calcul, coûte 14 % d'un match. Décision (placement et porteur) plus physique font 73 %. Ces parts sont mesurées sur un seul match, qui paie le démarrage du code ; elles ne sont pas refaites sur un régime établi.

### Un lot de 100 matchs (graines 1 à 100, sans écriture de journal, avec les mesures du lot)

| Fils | Durées (3 mesures) | Médiane | Matchs par seconde | Pour 1 000 matchs (×10) |
|---|---|---|---|---|
| 1 | 180,7 s, 189,0 s, 172,2 s | 180,7 s | 0,55 | 30 min |
| 4 | 56,7 s, 76,1 s, 57,2 s | 57,2 s | 1,75 | 9 min 30 s |
| 8 | 64,7 s, 69,3 s, 64,7 s | 64,7 s | 1,55 | 10 min 50 s |

Sur 4 cœurs, 4 fils vont 3,2 fois plus vite qu'un seul ; 8 fils ne gagnent rien de plus (il n'y a que 4 cœurs). Dans un lot, un match coûte environ 1,8 s sur un fil, contre 3,1 s pour un match seul : le premier paie le démarrage du code.

Estimation pour le Mac, **non mesurée** : le lot factice de 1 000 matchs y a pris 32 s contre 85 s ici sur 4 cœurs (plan, ligne « Faits constatés »), soit 2,7 fois plus vite. Appliqué au lot agents, cela donne environ 3 min 30 s pour 1 000 matchs. C'est une hypothèse : à confirmer sur le Mac.

### Même résultat à 1 et à 8 fils : oui

Les trois lots à 1 fil, les trois à 8 fils et les trois à 4 fils rendent le même condensé (`27B7DB19CC25C979`) sur graine, empreinte et toutes les quantités mesurées. Les fichiers de détail à 1 fil et à 8 fils sont identiques octet pour octet (`cmp`). Les empreintes des graines 1, 42 et 43 dans le lot sont celles du fichier de référence ; la graine 2026 est hors du lot (graines 1 à 100) et vérifiée par le match seul.

### Mémoire

Pic de mémoire du programme : 183 à 185 Mo pour un match, 191 à 197 Mo pour un lot de 100, à 1, 4 ou 8 fils. La mémoire ne grimpe donc pas avec le nombre de fils ni de matchs : le lot n'écrit rien et oublie chaque ligne. Journal d'un match sur disque : 76 Mo (plafond posé : 150 Mo).

### Budgets proposés (À VALIDER PAR RAPHAËL : le doc n'en fixe pas)

- Un match : 3 s au plus sur le Mac (tenu ici : 3,1 s sur une machine plus lente).
- Un lot de 1 000 matchs : 10 min au plus sur le Mac.
- Mémoire d'un lot : 500 Mo au plus.
- Journal d'un match : 150 Mo au plus (déjà un test).
Ces budgets ne couvrent pas une saison du monde simulé (200 à 400 clubs) : le doc de conception, chapitres 2 et 7, n'a pas été relu pour cette tâche et je n'ai pas compté les matchs d'une saison. À 1,8 s par match et par fil, mille matchs prennent déjà 30 min : si le monde entier devait être joué par le moteur à agents, la durée d'une saison serait à chiffrer. Question pour le CTO.

### Trois pistes, classées, non appliquées

1. **Le placement et la phase de jeu (987 ms, 34 %).** Calculés une fois par pas ; c'est la plus grosse part. À regarder d'abord : ce qui est recalculé à chaque pas alors que la phase n'a pas changé. Gain possible : jusqu'à un quart du temps. Risque : faible si les empreintes de référence restent les mêmes.
2. **La physique (841 ms, 29 %).** Deuxième part. Demande un profil plus fin (quelle règle coûte) avant tout changement.
3. **Le texte du journal et son empreinte (391 ms, 14 %).** Écrire chaque trame en JSON, puis la hacher. Gain borné à 14 %, et l'empreinte porte sur ce texte : à faire sans changer un octet. Le démarrage du code (environ 1 s sur le premier match d'un programme) est une quatrième piste, qui ne sert qu'à `./simu match`, pas au lot.

### Ce que je n'ai pas essayé

- Rien sur le Mac (durées, 8 cœurs, mémoire).
- `./simu lot` avec le moteur agents : impossible avant 1.5b ; remplacé par l'outil provisoire.
- `./simu lot --matchs 1000 --moteur factice --scenario essai` : non lancé, hors sujet.
- Le lot de 1 000 matchs : extrapolé de 100, pas joué.
- Les parts par étape sur plusieurs graines et en régime établi ; la mémoire par match dans un lot (seul le pic du programme est mesuré) ; la taille et le temps de chargement des sauvegardes (pas de sauvegarde pour l'instant) ; la génération d'un monde.

## Mesure du 2026-12-13 (P14, « la vitesse du lot » : retour à la vitesse d'avant l'étape 2)

SCÉNARIO : moteur agents version 1, scénario `base`, graine 1 (ou 42 pour `./simu match`) ; lot de 4 graines (1 à 4) sur les 13 scénarios du fichier des seuils, soit 52 matchs, par `./simu lot --matchs 4`. Mesures répétées, médiane gardée pour l'outil provisoire ; une mesure pour les lots complets.
MACHINE : Linux, Intel Xeon 2,3 GHz, **4 cœurs**, 15 Go, kit .NET 10, build Release. **Pas le Mac de Raphaël** : rien n'a été mesuré dessus.
OUTIL : un petit programme provisoire sous `/tmp/perf/bench` (hors dépôt), qui appelle `LotDeMatchs.JouerLesGraines`, comme `./simu lot`. Le profil vient de `dotnet-trace` (échantillonnage) puis de chronomètres posés dans une copie de travail, retirés ensuite.

### Ce qui avait ralenti (mesuré, un match `base` graine 1, un fil, commit par commit)

| Commit | Un match | 4 matchs en parallèle |
|---|---|---|
| ef7f571 (avant l'étape 2.2) / d7c1020 (fiche 1.5b) | 2,3 à 2,5 s | 3,3 s |
| 3a717d9 (2.2b) | 2,6 s | 3,2 s |
| b1b53be (2.1e : course vers un ballon au sol) | 3,6 s | 7,5 s |
| 2143f19 (2.1e, retouche) | 4,8 s | 11 s |
| 2f971f1 (2.2d : filtre avant le receveur) | 6,8 s | 21 s |
| 482531f, da68e9b (2.2e, 2.2f) | 5,0 à 5,4 s | 13 à 14 s |
| ed2bf88 (2.2g) | 6,1 s | 17,7 s |
| d0fca35 (2.2h, état de départ de cette mesure) | 4,6 s | 8,8 s |

La lenteur vient de la course au ballon (R57, tâches 2.1e puis 2.2d), pas de la ligne de passe de 2.2f (2,6 % du temps de match seulement). À chaque pas où le ballon roule, chaque joueur cherche son point d'accès : pour chaque pas k de la trajectoire, il rejoue sa course sur une copie de lui-même, k pas chacun, deux fois (là en attaque, n_attente). Le coût croît donc comme le carré de k, pour 20 joueurs, et la 2.2d fait ce calcul pour tous les adversaires. Mesuré sur le match de départ : 41 % du temps du match dans ce calcul, 14 millions de pas de copie rejoués, chacun à 40 ns, dont une grande part sur des joueurs qui ne pouvaient de toute façon pas arriver. Deuxième part : le placement (24 %), dont le démarquage (R27, huit candidats, chacun contre dix adversaires). Les matchs en parallèle allaient aussi mal : 4 matchs en même temps coûtaient 2 fois un match seul, à cause de l'allocation de mémoire (3 Go par match).

### Avant et après (même machine, mêmes graines)

| | AVANT (d0fca35) | APRÈS |
|---|---|---|
| `./simu match --graine 42` (démarrage et journal de 76 Mo compris) | 4,4 s | 2,7 s |
| Un match `base` graine 1, un fil | 4,63 s | 2,78 s |
| 4 matchs `base` en parallèle | 8,8 s | 3,24 s |
| `./simu lot --matchs 4` (52 matchs) | 1 min 45 s (6 min 46 s de processeur) | 23 s (1 min 28 s de processeur) |
| Même lot à l'état de la fiche 1.5b (d7c1020) | 22 s | |
| Mémoire allouée par match | 3,1 Go | 1,4 Go |

### Ce qui a été changé (aucun calcul, aucun tirage, aucun ordre modifié)

1. La course d'une copie (R57) se rejoue sur quatre nombres au lieu d'un joueur copié, avec ses limites lues une fois (avant : deux lectures d'attribut par pas rejoué). Mêmes opérations, même ordre.
2. Deux raccourcis exacts de plus : (a) la distance qu'une copie peut couvrir tient compte de ce qu'elle ne démarre pas à pleine vitesse ; (b) en cours de course, si la copie est déjà trop loin pour être au rendez-vous même à la plus grande vitesse possible, on arrête de la rejouer.
3. Démarquage (R27) : cosinus et sinus des huit angles calculés une fois ; les grandeurs du segment ballon-candidat calculées une fois par candidat ; la racine carrée n'est prise que si le carré est plus petit (exact : sqrt(x×x) = x). Même idée pour le marquage (R78).
4. Listes de la Décision et de la trame créées à leur taille ; recherche d'un champ de valeur sans fabriquer d'énumérateur.

### Résultats identiques : oui

Empreintes : graine 42 `5bb6.6063.391a`, graine 18 `a665.fcd6.6545`, inchangées. `./simu lot --matchs 4` : `matchs.csv`, `paquets.csv`, `tableau.txt` et `compteurs-course-au-ballon.txt` identiques à ceux d'avant (hors la ligne de durée). 104 matchs (13 scénarios, graines 5 à 12) joués avant et après : mêmes empreintes et mêmes quantités. `./simu verifier` : 1 161 tests, tous verts (1 160 avant, plus le test P14 qui compare la copie rapide à l'ancienne lecture lente sur 6 000 cas tirés au sort ; il a été vérifié en cassant volontairement le code : il échoue).

### Budgets (À VALIDER PAR RAPHAËL : inchangés)

Un match 3 s au plus et un lot de 1 000 matchs 10 min au plus sur le Mac restent tenus ici (2,8 s). Rien n'est encore mesuré sur le Mac : à refaire sur sa machine, avec `time ./simu lot --matchs 100`.

### Pistes restantes, non appliquées

Placement (R27 et R78 : 0,6 s sur 2,8 s), décision du porteur (0,4 s), allocation de la trame du journal (200 Mo par match). Chacune demande un profil plus fin et un gain de l'ordre de 10 % : pas fait, faute de mesure qui le justifie.
