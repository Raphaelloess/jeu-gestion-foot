# design-technique : tâche 2.0a (rapport rendu, mot pour mot)

PROGRAMME NON LANCÉ, À LANCER PAR LE CEO : `python3 specs/moteur-de-match/calculs/defense.py` (depuis la racine). Je n'ai aucun outil d'exécution ; aucun « exemple affiché » n'a été lancé non plus.

FAIT : T1 à T13 répondus sous leurs règles (R75, R76, R79, R80 à R86, R87) ; mise en place de `s31-force`, `s33-force`, `s34-force`, `s34-force-surface` ; `defense.py` écrit ; R68 précisée pour la tâche 2.1b. Note de relecture en tête de la spécification.

FICHIERS :
- /home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md
- /home/user/jeu-gestion-foot/specs/moteur-de-match/calculs/defense.py

COMMENT VÉRIFIER : lancer le programme. Dernière ligne attendue : « RÉSULTAT : aucun écart », précédée du bloc « VALEURS À REPORTER » (S32, S34, S35, S25, S27, pas de pose). Me renvoyer toute ligne ÉCART. Lire ensuite la section « Étape 2 : situations forcées et situations revues ».

À SAVOIR :
- S32 était calculée avec un pas de retard sur le porteur ; le moteur déplace le joueur avant la décision (constaté sur S08). Recalculée, anciens nombres dépassés.
- S29 est fragile : chance estimée 0,693 contre un seuil de 0,70 (calcul à la main). Proposition : B4 `tacle` 40.
- S35 repose sur une égalité exacte à 1,5 m.
- Le CTO dit A de 1 à 5, R80 de −1 à +1 : le geste porte un cran, cran = 3 + 2 × A.
- Demandes nouvelles à la Technique (2.1) : tirages imposés d'un duel, fin du statut `deplace` au premier duel, option du défenseur désigné dans la photo.
- Hors tâche : R57 fait osciller un joueur autour du point de chute d'un lob.

À VALIDER PAR RAPHAËL : points 36 à 39 (rythme de la désignation ; marquage et couverture ; délai par joueur et élimination ; duel de la tête après rebond, hors-jeu).

CE QUI RESTE : reporter les valeurs après lancement ; `specs/modele-de-donnees.md` non mis à jour (écriture limitée à `specs/moteur-de-match/`) ; S14 à remesurer. Rien ne vient de la mémoire utilisateur.

---
Note du CEO : `defense.py` lancé le 2026-12-11, code de sortie 0, 291 lignes, dernière ligne « RÉSULTAT : aucun écart ». Sortie gardée dans `specs/moteur-de-match/calculs/defense-sortie.txt` ; le bloc « VALEURS À REPORTER » recopié tel quel dans la spécification.
