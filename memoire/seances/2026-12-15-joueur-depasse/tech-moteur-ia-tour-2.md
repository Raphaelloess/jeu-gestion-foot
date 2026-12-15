# tech-moteur-ia : R107 ne change plus que l'allure, S57 et S62 sans tacle possible (2026-12-15)

## Tour 2

J'ai appliqué la décision de design-tactique du tour 2, sans rien ajouter. R107 ne met plus le motif `retour` : elle passe seulement le joueur à l'allure 1. Sa cible et son motif ne changent pas, et ils sont relus à chaque pas. Le compteur R107 se calcule sur les conditions 1 à 5. Les cinq scènes S57 et S62 sont maintenant sans tacle possible. Les tests sont adaptés et deux tests 15 sont ajoutés. `./simu verifier` donne `RÉSULTAT : TOUS LES TESTS PASSENT (1535 sur 1535).` (1533 au tour 1, plus les deux tests 15). Rien n'est commité.

**Un attendu n'est pas atteint, et je ne l'ai pas forcé : `s55-fort`.** Elle donne `20bc.4a35.c5dd`, pas `f91f.ce57.c2b0`. Voir le doute 1.

### Ce qui change dans le code

- **Branche R107** (`DecisionDesJoueurs.cs`) : la ligne qui écrivait `motif = retour` est retirée. Il ne reste que `allure = 1` et le compteur, qui compte les joueurs-pas où `CourtVersLaLigne` est vraie, donc les conditions 1 à 5. R107 n'écrit plus aucun motif ; `retour` ne vient plus que de R103.
- **Commentaires corrigés** dans `CompenserUnPartenaireDepasse.cs` (en-tête de R107, compteur, `CourtVersLaLigne`).
- **Scènes** :
  - `s57`, `s57-sans-compensation`, `s62`, `s62-sans-compensation` : `tacle` 0 pour A4 et A6, `dribble` 100 pour B9 ;
  - `s62-seul` : `tacle` 0 pour A6, `dribble` 100 pour B9 ;
  - descriptions mises à jour (attributs et garde) ;
  - `s57-ligne` : attributs inchangés, mais sa description disait « motif retour ». Elle dit maintenant `alignement` (leçon du 2026-12-11 : une description qui dépend d'un réglage changé se récrit dans la même tâche). Son empreinte n'en dépend pas.

### Empreintes

**Attendues par design-tactique**

| Situation ou match | Attendu | Obtenu |
|---|---|---|
| s25 | f5a5.9d71.3d00 | f5a5.9d71.3d00, conforme |
| s50-ballon-bas | a9df.88fd.acbd | a9df.88fd.acbd, conforme |
| s55-fort | f91f.ce57.c2b0 | **20bc.4a35.c5dd, différent (doute 1)** |
| s56-part | 90f7.9920.af6b | 90f7.9920.af6b, conforme |
| s61-tir | 0621.8d42.d11a | 0621.8d42.d11a, conforme |
| `SansCompensation`, graine 42 | a31f.2919.28da | conforme (test `Interrupteur_Matchs`) |
| `SansCompensation`, graine 18 | e392.8343.3336 | conforme |
| `SansCompensation`, graines 1, 43, 2026 et les 114 situations | inchangées | conformes (test `Interrupteur_Situations`) |
| `SansTacleNiDribble`, graines 42 et 18 | 23da.9090.8cd2 et bb27.28cf.bbce | conformes (`TestsDuTacleEtDuDribble.Interrupteur_Matchs`) |
| s57-ligne-sans-compensation | 3910.9be0.a13e | 3910.9be0.a13e, conforme |

**Relevées, sans les viser (graine 1 pour les situations)**

| Situation | Tour 1 | Tour 2 |
|---|---|---|
| s14-courte | bc15.93fc.8808 | 03df.0889.d23d |
| s14-longue | e9a5.5f69.273c | a751.4319.9e1e |
| s27-engagement | 4ef5.dc9a.ce05 | 4ef5.dc9a.ce05 (inchangée) |
| s61-jambes | 0549.d59b.5f2b | cd05.f901.139b (celle d'avant la tâche) |
| s57-ligne | cd77.a537.fedc | 23f8.1d6e.254c |
| s57 | 8ec6.b6cf.9b8e | 8ec6.b6cf.9b8e (inchangée) |
| s57-sans-compensation | 8316.a7b5.62b7 | b34b.4097.4e94 |
| s62 | 5700.1878.2d85 | 5700.1878.2d85 (inchangée) |
| s62-sans-compensation | e57b.0dac.00ae | ea53.1492.2e61 |
| s62-seul | 6718.93d5.86bf | b4ee.6ccf.ad2b |

`s57` et `s62` gardent leur empreinte : l'empreinte vient du journal, qui ne contient pas les attributs, et ces deux scènes n'avaient déjà aucun tacle. `s61-jambes` retrouve son empreinte d'avant la tâche : dans cette scène, c'était donc le seul motif `retour` qui changeait la suite du jeu.

**Matchs**

| Graine | Tour 1 | Tour 2 | Pas simulés | Événements |
|---|---|---|---|---|
| 1 | da05.72de.37f8 | 378c.c486.2da6 | 42884 | 5768 |
| 42 | b2ff.387f.0f8b | **5f64.729b.7f25** | 42498 | 5671 |
| 43 | 47bd.1f2a.e833 | 4688.cbd5.6546 | 44765 | 5775 |
| 2026 | e6ba.571a.f5eb | 17e3.28a7.5430 | 42840 | 5610 |
| 18 | 4353.0914.e599 | **f75c.e36f.bc40** | 45283 | 5677 |

Ces empreintes sont reportées dans `tests/references/empreintes-agents.json` (texte « a_lire » corrigé, valeurs du tour 1 gardées comme anciennes), dans les tests (`TestsDuBallonJoue`, `TestsDesNotesDuPorteur`, `TestsDeLaCompensation`, `TestsDeLaDefenseDesTirs`, `TestsDeLaRetoucheDeLAxe`) et dans le LISEZMOI.

### Tests

**Tests de `TestsDeLaCompensation.cs`, adaptés ou nouveaux**
- **Garde commune** (`SansTaclePossible`), lancée en premier dans les tests 7, 10 et 11. Elle vérifie d'abord, dans la photo, `tacle` 0 pour A4 et A6 et `dribble` 100 pour B9 (un attribut mal écrit est ainsi repéré). Elle vérifie ensuite qu'aucune ligne `duel` ni `faute` n'apparaît sur les 40 pas.
- **Test 7, S57** : désignations aux pas 1, 6, … 36, toutes A4. A4 est aussi le désigné à chacun des 39 pas photographiés. Positions et pas de pose inchangés.
- **Test 7, `sans-compensation`**, maintenant complet. Le désigné, comparé pas par pas, est A6 à tous les pas. Au pas 40 :
  - A6 en (38 ; 0), `cadrage`, posé depuis le pas 18 ;
  - A4 en (38,5 ; 1,5), `couverture`, posé depuis le pas 17 ;
  - c'est la sortie du programme.
- **Test 9, S57 `ligne`** : motif `alignement` à tous les pas, avec R107 comme sans. Le compteur R107 vaut 24 avec R107 (un joueur-pas par pas couru) et 0 sans. Pas à hauteur du ballon 24 contre 28, vitesses 6,00 et 4,90 m/s, poses aux pas 33 et 37 : inchangés.
- **Test 10, S62** : la garde, plus les constats du tour 1, maintenant valables sur les 40 pas.
- **Test 10, `sans-compensation`**, comparé pas par pas aux valeurs de `compensation_tete_tir-sortie.txt` :
  - le désigné est A6 aux pas 1 à 25, A4 aux pas 26 à 35, A6 aux pas 36 à 39 ;
  - au pas 40 : A4 en (44,69 ; 0,39), `couverture` ; A6 en (45,06 ; 1,11), `cadrage` ; ni l'un ni l'autre posé ;
  - le programme donne bien tout cela, et le moteur le retrouve.
- **Test 11, S62 `seul`** : sur les 40 pas, les désignations tombent exactement aux pas 1, 6, … 36, toutes A6, et A6 est le désigné à chaque pas.
- **Test 14** : allure 0,7 et `alignement` en uB ; allure 1 et `alignement` en uB + 0,01 (le même motif, vérifié) ; même cible.
- **Nouveau test 15 a (couvreur)**, sur la photo de S57.
  - Mise en place : A6 membre de la ligne en (40,8 ; 1), plus haut que le ballon mais pas dépassé ; A4 désigné ; A3 meneur en (38 ; −10).
  - Pourquoi A3 : pour un membre de la ligne, R79 ne change que v. Sa cible de couverture n'est donc derrière le ballon que si la ligne l'est.
  - Résultat : allure 1, motif `couverture`, même cible que R107 éteinte (allure 0,7), compteur 1.
  - Sur la photo suivante (A6 porte `couverture`), à la désignation de période du pas 6 : A4 est gardé, A6 est écarté comme couvreur.
  - Témoin : avec `retour`, A6 aurait été désigné. Le défaut du tour 1 est donc montré, puis corrigé.
- **Nouveau test 15 b (fermeur)**, sur la photo de S50 `ballon-bas` : A4 et A5 en u = 8, ballon en u = 6, cibles de fermeur en u = 5. Résultat : allure 1, `fermeture_axe`, même cible et même motif que R107 éteinte, compteur 2 (0 si éteinte).
- **Compteurs de la graine 18** : 228 relais, 731 désignations, 8115 joueurs-pas (811,5 s).

**Tests des autres fichiers**
- **R99, S50 `ballon-bas`** (`TestsDeLaProtectionDeLAxe`) : `fermeture_axe` à tous les pas dès le pas 1. Allure 1 tant que u > 6, lue sur la Décision, photo par photo.
- **R100** (A4 membre de la ligne en u = 20) : `fermeture_axe`, allure 1. R107 éteinte : même motif.
- **R114, test 1** : on garde la lecture de la marque R103 dans la photo, et on remet « B4 n'a jamais le motif `retour` ».
- **Défense des tirs et sept lignes du match 42** : relevés refaits.

### Compteurs (`./simu match`)

| Graine | Relais (R106, cas (e)) | Dépassé qui a cédé la place | Retours de ligne en course (R107), joueurs-pas |
|---|---|---|---|
| 42 | 200 (199 au tour 1) | 655 (710) | 8031, soit 803,1 s (8257) |
| 18 | 228 (215) | 731 (733) | 8115, soit 811,5 s (7827) |
| 1 | 201 (207) | 641 (736) | 9211 (8512) |
| 43 | 202 (213) | 741 (722) | 7612 (7682) |
| 2026 | 201 (209) | 655 (726) | 9654 (7782) |

### Ce qui change dans un match (signaux, jamais cibles ; graine 42)

| Mesure | R114, avant la tâche | Tour 1 (motif `retour`) | Tour 2 |
|---|---|---|---|
| Défenseurs au tir comptés `couverture`, par tir | 0,99 | 0,74 | **0,99** |
| Défenseurs au tir comptés `fermeture_axe`, par tir | 0,18 | 0,11 | **0,19** |
| Tirs avec un défenseur dans le triangle | 23 sur 157 | 3 sur 143 | 8 sur 134 |
| Tirs contrés | 43 | 24 | 30 |
| Une seconde avant le tir, aucun défenseur dans le triangle | 76,4 % | 88,8 % | 90,3 % |
| Ballon plus bas que la ligne | 15 tirs | 12 | 8 |
| Attaquants dans la zone de danger | 320 | 258 | 276 |
| Tirs | 157 | 143 | 134 |
| Buts | 46 | 39 | 35 |
| Passes | 1531 | 1484 | 1500 |
| Tacles | 26 | 27 | 26 (15 gagnés, 8 manqués dont 1 au même pas qu'un dribble, 3 fautes) |
| Dribbles seuls | 14 | 11 | 15 (8 réussis) |
| Tacles sans objet | 17 | 16 | 9 (graine 18 : 12, 6, puis 10) |
| Anticipations | 43 | 49 | 49 |
| Durée | 73 min | 73 min | 71 min (mi-temps : reprise au pas 20634) |

Le signal prévu par design-tactique se vérifie : « couverture » et « fermeture de l'axe » reviennent à leurs valeurs d'avant (0,99 et 0,19). **Il reste un signal pour design-equilibrage** : par rapport à R114, il y a toujours moins de tirs avec un défenseur dans le triangle (8 contre 23) et moins de tirs contrés (30 contre 43). Cette baisse ne vient donc plus du motif. Elle vient des comportements de R106 et R107 eux-mêmes. Je n'ai rien réglé.

### Doutes

1. **s55-fort ne revient pas à son empreinte d'avant, et c'est une erreur de mon rapport du tour 1.** J'y avais écrit que dans s55-fort « seul le motif change ». C'était faux.
   - Ce qui se passe : au pas 25, le carré 5 (meneur de la ligne de B, ballon libre) est à u = 54,19 et le ballon à 54,18 (journal arrondi au centimètre). Il est donc un centimètre plus haut que le ballon, et sa cible est derrière lui. R107 joue à bon droit (borne exclue) : il court au lieu de trottiner.
   - L'effet : sa position diffère d'un centimètre à partir du pas 25, et la pression du contrôle du 10 passe de 0,8401 à 0,8407. Les événements restent les mêmes : tacle du 10 au pas 22, contrôles aux pas 24, 25 et 31.
   - J'ai vérifié en rejouant le code du tour 1 : il donnait `d7ef.520f.352a` avec les mêmes positions qu'aujourd'hui. Le tour 1 changeait donc déjà la position, pas seulement le motif.
   - L'attendu de design-tactique reposait sur ma phrase. Je ne l'ai pas forcé. La nouvelle empreinte est `20bc.4a35.c5dd`.
   - À voir par design-tactique : c'est un cas de borne (1 cm), conforme au texte de R107. Je ne propose pas de changer la règle.
2. **Situations qui changent avec R106 et R107 : 4 sur 114** (s14-courte, s14-longue, s27-engagement, s55-fort) au lieu de 9 au tour 1. s25, s50-ballon-bas, s56-part, s61-tir et s61-jambes retrouvent leur empreinte d'avant.
3. **La demande « S57 `ligne` non touchée »** : ses attributs n'ont pas bougé, mais sa description, qui annonçait `retour`, est corrigée. Elle n'entre pas dans l'empreinte.
4. **La mi-temps du match 42 est relevée au pas 20634**, celui du `debut_de_periode` de la seconde période. La fin de la première est au pas 20633.
5. **Point 105 (motif gardé pendant la course)** : il reste À VALIDER PAR RAPHAËL. Les points 72, 103 et 104 sont toujours ouverts.

### Mémoire

Rien n'a été tiré de la mémoire de l'utilisateur.

FAIT : R107 ne change plus que l'allure (cible et motif gardés, compteur sur les conditions 1 à 5). S57 et S62 sont sans tacle possible, avec des tests sur 40 pas sous la garde « aucun duel ni faute ». Deux tests 15 (couvreur, fermeur) sont ajoutés.
Empreintes relevées et reportées, LISEZMOI corrigé. 1535 tests sur 1535 passent. Un attendu diffère, s55-fort (doute 1), et n'a pas été forcé.

FICHIERS :
- Code :
  - /home/user/jeu-gestion-foot/jeu/src/Match.Agents.Decision/DecisionDesJoueurs.cs
  - /home/user/jeu-gestion-foot/jeu/src/Match.Agents.Decision/CompenserUnPartenaireDepasse.cs
- Situations : /home/user/jeu-gestion-foot/jeu/donnees/situations/s57.json, s57-sans-compensation.json, s57-ligne.json (description seule), s62.json, s62-sans-compensation.json, s62-seul.json
- Tests :
  - /home/user/jeu-gestion-foot/jeu/tests/Match.Agents.Decision/TestsDeLaCompensation.cs
  - /home/user/jeu-gestion-foot/jeu/tests/Match.Agents.Decision/TestsDeLaProtectionDeLAxe.cs
  - /home/user/jeu-gestion-foot/jeu/tests/Match.Agents/TestsDuTacleSansObjet.cs, TestsDuBallonJoue.cs, TestsDuTirEtDuGardien.cs, TestsDesNotesDuPorteur.cs
  - /home/user/jeu-gestion-foot/jeu/tests/Mesures/TestsDeLaDefenseDesTirs.cs, TestsDeLaRetoucheDeLAxe.cs
  - /home/user/jeu-gestion-foot/jeu/tests/references/empreintes-agents.json
- Documentation et rapport :
  - /home/user/jeu-gestion-foot/jeu/LISEZMOI.md
  - /home/user/jeu-gestion-foot/memoire/seances/2026-12-15-joueur-depasse/tech-moteur-ia-tour-2.md

COMMENT VÉRIFIER :
```
Commande à copier : ./simu situation s50-ballon-bas --graine 1
Ce que tu dois voir : `Empreinte : a9df.88fd.acbd` ; en visionneuse, les ronds 4 et 5 descendent en courant
  avec `Motif : fermeture_axe` dès le premier pas (plus jamais `retour`).
Si tu vois autre chose : copie l'écran et donne-le au CEO.
```
```
Commande à copier : ./simu situation s62-seul --graine 1
Ce que tu dois voir : `Empreinte : b4ee.6ccf.ad2b`, `40 pas simulés, 3 événements.`, aucune ligne `duel` ni `faute` ;
  le rond 6 reste celui qui sort (`Motif : cadrage`) du début à la fin.
Si tu vois autre chose : copie l'écran et donne-le au CEO.
```
```
Commande pour rejouer le match de la graine 42 : ./simu rejouer --graine 42
Minute à regarder : la reprise de la seconde période, pas 20634 (34 min 23 s), puis n'importe quelle contre-attaque jaune.
Ce qu'on doit voir : `Identique au journal enregistré : OUI`, `Empreinte : 5f64.729b.7f25` ; en visionneuse, les
  défenseurs bleus de la ligne passés par le ballon reviennent vite, avec le motif de ce qu'ils vont faire
  (`alignement`, `couverture`, `fermeture_axe`), jamais `retour` sans avoir perdu un duel.
```
```
Commande à copier : ./simu match --graine 42
Ce que tu dois voir : `Empreinte : 5f64.729b.7f25`, puis à la fin `Relais de compensation (R106, cas (e)) : 200 ;
  désignations où un joueur dépassé a cédé la place : 655` et `Retours de ligne en course (R107) : 8031 joueurs-pas
  (803,1 s de course cumulées)`.
Si tu vois autre chose : copie l'écran et donne-le au CEO.
```
```
Commande à copier : ./simu verifier
Ce que tu dois voir : `RÉSULTAT : TOUS LES TESTS PASSENT (1535 sur 1535).`
Si tu vois autre chose : copie l'écran et donne-le au CEO.
```

À VALIDER PAR RAPHAËL :
- point 105 : le défenseur de la ligne qui revient en courant garde l'étiquette de ce qu'il va faire ;
- toujours ouverts : 72 (`compensation.marge` = 1 m, sans source), 103 (le moment du relais), 104 (le couvreur dépassé hors de la ligne revient au trot).

CE QUI RESTE :
- s55-fort : design-tactique doit prendre acte que l'attendu reposait sur une erreur de mon rapport du tour 1 (doute 1).
- Signal pour design-equilibrage : moins de défenseurs dans le triangle et moins de tirs contrés qu'avec R114. Ce n'est plus l'effet du motif.
- `./simu lot --matchs 100` n'a pas été relancé (plus d'une heure). Le LISEZMOI ne cite aucun nombre du lot qui dépende de ce changement.
- Les empreintes sont à retrouver sur le Mac.
- Rien n'est commité, comme demandé.
