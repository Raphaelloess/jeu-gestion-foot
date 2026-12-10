# Choix des technologies : note de décision du 2026-12-10

**État : VALIDÉE PAR RAPHAËL le 2026-12-10. Option A.** La simulation en C# sur .NET 10, la visionneuse du match en page HTML (`memoire/questions-tranchees.md`, première ligne). **Godot, pour les vrais écrans, n'est pas arrêté :** il reste à confirmer plus tard, après un essai de raccordement. Le plan `technique/plan-technique.md` (version 0.3) est écrit pour cette option.

Rédigée par `tech-architecte` pour la mission `memoire/missions/2026-12-10-plan-technique.md`. Les sections 1 à 12 sont la proposition telle qu'elle a été soumise ; elles gardent leurs mots (« recommandation », « proposition »). Reprise une fois le 2026-12-10, après le contrôle de la Qualité (`qualite/rapports/2026-12-10-verification-plan-technique.md`) : trois manques traités en sections 4 et 5 (deux faits marqués « non vérifié », un mot retiré), deux lignes revues en section 9, l'essai d'installation ajouté en sections 4 et 12, et l'état du contrôle des sources écrit ci-dessous.

**Ce que la Qualité a pu relire, et ce qu'elle n'a pas pu.** Sur les 31 adresses de cette note, la Qualité en a essayé dix. Quatre se sont ouvertes, toutes sur dotnet.microsoft.com, et confirment ce que la note en dit : .NET gratuit, usage commercial compris ; version 10.0.16 et kit 10.0.405 ; support long jusqu'au 14 novembre 2028 ; rythme des versions. Six lui ont été refusées par le réseau de sa session (github.com pour le dépôt `dotnet/core`, learn.microsoft.com, godotengine.org, rust-lang.org). Aucune ne contredit la note. **Restent donc lus par l'Architecte seul, non vérifiés par un second lecteur :** tout ce qui concerne Godot et Rust, la licence MIT de .NET, la liste des macOS acceptés, l'installation sur Mac. Les 21 autres adresses n'ont pas été essayées. L'Architecte n'a rien relu lors de cette reprise.

## 1. La question

Trois choix liés, à prendre ensemble parce qu'ils se conditionnent :

1. **Le langage de la bibliothèque de simulation** (le moteur de match, plus tard le monde et les saisons). C'est le choix le plus lourd et le plus difficile à défaire.
2. **L'outil de la visionneuse** en pastilles. Elle est jetable (garde-fou du board) : c'est le choix le plus léger.
3. **Le moteur d'interface futur**, celui des vrais écrans du jeu. Il ne sert pas avant le verdict sur le moteur de match, mais il pèse sur le choix du langage : la bibliothèque de simulation devra s'y brancher.

## 2. Ce qui est déjà fixé et que cette note ne rediscute pas

- La simulation est une bibliothèque séparée de l'affichage, qui tourne seule en ligne de commande (doc, chapitre 28).
- L'interface se fera dans « un moteur de jeu généraliste, utilisé pour ses outils d'interface » (doc, chapitre 28). Le doc ne le nomme pas.
- Claude écrit le code, Raphaël le lance et le juge sur un Mac. Budget : 200 à 300 euros par mois, tout compris. La durée n'est pas un critère.
- Jeu solo, hors ligne, vendu sur ordinateur, trois grands systèmes. Tablette plus tard, pas de console à la sortie.
- Fichiers de données ouverts ; graine de monde que les joueurs s'échangent (doc, chapitre 27).
- La visionneuse en pastilles est jetable et n'est qu'un lecteur du journal d'événements (board du 2026-12-10).

## 3. Les trois options

| | Option A | Option B | Option C |
|---|---|---|---|
| **Langage de simulation** | C#, sur la plateforme .NET | Rust | TypeScript, sur Node.js |
| **Visionneuse (jetable)** | Une page HTML fabriquée par la commande, ouverte dans le navigateur | La même page HTML | La même page HTML (écrite dans le langage de la simulation) |
| **Moteur d'interface futur** | Godot, édition .NET : les écrans en C#, la simulation chargée directement | Godot standard : les écrans dans le langage de Godot, la simulation branchée par l'extension godot-rust | Une interface web empaquetée en application de bureau (Electron) |
| **Respect de la lettre du doc** | Oui | Oui | **Non** : une interface web n'est pas « un moteur de jeu généraliste ». À valider si cette option était préférée. |

La visionneuse est la même dans les trois options : la section 6 explique pourquoi et compare les autres façons de la faire.

## 4. Les faits vérifiés

Chaque ligne a été lue le **2026-12-10** sur le site officiel de l'outil. Quand l'outil de lecture a servi une copie de la page plus ancienne, la date de la copie est donnée. Ce qui n'a pas pu être lu est écrit « non vérifié » et repris en section 12.

### .NET et C# (option A)

| Fait | Ce qui a été lu | Lien |
|---|---|---|
| Versions en cours | .NET 10 : support long (LTS), dernière version 10.0.16 du 8 décembre 2026 (kit de développement 10.0.405), fin de support le 14 novembre 2028. .NET 11 : support court (STS), dernière version 11.0.1 du 8 décembre 2026, fin de support le 14 novembre 2028. Le type de support et les dates de fin sont sur la première page ; le numéro du kit et les installateurs sont sur la seconde. | https://dotnet.microsoft.com/en-us/download/dotnet et https://dotnet.microsoft.com/en-us/download/dotnet/10.0 |
| Rythme et durée de support | Une version majeure par an en novembre. « LTS releases get free support and patches for three years. » Les versions LTS sortent les années impaires. Page mise à jour le 8 décembre 2026. | https://dotnet.microsoft.com/en-us/platform/support/policy |
| Prix et usage commercial | « There are no licensing costs, including for commercial use. » (copie du 2026-12-09) | https://dotnet.microsoft.com/en-us/platform/free |
| Licence | Code source : licence MIT. Distribution sur Linux et macOS : licence MIT. Distribution sur Windows : « .NET Library License ». (copie du 2026-11-14) | https://github.com/dotnet/core/blob/main/license-information.md |
| Systèmes pris en charge par .NET 10 | macOS 27, 26 et 15 (Arm64 et x64) ; Windows 11 et 10 (Arm64, x64, x86) ; Linux (Alpine, Debian, Fedora, Ubuntu et d'autres). Page mise à jour le 2026/09/28 (copie du 2026-12-06). | https://github.com/dotnet/core/blob/main/release-notes/10.0/supported-os.md |
| Installation sur Mac | Un installateur officiel, présenté comme « the typical way to install .NET » : on le télécharge, on l'ouvre, on suit les étapes. Deux versions : Arm64 pour une puce Apple, x64 pour une puce Intel. La page liste macOS 26, 15 et 14 pour .NET 10 (copie du 2026-11-12, antérieure à la liste ci-dessus). | https://learn.microsoft.com/en-us/dotnet/core/install/macos |
| Lancer un programme en une commande | `dotnet run` : « Runs source code without any explicit compile or launch commands. » Les arguments du programme se placent après `--`. (copie du 2026-10-31) | https://learn.microsoft.com/en-us/dotnet/core/tools/dotnet-run |
| Piège pour le rejeu à l'identique, fonctions mathématiques | « This method calls into the underlying C runtime, and the exact result or valid input range may differ between different operating systems or architectures. » (à propos du sinus ; copie du 2026-11-07) | https://learn.microsoft.com/en-us/dotnet/api/system.math.sin?view=net-10.0 |
| Piège pour le rejeu à l'identique, générateur de hasard fourni | « the example may produce different sequences of random numbers if run on different versions of .NET » | https://learn.microsoft.com/en-us/dotnet/fundamentals/runtime-libraries/system-random |

Conséquence des deux dernières lignes : avec .NET, le jeu doit avoir **son propre générateur de hasard** et **son propre module de fonctions mathématiques**. Le plan le prévoit.

**Essai du 2026-12-10, là où Claude travaille.** Ce n'est pas une lecture, c'est un essai, fait par le CEO dans la session du cloud (Ubuntu 24.04), après la validation du choix.

| Ce qui a été essayé | Ce qui a été constaté |
|---|---|
| `apt-get install -y dotnet-sdk-10.0` | Le kit 10.0.115 s'installe, depuis le dépôt de paquets d'Ubuntu |
| Un programme d'essai à graine fixe, lancé deux fois | Deux fois la même suite |
| `dotnet new xunit`, puis `dotnet test` | 1 test réussi. Les paquets de test se sont téléchargés |
| `dotnet --version`, relancé par l'Architecte le même jour | `10.0.115` |

Deux limites constatées : le site de téléchargement de Microsoft (builds.dotnet.microsoft.com) est refusé par le réseau de la session, seul le paquet d'Ubuntu passe ; l'installation ne survit pas à la session, elle est à refaire à chaque nouvelle session (une minute) ou à inscrire dans le script de démarrage de l'environnement.

Ce que l'essai ne dit pas : rien sur le Mac, rien sur le code du jeu, rien sur le rejeu à l'identique entre deux machines. Et le numéro du kit n'est pas celui de la page de téléchargement (10.0.405) : les deux machines n'auront pas le même kit. Le plan en tire la règle (section « Technologies retenues », version figée).

### Rust (option B)

| Fait | Ce qui a été lu | Lien |
|---|---|---|
| Version en cours | Dernière annonce lue : Rust 1.100.1, du 27 novembre 2026 (copie du 2026-12-09). | https://blog.rust-lang.org/2026/11/27/Rust-1.100.1/ |
| Licence | « The Rust Programming Language and all other official projects, including this website, are generally dual-licensed » : Apache 2.0 et MIT (copie du 2026-12-06). | https://rust-lang.org/policies/licenses/ |
| Systèmes pris en charge | Premier niveau de prise en charge : Mac à puce Apple (macOS 11 ou plus), Windows 64 bits (10 ou plus), Linux 64 bits. Le Mac à puce Intel est au deuxième niveau. | https://doc.rust-lang.org/stable/rustc/platform-support.html |
| Installation sur Mac | Une ligne de commande qui télécharge un script et le lance : `curl --proto '=https' --tlsv1.2 -sSf https://sh.rustup.rs \| sh` (copie du 2026-12-09). | https://rust-lang.org/tools/install/ |
| Outil en plus sur Mac | « If you get linker errors, you should install a C compiler » ; sur macOS : `xcode-select --install` (copie du 2026-12-07). | https://doc.rust-lang.org/book/ch01-01-installation.html |
| Pont vers Godot : godot-rust | « a community-developed open source project », « maintained independently of Godot itself ». | https://godot-rust.github.io/book/ |
| godot-rust : licence et état | Licence Mozilla Public License 2.0. « in a usable state for projects such as games ». Des changements qui cassent l'existant arrivent « occasionally ». Prise en charge « experimental » pour Android et iOS. (copie du 2026-09-18) | https://github.com/godot-rust/gdext |

### TypeScript, Node.js et Electron (option C)

| Fait | Ce qui a été lu | Lien |
|---|---|---|
| Node.js, version en cours | Dernière version à support long : 26.15.0 (ligne 26, nom de code Lithium). Les lignes 24 et 22 sont aussi en support long. | https://nodejs.org/en/about/previous-releases |
| Node.js, installation sur Mac | Un installateur officiel au format `.pkg` (lu sur la page de la version 26.13.0). | https://nodejs.org/en/blog/release/v26.13.0 |
| Node.js, systèmes pris en charge | **Non vérifié** : aucune page officielle listant les systèmes pris en charge n'a été lue. | |
| Node.js, licence | « Node.js is licensed under the MIT License. » (copie du 2026-11-05) | https://github.com/nodejs/node |
| TypeScript, licence | Apache 2.0 (copie du 2026-11-30). Numéro de la dernière version : **non vérifié** (non affiché sur la page lue). | https://github.com/microsoft/TypeScript |
| TypeScript, installation | **Non vérifié** : la façon dont TypeScript s'installe, une fois Node.js en place, n'a été lue sur aucune page officielle. | |
| Electron, licence et systèmes | Licence MIT. macOS Ventura et plus (Intel et puce Apple), Windows 10 et plus, Linux. (copie du 2026-11-02). Numéro de la dernière version : **non vérifié**. | https://github.com/electron/electron |
| Electron, poids | Electron embarque un navigateur complet : « most apps are >100MB » (copie du 2026-12-09). | https://www.electronjs.org/docs/latest/why-electron |

### Godot (moteur d'interface des options A et B)

| Fait | Ce qui a été lu | Lien |
|---|---|---|
| Version en cours | Dernière version stable : 4.7.2, du 18 août 2026. La 4.8 est en préversion (4.8-rc3 du 8 décembre 2026). (copie du 2026-12-09) | https://godotengine.org/download/archive/ |
| Licence et droit de vendre | « free and open source software released under the permissive MIT license ». « You are free to use Godot Engine, for any purpose ». « you are free to license your games how you see best fit, and will be their sole copyright owner(s) ». Obligation : inclure la mention de droit d'auteur et le texte de la licence dans la documentation du jeu. La page ne parle pas de redevance. | https://godotengine.org/license/ |
| Systèmes et installation sur Mac | Éditeur proposé pour Windows, Linux et macOS, en version standard et en version .NET (« C# support »). Sur Mac : une archive universelle (puce Apple et Intel) à télécharger. | https://godotengine.org/download/archive/4.7.2-stable/ |
| Systèmes visés par les jeux produits | « Develop and publish your project on any modern desktop platform. » La page ne nomme pas les systèmes un par un. (copie du 2026-12-09) | https://godotengine.org/features/ |
| Langages | Langage maison (GDScript) ; « first-class support for the .NET platform » ; « C# support is available for desktop and mobile platforms as of Godot 4.2 » ; le web n'est pas pris en charge en C#. Des liaisons pour Rust existent, « community-supported ». (copie du 2026-12-09) | https://godotengine.org/features/ |
| C# sur tablette | Un article officiel de janvier 2024 qualifiait Android et iOS d'« experimental » en C#. L'article prévient lui-même qu'il peut être dépassé. État actuel : **non vérifié**. | https://godotengine.org/article/platform-state-in-csharp-for-godot-4-2/ |
| Outils d'interface | Un système d'interface présenté comme capable de « complex UI applications and tools » (copie du 2026-12-09). | https://godotengine.org/features/ |
| Version de .NET exigée par Godot .NET | **Non vérifié** : la page de documentation concernée (https://docs.godotengine.org/en/stable/tutorials/scripting/c_sharp/c_sharp_basics.html) n'a pas pu être lue par l'outil ce jour. | |

### Unity (cité comme solution de rechange pour l'interface de l'option A)

| Fait | Ce qui a été lu | Lien |
|---|---|---|
| Prix | Unity Personal : « Free ». Unity Pro : « Required for businesses with over $200K in funding or annual revenue », affiché à 210 dollars par mois. (copie du 2026-12-09) | https://unity.com/products |

## 5. La comparaison selon les six critères du skill

Les critères sont ceux du skill `plan-technique`, par ordre d'importance. Les faits renvoient à la section 4. Ce qui est marqué « appréciation » est le jugement de l'Architecte : ce n'est ni mesuré ni lu sur un site officiel.

| Critère | Option A : C# / .NET | Option B : Rust | Option C : TypeScript / Node.js |
|---|---|---|---|
| **1. Claude l'écrit bien** | Appréciation : très bien. Langage très répandu, très documenté, typé : le compilateur refuse beaucoup d'erreurs avant le lancement. | Appréciation : bien. Le compilateur est le plus strict des trois, ce qui protège un code que personne ne relit, mais chaque correction demande plus d'allers-retours. | Appréciation : très bien. C'est l'un des langages les plus répandus. Les types sont vérifiés à l'écriture, moins strictement à l'exécution. |
| **2. Raphaël lance et teste sans expertise** | Un seul installateur officiel où l'on clique (fait). Ensuite une commande. | Une commande qui télécharge et lance un script, puis éventuellement un second outil (`xcode-select --install`) (faits). Deux étapes, dont une que le skill `guide-d-installation` demande d'expliquer avec soin. | Un seul installateur officiel `.pkg` pour Node.js (fait). L'installation de TypeScript lui-même, en plus : non vérifié. Ensuite une commande. |
| **3. La simulation tourne seule, vite** | Appréciation : rapide. Code compilé, plusieurs matchs en même temps sur tous les cœurs de la machine. Non mesuré. Deux pièges connus pour le rejeu à l'identique (faits), traités dans le plan. | Appréciation : la plus rapide des trois, sans pause de gestion de mémoire. Non mesuré. Pièges du rejeu à l'identique : non vérifié. | Appréciation : la plus lente des trois, suffisante pour mille matchs, incertaine pour des milliers de saisons par nuit. Non mesuré. Pièges du rejeu à l'identique : non vérifié. |
| **4. Gratuit ou presque** | Gratuit, usage commercial compris (fait). Godot gratuit (fait). | Gratuit (fait). Godot gratuit (fait). | Gratuit (faits). |
| **5. Trois systèmes, fichiers ouverts** | Mac, Windows, Linux pris en charge (fait). Fichiers ouverts : ne dépend pas du langage. Tablette plus tard : état du C# de Godot sur tablette non vérifié. | Mac à puce Apple, Windows, Linux au premier niveau ; Mac Intel au deuxième niveau (fait). Tablette : godot-rust y est « experimental » (fait). | Mac, Windows, Linux : fait pour Electron ; non vérifié pour Node.js. Tablette : Electron ne vise que l'ordinateur (fait) ; il faudrait un autre empaquetage. |
| **6. Durable** | Une version par an, trois ans de support pour les versions longues (faits). Publié par Microsoft, sur le site duquel ces pages ont été lues. Godot : version stable d'août 2026, suivante en préversion (fait). | Langage vivant (dernière version de novembre 2026, fait). Le pont godot-rust est tenu par une communauté indépendante de Godot et change parfois de façon cassante (faits) : c'est le maillon le moins sûr. | Node.js et Electron vivants (faits). Le jeu embarquerait un navigateur complet (plus de 100 Mo, fait), à mettre à jour avec lui. |

### Ce que la comparaison fait ressortir

- **Le branchement entre la simulation et l'interface départage A et B.** Avec A, les écrans et la simulation sont dans le même langage, et Godot prend en charge ce langage lui-même. Avec B, tout passe par un pont que Godot ne tient pas. La vitesse supérieure de B n'est qu'une appréciation tant que rien n'est mesuré.
- **L'option A garde deux portes ouvertes pour l'interface.** Une bibliothèque écrite en C# peut aussi être lue par Unity (appréciation ; branchement non essayé). Si Godot décevait, le langage de simulation ne serait pas à reprendre. Avec B et C, changer de moteur d'interface coûte plus cher.
- **L'option C est la plus simple à écrire et à installer, mais elle s'écarte du doc** (pas de moteur de jeu généraliste) et c'est la plus incertaine sur la vitesse, alors que le critère de réussite du jeu repose sur des milliers de saisons simulées.
- **L'installation départage A et C d'un côté, B de l'autre** : un installateur où l'on clique, contre un script en ligne de commande suivi d'un outil en plus. Pour C, sous réserve de l'installation de TypeScript lui-même, non vérifiée.

## 6. La visionneuse : trois façons de la faire

Elle est jetable, n'est qu'un lecteur du journal, et Raphaël doit l'ouvrir sans effort. Elle ne dépend pas du langage de simulation.

| Façon | Ce que Raphaël installe en plus | Pour | Contre |
|---|---|---|---|
| **Une page HTML autonome**, fabriquée par la commande et ouverte dans le navigateur. Le journal du match est copié dans la page : un seul fichier, aucun serveur, aucune connexion. | Rien : un navigateur est déjà là. | Rien à installer. Un fichier qu'on peut garder ou envoyer. Impossible à confondre avec l'apparence du jeu, donc réellement jetable. Écrite en HTML et JavaScript simples, sans bibliothèque. | Un second langage dans le dépôt, pour quelques centaines de lignes (appréciation). |
| **Un petit projet dans le moteur d'interface** (Godot). | Godot, dès le socle. | Essaie tôt le branchement entre simulation et moteur d'interface. | Une installation de plus avant que le socle soit validé. Risque nommé par le Directeur artistique au board : la visionneuse « devient par inertie l'apparence du jeu ». Oblige à choisir le moteur d'interface tout de suite. |
| **Une fenêtre dessinée par le langage de simulation**, avec une bibliothèque graphique. | Selon la bibliothèque : non vérifié. | Un seul langage. | Ajoute une dépendance graphique à côté de la simulation, pour un outil jetable. Aucune bibliothèque n'a été vérifiée. |

Proposition : la page HTML autonome, dans les trois options.

## 7. Options écartées sans comparaison complète

- **Python.** Appréciation : le langage que Claude écrit le mieux et le plus simple à lire, mais trop lent pour vingt-deux agents qui décident dix fois par seconde pendant des milliers de matchs. Non mesuré. Écarté sur le critère 3.
- **Tout écrire dans le langage maison de Godot.** La simulation dépendrait du moteur d'interface, ce que le doc et le skill interdisent. Écarté sur le critère 3.
- **C++.** Appréciation : rapide et pris en charge officiellement par Godot (« C++ support comes officially in the form of the GDExtension API », https://godotengine.org/features/), mais c'est le plus difficile à installer et à compiler pour quelqu'un qui ne code pas, et le moins protecteur contre les erreurs. Écarté sur le critère 2.
- **Unity comme moteur d'interface de premier choix.** Gratuit seulement sous un plafond de revenus, puis payant (fait, section 4) ; Godot ne coûte rien et n'impose aucun plafond (fait). Gardé comme solution de rechange de l'option A.

## 8. Recommandation

**Option A : la simulation en C# sur .NET 10 (version à support long), la visionneuse en page HTML autonome, et Godot en édition .NET pour les écrans futurs.**

Les raisons, dans l'ordre des critères :

1. Claude écrit très bien ce langage, et le compilateur attrape beaucoup d'erreurs avant que Raphaël ne lance quoi que ce soit.
2. Raphaël installe un seul programme, avec un installateur où l'on clique, puis tape des commandes courtes.
3. La simulation est une bibliothèque ordinaire, lancée en ligne de commande, sans rien du moteur d'interface. Les deux pièges connus du rejeu à l'identique sont documentés par l'éditeur lui-même et se traitent par deux petits modules.
4. Coût : zéro.
5. Les trois systèmes sont pris en charge par l'éditeur.
6. C'est l'option dont le maillon le plus fragile est le moins fragile : pas de pont tenu par un tiers entre la simulation et les écrans.

Deux réserves honnêtes :

- **Le choix de Godot peut attendre.** Il ne sert à rien avant le verdict sur le moteur de match. La recommandation est de valider maintenant le langage et la visionneuse, et de confirmer Godot plus tard par un essai de raccordement (une bibliothèque de simulation minuscule chargée dans un écran vide), fait par l'équipe Technique avant la première mission d'écran.
- **La vitesse n'est pas mesurée.** Elle le sera dès l'étape 1 du moteur (`technique/performance.md`, par `tech-performance`).

**Décision.** Raphaël a validé cette recommandation le 2026-12-10, avec sa première réserve : le langage et la visionneuse sont arrêtés, Godot reste à confirmer plus tard, après l'essai de raccordement.

## 9. Ce qui ferait changer la recommandation

| Si l'on constate que… | Alors… |
|---|---|
| Raphaël n'arrive pas à installer .NET, ou son Mac a un macOS plus ancien que ceux de la liste officielle (section 4) | Regarder l'option C, dont l'installation est du même niveau, ou mettre le Mac à jour. |
| Après l'étape 1 du moteur, mille matchs prennent trop de temps sur le Mac de Raphaël, et l'optimisation mesurée ne suffit pas | Passer à l'option B (Rust). Les formats de fichiers, le journal, la forme des commandes et les seuils ne changent pas. Mais le code du moteur n'est pas seul en cause : le Noyau, les Données, les Mesures, le Lot et la Commande sont eux aussi en C#. Soit ils sont réécrits en Rust avec le moteur, soit il faut un pont entre les deux langages, c'est-à-dire le genre de maillon que cette note reproche à l'option B. Le coût exact n'est pas chiffré : à instruire par le CTO si ce cas se présente. |
| Le rejeu à l'identique entre Mac, Windows et Linux ne s'obtient pas malgré le module de mathématiques maison | Passer les calculs sensibles en nombres entiers, ou passer à l'option B. |
| La fin de support de .NET 10 approche (14 novembre 2028), alors que la durée du projet n'est pas bornée | Ce n'est pas un changement d'option : passer à la version à support long suivante, par une note de décision. Les graines de référence disent si une empreinte change. |
| L'essai de raccordement dans Godot .NET échoue, ou le C# de Godot reste insuffisant sur un système dont on a besoin | Garder C# et prendre Unity pour les écrans (payant au-delà du plafond de revenus), ou garder Godot standard et faire dialoguer les écrans avec la simulation lancée à côté. |
| Le board préfère des écrans en technologies web (tableaux denses, textes) et accepte de s'écarter de la lettre du doc | Reprendre l'option C. |
| Un des outils retenus change de licence ou devient payant | Rouvrir cette note. |

## 10. Ce qui ne dépend pas du choix

Ces éléments du plan restent vrais quelle que soit l'option :

- le découpage en modules et le sens des dépendances ;
- l'interface unique du moteur de match, la liste d'actions, l'enveloppe du journal ;
- les formats de fichiers (réglages, équipes, tactiques, seuils, journal) ;
- les règles du hasard à graine ;
- les trois commandes de Raphaël, à leur forme près, et ce qu'il voit ;
- où vivent les réglages, les seuils et le compteur de cycles.

Le plan signale, section par section, ce qui changerait avec une autre option.

## 11. Coût

**Coût mensuel nouveau : zéro, dans les trois options.** Tous les outils sont gratuits, usage commercial compris (faits, section 4). Aucun service en ligne n'est nécessaire : les simulations en lot tournent sur le Mac de Raphaël.

Hors de cette note, à instruire par l'équipe Business le moment venu, et **non vérifié** ici : les frais liés à la distribution (signature des versions pour Mac et Windows, frais des plateformes de vente). Ils ne dépendent pas de l'option choisie.

## 12. Ce qui n'a pas été vérifié

- La version de .NET que Godot .NET exige, et la façon dont un projet Godot charge une bibliothèque .NET ordinaire : page de documentation illisible par l'outil ce jour. À prouver par l'essai de raccordement.
- L'état actuel du C# de Godot sur tablette (le dernier article officiel lu date de janvier 2024).
- Les numéros de version actuels de TypeScript et d'Electron.
- Les pièges du rejeu à l'identique en Rust et en TypeScript.
- Le kit de développement .NET 10 là où Claude travaille : **essayé le 2026-12-10, il s'installe et il se lance** (détail en section 4, « Essai du 2026-12-10 »). Ce qui reste non vérifié sur ce point : que l'installation soit inscrite dans le script de démarrage de l'environnement (aujourd'hui elle est à refaire à chaque session) ; que le kit du Mac (un autre numéro) donne les mêmes empreintes que celui de la session.
- L'installation de .NET 10 sur le Mac de Raphaël : non essayée. Sa version de macOS et sa puce ne sont pas connues.
- Les systèmes pris en charge par Node.js, et la façon dont TypeScript s'installe (option C, non retenue).
- Toutes les vitesses : aucune n'est mesurée.
- La licence « .NET Library License » qui s'applique aux fichiers .NET distribués sous Windows : son nom a été lu, pas ses conditions. À lire avant la première version distribuée (skill `verification-des-droits`).
- Si une bibliothèque écrite en C# se branche sans difficulté dans Unity.
- Les frais de distribution.

État de l'accès au web le 2026-12-10 : les recherches et les lectures de pages ont fonctionné, sauf pour la documentation de Godot (docs.godotengine.org). L'outil de lecture n'en a rendu que le menu, pas le texte, et le téléchargement direct de ces pages a été refusé par le réseau de la session. Les faits correspondants sont marqués « non vérifié » ci-dessus. Aucun numéro de version n'a été écrit de mémoire.

Contrôle de la Qualité, le même jour : son seul outil web n'a pu ouvrir que le site dotnet.microsoft.com. Le bilan est en tête de cette note. Pour lever le doute sur les six liens refusés : les ouvrir dans un navigateur (liste et passages attendus à la fin du rapport de la Qualité), ou autoriser ces sites pour une session de la Qualité.

## 13. À VALIDER PAR RAPHAËL

**Décidé le 2026-12-10 : tu as validé l'option A.** Les points 1 à 4 ci-dessous sont gardés tels qu'ils t'ont été soumis. Il reste deux choses : ta réponse au point 5 (ton Mac), et Godot, qui te sera soumis plus tard, après l'essai de raccordement.

En mots simples, voici ce que l'option recommandée change pour toi.

1. **Ce que tu installes : un seul programme gratuit**, le « kit de développement .NET 10 », édité par Microsoft. Tu le télécharges sur le site officiel, tu ouvres le fichier, tu cliques sur « Continuer » jusqu'au bout. Un guide pas à pas sera écrit par l'équipe Opérations avant que tu aies quoi que ce soit à faire. Rien d'autre à installer pour le socle : la visionneuse s'ouvre dans ton navigateur habituel.
2. **Ce que tu tapes : trois commandes courtes** dans l'application Terminal de ton Mac, par exemple `./simu match --graine 42`. Elles sont écrites dans le plan technique, section « Lancer et tester ».
3. **Ce que tu vois :** pour la première, quelques lignes de texte avec une « empreinte » du match, identique à chaque fois que tu relances la même graine ; pour la deuxième, une page qui s'ouvre dans ton navigateur avec un terrain vert, onze ronds, onze carrés et un ballon qui bougent ; pour la troisième, un tableau dont chaque ligne finit par VERT ou ROUGE.
4. **Ce que tu installeras plus tard, pas maintenant :** Godot, un logiciel gratuit qui sert à fabriquer les vrais écrans du jeu. Ce choix-là peut attendre le verdict sur le moteur de match.
5. **Ce qu'il faut me dire pour confirmer que cela marche chez toi :** la version de macOS de ton Mac (menu Pomme, « À propos de ce Mac ») et s'il a une puce Apple ou Intel (même fenêtre). Deux pages officielles lues ne donnent pas la même liste (section 4) : macOS 15 et 26 sont sur les deux ; la Qualité n'a pu relire ni l'une ni l'autre.

**La décision qui était demandée :** valider l'option A (C# et .NET pour la simulation, page HTML pour la visionneuse, Godot à confirmer plus tard), ou demander un board (comité Technique) sur ces trois options. **Réponse de Raphaël, le 2026-12-10 : option A validée.**
