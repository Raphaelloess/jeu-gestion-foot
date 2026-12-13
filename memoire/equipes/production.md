# Équipe Production

Dirigée par `chef-production`. Tout ce que ses agents ont dit, mot pour mot, séance après séance. Ce fichier est fabriqué à partir de `memoire/seances/` : on ne le modifie pas à la main.

## 2026-12-10 : que construire en premier

### Le Directeur de production (`chef-production`)

### Tour 1 : position, sans voir les autres

POSITION : B, en série : plan technique, puis étapes 1 et 2 du moteur, puis choix agents ou repli, puis boucle de saison.

POURQUOI :
1. Dépendance : le calcul rapide (chapitre 7) lit une table calibrée sur le moteur complet. En A, il repose sur une table provisoire, à refaire ensuite.
2. Chemin critique : le choix agents ou repli conditionne le calcul rapide, l'éditeur tactique et tout l'aval. On tranche la bifurcation avant de construire derrière.
3. Goulot : Raphaël valide seul. C ouvre deux files de validation alors qu'aucune mission complète n'a encore tourné.

RISQUE PRINCIPAL : rien de jouable avant la décision, et l'hypothèse « Claude code, Raphaël teste » est éprouvée d'abord sur l'objet le plus difficile. Signal : un tour de correction sans nouvelle ligne validée.

CONDITIONS :
1. Avant tout code : le plan technique, et une fiche « crédible » (Conception et Qualité) avec cibles chiffrées (buts, tirs, passes réussies) et vérités tactiques applicables aux étapes 1 et 2.
2. Ce que Raphaël lance : une commande qui joue 1 000 matchs et affiche la fiche ligne par ligne, réussi ou raté ; un match rejoué à l'identique par sa graine.
3. Critère remplaçant la date : un budget de tours, pas de temps. Trois tours de correction après la première livraison complète (chiffres proposés par moi, absents du doc, à valider par Raphaël). Fiche non passée au troisième : plan de repli.

CE QUI ME FERAIT CHANGER D'AVIS : un plan technique établissant que la boucle de saison ne reçoit du match qu'une table de format identique pour agents et repli. A passerait alors devant, sans reprise.

CONFIANCE : moyenne

### Tour 2 : le débat, après lecture des autres

DÉSACCORDS :
1. Avocat du diable : A n'isole la méthode qu'au prix d'un calcul rapide provisoire. Le socle du CTO l'isole sans reprise.
2. Game Director, CMO, Supporter : le test à l'aveugle ne peut pas être la porte de chaque cycle, il consomme l'attention de Raphaël. Une fois, au verdict.
3. Vision long terme : même à interface identique, C ouvre deux files de validation.

CE QUE JE CONCÈDE :
1. Bon Sens, Recherche : pas de buts dans la fiche, le gardien arrive à l'étape 7. Erreur de mon tour 1.
2. Avocat du diable : un échec de B confondrait moteur et méthode ; réussir les étapes 1 et 2 ne couvre pas le pressing.
3. CTO, Bon Sens : mon budget fixe de trois tours couperait un moteur qui converge.

POSITION FINALE : B maintenu, modifié : socle en jalon séparé (Avocat du diable, argument 3), arrêt par stagnation avec plafond (Bon Sens).

VOTE : B, en série.
1. Avant tout code : plan technique, repères Recherche, fiche de tests hors buts (passes, tirs, possession, duels).
2. Socle : Raphaël rejoue seul un match à l'identique. Échec après deux corrections du guide : A.
3. Moteur : 1 000 matchs, tableau réussi ou raté ; un match en pastilles.
4. Repli : deux cycles consécutifs sans ligne gagnée, ou fiche incomplète au huitième. Règle reconduite à chaque étape. Chiffres à valider par Raphaël.

## 2026-12-13 : board methode etape 2

### chef-production

### Tour 1 : position, sans voir les autres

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

### Tour 2 : débat et étude des propositions

CHEF-PRODUCTION, tour 2

Lu en entier : fiche.md et tour-1-reponses.md (471 lignes). Je n'ai rien ouvert d'autre et rien tiré de la mémoire.

Un fait change le calcul de plusieurs membres. Le lot de **100** matchs prend 1 h 45, et non 1 300 (correction du CTO). Le Bon Sens et la Recherche chiffrent leur relevé « 100 matchs, environ 8 minutes ». C'est faux : c'est 1 h 45 par relevé. Le relevé par principe (P12) dépend donc de la vitesse du lot (P14). Cela fixe l'ordre plus bas.

DÉSACCORDS

1. **Retard de 0,6 s du marqueur.**
   - Je suis en désaccord avec le **Moneymaker** et les **Opérations**. Ils le classent d'avance comme défaut de logique et le corrigent en route. Rien ne le prouve. La réaction retenue le 13 est de 0,7 s, et un départ à 0,6 s reste dans le réel.
   - Je suis aussi en désaccord avec la **Recherche** quand elle dit « on n'y touche pas » sans diagnostic. Le cas ne se règle pas par une position de principe.
   - Ma position :
     1. Le CTO fait un diagnostic sur le match 42, sans changer le code.
     2. Si le marqueur ignore une passe visible, c'est un défaut de logique. On le corrige, avec sa source.
     3. Sinon, c'est un temps de réaction réel. On n'y touche pas : le placement côté but le compense.
   - Point de dépendance : l'axe ne dépend pas du marqueur. Le diagnostic ne bloque donc pas le code de l'axe, il le précède seulement.

2. **Point d'arrêt après l'axe.**
   - Je donne raison à l'**Avocat**, au **CMO** et aux **Opérations**. Pour moi, un jalon est atteint quand Raphaël constate un résultat. L'axe est « terminé » quand sa fiche Mac montre des défenseurs dans le cône du tir.
   - Ceux qui veulent enchaîner sans arrêt ont tort. Ils construiraient 2.3 sur un comportement non constaté, exactement comme 2.2g et 2.2h sont aujourd'hui fusionnées sans être validées.
   - Le point d'arrêt porte sur un comportement, jamais sur un nombre de buts. Une fois l'axe validé, on passe à 2.3a quel que soit le score (condition des Opérations, reprise telle quelle).

3. **Fiche commune 2.2g + 2.2h avant tout nouveau code** (ma condition) : je la maintiens. Personne ne l'a contestée sur le fond. Coder l'axe sur deux tâches non validées, c'est risquer qu'une erreur trouvée plus tard remonte toute la chaîne.
   - Je la précise : elle bloque le code qui change le comportement du moteur.
   - Elle ne bloque pas ce qui ne le change pas : recherche sur l'axe, inventaire, diagnostic sans code, outillage à empreinte identique.

4. **Qui trace la frontière entre défaut de logique et ajustement chiffré.**
   - Je suis en désaccord avec le **Moneymaker** (« le CTO tranche »). La définition est une règle du projet. Raphaël la valide une fois, en une ligne.
   - La formulation de l'**Avocat** me convient : « constatable sur un seul match = logique ; écart de fréquence sur un lot = chiffré ».
   - Le classement au cas par cas revient au CTO. Il l'écrit dans la fiche de mission, et Raphaël le voit au test.
   - En cas de doute, la correction part en 2.6 (règle des Opérations). Sinon C revient sans qu'on le dise.

CE QUE JE CONCÈDE
1. La **Recherche** a raison : le remède au retard, c'est le placement. Corriger le délai avant l'axe pourrait rendre le défenseur surhumain.
2. L'**Avocat** a raison : A seule reporte le risque sur 2.6. Sans relevé entre deux principes ni règle de comptage des cycles écrite, mon risque principal du tour 1 reste sans parade.
3. Le **Bon Sens** et la **Recherche** ont raison : ma liste du tour 1 (P16) oubliait des principes de placement (couverture, cadrage vers l'extérieur, tenir la ligne, compenser l'absent). Cela allonge le chemin critique. C'est justifié, à condition que la liste soit ensuite figée.

POSITION FINALE : maintenue (A), modifiée sur un point. J'ajoute le point d'arrêt comportemental après l'axe, à cause de l'argument 3 de l'Avocat : on ne vérifie pas un tacle sans défenseur au contact.

VOTE : **A**, sous cette forme :
1. D'abord la fiche 2.2g + 2.2h.
2. Ensuite l'axe, avec sa source.
3. L'axe s'arrête sur une fiche Mac comportementale (défenseurs dans le cône), sans seuil chiffré.
4. Puis 2.0b, 2.3a-b, 2.3c, 2.4, une fiche par principe.
5. En route, on ne corrige que les défauts de logique, selon la définition validée par Raphaël.
6. Tout le chiffré va en 2.6.

PROPOSITIONS
- **P1 : oui si** c'est le même fichier que la planche de la Direction artistique, cinq lignes au plus, intégré au gabarit de fiche. Deux listes de contrôle feraient deux suivis pour un seul usage.
- **P2 : oui** pour le match témoin (le match 42 suffit) et 2 ou 3 séquences fixées tout de suite. L'extraction automatique vient après P12, dont elle réutilise les événements.
- **P3 : oui si** cela coûte zéro agent : une ligne du CEO par fiche. Aucune dépendance.
- **P4 : oui.** Un chantier de moins ouvert pendant que Raphaël valide le moteur.
- **P5 : oui si** le critère est intégré à P15, pas posé à part.
- **P6 : oui** (c'est ma proposition). Ce qui la rend sûre : P7 et P12 voient les régressions sans Raphaël.
- **P7 : oui.** Avec A, on empile les principes, donc le risque de régression monte. Il faut un mécanisme de graine fixe : à vérifier par le CTO. La banque de scènes de la Vision long terme et P2 doivent être le même outil, pas trois.
- **P8 : oui** (c'est ma proposition). L'attention de Raphaël et le forfait vont au chemin critique.
- **P9 : oui si** le registre devient les colonnes de l'inventaire P16 (principe, source, règle, tâche, scène). Un seul tableau, sinon deux suivis divergent.
- **P10 : oui si** cela reste une ligne dans le suivi maintenant, et un test à la première étape où le moteur lit les consignes tactiques. Aucun travail avant le verdict.
- **P11 : oui si** on se limite au cône du tir et au fil marqueur-marqué, en une seule tâche, après P12 (même calcul que la mesure « défenseur dans le cône ») et avant la fiche de l'axe, qu'il rend vérifiable à l'œil.
- **P12 : oui.** C'est la parade au risque principal de A. Il dépend de P14 : à 1 h 45 les 100 matchs, un relevé par principe coûte une demi-journée. Le relevé de base sur main se fait avant le code de l'axe, pour servir de référence.
- **P13 : oui si** l'interrupteur entre dans chaque nouvelle tâche à partir de l'axe. **Non** à la reprise des règles 2.0 à 2.2 : ce serait du travail hors chemin critique.
- **P14 : oui, en priorité.** Une lenteur multipliée par 10 est une régression, donc un défaut, pas une optimisation. Elle bloque P12, 2.5 et 2.6. Critère : empreinte identique sur les mêmes graines. Elle passe avant le code de l'axe : deux tâches dans le moteur en même temps risquent le conflit.
- **P15 : oui.** Le texte est écrit et validé par Raphaël avant le lot de 2.5, donc avant de voir les chiffres. Il inclut P5 et la façon de compter les 3 cycles.
- **P16 : oui** (c'est ma proposition, avec l'ajout de la Recherche). Une seule mission de recherche-tactique, fusionnée avec la recherche sur l'axe. Raphaël valide la liste une fois. Ensuite, tout ajout demande une ligne explicite.
- **P17 : oui si** c'est fait dans la même mission de recherche que l'axe, et non bloquant : ce sera un repère de comparaison, pas une cible.
- **P18 : oui si** le CEO le remplit avec des chiffres qu'il relève déjà. Ce que cela permettra de décider : combien de tâches tient un mois, et quand un comité suffit à la place du board.
- **P19 : oui,** et cela veut dire rien avant le verdict. C'est cohérent avec P4.

ORDRE PROPOSÉ (deux flux au plus en même temps : un flux de code moteur, un flux recherche ou écrit)
1. Fiche Mac commune 2.2g + 2.2h. C'est Raphaël qui la passe, et elle bloque tout code qui change le comportement.
2. En parallèle de 1, sans demander l'attention de Raphaël :
   - la mission de recherche axe + P16 (inventaire, avec les colonnes P9) + P17 ;
   - le diagnostic sans code du marqueur (CTO).
3. Une seule validation de Raphaël, groupée : la ligne de frontière logique / chiffré et l'inventaire figé.
4. P14 (vitesse du lot, empreinte identique).
5. P12 (outil de relevé) + P7/P2 (scènes et match témoin, un seul outil) + la convention P13. Puis le relevé de base sur main.
6. P11 (calque cône et fil marqueur).
7. Axe (2.2i), avec interrupteur et relevé. Fiche Mac par principe (P6, liste P1) : c'est le point d'arrêt comportemental.
8. 2.0b (flux recherche, à faire avant 2.3).
9. 2.3a-b, puis 2.3c, puis 2.4, puis les principes de placement ajoutés par P16. Chacun a sa source, son relevé et une fiche.
10. P15 (critères du verdict, P5 compris, et comptage des 3 cycles), validé avant le lot de 2.5.
11. 2.5, 2.6, puis le verdict. Après le verdict : P10, et la levée de P4 et P19.
12. En continu, sans agent : P3, P18, P8.

Risque ajouté par cet ordre : les étapes 4 à 6 mettent trois tâches d'outillage devant l'axe.
- Signal : l'outillage s'allonge en sous-tâches, comme 2.2.
- Parade : chacun de ces outils a un seul critère, constatable par Raphaël. S'il n'est pas atteint après une reprise, l'axe démarre quand même, avec le match 42 comme seul témoin.
