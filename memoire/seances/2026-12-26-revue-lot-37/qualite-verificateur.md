# Vérification : lot 37 (R247 tir de loin selon la surface encombrée), 2026-12-26

VERDICT : OK, avec 5 réserves non bloquantes (une instruction du LISEZMOI qui donne NON au lieu de OUI, 6 tirs non comptés, niveau de preuve de la source, un en-tête de code qui en dit plus que la fiche, bandes de distance à bornes différentes). Rien corrigé, rien commité, branche claude/project-thread-mftm5h inchangée (seuls deux .py non suivis, `choisir.py` et `rendre.py`, qui ne sont pas du lot).

## Refait (un par un)
- Éteint : `./simu match --graine 42` = 6adb.4c65.52ef ; graine 18 = 6902.564c.223a. Conformes.
- Rejeu 1 (plus16, graine 1, 06:40) : Empreinte 662c.808e.6c6d. `tirs_de_repli_et_surface_lot_37.py` sur le journal : 14 tirs de repli, 10 surface vide, 1 ou 2 : 1, 3 ou plus : 3 ; premier : pas 4003 (minute 6,67 = 06:40), A9 en (34,98 ; 21,45), 0 défenseur, non_cadre, `"repli":"oui"`, dist 27,7. Conforme au texte.
- Rejeu 2 (+ r247, 30:30) : Empreinte eaae.e693.e8bf. Un seul tir de repli, pas 18319 (minute 30,53), B7 en (-25,29 ; 1,4), 5 défenseurs dans la surface, non_cadre. Conforme.
- Tests : `TestsDuLot37` = 9 réussis, 0 échec. Avec TestsDeLaPhysiqueMinimale et TestsDesDonneesDuMoteurAgents : 75 réussis, 0 échec (le « 138 » du LISEZMOI inclut Lot26, Lot36 et MoteurAgents : non relancés). Réglages : `agents.json` -> `valeurs` = 335 entrées (compté) ; `Assert.Equal(335, ...)` l. 97 de TestsDeLaPhysiqueMinimale ; `ValeursDeLaSpecification = 335` ; les « 334 réglages » restants du LISEZMOI (l. 4571, lot 36) sont l'historique, justes.
- Chiffres recalculés : `resume_du_lot_37.py` relancé : sortie identique à `lot-37-resume.txt`. Tirs 23,38 -> 19,34 ; 25 m et plus 8,41 -> 3,78 ; 11-18 m 9,75 ; moins de 11 m 3,06 ; buts 2,06 -> 2,69 ; corners 4,06 -> 2,44 ; penaltys 0,41 -> 0,22 ; dehors 11,97 -> 7,00 ; sorties de but 17,12 -> 12,16 ; tacles 17,47 -> 15,38 ; buts par tir près 24,4 -> 41,8 % ; séries 1-8 / 9-16 : justes. Passes 453 / 457 par équipe et match : justes (`lot-37-passes-16-graines.md`). Sans R230 : 18,25 tirs, 25 m et plus 2,5 (recalculé depuis `tirs_d4`) ; sans R245 22,06 ; sans R244 24,38 : justes. 194/210 et 120/132 tirs sans défenseur dans le triangle, 33 -> 114 chaînes frôlées, 90 -> 161 tirs après passe (+71 sur +78 : 210-132), 36 sur 101 tirs dehors après passe à plus de 1,5 s : recomptés dans les csv, justes. Wyscout : 73,9 % = 100 - (10,9 + 15,2), juste. 57 tirs de repli, 34 / 10 / 13 : juste.
- Marqueurs : aucun `@@TESTS@@`. Aucun `Math.Min`/`Math.Max` dans LeLot37.cs, InterrupteursDuLot37.cs, TestsDuLot37.cs. Modules touchés : liste du LISEZMOI conforme au `git show --stat` (Décision : LeLot37.cs, LesTirsDeLoin.cs, DecisionDesJoueurs.cs ; État ; Agents ; Balayage ; aucune Physique). Clé et plan `lot-37` présents (Interrupteurs.cs l. 89, Plans.cs). Retour d'expérience (a à f) présent.
- Disque : 0 dossier `/tmp/simu-tests-*` avant, 42 après mes tests, tous supprimés (0).

## La source « fiche tactique 06 »
Existe : `recherche/tactique/06-dribbler-tirer-de-loin.md`, l. 33. Elle dit bien « quand l'espace devant le tireur est libre et que la surface est encombrée », sans nombre. Mais :
1. Non bloquant : cette phrase est la synthèse de la fiche, pas S4 ni S5 (S4 = 496 tirs hors surface Opta ; S5 = article étudiant, « sans chiffre de part », « faible »). LISEZMOI l. 4706 et agents.json écrivent « S4 et S5 » : à remplacer par « synthèse de la fiche, section Ce que ça implique pour le jeu ».
2. Non bloquant : la fiche l. 24 dit « pourquoi tirer de loin : non mesuré… aucune source ne chiffre l'effet… » et l. 34 demande de valider ces déclencheurs « comme hypothèses non mesurées ». Le LISEZMOI ne le dit pas : à ajouter dans « Lectures à valider » (niveau : hypothèse d'analyste, pas mesure).
3. Non bloquant : l'en-tête de `LeLot37.cs` prête à S5 « on ne tire pas de loin devant une surface vide » ; S5 ne dit pas cela (un exemple de bloc compact débloqué par un tir, et « les équipes tirent moins de loin »).

## Honnêteté
- « À ne pas allumer sans décision » : en titre, en lecture n° 1 (recommandation : ne pas allumer avant `design-equilibrage`). Oui.
- Valeur 3 SANS SOURCE (L37-1) : dans le texte (§2, lecture n° 2), dans agents.json et dans l'en-tête du code. Oui.
- Défaut de conception (veto avant le tirage, graines non appariées) : écrit en §2 (« Le hasard »), dans « Ce qui n'est pas fait » et au retour d'expérience (d). Oui. Le « pas 373, minute 0,6 » de divergence n'a pas été rejoué par moi.
- « Hypothèse » du surplus 11-18 m : écrit (point 2 des chiffres, « hypothèse (non mesurée) »), et « cause non trouvée » dans « Ce qui n'est pas fait ». Oui. Régressions (buts, corners, conversion près) montrées en gras et dans le titre. Oui.

## Autres réserves non bloquantes
4. Le rejeu « Pour le regarder » : la seconde commande est annoncée « Identique au journal enregistré : OUI ». Suivi dans l'ordre du LISEZMOI, j'ai obtenu NON (le journal sur disque est celui que la première commande vient d'écrire, plus16 : 662c...). L'empreinte eaae.e693.e8bf est la bonne ; seul le OUI est faux. Écrire « NON si on enchaîne après la première commande ; l'empreinte du rejoué est celle qui compte ».
5. « 194 des 269 tirs de 25 m et plus, les 69 autres (note) » : 194 + 69 = 263. Le script `calibration_du_tireur_lot_37.py` n'affiche que repli = oui / non ; 6 tirs ont un `repli` vide (non expliqués). À écrire « 194 de repli, 69 par la note, 6 sans étiquette ». Les buts (0 + 9 = 9) sont justes. Note : les journaux de ces 16 graines ne sont pas dans le dépôt : non recomptables ; chiffres relus dans le .txt.
6. Bandes : `tableaux_des_tirs_en_trop_lot_37.py` classe avec `<=` (19 / 41 / 13 / 59 pour plus15) et `calibration_du_tireur_lot_37.py` avec `<` ; avec `<` j'obtiens 17 / 43 / 13 / 59 sur la graine 1 à 4. Écart de 2 à 4 tirs à pile 11,0 ou 18,0 m ; sans conséquence sur les conclusions, à harmoniser.

## À reprendre
Rien de bloquant. Facultatif, dans `jeu/LISEZMOI.md` « Le lot 37 » : points 1, 2, 4, 5 ; dans `LeLot37.cs` (commentaire seul) : point 3.

FAIT : lot 37 relu et rejoué ; empreintes éteintes, deux rejeux, 9 tests, 335, chiffres recalculés, source relue : OK, réserves de texte.
FICHIERS : /home/user/jeu-gestion-foot/memoire/seances/2026-12-26-revue-lot-37/qualite-verificateur.md
COMMENT VÉRIFIER : `./simu match --graine 42` depuis jeu/ (6adb.4c65.52ef) ; les deux commandes du LISEZMOI ; `dotnet test tests/Tests.csproj --filter "FullyQualifiedName~TestsDuLot37"` (9 réussis).
À VALIDER PAR RAPHAËL : rien de nouveau ; allumer ou non R247 (recommandation du lot : non), valeur 3 (L37-1), accepter « surface encombrée » comme hypothèse non mesurée (fiche 06).
CE QUI RESTE : suite complète, tests Lot26/Lot36/MoteurAgents, divergence au pas 373, chiffres Wyscout et réels : non refaits.
