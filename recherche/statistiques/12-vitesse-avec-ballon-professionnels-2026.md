# Course avec ballon et sans ballon : mesures sur joueurs professionnels (lues le 2026-12-29 par `tech-moteur-physique`, lot 54)

Aucune donnée de match (vitesse d'un porteur en jeu) n'a été trouvée : ces mesures sont des **tests de terrain**, sprints sur herbe, avec et sans ballon. Elles servent de repère pour la loi de course du porteur (R7, R8, R61, lot 54), jamais de cible. Recherches faites sur Europe PMC (texte intégral lu) ; rien de payant, aucune donnée de licence douteuse.

## 1. Source principale : 52 joueurs professionnels, sprint de 30 m de l'arrêt, avec et sans ballon

- Référence : *Journal of Human Kinetics*, 2026, DOI 10.5114/jhk/204820 (PMC13551331), « Effects of Dribbling constraints on Sprint Acceleration Performance and the Force-Velocity Profile according to Playing Positions in Professional Soccer Players ». Le nom de l'auteur principal n'est pas dans le texte lu : on cite le DOI.
- Qui : 52 joueurs de champ de première division tunisienne (âge 25,1 ± 3,4 ans, 179 cm, 75,1 kg) ; 10 défenseurs centraux, 10 latéraux, 12 milieux centraux, 11 milieux excentrés, 9 attaquants.
- Comment : herbe, deux essais de 30 m de chaque sorte, départ de l'arrêt (position décalée, au gré du joueur), vidéo à 240 images par seconde, temps intermédiaires à 5, 10, 15, 20, 25 et 30 m ; dribble : au moins quatre touches de balle, le joueur finit avec le ballon au pied. Profil force-vitesse de Samozino calculé sur les temps.
- Tableau 1 (moyennes par poste cD, WD, cM, WM, F ; moyennes pondérées par l'effectif ci-dessous) :

| Mesure | cD | WD | cM | WM | F | Moyenne pondérée |
|---|---|---|---|---|---|---|
| T5 sans ballon (s) | 1,30 | 1,25 | 1,24 | 1,23 | 1,25 | 1,253 |
| T5 avec ballon (s) | 1,49 | 1,49 | 1,47 | 1,40 | 1,40 | 1,451 |
| T20 sans ballon (s) | 3,37 | 3,34 | 3,27 | 3,24 | 3,24 | 3,291 (6,08 m/s) |
| T20 avec ballon (s) | 3,78 | 3,66 | 3,68 | 3,54 | 3,52 | 3,638 (5,50 m/s) |
| V0 sans ballon (m/s) | 8,29 | 8,57 | 8,34 | 8,56 | 8,68 | 8,48 |
| V0 avec ballon (m/s) | 7,60 | 8,20 | 7,90 | 8,05 | 8,23 | 7,99 |
| F0 sans ballon (N/kg) | 8,93 | 8,87 | 10,02 | 9,76 | 9,63 | 9,47 |
| F0 avec ballon (N/kg) | 6,69 | 6,74 | 7,10 | 7,80 | 7,70 | 7,20 |

Effectifs : 10, 10, 12, 11, 9. Calcul : `specs/moteur-de-match/calculs/course_du_porteur_lot_54.py reel`.

**Rapports avec ballon / sans ballon** : vitesse moyenne sur 5 m 0,864 ; sur 20 m 0,905 ; V0 (vitesse maximale théorique) 0,942 ; F0 (force horizontale de départ, soit l'accélération à l'arrêt) 0,761. Le texte annonce des pertes de 13 à 19 % sur T5 et de 8 à 11 % sur T20 selon le poste, et de 20 à 29 % sur F0 : le ballon coûte surtout au démarrage, peu à pleine vitesse.

## 2. Seconde source : 33 joueuses professionnelles, 20 m, avec ballon, sans ballon, zigzag

- Référence : Preissler et coll., *Scientific Reports* 2023, DOI 10.1038/s41598-022-27255-y (PMC9807573). Déjà notée dans `11-preissler-2023-vitesse-avec-ballon.md` (lue par la Qualité).
- **Précision sur la fiche 11**, vérifiée sur le tableau 1 du texte intégral : **sans ballon 22,39 km/h (6,22 m/s), avec ballon 20,37 km/h (5,66 m/s)**, rapport 0,910 (la fiche 11 a inversé les deux conditions dans sa deuxième ligne). Le protocole n'est pas « lancé » : le joueur part avec un pied à 30 cm de la première cellule, chronométré aux cellules sur 20 m ; un cône est posé 5 m après l'arrivée « pour courir sans ralentir avant la cellule » ; 5 à 8 touches de balle sur les 20 m (extérieur du pied) ; ce sont des joueuses.
- Zigzag de 20 m sans ballon (quatre sections de 5 m, cônes à 100°) : **13,81 km/h (3,84 m/s)**, soit 0,617 de la vitesse en ligne droite. Le moteur donne 0,55 à 0,66 sur le même parcours (déviation de 80°, une décision par pas ou toutes les 0,5 s) : sa loi de virage reproduit cette mesure ; le texte ne dit pas si « 100° » est l'angle intérieur (déviation de 80°) ou la déviation (sur 100° le moteur donne 0,45 à 0,47).

## 3. Ce que ces mesures disent et ne disent pas

- Disent : avec ballon, le joueur démarre nettement moins fort (0,76) et court presque aussi vite au maximum (0,94). Sur 20 m, 0,905 à 0,91 de la vitesse sans ballon.
- Ne disent pas : la vitesse d'un porteur **en match** (il court rarement en ligne droite, redécide, tourne, protège le ballon) ; la perte de vitesse **selon l'angle** du virage avec ballon (aucune mesure trouvée : la revue de Dos'Santos et coll. 2018, PMC6132493, dit seulement qu'un virage plus fermé impose une approche plus lente, « compromis angle-vitesse », sans valeur) ; l'effet d'un adversaire.
- Hors du modèle : ce sont des joueurs plus rapides que le « 50 » du moteur (20 m en 3,29 s sans ballon contre 3,61 s pour un joueur d'attributs 50). Les **rapports** servent ; les valeurs absolues relèvent de l'échelle des attributs (point L54-3, à `design-equilibrage`).

## 4. Recherches faites (pour `recherche/index-recherches-web.md`)

| Date | Question | Fichier |
|---|---|---|
| 2026-12-29 | Vitesse de course avec ballon et sans ballon de joueurs professionnels (sprint, profil force-vitesse), perte de vitesse dans un virage selon l'angle, vitesse du porteur en match | ce fichier (vitesse en match et perte selon l'angle : non trouvées) |
