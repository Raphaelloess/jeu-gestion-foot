# qualite-verificateur : contrôle de 2.1c (rapport rendu, mot pour mot)

VERDICT : ACCEPTÉ AVEC RÉSERVES. Rapport : /home/user/jeu-gestion-foot/qualite/rapports/2026-12-11-etape-2-tache-2-1c.md

1. CourseAuBallon.cs : conforme. Seul le drapeau `sansFreinage` change. Le freinage ne s'applique que dans le bloc `ballon.EnLAir`, aux 3 motifs (ballon_libre, reception, interception). Le ballon au sol, les passes au sol et le ballon libre restent sans freinage. Qui court, le point, le moment, le motif et la formule du temps d'accès n'ont pas bougé.
2. R53_Centre : modification acceptable. A9 passe de 6 m à 2 m. Le test protège toujours le choix du receveur (A9 oui, A10 non), l'issue « recue », `touche_par` et le motif reception. Il ne protège plus le cas « A9 arrive depuis 6 m ». Cette perte est assumée dans un commentaire et reprise par R57_CeQueCouteLeFreinage, qui rejoue la situation d'origine à 6 m. Ce n'est pas un test réglé pour passer.
3. R57_CeQueCouteLeFreinage : il constate bien l'effet. Il vérifie « sans_suite », l'absence de contrôle, les vitesses de A9 aux pas 15, 16 et 17 et la distance de 1,50 m. J'ai copié les nouveaux tests dans un worktree de HEAD~1, puis lancé les 8 tests 2.1c : 5 échouent sur l'ancien code, dont celui-ci. Les 3 tests de non-régression passent. Le worktree est supprimé.
4. s14-longue, graine 1 : confirmé dans le journal. A10 est à 7,02 m/s au pas 227, puis 6,58 (pas 228), 5,95, 5,44 et 4,78 (pas 231). Son contrôle (reception) est au pas 264.
5. s19-centre-5 : le ballon vole environ 1 s. A11 est à 7,5 m du point et ne va qu'à 2,8 m/s à la retombée (pas 10). Il n'atteint jamais la zone de freinage, et ensuite le ballon est au sol. s21 : aucun joueur libre ne court vers le point (A4 est porteur, B10 et B11 sont figés). Ces deux raisons viennent de la lecture du journal. Je ne les ai pas démontrées par un test.
6. LISEZMOI : les corrections sont justes.
   - Score 18 à 24, 128 tirs, 42 coups d'envoi : relancés avec controle_ballon_naturel.py, « aucun écart ».
   - Empreinte f4b9.67c8.2e5c, et s14-longue c4f0.a43d.20af.
   - Mi-temps : fin de période au pas 22348, carré B7 au centre avec le ballon sur la trame 22349.

Écarts :
1. Mineur : l'explication du point 5 n'est pas documentée.
2. À VALIDER PAR RAPHAËL : la règle fait manquer un centre dont le receveur est à 6 m du point (« sans_suite »). La spécification le prévoit. L'autre lecture, ne freiner que si l'on arrive avant le ballon, est à trancher par la Conception.

Fin : `./simu nettoyer` est lancé. `git status` ne montre que mon rapport (non suivi).
