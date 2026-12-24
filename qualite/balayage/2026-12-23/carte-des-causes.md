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
