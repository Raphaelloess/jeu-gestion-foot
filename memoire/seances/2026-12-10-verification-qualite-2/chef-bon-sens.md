# Le Head of Common Sense (`chef-bon-sens`)

Vérification Qualité n° 2 du 2026-12-10 : le guide d'installation, puis la liste des tests et la spécification des étapes 1 et 2. Ce fichier ne contient que ce que cet agent a dit, mot pour mot.

## PLAN DE VÉRIFICATION

Pas d'outil Agent : je rends le plan. J'ai lu pour cadrer, je n'ai rien contrôlé.

```
TÂCHE 1 : vérifier A, maintenant
  POUR : qualite-verificateur
  LIVRABLE : qualite/rapports/2026-12-10-verification-guide-installation.md
  CRITÈRE : sept critères jugés à la ligne ; étapes et renvois contrôlés ; commandes dotnet
            essayées ; verdicts contenu, sources, ensemble
  DÉPEND DE : rien
TÂCHE 2 : vérifier B, état repris
  POUR : qualite-verificateur, seconde instance
  LIVRABLE : qualite/rapports/2026-12-10-verification-tests-et-spec-etapes-1-2.md
  CRITÈRE : points de la relecture technique suivis un à un ; exemples recalculés ; sept seuils
            comparés ; compte refait ; un verdict
  DÉPEND DE : la reprise
```

**Mes choix pour B**
- Le vérificateur, pas le gardien du doc : il faut recalculer des angles, et le gardien n'a pas Bash. Perdu : la fidélité suivie aux chapitres 3 et 6.
- Avant ta liste, les 21 points de la relecture technique : sans seconde relecture, c'est la seule preuve du critère 7.
- Les sept seuils, pas un échantillon : il n'y en a que sept.

**À savoir**
- A ne sera pas ACCEPTÉ ici : 3 pages sur 31 sont sur le seul site qui répondait ce matin. Raphaël peut lever le doute sans risque : partie 1, quatre étapes, rien à installer.
- B : si seule la spécification est reprise, la liste des tests et le modèle de données peuvent la contredire. Contrôlé.
- B : 22 tests annoncés, dont cinq jugés non calculables par la relecture technique. En repères chiffrés établis, la liste est sous cinq, et le dit. Le garde-fou du board se joue là : à porter à Raphaël, quel que soit le verdict.

## CONSIGNE A, mot pour mot, pour `qualite-verificateur` (à lancer maintenant)

```
Tu es lancé par le CEO pour le compte de chef-bon-sens (vérification Qualité n° 2, 2026-12-10).
Tu es le seul sous-agent sur ce livrable. Applique ton skill revue-de-livrable. Tu constates, tu
ne corriges rien.

TÂCHE : vérifier le guide d'installation.
LIVRABLE CONTRÔLÉ : /home/user/jeu-gestion-foot/operations/guides/01-installer-le-necessaire.md
(version 2, 47 étapes).
FICHE : /home/user/jeu-gestion-foot/memoire/missions/2026-12-10-guide-installation.md. Ses sept
critères, ses contraintes et son « hors mission » font foi mot pour mot.

LIS D'ABORD
1. memoire/contexte-jeu.md, la fiche, puis le guide en entier.
2. .claude/skills/guide-d-installation/SKILL.md : le format et les règles.
3. technique/plan-technique.md : seulement « Technologies retenues » (avec « Version figée ») et
   « Lancer et tester ».
4. technique/decisions/2026-12-10-choix-des-technologies.md : sections 4 (partie .NET) et 13.
5. memoire/seances/2026-12-10-guide-installation/chef-operations.md (exigences a à k, cinq points
   à reprendre) et ops-poste.md (ce que l'auteur dit avoir corrigé). La version 2 n'a été relue
   par personne : ne te fie pas à ces rapports, contrôle dans le guide.

CONTRÔLES, DANS CET ORDRE
1. Existence et format. Fichier complet, sans blanc. L'avertissement « essayé sur aucun Mac » en
   tête. Les rubriques du skill : À QUOI ÇA SERT, CE QU'IL TE FAUT AVANT, SI ÇA COINCE, POUR
   DÉSINSTALLER, VÉRIFIÉ LE.
2. Les sept critères de la fiche, un par un : rempli, rempli en partie, non rempli, avec la ligne.
   Pour le critère 2, dis ce qui est « non vérifié » parce que la fiche le permet, et ce qui
   manque sans être signalé. Pour le critère 7 : une ligne du tableau des coûts est « non
   vérifié » sous le titre « rien » ; juge-le.
3. Les cinq points de reprise et les exigences f, g, i, k du chef : traités ou non, avec la ligne.
4. Les 47 étapes, une par une. Pour chacune : une seule action ? un « Tu dois voir » ? une
   conduite écrite si on voit autre chose ? N'écris dans le rapport que les étapes en défaut, et
   le compte.
5. Renvois et comptes. Le guide est passé de 37 à 47 étapes : contrôle chaque « étape N » citée
   dans le texte, dans SI ÇA COINCE, dans POUR DÉSINSTALLER et dans la liste des « non vérifié » ;
   chaque numéro entre crochets ; chaque compte annoncé (47 étapes, cinq commandes, 31 pages,
   17 points). Un renvoi faux arrête Raphaël au mauvais endroit.
6. Commandes. Liste chaque cadre gris. Chacun a-t-il une phrase qui dit ce qu'il fait ? Aucun ne
   supprime ni ne demande un mot de passe ? Cherche dans tout le guide : sudo, rm, curl, brew, un
   script, un gestionnaire de paquets. Attendu : rien.
7. Essai réel, sur Linux seulement. Lance `command -v dotnet`. Si la commande est absente :
   n'installe rien, écris NON ESSAYÉ. Sinon lance `dotnet --version` ; puis la même commande avec
   la variable DOTNET_CLI_HOME pointée sur un dossier vide créé pour l'essai, hors du dépôt (pour
   imiter un tout premier lancement) ; puis `dotnet --list-sdks` et `dotnet --list-runtimes`.
   Recopie ce qui s'affiche. Compare à l'étape 13 et à « POUR DÉSINSTALLER » : la forme seulement
   (un numéro en 10.0., des lignes avant le numéro ou non, « numéro [dossier] »). Le numéro et les
   dossiers d'un Mac ne se contrôlent pas ici : écris-le. Contrôle aussi que CLAUDE.md et memoire
   existent à la racine du dépôt (étape 41). Rien d'autre : ni Mac, ni application graphique. Les
   commandes ./simu se jugent écrites : aucun code du jeu n'existe.
8. Accord avec le plan technique. Ce que le guide dit du plan est-il exact (étapes 6 et 14 : kit
   minimal et non exact, numéros différents sur les deux machines ; étape 32 : `cd
   ~/jeu-gestion-foot/jeu` ; les trois commandes « à venir, non testées ») ? Dans l'autre sens :
   relève ce que le guide rend faux ou périmé dans le plan. Tu ne touches pas au plan.
9. Lecture à blanc. Suis le guide comme quelqu'un qui ne code pas et ne lit pas l'anglais. Relève
   chaque endroit où il doit deviner, ou bien où un « non vérifié » tombe sans règle d'arrêt.
   Regarde en particulier : l'étape 9 (installateur non décrit) ; les étapes 18 et 19 (premier
   écran de GitHub Desktop) ; les étapes 31 et 32 (choix du dossier) ; l'étape 42 (« Ouvre GitHub
   Desktop » : l'application est restée dans le dossier de téléchargements, le guide dit-il
   comment la retrouver ?).
10. Règles et contraintes : installateurs officiels seulement ; le moins d'outils possible
   (GitHub Desktop est un outil en plus : est-il bien « À VALIDER PAR RAPHAËL » ?) ; rien du hors
   mission (Godot, socle, éditeur de code) écrit comme une étape ; chaque mot nouveau expliqué à
   sa première apparition (sondage sur dix mots).

SOURCES : UN ESSAI PAR SITE, PAS PAR PAGE
Commande, adresse seule : curl -sS -L --max-time 40 -o <fichier> -w 'code=%{http_code}\n'
<adresse>. Range les pages dans un dossier neuf hors du dépôt ; tu n'y cherches que du texte.
- dotnet.microsoft.com, pages [4], [5] (deux adresses) et [11] : contrôle tout. Titre « Download
  .NET 10.0 » ; partie « Build apps - SDK » ; premier bloc « SDK 10.0.405 », deuxième « SDK
  10.0.116 » ; colonnes « OS », « Installers », « Binaries » ; ligne macOS : « Arm64 (Apple
  Silicon) » et « x64 (Intel) » ; pages [5] : le titre, « click here to download manually », les
  deux noms de fichier en .pkg, la demande d'ouvrir un nouveau Terminal ; page [11] : la phrase
  sur le coût. Si le numéro du premier bloc a changé depuis ce matin, note-le : le guide le
  prévoit, ce n'est pas un CONTREDIT. Relève aussi toute mention des versions de macOS acceptées.
- support.apple.com : essaie [1]. Si elle s'ouvre : [1], [2], [12], [14], [29], puis [16], [13],
  [15], [30], [31], [3] dans cet ordre, tant que tu peux.
- learn.microsoft.com : essaie [6]. Si elle s'ouvre : [6], [10], puis [9], [8].
- github.com : essaie [7] (macOS 27, 26, 15).
- docs.github.com : essaie [22]. Si elle s'ouvre : [22], [21], [23], [18], puis [19], [24], [17].
- desktop.github.com : essaie [20].
Classe chaque page : CONFIRMÉ, CONTREDIT, PASSAGE INTROUVABLE, INACCESSIBLE, NON ESSAYÉE. Un site
refusé : toutes ses pages sont INACCESSIBLES, l'erreur recopiée une fois, aucun second essai.
Tu ne contournes rien : pas de copie en cache, pas d'autre site, rien confirmé de mémoire. Tu ne
télécharges aucun installateur. Si [6] et [7] sont inaccessibles, écris en clair que le tableau
de l'étape 3 (quel macOS peut installer) repose sur une page que la Qualité n'a pas lue.

INTERDITS
- Dans aucune commande : l'adresse du dépôt du projet écrite dans le guide, le nom de compte
  qu'elle contient, le nom du projet ou celui de Raphaël. Tu n'ouvres pas cette adresse.
- Tu n'installes rien. Tu ne modifies ni le guide, ni technique/, ni specs/.

VERDICTS, comme dans qualite/rapports/2026-12-10-verification-plan-technique.md
- CONTENU : ACCEPTÉ ou À REPRENDRE. À REPRENDRE dès qu'un critère n'est pas rempli hors de ce que
  la fiche permet, qu'un renvoi est faux, qu'une commande n'est pas annoncée, ou qu'une étape
  laisse Raphaël deviner sans règle d'arrêt.
- SOURCES : À REPRENDRE si un seul CONTREDIT ; NON VÉRIFIABLE si une page d'un fait prioritaire
  est inaccessible (fichier selon la puce [4] [5] ; macOS acceptés [6] [7] ; gestes de GitHub
  Desktop [18] [21] [22] [23] ; désinstallation [10] ; gratuité [11] [17]) ; ACCEPTÉ sinon.
- ENSEMBLE : un seul mot. À REPRENDRE si l'un des deux l'est ; sinon NON VÉRIFIABLE si les
  sources le sont ; sinon ACCEPTÉ.
- En plus, un constat et non une décision : les parties du guide que Raphaël peut suivre
  aujourd'hui sans rien risquer, et pourquoi.

RAPPORT
- qualite/rapports/2026-12-10-verification-guide-installation.md : les verdicts en tête, « Ce que
  j'ai réellement fait » (fichiers lus, commandes lancées, ce qu'elles ont affiché), les constats
  contrôle par contrôle, « À reprendre » (où, quoi, ce qui est attendu), « Comment vérifier ce
  rapport sans lire de code », « Ce que ce rapport ne couvre pas ». Dis si tu as consulté la
  mémoire utilisateur.
- Par exception à ta fiche de poste, à la demande du CEO : recopie ton rapport final dans
  memoire/seances/2026-12-10-verification-qualite-2/qualite-verificateur-guide-installation.md.
  Aucun autre fichier.
- Une autre instance vérifiera specs/ plus tard : n'y touche pas.
```

## CONSIGNE B, mot pour mot, pour `qualite-verificateur` (à lancer après la reprise par l'auteur)

```
Tu es lancé par le CEO pour le compte de chef-bon-sens (vérification Qualité n° 2). Tu es le seul
sous-agent sur ces livrables. Applique ton skill revue-de-livrable. Tu constates, tu ne corriges
rien.

TÂCHE : vérifier la liste des tests décidables et la spécification des étapes 1 et 2 du moteur,
dans leur état repris.
LIVRABLES CONTRÔLÉS, dans /home/user/jeu-gestion-foot/ :
- specs/moteur-de-match/01-etapes-1-2.md
- specs/equilibrage/01-tests-decidables-etapes-1-2.md
- specs/modele-de-donnees.md
FICHE : memoire/missions/2026-12-10-tests-et-spec-etapes-1-2.md. Ses huit critères font foi.

CONTRÔLE 0, AVANT TOUT : LA REPRISE EST-ELLE FAITE ?
Lis memoire/seances/2026-12-10-tests-et-spec-etapes-1-2/ (les quatre fichiers). Tu dois y trouver
la relecture du Game Director et la trace de reprise de l'auteur. S'il n'y a pas de trace de
reprise, ou si un fichier est absent ou coupé : arrête-toi, verdict NON VÉRIFIABLE, dis pourquoi.
Note quels fichiers la reprise a touchés. Les numéros de ligne ont bougé : cite toujours le
numéro de règle ou le titre de section, puis la ligne du jour.

LIS ENSUITE
- memoire/contexte-jeu.md ; la fiche ; les trois livrables en entier.
- conception/version-independant/07-le-moteur-de-match.md en entier. Dans les chapitres 3 et 6 :
  seulement un passage que la spécification cite et que tu veux contrôler.
- recherche/statistiques/01-reperes-moteur-etapes-1-2.md : section 1 (lignes « Fourchettes » des
  indicateurs 1 à 6), sections 2, 5 et 6.
- recherche/tactique/01-effets-tactiques-etapes-1-2.md : « Vue d'ensemble des effets retenus »,
  les effets de forme et de conséquence, « Ce qu'on n'a pas pu établir ».
- technique/plan-technique.md : « Le contrat du moteur de match », « Le journal de match », « Les
  seuils : un seul fichier ». Note la version du plan que tu lis.
- memoire/decisions/2026-12-10-que-construire-en-premier.md : la section « Garde-fous » de la
  synthèse.

CONTRÔLES, DANS CET ORDRE. Les contrôles 1 à 6 sont obligatoires. Un contrôle que tu n'as pas pu
finir s'écrit « non fait, arrêté à tel endroit », jamais « conforme ».

1. Les points de reprise (critère 7). La note « RELECTURE TECHNIQUE » en tête de la spécification
   liste P1 à P15 et T1 à T6, plus des remarques : quatre écarts de lecture pour l'Équilibreur,
   deux allures sans valeur (R66, R68), quatre nombres en dur, R57 non marquée, des moyens de
   vérification faibles. Ajoute les points demandés par le Game Director dans sa relecture. Un
   tableau, une ligne par point : traité (règle, ligne), renvoyé en clair à Raphaël ou à la
   Technique (où), ou non traité. Tu ne juges pas si la réponse est la bonne règle de jeu : tu
   juges qu'elle est écrite et qu'un développeur n'a plus à deviner. design-technique n'a pas
   relu l'état repris : écris-le.
2. Les exemples chiffrés. Refais chaque étape des trois exemples avec un outil de calcul de la
   session (python3, awk ou bc), jamais de tête ; colle tes commandes. Pars des règles et du
   tableau « Les valeurs de réglage du moteur », pas des nombres recopiés dans l'exemple. Applique
   la notation des angles telle qu'elle est écrite après reprise (P1) : avant reprise, lue à la
   lettre, l'étape 5 de l'exemple 2 donnait un but et non un arrêt. Un tableau : étape, valeur
   écrite, valeur recalculée, juste ou faux (juste : écart d'au plus une unité du dernier chiffre
   affiché). Puis S02 (arrêt à 48 mètres, P3), S18 et S19 (P12) si la reprise leur a donné de
   quoi être recalculées ; sinon dis où en est le point.
3. Les seuils et les sens (critère 2). Les sept fourchettes, toutes : ETA1 à ETA5, FRA1, FRA2,
   dans chaque fiche de test et dans le tableau récapitulatif, comparées au tableau « Le repère
   proposé pour chaque indicateur » (fiche statistiques, section 5), à la ligne « Fourchettes » de
   l'indicateur (section 1) et à son classement (section 2). Identiques, bornes et unité ? Statut
   « Établi » ? Puis tout autre chiffre de football écrit dans la liste des tests ou dans la
   spécification : retrouvé dans une fiche de recherche, ou « sans origine ». Liste chaque chiffre
   tiré d'une ligne « à vérifier » et dis à quoi il sert (définition de mesure ou seuil). Pour
   les seize tests de sens : le sens et le statut (sourcé, sens seulement) sont-ils ceux de la
   fiche tactique ? Regarde EXE-F3 de près. Les conventions M1 à M10 sont-elles toutes présentées
   comme des choix de méthode ? Refais les deux calculs de M3. Aucun test ne mesure les buts, la
   conversion ou les arrêts.
4. Le compte (critère 3). Recompte à partir des fiches de test, pas du tableau : par classe, en
   tests et en indicateurs distincts. Compare à la phrase de tête et aux deux tableaux ; refais
   l'addition de chaque ligne de « Ce que devient le compte ». Puis deux comptes que tu établis
   toi-même, sans juger : (a) les tests que la spécification reprise ne permet pas de calculer
   (voir contrôle 5), et qui seraient pourtant comptés décidables ; (b) parmi les sept tests
   chiffrés, ceux dont la fiche dit elle-même qu'un rouge est attendu ou n'apprend rien, ou
   qu'un vert ne prouve qu'un réglage, et ce qui reste une fois ceux-là mis à part. Si un compte
   est sous cinq, la tête du fichier le dit-elle ?
5. Les trois fichiers ensemble, et le contrat (critère 6). Refais la concordance pour les 23
   tests : chaque genre d'événement et chaque champ d'une formule figure-t-il, sous le même nom,
   dans le tableau « Sortie » de la spécification reprise et dans le modèle de données ? Si la
   reprise a changé un événement, un champ ou une issue (`sans_suite` du tir, `type`, `equipe`,
   gardien et ligne défensive dans l'en-tête), les deux autres fichiers suivent-ils ? Contrat :
   les cinq champs communs sur chaque événement ; chaque événement marqué « commun » ou « agents
   seulement » ; les réglages reçus et non lus listés ; la liste des gestes confirmée. Liste les
   demandes à la Technique que le plan n'a pas encore reprises, et les tests qui en dépendent.
6. Le périmètre et « le moteur produit le résultat » (critère 4). Pour chaque section du chapitre
   7 qui relève des étapes 3 à 7 (appels, occupation, liens, circuits, rotations, règles sur
   mesure, pressing, transitions, coups de pied arrêtés, vrai gardien, propagation), cherche ses
   mots dans les règles : absent, ou présent et marqué [AV] ou [Q…] avec son point dans « À
   VALIDER PAR RAPHAËL ». Relève toute règle à la frontière sans marque. Le gardien provisoire
   est-il annoncé remplacé à l'étape 7 ? Cherche dans les règles : score, statistique, seuil,
   cible, moyenne, corrige, compense ; lis chaque résultat, et R4 et R6. Attendu : aucune règle
   ne lit un score, une mesure du match ou un seuil de test.
7. Règles fixes, et critères 1, 5, 8 par comptage. Relève dans « Les sources lues » des deux
   fiches de recherche les noms de fournisseurs, de compétitions et de clubs, et cherche-les dans
   specs/ : attendu, aucun. Rien d'affiché à Raphaël qui soit un attribut ou une note. Par
   comptage : chaque fiche de test a ses champs ; les sept questions ont proposition, autre
   option, effet sur les tests ; chaque règle a son moyen de vérification. Relève tout choix que
   le doc ne tranche pas et qui n'est pas dans « À VALIDER PAR RAPHAËL ».
8. S'il te reste de quoi : suis « Comment vérifier ce fichier » de la liste des tests et la
   section 10 du modèle de données, comme Raphaël le ferait.

CE QUE TU NE FAIS PAS
- Aucun lien ouvert, aucun curl : les sources de la Recherche ont déjà été jugées NON VÉRIFIABLES
  (qualite/rapports/2026-12-10-verification-reperes-moteur.md), et la fiche statistiques a été
  reprise depuis sans nouveau contrôle. Écris-le une fois ; ce n'est pas ce qui fait ton verdict.
- Tu ne juges ni les 179 valeurs de départ, ni si les règles font du bon football, ni les
  réponses à donner à Q1 à Q7.
- Tu ne recalcules pas les 39 situations. Tu ne contrôles pas la fidélité suivie aux chapitres 3
  et 6 : écris-le dans « ne couvre pas ».
- Tu ne lances aucune simulation et tu n'écris aucun code du jeu. Tu ne modifies rien dans
  specs/, recherche/ ni technique/.

VERDICT : un seul.
- NON VÉRIFIABLE : contrôle 0.
- À REPRENDRE dès que : un point de reprise n'est ni traité ni renvoyé ; un exemple est faux ; une
  fourchette diffère de la fiche ou vient d'une ligne « à vérifier » ; le compte de tête ne colle
  pas aux fiches, ou compte décidable sans le dire un test que la spécification ne nourrit pas ;
  une règle des étapes 3 à 7 est sans marque ; une règle lit un score, une mesure ou un seuil ;
  un vrai nom ; deux des trois fichiers se contredisent sur un événement ou un champ dont un
  test a besoin.
- ACCEPTÉ sinon, avec trois phrases obligatoires : les seuils sont des propositions ; ils
  héritent du NON VÉRIFIABLE des sources ; la reprise n'a pas été relue par design-technique.

RAPPORT
- qualite/rapports/2026-12-10-verification-tests-et-spec-etapes-1-2.md : le verdict en tête, « Ce
  que j'ai réellement fait », les constats contrôle par contrôle avec leurs tableaux, « À
  reprendre » (auteur, règle, ce qui est attendu), « À VALIDER PAR RAPHAËL » (dont les comptes du
  contrôle 4), « Besoin d'une autre équipe », « Comment vérifier ce rapport sans lire de code »,
  « Ce que ce rapport ne couvre pas ». Dis si tu as consulté la mémoire utilisateur.
- Par exception à ta fiche de poste, à la demande du CEO : recopie ton rapport final dans
  memoire/seances/2026-12-10-verification-qualite-2/qualite-verificateur-tests-et-spec-etapes-1-2.md.
  Aucun autre fichier.
```

## Hors plan, pour le CEO

(Note du CEO : la liste des fichiers que le chef a lus pour cadrer n'est pas recopiée ici. C'étaient les deux fiches de mission, le guide, les trois livrables de `specs/`, la fiche statistiques, le chapitre 07, le plan technique, les traces des deux missions et le rapport de vérification du plan technique.)

**Ce que j'ai vu en lisant, à faire confirmer par le vérificateur (ce ne sont pas des constats de la Qualité) :**
- Guide, étape 42 : « Ouvre GitHub Desktop », sans dire comment retrouver l'application, restée dans le dossier de téléchargements depuis l'étape 18.
- Guide, version 2 : elle n'a été relue par personne. Le fichier de `chef-operations` s'arrête à la relecture de la version 1.
- Guide, étape 3 : le tableau des macOS acceptés suit une page de github.com, site refusé ici. C'est le fait qui décide « j'installe ou non », et la Qualité ne pourra pas le lire.
- B : les sept fourchettes de la liste des tests sont, à ma lecture, celles du tableau de la section 5 de la fiche statistiques. Le contrôle complet reste à faire.
- B : la fiche statistiques fait aujourd'hui 429 lignes ; la Qualité l'avait contrôlée à 366. Sa reprise n'a jamais été revérifiée.

**À porter à Raphaël, quel que soit le verdict de B :** quelle lecture du compte vaut pour le garde-fou « moins de cinq tests : retour au board ». La liste donne, en repères chiffrés établis hors fragiles, 5 tests sur 4 indicateurs si Q1 et Q6 sont validées, 4 sur 3 sans les fautes, 2 sans durée de jeu effectif fixe. Au board, ma propre formule était « tests chiffrés décidables » (`memoire/decisions/2026-12-10-que-construire-en-premier.md`, ligne 348) ; la synthèse dit « tests » tout court (ligne 592). Je ne tranche pas.

**Mémoire utilisateur :** non consultée. Aucun fait de ce plan n'en vient. Rien à y inscrire, sauf, si tu le juges utile : une reprise faite après la relecture d'un chef n'est relue par personne tant qu'on ne le demande pas (vu sur le guide, et à venir sur B).
