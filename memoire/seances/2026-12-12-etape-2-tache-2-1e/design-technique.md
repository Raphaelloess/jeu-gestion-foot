# design-technique : règle 2.1e sous R57 (2026-12-12, lancé sur Opus)

Suite donnée par le CEO : course_sol.py lancé, 1 écart d'arrondi (S22 u = 60,80 écrit, 60,81 calculé), corrigé dans le script et la spec (et 0,65 → 0,64 m), puis « RÉSULTAT : aucun écart ». defense.py et chute_lobee.py : aucun écart.

Rapport rendu (mot pour mot) :

**Je n'ai pas pu lancer le calcul : à toi de lancer `python3 specs/moteur-de-match/calculs/course_sol.py` depuis la racine du dépôt.** Il doit finir par « RÉSULTAT : aucun écart ». Les valeurs attendues ont été calculées à la main, pas à pas. Les plus fragiles sont les courses de B11 vers le pas 11 et de A9 vers le pas 15. S'il y a un écart, renvoie-moi la sortie.

FAIT :
- La variante 2.1e est écrite sous R57, au format de 2.1d, avec 11 tests listés pour le développeur.
- Le « temps lancé » rejoue la règle de course R8 sur une copie du joueur, avec sa vitesse du moment. Il sert à chercher le point d'accès au sol et à choisir entre attendre et attaquer, avec `chasse.marge_attente` = 0,1 s.
- Le ballon à l'arrêt se court avec freinage.
- Je recommande la même estimation pour le ballon en l'air de 2.1d. S35 ne change pas. Il faut constater au moteur `s28`, `s14-courte` et `s14-longue` : si A10 attend dans `s14-longue`, on s'arrête.
- Le nouveau calcul en cas de retard : le diagnostic ne le justifie pas, ses 77 retards venant de l'estimation, que le temps lancé corrige à la source. Je le garde comme filet, avec ce déclencheur : « le temps lancé en attaque vers le point dépasse les pas restants du ballon ». Il ne se déclenche dans aucun des quatre cas. Le lot de 100 matchs comptera ses déclenchements ; s'il n'y en a aucun, on peut le retirer.
- Reports du CTO faits : T12 (S04 et S28 « empreinte change, constat inchangé », A10 marque B4 ; S24 touche au pas 78), et les trois choix de 2.2b sous R78. Note de relecture en tête de la spec.

FICHIERS :
- `/home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md` : note en tête, R8, R57 (variante 2.1e), R78, T12, tableau des valeurs, point 40.
- `/home/user/jeu-gestion-foot/specs/modele-de-donnees.md` : section 5 et 5.1.
- `/home/user/jeu-gestion-foot/specs/moteur-de-match/calculs/course_sol.py` (nouveau).

VALEURS ATTENDUES DU CALCUL (bloc « à confirmer par le CEO » dans la spec) :
- **B11, pas 124 (reconstruit)** : départ arrêté 1,396 s ; lancé 0,8 s vers l'ancien point. Avec l'ancienne règle, il est à 2,38 m quand le ballon passe (le diagnostic disait 2,43), sans contact. Avec 2.1e : point au pas 11, 2,83 m plus tôt, lancé 1,1 s ; il **attaque** et touche le ballon au pas 11, à 0,63 m.
- **A9, pas 1474 (reconstruit)** : départ arrêté 0,92 s ; lancé 1,8 s, ce qui retrouve les 1,80 s du diagnostic. Avec l'ancienne règle, il est à 3,00 m, sans contact. Avec 2.1e : point au pas 15, lancé 1,4 s en attaque et 1,3 s en attente ; il **attend** et touche le ballon au pas 15, à 0,38 m.
- **S22** : le point passe de u = 61,97 au pas 9 à u = 60,80 au pas 8. Il attaque, touche le ballon à 0,65 m, ballon à 11,83 m/s, chance du contrôle toujours 0,70.
- **S23** : même point, même course, contact au pas 4, A10 en u = 59,95. Il attend, et les ratés ne changent pas.
- **Exemple 3** : 2,10 s et 1,50 s au lieu de 2,15 s et 1,56 s.
- **Marge** : à 0, S22 attendrait alors qu'il arrive au même pas que le ballon. À 0,3 s, A9 n'attendrait plus. Je propose donc 0,1 s.

Ce que deviennent les situations : S22 change d'empreinte, son constat ne change pas. S23 est identique jusqu'au contact ; après un contrôle raté, la suite peut glisser d'un pas, à cause du freinage vers le ballon arrêté. T12 a une ligne ajoutée pour les deux.

À VALIDER PAR RAPHAËL (point 40) :
- Le point d'accès est le premier où le joueur arrive à temps. Avec une estimation juste, il y arrive donc le plus souvent pile à temps : il **attaque**, et ne dépasse plus le ballon. Il n'attend que s'il est déjà près de la trajectoire avec de l'avance : ballon lent, ballon arrêté, cas A9.
- Raphaël verra donc rarement le receveur « ralentir et attendre ». La phrase du CTO pour COMMENT VÉRIFIER (étape 2) doit devenir : « à 0:12, B11 coupe la trajectoire plus tôt et prend le ballon ».
- Autre option, qui est une nouvelle règle de jeu à demander à `design-tactique` : le receveur attend au point où la passe lui est adressée.

CE QUI RESTE :
- Lancer `course_sol.py`, puis la relecture par `design-tactique`.
- Le code (2.1e, étape 2).
- Adapter `diagnostic_passes_sol.py` : il reconstruit le point avec l'ancienne formule et classerait mal les causes A et B après 2.1e. C'est à la Technique de choisir.
- Signalé, pas corrigé : l'exemple 3 compte encore l'ancien ballon (1,17 s au lieu de 1,35 s).
- Dans le tableau de S22, « vers 11,5 mètres » est à passer à 10,8 m une fois la variante codée.
- Comme demandé, je n'ai touché ni à la cause C ni aux passes coupées à la frappe.
- Je n'ai utilisé aucune information de la mémoire.
