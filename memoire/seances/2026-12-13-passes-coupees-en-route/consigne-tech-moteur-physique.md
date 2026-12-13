# Consigne du CEO à `tech-moteur-physique` : coder la tâche 2.2e (2026-12-13)

La spécification est écrite par `design-technique` : `specs/moteur-de-match/01-etapes-1-2.md`, section « Le temps de réaction (tâche 2.2e) » sous R57, point 44, et `jeu/donnees/reglages/agents.json` (`anticipation.reaction_moyenne` = 0,7, `anticipation.reaction_ecart` = 0,1 ; `anticipation.reaction_max` supprimé). Son rapport : la réaction vaut R = moyenne + écart × (1 − 2·anticipation/100), soit 0,8 / 0,7 / 0,6 s (8 / 7 / 6 pas) pour 0 / 50 / 100.

Comportement réel reproduit : un joueur ne part vers une passe qu'après l'avoir vue partir, en 0,65 à 0,75 s (`recherche/tactique/03-passes-coupees-en-route.md`, repère 1).

À faire, sur la branche courante (`claude/project-thread-fb1d4u`), sans commit (le CEO commite) :
1. Code : tous les lecteurs listés par la spec (`CourseAuBallon.cs`, `LeBallonJoue.cs` R58, `PhysiqueDuPas.cs`, `NomsDesReglages.cs`, `ReglagesDeLaDefense.cs`, `LeDefenseurDesigne.cs`). Aujourd'hui `./simu verifier` échoue tant que le code ne lit pas les nouveaux noms.
2. Les six tests décrits dans la spec, dont la non-régression (moyenne 0,3 et écart 0,3 redonnent l'ancienne règle). Aucun test sur un nombre d'interceptions.
3. Les programmes de `specs/moteur-de-match/calculs/` qui lisent l'ancien nom ou ont 0,3 s / 3 pas en dur (`ballon.py`, `chute_lobee.py`, `defense.py`, `course_sol.py`, `joueurs_au_ballon.py`, `diagnostic_passes_sol.py`) ; relance-les et donne les valeurs qui changent. `jeu/LISEZMOI.md` (ligne ~430, « 0,3 s ») et les empreintes qui y figurent.
4. Lance `./simu verifier` (le kit : `sudo apt-get install -y dotnet-sdk-10.0` s'il manque), puis `./simu match --graine 42` et `--graine 18`, et donne leurs empreintes. Mesure sur le match 42 le nombre de passes coupées (au départ et en route), en signal seulement.
Règles de l'équipe : skills `moteur-de-match` et `code-verifiable`. Rapport final : 15 lignes au plus (fichiers, nombre de tests, empreintes, signal).
