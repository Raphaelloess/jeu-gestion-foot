# chef-recherche, board du 2026-12-13 : méthode de l'étape 2

Réponses rendues par l'agent, recopiées par le CEO depuis tour-1-reponses.md et tour-2-reponses.md.

## Tour 1 : position, sans voir les autres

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

## Tour 2 : débat et étude des propositions

chef-recherche, tour 2

DÉSACCORDS :

1. Le retard de 0,6 s du marqueur : je suis en désaccord avec le CTO, Opérations, Moneymaker, Bon Sens et Supporter, qui le classent comme défaut de logique « à corriger en route ». Je suis plus nuancé avec le Game Director.
Il faut séparer deux choses que tout le monde confond.
- La durée, de 0,6 à 0,7 s. C'est une valeur chiffrée qui a une source : recherche/tactique/03-passes-coupees-en-route.md, § 2.1 et règle 1. La réaction est « probable » entre 0,6 et 0,75 s. Elle vient des modèles de contrôle du terrain (0,7 s) et d'une mesure en laboratoire (environ 0,65 s en réaction simple, 0,715 à 0,78 s en réaction à choix chez des défenseures). Un marqueur qui part 0,6 s après le départ du ballon est donc dans le réel. Raccourcir ce délai pour fermer les tirs, c'est rendre le défenseur surhumain pour masquer un placement absent. C'est exactement le mécanisme de 2.2e et de la passe de 1:27. Bon Sens donne d'ailleurs « le marqueur part 0,6 s après » comme exemple de défaut qui « se décrit sans chiffre ». C'est un chiffre. Ce n'est pas un total de match, mais c'est un paramètre, et il relève de la source, pas de l'œil.
- Le déclencheur, c'est-à-dire ce à quoi le marqueur réagit, et quand. Ça, c'est de la logique, et là je donne raison au CTO sur la méthode : le diagnostic sans code sur le match 42. La fiche 03 (règle 2) pose que la réaction commence à la frappe, pour tous. Or, d'après le suivi, 2.2h fait partir le receveur tout de suite (« il sait que la passe est pour lui »). Il a donc une réaction nulle, alors que la fiche 03 dit que la réduction pour anticipation est « sans source, à valider ». Deux cas sont possibles :
  a. le marqueur réagit au départ du receveur et non à la frappe, ce qui fait une latence en chaîne ;
  b. le marqueur réagit bien à la frappe, mais le receveur a reçu une avance que rien ne source.
  Dans les deux cas, le défaut est réel et il vient de 2.2h. Mais dans le cas b, ce n'est pas le marqueur qu'il faut corriger. Je n'ai pas lu le code : je ne sais pas lequel des deux cas est le bon.
Ma règle : si le déclencheur est faux, c'est un défaut de logique, corrigé en route par le CTO. Si on veut changer la valeur, il faut une source, et donc la Recherche avant le code. Le Game Director l'a presque formulé (« un défenseur qui ne réagit pas à une passe visible »), et sur ce point il a raison. Supporter parle d'un « bug d'une ligne » qui ferait passer en B : ce n'est pas exclu, mais seulement si la ligne en question est le déclencheur, pas la durée.

2. Le point d'arrêt après l'axe : je rejoins l'Avocat, le CMO et Opérations, contre ceux qui veulent enchaîner. Ce point d'arrêt doit être un contrôle de comportement, sans aucun seuil. Sur le match 42, Raphaël regarde si des défenseurs se tiennent dans le cône entre le tireur et les poteaux au moment des tirs, et s'ils se placent côté but avant la passe. Ça coûte un match regardé, pas un lot. Ma propre condition du tour 1 (« ce qui me ferait changer d'avis ») le suppose déjà : si des défenseurs sont dans le cône et que les buts restent absurdes, la cause est ailleurs (tir, gardien, ballon). Empiler 2.3 dessus serait aveugle. Je refuse qu'on fixe un nombre de buts à atteindre pour passer. Le seuil de « plus de 80 buts » de Vision long terme est un chiffre-cible déguisé.

3. La fiche commune 2.2g et 2.2h avant tout nouveau code (Production) : oui, et c'est encore plus vrai à la lumière du point 1. Le comportement du receveur introduit par 2.2h fait peut-être partie de la cause. Valider 2.2h sur le Mac avant de coder l'axe, c'est valider la base. Une précision : la condition ne bloque pas la mission de recherche sur l'axe, qui ne touche pas au code et peut partir tout de suite.

4. Qui trace la frontière entre logique et chiffré : je ne suis pas d'accord avec Moneymaker (« le CTO seul »). Le critère que tout le monde retient, « aucun vrai joueur ne ferait ça », est une affirmation sur le football, pas sur la technique. Le CTO ne peut pas la trancher seul, et la Recherche non plus. Ma proposition :
- Raphaël valide une fois la définition écrite.
- Le CTO l'applique au cas par cas.
- Quand le classement dépend de « est-ce que ça existe dans le réel », la Recherche donne la référence ou dit « inconnu ».
- Dans le doute, ça part en 2.6, comme le propose Opérations.

CE QUE JE CONCÈDE :
- Le CTO et le Game Director ont raison : le retard du marqueur doit être diagnostiqué avant l'axe. Le laisser hors du diagnostic au nom de la source serait une erreur. Ma condition du tour 1 (« ne pas toucher sans source ») était trop large : elle protégeait la valeur, et elle doit laisser ouverte la question du déclencheur.
- Mon estimation de coût du tour 1 était fausse d'un facteur 10. J'avais pris « 1 300 matchs en 1 h 45 », alors que le suivi dit 100 matchs en 1 h 45. Le petit lot de ma proposition P12 coûte donc 1 h 45, pas 8 minutes. Le relevé par principe doit s'appuyer sur le match 42 et une dizaine de graines fixes, et P14 (la vitesse du lot) devient une condition pour faire P12 à 100 matchs.
- L'Avocat a raison : avec A, la dette se concentre dans la fenêtre des 3 cycles. Mes mesures n'y répondent qu'en partie. Il faut aussi P15.

POSITION FINALE : A maintenue, et modifiée sur deux points.
(1) Le marqueur passe de « ne pas toucher » à « diagnostiquer le déclencheur, ne pas toucher la durée sans source ». C'est l'argument du CTO sur le diagnostic, combiné à l'asymétrie de 2.2h que je relève dans la fiche 03.
(2) J'ajoute un point d'arrêt de comportement après l'axe, pour l'argument de l'Avocat (objection 3).

VOTE : A, sous cette forme :
1. Fiche commune 2.2g et 2.2h sur le Mac.
2. Diagnostic du CTO sans code sur le match 42 : déclencheur du marqueur et avance du receveur. En parallèle, la mission de recherche « protéger l'axe », élargie à l'inventaire des principes (P16) et à l'écart de réaction entre receveur et marqueur.
3. Principe de l'axe codé avec sa source, et un défaut de déclencheur corrigé en route s'il est avéré.
4. Point d'arrêt de comportement sur le match 42, sans seuil.
5. 2.0b avant 2.3.
6. 2.3, 2.4, chacun suivi du relevé P12.
7. P15 écrit avant 2.6.

PROPOSITIONS :
- P1 : oui si chaque ligne dit aussi ce que fait le vrai joueur. Certaines « absurdités » existent dans le réel, comme une longue passe en retrait vers le gardien sous pression. La liste doit attraper l'impossible, pas le rare.
- P2 : oui. C'est le pendant visuel de P12. Les scènes doivent montrer le principe là où il agit dans le réel : centre, attaque dans l'axe, contre.
- P3 : oui. Ça ne coûte rien, et ce n'est pas mon angle.
- P4 : oui. Aucun effet sur la recherche, et le forfait va au moteur.
- P5 : oui si le critère est « un passionné comprend pourquoi le but est arrivé », et non « le match est spectaculaire ». Le vrai football est parfois terne : le moteur doit être lisible, pas être un spectacle.
- P6 : oui si P7 et P12 sont en place. Sans eux, une régression comme celle de 1:27 reste invisible plus longtemps.
- P7 : oui. Chaque scène porte le comportement réel attendu et sa source, sinon elle fige un bug comme référence.
- P8 : oui. La Recherche doit faire partie du comité restreint dès que la question touche au réalisme ou aux sources.
- P9 : oui, fortement. C'est la traduction exacte du principe de Raphaël, « un principe, une source, une règle ». La Recherche tient la colonne « source » et sa fiabilité : établi, probable ou inconnu.
- P10 : oui, au verdict ou à la première étape où le moteur lit des consignes. Le réel donne le sens des différences (hauteur du bloc → position des tirs, recherche/tactique/01 C3). Attention : en vrai, certaines différences sont minces, et le test doit le tolérer.
- P11 : oui. Le cône de tir, c'est exactement la mesure qui manque. C'est un outil de diagnostic, hors jeu, donc compatible avec l'absence de vérité affichée.
- P12 : oui. C'est ma proposition, corrigée : match 42 et une dizaine de graines fixes tant que P14 n'est pas fait. Chaque signal est noté avec sa fourchette réelle quand elle existe (52 à 68 % des tirs dans la surface, statistiques/01 C9), sinon « inconnu ». Jamais comme cible.
- P13 : oui si le coût tient. Avertissement : l'effet d'une règle mesuré avec et sans elle, sur une défense incomplète, n'est que son effet marginal du moment. Il changera quand les autres principes entreront.
- P14 : oui, avant 2.3. Un ralentissement d'un facteur 10 empêche de mesurer à 100 matchs, et donc de faire P12 correctement.
- P15 : oui. J'ajoute que chaque test de 2.6 doit être comparé à une fourchette sourcée, fixée avant le lot, et non à un chiffre inventé. Sinon les 3 cycles jugent contre du vide.
- P16 : oui. C'est ma proposition, avec Production. Ajouter à l'inventaire la question réaction et anticipation (receveur contre marqueur).
- P17 : oui. C'est ma proposition. À consulter d'abord dans recherche/index-recherches-web.md, à élargir au délai réel entre la course d'un attaquant et la réaction de son marqueur (aujourd'hui « non trouvé » dans la fiche 03), à lancer en parallèle de l'axe. Ça ne bloque pas le code, mais il le faut avant 2.5.
- P18 : oui. Rien à objecter. Ça aidera aussi à chiffrer le coût des missions de recherche.
- P19 : oui si c'est après le verdict, et avec contrôle par business-droits. Les fiches de recherche contiennent de vrais noms, et aucun ne doit passer dans un texte de vitrine.

Sources lues pour ce tour : fiche.md ; tour-1-reponses.md en entier ; recherche/tactique/03-passes-coupees-en-route.md (§ 2.1 et règles 1, 2, 6, par recherche ciblée) ; memoire/suivi-des-etapes.md (lignes 49 et 114). Je n'ai lu ni le code ni le match 42. Que 2.2h donne au receveur une réaction nulle, je le déduis du libellé du suivi, et c'est à confirmer par le CTO.
