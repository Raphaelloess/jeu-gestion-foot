# Tour 1 : toutes les positions

Board du 2026-12-10. Sujet : Que construire en premier : la boucle de saison en mode texte, ou un prototype du moteur de match ?

Chaque membre a répondu sans voir les autres. Rien n'est résumé ni adouci.

## Le Game Director (`chef-game-director`)

POSITION : B. Prototype du moteur d'abord (étapes 1 et 2), avec un visionneur 2D minimal ; boucle de saison ensuite.

POURQUOI :
1. La boucle, c'est préparer, regarder le match, comprendre. Sans moteur, la saison en texte est un tableur : le calcul rapide se calibre sur le moteur complet (chapitre 7), donc aucun choix tactique n'y a d'effet lisible.
2. La fantaisie promise aux passionnés : « mon réglage se voit sur le terrain ». C'est le seul test qui dit si le jeu est bon ; il départage aussi agents et plan de repli.
3. C partage l'attention de Raphaël, seul testeur, entre deux chantiers jugés à moitié.

RISQUE PRINCIPAL : le moteur sans fin. On polit des pastilles, rien ne se joue, et le « encore un match » reste longtemps non testé.

CONDITIONS : Raphaël lance un match entre deux équipes écrites à la main, le regarde, le rejoue à l'identique. Critère d'arrêt (seuils que je propose, à valider) : sur 10 matchs vus à l'aveugle, il reconnaît le plan de chaque équipe (bloc haut ou bas, jeu court ou long) au moins 8 fois ; les vérités tactiques applicables aux étapes 1 et 2 passent sur 1 000 matchs ; buts et tirs plausibles. Trois cycles de correction sans progrès sur ces mesures : plan de repli.

CE QUI ME FERAIT CHANGER D'AVIS : le CTO établit qu'un visionneur 2D n'est pas livrable à cette étape. Un moteur que Raphaël ne peut pas regarder ne se juge pas : je passerais à A.

CONFIANCE : moyenne

## Le CTO (`chef-cto`)

POSITION : B, précédé d'un socle mince : bibliothèque en ligne de commande, graine rejouable, journal d'événements, simulation en lot, affichage en pastilles.

POURQUOI :
1. Le calcul rapide de A repose sur une table calibrée sur le moteur complet (chapitre 7). Sans moteur, la boucle de saison tourne sur des résultats inventés : équilibrage à refaire.
2. Le choix agents ou repli fixe le journal d'événements, dont dépendent analyse, éditeur tactique et table. Il teste aussi l'hypothèse la plus fragile : équilibrer sans lire le code.
3. C ne gagne rien : la durée ne compte pas, le goulot est la vérification par Raphaël, que deux chantiers divisent.

RISQUE PRINCIPAL : rien de jouable pendant longtemps, et le moteur sans fin si le critère d'arrêt reste flou.

CONDITIONS :
- Plan technique et spécification des étapes 1 et 2 avant tout code ; seuils chiffrés fournis par Recherche football.
- Raphaël constate : un match rejoué à l'identique en pastilles ; un lot de 1 000 matchs comparé aux cibles (buts, tirs, passes réussies) ; une liste d'absurdités à cocher sur dix matchs.
- Critère remplaçant la date : la convergence. Un cycle = défauts relevés, correction, lot relancé. Si le nombre de critères en échec ne baisse pas pendant trois cycles consécutifs (chiffre que je propose), le repli s'applique.

CE QUI ME FERAIT CHANGER D'AVIS : Raphaël ne parvient pas à lancer et lire seul le socle : alors A d'abord, terrain plus simple pour éprouver la chaîne.

CONFIANCE : moyenne

## Le Head of Common Sense (`chef-bon-sens`)

POSITION : B réduit : prototype du moteur d'abord (étapes 1 et 2), avec afficheur à pastilles et banc de mesure. Boucle de saison ensuite.

POURQUOI :
1. C'est la seule inconnue qui peut faire tomber le projet. Ce prototype teste les deux hypothèses non vérifiées. A n'en teste qu'une.
2. A construit sur du provisoire : selon le chapitre 7, le calcul rapide vient d'une table calibrée sur le moteur complet. Sans moteur, c'est une formule inventée, à refaire.
3. C divise l'attention du seul vérificateur. Le goulot est Raphaël, pas le code.

RISQUE PRINCIPAL : le premier piège du doc. On s'enlise, rien de jouable, et « crédible » reste une impression.

CONDITIONS :
- Raphaël lance deux commandes : un match rejoué en pastilles ; 1 000 matchs avec un tableau vert ou rouge.
- Mesures limitées à ce que les étapes 1 et 2 produisent : réussite des passes, tirs, possession, duels. Pas les buts : le gardien n'arrive qu'à l'étape 7.
- Fourchettes fixées par la Recherche football avant le premier code.
- Critère d'arrêt : la convergence, par cycles « Raphaël constate, Claude corrige ». Deux cycles de suite sans test vert supplémentaire, ou des corrections qui cassent autant qu'elles réparent : plan de repli. Plafond : huit cycles (hypothèse à valider).

CE QUI ME FERAIT CHANGER D'AVIS : Raphaël, avec une fiche de dix points, n'arrive pas à juger dix matchs en pastilles en une séance. Alors le moteur à agents n'est pas vérifiable par lui : A, avec le plan de repli.

CONFIANCE : moyenne

## Le Directeur de production (`chef-production`)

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

## Le Directeur de la recherche football (`chef-recherche`)

POSITION : B, précédé d'une fiche de repères réels (courte mission Recherche), sans laquelle « crédible » ne veut rien dire.

POURQUOI :
1. Le doc juge les étapes 1 et 2 sur leur crédibilité, mais `recherche/` est vide : aucun repère sourcé n'existe. Mes ordres de grandeur (20 à 28 tirs par match, 75 à 90 % de passes réussies) viennent de ma mémoire, sans source lue : « à vérifier ».
2. En A, le calcul rapide n'a rien sur quoi se calibrer : le doc (chapitre 7) le tire du moteur complet. Vingt saisons d'histoire reposeraient sur une table provisoire, et mon équipe contrôlerait un monde appelé à changer.
3. Les étapes 1 et 2 produisent déjà des mesures comparables au réel : passes, tirs, duels, possession, avantage au meilleur effectif.

RISQUE PRINCIPAL : juger un moteur incomplet sur les chiffres du football complet. Sans gardien (étape 7) ni coups de pied arrêtés (étape 6), les buts par match seront faux. Et un moteur statistiquement juste peut rester laid à regarder.

CONDITIONS : le critère d'arrêt est un nombre de cycles de réglage, pas une date. Un cycle = un lot de 1 000 matchs et un rapport lisible par Raphaël. Si, après le nombre de cycles fixé d'avance par `design-equilibrage`, les indicateurs retenus (hors buts) restent hors des fourchettes de la fiche, le plan de repli s'applique.

CE QUI ME FERAIT CHANGER D'AVIS : si moins de cinq indicateurs réels sont mesurables sur un moteur limité aux étapes 1 et 2, le prototype est injugeable et A passe devant.

CONFIANCE : moyenne

## Le Directeur artistique (`chef-direction-artistique`)

POSITION : B, avec une visionneuse de diagnostic jetable : pastilles, ballon, lignes de bloc.

POURQUOI :
1. « Crédible » n'est pas défini dans le doc. Hypothèse : Raphaël en juge à l'œil. Le moteur est le seul chantier qui se vérifie par l'image ; la boucle en texte se vérifie sans rien dessiner.
2. Agents ou grille de zones ne donnent pas la même image : vingt-deux pastilles en mouvement continu, ou des séquences sur des zones. La vue du match, donc la capture de la page boutique, attend ce verdict.
3. Une version texte jouable invite à polir des tableaux dont les règles bougeront : mon angle mort.

RISQUE PRINCIPAL : la visionneuse devient par inertie l'apparence du jeu, et l'œil juge la fluidité du mouvement plutôt que la justesse du football.

CONDITIONS : visionneuse sans soin, équipes distinguées par forme et couleur, aucune mission Art avant le verdict. Critère d'arrêt, chiffres proposés : cinq cycles de correction au plus sur les étapes 1 et 2 ; puis, sur dix matchs à graine fixe, Raphaël reconnaît sans explication au moins huit comportements d'une liste de dix écrite à l'avance (le bloc coulisse vers le ballon), et les cibles statistiques du chapitre 7 sont tenues. Sinon, plan de repli.

CE QUI ME FERAIT CHANGER D'AVIS : un test à l'aveugle où Raphaël distingue moins de sept fois sur dix un moteur correct d'un moteur volontairement déréglé : l'œil ne serait pas un instrument fiable.

CONFIANCE : moyenne

## Le CMO (`chef-cmo`)

POSITION : B. Le prototype du moteur de match d'abord, avec un rendu minimal en pastilles pour que ça se voie.

POURQUOI :
1. L'accroche du jeu, c'est « la tactique que tu dessines, le moteur la joue vraiment ». Tant qu'on ignore si ce sera les vingt-deux agents ou le plan de repli, je ne peux écrire ni positionnement ni page boutique : la promesse change.
2. Une saison en texte ne se montre pas. Vingt-deux pastilles dont le bloc bouge quand on change un réglage, c'est la première image du journal de développement, à budget zéro.
3. Le public visé jugera d'abord le match (hypothèse : la veille n'est pas faite). La preuve doit donc arriver là en premier.

RISQUE PRINCIPAL : mon biais, je choisis ce qui brille. Deux étapes sur sept peuvent donner un match laid, immontrable, et pendant ce temps Raphaël n'a rien de jouable à faire tester.

CONDITIONS :
- Le prototype rejoue en pastilles un match à partir d'une graine (hypothèse : le doc ne dit pas que le prototype inclut un affichage).
- Critère qui remplace la date : un test à l'aveugle. Dix paires de matchs, même graine, un seul réglage changé (hauteur du bloc, compacité, jeu court ou long). Raphaël nomme le réglage dans 8 paires sur 10. Trois séries de corrections au plus ; sinon, plan de repli.
- Rien n'est publié sans Raphaël.

CE QUI ME FERAIT CHANGER D'AVIS : si le plan technique établit qu'aucun match regardable n'est possible avant l'étape 4 du moteur (pressing et transitions), B perd son avantage et je passe à A.

CONFIANCE : moyenne

## Le Moneymaker (`chef-moneymaker`)

POSITION : B. Le prototype du moteur de match d'abord (étapes 1 et 2), la boucle de saison ensuite.

POURQUOI :
1. C'est le match qui fait sortir la carte. La promesse vendue est « une tactique que le moteur exécute vraiment ». Une saison en texte ne donne ni capture ni vidéo, donc aucune liste de souhaits. Un match montrable tôt, c'est un compteur qui tourne pendant tout le développement.
2. Hypothèses à moi, rien n'est décidé : 25 € affichés, 15 € nets par vente. 250 € par mois, c'est 200 ventes à rattraper par année de travail. Autant savoir tout de suite quel moteur on vend, avant d'empiler le reste dessus.
3. Le calcul rapide se calibre sur le moteur complet (chapitre 7). Construit avant, il repose sur une table provisoire, invérifiable.

RISQUE PRINCIPAL : le piège numéro un du doc, le moteur sans fin, sans rien de jouable à côté.

CONDITIONS :
- À lancer par Raphaël : une commande qui joue 1 000 matchs et affiche un tableau (buts, tirs, passes), plus un match à regarder, même en schéma brut.
- Critère à la place de la date : cinq cycles de correction au plus par étape. Crédible = mesures dans les repères de la Recherche football, et deux réglages opposés donnent un écart visible, dans le sens attendu. Sinon, plan de repli.

CE QUI ME FERAIT CHANGER D'AVIS : la veille Marketing trouve des jeux de gestion sans vue de match vendus à plus de 10 000 exemplaires, à 20 € ou plus. Alors A.

CONFIANCE : moyenne

## Le Supporter (`chef-supporter`)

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

## Le Directeur des opérations (`chef-operations`)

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

## Le Strategic Foresight (`chef-vision-long-terme`)

POSITION : B, sur un socle minimal (simulation en ligne de commande, graine, rejeu identique, simulation en lot), avec deux effectifs écrits à la main.

POURQUOI :
1. À 3 ans, ce qui rend le jeu difficile à copier, c'est une tactique que le moteur exécute réellement. Agents ou repli par zones : deux jeux différents, et tout l'aval en dépend (éditeur tactique, vérités tactiques, analyse). C'est la porte à trancher d'abord.
2. Le calcul rapide est une table calibrée sur le moteur complet (chapitre 7). Avec A, la boucle de saison repose sur une table provisoire, à refaire : rien ne se cumule.
3. Le banc de simulation en lot prend de la valeur chaque année : il sert tous les systèmes suivants et les résultats publiés.

RISQUE PRINCIPAL : mon angle mort. Rien de jouable longtemps, et l'hypothèse « Claude code, Raphaël teste » est éprouvée sur la pièce la plus dure.

CONDITIONS : Raphaël lance une commande qui joue 1 000 matchs et rend un rapport face aux cibles (buts, tirs, passes réussies), puis regarde un match en pastilles avec une fiche de test. Critère remplaçant la date (seuils proposés) : cibles et vérités tactiques testables aux étapes 1-2 (liste fixée avant le premier code) atteintes ; trois cycles de réglage consécutifs sans test gagné : repli. Moins de 300 € par mois.

CE QUI ME FERAIT CHANGER D'AVIS : le plan technique prouve qu'agents et repli exposent la même interface (réglages en entrée, événements en sortie), donc que la boucle de saison ne serait jamais réécrite : alors C.

CONFIANCE : moyenne

## L'Avocat du diable (`chef-avocat-du-diable`)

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

