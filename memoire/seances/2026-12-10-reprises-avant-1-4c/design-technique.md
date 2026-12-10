RIEN LANCÉ (aucun outil). Au CEO : `python3 specs/moteur-de-match/calculs/hors_jeu.py` (nouveau ; attendu : « 0,30 m, sept pas » CONFORME, « RÉSULTAT : aucun écart ») et `python3 specs/moteur-de-match/calculs/tir.py` (aucun « ARRONDI »).

1. FAIT. R57 : point d'accès gardé jusqu'au bout ; le reste refait à chaque pas.
2. FAIT. R87 (rappels R58, R66, R69) : la Physique écrit `reception`, `interception`, `ballon_libre`, `remise`, `conduite`, `temporisation`, et déclenche `CONTROLER`, `ARRETER`.
3. FAIT. R1, R58, R59, R62, R63, R66 ; S23 : 3 à 12 sur 20.
4. FAIT. R55, R57, R70, exemple 2, contrat du journal.
5. FAIT, proposition non appliquée (point 25). Marge définie, mais nulle pour un joueur visé entre L − marge et L. Reculer dès L − marge ; 1,0 m. Nombres à la main.
6. FAIT. R50, points 26 à 28 : `remise.allure` proposée à 0,6 ; aucune valeur changée.

POUR 1.4c : la Décision rend déplacement et motif pour chaque joueur, gardien compris ; jamais ces six motifs ni ces deux gestes. Deux trous : R37 doit faire le test de R62 (rien écarter sur touche ou six mètres) ; personne ne fait temporiser pendant `controle.delai` (proposition : `TEMPORISER` à l'obtention).

CONTRADICTIONS : R87 et R1 contre le code ; R75, R76 lisent R57, calculée après la Décision ; plan (« en mouvement », journal trié) ; R6 contre l'avis sur le score (point 27).

NON FAIT : `specs/modele-de-donnees.md` (hors consigne) ; S24 à S26 après la remise.

Fichiers : `/home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md`, `calculs/hors_jeu.py`, `calculs/tir.py`.
