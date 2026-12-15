# Plan technique

**Choix validé.** Raphaël a validé l'option A le 2026-12-10 (`memoire/questions-tranchees.md`, première ligne ; note `technique/decisions/2026-12-10-choix-des-technologies.md`) : la simulation en C# sur .NET 10, la visionneuse du match en page HTML. **Godot, pour les vrais écrans, n'est pas arrêté :** il reste à confirmer plus tard, après un essai de raccordement.

**Le socle est construit et validé** par Raphaël sur son Mac le 2026-12-10 (`qualite/fiches-de-test/2026-12-10-socle.md`). Le prochain code est l'étape 1 du moteur, découpée en tâches dans « Ordre de construction ».

- Version du plan : **0.4, du 2026-12-10**, par `tech-architecte`. Retouches ciblées de la 0.3 d'après la liste « 4. Plan 0.4 » de la relecture du socle par le CTO (`memoire/seances/2026-12-10-socle/chef-cto.md`) : ce que le socle a établi est reporté (nouvelle section « Ce que le socle a établi ») ; les demandes 1 à 17 de la spécification reçoivent leur réponse (section « Réponses aux demandes de la spécification ») ; le journal reçoit un plafond de poids et le ménage de `sorties/` ; l'étape 1 est découpée en tâches. Historique en fin de document.
- Détaillé pour le socle et pour les étapes 1 et 2 du moteur de match. Pour le monde et les sauvegardes : les principes seulement.
- Ce plan ne fixe aucune règle du moteur (c'est la Conception, `specs/moteur-de-match/01-etapes-1-2.md`) et aucun seuil de football (c'est la Recherche football et l'Équilibreur). Un seul chiffre attendu y est écrit : zéro « anomalie technique », qui est un contrôle du code, pas un seuil de jeu.
- **Faits constatés au 2026-12-10** : 266 tests réussis ; empreintes identiques entre Linux (kit 10.0.115) et le Mac de Raphaël (puce Apple, kit 10.0.405) ; graine 42 du moteur factice = `2bc9.97be.63b1` ; lot de 1 000 matchs factices en 32 s sur 8 cœurs (Mac), 1 min 25 s sur 4 cœurs (Linux). Raphaël a tranché : **les nombres s'affichent avec un point** (`993.66`), à l'écran comme dans les fichiers.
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
| Tests automatiques | **xunit 2.9.3**, xunit.runner.visualstudio 3.1.4, Microsoft.NET.Test.Sdk 17.14.1, versions exactes, lancés par `./simu verifier`. Un seul projet de tests (`jeu/tests/Tests.csproj`), un dossier par module. Téléchargés au premier lancement ; **constaté sur le Mac** le 2026-12-10 | — | Rien à installer à la main | Les paquets de test ne se téléchargent plus |
| Lecture et écriture des fichiers | `System.Text.Json`, bibliothèque standard. **Constaté** dans le socle | — | Aucune dépendance | — |

**Règle de dépendance.** La bibliothèque de simulation n'utilise aucune bibliothèque extérieure. Toute exception passe par une note dans `technique/decisions/`. Moins il y a de pièces venues d'ailleurs, moins il y a de choses qui cassent sans qu'on y ait touché.

**Règle de dépendance, précision.** La bibliothèque de tests est une pièce extérieure, mais elle ne sert qu'aux tests : elle n'entre ni dans la simulation ni dans le jeu livré.

**Version figée [A].** La version de .NET est inscrite dans le dépôt, et on n'en change que par une note de décision. Trois précisions :

- **Ce qui est écrit.** `jeu/global.json` : `"version": "10.0.100"`, `"rollForward": "latestFeature"`, `"allowPrerelease": false` ; `jeu/Directory.Build.props` : `net10.0`. Tout kit 10.0.x à partir de 10.0.100 convient. Un kit qui ne convient pas est refusé par le lanceur avec un message en français.
- **Deux kits différents, mêmes empreintes : constaté.** Linux 10.0.115 et Mac 10.0.405 donnent les mêmes empreintes, au caractère près (validation du socle, 2026-12-10).
- **Fin de support de .NET 10 : le 14 novembre 2028.** La durée du projet n'est pas bornée : un passage à la version à support long suivante aura lieu en cours de route. Il se fera par une note de décision, et les graines de référence diront si une empreinte change.

---

## Modules

Chaque module est un projet séparé [A]. Le compilateur refuse qu'un module en appelle un autre qui n'est pas dans sa colonne « Dépend de » : la règle « la simulation ne dépend jamais de l'affichage » n'est pas une consigne, c'est une impossibilité technique. Un test automatique vérifie en plus le tableau ci-dessous.

### Les modules du socle et des étapes 1 et 2

| Module | Rôle | Dépend de | Écrit par (proposition, au choix du CTO) |
|---|---|---|---|
| **Noyau** | Le hasard à graine et ses flux nommés, la loi normale coupée (étape 1), les fonctions mathématiques identiques partout, la géométrie du terrain, le calcul des empreintes, **l'arbre de valeurs (`Valeur`) et la lecture du JSON**, partagés par Données et Match.Contrat (constaté dans le socle) | rien | `tech-dev-simulation` |
| **Données** | Lire et contrôler les fichiers ouverts (réglages, équipes, tactiques, scénarios, situations, tableau des seuils). Messages d'erreur en français, qui nomment le fichier et la ligne. **Le lecteur du tableau des seuils y revient** (il est aujourd'hui dans Lot : tâche 1.0b) | Noyau | `tech-dev-simulation` ; lecteur des seuils : `tech-outils` |
| **Match.Contrat** | L'interface unique du moteur : l'entrée d'un match, le journal de match, son écriture et sa lecture | Noyau | `tech-architecte` définit (ce plan), `tech-dev-simulation` écrit |
| **Match.Factice** | Le moteur factice du socle (voir plus bas) | Noyau, Match.Contrat | `tech-dev-simulation` |
| **Match.Agents.État** | L'état d'un match (terrain, vingt-deux joueurs, ballon) et la liste d'actions | Noyau, Match.Contrat | `tech-moteur-physique`, liste d'actions fixée par ce plan |
| **Match.Agents.Décision** | Ce que chaque joueur perçoit, décide et tente | Noyau, Match.Agents.État | `tech-moteur-ia` |
| **Match.Agents.Physique** | Ce qui se passe réellement : déplacements, ballon, duels, arbitre ; écriture des événements | Noyau, Match.Agents.État, Match.Contrat | `tech-moteur-physique` |
| **Match.Agents** | La boucle du match : à chaque pas, décision, puis les impositions d'une situation de test s'il y en a une, puis physique. Rien d'autre | les trois modules Agents, Match.Contrat | `tech-moteur-physique` |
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
| `conditions` | **Le terrain** (longueur et largeur, en centimètres entiers), puis pelouse, météo, arbitre, neutres aux étapes 1 et 2 | Le scénario, ou la situation de test ; plus tard le monde |
| `reglages_moteur` | Les valeurs d'équilibrage de ce moteur, **dont le nombre de pas par seconde** | `jeu/donnees/reglages/` (ou `donnees/factice/`), lues par le module Données |
| `interventions` | La liste datée des changements faits en cours de match (changement tactique, remplacement). Vide aux étapes 1 et 2 | Plus tard : l'entraîneur, pendant le match |
| `options` | Écrire ou non les positions dans le fichier du journal (`--sans-positions`). **Une option ne change jamais le déroulement du match** | La commande |
| `depart` | **Ajouté en 0.4 (demande 4).** Rien pour un match ; pour une situation de test, tout ce qu'elle impose (voir « Les situations de test », plus bas). Le moteur factice refuse un `depart` rempli, avec un message | Le fichier de la situation, lu par Données |

**Les déclarations d'un moteur** (`IMoteurDeMatch`, `jeu/src/Match.Contrat/Moteur.cs`, constaté) : `Nom`, `Version`, `ReglagesDemandes` (les clés de réglage qu'il exige : Données refuse le fichier s'il en manque une), `ReglagesTactiquesLus`, `ReglagesTactiquesConnusNonLus` (Données lit donc strictement une tactique sans connaître aucun moteur), et `Jouer(entrée)`, qui rend l'en-tête, les trames et les événements. **La porte unique est `JournalDuMatch.Jouer(moteur, entrée)`** : elle rend les lignes une à une, sans garder le journal en mémoire, et ajoute elle-même la ligne de fin. Un moteur n'écrit jamais la ligne de fin.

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
| `motif` | Pourquoi il se déplace. Liste fermée, tenue par la spécification (R87) : à l'étape 1 `placement`, `demarquage`, `reception`, `interception`, `ballon_libre`, `remise`, `gardien`, `conduite`, `temporisation` ; à l'étape 2 en plus `cadrage`, `coupe_ligne`, `pressing`, `alignement`, `marquage`, `couverture`, `elimine`. Écrit dans la trame (demande 3). Il ne change rien à la physique |
| `sans_freinage` | Option, fausse par défaut, **ajoutée à la tâche 1.4a** (`Deplacement.SansFreinage`, `src/Match.Agents.Etat/ListeDActions.cs`). Vraie : le joueur ne prépare pas son arrêt. Sa vitesse voulue est le plus petit de (allure × vitesse maximale) et de (distance à la cible / 0,1 s) ; le reste de R8 s'applique. Il arrive lancé et peut dépasser sa cible (de 34 cm dans le test `R8_CourseSansFreinage`). Elle est faite pour rejoindre un ballon, jamais une cible fixe, sur laquelle le joueur oscillerait. Seule la course au ballon (R57) l'écrit aujourd'hui, et c'est la Physique qui l'écrit. Fausse, rien ne change : tout déplacement d'avant la tâche 1.4a garde son freinage. Elle n'est pas écrite dans la trame |

**`regard` est retiré des étapes 1 et 2 (demande 7)** : l'orientation du joueur n'existe pas avant l'étape 3 (spécification, point 8). Il sera ajouté à l'étape 3, sans rien modifier d'autre (règle 6 ci-dessous). Un champ écrit sans effet alourdirait chaque trame et ferait croire qu'il sert.

**2. Un geste (au plus un).** Liste **confirmée par la spécification** (R87, et réponses aux dix points « À CONFIRMER » de la 0.3, section « Demandes à la Technique ») :

| Geste | Qui peut le tenter | Ce qu'il précise (R87) | Étape |
|---|---|---|---|
| `PASSER` | Le porteur | Le point visé, le partenaire visé, la trajectoire (`sol` ou `lobee`), la vitesse de départ voulue en m/s (R52) ou la vitesse horizontale (R53). La passe « dans la course » vise devant le partenaire, d'après sa seule vitesse actuelle (R37) | 1 |
| `TIRER` | Le porteur | Le point visé dans le but (y, h), la vitesse voulue en m/s (R54) | 1 |
| `CONDUIRE` | Le porteur | La direction (R44) | 1 |
| `TEMPORISER` | Le porteur | Rien : il garde le ballon | 1 |
| `DEGAGER` | Le porteur | La direction | 1 |
| `CENTRER` | Le porteur | Le point Z (R43) | 1 |
| `CONTROLER` | Tout joueur qui a le ballon à sa portée | Rien à ces étapes. Sert pour recevoir comme pour intercepter ; l'événement `controle` les distingue par `nature` | 1 |
| `ARRETER` | Le gardien provisoire | Le point `franchit` | 1 |
| `DRIBBLER` | Le porteur | L'adversaire visé | 2 |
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

**Les dix points « À CONFIRMER PAR LA SPÉCIFICATION » de la 0.3 sont confirmés** par la spécification (section « Demandes à la Technique », tableau des réponses), avec ses retraits et précisions, reportés ci-dessus. Point 9 : la physique calcule dix pas par seconde ; les contacts du ballon se calculent sur le segment parcouru pendant le pas (R10) ; la visionneuse dessine l'entre-deux et ne simule rien. Accepté par ce plan, **à confirmer par le CTO** à sa relecture. Point 10 : le gardien provisoire a la même physique de déplacement (R8), une cible venue d'une règle à lui (R68), des valeurs fixes (R73), et ne peut pas être taclé (R71).

**Pas de 0,1 s confirmé par le CTO (relecture du 2026-12-10)** : `pas_par_seconde` vaut 10, n'est pas une valeur d'équilibrage (la changer change toutes les empreintes), et la durée du pas est un nombre fixe exact. **Corrigé le 2026-12-10 d'après le code de la tâche 1.4a** (`LeBallonJoue.cs`, l. 571 ; accepté par le CTO à sa relecture de 1.4a) : le contact se calcule sur le segment parcouru par le ballon pendant le pas, les joueurs étant à leur place d'après l'opération 4 du pas (texte de R1). La version précédente de ce plan disait « tous deux en mouvement pendant le pas » : c'était faux.

**Ce que la Décision voit de ce que la Physique retient (ajout du 2026-12-10, avant la tâche 1.4c).** Constat dans le code des tâches 1.4a et 1.4b : la Physique garde pour elle, en champs privés de `PhysiqueDuPas` (`LeBallonJoue.cs`, l. 128 à 149), des faits dont la décision du porteur a besoin. La photo de l'instant (`PhotoDeLInstant.cs`) ne porte que le pas, le terrain, les joueurs, le ballon (état, porteur, position, vitesse) et l'équipe en possession. La règle :

- ces faits vivent **dans l'état du match** (`Match.Agents.État`), en un seul exemplaire ; la Physique n'en garde pas de copie privée ;
- **seule la Physique les écrit** (et la mise en place, au départ) ; la photo les recopie, en lecture seule ; la Décision ne les lit que par la photo (règle 2 du contrat) ;
- ils n'entrent ni dans la trame ni dans le journal : les rendre visibles ne change aucune empreinte.

| Fait à rendre visible | Où il est aujourd'hui | Règles qui le lisent |
|---|---|---|
| Le sens d'attaque de chaque équipe et le numéro de la période | Privés (`_sensDeA`, `_periode`). La Décision reçoit un sens fixe à sa construction (`EquipeDeDecision.Sens`) : faux dès la seconde période | R5, et toute règle écrite en u et v |
| La période est finie | Public sur la Physique (`PeriodeFinie`), absent de la photo | R18 : aucune ligne `phase` au ballon mort de fin de période |
| La remise attendue pendant un ballon mort : sorte, équipe, lieu, tireur désigné, pas du ballon mort | Privé (`_attente`) | R18, R19, R29, R66 |
| La remise à jouer, quand le tireur tient le ballon : sorte et tireur | Privés (`_remiseAJouer`, `_tireurDeLaRemise`) | R50, R67, R71 (six mètres) |
| La frappe en cours : genre (passe, centre, dégagement, tir), frappeur, pas de la frappe, partenaire visé, point visé, trajectoire. Un tir en vol est une frappe en cours de genre `tir` | Privé (`_frappe`) | Le placement pendant le vol (R21 à R29), R68 |
| L'obtention du ballon par le porteur : à quel pas, à quel endroit | Retenu nulle part sous cette forme | R31 (`controle.delai`, cible de la temporisation), R71 (`gardien_provisoire.delai_relance`) |

Ce qui ne change pas : la course au ballon et la tentative de contrôle (R57, R58) restent dans la Physique, qui remplace le déplacement d'un joueur qui décide ; elle donne aussi `ARRETER` au gardien provisoire. La Décision n'écrit donc pas les motifs `reception`, `interception`, `ballon_libre` ni `remise`, bien que R87 les lui attribue : la Conception récrit R57 et R87 (reprise demandée par le CTO, relecture de 1.4a ; en cours le 2026-12-10 : ce paragraphe se relit contre son texte final avant de lancer 1.4c1).

**Les situations de test (demande 4).** Une situation est un fichier ouvert, `jeu/donnees/situations/<nom>.json`, lu strictement par Données et passé au moteur par le champ `depart` de l'entrée. Rien n'est caché dans le code : tout ce qu'une situation impose est écrit dans son fichier. Ce qu'elle peut imposer (liste de la demande 4) : les dimensions du terrain (elles vont dans `conditions`) ; les joueurs présents (une partie seulement) ; leurs positions et vitesses de départ, ou « posté en P » ; l'état du ballon, sa position, sa hauteur, sa vitesse, le porteur, ou une possession sans porteur ; des joueurs « figés », « forcés », « forcés puis figés » ; un premier geste forcé avec ses paramètres, « sans erreur » ou avec des « tirages imposés » (z1, z2) ; une cible et une allure imposées ; un ballon mort au pas 0 avec sa remise ; des déplacements datés du ballon ou de joueurs par la situation ; une durée en pas ; ce que la visionneuse affiche (la pastille désignée dont elle montre la position, la hauteur du ballon). Comment le moteur les applique, sans toucher à la règle de la Décision ni à celle de la Physique :

- **La boucle (Match.Agents) applique les impositions** entre la Décision et la Physique : l'intention d'un joueur figé ou forcé est remplacée par celle du fichier avant d'être remise à la Physique. Un déplacement par la situation est appliqué au début du pas indiqué, avant la décision.
- **Les tirages imposés voyagent avec le geste forcé** dans la liste d'actions : la Physique emploie la valeur imposée au lieu de tirer. Elle ne tire alors rien dans le flux pour ce tirage.
- **L'en-tête du journal nomme la situation** (champ `situation` : son nom et l'empreinte de son fichier, et ce que la visionneuse doit afficher). Pour un match, ce champ est absent : l'en-tête d'un match est inchangé.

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

Le premier et le deuxième point sont soumis à Raphaël : voir « À VALIDER PAR RAPHAËL », point 2.

### Ce qui joue un match dans le socle : le moteur factice

Le socle doit être validé seul, avant le moteur, pour éprouver la chaîne « Claude code, Raphaël teste » sans la mêler au football. Or sans moteur, rien ne produit de journal.

**Un moteur factice : validé par Raphaël avec le socle, le 2026-12-10.**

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
| `trame` | Une par pas de décision, si le moteur fournit des positions | `pas`, la position du ballon (au sol et en hauteur), la position de chaque joueur. **Moteur à agents, en plus (demande 3)**, rangé dans les « champs ajoutés » que le contrat prévoit déjà : pour chaque joueur `motif` (texte) et `geste` (texte, ou `null` s'il ne tente rien) ; pour le ballon `etat` (`tenu`, `libre`, `mort`) et `porteur` (objet `{"equipe", "numero"}`, ou `null`). Positions réelles, jamais visées |
| `evenement` | Autant que le match en produit | Les champs communs ci-dessous, puis les champs propres à l'événement, fixés par la Conception (tableau « Sortie : les événements du journal » de la spécification) |
| `fin` | Une, la dernière, écrite par le contrat | Le nombre de pas, de trames et d'événements, et l'empreinte du match |

**L'ordre des lignes (demande 2).** Constaté dans le moteur factice et imposé au moteur à agents : pour chaque pas N, d'abord les événements écrits pendant ce pas, dans l'ordre des opérations du pas (R1), puis la trame N, qui donne l'état à la fin du pas.

**Le contrat d'un événement à issue différée (confirmé par le CTO à sa relecture de la tâche 1.4b, d'après S28).** Il vaut pour une passe, un centre, un dégagement, un tir et une conduite :

1. **La ligne s'écrit quand l'issue est connue**, et pas avant : une seule ligne par frappe, jamais une ligne provisoire corrigée ensuite.
2. **Elle est datée du pas de la frappe** (champ commun `pas`) et porte le champ propre `pas_fin`, le pas où l'issue a été connue. Elle se trouve donc dans le fichier avant la trame `pas_fin`, après des lignes dont le `pas` est plus grand que le sien.
3. **Le journal n'est donc pas trié par `pas`**, et il ne le sera pas : le moteur ne retient aucune ligne pour la remettre en ordre.
4. **C'est le lecteur qui trie, s'il en a besoin.** L'affichage trie : la Visionneuse range les événements par `pas`, puis par rang dans le fichier (`visionneuse.js`, l. 163). Le lecteur du contrat ne suppose aucun ordre (`LectureDuJournal.cs`), et les Mesures comptent sans en supposer (`MesuresDUnMatch.cs`) : elles ne trient pas, contrairement à ce que disait ce plan. Tout lecteur à venir suit la même règle.

### L'en-tête

| Champ | Contenu |
|---|---|
| `format` | Toujours `journal-de-match` |
| `version_format` | Le numéro de version de l'enveloppe. Aujourd'hui : `1` |
| `moteur` | Le nom (`factice`, `agents`, `zones`) et le numéro de version du moteur |
| `graine` | La graine du match |
| `pas_par_seconde` | Le nombre de pas de décision par seconde, constante du moteur, égale à 10, absente d'`agents.json` (décision du CTO, 2026-12-10 ; dix, selon le doc, chapitre 7) |
| `terrain` | Longueur et largeur en mètres, tirées de `conditions` : `105.00` et `68.00` pour un match (deux décimales, comme toute longueur) |
| `equipes` | Pour chaque équipe : son nom et ses joueurs avec leur numéro. **Moteur à agents, en plus (demandes 12 et 13)**, dans les champs ajoutés de chaque équipe : `gardien` (un numéro), `ligne_defensive` (liste de numéros, R22), `meneur_ligne` (un numéro, R22), `ligne_du_milieu` (liste de numéros, R90). Calculés au coup d'envoi ; ils ne changent pas pendant le match aux étapes 1 et 2 |
| `fournit` | Ce que ce moteur fournit : positions `continues`, `par_zone` ou `aucune` |
| `reglages_tactiques_non_lus` | Les réglages reçus que ce moteur ne lit pas. Forme fixée par R88 : liste de chemins à points, triée, sans doublon, sans les réglages `null` |
| `empreintes` | L'empreinte des réglages du moteur, des équipes, des tactiques et des conditions utilisés |
| `carte_de_valeur` | **Moteur à agents (demande 14)** : `{"max", "portee", "plancher"}`, les trois valeurs `valeur.*` du match |
| `gardien_provisoire` | **Moteur à agents (demande 8)** : `true` tant que le gardien est provisoire. La visionneuse en tire le bandeau « GARDIEN PROVISOIRE » |
| `zones` | **Moteur à agents (demande 8)** : les limites des quatre hauteurs et des cinq couloirs (R20), en mètres, en x et en y, et `limite_relance`. La visionneuse les dessine sans les calculer |
| `reglages_moteur_non_lus` | **Moteur à agents, proposition de ce plan** : les clés du fichier de réglages qu'aucun mécanisme codé ne lit encore. La liste raccourcit à chaque tâche de l'étape 1 ; à la fin de l'étape 1, il n'y reste que les valeurs de l'étape 2 |
| `situation` | Seulement pour une situation de test : son nom, l'empreinte de son fichier, ce que la visionneuse affiche. Absent pour un match |

**Règle pour les champs ajoutés en 0.4.** Ce sont des ajouts (le numéro de version du journal ne change pas). Un moteur qui ne les fournit pas ne les écrit pas, au lieu de les écrire vides : le moteur factice n'en écrit aucun, et son en-tête reste identique au caractère près.

### Les champs communs à tout événement

`pas` (le moment), `genre` (la sorte d'événement), `joueur`, **`equipe`** (« A », « B » ou `null` ; ajouté par le socle, demandes 1 et 17), `position`, `issue`. Les événements qui ne concernent aucun joueur laissent `joueur` à `null`. `equipe` est écrit **une seule fois**, à sa place de champ commun, juste après `joueur` (constaté dans `jeu/src/Match.Contrat/Lignes.cs`, `Evenement.Equipe`) : la spécification le range parmi les champs propres de chaque événement, ce qui revient au même pour le lecteur. Noms réservés, refusés comme champs propres : `type` et les six champs communs (d'où `sorte`, demande 15).

### Les conventions

- **Le temps** se compte en pas de décision depuis le coup d'envoi. Entre deux pas, la visionneuse dessine les positions intermédiaires ; elle ne simule rien (confirmé, R10).
- **Les positions** sont en mètres, avec le centimètre pour précision. L'origine est le centre du terrain ; le premier nombre suit la longueur, le second la largeur. **Le sens d'attaque** de chaque équipe, pour chaque période, est écrit dans l'événement `debut_de_periode`, champ propre `sens` : `{"A": 1, "B": -1}` (spécification, tableau des événements). Il n'est donc ni dans l'en-tête ni dans la trame, et le contrat n'a rien à ajouter. Le moteur factice, qui n'a pas de période, ne l'écrit pas.
- **L'empreinte du match** est calculée sur les lignes `trame` et `evenement`, dans l'ordre, chacune suivie d'un saut de ligne ; **ni l'en-tête ni la ligne de fin n'y entrent**. Les trames y entrent même quand l'option `--sans-positions` ne les écrit pas dans le fichier. Deux matchs identiques ont la même empreinte ; la moindre différence de déroulement la change. Un champ ajouté à l'en-tête ne la change donc pas ; un champ ajouté à la trame la change.
- **Aucun réel libre dans le journal.** L'écrivain n'accepte que des entiers et des nombres « fixes » (`Valeur.Fixe`, `Valeur.Metres`, écrits à partir d'entiers) ; un nombre à virgule brut est refusé. C'est ce qui garantit le même texte sur toutes les machines (constaté entre Linux et le Mac).
- **Aucune statistique dans le journal.** Le moteur n'écrit pas « 12 tirs » : il écrit douze événements. Les statistiques se calculent à partir du journal, jamais à côté (skill `moteur-de-match`).

### Le numéro de version

- **Ajouter** un genre d'événement ou un champ ne change pas le numéro. Tout lecteur ignore ce qu'il ne connaît pas.
- **Renommer, supprimer ou changer le sens** d'un champ ou d'un genre augmente le numéro.
- Un lecteur qui reçoit un numéro plus grand que celui qu'il connaît s'arrête avec un message clair. Il n'essaie pas de deviner.
- Un journal ancien n'a pas besoin d'être converti : il se refabrique à partir de sa graine avec la version du moteur notée dans son en-tête.

### Le poids

- **Mesuré** (moteur factice, graine 42, relancé par l'Architecte le 2026-12-10) : 51 605 922 octets, 55 540 lignes, dont 54 001 trames d'environ 950 octets. La 0.3 estimait une dizaine de mégaoctets : c'était faux d'un facteur cinq. La page de la visionneuse en fait 7,4 Mo (positions rangées en binaire).
- **Ce qui le fera grossir.** La demande 3 ajoute à chaque joueur `"motif":"placement","geste":null` (environ 35 octets) et au ballon son état et son porteur : une trame passera d'environ 950 à environ 1 800 octets (**estimation, non mesurée**). Le nombre de pas d'un match du moteur à agents n'est pas connu : 56 minutes de jeu effectif font 33 600 pas, plus les ballons morts. Ordre de grandeur attendu : 60 à 110 Mo.
- **Plafond : 150 Mo pour le journal d'un match complet ; 20 Mo pour sa page** (note `technique/decisions/2026-12-10-journal-et-etape-1.md`) (le second existe déjà comme test). À partir de la tâche 1.4, `./simu verifier` contient un test « le journal d'un match complet du moteur à agents pèse moins de 150 Mo ». Ce plafond protège le disque de Raphaël et le temps de `rejouer` ; il ne touche pas le lot, qui n'écrit rien.
- **Le remède, dans cet ordre, si le plafond est dépassé.** (1) Côté page seulement : le motif et le geste rangés en codes d'un octet ; le journal ne change pas. (2) Côté journal : une trame compacte (listes à places fixes au lieu d'objets nommés). C'est un changement de forme : `version_format` 2 pour le moteur à agents, note de décision, nouvelles références du moteur à agents. Le moteur factice continue d'écrire la forme 1, que tout lecteur continue de lire : ses empreintes ne bougent pas. Pas de compression du fichier : il doit rester lisible dans un éditeur de texte.
- **La simulation en lot n'écrit pas les journaux.** Elle calcule les mesures en mémoire et ne garde, pour chaque match, que sa graine, son empreinte et ses mesures. N'importe quel match du lot se refabrique par sa graine, avec le moteur et le scénario du lot.
- **Conséquence pour `rejouer`.** Revoir un match d'un lot, c'est le cas normal où aucun journal n'est enregistré pour la graine. La commande joue alors le match, écrit son journal, et dit qu'elle n'a rien à quoi le comparer.

### Le ménage de `sorties/`

Chaque `match` et chaque `rejouer` laisse environ 60 Mo aujourd'hui (journal et page), peut-être 150 demain ; vingt matchs regardés font plusieurs gigaoctets. Rien ne s'efface tout seul, pour ne jamais détruire un journal qu'on voulait comparer. Proposition, à construire à la tâche 1.0b :

- **`./simu nettoyer`** vide `sorties/` entièrement et affiche ce qu'il a libéré : « sorties/ vidé : 1.2 Go libérés. Tout se refabrique par ./simu rejouer. » Rien hors de `sorties/` n'est touché.
- **Un avertissement** à la fin de `match`, `rejouer` et `situation`, quand `sorties/` dépasse 2 Go : « sorties/ pèse 2.4 Go. ./simu nettoyer le vide sans rien perdre. » Il n'empêche rien.
- **Rien d'irremplaçable dans `sorties/`.** Les captures d'écran de la visionneuse, qui ne se refabriquent pas par une commande, n'y vont plus (trois ont été perdues au socle) : elles vont dans le dossier de rapport de celui qui les prend.
- Les journaux gardés par `rejouer` en cas de « NON » (`….journal.ancien.jsonl`) sont dans `sorties/` : `nettoyer` les efface aussi. Il faut les donner au CEO avant.

### Besoins remontés, à confirmer par la Conception

**Réglé par la spécification** : son tableau « Ce que le journal permet de calculer » répond aux deux besoins ci-dessous, avec pour chacun la colonne « commun » ou « agents seulement ». Gardé pour mémoire.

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

  tests/                   Les tests automatiques (un seul projet, Tests.csproj), un dossier par module
    references/            Les graines de référence et leurs empreintes (non-régression) :
                           empreintes-factice.json, mathematiques.json ; plus tard empreintes-agents.json

  donnees/                 Les fichiers ouverts, lisibles et modifiables sans toucher au code
    par-defaut.json        Le moteur et le scénario pris quand la commande n'en nomme pas
    reglages/              Les valeurs d'équilibrage du moteur à agents : agents.json
    equipes/               Les effectifs d'essai, écrits à la main
    tactiques/             Les réglages tactiques d'essai
    scenarios/             Qui joue contre qui, avec quelles tactiques, dans un lot
    situations/            Les situations de test du moteur (S01, S02…), lues par ./simu situation
    factice/               Tout ce qui ne sert qu'au moteur factice, à plat : reglages.json,
                           scenario-essai.json, equipe-a.json, equipe-b.json, tactique-essai.json,
                           seuils-d-essai.md

  sorties/                 Ce que produisent les commandes. Jamais enregistré dans le dépôt
    matchs/                Les journaux et les pages de visionneuse
    situations/            Les journaux et les pages des situations de test
    lots/                  lot-<moteur>-<scénario>-graines-<première>-a-<dernière>/ : tableau.txt, matchs.csv
```

**Changé en 0.4 :** les situations passent de `tests/situations/` à `donnees/situations/` (ce sont des fichiers ouverts que Raphaël lance et peut lire ; Données les lit) ; aucune n'existait encore.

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
- Les nombres s'écrivent avec un point, jamais une virgule, quel que soit le réglage de langue de l'ordinateur. **Décidé par Raphaël le 2026-12-10, à l'écran aussi** : `993.66`. Une virgule dans un fichier arrête la commande avec « écris 2.5 et pas 2,5 » et le numéro de la ligne.
- **Réglages tactiques non lus (demande 5).** Leurs clés sont connues et obligatoires ; leur valeur peut être `null`. Une valeur non `null` est transmise au moteur sans contrôle de forme, tant que la spécification de son étape n'a pas fixé cette forme. Le moteur la déclare non lue (R88). Code : `jeu/src/Donnees/LectureStricte.cs`, à partir de `ReglagesTactiquesConnusNonLus`.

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
- **Le moteur à agents (demande 11)** : `jeu/donnees/reglages/agents.json` reçoit d'un coup, à la tâche 1.0a, les **183 valeurs** du tableau « Les valeurs de réglage du moteur » de la spécification, avec leur unité et leur mécanisme, et les valeurs de départ de la spécification. Le moteur les demande toutes dès la tâche 1.0a ; celles qu'aucun mécanisme codé ne lit encore sont listées dans l'en-tête (`reglages_moteur_non_lus`). Le compte de 183 et les noms sont contrôlés contre la spécification par la Qualité, pas par un test (un test ne lit pas `specs/moteur-de-match/`). Le nombre de pas par seconde en fait partie.

### Tableau des seuils (détaillé)

Voir la section « Réglages, seuils et compteur de cycles ».

### Équipes et tactiques d'essai (enveloppe seulement)

- `jeu/donnees/equipes/` : un fichier par équipe d'essai, avec ses joueurs et leurs qualités. **Un joueur porte exactement les dix-sept champs** du tableau « Entrée : un joueur » de la spécification (demande 10), lus strictement. Remarque : `gardien` est un « oui ou non » dans le fichier d'un joueur et un numéro dans l'en-tête du journal ; deux endroits, deux sens, à ne pas confondre.
- `jeu/donnees/tactiques/` : un fichier par tactique d'essai. **Le format des réglages tactiques est fixé par la spécification de la Conception** (`design-tactique`). Ce plan impose seulement l'enveloppe (`version_format`, un nom, puis les réglages), et le fait que ce même fichier servira plus tard à l'export et à l'import de tactiques prévus au chapitre 27.
- `jeu/donnees/scenarios/` : un scénario dit quelles équipes jouent et avec quelles tactiques. **Il ne fixe pas les graines : c'est la commande qui les fixe.** `./simu lot --matchs N` joue les graines 1 à N (de 1 à 1 000 000 matchs) ; avec `--premiere-graine K`, les graines K à K+N−1. Le scénario `base` (`jeu/donnees/scenarios/base.json`) devient le scénario par défaut à la tâche 1.4 (demande 9). Les graines jouées sont écrites en tête du tableau et dans le bloc à recopier dans le compteur de cycles. Deux scénarios qui ne diffèrent que par un réglage, lancés avec la même commande, sont donc joués sur les mêmes graines : c'est ce qui permet de mesurer l'effet de ce réglage.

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
| **Liste des tests décidables**, avec leurs seuils proposés | `specs/equilibrage/01-tests-decidables-etapes-1-2.md` (23 tests) | L'équipe Conception | L'Équilibreur, la Qualité, Raphaël |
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
- Ce plan ne fixe **aucune ligne de ce fichier**.
- **La forme constatée dans le socle** (`tech-outils`, choix 2 à 6) : un fichier Markdown dont seules les lignes qui commencent par `|` sont lues ; première ligne = les colonnes, dans l'ordre ; deuxième = tirets ; case vide refusée ; test écrit deux fois refusé ; `minimum` et `maximum` obligatoires, bornes comprises ; le verdict se calcule sur le nombre exact, pas sur l'arrondi affiché ; la colonne `etape` est lue mais pas encore employée.

**Le lot à deux scénarios** (liste des tests, « Ce qu'un test qui compare deux scénarios demande de plus à l'outil », points 1 à 9). Accepté, construit à la tâche 1.5 par `tech-outils`, avec `design-equilibrage` pour l'écriture des lignes :

1. **Deux colonnes de plus, à la fin** : `sens` et `paquets`. Pour un test à fourchette, elles valent `—`. Pour un test de sens : la colonne `scenario` nomme les deux scénarios dans l'ordre, `premier puis second` ; `sens` vaut `au-dessus de 0` ou `au-dessous de 0` (écart = second moins premier, zéro exclu) ; `minimum` et `maximum` valent `—` ; `paquets` vaut par exemple `10 sur 10` (le nombre de paquets et le nombre exigé sont dans le fichier, pas dans le code, règle M3). Le fichier des seuils du moteur factice reçoit les deux colonnes ; **son tableau affiché ne change pas d'un caractère**.
2. **Tous les scénarios d'un coup** : `./simu lot --matchs 1000` joue chaque scénario nommé dans le fichier des seuils, sur les mêmes graines, et l'écrit en tête du tableau. Le lot prend autant de fois plus de temps qu'il y a de scénarios.
3. **Ce que la ligne affiche** : la grandeur dans chaque scénario, l'écart, « 10 paquets sur 10 », puis VERT ou ROUGE. Le détail par paquet va dans `sorties/lots/…/paquets.csv`.
4. **Une égalité, zéro compris, n'est pas dans le sens attendu** ; une grandeur incalculable dans un paquet donne NON MESURÉ, jamais vert (règle M3 telle qu'écrite par la Conception).
5. Les grandeurs par équipe portent l'équipe dans leur nom ; les trois façons de résumer (total par match, rapport de deux totaux, écart typique de la série entière) existent déjà.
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

1. **Le jeu a son propre générateur de hasard**, dans le module Noyau. Il n'utilise jamais celui du langage : l'éditeur de .NET écrit lui-même que le sien peut donner des suites différentes d'une version à l'autre [A]. **Choisi dans le socle** : xoshiro256** (Blackman et Vigna, 2018), amorcé par SplitMix64 (Vigna, 2015), entiers seulement, testé contre les valeurs publiées par le dépôt `rust-random/rngs` (le site des auteurs n'a pas pu être relu).
2. **Une graine est un nombre entier** que Raphaël peut taper : `--graine 42`. **De 0 à 9 007 199 254 740 991 (2^53 − 1)**, pour qu'un navigateur relise exactement la graine écrite dans l'en-tête. Limite de format, pas réglage.
3. **Des flux de hasard séparés, nommés.** À partir de la graine du match, le Noyau fabrique un flux par nom : premier tirage de SplitMix64 sur la graine, combiné (ou exclusif) avec FNV-1a 64 bits du nom. Le moteur à agents emploie **trois flux : `decision`, `physique`, `arbitre`** (demande 6 ; leurs premiers tirages pour la graine 42 sont déjà figés par un test). Ajouter un tirage dans l'un ne décale pas les autres. Sans cela, la moindre retouche de la décision changerait tous les rebonds du ballon.
   - **La loi normale (demande 6)** : un tirage centré réduit, plafonné à −3 et +3 (« z plafonné », Notations de la spécification), ajouté au Noyau à la tâche 1.0a. Méthode de Box et Muller, avec un logarithme écrit dans le module de mathématiques maison (règle 5) ; ses valeurs sont figées dans une **nouvelle** référence, `tests/references/loi-normale.json`, pour ne pas toucher à celle des mathématiques (`7116.c4ba.06ec`).
4. **La graine d'un match de saison** sera fabriquée à partir de la graine du monde et de l'identité du match (saison, compétition, journée, rencontre). Deux matchs n'ont jamais la même.
5. **Un module de mathématiques unique**, dans le Noyau. Tout sinus, toute racine, toute puissance passe par lui. L'éditeur de .NET écrit que ses fonctions mathématiques peuvent donner des résultats différents selon le système [A] ; le module du Noyau donne le même résultat partout. Constaté dans le socle : sinus et cosinus maison (réduction de Cody et Waite, série de Taylor, seulement + − × ÷), racine par `Math.Sqrt` (arrondi exact par la norme), angle admis de −1 000 000 à +1 000 000 radians.
5 bis. **L'empreinte** : SHA-256 (fourni par .NET) du texte UTF-8 ; on garde les 6 premiers octets, écrits `xxxx.xxxx.xxxx`. Une seule fonction, `Empreinte.FormeCourte`.
6. **Rien d'extérieur n'entre dans un match** : ni l'heure, ni la langue de l'ordinateur, ni l'ordre dans lequel le système range les choses en mémoire, ni le nombre de cœurs de la machine.
7. **Un match se calcule sur un seul fil.** La simulation en lot joue plusieurs matchs en même temps, mais chaque match est seul sur le sien, et les résultats sont rassemblés dans l'ordre des graines. Le tableau est le même sur une machine lente ou rapide.
8. **Une optimisation ne change jamais l'empreinte d'une graine** (skills `moteur-de-match` et `mesure-de-performance`).

### Ce qui identifie un match

Un match est entièrement déterminé par cinq choses, toutes écrites dans l'en-tête de son journal : la graine, le moteur (son nom et sa version), l'empreinte des réglages, l'empreinte des équipes et des tactiques, l'empreinte des conditions (pelouse, météo, arbitre ; neutres aux étapes 1 et 2). Plus tard s'y ajoutera la liste des interventions faites en cours de match, écrite dans le journal elle aussi. Changer une valeur de réglage change le match : c'est voulu.

**La graine seule ne désigne donc pas un match.** Les commandes ne demandent que la graine parce que le reste vient d'une règle par défaut, écrite dans un fichier ouvert et affichée à chaque lancement : voir « Quel moteur, quel scénario : la règle par défaut », dans la section « Lancer et tester ». Deux empreintes ne se comparent qu'à moteur, réglages et scénario identiques.

### Ce qui est promis, et quand

| Promesse | Quand | État |
|---|---|---|
| Rejeu identique sur la même machine | Dès le socle | **Constaté** (graine 42, `2bc9.97be.63b1`) |
| Rejeu identique après une optimisation | Dès l'étape 1 | Graines de référence dans `jeu/tests/references/` |
| Rejeu identique entre la machine où Claude travaille (Linux) et le Mac de Raphaël | Dès S3 du socle | **Constaté le 2026-12-10** pour le moteur factice et les mathématiques. À reconstater pour le moteur à agents dès ses premières références (tâche 1.4) : il emploiera la racine, la loi normale et des divisions que le factice n'emploie pas |
| Rejeu identique sous Windows aussi | Avant toute version distribuée : les joueurs s'échangeront des graines de monde (doc, chapitre 27) | **Non essayé.** Aucune machine Windows n'est prévue à ce jour pour l'essayer |

### Deux machines dès le socle

- **Où naissent les références.** Les empreintes de référence de `jeu/tests/references/` sont calculées et enregistrées sur la machine où Claude travaille (Linux), parce que c'est là que le code est écrit et que les tests tournent avant chaque livraison.
- **Quand elles valent.** Une référence ne vaut que lorsque le Mac de Raphaël a retrouvé la même empreinte, caractère pour caractère. `./simu verifier`, lancé sur le Mac, recalcule chaque graine de référence et la compare au fichier.
- **Un seul jeu de références.** Il n'existe jamais une référence par système. Une empreinte qui diffère entre les deux machines est un test rouge : elle arrête le socle à S3. On ne la contourne pas : c'est le cas prévu à la section 9 de la note de décision (calculs sensibles en nombres entiers, ou autre option).
- **Ce que cela suppose.** Le kit .NET doit s'installer là où Claude travaille. Essayé le 2026-12-10 : il s'installe dans la session du cloud, mais l'installation est à refaire à chaque session (tableau « Avant tout code »). Le numéro du kit n'y sera pas le même que sur le Mac (section « Technologies retenues », version figée).

---

## Lancer et tester

**Les commandes `match`, `rejouer`, `lot`, `verifier` et `aide` existent** et ont été lancées par Raphaël sur son Mac le 2026-12-10. **Leur affichage réel fait foi : il est dans `jeu/LISEZMOI.md`**, que ce plan ne recopie pas. Les maquettes de « Ce que Raphaël verra », plus bas, sont gardées pour mémoire et pour leurs règles ; là où elles diffèrent, le LISEZMOI a raison. `situation` et `nettoyer` sont encore à construire (tâches 1.0b). Le guide d'installation pas à pas est le travail de `ops-poste` (`operations/guides/01-installer-le-necessaire.md`).

**Codes de sortie (constatés).** 0 : réussite, y compris un lot avec des lignes ROUGE (c'est un résultat, pas une panne). 1 : erreur prévue, avec un message en français ; un lot dont le contrôle « anomalies techniques » dit DÉFAUT ; un `rejouer` qui répond « Identique : NON ». 2 : erreur imprévue, à donner au CEO.

**Les quatre cas de `rejouer` (constatés).** « Identique au journal enregistré : OUI » ; « NON » (code 1, l'ancien journal gardé sous `match-<graine>.journal.ancien.jsonl`) ; « Aucun journal enregistré pour cette graine : rien à comparer » ; journal enregistré inutilisable (coupé, d'un format plus récent, pas un journal) : « rien à comparer », avec la raison. « Ce n'est pas le même match » quand l'en-tête diffère (moteur, version, graine, terrain, équipes ou une empreinte d'entrée), avec ce qui diffère. Le nouveau journal s'écrit d'abord à côté (`.en-cours`) puis remplace l'ancien. La ligne « Empreinte » est toujours affichée.

**La page de la visionneuse (constatée).** Un seul fichier HTML, dessin en SVG dans un repère en centimètres ; positions rangées en base 64 (deux octets par valeur tant que tout tient dans ±327 m) ; en-tête et événements recopiés tels que le journal les écrit ; modèle rangé dans le programme ; bandeau tiré du nom du moteur ; moins de 20 Mo pour un match complet (test). Le script de la page n'est pas contrôlé par `./simu verifier` (il faudrait un navigateur) : ce que fait la page se contrôle à l'œil, sur une fiche de test.

**Coût du lot.** Un tiers de seconde de calcul par match factice, empreinte comprise : un lot calcule le texte de chaque ligne pour l'empreinte, même sans écrire de fichier. **Avant la tâche 1.5, `tech-performance` mesure la part de ce texte dans le temps du lot** (`technique/performance.md`) ; si elle domine, une empreinte calculée sans fabriquer le texte serait à étudier, à condition de donner la même empreinte (règle 8 du « Hasard »).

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
- **Ce que vaut le fichier, et qui le change.** Pendant le socle : moteur `factice`, avec son scénario. À la livraison de la tâche 1.4c2 (premier match complet) : moteur `agents`, scénario `base` (demande 9). Ce changement est fait par le développeur qui livre, et il est écrit dans son rapport. Le moteur factice reste appelable par son nom. **Conséquence :** après 1.4c, `./simu match --graine 42` joue le moteur à agents ; l'empreinte `2bc9.97be.63b1` se retrouve par `./simu match --graine 42 --moteur factice --scenario essai`. Les tests, le LISEZMOI et la fiche de test qui supposent le factice par défaut sont corrigés dans la même tâche pour nommer le moteur.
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
| `./simu situation <nom> --graine N` | Joue une situation de `donnees/situations/` avec le moteur à agents, écrit son journal dans `sorties/situations/`, affiche son empreinte et ouvre la page. Accepte `--sans-ouvrir`. À partir de la tâche 1.1 | Raphaël, `qualite-realisme` |
| `./simu nettoyer` | Vide `sorties/` et dit combien il a libéré. Tâche 1.0b | Raphaël |

Si une commande affiche autre chose que prévu : copier le message et le donner au CEO (skill `code-verifiable`).

---

## Ordre de construction

Chaque étape se termine par quelque chose que Raphaël lance et constate. On ne commence pas une étape avant que la précédente soit constatée.

### Avant tout code

**Fait.** Tous les préalables de la 0.3 sont constatés : technologies (option A, 2026-12-10), repères du football réel, liste des 23 tests décidables (garde-fou franchi, décision de Raphaël du 2026-12-10), spécification des étapes 1 et 2, guide d'installation, kit .NET là où Claude travaille. Le kit est à réinstaller à chaque session du cloud (`apt-get install -y dotnet-sdk-10.0`) et chaque développeur écrit `dotnet --version` dans son rapport.

**Ce qui manque encore pour l'étape 1, et quand.** `specs/equilibrage/seuils.md` n'existe pas : il est tiré de la liste des tests par `design-equilibrage` une fois la liste validée par Raphaël. **Proposition : il doit exister avant la tâche 1.5b, pas avant 1.0a** ; les tâches 1.0 à 1.4 ne lisent aucun seuil de football.

### Le socle

**Construit et validé** (S1 à S6, 2026-12-10, `qualite/fiches-de-test/2026-12-10-socle.md`). Le détail de ce qu'il a établi est dans « Ce que le socle a établi ».

### L'étape 1 du moteur : placement par photos interpolées, passes et tirs

Source des règles : `specs/moteur-de-match/01-etapes-1-2.md` (R1 à R90, situations S01 à S42). Les tâches se font en série. Chacune est relue par le CTO et contrôlée par la Qualité ; Raphaël constate après 1.0b, 1.1, 1.2b, 1.3, 1.4b, 1.4c1, 1.4c2 (sur le Mac) et 1.5b ; seules 1.2a et 1.2b, qui ne touchent pas les mêmes modules, peuvent se faire en même temps (au choix du CTO). Les situations d'une tâche sont écrites dans `donnees/situations/` par le développeur de la tâche, depuis la « Mise en place détaillée » de la spécification, et relues par la Qualité.

**Ce qui ne doit jamais bouger, à chaque tâche** (le développeur le prouve dans son rapport, la Qualité le recontrôle) :

- `./simu verifier` : « TOUS LES TESTS PASSENT (N sur N) », N donné par le rapport ;
- `jeu/tests/references/empreintes-factice.json` et `mathematiques.json` inchangés : graines 1 `d40d.3447.9513`, 42 `2bc9.97be.63b1`, 43 `174b.5453.2b8d`, 2026 `f69f.58f7.8abf` ; mathématiques `7116.c4ba.06ec`. On n'ajoute que des fichiers nouveaux dans `tests/references/` ;
- `./simu lot --matchs 1000 --moteur factice --scenario essai` : le tableau de `jeu/LISEZMOI.md` au caractère près (« 6 verts sur 6. », ESSAI-1 à `993.66`), sauf la ligne « Durée » ;
- à partir de 1.4c2, `empreintes-agents.json` : une tâche qui change le comportement le dit et donne les nouvelles empreintes ; une optimisation ne les change jamais ;
- `jeu/sorties/` vidé à la fin de la tâche ; aucun paquet nouveau dans `src/`.

| Tâche | Qui | Ce qui est construit | Modules touchés | Raphaël lance | Raphaël voit |
|---|---|---|---|---|---|
| **1.0a** Contrat et données | `tech-dev-simulation` | Champ `depart` de l'entrée ; champs d'en-tête facultatifs (équipes, `carte_de_valeur`, `gardien_provisoire`, `zones`, `reglages_moteur_non_lus`, `situation`), absents s'ils ne sont pas fournis ; noms réservés refusés comme champs propres (`type` et les six champs communs) ; loi normale plafonnée et logarithme maison, avec `tests/references/loi-normale.json` ; lecture des situations, des équipes à dix-sept champs, des réglages non lus à `null` ; `donnees/reglages/agents.json` avec les 183 valeurs | Noyau, Match.Contrat, Données ; aussi `Match.Factice/MoteurFactice.cs` (refus du départ) et `Commande/PreparationDuMatch.cs` (une ligne) | `./simu verifier` puis `./simu match --graine 42` | « TOUS LES TESTS PASSENT » ; `Empreinte : 2bc9.97be.63b1`, comme au socle. Dans un éditeur, `donnees/reglages/agents.json` : chaque valeur a son unité et son mécanisme en français |
| **1.0b** Commandes | `tech-outils` | `./simu nettoyer` et l'avertissement au-delà de 2 Go ; la commande `situation` (refus clair tant que le moteur à agents n'existe pas) ; le lecteur des seuils déplacé de Lot vers Données ; l'exemple affiché pour un moteur inconnu (`Moteurs.cs`, l. 23 et 26, reste de la reprise R3) | Commande, Données, Lot | `./simu match --graine 42`, puis `./simu nettoyer`, puis `./simu lot --matchs 1000` | « sorties/ vidé : … libérés » ; puis le tableau du socle, inchangé |
| **1.0c** Tactique de base (ajoutée par le CTO le 2026-12-10) | `tech-dev-simulation` | `donnees/tactiques/base-442.json` selon la spécification ; lecture stricte (onze emplacements, trois rôles de seize curseurs, photos, consignes, réglages non lus à `null`) ; la fonction de Données qui produit la liste R88 (chemins à points triés, sans `null`) | Données | `./simu verifier` puis `./simu match --graine 42` | « TOUS LES TESTS PASSENT » ; `Empreinte : 2bc9.97be.63b1`, inchangée |
| **1.1** État, liste d'actions, boucle | `tech-moteur-physique` | L'état du match ; l'intention (déplacement : cible, allure, motif ; un geste au plus) ; le refus compté d'une action impossible (événement `anomalie_technique`) ; la boucle « décision, impositions, physique » sur les trois flux ; le moteur `agents`, version 1, branché dans `Commande/Moteurs.cs` ; `gardien` et `gardien_provisoire` dans l'en-tête (demande 13) ; une situation `immobile` (22 joueurs posés, rien ne bouge, 50 pas) | Match.Agents.État, Match.Agents, Commande (une ligne) | `./simu situation immobile --graine 1` | Une page au bandeau gris « Moteur agents, version 1 », 22 pastilles immobiles ; dans le panneau En-tête, `reglages_moteur_non_lus` liste presque tout. Deux lancements : même empreinte |
| **1.2a** Physique minimale | `tech-moteur-physique` | Déplacement des joueurs avec freinage (R8, point 21) ; ballon : frottement, rebonds, sortie (R10, R12 à R16) ; situations S01, S02, S03 | Match.Agents.Physique | `./simu situation S01 --graine 1`, puis `S02`, `S03` | S01 : la position affichée de la pastille désignée s'arrête sur la cible de la situation et n'en repart pas. S02 : le ballon retombe à 48 m (valeur de la spécification après sa reprise). Les valeurs attendues sont celles de la spécification, recopiées dans le rapport |
| **1.2b** Visionneuse de vérification | `tech-affichage-match` | Demande 8 et fin de la demande 4 : état du ballon, horloge de jeu effectif, phase, motif d'une pastille désignée, calques des zones, de la ligne défensive et de la valeur du terrain, ligne « ligne défensive et meneur », bandeau « GARDIEN PROVISOIRE », position affichée d'une pastille désignée, hauteur du ballon. La page ignore ce qui manque dans le journal. Un journal d'essai écrit à la main porte tous les champs de la demande 8 ; Raphaël ouvre sa page et y voit chaque élément | Visionneuse | `./simu situation S01 --graine 1`, puis `./simu rejouer --graine 42` | Sur S01 : le bandeau « GARDIEN PROVISOIRE » si la situation a un gardien, la position chiffrée de la pastille désignée. Sur la graine 42 : la page du socle, bandeau « MOTEUR FACTICE », sans calque |
| **1.3** Placement sans ballon | `tech-moteur-ia` | Possession et phase (R17, R18) ; zones (R20) ; photos interpolées et placement (R21 à R29) ; consignes du bloc (R23 à R25) ; ligne défensive, meneur, ligne du milieu dans l'en-tête (R22, R90) ; situations de placement, dont S10, S32, S36, en deux variantes quand une ligne compare deux réglages | Match.Agents.Décision | `./simu situation S36 --graine 1`, puis une situation et sa variante, même graine | S36 : « ligne défensive : numéros … » et le calque de la ligne. Les deux variantes : positions affichées différentes, de l'écart annoncé par la spécification ; `bloc.hauteur` a quitté `reglages_tactiques_non_lus` |
| **1.4a** Le ballon joué | `tech-moteur-physique` | Exécution de `PASSER`, `CENTRER`, `DEGAGER`, `CONDUIRE`, `TEMPORISER`, `CONTROLER` avec leurs erreurs (loi normale, tirages imposés) ; contrôle (R58 à R61) ; course au ballon et interception (R57) ; hors-jeu (R62) ; sorties, ballon mort, remises (R63 à R67) ; jeu effectif et périodes (R4, R5, R66), avec `sens` dans `debut_de_periode` ; les situations à geste forcé de la spécification | Match.Agents.Physique | `./simu situation <nom> --graine 1` pour chaque situation de la tâche, liste dans le rapport | La liste des événements montre `passe … recue`, `controle`, `ballon_mort`, `remise_en_jeu` aux pas annoncés par la spécification ; l'horloge de jeu effectif s'arrête pendant le ballon mort |
| **1.4b** Tir et gardien provisoire, physique | `tech-moteur-physique` | `TIRER` (R54 à R56 : contre pendant le vol, `sans_suite`), `ARRETER` et prise du gardien (R69 à R72) ; les situations de tir de la spécification, exemple 2 compris | Match.Agents.Physique | `./simu situation <nom> --graine 1`, noms dans le rapport | Un événement `tir` avec l'issue et le point `franchit` annoncés par la spécification (exemple 2 : un tir cadré suivi d'un événement `arret`) |
| **1.4c1** Décision du porteur, en situations (première moitié de 1.4c) | `tech-moteur-ia` | D'abord, sans rien changer au comportement : ce que la Physique retient passe dans l'état et dans la photo (« Ce que la Décision voit de ce que la Physique retient ») ; le sens de jeu y est lu. Ensuite : décision du porteur (R30 à R50) ; cible du gardien provisoire (R68) et sa relance (R71) ; R42 et R68 remplacent les valeurs écrites à la main en 1.4b ; remise en jeu jouée par la Décision (R50, R67) ; `phase_arretee` pendant le ballon mort (R18, R19) ; situations de décision S11 à S15, S18 à S21, S40, S41, S42 (tirages imposés), et la suite de S24, S25, S26 et S28 après la remise. Détail sous le tableau | Match.Agents.Décision ; Match.Agents.État (état, photo) ; Match.Agents.Physique (ses champs passent dans l'état, rien d'autre) ; Match.Agents (`MoteurAgents.cs` : deux refus retirés, commentaire de la l. 22) ; `donnees/situations/`, `donnees/tactiques/` (variantes) ; tests | `./simu situation s41 --graine 1`, puis `./simu situation s24 --graine 1` | S41 : la première ligne de la liste des événements est une `passe` du 7 vers le 10. S24 : après `ballon_mort`, une ligne `phase` qui dit `phase_arretee` et l'horloge de jeu effectif arrêtée ; puis `remise_en_jeu` ; puis une `passe` du 6 de l'équipe B qui porte `remise` : `touche` |
| **1.4c2** Premier match complet (seconde moitié de 1.4c) | `tech-moteur-ia` | La boucle joue un match sans `depart` : mise en place de chaque période (vingt-deux joueurs posés d'office, R5), `CommencerLaPeriode` appelée par la boucle aux deux périodes, arrêt après le `fin_de_periode` de la seconde (R4) ; `donnees/scenarios/base.json` ; scénario `base` par défaut (demande 9) ; `empreintes-agents.json` (graines 1, 42, 43, 2026) ; test du plafond de 150 Mo ; tests, LISEZMOI et fiche de test corrigés pour nommer le moteur factice. Détail sous le tableau | Match.Agents (boucle) ; Match.Agents.État (mise en place d'un match) ; Match.Agents.Physique (cible de coup d'envoi rendue appelable) ; Données (`scenarios/base.json`, `par-defaut.json`) ; tests. Visionneuse (`visionneuse.js` : le sens de la période en cours), par `tech-affichage-match`, avant le constat de Raphaël | `./simu match --graine 42` deux fois, `./simu rejouer --graine 42`, `./simu verifier` sur le Mac | « Moteur : agents » ; deux fois la même empreinte, **la même que celle du rapport fait sous Linux** ; une page avec un match entier : au pas 0 chaque pastille est dans son camp, les ronds attaquent à droite en première période et à gauche en seconde ; tous les tests passent sur le Mac |
| **1.5a** Vitesse | `tech-performance` | Durée d'un match et d'un lot du moteur à agents ; part du texte de l'empreinte dans cette durée | aucun (mesure) ; `technique/performance.md` | Rien : il lit `technique/performance.md` | Les durées, la machine, et si un lot de 1 000 matchs reste supportable sur son Mac |
| **1.5b** Mesures et lot à deux scénarios | `tech-outils` | Les grandeurs de l'étape 1 de la liste des tests ; le lot à deux scénarios, les colonnes `sens` et `paquets`, `paquets.csv`. Exige `specs/equilibrage/seuils.md` | Mesures, Lot, Données (lecteur des seuils), Commande | `./simu lot --matchs 1000` | Le tableau des vrais tests : VERT, ROUGE ou NON MESURÉ en toutes lettres, « 10 paquets sur 10 » sur les tests de sens ; « anomalies techniques 0, attendu 0. CORRECT » |
| **1.6** Cycles de correction | `qualite-simulation` tient le compteur ; les développeurs corrigent | Rien de neuf : les cycles | — | `./simu lot --matchs 1000` à chaque cycle | Une ligne de plus dans `qualite/cycles-de-correction.md`. Les tests chiffrés ne comptent dans la règle des trois cycles qu'à l'étape 2 (décision du 2026-12-10) |

**Détail de 1.4c1 et de 1.4c2 (ajout du 2026-12-10 ; découpage proposé au CTO, qui le confirme ou le refuse à sa relecture).** La ligne 1.4c d'origine est coupée en deux parce qu'elle réunissait deux travaux qui ne se vérifient pas de la même façon : la décision du porteur se contrôle règle par règle, sur des situations dont la spécification donne les nombres ; le match complet ne se contrôle qu'en entier. Faits ensemble, un écart dans un match de deux périodes ne dirait pas d'où il vient. Si le CTO refuse le découpage, les deux lignes se lisent comme une seule, dans cet ordre.

*1.4c1, dans cet ordre.*

1. **L'état visible, sans changement de comportement.** Les six faits du tableau « Ce que la Décision voit de ce que la Physique retient » passent dans l'état et dans la photo. Preuve à donner avant d'aller plus loin : les 711 tests et les 36 empreintes de situations de `jeu/LISEZMOI.md` inchangés.
2. **Le sens de jeu lu dans l'état.** `EquipeDeDecision.Sens` disparaît : la Décision lit le sens de chaque équipe dans la photo, à chaque pas. Dans une situation, la mise en place écrit +1 pour A (« Conventions communes »).
3. **`phase_arretee` (R18, R19).** La Décision l'annonce quand la photo montre un ballon mort et une période non finie ; l'équipe écrite est celle qui remet. Elle annonce la phase suivante quand la photo montre la remise jouée. La boucle écrit la ligne, comme toute ligne `phase` : elle porte donc le pas qui suit `ballon_mort`, puis le pas qui suit `remise_en_jeu`. R18 ne dit pas quel pas : **à confirmer par la Conception**.
4. **La remise jouée par la Décision (R50, R67).** Au pas où la photo montre le tireur porteur d'une remise à jouer, il décide aussitôt, sans attendre `controle.delai` : il n'évalue que les passes ; sans partenaire vu, passe au sol au partenaire le plus proche ; sans aucun partenaire sur le terrain, il décide comme un porteur ordinaire (cas limite de la spécification). Le gardien provisoire sur un six mètres suit la même règle (R71). La Physique écrit déjà le champ `remise` de cette passe (`LeBallonJoue.cs`, l. 521).
5. **Le hasard.** La Décision ne tire que dans le flux `decision`, pour le bruit de R48, dans l'ordre des options de R32 ; un joueur qui n'est pas porteur ne tire rien. Le rapport écrit l'ordre exact.
6. **`MoteurAgents.cs`.** Deux refus tombent : « le porteur décide lui-même » (`VerifierQueLePlacementPeutJouer`) et « la place du gardien provisoire arrive avec la tâche 1.4c » (`PoserSurLesPhotos`). Le commentaire d'en-tête (l. 17 à 25, dont la l. 22 « un geste, un ballon mort ou qui sort (1.4a, 1.4b) ») est périmé depuis 1.4a : il est récrit pour dire ce que le moteur fait.
7. **Les empreintes.** Celles qui changent sont dites et chiffrées dans le rapport, avec la raison : au moins S24, S25, S26 et S28, dont la suite existe désormais.

*Ce que 1.4c1 lit et qui n'existe pas encore* (vérifié dans le dépôt le 2026-12-10) :

- les six faits du tableau cité : absents de la photo ; ils se construisent au point 1 ;
- les situations S11 à S15, S18 à S21, S40, S41 et leurs tactiques de variante : absentes de `donnees/situations/` et de `donnees/tactiques/` ; le développeur les écrit, la Qualité les relit ;
- « sans bruit de décision » (S13, S20) : le format des situations n'a pas ce champ. Proposition, **à confirmer par la Conception** : écrire les écarts `qualite_decision` : 100 et `sang_froid` : 100 pour le porteur, ce qui annule les deux termes de R48 sans rien ajouter au format ni au code.

Ce qui existe déjà, vérifié : les valeurs de `donnees/reglages/agents.json` nommées par R18, R31 à R50, R68 et R71 ; les attributs `vision`, `passe`, `tir`, `qualite_decision`, `sang_froid` dans les deux équipes ; les curseurs `risque_passe`, `longueur_passe`, `tir`, `centre`, `conduite` et les consignes `relance.type` et `dernier_tiers.tirs_de_loin` dans `base-442.json`.

*1.4c2, dans cet ordre.*

1. **La mise en place d'une période (R5).** La boucle pose d'office les vingt-deux joueurs, à l'arrêt : joueurs de champ sur leur cible de R66 calculée avec le ballon au centre (position visée par la Décision, ramenée dans leur camp, repoussée à `remise.distance_adverse` pour l'équipe qui n'engage pas) ; le tireur au centre ; chaque gardien sur sa cible de R68. Le calcul de R66 est aujourd'hui privé dans la Physique (`OrganiserLaRemise`) : il devient une fonction que la boucle appelle, sans être recopié.
2. **`CommencerLaPeriode` appelée par la boucle**, aux deux périodes, après cette mise en place et avant la photo du pas suivant. Elle fixe le sens dans l'état, écrit `debut_de_periode`, `possession`, `remise_en_jeu` ; la boucle insère la ligne `phase` après `possession` (ordre de R5).
3. **Le pas d'ouverture d'une période est un état de départ : rien n'y est joué.** Première période : le pas 0, écrit avec la trame 0. Seconde période : le pas qui suit le `fin_de_periode` de la première ; ce pas pose les joueurs, écrit les quatre lignes et sa trame, sans décision ni physique. Les quatre lignes portent ce pas. C'est la proposition de la spécification (question « R5, pour `design-tactique` », restée ouverte) ; R5 dit « le premier de la période » : **à confirmer par la Conception**.
4. **La fin du match.** La boucle n'a plus de durée : elle ouvre la seconde période quand la Physique dit la première finie, et s'arrête après le `fin_de_periode` de la seconde. Garde-fou technique : un plafond de pas par période, constante du moteur et non valeur d'équilibrage, au-delà duquel le moteur s'arrête par une erreur qui dit le pas et l'état du ballon. Il n'est jamais atteint dans un match sain.
5. **Les refus.** « Ne joue pas encore de match complet » tombe. Les interventions en cours de match restent refusées.
6. **Le scénario et le fichier par défaut.** `donnees/scenarios/base.json` (équipes `equipe-a` et `equipe-b`, tactique `base-442` des deux côtés, terrain de 105 sur 68), puis `par-defaut.json` : moteur `agents`, scénario `base`.

*Ce que 1.4c2 lit et qui n'existe pas encore* (vérifié le 2026-12-10) :

- `donnees/scenarios/` et `base.json` : absents (le lecteur existe, `DonneesDuJeu.LireScenario`) ; point 6 ;
- une mise en place sans `depart` : `MiseEnPlace` ne sait partir que d'une situation ; point 1 ;
- le sens de la seconde période dans la page : la Visionneuse ne lit que le premier `debut_de_periode` (`visionneuse.js`, l. 170) ; ses calques resteraient du mauvais côté. Retouche de `tech-affichage-match`, inscrite à la ligne 1.4c2 ;
- `tests/references/empreintes-agents.json` : absent ; la tâche le crée.

### L'étape 2 du moteur : duels et défense

Elle ajoute les gestes `DRIBBLER`, `TACLER` et `DISPUTER_DE_LA_TETE`, les motifs de déplacement défensifs, et leurs mesures. Même méthode : une situation de test par comportement, puis le lot, puis les cycles.

**Découpage écrit le 2026-12-11 par `tech-architecte`, proposé au CTO, qui le confirme ou le refuse à sa relecture.** Source des règles : `specs/moteur-de-match/01-etapes-1-2.md`, règles marquées [É2] : R47 (dribble), R75 à R86 (section J), et la ligne `faute` de R65 ; situations S29 à S38 ; tests `ETA5`, `NSO-C8`, `NSO-C10` de `specs/equilibrage/01-tests-decidables-etapes-1-2.md`.

**Avant le premier code.** La règle de ce plan est qu'une étape ne commence pas avant que la précédente soit constatée. Au 2026-12-11, deux fiches de l'étape 1 attendent l'essai de Raphaël : `qualite/fiches-de-test/2026-12-11-ballon-naturel.md` et `2026-12-11-etape-1-tache-1-5b.md`. Les tâches 2.0a et 2.0b n'écrivent aucun code du jeu et peuvent se faire tout de suite. Pour la tâche 2.1, voir « À VALIDER PAR RAPHAËL », point 4.

**Les leçons de l'étape 1, appliquées ici.**

- Une tâche ne porte qu'un travail qui se vérifie d'une seule façon : la défense est coupée en deux (2.2a, 2.2b), le duel au sol en trois (2.3a, 2.3b, 2.3c).
- Chaque ligne dit ce qu'elle lit et si cela existe déjà dans le dépôt (détail sous le tableau, vérifié le 2026-12-11).
- Tout nombre attendu d'une situation vient d'un programme gardé dans `specs/moteur-de-match/calculs/`, lancé avant que le code soit jugé (tâche 2.0a).
- Une seule tâche à la fois dans un même dossier de `jeu/src/`, et, ici, une seule tâche à la fois tout court : de 2.1b à 2.4, chaque tâche change `tests/references/empreintes-agents.json`.
- Les commandes sont écrites en entier ; les noms de fichiers de situation ci-dessous sont ceux que le développeur doit créer, tels quels.

**Ce qui ne doit jamais bouger, à chaque tâche** (le développeur le prouve dans son rapport, la Qualité le recontrôle) :

- `./simu verifier` : « TOUS LES TESTS PASSENT (N sur N) », N donné par le rapport, jamais plus petit que celui de la tâche d'avant ;
- les empreintes du moteur factice et `mathematiques.json`, et le tableau du lot factice de `jeu/LISEZMOI.md`, comme à l'étape 1 ;
- `empreintes-agents.json` et les empreintes de situations de `jeu/LISEZMOI.md` : une tâche qui change le comportement donne la liste complète des empreintes changées, avec la raison de chacune ; la tâche 2.1 n'en change aucune ;
- « anomalies techniques : 0 » sur `./simu lot --matchs 100` à partir de 2.2a ;
- `jeu/sorties/` vidé à la fin de la tâche ; aucun paquet nouveau dans `src/` ;
- le champ `reglages_moteur_non_lus` de l'en-tête perd exactement les valeurs que la ligne de la tâche annonce, et aucune autre.

| Tâche | Qui | Ce qui est construit | Modules touchés | Raphaël lance | Raphaël voit |
|---|---|---|---|---|---|
| **2.0a** Reprise de la spécification | `design-technique` | Les réponses aux trous T1 à T13 (liste sous le tableau) ; le programme `specs/moteur-de-match/calculs/defense.py`, qui recalcule pas par pas les nombres de S29 à S38 et finit par « RÉSULTAT : aucun écart » ; la mise en place de deux situations à geste forcé et tirages imposés (trou T10). Aucun code du jeu | `specs/moteur-de-match/` seulement | Rien. Le CEO lance `python3 specs/moteur-de-match/calculs/defense.py` | La dernière ligne : « RÉSULTAT : aucun écart » |
| **2.0b** Seuils de l'étape 2 | `design-equilibrage` | Trois lignes de plus dans `specs/equilibrage/seuils.md` : `ETA5`, `NSO-C8`, `NSO-C10`, avec le nom de leur grandeur et, pour `NSO-C10`, les scénarios `agressivite-1` puis `agressivite-5`. Exigé avant 2.5b seulement | `specs/equilibrage/` seulement | Rien : il lit le tableau de `specs/equilibrage/seuils.md` | Vingt-trois lignes au lieu de vingt |
| **2.1** État et contrat de l'étape 2, sans changement de comportement | `tech-moteur-physique` | Dans l'état et la photo : le défenseur désigné de chaque équipe et le pas de sa désignation, le pas jusqu'auquel un joueur est éliminé, le pas du dernier duel au sol de chaque joueur. Les trois gestes de l'étape 2 ne sont plus refusés par `ControleDesActions` : ils sont acceptés et encore sans effet (aucune règle ne les écrit). Le geste `TACLER` reçoit un second paramètre, l'agressivité A (trou T6). Les événements `duel` et `faute` peuvent être écrits et relus | Match.Agents.État ; Données (`LectureDesSituations.cs` : paramètre de `TACLER`) ; tests | `./simu verifier` puis `./simu match --graine 42` | « TOUS LES TESTS PASSENT » ; `Empreinte : bfca.f943.0f09`, inchangée |
| **2.1b** Le gardien provisoire lit sa vitesse et son accélération (faite le 2026-12-11) | `tech-moteur-physique` | R68 : partout où la Physique calcule la vitesse ou l'accélération maximale d'un joueur, le gardien provisoire prend `gardien_provisoire.vitesse` et `gardien_provisoire.acceleration`, plus ses attributs. Cela couvre son déplacement (R8), son temps d'accès au ballon (R57) et sa part de course dans R51. Aucun autre joueur ne change | Match.Agents.Physique (`PhysiqueDuPas.cs`) ; tests | Rien : constatée par la Qualité | `./simu verifier` : 925 sur 925. Match 42 : `0af8.d87c.2597` (avant : `bfca.f943.0f09`). 24 situations sur 56 changent, toutes par la position d'un gardien |
| **2.1c** On freine pour attendre un ballon en l'air (faite le 2026-12-11) | `tech-moteur-physique` | R57 précisée le 2026-12-11 : tant que le ballon est en l'air (lobé, ou entre deux rebonds), la course vers le point d'accès se fait avec le freinage de R8 (`sans_freinage` faux). Ballon au sol : rien ne change. Coût constaté, plus gros qu'annoncé : un joueur qui arrive en même temps que le ballon freine et le manque (`s14-longue`), d'où 2.1d | Match.Agents.Physique (`CourseAuBallon.cs`) ; tests | `./simu verifier`, puis `./simu situation S28 --graine 1` | « TOUS LES TESTS PASSENT (933 sur 933) ». S28 : `Empreinte : ea15.e7ef.52b7` ; le carré 4 ralentit en arrivant sous le ballon. Match 42 : `f4b9.67c8.2e5c`. 3 situations sur 56 changent |
| **2.1d** N'attendre le ballon en l'air que si l'on arrive avant lui (**à venir ; option B validée par Raphaël le 2026-12-11**, voir sous le tableau) | `tech-moteur-physique` | La variante de R57 : le joueur ne court avec freinage vers le point de chute que s'il estime y arriver avant le ballon ; sinon il l'attaque en courant, comme avant 2.1c. Le choix se fait une seule fois, quand le joueur prend son point d'accès. Le test `R53_Centre` retrouve A9 à 6 m ; le test `R57_CeQueCouteLeFreinage` est inversé ; deux commentaires périmés sont corrigés | Match.Agents.Physique (`CourseAuBallon.cs`) ; tests | `./simu verifier`, puis `./simu situation s14-longue --graine 1` | « TOUS LES TESTS PASSENT (N sur N) », N au moins 933. `s14-longue` : le joueur qui reçoit le dégagement le contrôle en pleine course, sans le laisser rebondir devant lui. Les pas attendus viennent de `chute_lobee.py` étendu |
| **2.2a** Défenseur désigné : cadrer, presser, couper | `tech-moteur-ia` | R75 et R76 : désignation tous les `defense.periode` pas, trois notes, motifs `cadrage`, `coupe_ligne`, `pressing`. Situations `s29`, `s29-loin`, `s30-pressing-1`, `s30-coupe`. Les situations S05 et S06 passent à `effort_pressing` au cran 1 (spécification, mise en place de S05). Nouvelles empreintes du match. Détail sous le tableau | Match.Agents.Décision ; Match.Agents (`MoteurAgents.cs` : la boucle écrit la désignation dans l'état, point 6 du détail) ; `donnees/situations/`, `donnees/tactiques/` ; tests | `./simu situation s29 --graine 1`, puis `./simu situation s30-coupe --graine 1`, puis `./simu rejouer --graine 42` | S29 : le défenseur 4 se tient à 2 m devant le porteur et recule avec lui ; pastille désignée : « Motif : cadrage ». S30 : le 4 se pose en (62 ; 0), « Motif : coupe_ligne ». Match : un défenseur sort sur le porteur au lieu de le laisser avancer |
| **2.2b** Ligne, marquage, couverture | `tech-moteur-ia` | R77, R78, R79, motifs `alignement`, `marquage`, `couverture`. Situations `s37-serrage-1`, `s37-serrage-5`, `s38` ; `s36`, `s05-*` et `s06-*` relues avec leurs nouveaux nombres | Match.Agents.Décision ; `donnees/situations/`, `donnees/tactiques/` ; tests | `./simu situation s36 --graine 1`, puis `s37-serrage-1` et `s37-serrage-5`, puis `s38`, même graine | S36 : les quatre défenseurs à la même hauteur, u = 32,88. S37 : le milieu reste en (40 ; 0) au cran 1, s'arrête en (37,01 ; 2,27) au cran 5. S38 : le partenaire glisse de (40 ; −10) à (40 ; −5), « Motif : couverture » |
| **2.3a** Duel au sol, physique | `tech-moteur-physique` | R81, R83, R84 sur un geste `TACLER` ou `DRIBBLER` forcé : un seul événement `duel` par duel, issues `ballon_gagne` et `defenseur_elimine`, élimination (motif `elimine`), délai entre deux duels du même porteur, `possession` (issue `tacle`). Pas encore de faute. Les deux situations forcées de la tâche 2.0a, écrites sous les noms `s31-force` et `s33-force` | Match.Agents.Physique ; `donnees/situations/` ; tests | `./simu situation s31-force --graine 1`, puis `./simu situation s33-force --graine 1` | Une ligne `duel`, sorte `sol`, avec l'issue annoncée par la spécification pour le tirage imposé ; après `defenseur_elimine`, le défenseur reste immobile une seconde |
| **2.3b** Faute et coup franc | `tech-moteur-physique` | R82 : premier tirage du flux `arbitre` ; événements `duel` (issue `faute`), `faute`, `ballon_mort` (issue `faute`) ; ligne `faute` de R65 : coup franc à la victime, ramené sur la limite de la surface si la faute y est commise. Situation `s34-force` (tacle forcé de dos, tirage imposé) et sa variante `s34-force-surface` | Match.Agents.Physique ; `donnees/situations/` ; tests | `./simu situation s34-force --graine 1`, puis `./simu situation s34-force-surface --graine 1` | Lignes `duel` (issue `faute`), `faute`, `ballon_mort`, puis `remise_en_jeu` (sorte `coup_franc`). Variante : le coup franc est posé en (88,5 ; 0), pas de penalty |
| **2.3c** Décision : tacler et dribbler | `tech-moteur-ia` | R80 (le défenseur désigné tacle) et R47 (option dribble du porteur, dans l'ordre de R32). La chance de R83 est estimée par la même fonction que celle de la Physique, placée dans Match.Agents.État, pas recopiée. Situations `s30-pressing-5`, `s31`, `s32-agressivite-1`, `s32-agressivite-5`, `s33`, `s34`, `s34-surface`. Nouvelles empreintes du match | Match.Agents.Décision ; Match.Agents.État (la fonction commune) ; `donnees/situations/`, `donnees/tactiques/` ; tests | `./simu situation s31 --graine 1` à `--graine 20` (la fiche de test donne les vingt commandes), puis `./simu situation s32-agressivite-1 --graine 1` et `s32-agressivite-5` | S31 : sur vingt graines, les trois issues apparaissent ; le compte attendu est celui de `defense.py`. S32 : aucune ligne `duel` au cran 1, une ligne `duel` au cran 5 |
| **2.4** Duel aérien et jeu de tête | `tech-moteur-physique` | R85, R86 : geste `DISPUTER_DE_LA_TETE` écrit par la Physique, événement `duel` (sorte `aerien`, issue `tete_gagnee`), ballon joué de la tête ; priorité avec la prise du gardien provisoire (R70). Situations `s35`, `s35-sans-b`, `s35-gardien`, `s35-gardien-duel`, `s35-30m`. Le moteur déclare l'étape 2 (`EtapeDuMoteur`) ; son numéro de version passe à 2. Nouvelles empreintes du match, données sur Linux puis retrouvées sur le Mac | Match.Agents.Physique ; Match.Agents (`MoteurAgents.cs`) ; `donnees/situations/` ; tests | `./simu situation s35 --graine 1`, puis `./simu match --graine 42` deux fois, `./simu rejouer --graine 42`, `./simu verifier` sur le Mac | S35 : une ligne `duel`, sorte `aerien`. Match : « Moteur agents, version 2 », deux fois la même empreinte, **la même que celle du rapport fait sous Linux** ; dans la liste des événements, des lignes `duel` et `faute` ; `reglages_moteur_non_lus` ne porte plus aucun nom commençant par `defense`, `marquage`, `tacle`, `faute`, `dribble` ou `duel` |
| **2.5a** Vitesse | `tech-performance` | Durée d'un match et d'un lot avec la défense ; durée estimée d'un lot de quinze scénarios | aucun (mesure) ; `technique/performance.md` | Rien : il lit `technique/performance.md` | Les durées, la machine, et si un lot de 15 000 matchs reste supportable sur son Mac |
| **2.5b** Mesures de l'étape 2 | `tech-outils` | Trois grandeurs : fautes par équipe et par match (`ETA5`), duels aériens par match (`NSO-C8`), tacles tentés par A (`NSO-C10`) ; scénarios `agressivite-1` et `agressivite-5` et leurs deux tactiques. Les six tests à fourchette de l'étape 1 entrent dans le compte, puisque le moteur déclare l'étape 2. Exige la tâche 2.0b | Mesures, Lot, Données (`donnees/scenarios/`, `donnees/tactiques/`) ; tests | `./simu lot --matchs 100`, puis `./simu lot --matchs 1000` | Vingt-trois lignes, chacune VERT ou ROUGE, aucune NON MESURÉ ; une ligne « N verts sur 23 » ; « anomalies techniques 0, attendu 0. CORRECT » |
| **2.6** Cycles de correction | `qualite-simulation` tient le compteur ; les développeurs corrigent ; `design-equilibrage` règle les valeurs | Rien de neuf : les cycles | — | `./simu lot --matchs 1000` à chaque cycle | Une ligne de plus dans `qualite/cycles-de-correction.md`, section « Étape 2 ». Les vingt-trois tests comptent dans la règle des trois cycles |

Raphaël constate sur son Mac, par fiche de test, après 2.2a, 2.2b, 2.3c, 2.4 et 2.5b. Les tâches 2.1, 2.1b, 2.1c, 2.1d, 2.3a et 2.3b sont constatées par la Qualité et jointes à la fiche de la tâche suivante.

**Ce que chaque tâche lit, et si cela existe** (vérifié dans le dépôt le 2026-12-11).

Déjà là, pour toute l'étape : les 49 valeurs `dribble.*`, `defense.*`, `marquage.*`, `tacle.*`, `faute.*`, `duel_sol.*`, `duel_aerien.*` dans `donnees/reglages/agents.json` et dans `NomsDesReglages.cs` ; les attributs `tacle`, `dribble`, `taille`, `detente`, `timing`, `placement_defensif` dans les deux équipes ; les curseurs `dribble`, `effort_pressing`, `serrage_marquage`, `agressivite_duel` et la consigne `bloc.agressivite_tacles` dans `base-442.json` ; les trois gestes dans `ListeDActions.cs` et dans le lecteur des situations ; les sept motifs de l'étape 2 dans la liste fermée ; le flux de hasard `arbitre` dans la boucle ; le statut `deplace` des situations (S29, S31, S32) ; la sorte de remise `coup_franc` (elle sert déjà au hors-jeu).

| Tâche | Valeurs de `agents.json` qu'elle commence à lire | Réglages tactiques qu'elle commence à lire | Ce qui manque dans le dépôt, et qui le crée |
|---|---|---|---|
| 2.1 | Aucune | Aucun | Les champs de l'état cités (la tâche) ; le paramètre `agressivite` de `TACLER` dans `LectureDesSituations.cs` (la tâche) |
| 2.1b | Deux, hors des 49 : `gardien_provisoire.vitesse`, `gardien_provisoire.acceleration` (`reglages_moteur_non_lus` passe de 51 à 49 noms) | Aucun | Rien |
| 2.1c | Aucune | Aucun | Rien |
| 2.1d | Aucune | Aucun | Le texte de la variante sous R57 et `chute_lobee.py` étendu (`design-technique`, après la réponse de Raphaël) |
| 2.2a | Treize : `defense.rayon_sortie`, `defense.part_sortie`, `defense.periode`, `defense.cadrer_base`, `defense.cadrer_danger`, `defense.distance_cadrage`, `defense.couper_base`, `defense.couper_valeur`, `defense.portee_coupe`, `defense.presser_base`, `defense.presser_curseur`, `defense.presser_par_metre`, `defense.presser_ballon_libre` | `roles.defense.effort_pressing` | Les quatre situations (la tâche) ; six tactiques qui joignent `effort_pressing` au cran 1 à chaque variante de S05 et S06 : seule `base-442-pressing-1.json` existe (la tâche) ; la réponse aux trous T1, T2, T4, T12 (2.0a) |
| 2.2b | Quatre : `marquage.rayon`, `marquage.distance`, `marquage.part_base`, `defense.part_couverture` | `roles.defense.serrage_marquage` | `s37-serrage-1`, `s37-serrage-5`, `s38` et deux tactiques de variante (la tâche) ; `s36.json` existe et sa description est à récrire ; la réponse au trou T3 (2.0a) |
| 2.3a | Dix : `duel_sol.base`, `duel_sol.poids_attributs`, `duel_sol.poids_angle`, `duel_sol.angle_face`, `duel_sol.angle_dos`, `duel_sol.poids_vitesse`, `duel_sol.ecart_vitesse`, `duel_sol.vitesse_direction`, `duel_sol.duree_elimination`, `duel_sol.delai`. Plus trois, lues dès 2.3a par la Physique (R81, « à portée » avec les mêmes bornes que la Décision ; R84, le point D du dribble) et non en 2.3c : `tacle.distance`, `dribble.distance`, `dribble.distance_gagnee` (complété le 2026-12-15, relecture du CTO, écart (a)) | Aucun | `s31-force`, `s33-force` : leur mise en place n'existe pas dans la spécification (trou T10, 2.0a) ; la réponse aux trous T5, T7 |
| 2.3b | Cinq : `faute.base`, `faute.part_dos`, `faute.part_agressivite`, `faute.min`, `faute.max` | Aucun : l'agressivité arrive dans le geste | `s34-force`, `s34-force-surface` (trou T10) ; la réponse aux trous T6, T13 |
| 2.3c | Neuf : `tacle.distance`, `tacle.seuil`, `tacle.part_agressivite`, `dribble.distance`, `dribble.angle_devant`, `dribble.distance_gagnee`, `dribble.reussite_base`, `dribble.poids_attributs`, `dribble.bonus_role` | `roles.defense.agressivite_duel`, `consignes.bloc.agressivite_tacles`, et le curseur `dribble` des deux rôles de l'équipe en possession | Les sept situations ; les tactiques `base-442-agressivite-1` et `base-442-agressivite-5` et une tactique « dribble du 7 au cran 5 » (la tâche) |
| 2.4 | Huit : `duel_aerien.rayon`, `duel_aerien.base`, `duel_aerien.detente`, `duel_aerien.timing`, `duel_aerien.pente`, `duel_aerien.vitesse_tete`, `duel_aerien.portee_tete`, `duel_aerien.erreur_angle`. `ballon.hauteur_tete` est déjà lue | Aucun | Les cinq situations (la tâche) ; la réponse aux trous T8, T9 |
| 2.5b | Aucune | Aucun | Trois lignes de `seuils.md` (2.0b) ; `donnees/scenarios/agressivite-1.json` et `agressivite-5.json` (la tâche) ; les deux tactiques viennent de 2.3c |

Le compte tombe juste : 13 + 4 + 10 + 5 + 9 + 8 = 49. À la fin de 2.4, aucune de ces 49 valeurs n'est plus déclarée non lue ; le rapport de 2.4 recopie ce qui reste dans `reglages_moteur_non_lus` et dit pourquoi. Les noms exacts des chemins de curseurs sont ceux de `LectureDesTactiques.cs` ; le rapport de chaque tâche les recopie tels que l'en-tête les écrit.

**Les tâches 2.1b, 2.1c et 2.1d** (ajoutées le 2026-12-11, décision du CTO à ses relectures de 2.1, 2.1b et 2.1c). Elles corrigent la Physique de l'étape 1 avant que la défense se règle dessus. Elles passent **avant 2.2a**, dans cet ordre, une seule à la fois : chacune change les empreintes pour une raison différente, et, faites ensemble, une empreinte changée ne dirait plus pourquoi. La première tâche qui change le match n'est donc plus 2.2a mais 2.1b.

- **Ce qui a le droit de changer, pour les trois :** `./simu match --graine 42`, `tests/references/empreintes-agents.json`, et les empreintes de situations de `jeu/LISEZMOI.md` que la règle touche (2.1b : celles où un gardien provisoire se déplace ; 2.1c et 2.1d : celles où un joueur court vers un ballon en l'air). Le rapport donne les 56 situations en graine 1, empreinte avant et après, et la raison de chaque changement.
- **Ce qui ne change pas :** l'empreinte du moteur factice (`2bc9.97be.63b1`), `mathematiques.json`, le tableau du lot factice, toute situation que la règle ne touche pas (2.1c et 2.1d : toute situation sans ballon en l'air, dont celles de passes au sol). `reglages_moteur_non_lus` : 2.1b retire ses deux noms, 2.1c et 2.1d n'en retirent aucun (49 noms). Aucune règle R75 à R86, aucune situation `s35*` (tâche 2.4), rien dans `specs/` ni dans `technique/`.
- **2.1d attend deux choses.** D'abord la réponse de Raphaël à la question du CTO : « Sur un ballon long, le joueur doit-il toujours freiner pour l'attendre au point de chute (A), ou l'attaquer en courant quand il arrive juste à temps (B, recommandé) ? ». Ensuite, si c'est B, le texte de la variante sous R57 et `chute_lobee.py` étendu par `design-technique`, relus par `design-tactique` : les nombres attendus de 2.1d en viennent. **Si Raphaël répond A, 2.1d ne change aucune règle** : elle se réduit aux deux commentaires périmés, les empreintes de 2.1c restent, et le test `R57_CeQueCouteLeFreinage` reste le constat d'un coût accepté.
- **Après 2.1d, avant 2.2a :** la Qualité contrôle 2.1d et compare les deux tests rouges du lot de 100 matchs (`SOU-C4b`, `SOU-C5b`) ; `design-technique` relit les constats des situations changées. Les empreintes de départ de 2.2a sont celles du rapport de 2.1d.
- **Reporté hors de ces trois tâches :** la réaction du gardien provisoire lit encore son attribut `anticipation` dans R57 (constat de 2.1b). La valeur fixe est à écrire par la Conception ; le code est une tâche séparée, avant 2.4.

**L'ordre des lignes du journal, rappel pour toute l'étape 2.** Le contrat est écrit dans « Le journal de match », « Le format » ; son texte de référence est dans `specs/moteur-de-match/01-etapes-1-2.md` (« Sortie : les événements du journal ») et dans `specs/modele-de-donnees.md` (section 6.3). Ce qu'un développeur de l'étape 2 doit en retenir :

- Une ligne à issue différée (`passe`, `centre`, `degagement`, `tir`, `conduite`) est **écrite au pas de son issue** (`pas_fin`), parmi les lignes de ce pas, mais **datée du pas de son début** (`pas`). Toujours `pas` ≤ `pas_fin`. Le journal n'est donc pas trié par `pas`.
- Sont garantis : les trames dans l'ordre des pas ; l'ordre des lignes écrites à un même pas, voulu par les règles (pour l'étape 2 : `duel`, `faute`, `ballon_mort`, `phase`, R82, situation `s34-force`).
- **Qui lit dans l'ordre du temps trie** : par `pas`, puis, à `pas` égal, dans l'ordre d'écriture. Qui compte sans avoir besoin de l'ordre ne suppose aucun ordre.
- Conséquence pour les tâches 2.3a à 2.5b : un test ou une mesure qui cherche « la passe qui précède le duel » ou « le duel qui termine le centre » (R85 : la tête fixe l'issue de la frappe en cours) ne se fie pas au rang dans le fichier. Les événements `duel` et `faute` n'ont pas d'issue différée : ils sont écrits au pas où ils se produisent.

**Détail ordonné de 2.2a** (la première tâche de la défense qui change le match).

1. **La désignation.** Tous les `defense.periode` pas, pour l'équipe sans ballon. Entre deux désignations, le défenseur désigné garde son choix ; sa cible, elle, suit le porteur à chaque pas (S29 : « recule avec lui »). C'est une lecture de R76 : trou T2.
2. **Qui est déjà pris par R57.** La Décision passe avant la Physique dans le pas. Elle écarte de la désignation un joueur dont le motif, dans l'état du pas précédent, est `interception` ou `ballon_libre` : un pas de retard, déjà visible dans la photo, sans refaire le calcul de R57. Proposition de ce plan pour la contradiction signalée sous R87 : trou T1, **à confirmer par la Conception**.
3. **Pas de défenseur désigné** quand le porteur est le gardien provisoire (R75), et, proposition, tant que le ballon est mort ou porté vers le lieu d'une remise : trou T4.
4. **Le hasard.** Aucun tirage : R75 et R76 sont des calculs. Le flux `decision` garde son ordre.
5. **Les situations de l'étape 1.** Toutes celles où un joueur libre fait face à un porteur changent d'empreinte. Le rapport donne la liste, et pour chacune : « ce que Raphaël voit ne change pas » ou le nouveau constat. La spécification ne le dit que pour S05, S06 et S36 : trou T12.
6. **Qui écrit la désignation : la Décision calcule, la boucle écrit** (décision du CTO, 2026-12-11, à sa relecture de 2.1). Constat : `IDecision.Decider` ne rend qu'une intention, et la Décision ne voit que la photo, jamais l'état. La désignation suit donc le chemin qui existe pour la phase : `DecisionDesJoueurs.Preparer(photo)` rend une `AnnonceDePhase`, et `MoteurAgents.cs` la reporte (boucle du match, vers la l. 195 ; boucle des situations, vers la l. 341).
   - **Ce que la Décision rend**, à chaque pas, par `Preparer`, à côté de l'annonce de phase : zéro, une ou deux annonces de désignation, une par équipe au plus. Une annonce porte l'équipe concernée et, soit une désignation, soit « plus de désignation ». Une désignation a les cinq champs de `DesignationVue` (`PhotoDeLInstant.cs`), en numéros, puisque la Décision ne connaît que la photo : le pas de la désignation, le numéro du porteur vu, le numéro du défenseur désigné (vide si la désignation ne retient personne : elle compte quand même, on ne réessaie que `defense.periode` pas plus tard), l'option (`cadrage`, `coupe_ligne` ou `pressing`, vide sans défenseur), le numéro du partenaire X (rempli pour `coupe_ligne` seulement). Le nom du type et la façon dont `Preparer` rend les deux sortes d'annonce reviennent au développeur ; `IDecision` ne change pas.
   - **Où la boucle l'écrit.** Dans `EtatDuMatch.DesignationDeA` ou `EtatDuMatch.DesignationDeB` (`Match.Agents.Etat/EtatDuMatch.cs`, champs créés par 2.1), selon l'équipe **qui défend**. La boucle retrouve les joueurs par leur numéro et construit un `DesignationDuDefenseur(pas, porteurVu, defenseur, option, partenaireX)` : c'est ce constructeur qui refuse une désignation incohérente, sans contrôle recopié ailleurs. « Plus de désignation » remet le champ à vide. Aux deux endroits de la boucle, juste après l'appel de `Preparer`, avant les décisions des joueurs ; et à l'ouverture d'une période (`OuvrirLaPeriode`, vers la l. 172), où les deux champs sont remis à vide (proposition de ce plan : la spécification dit quand une désignation tombe, trous T2 et T4 ; le code suit la spécification si elle dit autre chose).
   - **Une seule mémoire entre deux pas : l'état, lu par la photo.** Au pas de la désignation, la photo est déjà prise : les joueurs décident avec ce que `Preparer` vient de calculer. Aux pas suivants, la Décision relit `photo.DesignationDe(equipe)` et ne garde aucune copie à elle : ainsi une situation ou un test qui pose une désignation dans l'état est obéi, et il n'y a jamais deux versions du même fait.
   - **Ce que cela ne change pas.** La désignation n'entre ni dans la trame ni dans le journal (ce que Raphaël voit, c'est le motif du joueur) : l'écrire ne change aucune empreinte par elle-même. La Physique ne l'écrit pas ; le commentaire de `EtatDuMatch.cs` « Seule la Physique écrit ces faits » et celui de `DesignationDuDefenseur` (« Aucune règle n'écrit ni ne lit encore ») sont à corriger par 2.2a. `ControleRatePar` reste tenu par la Physique.
   - **À prouver dans le rapport de 2.2a.** Un test qui lit `etat.DesignationDeB` après le pas de la désignation de S29 ; un test où la désignation ne retient personne ; un test d'effacement. Et un point à contrôler : dans une situation, `Preparer` n'est appelé que si le placement joue (`lePlacementJoue`, l. 302) et jamais quand une décision de remplacement est fournie (`_decision`) ; le rapport dit que c'est bien le cas pour `s29`, `s29-loin`, `s30-pressing-1` et `s30-coupe`.

**Détail ordonné de 2.3a à 2.3c.**

1. **L'agressivité dans le geste (2.1, 2.3b).** La Physique ne lit pas les tactiques, et R82 a besoin de A. Le geste `TACLER` porte donc l'adversaire visé et A, calculé par la Décision (R80). Une situation qui force un tacle écrit A.
2. **Un duel, un événement (2.3a).** Les gestes `TACLER` et `DRIBBLER` du même pas qui se visent l'un l'autre font un seul duel, déclencheur `tacle_et_dribble`. Un geste hors de portée est refusé et compté (`anomalie_technique`), comme tout geste impossible.
3. **L'ordre des tirages (2.3b).** D'abord le flux `arbitre` (R82), seulement s'il y a un tacle ; puis, sans faute, le flux `physique` (R83). Le rapport écrit l'ordre exact.
4. **Une seule formule de R83 (2.3c).** La Décision estime, la Physique tire : même fonction, dans Match.Agents.État.

**Les trous de la spécification, pour `design-technique` (tâche 2.0a).** Aucun n'empêche d'écrire une formule ; chacun laisse le développeur choisir à la place de la Conception.

- **T1. R75, R76 contre R57.** Comment la Décision sait qui R57 envoie au ballon (contradiction notée sous R87 le 2026-12-10, non tranchée). Proposition : le motif du pas précédent.
- **T2. R76 entre deux désignations.** La cible est-elle recalculée à chaque pas ? Que fait le défenseur désigné si le porteur passe le ballon, ou sort de son rayon, avant la désignation suivante ?
- **T3. R77, R78, R79 sur un même joueur.** Dans quel ordre s'appliquent-elles, et quel motif est écrit pour un membre de la ligne qui marque ou qui couvre ? R78 vaut-elle pour l'équipe sans ballon seulement ? Deux joueurs peuvent-ils marquer le même adversaire ?
- **T4. Remises en jeu.** Y a-t-il un défenseur désigné pendant un ballon mort, ou sur le tireur qui porte le ballon vers le lieu de la remise (R93) ? Au cran 5, le rayon de sortie vaut 12 m, plus que `remise.distance_adverse`. Peut-on tacler un tireur de remise ?
- **T5. R81.** « À portée » : quelle distance la Physique contrôle-t-elle pour chaque geste ? Quel est le lieu du duel (champ `position`) ? Que se passe-t-il si le porteur dribble un adversaire pendant qu'un autre le tacle au même pas ?
- **T6. R82.** A dépend de la tactique, que la Physique ne lit pas : le tableau de R87 doit dire que `TACLER` précise aussi A. Quel est le lieu de la faute ?
- **T7. R84.** Après `ballon_gagne` : le vainqueur attend-il `controle.delai` ? L'ancien porteur peut-il le tacler au pas suivant (le délai est compté par porteur) ? Un joueur éliminé s'arrête-t-il net ou en freinant, et contrôle-t-il un ballon qui lui arrive dessus ? Un dribble réussi : conduite vers D à quelle allure, jusqu'où, avec une ligne `conduite` ? « Hors délai de R84 » dans R80 : lequel des deux délais ?
- **T8. R85.** Le premier rebond d'un ballon lobé monte à 1,23 m, au-dessus de `ballon.hauteur_pied` (1,0 m) : y a-t-il un duel aérien après un rebond ? Lequel des deux joueurs porte la chance comparée au tirage ? Quelle issue reçoit la ligne `passe`, `centre` ou `degagement` terminée par une tête, et qui est `touche_par` ? Un joueur signalé hors-jeu qui dispute le duel arrête-t-il le jeu ?
- **T9. R86.** Dans quel flux est tiré z ? « Partenaire le plus proche » : du vainqueur, lui exclu ?
- **T10. Pas de situation à geste forcé pour l'étape 2.** S31 à S35 passent toutes par la Décision : la Physique des duels ne peut pas être vérifiée seule. Il faut la mise en place de `s31-force`, `s33-force`, `s34-force`, `s34-force-surface`, avec tirages imposés, comme S42.
- **T11. Aucun programme de calcul pour S29 à S38.** Ces nombres sont faits à la main ; S29 à S34 et S36 à S38 n'ont pas été relues depuis le ballon naturel ; S32 repose sur trois hypothèses ; S35 est « à relire ». Il faut `calculs/defense.py`.
- **T12. Les situations de l'étape 1 une fois la défense construite.** Seules S05, S06 et S36 sont traitées. Pour S08 à S15, S18 à S28 et S40 à S42 : dire lesquelles gardent leur constat.
- **T13. Joueur déplacé par la situation.** En S34, la victime est déplacée par le fichier : va-t-elle tirer le coup franc ? En S29, S31 et S32, que fait le porteur déplacé une fois le ballon perdu ?

Hors de la spécification du moteur, pour `design-equilibrage` (tâche 2.0b) : les trois lignes de seuils ; et le risque déjà écrit pour `NSO-C8` (très peu de duels aériens aux valeurs de départ, donc des paquets à égalité).

**Ce qui mène au verdict.**

1. Après 2.5b, le cycle 1 de l'étape 2 : `./simu lot --matchs 1000`, quinze scénarios, lancé sans rien modifier.
2. Les cycles de 2.6. Chaque cycle : la Qualité lit les rouges, `design-equilibrage` propose des valeurs de `agents.json` (jamais un seuil), un développeur corrige si une règle est en cause, le lot est relancé, une ligne entre dans `qualite/cycles-de-correction.md`.
3. La règle des trois cycles s'applique aux vingt-trois tests : quatorze de sens de l'étape 1, six à fourchette (comptés à partir d'ici, décision de Raphaël du 2026-12-10), trois de l'étape 2. Trois cycles consécutifs sans test vert supplémentaire déclenchent le plan de repli.
4. Le verdict est rendu sur le tableau et sur l'essai de Raphaël : un match regardé avec `./simu rejouer --graine 42`.

À la fin de l'étape 2 : le verdict. Soit les étapes 3 à 7 du moteur à agents, soit le module Match.Zones. Dans les deux cas restent : le Noyau, les Données, le contrat, l'enveloppe du journal, les commandes, le Lot et le tableau. En cas de repli, tout le socle ne reste pas (voir le verdict) : la Visionneuse est réécrite pour montrer des zones, et les mesures tirées des positions sont perdues, avec les tests qui s'appuyaient sur elles.

### Après le verdict (ordre seulement)

1. L'essai de raccordement dans le moteur d'interface (une bibliothèque de simulation minuscule chargée dans un écran vide), puis la confirmation ou non de Godot par Raphaël.
2. Mise à jour de ce plan pour le Monde, le CalculRapide, la Saison et la Sauvegarde.
3. La suite de l'ordre de construction du doc (chapitre 28).

---

## Ce que le socle a établi

Reporté en 0.4 depuis les rapports du socle (`memoire/seances/2026-12-10-socle/`). Les choix du développeur simulation et de l'affichage sont repris dans leurs sections (Modules, Contrat, Journal, Hasard, Lancer et tester). Ici, les 22 choix de `tech-outils` :

| Choix | Sort |
|---|---|
| 1. Lecteur du tableau des seuils dans Lot | **Changé** : il passe dans Données (préférence du CTO, module prévu par ce plan), tâche 1.0b. Aucune empreinte ni aucun affichage ne bouge |
| 2 à 6. Forme du fichier des seuils, nombres, colonne `scenario`, colonne `etape` | Acceptés (section « Les seuils »). La colonne `scenario` à deux noms est remplacée par la forme « premier puis second » à la tâche 1.5b |
| 7. Écart typique de la série entière (division par N) | Accepté ; à confirmer par `design-equilibrage` pour `FRA2` |
| 8, 9, 12, 14. Mesures en entiers, catalogue dans Mesures, deux cas NON MESURÉ de plus, `matchs.csv` en entiers | Acceptés : c'est ce qui rend le tableau indépendant de la machine et du nombre de fils |
| 10. Les genres du moteur factice écrits dans Mesures | Accepté, avec son test de concordance. Les genres du moteur à agents y seront écrits de même |
| 11. Anomalies techniques : genre `anomalie_technique`, DÉFAUT, code 1 | Accepté, désormais testé au niveau de la commande (reprise R2) |
| 13, 15, 16, 17, 18. Dossier du lot, avancement, durée, fils, de 1 à 1 000 000 matchs | Acceptés |
| 19. Écarts avec la maquette 3 | Acceptés ; `jeu/LISEZMOI.md` fait foi |
| 20. Seuils d'essai posés pour 1 000 matchs | Accepté, écrit dans le LISEZMOI |
| 21. Mesures surveillé par le test des noms interdits, pas Lot | Accepté |
| 22. Le poids du journal | Traité : section « Le poids », plafond de 150 Mo |

---

**Formes fixées par la tâche 1.0a (acceptées par le CTO le 2026-12-10)** : le fichier de situation tel que le lit `jeu/src/Donnees/LectureDesSituations.cs` ; dans l'en-tête du journal, `zones` (x, y, limite_relance) et `situation.affichage` ; les unités de `agents.json` écrites en clair (« mètres »).

**Formes fixées par la tâche 1.1 (acceptées par le CTO le 2026-12-10)** : le module `Match.Agents.Physique` existe dès 1.1 (squelette) ; la liste R88 est calculée par Données et passée au moteur par la commande, car `Match.Agents` n'appelle pas Données ; un joueur figé a un `motif` à `null` ; une `anomalie_technique` a l'issue `refusee` et deux champs, `action` et `raison` ; le premier pas joué est le pas 1, qui décide sur l'état du pas 0.

## Réponses aux demandes de la spécification

Les dix-sept demandes de `specs/moteur-de-match/01-etapes-1-2.md` (« Demandes à la Technique »), et la demande de la liste des tests (`specs/equilibrage/01-tests-decidables-etapes-1-2.md`), dont cinq tests dépendent aussi des demandes 12 et 13.

| N° | Demande | Réponse | Où dans le code |
|---|---|---|---|
| 1 | `equipe` sur tout événement | **Acceptée, déjà faite** par le socle : champ commun, après `joueur` | `src/Match.Contrat/Lignes.cs` (`Evenement.Equipe`), `EcritureDuJournal.cs` |
| 2 | `pas_fin` et ordre d'écriture | **Acceptée** ; ordre fixé (« Le format », l'ordre des lignes) | Champ propre (`Evenement.ChampPropre`) ; écrit par `Match.Agents.Physique` |
| 3 | Motif, geste, état du ballon, porteur dans la trame | **Acceptée**, avec plafond de poids | Champs ajoutés de `JoueurDeTrame` et `BallonDeTrame` (`Lignes.cs`) ; écrits par `Match.Agents` |
| 4 | Situations de test | **Acceptée** : champ `depart`, fichiers `donnees/situations/`, commande `situation` | `Entree.cs`, Données, `Match.Agents` (impositions), `Commande`, Visionneuse |
| 5 | Réglages non lus : clé obligatoire, `null` permis, forme non contrôlée | **Acceptée** | `src/Donnees/LectureStricte.cs` |
| 6 | Trois flux nommés, loi normale plafonnée à ±3 | **Acceptée** ; flux déjà là, loi normale en 1.0a | `src/Noyau/Hasard.cs`, `Maths.cs` |
| 7 | `regard` | **Reportée à l'étape 3** : retiré de l'intention | `Match.Agents.État` (ne le crée pas) |
| 8 | Visionneuse de vérification | **Acceptée**, tâche 1.2b ; ce plan ajoute à l'en-tête `gardien_provisoire` et `zones` pour qu'elle ne calcule aucune règle | `src/Visionneuse/` (`FabriqueDePage.cs`, `modele/visionneuse.js`) |
| 9 | `base` par défaut au premier match complet | **Acceptée**, tâche 1.4c2 | `donnees/par-defaut.json` ; tests qui supposent le factice |
| 10 | Joueurs d'essai à dix-sept champs | **Acceptée** | Données (lecture des équipes), `donnees/equipes/` |
| 11 | Les 183 valeurs du moteur `agents` | **Acceptée**, d'un coup en 1.0a | `donnees/reglages/agents.json` |
| 12 | `ligne_defensive`, `meneur_ligne`, `ligne_du_milieu` dans l'en-tête | **Acceptée**, tâche 1.3 | `EquipeDEntete.ChampsAjoutes` ; calculés par `Match.Agents.Décision` |
| 13 | `gardien` dans l'en-tête | **Acceptée**, tâche 1.1 | Idem |
| 14 | `carte_de_valeur` dans l'en-tête | **Acceptée**. Réserve : la visionneuse recopie la formule de R34 pour dessiner le calque ; la Qualité compare quelques points du calque au calcul de la spécification (S15, S41) | `Entete.ChampsAjoutes` ; Visionneuse |
| 15 | `sorte`, `vise_but`, `pour` | **Acceptée** ; aucun journal à convertir ; les noms réservés sont refusés comme champs propres (1.0a) | `EcritureDuJournal.cs` |
| 16 | Motifs `conduite` et `temporisation` | **Acceptée** | Liste des motifs, `Match.Agents.État` |
| 17 | `equipe` dans les champs propres en attendant l'enveloppe | **Sans objet** : l'enveloppe le porte déjà (demande 1). Le moteur l'écrit une seule fois, en champ commun | — |
| Liste des tests | Lot à deux scénarios, règle des dix paquets (« Ce qu'un test qui compare deux scénarios demande de plus à l'outil ») | **Acceptée**, tâche 1.5b (section « Les seuils ») | `Lot`, `Mesures`, Données |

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

**Réglé depuis la 0.3, pour mémoire.** Le moteur factice et le socle : validés par toi sur ton Mac. Ton Mac (puce Apple, macOS 27.2) : il fait tourner le kit 10.0.405 et retrouve les mêmes empreintes que Linux. Le point dans les nombres (`993.66`) : tranché par toi. L'ordre en série : appliqué.

**Ce qui reste à valider :**

1. **Le compteur de cycles** (inchangé depuis la 0.3, aussi dans `memoire/questions-ouvertes.md`). Proposition : tenu par l'équipe Qualité dans `qualite/cycles-de-correction.md` ; un cycle ne compte comme progrès que s'il bat le meilleur nombre de tests verts déjà atteint à cette étape. D'accord ?
2. **Le repli garde la même porte, pas les mêmes positions** (inchangé depuis la 0.3, aussi dans `memoire/questions-ouvertes.md`). En cas de repli, la page aux pastilles serait à refaire et les mesures tirées des positions perdues. L'accepter tel quel, ou le repasser au board ?
3. **La place sur ton disque.** Chaque match que tu regardes laissera bientôt jusqu'à 150 Mo dans `jeu/sorties/`. Proposition : rien ne s'efface tout seul ; une commande `./simu nettoyer` vide ce dossier quand tu veux, et un message te prévient au-delà de 2 Go. D'accord, ou préfères-tu un effacement automatique des plus vieux matchs ?
4. **Commencer le code de l'étape 2 avant tes deux derniers essais de l'étape 1** (ajouté le 2026-12-11). Ce plan dit qu'une étape ne commence pas avant que la précédente soit constatée, et deux fiches t'attendent : le ballon naturel et le tableau des vrais tests (1.5b). Tu as dit « on continue les étapes, je validerai en rentrant ». Proposition : on fait tout de suite ce qui n'est pas du code (tâches 2.0a et 2.0b) et la tâche 2.1, qui ne change rien à ce que tu vois ; la tâche 2.2a, la première qui change le match, attend tes deux fiches cochées. Autre option : tout attend ton retour.
5. **Le découpage de l'étape 2 en dix tâches, dont cinq essais pour toi** (après 2.2a, 2.2b, 2.3c, 2.4, 2.5b). Autre option : un seul essai à la fin de 2.4, plus rapide pour toi, mais un défaut vu ce jour-là ne dirait pas de quelle tâche il vient.
6. **Les règles de défense que tu n'as pas encore validées** : l'alignement de la ligne, le marquage et la couverture (R77 à R79, marquées « à valider » dans la spécification) et la définition d'un duel. Proposition : tu les juges en les voyant, aux essais de 2.2b et de 2.3c, plutôt que sur le papier.

---

## Tenue de ce plan

- Ce plan se met à jour quand la réalité change : un plan faux est pire que pas de plan (skill `plan-technique`).
- Mises à jour encore prévues : à la fin de chaque tâche de l'étape 1 si la réalité s'écarte du plan ; au premier match complet (poids réel du journal, vitesse réelle) ; après le verdict (Monde, Saison, Sauvegarde, Interface).
- Chaque changement important laisse une note dans `technique/decisions/`.

**Historique.**

| Version | Date | Ce qui a changé |
|---|---|---|
| 0.1 | 2026-12-10 | Première version, par `tech-architecte` |
| 0.2 | 2026-12-10 | Reprise après la relecture du CTO |
| 0.3 | 2026-12-10 | Reprise après le contrôle de la Qualité ; choix des technologies validé |
| 0.4 | 2026-12-10 | Reprise après le socle. En-tête : faits constatés, point décimal. Technologies : bibliothèque de tests et version figée constatées. Modules : rôle du Noyau (arbre de valeurs, JSON), lecteur des seuils vers Données, impositions des situations dans la boucle. Contrat : terrain dans `conditions`, pas par seconde en réglage, champ `depart`, déclarations de `IMoteurDeMatch`, gestes confirmés, `regard` reporté, situations de test. Journal : `equipe` commun, ordre des lignes, contenu de la trame, champs d'en-tête des demandes 8, 12 à 14, sens d'attaque dans `debut_de_periode`, empreinte hors en-tête, aucun réel libre, poids mesuré, plafond, ménage de `sorties/`. Arborescence : `donnees/situations/`, `sorties/situations/`. Données : 17 champs, 183 valeurs, non lus à `null`. Seuils : lot à deux scénarios. Hasard : algorithmes du socle, graine jusqu'à 2^53 − 1, loi normale, rejeu Linux et Mac constaté. Lancer et tester : codes de sortie, cas de `rejouer`, page, coût du lot, `situation`, `nettoyer`. Nouvelles sections : « Ce que le socle a établi », « Réponses aux demandes de la spécification ». Ordre : étape 1 découpée en douze tâches. À valider : trois points |
| 0.4, retouche | 2026-12-10 | Avant la tâche 1.4c, d'après les relectures du CTO des tâches 1.4a et 1.4b. Liste d'actions : option `sans_freinage` du déplacement ; ce que la Décision voit de ce que la Physique retient ; phrase sur le contact corrigée. Journal : contrat d'un événement à issue différée (les Mesures ne trient pas). Ordre de construction : 1.4c coupée en 1.4c1 et 1.4c2, avec leur détail et ce qui manque dans le dépôt |
| 0.4, étape 2 | 2026-12-11 | Ordre de construction : l'étape 2 découpée en tâches 2.0a à 2.6, ce que chacune lit et ce qui manque dans le dépôt, treize trous de la spécification pour `design-technique`, ce qui mène au verdict. À valider : trois points ajoutés (4 à 6) |
