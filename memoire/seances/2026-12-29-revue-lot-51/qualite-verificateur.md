# Vérification : lot 51 (R272, R273, corners), commit 1a5a27d

VERDICT : ACCEPTÉ AVEC RÉSERVES NON BLOQUANTES (aucune réserve bloquante).

## Ce que j'ai refait (tout relancé par moi, rien repris du rapport de l'auteur)
- `git status` propre, branche inchangée. Build `Tests.csproj` Release : 0 erreur, 5 avertissements, tous anciens (xUnit2029 x3, xUnit2000, CS8603 dans TestsDeLAnticipation, TestsDeLUsure, TestsDuPressingSurLaPasse, TestsDuLot15 l.281, TestsDuLot46) : aucun dans un fichier du lot 51. Programme (`Commande.csproj`) : 0 avertissement.
- Tests ciblés, tous verts : TestsDesInterdits 200/200 ; architecture 11/11 ; TestsDuMoteurAgents 22/22 ; TestsDeLaPhysiqueMinimale 49/49 ; TestsDesDonneesDuMoteurAgents 17/17 ; TestsDuMatchComplet.References_LesEntrees 1/1. Pas lancés (consigne) : empreintes du lot 51 (30 min), suite complète.
- Empreintes : graine 42 `6adb.4c65.52ef`, graine 18 `6902.564c.223a`, F graine 1 `ebe4.e6ed.25ba`, F+R272+R273 graine 1 `a541.2269.c79a` : toutes identiques. `rejouer --a 06:02 --sans-ouvrir` : « Identique au journal enregistré : OUI », même empreinte.
- /tmp : 174 dossiers `simu-tests-*` avant, 178 après mes tests, 174 après suppression des 4 miens.

## Chiffres du LISEZMOI retrouvés dans les fichiers gardés (30 contrôlés, tous justes)
- Moyennes 16 graines recalculées depuis `lot-51.csv` + `lot-51-graines-9-16.csv` : corners 2,50 / 1,31 / 2,59 / 1,56 ; tirs 15,75 / 15,78 / 15,97 / 15,47 ; buts 1,94 / 1,94 / 2,50 / 2,41 ; fautes, touches, centres, passes, tirs contrés : identiques au tableau. 32 lignes par CSV (8 graines x 4).
- `lot-51-resume.txt` : écarts −1,19 [−1,75 ; −0,63] *, +0,09 [−0,80 ; +0,99], −0,94 [−1,91 ; +0,04], buts +0,56 [+0,01 ; +1,11] *, têtes −2,03 *, tacles −1,78 *, 14,5 / 15,0 min (somme des secondes / 4 = 14,3 / 14,9 : cohérent) ; 47/115, 43/100, 38/99, 36/77 ; corners 3,38/1,81, 1,38/1,25, 1,31/1,81.
- Contacts F : 14 sur 60 (23,3 %), 14 sur 22 (63,6 %), 4 sur 25, 1 sur 77 et 98,7 %, 12 et 33 sur 63 (19,0 / 52,4 %), 241 contacts du pied, 38 contrôles ratés (84 %), 15/25 et 16/38 qui reculent, 82 dégagements à 45 m. Avec règles : 3 sur 56 (5,4 %), 1 sur 45 (2,2 %), origines 22 et 21 corners (sommes exactes), 1 corner + 3 touches, 2 sur 26.
- Réel : 62 729 contacts / 3 652 = 17,18 ; 844/6 394 = 13,2 % ; 1 686/6 308 ; 3 782/11 751 = 32,2 % ; 2 378 et 2 026 sur 15 181 ; 55,6 % ; 7,9 % ; 0,525 (duels : (56+1 688+175)/3 652) ; 1,09 et 1 826 matchs (lot-36). Écart 2,23 = 4,98 − 2,75 ; 0,55 ; 1,68 : arithmétique juste.
- Minute 06:02,5 (pas 3625), directions (0,62 ; −0,78) / (0,22 ; −0,98), 23:09,5 et 26:58,2, 6 corners : conformes à `lot-51-minutes-graine-1.txt`. Sensibilité 1,875 / 1,125 / 1,375 / 1,562 et buts +0,75, captés −0,69 : conformes.
- Tests : `TestsDuLot51.cs` = 10 Fact + 3 Theory (7, 4, 2 cas) = 13 tests, 23 cas ; R272 5 tests / 11 cas, R273 5 tests / 8 cas : juste. 373 réglages dans `agents.json` ; `reglages` = `d41e.b5fc.13ea` dans la référence. Pas de marqueur `@@TESTS@@`.
- Chemins cités : tous existent (lot-36, candidate-ensemble-2, recherche/statistiques/02 et 05, sept programmes `*_lot_51.py`, `origine_des_corners.py`). `recherche/physique` n'existe pas, comme le texte le dit.
- Sources : R272 « aucune pour la loi », 60 degrés « HYPOTHÈSE, L51-1, À VALIDER PAR RAPHAËL » (LISEZMOI + `agents.json`) ; R273 reprend L33-1 (0,5, sans source) et dit « hypothèse ». Interrupteurs : éteints = empreintes d'avant (prouvé ci-dessus) ; chaque interrupteur ne gouverne que sa règle (branches `if` dans Lot15.cs, LeBallonJoue.cs, TirEtGardien.cs).
- Conclusion honnête : « résultat négatif, mauvais levier, ne pas allumer en l'état », « 16 graines seulement » : conforme aux chiffres.

## Réserves (toutes NON BLOQUANTES)
1. **« 120 degrés du tir » est faux tel qu'écrit.** Avec α = 60, la loi donne (−cos 2α ; sin 2α) = (0,5 ; 0,866) (test `R272, la loi` : 0.5 ; 0.866) : 60 degrés de la direction du tir, 120 degrés de la direction du retour. Où : `jeu/LISEZMOI.md` ligne 6355 (« le ballon part à 120 degrés du tir »), `jeu/donnees/reglages/agents.json` clé `arret.angle_main_max` (« il part à 120 degrés du tir »), `LeLot51.cs` (résumé de `DirectionDeLArretDevie` : « α = 60 : il part à 120 degrés du tir »). Correction : écrire « 120 degrés de la direction du retour (60 degrés de la direction du tir, vers la ligne et le côté) » aux trois endroits. Texte seulement, mais c'est le chiffre que Raphaël devra valider en L51-1.
2. **Texte périmé dans `jeu/tests/references/empreintes-agents.json`, champ `a_lire`** : il s'arrête à « Reprise du 2026-12-28 (lot 50, R271) : 372 réglages, 381d.4489.520a → 5eaf.9b2e.57df » alors que `reglages` vaut maintenant `d41e.b5fc.13ea` (373). Correction : ajouter « Reprise du 2026-12-29 (lot 51, R272) : un réglage de plus (arret.angle_main_max), 373 réglages, l'empreinte des réglages passe de 5eaf.9b2e.57df à d41e.b5fc.13ea ; les empreintes des graines ne changent pas. » (le lot 50 l'avait fait).
3. **Comment `InterrupteursDuLot51.cs` : « 0,26 corner dans le réel »** pour le gardien. Le fichier gardé donne 13,2 % x 1,751 contact par équipe et par match = 0,23 (844 / 3 652 = 0,231). Correction : « 0,23 » (ou retirer le chiffre).
4. **LISEZMOI § 4** : parmi les astérisques, F + les deux a aussi « arrêts −1,19 * » et « arrêts captés −0,84 * » (`lot-51-resume.txt`), non cités. Correction : ajouter la phrase (ils suivent R272 et la baisse des arrêts captés ; non expliqué). Pas d'effet sur la conclusion.
5. Pour mémoire (hors lot) : 5 avertissements de build anciens dans les tests ; la consigne « build sans avertissement » n'est tenue que pour le programme.

## Raphaël peut-il vérifier ?
Oui : la commande « Pour rejouer » du LISEZMOI marche telle quelle (testée), et affiche OUI + `a541.2269.c79a`.

## À VALIDER PAR RAPHAËL
L51-1 (60 degrés, hypothèse), L33-1 (restitution 0,5), allumer ou non R272 / R273 (recommandation de l'auteur : non) : bien posés dans le LISEZMOI.

## Retour d'expérience (étape 6)
Présent dans le LISEZMOI (a à e).

## Ce que je n'ai pas fait
Test d'empreintes du lot 51 (30 min), suite complète, mutations M1 à M4, relecture ligne à ligne des sept programmes `.py` (seulement leurs sorties).
