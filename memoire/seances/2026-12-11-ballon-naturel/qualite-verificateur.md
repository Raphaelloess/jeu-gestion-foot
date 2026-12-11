VERDICT : code ACCEPTÉ ; fiche de test À REPRENDRE (3 erreurs). Aucun commit.

FAIT
- `./simu verifier` 817/817. Matchs 1, 42, 43, 2026 deux fois : empreintes identiques au JSON. Factice 42 : 2bc9.97be.63b1. 56 situations deux fois : 56/56 conformes à LISEZMOI.
- Mon programme : 12 m/s donne 35,589 m, pas 93 ; passe de 20 m : départ 15,3819, arrivée 9,00 m/s au pas 17. Journal S02 : 35,59 m, écart ≤ 0,005 m. Journal S22 : départ conforme (≤ 0,005 m) ; arrivée illisible (interception au pas 9).
- Mutations : `roulement_par_vitesse` 0,20 : 59 tests rouges ; `marge` 8 : 24 rouges ; empreintes changées. Essai Playwright : TOUT PASSE. Copie supprimée, `./simu nettoyer` fait.

JOURNAL 42
- Hors lignes : max 6,00 m. 48 buts : filet 2,00 m max. 50 engagements : 0 anomalie.
- Sauts du ballon (> 2,8 m par pas) : 62 aux contrôles ratés (max 4,37 m, voulus par R59) ; 1 à la mi-temps (19,11 m, 22 joueurs jusqu'à 101 m, couvert par le panneau) ; fin de match : hauteur 8,82 à 0 en un pas.
- Durées : touche 7,25 s ; six mètres 7,79 s ; engagement 13,16 s (11,1 à 22,6 ; 6 sur 48 dépassent les 18 s estimés par la spec).

ERREURS DE LA FICHE
1. Étape 7 : à 37:00, aucun panneau. Mi-temps à 36:57 (pas 22173) ; lancer la lecture avant.
2. Étape 6 : la remise est à 00:11 ; 00:12 est la passe.
3. Dernière ligne : « touche en 8 à 10 s » faux (7,25 s).
`00:08` en s24 exact.

NON VÉRIFIABLE
Jugement « à l'œil » (étape 8), GitHub Desktop, Mac.

Rapport : `qualite/rapports/2026-12-11-verification-ballon-naturel.md`.
