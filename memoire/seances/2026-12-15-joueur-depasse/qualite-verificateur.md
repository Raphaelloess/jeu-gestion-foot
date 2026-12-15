# Vérification : R106 (compensation, relais du partenaire, lecture B) et R107 (la ligne revient en courant, seule l'allure change)

## Tour 1

VERDICT : ACCEPTÉ avec réserves (deux réserves, toutes deux sur des fichiers de calcul de la spec, aucune sur le code ni sur les empreintes).

### Ce que j'ai réellement fait
- Lu : CompenserUnPartenaireDepasse.cs, ReglagesDeLaCompensation.cs, le `git diff` de DecisionDesJoueurs.cs, LeDefenseurDesigne.cs, MoteurAgents.cs, NomsDesReglages.cs, agents.json ; R106, R107 et leurs sections dans specs/moteur-de-match/01-etapes-1-2.md ; le `git diff` de tous les tests.
- Lancé : `./simu verifier` ; `./simu match --graine 42` et `--graine 18` ; `./simu situation <nom> --graine 1 --sans-ouvrir` pour les 114 situations d'avant (liste prise dans tests/references/empreintes-avant-compensation.json) et pour s57, s57-ligne, s57-ligne-sans-compensation, s57-sans-compensation, s62, s62-sans-compensation, s62-seul, s50-ballon-bas ; `python3 specs/moteur-de-match/calculs/compensation_tete_tir.py` ; lecture des journaux de s55-fort, s57*, s62*.
- Je n'ai pas modifié le code. J'ai seulement relancé des situations, qui réécrivent des fichiers dans jeu/sorties/ (dossier de sorties, vidable par `./simu nettoyer`).
- Je n'ai pas lu les rapports design-tactique, design-tactique-tour-2 et tech-moteur-ia (tour 1) en entier. Pour le tour 2 de la Technique, je n'ai lu que les passages sur s55-fort et sur les 4 situations. Les points 72, 103, 104, 105 ne sont lus qu'à travers R106 et R107 qui les citent.

### Constats

**(1) Conformité du code à R106 et R107 : conforme.**
- Une seule valeur nouvelle, `compensation.marge` = 1 (mètres), dans agents.json. Son mécanisme commence par « SANS SOURCE, point 72 ». NomsDesReglages passe de 214 à 215 noms, et ReglagesDeLaCompensation ne lit que ce nom. Une valeur négative est refusée, et le test existe.
- R107 : la seule modification du code dans DecisionDesJoueurs.cs est `allure = 1.0` quand `CourtVersLaLigne` est vrai (plus un compteur). Aucune ligne n'écrit de motif, et `motif = rm` reste celui de la cible finale. `CourtVersLaLigne` ne contient aucun `motif =`. Il lit seulement le motif du joueur, pour écarter les motifs « interception » et « ballon libre » (conditions de R107).
- Journal, lu sur s57-ligne : A4 garde `alignement` sur les 41 trames. Aucune trame ne porte `retour` pour R107.
- R106 : le rang (non-dépassés d'abord), le cas (e), le couvreur écarté seulement au cas (d), et l'ordre (a), (b), (c), (e), (d) sont conformes à R106. Il n'y a aucune mémoire, et le test se refait à chaque pas sur la photo.
- Un interrupteur de test, `SansCompensation`, hors du fichier de réglages. `SansTacleNiDribble` éteint aussi R106 et R107 (choix permis par la spec).

**(2) `./simu verifier` : conforme.**
- Résultat : « TOUS LES TESTS PASSENT (1535 sur 1535) », 0 en échec.
- Aucun test supprimé ni affaibli. Le diff des tests (13 fichiers modifiés plus TestsDeLaCompensation.cs nouveau) ne contient que : des comptes mis à jour (214 à 215 valeurs, 114 à 121 situations, listes de noms) ; les empreintes changées (voir 3) ; les lignes de mesure du match 42 relevées de nouveau (P12 : 157 à 134 tirs, 43 à 30 contrés, triangle 134/23 à 126/8, et les lignes l[5] à l[11] de TestsDeLaRetoucheDeLAxe, recalculées dans ce fichier) ; des assertions ajoutées (R107 allure 1 et motif gardé, `EnRetourContre` nul) ; un paramètre optionnel `photos` ajouté à un assistant.
- Chaque ligne supprimée a sa remplaçante, et aucune assertion n'est retirée sans remplacement.
- Changements de valeur d'empreinte tous expliqués par R106 et R107 : s27-engagement, s14-courte, s14-longue et s55-fort, les empreintes de match 42 et 18, et les empreintes de référence (graines 1, 42, 43, 2026 et réglages).
- Les valeurs P12 et du « relevé du 14 » sont de nouveaux relevés, pas des cibles : c'est ce que la spec dit.

**(3) Empreintes : conforme.**
- Graine 42 : `5f64.729b.7f25` (attendu). Graine 18 : `f75c.e36f.bc40` (attendu).
- Éteintes : le test `Interrupteur_Matchs` compare à tests/references/empreintes-avant-compensation.json, et les assertions du test exigent 42 = `a31f.2919.28da` et 18 = `e392.8343.3336`. Il passe, ainsi que `Interrupteur_Situations`, qui rejoue 114 situations et leur exige leur empreinte d'avant. Ce fichier de référence est non suivi par git, mais ses valeurs de graine 42 et 43, etc., sont celles de l'ancien empreintes-agents.json (HEAD).
- `SansTacleNiDribble` : test existant TestsDesDuelsAuSol, 42 = `23da.9090.8cd2` et 18 = `bb27.28cf.bbce`, inchangé et passant.
- Je n'ai pas relancé les interrupteurs à la main : ils ne sont pas dans la ligne de commande. Je me fie aux tests, qui passent et dont j'ai lu les assertions.
- Situations changées, vérifiées sur les 114 avec la graine 1 : exactement 4, s14-courte (`814b.a22b.b6b0` à `03df.0889.d23d`), s14-longue (`f9d1.bdeb.1289` à `a751.4319.9e1e`), s27-engagement (`1431.5bda.620e` à `4ef5.dc9a.ce05`), s55-fort (`f91f.ce57.c2b0` à `20bc.4a35.c5dd`). Les 110 autres sont identiques, dont s25, s50-ballon-bas, s56-part, s61-tir et s61-jambes.
- Cause de s55-fort : confirmée par le journal. À la trame du pas 24, le carré 5 est en x = −1,69 et le ballon en x = −1,68. Dans le repère de B, le carré 5 est donc à u = 54,19 et le ballon à 54,18. Il est 1 cm plus haut, borne exclue, et sa cible est derrière lui, donc R107 joue légitimement (allure 1). La position diffère de 1 cm ensuite, sans changer les événements (rapport tech-moteur-ia-tour-2, doute 1). La règle est appliquée comme écrite. Un cas de borne à valider reste pour design-tactique, c'est déjà signalé dans le rapport technique. Je n'ai pas pu isoler l'effet de R107 sur s55-fort en l'éteignant, car l'interrupteur n'est pas accessible en ligne de commande. La conclusion s'appuie sur le journal et sur la lecture du rapport.
- Pour s14-courte, s14-longue et s27-engagement, je n'ai pas vérifié leur cause individuellement : seulement qu'elles changent et que les autres non.

**(4) S57 et S62 : conforme.**
- `./simu situation s62-seul --graine 1` : `b4ee.6ccf.ad2b` (attendu). `s50-ballon-bas` : `a9df.88fd.acbd` (attendu, inchangé). Les autres relevés : s57 `8ec6.b6cf.9b8e`, s57-ligne `23f8.1d6e.254c`, s57-ligne-sans-compensation `3910.9be0.a13e`, s57-sans-compensation `b34b.4097.4e94`, s62 `5700.1878.2d85`, s62-sans-compensation `ea53.1492.2e61`. Ils sont égaux à ceux inscrits dans les tests, qui passent.
- Rôles lus dans les motifs de la trame (le journal n'a pas de ligne « désignation ») et comparés à compensation_tete_tir-sortie.txt :
  - S62 : A6 cadre dès le pas 1 ; à la trame 4, A4 prend `cadrage` et A6 `couverture`, ce qui correspond à « pas 4 : A4 » (cas (e)) et la suite ne change plus. Sans compensation : l'échange se fait aux trames 26 et 36, ce qui correspond à « pas 26 : A4, pas 36 : A6 ». S62-seul : A6 garde `cadrage`, ce qui correspond.
  - S57 : A4 `cadrage`, A6 `couverture` dès le pas 1 et pour toute la durée, ce qui correspond à « A4 jamais A6 ». Sans compensation : A6 cadre, A4 couvre, ce qui correspond.
  - S57 ligne : le motif d'A4 est `alignement`, jamais `retour` (R107 tour 2).
- Les tests de sens 7, 9, 10, 11, 12 à 15 sont présents (TestsDeLaCompensation.cs) et passent. Ils contiennent la garde « aucune ligne duel ni faute ».

**(5) `compensation_tete_tir.py` : « RÉSULTAT : aucun écart » obtenu, avec deux réserves.**
- Sortie identique à compensation_tete_tir-sortie.txt, sauf une ligne : la ligne 19 de la sortie enregistrée dit « compensation.marge 1,0 m (valeur de départ : pas encore dans agents.json) ». Le script actuel affiche la ligne sans ce commentaire. Le fichier -sortie.txt est donc légèrement périmé.
- **Réserve 1 : le calcul est resté sur l'ancienne lecture de R107.** Le script écrit encore, aux lignes 389, 401 à 404 et 411, le motif `retour` pour A4 de S57-ligne (« A4 court (motif « retour ») des pas 1 à 24 »). Il vérifie même « motif retour au pas 1, puis alignement ». Or R107 (tour 2) et le code donnent `alignement` tout du long. Le script passe parce qu'il modélise l'ancienne règle, pas parce qu'elle est vraie. Les pas (24 avec R107, 28 sans) et les vitesses (6,00 et 4,90 m/s) ne sont pas concernés par le motif. À corriger par la Technique : le script, puis la sortie, et les lignes 70 et 321 du fichier -sortie.txt (reportées dans la spec).
- **Réserve 2 : le texte de la spec renvoie à ces lignes** (« A4 court (motif retour) »). À vérifier lors du report dans le tableau des situations, ce n'est pas du code.

**(6) Compteurs de `./simu match` : conforme à la spec.**
- Deux lignes après « Tacles sans objet » et « Duels au sol… CORRECT » :
  - graine 42 : « Relais de compensation (R106, cas (e)) : 200 ; désignations où un joueur dépassé a cédé la place : 655 » et « Retours de ligne en course (R107) : 8031 joueurs-pas (803,1 s de course cumulées) ».
  - graine 18 : 228 relais, 731 désignations où un joueur dépassé a cédé la place, 8115 joueurs-pas (811,5 s).
- Ces nombres sont des relevés, jamais des cibles. Ils ne sont pas dans le journal ni dans l'empreinte. Un relais environ tous les 212 pas (42498 pas / 200) est plausible, mais ce n'est pas à moi de le juger.
- Autres lignes de la mesure « Défense des tirs » (match 42) : 134 tirs, 126 ouverts, 8 avec un défenseur, 30 contrés (22,4 %), 0 hors surface.

### Règles fixes
Aucune violation : aucun vrai nom (Équipe A et B), le moteur de match produit le résultat, aucune valeur ne règle un score ni un nombre de tacles, une seule valeur nouvelle sans source marquée comme telle.

### À reprendre (avant d'enregistrer, non bloquant pour le code)
1. specs/moteur-de-match/calculs/compensation_tete_tir.py (lignes 389, 401 à 404, 411) : encore le motif `retour` pour R107. À aligner sur R107 tour 2 (motif `alignement` gardé), puis relancer et recopier la sortie.
2. specs/moteur-de-match/calculs/compensation_tete_tir-sortie.txt : ligne 19 périmée, et lignes 70 et 321 (motif « retour »). À régénérer après la correction du script.
3. À VALIDER PAR RAPHAËL, déjà signalé par la Technique : s55-fort, cas de borne de R107 (1 cm au-dessus du ballon, borne exclue). La règle est appliquée comme écrite et aucun événement ne change. Aucune action de ma part.

### Comment Raphaël peut contrôler
- `cd jeu` puis `./simu verifier` : doit finir par « TOUS LES TESTS PASSENT (1535 sur 1535) ».
- `./simu match --graine 42` : « Empreinte : 5f64.729b.7f25 », puis en bas les deux lignes « Relais de compensation… 200 » et « Retours de ligne en course… 8031 joueurs-pas ».
- `./simu match --graine 18` : « Empreinte : f75c.e36f.bc40 ».
- `./simu situation s62-seul --graine 1` : « Empreinte : b4ee.6ccf.ad2b ». `./simu situation s62 --graine 1` : `5700.1878.2d85` ; ouvrir la page : à partir du pas 4, A4 cadre le porteur et A6 couvre.
