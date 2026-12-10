# qualite-verificateur

VERDICT : À REPRENDRE, de peu. Deux écarts déclenchent la règle de la consigne ; chacun se règle par une phrase.

FAIT : les trois livrables contrôlés dans leur état repris, contrôles 0 à 8 de la consigne B. Rien corrigé, aucun lien ouvert ; mémoire utilisateur non consultée.
- Reprise faite sur les trois fichiers, contrôlée dans l'historique du dépôt : aucune valeur de départ changée (179 vers 183), note non touchée par l'auteur, corps non touché par `design-technique`, qui a relu en partie (13 situations sur 42, liste des tests non relue).
- Justes, refaits à la machine : les trois exemples étape par étape, S02 (48 m), S13, S18, S19, les deux calculs de M3.
- Sept fourchettes identiques à la fiche statistiques, toutes « Établi ». Compte conforme : 23 fiches, 17 indicateurs. Concordance : 23 « oui » entre les trois fichiers. Aucun vrai nom. Aucune règle ne lit un score ni un seuil.
- Déclencheur 1 : le moyen de vérification de R6 (notes cachées, relecture du code), classé faible par la relecture technique, n'est ni traité ni renvoyé.
- Déclencheur 2 : R74 met « hors des tests » tout ce qui dépend du gardien provisoire ; six tests comptent ses passes, et le point 22 s'appuie dessus. `gardien`, deux formes : confirmé, sans contradiction entre fichiers.
- Mineurs : R71 et R73 sans `[AV]` pour le point 22 ; quatre restes nommés par `design-technique` (P2, P10, P13 f, P15) ; fin d'une situation non dite ; `EXE-F3` dit « sens sourcé » pour la moitié de F3 qu'il ne mesure pas.
- Freinage de R8 : règle nouvelle, déclarée, non jugée. En dépendent S01, S10, S32, le critère 7, les quatre `EXE`, `SOU-C4a`.

FICHIERS :
- /home/user/jeu-gestion-foot/qualite/rapports/2026-12-10-verification-tests-et-spec-etapes-1-2.md
- /home/user/jeu-gestion-foot/memoire/seances/2026-12-10-verification-qualite-2/qualite-verificateur-tests-et-spec-etapes-1-2.md

COMMENT VÉRIFIER : dans la spécification, chercher « R6. » puis « Caché, toujours » ; « R74. », puis dans la liste des tests « Les relances du gardien provisoire comptent ». Comparer le tableau récapitulatif à la section 5 de la fiche statistiques. Scripts de calcul en annexe du rapport.

À VALIDER PAR RAPHAËL :
- Le garde-fou « moins de cinq tests ». 23 écrits ; 18 tant que la Technique n'a pas repris les demandes 12 et 13 ; en repères chiffrés, sept, dont trois que leur fiche dit peu parlants (`ETA5`, `FRA1`, `FRA2`) : reste quatre tests sur trois indicateurs, deux sans Q6. La tête de la liste le dit.
- Le freinage (point 21) ; les points 20, 22, 23.
- Proposition : lui porter deux choix absents des listes « à valider » (conduite, centre, dégagement dès l'étape 1 ; définition de « passe réussie »).

CE QUI RESTE :
- Sept phrases : six pour `design-tactique`, une pour `design-equilibrage`. La reprise était annoncée unique.
- Technique : le plan 0.3 ne porte aucune des demandes 1 à 17, ni le lot à deux scénarios (seize tests).
- Sources toujours NON VÉRIFIABLES : les seuils restent des propositions.
- Non couvert : 36 situations non recalculées, chapitres 3 et 6, les 183 valeurs.
