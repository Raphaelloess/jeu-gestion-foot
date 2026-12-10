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
