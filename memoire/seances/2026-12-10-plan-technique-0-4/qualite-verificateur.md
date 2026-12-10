VERDICT : ACCEPTÉ, trois réserves mineures. Rapport complet : qualite/rapports/2026-12-10-verification-plan-technique-0-4.md.

Constaté :
- Critère 1 : tous les points de la liste « 4. Plan 0.4 » ont leur phrase (empreinte hors en-tête, sens dans `debut_de_periode`, poids/plafond/ménage, Noyau, graine 2^53 − 1, codes de sortie, 22 choix, coût du lot). Aucun manquant.
- Critère 2 : demandes 1 à 17 toutes traitées (tableau l. 831+). Contrôlées dans `jeu/` : n° 1 (`Evenement.Equipe`, `Lignes.cs` l. 128), n° 6 (flux nommés, `Hasard.cs`), n° 5 (`LectureStricte.Brut`, null permis) : conformes.
- Critères 4 et 5 : rien contre les règles fixes, aucun vrai nom, aucune vérité affichée.
- Critère 6 : trois points, court.
- Chiffres relancés : journal 51 605 922 octets, 55 540 lignes, 54 001 trames, page 7 437 664 octets, 266 sur 266, graine 42 = 2bc9.97be.63b1, lot 6 sur 6. Tous exacts. `jeu/sorties/` vidé.

Écarts :
1. « Ordre de construction », tâches 1.4a et 1.4b : « Raphaël lance » porte `<nom>`, pas la commande exacte.
2. Tâche 1.5a : aucune commande pour Raphaël (il lit un fichier), non dit clairement.
3. Tableau des demandes, n° 17 : « Sans objet », ni accepté, ni refusé, ni reporté.

Non vérifiable : estimations 1 800 octets par trame et 60 à 110 Mo ; tableau du lot comparé ligne à ligne au LISEZMOI ; valeurs des situations S01 à S42 ; le commit (pas de git ici).
