# Consigne de design-technique : relecture de « protéger l'axe et le but » (2026-12-13)

Contexte : le board du 2026-12-13 (méthode A, validée par Raphaël) a mis « protéger l'axe » en premier principe de la défense. design-tactique a écrit R97 à R101 et les situations S49 à S52 dans `specs/moteur-de-match/01-etapes-1-2.md` (section J, bloc « Protéger l'axe et le but » ; tableau des valeurs ; tableau des situations ; points 47 à 53). Son rapport : `memoire/seances/2026-12-13-defense-de-l-axe/design-tactique.md`. Recherche : `recherche/tactique/04-proteger-l-axe.md`.

Rappel des règles fixes : reproduire le vrai football, jamais viser un chiffre ; aucun seuil de buts ; le moteur produit le résultat.

Ce que tu fais (skill `revue-technique-de-spec`) :
1. Vérifie que R97 à R101 sont codables sans ambiguïté avec le moteur actuel (`jeu/src/`, notamment `Placement.cs`, `LaLigneLeMarquageLaCouverture.cs`, `DecisionDesJoueurs.cs`, `LePorteurDecide.cs` pour TirPerteCone) : qui est désigné, ordre de priorité avec R76, R78, R79, ce qui se passe au changement de possession, conflits entre règles.
2. Écris un programme de calcul `specs/moteur-de-match/calculs/proteger_axe.py` (Python standard, sans dépendance) qui recalcule les positions attendues de S49, S50, S51 à partir des règles écrites, et affiche pour chaque situation la position attendue et si elle est dans le triangle tireur-poteaux. Tu ne peux pas le lancer : le CEO le lance et te renvoie la sortie si besoin.
3. Corrige directement dans la spec les petites ambiguïtés ; signale les problèmes de fond sans les trancher.

Format du rapport (imposé, prime sur le tien) : 15 lignes au plus, numérotées. VERDICT (codable / codable après retouches / à revoir), RETOUCHES FAITES, PROBLÈMES DE FOND, NOMBRES À CONFIRMER PAR LE CALCUL, FICHIERS. Recopie ton rapport mot pour mot dans `memoire/seances/2026-12-13-defense-de-l-axe/design-technique.md`.
