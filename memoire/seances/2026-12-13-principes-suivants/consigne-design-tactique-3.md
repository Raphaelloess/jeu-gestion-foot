# Consigne de design-tactique, tour 3 : compensation sans duel et jeu de tête (2026-12-13)

Raphaël a validé la liste des 27 principes et l'ordre (`specs/moteur-de-match/principes-etape-2.md`) et veut que la spécification continue, sans code, pendant qu'il passe sa fiche 2.2g + 2.2h. Règles fixes : reproduire le vrai football avec une source, jamais viser un chiffre ; valeur sans source = point « à valider par Raphaël » (à la suite du point 70). Un autre agent (`design-technique`) relit en même temps R102 à R105 dans le même fichier : ne touche pas à ces blocs.

1. **Ligne 22, compenser un partenaire battu sans duel** (battu par une passe, un appel ou pris de vitesse). Source : `recherche/tactique/05-jeu-de-tete-tacle-compensation.md`, question 3, et `04-proteger-l-axe.md` (G1, G3). Articule avec R79, R101, R103 (le battu en duel) : une seule logique de compensation si possible.
2. **Lignes 23 à 25, jeu de tête** : relis R85 et R86 contre la fiche 05, question 1 (le plus proche presse le centreur ; la surface marque, couvre, défend le but ; premier contact ; dégagement haut, large, loin ; second ballon). Retouche R85 et R86 ou ajoute des règles : qui va au duel, dégager ou remettre de la tête, où va le dégagement, placement pour le second ballon.
Pour chaque partie : règles (numéros à la suite de R105), interactions, une ou deux situations isolées (nombres faits à la main), et l'état des lignes 22 à 25 mis à jour dans `principes-etape-2.md`.

Format du rapport (imposé) : 12 lignes au plus, numérotées : RÈGLES (source, fiabilité), INTERACTIONS, SITUATIONS, VALEURS À VALIDER PAR RAPHAËL, À FAIRE PAR LA TECHNIQUE, FICHIERS. Ajoute ton rapport mot pour mot en section « Tour 3 » de `memoire/seances/2026-12-13-principes-suivants/design-tactique.md`.
