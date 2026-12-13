# Consigne du CEO à `tech-moteur-ia` : coder la tâche 2.2f (2026-12-13)

Spécification écrite par `design-technique` : `specs/moteur-de-match/01-etapes-1-2.md`, R37 (barrée) et section « La ligne lue au temps » sous R38, point 45 ; `jeu/donnees/reglages/agents.json` (`passe.marge_ligne` = 0,3). Son rapport : `memoire/seances/2026-12-13-passeur-ligne/design-technique.md`. Le CEO a lancé `specs/moteur-de-match/calculs/passeur_ligne.py` : « RÉSULTAT : aucun écart » ; sortie complète dans `specs/moteur-de-match/calculs/passeur_ligne-sortie.txt` (bloc « VALEURS À REPORTER », dont S12 et S13 recalées).

Comportement réel reproduit : le passeur choisit une ligne qu'aucun défenseur n'atteint à temps (réaction + course contre temps du ballon), ou renonce (`recherche/tactique/03-passes-coupees-en-route.md`, repère 3).

À faire, sur la branche `claude/project-thread-fb1d4u` (à jour de main), sans commit :
1. Le code dans `LePorteurDecide` (et ce qu'il faut ailleurs) ; le calcul du temps du ballon (R12/R52), dont la Décision et la Physique ont toutes deux besoin, se range dans `Match.Agents.Etat`, comme `TempsDeReaction` et `DureeDeCourse` : un seul exemplaire.
2. Les 11 tests de la spec, sans test sur un nombre d'interceptions ; S12 et S13 recalées et les valeurs du bloc reportées dans la spec ; `calculs/defense.py` parties 9 et 10 (f à l'ancienne) retouchées et relancées.
3. Au passage, retouche (b) du CTO sur 2.2e : le contrôle des plages de `anticipation.reaction_moyenne` et `reaction_ecart` se fait dans `TempsDeReaction`, pas seulement dans `LeBallonJoue.cs`.
4. `./simu verifier` (kit : `sudo apt-get install -y dotnet-sdk-10.0` s'il manque), `./simu match --graine 42` et `--graine 18`, empreintes ; `jeu/LISEZMOI.md` à jour. Signal sur le match 42 (pas une cible) : `python3 specs/moteur-de-match/calculs/passes_coupees.py` (passes coupées au départ et en route, avant : 102 et 334), tirs et buts.
Skills : `moteur-de-match`, `code-verifiable`. **Écris ton rapport final mot pour mot dans `memoire/seances/2026-12-13-passeur-ligne/tech-moteur-ia.md`**, puis rends-le au CEO : 15 lignes au plus.
