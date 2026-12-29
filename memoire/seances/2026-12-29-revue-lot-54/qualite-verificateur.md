# Vérification : lot 54 (R278 course avec le ballon, R279 pas de freinage vers D)

VERDICT : ACCEPTÉ, avec 4 réserves non bloquantes (aucune bloquante). Résultat négatif honnêtement annoncé : « à ne pas allumer ».

## Ce que j'ai réellement lancé
- `dotnet build src/Commande/Commande.csproj -c Release` : 0 avertissement, 0 erreur.
- `TestsDesInterdits` + `TestsDArchitecture` : 218 passés (207 + 11), 146 ms.
- `TestsDuLot54` : 12 passés (3 min 16 s ; le filtre « sauf empreintes » n'a rien exclu : le test `InterrupteurMatchs` joue des matchs, il est passé).
- `TestsDuMoteurAgents` + `TestsDeLaPhysiqueMinimale` + `TestsDesDonneesDuMoteurAgents` + `TestsDuDuelPrevuCommeLeMoteur` : 121 passés. Aucune suite complète (consigne).
- `./simu match` : 42 = 6adb.4c65.52ef ; 18 = 6902.564c.223a ; F graine 1 (`--lots`) = ebe4.e6ed.25ba. Les trois conformes.
- `git status` : propre. agents.json : 379 valeurs. Pas de marqueur `@@TESTS@@`. Chemins cités tous existants (4 programmes Python, fiches 05 et 12, arrets_du_porteur_lot_53.py).
- Fiche 12 contre le texte intégral Europe PMC (PMC13551331, PMC9807573) : voir 4.

## Constats
1. Build, tests, comptages : conformes à l'annonce (207, 11, 379 réglages, 12 cas).
2. Empreintes éteintes : conformes. Référence `empreintes-agents.json` : seul « reglages » change (1280.2b1f.e9a0 → 3c8a.9bf8.9b49), graines intactes.
3. Chiffres retrouvés dans les fichiers gardés (tous exacts) : 4,16 → 3,99 s (lot-54-loi) ; 4,00 → 3,60 s (virages, 90° : loi actuelle puis R278+R279) ; 3,38 → 2,93 m/s ; 40,5 → 53,0 % ; 13,1 → 18,0 % ; 23,0 → 29,5 % ; 135,8 / 134,5 km ; tirs 15,75 → 13,75, écart −2,00 [−4,63 ; +0,63] ; passes 616,34 → 712,72 (+96,38) ; +104,00 et −3,53 [−4,97 ; −2,09] (lots 53+54) ; 54,5 % de changements d'option ; 0,94 et 0,76 ; 5 m 1,42 s → 1,60 s ; vitesse à 1 s 3,05 → 2,62 et à 2 s 3,87 → 3,19 ; 5 155 / 5 941 possessions ; 5,57 / 5,81 / 6,58 m/s. Arithmétique refaite : moyennes pondérées de la fiche 12 (1,253 ; 1,451 ; 3,291 ; 3,638 ; 8,48 ; 7,99 ; 9,47 ; 7,20) justes ; rapports 0,864 / 0,905 / 0,942 / 0,761 / 0,910 / 0,617 justes ; 0,94 × 7 = 6,58 ; 2,93/3,38 = −13 %.
4. Sources : chaque réglage a sa source ou « HYPOTHÈSE » (R279 = hypothèse, L54-1, bien marquée). Fiche 12 vérifiée sur le texte : J Hum Kinet, DOI 10.5114/jhk/204820, titre exact, tableau 1 (T5, T20, V0, F0 par poste, avec/sans ballon) identique ; Preissler : 22,39 km/h sans ballon, 20,37 avec, zigzag 13,81 km/h, « sans ballon » (le texte dit que le zigzag n'a pas été fait avec ballon), 4 sections de 5 m, cônes à 100°, 30 cm de la première cellule, 5 à 8 touches. **Inversion de la fiche 11 confirmée** : sa ligne « Valeurs lues » écrit « 22,39 km/h en 20 m lancés avec ballon, 20,37 km/h dans l'autre condition » ; or 22,39 est SANS ballon, 20,37 AVEC ; et le protocole n'est pas « lancé » (départ arrêté, pied à 30 cm de la cellule). Le LISEZMOI et la fiche 12 le signalent mais la fiche 11 n'est pas corrigée (hors ma ligne).
5. Extension Décision / LeDuelPrevu : le diff ne passe que `conduite ? PartAccelerationDeConduite : 1.0` et `conduite && ConduiteSansFreinage` ; interrupteurs faux = 1,0 et faux : les empreintes éteintes 42, 18 et F 1 sont identiques et les 4 scènes DP5 passent. Aucun écart.
Règles fixes : monde fictif respecté, le moteur produit le résultat, rien affiché comme vérité.

## Réserves (toutes NON bloquantes)
1. `jeu/LISEZMOI.md`, lignes 6642 et 6657 : « la loi de course ... après un virage de 90° : 4,00 s → 3,60 s » attribue à R278 un chiffre qui exige R279 aussi ; R278 seule donne 3,80 s (`lot-54-virages.txt`). Correction : écrire « 4,00 s → 3,80 s avec R278, 3,60 s avec R278 + R279 ».
2. Même fichier, section 4 : « 0,701 × 3,71 + 0,299 × 1,93 » = 3,18 et non 3,19 (arrondis de la part 29,9 %). Correction : écrire « environ 3,19 » ou donner les parts non arrondies.
3. Même fichier : « passes 616 → 713 (réel 409) » compare les passes du moteur au réel hors centres (`10-wyscout-precision-des-passes.md` : 409,0 hors centres, 428,6 toutes). Il faut préciser si le 616 inclut ou non les centres, sinon la comparaison est biaisée d'environ 14 à 18 centres.
4. `recherche/index-recherches-web.md` : la ligne de la fiche 12 manque (0 occurrence), déjà signalée par l'auteur ; `recherche/statistiques/11-preissler-2023-vitesse-avec-ballon.md` à corriger (avec/sans ballon, « lancés »). À confier à `qualite-realisme`. Le test d'empreintes long et la suite complète n'ont pas été lancés (consigne) ; dernière suite complète : 28/12.

## Autres signalements
- `/tmp/simu-tests-*` : 1 853 dossiers, /tmp à 40 Go. Je ne les ai pas créés et ne les ai pas supprimés (consigne : seulement les miens). Nettoyage à demander au CEO.
- Mon dossier /tmp/verif-l54* est supprimé. Retour d'expérience (étape 6) : présent dans le LISEZMOI (a à d).

## Comment Raphaël peut vérifier
`cd jeu && ./simu match --graine 42` doit afficher `Empreinte : 6adb.4c65.52ef` (18 : `6902.564c.223a`). Les commandes « pour regarder » du LISEZMOI (F puis F + R278 + R279, graine 1) existent ; je ne les ai pas rejouées (2 min chacune, pas demandées).
