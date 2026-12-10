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

## Reprise après relecture

FAIT : reprise unique de la spécification des étapes 1 et 2. P1 à P15 et T1 à T6 ont chacun une réponse écrite dans la règle concernée ; les 39 situations ont leurs coordonnées et leurs calculs, trois sont nouvelles (S40 à S42) ; la section finale « Réponses à la relecture technique » dit tout, point par point.

FICHIERS :
- /home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md
- /home/user/jeu-gestion-foot/memoire/seances/2026-12-10-tests-et-spec-etapes-1-2/design-tactique.md

COMMENT VÉRIFIER : lire la section finale (trois tableaux), puis « Mise en place détaillée des situations ». À refaire à la machine : S02 (48 m), S12, S13, S14, S18, S19, S22, et l'étape 5 de l'exemple 2 (tirage +0,5, arrêt). Rien n'est lançable.

À VALIDER PAR RAPHAËL : quatre points nouveaux. 20, la ligne du milieu (R90). 21, le freinage des joueurs. 22, le gardien provisoire lit `relance.type`. 23, la convention de repère. Et R57 ajoutée au point 8.

POINTS SANS RÉPONSE : aucun. Trois moyens de vérification attendent la Technique : R22 (demande 12), le calque de R34 (demande 14), R51 (tirages imposés, demande 4).

ÉCART À LA CONSIGNE, à juger par le chef : R8 ne freinait pas (trouvé en recalculant S01 : cible dépassée de 5,7 m). J'ai ajouté un plafond de vitesse, marqué [AV], point 21, alors que la consigne disait « jamais une règle ». S'il est refusé, S01, S10 et S32 sont fausses.

CE QUI CHANGE POUR LES TESTS :
- `tir` peut porter `sans_suite` : `ETA3`, `ETA4`, `FRA1`, `SOU-C9`.
- `sorte` remplace `type` : `NSO-C8`, `NSO-C10`.
- `equipe` est l'équipe du `joueur` ; celle du `defenseur` se déduit de l'issue : `NSO-C10`.
- Le gardien suit `relance.type` : `SOU-C6a`, `SOU-C6b`, `SOU-C6c`, `NSO-C8`.
- `SOU-C4a` calculable si le point 20 et la demande 12 passent.
- Gardien dans l'en-tête (demande 13) : les quatre `EXE`.
- Passeur qui retouche son ballon : `recue` (`ETA2`, `SOU-C6b`).
- `phase` écrit à chaque changement de possession : `EXE-F3`.

CE QUI RESTE :
- Lignes changées parce que le calcul contredisait l'annonce : S12, S13, S14, S18, S19, S20, S35, entre autres (marquées [revue]).
- Pour l'Équilibreur : pas de duel aérien sous 32 m de passe lobée ; « long » ne veut pas dire « lobé » ; la passe en retrait ne bat jamais la temporisation.
- Calculs faits à la main, non recontrôlés ; les moins sûrs : S14, S22, S32 au cran 1.
- `specs/modele-de-donnees.md` n'est plus à jour (non touché). Les valeurs passent de 179 à 183.
- Mémoire : non consultée ; aucun fait de ce rapport n'en vient.

## Retouche après le contrôle de la Qualité

FAIT : les six points de la Qualité sont réglés dans la spécification. Aucune valeur ni aucun numéro changé.
- R6 : « aucun moyen pour Raphaël », en clair ; ligne R6 ajoutée aux « Réponses à la relecture technique ».
- R74 : hors des tests, seulement `arret` et `but` ; ses relances sont des passes comptées.
- R71, R73 : `[AV, point 22]`.
- P2 : paragraphe sous R5. P10 : R18. P13 f : R26, R29. P15 : R54.
- Fin d'une situation : « Conventions communes ».
- Demande 14 : clés `max`, `portee`, `plancher` (point 6 de la Qualité, absent de ta liste).

FICHIERS : /home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md ; /home/user/jeu-gestion-foot/memoire/seances/2026-12-10-tests-et-spec-etapes-1-2/design-tactique.md

COMMENT VÉRIFIER : y chercher « point 22 », « Seule exception », « Fin d'une situation », « aucun moyen que Raphaël ».

À VALIDER PAR RAPHAËL : aucun point nouveau. P2, P10, P15 et la fin d'une situation sont des choix de construction, non tranchés par le doc.

CE QUI RESTE : R6 attend une demande nouvelle à la Technique, non ajoutée. `SOU-C1`, `EXE-F3` : à aligner par `design-equilibrage`. Mémoire non consultée.
