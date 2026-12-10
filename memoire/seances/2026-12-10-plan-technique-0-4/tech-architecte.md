# L'Architecte (`tech-architecte`)

Mission « plan technique 0.4 », 2026-12-10. Ce fichier contient le rapport final, mot pour mot.

```
FAIT : plan 0.4 par retouches ciblées, et une note de décision. Points du CTO, demandes 1 à 17 et lot à deux scénarios traités ; étape 1 en douze tâches.

CHANGEMENTS PAR SECTION
- En-tête : faits constatés, point décimal.
- Technologies, Modules : xunit, version figée, Noyau (arbre de valeurs, JSON), seuils vers Données.
- Contrat : terrain, pas par seconde, `depart`, IMoteurDeMatch, gestes confirmés, situations.
- Journal : equipe commun, ordre des lignes, trame, en-tête, sens dans debut_de_periode, empreinte hors en-tête, aucun réel libre, plafond 150 Mo, ménage.
- Hasard, Lancer : graine 2^53 − 1, codes de sortie, rejouer, page, coût du lot.
- Nouvelles sections : « Ce que le socle a établi » (22 choix), « Réponses aux demandes ».

DEMANDES
1 acceptée, déjà faite (Lignes.cs) ; 2 acceptée, ordre fixé ; 3 acceptée (champs ajoutés de trame) ; 4 acceptée (`depart`, donnees/situations/) ; 5 acceptée (LectureStricte.cs) ; 6 acceptée (Hasard.cs) ; 7 reportée à l'étape 3 ; 8 acceptée (Visionneuse) ; 9 acceptée en 1.4c ; 10, 11 acceptées (Données, agents.json) ; 12, 13, 14 acceptées (en-tête), réserve de la formule R34 recopiée ; 15, 16 acceptées ; 17 sans objet.

ÉTAPE 1
1.0a contrat et données (tech-dev-simulation) ; 1.0b nettoyer, situation, seuils vers Données (tech-outils) ; 1.1 état et boucle, 1.2a physique (tech-moteur-physique) ; 1.2b visionneuse (tech-affichage-match) ; 1.3 placement (tech-moteur-ia) ; 1.4a ballon joué, 1.4b tir et gardien (physique) ; 1.4c décision du porteur, premier match (ia) ; 1.5a vitesse (tech-performance) ; 1.5b lot à deux scénarios (tech-outils) ; 1.6 cycles. Invariants : empreintes factice, mathématiques, tableau du lot factice.

À VALIDER PAR RAPHAËL
Compteur de cycles ; repli « même porte » ; ménage de sorties/ (commande plutôt qu'effacement automatique).

FICHIERS : technique/plan-technique.md ; technique/decisions/2026-12-10-journal-et-etape-1.md
COMMENT VÉRIFIER : lire « Réponses aux demandes » et « L'étape 1 du moteur ».
CE QUI RESTE : point 9 (pas de 0,1 s) à confirmer par le CTO ; aucune commande lancée sur le Mac.
Constaté : graine 42 = 2bc9.97be.63b1, 51 605 922 octets ; sorties/ vidé ; aucun code modifié.
Hors spécialité : specs/modele-de-donnees.md périmé.
```
