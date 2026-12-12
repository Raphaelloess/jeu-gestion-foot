# chef-cto : relecture de 2.2b et consigne 2.1e (2026-12-12, lancé sur Opus)

RELECTURE CTO : tâche 2.2b

Fichiers lus : la consigne, le rapport, la vérification de la Qualité, R57 (spec l. 573-621), CourseAuBallon.cs, PhysiqueDuPas.cs l. 200-260, LeBallonJoue.cs l. 615-685.

1. VERDICT : acceptée.
- R77, R78 et R79 sont conformes, ordre de R29 compris. Les valeurs sont dans la tolérance, les empreintes sont stables, 977 sur 977, et aucun constat de T12 n'a changé.
- Le seul écart (le motif du 5) est une erreur de ma consigne, pas du code.
- Une réserve : dans la fiche de Raphaël, les positions affichées dans « COMMENT VÉRIFIER » (x = −19,63, etc.) ne sortent pas de `./simu situation`. La fiche doit lui dire de les lire dans la page du journal. Il passe cette fiche sur son Mac avant la tâche 2.1e, pour ne pas mélanger les empreintes.

2. Les cinq points
- Motif du 5 dans S36 : choix technique, je tranche : `placement`. La Qualité a raison. Ma consigne est corrigée : « s36 : les numéros 2, 3, 4, 5 à u = 32,875 ; le 2 et le 5 portent `placement`, le 3 et le 4 `alignement` ».
- Mise en place, seule R77 joue : choix technique, je tranche : retenu. Les adversaires ne sont pas posés, et ça ne se voit qu'au pas 0. `design-technique` l'écrit sous R78.
- Tireur d'une remise marquable : choix technique, je tranche : oui, il n'est pas le porteur, et la distance de R66 s'impose ensuite. `design-technique` l'écrit sous R78.
- Partenaire de la couverture : ce n'est pas pour Raphaël, c'est à `design-tactique` (point 3). Ma recommandation : exclure les joueurs que R57 envoie au ballon, comme pour la désignation de R75 (la photo les connaît déjà).
- X à moins de 2 m de son but, M au centre du but : choix technique, je tranche : retenu, comme pour le cadrage. `design-technique` l'écrit sous R78.

3. Les reports
- T12 (S04, S28, S24) : `design-technique`, maintenant, dans la même passe que l'écriture de 2.1e. S04 et S28 : « empreinte change, constat inchangé ». Pour S28, la raison écrite est fausse : A10 marque bien B4. S24 : touche au pas 78.
- SOU-C4a : à `design-equilibrage`, transmis maintenant pour information. Il est de nouveau rouge, et pire (1/10, +13,90). L'analyse se fait après 2.1e, pas avant : R57 décide qui intercepte les passes entre les lignes, donc 2.1e déplacera ce test.
- Partenaire de couverture : à `design-tactique`, maintenant. Le code va à `tech-moteur-ia`, dans une petite tâche séparée, avant 2.3a : l'élimination par un dribble rend la couverture décisive.

4. Le problème de course remonté par Raphaël
Le diagnostic du CEO est confirmé pour la moitié du symptôme.
- Le code suit la règle à la lettre. Vers tout ballon au sol, que le joueur soit le receveur, un intercepteur ou sur un ballon libre, la course est sans freinage (CourseAuBallon.cs l. 105, 207, 214, 222). La vitesse voulue est alors toujours le plafond, sauf au dernier pas (PhysiqueDuPas.cs l. 232-238).
- C'est exactement « ils continuent juste de courir ». Personne ne règle son allure sur le ballon.

Trois autres causes possibles expliquent « loupent la balle » :
- (a) L'estimation du point d'accès compte un départ arrêté (l. 74) et ignore la vitesse actuelle. Un joueur lancé à contresens met plus de temps qu'il ne l'estime. Comme il garde son point (l. 187), son retard n'est jamais corrigé. Il ne recalcule qu'une fois le ballon passé, et il court alors derrière lui.
- (b) Le contact (l. 661) se teste entre le trajet du ballon pendant le pas et la seule position du joueur en fin de pas. Un joueur lancé qui traverse la trajectoire peut le croiser sans contact.
- (c) Un contrôle raté (R59) se lit comme « il a loupé la balle », mais ce n'est pas un problème de course.

Piège pour la règle elle-même. Le point d'accès au sol est par définition le premier point où le joueur arrive à temps. Étendre la variante 2.1d mot pour mot, « attendre si le temps du joueur est au plus celui du ballon », ferait donc toujours attendre. Il faut une marge.

CONSIGNE 2.1e (si Raphaël choisit l'option recommandée)

Ordre dans l'étape 2 : après la fiche Mac de 2.2b, avant 2.3a (les duels au sol supposent que les joueurs atteignent le ballon correctement), et avant toute analyse de SOU-C4a.

Étape 0, diagnostic. `tech-moteur-physique`, aucun code modifié.
« Rejoue la graine 42 aux minutes que Raphaël a notées (à défaut, les dix premières passes au sol manquées). Pour chaque passe manquée, classe la cause d'après le journal :
- A : il dépasse son point avant le ballon ;
- B : il arrive en retard, parce que l'estimation en départ arrêté était fausse ;
- C : le ballon le traverse sans contact entre deux pas ;
- D : contrôle raté ;
- E : autre.
Rends un tableau (pas, joueur, temps estimé, temps réel, cause). Lance chaque exemple affiché. »

Étape 1. `design-technique`, relu ensuite par `design-tactique`.
« Sous R57, écris la variante 2.1e, ballon au sol en mouvement.
- Au pas où il prend son point d'accès, le joueur choisit une fois, mêmes trois cas de reprise du choix qu'en 2.1d. Il attend si son temps estimé + `chasse.marge_attente` est au plus le temps du ballon. Il attaque sinon.
- Attendre : course avec le freinage de R8, il se pose sur le point, qui est sur la trajectoire. Attaquer : sans freinage, comme aujourd'hui.
- Ballon à l'arrêt : avec freinage.
- Propose la valeur de `chasse.marge_attente` par un calcul (`calculs/`, sur S22, S23 et l'exemple 3), et dis ce que deviennent S22, S23 et T12.
- Si le diagnostic montre des causes B ou C dominantes, ajoute la correction correspondante : vitesse actuelle comptée dans l'estimation, ou contact testé sur le trajet du joueur pendant le pas. Ne l'invente pas si le tableau ne la montre pas.
- Corrige T12 (S04, S28, S24) et écris les choix 2, 3 et 5 de 2.2b sous R78. »

Étape 2. `tech-moteur-physique`.
« Code la variante 2.1e de R57, dans Match.Agents.Physique seulement. Le choix est rangé dans l'état comme en 2.1d.
- Tests : S22 et S23 retrouvent les valeurs de la spec. Un receveur en avance se pose et attend. Un receveur juste à temps attaque. Ballon à l'arrêt : il se pose.
- Empreintes : donne les 63 situations, avant et après, avec une raison pour chacune. Le moteur factice et `mathematiques.json` ne changent pas.
- Lot de 100 matchs : donne les 14 lignes, avant et après, plus le taux de passes au sol réussies et le nombre de contrôles ratés, sans rien régler.
- Si une valeur s'écarte de la spec de plus de 0,01 ou d'un pas, arrête-toi.
- COMMENT VÉRIFIER pour Raphaël : il rejoue la minute qu'il avait notée et doit voir le receveur ralentir et attendre le ballon.
- Lance chaque exemple affiché. »

Rien de ce rapport ne vient de la mémoire utilisateur. Je n'ai lancé personne et n'ai écrit aucun fichier.
