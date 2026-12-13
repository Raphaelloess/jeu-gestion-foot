# chef-recherche (Tour 1, 2026-12-13)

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

# chef-recherche (Tour 2)

**DÉSACCORDS**

- **chef-bon-sens** : son préalable « corriger R58 d'abord » n'a plus d'objet. Les faits du CEO montrent que R58 est déjà fusionné, et que les passes au sol touchées au départ sont tombées à 4,4 %, dans la fourchette de 3 à 5 % qu'il fixait lui-même. Malgré cela, les ratés après interception restent à 43 %. Son propre critère désigne donc R59, et plus précisément le malus de −0,25. Je ne le suis pas non plus quand il veut des valeurs fixées par raisonnement alors qu'une source gratuite n'a pas encore été lue. C n'est acceptable qu'en attendant.
- **chef-avocat-du-diable** : il dit que « A, c'est C avec plus de chiffres ». C'est faux là où les données ouvertes donnent des taux par condition (pression, hauteur, longueur de passe). Reproduire un taux mesuré selon le contexte, c'est reproduire un comportement sourcé. Ce n'est pas régler un total jusqu'à ce qu'il ait l'air juste, donc la vérification n'est pas circulaire, à condition qu'aucun total ne serve de critère.
- **chef-game-director** : fixer « quatre causes au plus » avant d'avoir lu les données met la lisibilité avant le fait. L'orientation du corps ne figure pas dans les données d'événements ; les données 360 ne la donnent que partiellement, à vérifier. Son ampleur restera donc « sans source ». Ce sont les données qui diront quelles causes pèsent vraiment.

**CE QUE JE CONCÈDE**

- **chef-avocat-du-diable** : le contrôle ne cause que 13 % des pertes liées aux passes, sous son seuil de 30 %. Le gros des pertes vient des 454 passes interceptées ou contrées. Ma recherche doit donc porter d'abord là-dessus. Les mêmes données ouvertes devraient fournir les interceptions et les passes contrées par match, ainsi que l'issue des interceptions (ballon gardé ou reperdu), ce qui toucherait directement les 43 %. Tout cela est à vérifier. Je reprends aussi sa règle « aucun blanchiment » : chaque terme non mesuré reste marqué « sans source ».
- **chef-bon-sens** : il a raison de dire que le principe demande une source pour le comportement, pas pour chaque coefficient.
- **chef-cto** : le raté physique (ballon qui garde une part de sa vitesse dans sa direction) peut se coder tout de suite, sans attendre aucune source.
- **chef-game-director** : le hasard doit porter sur la précision du geste, et non sur un pile ou face.
- **chef-moneymaker** : vérifier les licences avant tout usage commercial est un préalable indispensable.

**POSITION FINALE**

Maintenue sur le fond : A, avec des ampleurs tirées des données ouvertes. Je la modifie sur l'ordre et la cible, à cause de l'argument des 13 % : l'interception et la reprise après contre passent avant la réception d'une passe.

**VOTE**

A, précédé d'un C provisoire, avec B uniquement en version gratuite. Ordre des étapes :

1. En parallèle :
   - la technique ventile les pertes de balle sur 3 graines, en séparant la reprise après une vraie interception de la reprise après une déviation ;
   - la technique code le raté physique ;
   - la Recherche lit les licences et les définitions de StatsBomb Open Data et du jeu de Pappalardo (2019).
2. C provisoire : les valeurs de R59 sont marquées « sans source » et le terme de −0,25 est signalé comme suspect. La révision est déclenchée par le retour des données de l'étape 3.
3. Un script de la technique compte les taux par condition, et la Recherche les relit. On compte d'abord les issues des interceptions et les passes contrées, puis les contrôles ratés à la réception.
4. R59 est réécrite cause par cause. Le sens de chaque cause vient du coaching. Son ampleur vient des données quand elles la mesurent, sinon elle est marquée « sans source ».
5. Raphaël lit un tableau qui met en face, pour chaque condition, les données réelles et le moteur.

B payant est rejeté. Seule exception : un extrait ponctuel à 50 € au plus, si les deux licences interdisent l'usage commercial.

Confiance : moyenne. Tout ce qui concerne le contenu et les licences des jeux de données ouverts vient de ma mémoire et n'a pas été lu.

Fichiers lus : /home/user/jeu-gestion-foot/memoire/seances/2026-12-13-board-controles-sans-source/fiche.md, /home/user/jeu-gestion-foot/memoire/seances/2026-12-13-board-controles-sans-source/tour-1-assemble.md. Mémoire utilisateur non utilisée.
