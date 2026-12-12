# design-technique : règle contre le match bloqué (graine 18) (2026-12-12, lancé sur Opus)

Suite donnée par le CEO : defense.py lancé, « RÉSULTAT : aucun écart ». Positions réelles du pas 6 780 extraites dans `positions-graine-18-pas-6780.txt` (S43 reste à recaler dessus).

Rapport rendu (mot pour mot, hors tableau abrégé) :

**FAIT**
- Le point fixe est démontré par le calcul. B10 : couper 0,272, cadrer 0,255, presser 0,226 au cran 3 ; il coupe, et sa cible est l'endroit où il se trouve déjà. A4 : temporisation −0,0135 ; meilleure autre option (conduite à 45°) −0,0447 ; l'écart (0,0313) dépasse deux fois le bruit (0,0115) : A4 temporise à chaque décision, quelle que soit la graine. Rien ne bouge, donc les placements ne bougent pas non plus.
- Règle retenue : l'usure de la temporisation, écrite sous R45. La note de la temporisation perd `temporisation.usure` × max(0, t − `temporisation.delai_usure`) × 0,1, où t = pas écoulés depuis que le porteur a obtenu le ballon (nouveau champ, précisé sous R31).
- Pourquoi pas une prime à presser : elle ne joue que s'il y a un défenseur désigné ; au cran 1, le rayon de sortie est de 4 m, mais un adversaire à 9 m ferme encore une conduite.
- Pourquoi t compte toute la possession : sinon A4 ferait un pas de côté toutes les six secondes, puis se bloquerait à nouveau.
- Valeurs : `temporisation.usure` 0,01 note par seconde (0 à 0,05 ; 0 éteint la règle) ; `temporisation.delai_usure` 30 pas (28 à 100 ; en dessous de 28, S40 change).
- Critère « porteur bloqué » pour le lot : possession individuelle de plus de 300 pas (30 s), gardien compris ; le lot affiche par match le nombre et la plus longue possession, puis les graines. Cible : 0 sur 1 300. Sans la règle, la graine 18 doit sortir.
- Ce que Raphaël verra : le porteur coincé devant son but garde le ballon cinq à huit secondes, le défenseur planté sur sa ligne de passe, puis il repart balle au pied.
- R61, R75 et R76 non modifiées ; note sous R76.

**FICHIERS** : 01-etapes-1-2.md (note en tête ; R31 ; R45 ; R76 ; S43 ; deux réglages ; point 41) ; calculs/defense.py (partie 9 : S43, S40 avec usure) ; modele-de-donnees.md (5.1 « pas où il a obtenu le ballon » ; 4.6 ; tenue).

**VALEURS** : B10 cadrer 0,255, couper 0,2721, presser 0,226. A4 : passe au sol vers A9 −0,0663 ; lobée −0,0573 ; conduite vers le but −0,1381 ; conduite v+ −0,0447 ; v− −0,0590 ; temporisation sans usure −0,0135. Bruit max 0,00575, écart 0,0313. Sans usure : aucune sortie sur 27 000 pas. Avec usure : sortie au pas 62 sans bruit (conduite vers (10,66 ; −3,46)), entre 52 et 77 avec bruit. S40 ne change pas.

**À VALIDER PAR RAPHAËL** : point 41 (usure : 3 s sans effet, puis 0,01 par seconde) ; toutes les empreintes changeront.

**CE QUI RESTE** : recaler S43 sur les vraies positions ; graines 8 et 10 non analysées ; suite de B10 non calculée ; passe lobée sans B5 (−0,0130) non vérifiée ; numéro du point 41 à vérifier ; section 4 du modèle à 42 situations ; `s43.json` à écrire au code.
