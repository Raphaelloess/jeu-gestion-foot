# Équipe Qualité

Dirigée par `chef-bon-sens`. Tout ce que ses agents ont dit, mot pour mot, séance après séance. Ce fichier est fabriqué à partir de `memoire/seances/` : on ne le modifie pas à la main.

## 2026-12-10 : que construire en premier

### Le Head of Common Sense (`chef-bon-sens`)

### Tour 1 : position, sans voir les autres

POSITION : B réduit : prototype du moteur d'abord (étapes 1 et 2), avec afficheur à pastilles et banc de mesure. Boucle de saison ensuite.

POURQUOI :
1. C'est la seule inconnue qui peut faire tomber le projet. Ce prototype teste les deux hypothèses non vérifiées. A n'en teste qu'une.
2. A construit sur du provisoire : selon le chapitre 7, le calcul rapide vient d'une table calibrée sur le moteur complet. Sans moteur, c'est une formule inventée, à refaire.
3. C divise l'attention du seul vérificateur. Le goulot est Raphaël, pas le code.

RISQUE PRINCIPAL : le premier piège du doc. On s'enlise, rien de jouable, et « crédible » reste une impression.

CONDITIONS :
- Raphaël lance deux commandes : un match rejoué en pastilles ; 1 000 matchs avec un tableau vert ou rouge.
- Mesures limitées à ce que les étapes 1 et 2 produisent : réussite des passes, tirs, possession, duels. Pas les buts : le gardien n'arrive qu'à l'étape 7.
- Fourchettes fixées par la Recherche football avant le premier code.
- Critère d'arrêt : la convergence, par cycles « Raphaël constate, Claude corrige ». Deux cycles de suite sans test vert supplémentaire, ou des corrections qui cassent autant qu'elles réparent : plan de repli. Plafond : huit cycles (hypothèse à valider).

CE QUI ME FERAIT CHANGER D'AVIS : Raphaël, avec une fiche de dix points, n'arrive pas à juger dix matchs en pastilles en une séance. Alors le moteur à agents n'est pas vérifiable par lui : A, avec le plan de repli.

CONFIANCE : moyenne

### Tour 2 : le débat, après lecture des autres

DÉSACCORDS :
- CTO, Production, Moneymaker, Vision, Game Director, Supporter : vous mesurez buts ou scores. Le gardien arrive à l'étape 7. Faux d'avance.
- Game Director, Vision, Avocat du diable : « vérités applicables », « une au plus », « huit sur trente ». La liste des trente n'existe pas ; le doc en cite trois.
- Moneymaker, CMO : 25 €, 200 ventes, match montrable. Inventé. Deux étapes sur sept ne se montrent pas.
- Production : trois tours au total, sans base.

CE QUE JE CONCÈDE :
- Avocat du diable : B mêle deux hypothèses, et réussir les étapes 1 et 2 ne garantit pas le pressing.
- CMO : son test par paires, le seul test à l'œil décidable.
- Recherche : sous cinq indicateurs mesurables, le prototype est injugeable.
- Mon plafond de huit cycles : sans base.

POSITION FINALE : B maintenu, modifié par l'Avocat du diable : le socle se valide seul d'abord, ce qui isole la méthode ; le critère d'arrêt reste armé à chaque étape, jusqu'à la septième.

VOTE : B.
- Avant tout code : fiche de tests chiffrés décidables aux étapes 1 et 2, sans buts. Moins de cinq tests : A.
- Raphaël lance : le socle seul ; un match en pastilles ; 1 000 matchs, tableau vert ou rouge ; dix paires à l'aveugle, réglage nommé 8 fois.
- Arrêt : trois cycles consécutifs sans battre le record de tests verts, repli. Trois et non deux : le repli est quasi irréversible.

Hors format : vérifié dans le chapitre 7 : le gardien est à l'étape 7 de l'ordre de construction ; la section Validation annonce « une trentaine » de vérités tactiques mais n'en écrit que trois. Aucun autre chapitre du doc ne les liste. Tous les seuils de mon vote (cinq tests, 8 paires sur 10, trois cycles) sont des propositions, pas des faits du doc : à valider par Raphaël.

## 2026-12-10 : verification qualite 2

### Le Head of Common Sense (`chef-bon-sens`)

### PLAN DE VÉRIFICATION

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

### CONSIGNE A, mot pour mot, pour `qualite-verificateur` (à lancer maintenant)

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

### CONSIGNE B, mot pour mot, pour `qualite-verificateur` (à lancer après la reprise par l'auteur)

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

### Hors plan, pour le CEO

(Note du CEO : la liste des fichiers que le chef a lus pour cadrer n'est pas recopiée ici. C'étaient les deux fiches de mission, le guide, les trois livrables de `specs/`, la fiche statistiques, le chapitre 07, le plan technique, les traces des deux missions et le rapport de vérification du plan technique.)

**Ce que j'ai vu en lisant, à faire confirmer par le vérificateur (ce ne sont pas des constats de la Qualité) :**
- Guide, étape 42 : « Ouvre GitHub Desktop », sans dire comment retrouver l'application, restée dans le dossier de téléchargements depuis l'étape 18.
- Guide, version 2 : elle n'a été relue par personne. Le fichier de `chef-operations` s'arrête à la relecture de la version 1.
- Guide, étape 3 : le tableau des macOS acceptés suit une page de github.com, site refusé ici. C'est le fait qui décide « j'installe ou non », et la Qualité ne pourra pas le lire.
- B : les sept fourchettes de la liste des tests sont, à ma lecture, celles du tableau de la section 5 de la fiche statistiques. Le contrôle complet reste à faire.
- B : la fiche statistiques fait aujourd'hui 429 lignes ; la Qualité l'avait contrôlée à 366. Sa reprise n'a jamais été revérifiée.

**À porter à Raphaël, quel que soit le verdict de B :** quelle lecture du compte vaut pour le garde-fou « moins de cinq tests : retour au board ». La liste donne, en repères chiffrés établis hors fragiles, 5 tests sur 4 indicateurs si Q1 et Q6 sont validées, 4 sur 3 sans les fautes, 2 sans durée de jeu effectif fixe. Au board, ma propre formule était « tests chiffrés décidables » (`memoire/decisions/2026-12-10-que-construire-en-premier.md`, ligne 348) ; la synthèse dit « tests » tout court (ligne 592). Je ne tranche pas.

**Mémoire utilisateur :** non consultée. Aucun fait de ce plan n'en vient. Rien à y inscrire, sauf, si tu le juges utile : une reprise faite après la relecture d'un chef n'est relue par personne tant qu'on ne le demande pas (vu sur le guide, et à venir sur B).

### qualite-verificateur-guide-installation

VERDICTS : CONTENU : À REPRENDRE (passe courte). SOURCES : NON VÉRIFIABLE. ENSEMBLE : À REPRENDRE.

FAIT : guide version 2 contrôlé en entier sur les dix contrôles de la consigne A. Rien corrigé, rien installé, rien confirmé de mémoire ; mémoire utilisateur non consultée.
- Conforme : format, rubriques, 47 étapes ; les 47 renvois « étape N » sont justes, les comptes aussi (cinq commandes, 31 pages, 17 points) ; sept cadres gris annoncés, aucun ne supprime ; aucun sudo, rm, curl, brew, script.
- Critères : 1, 3, 6 remplis ; 2, 4, 5, 7 en partie.
- Écarts : étape 42 (« Ouvre GitHub Desktop » : l'application n'a jamais été rangée, rien ne dit où la retrouver) ; étapes 8, 9, 10, 17 (Raphaël doit deviner) ; étapes 3 et 47 sans « Tu dois voir » ; titre « CE QUE ÇA COÛTE : rien » sur une ligne « non vérifié ». Onze points dans « À reprendre ».
- Essai réel (Linux) : `dotnet --version` affiche `10.0.115`, seul, même au premier lancement imité ; les deux listes ont la forme annoncée. `CLAUDE.md` et `memoire` existent. Numéro et dossiers d'un Mac : non contrôlables ici.
- Sources : 3 pages sur 31 ouvertes ([4], [5], [11]), toutes CONFIRMÉES (10.0.405 toujours premier bloc). 28 INACCESSIBLES : cinq sites refusés (403). Aucun CONTREDIT. **Le tableau de l'étape 3 (quel macOS peut installer) repose sur une page que la Qualité n'a pas lue.**
- Constat : seule la partie 1 (étapes 1 à 4) se suit aujourd'hui sans risque : rien à installer, rien à taper.

FICHIERS :
- /home/user/jeu-gestion-foot/qualite/rapports/2026-12-10-verification-guide-installation.md
- /home/user/jeu-gestion-foot/memoire/seances/2026-12-10-verification-qualite-2/qualite-verificateur-guide-installation.md

COMMENT VÉRIFIER : ouvrir le guide. Étapes 3 et 47 : pas de « Tu dois voir ». Étape 18 (« Ne déplace rien pour l'instant ») puis étape 42 : rien pour retrouver l'application. Coûts : titre « rien », dernière ligne « non vérifié ». Dans un navigateur, l'adresse de l'étape 5 montre « Download .NET 10.0 » et un premier bloc « SDK 10.0.405 ».

À VALIDER PAR RAPHAËL :
- GitHub Desktop (déjà étiqueté dans le guide).
- « Désinstaller .NET : jamais seul » : imposé par le guide, sans étiquette.
- macOS 27 accepté : le guide cite une « décision du CEO » et une « réponse de la Technique » écrites dans aucun fichier de la mémoire.

CE QUI RESTE :
- Reprise par `ops-poste`, puis relecture.
- 28 pages non lues : autoriser les cinq sites pour une session Qualité, ou les faire ouvrir par Raphaël (passages attendus dans le rapport).
- Technique : cinq phrases du plan et de la note périmées par le guide (détail au contrôle 8).
- Aucun essai sur Mac.

### qualite-verificateur-tests-et-spec-etapes-1-2

VERDICT : À REPRENDRE, de peu. Deux écarts déclenchent la règle de la consigne ; chacun se règle par une phrase.

FAIT : les trois livrables contrôlés dans leur état repris, contrôles 0 à 8 de la consigne B. Rien corrigé, aucun lien ouvert ; mémoire utilisateur non consultée.
- Reprise faite sur les trois fichiers, contrôlée dans l'historique du dépôt : aucune valeur de départ changée (179 vers 183), note non touchée par l'auteur, corps non touché par `design-technique`, qui a relu en partie (13 situations sur 42, liste des tests non relue).
- Justes, refaits à la machine : les trois exemples étape par étape, S02 (48 m), S13, S18, S19, les deux calculs de M3.
- Sept fourchettes identiques à la fiche statistiques, toutes « Établi ». Compte conforme : 23 fiches, 17 indicateurs. Concordance : 23 « oui » entre les trois fichiers. Aucun vrai nom. Aucune règle ne lit un score ni un seuil.
- Déclencheur 1 : le moyen de vérification de R6 (notes cachées, relecture du code), classé faible par la relecture technique, n'est ni traité ni renvoyé.
- Déclencheur 2 : R74 met « hors des tests » tout ce qui dépend du gardien provisoire ; six tests comptent ses passes, et le point 22 s'appuie dessus. `gardien`, deux formes : confirmé, sans contradiction entre fichiers.
- Mineurs : R71 et R73 sans `[AV]` pour le point 22 ; quatre restes nommés par `design-technique` (P2, P10, P13 f, P15) ; fin d'une situation non dite ; `EXE-F3` dit « sens sourcé » pour la moitié de F3 qu'il ne mesure pas.
- Freinage de R8 : règle nouvelle, déclarée, non jugée. En dépendent S01, S10, S32, le critère 7, les quatre `EXE`, `SOU-C4a`.

FICHIERS :
- /home/user/jeu-gestion-foot/qualite/rapports/2026-12-10-verification-tests-et-spec-etapes-1-2.md
- /home/user/jeu-gestion-foot/memoire/seances/2026-12-10-verification-qualite-2/qualite-verificateur-tests-et-spec-etapes-1-2.md

COMMENT VÉRIFIER : dans la spécification, chercher « R6. » puis « Caché, toujours » ; « R74. », puis dans la liste des tests « Les relances du gardien provisoire comptent ». Comparer le tableau récapitulatif à la section 5 de la fiche statistiques. Scripts de calcul en annexe du rapport.

À VALIDER PAR RAPHAËL :
- Le garde-fou « moins de cinq tests ». 23 écrits ; 18 tant que la Technique n'a pas repris les demandes 12 et 13 ; en repères chiffrés, sept, dont trois que leur fiche dit peu parlants (`ETA5`, `FRA1`, `FRA2`) : reste quatre tests sur trois indicateurs, deux sans Q6. La tête de la liste le dit.
- Le freinage (point 21) ; les points 20, 22, 23.
- Proposition : lui porter deux choix absents des listes « à valider » (conduite, centre, dégagement dès l'étape 1 ; définition de « passe réussie »).

CE QUI RESTE :
- Sept phrases : six pour `design-tactique`, une pour `design-equilibrage`. La reprise était annoncée unique.
- Technique : le plan 0.3 ne porte aucune des demandes 1 à 17, ni le lot à deux scénarios (seize tests).
- Sources toujours NON VÉRIFIABLES : les seuils restent des propositions.
- Non couvert : 36 situations non recalculées, chapitres 3 et 6, les 183 valeurs.

## 2026-12-10 : verification qualite

### Le Head of Common Sense (`chef-bon-sens`)

### 1. Le plan de vérification

Pas d'outil Agent : je rends le plan. Je n'ai fait aucun contrôle moi-même.

#### Plan

```
TÂCHE 1 : vérifier la mission A
  POUR : qualite-verificateur
  LIVRABLE : qualite/rapports/2026-12-10-verification-plan-technique.md
  CRITÈRE : les 7 critères jugés un par un, 8 liens contrôlés, un verdict
  DÉPEND DE : rien
TÂCHE 2 : vérifier la mission B
  POUR : qualite-verificateur, seconde instance
  LIVRABLE : qualite/rapports/2026-12-10-verification-reperes-moteur.md
  CRITÈRE : les 6 critères jugés un par un, 8 liens contrôlés, un verdict
  DÉPEND DE : la fiche statistiques terminée
```

#### Consignes (chacune suivie du bloc commun)

**Tâche 1**

« Fiche : memoire/missions/2026-12-10-plan-technique.md. Livrables : technique/plan-technique.md, technique/decisions/2026-12-10-choix-des-technologies.md. Lis le skill plan-technique, les chapitres 07 et 28 du doc, la synthèse de memoire/decisions/2026-12-10-que-construire-en-premier.md. Aucun code n'existe : les commandes se jugent écrites, pas lancées. Contrôle les citations du doc. Relève toute règle du moteur ou seuil fixé. Liens : 8 de la section 4 de la note ; priorité licence, droit de vendre, version, installation Mac. Rapport : qualite/rapports/2026-12-10-verification-plan-technique.md. Une autre instance vérifie recherche/ : n'y touche pas. »

**Tâche 2**

« Fiche : memoire/missions/2026-12-10-reperes-moteur-etapes-1-2.md. Livrables : recherche/statistiques/01-reperes-moteur-etapes-1-2.md, recherche/tactique/01-effets-tactiques-etapes-1-2.md. Si le premier est absent ou inachevé, arrête-toi : NON VÉRIFIABLE. Lis le skill fiche-de-recherche et le chapitre 07 du doc. Compte les indicateurs mesurables sans buts, gardien ni coups de pied arrêtés. Pour chaque repère : fourchette, cadre, lien, date, deux sources indépendantes, ou « à vérifier ». Relève toute contradiction entre les deux fichiers et tout seuil de jeu fixé. Liens : 5 de la fiche statistiques, 3 de la fiche tactique ; priorité aux chiffres candidats à seuil. Rapport : qualite/rapports/2026-12-10-verification-reperes-moteur.md. Une autre instance vérifie technique/ : n'y touche pas. »

**Bloc commun**

« Applique revue-de-livrable. Juge chaque critère de la fiche : rempli, non rempli ou non vérifiable, avec la ligne. Ouvre chaque lien avec curl, adresse seule, sans nom du projet ni de personne. Note le code de réponse, puis cherche dans la page la citation ou le chiffre. Classe : CONFIRMÉ, CONTREDIT, PASSAGE INTROUVABLE, INACCESSIBLE. Web bloqué : ne contourne rien, ne confirme rien de mémoire, recopie la commande et l'erreur ; le critère des sources devient NON VÉRIFIABLE et le verdict ne peut pas être ACCEPTÉ. Un seul CONTREDIT : À REPRENDRE. »

#### Mal cadré

- Mon équipe n'a aucun outil web, seulement curl par Bash ; `qualite-coherence-doc` n'a pas Bash. D'où le vérificateur seul.
- La fiche B nomme un livrable ; deux fichiers sont rendus, et le critère 4 vit dans le second.
- A, critère 4 : le plan répond « oui pour la porte, non pour les positions ». Condition de retour du board : à remonter à Raphaël.
- Huit liens ne prouvent pas les autres.

### qualite-verificateur-plan-technique

FAIT : le plan technique (version 0.2) et la note de choix des technologies sont contrôlés contre la fiche, le doc et la décision du board. Deux verdicts. Contenu : À REPRENDRE, en une passe courte. Sources : NON VÉRIFIABLE. Ensemble : pas ACCEPTÉ.

Constats principaux :
- Critères 2 à 7 : remplis. Critère 1 : forme remplie, exactitude non vérifiable.
- Écart principal : le plan (lignes 642 et 646) laisse coder le socle avant les repères et la liste des tests. La décision enregistrée dit « préalables (plan technique, repères, liste des tests, guide), socle ». Ce point n'est pas soumis à Raphaël.
- Huit écarts mineurs : deux gestes sur onze attribués à tort au doc (lignes 136, 163) ; « anomalies à zéro » contre « aucune ligne fixée » (160, 424) ; graines du lot (379, 597) ; `rejouer` sans journal enregistré ; trois manques dans la note ; deux citations approximatives.
- Sources : huit liens essayés une fois. Deux CONFIRMÉ (.NET gratuit, usage commercial compris ; version 10.0.16). Six INACCESSIBLE : refus 403 du réseau pour github.com, learn.microsoft.com, godotengine.org, rust-lang.org. Deux liens en plus sur le site accessible : CONFIRMÉ (support long, fin le 14 novembre 2028). Aucun CONTREDIT. Rien n'est confirmé sur Godot ni sur Rust.
- Règles fixes : conformes. Aucun seuil de football fixé. Sept choix proches de règles du moteur, à placer sous « à confirmer par la spécification ».

FICHIERS :
- /home/user/jeu-gestion-foot/qualite/rapports/2026-12-10-verification-plan-technique.md (créé)
- /home/user/jeu-gestion-foot/memoire/seances/2026-12-10-verification-qualite/qualite-verificateur-plan-technique.md (créé : ce rapport)

COMMENT VÉRIFIER : lire la deuxième ligne de /home/user/jeu-gestion-foot/memoire/questions-tranchees.md, puis la ligne 646 de /home/user/jeu-gestion-foot/technique/plan-technique.md : elles se contredisent. Les six liens à ouvrir dans un navigateur, et le passage à y trouver, sont à la fin du rapport.

À VALIDER PAR RAPHAËL :
1. Le socle peut-il se coder avant les repères et la liste des tests ? Option : garder l'ordre décidé.
2. Critère 4 : agents et repli ont la même entrée et les mêmes événements, pas les mêmes positions. En cas de repli, visionneuse réécrite et mesures de positions perdues : le garde-fou du board (ligne 593) n'est tenu qu'en partie.
3. Autoriser les quatre sites pour une session Qualité, ou ouvrir lui-même les six liens.

CE QUI RESTE : six liens non lus ; vingt et une autres adresses non essayées. Rien corrigé. Hors spécialité : « seul le moteur à réécrire » si l'on passe à Rust (note, ligne 159) ; la spécification placée après le socle dans priorites.md, contre le garde-fou ligne 591 ; fin de support de .NET 10 dans moins de deux ans. Mémoire utilisateur : non consultée.

### qualite-verificateur-reperes

FAIT : les deux fiches de repères sont contrôlées contre la fiche de mission. VERDICT : NON VÉRIFIABLE. Les huit liens retenus sont INACCESSIBLES : le réseau de la session refuse les six sites (erreur 403 du proxy). Rien contourné, rien confirmé de mémoire. Sans le web, dix points sont déjà à reprendre par les auteurs.

Constats principaux :
- Existence, format : conformes (366 et 225 lignes, achevées).
- Critère 1 : cinq indicateurs comptés, sans marge. Quatre sans réserve ; la part de tirs cadrés « dépend du gardien provisoire » selon la fiche elle-même (ligne 329). Si elle ne compte pas : quatre, donc retour au board.
- Critère 2 : sources NON VÉRIFIABLES. Non rempli sur le papier : R21 sans titre ni date (ligne 46) ; « 15,5 à 18 passes par minute » et « 74 à 90 % » sans deux sources indépendantes, non marqués « à vérifier ».
- Critères 3 à 6 : remplis.
- Seuils : aucun fixé formellement ; trois formulations en tiennent lieu (lignes 291, 325, 331), dont un « 65 % » sans source. Deux repères sont des points, pas des fourchettes (lignes 328, 330).
- Calculs : seize justes, trois chiffres incohérents (lignes 69, 154, 203).
- Contradictions entre fiches : cinq, dont le tableau FBref « lu sur une adresse miroir » (tactique) contre « lu nulle part » (statistiques).
- Aucun vrai nom dans les sections destinées au jeu.

FICHIERS :
- /home/user/jeu-gestion-foot/qualite/rapports/2026-12-10-verification-reperes-moteur.md (créé)
- /home/user/jeu-gestion-foot/memoire/seances/2026-12-10-verification-qualite/qualite-verificateur-reperes.md (créé : ce rapport, sur consigne du CEO)

COMMENT VÉRIFIER : ouvrir le rapport, section « Comment vérifier ce rapport ». Sans code : lire les lignes 46, 329 et 331 de la fiche statistiques, la ligne 222 de la fiche tactique ; refaire deux calculs ; cliquer R2, R19 et R20 et y chercher 881,7, « 915 », « 85.2 », 59 % et 43 %.

À VALIDER PAR RAPHAËL :
1. Les tirs cadrés comptent-ils sans gardien ? Sinon quatre indicateurs, retour au board. Option : les garder si la fiche dit qu'ils se mesurent par la seule géométrie du tir.
2. Un indicateur « à vérifier » ne compte pas (hypothèse de chef-recherche).
3. Cinq indicateurs, aucun propre à l'étape 2 : suffisant ?
4. Autoriser les sites des sources pour une session Qualité, ou cliquer lui-même.

CE QUI RESTE : le contrôle des huit liens (réseau refusé) : aucun chiffre des fiches n'est confirmé. technique/ non touché. Signalé hors spécialité : la lecture par adresse miroir ; une page écartée par l'auteur pour consignes parasites (PMC10901331, non vérifié). Mémoire utilisateur : non consultée.
