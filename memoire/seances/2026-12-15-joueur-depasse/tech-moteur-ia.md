# tech-moteur-ia : R106 et R107 codées, le joueur dépassé et la ligne qui revient en courant (2026-12-15)

## Tour 1

R106 et R107 sont codées telles que la spec les écrit : lecture B du cas (e), sans mémoire. Je n'ai ajouté aucune valeur ni aucune règle, à part `compensation.marge`, que la spec demande. Je n'ai rien retouché pour viser un chiffre. `./simu verifier` donne : `RÉSULTAT : TOUS LES TESTS PASSENT (1533 sur 1533).` (1505 avant la tâche.)

### Ce qui est codé

**R106**
- Un joueur est « dépassé » si uJ > uP + `compensation.marge` (borne exclue).
- La désignation retient d'abord les candidats non dépassés, puis seulement les dépassés s'il n'y a personne d'autre.
- Le cas (e) est testé à chaque pas, après (a), (b) et (c) et avant (d).
- À une désignation de période (d), le couvreur est écarté si le désigné en place peut le rester. Le couvreur est le joueur qui porte le motif `couverture` dans la photo.

**R107**
- Le test se fait après la cible finale du joueur (R103 comprise). Il porte sur : membre de la ligne, qui décide, ni éliminé, ni envoyé au ballon, ni désigné, ni en retour R103, ballon pas mort, uJ > uB et uC ≤ uB.
- Si tout est vrai : allure 1 et motif `retour`, sans toucher à la cible.

**Valeur nouvelle** : `compensation.marge` = 1 m dans `agents.json`, marquée SANS SOURCE (point 72). Une valeur négative est refusée au chargement. L'empreinte des réglages passe de 1cad.9b2b.0b4a à **05d4.662e.9b13**.

**Interrupteurs**
- `MoteurAgents.SansCompensation` est réservé aux tests et n'est pas dans agents.json.
- Dans une situation, la clé `regles_eteintes: ["compensation"]` fait la même chose.
- `SansTacleNiDribble` éteint aussi R106 et R107. Raison : cet interrupteur promet « le moteur d'avant 2.3c », et une quinzaine de tests de non-régression s'appuient déjà dessus. Ils restent ainsi inchangés, sans empiler deux interrupteurs partout.

### Empreintes

**Matchs, R106 et R107 allumées**

| Graine | Avant (R114) | Maintenant | Pas simulés | Événements |
|---|---|---|---|---|
| 1 | 9099.886d.dda3 | da05.72de.37f8 | 44106 | 5658 |
| 42 | a31f.2919.28da | **b2ff.387f.0f8b** | 44018 | 5626 |
| 43 | 8cae.0b7b.c18f | 47bd.1f2a.e833 | 43176 | 5775 |
| 2026 | ab38.6b3d.95f5 | e6ba.571a.f5eb | 43622 | 5712 |
| 18 | e392.8343.3336 | **4353.0914.e599** | 44431 | 5662 |

**Matchs, R106 et R107 éteintes**
- `SansCompensation` : 42 = a31f.2919.28da et 18 = e392.8343.3336. Les graines 1, 43 et 2026 retrouvent aussi leur empreinte d'avant.
- `SansTacleNiDribble` : 42 = 23da.9090.8cd2 et 18 = bb27.28cf.bbce (test existant `TestsDuTacleEtDuDribble.Interrupteur_Matchs`, qui passe).

**Situations existantes** : avec R106 et R107 éteintes, les 114 retrouvent leur empreinte. Allumées, 9 changent. Pour chacune, j'ai joué la situation avec et sans l'interrupteur, et la cause est R106 ou R107 :
- s14-courte : bc15.93fc.8808 ; s14-longue : e9a5.5f69.273c ; s27-engagement : 4ef5.dc9a.ce05. Cause : relais R106 et course R107. Dans s27-engagement, le rond 10 sort à 00:14 ; il est dépassé et le 7 prend le relais à 00:16. Dans s14-longue, il n'y a plus de tacle.
- s25 : 5e14.09b4.7b1e ; s50-ballon-bas : b502.2d04.bd7d ; s55-fort : d7ef.520f.352a ; s56-part : d9bc.82bd.3ea8 ; s61-tir : 8559.b54d.4115. Cause : R107 seule. Seul le motif change (`retour`), les positions et les événements restent les mêmes.
- s61-jambes : 0549.d59b.5f2b. Cause : R107, et la suite du jeu change.

**Situations nouvelles (graine 1)**

| Situation | Empreinte |
|---|---|
| s62 | 5700.1878.2d85 |
| s62-sans-compensation | e57b.0dac.00ae |
| s62-seul | 6718.93d5.86bf |
| s57 | 8ec6.b6cf.9b8e |
| s57-sans-compensation | 8316.a7b5.62b7 |
| s57-ligne | cd77.a537.fedc |
| s57-ligne-sans-compensation | 3910.9be0.a13e |

Le dépôt compte maintenant 121 situations.

### Valeurs du programme retrouvées (compensation_tete_tir-sortie.txt)

**S62**
- Désignations : A6 au pas 1, puis A4 aux pas 4, 9, 14, 19, 24, 29, 34 et 39 (cas (e) au pas 4). Rien aux pas 2 et 3, jamais A6 ensuite.
- Au pas 40 : A4 en (44,5 ; 0), motif cadrage, posé depuis le pas 17 ; A6 en (45,25 ; 1,5), motif couverture, posé depuis le pas 20.
- Aucun duel.

**S57**
- A4 est désigné aux pas 1, 6, 11, 16, 21, 26, 31 et 36, jamais A6.
- Au pas 40 : A4 en (38 ; 0), motif cadrage ; A6 en (38,5 ; 1,5), motif couverture ; tous deux posés depuis le pas 17. Aucun duel.

**S57 `ligne`**
- Avec R107 : A4 porte `retour` aux pas 1 à 24 et `alignement` ensuite. Il est à hauteur du ballon à la fin du pas 24, à 6,00 m/s, et se pose au pas 33.
- Sans R107 : il est à hauteur du ballon à la fin du pas 28, à 4,90 m/s, et se pose au pas 37.
- Les poses se comptent sur les positions exactes de l'état. La trame, arrondie au centimètre, montre déjà (27 ; 5) au pas 32.

### Tests

Nouveau fichier : `jeu/tests/Match.Agents.Decision/TestsDeLaCompensation.cs`, 17 tests.

**Tests de sens**
- 7 : S57, plus sa variante sans-compensation (A6 au pas 1).
- 9 : S57 ligne, contre la variante sans-compensation.
- 10 : S62, plus sa variante sans-compensation (A4 non désigné au pas 4 ; même empreinte que S62 joué avec `SansCompensation`).
- 11 : S62 seul.
- 12 : la borne, sur une photo (u 41,00 contre 41,01).
- 13 : pas de mémoire, avec deux Décisions d'histoires différentes.
- 14 : pas à hauteur, sur une photo (uB contre uB + 0,01 ; allure 0,7 et `alignement` contre allure 1 et `retour` ; même cible).

**Autres tests**
- La valeur : 1 m lu, 0 accepté, une valeur négative refusée.
- Non-régression des 114 situations et des 5 matchs avec `SansCompensation`, avec les 3 compteurs à 0.
- `SansTacleNiDribble` éteint R106 et R107.
- Les lignes de `./simu match --graine 18`.

**Tests existants adaptés, tous pour une raison liée à R106 ou R107**
- Empreintes des 9 situations et des matchs 42 et 18 (TestsDuBallonJoue, TestsDuTirEtDuGardien, TestsDesNotesDuPorteur, empreintes-agents.json).
- Relevés du match 42 (TestsDeLaDefenseDesTirs, TestsDeLaRetoucheDeLAxe).
- Comptes de 214 à 215 valeurs et de 114 à 121 situations.
- Liste des règles éteignables.
- R100 (A4 membre de la ligne en u = 20 : `retour`, allure 1) et R99 S50 ballon-bas (`retour` tant que u > 6, puis `fermeture_axe`).
- R114 test 1 : la marque R103 est lue dans la photo au lieu du motif, parce que le motif peut maintenant être `retour` par R107.

Aucun test n'a changé sans raison liée à R106 ou R107.

### Compteurs (`./simu match`, après les tacles sans objet, hors journal)

| Graine | Relais de compensation (R106, cas (e)) | Désignations où un dépassé a cédé la place | Retours de ligne en course (R107), joueurs-pas |
|---|---|---|---|
| 42 | 199 | 710 | 8257 (825,7 s) |
| 18 | 215 | 733 | 7827 (782,7 s) |
| 1 | 207 | 736 | 8512 |
| 43 | 213 | 722 | 7682 |
| 2026 | 209 | 726 | 7782 |

### Ce qui change dans un match (signaux, jamais cibles ; graine 42, avant → après)

| Mesure | Avant | Après |
|---|---|---|
| Tacles | 26 (16 gagnés, 7 manqués, 3 fautes) | 27 (14 gagnés, 10 manqués, 3 fautes) |
| Dribbles seuls | 14 (6 réussis) | 11 (4 réussis) |
| Tacles sans objet | 17 | 16 (graine 18 : de 12 à 6) |
| Buts | 46 | 39 |
| Tirs | 157 | 143 |
| Tirs contrés | 43 | 24 |
| Tirs avec un défenseur dans le triangle | 23 | 3 |
| Passes | 1531 | 1484 |
| Anticipations | 43 | 49 |

Les tirs « ouverts » montent à 97,9 %. Les défenseurs au tir comptés « couverture » passent de 0,99 à 0,74 par tir, et ceux comptés « fermeture de l'axe » de 0,18 à 0,11. Une partie de cette baisse vient seulement du motif : un couvreur ou un fermeur membre de la ligne qui court porte `retour` (voir doute 1). **Signal à regarder par design-equilibrage** : moins de tirs contrés et moins de défenseurs dans le triangle avec une ligne qui revient plus vite, c'est contre-intuitif. Je n'ai rien réglé.

### Doutes et points à rendre

1. **Contradiction de la spec (R107 et constats existants).** R107 donne le motif `retour` à tout membre de la ligne plus haut que le ballon qui court vers sa cible, fermeur ou couvreur compris. La spec le dit elle-même : « Couvreur ou fermeur membre de la ligne… il y court ». Cela contredit deux phrases :
   - « S49 à S56 : aucun constat ne change » ;
   - le constat de S50 ballon-bas (« motif fermeture_axe »).

   Effets de bord :
   - un couvreur membre de la ligne qui porte `retour` n'est plus reconnu comme couvreur à écarter au cas (d) de R106 ;
   - il n'est plus compté « couverture » dans la Défense des tirs.

   J'ai codé le texte tel quel. À trancher par design-tactique : garder le motif de la correction (seule l'allure change), ou garder `retour`.
2. **Le programme ne rejoue pas R80**, donc certains tacles du moteur sortent des scènes calculées :
   - s62-seul et s62-sans-compensation : A6 tacle au pas 14. Le test 11 n'est vérifié que jusqu'au premier duel (désignations 1, 6 et 11).
   - s57-sans-compensation : A6 tacle au pas 12. Seul « A6 désigné au pas 1 » est testable.

   Je n'ai pas changé les scènes. À rendre à design-tactique, par exemple en éloignant A6 ou en ajoutant un réglage dans la scène.
3. Dans la spec, le tableau des valeurs dit encore « compensation.marge : pas encore dans agents.json ». La marque « désigné dépassé à sa désignation » est à retirer de `specs/modele-de-donnees.md` 5.2. Ces deux mises à jour relèvent de design-technique ; je n'y ai pas touché.
4. Point 104 : un couvreur dépassé qui n'est pas membre de la ligne revient au trot (allure de R28). C'est conforme au texte, mais à regarder en match.

### Mémoire

Rien n'a été tiré de la mémoire de l'utilisateur.

FAIT : R106 (rang, cas (e) sans mémoire, couvreur écarté) et R107 (course de la ligne) sont codées derrière `SansCompensation`. S62 et S57 (dont `ligne`) sont créées et retrouvent les valeurs du programme.
Compteurs ajoutés à `./simu match`, empreintes reportées, LISEZMOI mis à jour. 1533 tests sur 1533 passent.

FICHIERS :
- Créés :
  - jeu/src/Match.Agents.Decision/CompenserUnPartenaireDepasse.cs
  - jeu/src/Match.Agents.Decision/ReglagesDeLaCompensation.cs
  - jeu/tests/Match.Agents.Decision/TestsDeLaCompensation.cs
  - jeu/tests/references/empreintes-avant-compensation.json
  - jeu/donnees/situations/s57.json, s57-sans-compensation.json, s57-ligne.json, s57-ligne-sans-compensation.json, s62.json, s62-sans-compensation.json, s62-seul.json
- Modifiés :
  - jeu/donnees/reglages/agents.json
  - jeu/src/Match.Agents/NomsDesReglages.cs et MoteurAgents.cs
  - jeu/src/Match.Agents.Decision/DecisionDesJoueurs.cs et LeDefenseurDesigne.cs
  - jeu/src/Donnees/LectureDesSituations.cs
  - jeu/src/Commande/Commandes/CommandeMatch.cs
  - jeu/tests/references/empreintes-agents.json
  - les tests TestsDuMoteurAgents, TestsDeLaPhysiqueMinimale, TestsDesDonneesDuMoteurAgents, TestsDeNettoyer, TestsDesSituations, TestsDeLaProtectionDeLAxe, TestsDuTacleSansObjet, TestsDuBallonJoue, TestsDuTirEtDuGardien, TestsDesNotesDuPorteur, TestsDeLaDefenseDesTirs, TestsDeLaRetoucheDeLAxe
  - jeu/LISEZMOI.md

COMMENT VÉRIFIER :
```
Commande pour rejouer le match de la graine 42 : ./simu rejouer --graine 42
Minute à regarder : la mi-temps, pas 21683 (36 min 8 s), puis n'importe quelle contre-attaque jaune.
Ce qu'on doit voir : `Identique au journal enregistré : OUI`, `Empreinte : b2ff.387f.0f8b` ; en visionneuse, quand
  un porteur passe un défenseur bleu qui sortait, un autre bleu placé plus bas sort aussitôt (Motif : cadrage), et
  les défenseurs de la ligne passés par le ballon reviennent avec le motif `retour`.
```
```
Commande à copier : ./simu situation s62 --graine 1
Ce que tu dois voir : `Empreinte : 5700.1878.2d85`, `40 pas simulés, 3 événements.` ; en visionneuse, au pas 4,
  le rond 4 passe en `cadrage` et le rond 6 en `couverture` ; aucune ligne `duel`.
Si tu vois autre chose : copie l'écran et donne-le au CEO.
```
```
Commande à copier : ./simu match --graine 42
Ce que tu dois voir : `Empreinte : b2ff.387f.0f8b`, puis à la fin `Relais de compensation (R106, cas (e)) : 199 ;
  désignations où un joueur dépassé a cédé la place : 710` et `Retours de ligne en course (R107) : 8257 joueurs-pas
  (825,7 s de course cumulées)`.
Si tu vois autre chose : copie l'écran et donne-le au CEO.
```
```
Commande à copier : ./simu verifier
Ce que tu dois voir : `RÉSULTAT : TOUS LES TESTS PASSENT (1533 sur 1533).`
Si tu vois autre chose : copie l'écran et donne-le au CEO.
```

À VALIDER PAR RAPHAËL :
- point 72 : `compensation.marge` = 1 m, sans source ;
- point 103 : le moment du relais (lecture B) ;
- point 104 : le couvreur dépassé, s'il n'est pas de la ligne, revient au trot ;
- le motif `retour` porté par un fermeur ou un couvreur de la ligne (doute 1) : proposition de garder le motif de la correction et de ne changer que l'allure, À VALIDER PAR RAPHAËL après design-tactique.

CE QUI RESTE :
- `./simu lot --matchs 100` n'a pas été relancé (plus d'une heure) ; le LISEZMOI ne cite pas de nombre du lot qui dépende de ce changement.
- Les scènes s62-seul, s62-sans-compensation et s57-sans-compensation sont à reprendre par design-tactique (tacles non rejoués par le programme).
- La spec et le modèle de données sont à mettre à jour par design-technique (doute 3).
- Les empreintes sont à retrouver sur le Mac.
