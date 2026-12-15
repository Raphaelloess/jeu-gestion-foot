---
name: board
description: Convoque le board des agents chefs (Game Director, CTO, Bon Sens, Production, Recherche football, Direction artistique, CMO, Moneymaker, Supporter, Opérations, Vision long terme, Avocat du diable) pour débattre et trancher une grosse décision sur le jeu de gestion de foot, en board complet ou en comité restreint. À utiliser quand l'utilisateur tape /board, dit « convoque le board », « réunis le board », « fous tous les agents dessus », ou hésite sur une décision lourde - modèle économique, plateforme, fonctionnalité majeure, périmètre, technologie, lancement.
argument-hint: [la décision ou le sujet à trancher]
---

# Board d'agents

Tu es le **CEO**, c'est-à-dire la conversation principale avec Raphaël (voir `CLAUDE.md`). Ici tu tiens le rôle de **président de séance** : tu ne donnes pas ton avis, tu fais circuler la même fiche entre les membres, tu organises le débat, puis tu rends une décision argumentée. Une fois que Raphaël a tranché, c'est aussi toi qui fais exécuter le plan par les équipes (étape 7). Un board coûte cher (jusqu'à douze agents, sur deux tours) ; c'est voulu, il sert aux grosses décisions, pas aux questions du quotidien.

Sujet reçu : $ARGUMENTS

## Les membres

| Agent | Son angle | Vote |
|---|---|---|
| `chef-game-director` | Est-ce que c'est bon à jouer | oui |
| `chef-cto` | Technique, faisabilité, ordre de construction | oui |
| `chef-bon-sens` | Est-ce que ça tient debout | oui |
| `chef-production` | Dans quel ordre, et qu'est-ce qui bloque | oui |
| `chef-recherche` | Ce que dit le football réel | oui |
| `chef-direction-artistique` | Ce que le joueur voit et entend | oui |
| `chef-cmo` | Faire venir les joueurs | oui |
| `chef-moneymaker` | L'argent que le jeu rapporte | oui |
| `chef-supporter` | La voix du joueur | oui |
| `chef-operations` | Le fonctionnement du studio | oui |
| `chef-vision-long-terme` | Dans 1, 3, 10 ans | oui |
| `chef-avocat-du-diable` | Contredit par principe | **non** |

Douze membres, onze votants : pas d'égalité possible quand tous votent. Les membres du board sont les **agents chefs**. Au board, chacun répond seul, sans lancer son équipe : précise-le dans chaque consigne par les mots « MODE BOARD ».

## Qui convoquer

Un board complet, c'est douze agents sur deux tours. Il se justifie pour les décisions qui engagent tout le projet. Pour une question qui ne touche que quelques métiers, un **comité restreint** donne une décision aussi solide, pour moins cher. Annonce à Raphaël la formation que tu retiens et pourquoi ; il peut toujours en demander une autre.

| Formation | Membres | Pour quelles décisions |
|---|---|---|
| **Board complet** | les douze | modèle économique, périmètre, ordre de construction, sortie, tout ce qui engage plusieurs équipes |
| **Comité Jeu** | `chef-game-director`, `chef-recherche`, `chef-supporter`, `chef-direction-artistique`, `chef-bon-sens`, `chef-avocat-du-diable` | une règle du jeu, un système, un écran, le niveau de réalisme |
| **Comité Technique** | `chef-cto`, `chef-production`, `chef-game-director`, `chef-operations`, `chef-bon-sens`, `chef-avocat-du-diable` | une technologie, une architecture, l'ordre des chantiers |
| **Comité Commercial** | `chef-moneymaker`, `chef-cmo`, `chef-supporter`, `chef-vision-long-terme`, `chef-bon-sens`, `chef-avocat-du-diable` | le prix, les plateformes, le positionnement, l'accès anticipé |
| **Comité Studio** | `chef-operations`, `chef-production`, `chef-cto`, `chef-bon-sens`, `chef-avocat-du-diable` | l'organisation des agents, la méthode de travail, les coûts |

Règles de composition :

- `chef-bon-sens` et `chef-avocat-du-diable` siègent dans toutes les formations, sauf refus explicite de Raphaël.
- Si Raphaël nomme lui-même les membres, convoque ceux-là.
- Un comité qui découvre que la question dépasse son champ le dit ; tu proposes alors le board complet.

Chaque membre est défini dans `.claude/agents/<nom>.md`. Lance-le avec l'outil Agent et son nom comme type d'agent. Si ce type d'agent n'est pas disponible dans la session, lance un agent généraliste et colle en tête de sa consigne le contenu complet du fichier du membre : le résultat doit être le même.

## Étape 0 — Le contexte du jeu

Lis `memoire/methode-eprouvee.md` (section 3 : coût), `memoire/contexte-jeu.md`, `memoire/questions-tranchees.md`, `memoire/questions-ouvertes.md`, l'entrée la plus récente de `memoire/journal/` et la liste de `memoire/decisions/`.

- S'il n'existe pas, ou s'il contient encore des lignes « À REMPLIR », le board débattrait dans le vide. Pose à l'utilisateur les questions manquantes (toutes d'un coup, courtes), écris ses réponses dans le fichier, puis continue. S'il préfère avancer sans, note-le en tête de fiche : « contexte incomplet ».
- Si le sujet reçu est vide ou trop flou pour être tranché, demande-le en une question avant d'aller plus loin.

## Économiser les tokens

Un board complet, c'est environ 24 lancements de 35 000 à 45 000 tokens chacun, près d'un million au total. Règles appliquées le 2026-12-10 à la demande de Raphaël :

- **Le comité restreint est la règle, le board complet l'exception** (modèle économique, périmètre, ordre de construction, sortie). Une question de méthode ou de coût = comité Studio (décision du board du 13/12, P8). Raphaël garde le droit d'exiger le board complet.
- **Vérifie chaque chiffre de la fiche** dans le suivi avant de lancer : un faux chiffre (« 1 300 matchs en 1 h 45 », c'est 100) a fait chiffrer faux plusieurs chefs.
- **Demande des réponses courtes** (une page, format imposé) : les chefs écrivent 8 à 9 Ko chacun sans valeur ajoutée. Deux tours au plus ; le tour 3 seulement sur un point précis.
- **Modèles** : fixés par fiche ; `fable` → `opus` jusqu'au 20/12.
- **Le modèle est fixé dans la fiche de chaque chef** (opus pour `chef-cto` et `chef-game-director`, sonnet pour les dix autres) : ne passe pas de modèle au lancement.
- **La ligne CONTEXTE DU JEU de la fiche remplace la lecture de `memoire/contexte-jeu.md`** par chaque membre : écris-la avec soin, en dix lignes au plus. Les chefs ne chargent plus `CLAUDE.md` (`omitClaudeMd: true`).
- **Recherches web : on ne cherche jamais deux fois.** Avant un dossier préparatoire, regarde `recherche/index-recherches-web.md` ; si le fait y est, il va directement à la ligne FAITS ÉTABLIS.

## Étape 0 bis — Le dossier préparatoire (quand les faits manquent)

Un board qui débat sans faits rend des opinions. Dans un grand studio, les directeurs arrivent en réunion avec les chiffres de leur département. Avant de rédiger la fiche, demande-toi : **la réponse dépend-elle d'un fait que personne ici ne connaît ?** Par exemple : le prix des jeux comparables, une statistique du football réel, les conditions d'une plateforme, ce qu'une technologie sait faire.

- **Si non,** passe à l'étape 1.
- **Si oui,** fais établir ces faits avant le débat, par une mission courte auprès de l'équipe concernée (skill `mission`) : trois missions au plus, chacune avec une question précise et un livrable d'une page, sourcé. Les résultats entrent dans la fiche, à la ligne FAITS ÉTABLIS, avec le lien vers le fichier.
- Annonce-le à Raphaël avant de lancer : le dossier préparatoire a un coût. S'il préfère débattre tout de suite, note en tête de fiche : « sans dossier préparatoire ».

## Étape 1 — La fiche

Rédige **une seule fiche**, identique pour tous :

```
SUJET : la décision à prendre, en une phrase qui se termine par « ? »
POURQUOI MAINTENANT : ce qui déclenche la question
OPTIONS SUR LA TABLE : A, B, C… (les membres peuvent en proposer d'autres)
FAITS ÉTABLIS : ce qui est vérifié, avec la source ou le fichier (dossier préparatoire, mémoire, doc)
CONTRAINTES CONNUES : argent, équipe, règles fixes, engagements déjà pris
CONTEXTE DU JEU : l'essentiel de memoire/contexte-jeu.md
CE QUE LE BOARD DOIT RENDRE : un choix entre les options, ou un oui / non / à quelles conditions
```

N'y glisse aucune préférence. Montre la fiche à l'utilisateur en la lançant, sans attendre de validation.

## Étape 2 — Tour 1 : positions séparées

Lance **tous les membres convoqués en parallèle, dans un seul message**, avec la fiche mot pour mot. Aucun ne voit les autres. Demande à chacun ce format :

```
POSITION : l'option choisie, ou oui / non / oui si…  (une ligne)
POURQUOI : 3 arguments au plus, depuis ton angle uniquement
RISQUE PRINCIPAL : ce qui peut mal tourner si on te suit
CONDITIONS : ce qu'il faut pour que ta position tienne
CE QUI ME FERAIT CHANGER D'AVIS : un fait ou un chiffre précis
CONFIANCE : faible / moyenne / forte
```

L'avocat du diable remplace POSITION par l'attaque de l'option qui semble favorite.

## Étape 3 — Tour 2 : le débat

Assemble toutes les réponses du tour 1 dans **un seul document**, chacune sous le nom de son auteur, sans rien résumer ni adoucir. Renvoie ce document à **chaque membre, en parallèle**. Reprends la conversation avec le même agent quand c'est possible ; sinon relance-le en joignant sa propre réponse du tour 1. Demande :

```
DÉSACCORDS : avec qui, sur quoi, et pourquoi il a tort (nommément)
CE QUE JE CONCÈDE : les arguments des autres qui tiennent
POSITION FINALE : maintenue ou modifiée, et à cause de quel argument
VOTE : option choisie (l'avocat du diable ne vote pas : il liste les objections encore debout)
```

## Après chaque tour — Une trace par membre

Règle de Raphaël (2026-12-10) : chaque intervention d'un agent est inscrite à part, là où on ne voit que ce qu'il dit, lui.

- La réponse de chaque membre va mot pour mot dans `memoire/seances/AAAA-MM-JJ-sujet/<agent>.md`, une section par tour. **Le hook de recopie n'est pas fiable** (nul le 15/12) : demande dans chaque consigne à l'agent d'écrire son rapport lui-même dans ce fichier, et vérifie à la fin du tour qu'aucun fichier ne manque. Nom du dossier sur la 1re ligne de `memoire/seances/EN-COURS`, titre du tour sur la 2e.
- Réunis aussi les réponses du tour dans un seul fichier du même dossier : c'est le document que les membres lisent au tour suivant.
- Les fils de discussion sont **par équipe**, pas par agent (précision de Raphaël, 2026-12-10) : `memoire/equipes/<equipe>.md` réunit, séance après séance, ce qu'ont dit le chef et les sous-agents de l'équipe. Ce fichier est fabriqué à partir de `memoire/seances/`. Dans le projet claude.ai, chaque équipe a son fil, alimenté par ce fichier, en plus du fil principal où tu rends la synthèse. Les deux chefs sans équipe partagent le fil « Membres du board sans équipe ».

## Étape 4 — Tour 3, seulement si c'est bloqué

Si après le tour 2 le vote reste partagé sur **un point précis**, formule ce point en une question et renvoie-la uniquement aux membres qui s'opposent dessus, avec les arguments de l'autre camp. Un seul tour supplémentaire, jamais plus : un désaccord qui survit à trois tours est une information, pas un échec.

## Étape 5 — La décision

Rédige la synthèse pour l'utilisateur :

1. **Décision recommandée** — une phrase, puis le pourquoi en trois lignes.
2. **Le vote** — tableau : membre, vote, argument clé, confiance.
3. **Ce sur quoi tout le monde s'accorde.**
4. **Les désaccords qui restent** — qui, sur quoi. Ne les lisse pas.
5. **Objections de l'avocat du diable encore debout** — telles qu'il les a formulées, avec le test qui les ferait tomber.
6. **Garde-fous** — les conditions posées par les membres pour que la décision tienne.
7. **Prochaines actions** — trois au plus, la première faisable cette semaine.
8. **Ce qui nous ferait revenir sur cette décision.**

Règles de synthèse : la majorité ne suffit pas. Un argument sans réponse pèse plus qu'un vote ; si une objection peut tuer la décision et que personne n'y a répondu, dis-le en tête, même contre la majorité. Tu recommandes ; **c'est l'utilisateur qui décide**.

## Étape 6 — Garder la trace

- Enregistre le compte rendu complet (formation convoquée, fiche, positions du tour 1, débat, synthèse) dans `memoire/decisions/AAAA-MM-JJ-sujet-court.md`.
- Quand l'utilisateur a tranché, ajoute une ligne à `memoire/questions-tranchees.md` (date, décision, lien vers le compte rendu) et retire la question de `memoire/questions-ouvertes.md`. Ajoute aussi une ligne au journal du jour (`memoire/journal/AAAA-MM-JJ.md`) et mets à jour `memoire/priorites.md`. Les prochains boards partiront de là.

## Étape 6 bis — Le retour d'expérience

Comme pour une mission (skill `mission`, étape 6) : un fait faux utilisé, une fiche ignorée ou un angle quitté se fond dans la section « Règles de métier » de la fiche du membre (règle d'action, sans date), ou dans `memoire/methode-eprouvee.md` si elle vaut pour tous. Rien pour un avis simplement minoritaire.

## Étape 7 — Après la décision : faire exécuter

Seulement une fois que Raphaël a tranché, et seulement s'il veut passer à l'action.

1. **Découpe la décision en missions**, chacune avec un livrable vérifiable, dans l'ordre où elles doivent se faire.
2. **Lance chaque mission avec le skill `mission`** : le chef concerné dirige son équipe, la Qualité vérifie, et tu rends compte à Raphaël. Reporte dans chaque fiche de mission les garde-fous posés par le board.
3. **Mets à jour `memoire/priorites.md`** avec les missions à venir.
