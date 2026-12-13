# Consigne du CEO pour la relecture de la tâche 2.2f (2026-12-13)

Tâche : la fermeture f de R37 (passe au sol) se lit au temps : pour chaque adversaire, retard = temps d'accès (réaction + course) − temps du ballon jusqu'au point, marqueur du receveur compris ; f = borner01(1 − retard / `passe.marge_ligne`), marge 0,3 s **sans source**. Comportement réel : `recherche/tactique/03-passes-coupees-en-route.md`, repère 3. Spec : `specs/moteur-de-match/01-etapes-1-2.md`, R37 et « La ligne lue au temps » sous R38, point 45 ; rapport de la spec : `memoire/seances/2026-12-13-passeur-ligne/design-technique.md` ; rapport du code : `memoire/seances/2026-12-13-passeur-ligne/tech-moteur-ia.md`. Diff du code et des réglages : `memoire/seances/2026-12-13-passeur-ligne/diff-2-2f.txt` (branche `claude/project-thread-fb1d4u`).

Vérifié par le CEO : 1 066 tests verts ; graine 42 `9efc.c089.77c1`, graine 18 `03f0.3367.a8b5` ; au pas 622 du match 42, B8 passe à B11, reçue. Signal (pas une cible) : passes coupées en route 251 (334 avant), au départ 93 (102), 25 buts (37).

- **qualite-verificateur** : le livrable existe, marche, correspond à la spec ; relance `./simu verifier` et les deux empreintes dans `jeu/` (kit : `sudo apt-get install -y dotnet-sdk-10.0` s'il manque) ; aucun test ne vise un nombre ; l'écart signalé dans s20-adversaire est-il acceptable ?
- **chef-cto** : relis le diff : justesse, un seul exemplaire du calcul (`RoulementDuBallon`, `TempsDeReaction`), le passeur qui lit les vrais attributs des adversaires (point 45 b). Dis « accepté », « accepté avec retouches » (lesquelles) ou « refusé ».
Chacun **écrit son rapport final mot pour mot** dans `memoire/seances/2026-12-13-passeur-ligne/<son nom>.md`, puis le rend au CEO : 12 lignes au plus.
