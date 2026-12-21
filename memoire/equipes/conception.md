# Équipe Conception

Dirigée par `chef-game-director`. Tout ce que ses agents ont dit, mot pour mot, séance après séance. Ce fichier est fabriqué à partir de `memoire/seances/` : on ne le modifie pas à la main.

## 2026-12-10 : course et regles du placement

### design-technique

Mission : `memoire/missions/2026-12-10-course-et-regles-du-placement.md`. Rapport rendu au chef, recopié mot pour mot.

**ALERTE : le programme de calcul est écrit, mais jamais lancé** (aucun outil d'exécution dans ma séance). Les valeurs de S01, S10 et S32 sont calculées à la main en suivant ses lignes : provisoires tant que `python3 specs/moteur-de-match/calculs/course.py` n'a pas affiché « RÉSULTAT : aucun écart ».

FAIT : R8 récrite (accélération dégressive, freinage en pas entiers, arrêt net) ; les six points sont dans la spécification ; modèle de données à jour.

Les six points :
1. Accélération : R8, étape 3. a × (1 + 0,25 × (1 − 2 × w / m)) : 5 m/s² à l'arrêt, 3 à pleine vitesse (attributs à 50).
2. Freinage : R7 et R8 (« vitesse d'approche », boucle sans racine, pose exacte) ; point 21 tranché, point 24 ajouté.
3. Valeurs : mise en place de S01 (tableaux avant et après), S03, S10, S32, S34 ; « premier pas joué = pas 1 » : R1. Note du CEO retirée.
4. Cinq curseurs : « Données » et R88. Lus à l'étape 3 dans `relance` et `attaque_placee` ; d'ici là non lus dans les trois rôles.
5. P10 et P14 : fermés (R18, R88) ; bornes de la marge précisées en R18.
6. Motif `impose` (R87) ; jeu effectif sur `tenu` ou `libre` confirmé (R4).

S01 : 7 m/s au pas 18 après 7,30 m (avant : 6,82) ; freinage au pas 46 ; posé au pas 55, vitesse nulle au pas 56, aucun dépassement. Vitesse 90 : posé au pas 51. Départ lancé (7 m/s, cible à 12 m) : pas 22. S10 : pas 30 et 47.

Pour la Technique (demande 18) : `agents.json`, trois ajouts, aucune modification : `deplacement.part_demarrage` 0,25 (part), `deplacement.part_freinage` 1,5 (part), `deplacement.vitesse_arret_net` 1,2 (m/s). Règles changées : R7, R8 (`DeplacerLeJoueur`), motif `impose`. Précisées sans changement de calcul : R1, R4, R18, R88.

FICHIERS : `/home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md` ; `/home/user/jeu-gestion-foot/specs/moteur-de-match/calculs/course.py` (nouveau) ; `/home/user/jeu-gestion-foot/specs/modele-de-donnees.md` ; ce rapport.

COMMENT VÉRIFIER : lancer la commande ci-dessus (chaque valeur : CONFORME ou ÉCART ; le programme fait foi). Lire les deux tableaux de S01.

À VALIDER PAR RAPHAËL :
1. Démarrage un quart plus vif, fin d'accélération un quart plus douce.
2. Freinage une fois et demie plus fort ; arrêt net sous 1,2 m/s.
3. Lancé vers une cible trop proche, le joueur la dépasse (0,74 m), puis revient.

CE QUI RESTE : lancer le programme (Qualité) ; R57, temps d'accès inexact d'un dixième de seconde, et pas du coup d'envoi (`design-tactique`) ; S32 et S34 calculées sous hypothèses ; à vérifier par la Recherche football : temps pour atteindre la vitesse maximale, rapport freinage sur accélération. Mémoire utilisateur : rien utilisé.

## 2026-12-10 : que construire en premier

### Le Game Director (`chef-game-director`)

### Tour 1 : position, sans voir les autres

POSITION : B. Prototype du moteur d'abord (étapes 1 et 2), avec un visionneur 2D minimal ; boucle de saison ensuite.

POURQUOI :
1. La boucle, c'est préparer, regarder le match, comprendre. Sans moteur, la saison en texte est un tableur : le calcul rapide se calibre sur le moteur complet (chapitre 7), donc aucun choix tactique n'y a d'effet lisible.
2. La fantaisie promise aux passionnés : « mon réglage se voit sur le terrain ». C'est le seul test qui dit si le jeu est bon ; il départage aussi agents et plan de repli.
3. C partage l'attention de Raphaël, seul testeur, entre deux chantiers jugés à moitié.

RISQUE PRINCIPAL : le moteur sans fin. On polit des pastilles, rien ne se joue, et le « encore un match » reste longtemps non testé.

CONDITIONS : Raphaël lance un match entre deux équipes écrites à la main, le regarde, le rejoue à l'identique. Critère d'arrêt (seuils que je propose, à valider) : sur 10 matchs vus à l'aveugle, il reconnaît le plan de chaque équipe (bloc haut ou bas, jeu court ou long) au moins 8 fois ; les vérités tactiques applicables aux étapes 1 et 2 passent sur 1 000 matchs ; buts et tirs plausibles. Trois cycles de correction sans progrès sur ces mesures : plan de repli.

CE QUI ME FERAIT CHANGER D'AVIS : le CTO établit qu'un visionneur 2D n'est pas livrable à cette étape. Un moteur que Raphaël ne peut pas regarder ne se juge pas : je passerais à A.

CONFIANCE : moyenne

### Tour 2 : le débat, après lecture des autres

DÉSACCORDS :
- Avocat du diable : A « isole la méthode » sur un tableur aux résultats inventés ; y réussir n'apprend rien sur le jeu. Et hauteur du bloc, compacité, jeu court ou long relèvent du placement et des passes (ma lecture du chapitre 7) : testables dès l'étape 1.
- Opérations : un match rejoué « en texte » ne se juge pas. Pastilles obligatoires.
- Production : fiche purement chiffrée, plafond de trois tours. Un moteur juste en chiffres peut être mort à l'œil ; un plafond fixe condamne un moteur qui progresse.

CE QUE JE CONCÈDE :
- Bon Sens, Recherche : pas de buts dans les cibles, le gardien arrive à l'étape 7. Mon critère était faux.
- Avocat du diable : gardien provisoire, tests écrits avant le code ; réussir B ne garantit pas les étapes 4 et 5.
- CMO : ses paires à graine identique, un seul réglage changé, testent mieux que mes dix matchs.

POSITION FINALE : B maintenue ; critère modifié par Bon Sens, CMO et l'Avocat du diable.

VOTE : B, avec pastilles et gardien provisoire. Raphaël lance : un match rejoué par graine ; 1 000 matchs, tableau vert ou rouge (passes, tirs, possession, duels ; fourchettes Recherche fixées avant le code) ; dix paires à l'aveugle, réglage nommé 8 fois sur 10. Arrêt : trois cycles consécutifs sans test supplémentaire réussi, plan de repli ; règle reconduite aux étapes suivantes. Seuils proposés, à valider par Raphaël.

## 2026-12-10 : reprises avant 1 4c

### design-technique

RIEN LANCÉ (aucun outil). Au CEO : `python3 specs/moteur-de-match/calculs/hors_jeu.py` (nouveau ; attendu : « 0,30 m, sept pas » CONFORME, « RÉSULTAT : aucun écart ») et `python3 specs/moteur-de-match/calculs/tir.py` (aucun « ARRONDI »).

1. FAIT. R57 : point d'accès gardé jusqu'au bout ; le reste refait à chaque pas.
2. FAIT. R87 (rappels R58, R66, R69) : la Physique écrit `reception`, `interception`, `ballon_libre`, `remise`, `conduite`, `temporisation`, et déclenche `CONTROLER`, `ARRETER`.
3. FAIT. R1, R58, R59, R62, R63, R66 ; S23 : 3 à 12 sur 20.
4. FAIT. R55, R57, R70, exemple 2, contrat du journal.
5. FAIT, proposition non appliquée (point 25). Marge définie, mais nulle pour un joueur visé entre L − marge et L. Reculer dès L − marge ; 1,0 m. Nombres à la main.
6. FAIT. R50, points 26 à 28 : `remise.allure` proposée à 0,6 ; aucune valeur changée.

POUR 1.4c : la Décision rend déplacement et motif pour chaque joueur, gardien compris ; jamais ces six motifs ni ces deux gestes. Deux trous : R37 doit faire le test de R62 (rien écarter sur touche ou six mètres) ; personne ne fait temporiser pendant `controle.delai` (proposition : `TEMPORISER` à l'obtention).

CONTRADICTIONS : R87 et R1 contre le code ; R75, R76 lisent R57, calculée après la Décision ; plan (« en mouvement », journal trié) ; R6 contre l'avis sur le score (point 27).

NON FAIT : `specs/modele-de-donnees.md` (hors consigne) ; S24 à S26 après la remise.

Fichiers : `/home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md`, `calculs/hors_jeu.py`, `calculs/tir.py`.

## 2026-12-10 : tests et spec etapes 1 2

### Le Game Director (`chef-game-director`)

### 1. Le plan de mission

PLAN DE MISSION : tests décidables et spécification des étapes 1 et 2

Je ne peux pas lancer d'agents ici : plan seul. Trois tâches, en série, rien en parallèle.

```
TÂCHE 1 : la spécification des étapes 1 et 2, gardien provisoire compris
  POUR : design-tactique
  LIVRABLE : specs/moteur-de-match/01-etapes-1-2.md
  CRITÈRE : critères 4, 5, 6, 8 de la fiche. Événements complets, marqués « commun aux deux
            moteurs » ou « agents seulement ». Sept questions : une proposition chacune, avec son
            effet sur les tests. Pour C1, C4, C5, C6, C9 : le réglage qui provoque l'effet.
  DÉPEND DE : rien

TÂCHE 2 : la liste des tests décidables et leurs seuils proposés
  POUR : design-equilibrage
  LIVRABLE : specs/equilibrage/01-tests-decidables-etapes-1-2.md
  CRITÈRE : critères 1, 2, 3. Compte en tête, classe par classe, sans arrondi vers cinq.
            Aucun test sur un événement absent de la spécification.
  DÉPEND DE : tâche 1

TÂCHE 3 : la relecture technique
  POUR : design-technique
  LIVRABLE : la note en tête de la spécification ; specs/modele-de-donnees.md (à créer)
  CRITÈRE : critère 7, plus un tableau de concordance test par test (critère 6).
  DÉPEND DE : tâches 1 et 2
```

Pourquoi en série : un test s'écrit avec les événements et les définitions de la spécification (duel, possession, durée de jeu effectif). La relecture doit voir l'état final, et elle écrit dans le fichier de la tâche 1.

Ensuite : renvoie-moi les fichiers et les trois rapports. Un livrable refusé repart une fois chez son auteur : ce serait un quatrième lancement, hors plan.

À savoir :
- Aucun sous-agent de la Conception n'a les règles du moteur pour spécialité ; `design-match` les exclut expressément. `design-tactique` est le plus proche (chapitres 6 et 7). Trou à signaler aux Opérations.
- La spécification proposera des valeurs de départ pour les réglages du moteur, comme le plan technique le demande. Ce ne sont pas des seuils : le critère 2 ne les vise pas. À dire à la Qualité.
- Les tests de sens exigent une règle contre le bruit que la Recherche ne fournit pas : elle remontera « à valider ».
- Personne n'écrit dans `technique/`.
- Aucun outil de mémoire dans cette session : tout vient des fichiers du dépôt.

### CONSIGNE 1, à transmettre mot pour mot à `design-tactique`

Mission Conception du 2026-12-10, tâche 1 sur 3. Tu écris la spécification des étapes 1 et 2 du moteur de match.

LIVRABLE : `specs/moteur-de-match/01-etapes-1-2.md`, au format de ton skill `spec-jouable`. La fiche de mission impose cet emplacement : il remplace le `specs/tactique/` de ta fiche de poste. Aucun autre fichier.

À LIRE D'ABORD, dans cet ordre :
1. `memoire/missions/2026-12-10-tests-et-spec-etapes-1-2.md` : la fiche de mission. Elle fait foi mot pour mot. Tes critères sont les 4, 5, 6 et 8.
2. `conception/version-independant/07-le-moteur-de-match.md` en entier ; `06-tactique-et-philosophie-de-jeu.md` pour les réglages d'entrée ; `03-le-modele-du-joueur.md` seulement pour les noms des attributs.
3. `technique/plan-technique.md` : « Le contrat du moteur de match », « Le journal de match », « Données », et l'ordre de construction des étapes 1 et 2. Ce fichier est en cours de reprise par la Technique : tu le lis, tu n'y écris pas. Son contrat et l'enveloppe du journal ne changent pas.
4. `recherche/tactique/01-effets-tactiques-etapes-1-2.md` en entier, et dans `recherche/statistiques/01-reperes-moteur-etapes-1-2.md` les sections 2, 5 et 6.
5. `memoire/decisions/2026-12-10-que-construire-en-premier.md`, à partir de « La synthèse du président de séance », et `memoire/questions-ouvertes.md`.

CE QUE LA SPÉCIFICATION COUVRE
- Étape 1 : placement par photos interpolées, passes, tirs. Étape 2 : duels, défense. Le gardien provisoire (décision de Raphaël du 2026-12-10) : ses règles sont à écrire, et la spécification dit en clair qu'il sera remplacé à l'étape 7. Les buts existent comme événements, mais ne sont la cible d'aucun test.
- Rien des étapes 3 à 7 : ni appels, ni règles d'occupation, ni plan de pressing, ni transitions, ni liens, circuits, rotations ou règles sur mesure, ni coups de pied arrêtés, ni vrai gardien, ni propagation des changements. Tout cela va dans « Hors périmètre », avec son étape.
- Quand le chapitre 7 décrit un mécanisme sans dire à quelle étape il arrive (couverture, alignement de la ligne, marquage, détection de la phase, hors-jeu, fautes, fatigue), tu ne le ranges pas en silence : tu proposes, dans « À VALIDER PAR RAPHAËL ».

CE QUI DOIT ÊTRE VRAI
a. Le moteur produit le résultat. Aucune règle ne vise un score, une statistique ou un seuil de test, et aucune règle ne corrige le jeu vers une cible. Les repères de la Recherche servent à juger le moteur après coup, jamais à le piloter.
b. Les sept questions du critère 5 ont chacune : ta proposition, l'autre option, et ce que chaque option change pour les tests (quelle mesure devient comparable ou cesse de l'être). Les sept : les fautes dès l'étape 2 ; ce qu'est un duel ; la possession en temps ou en passes ; comment le ballon revient en jeu avant l'étape 6 ; les consignes collectives branchées ou non ; la durée de jeu effectif d'un match ; les deux indicateurs fragiles comptent-ils. Tu n'en tranches aucune : tu proposes. Le reste de la spécification suit ta proposition, et tu signales chaque règle qui tomberait si Raphaël choisissait l'autre option.
c. Les entrées. Tu fixes le format des réglages tactiques lus à ces étapes (le plan technique te le confie) : lesquels des réglages du chapitre 6 le moteur lit dès maintenant, et pour chacun le mécanisme qu'il modifie. Tu donnes aussi la liste de ceux qu'il reçoit sans les lire, puisque le contrat l'oblige à les déclarer. Un réglage lu sans effet observable est retiré. Tu désignes le scénario de base que le plan technique attend de toi (deux équipes de force égale et leurs réglages) ; les scénarios de comparaison des tests reviennent à l'Équilibreur.
d. Les cinq effets que la Recherche juge les plus solides (C1 hauteur du bloc et hauteur des récupérations, C4 compacité et passes entre les lignes, C5 largeur du bloc et jeu adverse par les couloirs, C6 jeu court ou long, C9 tirs de loin) : pour chacun, la spécification dit par quel réglage d'entrée on le provoque à ces étapes et par quelle règle il se produit. Si ta proposition sur les consignes collectives en rend un impossible à provoquer, dis-le en clair. C'est la promesse du jeu : un réglage qui se voit sur le terrain.
e. Les sorties. La liste complète des événements du journal : pour chacun son `genre`, les champs communs du contrat (`pas`, `joueur`, `position`, `issue`), ses champs propres avec type et plage, ses issues possibles, et la mention « commun aux deux moteurs » ou « agents seulement » (le repli par zones ne connaît pas les positions au mètre). Le journal ne contient aucune statistique.
f. Le journal doit permettre de calculer, sans rien d'autre : la longueur de chaque passe (départ et arrivée), si elle est jouée dans le jeu ou sur une remise en jeu, et son issue (reçue, interceptée, contrée, sortie) ; le lieu de chaque tir, l'endroit où sa trajectoire franchit ou aurait franchi la ligne de but, et son issue (cadré, non cadré, contré par un joueur de champ) ; la position des joueurs à chaque passe et à chaque tir ; le type et le vainqueur de chaque duel ; le lieu et la cause de chaque changement de possession ; le temps pendant lequel le ballon est en jeu ; la possession de chaque équipe selon la définition que tu proposes ; les fautes si tu proposes qu'elles existent. Ce sont les besoins écrits par la Recherche et notés par le plan technique.
g. Les valeurs de réglage. Tout nombre dont une règle a besoin est une valeur nommée (`domaine.nom`), avec son unité, le mécanisme qu'elle modifie en une phrase, et une valeur de départ marquée « valeur de départ, à régler par l'Équilibreur ». Ce ne sont pas des seuils de test et tu ne les présentes jamais comme des faits du football. Tu ne cites aucun chiffre du football réel, sauf en renvoyant à la fiche de recherche et à sa section.
h. Les attributs des joueurs : seulement ceux que le chapitre 3 nomme. Si une règle en demande un que le doc ne nomme pas, c'est un point « À VALIDER PAR RAPHAËL ».
i. La liste des gestes du plan technique attend ta confirmation. Tu la confirmes, ou tu listes tes demandes de changement dans une section « Demandes à la Technique », sans toucher à `technique/`.
j. Vérifiable par Raphaël, qui ne lit pas le code. Chaque règle a son moyen de vérification : une commande (`./simu situation <nom> --graine N`, `./simu rejouer --graine N`, `./simu lot --matchs N`), ce qu'il doit voir dans la visionneuse en pastilles, ou une ligne du tableau vert ou rouge. Prévois une situation de test par comportement : terrain réduit, quelques joueurs, ce qu'on doit observer. Ces commandes n'existent pas encore : écris-le.
k. Le format `spec-jouable` en entier : garde tous ses titres. « Ce que le joueur voit » : ce que Raphaël voit dans la visionneuse et dans le tableau, sans dessiner d'écran. « Ce que font les clubs adverses » : les deux équipes suivent les mêmes règles. Les trois exemples chiffrés se refont à la main, avec les valeurs de départ. Tes quatre contrôles avant de rendre s'appliquent.
l. Monde fictif : « équipe A », « équipe B », des numéros. Aucun vrai nom de club, de joueur, de compétition ni de fournisseur de données.

CE QUE FONT LES AUTRES, À NE PAS REFAIRE
- Après toi, `design-equilibrage` écrit la liste des tests et leurs seuils dans `specs/equilibrage/01-tests-decidables-etapes-1-2.md`, à partir de tes événements. Tu n'écris ni test ni seuil.
- Ensuite `design-technique` relit ta spécification et crée `specs/modele-de-donnees.md`. Tu n'écris pas la note de relecture.
- Hors mission : du code, des écrans, refaire la recherche. Un manque dans une fiche de recherche se signale, il ne se comble pas de mémoire.

Le fichier sera long : écris-le section par section plutôt qu'en un seul envoi. Termine par ton rapport habituel (FAIT, FICHIERS, COMMENT VÉRIFIER, À VALIDER PAR RAPHAËL, CE QUI RESTE).

### CONSIGNE 2, à transmettre mot pour mot à `design-equilibrage` (après la tâche 1)

Mission Conception du 2026-12-10, tâche 2 sur 3. Tu écris la liste des tests décidables du moteur de match aux étapes 1 et 2, avec leurs seuils proposés. Tes seuils sont des propositions, pas des décisions.

LIVRABLE : `specs/equilibrage/01-tests-decidables-etapes-1-2.md`. Aucun autre fichier : tu ne crées pas `specs/equilibrage/seuils.md` (il viendra quand Raphaël aura validé la liste), et tu n'écris ni dans la spécification, ni dans `recherche/`, ni dans `technique/`.

À LIRE D'ABORD :
1. `memoire/missions/2026-12-10-tests-et-spec-etapes-1-2.md` : la fiche de mission, qui fait foi mot pour mot. Tes critères sont les 1, 2 et 3.
2. `specs/moteur-de-match/01-etapes-1-2.md`, que `design-tactique` vient d'écrire : la liste des événements du journal, les définitions (duel, possession, durée de jeu effectif, retour du ballon en jeu, fautes) et sa section « À VALIDER PAR RAPHAËL ».
3. `recherche/statistiques/01-reperes-moteur-etapes-1-2.md` en entier (429 lignes : lis jusqu'au bout) et `recherche/tactique/01-effets-tactiques-etapes-1-2.md` en entier. Quand le résumé de la section 4 de la première s'écarte de la seconde, la fiche tactique fait foi.
4. `technique/plan-technique.md` : « Réglages, seuils et compteur de cycles », « Le verdict », « Besoins remontés ». Lecture seule.
5. `memoire/decisions/2026-12-10-que-construire-en-premier.md`, à partir de « La synthèse du président de séance ».
6. `conception/version-independant/07-le-moteur-de-match.md`, sections « Validation » et « Ordre de construction du moteur ».

EN TÊTE DU FICHIER, le compte, dit honnêtement :
- le nombre de tests décidables, classe par classe : établis ; fragiles ; sens appuyé par une source ; sens sans source ; exécution du réglage (les effets de forme F1 à F3) ;
- ce que devient le compte selon les réponses de Raphaël : avec ou sans les deux indicateurs fragiles, et pour chaque test qui dépend d'un point « À VALIDER » de la spécification ;
- si l'un de ces comptes est sous cinq, la phrase est en tête, en clair. Tu ne choisis pas quelle lecture est la bonne : c'est Raphaël. Tu n'arrondis pas vers cinq.

POUR CHAQUE TEST, une fiche à champs fixes :
- identifiant ; étape (1 ou 2) ;
- ce qu'on mesure : la grandeur et sa formule, écrite avec les `genre` et les champs d'événements de la spécification, nommés tels quels ;
- le scénario : équipes de force égale, réglages ; pour un test de sens, deux scénarios qui ne diffèrent que par un réglage, joués sur les mêmes graines ;
- le nombre de matchs ;
- le repère (minimum, maximum, unité) ou le sens attendu ;
- d'où il vient : le fichier, la section ou la ligne, la référence (par exemple « indicateur 2, Fourchettes, Établi », ou « C6 »). Cite les sources par leur référence (R19, S7), jamais par un nom de compétition, de club ou de fournisseur ;
- sa solidité : établi, fragile, ou sens seulement, et pour un sens : appuyé par une source ou non ;
- la règle qui donne vert ou rouge, sans jugement à l'œil ;
- l'écart connu avec le réel (pas de pressing, pas de coups de pied arrêtés, pas d'appels), marqué « raisonnement de la fiche de recherche, sans source » quand c'en est un ;
- « événements communs aux deux moteurs » ou « agents seulement » : le plan technique demande que les tests du verdict s'appuient autant que possible sur des événements communs ;
- ce que Raphaël lance et la ligne qu'il lit.
Donne aussi le tout en un tableau récapitulatif, avec les colonnes prévues par le plan technique pour le fichier des seuils (`test`, `grandeur`, `scenario`, `minimum`, `maximum`, `unite`, `etape`, `source`), et dis ce qu'un test qui compare deux scénarios demande de plus à l'outil.

LES RÈGLES DE CETTE LISTE
a. Aucun chiffre inventé. Un seuil de football vient d'une fourchette marquée « Établi » dans la fiche statistiques, recopiée telle quelle, ou d'un sens de la fiche tactique. Ce qui est « à vérifier », « inconnu » ou tiré d'un seul fournisseur ne sert jamais de seuil.
b. Tu n'élargis ni ne déplaces une fourchette pour tenir compte de ce qui manque au moteur : tu écris l'écart attendu à côté. Si une fourchette n'est comparable qu'à une condition non validée (par exemple le total de passes par match, qui suppose une durée de jeu effectif connue), le test est « décidable sous condition », et la condition est nommée.
c. Les buts sont exclus, et avec eux tout ce qui dépend d'un vrai gardien : conversion des tirs, arrêts.
d. Les nombres qui ne viennent pas du football (le nombre de matchs, la règle qui dit qu'un écart entre deux scénarios est bien un écart et pas du bruit) sont des conventions de méthode. Range-les dans une section à part, « Conventions de méthode, à valider par Raphaël », avec l'option proposée et sa raison en mots simples. Ne les fais jamais passer pour des repères du football.
e. Un test qui a besoin d'un événement ou d'un champ absent de la spécification n'est pas décidable en l'état. Tu n'inventes pas l'événement : tu le listes dans « Ce qui manque dans la spécification », avec le champ exact.
f. Les contrôles techniques (rejeu à l'identique, « anomalies techniques » à zéro) ne sont pas des tests de football : s'ils sont cités, c'est à part, hors du compte.
g. Une section « Écartés, et pourquoi » : chaque indicateur ou effet des deux fiches de recherche que tu ne retiens pas (duels, passes longues, C2, C3, C7, C8, C10 et les autres), avec la raison en une ligne et l'étape où il pourra revenir.
h. Une phrase en tête : les sources ont été lues par un outil et n'ont pas pu être contrôlées par la Qualité ; chaque chiffre reste à relire à la source avant de devenir un seuil.
i. Tu ne lances aucune simulation : le moteur n'existe pas. Aucun résultat « mesuré » dans ce fichier.

CE QUE FONT LES AUTRES, À NE PAS REFAIRE : `design-tactique` a écrit les règles et les événements ; tu ne les réécris pas et tu ne réponds pas à sa place aux questions « À VALIDER ». Après toi, `design-technique` relit la spécification et vérifie que chaque événement dont tes tests ont besoin y figure. Hors mission : du code, les étapes 3 à 7, des écrans, refaire la recherche.

Termine par ton rapport habituel (FAIT, FICHIERS, COMMENT VÉRIFIER, À VALIDER PAR RAPHAËL, CE QUI RESTE).

### CONSIGNE 3, à transmettre mot pour mot à `design-technique` (après les tâches 1 et 2)

Mission Conception du 2026-12-10, tâche 3 sur 3. Tu relis la spécification des étapes 1 et 2 du moteur de match avant qu'elle parte à la Technique, avec ton skill `revue-technique-de-spec`. La question : un développeur peut-il la coder sans rien inventer ?

LIVRABLES :
- la note « RELECTURE TECHNIQUE » en tête de `specs/moteur-de-match/01-etapes-1-2.md`, au format de ton skill. Tu n'écris que cette note dans ce fichier : aucune règle retouchée ;
- `specs/modele-de-donnees.md`, à créer (il n'existe pas) : les entités, champs, types et plages de cette spécification, événements du journal compris.
Tu n'écris ni dans `specs/equilibrage/`, ni dans `technique/`.

À LIRE D'ABORD :
1. `memoire/missions/2026-12-10-tests-et-spec-etapes-1-2.md` : la fiche de mission, qui fait foi. Ton critère est le 7 ; ta relecture sert aussi à contrôler les 4, 6 et 8.
2. `specs/moteur-de-match/01-etapes-1-2.md` (écrite par `design-tactique`) et `specs/equilibrage/01-tests-decidables-etapes-1-2.md` (écrite par `design-equilibrage`).
3. `technique/plan-technique.md` : « Le contrat du moteur de match », « Le journal de match », « Données », « Réglages, seuils et compteur de cycles ». Lecture seule : il est en cours de reprise par la Technique ; son contrat et l'enveloppe du journal ne changent pas.
4. `conception/version-independant/07-le-moteur-de-match.md`, et dans les chapitres 3, 6, 27 et 28 seulement ce que la spécification cite.

CE QUE TA NOTE DOIT CONTENIR, en plus du format du skill :
a. Le verdict, « codable » ou « à préciser », et pour chaque point à préciser : le numéro de la règle, ce qui manque, et la question exacte à poser à son auteur.
b. Les trois exemples chiffrés refaits à la main : juste ou faux, avec ton calcul.
c. Les valeurs de réglage : chacune est-elle nommée, avec unité, mécanisme et valeur de départ ? Liste celles qui manquent.
d. Le contrat du plan technique (critère 6) : les entrées de la spécification tiennent-elles dans l'entrée du match ; chaque événement porte-t-il les champs communs (`pas`, `genre`, `joueur`, `position`, `issue`) ; chaque événement est-il marqué « commun aux deux moteurs » ou « agents seulement » ; les réglages reçus et non lus sont-ils listés ; la liste des gestes est-elle confirmée, ou les demandes de changement écrites ?
e. Un tableau de concordance, une ligne par test de la liste des tests : les événements et les champs dont le test a besoin, présents dans la spécification ou non. Un seul « non » suffit pour « à préciser ». Signale aussi tout test dont la formule emploie un nom que la spécification n'emploie pas.
f. Le périmètre (critère 4) : toute règle qui relève des étapes 3 à 7, et toute règle qui vise un score, lit un seuil ou corrige le jeu vers une statistique. Cite le numéro de la règle.
g. La vérification par Raphaël (critère 8) : toute règle sans commande, sans chose à voir dans la visionneuse et sans ligne du tableau.
h. Les contradictions entre la spécification et la liste des tests (définition du duel, de la possession, durée de jeu effectif, noms).

LES LIMITES : tu ne réécris pas une règle du jeu et tu ne réponds pas aux points « À VALIDER PAR RAPHAËL » : tu renvoies au concepteur. Tu ne juges ni les seuils ni les sources : c'est l'Équilibreur, la Recherche et la Qualité. Tu ne choisis aucune technologie. « À préciser » n'est pas un échec : c'est le travail. Ne rends pas « codable » par indulgence.

Termine par ton rapport habituel (FAIT, FICHIERS, COMMENT VÉRIFIER, À VALIDER PAR RAPHAËL, CE QUI RESTE).

### 2. La relecture des livrables

RAPPORT DE RELECTURE : tests décidables et spécification des étapes 1 et 2

S = /home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md
T = /home/user/jeu-gestion-foot/specs/equilibrage/01-tests-decidables-etapes-1-2.md
M = /home/user/jeu-gestion-foot/specs/modele-de-donnees.md

#### 1. Les huit critères

1. En partie : fiches complètes (T l.133-206), mais six tests sur vingt-trois sans tous leurs champs au journal (S l.93-97).
2. Rempli : sept fourchettes identiques à la fiche statistiques, lignes « Établi » (l.97 à l.196) ; sources non relues à l'œil (T l.8).
3. Rempli : « Sous cinq, selon la lecture » en tête (T l.17).
4. Rempli, une réserve : gardien R68-R74 (S l.336) ; R57 intercepte dès l'étape 1, sans marque (S l.113).
5. Rempli : Q1 à Q7, proposition, autre option, effet sur les tests (S l.1058-1100).
6. En partie : événements marqués (S l.841) ; `type` heurte l'enveloppe, gardien et ligne défensive absents du journal (S l.26, l.42).
7. Non rempli : verdict « à préciser » (S l.9).
8. En partie : 89 règles ont un moyen (S l.117) ; 39 situations sans coordonnées, S18 et S19 fausses à la main (S l.25).

#### 2. Verdict

- Spécification : acceptée avec réserve, repart une fois.
- Liste des tests : acceptée avec réserve, ajustée ensuite.
- Modèle de données : provisoire (M l.72, section 9).
- Non couvert par les deux lancements : la contre-relecture de `design-technique` et la mise à jour du modèle. Le critère 7 restera non confirmé ; je ne dirai pas « codable » à sa place. Au CEO : troisième lancement, ou Qualité.
- Autres équipes : Technique (demandes 1 à 11, gardien et ligne au journal, outil à deux scénarios), Qualité (sources), Opérations (personne n'a le moteur pour spécialité).

#### 3. Garde-fou

Texte du board : « moins de cinq tests » (/home/user/jeu-gestion-foot/memoire/decisions/2026-12-10-que-construire-en-premier.md, l.592).

- À la lettre : 22. Appuyés par une source : 13 (5 établis, 8 de sens). Franchi.
- En repères chiffrés établis (votes l.155, l.348) : 5 tests sur 4 indicateurs, fautes affaiblies comprises ; 4 sur 3 sans elles ; 2 sans Q6. Pas franchi, ou de justesse.

De mon angle : franchi, par les tests de sens. Ce sont eux qui jugent la promesse, un réglage qui se voit, pas le nombre de passes. Limite : un vert dit « l'effet existe », pas « il se voit » (T l.74). Raphaël choisit la lecture, Q7 comprise ; la stricte renvoie au board.

#### 4. À valider par Raphaël : le tri

Cinq choix de jeu :

1. Q5. Les consignes d'équipe (hauteur du bloc, compacité, jeu court ou long, tirs de loin) agissent-elles dès le prototype ? Proposé : oui.
2. Q6. Un match dure-t-il 56 minutes fixes de ballon en jeu, plutôt que 90 d'horloge ? Proposé : oui.
3. Q1, Q4. Le jeu s'arrête-t-il déjà (faute sur tacle, touche, six mètres, coup franc), sans corner, penalty ni carton ? Proposé : oui.
4. M9. Les tests chiffrés n'entrent dans la règle des trois cycles, déjà décidée, qu'à l'étape 2 ? Proposé : oui.
5. Le test à l'œil, absent de la liste (T l.605) : gardé à côté du tableau ? Ma proposition : oui, hors compte.

Choix de construction, notés, révisables, validés en bloc : Q2, Q3 ; points 8 à 19 (le 9, noms des attributs, provisoire) ; M1 à M3, M5 à M8, M10 ; statut d'`ETA5`, des tests sans source, de C3.

#### 5. Avis de chef

Rien n'est jouable ; mais l'exemple 3 (S l.943) est déjà une histoire de joueur : un bloc haut étiré qui offre une seconde à l'adversaire.
Inquiétude : aux valeurs de départ, le porteur conduit au lieu de passer (T l.538) : premiers lots rouges, cycles brûlés.
Et l'étape 2 n'ajoute aucun test établi (T l.35) : les duels n'ont que deux tests de sens sans source.

Mémoire : non consultée (aucun outil de mémoire dans cette session).

### CONSIGNE DE REPRISE 1, à transmettre mot pour mot à `design-tactique`

Mission Conception du 2026-12-10, reprise unique de la tâche 1. Ta spécification `specs/moteur-de-match/01-etapes-1-2.md` est acceptée avec réserve : la relecture technique a rendu « à préciser ». Tu réponds à ses quinze points (P1 à P15) et à ses six manques pour les tests (T1 à T6). Il n'y aura pas d'autre reprise : ce qui ne sera pas réglé sera rapporté tel quel à Raphaël.

À LIRE D'ABORD :
1. La note « RELECTURE TECHNIQUE » en tête de ta spécification, en entier (lignes 5 à 125).
2. `specs/modele-de-donnees.md`, sections 3, 8 et 9. Lecture seule.
3. `specs/equilibrage/01-tests-decidables-etapes-1-2.md`, sections « Définitions communes aux formules » et « Ce qui manque dans la spécification ». Lecture seule.
4. `technique/plan-technique.md`, « Le journal de match » et « Modules ». Lecture seule.

CE QUE TU CORRIGES, dans cet ordre :

a. P1, en premier, parce que tout le reste s'y appuie. Une seule convention, écrite dans « Notations » : la formule qui relie v à y pour une équipe de `sens` +1 et de `sens` −1 ; le signe de y dans `point_vise` et `franchit` d'un tir ; lequel est « le poteau de droite » ; de quel côté du joueur un tirage positif envoie le ballon. Le doc ne la fixe pas : c'est un choix de construction, tu le notes comme tel. Tu ne choisis pas la convention pour sauver l'issue d'un exemple. Ensuite tu alignes sur elle R27 (« en tournant vers la droite »), R32 (« à droite, vers les v positifs »), R42, R52 à R55, et tu refais les étapes 9 et 10 de l'exemple 1 et les étapes 5 et 6 de l'exemple 2. Si l'étape 5 de l'exemple 2 donne un but au lieu d'un arrêt, tu changes le tirage ou l'issue annoncée, et l'exemple reste un cas limite.

b. P2 : où sont les vingt-deux joueurs au pas 0 et à la reprise, et si `remise.delai` vaut pour le coup d'envoi d'une période.

c. P12, les situations S01 à S39. Tu donnes pour chacune, dans la spécification : les dimensions du terrain, la position de chaque joueur et du ballon dans le repère fixé en a, les attributs et réglages qui s'écartent du scénario de base, ce qui est figé ou forcé, la durée, les graines. Pour toute situation dont la ligne annonce un choix du porteur ou un nombre, tu refais le calcul à la main avec les valeurs de départ et tu écris le résultat à côté. Si le calcul ne donne pas ce que la ligne annonce (S18 et S19 selon la relecture), tu changes la mise en place ou la ligne annoncée, jamais une règle ni une valeur de départ. Si aucune mise en place n'y arrive, tu l'écris : c'est une information pour l'Équilibreur. « Ce qu'on doit voir » reste une chose que Raphaël constate sans calculer : une ligne de la liste des événements, une pastille qui bouge ou non, un nombre affiché.

d. P3 à P11, P13, P14 : une réponse par point, écrite dans la règle concernée, à la question exacte que pose la note.
- P3 : l'ordre des opérations dans un pas et la vitesse qui fait avancer le ballon ; S02 doit retomber juste.
- P4 : le contre d'un tir, positions au pas de la frappe ou pendant le vol ; `sans_suite` entre ou non dans les issues de `tir`, et R56, le tableau des événements et « Cas limites » disent la même chose.
- P5 : une seule lecture de R75 ; dans R76, qui est « le porteur » quand le ballon n'est pas tenu, et qui l'emporte avec R57.
- P6 : un duel né d'un dribble seul passe-t-il par le tirage de faute ; R82 et Q1 disent la même chose.
- P7 : la priorité entre R70 et R85, et S35 dit ce que la règle produit.
- P8 : les curseurs et la consigne `relance.type` pour le gardien provisoire ; R71, R73, R36 et R39 ne se contredisent plus.
- P9 : ce que fait le porteur pendant `controle.delai`, quand une conduite se termine, un ou plusieurs événements `conduite`.
- P10 : la phase de départ dans la bande de `phase.hysteresis`, et quand un événement `phase` est écrit.
- P11 : la course vers un ballon entre deux rebonds, le point visé quand la trajectoire sort, et la lecture de `ballon.rebonds_max` ; S03 dit la même chose.
- P13, (a) à (f) : un autre nom pour le champ propre `type` de `duel` et de `remise_en_jeu` ; de qui est l'`equipe` de chaque événement, et l'équipe de `perdant`, `porteur`, `defenseur`, `victime`, `perdue_par`, `vise` ; une seule forme par nom pour `point_vise` ; la forme de `sens`, `touche_par`, `contre_par` ; quand `fin_de_periode` est écrit ; le motif d'un joueur qui reçoit plusieurs corrections.
- P14 : la forme de `reglages_tactiques_non_lus`, le cas du `null`, le curseur présent dans un rôle où il n'est pas lu, les rôles de l'emplacement 1.

e. P15 : une ligne par cas rare, les onze, dans la règle concernée ou dans « Cas limites ».

f. Les valeurs : tu ajoutes les deux allures qui manquent (R66, R68) ; tu nommes ou tu déclares fixes les quatre nombres restés en dur (les 180 degrés de R55, le 0,5 de R85, la coupure de z, les huit points de R27) ; tu corriges l'unité de `gardien_provisoire.niveau` ; tu mets à jour le compte des valeurs.

g. Le périmètre : R57 fait intercepter dès l'étape 1. Tu la marques `[AV]` et tu ajoutes sa ligne au tableau du point 8.

h. Les moyens de vérification faibles : R35, R49, R51 (rien d'autre que les exemples), R45 (S20 montre une conduite, pas une temporisation), R22 et le calque de R34 (données absentes du journal) ; les critères d'acceptation 3, 4 et 7 (« visible à l'œil », « positions visées », la « situation dédiée » de l'exemple 1 qui n'est pas dans le tableau). Chacun reçoit un moyen que Raphaël peut constater, ou tu dis qu'il n'y en a pas avant telle demande à la Technique.

i. T1 à T6.
- T1 : tu proposes une définition de la « ligne du milieu », par la même méthode que R22, marquée `[AV]` et ajoutée comme point 20 de « À VALIDER PAR RAPHAËL » : le doc ne la donne pas. Sans elle, la première mesure de l'effet C4, les passes entre les lignes, reste hors des tests.
- T2, T3, T6 : les membres de la ligne défensive et son meneur, la désignation du gardien, les trois valeurs `valeur.*` : tu les ajoutes aux « Demandes à la Technique », avec le champ exact et l'endroit (en-tête du journal).
- T4 : une phrase sur l'équipe d'un `duel`, avec P13 (b).
- T5 : tu écris `equipe` parmi les champs propres de chaque événement, et tu gardes la demande 1.
- Le nouveau nom du champ `type` s'ajoute aux demandes.

j. Une section nouvelle, à la toute fin du fichier, « Réponses à la relecture technique » : un tableau, une ligne par point (P1 à P15 avec leurs sous-points, T1 à T6, les valeurs, R57, les moyens faibles). Colonnes : ta réponse en une phrase ; les règles et sections modifiées ; « change quelque chose pour les tests : oui ou non, lesquels ». C'est ce tableau que l'Équilibreur et moi lirons en premier.

CE QUE TU NE TOUCHES PAS :
- La note « RELECTURE TECHNIQUE » : pas un mot. Elle décrira l'état d'avant, c'est normal.
- Les numéros : R1 à R89 et S01 à S39 gardent leur numéro. Une règle nouvelle prend un numéro après R89, une situation nouvelle après S39. La liste des tests les cite.
- Les noms de genres, de champs et d'issues que la liste des tests emploie (`passe`, `remise`, `arrivee`, `pas_fin`, `tir`, `issue`, `possession`, `equipe`, `duel`, `declencheur`, `defenseur`, `faute`, `centre`, `phase`, `ballon_mort`, `remise_en_jeu`, `debut_de_periode`, `sens`), sauf le renommage de `type` imposé par P13.
- La définition des issues d'une passe dans R60 : l'Équilibreur y adaptera ses formules.
- Tes propositions Q1 à Q7 et les points 8 à 19 : aucune ne change de sens. Un point que le doc ne tranche pas et qu'une réponse fait naître s'ajoute à la suite, numéroté.
- Les valeurs de départ existantes : aucune ne change. L'exemple 3 et tous les calculs jugés justes par la relecture restent tels quels.
- Aucun mécanisme nouveau, rien des étapes 3 à 7, aucune règle qui vise un score, une statistique ou un seuil de test.
- Les autres fichiers : rien dans `specs/equilibrage/`, `specs/modele-de-donnees.md`, `technique/`, `recherche/`.

Termine par ton rapport habituel (FAIT, FICHIERS, COMMENT VÉRIFIER, À VALIDER PAR RAPHAËL, CE QUI RESTE), avec en plus : les points auxquels tu n'as pas pu répondre, et la liste de ce qui change pour les tests.

### CONSIGNE DE REPRISE 2, à transmettre mot pour mot à `design-equilibrage` (après la reprise 1)

Oui, la liste doit être ajustée : quatre écarts de lecture, des noms et des issues qui bougent, un test qui peut entrer dans le compte.

Mission Conception du 2026-12-10, reprise unique de la tâche 2. Ta liste `specs/equilibrage/01-tests-decidables-etapes-1-2.md` est acceptée avec réserve : le compte est honnête et les fourchettes sont celles de la fiche. Tu l'ajustes à la spécification, que `design-tactique` vient de reprendre. Tu ne la refais pas.

À LIRE D'ABORD :
1. Dans `specs/moteur-de-match/01-etapes-1-2.md` : la section finale « Réponses à la relecture technique », puis chaque règle qu'elle dit modifiée et qui touche un test.
2. Dans la note « RELECTURE TECHNIQUE » en tête du même fichier : le tableau de concordance et le paragraphe « Avec la liste des tests ». Cette note décrit l'état d'avant la reprise.

CE QUE TU AJUSTES :
1. Une passe est `recue` dès qu'un partenaire la touche, même s'il rate son contrôle (R60). Tu dis dans « Passe réussie » si la formule reste telle quelle ou lit aussi l'événement `controle`, tu écris l'écart avec le réel dans `ETA2` et `SOU-C6b`, et tu dis ce que ton choix change en cas de repli (`controle` est « agents seulement »). Aucune fourchette ne bouge.
2. La « séquence » de `SOU-C6c` (M8) : sur une remise qui change la possession, `possession` et `remise_en_jeu` se suivent et la séquence serait comptée deux fois. Tu resserres la définition.
3. « Joueur de champ » : tu l'alignes sur ce que la spécification dit maintenant de la désignation du gardien dans le journal.
4. Les quatre tests `EXE` : leur « Dépend de » nomme la désignation du gardien, pas la demande 3.
5. L'issue `sans_suite` du `tir`, selon la réponse à P4 : formules de `ETA3`, `ETA4`, `FRA1`, `SOU-C9`.
6. Le nouveau nom du champ `type` de `duel` : `NSO-C8`, `NSO-C10`, et le troisième contrôle de « Comment vérifier ce fichier ».
7. L'équipe du `defenseur` dans `NSO-C10`, selon la réponse à P13 (b).
8. Le gardien provisoire et `relance.type`, selon la réponse à P8 : ce que cela change pour `SOU-C6a`, `SOU-C6b`, `SOU-C6c` et `NSO-C8`, écrit dans leur fiche.
9. `SOU-C4a`. Si la spécification définit la « ligne du milieu » et demande les membres de la ligne défensive dans le journal : tu écris sa fiche complète et il entre dans le compte, classe « sens appuyé par une source », avec la condition nommée (point à valider par Raphaël, demande à la Technique non confirmée). Sinon il reste hors compte, et tu dis ce qui manque encore.
10. Toute autre ligne du tableau des réponses marquée « change quelque chose pour les tests ».
11. En conséquence : le compte en tête, le tableau « Ce que devient le compte selon les réponses de Raphaël », le tableau récapitulatif, « Ce qui manque dans la spécification » (tu retires ce qui est réglé, tu gardes ce qui attend la Technique), les décomptes de « Comment vérifier ce fichier ».
12. Une section nouvelle à la fin, « Ce qui a changé à la reprise » : une ligne par changement, avec le test touché.

CE QUE TU NE TOUCHES PAS :
- Les sept fourchettes, les sens attendus, la classe de chaque test : aucun test ne change de classe.
- La phrase de tête « Sous cinq, selon la lecture » : ses chiffres en repères chiffrés ne changent pas, même si `SOU-C4a` entre. Tu n'arrondis pas vers cinq et tu ne dis toujours pas quelle lecture vaut : c'est Raphaël.
- Les conventions M1 à M10, sauf la définition de la séquence dans M8.
- La section « Écartés, et pourquoi ».
- Tu ne lances aucune simulation, tu ne réponds à aucun point « À VALIDER PAR RAPHAËL », tu n'écris dans aucun autre fichier.
- Si une réponse de la spécification te paraît rendre un test incalculable, tu ne la corriges pas : tu le sors du compte, tu le dis en tête, et tu nommes la règle.

Termine par ton rapport habituel (FAIT, FICHIERS, COMMENT VÉRIFIER, À VALIDER PAR RAPHAËL, CE QUI RESTE), avec le compte avant et après la reprise.

### design-equilibrage

### Reprise après relecture

FAIT : reprise unique de la liste des tests, ajustée à la spécification reprise. Compte : 22 tests avant, 23 après (établis 5 et 5, fragiles 2 et 2, sens sourcé 8 et 9, sens sans source 3 et 3, exécution 4 et 4). `SOU-C4a` entre, sous deux conditions. Aucune fourchette, aucun sens, aucune classe ne bouge ; aucune simulation.

FICHIERS :
- /home/user/jeu-gestion-foot/specs/equilibrage/01-tests-decidables-etapes-1-2.md
- /home/user/jeu-gestion-foot/memoire/seances/2026-12-10-tests-et-spec-etapes-1-2/design-equilibrage.md

COMMENT VÉRIFIER : lire la section finale « Ce qui a changé à la reprise » (21 lignes), puis « Le compte ». Tableau récapitulatif : 5 `ETA`, 2 `FRA`, 9 `SOU`, 3 `NSO`, 4 `EXE`. Le mot `type` n'est plus dans aucune formule.

À VALIDER PAR RAPHAËL :
- La lecture du compte : inchangée en repères chiffrés (sous cinq, selon la lecture).
- « Entre les lignes » dans `SOU-C4a` : entre les hauteurs moyennes des deux lignes (ma définition, sans chiffre).
- Le poids de `SOU-C4a` : la consigne raccourcit la bande où l'on compte ; une part de l'écart est acquise par construction.
- Points 20, 21, 22 et règle R57 de la spécification : effets dans le tableau des réponses.
- Borne de la passe longue : la relance « longue » de S14 mesure 31,4 m, sous les 32 m.

CE QUI RESTE :
- Cinq des 23 tests attendent la Technique : `SOU-C4a` (demande 12), les quatre `EXE` (demande 13). Sans elles : 18.
- Mes choix : « passe réussie » ne lit pas `controle` (rien ne change en cas de repli ; écart vers le haut au plus, taille inconnue) ; un tir `sans_suite` compte comme un tir, sauf dans `FRA1`.
- Contrôlé dans les règles : pas de duel aérien sous 32 m (refait : 32,1) ; 31,4 m en S14 (refait) ; S13 non refait. Premier lot : `NSO-C8` risque le rouge, `SOU-C6a` et `SOU-C4b` incertains.
- Signalé, non touché : R74 met le gardien provisoire « hors des tests », alors que ses passes comptent et que le point 22 s'appuie dessus ; `gardien` a deux formes (en-tête, joueur) ; en cas de repli, 7 tests perdus au lieu de 6.
- `specs/modele-de-donnees.md` non touché. Mémoire : non consultée.

### Retouche après le contrôle de la Qualité

FAIT : fiche `EXE-F3` corrigée : mesure sourcée (sources minces), sens non sourcé, tenant à la définition du réglage ; le sens sourcé de F3 est la moitié écartée. Classe inchangée : ni tableau ni compte touchés.

FICHIERS :
- /home/user/jeu-gestion-foot/specs/equilibrage/01-tests-decidables-etapes-1-2.md (lignes 517, 518 ; note de retouche en fin de fichier)
- /home/user/jeu-gestion-foot/memoire/seances/2026-12-10-tests-et-spec-etapes-1-2/design-equilibrage.md

COMMENT VÉRIFIER : lire la fiche `EXE-F3`, puis la fiche tactique, F3, ligne « Sens ».

À VALIDER PAR RAPHAËL : rien de nouveau.

CE QUI RESTE :
- Comptes Qualité : la tête dit 23, 18, sept, quatre sur trois, deux. Aucun nombre ne diffère ; « trois peu parlants » n'y est pas écrit : mêmes tests écartés comme « fragiles » et « sans les fautes ».
- `SOU-C1` cite encore R74 : à relire après sa retouche.

### design-tactique

### Reprise après relecture

FAIT : reprise unique de la spécification des étapes 1 et 2. P1 à P15 et T1 à T6 ont chacun une réponse écrite dans la règle concernée ; les 39 situations ont leurs coordonnées et leurs calculs, trois sont nouvelles (S40 à S42) ; la section finale « Réponses à la relecture technique » dit tout, point par point.

FICHIERS :
- /home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md
- /home/user/jeu-gestion-foot/memoire/seances/2026-12-10-tests-et-spec-etapes-1-2/design-tactique.md

COMMENT VÉRIFIER : lire la section finale (trois tableaux), puis « Mise en place détaillée des situations ». À refaire à la machine : S02 (48 m), S12, S13, S14, S18, S19, S22, et l'étape 5 de l'exemple 2 (tirage +0,5, arrêt). Rien n'est lançable.

À VALIDER PAR RAPHAËL : quatre points nouveaux. 20, la ligne du milieu (R90). 21, le freinage des joueurs. 22, le gardien provisoire lit `relance.type`. 23, la convention de repère. Et R57 ajoutée au point 8.

POINTS SANS RÉPONSE : aucun. Trois moyens de vérification attendent la Technique : R22 (demande 12), le calque de R34 (demande 14), R51 (tirages imposés, demande 4).

ÉCART À LA CONSIGNE, à juger par le chef : R8 ne freinait pas (trouvé en recalculant S01 : cible dépassée de 5,7 m). J'ai ajouté un plafond de vitesse, marqué [AV], point 21, alors que la consigne disait « jamais une règle ». S'il est refusé, S01, S10 et S32 sont fausses.

CE QUI CHANGE POUR LES TESTS :
- `tir` peut porter `sans_suite` : `ETA3`, `ETA4`, `FRA1`, `SOU-C9`.
- `sorte` remplace `type` : `NSO-C8`, `NSO-C10`.
- `equipe` est l'équipe du `joueur` ; celle du `defenseur` se déduit de l'issue : `NSO-C10`.
- Le gardien suit `relance.type` : `SOU-C6a`, `SOU-C6b`, `SOU-C6c`, `NSO-C8`.
- `SOU-C4a` calculable si le point 20 et la demande 12 passent.
- Gardien dans l'en-tête (demande 13) : les quatre `EXE`.
- Passeur qui retouche son ballon : `recue` (`ETA2`, `SOU-C6b`).
- `phase` écrit à chaque changement de possession : `EXE-F3`.

CE QUI RESTE :
- Lignes changées parce que le calcul contredisait l'annonce : S12, S13, S14, S18, S19, S20, S35, entre autres (marquées [revue]).
- Pour l'Équilibreur : pas de duel aérien sous 32 m de passe lobée ; « long » ne veut pas dire « lobé » ; la passe en retrait ne bat jamais la temporisation.
- Calculs faits à la main, non recontrôlés ; les moins sûrs : S14, S22, S32 au cran 1.
- `specs/modele-de-donnees.md` n'est plus à jour (non touché). Les valeurs passent de 179 à 183.
- Mémoire : non consultée ; aucun fait de ce rapport n'en vient.

### Retouche après le contrôle de la Qualité

FAIT : les six points de la Qualité sont réglés dans la spécification. Aucune valeur ni aucun numéro changé.
- R6 : « aucun moyen pour Raphaël », en clair ; ligne R6 ajoutée aux « Réponses à la relecture technique ».
- R74 : hors des tests, seulement `arret` et `but` ; ses relances sont des passes comptées.
- R71, R73 : `[AV, point 22]`.
- P2 : paragraphe sous R5. P10 : R18. P13 f : R26, R29. P15 : R54.
- Fin d'une situation : « Conventions communes ».
- Demande 14 : clés `max`, `portee`, `plancher` (point 6 de la Qualité, absent de ta liste).

FICHIERS : /home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md ; /home/user/jeu-gestion-foot/memoire/seances/2026-12-10-tests-et-spec-etapes-1-2/design-tactique.md

COMMENT VÉRIFIER : y chercher « point 22 », « Seule exception », « Fin d'une situation », « aucun moyen que Raphaël ».

À VALIDER PAR RAPHAËL : aucun point nouveau. P2, P10, P15 et la fin d'une situation sont des choix de construction, non tranchés par le doc.

CE QUI RESTE : R6 attend une demande nouvelle à la Technique, non ajoutée. `SOU-C1`, `EXE-F3` : à aligner par `design-equilibrage`. Mémoire non consultée.

### design-technique

### Après la reprise

FAIT : `specs/modele-de-donnees.md` dit maintenant la même chose que la spécification reprise. Le paragraphe « Après la reprise » est ajouté à ma note, en tête de la spécification. Verdict : à préciser, de peu.

FICHIERS :
- /home/user/jeu-gestion-foot/specs/modele-de-donnees.md
- /home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md (note en tête seulement, aucune règle retouchée)
- /home/user/jeu-gestion-foot/memoire/seances/2026-12-10-tests-et-spec-etapes-1-2/design-technique.md

COMMENT VÉRIFIER : dans la spécification, chercher « APRÈS LA REPRISE » : un tableau de 21 lignes (11 « levé », 10 « levé sous réserve », aucun « non levé »), puis le verdict. Dans le modèle, section 10 : quatre contrôles à la lecture (183 valeurs ; `tir.` : 22 ; `sorte` et `vise_but` en 6.4). Rien n'est lançable.

À VALIDER PAR RAPHAËL : rien de nouveau de ma part. Le modèle marque les quatre points ajoutés par l'auteur (20 à 23).

CE QUI RESTE :
- Quatre phrases de `design-tactique` : le tireur du coup d'envoi au pas 0 (R65) ; la ligne `phase` en fin de période (R18 contre R66) ; le motif après R26 ; le pas d'écriture d'un tir qui ne coupe jamais le plan du but (R54). Plus les noms des trois clés de `carte_de_valeur`.
- Technique : le plan 0.3 ne porte aucune des demandes 12 à 17 ; `gardien` aurait deux types (oui ou non dans l'équipe, numéro dans l'en-tête).
- Équilibreur : `NSO-C8` et `NSO-C10` lisaient `type` ; `tir` a quatre issues. Liste des tests non relue.
- Limite de ma relecture : exemples 1 et 2 et 13 situations sur 42 refaits, justes ; 29 lues sans recalcul, dont S14, S22, S32.
- Le freinage de R8 est une règle ajoutée par l'auteur hors de mes points : complète, non jugée.
- Écart à la consigne : le tableau fait 21 lignes, plus que « quinze lignes » ; le texte autour en fait sept.
- Mémoire : non consultée.

## 2026-12-11 : ballon naturel

### design-technique

**À FAIRE D'ABORD : je n'ai pas pu lancer le programme.** Commande, depuis la racine : `python3 specs/moteur-de-match/calculs/ballon.py`. Attendu : « RÉSULTAT : aucun écart », puis le bloc « VALEURS À REPORTER ». Tous mes nombres sont des estimations à la main.

FAIT : spécification reprise, codable. R12, R52, R67 récrites ; R5, R9, R11, R50, R63, R64, R66 précisées ; R91 à R96 nouvelles.

VALEURS : `ballon.frottement` retiré ; `ballon.roulement_base` 0,4, `ballon.roulement_par_vitesse` 0,17, `ballon.air` 0,009 ; `passe.vitesse_arrivee` 12 → 9 ; `hors_terrain.marge` 6 m, `hors_terrain.profondeur_filet` 2 m ; `engagement.rayon_rond` 9,15 m. 191 valeurs.

SITUATIONS QUI CHANGENT : S02 (36 m au lieu de 48), S03, S11, S22 (interception peut-être perdue : à confirmer), S23, S24, S25, S26, S27, exemple 1. Inchangés : S16, S17, S42, exemple 2 (le vol du tir n'est pas touché). Toutes les empreintes changent.

CODE : roulement pas par pas ; frappe par recherche en trente tours ; ballon mort qui roule jusqu'à la limite ou au filet, sans toucher personne ; tireur qui sort, ramasse, porte, pose ; renvoi du gardien après un but ; coup d'envoi conditionné ; la Décision lit le lieu de la remise, plus la position du ballon. Des tests rougiront (S02, ballon mort immobile).
VISIONNEUSE : dessiner 6 m d'abords et les filets ; panneau « Mi-temps » sans glissement.

FICHIERS : `/home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md`, `/home/user/jeu-gestion-foot/specs/modele-de-donnees.md`, `/home/user/jeu-gestion-foot/specs/moteur-de-match/calculs/ballon.py`.

À VALIDER PAR RAPHAËL (points 30 à 35) :
- le ballon freine fort quand il va vite, doucement à la fin ; pas d'air sur les ballons en l'air pour l'instant ;
- la passe arrive à 9 m/s au lieu de 12 ;
- le ballon sorti s'arrête au plus à 6 m ; filet de 2 m ;
- le tireur va chercher le ballon (touche : 8 à 10 s au lieu de 5) ; après un but, le gardien le renvoie au centre ;
- engagement quand chacun est dans son camp, replacement au trot : 12 à 18 s après le but ;
- mi-temps : un panneau.

CE QUI RESTE : reporter les valeurs du programme ; S22 à replacer par `design-tactique` ; sauts de 1 à 3 m après arrêt du gardien, contre ou contrôle raté, hors mission.

## 2026-12-11 : etape 1 tache 1 5a

### design-equilibrage

FAIT : `specs/equilibrage/seuils.md` écrit : 20 lignes, dix colonnes (`sens`, `paquets` à la fin). Aucun seuil de buts.

SEUILS
- Six fourchettes, identiques à la fiche statistiques (section 5), `etape` 2 (affichées, comptées à l'étape 2) : `ETA1` 850 à 950 passes ; `ETA2` 77 à 86 % ; `ETA3` 23 à 28 tirs ; `ETA4` 2.5 à 3.4 ; `FRA1` 35 à 41 % ; `FRA2` 7.5 à 8.5.
- Quatorze tests de sens, `etape` 1, « premier puis second », `10 sur 10` : neuf `SOU`, `NSO-C2`, quatre `EXE` (fiche tactique).

WILSON : fourchettes NON élargies (M2 validée). Marge écrite à côté : ±0.09 point (`ETA2`), ±0.04 (`ETA4`), ±0.6 (`FRA1`). Inapplicable à `ETA1`, `ETA3`, `FRA2`.

NON MESURÉ À L'ÉTAPE 1 : `ETA5`, `NSO-C8`, `NSO-C10` (sans ligne) ; les 20 lignes tant que Mesures ignore leurs noms.

CONSTATÉ : graines 1 à 3 : 949 à 1 022 passes, 48 à 56 % réussies, 159 à 174 tirs, 0 à 2 centres. `./simu lot --matchs 2` s'arrête : « 10 colonnes, il en faut 8 », attendu jusqu'à 1.5b. `sorties/` vidé, `match-42` compris.

QUESTIONS POUR `tech-outils`
1. Comment l'outil connaît-il l'étape courante ?
2. Pourcentages de 0 à 100 : multiplicateur possible ?
3. `FRA2` : écart autour de 50, pas de la moyenne.
4. Moyennes en rapport de deux totaux, noms de grandeurs : d'accord ?
5. Qui écrit les douze scénarios et quatre tactiques manquants (`base-442-large`, `-etroit`, deux « tirs de loin » purs) ?

À VALIDER PAR RAPHAËL : élargir ou non par Wilson ; borne de 32 mètres ; lignes de l'étape 2 dès maintenant.

CE QUI RESTE : la liste des tests recopie encore les fourchettes.

## 2026-12-11 : etape 2 tache 2 0a

### design-technique

PROGRAMME NON LANCÉ, À LANCER PAR LE CEO : `python3 specs/moteur-de-match/calculs/defense.py` (depuis la racine). Je n'ai aucun outil d'exécution ; aucun « exemple affiché » n'a été lancé non plus.

FAIT : T1 à T13 répondus sous leurs règles (R75, R76, R79, R80 à R86, R87) ; mise en place de `s31-force`, `s33-force`, `s34-force`, `s34-force-surface` ; `defense.py` écrit ; R68 précisée pour la tâche 2.1b. Note de relecture en tête de la spécification.

FICHIERS :
- /home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md
- /home/user/jeu-gestion-foot/specs/moteur-de-match/calculs/defense.py

COMMENT VÉRIFIER : lancer le programme. Dernière ligne attendue : « RÉSULTAT : aucun écart », précédée du bloc « VALEURS À REPORTER » (S32, S34, S35, S25, S27, pas de pose). Me renvoyer toute ligne ÉCART. Lire ensuite la section « Étape 2 : situations forcées et situations revues ».

À SAVOIR :
- S32 était calculée avec un pas de retard sur le porteur ; le moteur déplace le joueur avant la décision (constaté sur S08). Recalculée, anciens nombres dépassés.
- S29 est fragile : chance estimée 0,693 contre un seuil de 0,70 (calcul à la main). Proposition : B4 `tacle` 40.
- S35 repose sur une égalité exacte à 1,5 m.
- Le CTO dit A de 1 à 5, R80 de −1 à +1 : le geste porte un cran, cran = 3 + 2 × A.
- Demandes nouvelles à la Technique (2.1) : tirages imposés d'un duel, fin du statut `deplace` au premier duel, option du défenseur désigné dans la photo.
- Hors tâche : R57 fait osciller un joueur autour du point de chute d'un lob.

À VALIDER PAR RAPHAËL : points 36 à 39 (rythme de la désignation ; marquage et couverture ; délai par joueur et élimination ; duel de la tête après rebond, hors-jeu).

CE QUI RESTE : reporter les valeurs après lancement ; `specs/modele-de-donnees.md` non mis à jour (écriture limitée à `specs/moteur-de-match/`) ; S14 à remesurer. Rien ne vient de la mémoire utilisateur.

---
Note du CEO : `defense.py` lancé le 2026-12-11, code de sortie 0, 291 lignes, dernière ligne « RÉSULTAT : aucun écart ». Sortie gardée dans `specs/moteur-de-match/calculs/defense-sortie.txt` ; le bloc « VALEURS À REPORTER » recopié tel quel dans la spécification.

### design-technique-retouches

**NON LANCÉ, à lancer par le CEO** (je n'ai aucun outil pour exécuter) : `defense.py` retouché et `chute_lobee.py` nouveau. Les valeurs nouvelles sont déduites à la main de la sortie du 2026-12-11.

FAIT : les trois retouches sont écrites.
1. **S29** : B4 `tacle` 40 dans la mise en place, le bloc des valeurs, « situations revues » et `defense.py`. Chance au plus 0,633 (0,693 − 0,6 × 0,10), marge 0,067. Les quatre valeurs en dur de R21 sont devenues des calculs (27,2 écrit 68 × 4 / 10, pour tomber juste).
2. **R57** : précision du 2026-12-11 sous R57. Tant que le ballon est en l'air, on court au point de chute avec le freinage de R8 ; ballon au sol : inchangé. **S35 « gardien, A10 et B4 »** : A10 et B4 se posent et attendent ; duel au pas 29 (ou 30), ballon en (101 ; 0), à 1,42 m, gardien à 2,00 m (avant : (100,63 ; 0), 1,76 m, 2,37 m). Le reste de S35 ne change pas. `defense.py` joue désormais la règle corrigée.
3. **Modèle de données** : sections 4.7, 5, 5.1 (nouvelle), 6.3 (contrat de l'ordre des lignes, qui n'y était pas), 9, 11.

FICHIERS :
- `/home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md`
- `/home/user/jeu-gestion-foot/specs/moteur-de-match/calculs/defense.py`
- `/home/user/jeu-gestion-foot/specs/moteur-de-match/calculs/chute_lobee.py` (nouveau)
- `/home/user/jeu-gestion-foot/specs/modele-de-donnees.md`

COMMENT VÉRIFIER, depuis la racine du dépôt :
- `python3 specs/moteur-de-match/calculs/defense.py`
- `python3 specs/moteur-de-match/calculs/chute_lobee.py`

Dernière ligne attendue pour chacun : « RÉSULTAT : aucun écart ». Recopier ensuite leurs lignes « À REPORTER » (S29, S35 gardien, dépassement de l'ancienne règle) dans le bloc des valeurs.

À VALIDER PAR RAPHAËL : rien de nouveau. Le freinage vers le point de chute applique sa réponse au point 21 (arrêt net).

CE QUI RESTE :
- Variante non retenue, pour `design-tactique` : ne freiner que si le joueur estime arriver avant le ballon.
- À surveiller en 2.1c : un point de chute recalculé à chaque pas qui bougerait par arrondi.
- Le contrat de l'ordre des lignes reste à reporter au plan technique (`tech-architecte`).

Rien ne vient de la mémoire utilisateur.

---
Note du CEO : les deux programmes lancés le 2026-12-11 : « RÉSULTAT : aucun écart » chacun, 0 ligne ÉCART ; sorties dans `calculs/defense-sortie.txt` et `calculs/chute_lobee-sortie.txt`. Les valeurs déduites à la main (S29 0,633 ; S35 gardien (101 ; 0), 1,42 m, 2,00 m) sont celles qu'affiche le programme.

## 2026-12-11 : etape 2 tache 2 2a

### design-technique

FAIT : j'ai remplacé « 0,27 au plus » par la vraie borne. S29 : 0,291 (désignation du pas 16, porteur vu à 0,46 m). S31 : 0,224 (pas 11, porteur vu à 3,78 m). J'ai calculé les deux à la main à partir de `defense-sortie.txt` ; S29 tombe sur la mesure du code. Dans T12, S26 a maintenant sa propre ligne (« Inchangé jusqu'au coup franc. La suite change »). J'ai aussi corrigé S22 (seul A10 sort), S24 (« lignes inchangées » était faux) et S27, et ajouté à S14 ce que 2.2a2 a mesuré.

FICHIERS :
- /home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md (S29, S31, T12)
- /home/user/jeu-gestion-foot/specs/moteur-de-match/calculs/defense.py (deux contrôles, en-tête)

COMMENT VÉRIFIER : non lancé, à lancer par le CEO : `python3 specs/moteur-de-match/calculs/defense.py > specs/moteur-de-match/calculs/defense-sortie.txt`. On doit voir deux lignes CONFORME, « 0,291 » (pas 16) et « 0,224 » (pas 11), puis « RÉSULTAT : aucun écart ».

À VALIDER PAR RAPHAËL : rien.

CE QUI RESTE : S14, recompter sur 200 graines (Qualité).
---
Note du CEO : lancé, résultat ci-dessous.
RÉSULTAT : aucun écart

## 2026-12-11 : reprises avant 2 2a

### design-technique

**NON LANCÉ, À LANCER PAR LE CEO** (je n'ai aucun outil pour exécuter) :
```
python3 specs/moteur-de-match/calculs/chute_lobee.py
python3 specs/moteur-de-match/calculs/defense.py
```
Les deux doivent finir par « RÉSULTAT : aucun écart ». Un ÉCART me revient. Refaire ensuite les deux fichiers `-sortie.txt`.

FAIT : les sept reprises sont écrites dans la spécification et le modèle de données ; `chute_lobee.py` a une section 4 (ancienne règle, « toujours freiner », variante).

1. Variante sous R57, « proposée le 2026-12-11, en attente de Raphaël » : attendre si temps d'accès de R57 ≤ vol restant (égalité : il attend), sinon attaquer. Choix refait dans trois cas seulement.
   - S35 : inchangée.
   - `R53_Centre`, A9 à 6 m : 1,58 s contre 1,37 s, il attaque, `recue` (calcul à la main).
   - `s14-longue`, `s28` : attendu, non calculé ; contrôle par les empreintes de 2.1b écrit pour 2.1d.
2. « Écart connu » retiré (R68, tableau, note).
3. Trois choix de 2.1 écrits. `defense.py` compte bien l'élimination borne comprise (lu, pas lancé).
4. R51 : part de course du gardien nommée.
5. S39 : erreur de phrase. C'est une manœuvre sur le match 42, pas un fichier.
6. 11,5 s est juste. A10 va se poser en (52,5 ; 9,15), 45,43 m avec freinage : 115 pas, compté à la main. Une ligne de contrôle ajoutée à `defense.py`.
7. Réaction du gardien : `gardien_provisoire.niveau` / 100, soit 0,3 s. Aucun réglage créé.

FICHIERS :
- `/home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md`
- `/home/user/jeu-gestion-foot/specs/modele-de-donnees.md`
- `/home/user/jeu-gestion-foot/specs/moteur-de-match/calculs/chute_lobee.py`
- `/home/user/jeu-gestion-foot/specs/moteur-de-match/calculs/defense.py`

COMMENT VÉRIFIER : lire la note en tête de la spécification (tableau des sept reprises).

À VALIDER PAR RAPHAËL : la question A ou B du CTO. Rien d'autre.

CE QUI RESTE : pour `design-tactique`, une zone étroite près de l'égalité (tableau « de 1 à 10 m » du programme) ; marge possible, non ajoutée. Rien ne vient de la mémoire utilisateur.

---
Note du CEO : les deux programmes lancés le 2026-12-11 : « RÉSULTAT : aucun écart », 0 ligne ÉCART ; sorties refaites. Le calcul confirme la main : centre de `R53_Centre`, A9 à 6 m, variante : contrôle au pas 18 (comme avant 2.1c) ; toujours freiner : aucun contrôle en 40 pas.

## 2026-12-11 : reprises de specification

### design-technique

REPRISES DE SPÉCIFICATION, `design-technique`, 2026-12-11. Rien lancé ni recalculé ; aucun code touché ; nombres mesurés repris du CTO et de la consigne.

1. S14 : FAIT. `longue` : latéral ou milieu axial démarqué, jamais un central (94 et 106 sur 200). Ancien calcul barré ; notes `longue` non recalculées (programme nécessaire). Tableau, mise en place, « Jeu long ».
2. « Cible imposée » : FAIT. Convention ajoutée : seul le déplacement est imposé, le porteur choisit son geste.
3. R91 : FAIT. Arrêt au point où la course touche la limite.
4. Engagement : FAIT. R95 et S27 : 11,5 s ; match 42 : 13,2 s (11,1 à 22,6). R94 : renvoi qui roule 17 m après le centre, à montrer à Raphaël. R68 et tableau des valeurs : `gardien_provisoire.vitesse` non lue.
5. `carte_de_valeur` dans l'en-tête d'un match : OUI (demande 14). La visionneuse n'a que le journal ; une copie des valeurs deviendrait fausse ; l'empreinte ne couvre pas l'en-tête (plan technique). Plan à mettre à jour par la Technique.
6. `seuils.md` : FAIT. Section marquée dépassée (match 42 : 130 tirs) ; aucun seuil touché.

Aussi : note de relecture en tête ; `specs/modele-de-donnees.md` (clés `max`, `portee`, `plancher`).

À signaler : 22,6 s dépasse « 12 à 18 s » ; `seuils.md` appartient à l'Équilibreur, à recompter par lui.

## 2026-12-12 : blocage et joueurs au ballon

### design-technique-blocage

Suite donnée par le CEO : defense.py lancé, « RÉSULTAT : aucun écart ». Positions réelles du pas 6 780 extraites dans `positions-graine-18-pas-6780.txt` (S43 reste à recaler dessus).

Rapport rendu (mot pour mot, hors tableau abrégé) :

**FAIT**
- Le point fixe est démontré par le calcul. B10 : couper 0,272, cadrer 0,255, presser 0,226 au cran 3 ; il coupe, et sa cible est l'endroit où il se trouve déjà. A4 : temporisation −0,0135 ; meilleure autre option (conduite à 45°) −0,0447 ; l'écart (0,0313) dépasse deux fois le bruit (0,0115) : A4 temporise à chaque décision, quelle que soit la graine. Rien ne bouge, donc les placements ne bougent pas non plus.
- Règle retenue : l'usure de la temporisation, écrite sous R45. La note de la temporisation perd `temporisation.usure` × max(0, t − `temporisation.delai_usure`) × 0,1, où t = pas écoulés depuis que le porteur a obtenu le ballon (nouveau champ, précisé sous R31).
- Pourquoi pas une prime à presser : elle ne joue que s'il y a un défenseur désigné ; au cran 1, le rayon de sortie est de 4 m, mais un adversaire à 9 m ferme encore une conduite.
- Pourquoi t compte toute la possession : sinon A4 ferait un pas de côté toutes les six secondes, puis se bloquerait à nouveau.
- Valeurs : `temporisation.usure` 0,01 note par seconde (0 à 0,05 ; 0 éteint la règle) ; `temporisation.delai_usure` 30 pas (28 à 100 ; en dessous de 28, S40 change).
- Critère « porteur bloqué » pour le lot : possession individuelle de plus de 300 pas (30 s), gardien compris ; le lot affiche par match le nombre et la plus longue possession, puis les graines. Cible : 0 sur 1 300. Sans la règle, la graine 18 doit sortir.
- Ce que Raphaël verra : le porteur coincé devant son but garde le ballon cinq à huit secondes, le défenseur planté sur sa ligne de passe, puis il repart balle au pied.
- R61, R75 et R76 non modifiées ; note sous R76.

**FICHIERS** : 01-etapes-1-2.md (note en tête ; R31 ; R45 ; R76 ; S43 ; deux réglages ; point 41) ; calculs/defense.py (partie 9 : S43, S40 avec usure) ; modele-de-donnees.md (5.1 « pas où il a obtenu le ballon » ; 4.6 ; tenue).

**VALEURS** : B10 cadrer 0,255, couper 0,2721, presser 0,226. A4 : passe au sol vers A9 −0,0663 ; lobée −0,0573 ; conduite vers le but −0,1381 ; conduite v+ −0,0447 ; v− −0,0590 ; temporisation sans usure −0,0135. Bruit max 0,00575, écart 0,0313. Sans usure : aucune sortie sur 27 000 pas. Avec usure : sortie au pas 62 sans bruit (conduite vers (10,66 ; −3,46)), entre 52 et 77 avec bruit. S40 ne change pas.

**À VALIDER PAR RAPHAËL** : point 41 (usure : 3 s sans effet, puis 0,01 par seconde) ; toutes les empreintes changeront.

**CE QUI RESTE** : recaler S43 sur les vraies positions ; graines 8 et 10 non analysées ; suite de B10 non calculée ; passe lobée sans B5 (−0,0130) non vérifiée ; numéro du point 41 à vérifier ; section 4 du modèle à 42 situations ; `s43.json` à écrire au code.

### design-technique-joueurs-au-ballon

Suite donnée par le CEO : joueurs_au_ballon.py lancé, « RÉSULTAT : aucun écart » ; valeurs reportées dans la proposition, avec une remarque (les 10 adversaires ont leur point après le contact du receveur).

Rapport rendu (points principaux) :
- Proposition : specs/moteur-de-match/propositions/2026-12-12-joueurs-au-ballon.md ; calcul : calculs/joueurs_au_ballon.py.
- Sujet 1, cause : 2.1e cherche le point d'accès jusqu'à l'arrêt du ballon ; après 6 à 9 s, presque tout adversaire peut rejoindre un ballon qui s'arrête.
- Sujet 1, règle (motif `interception`, ballon au sol avec partenaire visé) : candidats classés par pas où le ballon atteint leur point, puis celui qui court déjà, puis distance, puis numéro ; remplacé seulement par un candidat strictement plus tôt ; les autres reprennent la cible de leur Décision. `chasse.k_interception` = 1 (1 à 10 ; 10 = règle d'aujourd'hui). k = 1 sans source chiffrée (principe « un joueur attaque le ballon, les autres tiennent leur place »). Compteurs lisibles dans le journal : adversaires envoyés par passe ; tirs dans les 10 s après une coupe ratée, selon le nombre envoyé.
- Sujet 2, cause : R58 cherche le contact dès le premier segment ; un presseur à moins d'1 m touche à coup sûr, même si la passe part dans son dos. R37 voit toutes les lignes fermées à 0,743 par ce presseur.
- Sujet 2, réalisme : 20,9 % de passes touchées par un adversaire en 0,2 s, contre 3,12 % en 0,4 s (repère R19) : environ 7 fois trop.
- Sujet 2, correction : (a) recommandée, `controle.rayon_surpris` = 0,4 m pendant la réaction d'un joueur surpris depuis la frappe (le visé jamais surpris ; 1,0 m = règle d'aujourd'hui) ; (b) en complément, R37 ne compte plus dans la fermeture un adversaire au niveau du ballon ou derrière (à `design-tactique`) ; (c) chance de contre tirée, en réserve.
- À VALIDER PAR RAPHAËL : un seul défenseur part sur une passe et le bloc garde sa forme ; un joueur collé au passeur ne coupe plus que la passe jouée dans ses jambes.
- Ordre proposé : compteurs sur main ; règle testée à k = 10 (empreinte identique) ; puis k = 1.
- Signalé : R55 (tir contré) peut avoir le même défaut ; R76 « presser » colle le presseur à 0,77 m (à `design-tactique`).

### design-technique-report-spec

Suite donnée par le CEO : joueurs_au_ballon.py et defense.py lancés, « RÉSULTAT : aucun écart » ; k = 1 marqué « choisi par Raphaël le 2026-12-12 » ; commité sur `etape-2-2-spec`.

Rapport rendu (points principaux) :
- Sujet 1 reporté sous R57 : règle, filtre « avant le receveur » (abscisse sur la trajectoire, pas le u des Notations), k, 7 tests, 3 compteurs. Option (a) sous R58 (`controle.rayon_surpris` = 0,4 m, 3 tests, 1 compteur). (b) laissée à design-tactique. Points 42 et 43 pour Raphaël.
- joueurs_au_ballon.py, section 1 : sans filtre k = 1 → B4, k = 2 → B4, B5 ; A10 au plus tard au pas 17 ; avec filtre, personne ; variante 1b (B8, B9 rapprochés) : k = 1 → B8, k = 2 → B8, B9.
- defense.py, partie 10 (positions réelles du pas 6 780) : seul B10 a A4 dans son rayon ; B10 cadrer 0,255, couper 0,2789 (X = A10), presser 0,2134 ; A4 pression 0, temporisation −0,0072, meilleure autre (passe au sol vers A5) −0,0199, e = 0,0127 > 2 × bruit = 0,010 ; sortie avec usure au pas 47 de la possession (37 à 57 selon la graine) ; graine 18 rejouée : vers le pas 6 821 (6 811 à 6 831) si le match est identique jusque-là.
- modele-de-donnees.md 4.6 : 194 valeurs (196 avec `temporisation.*`).
- CE QUI RESTE : vérifier dans la trame si le partenaire X de la coupe de B10 est A10 (R76) ou A11 (code) ; marge mince (e − 2 × bruit = 0,0027) ; moyen d'éteindre le filtre pour la non-régression laissé à la Technique ; trois lectures à confirmer par le CTO (filtre refait à chaque pas, coureur qui s'arrête ; visé encore en réaction sans point = pas de filtre ; gardien compté parmi les partenaires dans la partie 10).

## 2026-12-12 : etape 2 tache 2 1e

### design-tactique

AVIS 2.1e : crédible. Au football, on apprend au receveur à « venir au ballon » : il va au-devant de la passe pour raccourcir son trajet et passer devant le défenseur qui veut la couper. Le receveur qui reste planté au point visé, c'est le défaut qu'on corrige chez les débutants. Prendre le premier point où il arrive à temps, c'est exactement « aller au-devant ». Attendre seulement quand il a de l'avance (ballon lent, ballon arrêté, joueur déjà près de la trajectoire) est juste aussi. Une réserve, sans urgence : un vrai receveur ajuste ses derniers appuis, il ne traverse pas le ballon à pleine vitesse. Ici, c'est le contact à `controle.rayon` qui stoppe la course. À regarder sur la trame de la minute 0:12 du match 42 : il ne doit pas ressortir lancé loin derrière le point.

AUTRE OPTION À POSER OU NON : non, pas maintenant. Comme règle par défaut, elle est moins crédible et offrirait trop d'interceptions à l'adversaire. En revanche, « venir au ballon » contre « attendre la passe » ferait une bonne consigne individuelle ou d'équipe à l'étape 4. Elle aurait un vrai mécanisme derrière : le choix entre le premier point d'accès et le point visé. Elle reviendra avec l'éditeur tactique. Je n'ai pas touché au point 40.

COUVERTURE : écrit, je suis d'accord avec le CTO. La phrase est sous R79, dans `specs/moteur-de-match/01-etapes-1-2.md`, juste avant le bloc « Précisions du 2026-12-11 pour R77, R78 et R79 », marquée « (design-tactique, 2026-12-12, à coder dans une petite tâche avant 2.3a) ». Elle dit que le joueur que R57 envoie au ballon est exclu, en lisant son motif dans l'état du pas comme pour la désignation de R75. On prend le plus proche de T0 parmi les autres joueurs. Sans cela, la Physique remplace la cible de ce joueur, et personne ne couvre.

FAIT : avis donné sur 2.1e et le point 40 ; précision de couverture écrite sous R79.
FICHIERS : /home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md (une précision ajoutée sous R79)
COMMENT VÉRIFIER : chercher « design-tactique, 2026-12-12 » dans ce fichier : la phrase doit apparaître juste sous R79. Une fois codé, dans S38, un joueur parti vers le ballon ne doit jamais porter le motif `couverture`.
À VALIDER PAR RAPHAËL : rien de nouveau. « Venir au ballon » contre « attendre » pourra devenir une consigne à l'étape 4.
CE QUI RESTE : rien dans le périmètre demandé.

### design-technique

Suite donnée par le CEO : course_sol.py lancé, 1 écart d'arrondi (S22 u = 60,80 écrit, 60,81 calculé), corrigé dans le script et la spec (et 0,65 → 0,64 m), puis « RÉSULTAT : aucun écart ». defense.py et chute_lobee.py : aucun écart.

Rapport rendu (mot pour mot) :

**Je n'ai pas pu lancer le calcul : à toi de lancer `python3 specs/moteur-de-match/calculs/course_sol.py` depuis la racine du dépôt.** Il doit finir par « RÉSULTAT : aucun écart ». Les valeurs attendues ont été calculées à la main, pas à pas. Les plus fragiles sont les courses de B11 vers le pas 11 et de A9 vers le pas 15. S'il y a un écart, renvoie-moi la sortie.

FAIT :
- La variante 2.1e est écrite sous R57, au format de 2.1d, avec 11 tests listés pour le développeur.
- Le « temps lancé » rejoue la règle de course R8 sur une copie du joueur, avec sa vitesse du moment. Il sert à chercher le point d'accès au sol et à choisir entre attendre et attaquer, avec `chasse.marge_attente` = 0,1 s.
- Le ballon à l'arrêt se court avec freinage.
- Je recommande la même estimation pour le ballon en l'air de 2.1d. S35 ne change pas. Il faut constater au moteur `s28`, `s14-courte` et `s14-longue` : si A10 attend dans `s14-longue`, on s'arrête.
- Le nouveau calcul en cas de retard : le diagnostic ne le justifie pas, ses 77 retards venant de l'estimation, que le temps lancé corrige à la source. Je le garde comme filet, avec ce déclencheur : « le temps lancé en attaque vers le point dépasse les pas restants du ballon ». Il ne se déclenche dans aucun des quatre cas. Le lot de 100 matchs comptera ses déclenchements ; s'il n'y en a aucun, on peut le retirer.
- Reports du CTO faits : T12 (S04 et S28 « empreinte change, constat inchangé », A10 marque B4 ; S24 touche au pas 78), et les trois choix de 2.2b sous R78. Note de relecture en tête de la spec.

FICHIERS :
- `/home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md` : note en tête, R8, R57 (variante 2.1e), R78, T12, tableau des valeurs, point 40.
- `/home/user/jeu-gestion-foot/specs/modele-de-donnees.md` : section 5 et 5.1.
- `/home/user/jeu-gestion-foot/specs/moteur-de-match/calculs/course_sol.py` (nouveau).

VALEURS ATTENDUES DU CALCUL (bloc « à confirmer par le CEO » dans la spec) :
- **B11, pas 124 (reconstruit)** : départ arrêté 1,396 s ; lancé 0,8 s vers l'ancien point. Avec l'ancienne règle, il est à 2,38 m quand le ballon passe (le diagnostic disait 2,43), sans contact. Avec 2.1e : point au pas 11, 2,83 m plus tôt, lancé 1,1 s ; il **attaque** et touche le ballon au pas 11, à 0,63 m.
- **A9, pas 1474 (reconstruit)** : départ arrêté 0,92 s ; lancé 1,8 s, ce qui retrouve les 1,80 s du diagnostic. Avec l'ancienne règle, il est à 3,00 m, sans contact. Avec 2.1e : point au pas 15, lancé 1,4 s en attaque et 1,3 s en attente ; il **attend** et touche le ballon au pas 15, à 0,38 m.
- **S22** : le point passe de u = 61,97 au pas 9 à u = 60,80 au pas 8. Il attaque, touche le ballon à 0,65 m, ballon à 11,83 m/s, chance du contrôle toujours 0,70.
- **S23** : même point, même course, contact au pas 4, A10 en u = 59,95. Il attend, et les ratés ne changent pas.
- **Exemple 3** : 2,10 s et 1,50 s au lieu de 2,15 s et 1,56 s.
- **Marge** : à 0, S22 attendrait alors qu'il arrive au même pas que le ballon. À 0,3 s, A9 n'attendrait plus. Je propose donc 0,1 s.

Ce que deviennent les situations : S22 change d'empreinte, son constat ne change pas. S23 est identique jusqu'au contact ; après un contrôle raté, la suite peut glisser d'un pas, à cause du freinage vers le ballon arrêté. T12 a une ligne ajoutée pour les deux.

À VALIDER PAR RAPHAËL (point 40) :
- Le point d'accès est le premier où le joueur arrive à temps. Avec une estimation juste, il y arrive donc le plus souvent pile à temps : il **attaque**, et ne dépasse plus le ballon. Il n'attend que s'il est déjà près de la trajectoire avec de l'avance : ballon lent, ballon arrêté, cas A9.
- Raphaël verra donc rarement le receveur « ralentir et attendre ». La phrase du CTO pour COMMENT VÉRIFIER (étape 2) doit devenir : « à 0:12, B11 coupe la trajectoire plus tôt et prend le ballon ».
- Autre option, qui est une nouvelle règle de jeu à demander à `design-tactique` : le receveur attend au point où la passe lui est adressée.

CE QUI RESTE :
- Lancer `course_sol.py`, puis la relecture par `design-tactique`.
- Le code (2.1e, étape 2).
- Adapter `diagnostic_passes_sol.py` : il reconstruit le point avec l'ancienne formule et classerait mal les causes A et B après 2.1e. C'est à la Technique de choisir.
- Signalé, pas corrigé : l'exemple 3 compte encore l'ancien ballon (1,17 s au lieu de 1,35 s).
- Dans le tableau de S22, « vers 11,5 mètres » est à passer à 10,8 m une fois la variante codée.
- Comme demandé, je n'ai touché ni à la cause C ni aux passes coupées à la frappe.
- Je n'ai utilisé aucune information de la mémoire.

### design-technique-retouche

Suite donnée par le CEO : course_sol.py lancé, « RÉSULTAT : aucun écart » (A9 reste au pas 15) ; valeurs des cas 6 et 7 recopiées dans la spec. Relecture de design-tactique non relancée : la retouche ne change que l'estimation (élan) et le test de contact, pas le comportement tactique déjà relu.

Rapport rendu (points principaux) :

FAIT : la variante 2.1e de R57 est retouchée selon la consigne du CTO, et le programme de calcul est mis à jour avec deux cas nouveaux (n = 0 avec élan, copie qui tourne à 1,01 m). Les quatre écarts signalés sont corrigés : test 8, ligne « Marge » de S22, compte des réglages, et le nombre de pas N d'un vol.
- Défaut 1 : on regarde où est la copie au pas k, quand le ballon arrive en Q_k. Le temps en attente (n_attente) compte la copie avec freinage à `controle.rayon` de Q à chaque pas, de n jusqu'à k.
- Défaut 2 : un point est accepté si la copie sans freinage a, au pas k, le contact de R58 (même segment du ballon, même position de fin de pas), ou si la copie avec freinage y est. Celle-ci ne peut pas tourner autour du point : elle se pose. Cohérent avec R58. Écarté : « distance au segment parcouru par la copie ».
- Le choix a maintenant trois cas : il attend s'il a l'avance avec la marge, sinon il attaque si la copie sans freinage est là au pas k, sinon il attend.
- Le filet rejoue la course choisie, avec pour cible zéro déclenchement.
- La prévision « attaque le plus souvent » est retirée, sans nouvelle proportion.

FICHIERS : specs/moteur-de-match/01-etapes-1-2.md (note en tête ; sous R57 « Retouche du 2026-12-12 » ; tests 8 et 12 à 15 ; compte 192 ; point 40) ; calculs/course_sol.py ; specs/modele-de-donnees.md (4.6 : 192 valeurs, domaine `chasse` à 2 ; 5.1 : « début du segment du ballon avant son point d'accès »).

À VALIDER PAR RAPHAËL : un défenseur qui presse près de la trajectoire ne s'arrête plus à côté du ballon, emporté par son élan ; troisième cas du choix (rare) : un joueur qui ne peut être là qu'en freinant, sans avance, attend ; la minute 0:12 du match 42 n'existe plus.

CE QUI RESTE : durée du lot à `tech-performance` après la retouche ; exemple 3 (ancien ballon) ; alerte SOU-C4a pour `qualite-simulation`.

## 2026-12-13 : anticiper la passe

### design-tactique

### Tour 1

1. RÈGLE (source, fiabilité) : R104 (lire une passe et partir avant la frappe) et R105 (anticipation juste ou fausse), écrites après R103 dans `specs/moteur-de-match/01-etapes-1-2.md`. Source : fiche `recherche/tactique/07`. Établi : les meilleurs se trompent moins (H1, H2, H6). Probable : les signes (H3, un seul défenseur cité). Mesuré seulement 80 à 160 ms avant la frappe. Sans source : seuil, bruit de lecture, intuition, coût. Les 0,7 s de réaction ne sont pas touchées. Rien n'est codé, rien n'a été lancé.
2. PASSE ÉVIDENTE : le moteur n'a ni tête ni pied d'appui, et le porteur décide et frappe au même pas ; le défenseur lit donc, un pas (0,1 s) avant le prochain pas de décision du porteur (R31), les notes sans bruit du porteur, brouillées par son propre bruit : ± `lecture.bruit` × (1 − anticipation/100) par note. La passe au sol est « évidente » si elle est lue en tête avec au moins `lecture.ecart_evident` (0,02) d'avance sur toute autre option ; « un seul partenaire libre » en est le cas net, sans règle à part. Bon défenseur : bruit nul à 100, ± 0,01 à 50, ± 0,02 à 0.
3. INTUITION : la passe est lue en tête mais sous le seuil ; le défenseur part quand même si un tirage est sous `lecture.chance_intuition` (0,05). Tirages dans le flux `decision` (bruit de lecture, de même nature que R48), ordre de R3 ; seuls les candidats tirent.
4. QUI ET QUAND : candidat = joueur de champ pour qui le retard de 2.2f vérifie 0 < e ≤ sa réaction (trop tard en réagissant, à temps en partant tout de suite : marqueur du receveur, joueur proche de la ligne) ; un seul par équipe et par lecture ; jamais le défenseur désigné, ni, près de la surface, le couvreur et les fermeurs. Il part vers son point de coupe, motif `anticipation` ; si la passe vient, sa réaction est nulle pour cette passe (comme le receveur de 2.2h), puis R57, R58 et R59 décident s'il a le ballon.
5. ERREUR ET COÛT : si aucune passe au sol vers ce receveur ne part, il garde sa cible pendant son temps de réaction (7 pas à 50), hors désignation, couverture et marquage, puis revient à l'allure de R28 : place vide environ deux secondes, adversaire direct libre. Aucune valeur nouvelle, aucun malus tiré. Coût sans source (fiche 07, question 3). Limite dite telle quelle : dans S56, à trois joueurs, ce coût se voit peu ; il se juge en match.
6. INTERACTIONS : R37 et 2.2f non retouchées, réemployées (retard, trajectoire) : le passeur ne voit pas le départ (2 cm en un pas, il lit des positions, pas des intentions) et passe quand même ; à sa décision suivante il lit le défenseur déplacé. R57 et 2.2e inchangées, sauf « reste de réaction nul » pour l'anticipation juste ; 2.2g : manque = 0 ; R75 à R79 et R97 à R103 : exclusions et ordre écrits règle par règle. Aucun réglage tactique nouveau, même règle pour les deux équipes.
7. SITUATIONS : S55 `anticipation-passe` (passe de 19,21 m, B5 à 5 m sur le côté du receveur : note de la passe 0,0653 contre 0,0402 pour la conduite, avance 0,0251 ; B5 en retard de 0,476 s en réagissant, en avance de 0,224 s en partant ; il part sur environ 14 graines sur 20 à 50 d'anticipation, 20 sur 20 à 90 ; motif `anticipation` au pas 1, passe au pas 2). S56 `anticipation-ratee` (B5 à 3,08 m, passe 0,0381 sous la conduite 0,0402 : A7 conduit ; B5 à 0 d'anticipation part sur 5 à 10 graines sur cent, à tort ; variante `fort` à 100 : jamais). Nombres faits à la main, les comptes de graines sont approchés (deux options comptées) : à confirmer par un programme.
8. VALEURS À VALIDER PAR RAPHAËL : points 64 à 70, à la suite du 63 : (64) ce qu'est une passe évidente et le seuil 0,02 ; (65) départ 0,1 s avant ; (66) bruit de lecture 0,02 ; (67) intuition une fois sur vingt, et départ systématique sur passe évidente ; (68) qui peut anticiper, un seul à la fois, dernier défenseur compris ; (69) coût = un temps de réaction (autres choix : correction immédiate, ou élimination d'une seconde) ; (70) le passeur ne change pas sa passe. Le point 64 contient un choix de fond : le défenseur lit les notes du porteur avec ses consignes ; autre choix, une lecture qui les ignore.
9. À FAIRE PAR LA TECHNIQUE : tâche « 2.2i » proposée, après la fiche 2.2g + 2.2h et après l'axe, avant 2.3a-b, en deux commits (lecture et départ en Décision ; anticipation juste en Physique). Besoins : marque « en anticipation » dans l'état, motif `anticipation`, événement de journal `anticipation` (cause, issue), trois valeurs `lecture.*`, notes sans bruit et retard de 2.2f appelables pour un adversaire, moyen d'éteindre la règle, programme `calculs/anticipation.py` pour S55 et S56, coût de calcul à mesurer. Non fait par moi : la relecture technique en tête du fichier, la section « Demandes à la Technique » et la table des événements du journal ne sont pas mises à jour (les demandes sont dans le bloc R104) ; chapitres 6 et 7 du doc non rouverts (la consigne suffisait).
10. FICHIERS : `/home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md` (bloc « Anticiper une passe » avant la section K ; lignes S55 et S56 du tableau des situations ; trois lignes `lecture.*` du tableau des valeurs ; points 64 à 70) ; `/home/user/jeu-gestion-foot/specs/moteur-de-match/principes-etape-2.md` (ligne 8 : « codé (réaction) ; spécifié (anticipation) », et une ligne datée dans « Ajouts ») ; `/home/user/jeu-gestion-foot/memoire/seances/2026-12-13-anticiper-la-passe/design-tactique.md` (ce rapport). Pour vérifier : chercher « R104 » dans le premier fichier et lire le bloc, puis les points 64 à 70.

## 2026-12-13 : board controles sans source

### chef-game-director

POSITION : A comme socle. Le hasard reste, mais seulement dans la précision du geste, pas comme pile ou face. Les coefficients encore sans source sont marqués comme en C. B n'est qu'une vérification après coup et ne bloque rien.

POURQUOI :
1. **Le tirage actuel ne se lit pas.** Dans le jeu, le joueur voit son milieu rater un contrôle et le ballon partir à 2 m dans une direction au hasard. Aucune cause n'apparaît à l'écran, il n'en tire rien et ne peut rien corriger. Le poids de la technique est trop faible : entre un joueur à 0,9 et un joueur à 0,5, l'écart n'est que de 8 points. Sur une saison, recruter un milieu technique ne change presque rien de visible. Ce choix devient du décor. Avec A, chaque raté a une cause qu'on voit : ballon trop rapide, reçu dos au jeu, adversaire collé, passe aérienne. Le joueur qui aime la tactique peut alors s'en servir. « Je relance court au sol, mes milieux reçoivent orientés, on ne perd plus le ballon à la relance » : voilà la conséquence lisible d'une consigne et d'un recrutement.
2. **Le raté doit raconter le football.** Les guides de coaching (fiche 02) décrivent un contrôle lourd qui part dans le sens de la course et déclenche le pressing adverse. Une direction tirée au hasard ne raconte rien. Un contrôle trop long vers l'avant, que l'adversaire vient chiper, donne au contraire une action qu'on revoit et qu'on raconte : « il a pressé sur la touche lourde ». Le hasard garde sa place, mais dans l'écart du geste (le ballon file un peu trop loin, un peu de côté), pas dans la question « réussi ou raté ». Cet écart grandit avec la difficulté et diminue avec la technique. On garde la surprise et l'imprévu, et on supprime l'arbitraire.
3. **Le ping-pong tue la lecture du match.** 43 % de contrôles ratés après une interception et 64 % de passes reçues : les possessions s'enchaînent comme au flipper, et ce chaos est exactement ce que Raphaël a vu. On ne peut lire aucune tactique dans un match où personne ne garde le ballon. Je suppose, sans l'avoir vérifié dans le code, que beaucoup de ces « interceptions » sont des déviations et non des réceptions. A oblige à les distinguer, alors qu'un tirage les met toutes dans la même formule.

RISQUE PRINCIPAL : un modèle trop clément ou trop déterministe. Si une même situation donne toujours le même résultat, le joueur trouve la consigne miracle (tout au sol, tout court), il ne rate plus rien et le match devient stérile. Autre risque : un modèle à six causes qui se croisent, aussi illisible qu'un dé.

CONDITIONS :
- Quatre causes au plus, et chacune doit se voir dans la vue 2D du match : vitesse, hauteur, orientation du corps, pression.
- Le raté prend une forme physique : touche longue dans l'axe de la course, avec une ampleur qui dépend de l'erreur, au lieu de 2 m au hasard.
- Une même passe difficile reçue par un joueur technique et par un joueur faible doit donner, sur une saison, une différence nette dans les pertes de balle.
- Des fiches de test que Raphaël regarde sur son Mac : la même passe à 10 puis à 20 m/s, reçue dos au jeu puis orienté, avec et sans adversaire au contact. Il doit voir le raté apparaître là où un entraîneur l'attendrait.
- Après le match, l'analyste peut dire « contrôle lourd sous pression », en interprétation et non en chiffre, pour respecter la règle « aucune vérité affichée ».

CE QUI ME FERAIT CHANGER D'AVIS : deux faits.
- Une source sérieuse qui montrerait que le taux de contrôle raté varie à peine avec la vitesse, la pression ou la hauteur, c'est-à-dire que c'est surtout du bruit. Le dé deviendrait alors le modèle fidèle.
- Ou bien, dans le test, si moins de 30 % des contrôles ratés sont attribuables à une cause visible quand on revoit l'action, A n'apporte rien de plus que C et je reviens à C, plus simple.

CONFIANCE : forte sur la direction (A, avec le hasard dans le geste). Moyenne sur le nombre de causes à modéliser.

Fichiers lus : /home/user/jeu-gestion-foot/memoire/seances/2026-12-13-board-controles-sans-source/fiche.md, recherches dans /home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md et /home/user/jeu-gestion-foot/recherche/statistiques/04-passes-controles-choix.md. Je n'ai rien tiré de la mémoire utilisateur.

### chef-game-director (Tour 2, lancé sur Opus)

DÉSACCORDS
- **chef-bon-sens** : sa première étape est déjà faite. R58 et 2.2d sont dans main, et le taux de 43 % est mesuré après ces corrections. Les passes touchées dans les 0,4 s sont tombées à 9,9 %, et ce qui reste vient surtout des passes lobées (27,5 %), donc de la passe, pas du contrôle. Son diagnostic « on corrige le mauvais étage » ne vaut plus pour les reprises après interception : 43 % de ratés sur un ballon qui vient d'un adversaire, c'est bien R59 et son malus de −0,25 qui les produisent.
- **chef-avocat-du-diable**, quand il dit que A n'est que C avec davantage de chiffres inventés : c'est vrai pour le poids des causes, faux pour ce que le joueur voit. Avec A, le raté devient une touche lourde dans l'axe de la course, qui déclenche le pressing (D3, D10). C'est un comportement sourcé, visible dans la vue 2D, et il ne demande aucun coefficient. C, lui, garde le ballon posé à 2 m dans une direction au hasard. La différence ne tient pas au nombre de chiffres, elle tient à ce qu'on lit à l'écran.
- **chef-cto** : je refuse d'ajouter cinq états d'un coup. Je maintiens quatre causes au plus, chacune visible à l'écran. La surface de contact se déduit de la hauteur et n'a pas besoin d'être modélisée.

CE QUE JE CONCÈDE
- À **l'avocat**, avec les faits du CEO : le contrôle raté du receveur ne pèse que 13 % des pertes liées aux passes. Le ping-pong que Raphaël a vu vient surtout des 321 passes coupées en route et des passes lobées. Mon argument 3 du tour 1 surestimait le rôle du contrôle. Je lui concède aussi sa critique du critère « plausible face aux passes réussies » : il est circulaire. Le critère d'acceptation doit porter sur le sens des effets, cause par cause, jamais sur un total.
- À **chef-recherche** : le coaching donne le sens d'un effet, pas son ampleur. Chaque coefficient porte donc la mention « sans source » tant que les données ouvertes ne l'ont pas chiffré. Je lui concède aussi qu'il faut aligner les définitions (notre raté contre la perte de balle des fournisseurs) avant toute comparaison.
- À **chef-cto** : le raté physique passe en premier, puisque c'est un petit changement qui ne dépend de rien d'autre.
- À **chef-moneymaker** : B payant est rejeté.

POSITION FINALE
Ma position est maintenue sur la direction, A avec le hasard dans le geste. Elle est modifiée sur la priorité, à cause de la ventilation du CEO (13 %) : le contrôle n'est pas le levier principal du chaos. Pour la fluidité, il faut d'abord trouver pourquoi 35 % des passes n'arrivent pas, et ce travail sort de ce sujet. Je retire aussi ma condition « moins de 30 % de ratés attribuables à une cause visible » comme seul test. Je garde la différence nette entre un joueur technique et un joueur faible : sans elle, recruter un joueur technique ne change rien.

VOTE : A + B gratuit, avec C comme valeur d'attente, dans cet ordre :
1. Raté physique : touche lourde dans l'axe, qui garde une part de la vitesse du ballon. Sur l'écran 2D, Raphaël doit voir le ballon filer devant le receveur, puis un adversaire venir le prendre.
2. En parallèle :
   - la Recherche compte les ratés dans StatsBomb Open Data et le jeu Wyscout de 2019, vérifie leurs licences et écrit la définition commune ;
   - un diagnostic séparé ventile les 454 passes interceptées ou contrées sur 3 graines.
3. R59 est réécrite en quatre causes au plus (vitesse, hauteur, orientation, pression), et le −0,25 est remplacé par un temps de préparation trop court sur un ballon dévié. Chaque valeur est sourcée par les données ouvertes, sinon marquée « sans source ». Raphaël vérifie sur un banc d'essai que le taux de raté monte avec chaque cause, et qu'un joueur technique perd nettement moins de ballons qu'un joueur faible.
4. B payant : non.

Fichiers lus : /home/user/jeu-gestion-foot/memoire/seances/2026-12-13-board-controles-sans-source/fiche.md et /home/user/jeu-gestion-foot/memoire/seances/2026-12-13-board-controles-sans-source/tour-1-assemble.md. Je n'ai rien tiré de la mémoire utilisateur.

## 2026-12-13 : board methode etape 2

### chef-game-director

### Tour 1 : position, sans voir les autres

POSITION : A, avec « protéger l'axe devant le but » en tout premier. C'est ce que B veut obtenir, mais formulé comme un principe à reproduire et non comme « faire baisser les 54 buts ».

POURQUOI :
1. Régler une défense incomplète, c'est régler ce qui sera défait. Chaque principe ajouté (duel au sol, tacle, jeu de tête) déplacera les buts et les tirs. 2.2e l'a montré : une correction au fil de l'eau a créé la passe de 1:27, qu'il a fallu corriger en 2.2h, qui a révélé les 54 buts. La méthode C produit ses propres sous-tâches.
2. Ce que le joueur regardera, c'est une défense qui a tous ses gestes. Tant qu'aucun défenseur ne se place entre le tireur et le but (155 tirs sur 155), le match n'est pas déséquilibré, il lui manque un geste. Ajuster des chiffres dessus ne dit rien du jeu final, et aucun choix tactique (bloc, pressing, marquage) ne sera lisible avant que ces gestes existent.
3. L'œil de Raphaël est le meilleur détecteur du projet (1:27 vient de lui, pas d'un test). A le garde pour ce qu'il fait le mieux, repérer un comportement qu'aucun vrai joueur n'aurait, et renvoie les compteurs à 2.6, là où la règle des 3 cycles les attend.

RISQUE PRINCIPAL : la frontière entre « défaut de logique » et « déséquilibre » est floue. Si elle n'est pas écrite, soit on retombe dans C sous un autre nom, soit on empile cinq principes sur des absurdités qui se masquent, et on arrive en 2.6 avec un match illisible et trois cycles brûlés d'avance. Risque secondaire : Raphaël teste pendant des jours des matchs à 50 buts, et son œil ne sert plus à rien.

CONDITIONS :
- L'axe devant le but passe en premier, avec sa source. La recherche est prête selon la fiche.
- Une définition écrite du défaut de logique, corrigé en route : un spectateur le voit à l'œil, sans compteur, et dit « aucun joueur ne fait ça ». Tout le reste va dans une liste d'anomalies chiffrées, notée et non traitée, qui alimente 2.6.
- Chaque principe est livré avec une scène à regarder (« à telle minute, le défenseur doit se replacer côté but »), jamais avec un chiffre à atteindre.
- Le match 42 est relevé après chaque principe, comme signal seulement.
- Le retard de 0,6 s du marqueur est classé avant de coder : s'il s'agit d'un défenseur qui ne réagit pas à une passe visible, c'est un défaut de logique et il se corrige en route.

CE QUI ME FERAIT CHANGER D'AVIS :
- Vers B : si, une fois l'axe protégé, la majorité des tirs partent encore sans défenseur entre le tireur et le but. La cause serait alors ailleurs, et empiler dessus serait aveugle.
- Vers C : si le CTO montre que les principes restants sont indépendants et ne déplacent pas les chiffres les uns des autres.
- Hors options : si le match reste irregardable après deux principes ajoutés, je demande un arrêt pour diagnostic.

CONFIANCE : moyenne. Forte pour A contre C, moyenne entre A et B, parce que la cause des 54 buts n'est qu'une hypothèse du CTO.

PROPOSITIONS LIBRES :
1. Un test de lisibilité tactique à l'aveugle, ajouté au verdict de fin de prototype.
   - Quoi : même graine, deux réglages opposés (par exemple bloc bas contre pressing haut). Raphaël regarde sans savoir lequel est lequel et doit le dire.
   - Intérêt réel : c'est le pilier du jeu, une tactique que le moteur respecte et que le joueur voit. Aujourd'hui le verdict « 22 agents ou zones » repose sur des tests chiffrés. Un moteur peut tous les passer et rester illisible, et alors les 22 agents ne valent pas leur prix.
   - Coût : une fiche et deux matchs, sans code, si le moteur lit déjà des réglages tactiques à l'étape 2. Je ne le sais pas ; sinon, à placer à la première étape où il les lit.
2. Des scènes à regarder extraites automatiquement.
   - Quoi : pour chaque tâche, un outil sort des événements du match les 5 à 10 instants où le nouveau principe agit, et la fiche de test y renvoie.
   - Intérêt réel : Raphaël vérifie en 5 minutes au lieu de chercher dans 90, et son œil va là où le comportement se joue. Les fiches restent courtes malgré l'empilement des principes.
   - Coût : une tâche de code, une fois (130 000 à 330 000 tokens). Hypothèse : la visionneuse permet déjà d'aller à un instant donné ; je ne l'ai pas vérifié.

Sources lues : fiche.md en entier ; memoire/suivi-des-etapes.md et memoire/questions-tranchees.md par recherche ciblée seulement. Aucun chapitre du doc de conception ouvert.

### Tour 2 : débat et étude des propositions

GAME DIRECTOR, tour 2

Sources lues : la fiche et tour-1-reponses.md en entier (471 lignes). Rien d'autre ouvert, rien tiré de la mémoire. Je n'ai pas vérifié le doc de conception ni le code.

DÉSACCORDS

1. Retard de 0,6 s du marqueur : je quitte le camp CTO / Opérations / Moneymaker et je rejoins la Recherche.
   - Le CTO, les Opérations et le Moneymaker le classent d'avance « défaut de logique ». Ils ont tort de le classer avant le diagnostic : la réaction retenue est de 0,7 s, donc un marqueur qui part 0,6 s après son joueur est dans le réel.
   - Depuis mon angle, raccourcir ce délai est dangereux. Si le défenseur rattrape son retard par des réflexes, la distance de marquage et le placement côté but ne changent plus rien, et ces choix du joueur deviennent du décor.
   - Ma réserve envers la Recherche : un vrai défenseur lit aussi le passeur, pas seulement le départ de son joueur. Si le diagnostic montre que le marqueur ignore une passe visible, c'est un principe d'anticipation à ajouter avec une source, pas un délai à réduire.
   - Donc : diagnostic sans code sur le match 42, on ne touche pas au 0,6 s avant que l'axe soit en place.

2. Point d'arrêt après l'axe : d'accord avec l'Avocat, le CMO et les Opérations sur le contrôle, contre « enchaîner directement ».
   - Sa forme est la fiche de test de l'axe elle-même : Raphaël voit, sur des scènes désignées, des défenseurs se placer entre le tireur et le but. Aucun seuil de buts.
   - Le CTO donne lui-même la raison : un tacle ou un duel ne se vérifie à l'écran que si un défenseur est là.
   - Contre le CMO et les Opérations sur l'étiquette B : « régler la cause des 54 buts » fait du chiffre le critère de passage. Les Opérations l'admettent en écrivant « quel que soit le nombre de buts », ce qui est A avec un point d'arrêt.

3. Fiche 2.2g + 2.2h avant tout nouveau code : d'accord avec la Production, avec une limite.
   - 2.2h est la cause supposée du saut ; l'œil de Raphaël doit passer dessus avant qu'on construise par-dessus.
   - « Rien de neuf » est trop large : la recherche sur l'axe et le diagnostic sans code partent en parallèle. Seul le code attend.

4. Frontière défaut de logique / ajustement chiffré : contre le Moneymaker (le CTO seul) et contre les Opérations (« en cas de doute, en 2.6 »).
   - La phrase est validée une fois par Raphaël. Le CTO classe ensuite au quotidien et note chaque classement dans le suivi.
   - En cas de doute, la scène va dans la fiche suivante de Raphaël, pas en 2.6 : une absurdité visible enterrée jusqu'à 2.6 est le masquage que tout le monde craint.
   - La meilleure formulation est celle de l'Avocat, je l'adopte à la place de la mienne : « un comportement qu'aucun vrai joueur n'aurait, constatable sur un seul match = logique ; un écart de fréquence sur un lot = chiffré ». J'y ajoute le cas du CTO : un principe ajouté qui ne se voit pas à l'écran est un défaut de logique.

Autre désaccord, de fait : Bon Sens et la Recherche chiffrent le relevé de 100 matchs à 8 minutes. Avec la correction du CTO (100 matchs en 1 h 45), c'est faux. Le relevé doit tenir sur le match 42 et 10 à 20 graines, ou attendre P14.

CE QUE JE CONCÈDE

- À la Recherche : le 0,6 s (voir point 1). Ma condition du tour 1 le classait trop vite.
- À la Recherche et à la Production : ma liste de A était une liste de gestes plus un seul principe de placement. Couverture, cadrage vers l'extérieur et tenue de la ligne sont ce que les consignes tactiques feront varier ; sans eux, la défense n'est pas « complète » pour un jeu de tactique. Je n'ai pas vérifié ce que le doc de conception en dit.
- Au Supporter : son match témoin fixe coûte moins que mon extraction automatique et peut commencer tout de suite.
- À l'Avocat : A sans point d'arrêt et sans règle de comptage des cycles reporte le risque sur 2.6 sans le traiter.
- À la Vision : des scènes scriptées tiennent mieux qu'un renvoi à « la minute 1:27 du match 42 », qui se déplace dès qu'une règle change le déroulé de la graine.

POSITION FINALE : A, modifiée sur deux points.
- Le 0,6 s n'est plus un défaut à corriger en route, à cause de l'argument de la Recherche (réaction de 0,7 s, compensation par le placement).
- La fiche de l'axe devient un point d'arrêt explicite, à cause de l'argument de l'Avocat et de la dépendance décrite par le CTO.

VOTE : A, sous cette forme, dans l'ordre.
1. Fiche commune 2.2g + 2.2h par Raphaël ; en parallèle, recherche sur l'axe et diagnostic sans code du match 42.
2. Frontière écrite (formule de l'Avocat) validée par Raphaël ; inventaire des principes fermé (P16).
3. Principe « protéger l'axe et le but », avec sa source.
4. Point d'arrêt : fiche de l'axe validée à l'œil, sans seuil chiffré. Si les tirs partent encore sans défenseur dans le cône, arrêt pour diagnostic avant 2.3.
5. 0,6 s réexaminé seulement à ce moment, avec une source.
6. 2.3, 2.4, 2.5 : un principe, une fiche, une scène, un relevé de signaux noté et jamais visé.
7. Critères du verdict et comptage des 3 cycles écrits avant 2.6.

PROPOSITIONS

- P1 : oui si la liste reste courte (8 lignes au plus) et s'ajoute à la fiche par principe ; c'est l'œil de Raphaël mis en méthode.
- P2 : oui ; match témoin tout de suite, extraction automatique ensuite. Hypothèse non vérifiée : la visionneuse sait aller à un instant donné.
- P3 : oui si c'est le CEO qui écrit la ligne, pas Raphaël ; les ratés d'aujourd'hui ne se recréent pas.
- P4 : oui ; rien à montrer tant que la défense ne défend pas.
- P5 : oui si le critère est « on comprend pourquoi le but est arrivé », pas « c'est joli » ; à fusionner avec P10 dans la fiche du verdict.
- P6 : oui si l'axe garde sa fiche propre (point d'arrêt) et si chaque correction de logique faite en route est signalée dans la fiche suivante.
- P7 : oui, en priorité ; en scènes scriptées qui décrivent un comportement attendu, pas un instant d'un match entier.
- P8 : oui ; le board complet se garde pour le verdict de fin de prototype.
- P9 : oui si c'est le même fichier que P16, pas un second ; il dira aussi sur quoi chaque consigne tactique peut agir.
- P10 : oui, à la première étape où le moteur lit des consignes tactiques (je ne sais pas si c'est le cas à l'étape 2) ; jugement à l'aveugle par Raphaël et mesure de la Vision ensemble.
- P11 : oui, maintenant ; le point d'arrêt de l'axe se juge sur le cône, autant le voir. Outil de diagnostic seulement, hors jeu.
- P12 : oui si c'est noté sans jamais corriger dessus, et dimensionné sur le match 42 plus 10 à 20 graines tant que le lot prend 1 h 45.
- P13 : oui si le CTO confirme un surcoût faible par tâche ; limite à écrire : couper une règle seule ne montre pas les effets combinés.
- P14 : oui, avant 2.6 au plus tard, avec empreinte identique avant et après ; sinon chaque cycle coûte une demi-journée à Raphaël.
- P15 : oui si les critères du verdict incluent ce qui se voit (P5, P10), pas seulement des tests chiffrés ; à valider par Raphaël.
- P16 : oui ; avec couverture, cadrage, tenue de la ligne et compensation, chaque ajout validé par Raphaël et sourcé.
- P17 : oui, sans bloquer le code de l'axe ; ce repère sert à lire les signaux et 2.6, pas à fixer une cible.
- P18 : oui ; hors de mon angle, coût nul.
- P19 : oui, donc rien avant le verdict ; hors de mon angle.

## 2026-12-13 : controles rates

### design-technique

**À LANCER PAR LE CEO, rien n'a été exécuté** : `python3 specs/moteur-de-match/calculs/controle_rate.py` ; attendu « RÉSULTAT : aucun écart », puis reporter les parties 3 à 5 sous R59.
FAIT : R59 récrite sous « Le contrôle raté devient un geste (tâche 2.2g) » : chance de rater q = base × hauteur × vitesse × pression × technique, plus une surprise (réaction de R57 non écoulée) qui remplace le malus 0,25 ; le ballon raté garde 0,3 de sa vitesse, dévié de 30° (jamais plus de 90°), au lieu d'être posé à 2 m.
Sourcé Wyscout (probable) : `controle.rate_base` 0,005 et `controle.facteur_aerien` 5. Sans source : `hausse_vitesse` 0,25, `hausse_pression` 2, `rate_surpris` 0,5, `part_technique` 0,5, `vitesse_gardee` 0,3, `deviation` 30. La longueur Wyscout ne sert pas d'indicateur de vitesse : nos passes au sol arrivent toutes à 9 m/s et Wyscout ne voit aucun effet sous 30 m.
Défaut trouvé en plus : `bornerP` plafonne la réussite à 0,95, donc 5 % de ratés au mieux ; le contrôle n'y passe plus.
À la main (attributs 50) : passe au sol libre 0,05 → 0,005 ; lobée libre 0,17 → 0,031 ; défenseur posé sur la ligne 0,317 → 0,006 ; presseur touché dans les jambes au pas de la frappe 0,438 → 0,508 (un contre, plus une interception).
Définition commune : réception ratée = `controle` raté, nature `reception`, par le visé, premier contact ; champs ajoutés au journal (`vise`, `vitesse`, `hauteur`, `pression`, `surprise`, `chance_rate`, `cause`).
Tests : sens seulement (fonction seule ; U imposé à 0,99 ; graines 1 à 1 000 ; direction du ballon raté) ; banc S44 à S48, cinq lignes ; aucun total.
FICHIERS : `specs/moteur-de-match/01-etapes-1-2.md` (note en tête, sous R59, tableau des valeurs, situations, point 46) ; `specs/moteur-de-match/calculs/controle_rate.py` (nouveau) ; `jeu/donnees/reglages/agents.json` (7 noms retirés, 8 ajoutés : 199) ; `specs/modele-de-donnees.md` (4.6, 6.4, 7, 11).
COMMENT VÉRIFIER : lancer le programme ci-dessus ; lire dans `agents.json` les huit lignes `controle.*` nouvelles, dont six « SANS SOURCE » ; après le code, la commande du banc : la référence a le moins de ratés.
À VALIDER PAR RAPHAËL (point 46) : (a) 0,3 de vitesse gardée (tableau du programme, partie 3) ; (b) vitesse et pression ; (c) surprise 0,5 ; (d) ballon arrêté pris sans tirage ; (e) technique.
CE QUI RESTE : `agents.json` sera refusé par le moteur tant que le code n'est pas fait (fichier et code partent ensemble). S23 n'a plus qu'un raté sur vingt environ : à passer en tirages imposés. À vérifier par `tech-moteur-physique` : R57 court-elle vers un ballon raté qui roule ; `PhysiqueDuPas.cs` lit `controle.rebond`. Anciennes valeurs (S03 b, S22, S23, R58, `ballon.py`, `defense.py`) non barrées sur place. Course du joueur et orientation du corps écartées (quatre causes au plus).

## 2026-12-13 : defense de l axe

### design-tactique

### Tour 2

1. FRONTIÈRE À 25 M : entrée progressive, sans mémoire. Une part h (0 à 25 m, 1 à 22 m) multiplie le déplacement de R98, R100 et R101 ; le saut de 5,74 m devient un glissement d'environ 19 cm pour 10 cm de ballon (calcul à la main). Sans source. Limite non traitée : un saut du même genre reste quand un candidat franchit le rayon de fermeture de 8 m.
2. BALLON SUR LE CÔTÉ : non voulu. Le central descendu de 3,64 m devient l'avant-dernier défenseur ; R26 et R62 laissent alors les attaquants se placer et recevoir 3,64 m plus près du but. Décision : un fermeur ne recule pas de plus de 1 m sous sa position visée ; au-delà il reste dans sa ligne. Sens : G5 (la ligne monte et descend d'un seul tenant) ; la valeur de 1 m est sans source. Le couvreur de R101 n'est pas borné (son rôle, G3) : dit au point 55.
3. DEUX FERMEURS DU MÊME CÔTÉ : R100 corrigée. Si les deux visent la même moitié du but, le second prend la borne de l'autre moitié et se place sur cette autre ligne de tir. Déduction de G6 (part du but masquée), sans source directe.
4. FERMEUR QUI DEVIENT DÉSIGNÉ : voulu. L'un sort et cadre, l'autre couvre derrière lui : premier et deuxième défenseur de G3 (fiabilité bonne). Variante `cran-3` ajoutée à S50 pour le montrer.
5. ALLURE : gardée (R28 : 0,7 au cran 3, pleine vitesse si la cible est à plus de 15 m). Sans source : mise au point 56, avec l'autre choix (pleine vitesse).
6. BALLON MORT : pendant l'arrêt, le bloc se resserre (R99) et les fermeurs se placent (R100) comme si le ballon était au lieu de la remise (lecture de R66) ; personne ne sort ni ne couvre avant la remise. Seul le coup franc à 25 m ou moins est concerné (une touche est toujours à 34 m ou plus du but). Sens : G4, G5 ; pas de mur, hors périmètre. Sans source directe : point 57.
7. LIGNE 5 DE LA RELECTURE (S50 au cran 1) : confirmée, pour ne montrer que R100.
8. LIGNE 14 (S51) : A5 n'est pas membre de la ligne défensive ; « sans la règle » vaut (13 ; 2,5).
9. NOMBRES CHANGÉS : aucun dans S49 à S51 (les trois ballons sont à moins de 22 m du but, aucun recul ne dépasse 1 m, les deux centraux de S50 visent deux moitiés différentes). Ajout : variante `cran-3` de S50, A4 désigné au pas 11, posé en (12 ; 0), A5 en (8 ; 0) (nombres déjà dans la sortie du programme). Le programme est à mettre à jour par `design-technique` pour les deux valeurs nouvelles et ses trois « cas à chiffrer », puis à relancer : rien de ce tour n'a été lancé.
10. VALEURS À VALIDER PAR RAPHAËL : 54, entrée sur 3 m (`axe.marge_entree`) ; 55, recul d'un fermeur limité à 1 m (`axe.recul_max`), couvreur non limité ; 56, allure des fermeurs et du couvreur ; 57, défense de l'axe pendant un coup franc près du but. Aucune des quatre n'a de source chiffrée.
11. À SIGNALER, hors de ma tâche : une situation existante avec un coup franc à 25 m ou moins du but pourrait changer avec le point 6 (je ne les ai pas passées en revue) ; `Couvrir()` doit toujours écarter le joueur envoyé au ballon et le joueur éliminé (ligne 11 de la relecture, à la Technique).
12. FICHIERS : `specs/moteur-de-match/01-etapes-1-2.md` (bloc « Décisions du tour 2 » sous la note de relecture, R97, R98, R100, R101, précisions, deux lignes au tableau des valeurs, S49 à S51, points 54 à 57) ; `memoire/seances/2026-12-13-defense-de-l-axe/design-tactique.md` (cette section).

### design-technique

### Tour 2

1. VERDICT : les textes du tour 2 sont codables ; un problème de fond reste (ligne 4). Je n'ai rien pu lancer : la version tour 2 de `proteger_axe.py` n'a jamais tourné, les nombres ci-dessous sont faits à la main et ne sont pas confirmés.
2. RETOUCHES, programme : deux valeurs nouvelles (`axe.marge_entree` 3, `axe.recul_max` 1) ; part d'entrée h dans R98, R100, R101 ; recul limité dans F ; second fermeur sur l'autre moitié du but ; variante `cran-3` de S50 passée en contrôles (A4 désigné au pas 11, posé en (12 ; 0), A5 en (8 ; 0)) ; les trois cas rechiffrés. À h = 1 le calcul est celui du premier tour, inchangé.
3. RETOUCHES, spec : première phrase de R97 (« pas `mort` ») renvoyée au cas « Ballon mort (tour 2) », qu'elle contredisait ; une note « Relecture technique du tour 2 » sous le bloc des décisions. Aucune règle réécrite, modèle de données inchangé.
4. PROBLÈME DE FOND, à `design-tactique` : ballon excentré. À la main, le central vise (8 ; 6,02) après R99 ; le point permis de la ligne de tir est (7 ; 13,45), à 7,49 m, donc sous le rayon de 8 m. Il reste fermeur : recul de 1 m seulement, mais glissement d'environ 6,6 m vers le côté du ballon (cible (7,12 ; 12,56), h = 0,88). La décision 2 écrit qu'il « n'est plus fermeur » : faux avec les valeurs de départ, si le programme confirme.
5. PROBLÈMES mineurs : dans la bande d'entrée, le couvreur de R101 (le plus proche de K) et le partenaire de R79 (le plus proche de T0) peuvent être deux joueurs différents, d'où un petit saut restant à 25 m ; le programme ne rejoue ni le ballon mort (point 57), ni les trois notes de R76 dans la bande (désigné supposé « cadrer »), ni la ligne défensive dans R79.
6. CE QUE LA SORTIE DOIT MONTRER (`python3 specs/moteur-de-match/calculs/proteger_axe.py`, depuis la racine) : « RÉSULTAT : aucun écart » ; les lignes CONFORME de S49 à S51 identiques à la première sortie, plus « h = 1 » trois fois et quatre lignes CONFORME « (a) cran-3 ».
7. Suite, lignes À REPORTER : frontière, la cible bouge d'environ 0,2 m au plus pour 10 cm de ballon (rappel du premier tour : 5,74 m) ; ballon excentré, soit la ligne « ATTENTION : le central RESTE fermeur » (mon calcul), soit « n'est plus fermeur » ; même côté, F1 = A5 en (9,53 ; −0,58), A4 en (8,73 ; 0,69), à environ 1,5 m l'un de l'autre, A5 à environ 1,2 m de la ligne ballon – A4, tous deux dans le triangle. En cas d'ÉCART ou d'erreur, me rendre la sortie.
8. FICHIERS : `specs/moteur-de-match/calculs/proteger_axe.py` ; `specs/moteur-de-match/01-etapes-1-2.md` (R97, note sous les décisions du tour 2) ; `memoire/seances/2026-12-13-defense-de-l-axe/design-technique.md` (cette section). `proteger_axe-sortie.txt` est encore la sortie du premier tour. Aucun code du jeu touché.

### Tour 3

1. VERDICT : le texte du tour 3 (R100, F le plus proche, part q) est codable sans rien deviner. Je n'ai rien pu lancer : cette version de `proteger_axe.py` n'a jamais tourné (celle du tour 2 non plus, à ma connaissance) ; tous les nombres ci-dessous sont refaits à la main, non confirmés.
2. RETOUCHES, programme : F sans limite, q = 1 si uT − uF ≤ `axe.recul_max`, sinon `axe.recul_max` / (uT − uF) ; cible T + h × q × (F − T), F tel quel quand h = 1 et q = 1 (S49 à S51 calculés comme avant) ; la ligne « ATTENTION » retirée ; « ballon excentré » et « deux fermeurs du même côté » passés de lignes À REPORTER à des contrôles CONFORME / ÉCART. Spec : une note « Relecture technique du tour 3 » sous la décision du tour 3 ; aucune règle réécrite, modèle de données inchangé.
3. PROBLÈMES : aucun bloquant. Signalé à `design-tactique` : un fermeur retenu par q < 1 occupe quand même une des deux places de fermeur, sans être dans le triangle. Reste ouvert du tour 2 : le petit saut à 25 m sur le couvreur de R101. Tolérance des contrôles 6 mm : deux valeurs écrites au centimètre passent de justesse à la main (v visé du central 6,0247 pour 6,02 ; v de A5 −0,5846 pour −0,58) ; un ÉCART sur ces deux lignes seulement serait un arrondi, pas une faute de règle.
4. CE QUE LA SORTIE DOIT MONTRER (`python3 specs/moteur-de-match/calculs/proteger_axe.py`, depuis la racine) : « RÉSULTAT : aucun écart » ; S49 à S51 identiques à la première sortie, plus une ligne CONFORME « q = 1 » dans S50 ; frontière inchangée (lignes À REPORTER, environ 0,2 m au plus pour 10 cm de ballon). Ballon excentré, tout en CONFORME : h 0,880, visé (8 ; 6,02), F (4,36 ; 7,69), écart 4,00, recul demandé 3,64, q 0,275, cible (7,12 ; 6,43), déplacement 0,97, recul 0,88, motif `fermeture_axe`, « PAS dans le triangle ».
5. Suite : deux fermeurs du même côté, tout en CONFORME et inchangé par le tour 3 (reculs demandés de 0,47 m et moins, q = 1) : F1 = A5 (écart 3,65), F2 = A4 sur l'autre moitié du but ; A5 en (9,53 ; −0,58), A4 en (8,73 ; 0,69), à 1,50 m l'un de l'autre, A5 à 1,16 m de la ligne ballon – A4, tous deux dans le triangle. Une ligne À REPORTER de plus : ballon excentré avec h = 1, recul de 1,00 m exactement. En cas d'ÉCART ou d'erreur, me rendre la sortie.
6. FICHIERS : `/home/user/jeu-gestion-foot/specs/moteur-de-match/calculs/proteger_axe.py` ; `/home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md` (note sous la décision du tour 3) ; `/home/user/jeu-gestion-foot/memoire/seances/2026-12-13-defense-de-l-axe/design-technique.md` (cette section). Aucun code du jeu touché.

## 2026-12-13 : passeur ligne

### design-technique

PROGRAMME À LANCER PAR LE CEO (je ne peux pas) : `python3 specs/moteur-de-match/calculs/passeur_ligne.py`, doit finir par « RÉSULTAT : aucun écart » ; reporter le bloc « VALEURS À REPORTER » (B4 de S12 et S13).
FAIT : f de R37 se lit au temps : pour chaque adversaire, retard = (réaction + course, départ arrêté, R57) − temps du ballon (R52/R12, pas de 0,1 s) sur la trajectoire jusqu'à D ; à l'arrivée, distance min(D, receveur) (marqueur qui suit) ; f = borner01(1 − retard / `passe.marge_ligne`) ; « dans ses jambes » (≤ `controle.rayon_surpris` de la ligne) donne f = 1. Lobées (R38) inchangées : tâche à part si voulue.
Ancien terme : f garde son nom et `passe.perte_ligne` (0,5) ; `passe.couloir_ouvert` n'est plus lu par R37 mais reste (R27, placement).
FICHIERS : specs/moteur-de-match/01-etapes-1-2.md (note de relecture en tête ; R37 barrée ; section sous R38 ; tableau des valeurs ; S12, S13 marquées ; point 45) ; specs/moteur-de-match/calculs/passeur_ligne.py (nouveau) ; jeu/donnees/reglages/agents.json (`passe.marge_ligne` 0,3 ; deux textes) ; specs/modele-de-donnees.md (198 valeurs, `passe` à 20).
COMMENT VÉRIFIER : lancer le programme ; lire sous R38 « La ligne lue au temps » : 11 tests de sens (marqué moins choisi, loin sans effet, plus courte et plus rapide plus sûres), aucun sur un nombre d'interceptions.
Empreintes : tous les matchs, S12, S13 changent ; S11, S41 inchangées attendues.
SANS SOURCE : la marge 0,3 s (plage prudente 0,1 à 0,5) ; seul le comportement (repère 3, fiche 03) est « probable ».
À VALIDER PAR RAPHAËL : point 45, (a) la marge ; (b) le passeur lit les vrais attributs des adversaires ou un adversaire moyen (sans effet tant que tous ont 50).
Attention : `agents.json` contient déjà le nom nouveau ; le moteur le refuse tant que le code n'est pas fait : fichier et code partent ensemble.
Signalé hors spécialité : un adversaire à plus de 0,4 m de la ligne tout près du passeur est jugé inoffensif (fidèle à R58, pas forcément au foot) ; R27 et `passe.vitesse_estimee` ne lisent pas le temps : à `design-tactique` / CTO.
CE QUI RESTE : `calculs/defense.py` parties 9 et 10 (notes de A4) à retoucher ; où loger le calcul R12/R52 partagé Décision-Physique : à la Technique.

## 2026-12-13 : principes suivants

### design-tactique

### Tour 2 : « retarder avant de tacler » et « le défenseur battu revient côté but » (2026-12-13)

1. RÈGLE R102, retarder avant de tacler (ligne 20) : condition ajoutée à R80, dont le texte ne change pas. Le défenseur désigné ne tacle que si (a) un partenaire non éliminé est plus près de son but que le porteur et à 8 m ou moins de lui, ou (b) aucun partenaire n'est plus près de son but que le porteur (dernier défenseur) ; sinon il garde son option et sa cible, et défend encore un dribble. Source : fiche 05, T1, T2, T3 ; fiche 04, G2, G3. Fiabilité : faible pour la couverture et le dernier défenseur (T1 = une seule action analysée).
2. RÈGLE R102, ce qui n'est PAS écrit : la « touche lourde », seul déclencheur de fiabilité moyenne. Le moteur ne sait pas l'exécuter : le ballon reste collé au porteur pendant une conduite (R61). Le contrôle raté, seul ballon qui s'échappe, est déjà traité (R57, R76). « Dos au but » et zones : non trouvés, non écrits.
3. RÈGLE R103, le défenseur battu revient côté but (ligne 21) : suite de R84, élimination inchangée. Quand il redécide, il est « en retour » : allure 1, cible ramenée à 2 m derrière le ballon si elle était plus haut (il garde son couloir), motif `retour` ; fin dès que celui qui l'a battu n'a plus le ballon, au changement de possession ou au ballon mort. Source : fiche 04, G1 (« get back goal-side ») ; fiche 05, C1 (« sprint back », « recover their shape »). Fiabilité : moyenne pour le sens, faible à moyenne pour la course ; marge, fin et couloir sans source.
4. INTERACTIONS : R75 et R76 inchangées (un joueur en retour reste désignable ; R75 et R57 passent avant R103). R79 et R101 : la couverture devient ce qui autorise le tacle, lue sur les positions réelles ; le couvreur de R101 est à 6 m, sous les 8 m, donc les deux valeurs se règlent ensemble. R98 : R102 vaut aussi en zone de danger. R99, R100 : un fermeur proche compte comme couverture. S29 à S34, S43, S49 à S51 : aucun constat ne change (un défenseur sans partenaire est « dernier »).
5. INTERACTIONS, deux choses à regarder, dites telles quelles : un presseur ni couvert ni dernier vient se coller au porteur sans tacler et peut se faire dribbler ; dans S52, à la fin de l'élimination, A4 reprend la couverture (position visée à 5,03 m de K contre 8,98 m pour A6) et A6 repart : lecture stricte de R101, déjà vraie sans R103, non modifiée.
6. SITUATIONS : S53 `retarder` (R102) : S30 (a) cran 5 vue de l'autre équipe, plus A5 figé en (40 ; 6), à 11,66 m : aucun tacle en 40 pas alors que R80 seule taclerait au pas 6 (chance 0,709, seuil 0,50) ; variante `couvert` (A5 en (45 ; 3), 5,83 m) et variante `dernier` (sans A5) : tacle au pas 6. S54 `retour-cote-but` (R103) : porteur figé en (50 ; 0), A5 cadre en (48 ; 0), A4 éliminé au départ en (54 ; 10) ; au pas 11 sa cible (51 ; 5) devient (48 ; 5), il y court (7,81 m) ; variante `sans-retour` : il trottine en (51 ; 5), plus haut que le ballon. Nombres faits à la main, aucun programme lancé.
7. VALEURS À VALIDER PAR RAPHAËL (points 58 à 63, toutes sans source) : 58, tacler seulement couvert ou dernier, sans la touche lourde ; 59, `retard.distance_couverture` 8 m ; 60, le dernier défenseur s'engage (autre choix : il retarde jusqu'à 25 m du but) ; 61, l'agressivité ne fait pas sauter l'attente ; 62, le battu revient derrière le ballon dans son couloir (autre choix : sur la ligne ballon-but) ; 63, `retour.marge` 2 m et fin du retour quand son vainqueur lâche le ballon.
8. À FAIRE PAR LA TECHNIQUE : relire R102 et R103 ; marque « en retour » et numéro du porteur vainqueur dans l'état et la photo ; motif `retour` ; deux valeurs de réglage ; pouvoir poser un joueur « éliminé dès le départ, en retour » dans une situation (S54, S52) ; un programme de contrôle pour S53 et S54 (S53 doit retomber sur les nombres de S30 (a) déjà calculés). R102 se code dans 2.3c avec R80 ; R103 après.
9. RESTE OUVERT : la ligne 22 (battu sans duel) n'est pas touchée ; un retour qui continuerait après une passe relève d'elle. La scène « porteur qui avance » de R103 n'est pas chiffrée (course non calculable à la main) : à regarder en match.
10. FICHIERS : `/home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md` (notes sous R80 et R84, bloc R102-R103 après R101, lignes S53 et S54, deux valeurs, points 58 à 63) ; `/home/user/jeu-gestion-foot/specs/moteur-de-match/principes-etape-2.md` (lignes 20 et 21 « spécifié », compte) ; `/home/user/jeu-gestion-foot/memoire/seances/2026-12-13-principes-suivants/design-tactique.md` (section « Tour 2 »).

### Tour 3 : compensation sans duel et jeu de tête (2026-12-13)

1. RÈGLES, ligne 22, R106 (joueur dépassé, qui sort à sa place) : un défenseur à plus de 1 m plus haut que le porteur est « dépassé », quelle qu'en soit la cause (passe, appel, vitesse, duel) ; R75 garde son texte mais préfère un joueur non dépassé, le dépassé ne sort que faute de mieux, et une désignation est refaite au pas où le désigné est dépassé ; R79 et R101 donnent le couvreur sans retouche. Une seule logique avec les lignes 15 et 21 : éliminé, envoyé au ballon ou dépassé, un autre sort, un autre couvre, le premier revient. Source : fiche 05, C1, C2, C3 ; fiche 04, G1, G3. Fiabilité : faible à moyenne ; « qui remplace » est non trouvé, donc règle de conception.
2. RÈGLES, ligne 22, R107 (le défenseur de la ligne passé par le ballon revient en courant) : allure 1 au lieu de R28, motif `retour`, jusqu'à hauteur du ballon, vers sa place dans la ligne (cible non modifiée, R77 tient la ligne d'un seul tenant). Limité aux membres de la ligne pour ne pas vider de son effet le réglage `rigueur_replacement`. Source : C1 (« sprint back », « recover their shape »), G1, G5 ; faible à moyenne. NON écrit : « la ligne recule si le porteur a du temps » (C1 : « might drop »), qui irait contre les réglages de hauteur du joueur et n'a aucune ampleur sourcée.
3. RÈGLES, ligne 23, R108 et R109 : R85 garde sa formule. Défaut nommé à la relecture : les joueurs attendent au point de chute, où un centre de 27 m arrive à 0,84 m de haut ; aucun centre n'est donc jamais joué de la tête (la fiche 05 appelle cela un défaut). R108 : sur un ballon disputé (un joueur de chaque équipe envoyé par R57, inchangée), chacun vise le premier point de la descente où il peut jouer de la tête ; R109 : seul dans le rayon, il joue de la tête sans duel. Source : H1 (premier contact), H2 (« attacking the ball ») ; moyenne. Aucune valeur nouvelle.
4. RÈGLES, ligne 24, R110 et R111 : à 25 m ou moins de son but (la valeur de R97), la tête est un dégagement, ailleurs R86 inchangée ; le dégagement est un ballon en cloche de 15 m, à mi-chemin entre « loin du but » et « vers la touche la plus proche », sommet vers 4,3 m. Source : H1 (hauteur, largeur, distance), H2 ; moyenne pour le but ; critère « dégager ou remettre » et destinations : non trouvés.
5. RÈGLES, ligne 25, R112 : pendant un ballon disputé, le joueur envoyé au duel par l'équipe sans ballon tient lieu de défenseur désigné pour la couverture (R79 hors zone ; R101 en zone, 4 m derrière le point de tête, côté but). Rien d'autre pour le second ballon : R57, R75, R99, R100 font le reste. Source : H1 (« mark, cover and defend the goal »), G3 ; moyenne ; H2 pour le second ballon : faible (un extrait). Rien pour l'équipe qui attaque ni pour la hauteur de la ligne (sources muettes).
6. INTERACTIONS, compensation : R76, R98, R100, R102 inchangées ; un dépassé désigné faute de mieux arrive de dos (peu de tacles, plus de fautes, par R80 à R83 tels quels) ; R103 non touchée, sa phrase « désigné comme n'importe qui » se lit désormais avec le rang de R106 ; le couvreur reste choisi sur les positions visées, donc un dépassé peut couvrir et arriver tard (à regarder en match). S29 à S34, S38, S49 à S56 : aucun constat attendu ne change, à confirmer par la non-régression.
7. INTERACTIONS, tête : R57 ne change que le point visé, pour un ballon disputé ; la variante 2.1d s'y applique ; R70 et R72 inchangées (le gardien provisoire ne sort pas) ; R104 n'anticipe jamais un ballon lobé. **S35 change** : le duel et la chance de 0,80 restent, mais vers (82,2 ; 0) à 2,6 m de haut au lieu de (83,5 ; 0) à 1,42 m ; sa variante « 30 m, pas de duel » est à recalculer.
8. SITUATIONS (nombres à la main, rien de lancé) : S57 `compensation-depasse` : porteur figé (40 ; 0), A6 à 3,16 m mais dépassé, A4 à 6,32 m côté but : A4 est désigné et cadre en (38 ; 0), A6 revient couvrir en (38,5 ; 1,5) ; variante `sans-compensation` : A6 poursuit ; variante `ligne` : A4 court de (33 ; 5) vers (27 ; 5). S58 `tete-centre` : centre de (12 ; 27) vers (9 ; 0) ; A4 prend le point de tête (9,52 ; 4,64), joue seul de la tête vers (9,61 ; 5,48) et dégage vers (17,15 ; 18,45), à 25,2 m du but au lieu de 11,1 ; A5 couvre en (5,92 ; 2,89) ; variante `duel` (une chance sur deux) ; variante `sans-regle` : aucune tête.
9. VALEURS À VALIDER PAR RAPHAËL, points 71 à 80, toutes sans source : 71, préférer un défenseur côté but à un dépassé plus proche, sans agrandir le rayon de sortie ; 72, `compensation.marge` 1 m ; 73, seuls les défenseurs de la ligne courent ; 74, ne pas faire reculer la ligne d'elle-même ; 75, aller à la rencontre d'un ballon disputé ; 76, tête sans duel ; 77, dégager à 25 m ou moins de son but ; 78, `duel_aerien.distance_degagement` 15 m et la direction ; 79, un seul couvreur pour le second ballon, réaction inchangée ; 80, `duel_aerien.pente` (80 % pour 190 cm contre 170 cm) est sans source et H5 donnerait environ 64 % : je propose de ne pas y toucher avant 2.6 et de faire relire la source.
10. À FAIRE PAR LA TECHNIQUE : relire R106 à R112, surtout le point de tête dans R57 ; dire si un ballon lobé peut partir d'une hauteur non nulle (R13) ; une ligne de journal pour toute tête (proposition : événement `tete`), sans quoi une tête sans duel ne laisse aucune trace ; photo : « désigné dépassé à sa désignation » ; pouvoir déclarer la ligne et son meneur dans une situation ; deux valeurs ; un moyen d'éteindre R108 à R112 ; programmes de contrôle pour S57, S58 et S35 relue (mon calcul suppose 4 m/s² d'accélération, déduit de S35, non vérifié). R106 et R107 se codent avec R103, après 2.3c ; R108 à R112 dans 2.4.
11. SIGNALÉ, non traité : la tête au but et le centre contré n'existent pas dans le moteur (un attaquant qui gagne un centre « remet ») ; « gardien ou central sur un centre » est non trouvé et attend l'étape du gardien ; si aucun défenseur non dépassé n'est à portée, personne ne traverse pour fermer (limite dite au point 71). Je n'ai pas touché aux blocs R102 à R105 ; le fichier a été modifié par un autre agent pendant mon travail, mes ajouts sont passés par des repères uniques sans rien relire de ses changements.
12. FICHIERS : `/home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md` (renvoi sous R79, relecture sous R86, blocs R106-R107 et R108-R112 avant la section K, lignes S57 et S58, deux valeurs, points 71 à 80) ; `/home/user/jeu-gestion-foot/specs/moteur-de-match/principes-etape-2.md` (lignes 22 à 25 « spécifié », compte, ajout daté) ; `/home/user/jeu-gestion-foot/memoire/seances/2026-12-13-principes-suivants/design-tactique.md` (section « Tour 3 »).

### Tour 4 : écarts du calcul, points de fond, tir de loin (2026-12-13)

1. ÉCARTS : aucune erreur de programme trouvée, ses six nombres remplacent les miens (faits à la main) dans S55, S56, R105 et le point 69 : S55, 12,5 départs attendus sur 20 (chance 0,623, fourchette 8 à 17) au lieu de « environ 14 » ; B5 bouge de 5 cm au pas 1, pas de 2 cm ; S56, note de la passe 0,0382 (0,0384 en variante `fort`) au lieu de 0,0381 ; B5 s'éloigne de 2,09 m et laisse sa place 3,0 s, au lieu de 1,5 m et deux secondes ; 2,2 départs à tort sur cent (fourchette 0 à 6) au lieu de « 5 à 10 ».
2. ÉCARTS, S56 : elle ne montre plus assez d'erreurs : une série de cent graines sur neuf n'en montre aucune. Je n'ai réglé aucune valeur. L'attendu devient « environ 2 sur cent, parfois aucun » ; le test « fausse » se joue avec les tirages imposés, ou sur trois cents graines (6,5 départs attendus).
3. POINTS DE FOND : (a) un seul anticipateur à la fois par équipe : tant qu'un joueur porte la marque, aucun autre ne lit ni ne tire ; (b) une marque qui tombe avant d'être jugée donne l'issue `interrompue`, hors des parts `juste` et `fausse` ; (d) le test de sens 4 se joue à retard égal (0,182 s) : (59,21 ; 3,08) à 0, (59,21 ; 3,98) à 100, position à 50 à donner par le programme.
4. POINTS DE FOND, (c), règle changée : le défenseur qui n'est ni couvert ni dernier prend pour cible le point de cadrage, à 2 m du porteur côté but, même si son option est « presser » ; il ne finit plus sur le porteur. S53 change (A4 reste en (48 ; 0) pendant 40 pas, aucun tacle ; variantes inchangées) : la partie 1 de `retarder_anticiper.py` est à mettre à jour par `design-technique`, rien n'a été relancé.
5. TIR DE LOIN, cause : défaut de logique, lu dans les règles, pas un chiffre. La carte de valeur (R34) ne lit que la distance : à 20 m, libre, temporiser vaut 0,182 et conduire 0,206, contre 0,063 pour le tir ; le tir ne passe devant que vers 15 m, la plage exacte du match 42. L'axe fermé ne suffira pas et aggrave : il baisse l'estimation du tir (au plancher dès deux fermeurs dans le triangle), jamais la valeur du lieu.
6. TIR DE LOIN, règle R113 : le porteur retient le tir quand quatre conditions sont vraies : pression nulle, conduite vers le but fermée, aucune passe au sol ouverte vers un partenaire plus près du but, et réussite estimée sans le cône au-dessus du plancher de 5 %. R40 à R42 et R34 ne sont pas retouchées ; aucune valeur nouvelle ; la consigne « tirs de loin » garde son effet (environ 17, 22 et 31 m aux crans 1, 3 et 5). Je n'ai pas refait la carte R34, la vraie cause : cela changerait toute l'attaque près du but.
7. TIR DE LOIN, source : fiche `recherche/tactique/06`, S1 (31,7 % des tirs hors surface, 4,2 % marquent), bonne pour les chiffres ; S4 et S5 pour les causes, faible : les conditions (a) à (c) sont des hypothèses d'analystes non mesurées, écrites comme telles. Aucun chiffre n'est visé.
8. SITUATION : S59 `tir-de-repli`, nombres à la main, rien de lancé : A8 en (85 ; 0), libre, B6 figé 7 m devant, deux fermeurs figés en (97,53 ; ±0,85), A6 en retrait. Notes : tir 0,0025, conduite de côté 0,1968, temporisation 0,1821, passe en retrait 0,1352 ; p0 = 0,107. Avec R113 : tir au pas 2, qui passe à 0,81 m du fermeur le plus proche, arrêt du gardien sans erreur de frappe ; variante `sans-regle` : conduite de côté ; `axe-ouvert` : il avance ; `cran-1` : aucun tir.
9. VALEURS À VALIDER PAR RAPHAËL (points 81 à 86, tous sans source, aucune valeur de réglage nouvelle) : 81, attendre son soutien à 2 m du porteur ; 82, ne rien régler pour que S56 montre plus d'erreurs ; 83, les quatre conditions du tir de loin (autres choix : attendre une source, ou refaire la carte de valeur) ; 84, il tire à chaque fois qu'elles sont vraies ; 85, le seuil « il y croit » et les distances qui en découlent ; 86, 4 m libres autour de lui et un adversaire dans ses 9 prochains mètres.
10. FICHIERS : `/home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md` (blocs « Tour 4 » et R113 avant la section K ; corrections sous R102, R104, R105, tests 4 et 6 ; lignes S53, S55, S56, S59 ; points 61, 69, 81 à 86) ; `/home/user/jeu-gestion-foot/specs/moteur-de-match/principes-etape-2.md` (lignes 20 et 26, compte, ajout daté) ; `/home/user/jeu-gestion-foot/memoire/seances/2026-12-13-principes-suivants/design-tactique.md` (section « Tour 4 »). Non touchés : `specs/modele-de-donnees.md` (issue `interrompue`, champ `repli`) et le programme de calcul.

### Tour 5 : points de fond du jeu de tête et de la compensation (2026-12-13)

1. R108, règle corrigée : sur un ballon disputé, est envoyé le joueur qui a le premier point de tête (à défaut, le choix d'aujourd'hui sur le point de chute) ; le partenaire visé reste envoyé ; le choix est gardé avec le point ; le test « disputé » ne change pas. S58 : A4 envoyé, A5 couvre. Source : fiche 05, H1 (premier contact), H2 ; moyenne. Sans source : sort du partenaire visé et départages (point 88).
2. R106, règle corrigée : à une désignation de période, le couvreur du défenseur désigné en place ne peut pas être choisi tant que celui-ci peut rester désigné ; S57 : A4 aux pas 1, 11, 21 et 31, jamais A6. Appui : fiche 04, G3, et C1 ; mais quand deux défenseurs rééchangent leurs rôles est sans source (point 87). L'aller-retour de S52 est un autre cas, non touché.
3. S35 et R110 : R110 n'a pas de défaut, c'est la phrase de S35 qui était fausse ; B4 vainqueur à 22,8 m de son but dégage (H1), test de sens 5 récrit ; 30 m : tête sans duel de A10, conséquence voulue de R108 et R109. Signalé sans règle : B4 y reste au point de chute à 0,02 s près pendant que A10 avance de 4,5 m.
4. R111 : départ à la hauteur du contact adopté (proposition de `design-technique`), texte récrit ; source H1 (« plus haut que les adversaires ») ; aucune valeur nouvelle (point 89). R86 garde son départ au sol, non touchée.
5. R112 : la Physique écrit dans l'état, au pas où le ballon devient disputé, les deux joueurs choisis et leur point d'accès ; la Décision les lit un pas plus tard, réaction écoulée ou non. Source du comportement : H1 (« mark, cover ») ; aucun choix nouveau, pas de point à valider.
6. R107, variante `ligne` : la règle n'a pas de défaut ; sur 3 m un joueur n'atteint pas la vitesse que l'allure 0,7 plafonne (4,78 m/s au pas 12 contre 4,9), et le constat comparait le pas de pose. Scène changée : A4 en (42 ; 5), 12 m plus haut que le ballon ; on compare le pas où il repasse à hauteur du ballon. Sans source (c'est une scène) ; R107 n'agit que sur un retour de plus de 3 m environ.
7. NOMBRES CHANGÉS : S58 : sommet du dégagement 5,71 m (4,3), contact (9,61 ; 5,47), D (17,15 ; 18,44), A4 à 1,16 m de son point et à 0,84 m du ballon, `sans-regle` : c'est A5 qui contrôle au pas 18 ; R111 : sommet 4,8 à 5,7 m (4,8 fait à la main). S57 : suite des désignations ; pas de pose à redonner ; variante `ligne` : course de 15 m, retour à hauteur du ballon vers le pas 26 contre 31 (à la main, ordre de grandeur). S35 : dégagement de B4 vers (71,57 ; −10,61) ; 30 m : tête au pas 17 en (65,28 ; 0) ; gardien : duel en (99,67 ; 0) à 2,60 m.
8. VALEURS À VALIDER PAR RAPHAËL (points 87 à 89, aucune valeur de réglage nouvelle) : 87, celui qui est sorti garde son rôle face à son couvreur ; 88, sur un ballon disputé y va celui qui peut le jouer de la tête le premier, le joueur visé y allant toujours ; 89, le dégagement de la tête part de la tête et monte à 4,8 – 5,7 m.
9. À FAIRE PAR `design-technique`, rien n'a été relancé : mettre le programme à jour (S58 sans « lecture stricte », S57 avec le couvreur écarté, variante `ligne`, attendus de S35, sommet 5,71 m) ; relire les lignes 168 et 169 de la sortie (S35, 30 m : les temps de B4 affichés, 2,023 et 1,700 s, sont ceux d'un départ en (70 ; 0) ; à la main depuis (70,5 ; 0) : 2,114 et 1,818 s ; si le calcul lui-même part de (70 ; 0), B4 a un point de tête au pas 18 et la variante change) ; coût de R108 à mesurer (une trajectoire par joueur de champ).
10. FICHIERS : `/home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md` (R106, R108, R111, R112, interactions R57 et S35, tests de sens 5 et 7 à 9, bloc « Tour 5 » avant le bloc « Tour 4 », lignes S35, S57, S58, points 87 à 89) ; `/home/user/jeu-gestion-foot/memoire/seances/2026-12-13-principes-suivants/design-tactique.md` (section « Tour 5 »). Non touchés : le programme, `specs/modele-de-donnees.md`, `principes-etape-2.md`.

### design-technique

### Tour 1

1. VERDICT : R102 et R103 codables (avec R80 et R84, tâches 2.3a à 2.3c). R104 et R105 codables sous réserve des points 5 et 6. Rien n'a été lancé : je n'ai aucun outil pour exécuter un programme ; `retarder_anticiper.py` est à lancer par le CEO et peut contenir une erreur de programme.
2. VERDICT, moteur actuel (lu dans `jeu/src/`) : déjà là : `ElimineJusquAuPas`, le pas d'obtention du ballon (donc le prochain pas de décision du porteur), `NotesDuPorteur` sans bruit ni tirage, le retard d'un adversaire avec sa réaction (`LaLigneDePasse.FermetureDUnAdversaire`), le partenaire visé d'une frappe et son reste de réaction nul (2.2h). Manquent : les deux marques (« en retour », « en anticipation ») dans l'état et la photo ; le flux `decision` dans la préparation du pas (aujourd'hui seul le porteur tire). Coût de R104 : une évaluation du porteur de plus par pas de lecture (un sur cinq), dont les retards sont à réemployer ; à mesurer par `tech-performance`.
3. RETOUCHES FAITES (précisions de lecture, aucune règle changée) : R102, un partenaire au même u que le porteur n'est pas « côté but » ; R103, « enfin R75 » veut dire que la cible du désigné remplace celle du retour (la désignation est connue avant), uB lu dans le repère de l'équipe qui défend, cible recalculée à chaque pas ; S54, éliminé jusqu'au pas 10 compris.
4. RETOUCHES FAITES, R104 : pas de lecture devant un porteur figé ; tout se lit sur l'état du pas L ; point de coupe = temps d'accès de 2.2f sans réaction (distance moins `controle.rayon`) ; tirages faits dans la préparation du pas, avant toute décision, rôles lus sans la marque nouvelle puis cibles calculées avec elle. Une proposition à confirmer par `tech-architecte` : tirer U_i pour tout candidat, pour que le nombre de tirages ne dépende pas des valeurs tirées.
5. PROBLÈMES DE FOND (non tranchés, pour `design-tactique`) : (a) R104 dit « un seul par lecture », le point 68 « un seul à la fois » : une lecture a lieu tous les 5 pas et une marque dure 6 à 8 pas, deux joueurs peuvent donc être marqués ensemble. (b) R105 : issue de l'événement `anticipation` non écrite quand la marque tombe par une « fin sans attendre » avant d'être jugée.
6. PROBLÈMES DE FOND, suite : (c) R102, S53 : « presser » vise le porteur lui-même ; le presseur qui retarde finit sur le porteur, pastilles confondues, ce qui n'est pas « rester à distance ». (d) Test de sens 4 : quand l'anticipation de B5 monte, sa réaction baisse, donc les notes de A7 changent ; le test ne mesure pas le bruit de lecture seul.
7. PROBLÈMES DE FOND, écarts que j'attends d'après un calcul à la main, non lancé : S56, B5 s'éloignerait d'environ 2,1 m en 9 pas, pas de 1,5 m ; S55, B5 bougerait de 5 cm au pas 1, pas de 2 cm (R8 accélère plus fort au démarrage) ; S56, le compte sur cent graines serait plutôt vers 4 que « 5 à 10 » (toutes les options comptées). Le programme tranche.
8. CE QUE LA SORTIE DOIT MONTRER : lancer `python3 specs/moteur-de-match/calculs/retarder_anticiper.py` depuis la racine. Dernière ligne : « RÉSULTAT : aucun écart », ou le nombre d'ÉCART. Parties 0 à 4 : réglages, S53, S54, S55, S56 ; chaque ligne CONFORME ou ÉCART compare un nombre écrit par `design-tactique` au calcul.
9. CE QUE LA SORTIE DOIT MONTRER, graines : le programme ne rejoue pas le hasard du moteur. Il donne la chance exacte que B5 parte (toutes les options), contrôlée par 200 000 tirages à graine fixe, puis le nombre attendu et la fourchette sur 20 graines (S55, écrit « environ 14 ») et sur 100 (S56, écrit « 5 à 10 »). Les graines réelles tomberont dans la fourchette, pas sur le nombre.
10. CE QUE LA SORTIE DOIT MONTRER, lignes À REPORTER : pas où A4 se pose sur le porteur (S53) ; pas de pose de A4 en (48 ; 5) et en (51 ; 5) (S54) ; point de coupe C, pas et lieu approchés du contact (S55, sans R57 ni erreur de frappe : ordre de grandeur) ; éloignement et durée de la place quittée (S56).
11. NON FAIT : `specs/modele-de-donnees.md` (hors consigne, ajouts listés dans la note) ; la note de relecture est en tête du bloc R102-R103 et non en tête du fichier, un autre agent y écrivant ; « S29 à S34 et S43 ne changent pas » n'est pas revérifié.
12. FICHIERS : `/home/user/jeu-gestion-foot/specs/moteur-de-match/calculs/retarder_anticiper.py` (créé) ; `/home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md` (note et précisions en tête du bloc R102-R103, précisions avant R105, nom du programme dans les demandes de R104) ; `/home/user/jeu-gestion-foot/memoire/seances/2026-12-13-principes-suivants/design-technique.md` (ce rapport).

### Tour 2

1. VERDICT : R106, R107 et R113 codables. R108 à R112 à préciser (lignes 5 à 8). Rien n'a été lancé : je n'ai aucun outil pour exécuter un programme. Les deux programmes sont à lancer par le CEO et peuvent contenir une erreur de programme ; tous les nombres de ce rapport sont faits à la main.
2. VERDICT, moteur actuel (lu dans `jeu/src/`) : déjà là : la désignation et ses exclusions, le vol d'un ballon parti d'une hauteur quelconque, les termes du tir pour R113. Manque : R85 et R86 (duel aérien, tête) ne sont pas codées, la Physique ne lit aucune valeur `duel_aerien.*`. La tâche 2.4 code donc R85, R86 et R108 à R112 ensemble, et « règles éteintes, même empreinte » demande un interrupteur qui éteint aussi R85 et R86.
3. RETOUCHES FAITES, spécification (précisions de lecture, aucune règle changée) : R108, le ballon est « disputé » dès que R57 a choisi un joueur par équipe, réaction écoulée ou non, et les points sont ceux de la découpe pas par pas ; R109, geste, issue de la frappe en cours, ordre avec R85 ; R111, tirage z seul sans duel ; R113, quatre bornes dites. Deux propositions marquées comme telles : départ du dégagement à la hauteur du contact (R111) ; conduite écartée = condition (b) fausse (R113).
4. RETOUCHES FAITES, `specs/modele-de-donnees.md` : section 5.2 nouvelle (marques « en retour », « en anticipation », « désigné dépassé à sa désignation », « ballon disputé », point de tête gardé ; ce qu'une situation doit pouvoir dire) ; champ `repli` de `tir` ; événements `anticipation` (issue `interrompue` comprise) et `tete` ; motifs `retour` et `anticipation` ; seize valeurs proposées, non comptées. Deux points laissés à `tech-architecte` : la tête range `degagement` ou `remise` dans `issue` (ma proposition) ou dans `sorte` ; forme de l'interrupteur d'une règle.
5. PROBLÈMES DE FOND, non tranchés, pour `design-tactique` : (1) S58 et R108 : R57 choisit sur le temps d'accès au point de chute ; A5, en (6 ; 0), est à 3,00 m de Z, A4 à 3,50 m (1,70 s contre 1,82 s). C'est A5 qui est envoyé, il n'a aucun point de tête, et A4, sous le ballon, ne joue pas : aucune tête avec la mise en place écrite. Changer la place de A5 ne règle que la scène ; la règle, elle, n'envoie pas le joueur le mieux placé sous la trajectoire.
6. PROBLÈMES DE FOND : (2) S57 et R106 : en allant couvrir, A6 passe à 1,3 m du porteur ; vers le pas 11 il n'est plus dépassé et il est le plus proche (1,4 m contre 3,9 m) : il serait désigné à la place de A4, et les rôles s'échangent de nouveau. Le test de sens 7 (« jamais A6 ») échouerait.
7. PROBLÈMES DE FOND : (3) S35 et R110 : le duel a lieu en (82,2 ; 0), à 22,8 m du but de B, donc en zone de danger pour B4 : s'il gagne (une fois sur cinq), il dégage au lieu de remettre ; « hors zone pour les deux » et le test de sens 5 ne valent que si A10 gagne. Variante 30 m : tête sans duel de A10, B4 manquant le point de tête de 0,02 s ; le ballon n'arrive plus « dans les pieds ».
8. PROBLÈMES DE FOND : (4) R111 : oui, un ballon lobé peut partir d'une hauteur non nulle (seule la formule de départ change). Le chiffrage écrit suppose un départ au sol : le ballon est alors sous la hauteur de tête pendant 2,8 m et sous celle du pied pendant le premier mètre, donc contrôlable par un adversaire collé au duel ; départ à la hauteur du contact : sommet vers 5,5 à 5,7 m au lieu de 4,3. (5) R112 : la Décision ne sait pas qui va au duel pendant la réaction (0,7 s sur 1,8 s de vol) ; il faut que la Physique l'écrive dans l'état, lu un pas plus tard.
9. CE QUE LES SORTIES DOIVENT MONTRER, `python3 specs/moteur-de-match/calculs/retarder_anticiper.py` (depuis la racine) : dernière ligne « RÉSULTAT : aucun écart. ». Les nombres « écrits » sont ceux de la première sortie : une ligne ÉCART voudrait dire que ma retouche a cassé quelque chose. S53 : A4 immobile à 2 m, motif `cadrage`, quarante pas, aucun tacle. Test 4 à retard égal : une ligne À REPORTER donne la place de B5 à 50 d'anticipation et les trois chances (attendu : 0,0217, puis une valeur plus petite, puis 0).
10. CE QUE LES SORTIES DOIVENT MONTRER, `python3 specs/moteur-de-match/calculs/compensation_tete_tir.py` : des lignes ÉCART sont attendues, listées en tête du programme : S58 « R57 envoie A4 » et « tête de A4 » en lecture stricte ; S57 « A4 reste le seul désigné » et les deux poses du pas 40 ; S35 « B4 vainqueur remet aussi » et « 30 m : contrôle du pied ». Si ces lignes sont CONFORME, c'est mon calcul à la main qui est faux, et les lignes 5 à 7 tombent. Tout autre ÉCART est à rendre à `design-tactique`. S59 : aucun écart attendu (notes, quatre conditions, tir à 0,92 m de B6 et 0,81 m de B5, arrêt).
11. CE QUE LES SORTIES DOIVENT MONTRER, lignes À REPORTER du second programme : suite des désignations de S57 et positions au pas 40 ; pas où A4 cesse de courir et pas de pose dans la variante `ligne` ; où sont A4, A5 et B9 à la tête de S58 ; sommet du dégagement pour les deux départs ; point de chute du dégagement de B4 dans S35 ; distances limites du tir de repli (attendu : environ 22, 31,7, 17,4 et 25,7 m). Limites : R80 et le choix « attendre ou attaquer » ne sont pas rejoués ; après une tête, la suite n'est pas rejouée.
12. FICHIERS : `/home/user/jeu-gestion-foot/specs/moteur-de-match/calculs/compensation_tete_tir.py` (créé) ; `/home/user/jeu-gestion-foot/specs/moteur-de-match/calculs/retarder_anticiper.py` (S53, attendus du tour 4, test 4) ; `/home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md` (note de relecture en tête du bloc R106-R107, précisions avant les interactions de R108 à R112 et sous R113) ; `/home/user/jeu-gestion-foot/specs/modele-de-donnees.md` (4.6, 5.2, 6.4, 7, 11) ; `/home/user/jeu-gestion-foot/memoire/seances/2026-12-13-principes-suivants/design-technique.md` (section « Tour 2 »).

### Tour 3

1. VERDICT : R111 et R112 codables telles qu'écrites ; R106 et R108 codables sous deux lectures à confirmer (ligne 3). Le programme est mis à jour mais **n'a pas été lancé** : je n'ai aucun outil pour exécuter, le CEO le lance, et une erreur de programme reste possible. Départ de B4 dans S35 à 30 m : le calcul du point de tête part bien de (70,5 ; 0) ; seul l'affichage des lignes 168 et 169 était faux (temps pris après le vol, quand B4 avait rejoint (70 ; 0)). Le constat « aucun point de tête, à 0,02 s près » tient ; vérifié en lisant le code et à la main (2,114 s et 1,818 s), pas par exécution.
2. RETOUCHES (programme seul ; ni règle ni spécification ni modèle de données touchés, aucune note de relecture ajoutée dans la spécification) : S58 sans « lecture stricte », joueur envoyé choisi par le premier point de tête (fonction `choix_de_r108`), attendus du tour 5 (contact (9,61 ; 5,47), D (17,15 ; 18,44), sommet 5,71 m, 1,16 m, 0,84 m, `sans-regle` : contrôle de A5 au pas 18) ; S57 : couvreur écarté aux désignations de période, attendu A4 aux pas 1, 11, 21, 31 ; variante `ligne` : A4 en (42 ; 5), on compare le pas où il repasse à u ≤ 30 avec et sans R107 ; S35 : « B4 vainqueur dégage vers (71,57 ; −10,61) », « 30 m : tête sans duel de A10 au pas 17 en (65,28 ; 0) », gardien (99,67 ; 0), temps de B4 pris avant le vol et départ contrôlé. Ajout hors liste, dicté par R112 récrite : la couverture de A5 ne commence qu'au pas 2 du vol.
3. PROBLÈMES (pour `design-tactique`, non tranchés) : (a) R108, « disputé » : le test se relit-il à chaque pas ? Depuis le tour 5, le joueur que le point de chute désignerait (A5) ne court pas ; si sa réaction entière est recomptée à chaque pas, son temps reste 1,70 s pendant que le vol restant baisse, et le ballon cesse d'être disputé vers le pas 12, avant la tête du pas 15 (plus de tête sans duel, couverture de R112 arrêtée). Lecture prise par le programme, à confirmer : disputé du pas où il le devient jusqu'au premier contact, sans retest, et choix du joueur envoyé fait une seule fois à ce pas. (b) Variante `ligne` : la course de A4 fait 15,0 m, pile `placement.distance_sprint` (15 m, « à plus de ») : à la borne il trottine sans R107, un centimètre de plus il courrait sans elle ; proposition : A4 en (41 ; 5). (c) R106 fait lire le motif `couverture` du pas d'avant, alors que R112 interdit à la Décision de lire un motif : proposition, écrire le couvreur dans l'état (section 5.2 du modèle, non fait, hors consigne).
4. CE QUE LA SORTIE DOIT MONTRER : lancer `python3 specs/moteur-de-match/calculs/compensation_tete_tir.py` depuis la racine. Dernière ligne attendue : « RÉSULTAT : aucun écart. », ou un seul écart double que j'annonce : la place de A5 à la tête de S58 (écrite (6,00 ; 2,95), à 0,10 m de K, d'après la première sortie où il couvrait dès le pas 1) peut bouger de quelques centimètres ; ce ne serait pas un défaut, le nombre du tableau serait à remplacer. S57 : « désignations aux pas 1, 11, 21 et 31 », « A4 à chacune », « A6 écarté aux pas 11, 21, 31 ». S35, 30 m : « place de départ de B4 (70,50 ; 0,00) », temps 2,114 et 1,818 s. Tout autre ÉCART est à rendre à `design-tactique` ; une erreur Python, à moi.
5. CE QUE LA SORTIE DOIT MONTRER, lignes À REPORTER : pas de pose de A4 et A6 dans S57 (les 33 et 34 comprenaient l'échange) ; variante `ligne` : les deux pas de retour à hauteur du ballon (écrits à la main : vers 26 et 31 ; le programme contrôle « environ 5 pas gagnés » à 2 près) et une ligne À LIRE sur la borne des 15 m ; S58 : place de A5 avec la couverture au pas 2 ; S35, 30 m : de combien A10 a avancé à la tête et où est B4.
6. FICHIERS : `/home/user/jeu-gestion-foot/specs/moteur-de-match/calculs/compensation_tete_tir.py` (modifié, non lancé) ; `/home/user/jeu-gestion-foot/memoire/seances/2026-12-13-principes-suivants/design-technique.md` (section « Tour 3 »). Lus sans y toucher : `/home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md`, `/home/user/jeu-gestion-foot/specs/moteur-de-match/calculs/compensation_tete_tir-sortie.txt` (sortie de l'ancienne version, à remplacer au prochain lancement).

### Note du CEO (2026-12-13)

Sortie du tour 3 : 5 ÉCART, tous des nombres et aucune règle. Les désignations de S57 ont lieu tous les 5 pas (1, 6, … 36), et non aux pas 1, 11, 21, 31 ; A4 reste le seul désigné et A6 est écarté à chacune. La place de A5 dans S58 est (5,96 ; 2,84), à 0,06 m de K, comme le rapport l'avait annoncé. Le CEO a reporté ces nombres du programme dans la spec et dans les attendus du programme. Relancé : « RÉSULTAT : aucun écart. » Les problèmes (a) à (c) de la ligne 3 restent ouverts pour design-tactique ; ce sont des lectures, sans défaut de logique.

## 2026-12-14 : anticiper la passe

### design-tactique

### Tour 1

1. POINT DE COUPE, comportement réel et source : un vrai défenseur intercepte en passant DEVANT le receveur ; il n'y va que s'il peut toucher le ballon avant lui, sinon il reste côté but et ferme le receveur à la réception (fiche 02 : D8 « fermer vite le receveur, sans s'engager au-delà du ballon », question 2 « le receveur rencontre le ballon » ; fiche 04 : G1 « côté but » ; fiche 03, repère 1 « on ne coupe que si on arrive à temps »). Aucune source lue ne dit où VISE celui qui anticipe quand le receveur vient au ballon (la fiche 07 ne traite que de la lecture) : règle la plus proche du vrai football, SANS SOURCE pour le point exact, point 96.
2. POINT DE COUPE, règle écrite (R104, bloc « Correction du 2026-12-14 », puis « La rencontre », « Pour quel receveur », « Le départ ») : on calcule d'abord la rencontre W du receveur X (son contact prévu selon R57 et 2.2h : premier point de la trajectoire de 2.2f où X, parti arrêté, sans réaction, arrive à temps ; à défaut D). Le retard e, le candidat (0 < e ≤ réaction) et le point C se cherchent tous les trois sur les seuls points strictement en amont de W (la comparaison du filtre « avant le receveur » de R57) ; l'arrivée D et la clause « à l'arrivée, le receveur » ne servent plus ici ; plus de « à défaut D ». Qui ne peut pas passer devant ne part pas. Conséquence dite dans la spec : candidats plus rares (le marqueur placé derrière son joueur ne l'est presque plus), donc moins de départs : une suite de la règle, pas un but.
3. LECTURE DU PASSEUR (2.2f) : oui, même défaut. `LaLigneDePasse` compte encore les points entre W et D et la clause « à l'arrivée, le receveur » : le passeur juge fermées des lignes que le receveur ouvre en venant au ballon (il renonce à des passes jouables). À faire dans une tâche à part, non écrite ici : arrêter aussi la trajectoire de 2.2f à la rencontre (même calcul partagé) et revoir la clause « à l'arrivée » ; cela change tous les matchs, S12, S13 et les ordres de grandeur de 2.2f, et demande une décision de Raphaël (rien avant l'étape 2 complète, sauf défaut de logique : c'en est un). En attendant, passeur et défenseur ne lisent pas tout à fait la même ligne ; c'est écrit dans la spec.
4. PRENEUR : aucune source ne tranche (fiches 04 et 05 : « marquer, couvrir, défendre le but » ; fiche 02, D5 : ne quitter son joueur que pour une zone plus dangereuse ; rien sur ce pari). Proposition écrite dans R104 « Qui lit », marquée À VALIDER PAR RAPHAËL, point 97 : en zone de danger, un preneur ne lit que la passe vers l'attaquant qu'il garde, jamais vers un autre. Autres choix donnés : (a) un preneur ne lit jamais ; (b) il lit tout (le code du 14).
5. FIN DE PÉRIODE : écrit dans R105 « Fins sans attendre » : au dernier pas d'une période, toute marque ouverte tombe et écrit un événement `anticipation` d'issue `interrompue`, daté de ce pas, avant l'effacement ; test de sens 12 (autant de lignes `anticipation` que de marques posées). Les empreintes des matchs concernés changent.
6. SITUATIONS (lignes S55 et S56 du tableau, nombres à la main) : la place du 13 ne donne plus de candidat (retard à la coupe 1,163 s), elle devient la variante `derriere` de S55 (il ne part sur aucune graine : le défaut corrigé, montré seul). Nouvelle S55 : B5 en (54 ; 3) ; retard de 2.2f 0,540 s, donc notes de A7 et chance de partir inchangées (0,0653 ; avance 0,0251 ; 0,623) ; rencontre de A10 en (56,02 ; 0) ; retard à la coupe 0,540 s ; C = (53,97 ; 0), 2,05 m en amont ; B5 à portée du ballon au pas 12, un à deux pas avant A10. Sans départ : le marquage R78 tire sa cible vers (56,16 ; 2,10), A10 contrôle. Nouvelle S56 : B5 en (54 ; 1,47) (`fort` : (54 ; 1,98)), mêmes notes (0,0382 contre 0,0402), chance 0,0217 inchangée, C = (52,90 ; 0), retour à la place de marquage (56,16 ; 1,03) ; relectures aux pas 6, 11, 16 décrites (plus de départ attendu : il est « déjà à l'heure ») ; la passe du pas 17 de l'ancienne scène n'est plus attendue, à confirmer car je n'ai pas pu la dérouler pas par pas. Tests de sens 4 et 7 replacés, tests 9 à 12 ajoutés.
7. VALEURS À VALIDER PAR RAPHAËL : aucune valeur de réglage nouvelle. Deux choix de comportement sans source, ajoutés après le point 95 : 96 (on ne part que si l'on peut passer devant le receveur ; autres choix : partir quand même pour le presser, ou viser le contact même) et 97 (preneur, ligne 4). Un écart à signaler : ma main met le contact de A10 au pas 14, le moteur du 14 l'a montré au pas 13 vers (56,2 ; 0) ; le programme tranchera.
8. À FAIRE PAR LA TECHNIQUE : `design-technique` refait `calculs/retarder_anticiper.py` (rencontre, retard à la coupe, C, places à retard égal du test 4, pas par pas après le départ avec R57, 2.2h, R78 et les relectures) ; `tech-moteur-ia` : calcul partagé avec l'option « arrêté à la rencontre », exclusion du preneur, événement de fin de période, fichiers `s55`, `s56`, variantes et nouvelle `s55-derriere`, tests 9 à 12, empreintes ; relevé du match 42 à refaire (signal, pas cible). Non touchés car hors consigne, à reprendre par le chef : la mention « pas encore dans agents.json » du tableau des réglages et `pas_fin` dans le modèle de données (CTO, lignes 7 et 4 (b)).
9. FICHIERS : modifié `/home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md` (section « Anticiper une passe » : bloc de correction, R104, précisions de lecture, R105, interactions, tests de sens ; lignes S55 et S56 ; points 96 et 97) ; créé `/home/user/jeu-gestion-foot/memoire/seances/2026-12-14-anticiper-la-passe/design-tactique.md`. Rien lancé, rien commité.
10. COMMENT VÉRIFIER (Raphaël, une fois codé) : `./simu situation s55 --graine 1` : le carré jaune 5 passe devant le 10 et touche le ballon le premier ; `./simu situation s55-derriere --graine 1` : placé derrière, il ne part pas. Dans la spec, chercher « Correction du 2026-12-14 » et « 96. ». Aucun élément de ce rapport ne vient de la mémoire utilisateur.

### design-technique

### Tour 1

1. VERDICT : codable. Rien n'a été lancé (je n'ai aucun outil pour exécuter) : le CEO doit lancer `python3 specs/moteur-de-match/calculs/retarder_anticiper.py` et me rendre la sortie. Trois précisions de lecture écrites sous R104 (aucune règle changée) ; deux points renvoyés à `design-tactique`, non bloquants : (a) une phrase restée de l'ancienne règle dans « Pour quel receveur » (« le marqueur du receveur entre par la clause à l'arrivée ») contredit le texte remplacé, à barrer ; (b) fin de période : une marque déjà jugée doit-elle tomber `juste` ou `interrompue` ? Lecture retenue : `juste` si jugée, `interrompue` sinon (comme le code pour les autres fins sans attendre).
2. CONTRADICTIONS : aucune avec R57, 2.2h, R78 ni la retouche de l'axe du 14, mais trois suites à connaître. R57 : la rencontre W est calculée par la formule (départ arrêté), alors qu'après la frappe la Physique cherche le point du receveur par la course lancée (2.1e) ; W est donc une estimation du défenseur, R57 et son filtre « avant le receveur » restent juges. Axe du 14 : le rôle « preneur » et l'attaquant gardé doivent entrer dans les rôles lus au pas L ; et un preneur, placé côté but par construction, ne sera presque jamais candidat : le point 97 aura très peu d'effet, à dire à Raphaël. 2.2f : un même joueur a désormais deux retards (celui de 2.2f pour les notes du porteur, le retard à la coupe pour être candidat) ; écrit.
3. CALCUL PARTAGÉ : la rencontre W est exactement l'ancien calcul du point de coupe appliqué au receveur (premier point où sa course départ arrêté, sans réaction, tient dans le temps du ballon ; à défaut l'arrivée). Aucune formule nouvelle : il suffit que les deux parcours existants de `LaLigneDePasse` (le retard, le premier point à temps) acceptent une borne « seulement les points d'abscisse strictement inférieure à s ». Sans borne : 2.2f inchangée, même empreinte. Avec s = abscisse de W : retard à la coupe (sans l'arrivée ni sa clause) et point C (sans « à défaut »). W ne dépend pas du défenseur : une fois par passe évaluée, gardé avec la trajectoire. La forme du code revient à `tech-architecte`.
4. PROGRAMME : `calculs/retarder_anticiper.py` refait, jamais lancé. Parties 0, S53, S54 recopiées sans retouche. S55 et S56 refaites : rencontre, retard à la coupe, C, places à retard égal du test 4 (cherchées par le programme), puis six scènes jouées pas par pas (S55 part, ne part pas, `derriere` ; S56 ne part pas, part à tort, `fort`) avec R57 lancée (fonctions de `course_sol.py`), 2.2h, le filtre, le contact de R58, R78 et une relecture avant chaque décision de A7. Il finit par « RÉSULTAT : aucun écart » ou par des lignes ÉCART. Limites écrites en tête : pas d'erreur de frappe, pas de bruit de A7, arrêt au premier contact ou quand A7 entre dans le rayon de sortie de B5. Risque : une erreur Python au premier lancement, à me rendre.
5. ÉCARTS ATTENDUS (à la main, le programme tranche) : au centimètre, la trajectoire que je recalcule donne W en (56,01 ; 0) et non 56,02, C en (53,96 ; 0) et non 53,97, le C de S56 en (52,88 ; 0) et non 52,90, la course de A10 1,049 s et non 1,046 ; places du test 4 vers 1,464 / 1,677 / 1,986 (écrit 1,47 / 1,68 / 1,98, tolérance d'un centimètre : à écrire à trois décimales dans les fichiers).
6. ÉCARTS ATTENDUS (suite, plus importants) : S55, B5 part : au pas 3, R57 lui donne un point plus tôt que C grâce à ses deux pas d'élan (Q_10 vers (52,88 ; 0)) : contact probable au pas 11, pas au pas 12 ; le sens ne change pas (il passe devant, plus nettement). S56, relecture du pas 6 : B5, encore à 1,3 m de la ligne, pourrait rester candidat avec un retard à peine positif et une chance presque nulle, là où la spec écrit « plus candidat ». S56, part à tort : à la fin du pas 9 je trouve 1,7 m de sa place (écrit 1,5 environ), presque arrêté sur C.
7. ÉCART CONNU (contact de A10 au pas 14 à la main, 13 dans le moteur) : explication probable, non prouvée : l'erreur de frappe. Sans erreur, A10 choisit « attend » et touche au pas 14 vers (56,28 ; 0) ; pour toucher au pas 13 en (56,2 ; 0), il suffit d'un ballon plus rapide de 1,4 % environ (il manque 0,2 m au pas 13). Le programme rejoue la scène avec huit vitesses de frappe (de −3 % à +5 %) pour le montrer.
8. À FAIRE PAR LA TECHNIQUE (`tech-moteur-ia`, après le lancement du programme) : la borne dans `LaLigneDePasse` et la rencontre gardée par passe ; candidat et « un seul par lecture » sur le retard à la coupe ; C sans « à défaut » ; rôle preneur et attaquant gardé dans les rôles lus ; événement de fin de période, `pas_fin` = dernier pas, place de la ligne à confirmer par `tech-architecte` (proposé : avant `ballon_mort`) ; exposer l'abscisse de la rencontre pour le test 10 ; fichiers `s55`, `s56`, variantes, `s55-derriere` aux places du programme ; tests 9 à 12 ; empreintes.
9. FICHIERS : modifiés `/home/user/jeu-gestion-foot/specs/moteur-de-match/calculs/retarder_anticiper.py` (refait), `/home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md` (note « RELECTURE TECHNIQUE — 2026-12-14 » avant R104 ; trois précisions de lecture ; `pas_fin` sous « Demandes à la Technique »), `/home/user/jeu-gestion-foot/specs/modele-de-donnees.md` (6.4, `anticipation` : `pas_fin` et `interrompue` ; ligne d'historique du 14) ; créé ce fichier. Non touchés : les lignes S55 et S56 du tableau (à corriger par `design-tactique` sur la sortie du programme), la mention « pas encore dans agents.json ».
10. COMMENT VÉRIFIER (Raphaël) : lancer la commande de la ligne 1 depuis la racine du dépôt ; la dernière ligne doit dire « RÉSULTAT : aucun écart », ou donner un nombre d'écarts à comparer aux lignes 5 et 6 ; dans le tableau « S55, B5 part », le motif de B5 passe de `anticipation` à `interception` au pas 3 et la scène s'arrête avant le pas 14. Aucun élément de ce rapport ne vient de la mémoire utilisateur.

## 2026-12-14 : retouche de l axe

### design-tactique

### Tour 1

1. CONSTAT DE RAPHAËL, la cause : confirmée à la lecture de la règle, rien lancé. R101 donne au couvreur le point K « en entier » et R100 dit « un fermeur ne marque plus » ; aucune ne regarde si le joueur tenait un attaquant (le point 50 l'annonçait comme conséquence (a)). Calcul à la main dans la nouvelle S60 : le second attaquant se retrouve à 8,12 m du défenseur le plus proche.
2. CONSTAT DE RAPHAËL, le comportement réel et sa source : près du but l'ordre des tâches est « marking, covering and defending the goal » (G4 ; H1 de la fiche 05), donc marquer avant couvrir ; le premier sort, le deuxième couvre, le troisième équilibre (G3 ; D1 fiche 02) ; le milieu opposé rentre (G1), un milieu peut revenir (C3), tous reviennent en sprint (C1) ; sans soutien le premier retarde (G3) ; sortir couvrir « libère de l'espace ailleurs » (C2). Fiabilité moyenne (manuels, aucune mesure). **Rien ne tranche qui prend le second attaquant** (fiche 05 : « non trouvé ») : la règle qui suit est la plus proche du vrai football que je sache écrire, **sans source pour le choix du joueur** (point 90).
3. CONSTAT DE RAPHAËL, la règle (R101, « preneurs ») : en zone de danger, chaque attaquant autre que le porteur, du plus proche du but au plus éloigné, est gardé par le défenseur le plus proche (8 m au plus, rayon de R78 réemployé) ; ce preneur ne peut être ni couvreur ni fermeur, et serre de plus près (65 % du chemin au lieu de 30 %, la consigne `serrage_marquage` garde son effet). Le couvreur se choisit parmi les joueurs libres (milieu ou latéral qui redescend) ; s'il n'y en a pas, personne ne couvre et le défenseur sorti retarde (R102, non retouchée). Ordre des rôles écrit dans R97 : désigné, preneurs, couvreur, fermeurs.
4. ALLURE : preneurs, couvreur, fermeurs et ligne qui redescend courent (allure 1 quand le ballon est entré de 3 m dans la zone), source C1 « sprint back to mark, cover and defend their goal » et D1 ; point 56 mis à jour. **À dire tel quel** : à 50 d'attributs un joueur n'atteint l'allure du trot (4,9 m/s) qu'après 3 m et en met 2 à freiner ; sur moins de 5 m la correction ne change rien, dans S50 (6,2 m) elle gagne moins d'un pas, dans S60 (10,6 m) environ 0,2 s. Le « ils sont en route, pas posés » du CTO ne vient donc pas surtout du trot, mais de la distance et du ballon qui bouge : à mesurer, pas à compenser.
5. BALLON PLUS BAS QUE LA LIGNE : (a) R99 : la ligne descend avec le ballon, d'un seul tenant, en courant, jusqu'à 5,5 m de son but au plus bas (sources du sens : G1 « get back goal-side », C1, G5 ; le plancher de 5,5 m est sans source, point 92) ; pas d'effet sur le hors-jeu, le ballon étant alors sous la ligne. (b) R100 : la condition « uT < uB » est retirée (elle supprimait tout fermeur et divisait par zéro à hauteur égale) ; un joueur visé à hauteur du ballon ou plus haut ferme la moitié du but de son côté ; le recul de 1 m se mesure depuis la ligne ; un fermeur ne se place jamais plus près du ballon que le couvreur (point 93).
6. AUTRES, le risque (i) du CTO : en partie seulement. Le couvreur peut désormais être un milieu ou un latéral ; mais avec le rayon de fermeture de 8 m (sans source, non retouché) les fermeurs restent surtout les deux centraux, et si l'un sort pendant que l'autre garde un attaquant il n'y a aucun fermeur : un vrai deux-contre-deux jusqu'à l'arrivée du couvreur (G3). Je n'agrandis pas les 8 m sans mesure.
7. AUTRES, le vol d'un tir : pas un défaut de logique établi, rien n'est changé (point 94). Continuer à fermer pendant qu'un tir part n'est pas « ce qu'aucun vrai joueur ne ferait », et aucune source ne décrit ce moment. Hors de ma spécialité, signalé : R55 contre à coup sûr tout tir passant à 0,5 m d'un joueur, sans tirage ni attribut. Non traités non plus : le défaut (ii) du CTO (corps du désigné rarement dans le triangle), `Couvrir()` hors zone, et un saut de cible quand un attaquant franchit les 25 m (limite connue, écrite).
8. SITUATIONS (nombres faits à la main, à confirmer par `calculs/proteger_axe.py`) : S49 inchangée ; S50 et S51 mêmes positions, joueurs en course (moins d'un pas et un pas de gagné) ; S50 reçoit la variante `ballon-bas` (ballon en (6 ; 10) : la ligne descend de u = 8 à 6, les centraux se posent en (5,00 ; 4,93) et (5,00 ; 1,63), avant ils restaient 2 m plus haut que le ballon) ; **nouvelle S60 `axe-second-attaquant`**, le schéma de Raphaël : A4 cadre en (14,07 ; −2,46), A5 garde B10 en (10,14 ; 4,35) à 2,49 m de lui, le milieu A6 redescend couvrir en (10,10 ; −1,89) vers le pas 30 ; variante `sans-prise` : B10 seul à 8,12 m ; variante `passe` : A5 n'a que 0,59 m à faire pour cadrer B10, contre 6,80 m avant.
9. VALEURS À VALIDER PAR RAPHAËL (points 90 à 94, à la suite du 89, plus le 56 mis à jour) : 90 qui reste avec le second attaquant (sans source) ; 91 `axe.part_prise` = 0,5, seule valeur nouvelle (sans source) ; 92 la ligne pas plus haut que le ballon, plancher 5,5 m (sans source) ; 93 qui peut fermer (limites sans source) ; 94 ne rien changer pendant le vol d'un tir ; 56 pleine vitesse (sourcé).
10. À FAIRE PAR LA TECHNIQUE : relecture par `design-technique` et mise à jour de `calculs/proteger_axe.py` (S60, `ballon-bas`, non-régression des positions de S49 à S51) ; la valeur `axe.part_prise` ; un interrupteur de test « sans la retouche du 14 » ; pouvoir dire dans une situation qui est membre de la ligne et qui la mène ; aligner S51 (A5 hors de la ligne). **Mesures à ajouter au relevé « Défense des tirs » avant de juger (CTO, 9 (i))** : triangle une seconde avant le tir ; au tir, joueurs en `cadrage`, `couverture`, `fermeture_axe` et distance restante jusqu'à leur cible ; temps entre réception et frappe ; part des tirs avec le ballon plus bas que la ligne ; pour chaque contre, équipe, motif et distance du contreur à la trajectoire au départ. Trois de plus pour le constat : distance du tireur au défenseur le plus proche une seconde avant sa réception ; part des tirs pris juste après une passe reçue dans la zone ; nombre d'attaquants à garder sans preneur.
11. COMMENT RAPHAËL VÉRIFIE, une fois codé : `./simu situation s60 --graine 1` (une pastille devant le porteur, une contre le second attaquant, une troisième qui redescend derrière la première), puis `s60-sans-prise` (le second attaquant est seul), puis `./simu rejouer --graine 42`, case « Cône du tir » : le schéma « passe à l'attaquant seul, but » doit devenir rare. Aucun seuil de buts ni de tirs.
12. FICHIERS : modifié, `/home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md` (bloc « Retouche du point d'arrêt (2026-12-14) » avant R97 ; R97, R99, R100, R101, ordre d'application, vol d'un tir, demandes à la Technique ; lignes S49 à S51 et S60 ; valeur `axe.part_prise` ; point 56 ; points 90 à 94) ; créé, ce fichier. Aucun code, aucun commit. Mémoire : rien utilisé, rien à signaler.

### Tour 2

1. CORRECTION, la cause : le défaut est réel et il vient de moi. « F à dK (6 m) ou plus du ballon : jamais plus près que le couvreur » (tour 1, sans source, point 93) ne peut pas tenir avec « 1 m au plus sous la ligne » : le couvreur n'est pas borné par le recul, le fermeur l'est ; ligne à moins de 5 m derrière le ballon, il s'arrêtait en route, hors du triangle.
2. CORRECTION, la règle (R100, même retouche unique) : F redevient le point de la ligne de tir le plus proche du joueur, comme le moteur du 13 ; seul plancher gardé, `defense.distance_cadrage` (2 m, valeur existante, aucune valeur nouvelle), nécessaire depuis que « uT < uB » est retirée (sinon le point le plus proche d'un joueur visé à hauteur du ballon serait le ballon lui-même). Sources du sens : « défendre le but » avec des corps entre ballon et but (G4, G1), « the nearest defender needs to get across and close down the space » (G1), G6 ; aucune source ne demande 6 m ; **le plancher de 2 m est sans source (point 95)**. Non touchés : preneurs, couvreur libre, allure, ligne qui descend (uL), q mesuré depuis la ligne, `axe.recul_max`.
3. PROBLÈMES 2 ET 3 : (2) preneur choisi sur la position visée : voulu (tous les rôles du bloc se donnent ainsi, et il court), la règle ne change pas, c'est la mesure qui doit lire les positions réelles (attaquants dont le preneur est réellement à plus de 8 m ; distance réelle tireur-preneur une seconde avant la réception). (3) S60 `passe` : voulu tel qu'écrit, pendant le vol A5 reste preneur de B10, A4 garde B9, A6 libre vient fermer ; 0,59 m et 6,80 m sont une géométrie à la réception, pas des pas : la ligne S60 le dit, les pas se lisent dans le jeu.
4. LECTURES (a) ET (b) : (a) confirmée (« uL < uM à ce pas et position réelle plus haute que uL »). (b) sans objet : la phrase est retirée ; le plancher de 2 m vaut pour F seulement, la cible retenue par q ou h peut être plus près du ballon.
5. NOMBRES CHANGÉS (à la main, à confirmer par le programme) : « ligne proche du ballon », ligne à 6, 5, 4, 3, 2 m : A4 vise (7,47 ; −0,85), (8,45 ; −0,72), (9,44 ; −0,60), (10,42 ; −0,47), (11,40 ; −0,34), les cibles du 13, toutes dans le triangle ; cas ajouté à 1 m : (12,02 ; −0,26), le plancher joue (le 13 : (12,39 ; −0,21)), dans le triangle. « Même côté » : A5 (9,53 ; −0,58), A4 (8,73 ; 0,69), comme le 13, dans le triangle. `ballon-bas` : A5, F = (4,02 ; 6,10), écart 2,22 m, q = 0,51, **cible (5,00 ; 5,61)** au lieu de (5,00 ; 4,93) ; A4 inchangé (5,00 ; 1,63). S49, S50 (base et variantes), S51, S60, frontière, ballon excentré : rien ne change.
6. À DIRE TEL QUEL : dans `ballon-bas` les deux centraux **restent hors du triangle**, je ne l'ai pas corrigé. A5 va maintenant vers le ballon (le tour 1 l'en éloignait), mais ballon en (6 ; 10) et ligne à sa hauteur, le triangle 1 m sous la ligne ne fait que 1,2 m de large, à 2 m du ballon : c'est la place du défenseur désigné (au cran 3, A5 sort et y est), et y faire glisser un central de 3 m est le geste écarté au tour 3 (G3, G5, H1) ; sans source pour faire autrement, autre choix écrit au point 95 (c). Limite notée : ligne à moins de 2 m et désigné présent, fermeur et désigné peuvent viser deux points à moins de 0,5 m (déjà vrai le 13).
7. VALEURS À VALIDER PAR RAPHAËL : **95**, à quelle distance du ballon un défenseur peut venir fermer la ligne de tir (2 m, sans source ; autres choix : aucun plancher pour celui qui est sous le ballon ; garder 6 m et laisser descendre sous la ligne ; laisser un central glisser au premier poteau) ; le 93 est corrigé à sa place (phrase des 6 m barrée). Il regarde : sortie du programme, bloc « Ligne proche du ballon », « dans le triangle : oui » partout ; puis le match 42, case « Cône du tir ».
8. FICHIERS : modifié, `/home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md` (bloc « Décision du tour 2 de la retouche » après les précisions du 14 ; R100, définition de F ; lignes S50 et S60 ; points 93 et 95 ; demandes à la Technique (6) à (8) : programme, mesure sur positions réelles, interrupteur) ; ce fichier. À faire par `design-technique` : `calculs/proteger_axe.py` (plancher à la place de dK, nombres ci-dessus), jamais relancé depuis. Aucun code, aucun commit. Mémoire : rien utilisé, rien à signaler.

### design-technique

### Tour 1

1. VERDICT : la retouche est codable avec le code actuel (`ProtegerLAxe.cs`, `Cibles()`), moyennant neuf lectures écrites dans la spécification, **sauf un point à faire trancher par `design-tactique` avant le code** (ligne 4). **Je n'ai rien pu lancer : le programme est écrit, jamais exécuté ; au CEO de le lancer.**
2. RETOUCHES FAITES (spécification, bloc « RELECTURE TECHNIQUE — 2026-12-14 » et « Précisions du 2026-12-14 », juste après le bloc de la retouche ; aucune règle changée) : où cela se branche (R78 pour tous, puis preneurs à partir de `U0`/`V0`, couvreur, fermeurs, R75 ; le rôle gardé jusqu'à l'allure) ; preneur au cran 1 (k = 0, la cible se calcule quand même) ; « porteur » lu comme dans R78 ; dK calculé même sans couvreur, l'écart lu sur le F borné ; q sans ligne = formule du tour 3 ; uL dans R77 ; l'interrupteur « sans la retouche du 14 » éteint tout ce qui est daté du 14 (condition « uT < uB » remise comprise).
3. RETOUCHES FAITES, suite : deux lectures à confirmer par `design-tactique`, non bloquantes : (a) allure du « membre de la ligne qui descend » lue comme « uL < uM et position réelle plus haute que uL » ; (b) la phrase « un fermeur ne se place jamais plus près du ballon que le couvreur » ne vaut que pour F : dans `ballon-bas`, A5 se pose à 5,17 m du ballon pour dK = 6 m (retenu par q). `specs/modele-de-donnees.md` : `axe.part_prise` ajoutée ; aucun champ, aucun motif nouveau.
4. PROBLÈME DE FOND 1 (le plus lourd) : « F à dK (6 m) ou plus du ballon » se heurte à `axe.recul_max` (1 m). Dès que la ligne est à moins de 5 m environ derrière le ballon, le fermeur ne fait qu'une part du chemin et s'arrête **hors du triangle**, là où le moteur du 13 l'y amenait. À la main : ballon en (14 ; 0), central visé en (10 ; −4,9) : avant (9,44 ; −0,60), dans le triangle ; après (9,00 ; −2,79), hors du triangle. « Rien n'y change » n'est vrai que pour S50 (ligne à 6 m) ; le cas « deux fermeurs du même côté » du tour 3 change (A5 de (9,53 ; −0,58) à (9,00 ; −2,44) environ). La retouche peut donc retirer des corps de la ligne de tir dans le cas le plus courant près de la surface.
5. PROBLÈMES DE FOND 2 et 3 : (2) le preneur est choisi sur sa position visée, pas réelle : un attaquant peut « avoir un preneur » encore à 15 m de lui, et la mesure « attaquants sans preneur » ne le verra pas ; (3) S60 `passe` : pendant le vol de la passe il n'y a ni porteur, ni désigné, ni couvreur (A4 devient preneur de B9, A6 redevient libre) ; les 0,59 m et 6,80 m supposent les joueurs posés ; le programme ne rejoue aucune passe, ces pas viendront du jeu.
6. CE QUE LA SORTIE DOIT MONTRER : `python3 specs/moteur-de-match/calculs/proteger_axe.py`, depuis la racine ; dernière ligne « RÉSULTAT : aucun écart ». S49 à S51 sont rejouées **avec** la retouche : toutes leurs lignes de position CONFORME, plus « les deux cibles sont exactement celles du moteur du 13 » ; les pas de pose (13 contre 14) sont des lignes À REPORTER, à recopier dans le tableau des situations.
7. CE QUE LA SORTIE DOIT MONTRER, S60 : A4 `cadrage` en (14,07 ; −2,46), A5 preneur `marquage` en (10,14 ; 4,35) à 2,49 m de B10, A6 couvreur en (10,10 ; −1,89), aucun fermeur, A4 désigné du pas 1 au pas 50 ; `sans-prise` : A5 en K, B10 à 8,12 m du plus proche ; `passe` : 0,59 m contre 6,80 m (géométrie seule). À REPORTER : pas de pose de A6 en courant et en trottinant (à la main : 30 et 32), distance mini A6-porteur (2,5 m).
8. CE QUE LA SORTIE DOIT MONTRER, `ballon-bas` et cas : uL = 6, A5 puis A4 fermeurs, cibles (5,00 ; 4,93) et (5,00 ; 1,63), hors du triangle ; avant la retouche (8 ; 0,90) et (8 ; 5,10). Frontière et ballon excentré : « la retouche n'y change rien » CONFORME. « Même côté » : CONFORME sur le moteur du 13, puis À REPORTER avec la retouche. Bloc « ligne proche du ballon » : cinq lignes À REPORTER qui chiffrent le problème de fond 1 (triangle oui/non, avant et après).
9. Si une ligne ÉCART ou une erreur Python apparaît, me rendre la sortie entière : plusieurs contrôles sont à 5 mm de la tolérance de 6 mm (nombres de la spécification arrondis au centimètre), un ÉCART peut n'être qu'un arrondi. Mémoire : rien utilisé, rien à signaler.
10. FICHIERS : modifiés, `/home/user/jeu-gestion-foot/specs/moteur-de-match/calculs/proteger_axe.py` (deux moteurs, 13 et 14 ; S60, `ballon-bas`, cas), `/home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md` (note de relecture et précisions du 14, rien d'autre), `/home/user/jeu-gestion-foot/specs/modele-de-donnees.md` (une phrase) ; créé, ce fichier. Aucun code du jeu, aucun commit.

### Tour 2

1. VERDICT : R100 corrigée est codable telle qu'écrite (F = point le plus proche du segment [B, G*], pris à `defense.distance_cadrage` ou plus de B, G* si le segment est plus court ; écart lu sur ce F ; q inchangé). **Je n'ai rien pu lancer : le programme est mis à jour, jamais exécuté dans cette version ; au CEO de le lancer.** J'ai refait à la main, en géométrie, tous les nombres de la ligne 5 de `design-tactique` : je retrouve les mêmes, aucun désaccord.
2. RETOUCHES : dans `proteger_axe.py`, une seule ligne de calcul change (`fermeture` : le plancher de F passe de dK à `defense.distance_cadrage`) ; le moteur du 13 (`retouche=False`) n'est pas touché. Les nombres de la ligne 5 passent de À REPORTER à CONFORME / ÉCART : `ballon-bas` (A5 : écart 2,22, F (4,02 ; 6,10) à 4,37 m, q 0,51, cible (5,00 ; 5,61), posé au pas 40 ; A4 inchangé), « même côté » (A5 (9,53 ; −0,58), A4 (8,73 ; 0,69), exactement le 13, dans le triangle), « ligne proche du ballon » de 6 à 1 m (cas à 1 m ajouté). Dans la spécification, mes précisions 4, 5 et 9 du 14 disaient encore « dK » : mises à jour (plancher de 2 m, pour F seulement ; l'interrupteur l'éteint aussi), aucune règle touchée. `specs/modele-de-donnees.md` : rien à changer (aucune valeur nouvelle).
3. PROBLÈMES : aucun bloquant. Trois choses à savoir : (a) plusieurs contrôles sont proches de la tolérance de 6 mm parce que la spécification arrondit au centimètre (à la main : ligne à 5 m, v = −0,7249 écrit −0,72 ; ligne à 5 m, u = 8,4543 écrit 8,45 ; q de A5 = 0,5059 écrit 0,51) : un ÉCART là serait un arrondi, pas une règle fausse ; (b) la distance de la cible de A5 au ballon (4,51 m, à la main 4,505) reste une ligne À REPORTER, trop près de l'arrondi pour être contrôlée ; (c) le pas où A5 se pose dans `ballon-bas` n'est pas calculable à la main (il était 15 pour 3,57 m ; il a maintenant 3,98 m à faire) : le programme le dira, seul « posé au pas 40 » est contrôlé.
4. CE QUE LA SORTIE DOIT MONTRER : `python3 specs/moteur-de-match/calculs/proteger_axe.py` depuis la racine ; dernière ligne « RÉSULTAT : aucun écart ». Bloc « Ligne proche du ballon » : six lignes (6 à 1 m), chacune avec « cible de A4 » CONFORME ((7,47 ; −0,85), (8,45 ; −0,72), (9,44 ; −0,60), (10,42 ; −0,47), (11,40 ; −0,34), (12,02 ; −0,26)), « A4 et A5 sont dans le triangle » CONFORME, et « exactement les cibles du moteur du 13 » CONFORME de 6 à 2 m ; à 1 m : « le moteur du 13 visait (12,39 ; −0,21) », « F est à 2 m du ballon », « recul 0,98 » CONFORME. Bloc « même côté » : sept lignes CONFORME de plus avec la retouche. `ballon-bas` : « cible de A5 … 5,61 » CONFORME, toujours « ils ne sont pas dans le triangle » CONFORME (voulu, point 95).
5. CE QUE LA SORTIE DOIT MONTRER, le reste ne bouge pas : S49, S50 (base, `cran-3`, `sans-axe`), S51, S60 et ses variantes, frontière, ballon excentré : mêmes lignes CONFORME et mêmes valeurs À REPORTER que dans `proteger_axe-sortie.txt` ; seuls deux libellés de S50 changent (« au-delà du plancher de 2 m », « le plancher de F est defense.distance_cadrage : 2,00 »). En cas d'ÉCART ou d'erreur Python, me rendre la sortie entière. Mémoire : rien utilisé, rien à signaler.
6. FICHIERS : modifiés, `/home/user/jeu-gestion-foot/specs/moteur-de-match/calculs/proteger_axe.py`, `/home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md` (précisions 4, 5 et 9 du 14 seulement), ce fichier. Aucun code du jeu, aucun commit.

## 2026-12-15 : designation cadrage

### design-tactique

### Tour 1

**(1) Pourquoi la règle d'aujourd'hui laisse passer le cas.** Lu dans la spec et dans `LeDefenseurDesigne.cs` :
- **Le filtre de R75 se lit sur la distance au porteur.** A3, à 13,5 m, n'est pas candidat (le rayon vaut 8 m au cran 3). Le rang de R106 ne fait que départager des candidats : seul A7 l'est, il est dépassé, il est donc repris « faute de mieux ».
- **Le cas (e) attend que le porteur soit à 8 m du central.** Il exige qu'un partenaire non dépassé ait le porteur dans son propre rayon.
- **La grandeur comparée est le temps d'accès au porteur, sur la photo immobile.** Le poursuivant, juste derrière le porteur, paraît rapide. Et la mesure ne voit pas que le porteur s'éloigne de lui et va vers le central.
- **Le central garde son rôle.** A3 couvre (R79), la ligne s'aligne (R77).

**(2) La règle proposée (R115).**
- **Le point à tenir.** K(t) est le point de cadrage de R76, calculé sur le porteur prolongé selon sa vitesse : P + V × t, arrêté aux lignes du terrain.
- **La grandeur comparée.** t_J est le plus petit multiple de 0,1 s tel que la course de J, départ arrêté (durée de R75 et R7), jusqu'à K(t) dure au plus t. On ne compte pas de réaction, et on ne retire pas `controle.rayon`.
- **Les deux rangs.** Rang 1 : la course jusqu'au point de rencontre est au plus égale au rayon de sortie du joueur. Rang 2, faute de mieux : il a le porteur dans son rayon (le test d'aujourd'hui).
- **Le choix.** Le plus petit t, d'abord dans le rang 1 ; à égalité, le désigné en place, puis la plus courte course, puis le plus petit numéro.
- **Le cas (e) relu.** Une nouvelle désignation est faite dès que le désigné n'est pas de rang 1 et qu'un autre joueur l'est. Les cas (a) à (d) et les exclusions de R75 ne changent pas.
- **Le reste.** Le rang « dépassé » et l'écartement du couvreur disparaissent quand R115 est allumée : la course vers le point côté but les rend inutiles, et les garder contredirait la règle. Couverture et alignement restent ceux de R79, R101 et R77 : aucune contradiction possible avec le cas (d).
- **Les sources.** D1 et D4 (fiche 02) : « le plus proche » presse, et le défenseur passé se retourne pour presser de nouveau (« double press »). G1 (fiche 04) : « goal-side », « the nearest defender needs to get across » ; repères 1 et 4 : le point sur la ligne porteur-but, « le plus proche de la ligne ballon-but prend sa place ».
- **Ce qu'aucune source ne dit.** Comment choisir le premier défenseur quand plusieurs peuvent sortir (fiche 05, question 3 : « non trouvé »). R115 est donc une règle de conception, et la question précise est posée à la Recherche (texte dans la spec, fin de la section R115).
- **Le va-et-vient.** Aucune marge n'est ajoutée. La règle reprend les désignations à période fixe, le cas (e) ne peut pas se déclencher à chaque pas, et le désigné en place garde la place à égalité, au pas près. Un échange aller-retour demande donc un vrai changement de direction du porteur. Ce n'est pas une preuve générale : un compteur « allers-retours » surveille ce point.

**(3) Ce qui est écrit dans la spec.**
- R115 avec ses 12 cas limites, après R114.
- Un renvoi sous R75 et un sous R106.
- La situation S63 `milieu-depasse` : milieu dépassé, central non dépassé, avec les variantes `sans-regle`, `arret`, `arret-sans-regle` et `miroir`.
- Les tests de sens 16 à 24.
- Le programme `calculs/designation_cadrage.py`, jamais lancé.

Attendu à la main :
- **S63** : A7 est désigné au pas 1 (rang 2). Au pas 2, A3 est désigné par le cas (e) relu : t = 15 pas, rencontre en (40 ; 0), course de 4,24 m. A7 ne rattrape le point qu'en 76 pas. Sans la règle, A3 ne sort que vers le pas 10.
- **S57** : inchangée (A4 15 pas, A6 16 pas).
- **S62** : A4 est désigné au pas 2 au lieu du pas 4.

**(4) Les empreintes.**
- **Interrupteur propre** proposé : `SansAccesAuPointDeCadrage`. `SansTacleNiDribble` n'est pas étendu : un test qui en a besoin empile les interrupteurs.
- **Inchangées, règle éteinte :**
  - l'interrupteur seul : les empreintes de match des graines 42 et 18 du code d'aujourd'hui (à recopier par le CEO), et toutes les situations ;
  - `SansCompensation` + l'interrupteur : graine 42 `a31f.2919.28da`, graine 18 `e392.8343.3336` ;
  - `SansTacleNiDribble` + ce qu'il empile aujourd'hui + l'interrupteur : `23da.9090.8cd2` et `bb27.28cf.bbce` ;
  - les variantes `s57-sans-compensation` et `s62-sans-compensation` éteignent aussi R115.
- **Changent, règle allumée :** les graines 42 et 18, S62, S63.
- **Peuvent changer, à relancer et à expliquer :** S05, S29, S30, S31, S32, S53, S54, S57, S62 `seul`.

**(5) Les points sans source, numérotés 106 à 111 dans la spec.**
- 106 : un joueur derrière un porteur arrêté peut sortir s'il arrive le premier devant (écart avec la lettre de la phrase de Raphaël).
- 107 : la prévision suppose que le porteur garde sa vitesse.
- 108 : `effort_pressing` devient « jusqu'où le joueur va au-devant » du porteur.
- 109 : la cible du désigné reste celle de R76 ; viser le point de rencontre serait une autre règle.
- 110 : l'interdiction faite au couvreur de reprendre la place est retirée (remplace le point 87).
- 111 : pas de réaction ni de vitesse de départ comptées, pas de contournement du porteur.

**Les compteurs à ajouter** (signaux, jamais cibles) :
- cadreurs dépassés par pas, avec la définition du CEO (`compensation.marge`), en nombre et en part : ils doivent baisser, aucune valeur n'est visée ;
- la même mesure avec « un non-dépassé à 15 m » ;
- les désignations au rang 2 ;
- les relais par le cas (e) relu ;
- les allers-retours ;
- le test de logique 23, qui doit valoir 0.

FAIT : R115 écrite dans la spec (choix par le temps d'accès au point de cadrage, porteur prolongé, deux rangs, cas (e) relu, va-et-vient traité), avec S63, les tests 16 à 24, les compteurs et les points 106 à 111 ; programme de contrôle écrit.
FICHIERS : /home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md (renvois sous R75 et R106, section R115 avant « K. », ligne S63 du tableau, points 106 à 111) ; /home/user/jeu-gestion-foot/specs/moteur-de-match/calculs/designation_cadrage.py (nouveau) ; /home/user/jeu-gestion-foot/memoire/seances/2026-12-15-designation-cadrage/design-tactique.md.
COMMENT VÉRIFIER : lancer `python3 specs/moteur-de-match/calculs/designation_cadrage.py` depuis la racine du dépôt. On doit lire « RÉSULTAT : aucun écart » ; les lignes À REPORTER donnent le pas du relais sans la règle (S63 `sans-regle` et `arret-sans-regle`) et les pas de pose. Dans la spec, chercher « R115. » et la ligne « S63 ».
À VALIDER PAR RAPHAËL : les points 106 à 111 (surtout le point 106, le joueur derrière un porteur arrêté, et le point 108, le nouveau sens d'`effort_pressing`).
CE QUI RESTE :
- Le programme n'a pas été lancé (je n'ai pas d'outil pour l'exécuter), et les pas « vers 10 » et « vers 18 » sont faits à la main.
- La vitesse que la photo donne à un joueur « déplacé par la situation » est à confirmer par la Technique : sans elle, S62 et S63 ne montrent rien.
- Les empreintes du code d'aujourd'hui sont à recopier par le CEO.
- La question à la Recherche football est à poser.
- Note hors spécialité : la consigne cite la fiche 06 pour la compensation, mais la fiche 06 traite du dribble et du tir de loin ; la compensation est dans les fiches 04 et 05.

### design-tactique-tour-2

### Tour 2

**Ce qui était faux.** La spécification disait : « un aller-retour A → B → A demande que le porteur change de direction ». C'est faux. La Qualité l'a montré sur 21 cas, et j'ai réécrit le passage dans la spec (« Le va-et-vient : le texte du 15 était faux »). La règle a quatre défauts, le code aucun :
1. le départ arrêté ignore l'élan du candidat (cas B4/B3) ;
2. le seuil du rang 1 bascule au pas près ;
3. le désigné est jugé sur K alors qu'il coupe une ligne ou presse ;
4. le rang 2 compare des k irréalistes.

La protection 3 ne jouait qu'à k exactement égal ; or 15 des 21 cas sont des périodes, avec des k différents.

**La correction proposée (retouche du tour 2, aucune valeur nouvelle).**
- **(1) Temps d'accès lancé.** Une copie du joueur, avec sa position **et sa vitesse**, court vers M_k = K(k × 0,1) selon R8, avec freinage. t_J est le premier k où la copie est posée sur M_k. La course d_J est la **longueur du trajet** de la copie, demi-tour compris.
  - Appuis : la physique du moteur (R7, R8). Le précédent « élan ignoré » de R57, variante 2.1e. G2 : « freiner par petits pas », arriver équilibré (fiche 04).
  - Pour un joueur à l'arrêt, la course est la même qu'avant.
  - Le rang 1 se compare avec la constante de calcul que R8 a déjà (10⁻⁹ relatif), parce que d_J est une somme. Ce n'est pas un réglage.
- **(2) Le rang du désigné se lit sur sa propre cible**, calculée sur P(t) : K ou le point de R98 ; la ligne de coupe ; le porteur s'il presse couvert. L'option est déjà dans la photo.
- **(3) Le désigné garde la sortie tant qu'il n'est pas battu.** À une période, il reste désigné s'il est de rang 1, ou s'il est de rang 2 et que personne n'est de rang 1. Le relais par le cas (e) relu ne change pas.
  - Sources : D4, « le plus proche presse, le suivant ajuste » ; fiche 04, repère 4, « le remplaçant prend la place si le presseur est battu ».
  - Cela remplace la protection 3 et modifie le point 110.
- **(4) Au rang 2, le plus proche du porteur.** C'est la mesure de R75 d'avant R115, réaction comprise. Sources : D1 « the nearest player », D4 « double press ».
- **Le défaut 2 (seuil) n'est pas masqué.** On le mesure, et une question est posée à la Recherche football (point 116).

Pourquoi je n'ai pas mis de marge : le CTO l'a déconseillée, et aucune source n'en donne. La fiche 04 dit « seuil de déclenchement : sans source ».

**Alignements faits dans la spec.**
- Cas limite 3 : P(t) est borné coordonnée par coordonnée ; le porteur prolongé glisse le long de la ligne. Le test 28 fixe cette lecture.
- Test 17, ligne S63 et point 106 « ce qu'il regarde » : `arret-sans-regle` donne A7 seul, avec la même empreinte que `arret`. La scène ne montre aucun écart entre les deux règles, et je donne la raison.
- `sans-regle` : A3 est désigné au pas 11, pas « vers le pas 10 ». Corrigé dans le test 16, la ligne S63 et le point 107.
- Point 105 : l'empreinte de s50-ballon-bas est `319a.0f9a.b300` avec R115, et `a9df.88fd.acbd` avec `SansAccesAuPointDeCadrage`.
- Table de S62 : une note R115 (A4 au pas 2, empreinte `80ad.96cd.ec30`). Points 103 et 104 : « pas 4 » devient « pas 2 ».
- Le « + 1e-9 » du programme est retiré, ce qui le fait comparer comme le moteur ; c'est écrit sous « La mesure ».
- Le désigné en place gagne aussi les égalités au cas (b) : je confirme la lecture du code.
- Mentions périmées mises à jour : « rien n'est codé » (pour R115 du 15), « à créer avec la tâche de R115 », « jamais lancé » (pour les parties 1 à 3).
- Empreintes du 15 recopiées : R115 éteinte, R115 allumée, et les 16 situations changées.

**Le programme `designation_cadrage.py`.**
- Parties 1 à 3 : la règle du 15, inchangée, sauf les 1e-9 retirés et deux contrôles corrigés (A3 au pas 11 ; arret-sans-regle).
- Partie 4 (nouvelle) : S63, S63 `arret`, S57, S62 et S62 `seul`, rejouées avec la retouche. Elle doit donner les mêmes désignations aux mêmes pas, les mêmes positions au pas 40, 0 aller-retour et le test 23 à 0. Elle relève les nouveaux k.
- Partie 5 (nouvelle) :
  - les tests 18, 20 et 21 relus ;
  - les photos 25 (élan), 26 (pressing), 27 (coupe) et 28 (diagonale) ;
  - S64, une grille de 30 mises en place. Le programme retient la première où la règle du 15 reproduit le va-et-vient avec un porteur constant, et contrôle qu'elle n'en a plus avec la retouche.

**À ajouter pour le développeur.**
- Situation S64 `va-et-vient`, avec sa variante `regle-du-15`. Tests 25 à 30.
- Interrupteur `SansRetoucheDuVaEtVient` (nom proposé). Avec lui, le code redonne R115 du 15.
- Empreintes qui doivent rester identiques :
  - avec `SansAccesAuPointDeCadrage` : graines 1 `378c.c486.2da6`, 42 `5f64.729b.7f25`, 43 `4688.cbd5.6546`, 2026 `17e3.28a7.5430`, 18 `f75c.e36f.bc40`, et les 121 situations d'avant R115 ;
  - avec `SansCompensation` en plus : `a31f.2919.28da` et `e392.8343.3336` ;
  - avec `SansTacleNiDribble` en plus : `23da.9090.8cd2` et `bb27.28cf.bbce` ;
  - variantes `s63-sans-regle` `b884.df5f.89d9`, `s63-arret-sans-regle` `43f3.8425.9609`, `s57-sans-compensation` `b34b.4097.4e94`, `s62-sans-compensation` `ea53.1492.2e61` ;
  - avec `SansRetoucheDuVaEtVient` : toutes les valeurs de R115 du 15 (graine 42 `b318.a678.e3f9`, graine 18 `8708.c627.e00f`, etc.).
- Compteurs :
  - (h) les changements de désigné et le taux d'allers-retours pour 100 changements, sur les 5 graines ;
  - (i) le test du porteur figé du CTO, qui range chaque aller-retour en trois classes : porteur, cible ou course ;
  - (j) le détail de chaque aller-retour, hors du journal.
- Demandes à la Technique (f) à (k) : interrupteur, coût de la copie (`tech-performance`), vitesse et option du désigné lues dans la photo, joueur déplacé puis libéré (S64), tests manquants signalés par le CTO.

FAIT : correction du va-et-vient proposée sans valeur inventée (temps d'accès lancé, rang du désigné sur sa cible, garde de la sortie, rang 2 au plus proche), avec ses sources ; phrase fausse et protection 3 corrigées ; spec alignée sur le code.
Programme de calcul mis à jour (parties 4 et 5, S64, photos 25 à 28) ; tests, empreintes, compteurs et points 112 à 116 écrits.

FICHIERS :
- /home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md (R115 et sa retouche, cas limites, empreintes, tests 16, 17, 25 à 30, compteurs (h) à (j), demandes (f) à (k), questions à la Recherche, lignes S62, S63 et S64, points 103 à 107, 110, 111, 112 à 116)
- /home/user/jeu-gestion-foot/specs/moteur-de-match/calculs/designation_cadrage.py
- /home/user/jeu-gestion-foot/memoire/seances/2026-12-15-designation-cadrage/design-tactique-tour-2.md

COMMENT VÉRIFIER :
- Lancer `python3 specs/moteur-de-match/calculs/designation_cadrage.py` depuis la racine. Compter une à deux minutes. On doit voir en dernière ligne « RÉSULTAT : aucun écart ». Les parties 1 à 3 doivent redonner les mêmes CONFORME qu'au 15. Dans les parties 4 et 5, chaque ligne doit être CONFORME, en particulier :
  - « S64 : la règle du 15 reproduit le va-et-vient… » ;
  - « S64, test de sens 29 : allers-retours avec la retouche… 0 ».
- Recopier dans la ligne S64 de la spec la ligne « À REPORTER S64, mise en place retenue ».
- S'il y a une erreur Python ou des lignes ÉCART, me rendre la sortie. Je n'ai aucun outil pour exécuter un programme : ce code n'a jamais été lancé.
- Lire dans la spec : « Le va-et-vient : le texte du 15 était faux » puis « Retouche du tour 2 », sous R115 ; et les points 112 à 116 dans « À VALIDER ».

À VALIDER PAR RAPHAËL :
- 112 : le défenseur sorti garde la sortie tant qu'il n'est pas battu (proposé), ou bien le choix est refait à chaque demi-seconde au plus rapide.
- 113 : le défenseur compte son élan (proposé), ou bien on garde le départ arrêté.
- 114 : le désigné est jugé sur sa propre cible (proposé) ; le point 109 reste ouvert.
- 115 : au rang 2, le plus proche du porteur presse (proposé).
- 116 : aucune marge au seuil du rayon tant qu'aucune source n'en donne une (proposé) ; deux questions sont posées à la Recherche football.
- Le point 106 reste ouvert, mais aucune scène codée ne montre l'« autre choix ».

CE QUI RESTE :
- Le programme n'est pas lancé : je n'ai pas d'outil d'exécution. Le CEO le lance.
- Les k de la retouche, les empreintes nouvelles et la mise en place exacte de S64 viendront du programme puis du développeur.
- Le code de la retouche est pour `tech-moteur-ia`.
- Les deux questions à la Recherche football sont à poser par le CEO.
- Pas de commit, pas d'autre agent lancé.
- Hors de ma spécialité, à confier par le CTO : la mesure de vitesse de `tech-performance`, le contrôle au chargement des situations par `tech-outils`, et les réserves A et B de la Qualité sur deux tests.
- La baisse des tirs contrés (30 à 12) est signalée par le CTO comme un signal pour moi. Je ne l'ai pas traitée dans ce tour : elle touche le point 109.
- Mémoire utilisateur : non utilisée.

### design-tactique-tour-3

### Tour 3

**Pourquoi 0 sur 30.** Le programme modélise bien le freinage. C'est S64 qui était mal construite : elle ne posait que la moitié du cas B4/B3.
- A4 devient bien de rang 1 « départ arrêté » au pas 6 (cas (e)), puis le perd vers les pas 10 à 13. Calcul à la main : à 6 m de côté, sa course passe d'environ 6 m (écart de 10 m en u) à plus de 8 m (écart de 5 m).
- Mais personne ne peut reprendre la sortie. A3 part de derrière le ballon : il chasse un point qui fuit à 5,5 m/s, donc il n'est jamais de rang 1. Devenu couvreur, il remonte vers le milieu des postes (55 ; 2) et (u0 + 12 ; v0), et sort vite du rayon du porteur. A4 garde la sortie ou on passe à « personne ». La suite A3, A4, A4 ne fait pas d'aller-retour.
- Dans le match de la Qualité, B3 avait encore le porteur dans son rayon au pas 14348 (rang 2, course 18,9 m) : il suivait le jeu.

**Correction, avec sa raison de football.** Le milieu dépassé se replie entre le ballon et son but : son poste visé passe à (38 ; 2) au lieu de remonter vers (55 ; 2). C'est le comportement observé de B3. Aucune règle du programme n'est changée.
- La grille de A4 est élargie de u0 = 33 à u0 = 29 (42 mises en place). Les valeurs u0 = 29 et 31 donnent l'écart de 10 à 14 m où le rang 1 « départ arrêté » apparaît puis se perd.
- S64 du tour 2 (sans repli) est rejouée en témoin.
- Une trace pas par pas est imprimée pour la mise en place retenue, ou pour (33 ; 6) si rien n'est trouvé. Le relevé ajouté à `jouer_r115` ne change aucune scène.

**Test minimal, si la scène reste muette : test de sens 31.** Deux photos, sans scène. Le porteur est constant. J remonte à 4,4 m/s. À la photo 2, J a fait exactement le premier pas de sa copie lancée.
- Règle du 15 : au moins une position perd le rang 1, alors que rien n'a changé.
- Retouche : aucune. Le trajet restant ne fait que baisser (même point M, un pas de moins).
- Le test prouve le défaut 1 et sa correction sans dépendre de S64.

**Risque que je signale (non vérifié).** Le désigné court vers K calculé sur la position du porteur à l'instant, pas vers son point de rencontre M. Sous la retouche, A4 peut donc s'écarter de sa copie, perdre le rang 1, et rendre la sortie à A3, qui la reprend au rang 2. Si le test 29 sort en ÉCART, c'est probablement cette cause (défaut 3 bis, compteur (i)) ; ce ne serait pas une erreur de la scène. Je ne choisis pas la mise en place pour l'éviter.

FAIT : diagnostic (S64 sans repreneur possible : A3 quittait le rayon) ; S64 corrigée par le repli du milieu, grille élargie à 42, témoin et trace ; test 31 ajouté.
Spec mise à jour : ligne S64 et test 31. La mise en place retenue reste à recopier après le lancement.
FICHIERS : specs/moteur-de-match/calculs/designation_cadrage.py ; specs/moteur-de-match/01-etapes-1-2.md (ligne S64, test 31) ; ce fichier.
COMMENT VÉRIFIER : lancer `python3 specs/moteur-de-match/calculs/designation_cadrage.py` depuis la racine (deux à quatre minutes). Les parties 1 à 4 restent inchangées. Dans la partie 5, on doit voir :
- « test 31 : règle du 15 … » CONFORME, et « retouche (1) … 0 » CONFORME ;
- « S64 : la règle du 15 reproduit le va-et-vient » CONFORME ;
- « S64, test de sens 29 » à 0.
Recopier « S64, mise en place retenue » dans la ligne S64 de la spec.
À VALIDER PAR RAPHAËL : le repli du milieu dépassé vers (38 ; 2) est ma lecture du cas de la Qualité, sans source de la Recherche football.
CE QUI RESTE : rien n'est lancé (je n'ai pas Bash). Si le test 29 sort en ÉCART, rendre la TRACE : la cause « K courant au lieu de M » devra être tranchée (point 114 ou nouveau point). Le texte « à la main » du test 29 est à revoir après le lancement. Pas de commit. Mémoire utilisateur : non utilisée.

## 2026-12-15 : duel et faute

### design-tactique

### Tour 1

1. **DÉCISION R102 « COUPER » : seulement presser.** Comportement réel : fermer une ligne en se plaçant entre le porteur et un receveur force la passe en retrait « sans courir au porteur » (D6, fiche 02, question 1) ; c'est déjà retarder sans s'engager (G2 équilibre, G3 retarder jusqu'au soutien, T2 « bide your time ») ; quitter la ligne rouvre la passe sans rien gagner. Fiabilité moyenne. Règle écrite sous la correction du tour 4 de R102 : le point de cadrage ne remplace que « presser » ; « couper » garde sa cible et son motif `coupe_ligne` ; R98 inchangée en zone de danger. Code (`tech-moteur-ia`) : `LeDefenseurDesigne.cs` l. 253, `else option = DesignationDuDefenseur.Cadrage;` devient `else if (option == DesignationDuDefenseur.Pressing) option = DesignationDuDefenseur.Cadrage;` (retour à la lecture du tour 1) ; corriger le commentaire l. 243-247 et celui de `TaclerEtDribbler.cs` l. 17 ; inverser le test du tour 2 (S30 (b) + B5 à 36 m : B4 se pose en (62 ; 0), motif `coupe_ligne`) ; retirer B3 de S43 (ligne 5) et `Depot.AvecLaS43SansCouvreur` ; nouvelles empreintes à relever.
2. **S20** (`adversaire`) : « ce qu'on doit voir » réécrit : A7 dribble au pas 2 (`DRIBBLER`, ligne `duel`, déclencheur `dribble`) sur toute graine, B4 à 1 m devant donnant au dribble la meilleure note ; l'issue du duel dépend de la graine.
3. **S48** : la mise en place du banc dit maintenant que l'équipe B joue `base-442-rayon-1-agressivite-1` (agressivité au cran 1), sinon B6 tacle le passeur au pas de la passe.
4. **S50 CRAN-3** : lu dans `jeu/sorties/situations/s50-cran-3-1.journal.jsonl` : A4 arrive de côté en arc, sa cible reste (12 ; 0), il la dépasse d'environ 0,7 m par inertie (1,40 m du porteur au pas 30), couvert par A5 en (8 ; 0), il tacle au pas 31 (graine 1 : `defenseur_elimine`, puis A5 cadre). Trajet raisonnable (il ne vise jamais le porteur ; s'engager couvert est le comportement sourcé, T1, G3) ; le dépassement d'un point fixe est un signal pour la Physique (R8), pas une règle. Attendu réécrit, et la phrase « pas de tacle » des interactions de R102 barrée.
5. **S43** : B3 rendu inutile par la décision 1 ; la mise en place de la spec ne change pas, une note dit que B3 n'en fait pas partie et doit être retiré de `s43.json` et `s43-blocage-sans-usure.json` (B10 reste immobile en `coupe_ligne`).
6. **R103** : non, ce n'est pas le comportement des sources : G1 et C1 parlent de revenir côté but du ballon et de reformer l'équipe, pas de suivre le seul vainqueur ; une passe ne supprime pas le danger. Note pour 2.6 sous R103 : finir le retour quand le joueur est côté but du ballon (u ≤ uB − `retour.marge`), équipe au ballon, ballon mort ou nouvelle élimination, et retirer « P ne tient plus le ballon ». Rien changé maintenant.
7. **NOTES (f) (g)** : (f) sous la précision « délai » de R84 : un éliminé peut être dribblé, sans effet tant que `duel_sol.delai` ≥ `duree_elimination` ; les deux se règlent ensemble. (g) sous R47 : « au plus 90° avec une tolérance de 1e-9 sur le cosinus ».
8. **VALEURS À VALIDER PAR RAPHAËL** : la lecture « seulement presser » de R102 (sources moyennes, aucune ne traite exactement le défenseur seul qui coupe ; l'autre lecture, celle du CTO, est « toute option ») ; la fin du retour de R103 proposée pour 2.6 (sans source précise) ; aucun chiffre réglé ni visé.
9. **FICHIERS** : `specs/moteur-de-match/01-etapes-1-2.md` (R47, précision de R84, R102, interactions de R102, R103, tableau S44-S48, lignes S20 et S50, bloc S43) ; ce rapport. Code non touché (à `tech-moteur-ia`). Pour vérifier après le code : `./simu situation s43 --graine 1` (carré 10 immobile, motif `coupe_ligne`, sans carré 3) et `./simu situation s30-coupe --graine 1` (B4 en (62 ; 0)).

## 2026-12-15 : joueur depasse

### design-tactique

### Tour 1

**Quelles sont les « trois lectures ».** La consigne ne les nomme pas. La seule liste écrite (`memoire/priorites.md`, ligne 13 ; tour 3 de `design-technique`, ligne 3, séance du 2026-12-13) en compte trois, mais une seule porte sur R106 : (c), le couvreur à écarter. (b) porte sur R107 (variante `ligne` de S57) et (a) sur R108 (jeu de tête, tâche 2.4, hors de cette consigne). J'ai donc tranché (b) et (c), et j'ai traité comme « les trois lectures de R106 » la seule question de football que son texte laisse vraiment ouverte : **à quel moment le partenaire prend le relais du défenseur dépassé**.

**(1) Les trois lectures de R106, et laquelle reproduit le vrai football.**
- **A, texte du 13** : relais seulement au premier pas où le défenseur désigné est dépassé. Si personne n'est à portée à ce pas, il est repris et rien n'est refait avant la période (0,5 s). Il faut aussi garder une marque dans l'état.
- **B** : relais à tout pas où le désigné est dépassé et où un autre joueur, non dépassé, a le porteur à portée. Aucune mémoire.
- **C** : pas de cas (e). Le rang ne joue qu'aux désignations ordinaires : le défenseur dépassé poursuit jusqu'à la période, même si un partenaire côté but est à portée.
- **Ce que disent les sources** : elles lient le relais à l'état « battu », jamais à un instant ou à une horloge. « If a full-back is beaten, the nearest defender needs to get across and close down the space » (G1, fiche 04). Quand un coéquipier est battu, un autre défenseur sort (C2, fiche 05). « Un second défenseur change de zone pour retrouver la ligne ballon-but » (fiche 04, tableau, ligne 6).
- **Choix : B.** C'est la seule des trois où le partenaire placé côté but sort dès qu'il le peut. A le fait attendre s'il arrive à portée un pas trop tard ; C le fait attendre l'horloge. L'écart entre les trois est de 0,5 s au plus. Fiabilité faible à moyenne (sources de formation, aucune mesure). Le moment exact n'a pas de source : point 103.
- **(c) tranché** : « son couvreur » est le joueur qui porte le motif `couverture` dans l'état du pas. La Décision lit déjà ainsi `interception` et `ballon_libre` (T1), donc aucun champ n'est ajouté. Ce n'est pas le cas de R112, où le joueur ne porte encore aucun motif.
- **(b) tranché** : A4 est posté en (41 ; 5) au lieu de (42 ; 5). Sa course fait 14 m, loin de la borne des 15 m. La règle ne change pas, seule la scène change.

**Réécriture.**
- **R106** : le cas (e) est récrit selon B (ordre des cas, une seule désignation par pas, compteur de période remis à zéro, couvreur non écarté au cas (e)). Dix cas limites sont ajoutés, ainsi que les tests de sens 10 à 13.
- **R107** : précisée pour le code, sans changer son comportement. Cinq conditions, les bornes (uJ > uB exclue, uC ≤ uB comprise), uB lu au point au sol du ballon, les cas avec R103, une cible au-dessus du ballon, un ballon en vol, un couvreur ou fermeur. Test 14 ajouté.
- **Situation nouvelle S62 `compensation-en-course`** : porteur déplacé de (50 ; 0) vers (46,5 ; 0) en 5 pas, A6 en (50,5 ; 3), A4 en (40 ; 0), variantes `sans-compensation` et `seul`.
  - Attendu, calculé à la main : A6 désigné au pas 1, dépassé dès le pas 2. A4 est désigné au pas 4 (cas (e)) et le reste. Au pas 40, A4 est posé en (44,5 ; 0) et A6 en (45,25 ; 1,5).
  - Les deux autres lectures donnent A4 au pas 7 (A) ou au pas 6 (C).
  - Le calcul est non trivial : je l'ai écrit dans `calculs/compensation_tete_tir.py` (partie 1 bis, paramètre `lecture`). **Il n'a jamais été lancé : c'est au CEO de le lancer.**
- **Empreintes qui doivent rester les mêmes** :
  - R106 et R107 éteintes : graine 42 `a31f.2919.28da`, graine 18 `e392.8343.3336`, et toutes les situations existantes.
  - Avec `SansTacleNiDribble` : `23da.9090.8cd2` / `bb27.28cf.bbce`. Pour cela, soit cet interrupteur éteint aussi R106 et R107, soit le test empile les deux interrupteurs ; le choix revient à `tech-architecte`.
  - S57 ne change pas entre A et B.

**(2) Valeurs et choix sans source, à faire valider par Raphaël.**
- **103** (nouveau) : le moment du relais (B ; autres choix : A ou C).
- **104** (nouveau, signalé, rien n'est changé) : le défenseur dépassé qui vient couvrir trottine, alors que C1 dit « sprint back ». À revoir en 2.6.
- Toujours ouverts : 71 (qui sort), 72 (`compensation.marge`, 1 m), 73 (seule la ligne court), 74 (la ligne ne recule pas d'elle-même), 87 (le couvreur ne reprend pas la place).
- Aucune valeur de réglage nouvelle.

**(3) Recherche manquante.** Aucune lecture n'exige de recherche pour être codée. Deux trous restent toutefois sans source, et la fiche 05 le dit elle-même (« qui prend la place exactement : non trouvé »).
- À partir de quel retard un défenseur est-il « battu » (la marge).
- Combien de temps un second défenseur met-il à sortir. Il faudrait des mesures sur données de suivi (positions des joueurs) ; je n'en connais aucune dans `recherche/`.
- Si le CEO veut fonder le point 72 ou le point 103, c'est la question à poser à la Recherche football. Je ne cite aucune source que je n'ai pas lue.

**Signalé, hors de ma tâche** :
- La marque « désigné dépassé à sa désignation » de `specs/modele-de-donnees.md` (section 5.2) devient inutile ; elle est à retirer par `design-technique`.
- Le point (a) du tour 3 (R108, « disputé » relu à chaque pas ou non) reste à trancher avant 2.4.

FAIT : R106 récrite selon la lecture B (relais sans mémoire, appuyé sur G1, C2 et la fiche 04), R107 précisée pour le code, points (b) et (c) du tour 3 tranchés. S62 ajoutée et calculée dans le programme, tests 10 à 14, empreintes inchangées listées, points 103 et 104.
FICHIERS : /home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md (R106, R107, demandes à la Technique, S57 `ligne`, S62, points 103-104) ; /home/user/jeu-gestion-foot/specs/moteur-de-match/calculs/compensation_tete_tir.py (lectures A/B/C, partie S62, A4 en (41 ; 5)) ; /home/user/jeu-gestion-foot/memoire/seances/2026-12-15-joueur-depasse/design-tactique.md.
COMMENT VÉRIFIER : lancer `python3 specs/moteur-de-match/calculs/compensation_tete_tir.py` depuis la racine. On doit voir, dans la partie « 1 bis », « A4 est désigné au pas 4, cas (e) », « lecture A … pas 7 », « lecture C … pas 6 », puis « RÉSULTAT : aucun écart ». Les pas de la variante `ligne` sont à reporter. Un ÉCART est à me rendre, une erreur Python aussi.
À VALIDER PAR RAPHAËL : points 103 (moment du relais) et 104 (le couvreur dépassé trottine), plus 71, 72, 73, 74 et 87, toujours ouverts.
CE QUI RESTE : le programme n'a pas été lancé (je n'ai aucun outil pour exécuter). `modele-de-donnees.md` 5.2 n'est pas touché (hors consigne). Le point (a) de R108 n'est pas tranché (tâche 2.4, hors consigne).

### design-tactique-tour-2

### Tour 2

**(1) Doute 1 : le motif de R107. Choix : on garde le motif de la correction, seule l'allure change.**
- *Pourquoi.* Le motif dit pourquoi le joueur va à sa cible. R107 ne touche pas la cible : elle ne change que la façon d'y aller. La source va dans ce sens : « sprint back **to mark, cover** and defend their goal » (C1, `recherche/tactique/`). Le sprint sert le marquage ou la couverture, il ne les remplace pas.
- *Ce que `retour` cassait.* Le couvreur n'était plus reconnu au cas (d) de R106. Il n'était plus compté « couverture » ni « fermeture de l'axe » dans la Défense des tirs. Le constat de S50 `ballon-bas` (« `fermeture_axe`, en courant ») et la phrase « S49 à S56 : aucun constat ne change » devenaient faux. Ces deux phrases étaient justes ; c'est le texte de R107 qui les contredisait.
- *Règle corrigée, pour le code.* Si les conditions 1 à 5 sont vraies : allure 1 au lieu de celle de R28, cible inchangée, **motif inchangé** (celui que porte la cible finale). Sinon : l'allure de R28. R107 n'écrit jamais de motif. `retour` reste propre à R103.
- *Cas limites ajoutés.*
  - Le motif est relu à chaque pas avec la cible. Si la cible passe de R77 à R79 pendant la course, le motif passe de `alignement` à `couverture` au même pas, et l'allure reste 1.
  - Au pas où uJ ≤ uB, seule l'allure redevient celle de R28.
  - Pour un joueur en retour R103, rien ne change.
- *Point nouveau 105*, À VALIDER PAR RAPHAËL.

**(2) Doute 2 : des tacles que le programme ne rejoue pas. Choix : des scènes où aucun tacle n'est possible, par construction.**
- *Mise en place.* Dans S57, S57 `sans-compensation`, S62, S62 `sans-compensation` et S62 `seul`, l'attribut `tacle` passe à 0 pour A4 et A6, et `dribble` à 100 pour B9. La variante `ligne` de S57 n'est pas touchée.
- *Calcul.* La chance estimée de R83 vaut au plus 0,50 − 0,60 + 0,15 + 0,10 = 0,15. Le seuil le plus bas de R80 vaut 0,50 − 0,20 = 0,30, à l'agressivité maximale. Aucun tacle n'est donc possible, quelle que soit la géométrie et quelle que soit l'agressivité.
- *Ce que ces attributs touchent d'autre.* B9, déplacé ou figé, ne décide pas : R47 ne joue pas. Le `tacle` des défenseurs n'entre dans aucune autre règle qu'ils jouent ici. Les constats de désignation et de position ne bougent donc pas.
- *Pourquoi pas l'agressivité au cran 1.* Elle ne suffit pas seule : le seuil passe à 0,70, mais un défenseur de face et plus rapide estime jusqu'à 0,75.
- *Ce qui change dans la spec.*
  - Les tests 7, 10 et 11 portent maintenant sur les 40 pas.
  - Une garde commune s'ajoute : aucune ligne `duel` ni `faute`.
  - Le test 7 `sans-compensation` reçoit les positions du programme : A6 en (38 ; 0), posé au pas 18 ; A4 en (38,5 ; 1,5), posé au pas 17.
  - S62 `sans-compensation` reçoit la suite du programme : A6 au pas 1, A4 à partir du pas 26, A6 à partir du pas 36. Au pas 40, A4 est en (44,69 ; 0,39) et A6 en (45,06 ; 1,11), aucun des deux posé. Le programme ne liste que les pas où le désigné change : il faut donc comparer le désigné pas par pas.

**(3) Doute 3 : valeur et modèle de données.**
- Le tableau des valeurs dit maintenant que `compensation.marge` (1 m, SANS SOURCE, point 72) est dans `agents.json` depuis le 2026-12-15.
- `modele-de-donnees.md` 5.2 : la ligne « dépassé à sa désignation » est retirée, avec une phrase qui dit pourquoi (R106 sans mémoire). La liste des motifs ne cite plus R107 pour `retour`.
- Non fait, hors consigne : la ligne 242 dit encore que `compensation.marge` n'est « pas comptée ». C'est à recompter par design-technique (215 valeurs).

**Ce que le développeur change dans le code**
1. **Branche R107** (`DecisionDesJoueurs.cs` ou `CompenserUnPartenaireDepasse.cs`) : ne plus écrire le motif `retour`, n'écrire que l'allure 1. Le compteur « Retours de ligne en course (R107) » se calcule sur les conditions 1 à 5, jamais sur le motif.
2. **Situations** : `s57.json`, `s57-sans-compensation.json`, `s62.json`, `s62-sans-compensation.json` et `s62-seul.json` reçoivent `tacle` 0 pour A4 et A6 (A6 seul dans `seul`) et `dribble` 100 pour B9.
3. **Tests à adapter**
   - Test 14 : même motif en uB et en uB + 0,01.
   - Test de R100 (A4 membre de la ligne en u = 20) : motif `fermeture_axe`, allure 1.
   - Test de R99, S50 `ballon-bas` : `fermeture_axe` dès le pas 1, allure 1 tant que u > 6.
   - Toute assertion `retour` dans S57 `ligne` devient `alignement`.
   - Tests 7, 10 et 11 : sur 40 pas, avec la garde « aucun duel » ; S62 et S57 `sans-compensation` complets.
   - Nouveau test 15 : couvreur de la ligne en course, allure 1 et motif `couverture`, lu comme « son couvreur » par R106 (d) ; même chose pour un fermeur, avec `fermeture_axe`.
   - Le test 1 de R114 peut garder la lecture de la marque R103.
4. **LISEZMOI** : remplacer « reviennent avec le motif `retour` » par « reviennent en courant, avec le motif de ce qu'ils vont faire ».

**Empreintes attendues**
- *Prévues : retour aux empreintes d'avant la tâche*, puisque seul le motif changeait. Elles sont prises dans `empreintes-avant-compensation.json` :

| Situation | Empreinte |
|---|---|
| s25 | f5a5.9d71.3d00 |
| s50-ballon-bas | a9df.88fd.acbd |
| s55-fort | f91f.ce57.c2b0 |
| s56-part | 90f7.9920.af6b |
| s61-tir | 0621.8d42.d11a |

- *Inchangées*
  - Avec `SansCompensation` : 42 = a31f.2919.28da et 18 = e392.8343.3336, ainsi que les 114 situations.
  - Avec `SansTacleNiDribble` : 23da.9090.8cd2 et bb27.28cf.bbce.
  - s57-ligne-sans-compensation : 3910.9be0.a13e.
- *À relever, sans les viser*
  - Les cinq matchs : R106 (d) reconnaît de nouveau les couvreurs de la ligne.
  - s14-courte, s14-longue, s27-engagement, s61-jambes et s57-ligne.
  - Les cinq scènes S57 et S62 retouchées (leurs attributs changent).
- *Signal pour design-equilibrage* : les défenseurs au tir comptés « couverture » et « fermeture de l'axe » devraient remonter vers leurs valeurs d'avant. C'est un signal, pas une cible.

FAIT : R107 corrigée (seule l'allure change, motif gardé, appui C1) ; S57 et S62 rendues sans tacle possible par leurs attributs, tests sur 40 pas. Tableau des valeurs et modèle de données 5.2 mis à jour.
FICHIERS : /home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md (R107, test 14, test 15, garde des tests 7, 10, 11, S57, S62, interactions, tableau des valeurs, point 105) ; /home/user/jeu-gestion-foot/specs/modele-de-donnees.md (5.2, liste des motifs) ; /home/user/jeu-gestion-foot/memoire/seances/2026-12-15-joueur-depasse/design-tactique-tour-2.md.
COMMENT VÉRIFIER : une fois le code repris, lancer `./simu situation s50-ballon-bas --graine 1`. On doit voir `Empreinte : a9df.88fd.acbd` et, en visionneuse, les pastilles 4 et 5 qui descendent avec le motif `fermeture_axe` dès le premier pas. Lancer ensuite `./simu situation s62-seul --graine 1` : aucune ligne `duel`, et le rond 6 désigné aux pas 1, 6, 11, … 36. Enfin, `./simu verifier` doit dire que tous les tests passent.
À VALIDER PAR RAPHAËL : point 105 (le motif gardé pendant la course) ; toujours ouverts : 72, 103 et 104.
CE QUI RESTE : le code et les nouvelles empreintes (tech-moteur-ia). Le compte des valeurs à la ligne 242 de `modele-de-donnees.md` (design-technique). `calculs/compensation_tete_tir.py` dit encore « pas encore dans agents.json » quand la valeur manque : sans effet, puisqu'elle y est maintenant.

## 2026-12-15 : passeur et s56

### design-tactique

### Tour 1

1. LIGNE VUE PAR LE PASSEUR : un passeur compare le temps des défenseurs à celui du ballon (fiche 03, repère 3, probable), et le receveur vient au-devant du ballon (fiche 02, question 2, faible à moyenne). Par R58, plus personne ne touche le ballon après la rencontre W. Règle écrite dans la spec, sous R38, bloc « Correction du 2026-12-15 » : le retard se calcule sur les seuls points d'abscisse strictement inférieure à W. C'est la rencontre de R104 : même calcul, une fois par passe, et la borne existe déjà dans le code. Il n'y a plus d'arrivée D, et « dans ses jambes » se lit sur [ballon, W]. La marge, f et `passe.perte_ligne` ne changent pas.
2. CLAUSE « À L'ARRIVÉE » : elle sort de f. Un marqueur collé au receveur ne coupe pas la passe : il conteste la réception, et le ballon perdu ensuite est un duel (fiche 04 statistiques, définition C ; avis du CTO). Proposition (point 98, sans source pour la forme et le poids) : un terme de réception dans p de R37, égal à `passe.perte_pression` × la pression de R35 au receveur, mesurée par min(distance à W, distance à X). Aucune valeur nouvelle : c'est la pression que la Physique applique déjà au contrôle (2.2g, cause 3). Fondement : la distance du receveur à l'adversaire le plus proche pèse sur la réussite des passes (P2, Bundesliga).
3. RÈGLES ET SITUATIONS QUI CHANGENT (1/2) : dans R37, f est lue jusqu'à W, et le terme de réception s'ajoute. Dans les ordres de grandeur de 2.2f, le marqueur derrière ou sur le côté du receveur passe en f = 0 ; à 1,5 / 2 / 3 / 4 m, p baisse de 0,125 / 0,10 / 0,05 / 0. Les autres ordres de grandeur tiennent. Tests de 2.2f : le 1 garde son choix mais plus « f = 1 », les 3 et 4 sont à reposer, le 7 est remplacé, et un test « derrière le receveur » s'ajoute. S12 et S13 ne changent pas (B4 est en amont de W et à plus de 4 m de W ; pour S13 c'est limite, le programme doit le confirmer).
4. RÈGLES ET SITUATIONS QUI CHANGENT (2/2) : S55, avec le point 98, passe à environ 0,0627 ; la passe reste « évidente » et la chance de partir baisse un peu. S55 `derriere` : notes inchangées. Les « deux retards » de R104 n'en font plus qu'un, et l'écart assumé disparaît. R113 (c) se déclenche plus rarement (le sens seulement). Le « manque » de 2.2g ne change pas : c'est la Physique, sur celui qui touche le ballon. À refaire par le programme : exemple 1, S41, variante S20, S23, S14, S28, S43. Ce que la mesure du match 42 doit montrer : des coupes par un joueur placé en amont du receveur, la part de receveurs serrés servis, et le coût d'un receveur serré au contrôle et au duel, compté à part. Aucun chiffre cible.
5. S56 : dans la scène actuelle, A10 se démarque. Éloigner B5 ne marche pas : à 2 m de la ligne et plus, son retard dépasse la marge, la ligne s'ouvre et A7 passe. Je repose donc la scène selon la convention « Effectif » : `rayon_liberte` au cran 1, convention oubliée le 14. A10 joue normalement mais ne se démarque pas. Places au centimètre : B5 en (54 ; 1,46), variante `fort` en (54 ; 1,99), test 4 en (54 ; 1,46 / 1,68 / 1,99). Résultat attendu : retard 0,180 s, passe 0,0377 contre conduite 0,0402, A7 conduit au pas 2. Avec le point 98, la passe tombe à environ 0,0273 : A7 conduit toujours.
6. S56, CE QU'IL FAUT TIRER : la chance de partir est de 0,0198. Sur cent graines, une série sur sept ne montre aucun départ ; sur trois cents graines, environ une sur quatre cents. Il faut donc des tirages imposés, dans une nouvelle variante `s56-part` : U de la passe vers A10 à 0,999, toutes les autres U_o à 0, U_i à 0,999. Résultat attendu : cause `evidente`, départ au pas 1 vers C (52,88 ; 0), arrivée vers (52,95 ; 0,10) à la fin du pas 9, issue `fausse`, `pas_fin` 10. Ce résultat tient aussi avec le point 98.
7. VALEURS À VALIDER PAR RAPHAËL : aucune valeur de réglage nouvelle. Le point 98 (terme de réception ; autres choix : ne plus regarder le marqueur, ou garder la clause dans f) et le point 99 (S56 au cran 1 plus `s56-part` ; autres choix : figer A10, ajouter un défenseur, ou lancer trois cents graines) sont écrits après le point 97.
8. À FAIRE PAR LA TECHNIQUE : `design-technique` relit le bloc et refait `passeur_ligne.py` (borne, terme de réception, ordres de grandeur, S12, S13, S55, S56, exemple 1) et `retarder_anticiper.py` (S56 au centimètre). `tech-moteur-ia` : passer à 2.2f la borne W, faire « dans ses jambes » sur [ballon, W] et le terme de réception, refaire les tests de 2.2f et les tests de sens (a) à (d), et les empreintes. Pour S56 : `rayon_liberte` au cran 1 dans `s56` et `s56-fort`, les places au centimètre, la variante `s56-part` (tirages de lecture imposés : demande nouvelle) et le test 4. Ordre recommandé par le CTO : S56 d'abord, 2.2f ensuite.
9. HORS CONSIGNE, SIGNALÉ SANS Y TOUCHER : S55 et ses variantes sont aussi « curseurs au cran 3 », contre la convention « Effectif ». Sans départ, B5 se rapproche de la ligne et A10 pourrait se démarquer. À trancher par le chef. Je n'ai rien lancé : tous les nombres sont faits à la main.
10. FICHIERS : `/home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md` modifié : bloc « Correction du 2026-12-15 » sous R38 après le bloc 2.2f, en-tête ajouté à la ligne S56, points 98 et 99 ajoutés. `/home/user/jeu-gestion-foot/memoire/seances/2026-12-15-passeur-et-s56/design-tactique.md` créé. Rien n'est commité. Aucun élément de ce rapport ne vient de la mémoire utilisateur.

### Tour 2

1. ÉCART DU TEST 4 (cause) : W n'y est pour rien, car le meilleur point de l'adversaire est vers 10 m, loin en amont de W (16,28 m). La cause est la lecture aux seules fins de pas Q_k, espacées de 1,2 à 1,6 m. À 9 m/s, Q_7 tombe 0,40 m avant le point le plus proche de l'adversaire, d'où un retard lu de 0,195 s alors que le ballon passe à 1 m de lui vers 0,73 s, après sa réaction (environ −0,03 s). À 12 m/s, Q_6 tombe à 0,17 m de ce point. L'erreur atteint 0,2 s, les deux tiers de la marge.
2. ÉCART DU TEST 4 (décision) : c'est un défaut de la règle écrite, pas une erreur du test. Comportement réel : plus la passe est rapide, moins elle est coupée (fiche 03, repère 4 et 2.6, probable). Le moteur dit la même chose : R58 cherche le contact sur tout le segment du pas, et à 9 m/s l'adversaire touche le ballon au pas 8, réaction finie, alors qu'à 12 m/s il est encore surpris au pas 6. Correction, écrite une seule fois sous R38 (« Correction du tour 2 ») et partagée par 2.2f et R104 : le retard se lit tous les centièmes de seconde, par le mouvement de R12 dans le pas. W et C restent sur les Q_k, et J n'est candidat que si C existe. Attendu à la main : f(9 m/s) = 1, f(12 m/s) ≈ 0,63. Le test est gardé.
3. POINTS 1 ET 2 : (1) Dans R104, « dans ses jambes » se lit sur [ballon, W_X]. Trois phrases sont barrées : « le marqueur du receveur entre par la clause », « 2.2f va encore jusqu'à D » et « Deux retards ». Le cas de l'adversaire posté entre W et le receveur est écrit dans « Ce que cela ne lit pas » : f = 0, pr 0,6004, candidat possible de R104 (0,397 s). C'est fidèle au moteur, qui n'a pas de corps : point 100. (2) Un seul exemplaire de la pression : pr_X est la fonction R35 de la Décision, généralisée à une liste de points, gardien exclu. La somme n'est pas plafonnée, seule p l'est. W_X est calculé une fois par passe.
4. POINTS 3 À 5 : (3) La parenthèse du test « derrière le receveur » est barrée : il fermait la ligne par la clause, pas par « dans ses jambes ». Le vrai changement est le test de sens (b). Places des tests 3 et 4 : (5 ; 1) et (10 ; 1). (4) Le test 4 de R104 se joue à (54 ; 1,46), avec les notes de S56 et une anticipation de 0, 50 puis 100 (0,0031 ; 0,0004 ; 0). Les places de même retard, gardées pour mémoire, sont 1,67 et 1,98 (programme : 1,672 et 1,979). (5) S55 `fort` : chance 0,930, soit 18,6 départs sur 20 (fourchette 16 à 20).
5. LIGNES S55 ET S56 : elles portent maintenant les nombres des programmes. S55, règle codée : 0,0653, chance 0,623, `fort` part toujours. Corrigée : 0,0627, chance 0,498, `fort` 0,930, `derriere` 1,164 s. S56, règle codée : 0,0377, chance 0,0200, `fort` en (54 ; 1,99) à 0,0385. Corrigée : 0,0273, chance 0,0031, `fort` 0,0304. `s56-part` : 0,0577 (0,0472) contre 0,0202, C (52,88 ; 0), fin du pas 9 en (52,95 ; 0,10). Sont aussi reportés les relectures et les pas de A7. Toutes ces valeurs restent à reprendre après la correction du tour 2.
6. VALEURS À VALIDER PAR RAPHAËL : aucune valeur de réglage nouvelle ; le centième de seconde est un pas de calcul, pas un réglage. Nouveau point 100 : un défenseur planté entre la rencontre et le receveur ne ferme plus la ligne. Proposition : le laisser tel quel et le dire. Autres choix : (a) le compter « dans ses jambes » ; (b) donner un corps aux joueurs, tâche lourde.
7. À FAIRE PAR LA TECHNIQUE (1/2) : `design-technique` ajoute les points lus au centième dans `passeur_ligne.py` (fermeture, test 4) et dans `retarder_anticiper.py` (retard à la coupe, et C existe). Il relance les deux, puis `defense.py` et `compensation_tete_tir.py`, et reporte les valeurs : ordres de grandeur, S12, S13 (recaler B4 si l'attendu tombe), S55, S56, `s56-part`, S43, test 4 de R104. Il vérifie aussi le test (g) : au millième, l'écart doit rester sous 0,005 s.
8. À FAIRE PAR LA TECHNIQUE (2/2) : `tech-moteur-ia`, commit 2. Les points lus sont partagés par `FermetureDUnAdversaire` et `RetardALaCoupe`. « Dans ses jambes » se lit sur [ballon, W]. La condition « C existe » s'ajoute. Viennent ensuite les tests (e) à (g), puis les empreintes. Le commit 1 (S56, règle codée) ne change pas.
9. HORS CONSIGNE, SIGNALÉ : la correction touche aussi la règle codée de R104 (retard à la coupe du 14) ; S56 au centimètre dépendait de 0,180 s : les places seront à revoir après le programme. Tous mes nombres nouveaux sont faits à la main, rien n'a été lancé. Aucun élément ne vient de la mémoire utilisateur.
10. FICHIERS : `/home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md` (sous R38 : « Ce que cela ne lit pas », terme de réception, tests de 2.2f, « Correction du tour 2 » ; R104 : « Pour quel receveur », « Le départ », précisions, interactions, test 4 ; lignes S55 et S56 ; point 100), `/home/user/jeu-gestion-foot/memoire/seances/2026-12-15-passeur-et-s56/design-tactique.md` (ce tour). Rien n'est commité.

### design-technique

### Tour 1

1. VERDICT : codable, avec cinq points à préciser par `design-tactique` (note « RELECTURE TECHNIQUE — 2026-12-15 », placée juste avant le bloc « Correction du 2026-12-15 », sous R38). Aucun ne bloque le premier commit (S56). L'ordre S56 puis 2.2f tient en deux commits : (1) S56 seule, avec les attendus de la règle codée (passe 0,0377, chance 0,0198, C (52,88 ; 0)) ; (2) 2.2f, puis les attendus qui bougent (S55, S55 `fort`, S56, S43, empreintes). Le résultat de `s56-part` (`evidente`) ne change pas d'un commit à l'autre.
2. CONTRADICTIONS (1/2) : R104 n'est corrigée qu'à moitié. Ses « Précisions de lecture » disent encore « dans ses jambes » sur [ballon, D], et le code aussi (`RetardALaCoupe`) : il faut écrire [ballon, W_X] pour les deux. Trois phrases sont devenues fausses et sont à barrer : « le marqueur du receveur entre par la clause », « 2.2f va encore jusqu'à D », « Deux retards ». Conséquence non dite : un adversaire posté sur la ligne entre W et le receveur n'est plus « dans ses jambes ». Le passeur voit alors la ligne ouverte (f = 0), et cet adversaire peut devenir candidat de R104 (dans S55, en (57,61 ; 0), retard à la coupe 0,397 s). C'est fidèle au moteur, qui ne bloque pas le corps, et c'est à dire tel quel.
3. CONTRADICTIONS (2/2) : avec le point 98, le test de sens 4 de R104 (« à retard égal, mêmes notes ») ne tient plus, car pr change avec la place (passe 0,0272 / 0,0290 / 0,0304). Je propose de jouer la lecture sur les notes de S56 avec trois valeurs d'anticipation. Au centimètre, les places de même retard que (54 ; 1,46) sont 1,67 et 1,98, pas 1,68 et 1,99 (0,183 s contre 0,180 s). S55 `fort` ne part plus 20 fois sur 20 : avec l'avance de 0,0225, la chance est d'environ 0,93, soit 18,6 départs. S43 : la passe de A4 vers A9 passe de −0,0663 à −0,0871 (pr 0,75), et le choix de A4 ne change pas. Pas de seconde pression à coder, mais R35 existe déjà en deux exemplaires (Décision et Physique) : pr_X doit étendre celle de la Décision, pas en ajouter une troisième. Aucune contradiction avec R57, R58, 2.2g, 2.2h, R38 ni `LaLigneDePasse` (la borne existe ; `FermetureDUnAdversaire` doit recevoir le receveur et sa course).
4. PROGRAMMES : `passeur_ligne.py` est réécrit. Il lit la règle codée (« D ») et la règle corrigée (« W », avec le terme de réception) et calcule : la rencontre, l'exemple 1, S41, S12, S13, les tests de 2.2f reposés, les ordres de grandeur, la note de S55 et S56 et la variante S20. `retarder_anticiper.py` contient maintenant une partie 5 « S56 reposée » : places au centimètre, cran 1, `s56-part` aux tirages imposés, scènes jouées sous les deux règles. Les parties 3 et 4 refont les nombres du 14 avec la règle codée. `defense.py` est retouché : la note de la passe porte pr, et l'attendu de S43 est corrigé. À lancer par le CEO, depuis la racine, dans cet ordre : `python3 specs/moteur-de-match/calculs/passeur_ligne.py`, puis `defense.py`, puis `retarder_anticiper.py`. On doit voir « RÉSULTAT : aucun écart » à la fin de chacun.
5. ÉCARTS ATTENDUS : rien n'a été lancé. Les contrôles posés sur mes nombres faits à la main peuvent tomber à quelques dix-millièmes près : S55 `fort` 0,93 ± 0,02, S56 `fort` corrigée 0,0303, places 1,67 et 1,98, notes lues de `s56-part`. `defense.py`, graine 18 (passe vers A5, −0,0199) : un ÉCART est possible si un adversaire est à moins de 4 m de A5 ou de sa rencontre. `compensation_tete_tir.py` (R113) lit la même f : à relancer, des lignes peuvent bouger. S23, S14 et S28 ne se calculent pas ici, ce sont des scènes du moteur.
6. CHIFFRES REFAITS À LA MAIN (pas de 0,1 s), qui confirment le bloc : S12 et S13 sont inchangées (B4 à 6,5 m de la rencontre de A11 ; dans S13, la rencontre est en (50,71 ; 0), à 5,31 m de B4, donc pr = 0). L'exemple 1, S41 et la variante S20 (p 0,728, note 0,0050) sont inchangés. S55 : passe 0,06265. S56 au centimètre : retard 0,1799 s (point Q_11), passe 0,0377 puis 0,0272 avec le point 98. `s56-part` : passe lue 0,0577 (0,0472 avec le point 98) contre 0,0202. Deux corrections du texte des tests : le test « derrière le receveur » n'était pas « dans ses jambes » (il fermait la ligne par la clause), et le vrai cas est le test de sens (b). Places proposées pour les tests 3 et 4 : (5 ; 1) pour 10 m, (10 ; 1) pour 20 m.
7. À FAIRE PAR LA TECHNIQUE (`tech-moteur-ia`), commit 1 : tactique `base-442-rayon-1` pour A dans `s56`, `s56-fort` et `s56-part` ; places (54 ; 1,46) et (54 ; 1,99) (ou 1,98 si `design-tactique` suit le point 3) ; lecture de la clé `tirages_de_lecture` (modèle de données 4.7) ; test 4. Commit 2 : W_X calculé une fois par passe et partagé ; borne W et « dans ses jambes » sur [ballon, W] dans `FermetureDUnAdversaire` et `RetardALaCoupe` ; pr_X par la pression de R35 de la Décision, étendue ; tests de 2.2f et de sens (a) à (d) ; attendus de S55, S56 et S43 ; empreintes.
8. À VALIDER PAR RAPHAËL : rien de nouveau de mon côté. Les points 98 et 99 sont déjà écrits par `design-tactique`. Le nom et la forme de `tirages_de_lecture` sont une proposition, à confirmer par la Technique.
9. HORS CONSIGNE, SIGNALÉ : comme l'a déjà vu `design-tactique`, S55 garde les curseurs au cran 3 malgré la convention « Effectif ». Le programme garde A10 immobile, ce qui équivaut au cran 1. Aucun élément de ce rapport ne vient de la mémoire de l'utilisateur.
10. FICHIERS : `/home/user/jeu-gestion-foot/specs/moteur-de-match/calculs/passeur_ligne.py` (réécrit), `/home/user/jeu-gestion-foot/specs/moteur-de-match/calculs/retarder_anticiper.py` et `/home/user/jeu-gestion-foot/specs/moteur-de-match/calculs/defense.py` (retouchés), `/home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md` (note de relecture), `/home/user/jeu-gestion-foot/specs/modele-de-donnees.md` (4.7, 5.2, historique), ce rapport. Rien n'est commité.

### Tour 2

1. PROGRAMMES : rien n'a été lancé. `passeur_ligne.py` : nouvelle fonction `points_lus` (le ballon tous les centièmes, par le mouvement de R12 dans le pas ; le dixième point de chaque pas est Q_k, contrôlé). La lecture « W » lit désormais ces points. La lecture du tour 1 (« Wq », seuls Q_k) et la règle codée (« D ») restent calculables. S12 est recalée, et une partie 8 est ajoutée (tests (e) et (g) : retards aux Q_k, au centième, au millième et au dix-millième). `retarder_anticiper.py` : le retard à la coupe se lit aux mêmes points (`points_du_retard`) ; B5 n'est candidat que si C existe (correction seulement) ; les attendus de la correction sont refaits. `defense.py` et `compensation_tete_tir.py` ne sont pas retouchés : ils prennent la lecture au centième par défaut. À lancer par le CEO, depuis la racine, dans cet ordre : `python3 specs/moteur-de-match/calculs/passeur_ligne.py`, puis `defense.py`, `retarder_anticiper.py` et `compensation_tete_tir.py`. Chacun finit par « RÉSULTAT : … ».
2. VALEURS CHANGÉES (1/2), à la main, en pas de 0,01 s. Test 4 : f(9 m/s) = 1 (retard −0,014 s) ; f(12 m/s) ≈ 0,60 (le bloc dit 0,63 ; la vitesse de frappe à 12 m/s est estimée). Test 3 : f(10 m) = 0,077 (retard 0,277 s), f(20 m) = 1. S55 : retard 0,540 → 0,536 s (point (55,41 ; 0)) ; notes, chance 0,498 et `fort` 0,930 inchangés. `derriere` : 1,163 → 0,990 s, toujours pas candidat. S56 : 0,180 → 0,1625 s (point (54,27 ; 0), ballon à 1,13 s), f 0,458 ; la passe passe de 0,0273 à 0,0233, la chance de 0,0031 à 0,0015 (lue en tête 0,029) et `fort` de 0,0304 à 0,0280. `s56-part` : passe lue 0,0472 → 0,0433, toujours `evidente` (avance 0,023) ; C reste (52,88 ; 0), et A7 conduit. Règle codée (commit 1) : rien ne bouge.
3. VALEURS CHANGÉES (2/2). S12 : avec B4 du 13, le retard passe de 0,287 à 0,258 s, f 0,139 et l'écart des notes 0,0108 ; à 10, la chance de A11 tombe à 0,08 (au lieu de 0,32) et l'attendu tombe. B4 est recalé comme le 13, vers (66,76 ; −6,92) (programme). S13 est inchangée : Q_6 reste le meilleur point lu (0,172 s). Ordres de grandeur du marqueur derrière ou sur le côté du receveur : f = 0, inchangés. Adversaire en (57,61 ; 0) (test (b), point 100) : f passe de 0 à environ 1 (retard 0,0007 s au point lu (55,91 ; 0), juste avant W). Test 4 de R104 (notes de S56, anticipation 0 / 50 / 100) : environ 0,0015 / plus bas / 0. S43 : la passe vers A9 ne change pas (B10 « dans ses jambes », f = 1).
4. ÉCARTS ATTENDUS : `passeur_ligne.py`, partie 8 : deux ou trois lignes ÉCART « test (g) » (tests 3 et 4). Ce n'est pas une erreur de programme. À 1 m de la ligne (`controle.rayon`), la course de l'adversaire croît en pointe et le centième la manque. Écart entre centième et millième, à la main : 0,019 s à 10 m, 0,017 s à 20 m (9 m/s), environ 0,007 s à 12 m/s. Pour S55 et S56, il reste sous 0,001 s. D'autres écarts sont possibles, au millième près, sur mes nombres faits à la main : f(12 m/s), place de B4 dans S12 (−6,92 ou −6,93), chances. `defense.py`, partie 10 (graine 18) : une ligne ÉCART est possible si un adversaire est à environ 1 m d'une ligne de passe de A4 (f ne peut que monter). `compensation_tete_tir.py` : aucun écart attendu (S59 : adversaires à plus de 4 m des lignes).
5. VALEURS QUI SORTENT DES FICHIERS DE SITUATION (au centimètre) : S12, B4 recalé vers (66,76 ; −6,92), à reprendre du programme. S56 : places (54 ; 1,46) et (54 ; 1,99) gardées : le retard ne vaut plus 0,180 s, mais tout ce que la place devait garantir tient (B5 candidat, C existe, A7 conduit). Test (b) : adversaire en (59 ; 0) (retard 0,432 s, f = 0), au lieu de (57,61 ; 0). S13 : (45,5 ; 1,01) inchangée.
6. À PRÉCISER PAR `design-tactique` (note « RELECTURE TECHNIQUE — 2026-12-15, tour 2 » sous R38). (1) Le test (g) tombe pour les tests 3 et 4 : choisir entre un pas plus fin et des adversaires posés un peu plus loin de la ligne (par exemple à 1,2 m). (2) Le point 100 perd son exemple : un défenseur planté 1,6 m après W referme la ligne. Il reste le cas où il est plus près du receveur. (3) Reporter dans le doc les nombres du programme une fois lancé.
7. À FAIRE PAR LA TECHNIQUE (`tech-moteur-ia`, commit 2) : `FermetureDUnAdversaire` et `RetardALaCoupe` partagent les points lus (un seul calcul, centième en constante du code, hors fichier de réglages), avec la borne W. W et C restent cherchés sur les Q_k, et « C existe » devient une condition de candidat. Viennent ensuite les tests (e) et (f), (g) selon le choix du point 6, S12 recalée dans son fichier, puis les attendus de S55, S56, `s56-part`, `fort` et du test 4 de R104, et les empreintes. Le commit 1 (S56, règle codée) ne change pas.
8. À VALIDER PAR RAPHAËL : rien de nouveau. Le centième est un pas de calcul, pas un réglage. Le point 100 est à réécrire par `design-tactique`.
9. HORS CONSIGNE, SIGNALÉ : l'ordre de grandeur « marqueur à 3 m sur le côté, 20 m : 0,9643 à 9 m/s, 0 à 12 m/s » (sous R38) est un nombre de la règle codée, encore écrit sans le dire. Aucun élément de ce rapport ne vient de la mémoire de l'utilisateur.
10. FICHIERS : `/home/user/jeu-gestion-foot/specs/moteur-de-match/calculs/passeur_ligne.py` et `/home/user/jeu-gestion-foot/specs/moteur-de-match/calculs/retarder_anticiper.py` (retouchés), `/home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md` (note de relecture du tour 2 sous R38), `/home/user/jeu-gestion-foot/specs/modele-de-donnees.md` (historique : mot « points lus »), ce rapport. Rien n'est commité.

## 2026-12-15 : tacle et passe

### design-tactique

### Tour 1

**ORDRE DANS UN PAS (lu dans le code).** Tout le monde décide sur la même photo (opération 1) : le défenseur désigné teste R80 à chaque pas (`TaclerEtDribbler.cs`, `TacleSelonR80`), le porteur ne décide que tous les 5 pas (`decision.periode`). La Physique résout les duels (opération 2, `DuelsAuSol.cs`, `JouerLesDuelsAuSol`) **avant** les frappes (opération 3, `LeBallonJoue.cs`, `LePorteurAgit`). Tacle et passe au même pas : `faute`, le ballon meurt, pas de passe ; `ballon_gagne`, le ballon saute au défenseur et la passe de l'ancien porteur disparaît sans ligne ni anomalie ; `defenseur_elimine`, le défenseur est figé une seconde et la passe part quand même.

**CE QUE LE CONSTAT MONTRE VRAIMENT.** Les « 11 sur 11 `defenseur_elimine` » sont un effet de sélection : un duel suivi d'une passe du même porteur ne peut être que `defenseur_elimine` (sinon il n'a plus le ballon). Le défaut réel : un duel au même pas que la frappe existe, quelle que soit son issue (les cas `ballon_gagne` et `faute` au même pas sont invisibles dans le comptage). L'écart d'un pas, lui, est un vrai duel : ballon encore au pied, défenseur qui manque le ballon et sort du jeu au moment où la passe part. Avec un porteur qui décide tous les 5 pas et un défenseur qui teste à chaque pas, environ un tacle sur cinq tombe par hasard au pas d'une décision du porteur, et autant au pas d'avant : 11 sur 35 est de cet ordre.

**RÈGLE ÉCRITE : R114** (`specs/moteur-de-match/01-etapes-1-2.md`, après R113 ; renvoi sous R81). Un `TACLER` dont le porteur visé a au même pas une frappe acceptée (`PASSER`, `CENTRER`, `DEGAGER`, `TIRER`) est **sans objet** : aucun duel, aucune ligne, aucun tirage, aucune faute, ni élimination, ni marque « en retour », ni délai R84, aucune anomalie. Le défenseur continue sa course ; il ne peut toucher que le ballon qui part (R58, y compris « dans ses jambes » ; R55 pour un tir), et redécide au pas suivant sur un ballon libre. Le tacle lancé un pas avant (ballon au pied) reste un duel complet : faute tirée d'abord (contact avant le départ du ballon), puis R83. R80, R82 à R84, les réglages tactiques : inchangés. Aucune valeur nouvelle. Décision du défenseur inchangée : il ne voit pas la frappe adverse du même pas (décisions simultanées), même règle pour les deux équipes.

**SOURCE.** T1 et T2, `recherche/tactique/05-jeu-de-tete-tacle-compensation.md`, question 2 (on engage quand le ballon est jouable ; rater le ballon sort du jeu, toucher l'adversaire donne une faute), fiabilité moyenne. Aucune source sur le cas simultané. Pas de recherche web (aucun outil web disponible ; l'index ne contient rien sur la Loi 12).

**TESTS (dans R114, et S61 ajoutée au tableau).** Situation S61 `tacle-et-passe` (A7 forcé `PASSER`, B4 à 1,30 m sur le côté forcé `TACLER` au même pas) et variantes `centre`, `degagement`, `tir`, `sans-tacle` (même empreinte que `s61` : aucun tirage consommé), `conduite` (duel comme avant), `avant` et `avant-faute` (duel au pas 1, passe au pas 2 ou faute), `jambes` (contact R58 sans duel). Non-régression : S20, S30 (a), S31 à S34, S50 `cran-3`, S53, S54, S57 inchangées (porteurs figés ou déplacés, à confirmer en relançant) ; `SansTacleNiDribble` 42 `23da.9090.8cd2` et 18 `bb27.28cf.bbce` inchangées. Matchs : l'empreinte change dès qu'un `TACLER` tombe au pas d'une frappe ; attendu pour la graine 42 (`024b.b2d3.1bc1`) et très probablement la 18 (`9c7b.fe0a.be79`) ; nouvelles valeurs à reporter dans `tests/references/empreintes-agents.json`, `TestsDeLaDefenseDesTirs`, `TestsDeLaRetoucheDeLAxe`. Les 1 429 tests passent, plus les nouveaux. Compteur demandé : « duels au sol au pas d'une frappe du même porteur » doit valoir 0 sur toute graine (test de logique, pas un chiffre visé) ; « tacles sans objet » affiché. Aucune retouche pour viser un nombre de tacles.

**À VALIDER PAR RAPHAËL** (points 101 et 102 de la spec). 101 : (a) la frontière « même pas » (0,1 s), sans source ; (b) aucun temps perdu par le défenseur dont le tacle est sans objet, sans source ; (c) aucune faute « en retard » sur le passeur (la Loi 12 en ferait une faute : à faire sourcer par la Recherche ; l'arbitre de l'étape 2 n'a ni avantage ni carton). Proposition : tels quels, à revoir à l'étape des cartons. 102 : une ligne de journal `tacle_sans_objet` pour voir le cas en visionneuse, ou seulement un compteur (format au CTO).

**HORS SPÉCIALITÉ, SIGNALÉ.** Aujourd'hui, au même pas, `ballon_gagne` efface sans trace la passe décidée par l'ancien porteur ; R114 fait disparaître ce cas. Les tacles à un pas d'écart resteront visibles en visionneuse (défenseur figé, passe qui part 0,1 s plus tard) : c'est voulu (défenseur qui s'est jeté et a manqué), à dire à Raphaël pour qu'il ne le prenne pas pour le même défaut.

FAIT : R114 écrite (tacle sans objet face à une frappe au même pas ; tacle un pas avant inchangé), avec S61, tests, cas limites, demandes à la Technique.
FICHIERS : specs/moteur-de-match/01-etapes-1-2.md (R114 après R113, renvoi sous R81, ligne S61, points 101 et 102) ; memoire/seances/2026-12-15-tacle-et-passe/design-tactique.md.
COMMENT VÉRIFIER : lire R114 dans la spec ; après le code, `./simu situation s61 --graine 1` : une ligne `passe` au pas 1, aucune ligne `duel`, le carré 4 n'est jamais figé ; `./simu match --graine 42` : nouvelle empreinte et compteur « duels au pas d'une frappe » à 0 ; `./simu verifier` : tous les tests passent (1 429 plus les nouveaux).
À VALIDER PAR RAPHAËL : points 101 (frontière d'un pas, aucun temps perdu, aucune faute en retard) et 102 (ligne de journal ou simple compteur).
CE QUI RESTE : aucun code ni calcul lancé (hors périmètre) ; positions de S61 faites à la main, à vérifier par le développeur ; Loi 12 à faire sourcer par la Recherche.

## 2026-12-16 : cycle 2 6 lot 1

### design-tactique

FAIT : la spécification du lot 1 (densité défensive, fermeture des lignes) est écrite. Elle contient trois règles, R116 (ombre de couverture), R117 (partage des lignes à fermer) et R118 (une ligne déjà fermée par le sortant, le couvreur ou un partenaire n'est pas doublée). Chacune a sa source, son interrupteur, ses cas limites et six scènes S65 à S70 avec leurs variantes.
Le défaut visé : hors de la zone de danger, les milieux et les attaquants marquent au corps l'adversaire le plus proche, côté but, sans regarder leurs partenaires. Avec le lot, ils se partagent les passes vers l'avant, la plus dangereuse d'abord. La menace va à celui qui arrive le premier sur la ligne, dans sa zone. Les passes en retrait restent ouvertes, c'est voulu (D6).
Aucune valeur nouvelle sans nom : deux noms entrent dans agents.json, `ombre.rayon` (8 m) et `ombre.distance_receveur` (2 m). Les deux sont sans source. Quatre valeurs existantes sont réemployées. Dix points sans source sont numérotés pour 2.6.
Inchangés : la ligne défensive (R77, R78), le sortant (R75, R76, R115), le couvreur (R79) et la zone de danger à h = 1 (R97 à R101). Ce sont les lots suivants.
Tranché sur source : pas de règle sur la taille du bloc. La fiche 01 (F2, FIFA 2022 et UEFA) place le bloc mesuré, 26 m sur 42 m, dans la plage réelle. Le défaut est l'organisation interne, pas la taille.
Renvoi périmé corrigé : S60 à S64 existent déjà, les scènes prennent donc les numéros S65 à S70.

FICHIERS :
- /home/user/jeu-gestion-foot/specs/moteur-de-match/02-cycle-2-6-lot-1-fermeture-des-lignes.md (créé)
- /home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md : un renvoi daté sous R78
- /home/user/jeu-gestion-foot/specs/moteur-de-match/principes-etape-2.md : une ligne « Ajouts », proposition en attente, rien n'est ajouté au tableau

COMMENT VÉRIFIER : lire la section 6 de la spec. Pour chaque scène, elle dit ce que l'on doit voir et ce que montre la variante éteinte. Exemple, S67 : le rond 8 ferme la ligne vers le carré 11 parce que le sortant ferme déjà celle vers le carré 10 ; lot éteint, il double le sortant. Une fois le lot codé, `./simu match --graine 42` et `--graine 18` doivent rendre, lot éteint, `6adb.4c65.52ef` et `6902.564c.223a`.

À VALIDER PAR RAPHAËL (section « À VALIDER », points A à F) :
A. L'ombre est pour les milieux et les attaquants ; la ligne garde le marquage côté but. Le chapitre 7 ne définit le marquage que côté but.
B. Le lot est codé éteint par défaut et allumé dans les scènes ; Raphaël l'allume pour le match après les avoir regardées.
C. Le curseur « serrage du marquage » change de sens pour les milieux : il dit où le joueur se tient sur la ligne. Au cran 1, la passe au sol est fermée mais le ballon long est laissé.
D. Pas de resserrement du bloc dans ce lot.
E. « Premier arrivé là où il faut être » : je le lis comme permis par sa règle « pas de le plus proche ». À confirmer.
F. Les passes en retrait restent ouvertes.

CE QUI RESTE :
- Les nombres de S65 à S67 et S69 sont calculés à la main, au premier pas. `design-technique` doit écrire `calculs/fermeture_des_lignes.py` avant le code, et c'est lui qui fait foi. S68 et S70 dépendent de la décision du porteur : leurs constats sont à confirmer par ce programme.
- Questions pour la Recherche : où se tient l'ombre sur la ligne ; une mesure réelle des lignes ouvertes vers l'avant ; la défense de la passe vers où court le receveur.
- Encore choisis par « le plus proche » : R78 pour la ligne, R79, les preneurs de R101 et le rang 2 de R115. Ils sont listés pour les lots suivants, sans être touchés ici.
- Compteurs hors journal demandés à la Technique : motif `ombre`, menaces fermées et ouvertes, va-et-vient.

### design-technique

PROGRAMME : specs/moteur-de-match/calculs/fermeture_des_lignes.py (jamais lancé, à lancer par le CEO : `python3 specs/moteur-de-match/calculs/fermeture_des_lignes.py`, il doit finir par « RÉSULTAT : aucun écart » ; sinon rendre la sortie à design-technique).

FAIT : relecture technique du lot 1 (R116 à R118, S65 à S70). VERDICT : à préciser. R116 et R117 sont codables avec 11 précisions. R118 telle qu'écrite vide le lot. S68 et S70 sont à revoir avant le code. Le programme rejoue les six scènes pas par pas, avec la lecture écrite de R118 et la lecture proposée, et calcule les notes du porteur.
Défaut principal : le défenseur qui cadre à 2 m du ballon est à moins de 3 m (`passe.couloir_ouvert`) de toute ligne vers l'avant. R118 déclare donc toutes les menaces « déjà fermées » dès qu'un joueur sort. Résultat : S67, A8 reste à sa place ; S68, le lot ne ferme rien. Le passeur, lui, lit ces lignes ouvertes (2.2f, lecture au temps). Proposition G : une ligne est fermée quand le passeur la lirait fermée (f = 1), sans valeur nouvelle.
S70 : le porteur décide au pas 2, avant que les milieux aient bougé ; le lot ne peut rien changer. Proposé : figé 30 pas puis libre. Lot éteint, A8 est déjà à 0,67 m de la ligne vers B10 : B6 jouerait B11, pas B10.
S68 : B9 en (31 ; −3) est aligné avec le ballon et B10 (proposé : (31 ; −6)). 20 pas ne suffisent pas (A10 doit faire environ 11 m) : proposé 40 pas. Positions complètes proposées dans `s68_scene`.
Nombres corrigés : S65 `appel` (B10 à l'arrêt au pas 1 ; au pas 2, D = (30,10 ; 8) et cible (38,52 ; 5,30)) ; S66 (6,35 m et −7,45) ; S67 (couper 0,294) ; S69 (`au_pas` 41, durée 60).
Contradiction préexistante : le texte de R38 exclut les adversaires « entre le porteur et D », le code les compte. L'exemple 3 tient par le code (point H).

FICHIERS :
- /home/user/jeu-gestion-foot/specs/moteur-de-match/calculs/fermeture_des_lignes.py (créé)
- /home/user/jeu-gestion-foot/specs/moteur-de-match/02-cycle-2-6-lot-1-fermeture-des-lignes.md (note en tête, marques « [relecture] » en section 6 et 9, section « RELECTURE TECHNIQUE 2026-12-16 » en fin)
- /home/user/jeu-gestion-foot/specs/modele-de-donnees.md (motif `ombre`, champ de journal, réglages `ombre.*`)

COMMENT VÉRIFIER : lancer le programme. On doit voir, pour chaque scène, qui ferme quelle ligne et les notes du porteur pour S68 et S70. Trois lignes CONFORME prouvent le défaut de R118 : « relecture : règle écrite, B10 ET B11 sont déjà fermées par A6 » (S67), « toutes les menaces sont déjà fermées » (S68) et « lignes de 20 m … toutes déjà fermées ». La dernière ligne doit être « RÉSULTAT : aucun écart ». Lire ensuite la fin de la spécification : verdict, 11 points à préciser, et la liste de ce que doit coder tech-moteur-ia.

À VALIDER PAR RAPHAËL :
- G. R118 : « déjà fermée » = le passeur la lit fermée (f = 1). Autre choix : 3 m, sans compter le sortant.
- H. R38 : aligner le texte sur le code (le défenseur avant le point de chute gêne le lob).
- E à compléter : à attributs égaux, « premier arrivé » = trajet le plus court jusqu'à son propre point d'ombre. A à D et F sont bien posés.

CE QUI RESTE :
- Lancer le programme (CEO). Une ligne ÉCART sur S68 à 40 pas, S69 (un seul relais) ou S70 figé veut dire que la scène est à revoir.
- design-tactique : trancher G avec Raphaël, valider les scènes revues (S68, S70), dire si un receveur déjà marqué par la ligne (B9) doit rester une menace pour le lot.
- La Technique : dire à quel pas le porteur libéré par `puis_libre` décide.

### design-technique-s68

Programme : specs/moteur-de-match/calculs/fermeture_des_lignes.py, `s68_scene()` et `s68()` modifiés (pas lancé : je n'ai pas de terminal). À lancer par le CEO, depuis la racine : `python3 -I specs/moteur-de-match/calculs/fermeture_des_lignes.py`. En cas d'ÉCART, me rendre la sortie de S68.

CAUSE (calculée, R76) : « couper » bat « cadrer » quand V(X) > 0,025 + 1,5 × V(B8) = 0,1229, soit X à moins de 36,0 m du but. Le sortant est à moins de 5 m de toute ligne dès qu'il cadre (point K à 2 m du ballon), donc seule la note compte. B9 (31 ; −6) : V = 0,140, couper 0,350 > cadrer 0,315, d'où le passage au pas 16 (redésignation, A8 alors près de la ligne vers B9). La scène est reprise ; le moteur et le constat ne changent pas.

SCÈNE REPRISE (4 positions, le reste et les 40 pas inchangés) : B9 (33 ; −20) ; A7 poste (42 ; −8) ; A9 poste (46 ; −20) ; A11 poste (54 ; 0).
- Sortant : couper vaut au plus 0,300 (vers B10), presser au plus 0,30, cadrer 0,315 : A8 cadre à chaque redésignation, où qu'il soit. Désigné : A8 garde le rang (k = 19 contre 20 pour A10 au pas 6, 16 contre 18 au pas 11).
- Pas 1, à la main : A10 → B10 en (45 ; 7) ; A7 → B9 en (37,32 ; −12,73) (6,65 m contre 15,15 m pour A11) ; A11 → B11 en (44,25 ; −3,51), avant le point de rencontre W (vers 22 m sur 26,8) ; A9 sans ligne (placement). B9 marqué par A5 (plus A4). B9 est le 7e partenaire le plus proche de B8 : il ne fait pas partie de ses options.
- Lot éteint : la ligne vers B10 est libre (A8 à 0,77 m de la ligne, à 1,85 m du ballon ; A6 couvreur à 4,06 m). Passe vers B10 ≈ 0,078, B7 ≈ 0,041, lob vers B11 ≈ 0,022 : B8 joue vers B10.
- Lot allumé : les lignes vers B10 et B11 sont fermées (f = 1, corps sur la ligne avant W). B7 ≈ 0,041, lob vers B11 ≈ 0,018 (A7 à 2,78 m de B11) : B8 joue vers B7.
Nouveaux contrôles du programme : notes cadrer et couper, B9 hors des 6 options, « cadrer » à toute redésignation, prises et points d'ombre au pas 1, A5 au lieu de A4.

POUR tech-moteur-ia (après une sortie du programme sans écart) :
s68.json ET s68-sans-regle.json : B9 `position` [33, -20] ; A7 `poste` [42, -8] ; A9 `poste` [46, -20] ; A11 `poste` [54, 0] ; `description` réécrite (A10 → B10, A7 → B9, A11 → B11, A9 sans ligne, B9 marqué par A5, A8 cadre jusqu'au pas 40) ; `affichage.pastille` A11 au lieu de A9 (proposé).
TestsDeLaFermetureDesLignes.cs, test S68 (lignes 276 à 301) :
- ligne 282 : (Ferme A7, A10, A11) = (9, 10, 11) au pas 1, et Motif(t1, A, 9) = « placement » ;
- ligne 290 : au pas 40, Motif A8 = « cadrage » ; Ferme A10 = 10, A11 = 11, A7 = 9 (motif « ombre ») ; Motif(t40, A, 5) = « marquage » (A5, plus A4) ; ajouter : A8 a le motif « cadrage » à toutes les trames ;
- ligne 291 : supprimer (A7 et A10 ne regagnent plus leur place) ;
- lignes 294 à 300 : séparer les deux parties. Lot allumé : Fermeture 1 vers B10 et B11, CibleDuChoix ni 10 ni 11 (choix exact : celui du programme, B7 attendu). Lot éteint : choix passe vers B10 ou B11 (B10 au sol attendu), Fermeture vers B10 = la valeur du programme (0 attendu). Ne plus lire d'option vers B9 (hors des options) ;
- DisplayName et commentaire de la ligne 25 : retirer « les deux ÉCART » ; puis relever les empreintes de s68 et s68-sans-regle dans le LISEZMOI.

FAIT : cause des 2 ÉCART de S68 chiffrée (seuil de R76), scène reprise (4 positions), programme et spécification mis à jour, liste des changements pour tech-moteur-ia.
FICHIERS : specs/moteur-de-match/calculs/fermeture_des_lignes.py ; specs/moteur-de-match/02-cycle-2-6-lot-1-fermeture-des-lignes.md (S68, « [reprise du 16] », point 7, cas limite A5) ; ce rapport.
COMMENT VÉRIFIER : lancer la commande ci-dessus. Section S68 : aucune ligne ÉCART ; « A8 désigné … option cadrer à chacune » CONFORME ; À REPORTER « figé 40 : lot allumé, B8 choisit … B7 … ; lot éteint, … B10 … ; preneurs : B9 ← A7, B10 ← A10, B11 ← A11 ». Dernière ligne : « RÉSULTAT : aucun écart ».
À VALIDER PAR RAPHAËL : rien de nouveau. Les positions sont celles d'une scène de test, pas une règle.
CE QUI RESTE : le lancement (CEO). Les nombres ci-dessus sont calculés à la main ; trois marges sont minces : course de A10 jusqu'au pas 40 (environ 33 pas estimés), lob vers B11 contre B7 (0,022 d'écart, à peine plus que deux fois le bruit), rang de A8 contre A10 au pas 6. Le programme tranche. Pas touché aux fichiers du jeu ni aux tests (rôle de tech-moteur-ia).

## 2026-12-16 : cycle 2 6 lot 2

### design-tactique

FAIT : la spécification du lot 2 (déclenchement de la pression) est écrite. Elle a quatre règles, une par question de Raphaël : R119 (un défenseur de la ligne ne sort que s'il est couvert), R120 (le sortant se pose sur la passe la plus dangereuse, et R115 mesure sur ce point), R121 (le couvreur est le premier arrivé derrière le sortant, dans sa ligne) et R122 (la ligne se partage les attaquants, sans doublon). Chaque règle a sa source, son interrupteur et ses cas limites. Il y a cinq scènes, S71 à S75, dont l'exemple de Raphaël (S75). La spec ne sera codée qu'après son regard sur le lot 1.
Un seul nom nouveau : `sortie.angle_max` (45°, sans source). Valeurs réemployées : `axe.distance_couverture`, `marquage.*`, `defense.distance_cadrage`. Dix points sans source sont numérotés.
Point important : R115, déjà allumée, choisit déjà « le premier arrivé au point côté but », au temps. Le signal du diagnostic (« 29 % des sortants à plus de 3 m du mieux placé ») est mesuré en mètres, porteur immobile. Une partie peut donc être voulue (porteur qui court vers le sortant). Il faut rejouer les exemples et remesurer avec la mesure de R115 avant de coder (section 8).
Hors lot, dit tel quel : la zone de danger (l'exemple 4 du diagnostic, pas 696, n'est pas visé), sortir pendant le vol du ballon, la montée de la ligne derrière le sortant, le rang 2 de R115.

FICHIERS :
- /home/user/jeu-gestion-foot/specs/moteur-de-match/03-cycle-2-6-lot-2-declenchement-de-la-pression.md (créé)
- /home/user/jeu-gestion-foot/specs/moteur-de-match/02-cycle-2-6-lot-1-fermeture-des-lignes.md : renvoi vers le lot 2 dans « Hors périmètre »
- /home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md : un renvoi daté avant celui du 2026-12-13, sous R79

COMMENT VÉRIFIER : lire « En bref, pour Raphaël » (un tableau, une ligne par question), puis la section 6. S75 montre le défaut : lot 1 seul, R79 fait couvrir le milieu A6, qui lâche B10 entre les lignes. Lot 2 allumé, A4 couvre dans la ligne et A6 ferme la passe vers B10. Une fois le lot codé, `./simu match --graine 42` et `--graine 18`, lot 2 éteint, doivent rendre `6adb.4c65.52ef` et `6902.564c.223a`.

À VALIDER PAR RAPHAËL (points A à H de la spec) :
A. Sans couverture, le central tient la ligne. L'autre choix est de le faire tenir à distance.
B. Le coût de cette règle : un porteur peut rester plus longtemps sans sortant (compteur b).
C. L'angle ferme la passe la plus dangereuse, au lieu d'orienter le porteur vers la touche.
D. Le couvreur est pris dans la même ligne que le sortant.
E. Sortir pendant le vol du ballon : renvoyé à un lot suivant.
F. Plus de « plus proche » dans la ligne : le premier arrivé, au temps.
G. Le lot est codé éteint par défaut.
H. L'ordre de travail : le lot 1 à l'œil, puis la remesure, puis le programme, puis le code.

CE QUI RESTE :
- Les nombres de S71 à S74 sont calculés à la main, au premier pas. S75 et les variantes qui dépendent du passeur (S72 `sans-regle` et `deux-menaces`, S75) doivent être confirmées par `calculs/declenchement_pression.py`, à écrire par `design-technique`.
- Six questions sont posées à `recherche-tactique` (section 15) : qui sort quand deux ont accès, la distance du couvreur, qui couvre un milieu, l'angle ou l'orientation, le central sans couverture, le partage dans la ligne.
- La remesure du signal 3 avec la mesure de R115, à demander à `qualite-realisme`.
- La ligne 50 de `FermerLesLignes.cs` lit le couvreur de R79 : elle est à adapter quand R121 sera codée.

### design-tactique-revision

FAIT : le lot 2 est révisé en « sortir ou tenir », sur le retour de Raphaël et ses principes (fiche 09). R119 à R122 sont gardées, R120 est précisée (la passe la plus dangereuse d'abord, sinon l'intérieur si le porteur est sur un côté) et trois règles sont ajoutées. R123 : un défenseur de la ligne ne sort pas si le point de rencontre est à plus de 5 m devant elle au cran 3 (contre « trop tôt »). R124 : celui qui sort ralentit en approchant, sans lâcher un porteur qui file (contre « trop fort »). R125 : la ligne se resserre derrière un de ses membres qui sort, à 10 m au plus entre voisins ; les latéraux rentrent et peuvent couvrir.
Il y a sept interrupteurs. S71 à S75 sont gardées, S75 est récrite, et S76 (trop tôt ou tenu), S77 (cadrer sans se jeter) et S78 (les latéraux) sont ajoutées. Chaque scène a une variante où l'autre joueur bouge.

FICHIERS :
- /home/user/jeu-gestion-foot/specs/moteur-de-match/03-cycle-2-6-lot-2-declenchement-de-la-pression.md (révisé)
- /home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md (renvoi sous R79 mis à jour)
- /home/user/jeu-gestion-foot/specs/moteur-de-match/02-cycle-2-6-lot-1-fermeture-des-lignes.md (renvoi R119 à R125)

COMMENT VÉRIFIER : lire « En bref » (une ligne par morceau du retour), puis S76, S77 et S78 en section 6. Chacune oppose la règle allumée à la règle éteinte. Exemple : dans S76, le central reste dans la ligne et le milieu presse ; éteinte, il sort à 7 m devant ses partenaires. Une fois le lot codé, `./simu match --graine 42` et `--graine 18`, lot 2 éteint, doivent rendre `6adb.4c65.52ef` et `6902.564c.223a`.

À VALIDER PAR RAPHAËL (A à H gardés, I à M nouveaux) :
I. 5 m de profondeur au cran 3, qui varie avec effort_pressing (2,5 m au cran 1 et 7,5 m au cran 5).
J. S75 : avec 5 m, le central ne sort plus sur l'avant-centre qui décroche à 8 m. C'est un milieu qui sort, et B10 n'est plus fermé. Raphaël choisit à l'œil entre S75 et `s75-sans-profondeur`. La valeur n'est pas fixée sur cette seule scène.
K. Le moteur ne punit pas une approche rapide (pas d'orientation du corps, la feinte ne lit pas la vitesse) : R124 change seulement le temps d'arrivée.
L. R125 passe après R122 : le latéral lâche l'ailier près de la touche pour garder l'axe (lecture du principe collectif 1 et de A15).
M. La rotation vers l'intérieur n'est gardée que si le programme montre un effet sur le porteur (S72 `cote`).

CE QUI RESTE AVANT DE CODER :
- Rejouer les exemples 1 à 3 du diagnostic (section 8, point 2). Nouveau critère (iv) : à quelle profondeur le central va chercher le porteur.
- Remesurer le signal 3 avec la mesure de R115 (`qualite-realisme`) et relever la profondeur des sorties, lot 2 éteint.
- `calculs/declenchement_pression.py` (`design-technique`) doit confirmer les nombres faits à la main, en particulier S72 `cote`, S75 au pas 41, S76 `il-avance`, S77 et S78.
- Si le lot 1 est désormais allumé par défaut, relever ses empreintes.
- Les sept valeurs nouvelles sont sans source (points 11 à 15). Trois questions sont ajoutées pour `recherche-tactique` (vii à ix).
- Lots 3 et 4 : non spécifiés. La section 7 liste ce qui dépend de R123, R124 et R125.

### design-technique

PROGRAMME : `specs/moteur-de-match/calculs/declenchement_pression.py`. Il n'a jamais été lancé : c'est au CEO de le lancer (`python3 declenchement_pression.py` depuis `specs/moteur-de-match/calculs/`). Il simule le jeu pas à pas, de 0,1 s : R7/R8 (`course.py`), le départ arrêté de R115, la ligne et les menaces du lot 1, R76 à R79, les notes du porteur avec le dribble de R47 et l'usure. Il couvre S71 à S78, avec les variantes écrites et les variantes proposées, et les tests (4), (9), (10) et (11).

VERDICT : à préciser, sans blocage. Les sept règles sont codables si les précisions P1 à P14 sont acceptées. P1 est la plus importante : les filtres R119 et R123 doivent jouer aussi dans le test « un autre de rang 1 » du cas (e). Sinon, on change de désigné à chaque pas.

Scènes qui ne montrent pas ce qu'elles annoncent (on change la scène, pas le constat) :
- S76 `il-avance` : A6, déjà sur le porteur et de rang 1, garde la sortie. A3 ne sort jamais. Correction : la variante se joue sans A6, sur 70 pas. A3 sort vers le pas 26, et la rencontre se fait à environ 3,2 m devant sa ligne.
- S77 `il-fuit` : A6, posté en (42 ; 0), prend la sortie vers le pas 12. Correction : sans A6, sur 40 pas. Sans le terme w_P / m, A3 suit à environ 5,4 m.
- S72 `cote` et S75 au pas 41 : le cadreur est posé à 2 m pile, la borne exclue du dribble de R47, donc l'arrondi décide. Proposition : le « dribble » du porteur est mis à 0 dans ces deux scènes. Le programme calcule les deux branches.
Nombres corrigés : 4,62 ; 0,69 ; 1,53 ; 6,33 ; 14,59 ; (29,32 ; 10,05) ; S71 `seul-sans-regle` 33 m ; S78 : deux intervalles, et non trois. Durées : 60 pas pour S73 `conduite`, S74 `appel` et S78 `conduite`. Les vitesses de S77 sont des plafonds (4,66 m/s lot éteint).
Frottement avec le lot 1 : `FermerLesLignes` doit exclure le couvreur de R121, et non celui de R79. R118 lit la cible de R120.

FAIT : relecture du lot 2 (R119 à R125). Note en tête de la spec, marques « [relecture] » en section 6, section finale avec VERDICT, P1 à P14 et 11 points à coder. Programme de vérification écrit.
FICHIERS :
- specs/moteur-de-match/calculs/declenchement_pression.py (créé)
- specs/moteur-de-match/03-cycle-2-6-lot-2-declenchement-de-la-pression.md (note en tête, section 6, section finale)
- specs/modele-de-donnees.md (section 7 : motif `resserrement`, 7 réglages, 7 clés ; section 8 : les deux sens de « couvert »)
- memoire/seances/2026-12-16-cycle-2-6-lot-2/design-technique.md
COMMENT VÉRIFIER : le CEO lance le programme. On doit voir une ligne « OK » ou « ÉCART » par contrôle, puis la liste des nombres à reporter. Les points à regarder sont S72 `cote` (B6 part-il vers la touche ?), S75 au pas 41, le pas de sortie de A3 dans S76 `il-avance` proposée, les vitesses de S77 et l'intervalle maximal de S78. Chaque ÉCART me revient pour correction. Dans la spec, on cherche « [relecture] » et la section « RELECTURE TECHNIQUE 2026-12-16 (lot 2) ».
À VALIDER PAR RAPHAËL : P1 (portée des filtres R119/R123) ; P10 (R121 ne joue pas pendant un duel) ; le « dribble » du porteur mis à 0 dans S72 `cote` et S75, si les branches divergent ; la reprise de S76 `il-avance` et de S77 `il-fuit` sans A6.
CE QUI RESTE : je n'ai pas de terminal, donc le programme n'a pas été lancé et les nombres sont faits à la main. Les points A à M de la spec relèvent de design-tactique et de Raphaël : je ne les ai pas touchés.

## 2026-12-21 : monde du jeu recherche

### design-monde

FAIT : spécification de la génération du monde (6 pays inventés, 334 clubs, environ 10 500 joueurs, histoire de 20 saisons, 32 règles M1 à M32, tests T1 à T14), noms.json de départ, programme de contrôle. Le programme n'a PAS été lancé : aucun terminal dans cette séance, donc aucune mesure réelle, seulement des calculs à la main.
FICHIERS : /home/user/jeu-gestion-foot/specs/monde/01-generation-du-monde.md (115 lignes) ; /home/user/jeu-gestion-foot/specs/monde/calculs/generation_controle.py ; /home/user/jeu-gestion-foot/jeu/donnees/monde/noms.json ; /home/user/jeu-gestion-foot/specs/monde/00-contrat-joueur.md (noms des champs de potentiel ajoutés).
COMMENT VÉRIFIER : le CEO lance `python3 -I specs/monde/calculs/generation_controle.py 42` (puis 7 et 18). On doit voir 14 lignes OK, aucun ECHEC, puis une ligne par pays (signaux : champions sur 20 saisons, part de D1 sur 10 ans, parts des géants). Un ECHEC ou une erreur Python vient d'un défaut du programme ou d'un réglage : à corriger avant de passer la spec à la Technique. Raphaël ouvre noms.json et dit si un nom lui rappelle un vrai nom.
À VALIDER PAR RAPHAËL : C1 taille du monde (reco 6 pays) ; C2 écart de niveau entre divisions (reco moyen, β = 4) ; C3 monde ouvert ou verrouillé (reco η = 0,30) ; C4 mélange de pays égalitaires et inégaux (reco mélange). Aussi : pas de carrières de joueurs simulées (seul le palmarès des clubs a un passé).
CE QUI RESTE : lancer le programme (non fait, pas de Bash) et corriger si un test échoue ; relecture des listes de noms par la Qualité avec recherche web (lieux et clubs, combinaisons proches de vrais noms) ; liste « sans source » SS1 à SS20 pour la Recherche (le principal : écart de niveau entre divisions, décalages de poste, courbe de marge de progression) ; les 7 attributs réservés du chapitre 3 non générés ; passage vers jeu/donnees/equipes/ non spécifié. À signaler : la valeur de départ « nombre de champions » et « 68 % du temps en D1 » reposent sur des sources faibles (R1, R3).
