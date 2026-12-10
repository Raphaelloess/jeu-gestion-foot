# Installer le nécessaire sur ton Mac

**Où en est ce guide, au 2026-12-10 :** les parties 2 et 3 (installer le kit .NET 10, puis contrôler qu'il est installé) ont été suivies avec succès ce jour-là sur le Mac de Raphaël (puce Apple, macOS 27.2), sauf un point : le choix du fichier à télécharger, à l'étape 7. Ce point est corrigé dans cette version 3.1. Aucun compte rendu d'essai n'existe pour la partie 1 ni pour les parties 4 à 6 : elles restent non essayées, et Raphaël est le premier à les suivre.

**Si un écran diffère de ce qui est écrit ici :** arrête-toi. Ne clique sur rien d'autre. Copie le message affiché, ou prends l'écran en photo avec ton téléphone, et donne-le au CEO en disant à quelle étape tu en es (les étapes sont numérotées de 1 à 52). On corrige le guide, puis tu reprends.

- Guide écrit le 2026-12-10 par `ops-poste` (équipe Opérations). Version 3 : seconde et dernière reprise, le même jour, après le contrôle de la Qualité (`qualite/rapports/2026-12-10-verification-guide-installation.md`). La version 2 était la reprise après la relecture de `chef-operations`.
- Version 3.1, le 2026-12-10 : retouche des étapes 7, 10, 11 et 16 et ajout de la ligne M de « SI ÇA COINCE », après le premier essai sur le Mac de Raphaël. Le fichier pris ce jour-là était l'archive de la colonne « Binaries » (nom fini par `.tar.gz`) au lieu de l'installateur de la colonne « Installers » (nom fini par `.pkg`). Rien d'autre n'a changé dans le guide.
- Il installe ce qu'il faut pour l'option A, validée le 2026-12-10 : la simulation en C# sur .NET 10. C# est le langage dans lequel Claude écrit le code ; .NET 10 est le programme de Microsoft qui fait tourner ce code.

---

À QUOI ÇA SERT : mettre sur ton Mac les deux choses dont tu auras besoin pour lancer le socle du prototype quand il existera : le kit de développement .NET 10 (ce qui fait tourner le code écrit par Claude) et une copie à jour du dépôt du projet (le dépôt est le dossier du projet, avec tout son historique, tel qu'il est rangé sur internet). Le socle est la toute première brique du programme du jeu : le plan technique la prévoit pour éprouver la chaîne « Claude code, Raphaël teste » avant le moteur de match.

CE QU'IL TE FAUT AVANT :

- Ton Mac, allumé, connecté à internet.
- Le mot de passe de ta session sur le Mac (celui que tu tapes pour l'ouvrir). Il te sera probablement demandé à l'étape 12.
- Le nom d'utilisateur et le mot de passe de ton compte GitHub (le site qui héberge le dépôt du projet). Ils te seront demandés à l'étape 28. Si ton compte utilise un code de vérification en deux étapes, garde ton téléphone à portée de main.
- De quoi noter trois choses : ta version de macOS, ta puce, et un numéro de version.

## Comment lire ce guide

- **Les mots nouveaux** sont expliqués à leur première apparition.
- **Les chiffres entre crochets, comme [4],** renvoient à la liste des pages officielles en fin de guide (rubrique « VÉRIFIÉ LE »). Chaque page y figure avec son lien et sa date.
- **« Non vérifié »** veut dire : aucune page officielle que j'ai lue ne décrit ce point. Je ne peux voir ni les écrans de ton Mac ni ceux des installateurs (un installateur est un fichier qui installe un programme quand on l'ouvre). Là où c'est écrit, attends-toi à ce que l'écran soit différent.
- **Les pages de Microsoft et de GitHub sont en anglais,** et l'application GitHub Desktop aussi. Les textes des boutons sont donc cités en anglais, entre guillemets, tels que tu les verras. Tu n'as pas besoin de comprendre l'anglais : il suffit de reconnaître les mots.
- **Une commande** est une ligne de texte que tu tapes dans l'application Terminal pour demander quelque chose à l'ordinateur. Ici, chaque commande est seule dans un cadre gris. Ce guide en contient cinq : aucune ne supprime quoi que ce soit, aucune ne demande de mot de passe. **Ne fais d'un cadre gris que ce que son étape te dit d'en faire.** Le plus souvent : le copier tel quel, puis appuyer sur la touche Entrée. Une fois, à l'étape 39 : taper le texte sans appuyer sur Entrée. Deux autres cadres gris, aux étapes 5 et 18, contiennent une adresse à ouvrir dans ton navigateur, pas une commande.
- **Un raccourci clavier** est un groupe de touches à presser en même temps : tu tiens les premières enfoncées, tu appuies une fois sur la dernière, puis tu relâches tout. Ce guide en utilise trois, tous lus sur le site d'Apple [29].

---

## Partie 1 : vérifier ton Mac

À quoi ça sert : savoir si ton Mac accepte .NET 10, et quel fichier tu devras télécharger.

**1. Clique sur le menu Pomme, en haut à gauche de l'écran.** [1]

   Tu dois voir : un menu qui se déroule.

**2. Dans ce menu, choisis « À propos de ce Mac ».** [1]

   Tu dois voir : une fenêtre qui affiche le nom de macOS (le système de ton Mac) et son numéro de version. Apple précise que l'apparence de cette fenêtre peut varier selon les versions. [1]

**3. Note le numéro de version de macOS, puis compare son premier nombre au tableau ci-dessous.**

   Tu dois voir : dans la fenêtre de l'étape 2, un numéro de version dont le premier nombre est 27, 26 ou 15. Si c'est un autre nombre, le tableau te dit quoi faire.

   Les noms lus sur le site d'Apple : macOS 27 Golden Gate, macOS Tahoe 26, macOS Sequoia 15, macOS Sonoma 14, macOS Ventura 13, macOS Monterey 12. [1]

   | Le premier nombre | Ce que tu fais |
   |---|---|
   | 27, 26 ou 15 | Tu continues à l'étape 4 |
   | 14 ou moins | Tu n'installes rien. Tu t'arrêtes et tu le dis au CEO |
   | 28 ou plus | Ce numéro n'est sur aucune des pages lues. Tu n'installes rien. Tu t'arrêtes et tu le dis au CEO |

   D'où vient ce tableau. **Décision du CEO, le 2026-12-10 (journal du projet : `memoire/journal/2026-12-10.md`) : la page officielle la plus récente fait foi.** Deux pages officielles donnent la liste des macOS acceptés par .NET 10, et elles ne disent pas la même chose :

   - la liste de référence de .NET 10, sur le dépôt officiel de .NET, mise à jour le 2026/09/28 : macOS 27, 26 et 15 [7]. C'est la plus récente : c'est elle que le tableau suit ;
   - la page d'installation pour Mac, sur le site de documentation de Microsoft, mise à jour le 2026-04-23 : macOS 26, 15 et 14 [6]. Elle est plus ancienne : le tableau ne la suit pas.

   La Qualité n'a pu ouvrir aucune de ces deux pages : ce tableau repose sur ma seule lecture.

   Si ton macOS est trop ancien : mettre à jour macOS est ta décision, pas une étape de ce guide. La page d'Apple qui explique comment faire s'appelle « Télécharger et installer macOS ». [3]

**4. Dans la même fenêtre, cherche la ligne « Puce » ou la ligne « Processeur », et note ce qu'elle dit.** [2]

   Tu dois voir l'une de ces deux lignes :

   | Ce que tu lis | Ce que ça veut dire | Le mot à retenir pour la suite |
   |---|---|---|
   | « Puce », suivi du nom de la puce | Ton Mac a une puce Apple | **Arm64** |
   | « Processeur », suivi du nom d'un processeur Intel | Ton Mac a une puce Intel | **x64** |

   Arm64 et x64 sont les noms techniques des deux familles de puces. Chaque programme existe en deux fichiers, un par famille : il faut prendre le bon.

   Si tu ne vois ni l'une ni l'autre ligne : arrête-toi et montre la fenêtre au CEO.

---

## Partie 2 : installer le kit de développement .NET 10

À quoi ça sert : le kit de développement .NET 10 (en anglais « SDK ») est le programme gratuit de Microsoft qui transforme le code écrit par Claude en quelque chose que ton Mac sait lancer. Microsoft le décrit comme ce qui contient tout le nécessaire pour construire et lancer des applications .NET. [4]

**5. Ouvre ton navigateur internet et va à cette adresse :**

```
https://dotnet.microsoft.com/en-us/download/dotnet/10.0
```

   Tu dois voir : une page en anglais dont le titre est « Download .NET 10.0 ». [4]

**6. Descends jusqu'à la partie « Build apps - SDK » et repère le premier bloc dont le titre commence par « SDK 10.0. ».** [4]

   Tu dois voir : un titre de la forme « SDK 10.0. » suivi d'un nombre, puis un tableau à trois colonnes : « OS », « Installers », « Binaries ».

   Tu prends **le premier bloc, celui du haut**, et tu notes son numéro. Ce que j'ai lu le 2026-12-10 : le premier bloc s'appelle « SDK 10.0.405 », le deuxième « SDK 10.0.116 », et des kits plus anciens suivent plus bas. Le jour où tu installes, le numéro du premier bloc aura peut-être changé : c'est normal, prends toujours le premier. [4]

   Pourquoi le premier, sans hésiter : le plan technique (`technique/plan-technique.md`, version 0.3, section « Version figée ») écrit que, sur le Mac, l'installateur officiel donne « le kit du jour », et il cite le 10.0.405, qui est le premier bloc de la page. Il fige la version, .NET 10, et un numéro de kit minimal ; il ne fige pas un numéro exact. Tu n'as donc pas à choisir entre les blocs.

**7. Dans le tableau de ce premier bloc, sur la ligne « macOS », dans la colonne « Installers », clique sur le lien qui correspond à ta puce.** [4] [6]

   | Ce que tu as noté à l'étape 4 | Le lien à cliquer |
   |---|---|
   | Arm64 (puce Apple) | « Arm64 (Apple Silicon) » |
   | x64 (puce Intel) | « x64 (Intel) » |

   Pour le Mac de Raphaël (puce Apple), le seul bon lien est donc : **colonne « Installers » (celle du milieu), ligne « macOS », lien « Arm64 (Apple Silicon) »**. Intitulés relus sur la page le 2026-12-10. [4]

   **Attention, c'est le piège de cette page :** la colonne « Binaries », juste à droite, propose sur la même ligne deux liens qui portent exactement les mêmes intitulés. Ce n'est pas la bonne colonne. Elle donne une archive, c'est-à-dire un fichier compressé dont le nom finit par `.tar.gz`, et pas un installateur. Avant de cliquer, remonte du regard jusqu'au titre de la colonne : tu dois y lire « Installers ».

   Tu dois voir : une nouvelle page dont le titre commence par « Thanks for downloading .NET 10.0 SDK », suivi du numéro du kit et de « macOS Arm64 Installer! » ou « macOS x64 Installer! ». Le téléchargement démarre tout seul. S'il n'a pas démarré au bout de 30 secondes, la page propose un lien « click here to download manually » : clique dessus. [5]

   Le fichier téléchargé s'appelait, le 2026-12-10 : `dotnet-sdk-10.0.405-osx-arm64.pkg` pour une puce Apple, `dotnet-sdk-10.0.405-osx-x64.pkg` pour une puce Intel. Le numéro au milieu suit celui du kit. Un fichier dont le nom finit par `.pkg` est un installateur. [5] **Le nom du fichier téléchargé doit finir par `.pkg`.** S'il finit par `.tar.gz`, tu as cliqué dans la colonne « Binaries » : n'ouvre pas ce fichier, et lis l'encadré « Si le double-clic crée seulement un dossier », après l'étape 11. Non relu ce jour : le titre de la page qui s'affiche quand on clique par erreur dans « Binaries ». Tu vérifieras le nom du fichier à l'étape 10, avant de l'ouvrir.

**8. Quand le téléchargement est terminé, clique sur l'icône du Finder, dans le Dock.** [30]

   Le Finder est l'application du Mac qui montre tes dossiers et tes fichiers. Apple décrit son icône comme bleue, avec un visage souriant [30]. Le Dock est la rangée d'icônes au bord de l'écran (sa position : non vérifié).

   Tu dois voir : une fenêtre du Finder qui s'ouvre. [30]

   Si tu ne trouves pas cette icône : arrête-toi et dis-le au CEO.

**9. Appuie en même temps sur les trois touches Option, Commande et L.** [29]

   C'est le raccourci d'Apple pour « ouvrir le dossier Téléchargements » [29]. Apple et GitHub écrivent tous deux qu'un fichier téléchargé se trouve dans ce dossier [18] [33]. Fais-le juste après l'étape 8, sans cliquer ailleurs entre-temps : Apple range ce raccourci parmi ceux du Finder [29].

   Option et Commande sont deux touches du bas du clavier. Non vérifié : leur place exacte et les signes gravés dessus (d'habitude `⌥` pour Option et `⌘` pour Commande).

   Tu dois voir : la fenêtre du Finder afficher le contenu du dossier Téléchargements (l'endroit de la fenêtre où ce nom s'affiche : non vérifié).

   S'il ne se passe rien, ou si une autre fenêtre s'ouvre : ne cherche pas le fichier ailleurs. Arrête-toi et montre l'écran au CEO.

**10. Dans cette fenêtre, trouve le fichier dont le nom commence par `dotnet-sdk-10.0.` et lis son nom en entier.** [5]

   Le nom d'un fichier s'affiche à côté de son icône ou en dessous (présentation de la fenêtre : non vérifié). Apple décrit l'icône d'un fichier de ce type comme une boîte ouverte [33].

   Tu dois voir : un nom de la forme `dotnet-sdk-10.0.405-osx-arm64.pkg` ou `dotnet-sdk-10.0.405-osx-x64.pkg`, avec au milieu le numéro noté à l'étape 6. Non vérifié : il est possible que le Finder n'affiche pas la fin `.pkg`. Ce qui compte : le début `dotnet-sdk-10.0.` et le mot `arm64` ou `x64`.

   | Ce que tu lis | Ce que tu fais |
   |---|---|
   | Le nom contient le mot de ta puce : `arm64` pour une puce Apple, `x64` pour une puce Intel | Tu passes à l'étape 11 |
   | Le nom finit par `.tar.gz` (par exemple `dotnet-sdk-10.0.405-osx-arm64.tar.gz`), même s'il contient le bon mot de puce | C'est l'archive de la colonne « Binaries », pas l'installateur. Ne l'ouvre pas. Lis l'encadré « Si le double-clic crée seulement un dossier », après l'étape 11 |
   | Le nom contient l'autre mot | N'ouvre pas le fichier. Ne supprime rien. Arrête-toi et donne au CEO le nom que tu as lu |
   | Aucun fichier ne commence par `dotnet-sdk-` | Ton navigateur l'a peut-être rangé ailleurs (non vérifié). N'ouvre aucun autre fichier. Arrête-toi et dis-le au CEO |
   | Plusieurs fichiers commencent par `dotnet-sdk-`, ou le nom est coupé et tu ne peux pas y lire `arm64` ou `x64` | N'ouvre rien. Arrête-toi et montre la fenêtre au CEO |

**11. Double-clique sur ce fichier.** [33]

   Double-cliquer : deux clics rapides, sans bouger la souris. Apple l'écrit ainsi : dans le dossier Téléchargements, double-cliquer sur le fichier de paquet [33].

   Tu dois voir : l'installateur de .NET qui s'ouvre. Microsoft montre une image de cette fenêtre mais ne la décrit pas. [6]

   Si, à la place, une alerte parle de logiciel malveillant ou de développeur non identifié : n'ouvre pas, ne force rien, et va à « SI ÇA COINCE », ligne D.

   > **Si le double-clic crée seulement un dossier**
   >
   > Ce que tu vois : aucune fenêtre d'installateur ne s'ouvre. À la place, un nouveau dossier apparaît dans le dossier Téléchargements, et il contient entre autres deux éléments nommés `dotnet` et `dnx`. C'est ce qui est arrivé le 2026-12-10 sur le Mac de Raphaël.
   >
   > Ce que ça veut dire : tu as téléchargé le mauvais fichier. C'est l'archive de la colonne « Binaries », dont le nom finit par `.tar.gz`, et le double-clic n'a fait que la décompresser. Rien n'est installé, et rien n'est abîmé.
   >
   > Ce que tu fais, dans cet ordre :
   >
   > - **N'ouvre ni `dotnet` ni `dnx`.** Ne double-clique sur rien dans ce dossier.
   > - **Ce geste supprime deux choses de ton dossier Téléchargements, et rien d'autre :** fais glisser vers la corbeille le dossier que le double-clic vient de créer (celui qui contient `dotnet` et `dnx`), puis le fichier dont le nom finit par `.tar.gz`. Ce sont deux copies venues d'internet : tu ne perds rien. Ne vide pas la corbeille. Aucun mot de passe ne doit t'être demandé : si on t'en demande un, ne tape rien et dis-le au CEO. Non vérifié : le nom exact du dossier créé, et ce geste sur une page d'Apple (c'est le geste ordinaire du Mac).
   > - Reviens à l'étape 7 et clique cette fois dans la colonne « Installers », ligne « macOS », lien « Arm64 (Apple Silicon) ». Le fichier téléchargé doit finir par `.pkg`.
   > - Reprends ensuite les étapes 8 à 11 avec ce fichier `.pkg`.
   >
   > Si tu hésites sur ce qu'il faut mettre à la corbeille : ne supprime rien, et montre la fenêtre au CEO.

**12. Suis les écrans de l'installateur jusqu'à ce qu'il annonce qu'il a terminé.** [5] [6] [33]

   **Annonce, avant que tu commences :** l'installateur écrit dans un dossier du système, `/usr/local/share/dotnet/` [6] [9]. Il est donc probable que ton Mac te demande **le mot de passe de ta session**. Non vérifié : aucune page officielle lue ne décrit cette demande, ni l'endroit où elle s'affiche. La règle :

   | La demande de mot de passe | Ce que tu fais |
   |---|---|
   | Elle arrive pendant que l'installateur de .NET est ouvert, juste après un clic que tu viens de faire dans l'installateur. Peu importe qu'elle s'affiche dans la fenêtre de l'installateur ou dans une fenêtre à part | Tu peux taper le mot de passe de ta session |
   | Elle arrive avant l'étape 11, ou après l'écran de fin, ou dans une page de ton navigateur internet | Tu ne tapes rien. Arrête-toi et montre-la au CEO |
   | Elle demande autre chose que le mot de passe de ta session : un autre mot de passe, un compte en ligne, un moyen de paiement | Tu ne tapes rien. Arrête-toi et montre-la au CEO |

   **Non vérifié : les écrans de l'installateur.** Microsoft écrit seulement « Follow the steps in the Installer » (suis les étapes de l'installateur) [6], et Apple « follow the onscreen instructions » (suis les instructions à l'écran) [33]. Je ne connais ni le nombre d'écrans, ni le texte des boutons, ni leur langue. La règle, écran par écran :

   | Ce que l'écran te demande | Ce que tu fais |
   |---|---|
   | Rien d'autre que de passer à la suite : un seul bouton fait avancer, avec peut-être à côté un bouton pour revenir en arrière ou pour annuler | Ce n'est pas un choix. Tu cliques sur le bouton qui fait avancer, jamais sur celui qui annule |
   | Cocher ou décocher une case, choisir dans une liste, choisir un disque ou un dossier, taper autre chose que ton mot de passe | C'est un choix entre plusieurs options. Tu ne changes rien. Arrête-toi et montre l'écran au CEO |
   | Accepter des conditions ou une licence | C'est ta décision. Je n'ai lu ni cet écran ni ces conditions. Si tu hésites, arrête-toi et montre l'écran au CEO |
   | Tu ne sais pas lequel des boutons fait avancer | Arrête-toi et montre l'écran au CEO |
   | Un message parle d'erreur ou d'échec | Arrête-toi et montre l'écran au CEO |

   Tu dois voir, à la fin : un écran qui annonce que l'installation est terminée (texte exact non vérifié).

---

## Partie 3 : contrôler que le kit est installé

À quoi ça sert : demander à ton Mac quelle version du kit il a. S'il répond, l'installation a marché.

Pour cela, tu vas ouvrir le Terminal : une application fournie avec ton Mac, où l'on tape des commandes et où l'ordinateur répond par du texte. Apple donne la marche à suivre : ouvrir Spotlight, taper `Terminal` dans le champ de recherche, puis cliquer sur Terminal [12]. Spotlight est l'outil de recherche du Mac. La page d'Apple fait cliquer sur l'icône Spotlight de la barre des menus (la barre tout en haut de l'écran), mais elle ne décrit pas cette icône. Je te fais donc ouvrir Spotlight par le raccourci clavier qu'Apple donne sur deux autres pages. [29] [32]

Si le Terminal était déjà ouvert pendant l'installation : quitte-le d'abord par le menu Terminal, « Quit Terminal » dans la page d'Apple en anglais [12] (l'intitulé français n'a pas été lu : non vérifié). Microsoft demande d'ouvrir un nouveau Terminal après l'installation. [5]

**13. Appuie en même temps sur les deux touches Commande et Barre d'espace.** [29] [32]

   La barre d'espace est la longue touche du bas du clavier. Apple écrit : « Commande + Barre d'espace : afficher ou masquer le champ de recherche Spotlight ». [29]

   Tu dois voir : un champ de recherche, où tu peux taper du texte (son apparence : non vérifié).

   Si aucun champ n'apparaît : refais le raccourci une seule fois, car le même raccourci masque le champ quand il est déjà affiché [29]. S'il n'apparaît toujours pas, ou si autre chose s'ouvre : arrête-toi et dis-le au CEO. Ne cherche pas le Terminal par un autre moyen.

**14. Tape `Terminal` dans ce champ de recherche.** [12]

   Tu dois voir : une ligne « Terminal » parmi les résultats proposés (présentation des résultats : non vérifié).

**15. Clique sur « Terminal » dans les résultats.** [12]

   Tu dois voir : une fenêtre avec une ligne de texte qui se termine par le signe `%`. Cette ligne s'appelle l'invite : elle indique que tu peux taper une commande. L'exemple donné par Apple est `michael@MacBook-Pro ~ %` ; chez toi, les noms seront les tiens. [12]

**16. Tape cette commande, puis appuie sur Entrée.** Elle affiche le numéro de version du kit de développement installé. Elle n'installe rien et ne supprime rien. [8]

```
dotnet --version
```

   Tu dois voir : un numéro qui commence par `10.0.`. Il devrait être le numéro que tu as noté à l'étape 6. Constaté le 2026-12-10 sur le Mac de Raphaël : `10.0.405`.

   Si le numéro commence bien par `10.0.` mais n'est pas celui noté à l'étape 6 : ce n'est pas une panne. Ne réinstalle rien, ne désinstalle rien. Note les deux numéros, continue, et donne-les tous les deux au CEO à l'étape 17.

   Non vérifié : je n'ai pas vu moi-même l'écran, seul le numéro m'a été rapporté. Il est possible qu'au tout premier lancement, quelques lignes en anglais s'affichent avant le numéro. Ce qui compte est la ligne du numéro.

   Si tu vois un message qui contient `command not found` (commande introuvable) : va à la rubrique « SI ÇA COINCE », ligne A. Si le numéro ne commence pas par `10.0.` : ligne C.

**17. Note ce numéro et donne-le au CEO.**

   Pourquoi : le kit installé là où Claude travaille n'a pas le même numéro que le tien. Le plan technique le prévoit (version 0.3, section « Version figée ») ; ton numéro exact sert à savoir avec quel kit tes essais tournent.

   Tu dois voir : rien de nouveau à l'écran. Tu as maintenant tes trois notes : ta version de macOS, ta puce, le numéro du kit.

---

## Partie 4 : récupérer le dépôt du projet sur ton Mac

À quoi ça sert : le dépôt est le dossier du projet, avec tout son historique, tel qu'il est rangé sur GitHub. Tu vas en faire une copie sur ton Mac, qui garde le lien avec GitHub pour pouvoir être mise à jour.

**La méthode retenue : l'application GitHub Desktop. À VALIDER PAR RAPHAËL.** C'est l'application de bureau officielle et gratuite de GitHub [17]. Les trois méthodes possibles sont comparées en fin de guide, rubrique « Les trois méthodes comparées ». Si tu préfères une autre méthode, dis-le au CEO avant de commencer cette partie.

GitHub Desktop demande macOS 12.0 ou plus récent [18] [19] : si tu as passé l'étape 3, c'est bon.

L'adresse du dépôt, pour mémoire : `https://github.com/Raphaelloess/jeu-gestion-foot`. Il est privé : toi seul, une fois identifié, peux le récupérer.

**18. Dans ton navigateur, va à cette adresse :** [18] [20]

```
https://desktop.github.com/download/
```

   Tu dois voir : la page de téléchargement de GitHub Desktop, en anglais.

**19. Clique sur le bouton de téléchargement qui correspond à ta puce.**

   Les deux pages officielles lues ne donnent pas le même texte de bouton :

   - la documentation dit : « Download for macOS » [18] ;
   - la page de téléchargement elle-même (copie du 2026-09-11) affiche : « Download for Apple silicon » (puce Apple) et « Download for Intel chip » (puce Intel). [20]

   Si tu vois deux boutons, prends celui de ta puce. Si tu n'en vois qu'un, « Download for macOS », prends-le.

   Tu dois voir : un fichier compressé (un fichier « zip », qui en contient d'autres) arriver dans ton dossier Téléchargements. [18]

**20. Affiche le dossier Téléchargements dans le Finder, comme aux étapes 8 et 9.** [29] [30]

   Ce sont les deux mêmes gestes : un clic sur l'icône du Finder dans le Dock, puis les touches Option, Commande et L.

   Tu dois voir : la fenêtre du Finder sur le dossier Téléchargements, avec un fichier zip au nom de GitHub Desktop. GitHub l'appelle « the GitHub Desktop zip file » [18] ; son nom exact : non vérifié.

   Si tu vois déjà une application nommée GitHub Desktop et aucun fichier zip : il est possible que ton navigateur l'ait décompressé tout seul (non vérifié). Passe directement à l'étape 22.

   Si tu ne vois ni l'un ni l'autre : n'ouvre aucun autre fichier. Arrête-toi et dis-le au CEO.

**21. Double-clique sur le fichier zip de GitHub Desktop.** [18]

   Tu dois voir : le fichier se décompresse, et un fichier d'application nommé GitHub Desktop apparaît à côté. [18]

**22. Double-clique sur le fichier d'application GitHub Desktop.** [18]

   **Annonce :** comme l'application vient d'internet, ton Mac te demande si tu es sûr de vouloir l'ouvrir. C'est normal, tu peux accepter. Le texte exact du message et du bouton n'est pas donné par la page d'Apple : non vérifié. [16]

   Si, à la place, l'alerte dit qu'Apple ne peut pas vérifier l'absence de logiciel malveillant dans l'application : n'ouvre pas, ne force rien, et va à « SI ÇA COINCE », ligne D.

   Tu dois voir : GitHub Desktop qui s'ouvre. GitHub écrit que l'application se lance une fois l'installation terminée. [18]

   Non vérifié : ce que l'application affiche à sa toute première ouverture. Aucune page lue ne décrit cet écran. Quel qu'il soit, ne clique sur rien dans la fenêtre et passe à l'étape 23, qui se fait par la barre des menus.

   **Où ranger l'application : tu la laisses où elle est, dans le dossier Téléchargements.** Ne la déplace pas, ne la renomme pas et ne la mets pas à la corbeille : c'est là que tu la rouvriras à chaque mise à jour (étapes 46 à 48).

   Non vérifié : s'il faut la ranger dans le dossier « Applications ». Ce que disent les pages officielles lues :

   - la page d'installation de GitHub s'arrête au lancement et ne parle d'aucun rangement [18] ;
   - la page de désinstallation de GitHub, elle, va chercher l'application dans le dossier « Applications » [24] ;
   - Apple écrit qu'une application qui ne vient pas de son magasin doit être glissée dans le dossier Applications, dans le Finder, pour apparaître dans Spotlight [34].

   Aucune de ces pages ne donne ce geste pour GitHub Desktop, du début à la fin : je ne te le fais pas faire. **Règle d'arrêt :** si une fenêtre te propose de déplacer l'application, ou te parle du dossier « Applications », ne clique sur rien et montre-la au CEO.

**23. Dans la barre des menus, clique sur « GitHub Desktop ».** [21]

   Tu dois voir : un menu qui se déroule, avec une ligne « Settings » (réglages).

**24. Dans ce menu, clique sur « Settings ».** [21]

   Tu dois voir : une fenêtre « Settings ».

**25. Dans cette fenêtre, ouvre le volet « Accounts » (comptes).** [21]

   Tu dois voir : un ou plusieurs boutons dont le texte commence par « Sign Into » (se connecter à). [21]

**26. Clique sur le bouton « Sign Into » qui concerne GitHub.com.** [21]

   Il y en a un autre pour « GitHub Enterprise » : ce n'est pas le tien. Le texte complet des boutons n'est pas donné par la page : non vérifié.

   Tu dois voir : une fenêtre « Sign in Using Your Browser » (se connecter avec ton navigateur). [21]

**27. Clique sur « Continue With Browser ».** [21]

   Tu dois voir : ton navigateur internet s'ouvre sur une page de GitHub. [21]

**28. Dans le navigateur, tape ton nom d'utilisateur et ton mot de passe GitHub, puis clique sur « Sign in ».** [21]

   **Annonce :** c'est ici que tes identifiants GitHub sont demandés. Vérifie que l'adresse affichée par le navigateur commence bien par `https://github.com/` avant de les taper.

   - Si tu es déjà connecté à GitHub dans ce navigateur, la page ne te les redemande pas : suis ce qu'elle propose pour revenir à GitHub Desktop. [21]
   - Si ton compte utilise la vérification en deux étapes, GitHub te demande un code : tape-le et clique sur « Verify ». [21]

   Tu dois voir : une invitation à revenir à GitHub Desktop.

**29. Suis ce que la page propose pour revenir à GitHub Desktop.** [21]

   Non vérifié : le texte de cette invitation, et ce que GitHub Desktop affiche une fois la connexion faite. Non vérifié non plus : une éventuelle demande du mot de passe de ton Mac pour enregistrer la connexion dans le trousseau (le coffre à mots de passe du Mac). Si elle apparaît et te surprend, arrête-toi et demande au CEO.

   Tu dois voir : GitHub Desktop revenu au premier plan.

**30. Dans la barre des menus, clique sur « File » (fichier).** [22]

   Tu dois voir : un menu qui se déroule, avec une ligne « Clone Repository ».

**31. Dans ce menu, clique sur « Clone Repository ».** [22]

   « Clone » veut dire : copier le dépôt sur ton Mac en gardant le lien avec GitHub. « Repository » est le mot anglais pour dépôt.

   Tu dois voir : une fenêtre « Clone a Repository ». [22]

**32. Dans cette fenêtre, clique sur l'onglet qui correspond à GitHub.com.** [22]

   Un onglet est un titre cliquable, en haut d'une fenêtre, qui change ce que la fenêtre affiche. Non vérifié : le nom exact de cet onglet. Il y en a un autre, « URL » [22] : ce n'est pas celui-là, sauf dans le cas décrit à l'étape 33.

   Tu dois voir : une liste de dépôts. [22]

**33. Dans la liste des dépôts, clique sur `jeu-gestion-foot`.** [22]

   Non vérifié : la façon dont le dépôt est écrit dans la liste (peut-être `Raphaelloess/jeu-gestion-foot`).

   Tu dois voir : la ligne du dépôt mise en évidence dans la liste. Non vérifié : la page de GitHub dit de cliquer, pas ce qu'on voit après le clic [22]. Le contrôle sûr vient à l'étape 36, quand le champ « Local Path » se termine par `/jeu-gestion-foot`.

   Si le dépôt n'est pas dans la liste, la page de GitHub donne une autre voie [22] :

   - clique sur l'onglet « URL » ;
   - dans le champ de saisie de cet onglet, tape ou colle l'adresse `https://github.com/Raphaelloess/jeu-gestion-foot`. GitHub écrit : « Enter the url or path of the repository you want to clone » (entre l'adresse du dépôt à copier) [22]. La page ne donne pas de nom à ce champ : non vérifié. Ce n'est pas le champ « Local Path » ; si tu hésites entre plusieurs champs, arrête-toi et montre la fenêtre au CEO ;
   - puis continue à l'étape 34 : les étapes 34 à 37 sont les mêmes dans ce cas. [22]

**34. À côté du champ « Local Path », clique sur « Choose... ».** [22]

   « Local Path » veut dire : l'endroit de ton Mac où la copie sera rangée. Non vérifié : l'emplacement que l'application propose par défaut dans ce champ. La page de GitHub ne le dit pas [22] ; c'est pour cela que tu le choisis toi-même.

   Tu dois voir : une fenêtre de choix de dossier. GitHub écrit seulement qu'il faut y aller jusqu'au dossier voulu [22] ; l'apparence de cette fenêtre est non vérifiée.

**35. Dans cette fenêtre de choix, affiche ton dossier personnel : appuie en même temps sur les trois touches Maj, Commande et H.** [29]

   Ton dossier personnel est celui qui porte ton nom d'utilisateur ; son icône est un dossier avec une maison [31]. Apple l'appelle « dossier de départ » [29]. C'est lui que le signe `~` désigne dans le Terminal [15]. Il contient les dossiers de ton bureau, de tes documents, de tes téléchargements, de tes images, de ta musique [31].

   Maj est la touche des majuscules ; Commande est la touche déjà utilisée à l'étape 9. Non vérifié : la place exacte de Maj et le signe gravé dessus (d'habitude `⇧`).

   Apple donne ce raccourci pour le Finder : « ouvrir le dossier de départ du compte utilisateur macOS actuellement connecté » [29]. **Non vérifié : qu'il marche aussi dans cette fenêtre de choix.** Aucune page d'Apple lue ne le dit.

   Tu dois voir : la fenêtre afficher le contenu de ton dossier personnel, avec entre autres les dossiers du bureau, des documents et des téléchargements (leurs noms français : non vérifié).

   S'il ne se passe rien, ou si la fenêtre montre autre chose : ne choisis aucun dossier au hasard. Arrête-toi et montre la fenêtre au CEO.

**36. Valide ce dossier avec le bouton de la fenêtre de choix.**

   Non vérifié : le texte de ce bouton. Ne crée pas de nouveau dossier et n'ouvre aucun sous-dossier avant de valider.

   Pourquoi cet endroit : le plan technique prévoit plus tard la commande `cd ~/jeu-gestion-foot/jeu`. Elle ne sera vraie que si le dépôt est rangé directement dans ton dossier personnel, sous le nom `jeu-gestion-foot`.

   Tu dois voir : de retour dans la fenêtre « Clone a Repository », le champ « Local Path » affiche un chemin de la forme `/Users/` suivi de ton nom d'utilisateur, puis `/jeu-gestion-foot`. Un chemin est l'adresse d'un dossier sur ton Mac : la suite des dossiers à traverser pour y arriver, séparés par des barres obliques.

   Si le champ n'a pas cette forme (par exemple s'il s'arrête à ton nom d'utilisateur, ou s'il passe par `Documents`) : ne clique pas sur « Clone ». Montre la fenêtre au CEO. Non vérifié : je ne sais pas si l'application ajoute d'elle-même `/jeu-gestion-foot` au bout du chemin ; la page de GitHub ne le dit pas [22].

**37. En bas de la fenêtre « Clone a Repository », clique sur « Clone ».** [22]

   Tu dois voir : la copie se faire, puis GitHub Desktop afficher le dépôt (texte exact non vérifié : la page de GitHub ne dit pas ce que l'application affiche après ce clic [22]).

   Le contrôle sûr se fait à l'étape 45, dans le Terminal.

---

## Partie 5 : ouvrir le Terminal dans le dossier du dépôt

À quoi ça sert : une commande agit dans le dossier où le Terminal « se trouve ». Avant de lancer quoi que ce soit du projet, il faut donc placer le Terminal dans le dossier du dépôt.

**38. Ouvre l'application Terminal, comme aux étapes 13 à 15.** [12]

   Tu dois voir : l'invite, avec le signe `~` avant le `%`. Le `~` veut dire que le Terminal est dans ton dossier personnel. [12] [15]

**39. Tape `cd`, puis une espace. N'appuie pas encore sur Entrée.**

```
cd 
```

   `cd` est la commande qui place le Terminal dans un dossier. Elle est reprise du plan technique ; la page d'Apple que j'ai lue ne la décrit pas (non vérifié sur le site d'Apple). Seule, elle ne supprime rien et ne modifie rien.

   Tu dois voir : `cd` suivi d'une espace, sur la ligne de l'invite.

**40. Clique sur l'icône du Finder, dans le Dock, comme à l'étape 8.** [30]

   Tu dois voir : une fenêtre du Finder qui s'ouvre. [30]

**41. Appuie en même temps sur les trois touches Maj, Commande et H.** [29]

   C'est le raccourci d'Apple pour ouvrir ton dossier personnel, le « dossier de départ », dans le Finder [29]. Ce sont les mêmes touches qu'à l'étape 35.

   Tu dois voir : la fenêtre du Finder afficher le contenu de ton dossier personnel, avec parmi ses dossiers `jeu-gestion-foot`.

   Si `jeu-gestion-foot` n'y est pas : le dépôt a été rangé ailleurs à l'étape 36. Arrête-toi et dis-le au CEO.

**42. Fais glisser le dossier `jeu-gestion-foot` depuis la fenêtre du Finder jusque dans la fenêtre du Terminal.** [14]

   Les deux fenêtres doivent être visibles en même temps : au besoin, déplace celle du Finder avant de faire glisser.

   Tu dois voir : le chemin du dossier s'écrire tout seul après `cd`. Apple l'appelle le chemin absolu : l'adresse complète du dossier sur ton Mac [14]. Il doit avoir la forme `/Users/` suivi de ton nom d'utilisateur, puis `/jeu-gestion-foot`.

   Si le chemin est différent (par exemple s'il passe par `Documents` ou `GitHub`) : le dépôt n'est pas rangé là où le plan technique l'attend. Tu peux continuer les étapes 43 à 45, mais dis-le au CEO.

**43. Clique une fois dans la fenêtre du Terminal.**

   Pourquoi : pour que la touche Entrée de l'étape suivante aille bien au Terminal, et pas au Finder. Non vérifié : aucune page lue ne dit laquelle des deux fenêtres est active après le glisser.

   Tu dois voir : la fenêtre du Terminal au premier plan, avec la ligne `cd` suivie du chemin, inchangée.

**44. Appuie sur Entrée.**

   Tu dois voir : une nouvelle invite, où `jeu-gestion-foot` a remplacé le `~`. Apple indique que l'invite montre le dossier courant. [12]

**45. Tape cette commande, puis appuie sur Entrée.** Elle affiche la liste de ce que contient le dossier où se trouve le Terminal. Elle ne modifie rien. [13]

```
ls
```

   Tu dois voir : une liste de noms, avec entre autres `CLAUDE.md` et `memoire`.

   Si tu ne vois ni l'un ni l'autre : le Terminal n'est pas dans le bon dossier. Recommence à l'étape 39. Si cela se reproduit, montre l'écran au CEO.

   Si tu vois les deux : l'installation est terminée. Dis au CEO que tu es arrivé à l'étape 45, et donne-lui tes trois notes (version de macOS, puce, numéro du kit).

---

## Partie 6 : mettre à jour le dépôt quand Claude a envoyé du nouveau

À quoi ça sert : quand le CEO te dit qu'il a enregistré du nouveau sur GitHub, la copie de ton Mac ne change pas toute seule. Ces gestes la mettent à jour. À refaire à chaque fois.

**La règle qui évite presque toutes les pannes :** sur ton Mac, ne modifie, ne renomme et ne supprime rien à la main dans le dossier `jeu-gestion-foot`. Si tu l'as fait, dis-le au CEO avant de mettre à jour.

Les étapes 46 à 48 rouvrent GitHub Desktop là où tu l'as laissé à l'étape 22 : dans le dossier Téléchargements. Si la fenêtre de GitHub Desktop est déjà ouverte à l'écran, commence à l'étape 49.

**46. Clique sur l'icône du Finder, dans le Dock, comme à l'étape 8.** [30]

   Tu dois voir : une fenêtre du Finder qui s'ouvre. [30]

**47. Appuie en même temps sur les trois touches Option, Commande et L, comme à l'étape 9.** [29]

   Tu dois voir : la fenêtre du Finder afficher le contenu du dossier Téléchargements, avec l'application GitHub Desktop.

   Si l'application GitHub Desktop n'y est pas : ne la cherche pas ailleurs et ne la télécharge pas une seconde fois. Arrête-toi et dis-le au CEO (« SI ÇA COINCE », ligne L).

**48. Dans ce dossier, double-clique sur l'application GitHub Desktop.** [18]

   C'est le fichier d'application de l'étape 22. Ne double-clique pas sur le fichier zip.

   Tu dois voir : la fenêtre de GitHub Desktop qui s'ouvre. Non vérifié : ce qu'elle affiche à la réouverture ; le contrôle est l'étape 49.

   Non vérifié aussi : si ton Mac redemande une confirmation à cette ouverture. Si c'est la même demande qu'à l'étape 22, même conduite. Toute autre fenêtre : arrête-toi et montre-la au CEO.

**49. Regarde le menu déroulant « Current Branch » : il doit indiquer `main`.** [23]

   Une branche est une version parallèle du dépôt. Celle du projet s'appelle `main` : c'est sur elle que le CEO enregistre (confirmé par le CEO le 2026-12-10).

   Tu dois voir : le mot `main` à côté de « Current Branch ».

   Si tu lis autre chose que `main`, ou si tu ne vois pas « Current Branch » : ne change rien, et dis-le au CEO.

**50. Clique sur le bouton « Fetch origin ».** Son icône est faite de deux flèches qui forment un cercle. [23]

   Ce geste demande à GitHub s'il y a du nouveau. Il ne change encore rien dans ton dossier.

   Tu dois voir : l'un des deux cas du tableau. La page de GitHub ne décrit pas ce qui s'affiche après ce clic [23] : relue le 2026-12-10, elle ne dit rien du cas « rien de nouveau ».

   | La situation | Ce que tu dois voir | Ce que tu fais |
   |---|---|---|
   | Il y a du nouveau | Un bouton « Pull origin », dont l'icône est une flèche vers le bas [23]. Non vérifié : son emplacement, et s'il prend la place de « Fetch origin » | Tu passes à l'étape 51 |
   | Il n'y a rien de nouveau | Non vérifié. Je m'attends à ce qu'aucun bouton « Pull origin » n'apparaisse | Tu ne cliques sur rien d'autre : ta copie est déjà à jour, c'est fini. Si le CEO venait de t'annoncer du nouveau, dis-lui que rien n'est arrivé |

**51. Clique sur le bouton « Pull origin ».** [23]

   Ce geste fait descendre les nouveautés dans le dossier de ton Mac. N'utilise pas « Pull origin with rebase », que la page de GitHub cite à côté [23].

   Tu dois voir : la mise à jour se faire, sans message d'erreur (ce que l'application affiche ensuite : non vérifié). Le contrôle sûr est l'étape 52. Si un message apparaît, lis le paragraphe « Si GitHub Desktop refuse la mise à jour », juste après l'étape 52.

**52. Affiche ton dossier personnel dans le Finder, comme aux étapes 40 et 41, puis double-clique sur le dossier `jeu-gestion-foot` et cherche-y ce que le CEO t'a annoncé.**

   Le CEO dit dans son message ce qui a changé. Ce contrôle ne dépend pas de ce qu'affiche l'application.

   Tu dois voir : dans le dossier, ce que le message du CEO annonce. Si tu ne le trouves pas, dis-le au CEO, avec ce que tu as vu à l'étape 50.

**Si GitHub Desktop refuse la mise à jour : arrête-toi.** Ce n'est pas une étape, c'est une panne (« SI ÇA COINCE », ligne K).

   Tu la reconnais à un message d'erreur, ou à un message qui contient les mots « conflict » ou « merge ». La page de GitHub dit seulement qu'il faut alors résoudre les conflits [23] : ce n'est pas à toi de le faire.

   - Ne clique sur aucun des choix proposés.
   - Prends l'écran en photo et donne-le au CEO.
   - Ne supprime pas le dossier pour « repartir de zéro » sans que le CEO te le dise.

---

## Ce que ce guide ne couvre pas encore

**Lancer le socle.** Le socle n'existe pas : aucun code n'est écrit. Le dossier `jeu/` n'est pas dans le dépôt, et le programme `simu` non plus. Il n'y a donc rien à lancer aujourd'hui.

Pour mémoire, voici les commandes prévues par le plan technique (`technique/plan-technique.md`, section « Lancer et tester »). Elles sont **à venir, non testées**. Ce ne sont pas des étapes à suivre : aujourd'hui, elles répondraient par une erreur.

| Commande prévue | Ce qu'elle fera | État |
|---|---|---|
| `./simu match --graine 42` | Jouer un match | À venir, non testée |
| `./simu rejouer --graine 42` | Rejouer ce match et l'ouvrir dans le navigateur | À venir, non testée |
| `./simu lot --matchs 1000` | Jouer 1 000 matchs et afficher un tableau | À venir, non testée |

Elles se taperont depuis le dossier `jeu/` du dépôt, que le plan technique prévoit d'atteindre par `cd ~/jeu-gestion-foot/jeu` (à venir, non testé lui aussi). Ce guide sera complété à la livraison du socle.

Ce guide ne couvre pas non plus :

- le téléchargement des pièces de test au premier lancement, sur le Mac (jamais essayé, d'après le plan technique) ;
- l'installation de Godot (hors mission, pas pour maintenant) ;
- un éditeur de code (hors mission ; tu n'en as pas besoin) ;
- la mise à jour du kit .NET quand Microsoft en publiera un nouveau ;
- la mise à jour de macOS.

---

SI ÇA COINCE :

| | Ce que tu vois | Le remède |
|---|---|---|
| A | À l'étape 16, un message qui contient `command not found` | 1. Vérifie l'orthographe : `dotnet`, une espace, deux tirets, `version`. Apple donne ce même conseil [13]. 2. Quitte complètement le Terminal, rouvre-le, et retape la commande : Microsoft demande un nouveau Terminal après l'installation [5]. 3. Si le message revient : arrête-toi et dis-le au CEO, avec ta puce et le nom du fichier téléchargé. Microsoft écrit que son installateur doit régler le Mac tout seul [6] : s'il ne l'a pas fait, la réparation n'est pas une étape de ce guide |
| B | À l'étape 10, ou plus tard, tu t'aperçois que le fichier téléchargé porte le mot de l'autre puce (`x64` alors que ta puce est Apple, ou l'inverse) | C'est le mauvais fichier. S'il n'est pas encore ouvert : ne l'ouvre pas. S'il est déjà installé : Microsoft écrit que, sur un Mac à puce Apple, le kit x64 est rangé dans un dossier à part (`/usr/local/share/dotnet/x64/dotnet/`) [6]. Dans les deux cas : n'installe rien d'autre, ne supprime rien, dis-le au CEO |
| C | À l'étape 16, un numéro qui ne commence pas par `10.0.` | Un autre kit .NET est peut-être déjà présent sur ton Mac. Ne désinstalle rien. Donne le numéro au CEO |
| D | À l'ouverture d'un fichier téléchargé (étapes 11, 21, 22 ou 48), une alerte disant qu'Apple ne peut pas vérifier l'absence de logiciel malveillant, avec les boutons « Placer dans la corbeille » et « OK » [16] | Ne passe pas outre. Vérifie que tu as bien téléchargé le fichier depuis l'adresse de ce guide. Montre l'alerte au CEO |
| E | À l'étape 7, le téléchargement ne démarre pas | Au bout de 30 secondes, clique sur « click here to download manually » [5] |
| F | Dans GitHub Desktop, après la connexion : « The username or passphrase you entered is not correct » | GitHub l'explique par un accès bloqué au trousseau du Mac [19]. Le remède passe par l'application Trousseaux d'accès : ne le tente pas seul, montre le message au CEO |
| G | Dans GitHub Desktop : une erreur « Empty token » | GitHub conseille de se déconnecter puis de se reconnecter, mais sa page ne donne pas le geste pour se déconnecter [21] : non vérifié. Ne tente rien seul : montre l'erreur au CEO |
| H | À l'étape 33, le dépôt n'est pas dans la liste | Suis la voie de l'onglet « URL », décrite à l'étape 33, puis les étapes 34 à 37 [22]. Si cela échoue, vérifie avec le CEO que tu es connecté avec le bon compte GitHub |
| I | Un raccourci clavier ne fait pas ce qui est écrit : Option, Commande et L n'affichent pas le dossier Téléchargements (étapes 9, 20 et 47) ; Maj, Commande et H n'affichent pas ton dossier personnel (étapes 35 et 41) | Ne choisis, n'ouvre et ne déplace aucun dossier. Montre la fenêtre au CEO |
| J | Tout écran, bouton ou message qui n'est pas décrit ici | Arrête-toi, photo de l'écran, numéro de l'étape, et donne le tout au CEO |
| K | Aux étapes 50 ou 51, GitHub Desktop refuse la mise à jour : un message d'erreur, ou les mots « conflict » ou « merge » | Ne clique sur aucun des choix proposés. Photo de l'écran, et donne-la au CEO. Ne supprime pas le dossier du dépôt [23] |
| L | À l'étape 47, l'application GitHub Desktop n'est pas dans le dossier Téléchargements ; ou bien une fenêtre te propose de la déplacer ou te parle du dossier « Applications » | Ne la cherche pas ailleurs, ne la télécharge pas une seconde fois, ne clique sur rien. Dis-le au CEO, avec une photo de l'écran |
| M | À l'étape 11, le double-clic n'ouvre aucun installateur : il crée seulement un dossier, qui contient `dotnet` et `dnx` | C'est le mauvais fichier : l'archive de la colonne « Binaries », finie par `.tar.gz`. N'ouvre ni `dotnet` ni `dnx`. Suis l'encadré « Si le double-clic crée seulement un dossier », après l'étape 11 : il annonce ce qui part à la corbeille, puis te fait reprendre le fichier `.pkg` de la colonne « Installers » |

---

POUR DÉSINSTALLER :

Rien ne t'oblige à désinstaller. Cette rubrique sert si tu veux revenir en arrière.

### Retirer le dépôt de ton Mac

**Cette action supprime** la copie du dépôt qui est sur ton Mac. Le dépôt sur GitHub n'est pas touché. Fais glisser le dossier `jeu-gestion-foot` de ton dossier personnel vers la corbeille. Non vérifié : aucune page officielle lue pour ce geste, c'est le geste ordinaire du Mac.

### Retirer GitHub Desktop

Procédure de GitHub [24], dont la page est en anglais. Quatre gestes, dans cet ordre :

- **D'abord,** ouvre le Finder et va là où se trouve l'application. La page de GitHub dit : le dossier « Applications ». Chez toi, si tu as suivi ce guide, elle est dans le dossier Téléchargements, que tu affiches comme aux étapes 46 et 47. La page de GitHub ne traite pas ce cas : non vérifié.
- **Ensuite,** fais un clic droit sur GitHub Desktop et choisis « Move to Trash » (mettre à la corbeille ; intitulé français non vérifié).
- **Puis, et ce geste supprime définitivement tout ce qui se trouve dans ta corbeille, pas seulement GitHub Desktop :** dans la barre des menus, ouvre le menu Finder et choisis « Empty Trash » (vider la corbeille ; intitulé français non vérifié).
- **Enfin,** lis l'avertissement qui s'affiche, puis confirme.

La page de GitHub ne dit pas ce que deviennent les dépôts déjà copiés sur le Mac : non vérifié.

### Retirer le kit de développement .NET

**Toujours avec le CEO, jamais seul. À VALIDER PAR RAPHAËL.** Ce guide ne donne pas la commande qui désinstalle. Si tu préfères avoir cette commande écrite dans le guide, dis-le au CEO.

Pourquoi : la procédure officielle de Microsoft [10] passe par une commande qui **supprime sans demander de confirmation et sans passer par la corbeille**, et qui **demande le mot de passe de ton Mac**. Une faute de frappe dans cette commande peut supprimer autre chose que le kit. Elle n'est donc écrite nulle part dans ce guide. Le jour où tu veux retirer le kit, dis-le au CEO : il t'écrit les lignes exactes à partir de ce que ton Mac affiche, et vous le faites ensemble.

Ce que dit Microsoft (page mise à jour le 2026-09-25, lue dans une copie du 2026-10-14) [10] :

- Le kit est rangé dans `/usr/local/share/dotnet/`. Il y a un sous-dossier par pièce : le kit (`sdk`), les moteurs d'exécution (`shared`), et le lanceur (`host/fxr`). Un moteur d'exécution (« runtime » dans la page de Microsoft) est la pièce qui fait tourner un programme .NET une fois construit. Le lanceur est ce que Microsoft appelle « .NET host » ; sa page ne dit pas à quoi il sert (non vérifié : c'est la pièce qui démarre .NET quand on tape `dotnet`). Dans chaque sous-dossier, un dossier par version. Retirer le dossier d'une version, c'est retirer cette version.
- Microsoft déconseille de supprimer le dossier `dotnet` entier.
- Les numéros des dossiers ne sont pas tous les mêmes : le kit et ses moteurs d'exécution ont chacun le leur.
- Sur un Mac à puce Apple où un kit x64 aurait été installé par erreur, les dossiers sont différents (`/usr/local/share/dotnet/x64/dotnet/`). [6]

Microsoft propose aussi un outil de désinstallation à part [10]. Je ne l'ai pas retenu : ce serait un outil de plus à installer, et je n'ai pas lu sa page.

**Ce que tu peux préparer pour le CEO.** Ces deux commandes affichent des listes. Elles ne suppriment rien et ne demandent pas de mot de passe.

Préparation 1. Tape cette commande, puis Entrée. Elle affiche la liste des kits installés, avec leur dossier. [9]

```
dotnet --list-sdks
```

Tu dois voir : une ligne par kit, de la forme `10.0.405 [/usr/local/share/dotnet/sdk]` (le numéro sera le tien).

Préparation 2. Tape cette commande, puis Entrée. Elle affiche la liste des moteurs d'exécution installés, avec leur dossier. [9]

```
dotnet --list-runtimes
```

Tu dois voir : plusieurs lignes, de la forme `Microsoft.NETCore.App 10.0.16 [/usr/local/share/dotnet/shared/Microsoft.NETCore.App]`.

Préparation 3. Copie ces deux listes et donne-les au CEO. La suite se fait avec lui.

Contrôle après la désinstallation faite avec le CEO : relance la commande de la préparation 1. La ligne du kit retiré ne doit plus y être. Si le lanceur a été retiré lui aussi, la réponse est un message qui contient `command not found` (non vérifié : aucune page lue ne décrit ce que le Mac répond après une désinstallation).

---

CE QUE ÇA COÛTE : ce guide n'ajoute aucune dépense. Un point reste non vérifié : la formule de ton compte GitHub, qui existe déjà.

| Outil | Ce que dit la page officielle | Source |
|---|---|---|
| Kit de développement .NET 10 | « There are no licensing costs, including for commercial use. » (aucun coût de licence, y compris pour un usage commercial) | [11] |
| GitHub Desktop | « GitHub Desktop is a free, open source application » (une application gratuite, au code ouvert) | [17] |
| Terminal, Finder | Déjà sur ton Mac : la page d'Apple fait ouvrir le Terminal sans rien installer | [12] |
| Ton compte GitHub et le dépôt privé | Déjà en place : ce guide ne te fait rien souscrire. La formule gratuite de GitHub, « Free », est affichée à « $0 » et comprend « Unlimited public/private repositories » (dépôts publics et privés sans limite de nombre) [36] ; la documentation ajoute que les dépôts privés y ont des fonctions limitées [35]. **Non vérifié : la formule à laquelle ton compte est inscrit.** Je ne peux pas la voir. Si tu paies déjà quelque chose à GitHub, ce guide n'y change rien | [35] [36] |

---

## Les trois méthodes comparées pour récupérer le dépôt

| | A. GitHub Desktop (retenue) | B. `git` dans le Terminal | C. Télécharger le dépôt en fichier zip depuis le site |
|---|---|---|---|
| Ce qu'il faut installer | Une application, depuis le site officiel de GitHub : un zip à décompresser [18]. Pas besoin d'installer `git` à part [28] | Le programme `git`. La page de GitHub suppose qu'il est déjà là [25]. Sur un Mac, il passe par une demande d'installation d'outils d'Apple : non vérifié | Rien |
| Comment on s'identifie pour un dépôt privé | Par le navigateur, avec ton compte GitHub, une fois [21] | `git` demande un nom d'utilisateur et un mot de passe ; à la place du mot de passe, il faut un « personal access token », une longue clé à créer d'abord sur le site de GitHub. Le mot de passe ordinaire n'est plus accepté [26] | En étant connecté à GitHub dans le navigateur. La page lue ne parle pas des dépôts privés : non vérifié [27] |
| Nombre de gestes pour mettre à jour | Deux clics : « Fetch origin », puis « Pull origin » [23] | Une commande à taper, dans le bon dossier (commande non relue pour ce guide : non vérifié) | Tout refaire à chaque fois : trois clics sur le site (« Code », « Download ZIP ») [27], décompresser, puis remplacer l'ancien dossier à la main. Le zip est une photo du dépôt à un instant, sans son historique [27] |
| Coût | Gratuit [17] | Gratuit (non vérifié sur une page officielle) | Gratuit |
| Le risque principal pour toi | Une application en anglais, dont plusieurs écrans ne sont pas décrits par la documentation | Créer et garder une clé secrète ; une erreur se règle en ligne de commande | Travailler sans le savoir sur une vieille copie ; remplacer un dossier à la main, donc en supprimer un |

**Pourquoi A :** c'est la seule où l'identification et la mise à jour se font par des boutons, sans clé à créer et sans dossier à remplacer. Elle ajoute un outil, mais c'est un installateur officiel, sans gestionnaire de paquets ni script. **À VALIDER PAR RAPHAËL.**

---

VÉRIFIÉ LE : 2026-12-10, par `ops-poste`. Versions lues ce jour : .NET 10.0.16 ; kits de développement 10.0.405 (premier bloc de la page) et 10.0.116 (deuxième bloc) [4] ; GitHub Desktop : la page de téléchargement n'affiche pas de numéro de version [20].

Toutes les pages ont été ouvertes le 2026-12-10. L'outil de lecture a souvent servi une copie enregistrée de la page : la date de cette copie est donnée. Une page a pu changer depuis sa copie. Les pages 4, 7, 22 et 23 ont été rouvertes à la première reprise ; les pages 29 à 31 y ont été ajoutées. À la seconde reprise, le même jour : les pages 10, 12, 18, 21, 22, 24, 29 et 30 ont été rouvertes (mêmes copies), et les pages 32 à 36 ajoutées. Pour la version 3.1, le même jour : la page 4 a été rouverte (copie du 2026-12-10) pour relire les titres des trois colonnes, « OS », « Installers », « Binaries », et les deux liens de la ligne « macOS », « Arm64 (Apple Silicon) » et « x64 (Intel) », identiques dans les deux colonnes. La page des fichiers de la colonne « Binaries » n'a pas été ouverte : non relu ce jour.

**Ce que la Qualité a pu relire.** Son réseau n'ouvre qu'un seul site : elle a confirmé les pages 4, 5 et 11, et n'a pu ouvrir aucune des autres (rapport : `qualite/rapports/2026-12-10-verification-guide-installation.md`). Tout ce qui vient des pages d'Apple et de GitHub repose donc sur ma seule lecture.

**Les macOS acceptés par .NET 10 : deux pages, deux listes.** La page 7 (mise à jour le 2026/09/28, copie du 2026-12-06) : macOS 27, 26 et 15. La page 6 (mise à jour le 2026-04-23, copie du 2026-11-12) : macOS 26, 15 et 14. Décision du CEO, le 2026-12-10 (journal du projet : `memoire/journal/2026-12-10.md`) : la plus récente, la page 7, fait foi (étape 3).

| N° | Éditeur | Page | Lien | Date de la page | Date de la copie lue |
|---|---|---|---|---|---|
| 1 | Apple | Identifier la version de macOS installée sur votre Mac | https://support.apple.com/fr-afri/109033 | 9 novembre 2026 | 2026-11-15 |
| 2 | Apple | Ordinateurs Mac avec puce Apple | https://support.apple.com/fr-afri/116943 | 15 mai 2026 | 2026-11-15 |
| 3 | Apple | Télécharger et installer macOS | https://support.apple.com/fr-afri/102662 | 14 septembre 2026 | 2026-12-06 |
| 4 | Microsoft | Download .NET 10.0 | https://dotnet.microsoft.com/en-us/download/dotnet/10.0 | dernière version du 8 décembre 2026 | 2026-12-10 |
| 5 | Microsoft | Thanks for downloading .NET 10.0 SDK (v10.0.405), pages Arm64 et x64 | https://dotnet.microsoft.com/en-us/download/dotnet/thank-you/sdk-10.0.405-macos-arm64-installer et https://dotnet.microsoft.com/en-us/download/dotnet/thank-you/sdk-10.0.405-macos-x64-installer | non indiquée | non indiquée (lues le 2026-12-10) |
| 6 | Microsoft | Install .NET on macOS | https://learn.microsoft.com/en-us/dotnet/core/install/macos | 2026-04-23 | 2026-11-12 |
| 7 | .NET (dépôt officiel sur GitHub) | .NET 10 - Supported OS versions | https://github.com/dotnet/core/blob/main/release-notes/10.0/supported-os.md | 2026/09/28 | 2026-12-06 |
| 8 | Microsoft | dotnet command | https://learn.microsoft.com/en-us/dotnet/core/tools/dotnet | 2026-11-05 | 2026-11-10 |
| 9 | Microsoft | Check installed .NET versions on Windows, Linux, and macOS | https://learn.microsoft.com/en-us/dotnet/core/install/how-to-detect-installed-versions | 2026-11-11 | 2026-11-26 |
| 10 | Microsoft | Remove the .NET runtime and SDK | https://learn.microsoft.com/en-us/dotnet/core/install/remove-runtime-sdk-versions?pivots=os-macos | 2026-09-25 | 2026-10-14 |
| 11 | Microsoft | .NET is free | https://dotnet.microsoft.com/en-us/platform/free | non indiquée | non indiquée (lue le 2026-12-10) |
| 12 | Apple | Open or quit Terminal on Mac (en anglais) | https://support.apple.com/en-gb/guide/terminal/apd5265185d-f365-44cb-8b09-71a064a42125/mac | non indiquée | non indiquée (lue le 2026-12-10) |
| 13 | Apple | Execute commands and run tools in Terminal on Mac (en anglais) | https://support.apple.com/guide/terminal/execute-commands-and-run-tools-apdb66b5242-0d18-49fc-9c47-a2498b7c91d5/mac | non indiquée | 2026-12-06 |
| 14 | Apple | Drag items into a Terminal window on Mac (en anglais) | https://support.apple.com/guide/terminal/drag-items-into-a-terminal-window-trml106/mac | non indiquée | non indiquée (lue le 2026-12-10) |
| 15 | Apple | Specify files and folders in Terminal on Mac (en anglais) | https://support.apple.com/guide/terminal/specify-files-and-folders-apd3cf6fe02-3ec8-48f1-951f-866e52955fc8/mac | non indiquée | non indiquée (lue le 2026-12-10) |
| 16 | Apple | Ouvrir des apps en toute sécurité sur votre Mac | https://support.apple.com/fr-afri/102445 | 1er juin 2026 | 2026-11-28 |
| 17 | GitHub | About GitHub Desktop | https://docs.github.com/en/desktop/overview/about-github-desktop | non indiquée | 2026-10-27 |
| 18 | GitHub | Installing GitHub Desktop | https://docs.github.com/en/desktop/installing-and-authenticating-to-github-desktop/installing-github-desktop | non indiquée | 2026-11-19 |
| 19 | GitHub | Supported operating systems for GitHub Desktop | https://docs.github.com/en/desktop/overview/supported-operating-systems-for-github-desktop | non indiquée | 2026-11-07 |
| 20 | GitHub | Page de téléchargement de GitHub Desktop | https://desktop.github.com/download/ | non indiquée | 2026-09-11 |
| 21 | GitHub | Authenticating to GitHub in GitHub Desktop | https://docs.github.com/en/desktop/installing-and-authenticating-to-github-desktop/authenticating-to-github-in-github-desktop | non indiquée | 2026-11-17 |
| 22 | GitHub | Cloning and forking repositories from GitHub Desktop | https://docs.github.com/en/desktop/adding-and-cloning-repositories/cloning-and-forking-repositories-from-github-desktop | non indiquée | 2026-11-12 |
| 23 | GitHub | Syncing your branch in GitHub Desktop | https://docs.github.com/en/desktop/working-with-your-remote-repository-on-github-or-github-enterprise/syncing-your-branch-in-github-desktop | non indiquée | 2026-11-09 |
| 24 | GitHub | Uninstalling GitHub Desktop | https://docs.github.com/en/desktop/installing-and-authenticating-to-github-desktop/uninstalling-github-desktop | non indiquée | 2026-11-27 |
| 25 | GitHub | Cloning a repository | https://docs.github.com/en/repositories/creating-and-managing-repositories/cloning-a-repository | non indiquée | 2026-12-08 |
| 26 | GitHub | About remote repositories | https://docs.github.com/en/get-started/git-basics/about-remote-repositories | non indiquée | 2026-10-27 |
| 27 | GitHub | Downloading source code archives | https://docs.github.com/en/repositories/working-with-files/using-files/downloading-source-code-archives | non indiquée | 2026-10-30 |
| 28 | GitHub | Setting up GitHub Desktop | https://docs.github.com/en/desktop/installing-and-authenticating-to-github-desktop/setting-up-github-desktop | non indiquée | 2026-10-27 |
| 29 | Apple | Raccourcis clavier Mac (section « Raccourcis système et du Finder ») | https://support.apple.com/fr-afri/102650 | 17 septembre 2026 | 2026-12-07 |
| 30 | Apple | Use the Finder on Mac (en anglais) | https://support.apple.com/fr-ca/HT201732 | non indiquée | non indiquée (lue le 2026-12-10) |
| 31 | Apple | Folders that come with your Mac (en anglais) | https://support.apple.com/guide/mac-help/folders-that-come-with-your-mac-mchlp1143/mac | non indiquée | 2026-11-23 |
| 32 | Apple | Find what you need with Spotlight on Mac (en anglais) | https://support.apple.com/en-md/guide/mac-help/mchlp1008/mac | non indiquée | 2026-11-22 |
| 33 | Apple | Install and uninstall apps from the internet or a disc on Mac (en anglais) | https://support.apple.com/guide/mac-help/install-and-uninstall-other-apps-mh35835/mac | non indiquée | 2026-12-09 |
| 34 | Apple | View and open apps on Mac (en anglais) | https://support.apple.com/guide/mac-help/open-apps-in-spotlight-mh35840/mac | non indiquée | 2026-12-08 |
| 35 | GitHub | GitHub's plans | https://docs.github.com/en/get-started/learning-about-github/githubs-plans | non indiquée | 2026-10-27 |
| 36 | GitHub | GitHub plans and pricing | https://github.com/pricing | non indiquée | 2026-12-06 |

### Ce qui reste « non vérifié » dans ce guide, en une liste

1. Les écrans de l'installateur de .NET : leur nombre, leurs boutons, leur langue, l'écran de fin, la demande du mot de passe du Mac et l'endroit où elle s'affiche (étape 12).
2. L'endroit où ton navigateur range les fichiers téléchargés, si ce n'est pas le dossier Téléchargements ; la façon dont le Finder affiche le nom des fichiers ; le nom exact du fichier zip de GitHub Desktop, et le fait que le navigateur le décompresse ou non tout seul (étapes 9, 10, 20 et 21).
3. L'apparence du champ de recherche Spotlight et de ses résultats, les intitulés français du Terminal (étapes 13 à 15).
4. Le texte exact de la confirmation de macOS à la première ouverture de GitHub Desktop, et le fait qu'elle revienne ou non aux ouvertures suivantes (étapes 22 et 48).
5. L'écran de première ouverture de GitHub Desktop, et ce que l'application affiche quand on la rouvre (étapes 22 et 48).
6. S'il faut ranger GitHub Desktop dans le dossier « Applications », et le geste pour le faire (étape 22).
7. Le texte complet des boutons « Sign Into », l'invitation à revenir à l'application, une éventuelle demande liée au trousseau (étapes 26 à 29).
8. Le nom de l'onglet GitHub.com, l'écriture du dépôt dans la liste, ce qu'on voit après avoir cliqué sur le dépôt, et le nom du champ de l'onglet « URL » (étapes 32 et 33).
9. L'emplacement proposé par défaut dans « Local Path », l'apparence de la fenêtre de choix, le texte de son bouton, et le fait que l'application ajoute ou non `/jeu-gestion-foot` au chemin (étapes 34 et 36).
10. Le raccourci Maj, Commande et H dans la fenêtre de choix : Apple le donne pour le Finder seulement (étape 35). La place des touches Option, Commande et Maj et les signes gravés dessus, et les noms français des dossiers du dossier personnel.
11. Ce que GitHub Desktop affiche après « Clone » (étape 37).
12. La position du Dock (étapes 8, 40 et 46), et la fenêtre active après le glisser (étape 43).
13. La commande `cd` sur une page d'Apple : elle est reprise du plan technique (étape 39).
14. Ce que GitHub Desktop affiche après « Fetch origin » : l'emplacement du bouton « Pull origin », et le cas où il n'y a rien de nouveau (étape 50). Ce qu'il affiche après « Pull origin » (étape 51).
15. Le double-clic pour ouvrir un dossier dans le Finder (étape 52) : geste ordinaire du Mac, non lu sur une page officielle.
16. Le geste pour se déconnecter de GitHub Desktop (« SI ÇA COINCE », ligne G).
17. Les intitulés français de la corbeille, et le geste pour retirer le dossier du dépôt (désinstallation).
18. Ce que deviennent les dépôts déjà copiés sur le Mac après le retrait de GitHub Desktop ; le retrait de GitHub Desktop quand l'application est restée dans le dossier Téléchargements (désinstallation).
19. Le rôle du lanceur (« .NET host »), et ce que le Mac répond après une désinstallation du kit.
20. Pour les méthodes B et C du tableau : l'installation de `git` sur un Mac, sa commande de mise à jour, sa gratuité, et le téléchargement en zip d'un dépôt privé.
21. La formule à laquelle ton compte GitHub est inscrit. Le prix de la formule gratuite, lui, est lu [36].
22. Ce que `dotnet --version` affiche exactement sur un Mac, au-delà du numéro (étape 16).
