# Organigramme

Qui fait quoi dans le studio : **1 CEO, 12 agents chefs, 72 sous-agents en dix équipes, 55 skills sur mesure**. Ce fichier se met à jour à chaque agent ou skill ajouté, retiré ou modifié.

```mermaid
flowchart TD
    R([Raphaël décide]) --- CEO[CEO<br/>conversation principale<br/>branché sur le second cerveau]
    CEO --> GD[chef-game-director]
    CEO --> CTO[chef-cto]
    CEO --> BS[chef-bon-sens]
    CEO --> PROD[chef-production]
    CEO --> RECH[chef-recherche]
    CEO --> DA[chef-direction-artistique]
    CEO --> CMO[chef-cmo]
    CEO --> MM[chef-moneymaker]
    CEO --> SUP[chef-supporter]
    CEO --> OPS[chef-operations]
    CEO --> VLT[chef-vision-long-terme]
    CEO --> ADD[chef-avocat-du-diable]
    GD --> E1[Conception<br/>17 sous-agents]
    CTO --> E2[Technique<br/>10 sous-agents]
    BS --> E3[Qualité<br/>6 sous-agents]
    PROD --> E4[Production<br/>4 sous-agents]
    RECH --> E5[Recherche football<br/>6 sous-agents]
    DA --> E6[Art et Audio<br/>5 sous-agents]
    CMO --> E7[Marketing<br/>7 sous-agents]
    MM --> E8[Business<br/>5 sous-agents]
    SUP --> E9[Joueurs<br/>7 sous-agents]
    OPS --> E10[Opérations<br/>5 sous-agents]
```

## Étage 1 — Le CEO

La conversation principale avec Raphaël. Son rôle est dans `CLAUDE.md`.

| Skill du CEO | Ce qu'il fait |
|---|---|
| `board` | Fait débattre les agents chefs sur une décision lourde, en board complet ou en comité restreint |
| `mission` | Confie un travail à une équipe, le fait vérifier, rend compte |
| `conseil-de-personnalites` | Soumet une idée à des regards extérieurs reconstitués |
| `profil-personnalite` | Construit le profil sourcé d'une personnalité pour le conseil |
| `creer-un-skill` | Crée ou améliore un skill sur mesure |

## Étage 2 — Les 12 agents chefs

Tous siègent au board. Les dix premiers dirigent une équipe, avec le skill `diriger-une-equipe`.

| Agent chef | Son angle au board | Son équipe |
|---|---|---|
| `chef-game-director` | Est-ce que c'est bon à jouer | Conception (17) |
| `chef-cto` | Technique, faisabilité, ordre de construction | Technique (10) |
| `chef-bon-sens` | Est-ce que ça tient debout | Qualité (6) |
| `chef-production` | Dans quel ordre, et qu'est-ce qui bloque | Production (4) |
| `chef-recherche` | Ce que dit le football réel | Recherche football (6) |
| `chef-direction-artistique` | Ce que le joueur voit et entend | Art et Audio (5) |
| `chef-cmo` | Faire venir les joueurs | Marketing (7) |
| `chef-moneymaker` | L'argent que le jeu rapporte | Business (5) |
| `chef-supporter` | La voix du joueur | Joueurs (7) |
| `chef-operations` | Le fonctionnement du studio | Opérations (5) |
| `chef-vision-long-terme` | Dans 1, 3, 10 ans | aucune |
| `chef-avocat-du-diable` | Contredit par principe, ne vote pas | aucune |

Les formations du board (board complet, comités Jeu, Technique, Commercial, Studio) sont décrites dans le skill `board`.

## Étage 3 — Les 72 sous-agents

### Équipe Conception — dirigée par `chef-game-director`

| Sous-agent | Ce qu'il fait | Ses skills |
|---|---|---|
| `design-analyse` | Spécifie le centre d'analyse - les mesures tirées des événements simulés et les synthèses de l'analyste | `spec-jouable` |
| `design-carriere` | Spécifie la carrière du manager - création, entretien d'embauche, objectifs, licenciement, réputation | `spec-jouable` |
| `design-entrainement` | Spécifie l'entraînement, la progression des joueurs, la médecine et la formation des jeunes | `spec-jouable` |
| `design-equilibrage` | Fixe et ajuste les chiffres du jeu, et lit les résultats des simulations en lot | `simulation-en-lot` |
| `design-finances` | Spécifie l'économie du club - budget, salaires, recettes, infrastructures, propriétaires | `spec-jouable` |
| `design-interface` | Dessine les écrans du jeu en maquettes texte et vérifie qu'ils se comprennent vite | `maquette-ecran`, `spec-jouable` |
| `design-localisation` | Prépare les textes du jeu à la traduction - gabarits qui s'accordent, glossaire, longueurs | `preparation-traduction` |
| `design-marche` | Transforme le pilier marché du doc en règles précises - prix sans valeur affichée, transferts, contrats, agents | `spec-jouable` |
| `design-match` | Spécifie ce que le joueur vit et décide un jour de match - préparation, causerie, changements, lecture du match | `spec-jouable` |
| `design-monde` | Transforme le monde simulé du doc en règles précises - génération, joueurs, compétitions, histoire | `spec-jouable`, `noms-fictifs` |
| `design-narration` | Spécifie les médias, les supporters et les histoires qui émergent du monde simulé | `evenements-narratifs`, `spec-jouable` |
| `design-recrutement` | Spécifie le recrutement comme arbitrage entre information et temps - observation, rapports, connaissance qui vieillit | `spec-jouable` |
| `design-redacteur` | Écrit les textes du jeu en gabarits à variables et tient le générateur de noms fictifs | `textes-du-jeu`, `noms-fictifs` |
| `design-tactique` | Transforme le pilier tactique du doc en règles précises - philosophie de jeu, éditeur en six couches, circuits de passes | `spec-jouable` |
| `design-technique` | Fait le pont entre les spécifications et le code - modèle de données, formats, et vérification qu'une spécification est codable | `revue-technique-de-spec` |
| `design-ux` | Conçoit le parcours du joueur - premier lancement, apprentissage, délégation, accessibilité, modes de jeu | `parcours-joueur` |
| `design-vestiaire` | Spécifie le facteur humain - vestiaire sans jauge, promesses, relations, staff | `spec-jouable` |

### Équipe Technique — dirigée par `chef-cto`

| Sous-agent | Ce qu'il fait | Ses skills |
|---|---|---|
| `tech-affichage-match` | Écrit l'affichage du match en deux dimensions à partir du journal d'événements du moteur | `code-verifiable` |
| `tech-architecte` | Choisit les technologies et découpe le code du jeu en modules | `plan-technique` |
| `tech-build` | Fabrique les versions du jeu pour les trois systèmes d'ordinateur et garantit que les sauvegardes survivent aux mises à jour | `construction-de-version`, `code-verifiable` |
| `tech-dev-interface` | Écrit les écrans du jeu et l'affichage du match | `code-verifiable` |
| `tech-dev-simulation` | Écrit la bibliothèque de simulation - monde, saisons, clubs, marché, calcul rapide des matchs | `code-verifiable` |
| `tech-ia-clubs` | Écrit les décisions des clubs, des entraîneurs, des agents et des joueurs contrôlés par l'ordinateur | `ia-par-utilite`, `code-verifiable` |
| `tech-moteur-ia` | Écrit les décisions des vingt-deux joueurs pendant le match - perception, choix, exécution des consignes tactiques | `moteur-de-match`, `code-verifiable` |
| `tech-moteur-physique` | Écrit le terrain, le ballon, les déplacements, les duels et les règles du jeu appliquées par le moteur de match | `moteur-de-match`, `code-verifiable` |
| `tech-outils` | Écrit les outils internes - simulation en lot, inspection d'une sauvegarde, éditeur de données, aides au débogage | `code-verifiable` |
| `tech-performance` | Mesure la vitesse et la mémoire du jeu, et accélère ce qui doit l'être | `mesure-de-performance`, `code-verifiable` |

### Équipe Qualité — dirigée par `chef-bon-sens`

| Sous-agent | Ce qu'il fait | Ses skills |
|---|---|---|
| `qualite-automatisation` | Tient la suite de tests automatiques qui vérifie que rien de ce qui marchait n'a cassé | `non-regression` |
| `qualite-coherence-doc` | Compare un livrable au doc de conception et aux décisions prises, et relève chaque écart | `coherence-doc` |
| `qualite-realisme` | Regarde les matchs simulés et le monde généré avec l'œil d'un connaisseur, et relève ce qui ne ressemble pas à du football | `realisme-football` |
| `qualite-simulation` | Lance les simulations en lot sur des centaines de saisons et vérifie que les chiffres du jeu restent crédibles | `simulation-en-lot` |
| `qualite-testeur` | Teste le jeu à la main comme un joueur méthodique et rédige les fiches de test que Raphaël peut suivre | `fiche-de-test` |
| `qualite-verificateur` | Vérifie qu'un livrable existe, marche et correspond à ce qui était demandé | `revue-de-livrable` |

### Équipe Production — dirigée par `chef-production`

| Sous-agent | Ce qu'il fait | Ses skills |
|---|---|---|
| `prod-feuille-de-route` | Tient la feuille de route du jeu - les jalons, leur ordre, ce dont chacun dépend | `feuille-de-route` |
| `prod-risques` | Tient le registre de ce qui peut faire échouer le projet et de ce qu'on fait pour l'éviter | `registre-des-risques` |
| `prod-suivi` | Tient le tableau de tout ce qui est en cours, terminé, bloqué ou en attente de Raphaël | `suivi-des-missions` |
| `prod-version` | Vérifie qu'une version est prête à sortir - contenu, tests, notes de version, communication | `preparation-de-sortie` |

### Équipe Recherche football — dirigée par `chef-recherche`

| Sous-agent | Ce qu'il fait | Ses skills |
|---|---|---|
| `recherche-cultures` | Documente ce qui distingue le football d'un pays à l'autre, pour que le générateur de monde crée des pays crédibles | `fiche-de-recherche`, `noms-fictifs` |
| `recherche-donnees` | Contrôle le monde généré comme un chef de recherche contrôle sa base - clubs surcotés, joueurs incohérents, championnats déséquilibrés | `controle-de-base` |
| `recherche-economie` | Documente l'économie réelle du football pour calibrer le marché, les salaires et les budgets du jeu | `fiche-de-recherche` |
| `recherche-reglements` | Documente les lois du jeu et les règlements de compétition, de transfert et de contrat dont le jeu a besoin | `fiche-de-recherche` |
| `recherche-statistiques` | Établit les chiffres de référence du football réel qui servent de seuils à la simulation | `fiche-de-recherche` |
| `recherche-tactique` | Documente les principes tactiques du football réel dont l'éditeur tactique et le moteur doivent rendre compte | `fiche-de-recherche` |

### Équipe Art et Audio — dirigée par `chef-direction-artistique`

| Sous-agent | Ce qu'il fait | Ses skills |
|---|---|---|
| `art-audio` | Définit les sons du jeu - ambiances de stade, sons d'interface, silences | `design-sonore` |
| `art-identite` | Définit la charte graphique du jeu - couleurs, typographies, ton visuel, logo | `charte-graphique` |
| `art-interface` | Dessine les composants visuels des écrans - boutons, tableaux, icônes, états | `ressource-graphique` |
| `art-match` | Dessine la vue du match en deux dimensions - terrain, joueurs, ballon, mouvements | `ressource-graphique` |
| `art-portraits` | Conçoit les portraits par calques, les écussons et les maillots générés pour un monde entièrement fictif | `ressource-graphique`, `noms-fictifs` |

### Équipe Marketing — dirigée par `chef-cmo`

| Sous-agent | Ce qu'il fait | Ses skills |
|---|---|---|
| `marketing-communaute` | Prépare l'animation des lieux où se retrouvent les joueurs et recueille ce qu'ils disent | `animation-communaute` |
| `marketing-contenu` | Écrit les billets du journal de développement qui montrent la construction du jeu | `journal-de-developpement` |
| `marketing-createurs` | Identifie les créateurs de contenu et les médias du genre, et prépare ce qu'on leur envoie | `kit-presse` |
| `marketing-page-boutique` | Écrit la page boutique du jeu - accroche, description, points forts, liste des captures | `page-boutique` |
| `marketing-positionnement` | Définit le positionnement du jeu - à qui il parle, ce qu'il promet, en quoi il est différent | `positionnement` |
| `marketing-veille` | Observe les jeux de gestion existants et ce que leurs joueurs en disent | `veille-concurrence` |
| `marketing-video` | Prépare les captures, la bande-annonce et les visuels de promotion du jeu | `script-video` |

### Équipe Business — dirigée par `chef-moneymaker`

| Sous-agent | Ce qu'il fait | Ses skills |
|---|---|---|
| `business-droits` | Vérifie que rien dans le jeu ni autour n'emprunte un nom, une image ou une œuvre qui appartient à quelqu'un d'autre | `verification-des-droits`, `noms-fictifs` |
| `business-plateformes` | Étudie les plateformes de distribution et prépare le dossier demandé par chacune | `dossier-plateforme` |
| `business-previsions` | Construit les scénarios de ventes et de revenus du jeu, avec leurs hypothèses | `prevision-de-ventes` |
| `finance-budget` | Suit les dépenses du projet face au plafond de 200 à 300 euros par mois | `suivi-budget` |
| `finance-prix` | Étudie les prix des jeux comparables et propose une fourchette pour le jeu | `etude-de-prix` |

### Équipe Joueurs — dirigée par `chef-supporter`

| Sous-agent | Ce qu'il fait | Ses skills |
|---|---|---|
| `joueur-decouverte` | Teste comme un fan de foot et de tactique qui lance le jeu pour la première fois | `test-de-joueur` |
| `joueur-expert` | Teste comme un vétéran des jeux de gestion de foot, des milliers d'heures au compteur, qui cherche la faille | `test-de-joueur` |
| `joueur-moddeur` | Teste comme un membre de la communauté qui veut modifier les données du jeu et les partager | `test-de-joueur` |
| `joueur-recherche` | Prépare les tests avec de vrais joueurs - qui inviter, quoi leur faire faire, quoi observer | `protocole-de-test-utilisateur` |
| `joueur-retours` | Classe et synthétise ce que disent les vrais joueurs - tests, avis, messages, rapports de bug | `synthese-des-retours` |
| `joueur-support` | Prépare l'aide aux joueurs - questions fréquentes, réponses types, guide de signalement d'un bug | `reponse-support` |
| `joueur-tacticien` | Teste comme un obsédé de tactique qui veut reproduire ses idées de jeu au millimètre | `test-de-joueur` |

### Équipe Opérations — dirigée par `chef-operations`

| Sous-agent | Ce qu'il fait | Ses skills |
|---|---|---|
| `ops-archiviste` | Contrôle que le second cerveau est à jour, cohérent et sans doublon | `audit-de-memoire` |
| `ops-couts` | Suit ce que coûtent les boards et les missions, et propose comment dépenser moins sans perdre en qualité | `suivi-des-couts` |
| `ops-formateur` | Améliore les skills des agents à partir de ce qui s'est réellement passé dans les missions | `creer-un-skill` |
| `ops-poste` | Écrit les guides qui permettent à Raphaël d'installer et de lancer ce dont il a besoin sur son ordinateur, sans savoir coder | `guide-d-installation` |
| `ops-recruteur` | Rédige la fiche d'un nouvel agent ou ajuste celle d'un agent existant, quand un métier manque ou qu'un rôle est mal défini | `fiche-de-poste-agent` |

## Modèle par agent

Revu le 2026-12-14 à la demande de Raphaël (consommation à réduire d'urgence) : on ne garde un modèle cher que là où il crée un vrai écart. Chaque fiche porte `model:` et `effort:` (profondeur de réflexion : moins d'effort, moins de tokens). Tous les agents ont aussi `omitClaudeMd: true` : ils ne chargent pas `CLAUDE.md` et prennent leur contexte dans leur consigne.

| Modèle (prix API entrée / sortie, par million de tokens) | Effort | Pour quoi | Agents |
|---|---|---|---|
| **fable** (8 / 40 $) | high | le cœur du moteur de match, où une erreur coûte plusieurs reprises | `tech-moteur-ia`, `tech-moteur-physique` (2) |
| **opus** (4 / 20 $) | medium | la relecture du code, la conception chiffrée, l'architecture | `chef-cto`, `chef-game-director` ; `tech-architecte`, `tech-dev-simulation`, `tech-ia-clubs` ; `design-technique`, `design-equilibrage`, `design-tactique` (8) |
| **haiku** (0,10 / 0,50 $) | low | des tâches mécaniques : tenir un tableau, additionner, répondre aux questions fréquentes, contrôler des longueurs ou la cohérence des fichiers | `prod-suivi`, `finance-budget`, `joueur-support`, `design-localisation`, `ops-archiviste`, `ops-couts` (6) |
| **sonnet** (2 / 10 $) | medium | tout le reste, dont les 10 autres chefs (board), la vérification Qualité, la recherche, les tests | les 68 autres |

**Jusqu'au 20/12 (limite Fable)** : les agents `fable` se lancent avec `model: "opus"` ; ne pas remettre Fable dans les fiches avant cette date. Pour changer le modèle d'un agent, modifie les lignes `model:` et `effort:` de sa fiche et cette table. Le CEO ne force pas un autre modèle au lancement, sauf raison qu'il dit à Raphaël. Si un agent passé à un modèle plus léger rate deux missions de suite pour une raison de raisonnement, on le remonte d'un cran (règle dans sa fiche).

**Plugins coupés pour ce projet** (`.claude/settings.json`, `enabledPlugins`, 2026-12-14) : `superpowers`, `explanatory-output-style`, `typescript-lsp`, `playwright` (la bibliothèque Playwright reste utilisable en ligne de commande), `github` (on passe par `gh`), `context7`, `code-review`, `commit-commands`, `claude-md-management`, `cowork-plugin-management`. Ils chargeaient des consignes ou des outils à chaque séance sans servir le jeu.

## Les skills des équipes

| Skill | À quoi il sert | Qui l'applique |
|---|---|---|
| `animation-communaute` | Méthode de l'équipe Marketing pour préparer l'animation des lieux où se retrouvent les joueurs et recueillir ce qu'ils disent | `marketing-communaute` |
| `audit-de-memoire` | Méthode de l'équipe Opérations pour contrôler que le second cerveau est à jour, cohérent et sans doublon | `ops-archiviste` |
| `charte-graphique` | Méthode de l'équipe Art pour écrire la charte graphique du jeu - couleurs, typographies, composants, ton visuel | `art-identite` |
| `code-verifiable` | Règles de l'équipe Technique pour écrire du code que Raphaël, qui ne code pas, peut lancer et vérifier lui-même | `tech-affichage-match`, `tech-build`, `tech-dev-interface`, `tech-dev-simulation`, `tech-ia-clubs`, `tech-moteur-ia`, `tech-moteur-physique`, `tech-outils`, `tech-performance` |
| `coherence-doc` | Méthode de l'équipe Qualité pour comparer un livrable au doc de conception et aux décisions prises, et relever chaque écart | `qualite-coherence-doc` |
| `construction-de-version` | Méthode de l'équipe Technique pour fabriquer une version du jeu, la numéroter et garantir que les sauvegardes restent lisibles | `tech-build` |
| `controle-de-base` | Méthode de l'équipe Recherche football pour contrôler un monde généré - répartitions, hiérarchies, incohérences - comme un chef de recherche relit sa base | `recherche-donnees` |
| `design-sonore` | Méthode de l'équipe Art et Audio pour spécifier les sons du jeu - liste, déclencheurs, sources, réglages | `art-audio` |
| `diriger-une-equipe` | Méthode des agents chefs pour diriger leur équipe de sous-agents pendant une mission - découper, confier, relire, rendre compte - et pour se tenir au board | les dix chefs qui ont une équipe |
| `dossier-plateforme` | Méthode de l'équipe Business pour étudier une plateforme de distribution et préparer le dossier qu'elle demande | `business-plateformes` |
| `etude-de-prix` | Méthode de l'équipe Business pour étudier les prix des jeux comparables et proposer une fourchette de prix pour le jeu | `finance-prix` |
| `evenements-narratifs` | Méthode de l'équipe Conception pour spécifier les histoires qui émergent du monde simulé - déclencheurs réels, mémoire, mise en récit | `design-narration` |
| `feuille-de-route` | Méthode de l'équipe Production pour tenir la feuille de route du jeu - des jalons vérifiables, ordonnés par dépendance, sans dates | `prod-feuille-de-route` |
| `fiche-de-poste-agent` | Méthode de l'équipe Opérations pour rédiger la fiche d'un nouvel agent ou ajuster celle d'un agent existant | `ops-recruteur` |
| `fiche-de-recherche` | Méthode de l'équipe Recherche football pour établir un fait du football réel, avec ses sources, et le traduire en repère pour le jeu | `recherche-cultures`, `recherche-economie`, `recherche-reglements`, `recherche-statistiques`, `recherche-tactique` |
| `fiche-de-test` | Méthode de l'équipe Qualité pour écrire une fiche de test que Raphaël peut suivre sans savoir coder | `qualite-testeur` |
| `guide-d-installation` | Méthode de l'équipe Opérations pour écrire un guide que Raphaël peut suivre pour installer ou lancer quelque chose sur son ordinateur sans savoir coder | `ops-poste` |
| `ia-par-utilite` | Méthode de l'équipe Technique pour écrire les décisions des clubs et des personnes contrôlés par l'ordinateur, par fonctions d'utilité écrites à la main | `tech-ia-clubs` |
| `journal-de-developpement` | Méthode de l'équipe Marketing pour préparer les billets du journal de développement et les messages aux communautés de joueurs | `marketing-contenu` |
| `kit-presse` | Méthode de l'équipe Marketing pour identifier les créateurs et médias du genre et préparer ce qu'on leur envoie | `marketing-createurs` |
| `maquette-ecran` | Méthode de l'équipe Conception pour décrire un écran du jeu en maquette texte, avant qu'il soit codé | `design-interface` |
| `mesure-de-performance` | Méthode de l'équipe Technique pour mesurer la vitesse et la mémoire du jeu avant d'optimiser quoi que ce soit | `tech-performance` |
| `moteur-de-match` | Règles de l'équipe Technique pour écrire le moteur de match à vingt-deux agents - perception, décision, action, journal d'événements, résultat jamais décidé d'avance | `tech-moteur-ia`, `tech-moteur-physique` |
| `noms-fictifs` | Règles pour inventer les noms du monde du jeu (clubs, joueurs, compétitions, stades, médias) sans jamais reprendre un vrai nom | `art-portraits`, `business-droits`, `design-monde`, `design-redacteur`, `recherche-cultures` |
| `non-regression` | Méthode de l'équipe Qualité pour tenir la suite de tests qui vérifie que ce qui marchait marche toujours | `qualite-automatisation` |
| `page-boutique` | Méthode de l'équipe Marketing pour écrire et tenir à jour la page boutique du jeu | `marketing-page-boutique` |
| `parcours-joueur` | Méthode de l'équipe Conception pour concevoir un parcours du joueur - premier lancement, apprentissage, délégation, accessibilité | `design-ux` |
| `plan-technique` | Méthode de l'Architecte pour choisir les technologies du jeu et écrire le plan technique que les développeurs suivent | `tech-architecte` |
| `positionnement` | Méthode de l'équipe Marketing pour définir le positionnement du jeu - la cible, la promesse, les preuves, ce que le jeu n'est pas | `marketing-positionnement` |
| `preparation-de-sortie` | Méthode de l'équipe Production pour vérifier qu'une version du jeu est prête à être montrée ou publiée | `prod-version` |
| `preparation-traduction` | Méthode de l'équipe Conception pour préparer les textes du jeu à la traduction - gabarits accordables, glossaire, longueurs | `design-localisation` |
| `prevision-de-ventes` | Méthode de l'équipe Business pour construire les scénarios de ventes et de revenus du jeu, avec leurs hypothèses | `business-previsions` |
| `protocole-de-test-utilisateur` | Méthode de l'équipe Joueurs pour préparer un test du jeu avec de vrais joueurs - qui inviter, quoi leur faire faire, quoi observer | `joueur-recherche` |
| `realisme-football` | Méthode de l'équipe Qualité pour juger si un match simulé et un monde généré ressemblent à du vrai football | `qualite-realisme` |
| `registre-des-risques` | Méthode de l'équipe Production pour tenir le registre de ce qui peut faire échouer le projet, avec un signal d'alerte et une parade pour chaque risque | `prod-risques` |
| `reponse-support` | Méthode de l'équipe Joueurs pour préparer l'aide aux joueurs - foire aux questions, réponses types, guide de signalement d'un bug | `joueur-support` |
| `ressource-graphique` | Méthode de l'équipe Art pour produire une ressource visuelle du jeu - icône, composant, écusson, portrait par calques - dans un format que le jeu sait utiliser | `art-interface`, `art-match`, `art-portraits` |
| `revue-de-livrable` | Méthode de l'équipe Qualité pour vérifier qu'un livrable existe, marche et correspond à ce qui était demandé | `qualite-verificateur` |
| `revue-technique-de-spec` | Méthode de l'équipe Conception pour relire une spécification avant qu'elle parte à la Technique, et tenir le modèle de données commun | `design-technique` |
| `script-video` | Méthode de l'équipe Marketing pour préparer les captures et la bande-annonce d'un jeu fait d'écrans et de tableaux | `marketing-video` |
| `simulation-en-lot` | Méthode pour lancer des centaines de saisons simulées et vérifier que les chiffres du jeu restent crédibles. Utilisée par l'équipe Qualité et par l'Équilibreur | `design-equilibrage`, `qualite-simulation` |
| `spec-jouable` | Méthode de l'équipe Conception pour transformer un chapitre du doc de conception en spécification précise, que les développeurs peuvent coder et que Raphaël peut vérifier | `design-analyse`, `design-carriere`, `design-entrainement`, `design-finances`, `design-interface`, `design-marche`, `design-match`, `design-monde`, `design-narration`, `design-recrutement`, `design-tactique`, `design-vestiaire` |
| `suivi-budget` | Méthode de l'équipe Business pour suivre les dépenses du projet face au plafond mensuel | `finance-budget` |
| `suivi-des-couts` | Méthode de l'équipe Opérations pour suivre ce que mobilisent les boards et les missions, et proposer comment dépenser moins sans perdre en qualité | `ops-couts` |
| `suivi-des-missions` | Méthode de l'équipe Production pour tenir le tableau de tout ce qui est en cours, terminé, bloqué ou en attente de Raphaël | `prod-suivi` |
| `synthese-des-retours` | Méthode de l'équipe Joueurs pour classer et synthétiser ce que disent de vrais joueurs - tests, avis, messages, rapports de bug | `joueur-retours` |
| `test-de-joueur` | Méthode de l'équipe Joueurs pour tester un système, un écran ou une version du jeu comme le ferait un vrai joueur, et en rendre compte | `joueur-decouverte`, `joueur-expert`, `joueur-moddeur`, `joueur-tacticien` |
| `textes-du-jeu` | Méthode de l'équipe Conception pour écrire les textes du jeu en gabarits à variables, avec assez de variantes pour ne pas se répéter | `design-redacteur` |
| `veille-concurrence` | Méthode de l'équipe Marketing pour observer les jeux de gestion existants et ce que leurs joueurs en disent, avec des sources vérifiées | `marketing-veille` |
| `verification-des-droits` | Méthode de l'équipe Business pour vérifier qu'un nom, une image, un son, une police ou une bibliothèque de code peut être utilisé dans un jeu vendu | `business-droits` |

## Comment le travail circule

1. **Décider :** Raphaël pose une question, le CEO la passe au board (complet ou en comité), les chefs débattent, Raphaël tranche. Si des faits manquent, les équipes montent d'abord un dossier préparatoire.
2. **Ordonner :** l'équipe Production tient la feuille de route et dit ce qui passe avant quoi.
3. **Produire :** le CEO écrit une fiche de mission, le chef concerné la découpe et lance ses sous-agents, puis relit leurs livrables.
4. **Vérifier :** l'équipe Qualité contrôle le livrable de façon indépendante.
5. **Rendre compte :** le CEO dit à Raphaël ce qui est fait et comment le vérifier lui-même.
6. **Mémoriser :** le CEO met à jour le second cerveau ; l'équipe Opérations l'audite.

## Comparaison avec un grand studio

L'organisation reprend les départements d'un grand studio de jeux de gestion de football. Le repère est Sports Interactive, d'après ce que le studio publie lui-même et ce que la presse spécialisée en rapporte (relevé le 2026-12-10). Ces noms de studio et de jeu ne servent qu'ici, comme repère interne : ils n'entrent ni dans le jeu ni dans ce qui est publié.

| Département d'un grand studio | Ce qu'on en sait | Chez nous |
|---|---|---|
| Direction du studio (directeur du studio, directeur des opérations, directeurs de département) | Environ 285 salariés en 2024 | Raphaël, le CEO et le board des douze chefs |
| Production (directeur de production, producteurs) | Le directeur de production travaille avec la technologie, la conception, l'art et l'animation | `chef-production` et l'équipe Production |
| Conception (conception de jeu, interface et expérience, narration) | Une vingtaine de concepteurs, avec leurs producteurs | `chef-game-director` et l'équipe Conception |
| Technologie (match, IA de match, IA de jeu, interface, outils, moteur, fabrication) | Des équipes de programmation par domaine | `chef-cto` et l'équipe Technique |
| Art et animation (art, graphisme, art technique) | Un département à part | `chef-direction-artistique` et l'équipe Art et Audio |
| Assurance qualité | Responsables et chefs d'équipe qualité | `chef-bon-sens` et l'équipe Qualité |
| Recherche | Une poignée de personnes au studio, une centaine de chefs de recherche par pays ou championnat, plus de mille assistants par club (plus de 1 400 chercheurs annoncés) | `chef-recherche` et l'équipe Recherche football, adaptée : le monde est fictif, donc la recherche établit des repères réels et contrôle le générateur au lieu de remplir une base |
| Communication, marketing, communauté | Équipe de communication et de contenu | `chef-cmo` et l'équipe Marketing |
| Affaires, licences, finances | En partie porté par l'éditeur | `chef-moneymaker` et l'équipe Business |
| Support et retours des joueurs | Standard dans un grand studio ; non vérifié précisément pour celui-ci | `chef-supporter` et l'équipe Joueurs |
| Opérations, informatique, recrutement, formation | Support informatique, recrutement, académie de développeurs | `chef-operations` et l'équipe Opérations |

Sources : la page « About » du site sports-interactive.com et ses offres d'emploi (dont celle de producteur senior pour la conception), l'article « Sports Interactive » de Wikipédia en anglais, des articles de MCV/Develop et de FourFourTwo sur le réseau de recherche, et des offres d'emploi relayées par Hitmarker (IA de match, directeur de production). L'audio, la localisation, le juridique et le support sont des métiers standards des grands studios ; ils n'ont pas été vérifiés un par un pour ce studio.

**Ce qui n'est pas repris, et pourquoi :**

- Les serveurs et le jeu en ligne, les versions consoles et mobiles : le jeu est solo, hors ligne, sur ordinateur.
- Les licences réelles : le monde est fictif. L'équipe Business vérifie au contraire qu'aucun vrai nom n'entre dans le jeu.
- La 3D, la capture de mouvement, l'animation : le match est en deux dimensions minimalistes.

**Ce que nous avons et qu'un studio n'a pas sous cette forme :** `chef-vision-long-terme` et `chef-avocat-du-diable`, deux sièges du board sans équipe, faits pour contredire et pour regarder loin.

**La limite à garder en tête :** un grand studio a des centaines de salariés qui travaillent tous les jours. Ici, un agent est une fiche de poste : il ne produit que lorsqu'une mission le lance, et chaque lancement consomme l'abonnement. La taille de l'organigramme dit quels métiers sont prêts, pas quelle quantité de travail est faite.

## Refonte du 2026-12-15

Fiches, skills et méthode réécrits à partir de tout ce qui a été appris du 10 au 15/12 : `memoire/methode-eprouvee.md` (ce qui marche, erreurs à ne plus faire, économie, neuf niveaux de la vidéo de référence). Les sections « Leçons apprises » des fiches sont devenues « Règles de métier » (règles d'action, sans récit) ; les 12 chefs ont une section « Pratiques éprouvées » ; tous les sous-agents écrivent leur propre rapport de séance, court.
