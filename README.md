# Jeu Gestion Foot

Le second cerveau et l'organisation d'agents du projet de jeu de gestion de foot.

| Dossier | Contenu |
|---|---|
| `CLAUDE.md` | Le rôle du CEO et les règles que toute session Claude lit en premier |
| `ORGANIGRAMME.md` | Tous les agents, leur équipe et leurs skills |
| `memoire/` | Le second cerveau, fichier par fichier : contexte, priorités, questions tranchées et ouvertes, journal daté, comptes rendus |
| `outils/` | Les petits programmes du studio. `regrouper-par-equipe.py` fabrique `memoire/equipes/` à partir de `memoire/seances/` |
| `conception/version-independant/` | Le doc de conception, un fichier par chapitre |
| `conception/jeu-ideal/` | Le doc du jeu idéal, pour inspiration |
| `.claude/agents/` | Les 12 agents chefs et les 72 sous-agents, en dix équipes |
| `.claude/skills/` | Les 55 skills sur mesure |

Les dossiers de livrables (`specs/`, `technique/`, `jeu/`, `qualite/`, `production/`, `recherche/`, `art/`, `marketing/`, `finances/`, `business/`, `support/`, `operations/`, `personnalites/`) se créent à la première mission qui en a besoin.

## S'en servir

Ouvrir une session Claude Code dans ce dossier, puis :

- `/board Construire d'abord la boucle de saison ou le moteur de match ?` pour décider ;
- `/mission Écrire le plan technique du jeu` pour faire produire quelque chose par une équipe.
