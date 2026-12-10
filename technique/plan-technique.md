# Plan technique

**Choix validé.** Raphaël a validé l'option A le 2026-12-10 (`memoire/questions-tranchees.md`, première ligne ; note `technique/decisions/2026-12-10-choix-des-technologies.md`) : la simulation en C# sur .NET 10, la visionneuse du match en page HTML. **Godot, pour les vrais écrans, n'est pas arrêté :** il reste à confirmer plus tard, après un essai de raccordement.

**Personne ne code tant que tous les préalables du tableau « Avant tout code » ne sont pas constatés** (section « Ordre de construction »).

- Version du plan : 0.3, du 2026-12-10, par `tech-architecte`. Reprise unique après le contrôle de la Qualité (`qualite/rapports/2026-12-10-verification-plan-technique.md`) : choix validé, ordre de construction aligné sur la décision (tous les préalables avant le socle), coût du repli dit nettement, essai d'installation du kit dans la session du cloud, écarts 1 à 9 traités. Version 0.2 : reprise après la relecture du CTO.
- Détaillé pour le socle et pour les étapes 1 et 2 du moteur de match. Pour le monde et les sauvegardes : les principes seulement.
- Ce plan ne fixe aucune règle du moteur (c'est la Conception) et aucun seuil de football (c'est la Recherche football et l'Équilibreur). Il contient en revanche des choix techniques qui touchent au comportement du moteur : ce sont des propositions, toutes listées sous « À CONFIRMER PAR LA SPÉCIFICATION ». Un seul chiffre attendu y est écrit : zéro « anomalie technique », qui est un contrôle du code, pas un seuil de jeu.
- Les faits sur les outils sont dans la note de décision. La Qualité a pu en relire quatre, tous sur .NET, tous confirmés. Six liens lui ont été refusés par le réseau de sa session : **rien n'a été relu par elle sur Godot ni sur Rust, ni sur la licence MIT de .NET, ni sur la liste des macOS acceptés.**
- Les passages marqués **[A]** sont propres à l'option A. Le tableau ci-dessous dit ce qui changerait si l'un des cas prévus à la section 9 de la note faisait passer à une autre option.

| Section | Si l'on passait un jour à l'option B (Rust) ou C (TypeScript) |
|---|---|
| Technologies retenues | Entièrement à réécrire. |
| Modules | Inchangés : mêmes modules, mêmes dépendances. Seule la façon dont le compilateur les sépare change. |
| Le contrat du moteur de match | Inchangé. |
| Le journal de match | Inchangé. |
| Arborescence de `jeu/` | Les dossiers restent ; les fichiers propres à .NET (marqués [A]) changent. |
| Données | Inchangées. |
| Réglages, seuils et compteur de cycles | Inchangés. |
| Sauvegardes | Inchangées (principes). |
| Hasard | Les règles restent ; les deux pièges cités sont propres à .NET et seraient à réétudier. |
| Lancer et tester | Les commandes courtes (`./simu …`) restent ; ce qu'on installe et la forme longue changent. |
| Ordre de construction | Inchangé. |
| Coût | Inchangé : zéro. |

---

## Technologies retenues

Le langage de la simulation et la visionneuse sont arrêtés (Raphaël, 2026-12-10). Le moteur d'interface ne l'est pas. Les deux dernières lignes du tableau restent à confirmer par le premier développeur. La comparaison complète, les liens officiels et les dates de lecture sont dans la note de décision ; ils ne sont pas recopiés ici.

| Besoin | Choix [A] | Ce qui a été comparé | Pourquoi celui-ci | Ce qui nous ferait changer |
|---|---|---|---|---|
| Langage de la simulation. **Arrêté** | C#, sur .NET 10 (version à support long, prise en charge jusqu'au 14 novembre 2028) | Rust ; TypeScript sur Node.js ; écartés plus vite : Python, C++, le langage maison de Godot | Claude l'écrit très bien ; un seul installateur pour Raphaël ; bibliothèque ordinaire lancée en ligne de commande ; gratuit ; trois systèmes | Vitesse mesurée insuffisante après l'étape 1 ; rejeu à l'identique impossible entre systèmes ; installation impossible chez Raphaël |
| Visionneuse en pastilles (jetable). **Arrêtée** | Une page HTML autonome, fabriquée par la commande et ouverte dans le navigateur ; HTML et JavaScript simples, sans bibliothèque | Un projet dans le moteur d'interface ; une fenêtre dessinée par le langage de simulation | Rien à installer ; un seul fichier ; ne peut pas devenir « par inertie » l'apparence du jeu | Le navigateur ne suit pas le poids d'un match complet (non mesuré) |
| Moteur d'interface (plus tard). **Non arrêté** | Godot, édition .NET. **À confirmer plus tard**, par un essai de raccordement, avant la première mission d'écran | Godot standard avec un pont vers Rust ; interface web empaquetée ; Unity | Même langage que la simulation, pris en charge par Godot lui-même ; gratuit, sans plafond de revenus (lu par l'Architecte ; non relu par la Qualité) | L'essai de raccordement échoue ; le C# de Godot reste insuffisant sur un système visé |
| Tests automatiques | La commande de test fournie avec .NET (`dotnet test`). **Essayé le 2026-12-10 par le CEO dans la session du cloud :** `dotnet new xunit` puis `dotnet test` passent, 1 test réussi ; les paquets de test se sont téléchargés. La bibliothèque de tests n'est donc pas dans le kit : elle se télécharge au premier lancement. Sur le Mac : **non essayé.** Le choix définitif de la bibliothèque revient au premier développeur, à noter ici | — | Rien à installer à la main | Les paquets de test ne se téléchargent pas sur le Mac |
| Lecture et écriture des fichiers | La bibliothèque standard de .NET. **Non vérifié ce jour sur la documentation**, à confirmer par le premier développeur. | — | Aucune dépendance | — |

**Règle de dépendance.** La bibliothèque de simulation n'utilise aucune bibliothèque extérieure. Toute exception passe par une note dans `technique/decisions/`. Moins il y a de pièces venues d'ailleurs, moins il y a de choses qui cassent sans qu'on y ait touché.

**Règle de dépendance, précision.** La bibliothèque de tests est une pièce extérieure, mais elle ne sert qu'aux tests : elle n'entre ni dans la simulation ni dans le jeu livré.

**Version figée [A].** La version de .NET est inscrite dans le dépôt, et on n'en change que par une note de décision. Trois précisions, apparues avec l'essai du 2026-12-10 et le contrôle de la Qualité :

- **Les deux machines n'auront pas le même numéro de kit.** Dans la session du cloud, le paquet d'Ubuntu donne le kit 10.0.115 (constaté par `dotnet --version`). Sur le Mac, l'installateur officiel donnera le kit du jour (10.0.405, lu le 2026-12-10 sur la page de téléchargement). Le site d'où viendrait ce même kit est refusé par le réseau de la session. On fige donc la version majeure, .NET 10, et un numéro de kit minimal ; pas un numéro exact. La façon de l'écrire dans le dépôt est à régler par le premier développeur à l'étape S1 : **non essayé.**
- **Conséquence pour le rejeu.** La comparaison d'empreintes de l'étape S3 se fera entre deux kits de numéros différents. C'est la condition réelle du projet. Les règles 1 et 5 de la section « Hasard » (hasard et mathématiques maison) sont là pour que cela ne change rien : **non prouvé avant S3.**
- **Fin de support de .NET 10 : le 14 novembre 2028.** La durée du projet n'est pas bornée : un passage à la version à support long suivante aura lieu en cours de route. Il se fera par une note de décision, et les graines de référence diront si une empreinte change.

---

## Modules

Chaque module est un projet séparé [A]. Le compilateur refuse qu'un module en appelle un autre qui n'est pas dans sa colonne « Dépend de » : la règle « la simulation ne dépend jamais de l'affichage » n'est pas une consigne, c'est une impossibilité technique. Un test automatique vérifie en plus le tableau ci-dessous.

### Les modules du socle et des étapes 1 et 2

| Module | Rôle | Dépend de | Écrit par (proposition, au choix du CTO) |
|---|---|---|---|
| **Noyau** | Le hasard à graine, les fonctions mathématiques identiques partout, la géométrie du terrain, le calcul des empreintes | rien | `tech-dev-simulation` |
| **Données** | Lire et contrôler les fichiers ouverts (réglages, équipes, tactiques, scénarios, tableau des seuils). Messages d'erreur en français, qui nomment le fichier et la ligne | Noyau | `tech-dev-simulation` |
| **Match.Contrat** | L'interface unique du moteur : l'entrée d'un match, le journal de match, son écriture et sa lecture | Noyau | `tech-architecte` définit (ce plan), `tech-dev-simulation` écrit |
| **Match.Factice** | Le moteur factice du socle (voir plus bas) | Noyau, Match.Contrat | `tech-dev-simulation` |
| **Match.Agents.État** | L'état d'un match (terrain, vingt-deux joueurs, ballon) et la liste d'actions | Noyau, Match.Contrat | `tech-moteur-physique`, liste d'actions fixée par ce plan |
| **Match.Agents.Décision** | Ce que chaque joueur perçoit, décide et tente | Noyau, Match.Agents.État | `tech-moteur-ia` |
| **Match.Agents.Physique** | Ce qui se passe réellement : déplacements, ballon, duels, arbitre ; écriture des événements | Noyau, Match.Agents.État, Match.Contrat | `tech-moteur-physique` |
| **Match.Agents** | La boucle du match : à chaque pas, décision puis physique. Rien d'autre | les trois modules Agents, Match.Contrat | `tech-moteur-physique` |
| **Match.Zones** | Le moteur de repli. Vide tant que le repli n'est pas déclenché | Noyau, Match.Contrat | — |
| **Mesures** | Calculer les grandeurs d'un match à partir de son journal, et de rien d'autre | Noyau, Match.Contrat | `tech-outils` |
| **Lot** | Jouer N matchs, rassembler les mesures, les comparer aux seuils, rendre le tableau vert ou rouge | Noyau, Données, Match.Contrat, Mesures | `tech-outils` |
| **Visionneuse** | Fabriquer la page HTML d'un match à partir de son journal | Match.Contrat | `tech-affichage-match` |
| **Commande** | Le programme `simu` : il relie les modules et rien de plus. Aucune règle du jeu ici | tous | `tech-outils` |

Ce que ce tableau garantit :

- **Aucun moteur de match ne lit de fichier, ne regarde l'heure, ni n'affiche quoi que ce soit.** Un moteur reçoit tout par son entrée et rend tout par son journal. Les fichiers (réglages, équipes, tactiques) sont lus avant le match par le module Données, et leur contenu est passé au moteur par l'entrée. Cela vaut aussi pour le moteur factice.
- **La Décision ne peut pas appeler la Physique, ni l'inverse.** Elles ne se connaissent que par la liste d'actions (module État).
- **La Visionneuse et les Mesures ne connaissent aucun moteur.** Elles ne voient que le journal. Passer du moteur factice au moteur à agents ne les touche pas. Passer au moteur de repli les touche, parce que le journal du repli ne contient pas de positions continues : la Visionneuse serait réécrite pour montrer des zones, et les mesures tirées des positions seraient perdues (voir le verdict, plus bas).
- **Le moteur à agents et le moteur de repli ne sont interchangeables que pour ce qui lit les événements communs** : les mesures tirées de ces événements, le Lot, le tableau des seuils, les commandes, et plus tard la Saison et le CalculRapide. Ils ne le sont ni pour la Visionneuse, ni pour les mesures tirées des positions, ni pour l'export des positions.

### Les modules d'après le verdict (principes seulement)

| Module | Rôle | Dépend de |
|---|---|---|
| **Monde** | Générer un monde à partir d'une graine et des fichiers ouverts | Noyau, Données |
| **CalculRapide** | Les matchs non joués en détail, par une table calibrée sur le moteur complet (doc, chapitre 7) | Noyau, Données |
| **Saison** | Calendrier, journées, classements, marché ; appelle un moteur de match par l'interface unique | Noyau, Données, Monde, Match.Contrat, CalculRapide |
| **Sauvegarde** | Écrire et relire une partie | Noyau, Données, Monde, Saison |
| **Interface** | Les écrans, dans le moteur d'interface. Seul module qui dépend de l'affichage | tous les précédents, par leurs portes publiques |

Ces modules seront détaillés par une mise à jour de ce plan, après le verdict sur le moteur de match.

---

## Le contrat du moteur de match

C'est le cœur de ce plan. Le board a exigé que le moteur à vingt-deux agents et le plan de repli par zones aient la même interface : les réglages tactiques en entrée, le journal d'événements en sortie.

### L'interface unique

Un moteur de match, quel qu'il soit, n'offre qu'une porte :

```
jouer(entrée du match)  →  journal du match
```

Trois moteurs la respecteront : le moteur factice (socle), le moteur à agents, le moteur par zones (repli).

**L'entrée du match** contient tout ce dont le moteur a besoin, et rien n'entre par un autre chemin :

| Champ | Contenu | D'où il vient |
|---|---|---|
| `graine` | La graine du match | La commande, ou plus tard la saison |
| `equipes` | Pour chacune des deux équipes : l'effectif (les joueurs et leurs qualités), la composition, et **les réglages tactiques** | Fichiers ouverts, lus par le module Données. Le format des réglages tactiques est fixé par la spécification de la Conception |
| `conditions` | Pelouse, météo, arbitre. Valeurs neutres aux étapes 1 et 2 | Plus tard : le monde |
| `reglages_moteur` | Les valeurs d'équilibrage de ce moteur | `jeu/donnees/reglages/`, lues par le module Données |
| `interventions` | La liste datée des changements faits en cours de match (changement tactique, remplacement). Vide aux étapes 1 et 2 | Plus tard : l'entraîneur, pendant le match |
| `options` | Écrire ou non les positions dans le fichier du journal. **Une option ne change jamais le déroulement du match** | La commande |

**Le journal du match** est décrit dans la section suivante.

Trois précisions qui font partie du contrat :

1. **Chaque moteur dit qui il est** : son nom (`factice`, `agents` ou `zones`) et son numéro de version, écrits dans l'en-tête du journal.
2. **Chaque moteur déclare les réglages tactiques qu'il lit.** Un réglage reçu mais non lu est signalé dans l'en-tête du journal, jamais ignoré en silence. C'est ce qui permet le test exigé par le skill `moteur-de-match` : même graine, consigne changée, comportement différent.
3. **Deux façons d'emprunter la même porte.** D'une traite, du coup d'envoi à la fin : c'est ce qu'utilisent les commandes et la simulation en lot. Ou pas à pas, en avançant jusqu'à un instant donné et en ajoutant une intervention : c'est ce qu'utilisera le jour de match, bien plus tard. Dans les deux cas, une intervention est écrite dans le journal, si bien qu'un match se rejoue avec sa graine et sa liste d'interventions. Aux étapes 1 et 2, seule la première façon est construite ; la seconde est prévue pour ne rien avoir à réécrire.

### La liste d'actions entre la décision et la physique

Elle ne concerne que le moteur à agents. Le skill `moteur-de-match` la confie à ce plan : `tech-moteur-ia` écrit ce que le joueur tente, `tech-moteur-physique` écrit ce qui se passe réellement, et ils ne se parlent que par cette liste.

À chaque pas de décision, chaque joueur rend **une intention**, faite de deux parties :

**1. Un déplacement (toujours).**

| Champ | Contenu |
|---|---|
| `cible` | Le point du terrain que le joueur veut rejoindre |
| `allure` | À quelle part de sa vitesse il y va |
| `regard` | Vers quoi il s'oriente |
| `motif` | Pourquoi il se déplace : placement, appel, cadrage, pressing, couverture, marquage… Le motif est écrit dans le journal pour qu'on puisse comprendre le match. Il ne change rien à la physique |

**2. Un geste (au plus un).** La liste couvre les étapes 1 et 2 du moteur et le gardien provisoire. Neuf gestes sur onze reprennent une option ou un duel nommés par le doc (chapitre 7, « Décision du porteur » et « Duels et défense »). Deux n'y figurent pas et sont des propositions de ce plan : `CONTROLER` (le doc ne parle du contrôle que dans « Exécution ») et `ARRETER` (le doc ne parle de l'arrêt que dans « Gardien », qui relève de l'étape 7 ; ici, c'est le geste du gardien provisoire).

| Geste | Qui peut le tenter | Ce qu'il précise | Étape |
|---|---|---|---|
| `PASSER` | Le porteur | Le point visé, le partenaire visé s'il y en a un, la trajectoire (au sol ou lobée), la force voulue. Une passe « dans la course » est une passe dont le point visé est devant le partenaire | 1 |
| `TIRER` | Le porteur | Le point visé dans le but, la force voulue | 1 |
| `CONDUIRE` | Le porteur | La direction dans laquelle il emmène le ballon | 1 |
| `TEMPORISER` | Le porteur | Rien : il garde le ballon | 1 |
| `DEGAGER` | Le porteur | La direction | 1 |
| `CENTRER` | Le porteur | La zone visée | 1 |
| `CONTROLER` | Tout joueur qui a le ballon à sa portée | Dans quelle direction il veut l'orienter. Sert pour recevoir une passe comme pour intercepter | 1 |
| `ARRETER` | Le gardien (provisoire) | Le point où il tente l'arrêt | 1 |
| `DRIBBLER` | Le porteur | L'adversaire visé, le côté | 2 |
| `TACLER` | Un défenseur | L'adversaire visé | 2 |
| `DISPUTER_DE_LA_TETE` | Tout joueur | Rien : il tente le duel aérien | 2 |

Cadrer, presser et couper une ligne de passe sont des **déplacements** avec leur motif, pas des gestes : le doc les range parmi les choix du défenseur, mais leur effet physique est seulement d'être au bon endroit.

Les règles du contrat :

1. **Une action est une tentative, jamais un résultat.** La Décision n'écrit jamais « la passe est réussie ». La Physique décide de ce qui se passe, avec la graine, et c'est elle qui écrit les événements du journal.
2. **La Décision lit, elle n'écrit pas.** Elle reçoit une vue de l'état en lecture seule et ne peut rien y changer. Ce que le joueur perçoit de cette vue est l'affaire de la Décision.
3. **Les vingt-deux joueurs décident sur la même photo de l'instant.** Aucun joueur ne voit ce qu'un autre vient de décider au même pas. L'ordre dans lequel on les interroge ne change donc rien, et aucune équipe n'est avantagée par cet ordre.
4. **La Physique n'invente aucune intention.** Un joueur qui ne tente rien ne fait rien. Les rebonds et les contacts involontaires, eux, sont de la physique.
5. **Une action impossible est refusée et comptée**, par exemple une passe tentée par un joueur qui n'a pas le ballon. Elle n'est jamais corrigée en silence. Le nombre d'actions refusées apparaît sous le tableau de la simulation en lot, sous le nom « anomalies techniques », et doit rester à zéro. Cette ligne est produite par l'outil lui-même : elle n'est pas dans le fichier des seuils et ne compte pas parmi les tests (voir « Les seuils »).
6. **Les étapes suivantes ajoutent sans modifier.** Les appels (étape 3) et le pressing (étape 4) sont des déplacements avec de nouveaux motifs. Les coups de pied arrêtés (étape 6) ajouteront des gestes. Aucun geste existant ne change de sens.

**À CONFIRMER PAR LA SPÉCIFICATION.** Le skill `moteur-de-match` confie la liste d'actions à ce plan, mais plusieurs de ses choix touchent au comportement du moteur. Les dix points ci-dessous sont des propositions techniques, pas des règles. La spécification des étapes 1 et 2 (`specs/moteur-de-match/01-etapes-1-2.md`, mission Conception du 2026-12-10) peut les confirmer ou les changer ; ce plan est alors mis à jour, avant le code.

1. Le détail de ce que chaque geste précise (par exemple comment s'exprime la force).
2. La colonne « Étape » (le doc dit seulement « passes et tirs » pour l'étape 1 et « duels et défense » pour l'étape 2).
3. Les gestes `CONTROLER` et `ARRETER`, absents des deux sections du doc citées.
4. Une passe « dans la course » est une passe dont le point visé est devant le partenaire (tableau, `PASSER`).
5. Un seul geste, `CONTROLER`, sert pour recevoir une passe et pour intercepter.
6. Cadrer, presser et couper une ligne de passe sont des déplacements, pas des gestes.
7. Les vingt-deux joueurs décident sur la même photo de l'instant (règle 3).
8. Un joueur qui ne tente rien ne fait rien (règle 4).
9. Les positions entre deux pas sont dessinées par la visionneuse (section « Le journal de match », conventions). Le doc dit que les déplacements sont « calculés plus finement pour l'affichage » : ce plan ne dit pas si la physique calcule plus finement que les dix pas par seconde. À confirmer par la Conception et par le CTO.
10. Le gardien provisoire est un joueur comme les autres, avec un geste qui lui est réservé (section « Ordre de construction », étape 1).

### Le verdict : la même interface tient-elle pour les agents et pour le repli ?

**Oui pour la porte, non pour tout ce qui passe par la porte.** Le détail :

**Ce qui tient.**

- **L'entrée.** Les deux moteurs reçoivent exactement la même entrée. Le doc dit que le repli « lit les mêmes réglages tactiques ». La déclaration des réglages lus (précision 2 ci-dessus) montre honnêtement ce que le moteur par zones lirait de façon plus grossière.
- **L'enveloppe du journal.** Même format, même lecteur, même numéro de version.
- **Les événements de jeu** : une passe, un tir, un duel, une faute, avec le moment, le joueur et l'issue. Un moteur par séquences de possession les produit aussi.
- **Tout ce qui est construit sur ces événements** : le module Mesures, la simulation en lot, le tableau vert ou rouge, le tableau des seuils, les commandes. Et plus tard la boucle de saison et la table du calcul rapide, qui ne consomment que cela.

**Ce qui ne tient pas à l'identique.**

- **Les positions continues.** Le moteur à agents sait où sont les vingt-deux joueurs dix fois par seconde. Un moteur par zones ne le sait pas : il sait dans quelle zone est le ballon et qui joue. Il ne peut pas remplir cette partie du journal sans inventer des positions qui ne viennent pas de la simulation, ce que ce plan interdit.
- **Ce qui en découle** : la visionneuse en pastilles (elle montrerait des zones, pas vingt-deux pastilles en mouvement), les mesures tirées des positions (hauteur réelle du bloc, compacité, distances parcourues), et l'export des positions prévu au chapitre 27.
- **La précision des lieux** : un événement du moteur par zones est situé dans une zone, pas au mètre près.

**Les trois conditions pour que cela tienne.**

1. L'en-tête du journal déclare ce que le moteur fournit (positions continues, par zone, ou aucune). Un lecteur sait donc toujours ce qu'il a entre les mains.
2. Dans la liste d'événements que la Conception écrira, chaque événement est marqué « commun aux deux moteurs » ou « agents seulement ».
3. Les tests des étapes 1 et 2 qui serviront au verdict s'appuient autant que possible sur des événements communs. Ainsi, si le repli est déclenché, il sera jugé avec le même tableau.

**Ce que le repli coûterait.** Dit nettement : la porte est la même, les positions ne le sont pas.

| | En cas de repli vers le moteur par zones |
|---|---|
| **Réécrit** | Le moteur lui-même : les quatre modules du moteur à agents (État, Décision, Physique, et la boucle Match.Agents) laissent la place à Match.Zones. C'est le repli |
| **Réécrit** | La Visionneuse : elle montrerait des zones et des séquences, plus vingt-deux pastilles en mouvement |
| **Perdu** | Les mesures tirées des positions (hauteur réelle du bloc, compacité, distances parcourues), et les tests du tableau qui s'appuient sur elles |
| **Perdu** | L'export des positions (chapitre 27), et le lieu des événements au mètre près : il serait donné à la zone près |
| **À refaire** | Les empreintes de référence et le fichier de réglages, qui sont propres à chaque moteur |
| **Gardé** | Le Noyau, les Données, le contrat, l'enveloppe du journal, les mesures tirées des événements communs, le Lot, le tableau des seuils, les commandes ; plus tard la Saison et le CalculRapide |

**Ce que cela veut dire pour la décision du board.** Ce plan ne rouvre aucune décision. Il doit dire que trois lignes de la synthèse du board sont touchées (`memoire/decisions/2026-12-10-que-construire-en-premier.md`, sections 6 et 8) :

- Garde-fou « le plan technique impose la même interface au moteur à agents et au plan de repli, pour que la suite ne soit pas à réécrire » : **tenu en partie.** La porte est la même ; la suite n'est pas entièrement épargnée (tableau ci-dessus).
- Condition de retour « le plan technique prouve qu'agents et repli partagent exactement la même interface » : **non remplie. Ce plan ne le prouve pas.** Pour ce que la boucle de saison consomme, l'interface est la même ; pour l'affichage et l'analyse fine, non. La preuve complète n'existera que lorsque la Conception aura écrit la liste des événements.
- Condition de retour « aucun match regardable avant l'étape 4 » : techniquement, un match se regarde en pastilles dès le socle (moteur factice), puis dès l'étape 1. Savoir s'il ressemble à du football n'est pas une question technique.

Le premier et le deuxième point sont soumis à Raphaël : voir « À VALIDER PAR RAPHAËL », point 4.

### Ce qui joue un match dans le socle : le moteur factice

Le socle doit être validé seul, avant le moteur, pour éprouver la chaîne « Claude code, Raphaël teste » sans la mêler au football. Or sans moteur, rien ne produit de journal.

**Proposition, À VALIDER PAR RAPHAËL : un moteur factice.**

- Il fait bouger vingt-deux pastilles et un ballon selon quelques règles arbitraires, tirées de la graine. **Ce n'est pas du football et cela ne cherche pas à y ressembler.**
- Il respecte l'interface unique : il reçoit une entrée, il rend un journal conforme à l'enveloppe, avec quelques événements d'essai.
- Il a un petit fichier de réglages à lui. Comme pour tout moteur, c'est le module Données qui lit ce fichier, et le moteur factice en reçoit le contenu par son entrée (`reglages_moteur`). Changer une valeur de ce fichier change ce que mesure la simulation en lot : c'est la première vérification, sans football, de l'hypothèse « on peut régler sans lire le code ».
- Il a son propre tableau de seuils d'essai, rangé avec lui. Ces seuils ne sont pas des seuils de football et n'entrent jamais dans `specs/equilibrage/seuils.md`.
- Son nom est affiché partout : dans le texte des commandes, dans l'en-tête du journal, et en bandeau dans la visionneuse (« MOTEUR FACTICE »). Personne ne peut le prendre pour le jeu.
- Après le socle, il reste comme banc d'essai des outils (tests rapides, non-régression). Il n'est jamais livré dans le jeu.

Les deux autres façons de faire, et pourquoi elles sont moins bonnes :

- **Commencer le socle directement avec l'étape 1 du vrai moteur.** Cela mêle les deux hypothèses que le board a voulu séparer.
- **Rejouer un journal écrit à la main, sans rien simuler.** Cela ne prouve ni la graine ni le rejeu à l'identique.

---

## Le journal de match

Ce plan fixe **l'enveloppe** : le format du fichier, son numéro de version, et les champs que tout événement porte. **La liste des événements et leur contenu reviennent à la Conception** (spécification des étapes 1 et 2).

### Le format

- Un fichier texte, encodage UTF-8, **un objet JSON par ligne**. Nom : `match-<graine>.journal.jsonl`.
- Pourquoi ce format : il s'ouvre dans n'importe quel éditeur de texte ; il se lit ligne par ligne sans tout charger ; un fichier coupé reste lisible jusqu'à la coupure ; il se convertit en tableur (doc, chapitre 27) ; il ne dépend d'aucun langage.
- Quatre sortes de lignes, reconnues par leur champ `type` :

| `type` | Combien | Contenu |
|---|---|---|
| `entete` | Une, la première | Voir ci-dessous |
| `trame` | Une par pas de décision, si le moteur fournit des positions | `pas`, la position du ballon (au sol et en hauteur), la position de chaque joueur |
| `evenement` | Autant que le match en produit | Les champs communs ci-dessous, puis les champs propres à l'événement, fixés par la Conception |
| `fin` | Une, la dernière | Le nombre de pas, de trames et d'événements, et l'empreinte du match |

### L'en-tête

| Champ | Contenu |
|---|---|
| `format` | Toujours `journal-de-match` |
| `version_format` | Le numéro de version de l'enveloppe. Aujourd'hui : `1` |
| `moteur` | Le nom (`factice`, `agents`, `zones`) et le numéro de version du moteur |
| `graine` | La graine du match |
| `pas_par_seconde` | Le nombre de pas de décision par seconde (dix, selon le doc, chapitre 7) |
| `terrain` | Longueur et largeur en mètres (105 sur 68, selon le doc) |
| `equipes` | Pour chaque équipe : son nom et ses joueurs avec leur numéro |
| `fournit` | Ce que ce moteur fournit : positions `continues`, `par_zone` ou `aucune` |
| `reglages_tactiques_non_lus` | Les réglages reçus que ce moteur ne lit pas |
| `empreintes` | L'empreinte des réglages du moteur, des équipes, des tactiques et des conditions (pelouse, météo, arbitre) utilisés. Les conditions sont neutres aux étapes 1 et 2 ; leur empreinte est écrite dès le socle pour que le rejeu à l'identique tienne quand elles compteront |

### Les champs communs à tout événement

Le skill `moteur-de-match` les impose : `pas` (le moment), `genre` (la sorte d'événement), `joueur`, `position`, `issue`. Les événements qui ne concernent aucun joueur laissent le champ vide.

### Les conventions

- **Le temps** se compte en pas de décision depuis le coup d'envoi. Entre deux pas, la visionneuse dessine les positions intermédiaires ; elle ne simule rien. Proposition à confirmer par la spécification (point 9 de la liste « À CONFIRMER PAR LA SPÉCIFICATION »).
- **Les positions** sont en mètres, avec le centimètre pour précision. L'origine est le centre du terrain ; le premier nombre suit la longueur, le second la largeur. Le sens d'attaque de chaque équipe, pour chaque période, est écrit dans le journal.
- **L'empreinte du match** est une courte suite de caractères calculée sur tout ce que le moteur a produit, positions comprises, qu'elles soient écrites dans le fichier ou non. Deux matchs identiques ont la même empreinte ; la moindre différence la change. C'est la preuve du rejeu à l'identique, lisible par Raphaël sans ouvrir aucun fichier.
- **Aucune statistique dans le journal.** Le moteur n'écrit pas « 12 tirs » : il écrit douze événements. Les statistiques se calculent à partir du journal, jamais à côté (skill `moteur-de-match`).

### Le numéro de version

- **Ajouter** un genre d'événement ou un champ ne change pas le numéro. Tout lecteur ignore ce qu'il ne connaît pas.
- **Renommer, supprimer ou changer le sens** d'un champ ou d'un genre augmente le numéro.
- Un lecteur qui reçoit un numéro plus grand que celui qu'il connaît s'arrête avec un message clair. Il n'essaie pas de deviner.
- Un journal ancien n'a pas besoin d'être converti : il se refabrique à partir de sa graine avec la version du moteur notée dans son en-tête.

### Le poids

- Avec les positions, un match complet pèse lourd (estimation de l'Architecte : de l'ordre d'une dizaine de mégaoctets ; **non mesuré**). C'est acceptable pour un match qu'on regarde.
- **La simulation en lot n'écrit pas les journaux.** Elle calcule les mesures en mémoire et ne garde, pour chaque match, que sa graine, son empreinte et ses mesures. N'importe quel match du lot se refabrique par sa graine, avec le moteur et le scénario du lot.
- **Conséquence pour `rejouer`.** Revoir un match d'un lot, c'est le cas normal où aucun journal n'est enregistré pour la graine. La commande joue alors le match, écrit son journal, et dit qu'elle n'a rien à quoi le comparer. Ce qu'elle affiche est en maquette dans « Ce que Raphaël verra ».

### Besoins remontés, à confirmer par la Conception

L'équipe Recherche football a signalé deux besoins pour le journal d'événements (transmis par le CEO le 2026-12-10), afin de pouvoir comparer les matchs simulés à ses repères. **Ce plan les note et ne fixe rien** : la liste des événements et leur contenu restent à la Conception.

1. **De quoi situer et qualifier chaque action :**
   - la position de chaque joueur à chaque passe et à chaque tir ;
   - le départ et l'arrivée de chaque passe, donc sa longueur brute ;
   - le lieu et la cause de chaque changement de possession ;
   - le type de chaque duel.
2. **Le temps de jeu effectif**, pour comparer des taux par minute de jeu effectif.

Une seule remarque technique, pour la Conception : les deux premiers points du besoin 1 demandent des positions au mètre. Le moteur de repli ne les donnerait qu'à la zone près (voir le verdict) ; ils relèvent donc du marquage « commun aux deux moteurs » ou « agents seulement ».

---

## Arborescence de jeu/

Tout le code vit dans `jeu/`. Rien d'autre du dépôt n'est du code.

```
jeu/
  LISEZMOI.md              Comment lancer, en dix lignes, pour Raphaël
  simu                     Le lanceur pour Mac et Linux : ./simu <commande>
  simu.cmd                 Le lanceur pour Windows
  (fichiers de projet)     [A] La liste des projets et la version figée de .NET

  src/                     Le code, un dossier par module
    Noyau/
    Donnees/
    Match.Contrat/
    Match.Factice/
    Match.Agents.Etat/
    Match.Agents.Decision/
    Match.Agents.Physique/
    Match.Agents/
    Match.Zones/           Vide tant que le repli n'est pas déclenché
    Mesures/
    Lot/
    Visionneuse/
      modele/              La page HTML modèle et son JavaScript
    Commande/

  tests/                   Les tests automatiques, un dossier par module
    references/            Les graines de référence et leurs empreintes (non-régression)
    situations/            Les situations de test du moteur : terrain réduit, quelques joueurs, une graine

  donnees/                 Les fichiers ouverts, lisibles et modifiables sans toucher au code
    par-defaut.json        Le moteur et le scénario pris quand la commande n'en nomme pas
    reglages/              Les valeurs d'équilibrage, un fichier par moteur
    equipes/               Les effectifs d'essai, écrits à la main
    tactiques/             Les réglages tactiques d'essai
    scenarios/             Qui joue contre qui, avec quelles tactiques, dans un lot
    factice/               Tout ce qui ne sert qu'au moteur factice : ses réglages, ses seuils d'essai, son scénario

  sorties/                 Ce que produisent les commandes. Jamais enregistré dans le dépôt
    matchs/                Les journaux et les pages de visionneuse
    lots/                  Un dossier par lot : le tableau, le détail par match en tableur
```

Les règles de rangement :

- Le code et les commentaires sont en français. Les noms reprennent le vocabulaire du doc de conception.
- **Aucune valeur d'équilibrage dans `src/`.** Elles sont toutes dans `donnees/reglages/`.
- `sorties/` peut être vidé à tout moment sans rien perdre : tout s'y refabrique.
- Les noms d'équipes et de joueurs d'essai suivent le skill `noms-fictifs`. Aucun vrai nom.
- Les spécifications restent dans `specs/`, les rapports dans `qualite/rapports/`, les décisions techniques dans `technique/decisions/`.

---

## Données

Tous les fichiers de données sont du texte en UTF-8, lisibles par un humain. Format par défaut : JSON. Les longues listes que quelqu'un voudra ouvrir dans un tableur (les listes de noms, plus tard) seront en CSV.

Règles communes à tous les fichiers :

- Chaque fichier porte un champ `version_format`.
- **Lecture stricte.** Une clé inconnue, une clé manquante ou une valeur du mauvais type arrête la commande avec un message en français qui nomme le fichier, la clé et ce qui était attendu. Rien n'est deviné, aucune valeur par défaut n'est cachée dans le code.
- Les nombres s'écrivent avec un point, jamais une virgule, quel que soit le réglage de langue de l'ordinateur.

### Réglages d'équilibrage (détaillé)

Un fichier par moteur, dans `jeu/donnees/reglages/`. Chaque valeur porte de quoi être comprise sans lire le code :

```json
{
  "version_format": 1,
  "moteur": "nom du moteur",
  "valeurs": {
    "domaine.nom_de_la_valeur": {
      "valeur": 0,
      "unite": "l'unité, en clair",
      "mecanisme": "ce que cette valeur modifie dans le jeu, en une phrase"
    }
  }
}
```

- Le code demande une valeur par son nom. Si le nom n'existe pas dans le fichier, la commande s'arrête.
- Un développeur qui code un mécanisme ajoute les clés dont il a besoin ; la valeur de départ vient de la spécification. Ensuite, seul l'Équilibreur change les valeurs.
- Cet exemple ne contient volontairement aucune vraie clé : elles viendront de la spécification.

### Tableau des seuils (détaillé)

Voir la section « Réglages, seuils et compteur de cycles ».

### Équipes et tactiques d'essai (enveloppe seulement)

- `jeu/donnees/equipes/` : un fichier par équipe d'essai, avec ses joueurs et leurs qualités. La liste des qualités d'un joueur vient du doc (chapitre 3) et de la spécification ; ce plan ne la fixe pas.
- `jeu/donnees/tactiques/` : un fichier par tactique d'essai. **Le format des réglages tactiques est fixé par la spécification de la Conception** (`design-tactique`). Ce plan impose seulement l'enveloppe (`version_format`, un nom, puis les réglages), et le fait que ce même fichier servira plus tard à l'export et à l'import de tactiques prévus au chapitre 27.
- `jeu/donnees/scenarios/` : un scénario dit quelles équipes jouent et avec quelles tactiques. **Il ne fixe pas les graines : c'est la commande qui les fixe.** `./simu lot --matchs N` joue les graines 1 à N ; avec `--premiere-graine K`, les graines K à K+N−1. Les graines jouées sont écrites en tête du tableau et dans le bloc à recopier dans le compteur de cycles. Deux scénarios qui ne diffèrent que par un réglage, lancés avec la même commande, sont donc joués sur les mêmes graines : c'est ce qui permet de mesurer l'effet de ce réglage.

### Monde et joueurs (principes seulement)

- Un monde se décrit par une graine et par des fichiers ouverts : pays, listes de noms, clubs, compétitions et textes (doc, chapitre 27).
- Même graine, mêmes fichiers, même version du générateur : même monde.
- Le détail des formats sera écrit avec le module Monde, après le verdict.

---

## Réglages, seuils et compteur de cycles

Trois choses différentes, trois endroits, trois gardiens. Aucune n'est tenue par ceux qui écrivent le moteur.

| Quoi | Où | Qui le tient | Qui le lit |
|---|---|---|---|
| **Valeurs de réglage du moteur** | `jeu/donnees/reglages/` | `design-equilibrage` (l'Équilibreur), une valeur à la fois | Le moteur, par le module Données |
| **Réglages tactiques d'essai** | `jeu/donnees/tactiques/` | `design-tactique` pour le format ; les fichiers d'essai sont écrits avec la spécification | Le moteur |
| **Repères du football réel** | `recherche/statistiques/01-reperes-moteur-etapes-1-2.md` | L'équipe Recherche football | L'Équilibreur |
| **Liste des tests décidables**, avec leurs seuils proposés | `specs/equilibrage/01-tests-decidables-etapes-1-2.md` (mission Conception du 2026-12-10, en cours) | L'équipe Conception | L'Équilibreur, la Qualité, Raphaël |
| **Seuils des tests** | `specs/equilibrage/seuils.md` | `design-equilibrage`, à partir des repères et de la liste des tests de la Conception | La commande de lot, directement ; `qualite-simulation` ; Raphaël |
| **Compteur de cycles de correction** | `qualite/cycles-de-correction.md` (proposition) | `qualite-simulation`, équipe Qualité (proposition) | Le CEO, Raphaël, le board |
| **Rapports de simulation** | `qualite/rapports/simulation-AAAA-MM-JJ.md` | `qualite-simulation` | Tous |
| **Résultats de référence** (non-régression) | `jeu/tests/references/` | `qualite-automatisation` | La commande de vérification |
| **Mesures de vitesse** | `technique/performance.md` | `tech-performance` | L'Architecte, le CTO |
| **Seuils d'essai du moteur factice** | `jeu/donnees/factice/` | `tech-outils` | La commande de lot, pendant le socle seulement |

### Les seuils : un seul fichier, lu par l'outil et par Raphaël

`specs/equilibrage/seuils.md` est le fichier que le skill `simulation-en-lot` désigne. Pour qu'il n'existe pas deux versions des seuils, **la commande de lot lit ce fichier lui-même**. Il contient donc un tableau à la forme fixe, que l'outil sait lire et que Raphaël lit aussi :

| Colonne | Contenu |
|---|---|
| `test` | L'identifiant du test |
| `grandeur` | Le nom de la mesure, tel que le module Mesures le connaît |
| `scenario` | Le ou les scénarios sur lesquels on mesure |
| `minimum`, `maximum` | La fourchette acceptée |
| `unite` | L'unité |
| `etape` | L'étape du moteur à partir de laquelle le test compte |
| `source` | D'où vient la fourchette |

Ce que l'outil garantit :

- Une ligne mal formée arrête la commande, avec le numéro de la ligne.
- Une grandeur que le module Mesures ne connaît pas s'affiche « NON MESURÉ » et **ne compte jamais comme verte**.
- L'empreinte du fichier des seuils est affichée avec chaque tableau. Si les seuils changent entre deux lots, cela se voit.
- Ce plan ne fixe **aucune ligne de ce fichier**. Le détail des colonnes sera arrêté avec `design-equilibrage` à la création du fichier, y compris la façon d'écrire un test qui compare deux scénarios (un seul réglage changé, mêmes graines).
- **La seule valeur attendue que ce plan fixe n'est pas dans ce fichier.** C'est le contrôle « anomalies techniques », attendu à zéro (règle 5 du contrat). Il vit dans l'outil : la commande de lot l'affiche sous chaque tableau, quel que soit le moteur. Ce n'est pas un test de football : il ne compte ni dans « N verts sur M », ni dans le compteur de cycles. S'il n'est pas à zéro, c'est un défaut du code, à corriger avant de lire le tableau. Proposition technique, à confirmer avec `qualite-simulation`.
- **Une seule source pour les seuils.** La mission Conception du 2026-12-10 écrit les seuils proposés dans la liste des tests ; l'outil lit `seuils.md`. Les seuils ne doivent pas vivre à deux endroits : une fois `seuils.md` créé, la liste des tests y renvoie au lieu de recopier les fourchettes. À régler entre la Conception et `design-equilibrage` ; ce plan ne le tranche pas.

### Le compteur de cycles

La règle décidée par Raphaël le 2026-12-10 : trois cycles de correction consécutifs sans test vert supplémentaire déclenchent le plan de repli, à chaque étape du moteur.

- **Où :** `qualite/cycles-de-correction.md`, une section par étape du moteur, une ligne par cycle.
- **Qui :** `qualite-simulation`. Pas l'équipe Technique : ceux qui corrigent le moteur ne tiennent pas le compteur qui décide de son sort.
- **Une ligne par cycle :** le numéro du cycle, la date, la version du code, l'empreinte des réglages, l'empreinte des seuils, les graines, le nombre de tests verts sur le total, le meilleur nombre atteint jusque-là, « progrès : oui ou non », le nombre de cycles consécutifs sans progrès, le coût du cycle (garde-fou du board, chiffre fourni par `ops-couts`), et le lien vers le rapport de simulation.
- **Ce que fait l'outil :** à la fin de chaque lot, la commande affiche un bloc « À recopier dans le compteur de cycles » avec ces valeurs. Elle ne tient pas le compteur et ne déclenche rien : c'est une décision, pas un calcul.
- **Ce que l'outil empêche :** on ne peut pas verdir un test en changeant les seuils sans que l'empreinte des seuils change sur la ligne du cycle.
- **Rappel du garde-fou du board :** une correction qui casse autant qu'elle répare compte comme un cycle sans progrès.

Deux points sont des propositions de ce plan et ne sont tranchés nulle part : l'emplacement et le gardien du compteur, et la lecture exacte de « sans test vert supplémentaire » (voir « À VALIDER PAR RAPHAËL » à la fin).

---

## Sauvegardes

Principes seulement. Le format détaillé sera écrit avec le module Sauvegarde, après le verdict, dans une note de décision à part.

1. **Un numéro de version en clair** au début de chaque sauvegarde, avec la version du jeu qui l'a écrite.
2. **Une ancienne sauvegarde est relue par une chaîne de conversions** : de la version 1 à la 2, de la 2 à la 3, et ainsi de suite. Chaque conversion a son test. Une sauvegarde trop ancienne pour être convertie est refusée avec un message clair, jamais chargée à moitié.
3. **Une sauvegarde témoin par version** est gardée dans le dépôt ; chaque nouvelle version doit la charger (skills `non-regression` et `construction-de-version`).
4. **Chaque champ est écrit explicitement.** La sauvegarde ne repose pas sur un mécanisme automatique du langage : changer de version de .NET, ou de langage, ne doit pas rendre les sauvegardes illisibles.
5. **La sauvegarde contient un état, pas du code** : la graine du monde, l'état du monde, l'historique. Elle est compressée (doc, chapitre 28).
6. **Le contenant n'est pas choisi.** Le doc dit « fichiers ou base embarquée ». Les deux seront comparés dans la note de décision.

---

## Hasard

Une graine par monde, une graine par match : même graine, même résultat.

### Les règles

1. **Le jeu a son propre générateur de hasard**, dans le module Noyau. Il n'utilise jamais celui du langage : l'éditeur de .NET écrit lui-même que le sien peut donner des suites différentes d'une version à l'autre [A]. L'algorithme est public, documenté, ne calcule qu'avec des nombres entiers, et il est testé contre ses valeurs de référence publiées. Son choix revient au développeur du Noyau et sera noté ici.
2. **Une graine est un nombre entier** que Raphaël peut taper : `--graine 42`.
3. **Des flux de hasard séparés, nommés.** À partir de la graine du match, le Noyau fabrique un flux pour la décision, un pour la physique, un pour l'arbitre, et d'autres au besoin. Ajouter un tirage dans l'un ne décale pas les autres. Sans cela, la moindre retouche de la décision changerait tous les rebonds du ballon.
4. **La graine d'un match de saison** sera fabriquée à partir de la graine du monde et de l'identité du match (saison, compétition, journée, rencontre). Deux matchs n'ont jamais la même.
5. **Un module de mathématiques unique**, dans le Noyau. Tout sinus, toute racine, toute puissance passe par lui. L'éditeur de .NET écrit que ses fonctions mathématiques peuvent donner des résultats différents selon le système [A] ; le module du Noyau donne le même résultat partout.
6. **Rien d'extérieur n'entre dans un match** : ni l'heure, ni la langue de l'ordinateur, ni l'ordre dans lequel le système range les choses en mémoire, ni le nombre de cœurs de la machine.
7. **Un match se calcule sur un seul fil.** La simulation en lot joue plusieurs matchs en même temps, mais chaque match est seul sur le sien, et les résultats sont rassemblés dans l'ordre des graines. Le tableau est le même sur une machine lente ou rapide.
8. **Une optimisation ne change jamais l'empreinte d'une graine** (skills `moteur-de-match` et `mesure-de-performance`).

### Ce qui identifie un match

Un match est entièrement déterminé par cinq choses, toutes écrites dans l'en-tête de son journal : la graine, le moteur (son nom et sa version), l'empreinte des réglages, l'empreinte des équipes et des tactiques, l'empreinte des conditions (pelouse, météo, arbitre ; neutres aux étapes 1 et 2). Plus tard s'y ajoutera la liste des interventions faites en cours de match, écrite dans le journal elle aussi. Changer une valeur de réglage change le match : c'est voulu.

**La graine seule ne désigne donc pas un match.** Les commandes ne demandent que la graine parce que le reste vient d'une règle par défaut, écrite dans un fichier ouvert et affichée à chaque lancement : voir « Quel moteur, quel scénario : la règle par défaut », dans la section « Lancer et tester ». Deux empreintes ne se comparent qu'à moteur, réglages et scénario identiques.

### Ce qui est promis, et quand

| Promesse | Quand | État |
|---|---|---|
| Rejeu identique sur la même machine | Dès le socle | À prouver par la commande `match` lancée deux fois |
| Rejeu identique après une optimisation | Dès l'étape 1 | Graines de référence dans `jeu/tests/references/` |
| Rejeu identique entre la machine où Claude travaille (Linux) et le Mac de Raphaël | **Dès S3 du socle.** Claude écrit et essaie le code sous Linux, Raphaël le lance sur son Mac : la question se pose au premier match joué | **Non essayé.** Les règles 1, 5 et 6 sont là pour cela. Voir « Deux machines dès le socle » ci-dessous |
| Rejeu identique sous Windows aussi | Avant toute version distribuée : les joueurs s'échangeront des graines de monde (doc, chapitre 27) | **Non essayé.** Aucune machine Windows n'est prévue à ce jour pour l'essayer |

### Deux machines dès le socle

- **Où naissent les références.** Les empreintes de référence de `jeu/tests/references/` sont calculées et enregistrées sur la machine où Claude travaille (Linux), parce que c'est là que le code est écrit et que les tests tournent avant chaque livraison.
- **Quand elles valent.** Une référence ne vaut que lorsque le Mac de Raphaël a retrouvé la même empreinte, caractère pour caractère. `./simu verifier`, lancé sur le Mac, recalcule chaque graine de référence et la compare au fichier.
- **Un seul jeu de références.** Il n'existe jamais une référence par système. Une empreinte qui diffère entre les deux machines est un test rouge : elle arrête le socle à S3. On ne la contourne pas : c'est le cas prévu à la section 9 de la note de décision (calculs sensibles en nombres entiers, ou autre option).
- **Ce que cela suppose.** Le kit .NET doit s'installer là où Claude travaille. Essayé le 2026-12-10 : il s'installe dans la session du cloud, mais l'installation est à refaire à chaque session (tableau « Avant tout code »). Le numéro du kit n'y sera pas le même que sur le Mac (section « Technologies retenues », version figée).

---

## Lancer et tester

**Toutes les commandes `./simu` de cette section sont NON TESTÉES** : aucun code du jeu n'existe. Leur forme exacte et le texte affiché seront confirmés à la livraison du socle, et ce plan sera corrigé s'ils diffèrent. Seules ont été essayées, le 2026-12-10 dans la session du cloud, l'installation du kit et les commandes générales `dotnet --version`, `dotnet new xunit` et `dotnet test`. Le guide d'installation pas à pas est le travail de `ops-poste` (skill `guide-d-installation`, `operations/guides/01-installer-le-necessaire.md`) ; ce plan ne le remplace pas.

### Installer là où Claude travaille, à chaque session du cloud [A]

Pour les développeurs, pas pour Raphaël. Essayé par le CEO le 2026-12-10, sur Ubuntu 24.04 :

```
apt-get install -y dotnet-sdk-10.0
```

```
dotnet --version
```

On doit lire `10.0.115`, ou un numéro plus récent qui commence par `10.0.` (relu par l'Architecte le 2026-12-10 : `10.0.115`).

- Le kit vient du dépôt de paquets d'Ubuntu. Le site de téléchargement de Microsoft (builds.dotnet.microsoft.com) est refusé par le réseau de la session : ne pas chercher à passer par lui.
- L'installation ne survit pas à la session. Elle est à refaire au début de chaque session (une minute), ou à inscrire dans le script de démarrage de l'environnement du projet : à décider par le CEO.
- Tout développeur lance `dotnet --version` avant de coder, et l'écrit dans son rapport.

### Installer sur le Mac de Raphaël, une seule fois [A]

1. Installer le « kit de développement .NET 10 » avec l'installateur officiel pour Mac (version Arm64 pour une puce Apple, x64 pour une puce Intel).
2. Ouvrir l'application Terminal et se placer dans le dossier `jeu/` du dépôt, avec la commande `cd` suivie du chemin du dossier. Si le dépôt est rangé dans le dossier personnel sous le nom `jeu-gestion-foot` :

```
cd ~/jeu-gestion-foot/jeu
```

Si le dépôt est rangé ailleurs, sans connaître son chemin : taper `cd` puis une espace, faire glisser le dossier `jeu` depuis le Finder jusque dans la fenêtre du Terminal (le chemin s'écrit tout seul), puis appuyer sur Entrée.

Pour contrôler qu'on est au bon endroit :

```
ls
```

On doit voir, entre autres, `LISEZMOI.md` et `simu`. L'emplacement du dépôt sur le Mac de Raphaël n'est écrit nulle part : le guide de `ops-poste` donnera la commande exacte.

Rien d'autre à installer. La visionneuse utilise le navigateur déjà présent.

### Les trois commandes de Raphaël

Forme courte, à taper depuis le dossier `jeu/` :

```
./simu match --graine 42
```

```
./simu rejouer --graine 42
```

```
./simu lot --matchs 1000
```

Si la forme courte ne marche pas, la forme longue fait la même chose [A] :

```
dotnet run --project src/Commande -c Release -- match --graine 42
```

La première fois, la commande met un moment à démarrer : elle compile le code. Les fois suivantes, elle part tout de suite.

### Quel moteur, quel scénario : la règle par défaut

Une graine ne suffit pas à désigner un match (section « Hasard ») : il faut aussi un moteur, ses réglages, deux équipes et leurs tactiques. Les commandes ci-dessus ne passent que la graine. Voici d'où vient le reste. **Proposition technique de ce plan, non testée, à confirmer à la livraison du socle.**

- **Un fichier ouvert dit ce qui est pris par défaut** : `jeu/donnees/par-defaut.json`. Il contient deux noms : le moteur par défaut et le scénario par défaut. Aucun des deux n'est caché dans le code.
- **Le moteur** est `factice`, `agents` ou `zones`. Ses réglages sont ceux de son fichier de réglages ; ses seuils sont ceux qui vont avec lui (seuils d'essai pour le factice, `specs/equilibrage/seuils.md` pour les autres).
- **Le scénario** est un fichier de `jeu/donnees/scenarios/` (ou de `jeu/donnees/factice/` pour le moteur factice). Il fournit les équipes et les tactiques.
- **Ce que vaut le fichier, et qui le change.** Pendant le socle : moteur `factice`, avec son scénario. À la livraison de l'étape 1.4 (premier match complet) : moteur `agents`, avec le scénario de base que la spécification désignera. Ce changement est fait par le développeur qui livre, et il est écrit dans son rapport. Le moteur factice reste appelable par son nom.
- **Pour changer, le temps d'une commande**, deux options, valables pour `match`, `rejouer` et `lot` :

```
./simu match --graine 42 --moteur factice
```

```
./simu lot --matchs 1000 --scenario <nom du scénario>
```

- **Pour changer durablement** : ouvrir `jeu/donnees/par-defaut.json` dans un éditeur de texte et y remplacer un nom.
- **Rien n'est choisi en silence.** Chaque commande affiche le moteur et le scénario utilisés, et dit s'ils viennent du fichier par défaut ou d'une option. Un nom inconnu arrête la commande, avec la liste des noms possibles.
- **Revoir un match d'un lot** demande le même moteur et le même scénario que le lot. Le lot affiche donc la commande `rejouer` complète, options comprises quand il en a reçu.
- **Si le journal enregistré vient d'un autre moteur ou d'un autre scénario** que ceux demandés, `rejouer` le dit en clair (« ce n'est pas le même match ») au lieu d'afficher « Identique : NON ».

### Ce que Raphaël verra

Les affichages ci-dessous sont des **maquettes**. Les points de suspension remplacent des valeurs que personne ne connaît encore.

**1. Jouer un match.** `./simu match --graine 42`

```
Moteur    : factice, version …      (par défaut ; ce n'est pas encore du football)
Scénario  : …                       (par défaut)
Graine    : 42
Équipes   : … (ronds) contre … (carrés)
Match joué : … pas simulés, … événements.
Empreinte : ….….….
Journal écrit dans : sorties/matchs/match-42.journal.jsonl
```

À vérifier : relancer la même commande donne **la même ligne « Empreinte », caractère pour caractère**. Avec `--graine 43`, l'empreinte est différente.

**2. Rejouer un match par sa graine, en pastilles.** `./simu rejouer --graine 42`

Premier cas : un journal est déjà enregistré pour cette graine, parce que `./simu match --graine 42` a été lancé avant.

```
Moteur    : factice, version …      (par défaut)
Scénario  : …                       (par défaut)
Match rejoué à partir de la graine 42.
Identique au journal enregistré : OUI
Page écrite dans : sorties/matchs/match-42.html
Ouverture dans le navigateur…
```

Second cas : aucun journal n'est enregistré pour cette graine. C'est le cas normal pour un match d'un lot (le lot n'écrit pas les journaux), ou après que `sorties/` a été vidé.

```
Moteur    : factice, version …      (par défaut)
Scénario  : …                       (par défaut)
Match rejoué à partir de la graine 42.
Aucun journal enregistré pour cette graine : rien à comparer.
Le match vient d'être joué. Journal écrit dans : sorties/matchs/match-42.journal.jsonl
Empreinte : ….….….
Page écrite dans : sorties/matchs/match-42.html
Ouverture dans le navigateur…
```

Dans ce second cas, la commande ne dit ni « OUI » ni « NON » : elle n'a rien comparé. Pour un match d'un lot, l'empreinte affichée doit être celle de la ligne de cette graine dans le fichier du lot (`sorties/lots/…/matchs.csv`), tant que ce dossier existe. Relancer `rejouer` ensuite donne le premier cas.

Puis une page s'ouvre dans le navigateur. On y voit : un terrain vert avec ses lignes ; onze ronds d'une couleur et onze carrés d'une autre, avec leur numéro ; un ballon ; une horloge ; des boutons lecture, pause et vitesse ; une barre pour se déplacer dans le match ; la liste des événements, sur laquelle on clique pour aller à un moment ; et, pendant le socle, un bandeau « MOTEUR FACTICE ». Les équipes se distinguent par la forme et par la couleur : c'est une condition posée au board par le Directeur artistique (`chef-direction-artistique`), pas une ligne de la synthèse du board. Aucun soin graphique : c'est un outil de diagnostic.

**3. Lancer 1 000 matchs.** `./simu lot --matchs 1000`

```
Lot : 1000 matchs, graines 1 à 1000, moteur factice version … (par défaut), scénario … (par défaut)
Seuils lus dans : donnees/factice/seuils-d-essai.md      (empreinte …)
Avancement : 1000 / 1000

Test   Grandeur                  Mesuré    Attendu         Verdict
…      …                         …         de … à …        VERT
…      …                         …         de … à …        ROUGE
…      …                         …         de … à …        VERT

2 verts sur 3. 1 rouge.
Contrôle du code (hors compte) : anomalies techniques 0, attendu 0. CORRECT
Pour voir un match du lot : ./simu rejouer --graine <numéro>
Détail par match (tableur) : sorties/lots/…/matchs.csv

À recopier dans le compteur de cycles :
  …
```

Les graines sont fixées par la commande, pas par le scénario : de 1 à 1000 ici ; avec `--premiere-graine 2001`, de 2001 à 3000 (section « Données »). Les mots VERT et ROUGE sont toujours écrits en toutes lettres, en plus de la couleur. La ligne « Contrôle du code » n'est pas un test : elle ne compte pas dans « 2 verts sur 3 ». Si elle affiche autre chose que zéro, elle dit « DÉFAUT » et le tableau n'est pas à lire. Pendant le socle, les seuils sont ceux du moteur factice. À partir de l'étape 1, la même commande lit `specs/equilibrage/seuils.md`.

À vérifier pendant le socle : ouvrir le fichier de réglages du moteur factice dans un éditeur de texte, changer une valeur, relancer. Une ligne du tableau doit changer, et peut passer de VERT à ROUGE. Remettre la valeur d'origine redonne exactement le premier tableau.

### Les autres commandes prévues

| Commande | Ce qu'elle fait | Pour qui |
|---|---|---|
| `./simu verifier` | Lance tous les tests automatiques et affiche le nombre de tests réussis et échoués | Raphaël, la Qualité, tout développeur avant de rendre |
| `./simu aide` | Affiche la liste des commandes, en français | Raphaël |
| `./simu situation <nom> --graine N` | Joue une situation de test du moteur (terrain réduit, quelques joueurs) et l'ouvre en pastilles. À partir de l'étape 1 | Raphaël, `qualite-realisme` |

Si une commande affiche autre chose que prévu : copier le message et le donner au CEO (skill `code-verifiable`).

---

## Ordre de construction

Chaque étape se termine par quelque chose que Raphaël lance et constate. On ne commence pas une étape avant que la précédente soit constatée.

### Avant tout code

L'ordre décidé par le board et validé par Raphaël le 2026-12-10 est en série : **les préalables, puis le socle, puis les étapes 1 et 2** (`memoire/questions-tranchees.md` ; synthèse du board, sections 3 et 6). Tous les préalables ci-dessous précèdent donc le socle, y compris ceux qui ne servent qu'au moteur.

| Préalable | Qui | État au 2026-12-10 |
|---|---|---|
| Le choix des technologies validé par Raphaël | Raphaël | **Fait le 2026-12-10 : option A.** Godot reste à confirmer plus tard, après un essai de raccordement ; ce n'est pas un préalable du socle |
| Ce plan relu par le CTO et contrôlé par la Qualité | `chef-cto`, équipe Qualité | Relu par le CTO. Contrôlé par la Qualité le 2026-12-10 : contenu à reprendre, sources non vérifiables pour six liens sur huit. La reprise est cette version 0.3 ; elle n'a pas été recontrôlée |
| La fiche de repères du football réel | Équipe Recherche football | Livrée et reprise une fois (`recherche/statistiques/01-reperes-moteur-etapes-1-2.md`). Des points attendent Raphaël (`memoire/questions-ouvertes.md`) |
| La liste des tests décidables aux étapes 1 et 2, avec leurs seuils proposés | Équipe Conception, avec la Recherche football | Mission lancée le 2026-12-10 (`specs/equilibrage/01-tests-decidables-etapes-1-2.md`). **Moins de cinq tests : retour au board, rien ne se code** |
| La spécification des étapes 1 et 2 | Équipe Conception | Mission lancée le 2026-12-10 (`specs/moteur-de-match/01-etapes-1-2.md`) |
| Le guide d'installation | `ops-poste` | Mission lancée le 2026-12-10 (`operations/guides/01-installer-le-necessaire.md`) |
| Le kit de développement .NET 10 s'installe et se lance là où Claude travaille (Linux) [A] | Le CEO a fait l'essai. Ensuite : chaque développeur, à chaque session | **Essayé le 2026-12-10 par le CEO dans la session du cloud (Ubuntu 24.04) : cela marche.** `apt-get install -y dotnet-sdk-10.0` installe le kit 10.0.115 depuis le dépôt de paquets d'Ubuntu ; un programme d'essai à graine fixe a donné deux fois la même suite ; `dotnet new xunit` puis `dotnet test` passent (1 test réussi, les paquets de test se sont téléchargés). Relu par l'Architecte le même jour : `dotnet --version` affiche `10.0.115`. **Deux limites constatées :** le site de téléchargement de Microsoft (builds.dotnet.microsoft.com) est refusé par le réseau de la session, seul le paquet d'Ubuntu passe ; l'installation ne survit pas à la session, elle est à refaire à chaque nouvelle session (une minute) ou à inscrire dans le script de démarrage de l'environnement (à décider par le CEO). **Pas essayé :** aucun code du jeu, aucune commande `./simu`, rien sur le Mac, aucune comparaison d'empreinte entre deux machines |

Sur les seuils : le garde-fou du board cite aussi « les seuils dans `specs/equilibrage/` » parmi ce qui précède tout code. Ce plan les compte avec la liste des tests, qui porte les seuils proposés. Le fichier `specs/equilibrage/seuils.md`, lu par l'outil, en sera tiré par `design-equilibrage`. Doit-il exister lui aussi avant le socle, ou seulement avant l'étape 1 du moteur (le socle n'utilise que les seuils d'essai du moteur factice) ? La décision enregistrée ne le dit pas : à trancher par le CEO. D'ici là, la lecture stricte s'applique : avant le socle.

### Le socle

Le socle commence quand tous les préalables du tableau ci-dessus sont constatés, pas avant. Qu'il ne contienne pas de football n'y change rien : c'est l'ordre décidé. L'idée de le coder en même temps que les derniers préalables n'est pas dans ce plan ; elle est posée comme une question à Raphaël (« À VALIDER PAR RAPHAËL », point 5).

| Étape | Ce qui est construit | Ce que Raphaël lance et constate |
|---|---|---|
| S1 | Le squelette de `jeu/`, le lanceur `simu`, la commande `verifier` | `./simu verifier` affiche que les tests passent. Cela prouve que l'installation marche |
| S2 | Le Noyau : hasard à graine, flux nommés, mathématiques, empreintes | `./simu verifier` : les tests du hasard passent, dont « même graine, même suite » |
| S3 | Match.Contrat, le journal, le module Données, le moteur factice, les premières empreintes de référence dans `jeu/tests/references/` (créées sous Linux, là où Claude travaille) | `./simu match --graine 42` deux fois : même empreinte. Une autre graine : autre empreinte. **Comparaison entre les deux machines :** le rapport de livraison donne l'empreinte de la graine 42 obtenue sous Linux ; Raphaël doit lire exactement la même sur son Mac. Puis `./simu verifier` sur le Mac : les empreintes de référence sont retrouvées. Si elles diffèrent, S3 n'est pas constatée |
| S4 | La Visionneuse | `./simu rejouer --graine 42` : la page s'ouvre, les pastilles bougent, le bandeau « MOTEUR FACTICE » est là |
| S5 | Les Mesures, le Lot, la lecture du tableau des seuils | `./simu lot --matchs 1000` : le tableau vert ou rouge. Une valeur changée dans les réglages fait changer une ligne |
| S6 | Rien de neuf : la validation | Raphaël refait seul S1 à S5 avec le guide et une fiche de test (`qualite-testeur`). S'il n'y arrive pas, on corrige la chaîne, pas le moteur (garde-fou du board) |

### L'étape 1 du moteur : placement par photos interpolées, passes et tirs

Elle a besoin de la spécification, de la liste des tests et de `specs/equilibrage/seuils.md`. Le gardien provisoire en fait partie (décision du 2026-12-10) ; ses règles sont à spécifier par la Conception. Proposition technique, à confirmer par la spécification : c'est un joueur comme les autres, avec un geste qui lui est réservé.

| Ordre | Ce qui est construit | Ce que cela permet de vérifier |
|---|---|---|
| 1.1 | Match.Agents.État et la liste d'actions | Les tests du contrat : une action impossible est refusée et comptée |
| 1.2 | La Physique minimale : déplacements, ballon | Une situation de test : un joueur, un ballon, une graine, en pastilles |
| 1.3 | La Décision : placement sans ballon | Une situation de test par comportement. Même graine, réglage changé : placement différent |
| 1.4 | Les passes, les contrôles, puis les tirs et le gardien provisoire | Idem. Un premier match complet en pastilles |
| 1.5 | Les mesures de l'étape 1 dans le module Mesures | `./simu lot --matchs 1000` sur les vrais seuils. Première mesure de vitesse dans `technique/performance.md` |
| 1.6 | Les cycles de correction | Le compteur de cycles. Trois cycles consécutifs sans progrès : plan de repli |

### L'étape 2 du moteur : duels et défense

Elle ajoute les gestes `DRIBBLER`, `TACLER` et `DISPUTER_DE_LA_TETE`, les motifs de déplacement défensifs, et leurs mesures. Même méthode : une situation de test par comportement, puis le lot, puis les cycles.

À la fin de l'étape 2 : le verdict. Soit les étapes 3 à 7 du moteur à agents, soit le module Match.Zones. Dans les deux cas restent : le Noyau, les Données, le contrat, l'enveloppe du journal, les commandes, le Lot et le tableau. En cas de repli, tout le socle ne reste pas (voir le verdict) : la Visionneuse est réécrite pour montrer des zones, et les mesures tirées des positions sont perdues, avec les tests qui s'appuyaient sur elles.

### Après le verdict (ordre seulement)

1. L'essai de raccordement dans le moteur d'interface (une bibliothèque de simulation minuscule chargée dans un écran vide), puis la confirmation ou non de Godot par Raphaël.
2. Mise à jour de ce plan pour le Monde, le CalculRapide, la Saison et la Sauvegarde.
3. La suite de l'ordre de construction du doc (chapitre 28).

---

## Coût

**Coût mensuel nouveau : zéro.**

- Tous les outils retenus sont gratuits, usage commercial compris (liens dans la note de décision). Pour .NET, la Qualité l'a relu et confirmé. Pour Godot, l'Architecte l'a lu le 2026-12-10, mais la Qualité n'a pas pu le relire : **non vérifié par un second lecteur.** Godot n'est pas arrêté et ne sert pas avant le verdict.
- Aucun service en ligne, aucun abonnement, aucun serveur. Les simulations en lot tournent sur le Mac de Raphaël.
- Ce plan n'ajoute rien au coût des missions elles-mêmes, qui est suivi par `ops-couts`.

Non couvert ici, et **non vérifié** : les frais de distribution d'un jeu (signature des versions, plateformes de vente). Ils ne viennent pas de ce plan et relèvent de l'équipe Business.

---

## À VALIDER PAR RAPHAËL

En mots simples.

**Déjà décidé, pour mémoire.** Le choix des technologies : tu as validé l'option A le 2026-12-10. Tu installeras un seul programme gratuit (le kit de développement .NET 10, de Microsoft), tu taperas trois commandes courtes dans le Terminal, et tu verras du texte, une page de ton navigateur avec vingt-deux pastilles, et un tableau VERT ou ROUGE. Godot, pour les vrais écrans, n'est pas décidé : il te sera soumis plus tard, après un essai de raccordement.

**Ce qui reste à valider :**

1. **Le moteur factice.** Avant le vrai moteur, le socle joue un « faux match » : vingt-deux pastilles qui bougent sans aucune logique de football, uniquement pour vérifier que les trois commandes marchent sur ton Mac. La page affichera « MOTEUR FACTICE ». D'accord pour valider le socle ainsi ?
2. **Le compteur de cycles.** Proposition : il est tenu dans `qualite/cycles-de-correction.md` par l'équipe Qualité, pas par ceux qui écrivent le moteur. D'accord ?
3. **Ce que veut dire « sans test vert supplémentaire ».** Proposition : un cycle compte comme un progrès seulement s'il bat le meilleur nombre de tests verts jamais atteint à cette étape. Exemple : 5 verts, puis 4, puis 5, cela fait deux cycles sans progrès, parce que 5 avait déjà été atteint. C'est la formulation du Head of Common Sense au board ; ta décision ne précise pas ce point. Le contrôle « anomalies techniques », qui vérifie le code et pas le football, ne compterait pas parmi ces tests.
4. **Le repli garde la même porte, pas les mêmes positions.** Le board voulait que le moteur à vingt-deux agents et le moteur de repli aient la même interface, pour que rien ne soit à refaire si l'on bascule de l'un à l'autre. Ce plan ne le tient qu'en partie, et il ne prouve pas que l'interface est « exactement » la même. Si le repli est déclenché, voici ce que cela coûte :
   - la page aux vingt-deux pastilles est à refaire : elle montrerait des zones du terrain, plus des joueurs qui bougent ;
   - les mesures qui viennent de la position des joueurs sont perdues (hauteur du bloc, compacité, distances parcourues), avec les tests qui s'appuient sur elles ;
   - tout le reste est gardé : les trois commandes, le tableau VERT ou ROUGE, les seuils, les fichiers de réglages.

   Deux choix : l'accepter tel quel, ou le repasser au board (`/board`), puisque sa synthèse comptait sur une interface identique.
5. **Coder le socle en même temps que les derniers préalables ? Proposition, non appliquée.** Le plan suit l'ordre que tu as validé : tous les préalables d'abord (repères, liste des tests, spécification, guide), le socle ensuite. Remarque de l'Architecte : le socle ne contient pas de football, et il pourrait techniquement se coder pendant que ces documents se terminent. Ce que cela ferait gagner : du temps seulement, et la durée n'est pas un critère. Ce que cela risquerait : avoir codé avant de savoir si la liste compte au moins cinq tests, alors que le board a prévu d'y revenir dans ce cas. Avis de l'Architecte : garder l'ordre décidé. Rien ne change sans ton accord.
6. **Ton Mac.** Pour confirmer que l'installation marchera : ta version de macOS et le type de puce (menu Pomme, « À propos de ce Mac »). Deux pages officielles lues par l'Architecte ne donnent pas la même liste pour .NET 10 (macOS 27, 26 et 15 pour l'une ; 26, 15 et 14 pour l'autre, plus ancienne) ; macOS 15 et 26 sont sur les deux. La Qualité n'a pu relire aucune des deux pages.
7. **Les sources que la Qualité n'a pas pu relire.** Six liens sur huit lui ont été refusés par le réseau de sa session, dont tous ceux sur Godot et sur Rust. Tu peux les ouvrir toi-même (la liste, avec ce qu'on doit y lire, est à la fin de `qualite/rapports/2026-12-10-verification-plan-technique.md`), ou autoriser ces sites dans les réglages du projet.

---

## Tenue de ce plan

- Ce plan se met à jour quand la réalité change : un plan faux est pire que pas de plan (skill `plan-technique`).
- Mise à jour faite à la validation du choix : version 0.3, « provisoire » retiré. Mises à jour encore prévues : à la livraison du socle (commandes réelles à la place des maquettes) ; à la spécification des étapes 1 et 2 (liste d'actions confirmée) ; après le verdict (Monde, Saison, Sauvegarde, Interface).
- Chaque changement important laisse une note dans `technique/decisions/`.
