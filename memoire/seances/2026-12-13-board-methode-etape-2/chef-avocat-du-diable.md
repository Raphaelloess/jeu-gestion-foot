# chef-avocat-du-diable, board du 2026-12-13 : méthode de l'étape 2

Réponses rendues par l'agent, recopiées par le CEO depuis tour-1-reponses.md et tour-2-reponses.md.

## Tour 1 : position, sans voir les autres

AVOCAT DU DIABLE, tour 1 (je ne vote pas)

ATTAQUE : l'option A (« principes d'abord, chiffres en 2.6 »). C'est celle que Raphaël propose, et B n'en est qu'une variante. A paraît propre, mais elle déplace toute la dette d'équilibrage dans la seule fenêtre où le compteur de repli tourne.

POURQUOI :
1. **[Peut tuer la décision] A concentre les déséquilibres là où la règle des 3 cycles s'applique.** D'après memoire/suivi-des-etapes.md (ligne 57) et la décision du 2026-12-10, les tests chiffrés ne comptent dans la règle des 3 cycles qu'à partir de 2.6. Aujourd'hui, chaque déséquilibre se corrige hors compteur. Avec A, on arrive en 2.6 avec quatre principes nouveaux (axe, duel et faute, tacle et dribble, tête) dont les défauts s'additionnent. Voici le scénario d'échec. 2.3 et 2.4 sont livrées proprement. Le lot de 2.5 sort 30 buts et des fautes absurdes, avec trois causes enchevêtrées. Les cycles 1, 2 et 3 de 2.6 corrigent une cause, en réveillent une autre, et aucun test ne passe au vert. Le repli par zones s'applique, et le pilier « 22 agents » tombe pour un problème de méthode, pas de faisabilité. Ce qui ferait tomber l'objection : une règle écrite avant 2.6 qui dise ce qu'est un « cycle sans progrès » quand plusieurs principes entrent ensemble. Ou la preuve, sur les tâches 2.2a à 2.2h, que les corrections n'ont pas interagi.
2. **[Fragilise] L'hypothèse cachée : on saurait séparer un « défaut de logique » d'un « ajustement chiffré ».** Les 54 buts en sont l'exemple. Le chiffre est un signal, mais sa cause (personne entre le tireur et le but, sur aucun des 155 tirs) est un principe absent, donc de la logique. Sous A, quelqu'un devra décider à chaque anomalie si elle se traite maintenant ou en 2.6. Sans frontière écrite, ce sera au jugement du jour, et on retombera dans C sans le dire. Ce qui ferait tomber l'objection : une définition d'une ligne, validée par Raphaël, par exemple « un comportement qu'aucun vrai joueur n'aurait, constatable sur un seul match = logique ; un écart de fréquence sur un lot = chiffré ».
3. **[Fragilise] Les nouveaux principes seraient construits sur une défense qui ne défend pas.** Duels au sol, tacles et fautes se produisent surtout devant la surface. Si personne ne protège l'axe, ou si le marqueur part 0,6 s en retard, les premiers essais de 2.3 se feront dans des situations qui n'existent pas en vrai. On jugerait la tâche sur un terrain faussé. A met bien « protéger l'axe » en tête de liste, mais rien n'oblige à vérifier que ça marche avant d'enchaîner. C'est exactement ce que B ajoute. L'écart entre A et B se réduit donc à une seule question : y a-t-il un point d'arrêt après l'axe ? Ce qui ferait tomber l'objection : montrer que les duels et les tacles de 2.3 se vérifient en situation isolée (tests unitaires, scènes figées) sans dépendre du match complet.

RISQUE PRINCIPAL : arriver en 2.6 avec plusieurs causes mêlées. Les cycles n'y produisent plus de test vert, et la règle des 3 cycles déclenche le repli par zones à cause de l'ordre de travail, pas parce que le moteur à 22 agents serait irréalisable.

CONDITIONS (pour que A soit acceptable) :
- « Protéger l'axe » passe en premier, comme correction de logique avec sa source. Et on ne passe à 2.3 qu'après avoir vérifié sur le match 42 que des défenseurs se placent bien entre le tireur et le but. C'est un contrôle de comportement, sans seuil chiffré. En clair : A avec le point d'arrêt de B.
- La frontière logique / chiffré est écrite et validée par Raphaël avant de reprendre.
- Avant d'entrer en 2.6, le CTO précise comment la règle des 3 cycles compte quand plusieurs principes arrivent ensemble. On peut par exemple compter un cycle par principe touché. Je ne demande pas d'assouplir la règle, seulement qu'elle soit lisible.
- Chaque principe ajouté (2.3a, 2.3c, 2.4) est suivi d'un match témoin, qu'on observe sans corriger les chiffres. On sait ainsi quel ajout a produit quel effet.

CE QUI ME FERAIT CHANGER D'AVIS :
- Un décompte des tâches 2.2a à 2.2h qui montre qu'une bonne part des corrections réparait un défaut créé par une correction précédente (1:27 après 2.2e, 54 buts après 2.2h). Dans ce cas, C tourne en rond, A se justifie et je retire l'objection 3.
- Un avis du CTO qui confirme qu'on peut vérifier les duels, tacles et jeu de tête sur des scènes isolées. Le risque de construire sur une base faussée disparaît alors.

CONFIANCE : moyenne. A est probablement meilleure que C, mais sous sa forme actuelle elle reporte le risque sur 2.6 sans le traiter.

Objection de détail : la gêne de départ est que « 2.2 s'éternise ». Or la durée n'est pas un critère (règle du 2026-12-10), et huit sous-tâches en trois jours, ce n'est pas lent. Si la vraie gêne est la charge des fiches de test sur le Mac, ou la consommation de tokens, c'est elle qu'il faut traiter. Changer de méthode n'y répond pas. À noter aussi : ce board coûte à peu près 1 million de tokens, soit 3 à 7 tâches de code. Il faut qu'il tranche plus que l'ordre de travail.

PROPOSITIONS LIBRES :
1. **Option D : avancer une partie de 2.5 (les mesures) avant 2.3.** Il s'agit de produire sur un seul match quelques témoins de comportement : part des tirs avec un défenseur entre le tireur et le but, distance médiane des tirs, défenseurs placés côté but au moment de la passe, délai de réaction du marqueur. Ce sont des signaux, jamais des cibles. Intérêt réel : chaque nouveau principe est observé tout de suite, l'effet de chaque ajout se lit séparément, et on entre en 2.6 avec une base mesurée. Cela neutralise mon objection 1. Coût : une tâche de code (environ 130 000 à 200 000 tokens), puis une lecture quasi gratuite à chaque tâche, sans lot de 1 h 45.
2. **Écrire avant 2.6 comment se compte la règle des 3 cycles quand plusieurs principes arrivent ensemble.** Intérêt réel : éviter que le repli se déclenche pour un problème de méthode. Coût : une note du CTO validée par Raphaël, quelques milliers de tokens. Ce n'est pas une décision de board.
3. **Regrouper les fiches de test Mac par principe plutôt que par sous-tâche,** comme cela se fait déjà pour 2.2g et 2.2h. Intérêt réel : si la lenteur ressentie vient de là, c'est la seule mesure qui la réduit vraiment. Coût : nul en tokens. Limite : quand un test échoue, il est un peu moins facile de savoir quelle sous-tâche en est la cause.

## Tour 2 : débat et étude des propositions

AVOCAT DU DIABLE, tour 2 (je ne vote pas)

Le consensus qui se dessine est le suivant : A, l'axe en premier, « A et B c'est pareil », un relevé après chaque principe, une frontière écrite, des fiches groupées et de la non-régression. C'est lui que j'attaque.

DÉSACCORDS :

1. **Production, Bon Sens, Direction artistique, Supporter et Vision long terme : « A et B donnent le même ordre, l'axe est la cause des 54 buts ».** Cette équivalence repose sur une hypothèse que le CTO lui-même présente comme une opinion (« je pense »). Il est le seul à demander un diagnostic sans code avant de coder l'axe. Les autres l'ont absorbé sans le reprendre. Un détail chiffré en plus : 54 buts sur 155 tirs, c'est environ 35 % de conversion. L'absence de défenseur dans le cône explique peut-être qu'il y ait beaucoup de tirs. Elle n'explique pas forcément qu'ils rentrent aussi souvent : le gardien, la précision du tir ou la physique du ballon peuvent jouer aussi. Je n'ai pas de taux réel sourcé pour un tir non contré à 14 m, c'est donc une hypothèse. Mais tant qu'elle n'est pas écartée, « l'axe règle la cause » reste un pari. Seule la Recherche (« ce qui me ferait changer d'avis ») l'a vu.

2. **CTO, Opérations, Moneymaker et Supporter classent le retard de 0,6 s comme un défaut de logique. Recherche dit « réel, n'y touchez pas ».** Les deux camps ont tort sur le même point. Ce n'est pas le délai du marqueur qui pose question, c'est l'asymétrie. Depuis 2.2h, le receveur visé « n'attend pas ». S'il démarre sans délai alors que le marqueur subit 0,7 s, le moteur donne à l'attaquant une anticipation qu'il refuse au défenseur. Or un vrai défenseur lit lui aussi le corps du passeur. Corriger le délai sans source contredit le principe de Raphaël, et c'est ce que proposent CTO, Opérations et Moneymaker. Le déclarer réel sans regarder le receveur ne tient pas non plus, et c'est la position de Recherche. Le test : vérifier dans le code quel délai s'applique au receveur et quel délai au marqueur, sur la même passe.

3. **Bon Sens : « la décision est réversible, on revient à C sans rien perdre ».** C'est faux. Après deux ou trois principes empilés sans mesure, revenir à C ne rend pas l'attribution perdue. La réversibilité n'existe que si P12 et P7 sont en place.

4. **Bon Sens, Recherche, Moneymaker et Opérations chiffrent leurs relevés à partir de « 1 300 matchs en 1 h 45 ».** Le CTO a corrigé ce chiffre : c'est 100 matchs en 1 h 45. Le relevé à 100 matchs que Bon Sens estime à « environ 8 minutes » prend donc 1 h 45 par principe. P12, tel qu'il est proposé, est sous-estimé d'un facteur 13.

5. **Game Director, CTO, Production et Recherche : enchaîner 2.3 sans point d'arrêt après l'axe.** Le CTO fournit lui-même l'argument contraire dans son point 3 : un tacle ou un duel ne se vérifie que si un défenseur se trouve entre le porteur et le but. On ne peut pas dire à la fois « 2.3 dépend techniquement de l'axe » et « pas besoin de vérifier l'axe avant 2.3 ».

6. **Moneymaker : « la frontière est tranchée par le CTO ».** Le CTO jugerait alors ses propres livraisons. **Opérations : « si le CTO ne sait pas trancher, ça va en 2.6 ».** Ce défaut range précisément les cas ambigus, ceux du type des 54 buts, dans la seule fenêtre où le compteur des 3 cycles tourne. Il aggrave mon objection 1.

7. **Bon Sens, sur la frontière.** Sa règle dit qu'un défaut de logique « se décrit sans chiffre de match ». Son propre exemple, « le marqueur part 0,6 s après », est un chiffre. Le Game Director définit le défaut comme « vu à l'œil, sans compteur », alors que les 0,6 s ne se voient pas sans le calque P11. Le CTO ajoute « principe ajouté qui ne se voit pas à l'écran », une clause qui peut tout absorber. Cela fait quatre définitions incompatibles. Le « tout le monde la veut » masque l'absence d'accord.

8. **Vision long terme : l'exception « plus de 80 buts ».** C'est un seuil chiffré qui sert de condition d'action, donc exactement ce que le principe de Raphaël interdit. Et son autre déclencheur, « des tirs sans aucune opposition », est déjà rempli aujourd'hui.

CE QUE JE CONCÈDE :

- Mon objection de détail tombe à moitié. CTO, Production et Game Director montrent que C produit ses propres sous-tâches : 2.2e a amené la passe de 1:27, 2.2h les 54 buts, et la série 23, 15, 40, 29, 54 buts. C est écarté pour de bonnes raisons, je ne le défends plus.
- Je retire l'objection 1 du tour 1 dans sa forme « A sans mesure ». P12 et P15 sont repris par une large majorité. Elle reste en partie debout (voir plus bas).
- B, comme option distincte, a reçu une vraie réponse : « régler la cause des 54 buts » revient à viser un chiffre (Recherche, Bon Sens, CTO). Ce qui restait de B, c'est le point d'arrêt, et il n'a pas besoin de l'étiquette B.

OBJECTIONS ENCORE DEBOUT :

1. **[Peut tuer la décision] La concentration des causes en 2.6.** Elle n'est réduite que si P12 et P15 sont réellement faits avant 2.3, pas promis.
   - Ce qui la ferait tomber : la règle de comptage des 3 cycles écrite et validée par Raphaël, et un premier relevé de référence enregistré dans le suivi avant 2.3a.

2. **[Peut tuer la décision] « L'axe est la cause des 54 buts » n'est pas démontré.**
   - Ce qui la ferait tomber : le diagnostic sans code du CTO sur le match 42, qui sépare trois choses. D'abord, les tirs sans défenseur dans le cône. Ensuite, le retard du marqueur par rapport au receveur. Enfin, le taux de conversion des tirs, comparé au repère de recherche/statistiques/01 s'il existe.

3. **[Fragilise] La frontière logique / chiffré n'a pas de définition commune.**
   - Ce qui la ferait tomber : une phrase unique, validée par Raphaël, appliquée aux trois cas connus (1:27, 155 tirs sans défenseur, 0,6 s) avec un résultat sans ambiguïté pour chacun. Le cas douteux doit avoir un arbitre nommé, Raphaël, et non un défaut qui l'envoie en 2.6.

4. **[Fragilise] Pas de point d'arrêt après l'axe.**
   - Ce qui la ferait tomber : le CTO confirme que les tests de 2.3 se font sur des scènes isolées (P7) et non sur le match complet. Sinon, un contrôle de comportement sur le match 42 avant 2.3a : des défenseurs sont-ils dans le cône, oui ou non, sans seuil.

5. **[Fragilise] L'asymétrie de délai entre receveur et marqueur (voir désaccord 2).**
   - Ce qui la ferait tomber : la lecture du code montre que receveur et marqueur subissent le même délai de réaction après la passe.

6. **[Détail, mais coûteux] Le temps machine de P12 est faux d'un facteur 13.**
   - Ce qui la ferait tomber : soit P14 est fait d'abord et le lot revient à environ 10 minutes, soit le relevé se limite au match 42 et à quelques graines.

PROPOSITIONS :

- **P1 :** fait doublon avec P2, P7 et P9, qui sont aussi des listes de choses à revoir. Chaque item ajoute des minutes à chaque fiche de Raphaël, et c'est sa charge qui est le goulot. Elle résiste seulement si elle fusionne avec P7, comme liste des scènes rejouées, et non comme case à cocher à la main.
- **P2 :** l'extraction automatique (Game Director) suppose que la visionneuse sait aller à un instant donné, ce qui n'est pas vérifié. Un match témoin à graine fixe, c'est n = 1. Elle résiste dans la version du Supporter (graine fixe, quelques séquences), au coût presque nul.
- **P3 :** elle résiste. Coût quasi nul, et ce qui n'est pas gardé maintenant est perdu. Seule réserve : ne pas montrer en public le match à 54 buts avant que le moteur sache défendre.
- **P4 :** elle résiste.
- **P5 :** c'est la plus dangereuse de la liste. Elle fait entrer un critère de vitrine dans un verdict technique, sur une visionneuse HTML non polie. Un moteur à 22 agents sain mais encore laid pourrait perdre face au repli pour une raison d'image. Elle n'est acceptable qu'en question notée, explicitement exclue du choix « 22 agents ou zones ».
- **P6 :** j'en suis coauteur et je l'attaque quand même. Grouper les fiches retarde la détection des régressions de type 2.2e, au moment même où A empile des principes. Elle n'est recevable qu'avec P7 en place avant elle.
- **P7 :** elle résiste. C'est la mesure qui répond le mieux à 2.2e, et elle sert aussi à faire tomber mon objection 4. Hypothèse non vérifiée : la graine fixe et un rejeu déterministe existent. Le CTO doit le confirmer avant de la chiffrer.
- **P8 :** elle résiste, à une condition. Qui décide qu'une question est « interne à une étape » ? Ce board a été demandé par Raphaël, et c'est la partie « propositions libres » qui le justifiait. Il faut une règle écrite, et le dernier mot reste à Raphaël.
- **P9 :** doublon de P16 et du suivi des étapes, avec un fichier de plus à tenir à chaque tâche. Elle n'est utile que fusionnée dans P16 : une seule table, pas deux.
- **P10 :** n = 1 paire et une chance sur deux de deviner juste. Le test ne prouve rien sous trois ou quatre paires mélangées par quelqu'un d'autre que Raphaël (le CEO). Et le Game Director admet ne pas savoir si le moteur lit déjà des consignes à l'étape 2. Elle résiste si elle est reportée là où ces consignes existent, avec plusieurs paires.
- **P11 :** elle résiste, et c'est la seule qui permet à Raphaël de voir lui-même le retard de 0,6 s et l'asymétrie du désaccord 2. Elle a sa place avant ou avec le diagnostic du CTO, pas après.
- **P12 :** son principe résiste, son coût est faux (voir objection 6). Elle dépend de P14, ou doit se réduire au match 42 et à quelques graines.
- **P13 :** l'effet « avec ou sans » une règle, mesuré en présence de toutes les autres, ne dit rien de leurs interactions. Et un interrupteur par règle, c'est une case de configuration de plus dans chaque tâche future, ainsi qu'une tentation de régler par essais. P7 et P12 couvrent l'essentiel. Elle ne vaut que pour l'axe, une fois, pour trancher le diagnostic.
- **P14 :** elle résiste, et elle passe avant P12. Un ralentissement d'un facteur 10 peut aussi être le signal d'un défaut de logique (boucle, recalculs), pas seulement une gêne. À traiter comme un diagnostic.
- **P15 :** elle résiste. Elle répond directement à l'objection qui peut tuer la décision. Une note du CTO validée par Raphaël suffit, pas un comité.
- **P16 :** contradiction interne. Production veut figer la liste, la Recherche y ajoute quatre principes de placement (couverture, cadrage, ligne, compenser l'absent). Chaque principe ajouté avant 2.6, c'est une cause de plus mêlée aux autres, ce qui aggrave l'objection 1. Elle n'est acceptable qu'avec, pour chaque ajout, sa source et un relevé P12 avant le suivant.
- **P17 :** elle résiste. Sans repère réel, « 0 sur 155 » n'a pas de point de comparaison. Il faut d'abord consulter recherche/index-recherches-web.md. Les données publiques avec la position des joueurs au tir existent probablement, mais leur licence est à vérifier. Le repère sert de comparaison, jamais de cible.
- **P18 :** hypothèse non vérifiée : le CEO dispose-t-il vraiment des tokens par tâche, ou seulement de fourchettes ? Si c'est une estimation, la colonne donne une fausse précision. Elle résiste si le chiffre est mesuré.
- **P19 :** les chiffres « 200 à 500 listes de souhaits par mois » et « 0,1 à 0,2 vente par liste » ne sont pas sourcés. Comme rien n'est engagé avant le verdict, elle résiste à condition de ne pas citer ces chiffres comme base de décision.

Celles qui résistent le mieux : P15, P14, P7, P11, P4, P3.
Les plus fragiles ou les plus coûteuses : P5, P13, P16 (liste ouverte), P12 (coût faux), P10 (dans sa forme actuelle).
