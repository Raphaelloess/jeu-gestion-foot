# Vérification : lot 44 (R258 contre-pressing, R259 défenseur de devant, R260 porteur libre), 2026-12-27

VERDICT : À REPRENDRE, pour des textes seulement (2 réserves bloquantes, 4 non bloquantes). Moteur, empreintes, rejeu, tests, mutation et tableaux sont bons. Rien corrigé ni commité, branche claude/project-thread-mftm5h, `git status` propre.

## Refait, un par un
- Éteint : graine 42 = 6adb.4c65.52ef ; graine 18 = 6902.564c.223a. Conformes. Ensemble seul graine 1 = e717.89fa.101e.
- Rejeu `./simu match --graine 1 --lots "$L,r258-...,r259-...,r260-..."` : d262.6f1e.fe08. Script `minutes_a_regarder_lot_44.py` : 15:02,4 (B perd à u = 45, 4 presseurs sur 4, pas repris) ; 113 pertes sur 138 avec 2 presseurs ou plus ; 8 arrêts de 1,5 s ou plus, plus long B10 2,5 s à 52:55,9 ; 50:17,3 A6 15,0 s, 43 m, adversaire à 3 m 92 % ; 78 possessions. Sans règles (e717) : 0 sur 134, 28:27,4 A6 immobile 3,8 s, 38 arrêts, 80 possessions. Tout conforme. `rejouer --a 15:02` non lancé.
- `dotnet test --filter TestsDuLot44` : 11 réussis, 0 échec (29 min 2 s). Comptes de réglages : agents.json = 355 (script), `Assert.Equal(355)` (PhysiqueMinimale l. 103), `ValeursDeLaSpecification = 355` ; les 7 clés et leurs 6 points L44-1 à L44-6 présents.
- Mutation du défaut d'initialisation : copie du code dans /tmp (supprimée), `perte == long.MinValue` retiré de LeLot44.cs l. 124 : le test `CeQuiLArreteLeContrePressing` ÉCHOUE ; sans mutation il passe. Défaut gardé par test et mutation.
- Chiffres : `resume_du_lot_44.py csv ...` relancé : sortie IDENTIQUE à lot-44-resume.txt. Tableau 16 graines (tirs 12,38 / 14,62 / 13,72 / 14,72 / 16,56 / 18,72 / 23,91 ; +4,19 * ; +5,19 *, buts, centres, corners, passes, précision, fautes, tacles) : juste. Journaux 1-4 (lot-44-journaux*.txt) : 19,0 % → 15,2 %, 1,51 → 2,81/2,86 presseurs, arrêts 102 → 37,8/45,0, immobile 17,2 → 8,3 %, 3,45 → 3,54 m/s, 138,0 → 141,3 km, tacles 7,88 → 5,62, interceptées 16,3 → 7,6 % : justes. Diagnostics : 17,2 %, 23,6 %, 78 % de 391, 102,0, 1,51, −2,8 / −3,8 / −6,9 m, 19,1 %, 81 par match, 68 dégagements (49/25/16/10 %), 51 %, 21°, 66 tirs, passes lobées 0,4615 : justes. 44,1 passes écran par équipe = 353/8 : juste. Journal graine 1 : A5 pas 6670 pression 1,0, adversaire 1,46 m : juste.
- Fichiers cités (mecanisme et commentaires de code) : tous existent, dont la source FA (recherche/tactique/02, D3, « cinq secondes », l. 86), D14 2,49 s, table 05 ligne 29 (108 à 115 km), 08 et 13 tactique, s125.json. Pas de `@@TESTS@@`, pas de Math.Min/Max, modules touchés = `git show --stat`, retour d'expérience présent, clés et plan `lot-44` présents.
- Disque : 171 /tmp/simu-tests-* avant, 171 après ; rien de moi à supprimer.

## Honnêteté : oui
« à ne pas allumer sans décision » dans le titre ; L44-1 à L44-6 « SANS SOURCE » (json, LISEZMOI, code) ; « R259 ne change pas les longues possessions / le porteur entouré n'est toujours pas stoppé » écrit ; A5 contre « 2 » de Raphaël signalé ; résultat négatif (reprise −3,8 *, tirs +4,19 *) écrit.

## À reprendre
Bloquantes (texte)
1. `LISEZMOI.md` section 1 (a) : « le moteur court au moins 26 % de plus » : faux. 138,3 / 115 = +20 % et 138,3 / 108 = +28 % (138,3 / 111,7 = +24 %) ; 26 % ne sort d'aucune valeur. Écrire « de 20 à 28 % de plus (138,3 contre 115 à 108 km), davantage encore par minute (64,6 min d'horloge contre 90) ». Au passage, `diagnostic_lot_44.py` l. 228 et lot-44-diagnostic-1-4.txt disent « sur 105 min » alors que l'horloge moyenne est de 64,6 min (39 547 pas pour la graine 1) : corriger l'étiquette.
2. `LISEZMOI.md`, lecture « Le porteur entouré (R259) » et « Tirs » : 29,0 → 34,8 (plus de 8 s, R259 seule), 27,0 (trois), 74,5 (≥ 5 s avec adversaire à 3 m, trois), 3,4 % → 2,7 % et 55,0 % (pressing/engagement), et « passes vers la surface 9,91 → 12,97 (+3,06 *) » ne sont dans AUCUN fichier gardé (lot-44-*.txt, CSV) ; seul le 29,0 y est. Pour 9,91 → 12,97 : le CSV donne `passes_entrant_surface` 21,75 → 26,0 par match (10,9 → 13,0 par équipe), pas 9,91. Garder les sorties du diagnostic sur journaux R259 et trois règles (ou retirer les chiffres) et dire quelle colonne donne 9,91.
Non bloquantes
3. `agents.json` « contre.duree » et commentaire de LeLot44.cs (en-tête) : « s'éloignent de 3,8 m ; repris dans 12 % des pertes » : ce sont les valeurs du tiers offensif ; sur toutes les pertes : −2,8 m et 19,1 %. Écrire « dans le tiers offensif ». De même « 98 arrêts d'au moins 1 s » (json « avance.distance_libre » et code) = 97,8 avec décision ; le LISEZMOI dit 102,0 : préciser « 98 avec décision, 102 en tout ».
4. `LISEZMOI.md` « Les tests » : « 8 tests, 11 cas » : il y a 9 méthodes (8 Fact + 1 Theory à 3 valeurs) = 11 cas. Écrire « 9 tests, 11 cas ».
5. `LISEZMOI.md` tableau des journaux, ligne « + R246 + R252 + les trois », passes interceptées : « 7,8 % » ; le fichier donne 7,62 : « 7,6 % ».
6. Le LISEZMOI ne dit pas que `rejouer ... --a 15:02` n'a pas été relancé par la Qualité ; sans conséquence (même moteur).

## À signaler (hors de ma spécialité)
Lot négatif honnête : R258 met les presseurs mais ne reprend pas plus (−3,8 *), tire plus ; R259 ne stoppe pas le porteur entouré (le désigné seul tacle) : relève de `design-tactique` ; la décision d'allumer revient à Raphaël.

FAIT : lot 44 relu et rejoué : empreintes éteintes, d262.6f1e.fe08 et 5 scènes, 11 tests réussis, mutation attrapée, 355 réglages, tableaux recalculés.
FICHIERS : /home/user/jeu-gestion-foot/memoire/seances/2026-12-27-revue-lot-44/qualite-verificateur.md
COMMENT VÉRIFIER : depuis jeu/ : `./simu match --graine 42` (6adb.4c65.52ef) ; la commande « Pour regarder » du LISEZMOI (d262.6f1e.fe08) ; `python3 -I specs/moteur-de-match/calculs/minutes_a_regarder_lot_44.py jeu/sorties/matchs/match-1.journal.jsonl`.
À VALIDER PAR RAPHAËL : L44-1 à L44-6 (aucune source) ; allumer ou non R258 (presse sans reprendre) ; numéro A5 / « 2 ».
CE QUI RESTE : suite complète, tests des lots 41 à 43 non relancés ; diagnostic sur journaux R259 non rejouable (aucun journal gardé).
