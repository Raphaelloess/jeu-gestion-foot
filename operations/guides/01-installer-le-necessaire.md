# Installer le nécessaire sur ton Mac

**Ce guide n'a été essayé sur aucun Mac. Raphaël est le premier à le suivre.**

**Si un écran diffère de ce qui est écrit ici :** arrête-toi. Ne clique sur rien d'autre. Copie le message affiché, ou prends l'écran en photo avec ton téléphone, et donne-le au CEO en disant à quelle étape tu en es (les étapes sont numérotées de 1 à 37). On corrige le guide, puis tu reprends.

- Guide écrit le 2026-12-10 par `ops-poste` (équipe Opérations), version 1.
- Il installe ce qu'il faut pour l'option A, validée le 2026-12-10 : la simulation en C# sur .NET 10.

---

À QUOI ÇA SERT : mettre sur ton Mac les deux choses dont tu auras besoin pour lancer le socle du prototype quand il existera : le kit de développement .NET 10 (ce qui fait tourner le code écrit par Claude) et une copie à jour du dépôt du projet.

CE QU'IL TE FAUT AVANT :

- Ton Mac, allumé, connecté à internet.
- Le mot de passe de ta session sur le Mac (celui que tu tapes pour l'ouvrir). Il te sera probablement demandé à l'étape 9.
- Le nom d'utilisateur et le mot de passe de ton compte GitHub (le site qui héberge le dépôt du projet). Ils te seront demandés à l'étape 21. Si ton compte utilise un code de vérification en deux étapes, garde ton téléphone à portée de main.
- De quoi noter trois choses : ta version de macOS, ta puce, et un numéro de version.

## Comment lire ce guide

- **Les mots nouveaux** sont expliqués à leur première apparition.
- **Les chiffres entre crochets, comme [4],** renvoient à la liste des pages officielles en fin de guide (rubrique « VÉRIFIÉ LE »). Chaque page y figure avec son lien et sa date.
- **« Non vérifié »** veut dire : aucune page officielle que j'ai lue ne décrit ce point. Je ne peux voir ni les écrans de ton Mac ni ceux des installateurs. Là où c'est écrit, attends-toi à ce que l'écran soit différent.
- **Les pages de Microsoft et de GitHub sont en anglais,** et l'application GitHub Desktop aussi. Les textes des boutons sont donc cités en anglais, entre guillemets, tels que tu les verras. Tu n'as pas besoin de comprendre l'anglais : il suffit de reconnaître les mots.
- **Une commande** est une ligne de texte que tu tapes dans l'application Terminal pour demander quelque chose à l'ordinateur. Ici, chaque commande est seule dans un cadre gris. Copie-la telle quelle, puis appuie sur la touche Entrée.

---

## Partie 1 : vérifier ton Mac

À quoi ça sert : savoir si ton Mac accepte .NET 10, et quel fichier tu devras télécharger.

**1. Clique sur le menu Pomme, en haut à gauche de l'écran.** [1]

   Tu dois voir : un menu qui se déroule.

**2. Dans ce menu, choisis « À propos de ce Mac ».** [1]

   Tu dois voir : une fenêtre qui affiche le nom de macOS (le système de ton Mac) et son numéro de version. Apple précise que l'apparence de cette fenêtre peut varier selon les versions. [1]

**3. Note le numéro de version de macOS, puis compare son premier nombre au tableau ci-dessous.**

   Les noms lus sur le site d'Apple : macOS 27 Golden Gate, macOS Tahoe 26, macOS Sequoia 15, macOS Sonoma 14, macOS Ventura 13, macOS Monterey 12. [1]

   | Le premier nombre | Ce que disent les pages de Microsoft | Ce que tu fais |
   |---|---|---|
   | 26 ou 15 | Accepté par les deux pages lues [6] [7] | Tu continues à l'étape 4 |
   | 27 | Accepté par la page la plus récente [7], absent de l'autre, plus ancienne [6] | Tu n'installes rien pour l'instant. Tu le dis au CEO, qui te répondra. **À VALIDER PAR RAPHAËL** : voir la note sous le tableau |
   | 14 | Accepté par la page la plus ancienne [6], absent de la plus récente [7] | Tu n'installes rien. Tu le dis au CEO |
   | 13 ou moins | Sur aucune des deux pages | Tu n'installes rien. Tu le dis au CEO |

   Pourquoi ce tableau est prudent : les deux pages officielles ne donnent pas la même liste.

   - La liste de référence de .NET 10, sur le dépôt officiel de .NET, mise à jour le 2026/09/28 : macOS 27, 26 et 15. [7]
   - La page d'installation pour Mac, sur le site de documentation de Microsoft, mise à jour le 2026-04-23 : macOS 26, 15 et 14. [6]

   J'ai retenu la lecture la plus stricte : seules les versions présentes sur les deux pages passent sans question. **À VALIDER PAR RAPHAËL :** pour macOS 27, ma proposition est de faire confiance à la page la plus récente [7] et d'installer ; c'est au CEO et à l'équipe Technique de le confirmer avant que tu le fasses.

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

   Ce que j'ai lu le 2026-12-10 : deux blocs, dans cet ordre. D'abord « SDK 10.0.405 », puis « SDK 10.0.116 ». Tu prends **le premier, celui du haut**. Le jour où tu installes, les numéros auront peut-être changé : c'est normal, prends toujours le premier bloc « SDK 10.0. ». Note son numéro. [4]

   **À VALIDER PAR RAPHAËL :** la page ne dit ni pourquoi il y a deux kits, ni lequel choisir. Je propose le premier parce que c'est celui que le plan technique nomme (10.0.405). L'équipe Technique doit le confirmer avant que tu installes : je le signale dans mon rapport.

**7. Dans le tableau de ce premier bloc, sur la ligne « macOS », dans la colonne « Installers », clique sur le lien qui correspond à ta puce.** [4] [6]

   | Ce que tu as noté à l'étape 4 | Le lien à cliquer |
   |---|---|
   | Arm64 (puce Apple) | « Arm64 (Apple Silicon) » |
   | x64 (puce Intel) | « x64 (Intel) » |

   Attention : la colonne « Binaries », à côté, propose les deux mêmes intitulés. Ce n'est pas la bonne colonne. Reste dans « Installers ».

   Tu dois voir : une nouvelle page dont le titre commence par « Thanks for downloading .NET 10.0 SDK », suivi du numéro du kit et de « macOS Arm64 Installer! » ou « macOS x64 Installer! ». Le téléchargement démarre tout seul. S'il n'a pas démarré au bout de 30 secondes, la page propose un lien « click here to download manually » : clique dessus. [5]

   Le fichier téléchargé s'appelait, le 2026-12-10 : `dotnet-sdk-10.0.405-osx-arm64.pkg` pour une puce Apple, `dotnet-sdk-10.0.405-osx-x64.pkg` pour une puce Intel. Le numéro au milieu suit celui du kit. Un fichier dont le nom finit par `.pkg` est un installateur : un fichier qui installe un programme quand on l'ouvre. [5]

   Vérifie le nom du fichier avant d'aller plus loin : il doit contenir `arm64` si ta puce est Apple, `x64` si elle est Intel.

**8. Quand le téléchargement est terminé, ouvre le fichier téléchargé.** [6]

   Où se trouve le fichier : non vérifié, cela dépend de ton navigateur. En général, il est dans le dossier « Téléchargements ».

   Tu dois voir : l'installateur de .NET qui s'ouvre. Microsoft montre une image de cette fenêtre mais ne la décrit pas. [6]

**9. Suis les étapes de l'installateur jusqu'au bout.** [5] [6]

   **Annonce, avant que tu commences :** l'installateur écrit dans un dossier du système, `/usr/local/share/dotnet/` [6] [9]. Il est donc probable que ton Mac te demande **le mot de passe de ta session**. Non vérifié : aucune page officielle lue ne décrit cette demande. Si elle apparaît dans la fenêtre de l'installateur que tu viens d'ouvrir toi-même, tu peux taper ton mot de passe.

   **Non vérifié : les écrans de l'installateur.** Microsoft écrit seulement « Follow the steps in the Installer » (suis les étapes de l'installateur) [6]. Je ne connais ni le nombre d'écrans, ni le texte des boutons. La règle :

   - tu ne changes aucun réglage proposé ;
   - tu avances jusqu'à ce que l'installateur annonce qu'il a terminé ;
   - si un écran te demande de choisir entre plusieurs options, ou si un message parle d'erreur ou d'échec, arrête-toi et montre-le au CEO.

   Tu dois voir, à la fin : un écran qui annonce que l'installation est terminée (texte exact non vérifié).

---

## Partie 3 : contrôler que le kit est installé

À quoi ça sert : demander à ton Mac quelle version du kit il a. S'il répond, l'installation a marché.

**10. Ouvre l'application Terminal : clique sur l'icône Spotlight dans la barre des menus (la barre tout en haut de l'écran), tape `Terminal` dans le champ de recherche, puis clique sur Terminal.** [12]

   Le Terminal est une application fournie avec ton Mac. On y tape des commandes, et l'ordinateur répond par du texte.

   Si le Terminal était déjà ouvert pendant l'installation : quitte-le d'abord par le menu Terminal, « Quit Terminal » dans la page d'Apple en anglais [12] (l'intitulé français n'a pas été lu : non vérifié), puis rouvre-le. Microsoft demande d'ouvrir un nouveau Terminal après l'installation. [5]

   Non vérifié : la forme de l'icône Spotlight et le nom français exact du champ de recherche (la page d'Apple lue est en anglais).

   Tu dois voir : une fenêtre avec une ligne de texte qui se termine par le signe `%`. Cette ligne s'appelle l'invite : elle indique que tu peux taper une commande. L'exemple donné par Apple est `michael@MacBook-Pro ~ %` ; chez toi, les noms seront les tiens. [12]

**11. Tape cette commande, puis appuie sur Entrée.** Elle affiche le numéro de version du kit de développement installé. Elle n'installe rien et ne supprime rien. [8]

```
dotnet --version
```

   Tu dois voir : un numéro qui commence par `10.0.`. Il devrait être le numéro que tu as noté à l'étape 6.

   Non vérifié : je n'ai pas vu la réponse de cette commande sur un Mac. Il est possible qu'au tout premier lancement, quelques lignes en anglais s'affichent avant le numéro. Ce qui compte est la ligne du numéro.

   Si tu vois un message qui contient `command not found` (commande introuvable) : va à la rubrique « SI ÇA COINCE », ligne A.

**12. Note ce numéro et donne-le au CEO.**

   Pourquoi : le kit installé là où Claude travaille n'a pas le même numéro que le tien. C'est prévu par le plan technique, mais l'équipe Technique doit connaître ton numéro exact.

---

## Partie 4 : récupérer le dépôt du projet sur ton Mac

À quoi ça sert : le dépôt est le dossier du projet, avec tout son historique, tel qu'il est rangé sur GitHub. Tu vas en faire une copie sur ton Mac, qui garde le lien avec GitHub pour pouvoir être mise à jour.

**La méthode retenue : l'application GitHub Desktop. À VALIDER PAR RAPHAËL.** C'est l'application de bureau officielle et gratuite de GitHub [17]. Les trois méthodes possibles sont comparées en fin de guide, rubrique « Les trois méthodes comparées ». Si tu préfères une autre méthode, dis-le au CEO avant de commencer cette partie.

GitHub Desktop demande macOS 12.0 ou plus récent [18] [19] : si tu as passé l'étape 3, c'est bon.

L'adresse du dépôt, pour mémoire : `https://github.com/Raphaelloess/jeu-gestion-foot`. Il est privé : toi seul, une fois identifié, peux le récupérer.

**13. Dans ton navigateur, va à cette adresse :** [18] [20]

```
https://desktop.github.com/download/
```

   Tu dois voir : la page de téléchargement de GitHub Desktop, en anglais.

**14. Clique sur le bouton de téléchargement qui correspond à ta puce.**

   Les deux pages officielles lues ne donnent pas le même texte de bouton :

   - la documentation dit : « Download for macOS » [18] ;
   - la page de téléchargement elle-même (copie du 2026-09-11) affiche : « Download for Apple silicon » (puce Apple) et « Download for Intel chip » (puce Intel). [20]

   Si tu vois deux boutons, prends celui de ta puce. Si tu n'en vois qu'un, « Download for macOS », prends-le.

   Tu dois voir : un fichier compressé (un fichier « zip », qui en contient d'autres) arriver dans ton dossier de téléchargements. [18]

**15. Dans ton dossier de téléchargements, double-clique sur le fichier zip de GitHub Desktop.** [18]

   Tu dois voir : le fichier se décompresse, et un fichier d'application nommé GitHub Desktop apparaît à côté. [18]

**16. Double-clique sur le fichier d'application GitHub Desktop.** [18]

   **Annonce :** comme l'application vient d'internet, ton Mac te demande si tu es sûr de vouloir l'ouvrir. C'est normal, tu peux accepter. Le texte exact du message et du bouton n'est pas donné par la page d'Apple : non vérifié. [16]

   Si, à la place, l'alerte dit qu'Apple ne peut pas vérifier l'absence de logiciel malveillant dans l'application : n'ouvre pas, ne force rien, et va à « SI ÇA COINCE », ligne D.

   Tu dois voir : GitHub Desktop qui s'ouvre. GitHub écrit que l'application se lance une fois l'installation terminée. [18]

   Non vérifié : ce que l'application affiche à sa toute première ouverture. Aucune page lue ne décrit cet écran. Quel qu'il soit, ne clique sur rien dans la fenêtre et passe à l'étape 17, qui se fait par la barre des menus.

   Non vérifié aussi : s'il faut ranger l'application dans le dossier « Applications ». La page d'installation n'en parle pas [18]. Ne déplace rien pour l'instant.

**17. Dans la barre des menus, clique sur « GitHub Desktop », puis sur « Settings ».** [21]

   Tu dois voir : une fenêtre « Settings » (réglages).

**18. Dans cette fenêtre, ouvre le volet « Accounts » (comptes).** [21]

   Tu dois voir : un ou plusieurs boutons dont le texte commence par « Sign Into » (se connecter à). [21]

**19. Clique sur le bouton « Sign Into » qui concerne GitHub.com.** [21]

   Il y en a un autre pour « GitHub Enterprise » : ce n'est pas le tien. Le texte complet des boutons n'est pas donné par la page : non vérifié.

   Tu dois voir : une fenêtre « Sign in Using Your Browser » (se connecter avec ton navigateur). [21]

**20. Clique sur « Continue With Browser ».** [21]

   Tu dois voir : ton navigateur internet s'ouvre sur une page de GitHub. [21]

**21. Dans le navigateur, tape ton nom d'utilisateur et ton mot de passe GitHub, puis clique sur « Sign in ».** [21]

   **Annonce :** c'est ici que tes identifiants GitHub sont demandés. Vérifie que l'adresse affichée par le navigateur commence bien par `https://github.com/` avant de les taper.

   - Si tu es déjà connecté à GitHub dans ce navigateur, la page ne te les redemande pas : suis ce qu'elle propose pour revenir à GitHub Desktop. [21]
   - Si ton compte utilise la vérification en deux étapes, GitHub te demande un code : tape-le et clique sur « Verify ». [21]

   Tu dois voir : une invitation à revenir à GitHub Desktop.

**22. Suis ce que la page propose pour revenir à GitHub Desktop.** [21]

   Non vérifié : le texte de cette invitation, et ce que GitHub Desktop affiche une fois la connexion faite. Non vérifié non plus : une éventuelle demande du mot de passe de ton Mac pour enregistrer la connexion dans le trousseau (le coffre à mots de passe du Mac). Si elle apparaît et te surprend, arrête-toi et demande au CEO.

   Tu dois voir : GitHub Desktop revenu au premier plan.

**23. Dans la barre des menus, clique sur « File », puis sur « Clone Repository ».** [22]

   « Clone » veut dire : copier le dépôt sur ton Mac en gardant le lien avec GitHub. « Repository » est le mot anglais pour dépôt.

   Tu dois voir : une fenêtre « Clone a Repository ». [22]

**24. Clique sur l'onglet qui correspond à GitHub.com, puis, dans la liste des dépôts, clique sur `jeu-gestion-foot`.** [22]

   Non vérifié : le nom exact de l'onglet, et la façon dont le dépôt est écrit dans la liste (peut-être `Raphaelloess/jeu-gestion-foot`).

   Si le dépôt n'est pas dans la liste : la page de GitHub dit qu'on peut aussi cliquer sur l'onglet « URL » pour indiquer l'emplacement du dépôt à la main [22]. Dans ce cas, colle l'adresse `https://github.com/Raphaelloess/jeu-gestion-foot`.

**25. À côté du champ « Local Path », clique sur « Choose... » et choisis ton dossier personnel.** [22]

   « Local Path » veut dire : l'endroit de ton Mac où la copie sera rangée. Ton dossier personnel est celui qui porte ton nom d'utilisateur ; c'est lui que le signe `~` désigne dans le Terminal [15]. Il contient d'habitude Bureau, Documents et Téléchargements.

   Pourquoi cet endroit : le plan technique prévoit plus tard la commande `cd ~/jeu-gestion-foot/jeu`. Elle ne sera vraie que si le dépôt est rangé directement dans ton dossier personnel, sous le nom `jeu-gestion-foot`.

   Non vérifié : la façon d'atteindre ton dossier personnel dans la fenêtre de choix, et l'emplacement que l'application propose par défaut.

   Tu dois voir : le champ « Local Path » afficher un chemin de la forme `/Users/` suivi de ton nom d'utilisateur, puis `/jeu-gestion-foot`.

   Si le champ n'a pas cette forme (par exemple s'il s'arrête à ton nom d'utilisateur, ou s'il passe par `Documents`) : ne clique pas sur « Clone ». Montre la fenêtre au CEO. Non vérifié : je ne sais pas si l'application ajoute d'elle-même `/jeu-gestion-foot` au bout du chemin.

**26. En bas de la fenêtre « Clone a Repository », clique sur « Clone ».** [22]

   Tu dois voir : la copie se faire, puis GitHub Desktop afficher le dépôt (texte exact non vérifié).

   Le contrôle sûr se fait à l'étape 31, dans le Terminal.

---

## Partie 5 : ouvrir le Terminal dans le dossier du dépôt

À quoi ça sert : une commande agit dans le dossier où le Terminal « se trouve ». Avant de lancer quoi que ce soit du projet, il faut donc placer le Terminal dans le dossier du dépôt.

**27. Ouvre l'application Terminal, comme à l'étape 10.** [12]

   Tu dois voir : l'invite, avec le signe `~` avant le `%`. Le `~` veut dire que le Terminal est dans ton dossier personnel. [12] [15]

**28. Tape `cd`, puis une espace. N'appuie pas encore sur Entrée.**

```
cd 
```

   `cd` est la commande qui place le Terminal dans un dossier. Elle est reprise du plan technique ; la page d'Apple que j'ai lue ne la décrit pas (non vérifié sur le site d'Apple).

   Tu dois voir : `cd` suivi d'une espace, sur la ligne de l'invite.

**29. Ouvre une fenêtre du Finder, affiche ton dossier personnel, et fais glisser le dossier `jeu-gestion-foot` jusque dans la fenêtre du Terminal.** [14]

   Le Finder est l'application du Mac qui montre tes dossiers et tes fichiers. Non vérifié : la façon d'afficher ton dossier personnel dans le Finder (aucune page d'Apple lue sur ce point).

   Tu dois voir : le chemin du dossier s'écrire tout seul après `cd`. Apple l'appelle le chemin absolu : l'adresse complète du dossier sur ton Mac [14]. Il doit avoir la forme `/Users/` suivi de ton nom d'utilisateur, puis `/jeu-gestion-foot`.

   Si le chemin est différent (par exemple s'il passe par `Documents` ou `GitHub`) : le dépôt n'est pas rangé là où le plan technique l'attend. Tu peux continuer les étapes 30 et 31, mais dis-le au CEO.

**30. Appuie sur Entrée.**

   Tu dois voir : une nouvelle invite, où `jeu-gestion-foot` a remplacé le `~`. Apple indique que l'invite montre le dossier courant. [12]

**31. Tape cette commande, puis appuie sur Entrée.** Elle affiche la liste de ce que contient le dossier où se trouve le Terminal. Elle ne modifie rien. [13]

```
ls
```

   Tu dois voir : une liste de noms, avec entre autres `CLAUDE.md` et `memoire`.

   Si tu ne vois ni l'un ni l'autre : le Terminal n'est pas dans le bon dossier. Recommence à l'étape 28. Si cela se reproduit, montre l'écran au CEO.

   Si tu vois les deux : l'installation est terminée. Dis au CEO que tu es arrivé à l'étape 31, et donne-lui tes trois notes (version de macOS, puce, numéro du kit).

---

## Partie 6 : mettre à jour le dépôt quand Claude a envoyé du nouveau

À quoi ça sert : quand le CEO te dit qu'il a enregistré du nouveau sur GitHub, la copie de ton Mac ne change pas toute seule. Ces gestes la mettent à jour. À refaire à chaque fois.

**La règle qui évite presque toutes les pannes :** sur ton Mac, ne modifie, ne renomme et ne supprime rien à la main dans le dossier `jeu-gestion-foot`. Si tu l'as fait, dis-le au CEO avant de mettre à jour.

**32. Ouvre GitHub Desktop.**

   Tu dois voir : la fenêtre de l'application, avec le dépôt `jeu-gestion-foot`.

**33. Regarde le menu déroulant « Current Branch » : il doit indiquer `main`.** [23]

   Une branche est une version parallèle du dépôt. Celle du projet s'appelle `main`.

   Si tu lis autre chose que `main` : ne change rien, et dis-le au CEO.

**34. Clique sur le bouton « Fetch origin ».** Son icône est faite de deux flèches qui forment un cercle. [23]

   Ce geste demande à GitHub s'il y a du nouveau. Il ne change encore rien dans ton dossier.

**35. Si un bouton « Pull origin » apparaît (icône : une flèche vers le bas), clique dessus.** [23]

   Ce geste fait descendre les nouveautés dans le dossier de ton Mac. N'utilise pas « Pull origin with rebase », qui peut être proposé à côté.

   | La situation | Ce que tu dois voir |
   |---|---|
   | Il y a du nouveau | Le bouton « Pull origin » apparaît après l'étape 34 [23]. Après ton clic, les fichiers annoncés par le CEO sont dans le dossier |
   | Il n'y a rien de nouveau | Non vérifié : la page de GitHub ne décrit pas ce cas. Je m'attends à ce que le bouton « Pull origin » n'apparaisse pas |

**36. Contrôle : ouvre le dossier `jeu-gestion-foot` dans le Finder et vérifie qu'un fichier annoncé par le CEO s'y trouve.**

   À chaque fois qu'il t'annonce du nouveau, le CEO te donne le nom d'un fichier créé ou modifié, et où il est rangé. C'est le contrôle le plus sûr, parce qu'il ne dépend pas de ce qu'affiche l'application.

**37. Si GitHub Desktop refuse la mise à jour, arrête-toi.**

   Tu le reconnais à un message d'erreur, ou à un message qui contient les mots « conflict » ou « merge ». La page de GitHub dit seulement qu'il faut alors résoudre les conflits [23] : ce n'est pas à toi de le faire.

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
| A | À l'étape 11, un message qui contient `command not found` | 1. Vérifie l'orthographe : `dotnet`, une espace, deux tirets, `version`. Apple donne ce même conseil [13]. 2. Quitte complètement le Terminal, rouvre-le, et retape la commande : Microsoft demande un nouveau Terminal après l'installation [5]. 3. Si le message revient : arrête-toi et dis-le au CEO, avec ta puce et le nom du fichier téléchargé. Microsoft écrit que son installateur doit régler le Mac tout seul [6] : s'il ne l'a pas fait, la réparation n'est pas une étape de ce guide |
| B | À l'étape 11, tu as une puce Apple et tu t'aperçois que le fichier téléchargé contenait `x64` | C'est le mauvais fichier. Microsoft écrit que, sur un Mac à puce Apple, le kit x64 est rangé dans un dossier à part (`/usr/local/share/dotnet/x64/dotnet/`) [6]. N'installe rien d'autre : dis-le au CEO |
| C | À l'étape 11, un numéro qui ne commence pas par `10.0.` | Un autre kit .NET est peut-être déjà présent sur ton Mac. Ne désinstalle rien. Donne le numéro au CEO |
| D | À l'ouverture d'un fichier téléchargé, une alerte disant qu'Apple ne peut pas vérifier l'absence de logiciel malveillant, avec les boutons « Placer dans la corbeille » et « OK » [16] | Ne passe pas outre. Vérifie que tu as bien téléchargé le fichier depuis l'adresse de ce guide. Montre l'alerte au CEO |
| E | À l'étape 7, le téléchargement ne démarre pas | Au bout de 30 secondes, clique sur « click here to download manually » [5] |
| F | Dans GitHub Desktop, après la connexion : « The username or passphrase you entered is not correct » | GitHub l'explique par un accès bloqué au trousseau du Mac [19]. Le remède passe par l'application Trousseaux d'accès : ne le tente pas seul, montre le message au CEO |
| G | Dans GitHub Desktop : une erreur « Empty token » | GitHub conseille de se déconnecter puis de se reconnecter [21] : refais les étapes 17 à 22. Si l'erreur revient, montre-la au CEO |
| H | À l'étape 24, le dépôt n'est pas dans la liste | Utilise l'onglet « URL » et colle l'adresse du dépôt [22]. Si cela échoue, vérifie avec le CEO que tu es connecté avec le bon compte GitHub |
| I | Tout écran, bouton ou message qui n'est pas décrit ici | Arrête-toi, photo de l'écran, numéro de l'étape, et donne le tout au CEO |

---

POUR DÉSINSTALLER :

Rien ne t'oblige à désinstaller. Cette rubrique sert si tu veux revenir en arrière.

### Retirer le dépôt de ton Mac

**Cette action supprime** la copie du dépôt qui est sur ton Mac. Le dépôt sur GitHub n'est pas touché. Fais glisser le dossier `jeu-gestion-foot` de ton dossier personnel vers la corbeille. Non vérifié : aucune page officielle lue pour ce geste, c'est le geste ordinaire du Mac.

### Retirer GitHub Desktop

Procédure de GitHub [24], dont la page est en anglais :

1. Ouvre le Finder et va dans le dossier « Applications ». (Si tu n'as jamais déplacé l'application, elle est restée là où tu l'as décompressée, à l'étape 15 : la page de GitHub ne traite pas ce cas.)
2. Fais un clic droit sur GitHub Desktop et choisis « Move to Trash » (mettre à la corbeille ; intitulé français non vérifié).
3. **Cette étape supprime définitivement tout ce qui se trouve dans ta corbeille, pas seulement GitHub Desktop.** Dans la barre des menus, ouvre le menu Finder et choisis « Empty Trash » (vider la corbeille ; intitulé français non vérifié).
4. Lis l'avertissement qui s'affiche, puis confirme.

La page de GitHub ne dit pas ce que deviennent les dépôts déjà copiés sur le Mac : non vérifié.

### Retirer le kit de développement .NET

**Ne le fais pas seul.** La procédure officielle de Microsoft passe par une commande qui **supprime sans demander de confirmation et sans passer par la corbeille**, et qui **demande le mot de passe de ton Mac**. Une faute de frappe dans cette commande peut supprimer autre chose que le kit. Préviens le CEO, qui t'écrira les lignes exactes à partir de ce que ton Mac affiche.

Ce que dit Microsoft (page mise à jour le 2026-09-25, lue dans une copie du 2026-10-14) [10] :

- Le kit est rangé dans `/usr/local/share/dotnet/`. Il y a un sous-dossier par pièce : le kit (`sdk`), les moteurs d'exécution (`shared`), et le lanceur (`host/fxr`). Dans chacun, un dossier par version. Retirer le dossier d'une version, c'est retirer cette version.
- Microsoft déconseille de supprimer le dossier `dotnet` entier.
- Les numéros des dossiers ne sont pas tous les mêmes : le kit et ses moteurs d'exécution ont chacun le leur.

Étape 1. Tape cette commande, puis Entrée. Elle affiche la liste des kits installés, avec leur dossier. Elle ne supprime rien. [9]

```
dotnet --list-sdks
```

Tu dois voir : une ligne par kit, de la forme `10.0.405 [/usr/local/share/dotnet/sdk]` (le numéro sera le tien).

Étape 2. Tape cette commande, puis Entrée. Elle affiche la liste des moteurs d'exécution installés, avec leur dossier. Elle ne supprime rien. [9]

```
dotnet --list-runtimes
```

Tu dois voir : plusieurs lignes, de la forme `Microsoft.NETCore.App 10.0.16 [/usr/local/share/dotnet/shared/Microsoft.NETCore.App]`.

Étape 3. Copie ces deux listes et donne-les au CEO.

Étape 4, **à ne faire qu'avec les lignes exactes écrites par le CEO.** La commande de Microsoft a cette forme [10] :

```
sudo rm -rf /usr/local/share/dotnet/sdk/NUMERO-DU-KIT
```

Ce qu'elle fait, mot par mot :

- `sudo` lance la commande avec les droits d'administrateur. **C'est ce mot qui fait demander le mot de passe de ton Mac.** Il est habituel que rien ne s'affiche pendant que tu le tapes (non vérifié).
- `rm -rf` **supprime** le dossier indiqué et tout son contenu, sans confirmation, sans corbeille.
- `NUMERO-DU-KIT` est à remplacer par le numéro affiché à l'étape 1. **Ne lance jamais la ligne telle qu'elle est écrite ci-dessus, et ne la lance jamais avec un chemin incomplet ou une espace au milieu du chemin.**

Les moteurs d'exécution et le lanceur se retirent par la même commande, avec leurs propres dossiers et leurs propres numéros [10]. Sur un Mac à puce Apple où un kit x64 aurait été installé par erreur, les dossiers sont différents (`/usr/local/share/dotnet/x64/dotnet/`) [6].

Microsoft propose aussi un outil de désinstallation à part [10]. Je ne l'ai pas retenu : ce serait un outil de plus à installer, et je n'ai pas lu sa page.

Contrôle après désinstallation : relance `dotnet --list-sdks`. La ligne du kit retiré ne doit plus y être. Si le lanceur a été retiré lui aussi, la réponse est un message qui contient `command not found` (non vérifié : aucune page lue ne décrit ce que le Mac répond après une désinstallation).

---

CE QUE ÇA COÛTE : rien.

| Outil | Ce que dit la page officielle | Source |
|---|---|---|
| Kit de développement .NET 10 | « There are no licensing costs, including for commercial use. » (aucun coût de licence, y compris pour un usage commercial) | [11] |
| GitHub Desktop | « GitHub Desktop is a free, open source application » (une application gratuite, au code ouvert) | [17] |
| Terminal, Finder | Déjà sur ton Mac : la page d'Apple fait ouvrir le Terminal sans rien installer | [12] |
| Ton compte GitHub et le dépôt privé | Déjà en place. Leur prix n'a pas été relu pour ce guide : non vérifié | — |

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

VÉRIFIÉ LE : 2026-12-10, par `ops-poste`. Versions lues ce jour : .NET 10.0.16, kits de développement 10.0.405 et 10.0.116 [4] ; GitHub Desktop : la page de téléchargement n'affiche pas de numéro de version [20].

Toutes les pages ont été ouvertes le 2026-12-10. L'outil de lecture a souvent servi une copie enregistrée de la page : la date de cette copie est donnée. Une page a pu changer depuis sa copie.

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

### Ce qui reste « non vérifié » dans ce guide, en une liste

1. Les écrans de l'installateur de .NET : leur nombre, leurs boutons, l'écran de fin, la demande du mot de passe du Mac (étape 9).
2. L'endroit où ton navigateur range les fichiers téléchargés (étapes 8 et 15).
3. La forme de l'icône Spotlight et les intitulés français du Terminal (étape 10).
4. Le texte exact de la confirmation de macOS à la première ouverture de GitHub Desktop (étape 16).
5. L'écran de première ouverture de GitHub Desktop ; s'il faut ranger l'application dans « Applications » (étape 16).
6. Le texte complet des boutons « Sign Into », l'invitation à revenir à l'application, une éventuelle demande liée au trousseau (étapes 19 à 22).
7. Le nom de l'onglet GitHub.com, l'écriture du dépôt dans la liste, l'emplacement proposé par défaut, la façon dont le champ « Local Path » se remplit (étapes 24 et 25).
8. La façon d'afficher ton dossier personnel dans le Finder et dans la fenêtre de choix (étapes 25 et 29).
9. La commande `cd` sur une page d'Apple : elle est reprise du plan technique (étape 28).
10. Ce que GitHub Desktop affiche quand il n'y a rien de nouveau (étape 35).
11. Les intitulés français de la corbeille, et le geste pour retirer le dossier du dépôt (désinstallation).
12. Le fait que rien ne s'affiche quand on tape un mot de passe après `sudo`, et ce que le Mac répond après une désinstallation.
13. Pour les méthodes B et C du tableau : l'installation de `git` sur un Mac, sa commande de mise à jour, sa gratuité, et le téléchargement en zip d'un dépôt privé.
14. Le prix du compte GitHub et du dépôt privé.
15. Ce que `dotnet --version` affiche exactement sur un Mac, au-delà du numéro (étape 11).
