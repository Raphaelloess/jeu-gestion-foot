# Équipe Business

Dirigée par `chef-moneymaker`. Tout ce que ses agents ont dit, mot pour mot, séance après séance. Ce fichier est fabriqué à partir de `memoire/seances/` : on ne le modifie pas à la main.

## 2026-12-10 : que construire en premier

### Le Moneymaker (`chef-moneymaker`)

### Tour 1 : position, sans voir les autres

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

### Tour 2 : le débat, après lecture des autres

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

## 2026-12-13 : board controles sans source

### chef-moneymaker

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

### chef-moneymaker (Tour 2)

DÉSACCORDS :
- **chef-bon-sens** : sa condition préalable, « corriger R58 d'abord », est déjà remplie. Les faits du CEO montrent que les 43 % sont mesurés **après** R58 et 2.2d. Les passes touchées dans les 0,4 s sont à 9,9 %, et les contrôles après interception restent à 43 %. C'est au-dessus du seuil de 30 % qu'il avait lui-même fixé : selon sa propre règle, il doit passer à C puis à A. Attendre encore une remesure ne débloque rien.
- **chef-avocat-du-diable** : il a raison de dire que la réception ratée ne pèse que 13 % des pertes. Mais il a tort de conclure que « A corrige la mauvaise pièce ». Les 530 reprises après un contre, ratées à 43 % à cause du malus de −0,25, produisent le jeu de flipper que l'acheteur voit et qu'il sanctionne dans ses évaluations. Ce malus appartient à R59. Il faut donc bien toucher au contrôle, même si ce n'est pas le seul chantier.
- **chef-recherche** : il exige environ 1 000 « Miscontrol » par condition avant d'abandonner les données ouvertes. Ce seuil est trop strict. Quelques centaines suffisent pour donner le sens d'un effet et un ordre de grandeur, ce qui est tout ce qu'on demande à un repère. Et le raté physique (ballon lourd qui part dans l'axe) n'a pas à attendre le comptage : ce comportement est déjà sourcé par le coaching (D3, D10).

CE QUE JE CONCÈDE :
- L'avocat a raison sur la circularité. On ne règle pas les coefficients sur un total. Le critère d'acceptation porte sur le sens des effets (plus rapide, plus haut, plus pressé : plus de ratés).
- La Recherche a raison sur les définitions. Notre « raté à 2 m » n'est pas un « miscontrol » au sens des fournisseurs, qui suppose une perte de balle. Il faut aligner les deux avant toute comparaison.
- Le bon-sens a raison sur la lecture du principe. La source porte sur le comportement ; les valeurs de coefficient issues d'un raisonnement sont acceptables si elles sont signalées.
- Le game-director a raison de limiter le modèle à 4 causes, toutes visibles en 2D.

POSITION FINALE : maintenue sur le fond, corrigée sur un mot. Ce que j'appelais « B gratuite » n'est pas B : c'est A appuyé sur des données ouvertes. B payant est rejeté. La seule exception reste un article unique à 50 € au plus, avec usage commercial autorisé, et seulement avec l'accord de Raphaël. Ce qui change, à cause de la ventilation du CEO : 87 % des pertes viennent des interceptions et des contres (454), pas du contrôle. C'est le premier levier pour les évaluations, et il demande sa propre fiche. Ce comité ne doit pas le régler en passant.

VOTE : **A, avec les valeurs de C signalées le temps du chantier, et les données ouvertes à 0 €.** Ordre :
1. En parallèle, sans dépense :
   - la Recherche vérifie la licence et le contenu de StatsBomb Open Data et du jeu Wyscout de Pappalardo (usage commercial, obligation de mention, présence des événements de contrôle raté) ;
   - la technique remplace le raté au hasard par une touche lourde qui garde une partie de la vitesse du ballon et part dans sa direction.
2. Les valeurs de R59 sont marquées « raisonnement, sans source ». Le compteur sépare les déviations des vraies réceptions après un contre.
3. Un script compte les contrôles ratés par condition dans les données ouvertes. On réécrit ensuite R59 avec 4 causes au plus.
4. Test pour Raphaël : un banc qui joue la même passe 1 000 fois en faisant varier vitesse, hauteur, orientation et pression. Il vérifie que le taux de ratés monte avec chaque cause, et non qu'il atteint une valeur donnée.
5. Le CEO ouvre un comité séparé sur les 454 interceptions et contres.

Coût mensuel : 0 €. Les prix et les licences cités viennent de ma mémoire, pas d'une lecture : ils sont à vérifier.

Fichiers lus : /home/user/jeu-gestion-foot/memoire/seances/2026-12-13-board-controles-sans-source/fiche.md et /home/user/jeu-gestion-foot/memoire/seances/2026-12-13-board-controles-sans-source/tour-1-assemble.md. Je n'ai pas utilisé la mémoire utilisateur.

## 2026-12-13 : board methode etape 2

### chef-moneymaker

### Tour 1 : position, sans voir les autres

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

### Tour 2 : débat et étude des propositions

MONEYMAKER, tour 2

DÉSACCORDS :

1. Retard de 0,6 s du marqueur. Je suis en désaccord avec moi-même au tour 1, et aussi avec le CTO, les Opérations et le Game Director quand ils le classent d'office comme défaut de logique. C'est la Recherche qui a l'argument décisif : la réaction retenue est de 0,7 s, donc un marqueur qui part 0,6 s après son joueur est dans le réel. Réduire ce délai, c'est acheter un défenseur surhumain pour masquer un principe absent. On paierait une tâche (130 000 à 330 000 tokens), puis une deuxième pour la défaire quand l'axe existera. Ma position : diagnostic sans code sur le match 42, comme le demande le CTO (quelques milliers de tokens). Si le défenseur ne réagit pas du tout à une passe visible (critère du Game Director), c'est un défaut de logique et on le corrige. S'il réagit en 0,6 à 0,7 s, on n'y touche pas : c'est le placement côté but qui compense.

2. Point d'arrêt après l'axe. Je donne raison à l'Avocat, au CMO et aux Opérations contre ceux qui veulent enchaîner sans contrôle. Le contrôle coûte presque rien : on regarde le match 42 et on vérifie que des défenseurs entrent dans le cône de tir. En face, coder 2.3a sur un axe qui ne marche pas, ce sont 130 000 à 330 000 tokens jetés, plus une fiche Mac invérifiable. Deux bornes, sinon on retombe dans C : le contrôle porte sur un comportement, pas sur un nombre de buts, et il est fait une seule fois. Si les défenseurs sont dans le cône, on passe à 2.3a, même à 30 buts (condition des Opérations).

3. Fiche commune 2.2g + 2.2h avant tout nouveau code (Production). D'accord pour le code : elle ne coûte aucun token, et construire sur deux tâches non validées expose à payer deux fois. Désaccord si Production en fait un blocage général : la recherche sur l'axe ne dépend pas de cette fiche et peut partir tout de suite. Sinon on paie de l'attente pour rien.

4. Qui trace la frontière entre défaut de logique et ajustement chiffré. Au tour 1, je voulais que le CTO tranche seul. Je me range à l'Avocat sur un point : la règle se valide une seule fois par Raphaël. Ensuite, c'est le CTO qui l'applique au cas par cas, sans repasser par Raphaël ni par une séance. En cas de doute, l'anomalie va en 2.6 (règle des Opérations). Pour la formulation, je prends celle de Bon Sens : un défaut de logique se décrit sans aucun chiffre de match. Une ligne, validée une fois, et on n'en reparle plus.

Erreur de fait chez Bon Sens et chez la Recherche : leur relevé de 100 matchs « en 8 minutes » est faux. D'après le suivi corrigé par le CTO, un lot de 100 matchs prend 1 h 45. Un relevé par principe coûte donc une demi-journée de machine, pas 8 minutes. C'est ce qui fait passer P14 en tête.

CE QUE JE CONCÈDE :
- La Recherche a raison sur le 0,6 s : le corriger serait payer pour un faux remède.
- L'Avocat a raison : A sans point d'arrêt reporte le risque sur 2.6, là où le compteur des 3 cycles tourne. Un repli par zones déclenché par une erreur de méthode tuerait le pilier qui fait vendre.
- L'Avocat a aussi raison sur le fond : « ça s'éternise » n'est pas un problème de durée. Le vrai coût, ce sont les tokens et l'attention de Raphaël.

POSITION FINALE : A, modifiée sur deux points. (1) Le 0,6 s n'est plus corrigé d'office : on le diagnostique sans code, à cause de l'argument de la Recherche (0,7 s, c'est le réel). (2) J'ajoute un point d'arrêt unique après l'axe, à cause de l'argument de l'Avocat (sinon le risque est concentré en 2.6).

VOTE : A, sous cette forme :
1. En parallèle : la fiche Mac 2.2g + 2.2h, la recherche sur l'axe, et le diagnostic sans code du 0,6 s.
2. Raphaël valide la règle d'une ligne sur la frontière.
3. Code de l'axe.
4. Un seul contrôle du comportement sur le match 42.
5. 2.3a, quel que soit le nombre de buts, puis 2.3c, 2.4, 2.5 et 2.6.

PROPOSITIONS :
- P1 : oui. Une page écrite une fois et 2 à 3 minutes par fiche, sans tâche de code. À fusionner avec la planche de la Direction artistique : une seule page.
- P2 : oui pour le match témoin fixe et ses 2 ou 3 séquences (graine fixée une fois, aucun code). Non pour l'extraction automatique tant qu'elle reste une tâche à part ; oui si elle entre dans la tâche d'outillage commune (voir P12).
- P3 : oui. Coût nul, et c'est la matière du devlog et des captures de la page boutique, impossible à recréer après coup.
- P4 : oui. Zéro token dépensé sur une accroche qui pourrait changer avec le verdict.
- P5 : oui (c'est ma proposition). Une question de plus dans la fiche du verdict ; ce clip de 30 s est le premier outil pour collecter des listes de souhaits.
- P6 : oui. Moins de fiches, donc moins d'attention de Raphaël consommée, sans coût en tokens. Le risque de régression est couvert par P7 et P12.
- P7 : oui si elle fusionne avec P12 et l'extraction de P2 en une seule tâche d'outillage, à environ 200 000 à 300 000 tokens au lieu de trois tâches (600 000 à 900 000). Les scènes suivantes, une par constat, coûtent peu.
- P8 : oui. Ce board coûte environ 1 million de tokens, soit 3 à 7 tâches. Un comité de 3 ou 4 chefs fait l'économie d'environ 600 000 tokens à chaque fois. On réserve le board complet au verdict.
- P9 : oui si c'est le même fichier que l'inventaire de P16 (une colonne « scène » et une colonne « tâche » en plus), tenu par le CEO pour quelques milliers de tokens par tâche. Non comme mission séparée pour reconstituer l'historique.
- P10 : oui au verdict, et seulement si le moteur lit déjà les réglages tactiques. Il prouve le pilier vendeur pour deux matchs et une fiche. Non maintenant.
- P11 : non maintenant (130 000 à 200 000 tokens). Le relevé de P12 et le contrôle du point d'arrêt répondent à la même question moins cher. Oui si, après le code de l'axe, le cône reste vide et qu'il faut le voir pour comprendre pourquoi.
- P12 : oui, dans la tâche d'outillage commune. Le relevé se fait sur le match 42 et une poignée de graines fixes, pas sur un lot de 100 tant que P14 n'est pas réglée (1 h 45 par lot). Les chiffres sont notés, jamais visés.
- P13 : non. Ajouter un interrupteur dans chaque tâche suivante coûte quelque chose à chaque fois. Comparer avant et après chaque fusion avec P12, sur les mêmes graines, donne la même attribution gratuitement.
- P14 : oui, en priorité, avant 2.3. Le lot est 10 fois plus lent qu'avant, et 2.5 et 2.6 reposent entièrement sur lui ; sans correction, chaque cycle de 2.6 coûte une demi-journée. Critère : comportement identique avant et après sur les mêmes graines.
- P15 : oui. Une note du CTO validée par Raphaël, quelques milliers de tokens, et elle protège le verdict, la décision qui fixe tout ce qu'on vendra.
- P16 : oui. Environ 50 000 tokens, et la liste devient finie, ce qui rend le reste de l'étape chiffrable. Les principes de placement (couverture, cadrage) se greffent sur la recherche de l'axe déjà prévue, pas sur une mission nouvelle.
- P17 : oui si elle est ajoutée à la recherche sur l'axe déjà prête, plafonnée à environ 50 000 à 100 000 tokens, et après lecture de `recherche/index-recherches-web.md`. Non comme mission séparée à 150 000 à 250 000 tokens maintenant : ce chiffre n'est utile qu'en 2.5 et 2.6.
- P18 : oui (c'est ma proposition). Une colonne remplie par le CEO, zéro euro. Sans elle, impossible de dire combien de tâches tient un mois de forfait, ni de comparer A et C après coup.
- P19 : oui (c'est ma proposition). Rien n'est engagé avant le verdict. Après un verdict « 22 agents », chaque mois de page en ligne ajoute 200 à 500 listes de souhaits (hypothèse grossière, niche sans publicité), soit environ 20 à 100 ventes de plus au lancement. Les frais d'inscription (environ 100 dollars) ne sont engagés que par Raphaël.

Économie de ce tour : en regroupant P2, P7 et P12 en une seule tâche, en greffant P16 et P17 sur la recherche existante, et en écartant P11 et P13 maintenant, on dépense environ 0,4 à 0,6 million de tokens au lieu d'environ 1,5 à 2 millions si chaque proposition retenue devient sa propre tâche.
