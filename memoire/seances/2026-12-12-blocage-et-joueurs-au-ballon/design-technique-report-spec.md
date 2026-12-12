# design-technique : report dans la spec (étape 1, branche etape-2-2-spec) (2026-12-12, lancé sur Opus)

Suite donnée par le CEO : joueurs_au_ballon.py et defense.py lancés, « RÉSULTAT : aucun écart » ; k = 1 marqué « choisi par Raphaël le 2026-12-12 » ; commité sur `etape-2-2-spec`.

Rapport rendu (points principaux) :
- Sujet 1 reporté sous R57 : règle, filtre « avant le receveur » (abscisse sur la trajectoire, pas le u des Notations), k, 7 tests, 3 compteurs. Option (a) sous R58 (`controle.rayon_surpris` = 0,4 m, 3 tests, 1 compteur). (b) laissée à design-tactique. Points 42 et 43 pour Raphaël.
- joueurs_au_ballon.py, section 1 : sans filtre k = 1 → B4, k = 2 → B4, B5 ; A10 au plus tard au pas 17 ; avec filtre, personne ; variante 1b (B8, B9 rapprochés) : k = 1 → B8, k = 2 → B8, B9.
- defense.py, partie 10 (positions réelles du pas 6 780) : seul B10 a A4 dans son rayon ; B10 cadrer 0,255, couper 0,2789 (X = A10), presser 0,2134 ; A4 pression 0, temporisation −0,0072, meilleure autre (passe au sol vers A5) −0,0199, e = 0,0127 > 2 × bruit = 0,010 ; sortie avec usure au pas 47 de la possession (37 à 57 selon la graine) ; graine 18 rejouée : vers le pas 6 821 (6 811 à 6 831) si le match est identique jusque-là.
- modele-de-donnees.md 4.6 : 194 valeurs (196 avec `temporisation.*`).
- CE QUI RESTE : vérifier dans la trame si le partenaire X de la coupe de B10 est A10 (R76) ou A11 (code) ; marge mince (e − 2 × bruit = 0,0027) ; moyen d'éteindre le filtre pour la non-régression laissé à la Technique ; trois lectures à confirmer par le CTO (filtre refait à chaque pas, coureur qui s'arrête ; visé encore en réaction sans point = pas de filtre ; gardien compté parmi les partenaires dans la partie 10).
