# Vérification : lot 62 (R294, R295), dernier commit 31760c9

VERDICT : ACCEPTÉ, avec 2 réserves NON bloquantes (textes à corriger par l'auteur). Conclusion du lot (négatif, ne pas allumer) juste et honnête.

## Ce que j'ai réellement lancé
- `dotnet build tests/Tests.csproj -c Release` : 0 erreur, 5 avertissements, tous dans des fichiers de tests anciens non touchés par le lot (TestsDuLot46, DeLAnticipation, DeLUsure, DuPressingSurLaPasse, DuLot15). Aucun dans les fichiers du lot 62.
- TestsDesInterdits : 223/223 (150 ms). Architecture : 11/11.
- TestsDuMoteurAgents, TestsDesDonneesDuMoteurAgents (comptages, 403 réglages), TestsDeLaPhysiqueMinimale, TestsDuDuelPrevuCommeLeMoteur, TestsDuLot62 sans InterrupteurMatchs : 150/150. TestsDuLot62 = 30 cas listés (29 sans InterrupteurMatchs) : le LISEZMOI est exact. Suite complète non lancée (consigne).
- Empreintes refaites avec `./simu match` : tout éteint 42 = 6adb.4c65.52ef, 18 = 6902.564c.223a ; K15 = 85f2.4d41.9574 ; K15 + R294 + R295 = 7b19.ff49.ebca ; K15 + R295 seule = 1daf.a97b.f3f9 ; `rejouer --a 13:07` : « Identique au journal enregistré : OUI », 7b19.ff49.ebca. Toutes conformes.
- /tmp : 190 dossiers `simu-tests-*` laissés par mes tests, supprimés ; 0 restant, aucun processus en cours, `git status` propre (je n'ai rien modifié).

## Constats
1. Build/tests : conformes.
2. Empreintes : conformes. `ComparerAuMoteur` private -> internal : seul changement du diff dans ce fichier de test (une ligne) ; éteint = empreintes d'avant (42 et 18 identiques), donc rien ne change.
3. Chiffres du LISEZMOI retrouvés exactement dans les fichiers gardés (lot-62-horizon, -notes-horizon, -resume, -resume-journaux, -bilan, -mutations, -empreintes-journaux, -trois-minutes, lot-62.csv ; K15 pris dans lot-61-*) : 62 772 options ; 91,9 % (= 28,4+21,2+35,1+7,2) ; 12,7 % (7 977/62 772) ; 87,9 % ; 0,3 à 0,5 % ; 11,8 % (7 456/63 320) ; +0,031 ; 2,12 % (388/18 324) ; 1 106 = 388 + 718 ; tacles 16,53 -> 23,09 (+6,56, +40 %) ; tirs 20,62 -> 21,84 ; 11-18 m 10,47 -> 11,94 (+1,47 *) ; passes 606,28 -> 592,28 ; arrêts 92,4 -> 106,1 (+13,7) ; vitesse 3,88 -> 3,89 -> 3,96 (3,94 pour le lot 61) ; 44,4 % -> 51,2 % (49,8 / 54,7 / 51,7 / 52,6 / 49,6 % aussi) ; 24 mutants, 24 « Failed! » (tués) ; CSV : R294 et R294+R295 ont la même empreinte sur 16 graines sur 16 ; journaux 16/16 égaux ; trois minutes : 63 vs 56 possessions, 7 vs 2 arrêts, 5 vs 4 arrêts, 13:07,6 (0,5 m), 14:03,9, 15:28,6, 4:47,0. Arithmétique (différences, pourcentages) juste, à l'arrondi près (+0,59 et -0,09 : écarts de 0,01 d'arrondi, normal).
4. Règles fixes / honnêteté : « hypothèse » présent pour L62-1 et L62-2 (LISEZMOI et en-tête de LeLot62.cs) ; R295 signalé quasi inerte (tirs +0,72, tacles +1,09, aucun intervalle hors zéro) ; conclusion « résultat NÉGATIF, ne pas allumer » (L62-3, à décider par le CEO) ; interrupteurs par défaut éteints, un interrupteur n'éteint que sa règle (lu dans `FenetreDuTacle` : fenêtre = int.MaxValue sans règle) ; aucun vrai nom ; aucun réglage ni cible nouvelle. Chemins cités : tous existent ; aucun marqueur `@@` dans le LISEZMOI ; retour d'expérience présent (6 puces) ; commande « pour regarder » relancée et juste. Textes périmés : « 223 cas », « 11 », « 403 réglages », 6 configurations de 55/56/56/57/57/59 lots : exacts.

## À reprendre (non bloquant)
R1. `jeu/LISEZMOI.md`, « Le lot 62 », §2 : « R295 étant toujours d'au moins 9 pas ». Non démontré : le test `R295_LePasJusquaDEstCeluiDuMoteur` couvre 0, 3 et 5 m/s, et les notes montrent des arrivées à 7,0 m/s ; à 7 m/s, 5 m se couvrent en 8 pas environ (arithmétique). Correction : écrire « d'au moins 6 pas (plus que la période de 5), ce qui suffit pour R294 + R295 ≡ R294 », ou montrer le minimum mesuré (ajouter le cas 7 m/s au test). La conclusion (équivalence 16/16) reste vraie.
R2. `jeu/LISEZMOI.md`, §3 « 4:45,4, B9 » : la suite de vitesses donne 7 valeurs (« 4,8 ; 4,2 ; 3,9 ; 1,0 ; 3,0 ; 2,9 ; 2,0 ») ; `lot-62-trois-minutes-graine-1.txt` ligne 110 en a 8 (« 2,0 » deux fois). Correction : ajouter le second « 2,0 ».
R3 (information). La preuve de la suite de 539 tests en 17 min n'est écrite que dans le LISEZMOI, sans fichier gardé ; je ne l'ai pas rejouée (consigne). La suite complète reste due au plus tard tous les 5 lots.

## Signalé hors périmètre
Aucun. Pour Raphaël : rien à valider de neuf ; L62-1 et L62-2 restent des hypothèses, L62-3 (ne pas allumer) est à décider par le CEO.
