FAIT : tâche 1.2a. Joueurs (R7, R8 avec freinage, R9), ballon libre (R10, R12, R13, R14, R16), sortie vue puis refusée.
`./simu verifier` : 481 sur 481 (439 avant). Graine 42 `2bc9.97be.63b1`, graine 7 `9cfa.9147.c61c`, lot 6 verts sur 6. `immobile` : `c437.e914.5f26`, trames identiques. `reglages_moteur_non_lus` : 174 (183 avant). Aucun tirage de hasard. `sorties/` vidé. Kit 10.0.115.

FICHIERS : `jeu/src/Match.Agents.Physique/PhysiqueDuPas.cs` ; `jeu/donnees/situations/` : `s01`, `s01-vitesse-90`, `s01-cible-dehors`, `s02`, `s03` (.json) ; `jeu/tests/Match.Agents/TestsDeLaPhysiqueMinimale.cs`, `TestsDesImpositions.cs` ; `jeu/LISEZMOI.md`.
Hors module annoncé : `Match.Agents.Etat` (ballon `absent`, retombées) ; `Match.Agents` (joueur libre à cible imposée joué sans Décision, motif `placement`) ; `Commande`, `Donnees` (trois retouches Qualité ; `S01` tapé en majuscules lit `s01`) ; trois fichiers de tests mis à jour.

COMMENT VÉRIFIER : chaque commande deux fois, même empreinte. Pages S01 à S03 ouvertes par Playwright : ça bouge, 0 erreur.
- `./simu situation S01 --graine 1` : `f2d6.a76a.b020`. Le rond 7 court de (5 ; 0) à (35 ; 0).
- `./simu situation S02 --graine 1` : `2150.96ce.a1a0`. Ballon arrêté en (53 ; 0) au pas 80 : 48 m.
- `./simu situation S03 --graine 1` : `e3fe.73ad.16b5`. Sommet 4,91 m ; rebonds à 30 et 39 m ; roule à 41,7 m ; arrêt à 45,2 m.
- `s01-vitesse-90` : `2bf2.7e45.1bd7`. `s01-cible-dehors` : `6be4.bdad.dfce`, arrêt en (40 ; 0).

ÉCARTS AVEC LA SPÉCIFICATION :
- S01 : le joueur dépasse sa cible de 34 cm (pas 60), revient 6 cm en deçà, immobile au pas 69. Annoncé : arrêt net en 60 à 62 pas. 7 m/s au pas 18 après 6,82 m (annoncé 6,1). Variante 90 : dépasse de 42 cm, 3 pas plus tôt (annoncé 4). Le plan promet « n'en repart pas » : faux.
- S03 : second sommet affiché 0,29 m (0,31 m entre deux pas). Ballon posé déjà en vol (15 et 9,81 m/s) : PASSER reste refusé.

À VALIDER PAR RAPHAËL : le freinage du point 21, à reprendre par `design-technique`. Formes pour le CTO : état `absent` ; joueur bloqué par la ligne sans vitesse ; une sortie arrête la situation.

CE QUI RESTE : R15 non construite (aucun contact avant 1.4a ; ses deux hauteurs non lues). S03 (b) attend 1.3 et 1.4a. R57 sans freinage : la liste d'actions ne sait pas le dire. Visionneuse : ballon dessiné au centre en S01. Non essayé : Mac, Safari, Windows ; pages des deux variantes.
