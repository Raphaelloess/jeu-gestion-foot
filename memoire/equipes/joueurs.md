# Équipe Joueurs

Dirigée par `chef-supporter`. Tout ce que ses agents ont dit, mot pour mot, séance après séance. Ce fichier est fabriqué à partir de `memoire/seances/` : on ne le modifie pas à la main.

## 2026-12-10 : que construire en premier

### Le Supporter (`chef-supporter`)

### Tour 1 : position, sans voir les autres

POSITION : B. Le prototype du moteur de match d'abord, à condition qu'on puisse regarder le match (des pastilles suffisent).

POURQUOI :
1. C'est ce qui me fait installer. Un jeu de gestion en texte avec des résultats sortis d'une table, j'en ai dix. Une tactique que je vois s'exécuter sur le terrain, aucun.
2. Les résultats de A seraient provisoires : le calcul rapide doit être calibré sur le moteur complet, qui n'existe pas. Un classement qui sonne faux, je le repère et je décroche.
3. Un match, Raphaël peut le juger à l'œil comme n'importe quel fan : ça ressemble à du foot ou pas.

RISQUE PRINCIPAL : longtemps sans club, sans saison, sans raison de revenir le lendemain. Et un match sans appels ni pressing peut paraître mort alors que le fond est sain.

CONDITIONS : mon hypothèse est que les étapes 1 et 2 incluent un affichage minimal ; la fiche ne le dit pas. Critère à la place de la date : un test à l'aveugle. Raphaël regarde dix matchs sans connaître les réglages et reconnaît quelle équipe joue bloc bas ou ligne haute, au moins huit fois sur dix. Les scores sur mille matchs restent plausibles (repères à fournir par la Recherche football). Si le test échoue encore après cinq séries de corrections (chiffre à fixer par le board), plan de repli.

CE QUI ME FERAIT CHANGER D'AVIS : si les étapes 1 et 2 ne donnent rien de regardable, seulement des chiffres en ligne de commande. Alors A : au moins j'ai mon club et un classement.

CONFIANCE : moyenne

Hors format : les seuils « huit sur dix » et « cinq séries de corrections » sont mes propositions, pas des faits du doc.

### Tour 2 : le débat, après lecture des autres

DÉSACCORDS :
- chef-operations : un match rejoué « en texte », je ne peux pas le juger.
- chef-production : trois tours au total, c'est jeter un moteur qui progresse encore. La stagnation, oui ; le couperet, non.
- chef-avocat-du-diable : A « isole la méthode », mais sur un classement inventé que personne ne peut trouver juste ou faux. Et hauteur du bloc, compacité, jeu court ou long se voient dès le placement.
- chef-cto, chef-moneymaker, chef-vision-long-terme : cibler les buts sans gardien, c'est mesurer du faux.

CE QUE JE CONCÈDE :
- chef-avocat-du-diable : ma « ligne haute » dépend des appels (étape 3). Son gardien provisoire : je prends, un match sans gardien ne ressemble à rien. Et réussir B ne prouve pas le pressing.
- chef-bon-sens, chef-recherche : mes « scores plausibles » tombent.
- chef-cmo : ses paires à réglage unique valent mieux que mon test.
- chef-direction-artistique : l'œil peut être trompé par la fluidité.

POSITION FINALE : B maintenue ; test modifié, à cause de l'avocat du diable et du CMO.

VOTE : B. Raphaël lance un match en pastilles rejoué par graine, avec gardien provisoire, et 1 000 matchs avec tableau vert ou rouge (passes, tirs, possession, duels ; fourchettes de la Recherche, hors buts). Mesure : dix paires de matchs, même graine, un réglage changé ; il le nomme 8 fois sur 10. Arrêt : trois cycles consécutifs sans test gagné, repli (chiffres proposés). Même test rejoué à l'étape 4.

Hors format : hypothèses prises, pas des faits du doc : le « gardien provisoire » et l'affichage en pastilles ne figurent pas dans les étapes 1 et 2 du chapitre 7 ; les seuils « 8 sur 10 » et « trois cycles consécutifs » sont des propositions à valider par Raphaël. Le rattachement de la ligne haute à l'étape 3 est la lecture de l'avocat du diable, que je reprends.

## 2026-12-13 : board methode etape 2

### chef-supporter

### Tour 1 : position, sans voir les autres

POSITION : A, en mettant « protéger l'axe devant le but » en premier. Ça couvre B de fait, sans en faire une étape à part.

POURQUOI :
1. Moi, devant un match, ce que je repère d'abord, c'est l'absurde, pas le score. Aucun des 155 tirs n'a un défenseur de champ entre le tireur et le but : c'est un trou dans la défense, pas un chiffre mal réglé. Je ne veux pas qu'on y réponde par un réglage chiffré. Il faut ajouter le principe qui manque, et c'est exactement ce que dit A. Les 54 buts ne sont que le symptôme.
2. Corriger chaque déséquilibre dès qu'il apparaît (C), ça donne ce qu'on a vu avec la passe de 1:27 : une rustine en casse une autre. Un joueur sent ça tout de suite, quand l'équipe fait un truc bizarre un match sur deux sans qu'on sache pourquoi. Je préfère une défense complète et cohérente, même imparfaite, à une défense rapiécée.
3. Raphaël a raison sur le fond : un défenseur qui ne fait ni tacle, ni duel, ni jeu de tête, ce n'est pas un défenseur. Juger l'équilibre de la défense avant qu'elle sache défendre, c'est juger un match à 10 contre 11.

RISQUE PRINCIPAL : arriver en 2.6 avec un moteur qui produit des matchs absurdes sur plusieurs points à la fois, et ne plus savoir quel principe cause quoi. Pour Raphaël, qui teste à l'œil, ce serait la pire situation.

CONDITIONS :
- Ajouter les principes un par un, chacun testé sur son propre comportement : le tacle part-il au bon moment, la tête est-elle disputée. On ne juge pas le score à ce moment-là.
- Tout comportement qu'un fan trouverait ridicule en regardant le match compte comme défaut de logique, et se corrige tout de suite : tir sans personne devant, passe aberrante, joueur figé.
- La cause du marqueur qui part 0,6 s après le receveur est vérifiée en même temps que l'axe. Si c'est un bug et pas un principe manquant, on la corrige tout de suite.

CE QUI ME FERAIT CHANGER D'AVIS : si le CTO montre que le retard de 0,6 s du marqueur est à lui seul la cause des 54 buts, un bug d'une ligne, je passe à B : on le règle d'abord, c'est plus propre. Et si, après « protéger l'axe », on voit encore des tirs sans défenseur, alors le problème n'est pas un principe manquant, et je revois ma position.

CONFIANCE : moyenne. J'en suis sûr sur le fond, mais je ne sais pas ce que coûte chaque principe à construire.

PROPOSITIONS LIBRES :

1. Une liste des « absurdités de supporter » à repérer à l'œil dans la visionneuse : tir sans défenseur, passe en retrait de 60 m, joueur immobile pendant une action, but sans que personne ne revienne défendre, gardien qui ne bouge pas. Raphaël la coche sur chaque fiche de test, en plus de la consigne propre à la tâche.
   Intérêt réel : c'est exactement ce que fera un vrai joueur en voyant un match, et c'est ce qui le fera désinstaller. Ça attrape tôt les effets de bord du genre « 1:27 », sans viser aucun chiffre.
   Coût : faible. Une page écrite une fois (mon équipe, via joueur-expert ou joueur-tacticien), puis 2 à 3 minutes de plus par test pour Raphaël.

2. Un match témoin fixe, même graine et mêmes équipes, rejoué après chaque principe ajouté, avec 2 ou 3 séquences repérées (une attaque dans l'axe, un centre, un contre).
   Intérêt réel : Raphaël voit de ses yeux ce que chaque principe a changé, au lieu de lire un total de buts. C'est le « est-ce que je comprends ce que mon choix a changé » côté développement. Et c'est la meilleure protection contre le risque principal d'A.
   Coût : faible à moyen. Le CTO fixe la graine et les séquences une fois, puis il suffit de rejouer un seul match, pas un lot de 1 300.

(Pas de troisième : le reste attendra un moteur qui sait défendre.)

Note : je n'ai lu que la fiche. Je n'ai ouvert aucune autre source et je n'ai rien tiré de la mémoire.

### Tour 2 : débat et étude des propositions

chef-supporter, tour 2

DÉSACCORDS :

1. Le retard de 0,6 s du marqueur. Je ne suis pas d'accord avec Opérations ni avec Moneymaker, qui le rangent d'office parmi les défauts de logique « à corriger en route ». Si on « corrige » ce retard, on fabrique un défenseur qui démarre avant que la passe parte. Moi, devant l'écran, je repère ça aussi vite qu'un tireur seul : un défenseur télépathe, c'est aussi faux qu'un défenseur endormi. La Recherche a raison sur le fond. Un vrai défenseur ne rattrape pas son retard au réflexe, il le rattrape parce qu'il était déjà bien placé, côté but. Le seul cas où je parle de défaut de logique, c'est celui du Game Director : un marqueur qui reste planté alors que la passe est visible depuis longtemps. Ma position : on fait le diagnostic sans toucher au code que propose le CTO, on garde les 0,7 s sans source contraire, et on règle le problème par le placement de l'axe.

2. Le point d'arrêt après l'axe. Je suis avec l'Avocat, le CMO et Opérations, contre ceux qui veulent enchaîner directement. Je ne demande pas un seuil chiffré. Je demande un coup d'œil : sur le match 42, est-ce que je vois enfin des défenseurs entre le tireur et le but ? Si oui, on passe à 2.3 tout de suite, quel que soit le score. Si non, ça ne sert à rien de tester un tacle : il n'y aura jamais personne au contact pour le tenter. Ce coup d'œil coûte une fiche à Raphaël, pas une étape.

3. La fiche 2.2g + 2.2h avant tout nouveau code. Production a raison. Construire l'axe sur deux tâches que personne n'a regardées, c'est poser un étage sur des fondations qui n'ont pas été contrôlées. Je ne veux juste pas que ça bloque la recherche sur l'axe : elle ne touche pas au code, elle peut partir maintenant.

4. Qui trace la frontière entre défaut de logique et ajustement chiffré. Là, je ne suis pas d'accord avec Moneymaker, qui veut que le CTO tranche seul. La bonne définition est celle du Game Director, de Bon Sens et de l'Avocat : quelqu'un qui regarde un seul match, sans compteur, dit « aucun joueur ne fait ça ». C'est un jugement d'œil, et l'œil du projet, c'est Raphaël (la passe de 1:27, c'est lui qui l'a vue). Donc Raphaël valide la phrase une fois. Au quotidien, le CTO range chaque défaut dans une case, et Raphaël peut le changer de case quand il passe sa fiche. Sur la règle d'Opérations (« dans le doute, en 2.6 ») : d'accord pour tout ce qui ne se voit que dans un lot. Mais si ça se voit à l'écran, ça ne part pas en 2.6.

CE QUE JE CONCÈDE :
- La Recherche m'a convaincu sur les 0,6 s. Au tour 1, je disais « si c'est un bug, on corrige tout de suite ». Je retire l'idée qu'un retard réaliste puisse être un bug. Ce qui serait un bug, c'est un défenseur qui ne réagit pas du tout.
- La Recherche et Production ont raison : la liste A, c'est surtout des gestes, avec un seul principe de placement. La couverture et le cadrage vers l'extérieur manquent. Un fan les remarque tout de suite (l'arrière central qui monte au duel sans que personne ne couvre derrière lui).
- L'Avocat a raison : si 2.6 se passe mal, ça peut faire tomber les 22 agents pour une simple raison de méthode. Or c'est justement ce qui me ferait acheter le jeu. Il faut écrire avant 2.6 comment on compte les 3 cycles.
- Bon Sens et Opérations ont raison sur le coût : un board complet pour une question de méthode, c'est cher.

POSITION FINALE : modifiée sur deux points, le fond ne change pas. Je reste sur A, l'axe en premier. Ce qui change : 1) j'ajoute le coup d'œil après l'axe (objection 3 de l'Avocat : sinon on teste 2.3 dans des situations qui n'existent pas en vrai) ; 2) le retard de 0,6 s n'est plus pour moi un bug à corriger, c'est un point à diagnostiquer (argument de la Recherche sur le placement).

VOTE : A, sous cette forme :
1. D'abord la fiche 2.2g + 2.2h sur le Mac. En parallèle, la recherche sur l'axe part, sans code.
2. Ensuite le principe « protéger l'axe et le but », avec sa source, plus le diagnostic sans code sur le marqueur. On ne touche pas aux 0,7 s sans source.
3. Un coup d'œil de Raphaël sur le match 42 : est-ce que des défenseurs se placent dans le cône de tir ? Aucun seuil. Si oui, on passe à 2.3.
4. Puis 2.3a-b, 2.3c et 2.4. Un défaut visible à l'œil sur un seul match se corrige en route. Tout le reste est noté et attend 2.6.
5. La frontière tient en une phrase validée par Raphaël. Le CTO classe, Raphaël peut reclasser.

PROPOSITIONS :
P1 : oui. Je la porte. On en fait une seule page commune avec la planche de la DA, cochée à chaque fiche, en 2 ou 3 minutes. C'est la liste de ce qui fait désinstaller un vrai joueur.
P2 : oui. Le match témoin d'abord, c'est le moins cher. L'extraction automatique des instants vient ensuite si les fiches s'allongent. Raphaël doit voir ce qu'un principe a changé, sans lire un total de buts.
P3 : oui. Pour quasiment rien. Moi, un devlog avec « voilà ce que faisait notre moteur avant de savoir défendre », je le lis et je le partage. Ces images-là, on ne pourra plus les refaire après.
P4 : oui. Une page boutique sans match montrable, c'est une promesse, et je n'y crois pas.
P5 : oui. C'est mon test à moi : est-ce que j'envoie ces 30 secondes à mes potes ? Si on ne comprend pas pourquoi le but est arrivé, les 22 agents ne servent à rien pour le joueur.
P6 : oui si la liste P1 est cochée à chaque fiche et si P7 existe. Sinon, une régression du genre de la passe de 1:27 reste cachée trois tâches de plus.
P7 : oui. Un défaut déjà vu qui revient, c'est le pire. Côté joueur, c'est la mise à jour qui casse ce qui marchait. À fusionner avec la banque de scènes de Vision.
P8 : oui si Raphaël garde le droit de demander le board complet, et si les propositions libres ont un canal ailleurs. Je ne vois aucun intérêt joueur à dépenser un million de tokens là-dessus.
P9 : oui si ça reste léger (une ligne par tâche). C'est aussi la base de ce que les moddeurs voudront comprendre un jour.
P10 : oui, au verdict au plus tard. C'est la promesse du jeu : si je ne vois pas la différence entre bloc bas et pressing haut, je me sens volé.
P11 : oui si ça reste un outil de développement, jamais dans le jeu vendu. Un cône de tir affiché en jeu, on frôle la vérité affichée. Pour Raphaël, c'est son œil en mieux.
P12 : oui, noté et jamais visé. C'est ce qui permet de savoir en 2.6 quel principe a fait quoi, et donc de ne pas perdre les 22 agents bêtement.
P13 : oui si le CTO confirme que ça ne coûte pas un interrupteur ingérable par règle. Je n'ai pas d'angle joueur dessus, sauf que ça sert P12.
P14 : oui, en priorité. Si le lot est 10 fois plus lent, c'est une régression. Attendre 1 h 45 qu'une barre se remplisse, je déteste ça comme joueur, et Raphaël en paie le prix à chaque cycle.
P15 : oui. Je ne veux pas que le pilier qui me fait acheter le jeu tombe à cause d'une règle de comptage floue. On l'écrit avant de voir les chiffres.
P16 : oui. Liste fermée, ajouts validés par Raphaël. Couverture, cadrage, tenir la ligne : un fan voit tout de suite une défense qui n'en fait aucun. Sans liste, « tous les grands principes » n'a pas de fin.
P17 : oui. Sans repère réel, « 0 défenseur sur 155 tirs » ne se compare à rien. Et un tir contré, c'est un vrai moment de match que j'ai envie de voir.
P18 : oui. Je n'ai pas d'angle joueur dessus, mais c'est gratuit et ça montre où part le forfait.
P19 : oui, seulement après le verdict s'il conclut à 22 agents. Une page boutique qu'il faudrait refaire après un repli par zones, c'est la meilleure façon de décevoir les premiers qui l'ont mise en liste de souhaits.
