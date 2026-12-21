# Propositions UX : ce qui manque (confort, personnalisation, modes, accessibilité)

Base : arbre v8 + ch. 25, 26, 27. Sans recherche web ; appui sur ce que les joueurs de Football Manager, Championship Manager, F1 Manager, OOTP et Motorsport Manager réclament. Classées par intérêt décroissant. Aucune ne montre de note, étoile, jauge ou valeur marchande. Toutes sont à valider par Raphaël (le doc ne les prévoit pas).

Déjà couvert, donc non proposé : raccourcis clavier (0.5.4), mesures et alertes statistiques (14.10), journal des changements tactiques (14.12), modèles de semaine (6.1.2), import/export tactique (5.12), éditeur hors partie (19.9), défis, observateur, laboratoire.

---

## 1. Bloc-notes et annotations personnelles
- **Résumé** : une note libre attachable à un joueur, un club, un adversaire, un message ou un match. Toutes les notes sont réunies dans une page unique, cherchables.
- **Argument** : le joueur « carnet à la main » de FM note ses idées hors du jeu faute d'outil. Profite au joueur long terme et à l'immersion (le manager a un carnet).
- **Place** : bouton « Note » dans toutes les fiches (17.x) et messages (2.9) ; page « Mes notes » dans Vue d'ensemble (1.7, nouveau) ; incluse dans la recherche 0.2.
- **Coût** : petit. **Risque** : aucun (texte du joueur, pas une vérité du jeu). Ne pas proposer de tags « bon/mauvais » automatiques.

## 2. Continuer paramétrable et simulation partielle
- **Résumé** : choisir où s'arrête Continuer (prochain match, date précise, fin de fenêtre) et quels événements l'interrompent. Pour un match : voir tout, résumé des temps forts, ou « jusqu'à la 60e minute », sans quitter la partie.
- **Argument** : la longueur d'une saison (8 à 20 h) est la plainte n°1 des jeux du genre. Le joueur pressé gagne du temps, le joueur immersif garde tout.
- **Place** : 0.8 (menu au clic droit ou flèche sur Continuer), 0.6.3 (réglages match), 16.2.
- **Coût** : moyen. **Risque** : le moteur doit produire le même résultat quel que soit l'affichage choisi (le résumé n'est qu'une vue du match déjà simulé, jamais un autre tirage).

## 3. Rappels et alertes personnalisés (« Me prévenir si… »)
- **Résumé** : le joueur crée ses règles hors statistiques : « un contrat de mon effectif entre dans ses 6 derniers mois », « un joueur suivi devient libre », « un joueur de la liste dépasse 3 matchs sans jouer ». Plus des rappels datés posés à la main.
- **Argument** : évite de tout surveiller ; réclamé sur FM (« remind me »). Profite au joueur qui gère beaucoup de dossiers.
- **Place** : Réglages > Alertes (0.6.8) ; création rapide depuis une fiche ; résultats dans la boîte (catégorie « Mes alertes », 2.x) et dans 12.4 Échéances.
- **Coût** : moyen. **Risque** : faible, si les alertes ne portent que sur des faits du jeu (dates, minutes jouées, statuts) et jamais sur un niveau caché.

## 4. Journal des décisions et de leurs suites
- **Résumé** : le jeu note chaque décision marquante (vente, tactique, promesse, titularisation, causerie) avec la date et le contexte. Quelques semaines plus tard, le staff ajoute en mots ce qui s'est passé depuis.
- **Argument** : donne la leçon que cherche le joueur (« ai-je eu raison de vendre ? ») sans note ni score. Étend 14.12 (limité à la tactique) et 1.4 (promesses).
- **Place** : Vue d'ensemble > Historique (1.6.3 « Décisions »), lien depuis le Diagnostic guidé (14.11).
- **Coût** : moyen. **Risque** : moyen : le bilan ne doit pas dire « bonne » ou « mauvaise » décision en vérité ; formulations signées et nuancées (« M. Valiot : depuis la vente, le couloir droit concède plus »).

## 5. Vues de tableaux personnalisables et filtres enregistrés
- **Résumé** : choisir ses colonnes, son tri et ses filtres dans Effectif, Recherche, Liste de suivi, Transferts, puis les enregistrer sous un nom et les rappeler en un clic.
- **Argument** : les vues de FM sont l'outil le plus apprécié des joueurs avancés. Les quatre vues fixes de 3.2 ne conviendront pas à tous.
- **Place** : en-tête des tableaux en 3.2, 10.2, 10.3, 11.x, 14.4 ; partage possible avec 5.12.2 / 19.10.
- **Coût** : moyen. **Risque** : les colonnes proposées doivent rester en mots/fourchettes selon le réglage 0.6.1 ; aucune colonne « note » ou « valeur » même cachée.

## 6. Personnalisation du club et du manager en cours de partie
- **Résumé** : modifier après coup l'écusson, les couleurs, le nom du stade, le portrait du manager, les tenues par match (domicile, extérieur, troisième). Les changements d'identité ont des réactions en mots de supporters et de direction.
- **Argument** : immersion et attachement ; très demandé (tenues, nom de stade). L'éditeur actuel (19.9) n'existe que hors partie.
- **Place** : Club > Vue d'ensemble (15.1.1 « Identité et tenues »), Mon profil (1.2).
- **Coût** : petit à moyen. **Risque** : faible ; droits des écussons importés (déjà couverts en ch. 27 : hors licence).

## 7. Bilan de saison et rétrospective
- **Résumé** : à la fin de chaque saison, un récit en pages : parcours, moments marquants, joueurs révélés, promesses tenues, journal de presse. Conservé dans l'histoire du club, exportable en image.
- **Argument** : ferme la boucle d'une saison (8 à 20 h), donne un rythme et un souvenir. Aimé dans OOTP et Motorsport Manager. Aujourd'hui seul le bilan de contrat (1.3.2) existe.
- **Place** : message de fin de saison (2.9) ouvrant 15.7 Histoire > « Saison par saison ».
- **Coût** : moyen. **Risque** : ne pas conclure par une note de saison ; récit factuel et appréciations signées.

## 8. Accessibilité étendue
- **Résumé** : remappage de toutes les touches, police à lisibilité renforcée (dyslexie), densité d'affichage réglable, option « sans minuteur » (aucune décision limitée par l'horloge), description écrite du match pour lecteur d'écran, profils d'accessibilité enregistrables.
- **Argument** : le ch. 25 ne cite que taille, contrastes, daltonisme et clavier. Un jeu de textes dense doit servir aussi les joueurs malvoyants, dyslexiques ou à mobilité réduite.
- **Place** : 0.6.2 et 19.11 ; texte de match en 16.2.2.
- **Coût** : moyen (lecteur d'écran : gros). **Risque** : aucun ; police libre à vérifier par business-droits (licence OFL).

## 9. Épingles et panneau latéral de consultation
- **Résumé** : épingler une fiche (joueur, club, classement) dans un panneau à droite qui reste visible pendant qu'on navigue ailleurs (par exemple le dossier d'un joueur ouvert pendant la négociation ou la tactique).
- **Argument** : répond aux allers-retours constants (2 à 3 clics) entre écrans. Évite de mémoriser des informations. Pour le joueur de bureau à écran large.
- **Place** : barre haute (0.9 « Panneau épinglé ») ; boutons épingle dans 17.x.
- **Coût** : moyen. **Risque** : faible ; garder un seul point focal par écran (règle de design humain).

## 10. Défis créés et partagés par le joueur
- **Résumé** : à partir d'une partie en cours, le joueur enregistre un « défi » (situation de départ, objectif, contraintes) et le partage via l'atelier, avec un classement en mots de réussite.
- **Argument** : les défis imposés (5 à 10) s'épuisent vite ; la communauté prolonge la durée de vie sans coût de contenu. Profite aux habitués.
- **Place** : 19.4 Défis (sous-onglet « Créer »), 19.10 Atelier de partage.
- **Coût** : moyen. **Risque** : moyen : vérifier qu'aucun résultat n'est imposé (le défi fixe le départ, pas l'issue) ; pas de score chiffré comparatif entre joueurs.

## 11. Ambiance sonore et commentaire de match
- **Résumé** : curseurs de volume par type (ambiance de stade, musique de menu, alertes), choix d'un habillage sonore de notification, commentaire écrit du match en direct (en plus du terrain 2D).
- **Argument** : l'immersion ; le doc ne dit rien du son (question 23 sur l'audio, n°20 de la liste). Le commentaire texte aide ceux qui lisent plutôt que regarder.
- **Place** : 0.6.3 (match), nouveau 0.6.9 « Son », 16.2.2.
- **Coût** : moyen à gros (production audio). **Risque** : faible ; sons libres de droits uniquement.

## 12. Atlas du monde
- **Résumé** : une carte du monde fictif : pays, régions, clubs, distances, derbies. Clic sur un club ou une région pour ouvrir sa fiche ; utile pour les trajets des recruteurs et des déplacements.
- **Argument** : donne de la géographie à un monde généré ; aide le recrutement à l'étranger et l'immersion des modes Observateur et Carrière sans poste.
- **Place** : Compétitions (13.11 « Atlas »), lien depuis 10.5.3 (trajets) et 19.2.3 (point de départ).
- **Coût** : gros (cartographie). **Risque** : aucun côté règles ; les noms doivent rester fictifs.

---

## Écartées (et pourquoi)
- **Annuler une décision / rembobiner un match** : contredit « le moteur produit le résultat » et la ligne de temps unique.
- **Note ou « niveau » visible dans les vues personnalisées** : casse la règle de la vérité affichée.
- **Multijoueur en ligne, autres métiers** : hors périmètre du doc (ch. 26).
