# Membres du board sans équipe

`chef-vision-long-terme` et `chef-avocat-du-diable`. Tout ce que ses agents ont dit, mot pour mot, séance après séance. Ce fichier est fabriqué à partir de `memoire/seances/` : on ne le modifie pas à la main.

## 2026-12-10 : que construire en premier

### L'Avocat du diable (`chef-avocat-du-diable`)

### Tour 1 : position, sans voir les autres

ATTAQUE : l'option B. La fiche la favorise : ses faits fragilisent A (calcul rapide calibré sur le moteur complet) et promettent de « savoir tout de suite si le pilier tient ». B ne peut pas tenir cette promesse.

POURQUOI :
1. Les étapes 1 et 2 ne mesurent presque rien : appels à l'étape 3, pressing à la 4, gardien à la 7 (chapitre 7). Des trois vérités tactiques citées par le doc, une seule au plus y est testable. « Crédible » n'est défini nulle part.
2. Le risque d'équilibrage loge aux étapes 4 et 5 (pressing, circuits). Réussir B donne une fausse assurance.
3. B teste deux hypothèses non vérifiées à la fois : en cas d'échec, impossible de distinguer le moteur de la méthode « Claude code, Raphaël teste ». A isole la seconde.

RISQUE PRINCIPAL : dans un an, les pastilles passent et tirent, le pressing casse tout, rien n'est jouable, et rien ne déclenche le repli : sans durée, le « moteur sans fin » n'a plus de garde-fou.

CONDITIONS : écrire avant tout code les tests chiffrés décidables aux étapes 1 et 2, lançables par Raphaël en une commande ; un gardien provisoire ; critère d'arrêt par stagnation : N cycles de correction consécutifs sans test supplémentaire réussi (N fixé par le board) déclenchent le repli.

CE QUI ME FERAIT LÂCHER L'OBJECTION : une liste d'au moins huit des trente vérités tactiques vérifiables dès l'étape 2, avec seuils sourcés par la Recherche.

CONFIANCE : moyenne. Hypothèse prise : la fiche favorise B.

Hors format : « une seule au plus » (argument 1) est ma lecture, pas un fait du doc. Je rattache la ligne haute à l'étape 3 (appels en profondeur), le pressing à l'étape 4, et seul le bloc bas aux étapes 1 et 2. Le doc ne dit pas quelles vérités tactiques sont testables à quelle étape.

### Tour 2 : le débat, après lecture des autres

DÉSACCORDS :
- CTO, Bon Sens, Production, Recherche, Moneymaker, Supporter, Opérations, Vision : « A repose sur une table provisoire ». B aussi : la table se calibre sur le moteur complet (étape 7), pas sur deux étapes. L'argument ne départage rien.
- Game Director, CMO, Supporter : reconnaître un bloc haut ou bas huit fois sur dix. Les photos de l'étape 1 y suffisent, même avec un football faux. Le test du moteur déréglé (Directeur artistique) doit passer avant.
- Production, CMO : trois tours au total, plafond arbitraire qui condamne les agents par défaut.

CE QUE JE CONCÈDE :
- Bon Sens, Recherche : pas de buts mesurables sans gardien.
- CTO : le socle éprouve la chaîne avant le moteur.

OBJECTIONS ENCORE DEBOUT :
1. Peut tuer. Fausse assurance : le risque loge aux étapes 4 et 5. Test : critère de stagnation réappliqué à chaque étape, repli ouvert jusqu'à la 7.
2. Peut tuer. Les étapes 1 et 2 mesurent trop peu : liste promise, pas écrite. Test : huit vérités tactiques décidables à l'étape 2, seuils sourcés.
3. Fragilise. Deux hypothèses confondues. Test : la séance de dix matchs du Bon Sens, passée avant le premier cycle.
4. Fragilise. Six membres gardent les buts comme cible. Test : gardien provisoire, ou buts retirés.

OBJECTIONS QUE JE RETIRE :
- « Rien ne déclenche le repli » : la stagnation consécutive y répond (CTO, Bon Sens, Opérations, Vision).

Hors format : « moteur complet = étape 7 » est ma lecture du chapitre 7, pas un fait du doc.

### Le Strategic Foresight (`chef-vision-long-terme`)

### Tour 1 : position, sans voir les autres

POSITION : B, sur un socle minimal (simulation en ligne de commande, graine, rejeu identique, simulation en lot), avec deux effectifs écrits à la main.

POURQUOI :
1. À 3 ans, ce qui rend le jeu difficile à copier, c'est une tactique que le moteur exécute réellement. Agents ou repli par zones : deux jeux différents, et tout l'aval en dépend (éditeur tactique, vérités tactiques, analyse). C'est la porte à trancher d'abord.
2. Le calcul rapide est une table calibrée sur le moteur complet (chapitre 7). Avec A, la boucle de saison repose sur une table provisoire, à refaire : rien ne se cumule.
3. Le banc de simulation en lot prend de la valeur chaque année : il sert tous les systèmes suivants et les résultats publiés.

RISQUE PRINCIPAL : mon angle mort. Rien de jouable longtemps, et l'hypothèse « Claude code, Raphaël teste » est éprouvée sur la pièce la plus dure.

CONDITIONS : Raphaël lance une commande qui joue 1 000 matchs et rend un rapport face aux cibles (buts, tirs, passes réussies), puis regarde un match en pastilles avec une fiche de test. Critère remplaçant la date (seuils proposés) : cibles et vérités tactiques testables aux étapes 1-2 (liste fixée avant le premier code) atteintes ; trois cycles de réglage consécutifs sans test gagné : repli. Moins de 300 € par mois.

CE QUI ME FERAIT CHANGER D'AVIS : le plan technique prouve qu'agents et repli exposent la même interface (réglages en entrée, événements en sortie), donc que la boucle de saison ne serait jamais réécrite : alors C.

CONFIANCE : moyenne

### Tour 2 : le débat, après lecture des autres

DÉSACCORDS :
- `chef-production` : un budget fixe de trois tours déclenche le repli même si le moteur progresse encore. Les agents sont l'actif difficile à copier à 3 ans : on n'y renonce que sur stagnation.
- `chef-moneymaker`, `chef-cmo` : montrer le prototype tôt fixe la promesse publique avant de savoir quel moteur on vend. Rien de public avant le verdict.
- `chef-avocat-du-diable` (point 3) : A isole la méthode, mais sur une table provisoire à refaire ; rien ne s'y cumule.

CE QUE JE CONCÈDE :
- Avocat du diable (points 1-2) : réussir les étapes 1-2 ne prouve pas le pilier ; le risque loge aux étapes 4-5.
- Bon Sens, Recherche : sans gardien, les buts ne sont pas une cible. Mon tour 1 avait tort.

POSITION FINALE : B maintenue ; critère modifié par ces deux concessions. Interface commune non prouvée : pas de C.

VOTE : B.
- Avant le code : plan technique imposant la même interface aux agents et au repli (réglages en entrée, événements en sortie) ; fourchettes sourcées ; liste des tests décidables aux étapes 1-2.
- Raphaël lance deux commandes : 1 000 matchs, tableau vert ou rouge (passes, tirs, possession, duels) ; un match rejoué par graine en pastilles. À l'aveugle, il reconnaît bloc haut ou bas 8 fois sur 10.
- Arrêt : trois cycles consécutifs sans test vert supplémentaire, repli. Règle reconduite à chaque étape, de 3 à 7.

Hors format : les seuils « 8 sur 10 » et « trois cycles » sont des propositions du board, pas des faits du doc. Le doc dit que le repli « lit les mêmes réglages tactiques » (entrée) ; il ne dit rien sur la sortie en événements, d'où ma condition sur le plan technique.

## 2026-12-13 : board controles sans source

### chef-avocat-du-diable

ATTAQUE : A ne sort pas de l'absence de source, il la cache. Une source qualitative donne le sens d'un effet (« un ballon rapide se contrôle moins bien »), jamais sa taille. Pour coder A, il faut fixer combien la vitesse, la hauteur, l'orientation et la pression pèsent. Ce sont des coefficients sans source, et plus nombreux que les cinq de R59. A, c'est C avec davantage de chiffres inventés, présentés comme sourcés. Et A corrige probablement la mauvaise pièce.

POURQUOI :
1. **Le contrôle n'est pas la cause principale.** Sur la graine 42, 470 passes n'arrivent pas (1 307 − 837), mais seulement 73 réceptions sont ratées. Même avec 0 % de contrôle raté, on passerait d'environ 64 % de passes reçues à environ 70 %, encore loin de 77 à 86 %. Le vrai signal est ailleurs : 530 contrôles après interception en un match, ce qui veut dire des centaines de pertes du ballon. C'est un défaut de passe ou de défense, pas de contrôle. Ce qui ferait tomber l'objection : une ventilation des 470 passes non reçues (ballon intercepté, sorti, mal dosé, receveur ratant le contrôle) montrant que le contrôle en explique plus de 30 %. Je relève aussi que la fiche donne 848 réceptions mais 837 passes reçues. L'écart n'est pas expliqué.
2. **La vérification de A est circulaire.** « On vérifie que le taux reste plausible face au taux de passes réussies », cela revient à régler les coefficients jusqu'à ce que les passes aient l'air justes. C'est viser un chiffre, ce que le principe du 2026-12-12 interdit. Ce qui ferait tomber l'objection : un critère d'acceptation qui ne dépend d'aucun total.
3. **B est mal posé, C ne règle rien.** B oppose « payant » à « rien ». Or des données d'événements gratuites existent probablement : le jeu de données ouvert de StatsBomb (type d'événement « Miscontrol », réception « Incomplete ») et le jeu Wyscout publié en 2019 dans Scientific Data. **Je n'ai pas vérifié cette disponibilité. Ce sont des souvenirs, pas des lectures du dépôt.** Les abonnements des fournisseurs coûtent très probablement bien plus que 300 € par mois. Cela reste à chiffrer, mais je doute que B payant survive. C garde la pénalité de −0,25 sur un ballon venant d'un adversaire, qui produit les 43 % de contrôles ratés. Avec C, « provisoire » devient permanent : il n'y a ni date ni déclencheur de révision.

RISQUE PRINCIPAL : dans un an, le contrôle repose sur six causes modélisées, « sourcées » par des guides de coaching, avec une douzaine de coefficients que personne ne peut défendre. Les passes ratées restent trop nombreuses parce que la cause était dans la passe et l'interception. Raphaël ne peut rien vérifier : une fiche de test ne montre pas qu'un coefficient de hauteur est juste.

CONDITIONS :
- Diagnostic d'abord : ventiler les passes perdues par cause sur 3 graines, avant de toucher au contrôle.
- Chaque coefficient de A est marqué « sans source » dans les specs, comme en C. Pas de blanchiment.
- La Recherche (ou un agent qui peut télécharger) compte dans les données ouvertes les « Miscontrol » et les réceptions « Incomplete » par match et par équipe. Cela donne un repère d'ordre de grandeur, pas une cible.
- Pour Raphaël, un test lisible : un ballon lent au sol sans pression se contrôle presque toujours, et un ballon aérien rapide sous pression rate visiblement plus souvent. Il vérifie le sens des effets, pas un taux.
- Le contrôle raté doit déclencher le pressing (comportement sourcé D3 et D10), au lieu de faire partir le ballon à 2 m au hasard. La conséquence compte plus que le taux.

CE QUI ME FERAIT CHANGER D'AVIS : deux résultats.
- Si la ventilation montre que les contrôles ratés font plus de 30 % des passes perdues, A redevient prioritaire.
- Si les données ouvertes donnent un nombre de pertes au contrôle par équipe et par match, A peut être réglé sur un ordre de grandeur réel, et B payant devient inutile.

CONFIANCE : moyenne. Les calculs sur la graine 42 sont solides. L'existence des données gratuites est à vérifier.

Fichiers lus : /home/user/jeu-gestion-foot/memoire/seances/2026-12-13-board-controles-sans-source/fiche.md et /home/user/jeu-gestion-foot/recherche/statistiques/04-passes-controles-choix.md. Je n'ai pas lu le texte de R59 lui-même (une recherche dans /home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md a seulement retourné sa mention dans une ligne de relecture). Je m'appuie sur la formule recopiée dans la fiche. Rien ne vient de la mémoire.

### chef-avocat-du-diable (Tour 2)

DÉSACCORDS

- **Consensus (chef-recherche, chef-cto, chef-moneymaker, chef-bon-sens, et moi au tour 1)** : tout le monde s'appuie sur les données ouvertes de StatsBomb et de Wyscout, et personne ne les a lues. L'unanimité repose sur un souvenir partagé, pas sur une source.
- **chef-bon-sens** : sa condition préalable est déjà remplie, puisque R58 et 2.2d sont fusionnés. Son propre critère de changement d'avis est atteint : les contrôles ratés après interception restent à 43 %, au-dessus de son seuil de 30 %. Son calcul du cas typique (p = 0,562) décrivait le défaut R58, qui est corrigé, et le taux n'a pas bougé. Le diagnostic « mauvais étage » ne tient plus pour ce taux. C'est le malus de −0,25 qui est en cause.
- **chef-moneymaker** : « A corrige les ballons perdus à la chaîne que voit l'acheteur » est faux. Le contrôle raté du receveur ne pèse que 13 % des pertes liées aux passes. A ne touche pas les 87 % restants.
- **chef-game-director** : « le hasard dans l'écart du geste », c'est le dé déplacé ailleurs. L'ampleur de cet écart est un coefficient sans source. Son critère « 30 % de ratés attribuables en revoyant l'action » dépend de l'œil de celui qui revoit.
- **chef-cto** : son étape 5 compare nos taux aux données ouvertes. Or, comme le dit chef-recherche, notre « raté » (ballon parti à 2 m) n'est pas une perte de balle. La comparaison serait fausse dès le départ.

CE QUE JE CONCÈDE

- Le CEO a fait la ventilation demandée. Pour le receveur, elle me donne raison (13 %, sous mon seuil de 30 %). Mais les 227 reprises ratées après un contre ou une interception sont bien des contrôles. Le contrôle compte donc plus que je ne le disais.
- L'écart entre 848 et 837 est expliqué.
- chef-cto : remplacer le raté au hasard par une touche qui garde la vitesse du ballon ne dépend d'aucune source chiffrée. C'est à faire d'abord.
- chef-moneymaker : rejeter B payant tient, faute de budget.
- chef-recherche : il faut aligner les définitions avant tout chiffre.

OBJECTIONS ENCORE DEBOUT

1. **(Peut tuer)** Les données ouvertes n'ont été lues par personne. *Test :* la Recherche ouvre le dépôt, confirme les événements « Miscontrol » et « Ball Receipt », la licence commerciale, et le nombre d'événements par condition.
2. **(Peut tuer)** Comparer des taux par condition (pression, hauteur), c'est viser un chiffre à une maille plus fine. *Test :* Raphaël tranche par écrit si un taux réel conditionnel compte comme un « comportement sourcé ». Sinon, on ne vérifie que le sens des effets.
3. **(Fragilise)** La pression de StatsBomb est un oui ou non noté par un analyste. Notre pression R35 est continue. Le seuil qui les relie sera un coefficient sans source. *Test :* une définition de ce seuil écrite et marquée « sans source ».
4. **(Fragilise)** Les 321 passes coupées en route ne relèvent pas du contrôle, et le comité ne les traite pas. *Test :* une tâche parallèle sur le choix et la trajectoire des passes, avec sa propre source.
5. **(Fragilise)** 27,5 % des passes lobées sont encore touchées dans les 0,4 s. Le défaut R58 n'est pas fini pour les ballons aériens. *Test :* comparer ce taux à un repère réel pour les passes hautes.
6. **(Détail)** chef-game-director veut quatre causes visibles en 2D. L'orientation du corps n'est pas visible si la vue n'affiche que des points. *Test :* vérifier que la vue 2D affiche l'orientation.

Fichiers lus : /home/user/jeu-gestion-foot/memoire/seances/2026-12-13-board-controles-sans-source/fiche.md, /home/user/jeu-gestion-foot/memoire/seances/2026-12-13-board-controles-sans-source/tour-1-assemble.md. Rien ne vient de la mémoire.

## 2026-12-13 : board methode etape 2

### chef-avocat-du-diable

### Tour 1 : position, sans voir les autres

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

### Tour 2 : débat et étude des propositions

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

### chef-vision-long-terme

### Tour 1 : position, sans voir les autres

POSITION : A, en traitant « protéger l'axe et le but » en tout premier. Ce principe est déjà en tête de la liste A, et il règle probablement la cause des 54 buts sans passer par B.

POURQUOI :
1. **La destination, c'est un moteur qui se cumule.** Dans trois à dix ans, ce qui rendra le jeu difficile à copier, ce n'est pas un chiffre de buts juste en décembre 2026. C'est un moteur à 22 agents dont chaque comportement correspond à un vrai principe de football, avec sa source. La méthode C empile des corrections locales. Chacune peut en défaire une autre : la passe de 1:27 vient de 2.2e, et le saut à 54 buts semble venir de 2.2h. À un an, ces rustines deviennent une dette que plus personne ne sait démêler. A construit une architecture complète avant de la régler, et c'est l'ordre normal pour un système qui fera la moitié du développement.
2. **Le verdict 22 agents ou repli par zones est la porte la plus lourde du projet. Il doit être jugé sur un moteur complet.** Si on règle les chiffres avant d'avoir le duel, la faute, le tacle et le jeu de tête, on calibre un moteur qui va changer de nature, et les cycles de 2.6 compteraient sur une base instable. Avec A, la règle des 3 cycles mesure le vrai potentiel des 22 agents. Sans ça, on risque de fermer à tort la voie la plus ambitieuse, ou de la garder à tort.
3. **A est la traduction directe du principe de Raphaël** : reproduire le vrai football avec une source, jamais viser un chiffre. « 0 tir sur 155 avec un défenseur entre le tireur et le but » n'appelle pas un réglage. C'est le signal qu'un principe manque. B dit vrai sur l'urgence, mais la réponse de A est la bonne : ajouter le principe manquant, pas toucher aux chiffres.

RISQUE PRINCIPAL : un moteur où tout s'ajoute sans contrôle intermédiaire. À la fin de 2.4, quatre principes nouveaux interagiraient, et on ne saurait plus lequel casse quoi. Les cycles de 2.6 deviendraient alors une enquête, pas un réglage, et la règle des 3 cycles pourrait déclencher le repli pour une mauvaise raison.

CONDITIONS :
- À chaque principe ajouté, un contrôle de logique sur un match vu par Raphaël, comme il le fait déjà : comportements absurdes, bugs. Aucun chiffre ne sert de cible.
- Les chiffres de chaque lot sont notés (buts, tirs, distance de tir, défenseur dans l'axe). Ils servent seulement de trace, pour savoir quel principe a fait bouger quoi quand on arrivera à 2.6.
- Une exception écrite : si un principe ajouté rend le match illisible pour juger les suivants (par exemple plus de 80 buts, ou des tirs sans aucune opposition), on règle la logique tout de suite. On corrige sa cause, jamais le chiffre.

CE QUI ME FERAIT CHANGER D'AVIS : si le CTO montre que le saut à 54 buts vient surtout du marqueur qui part 0,6 s trop tard (un défaut de logique de 2.2h) et pas du principe d'axe absent. Dans ce cas, c'est un bug, qu'on corrige tout de suite dans le cadre de A, ce qui revient à B. Autre cas : si on montre que les principes restants (tacle, jeu de tête) dépendent d'un calibrage préalable de la défense de placement. Je n'en vois pas d'indice.

CONFIANCE : forte

PROPOSITIONS LIBRES :

1. **Créer une banque de scènes de référence**, des situations de football scriptées et rejouables avec une graine fixe. Exemples : centre au second poteau, attaquant seul face à deux défenseurs dans l'axe, contre-attaque à 3 contre 2. Chaque scène porte le comportement attendu et sa source.
   - Intérêt réel : c'est l'actif qui prend de la valeur chaque année. Il protège contre les régressions du type 1:27 à chaque futur principe, à chaque patch après la sortie et au passage éventuel à Godot. Raphaël peut le vérifier à l'œil, scène par scène, sans coder. Et il garde son intérêt même en cas de repli par zones, puisque les scènes décrivent du football, pas du code.
   - Coût : une tâche de code pour l'outil de scène, environ 200 000 à 300 000 tokens. Ensuite une scène par principe ajouté, à peu de frais. Hypothèse : je ne sais pas si un mécanisme de graine fixe existe déjà, à vérifier par le CTO.

2. **Tenir un « registre des principes de jeu »**, un fichier unique : principe de football, source, règle du moteur qui le traduit, tâche qui l'a introduit, scène qui le vérifie.
   - Intérêt réel : à trois ans, c'est la colonne vertébrale du moteur et de ses suites (nouvelles versions, nouvelles tactiques). Il dit tout de suite ce qui manque, comme aujourd'hui l'absence de « protéger l'axe ». C'est aussi la matière d'une future documentation, voire d'un outil de modding de comportements si la communauté devient un levier.
   - Coût : faible. Le CEO ou la Recherche le tient à jour à chaque tâche, quelques milliers de tokens par tâche. Le reconstituer pour 2.0 à 2.2 coûte une mission légère.

3. **Inscrire dans le plan d'après le verdict une mesure de « respect de la tactique »** : un même effectif avec deux consignes opposées (bloc bas contre pressing haut) doit produire des matchs mesurablement différents.
   - Intérêt réel : c'est le deuxième pilier du jeu, et c'est ce qui le distinguera dans sa niche. Le prévoir maintenant évite de construire un moteur juste en moyenne mais sourd aux consignes, défaut fréquent chez les concurrents.
   - Coût : aucun aujourd'hui. Une ligne dans la section 5 du suivi des étapes, puis une tâche de mesure plus tard.

### Tour 2 : débat et étude des propositions

VISION LONG TERME, tour 2

DÉSACCORDS

1. Le retard de 0,6 s du marqueur. Je suis en désaccord avec le CTO, les Opérations et le Moneymaker, qui le classent d'avance comme défaut de logique. Je suis aussi en désaccord avec la Recherche quand elle dit qu'il ne faut pas y toucher, sans nuance.
- Le Moneymaker et les Opérations ont tort de le corriger d'office. Si on raccourcit ce retard sans source alors que la réaction retenue est de 0,7 s, on crée un défenseur surhumain. Ce serait une rustine de plus, de la même famille que celle de 2.2e. À 3 ans, un moteur fait de compensations cachées ne se règle plus et ne passe plus d'une version à l'autre.
- Le bon critère est celui du Game Director. Si le marqueur ne réagit pas à un signal visible (la passe part, le corps du passeur l'annonce), c'est un défaut de logique, et il se corrige en route. Si le marqueur réagit normalement, ce n'est pas un défaut.
- Dans le second cas, il ne faut pas toucher au délai. Le vrai remède est un principe sourcé : le placement préalable côté but, plus la lecture du passeur. C'est ce que dit la Recherche.
- Il faut donc d'abord le diagnostic sans code sur le match 42, que demande le CTO, avant de classer quoi que ce soit.

2. Le point d'arrêt après l'axe. Je change de camp et rejoins l'Avocat du diable, le CMO et les Opérations. Au tour 1, je voulais enchaîner. Le Game Director, la Production et les autres qui veulent enchaîner sans arrêt ont tort, pour deux raisons :
- Le CTO l'écrit lui-même (son point 3) : un tacle, une faute ou un duel ne se vérifient que si un défenseur se tient entre le porteur et le but.
- Ce point d'arrêt coûte un seul match regardé. Il ne pose aucun seuil chiffré : on vérifie seulement que des défenseurs entrent dans le cône. C'est aussi la première scène de la banque de scènes (P7).

3. La fiche commune 2.2g + 2.2h avant tout nouveau code. La Production a raison. Bâtir l'axe sur deux tâches fusionnées mais non validées, c'est poser une fondation sur une dalle pas réceptionnée. Deux choses peuvent toutefois partir en parallèle, puisqu'elles ne touchent pas au code : la recherche sur l'axe et le diagnostic du match 42.

4. Qui tranche la frontière entre défaut de logique et ajustement chiffré. Je suis en désaccord avec le Moneymaker, qui la confie au CTO seul.
- Cette frontière est l'application concrète du principe de Raphaël du 12 décembre. Elle servira pendant des années : dans chaque étape du moteur, dans les correctifs après la sortie, au passage éventuel à Godot. C'est donc une règle de fond, et c'est à Raphaël de la valider.
- Ensuite, le CTO l'applique au cas par cas, et tout cas douteux part en 2.6 (condition des Opérations).
- La formulation à retenir est celle de l'Avocat, complétée par celle de Bon Sens : un comportement qu'aucun vrai joueur n'aurait, visible sur un seul match, relève de la logique. Un écart de fréquence sur un lot relève du chiffré. Si on a besoin d'un chiffre de match pour décrire le défaut, il attend 2.6.

CE QUE JE CONCÈDE

- À Bon Sens : ma propre exception du tour 1 (« plus de 80 buts ») était un seuil chiffré. Elle contredit le principe de Raphaël. Je la retire et la remplace par sa phrase : un défaut de logique se décrit sans chiffre de match.
- À l'Avocat du diable : son objection 1 est la plus importante du board vue à long terme. La règle des 3 cycles peut fermer la voie des 22 agents pour une raison de méthode. C'est la porte la plus lourde du projet, et A ne la protège que si P12, P7 et P15 sont adoptées. A sans ces trois propositions ne suffit pas.
- À Bon Sens et à la Production : ce board aurait dû être un comité restreint.

POSITION FINALE

A est maintenu, avec deux modifications :
- J'ajoute un point d'arrêt comportemental après l'axe. L'argument décisif est le point 3 du CTO, repris par l'Avocat dans son objection 3 : les principes de 2.3 ne sont vérifiables que si l'axe est protégé.
- Je retire le seuil des 80 buts, à cause de l'argument de Bon Sens.

VOTE : A, sous la forme suivante.

0. Avant tout nouveau code :
- Raphaël passe la fiche 2.2g + 2.2h.
- La frontière logique / chiffré est écrite et validée par Raphaël.
- Le diagnostic sans code du match 42 est fait (le retard du marqueur relève-t-il de la logique ou non ?).
- En parallèle : la recherche sur l'axe, avec l'inventaire des principes (P16).

1. Une tâche d'outillage unique, qui regroupe P12, P7 et P13 : relevé de signaux, scènes rejouées à graine fixe, interrupteurs. P14 peut s'y joindre si c'est la même équipe.

2. Le principe de l'axe, puis le point d'arrêt : des défenseurs entrent-ils dans le cône sur le match 42 ? On ne pose aucun seuil.

3. Puis 2.0b, 2.3a-b, 2.3c, 2.4 et 2.5. Chaque principe a son relevé, sa scène et une fiche Mac par principe.

4. P15 est écrit avant 2.6.

PROPOSITIONS

- P1 : oui. À fusionner avec la planche de la Direction artistique : un seul fichier, pas deux listes. Chaque absurdité repérée devient ensuite une scène de P7.
- P2 : oui. Le match témoin est la première scène de la banque. L'extraction automatique des instants peut s'ajouter à l'outil de P12 plus tard.
- P3 : oui. Coût nul. Les images « avant » seront impossibles à recréer une fois le moteur corrigé. C'est le seul actif de communication qui se perd si on ne le garde pas maintenant.
- P4 : oui, à condition que P3 continue d'ici là.
- P5 : oui, si c'est formulé comme une question de lisibilité (« comprend-on pourquoi le but arrive ? ») et jamais comme un chiffre. À poser au verdict avec P10.
- P6 : oui si P7 existe. Sans contrôle automatique, regrouper les fiches retarde la découverte des régressions, ce qui est exactement ce qu'on veut éviter.
- P7 : oui, en priorité, avec une condition : chaque scène décrit du football avec sa source, pas du code. Elle reste alors utile en cas de repli par zones, au passage à Godot et pour les correctifs après la sortie. C'est l'actif qui se cumule le plus.
- P8 : oui. Le board complet est réservé au verdict de fin de prototype et aux décisions qui engagent le projet.
- P9 : oui, à fusionner avec P16 dans un même fichier : l'inventaire dit ce qui manque, le registre dit ce qui existe, avec sa source et sa scène. À 3 ans, c'est la colonne vertébrale du moteur et la matière d'un éventuel outil de modding.
- P10 : oui, inscrit dès maintenant dans les critères du verdict (P15). Un moteur juste en moyenne mais sourd aux consignes trahit le second pilier du jeu. On le fait passer au verdict si le moteur lit déjà les consignes à l'étape 2, sinon à la première étape qui les lit. Je ne sais pas si c'est déjà le cas.
- P11 : oui si le calque lit les mêmes données que l'outil de P12, pour ne rien coder deux fois. Il passe après P7 et P12. À plus long terme, une vue d'analyse tactique du replay pourrait devenir une fonction pour le joueur, à condition de ne montrer que des positions, jamais une valeur cachée.
- P12 : oui. C'est ce qui rend A sûre et 2.6 lisible.
- P13 : oui si les interrupteurs sont construits dans la même tâche que P12. Ils servent aussi à comparer honnêtement le moteur à 22 agents et le repli par zones au moment du verdict.
- P14 : oui, maintenant. Un jeu de gestion simule beaucoup de matchs par saison, donc la vitesse du moteur est une contrainte de structure pour des années. Une perte d'un facteur 10 non expliquée se paie à chaque cycle futur. Il faut un contrôle de vitesse permanent, avec une empreinte identique avant et après.
- P15 : oui. C'est la décision la plus lourde et la moins réversible du projet, et elle doit être écrite avant de voir les chiffres.
- P16 : oui, avec P9. La liste est figée, et tout ajout passe par une ligne explicite validée par Raphaël.
- P17 : oui si l'index des recherches web est vérifié d'abord et si la licence des données est compatible. Un repère réel de défenseurs dans le cône servira pour toutes les versions du moteur.
- P18 : oui. À 12 mois, c'est la seule donnée qui permet de prévoir ce qu'un mois de forfait construit.
- P19 : oui, après un verdict qui conclut à 22 agents. Les listes de souhaits se cumulent : chaque mois de page en ligne avant le lancement compte.
