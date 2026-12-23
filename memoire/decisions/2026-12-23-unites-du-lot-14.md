# Unités du lot 14 : ce qui était mélangé (2026-12-23)

Étape 1 de la décision du board du 23/12 (`2026-12-23-board-methodes-fin-moteur.md`). Aucune règle du moteur touchée : c'est un étiquetage.

**Ce qui était écrit** dans les fiches du comité : « lot 14 fini : 30 tirs et 12,5 buts par équipe, 39 % cadrés ». Les buts dépassaient les tirs cadrés : la phrase mélangeait deux mesures.

**Ce qui est mesuré** (`jeu/LISEZMOI.md`, tableau « Lot 14 + étalonnage », scénario `base`, équipes égales, graines 3 à 12, **par équipe et par match**) :

| Mesure | Lot 14, étalonnage éteint | Lot 14 + 14b (coefficient 4) |
|---|---|---|
| Tirs | 30,45 ± 1,87 | 29,20 ± 2,43 |
| Part cadrée | 73,4 % | 39,4 % |
| Tirs cadrés | 22,35 | 11,50 |
| Buts | 12,55 ± 1,19 | 6,05 ± 1,07 |

Le « 30 tirs » vient des deux colonnes (le 14b ne change presque pas le nombre de tirs) ; le « 12,5 buts » est celui du lot 14 sans étalonnage ; le « 39 % » est celui du 14b. **Une seule unité à retenir : par équipe et par match.** Les séries « 88 → 110 → 34 → 30 » du bilan du 20/12 sont d'une autre unité (équipe forte du scénario `differencie`, par match, 20 graines) et ne se comparent pas aux 33,7 buts des deux équipes d'un match `base`.

**Règle pour la suite.** Tout chiffre du moteur s'écrit avec son unité (par équipe / par match / deux équipes), son scénario, son nombre de graines et la configuration de lots. La commande `./simu synthese` écrit toujours « par équipe et par match » (total du match divisé par deux).

Mesure du coût (même jour) : un match du moteur à agents prend de l'ordre de 5 à 10 s lots éteints et de 2 à 3 minutes avec les treize options allumées (R164 y pèse le plus : 57 s seul). Le « 2,2 s par match » du comité vaut pour une machine plus rapide et lots éteints ; il ne vaut pas pour la configuration candidate.
