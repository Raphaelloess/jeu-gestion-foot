# Board du 2026-12-13 : méthode de l'étape 2, tour 1 réuni

Les douze réponses du tour 1, telles que chaque chef les a rendues, sous son nom. Vote du tour 1 : A pour 9 chefs (Game Director, CTO, Bon Sens, Production, Recherche, Direction artistique, Moneymaker, Supporter, Vision long terme), B pour 2 (CMO, Opérations), l'Avocat du diable attaque A. Tous mettent « protéger l'axe » en premier.

Un fait à corriger dans la fiche (relevé par le CTO) : le suivi des étapes dit que **le lot de 100 matchs** est passé de 10 minutes à 1 h 45 ; la fiche disait « 1 300 matchs en 1 h 45 ». C'est le suivi qui a raison : le lot est 10 fois plus lent qu'avant.

## Liste des propositions libres à étudier (numérotées par le CEO, regroupées quand elles se recouvrent)

- **P1** Liste des « absurdités de supporter » / planche des images fausses, cochée à chaque fiche de test (Supporter 1, Direction artistique 2).
- **P2** Match témoin fixe et scènes à regarder : même graine rejouée après chaque principe, 2 ou 3 séquences repérées ; ou extraction automatique des 5 à 10 instants où le principe agit (Supporter 2, Game Director 2).
- **P3** Carnet de moments pour le futur journal de développement, une ligne par fiche (CMO 1).
- **P4** Pas d'équipe Marketing avant le verdict de fin de prototype (CMO 2).
- **P5** Critère « le match est-il montrable / lisible en 30 s » ajouté au verdict de fin de prototype (CMO 3, Moneymaker 1).
- **P6** Une fiche de test Mac par principe terminé, non par sous-tâche (Opérations 1, Production 2, Avocat 3).
- **P7** Non-régression automatique : chaque défaut vu par Raphaël (1:27, receveur qui attend, porteur bloqué…) devient une scène ou un test rejoué à chaque fusion (Opérations 2, Bon Sens 2, CTO 3, Vision 1 banque de scènes).
- **P8** Ne plus réunir le board complet pour une question de méthode interne à une étape : comité restreint (Opérations 3, Production 3, remarque de Bon Sens et de l'Avocat).
- **P9** Registre des principes de jeu : principe, source, règle du moteur, tâche, scène qui le vérifie (Vision 2).
- **P10** Test de respect de la tactique : mêmes joueurs, deux consignes opposées, Raphaël dit à l'aveugle laquelle (Vision 3, Game Director 1), au verdict ou plus tard.
- **P11** Calque « lecture défensive » dans la visionneuse : cône de tir, fil marqueur-marqué, repère de réaction (Direction artistique 1), maintenant, avant 2.3.
- **P12** Relevé de signaux après chaque principe (match 42 + petit lot à graines fixes : buts, tirs, tirs avec défenseur dans le cône, distance des tirs, tirs contrés, réaction du marqueur), noté, jamais visé ; avancer cette partie de 2.5 (Bon Sens 1, Recherche 1, Avocat 1 « option D », CTO 1 avec rapport de différence).
- **P13** Un interrupteur par règle de défense, pour mesurer avec et sans (CTO 1).
- **P14** Ramener la vitesse du lot maintenant, avant 2.3 (CTO 2).
- **P15** Écrire avant 2.6 les critères du verdict (22 agents ou repli) et la façon de compter les 3 cycles quand plusieurs principes arrivent ensemble (Bon Sens 3, Avocat 2).
- **P16** Fermer l'inventaire des principes de l'étape 2 (liste figée, chacun avec source et critère « terminé » visible), en y ajoutant les principes de placement manquants : couverture, cadrage vers l'extérieur, tenir la ligne, compenser l'absent (Production 1, Recherche 3, condition de Bon Sens).
- **P17** Recherche : combien de défenseurs entre tireur et but au moment du tir dans le réel, quelle part des tirs est contrée (Recherche 2).
- **P18** Une colonne « tokens consommés » par tâche dans le suivi (Moneymaker 2).
- **P19** Dossier de page boutique préparé seulement après le verdict s'il conclut à 22 agents (Moneymaker 3).

## Points de désaccord déjà visibles

1. **Le retard de 0,6 s du marqueur** : défaut de logique à corriger en route (CTO, Opérations, Moneymaker, Game Director) ou comportement réel à ne pas toucher sans source, puisque la réaction humaine retenue est de 0,7 s et qu'un vrai défenseur compense par son placement (Recherche).
2. **Point d'arrêt après l'axe** : vérifier que les défenseurs se placent dans le cône avant de passer à 2.3 (Avocat, CMO, Opérations) ou enchaîner directement (les autres).
3. **Condition préalable** : la fiche commune 2.2g + 2.2h de Raphaël avant tout nouveau code (Production).
4. **Frontière défaut de logique / ajustement chiffré** : tout le monde la veut écrite ; qui la tranche (le CTO seul, ou Raphaël) diffère.

---

## chef-game-director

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

## chef-cto

POSITION : A, avec « protéger l'axe et le but » en tout premier, et le retard du marqueur (0,6 s) traité comme un défaut de logique à diagnostiquer, pas comme un réglage.

POURQUOI :
1. Régler des chiffres sur un moteur incomplet, c'est du travail à refaire. Chaque principe ajouté (duel au sol, faute, tacle, jeu de tête) déplacera à nouveau les buts, les tirs et les passes. Les huit sous-tâches de 2.2 le montrent : sur le match 42, les buts ont fait 23, 15, 40, 29, puis 54.
2. Les 54 buts ne sont pas un déséquilibre, c'est un principe absent. Aucun des 155 tirs n'a de défenseur de champ entre le tireur et le but, et aucune règle « côté but » n'existe. A le met déjà en tête de liste ; B n'ajoute donc que la formulation « régler la cause des 54 buts », qui revient à viser un chiffre.
3. La suite en dépend techniquement. Un tacle, une faute ou un duel de la tête ne se produisent et ne se vérifient sur le Mac de Raphaël que si un défenseur se trouve entre le porteur et le but. Coder 2.3 et 2.4 sur une défense sans axe donnerait des fiches de test invérifiables.

RISQUE PRINCIPAL : arriver en 2.6 avec plusieurs défauts empilés qu'on ne sait plus attribuer à une tâche. La règle des 3 cycles pourrait alors déclencher le repli par zones pour une raison de méthode, et non parce que le moteur à 22 agents ne marche pas.

CONDITIONS :
- Définir par écrit la frontière avant de repartir. Défaut de logique, corrigé tout de suite : bug, comportement qu'aucun vrai joueur n'a, match bloqué, ou principe ajouté qui ne se voit pas à l'écran. Ajustement, reporté en 2.6 : toute valeur chiffrée.
- Avant de coder l'axe, faire un diagnostic sans modification de code sur le match 42, pour séparer mes deux causes possibles (axe non protégé, marqueur parti 0,6 s après le receveur). Je pense que le saut vient de 2.2h, mais ce n'est pas prouvé.
- Garder un lot à chaque tâche fusionnée, en simple relevé, sans rien corriger dessus.
- Faire un lot de référence complet juste avant 2.6, qui ne compte pas dans les 3 cycles.
- Finir 2.0b (seuils réels) avant 2.5.

CE QUI ME FERAIT CHANGER D'AVIS :
- Vers B : si le diagnostic montre que les tirs sans opposition viennent d'un bug d'une règle existante (marquage ou couverture de 2.2b cassés par 2.2h) et non du principe manquant. C'est alors un défaut de logique, à corriger avant tout ajout.
- Vers C : si, après l'ajout de l'axe, les matchs restent trop éloignés du football pour que Raphaël puisse vérifier un tacle ou un duel aérien à l'écran.

CONFIANCE : moyenne. Je m'appuie sur la fiche et sur memoire/suivi-des-etapes.md ; je n'ai pas relu le code ni rejoué le match 42 pour ce tour.

PROPOSITIONS LIBRES :

1. Un interrupteur par règle de défense, et un rapport de différence automatique après chaque fusion.
   - Ce que c'est : chaque principe peut être coupé par un réglage ; un outil rejoue le match 42 et une vingtaine de graines fixes avec et sans la règle, et sort un tableau (buts, tirs, passes coupées, tirs sans défenseur dans l'axe).
   - Intérêt : on sait quelle tâche a déplacé quoi, au lieu que je « pense » que le saut vient de 2.2h. C'est ce qui rend A sûr, et ce qui rendra les cycles de 2.6 courts.
   - Coût : une tâche pour tech-outils (130 000 à 330 000 tokens), plus un interrupteur à prévoir dans chaque tâche suivante.
   - Hypothèse : je suppose que ces interrupteurs n'existent pas encore, à vérifier dans le code.

2. Ramener la vitesse du lot maintenant, avant 2.3, au lieu de « plus tard ».
   - Intérêt : le lot tourne à chaque tâche et sera le cœur de 2.6. À 1 h 45, chaque cycle coûte une demi-journée de Raphaël.
   - Coût : une tâche pour tech-performance, avec comme critère une empreinte identique avant et après sur les mêmes graines (aucun changement de comportement).
   - À clarifier : la fiche dit 1 300 matchs en 1 h 45, le suivi dit 100 matchs en 1 h 45 (10 minutes auparavant). Si c'est 100, c'est une régression d'un facteur 10 et la tâche passe en priorité.

3. Chaque constat de Raphaël devient une scène rejouée automatiquement.
   - Ce que c'est : la passe de 1:27, le porteur bloqué de la graine 18 et les suivants deviennent des situations de quelques secondes, avec un résultat attendu, rejouées à chaque fusion.
   - Intérêt : le défaut de 1:27 a été introduit par une correction précédente. Avec A, on empile cinq principes d'affilée, donc ce risque de régression augmente. La scène empêche un défaut déjà vu de revenir sans que personne le remarque.
   - Coût : une tâche d'outillage, puis une scène par constat (faible). C'est à cheval sur la Qualité (qualite-automatisation), à arbitrer avec son chef.

## chef-bon-sens

POSITION : A, avec une précision : « protéger l'axe devant le but » passe en premier, et c'est un principe manquant, pas un réglage. Dit comme ça, A et B sont presque la même chose.

Base de ma réponse : la fiche seule. Je n'ai ouvert ni le suivi des étapes ni les décisions citées.

POURQUOI :
1. Les 54 buts ne sont pas un chiffre à ajuster. Sur 155 tirs, aucun n'a de défenseur entre le tireur et le but. Il manque une règle, et elle est déjà en tête de la liste de A. B la formule comme « régler la cause des 54 buts », ce qui revient à viser un chiffre et contredit le principe du 12 décembre.
2. La méthode C corrige des symptômes d'un système incomplet. La passe de 1:27 vient d'une correction précédente (2.2e). Ajuster une défense qui n'a ni duel, ni faute, ni tacle, ni jeu de tête, c'est régler des valeurs qui bougeront à chaque ajout. Les huit sous-tâches en trois jours en sont le résultat.
3. La décision est réversible. Si A se passe mal, on revient à C à la tâche suivante sans rien perdre.

RISQUE PRINCIPAL : arriver en 2.6 avec cinq principes empilés et un match encore absurde, sans savoir lequel est en cause. Les 3 cycles seraient alors brûlés à chercher, pas à corriger. Second risque : Raphaël ne peut pas vérifier le duel au sol sur un match à 54 buts, sa fiche de test devient illisible.

CONDITIONS :
- Écrire en une phrase la frontière entre « défaut de logique » (corrigé tout de suite) et « ajustement chiffré » (gardé pour 2.6). Ma proposition : un défaut de logique se décrit sans chiffre de match (« personne ne se place entre le ballon et le but », « le marqueur part 0,6 s après »). Si on a besoin de « trop de buts » pour le décrire, ça attend 2.6. Sans cette phrase, C revient par la porte de derrière.
- Fermer la liste des principes maintenant : axe, duel au sol et faute, tacle et dribble, jeu de tête, mesures. Tout ajout passe par Raphaël. « Tous les grands principes » sans liste n'a pas de fin.
- Le retard de 0,6 s du marqueur est à traiter comme un défaut de logique probable de 2.2h, donc vérifié tout de suite, séparément de l'axe.
- 2.0b (seuils réels fautes, duels aériens, tacles) fini avant 2.3, sinon on code sans source.

CE QUI ME FERAIT CHANGER D'AVIS :
- Vers B : si, une fois l'axe protégé et le marqueur vérifié, le match reste impossible à regarder pour tester la suite. Alors on s'arrête jusqu'à ce que la cause soit trouvée.
- Vers C : si le CTO montre que les principes restants sont indépendants entre eux. J'en doute pour une défense.

CONFIANCE : moyenne. Forte sur le rejet de C. Moyenne sur le reste, parce que l'attribution du saut à 2.2h est une opinion du CTO (« pense que »), pas une mesure.

PROPOSITIONS LIBRES :

1. Relevé de signaux à graines fixes après chaque tâche.
   - Quoi : après chaque principe ajouté, le match 42 et un petit lot de 100 matchs sur les mêmes graines, cinq ou six chiffres notés dans un tableau (buts, tirs, distance médiane, tirs sans défenseur devant, fautes, duels). On note, on ne corrige pas.
   - Intérêt réel : en 2.6, on sait quelle tâche a fait bouger quoi. C'est ce qui rend A sûr.
   - Coût : environ 8 minutes de machine par relevé (au prorata de 1 300 matchs en 1 h 45), presque aucun token.

2. Un test automatique pour chaque défaut de logique corrigé.
   - Quoi : la passe de 1:27 et « le receveur visé n'attend pas » deviennent des tests permanents.
   - Intérêt réel : 2.2e a montré qu'une correction en casse une autre, et c'est Raphaël qui l'a vu à l'œil. Ça ne tiendra pas avec cinq principes de plus.
   - Coût : une tâche de code pour la mise en place (130 000 à 330 000 tokens), puis un petit supplément par correction.

3. Écrire les critères du verdict de fin de prototype avant de lancer 2.6.
   - Quoi : ce qu'on doit observer pour continuer à 22 agents, et ce qui déclenche le repli par zones, fixé par écrit avant de voir les chiffres.
   - Intérêt réel : c'est la seule décision lourde et peu réversible de l'étape. Si on l'écrit après, on la justifiera avec ce qu'on a obtenu.
   - Coût : un comité restreint (CTO, Recherche football, Qualité), pas un board complet.

Remarque de coût, hors propositions : cette question de méthode est réversible et coûte environ 1 million de tokens en board complet, soit 3 à 7 tâches de code. Un comité de trois ou quatre chefs aurait suffi.

## chef-production

POSITION : A, avec une précision. Le premier principe de la liste A, « protéger l'axe devant le but », est justement la cause probable des 54 buts. A et B donnent donc le même ordre de travail, et je refuse d'en faire une étape séparée.

POURQUOI :
1. **Le chemin critique est connu, il est fini, et C ne le fait pas avancer.** Il reste 2.0b, 2.3a-b, 2.3c, 2.4, 2.5, 2.6, puis le verdict. Avec C, on a ajouté 8 sous-tâches (2.2a à 2.2h) sans qu'aucune case de cette liste ne soit cochée. Chaque correction en révèle une autre : 2.2e a amené la passe de 1:27, 2.2h a amené les 54 buts. Le verdict de fin de prototype n'arrive qu'après 2.6, et 2.6 attend que tous les principes existent. Corriger avant qu'ils existent, c'est corriger un moteur qui va encore changer.
2. **Les 54 buts sont un défaut de logique, pas un chiffre à régler.** « Aucun des 155 tirs n'a de défenseur de champ entre le tireur et le but » : c'est un comportement absurde, de la même famille que la passe de 1:27. La règle de A (« ne corriger en route que les défauts de logique ») le traite déjà. Il n'y a rien à ajouter à A, sauf à mettre l'axe en tête de liste, ce qui y est déjà. B ne crée donc pas une option différente. Il crée seulement le risque de reglisser vers C (« régler les buts avant de continuer »).
3. **L'attention de Raphaël est le goulot.** Aujourd'hui, 2.2g et 2.2h sont fusionnées et attendent leur fiche. Avec C, chaque déséquilibre ouvre une tâche et une fiche Mac de plus, sans fin connue. Avec A, le nombre de fiches qui restent est connu, à une près.

RISQUE PRINCIPAL : A repousse tous les ajustements chiffrés à 2.6. Or c'est là que la règle des 3 cycles commence à compter. Si on empile quatre principes sur une base qui donne 54 buts, les causes se mélangent quand on arrive en 2.6. On risque alors 3 cycles sans test vert simplement parce qu'on ne sait pas quelle cause on corrige, et donc un repli par zones déclenché par une mauvaise méthode plutôt que par une vraie impasse du moteur à 22 agents.
- **Le signal :** en 2.6, un cycle qui corrige une cause en fait bouger une autre.
- **La parade :** voir les conditions 2 et 3.

CONDITIONS :
1. **Rien de neuf avant la fiche commune 2.2g + 2.2h.** Elle passe avant que 2.2i (l'axe) ou 2.3a ne démarre. Ces deux tâches sont fusionnées dans main mais pas validées. Si on construit dessus sans validation, une erreur découverte plus tard remonte toute la chaîne.
2. **Après chaque principe ajouté, un lot de référence enregistré dans le suivi :** buts, tirs, tirs sans défenseur devant, passes coupées. Ces chiffres ne servent pas de cible et rien ne se corrige à partir d'eux sauf une absurdité. Ils servent à une chose en 2.6 : savoir quel principe a fait bouger quoi.
3. **Une définition écrite de « défaut de logique » avant de démarrer**, pour savoir ce qui se corrige en route. Par exemple : un comportement qu'aucun vrai joueur n'aurait, constatable dans la visionneuse, ou une régression d'un comportement déjà validé sur le Mac. Tout le reste va en 2.6. Sans cette définition, on retombe dans C sans le dire.
4. **Le principe de Raphaël s'applique à chaque nouveau principe :** une source de la Recherche avant le code. Pour l'axe, la recherche est prête : c'est la première chose à lancer après la condition 1.

CE QUI ME FERAIT CHANGER D'AVIS :
- Si le CTO montre que la logique de l'axe ne peut pas être écrite tant que le marqueur part 0,6 s trop tard, je passe à B pour ce seul point (« pas d'axe sans marqueur à l'heure »). Ce serait alors une dépendance technique réelle, pas un réglage.
- Si la Qualité montre que les 54 buts rendent les lots illisibles pour mesurer 2.3 et 2.4, je passe aussi à B. Exemple : des duels qui n'ont jamais lieu parce que tout finit en tir à 13,8 m.

CONFIANCE : forte sur le rejet de C, moyenne sur A plutôt que B (cela dépend de la réponse du CTO sur le marqueur).

PROPOSITIONS LIBRES :

1. **Fermer l'inventaire des principes de l'étape 2.** La liste des principes de défense qui restent est écrite et figée dans memoire/suivi-des-etapes.md : l'axe, le marqueur à l'heure si le CTO le confirme, 2.3a-b, 2.3c, 2.4, 2.5. Chaque principe a sa source et son critère « terminé » (ce que Raphaël voit dans la visionneuse). Ajouter un principe en cours de route demande une ligne explicite, validée par Raphaël.
   - **Intérêt :** c'est la réponse directe à « 2.2 s'éternise ». Raphaël voit combien il reste, et une découverte ne rallonge plus la liste en silence. Ce tableau permettra de décider à quel moment l'étape 2 entre en 2.6.
   - **Coût :** une passe de prod-feuille-de-route et une validation de Raphaël. Pas de code, environ 50 000 tokens.

2. **Grouper les fiches Mac par principe terminé, et non par sous-tâche.** Un principe donne une fiche, même s'il a demandé deux corrections de logique. Les corrections de logique en route sont validées dans la fiche du principe suivant.
   - **Intérêt :** moins de fiches, donc l'attention de Raphaël est protégée. Une fiche teste un comportement complet plutôt qu'un morceau.
   - **Coût :** nul en tokens. Le risque est qu'une régression soit vue plus tard. La parade est la condition 2 : les lots de référence la montrent sans Raphaël.

3. **Ne pas rouvrir un board complet pour une question de méthode à l'intérieur d'une étape.** Ce board coûte environ un million de tokens, soit 3 à 7 tâches de code, alors que Raphaël passe à la limite Ultra le 22 décembre. Des questions comme celle-ci, qui portent sur l'ordre de travail à l'intérieur d'une étape déjà décidée, iraient à un comité restreint : Production, CTO et Qualité.
   - **Intérêt :** garder le budget d'usage pour le chemin critique.
   - **Coût :** aucun. Raphaël garde le droit de demander un board complet quand il le veut, c'est son choix.

## chef-recherche

POSITION : A, avec « protéger l'axe et le but » en premier. Je le justifie comme un principe de défense qui manque, pas comme le remède aux 54 buts. Dans les faits, l'ordre ressemble à B, mais pas la raison.

POURQUOI :
1. Le football réel. Se placer entre son adversaire et son but, et fermer l'angle de tir, c'est le premier principe défensif qu'on enseigne. Sur 155 tirs, aucun défenseur de champ entre le tireur et le but : ce n'est pas un déséquilibre de chiffres, c'est ce principe qui manque. A le met déjà en tête de liste. B n'y ajoute qu'une chose : faire des 54 buts le critère de réussite. C'est contraire au principe de Raphaël (« un chiffre anormal est un signal, pas une cible »).
2. Le décalage de 0,6 s du marqueur n'est probablement pas un défaut. Le temps de réaction retenu le 13 est de 0,7 s (source probable). Un marqueur qui part 0,6 s après son receveur est donc dans le réel. Un vrai défenseur ne compense pas son retard par ses réflexes, mais par son placement préalable : côté but, à bonne distance. Avec C, on risque de « corriger » ce délai, c'est-à-dire de rendre le défenseur surhumain pour masquer l'absence du principe de placement. C'est le même mécanisme que la passe de 1:27 : une correction qui compense ailleurs ce qui manque ici.
3. Nos repères ne s'appliquent qu'à une défense complète. Distance des tirs (recherche/statistiques/01, C9 : 52 à 68 % des tirs pris dans la surface selon l'époque), corps devant le tir selon la hauteur du bloc (C3), part de tirs cadrés : tous supposent des défenseurs qui ferment l'angle. Tant que ce n'est pas le cas, comparer 13,8 m de médiane au réel n'apprend rien. Ajuster des chiffres avant 2.6, c'est caler sur une défense qui n'existe pas encore.

RISQUE PRINCIPAL : avec A, on empile quatre principes (axe, duel et faute, tacle et dribble, jeu de tête) sans rien mesurer entre deux. Au premier lot de 2.6, on ne saura plus quel principe produit quel effet, et un défaut de logique peut rester caché derrière des chiffres plausibles.

CONDITIONS :
- La recherche sur « protéger l'axe » part avant le code, comme le veut la règle. Aucune fiche actuelle ne couvre ce placement : recherche/tactique/02-comportements-defensifs.md traite la passe, le receveur, le pressing et la passe contrée, pas le placement côté but.
- La frontière entre « défaut de logique » et « déséquilibre chiffré » est écrite noir sur blanc. Un défaut de logique, c'est un comportement qu'aucun vrai joueur n'aurait (passe de 1:27, receveur immobile). Il se corrige tout de suite. Tout le reste attend 2.6.
- Après chaque principe, un court contrôle de comportement (voir proposition 1). Ce n'est pas un ajustement.
- Le délai de 0,6 s du marqueur n'est pas touché, sauf si une source montre qu'il sort du réel.

CE QUI ME FERAIT CHANGER D'AVIS : un défenseur se tient bien dans le cône du tir après l'ajout du principe d'axe, mais les buts restent absurdes. Il y aurait alors une cause autre que défensive (tir, gardien, physique du ballon), et il faudrait l'isoler avant d'empiler le reste, donc une forme de B. Autre cas : le lot montre que le défenseur côté but arrive trop tard en raison de son délai de réaction. Je reviendrais alors au 0,6 s, avec une source.

CONFIANCE : forte pour A contre C, moyenne sur l'ordre exact des principes après l'axe.

PROPOSITIONS LIBRES :
1. Avancer une partie de 2.5 : quatre mesures de comportement après chaque principe. Les mesures : défenseurs dans le cône entre le tireur et les poteaux au moment du tir, part des tirs pris dans la surface, distance des tirs, part de tirs contrés. Elles sont déjà définies comme sens attendu dans recherche/tactique/01 (C3, C9). On les lance sur un petit lot, par exemple 100 matchs, soit environ 8 minutes au rythme constaté de 1 300 matchs en 1 h 45. Intérêt : ça supprime le risque principal de A. On sait quel principe a fait quoi, sans viser aucun chiffre. Coût : l'outil de mesure se code une fois (environ 130 000 à 200 000 tokens), puis quelques minutes de lot par principe.
2. Combler les deux trous chiffrés que la recherche a déclarés « inconnus » : combien de défenseurs se trouvent entre le tireur et le but au moment du tir dans le réel, et quelle part des tirs est contrée (recherche/statistiques/01 l'écrit noir sur blanc : « aucune source lue »). Piste : des données publiques avec la position des joueurs au moment du tir. Existence et licence à vérifier, et à consulter d'abord dans recherche/index-recherches-web.md. Intérêt : sans ce repère, le compteur « 0 défenseur sur 155 tirs » n'a pas de point de comparaison, et la mesure de la proposition 1 non plus. Coût : une mission recherche-statistiques, environ 150 000 à 250 000 tokens, sans code.
3. Faire l'inventaire des grands principes de défense avant 2.3, en le fusionnant avec la recherche sur l'axe qui est déjà prête. Les principes : côté but, fermer l'angle, couverture du partenaire, orienter le porteur vers l'extérieur, tenir la ligne, compenser l'absent. On les met en face des règles existantes du moteur et des sous-tâches 2.3 à 2.4. Intérêt : Raphaël parle de « tous les grands principes », or la liste de A est une liste de gestes (duel, tacle, tête) plus un seul principe de placement. La couverture et le cadrage n'y figurent pas, et on ne peut pas affirmer que la défense est complète sans un inventaire. Coût : faible, si on l'ajoute à la mission de recherche-tactique déjà prévue (environ +50 000 tokens). Elle sort une seule fiche, pas une mission de plus.

Fichiers consultés : fiche.md, recherche/statistiques/01-reperes-moteur-etapes-1-2.md, recherche/tactique/01-effets-tactiques-etapes-1-2.md, recherche/tactique/02-comportements-defensifs.md.

## chef-direction-artistique

POSITION : A, avec « protéger l'axe devant le but » comme premier principe ajouté. C'est déjà le premier de la liste de A, donc en pratique A et B arrivent au même endroit.

POURQUOI :
1. « Aucun des 155 tirs n'a de défenseur de champ entre le tireur et le but » n'est pas un chiffre anormal. C'est une image absurde, du même ordre que la passe de 1:27. Dans la visionneuse, on voit un tireur seul face au gardien, 155 fois. Selon la règle de A, c'est un défaut de logique qu'on corrige tout de suite. Pas besoin de l'option B pour le traiter en premier.
2. Avec C, chaque correction change ce que Raphaël voit d'une version à l'autre (2.2e a créé la passe de 1:27). Il ne peut plus comparer deux matchs, parce que la référence visuelle bouge à chaque tâche. Avec A, le comportement de la défense devient stable et complet. On peut alors juger un match en le regardant : où sont les défenseurs quand le tir part, qui ferme l'angle.
3. De mon côté, ni la vue du match finale (art-match) ni ses codes visuels (marquage, pressing, faute) ne peuvent être dessinés tant que la liste des comportements défensifs n'est pas close. A donne cette liste plus tôt que C.

RISQUE PRINCIPAL : sous A, avancer plusieurs principes alors que les matchs à 54 buts restent illisibles. Si les tirs sans opposition continuent, Raphaël ne pourra pas voir à l'écran si le duel au sol ou le tacle (2.3) fonctionnent, parce qu'il n'y aura presque jamais de défenseur au contact du tireur.

CONDITIONS :
- Ce qu'on corrige en route ne se limite pas aux bugs de code : tout comportement absurde à l'image en fait partie (joueur seul devant le but, passe aberrante, marqueur immobile).
- Chaque fiche de test donne à Raphaël un moment précis du match, ce qu'il doit voir et ce qui serait faux. Il ne doit jamais avoir à lire un nombre de buts pour juger.
- Aucun travail de mon équipe sur la vue du match finale avant le verdict de fin de prototype (22 agents ou repli par zones). Le rendu dépend de ce choix. Je m'impose cette limite, puisque polir trop tôt est mon angle mort.

CE QUI ME FERAIT CHANGER D'AVIS : si, une fois l'axe protégé, le CTO montre que les 54 buts viennent surtout du retard de 0,6 s du marqueur, et que ce défaut touche aussi le duel, le tacle et le jeu de tête. Dans ce cas, B se défend, en réglant d'abord ce retard.

CONFIANCE : moyenne. Les arguments de moteur relèvent du CTO ; je juge depuis ce qui se voit à l'écran.

PROPOSITIONS LIBRES :

1. Un calque « lecture défensive » dans la visionneuse HTML, qu'on active ou coupe. Il ajoute trois choses :
   - le cône du tir (du tireur aux deux poteaux) au moment de la frappe, avec en contour épais les défenseurs qui s'y trouvent ;
   - un fil entre chaque marqueur et son joueur marqué, en trait plein s'il est à moins d'un mètre, en pointillé s'il a du retard ;
   - un repère de la réaction de chaque défenseur (le moment où il démarre).
   Les formes portent le sens, pas seulement la couleur (contour, plein ou pointillé), pour rester lisible en thème clair et sombre.
   Intérêt réel : Raphaël a trouvé lui-même la passe de 1:27 en regardant. Avec ce calque, il verrait directement les deux causes supposées des 54 buts (axe non protégé, marqueur parti 0,6 s après son joueur), puis il vérifierait chaque principe ajouté sous A sans lire le code ni un tableau. Le calque reste un outil de diagnostic, il ne fait pas partie du jeu : il n'affiche aucune note cachée.
   Coût : une tâche de code de la Technique sur la visionneuse (environ 130 000 à 200 000 tokens d'après les coûts constatés), et une légende courte définie par art-match (quelques milliers de tokens).
   Moment : maintenant, avant 2.3. Après 2.6, il arriverait trop tard pour être utile.

2. Une planche des « images fausses » de l'étape 2 : une page qui recense chaque comportement absurde repéré (passe de 1:27, tir sans opposition, receveur qui attend), avec pour chacun le match, la minute, ce qu'on voit, ce qu'on devrait voir et la source football. La planche est tenue par le CEO dans la mémoire ; mon équipe n'en écrit pas une ligne.
   Intérêt réel : c'est une liste de vérification visuelle qu'on rejoue à chaque principe ajouté. On voit ainsi tout de suite si une correction en a cassé une autre, comme 2.2e l'avait fait. Elle sert aussi aux cycles de 2.6, où compte la règle des 3 cycles.
   Coût : quasi nul, quelques lignes par anomalie dans un fichier mémoire tenu par le CEO, sans agent dédié.

## chef-cmo

POSITION : B, mais vue comme la première étape de A (protéger l'axe est de toute façon le premier principe de la liste A ; on le traite en premier parce que c'est aussi la cause probable des 54 buts).

POURQUOI :
1. Notre seul argument de vente, c'est « le moteur produit le résultat ». L'accroche, c'est : « Chaque but a une raison : tu la vois dans le match. » Un match à 54 buts où aucun des 155 tirs n'a de défenseur devant le tireur dit exactement l'inverse. Tant que l'axe est ouvert, on ne peut rien capturer, rien montrer, et on ne peut même pas juger les autres principes. Je n'ajouterais pas le tacle ou le jeu de tête par-dessus un match où personne ne défend le but : on ne verrait pas ce qu'ils changent.
2. A donne au projet une histoire qui se raconte. « Semaine X : la défense a appris à protéger son but. Semaine Y : le tacle. Semaine Z : le jeu de tête. » Ce sont des étapes visibles, un avant/après par principe, de quoi alimenter le journal de développement. Avec C, on a seulement « on a encore corrigé un chiffre », et personne ne partage ça.
3. C fait tourner en rond et brûle le forfait. Huit sous-tâches en trois jours, et 2.2e a introduit un défaut (la passe de 1:27). Côté acquisition, le temps n'est pas un critère, mais les tokens oui : chaque cycle de correction gratuit, c'est du budget en moins pour la suite, y compris pour ce qui fera venir les joueurs.

RISQUE PRINCIPAL : sous l'étiquette B, on recommence C. On « règle les 54 buts » en ajustant des chiffres au lieu d'ajouter un principe sourcé. Le correctif doit être le principe « protéger l'axe et le but » avec sa recherche, pas un réglage.

CONDITIONS :
- B se limite à un seul principe, protéger l'axe (placement côté but, fermeture de l'angle de tir), à partir de la recherche déjà prête. Ensuite, on applique A strictement.
- En route, on ne corrige que les défauts de logique, comme le dit A.
- Chaque principe ajouté laisse une graine de match gardée et rejouable dans la visionneuse : c'est la matière du futur journal de développement (voir proposition 1).

CE QUI ME FERAIT CHANGER D'AVIS : si le CTO montre que les 54 buts viennent surtout du marqueur qui part 0,6 s en retard (un défaut de logique) et pas de l'absence du principe d'axe, alors B n'a pas lieu d'être : on corrige ce défaut comme un bug et on passe directement à A.

CONFIANCE : moyenne. Je juge la méthode depuis la vitrine, pas depuis le moteur.

PROPOSITIONS LIBRES :

1. Garder un « carnet de moments » du moteur, sans rien produire de plus.
   - Ce que c'est : à chaque tâche validée sur le Mac de Raphaël, on note une ligne dans la fiche de test, avec la graine du match, la minute et ce qu'on voit (exemple : « la passe de 1:27 », « premier but refusé par un défenseur bien placé »). Les ratés comptent aussi : une passe absurde, un match à 54 buts, c'est exactement ce que le public des jeux de gestion aime dans un journal de développement (« voici ce que faisait notre moteur avant qu'on lui apprenne à défendre »).
   - Intérêt réel : le jour où on lance le journal et la page boutique, on aura des avant/après authentiques, qu'il est impossible de recréer après coup une fois le moteur corrigé. Ce qu'on ne garde pas maintenant est perdu.
   - Coût : quasi nul. Une ligne par fiche de test, rédigée par le CEO au moment du suivi, sans lancer d'agent.

2. Ne pas lancer l'équipe Marketing avant le verdict de fin de prototype.
   - Ce que c'est : pas de page boutique, de positionnement ni de billets pour l'instant. Je le dis contre mon propre intérêt : tant qu'on ne sait pas si on garde 22 agents ou si on se replie par zones, toute accroche serait peut-être à réécrire.
   - Intérêt réel : protéger le forfait pour le moteur, qui est le produit.
   - Coût : zéro.
   - Condition : le verdict de fin de prototype déclenche une mission de positionnement, avec un premier brouillon de billet fait à partir du carnet de moments.

3. Ajouter au verdict de fin de prototype un critère de vitrine.
   - Ce que c'est : au moment de choisir entre continuer à 22 agents et le repli, on pose aussi la question « peut-on en tirer 30 secondes de match lisibles, où un passionné comprend pourquoi le but est arrivé ? ».
   - Intérêt réel : c'est le test que fera le joueur sur la page boutique. Il ne vise aucun chiffre et respecte le principe de Raphaël : il juge si on lit le football, pas un score.
   - Coût : une question de plus dans la fiche du verdict.

## chef-moneymaker

POSITION : A, avec une précision. Le premier principe de la liste, « protéger l'axe devant le but », passe en tête. Le retard de 0,6 s du marqueur est traité comme un défaut de logique à corriger en route, pas comme un réglage chiffré. Dans les faits, A règle la cause des 54 buts sans en faire une cible chiffrée, donc B devient inutile.

POURQUOI :
1. La méthode C coûte cher et ne produit rien qu'on puisse vendre. Huit sous-tâches en trois jours, à 130 000 à 330 000 tokens chacune, font environ 1 à 2,5 millions de tokens. Un lot de 1 300 matchs prend 1 h 45. Une partie de ce travail corrige des effets de bord de corrections précédentes (la passe de 1:27 vient de 2.2e). Tant qu'il manque des principes, tout réglage chiffré est provisoire, donc payé deux fois. Le forfait Claude est notre vraie ressource rare : chaque token brûlé à régler un moteur incomplet n'avance pas le produit.
2. Le moteur est le produit, et ce qui vend, c'est un match qu'on peut montrer. Un client passionné de tactique achète, ou met en liste de souhaits, sur une capture ou un clip de 30 secondes où la défense a l'air d'une vraie défense. Aujourd'hui, aucun des 155 tirs n'a de défenseur entre le tireur et le but : c'est immontrable. Le chemin le plus court vers un match montrable, c'est de poser tous les comportements défensifs (axe, duel, faute, tacle, tête), puis de régler une seule fois en 2.6.
3. A garde le compteur des 3 cycles honnête. Si on règle les chiffres maintenant, on brûle l'équivalent de cycles de correction avant 2.6, sans qu'ils comptent, et on retarde le verdict de fin de prototype. Ce verdict décide de tout : 22 agents ou repli par zones, donc ce qu'on pourra vendre.

RISQUE PRINCIPAL : arriver en 2.6 avec quatre principes ajoutés d'un coup sur une base déséquilibrée. On ne saurait plus lequel cause quoi, et les 3 cycles partiraient en diagnostic au lieu de correction. Si ça arrive, on bascule sur le repli par zones plus tôt que nécessaire, et c'est le pilier vendeur qui saute.

CONDITIONS :
- Après chaque principe ajouté, on garde la mesure du lot comme signal, sans la régler : on note l'écart et on avance. Chaque passage en 2.6 doit pouvoir être rattaché à un principe précis.
- Un défaut de logique (comportement absurde, retard du marqueur, bug) se corrige immédiatement. La frontière entre défaut de logique et réglage chiffré est tranchée par le CTO, pas au cas par cas en séance.
- Pas de nouveau board complet (environ 1 million de tokens) pour une question de méthode. Celui-ci doit suffire jusqu'au verdict de fin de prototype.

CE QUI ME FERAIT CHANGER D'AVIS : que le CTO montre que, sans régler d'abord le score (54 buts), on ne peut pas juger à l'œil ni mesurer si les principes suivants (duel, tacle) se comportent bien. Par exemple, si les attaques n'arrivent presque jamais au duel parce que tout finit en tir à 13,8 m. Dans ce cas, je passe à B.

CONFIANCE : moyenne. Je ne connais pas la consommation réelle de tokens restante sur le forfait du mois. Je pars de l'hypothèse que c'est elle, et non les 200 à 300 €, qui limite la cadence.

PROPOSITIONS LIBRES :

1. Ajouter « le match est-il montrable ? » comme critère du verdict de fin de prototype.
   - Intérêt réel : c'est le premier actif marketing. Un clip de 30 secondes de la visionneuse 2D, avec une défense crédible, sert à la future page boutique, au devlog et à la première vague de listes de souhaits. Sur un jeu payant de niche, les ventes de la première semaine dépendent directement du nombre de listes de souhaits accumulées avant. Ma règle de pouce : une liste de souhaits rapporte en gros 0,1 à 0,2 vente au lancement. Ça fait des mois de travail de visibilité, il faut un support visuel tôt.
   - Coût : quasi nul. Une question de plus dans la fiche de test de Raphaël (« regarderais-tu ce match 30 secondes ? »), plus une capture exportée de la visionneuse si l'outil le permet déjà. Je ne l'ai pas vérifié.

2. Suivre les tokens par tâche dans le suivi des étapes.
   - Intérêt réel : le coût réel du projet, c'est le forfait Claude (passage à Ultra le 22 décembre), pas le code. Sans ce chiffre par tâche, on ne peut ni comparer A et C après coup, ni prévoir combien de tâches tient un mois. Ça sert aussi au verdict de fin de prototype : 22 agents ou repli par zones se juge aussi sur le coût de mise au point.
   - Coût : une colonne de plus dans memoire/suivi-des-etapes.md, remplie par le CEO à partir des chiffres qu'il relève déjà (130 000 à 330 000 par tâche). Zéro euro.

3. Préparer, sans rien dépenser, le dossier de la page boutique, à lancer seulement après le verdict de fin de prototype s'il conclut à 22 agents.
   - Intérêt réel : une page « bientôt disponible » commence à collecter des listes de souhaits dès sa mise en ligne. Chaque mois d'avance, ce sont des listes de souhaits en plus au lancement de l'accès anticipé. Pour une niche tactique, mon hypothèse grossière est de 200 à 500 par mois sans budget publicitaire, avec un devlog régulier.
   - Coût : environ 100 dollars de frais d'inscription Steam, une seule fois, à engager le moment venu, uniquement par Raphaël. Aujourd'hui, seulement une mission légère à business-plateformes plus tard (pas maintenant), et une vérification par business-droits (monde fictif, aucun vrai nom). Rien n'est engagé avant le verdict : si on replie par zones, le visuel et l'argumentaire changent.

## chef-supporter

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

## chef-operations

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

## chef-vision-long-terme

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

## chef-avocat-du-diable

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
