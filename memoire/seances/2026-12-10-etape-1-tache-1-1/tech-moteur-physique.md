FAIT : tâche 1.1. État, liste d'actions, refus compté (`anomalie_technique`), boucle décision/impositions/physique sur trois flux, moteur `agents` v1 branché, situation `immobile`.
Tests : `./simu verifier` → 439 sur 439. Graine 42 `2bc9.97be.63b1`. Le lot donne 6 verts sur 6 et un tableau identique. `sorties/` vidé.

FICHIERS : nouveaux, `jeu/src/Match.Agents.Etat/` (7), `jeu/src/Match.Agents.Physique/` (2), `jeu/src/Match.Agents/` (4), `jeu/donnees/situations/immobile.json`, `jeu/tests/Match.Agents/TestsDuMoteurAgents.cs`. Modifiés : `Commande/Moteurs.cs`, `Commandes/CommandeSituation.cs`, `Commande.csproj`, `Simu.slnx`, `Tests.csproj`, `jeu/LISEZMOI.md`, et cinq fichiers de tests qui attendaient « agents pas construit ».

COMMENT VÉRIFIER : `./simu situation immobile --graine 1` affiche « Moteur : agents, version 1 », la description, « Graine : 1 », « Situation jouée : 50 pas simulés, 0 événements. », `Empreinte : c437.e914.5f26`, puis les chemins du journal et de la page. Même empreinte au second lancement. Page ouverte avec Playwright : bandeau gris « Moteur agents, version 1 », 22 pastilles, encore identiques au pas 50 après lecture, aucune erreur de console.

ÉCARTS AU PLAN :
- Module Physique créé (squelette) ; Commande touchée bien au-delà d'une ligne.
- R88 passée au moteur par la commande (Match.Agents ne peut pas appeler Données).
- La commande ajoute `situation` au départ.
- `reglages_moteur_non_lus` liste les 183 valeurs, puisqu'aucune n'est lue.
- Le premier pas joué est le pas 1, qui décide sur l'état du pas 0.

À VALIDER PAR RAPHAËL : aucun point de jeu. Formes techniques à soumettre au CTO : le joueur figé a `motif` à null ; l'anomalie a pour issue `refusee` et deux champs, `action` et `raison` ; dans `immobile`, le ballon est libre au centre.

CE QUI RESTE :
- Hors spécialité : la page titre « Match rejoué » pour une situation.
- Pas essayé : Mac, Safari, Windows.
- Aucun test pour le forcé, le « forcé puis figé » et la cible imposée.
- S01 refusée (pas de ballon) jusqu'à 1.2a.
