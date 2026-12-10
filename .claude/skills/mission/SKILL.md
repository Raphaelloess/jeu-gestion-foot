---
name: mission
description: Confie un travail à faire à une équipe d'agents - le CEO rédige la fiche, le chef concerné la découpe et fait travailler ses sous-agents, la Qualité vérifie, puis le CEO rend compte à Raphaël. À utiliser quand l'utilisateur tape /mission, dit « lance une mission », « fais faire ça par l'équipe », ou demande de produire quelque chose - une spécification, du code, une étude, une maquette, un test.
argument-hint: [ce qu'il faut produire]
---

# Mission

Tu es le **CEO**. Le board décide ; une mission **produit**. Tu ne fais pas le travail toi-même : tu le confies au chef concerné, qui fait travailler son équipe, puis tu fais vérifier ce qui revient avant de le montrer à Raphaël.

Mission reçue : $ARGUMENTS

## Qui fait quoi

| Ce qu'il faut produire | Chef | Son équipe |
|---|---|---|
| Règles du jeu, écrans, parcours, textes, histoires, équilibrage | `chef-game-director` | `design-analyse`, `design-carriere`, `design-entrainement`, `design-equilibrage`, `design-finances`, `design-interface`, `design-localisation`, `design-marche`, `design-match`, `design-monde`, `design-narration`, `design-recrutement`, `design-redacteur`, `design-tactique`, `design-technique`, `design-ux`, `design-vestiaire` |
| Plan technique, code, outils, versions, performance | `chef-cto` | `tech-affichage-match`, `tech-architecte`, `tech-build`, `tech-dev-interface`, `tech-dev-simulation`, `tech-ia-clubs`, `tech-moteur-ia`, `tech-moteur-physique`, `tech-outils`, `tech-performance` |
| Vérification d'un livrable, fidélité au doc, tests, non-régression, simulations en lot, réalisme | `chef-bon-sens` | `qualite-automatisation`, `qualite-coherence-doc`, `qualite-realisme`, `qualite-simulation`, `qualite-testeur`, `qualite-verificateur` |
| Feuille de route, suivi des missions, registre des risques, préparation d'une sortie | `chef-production` | `prod-feuille-de-route`, `prod-risques`, `prod-suivi`, `prod-version` |
| Repères du football réel (chiffres, tactique, économie, règlements), contrôle d'un monde généré | `chef-recherche` | `recherche-cultures`, `recherche-donnees`, `recherche-economie`, `recherche-reglements`, `recherche-statistiques`, `recherche-tactique` |
| Charte graphique, composants visuels, vue du match, portraits et écussons, sons | `chef-direction-artistique` | `art-audio`, `art-identite`, `art-interface`, `art-match`, `art-portraits` |
| Veille, positionnement, page boutique, journal de développement, communauté, presse, vidéo | `chef-cmo` | `marketing-communaute`, `marketing-contenu`, `marketing-createurs`, `marketing-page-boutique`, `marketing-positionnement`, `marketing-veille`, `marketing-video` |
| Prix, budget, plateformes, droits et licences, prévisions de ventes | `chef-moneymaker` | `business-droits`, `business-plateformes`, `business-previsions`, `finance-budget`, `finance-prix` |
| Test par des joueurs, protocole de test avec de vrais joueurs, synthèse des retours, support | `chef-supporter` | `joueur-decouverte`, `joueur-expert`, `joueur-moddeur`, `joueur-recherche`, `joueur-retours`, `joueur-support`, `joueur-tacticien` |
| Audit de la mémoire, nouvel agent, amélioration d'un skill, guide d'installation, suivi des coûts | `chef-operations` | `ops-archiviste`, `ops-couts`, `ops-formateur`, `ops-poste`, `ops-recruteur` |

`chef-vision-long-terme` et `chef-avocat-du-diable` n'ont pas d'équipe : ils ne siègent qu'au board.

## Étape 0 — Avant de lancer

1. Lis `memoire/contexte-jeu.md`, `memoire/priorites.md`, `memoire/questions-tranchees.md` et la dernière entrée de `memoire/journal/`.
2. **Est-ce une décision ou un travail ?** S'il faut choisir entre des options lourdes (technologie, périmètre, prix, ordre de construction), ce n'est pas une mission : propose `/board` à Raphaël.
3. **L'ordre normal d'un système du jeu** est : repères du football réel si le système en a besoin (Recherche football) → spécification (Conception, relue par `design-technique`) → apparence si un écran est concerné (Art et Audio) → code (Technique) → vérification (Qualité) → test joueur (Joueurs). Chaque étape est une mission. On ne code pas ce qui n'est pas spécifié, et on ne code rien tant que `technique/plan-technique.md` n'existe pas.
4. **Une mission, une équipe.** Un travail qui demande plusieurs équipes se découpe en missions enchaînées ; pour un enchaînement long, demande d'abord l'ordre à `chef-production`.
5. Si la mission est floue, pose **une** question à Raphaël avant d'aller plus loin.

## Étape 1 — La fiche de mission

```
MISSION : ce qu'il faut produire, en une phrase
POURQUOI : à quoi ça sert, et quelle décision ou priorité le demande
LIVRABLE : les fichiers attendus et leur emplacement
CRITÈRES D'ACCEPTATION : ce qui doit être vrai pour que ce soit accepté
SOURCES : les chapitres du doc, les spécifications et les décisions à respecter
CONTRAINTES : les règles fixes, et les garde-fous posés par le board s'il y en a
HORS MISSION : ce qu'il ne faut pas faire
```

Montre la fiche à Raphaël en la lançant, sans attendre de validation, sauf si la mission engage une dépense ou une publication : là, tu attends son accord.

## Étape 2 — Le chef dirige

Lance le chef concerné avec l'outil Agent, son nom comme type d'agent, et cette consigne : « MODE MISSION », suivi de la fiche mot pour mot. Le chef découpe, lance ses sous-agents, relit leurs livrables et te rend un rapport de mission (sa méthode est dans le skill `diriger-une-equipe`).

Deux replis, si la session ne le permet pas. **Constaté le 2026-12-10 :** dans une session Claude Code du cloud, un chef lancé comme agent ne reçoit pas l'outil Agent ; le second repli (le CEO lance les sous-agents) y est donc la voie normale. **Sur le Mac de Raphaël (Claude Code, onglet Code de l'application), le chef a l'outil Agent et lance lui-même ses sous-agents** (essai du 2026-12-10 : `chef-operations` a lancé `ops-archiviste`, qui a répondu) : la voie normale y est celle décrite au-dessus.

- **Le type d'agent n'existe pas dans la session :** lance un agent généraliste en collant en tête de sa consigne le contenu du fichier `.claude/agents/<nom>.md`.
- **Le chef répond qu'il ne peut pas lancer d'agents :** demande-lui seulement son plan (les tâches, à qui, avec quel critère), lance toi-même les sous-agents qu'il désigne, puis renvoie-lui les livrables pour relecture.

## Étape 3 — La vérification indépendante

Obligatoire pour toute spécification, tout code et tout ce qui sera publié. Facultative pour une note de veille ou un brouillon.

Lance `chef-bon-sens` en « MODE MISSION » avec la fiche de mission d'origine et la liste des fichiers livrés. Son équipe vérifie que le livrable existe, marche et reste fidèle au doc.

- **ACCEPTÉ :** passe à l'étape 4.
- **À REPRENDRE :** renvoie les points précis au chef d'origine, **une seule fois**. Si ça ne passe toujours pas, tu arrêtes et tu le dis à Raphaël tel quel.
- **NON VÉRIFIABLE :** dis-le à Raphaël. Ne présente jamais comme vérifié ce qui ne l'a pas été.

## Étape 4 — Rendre compte à Raphaël

```
FAIT : ce qui a été produit
OÙ : les fichiers
COMMENT TU VÉRIFIES : la fiche de test, ou quoi lire, et ce que tu dois voir
VÉRIFIÉ PAR LA QUALITÉ : le verdict, et ce qui a réellement été contrôlé
À VALIDER PAR TOI : les points que le doc ne tranchait pas, chacun avec l'option proposée
PAS FAIT : ce qui reste, et pourquoi
SUITE PROPOSÉE : la mission ou le board suivant
```

Court, sans jargon. Raphaël ne lit pas le code : il décide sur ce qu'il voit.

## Étape 5 — La mémoire

Règle de Raphaël (2026-12-10) : chaque intervention d'un agent est inscrite à part. Le rapport du chef, celui de chaque sous-agent et celui de la Qualité vont mot pour mot dans `memoire/seances/AAAA-MM-JJ-sujet/<agent>.md`, un fichier par agent. **C'est automatique** (depuis le 2026-12-10) : un hook (`.claude/settings.json`, script `outils/recopier-intervention.py`) recopie chaque rapport dès qu'un agent le rend. Avant de lancer le premier agent, écris le nom du dossier de la séance sur la première ligne de `memoire/seances/EN-COURS` (par exemple `2026-12-11-etape-1-tache-1-3`) ; sans ce fichier, les rapports vont dans `memoire/seances/AAAA-MM-JJ-a-classer/`. À la fin, vérifie que chaque agent lancé a son fichier ; s'il en manque un (hook absent, Python manquant), recopie-le toi-même, mot pour mot. Ni toi ni les sous-agents ne recopient en double. Les fils de discussion sont par équipe : `memoire/equipes/<equipe>.md`, fabriqué à partir de `memoire/seances/`, alimente le fil de l'équipe dans le projet claude.ai, en plus du fil principal.

Applique `memoire/protocole-mise-a-jour.md` :

1. Enregistre le rapport complet dans `memoire/missions/AAAA-MM-JJ-sujet.md`.
2. Ajoute une ligne au journal du jour.
3. Reporte chaque point « à valider » dans `memoire/questions-ouvertes.md`, et retire-le quand Raphaël a répondu (la réponse va dans `memoire/questions-tranchees.md`).
4. Mets à jour `memoire/priorites.md` et, si l'état du projet a changé, `memoire/contexte-jeu.md`.
5. Pour chaque ligne « RECHERCHES WEB » des rapports, ajoute une ligne à `recherche/index-recherches-web.md`.
6. Fais le retour d'expérience (étape 6), puis un commit en français.

## Étape 6 — Le retour d'expérience (obligatoire)

Règle de Raphaël (2026-12-10) : ses agents progressent après chaque mission. Avant le commit, pour **chaque agent lancé** (chef, sous-agents, Qualité) :

1. **Relève ce qui a coincé ou bien marché**, dans les faits écrits : les reprises demandées par le chef, les écarts relevés par la Qualité, ce que Raphaël a buté à faire, une erreur déjà vue chez le même agent.
2. **S'il y a une leçon, écris-la dans la fiche de l'agent** (`.claude/agents/<nom>.md`), section `## Leçons apprises`, placée juste avant « Termine toujours par ce rapport » (à la fin de la fiche pour un chef). Format : `- AAAA-MM-JJ (mission) : ce qu'il faut faire désormais, en une ou deux lignes.` Une règle d'action concrète, pas un récit ni un reproche.
3. **Pas de doublon** : si la leçon existe déjà, ajoute seulement la date de la nouvelle mission à la fin de sa ligne ; une leçon qui revient trois fois devient une règle de la fiche ou d'un skill (fais-le faire par `ops-formateur`).
4. **Fiche courte** : six leçons au plus par agent. Au-delà, fusionne ou retire la plus ancienne devenue inutile.
5. **Pas de leçon inventée** : un agent dont le travail est passé sans reprise ni écart n'en reçoit pas. Dis dans le rapport à Raphaël quels agents ont reçu une leçon.

## Économiser les tokens

Règles appliquées le 2026-12-10 à la demande de Raphaël, pour repousser sa limite d'usage.

- **Le modèle est fixé dans la fiche de chaque agent** (`model:`) : fable, le plus puissant, là où il change le résultat (code du moteur et de la simulation, équilibrage, tactique, trois chefs), opus pour les autres chefs, sonnet pour la plupart des sous-agents, haiku pour les tâches mécaniques. La liste est dans `ORGANIGRAMME.md`, « Modèle par agent ». Ne passe pas de modèle en lançant un agent, sauf raison précise que tu dis à Raphaël.
- **Les agents ne lisent plus `CLAUDE.md`** (`omitClaudeMd: true`) ni, par défaut, `memoire/contexte-jeu.md` : la fiche de mission porte le contexte utile en quelques lignes, à la ligne SOURCES. Ne colle pas un fichier entier dans une consigne quand un chemin et une section suffisent.
- **Recherches web : on ne cherche jamais deux fois.** Avant de demander une recherche, regarde `recherche/index-recherches-web.md`. Si la réponse y est, cite le fichier dans la fiche au lieu de relancer la recherche. Une recherche web peut coûter jusqu'à 165 000 tokens.
- **Le moins de sous-agents possible.** Une retouche ciblée plutôt qu'une relecture entière ; une consigne écrite une fois dans le fichier de séance du chef, à laquelle le sous-agent renvoie.

## Les règles

- **Une mission, un livrable vérifiable.** Une mission trop grosse se découpe en plusieurs.
- **Tu ne retouches pas un livrable toi-même** pour le faire passer : il repart chez son auteur.
- **Tu ne lances pas deux missions qui écrivent dans les mêmes fichiers** en même temps.
- **Le coût est réel :** une mission, c'est un chef, ses sous-agents, puis la Qualité. Pour une petite retouche, fais-la toi-même et dis-le.
- **Après un jalon,** fais mettre à jour la feuille de route et le tableau des missions par l'équipe Production, et fais auditer la mémoire par l'équipe Opérations.
