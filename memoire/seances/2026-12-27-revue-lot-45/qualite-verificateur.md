# Vérification : lot 45 (R261 passe sûre, R262 dégagement à 49°, R263 deuxième défenseur), 2026-12-27

VERDICT : ACCEPTÉ avec 3 réserves non bloquantes (textes). Aucune réserve bloquante. Rien corrigé ni commité, branche claude/project-thread-mftm5h, `git status` propre.

## Refait, un par un
- Éteint : graine 42 = 6adb.4c65.52ef ; graine 18 = 6902.564c.223a ; ensemble seul graine 1 = e717.89fa.101e. Conformes.
- Rejeu avec les trois (graine 1) : 4a4f.d52d.b00d. `rejouer --a 0:33` : « Identique au journal enregistré : OUI ». Script minutes_a_regarder_lot_45.py : 0:33,4 B4 vers le 1 (réussite 0,71, adversaire du receveur à 10,4 m) ; 34:09,8 A3 angle 49°, sortie ; 0:05,3 A11 tacle le 10, ballon gagné ; 13 décisions R261, 9 dégagements R262, 16 tacles sur 25 : tout conforme. Les empreintes intermédiaires (80e4.2f67.a48f, 0320.299c.e65d, 0ff9.07c0.2b00) et graines 1 à 4 avec les trois (4a4f, d2e4, 3bb5, c125) sont dans lot-45.csv.
- Tests : 26 cas (TestsDuLot45 : LeDegagementEnDernierRecours, LeDegagementVersLaTouche, LeDeuxiemeDefenseurTacle, ClesEtPlan, 3 ValeurRefusee ; TestsDesDonneesDuMoteurAgents) puis 27 cas (les trois « ce qui l'arrête », ReglagesLusAvantLEntete, TestsDuMoteurAgents) : 0 échec. `InterrupteurMatchs` (match complet, 28 min) non relancé : je l'ai remplacé par les empreintes 42/18 à la main.
- Comptes de réglages : agents.json = 357 (script Python, clés de `valeurs`) ; `Assert.Equal(357)` (PhysiqueMinimale l. 104) ; `ValeursDeLaSpecification = 357` ; LISEZMOI 357 (plus « 355 avant »). Plus aucun « 355 » périmé hors historique. Pas de `@@TESTS@@`.
- Chiffres recalculés : `resume_du_lot_45.py csv ...` relancé : sortie IDENTIQUE à lot-45-resume.txt. Tableau 16 graines juste (tirs 12,38 / 12,44 / 13,59 / 12,97 / 13,12 / 17,25 / 16,78 / 18,72 / 21,94 ; buts 1,56 ... 2,78 ; corners 3,06 ; passes reçues 79,0 à 88,9 %) ; écarts : dégagements −4,34 * et −4,03 * ; touches +2,34 * (R262 seule) ; tacles +3,78 * / gagnés +2,09 * (R263), +2,00 * (trois) ; R262 buts +0,59 [−0,01 ; +1,20], centres +2,50 * ; tirs +0,75 [−0,81 ; +2,31] pour les trois (contient zéro) ; +5,16 [+2,10 ; +8,21] * avec R246+R252 ; [19,40 ; 24,48] ; 21,94 tirs 2,78 buts.
- Journaux (lot-45-journaux-1-4.txt) : 16,3 / 15,5 (−0,85 *) / 16,2 / 15,4 / 7,6 / 7,3 % interceptées ; reprise 19,0 / 17,9 (n.s.) / 15,1 (−3,89 *) ; sortie 31 → 50,7 (+19,7 *), reçue 12,8 → 6,4 (−6,4 *), contrée 37 → 26,7 (n.s.) ; tirs après passe 74,7 → 66,0 (−8,7 *) : justes. Diagnostic : 103 dégagements, 68 par la note, 35 libres et sûrs (51,5 %), note 0,0053, 0 arrivée ≥ 25 m, 49/25/16/10 % ; avec R262 : 76 / 38, 52,6 % [41,6 ; 63,5], 30,4 m, 12,6 m, 3,7 m, 1,3 m, reçue 6,6 %, 0 libre sur 38 : justes. Wyscout : 14,56 ; 92,9 % ; 42,7 / 40,5 / 16,2 % ; médiane 49° (24 ; 84) ; 83,3 % ; 8,2 → 23,1 m ; 46,1 % ; 39,7 % ; 17,3 % ; 11,6 m ; cadrés 42,7 / 47,8 / 41,7 % ; 12,4 + 26,6 = 39 % ; 264 552 duels, 72,44, 2,1 % ; 11,08 tirs : justes. Arithmétique : 103/8 = 12,9 ; 68/4 = 17 ; 35/68 = 51,5 % ; 21,94 − 16,78 = 5,16.
- Fichiers cités : recherche/tactique/02 (D9, D10, phrase « premier passeur sous pression joue souvent court » l. 111), 05 (H1, H2 « clear back the way the ball came, or into space » l. 37), statistiques/08, les 8 fichiers lot-45*, les 4 programmes, qualite/balayage/.../candidate-ensemble.txt : tous existent. Commentaires de LeLot45.cs et mecanisme json à jour. Modules touchés = `git show --stat HEAD`. Retour d'expérience présent.
- diagnostic_lot_44.py l. 228 : `\'horloge` bien protégé ; syntaxe valide ; il s'exécute (lancé sur le journal de la graine 1 : imprime « sur l'horloge du match (64,6 min) : 3.42 m/s »). Correction hors lot déclarée dans le LISEZMOI.
- Disque : 171 /tmp/simu-tests-* avant, 171 après ; rien de moi à supprimer.

## Honnêteté : oui
« éteint par défaut » dans le titre ; L45-1 « SANS SOURCE » (json, LISEZMOI, code) ; R262 côté = hypothèse ; R263 hypothèse sans source ; périmètre des 14,56 dégagements réels différent signalé ; frappe en une touche : aucune règle, justifiée par 42,7 / 47,8 % ; « une mesure construite par la règle n'est pas une preuve » (0 sur 38) ; R262 dépasse le réel (52,6 contre 39,7) écrit ; mutation sans preuve (exclusion du désigné) avouée ; tests ciblés seulement, écrit.

## Réserves non bloquantes (textes)
1. LISEZMOI « Les tests » : « 8 tests, 11 cas » : il y a 9 méthodes (8 Fact + 1 Theory à 3 valeurs) = 11 cas. Écrire « 9 tests, 11 cas » (même erreur qu'au lot 44, déjà signalée).
2. LISEZMOI « Modules touchés » : « trois tests de comptage 355 → 357 » : TestsDuMoteurAgents.cs n'a pas de compte, seulement la liste des réglages lus (ajout de ReglagesDuLot45). Écrire « deux tests de comptage (357) et la liste des réglages lus ».
3. La commande « Pour regarder » n'affiche pas la ligne « (0) premier pas où une trame diffère » (le script ne l'imprime qu'avec une référence) alors que lot-45-minutes-graine-1.txt la contient ; le LISEZMOI cite pourtant « 0:05,3 premier pas où ce match diffère ». Préciser que cette ligne vient de la sortie gardée, ou donner l'argument de référence.

## À signaler (hors de ma spécialité)
Lot de mesure honnête : R263 pousse les tacles à 19,2 (au-dessus de 15 à 18), R262 sort trop de ballons, R246+R252 gardent 21,9 tirs : décisions d'équilibrage et de Raphaël (L45-1, côté R262, R263 à allumer ou non), rien à y faire pour la Qualité.

FAIT : lot 45 relu et rejoué : empreintes éteintes, 4a4f.d52d.b00d et 3 scènes, tests ciblés réussis, 357 réglages, tableaux et diagnostics recalculés, script du lot 44 exécutable.
FICHIERS : /home/user/jeu-gestion-foot/memoire/seances/2026-12-27-revue-lot-45/qualite-verificateur.md
COMMENT VÉRIFIER : depuis jeu/, `./simu match --graine 42` (6adb.4c65.52ef) ; la commande « Pour regarder » du LISEZMOI (4a4f.d52d.b00d) ; ouvrir sorties/matchs/match-1.html à 0:33.
À VALIDER PAR RAPHAËL : L45-1 (4 m, sans source) ; côté de R262 et angle 49° ; R263 (hypothèse) ; R261 à périmètre égal ; allumer ou non.
CE QUI RESTE : InterrupteurMatchs et suite complète non relancés ; mutations non refaites ; graines 5 à 16 sans journaux.
