# tech-moteur-physique : 2.1e, étape 2, code (2026-12-12, lancé sur Opus)

Vérifié par le CEO : 984 sur 984 ; graine 42 `f325.cc4c.2559` deux fois ; factice `2bc9.97be.63b1` ; s22 `4888.b2af.5ab8` ; course_sol, defense, chute_lobee sans écart. Code commité sur la branche `etape-2-1e` (pas sur main, pour ne pas casser la fiche 2.2b de Raphaël).

Rapport rendu (mot pour mot) :

FAIT : la variante 2.1e de R57 est codée et testée, et j'ai relancé chaque mesure. Les valeurs de la spec sont retrouvées : S22 (point au pas 9, u = 61,97, « attend », contact au pas 9 à 0,42 m, ballon à 11,46 m/s), S23 (pas 4, u = 59,95), A9 (pas 15, 0,380 m), B11 (pas 11, 0,626 m). A10 ne choisit jamais en l'air dans `s14-longue` : c'est A11 qui reçoit le dégagement, en attaque. Aucune condition d'arrêt n'est donc atteinte.
`./simu verifier` : **984 sur 984**. Le moteur factice reste `2bc9.97be.63b1` et `mathematiques.json` n'a pas changé.

- Renommage dans Match.Agents.État : `ChoixDeCourseEnLAir` devient `ChoixDeCourseAuBallon`, ajout de `PasDuBallonAuPoint` (5.1).
- Ballon à l'arrêt, et point d'arrêt : course avec freinage.
- `Math.Ceiling` remplacé par « pas entiers du vol + 1 » ; aucune empreinte n'en dépend.
- 6 appels de l'ancien `ChoixDeCourse` réécrits ; 11 tests de la spec couverts (8 nouveaux). Bascules : `python3 specs/moteur-de-match/calculs/bascules_2_1e.py <nom>`, 7 bascules, chacune fait échouer 1 à 10 tests.

Empreintes, graine 1 : 12 situations changent sur 63.
| Situation | Avant → après | Raison |
|---|---|---|
| s22 | 09ca.8318.ad35 → 4888.b2af.5ab8 | B6 attend : il freine et se pose au bord de la trajectoire |
| s26 | 0e95.05b3.ea77 → 51a6.dee3.0c21 | A10 attend : contact en u = 74,59 au lieu de 74,30 ; 17 événements au lieu de 20 |
| s28 | 61c2.2286.bc15 → d685.b1a1.573c | Ballon en l'air, estimation 2.1e : B4 attend, contrôle au pas 68 au lieu de 69 |
| s11, s13-risque-5 | → 9cf9.c3e9.cac3, a578.73f3.9f1f | A10 receveur attend ; mêmes événements |
| s25 | 0e1d… → 21ec.f4b1.8bdc | B4 attend ; mêmes événements |
| s15-vision-90 | e6b0… → 3453.d2db.7785 | Nouveau point en temps lancé : contrôle au pas 19 au lieu de 20 |
| s24, s27, s27-engagement | → 71ea.e22b.5a56, 720d.4635.7f84, a892.2195.1ab9 | Le receveur de la remise a un autre point ; la suite change (s24 et s27 : un tir de plus) |
| s14-courte, s14-longue | → a796.c5b0.0cf1, 7773.10e8.d3b5 | Dès le pas 54, de nouveaux points au sol : la suite n'est plus la même |

Matchs de référence : graine 1 `4d4b.e040.a6d7`, 42 `f325.cc4c.2559`, 43 `e377.ab18.c8f1`, 2026 `43fb.e6d9.e07d`. Réglages `2cef.cd47.993b` (192 valeurs).

Lot de 100 matchs, rien réglé : 12 verts sur 14 avant, 13 sur 14 après (SOU-C4a +13,90 R → −21,31 V ; SOU-C5b +0,49 R 5/10 → −0,71 R 2/10 ; les autres verts). Hors compte : passes réussies 44,96 → 40,80 % ; tirs par match 61,65 → 99,24.

Filet « en retard » : 126 991 déclenchements sur 1 300 matchs (~98 par match, 95 dans le match 42). 73 cas : joueur déjà à `controle.rayon` du point (n = 0, sa vitesse n'est pas comptée) mais qui s'en éloigne ; il choisit « attend », son élan l'emporte, il sort du rayon. 22 cas : en attaque, la copie passe à 1,01 m du point et se met à tourner autour.

`diagnostic_passes_sol.py`, « prises par le visé » : 453/1 100 (41,2 %) → 498/1 124 (44,3 %) ; classement A/B à adapter.

COMMENT VÉRIFIER : `./simu verifier` (984 sur 984) ; `./simu rejouer --graine 42`, 00:04 à 00:05 : le 10 bleu ralentit (4,8 → 2,2 m/s), ne dépasse pas la trajectoire, contrôle réussi à 00:05 ; 01:37 à 01:38 : le 10 jaune arrive juste à temps, attaque et prend la passe du 11 ; `./simu situation S22 --graine 1` : `4888.b2af.5ab8`, le carré 6 ralentit et se pose. L'exemple de 0:12 n'existe plus (le match change dès le pas 20) ; B11 est prouvé par le test « R57 (variante 2.1e) [6, 9] ».

À VALIDER PAR RAPHAËL :
- Le match 42 passe de 15 à 40 buts et de 63 à 118 tirs. À signaler à `qualite-realisme` et `design-equilibrage`.
- Les receveurs attendent bien plus souvent que prévu : 611 choix « attend » sur 840.
- Le filet « en retard » se déclenche ~98 fois par match (point de spec pour `design-technique`).
- Écarts dans la spec : test 8 dit « attaque » pour S22 (testé « attend ») ; ligne « Marge 0 / 0,1… » pour S22 ; compte des réglages à 192.
- Recommandation appliquée pour 2.1d (même estimation en l'air) : elle change s28.

CE QUI RESTE : lot de 100 en 22 min 56 s au lieu de 10 min 12 s ; `diagnostic_passes_sol.py` à adapter ; rien commité ; `./simu nettoyer` lancé.
