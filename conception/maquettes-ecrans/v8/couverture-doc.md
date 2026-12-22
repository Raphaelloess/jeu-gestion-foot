# Couverture du doc « Version indépendant » par l'arbre des menus (v8)

Date : 2026-12-22. Lecture seule : aucun fichier existant modifié.
Comparé : `arbre-des-menus.md`, `contenu-des-ecrans.md`, `rubriques/00` à `09` face aux chapitres 00 à 29 de `conception/version-independant/`.
Méthode : pour chaque chapitre, j'ai listé les points qui demandent un écran, une action ou une information à montrer (je groupe les phrases voisines en un point). COUVERT = retrouvé noir sur blanc dans l'arbre ou ses rubriques. PARTIEL = présent mais incomplet, ou écarté par une décision en attente. ABSENT = introuvable. Le découpage en « points » est mon jugement : les totaux sont des ordres de grandeur fiables, pas un compte officiel.
Ignorés : moteur de match pur, données internes sans écran, tests d'équilibre (ch. 28 : aucun point d'interface ; ch. 0 : introduction).

## 1. Tableau par chapitre

| Ch. | Sujet | Points | Couverts | Partiels | Absents |
|---|---|---|---|---|---|
| 1 | Vision et principes | 4 | 4 | 0 | 0 |
| 2 | Monde simulé | 6 | 5 | 1 | 0 |
| 3 | Modèle du joueur | 15 | 9 | 4 | 2 |
| 4 | Autres acteurs humains | 11 | 10 | 1 | 0 |
| 5 | Manager, carrière | 12 | 12 | 0 | 0 |
| 6 | Tactique | 27 | 27 | 0 | 0 |
| 7 | Moteur de match (affichage seulement) | 7 | 4 | 0 | 3 |
| 8 | Jour de match | 15 | 15 | 0 | 0 |
| 9 | Entraînement | 12 | 12 | 0 | 0 |
| 10 | Médecine | 8 | 8 | 0 | 0 |
| 11 | Recrutement | 20 | 19 | 1 | 0 |
| 12 | Transferts, contrats, agents | 45 | 36 | 5 | 4 |
| 13 | Jeunes | 11 | 10 | 1 | 0 |
| 14 | Vestiaire | 15 | 15 | 0 | 0 |
| 15 | Finances | 15 | 15 | 0 | 0 |
| 16 | Gouvernance | 10 | 10 | 0 | 0 |
| 17 | Infrastructures | 4 | 4 | 0 | 0 |
| 18 | Médias | 10 | 9 | 1 | 0 |
| 19 | Supporters | 8 | 7 | 1 | 0 |
| 20 | Compétitions | 7 | 7 | 0 | 0 |
| 21 | Sélections nationales | 4 | 3 | 0 | 1 |
| 22 | Football féminin | 3 | 2 | 1 | 0 |
| 23 | Zones d'ombre | 5 | 4 | 1 | 0 |
| 24 | Monde vivant, histoire | 9 | 4 | 3 | 2 |
| 25 | Interface, délégation | 12 | 12 | 0 | 0 |
| 26 | Modes de jeu | 7 | 7 | 0 | 0 |
| 27 | Données, éditeur | 8 | 7 | 0 | 1 |
| 29 | Analyse et statistiques | 17 | 16 | 1 | 0 |
| **Total** | | **327** | **293 (90 %)** | **21 (6 %)** | **13 (4 %)** | 

## 2. Points PARTIELS (21)

| Ch. | Ce que dit le doc | Ce que l'arbre a | Où le compléter |
|---|---|---|---|
| 2 | « La hiérarchie de statut des clubs est recalculée chaque saison » | 17.3 ne montre ni statut ni hiérarchie du club | 17.3 et 13.1 : une phrase signée « club tremplin / établi / en déclin » |
| 3 | Six traits de caractère (ambition, professionnalisme, loyauté, tempérament, leadership, résistance à la pression) | Seul le leadership est cité (17.1 Résumé > contexte) ; le reste n'apparaît qu'« en mots dans les rapports » | 17.1 Résumé : panneau « Caractère » en mots signés, avec niveau de connaissance (« pas encore perçu » tant que non observé) |
| 3 | Trois motivations classées (temps de jeu, argent, titres, stabilité) | Révélées par l'entretien (10.8, 11.3.2), sans panneau à demeure | 17.1 et 17.2 Contexte : « Ce qui compte pour lui » (mots, ou « pas encore su ») |
| 3 | Gardien : jeu au pied et jeu haut, attributs à part entière | La fiche joueur ne parle que de Technique / Mental / Physique | 17.1 Résumé : colonne « Gardien » pour les gardiens |
| 3 | Plan de carrière, clubs de cœur, attachement (club, ville, entraîneur), adaptation, rapport à l'argent | Seul le risque d'adaptation est montré (17.2 Contexte) | 17.1 et 17.2 Contexte : « Où il veut aller », « Attaches » (appris par l'entretien ou l'agent) |
| 4 | « Entre joueurs, seuls les conflits déclarés sont enregistrés » | 4.5 liste des incidents ; pas de vue « conflits déclarés » | 4.2 ou 4.5 : sous-liste « Conflits déclarés » |
| 11 | Couverture complète des statistiques dans les divisions suivies, chiffres de base ailleurs, « abonnement payant par championnat » | 10.2.2 le mentionne mais marque « à spécifier » l'affichage de l'abonnement | 10.2.2 : bandeau de couverture par championnat + écran d'abonnement (À VALIDER PAR RAPHAËL : l'abonnement existe-t-il en jeu, avec quel prix ?) |
| 12 | « La fourchette de l'adjoint, plus ou moins juste » pour lire le marché | Écartée par la règle « seul prix visible = offre » ; remplacée par des mots (question 4, non tranchée) | 11.8 : « Lecture de l'adjoint » en mots, ou fourchette. À VALIDER PAR RAPHAËL (question 4) |
| 12 | « Demander un prix au club vendeur renseigne, mais révèle son intérêt » | Pas d'action « Demander un prix » ; le prix n'apparaît qu'après une offre (11.3) | 11.2.1 ou 17.3 : action « Demander un prix » avec avertissement « révèle votre intérêt » |
| 12 | Hiérarchie de statut des clubs, club tremplin, club de cœur, année de tournoi (plans de carrière) | Politique de recrutement du club en mot (17.3) ; rien sur le statut | 17.3 + 17.1 Contexte (voir ligne ch. 2) |
| 12 | Permis de travail (points), clause libératoire obligatoire, mineurs, interdiction du transfert international avant un âge | 13.7 cite quotas, fenêtres, effectif inscrit ; pas ces trois règles | 13.7 Règlement : trois lignes de plus ; 11.1 Fenêtre : rappel des règles du pays |
| 12 | Solidarité et indemnité de formation pour un jeune signé libre ou en fin de contrat | Solidarité vue dans le « produit net » (11.4) ; l'indemnité de formation n'est nulle part | 3.5.1 Échéances (jeune en fin de contrat) et 11.3.3 (coût complet) |
| 13 | Les clubs riches approchent les meilleurs jeunes avant leur premier contrat | 9.5 traite du moment du premier contrat, pas de l'approche d'un club riche | 9.5 + 2.9.3 : événement « un grand club approche X » |
| 18 | Commentaire de match (texte à gabarits) | Prévu seulement dans le fil d'actualité (15.6.1) | 16.2.1 : bandeau de commentaire sous le terrain ; 16.5.3 : fil du match en texte |
| 19 | Le public pendant le mercato : attend des recrues à la hauteur des ventes, vente d'un favori à un rival coûte cher | 15.5 a favoris et réactions, rien sur l'attente liée à la fenêtre | 15.5 : ligne « Attentes du mercato » ; 11.1 Fenêtre : avertissement avant de vendre un favori |
| 22 | Football semi-professionnel : moins de créneaux d'entraînement dans les divisions basses | 6.1 parle de « 1 ou 2 créneaux » sans lier au statut du club | 6.1 : nombre de créneaux dicté par le statut, avec phrase d'explication |
| 23 | « Chaque compromission ajoute un risque d'enquête, qui peut éclater plusieurs saisons plus tard » | Événements à choix (2.9.3) ; aucun suivi visible des « traces » | À VALIDER PAR RAPHAËL : trace cachée (message de surprise plus tard) ou rappel signé de l'adjoint ; si visible : 1.2.2 Réputation ou 1.5 Relations |
| 24 | Marché des entraîneurs : licenciements, embauches, ascension | Aucun écran ; seulement le fil d'actualité en filigrane | 15.6.1 (filtre « entraîneurs ») ou 13.1 (nouveaux entraîneurs de la division) |
| 24 | Réputation des clubs et des divisions qui évolue | Non montrée (voir ch. 2) | 17.3, 13.1 |
| 24 | Mémoire : cinq à dix faits marquants par joueur et par club, repris dans les textes et entretiens | Pas de panneau ; 17.1 Historique liste blessures, sanctions, entretiens | 17.1 Historique et 17.3 : « Faits marquants » |
| 29 | « Valeur comptable, coût annuel et valeur estimée de chaque joueur » | « Valeur estimée » supprimée (question 6) ; garde valeur comptable et coût annuel | 14.8 : laisser tel quel. Contradiction interne du doc : ch. 1 et ch. 12 (« le marché n'affiche aucune valeur ») s'opposent à ch. 29. À VALIDER PAR RAPHAËL |

## 3. Points ABSENTS (13)

| Ch. | Ce que dit le doc | Où le placer |
|---|---|---|
| 3 | « Une douzaine d'événements personnels possibles » (vie du joueur) | 2.9.3 Événement à choix, type « joueur » ; trace dans 17.1 Historique. Rappel : « la vie privée » est hors périmètre ch. 14 : limiter aux événements listés dans la liste du ch. 3 |
| 3 | Automatismes : familiarité entre titulaires voisins, groupes de rotation et circuits | 5.11 (nouvelle ligne 5.11.3 « Automatismes par paire », en mots) ; 4.6 pour les paires qui s'entendent mal |
| 7 | Affichage : « temps forts choisis selon le danger de l'action » | 16.2.1 : option de vitesse « Temps forts seulement » (réglage 0.6.3) |
| 7 | Affichage : ralenti | 16.2.1 et 16.7 : bouton « Ralenti » sur une action |
| 7 | Affichage : calques d'analyse (lignes du bloc, options de passe, déclenchements de pressing) | 16.2.1 et 16.7 : sélecteur de calques ; en lien avec 14.9 |
| 12 | Accord de principe : clubs d'accord sur les grandes lignes, détails à négocier, tout peut encore tomber | 11.2.1 : étape intermédiaire « Accord de principe » ; 11.3 : statut du dossier |
| 12 | Vente conditionnée : un club ne vend que s'il trouve un remplaçant ; effet domino entre affaires | 11.4 et 11.2.1 : condition « sous réserve d'un remplaçant » ; 11.1 : mention « dépend d'une autre affaire » |
| 12 | Net et brut : taux d'imposition par pays, ce que le joueur touche réellement ; référence de marché de l'agent | 11.3.2 : ligne « Ce qu'il touche, ce que coûte le club » ; l'agent compare au salaire du poste (3.5.2) |
| 12 | Joueur sans club : ses exigences baissent de mois en mois | 10.7 Mercato (joueurs libres) et 11.3.2 : phrase signée « ses exigences baissent » |
| 21 | Nationalité sportive : un binational choisit une fois pour toutes à sa première sélection | 17.1 Résumé (nationalités, choix fait ou pas) et 13.10 |
| 24 | Méta : popularité de chaque orientation de jeu dans le monde, qui suit ses résultats | 14.5 Adversaires ou 14.6 : « Tendances du championnat » en mots. À VALIDER PAR RAPHAËL : visible ou interne ? |
| 24 | Temple de la renommée ; page de résumé par saison | 15.7 Histoire : onglets « Temple de la renommée » et « Résumé de la saison » (aussi dans 1.6.1) |
| 27 | Résultats des tests de plausibilité publiés avec chaque version | 19.6 Laboratoire ou 19.11 Options > « À propos » |

## 4. Remarques de fidélité (hors couverture)

- Aucun retour du hors-périmètre repéré : pas de 3D, de licence, de jeu en ligne, de vie personnelle du manager, de poste hors entraîneur principal (sélectionneur lu seulement, 13.10 : conforme ch. 21), de langage naturel (0.6.7 est une option, ch. 18).
- Deux écarts assumés, déjà listés dans la section 6 de l'arbre : les prix (questions 4 à 6) et les « notes des joueurs » en mots (question 7). Ce sont des choix pour tenir la règle « aucune vérité affichée », pas des oublis.
- Des écrans existent mais leur contenu reste « à spécifier » (11.1.1, 0.5.3, 19.4, 19.8, 19.10, 3.3). Ils comptent ici comme couverts pour le chapitre : c'est le contenu qui manque, pas l'écran.
- Les tableaux de la fiche joueur (17.1) restent la zone la plus faible face au ch. 3 : caractère, motivations, gardien, attaches.
- Tablette (ch. 25 : « plus tard ») : sans écran, normal.

## 5. Verdict

L'arbre couvre environ 90 % des points d'interface du doc (293 sur 327), avec 21 points partiels et 13 absents, tous petits ou périphériques.
Les trous se concentrent sur la fiche joueur (ch. 3), les finesses de négociation (ch. 12 : accord de principe, vente conditionnée, net et brut) et l'affichage du match (ch. 7 : ralenti, temps forts, calques).
À faire valider par Raphaël : abonnement statistiques (ch. 11), fourchette de l'adjoint (question 4), traces des zones d'ombre (ch. 23), méta visible ou non (ch. 24), contradiction « valeur estimée » ch. 29 contre ch. 1 et 12.
