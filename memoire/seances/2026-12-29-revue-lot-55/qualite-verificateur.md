# Vérification : lot 55 (R280, R281), commit 03196f6

VERDICT : ACCEPTÉ, avec 3 réserves non bloquantes (aucune ne touche une règle fixe ni un test).

## Refait moi-même
- Build `dotnet build src/Commande/Commande.csproj -c Release --no-incremental` : 0 avertissement, 0 erreur (les avertissements du projet de tests sont les anciens).
- Tests ciblés (TestsDuLot55 sauf InterrupteurMatchs, Architecture, TestsDesInterdits, DonneesDuMoteurAgents, PhysiqueMinimale, TestsDuMoteurAgents) : 320 passés, 0 échec. TestsDesInterdits : 209 passés (conforme). Architecture : 11 passés. Comptage : 384 valeurs dans agents.json.
- Empreintes : tout éteint 42 = 6adb.4c65.52ef ; 18 = 6902.564c.223a. `rejouer` graine 1 à 13:00 : sans R280/R281 ebe4.e6ed.25ba ; avec les deux 8c59.a7be.f532. Tous conformes. git status propre.
- Chiffres du LISEZMOI retrouvés dans les fichiers gardés : 55,1 % → 28,9 % (journaux-graines-1-a-8), 3,38 → 3,46 → 3,57, tirs 15,75 → 16,62, buts 1,94 → 2,38, passes 616,34 → 631,12, tacles, dribbles, lot 53+55 moins lot 53 (−0,41 / −0,81 / +29,94 / −1,19), vitesse −0,39 → +1,04, 2,83 / 3,15 / 4,32 / 5,19, 72,7 contre 33,9, 2,0 s contre 1,6 s, 135,8 / 139,4 km, 34 % (= 100 − 65,8), 85 % (15 223 / 17 966 = 84,7 %). Différences recalculées : justes à 0,01 près (arrondis).
- Réglages : les 5 clés ont `mecanisme` avec « SANS SOURCE » / « HYPOTHÈSE » ; LeLot55.cs et LISEZMOI les signalent L55-1 à L55-5. M5 survivante : signalée dans le LISEZMOI (mutations et « Ce qui n'est pas fait »). Conclusion honnête (NÉGATIF, à ne pas allumer). Pas de marqueur @@ ; chemins recherche/tactique/02, 08, 13 et sorties existent.
- Disque : 1 856 dossiers /tmp/simu-tests-* avant, 1 893 après mes tests ciblés (ce ne sont pas des dossiers que j'ai créés un par un ; je n'en ai supprimé aucun). À vider par tech-outils.

## Réserves
1. NON BLOQUANTE, preuve absente : « écart de note médian 0,0012 point (0,0002 sans bruit), 88 % sous 0,0115, 4 051 changements » (jeu/LISEZMOI.md section 1 ; jeu/donnees/reglages/agents.json clé `axe.ecart_net` ; jeu/src/Match.Agents.Decision/LeLot55.cs ligne 13) ne figure dans AUCUN fichier gardé. `lot-55-diagnostic-F-graines-1-a-4.txt` ligne 23-24 donne autre chose : écart en part de la nouvelle note (médiane 6,9 %, 1,6 % sans bruit, 2 209 cas, 64,5 % sous 10 %). Correction : soit relancer `cout_du_changement` avec une sortie en points et ré-enregistrer le fichier, soit réécrire ces trois textes avec les valeurs du fichier gardé. Le 0,0115 reste valide comme hypothèse (2 × 0,00575, `defense-sortie.txt` ligne 318).
2. NON BLOQUANTE : LISEZMOI « 40 journaux sur 40 identiques au CSV » ; `lot-55-empreintes-des-journaux.txt` a 41 lignes et ne contient pas la comparaison au CSV. Correction : ajouter la ligne de comparaison au fichier ou corriger le compte.
3. NON BLOQUANTE (hors fichiers lus) : retour d'expérience (étape 6) du lot 55 : je n'ai trouvé aucune trace dans memoire/ ; à signaler au CEO s'il manque.

## Non fait
Test d'empreintes long (InterrupteurMatchs) et suite complète : exclus par la consigne ; les empreintes ont été refaites à la main (ci-dessus). Mutations M1 à M5 non rejouées.
