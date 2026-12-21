# Relecture UX de l'arbre des menus (v8)

Périmètre : structure et parcours. Fichiers relus : `arbre-des-menus.md` (tout), `rubriques/00` et `rubriques/01` (extraits), `rubriques/09` (extraits), chapitre 25. Je n'ai pas relu le détail de chaque rubrique : les points marqués « à vérifier » le sont dans les fichiers de contenu.
Aucun fichier de design-interface modifié.

## A. Corrections, par gravité

### Bloquantes (un parcours clé est cassé ou incomplet)

| # | Écran | Problème | Correction proposée |
|---|---|---|---|
| B1 | Fin de saison (1.3.2, 9.4, 3.5, 15.2.3, 13.9) | Aucun écran ni message-pivot pour la fin de saison. Le bilan (1.3.2) est « à spécifier ». Les tâches (bilan du président, objectifs, tri de l'été des jeunes, contrats qui expirent, récompenses, planning d'été) sont dispersées sur 6 rubriques. Le joueur ne sait pas ce qu'il lui reste à faire. | Créer un écran « Bilan de saison » (sous 1.1 Accueil ou dans la boîte, déclenché par un arrêt de Continuer). Il liste en une page : bilan du président (1.3.2), classement final et récompenses (13.6), contrats arrivant à terme (3.5.1), tri de l'été (9.4), budget de la prochaine saison (11.9). Chaque ligne ouvre l'écran concerné. Une liste « à faire avant la reprise » alimente 0.8.1. |
| B2 | 0.5.3 Conseils de l'adjoint, 19.2.5 | Le premier lancement repose sur un format « à spécifier » (question 23). Rien ne dit quels écrans l'adjoint commente, ni dans quel ordre, ni comment reprendre une aide désactivée. | Spécifier une liste courte et ordonnée de 6 à 8 conseils, chacun déclenché par la première ouverture d'un écran (pas par un tutoriel linéaire). Le premier jour, un message de M. Valiot dans la boîte donne trois actions : voir l'effectif, régler la composition, continuer. Ajouter dans 0.5.3 un bouton « Revoir les conseils ». |
| B3 | 11.3 Négociation, accès | Le chemin vers la négociation est indirect : « Recrutement > joueur > Faire une offre » (3 clics) alors que Transferts contient 11.3. Un joueur qui ouvre Transferts ne voit pas comment commencer. 11.3 n'a pas d'entrée sans joueur. | Dans 11.1 et 11.2, mettre un bouton « Nouvelle opération » qui ouvre la recherche (10.2) avec retour. Dans toute fiche joueur observé (17.2), « Faire une offre » ouvre 11.3 pré-rempli. Dans 11.3, si aucun joueur n'est choisi, afficher la liste de suivi (10.3), pas un écran vide. |

### Importantes

| # | Écran | Problème | Correction proposée |
|---|---|---|---|
| I1 | Menu gauche (§4, question 2) | 15 entrées au menu gauche (Vue d'ensemble, Boîte, Effectif, Dynamique, Tactique, Entraînement, Staff, Médical, Jeunes, Recrutement, Transferts, Calendrier, Compétitions, Statistiques, Club) : c'est beaucoup, et la boîte est aussi dans la barre haute. | Garder 15 si Raphaël le valide, mais regrouper visuellement en 4 blocs séparés par un filet : « Mon équipe » (Effectif, Dynamique, Tactique, Entraînement, Médical, Jeunes), « Le marché » (Recrutement, Transferts), « Le monde » (Calendrier, Compétitions, Statistiques), « Le club » (Staff, Club). Retirer « Boîte de réception » du menu gauche : elle reste dans la barre haute (même cible, un seul chemin). À VALIDER PAR RAPHAËL. |
| I2 | Noms de menu | Plusieurs noms sont ambigus pour un joueur de jeux de gestion : « Dynamique » (le vestiaire ?), « Vue d'ensemble » repris dans 8 rubriques, « Prêts » en double (3.4 et 11.6), « Discipline » en double (4.4 et 13.8), « Incidents » (4.5, 16.6), « Marché » (11.8) et « Mercato » (10.7) quasi homonymes, « Rapports » (3.7, 10.6) en double. | Renommer : « Dynamique » devient « Vestiaire » ; « Mercato » (10.7) devient « Où chercher » ; « Marché » (11.8) devient « Actualité du marché » ; « Prêts » (3.4) devient « Joueurs prêtés » et 11.6 « Propositions de prêt » ; 13.8 devient « Sanctions de la compétition » ; 3.7 devient « Avis sur l'effectif » ; 10.6 reste « Rapports de recrutement ». Pour « Vue d'ensemble », titre de page = nom de la rubrique (« Effectif — résumé »). |
| I3 | Blessure : 8.1 / 8.2 | Le parcours n'est pas écrit : une blessure arrive par message (2.9) ou arrêt de Continuer (0.8.2), mais le lien direct vers 8.2.1 n'est pas explicite. Le joueur blessé est aussi visible en 3.2.1 sans lien vers l'infirmerie. Les chemins sont donc au moins 4. | Un seul chemin canonique : message « Blessure » > bouton « Ouvrir la fiche médicale » (8.2.1). Dans 3.2.1, un joueur indisponible porte un lien « voir la blessure » qui ouvre 8.2.1. L'Accueil a une ligne « Infirmerie » (déjà prévue) avec le même lien. |
| I4 | 5.x Tactique (12 onglets) | 12 sous-onglets dont trois « (+) » (Composition, Familiarité, Essais). Une rangée de 12 onglets est lourde, et « Composition » (le plus utilisé) est en 2e position, après une vue d'ensemble. | Ordre des onglets selon la fréquence : Composition, Plans de match, Préparation adverse, puis Philosophie, Structures, Rôles, Phases de jeu, Coups de pied arrêtés, puis Comportements, Familiarité, Essais et partage. Ouvrir par défaut sur Composition les jours de match (pas sur Vue d'ensemble). Raphaël critiquant les clics : regrouper les 5 derniers sous un onglet « Avancé ». |
| I5 | 0.8 Continuer et 0.8.1 | La question 15 (décisions bloquantes) est ouverte. Le libellé dynamique est bon, mais « Décider (n) » masque « Continuer » : un joueur qui veut passer ne le trouve pas. | Garder « Continuer » toujours lisible. Le compteur de décisions s'affiche en pastille à côté (« Continuer · 2 décisions »). Clic = fenêtre 0.8.1 avec « Continuer quand même ». Valider l'option recommandée (non bloquant). |
| I6 | 13.x Compétitions | 10 sous-onglets. Classement, Calendrier, Résultats, Statistiques sont des vues voisines de 1.1, 12.2 et 14.x. | Doublons : « Calendrier » existe en 12 et en 13.3 ; « Statistiques » en 14 et en 13.5. Dire clairement : 13.3 = calendrier de la compétition, 12 = calendrier du manager (avec liens croisés), et 13.5 = classements de buteurs et passeurs du monde, pas d'analyse. Renommer 13.5 « Meilleurs joueurs ». |
| I7 | Fenêtre de transferts (11.1.1 « Dernier jour ») | L'écran est « à spécifier » (question 23). C'est pourtant le moment le plus tendu. | Spécifier avant maquette : liste des opérations non terminées avec échéance de l'heure, boutons « Relancer », « Abandonner », « Confier à l'adjoint » (délégation en dernier recours), et un arrêt de Continuer à chaque événement. |
| I8 | 0.6.2 et 0.5.4 : accessibilité | Bien présente (taille du texte, contrastes, daltonisme, clavier). Mais elle n'est pas proposée à l'entrée dans le jeu : 19.2.5 ne cite pas l'accessibilité. | Ajouter à 19.1 (menu principal) un accès direct « Options > Accessibilité », et à 19.2.5 un bloc « Lisibilité » (taille du texte, daltonisme) avec aperçu immédiat. Un joueur daltonien doit voir l'option avant d'entrer dans le jeu. |

### Mineures

| # | Écran | Problème | Correction proposée |
|---|---|---|---|
| M1 | §5, tableau des clics | « Faire une offre » = 3 clics sans compter le choix du joueur dans la recherche : en réalité 4 (Recrutement > Recherche > joueur > Faire une offre). « Qui est blessé » dit 2 mais sans passer par l'Accueil, il en faut 2 au mieux. | Corriger le tableau : compter le chemin réel. Ajouter les lignes absentes : composition du match (2), budget transferts (2), état d'un joueur à renouveler (2), résultat du dernier match (0 ou 1), prochain adversaire (0 ou 2). |
| M2 | 1.4 Promesses, 1.5 Relations | Promesses (registre), Relations (état avec président, joueurs, agents) et 4.3 Entretiens, 11.7 Agents, 11.10 Relations entre clubs forment 5 lieux sur le thème « relations ». | Dire en tête de chaque écran ce qu'il contient et renvoyer aux autres. Garder la séparation : 1.5 = lecture rapide, 4.x = actions. |
| M3 | 2.1 à 2.7 | 7 catégories de boîte en plus des dossiers : la catégorie « Toutes » + 6 filtres suffisent, mais « Joueurs et agents » et « Médias » (ajoutés) ne sont pas dans les images de référence. | Garder. Ajouter un filtre « Décisions » (équivalent de 2.8) en première position, pour éviter qu'un joueur cherche le dossier dans un autre niveau. |
| M4 | 14.x Statistiques | 12 sous-onglets (niveaux 1, 2, 3 mélangés dans une seule rangée). | Présenter en trois groupes étiquetés « Lire » (14.1, 14.2), « Explorer » (14.3 à 14.8), « Construire » (14.9 à 14.12). Masquer le groupe « Construire » au niveau d'information Mots. |
| M5 | Numérotation | Pas de rubrique 18 (assumé). Sans conséquence pour le joueur, mais risque d'erreur dans les fichiers. | Renuméroter ou ajouter une note dans chaque fichier. |
| M6 | 0.6.5 Sauvegardes et 19.3 | Doublon : sauvegarde dans les réglages et dans « Charger ». | Réglages = options (libre / ligne de temps). Charger = liste des parties. Un lien dans chaque sens. |

## B. Contrôle des cinq critères demandés

1. Clics : l'objectif 2-3 clics tient pour l'information courante. Exceptions à corriger : négociation (B3, M1), Tactique (I4).
2. Rubriques : pas de manque grave sauf « bilan de saison » (B1). Doublons de noms : I2, I6, M2.
3. Parcours : détaillés en section C. Faibles : fin de saison, fenêtre de transferts, premier lancement.
4. Délégation (7.2, bandeau « Confié à M. Valiot », 5.9.3) : bien présente. Accessibilité (0.6.2, 0.5.4) : présente, mais à exposer plus tôt (I8). Le doc (ch. 25) ne délègue que entraînement, amicaux, contrats des jeunes, presse ; l'arbre ajoute « couches tactiques » (7.2.2) : conforme à ch. 25 (« chaque couche peut être confiée à l'adjoint »).
5. « Aucune vérité affichée » : cohérent, avec les questions 3 à 8 et 21 bien listées. Vigilance : la ligne « Installations : Niveau 3 sur 5 » (question 21) ressemble à une note, à trancher en faveur d'une phrase signée sans « sur 5 » ; et 14.x (centiles, nuage de points) doit rester en fourchettes au niveau Mots.

## C. Parcours déroulés clic par clic

### 1. Premier lancement
1. Lancer le jeu : menu principal (19.1). Clic « Nouvelle carrière ».
2. 19.2.1 Monde : choisir le monde (défaut proposé). « Suivant ».
3. 19.2.2 Manager : nom, profil. « Suivant ».
4. 19.2.3 Point de départ : choisir un club (liste sans classement par force). « Suivant ».
5. 19.2.4 Entretien d'embauche : 3 ou 4 questions du président ; les réponses deviennent des engagements. Accepter le contrat.
6. 19.2.5 Réglages de départ : information (Mots par défaut), accessibilité (à ajouter, I8), délégations, aides de l'adjoint.
7. 19.2.6 Récapitulatif : « Commencer ». Total : environ 8 clics, sans tutoriel.
8. Arrivée sur l'Accueil (1.1). Un message de M. Valiot (B2) donne trois actions.
9. Le joueur clique « Continuer » : si la composition est vide, 0.8.1 avertit ; il va en 5.2 (2 clics) et revient.
Où il peut se perdre : le choix de club (trop de clubs) et l'entretien d'embauche (engagements pris sans comprendre). Réponse : l'adjoint rappelle que les réponses deviennent des engagements.

### 2. Un jour sans match
1. Accueil (0 clic) : voir le message en attente, l'infirmerie, le prochain match.
2. Clic sur l'icône boîte (1) : lire les messages ; décision éventuelle (réponse dans le message).
3. Entraînement (2 : Entraînement > créneau) si une séance doit changer, ou laisser faire.
4. « Continuer » (1) : avance jusqu'au prochain événement. Si 0.8.1 s'ouvre, traiter ou « Continuer quand même ».
Total typique : 2 à 4 clics. Délégation : entraînement confié à l'adjoint, zéro clic.

### 3. Un jour de match
1. La veille : entrée « Match » dans le menu (sous Calendrier). Le bouton principal devient « Aller au vestiaire ».
2. Clic « Aller au vestiaire » : 16.1 Avant le match. Composition finale (16.1.1), rapport d'avant-match (16.1.2), causerie (16.1.3, cinq tons).
3. « Entrer sur la pelouse » : 16.2. Terrain 2D, consignes criées, remplacements, changement de plan. Pause autorisée (sauf mode réaliste).
4. « Reprendre » après la mi-temps (16.3 : synthèse de l'analyste, deux actions sur quatre).
5. Fin : 16.5 causerie d'après-match, conférence de presse (2.10, délégable), rapport de match.
6. Retour à l'Accueil.
Total hors décisions tactiques : 4 clics. À vérifier : le jour de match, l'onglet Tactique ouvre sur Composition (I4).

### 4. Une négociation de transfert (achat)
1. Recrutement > Liste de suivi (2 clics) ou barre de recherche (1).
2. Clic sur le joueur : fiche observé (17.2). Lire le rapport signé.
3. « Faire une offre » : 11.3 Négociation, pré-rempli (3 clics au total depuis la liste, 4 depuis la recherche).
4. 11.3.1 club : proposer un prix, le club répond en mots. 11.3.2 conditions personnelles : salaire, durée, agent.
5. 11.3.3 vue d'ensemble : vérifier, « Envoyer ».
6. Réponses par message (2.3 Recrutement), dossier suivi en 11.2.
7. Visite médicale (8.4) : lire la fragilité, signer, renégocier ou renoncer.
Où il peut se perdre : entre Recrutement et Transferts (B3). Réponse proposée : bouton « Nouvelle opération » et lien depuis la fiche. Délégation : non pour les achats (question 18).

### 5. Une blessure
1. Arrêt de Continuer (0.8.2) : message « Blessure » dans la boîte.
2. Ouvrir le message (1 clic), « Ouvrir la fiche médicale » (2 clics) : 8.2.1, diagnostic en fourchette, signé du médecin.
3. Choisir : repos, opération (8.2.3), ou retour anticipé (8.2.2) avec risque en mots.
4. Retour à la composition (5.2) si le joueur était titulaire : indisponible signalé.
Total : 3 à 4 clics. L'infirmerie (8.1) reste accessible depuis l'Accueil (0 clic).

### 6. La fenêtre de transferts
1. Message d'ouverture de fenêtre (boîte). Transferts > Vue d'ensemble (11.1, 1 clic) : échéances, dossiers en cours, budget.
2. Chaque opération : 11.2 Dossiers en cours > dossier (2 à 3 clics). Offres reçues (11.4) et Ventes (11.5) traitées par message.
3. Continuer s'arrête à chaque réponse, à l'avant-dernier jour, puis au dernier jour (11.1.1, à spécifier : I7).
4. Fin de fenêtre : bilan du marché (11.9 budget et engagements).

### 7. La fin de saison
1. Arrêt de Continuer après la dernière journée : message-pivot (B1, à créer).
2. Écran « Bilan de saison » : bilan du président (1.3.2), classement et récompenses (13.6), contrats à terme (3.5.1).
3. Tri de l'été (9.4) : conserver ou libérer les jeunes. Passage chez les pros (9.5).
4. Renouvellements (3.5, 11.2 pour les négociations) et planification (3.6).
5. Nouvelle saison : calendrier (12.1), planning d'été (6.1), puis « Continuer ».
Aujourd'hui ce parcours n'existe que sous forme de fragments : correction B1 prioritaire.

## D. Points à valider par Raphaël
- I1 : regroupement du menu en 4 blocs et retrait de la boîte du menu gauche (elle resterait dans la barre haute).
- I2 : renommages proposés.
- I4 : Tactique, ordre des onglets et onglet « Avancé ».
- B1 : création de l'écran « Bilan de saison ».
