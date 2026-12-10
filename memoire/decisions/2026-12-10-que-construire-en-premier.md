# Board du 2026-12-10 : que construire en premier ?

Formation convoquée : **board complet** (les douze chefs), parce que l'ordre de construction engage toutes les équipes. Sans dossier préparatoire : les faits utiles sont dans le doc et la mémoire.

## La fiche

```
SUJET : Que construire en premier : la boucle de saison en mode texte, ou un prototype du moteur de match ?

POURQUOI MAINTENANT : l'organisation est en place et rien n'est encore construit. La première mission
Technique (le plan technique) et la première spécification dépendent de ce choix.

OPTIONS SUR LA TABLE :
  A. La boucle de saison d'abord : générateur de monde, calcul rapide des matchs, boucle de saison.
     Une première version jouable en texte. Le moteur de match vient ensuite.
  B. Le prototype du moteur de match d'abord : les deux premières étapes du moteur (placement par photos,
     passes et tirs, puis duels et défense), pour savoir tout de suite si le pilier central tient.
     La boucle de saison vient ensuite.
  C. Les deux en même temps, comme l'écrit le doc (chapitre 28).
  Les membres peuvent proposer une autre option.

FAITS ÉTABLIS :
  - Le doc (chapitre 28) prévoit : 1. générateur de monde, calcul rapide des matchs et boucle de saison,
    « une version jouable en texte au bout de quelques mois » ; 2. prototype du moteur de match « en
    parallèle, avec une date limite pour choisir entre les agents et le plan de repli ».
  - Le doc (chapitre 7) donne l'ordre de construction du moteur en sept étapes, et dit : si les deux
    premières (placement, passes et tirs ; duels et défense) « ne sont pas crédibles à la date limite
    fixée, le plan de repli s'applique : un moteur par séquences de possession sur une grille de zones,
    qui lit les mêmes réglages tactiques ».
  - Le doc (chapitre 7) dit que le calcul rapide des matchs repose sur « une table calibrée sur des
    milliers de matchs du moteur complet », recalculée à chaque modification du moteur.
  - Le doc nomme le moteur de match comme le chantier le plus lourd et comme le premier des trois pièges
    (« le moteur de match sans fin »).
  - Raphaël a décidé le 2026-12-10 que la durée de développement n'est pas un critère. La « date limite »
    du doc ne peut donc pas être une date : il faudrait un autre critère d'arrêt.
  - Aucune technologie n'est choisie. Le plan technique n'existe pas. Aucun code n'existe.
  - Deux hypothèses ne sont pas vérifiées (memoire/questions-ouvertes.md) : qu'un projet de cette taille
    peut être construit par Claude qui code et Raphaël qui teste ; qu'un moteur à vingt-deux agents peut
    être équilibré par quelqu'un qui ne lit pas le code.
  - Essai du 2026-12-10 : les sous-agents produisent bien un livrable ; dans le cloud, c'est le CEO qui
    les lance d'après le plan du chef.

CONTRAINTES CONNUES : Raphaël est seul, 5 à 7 heures par jour, ne code pas (Claude code, il teste et
décide). 200 à 300 euros par mois, tout compris. Tout livrable doit être vérifiable par lui. Règles fixes :
monde fictif, jeu solo payant sur ordinateur, le match produit le résultat, aucune vérité affichée.
La durée n'est pas un critère.

CONTEXTE DU JEU : memoire/contexte-jeu.md. Un jeu de gestion de club de foot bâti sur deux piliers : une
tactique profonde que le moteur exécute réellement, et un marché fondé sur l'information imparfaite.
Simulation dans une bibliothèque séparée de l'affichage, qui tourne seule en ligne de commande.

CE QUE LE BOARD DOIT RENDRE : un choix entre A, B, C ou une autre option, avec ce que Raphaël pourra
lancer et constater à la fin de cette première étape, et le critère qui remplace la « date limite » du doc.
```

## Tour 1 : positions séparées

Un fichier par membre dans `memoire/seances/2026-12-10-que-construire-en-premier/`.

Board du 2026-12-10. Sujet : Que construire en premier : la boucle de saison en mode texte, ou un prototype du moteur de match ?

Chaque membre a répondu sans voir les autres. Rien n'est résumé ni adouci.

### Le Game Director (`chef-game-director`)

POSITION : B. Prototype du moteur d'abord (étapes 1 et 2), avec un visionneur 2D minimal ; boucle de saison ensuite.

POURQUOI :
1. La boucle, c'est préparer, regarder le match, comprendre. Sans moteur, la saison en texte est un tableur : le calcul rapide se calibre sur le moteur complet (chapitre 7), donc aucun choix tactique n'y a d'effet lisible.
2. La fantaisie promise aux passionnés : « mon réglage se voit sur le terrain ». C'est le seul test qui dit si le jeu est bon ; il départage aussi agents et plan de repli.
3. C partage l'attention de Raphaël, seul testeur, entre deux chantiers jugés à moitié.

RISQUE PRINCIPAL : le moteur sans fin. On polit des pastilles, rien ne se joue, et le « encore un match » reste longtemps non testé.

CONDITIONS : Raphaël lance un match entre deux équipes écrites à la main, le regarde, le rejoue à l'identique. Critère d'arrêt (seuils que je propose, à valider) : sur 10 matchs vus à l'aveugle, il reconnaît le plan de chaque équipe (bloc haut ou bas, jeu court ou long) au moins 8 fois ; les vérités tactiques applicables aux étapes 1 et 2 passent sur 1 000 matchs ; buts et tirs plausibles. Trois cycles de correction sans progrès sur ces mesures : plan de repli.

CE QUI ME FERAIT CHANGER D'AVIS : le CTO établit qu'un visionneur 2D n'est pas livrable à cette étape. Un moteur que Raphaël ne peut pas regarder ne se juge pas : je passerais à A.

CONFIANCE : moyenne

### Le CTO (`chef-cto`)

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

### Le Head of Common Sense (`chef-bon-sens`)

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

### Le Directeur de production (`chef-production`)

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

### Le Directeur de la recherche football (`chef-recherche`)

POSITION : B, précédé d'une fiche de repères réels (courte mission Recherche), sans laquelle « crédible » ne veut rien dire.

POURQUOI :
1. Le doc juge les étapes 1 et 2 sur leur crédibilité, mais `recherche/` est vide : aucun repère sourcé n'existe. Mes ordres de grandeur (20 à 28 tirs par match, 75 à 90 % de passes réussies) viennent de ma mémoire, sans source lue : « à vérifier ».
2. En A, le calcul rapide n'a rien sur quoi se calibrer : le doc (chapitre 7) le tire du moteur complet. Vingt saisons d'histoire reposeraient sur une table provisoire, et mon équipe contrôlerait un monde appelé à changer.
3. Les étapes 1 et 2 produisent déjà des mesures comparables au réel : passes, tirs, duels, possession, avantage au meilleur effectif.

RISQUE PRINCIPAL : juger un moteur incomplet sur les chiffres du football complet. Sans gardien (étape 7) ni coups de pied arrêtés (étape 6), les buts par match seront faux. Et un moteur statistiquement juste peut rester laid à regarder.

CONDITIONS : le critère d'arrêt est un nombre de cycles de réglage, pas une date. Un cycle = un lot de 1 000 matchs et un rapport lisible par Raphaël. Si, après le nombre de cycles fixé d'avance par `design-equilibrage`, les indicateurs retenus (hors buts) restent hors des fourchettes de la fiche, le plan de repli s'applique.

CE QUI ME FERAIT CHANGER D'AVIS : si moins de cinq indicateurs réels sont mesurables sur un moteur limité aux étapes 1 et 2, le prototype est injugeable et A passe devant.

CONFIANCE : moyenne

### Le Directeur artistique (`chef-direction-artistique`)

POSITION : B, avec une visionneuse de diagnostic jetable : pastilles, ballon, lignes de bloc.

POURQUOI :
1. « Crédible » n'est pas défini dans le doc. Hypothèse : Raphaël en juge à l'œil. Le moteur est le seul chantier qui se vérifie par l'image ; la boucle en texte se vérifie sans rien dessiner.
2. Agents ou grille de zones ne donnent pas la même image : vingt-deux pastilles en mouvement continu, ou des séquences sur des zones. La vue du match, donc la capture de la page boutique, attend ce verdict.
3. Une version texte jouable invite à polir des tableaux dont les règles bougeront : mon angle mort.

RISQUE PRINCIPAL : la visionneuse devient par inertie l'apparence du jeu, et l'œil juge la fluidité du mouvement plutôt que la justesse du football.

CONDITIONS : visionneuse sans soin, équipes distinguées par forme et couleur, aucune mission Art avant le verdict. Critère d'arrêt, chiffres proposés : cinq cycles de correction au plus sur les étapes 1 et 2 ; puis, sur dix matchs à graine fixe, Raphaël reconnaît sans explication au moins huit comportements d'une liste de dix écrite à l'avance (le bloc coulisse vers le ballon), et les cibles statistiques du chapitre 7 sont tenues. Sinon, plan de repli.

CE QUI ME FERAIT CHANGER D'AVIS : un test à l'aveugle où Raphaël distingue moins de sept fois sur dix un moteur correct d'un moteur volontairement déréglé : l'œil ne serait pas un instrument fiable.

CONFIANCE : moyenne

### Le CMO (`chef-cmo`)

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

### Le Moneymaker (`chef-moneymaker`)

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

### Le Supporter (`chef-supporter`)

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

### Le Directeur des opérations (`chef-operations`)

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

### Le Strategic Foresight (`chef-vision-long-terme`)

POSITION : B, sur un socle minimal (simulation en ligne de commande, graine, rejeu identique, simulation en lot), avec deux effectifs écrits à la main.

POURQUOI :
1. À 3 ans, ce qui rend le jeu difficile à copier, c'est une tactique que le moteur exécute réellement. Agents ou repli par zones : deux jeux différents, et tout l'aval en dépend (éditeur tactique, vérités tactiques, analyse). C'est la porte à trancher d'abord.
2. Le calcul rapide est une table calibrée sur le moteur complet (chapitre 7). Avec A, la boucle de saison repose sur une table provisoire, à refaire : rien ne se cumule.
3. Le banc de simulation en lot prend de la valeur chaque année : il sert tous les systèmes suivants et les résultats publiés.

RISQUE PRINCIPAL : mon angle mort. Rien de jouable longtemps, et l'hypothèse « Claude code, Raphaël teste » est éprouvée sur la pièce la plus dure.

CONDITIONS : Raphaël lance une commande qui joue 1 000 matchs et rend un rapport face aux cibles (buts, tirs, passes réussies), puis regarde un match en pastilles avec une fiche de test. Critère remplaçant la date (seuils proposés) : cibles et vérités tactiques testables aux étapes 1-2 (liste fixée avant le premier code) atteintes ; trois cycles de réglage consécutifs sans test gagné : repli. Moins de 300 € par mois.

CE QUI ME FERAIT CHANGER D'AVIS : le plan technique prouve qu'agents et repli exposent la même interface (réglages en entrée, événements en sortie), donc que la boucle de saison ne serait jamais réécrite : alors C.

CONFIANCE : moyenne

### L'Avocat du diable (`chef-avocat-du-diable`)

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

## Tour 2 : le débat

Board du 2026-12-10. Sujet : Que construire en premier : la boucle de saison en mode texte, ou un prototype du moteur de match ?

Chaque membre a lu toutes les positions du tour 1, puis a répondu. Rien n'est résumé ni adouci. Les listes de fichiers lus sont omises.

### Le Game Director (`chef-game-director`)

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

### Le CTO (`chef-cto`)

DÉSACCORDS :
- `chef-avocat-du-diable`, argument 3 : B ne confond pas les deux hypothèses. Le socle (commande, graine, rejeu, lot) est livré avant le moteur et éprouve seul la méthode « Claude code, Raphaël teste ».
- `chef-production` : trois tours fixes arrêtent un moteur qui progresse encore. La stagnation mesure mieux.
- `chef-operations` : vingt-deux agents rejoués en texte sont illisibles. Les pastilles sont livrables : un simple lecteur du journal.
- `chef-cmo`, `chef-moneymaker` : pastilles de diagnostic, aucune image montrable aux étapes 1 et 2.

CE QUE JE CONCÈDE :
- Avocat du diable : le risque loge aux étapes 4 et 5 ; sans gardien provisoire, les tirs ne se jugent pas.
- `chef-bon-sens`, `chef-recherche` : les buts sortent des critères ; une correction qui casse autant qu'elle répare compte comme stagnation.

POSITION FINALE : B maintenu, modifié par l'avocat du diable : la règle de stagnation vaut à chaque étape du moteur (hors doc, à valider par Raphaël).

VOTE : B. Seuils proposés, à valider.
- Avant tout code : plan technique, spécification, repères Recherche, liste d'au moins 8 tests décidables aux étapes 1 et 2. Moins de 8 : retour au board.
- Socle : Raphaël lance seul trois commandes (match, rejeu en pastilles, lot de 1 000 en tableau vert ou rouge). Échec : A.
- Arrêt : 3 cycles consécutifs sans test vert supplémentaire, repli. Réussite : tous verts, et bloc haut ou bas reconnu à l'aveugle 8 fois sur 10.

### Le Head of Common Sense (`chef-bon-sens`)

DÉSACCORDS :
- CTO, Production, Moneymaker, Vision, Game Director, Supporter : vous mesurez buts ou scores. Le gardien arrive à l'étape 7. Faux d'avance.
- Game Director, Vision, Avocat du diable : « vérités applicables », « une au plus », « huit sur trente ». La liste des trente n'existe pas ; le doc en cite trois.
- Moneymaker, CMO : 25 €, 200 ventes, match montrable. Inventé. Deux étapes sur sept ne se montrent pas.
- Production : trois tours au total, sans base.

CE QUE JE CONCÈDE :
- Avocat du diable : B mêle deux hypothèses, et réussir les étapes 1 et 2 ne garantit pas le pressing.
- CMO : son test par paires, le seul test à l'œil décidable.
- Recherche : sous cinq indicateurs mesurables, le prototype est injugeable.
- Mon plafond de huit cycles : sans base.

POSITION FINALE : B maintenu, modifié par l'Avocat du diable : le socle se valide seul d'abord, ce qui isole la méthode ; le critère d'arrêt reste armé à chaque étape, jusqu'à la septième.

VOTE : B.
- Avant tout code : fiche de tests chiffrés décidables aux étapes 1 et 2, sans buts. Moins de cinq tests : A.
- Raphaël lance : le socle seul ; un match en pastilles ; 1 000 matchs, tableau vert ou rouge ; dix paires à l'aveugle, réglage nommé 8 fois.
- Arrêt : trois cycles consécutifs sans battre le record de tests verts, repli. Trois et non deux : le repli est quasi irréversible.

Hors format : vérifié dans le chapitre 7 : le gardien est à l'étape 7 de l'ordre de construction ; la section Validation annonce « une trentaine » de vérités tactiques mais n'en écrit que trois. Aucun autre chapitre du doc ne les liste. Tous les seuils de mon vote (cinq tests, 8 paires sur 10, trois cycles) sont des propositions, pas des faits du doc : à valider par Raphaël.

### Le Directeur de production (`chef-production`)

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

### Le Directeur de la recherche football (`chef-recherche`)

DÉSACCORDS :
- `chef-cto`, `chef-production`, `chef-moneymaker`, `chef-vision-long-terme`, `chef-game-director` : buts parmi les cibles. Sans gardien (étape 7) ni coups de pied arrêtés (étape 6), ce chiffre ne se compare à aucun repère réel.
- `chef-avocat-du-diable` : un gardien provisoire n'y change rien. Et ses huit vérités à « seuils sourcés », je ne les promets pas : le réel donne le sens d'un effet, rarement son ampleur.
- `chef-cmo`, `chef-supporter` : l'œil seul ne suffit pas, une caricature réussit leur test.

CE QUE JE CONCÈDE : `chef-bon-sens` exclut les buts : juste. L'avocat : le risque loge aux étapes 4 et 5, réussir B ne valide pas le moteur. La stagnation (`chef-cto`) vaut mieux que mon seuil fixe, et le nombre de cycles revient au board, pas à `design-equilibrage`.

POSITION FINALE : B maintenue. Critère d'arrêt modifié par l'argument de stagnation.

VOTE : B. Avant tout code, fiche dans `recherche/` (vide ; mes chiffres restent « à vérifier ») : cinq indicateurs au moins mesurables aux étapes 1 et 2 (passes réussies, tirs, possession, duels, passes longues), avec fourchette et source lue ; vérités testables, sens attendu. Moins de cinq : A. Raphaël lance 1 000 matchs (tableau indicateur, fourchette, vert ou rouge) et rejoue un match en pastilles. Arrêt : trois cycles consécutifs sans ligne verte supplémentaire, plafond huit cycles (chiffres proposés) : repli.

### Le Directeur artistique (`chef-direction-artistique`)

DÉSACCORDS :
- `chef-operations` : rejeu « en texte ». Hauteur, largeur, compacité d'un bloc sont des formes : illisibles en texte, donc invérifiables par Raphaël.
- `chef-supporter` : « ça ressemble à du foot ou pas ». Sans appels, pressing ni gardien, c'est non par construction. Il faut une question fermée.
- `chef-cmo`, `chef-moneymaker` : publier la visionneuse. Des pastilles de diagnostic ne disent pas de quel jeu il s'agit, et la première capture diffusée fixe l'apparence.
- `chef-avocat-du-diable` : « presque rien ». Il confond conséquences et placement : hauteur de ligne, compacité, coulissement se voient dès l'étape 1.

CE QUE JE CONCÈDE :
- Avocat du diable : gardien provisoire, et arrêt par stagnation plutôt que mon plafond de cinq cycles.
- `chef-bon-sens`, `chef-recherche` : pas de cible de buts aux étapes 1 et 2.
- `chef-cmo` : ses paires à réglage unique valent mieux que ma liste de dix comportements.

POSITION FINALE : B maintenue, critère modifié par ces trois arguments.

VOTE : B. Raphaël lance deux commandes : un match rejoué en pastilles (équipes distinguées par forme et couleur, lignes de bloc affichables) ; 1 000 matchs avec tableau réussi/raté. Mesures : dix paires, même graine, un réglage changé, nommé au moins huit fois ; indicateurs hors buts dans les fourchettes de la Recherche. Arrêt : trois cycles consécutifs sans test gagné supplémentaire (chiffre proposé) déclenchent le repli. Aucune mission Art, aucune capture publiée avant le verdict.

### Le CMO (`chef-cmo`)

DÉSACCORDS :
- `chef-moneymaker` : « un compteur de listes de souhaits qui tourne » dès le prototype, non. Deux étapes sur sept, sans appels ni pressing, c'est un match mort : le montrer aux passionnés grille la première impression. Je l'ai survendu aussi.
- `chef-operations` : un match rejoué « en texte » ne se juge pas à l'œil. Pastilles obligatoires.
- `chef-avocat-du-diable` : A isole la méthode, mais sur des résultats provisoires, et sans rien qui dise quelle promesse je vends.

CE QUE JE CONCÈDE :
- À l'Avocat du diable : mon test nommait des réglages peut-être indécidables aux étapes 1 et 2. La liste s'écrit avant le code. Gardien provisoire : oui, un match sans but ne se regarde pas.
- À `chef-direction-artistique` : visionneuse jetable, jamais l'image du jeu.
- À `chef-bon-sens` : pas de mesure sur les buts.

POSITION FINALE : B maintenue, modifiée sur deux points. Critère resserré (argument de l'Avocat du diable). Aucune image publique avant le verdict (arguments du Supporter et du Directeur artistique).

VOTE : B.
- Raphaël lance : un match rejoué par graine en pastilles ; 1 000 matchs avec tableau vert ou rouge, fourchettes de la Recherche.
- On mesure : dix paires de matchs, même graine, un réglage changé, pris dans la liste écrite avant le code. Raphaël le nomme 8 fois sur 10.
- Arrêt : trois cycles consécutifs sans test supplémentaire réussi, plan de repli. Chiffres proposés, à valider.

Hors format : le doc ne dit pas quels réglages sont décidables aux étapes 1 et 2 : c'est pourquoi la liste doit être écrite avant le code. Ma condition de changement d'avis du tour 1 (aucun match regardable avant l'étape 4) n'est ni établie ni écartée, le plan technique n'existant pas.

### Le Moneymaker (`chef-moneymaker`)

DÉSACCORDS :
- `chef-operations` : un match rejoué « en texte » ne suffit pas. Sans pastilles, Raphaël ne juge rien et je n'ai aucune image à montrer, donc aucune liste de souhaits.
- `chef-production`, `chef-bon-sens` : trois tours fixes ou deux cycles sans progrès déclenchent le repli trop vite. Mon hypothèse, non vérifiée : les vingt-deux agents justifient 25 € ; la grille de zones se vendra moins cher.
- `chef-avocat-du-diable` : A isole la méthode, mais sur une table provisoire, à refaire, qui ne vend rien.

CE QUE JE CONCÈDE :
- `chef-bon-sens`, `chef-recherche` : pas de buts dans les mesures, j'avais tort.
- `chef-avocat-du-diable` : réussir les étapes 1 et 2 ne prouve pas le pilier ; gardien provisoire nécessaire.
- `chef-cto` : la stagnation vaut mieux que mon plafond sec de cinq cycles.

POSITION FINALE : B maintenue. Critère modifié : stagnation (CTO), réappliquée aux étapes 3 à 5 (Avocat du diable).

VOTE : B. Raphaël lance deux commandes : 1 000 matchs avec tableau vert ou rouge (passes réussies, tirs, possession, duels ; fourchettes de la Recherche fixées avant le code) ; un match rejoué en pastilles, gardien provisoire. Test à l'aveugle : dix paires, un seul réglage changé, huit reconnus. Arrêt : trois cycles consécutifs sans test vert supplémentaire, ou huit cycles par étape : plan de repli. Coût de chaque cycle noté en euros. Seuils : mes propositions.

Hors format : ce qui n'est pas un fait du doc : le prix de 25 €, l'idée que le moteur de repli se vendrait moins cher, et tous les seuils (huit sur dix, trois cycles, huit cycles). Le prix reste une question ouverte. Le « gardien provisoire » ajoute un élément que le chapitre 7 place à l'étape 7 : à faire valider par Raphaël.

### Le Supporter (`chef-supporter`)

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

### Le Directeur des opérations (`chef-operations`)

DÉSACCORDS :
- `chef-avocat-du-diable` : A n'isole pas mieux la méthode : trois systèmes sur une table inventée. Le socle du CTO l'éprouve en une mission.
- `chef-moneymaker`, `chef-direction-artistique`, `chef-supporter` : cinq cycles sans coût mesuré par cycle, c'est un chèque en blanc.
- `chef-cto`, `chef-production`, `chef-vision-long-terme` : cibler les buts. Sans gardien (étape 7), ce seuil reste rouge et fausse le compteur.

CE QUE JE CONCÈDE :
- `chef-game-director`, `chef-bon-sens` : un rejeu en texte n'est pas jugeable par Raphaël. Pastilles jetables, par `tech-affichage-match`.
- Avocat du diable : un échec de B confondrait moteur et méthode ; sans plafond, rien ne déclenche le repli.
- `chef-recherche` : `recherche/` est vide ; pas de seuils sans sa fiche.

POSITION FINALE : B, modifiée : socle jugé à part pour tester la méthode (avocat du diable), pastilles, plafond de cycles (`chef-bon-sens`).

VOTE : B.
- Avant tout code : fiche Recherche, plan technique, `specs/equilibrage/seuils.md` sans buts, guide `ops-poste`.
- Étape 0 : Raphaël installe et lance seul le socle. Échec : on corrige la chaîne, pas le moteur.
- Deux commandes : match rejoué en pastilles ; 1 000 matchs, tableau vert ou rouge.
- Mesuré : tests verts et coût par cycle.
- Arrêt (chiffres à valider par Raphaël) : deux cycles consécutifs sans test vert supplémentaire, ou huit cycles : repli. Un mois au-dessus de 300 € : retour au board.

Hors format : les dossiers `recherche/`, `specs/` et `technique/` sont vides : les quatre documents préalables n'existent pas. Aucun skill ne contient de règle de stagnation ou de passage au repli. Si le board retient un critère d'arrêt, il faudra l'y inscrire (proposition Opérations, à appliquer par le CEO après accord de Raphaël).

### Le Strategic Foresight (`chef-vision-long-terme`)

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

### L'Avocat du diable (`chef-avocat-du-diable`)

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

## La synthèse du président de séance

État : **tranché par Raphaël le 2026-12-10.** Il a choisi B, avec le plan de repli après 3 cycles de correction consécutifs sans progrès. Le gardien provisoire est inclus (annoncé avec la décision, sans objection de sa part).

### 1. Décision recommandée

**Construire d'abord le prototype du moteur de match (option B), en série : les préalables, puis un socle, puis les étapes 1 et 2 du moteur. La boucle de saison vient après le verdict.**

- C'est le seul chantier qui tranche la bifurcation dont tout dépend : moteur à vingt-deux agents ou plan de repli par zones.
- Il éprouve les deux hypothèses les plus fragiles du projet (Claude code et Raphaël teste ; équilibrer sans lire le code), et il se juge à l'œil.
- Deux chantiers en même temps diviseraient l'attention du seul vérificateur, Raphaël.

À lire avec : l'argument le plus répété contre A (« le calcul rapide reposerait sur une table provisoire ») ne départage pas vraiment A et B, comme l'a relevé l'avocat du diable au tour 2 : la table se calibre sur le moteur complet, pas sur ses deux premières étapes. Personne n'a pu lui répondre, le tour 2 étant simultané. La recommandation tient sur les trois raisons ci-dessus, pas sur celle-là.

### 2. Le vote

| Membre | Vote | Argument clé | Confiance (tour 1) |
|---|---|---|---|
| `chef-game-director` | B | Sans moteur, la saison en texte est un tableur ; le jeu se juge sur « mon réglage se voit sur le terrain » | moyenne |
| `chef-cto` | B, après un socle mince | Le choix agents ou repli fixe le journal d'événements, dont dépend tout l'aval | moyenne |
| `chef-bon-sens` | B réduit | C'est la seule inconnue qui peut faire tomber le projet | moyenne |
| `chef-production` | B, en série | On tranche la bifurcation avant de construire derrière ; une seule file de validation | moyenne |
| `chef-recherche` | B, après une fiche de repères | Sans repères sourcés, « crédible » ne veut rien dire | moyenne |
| `chef-direction-artistique` | B, visionneuse jetable | Le moteur est le seul chantier qui se vérifie par l'image | moyenne |
| `chef-cmo` | B | La promesse à vendre dépend du moteur retenu | moyenne |
| `chef-moneymaker` | B | Savoir quel moteur on vend avant d'empiler le reste | moyenne |
| `chef-supporter` | B, si on peut regarder le match | Une tactique qu'on voit s'exécuter, c'est ce qui fait installer | moyenne |
| `chef-operations` | B seul, en séquence | Une seule chaîne à éprouver, aucun coût de mission mesuré | moyenne |
| `chef-vision-long-terme` | B, sur socle minimal | Le moteur à agents est l'actif difficile à copier | moyenne |
| `chef-avocat-du-diable` | ne vote pas | Attaque B : fausse assurance, étapes 1 et 2 trop peu mesurables | moyenne |

Onze voix sur onze pour B. Aucun tour 3 : le vote n'est pas partagé.

### 3. Ce sur quoi tout le monde s'accorde

- B, pas C : pas deux chantiers en même temps.
- Avant tout code : le plan technique, une fiche de repères de la Recherche football, et la liste des tests décidables aux étapes 1 et 2, écrite à l'avance.
- Un socle livré et validé seul avant le moteur : bibliothèque en ligne de commande, graine, rejeu à l'identique, journal d'événements, simulation en lot, affichage en pastilles. Il éprouve la méthode « Claude code, Raphaël teste » sans la mêler au moteur.
- Un affichage en pastilles, jetable, sans soin graphique. (Les Opérations demandaient du texte au tour 1 et se sont rangées aux pastilles.)
- **Pas de buts dans les cibles** des étapes 1 et 2 : le gardien n'arrive qu'à l'étape 7. On mesure passes réussies, tirs, possession, duels. Six membres avaient mis les buts au tour 1 ; tous ont concédé.
- Le critère qui remplace la « date limite » du doc est **la stagnation** : un nombre de cycles de correction consécutifs sans test vert supplémentaire déclenche le plan de repli. La règle reste armée à chaque étape du moteur, pas seulement aux deux premières.
- Réussir les étapes 1 et 2 ne prouve pas le pilier : le vrai risque d'équilibrage est aux étapes 4 et 5 (pressing, circuits).

### 4. Les désaccords qui restent

- **Deux ou trois cycles.** Trois cycles consécutifs sans progrès : Game Director, CTO, Bon Sens, Recherche, Direction artistique, CMO, Moneymaker, Supporter, Vision (« le repli est quasi irréversible »). Deux cycles : Production et Opérations.
- **Un plafond en plus de la stagnation.** Huit cycles au plus : Production, Opérations, Recherche, Moneymaker. Le Bon Sens a retiré son propre plafond de huit (« sans base »).
- **Le test à l'œil.** La majorité veut dix paires de matchs, même graine, un seul réglage changé, que Raphaël nomme huit fois sur dix. La Production le veut une seule fois, au verdict. La Recherche dit que l'œil seul ne suffit pas (« une caricature réussit ce test »). L'avocat du diable dit que reconnaître un bloc haut ou bas est trop facile.
- **Le gardien provisoire.** Demandé par l'avocat du diable, accepté par six membres. La Recherche dit qu'il ne rend pas les buts comparables au réel. Il n'est pas dans le doc à cette étape.
- **Le minimum de tests décidables.** Huit, sinon retour au board (CTO). Cinq, sinon option A (Bon Sens, Recherche).
- **Montrer le prototype.** Le Moneymaker veut une image pour ouvrir une liste de souhaits. CMO, Direction artistique, Vision et CTO : rien de public avant le verdict.

### 5. Objections de l'avocat du diable encore debout

1. « Peut tuer. Fausse assurance : le risque loge aux étapes 4 et 5. Test : critère de stagnation réappliqué à chaque étape, repli ouvert jusqu'à la 7. » Les membres l'ont accepté au tour 2 : l'objection tombe si la règle est bien inscrite ainsi.
2. « Peut tuer. Les étapes 1 et 2 mesurent trop peu : liste promise, pas écrite. Test : huit vérités tactiques décidables à l'étape 2, seuils sourcés. » **Toujours debout.** La liste n'existe pas ; le doc annonce une trentaine de vérités tactiques et n'en écrit que trois ; la Recherche prévient qu'elle pourra sourcer le sens d'un effet, rarement son ampleur.
3. « Fragilise. Deux hypothèses confondues. Test : la séance de dix matchs du Bon Sens, passée avant le premier cycle. » Le socle validé seul y répond en grande partie.
4. « Fragilise. Six membres gardent les buts comme cible. Test : gardien provisoire, ou buts retirés. » Tombée : les buts sont retirés.

Il a retiré lui-même : « rien ne déclenche le repli ».

### 6. Garde-fous

- Rien ne se code avant : `technique/plan-technique.md`, la fiche de repères dans `recherche/`, les seuils dans `specs/equilibrage/`, la spécification des étapes 1 et 2, un guide d'installation pour Raphaël.
- La liste des tests décidables aux étapes 1 et 2 est écrite **avant** le code. Si elle compte moins de cinq tests, le prototype est injugeable : retour au board.
- Le plan technique impose la même interface au moteur à agents et au plan de repli (réglages en entrée, événements en sortie), pour que la suite ne soit pas à réécrire.
- Le socle est validé seul par Raphaël. S'il n'arrive pas à le lancer, on corrige la chaîne, pas le moteur.
- Une correction qui casse autant qu'elle répare compte comme un cycle sans progrès.
- Le coût de chaque cycle est noté. Un mois au-dessus de 300 euros : retour au board.
- Aucune mission Art et aucune image publiée avant le verdict.

### 7. Prochaines actions

1. Raphaël tranche : B ou non, et les seuils (voir ci-dessous).
2. Trois missions préalables, dans cet ordre : plan technique (Technique), fiche de repères et liste des tests décidables (Recherche football, avec la Conception), guide d'installation (Opérations).
3. Mission Technique : le socle, que Raphaël lance seul.

### 8. Ce qui nous ferait revenir sur cette décision

- La liste des tests décidables aux étapes 1 et 2 compte moins de cinq tests.
- Raphaël n'arrive pas à lancer et à lire seul le socle.
- Le plan technique montre qu'aucun match regardable n'est possible avant l'étape 4 du moteur.
- Le plan technique prouve qu'agents et repli partagent exactement la même interface : la boucle de saison pourrait alors avancer en même temps (option C).

### Ce que Raphaël doit trancher

1. B, oui ou non.
2. Le critère d'arrêt : trois cycles consécutifs sans test vert supplémentaire (majorité), ou deux. Avec ou sans plafond de huit cycles.
3. Le gardien provisoire, absent du doc à cette étape : oui ou non.

Tous les seuils chiffrés (trois cycles, huit sur dix, cinq tests) sont des propositions du board, pas des faits du doc.
