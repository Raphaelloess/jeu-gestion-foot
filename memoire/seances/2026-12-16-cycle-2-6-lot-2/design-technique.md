PROGRAMME : `specs/moteur-de-match/calculs/declenchement_pression.py`. Il n'a jamais été lancé : c'est au CEO de le lancer (`python3 declenchement_pression.py` depuis `specs/moteur-de-match/calculs/`). Il simule le jeu pas à pas, de 0,1 s : R7/R8 (`course.py`), le départ arrêté de R115, la ligne et les menaces du lot 1, R76 à R79, les notes du porteur avec le dribble de R47 et l'usure. Il couvre S71 à S78, avec les variantes écrites et les variantes proposées, et les tests (4), (9), (10) et (11).

VERDICT : à préciser, sans blocage. Les sept règles sont codables si les précisions P1 à P14 sont acceptées. P1 est la plus importante : les filtres R119 et R123 doivent jouer aussi dans le test « un autre de rang 1 » du cas (e). Sinon, on change de désigné à chaque pas.

Scènes qui ne montrent pas ce qu'elles annoncent (on change la scène, pas le constat) :
- S76 `il-avance` : A6, déjà sur le porteur et de rang 1, garde la sortie. A3 ne sort jamais. Correction : la variante se joue sans A6, sur 70 pas. A3 sort vers le pas 26, et la rencontre se fait à environ 3,2 m devant sa ligne.
- S77 `il-fuit` : A6, posté en (42 ; 0), prend la sortie vers le pas 12. Correction : sans A6, sur 40 pas. Sans le terme w_P / m, A3 suit à environ 5,4 m.
- S72 `cote` et S75 au pas 41 : le cadreur est posé à 2 m pile, la borne exclue du dribble de R47, donc l'arrondi décide. Proposition : le « dribble » du porteur est mis à 0 dans ces deux scènes. Le programme calcule les deux branches.
Nombres corrigés : 4,62 ; 0,69 ; 1,53 ; 6,33 ; 14,59 ; (29,32 ; 10,05) ; S71 `seul-sans-regle` 33 m ; S78 : deux intervalles, et non trois. Durées : 60 pas pour S73 `conduite`, S74 `appel` et S78 `conduite`. Les vitesses de S77 sont des plafonds (4,66 m/s lot éteint).
Frottement avec le lot 1 : `FermerLesLignes` doit exclure le couvreur de R121, et non celui de R79. R118 lit la cible de R120.

FAIT : relecture du lot 2 (R119 à R125). Note en tête de la spec, marques « [relecture] » en section 6, section finale avec VERDICT, P1 à P14 et 11 points à coder. Programme de vérification écrit.
FICHIERS :
- specs/moteur-de-match/calculs/declenchement_pression.py (créé)
- specs/moteur-de-match/03-cycle-2-6-lot-2-declenchement-de-la-pression.md (note en tête, section 6, section finale)
- specs/modele-de-donnees.md (section 7 : motif `resserrement`, 7 réglages, 7 clés ; section 8 : les deux sens de « couvert »)
- memoire/seances/2026-12-16-cycle-2-6-lot-2/design-technique.md
COMMENT VÉRIFIER : le CEO lance le programme. On doit voir une ligne « OK » ou « ÉCART » par contrôle, puis la liste des nombres à reporter. Les points à regarder sont S72 `cote` (B6 part-il vers la touche ?), S75 au pas 41, le pas de sortie de A3 dans S76 `il-avance` proposée, les vitesses de S77 et l'intervalle maximal de S78. Chaque ÉCART me revient pour correction. Dans la spec, on cherche « [relecture] » et la section « RELECTURE TECHNIQUE 2026-12-16 (lot 2) ».
À VALIDER PAR RAPHAËL : P1 (portée des filtres R119/R123) ; P10 (R121 ne joue pas pendant un duel) ; le « dribble » du porteur mis à 0 dans S72 `cote` et S75, si les branches divergent ; la reprise de S76 `il-avance` et de S77 `il-fuit` sans A6.
CE QUI RESTE : je n'ai pas de terminal, donc le programme n'a pas été lancé et les nombres sont faits à la main. Les points A à M de la spec relèvent de design-tactique et de Raphaël : je ne les ai pas touchés.
