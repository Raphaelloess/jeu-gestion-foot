# Vérification : lot 34 (R243 têtes de dégagement), 2026-12-26

VERDICT : OK, avec 3 réserves non bloquantes (éteint par défaut ; rien corrigé, rien commité, branche inchangée).

## Refait
- Éteint : graine 42 = 6adb.4c65.52ef, graine 18 = 6902.564c.223a. Conformes.
- Rejeu (un seul, le 16:18 est dans le même match) : graine 1, plus13 + r243, Empreinte fb43.db2c.16a6, « Identique au journal enregistré : OUI ». Conforme. Les trois autres graines et plus13 seul (graines 2 à 4) non rejouées ; les 16 graines de lot-34*.csv ne sont pas refaites.
- Tests : TestsDuLot34 = 26 réussis ; avec les trois classes de comptes de réglages : 114 réussis, 0 échec. 329 lu dans `Assert.Equal(329, …)` (TestsDeLaPhysiqueMinimale l. 95) et au LISEZMOI (l. 4409). Les « 549 cas » du LISEZMOI ne sont pas refaits (pas de suite complète).
- Tableau : `resume_du_lot_34.py` sur lot-34.csv + lot-34-graines-9-16.csv : corners 1,66 → 2,12 ; touches 7,31 [6,39 ; 8,24] → 10,41 [9,21 ; 11,60] ; sorties de but 10,09 → 10,38 ; tirs 15,38 → 14,53 ; buts 1,88 → 1,69 ; penaltys 0,19 → 0,25 ; fautes 12,25 → 11,75 ; passes 505 → 505 ; centres reçus 184/777 (23,7 %) → 165/845 (19,5 %). Toutes justes. Huit graines seules : 1,81 / 1,50 et 2,00 / 2,25 : justes. Diagnostic (lot-34-tetes-r243-graines-1-a-4.txt) : 74 têtes ; vitesse 17,9 (14,9 à 20,1) ; portée 30,5 (21,6 à 35,7) ; destinations touche 30, sortie de but 9 (corners 9) : 39/74 = 52,7 % : juste. Direction avant/côté/arrière 39 / 32 / 3 : juste.
- Marqueurs : aucun `@@TESTS@@`. Aucun `Math.Min`/`Math.Max` dans LesTetesDeDegagement.cs, InterrupteursDuLot34.cs, TestsDuLot34.cs (le code emploie `Maths.Borner`). Modules touchés : tous ceux de la liste « Modules touchés » existent (clé dans Interrupteurs.cs l. 85, plan lot-34 dans Plans.cs l. 212, branches dans JeuDeTete.cs l. 431 et LesSortiesDeLaDefense.cs l. 103) ; aucun module de la Décision. Le lot 33 est resté à « 323 », le lot 34 dit 323 → 329 : cohérent. Retour d'expérience (étape 6) présent (a à e).
- `/tmp/simu-tests-*` : 33 créés par mes tests, supprimés (0). `git status` : propre. Les rejeux ont réécrit des journaux de `jeu/sorties/` (hors dépôt).

## Journal de la graine 1
- 02:49 (pas 1697) : le rond 3 de A dégage de la tête sans duel depuis (−35,8 ; 4,6), hauteur 1,14, point visé (−15,8 ; 30,7) : 33 m, vers l'avant (A attaque vers +x) et large : la formule du LISEZMOI (12 + 0,3×15 + 0,5×6,4 = 19,7 ≈ 19,8) tombe juste. Crédible : un dégagement long vers le couloir.
- 16:18 (pas 9785) : le carré 5 de B gagne un duel, dégage à 2,08 m, point visé (57,5 ; 12,9), soit vers sa propre ligne de fond (le ballon revient d'où il vient, R224). Le ballon_mort `sortie_de_but` (equipe_remise A) tombe au pas 9801 en (52,5 ; 14,9) : corner pour A, hors des buts (y = 14,9). Crédible : une tête défensive qui s'envole derrière la ligne de fond est courante dans le réel.

## Jugement
1. « Un dégagement de 22 à 36 m avec 35° de dispersion peut finir dans son propre but, aucune garde » : acceptable. Le but fait 7,3 m sur 68 m de large ; il faudrait la bonne direction vers le but ET un tir moyen vers son propre but, alors que la direction moyenne (R111) est « loin du but », et que R224 la renvoie d'où le ballon vient. Mesuré : 0 but contre son camp sur 74 têtes. Un vrai dégagement raté peut aussi finir au fond de ses filets : ce n'est pas absurde. Non bloquant. Seule réserve : « 0 sur 8 buts » repose sur quatre journaux, à recompter sur un balayage plus large avant d'allumer.
2. 53 % de sorties (30 touches, 9 corners sur 74) : plausible mais haut. Les 74 têtes sont dans la zone de danger, dégagées pour s'éloigner, donc la touche est l'issue normale ; mais 40 % de touches pour 22 à 36 m d'un dégagement de la tête est plutôt à la limite haute du réel (sans chiffre de source : tetes.* SANS SOURCE, le LISEZMOI le dit). Le premier réglage donnait 49 sur 70 en touche et a été écarté : bonne démarche. Les touches montent de 7,3 à 10,4 par équipe et par match, sans réel de référence. À faire chercher par la Recherche avant de figer les valeurs (point 2 de « À valider »).

## Réserves non bloquantes
1. Les valeurs `tetes.*` n'ont aucune source (L34-1 à L34-4) : déjà signalé honnêtement ; pas de cible ni de règle bloquée.
2. Le gain visé (corners) n'est pas séparé du bruit (1,66 → 2,12, intervalles qui se recouvrent, 2 corners sur 20 seulement viennent des têtes) : le LISEZMOI le dit clairement ; la reco « l'allumer » est un choix de principe, pas de mesure.
3. Le texte de la section 1 du tableau dit « 9 de ces sorties sont des corners (1 avant) » : non vérifié à la lettre (le .txt donne 9 corners sur 74) ; sans effet.

FAIT : lot 34 relu : empreintes éteintes, rejeu graine 1, 26 tests + 114 avec les comptes, 329, tableau recalculé, journal lu à 02:49 et 16:18, jugements rendus. OK, réserves non bloquantes.
FICHIERS : memoire/seances/2026-12-26-revue-lot-34/qualite-verificateur.md
COMMENT VÉRIFIER : `./simu match --graine 42` depuis jeu/ (6adb.4c65.52ef) ; les deux `./simu rejouer` du LISEZMOI « Pour le regarder » (fb43.db2c.16a6) ; `python3 -I specs/moteur-de-match/calculs/resume_du_lot_34.py qualite/balayage/2026-12-23/lot-34.csv qualite/balayage/2026-12-23/lot-34-graines-9-16.csv`.
