# chef-cto : relecture de la tâche 1.3 et de la course (2026-12-10)

Mission : `memoire/missions/2026-12-10-etape-1-tache-1-3.md`. Rendu au CEO, recopié mot pour mot.

RELECTURE 1.3 ET COURSE (chef-cto)

**1. AVIS 1.3 : oui sous réserve.** La Décision ne rend que cible, allure et motif. Elle ne modifie pas l'état du match, n'écrit aucun événement (la boucle écrit `phase`) et ne tire aucun hasard. Les trois flux sont séparés (décision, physique, arbitre) et tous décident sur la même photo : conforme. Réserve : « sans freinage » n'est ni au plan ni dans le déplacement (`PhysiqueDuPas.cs`, l. 215).
Non lus : `ReglagesDuPlacement.cs`, `TactiqueDeLEquipe.cs`, `ImpositionsDeLaSituation.cs`, `MiseEnPlace.cs`, les tests.

**2. COURSE** : acceptée ; la vitesse d'approche en pas entiers (l. 184-202) est conforme à R8, le reste sur la foi de la Qualité.

**3. DÉCISIONS**
- S08, +3,68 m : `design-technique` recalcule par programme dans `calculs/` ; je n'ai pas vérifié qui a raison.
- S08, 30 cm derrière la ligne : cause probable, la limite lue sur la photo du pas précédent. Avec R62, ce seront des hors-jeu sifflés : la Conception revoit la marge avant 1.4c.
- S36 : accepté, étape 2.
- S32 : le plan et la spécification se contredisent sur l'ordre ; `design-technique` et `tech-architecte` tranchent avant l'étape 2. Le code suit le plan.
- 29,87 : accepté.
- Hors module : accepté après coup pour `MoteurAgents.cs` ; les deux autres non lus.
- Moins de deux adversaires : accepté, cas de test seulement ; la Conception l'écrit dans R26.
- En-tête limité aux présents, `phase` au pas 1 : acceptés, `design-technique` confirme.
- Variantes en fichiers entiers : accepté ; treize copies à tenir à jour si `base-442` change.
- Raphaël : rien à trancher. En mots simples : deux attaquants se placent un instant 30 cm trop haut, on le corrige avant le premier vrai match.

**4. REPRISES AVANT 1.4a**
1. `tech-architecte` : « sans freinage » au plan et dans le déplacement (`Match.Agents.Etat`).
2. `design-technique` : S08 recalculée.
3. Non bloquant : les trois retouches de texte de la Qualité.

**5. CONSIGNE 1.4a (`tech-moteur-physique`)**

« Tâche 1.4a du plan 0.4 (`technique/plan-technique.md`, ligne 1.4a, qui fait foi) : exécution de `PASSER`, `CENTRER`, `DEGAGER`, `CONDUIRE`, `TEMPORISER`, `CONTROLER` avec leurs erreurs, contrôle (R58 à R61), course au ballon et interception (R57), hors-jeu (R62), sorties, ballon mort, remises (R63 à R67), jeu effectif et périodes (R4, R5, R66), et R15. Source : `specs/moteur-de-match/01-etapes-1-2.md`. Module : `Match.Agents.Physique` ; tout autre fichier s'annonce avant d'être touché. La course au ballon lit « sans freinage » dans le déplacement (R8, R57) : s'il manque, arrête-toi et dis-le. La Physique seule produit les effets ; respecte l'ordre des tirages des flux. Ne doivent pas bouger : les 542 tests, les empreintes factices, `immobile`, S01 à S03, S36 `6cf4.084a.24b7`. Rejoue S03 (b). Lance chaque exemple affiché. Rapport : valeurs mesurées contre annoncées, écarts chiffrés, ce qui n'a pas été essayé. »

Fichiers lus : `/home/user/jeu-gestion-foot/jeu/src/Match.Agents.Decision/DecisionDesJoueurs.cs`, `/home/user/jeu-gestion-foot/jeu/src/Match.Agents.Decision/Placement.cs`, `/home/user/jeu-gestion-foot/jeu/src/Match.Agents/MoteurAgents.cs` (l. 100-234), `/home/user/jeu-gestion-foot/jeu/src/Match.Agents.Physique/PhysiqueDuPas.cs` (l. 150-269), `/home/user/jeu-gestion-foot/technique/plan-technique.md` (l. 786-797), le rapport du développeur et celui de la Qualité.

> Note du CEO : sur S08, la Qualité a tranché depuis : R21 donne 74,19 et le code aussi ; l'erreur est dans l'exemple chiffré de la spécification (7,875 au lieu de 13,125). La reprise 2 devient une correction de l'exemple.
