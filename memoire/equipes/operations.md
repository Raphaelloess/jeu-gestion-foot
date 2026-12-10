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
