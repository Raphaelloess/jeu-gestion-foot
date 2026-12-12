# Priorités

Ce sur quoi on travaille, dans l'ordre. Le CEO tient ce fichier à jour après chaque board et chaque mission.

## Maintenant

1. Les préalables du prototype du moteur de match (décision du 2026-12-10). Faits le 2026-12-10 : plan technique (version 0.2, à reprendre une fois après le choix des technologies) et repères du football réel (repris une fois). Faits aussi le 2026-12-10, après la validation de l'option A : le guide d'installation (version 3, essayé sur aucun Mac), la spécification des étapes 1 et 2 et la liste de 23 tests décidables. Tous les préalables existent ; aucun n'est « accepté » sans réserve par la Qualité (sources illisibles depuis la session, dernières retouches non recontrôlées).
2. Le socle : validé par Raphaël le 2026-12-10. Plan technique 0.4 fait. **Étape 1 du moteur en cours** : 1.0a à 1.4b et la nouvelle course validées par Raphaël sur son Mac ; fin de situation reprise. **1.4c coupée en deux.** 1.4c1 (le porteur décide) validée par Raphaël sur son Mac. **1.4c2, premier match complet, faite** (805 tests), validée par Raphaël sur son Mac. Mission « ballon naturel » faite, en attente de l'essai de Raphaël (`qualite/fiches-de-test/2026-12-11-ballon-naturel.md`). 1.5b faite (848 tests), fiche en attente de Raphaël. **1.6, cycle 1 : 14 tests de sens verts sur 14 à 1 000 matchs** (`qualite/cycles-de-correction.md`). Tâches de l'étape 1 toutes faites ; restent les essais de Raphaël (ballon naturel, 1.5b) et trois reprises de `tech-outils` (`--seulement`, estimation de départ, « à confirmer à 1 000 »). Ensuite : étape 2 (défense et duels). 1.5a faite (`technique/performance.md`) et `specs/equilibrage/seuils.md` écrit. **Prochaine : 1.5b** (`tech-outils`), après réponse du CTO aux cinq questions de `memoire/seances/2026-12-11-etape-1-tache-1-5a/design-equilibrage.md`. À reprendre par `design-technique` : S14, règle du « libre » à cible imposée. Avant 1.4c : R57, R87 et choix acceptés écrits par `design-technique` ; ligne 1.4c complétée par `tech-architecte` ; marge de la limite de hors-jeu ; « sans freinage » repris au plan. À prévoir : `specs/equilibrage/seuils.md` avant 1.5b ; milieu excentré un peu plus écarté (avis de Raphaël, `design-tactique`) ; vitesse de remise en jeu selon le score et le moment du match, engagement après un but trop lent, tirs un peu plus puissants (avis de Raphaël, `design-match`, quand la Décision choisira l'allure des remises).
3. Fixer l'objectif à 12 mois (un prochain `/board`).

## Ensuite

4. Coder les étapes 1 et 2 du moteur de match d'après la spécification (mission Technique), puis les cycles de correction jugés sur la liste des tests.
5. Fait le 2026-12-11 : repères sur les duels, fautes et tacles (`recherche/statistiques/03-duels-fautes-tacles.md`). Suite : 2.0b (`design-equilibrage`, trois seuils).

## Plus tard

- Étude de prix et choix des plateformes (missions Business).
- Premiers repères du football réel pour le système choisi (mission Recherche football).
- Feuille de route et registre des risques (mission Production), une fois le premier board rendu.
- Charte graphique (mission Art et Audio), quand les premiers écrans sont spécifiés.
- Première veille sur ce que les passionnés reprochent aux jeux actuels (mission Marketing).

## En attente de Raphaël

- **2026-12-12 : fiche de test 2.2b** (`qualite/fiches-de-test/2026-12-12-etape-2-tache-2-2b.md`), 2.2b acceptée par Qualité et CTO (977 tests, graine 42 `7964.a4e2.508c`).
- **2.1e acceptée par le CTO**, sur la branche `etape-2-1e` (987 tests, graine 42 `2de9.f32a.3305`) : à fusionner dans main **après** la fiche 2.2b de Raphaël, puis Qualité et fiche 2.1e.
- **Ordre (CTO, 2026-12-12, fin de journée)** : fusion de 2.1e ; en parallèle spec du blocage de la graine 18 (`design-technique`), `tech-performance` (lot 38 min 45 s → 15 min), indicateur buts et tirs au lot (`qualite-simulation`) ; puis code du blocage (`tech-moteur-ia`), compteurs et règle « au plus k joueurs au ballon » ; « un joueur envoyé au ballon ne couvre pas » ; 2.3a à 2.6. Aucun cycle de 2.6 tant que des matchs bloqués restent. Consignes : `memoire/seances/2026-12-12-etape-2-tache-2-1e/chef-cto-relecture-retouche.md`.

- Fait le 2026-12-10 : guide d'installation suivi jusqu'à la récupération du projet, fiche de test du socle entièrement cochée.
- Les cinq choix de jeu de la spécification.
- Les points à valider sur le plan technique et sur les repères (`memoire/questions-ouvertes.md`).
