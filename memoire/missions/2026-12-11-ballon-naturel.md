# Mission : le ballon naturel (2026-12-11)

## Pourquoi

Avis de Raphaël après le premier match complet (fiche 1.4c2, validée) : « après une passe ou un tir, on dirait que le ballon ne freine jamais […] lorsque le ballon sort du terrain ou rentre dans les buts (ça vaut aussi pour la mi-temps), ça ne paraît pas naturel, le ballon se téléporte ». Il a demandé dès la tâche 1.2 que le ballon suive des principes physiques (vitesse, frottement, gravité).

Mesuré par le CEO (graine 42) : passe ratée lancée à 15 m/s ; ralentissement constant de 1,5 m/s² (`ballon.frottement`), soit 75 m de roulement ; le ballon sort encore à 8 à 10 m/s. À la sortie, il se fige sur la ligne (`etat` `mort`) et apparaît d'un coup au point de remise (six mètres : (−47 ; 0)) ; après un but et à la mi-temps, au centre.

## Ce qu'il faut produire, dans l'ordre

1. **`recherche-statistiques`** : repères réels sourcés (ralentissement d'un ballon qui roule sur l'herbe, traînée de l'air, vitesse d'une passe courte, longue, d'un tir ; distance d'arrêt d'une passe ratée), dans `recherche/statistiques/02-physique-du-ballon.md`, et une ligne à l'index des recherches.
2. **`design-technique`** : reprise de la spécification (R10 à R16 et ce qui touche la vitesse des passes, R63 à R67 pour les sorties) : un ballon qui ralentit selon ces repères ; un ballon sorti qui continue sa course hors du terrain et s'arrête de lui-même ; un but où le ballon finit dans le filet ; une remise où le ballon n'apparaît pas d'un coup au point de reprise (proposer la façon la plus simple qui ne se voit pas : le tireur va le chercher et le porte, ou un autre ballon est donné par le bord) ; la mi-temps. Chiffrer par un programme dans `specs/moteur-de-match/calculs/`.
3. **`tech-moteur-physique`** puis **`tech-affichage-match`** si besoin : le code, après relecture du CTO.

Ne pas bouger : le moteur produit le résultat ; le moteur factice ; le contrat du journal sauf ce qui est annoncé.

## Ajout (2026-12-11, 7 h 19, Raphaël)

« Autre gros problème, les engagements : après un but, l'équipe engage avant que l'équipe ayant marqué se soit replacée (tous dans leur moitié de terrain). » À reprendre dans R66/R50 : l'engagement n'est joué que lorsque chaque joueur est dans sa moitié (et les adversaires hors du rond central), comme le veut la loi du jeu ; dire combien de temps cela prend, chiffré, et quelle allure prennent les joueurs pour se replacer.
