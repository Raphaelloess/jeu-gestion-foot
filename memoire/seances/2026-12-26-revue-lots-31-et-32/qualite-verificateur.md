# Vérification : lots 31 (R238, R240) et 32 (R241), 2026-12-26

VERDICT : OK avec 5 réserves non bloquantes (tout est éteint par défaut, rien ne touche au jeu). Rien corrigé, rien commité.

## Refait
- Éteint : graine 42 = 6adb.4c65.52ef, graine 18 = 6902.564c.223a. `git status` propre, branche inchangée.
- Rejeux : lot 31 graine 1 `--a 00:11` (plus11 + r238) = b096.9def.0dbb ; R240 `--a 02:32` = 2ecf.2ac3.ed45 ; lot 32 graine 2 `--a 54:53` (candidate-plus12) = e0b7.8baa.8c81. Les trois conformes.
- Tests : TestsDuLot31 10/10, TestsDuLot32 28/28 ; avec les trois classes de comptes de réglages : 126 réussis, 0 échec ; 322 lu dans les tests (`Assert.Equal(322…)`, `ValeursDeLaSpecification = 322`). Suite complète non lancée (consigne).
- Chiffres : `comparer_lot_31.py resume` et `resume_du_lot_32.py` redonnent toutes les lignes des tables ; recalcul direct des CSV : lot 32 R241 11,31 / 13,06 / moyenne 12,19 ; jaunes 1,94 / 3,06 / 2,50 ; penaltys 3+4 = 7 contre 2+5 = 7 (0,22 et 0,22) ; plus11-16.csv (graines 33 à 48) 8,03 / 1,25 / 0,22 (7). Lot 31 : penaltys 12 contre 2, fautes, tirs, buts conformes. Tables par zone du coût d'une perte : 7,59 ; 61,8 ; 75,75 ; Q 0,0438 → 0,0470 : conformes aux CSV. Diagnostic graines 1 à 4 : 35 retenues, 11,5 fautes, 4,38 retenues, 6,12 retards, 1,62 jaune : conformes ; 22 retenues de dos, 7 jaunes, tous de dos et à 4,5 m/s ou plus.
- Phrases corrigées du lot 30 : titre, section 2, « Ce qui n'est pas fait » et en-tête de `LeLot30.cs` : corrigés, citent la 5e zone (7,59 pour 75,75). Plus de « aucun défaut mesuré ».
- Pas de `Math.Min`/`Math.Max` ajouté (diff src), aucun `@@TESTS@@`. Module hors ligne touché : `src/Lot/RenduDuLotDifferencie.cs` (ligne « par type » : la retenue n'y figure que s'il y en a eu) : annoncé au LISEZMOI, changement de 2 lignes, écran d'un match éteint inchangé. Retour d'expérience présent aux lots 31 et 32 (étape 6 faite).
- `/tmp/simu-tests-*` : 35 dossiers créés par mes tests, supprimés (0).
- Réserve de méthode : mes rejeux ont réécrit `jeu/sorties/matchs/match-1/2.journal*.jsonl` (hors dépôt).

## Rejeu de la graine 2 à 54:53 (pas 32930)
Journal : faute du rond 7 (A) sur le carré 11 (B), `retenue:true`, jaune `par_derriere`, ballon mort, coup franc B, à 21,5 m de l'abscisse 0, soit 31 m du but. Positions au pas précédent : porteur (21,51 ; −0,31), vitesse 5,7 m/s ; défenseur (21,61 ; −1,80), à 1,49 m (limite de la portée 1,5). Le défenseur est à côté et un peu derrière la direction de course : une main sur le maillot d'un joueur qui file. Réaliste. Réserve : à 1,49 m pour 1,5, c'est le bord de la portée ; un jaune « par derrière » pour une retenue latérale est généreux (le test « de dos » vient de l'angle du duel, pas de la position sur le terrain).

## Les trois jugements demandés
(a) « Aucune retenue dans la surface » : faible raison, pas un biais prouvé. Le coefficient 0,2 divise la chance dans la surface, et l'échantillon est petit (35 retenues sur 4 matchs, aucune faute dans la surface aussi sans R241 : 0 sur 8 matchs). Au rythme réel (~1 faute sur 80 dans la surface) on en attendrait ~1 sur 92 fautes : 0 est compatible. Mais aucune retenue à moins de 31 m (35 retenues : la plus proche 31,0 m ; 2 seulement à moins de 40 m) est moins sûr : entre 16,5 et 31 m le coefficient ne joue pas, et le porteur frappe (exclu) ou dispute un duel (exclu) souvent là. La phrase « le rouge ... que la retenue n'atteint pas » énonce comme structurel ce qui est un échantillon. À mesurer sur 16 graines : retenues par distance au but. Non bloquant.
(b) Jaunes 2,50 [1,93 ; 3,07] sur 16 graines et 3,06 sur 9 à 16 : au-dessus de la fourchette 1,6 à 2,4, pas « haut de la fourchette » (« Ce qui n'est pas fait » le dit ainsi : à reformuler). Le LISEZMOI le signale déjà (point 2 et « Ce que disent ces chiffres »). Non bloquant, à reprendre avant d'allumer : la vitesse lancée (4,5 m/s) a été réglée sur 8 graines.
(c) « 12,19 fautes et 0,22 penaltys inchangés » : tient sur les CSV (7 penaltys sur 32 équipes-matchs dans chaque cas, 3+4 contre 2+5). Mais c'est une absence de différence non démontrée, pas une démonstration : intervalles [0,00 ; 0,44] et [0,06 ; 0,37], et les graines 1 à 8 seules donnent 0,12 → 0,19.

## Réserves non bloquantes
1. Rouges : le script `diagnostic_des_fautes.py` compte un « deuxieme_jaune » comme rouge, le balayage comme jaune seulement. Graine 3 R241 : 2 rouges au script, 1 au balayage. Le LISEZMOI cite 0,25 rouge (graines 1 à 4, script) et 0,03 (balayage) sans le dire, et « R241 ne change pas les rouges » est donc imprécis. Préciser la définition.
2. « 85 % des fautes restent des tacles en retard » (retour d'expérience, lot 32 ; « À valider » n° 2) : 8,5 sur 11,19 donne 76 %, et aucun CSV gardé ne décompose le réglage 0,75 / 0,9 par origine. Soit 76 %, soit garder la preuve.
3. « jaunes ... haut de la fourchette » : 2,50 est au-dessus de 2,4 (voir (b)).
4. Retenue au bord de la portée et jaune de dos (voir le rejeu) : à noter dans les points sans source L32-1 à L32-4.
5. Lot 31 : le tableau « 80 à 100 % » dit « (de 50 à 101) » : correct, mais le rapport avec R238 (61,8) repose sur 1 340 options : intervalle non donné. Facultatif.

FAIT : lots 31 et 32 relus : empreintes, trois rejeux, 38 tests, chiffres refaits sur les CSV, phrases du lot 30, trois jugements. OK, réserves non bloquantes.
FICHIERS : memoire/seances/2026-12-26-revue-lots-31-et-32/qualite-verificateur.md
COMMENT VÉRIFIER : `./simu match --graine 42` ; les trois rejeux du LISEZMOI ; `python3 -I specs/moteur-de-match/calculs/resume_du_lot_32.py qualite/balayage/2026-12-23/lot-32.csv qualite/balayage/2026-12-23/lot-32-graines-9-16.csv`.
CE QUI RESTE : réserves 1 à 5 (auteur) ; mesure des retenues par distance au but sur 16 graines ; jaunes à reprendre (design-equilibrage).
