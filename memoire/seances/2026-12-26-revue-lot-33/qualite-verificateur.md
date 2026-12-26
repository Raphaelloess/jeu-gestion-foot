# Vérification : lot 33 (R242 ballon contré dévié), 2026-12-26

VERDICT : OK avec 4 réserves non bloquantes (tout est éteint par défaut ; rien corrigé, rien commité, branche inchangée).

## Refait
- Éteint : graine 42 = 6adb.4c65.52ef, graine 18 = 6902.564c.223a. Conformes.
- Rejeux (un par un) : graine 4 `--a 04:03` (plus12 + R242) = 04f3.ea62.edb2, « Identique au journal enregistré : OUI » ; graine 1 `--a 05:14` = a25c.ab5f.cde5. Conformes. lot-33.csv redonne les mêmes empreintes (graine 4 et 1). La configuration plus12 de lot-33*.csv a les 16 empreintes de lot-32*.csv (identiques).
- Tests : TestsDuLot33 = 16 réussis ; avec les trois classes de comptes de réglages et TestsDuMoteurAgents : 104 réussis, 0 échec. 323 lu dans `ValeursDeLaSpecification`, `Assert.Equal(323, …)` et le LISEZMOI. Suite complète non lancée (consigne). Les « 498 cas » du LISEZMOI (lots 23, 25, 31, 32, etc.) ne sont pas refaits.
- Tableau (§4) : `resume_du_lot_33.py` sur lot-33.csv + lot-33-graines-9-16.csv : toutes les lignes tombent juste (corners 1,31 → 1,69 → 1,66 ; tirs contrés 2,47 / 2,75 / 2,22 ; tirs 15,38 / 14,84 / 15,38 ; buts 1,66 / 1,50 / 1,88 ; penaltys 0,22 / 0,22 / 0,19 ; fautes 12,19 / 11,44 / 12,25 ; passes 494 / 489 / 505 ; centres reçus 172/747, 160/825, 184/777). Huit graines seules : 1,31 et 1,31 ; 1,88 et 1,50 ; 1,81 et 1,50 : conformes. Diagnostic (.txt de ballon_contre.py) : 20 / 17 / 11 tirs contrés, 0,0 / 0,53 / 0,68, angles 90 et 106 ; centres 11 / 17 / 10, 0,30 / 0,30 / 0,55 ; têtes 50 / 46 / 36 ; corners 14 / 19 / 6 (1,75 par équipe : juste) ; « 0,50 de face » : 0,50 dans les trois cas de face du CSV. Texte « 2,75 par match » = 11 / 4 : juste.
- Cinq réserves des lots 31 et 32 : (1) rouges script / balayage : définie, juste ; (2) « 85 % » : remplacé par estimation 76 % (8,5 sur 11,2), aux trois endroits (texte, retour d'expérience, « À valider » n° 2) ; (3) jaunes « au-dessus de la fourchette » : corrigé, y compris la ligne « Ce qui n'est pas fait » ; (4) limites L32-1 et L32-4 ajoutées ; (5) le 61,8 donné pour un match sans intervalle : corrigé. Les cinq sont bien corrigées.
- Aucun `Math.Min`/`Math.Max` ajouté (diff src et tests), aucun `@@TESTS@@`. Modules touchés : tous listés au LISEZMOI (État, MoteurAgents, NomsDesReglages, agents.json, Interrupteurs, Plans, Physique ×4) ; aucun module hors liste, aucun module de la Décision. Aucun tirage de plus (le tirage z du contrôle est pris quand même : vérifié dans le diff de LeBallonJoue.cs). Retour d'expérience (étape 6) présent.
- `/tmp/simu-tests-*` : 36 créés par mes tests, supprimés (0). Mes rejeux ont réécrit des journaux de `jeu/sorties/` (hors dépôt, `git status` propre).

## Le tir contré de la graine 4 à 04:03 (pas 2437 à 2445)
Lu dans match-4.journal.jsonl : tir du B10 à 23 m/s depuis (−29,4 ; 24,2), le ballon file vers (−37,4 ; 19,8) ; au pas 2441 il est à (−38,83 ; 19,01), le rond 4 de A est à (−39,3 ; 19,15), soit 0,5 m (rayon de contre). Ballon avant (−2,0 ; −1,1) par pas, après (+0,3 ; −1,8) : calculé à la main avec e = 0,5, c'est exactement la formule. Il repart sur le côté à ~18 m/s, hauteur 0,36 m, et A3 le contrôle à 6 m au pas 2445. Naturel : un tir qui frappe la jambe d'un défenseur de face-oblique change de direction et garde une grande part de sa vitesse, sans s'arrêter ; la vitesse 23 → 18 m/s est un peu haute pour un contact de face-oblique (e = 0,5 sans source) mais crédible. À l'œil, rien d'aberrant.

## Jugement : « allumer R242 et retirer R217 »
- Allumer R242 : défendable (un ballon qui s'arrête net n'existe pas) mais l'effet sur les corners n'est pas séparé du bruit (1,31 → 1,66, erreur-type ~0,38 : le LISEZMOI le dit honnêtement) ; allumer est un choix de principe, pas de mesure. Valeur 0,5 sans source (L33-1, bien signalée).
- Retirer R217 : pas de trou dans le moteur. R217 (`Lot16.TirDevie`) n'est PAS dans plus12 (la liste candidate-plus12.txt ne contient ni r217 ni lot-16) : la référence ne l'utilise pas, et quand R242 est allumée elle passe avant R217 (`return` avant la branche R217). Mais retirer R217 du code demandera : le drapeau `lot-16` agrégé (MoteurAgents.cs l. 883 : il inclut AvecTirDevie), le réglage `tir_devie.part_vitesse` (lot 25) et les tests du lot 16/25 qui le visent, et le compte de réglages (323 baisserait) ; `ballon.rebond` et `ballon.conservation_rebond` servent aussi au sol, à garder. Ce n'est pas fait, et le LISEZMOI le laisse bien à Raphaël (« À valider » n° 4).
- Une différence de comportement à connaître : un ballon qui s'éloigne déjà du joueur garde 0,6 de sa vitesse en R217 mais passe sans contre en R242. Testé, noté ; sans effet mesuré (aucun des 20 contreurs à moins de 0,5 m du tireur).

## Réserves non bloquantes
1. `src/Match.Agents.Physique/LeBallonContre.cs` (en-tête) dit « 0,3 m/s après le contact pour 20,9 avant » ; LISEZMOI et .txt disent 0,0 m/s. Corriger l'en-tête en 0,0.
2. Formulation « R217 ... elle la remplace » (LISEZMOI, règle et « À valider » n° 1) : R217 n'est pas dans la référence plus12, donc rien à « remplacer » dans le jeu allumé ; préciser « la référence n'a jamais allumé R217 ».
3. LISEZMOI l. 3366 (lot 24) : « Les jaunes sont au haut de la fourchette (2,5 pour 1,6 à 2,4) » : 2,5 est au-dessus ; même défaut que la réserve 3 des lots 31 et 32, resté dans un lot plus ancien. Facultatif.
4. « 498 cas, 498 réussis » : non refait par moi (consigne : pas de suite) ; j'ai refait 104 sur les classes citées.

FAIT : lot 33 relu : empreintes, deux rejeux, 16 tests + comptes, tableau recalculé, 5 réserves vérifiées, tir contré lu et recalculé, jugement R242/R217. OK, réserves non bloquantes.
FICHIERS : memoire/seances/2026-12-26-revue-lot-33/qualite-verificateur.md
COMMENT VÉRIFIER : `./simu match --graine 42` (6adb.4c65.52ef) ; les deux `./simu rejouer` du LISEZMOI « Pour le regarder » ; `python3 -I specs/moteur-de-match/calculs/resume_du_lot_33.py qualite/balayage/2026-12-23/lot-33.csv qualite/balayage/2026-12-23/lot-33-graines-9-16.csv`.
