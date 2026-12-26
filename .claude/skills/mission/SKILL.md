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

1. Lis `memoire/methode-eprouvee.md` (ce qui marche, les erreurs à ne plus faire), puis `memoire/priorites.md`, `memoire/questions-tranchees.md` et la dernière entrée du journal. Ne relis `memoire/contexte-jeu.md` que si la fiche ne suffit pas.
2. **Décision ou travail ?** Un choix entre options lourdes (technologie, périmètre, prix, ordre) n'est pas une mission : propose un comité (`/board`).
3. **Ordre normal d'un système** : repères du football réel (Recherche, source ou « sans source » explicite) → spécification (Conception, relue et chiffrée par `design-technique`, le CEO lance ses calculs) → apparence si un écran → code (Technique) → Qualité → CTO → fusion automatique → fiche Mac. On ne code pas ce qui n'est pas spécifié.
4. **Une mission, une équipe, un livrable vérifiable.** Plusieurs équipes = missions enchaînées.
5. **Le plus léger qui suffit** : une retouche ou une petite correction, fais-la toi-même et dis-le ; sinon 1 ou 2 sous-agents ; pas toute l'équipe par principe.
6. Mission floue : **une** question à Raphaël, pas plus.
7. **Vérifie chaque chiffre de la fiche** dans le suivi ou le code avant de lancer (une fiche fausse a coûté un tour de board).

## Étape 1 — La fiche de mission

Courte : dix lignes de contexte au plus, des chemins plutôt que des fichiers collés.

```
MISSION : ce qu'il faut produire, en une phrase
POURQUOI : à quoi ça sert, quelle décision ou priorité
COMPORTEMENT RÉEL REPRODUIT ET SOURCE : (code et correction du moteur) ; « sans source » à dire s'il n'y en a pas
LIVRABLE : fichiers et emplacement
CRITÈRES D'ACCEPTATION : ce qui doit être vrai
SOURCES : chapitres, specs, décisions, fichiers de recherche (chemins)
CONTRAINTES : règles fixes, garde-fous du board, interrupteur et empreintes à garder
HORS MISSION : ce qu'il ne faut pas faire
SÉANCE : le dossier memoire/seances/<...> où chaque agent écrit son rapport
```

Montre la fiche à Raphaël en la lançant, sans attendre sa validation, sauf si la mission engage une dépense ou une publication.

## Étape 2 — Le chef dirige

**Dans le cloud (cas normal), un chef lancé comme agent n'a pas l'outil Agent** (constaté les 10 et 14/12). Ne perds pas un lancement à le tester : va directement à la voie en deux temps.

1. Lance le chef avec « MODE MISSION » et la fiche mot pour mot, en lui demandant **seulement son plan** (tâches, à qui, critère, dépendances) : quinze lignes, pas de réécriture de la consigne.
2. **Lance toi-même les sous-agents désignés**, en parallèle (lots indépendants **dans un seul message**) quand ils ne dépendent pas l'un de l'autre. Ta consigne à chaque sous-agent : la tâche du plan, les chemins à lire, le critère, le dossier de séance, « écris ton rapport final mot pour mot dans `memoire/seances/<dossier>/<ton nom>.md` et rends-le court ». Si la fiche de mission contient une consigne pour un sous-agent, elle part mot pour mot.
3. Renvoie les livrables au chef pour relecture (chemins, pas de collage). Il lit les fichiers, pas seulement les rapports.

Sur le Mac de Raphaël, le chef a l'outil Agent (essai du 10/12) : il lance alors ses sous-agents lui-même.

Cas particuliers : type d'agent absent → agent généraliste avec le contenu de la fiche collé en tête. **`design-technique` et `chef-cto` n'ont pas de terminal** : c'est toi qui lances les programmes de calcul qu'ils écrivent et qui donnes au CTO un fichier de diff (il n'a pas git).

## Étape 3 — La vérification indépendante

Obligatoire pour toute spécification, tout code et tout ce qui sera publié ; facultative pour une note de veille. Pour du code du moteur : **Qualité, puis CTO sur le même fichier de diff**, en parallèle.

Lance `chef-bon-sens` (plan seulement, puis `qualite-verificateur` et au besoin `qualite-simulation` ou `qualite-testeur`) avec la fiche d'origine et la liste des fichiers. Elle **refait les commandes** (tests, empreintes graine 42 et 18, interrupteur coupé = empreintes d'avant) ; elle ne se fie pas au rapport du développeur.

- **ACCEPTÉ** (ou accepté avec réserves non bloquantes) : étape 4 ; les réserves vont dans la fiche de test et le journal.
- **À REPRENDRE** : une seule passe de retouche **ciblée sur les points relevés**, chez l'auteur d'origine. Si ça échoue encore, arrête et dis-le tel quel.
- **NON VÉRIFIABLE** : dis-le ; ne présente jamais comme vérifié ce qui ne l'est pas.
- Quand Qualité et CTO sont d'accord : **fusion automatique dans main** (règle du 13/12), sans demander.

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

Applique `memoire/protocole-mise-a-jour.md` ; en bref :

1. **Séances** : chaque agent écrit son rapport mot pour mot dans `memoire/seances/<dossier>/<agent>.md` (le hook de recopie n'est pas fiable : nul le 15/12 ; il ne recopie pas les agents en arrière-plan). Nom du dossier sur la 1re ligne de `memoire/seances/EN-COURS` avant de lancer. **Contrôle en fin de tâche que chaque agent lancé a son fichier** ; sinon demande-le-lui, ne résume jamais à sa place.
2. Rapport complet dans `memoire/missions/AAAA-MM-JJ-sujet.md`, une ligne au journal, points « à valider » dans `questions-ouvertes.md`, `priorites.md`, lignes « RECHERCHES WEB » dans l'index.
3. Suivi des étapes (copie dans `/mnt/project-files/suivi-etape-1.md` + artefact), puis `python3 outils/regrouper-par-equipe.py` et un message au coordinateur (2 ou 3 lignes par équipe).
4. Retour d'expérience (étape 6), puis commit en français.

## Étape 6 — Le retour d'expérience

Règle de Raphaël : les agents progressent, sans jamais refaire une erreur ni abandonner ce qui a marché. Pour chaque agent lancé, relève dans les faits (reprises, écarts de la Qualité, retouches du CTO, remarques de Raphaël) :

1. **Une erreur ou une réussite de portée générale** → `memoire/methode-eprouvee.md` (corrige la ligne existante, n'empile pas).
2. **Une règle de métier propre à un agent** → **fonds-la dans sa section « Règles de métier »** (`.claude/agents/<nom>.md`), en règle d'action d'une ou deux lignes, sans date ni récit. Si elle y est déjà, ne touche à rien ; si la règle est partagée par une équipe, mets-la dans le skill de l'équipe, pas dans cinq fiches.
3. **Six règles au plus par fiche** : fusionne avant d'ajouter.
4. Un agent sans reprise ni écart ne reçoit rien. Dis à Raphaël, en une ligne, ce qui a changé.
5. Une fiche modifiée ne sert qu'aux sessions suivantes.
6. **Après chaque lot du moteur** (agent moteur → Qualité → retour d'expérience), même en rythme de calibrage : le retour d'expérience n'a pas eu lieu du 20 au 26/12 (lots 16 à 27). Il peut se faire par lots de quelques jours, jamais sauté. Les règles de méthode peuvent évoluer ; l'architecture (agents, chaîne spec → code → Qualité → retour d'expérience) ne change pas.

## Économiser les tokens

Détail dans `memoire/methode-eprouvee.md`, section 3. L'essentiel : modèle et effort fixés par la fiche (jamais forcés au lancement ; `fable` → `opus` jusqu'au 20/12) ; contexte dans la fiche, pas de relecture de `CLAUDE.md` par les agents ; recherche web seulement après lecture de l'index ; retouche ciblée plutôt que relecture entière ; une reprise au plus ; rapports courts.

## Les règles

- **Une mission, un livrable vérifiable.** Une mission trop grosse se découpe en plusieurs.
- **Tu ne retouches pas un livrable toi-même** pour le faire passer : il repart chez son auteur.
- **Tu ne lances pas deux missions qui écrivent dans les mêmes fichiers** en même temps.
- **Le coût est réel :** une mission, c'est un chef, ses sous-agents, puis la Qualité. Pour une petite retouche, fais-la toi-même et dis-le.
- **Après un jalon,** feuille de route et tableau des missions (Production), audit de la mémoire (Opérations) : seulement si Raphaël ou le suivi le demande, pas à chaque tâche.
- **Un chiffre anormal est un signal** noté pour 2.6, jamais une cible ni une condition d'arrêt.
