Programme : specs/moteur-de-match/calculs/fermeture_des_lignes.py, `s68_scene()` et `s68()` modifiés (pas lancé : je n'ai pas de terminal). À lancer par le CEO, depuis la racine : `python3 -I specs/moteur-de-match/calculs/fermeture_des_lignes.py`. En cas d'ÉCART, me rendre la sortie de S68.

CAUSE (calculée, R76) : « couper » bat « cadrer » quand V(X) > 0,025 + 1,5 × V(B8) = 0,1229, soit X à moins de 36,0 m du but. Le sortant est à moins de 5 m de toute ligne dès qu'il cadre (point K à 2 m du ballon), donc seule la note compte. B9 (31 ; −6) : V = 0,140, couper 0,350 > cadrer 0,315, d'où le passage au pas 16 (redésignation, A8 alors près de la ligne vers B9). La scène est reprise ; le moteur et le constat ne changent pas.

SCÈNE REPRISE (4 positions, le reste et les 40 pas inchangés) : B9 (33 ; −20) ; A7 poste (42 ; −8) ; A9 poste (46 ; −20) ; A11 poste (54 ; 0).
- Sortant : couper vaut au plus 0,300 (vers B10), presser au plus 0,30, cadrer 0,315 : A8 cadre à chaque redésignation, où qu'il soit. Désigné : A8 garde le rang (k = 19 contre 20 pour A10 au pas 6, 16 contre 18 au pas 11).
- Pas 1, à la main : A10 → B10 en (45 ; 7) ; A7 → B9 en (37,32 ; −12,73) (6,65 m contre 15,15 m pour A11) ; A11 → B11 en (44,25 ; −3,51), avant le point de rencontre W (vers 22 m sur 26,8) ; A9 sans ligne (placement). B9 marqué par A5 (plus A4). B9 est le 7e partenaire le plus proche de B8 : il ne fait pas partie de ses options.
- Lot éteint : la ligne vers B10 est libre (A8 à 0,77 m de la ligne, à 1,85 m du ballon ; A6 couvreur à 4,06 m). Passe vers B10 ≈ 0,078, B7 ≈ 0,041, lob vers B11 ≈ 0,022 : B8 joue vers B10.
- Lot allumé : les lignes vers B10 et B11 sont fermées (f = 1, corps sur la ligne avant W). B7 ≈ 0,041, lob vers B11 ≈ 0,018 (A7 à 2,78 m de B11) : B8 joue vers B7.
Nouveaux contrôles du programme : notes cadrer et couper, B9 hors des 6 options, « cadrer » à toute redésignation, prises et points d'ombre au pas 1, A5 au lieu de A4.

POUR tech-moteur-ia (après une sortie du programme sans écart) :
s68.json ET s68-sans-regle.json : B9 `position` [33, -20] ; A7 `poste` [42, -8] ; A9 `poste` [46, -20] ; A11 `poste` [54, 0] ; `description` réécrite (A10 → B10, A7 → B9, A11 → B11, A9 sans ligne, B9 marqué par A5, A8 cadre jusqu'au pas 40) ; `affichage.pastille` A11 au lieu de A9 (proposé).
TestsDeLaFermetureDesLignes.cs, test S68 (lignes 276 à 301) :
- ligne 282 : (Ferme A7, A10, A11) = (9, 10, 11) au pas 1, et Motif(t1, A, 9) = « placement » ;
- ligne 290 : au pas 40, Motif A8 = « cadrage » ; Ferme A10 = 10, A11 = 11, A7 = 9 (motif « ombre ») ; Motif(t40, A, 5) = « marquage » (A5, plus A4) ; ajouter : A8 a le motif « cadrage » à toutes les trames ;
- ligne 291 : supprimer (A7 et A10 ne regagnent plus leur place) ;
- lignes 294 à 300 : séparer les deux parties. Lot allumé : Fermeture 1 vers B10 et B11, CibleDuChoix ni 10 ni 11 (choix exact : celui du programme, B7 attendu). Lot éteint : choix passe vers B10 ou B11 (B10 au sol attendu), Fermeture vers B10 = la valeur du programme (0 attendu). Ne plus lire d'option vers B9 (hors des options) ;
- DisplayName et commentaire de la ligne 25 : retirer « les deux ÉCART » ; puis relever les empreintes de s68 et s68-sans-regle dans le LISEZMOI.

FAIT : cause des 2 ÉCART de S68 chiffrée (seuil de R76), scène reprise (4 positions), programme et spécification mis à jour, liste des changements pour tech-moteur-ia.
FICHIERS : specs/moteur-de-match/calculs/fermeture_des_lignes.py ; specs/moteur-de-match/02-cycle-2-6-lot-1-fermeture-des-lignes.md (S68, « [reprise du 16] », point 7, cas limite A5) ; ce rapport.
COMMENT VÉRIFIER : lancer la commande ci-dessus. Section S68 : aucune ligne ÉCART ; « A8 désigné … option cadrer à chacune » CONFORME ; À REPORTER « figé 40 : lot allumé, B8 choisit … B7 … ; lot éteint, … B10 … ; preneurs : B9 ← A7, B10 ← A10, B11 ← A11 ». Dernière ligne : « RÉSULTAT : aucun écart ».
À VALIDER PAR RAPHAËL : rien de nouveau. Les positions sont celles d'une scène de test, pas une règle.
CE QUI RESTE : le lancement (CEO). Les nombres ci-dessus sont calculés à la main ; trois marges sont minces : course de A10 jusqu'au pas 40 (environ 33 pas estimés), lob vers B11 contre B7 (0,022 d'écart, à peine plus que deux fois le bruit), rang de A8 contre A10 au pas 6. Le programme tranche. Pas touché aux fichiers du jeu ni aux tests (rôle de tech-moteur-ia).
