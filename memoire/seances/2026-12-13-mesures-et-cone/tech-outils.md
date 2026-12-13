# tech-outils, partie 1 (P12), 2026-12-13

FAIT : trois mesures de plus lues dans le journal (défenseurs dans le triangle tireur-poteaux et part des tirs ouverts ; tirs contrés ; tirs hors de la surface), affichées par `./simu match` (cinq lignes) et par `./simu lot` (à la suite des compteurs, et dans `compteurs-course-au-ballon.txt`). Aucun seuil, aucun changement du moteur.
FICHIERS : jeu/src/Mesures/DefenseDesTirs.cs (nouveau), jeu/src/Mesures/Catalogue.cs, jeu/src/Mesures/MesuresDUnMatch.cs, jeu/src/Lot/RenduDuLot.cs, jeu/src/Commande/Commandes/CommandeMatch.cs, jeu/src/Commande/Commandes/CommandeLot.cs, jeu/tests/Mesures/TestsDeLaDefenseDesTirs.cs (nouveau, 6 tests), jeu/tests/Commande/TestsDesCommandes.cs, jeu/tests/Lot/TestsDuLotADeuxScenarios.cs, jeu/LISEZMOI.md (section « Où sont les défenseurs au moment du tir ? »).
COMMENT VÉRIFIER :
Commande à copier : `cd jeu && ./simu match --graine 42`
Ce que tu dois voir : les sept lignes habituelles (`Empreinte : 5bb6.6063.391a`), une ligne vide, puis `Défense des tirs, sur 1 match (155 tirs)`, `0 : 155 ; 1 : 0 ; 2 : 0 ; 3 et plus : 0`, `Tirs ouverts … 155 sur 155 (100,0 %)`, `Tirs contrés : 1 sur 155 (0,6 %)`, `Tirs pris hors de la surface : 0 sur 155 (0,0 %)`. Graine 18 : empreinte `a665.fcd6.6545`, 146 tirs ouverts sur 147, 4 contrés.
Lot : `./simu lot --matchs 2` affiche le même bloc sur 26 matchs (3 911 tirs ouverts sur 3 957 mesurés, 135 contrés, 143 hors surface).
Tests : `./simu verifier` : 1171 sur 1171 (1163 + 8 nouveaux ; 6 dans TestsDeLaDefenseDesTirs, 2 assertions ajoutées à des tests existants dont l'écran change).
Si tu vois autre chose : copie le message et donne-le au CEO.
ÉCART À CONNAÎTRE (à trancher par le CEO) : attendu « 146 tirs à 0, 9 à 1 » du script `tirs_du_match.py`, obtenu 155 à 0. Cause : le moteur écrit un tir à sa fin (3 à 6 pas après son départ) ; le script lit la dernière trame écrite avant la ligne du tir, donc l'état de la fin du tir, pas « le pas d'avant le tir ». Pour le tir du pas 103, il lit le pas 107. J'ai refait le calcul en Python en reculant de 1 à 6 pas avant le départ du tir : 155 à 0 à 1 et 2 pas, 154 à 0 à 3 et 4 pas, 153 à 5 pas, 151 à 6 pas ; le script, qui lit plus tard encore (après le départ), trouve 146. J'ai suivi la définition écrite (état du pas d'avant le tir, celui où le tireur décide) ; le test du match 42 épingle 155/0/0/0, 1 contré, 0 hors surface, avec le commentaire. Si le CEO veut la lecture du script (état de la fin du tir), c'est un changement d'une ligne dans `DefenseDesTirs.LireLeTir`. Le diagnostic du 13 (« 146 sur 155 sans défenseur ») est donc légèrement faux : c'est 155 sur 155 à l'instant de la décision. Les conclusions ne changent pas.
À VALIDER PAR RAPHAËL : aucun point de règle. (Choix de lecture ci-dessus, pour le CEO.)
CE QUI RESTE : rien pour la partie 1. L'écart marqueur-marqué est laissé de côté, comme demandé. Le tir sans trame d'avant (un seul sur 3 958 dans le lot) est exclu du bas des parts, et l'écran affiche le bas utilisé.
Empreintes : graine 42 `5bb6.6063.391a`, graine 18 `a665.fcd6.6545`, inchangées.

## Retouches du CTO (R1 et R3), 2026-12-13

- R1 : l'en-tête de `DefenseDesTirs.cs` ne dit plus « même définition que le script » : il dit que le moment mesuré est le pas d'avant le départ du tir, que le script lit une trame plus tardive (d'où ses 146 sur 155), et que seul le triangle est le même.
- R3 : le tampon de 16 trames est remplacé par la conservation de toutes les trames du match (`SortedDictionary` par pas ; rien dans le journal n'annonce le départ d'un tir, donc on ne peut pas borner plus finement). Le tir cherche la trame au pas d'avant en reculant pas à pas.
- Le tir exclu du lot (« un seul sur 3 958 ») était un tir au vol long dont la trame d'avant était sortie du tampon : ce n'était pas un défaut du journal. Le lot mesure maintenant 3 958 tirs sur 3 958 : 0 : 3 912 ; 1 : 45 ; 2 : 1 ; ouverts 98,8 % (avant : 3 911 sur 3 957, 98,8 %). Les matchs 42 et 18 sont inchangés (155 sur 155 ; 146 sur 147).
- Aucun changement du moteur : empreintes 42 `5bb6.6063.391a` et 18 `a665.fcd6.6545` ; `./simu verifier` : 1171 sur 1171. (Premier essai : l'interdit « Dictionary< » a échoué, d'où le dictionnaire trié.)
- Vérifier : `cd jeu && ./simu lot --matchs 2` affiche « sur 26 matchs (3958 tirs) ».
