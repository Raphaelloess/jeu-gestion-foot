# design-tactique : R107 garde le motif, S57 et S62 sans tacle possible, valeur et modèle de données à jour (2026-12-15)

## Tour 2

**(1) Doute 1 : le motif de R107. Choix : on garde le motif de la correction, seule l'allure change.**
- *Pourquoi.* Le motif dit pourquoi le joueur va à sa cible. R107 ne touche pas la cible : elle ne change que la façon d'y aller. La source va dans ce sens : « sprint back **to mark, cover** and defend their goal » (C1, `recherche/tactique/`). Le sprint sert le marquage ou la couverture, il ne les remplace pas.
- *Ce que `retour` cassait.* Le couvreur n'était plus reconnu au cas (d) de R106. Il n'était plus compté « couverture » ni « fermeture de l'axe » dans la Défense des tirs. Le constat de S50 `ballon-bas` (« `fermeture_axe`, en courant ») et la phrase « S49 à S56 : aucun constat ne change » devenaient faux. Ces deux phrases étaient justes ; c'est le texte de R107 qui les contredisait.
- *Règle corrigée, pour le code.* Si les conditions 1 à 5 sont vraies : allure 1 au lieu de celle de R28, cible inchangée, **motif inchangé** (celui que porte la cible finale). Sinon : l'allure de R28. R107 n'écrit jamais de motif. `retour` reste propre à R103.
- *Cas limites ajoutés.*
  - Le motif est relu à chaque pas avec la cible. Si la cible passe de R77 à R79 pendant la course, le motif passe de `alignement` à `couverture` au même pas, et l'allure reste 1.
  - Au pas où uJ ≤ uB, seule l'allure redevient celle de R28.
  - Pour un joueur en retour R103, rien ne change.
- *Point nouveau 105*, À VALIDER PAR RAPHAËL.

**(2) Doute 2 : des tacles que le programme ne rejoue pas. Choix : des scènes où aucun tacle n'est possible, par construction.**
- *Mise en place.* Dans S57, S57 `sans-compensation`, S62, S62 `sans-compensation` et S62 `seul`, l'attribut `tacle` passe à 0 pour A4 et A6, et `dribble` à 100 pour B9. La variante `ligne` de S57 n'est pas touchée.
- *Calcul.* La chance estimée de R83 vaut au plus 0,50 − 0,60 + 0,15 + 0,10 = 0,15. Le seuil le plus bas de R80 vaut 0,50 − 0,20 = 0,30, à l'agressivité maximale. Aucun tacle n'est donc possible, quelle que soit la géométrie et quelle que soit l'agressivité.
- *Ce que ces attributs touchent d'autre.* B9, déplacé ou figé, ne décide pas : R47 ne joue pas. Le `tacle` des défenseurs n'entre dans aucune autre règle qu'ils jouent ici. Les constats de désignation et de position ne bougent donc pas.
- *Pourquoi pas l'agressivité au cran 1.* Elle ne suffit pas seule : le seuil passe à 0,70, mais un défenseur de face et plus rapide estime jusqu'à 0,75.
- *Ce qui change dans la spec.*
  - Les tests 7, 10 et 11 portent maintenant sur les 40 pas.
  - Une garde commune s'ajoute : aucune ligne `duel` ni `faute`.
  - Le test 7 `sans-compensation` reçoit les positions du programme : A6 en (38 ; 0), posé au pas 18 ; A4 en (38,5 ; 1,5), posé au pas 17.
  - S62 `sans-compensation` reçoit la suite du programme : A6 au pas 1, A4 à partir du pas 26, A6 à partir du pas 36. Au pas 40, A4 est en (44,69 ; 0,39) et A6 en (45,06 ; 1,11), aucun des deux posé. Le programme ne liste que les pas où le désigné change : il faut donc comparer le désigné pas par pas.

**(3) Doute 3 : valeur et modèle de données.**
- Le tableau des valeurs dit maintenant que `compensation.marge` (1 m, SANS SOURCE, point 72) est dans `agents.json` depuis le 2026-12-15.
- `modele-de-donnees.md` 5.2 : la ligne « dépassé à sa désignation » est retirée, avec une phrase qui dit pourquoi (R106 sans mémoire). La liste des motifs ne cite plus R107 pour `retour`.
- Non fait, hors consigne : la ligne 242 dit encore que `compensation.marge` n'est « pas comptée ». C'est à recompter par design-technique (215 valeurs).

**Ce que le développeur change dans le code**
1. **Branche R107** (`DecisionDesJoueurs.cs` ou `CompenserUnPartenaireDepasse.cs`) : ne plus écrire le motif `retour`, n'écrire que l'allure 1. Le compteur « Retours de ligne en course (R107) » se calcule sur les conditions 1 à 5, jamais sur le motif.
2. **Situations** : `s57.json`, `s57-sans-compensation.json`, `s62.json`, `s62-sans-compensation.json` et `s62-seul.json` reçoivent `tacle` 0 pour A4 et A6 (A6 seul dans `seul`) et `dribble` 100 pour B9.
3. **Tests à adapter**
   - Test 14 : même motif en uB et en uB + 0,01.
   - Test de R100 (A4 membre de la ligne en u = 20) : motif `fermeture_axe`, allure 1.
   - Test de R99, S50 `ballon-bas` : `fermeture_axe` dès le pas 1, allure 1 tant que u > 6.
   - Toute assertion `retour` dans S57 `ligne` devient `alignement`.
   - Tests 7, 10 et 11 : sur 40 pas, avec la garde « aucun duel » ; S62 et S57 `sans-compensation` complets.
   - Nouveau test 15 : couvreur de la ligne en course, allure 1 et motif `couverture`, lu comme « son couvreur » par R106 (d) ; même chose pour un fermeur, avec `fermeture_axe`.
   - Le test 1 de R114 peut garder la lecture de la marque R103.
4. **LISEZMOI** : remplacer « reviennent avec le motif `retour` » par « reviennent en courant, avec le motif de ce qu'ils vont faire ».

**Empreintes attendues**
- *Prévues : retour aux empreintes d'avant la tâche*, puisque seul le motif changeait. Elles sont prises dans `empreintes-avant-compensation.json` :

| Situation | Empreinte |
|---|---|
| s25 | f5a5.9d71.3d00 |
| s50-ballon-bas | a9df.88fd.acbd |
| s55-fort | f91f.ce57.c2b0 |
| s56-part | 90f7.9920.af6b |
| s61-tir | 0621.8d42.d11a |

- *Inchangées*
  - Avec `SansCompensation` : 42 = a31f.2919.28da et 18 = e392.8343.3336, ainsi que les 114 situations.
  - Avec `SansTacleNiDribble` : 23da.9090.8cd2 et bb27.28cf.bbce.
  - s57-ligne-sans-compensation : 3910.9be0.a13e.
- *À relever, sans les viser*
  - Les cinq matchs : R106 (d) reconnaît de nouveau les couvreurs de la ligne.
  - s14-courte, s14-longue, s27-engagement, s61-jambes et s57-ligne.
  - Les cinq scènes S57 et S62 retouchées (leurs attributs changent).
- *Signal pour design-equilibrage* : les défenseurs au tir comptés « couverture » et « fermeture de l'axe » devraient remonter vers leurs valeurs d'avant. C'est un signal, pas une cible.

FAIT : R107 corrigée (seule l'allure change, motif gardé, appui C1) ; S57 et S62 rendues sans tacle possible par leurs attributs, tests sur 40 pas. Tableau des valeurs et modèle de données 5.2 mis à jour.
FICHIERS : /home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md (R107, test 14, test 15, garde des tests 7, 10, 11, S57, S62, interactions, tableau des valeurs, point 105) ; /home/user/jeu-gestion-foot/specs/modele-de-donnees.md (5.2, liste des motifs) ; /home/user/jeu-gestion-foot/memoire/seances/2026-12-15-joueur-depasse/design-tactique-tour-2.md.
COMMENT VÉRIFIER : une fois le code repris, lancer `./simu situation s50-ballon-bas --graine 1`. On doit voir `Empreinte : a9df.88fd.acbd` et, en visionneuse, les pastilles 4 et 5 qui descendent avec le motif `fermeture_axe` dès le premier pas. Lancer ensuite `./simu situation s62-seul --graine 1` : aucune ligne `duel`, et le rond 6 désigné aux pas 1, 6, 11, … 36. Enfin, `./simu verifier` doit dire que tous les tests passent.
À VALIDER PAR RAPHAËL : point 105 (le motif gardé pendant la course) ; toujours ouverts : 72, 103 et 104.
CE QUI RESTE : le code et les nouvelles empreintes (tech-moteur-ia). Le compte des valeurs à la ligne 242 de `modele-de-donnees.md` (design-technique). `calculs/compensation_tete_tir.py` dit encore « pas encore dans agents.json » quand la valeur manque : sans effet, puisqu'elle y est maintenant.
