# Consigne du CEO à `tech-moteur-physique` : coder la tâche 2.2h (2026-12-13)

Spécification : `specs/moteur-de-match/01-etapes-1-2.md`, paragraphe « Le receveur visé n'attend pas (tâche 2.2h) », juste avant « Le temps de réaction (tâche 2.2e) ». Branche `claude/project-thread-fb1d4u`, qui contient déjà ta tâche 2.2g (commit ed2bf88), sans commit de ta part.

Comportement réel : le receveur désigné sait que la passe est pour lui et vient au ballon (fiche `recherche/tactique/02-comportements-defensifs.md`). Défaut : depuis 2.2e il attend 0,7 s ; dans le match 42 de main (2.2f), la passe de A10 vers A11 au pas 873 file derrière A11, qui garde son placement 7 pas ; 51 passes perdues derrière le receveur contre 5 avant 2.2e.

À faire : la règle (exemption du visé pour R57 et R58 sur cette passe), les tests de sens de la spec, le compteur « perdue derrière le receveur » à part des vraies interceptions (dans `specs/moteur-de-match/calculs/passes_coupees.py` ou un champ du journal, au choix le plus simple), `./simu verifier`, empreintes des graines 42 et 18, `jeu/LISEZMOI.md`. Signal sur le match 42 (pas une cible) : perdues derrière le receveur, interceptions vraies, réceptions ratées, coupées en route, tirs, buts.
**Écris ton rapport final mot pour mot dans `memoire/seances/2026-12-13-controles-rates/tech-moteur-physique-2-2h.md`**, puis rends-le : 12 lignes au plus.
