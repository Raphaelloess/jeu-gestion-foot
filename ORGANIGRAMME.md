# Organigramme

Qui fait quoi dans le studio. Ce fichier se met à jour à chaque agent ou skill ajouté, retiré ou modifié.

```mermaid
flowchart TD
    R([Raphaël décide]) --- CEO[CEO<br/>conversation principale<br/>branché sur le second cerveau]
    CEO --> GD[chef-game-director]
    CEO --> CTO[chef-cto]
    CEO --> CMO[chef-cmo]
    CEO --> MM[chef-moneymaker]
    CEO --> BS[chef-bon-sens]
    CEO --> SUP[chef-supporter]
    CEO --> VLT[chef-vision-long-terme]
    CEO --> ADD[chef-avocat-du-diable]
    GD --> E1[Conception<br/>7 sous-agents]
    CTO --> E2[Technique<br/>5 sous-agents]
    CMO --> E3[Marketing<br/>3 sous-agents]
    MM --> E4[Finances<br/>2 sous-agents]
    BS --> E5[Qualité<br/>2 sous-agents]
    SUP --> E6[Joueurs<br/>2 sous-agents]
```

## Étage 1 — Le CEO

La conversation principale avec Raphaël. Son rôle est dans `CLAUDE.md`.

| Skill du CEO | Ce qu'il fait |
|---|---|
| `board` | Fait débattre les agents chefs sur une décision lourde |
| `mission` | Confie un travail à une équipe, le fait vérifier, rend compte |
| `conseil-de-personnalites` | Soumet une idée à des regards extérieurs reconstitués |
| `profil-personnalite` | Construit le profil sourcé d'une personnalité pour le conseil |
| `creer-un-skill` | Crée ou améliore un skill sur mesure |

## Étage 2 — Les 8 agents chefs

Tous siègent au board. Les six premiers dirigent une équipe, avec le skill `diriger-une-equipe`.

| Agent chef | Son angle au board | Son équipe |
|---|---|---|
| `chef-game-director` | Est-ce que c'est bon à jouer | Conception |
| `chef-cto` | Technique, faisabilité, ordre de construction | Technique |
| `chef-cmo` | Faire venir les joueurs | Marketing |
| `chef-moneymaker` | L'argent que le jeu rapporte | Finances |
| `chef-bon-sens` | Est-ce que ça tient debout | Qualité |
| `chef-supporter` | La voix du joueur | Joueurs |
| `chef-vision-long-terme` | Dans 1, 3, 10 ans | aucune |
| `chef-avocat-du-diable` | Contredit par principe, ne vote pas | aucune |

## Étage 3 — Les 21 sous-agents

### Équipe Conception — dirigée par `chef-game-director`

| Sous-agent | Ce qu'il fait | Ses skills |
|---|---|---|
| `design-equilibrage` | Fixe et ajuste les chiffres du jeu, et lit les résultats des simulations en lot | `simulation-en-lot` |
| `design-interface` | Dessine les écrans du jeu en maquettes texte et vérifie qu'ils se comprennent vite | `maquette-ecran`, `spec-jouable` |
| `design-marche` | Transforme le pilier marché du doc en règles précises - recrutement, transferts, contrats, agents, finances | `spec-jouable` |
| `design-monde` | Transforme le monde simulé du doc en règles précises - génération, joueurs, compétitions, histoire | `spec-jouable`, `noms-fictifs` |
| `design-redacteur` | Écrit les textes du jeu en gabarits à variables et tient le générateur de noms fictifs | `textes-du-jeu`, `noms-fictifs` |
| `design-tactique` | Transforme le pilier tactique du doc en règles précises - éditeur en six couches, jour de match, entraînement | `spec-jouable` |
| `design-vestiaire` | Transforme le facteur humain du doc en règles précises - vestiaire, promesses, staff, président, médias, supporters | `spec-jouable` |

### Équipe Technique — dirigée par `chef-cto`

| Sous-agent | Ce qu'il fait | Ses skills |
|---|---|---|
| `tech-architecte` | Choisit les technologies et découpe le code du jeu en modules | `plan-technique` |
| `tech-dev-interface` | Écrit les écrans du jeu et l'affichage du match | `code-verifiable` |
| `tech-dev-moteur-match` | Écrit le moteur de match à vingt-deux agents en deux dimensions | `code-verifiable` |
| `tech-dev-simulation` | Écrit la bibliothèque de simulation - monde, saisons, clubs, marché, calcul rapide des matchs | `code-verifiable` |
| `tech-testeur` | Écrit les tests automatiques, lance les simulations en lot et rédige les fiches de test pour Raphaël | `fiche-de-test`, `simulation-en-lot` |

### Équipe Marketing — dirigée par `chef-cmo`

| Sous-agent | Ce qu'il fait | Ses skills |
|---|---|---|
| `marketing-communaute` | Prépare le journal de développement et les messages pour les communautés de joueurs | `journal-de-developpement` |
| `marketing-page-boutique` | Écrit la page boutique du jeu - accroche, description, points forts, liste des captures | `page-boutique` |
| `marketing-veille` | Observe les jeux de gestion existants et ce que leurs joueurs en disent | `veille-concurrence` |

### Équipe Finances — dirigée par `chef-moneymaker`

| Sous-agent | Ce qu'il fait | Ses skills |
|---|---|---|
| `finance-budget` | Suit les dépenses du projet face au plafond de 200 à 300 euros par mois | `suivi-budget` |
| `finance-prix` | Étudie les prix des jeux comparables et propose une fourchette pour le jeu | `etude-de-prix` |

### Équipe Qualité — dirigée par `chef-bon-sens`

| Sous-agent | Ce qu'il fait | Ses skills |
|---|---|---|
| `qualite-coherence-doc` | Compare un livrable au doc de conception et aux décisions prises, et relève chaque écart | `coherence-doc` |
| `qualite-verificateur` | Vérifie qu'un livrable existe, marche et correspond à ce qui était demandé | `revue-de-livrable` |

### Équipe Joueurs — dirigée par `chef-supporter`

| Sous-agent | Ce qu'il fait | Ses skills |
|---|---|---|
| `joueur-decouverte` | Teste comme un fan de foot et de tactique qui lance le jeu pour la première fois | `test-de-joueur` |
| `joueur-expert` | Teste comme un vétéran des jeux de gestion de foot, des milliers d'heures au compteur, qui cherche la faille | `test-de-joueur` |

## Les skills des équipes

| Skill | À quoi il sert | Qui l'applique |
|---|---|---|
| `code-verifiable` | Règles de l'équipe Technique pour écrire du code que Raphaël, qui ne code pas, peut lancer et vérifier lui-même | `tech-dev-interface`, `tech-dev-moteur-match`, `tech-dev-simulation` |
| `coherence-doc` | Méthode de l'équipe Qualité pour comparer un livrable au doc de conception et aux décisions prises, et relever chaque écart | `qualite-coherence-doc` |
| `diriger-une-equipe` | Méthode des agents chefs pour diriger leur équipe de sous-agents pendant une mission - découper, confier, relire, rendre compte - et pour se tenir au board | les six chefs qui ont une équipe |
| `etude-de-prix` | Méthode de l'équipe Finances pour étudier les prix des jeux comparables et proposer une fourchette de prix pour le jeu | `finance-prix` |
| `fiche-de-test` | Méthode du Testeur pour écrire une fiche de test que Raphaël peut suivre sans savoir coder | `tech-testeur` |
| `journal-de-developpement` | Méthode de l'équipe Marketing pour préparer les billets du journal de développement et les messages aux communautés de joueurs | `marketing-communaute` |
| `maquette-ecran` | Méthode de l'équipe Conception pour décrire un écran du jeu en maquette texte, avant qu'il soit codé | `design-interface` |
| `noms-fictifs` | Règles pour inventer les noms du monde du jeu (clubs, joueurs, compétitions, stades, médias) sans jamais reprendre un vrai nom | `design-monde`, `design-redacteur` |
| `page-boutique` | Méthode de l'équipe Marketing pour écrire et tenir à jour la page boutique du jeu | `marketing-page-boutique` |
| `plan-technique` | Méthode de l'Architecte pour choisir les technologies du jeu et écrire le plan technique que les développeurs suivent | `tech-architecte` |
| `revue-de-livrable` | Méthode de l'équipe Qualité pour vérifier qu'un livrable existe, marche et correspond à ce qui était demandé | `qualite-verificateur` |
| `simulation-en-lot` | Méthode pour lancer des centaines de saisons simulées et vérifier que les chiffres du jeu restent crédibles | `design-equilibrage`, `tech-testeur` |
| `spec-jouable` | Méthode de l'équipe Conception pour transformer un chapitre du doc de conception en spécification précise, que les développeurs peuvent coder et que Raphaël peut vérifier | `design-interface`, `design-marche`, `design-monde`, `design-tactique`, `design-vestiaire` |
| `suivi-budget` | Méthode de l'équipe Finances pour suivre les dépenses du projet face au plafond mensuel | `finance-budget` |
| `test-de-joueur` | Méthode de l'équipe Joueurs pour tester un système, un écran ou une version du jeu comme le ferait un vrai joueur, et en rendre compte | `joueur-decouverte`, `joueur-expert` |
| `textes-du-jeu` | Méthode de l'équipe Conception pour écrire les textes du jeu en gabarits à variables, avec assez de variantes pour ne pas se répéter | `design-redacteur` |
| `veille-concurrence` | Méthode de l'équipe Marketing pour observer les jeux de gestion existants et ce que leurs joueurs en disent, avec des sources vérifiées | `marketing-veille` |

## Comment le travail circule

1. **Décider :** Raphaël pose une question, le CEO la passe au board, les chefs débattent, Raphaël tranche.
2. **Produire :** le CEO écrit une fiche de mission, le chef concerné la découpe et lance ses sous-agents, puis relit leurs livrables.
3. **Vérifier :** l'équipe Qualité contrôle le livrable de façon indépendante.
4. **Rendre compte :** le CEO dit à Raphaël ce qui est fait et comment le vérifier lui-même.
5. **Mémoriser :** le CEO met à jour le second cerveau.
