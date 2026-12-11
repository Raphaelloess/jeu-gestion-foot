FAIT : tâche 1.5a, mesure seule, aucun code du jeu touché. Match : 3,1 s (graines 1, 42, 43, 2026, empreintes identiques aux références). Lot de 100 : 181 s à 1 fil, 57 s à 4, 65 s à 8, soit 1 000 matchs en 30 min, 9,5 min, 10,8 min. Mêmes résultats à 1, 4 et 8 fils (cmp identique).
Machine : Linux, 4 cœurs, pas le Mac. Pour le Mac, environ 3,5 min les 1 000 matchs : estimation, non mesurée.
Part d'un match : placement 34 %, physique 29 %, porteur 10 %, texte 11 % et empreinte 3 % (14 % ensemble). Mémoire : pic 185 à 197 Mo.
`./simu lot` refuse le moteur agents (1.5b) : j'ai appelé `LotDeMatchs` depuis un outil sous /tmp.
FICHIERS : technique/performance.md ; ce rapport. Outil provisoire : /tmp/perf (perdu au redémarrage).
COMMENT VÉRIFIER : lire technique/performance.md. Sur le Mac : `time ./simu match --graine 42` doit donner `2aa2.640e.cc02` en 3 s environ (lancé ici : 3,29 s).
À VALIDER PAR RAPHAËL : les budgets proposés (match 3 s, lot de 1 000 en 10 min, 500 Mo). Pour le CTO : la durée d'une saison entière n'est pas chiffrée.
CE QUI RESTE : rien sur le Mac ; 1 000 matchs extrapolés de 100 ; parts mesurées sur une graine. Trois pistes classées, non appliquées. `./simu nettoyer` fait.
