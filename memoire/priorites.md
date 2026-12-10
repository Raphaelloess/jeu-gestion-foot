# Priorités

Ce sur quoi on travaille, dans l'ordre. Le CEO tient ce fichier à jour après chaque board et chaque mission.

## Maintenant

1. Les préalables du prototype du moteur de match (décision du 2026-12-10). Faits le 2026-12-10 : plan technique (version 0.2, à reprendre une fois après le choix des technologies) et repères du football réel (repris une fois). Faits aussi le 2026-12-10, après la validation de l'option A : le guide d'installation (version 3, essayé sur aucun Mac), la spécification des étapes 1 et 2 et la liste de 23 tests décidables. Tous les préalables existent ; aucun n'est « accepté » sans réserve par la Qualité (sources illisibles depuis la session, dernières retouches non recontrôlées).
2. Le socle : validé par Raphaël le 2026-12-10. Plan technique 0.4 fait. **Étape 1 du moteur en cours** (`technique/plan-technique.md`, « Ordre de construction ») : 1.0a à 1.1 faites et validées par Raphaël sur son Mac ; 1.2a et 1.2b faites (489 tests, acceptées par la Qualité), **en attente de l'essai de Raphaël** (`qualite/fiches-de-test/2026-12-10-etape-1-taches-1-2.md`) **et de sa décision sur la règle de freinage**. Avant 1.3 : mission Conception (`design-technique` : point 21 en pas discrets si Raphaël le veut, les cinq curseurs « équipe en possession », P10, P14, motif d'une cible imposée), puis reprise physique et page (nombre réel de joueurs). Consigne de 1.3 dans `memoire/seances/2026-12-10-etape-1-taches-1-2/chef-cto.md`. À prévoir : `specs/equilibrage/seuils.md` avant 1.5b.
3. Fixer l'objectif à 12 mois (un prochain `/board`).

## Ensuite

4. Coder les étapes 1 et 2 du moteur de match d'après la spécification (mission Technique), puis les cycles de correction jugés sur la liste des tests.
5. Établir des repères sur les duels (mission Recherche football), pour que l'étape 2 ait des tests solides.

## Plus tard

- Étude de prix et choix des plateformes (missions Business).
- Premiers repères du football réel pour le système choisi (mission Recherche football).
- Feuille de route et registre des risques (mission Production), une fois le premier board rendu.
- Charte graphique (mission Art et Audio), quand les premiers écrans sont spécifiés.
- Première veille sur ce que les passionnés reprochent aux jeux actuels (mission Marketing).

## En attente de Raphaël

- Fait le 2026-12-10 : guide d'installation suivi jusqu'à la récupération du projet, fiche de test du socle entièrement cochée.
- Les cinq choix de jeu de la spécification.
- Les points à valider sur le plan technique et sur les repères (`memoire/questions-ouvertes.md`).
