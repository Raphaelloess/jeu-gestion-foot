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

## Code (point 3), consigne du CEO à `tech-moteur-physique`

Applique la reprise de la spécification du 2026-12-11 (`specs/moteur-de-match/01-etapes-1-2.md` : R5, R9, R11, R12, R50, R52, R63, R64, R66, R67, R91 à R96, et la section « Ballon naturel : situations revues », dont les valeurs calculées font foi) ; rapport de `design-technique` : `memoire/seances/2026-12-11-ballon-naturel/design-technique.md`. Valeurs dans `jeu/donnees/reglages/agents.json` (`ballon.frottement` retiré ; `ballon.roulement_base`, `ballon.roulement_par_vitesse`, `ballon.air`, `passe.vitesse_arrivee` 9, `hors_terrain.marge`, `hors_terrain.profondeur_filet`, `engagement.rayon_rond`). Modules : Physique, Décision pour ce que la spécification lui confie (lieu de la remise, engagement conditionné, replacement), État si besoin, données, tests ; tout autre fichier s'annonce. Ne bougent pas : le moteur factice (`--moteur factice --scenario essai`, `2bc9.97be.63b1`) ; le contrat du journal sauf ce qui est annoncé. Toutes les empreintes agents changent : donne l'ancienne et la nouvelle, mets à jour `jeu/LISEZMOI.md` et `tests/references/empreintes-agents.json`. Chaque valeur de la section « situations revues » se retrouve dans le journal, ou l'écart est chiffré. Fréquences sur 200 graines, Wilson. Donne ce que la Visionneuse devra dessiner (abords, filets, panneau « Mi-temps ») ; tu ne touches pas `visionneuse.js`. Rapport mot pour mot dans `memoire/seances/2026-12-11-ballon-naturel/tech-moteur-physique.md`.

## Rapport du CEO (2026-12-11)

- **Livré** : freinage réel (a = 0,4 + 0,17·v + 0,009·v², repères `recherche/statistiques/02-physique-du-ballon.md`), passe calculée pour arriver à 9 m/s, ballon sorti qui roule jusqu'à 6 m, but dans le filet, tireur qui va chercher et porte le ballon, renvoi du gardien après un but, engagement après replacement, panneaux « Mi-temps » et « Fin du match ». 817 tests. Match 42 : `bfca.f943.0f09` (28-20, 130 tirs). Validé d'avance par Raphaël (carte « Oui, tout »).
- **Qualité** (`qualite/rapports/2026-12-11-verification-ballon-naturel.md`) : code accepté ; roulement recalculé à 0,005 m ; match 42 : ballon jamais au-delà de 6 m, 48 buts au filet, 50 engagements sans anomalie ; touche 7,25 s, six mètres 7,8 s, engagement 13,2 s en moyenne. Sauts restants : contrôles ratés (voulus, R59), mi-temps (sous le panneau). Fiche : trois erreurs corrigées par le CEO.
- **CTO** : oui sous réserve (texte de R91 à aligner). Écarts acceptés : `gardien_provisoire.vitesse` non lue, engagement 11,5 s, renvoi qui roule 17 m après le centre (à montrer à Raphaël).
- **Reprises** : `design-technique` (R91, engagement 11,5 s, seuils.md « ordre de grandeur ») ; `gardien_provisoire.vitesse` et 6 m / 2 m dans l'en-tête au prochain changement d'empreintes.
- **En attente** : essai de Raphaël (`qualite/fiches-de-test/2026-12-11-ballon-naturel.md`).
