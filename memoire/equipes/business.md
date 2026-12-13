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
