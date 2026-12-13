# Questions tranchées

Le registre de tout ce qui est décidé. Une ligne par décision, la plus récente en haut. Une décision tranchée ne se rediscute pas sans fait nouveau.

| Date | Décision | Par qui | Détail |
|---|---|---|---|
| 2026-12-10 | Garde-fou « moins de cinq tests décidables : retour au board » : les tests de sens comptent, pas seulement les tests chiffrés. Avec 23 tests écrits, le garde-fou est franchi ; le socle peut être codé. | Raphaël | `memoire/missions/2026-12-10-tests-et-spec-etapes-1-2.md` |
| 2026-12-10 | Technologies du prototype : option A. La simulation en C# sur .NET 10, la visionneuse du match en page HTML. Godot pour les vrais écrans reste à confirmer plus tard, après un essai de raccordement. | Raphaël | `technique/decisions/2026-12-10-choix-des-technologies.md` |
| 2026-12-10 | Les fils de discussion sont par équipe, plus par agent chef : chaque équipe a son fil, où l'on voit ce qu'ont dit son chef et ses sous-agents. Remplace la ligne ci-dessous pour les fils ; le fichier par agent reste. | Raphaël | `memoire/equipes/` |
| 2026-12-10 | On construit d'abord le prototype du moteur de match, en série : préalables (plan technique, repères, liste des tests, guide), socle, puis étapes 1 et 2. La boucle de saison vient après le verdict. Critère qui remplace la « date limite » du doc : 3 cycles de correction consécutifs sans test vert supplémentaire déclenchent le plan de repli, à chaque étape du moteur. Gardien provisoire inclus. Buts exclus des cibles des étapes 1 et 2. | Raphaël, sur avis unanime du board | `memoire/decisions/2026-12-10-que-construire-en-premier.md` |
| 2026-12-10 | Chaque intervention d'un agent est inscrite à part : un fichier par agent, et un fil de discussion par agent en plus du fil principal. | Raphaël | `memoire/seances/` |
| 2026-12-10 | L'organisation d'agents reprend les départements d'un grand studio du genre : 12 chefs, 10 équipes, un board avec comités restreints et dossier préparatoire. | Raphaël | `ORGANIGRAMME.md` |
| 2026-12-10 | Le CEO est la conversation principale avec Raphaël. Il pose les sujets au board, confie les missions aux chefs et vérifie ce qui revient. | Raphaël | `CLAUDE.md` |
| 2026-12-10 | La durée de travail et de développement n'est pas un critère. On ne coupe ni ne réduit le périmètre pour gagner du temps. | Raphaël | — |
| 2026-12-10 | Le jeu sera un jeu PC payant. Pas de free-to-play, pas d'achats pour gagner. | Raphaël | `memoire/contexte-jeu.md` |
| 2026-12-10 | Cible : les passionnés de gestion et de tactique sur PC. | Raphaël | `memoire/contexte-jeu.md` |
| 2026-12-10 | Le jeu à construire est la Version indépendant du doc de conception, pas le jeu idéal. | Raphaël | `conception/version-independant/` |
| 2026-12-10 | Prototype du moteur : les consignes d'équipe (hauteur du bloc, compacité, jeu court ou long, tirs de loin) agissent dès le prototype. | Raphaël | `specs/moteur-de-match/01-etapes-1-2.md` |
| 2026-12-10 | Prototype du moteur : un match dure 56 minutes fixes de ballon en jeu, plutôt que 90 minutes d'horloge. | Raphaël | `specs/moteur-de-match/01-etapes-1-2.md` |
| 2026-12-10 | Prototype du moteur : le jeu s'arrête déjà (faute sur tacle, touche, six mètres, coup franc), sans corner, penalty ni carton. | Raphaël | `specs/moteur-de-match/01-etapes-1-2.md` |
| 2026-12-10 | Prototype du moteur : les tests chiffrés n'entrent dans la règle des trois cycles qu'à l'étape 2. | Raphaël | `specs/moteur-de-match/01-etapes-1-2.md` |
| 2026-12-10 | Prototype du moteur : le test à l'œil est gardé à côté du tableau, hors compte. | Raphaël | `specs/moteur-de-match/01-etapes-1-2.md` |
| 2026-12-10 | Économiser les tokens : modèle fixé par agent (opus pour les chefs et le code critique, sonnet ou haiku ailleurs), agents allégés au démarrage, recherches web enregistrées et relues. | Raphaël | `ORGANIGRAMME.md`, `recherche/index-recherches-web.md` |
| 2026-12-10 | Fable pour les tâches les plus importantes, là où il a un impact : 11 agents (code du moteur et de la simulation, équilibrage, tactique, pont spécification-code, et les chefs CTO, Game Director, Bon Sens). | Raphaël | `ORGANIGRAMME.md`, « Modèle par agent » |
| 2026-12-10 | Le socle du prototype est validé : Raphaël l'a lancé seul sur son Mac, toutes les cases de la fiche de test sont cochées. | Raphaël | `qualite/fiches-de-test/2026-12-10-socle.md` |
| 2026-12-10 | Les nombres s'affichent avec un point décimal (993.66) : « prends le plus pratique ». | Raphaël | `technique/plan-technique.md` |
| 2026-12-10 | Les agents progressent : après chaque mission ou board, une leçon datée dans la fiche de chaque agent qui a eu une reprise ou un écart. | Raphaël | skill `mission`, étape 6 |
| 2026-12-10 | Course du joueur : accélération plus vive au démarrage, freinage plus sec à l'arrêt, arrêt net sur la cible (après essai de S01 sur son Mac). Le ballon repose sur des principes physiques (gravité, frottement, rebond). | Raphaël | `memoire/missions/2026-12-10-course-et-regles-du-placement.md` |
| 2026-12-10 | Le fil principal (CEO) passe sur Opus (claude-opus-5-5) jusqu'au 22 décembre, pour tester ; les agents gardent le modèle de leur fiche. | Raphaël | — |

Les comptes rendus complets des boards sont dans `memoire/decisions/`.
- 2026-12-11 : relance longue du gardien : le gardien vise le latéral ou le milieu axial qui s'est démarqué pendant l'arrêt de jeu (environ une fois sur deux chacun), jamais un défenseur central. Décidé par Raphaël (« Oui, c'est naturel »). L'exemple S14 de la spécification est à corriger en conséquence (`design-technique`).
- 2026-12-11 : ballon long (R57) : le joueur freine pour attendre au point de chute seulement s'il estime arriver avant le ballon ; sinon il l'attaque en courant (carte, option recommandée par le CTO). Codé en 2.1d. Séance : `memoire/seances/2026-12-11-etape-2-tache-2-1c/chef-cto.md`.
- 2026-12-11 (14 h 26, Paris) : quota Fable épuisé jusqu'au 2026-12-13 à 11 h (Paris). Raphaël choisit de faire tourner les agents prévus sur Fable sur Opus d'ici là (au lancement, sans changer les fiches), puis de revenir à Fable.
- 2026-12-12 : course vers une passe au sol. Raphaël choisit « même règle que le ballon long » : le joueur attend (freinage) s'il arrive en avance, avec une marge, et attaque sans freinage s'il arrive juste à temps. Tâche 2.1e ; consigne du CTO dans `memoire/seances/2026-12-12-etape-2-tache-2-2b/chef-cto.md`.
- 2026-12-12 : sur une passe au sol, un seul défenseur part couper, le plus rapide (`chasse.k_interception` = 1), choix de Raphaël. Le filtre « seulement avant le receveur visé » est une correction de logique (CTO), présentée pour information.
- 2026-12-12 : règle de Raphaël, le suivi des étapes est mis à jour à chaque tâche finie, sans le lui envoyer.
- 2026-12-12 : principe de Raphaël, reproduire le vrai football et jamais régler un comportement pour viser un nombre de buts ; chaque correction cite le comportement réel et sa source (inscrit dans CLAUDE.md).
| 2026-12-13 | Les fils d'équipe sont tenus à jour automatiquement après chaque tâche finie : regrouper-par-equipe.py, puis résumé par équipe au coordinateur. | Raphaël | `memoire/protocole-mise-a-jour.md` |
| 2026-12-13 | Contrôles ratés : plan du comité validé, « taux réels par situation ». On part du geste réel ; les ampleurs viennent de données ouvertes gratuites, comparées situation par situation (un taux réel conditionnel compte comme un comportement sourcé) ; rien de payant ; toute valeur non mesurée est marquée « sans source ». | Raphaël | `memoire/decisions/2026-12-13-controles-sans-source.md` |
| 2026-12-13 | Précision : la licence de StatsBomb Open Data interdit l'usage commercial (art. 1.2.2) ; les comptes se font sur Wyscout (Pappalardo, 2019). | CEO (constat) | `recherche/statistiques/04-passes-controles-choix.md` |
| 2026-12-13 | Passes coupées en route : corriger d'abord le temps de réaction des joueurs (0,3 s → 0,7 s), mesurer, puis le passeur qui juge une ligne au temps d'arrivée des défenseurs. | Raphaël (carte) | `memoire/seances/2026-12-13-passes-coupees-en-route/diagnostic-ceo.md` |
| 2026-12-13 | Fiche 2.2c et 2.2d validée sur son Mac (8 sur 8). | Raphaël | `qualite/fiches-de-test/2026-12-13-etape-2-taches-2-2c-2-2d.md` |
