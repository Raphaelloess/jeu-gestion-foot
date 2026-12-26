# Vérification : lots 38 (R248 geste de frappe) et 39 (R249 course du défenseur, R250 écran devant la lobée), 2026-12-26

VERDICT LOT 38 : OK (3 réserves de texte non bloquantes, aucune ne change un chiffre).
VERDICT LOT 39 : OK avec 3 réserves non bloquantes (une source mal citée, un libellé de cas 1, un message de test inversé). Rien corrigé, rien commité, branche claude/project-thread-mftm5h inchangée (git status vide).

## Refait, un par un
- Éteint : graine 42 = 6adb.4c65.52ef ; graine 18 = 6902.564c.223a. Conformes.
- Rejeu lot 38 (liste plus16 + r248, graine 1, 30:19) : Empreinte du match rejoué 7e6e.f692.4364. Journal : pas 18194, rond 11 de A en (37,40 ; -0,70), tir, issue contre, contre_par B3, pas_fin 18196 ; trame du pas 18195 : ballon libre, immobile en (37,40 ; -0,70). Conforme. (La ligne « écrite à la fin du journal » affichait 6dcb.cfcc.04c8 : c'est le journal gardé du rejeu d'avant, normal.)
- Rejeu lot 39 (candidate-plus15, graine 1, 52:04) : 9d77.656a.f3d2. Journal : passe de A10 à A11 au pas 31248, touchée par A11 ; distance B4-ballon : 6,70 / 4,80 / 2,99 / 1,31 / **0,50 au pas 31252** / 1,93. Conforme.
- Tests : TestsDuLot38 = 9 réussis, TestsDuLot39 = 14 réussis, 0 échec. Réglages : agents.json = 339 valeurs (compté) ; Assert.Equal(339) dans TestsDeLaPhysiqueMinimale l. 99 ; ValeursDeLaSpecification = 339 ; au commit du lot 38 : 336 valeurs et Assert 336. Conformes.
- Chiffres : resume_du_lot_38.py (lot-38.csv + lot-38-graines-9-16.csv) et la variante plus17, et resume_du_lot_39.py : sorties identiques mot pour mot aux copies .txt. Lot 38 : tirs 23,38 → 22,88 ; contrés 18,9 → 21,6 % ; buts 2,06 → 1,91 ; corners 4,06 → 3,47 ; bandes 2,69/8,66/3,62/8,41 → 2,31/9,22/2,66/8,69 : justes. 18,12 passes à 11-18 m (réel 6,95), 1,62 / 29,00 et 48,75 pour 18,85 (2,6 fois) : dans lot-38-tir-apres-reception.txt (premier bloc moteur = plus16) ; séries 12,88/3,38/1,25/0,50 pour 3,88/0,52/0,07/0,01 : justes. Lot 39 : tirs 19,34 / 20,31 / 21,91 / 21,34 ; centres 32,75 → 44,78 ; reçues 88,8 → 92,7 % (442,53/498,16 ; 434,38/468,62) ; écarts R249 (tirs +0,97 non distinguable de zéro, centres +12,03, corners +2,06, passes -29,53) : justes. Journaux 1-4 : interceptées 33,75 (7,2 %) → 11,25 (2,6 %), séries de 3 : 1,25 → 0,00, arrivées < 25 m 47,12 → 29,12, tirs après centre 19 → 41 : justes. 240 passes coupées par l'élan (plus17, 3 485 passes au sol) : juste ; le « 18 » est dans le fichier r249 (ligne 25 : 18, 88,9 % reçues).
- Cas 3 et 4 (0,753 → 0,253 ; 0,834 → 0,579) : je n'ai pas de commande Raphaël qui les affiche ; les tests TestsDuLot39 les encadrent (éteinte > 0,7 ; allumée < 0,3 ; baisse = passe.perte_ligne × écart de fermeture, soit 0,5 ; cas 4 entre 0,5 et l'éteinte ; fermeture 0,2 à 0,8) : cohérents avec 0,253 et 0,579, valeurs exactes non relues une à une.
- Textes périmés : aucun @@TESTS@@ ; les « 335 / 336 » restants sont explicitement datés (l. 4866, 5006) ; plan lot-38 et lot-39 présents dans Plans.cs (Noms l. 9) ; clés dans Interrupteurs.cs ; retour d'expérience présent aux deux lots. Aucun Math.Min/Math.Max dans les fichiers nouveaux ni dans les lignes ajoutées des deux commits. Modules touchés : liste du LISEZMOI conforme à git show --stat (lot 38 : Physique LeGesteDeFrappe, TirEtGardien, PhysiqueDuPas ; lot 39 : Décision LeLot39, LaLigneDePasse, LePorteurDecide, DecisionDesJoueurs, État DureeDeCourse).
- Disque : 0 dossier /tmp/simu-tests-* avant et après (mes tests ont nettoyé).

## Sources
- fiche tactique/07, H6 (hanches lisibles 160 ms avant la frappe) : existe, dit cela, pour des gardiens de penalty ; le LISEZMOI la donne comme repère indirect : honnête.
- fiche tactique/03 §2.3 : existe. « Un défenseur déjà lancé à 5 à 6 m/s couvre nettement plus » y est écrit, mais la fiche précise « ce calcul est celui de la fiche, pas une donnée publiée ». §3 point 3 : « probable ». Le LISEZMOI dit « la fiche 03 dit seulement » : à compléter par « calcul de la fiche, non publié » (non bloquant).
- **Mauvaise citation (non bloquante)** : « lobées 54 % de 15 à 30 m, fiche recherche/statistiques/10 » (LISEZMOI §1.2 lot 39, R250, lecture n° 2). La fiche statistiques/10 donne 88,7 % pour 15 à 30 m, toutes passes, et 11,1 % de passes hautes ; le 54,0 % vient du calcul du dépôt (passes_hautes_wyscout.py, cité dans LISEZMOI l. 115 du lot 29 : « lobée 37,9 / 54,0 / 57,5 % »). À citer : « mesure du lot 29 sur Wyscout », pas la fiche 10. Le 84,7 % et le 75,3 % de la fiche 10 sont, eux, justes.

## Honnêteté
- « Ne pas allumer seule » : lot 38 en lecture n° 1, lot 39 en lecture n° 1 et dans le titre. Oui.
- Valeurs SANS SOURCE : tir.geste (L38-1) et lobee.* (L39-1) dans le LISEZMOI, l'en-tête du code et agents.json. Oui. Hypothèses (glissement en ligne droite de 0,7 s, passeur « trop sûr de lui », surplus par arrivées) marquées non mesurées. Oui.
- Cas 4 de Raphaël (« très réaliste ») dégradé par R249 de 0,834 à 0,579 : écrit dans le tableau « effet de bord à noter » et lecture n° 5. Oui. Cas 3 « corrigé » : vrai pour la scène ; le match rejoué avec les règles diverge, dit aussi. Défaut de la Physique (R58) signalé non touché : oui.
- Lot 38 : « pas de suit-le-réel » respecté ; régressions (corners, fautes) en lecture n° 1 et point 3. Oui.

## Réserves non bloquantes
1. Lot 39 : citation 54 % (ci-dessus). Fichier : jeu/LISEZMOI.md, §1.2 et R250.
2. Lot 39, tableau du cas 1 : « B7 à 0,92 m du passeur, B6 à 1,09 m ». Le fichier lot-39-les-quatre-cas-plus15-graine-1.txt dit 0,92 m pour « l'adversaire le plus proche du porteur » (sans nom) et 0,60 m (B7) / 1,09 m (B6) pour les approches du ballon en vol ; sur la photo, B6 est à environ 0,9 m du ballon et B7 à environ 1,6 m. Le nom et le chiffre sont probablement mal appariés ; à relire.
3. Lot 39, tests : TestsDuLot39.cs l. 164, le message dit « la passe du cas 3 reste la meilleure option allumée » alors que l'assertion vérifie l'inverse (une autre option la dépasse). Message seul.
4. Lot 38 : « 18,1 passes à 11-18 m » est dans lot-38-tir-apres-reception.txt, pas dans lot-38-passes-dans-la-zone.txt (qui ne donne que zone-zone / entrées / sorties) ; la liste des fichiers du §1.5 les cite tous, mais l'endroit exact manque. Le 22,5 passes au sol contre 3,60 + 0,72 n'a pas été recompté.
5. Lot 38 : les 4 tableaux « par bande » du moteur sont sur 4 graines (intervalles larges) : dit dans le texte ; rien à corriger.

## À reprendre
Rien de bloquant. Facultatif : réserves 1 à 3 (3 phrases du LISEZMOI et un message de test).

FAIT : lots 38 et 39 relus et rejoués ; empreintes éteintes, deux rejeux, 9 + 14 tests, 339 réglages, chiffres recalculés : OK chacun, réserves de texte.
FICHIERS : /home/user/jeu-gestion-foot/memoire/seances/2026-12-26-revue-lots-38-et-39/qualite-verificateur.md
COMMENT VÉRIFIER : depuis jeu/ : `./simu match --graine 42` (6adb.4c65.52ef) ; les deux commandes « Pour le regarder » des lots 38 et 39 (7e6e.f692.4364 ; 9d77.656a.f3d2) ; `dotnet test tests/Tests.csproj --filter "FullyQualifiedName~TestsDuLot39"` (14 réussis).
À VALIDER PAR RAPHAËL : allumer ou non R248 et R249 (recommandation du lot : non, pas seules) ; accepter que R249 baisse le cas 4 que tu juges réaliste ; règle « seuls les très bons passeurs tentent la lobée sous pression » (non codée) ; valeurs L38-1 et L39-1 sans source.
CE QUI RESTE : suite complète, tests Lot26/33-37, journaux des 16 graines, contrés par bande, valeurs exactes 0,753/0,253/0,579/0,834 (seulement encadrées par les tests), 22,5 passes au sol : non refaits.
