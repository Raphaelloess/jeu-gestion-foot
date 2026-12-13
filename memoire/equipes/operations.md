# Équipe Opérations

Dirigée par `chef-operations`. Tout ce que ses agents ont dit, mot pour mot, séance après séance. Ce fichier est fabriqué à partir de `memoire/seances/` : on ne le modifie pas à la main.

## 2026-12-10 : guide installation

### Le Directeur des opérations (`chef-operations`)

### 1. Le plan de mission

PLAN DE MISSION : guide d'installation

Je ne peux pas lancer d'agents dans cette session : je rends le plan seul.

```
TÂCHE 1 : écrire le guide complet (vérifier le Mac, installer le kit .NET 10, contrôler,
          récupérer et mettre à jour le dépôt, ce qui n'est pas encore couvert)
  POUR : ops-poste
  LIVRABLE : operations/guides/01-installer-le-necessaire.md
  CRITÈRE : les sept critères de la fiche ; format du skill, désinstallation comprise ;
            chaque fait avec lien officiel et date, sinon « non vérifié » ; aucun écran ni
            numéro inventé ; une seule méthode retenue pour le dépôt, marquée « À VALIDER
            PAR RAPHAËL » ; aucune étape qui suppose jeu/ ou simu
  DÉPEND DE : rien
```

Une tâche suffit : un seul fichier, une seule spécialité.

À savoir avant de lancer :

1. **Le critère 2 ne sera rempli qu'en partie.** Personne ne peut voir les écrans de l'installateur. Ceux que Microsoft ne décrit pas seront écrits « non vérifié », comme la fiche le prévoit.
2. **Critère 4 : la fiche ne nomme ni l'hébergeur ni la branche.** J'ai lu dans `/home/user/jeu-gestion-foot/.git/config` : GitHub, branche `main`. Je suppose que tu pousses sur `main`. Sinon, corrige la consigne, ou « mettre à jour » ne montrera rien à Raphaël.
3. **Besoin de la Technique, sans bloquer.** Le kit du cloud est le 10.0.115 (journal) ; la note a lu 10.0.405 chez Microsoft. La « version figée » du plan doit dire laquelle avant que Raphaël installe, sinon il risque d'installer deux fois.
4. **Contrôle Qualité léger.** Dans le cloud, elle n'ouvre ni learn.microsoft.com ni github.com (journal). Un seul contrôleur, sur le contenu ; les liens, c'est Raphaël qui les éprouve en suivant le guide.

À la relecture, j'ouvrirai le fichier et repasserai les sept critères un par un.

### Consigne pour `ops-poste` (à transmettre mot pour mot)

```
Tu es lancé par le CEO pour le compte de chef-operations (mission « guide d'installation »,
2026-12-10). Tu es le seul sous-agent de cette mission.

TÂCHE : écrire le guide qui permet à Raphaël d'installer sur son Mac ce qu'il faut pour lancer
le socle du prototype, sans savoir coder.

LIVRABLE : operations/guides/01-installer-le-necessaire.md (le dossier n'existe pas, crée-le).
Un seul fichier. Format du skill guide-d-installation, rubriques SI ÇA COINCE, POUR DÉSINSTALLER
et VÉRIFIÉ LE comprises.

LIS D'ABORD, dans cet ordre :
1. memoire/missions/2026-12-10-guide-installation.md : la fiche. Ses sept critères, ses
   contraintes et son « hors mission » font foi mot pour mot. Ce qui suit les précise, sans les
   remplacer.
2. memoire/contexte-jeu.md.
3. technique/plan-technique.md : seulement les sections « Technologies retenues » et « Lancer et
   tester ».
4. technique/decisions/2026-12-10-choix-des-technologies.md : seulement la section 4 (partie
   « .NET et C# ») et la section 13.
Ne lis pas le doc de conception : rien n'y est nécessaire pour ce guide.

FAITS À CONNAÎTRE
- Raphaël a validé l'option A le 2026-12-10 : C# sur .NET 10, visionneuse en page HTML
  (memoire/questions-tranchees.md). Le plan technique dit encore « aucune n'est arrêtée » : il
  est en cours de reprise, c'est le registre qui fait foi.
- Raphaël n'a donné ni sa version de macOS ni sa puce. Le guide traite les deux puces (Apple :
  Arm64 ; Intel : x64) à chaque endroit où le geste ou le fichier diffère.
- Aucun code n'existe. Le dossier jeu/, le fichier simu et LISEZMOI.md n'existent pas : n'écris
  aucune étape à suivre qui suppose qu'ils sont là.
- Le dépôt privé est hébergé sur GitHub, à l'adresse
  https://github.com/Raphaelloess/jeu-gestion-foot, branche main (lu dans .git/config). Cette
  adresse va dans le guide. Elle ne va dans aucune recherche web et tu ne l'ouvres pas.
- La note de décision donne deux listes différentes de macOS pris en charge par .NET 10 (27, 26
  et 15 sur une page ; 26, 15 et 14 sur une autre, copie plus ancienne). Relis les deux pages
  aujourd'hui. Si elles se contredisent encore, écris les deux avec leurs dates, et retiens la
  plus stricte pour ce que tu demandes à Raphaël.
- Dans la session du cloud, le kit installé par Claude est le 10.0.115 ; la note a lu 10.0.405
  sur le site de Microsoft. Ne tranche pas : fais prendre à Raphaël le kit 10.0 que la page
  officielle propose, donne le numéro que tu as lu aujourd'hui, et signale l'écart dans ton
  rapport.

CE QUE LE CHEF EXIGE, EN PLUS DES SEPT CRITÈRES
a. En tête du guide, avant toute étape : « Ce guide n'a été essayé sur aucun Mac. Raphaël est le
   premier à le suivre. » Puis la marche à suivre si un écran diffère de ce qui est écrit :
   s'arrêter, copier le message ou faire une capture d'écran, le donner au CEO.
b. Chaque fait (adresse, nom exact du fichier, version, systèmes pris en charge, texte d'un
   bouton, intitulé d'un menu) porte son lien officiel et la date de lecture ; si l'outil t'a
   servi une copie de la page, la date de la copie. Sites admis : dotnet.microsoft.com,
   learn.microsoft.com, le dépôt officiel de .NET sur GitHub, support.apple.com, et la
   documentation officielle de l'outil retenu pour récupérer le dépôt.
c. Tu ne peux voir ni les écrans de l'installateur ni ceux de macOS. Décris ceux qu'une page
   officielle décrit. Les autres sont écrits « non vérifié » en toutes lettres, à l'endroit de
   l'étape. N'invente ni intitulé de bouton, ni nombre d'écrans. Même règle pour ce qu'affiche
   `dotnet --version` : donne la forme attendue (un numéro qui commence par 10.0.), pas un numéro
   exact que tu n'as pas lu ; et le remède si le Terminal répond que la commande est introuvable.
d. Critère 1 : le chemin par le menu Pomme, lu sur le site d'Apple ; comment reconnaître une puce
   Apple d'une puce Intel dans la fenêtre ; et, si macOS est trop ancien, ce que fait Raphaël :
   il n'installe rien et le dit au CEO. Mettre à jour macOS est sa décision, pas une étape du
   guide ; tu peux donner le lien de la page d'Apple qui l'explique.
e. Critère 4 : compare au plus trois méthodes dans un petit tableau en fin de guide (par exemple
   l'application de bureau officielle de GitHub ; git dans le Terminal ; le téléchargement du
   dépôt en fichier compressé depuis le site), sur quatre points : ce qu'il faut installer,
   comment on s'identifie pour un dépôt privé, le nombre de gestes pour mettre à jour, le coût.
   Retiens-en UNE, écris-la en entier dans le corps du guide, et marque ce choix « À VALIDER PAR
   RAPHAËL ». Contraintes de la fiche : installateur officiel seulement, aucun gestionnaire de
   paquets, aucun script. Si la méthode retenue fait apparaître une demande d'installation
   d'outils d'Apple, une demande d'identifiants ou le mot de passe du Mac, annonce-le en clair
   avant l'étape.
f. Le guide fixe où ranger le dépôt sur le Mac, pour que la commande prévue par le plan technique
   (`cd ~/jeu-gestion-foot/jeu`) reste vraie plus tard. Si la méthode retenue range le dépôt
   ailleurs par défaut, dis comment choisir l'emplacement ; si ce n'est pas possible, signale
   dans ton rapport que le plan technique est à corriger. Pour « ouvrir le Terminal dans ce
   dossier » : une seule méthode, vérifiée sur le site d'Apple ou reprise du plan technique
   (glisser le dossier dans la fenêtre), puis le contrôle : la commande `ls` doit montrer, entre
   autres, CLAUDE.md et memoire.
g. Mettre à jour : les gestes exacts, ce qu'on voit quand il y a du nouveau et ce qu'on voit
   quand il n'y en a pas, et quoi faire si l'outil refuse la mise à jour.
h. Critère 6 : la section « Ce que ce guide ne couvre pas encore » rappelle les commandes du plan
   technique (`./simu match --graine 42`, `./simu rejouer --graine 42`, `./simu lot --matchs
   1000`) sous l'étiquette « à venir, non testées », sans en faire des étapes à suivre.
i. POUR DÉSINSTALLER : la procédure officielle de Microsoft pour retirer le kit, lue aujourd'hui.
   Toute commande qui supprime ou qui demande le mot de passe du Mac est annoncée en clair avant.
   Si tu n'as pas pu la lire : « non vérifié », et aucune commande.
j. Critère 7 : pour chaque outil, la phrase officielle qui dit qu'il est gratuit, avec le lien ;
   sinon le prix.
k. Chaque mot nouveau (Terminal, commande, dépôt, kit de développement, Arm64, x64...) est
   expliqué en une phrase à sa première apparition. Une action par étape. Aucune commande sans
   une phrase qui dit ce qu'elle fait. Tutoiement, en français.

INTERDITS
- Aucun nom, aucune adresse de dépôt, aucun détail sur Raphaël ou le projet dans une recherche
  web ou dans une adresse que tu ouvres.
- Aucun script venu d'un site tiers, aucun gestionnaire de paquets, aucun outil au-delà du strict
  nécessaire.
- Hors mission : installer Godot, écrire le socle, choisir un éditeur de code.
- Tu n'écris que dans operations/guides/. Tu ne touches ni à technique/ (l'équipe Technique
  reprend le plan technique en parallèle), ni à memoire/, ni à .claude/.

BUDGET : compté. Va droit aux pages officielles déjà citées dans la section 4 de la note de
décision ; ne refais pas la comparaison des technologies.

RAPPORT : ton format habituel, avec deux lignes en plus :
NON VÉRIFIÉ : chaque fait du guide que tu n'as pas pu lire sur une page officielle
ÉCARTS AVEC LE PLAN TECHNIQUE : ce que ton guide contredit ou rend faux dans le plan, s'il y en a
```

### 2. La relecture du livrable

RAPPORT DE MISSION : guide d'installation (relecture)

Fichier relu ligne à ligne : /home/user/jeu-gestion-foot/operations/guides/01-installer-le-necessaire.md. Aucun des 28 liens rouvert : pas d'accès web.

CRITÈRES
1. Rempli (l. 35-74).
2. En partie (l. 82-129) : écrans de l'installateur non vérifiés (l. 123), prévu.
3. Rempli (l. 137-161).
4. En partie (l. 165-358) : premier écran de GitHub Desktop (l. 206) et « Local Path » (l. 261) non vérifiés.
5. En partie : « Tu dois voir » absent aux étapes 24 (l. 249) et 34 (l. 335).
6. Rempli (l. 362-374).
7. Rempli (l. 469-476).

EXIGENCES
Remplies : a, b, c, d, e, h, j.
En partie : f (l. 261) ; g (« rien de nouveau », l. 346 ; `main` confirmé, l. 329 juste) ; i (point 1) ; k (étapes 10, 17, 23, 24, 29 à plusieurs gestes ; « dépôt » employé l. 12, expliqué l. 167).

VERDICT : à reprendre une fois, après la réponse de la Technique.
1. L. 27 : « copie-la telle quelle, puis Entrée ». L. 286 et 452 (`sudo rm -rf`) disent l'inverse. Retirer le cadre l. 451-453, corriger l. 27.
2. L. 96 : le plan 0.3 ne fige pas 10.0.405. Y écrire la réponse de la Technique. L. 59 et 96 : étiquette « À VALIDER PAR RAPHAËL » sur ce qu'il ne peut pas juger.
3. L. 261 et 295 : afficher le dossier personnel, demandé deux fois, jamais décrit. Chercher la page d'Apple.
4. Ajouter « Tu dois voir » l. 249 et 335.
5. L. 350 engage le CEO à nommer un fichier à chaque envoi : à tenir, ou à retirer.

BESOIN D'UNE AUTRE ÉQUIPE : Technique, deux réponses : kit 10.0.405 ou 10.0.116 ? macOS 27 accepté ?

NON VÉRIFIÉ : les quinze points l. 531-545 ; les 28 liens ; des copies vieilles de trois mois (l. 520) ; aucun essai sur un Mac.

À VALIDER PAR RAPHAËL
- Récupérer le projet avec GitHub Desktop, une application gratuite, en anglais.
- Faire dès maintenant les étapes 1 à 4 (rien à installer) et donner sa version de macOS et sa puce.
- Désinstaller .NET : jamais seul, toujours avec le CEO.

MON AVIS DE CHEF : pas tel quel : l'étape 6 lui dit elle-même d'attendre. Après reprise, les parties 1 à 3 sont suivables. La partie 4 l'arrêtera sans doute une fois (étapes 16 ou 25) ; le guide dit quoi faire.

### ops-poste

### Reprise après relecture

FAIT : guide repris une fois (version 2, 47 étapes au lieu de 37). Les cinq points, f, g, i, k et le critère 5 sont traités. Essayé sur aucun Mac.

FICHIERS : /home/user/jeu-gestion-foot/operations/guides/01-installer-le-necessaire.md ; /home/user/jeu-gestion-foot/memoire/seances/2026-12-10-guide-installation/ops-poste.md

POINTS :
1 et i. Corrigé : l. 27 réécrite ; cadre qui supprime retiré ; désinstallation toujours avec le CEO, décrite sans commande (l. 491-493).
2. Corrigé : kit, l. 91-93 (plan 0.3) ; macOS, l. 47-56 (décision du CEO) ; étiquettes retirées. La page liste plus de deux kits : phrase rectifiée.
3. En partie : page d'Apple trouvée, Maj + Commande + H (l. 284, 338). Dans la fenêtre « Choose... » : non vérifié.
4 et critère 5. Corrigé : « Tu dois voir » aux étapes 29 (l. 274) et 44 (l. 400) ; aussi 14, 43, 45, 46.
5. Corrigé : l. 415.
f. En partie : étapes 30 à 32 ; emplacement par défaut et ajout du nom au chemin non vérifiés.
g. En partie : « rien de nouveau » non vérifié (page relue, muette) ; conduite à tenir écrite, l. 405.
k. Corrigé : anciennes étapes 10, 17, 23, 24, 25, 29 découpées ; « dépôt » expliqué l. 12. Ajout : étape 39, cliquer dans le Terminal avant Entrée (non vérifié).

COMMENT VÉRIFIER : ouvrir le guide ; chercher « sudo » : aucun résultat ; « À VALIDER PAR RAPHAËL » : deux fois, sur GitHub Desktop (l. 176, 549).

À VALIDER PAR RAPHAËL : GitHub Desktop, seul point.

NON VÉRIFIÉ : les 17 points l. 595-611 ; 31 liens, souvent lus en copies datées.

CE QUI RESTE : l'étape 24 garde trois gestes (formulaire de connexion). Aucune page refusée.

### Reprise après le contrôle de la Qualité

FAIT : guide en version 3, 52 étapes ; les onze points de la Qualité et les précisions du CEO sont traités. Essayé sur aucun Mac.

FICHIERS : /home/user/jeu-gestion-foot/operations/guides/01-installer-le-necessaire.md ; /home/user/jeu-gestion-foot/memoire/seances/2026-12-10-guide-installation/ops-poste.md

POINTS :
1. En partie : rangement « non vérifié » avec règle d'arrêt (l. 275-283) ; réouverture depuis Téléchargements, étapes 46 à 48 (l. 456-472).
2. Corrigé : étapes 8 à 11, 20 et 21 (l. 113-150, 251-263).
3. Corrigé : raccourci Commande + Barre d'espace, lu chez Apple (l. 184).
4. Corrigé : deux tableaux (l. 156, 164).
5. Corrigé : étape 10 (l. 131).
6. Corrigé : l. 46 ; ancienne étape 47 sortie de la suite (l. 505).
7. Corrigé : titre borné, tarifs lus (l. 616-623).
8. Corrigé : renvoi au CEO (l. 549).
9. Corrigé : l. 700 et 707.
10. Corrigé : l. 12, 25, 115, 374, 585.
11. Corrigé : l. 208, 344-348, 570-573.
CEO : plan 0.3 (l. 98) ; étiquette (l. 579) ; journal cité (l. 56, 647).

COMMENT VÉRIFIER : lire l'étape 22, puis les étapes 46 à 48 ; le titre des coûts (l. 616) ne dit plus « rien ».

À VALIDER PAR RAPHAËL : GitHub Desktop (l. 226, 637) ; désinstaller .NET jamais seul (l. 579).

CE QUI RESTE : à ma lecture, `memoire/journal/2026-12-10.md` ne contient pas la décision sur macOS 27 : la citation pointe à vide tant que le CEO ne l'y écrit pas. Aucune page officielle ne donne le geste vers « Applications » : l'application reste dans Téléchargements. De mémoire, non lu : GitHub Desktop proposerait lui-même ce déplacement ; le guide fait alors arrêter. Pages 32 à 36 ajoutées (l. 682-686). Mémoire utilisateur non consultée.

## 2026-12-10 : que construire en premier

### Le Directeur des opérations (`chef-operations`)

### Tour 1 : position, sans voir les autres

POSITION : B seul, en séquence : plan technique et guide d'installation, puis étapes 1 et 2 du moteur ; boucle de saison ensuite.

POURQUOI :
1. La chaîne n'a tourné qu'une fois, sans code ; dans le cloud, le CEO lance chaque sous-agent. C double missions, contrôles Qualité et tests de Raphaël, alors qu'aucun coût de mission n'est mesuré.
2. B vérifie deux des trois hypothèses de `memoire/questions-ouvertes.md`, A une seule. Le calcul rapide de A se calibre sur un moteur inexistant : travail à refaire.
3. B a ses porteurs (`tech-moteur-ia`, `tech-moteur-physique`, `qualite-simulation`), mais aucun skill ne dit comment juger « crédible » ni quand passer au repli : `moteur-de-match` n'en parle pas.

RISQUE PRINCIPAL : Raphaël reste longtemps sans rien qui ressemble à un jeu, et le moteur absorbe le budget mensuel.

CONDITIONS :
- Avant tout code : `technique/plan-technique.md`, `specs/equilibrage/seuils.md` (absents, exigés par `simulation-en-lot`) et un guide de `ops-poste`.
- Raphaël lance deux commandes : un match rejoué par graine, en texte ; un rapport de simulation en lot (mesure, seuil, verdict).
- Critère remplaçant la date : fiche de test écrite avant le code ; deux cycles de correction consécutifs sans contrôle supplémentaire validé déclenchent le repli. À inscrire dans le skill.

CE QUI ME FERAIT CHANGER D'AVIS : une première mission de code complète coûtant moins de 10 % du budget mensuel et vérifiée par Raphaël sans aide : C devient tenable.

CONFIANCE : moyenne

### Tour 2 : le débat, après lecture des autres

DÉSACCORDS :
- `chef-avocat-du-diable` : A n'isole pas mieux la méthode : trois systèmes sur une table inventée. Le socle du CTO l'éprouve en une mission.
- `chef-moneymaker`, `chef-direction-artistique`, `chef-supporter` : cinq cycles sans coût mesuré par cycle, c'est un chèque en blanc.
- `chef-cto`, `chef-production`, `chef-vision-long-terme` : cibler les buts. Sans gardien (étape 7), ce seuil reste rouge et fausse le compteur.

CE QUE JE CONCÈDE :
- `chef-game-director`, `chef-bon-sens` : un rejeu en texte n'est pas jugeable par Raphaël. Pastilles jetables, par `tech-affichage-match`.
- Avocat du diable : un échec de B confondrait moteur et méthode ; sans plafond, rien ne déclenche le repli.
- `chef-recherche` : `recherche/` est vide ; pas de seuils sans sa fiche.

POSITION FINALE : B, modifiée : socle jugé à part pour tester la méthode (avocat du diable), pastilles, plafond de cycles (`chef-bon-sens`).

VOTE : B.
- Avant tout code : fiche Recherche, plan technique, `specs/equilibrage/seuils.md` sans buts, guide `ops-poste`.
- Étape 0 : Raphaël installe et lance seul le socle. Échec : on corrige la chaîne, pas le moteur.
- Deux commandes : match rejoué en pastilles ; 1 000 matchs, tableau vert ou rouge.
- Mesuré : tests verts et coût par cycle.
- Arrêt (chiffres à valider par Raphaël) : deux cycles consécutifs sans test vert supplémentaire, ou huit cycles : repli. Un mois au-dessus de 300 € : retour au board.

Hors format : les dossiers `recherche/`, `specs/` et `technique/` sont vides : les quatre documents préalables n'existent pas. Aucun skill ne contient de règle de stagnation ou de passage au repli. Si le board retient un critère d'arrêt, il faudra l'y inscrire (proposition Opérations, à appliquer par le CEO après accord de Raphaël).

## 2026-12-10 : socle

### ops-poste

FAIT : guide `01-installer-le-necessaire.md` passé en version 3.1. Seul le passage du téléchargement du kit .NET est retouché : étapes 7, 10, 11 (encadré « Si le double-clic crée seulement un dossier ») et 16, plus la ligne M de « SI ÇA COINCE », l'en-tête et une phrase dans « VÉRIFIÉ LE ».

FICHIERS :
- `operations/guides/01-installer-le-necessaire.md`
- `/mnt/project-files/guides/01-installer-le-necessaire.md` (mêmes retouches appliquées une à une ; pas de comparaison octet par octet, je n'ai pas d'outil pour cela)
- `memoire/seances/2026-12-10-socle/ops-poste.md`

COMMENT VÉRIFIER : ouvrir le guide. En tête, on lit « version 3.1 » et « parties 2 et 3 suivies avec succès ». À l'étape 7 : colonne « Installers », ligne « macOS », lien « Arm64 (Apple Silicon) », fichier fini par `.pkg`. Après l'étape 11 : l'encadré. À l'étape 16 : « Constaté : `10.0.405` ».

Intitulés de la page de Microsoft relus le 2026-12-10 (copie du jour). Non relu : la page ouverte par la colonne « Binaries ».

À VALIDER PAR RAPHAËL : rien de nouveau.

CE QUI RESTE :
- La mise à la corbeille de l'archive et du dossier est le geste ordinaire du Mac : non lu sur une page d'Apple. Elle est annoncée comme une suppression, sans vidage de la corbeille.
- Parties 1, 4, 5 et 6 : aucun compte rendu d'essai reçu, le guide les dit non essayées.
- Liste « non vérifié » en fin de guide : non renumérotée ni retouchée.
- Aucun commit.

## 2026-12-13 : board methode etape 2

### chef-operations

### Tour 1 : position, sans voir les autres

POSITION : B, mais resserrée. On règle d'abord la cause des 54 buts, et cette cause doit être corrigée en ajoutant le premier principe de A (protéger l'axe devant le but), pas en touchant un chiffre. Ensuite, on suit A à la lettre.

POURQUOI :
1. En pratique, A et B commencent par le même chantier. « Protéger l'axe » est le premier principe de la liste A, et c'est aussi la cause la plus probable des 54 buts : aucun des 155 tirs n'a de défenseur de champ entre le tireur et le but. La vraie différence porte sur le marqueur qui part 0,6 s après le receveur. Je classe ce retard comme un défaut de logique, donc il se corrige en route, selon la règle de A elle-même.
2. Ajouter duel, tacle et jeu de tête sur un match à 54 buts empêche de juger chaque ajout. Raphaël ne pourra pas voir sur son Mac si un tacle « marche » quand personne ne défend la surface. Le lot de 1 300 matchs (1 h 45) et les fiches de test seraient lus sur une base faussée. C'est du coût dépensé pour rien.
3. Ce que j'ai constaté le 13 : la méthode C donne huit sous-tâches en trois jours, et au moins une régression créée par une correction (2.2e, la passe de 1:27). Une tâche de code coûte entre 130 000 et 330 000 tokens. Corriger chaque chiffre dès qu'il apparaît, c'est payer plusieurs fois le même déséquilibre, qui bouge à chaque nouveau principe. C est à écarter.

RISQUE PRINCIPAL : que B redevienne C sans qu'on le remarque. Après le principe de l'axe, on resterait par exemple à 9 buts, on continuerait à « régler la cause », et 2.3 ne commencerait jamais.

CONDITIONS :
- B se limite à deux actions : le principe « protéger l'axe et le but » (la recherche est déjà prête, on la lance) et le retard de 0,6 s du marqueur, traité comme défaut de logique. Une fois les deux fusionnées, on passe à 2.3a, quel que soit le nombre de buts. Le chiffre reste un signal, pas une condition pour avancer.
- Chaque correction entre dans l'une de deux cases, écrites dans la fiche de mission : « défaut de logique » (corrigé tout de suite) ou « ajustement chiffré » (renvoyé à 2.6). Si le CTO ne sait pas trancher, elle va en 2.6.
- La règle des 3 cycles commence bien en 2.6, et seulement là. Sinon le repli par zones serait déclenché par des cycles faits sur un moteur incomplet.

CE QUI ME FERAIT CHANGER D'AVIS : si le CTO montre que les 54 buts ne viennent pas de l'axe mais d'un mécanisme que 2.3 ou 2.4 remplace de toute façon, je passe à A pur. Si la cause est une variable isolée qu'on corrige en dix minutes, sans principe nouveau, je l'accepte comme défaut de logique, ce qui revient à A.

CONFIANCE : forte sur le rejet de C, moyenne sur B plutôt que A (l'écart est mince).

PROPOSITIONS LIBRES :

1. Une fiche de test par grand principe, et non par sous-tâche.
   - Intérêt réel : une bonne part de l'impression que « ça s'éternise » vient du rythme des validations. Il y a eu huit fiches courtes en trois jours, dont deux (2.2g et 2.2h) sont encore en attente de test, alors que les tâches sont déjà fusionnées.
   - Proposition : regrouper les sous-tâches d'un même principe (2.3a-b-c par exemple) en un seul passage sur le Mac de Raphaël, avec un match vu et trois points à regarder.
   - Coût : quasi nul. On réécrit le gabarit de fiche de test (ops-formateur) et on regroupe dans suivi-des-etapes.md. Le risque : une régression trouvée plus tard dans le lot. La proposition 2 le compense.

2. Un contrôle de non-régression à chaque fusion.
   - Intérêt réel : c'est la leçon de 2.2e. Une correction a cassé un comportement (la passe de 1:27), et c'est Raphaël qui l'a vu, pas la Qualité. Avec la fusion automatique dans main après Qualité et CTO, c'est le trou à boucher.
   - Proposition : avant toute fusion, rejouer quelques matchs à graine fixe et comparer quelques comportements témoins (durée max d'une passe, présence d'un défenseur entre tireur et but, délai de réaction du marqueur). Écart anormal : pas de fusion.
   - Coût : un ajout au skill de la Qualité (une mission ops-formateur, environ 100 000 tokens) et un petit outil côté CTO. Je ne peux pas chiffrer précisément le temps de calcul, mais quelques matchs, c'est quelques secondes à côté d'un lot de 1 300. Il faut l'accord du CTO sur la faisabilité.

3. Ne plus réunir le board complet pour une question de méthode interne à une étape.
   - Intérêt réel : ce board coûte environ 1 million de tokens pour une question qui concerne surtout le CTO, la Qualité, la Recherche football et les Opérations. CLAUDE.md réserve le board complet à « ce qui engage tout le projet ». Ici, c'est la partie « propositions libres » qui justifie le format.
   - Proposition : un comité de quatre chefs pour ce type de question, environ un tiers du coût. Le board complet reste pour le verdict de fin de prototype (22 agents ou repli). ops-couts note le coût réel de ce board pour qu'on compare.
   - Coût : aucun. On économise à peu près 600 000 tokens à chaque fois, au moment où la limite d'usage du forfait compte, avant le passage à Ultra le 22 décembre.

### Tour 2 : débat et étude des propositions

CHEF-OPÉRATIONS, tour 2

DÉSACCORDS :

1. Retard de 0,6 s du marqueur. Je donne raison à **Recherche** contre ma propre réponse du tour 1 et contre le **CTO**, **Moneymaker** et le **Game Director**, du moins sur la forme. Le temps de réaction retenu le 13 est de 0,7 s. « Partir 0,6 s après » ne suffit donc pas à faire un défaut de logique. Le classer d'office comme tel, c'est risquer de rendre le défenseur surhumain pour masquer l'axe manquant, soit le schéma de la passe de 1:27. En revanche, Recherche a tort s'il veut ne rien vérifier. Le diagnostic sans code proposé par le CTO sur le match 42 tranche la question pour presque rien. Si le marqueur ne réagit pas du tout à une passe visible, c'est un défaut de logique et on le corrige en route. Si c'est seulement le délai de réaction, on n'y touche pas sans source.

2. Point d'arrêt après l'axe. Je le maintiens, avec l'**Avocat du diable** et le **CMO**, contre ceux qui enchaînent directement (**Production**, **CTO**, **Vision long terme**). Il coûte un seul match, le 42, déjà rejoué à chaque tâche. On regarde si des défenseurs se placent entre le tireur et le but, sans aucun seuil chiffré. Sans ce contrôle, 2.3 se coderait sur des situations qui n'existent pas, et ses fiches de test seraient invérifiables, ce que le CTO dit lui-même dans son point 3. Le CTO se contredit donc en refusant l'arrêt.

3. Fiche commune 2.2g + 2.2h avant tout nouveau code. Je suis d'accord avec **Production** sur le code, mais pas sur un gel total. La recherche sur l'axe, le diagnostic du marqueur et l'inventaire des principes ne sont pas du code : ils peuvent avancer pendant que Raphaël teste. Bloquer tout le studio derrière une fiche Mac fait perdre une demi-journée pour rien.

4. Qui trace la frontière entre défaut de logique et ajustement chiffré. **Moneymaker** a tort de la confier au CTO seul. La définition s'écrit une fois, validée par Raphaël, avec la phrase de **Bon Sens** : « se décrit sans chiffre de match ». Ensuite, le CTO classe chaque cas. En cas de doute, le cas va dans la liste des anomalies renvoyées à 2.6, visible dans le suivi. Raphaël ne doit pas arbitrer chaque cas, sinon on recrée une file d'attente sur son attention.

Correction de coût adressée à **Bon Sens** et **Recherche** (et à moi-même au tour 1) : nous avons tous compté « 100 matchs en environ 8 minutes ». C'est faux. Le suivi dit 100 matchs en 1 h 45, soit environ 1 minute par match. Leur « petit lot de 100 matchs après chaque principe » coûte donc une demi-journée de machine à chaque fois, tant que P14 n'est pas faite.

CE QUE JE CONCÈDE :
- Le Game Director, le CTO, Bon Sens et Recherche ont raison : la formule « régler la cause des 54 buts » de B revient à viser un chiffre. Ce que je voulais dans B, c'est un contrôle de comportement après l'axe. On l'obtient aussi avec A plus un point d'arrêt.
- Recherche a raison sur le marqueur (voir désaccord 1).
- L'Avocat du diable a raison : « 2.2 s'éternise » ne justifie pas de changer de méthode, puisque la durée n'est pas un critère. Ce qui pèse vraiment, c'est le rythme des fiches Mac et les tokens, et ce sont P6, P14 et P18 qui y répondent.

POSITION FINALE : modifiée, de B à A avec un point d'arrêt comportemental après l'axe. Deux arguments m'ont fait bouger : celui de Recherche sur le 0,6 s, qui retire le deuxième volet de mon B, et celui de Bon Sens et du CTO, pour qui B formule une cible chiffrée.

VOTE : A, dans cette forme. (1) Fiche 2.2g + 2.2h passée par Raphaël avant tout nouveau code ; en parallèle, la recherche sur l'axe, l'inventaire des principes (P16) et le diagnostic sans code du marqueur. (2) Code du principe « axe ». (3) Point d'arrêt : sur le match 42, des défenseurs se placent-ils dans le cône de tir ? Comportement vu, aucun seuil. (4) Puis 2.3a-b, 2.3c, 2.4, 2.5, en ne corrigeant en route que les défauts de logique, selon la définition validée par Raphaël. (5) La règle des 3 cycles commence en 2.6, avec la façon de compter écrite avant (P15).

PROPOSITIONS :
- P1 : oui si on la fusionne avec la planche de la Direction artistique en une seule liste, intégrée au modèle de fiche de test. Deux fichiers pour la même chose, ce serait un fichier jamais lu. Chaque absurdité de la liste devient ensuite une scène de P7.
- P2 : oui. Le match témoin existe déjà (le 42, graine fixe, empreinte reproductible). L'extraction des instants n'est à faire que dans le même outil que P12, pas comme tâche séparée.
- P3 : oui si c'est une ligne dans la fiche de test, écrite par le CEO, sans agent ni nouveau fichier. Coût nul, et c'est irrécupérable plus tard.
- P4 : oui. Rien n'est à dépenser côté Marketing avant le verdict.
- P5 : oui. C'est une question de plus dans la fiche du verdict, coût nul.
- P6 : oui, c'est la mienne. Une fiche Mac par principe, à condition que P7 tourne à chaque fusion pour attraper les régressions entre deux fiches.
- P7 : oui, prioritaire. C'est la leçon directe de 2.2e : la Qualité a laissé passer ce que Raphaël a vu. Rejouer 3 à 5 scènes à graine fixe coûte environ 3 à 5 minutes au rythme actuel. Une tâche d'outillage, et ops-formateur ajoute l'étape au skill de la Qualité (environ 100 000 tokens). Le contrôle bloque la fusion automatique en cas d'écart. Il faut l'accord du CTO et de la Qualité sur qui le porte.
- P8 : oui. Par défaut, un comité restreint (CTO, Qualité, Recherche, Production) pour l'ordre de travail à l'intérieur d'une étape, soit environ 600 000 tokens d'économie chaque fois. Si Raphaël veut des propositions libres, un tour unique écrit sans débat suffit. Le board complet reste pour le verdict. ops-couts relève le coût réel de ce board pour comparer.
- P9 : oui s'il est fusionné dans l'inventaire de P16 (colonnes principe, source, règle, tâche, scène), dans un seul fichier. Un registre de plus, ce serait un doublon de mémoire.
- P10 : oui si on l'inscrit maintenant en une ligne du suivi, à lancer à la première étape où le moteur lit des consignes tactiques. Je ne sais pas si c'est déjà le cas à l'étape 2, hypothèse : non. Rien à dépenser aujourd'hui.
- P11 : oui, avant 2.3, en une seule tâche (130 000 à 200 000 tokens). C'est le seul outil qui permet à Raphaël de vérifier lui-même le point d'arrêt après l'axe, sans tableau. Ça vaut mieux que de lui demander de lire un relevé.
- P12 : oui si le relevé se fait sur le match 42 plus 10 à 20 graines fixes, et non sur 100 matchs tant que le lot prend 1 h 45. Il faut le fusionner avec P13 et P2 dans un seul outil de relevé. Ce qu'on note sert de signal, jamais de cible.
- P13 : oui si les interrupteurs se limitent aux règles ajoutées à partir de maintenant (axe, 2.3, 2.4), prévus dans chaque tâche, sans rétro-équiper 2.0 à 2.2. Avec P12 et des principes ajoutés un par un, l'avant/après suffit déjà presque, et le rétro-équipement coûterait sans servir.
- P14 : oui, prioritaire, avant 2.3. C'est une régression d'un facteur 10, et chaque lot coûte une demi-journée. Critère : empreinte identique avant et après sur les mêmes graines. Le mécanisme d'empreinte existe déjà (1.4c).
- P15 : oui. Une note du CTO validée par Raphaël, quelques milliers de tokens, à faire avant 2.6 et sans board.
- P16 : oui, en l'ajoutant à la mission de recherche sur l'axe déjà prévue (environ 50 000 tokens de plus) et en y absorbant P9. C'est la vraie réponse à « ça s'éternise » : Raphaël voit une liste finie.
- P17 : oui si on regarde d'abord l'index des recherches web, si on la couple à la mission sur l'axe, et si elle ne bloque rien. Sans repère, le compteur reste un signal « sans source », ce qui est acceptable.
- P18 : oui. C'est le travail d'ops-couts, une colonne dans le suivi, zéro euro. C'est la seule façon de juger après coup si A a coûté moins que C.
- P19 : oui, rien avant le verdict, et seulement s'il conclut à 22 agents.

Coût total de ce que je retiens en code : P14, puis un outil commun P7 + P12 + P13 + P2, puis P11. Soit 3 à 4 tâches, environ 0,5 à 1,2 million de tokens, l'équivalent de ce board. Je conseille de les faire avant le passage à Ultra le 22 décembre seulement si la limite d'usage le permet. Sinon, l'ordre est P14, puis P7, puis P11.

Leçon à inscrire dans les skills (ops-formateur, sur proposition au CEO) : la définition du défaut de logique entre dans le modèle de fiche de mission du moteur, et le contrôle de non-régression entre dans le skill de la Qualité. Le constat qui le justifie : 2.2e a été acceptée par la Qualité et fusionnée avec la passe de 1:27.
