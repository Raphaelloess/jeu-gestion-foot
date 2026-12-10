# Vérification : le guide d'installation (version 2, 47 étapes)

Fiche de mission : `memoire/missions/2026-12-10-guide-installation.md`.
Livrable contrôlé : `operations/guides/01-installer-le-necessaire.md` (611 lignes, état du 2026-12-10 à 12 h 09, inchangé pendant le contrôle).
Contrôle fait le 2026-12-10 par `qualite-verificateur`, sur la consigne A de `chef-bon-sens`.

## Les verdicts

| Sur quoi | VERDICT | En une phrase |
|---|---|---|
| **CONTENU** | **À REPRENDRE**, en une passe courte | Les 47 renvois et tous les comptes sont justes, aucune commande ne supprime ; mais l'étape 42 laisse Raphaël chercher seul une application que le guide lui a dit de ne pas ranger, quatre autres étapes le font deviner, deux étapes n'ont pas de « Tu dois voir », et le titre « CE QUE ÇA COÛTE : rien » couvre une ligne « non vérifié ». |
| **SOURCES** | **NON VÉRIFIABLE** | 3 pages sur 31 se sont ouvertes (un seul site) : toutes trois CONFIRMÉES. Les 28 autres sont INACCESSIBLES. Aucun CONTREDIT. |
| **ENSEMBLE** | **À REPRENDRE** | |

**Le tableau de l'étape 3 (quel macOS peut installer) repose sur une page que la Qualité n'a pas lue.** Les pages [6] et [7] sont toutes deux inaccessibles depuis ma session.

Je n'ai rien corrigé. Je n'ai rien installé. Je n'ai rien confirmé de mémoire. Je n'ai pas consulté la mémoire utilisateur.

**Constat (pas une décision) : ce que Raphaël peut suivre aujourd'hui sans rien risquer.** La partie 1 seulement, étapes 1 à 4 : deux clics dans le menu Pomme et deux lectures. Rien n'est téléchargé, rien n'est installé, rien n'est tapé, aucun mot de passe n'est demandé. Si la fenêtre diffère, la règle de la ligne 5 l'arrête. Le résultat (version de macOS, puce) répond à la question ouverte de `memoire/questions-ouvertes.md`, ligne 34. À partir de l'étape 7, un fichier est téléchargé ; à partir de l'étape 9, un programme est installé dans un dossier du système, avec le mot de passe du Mac, sur la foi d'un tableau (étape 3) que la Qualité n'a pas pu recouper, et sa désinstallation ne se fait qu'avec le CEO.

---

## Ce que j'ai réellement fait

### Fichiers lus

- En entier : `memoire/contexte-jeu.md` ; la fiche ; le guide (lignes 1 à 611) ; `.claude/skills/guide-d-installation/SKILL.md` ; `memoire/seances/2026-12-10-guide-installation/chef-operations.md` et `ops-poste.md` ; la consigne A.
- En partie : `technique/plan-technique.md` (lignes 1 à 54 et 518 à 702 : tête, « Technologies retenues », « Version figée », « Lancer et tester », plus la ligne 794) ; `technique/decisions/2026-12-10-choix-des-technologies.md` (section 4 partie .NET, sections 11 à 13) ; `qualite/rapports/2026-12-10-verification-plan-technique.md` (lignes 1 à 60, pour la forme des verdicts).
- Non ouvert, comme demandé : `specs/`.

### Commandes lancées dans le dépôt (lecture seule)

- Compte des étapes : 47 lignes de la forme `**N. `, numérotées de 1 à 47 sans trou ni doublon.
- Compte des « Tu dois voir » par étape : un pour chaque étape, sauf les étapes 3 et 47 (zéro).
- Cadres gris : 7 (lignes 81, 154, 184, 324, 366, 508, 516).
- Recherche des mots `sudo`, `rm`, `curl`, `brew`, `wget`, `bash`, `sh`, `pip`, `npm`, `apt`, `port`, `script`, `gestionnaire` : un seul résultat, ligne 549, « sans gestionnaire de paquets ni script » (une négation).
- Recherche de « à compléter », « TODO » et de lignes laissées en suspens : aucun résultat. Le fichier se termine sur le point 17 de sa dernière liste.
- Relevé de chaque « étape N » (47 mentions), de chaque « ligne X », de chaque numéro entre crochets (31 numéros distincts) et des lignes du tableau des pages (31).
- Racine du dépôt : `CLAUDE.md` présent, `memoire` présent, `jeu` absent, `jeu/simu` absent. `.git/HEAD` : `ref: refs/heads/main`.
- Recherche, dans `memoire/` et `technique/`, d'une trace écrite de deux phrases du guide (voir contrôle 8).

### Essai réel des commandes `dotnet`, sur Linux (Ubuntu 24.04.5, x86_64)

Lancées depuis un dossier neuf hors du dépôt (`/tmp/essai-qualite-dotnet.uGSKcx`).

| Commande | Ce qui s'est affiché |
|---|---|
| `command -v dotnet` | `/usr/bin/dotnet` |
| `dotnet --version` | `10.0.115` |
| la même, avec `DOTNET_CLI_HOME` pointé sur un dossier vide | `10.0.115`, seul, sans aucune ligne avant. Le dossier est resté vide |
| `dotnet --list-sdks` | `10.0.115 [/usr/lib/dotnet/sdk]` |
| `dotnet --list-runtimes` | `Microsoft.AspNetCore.App 10.0.15 [/usr/lib/dotnet/shared/Microsoft.AspNetCore.App]` puis `Microsoft.NETCore.App 10.0.15 [/usr/lib/dotnet/shared/Microsoft.NETCore.App]` |

Les commandes `./simu` n'ont pas été lancées : aucun code du jeu n'existe. Elles sont jugées écrites.

### Sources : un essai par site

Commande, adresse seule, aucun nom de projet ni de personne :
`curl -sS -L --max-time 40 -o <fichier> -w 'code=%{http_code}\n' <adresse>`. Pages rangées dans `/tmp/pages-qualite-guide.iNGgX6`, hors du dépôt ; je n'y ai cherché que du texte. Aucun installateur téléchargé.

| Site | Page essayée | Résultat |
|---|---|---|
| dotnet.microsoft.com | [4], [5] (deux adresses), [11] | code 200, quatre fois |
| support.apple.com | [1] | `curl: (56) CONNECT tunnel failed, response 403` |
| learn.microsoft.com | [6] | même erreur |
| docs.github.com | [22] | même erreur |
| desktop.github.com | [20] | même erreur |
| github.com | [7] | code 403. Le message dit que l'accès à ce dépôt n'est pas ouvert pour cette session |

Le relais réseau précise, pour les quatre premiers refus : « this session's network settings don't allow this host ». Aucun second essai, aucun contournement.

---

## Constats, contrôle par contrôle

### 1. Existence et format : conforme

- Fichier complet, 611 lignes, sans blanc.
- L'avertissement « Ce guide n'a été essayé sur aucun Mac. Raphaël est le premier à le suivre. » est à la ligne 3, avant toute étape, suivi de la marche à suivre si un écran diffère (ligne 5).
- Rubriques du skill : À QUOI ÇA SERT (l. 12), CE QU'IL TE FAUT AVANT (l. 14), SI ÇA COINCE (l. 453), POUR DÉSINSTALLER (l. 470), VÉRIFIÉ LE (l. 553, avec date, versions et 31 liens). Toutes présentes.

### 2. Les sept critères de la fiche

| N° | Jugement | Où | Détail |
|---|---|---|---|
| 1 | **Rempli** | l. 35-71 | Menu Pomme, « À propos de ce Mac », version, puce ; conduite si macOS est trop ancien (l. 50, l. 58). Réserve : les pages d'Apple [1] [2] n'ont pas été lues par la Qualité |
| 2 | **Rempli en partie** | l. 79-126 | Voir ci-dessous |
| 3 | **Rempli** | l. 134-162 | Terminal, `dotnet --version`, forme attendue, remède si « command not found ». Réserve : étape 10 (contrôle 9) |
| 4 | **Rempli en partie** | l. 172-425 | Méthode comparée et retenue, récupération, mise à jour, Terminal dans le dossier : tout y est. Trous : premier écran de GitHub Desktop (l. 213), champ « Local Path » (l. 280, 304), cas « rien de nouveau » (l. 405), et l'étape 42 (contrôle 9) |
| 5 | **Rempli en partie** | tout le guide | 45 étapes sur 47 ont un « Tu dois voir » ; il manque aux étapes 3 (l. 43) et 47 (l. 419). Les cinq commandes ont chacune leur phrase. La conduite « si on voit autre chose » est écrite une fois pour toutes (l. 5, et ligne J l. 466), et en propre dans 20 étapes |
| 6 | **Rempli** | l. 429-449 | Le titre est celui de la fiche. Le socle est dit inexistant. Les trois commandes sont rappelées « à venir, non testées », hors étapes |
| 7 | **Rempli en partie** | l. 528-535 | Voir ci-dessous |

**Critère 2, le détail.**

- Confirmé par moi sur la page officielle : l'adresse, le titre, la partie « Build apps - SDK », le premier bloc, le fichier selon la puce, le nom des deux fichiers (voir Sources).
- « Non vérifié », et la fiche le permet : chaque écran de l'installateur, leur nombre, leurs boutons, l'écran de fin, la demande du mot de passe (l. 114, 118, 120, 126) ; l'endroit où le navigateur range le fichier (l. 112). La page [5], que j'ai lue, dit seulement « run the installer and complete the steps » : elle ne décrit aucun écran, le guide dit vrai.
- Ce qui manque sans être signalé :
  - étape 8 (l. 110) : « ouvre le fichier téléchargé », sans dire par quel geste, ni comment atteindre le dossier « Téléchargements ». Le Finder n'est présenté qu'à l'étape 36 ;
  - étape 7 (l. 108) : « Vérifie le nom du fichier », sans dire où ce nom se lit, ni quoi faire s'il ne contient pas le bon mot ;
  - étape 9 (l. 123) : « tu avances », sans dire par quel bouton ; et la règle d'arrêt « si un écran te demande de choisir entre plusieurs options » (l. 124) ne dit pas ce qui compte pour une option. Un écran à deux boutons en est-il une ? Raphaël ne peut pas le savoir.

**Critère 7, la ligne « non vérifié » sous le titre « rien ».** Le titre (l. 528) affirme plus que le tableau ne prouve. Trois lignes sur quatre sont sourcées. La quatrième (l. 535, compte GitHub et dépôt privé) dit elle-même que le prix n'a pas été relu. La fiche demande « aucun coût, ou alors chiffré » : cette ligne n'est ni l'un ni l'autre. Circonstance : le compte et le dépôt existent déjà, le guide ne crée aucune dépense nouvelle. Écart mineur, mais réel : à reprendre (lire la page des tarifs, ou borner le titre à « rien de nouveau »).

### 3. Les cinq points de reprise, et les exigences f, g, i, k

| Point | Traité ? | Où |
|---|---|---|
| 1. Ligne 27 contredite, cadre qui supprime | **Traité** | l. 27 réécrite ; plus aucun `sudo` ni `rm` dans le guide |
| 2. Numéro de kit ; étiquettes mal placées | **Traité**, avec une réserve | l. 91-93 et l. 53-56. « À VALIDER PAR RAPHAËL » ne reste que sur GitHub Desktop (l. 176, 549). Réserve : les deux phrases qui remplacent les étiquettes n'ont de trace nulle part (contrôle 8) |
| 3. Afficher le dossier personnel | **Traité en partie** | Étapes 31 et 37, raccourci tiré de [29]. Dans la fenêtre de choix : « non vérifié » (l. 290), avec règle d'arrêt (l. 294) |
| 4. « Tu dois voir » manquants | **Traité** | Étapes 29 (l. 274) et 44 (l. 400). Les étapes 3 et 47 n'en ont pas : le chef ne les avait pas citées |
| 5. Engagement du CEO à chaque envoi | **Traité en partie** | L. 415 : le CEO n'a plus à nommer un fichier, mais doit toujours dire « dans son message ce qui a changé ». L'engagement demeure : il est à tenir par le CEO, et n'est écrit dans aucun protocole |
| f. Où ranger le dépôt ; Terminal dans le dossier | **En partie** | Étapes 30 à 32 et 34 à 41 ; contrôle `ls` (l. 370). Non vérifié : l'emplacement par défaut, et l'ajout du nom au chemin (l. 304) |
| g. Mettre à jour | **En partie** | Gestes : étapes 42 à 45. Du nouveau : l. 404. Rien de nouveau : « non vérifié », conduite écrite (l. 405). Refus : étape 47 |
| i. Désinstaller | **Traité** | L. 489-524 : procédure décrite, aucune commande qui supprime, toujours avec le CEO |
| k. Mots, une action par étape, phrases | **En partie** | Voir contrôles 4 et 10 |

### 4. Les 47 étapes, une par une

Compte : 47 étapes. 45 ont un « Tu dois voir ». Étapes en défaut : 12.

| Étape | Défaut |
|---|---|
| 3 | Pas de « Tu dois voir ». Le tableau tient lieu de conduite |
| 5 | Deux gestes : ouvrir le navigateur, aller à l'adresse |
| 7 | Une vérification ajoutée après le « Tu dois voir » (l. 108), sans lieu ni conduite |
| 8 | Geste d'ouverture et accès au dossier non dits |
| 9 | Tout l'installateur en une étape ; la fiche le permet, mais la règle d'arrêt est floue (contrôle 2) |
| 10 | Icône à cliquer non décrite, aucune autre voie, aucune règle d'arrêt propre |
| 17 | « Dans ton dossier de téléchargements » : comment y aller n'est pas dit |
| 24 | Trois gestes (deux champs, un bouton). L'auteur l'a signalé |
| 34 | Trois gestes par renvoi (étapes 10 à 12) |
| 42 | « Ouvre GitHub Desktop » : par où ? (contrôle 9) |
| 46 | Plusieurs gestes par renvoi, et le double-clic sur le dossier n'est pas dit |
| 47 | Ce n'est pas une action mais une panne ; pas de « Tu dois voir » |

Les étapes 4, 6 et 14 ajoutent une note à prendre : je ne les compte pas en défaut. 27 étapes n'ont pour conduite que la règle générale de la ligne 5 : je la juge suffisante partout où le « Tu dois voir » est précis.

### 5. Renvois et comptes : conforme, une réserve

- **Les 47 mentions « étape N »** (texte, SI ÇA COINCE, POUR DÉSINSTALLER, liste des « non vérifié ») désignent toutes la bonne étape. Les deux renvois « ligne A » (l. 162) et « ligne D » (l. 209) aussi. **Aucun renvoi faux.**
- Réserve, ligne G (l. 463) : « se déconnecter puis se reconnecter : refais les étapes 19 à 25 ». Ces étapes ne décrivent que la connexion. Le geste pour se déconnecter n'est écrit nulle part, et l'étape 21 annoncera des boutons « Sign Into » que Raphaël, déjà connecté, ne verra sans doute pas.
- Crochets : les numéros 1 à 31 sont tous employés au moins une fois ; le tableau a 31 lignes, sans trou. La ligne 5 porte deux adresses.
- Comptes : 47 étapes (l. 5) : juste. Cinq commandes (l. 27) : juste (`dotnet --version`, `cd`, `ls`, `dotnet --list-sdks`, `dotnet --list-runtimes`). Deux cadres d'adresse, étapes 5 et 15 : juste. 17 points « non vérifié » : la liste en a 17. Trois notes, trois méthodes : juste.
- La liste des « non vérifié » oublie deux mentions du texte : l'étape 33 (l. 308, ce que l'application affiche après « Clone ») et la ligne 487 (ce que deviennent les dépôts après le retrait de GitHub Desktop).

### 6. Commandes : conforme

| Ligne | Cadre | Phrase qui dit ce qu'il fait |
|---|---|---|
| 81 | adresse de la page .NET | oui (étape 5) |
| 154 | `dotnet --version` | oui (l. 152) |
| 184 | adresse de GitHub Desktop | oui (étape 15) |
| 324 | `cd ` | oui (l. 328) |
| 366 | `ls` | oui (l. 364) |
| 508 | `dotnet --list-sdks` | oui (l. 506) |
| 516 | `dotnet --list-runtimes` | oui (l. 514) |

Aucun cadre ne supprime ni ne demande de mot de passe. Aucun `sudo`, `rm`, `curl`, `brew`, script ou gestionnaire de paquets. Les deux gestes qui suppriment (corbeille, l. 476 et 484) sont des gestes à la souris, annoncés en gras avant.

### 7. Essai réel : la forme est conforme

- Étape 13 : un numéro en `10.0.`, sur une ligne. Conforme. Avec un dossier vide pour imiter un premier lancement, aucune ligne ne précède le numéro sur Linux ; le guide dit « il est possible que » : rien à redire.
- POUR DÉSINSTALLER : `numéro [dossier]` pour les kits, `nom numéro [dossier]` sur plusieurs lignes pour les moteurs. Conforme. Le kit et ses moteurs n'ont pas le même numéro (10.0.115 et 10.0.15 ici), comme le guide l'écrit l. 499.
- **Le numéro et les dossiers d'un Mac ne se contrôlent pas ici.**
- Étape 41 : `CLAUDE.md` et `memoire` existent à la racine du dépôt. Conforme.
- Étape 14 : le kit d'ici est bien le 10.0.115, différent du 10.0.405 de la page. Conforme.

### 8. Accord avec le plan technique

**Ce que le guide dit du plan : exact sur les quatre points.**

- Étape 6 (l. 93) : le plan 0.3 fige .NET 10 et un numéro de kit minimal, pas un numéro exact. Exact (plan, l. 48).
- Étape 14 (l. 166) : les deux machines n'ont pas le même numéro. Exact (plan, l. 48). La suite, « l'équipe Technique doit connaître ton numéro exact », n'est pas dans le plan : c'est un ajout du guide.
- Étape 32 (l. 300) : `cd ~/jeu-gestion-foot/jeu`. Exact (plan, l. 557).
- Les trois commandes : identiques, caractère pour caractère, à celles du plan (l. 577-585).

**Deux phrases du guide sans trace écrite.** « Réponse de l'équipe Technique, transmise par le CEO » (l. 93) et « Décision du CEO pour ce guide : la page officielle la plus récente fait foi » (l. 53, 557). Je n'en ai trouvé la trace ni dans `memoire/questions-tranchees.md`, ni dans le journal, ni dans `technique/`. La seconde ouvre l'installation aux Mac sous macOS 27 ; le chef avait d'abord demandé de retenir la liste « la plus stricte ». Hors de ma spécialité : je le signale, je ne juge pas le choix.

**Ce que le guide rend faux ou périmé dans le plan** (je n'ai pas touché au plan) :

1. Plan, l. 568 : « L'emplacement du dépôt sur le Mac de Raphaël n'est écrit nulle part : le guide de `ops-poste` donnera la commande exacte. » Périmé : le guide fixe l'emplacement (étape 32), et ne donne pas de commande pour `jeu/` (l. 441, « à venir »).
2. Plan, l. 36 (« un seul installateur pour Raphaël ») et l. 570 (« Rien d'autre à installer ») ; note de décision, section 13, point 1 (« un seul programme gratuit »). Faux si GitHub Desktop est validé : cela fait deux.
3. Note de décision, section 13, point 1 : « tu cliques sur "Continuer" jusqu'au bout ». Le guide établit qu'aucune page lue ne donne le texte des boutons.
4. Plan, l. 48 : « le kit du jour (10.0.405) ». La page propose 41 blocs de kits, dont 10.0.405 en premier et 10.0.116 en deuxième. La règle « prendre le premier » n'est écrite que dans le guide.
5. Plan, l. 794, et `memoire/questions-ouvertes.md`, l. 34 : ils ne connaissent pas la décision sur macOS 27.

### 9. Lecture à blanc

Endroits où Raphaël doit deviner, ou bien où un « non vérifié » tombe sans règle d'arrêt :

- **Étape 42 (l. 384), le plus net.** « Ouvre GitHub Desktop. » L'étape 18 lui a dit « Ne déplace rien pour l'instant » (l. 215), et le guide n'y revient jamais : l'application est restée dans le dossier de téléchargements (le guide l'écrit lui-même l. 482). Rien ne dit comment la retrouver, ni quoi faire s'il ne la trouve pas. Or cette partie est « à refaire à chaque fois ».
- **Étape 9.** Installateur non décrit : c'est signalé, et une règle existe. Mais « tu avances » ne nomme aucun bouton, et « plusieurs options » n'est pas défini. Autre flou : le mot de passe est permis « dans la fenêtre de l'installateur » (l. 118) ; si la demande arrive dans une fenêtre à part, Raphaël ne sait pas si la permission vaut.
- **Étape 10.** L'icône Spotlight n'est pas décrite, et c'est elle qu'il faut cliquer. Aucune autre voie, aucune règle d'arrêt propre.
- **Étapes 8 et 17.** Atteindre le dossier de téléchargements, ouvrir un fichier : gestes non dits.
- **Étapes 18 et 19.** Premier écran non décrit : c'est signalé, et la règle est claire (ne rien cliquer, passer par la barre des menus). L'étape 19 sert de contrôle. Si une question bloque la fenêtre, la ligne J l'arrête. Suffisant. Reste que « tu peux accepter » (l. 207) ne nomme pas le bouton.
- **Étapes 31 et 32.** Deux « non vérifié » de suite, mais chacun a sa règle d'arrêt (l. 294, l. 304), et le contrôle sur « Local Path » est solide. Suffisant. Raphaël a de bonnes chances d'être arrêté ici.
- **Étape 29, repli par l'onglet « URL » (l. 276).** « Colle l'adresse » : dans quel champ, et les étapes 30 à 33 valent-elles ensuite ? Non dit.
- **Étape 13.** « Il devrait être le numéro noté à l'étape 6 » : rien n'est dit s'il commence par `10.0.` mais diffère.
- **Désinstallation de GitHub Desktop (l. 482-485).** Une seconde numérotation de 1 à 4 : « je suis à l'étape 3 » devient ambigu.

### 10. Règles et contraintes

- Installateurs officiels seulement : conforme à la lecture (un `.pkg` du site de Microsoft, confirmé ; un zip du site de GitHub, non lu).
- Le moins d'outils possible : GitHub Desktop est un outil en plus, et il est bien « À VALIDER PAR RAPHAËL », deux fois (l. 176, 549). Le chef proposait aussi de lui soumettre « désinstaller .NET : jamais seul » ; le guide l'impose (l. 491) sans l'étiqueter.
- Hors mission : Godot et l'éditeur de code ne figurent que dans « ne couvre pas » (l. 446-447). Aucune étape. Conforme.
- Règles fixes du projet : rien à redire. Les seuls noms réels sont ceux des éditeurs de logiciels.
- Mots nouveaux, sondage sur dix : six expliqués à leur première apparition (dépôt, kit de développement, commande, Arm64, onglet, branche) ; trois expliqués plus tard (installateur : l. 25, expliqué l. 106 ; Finder : l. 290, expliqué l. 334 ; chemin : l. 302, expliqué l. 350) ; un jamais (socle, l. 12). Hors sondage : « moteurs d'exécution » et « lanceur » (l. 497) ne sont pas expliqués.

---

## Sources : le classement des 31 pages

| Pages | Classement | Ce que j'ai lu |
|---|---|---|
| [4] | **CONFIRMÉ** | Titre « Download .NET 10.0 » ; « 10.0.16 », « Latest release date : December 8, 2026 » ; « Build apps - SDK » ; premier bloc « SDK 10.0.405 », deuxième « SDK 10.0.116 » (le numéro n'a pas changé depuis ce matin) ; colonnes « OS », « Installers », « Binaries » ; ligne macOS : « Arm64 (Apple Silicon) » et « x64 (Intel) », dans les deux colonnes, comme le guide en avertit ; la phrase « includes everything you need to build and run .NET applications » |
| [5], deux adresses | **CONFIRMÉ** | « Thanks for downloading .NET 10.0 SDK (v10.0.405) - macOS Arm64 Installer! » (et « x64 ») ; « If your download doesn't start after 30 seconds, click here to download manually » ; `dotnet-sdk-10.0.405-osx-arm64.pkg` et `dotnet-sdk-10.0.405-osx-x64.pkg` ; « When the installer completes, open a new terminal » |
| [11] | **CONFIRMÉ** | « There are no licensing costs, including for commercial use. » |
| [1] [2] [3] [12] [13] [14] [15] [16] [29] [30] [31] | **INACCESSIBLE** | support.apple.com refusé |
| [6] [8] [9] [10] | **INACCESSIBLE** | learn.microsoft.com refusé |
| [7] | **INACCESSIBLE** | github.com, code 403 |
| [17] [18] [19] [21] [22] [23] [24] [25] [26] [27] [28] | **INACCESSIBLE** | docs.github.com refusé |
| [20] | **INACCESSIBLE** | desktop.github.com refusé |

Bilan : 3 CONFIRMÉ, 0 CONTREDIT, 0 PASSAGE INTROUVABLE, 28 INACCESSIBLE, 0 NON ESSAYÉE.

**Versions de macOS acceptées :** aucune des pages lues ([4], [5], [11]) n'en dit un mot.

Faits prioritaires :

| Fait | Pages | État |
|---|---|---|
| Le fichier selon la puce | [4] [5] | **CONFIRMÉ** |
| Les macOS acceptés | [6] [7] | non lu |
| Les gestes de GitHub Desktop | [18] [21] [22] [23] | non lu |
| La désinstallation du kit | [10] | non lu |
| La gratuité | [11] confirmé ; [17] non lu | à moitié |

---

## À reprendre

Par l'auteur (`ops-poste`). Aucun point ne demande de refaire le guide.

1. **Étape 42 (l. 384) et étape 18 (l. 215).** Dire comment rouvrir GitHub Desktop, alors que l'application n'a pas été rangée ; ou trancher la question du rangement. Attendu : un geste précis, un « Tu dois voir », et la conduite si l'application ne se trouve pas.
2. **Étapes 8 et 17 (l. 110, 201).** Dire comment atteindre le dossier de téléchargements et par quel geste ouvrir le fichier ; sinon l'écrire « non vérifié » avec une règle d'arrêt.
3. **Étape 10 (l. 138-140).** L'icône à cliquer n'est pas décrite. Attendu : une description lue sur une page officielle, ou une autre voie lue de même, ou une règle d'arrêt propre.
4. **Étape 9 (l. 118-124).** Préciser la règle : ce qui compte pour « plusieurs options », et si le mot de passe peut être tapé quand la demande arrive dans une fenêtre à part.
5. **Étape 7 (l. 108).** Dire où lire le nom du fichier, et quoi faire s'il ne contient pas le bon mot.
6. **Étapes 3 et 47.** Ajouter un « Tu dois voir » à l'étape 3 ; sortir l'étape 47 de la suite numérotée (c'est une panne), ou lui en donner un.
7. **CE QUE ÇA COÛTE (l. 528-535).** Mettre le titre d'accord avec la ligne 535 : lire la page officielle des tarifs, ou borner le titre.
8. **Ligne G (l. 463).** Écrire le geste pour se déconnecter, ou renvoyer au CEO.
9. **Liste des « non vérifié » (l. 595-611).** Y ajouter l'étape 33 (l. 308) et la ligne 487.
10. **Mots.** Expliquer « installateur », « Finder » et « chemin » à leur première apparition ; « socle », « moteurs d'exécution » et « lanceur » une fois.
11. **Mineur.** Étape 29, repli « URL » : dire où coller et quelle étape suit. Étape 13 : dire quoi faire si le numéro diffère de celui noté. Désinstallation de GitHub Desktop : éviter une seconde numérotation en 1, 2, 3, 4.

Pour le CEO, hors du guide :

- Enregistrer dans la mémoire la décision « la page la plus récente fait foi » et la réponse de la Technique sur les kits : le guide les cite, aucun fichier ne les porte.
- Faire suivre à l'équipe Technique les cinq points du contrôle 8 : le plan et la note sont à mettre d'accord avec le guide.
- L'engagement de la ligne 415 (dire dans chaque message ce qui a changé) est à tenir.

---

## Comment vérifier ce rapport sans lire de code

1. Ouvre le guide. Cherche « Tu dois voir » sous les étapes 3 et 47 : tu n'en trouves pas. Sous toutes les autres, oui.
2. Lis l'étape 18 jusqu'à « Ne déplace rien pour l'instant », puis l'étape 42 : rien ne dit où retrouver l'application.
3. Lis la rubrique « CE QUE ÇA COÛTE » : le titre dit « rien », la dernière ligne du tableau dit « non vérifié ».
4. Cherche le mot « sudo » dans le guide : aucun résultat.
5. Dans ton navigateur, ouvre l'adresse de l'étape 5. Tu dois voir le titre « Download .NET 10.0 », puis « Build apps - SDK », puis un premier bloc « SDK 10.0.405 » (ou un numéro plus récent), avec les colonnes « OS », « Installers », « Binaries ».
6. Pour lever le NON VÉRIFIABLE, deux voies : autoriser, pour une session de la Qualité, les sites support.apple.com, learn.microsoft.com, docs.github.com, desktop.github.com et le dépôt officiel de .NET sur github.com ; ou ouvrir toi-même les pages prioritaires du tableau de fin de guide. Ce que tu dois y voir : page 7, une liste de macOS avec 27, 26 et 15 ; page 6, une liste avec 26, 15 et 14 ; page 22, « Clone Repository », « Local Path », « Choose... » et « Clone » ; page 21, « Settings », « Accounts », « Continue With Browser » ; page 23, « Fetch origin » et « Pull origin » ; page 18, « Download for macOS » ; page 10, le dossier `/usr/local/share/dotnet/` ; page 17, « free, open source application ».

---

## Ce que ce rapport ne couvre pas

- Aucun essai sur un Mac. Aucune application graphique. Le numéro de kit et les dossiers d'un Mac.
- 28 pages sur 31, dont toutes celles d'Apple et toutes celles de GitHub : ce que le guide en tire n'a été ni confirmé ni contredit.
- Le contenu réel des écrans de l'installateur .NET et de GitHub Desktop : personne ne les a vus.
- L'adresse du dépôt du projet écrite dans le guide : je ne l'ai ni ouverte ni employée. Que la branche distante s'appelle `main` : je n'ai vu que la branche locale.
- Le bien-fondé du choix de GitHub Desktop, et de la décision sur macOS 27 : ce sont des décisions, pas des constats.
- `specs/` : non ouvert.
