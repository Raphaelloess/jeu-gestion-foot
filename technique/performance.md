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
