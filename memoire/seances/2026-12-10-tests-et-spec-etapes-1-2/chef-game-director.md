# Le Game Director (`chef-game-director`)

Mission « tests décidables et spécification des étapes 1 et 2 », 2026-12-10. Ce fichier ne contient que ce que cet agent a dit, mot pour mot.

## 1. Le plan de mission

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

## CONSIGNE 1, à transmettre mot pour mot à `design-tactique`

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

## CONSIGNE 2, à transmettre mot pour mot à `design-equilibrage` (après la tâche 1)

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

## CONSIGNE 3, à transmettre mot pour mot à `design-technique` (après les tâches 1 et 2)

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

## 2. La relecture des livrables

RAPPORT DE RELECTURE : tests décidables et spécification des étapes 1 et 2

S = /home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md
T = /home/user/jeu-gestion-foot/specs/equilibrage/01-tests-decidables-etapes-1-2.md
M = /home/user/jeu-gestion-foot/specs/modele-de-donnees.md

### 1. Les huit critères

1. En partie : fiches complètes (T l.133-206), mais six tests sur vingt-trois sans tous leurs champs au journal (S l.93-97).
2. Rempli : sept fourchettes identiques à la fiche statistiques, lignes « Établi » (l.97 à l.196) ; sources non relues à l'œil (T l.8).
3. Rempli : « Sous cinq, selon la lecture » en tête (T l.17).
4. Rempli, une réserve : gardien R68-R74 (S l.336) ; R57 intercepte dès l'étape 1, sans marque (S l.113).
5. Rempli : Q1 à Q7, proposition, autre option, effet sur les tests (S l.1058-1100).
6. En partie : événements marqués (S l.841) ; `type` heurte l'enveloppe, gardien et ligne défensive absents du journal (S l.26, l.42).
7. Non rempli : verdict « à préciser » (S l.9).
8. En partie : 89 règles ont un moyen (S l.117) ; 39 situations sans coordonnées, S18 et S19 fausses à la main (S l.25).

### 2. Verdict

- Spécification : acceptée avec réserve, repart une fois.
- Liste des tests : acceptée avec réserve, ajustée ensuite.
- Modèle de données : provisoire (M l.72, section 9).
- Non couvert par les deux lancements : la contre-relecture de `design-technique` et la mise à jour du modèle. Le critère 7 restera non confirmé ; je ne dirai pas « codable » à sa place. Au CEO : troisième lancement, ou Qualité.
- Autres équipes : Technique (demandes 1 à 11, gardien et ligne au journal, outil à deux scénarios), Qualité (sources), Opérations (personne n'a le moteur pour spécialité).

### 3. Garde-fou

Texte du board : « moins de cinq tests » (/home/user/jeu-gestion-foot/memoire/decisions/2026-12-10-que-construire-en-premier.md, l.592).

- À la lettre : 22. Appuyés par une source : 13 (5 établis, 8 de sens). Franchi.
- En repères chiffrés établis (votes l.155, l.348) : 5 tests sur 4 indicateurs, fautes affaiblies comprises ; 4 sur 3 sans elles ; 2 sans Q6. Pas franchi, ou de justesse.

De mon angle : franchi, par les tests de sens. Ce sont eux qui jugent la promesse, un réglage qui se voit, pas le nombre de passes. Limite : un vert dit « l'effet existe », pas « il se voit » (T l.74). Raphaël choisit la lecture, Q7 comprise ; la stricte renvoie au board.

### 4. À valider par Raphaël : le tri

Cinq choix de jeu :

1. Q5. Les consignes d'équipe (hauteur du bloc, compacité, jeu court ou long, tirs de loin) agissent-elles dès le prototype ? Proposé : oui.
2. Q6. Un match dure-t-il 56 minutes fixes de ballon en jeu, plutôt que 90 d'horloge ? Proposé : oui.
3. Q1, Q4. Le jeu s'arrête-t-il déjà (faute sur tacle, touche, six mètres, coup franc), sans corner, penalty ni carton ? Proposé : oui.
4. M9. Les tests chiffrés n'entrent dans la règle des trois cycles, déjà décidée, qu'à l'étape 2 ? Proposé : oui.
5. Le test à l'œil, absent de la liste (T l.605) : gardé à côté du tableau ? Ma proposition : oui, hors compte.

Choix de construction, notés, révisables, validés en bloc : Q2, Q3 ; points 8 à 19 (le 9, noms des attributs, provisoire) ; M1 à M3, M5 à M8, M10 ; statut d'`ETA5`, des tests sans source, de C3.

### 5. Avis de chef

Rien n'est jouable ; mais l'exemple 3 (S l.943) est déjà une histoire de joueur : un bloc haut étiré qui offre une seconde à l'adversaire.
Inquiétude : aux valeurs de départ, le porteur conduit au lieu de passer (T l.538) : premiers lots rouges, cycles brûlés.
Et l'étape 2 n'ajoute aucun test établi (T l.35) : les duels n'ont que deux tests de sens sans source.

Mémoire : non consultée (aucun outil de mémoire dans cette session).

## CONSIGNE DE REPRISE 1, à transmettre mot pour mot à `design-tactique`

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

## CONSIGNE DE REPRISE 2, à transmettre mot pour mot à `design-equilibrage` (après la reprise 1)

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
