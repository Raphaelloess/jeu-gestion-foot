# Tour 1 assemblé (2026-12-13) et faits ajoutés par le CEO

## Faits ajoutés par le CEO entre les deux tours (vérifiés sur le match de la graine 42, version actuelle de main)
- La correction du « joueur surpris » (R58, rayon 0,4 m) et « un seul défenseur au ballon » (2.2d) sont **déjà codées et fusionnées dans main** : les 43 % et les 530 contrôles après interception sont mesurés **après** ces corrections. Sur 1 300 matchs, les passes touchées dans les 0,4 s sont passées de 42 % à 9,9 % (sol 4,4 %, lobées 27,5 %).
- Ventilation des 1 307 passes du match 42 : 837 reçues par un coéquipier (813 par le receveur visé, 24 par un autre) ; 263 interceptées et 191 contrées (454 au total), dont 133 touchées dans les 0,4 s (10 % des passes) et 321 plus tard, en route ; 15 sorties ; 1 sans suite.
- 73 réceptions ratées : elles sont comptées parmi les passes « reçues » (le coéquipier a touché le ballon, puis l'a raté). Les pertes de balle liées aux passes sont donc environ 470 (non reçues) + 73 (reçues puis ratées) = 543, dont **13 % seulement viennent d'un contrôle raté du receveur**. Les 848 réceptions contre 837 passes reçues : d'autres réceptions suivent des remises en jeu ou des dégagements.
- Les 530 « contrôles après interception » incluent les reprises du ballon par un joueur après un contre ou une interception de l'adversaire (le ballon vient d'un adversaire : malus de 0,25).


## chef-recherche

POSITION : A, avec des ordres de grandeur tirés de données ouvertes gratuites (non lues à ce jour). B est rejetée tant que ces données n'ont pas été exploitées. C ne sert que de valeur d'attente, marquée « sans source », le temps du calcul.

POURQUOI :
1. **Les sources qualitatives donnent le sens de chaque cause, jamais son poids.** Les manuels de coaching et la fiche tactique 02 (D3, D7, D10) le disent de façon cohérente : un ballon rapide, un ballon aérien, un receveur mal orienté ou sous pression rendent le contrôle plus difficile, et un contrôle orienté sort du pressing. Les travaux de biomécanique sur l'amorti et la réception existent, mais à ma connaissance ce sont surtout des études en laboratoire ou sur des jeunes (à vérifier). Ils confirment ces sens sans donner de coefficient transposable au match d'élite. Ma réponse à « une option A sourcée cause par cause ? » est donc : oui pour le sens, non pour l'ampleur. Présenter −0,02 par m/s comme « sourcé biomécanique » serait une fausse source.
2. **Il existe une source ouverte jamais lue qui mesure ce qui nous manque.** L'index des recherches web ne la mentionne pas. Toutes les références ci-dessous viennent de ma mémoire et restent à vérifier :
   - les données ouvertes de StatsBomb (gratuites, sur GitHub) contiennent les événements « Miscontrol » et « Ball Receipt » avec leur issue, l'indicateur « sous pression », la hauteur et la longueur de la passe, et pour certaines compétitions les positions de tous les joueurs à chaque événement (« 360 ») ;
   - le jeu de données public de Wyscout (Pappalardo et collègues, Scientific Data, 2019, environ 1 900 matchs) ;
   - les données de suivi d'exemple de Metrica et de SkillCorner, et le jeu ouvert de la DFL (Bassek et collègues), qui permettent d'estimer la vitesse du ballon à la réception.

   Avec ces données, on peut compter les contrôles ratés **selon la pression, la hauteur et la longueur de la passe**. C'est un comportement conditionnel, pas un taux global à viser : c'est exactement ce que demande le principe de Raphaël.
3. **La comparaison actuelle compare des choses différentes.** Dans le jeu, un « raté » est un ballon parti à 2 m, qui n'est pas forcément perdu. Chez les fournisseurs, un « miscontrol » est une perte de balle. Les « contrôles après interception », ratés à 43 % dans le match de la graine 42, n'ont pas d'équivalent direct : chez Opta, l'interception suppose une possession gagnée, la déviation est comptée à part. Avant tout chiffre, il faut aligner les définitions. Sinon, même une source payante ne servirait à rien.

RISQUE PRINCIPAL : un biais d'échantillon. Les données ouvertes de StatsBomb couvrent des sélections choisies (grands tournois, les matchs d'un seul joueur vedette, quelques saisons complètes, à vérifier), donc surtout de l'élite. Elles disent peu sur un championnat de bas niveau du monde généré. Deuxième risque : leur licence, qui exige au minimum de citer la source. Il faut vérifier qu'elle permet d'en tirer des repères pour un produit payant. Le chef-moneymaker et le chef-cto sont concernés.

CONDITIONS :
- La Recherche (`recherche-statistiques`) écrit la définition de la mesure : réception ratée = perte au premier contact, et les conditions retenues (pression oui ou non, passe au sol, basse ou haute, longueur). Elle vérifie aussi la licence et la couverture des données.
- Le comptage dans les fichiers JSON demande un petit script. La Recherche ne code pas : c'est à la technique de le faire, puis la Recherche relit les résultats.
- La formule de R59 est réécrite cause par cause. Chaque terme porte deux choses : son sens, sourcé par le coaching, et son ampleur, tirée des données ouvertes, ou à défaut marquée « sans source ».
- Ce que Raphaël peut vérifier lui-même : un tableau à deux colonnes, données réelles contre moteur, pour chaque condition (au sol sans pression, au sol sous pression, aérien…), produit par la fiche de test.

CE QUI ME FERAIT CHANGER D'AVIS : deux cas.
- Si l'examen montre que les données ouvertes ne permettent pas de relier une perte au contrôle à la passe reçue, ou qu'elles comptent moins d'environ 1 000 « Miscontrol » par condition, alors je passe à C durable.
- Si la licence interdit tout usage, même indirect, pour un produit commercial, alors B redevient à chiffrer, et uniquement pour un extrait ponctuel, pas pour un abonnement.

CONFIANCE : moyenne. Elle est forte sur l'existence de ces jeux de données et sur le problème de définitions. Elle est faible sur ce qu'ils contiennent exactement, car rien n'a encore été lu.

Fichiers consultés : /home/user/jeu-gestion-foot/memoire/seances/2026-12-13-board-controles-sans-source/fiche.md, /home/user/jeu-gestion-foot/recherche/statistiques/04-passes-controles-choix.md, /home/user/jeu-gestion-foot/recherche/index-recherches-web.md.

## chef-game-director

POSITION : A comme socle. Le hasard reste, mais seulement dans la précision du geste, pas comme pile ou face. Les coefficients encore sans source sont marqués comme en C. B n'est qu'une vérification après coup et ne bloque rien.

POURQUOI :
1. **Le tirage actuel ne se lit pas.** Dans le jeu, le joueur voit son milieu rater un contrôle et le ballon partir à 2 m dans une direction au hasard. Aucune cause n'apparaît à l'écran, il n'en tire rien et ne peut rien corriger. Le poids de la technique est trop faible : entre un joueur à 0,9 et un joueur à 0,5, l'écart n'est que de 8 points. Sur une saison, recruter un milieu technique ne change presque rien de visible. Ce choix devient du décor. Avec A, chaque raté a une cause qu'on voit : ballon trop rapide, reçu dos au jeu, adversaire collé, passe aérienne. Le joueur qui aime la tactique peut alors s'en servir. « Je relance court au sol, mes milieux reçoivent orientés, on ne perd plus le ballon à la relance » : voilà la conséquence lisible d'une consigne et d'un recrutement.
2. **Le raté doit raconter le football.** Les guides de coaching (fiche 02) décrivent un contrôle lourd qui part dans le sens de la course et déclenche le pressing adverse. Une direction tirée au hasard ne raconte rien. Un contrôle trop long vers l'avant, que l'adversaire vient chiper, donne au contraire une action qu'on revoit et qu'on raconte : « il a pressé sur la touche lourde ». Le hasard garde sa place, mais dans l'écart du geste (le ballon file un peu trop loin, un peu de côté), pas dans la question « réussi ou raté ». Cet écart grandit avec la difficulté et diminue avec la technique. On garde la surprise et l'imprévu, et on supprime l'arbitraire.
3. **Le ping-pong tue la lecture du match.** 43 % de contrôles ratés après une interception et 64 % de passes reçues : les possessions s'enchaînent comme au flipper, et ce chaos est exactement ce que Raphaël a vu. On ne peut lire aucune tactique dans un match où personne ne garde le ballon. Je suppose, sans l'avoir vérifié dans le code, que beaucoup de ces « interceptions » sont des déviations et non des réceptions. A oblige à les distinguer, alors qu'un tirage les met toutes dans la même formule.

RISQUE PRINCIPAL : un modèle trop clément ou trop déterministe. Si une même situation donne toujours le même résultat, le joueur trouve la consigne miracle (tout au sol, tout court), il ne rate plus rien et le match devient stérile. Autre risque : un modèle à six causes qui se croisent, aussi illisible qu'un dé.

CONDITIONS :
- Quatre causes au plus, et chacune doit se voir dans la vue 2D du match : vitesse, hauteur, orientation du corps, pression.
- Le raté prend une forme physique : touche longue dans l'axe de la course, avec une ampleur qui dépend de l'erreur, au lieu de 2 m au hasard.
- Une même passe difficile reçue par un joueur technique et par un joueur faible doit donner, sur une saison, une différence nette dans les pertes de balle.
- Des fiches de test que Raphaël regarde sur son Mac : la même passe à 10 puis à 20 m/s, reçue dos au jeu puis orienté, avec et sans adversaire au contact. Il doit voir le raté apparaître là où un entraîneur l'attendrait.
- Après le match, l'analyste peut dire « contrôle lourd sous pression », en interprétation et non en chiffre, pour respecter la règle « aucune vérité affichée ».

CE QUI ME FERAIT CHANGER D'AVIS : deux faits.
- Une source sérieuse qui montrerait que le taux de contrôle raté varie à peine avec la vitesse, la pression ou la hauteur, c'est-à-dire que c'est surtout du bruit. Le dé deviendrait alors le modèle fidèle.
- Ou bien, dans le test, si moins de 30 % des contrôles ratés sont attribuables à une cause visible quand on revoit l'action, A n'apporte rien de plus que C et je reviens à C, plus simple.

CONFIANCE : forte sur la direction (A, avec le hasard dans le geste). Moyenne sur le nombre de causes à modéliser.

Fichiers lus : /home/user/jeu-gestion-foot/memoire/seances/2026-12-13-board-controles-sans-source/fiche.md, recherches dans /home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md et /home/user/jeu-gestion-foot/recherche/statistiques/04-passes-controles-choix.md. Je n'ai rien tiré de la mémoire utilisateur.

## chef-cto

POSITION : A, avec ses valeurs prises dans des données d'événements gratuites (StatsBomb Open Data, jeu Wyscout publié par Pappalardo et al. en 2019). On ne paie aucun fournisseur. La formule actuelle (C) reste en service jusqu'au remplacement.

POURQUOI :
1. Le moteur connaît déjà l'essentiel. Dans `jeu/src/Match.Agents.Physique/LeBallonJoue.cs`, `Toucher` (lignes 799 à 874) dispose de la vitesse horizontale du ballon au contact, de sa hauteur, de sa direction (la trajectoire), de la course du receveur (Vx, Vy), de la pression (R35), de la qualité « controle », du destinataire visé ou non (`frappe.Vise`) et du joueur surpris (R58, `_controleRayonSurpris`). Il manque cinq choses :
   - l'orientation du corps : seule la course existe, donc à l'arrêt on ne sait pas où le joueur regarde ;
   - le temps de préparation entre le moment où il voit le ballon et le contact ;
   - la direction voulue pour un contrôle orienté, que la Décision doit choisir avant le contact ;
   - la surface de contact (pied, poitrine, tête), qu'on peut déduire de la hauteur ;
   - un raté physique : aujourd'hui le ballon est posé à l'arrêt à 2 m, dans une direction tirée au hasard (lignes 860 à 870). Un contrôle lourd devrait garder une partie de la vitesse du ballon et partir dans sa direction.
2. Une source chiffrée gratuite existe sans doute, et la Recherche peut la lire. StatsBomb Open Data (sur GitHub, en JSON) contient des événements « Miscontrol » et des réceptions marquées « Incomplete », avec la hauteur de passe, la pression (`under_pressure`) et parfois les positions de tous les joueurs (données 360). Le jeu Wyscout publié (licence CC BY 4.0) a une étiquette « missed ball ». Je cite ces contenus de mémoire, sans les avoir vérifiés dans cette séance. Si c'est confirmé, on compte des taux de contrôle raté par contexte (pression, hauteur, longueur de passe) sans dépenser un euro. Opta ou Wyscout en commercial coûtent plusieurs milliers d'euros par an : hors budget.
3. L'option A se teste cause par cause. Avec un tirage unique, un mauvais chiffre ne dit pas quelle cause est fausse.

RISQUE PRINCIPAL : l'orientation du corps est un état nouveau, que la Décision et la Physique liront toutes les deux. Toutes les situations de test et les empreintes des étapes 1 et 2 vont changer de résultat : il faudra les recalculer, et on risque de confondre une régression avec l'effet voulu. Second risque : le malus de −0,25 sur un ballon venu d'un adversaire produit 43 % de ratés après interception. En le remplaçant par des causes physiques, on déplace les pertes de balle, donc les buts.

CONDITIONS :
- Ordre de construction :
  1. La Recherche télécharge et compte les données ouvertes (taux par contexte), et vérifie la licence. On n'utilise que des taux agrégés, aucun nom.
  2. On remplace le raté au hasard par un ballon qui garde une part de sa vitesse dans sa direction : petit changement, sans dépendance.
  3. On ajoute l'orientation et le temps de préparation à l'état du match.
  4. On écrit la nouvelle formule, avec une spécification relue par `design-technique` avant le code.
  5. Un lot de matchs compare nos taux à ceux des données ouvertes.
- Vérification par Raphaël : un banc d'essai qui joue la même passe 1 000 fois, à 10, 15, 20 et 25 m/s, au sol puis en l'air, receveur de face puis de dos, avec et sans adversaire. Il lit un tableau et vérifie que le taux de raté monte avec chaque cause. Dans l'affichage 2D, un contrôle raté doit filer dans le sens du ballon, et non plus sauter n'importe où.
- Coût mensuel : 0 €.

CE QUI ME FERAIT CHANGER D'AVIS : si la Recherche constate que les données ouvertes n'ont pas l'événement de contrôle raté, ou en ont moins d'environ 500 sur l'ensemble des matchs (trop peu pour séparer pression et hauteur), ou si leur licence interdit l'usage dans un produit payant. Je passerais alors à A avec des valeurs signalées « sans source » (C), et l'option payante resterait écartée pour son coût.

CONFIANCE : moyenne. Forte sur l'inventaire du code, faible sur le contenu exact des jeux de données ouverts, à vérifier.

Fichiers lus : `memoire/seances/2026-12-13-board-controles-sans-source/fiche.md`, `jeu/src/Match.Agents.Physique/LeBallonJoue.cs`, `jeu/src/Match.Agents.Etat/EtatDuMatch.cs` (classe JoueurSurLeTerrain, sans champ d'orientation).

À noter pour la mémoire : StatsBomb Open Data et le jeu Wyscout de Pappalardo sont des pistes gratuites à faire vérifier par la Recherche. Elles viennent de mes connaissances générales, pas d'une recherche faite ou d'une source lue dans le dépôt.

## chef-moneymaker

POSITION : A, avec une option B gratuite (jeux de données ouverts) pour le contrôle de plausibilité, et C comme filet de secours temporaire. L'option B payante est rejetée.

POURQUOI :
1. **L'option B payante ne rentre pas dans le budget.** À partir du 22 décembre, l'abonnement Claude passe à 200 $, soit environ 185 €. Il reste donc entre 15 et 115 € par mois. Ce que je sais des prix, sans vérification web :
   - les flux commerciaux d'Opta (Stats Perform) et de StatsBomb : plusieurs milliers à plusieurs dizaines de milliers d'euros par an, sur devis ;
   - Wyscout : des centaines d'euros par an au minimum pour un compte individuel, et la licence vise l'analyse, pas l'intégration dans un produit ;
   - un article scientifique payant : 30 à 50 € pièce, souvent disponible gratuitement en prépublication ou sur demande à l'auteur.

   Le premier fournisseur coûterait de 6 à 100 mois de marge pour un seul taux. Le rapport coût/revenu est nul.
2. **La donnée gratuite existe probablement et elle est sans doute utilisable dans un jeu vendu.** Trois pistes :
   - les données ouvertes de StatsBomb (GitHub) contiennent des événements « Miscontrol » et des réceptions de balle ratées ;
   - le jeu de données Wyscout publié par Pappalardo et collègues (Scientific Data, 2019 ; environ 1 900 matchs de la saison 2017-18) serait sous licence CC BY 4.0, ce qui autorise l'usage commercial avec mention de la source ;
   - des données de suivi ouvertes existent aussi chez Metrica Sports et SkillCorner (quelques matchs seulement).

   Côté droit : un ratio agrégé qui sert à régler des paramètres internes, sans redistribuer la donne ni afficher de vrai nom, porte un risque faible. Mais ce sont les conditions d'utilisation qui tranchent, pas mon intuition. Coût : 0 €.
3. **La crédibilité du moteur se vend, mais par l'absence d'absurdités, pas par une source.** Aucun acheteur ne voit un taux de contrôle raté. Il voit 31 buts par match et des ballons perdus à la chaîne, puis il écrit une évaluation négative. Sur un jeu payant en accès anticipé, la part d'évaluations positives conditionne la visibilité sur la boutique, donc la conversion. Ce qui rapporte, c'est un match qui « se lit » juste. L'option A le produit, puisque les causes (pression, vitesse, orientation) se voient à l'écran. Ni l'option B payante ni l'option C ne le produisent mieux. Mettre les contrôles en attente d'une source payante bloque un défaut visible, pour rien.

RISQUE PRINCIPAL : les données ouvertes restent partielles (peu de matchs, des compétitions choisies, des définitions propres à chaque fournisseur). On compare alors le moteur à un chiffre fragile. Autre risque : une clause « non commerciale » cachée dans les conditions de StatsBomb, qui interdirait de s'en servir.

CONDITIONS :
- La Recherche lit les conditions exactes de StatsBomb Open Data et la licence figshare du jeu Wyscout de Pappalardo, et confirme ou infirme deux points : l'usage commercial et l'obligation de mention.
- Un sous-agent calcule le taux de pertes au contrôle par réception à partir de ces fichiers. C'est faisable sans payer ni créer de compte.
- Aucune dépense n'est engagée sans Raphaël. Si une licence l'exige, une ligne de mention des sources dans les crédits du jeu. Aucun nom réel dans le jeu.
- L'option C n'est utilisée que si les deux licences tombent, et elle est signalée « sans source ».

CE QUI ME FERAIT CHANGER D'AVIS : un accès qui donne ce taux pour moins de 50 € en un seul paiement, avec usage commercial autorisé (par exemple un article clé à 30–40 €, ou une licence individuelle mensuelle résiliable). Dans ce cas, un mois de marge pour clore la question est rentable. Inversement, si les deux jeux ouverts interdisent l'usage commercial, je bascule sur A + C seuls.

CONFIANCE : moyenne. Je suis sûr du rejet des flux commerciaux. Je ne suis pas sûr des licences ouvertes ni des prix, faute d'outil web.

Reste à vérifier : les tarifs actuels de Wyscout, StatsBomb et Opta ; les conditions de StatsBomb Open Data ; la licence et le contenu du jeu de Pappalardo (et notamment s'il distingue un contrôle raté) ; d'éventuelles prépublications gratuites sur la qualité du premier contrôle.

Fichiers lus : /home/user/jeu-gestion-foot/memoire/seances/2026-12-13-board-controles-sans-source/fiche.md et /home/user/jeu-gestion-foot/recherche/statistiques/04-passes-controles-choix.md. La mémoire de l'utilisateur n'a pas été utilisée.

## chef-bon-sens

POSITION : ni A, ni B, ni C tout de suite. D'abord corriger le défaut de contact déjà connu (R58, joueur surpris) et remesurer. Ensuite, C maintenant, A plus tard. B seulement en version gratuite.

POURQUOI :
1. **Le 43 % est un symptôme, pas la cause.** 530 contrôles « après interception » dans un seul match, c'est énorme : il n'y a que 1 307 passes. La spec le dit déjà sous R58 : 230 passes au sol sur 1 100 sont touchées par un presseur dans les 0,2 s, même dans son dos. Le repère réel est d'environ 3 % (R19). Le cas typique est chiffré (presseur de face à 0,77 m, ballon à 14,87 m/s) : p = 0,562, donc 44 % de ratés, exactement le taux observé. On mesure le contrôle de ballons que, dans le vrai football, personne n'aurait touchés. Si on règle R59 maintenant, on corrige le mauvais étage, ce qui est contraire au principe. Les 64 % de passes reçues viennent en partie de là aussi.
2. **Le principe, lu à la lettre, n'est pas tenable. Lu correctement, il l'est.** Il demande une source pour le *comportement* reproduit, pas pour chaque coefficient. Pour le contrôle, ce comportement est sourcé (coaching, D3 et D10 : contrôle lourd = pressing). Les valeurs (0,95, −0,25…) relèvent d'un raisonnement, comme les 0,4 m de `rayon_surpris`, déjà acceptés sur ce modèle. Il faut l'écrire noir sur blanc. Sinon, chaque paramètre sans source bloquera le moteur.
3. **La question oublie une piste évidente, gratuite.** StatsBomb publie des données ouvertes gratuites (dépôt public, sans compte), avec des événements « Miscontrol » et des réceptions marquées incomplètes. C'est un souvenir de ma part, pas une lecture : l'index des recherches n'en parle pas. Si c'est confirmé, on peut compter soi-même les contrôles ratés pour 100 réceptions sur quelques compétitions. Cela ferait de B une option à 0 €. Les licences pro d'Opta ou de Wyscout se négocient sur devis. Je n'ai pas leur prix, mais ce n'est pas un produit à 200 € par mois. B payant : non.

RISQUE PRINCIPAL : après la correction de R58, le taux de ratés reste haut et on a perdu une itération. C'est un risque réversible : la tâche 2.2 est déjà décidée, rien n'est jeté. Le risque inverse est pire : on baisse les malus de R59 pour masquer le défaut de contact, puis on les remonte quand R58 sera corrigé. Deux réglages faux empilés.

CONDITIONS :
- Ordre fixé : la tâche 2.2 (joueur surpris) est codée, puis le match 42 et un lot de matchs sont rejoués avant toute retouche de R59.
- Le compteur sépare les contrôles « après contact de départ » (moins de 0,4 s) des vraies interceptions, pour que Raphaël voie lui-même d'où viennent les ratés.
- Chaque valeur de R59 est marquée « raisonnement, sans source » dans la spec, avec la source qui permettrait de la revoir.
- La Recherche vérifie les données ouvertes de StatsBomb (existence, compétitions couvertes, événements disponibles). Elle compte les contrôles ratés pour 100 réceptions et range le résultat comme repère de plausibilité, pas comme cible.
- Plus tard, A remplace le tirage par des causes modélisées. C'est le bon objectif, mais pas le premier pas.
- Ce que Raphaël vérifie : avant et après R58, la part des passes touchées au départ (cible de signal : quelques %), puis le taux de contrôles ratés après interception sur la nouvelle base.

CE QUI ME FERAIT CHANGER D'AVIS : si, une fois R58 corrigé, les passes touchées au départ tombent vers 3 à 5 % et que les contrôles ratés après interception restent au-dessus de 30 %, R59 est vraiment en cause : je passe alors à C immédiatement, puis A. Et si les données ouvertes n'existent pas ou n'ont pas ces événements, B tombe entièrement.

CONFIANCE : forte sur le diagnostic (le chiffre 0,562 de la spec colle au 43 %), moyenne sur les données ouvertes (à vérifier).

Fichiers lus : /home/user/jeu-gestion-foot/memoire/seances/2026-12-13-board-controles-sans-source/fiche.md, /home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md (R58, R59, R60), /home/user/jeu-gestion-foot/recherche/statistiques/04-passes-controles-choix.md. À noter pour la mémoire : aucune mention des données ouvertes de StatsBomb dans /home/user/jeu-gestion-foot/recherche/ (vérifié par une recherche dans les fichiers, 2026-12-13).

## chef-avocat-du-diable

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
