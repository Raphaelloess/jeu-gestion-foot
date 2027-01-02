# Vérification : lot 63 (R296 et R297, commit ddcf72c)

VERDICT : ACCEPTÉ, avec 3 réserves non bloquantes. Aucune réserve bloquante.

## Ce que j'ai refait
- Build Release de jeu/tests/Tests.csproj : 0 erreur, 5 avertissements xUnit, tous dans des fichiers que le lot 63 ne touche pas (TestsDeLAnticipation.cs:240, TestsDuPressingSurLaPasse.cs:906, TestsDuLot15.cs:281, TestsDeLUsure.cs:184 et un 5e). Aucun dans les fichiers du lot.
- Tests (un seul à la fois) : TestsDesInterdits 226/226 ; TestsDArchitecture 11/11 ; TestsDuMoteurAgents 22/22 ; TestsDesDonneesDuMoteurAgents 17/17 ; TestsDeLaPhysiqueMinimale 49/49 ; TestsDuLot63 sans InterrupteurMatchs 38/38. Aucune classe « comptages » trouvée par nom (le contrôle est dans TestsDesDonneesDuMoteurAgents). Suite complète non lancée (consigne). Dossiers /tmp/simu-tests-* : 0 à 9 laissés, supprimés.
- Empreintes : tout éteint graine 42 = 6adb.4c65.52ef, graine 18 = 6902.564c.223a ; K15 graine 1 = 85f2.4d41.9574 ; K15 + R296 = 96ec.225b.8a35 ; lot entier graine 11 = 236e.f648.b076, et `rejouer --a 23:30` affiche « Identique au journal enregistré : OUI ». Tout est identique au LISEZMOI. Je n'ai pas relancé K15 + R297 (0f9c.3932.c731), ni inspecté à l'œil les 9 défenseurs de la graine 11.
- git status propre après mes commandes.
- Chiffres du LISEZMOI comparés aux fichiers gardés, tous exacts : 3,19 hommes et 2 cas de 5+ sur 88 (22+31+21+14) ; 59,8 % (70/117) → 31,9 % (44/138) ; 86 buts dont 8 centres sans touche, 15 sans tir ; 660 tirs de latéraux (1 sur 660) puis 9 sur 602 ; 1,78 → 0,35 ; 20,62 → 18,81 ; 2,69 → 2,62 ; 2/227 (0,9 %) → 11/197 (5,6 %) ; 3,3 % réel (618/18655, recalculé : 3,31 %) ; 35,5 % Wyscout ; 34,0 % et 3,76 ; 19 sur 83 coups francs à 5+ (9+10, recalculé) ; 32 mutants tous « Failed! » (32 lignes, 32 tués) ; 64 lignes au CSV (4 configurations × 16).
- Lot15.cs : la modification (hors ligne du lot) est annoncée dans « Modules touchés » ; elle est gardée par `Lot63.ChaqueAppelDuCoupFrancASonMarqueur`, et SortieDuGardien.cs se réduit à l'ancien test quand R296 est éteinte. Les empreintes 42 et 18 inchangées le confirment.
- Les chemins des fichiers cités dans la section du lot 63 existent tous. Aucun marqueur `@@` dans le LISEZMOI ni dans les fichiers du lot. Retour d'expérience présent (5 points).
- Effets inexpliqués bien signalés, sans minimiser : buts de plus de 18 m 2 → 11, tirs des latéraux 0,03 → 0,28, ligne de 8 à 9 défenseurs. Conclusion « mitigé », R297 à ne pas allumer, R296 recommandée sous réserve ; décision laissée au CEO et à Raphaël.

## Réserves (non bloquantes)
1. LISEZMOI.md ligne 6992 : « Compilation Release sans avertissement » est inexact. Il y a 5 avertissements xUnit d'avant le lot. Correction : écrire « sans avertissement nouveau (5 avertissements xUnit d'avant le lot, dans des tests non touchés) », comme au lot 62.
2. LISEZMOI.md, « Lectures à valider » : seuls L63-1 à L63-3 portent le mot « hypothèse ». L63-4 (option de placement des attaquants) et L63-5 (recommandation d'allumer R296) ne l'ont pas. Correction : les qualifier d'« hypothèse » ou d'« option non mesurée ».
3. LISEZMOI.md, section 1 : « 1 sur 256 » pour 8 centres sur 8 du côté B est un test unilatéral. Bilatéral : 1 sur 128. Correction : écrire « 1 sur 128 (bilatéral) ». Sans effet sur la conclusion, déjà renvoyée à 200 graines.

## Pour Raphaël
Lancer `cd jeu && ./simu match --graine 42` : on doit lire `Empreinte : 6adb.4c65.52ef`. Les commandes « pour regarder » du LISEZMOI fonctionnent telles quelles (graine 11 vérifiée).
