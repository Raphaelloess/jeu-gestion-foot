# Résumé de démarrage (une page)

À lire **en premier** par le CEO, à la place des quatre premiers fichiers de l'ordre de lecture de `CLAUDE.md`. Idée de la vidéo de Gauthier (contexte organisé pour ne pas surcharger l'agent), adoptée par Raphaël le 2026-12-26. Ce résumé ne porte **aucun état courant** (il périmerait) : l'état vit dans `memoire/priorites.md` (sections « Maintenant » seulement) et la dernière entrée de `memoire/journal/`.

## Le projet
Jeu de gestion de foot sur ordinateur, solo, payant, monde fictif (aucun vrai nom). Version « indépendant » du doc (`conception/version-independant/`, sommaire dans son `README.md`). Moteur de match à 22 agents en 2D : il produit le résultat, jamais l'inverse. Aucune vérité affichée (pas de note globale, valeur marchande ni jauge de moral). C# sur .NET 10. Raphaël est seul, ne code pas, teste et décide ; forfait Claude 100 $ : économiser les tokens.

## Règles fixes de Raphaël
- Reproduire le vrai football avec une source ; un chiffre est un signal, jamais une cible.
- Raphaël décide, le CEO recommande ; décisions lourdes au board, production par mission, vérification par la Qualité avant de présenter.
- Fusion dans main seulement sur demande explicite de Raphaël dans le fil.
- Les équipes proposent des ajouts au doc sans le modifier sans lui (`questions-ouvertes.md`, « Propositions d'ajout au doc »).
- La durée de développement n'est pas un critère. L'organisation (12 chefs, 72 sous-agents) ne change pas : seules les règles de méthode évoluent.
- Rien de secret dans le dépôt ; tout est écrit en français.

## Méthode en six lignes (détail : `methode-eprouvee.md`)
1. Le format le plus léger qui suffit : réponse directe < 1-2 sous-agents < comité < board complet.
2. Dans le cloud, le CEO lance les sous-agents (les chefs n'ont pas l'outil Agent).
3. Chaque tâche de code : un interrupteur par règle, empreintes graine 42 et 18, Qualité + CTO sur le même diff.
4. Une leçon qui revient devient un test ou un script avant d'être une phrase (règle des 80 % de code).
5. Chaque agent noté OUI/NON dans `autonomie-agents.md`.
6. Travail en cours poussé régulièrement (`protocole-mise-a-jour.md`).

## Quand lire le détail
| Sujet | Lire en plus |
|---|---|
| Lancer un board ou une mission | `methode-eprouvee.md` en entier |
| Question de fond sur le jeu | `contexte-jeu.md` |
| Savoir si quelque chose est tranché ou ouvert | `questions-tranchees.md`, `questions-ouvertes.md` (chercher le mot, ne pas tout lire) |
| Système précis | le seul chapitre de `conception/version-independant/` |
