# Propositions : jour de match, préparation, tactique, après-match

Lu : rubriques 5 (Tactique), 16 (Jour de match), ch. 6, 7, 8 et arbre des menus. Déjà couvert, donc non repris : causerie en 3 étapes, consignes criées, remplacements avec échauffement, mi-temps 2 actions sur 4, tirs au but, rapport avant/après-match, plans de match et règles conditionnelles, éditeur de coups de pied arrêtés, familiarité, revoir un match.

Règles tenues pour toutes : monde fictif, aucune vérité affichée (jugements signés en mots), aucun levier ne force un résultat, le moteur produit le résultat. Ce sont des **propositions**, rien n'est tranché : tout est « À VALIDER PAR RAPHAËL ».

Classement par intérêt décroissant.

---

## 1. Modes de suivi du match (2D, commentaire texte, faits marquants)
- **Résumé** : en plus du terrain 2D (16.2.1), deux modes au choix : « Commentaire » (fil de texte minute par minute, sobre) et « Faits marquants » (le moteur saute vers les occasions, fautes, buts, ralentis courts). Le joueur change de mode à tout moment.
- **Argument** : beaucoup de joueurs de gestion préfèrent lire plutôt que fixer 22 points ; c'est le plus gros gain d'immersion et d'accessibilité pour peu de design. Le texte est tiré des événements simulés, jamais l'inverse.
- **Placement** : 16.2.1 (sélecteur de mode) ; préférence par défaut dans 0.6.3 (Match).
- **Coût** : moyen (génération de textes variés). **Risque** : textes répétitifs ; un commentaire qui « révèle » une vérité cachée (ex. « il est fatigué » sans signature) : il doit décrire des faits vus, pas des valeurs internes.

## 2. Semaine de match : fil de préparation jour par jour
- **Résumé** : une vue « Semaine avant le match » (J-6 à J-0) : séances prévues, point de presse, rapport adverse reçu, état du groupe en mots, décisions à prendre (composition, causerie). Un manager réel rythme sa semaine ; ici l'écran assemble ce qui existe déjà.
- **Argument** : relie entraînement (6), préparation adverse (5.10) et jour de match, aujourd'hui dispersés. Réduit les oublis (« le onze est incomplet »).
- **Placement** : nouvel écran 16.0 « Semaine de match », lié à l'entrée « Match » du menu gauche (apparue la veille : l'ouvrir dès J-3).
- **Coût** : petit à moyen. **Risque** : doublon avec Calendrier ; limiter à une vue de synthèse, sans nouvelle règle.

## 3. Séance vidéo avec l'adjoint ou l'analyste
- **Résumé** : avant le match, le joueur montre au groupe ou à une ligne des séquences de l'adversaire (ou de son propre dernier match). Coût : du temps d'entraînement (arbitrage avec le travail de fond, ch. 9). Effet : meilleure connaissance des consignes ciblées par les joueurs concernés, qui s'exprime dans le moteur par la compréhension du plan adverse.
- **Argument** : action très réelle, donne un usage concret au rapport adverse et au travail de l'analyste ; pas d'effet magique, car un rapport faux (peu vu) transmet une erreur.
- **Placement** : 5.10 (nouvelle action « Montrer au groupe ») et séance dans 6.4.
- **Coût** : moyen. **Risque** : doit correspondre à un mécanisme réel du moteur (compréhension des consignes ciblées) sinon c'est un réglage sans effet : à valider avec le moteur.

## 4. Réactions du banc et du vestiaire pendant le match
- **Résumé** : messages signés courts pendant le match : un remplaçant qui « fait signe qu'il est prêt », un titulaire qui « demande à sortir », un capitaine qui « réclame un changement de plan ». Chaque message est le reflet d'un état simulé, avec la confiance de la source (adjoint, médecin).
- **Argument** : donne de la vie au banc, de la lecture à faire, en mots et non en jauge. Aide à décider un remplacement sans afficher de vérité.
- **Placement** : 16.2.2 (alertes signées) et 16.2.4.
- **Coût** : petit à moyen. **Risque** : un joueur qui ment ou se trompe (caractère) : il faut l'assumer sans que le moteur oblige le joueur à suivre.

## 5. Chaîne de décision du match : réglage du rythme de suivi et des arrêts automatiques
- **Résumé** : le joueur choisit quand le jeu s'arrête de lui-même : but, carton rouge, blessure, occasion nette, alerte de l'analyste, 70e minute. Vitesse par défaut et « avancer jusqu'au prochain événement ».
- **Argument** : évite de rater un moment clé à ×4 et de devoir surveiller sans cesse ; adapté aux matchs de peu d'enjeu.
- **Placement** : 0.6.3 (Match) et barre de vitesse 16.2.1. Interdit en mode réaliste pour la pause, pas pour les arrêts d'info.
- **Coût** : petit. **Risque** : en mode réaliste, rester cohérent (pas de pause, mais l'alerte s'affiche).

## 6. Rapport d'après-match enrichi : « ce que j'ai déduit » contre « ce que dit l'analyste »
- **Résumé** : dans 16.5.3, une colonne où le joueur note lui-même une hypothèse (« le couloir droit a lâché ») pendant ou après le match, puis voit plus tard si les mesures (ch. 29) la confirment, avec marge d'incertitude. Pas de note globale.
- **Argument** : transforme la lecture du match en jeu de déduction, cohérent avec « le joueur déduit lui-même ». Apprentissage sans vérité affichée.
- **Placement** : 16.5.3 et 14.2.1 (carnet de déductions).
- **Coût** : moyen. **Risque** : surcharge ; à garder facultatif et très court.

## 7. Carnet du manager (notes libres rattachées à un match, un adversaire, un joueur)
- **Résumé** : zone de notes écrites, consultables dans la fiche adversaire (17.3), la fiche joueur (17.1) et le match (17.9). Rappel automatique avant un nouveau match contre le même adversaire.
- **Argument** : un vrai manager garde des notes ; comble le trou d'une information imparfaite que le jeu ne rend jamais « exacte ». Mémoire du joueur, pas du jeu.
- **Placement** : transversal, rappel dans 5.10.1 et 16.1.2.
- **Coût** : petit. **Risque** : très faible ; ne donne aucun avantage mécanique.

## 8. Rôle du capitaine et leaders en match visible
- **Résumé** : écran court « Chef de jeu » : qui porte le brassard, qui sont les leaders sur le terrain (en mots, signés M.V.), et ce qu'il advient si un leader sort (ch. 8 : sans leader, les ajustements passent mal).
- **Argument** : la règle existe déjà dans le doc mais n'a pas d'écran ; elle explique pourquoi un message n'est pas appliqué.
- **Placement** : 16.2.3 (bandeau « Qui relaie ? ») et 5.2.1 (capitaine).
- **Coût** : petit. **Risque** : ne pas montrer un « niveau de leadership » chiffré.

## 9. Gestion de l'arbitre et des incidents de match (information, pas levier)
- **Résumé** : fiche arbitre déjà prévue (17.7) ; ajouter dans le rapport adverse une ligne « arbitre : sévérité observée sur N matchs, confiance faible/moyenne » et, en match, un fait d'arbitrage commenté (« 4e faute sifflée sur Verchamp »). Aucune contestation qui change une décision.
- **Argument** : l'arbitre est dans le moteur (ch. 7, sévérité) ; l'informer est réaliste et nourrit la préparation (agressivité des tacles, 5.7.6). Pas de pression sur l'arbitre : un levier de ce genre forcerait le résultat.
- **Placement** : 5.10.1, 16.2.2, 17.7.
- **Coût** : petit. **Risque** : tentation d'ajouter une « réclamation » : à refuser.

## 10. Conférence de presse d'avant-match
- **Résumé** : en plus de l'après-match (16.5.2), 1 ou 2 questions la veille : sur la composition, l'adversaire, un joueur. Les réponses n'ont pas d'effet direct sur le résultat ; elles agissent via relations, presse et groupe (ch. 2.10).
- **Argument** : rituel réaliste de la semaine, complète la causerie ; peut aussi servir de feinte : dire ou taire une information, que l'adversaire ordinateur peut lire avec imperfection.
- **Placement** : 2.10 et 16.0 (semaine de match).
- **Coût** : petit. **Risque** : il faut que l'IA adverse lise la presse avec la même information imparfaite (symétrie) ; sinon supprimer le volet « feinte ».

## 11. Aperçu des remplacements prévus (pense-bête, sans effet moteur)
- **Résumé** : le joueur note avant le match ses changements envisagés (« à 65', X pour Y si on mène »). Le jeu rappelle seulement ; les changements automatiques passent par les règles conditionnelles existantes (5.9.2).
- **Argument** : met de l'ordre dans l'esprit sans créer de levier. Facilite la délégation à M. Valiot.
- **Placement** : 5.2.2 (Banc) et 16.2.4.
- **Coût** : petit. **Risque** : doublon avec 5.9.2 : à rattacher à lui comme simple vue.

## 12. Image de la rencontre après coup : carte de la tendance du match
- **Résumé** : une frise du match (par tranche de cinq minutes : danger créé, danger concédé, intensité en mots, moments de changements) pour relire ce qui a tourné.
- **Argument** : existe en partie dans les données en direct (danger par tranche de 5 min) mais pas comme vue d'après-match. Montre faits, jamais verdict.
- **Placement** : 16.5.3 et 14.2.1.
- **Coût** : petit. **Risque** : lecture « victoire méritée ou non » : à éviter, faits seulement.

---

## Points de vigilance généraux
- Chaque proposition doit être validée côté moteur (« chaque réglage correspond à un mécanisme réel ») : surtout 3 (séance vidéo) et 10 (presse).
- Hors périmètre du doc ch. 8 : logistique, portée de la voix, causeries libres. Les propositions 1 à 12 ne les rouvrent pas (pas de causerie libre en texte).
- Priorité de lecture suggérée à Raphaël : 1, 2, 4, 5 (immersion et confort), puis 3, 6.
