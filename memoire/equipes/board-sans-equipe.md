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
