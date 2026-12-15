# chef-cto : relecture technique de R106 et R107 (le joueur dépassé et la ligne qui revient en courant)

## Tour 1

RELECTURE TECHNIQUE (chef CTO) : R106 et R107, le joueur dépassé et la ligne qui revient en courant (2026-12-15)

VERDICT : ACCEPTÉ AVEC RÉSERVES. Le code fait ce que dit la spec, et je n'ai trouvé aucun effet de bord. Aucune réserve n'empêche de commiter. Une seule doit être levée avant l'étape 2.6 : le signal du point (5).

Ce que j'ai lu et ce que je n'ai pas pu faire. Je n'ai pas d'accès à un terminal dans cette session. Je n'ai donc pas lu `git diff`, pas lancé `./simu verifier` et pas rejoué s55-fort. J'ai lu directement les fichiers suivants :
- dans jeu/src/Match.Agents.Decision : CompenserUnPartenaireDepasse.cs (en entier), ReglagesDeLaCompensation.cs (en entier), DecisionDesJoueurs.cs (lignes 300 à 657), LeDefenseurDesigne.cs (lignes 60 à 200) ;
- dans jeu/src/Match.Agents : MoteurAgents.cs (les interrupteurs) ;
- dans jeu/tests : TestsDeLaCompensation.cs (en entier), et les parties modifiées de TestsDuBallonJoue, TestsDuTacleSansObjet, TestsDeLaProtectionDeLAxe et TestsDuTacleEtDuDribble ;
- les rapports des deux tours de tech-moteur-ia, et le tour 2 de design-tactique.

Les chiffres que je cite (1535 tests, empreintes) viennent du rapport de tech-moteur-ia. Je ne les ai pas constatés moi-même. La Qualité doit les rejouer avant le commit.

**(1) Le code suit-il la spec ? Oui.**

R106
- Un joueur est « dépassé » quand uJ > uP + marge, borne exclue, sur les positions de l'état du pas (`EstDepasse`). Aucune mémoire, aucun tirage.
- Le rang dans la désignation (`Designation`) : deux classements tenus en un seul passage. Le dépassé ne sert que s'il n'y a aucun candidat non dépassé. À égalité, le plus petit numéro, parce que la liste des joueurs est rangée par numéro et que la comparaison est stricte.
- Le cas (e) (`CasE`) est testé dans l'ordre (a), (b), (c), puis (e), puis (d), avec une seule désignation par équipe et par pas (`Designer`, chaîne de `else if`). Rien n'est gardé d'un pas à l'autre. Il exige au moins un autre candidat non dépassé. Le nouveau désigné ne peut donc pas être dépassé, et le va-et-vient est impossible par construction.
- La désignation faite au cas (e) est entière : le couvreur n'est pas écarté. Elle porte le pas en cours, ce qui remet à zéro le compte de la période.
- Le couvreur n'est écarté qu'au cas (d) (`CouvreurAEcarter`). Il faut alors que le désigné passe déjà le test de (c), ne soit pas dépassé et ait toujours le porteur dans son rayon. « Même porteur » est garanti parce que (b) est faux à ce stade.
- Cas limite 5 ((e) et (d) vrais au même pas) : (e) passe avant (d), donc le couvreur n'est pas écarté. C'est conforme.

R107
- La branche R107 se trouve après R103 (`Revenir`), sur la cible finale. L'exclusion du défenseur désigné se lit sur les désignations de ce pas même, calculées par `Designer` avant `Cibles`. Cela revient bien à « après R75 ».
- Conditions 1 à 5 :
  1. équipe sans ballon (`!aLeBallon`) et membre de la ligne ;
  2. le joueur décide ; il n'est ni éliminé, ni envoyé au ballon (motif `interception` ou `ballon_libre` lu dans l'état, même lecture que R75), ni désigné ; le joueur « en anticipation » n'entre jamais dans les cibles en cours ;
  3. ballon pas mort ; uB est la position au sol du ballon ;
  4. uJ > uB, borne exclue ;
  5. uC ≤ uB, borne comprise.
- Seule l'allure change (1,0). La cible et le motif ne sont pas touchés : c'est le motif de la correction finale, relu à chaque pas.
- Le compteur s'appuie sur les conditions, jamais sur le motif. Il est remis à zéro à chaque calcul de cibles (le dernier calcul fait foi quand R104 refait les cibles) et ajouté une seule fois par pas.

Ordre du pas et tirages
- Aucun tirage nouveau. `Designer` est appelé au même endroit qu'avant. Les compteurs restent hors du journal.
- Les tirages qui changent (lecture des passes, par exemple) changent parce que les désignations et les positions changent. C'est la conséquence voulue des règles, pas un effet de bord.

Détail sans effet : dans `CourtVersLaLigne`, le test `!SansTacleNiDribble && RetourTient(...)` répète une condition déjà vérifiée deux lignes plus haut par `CompensationEteinte`. Ce code ne change rien. À nettoyer à la prochaine retouche, pas maintenant.

**(2) Les interrupteurs. Acceptable cette fois-ci, à ne pas refaire.**
- La spec laissait le choix et imposait le résultat. Ce résultat est atteint : `SansCompensation` redonne a31f.2919.28da et e392.8343.3336 ; `SansTacleNiDribble` redonne 23da.9090.8cd2 et bb27.28cf.bbce.
- Le risque : `SansTacleNiDribble` promet « le moteur d'avant 2.3c ». R106 et R107 sont les premières règles sans lien avec le tacle à y être rattachées. Si on continue, chaque règle future (R108 à R112, le jeu de tête) devra l'être aussi, et l'interrupteur deviendra une machine à remonter le temps qu'on ne sait plus lire.
- Effet déjà présent : les tests qui se servent de « tâche éteinte » comme témoin comparent désormais « 2.3c avec R106 et R107 » à « ni l'un ni les autres ». Un écart pourrait être mis sur le compte de 2.3c alors qu'il vient de R106 ou R107.
- Recommandation pour `tech-architecte`, à décider avant R108 :
  - on fige `SansTacleNiDribble` à son état actuel ;
  - toute règle nouvelle a son propre interrupteur ;
  - les tests de non-régression empilent les interrupteurs, par exemple avec la liste `regles_eteintes`, qui existe déjà pour les situations ;
  - la référence « avant 2.3c » se relève alors une fois, avec la pile complète.
- Pas de retouche pour R106 et R107 elles-mêmes.

**(3) `compensation.marge` dans agents.json, sans source. Acceptable.**
- La valeur (1 m) est celle que la spec propose au point 72. Elle est marquée SANS SOURCE dans le code, le tableau des valeurs et le rapport.
- Une valeur négative est refusée au chargement, et 0 est accepté (test `LaMarge`). Elle n'est ni un réglage du joueur ni une vérité affichée.
- C'est le même régime que les autres valeurs de départ : elle reste ouverte jusqu'à la décision de Raphaël sur le point 72, et se règle en 2.6, jamais sur un chiffre.
- Reste à faire, hors de mon équipe : ligne 242 de `specs/modele-de-donnees.md`, à recompter (215 valeurs), par design-technique.

**(4) s55-fort, l'écart d'un centimètre. Explication cohérente ; l'attendu était faux.**
- Au pas 25, le meneur de la ligne de B est à u = 54,19 et le ballon (libre, donc en jeu) à 54,18. Avec la borne exclue, R107 joue à bon droit. Le compteur ne l'aurait pas compté si sa cible n'était pas à uC ≤ uB.
- La preuve qui compte : le code du tour 1 rejoué donne d7ef.520f.352a avec les mêmes positions qu'aujourd'hui. Le tour 1 déplaçait donc déjà ce joueur ; ce n'était pas seulement le motif.
- L'attendu f91f.ce57.c2b0 reposait sur la phrase fausse du rapport du tour 1 (« seul le motif change »). tech-moteur-ia a eu raison de ne pas le forcer. design-tactique doit en prendre acte.
- Mon point de vigilance : une règle à borne exclue sur des positions réelles bascule au centimètre près. C'est normal pour un seuil, mais s55-fort devient le premier cas à surveiller pour la vérification sur le Mac. Si un calcul en virgule donne un résultat différent d'une plateforme à l'autre, c'est là qu'il se verra en premier.

**(5) Moins de tirs contrés et moins de défenseurs dans le triangle. À examiner avant 2.6 : ce n'est pas un résultat à classer comme normal.**
- Les chiffres (graine 42, un seul match), d'abord avant R106 et R107 (avec R114), puis après le tour 2 :
  - tirs avec un défenseur dans le triangle : 23 sur 157 (14,6 %), puis 8 sur 134 (6,0 %) ;
  - tirs contrés : 43 sur 157 (27 %), puis 30 sur 134 (22 %) ;
  - aucun défenseur dans le triangle une seconde avant le tir : 76,4 %, puis 90,3 %.
- Le motif est corrigé et « couverture » est revenu à 0,99. La baisse vient donc du comportement lui-même, pas d'une étiquette.
- Pourquoi c'est un signal : une ligne qui revient plus vite et un défenseur placé côté but qui sort devraient mettre plus de joueurs entre le ballon et le but, pas moins. L'écart sur le triangle (23 contre 8) dépasse probablement le hasard d'un seul match, mais un match ne prouve rien.
- Trois causes possibles, à départager :
  - (a) R106 fait sortir vers le porteur le défenseur placé côté but, qui tenait l'axe ;
  - (b) R107 ramène la ligne à ses places d'alignement (R77), réparties sur la largeur, plus vite qu'avant, et la vide de l'axe ;
  - (c) un effet de sélection : moins de tirs, et ceux qui restent sont ceux où la défense est déjà battue.
- Plan proposé, peu coûteux et sans serveur :
  1. tech-moteur-ia ajoute deux interrupteurs réservés aux tests, l'un pour R106 seule, l'autre pour R107 seule. C'est la suite logique du point (2), et cela ne touche pas au jeu ;
  2. qualite-simulation lance `./simu lot --matchs 100` dans quatre configurations : tout allumé, R106 seule, R107 seule, tout éteint ;
  3. design-equilibrage lit, sur la Défense des tirs, laquelle des deux règles retire les défenseurs du triangle, puis regarde la scène en visionneuse.
- Pourquoi avant 2.6 : 2.6 règle `compensation.marge`. Régler une valeur posée sur un mécanisme qu'on ne comprend pas, c'est exactement la façon dont un équilibrage s'effondre. Ce n'est pas un motif pour refuser le code : il fait ce que la spec écrit.

**(6) Les tests. Aucun n'est affaibli ; il en manque quelques-uns.**
- Rien n'est affaibli, et certains tests sont plus forts :
  - le test 1 de R114 lit maintenant la marque de R103 **et** l'absence du motif `retour` ;
  - les tests 7, 10 et 11 portent sur les 40 pas, avec la garde « aucun duel, aucune faute » et une vérification des attributs dans l'état ;
  - les variantes `sans-compensation` sont comparées pas par pas à la sortie du programme ;
  - le test 15 a un témoin : avec le motif `retour`, A6 aurait été désigné.
- Les empreintes remplacées le sont toutes pour une raison liée à R106 ou R107, et les anciennes valeurs sont gardées dans `empreintes-agents.json`.
- Ce qui manque. Je l'ai vérifié en lisant le code, sans test qui le garde :
  - R107 qui **ne joue pas** pour :
    - le défenseur désigné ;
    - un joueur éliminé ;
    - un joueur envoyé au ballon (motif `interception` ou `ballon_libre`) ;
    - un joueur dont la cible est au-dessus du ballon (uC > uB) ;
    - un milieu (pas membre de la ligne) ;
    - un ballon mort ;
  - R107 pendant un ballon en vol (le test se fait sur la position au sol du ballon) ;
  - R106, cas limites 4 et 5 (cas (c) et (e) au même pas ; cas (e) et (d) au même pas, couvreur non écarté) et 6 (tous les candidats dépassés).
- Ces trous ne bloquent pas, mais ils sont à combler avant R108 : ce sont exactement les endroits qu'une règle suivante peut casser sans bruit. À confier à tech-moteur-ia, ou à vérifier de l'extérieur par qualite-automatisation.

---

À VALIDER PAR RAPHAËL
- Point 72 : la marge de 1 m, sans source.
- Point 103 : le moment du relais (lecture B).
- Point 104 : un couvreur dépassé qui n'est pas dans la ligne revient au trot.
- Point 105 : le défenseur de la ligne qui revient en courant garde l'étiquette de ce qu'il va faire.

BESOIN D'UNE AUTRE ÉQUIPE
- Qualité :
  - rejouer `./simu verifier` et les empreintes avant le commit ;
  - lancer le lot de 100 matchs dans les quatre configurations ;
  - ajouter les tests manquants du point (6) si le CEO les lui confie.
- Design :
  - design-tactique prend acte de s55-fort (20bc.4a35.c5dd) ;
  - design-equilibrage lit le signal du point (5) ;
  - design-technique recompte la ligne 242 du modèle de données.

COMMENT VÉRIFIER (Raphaël)
- `./simu verifier` doit afficher `RÉSULTAT : TOUS LES TESTS PASSENT (1535 sur 1535).`
- `./simu situation s55-fort --graine 1` doit donner `Empreinte : 20bc.4a35.c5dd`. Refais-le aussi sur le Mac : c'est le cas sensible au centimètre.
- `./simu match --graine 42` doit donner `Empreinte : 5f64.729b.7f25`, 200 relais et 8031 joueurs-pas de retour de ligne.

MON AVIS DE CHEF
- Le code est propre, fidèle à la spec, sans mémoire ni tirage caché. On peut commiter après la vérification de la Qualité.
- La vraie dette est dans l'interrupteur `SansTacleNiDribble`, qui éteint maintenant plus que le tacle. Il faut la stopper avant R108.
- Le signal du triangle est le seul point qui compte pour la suite : on ne règle rien en 2.6 tant qu'on ne sait pas laquelle des deux règles vide l'axe.

Mémoire : rien n'a été tiré de la mémoire de l'utilisateur.
