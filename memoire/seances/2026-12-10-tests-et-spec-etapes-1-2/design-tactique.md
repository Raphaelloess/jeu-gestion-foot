# design-tactique

FAIT : la spécification des étapes 1 et 2 du moteur de match est écrite au format `spec-jouable` : 89 règles (chacune avec son étape et son moyen de vérification), 39 situations de test, 179 valeurs de réglage nommées, 17 genres d'événements, le format des réglages tactiques, le scénario de base, trois exemples refaisables à la main. Le gardien provisoire est spécifié (R68 à R74) et annoncé remplacé à l'étape 7.

FICHIERS :
- /home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md (créé)
- /home/user/jeu-gestion-foot/memoire/seances/2026-12-10-tests-et-spec-etapes-1-2/design-tactique.md (cette trace)

COMMENT VÉRIFIER : lire la spécification. On doit y voir tous les titres du skill ; le tableau « Les cinq effets » (C1, C4, C5, C6, C9 : réglage, règles, et ce que devient l'effet sans consignes branchées) ; les 19 réglages lus et la liste des réglages reçus non lus ; les événements marqués « Commun » ou « Agents seulement » ; Q1 à Q7 avec proposition, autre option, effet sur les tests, règles qui tomberaient. Refaire à la main l'exemple 3 (positions du bloc), puis l'exemple 2 (tir à 16 mètres). Rien n'est lançable : les commandes `./simu` n'existent pas encore, et c'est écrit.

À VALIDER PAR RAPHAËL :
- Q1 à Q7, mes propositions : fautes dès l'étape 2, minimales ; duel = confrontation directe, un seul événement ; possession en temps ; remises simplifiées, sans corner ni penalty ; sept consignes collectives branchées ; 28 minutes fixes de jeu effectif par période ; indicateurs fragiles comptés à part.
- Points 8 à 19, dont : hors-jeu et détection de phase à l'étape 1 ; alignement, marquage, couverture à l'étape 2 ; fatigue à l'étape 4 ; dix attributs que le chapitre 3 ne nomme pas, et l'échelle de 0 à 100 ; curseurs à cinq crans ; carte de valeur provisoire ; rôle du rayon de liberté.

CE QUI RESTE :
- Ni test ni seuil (`design-equilibrage`), ni relecture technique ni modèle de données (`design-technique`).
- Onze demandes à la Technique, dont ce qu'une situation de test doit pouvoir imposer : l'entrée du match ne le prévoit pas.
- Valeurs de départ non éprouvées (aucun moteur). Mes calculs à la main suggèrent un porteur qui, dans son camp, préfère conduire que passer : à régler par l'Équilibreur. Les trois exemples n'ont pas été recalculés par un second lecteur.
- Hors de ma spécialité, à signaler : aucun agent de la Conception n'a les règles du moteur pour spécialité (Opérations) ; la part de tirs cadrés dépend directement de deux valeurs de réglage, ce qui affaiblit ce test (Équilibreur, Qualité) ; cinq groupes de réglages du chapitre 6 n'ont aucun mécanisme au chapitre 7 (tempo, côté préféré, patience, consignes ciblées, gestion du match).
- Mémoire : non consultée ; aucun fait de ce rapport n'en vient.
