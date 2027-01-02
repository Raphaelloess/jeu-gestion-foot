# Vérification : lot 64 (R298 et R299, commit 76bcd48)

VERDICT : ACCEPTÉ, avec 3 réserves non bloquantes (aucune bloquante).

## Ce que j'ai refait
- `git status` propre. Build Release : aucun avertissement de fichier du lot 64 (restent CS8603 de TestsDuLot46.cs et xUnit2000/2029 d'avant).
- `TestsDesInterdits` : 229 réussis (annoncé 229). `TestsDArchitecture` 11/11. `TestsDuMoteurAgents` 22/22. `TestsDeLaPhysiqueMinimale` 49/49. `TestsDesDonneesDuMoteurAgents` 17/17. `TestsDuLot64` sans `InterrupteurMatchs` : 36/36 (dont `Cles_Plan`, 403 réglages, plan de 57/58/58/59 lots). Suite complète non lancée (consigne). Dossiers /tmp/simu-tests-* supprimés (5 après les tests d'architecture et autres, 0 à la fin).
- Empreintes, `./simu match` : graine 42 = 6adb.4c65.52ef, 18 = 6902.564c.223a, K15 graine 1 = 85f2.4d41.9574, L63 graine 11 = 236e.f648.b076, lot 64 graine 11 = 9f28.cbe1.d125 : toutes identiques au LISEZMOI.
- Lot15.cs (Décision, 2 lignes ; Physique, bloc des marqueurs) : modifications annoncées dans « Modules touchés » (hors ligne, annoncé), et sans effet éteint : les empreintes 42, 18, K15, L63 sont inchangées.
- Chiffres retrouvés exactement dans les fichiers gardés (plus de 20) : mur 3,84 / alignés 7,56 / 41 sur 70 = 58,6 % / 63 sur 70 = 90,0 % / 9,1 s vs 63,8 s / choix du tireur 64 sur 70 / 0,53 tir direct et 122 buts sur 1923 / 12,5, 7,8, 6,8 % / 0,055, 0,012, 0,000 / 2 sur 227, 11 sur 197, 16 sur 211 / buts sans tir 0,469 → 0,188 (= 15 → 6 sur 32 équipes-matchs, −0,28) / mur 3,853 → 3,101 / couronne 4,762 → 3,460 / attaquants sur le cercle 1,099 → 0,427 / 0 sur 63 / alignés 7,532 → 7,090 (−0,44 [−1,09 ; +0,21]) / 7,41 / buts 2,625 → 2,438 / buts de plus de 18 m 0,344 → 0,500 / tir direct 1 en 16 matchs non cadré / délai 9,9 s. Arithmétique juste. Mutations : 27 lignes, 27 tués (chaque mutant fait échouer au moins 1 test), 0 survivant.
- Tous les chemins `qualite/...` et `specs/...` cités dans la section existent ; aucun marqueur `@@TESTS@@`, « à compléter » ni TODO ; retour d'expérience présent (4 points).
- Conclusion honnête : « codé, éteint par défaut », « partiel », « RÉSULTAT NÉGATIF » sur le tir direct et la ligne de 7 défenseurs, « à ne pas allumer sans l'avis de Raphaël ».

## Réserves (non bloquantes)
1. **La suite de 1632 tests n'est gardée dans aucun fichier** (seulement écrite dans `jeu/LISEZMOI.md`, section « Les tests »). Correction : enregistrer la sortie `Passed! - Failed: 0, Passed: 1632` dans `qualite/balayage/2026-12-23/lot-64-suite-des-tests.txt` (ou le dire dans le LISEZMOI comme non gardée). Non rejouée ici (consigne).
2. **L64-3 et L64-4 ne portent pas le mot « hypothèse »** (`jeu/LISEZMOI.md`, « Lectures à valider ») : L64-1 et L64-2 oui. L64-3 est marquée « option non mesurée », L64-4 est une décision. Correction : écrire « (hypothèse : la ligne de 7 est ce que Raphaël appelle trop de joueurs dans le mur) » en L64-3 ; pour L64-4, « recommandation, à décider ».
3. **Chiffres de deux populations proches** : « mur 3,84 » (70 coups francs avant) et « mur 3,85 → 3,10 » (écart apparié par graine) diffèrent de 0,01 parce que la moyenne n'est pas la même ; les deux sont exacts mais un lecteur peut y voir une faute. Correction : une demi-phrase « (moyenne par match, non par coup franc) ».

## Non fait
- Les trois commandes `rejouer` et l'empreinte de R298 seule ne sont pas rejouées (25c9.7feb.c910, dca6.d65d.d3ca, 97a4.5b20.a1ee) ; seuls le test d'empreintes long et la suite complète manquent aussi, comme demandé.
- Le retour d'expérience de l'étape 6 est présent dans le LISEZMOI.

À VALIDER PAR RAPHAËL : inchangé (L64-1 à L64-4 du LISEZMOI).
