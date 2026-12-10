# Le jeu de gestion de football parfait — document de conception

Dec 10, 2026 · @Raphaël

## 1. Vision et principes fondateurs

Le jeu parfait n'est pas un jeu sur le football : c'est une simulation complète du monde du football, où le joueur occupe un poste parmi des millions d'acteurs autonomes. Tout ce qui suit découle de dix lois de conception.

### Les dix lois

1. **Rien n'est scripté.** Aucun événement ne sort d'une table aléatoire. Une blessure, une offre, un conflit ou un limogeage résulte toujours d'états et de décisions d'agents simulés.
2. **Le match produit le résultat, jamais l'inverse.** Le moteur ne décide pas d'un score pour l'habiller ensuite. Chaque but naît d'une chaîne physique et décisionnelle complète.
3. **Aucune vérité n'est affichée.** Les attributs réels d'un joueur n'apparaissent nulle part. Le manager ne dispose que de ses yeux, de son staff et de ses données, chacun avec ses biais.
4. **Symétrie totale entre humain et IA.** Les managers contrôlés par l'ordinateur subissent les mêmes règles, la même information imparfaite et les mêmes contraintes budgétaires.
5. **Le hasard existe là où il existe vraiment.** Un rebond, une rafale, une déviation, un brin d'herbe. Jamais un jet de dés sur une issue.
6. **Tout est délégable, rien n'est supprimable.** Le joueur peut confier n'importe quelle tâche. La tâche continue d'exister et d'avoir des conséquences.
7. **Le temps est continu.** Le monde avance à la minute, pas au jour. Un joueur peut signer à 23 h 58 le dernier soir du mercato.
8. **La causalité est traçable.** Le moteur conserve un journal causal de chaque événement. Le manager n'y accède pas en carrière, mais un mode analyse le révèle après coup.
9. **Chaque être humain lié au football existe.** Joueurs, éducateurs, intendants, arbitres de district, journalistes locaux, abonnés : tous sont des individus persistants.
10. **Il n'y a pas de condition de victoire.** Maintenir un club de village pendant vingt ans est une carrière aussi légitime que gagner cinq Ligues des champions.

### Le critère de réussite : le test de Turing du football

Un analyste professionnel reçoit dix saisons complètes, cinq réelles et cinq simulées, anonymisées. Il a accès aux vidéos, aux données de tracking, aux comptes annuels, aux articles de presse et aux réseaux sociaux. S'il ne distingue pas le réel du simulé mieux qu'au hasard, le jeu est parfait.

Ce test impose une calibration statistique par compétition : distribution des scores, des xG, des cartons, des blessures par type, des montants de transferts, de la durée de vie des entraîneurs, des affluences. Il impose aussi une cohérence qualitative : les histoires produites doivent ressembler à celles que le football raconte.

### Ce que le jeu refuse

- Les « tactiques miracles » : aucune configuration ne bat le moteur, car le moteur n'a pas de règles de résolution, seulement de la physique et des décisions.
- Les notes globales : pas de « 87 de général ». Un joueur est un ensemble de capacités dépendant du contexte.
- Les raccourcis narratifs : pas de message « le vestiaire est mécontent ». Le manager le constate à des signes, ou ne le constate pas.

## 2. Le monde simulé

Le jeu simule la planète football entière, en pleine résolution, sans niveau de détail dégradé : chaque match joué quelque part dans le monde passe par le moteur complet.

### Périmètre

- **Toutes les fédérations** affiliées à la FIFA, plus les territoires non reconnus qui organisent un championnat.
- **Toutes les divisions**, de l'élite au dernier niveau de district, avec le football universitaire, scolaire, corporatif, vétéran et de rue.
- **Tous les clubs**, y compris ceux qui n'ont qu'une équipe de plus de 35 ans et un terrain municipal partagé.
- **Tous les pratiquants**, licenciés ou non. Un gamin qui joue au pied de son immeuble existe avant qu'un éducateur ne le remarque.

### Démographie : les joueurs naissent, ils ne sont pas générés

Il n'y a pas de « regens ». Une population mondiale simulée produit des naissances selon la natalité de chaque région. Chaque enfant reçoit un patrimoine génétique hérité de ses parents, un milieu social, un quartier, une école.

- La pratique dépend de la culture locale : place du football face au rugby, au cricket, au basket ou au baseball, qui évolue avec les résultats du pays.
- Un talent peut ne jamais être détecté, choisir un autre sport, arrêter à 15 ans pour ses études ou émigrer.
- Les vagues migratoires créent des diasporas, donc des binationaux, donc des batailles entre sélections.
- L'effet d'âge relatif, la densité d'éducateurs et la qualité des terrains de quartier façonnent chaque génération.

### Économie et géopolitique

- **Macroéconomie par pays** : PIB, inflation, taux de change, taux d'intérêt, fiscalité, pouvoir d'achat des supporters.
- **Marchés dérivés** : droits TV liés aux audiences réelles simulées, sponsoring lié à la santé des entreprises, billetterie liée à l'emploi local.
- **Chocs** : récession, pandémie, conflit armé, effondrement d'un diffuseur, bulle de transferts qui éclate.
- **Droit** : permis de travail, quotas, accords de libre circulation, décisions de justice qui redéfinissent le marché comme l'a fait l'arrêt Bosman.
- **Politique** : États qui investissent dans des clubs, sanctions internationales, boycotts, attribution contestée des grandes compétitions.

### Géographie et climat

- Chaque stade a des coordonnées, une altitude, une orientation par rapport au soleil et aux vents dominants.
- Un modèle météorologique mondial tourne en continu : pluie, gel, canicule, brouillard, qualité de l'air.
- Les déplacements sont réels : horaires de vol, bus, train, décalage horaire, retards, visas refusés.

### Cultures footballistiques

Chaque pays possède sa culture, qui n'est pas un réglage mais le produit de son histoire simulée : style de jeu dominant, méthodes de formation, patience des dirigeants, agressivité de la presse, tolérance arbitrale au contact, qualité des pelouses, rapport à l'argent et au pouvoir des supporters.

### Le temps long

Le monde évolue sans fin. Des clubs sont fondés, fusionnent, font faillite et renaissent en neuvième division. Des pays apparaissent ou disparaissent. Les lois du jeu changent. Après cent ans de partie, le football ne ressemble plus à celui du départ, et cette dérive est cohérente.

## 3. Le modèle du joueur

Un joueur est un être humain complet, décrit par plusieurs milliers de variables réparties en cinq couches : corps, technique, cognition, psychologie et vie. Aucune n'est visible telle quelle.

### Le corps

- **Morphologie** : taille, masse, longueur des segments, centre de gravité, envergure, taille des mains pour un gardien.
- **Physiologie** : composition des fibres musculaires, VO2max, seuil lactique, vitesse maximale, accélération sur 5, 10 et 30 mètres, capacité à répéter les sprints, vitesse de récupération.
- **Historique tissulaire** : chaque muscle, tendon, ligament et cartilage a un état, une charge cumulée et des cicatrices. Une cheville tordue à 14 ans reste une cheville fragile à 30.
- **Croissance** : pic pubertaire précoce ou tardif, poussées qui désorganisent la coordination, maturité biologique distincte de l'âge civil.
- **Vieillissement** : chaque qualité décline à son rythme. L'explosivité part avant l'endurance, qui part avant la lecture du jeu.

### La technique : un répertoire de gestes

Il n'existe pas d'attribut « passe ». Chaque geste est une distribution de résultats qui dépend de la surface de contact, du pied, de la vitesse de course, de la hauteur du ballon, de la pression adverse, de la fatigue et de l'état du terrain.

- Contrôles orientés, conduite, protection de balle, feintes apprises une à une.
- Passes courtes, longues, piquées, brossées, à une touche, dos au jeu.
- Frappes enroulées, tendues, flottantes, volées, tête piquée ou décroisée.
- Gestes défensifs : tacle debout, tacle glissé, cadrage, interception, duel aérien, jeu de corps.
- Gardien : prise de balle, plongeon par côté, sortie aérienne, un contre un, relance à la main et au pied.

### La cognition

- **Perception** : fréquence des prises d'information avant réception, largeur du champ visuel utile, lecture des trajectoires.
- **Décision** : vitesse, nombre d'options envisagées, goût du risque, capacité à tromper.
- **Mémoire tactique** : nombre de principes assimilables, vitesse d'apprentissage, rétention sous fatigue.
- **Concentration** : niveau de base et courbe de dégradation au fil du match et de la saison.

### La psychologie

- **Personnalité stable** : ambition, compétitivité, professionnalisme, loyauté, ego, tempérament, leadership, altruisme.
- **Motivations hiérarchisées** : titres, argent, temps de jeu, sélection, famille, ville, reconnaissance. Elles changent avec l'âge.
- **Confiance par domaine** : un attaquant peut douter devant le but tout en restant sûr de son jeu dos au but.
- **État émotionnel instantané** : colère après une faute non sifflée, peur après un choc, euphorie après un but.
- **Convictions** : foi et pratiques religieuses, engagement politique, valeurs personnelles qui influencent ses choix.

### La vie

- Famille, couple, enfants, amis d'enfance, entourage qui conseille bien ou mal.
- Langues parlées et vitesse d'apprentissage, mal du pays, adaptation à la nourriture et au climat.
- Hygiène de vie : sommeil, alimentation, sorties, écrans, addictions possibles.
- Finances personnelles : investissements, dettes, proches à charge, conseiller véreux.
- Projets hors terrain : études, entreprise, fondation, reconversion.
- Événements de vie : naissance, deuil, séparation, cambriolage, procès.

### Le potentiel n'est pas un nombre

Le potentiel est un éventail de trajectoires. La trajectoire réalisée dépend de l'entraînement reçu, du temps de jeu, des blessures, des entraîneurs croisés, de l'entourage et de la chance. Un même adolescent peut finir international ou éducateur de district.

### Les automatismes

Chaque paire de joueurs possède une mémoire commune, construite minute après minute. Deux coéquipiers de dix ans se trouvent les yeux fermés. Une recrue brillante peut rester étrangère au jeu de l'équipe pendant six mois.

## 4. Les autres acteurs humains

Toute personne qui touche au football est modélisée avec la même profondeur qu'un joueur : compétences, personnalité, ambitions, vie privée, carrière et réseau.

### Le staff technique

- Adjoints, entraîneurs des gardiens, des attaquants, des coups de pied arrêtés, des remises en jeu.
- Préparateurs physiques, analystes vidéo, analystes data, responsables de la méthodologie.
- Chacun a sa philosophie de jeu, sa pédagogie, ses joueurs préférés et son ambition. Un adjoint peut convoiter le poste du manager et le faire savoir au président.

### Le staff médical et de performance

- Médecin, kinésithérapeutes, ostéopathe, podologue, nutritionniste, psychologue, spécialiste du sommeil.
- Leur compétence détermine la justesse des diagnostics. Un médecin moyen annonce trois semaines pour une lésion qui en demande six.
- Leur éthique varie : certains résistent à la pression de faire jouer un blessé, d'autres cèdent.

### Les métiers de l'ombre

- Jardinier, intendant, cuisinier, chauffeur, responsable sécurité, traducteur, accompagnateur des recrues étrangères.
- Secrétaire administratif : c'est lui qui enregistre les contrats. Une erreur de sa part peut faire capoter un transfert à la dernière minute ou coûter un match sur tapis vert.

### Les dirigeants

- Propriétaire, président, directeur général, directeur sportif, directeur financier, juridique, commercial, responsable billetterie.
- Chacun a ses objectifs propres, parfois contraires à ceux du club : plus-value à la revente, prestige personnel, carrière politique.

### Les agents et l'entourage

- Agents indépendants, grandes agences, parents devenus représentants, avocats, conseillers en image.
- Un agent gère un portefeuille et arbitre entre ses clients. Il peut vous vendre un joueur pour en placer un autre.

### Les arbitres

- Carrière complète, du district à l'international, avec promotions et rétrogradations selon les notes des observateurs.
- Style propre : seuil de tolérance au contact, gestion de l'avantage, autorité, dialogue.
- Condition physique, placement, angle de vue réel sur chaque action.
- Sensibilité à la pression du public, à la réputation des joueurs, à ses propres erreurs passées dans le match.
- Arbitres vidéo distincts, avec leurs propres seuils d'intervention.

### Les journalistes et consultants

- Chaque média a une ligne éditoriale, un modèle économique et une audience.
- Chaque journaliste a ses sources dans les clubs, ses affinités et ses rancunes.
- Les anciens joueurs devenus consultants commentent leurs ex-coéquipiers avec le passif qui va avec.

### Les institutions et les politiques

- Dirigeants de ligues, de fédérations et de confédérations, élus par des processus simulés avec campagnes et alliances.
- Maires, préfets, ministres des sports, qui pèsent sur les stades, les subventions et les interdictions de déplacement.

### Le graphe social mondial

Toute paire d'individus qui se sont côtoyés possède une relation : confiance, dette, amitié, rancune, rivalité. Ce graphe explique pourquoi un agent vous appelle en premier, pourquoi un président refuse de vendre à un club précis, pourquoi un joueur ne signera jamais là où entraîne celui qui l'a écarté à 19 ans.

### Un marché du travail pour tous

Chaque individu cherche un emploi, négocie, démissionne, s'épuise, prend sa retraite. Recruter un bon analyste est aussi disputé que recruter un bon latéral.

## 5. Le manager : création, carrière et vie

Le personnage du joueur est un individu du monde comme les autres, soumis à la contrainte la plus réaliste de toutes : une journée ne compte que vingt-quatre heures.

### Création

- **Apparence et voix** : scan corporel et clonage vocal, pour que le manager parle avec la voix du joueur en conférence de presse.
- **Passé** : ancien international, joueur de troisième division, amateur, analyste vidéo, professeur d'éducation physique, parfait inconnu. Le passé est une vraie biographie insérée dans l'histoire du monde, avec anciens coéquipiers et anciens entraîneurs.
- **Pas de fiche de compétences** : le jeu n'attribue aucun point. Les compétences du manager sont celles du joueur humain. Sa réputation se déduit de ses actes.
- **Savoirs explicites** : seules les langues parlées et les diplômes sont des données, car ils conditionnent des droits.

### Diplômes et formation continue

- Cursus complets des licences d'entraîneur, avec modules, stages en club, mémoire et examen.
- Sans le diplôme requis, il faut une dérogation, payer des amendes ou s'abriter derrière un prête-nom.
- Voyages d'étude chez d'autres entraîneurs, séminaires, lecture : le manager peut observer une semaine d'entraînement d'un confrère s'il a la relation pour.

### Entrer dans le métier

- Candidature avec CV, lettre et projet de jeu.
- Entretien d'embauche en langage naturel face au président et au directeur sportif, qui évaluent la cohérence du projet avec leurs moyens.
- Négociation de son propre contrat : salaire, primes, durée, indemnité de licenciement, périmètre de pouvoir sur le recrutement, staff amené dans ses bagages.
- Le manager peut avoir son propre agent, qui lui trouve des postes et prend sa commission.

### Postes accessibles

- Éducateur bénévole chez les moins de 11 ans, entraîneur de réserve, adjoint, entraîneur principal, manager à l'anglaise, entraîneur-joueur, sélectionneur, directeur sportif, directeur de centre de formation.
- Cumul possible club et sélection si les deux employeurs l'acceptent.

### La contrainte du temps

Chaque action consomme du temps réel du personnage : diriger une séance, regarder un match adverse, déjeuner avec un agent, répondre à la presse, voir sa famille, dormir. Il est impossible de tout faire. Déléguer n'est donc pas un confort d'interface mais une décision de gestion, et le choix de ce que l'on garde pour soi définit le style du manager.

### Réputation

- **Multidimensionnelle** : tacticien, formateur, meneur d'hommes, bâtisseur, pompier de service, bon ou mauvais client pour les médias.
- **Locale** : célèbre en Scandinavie, inconnu en Amérique du Sud.
- **Perçue différemment selon l'observateur** : les joueurs, les présidents, les supporters et les journalistes ne retiennent pas les mêmes choses.

### Vie personnelle

- Famille qui accepte ou non un déménagement à l'étranger, enfants scolarisés, conjoint qui a sa propre carrière.
- Santé, stress, sommeil, épuisement professionnel. Un manager à bout prend de moins bonnes décisions : le jeu réduit l'information affichée et la précision des rapports qu'il perçoit.
- Patrimoine : salaires et primes accumulés permettent d'investir, voire de racheter un club.

### Trajectoire et postérité

- Périodes de chômage, piges de consultant télé, année sabbatique.
- Arbre d'entraîneurs : les anciens adjoints et anciens joueurs devenus coachs portent une part des idées du manager.
- Vieillissement, retraite, décès. La partie peut se poursuivre avec un héritier : un enfant, un ancien adjoint, un ancien capitaine.

## 6. Tactique et philosophie de jeu

La tactique n'est pas un schéma et des curseurs : c'est un modèle de jeu fait de principes, que le manager doit concevoir, puis enseigner, et que les joueurs appliquent à hauteur de ce qu'ils ont compris.

### Le modèle de jeu

Le manager définit des principes et sous-principes pour chaque moment du jeu.

- **Organisation offensive** : relance, progression, création, finition, occupation de la surface.
- **Transition défensive** : contre-pressing ou repli, durée de l'effort, joueurs de sécurité, fautes tactiques assumées ou non.
- **Organisation défensive** : hauteur et largeur du bloc, marquage individuel, de zone ou mixte, gestion de la profondeur, ligne de hors-jeu.
- **Transition offensive** : première passe verticale ou conservation, couloirs de contre-attaque, nombre de joueurs projetés.
- **Phases arrêtées** : traitées comme une cinquième phase à part entière.

### Structures

- Positionnement de chaque joueur défini selon la zone où se trouve le ballon, sur une grille fine du terrain, avec et sans ballon.
- Structures différentes par phase : un 4-3-3 sur la feuille de match, un 3-2-5 en possession, un 4-4-2 sans ballon.
- Asymétries, rotations, permutations, décrochages et fausses positions dessinés librement sur un tableau animé.

### Consignes individuelles

- Aucun rôle préfabriqué. Le manager décrit ce qu'il attend, à la voix ou par écrit, en langage naturel : « quand notre latéral monte, tu restes entre les deux centraux ».
- Règles conditionnelles possibles : selon le score, l'adversaire direct, la fatigue, le carton déjà reçu.
- Le joueur interprète la consigne selon son intelligence, sa langue, ses habitudes et son envie. Il peut mal comprendre, oublier sous fatigue ou désobéir.

### Pressing

- Déclencheurs choisis : passe en retrait, contrôle raté, passe vers un joueur ciblé, ballon vers la touche.
- Pièges : laisser volontairement une ligne de passe ouverte pour refermer dessus.
- Orientation du pressing vers l'intérieur ou l'extérieur, cibles désignées selon le pied faible des adversaires.

### Coups de pied arrêtés

- Éditeur complet : courses, écrans, blocs, leurres, signaux convenus, variantes annoncées par un geste du tireur.
- Corners, coups francs directs et indirects, touches longues, coups d'envoi, six mètres, penalties.
- Séances de tirs au but préparées : ordre, côté préféré de chaque tireur, fiche sur les habitudes du gardien adverse cachée sur la gourde.

### Plans de match

- Plan principal et plans de rechange, préparés et répétés dans la semaine.
- Scénarios conditionnels : mené à vingt minutes de la fin, en supériorité numérique, sous une pluie battante.
- Adaptations ciblées sur l'adversaire, qui coûtent du temps d'entraînement pris sur les principes de fond.

### La tactique doit être transmise

- Chaque principe possède un niveau d'assimilation individuel et collectif, qui monte par la répétition, la vidéo et le temps de jeu en commun.
- La charge cognitive est limitée. Trop de consignes rendent les joueurs hésitants.
- La complexité atteignable dépend de l'intelligence de l'effectif et du nombre de séances disponibles. Un club de sixième division qui s'entraîne deux soirs par semaine ne jouera jamais un jeu de position sophistiqué.
- Les leaders relaient sur le terrain. Un capitaine intelligent corrige un placement sans intervention du banc.

### Une méta vivante

- Aucune approche ne domine durablement. Les adversaires étudient vos matchs et préparent des contre-mesures.
- Les innovations se diffusent : une idée qui gagne est copiée dans le pays, puis dans le monde, puis contrée.
- Les changements des lois du jeu rebattent les cartes.

## 7. Le moteur de match

Le moteur est une simulation physique et cognitive intégrale : vingt-deux corps, un ballon, une pelouse, un arbitre et une foule, sans aucune règle de résolution statistique.

### Physique

- **Ballon** : aérodynamique complète avec traînée, effet Magnus, déformation à l'impact, pression de gonflage, absorption d'eau. Chaque modèle de ballon officiel se comporte différemment.
- **Pelouse** : hauteur de tonte, arrosage, densité, type de sol, usure zone par zone au fil du match et de la saison. Gazon naturel, hybride ou synthétique.
- **Corps** : modèle musculo-squelettique complet de chaque joueur. Équilibre, appuis, inertie, contacts et chutes sont calculés, pas animés.
- **Blessures** : elles émergent des contraintes mécaniques subies par des tissus dont l'état est connu. Un ischio fatigué lâche sur un sprint à pleine vitesse.
- **Cadence** : la physique tourne à mille pas par seconde.

### Perception

- Chaque joueur ne connaît du terrain que ce qu'il a vu et entendu : cône de vision, occlusions, dernière prise d'information.
- Les joueurs se parlent. Les appels sont couverts par le bruit du stade. Deux coéquipiers sans langue commune se comprennent moins bien.
- Le gardien ébloui par le soleil rasant perd réellement la trajectoire.

### Décision

Chaque joueur est un agent autonome. À chaque instant, il évalue les options qu'il perçoit selon les consignes assimilées, ses habitudes, sa confiance, sa fatigue, son état émotionnel, le score et le temps restant. Les erreurs de jugement naissent naturellement d'une information incomplète et d'un esprit sous pression.

### Exécution

Le geste choisi est exécuté par le corps simulé. Sa réussite dépend du répertoire technique, de l'équilibre au moment du contact, de la pression adverse, de la fatigue neuromusculaire et de la surface.

### Fatigue

- Énergétique : réserves de glycogène et de phosphocréatine, hydratation, température corporelle.
- Neuromusculaire : perte d'explosivité et de précision.
- Mentale : baisse de la fréquence de scan, retards de décision, fautes d'inattention.

### Dynamique émotionnelle

Le « momentum » n'est pas une variable. Il émerge de la confiance et de la peur de vingt-deux agents, de l'ambiance et de l'arbitre. Un but juste avant la pause change réellement l'état de chaque joueur dans le vestiaire.

### Arbitrage

- L'arbitre juge des contacts physiques réels depuis sa position, avec son angle et son seuil.
- La simulation, le gain de temps, la contestation et l'intimidation sont des choix de joueurs.
- L'assistance vidéo intervient selon le protocole en vigueur, avec ses délais et ses propres erreurs d'appréciation.
- Le temps additionnel est décompté sur les arrêts réels.

### Foule et environnement

- Chaque spectateur est un individu qui chante, siffle, quitte le stade à 0-3 ou reste jusqu'au bout.
- Le volume sonore agit sur les joueurs et sur l'arbitre.
- Le vent tourbillonne selon l'architecture du stade. Pluie, neige, chaleur et altitude modifient le ballon, la pelouse et les organismes.

### Tous les matchs sont joués en entier

Aucun mode de calcul allégé n'existe. Un match de district non regardé est simulé avec la même précision qu'une finale de Coupe du monde.

### Rendu et points de vue

- Rendu photoréaliste, replay libre, caméra tactique, réalisation télévisée simulée avec son réalisateur et ses choix de plans.
- **Vue du banc** : le manager voit le match depuis sa zone technique, à hauteur d'homme, avec la profondeur écrasée et le côté opposé lointain. C'est la vue de référence du mode réaliste.
- Son du banc : remarques des adjoints, échanges avec le quatrième arbitre, joueurs qui demandent des consignes.

### Les données sont produites, pas lues

Les statistiques ne sortent pas du moteur. Des fournisseurs de données simulés filment les matchs et en tirent tracking et événements, avec leurs définitions, leur couverture limitée aux compétitions rentables et leurs erreurs de saisie.

### Sensibilité aux conditions initiales

Rejouer le même match depuis la même sauvegarde ne donne pas le même résultat. Un contrôle différent d'un centimètre change tout ce qui suit.

## 8. Le jour de match

Le jour de match se vit minute par minute, de la mise au vert au débrief du lendemain, et le manager n'y dispose que des leviers d'un vrai entraîneur : sa voix, ses gestes, ses choix et son banc.

### Avant le coup d'envoi

- **Logistique** : mise au vert ou non, mode de transport, hôtel, heure du repas, sieste, promenade matinale.
- **Composition** : moment de l'annonce au groupe, gestion des déçus, risque de fuite dans la presse avant le match.
- **Feuille de match** : remplie par un administratif réel. Une erreur de licence ou de numéro peut coûter le match.
- **Reconnaissance** : état de la pelouse, choix des crampons, demande d'arrosage à domicile, sens du vent.
- **Échauffement** : contenu, durée, blessure de dernière minute, sensations remontées par le préparateur.
- **Tirage au sort** : choix du côté ou de l'engagement selon le soleil, le vent et la tribune des supporters.

### Causeries

- Prononcées à la voix ou tapées, en langage naturel. Le jeu analyse le fond, le ton, la longueur et la langue.
- Chaque joueur réagit selon sa personnalité, son état du jour, sa relation au manager et sa compréhension de la langue.
- Entretiens individuels possibles dans le couloir ou à l'échauffement.
- Le manager peut laisser la parole au capitaine, à un ancien ou à un invité.
- Un discours répété s'use. Une colère par mois porte, une colère par semaine lasse.

### Pendant le match

- **Portée de la voix** : seuls les joueurs proches du banc entendent. Pour le reste, il faut passer par un relais, un arrêt de jeu ou un papier.
- **Arrêts de jeu** : un joueur au sol, une pause fraîcheur ou une vérification vidéo ouvrent quelques secondes de consignes collectives.
- **Attitude** : le calme ou l'agitation dans la zone technique agit sur les joueurs, sur l'arbitre et sur le public.
- **Dialogue avec le corps arbitral** : la pression sur le quatrième arbitre peut payer ou valoir un carton, puis la tribune.
- **Aide du staff** : l'analyste en tribune envoie des séquences sur tablette, avec un décalage. L'adjoint propose, parfois à tort.
- **Données en direct** : distances, intensités, cartes de passes, avec la latence et les limites du fournisseur.

### Remplacements

- Un remplaçant doit s'échauffer. Le lancer trop tard retarde le changement, le lancer trop tôt le fatigue et l'agace s'il n'entre pas.
- Fenêtres de remplacement, protocole commotion et remplaçants supplémentaires selon le règlement de la compétition.
- Un changement de système ne fonctionne que si les joueurs l'ont travaillé.
- Le joueur sorti réagit : poignée de main, regard noir, maillot jeté.

### Mi-temps

Quinze minutes réelles, compressibles mais limitées. Le temps passé aux soins, à la vidéo, au tableau ou à la parole se soustrait du reste. Il faut choisir deux messages, pas dix.

### Prolongation et tirs au but

- Gestion des crampes, de l'hydratation et du remplaçant supplémentaire.
- Choix des tireurs parmi des joueurs qui se proposent, hésitent ou refusent.
- Entrée du gardien spécialiste, guerre psychologique sur le point de penalty.

### Après le match

- Causerie à chaud ou silence, zone mixte, conférence de presse.
- Contrôle antidopage qui retient deux joueurs pendant que le bus attend.
- Protocole de récupération, voyage de retour, nuit courte.
- Débrief vidéo du lendemain, collectif et individuel.

### Incidents

- Interruption pour orage, brouillard, panne d'éclairage, jets de projectiles ou cris discriminatoires.
- Match arrêté, reporté, rejoué ou perdu sur tapis vert.
- Manager suspendu : il suit le match depuis la tribune, sans contact autorisé avec le banc, et doit avoir tout préparé avec son adjoint.

## 9. Entraînement et développement

Chaque séance d'entraînement est réellement jouée par le moteur de match : un joueur progresse à cause de ce qu'il a vécu dans l'exercice, pas à cause d'un curseur.

### Planification

- **Saison** : périodes de préparation, de compétition, de transition, pics de forme visés.
- **Semaine** : contenu de chaque jour selon la distance au match précédent et au suivant, jours de repos, doubles séances.
- **Présaison** : lieu du stage, altitude, chaleur, adversaires amicaux. La tournée commerciale exigée par le marketing entre en conflit avec la préparation.
- **Calendrier subi** : trêves internationales qui vident le groupe, matchs reportés, enchaînements tous les trois jours.

### Concevoir une séance

- Éditeur d'exercices : dimensions de l'aire de jeu, nombre de joueurs, jokers, règles, contraintes de touches, durée, nombre de séries, temps de récupération.
- Bibliothèque de formes classiques : toros, jeux de conservation, jeux réduits, oppositions à thème, travail analytique, circuits, onze contre zéro.
- Chaque coach du staff possède son propre répertoire et propose ses séances.

### Diriger une séance

- Le manager peut regarder, animer lui-même, arrêter le jeu pour corriger un placement, puis relancer.
- Le niveau d'exigence, le ton et la justesse des corrections influencent l'intensité et l'apprentissage.
- Les joueurs s'investissent ou non. Tacles appuyés, accrochages et bouderies se produisent et se voient.

### Comment un joueur apprend

- **Apprentissage moteur** : nombre de répétitions de qualité, variabilité des situations, retour immédiat, consolidation par le sommeil.
- **Apprentissage tactique** : terrain, vidéo, tableau, marche à blanc. Chaque joueur a son canal préféré.
- **Oubli** : un principe non travaillé s'érode. Un geste non pratiqué perd en fiabilité.
- **Fenêtres d'âge** : la coordination s'acquiert tôt, la lecture du jeu se construit longtemps, certaines qualités ne se rattrapent pas.

### Individualisation

- Plan de développement négocié avec le joueur, qui peut ne pas y croire.
- Travail du pied faible, d'un nouveau poste, d'un geste précis après la séance collective.
- Séances vidéo individuelles, découpées par l'analyste.
- Mentorat : un ancien prend un jeune sous son aile, pour le meilleur ou pour lui transmettre ses mauvaises habitudes.

### Charge et fraîcheur

- Données GPS, accélérations, fréquence cardiaque, effort perçu déclaré par le joueur, qui peut mentir.
- Équilibre entre stimulus et récupération, différent pour chaque organisme.
- Arbitrage permanent entre le manager qui veut travailler et le préparateur physique qui veut protéger.

### Ce qui fait la qualité d'un entraînement

- Compétence pédagogique des coachs et ratio d'encadrants par joueur.
- Nombre et état des terrains, salle de musculation, météo du jour.
- Niveau des partenaires d'entraînement : on progresse contre meilleur que soi, jusqu'à un certain écart.
- Ambiance du groupe et concurrence aux postes.

### Le temps de jeu, irremplaçable

- La compétition développe ce que l'entraînement ne reproduit pas : pression, enjeu, adversaire inconnu.
- Le niveau d'opposition optimal existe pour chaque joueur. Trop bas, il stagne. Trop haut, il perd confiance.
- Matchs amicaux, équipe réserve et oppositions internes servent à distribuer des minutes.

### Le monde amateur

- Deux ou trois séances hebdomadaires, le soir, sur un demi-terrain partagé avec les moins de 17 ans.
- Joueurs absents pour raisons professionnelles, effectif incomplet, éclairage défaillant.
- Le contenu doit s'adapter à huit présents un mardi de novembre.

## 10. Médecine, performance et sciences du sport

Le corps de chaque joueur est suivi tissu par tissu, mais le manager n'en sait que ce que son staff médical diagnostique et ce que le secret médical l'autorise à connaître.

### Blessures et maladies

- **Catalogue clinique complet** : lésions musculaires par grade, entorses, ruptures ligamentaires, fractures de fatigue, tendinopathies, pubalgies, lésions cartilagineuses, commotions.
- **Maladies** : virus qui circule dans le vestiaire, intoxication alimentaire à l'hôtel, infection après une opération.
- **Chronicité** : une blessure mal soignée laisse une fragilité permanente, qui modifie la gestuelle et crée des compensations ailleurs.
- **Origine mécanique** : toute blessure provient d'une contrainte simulée sur un tissu dont l'état est connu du moteur.

### Diagnostic incertain

- L'examen clinique donne une première estimation. L'imagerie coûte de l'argent et du temps, et précise la fourchette.
- La durée d'absence annoncée est une prévision, avec une marge qui dépend de la compétence du médecin.
- Deuxième avis possible auprès d'un spécialiste renommé, parfois à l'étranger, parfois imposé par le joueur ou sa sélection.
- Choix thérapeutique : opération ou traitement conservateur. Le joueur décide pour son propre corps.

### Rééducation et retour

- Protocole par phases : soins, réathlétisation, reprise individuelle, reprise collective, retour à la compétition.
- Retour anticipé possible, avec un risque de rechute explicite que le staff chiffre plus ou moins bien.
- Infiltration pour jouer un match décisif : gain immédiat, coût caché sur la carrière, question éthique et juridique.
- Appréhension psychologique après une blessure grave, qui dure parfois plus longtemps que la lésion.

### Prévention

- Profil de risque individuel : déséquilibres musculaires, antécédents, morphologie, style de course.
- Tests réguliers : force, souplesse, sauts, analyse de la foulée.
- Marqueurs biologiques et variabilité cardiaque, questionnaires de bien-être quotidiens.
- Programmes préventifs individuels, que le joueur suit avec plus ou moins de sérieux.

### Nutrition

- Plans alimentaires individualisés, cuisinier du club, repas d'avant et d'après-match, compléments autorisés.
- Poids de forme et composition corporelle suivis. Le retour de vacances réserve des surprises.
- Adaptation aux pratiques religieuses, aux régimes choisis et aux habitudes culturelles.

### Sommeil et récupération

- Chronotype de chaque joueur, effets des matchs tardifs, des voyages et du décalage horaire.
- Nourrisson à la maison, déménagement, soucis personnels : la vie dégrade le sommeil, donc la performance.
- Moyens de récupération : bains froids, compression, massages, repos actif, avec des effets mesurés et non magiques.

### Santé mentale

- Dépression, anxiété de performance, épuisement, addictions : états simulés, souvent invisibles.
- Psychologue du club ou praticien extérieur choisi par le joueur.
- **Secret médical** : le manager n'accède qu'à ce que le joueur accepte de partager. Il peut ignorer pendant des mois pourquoi son milieu n'avance plus.

### Santé à long terme

- Dépistage cardiaque, malaise possible sur le terrain, protocole d'urgence et défibrillateur.
- Effets cumulés des commotions et des chocs de tête, arthrose à la retraite.
- Responsabilité juridique du club et du médecin en cas de faute.

### Moyens

- Le budget médical détermine le matériel, le nombre de praticiens et l'accès aux spécialistes.
- La science progresse dans le monde simulé : de nouvelles méthodes apparaissent, d'abord chez les clubs riches et curieux.
- En amateur, il n'y a ni médecin ni kiné : une bombe de froid, un bénévole et les urgences de l'hôpital local.

## 11. Recrutement, scouting et data

On ne connaît un joueur qu'à travers des observations imparfaites : le recrutement est un exercice de réduction d'incertitude, jamais de lecture d'une fiche.

### Le brouillard est total

- Aucun attribut n'est affiché, même pour ses propres joueurs. Le manager se forge un avis en les regardant jouer et s'entraîner.
- Un joueur inconnu du réseau du club n'existe pas pour lui tant que personne ne l'a vu ou signalé.

### Les scouts

- Un scout regarde un vrai match simulé et rédige un rapport en langage naturel sur ce qu'il a vu ce jour-là.
- Chaque scout a ses biais : goût pour les grands gabarits, méfiance envers certains championnats, faiblesse pour les dribbleurs.
- Compétence par poste, par tranche d'âge et par pays. Un excellent œil pour les défenseurs peut être médiocre sur les gardiens.
- Dix observations dans des contextes variés valent mieux qu'une. Le manager décide combien il investit avant de trancher.

### La vidéo

- Plateformes de vidéo payantes, avec une couverture inégale selon les compétitions.
- Le manager peut regarder lui-même n'importe quel match disponible, en entier ou en séquences découpées.
- En dessous d'un certain niveau, aucune image n'existe : il faut se déplacer.

### La data

- Les fournisseurs vendent des données événementielles et de tracking par compétition, à des prix et des qualités variables.
- Atelier d'analyse intégré : requêtes, visualisations, construction de modèles de buts attendus, de valeur de possession, de similarité de profils.
- Les analystes du club construisent des modèles plus ou moins justes selon leur talent.
- Pièges reproduits fidèlement : petits échantillons, effet du style de l'équipe, difficulté de comparer deux championnats.

### Le réseau

- Agents qui proposent, anciens joueurs qui recommandent, entraîneurs amis qui préviennent.
- La qualité de l'information dépend de la relation et de l'intérêt de celui qui la donne.

### Évaluer l'homme

- Prise de références auprès d'anciens coachs et coéquipiers, qui disent la vérité ou protègent leur ami.
- Lecture des réseaux sociaux, réputation locale, habitudes de vie.
- Rencontre avec le joueur et sa famille avant toute offre : un entretien en langage naturel où chacun jauge l'autre.
- Essai d'une semaine pour les joueurs libres ou les jeunes.

### La visite médicale

- Elle révèle ce que le club vendeur a tu : genou usé, cœur à surveiller, ancienne opération.
- Le manager peut renoncer, renégocier le prix ou signer malgré l'avis du médecin.

### Organisation de la cellule

- Découpage par zones, hiérarchie, budget de déplacements, outils de suivi.
- Profils types par poste, déduits du modèle de jeu.
- Réunions de recrutement où scouts, analystes et directeur sportif défendent leurs candidats et se contredisent.

### Concurrence et discrétion

- La présence répétée de vos scouts en tribune se remarque et fait monter le prix.
- Les concurrents suivent les mêmes cibles. Un intérêt public déclenche parfois une surenchère voulue par l'agent.

### Analyse des adversaires

- Rapports sur les prochains adversaires, par observation directe, vidéo et données.
- Espionnage d'une séance à huis clos possible, avec le scandale et les sanctions qui vont avec.

### L'erreur fait partie du système

Un joueur parfaitement évalué peut échouer : langue, climat, concurrence, blessure, coach suivant. Le taux d'échec des transferts simulés correspond à celui du football réel.

## 12. Marché des transferts, contrats et agents

Un transfert est une négociation à plusieurs parties, menée en langage naturel et en temps continu, où chaque acteur poursuit ses propres intérêts avec sa propre information.

### Il n'existe pas de valeur marchande

- Aucun prix n'est affiché. Un joueur vaut ce qu'un acheteur accepte de payer à un vendeur à un instant donné.
- Des sites spécialisés simulés publient des estimations, souvent fausses, qui influencent pourtant les attentes de tout le monde.
- Le marché connaît inflation, bulles, paniques de fin de mercato et effets de mode sur un pays ou un profil.

### La négociation

- **Parties** : club vendeur, club acheteur, joueur, agent, famille, clubs précédents détenteurs d'un pourcentage.
- **Canaux** : appel, message, déjeuner, rencontre secrète dans un hôtel, intermédiaire.
- **Tactiques** : bluff, ultimatum, offre concurrente inventée, fuite organisée dans la presse, lenteur calculée.
- **Mémoire** : un président humilié dans une négociation s'en souvient pendant dix ans.

### Anatomie d'un accord entre clubs

- Indemnité fixe et échéancier de paiement.
- Bonus conditionnels : apparitions, buts, qualifications, titres, sélections.
- Pourcentage à la revente, clause de rachat, droit de préemption, droit de premier refus.
- Échange de joueurs, avec autant de négociations parallèles.
- Prêt sec, avec option ou obligation d'achat, payant ou non, avec partage du salaire et clause interdisant de jouer contre le club prêteur.
- Indemnités de formation et contribution de solidarité versées aux clubs formateurs.

### Anatomie d'un contrat de joueur

- Salaire fixe, prime à la signature, prime de fidélité, primes de match, de but, de match sans but encaissé, primes collectives.
- Droits d'image, parfois logés dans une société distincte, avec leur fiscalité.
- Clause libératoire, clause de relégation, prolongation automatique selon le nombre de matchs joués.
- Avantages : logement, voiture, billets d'avion pour la famille, loge au stade.
- Clauses de comportement et interdictions de pratiques à risque.
- **Promesses orales** : statut, numéro, brassard, bon de sortie l'été suivant. Elles ne figurent nulle part, mais le joueur ne les oublie pas.

### Droit et fiscalité

- Charges sociales et impôt propres à chaque pays. Le joueur raisonne en net, le club paie en brut.
- Durée maximale des contrats, statut des mineurs, premier contrat professionnel, périodes protégées.
- Rupture unilatérale, licenciement pour faute, litiges devant les juridictions du travail et les tribunaux sportifs.
- Permis de travail et quotas de joueurs extracommunautaires.

### Calendrier et paperasse

- Fenêtres propres à chaque pays, qui ne ferment pas le même jour.
- Système d'enregistrement international, certificat de transfert, documents à téléverser avant l'heure limite.
- Un transfert peut échouer pour quelques minutes de retard.

### Les joueurs sont des acteurs du marché

- Demande de transfert, refus de prolonger, bras de fer, absence à la reprise.
- Fin de contrat et signature libre six mois avant l'échéance.
- Préférences personnelles : une ville, un championnat, un coach, la proximité de la famille.

### Les agents

- Portefeuille de clients, exclusivités, alliances avec certains clubs.
- Double représentation, commissions, intérêts croisés.
- Un agent bien traité vous ouvre son catalogue. Un agent froissé vous ferme dix portes.

### Qui décide dans le club

- Selon l'organisation, le manager choisit, propose ou subit.
- Un directeur sportif peut signer un joueur dont le coach ne veut pas. Un président peut vendre le meilleur élément sans prévenir.
- Multipropriété, clubs satellites et partenariats orientent les flux de joueurs.

### Après la signature

- Intégration : logement, école des enfants, cours de langue, démarches administratives.
- Mise à l'écart, groupe des indésirables, résiliation à l'amiable.
- Les membres du staff et les entraîneurs se transfèrent aussi, avec indemnités de rupture.

## 13. Formation et filière jeunes

La formation suit chaque enfant de son premier club de quartier à son premier contrat professionnel, et assume la vérité du système : presque tous échouent.

### Détection

- Les enfants commencent à cinq ou six ans dans des clubs locaux simulés, avec leurs éducateurs bénévoles.
- Réseau de recruteurs jeunes, clubs partenaires, journées de détection, tournois régionaux.
- Règles de zone géographique et d'âge minimal pour recruter loin du domicile.
- Convaincre les parents : entretien en langage naturel sur la scolarité, l'hébergement, les trajets et le projet.
- Concurrence des autres centres, qui promettent davantage.

### Le centre

- Toutes les catégories, des moins de 6 ans aux moins de 23 ans, avec effectifs complets et calendrier propre.
- Éducateurs par catégorie, avec leur pédagogie et leur rapport au résultat.
- Philosophie de formation : former des joueurs ou gagner des tournois de jeunes, deux objectifs qui se contredisent souvent.
- Scolarité, internat, familles d'accueil, suivi éducatif, double projet.

### Le développement d'un adolescent

- Maturité biologique en avance ou en retard, regroupement par maturité plutôt que par âge.
- Surclassement, changement de poste, poussées de croissance qui déséquilibrent la coordination et fragilisent les genoux.
- Psychologie adolescente : confiance instable, premières sorties, premier amour, influence des copains.
- Parents envahissants ou absents, agents qui rôdent dès treize ans, équipementiers qui signent des enfants.

### Le tri

- Chaque fin de saison, le manager ou le directeur du centre décide qui reste.
- L'annonce à un joueur de quinze ans et à sa famille se fait en face, et ses mots comptent.
- Les joueurs libérés continuent d'exister. Certains rebondissent ailleurs et reviennent vous battre huit ans plus tard.
- Suivi des anciens pensionnaires : reconversion, études, détresse possible.

### Compétitions de jeunes

- Tous les championnats et coupes de jeunes sont joués intégralement, et regardables.
- Sélections nationales de jeunes, tournois internationaux, vitrine pour les recruteurs adverses.

### Le passage chez les professionnels

- Premier contrat, premières séances avec le groupe professionnel, bizutage ou accueil.
- Équipe réserve, dont le niveau de championnat conditionne l'utilité.
- Prêt : choix du club selon le style, le coach, la concurrence au poste et les promesses de temps de jeu, rarement tenues.
- Suivi du joueur prêté, visites, rappel anticipé.
- La post-formation, entre 18 et 22 ans, est la période où se perd le plus de talent.

### Économie de la formation

- Coût annuel du centre face aux revenus de ventes, d'indemnités de formation et de solidarité.
- Modèle de club formateur vendeur, avec la tension permanente entre résultats sportifs et plus-values.
- Pillage par les clubs riches avant le premier contrat, protections réglementaires variables selon les pays.
- Règles sur les transferts internationaux de mineurs et sanctions en cas de contournement.

### Identité et lignées

- Les joueurs formés au club pèsent davantage dans le cœur des supporters et dans le vestiaire.
- Les enfants d'anciens joueurs héritent d'un patrimoine génétique, d'un nom lourd à porter et d'un réseau.

## 14. Vestiaire, psychologie et dynamique humaine

Le vestiaire est une petite société qui se forme toute seule, et que le manager ne lit qu'à travers des signes : il n'existe ni jauge de moral ni indicateur de cohésion.

### Une structure sociale émergente

- **Clans** : ils se forment par langue, âge, origine, agent commun, ancienneté ou simple affinité.
- **Leaders** : meneur par la voix, meneur par l'exemple, ciment social, contre-pouvoir. Le brassard ne fait pas le leader.
- **Statut informel** : il dépend du palmarès, du salaire, de l'ancienneté et du niveau affiché à l'entraînement.
- **Salaires** : les joueurs finissent toujours par connaître la grille. Un écart mal justifié crée du ressentiment.

### Relations par paire

- Amitié, rivalité au poste, mépris, dette morale, vieille bagarre jamais digérée.
- Familles qui se fréquentent, enfants dans la même école, voisins.
- Ces liens pèsent sur le terrain : on passe plus volontiers le ballon à un ami.

### L'autorité du manager

- Le crédit est un capital. Il se gagne par les résultats, la compétence perçue, l'équité et les promesses tenues.
- Il se perd par le favoritisme, l'incohérence, le mensonge découvert et les défaites sans explication.
- Chaque joueur se fait sa propre opinion, et les opinions se contaminent.
- Après trois ou quatre saisons, le discours s'use, quel que soit son contenu.

### Conversations

- Entretien à tout moment, en langage naturel : au bureau, au bord du terrain, par message, au téléphone tard le soir.
- Les joueurs viennent aussi frapper à la porte, pour un temps de jeu, un problème personnel ou un coéquipier.
- Le manager peut dire la vérité, l'arranger ou mentir. Le joueur croise ce qu'il entend avec ce qu'il sait.

### Règles de vie

- Règlement intérieur rédigé par le manager, par le groupe ou par un conseil des cadres.
- Horaires, téléphones, tenue, alimentation, sorties, barème d'amendes.
- L'application compte plus que le texte. Une exception pour la vedette se paie auprès de tous les autres.

### Gestion du temps de jeu

- Remplaçants frustrés, jeunes impatients, cadres déclinants qui refusent le banc.
- La concurrence stimule jusqu'à un point, puis elle abîme.
- Rotation expliquée ou subie : la manière d'annoncer compte autant que la décision.

### Incidents

- Bagarre à l'entraînement, retard, soirée la veille d'un match, retour de vacances en surpoids.
- Taupe qui alimente un journaliste en informations de vestiaire.
- Clash public, publication rageuse sur les réseaux, refus d'entrer en jeu.
- Fronde collective contre le manager, portée au président par les cadres.

### Cohésion

- Repas, stages, activités, rituels, musique du vestiaire, accueil des nouveaux.
- Primes collectives négociées avec les représentants du groupe.
- La culture d'un groupe se construit sur des années. Un départ de leader laisse un vide, une recrue toxique la corrode en quelques mois.

### Lire le vestiaire

- Langage corporel à l'entraînement, qui s'assoit avec qui au déjeuner, qui reste après la séance.
- Confidences du capitaine, des adjoints, de l'intendant et du kinésithérapeute, chacun avec sa loyauté.
- Rumeurs de presse, parfois exactes.
- Un manager distant ne voit rien venir.

### La pression

- Chaque joueur réagit différemment à l'enjeu : certains se subliment, d'autres se cachent.
- Peur de la relégation, vertige du titre, lassitude d'une saison sans objectif.
- Sifflets du public, critiques des médias, harcèlement en ligne.

### La vie des joueurs entre dans le vestiaire

- Deuil, naissance, séparation, parent malade à l'autre bout du monde, demande de congé.
- Diversité des langues, des religions et des cultures, avec ses richesses et ses frictions.
- Racisme ou homophobie internes, révélation de son homosexualité par un joueur : réactions du groupe, du club et des tribunes.

## 15. Finances et économie du club

Chaque club tient une vraie comptabilité, soumise au droit de son pays, et le manager n'en voit que ce que sa direction veut bien lui montrer.

### Comptabilité complète

- Compte de résultat, bilan et plan de trésorerie, mois par mois.
- Indemnités de transfert amorties sur la durée du contrat, dépréciations, plus-values de cession.
- Normes comptables et fiscales propres à chaque pays, commissaires aux comptes, organes de contrôle de gestion.
- La trésorerie compte plus que le résultat : un club rentable sur le papier peut ne pas payer les salaires de mars.

### Revenus

- **Billetterie** : prix par tribune et par affiche, abonnements, tarification dynamique, loges et hospitalités, parcage visiteurs.
- **Droits audiovisuels** : appels d'offres collectifs, clés de répartition, renégociations, défaillance possible du diffuseur en cours de saison.
- **Sponsoring** : maillot, manche, nom du stade, partenaires régionaux. Chaque sponsor est une entreprise simulée, qui peut faire faillite ou provoquer un scandale.
- **Produits dérivés** : dessin du maillot, ventes par joueur, boutique, vente en ligne, contrefaçon.
- **Primes sportives** : dotations des compétitions nationales et continentales.
- **Cessions de joueurs** et revenus de formation.
- **Autres** : tournées, concerts au stade, contenus numériques, subventions publiques, académies à l'étranger.

### Coûts

- Masse salariale, charges sociales, primes, commissions d'agents.
- Amortissements des transferts et des installations.
- Organisation des matchs : stadiers, secours, forces de l'ordre facturées, nettoyage.
- Déplacements, hôtels, entretien, énergie, centre de formation.
- Impôts, intérêts de la dette, amendes disciplinaires, indemnités de licenciement des entraîneurs précédents.

### Financement

- Emprunt bancaire, cession de créances de transferts, émission obligataire.
- Augmentation de capital, avances de l'actionnaire, entrée en bourse.
- Vente du stade suivie d'une location, cession d'une part des revenus futurs à un fonds.
- Souscription auprès des supporters.

### Régulation financière

- Règles d'équilibre, plafonds de masse salariale, ratios de coût d'effectif, plafond salarial dans certaines ligues.
- Sanctions : encadrement des recrutements, retrait de points, exclusion des coupes d'Europe, rétrogradation administrative.
- Contournements possibles : sponsoring gonflé par une société liée au propriétaire, échanges de joueurs à prix fictifs.
- Enquêtes et procédures qui durent des années, avec appels et arbitrages.

### Le budget vu du banc

- Enveloppes de transferts et de salaires négociées avec la direction, parfois révisées en cours de saison.
- Arbitrages concrets : un attaquant ou la rénovation des terrains, une prolongation ou deux recrues.
- Opacité possible : un président peut cacher l'état réel des caisses jusqu'au jour où les salaires ne tombent plus.

### Crises

- Retards de paiement, joueurs qui se libèrent de leur contrat, grève de l'entraînement.
- Procédure collective, administration judiciaire, liquidation, repreneurs sérieux ou aventuriers.
- Renaissance d'un club dissous en bas de la pyramide, porté par ses supporters.

### Environnement économique

- Inflation, taux de change, taux d'intérêt : un club qui achète en euros avec des revenus en livres subit le marché des devises.
- Récession locale qui vide les tribunes et fait fuir les partenaires.

### Le petit club

- Cotisations des licenciés, buvette, loto annuel, subvention municipale, boulangerie sur le maillot.
- Trésorier bénévole, comptes sur un cahier, minibus à réparer.
- Le manager y négocie des primes de match à vingt euros et le prêt d'un jeu de maillots.

## 16. Propriété, gouvernance et politique interne

Un club est une organisation politique : le manager y travaille sous des gens qui ont leurs propres buts, et sa survie dépend autant de ces rapports de force que des résultats.

### Modèles de propriété

- Mécène local, milliardaire étranger, fonds d'investissement, État souverain, groupe multiclubs.
- Association de membres qui élit son président, règle de majorité associative, coopérative de supporters.
- Société cotée en bourse, avec cours de l'action, publications obligatoires et actionnaires activistes.
- Club municipal ou d'entreprise.

### Ce que veut le propriétaire

- Rentabilité, plus-value à la revente, prestige personnel, influence politique, passion d'enfance.
- Horizon de temps : trois ans pour un fonds, une vie pour un mécène.
- Ces motivations ne sont jamais énoncées. Le manager les déduit des décisions.

### Changements de propriétaire

- Approches, audits, négociations, offres hostiles, faux repreneurs sans le sou.
- Un rachat redistribue tout : budget, direction, objectifs, et souvent le nom de l'entraîneur.
- Le manager peut être consulté, rassuré, ou apprendre la vente dans le journal.

### Organigramme et répartition du pouvoir

- Président, directeur général, directeur sportif, conseil d'administration, conseil de surveillance.
- Chaque club définit qui décide des transferts, du staff, des prolongations, de la formation.
- Ce périmètre se négocie à l'embauche et se renégocie par le rapport de force.

### Objectifs et évaluation

- Objectifs explicites dans le contrat, objectifs annoncés aux médias, objectifs réels dans la tête du président : trois choses distinctes.
- Présentation de bilan devant le conseil, en langage naturel, avec questions hostiles.
- Critères variables : classement, style de jeu, intégration des jeunes, valorisation de l'effectif, image.

### Luttes d'influence

- Directeur sportif contre entraîneur sur le recrutement, chacun plaidant sa cause auprès du président.
- Dirigeants qui parlent aux joueurs dans le dos du staff.
- Anciennes gloires devenues ambassadeurs, dont un mot à la télévision fragilise ou protège.
- Candidat à la présidence qui fait campagne en promettant un autre coach.
- Adjoint ambitieux, taupe au sein du comité, alliances à construire.

### Confiance et licenciement

- Aucune barre de confiance. Les signes sont un ton qui change, des réunions sans vous, un soutien public trop appuyé.
- Licenciement : indemnité contractuelle, négociation de départ, clause de confidentialité, litige possible.
- Démission, départ négocié vers un autre club, mise à pied, période sans droit d'exercer ailleurs.

### Demander des moyens

- Toute demande se plaide : budget, terrain supplémentaire, analyste, hausse de l'enveloppe salariale.
- Un dossier chiffré, un bon moment et un allié au conseil valent mieux qu'un ultimatum.
- Une menace de démission fonctionne une fois.

### Contraintes de groupe

- Dans une galaxie multiclubs, le siège impose des prêts, une méthode de jeu, un fournisseur de données.
- Le meilleur joueur peut être muté vers le club phare sans que le manager ait son mot à dire.

### Institutions

- Le club vote aux assemblées de la ligue sur les formats, les droits télévisés et les règlements.
- Syndicats de joueurs et d'entraîneurs, conventions collectives, préavis de grève.

### Rôles de direction jouables

- Le joueur peut devenir directeur sportif, président ou propriétaire, et embaucher un entraîneur géré par l'ordinateur.
- Il découvre alors le problème symétrique : un coach qui réclame, qui fuit dans la presse et qui a ses propres idées.

### Le comité du club amateur

- Bureau bénévole, assemblée générale annuelle, élections à main levée.
- Un président artisan qui finance le club et tient à voir jouer son fils.

## 17. Infrastructures, stade et territoire

Chaque bâtiment, chaque terrain et chaque tribune est un objet physique conçu, financé, construit et entretenu, inscrit dans une ville simulée qui a son mot à dire.

### Centre d'entraînement

- Nombre de terrains, surfaces naturelles, hybrides ou synthétiques, terrain chauffé, terrain couvert.
- Salle de musculation, bassins, zone de soins, laboratoire de tests, salles vidéo, restaurant, chambres.
- Conception libre dans un éditeur en trois dimensions. La disposition a des effets : des pros qui croisent les jeunes chaque matin, un bureau du coach qui donne sur les terrains.
- Entretien quotidien par les jardiniers. Un terrain surutilisé en hiver devient un champ de boue.

### Le stade

- **Capacité et configuration** : tribunes assises ou debout, virages, loges, parcage visiteurs, distance entre pelouse et public.
- **Acoustique simulée** : pente des tribunes, toiture, matériaux. Un stade fermé et raide renvoie le bruit sur le terrain.
- **Pelouse** : ensoleillement selon l'architecture, ventilation, drainage, chauffage, luminothérapie, ressemis.
- **Dimensions du terrain** : choisies dans les limites réglementaires, selon le style de jeu.
- **Accès** : transports, stationnement, temps d'évacuation, accessibilité.
- **Équipements** : éclairage, écrans, réseau, caméras de suivi, dispositifs d'arbitrage vidéo exigés par la compétition.

### Construire ou rénover

- Études, choix de l'architecte, permis de construire, recours des riverains, fouilles archéologiques imprévues.
- Plan de financement, dépassements de coûts, retards de chantier.
- Exil dans un autre stade pendant les travaux, avec perte d'affluence et d'avantage à domicile.
- Nom du stade vendu à un sponsor, et réaction des supporters.

### Propriété et partage

- Stade municipal loué, stade en propriété, bail de longue durée.
- Cohabitation avec un autre club ou un autre sport, qui abîme la pelouse.
- Concerts d'été rentables, pelouse à refaire avant la reprise.

### Homologation et sécurité

- Chaque niveau de compétition impose des normes : capacité, éclairage, vestiaires, tribune de presse.
- Une montée sportive peut être refusée pour stade non conforme.
- Stadiers, vidéosurveillance, séparation des supporters, commissions de sécurité, huis clos.

### La ville

- Population, emploi, revenu moyen, concurrence d'autres clubs et d'autres sports.
- Bassin de jeunes pratiquants autour du club.
- Attractivité pour les joueurs et leurs familles : climat, logement, écoles internationales, aéroport, vie culturelle.
- Relations avec la mairie : subventions, loyer du stade, autorisations, changement de majorité aux élections.

### Ancrage local

- Actions dans les écoles et les quartiers, fondation du club, partenariats avec les clubs amateurs voisins.
- Un club aimé de sa ville obtient plus facilement un permis, un terrain, un sponsor.

### Environnement

- Consommation d'énergie et d'eau, bilan carbone des déplacements, réglementation qui se durcit.
- Aléas climatiques : stade inondé, pelouse grillée, matchs décalés pour cause de canicule.

### Déménagement et fusion

- Déplacement d'un club vers une autre ville là où le droit le permet, avec la rupture que cela provoque.
- Fusion de deux clubs voisins, querelle sur le nom, les couleurs et le stade.

## 18. Médias et communication

Les médias forment un écosystème d'acteurs autonomes qui fabriquent des récits à partir des faits, et ces récits agissent en retour sur les supporters, les dirigeants et les joueurs.

### L'écosystème

- Quotidiens nationaux, presse locale, tabloïds, télévisions, radios, podcasts, sites de supporters, influenceurs, comptes de statistiques.
- Chaque média a une ligne éditoriale, une audience, un modèle économique et des clubs qu'il ménage ou qu'il attaque.
- La culture médiatique diffère selon les pays : déférente ici, féroce là.

### Conférences de presse

- Elles se tiennent en langage naturel, à la voix. Les questions dépendent de l'actualité et de l'agenda de chaque journaliste.
- Toute phrase peut être isolée, titrée, traduite de travers à l'étranger.
- Le manager peut esquiver, mentir, s'emporter, écourter, envoyer son adjoint ou boycotter un média.
- Les joueurs lisent et écoutent. Une critique publique d'un joueur a des effets différents d'une critique en privé.

### Autres prises de parole

- Interview à chaud au bord du terrain, quand l'émotion parle encore.
- Entretien long, émission de débat, portrait.
- Documentaire embarqué : des revenus et de la notoriété, contre des caméras dans le vestiaire.

### La fabrique des récits

- Les journalistes construisent des histoires : la crise, le miracle, l'entraîneur qui ne gagne pas les grands matchs.
- Un récit installé résiste aux faits contraires pendant des semaines.
- Les surnoms, les caricatures et les réputations naissent ainsi, et collent.

### Sources, fuites et confidences

- Relations individuelles avec les journalistes : une information donnée en confidence s'échange contre de la bienveillance.
- Le manager peut faire passer un message par la presse pour presser son président ou déstabiliser un adversaire.
- Les journalistes ont leurs propres informateurs dans le vestiaire, au comité et chez les agents.
- Rumeurs de transferts vraies, fausses ou plantées pour faire monter une enchère.

### Réseaux sociaux

- Chaque joueur, club, journaliste et supporter possède des comptes, avec des publications générées en continu.
- Polémiques nées d'une photo, d'une mention « j'aime », d'une vieille publication exhumée.
- Harcèlement en ligne après une erreur, avec des effets réels sur le joueur visé.
- Le manager peut tenir son propre compte, le confier au service de communication ou s'abstenir.

### Communication du club

- Service de communication, éléments de langage, communiqués, gestion de crise.
- Désaccord possible entre la parole du manager et la ligne officielle.

### Les joueurs face aux médias

- Entretien maladroit, déclaration en sélection, autobiographie qui règle des comptes dix ans plus tard.
- Formation aux médias, ou joueur laissé à lui-même.

### Distinctions

- Notes des journaux, équipes types, trophées individuels.
- Les grands prix sont attribués par le vote réel de jurés simulés, avec leurs préférences nationales et leurs amitiés.

### Guerre psychologique

- Piques entre entraîneurs avant un choc, pression sur l'arbitre désigné, compliments empoisonnés.
- Chaque adversaire y réagit selon son caractère.

### Contenu généré

- Articles complets, unes, émissions de débat audio et vidéo, résumés télévisés.
- Commentaire en direct par des commentateurs simulés, chacun avec sa voix, ses tics et ses préférences, dans toutes les langues.

## 19. Supporters, culture et identité

Chaque supporter est une personne, avec son histoire et son seuil de patience, et l'identité d'un club est la somme vivante de ces mémoires.

### Le supporter individuel

- Âge, lieu de vie, revenu, métier, famille, premier match vu au stade.
- Degré d'attachement : abonné de trente ans, spectateur occasionnel, téléspectateur, sympathisant à l'étranger.
- Les enfants choisissent leur club selon la famille, la ville, les copains, les titres du moment ou une vedette.
- Un supporter peut se détacher, boycotter, revenir, transmettre ou non sa passion.

### Les groupes

- Groupes ultras, associations, clubs de supporters officiels, sections à l'étranger.
- Leaders identifiés, rivalités entre groupes d'une même tribune, lignes politiques.
- Animations : tifos, chants propres au club, chant composé pour un joueur, déplacements organisés.
- Moyens de pression : grève des encouragements, banderoles, manifestation devant le siège, visite au centre d'entraînement.
- Dialogue : le manager et la direction peuvent rencontrer les représentants, ou les ignorer.

### L'ambiance

- Elle émerge du comportement de chaque spectateur, de l'architecture et du déroulement du match.
- L'avantage du terrain n'est pas un bonus chiffré. Il résulte du bruit, des habitudes, du voyage adverse et de l'effet sur l'arbitre.
- Un stade peut se retourner contre son équipe à la première passe en retrait.

### Les attentes

- Chaque public attend un type de football : engagement, panache, rigueur, jeunes du cru.
- Gagner sans respecter cette attente achète du temps, pas de l'affection.
- Idoles intouchables et boucs émissaires désignés, parfois sans rapport avec leur niveau réel.

### Rivalités

- Elles naissent de la géographie, de l'histoire sociale et d'événements simulés : un transfert vécu comme une trahison, une finale perdue sur une erreur d'arbitrage.
- Elles s'intensifient, s'apaisent et s'éteignent au fil des décennies.
- Un derby modifie l'état émotionnel des joueurs, surtout de ceux formés au club.

### Identité du club

- Histoire, couleurs, écusson, hymne, devise, musée, légendes, matchs fondateurs.
- Toucher à l'écusson, aux couleurs ou au nom déclenche une réaction proportionnelle à l'attachement.
- Traditions : maillot commémoratif, minute d'applaudissements, tour d'honneur des anciens.

### Dérives

- Violences, affrontements entre groupes, usage d'engins pyrotechniques, cris discriminatoires.
- Sanctions : huis clos partiel, interdictions de déplacement, dissolution de groupes, interdictions de stade.
- Relations avec la police et la préfecture, qui varient selon les pays.

### Évolution des tribunes

- Hausse des prix, embourgeoisement, vieillissement du public, tourisme de stade.
- Internationalisation : des millions de sympathisants lointains pèsent sur les revenus et sur les horaires des matchs.
- Tension entre le public historique et le public mondial.

### Pouvoir des supporters

- Là où les membres votent, ils élisent le président et tranchent les grandes décisions.
- Ailleurs, leur pression s'exerce par l'affluence, les réseaux et la rue.
- Elle peut imposer une recrue, faire tomber un entraîneur ou bloquer la vente du club.

### Le manager et le public

- Chant à son nom, banderole d'adieu, mouchoirs blancs, insultes à la sortie du parking.
- Les anciens joueurs du club devenus entraîneurs disposent d'un crédit initial, qui rend la chute plus douloureuse.

## 20. Compétitions, règlements et instances

Chaque compétition applique son règlement exact, et ces règlements sont eux-mêmes vivants : des instances simulées les débattent, les votent et les changent.

### Fidélité réglementaire

- Formats, critères de départage, barrages, promotions et relégations, licences de club.
- Listes d'enregistrement, quotas de joueurs formés localement, de joueurs extracommunautaires, de jeunes.
- Nombre de remplaçants, règles de prêt, périodes de qualification des joueurs.
- Tirages au sort avec chapeaux, têtes de série, coefficients et contraintes géographiques ou politiques.

### Calendrier

- Construit sous contraintes réelles : diffuseurs, forces de l'ordre, stades partagés, coupes d'Europe, fenêtres internationales.
- Les télévisions choisissent les affiches et les horaires. Un match déplacé au lundi soir pèse sur la récupération et sur l'affluence.
- Reports pour intempéries, embouteillages de fin de saison, matchs en retard qui faussent le classement apparent.

### Discipline

- Cartons, suspensions automatiques, sanctions aggravées sur vidéo.
- Commission de discipline avec audition : le manager ou le joueur plaide en langage naturel, assisté ou non d'un avocat.
- Appels, tribunal arbitral du sport, effet suspensif.
- Sanctions contre le club : amende, huis clos, retrait de points, match perdu sur tapis vert pour joueur non qualifié.

### Les lois du jeu évoluent

- Une instance simulée propose, teste et adopte des modifications : hors-jeu, remplacements, temps de jeu effectif, exclusions temporaires.
- Les expérimentations démarrent dans quelques compétitions avant d'être généralisées ou abandonnées.
- Chaque changement déplace l'équilibre tactique, et les entraîneurs les plus rapides à s'adapter en profitent.

### Les compétitions se réforment

- Changements de format, élargissements, création de nouvelles épreuves, projets de ligue fermée.
- Votes des clubs et des fédérations, négociations, menaces de scission, recours en justice.
- Le club du joueur vote. Son président peut lui demander son avis, ou non.

### Technologie d'arbitrage

- Détection de but, assistance vidéo, hors-jeu semi-automatique, communication audio.
- Déploiement selon les moyens de chaque compétition : absente en troisième division, complète en finale continentale.

### Les coupes

- Tirage intégral ou protégé, match unique ou aller-retour, terrain du plus petit club.
- Partage des recettes, qui peut sauver la saison d'un club amateur.
- Épopées du petit poucet, avec leur retentissement médiatique local.

### L'échelle mondiale

- Compétitions de clubs de toutes les confédérations, épreuves intercontinentales.
- Voyages longs, décalage horaire, climats extrêmes, terrains hostiles.

### Tout ce qui se joue

- Championnats de jeunes, de réserves, féminins, amateurs, corporatifs.
- Coupes régionales, tournois de présaison, tournées, matchs de gala, jubilés.

### Archives

- Palmarès, classements, feuilles de match et records de toute l'histoire réelle, depuis les origines.
- Les records simulés s'y ajoutent et sont célébrés ou contestés.

## 21. Sélections nationales

Diriger une sélection est un autre métier que diriger un club : très peu de séances, des joueurs que l'on ne possède pas, et un pays entier qui regarde.

### Périmètre

- Toutes les sélections de toutes les fédérations, de la catégorie des moins de 15 ans à l'équipe première, olympique comprise.
- Sélections masculines et féminines traitées à égalité.

### Le métier de sélectionneur

- **Observer** : se déplacer dans les stades, regarder des vidéos, appeler les joueurs et leurs entraîneurs de club.
- **Choisir** : liste élargie, liste finale, annonce aux recalés, réservistes prêts à partir.
- **Composer avec le temps** : quelques jours de rassemblement, donc peu de principes, simples et bien choisis.
- **S'appuyer sur l'existant** : les automatismes viennent des clubs. Aligner trois milieux du même club est un choix rationnel.

### Relations avec les clubs

- Obligation de libérer les joueurs pendant les fenêtres officielles, zones grises en dehors.
- Coups de fil tendus sur la gestion des minutes d'un joueur convalescent.
- Joueur qui se déclare blessé pour éviter un déplacement lointain, ou que son club pousse à le faire.
- Indemnisation du club quand un joueur revient blessé.

### Binationaux et éligibilité

- Règles d'éligibilité exactes : naissance, ascendance, résidence, changement d'association.
- Concurrence entre fédérations pour un même talent : visites, promesses, rôle de la famille.
- Le joueur choisit selon son attachement, ses chances de jouer et ce qu'on lui a dit.
- Naturalisations, et débats publics qu'elles provoquent.

### La fédération

- Président élu, direction technique, staff, budget, primes négociées avec les joueurs.
- Conflits possibles : grève des joueurs, ingérence du pouvoir politique, sélectionneur désavoué.
- La direction technique fixe la doctrine de formation du pays. Ses effets se voient quinze ans plus tard.
- Poste de directeur technique national jouable.

### Les grands tournois

- Choix du camp de base : climat, distance des stades, qualité du terrain, isolement.
- Vie de groupe sur six semaines : ennui, clans, remplaçants frustrés, familles admises ou tenues à l'écart.
- Joueurs épuisés par leur saison, blessure de dernière minute, forfait à remplacer.
- Tirs au but préparés pendant des mois ou laissés au hasard.

### Qualifications

- Déplacements en altitude, en chaleur humide, sur des pelouses difficiles, dans des ambiances hostiles.
- Matchs amicaux servant aussi à convaincre un binational ou à remplir les caisses.

### Le pays regarde

- L'audience est la population simulée du pays. Une épopée change l'humeur nationale et la pratique des enfants.
- Une élimination précoce déclenche des débats politiques, des démissions et parfois des réformes.
- Le sélectionneur devient une figure publique, bien au-delà du football.

### Vu depuis un club

- Les joueurs partent trois fois par automne et reviennent fatigués, blessés ou transformés.
- Les tournois continentaux d'hiver privent certains clubs de titulaires pendant un mois.

### Petites nations

- Joueurs semi-professionnels, effectifs limités, déplacements financés avec peine.
- Recherche de joueurs éligibles par un grand-parent, dans les divisions inférieures d'autres pays.

## 22. Football féminin et autres formes de football

Le football féminin est simulé avec la même profondeur que le masculin et avec ses réalités propres, et toutes les autres formes de football existent parce qu'elles nourrissent le même monde.

### Football féminin

- **Même moteur, mêmes systèmes** : aucune version allégée. Les différences de jeu émergent du modèle physique, pas d'un réglage.
- **Physiologie propre** : cycle menstruel et adaptation des charges, risque accru de rupture du ligament croisé, grossesse, retour après une naissance.
- **Droit et contrats** : congé maternité, clauses de protection, statuts amateur, semi-professionnel et professionnel selon les pays.
- **Économie en construction** : salaires, affluences, droits télévisés et sponsoring propres, en croissance inégale.
- **Structures** : section féminine d'un club masculin, soumise aux arbitrages budgétaires, ou club indépendant.
- **Double carrière** : études ou emploi en parallèle dans la plupart des championnats.
- **Histoire** : pays pionniers, pays en retard, interdictions passées, rattrapage simulé au fil des décennies.

### Passerelles

- Un entraîneur passe librement d'un univers à l'autre, avec une réputation à reconstruire.
- Une femme à la tête d'une équipe masculine déclenche des réactions simulées dans le vestiaire, la presse et les tribunes, variables selon les cultures.
- Les infrastructures, le staff médical et les données se partagent ou se disputent entre sections.

### Futsal, plage et formats réduits

- Futsal, football de plage, football à cinq et à sept, avec leurs règles, leurs championnats et leurs sélections.
- Le futsal agit comme une école technique. Un pays qui y fait jouer ses enfants produit d'autres profils.
- Carrière d'entraîneur possible dans chacune de ces disciplines.

### Football adapté

- Cécifoot, football pour amputés, football en fauteuil, football pour sourds, football en marchant.
- Compétitions simulées, sections rattachées aux clubs, rôle dans l'ancrage local.

### Football scolaire et universitaire

- Systèmes où la formation passe par l'école et l'université, avec bourses et sélection des joueurs à la sortie.
- Ligues fermées avec plafond salarial, joueurs désignés hors plafond, mécanismes d'allocation et échanges de droits.
- Ces modèles coexistent avec la pyramide ouverte et obéissent à leur propre logique de construction d'effectif.

### Football de rue et de loisir

- Terrains de quartier, tournois informels, football d'entreprise, vétérans.
- C'est là que naissent les joueurs. La densité de terrains libres dans une ville influence la génération suivante.

### Sport électronique

- Section de jeu vidéo du club, avec ses joueurs, ses compétitions et ses revenus.
- Les footballeurs simulés jouent eux-mêmes à des jeux de football, parfois trop tard la veille d'un match.

### Les sports concurrents

- Rugby, basket, cricket, baseball, athlétisme ne sont pas simulés match par match.
- Ils existent comme forces qui captent des athlètes, des spectateurs, des sponsors et des créneaux de stade.

## 23. Les zones d'ombre du football

Un jeu qui vise la réalité simule aussi ce que le football a de plus laid, comme des phénomènes du monde avec leurs causes et leurs conséquences, sans les récompenser ni faire la morale.

### Position de conception

- Ces phénomènes existent dans le monde simulé, que le joueur y participe ou non.
- Le joueur peut être tenté, sollicité, complice, lanceur d'alerte ou victime.
- Les conséquences sont réalistes : souvent rien pendant longtemps, puis une enquête, un procès, une carrière détruite.
- **Exception à la sixième loi** : chaque thème sensible peut être retiré de la partie. Un jeu parfait reste un jeu, et personne n'est tenu d'y revivre ce qui le blesse.

### Dopage

- Substances, méthodes et protocoles interdits, avec leurs effets réels sur la performance et sur la santé.
- Initiative d'un joueur isolé, d'un médecin, ou système organisé par un club ou un État.
- Contrôles inopinés, localisation des joueurs, passeport biologique, autorisations à usage thérapeutique.
- Contamination involontaire par un complément alimentaire, suspension, appel.

### Trucage et paris

- Marché mondial des paris simulé, réseaux criminels, approches de joueurs mal payés, d'arbitres et de dirigeants.
- Signaux suspects sur les cotes, cellules d'intégrité, enquêtes policières.
- Arrangements de fin de saison entre clubs qui n'ont plus rien à jouer.
- Joueurs dépendants au jeu, pariant sur leurs propres matchs.

### Corruption et criminalité financière

- Commissions occultes sur les transferts, surfacturations, paiements dissimulés à des familles.
- Fraude fiscale sur les droits d'image, blanchiment par l'achat de clubs.
- Achat de voix pour l'attribution des grandes compétitions ou les élections fédérales.
- Journalistes d'investigation, fuites massives de documents, magistrats.

### Exploitation des jeunes joueurs

- Faux agents qui font payer des familles pour des essais imaginaires à l'étranger.
- Fraude sur l'âge, contournement des règles sur les mineurs.
- Dispositifs de protection de l'enfance dans les centres : référents, signalements, contrôles. Un club qui les néglige s'expose.

### Discriminations

- Racisme, sexisme et homophobie dans les tribunes, sur les réseaux, dans les vestiaires et dans les recrutements.
- Protocoles d'interruption de match, sanctions, réaction ou silence des institutions.
- Biais des recruteurs et des médias dans la description des joueurs, mesurables dans les rapports générés.
- Le manager choisit sa réponse, et ses joueurs le jugent dessus.

### Addictions et affaires judiciaires

- Alcool, jeu, médicaments, avec une dégradation progressive et longtemps cachée.
- Joueur mis en cause par la justice : présomption d'innocence, pression des sponsors, position du club, décision de l'aligner ou non.

### Drames

- Malaise cardiaque en plein match, accident de la route, maladie grave, décès d'un membre du club.
- Catastrophe de stade, attentat, accident d'avion : événements rarissimes, possibles, qui marquent un club pour des générations.
- Guerre ou effondrement politique qui suspend un championnat et disperse ses joueurs.

### Violence

- Agressions de joueurs ou d'arbitres dans le football amateur, menaces contre les familles.
- Envahissements de terrain, représailles de supporters après une relégation.

### Pressions sur le manager

- Un président qui impose un joueur pour faire plaisir à un agent ami.
- Une offre d'argent pour lever le pied lors d'un match sans enjeu.
- Un médecin qui propose une solution « non répertoriée » pour récupérer un blessé avant la finale.
- Chaque refus et chaque acceptation laissent une trace que quelqu'un pourra utiliser.

## 24. Monde vivant : IA, évolution et histoire émergente

Le monde ne tourne pas autour du joueur : des milliers d'entraîneurs, de dirigeants et d'institutions y poursuivent leurs projets, apprennent, se trompent, et écrivent une histoire dont le joueur n'est qu'un personnage.

### Les entraîneurs adverses

- Chaque entraîneur est un individu complet : formation, mentors, convictions de jeu, caractère, angles morts.
- Ils utilisent exactement les mêmes outils que le joueur : même éditeur tactique, mêmes rapports imparfaits, mêmes négociations.
- Ils apprennent de leurs matchs. Un jeune coach dogmatique devient pragmatique après deux licenciements, ou s'entête.
- Leur style est reconnaissable à l'œil, sans lire leur nom.
- Ils étudient le joueur humain en personne : ses habitudes de remplacement, ses réactions quand il est mené, ses faiblesses sur coups de pied arrêtés.

### Les directions adverses

- Chaque club suit une stratégie propre : formation, négoce de joueurs, vedettes, stabilité, fuite en avant.
- Les stratégies échouent et réussissent pour de vraies raisons. Un grand club peut s'effondrer en dix ans par une suite de décisions plausibles.

### Évolution du jeu

- Les idées tactiques naissent chez des individus, se transmettent par les arbres d'entraîneurs, les stages, les livres et l'imitation.
- Des écoles nationales se forment et se défont.
- Les profils de joueurs recherchés changent, donc la formation change, donc les joueurs produits dix ans plus tard changent.
- Après cinquante ans, on joue un football que personne n'a programmé.

### Évolution du monde

- Des championnats montent en puissance, d'autres déclinent, selon l'économie, la démographie et la gouvernance.
- La science du sport, les technologies d'analyse et la médecine progressent, de façon inégale.
- Le droit, la fiscalité et la géopolitique déplacent les flux d'argent et de joueurs.

### Une uchronie cohérente

- Le monde diverge du réel dès la première minute et ne cherche jamais à y revenir.
- Aucun événement réel futur n'est injecté de force.

### Mémoire collective

- Chaque individu se souvient de ce qu'il a vécu : une finale, une trahison, une humiliation, une main tendue.
- La mémoire collective retient les grands récits : dynasties, malédictions, remontées, générations dorées.
- Vingt ans plus tard, un journaliste cite encore ce match, et un supporter le raconte à son fils.

### L'histoire s'écrit

- Encyclopédie du monde tenue à jour : fiche de chaque joueur, club, match, saison.
- Livres, documentaires et rétrospectives générés, avec le point de vue de leurs auteurs simulés.
- Musées de clubs, temples de la renommée, débats sans fin sur le plus grand joueur de tous les temps.

### Postérité

- Statues, tribunes baptisées, numéros retirés, stades renommés.
- Anciens joueurs devenus entraîneurs, présidents, consultants, ou perdus de vue.
- Décès des grandes figures, hommages, minutes de silence.
- Le manager croise ses anciens joueurs sur le banc d'en face, puis les enfants de ses anciens joueurs dans son centre de formation.

### Durée

- Aucune limite de temps. Une partie peut couvrir plusieurs siècles et plusieurs générations de personnages joués.
- La cohérence est garantie sur toute la durée : pas d'inflation absurde, pas d'appauvrissement du vivier, pas de dérive statistique.

## 25. Interface, délégation et accessibilité

L'interface n'est pas un tableau de bord omniscient : le joueur agit avec les outils d'un vrai manager, et la profondeur du jeu reste praticable grâce à la délégation et au contrôle du rythme.

### Une interface diégétique

- Téléphone, messagerie, bureau, tableau blanc, logiciel vidéo, logiciel de données, salle de réunion, bord du terrain.
- Toute information a une source identifiable : un rapport signé, un appel, un article, ce que l'on a vu soi-même.
- Aucun écran ne révèle ce qu'un manager réel ne pourrait pas savoir.

### Le langage naturel partout

- Le joueur parle ou écrit à n'importe qui : « prépare-moi une liste de latéraux gauches de moins de 23 ans en Belgique, pour jeudi ».
- Le collaborateur exécute selon sa compétence, pose des questions, propose autre chose ou oublie.
- Les consignes tactiques, les causeries, les négociations et les entretiens passent par le même canal.

### Déléguer

- Chaque domaine se confie à une personne précise, avec un mandat plus ou moins large.
- Le délégataire agit selon sa propre vision, pas selon celle du joueur. Déléguer le recrutement à un directeur sportif, c'est accepter ses goûts.
- Le joueur peut cadrer, contrôler, reprendre la main ou retirer sa confiance, avec un coût relationnel.
- Un joueur peut ne s'occuper que des matchs. Un autre peut passer ses soirées sur les moins de 15 ans.

### Maîtrise du rythme

- Le temps s'écoule en continu, accélérable, avec arrêt automatique sur les événements jugés importants.
- Le filtre d'importance est tenu par un assistant personnel simulé, que l'on briefe et qui peut se tromper.
- Une saison peut se jouer en dix heures ou en trois cents.
- Les matchs se regardent en temps réel ou en accéléré. Les décisions se prennent toujours sans pause en mode réaliste.

### Niveaux d'information

- **Réaliste** : le mode de référence, sans aucune valeur révélée.
- **Assisté** : le staff exprime ses estimations sous forme de fourchettes chiffrées, pour ceux qui préfèrent des repères.
- **Analyse** : hors carrière, le journal causal et les valeurs réelles deviennent consultables, pour comprendre après coup pourquoi une saison a tourné ainsi.

### Apprendre le jeu

- Pas de didacticiel plaqué. Un adjoint expérimenté explique ce qu'il fait et pourquoi.
- Les diplômes d'entraîneur servent de parcours d'apprentissage : chaque module enseigne un système du jeu.
- Débuter dans un club amateur réduit naturellement le nombre de systèmes à maîtriser.

### Lisibilité

- Visualisations de données du niveau des meilleurs outils professionnels.
- Résumés rédigés par le staff, dont la qualité dépend de celui qui les écrit.
- Historique complet et interrogeable de tout ce que le joueur a su, vu et décidé.

### Sauvegardes

- En mode réaliste, une seule ligne de temps, sans retour en arrière.
- Les autres modes autorisent les sauvegardes multiples et les bifurcations.

### Accessibilité

- Lecture d'écran, commande vocale intégrale, sous-titrage, contrastes, modes pour les déficiences de vision des couleurs.
- Commandes adaptées à une main, à un contacteur, au regard.
- Toutes les langues, y compris pour les voix générées.
- Réglage de la densité d'information pour les joueurs qui fatiguent vite.

### Supports

- Ordinateur, console, tablette, téléphone, réalité virtuelle, avec une même partie poursuivie de l'un à l'autre.
- En réalité virtuelle, le joueur se tient réellement au bord du terrain, dans le vestiaire ou face aux journalistes.
- En option, le président appelle sur le vrai téléphone du joueur.

## 26. Modes de jeu et multijoueur

Le même monde se joue depuis n'importe quel poste, à n'importe quelle époque, seul ou à plusieurs milliers.

### Carrière de manager

- Départ à la date du jour, dans l'état exact du football réel.
- Départ comme entraîneur installé, comme chômeur, comme éducateur bénévole ou comme joueur en fin de carrière qui prépare sa reconversion.

### Départs historiques

- N'importe quelle date depuis la codification du jeu en 1863.
- Joueurs, clubs, règles, ballons, terrains, salaires et mœurs de l'époque : pas de remplaçants, pas de cartons, voyages en train, joueurs qui travaillent à l'usine.
- Le monde évolue ensuite librement. Le professionnalisme, la télévision ou la libre circulation des joueurs peuvent arriver plus tôt, plus tard ou autrement.

### Autres carrières

- **Joueur** : vivre une carrière de l'intérieur, choix de vie et décisions sur le terrain.
- **Directeur sportif, président, propriétaire** : bâtir un club sans s'asseoir sur le banc.
- **Agent** : constituer un portefeuille, négocier, conseiller des carrières.
- **Recruteur, analyste, préparateur physique, médecin** : exercer un métier du staff.
- **Arbitre** : gravir les échelons, sifflet en main.
- **Journaliste** : enquêter, cultiver ses sources, écrire.
- **Dirigeant d'instance** : présider une ligue ou une fédération, réformer une compétition.
- Le joueur peut changer de métier au cours d'une même vie simulée.

### Créer un club

- Fonder un club dans sa propre commune, déposer les statuts, trouver un terrain, des bénévoles et quinze licenciés.
- Choisir un nom, des couleurs, un écusson, et démarrer au dernier échelon.

### Scénarios

- Situations de départ imposées : reprendre un club à huit journées de la fin, sauver un club en redressement, gérer une génération dorée.
- Uchronies : un arrêt de justice qui n'a pas eu lieu, une catastrophe évitée, un transfert célèbre qui se fait ailleurs.

### Laboratoire

- Modifier une loi du jeu, un règlement ou un paramètre économique, puis laisser tourner cinquante ans.
- Rejouer un même match des milliers de fois pour mesurer la part du hasard.
- Mode observateur : regarder le monde vivre sans y tenir aucun rôle.

### Monde persistant partagé

- Un monde unique où des milliers d'humains occupent des postes réels, parmi les agents simulés.
- Dans un même club, un humain préside, un autre dirige le sportif, un troisième entraîne, un quatrième recrute.
- Des humains sont agents, arbitres, journalistes, sélectionneurs.
- Négociations, conférences de presse et causeries entre humains se font à la voix, en direct.

### Gestion du temps à plusieurs

- Mondes à différentes cadences, dont un monde en temps réel strict : une saison y dure un an.
- Doublure : en l'absence du joueur, un modèle entraîné sur ses décisions passées tient le poste dans son style.
- Mandats donnés à la doublure : ce qu'elle peut décider seule, ce qui attend le retour du joueur.

### Formats restreints

- Ligue privée entre amis, dans un monde copié ou dédié.
- Coopération à deux sur un même banc, l'un entraîneur principal, l'autre adjoint.
- Compétition organisée : effectifs tirés au sort ou choisis à tour de rôle, saisons courtes, classement.

### Partage

- Les matchs d'un joueur sont diffusables et regardables par d'autres, avec commentaire généré.
- Un monde peut être publié : quelqu'un d'autre le reprend en 2090, avec toute son histoire.

## 27. Données, éditeur et communauté

Le monde de départ est une copie exacte du football réel, tout y est modifiable, et le moteur est ouvert au point de servir d'outil de recherche.

### Licences intégrales

- Toutes les compétitions, tous les clubs, tous les joueurs, hommes et femmes, de tous niveaux.
- Visages, voix, maillots, écussons, stades, sponsors, diffuseurs, chants de supporters.
- Instances, trophées, arbitres, journalistes et médias sous leur vrai nom.

### La base de départ

- Chaque personne réelle du football y figure, du capitaine de sélection au gardien remplaçant d'un club de district.
- Les capacités sont inférées de la vidéo et du tracking de tous les matchs réellement joués, complétés par un réseau mondial d'observateurs.
- Mise à jour continue : blessures, transferts, formes et classements du jour.
- Mode miroir : la partie suit le monde réel en direct, et le joueur choisit l'instant où elle s'en détache.

### Respect des personnes réelles

- Les données sportives publiques sont reproduites fidèlement.
- La vie privée, la santé et la personnalité des personnes réelles ne sont jamais présentées comme des faits. Elles sont générées de façon plausible, sauf accord explicite de l'intéressé.
- Les mineurs réels bénéficient d'une protection renforcée : identité masquée par défaut.
- Les événements sombres du chapitre 23 ne visent jamais nommément une personne réelle au départ de la partie.

### Archives

- Toute l'histoire réelle : feuilles de match, effectifs, classements, transferts, images disponibles.
- Ces archives alimentent les départs historiques et la mémoire des agents.

### Éditeur total

- Individus, clubs, stades, compétitions, règlements, lois du jeu, pays, frontières, économie, climat.
- Éditeur de règlements assez expressif pour décrire n'importe quel format existant ou imaginaire.
- Générateur de mondes fictifs complets : une planète inventée, avec sa géographie, ses peuples et un siècle d'histoire footballistique déjà écrite.

### Moteur ouvert

- Outils de création identiques à ceux des développeurs.
- Modèles d'intelligence artificielle remplaçables : on peut brancher son propre entraîneur artificiel et le faire concourir.
- Stades, maillots, voix, habillages télévisés créés par la communauté.

### Accès aux données

- Export du tracking et des événements dans les formats des fournisseurs professionnels.
- Interface de programmation pour interroger le monde, lancer des simulations en lot, importer ses propres modèles d'analyse.
- Usage académique : sciences du sport, économie, sociologie disposent d'un monde expérimental reproductible.
- Usage professionnel : un club réel teste un recrutement ou un plan de match avant de le tenter.

### Transparence du modèle

- Documentation complète du moteur.
- Rapport de calibration public, comparé en continu aux données du football réel.
- En multijoueur, intégrité garantie côté serveur.

### Communauté

- Partage de séances d'entraînement, de combinaisons, de modèles de jeu, de mondes et de scénarios.
- Une tactique partagée n'est pas une recette : elle dépend des joueurs qui l'exécutent et du temps passé à l'enseigner.
- Récit de carrière généré sur demande : livre, documentaire, album de saison.

## 28. Technologies sans limites

Le jeu décrit dans ce document est irréalisable aujourd'hui : il suppose une puissance de calcul planétaire, des modèles d'esprit individuels et une connaissance du monde réel que personne ne possède. Voici ce qu'il exige.

### Ce qu'il faudrait construire

| Brique | Ce qu'elle exige | Ce qu'elle apporte au jeu |
| --- | --- | --- |
| Simulation de tous les matchs | Physique à mille pas par seconde pour chaque rencontre de la planète, en parallèle | Aucun résultat calculé par raccourci, cohérence totale du monde |
| Esprits individuels | Un modèle cognitif avec mémoire à vie pour chaque être humain simulé | Conversations libres, comportements cohérents sur des décennies |
| Corps individuels | Modèle musculo-squelettique jusqu'au niveau du tissu pour chaque pratiquant | Blessures, fatigue et gestes qui émergent de la mécanique |
| Jumeaux numériques | Scan biomécanique et tests cognitifs de chaque joueur réel consentant | Un point de départ fidèle, sans notation subjective |
| Captation mondiale | Vidéo et tracking de tous les matchs réels, district compris | Base initiale complète et calibration permanente |
| Société simulée | Démographie, économie et politique modélisées à l'échelle de l'individu | Générations de joueurs, marchés et crises qui ne doivent rien au hasard |
| Météo et aérodynamique | Modèle atmosphérique à l'échelle du stade, écoulements d'air calculés en direct | Un ballon et un vent vrais dans chaque enceinte |
| Médias générés | Chaînes de télévision, journaux et réseaux sociaux produits en continu | Un monde qui se raconte lui-même, dans toutes les langues |

### Rendu et présence

- Image indiscernable d'une retransmission réelle, avec quatre-vingt mille spectateurs tous différents.
- Affichage holographique du match sur une table, observable sous tous les angles.
- Réalité virtuelle intégrale : retour haptique, froid d'un soir de janvier, odeur de pelouse mouillée et de camphre dans le vestiaire.
- Interface neuronale directe pour ceux qui veulent supprimer l'écran.

### Lecture du joueur humain

- Compréhension de la parole dans toutes les langues et tous les accents, avec ses hésitations.
- Détection de l'émotion dans la voix : une colère feinte ne produit pas l'effet d'une colère vraie.
- Lecture de la posture et du regard par caméra. En conférence de presse, les journalistes voient que le manager évite la question.
- Mesure de la fatigue réelle du joueur, que le jeu peut intégrer à l'état de son personnage.

### Vitesse

- Le monde doit pouvoir tourner bien plus vite que le réel : un siècle en une nuit pour le mode laboratoire.
- Il doit aussi tourner en temps réel strict, sans interruption, pour le monde persistant.

### Un seul monde pour tous

- Une instance unique et permanente, partagée par tous les joueurs de la planète, où chaque poste du football mondial peut être tenu par un humain.
- Une histoire commune, que personne ne peut recharger.

### Effets de bord à assumer

- Un tel simulateur deviendrait le meilleur outil de prévision du football réel. Clubs, parieurs et diffuseurs voudraient s'en servir.
- Les jumeaux numériques posent des questions de consentement, de propriété et de vie privée sans précédent.
- Des agents simulés dotés de mémoire, d'émotions et de projets soulèvent une question morale que le jeu ne peut pas trancher seul.

### La limite qui reste

Même parfait, le jeu ne reproduit pas le football réel : il produit un football aussi vrai que le réel, qui s'en écarte dès la première seconde. C'est le but recherché. Un monde qui se contenterait de rejouer le nôtre n'aurait pas besoin de manager.
