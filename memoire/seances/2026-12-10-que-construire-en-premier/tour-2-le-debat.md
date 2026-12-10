# Tour 2 : le débat

Board du 2026-12-10. Sujet : Que construire en premier : la boucle de saison en mode texte, ou un prototype du moteur de match ?

Chaque membre a lu toutes les positions du tour 1, puis a répondu. Rien n'est résumé ni adouci. Les listes de fichiers lus sont omises.

## Le Game Director (`chef-game-director`)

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

## Le CTO (`chef-cto`)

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

## Le Head of Common Sense (`chef-bon-sens`)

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

## Le Directeur de production (`chef-production`)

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

## Le Directeur de la recherche football (`chef-recherche`)

DÉSACCORDS :
- `chef-cto`, `chef-production`, `chef-moneymaker`, `chef-vision-long-terme`, `chef-game-director` : buts parmi les cibles. Sans gardien (étape 7) ni coups de pied arrêtés (étape 6), ce chiffre ne se compare à aucun repère réel.
- `chef-avocat-du-diable` : un gardien provisoire n'y change rien. Et ses huit vérités à « seuils sourcés », je ne les promets pas : le réel donne le sens d'un effet, rarement son ampleur.
- `chef-cmo`, `chef-supporter` : l'œil seul ne suffit pas, une caricature réussit leur test.

CE QUE JE CONCÈDE : `chef-bon-sens` exclut les buts : juste. L'avocat : le risque loge aux étapes 4 et 5, réussir B ne valide pas le moteur. La stagnation (`chef-cto`) vaut mieux que mon seuil fixe, et le nombre de cycles revient au board, pas à `design-equilibrage`.

POSITION FINALE : B maintenue. Critère d'arrêt modifié par l'argument de stagnation.

VOTE : B. Avant tout code, fiche dans `recherche/` (vide ; mes chiffres restent « à vérifier ») : cinq indicateurs au moins mesurables aux étapes 1 et 2 (passes réussies, tirs, possession, duels, passes longues), avec fourchette et source lue ; vérités testables, sens attendu. Moins de cinq : A. Raphaël lance 1 000 matchs (tableau indicateur, fourchette, vert ou rouge) et rejoue un match en pastilles. Arrêt : trois cycles consécutifs sans ligne verte supplémentaire, plafond huit cycles (chiffres proposés) : repli.

## Le Directeur artistique (`chef-direction-artistique`)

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

## Le CMO (`chef-cmo`)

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

## Le Moneymaker (`chef-moneymaker`)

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

## Le Supporter (`chef-supporter`)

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

## Le Directeur des opérations (`chef-operations`)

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

## Le Strategic Foresight (`chef-vision-long-terme`)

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

## L'Avocat du diable (`chef-avocat-du-diable`)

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

