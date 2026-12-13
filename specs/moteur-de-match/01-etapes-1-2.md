# Moteur de match : étapes 1 et 2 (placement, passes, tirs, duels, défense)

---

**RELECTURE TECHNIQUE — 2026-12-13 (tâche 2.2g, le contrôle raté devient un geste)**

Écrite par `design-technique`, skill `revue-technique-de-spec`, sur la consigne du CEO (`memoire/seances/2026-12-13-controles-rates/consigne-design-technique.md`). **Rien n'a été lancé.**

VERDICT : **codable**, sous trois réserves : (1) `python3 specs/moteur-de-match/calculs/controle_rate.py` (nouveau) finit par « RÉSULTAT : aucun écart » ; ses parties 3 à 5 (course du ballon raté, vitesses au contact, repères du banc) sont à reporter ; (2) Raphaël répond au point 46 (six valeurs sans source, ballon arrêté pris sans tirage) ; (3) `agents.json` porte déjà les huit noms nouveaux et n'a plus les sept retirés : le moteur le refusera tant que le code n'est pas fait (liste stricte des noms) ; le fichier et le code partent ensemble.

| Ce qui est écrit | Où |
|---|---|
| Quatre causes, formule de la chance de rater, raté physique, ballon à l'arrêt, définition commune avec Wyscout, champs du journal, situations à reprendre, banc S44 à S48, tests de sens, empreintes | Sous R59, « Le contrôle raté devient un geste (tâche 2.2g) » ; renvoi en tête de R59 |
| Sept valeurs `controle.*` retirées, huit ajoutées | Tableau des valeurs ; `jeu/donnees/reglages/agents.json` |
| S23 à reprendre, S44 à S48 | Tableau des situations |
| Point 46 | « À VALIDER PAR RAPHAËL » |

À PRÉCISER : (a) par `tech-moteur-physique` : R57 fait-elle bien courir vers un ballon raté qui roule, sans frappe ni visé (jusqu'ici un raté donnait un ballon à l'arrêt) ; `PhysiqueDuPas.cs` lit aussi `controle.rebond` ; (b) les tirages imposés couvrent-ils U et z d'un contrôle (S23, test 4) ; (c) nombre de décimales des champs ajoutés au journal ; (d) les textes d'avant qui citent l'ancienne chance (S03 b : 0,83 ; S22 : 0,70 ; S23 : fourchettes ; R58 : 0,562 ; `ballon.py`, `defense.py`) ne sont pas barrés sur place : leurs nouvelles valeurs sont sous R59, « Situations à reprendre ».

**RÉPONSES DE LA TECHNIQUE (`tech-moteur-physique`, 2026-12-13, code de la tâche 2.2g fait).** (a) Oui : R57 court vers un ballon raté qui roule (S23 : A10 repart au pas 11, motif `ballon_libre`, et reprend le ballon au pas 32) ; `PhysiqueDuPas.cs` ne lit plus `controle.rebond`. (b) Non, ils ne les couvraient pas : extension faite, clé facultative `tirages_du_premier_controle` : [U, z] dans le fichier d'une situation (U de 0 à 1, z de −3 à +3), **à valider par Raphaël**. (c) `vitesse` et `hauteur` : 2 décimales ; `pression`, `surprise`, `chance_rate` : 4 décimales. (d) Les textes d'avant sont barrés sur place ci-dessous. Le relevé du programme et du banc est sous R59, « Relevé de la Technique ».

CONTRADICTIONS : aucune avec R58 (« surpris » : même réaction, même P0 ; le manque de préparation vaut aussi hors d'une frappe, après une déviation, là où le rayon de R58 reste 1 m), R60, R75, R76. Une avec `bornes.probabilite_max` : le contrôle ne passe plus par `bornerP`, sinon 5 % de ratés au mieux. Hors de ma spécialité, signalé : la surprise punit l'adversaire touché dans les jambes (0,508), plus qu'avant (0,438) ; c'est voulu (un contre, pas une interception), à confirmer par `design-tactique`.

AJOUTS AU MODÈLE DE DONNÉES : 4.6, sept valeurs retirées, huit ajoutées : **199 valeurs**, domaine `controle` à 15. 6.4, événement `controle` : champs `vise`, `vitesse`, `hauteur`, `pression`, `surprise`, `chance_rate`, `cause`. Section 7 : liste fermée des causes. Aucun champ d'état nouveau.

---

**RELECTURE TECHNIQUE — 2026-12-13 (tâche 2.2f, le passeur lit la ligne au temps)**

Écrite par `design-technique`, skill `revue-technique-de-spec`, sur la consigne du CEO (`memoire/seances/2026-12-13-passeur-ligne/consigne-design-technique.md`). **Rien n'a été lancé.**

VERDICT : **codable**, sous trois réserves : (1) `python3 specs/moteur-de-match/calculs/passeur_ligne.py` (nouveau) finit par « RÉSULTAT : aucun écart » ; ses valeurs (S12, S13 recalées, exemple 1) sont à reporter ; (2) Raphaël répond au point 45 (marge 0,3 s, sans source ; attributs lus) ; (3) `agents.json` porte déjà `passe.marge_ligne` : le moteur le refusera tant que le code n'est pas fait (liste stricte des noms) ; le fichier et le code partent ensemble.

| Ce qui est écrit | Où |
|---|---|
| Trajectoire prévue, temps d'accès, retard, « dans ses jambes », f, marge, ce qui ne change pas, situations à recaler, tests, empreintes | Sous R38, « La ligne lue au temps (tâche 2.2f) » ; définition de f barrée dans R37 |
| `passe.marge_ligne` ; textes de `passe.perte_ligne` et `passe.couloir_ouvert` | Tableau des valeurs ; `jeu/donnees/reglages/agents.json` |
| Point 45 | « À VALIDER PAR RAPHAËL » |

À PRÉCISER : (a) où vit le calcul R12/R52 partagé par la Décision et la Physique : à la Technique (précédent : `DureeDeCourse`) ; (b) `calculs/defense.py`, parties 9 et 10 (notes de A4, graine 18) calculent f à l'ancienne : à retoucher ; (c) positions exactes de B4 dans S12 et S13 : sortie du programme.

CONTRADICTIONS : aucune avec R57, R58, R75. Deux écarts de logique signalés, hors de ma spécialité : R27 (le receveur se rend libre selon la distance, `passe.couloir_ouvert`) et `passe.vitesse_estimee` (13 m/s pour viser D, alors que le ballon met 1,69 s pour 20 m, soit 11,8 m/s) ne lisent pas le temps comme le passeur : à `design-tactique`.

AJOUTS AU MODÈLE DE DONNÉES (4.6) : `passe.marge_ligne` (s) : 198 valeurs, domaine `passe` à 20. Aucun champ d'état nouveau.

---

**RELECTURE TECHNIQUE — 2026-12-13 (tâche 2.2e, temps de réaction)**

Écrite par `design-technique`, skill `revue-technique-de-spec`, sur la consigne du CEO (`memoire/seances/2026-12-13-passes-coupees-en-route/consigne-design-technique.md`). **Rien n'a été lancé.**

VERDICT : **codable**, sous deux réserves : (1) Raphaël répond au point 44 (écart dû à l'anticipation, valeur de départ 0,1 s) ; (2) `agents.json` porte déjà les deux noms nouveaux : le moteur le refusera tant que le code n'est pas fait (liste stricte des noms) ; le fichier et le code partent ensemble.

| Ce qui est écrit | Où |
|---|---|
| Formule, plages, table en pas, lecteurs (code, R58, R75, gardien, programmes), tests, empreintes | Sous R57, « Le temps de réaction (tâche 2.2e) » |
| `anticipation.reaction_moyenne`, `anticipation.reaction_ecart` | Tableau des valeurs ; `jeu/donnees/reglages/agents.json` |
| Point 44 | « À VALIDER PAR RAPHAËL » |

À PRÉCISER : les valeurs annoncées par `ballon.py`, `course_sol.py`, `joueurs_au_ballon.py` (S22, S23, exemple 3, passe type) reposent sur l'ancienne réaction ; à recalculer après retouche des programmes (liste sous R57), lancés par le CEO.

CONTRADICTIONS (barrées sur place le 2026-12-13 par le CEO, retouche (a) du CTO) : R58 (« soit 3 pas à 50 », « à 100 d'anticipation, la réaction est nulle ») et la précision du gardien provisoire (« 0,3 s, soit 3 pas ») décrivent l'ancienne réaction : la nouvelle section les remplace (7 pas ; 6 pas à 100 ; gardien 0,7 s). Aucune avec la variante 2.1e ni avec « au plus k ».

AJOUTS AU MODÈLE DE DONNÉES (4.6) : `anticipation.reaction_max` retirée, deux valeurs ajoutées : 197 valeurs, domaine `anticipation` à 2. Aucun champ d'état nouveau.

---

**RELECTURE TECHNIQUE — 2026-12-12 (joueurs au ballon, passes coupées dès la frappe, graine 18 sur les vraies positions)**

Écrite par `design-technique`, skill `revue-technique-de-spec`, sur la consigne du CTO (`memoire/seances/2026-12-12-blocage-et-joueurs-au-ballon/chef-cto.md`, étape 1). **Rien n'a été lancé.**

VERDICT : **codable**, sous trois réserves :
- (1) `python3 specs/moteur-de-match/calculs/joueurs_au_ballon.py` et `python3 specs/moteur-de-match/calculs/defense.py` finissent par « RÉSULTAT : aucun écart » (section 1 retouchée ; partie 10 nouvelle). Valeurs nouvelles à confirmer par le CEO ;
- (2) Raphaël choisit k (point 42 ; valeur de départ 1) et répond au point 43 ;
- (3) le partenaire X de la coupe de B10, lu dans la trame du pas 6 780 de la graine 18 (sous R45, « Un écart avec R76 »).

| Ce qui est écrit | Où |
|---|---|
| Au plus k adversaires vers une passe au sol, filtre « avant le receveur », tests, compteurs | Sous R57, après la variante 2.1e |
| Contact d'un joueur surpris (option (a)), test, compteur ; (b) laissée à `design-tactique` | Sous R58 |
| `chasse.k_interception`, `controle.rayon_surpris` | Tableau des valeurs |
| Pas attendu à la graine 18 rejouée (partie 10) ; S43 gardée telle quelle | Sous R45 ; note sous S43 |
| Points 42 et 43 | « À VALIDER PAR RAPHAËL » |

À PRÉCISER : (a) le moyen d'éteindre le filtre pour le test de non-régression, hors du fichier de réglages : à la Technique ; (b) le pas P0 où A4 obtient le ballon à la graine 18 (6 774 selon le constat) : à lire dans le journal.

CONTRADICTIONS : une possible, R76 et le code, sur le X de B10 (sous R45). Aucune avec la variante 2.1e, R59, R60, R75 ou R79. Le filtre compare des **abscisses sur la trajectoire**, à ne pas confondre avec le u des Notations.

AJOUTS AU MODÈLE DE DONNÉES (4.6) : deux réglages, à coder (194 valeurs, 196 avec les deux `temporisation.*`). Aucun champ d'état nouveau : le filtre lit le point gardé du visé, et « surpris » se déduit de la réaction en cours.

---

**RELECTURE TECHNIQUE — 2026-12-12 (blocage de la graine 18)**

Écrite par `design-technique` sur la consigne du CTO (`memoire/seances/2026-12-12-etape-2-tache-2-1e/chef-cto-relecture-retouche.md`, section 3). **Rien n'a été lancé.**

VERDICT : **codable**, sous deux réserves :
- (1) `python3 specs/moteur-de-match/calculs/defense.py` doit finir par « RÉSULTAT : aucun écart » (partie 9 nouvelle). Valeurs à confirmer par le CEO ;
- (2) Raphaël valide le point 41.

À PRÉCISER : les positions exactes de la graine 18 au pas 6 780. S43 est une mise en place supposée, à recaler si elles diffèrent.

| Ce qui est écrit | Où |
|---|---|
| Le point fixe, calculé (B10 : notes de R76 ; A4 : notes de R32 à R49) | Sous R45, « Usure de la temporisation » |
| La règle, ses deux valeurs, leurs plages | Idem ; tableau des réglages |
| Le pas où le porteur a obtenu le ballon | Précision sous R31 |
| S43 et sa variante sans usure | Tableau des situations ; « Étape 2 : situations forcées » |
| Critère « porteur bloqué » pour le lot | Sous R45 |

CONTRADICTIONS : aucune. R61, R75 et R76 sont inchangées. S40 reste la même : sa dernière décision est au pas 27, sous le délai de 30 pas.

AJOUTS AU MODÈLE DE DONNÉES (5.1, 4.6) : le pas où le porteur a obtenu le ballon ; deux valeurs proposées, comptées seulement après validation.

---

**RELECTURE TECHNIQUE — 2026-12-12 (retouche de la variante 2.1e, après l'étape 2)**

Écrite par `design-technique`, avec le skill `revue-technique-de-spec`, sur la consigne du CTO (`memoire/seances/2026-12-12-etape-2-tache-2-1e/chef-cto-relecture.md`). **Rien n'a été lancé**, ni le programme ni git. Le code de la branche a été lu dans le patch `tech-moteur-physique-variante-inachevee.patch`, et non avec `git show`.

VERDICT : **codable**, sous deux réserves :
- (1) `python3 specs/moteur-de-match/calculs/course_sol.py` doit finir par « RÉSULTAT : aucun écart ». Les valeurs nouvelles sont marquées « à confirmer par le CEO » ;
- (2) `design-tactique` relit la retouche, avant le code (consigne du CTO).

| Reprise | Ce qui est écrit | Où |
|---|---|---|
| Défaut 1 (élan ignoré) | On regarde où est la copie **au pas k** ; n_attente : dans le rayon de n à k | Sous R57, « Retouche du 2026-12-12 » |
| Défaut 2 (copie à 1,01 m) | Un point est accepté si la copie sans freinage a le contact de R58 au pas k, **ou** si la copie avec freinage y est. Cohérent avec R58 ; l'option « segment de la copie » est écartée | Idem ; « Le point d'accès » ; « Le choix » (troisième cas) |
| Filet | Il rejoue la course choisie. Cible : zéro | « Le déclencheur » |
| Prévision (3) | « attaque le plus souvent » retirée ; aucune proportion prévue | « Ce que Raphaël verra » ; point 40 |
| Écarts | Test 8 (`attend`) ; ligne « Marge » S22 ; compte 192 ; N du ballon en l'air | Tests ; valeurs ; tableau des réglages ; 2.1d |

Calcul lancé par le CEO le 2026-12-12 : aucun écart ; A9 reste au pas 15 ; valeurs des cas 6 et 7 recopiées sous R57.

CONTRADICTIONS : aucune nouvelle. Le contact de R58 et la retouche emploient le même test.

AJOUTS AU MODÈLE DE DONNÉES (5.1, 4.6) : le début du segment du ballon avant le point d'accès ; 192 valeurs, domaine `chasse` à 2.

---

**RELECTURE TECHNIQUE — 2026-12-12 (tâche 2.1e, étape 1 ; reports de 2.2b)**

Par `design-technique`, skill `revue-technique-de-spec`. Sources : la consigne du CTO (`memoire/seances/2026-12-12-etape-2-tache-2-2b/chef-cto.md`) et le diagnostic du match 42. **Rien n'a été lancé** : `python3 specs/moteur-de-match/calculs/course_sol.py` est à lancer par le CEO.

VERDICT : **codable**, sous trois réserves :
- (1) `course_sol.py` doit finir par « RÉSULTAT : aucun écart » ;
- (2) `design-tactique` relit la variante ;
- (3) Raphaël confirme le point 40 (ce qu'il verra).

| Reprise | Ce qui est écrit | Où |
|---|---|---|
| 1. Variante 2.1e de R57 | Temps lancé (R8 rejouée sur une copie) ; point d'accès au sol cherché avec lui ; choix attendre ou attaquer avec `chasse.marge_attente` = 0,1 s ; déclencheur « en retard » gardé comme filet ; ballon à l'arrêt avec freinage ; même estimation recommandée pour 2.1d | Sous R57 ; R8 (« Course sans freinage ») ; tableau des valeurs ; point 40 |
| 2. T12 | S04 et S28 : empreinte change, constat inchangé (A10 marque B4) ; S24 : touche au pas 78 ; S22 et S23 avec 2.1e | « Les situations de l'étape 1 une fois la défense construite » |
| 3. Choix de 2.2b | Mise en place : R77 seule ; tireur d'une remise marquable ; X à moins de 2 m de son but : M au centre du but | Sous R78 |

À PRÉCISER :
- **B11 et A9 sont reconstruits**, le journal ayant été effacé. Le moteur dira, en 2.1e étape 2, ce que font les vrais joueurs à ces pas.
- **`s28`, `s14-courte` et `s14-longue`** : leur choix sous la nouvelle estimation est à constater par le moteur.
- **`diagnostic_passes_sol.py`** reconstruit le point avec la formule : il est à adapter avant de compter A et B après 2.1e.

CONTRADICTIONS :
- (a) L'exemple 3 compte encore l'ancien ballon (1,17 s au lieu de 1,35 s). C'est signalé sous R57, pas corrigé.
- (b) La consigne du CTO pour l'étape 2 (« le receveur ralentit et attend ») ne correspond pas à ce que la règle produit le plus souvent : voir le point 40.

AJOUTS AU MODÈLE DE DONNÉES (5, 5.1) :
- le « choix de course au ballon » étendu au ballon au sol ;
- par joueur, le pas où le ballon doit atteindre son point d'accès ;
- le réglage `chasse.marge_attente`.

---

**RELECTURE TECHNIQUE — 2026-12-11 (reprises après les tâches 2.1, 2.1b et 2.1c)**

Par `design-technique`, skill `revue-technique-de-spec`, sur la relecture du CTO (`memoire/seances/2026-12-11-etape-2-tache-2-1c/chef-cto.md`, points 3, 5 et 6) et les trois rapports de `tech-moteur-physique`. **Rien n'a été lancé : je n'ai pas d'outil pour exécuter un programme.** Rien n'est écrit dans `jeu/` ni dans `technique/`.

VERDICT : **codable**, sous deux réserves : (1) la variante de R57 attend la réponse de Raphaël (A : toujours freiner, déjà codé ; B : n'attendre que si l'on estime arriver avant le ballon, recommandé par le CTO) ; (2) `python3 specs/moteur-de-match/calculs/chute_lobee.py` (section 4, nouvelle) et `python3 specs/moteur-de-match/calculs/defense.py` (une ligne ajoutée en partie 8) doivent être lancés par le CEO et finir par « RÉSULTAT : aucun écart ».

| Reprise | Ce qui est écrit | Où |
|---|---|---|
| 1. Variante de R57 | « Proposée le 2026-12-11 », validée par Raphaël le 2026-12-11 : le choix (attendre ou attaquer), fait une seule fois à la prise du point d'accès ; l'estimation ; le cas limite ; les trois cas où il est refait ; S35, `R53_Centre`, `s14-longue`, `s28` | Sous R57 ; `calculs/chute_lobee.py`, section 4 |
| 2. « Écart connu » retiré | `gardien_provisoire.vitesse` est lue par le code depuis la tâche 2.1b | R68 ; tableau des valeurs ; note du 2026-12-11 « reprises de spécification » |
| 3. Trois choix de la tâche 2.1 | `sans_erreur` refusé sur un `TACLER` ou `DRIBBLER` forcé ; `porteur` et `defenseur` à `null` dans un duel aérien ; « éliminé jusqu'au pas » borne comprise | « Vocabulaire ajouté pour les gestes forcés » ; R85 et tableau des événements ; R84 |
| 4. R51 | La part de course du gardien provisoire lit `gardien_provisoire.vitesse` (voulu) | Sous R51 |
| 5. S39 | Erreur de rangement dans la phrase : S39 est une manœuvre sur le match 42, pas un fichier de situation | Sous R57, « Ce qui change dans les situations » |
| 6. 11,5 s contre 11,0 s | 11,5 s est juste : A10 va se poser en (52,5 ; 9,15), il ne franchit pas la médiane en courant | R95, point 4 ; « Valeurs calculées par le programme » |
| 7. Réaction du gardien dans R57 | Valeur fixe : `gardien_provisoire.niveau` / 100 à la place de n(anticipation), soit 0,3 s ; aucun réglage créé ; tâche séparée | Sous R57 |

À PRÉCISER :
- **R57, variante, pour `design-tactique`.** Une zone étroite demeure autour de l'égalité (un joueur qui estime arriver un ou deux dixièmes avant le ballon). Le tableau « de 1 à 10 m » du programme la montre. Une marge en secondes est possible ; je ne l'ai pas ajoutée.
- **`s14-longue` et `s28`, pour `tech-moteur-physique` (tâche 2.1d).** Leur résultat avec la variante est attendu, pas calculé : seul le moteur joue ces situations. Le contrôle par les empreintes de la tâche 2.1b est écrit sous R57.
- **`defense-sortie.txt` et `chute_lobee-sortie.txt`** sont à refaire après le lancement : les deux programmes ont changé.

CONTRADICTIONS : (a) R57, réaction du gardien, contre R73 : levée par la valeur fixe ; le code suit à une tâche séparée. (b) `ballon.py` et `defense.py` (11,0 s) contre le moteur (11,5 s) : c'est le calcul qui était faux. (c) R57 annonçait S39 comme situation changée : corrigé.

AJOUTS AU MODÈLE DE DONNÉES (`specs/modele-de-donnees.md`, sections 4.1, 4.7, 5, 5.1 et 6.4) : par joueur, le « choix de course au ballon en l'air » (vide, `attend`, `attaque`), proposé, en attente de Raphaël ; `porteur` et `defenseur` à `null` dans une ligne `duel` aérien ; `sans_erreur` refusé sur un duel forcé ; « éliminé jusqu'au pas » confirmé borne comprise ; pour le gardien provisoire, tout attribut lu par une règle vaut `gardien_provisoire.niveau`, et sa vitesse maximale vaut `gardien_provisoire.vitesse` partout.

---

**RELECTURE TECHNIQUE — 2026-12-11 (tâche 2.0a, règles de l'étape 2)**

Par `design-technique`, skill `revue-technique-de-spec`, sur la consigne du CTO (`memoire/seances/2026-12-11-plan-etape-2/chef-cto.md`). Relu : les règles [É2] (R47, R75 à R86, ligne `faute` de R65), R68, les situations S29 à S38, contre `technique/plan-technique.md`, « L'étape 2 du moteur ». **Rien n'a été lancé : je n'ai pas d'outil pour exécuter un programme.**

VERDICT : **codable, sous deux réserves** : (1) `python3 specs/moteur-de-match/calculs/defense.py` doit avoir été lancé par le CEO et finir par « RÉSULTAT : aucun écart », et ses « VALEURS À REPORTER » recopiées ; (2) les propositions 36 à 39 de « À VALIDER PAR RAPHAËL » sont écrites sous les règles comme si elles étaient acceptées.

À PRÉCISER : plus rien pour T1 à T13. Chaque réponse est sous sa règle, datée « 2026-12-11 (tâche 2.0a) » : T1, T2, T4 sous R75 et R76 ; T3 sous R79 ; T5 sous R81 ; T6 sous R80 et R82 ; T7 et T13 sous R84 ; T8 sous R85 ; T9 sous R86 ; T10, T11 et T12 dans « Étape 2 : situations forcées et situations revues ». Reste à `design-tactique` : la mise en place de S35, qui repose sur une égalité exacte. **Retouches du 2026-12-11, après la relecture du CTO** (`memoire/seances/2026-12-11-etape-2-tache-2-0a/chef-cto.md`) : S29, B4 a `tacle` 40 (la marge passe de 0,007 à 0,067) ; R57, on freine pour attendre un ballon en l'air (précision sous R57, programme `calculs/chute_lobee.py`, tâche 2.1c) ; `defense.py` retouché. **Ces deux programmes n'ont pas été relancés depuis : à lancer par le CEO.**

CONTRADICTIONS : (a) R75 et R76 contre R57 : levée (motif du pas précédent, sous R87). (b) Le CTO écrit que l'agressivité du geste `TACLER` va de 1 à 5, R80 calcule A entre −1 et +1 : le geste porte un cran, cran = 3 + 2 × A. (c) S32, calculée le 2026-12-10 avec un pas de retard sur le porteur, contre le plan technique (un joueur déplacé l'est avant la décision) : recalculée. (d) R57 (course sans freinage vers un point de chute fixe) contre le plan technique : levée le 2026-12-11 (précision sous R57 ; code à la tâche 2.1c). (e) R68 contre le code : corrigée à la tâche 2.1b.

AJOUTS AU MODÈLE DE DONNÉES (reportés dans `specs/modele-de-donnees.md` le 2026-12-11 : sections 4.7, 5, 5.1, 6.3 et 9) : paramètre `agressivite` (entier, 1 à 5) du geste `TACLER` ; dans l'état du match, lus par la photo : le défenseur désigné de chaque équipe, le pas de sa désignation, son option (`cadrage`, `coupe_ligne`, `pressing`), le partenaire X d'une coupe, le porteur vu à la désignation ; « éliminé jusqu'au pas » et « pas du dernier duel au sol » par joueur ; le joueur qui a raté le dernier contrôle ; la vitesse d'un joueur déplacé par une situation. Dans un fichier de situation : les tirages imposés d'un duel (un ou deux nombres entre 0 et 1) ; la fin du statut `deplace` au premier duel.

---

**RELECTURE TECHNIQUE — 2026-12-10**

Par le concepteur technique (`design-technique`), skill `revue-technique-de-spec`. Cette note est le seul ajout fait à ce fichier : aucune règle n'a été retouchée. Relu en entier, avec `specs/equilibrage/01-tests-decidables-etapes-1-2.md` (« la liste des tests ») et `technique/plan-technique.md` version 0.3. Rien n'a été lancé : aucun code n'existe.

**VERDICT : à préciser.**

Un développeur ne peut pas coder cette spécification sans inventer. Le socle est solide : 89 règles numérotées, 179 valeurs nommées, 17 événements, trois exemples dont les calculs tombent juste. Mais il reste quinze points où il devrait deviner (P1 à P15) et six manques pour les tests (T1 à T6). Aucun ne demande de refaire la spécification : chacun se règle par une réponse courte de son auteur, `design-tactique`, et pour quelques-uns par la Technique. Je ne réponds à aucun, et à aucun point « À VALIDER PAR RAPHAËL ».

**À PRÉCISER : la règle, ce qui manque, la question à poser à l'auteur**

Étape 1 :

- **P1. Notations (« Repère d'équipe », « Angles d'erreur »), R42, R52 à R55, événement `tir`.** Manquent : la formule qui relie v (repère d'équipe) à y (journal) ; le signe de y dans `point_vise` et `franchit` d'un tir ; de quel côté est « le poteau de droite ». Et les exemples tournent à l'envers de la notation : celle-ci dit qu'un angle positif tourne dans le sens inverse des aiguilles d'une montre, donc vers la gauche du joueur ; l'exemple 1 (étape 9) et l'exemple 2 (étapes 5 et 6) font tourner un tirage positif vers les v positifs, donc vers sa droite. Question : « Pour une équipe de `sens` +1, y vaut-il +v ou −v ? Un z1 positif envoie-t-il le ballon à droite du joueur (exemples) ou à gauche (notation) ? Dans `franchit`, y positif est-il à droite du tireur ? »
- **P2. R5, R66, R67.** Manque : où sont les vingt-deux joueurs au pas 0, et à la reprise après le changement de côté. Question : « Sont-ils posés d'office sur leur cible de coup d'envoi, ou y vont-ils en courant ? Le délai `remise.delai` s'applique-t-il au coup d'envoi d'une période ? »
- **P3. R1, R10, R12.** Manque : l'ordre des opérations dans un pas (joueurs puis ballon, ou l'inverse ; position du joueur prise au début ou à la fin du pas pour les contacts) et la façon de ralentir le ballon. La situation S02 annonce un arrêt à 48 mètres : c'est vrai si le ballon avance avec la moyenne de sa vitesse avant et après la baisse ; sinon il s'arrête à 48,6 ou à 47,4 mètres (mon calcul, 80 pas). Question : « Quel ordre dans un pas, et quelle vitesse sert à avancer le ballon ? »
- **P4. R55, R56, R69, « Cas limites », événement `tir`.** Deux manques. Le contre d'un tir se calcule-t-il avec les positions au pas de la frappe (comme l'arrêt du gardien, R69) ou pas à pas pendant le vol (comme le dit R10) ? Et « Cas limites » donne l'issue `sans_suite` à un tir en cours à la fin d'une période, alors que R56 et le tableau des événements ne connaissent que `cadre`, `non_cadre`, `contre`. Question : « Positions au pas de la frappe ou pendant le vol ? `sans_suite` entre-t-il dans les issues de `tir` ? »
- **P8. R71, R73 contre R36, R39.** Le gardien provisoire « ne lit pas son rôle », mais ses passes passent par R36 et R39, qui lisent les curseurs `risque_passe` et `longueur_passe`. Question : « Ces curseurs valent-ils le cran 3 pour lui ? La consigne `relance.type` s'applique-t-elle à ses relances ? » La réponse pèse sur les tests `SOU-C6a`, `SOU-C6b`, `SOU-C6c` et `NSO-C8`.
- **P9. R31, R61, événement `conduite`.** Manquent : ce que fait le porteur pendant `controle.delai` (cible, allure) ; quand une conduite « se termine ». Question : « Plusieurs décisions `CONDUIRE` de suite font-elles un seul événement `conduite` ou plusieurs ? Quel motif porte le porteur ? »
- **P10. R18.** Manque : la phase de départ quand une possession commence entre 33 et 37 mètres (la bande de `phase.hysteresis`). Question : « Relance en dessous de 35 mètres, attaque placée au-dessus ? Un événement `phase` est-il écrit à chaque changement de possession, même si le nom de la phase ne change pas ? »
- **P11. R14, R57.** Manquent : la règle de course pour un ballon entre deux rebonds (R57 ne couvre que le ballon au sol, le ballon lobé avant sa chute et le ballon à l'arrêt) ; le point visé quand la trajectoire sort du terrain. Et R14 se lit de deux façons : avec `ballon.rebonds_max` à 2, le ballon roule-t-il à la deuxième retombée ou à la troisième ? S03 (« deux rebonds ») suggère la troisième.
- **P12. Situations S01 à S39.** Elles sont décrites en mots (« un partenaire en retrait », « sur le côté »), sans coordonnées. Le développeur devrait inventer les positions, et ce qu'on voit en dépend. Deux cas refaits à la main avec les valeurs de départ, sur des positions plausibles : S18 au cran 1, la conduite (note 0,206) bat la passe (0,160), alors que la ligne annonce « il passe » ; S19 au cran 5, une passe au sol vers un partenaire proche du point visé (0,19) bat le centre (0,177), alors que la ligne annonce « il centre ». Question : « Donnes-tu les coordonnées de chaque situation, ou valides-tu celles que la Technique choisira ? S18 et S19 sont-elles à revoir ? »
- **P13. Forme des événements.** (a) `duel` et `remise_en_jeu` portent un champ propre `type`, alors que le plan technique réserve `type` à toute ligne du journal (`entete`, `trame`, `evenement`, `fin`) : une ligne porterait deux fois le même champ. (b) `equipe` est ajouté « pour tous » sans dire de qui : celle de `joueur` ? Et l'équipe de `perdant`, `porteur`, `defenseur`, `victime`, `perdue_par`, `vise` ? (c) `point_vise` a deux formes : `[x, y]` pour une passe, `[y, h]` pour un tir. (d) Forme de `sens`, de `touche_par` et de `contre_par` (« numéro et équipe »). (e) Aucune règle ne dit quand `fin_de_periode` est écrit. (f) Quel motif porte un joueur qui reçoit plusieurs corrections de R29.
- **P14. R88, « Données ».** Manquent : la forme des noms dans `reglages_tactiques_non_lus` ; si un réglage `null` y figure ; si un curseur présent dans un rôle où il n'est pas lu (`risque_passe` dans le rôle `defense`) y figure ; si l'emplacement 1 (gardien) doit avoir ses trois rôles.

Étape 2 :

- **P5. R75, R76.** Deux lectures de R75 : « le joueur au plus petit temps d'accès, s'il a le porteur dans son rayon », ou « parmi ceux qui ont le porteur dans leur rayon, le plus petit temps d'accès ». Et R76 ajoute `defense.presser_ballon_libre` « si le ballon n'est pas tenu » : qui est alors « le porteur », et qui l'emporte entre cette règle et la course au ballon libre de R57 ?
- **P6. R82.** Le tirage de faute est fait « avant de résoudre le duel », mais Q1 dit qu'une faute ne naît que d'un tacle. Question : « Un duel déclenché par un dribble seul (défenseur qui ne tacle pas, ou figé comme en S33) passe-t-il par le tirage de faute ? »
- **P7. R70 contre R85 et S35.** Le duel aérien se joue dès que le ballon redescend à `ballon.hauteur_tete` (2,6 m) ; le gardien provisoire ne prend le ballon qu'à 2,44 m. Le duel arrive donc avant, alors que S35 annonce « près du gardien : il prend le ballon, pas de duel ». Question : « Qui a la priorité ? »

Cas rares, à trancher par l'auteur d'une ligne chacun :

- **P15.** R27 : la « direction du but adverse » est-elle l'axe u ou la direction du centre du but. R36 : `risque_passe` vaut-il pour un centre. R47 : plusieurs adversaires à portée de dribble. R54 : trajectoire qui ne coupe jamais le plan de la ligne de but. R58 : deux adversaires arrivent au même pas sur un ballon à l'arrêt. R59 : ballon renvoyé hors du terrain par un contrôle raté. R60 : le passeur retouche lui-même son ballon. R69 : où sont le ballon et le gardien après `capte`. R79 : « le plus proche » se mesure-t-il depuis la position ou depuis la cible. Notations : z « coupé » à ±3, par plafonnement ou par nouveau tirage. `possession.perdue_par` au premier coup d'envoi.

Manques pour les tests (détail dans le tableau de concordance) :

- **T1.** La « ligne du milieu » n'est définie nulle part (seule la ligne défensive l'est, R22). Confirmé. Test `SOU-C4a`.
- **T2.** Les membres de la ligne défensive et son meneur ne sont dans aucun champ du journal. Confirmé, et cela touche aussi cette spécification : la vérification de R22 et de S36 passe par la visionneuse, qui ne lit que le journal (plan technique, « Modules »). À ajouter aux demandes à la Technique.
- **T3.** Le gardien n'est pas désigné dans l'en-tête (le plan y met le nom et les numéros). Confirmé. Les quatre tests `EXE` en ont besoin pour écarter le gardien des « joueurs de champ ». La liste des tests propose de lire le fichier d'équipe : le plan dit que le module Mesures ne voit que le journal. À ajouter aux demandes.
- **T4.** L'équipe d'un `duel` n'est pas écrite en toutes lettres. Confirmé : voir P13 (b). Test `NSO-C10`.
- **T5.** Demandes 1 et 3 à la Technique (`equipe`, `trame`). Confirmé : le plan 0.3 ne les a pas encore reprises. Deux nuances. Le plan laisse les « champs propres » des événements à la Conception : `equipe` peut donc être écrit dans chaque événement sans toucher à l'enveloppe (ma lecture, à faire confirmer par l'Architecte). Et la `trame` du plan porte déjà la position de chaque joueur : les tests `EXE` ne dépendent pas de la demande 3, seulement de T3 ; ce sont les vérifications à la visionneuse (état du ballon, motif) qui en dépendent.
- **T6.** Le calque « valeur du terrain » (R34) demande les trois valeurs `valeur.*`, absentes du journal.

**LES TROIS EXEMPLES, REFAITS À LA MAIN**

- **Exemple 1 : juste**, à une réserve près. Recalculé : pression 0,25 ; passe vers A10, d = 17,0, écart de B6 à la ligne 2,72, f = 0,094, p = 0,751, note 0,0701 ; passe vers A6, d = 18,68, f = 0, p = 0,788, note 0,0406 ; conduites 0,0143, 0,0370 et −0,0185 ; temporisation 0,0268 ; bruit au plus 0,0075 ; E = 1,25 ; vitesse de départ 13,96 m/s ; écart à l'arrivée 0,59 m. Réserve : l'étape 9 fait tourner l'erreur « du côté opposé à B6 », ce qui contredit la notation (P1). Lue à la lettre, la notation met B6 à 2,67 m de la trajectoire, pas à 2,76 ; l'issue ne change pas.
- **Exemple 2 : calculs justes, mais l'issue de l'étape 5 dépend de P1.** Recalculé : θ = 25,77° ; p = 0,238 ; note 0,200 ; visée y = 2,66, h = 1,00 ; 23 m/s ; vol 0,707 s ; portée 2,626 m ; but pour 3 cm. Étape 5 : y = 2,09, h = 1,85, arrêt. Étape 6 : h = 2,449, non cadré. Si y positif est à droite du tireur et que la notation fait foi, z1 = −0,5 éloigne le ballon du gardien : y = 16 × tan(11,44°) = 3,24 m, plus que la portée de 2,66 m, donc **but et non arrêt**.
- **Exemple 3 : juste.** Recalculé : photo +15,75 ; bloc +10 ; ū = 59,95 ; cran 1 : 44,09, 47,99, 63,59, 80,49 ; cran 5 : 51,41, 53,51, 61,91, 71,01 ; longueurs 32,50 et 17,50 ; espaces 15,60 et 8,40 ; temps d'accès 2,15 s et 1,56 s ; libertés 0,98 s et 0,40 s. Les chiffres de S05, S06, S07, S09, S10, S35 et S37 retombent aussi.

**LES VALEURS DE RÉGLAGE**

- 179 valeurs comptées, 32 domaines. Chacune a un nom, une valeur de départ, une unité et un mécanisme. Chaque valeur citée par une règle est dans le tableau, et chaque valeur du tableau est citée par une règle : contrôlé une à une.
- **Manquent** : l'allure du tireur d'une remise (R66 dit « marche », sans valeur) ; l'allure du gardien provisoire (R68).
- **Nombres restés en dur dans une règle**, alors que la spécification annonce que tous sont nommés : les 180 degrés de R55 ; le 0,5 de départ du duel aérien (R85), alors que `duel_sol.base` est nommé ; la coupure de z à ±3 ; les huit points tous les 45 degrés de R27. À nommer ou à déclarer fixes, au choix de l'auteur.
- Deux détails de forme : `gardien_provisoire.niveau` a pour unité « 0 à 100 », qui est une plage ; les virgules deviennent des points dans les fichiers (plan technique, « Données »).

**LE CONTRAT DU PLAN TECHNIQUE (critère 6)**

- **Les entrées tiennent dans l'entrée du match** : équipes, composition et tactique dans `equipes` ; 179 valeurs dans `reglages_moteur` ; `conditions` neutres ; `interventions` vide. **Sauf les situations de test**, qui n'y tiennent pas : c'est la demande 4, déjà écrite.
- **Champs communs** : les dix-sept événements portent `pas`, `genre`, `joueur`, `position`, `issue`, laissés vides quand ils n'ont pas de sens, comme le plan le permet. Un heurt de nom avec l'enveloppe : `type` (P13).
- **« Commun » ou « agents seulement »** : les dix-sept événements et les lignes `trame` sont marqués, champ par champ quand il le faut.
- **Réglages reçus et non lus** : listés. Deux oublis (P14).
- **Liste des gestes** : confirmée, les dix points ont une réponse, avec deux retraits écrits (`CONTROLER` sans direction, `DRIBBLER` sans côté) et onze demandes. À y ajouter : T2, T3, T6 et le champ `type`.

**CONCORDANCE AVEC LA LISTE DES TESTS**

Une ligne par test. « Oui » : tous les événements et champs de la formule sont dans le tableau « Sortie ». Tous les tests par équipe supposent en plus le champ `equipe` (T5).

| Test | Événements et champs dont il a besoin | Présents ? |
|---|---|---|
| `ETA1` | `passe` : `remise` | Oui |
| `ETA2` | `passe` : `remise`, `issue` (`recue`, `sans_suite`) | Oui |
| `ETA3` | `tir` | Oui |
| `ETA4` | `tir` ; `passe` : `remise` | Oui |
| `ETA5` | `faute` | Oui, si Q1 |
| `FRA1` | `tir` : `issue` (`cadre`, `non_cadre`, `contre`) | Oui ; formule à relire si `sans_suite` entre dans `tir` (P4) |
| `FRA2` | `possession` : `equipe` ; `remise_en_jeu`, `ballon_mort` : `pas` | Oui |
| `SOU-C1` | `possession` : `equipe`, `issue`, `position` ; `debut_de_periode` : `sens` | Oui |
| `SOU-C4a` | `passe` : `arrivee`, `pas_fin` ; positions de la `trame` ; ligne défensive ; ligne du milieu | **Non** (T1, T2). Déjà hors compte dans la liste |
| `SOU-C4b` | `passe` : `equipe`, `remise`, `issue`, `position`, `arrivee` ; `sens` | Oui |
| `SOU-C5a` | `passe` : `equipe`, `remise`, `issue`, `arrivee` | Oui |
| `SOU-C5b` | `centre` : `equipe` | Oui |
| `SOU-C6a` | `passe` : `equipe`, `remise`, `issue`, `position`, `arrivee` | Oui |
| `SOU-C6b` | `passe` : `equipe`, `remise`, `issue` | Oui |
| `SOU-C6c` | `passe` : `equipe`, `remise` ; `possession`, `remise_en_jeu`, `ballon_mort` | Oui ; définition de la séquence à resserrer (voir plus bas) |
| `SOU-C9` | `tir` : `equipe`, `position` ; `sens` | Oui |
| `NSO-C2` | `passe` : `equipe`, `remise`, `position` ; `sens` | Oui |
| `NSO-C8` | `duel` : `type` | Oui ; nom `type` à revoir (P13) |
| `NSO-C10` | `duel` : `type`, `declencheur`, `defenseur`, et l'équipe du `defenseur` | **Non en l'état** (T4) : une phrase suffit |
| `EXE-F1` | `trame` : positions ; `possession` ; `sens` ; qui est gardien | **Non en l'état** (T3) |
| `EXE-F2a` | Comme `EXE-F1` | **Non en l'état** (T3) |
| `EXE-F2b` | Comme `EXE-F1` | **Non en l'état** (T3) |
| `EXE-F3` | Comme `EXE-F1`, plus `phase` : `issue`, `equipe` | **Non en l'état** (T3) |

Bilan : 17 « oui », 6 « non », dont 5 se règlent par un champ ou une phrase. Un seul « non » suffit pour « à préciser ».

Noms employés par la liste des tests et absents de cette spécification : « ligne du milieu » (T1). Tous les autres noms de genres et de champs s'y lisent tels quels ; « passe tentée », « passe jugée », « séquence », « dernier défenseur » sont des définitions de la liste, écrites avec des champs qui existent.

**CONTRADICTIONS**

- **Avec le plan technique** : le champ `type` (P13) ; la visionneuse et les mesures ne lisent que le journal, alors que R22 et R34 font montrer à la visionneuse des choses qui n'y sont pas (T2, T6), et que les tests `EXE` demandent aux mesures de savoir qui est gardien (T3).
- **Dans cette spécification** : la notation des angles contre les exemples 1 et 2 (P1) ; `sans_suite` du tir (P4) ; R70 et R85 contre S35 (P7) ; R82 contre Q1 (P6) ; R73 contre R39 (P8) ; S18 et S19 contre les valeurs de départ (P12).
- **Avec la liste des tests** : aucune sur la définition du duel, de la possession ni de la durée de jeu effectif ; les trois sont reprises telles quelles. Quatre écarts de lecture, à porter à l'Équilibreur : (1) une passe est `recue` dès qu'un partenaire la touche, même s'il rate son contrôle (R60) : le « taux de passes réussies » de `ETA2` et de `SOU-C6b` compte donc ces passes ; (2) la « séquence » de `SOU-C6c` commence « à un événement `possession` ou `remise_en_jeu` » : sur une remise qui change la possession, les deux se suivent (R66, R67) et la séquence serait comptée deux fois ; (3) « joueur de champ » lu dans le fichier d'équipe (T3) ; (4) la liste dit que les tests `EXE` dépendent de la demande 3 : ils dépendent de T3 (T5).

**PÉRIMÈTRE (critère 4)**

- **Aucune règle ne lit un score, un seuil de test ou une statistique du match**, et aucune ne corrige le jeu vers une cible : relu règle par règle. R6 l'interdit en clair.
- **Une règle à regarder** : R4 `[Q6]`. La valeur `match.jeu_effectif_par_periode` est la seule dont le départ est pris dans une fourchette de la Recherche. Elle fixe une durée, pas un comportement, et la question est déjà posée à Raphaël.
- **Étapes 3 à 7** : aucune règle n'y entre sans être marquée. Les règles à la frontière sont marquées `[AV]` ou `[Q…]` : R18 (phase), R26 et R62 (hors-jeu), R27 (le démarquage par le rayon de liberté ressemble à un appel d'appui de l'étape 3), R77 à R79 (alignement, marquage, couverture), R82 (fautes), R65 à R67 (remises). **Une règle à la frontière n'est pas marquée** : R57, où un adversaire court intercepter dès l'étape 1, alors que la défense est l'étape 2. À signaler à l'auteur, sans la juger.

**VÉRIFICATION PAR RAPHAËL (critère 8)**

- Les 89 règles portent toutes un moyen de vérification. Aucune n'en est privée.
- **Moyens faibles** : R35, R49 et R51 ne renvoient qu'aux exemples, et ce qu'elles calculent (pression, note, facteur d'erreur) est caché ; le critère d'acceptation 7 cite pour l'exemple 1 « une situation dédiée » qui n'est pas dans le tableau des situations. R45 renvoie à S20, qui montre une conduite, pas une temporisation. R6 repose en partie sur une relecture du code. R22 et le calque de R34 demandent des données absentes du journal (T2, T6).
- **Critères d'acceptation** : le 4 dit « visible à l'œil » (la moitié testable est « les deux empreintes diffèrent ») ; le 7 parle de « positions visées », que la `trame` ne porte pas (elle porte les positions réelles) ; le 3 dépend de P12.

**AJOUTS AU MODÈLE DE DONNÉES**

`specs/modele-de-donnees.md` est créé. Il contient : les mots communs ; les trois repères ; le joueur (17 champs), l'équipe, la tactique (40 photos, 16 curseurs, 17 clés de consignes, 12 groupes non lus), les scénarios, l'entrée du match ; les 32 domaines de valeurs de réglage et leur compte (les valeurs restent ici, pour ne pas exister en deux endroits) ; l'en-tête, la `trame` et les 17 événements champ par champ ; les listes fermées ; le tableau des mots employés dans plusieurs sens ; les points ouverts.

**APRÈS LA REPRISE — 2026-12-10**

Tout ce qui précède décrit l'état d'avant la reprise unique de `design-tactique`. Relu cette fois : sa section finale, les Notations, les règles R1 à R90, le tableau des valeurs (recompté : 183, 32 domaines), le tableau des événements, les trois exemples, « Cas limites », les critères et les demandes à la Technique. Refaits à la main, et justes : les exemples 1 et 2 dans la nouvelle convention, et treize situations (S01 à S03, S09, S10, S12, S13, S16 à S19, S35, S42). **Je me suis arrêté là : les 29 autres mises en place sont lues, pas recalculées**, dont S14, S22 et S32, que l'auteur dit les moins sûres. La liste des tests n'a pas été relue. Le plan technique est toujours en version 0.3 : il ne porte aucune des demandes 12 à 17.

| Point | État | Réserve, ou ce qui manque |
|---|---|---|
| P1 | Levé | Une seule convention ; choix de construction, point 23 |
| P2 | Levé sous réserve | Au pas 0, le tireur est « le plus proche du centre » (R65) alors que personne n'est encore posé : distance mesurée sur quoi ? |
| P3 | Levé | — |
| P4 | Levé | — |
| P5 | Levé | — |
| P6 | Levé | — |
| P7 | Levé | — |
| P8 | Levé | Point 22 |
| P9 | Levé | — |
| P10 | Levé sous réserve | R18 écrit `phase` « à chaque ballon mort » ; l'ordre de fin de période de R66 n'en contient pas : une ligne ou aucune ? |
| P11 | Levé | — |
| P12 | Levé sous réserve | Coordonnées données pour les 42 ; 13 refaites ; le vocabulaire (« posté », « tirages imposés ») attend la demande 4 |
| P13 | Levé sous réserve | (a) à (e) levés. (f) : R26 déplace une cible sans porter de motif |
| P14 | Levé | — |
| P15 | Levé sous réserve | Dix lignes sur onze. R54 : à quel pas la ligne `tir` est écrite quand la trajectoire ne coupe jamais le plan du but |
| T1 | Levé sous réserve | R90 ; point 20 à valider par Raphaël |
| T2 | Levé sous réserve | Demande 12, absente du plan 0.3 |
| T3 | Levé sous réserve | Demande 13, absente du plan 0.3 |
| T4 | Levé | — |
| T5 | Levé sous réserve | `equipe` est écrit dans chaque événement ; la demande 3 (`trame`) est absente du plan 0.3 |
| T6 | Levé sous réserve | Demande 14, absente du plan 0.3 ; les noms des trois clés de `carte_de_valeur` ne sont pas donnés |

**VERDICT MIS À JOUR : à préciser, de peu.** Aucun point n'est « non levé ». Il reste quatre endroits où un développeur devinerait, chacun réglé par une phrase de l'auteur : P2, P10, P13 (f), P15 ; les deux premiers touchent chaque match. Les réserves T2, T3, T5 et T6 ne sont pas des manques de cette spécification : elles attendent le plan technique. Hors de mes points : le freinage ajouté à R8 (point 21) est une règle nouvelle, complète telle qu'elle est écrite, que je ne juge pas. `specs/modele-de-donnees.md` est à jour de la reprise.

**RELECTURE TECHNIQUE — 2026-12-10, RETOUCHE CIBLÉE : course du joueur et règles du placement**

Par `design-technique`, sur la mission `memoire/missions/2026-12-10-course-et-regles-du-placement.md`. Cette fois des règles sont retouchées, à la demande de Raphaël et du CTO ; chaque retouche est datée « 2026-12-10 » à l'endroit où elle se trouve. Le reste du fichier n'a pas été relu.

**VERDICT : codable pour la course du joueur, sous une condition : lancer d'abord le programme de calcul.** Je n'avais aucun outil pour exécuter un programme dans cette séance. `specs/moteur-de-match/calculs/course.py` est écrit, il reproduit l'ordre des opérations de `PhysiqueDuPas.cs`, mais **il n'a pas été lancé** : les valeurs attendues de S01, S10 et S32 ont été calculées à la main en suivant ses lignes. Commande : `python3 specs/moteur-de-match/calculs/course.py`. Elle doit finir par « RÉSULTAT : aucun écart » ; elle contrôle aussi qu'avec l'ancienne règle on retrouve les mesures de la Qualité (34 cm de dépassement au pas 60). En cas d'écart, le programme fait foi. *(Note du CEO, 2026-12-10 : le programme a été lancé par le CEO puis par la Qualité : « RÉSULTAT : aucun écart ». La condition est levée.)*

Les six points de la mission, et où ils sont écrits :

| Point | Ce qui est écrit | Où |
|---|---|---|
| 1. Accélération | Plus forte au démarrage, plus faible près de la vitesse maximale, baisse régulière entre les deux ; une valeur nouvelle, `deplacement.part_demarrage` | R8 (étape 3 de la règle) ; point 24 |
| 2. Freinage | Récrit en pas entiers : « vitesse d'approche » calculée par une boucle, sans racine ; pose exacte sur la cible ; arrêt net ; deux valeurs nouvelles, `deplacement.part_freinage` et `deplacement.vitesse_arret_net` | R7, R8 ; points 21 et 24 |
| 3. Valeurs recalculées pas par pas | S01 et ses variantes, S10, S32, S34 ; S03 « sommet lu sur les trames » ; convention « le premier pas joué est le pas 1 » | Tableau des situations ; mise en place de S01, S03, S10, S32, S34 ; R1 |
| 4. Les cinq curseurs « équipe en possession » | Lus à l'étape 3 dans les rôles `relance` et `attaque_placee`, jamais dans `defense` ; d'ici là non lus dans les trois rôles, quinze lignes dans la liste | « Données », sous le tableau des réglages lus ; R88 |
| 5. P10 et P14 | Tous deux fermés : R18 répond à P10, y compris la réserve sur la fin de période (aucune ligne `phase`) ; R88 répond à P14. Une précision de forme ajoutée à R18 : les bornes de la marge | R18 ; R88 |
| 6. Motif d'une cible imposée ; jeu effectif | Nouveau motif `impose` ; le jeu effectif compte les pas partis d'un ballon `tenu` ou `libre`, confirmé | R87 (liste des motifs) ; R4 |

**À PRÉCISER** (rien de bloquant pour la tâche de la Physique) :

- **R57, pour `design-tactique`.** La formule du temps d'accès suppose une accélération constante. Avec le profil de R8 elle n'est plus exacte : le joueur arrive jusqu'à un dixième de seconde plus tôt qu'il ne l'estime. À dire : la garde-t-on comme estimation du joueur ? S22 (« vers 11,5 mètres ») et S28 en dépendent et n'ont pas été recalculées.
- **R5, pour `design-tactique`.** Avec la numérotation de R1, les quatre lignes du coup d'envoi d'une période portent-elles le pas 0 (l'état de départ) ou le pas 1 (le premier pas joué) ? Le modèle de données dit « le pas 0 est le coup d'envoi » : je propose le pas 0 pour la première période.
- **R18, pour `design-tactique`.** La précision sur les bornes (« à 37 m ou plus », « à moins de 33 m ») est de mon fait, par cohérence avec la réponse à P10 ; S14 écrit « dépasse 37 mètres ». À confirmer d'un mot.
- **S32, S34.** Recalculées pour la poursuite seule, avec trois hypothèses écrites dans la mise en place de S32 ; les règles de l'étape 2 ne sont pas rejouées par le programme.
- **Horloge de jeu effectif, pour `tech-affichage-match`.** Vérifier que le compte affiché à la trame k s'arrête à la trame k − 1 (R4), pour qu'il tombe juste avec la somme des intervalles.

**CONTRADICTIONS :** aucune avec une spécification voisine. Dans ce fichier, les tableaux « Réponses à la relecture technique » et « Ce qui reste fragile » décrivent l'état d'avant la retouche (freinage du point 21, 183 valeurs) : ils sont laissés tels quels, comme historique.

**AJOUTS AU MODÈLE DE DONNÉES** (`specs/modele-de-donnees.md`, mis à jour) : trois valeurs dans le domaine `deplacement` (186 valeurs en tout) ; le motif `impose` ; l'état de ballon `absent` des situations sans ballon ; la numérotation des pas ; le rôle des cinq curseurs ; les points `[AV 21]` tranché et `[AV 24]` ouvert.

**RELECTURE TECHNIQUE — 2026-12-10, REPRISE AVANT LA TÂCHE 1.4c (décision du porteur, premier match complet)**

Par `design-technique`, d'après les relectures du CTO des tâches 1.4a et 1.4b et le code de `jeu/src/Match.Agents.Physique/`, lu et non lancé. Aucune règle n'est récrite : chaque ajout est un paragraphe « Précisions du 2026-12-10 » placé sous la règle, qui dit ce que fait le code accepté. Le reste du fichier n'a pas été relu.

**VERDICT : codable pour la tâche 1.4c, avec deux points à faire confirmer** (R37 sur une touche ; l'attente de `controle.delai`).

**Rien n'a été lancé.** Je n'avais aucun outil pour exécuter un programme. Deux commandes à lancer par le CEO :
- `python3 specs/moteur-de-match/calculs/hors_jeu.py` (nouveau) : doit afficher le contrôle « 0,30 m, sept pas » CONFORME, un tableau, puis « RÉSULTAT : aucun écart ». Il porte les nombres du point 25, calculés à la main.
- `python3 specs/moteur-de-match/calculs/tir.py` (deux valeurs attendues retouchées) : doit finir par « RÉSULTAT : aucun écart », sans aucune ligne « ARRONDI DE LA SPÉCIFICATION ».

| Sujet | Ce qui est écrit | Où |
|---|---|---|
| Point d'accès gardé ; ce qui est refait à chaque pas ; pendant un tir | Le joueur parti couper une passe va jusqu'au bout | R57 |
| Qui écrit les motifs et déclenche les gestes | Tableau Décision / Physique ; quatre contradictions restantes | R87 ; rappels en R58, R66, R69 |
| Choix acceptés en 1.4a | Délais bornes comprises (R58) ; hors-jeu sans tirage et ordre des lignes (R62) ; allure du joueur repoussé (R66) ; touche sans dernier joueur (R63) ; direction du contrôle raté (R59) ; contacts après l'opération 4 (R1) ; S23 : entre 3 et 12 sur 20 | Sous chaque règle ; tableau et mise en place de S23 |
| Choix acceptés en 1.4b | Rebond d'un contre toujours tiré (R55) ; gardien et `controle.delai_passeur` (R70) ; portée 2,6245 et hauteur 2,4484 (exemple 2) ; journal non trié par pas | Sous chaque règle ; « Sortie : les événements du journal » |
| Marge de la limite de hors-jeu | Définie sans ambiguïté, mais sans effet pour un joueur placé entre L − marge et L ; proposition : nouvelle écriture et 1,0 m | R26, R62 ; point 25 |
| Avis de Raphaël à l'œil | `remise.allure` proposée à 0,6 ; variation selon le score et le moment en question ouverte ; tirs « un peu plus puissants » notés | R50 ; points 26, 27, 28 |

**À PRÉCISER**
- **R37, pour `design-tactique`.** Le test « partenaire en position de hors-jeu » doit être celui de R62, sur le même état ; et il ne devrait écarter personne sur une touche ou un six mètres. Proposition écrite sous R62.
- **R31, pour `tech-architecte`.** Qui fait temporiser le porteur pendant `controle.delai` : la Physique ne le fait pas. Proposition écrite sous R87.
- **S24, S25, S26.** Leur suite (la passe après la remise) attend la tâche 1.4c ; leurs valeurs attendues après la remise ne sont pas calculées.

**CONTRADICTIONS**
- **Dans ce fichier** : R87 (« motifs écrits par la décision ») et R1, opération 1, contre le code, pour six motifs et deux gestes : signalé sous R87, phrase d'origine laissée. R75 et R76 (étape 2) supposent que la Décision sait qui R57 envoie au ballon, alors que R57 est calculée après elle.
- **Avec le plan technique** : contacts « tous deux en mouvement pendant le pas » (plan) contre « positions après l'opération 4 » (R1, code) ; le journal non trié par pas n'est pas au plan. Pour `tech-architecte`.
- **Avec R6** : la demande de Raphaël sur le temps de remise selon le score (point 27).

**AJOUTS AU MODÈLE DE DONNÉES** : aucun fait ici (consigne : n'écrire que dans ce fichier et dans `calculs/`). À reporter dans `specs/modele-de-donnees.md` : l'ordre des lignes du journal ; qui écrit chaque motif ; `equipe_remise` vide sur une touche sans dernier joueur.

---

**RELECTURE TECHNIQUE — 2026-12-11, mission « ballon naturel »**

Par `design-technique`, d'après `memoire/missions/2026-12-11-ballon-naturel.md` (avis de Raphaël sur le premier match complet, et son ajout sur l'engagement) et `recherche/statistiques/02-physique-du-ballon.md`. Seules les règles du tableau ont été retouchées ; le reste du fichier n'a pas été relu.

**VERDICT : codable, valeurs attendues provisoires.** Les règles disent ce que le code doit faire, sans rien laisser à deviner. Les nombres attendus des situations, eux, sont des estimations à la main.

**Rien n'a été lancé.** Je n'avais aucun outil pour exécuter un programme (leçon de la tâche 1.2a). À lancer par le CEO, depuis la racine du dépôt : `python3 specs/moteur-de-match/calculs/ballon.py`. Il doit afficher « RÉSULTAT : aucun écart » (il retrouve l'ancienne règle mesurée sur le moteur, et la nouvelle tient les repères réels à 2 m près), puis le bloc « VALEURS À REPORTER », à recopier dans la section « Ballon naturel : situations revues ».

| Sujet | Ce qui est écrit | Où |
|---|---|---|
| Ralentissement du ballon qui roule | Il grandit avec la vitesse : part fixe + part par m/s + air. `ballon.frottement` retiré, trois valeurs ajoutées. Plus de formule d'ensemble : tout se rejoue pas par pas | R12 ; point 30 |
| Vitesse de frappe d'une passe au sol | Recherche par moitiés, trente tours, sans tirage ; `passe.vitesse_arrivee` proposée à 9 | R52 ; point 31 |
| Ballon sorti | Mort au franchissement, comme avant ; il continue jusqu'à s'arrêter, au plus jusqu'à une limite à 6 m ; un ballon mort ne touche personne | R63, R91, R11 ; point 32 |
| But | Le ballon finit au fond du filet, profond de 2 m | R64, R92 ; point 32 |
| Plus de téléportation | Le tireur va chercher le ballon, le porte et le pose ; après un but, le gardien le renvoie au sol vers le centre ; nouvelle condition de la remise | R66, R67, R93, R94, R9 ; point 33 |
| Engagement | Joué seulement quand chacun est dans sa moitié et l'adversaire hors du rond central ; replacement au trot ; 12 à 18 s | R95, R5, R50 ; point 34 |
| Mi-temps, abords du terrain | Le moteur ne change pas ; la visionneuse montre un panneau et dessine les abords | R96 ; point 35 |
| Situations | Dix changent, listées avec l'avant et l'après | « Ballon naturel : situations revues » |

**À PRÉCISER**
- **S22, pour `design-tactique`.** Si le programme confirme que B6 n'a plus de point d'accès, sa position de départ est à choisir parmi celles que le programme chiffre.
- **R96, pour `tech-architecte`.** Où la visionneuse lit `hors_terrain.marge` et `hors_terrain.profondeur_filet` (réglages écrits au journal, ou en-tête).
- **R66, pour `tech-moteur-ia`.** La Décision doit connaître le lieu de la remise en attente : elle ne peut plus le lire dans la position du ballon.

**CONTRADICTIONS**
- **Dans ce fichier** : le tableau des situations et la « Mise en place détaillée » gardent leurs anciens nombres pour dix situations ; la section « Ballon naturel : situations revues » fait foi. Le tableau des valeurs portait `remise.allure` à 0,3 alors que le fichier de réglages porte 0,6 : corrigé.
- **Avec `calculs/course.py`** : son contrôle de S03 (« arrêt à 45,20 m ») décrit l'ancien roulement ; il reste vrai pour l'ancienne règle, `ballon.py` prend le relais.
- **Avec le code et ses tests** : tout test qui attend 48 m dans S02, un ballon `mort` immobile, ou une remise jouée dès que le tireur touche le ballon, deviendra rouge. C'est attendu.

**AJOUTS AU MODÈLE DE DONNÉES** : faits dans `specs/modele-de-donnees.md` (ballon rapporté, limite, filet ; état interne du ballon mort ; six réglages).

---

**RELECTURE TECHNIQUE — 2026-12-11, reprises de spécification (après 1.4c et le ballon naturel)**

Par `design-technique`, d'après les relectures du CTO (`memoire/seances/2026-12-10-etape-1-tache-1-4c1/chef-cto.md`, `memoire/seances/2026-12-11-etape-1-tache-1-4c2/chef-cto.md`, `memoire/seances/2026-12-11-ballon-naturel/chef-cto.md`) et la décision de Raphaël du 2026-12-11 sur la relance longue (`memoire/questions-tranchees.md`). **Aucune de ces reprises ne change le code : le code fait foi, c'est le texte qui s'aligne.** Rien n'a été lancé ni recalculé par moi : les nombres « mesurés » sont ceux des relectures du CTO et de la consigne du CEO.

**VERDICT : codable (déjà codé) ; texte aligné sur le code.**

| Sujet | Ce qui est écrit | Où |
|---|---|---|
| S14, relance `longue` | Le gardien vise l'arrière latéral ou le milieu axial démarqué, jamais un défenseur central ; mesuré : 94 fois le latéral, 106 fois l'axial sur 200 graines. L'ancien calcul comptait la ligne vers l'axial fermée : il est faux | Tableau des situations, S14 ; mise en place détaillée, S14 ; « Jeu long » dans les informations pour l'Équilibreur |
| Joueur à cible imposée qui porte le ballon | Seul son déplacement est imposé : il choisit son geste | Conventions communes des situations, « Cible imposée » |
| Ballon qui bute contre la limite | Il s'arrête au point où sa course du pas touche la limite, et non « chaque coordonnée ramenée » | R91, « La limite » |
| Engagement | S27 : coup d'envoi 11,5 s après le but (annoncé 11,0 ; écart expliqué le 2026-12-11 sous R95, point 4 : 11,5 est la valeur juste) ; match de graine 42 : 13,2 s en moyenne, de 11,1 à 22,6 | R95, point 4 ; « Ballon naturel : situations revues » |
| Renvoi du gardien après un but | Constaté : le ballon renvoyé roule 17 m après le centre. Accepté par le CTO, sans effet sur le jeu ; **à montrer à Raphaël** | R94 |
| `gardien_provisoire.vitesse` | **Réglé le 2026-12-11 (tâche 2.1b)** : le code la lit, avec `gardien_provisoire.acceleration`, pour tous les déplacements du gardien provisoire. Cette ligne signalait un écart : il n'existe plus | R68 ; tableau des valeurs |
| `carte_de_valeur` dans l'en-tête d'un match | **Oui** (ma décision, laissée par le CTO) : voir la demande 14 | Demande 14 |

**À PRÉCISER**
- **S14, pour `design-tactique` et la Qualité.** Les notes chiffrées de la variante `longue` ne sont pas recalculées (il faut un programme, leçon de la tâche 1.2a) : seul le résultat mesuré est écrit. La position du milieu axial après son démarquage (R27 pendant `phase_arretee`) est à lire dans le journal.
- **R95, pour l'Équilibreur.** Le plus long engagement du match 42 (22,6 s) dépasse les « 12 à 18 secondes » annoncés : information, aucun seuil n'en dépend.
- **`gardien_provisoire.vitesse`, pour la Technique.** Le CTO n'a pas vérifié qu'elle figure dans `reglages_moteur_non_lus`. **Réglé le 2026-12-11 (tâche 2.1b, contrôle du CEO)** : l'en-tête de `s08` liste 49 noms, aucun ne commence par `gardien_provisoire`.

**CONTRADICTIONS**
- **Avec `specs/equilibrage/seuils.md`** : sa section « ordre de grandeur » (159 à 174 tirs) date d'avant le ballon naturel ; elle est marquée dépassée (match 42 : 130 tirs).
- **Dans ce fichier** : la note du 2026-12-11 « ballon naturel » annonce encore « 12 à 18 s » dans son tableau ; R95 fait foi.

**AJOUTS AU MODÈLE DE DONNÉES** : `carte_de_valeur` (clés `max`, `portee`, `plancher` ; présente dans l'en-tête d'un match comme d'une situation).

**Fin des notes de relecture. La spécification commence ci-dessous. La première relecture et la note « après la reprise » n'y ont retouché aucune règle ; la retouche ciblée du 2026-12-10 a retouché celles que liste son tableau ; la reprise avant 1.4c n'a fait qu'ajouter des précisions datées.**

---

SOURCE : doc de conception, Version indépendant.
- Chapitre 7 : « Boucle de simulation », « Détection de la phase », « Ballon », « Placement sans ballon », « Décision du porteur », « Exécution », « Duels et défense », « Arbitre et aléas » (fautes, hors-jeu), « Ordre de construction du moteur » (étapes 1 et 2).
- Chapitre 6 : « Structures : quarante photos de l'équipe », « Rôles », « Consignes collectives par phase ».
- Chapitre 3 : « Ce que la tactique exige du joueur » (noms des attributs).
- Décision de Raphaël du 2026-12-10 : gardien provisoire, buts hors des cibles.
- Contrat : `technique/plan-technique.md`, version 0.3 (entrée du match, liste d'actions, journal).

CE QUE LE JOUEUR CHERCHE À FAIRE : à ce stade, « le joueur » est Raphaël, qui juge un prototype. Il veut changer un réglage tactique dans un fichier, relancer le même match, et voir sur le terrain en pastilles, puis dans le tableau, que l'équipe se place, passe, tire et défend autrement.

**À lire avant les règles.**

- Cette spécification est une proposition. Rien n'est codé. **Les commandes `./simu` citées n'existent pas encore** : elles sont prévues par le plan technique et seront confirmées à la livraison du socle.
- **Le gardien de cette spécification est provisoire.** Il tient la cage par des règles géométriques simples, les mêmes pour les deux équipes. Il sera remplacé à l'étape 7 par le vrai gardien du chapitre 7. Les buts existent comme événements ; ils ne sont la cible d'aucun test.
- Chaque règle porte son étape, `[É1]` ou `[É2]`, et son moyen de vérification, `(V : …)` : une situation de test (S01 à S42, tableau à la fin des règles, puis mise en place détaillée), une commande, ou ce qu'on doit voir dans la visionneuse.
- Une règle marquée `[Q1]` à `[Q7]` dépend d'une des sept questions de la section « À VALIDER PAR RAPHAËL ». Elle suit ma proposition, et tombe ou change si Raphaël choisit l'autre option. Une règle marquée `[AV]` dépend d'un autre point à valider.
- Aucune règle ne lit un score, une statistique ou un seuil de test, et aucune ne corrige le jeu vers une cible. Les repères de la Recherche servent à juger le moteur après coup.
- Tous les nombres des règles sont des valeurs nommées (`domaine.nom`), listées dans « Données ». Ce sont des valeurs de départ, à régler par l'Équilibreur. Ce ne sont ni des seuils de test ni des faits du football.

## Règles

### Notations

- **Repère d'équipe.** Les règles sont écrites du point de vue d'une équipe : `u` est la distance à sa propre ligne de but, de 0 à 105 mètres ; `v` est la position en largeur, de −34 à +34 mètres, positive à droite quand on regarde le but adverse. Le journal, lui, est écrit dans le repère du terrain fixé par le plan technique (origine au centre) ; le sens d'attaque de chaque équipe y figure.
- **Convention de repère (réponse à P1).** Le doc ne la fixe pas : c'est un choix de construction, noté comme tel, et il n'a pas été fait pour sauver l'issue d'un exemple (l'exemple 2 a dû changer de tirage).
  - *Repère du terrain.* Vu de dessus, x vers la droite, y vers le haut : c'est un repère direct.
  - *De v à y.* Pour une équipe de `sens` +1 (elle attaque vers les x croissants) : u = 52,5 + x et v = −y. Pour une équipe de `sens` −1 : u = 52,5 − x et v = +y. En une formule : u = 52,5 + `sens` × x ; v = −`sens` × y ; et dans l'autre sens x = `sens` × (u − 52,5) ; y = −`sens` × v.
  - *Angles.* Un angle positif tourne dans le sens inverse des aiguilles d'une montre dans le repère du terrain. Pour un joueur, quelle que soit son équipe et quelle que soit la période, c'est **vers sa gauche** : vers les v décroissants quand il regarde le but adverse. Dans le repère d'équipe, tourner une direction (du, dv) d'un angle a donne (du × cos a + dv × sin a ; −du × sin a + dv × cos a). Un tirage z1 positif envoie donc le ballon à gauche de la direction voulue, un tirage négatif à droite.
  - *Tir.* Dans `vise_but` et `franchit`, y est le y du repère du terrain au passage de la ligne de but (le centre du but est en y = 0) ; h est la hauteur. Pour le tireur, sa largeur v sur la ligne vaut −`sens` × y. « Le poteau de droite » est celui qui est à droite du tireur quand il regarde le but : v = +3,66 dans son repère d'équipe, donc y = −`sens` × 3,66 dans le journal.
  - *Direction du but adverse.* Partout dans les règles, c'est la direction qui va du point considéré au centre du but adverse (u = 105, v = 0), pas l'axe u.
  - Les exemples et les situations sont écrits en (u ; v) dans le repère de l'équipe A, avec `sens` +1 pour A : on a donc x = u − 52,5 et y = −v.
- **Niveau d'un attribut.** `n(attribut)` = valeur de l'attribut divisée par 100, donc entre 0 et 1.
- **Cran d'un curseur ou d'une consigne.** Un curseur a cinq crans, de 1 à 5 ; 3 est neutre. `s(curseur)` = (cran − 3) / 2, donc −1 ; −0,5 ; 0 ; +0,5 ; +1.
- **Borner.** `borner(x, a, b)` vaut x ramené entre a et b. `borner01(x)` = `borner(x, 0, 1)`. `bornerP(x)` = `borner(x, bornes.probabilite_min, bornes.probabilite_max)`.
- **Distance à un segment.** `dseg(J, [A, B])` est la distance du point J au point le plus proche du segment qui va de A à B.
- **Valeur d'un lieu.** `V(P)` est la valeur du point P pour l'équipe qui attaque (règle R34) ; `Vadv(P)` est la valeur du même point pour l'équipe adverse.
- **Tirages.** `U` est un tirage uniforme entre 0 et 1. `z` est un tirage de loi normale centrée réduite, coupé à −3 et +3 **par plafonnement** : un seul tirage par z, ramené à −3 ou à +3 s'il dépasse, pour que le nombre de tirages ne dépende jamais des valeurs tirées. Cette coupure à 3 est une constante fixe du Noyau, pas une valeur de réglage. Les deux viennent du générateur du Noyau.
- **Angles d'erreur.** Ils suivent la convention de repère ci-dessus : positif, vers la gauche du joueur.
- **Égalités.** Quand deux joueurs de la même équipe sont à égalité, le plus petit numéro l'emporte. Quand deux joueurs d'équipes différentes sont à égalité stricte, un tirage U du flux `physique` les départage (moins de 0,5 : équipe A).
- **Joueur de champ** : tout joueur sauf le gardien. Le gardien d'une équipe est le joueur dont le champ `gardien` vaut « oui » ; son numéro est écrit dans l'en-tête du journal (demande 13 à la Technique).

### A. Boucle, temps et hasard

R1. [É1] Le match avance par pas d'un dixième de seconde. À chaque pas : les vingt-deux joueurs décident sur le même état du terrain ; la physique applique leurs intentions ; les événements sont écrits. (V : en-tête du journal de `./simu match --graine 42`, on lit `pas_par_seconde` : 10.)

Ordre des opérations dans un pas (réponse à P3). « L'état du pas » est celui de la fin du pas précédent.
1. Décision : les vingt-deux joueurs décident sur l'état du pas (cible, allure, motif, geste).
2. Duels au sol : les gestes `TACLER` et `DRIBBLER` sont résolus sur l'état du pas (R81 à R84).
3. Frappes : le porteur qui a encore le ballon exécute `PASSER`, `TIRER`, `CENTRER` ou `DEGAGER`. Le ballon devient libre ; il part de la position du porteur dans l'état du pas, avec sa vitesse de départ.
4. Déplacement des joueurs (R8). Un ballon `tenu` prend la nouvelle position de son porteur.
5. Déplacement du ballon libre, d'un segment (R12 à R14). Un ballon frappé à ce pas parcourt son premier segment à ce pas.
6. Contacts, cherchés le long de ce segment, avec les positions des joueurs après l'opération 4 : contrôle (R58), tir contré (R55), prise du gardien provisoire (R70), duel aérien (R85). Le premier contact rencontré le long du segment a lieu, les suivants non. Si deux contacts ont lieu au même point, la prise du gardien provisoire passe avant les autres (réponse à P7). *(Confirmé le 2026-12-10, reprise avant 1.4c : le code de 1.4a et 1.4b suit ce texte, joueurs à leur place d'après l'opération 4, y compris pour le contre d'un tir. Le plan technique écrit « tous deux en mouvement pendant le pas » : c'est ce texte-ci qui a été retenu par le CTO ; la phrase du plan est à corriger par `tech-architecte`.)*
7. Sorties, buts, hors-jeu, fin de période (R4, R62 à R64).
8. Écriture des événements du pas.

Numérotation des pas (convention fixée par le code, relecture de la tâche 1.1 ; écrite ici à la retouche du 2026-12-10). **Le pas 0 est l'état de départ : rien n'y est joué. Le premier pas joué est le pas 1, et il décide sur l'état du pas 0.** La trame du pas k montre l'état à la fin du pas k ; la trame du pas 0 montre la mise en place. Toutes les valeurs attendues des situations se lisent ainsi : « au pas 18 » veut dire « dans la trame du pas 18, après dix-huit pas joués ». Dans la mise en place des situations, « au pas 0 » veut dire « dans l'état de départ » : un geste « forcé au pas 0 » est donc exécuté au pas 1, sur l'état du pas 0. (V : `./simu situation S02 --graine 1`, le ballon lancé à 12 m/s est encore à son point de départ dans la trame du pas 0 et il est arrêté dans celle du pas 80.)

R2. [É1] Même graine, mêmes équipes, mêmes tactiques, mêmes réglages : même journal et même empreinte. (V : `./simu match --graine 42` lancé deux fois affiche la même ligne « Empreinte ».)

R3. [É1] Trois flux de hasard, tirés de la graine : `decision` (bruit des notes, R48), `physique` (erreurs d'exécution, contrôles, duels, rebonds), `arbitre` (fautes, R82). Dans un même pas, les tirages se font dans l'ordre : équipe A puis équipe B, numéros croissants. (V : `./simu verifier`, test « flux séparés ».)

R4. [É1] [Q6] Un match a deux périodes. Une période se termine au pas où le temps de ballon en jeu de cette période atteint `match.jeu_effectif_par_periode`. Le temps passé ballon mort (R66) ne compte pas. Précision du 2026-12-10 (confirmation demandée par le CTO) : un pas joué compte dans le ballon en jeu quand l'état du ballon sur lequel il a décidé, celui de la trame précédente, est `tenu` ou `libre` ; il ne compte pas quand cet état est `mort`, ni quand la situation de test n'a pas de ballon (état `absent`, S01). L'horloge de jeu effectif affichée à la trame du pas k est donc le nombre de trames, du pas 0 au pas k − 1, dont l'état est `tenu` ou `libre` : c'est le même nombre que la somme des intervalles de la vérification ci-après. (V : S24, et dans tout match complet : la somme des intervalles entre un événement `remise_en_jeu` et le `ballon_mort` suivant vaut deux fois `match.jeu_effectif_par_periode`.)

R5. [É1] Les équipes changent de côté à la mi-temps. L'équipe A donne le coup d'envoi de la première période, l'équipe B celui de la seconde. Un événement `debut_de_periode` écrit le sens d'attaque de chaque équipe. (V : `./simu rejouer --graine 42`, les ronds attaquent à droite en première période, à gauche en seconde.)

Mise en place d'une période (réponse à P2). Au pas 0, et au premier pas de la seconde période, les vingt-deux joueurs sont **posés d'office**, à l'arrêt, sur leur cible de coup d'envoi : pour les joueurs de champ, la cible de R66 (position visée calculée avec le ballon au centre du terrain, ramenée dans leur camp, repoussée à `remise.distance_adverse` du ballon pour l'équipe qui ne donne pas le coup d'envoi) ; pour le tireur (R65), le centre du terrain ; pour chaque gardien provisoire, sa cible de R68. Comme personne n'est encore posé, « le plus proche du centre » (R65) se mesure ici sur ces cibles et non sur des positions : le tireur est le joueur de champ de l'équipe qui engage dont la cible de R66 est la plus proche du centre du terrain (à égalité, le plus petit numéro, Notations), et c'est lui qui est posé au centre. Personne ne court pour s'y rendre. Le délai `remise.delai` **ne s'applique pas** au coup d'envoi d'une période : `debut_de_periode`, `possession` (issue `remise`), `phase` et `remise_en_jeu` sont écrits au même pas, le premier de la période. Après un but, au contraire, le coup d'envoi suit R66 et R67 : les joueurs y vont en courant et le délai s'applique. Entre les deux périodes, aucun pas n'est joué : la seconde commence au pas qui suit la fin de la première. (V : `./simu rejouer --graine 42`, au pas 0 chaque pastille est dans son camp et immobile, et la première ligne `passe` porte `remise` : `coup_d_envoi`.)

Précisions du 2026-12-11 (ballon naturel). (a) À la mise en place d'une période, l'équipe qui ne donne pas le coup d'envoi est repoussée à `engagement.rayon_rond` du centre, et non plus à `remise.distance_adverse` (R95). (b) **La mi-temps reste un saut pour le moteur** : aucun pas n'est joué entre les deux périodes, et rien ne change dans le journal. C'est la visionneuse qui ne doit plus montrer ce saut : elle affiche une pause « Mi-temps » (R96).

R6. [É1] Aucune décision d'un joueur ne lit le score, le temps restant ni une statistique du match en cours. (V : **aucun moyen que Raphaël puisse constater à ce stade.** La règle interdit une lecture : quand elle est respectée, rien ne s'écrit dans le journal, et les notes de décision sont cachées ; S27 ne prouve donc rien pour elle. D'ici là, elle se contrôle par une relecture du code par la Qualité. Un moyen constatable demanderait à la Technique de pouvoir rejouer une même situation avec un score de départ différent et d'afficher que les deux journaux sont identiques : cette demande n'est pas dans la liste des dix-sept, elle est signalée au chef et non ajoutée ici.)

### B. Déplacement des joueurs

R7. [É1] [AV] Vitesse maximale d'un joueur : `deplacement.vitesse_plancher` + n(vitesse) × `deplacement.vitesse_etendue`. Accélération maximale : `deplacement.acceleration_plancher` + n(acceleration) × `deplacement.acceleration_etendue`. Freinage maximal (ajouté le 2026-12-10, point 24) : accélération maximale × `deplacement.part_freinage`. (V : S01.)

R8. [É1] [AV, point 24, pour le profil et ses trois valeurs] **Récrite le 2026-12-10** par `design-technique`, après que Raphaël a regardé S01 : il veut une course « un tout petit peu plus soudaine » au démarrage et à l'arrêt, et il a répondu « Oui, arrêt net sur la cible ». L'ancien texte et son freinage (racine(2 × accélération × distance), une formule de temps continu qui faisait dépasser la cible de 34 cm) sont remplacés par ce qui suit. Le programme `specs/moteur-de-match/calculs/course.py` suit ce texte ligne à ligne ; en cas de doute sur l'ordre d'un calcul, c'est lui qu'on lit.

À chaque pas, un joueur a une cible, une allure entre 0 et 1 et un motif. La Physique calcule, dans cet ordre :

1. **Ses limites.** m = sa vitesse maximale, a = son accélération maximale, f = son freinage maximal (R7). b = f × 0,1 s : ce que sa vitesse peut perdre en un pas. s = le plus grand de `deplacement.vitesse_arret_net` et de b : la vitesse à laquelle, ou en dessous de laquelle, il s'arrête en un seul pas. w = sa vitesse actuelle (la longueur de son vecteur vitesse).
2. **Sa vitesse voulue.** Elle pointe vers la cible. Sa grandeur est la « vitesse d'approche » (ci-dessous), calculée avec d, sa distance à la cible, et le plafond allure × m. Elle est nulle si l'allure est nulle, si d = 0 ou si le déplacement a été refusé.
3. **Son changement de vitesse.** Soit E l'écart entre la vitesse voulue et la vitesse actuelle (un vecteur).
   - *Arrêt net.* Si w ≤ s × (1 + 10⁻⁹) et si la grandeur de la vitesse voulue est au plus w, le joueur prend sa vitesse voulue d'un coup : il s'arrête, ou finit son dernier pas.
   - *Sinon*, la longueur de E est limitée. Si E s'oppose à la vitesse actuelle (leur produit scalaire est négatif : le joueur ralentit ou tourne), la limite est b. Sinon (il accélère, ou il part de l'arrêt), la limite est a × (1 + `deplacement.part_demarrage` × (1 − 2 × w / m)) × 0,1 s, le rapport w / m étant ramené à 1 s'il le dépasse. Si la longueur de E est au plus limite × (1 + 10⁻⁹), le joueur prend sa vitesse voulue ; sinon sa vitesse change de « limite », dans la direction de E.
4. **Sa position.** Si le joueur vient de prendre sa vitesse voulue et que celle-ci était une vitesse « d'arrivée » (ci-dessous), il est posé exactement sur sa cible. Sinon sa position avance de vitesse × 0,1 s. Puis R9.

**Vitesse d'approche.** C'est la plus grande vitesse, au plus égale au plafond, telle qu'en avançant à cette vitesse pendant ce pas, puis en freinant au plus fort (b de moins à chaque pas, et arrêt en un pas dès que la vitesse est à s ou moins), le joueur s'arrête sans avoir parcouru plus que d. Elle se calcule sans racine, par une petite boucle. On part de bas = 0 et n = 0, et on répète :
- haut = s + n × b ; candidat = (d / 0,1 + b × n × (n + 1) / 2) / (n + 1) ;
- si candidat ≤ haut : la vitesse d'approche est le plus grand de candidat et de bas, ramenée au plafond si elle le dépasse, et la boucle s'arrête ;
- sinon, si haut ≥ plafond : la vitesse d'approche est le plafond, et la boucle s'arrête ;
- sinon bas = haut, n = n + 1, et on recommence.

La vitesse est « d'arrivée » quand la boucle s'arrête à n = 0 sans que le plafond joue : elle vaut alors d / 0,1 s, et le joueur atteint sa cible à ce pas. Si b est nul (accélération nulle), la vitesse d'approche est nulle : le joueur ne part pas.

**Course sans freinage** (R57, course au ballon) : la vitesse voulue est le plus petit de plafond et de d / 0,1 s ; elle est « d'arrivée » dans le second cas. Le joueur arrive lancé. Tout le reste de la règle s'applique. Depuis le 2026-12-11, elle ne sert plus que pour un ballon au sol : vers le point de chute d'un ballon en l'air, le joueur freine (précision sous R57). Variante proposée le 2026-12-11, validée par Raphaël le 2026-12-11 : elle resservirait pour un ballon en l'air quand le joueur estime arriver après lui (sous R57). **Variante 2.1e (2026-12-12, sous R57)** : vers un ballon au sol en mouvement, elle ne sert plus que si le joueur a choisi d'attaquer ; vers un ballon à l'arrêt ou un point d'arrêt, le joueur freine. Le « temps lancé » de cette variante rejoue ce pas, avec ou sans freinage, sur une copie du joueur.

**Ce que cela donne.**
- *Démarrage plus vif, fin d'accélération plus douce.* À l'arrêt, le joueur accélère de a × (1 + `deplacement.part_demarrage`) ; à sa vitesse maximale, de a × (1 − `deplacement.part_demarrage`) ; entre les deux, la baisse est régulière. Avec la valeur de départ 0,25 et les attributs à 50 : 5 m/s² au démarrage, 3 m/s² à pleine vitesse, au lieu de 4 m/s² tout du long. La moyenne n'a pas changé : la vitesse maximale est atteinte au même pas qu'avant (le pas 18 dans S01), mais le joueur a pris 48 cm d'avance. Avec `deplacement.part_demarrage` à 0, on retrouve l'accélération constante d'avant.
- *Freinage plus court, arrêt net.* Le joueur freine de f, une fois et demie son accélération avec la valeur de départ (6 m/s² à 50), et sa dernière vitesse avant l'arrêt est comprise entre s − b et s (entre 0,6 et 1,2 m/s à 50) au lieu de finir par des pas de plus en plus petits.
- *Garantie, cible fixe.* Tant que le joueur peut encore s'arrêter (c'est toujours le cas s'il est parti de l'arrêt ou s'il visait déjà cette cible), il ne dépasse jamais sa cible, il est posé exactement dessus, et il n'en repart pas : au pas suivant d = 0, sa vitesse voulue est nulle, w ≤ s, il s'arrête net. Le programme le contrôle sur S01 (posé au pas 55), sa variante `vitesse` 90 (pas 51) et un départ lancé à 7 m/s avec une cible à 12 m (pas 22) : voir la mise en place de S01, et l'avertissement qui s'y trouve sur l'état de ces valeurs.
- *Le petit pas final.* Quand la distance ne tombe pas juste (une course longue sur dix environ, plus souvent pour une course courte), le joueur fait un dernier pas plus court que les autres, de moins de 6 cm à 50, pour se poser exactement. La variante `vitesse` 90 de S01 le montre.
- *Cas limite : cible trop proche.* Si la cible change et se trouve trop près pour qu'il s'arrête (lancé à 7 m/s, cible à 3 m), le joueur freine au plus fort, dépasse (de 0,74 m dans cet exemple), fait demi-tour et se pose (au pas 18). C'est voulu : un joueur lancé ne s'arrête pas sur place.
- *Cible qui bouge.* La garantie ne vaut que pour une cible fixe. Un joueur qui suit une cible mobile (cadrage, R76) règle sa vitesse sur elle sans jamais « se poser ».
- *Autres joueurs.* Le gardien provisoire suit la même règle avec `gardien_provisoire.vitesse` et `gardien_provisoire.acceleration` (R68). En conduite, m est la vitesse maximale déjà multipliée par `conduite.part_vitesse` (R61).
- *Constantes.* 0,1 s est la durée du pas ; 10⁻⁹ est une marge de calcul, pour qu'une égalité ne dépende pas du dernier chiffre d'un nombre à virgule : ni l'une ni l'autre n'est une valeur de réglage.
- *Réglages impossibles, refusés avant le match* (comme les autres valeurs de la Physique) : `deplacement.part_demarrage` hors de l'intervalle de 0 inclus à 1 exclu ; `deplacement.part_freinage` nul ou négatif ; `deplacement.vitesse_arret_net` négatif.

(V : `./simu situation S01 --graine 1` : la pastille part plus vite, arrive sur sa cible au pas 55 et n'en bouge plus, sans jamais la dépasser ; et `python3 specs/moteur-de-match/calculs/course.py`, qui doit finir par « RÉSULTAT : aucun écart ».)

Freinage, point 21 : **remplacé le 2026-12-10.** Le freinage ajouté à la reprise (vitesse voulue plafonnée à racine(2 × accélération maximale × distance à la cible)) est retiré : appliqué à la lettre par pas de 0,1 s, il faisait dépasser la cible de 34 cm dans S01, revenir, et ne s'immobiliser qu'au pas 69 (mesuré sur le moteur par la Technique et par la Qualité). Raphaël a décidé : arrêt net sur la cible. Le freinage est maintenant la « vitesse d'approche » de R8, calculée en pas entiers. Il ne s'applique toujours pas à une course au ballon (R57). Conséquence pour R57, signalée à `design-tactique` sans y toucher : sa formule de temps d'accès suppose une accélération constante ; avec le nouveau profil, elle reste juste à un dixième de seconde près (le joueur arrive un peu plus tôt qu'il ne l'estime), elle n'est plus exacte.

R9. [É1] Les joueurs ne se heurtent pas entre eux et ne sortent pas du terrain : une position hors des limites est ramenée sur la ligne. (V : S01 avec une cible hors du terrain.)

Exception du 2026-12-11 (ballon naturel) : le joueur qui va chercher un ballon mort (le tireur de R93, le gardien de R94), tant qu'il porte le motif `remise`, peut sortir du terrain. Sa position est alors ramenée sur la limite de R91 (le terrain agrandi de `hors_terrain.marge` de chaque côté) et non sur la ligne. (V : S24, la pastille du tireur franchit la ligne de touche pour aller prendre le ballon.)

R10. [É1] La physique calcule une position par pas, pas davantage. Entre deux pas, la visionneuse relie les positions en ligne droite ; elle ne simule rien. Les contacts entre le ballon et un joueur se calculent sur le segment parcouru par le ballon pendant le pas, pas sur son seul point d'arrivée. (V : S17, un tir rapide ne « traverse » pas un défenseur placé sur sa trajectoire.)

### C. Ballon

R11. [É1] Le ballon a trois états : `tenu` (il suit son porteur), `libre` (il se déplace seul), `mort` (hors du jeu, en attente d'une remise). (V : visionneuse, l'état du ballon s'affiche à côté de l'horloge.) Précision du 2026-12-11 (ballon naturel) : un ballon `mort` n'est plus figé. Il peut encore rouler ou voler (R91), finir dans le filet (R92), être porté par le joueur qui le rapporte (R93) ou renvoyé par le gardien (R94). Il reste `mort`, et hors du temps de jeu (R4), jusqu'à la remise (R67).

R12. [É1] [AV, point 30] **Récrite le 2026-12-11 (mission « ballon naturel »)** par `design-technique`, après l'avis de Raphaël sur le premier match complet (« on dirait que le ballon ne freine jamais »). Le ralentissement constant `ballon.frottement` (1,5 m/s²) est retiré : il laissait rouler 75 m un ballon lancé à 15 m/s, contre 45 m environ dans la réalité (`recherche/statistiques/02-physique-du-ballon.md`). Le programme `specs/moteur-de-match/calculs/ballon.py` suit ce texte ligne à ligne.

Ballon libre au sol : ligne droite. Son ralentissement dépend de sa vitesse w : **r(w) = `ballon.roulement_base` + `ballon.roulement_par_vitesse` × w + `ballon.air` × w²** (le frottement de l'herbe, qui grandit avec la vitesse, plus la résistance de l'air). Ce que le code doit faire, à chaque pas :
1. calculer r une seule fois, avec la vitesse w du début du pas ;
2. baisse = r × 0,1 s. Si baisse ≥ w × (1 − 10⁻⁹) (dernier pas) : le ballon avance de w² / (2 × r) et s'arrête ;
3. sinon : nouvelle vitesse w' = w − baisse, et le ballon avance de 0,1 s × (w + w') / 2 (réponse à P3, inchangée).

À l'intérieur d'un pas, le ralentissement est donc constant : à la distance s du début du segment, la vitesse du ballon vaut racine(w² − 2 × r × s), et il y arrive après (w − cette vitesse) / r secondes. C'est cette vitesse qui sert au point de contact d'un contrôle (R59). Après une retombée en cours de pas (R14), le même calcul se fait sur le reste du pas, avec cette durée à la place de 0,1 s.

**Il n'y a plus de formule d'ensemble** : la distance d'arrêt, la vitesse à une distance donnée et le temps de parcours ne se calculent plus qu'en rejouant les pas (leçon de la tâche 1.2a). Tout code qui employait « vitesse² = départ² − 2 × frottement × distance » sur plus d'un pas est à reprendre : la vitesse de frappe (R52), la trajectoire prévue de R57, la vitesse au contact (R59). Réglages refusés avant le match : `ballon.roulement_base` nul ou négatif (le ballon ne s'arrêterait jamais) ; `ballon.roulement_par_vitesse` ou `ballon.air` négatif.

Ce que cela donne, estimé à la main (le programme fait foi) : lancé à 10 m/s, arrêt après 29 m environ (33 avant) ; à 12 m/s, 36 m (48 avant) ; à 15 m/s, 45 m (75 avant) ; à 20 m/s, 59 m (133 avant). Un ballon rapide freine fort (5 m/s² à 15 m/s), un ballon lent finit doucement (0,6 m/s² à 1 m/s). (V : `./simu situation S02 --graine 1` : lancé à 12 m/s, le ballon ralentit vite puis de moins en moins, et s'arrête vers 36 mètres au lieu de 48 ; et `python3 specs/moteur-de-match/calculs/ballon.py`, qui doit finir par « RÉSULTAT : aucun écart ».)

R13. [É1] Ballon libre lobé : vitesse horizontale constante ; hauteur soumise à `ballon.gravite`. La vitesse verticale de départ est celle qui fait retomber le ballon au point d'arrivée fixé par l'exécution (R53) : `ballon.gravite` × durée du vol / 2. (V : S03.)

R14. [É1] À chaque retombée, la vitesse horizontale est multipliée par `ballon.conservation_rebond` et le ballon remonte avec `ballon.rebond` fois sa vitesse verticale d'arrivée. Après `ballon.rebonds_max` retombées, il roule au sol (R12). Lecture unique (réponse à P11) : le ballon rebondit à chacune de ses `ballon.rebonds_max` premières retombées ; à la retombée suivante (la troisième, avec la valeur de départ), sa vitesse horizontale est encore multipliée par `ballon.conservation_rebond`, il ne remonte plus et il roule. (V : S03, deux rebonds de plus en plus bas, puis le ballon roule.)

R15. [É1] Un ballon libre se joue du pied si sa hauteur est au plus `ballon.hauteur_pied`, de la tête si elle est au-dessus et au plus `ballon.hauteur_tete`. Plus haut, personne ne peut le toucher. (V : S03, un joueur placé sous le sommet de la trajectoire ne touche pas le ballon.)

R16. [É1] Pas de courbure, pas d'effet de la météo ni de la pelouse : les conditions sont neutres. (V : S02 et S03, trajectoires droites.)

### D. Possession et phases

R17. [É1] [Q3] L'équipe en possession est celle du dernier joueur à avoir eu le ballon `tenu`. Elle le reste pendant que le ballon est libre. Elle ne change que lorsqu'un adversaire obtient le ballon `tenu`, ou à une remise en jeu accordée à l'adversaire. Chaque changement écrit un événement `possession`, avec son lieu et sa cause. (V : S22, une interception écrit une ligne `possession`, issue `interception`.)

R18. [É1] [AV] Détection minimale de la phase. Ballon mort : `phase_arretee` pour les deux équipes. Sinon, l'équipe en possession est en `relance` tant que le ballon est à moins de `phase.limite_relance` de sa propre ligne de but, en `attaque_placee` au-delà ; l'autre équipe est en `bloc_defensif`. Pour éviter les allers-retours, le passage vers `attaque_placee` se fait à `phase.limite_relance` + `phase.hysteresis`, le retour vers `relance` à `phase.limite_relance` − `phase.hysteresis`. Bornes (précision de forme du 2026-12-10, cohérente avec la réponse à P10 ci-après) : l'équipe passe en `attaque_placee` au premier pas où le ballon est à `phase.limite_relance` + `phase.hysteresis` ou plus de sa ligne de but, et revient en `relance` au premier pas où il est à moins de `phase.limite_relance` − `phase.hysteresis`. Chaque changement écrit un événement `phase`. Réponse à P10 : quand une possession commence, la marge ne joue pas encore ; l'équipe est en `relance` si le ballon est à moins de `phase.limite_relance` de sa ligne de but, en `attaque_placee` à cette distance ou au-delà. La marge ne sert qu'ensuite, tant que la même équipe garde la possession. Un événement `phase` est écrit dans trois cas : à chaque changement de possession, même si le nom de la phase reste le même (c'est son champ `equipe` qui change) ; à chaque changement de nom pour l'équipe en possession ; à chaque ballon mort (`phase_arretee`) et à chaque remise jouée (la phase qui suit). Seule exception : le `ballon_mort` de fin de période n'écrit aucune ligne `phase`, l'ordre de R66 est complet tel quel ; la phase en cours se ferme à la ligne `fin_de_periode`, et la suivante est écrite au premier pas de la période suivante (R5). La phase de transition n'existe pas avant l'étape 4. (V : S14, la ligne `phase` passe de `relance` à `attaque_placee` quand le ballon franchit la limite.)

R19. [É1] Chaque joueur a trois rôles (chapitre 6, « Un rôle par situation »). Le moteur lit le rôle `relance` en phase `relance`, le rôle `attaque_placee` en phase `attaque_placee`, le rôle `defense` en phase `bloc_defensif`. En `phase_arretee`, il lit le rôle de la phase qui suivra la remise. (V : S14, variante où seul le rôle `relance` demande un jeu long : les passes ne sont longues que dans la zone de relance.)

### E. Placement

R20. [É1] [AV] Le terrain est découpé en vingt zones de ballon : quatre hauteurs de 26,25 mètres (numérotées de 1, la plus proche de son but, à 4) et cinq couloirs de 13,6 mètres (de 1, l'aile gauche, à 5, l'aile droite). Centre de la zone (h, c) : u = 13,125 + 26,25 × (h − 1) ; v = −27,2 + 13,6 × (c − 1). (V : S04, calque des zones dans la visionneuse.)

R21. [É1] Photo utilisée : `avec_ballon` pour l'équipe en possession, `sans_ballon` pour l'autre (R17). La position de photo d'un joueur de champ est l'interpolation entre les quatre photos voisines, selon la position au sol du ballon (ub, vb) dans le repère de l'équipe :
- h0 = partie entière de ((ub − 13,125) / 26,25) + 1, ramené entre 1 et 3 ; tu = borner01((ub − u du centre de h0) / 26,25) ;
- c0 = partie entière de ((vb + 27,2) / 13,6) + 1, ramené entre 1 et 4 ; tv = borner01((vb − v du centre de c0) / 13,6) ;
- position = (1 − tu)(1 − tv) × photo(h0, c0) + tu (1 − tv) × photo(h0+1, c0) + (1 − tu) tv × photo(h0, c0+1) + tu tv × photo(h0+1, c0+1).
(V : S04, ballon déplacé d'un centre de zone au suivant : chaque pastille glisse en ligne droite d'une position de photo à l'autre. Exemple 3.)

R22. [É1] [AV] Ligne défensive. Au coup d'envoi, le moteur lit la photo `sans_ballon` de la zone (2, 3) : sont membres de la ligne les joueurs de champ dont le u est au plus celui du joueur de champ le plus bas + `ligne.tolerance`. Le meneur de la ligne est le membre qui a le plus haut attribut `placement_defensif` ; à égalité, le plus petit numéro. (V : en-tête du match dans la visionneuse : « ligne défensive : numéros … ; meneur : numéro … ». **Ce moyen n'existe pas avant la demande 12 à la Technique** : la visionneuse ne lit que le journal, et le journal ne porte pas encore ces numéros. D'ici là, seule une conséquence se constate : S36, à l'étape 2.)

R23. [É1] [Q5] Équipe sans ballon, consigne `bloc.hauteur` : le u de chaque joueur de champ augmente de s(bloc.hauteur) × `bloc.decalage_hauteur`. Consigne `bloc.hauteur_ligne` : le u des membres de la ligne augmente en plus de s(bloc.hauteur_ligne) × `bloc.decalage_ligne`. (V : S05.)

R24. [É1] [Q5] Équipe sans ballon, consigne `bloc.compacite` : soit ū la moyenne des u des dix joueurs de champ après R23. Chaque u devient ū + (u − ū) × (1 − s(bloc.compacite) × `bloc.part_compacite`). La compacité agit sur la longueur du bloc ; sa largeur vient des photos. (V : S06. Exemple 3.)

R25. [É1] [Q5] Équipe en possession, phase `attaque_placee`, consigne `progression.largeur` : chaque v devient v × (1 + s(progression.largeur) × `progression.part_largeur`). (V : S07.)

R26. [É1] [AV] Hors-jeu, côté placement. Soit L le plus grand de trois nombres : le u du ballon, le u de l'avant-dernier joueur adverse (gardien compris), 52,5. Un joueur de l'équipe en possession dont la position visée dépasse L vise à la place u = L − `placement.marge_hors_jeu`. Ce recul ne porte aucun motif propre : il fait partie du placement, comme les décalages de R23 à R25, et un joueur que seule R26 a déplacé garde le motif `placement` (R29). (V : S08, la ligne adverse monte et les attaquants reculent avec elle.)

Relecture du 2026-12-10 (reprise avant 1.4c, par `design-technique` ; la règle ci-dessus n'est pas retouchée). **La marge est définie sans ambiguïté, mais elle ne protège pas tout le monde.** Ce que le texte dit, et ce que le code fait : L est le plus grand des trois nombres, lu sur l'état du pas ; avec moins de deux adversaires, L vaut 105 ; un joueur dont la position visée dépasse L (strictement) vise L − `placement.marge_hors_jeu` ; un candidat de R27 est écarté s'il dépasse L. Conséquence : un joueur dont la position visée tombe entre L − marge et L n'est pas reculé, et un candidat de R27 peut être posé sur L exactement ; ces joueurs n'ont aucune marge. C'est ce que S08 a montré à la tâche 1.3 : les attaquants attendent que la ligne arrive sur eux pour reculer, partent arrêtés, et la dépassent de 0,30 m au plus pendant sept pas. Depuis la tâche 1.4a, une passe frappée pendant ces pas est sifflée (R62). Proposition en deux parts, au point 25 de « À VALIDER PAR RAPHAËL » : reculer dès que la position visée dépasse L − marge (et écarter de même les candidats de R27), et porter la marge de 0,5 à 1,0 m. Rien n'est changé tant que ce n'est pas validé.

R27. [É1] [AV] Rayon de liberté : se rendre disponible. Pour un joueur de champ de l'équipe en possession qui n'est pas le porteur, soit r = `placement.rayon_liberte_max` × (cran de `rayon_liberte` − 1) / 4. Les candidats sont sa position visée P0 et les huit points à la distance r de P0, tous les 45 degrés à partir de la direction du but adverse, en tournant vers la droite : le candidat numéro k (de 0 à 7) est à l'angle −45 × k degrés de cette direction, dans la convention des Notations, donc d'abord vers les v positifs. La direction du but adverse est celle qui va de P0 au centre du but adverse (réponse à P15). Le nombre de candidats (huit) et leur écart (45 degrés) sont des constantes fixes de la règle, pas des valeurs de réglage. Un candidat hors du terrain ou au-delà de L (R26) est écarté. L'ouverture d'un candidat C est la plus petite des distances dseg(adversaire de champ, [ballon, C]), sans dépasser `passe.couloir_ouvert`. Le joueur garde P0, sauf si le meilleur candidat a une ouverture supérieure d'au moins `placement.gain_min_demarquage` ; à égalité entre candidats, le premier dans l'ordre des angles. Motif : `demarquage`. (V : S09.)

R28. [É1] Allure de placement. Équipe en possession : `placement.allure_base`. Équipe sans ballon : borner(`placement.allure_base` + s(rigueur_replacement) × `placement.part_replacement`, `placement.allure_min`, 1). Dans les deux cas, l'allure vaut 1 si la cible est à plus de `placement.distance_sprint`. Motif : `placement`. (V : S10.)

R29. [É1] Ordre des corrections. Équipe sans ballon : R21, R23, R24, puis à l'étape 2 : R77 (alignement), R78 (marquage), R79 (couverture), R75 (défenseur désigné). Équipe en possession : R21, R25, R26, R27. Dans les deux équipes, un joueur qui va vers le ballon (R57) ou qui tire une remise (R66) ne suit plus ces corrections tant que dure ce motif. Enfin, toute cible est ramenée dans le terrain. Motif d'un joueur qui reçoit plusieurs corrections (réponse à P13 f) : celui de la dernière correction, dans cet ordre, qui a réellement déplacé sa cible ; si aucune ne l'a déplacée, `placement`. Les décalages de R23, R24 et R25 et le recul de R26 ne changent pas le motif : ils font partie du placement. (V : S05 à S10, une correction à la fois.)

Renvoi du 2026-12-13 (`design-tactique`, pas encore codé) : quand le ballon est près du but de l'équipe sans ballon, l'ordre devient R21, R23, R24, R99, R77, R78, R101 (à la place de R79), R100, puis R75 avec la cible de R98. Voir « Protéger l'axe et le but », section J.

R30. [É1] [AV] La familiarité, la fatigue et la confiance ne modifient pas le placement à ces étapes : aucun retard, aucune imprécision ajoutée. (V : S04, deux joueurs aux mêmes attributs suivent exactement la même trajectoire relative.)

### F. Décision du porteur

R31. [É1] Le porteur décide `controle.delai` pas après avoir obtenu le ballon, puis tous les `decision.periode` pas tant qu'il le tient. Entre deux décisions, il poursuit sa conduite ou sa temporisation. Pendant `controle.delai` (réponse à P9), il temporise : sa cible est l'endroit où il a obtenu le ballon, son allure vaut 1, son motif est `temporisation` ; il ne tente aucun geste. (V : S11, le joueur qui reçoit garde le ballon deux pas avant de le rejouer.)

Précision du 2026-12-12 (blocage de la graine 18, par `design-technique` ; proposition, point 41). Le porteur retient aussi le **pas où il a obtenu le ballon** : celui où le ballon est devenu `tenu` par lui. Ce pas ne change pas tant qu'il garde le ballon sans interruption (conduite, temporisation, dribble réussi, duel gagné). Il est remplacé dès qu'un autre joueur obtient le ballon, ou que le ballon cesse d'être `tenu`. L'usure de la temporisation (sous R45) le lit, de même que le critère de détection « porteur bloqué ».

R32. [É1] Les options évaluées, dans cet ordre : passe au sol vers chaque partenaire vu (numéros croissants) ; passe lobée vers chaque partenaire vu ; tir ; centre ; conduite vers le centre du but adverse, puis à `conduite.angle_lateral` degrés à droite de cette direction (vers les v positifs : un angle négatif dans la convention des Notations), puis autant à gauche (angle positif) ; dribble (étape 2) ; dégagement ; temporisation. La passe dans la course d'un appel n'existe pas avant l'étape 3. (V : S11 à S21, une situation par option.)

R33. [É1] Vision. Le porteur ne voit que les N partenaires les plus proches (gardien compris) situés à moins de sa portée. Portée = `vision.portee_plancher` + n(vision) × `vision.portee_etendue`. N = `vision.options_plancher` + partie entière de n(vision) × `vision.options_etendue`. (V : S15.)

R34. [É1] [AV] Carte de valeur provisoire. V(P) = `valeur.max` × (1 − d / `valeur.portee`)², où d est la distance de P au centre du but adverse ; si d dépasse `valeur.portee`, la parenthèse vaut 0 ; V(P) ne descend jamais sous `valeur.plancher`. Vadv(P) est la même formule avec la distance de P au centre de son propre but. La carte « précalculée par simulation » du chapitre 7 la remplacera quand le moteur complet existera. (V : calque « valeur du terrain » de la visionneuse, plus foncé près des buts : **ce calque n'existe pas avant la demande 14 à la Technique**, les trois valeurs `valeur.*` n'étant pas dans le journal. D'ici là, la carte se constate par ses effets : S41, où A7 choisit la passe qui gagne le plus de valeur, et S15.)

R35. [É1] Pression subie par un joueur : la somme, sur les adversaires de champ, de (1 − distance / `pression.rayon`) quand ce nombre est positif ; plafonnée à 1. (V : la pression est cachée, elle se constate par un seuil. S21 : avec deux adversaires à 1,5 mètre, pression 1, le porteur dégage ; variante avec un seul adversaire à 3 mètres, pression 0,25, sous `degagement.pression_min` : aucune ligne `degagement`. Exemple 1.)

R36. [É1] Note d'une option = V(D) × p − w × (1 − p) × Vadv(E) + bonus + bruit. D est le point où le ballon doit arriver ; p est la réussite estimée par le porteur ; E est le lieu de la perte en cas d'échec : D pour une passe ou un centre, la position du porteur pour une conduite, un dribble ou une temporisation. w = `decision.poids_risque` ; pour une passe, w = `decision.poids_risque` × (1 − s(risque_passe) × `decision.part_risque`). Le curseur `risque_passe` ne vaut que pour les passes de R37 et R38 : pour un centre, comme pour toute autre option, w = `decision.poids_risque` (réponse à P15). p est une estimation qui sert à choisir : elle ne décide jamais du résultat, que seule la physique produit (R51 à R60). (V : S13 ; exemple 1.)

R37. [É1] Passe au sol vers un partenaire vu. Point visé D = position du partenaire + sa vitesse × (distance au partenaire / `passe.vitesse_estimee`). p = bornerP(`passe.reussite_base` − `passe.perte_par_metre` × d − `passe.perte_ligne` × f − `passe.perte_pression` × pression du porteur + `passe.gain_technique` × (n(passe) − 0,5)), avec d la distance du ballon à D, et f la fermeture de la ligne : ~~le plus grand, sur tous les adversaires, de borner01(1 − dseg(adversaire, [ballon, D]) / `passe.couloir_ouvert`).~~ **Remplacé par la tâche 2.2f** : f se lit au temps, voir « La ligne lue au temps (tâche 2.2f) » sous R38. Un partenaire en position de hors-jeu (R62) n'est pas une option. (V : S11, S12 ; exemple 1.)

R38. [É1] Passe lobée vers un partenaire vu, évaluée seulement si d ≥ `passe.lobee_distance_min`. p = bornerP(`passe.lobee_reussite_base` − `passe.lobee_perte_par_metre` × d − `passe.lobee_perte_reception` × fr − `passe.perte_pression` × pression du porteur + `passe.gain_technique` × (n(passe) − 0,5)), avec fr = borner01(1 − distance de D à l'adversaire le plus proche / `passe.rayon_reception`). Les adversaires placés entre le porteur et D ne comptent pas. (V : S14.)

**La ligne lue au temps (tâche 2.2f, écrit le 2026-12-13 par `design-technique` sur la consigne du CEO, `memoire/seances/2026-12-13-passeur-ligne/consigne-design-technique.md` ; à coder par `tech-moteur-ia`).** Elle remplace la définition de f dans R37 ; le reste de R37 (D, d, la formule de p, `passe.perte_ligne`) ne change pas. **Rien n'a été lancé** : les nombres marqués « programme » viennent de `python3 specs/moteur-de-match/calculs/passeur_ligne.py`, à lancer par le CEO, qui doit finir par « RÉSULTAT : aucun écart » ; sa sortie fait foi.
- **Le comportement réel reproduit.** Un passeur choisit une ligne qu'aucun défenseur ne peut atteindre à temps, ou il renonce : pour chaque ligne, il compare le temps d'arrivée des défenseurs (réaction + course) au temps du ballon, avec une marge. Source « probable » : `recherche/tactique/03-passes-coupees-en-route.md`, repère 3. La marge n'a **pas de source** (même fiche, repère 3 ; point 45).
- **Le défaut.** f ne regardait que la distance des adversaires au segment [ballon, D] (3 m). Mesure du CEO après 2.2e (match 42) : 334 passes coupées en route ; à la frappe, l'adversaire le plus proche de la ligne est à 2,2 m en médiane ; le futur coupeur, souvent le marqueur du receveur, se rapproche de 2,3 m du point de coupe pendant sa réaction. La distance ne dit ni quand le ballon passe, ni qui peut y être.
- **Ce que le porteur sait.** Les positions de l'état du pas, pas les intentions ni les vitesses des adversaires (départ arrêté, comme l'estimation de R57). Il connaît leurs attributs `anticipation`, `vitesse`, `acceleration` : proposition, point 45 (b) ; sans effet tant que tous valent 50. Il compte **tous les adversaires**, gardien compris (R72), comme f le faisait : R33 ne limite que les partenaires vus.
- **La trajectoire prévue.** Celle de la passe sans erreur (R52 : vitesse de frappe pour la distance d, `passe.vitesse_arrivee`, `passe.vitesse_max` ; R12 rejouée pas par pas), du ballon vers D. Points : Q_k, position du ballon à la fin du pas k, au temps t_k = k × 0,1 s, pour chaque pas où le ballon n'a pas encore atteint D ; puis l'**arrivée** : D, au temps t_D où le ballon atteint la distance d (formule « à l'intérieur d'un pas » de R12). Si le ballon s'arrête avant D (passe de plus de 72 m environ), l'arrivée est le point d'arrêt, au pas de l'arrêt. Aucun point après D : par R58, le receveur touche le premier. C'est **le même calcul** que la vitesse de frappe de R52 et la trajectoire prévue de R57 ; la Décision n'a pas le droit d'appeler la Physique : un seul exemplaire partagé, comme `DureeDeCourse` et `TempsDeReaction` (où le mettre : à la Technique).
- **Le temps d'accès** d'un adversaire J à un point Q : A_J(Q) = R_J + `DureeDeCourse.DepartArrete`(max(0, distance(J, Q) − `controle.rayon`), a_J, m_J). R_J : `TempsDeReaction.EnSecondes` (`anticipation.reaction_moyenne`, `anticipation.reaction_ecart`, anticipation de J), en secondes. a_J et m_J : R7 ; pour le gardien provisoire, `gardien_provisoire.acceleration`, `gardien_provisoire.vitesse` et n = `gardien_provisoire.niveau` / 100 (R68, R73). Même formule que R57 et R75.
- **À l'arrivée, le receveur.** Pour le point d'arrivée seulement, la distance est min(distance(J, D), distance(J, position du partenaire visé dans l'état du pas)). Raison : un marqueur qui suit le receveur se voit à sa proximité, et le porteur le compte comme proche du point d'arrivée, sans lire son intention.
- **Le retard** de J : e_J = le plus petit, sur les Q_k et l'arrivée, de A_J(Q) − t(Q), en secondes. Négatif ou nul : J peut y être avant ou avec le ballon.
- **Dans ses jambes.** Si dseg(J, [ballon, D]) ≤ `controle.rayon_surpris`, f_J = 1 sans calcul de retard : le ballon passerait sur lui pendant sa réaction, et R58 lui donne ce contact. Sans cette ligne, un adversaire planté sur la ligne à 3 m du passeur serait jugé inoffensif (le ballon y passe à 0,2 s, avant toute réaction).
- **La fermeture.** Sinon, f_J = borner01(1 − e_J / `passe.marge_ligne`). f = le plus grand des f_J sur tous les adversaires ; elle entre dans p comme avant, avec `passe.perte_ligne`. Lecture : J en retard d'au moins la marge ne gêne pas (f_J = 0) ; à l'heure ou en avance, la ligne est fermée (f_J = 1) ; entre les deux, la gêne baisse à mesure que son retard grandit.
- **Ce que devient l'ancien terme.** « Fermeture de ligne » garde son nom et sa place dans p (même lettre f, même `passe.perte_ligne` à 0,5, valeur non retouchée faute de source) ; seule sa mesure change, de mètres en secondes. `passe.couloir_ouvert` n'est plus lu par R37, mais **reste** : R27 (rayon de liberté, placement) le lit (`ReglagesDuPlacement.cs`). Son texte dans le tableau des valeurs est corrigé.
- **La marge.** `passe.marge_ligne` : **0,3 s**, **sans source** (point 45 (a)). Raisonnement, pas mesure : trois jeux de 0,1 s chacun que le porteur ne peut pas lire, l'écart de réaction réel (0,65 à 0,78 s, fiche 03), l'estimation départ arrêté (R57 : le joueur arrive jusqu'à 0,1 s plus tôt qu'il ne l'estime), l'erreur de force de la passe (`passe.erreur_vitesse`, 5 % × E, environ 0,1 s sur 20 m). Plage prudente : 0,1 à 0,5 s. Refusée avant le match si elle n'est pas strictement positive ou dépasse 1 s (division).
- **Ordres de grandeur** (attributs à 50, réaction 0,7 s, programme, sections 0 et 4 ; valeurs reportées du bloc « VALEURS À REPORTER »). Le ballon atteint D après 0,957 s pour 10 m, 1,345 s pour 15 m, 1,488 s pour 17 m, 1,638 s pour 19,21 m et 1,689 s pour 20 m. Marqueur derrière le receveur d'une passe de 19,21 m : f = 1 à 1,5 et 2 m, 0,7918 à 3 m, 0,0426 à 4 m, 0 à 5 et 6 m. Marqueur à 3 m sur le côté du receveur : f = 0 pour 10 m, 0,9643 pour 20 m ; pour 20 m, 0,9643 à 9 m/s d'arrivée, 0 à 12 m/s. Adversaire à 3 m devant le passeur : f = 1 à 0,3 m de la ligne, 0 à 0,5, 1 et 1,5 m. Un marqueur à 1,5 m du receveur d'une passe de 19 m ferme la ligne (f = 1) ; à 5 m, il ne la ferme plus. Un adversaire à 6 m du milieu d'une passe de 20 m ne gêne pas (f = 0). Un adversaire à 2 m du milieu de cette passe, que l'ancienne règle comptait (f = 0,33), ne gêne plus : il ne peut pas y être avant le ballon. Le jugement se déplace donc du milieu de la ligne vers le receveur, ce que décrit la mesure du CEO.
- **Ce que cela ne lit pas, à dire tel quel.** Un adversaire tout près du passeur, à côté de la ligne mais à plus de 0,4 m, est jugé inoffensif : le ballon passe avant sa réaction (programme, test e : à 3 m devant, 0,5 m de la ligne, f = 0 attendu). C'est fidèle au moteur (R58 : 0,4 m pendant 0,7 s), pas forcément au football (une jambe tendue) ; si le CTO juge que c'est un défaut, il est dans R58, pas ici.
- **Ce qui ne change pas.** R38 (passe lobée) : sa gêne fr reste la distance de l'adversaire le plus proche de D. Les passes lobées gagneraient à suivre la même logique (temps de vol + `chasse.marge_lobee` contre temps d'accès au point de chute, ce que R57 fait déjà côté Physique) : **tâche à part**, à ouvrir si Raphaël le veut ; je n'y touche pas ici. Ne changent pas non plus : R44 (conduite, `conduite.espace_libre`), R43 (centre), R27 (placement), le choix de D par `passe.vitesse_estimee`, la Physique.
- **Remises en jeu** (R50) : le tireur évalue les passes avec la même f. Rien à ajouter.
- **Situations à recaler** (leurs positions donnaient une f calculée à l'ancienne ; programme, sections 2 et 3 ; **recalées par la tâche de code le 2026-12-13**, valeurs du bloc « VALEURS À REPORTER » de `calculs/passeur_ligne-sortie.txt`, lancé par le CEO : « aucun écart ») :
  - *S12* : avec B4 en (65,72 ; −8,23), la ligne vers A11 devient ouverte, les deux passes ont la même note, et à 90 de `qualite_decision` le porteur ne choisirait plus toujours A10. B4 est rapproché de la ligne, au même endroit le long d'elle, jusqu'à retrouver f = 0,05 : **B4 en (66,78 ; −6,90)**, à 1,15 m de la ligne, retard 0,287 s (pas 7), f vers A11 = 0,0448, f vers A10 = 0 ; notes A10 0,1119, A11 0,1084, écart 0,0035 ; aucune pression sur A7. Attendu inchangé (à 90, toujours A10 ; à 10, A11 environ 6 graines sur 20 : la chance devient (0,018 − 0,0035)² / (2 × 0,018²) = 0,32).
  - *S13* : avec B4 en (45,5 ; 1,8), f tombe à 0 et le cran 1 passerait. B4 est rapproché jusqu'à retrouver f = 0,4 : **B4 en (45,5 ; 1,01)**, retard 0,172 s (pas 6), f = 0,4270, p = 0,6465 ; notes cran 1 0,0095, cran 5 0,0330 ; temporisation 0,0253. Attendu inchangé.
  - *Exemple 1 et S41* : B6 est derrière le passeur, sa f passe de 0,094 à 0 (programme, section 1) ; la note de la passe vers A10 monte (programme : retard de B6 1,527 s, f = 0, p = 0,7980, note 0,0767) ; A7 passe toujours à A10 : S41 inchangée (empreinte confirmée par le moteur).
  - *S43 et `calculs/defense.py`, parties 9 et 10* : les notes de passe de A4 y sont calculées à l'ancienne. La passe vers A9 reste fermée (B10 sur la ligne : « dans ses jambes »). Les autres lignes sont à recalculer : **fait le 2026-12-13** (`defense.py` lit f avec `passeur_ligne.py`, relancé : « aucun écart ») : seules changent, partie 10, les passes de A4 vers A7 (−0,0756 → −0,0933) et A8 (−0,0790 → −0,0966) ; aucune valeur contrôlée ne bouge, ni le choix de A4. Le test S43 du moteur fait foi. Dans le moteur, après la conduite de A4 (pas 67), sa passe vers A9 du pas 72 part maintenant lobée au lieu d'au sol (constaté sur le journal ; ce n'est pas une valeur de la spécification).
  - *Constaté par la tâche de code (2026-12-13), non prévu ici, à confirmer par `design-technique`* : **la variante de S20** (`s20-adversaire`) change de choix. B4, figé 1 m **devant** A7, fermait la passe **en retrait** vers A4 (f = 0,667) ; lue au temps, il ne la ferme plus (le ballon part dans l'autre sens) : p = 0,95 − 0,072 − 0,15 = 0,728, note 0,0050 (à la main, retrouvée par le moteur), au-dessus des conduites de côté (−0,0196). A7 passe donc à A4 au pas 2, sur toute graine. Le moteur garde l'égalité tranchée vers la droite (R49) sur la même scène sans A4 (test). Proposition : réécrire la variante pour qu'elle éprouve encore R49 (A4 retiré, ou masqué) ; c'est la conduite qui reste à prouver, pas la passe. **Ce que fait le moteur est du football** : pressé de face, on remet en retrait au partenaire libre.
  - *Autres situations dont le journal change* (graine 1 ; premier événement qui diffère) : `s23`, au pas 18, A10, après son contrôle, B4 à 1 m devant lui, passe en retrait vers A7 au lieu de conduire (même raison que S20) ; `s14-courte`, la conduite de A3 commencée au pas 88 s'arrête au pas 118 au lieu de 123 : sa passe au sol vers A7 part cinq pas plus tôt (la ligne vers A7 est jugée ouverte plus tôt) ; `s14-longue`, au pas 73, la passe de A2 vers A6 part lobée au lieu d'au sol ; `s28`, au pas 48, la relance du gardien B1 vers B4 part au sol au lieu de lobée ; `s43`, au pas 72 (ci-dessus). Inchangées : les 55 autres, dont `s11` et `s41`.
- **Tests à écrire (développeur).** Aucun test sur un nombre d'interceptions. Fonctions seules, notes sans bruit (`NotesDuPorteur` sans flux), valeurs de départ sauf mention.
  1. *Receveur marqué* : porteur en (60 ; 0), partenaires en (75 ; 12) et (75 ; −12), un adversaire à 1,5 m derrière (75 ; −12), dans le prolongement de la passe. f vers lui = 1, sa note est sous celle de l'autre passe ; sur vingt graines, `qualite_decision` 90, la première `passe` va vers (75 ; 12).
  2. *Défenseur loin* : passe de 20 m, un adversaire à 6 m du milieu de la ligne : f = 0, et les notes sont exactement celles de la scène sans lui.
  3. *Plus courte* : marqueur à 3 m sur le côté du receveur, passes de 10 m et de 20 m : f(10 m) < f(20 m).
  4. *Plus rapide* : mêmes positions (20 m, marqueur à 3 m), `passe.vitesse_arrivee` à 9 puis à 12 (changée par le test, pas dans le fichier) : f(12) < f(9).
  5. *Dans ses jambes* : adversaire à 3 m devant le passeur, à 0,3 m de la ligne : f = 1.
  6. *Sens* : un adversaire au milieu d'une passe de 20 m, de 0,5 à 6 m de la ligne par pas de 0,25 m : f ne monte jamais quand il s'éloigne.
  7. *Marqueur qui suit* : receveur en (20 ; 0), D en (22 ; 0), adversaire en (20 ; 1,5) : f au moins égale à celle calculée avec la seule distance à D.
  8. *Passes lobées inchangées* : sur une scène avec une passe lobée évaluée, sa note est identique avant et après la tâche.
  9. *Réglage refusé* : `passe.marge_ligne` à 0, négative ou au-dessus de 1 : match refusé avant de jouer, en français.
  10. *Non-régression* : avec un moyen hors du fichier de réglages (au choix de la Technique) qui rend l'ancienne f, l'empreinte des quatre matchs de référence et des situations est celle d'avant la tâche.
  11. *S12, S13 recalées* : résultats attendus inchangés (tableau des situations).
- **Empreintes.** Changent : les quatre matchs de référence et tout match ; S12 et S13 (B4 déplacé). Attendues inchangées : S11 (aucun adversaire), S41 (même choix, mêmes tirages) ; toute autre situation où le choix d'une passe change est à lister par la tâche de code, avec le pas où le journal se sépare.
- **Compteurs à relire après le code** (signal, pas cible) : passes coupées en route sur le match 42 (334 après 2.2e), distance médiane de l'adversaire le plus proche de la ligne à la frappe, part des passes choisies vers un receveur dont un adversaire est à moins de 2 m.

R39. [É1] [Q5] Jeu court ou long. Toute passe, au sol ou lobée, reçoit le bonus Lg × `decision.bonus_longueur` × borner((d − `decision.distance_pivot`) / `decision.distance_pivot`, −1, 1). Lg = borner(s(longueur_passe) + r, −1, 1). En phase `relance`, r vaut −1 si la consigne `relance.type` est `courte`, 0 si `mixte`, +1 si `longue` ; hors de la phase `relance`, r = 0. (V : S14.)

R40. [É1] Tir, évalué si la distance dbut du ballon au centre du but adverse est au plus `tir.distance_max`. p = bornerP(`tir.reussite_base` − k × dbut − `tir.perte_angle` × (1 − θ / `tir.angle_plein`) − `tir.perte_pression` × pression du porteur − `tir.perte_cone` × fc + `tir.gain_technique` × (n(tir) − 0,5)). θ est l'angle, en degrés, sous lequel le tireur voit l'ouverture du but entre les deux poteaux, sans dépasser `tir.angle_plein`. fc = nombre d'adversaires de champ dans le triangle formé par le ballon et les deux poteaux, divisé par `tir.cone_plein`, plafonné à 1. (V : S16 ; exemple 2.)

R41. [É1] [Q5] Dans R40, k = `tir.perte_par_metre` × (1 − s(dernier_tiers.tirs_de_loin) × `tir.part_tirs_de_loin`) : la consigne change ce que le tireur croit possible de loin, pas la physique du tir. Note du tir = `tir.valeur` × p − `tir.cout_echec` × (1 − p) + s(tir) × `tir.bonus_role` + bruit, où `tir` est le curseur du rôle. (V : S18.)

R42. [É1] Point visé d'un tir : sur la ligne de but, à `tir.marge_poteau` à l'intérieur du poteau le plus éloigné du gardien provisoire (à égalité, ou sans gardien, le poteau de droite) ; hauteur `tir.hauteur_visee`. Le poteau de droite est celui des Notations : v = +3,66 dans le repère du tireur ; le point visé est alors en v = +3,66 − `tir.marge_poteau`. L'éloignement se mesure entre chaque poteau et la position du gardien à l'état du pas. (V : S16, le tir part du côté opposé au gardien : dans la ligne `tir`, `vise_but` vaut [−2,66 ; 1,00].)

R43. [É1] Centre, évalué si le porteur est à |v| ≥ `centre.largeur_min` et u ≥ `centre.hauteur_min`. Zone visée Z : le point à `centre.distance_but` devant le centre du but adverse. p = bornerP(`centre.reussite_base` + `centre.gain_partenaire` × np − `centre.perte_adversaire` × na), avec np le nombre de partenaires et na le nombre d'adversaires de champ à moins de `centre.rayon_zone` de Z. Note selon R36 avec D = E = Z, plus le bonus s(centre) × `centre.bonus_role`. (V : S19.)

R44. [É1] Conduite, pour chacune des trois directions de R32. D = position du porteur + `conduite.distance` dans la direction ; une direction qui sort du terrain est écartée. p = bornerP(1 − `conduite.perte_fermeture` × fD − `conduite.perte_pression` × pression), avec fD = borner01(1 − dseg(adversaire de champ le plus proche du segment, [porteur, D]) / `conduite.espace_libre`). Bonus : s(conduite) × `conduite.bonus_role`. (V : S20 ; exemple 1.)

R45. [É1] Temporisation. D = E = position du porteur ; p = bornerP(1 − `temporisation.perte_pression` × pression). Aucun bonus. (V : S40, où les trois conduites sont barrées : la pastille du porteur reste sur place avec le ballon, motif `temporisation`, sans ligne `conduite` ni `passe`. Exemple 1.)

**Usure de la temporisation (2026-12-12, blocage de la graine 18, par `design-technique` ; proposition, point 41 de « À VALIDER PAR RAPHAËL » ; à coder par `tech-moteur-ia`).**

*Le constat* (CEO, branche `etape-2-1e`, graine 18) : du pas 6 774 à la fin de la première période (19 minutes), A4 temporise en (−45,1 ; 7,25) du journal, soit (7,4 ; −7,25) dans le repère de A. B10, désigné, reste en `coupe_ligne` à 3,7 m. Les partenaires de A4 restent en `placement`.

*Pourquoi c'est un point fixe.* Aucune règle ne lit le temps : chaque décision (R31, tous les 5 pas) et chaque désignation (R75, tous les 5 pas) refait le même calcul sur le même état. Les positions exactes du pas 6 780 ne sont pas encore extraites. Le calcul ci-dessous emploie donc la mise en place supposée de S43 : A4 et la distance de B10 viennent du constat, le reste est supposé.
- **B10** (R76, valeurs de départ). A4 est à 97,9 m du but de B : sa valeur est au plancher, 0,005. Cadrer : 0,25 + 0,005 = 0,255. Couper vers A9 (V = 0,0410) : 0,20 + 2 × (0,0410 − 0,005) = 0,272. Presser à 3,7 m : 0,30 + 0,15 × s(effort_pressing) − 0,074 = 0,226 au cran 3. Couper l'emporte. Sa cible est le point de [A4, A9] le plus proche de lui, à 2 m au moins de A4, donc l'endroit où il est déjà : il ne bouge plus. Presser ne passerait devant qu'au cran 5 (0,376).
- **A4** (R32 à R49, notes sans bruit). Pression 0,075 (B10 à 3,7 m). La temporisation vaut 0,005 × 0,925 − 0,075 × 0,241 = **−0,0135** : la perte, à 10,4 m de son but, coûte cher (Vadv = 0,241). Les autres options sont toutes plus basses. La passe au sol vers A9 est coupée par B10 (f = 1, p = 0,225) : −0,0663. La passe lobée a un adversaire à 1 m du receveur (p = 0,29) : −0,0573. La conduite vers le but passe sur B10 (p = 0,419) : −0,1381. La conduite à 45° vers les v positifs (p = 0,798) donne −0,0447, et celle vers les v négatifs (p = 0,740) −0,0590. Ni tir, ni centre, ni dribble (B10 à plus de 2 m), ni dégagement (pression sous 0,5).
- L'écart, 0,0313, dépasse deux fois le bruit maximal de R48 (2 × 0,00575 = 0,0115, attributs à 50). A4 temporise donc à chaque décision, sur toute graine. R31 le fait redécider, R61 le garde sur place. Le ballon ne bouge pas, donc les cibles de placement (R21 à R27) ne bougent pas non plus. L'état ne change plus jusqu'à la fin de la période.

*La règle.* Au pas d'une décision, la note de la temporisation (R36, avec D = E = position du porteur) perd :

usure = `temporisation.usure` × max(0, t − `temporisation.delai_usure`) × 0,1

t est le nombre de pas écoulés depuis le pas où le porteur a obtenu le ballon (précision sous R31). La multiplication par 0,1 passe des pas aux secondes. Le bruit de R48 s'ajoute ensuite, comme pour toute option. Aucune autre note ne change, ni le plafond ni la forme de R36. Pendant `controle.delai`, le porteur ne décide pas : l'usure ne joue pas.

| Valeur | Départ | Unité | Plage | Ce qu'elle fait |
|---|---|---|---|---|
| `temporisation.usure` | 0,01 | note par seconde | 0 à 0,05 ; 0 éteint la règle | Ce que la temporisation perd par seconde de possession, au-delà du délai |
| `temporisation.delai_usure` | 30 | pas | 28 à 100 | Possession sans usure. Sous 28, S40 change (dernière décision au pas 27) |

*Pourquoi celle-ci, et pas une prime à presser.*
- (1) Elle ne dépend pas de la défense. Une prime à presser ne joue que s'il y a un défenseur désigné. Avec `effort_pressing` au cran 1, le rayon de sortie est de 4 m, alors qu'un adversaire à 9 m peut encore fermer une conduite (`conduite.distance` + `conduite.espace_libre`). Le même blocage pourrait donc se produire sans personne pour presser.
- (2) t compte la possession, pas les pas consécutifs de temporisation. Dans S43, la meilleure autre option est une **conduite**. Si le compteur repartait à 0 à chaque conduite, A4 ferait un pas de côté toutes les six secondes, puis temporiserait à nouveau : il ne serait plus figé, mais toujours bloqué. Avec t compté sur toute la possession, la temporisation reste usée pendant la conduite, et il continue jusqu'à ce qu'une passe passe devant ou qu'il perde le ballon.

*Ce que donne la règle dans S43* (programme `calculs/defense.py`, partie 9, **à confirmer par le CEO**). Sans bruit, A4 cesse de temporiser à la décision du pas 62 (6,2 s) : il conduit à 45° vers l'axe, vers (10,66 ; −3,46). Avec le bruit, selon la graine, il part entre les pas 52 et 77. Si l'écart entre la temporisation et la meilleure autre option est e, la sortie arrive au plus tard 3 + 100 × e secondes après l'obtention du ballon, bruit à part : 6,1 s pour e = 0,0313, et 30 s pour e = 0,27.

*Ce que donne la règle à la graine 18 rejouée* (ajouté le 2026-12-12, consigne du CTO ; programme `calculs/defense.py`, partie 10, sur les positions réelles du pas 6 780, `memoire/seances/2026-12-12-blocage-et-joueurs-au-ballon/positions-graine-18-pas-6780.txt` ; **pas lancé : toutes les valeurs ci-dessous sont à confirmer par le CEO**, et la sortie du programme fait foi). S43 n'est pas recalée : elle reste un test de mécanisme.
- *Ce qui diffère de S43.* B10 est à 4,33 m de A4, et non 3,7 : la pression sur A4 tombe à 0 (`pression.rayon` 4 m). La temporisation vaut alors 0,005 × 0,95 − 0,05 × 0,239 = **−0,0072** (p plafonné à 0,95). A9, à 29 m, n'est pas parmi les six partenaires que A4 voit (R33) ; A11 et A10 non plus. La meilleure autre option est la **passe au sol vers A5** (17,5 m, ligne ouverte, p = 0,845) : **−0,0199** ; puis la conduite vers les v positifs (−0,0225), la passe vers A3 (−0,0238) et vers le gardien A1 (−0,0250).
- *L'écart* : **e = 0,0127**, au-dessus de deux fois le bruit maximal (2 × 0,005 = 0,010) : A4 temporise à chaque décision sur toute graine, ce qui explique le constat, avec une marge mince (0,0027).
- *La sortie avec l'usure* : 0,001 × (t − 30) ≥ 0,0127 donne t ≥ 42,7 pas. A4 cesse de temporiser à la décision du **pas 47 de sa possession** sans bruit, **entre les pas 37 et 57** selon la graine. Les quatre meilleures autres options sont à moins de 2 × bruit les unes des autres : ce qu'il joue alors (passe vers A5, conduite, passe vers A3 ou A1) dépend de la graine.
- **Pas attendu à la graine 18 rejouée** : P0 + 47 (entre P0 + 37 et P0 + 57), où P0 est le pas où A4 obtient le ballon (6 774 selon le constat, à lire dans le journal) : environ **6 821, entre 6 811 et 6 831**. Si c'est une passe, la possession de A4 dure donc 37 à 57 pas, loin des 300 du critère « porteur bloqué ».
- *Deux conditions pour que ce pas vaille.* (1) Le match doit être identique jusqu'à P0 : toute possession antérieure de plus de 3 s où la temporisation a été choisie peut changer avec l'usure, et le match diverger avant le pas 6 774. Le contrôle : A4 obtient le ballon au même pas et au même endroit qu'avant. Sinon, ce pas ne s'applique pas, et seul compte le critère « porteur bloqué » (plus longue possession sous 300 pas). (2) Les positions du pas 6 780 doivent être celles de P0 à la sortie (point fixe ; aucune vitesse dans le fichier).
- *Un écart avec R76, à vérifier dans la trame.* Selon R76, la ligne [A4, A10] passe à 1,35 m de B10 (sous `defense.portee_coupe`, 5 m), et A10 a la plus haute valeur des partenaires (0,0445) : X serait **A10**, couper vaudrait 0,2789, et la cible de B10 serait à 1,35 m de lui. Or B10 est immobile, à 0,25 m de la ligne [A4, A11] (constat du CTO). Le CEO lit, dans la trame du pas 6 780, le partenaire X de la coupe de B10. Si c'est A11, le code et R76 divergent : rendre les deux à `design-technique` et `tech-moteur-ia`. Cela ne change pas A4 : B10 reste à plus de 4 m de lui, hors de la pression, et loin des lignes vers A5, A3 et A1.

*Ce que Raphaël verra.* Le porteur coincé devant son but garde le ballon cinq à huit secondes, le défenseur planté sur sa ligne de passe, puis il repart balle au pied. Il ne reste plus jamais figé pendant des minutes.

*Ce que la règle ne règle pas.* Elle ne fait pas sortir le défenseur : B10 reste sur sa ligne tant que A4 n'a pas bougé (R76 inchangée). Les graines 8 et 10, qui ont aussi peu d'événements, n'ont pas été analysées : leur cause peut être différente.

*Critère de détection pour le lot* (pour `qualite-simulation` et `tech-moteur-ia`). Une possession individuelle va du pas où un joueur obtient le ballon (`tenu`, précision sous R31) au pas où il ne le tient plus : passe, tir, centre, dégagement, duel perdu, ballon mort, fin de période. Le gardien provisoire compte aussi. Un **porteur bloqué** est une possession de plus de 300 pas (30 s de jeu). Le lot affiche, pour chaque match, le nombre de porteurs bloqués et la plus longue possession, en pas, puis la liste des graines concernées. Cible : **0 match avec un porteur bloqué sur 1 300**. Aucun cycle de 2.6 tant qu'elle n'est pas tenue (condition du CTO). Sur la branche sans la règle, la graine 18 doit apparaître : c'est le contrôle du compteur.

R46. [É1] Dégagement, évalué seulement en phase `relance` et si la pression du porteur est au moins `degagement.pression_min`. Sa note est `degagement.note` + bruit. (V : S21.)

R47. [É2] Dribble, évalué si un adversaire de champ X est à moins de `dribble.distance` et devant le porteur (angle entre la direction du but adverse et la direction de X : `dribble.angle_devant` degrés au plus). Si plusieurs adversaires remplissent la condition, X est le plus proche du porteur ; à égalité, le plus petit numéro (réponse à P15). D = le point à `dribble.distance_gagnee` au-delà de X, sur la droite porteur–X. p = bornerP(`dribble.reussite_base` + `dribble.poids_attributs` × (n(dribble) − n(tacle) de X)). Bonus : s(dribble) × `dribble.bonus_role`. (V : S33.)

R48. [É1] Bruit ajouté à chaque note : Ua × `decision.bruit` × (1 − n(qualite_decision)) + Ub × `decision.bruit_pression` × pression × (1 − n(sang_froid)), où Ua et Ub valent 2U − 1, tirés du flux `decision` dans l'ordre des options. (V : S12 sur vingt graines : un porteur à faible qualité de décision choisit plus souvent la ligne fermée.)

R49. [É1] Le porteur retient l'option à la plus haute note. À égalité : la première dans l'ordre de R32. L'option retenue devient son geste (R87). (V : S41, qui rejoue l'exemple 1 : la première ligne de la liste des événements est une `passe` du 7 vers le 10, sur chacune des vingt graines.)

R50. [É1] [Q4] Sur une remise en jeu, le tireur n'évalue que les passes (R37, R38). S'il ne voit aucun partenaire, il passe au sol au partenaire le plus proche. (V : S24.) Précision du 2026-12-11 : le tireur ne décide rien avant le pas où la remise est jouée (R67). Sur un coup d'envoi, il attend au centre, ballon aux pieds, motif `remise`, tant que les conditions de R95 ne sont pas remplies.

Notes du 2026-12-10 (reprise avant 1.4c, par `design-technique`).
- **Ce qui existe déjà.** Depuis la tâche 1.4a, la Physique mène le tireur au ballon et joue la remise (R66, R67) ; S24, S25 et S26 s'arrêtent à la ligne `remise_en_jeu`. Il reste à la tâche 1.4c la décision du tireur, ci-dessus. Le tireur décide au pas qui suit la remise, sans attendre `controle.delai` (R67 : « aussitôt »). Sans aucun partenaire sur le terrain : « Cas limites ».
- **Avis de Raphaël à l'œil (sur son Mac) : le joueur met trop de temps à aller au rond central après un but.** L'allure du tireur est `remise.allure` (R66), 0,3 au départ : il marche à 2,1 m/s, pendant que ses partenaires se replacent à l'allure 0,7. **Proposition : `remise.allure` à 0,6**, soit 4,2 m/s à 50 de vitesse, un trot. Estimation à la main, non calculée pas à pas : un tireur à 30 m du centre met environ 8 secondes au lieu de 14 ; dans S24 (14,9 m), il arrive en 4 secondes environ au lieu de 6,4, et c'est alors `remise.delai` (5 secondes) qui fixe le pas de la remise. La valeur n'est pas changée ici : point 26 de « À VALIDER PAR RAPHAËL ». Si elle est acceptée : une ligne dans le fichier de réglages, aucune ligne de code ; les empreintes des situations à remise changent (S24, S25 et sa variante, S26, S27) et le pas de remise de S24 est à recalculer par un programme (leçon de la tâche 1.2a).
- **Question ouverte pour l'étape 2 : le temps mis à remettre en jeu selon la physionomie du match** (score, moment). Demandé par Raphaël. Aucune valeur ni règle n'est écrite ici, parce que R6 interdit aujourd'hui à toute décision de lire le score ou le temps restant : point 27.

### G. Exécution, contrôle et course au ballon

R51. [É1] Facteur d'erreur d'un geste : E = (1 + `execution.part_pression` × pression) × (1 + `execution.part_course` × vitesse du joueur / sa vitesse maximale) × (`execution.base_technique` − n(attribut du geste)). L'attribut est `passe` pour une passe, un centre ou un dégagement, `tir` pour un tir. La fatigue et le pied utilisé, cités par le chapitre 7, valent 1 à ces étapes. (V : le facteur est caché, il se constate par l'écart du ballon. S42, qui rejoue l'exemple 2 avec des tirages imposés : sans pression, `franchit` vaut [−2,09 ; 1,85] ; avec un adversaire à 2 mètres du tireur, le même tirage donne [−1,81 ; 2,27]. Ce moyen dépend de la demande 4 à la Technique, « tirages imposés ». Exemples 1 et 2.)

Précision du 2026-12-11 (reprise après la tâche 2.1b ; choix du code, accepté par le CTO). **La part de course du gardien provisoire.** Dans le facteur (1 + `execution.part_course` × vitesse du joueur / sa vitesse maximale), « sa vitesse maximale » est, pour le gardien provisoire, `gardien_provisoire.vitesse` (5 m/s avec les valeurs de départ), et non celle que R7 tirerait de son attribut `vitesse`. C'est voulu : R68 dit « tous ses déplacements », et lire l'attribut violerait R73. Sa vitesse du moment, au numérateur, est celle de l'état, comme pour tout joueur ; elle ne dépasse jamais 5 m/s, donc le rapport reste entre 0 et 1. L'attribut du geste est `gardien_provisoire.niveau` (R71). Exemple : un gardien qui relance en trottinant à 3 m/s a une part de course de 3 / 5 = 0,6 ; avec l'attribut à 50 (7 m/s) elle aurait valu 0,43.

R52. [É1] [AV, point 31, pour la valeur de `passe.vitesse_arrivee`] Passe au sol. Direction : celle de D, tournée de z1 × `passe.erreur_angle` × E degrés. Vitesse de départ : la « vitesse de frappe » ci-dessous, multipliée par (1 + z2 × `passe.erreur_vitesse` × E). Tirages du flux `physique`. (V : S11 ; exemple 1.)

**Vitesse de frappe (récrite le 2026-12-11, ballon naturel).** L'ancienne formule, racine(`passe.vitesse_arrivee`² + 2 × `ballon.frottement` × d), n'a plus de sens avec R12. Le principe ne change pas : le passeur frappe juste assez fort pour que le ballon, sans erreur, arrive à la distance d à la vitesse `passe.vitesse_arrivee`, sans dépasser `passe.vitesse_max`. Ce que le code doit faire :
- « vitesse à d pour un départ w0 » : rejouer les pas de R12 depuis w0 jusqu'au pas où le ballon atteint la distance d, et lire sa vitesse en ce point (formule « à l'intérieur d'un pas » de R12) ; 0 s'il s'arrête avant ;
- si `passe.vitesse_arrivee` ≥ `passe.vitesse_max`, ou si la vitesse à d pour un départ à `passe.vitesse_max` est au plus `passe.vitesse_arrivee` : la vitesse de frappe est `passe.vitesse_max` (passe très longue : le ballon arrive moins vite, ou s'arrête avant) ;
- sinon, recherche par moitiés, **trente tours exactement** : bas = `passe.vitesse_arrivee`, haut = `passe.vitesse_max` ; à chaque tour, milieu = (bas + haut) / 2 ; si la vitesse à d pour un départ au milieu est inférieure à `passe.vitesse_arrivee`, bas = milieu, sinon haut = milieu. La vitesse de frappe est « haut ». Le nombre de tours est fixe pour que le calcul soit le même sur toute machine ; aucun tirage.

Garantie demandée par la mission : une passe sans erreur arrive toujours à une vitesse contrôlable, au plus `passe.vitesse_arrivee`, donc sous `controle.vitesse_facile`. Estimé à la main avec la valeur proposée 9 m/s (le programme `calculs/ballon.py` fait foi) : départ à 12 m/s pour 10 m, 13,6 pour 15 m, 15,3 pour 20 m, 18,7 pour 30 m ; le plafond de 25 m/s est atteint vers 46 m ; la passe au sol la plus longue possible fait 72 m environ. Le renvoi du gardien après un but (R94) emploie cette même vitesse de frappe, sans erreur.

R53. [É1] Passe lobée, centre, dégagement. Point de chute : D, tourné autour du porteur de z1 × `passe.erreur_angle` × `passe.lobee_facteur_erreur` × E degrés, sa distance multipliée par (1 + z2 × `passe.lobee_erreur_distance` × E). Vitesse horizontale : `passe.lobee_vitesse`. Pour un centre, D = Z (R43). Pour un dégagement, D = le point à `degagement.distance` du porteur vers le centre du but adverse, et l'angle d'erreur de base est `degagement.erreur_angle`. (V : S14, S19, S21.)

R54. [É1] Tir. Trajectoire droite, à vitesse constante `tir.vitesse_plancher` + n(tir) × `tir.vitesse_etendue`, du ballon vers le point visé (R42), avec l'angle horizontal décalé de z1 × `tir.erreur_angle` × E degrés et l'angle d'élévation décalé de z2 × `tir.erreur_hauteur` × E degrés. Le point `franchit` est celui où cette trajectoire coupe le plan de la ligne de but : y (écart au centre du but, en mètres, avec le signe des Notations) et h (hauteur ; une hauteur négative est ramenée à 0). Si l'erreur fait partir le ballon dans une direction qui ne coupe jamais ce plan (réponse à P15), `franchit` reste vide, le tir est `non_cadre`, et le ballon suit sa ligne jusqu'à sa sortie (R63). Dans ce cas, la ligne `tir` est écrite au pas de cette sortie, qui est son `pas_fin` ; un contre (R55) ou une fin de période (R56) survenus avant gardent leur issue et leur pas. (V : S16 ; S42, qui rejoue l'exemple 2 avec des tirages imposés.)

R55. [É1] Tir contré. Si un joueur de champ autre que le tireur se trouve à `tir.rayon_contre` ou moins de la trajectoire, en un point où le ballon est à `ballon.hauteur_tete` ou moins, le premier rencontré contre le tir : issue `contre`. Le contre se cherche **pendant le vol, pas à pas** (réponse à P4), comme tout contact (R1, R10) : à chaque pas, sur le segment que le ballon parcourt, avec la position des joueurs à ce pas. Seul l'arrêt du gardien provisoire se calcule avec sa position au pas de la frappe (R69), parce que son plongeon est déjà compté dans sa portée. Le ballon devient libre, à l'arrêt, à `tir.rebond_contre` du contreur, dans la direction du tireur tournée de (U − 0,5) × `tir.eventail_contre` degrés. Le point `franchit` reste celui que la trajectoire aurait atteint. (V : S17.)

Précision du 2026-12-10 (reprise avant 1.4c ; choix du code de 1.4b, accepté). **Le rebond d'un contre est toujours tiré** : le tirage U de l'éventail est fait à chaque contre, même quand le tir est « sans erreur » ou à tirages imposés (ces mots ne valent que pour z1 et z2 du tireur). Ordre des tirages d'un contre, flux `physique` : un U d'égalité seulement si deux joueurs d'équipes différentes sont rencontrés au même point, puis le U du rebond. Le contreur devient le dernier joueur à avoir touché le ballon ; un ballon posé hors du terrain par le rebond est sorti (R63).

R56. [É1] Tir non contré : issue `cadre` si |y| < 3,66 et h < 2,44 (demi-largeur et hauteur du but), sinon `non_cadre`. Le classement ne dépend d'aucun gardien. Un tir cadré va à R69 ; un tir non cadré sort (R63). L'issue est fixée, et la ligne `tir` écrite, au pas où le ballon atteint le plan de la ligne de but, ou au pas du contre. Quatrième issue (réponse à P4) : si la période se termine pendant le vol, avant tout contre et avant la ligne de but, l'issue est `sans_suite` ; `franchit` garde le point que la trajectoire aurait atteint. Un tir a donc quatre issues : `cadre`, `non_cadre`, `contre`, `sans_suite`. (V : S16 ; S42.)

R57. [É1] [AV] Course au ballon libre. Cette règle fait courir un adversaire pour intercepter dès l'étape 1, alors que la défense est l'étape 2 : c'est une proposition, ajoutée au point 8 de « À VALIDER PAR RAPHAËL ».
- Temps d'accès d'un joueur J à un point Q : sa réaction + sa durée de course sur la distance x = max(0, distance de J à Q − `controle.rayon`). ~~Réaction = `anticipation.reaction_max` × (1 − n(anticipation)).~~ **Remplacé par la tâche 2.2e** : voir « Le temps de réaction (tâche 2.2e) » plus bas (0,7 s à anticipation 50, 0,6 à 0,8 s). Durée de course, avec a son accélération maximale et m sa vitesse maximale : racine(2x / a) si x ≤ m² / (2a) ; sinon m / a + (x − m² / (2a)) / m.
- Un joueur ne change de cible à cause d'une nouvelle trajectoire du ballon qu'une fois sa réaction écoulée depuis la frappe ou la déviation.
- Ballon au sol en mouvement : sa trajectoire prévue est découpée pas par pas, jusqu'à l'arrêt ou la sortie. Le point d'accès d'un joueur est le premier de ces points où son temps d'accès est au plus le temps que le ballon met à y arriver. Le partenaire visé y court (motif `reception`) ; sans point d'accès, il court vers le point d'arrêt. Tout adversaire de champ qui a un point d'accès y court (motif `interception`).
- Ballon lobé : le point d'accès est le point de chute. Y courent le partenaire visé, ou à défaut le partenaire au plus petit temps d'accès, et l'adversaire de champ au plus petit temps d'accès si ce temps est au plus la durée de vol restante + `chasse.marge_lobee`.
- Ballon libre à l'arrêt, ou en mouvement sans partenaire visé : dans chaque équipe, le joueur de champ au plus petit temps d'accès y court (motif `ballon_libre`).
- Ballon entre deux rebonds (réponse à P11) : il est traité comme un ballon lobé, et son point d'accès est sa prochaine retombée. Après la dernière retombée (R14), il roule : c'est la règle du ballon au sol.
- Trajectoire qui sort du terrain (réponse à P11) : le point visé est le point où la position au sol du ballon franchit la ligne. Pour un ballon au sol sans point d'accès, ce point remplace le point d'arrêt ; pour un ballon lobé dont la chute est hors du terrain, il remplace le point de chute.
- Dans tous ces cas, l'allure vaut 1, et le freinage de R8 ne s'applique pas. **Corrigé le 2026-12-11 pour le ballon en l'air : voir la précision datée plus bas (codée, tâche 2.1c), puis la variante proposée le même jour, en attente de Raphaël.** **Pour le ballon au sol : voir la variante 2.1e (2026-12-12), plus bas.**
(V : S22, S23 ; exemple 3.)

Précisions du 2026-12-10 (reprise avant 1.4c, par `design-technique` ; choix du code de la tâche 1.4a, acceptés par le CTO ; le code fait foi).
- **Qui calcule.** R57 est calculée par la Physique, à chaque pas, sur l'état du pas, après la Décision : elle remplace la cible, l'allure et le motif des joueurs qu'elle envoie au ballon (voir R87). Elle ne concerne que les joueurs qui décident ; un joueur figé ou au mouvement imposé ne court pas au ballon.
- **Le point d'accès est gardé.** Pour un ballon au sol en mouvement, le joueur cherche son point d'accès une fois sa réaction écoulée ; dès qu'il en a un, il le garde et y court jusqu'au bout. Il ne le recalcule que si la trajectoire change (nouvelle frappe, déviation, contrôle raté, contre) ou si le ballon a dépassé ce point sans qu'il l'ait eu. Raison : la formule du temps d'accès suppose un départ arrêté ; refaite à chaque pas pour un joueur déjà lancé, elle lui fait croire qu'il arrivera trop tard, et il renonce en route (constaté sur S22, au troisième pas, pour 0,01 s). En mots simples : un joueur parti couper une passe va jusqu'au bout.
- **Ce qui est refait à chaque pas.** Tout le reste : la trajectoire prévue du ballon ; le point d'accès d'un joueur qui n'en a pas encore, ou plus (calculé depuis sa position du pas, comme s'il partait arrêté, sa vitesse n'étant pas comptée) ; le point de chute d'un ballon lobé ; et, pour un ballon à l'arrêt ou sans partenaire visé, le joueur de chaque équipe au plus petit temps d'accès. Ce dernier peut donc changer d'un pas à l'autre.
- **La réaction.** Tant que sa réaction n'est pas écoulée, le joueur garde la cible de sa Décision ; ce qu'il lui reste de réaction compte dans son temps d'accès.
- **La formule reste une estimation du joueur** (réponse au point laissé « à préciser » à la retouche de la course) : avec le profil de R8 il arrive jusqu'à un dixième de seconde plus tôt qu'il ne l'estime. S22, mesurée : B6 coupe à u = 61,26 au pas 9 (annoncé « vers 61,3 »).
- **Pendant un tir** (choix de la tâche 1.4b, accepté à titre provisoire, point 29) : personne ne court au ballon. Un tir ne se contrôle pas (R58) ; chacun garde la cible de sa Décision jusqu'à l'issue du tir. Après un contre, le ballon est libre à l'arrêt et la course reprend.

Précision du 2026-12-11 (retouche après la relecture du CTO de la tâche 2.0a, par `design-technique` ; à coder par la tâche 2.1c, `tech-moteur-physique`). **On freine pour attendre un ballon en l'air.**
- **Le défaut.** Le point de chute d'un ballon lobé ne bouge pas, et le joueur y arrive presque toujours avant le ballon. « Sans freinage », il y arrive lancé, le dépasse, fait demi-tour, et recommence : il oscille autour du point au lieu d'y attendre. Le plan technique le dit de l'option `sans_freinage` : « faite pour rejoindre un ballon, jamais une cible fixe, sur laquelle le joueur oscillerait ». Constaté par le programme sur la variante « gardien, A10 et B4 » de S35 : au moment du duel, A10 et B4 n'étaient pas au point de chute.
- **La règle corrigée.** Tant que le ballon est **en l'air** (ballon lobé, ou ballon entre deux rebonds), la course d'un joueur vers son point d'accès (le point de chute, la prochaine retombée, ou le point de la ligne qui les remplace quand la chute est hors du terrain) se fait à l'allure 1 **avec le freinage de R8** (vitesse d'approche) : l'option `sans_freinage` du déplacement est fausse. Le joueur se pose exactement sur le point et y attend, à l'arrêt.
- **Ce qui ne change pas.** Qui court, vers quel point, à partir de quand (réaction), avec quel motif (`reception`, `interception`, `ballon_libre`) ; la formule du temps d'accès, qui reste l'estimation du joueur ; l'allure 1. Pour un ballon **au sol** (en mouvement ou à l'arrêt), la course reste sans freinage : le joueur rejoint le ballon lui-même, ou un point où le ballon passe en même temps que lui. Dès la dernière retombée (R14), le ballon roule : la course redevient sans freinage.
- **Un joueur déjà lancé** quand il change de cible suit le cas limite de R8 : si le point est trop près pour qu'il s'arrête, il le dépasse une fois, revient et se pose. Il n'oscille pas.
- **Ce que cela coûte.** Un joueur qui n'aurait pas été au point de chute avant le ballon y arrive plus tard qu'avant, puisqu'il freine. **Corrigé le 2026-12-11 après la tâche 2.1c : « un peu plus tard » était sous-estimé.** Mesuré sur le moteur : un joueur qui arrivait en même temps que le ballon le manque. `s14-longue`, graine 1 : A10 recevait un dégagement en pleine course au pas 231 ; il freine dès le pas 228, le ballon rebondit devant lui, et il ne le contrôle qu'au pas 264, soit 3,3 s plus tard. Centre du test `R53_Centre`, A9 à 6 m du point visé : au pas de la retombée (17) il est à 1,50 m du point au lieu de 1,35 m, le ballon repart à 9 m/s, et le centre passe de `recue` à `sans_suite`. D'où la variante ci-dessous, que cette phrase écartait à tort.
- **Rien de nouveau à trancher par Raphaël** : c'est l'application de sa réponse au point 21 (« arrêt net sur la cible ») à un cas que R57 avait laissé de côté. R57 elle-même reste au point 8.
- **Le calcul.** `python3 specs/moteur-de-match/calculs/chute_lobee.py`, depuis la racine du dépôt, joue les deux règles pas par pas : un joueur seul qui a 2,69 m à faire, puis la variante de S35. Il doit finir par « RÉSULTAT : aucun écart ». **Non lancé à l'écriture : à lancer par le CEO** (je n'ai aucun outil pour le faire). Ce qu'il contrôle : avec la règle corrigée, le joueur ne dépasse jamais le point, s'y pose avant le pas 29 et n'en repart pas ; avec l'ancienne, il le dépasse, et le programme retrouve les nombres affichés par `defense.py` le 2026-12-11 (duel en (100,63 ; 0), à 1,76 m). Ses lignes « À REPORTER » (taille du dépassement, nombre de traversées, pas de la pose) ne pouvaient pas se calculer à la main.
- **Ce qui change dans les situations.** S35, variante « gardien, A10 et B4 » seulement : voir « Les situations S29 à S38, revues ». Le reste de S35 ne change pas (A10 attend déjà au point de chute ; B4 n'a que 0,5 m à faire). Toute autre situation où un joueur court vers un ballon en l'air et tout match changent d'empreinte. **Liste rendue par la tâche 2.1c (graine 1, 3 situations sur 56)** : `s14-courte` (B11 freine sous une passe lobée, contrôle au même pas 420, 0,5 m plus court), `s14-longue` (A10 manque le dégagement, voir « Ce que cela coûte »), `s28` (B4 freine sous la relance lobée du gardien : contrôle au pas 68 au lieu de 69, 10 événements au lieu de 11) ; les quatre matchs de référence (graines 1, 42, 43, 2026). **Correction du 2026-12-11 : cette phrase citait aussi S39. C'était une erreur de rangement, pas une situation manquante.** S39 `reglage-non-lu` n'est pas un fichier de `jeu/donnees/situations/` et n'a pas d'empreinte à elle : c'est une manœuvre sur le match de graine 42 (`./simu match --graine 42` deux fois, avec deux tactiques ; voir sa ligne dans le tableau des situations). Elle est déjà comptée dans « tout match ». Son constat (les deux empreintes sont égales entre elles, et l'en-tête nomme les réglages non lus) ne dépend pas de R57 : il n'est pas à relire. Il est donc normal qu'aucun fichier `s39` n'existe dans `jeu/`.
- **À surveiller en 2.1c** (`tech-moteur-physique`) : le point de chute est recalculé à chaque pas (précision du 2026-12-10). S'il bouge d'un pas à l'autre par arrondi, un joueur posé fait des pas minuscules au lieu de rester immobile ; le dire dans le rapport si cela se voit dans une trame. **Réponse de la tâche 2.1c** : oui, mais invisible. Le dernier chiffre du point recalculé change, et le joueur posé le suit par pas de 7 × 10⁻¹⁵ m ; dans le journal, écrit au centimètre, il ne bouge pas. Rien à corriger.
- **Codé à la tâche 2.1c** (933 tests sur 933 ; `chute_lobee.py` lancé par le CEO : aucun écart). A10 seul, 2,69 m à faire : part au pas 4, posé au pas 16, à l'arrêt jusqu'au pas 40, aucun dépassement : les 41 lignes du tableau du programme sont retrouvées au millimètre.

**Variante proposée le 2026-12-11, validée par Raphaël le 2026-12-11 (à coder en 2.1d)** (demandée par le CTO après la tâche 2.1c, `memoire/seances/2026-12-11-etape-2-tache-2-1c/chef-cto.md`, point 3 ; écrite par `design-technique` ; à relire par `design-tactique` ; à coder par la tâche 2.1d, `tech-moteur-physique`, **seulement si Raphaël répond B**). La question posée à Raphaël : « Sur un ballon long, le joueur doit-il toujours freiner pour l'attendre au point de chute (A), ou l'attaquer en courant quand il arrive juste à temps (B, recommandé) ? » Tant qu'il n'a pas répondu, la règle en vigueur est la précision ci-dessus (A, codée). **On ne freine que si l'on estime arriver avant le ballon.**
- **La règle.** Tant que le ballon est en l'air, un joueur que R57 envoie vers son point d'accès (le point de chute, la prochaine retombée, ou le point de la ligne qui les remplace) fait un choix, **une seule fois, au pas où il prend ce point d'accès** :
  - **il attend**, s'il estime y arriver avant le ballon : il court à l'allure 1 avec le freinage de R8, se pose sur le point et y reste. C'est la règle de la tâche 2.1c, inchangée ;
  - **il attaque**, sinon : il court à l'allure 1 **sans freinage**, comme vers un ballon au sol. C'est la règle d'avant la tâche 2.1c.
- **L'estimation**, calculée dans l'état du pas du choix, avec ce que R57 calcule déjà. *Temps du joueur* : son temps d'accès de R57 vers ce point, soit ce qu'il lui reste de réaction (rien, le plus souvent : il ne prend son point qu'une fois sa réaction écoulée) + la durée de course de la formule sur x = max(0, distance du joueur au point − `controle.rayon`), depuis sa position du pas, comme s'il partait arrêté (sa vitesse n'est pas comptée : même convention que la précision du 2026-12-10). *Temps du ballon* : la durée de vol restante jusqu'à ce point, celle que R57 emploie déjà pour l'adversaire d'un ballon lobé (`chasse.marge_lobee`) ; entre deux rebonds, jusqu'à la prochaine retombée ; si la chute est hors du terrain, jusqu'au passage de la ligne. **Il attend si temps du joueur ≤ temps du ballon ; il attaque sinon.**
- **Le cas limite.** À égalité, il attend. La comparaison se fait à un milliardième de seconde près (temps du joueur ≤ temps du ballon + 10⁻⁹), comme la marge de calcul de R8 : une égalité ne dépend pas du dernier chiffre. Aucun réglage nouveau.
- **« Une seule fois ».** Le choix est gardé tant que le joueur court vers ce point d'accès. Il n'est **jamais** refait parce que le joueur a avancé, ni parce que le point recalculé à chaque pas change de dernier chiffre (constat de la tâche 2.1c). Il est refait seulement quand le joueur prend un **nouveau** point d'accès, c'est-à-dire dans trois cas, et dans ceux-là seulement : (a) la trajectoire change (nouvelle frappe, déviation, contrôle raté, contre) ; (b) le ballon a rebondi sans que personne l'ait joué : le point d'accès devient la retombée suivante ; (c) le joueur a cessé d'être celui que R57 envoie au ballon, puis l'est de nouveau (l'adversaire au plus petit temps d'accès peut changer d'un pas à l'autre) : il choisit au pas où il est renvoyé. Le moteur reconnaît « le même point » à ce qu'aucun de ces trois cas ne s'est produit ; il ne compare pas des coordonnées.
- **Ce que l'état retient** (modèle de données, section 5.1) : par joueur, son « choix de course au ballon en l'air », vide, `attend` ou `attaque`. Vide quand R57 ne l'envoie pas vers un ballon en l'air. La Décision ne le lit pas.
- **Ce qui ne change pas.** Qui court, vers quel point, à partir de quand, avec quel motif. Le ballon au sol : toujours sans freinage ; dès la dernière retombée (R14) le ballon roule et le choix s'efface. Un joueur qui attend et qui est déjà lancé suit le cas limite de R8. Le gardien provisoire visé par une passe lobée choisit comme tout joueur, avec sa vitesse et son accélération de R68.
- **Ce que cela donne, situation par situation.**
  - *S35, toutes variantes* : rien ne change par rapport à la tâche 2.1c. Chacun estime arriver avant le ballon et attend. Variante « gardien, A10 et B4 » : au pas 4, A10 et B4 estiment 0,92 s de course pour 2,70 s de vol restant. A10 au point de chute et B4 à 0,5 m : distance sous `controle.rayon`, temps du joueur nul. Le duel reste au pas 29, en (101 ; 0), à 1,42 m.
  - *Centre du test `R53_Centre`, A9 à 6 m du point visé, en (90 ; 0)* : au pas 4, A9 estime racine(2 × 5 / 4) = 1,58 s de course pour 1,37 s de vol restant (25,02 m à 15 m/s, moins 0,3 s) : **il attaque**. Sa course est celle d'avant la tâche 2.1c, trame pour trame : le centre **redevient `recue`**. La tâche 2.1d remet A9 à 6 m dans ce test et inverse le test `R57_CeQueCouteLeFreinage`. A9 à 2 m (mise en place d'aujourd'hui) : il estime 0,71 s, il attend, `recue` aussi.
  - *`s14-longue`* : A10 arrivait au point en même temps que le dégagement, et son estimation compte un départ arrêté : elle dépasse le temps du ballon, **il attaque**, et le contrôle doit revenir au pas 231 (graine 1). **Attendu, non calculé** : c'est une situation à onze contre onze avec tirages, que seul le moteur joue. À constater en 2.1d ; si A10 attend quand même, rendre à `design-technique` son temps estimé et le vol restant au pas du choix.
  - *`s28` et `s14-courte`* : B4 (relance lobée du gardien) et B11 contrôlent au même pas à un pas près avec ou sans freinage ; aucun constat écrit ne dépend de leur choix. À lire dans le journal en 2.1d : contrôle de B4 au pas 68 s'il attend, au pas 69 s'il attaque.
  - *Contrôle simple pour la tâche 2.1d* : une situation où tous attaquent retrouve son empreinte de la tâche 2.1b (`s14-longue` : `06e3.fc39.ded4` ; `s28` : `d0e8.c2ac.2b2b` ; `s14-courte` : `4a6a.ddb3.8a01`) ; une situation où tous attendent garde celle de la tâche 2.1c. Une troisième empreinte veut dire des choix mêlés : le rapport les liste. Les 53 situations inchangées en 2.1c doivent le rester. Tout match change d'empreinte.
- **Le calcul.** `python3 specs/moteur-de-match/calculs/chute_lobee.py`, section 4, joue les trois règles (ancienne, « toujours freiner », variante) sur S35 et sur le centre, A9 à 6 m, à 2 m, puis de 1 à 10 m. Il doit finir par « RÉSULTAT : aucun écart ». **Section 4 non lancée à l'écriture : à lancer par le CEO.** Il se contrôle sur le moteur : avec « toujours freiner », il doit retrouver les nombres du test `R57_CeQueCouteLeFreinage` (5,141, 5,201 puis 4,601 m/s aux pas 15 à 17 ; 1,50 m du point au pas 17). `s14-longue` et `s28` n'y sont pas rejouées (raison ci-dessus).
- **Limite connue, pour `design-tactique`.** La formule estime l'arrivée à `controle.rayon` du point, départ arrêté. Un joueur qui estime arriver un ou deux dixièmes de seconde avant le ballon attend, freine, et peut encore être en retard d'un pas ; un joueur qui estime arriver un dixième après attaque, et peut passer le point avant le ballon. Le tableau « de 1 à 10 m » du programme montre si un tel cas existe avec ce centre. S'il en reste un qui gêne, le remède est une marge en secondes dans la comparaison (un réglage à créer, `chasse.` quelque chose) : à `design-tactique` de le demander, je ne l'ai pas ajoutée.
- **Si Raphaël répond A** : ce bloc est retiré, la précision du 2026-12-11 reste seule, et le test `R53_Centre` garde A9 à 2 m.

**Variante 2.1e, ballon au sol en mouvement (écrite le 2026-12-12 par `design-technique` ; à relire par `design-tactique` ; à coder par la tâche 2.1e, étape 2, `tech-moteur-physique`).** Choix de Raphaël : « même règle que le ballon long ». Sources : la consigne du CTO (`memoire/seances/2026-12-12-etape-2-tache-2-2b/chef-cto.md`, section 4 et « Étape 1 ») et le diagnostic du match 42 (`memoire/seances/2026-12-12-etape-2-tache-2-1e/tech-moteur-physique-diagnostic.md`). Retenu par le CEO : un temps d'accès « lancé », la marge `chasse.marge_attente` appliquée à ce temps, un nouveau calcul du point quand le joueur se voit en retard.
- **Pourquoi pas la marge seule.** Le point d'accès au sol est le *premier* point où le joueur s'estime à temps : à ce point, son avance estimée est presque toujours de 0 à 0,1 s (diagnostic, point 2). Le défaut vient de l'estimation. En départ arrêté, elle est trop lente pour un joueur déjà lancé vers le point : il arrive 0,54 s trop tôt en moyenne et dépasse le point (cause A, 97 cas). Elle est trop rapide pour un joueur lancé à contresens : il arrive en retard (cause B, 77 cas). Une estimation juste corrige les deux causes, puis le choix « attendre ou attaquer » s'applique.
- **Le temps lancé (nouveau).** Pour un joueur J, pris dans l'état du pas (position et vitesse), et un point fixe Q, on rejoue R8 puis R9 pas par pas, sur une copie de J : cible Q, allure 1, vitesse et accélération maximales de J (celles de R68 pour le gardien provisoire). Aucune autre règle ne joue dans la copie : ni contact, ni autre joueur, ni R66. Le résultat est le nombre de pas n au bout duquel la copie est à `controle.rayon` ou moins de Q. n vaut 0 si J y est déjà. On arrête la copie après une limite N : le résultat est alors « jamais ».
  - *n_attaque(J, Q, N)* : la copie court sans freinage (« Course sans freinage », sous R8).
  - *n_attente(J, Q, N)* : la copie court avec le freinage de R8 (vitesse d'approche).
  - Le temps lancé vaut n × 0,1 s. La copie freine d'elle-même ce qui l'emporte à l'opposé ou de côté, accélère, plafonne et, en attente, freine pour se poser. Il n'y a aucune formule continue (leçon du 2026-12-10).
  - n_attente n'est pas toujours plus grand que n_attaque. En tournant, la vitesse voulue plus faible tue plus vite la vitesse de côté : A9 reconstruit met 13 pas en attente et 14 en attaque.
- **Retouche du 2026-12-12, après l'étape 2 (relecture du CTO, `memoire/seances/2026-12-12-etape-2-tache-2-1e/chef-cto-relecture.md`). Elle remplace les deux définitions ci-dessus pour la recherche du point, le choix et le filet.** Sur le lot de 100 matchs, le filet « en retard » s'est déclenché environ 98 fois par match au lieu de zéro. Il y avait deux défauts de règle :
  - **Défaut 1, l'élan ignoré (73 cas sur 95 dans le match 42).** Un joueur déjà à `controle.rayon` du point avait n = 0, même lancé à l'opposé. Il choisissait « attend », freinait, et sortait du rayon avant le ballon. Lancé à 5 m/s, il lui faut environ 2 m pour s'arrêter.
  - **Défaut 2, la copie qui tourne à 1,01 m (22 cas).** Une copie sans freinage peut passer près du point sans jamais y être vue, en fin de pas, à moins de 1 m. Le point était alors déclaré « jamais ». Le joueur rapide sautait les points proches et visait plus loin, vers son but.
  - **Le remède.** On ne demande plus « au bout de combien de pas la copie entre dans le rayon ». On demande **« où est la copie au pas k, quand le ballon arrive en Q_k »**. Chaque copie est jouée jusqu'au pas k, sans s'arrêter à sa première entrée.
    - *Là en attaque*, L(J, Q_k, k) : vrai si la copie sans freinage, au pas k, a le contact de R58 avec le ballon. Autrement dit, sa position de fin de pas k est à `controle.rayon` ou moins du segment parcouru par le ballon pendant le pas k : de Q_{k−1} à Q_k, et pour k = 1, de la position du ballon dans l'état du pas à Q_1.
    - *n_attente(J, Q, k)* : on joue la copie avec freinage. C'est le plus petit n, de 0 à k, tel que la copie est à `controle.rayon` ou moins de Q à **chaque** pas de n à k (le pas 0 est l'état du pas). Il vaut « jamais » si elle n'y est pas au pas k.
    - n_attaque n'est plus un nombre de pas : en attaque, on ne regarde que le pas k.
  - **Pourquoi la copie avec freinage règle le défaut 2.** Elle ne peut pas tourner autour du point. Sa vitesse d'approche baisse jusqu'à zéro sur Q. Sous `deplacement.vitesse_arret_net`, R8 lui donne d'un coup la vitesse voulue, droit vers Q, et elle se pose. Un point n'est donc plus rejeté parce que la copie en attaque tourne autour. Il n'est rejeté que si **aucune** des deux copies n'est là au pas k, c'est-à-dire si le joueur ne peut vraiment pas y être.
  - **Cohérence avec le contact de R58.** Elle est complète.
    - L est le test même de R58 au pas k : même segment du ballon, même position de fin de pas.
    - Une copie avec freinage à `controle.rayon` de Q_k au pas k est aussi à `controle.rayon` du segment du ballon, qui finit en Q_k.
    - Tout point accepté donne donc, dans la copie, le contact de R58 au pas k au plus tard. Un contact plus tôt reste possible, et c'est R58 qui le règle.
    - Ce que la copie ne compte pas : les autres joueurs, `controle.delai_passeur`, `controle.delai_apres_echec`, et le joueur que le ballon rencontre en premier.
    - *Option écartée* : la distance de Q au segment parcouru **par la copie** pendant le pas. Une copie qui croise Q au milieu du pas peut finir le pas à plus de `controle.rayon` du segment du ballon. Le point serait déclaré atteint, et R58 ne donnerait pas de contact. Ce n'est pas cohérent avec R58.
  - **Le temps lancé de la première version** (première entrée dans le rayon) ne sert plus qu'à l'exemple 3, où le joueur part arrêté en ligne droite.
- **Le point d'accès d'un ballon au sol en mouvement (changé ; retouché le 2026-12-12).** C'est le premier point Q_k de la trajectoire prévue (k ≥ 1, le nombre de pas que le ballon met à y arriver depuis l'état du pas) où le joueur est là au pas k : L(J, Q_k, k) est vrai, **ou** n_attente(J, Q_k, k) n'est pas « jamais ». *Première version, remplacée : le premier point où n_attaque(J, Q_k, k) n'est pas « jamais ».* La comparaison se fait en pas entiers, sans arrondi. La réaction ne s'y ajoute pas, puisque le joueur ne cherche son point qu'une fois sa réaction écoulée (précision du 2026-12-10). Le temps lancé remplace la formule pour cette recherche seulement. **La formule reste** pour choisir le joueur au plus petit temps d'accès (ballon libre, ballon lobé) et pour `chasse.marge_lobee`.
- **Qui choisit.** Tout joueur que R57 envoie vers le point d'accès d'un ballon au sol en mouvement : le partenaire visé (`reception`), les adversaires de champ (`interception`), et le joueur au plus petit temps d'accès d'un ballon en mouvement sans partenaire visé (`ballon_libre`), s'il court vers un point d'accès. Si le code le fait courir vers le ballon lui-même, c'est une cible qui bouge : rien ne change pour lui, il reste sans freinage, et le rapport de la tâche le dit. Le gardien provisoire choisit comme les autres. Un joueur figé ou au mouvement imposé ne choisit pas.
- **Quand le choix est fait, et refait.** Il est fait une seule fois, au pas où le joueur prend un point d'accès, comme en 2.1d. Il est refait seulement quand le joueur prend un **nouveau** point d'accès, c'est-à-dire dans quatre cas :
  - (a) la trajectoire change (nouvelle frappe, déviation, contrôle raté, contre) ;
  - (b) le ballon a dépassé le point sans que le joueur l'ait eu (règle du 2026-12-10) ;
  - (c) le joueur a cessé d'être envoyé au ballon par R57, puis l'est de nouveau ;
  - (d) **nouveau** : il se voit en retard (ci-dessous).
  Le choix n'est jamais refait parce que le joueur a avancé.
- **Le choix (retouché le 2026-12-12).** Au pas du choix, avec Q le point d'accès et k le nombre de pas du ballon jusqu'à Q :
  - **il attend** si n_attente(J, Q, k) n'est pas « jamais » et si n_attente × 0,1 + `chasse.marge_attente` ≤ k × 0,1 + 10⁻⁹ ;
  - sinon, **il attaque** si L(J, Q, k) est vrai ;
  - sinon, **il attend** : seule la course avec freinage le met là au pas k, sans avance. Ce troisième cas est nouveau. Il est rare : il faut que la copie en attaque passe à côté du point.
  Avec la valeur proposée (0,1 s), il attend s'il peut être posé à `controle.rayon` du point au moins un pas avant le ballon, **et y rester jusqu'au ballon**. S'il y arrive au même pas que le ballon (« juste à temps »), il attaque. Un joueur déjà dans le rayon mais emporté hors du point par son élan n'a plus n = 0 : son n_attente est le pas où il y revient pour de bon.
  - **Attendre** : il court vers Q à l'allure 1 avec le freinage de R8, se pose sur Q, qui est sur la trajectoire, et y reste jusqu'au contact (R58).
  - **Attaquer** : il court vers Q à l'allure 1 sans freinage, comme aujourd'hui.
- **Le déclencheur « en retard » (d) (retouché le 2026-12-12).** À chaque pas, avant de courir, un joueur qui garde le point d'accès Q d'un ballon au sol en mouvement compte r = le pas où le ballon doit atteindre Q (retenu au pas du choix) moins le pas en cours. Si r ≥ 1, on rejoue **sa course choisie** :
  - s'il attend, on vérifie que n_attente(J, Q, r) n'est pas « jamais » ;
  - s'il attaque, on vérifie que L(J, Q, r) est vrai, avec le segment du ballon retenu au pas du choix (de Q_{k−1} à Q).
  Si ce n'est pas le cas, il oublie Q, cherche au même pas un nouveau point et refait son choix. Sans nouveau point, il court vers le point d'arrêt, comme un partenaire sans point d'accès. *Première version, remplacée : n_attaque(J, Q, r) quel que soit le choix, ce qui déclenchait le filet pour tout joueur en attente dont la copie sans freinage dépassait le point.*
  - *Cible : zéro déclenchement.* La copie rejoue exactement la course du joueur : même cible, même mode, même état. Il garde donc son avance d'un pas à l'autre, et le filet ne joue que si autre chose le déplace (R66, une cible imposée, un mouvement imposé). Les 73 et 22 cas de la première version venaient de la règle, pas d'une telle cause.
  - *Est-il utile ?* Le diagnostic ne le montre pas. Ses 77 retards viennent de l'estimation faite au pas du choix, que le temps lancé corrige à la source. Avec une estimation juste, un joueur qui suit sa course vers un point fixe garde exactement son avance : sa copie au pas suivant refait la même course, un pas plus loin. Le déclencheur ne joue donc que si autre chose le ralentit (R9, R66, une cible imposée).
  - Avec l'ancienne estimation, il serait nuisible : A9 se verrait en retard dès le premier pas, et la formule lui redonnerait le même point.
  - Je le garde comme **filet**, parce qu'il coûte peu et qu'un joueur en retard court aujourd'hui vers un point déjà dépassé. Le calcul vérifie qu'il ne se déclenche jamais dans les quatre cas. La tâche de code compte ses déclenchements sur le lot de 100 matchs : s'il ne se déclenche jamais, il peut être retiré.
  - **Mesuré à l'étape 2 (première version)** : 126 991 déclenchements sur 1 300 matchs, environ 98 par match. Le filet reste, avec pour cible zéro. La consigne du CTO arrête la tâche de code s'il dépasse 1 déclenchement par match.
- **Le ballon à l'arrêt : avec freinage.** Le joueur que R57 envoie vers un ballon libre à l'arrêt y court avec le freinage de R8. Il se pose sur le ballon, et le contact a lieu dès qu'il est à `controle.rayon`. Il n'a pas de choix à faire. Il en va de même vers le point d'arrêt d'un partenaire sans point d'accès, qui est une cible fixe. Vers le point où le ballon sort du terrain, rien ne change : la course reste sans freinage, car le ballon mort arrête le jeu.
- **Le ballon en l'air (2.1d) : même estimation, recommandé.** Le choix de 2.1d prend la même forme : il attend si n_attente(J, point, N) × 0,1 + `chasse.marge_attente` ≤ temps du ballon + 10⁻⁹. Sinon il attaque : il n'y a ici ni recherche de point, ni troisième cas. Le temps du ballon est la durée de vol restante, inchangée. Il n'y a plus qu'une règle pour « attendre ou attaquer ».
  - *Retouché le 2026-12-12* : n_attente prend la définition retouchée (à `controle.rayon` du point à chaque pas de n à N). N est le pas pendant lequel le ballon touche le sol, soit la partie entière de (vol restant / 0,1) + 1. C'est ce que le code de l'étape 2 a retenu à la place de l'arrondi au-dessus ; les deux ne diffèrent que pour un vol tombant pile sur un pas.
  - *Pourquoi c'est sûr* : l'estimation compte le freinage. Un joueur n'attend donc que s'il peut freiner et être à temps, ce qui évite le défaut de `s14-longue` en 2.1c.
  - *Ce qui ne change pas* : S35 (A10 au point de chute, B4 à 0,5 m : n = 0, ils attendent) ; `R53_Centre`, A9 à 6 m attaque, A9 à 2 m attend (à constater, mêmes issues attendues).
  - *À constater par le moteur* : `s28` et `s14-courte`. B4 et B11 attaquaient en 2.1d (empreintes de 2.1b retrouvées). S'ils sont lancés vers le point de chute, le temps lancé peut les faire attendre. Le rapport donne alors leur n_attente et le vol restant, et dit si le contrôle de B4 passe du pas 69 au pas 68. `s14-longue` : A10 arrive en même temps que le dégagement, il doit attaquer ; s'il attend, il faut arrêter et rendre ses deux nombres.
  - Si `design-tactique` ou le CTO préfère ne pas toucher à 2.1d, la variante au sol s'applique seule, sans autre changement.
- **Ce que l'état retient** (modèle de données, 5.1). Par joueur : son « choix de course au ballon » (vide, `attend` ou `attaque`), pour un ballon au sol en mouvement comme pour un ballon en l'air ; et, pour un ballon au sol, le pas où le ballon doit atteindre son point d'accès (pour le déclencheur d). **Ajouté par la retouche du 2026-12-12** : pour un ballon au sol, le point où est le ballon un pas avant son point d'accès (Q_{k−1}, ou la position du ballon dans l'état du pas si k = 1), début du segment testé par L dans le déclencheur. La Décision ne les lit pas, le journal non plus.
- **Ce qui ne change pas.**
  - Qui court, avec quel motif, à partir de quand.
  - Le point gardé, sauf le cas (d).
  - La formule de R57 hors de la recherche du point au sol.
  - Le contact de R58, testé sur la position de fin de pas : la cause C (6 cas) n'est pas traitée.
  - Les passes coupées au pas de la frappe (291 cas) : c'est une autre tâche.
  - Le moteur factice et `mathematiques.json`.
- **Coût du calcul.** Une copie de joueur jouée au plus k pas pour chaque point candidat, et seulement quand le joueur cherche un point. Le déclencheur ajoute une copie de r pas par joueur et par pas. **Après la retouche** :
  - deux copies par point candidat, chacune jouée jusqu'au pas k sans arrêt anticipé ;
  - pour le déclencheur, une seule copie, celle de sa course.
  Le raccourci du code reste exact : si la copie ne peut pas couvrir la distance en k pas, même à la plus grande de sa vitesse de départ et de sa vitesse maximale, la réponse est « jamais ». Pour L, la distance à couvrir se mesure **au segment du ballon**, pas à Q. La durée du lot est à mesurer ; l'optimisation revient à `tech-performance`, après la retouche (relecture du CTO, point 3).
- **Réglage nouveau.** `chasse.marge_attente` vaut 0,1 s (proposé par le calcul ci-dessous). Plage de 0 à 1 s ; une valeur négative est refusée avant le match.
- **Ce que Raphaël verra (À VALIDER PAR RAPHAËL, point 40). Corrigé le 2026-12-12.**
  - *La prévision fausse.* J'avais écrit que le joueur « attaque le plus souvent ». Le code de l'étape 2 a compté **611 « attend » sur 840**.
  - *L'explication.* Elle n'est pas prouvée. La plupart de ces « attend » étaient des n = 0 : un joueur déjà à 1 m du point, dont l'élan n'était pas compté (défaut 1). Les presseurs sont souvent dans ce cas (distance médiane 0,77 m).
  - *Ce que la retouche change.* Ces joueurs n'attendent plus s'ils ne peuvent pas rester sur le point. Ils attaquent, ou visent un point plus loin.
  - *Je n'écris aucune nouvelle proportion.* La part de « attend » et de « attaque » est à mesurer par la tâche de code, motif par motif (`reception`, `interception`, `ballon_libre`), comme la consigne du CTO le demande.
  - *Ce qui reste sûr.* Un joueur attend s'il peut être posé sur la trajectoire au moins un pas avant le ballon et y rester (A9 reconstruit, S22, S23). Il attaque s'il arrive juste à temps (B11 reconstruit). Il ne dépasse plus le ballon.
  - *Mesure du match 42 (première version).* Les interceptions ne baissent pas en nombre (561 → 689). Ce qui baisse, c'est le temps passé à courir vers le ballon (motif `interception` : −37 %), avec 15 → 40 buts. Si la retouche ne ramène pas les buts sous deux fois ceux de main, la tâche de code s'arrête (consigne du CTO).
  - *La minute 0:12 du match 42 n'existe plus* : le match change dès le pas 20.
- **Ce que cela donne** (pas par pas, attributs à 50 ; B11 et A9 sont des reconstructions, le journal du match 42 ayant été effacé) :
  - *B11, pas 124 (cause A)* : il est lancé à 3,5 m/s vers son point, à 4,9 m ; le ballon arrive au point au pas 14.
    - Ancienne règle : temps de départ arrêté 1,396 s, temps lancé 0,8 s. Il passe le point et se trouve à 2,38 m quand le ballon y passe (diagnostic : 2,43), sans contact.
    - Variante : le point du pas 14 a 6 pas d'avance, mais ce n'est plus le premier. Le point d'accès est celui du pas 11, 2,83 m plus tôt sur la trajectoire : temps arrêté 1,53 s, lancé 1,1 s en attaque, 1,1 ou 1,2 s en attente. Il **attaque**, et touche le ballon au pas 11, à 0,63 m du point.
  - *A9, pas 1474 (cause B)* : il est lancé à 4,0 m/s à l'opposé de son point, à 2,69 m ; le ballon y arrive au pas 12.
    - Ancienne règle : temps arrêté 0,92 s, lancé 1,8 s (le diagnostic mesurait 1,80). Il est à 3,00 m du point quand le ballon passe, sans contact.
    - Variante : le point du pas 12 n'est plus un point d'accès (18 pas pour 12). Le point d'accès est celui du pas 15, 2,75 m plus loin dans le sens de sa course : lancé 1,4 s en attaque, 1,3 s en attente. Il **attend** (1,3 + 0,1 ≤ 1,5), et touche le ballon au pas 15, à 0,38 m du point.
  - *S22* : ancien point u = 61,97 au pas 9, où son temps lancé serait 0,6 s (3 pas d'avance).
    - Variante (en comptant que B6 ne court qu'à partir du pas 2 : la photo du pas 1 montre encore le ballon tenu) : même point d'accès u = 61,97 au pas 9 ; lancé 0,6 s en attaque comme en attente, pour 0,8 s de ballon. Il **attend**, avec freinage, deux pas d'avance, et touche le ballon au pas 9, à 0,42 m du point. Le ballon roule à 11,46 m/s ; la chance du contrôle reste 0,70.
    - B6 coupe toujours vers 12,0 m du départ. Le constat de S22 (une interception, avec les lignes `controle`, `passe` et `possession`) ne change pas ; la ligne du tableau garde « vers 11,5 mètres ». Seule la course change : B6 freine et se pose au lieu de passer lancé.
  - *S23* : même point (le ballon du pas 4, à 0,78 m de A10), temps lancé 0 ; il **attend**. La course est identique à l'ancienne : 5 cm vers le ballon, à cause de la limite d'accélération. Le contact a lieu au pas 4, et la fourchette des ratés ne change pas. Après un contrôle raté, le joueur va au ballon arrêté **avec freinage** : la suite peut glisser d'un pas.
  - *Exemple 3* (le défenseur le plus proche, à l'arrêt, réaction 0,3 s) : temps lancé 2,10 s au cran 1 et 1,50 s au cran 5, au lieu de 2,15 et 1,56. Le constat C4 ne change pas.
    - **Écart trouvé, hors 2.1e** : l'exemple 3 compte encore la passe de 15 m avec l'ancien ballon (13,75 m/s, 1,17 s). Avec le ballon naturel, elle met 1,35 s (S11). Les libertés deviennent 0,80 et 0,21 s avec la formule, 0,75 et 0,15 s avec le temps lancé. Le texte de l'exemple n'est pas corrigé ici.
- **Valeurs calculées par le programme** (`python3 specs/moteur-de-match/calculs/course_sol.py`, lancé par le CEO le 2026-12-12 : « RÉSULTAT : aucun écart » ; sortie dans `calculs/course_sol-sortie.txt`). Elles font foi. **Correction du 2026-12-12** : en codant, `tech-moteur-physique` a relevé que le calcul faisait courir B6 dès le pas 1 de S22, alors que le moteur ne le fait courir qu'au pas 2 (photo du pas 1 : ballon encore tenu). Le CEO a corrigé `cas S22` du programme ; le moteur et le programme concordent au centimètre (point pas 9, u = 61,97, attend, contact pas 9, 0,42 m).
  - B11 : point au pas 11 ; lancé 11 pas en attaque, au moins 11 en attente ; attaque ; contact au pas 11 à 0,626 m ; ancienne règle à 2,378 m.
  - A9 : point au pas 15 ; lancé 14 pas en attaque, 13 en attente ; attend ; contact au pas 15 à 0,380 m ; ancienne règle à 2,999 m.
  - S22 : point u = 61,97 au pas 9 ; lancé 6 pas en attaque et en attente pour 8 pas de ballon ; attend ; contact au pas 9 à 0,419 m ; ballon à 11,46 m/s ; ~~chance 0,70~~ **(tâche 2.2g : chance de rater voisine de 0,006, surprise 0)**.
  - S23 : point au pas 4 ; lancé 0 ; attend ; contact au pas 4, A10 en u = 59,95 avec les deux règles.
  - Exemple 3 : 18 pas et 12 pas de course (2,10 s et 1,50 s avec la réaction) ; 2,15 s et 1,56 s avec la formule.
  - Marge 0 / 0,1 / 0,2 / 0,3 s (**ligne S22 corrigée le 2026-12-12** : elle disait « attend / attaque / attaque / attaque », alors que la sortie du programme et le code donnent ce qui suit) :
    - S22 : attend / attend / attend / attaque ;
    - A9 : attend / attend / attend / attaque ;
    - S23 : attend / attend / attaque / attaque ;
    - B11 : attend / attaque / attaque / attaque.
    Avec 0,1 s, chaque cas touche le ballon. À 0, B11 attendrait alors qu'il arrive au même pas que le ballon, ce qui est contraire au choix de Raphaël ; à 0,3 s, A9 n'attendrait plus. **Valeur proposée : 0,1 s.**
- **Valeurs de la retouche du 2026-12-12** (même programme, sections 1 à 4 « retouche », 6, 7 et 8), **lancé par le CEO le 2026-12-12 : « RÉSULTAT : aucun écart »** (A9 reste au pas 15). Elles font foi.
  - *B11, A9, S22, S23 : rien ne doit changer.* Point, choix, pas du contact et distance au point sont ceux des lignes ci-dessus. Le filet ne se déclenche pas.
    - B11 : là en attaque au pas 11, n_attente 11, attaque.
    - A9 : n_attente 13, attend. **C'est la valeur la plus fragile.** En virage, la copie avec freinage pourrait être là au pas 14 vers le point du pas 14. Le point d'A9 avancerait alors d'un pas, et il attendrait sans avance (troisième cas). Si le programme le trouve, il faut me renvoyer la sortie.
    - S22 : là en attaque au pas 9, n_attente 6, attend.
    - S23 : là en attaque, n_attente 0, attend.
  - *Ligne « Marge »* : inchangée par la retouche. Le programme contrôle désormais les quatre lignes.
  - *Défaut 1* (cas 6) : un joueur en (0 ; 0,77), lancé à 5 m/s à l'opposé, avec un ballon à 8 m/s qui arrive au point au pas 6.
    - Première version : n = 0, « attend », hors du rayon quand le ballon passe, et le filet se déclenche.
    - Retouche : ce point n'est plus un point d'accès. Le nouveau point est plus loin, avec un contact au plus tard à ce pas et aucun déclenchement du filet.
    - Sortie du programme : première version, point au pas 6, n = 0, « attend », à 2,51 m du point quand le ballon y passe, filet 5 fois. Retouche : point au pas 26 (là en attaque ; n_attente : jamais), « attaque », contact au pas 26, filet 0 fois.
  - *Défaut 2* (cas 7) : le programme **cherche** un joueur dont la copie en attaque passe à moins de 1,05 m du point sans y entrer en 25 pas.
    - Première version : le point est rejeté.
    - Retouche : la copie avec freinage y est au pas 25, et le point est gardé. Le contact a lieu au plus tard au pas 25, sans déclenchement du filet. Sortie du programme : cas trouvé, joueur en (−2,50 ; −1,59) lancé à 7 m/s, Q en (0 ; 0), ballon au pas 25 ; première version, au plus près à 1,006 m, Q rejeté ; retouche, n_attente 20, « attend », contact au pas 25, filet 0 fois.
    - Si aucun cas n'est trouvé, le programme le dit par un écart.
- **Tests à écrire par le développeur (tâche 2.1e, étape 2).**
  1. *Temps lancé, départ arrêté* : 7,80 m en 18 pas, 4,20 m en 12 pas (exemple 3).
  2. *Temps lancé, contresens* (A9 reconstruit) : 18 pas vers l'ancien point, alors que la formule dit 0,92 s.
  3. *S22* : point u = 61,97 au pas 9, attend (freinage), contact au pas 9, ~~chance 0,70~~ **(tâche 2.2g : chance de rater voisine de 0,006)**.
  4. *S23* : contact au pas 4, A10 en u = 59,95, fourchette des ratés inchangée.
  5. *Un receveur en avance se pose et attend* (A9 reconstruit) : choix `attend`, contact au pas 15 à 0,38 m.
  6. *Un receveur juste à temps attaque* (B11 reconstruit) : point au pas 11, `attaque`, contact au pas 11. Avec l'ancienne règle, il est à 2,38 m sans contact.
  7. *Ballon à l'arrêt* : un joueur à l'arrêt envoyé vers un ballon immobile à 5 m s'y pose sans jamais le dépasser.
  8. *Choix gardé* : dans S22, le choix reste `attend` à chaque pas jusqu'au contact. (**Corrigé le 2026-12-12** : le texte disait `attaque`, contraire à la règle et au calcul ; le code teste `attend`.)
  9. *Déclencheur* : il ne se déclenche ni dans S22, ni dans B11, ni dans A9. Il se déclenche si, après le choix, on ramène le joueur de force à 10 m de son point : nouveau point au même pas.
  10. *2.1d sous la même estimation* : S35 inchangée ; `R53_Centre` : A9 à 6 m attaque, à 2 m attend.
  11. *Empreintes et lot de 100 matchs* : comme la consigne du CTO. On y ajoute le compte des déclenchements de (d) et la répartition A, B, C du diagnostic.
  12. *Élan compté (retouche, défaut 1)* : le cas 6 du programme. Le joueur en (0 ; 0,77), lancé à 5 m/s à l'opposé, ne prend pas le point du pas 6. Il prend le point rendu par le programme, avec le choix rendu. Le filet ne se déclenche pas.
  13. *Copie qui tourne (retouche, défaut 2)* : le cas 7 du programme, aux position et vitesse rendues par la sortie. Le point est gardé, et la copie avec freinage y est au pas 25.
  14. *Troisième cas du choix* : un joueur dont seule la copie avec freinage est là au pas k, sans avance, choisit `attend`. Le test est écrit sur la fonction du choix seule : « là en attaque » faux, n_attente = k, marge 0,1 s, la réponse est `attend`. Le programme ne donne pas de cas joué.
  15. *Filet* : il ne se déclenche dans aucun des tests 3 à 6, 12 et 13. Sur le lot, son compte est rendu à part, avec les choix « attend » et « attaque » par motif (consigne du CTO).
  - *Attention* : `diagnostic_passes_sol.py` reconstruit le point avec la formule en départ arrêté. Après 2.1e, il classerait mal les causes A et B. Il faut l'adapter, ou que le journal écrive le point d'accès : c'est à la Technique de choisir.

**Au plus k adversaires vers une passe au sol (2026-12-12 ; proposition `propositions/2026-12-12-joueurs-au-ballon.md`, sujet 1, acceptée par le CTO avec le filtre « avant le receveur » ; reportée par `design-technique` ; à coder par la tâche 2.2, étape 3, `tech-moteur-physique`, commit 2 ; point 42).** Elle remplace la dernière phrase du point « Ballon au sol en mouvement » de R57 (« Tout adversaire de champ qui a un point d'accès y court »). Rien d'autre de la variante 2.1e ne change.
- **Le défaut.** La variante 2.1e cherche le point d'accès sur toute la trajectoire prévue, jusqu'à l'arrêt du ballon. Un ballon qui s'arrête finit toujours par être rejoint : presque tout le bloc a un point, et tout le bloc court. Dans la passe type du calcul, les dix adversaires courent, et leurs dix points sont **après** le contact prévu du receveur : le ballon n'y arrive que si le receveur le rate. Hypothèse du CTO, à prouver par les compteurs ci-dessous : si la coupe échoue, il n'y a plus de bloc, d'où la hausse des tirs.
- **Champ.** Le ballon au sol en mouvement qui a un partenaire visé, motif `interception`. Les autres cas ne changent pas : le partenaire visé seul court (`reception`) ; ballon libre, un joueur par équipe (`ballon_libre`) ; ballon lobé, un adversaire au plus (`chasse.marge_lobee`).
- **Les candidats.** À chaque pas, les adversaires de champ du passeur qui décident, dont la réaction est écoulée, qui ont un point d'accès selon la variante 2.1e retouchée (gardé d'un pas précédent ou trouvé à ce pas), **et dont le point passe le filtre** :
  - *Le filtre « avant le receveur ».* Est candidat seulement l'adversaire dont le point d'accès a une abscisse sur la trajectoire **strictement inférieure** à celle du point d'accès du partenaire visé (son « contact prévu »), pris dans l'état du pas. Si le visé n'a pas de point d'accès (passe trop forte, ou visé encore dans sa réaction), il n'y a pas de filtre.
  - *L'abscisse sur la trajectoire* d'un point Q_k est la distance que le ballon parcourt, sur sa trajectoire prévue, de son départ (frappe, déviation, contrôle raté ou contre : le début de la trajectoire en cours) jusqu'à Q_k. Ce n'est **pas** le u du repère d'équipe (Notations). Les deux points comparés sont sur la même trajectoire, puisqu'un point gardé est oublié quand la trajectoire change. On compare des abscisses, pas des pas : après l'arrêt du ballon, plusieurs pas ont la même abscisse, et un point situé au même endroit que celui du visé n'est pas « avant » lui.
  - *Pourquoi.* Par R58, le receveur touche le premier ; un point situé après le sien n'est jamais atteint, sauf s'il rate, et la règle du ballon libre prend alors le relais. Le filtre seul ne suffit pas (visé sans point ; 3 ou 4 points avant le receveur dans un milieu chargé) : k garde le plafond.
  - *À chaque pas.* Le filtre est refait à chaque pas, comme le classement. Le point du visé ne change que dans les cas (a), (b) et (d) de 2.1e. Un adversaire qui court et dont le point n'est plus avant celui du visé cesse d'être candidat : il reprend la cible de sa Décision (« Les autres », ci-dessous), et son choix est refait s'il redevient candidat (cas (c)).
- **Le classement**, dans cet ordre :
  1. le pas où le ballon atteint leur point d'accès, en pas absolus, le plus petit d'abord (« le premier au ballon ») ;
  2. à égalité, celui qui court déjà (motif `interception` dans l'état du pas, pour la même trajectoire) ;
  3. à égalité, la distance du joueur à son point d'accès dans l'état du pas, la plus petite d'abord ;
  4. à égalité, le plus petit numéro.
  On ne compare pas les n_attente : ils disent quand un joueur est posé, pas quand le ballon arrive.
- **Ceux qui courent** : les `chasse.k_interception` premiers du classement. Chacun suit la variante 2.1e sans changement (choix attendre ou attaquer, filet).
- **Pas d'aller-retour.** Un joueur qui court n'est remplacé que par un candidat dont le pas est **strictement** plus petit (critère 2). Le pas du point d'un joueur qui court est fixe (point gardé) : le plus grand pas parmi ceux qui courent ne peut que baisser. Le nombre de remplacements par trajectoire est fini. Le filtre peut retirer un coureur, au plus une fois par changement du point du visé.
- **Les autres.** Un adversaire non retenu, remplacé ou écarté par le filtre garde ou reprend la cible de sa Décision du pas (placement corrigé par R77 et R78 ; pendant une passe il n'y a ni défenseur désigné ni couverture). Son « choix de course au ballon » est vidé. S'il est retenu plus tard : cas (c) de 2.1e, il choisit au pas où il est envoyé.
- **Le premier qui échoue.** S'il touche le ballon et rate, la trajectoire change, puis le ballon devient libre : règle du ballon libre. Si le ballon passe sans qu'il l'ait eu (cas (b) de 2.1e), il perd son point, le classement se refait, et le suivant peut partir : une seconde vague d'un joueur.
- **Réglage.** `chasse.k_interception` : **1, choisi par Raphaël le 2026-12-12 (« un seul, le plus rapide »)** (point 42). Joueurs ; entier de 1 à 10, refusé avant le match hors de ce domaine. À 10, sans filtre, on retrouve la règle d'aujourd'hui. Le filtre n'a pas de réglage : c'est une règle. Pour le test de non-régression, le code doit pouvoir l'éteindre **sans toucher au fichier de réglages** ; le moyen revient à la Technique.
- **Ce qui appuie k = 1.** Aucune source chiffrée (`recherche/` n'a rien sur le nombre de défenseurs qui attaquent une même passe). C'est le principe « un joueur attaque le ballon, les autres tiennent leur place », celui que le doc donne au jeu avec ballon (un défenseur face au porteur, R75 ; un en couverture, R79). Ordres de grandeur, « à vérifier » : 7 à 9,6 interceptions par équipe et par match (`03-duels-fautes-tacles.md`) ; 3,12 % des passes touchées par un adversaire en 0,4 s (R19). Incompatibles avec 6 300 « attaque » `interception` par match (2.1e).
- **Le calcul** (`python3 specs/moteur-de-match/calculs/joueurs_au_ballon.py`, section 1 ; première version lancée par le CEO le 2026-12-12 ; **section 1 retouchée avec le filtre, pas relancée : valeurs à confirmer par le CEO**). A6 en (0 ; 0) passe au sol à A10 en (20 ; 6) : 20,88 m à 15,68 m/s, arrêt au pas 101, contact de A10 immobile au pas 17.
  - *Sans filtre (sortie du 2026-12-12)* : 10 courent avant la règle ; k = 1 : B4 (point au pas 18) ; k = 2 : B4, B5 (pas 19). Les dix points sont après le contact de A10.
  - *Avec le filtre (à confirmer par le CEO)* : le point d'accès de A10 est au plus tard au pas 17 ; tous les points des adversaires sont au pas 18 ou après. **k = 1 : personne ; k = 2 : personne.** Le bloc garde sa forme ; si A10 rate, la règle du ballon libre envoie un joueur.
  - *Variante 1b (à confirmer par le CEO)* : B8 en (10 ; 3,8) et B9 en (14 ; 4,9), à moins d'1 m de la ligne, avant A10. Avec le filtre, **k = 1 : B8 ; k = 2 : B8, B9**. Abscisses, pas et choix : bloc « VALEURS À REPORTER » du programme.
- **Tests à écrire (développeur).**
  1. *k = 10 et filtre éteint* (avec `controle.rayon_surpris` = 1,0, sous R58) : l'empreinte des quatre matchs de référence et des 56 situations est identique à celle du commit des compteurs.
  2. *Variante 1b, filtre actif* : k = 1, seul B8 a le motif `interception` ; k = 2, B8 et B9.
  3. *Passe type, filtre actif* : personne n'a le motif `interception`, pour k = 1 comme pour k = 2.
  4. *Filtre sans point du visé* (fonction du filtre seule) : visé sans point d'accès, tous les adversaires qui ont un point sont candidats.
  5. *Filtre strict* (fonction seule) : un adversaire dont le point a la même abscisse que celui du visé est écarté.
  6. *Égalités* : même pas, celui qui court déjà reste ; même pas et aucun ne court, la plus petite distance ; même distance, le plus petit numéro.
  7. *Remplacement* : un candidat strictement plus tôt remplace celui qui court ; celui-ci reprend la cible de sa Décision au même pas, et son choix de course est vidé.
- **Compteurs du lot** (commit 1, avant la règle ; ils se lisent dans le journal : motifs des trames, `pas` et `pas_fin` des `passe` ; calcul dans le moteur ou par un script, au choix de la Technique).
  1. *Joueurs envoyés au ballon par passe au sol* : par `passe` au sol, le nombre d'adversaires de champ distincts qui ont eu le motif `interception` entre `pas` et `pas_fin`, et leur nombre maximal au même pas. Rendre la moyenne, le maximum et la répartition 0 / 1 / 2 / 3-4 / 5 et plus. Attendu après la règle : maximum au même pas au plus k ; le nombre distinct peut dépasser k (remplacements, seconde vague).
  2. *Tirs dans les 10 s après une coupe ratée* : une coupe ratée est une `passe` au sol d'issue `recue` pendant laquelle au moins un adversaire a eu le motif `interception`. On compte les `tir` de l'équipe du passeur dont le pas est dans ]`pas_fin` ; `pas_fin` + 100], chaque tir rattaché à la dernière coupe ratée qui le précède. Taux « tirs pour 100 coupes ratées », ventilé selon le nombre d'adversaires envoyés (1, 2, 3-4, 5 et plus), et le même taux pour les passes `recue` sans adversaire envoyé. L'hypothèse du CTO est prouvée si le taux monte avec le nombre envoyé, contredite s'il est plat.
  3. Aussi : le nombre d'« attaque » `interception` par match (6 300 en 2.1e), les tirs et les buts par match.
- **Empreintes.** Tout match change avec k = 1, et toute situation où plusieurs adversaires courent vers une passe. La tâche de code les liste.

**Réaction du gardien provisoire dans R57 : valeur fixe (écrit le 2026-12-11 ; à coder par une tâche séparée, avant la tâche 2.4).** Constat de la tâche 2.1b : quand R57 envoie le gardien provisoire au ballon (S26, la passe en retrait), sa réaction lit encore son attribut `anticipation`. C'est contraire à R73. **Ce que le code doit faire** : pour le gardien provisoire, n(anticipation) vaut `gardien_provisoire.niveau` / 100, la valeur que R71 lui donne déjà « pour tous ses attributs ». Réaction = `anticipation.reaction_max` × (1 − `gardien_provisoire.niveau` / 100) = 0,6 × (1 − 0,5) = **0,3 s, soit 3 pas**, la même pour les deux équipes. **À reprendre avec la tâche 2.2e** (retouche (a) du CTO) : la valeur fixe du gardien provisoire suit la réaction moyenne, 0,7 s soit 7 pas, quand cette tâche sera codée. Aucun réglage n'est créé. `gardien_provisoire.reaction` (0,35 s) ne sert pas ici : c'est le délai de son plongeon (R69), et il donnerait 4 pas. Sa vitesse et son accélération dans le temps d'accès sont déjà celles de R68 (tâche 2.1b). **Effet attendu** : aucune empreinte ne change tant que les gardiens des données ont `anticipation` à 50 ; la tâche le contrôle et, sinon, liste les empreintes changées. **Test** : donner 90 d'`anticipation` au gardien B1 ne change pas le journal de S26 (à ajouter au test « R68, R73, tâche 2.1b » qui le fait déjà pour `vitesse` et `acceleration`).

**Le receveur visé n'attend pas (tâche 2.2h, écrite le 2026-12-13 par le CEO ; à coder par `tech-moteur-physique`).** Constat de Raphaël (match 42, 1:27) et compte du CEO : depuis 2.2e, le partenaire visé attend lui aussi 0,7 s avant de changer de cible ; il continue son placement, s'écarte, et le ballon file derrière lui. Passes au sol coupées après avoir dépassé le point visé : 5 avant 2.2e, 51 sur 165 interceptions après. **Comportement réel** : le receveur désigné sait que la passe est pour lui ; il se déplace vers la ligne avant même que le ballon parte et ajuste sa course pour le rencontrer (`recherche/tactique/02-comportements-defensifs.md`, repère « le receveur vient au ballon »). **La règle** : la réaction de R57 et la surprise de R58 ne s'appliquent pas au partenaire visé par une passe, pour cette passe : il peut changer de cible dès le pas qui suit la frappe (reste de réaction nul). Tous les autres joueurs, partenaires compris, gardent la réaction de 2.2e. Rien d'autre ne change. Tests de sens : sur la passe de S11 ou d'une situation équivalente, le visé a le motif `reception` au pas P0 + 1 ; un partenaire non visé l'attend 7 pas. Compteur à ajouter au journal ou à `calculs/passes_coupees.py` : les passes perdues **derrière le receveur** (contact adverse au-delà du point visé) comptées à part des vraies interceptions.

**Le temps de réaction (tâche 2.2e, écrit le 2026-12-13 par `design-technique` sur la consigne du CEO, `memoire/seances/2026-12-13-passes-coupees-en-route/consigne-design-technique.md` ; à coder par `tech-moteur-physique`).** Elle remplace la phrase « Réaction = `anticipation.reaction_max` × (1 − n(anticipation)) » de R57 ; le reste de R57 ne change pas. **Rien n'a été lancé.**
- **Le comportement réel reproduit.** Un joueur ne peut pas partir vers un ballon avant de l'avoir vu partir ; il lui faut environ 0,65 à 0,75 s. Source « probable » : `recherche/tactique/03-passes-coupees-en-route.md`, repère 1 et question 2.1 (réaction simple mesurée en laboratoire : 0,65 s ; réaction à choix des défenseures : 0,715 à 0,78 s ; modèles publiés : 0,7 s). Repère 2 de la même fiche : la réaction commence à la frappe ; la raccourcir par l'anticipation est « sans source ».
- **Le défaut.** L'ancienne formule donne 0,3 s à anticipation 50 (tous nos joueurs) et **0 s** à 100. Diagnostic du CEO (`memoire/seances/2026-12-13-passes-coupees-en-route/diagnostic-ceo.md`) : avec 0,7 s, 167 des 321 passes coupées en route du match 42 demanderaient une course au-dessus de la vitesse de pointe réelle.
- **La formule.** Réaction R = `anticipation.reaction_moyenne` + `anticipation.reaction_ecart` × (1 − 2 × n(anticipation)), en secondes, avec n(anticipation) = anticipation / 100 (pour le gardien provisoire, `gardien_provisoire.niveau` / 100, précision ci-dessus). Valeurs de départ : **0,7 s** (sourcée) et **0,1 s** (**sans source**, point 44). R vaut 0,8 s à anticipation 0, 0,7 s à 50, 0,6 s à 100 : elle baisse quand l'anticipation monte, et n'est jamais nulle.
- **Les plages.** `anticipation.reaction_moyenne` : plus de 0 et au plus 2 s. `anticipation.reaction_ecart` : de 0 à `anticipation.reaction_moyenne`. Hors de ces plages, le match est refusé avant de jouer, en français. Les deux valeurs à 0,3 redonnent exactement l'ancienne formule (0,6 × (1 − n)) : ce réglage ne sert qu'au test de non-régression (test 1). L'écart égal à la moyenne est le seul cas où R vaut 0 (à anticipation 100).
- **En pas (leçon du 2026-12-10 : on compte en pas de 0,1 s).** Le joueur peut changer de cible au pas P0 + N, où P0 est le pas de la frappe ou du début de la trajectoire en cours, et N = plafond(R / 0,1 − 10⁻⁹) (le 10⁻⁹ évite qu'un arrondi de la machine fasse attendre un pas de trop). Pour R58, il est surpris aux N pas P0 à P0 + N − 1 (« le pas de la frappe comptant pour le premier », inchangé). Valeurs de départ, calculées à la main (arithmétique exacte, pas de trajectoire) :

  | anticipation | R | N | Avant 2.2e |
  |---|---|---|---|
  | 0 | 0,80 s | 8 | 0,60 s, 6 pas |
  | 25 | 0,75 s | 8 | 0,45 s, 5 pas |
  | 50 (tous nos joueurs) | 0,70 s | 7 | 0,30 s, 3 pas |
  | 75 | 0,65 s | 7 | 0,15 s, 2 pas |
  | 90 (B6 de S22) | 0,62 s | 7 | 0,06 s, 1 pas |
  | 100 | 0,60 s | 6 | 0 s, 0 pas |

  À noter : à cause des pas de 0,1 s, N ne prend que trois valeurs (8 sous 50, 7 de 50 à 99, 6 à 100). Le code peut garder sa forme actuelle (reste de réaction = max(0, R − écoulé)) s'il donne le même N, à 10⁻⁹ près ; le reste de réaction compté dans le temps d'accès reste en secondes.
- **Qui lit cette réaction, et ce qui change.**
  - *R57, `CourseAuBallon.cs` (ligne 225)* : **change** (formule et noms). Tous les joueurs qui décident, partenaire visé compris : la fiche mesure 0,65 s pour un signal attendu (réaction simple), ce qui est le cas du receveur ; un receveur qui « lit » la passe avant la frappe n'a pas de mesure. Valable après une frappe, une déviation, un contrôle raté ou un contre : un ballon qui change de route sans prévenir est une réaction à choix (0,715 à 0,78 s), la même valeur est prudente. Effets mécaniques, sans changer de règle : le ballon lobé disputé (`chasse.marge_lobee` compare un temps qui inclut la réaction) le sera moins souvent ; un ballon libre après un contrôle raté attend 7 pas avant que quelqu'un y coure.
  - *R58, joueur surpris, `LeBallonJoue.cs` (ligne 714, fonction `RayonDeContact`)* : **change**, puisque R58 dit « même test, même réaction ». Un joueur d'anticipation 50 reste surpris 7 pas au lieu de 3 : pendant 0,7 s, il ne touche que le ballon passé à `controle.rayon_surpris` (0,4 m) de lui. Cohérent avec la source (pas de geste avant d'avoir réagi). La phrase « soit 3 pas à 50 » de R58 se lit désormais « 7 pas ». À 100, il n'est plus « jamais surpris » : 6 pas.
  - *Lecture du réglage, `LeBallonJoue.cs` (ligne 78), `PhysiqueDuPas.cs` (ligne 60), `NomsDesReglages.cs` (ligne 46), `ReglagesDeLaDefense.cs` (lignes 32, 57, 87)* : **changent** : `anticipation.reaction_max` disparaît, les deux noms nouveaux prennent sa place, dans cet ordre (même ordre que `agents.json`). 197 valeurs au lieu de 196.
  - *R75, défenseur désigné, `LeDefenseurDesigne.cs` (ligne 103)* : **change**, même formule. Ce n'est pas une réaction à une frappe : le défenseur regarde le porteur depuis longtemps. Mais R75 n'emploie ce temps que pour **classer** les candidats (le plus petit temps d'accès) : la part commune (0,7 s) s'annule, seule compte la différence due à l'anticipation (0,2 s entre 0 et 100, au lieu de 0,6 s). Tant que tous les joueurs ont 50, le choix du défenseur désigné ne change pas. Garder la même formule évite deux définitions du temps d'accès. Retirer la réaction de R75 serait une règle nouvelle : à `design-tactique`, s'il le juge utile, je n'y touche pas.
  - *Gardien provisoire (précision ci-dessus, pas encore codée)* : quand elle sera codée, sa réaction vaut R avec n = `gardien_provisoire.niveau` / 100 = 0,5, soit **0,7 s, 7 pas** (et non plus « 0,3 s, 3 pas »). `gardien_provisoire.reaction` (0,35 s, délai du plongeon, R69, `TirEtGardien.cs`) **ne change pas** : ce n'est pas la même chose.
  - *`LePorteurDecide`* : ne lit pas la réaction aujourd'hui ; le passeur qui compare les temps d'arrivée viendra dans une autre tâche.
  - *Programmes `specs/moteur-de-match/calculs/`* : **changent** : `ballon.py` (constante `REACTION_MAX` ligne 64, et S22 ligne 486 : B6 réagit en 0,62 s, plus en 0,06 s) ; `chute_lobee.py` (`reaction_en_pas`, ligne 78 : lit `anticipation.reaction_max`, qui n'existe plus, il s'arrêterait en erreur) ; `defense.py` (ligne 418, même chose ; et le contrôle de la ligne 847, qui compare `REACTION_MAX` de `ballon.py` au fichier) ; `course_sol.py` (exemple 3, lignes 518 à 523, « réaction 0,3 s » écrite en dur ; S23, « point au pas 3 ») ; `joueurs_au_ballon.py` (`REACTION_PAS = 3` ligne 47, devient 7 : sections 1 et 2, dont la fenêtre « surpris » de la ligne 260) ; `diagnostic_passes_sol.py` (`REACTION=0.3` ligne 14, devient 0,7). **Ne changent pas** : `tir.py` (sa `REACTION` est celle du plongeon du gardien) et les autres programmes (`course.py`, `remise.py`, lecteurs de journal), qui ne lisent pas cette réaction. Les valeurs que ces programmes annonçaient (S22, S23, exemple 3, passe type, 360 directions) sont celles de l'ancienne réaction : à recalculer une fois les programmes retouchés, lancés par le CEO.
- **Tests à écrire (développeur).** Aucun test sur le nombre d'interceptions.
  1. *Non-régression* : `reaction_moyenne` = `reaction_ecart` = 0,3 (réglage changé par le test, pas dans le fichier) : l'empreinte des quatre matchs de référence et des 65 situations est celle d'avant la tâche. Si une situation à anticipation autre que 50 (S22) diffère, c'est un arrondi de la machine (0,6 × 0,1 contre 0,3 − 0,24) : le dire, avec le pas où les journaux se séparent.
  2. *La formule* (fonction seule) : R = 0,8 ; 0,7 ; 0,6 à anticipation 0, 50, 100 ; N = 8, 7, 6 ; pour chaque anticipation entière de 0 à 100, R > 0 et R ne monte jamais quand l'anticipation monte. Gardien provisoire (si sa précision est codée) : 0,7 s quelle que soit son `anticipation`.
  3. *Pas de départ avant la réaction* : passe au sol longue (30 m ou plus), un adversaire d'anticipation 50 à 3 m de la ligne, à mi-chemin entre passeur et receveur, avec un point d'accès dès qu'il peut le chercher, avant celui du receveur (filtre de « Au plus k adversaires »). La mise en place exacte est au développeur : il vérifie d'abord, à l'ancienne réaction, que l'adversaire part bien vers la ligne. Aux pas P0 à P0 + 6, son motif n'est jamais `interception` et sa cible est celle de sa Décision ; au pas P0 + 7, motif `interception`. Même scène, anticipation 0 : premier `interception` au pas P0 + 8 ; anticipation 100 : P0 + 6. Le partenaire visé de la même passe : premier `reception` 4 pas plus tard qu'avant la tâche (N passe de 3 à 7).
  4. *R58* : le test « R58, joueur surpris [2] » change pour sa partie « 100 d'anticipation » : le presseur à 0,77 m, derrière (180°) et à côté (90°), n'a **aucun** contact pendant 6 pas, même à 100 ; devant (0°), contact au pas 1 (dans ses jambes). Partie « anticipation 50 » : résultat inchangé (aucun contact derrière ni à côté dans les 0,4 s du test) ; le joueur est surpris 7 pas au lieu de 3, ce que le test vérifie en plus avec la fonction du rayon seule (0,4 m aux pas P0 à P0 + 6, 1 m au pas P0 + 7).
  5. *Réglages refusés* : `reaction_moyenne` à 0, négative ou au-dessus de 2 ; `reaction_ecart` négatif ou au-dessus de la moyenne : la situation est refusée avant de jouer, en français. 0,3 et 0,3 sont admis.
  6. *R75* : même scène de désignation, tous les candidats à 50 : même défenseur désigné qu'avant la tâche.
- **Tests existants dont les chiffres dépendent de l'ancienne réaction** (à reprendre ; les valeurs attendues viennent du moteur constaté ou des programmes relancés, jamais d'une estimation) : dans `TestsDesJoueursAuBallon.cs`, « au plus k [7] » (B8 à anticipation 0 : 8 pas au lieu de 6) et « R58, joueur surpris [2] » ; dans `TestsDuBallonJoue.cs`, tous ceux qui nomment un pas de départ ou de point d'accès après une frappe : S22 (B6, 1 pas devient 7, la coupe au pas 9 n'est plus acquise), S23, les tests 2.1c, 2.1d et 2.1e qui font partir A10 ou A9 « au pas 4 », le joueur « sans réaction (anticipation 100) » (ligne 851), le ballon dévié (ligne 1110, « 0,3 s »), S23 contrôle raté (« ne retente pas avant six pas » : le délai de R58 ne change pas, mais l'arrivée du plus proche, si). Pour les tests qui vérifient un autre mécanisme (freinage, choix attendre ou attaquer, filet), le développeur peut, au lieu de refaire les chiffres, fixer dans le test les deux valeurs à 0,3 (ancienne réaction) : le test garde son objet. Il dit lequel il a choisi pour chaque test.
- **Empreintes.** Changent : les quatre matchs de référence (`af5d.9893.72f2` pour la graine 42), toutes les situations où un ballon part (passe, centre, dégagement, renvoi), est dévié, contré ou mal contrôlé pendant que des joueurs décident, et l'empreinte des réglages. Ne devraient pas changer : les situations sans frappe ni ballon libre (porteur seul, ballon mort, fin de période sans passe en route). La tâche de code les liste dans `jeu/tests/references/empreintes-agents.json`, sans prévoir de résultat.
- **Ce que Raphaël vérifie.** Lire dans `jeu/donnees/reglages/agents.json` : `anticipation.reaction_moyenne` à 0,7 et `anticipation.reaction_ecart` à 0,1 ; `anticipation.reaction_max` n'existe plus. Après le code : `./simu rejouer` sur une passe, le défenseur reste sur sa place pendant sept dixièmes de seconde après la frappe, puis part vers la ligne ; puis le CEO relance le diagnostic des passes coupées en route (signal, pas cible).

R58. [É1] Contrôle. Un joueur tente le geste `CONTROLER` au pas où un ballon libre, jouable du pied (R15), passe à `controle.rayon` ou moins de lui. Exceptions : le dernier joueur à avoir touché le ballon, pendant `controle.delai_passeur` pas ; un joueur qui vient de rater un contrôle, pendant `controle.delai_apres_echec` pas ; un tir ne se contrôle pas. Si plusieurs joueurs le peuvent au même pas, seul tente celui que le ballon rencontre en premier sur son segment. Ballon à l'arrêt (réponse à P15) : son segment est un point, et seul tente le joueur le plus proche du ballon ; à égalité stricte, la règle des égalités des Notations. (V : S11, S22.)

Précisions du 2026-12-10 (reprise avant 1.4c ; choix du code de 1.4a, acceptés par le CTO).
- **Qui déclenche le contrôle.** La Physique, au contact : tout joueur qui décide (motif non vide, autre que `impose`) tente le contrôle, sans que la Décision ait à écrire le geste `CONTROLER` (voir R87). Un joueur figé ne le tente pas, sauf si son intention porte ce geste.
- **Les deux délais, bornes comprises.** Le joueur est écarté du pas du contact (ou du contrôle raté) au pas « contact + délai », ce dernier compris. Avec la valeur de départ 5, il peut retoucher le ballon au sixième pas après le contact, pas avant.
- **Égalité.** Le tirage U d'égalité n'est fait que si le contact a vraiment lieu : ni un joueur rencontré plus tôt, ni une sortie qui passe devant ne coûtent un tirage.

**Contact d'un joueur surpris par la frappe (2026-12-12 ; proposition `propositions/2026-12-12-joueurs-au-ballon.md`, sujet 2, option (a), acceptée par le CTO ; reportée par `design-technique` ; à coder par la tâche 2.2, étape 3, `tech-moteur-physique`, commit 3 ; point 43).**
- **Le défaut.** L'ordre des opérations d'un pas (sous R1) fait partir le ballon du pied du porteur (opération 3), puis cherche le contact de R58 sur ce premier segment avec les positions d'après l'opération 4. La distance du segment à tout joueur est au plus sa distance au passeur. Un presseur à moins de `controle.rayon` touche donc le ballon à coup sûr, quelle que soit la direction de la passe, même dans son dos. Match 42 : 230 passes au sol sur 1 100 (20,9 %) touchées par un adversaire en 0,2 s, et 61 par un partenaire non visé. Repère réel : 3,12 % touchées par un adversaire en 0,4 s (R19, une source, « à vérifier »).
- **La règle.** Après une frappe (passe au sol ou lobée, centre, dégagement, renvoi), un joueur est **surpris** tant que R57 ne le laisse pas encore changer de cible pour cette frappe : même test, même réaction, `anticipation.reaction_max` × (1 − n(anticipation)), ~~soit 3 pas à 50~~ (ancienne réaction ; depuis la tâche 2.2e : 7 pas à 50, 8 à 0, 6 à 100), le pas de la frappe comptant pour le premier. Celle du gardien provisoire vaut 0,3 s (précision sous R57). Pour un joueur surpris, le rayon de contact de R58 est `controle.rayon_surpris` au lieu de `controle.rayon`. Le reste de R58 ne change pas : segment du ballon pendant le pas, position de fin de pas, premier rencontré, délais.
- **Jamais surpris** : le partenaire visé ; le passeur (déjà écarté par `controle.delai_passeur`) ; le gardien provisoire qui prend le ballon (R70) ; un joueur après sa réaction. Le tir n'est pas concerné (R55 : même défaut probable, signalé au CTO, non traité ici).
- **Réglage.** `controle.rayon_surpris` : **0,4 m**. Plage de 0 à `controle.rayon`, refusé avant le match hors de cette plage. À `controle.rayon` (1,0), on retrouve la règle d'aujourd'hui. 0,4 m est un raisonnement, pas une source : l'écart des pieds d'un joueur debout. Il se règle ensuite sur le repère R19 avec le compteur ci-dessous.
- **Ce que cela donne** (`calculs/joueurs_au_ballon.py`, section 2, lancée par le CEO le 2026-12-12, aucun écart ; section non retouchée depuis) :
  - presseur à 0,77 m, derrière (θ = 180°) ou à côté (θ = 90°) : plus de contact (aujourd'hui : contact au pas 1) ; devant, dans l'axe (θ = 0°) : contact au pas 1, comme aujourd'hui ;
  - part des 360 directions où le presseur touche en 0,4 s, passes de 10 m et de 20 m : 360 à 0,3 m ; 107 (29,7 %) à 0,5 m ; 63 (17,5 %) à 0,77 m ; 47 (13,1 %) à 1,0 m. Aujourd'hui : 360 partout ;
  - match 42, presseurs supposés répartis au hasard : environ 40 coupes au lieu de 230 (3,7 % des passes au sol). Ils ne le sont pas (le presseur vient souvent de face) : d'où l'option (b), ci-dessous ;
  - passe contrée par un presseur de face à 0,77 m (R59) : ballon à 14,87 m/s, ~~chance du contrôle 0,562~~ **(tâche 2.2g : chance de réussir 0,492, soit 0,508 de rater ; mesuré en S48 : 15,24 m/s, 0,5085)** ;
  - ~~à 100 d'anticipation, la réaction est nulle : le joueur n'est jamais surpris et touche tout ballon à 1 m. À 0, il reste surpris 6 pas.~~ (ancienne réaction ; depuis la tâche 2.2e : 7 pas à 50, 8 à 0, 6 à 100)
- **L'option (b)** (R37 ne compte plus, dans la fermeture f, l'adversaire au niveau du ballon ou derrière lui) reste dans la proposition : c'est une règle de Décision, à trancher par `design-tactique`, au vu du compteur ci-dessous. Défaut à corriger avant : f saute de 0,743 à 0 entre 89° et 90° ; une forme continue est demandée (CTO).
- **Compteur du lot** (commit 1). *Passes touchées au départ* : pour chaque passe (au sol et lobée, à part), le premier contact a-t-il lieu dans les 4 premiers pas (`pas_fin` − `pas` ≤ 3) ? Ventilé par équipe du toucheur, avec la distance passeur-toucheur au pas de la frappe et l'angle θ (0 = dans l'axe de la passe). Attendu : de 20,9 % à quelques % par un adversaire (repère 3,12 %), presque 0 par un partenaire non visé.
- **Tests à écrire (développeur).**
  1. `controle.rayon_surpris` = 1,0 : même empreinte qu'avant (avec le test 1 sous R57, « k = 10 et filtre éteint »).
  2. Presseur à 0,77 m, passe de 20 m, anticipation 50 : derrière (θ = 180°), aucun contact ; à côté (θ = 90°), aucun contact ; devant (θ = 0°), contact au pas 1. Avec 100 d'anticipation, contact au pas 1 dans les trois cas.
  3. Partenaire visé jamais surpris : S23 ne change pas (contact au pas 4, A10 en u = 59,95).
- **Empreintes.** Tout match change, et toute situation où un joueur est à moins d'1 m d'un passeur au moment de la frappe. La tâche de code les liste.

R59. [É1] **Récrite par la tâche 2.2g (2026-12-13) : la formule de p et la chute du ballon raté sont remplacées par la section « Le contrôle raté devient un geste », plus bas ; le texte d'avant est gardé pour mémoire.** Réussite d'un contrôle : p = bornerP(`controle.reussite_base` − `controle.perte_vitesse` × max(0, vitesse du ballon − `controle.vitesse_facile`) − `controle.perte_pression` × pression du joueur − `controle.perte_interception` (si le ballon est en mouvement et que le dernier joueur à l'avoir touché est un adversaire) − `controle.perte_rebond` (si le ballon est à plus de `controle.hauteur_rebond` du sol) + `controle.gain_technique` × (n(controle) − 0,5)). Tirage U du flux `physique` : réussi si U < p, et le ballon devient `tenu`. Sinon le contrôle est raté : le ballon devient libre, à l'arrêt, à `controle.rebond` du joueur, dans la direction U' × 360 degrés. Chaque tentative écrit un événement `controle`. La « vitesse du ballon » est sa vitesse horizontale. Si le point situé à `controle.rebond` du joueur est hors du terrain (réponse à P15), le ballon y est quand même posé : il est sorti (R63), et le dernier joueur à l'avoir touché est celui qui a raté son contrôle. (V : S23.)

Précisions du 2026-12-10 (reprise avant 1.4c ; choix du code de 1.4a, acceptés). **Direction du contrôle raté** : l'angle U' × 360 degrés se compte dans le repère du terrain, à partir de l'axe des x croissants, dans le sens inverse des aiguilles d'une montre ; il ne dépend ni de l'équipe, ni du sens d'attaque, ni de l'orientation du joueur. **Ordre des tirages** : U (réussite), puis U' seulement si le contrôle est raté. La « vitesse du ballon » est prise au point du contact.

**Le contrôle raté devient un geste (tâche 2.2g, écrit le 2026-12-13 par `design-technique` sur la consigne du CEO, `memoire/seances/2026-12-13-controles-rates/consigne-design-technique.md` ; plan du comité validé par Raphaël, `memoire/decisions/2026-12-13-controles-sans-source.md` ; à coder par `tech-moteur-physique`).** Cette section remplace, dans R59, la formule de p, la chute du ballon raté (« à l'arrêt, à `controle.rebond` du joueur, dans la direction U' × 360 degrés »), la phrase sur le point hors du terrain, et la précision « Direction du contrôle raté » du 2026-12-10. Le reste de R58 à R60 ne change pas : qui tente, les deux délais, l'événement `controle`, l'issue de la passe. **Rien n'a été lancé** : les valeurs de trajectoire viennent de `python3 specs/moteur-de-match/calculs/controle_rate.py` (nouveau), à lancer par le CEO.

- **Le comportement réel reproduit.** Un receveur perd parfois le ballon à son premier contact, et d'autant plus que le ballon arrive haut, vite, qu'un adversaire le serre ou qu'il n'a pas eu le temps de se préparer. Le ballon mal contrôlé ne s'arrête pas : il continue, ralenti et dévié (le « contrôle lourd » qui déclenche le pressing). Sources : taux Wyscout comptés par le CEO (`recherche/statistiques/04-passes-controles-choix.md`, « Comptes du CEO sur les données ouvertes », 1 826 matchs, niveau « probable ») pour la base et la hauteur ; **aucune source** pour la vitesse, la pression, la préparation, la technique et la course du ballon raté.
- **Les deux défauts.**
  - *Le plancher.* À attributs 50, sans pression, ballon au sol et lent, l'ancienne formule donne p = 0,95 : **5 % de ratés au mieux**, et `bornerP` interdit de faire mieux (`bornes.probabilite_max` = 0,95). Repère réel : 0,27 à 0,83 % sur une passe simple.
  - *Le malus d'interception.* `controle.perte_interception` (0,25) frappe tout ballon venu d'un adversaire, y compris le défenseur qui a lu la passe et s'est posé sur la ligne : 30 % de ratés au mieux pour lui. Match 42 : 43 % de reprises ratées.
- **Les quatre causes, toutes visibles dans la visionneuse.** Aucune autre n'entre dans le calcul.

  | Cause | Ce que le moteur lit, au point du contact | Ce qu'on voit à l'écran | Ampleur |
  |---|---|---|---|
  | 1. Hauteur | Hauteur du ballon > `controle.hauteur_rebond` (0,2 m, inchangée) : oui ou non | Le ballon est en l'air (hauteur affichée) | **Wyscout** |
  | 2. Vitesse | Vitesse horizontale du ballon, en m/s (R12, inchangé) | Le ballon traverse vite l'écran | **Sans source** |
  | 3. Pression | Pression de R35 sur le joueur (0 à 1), positions d'après l'opération 4 (inchangé) | Un adversaire à moins de 4 m | **Sans source** |
  | 4. Préparation | Part de sa réaction (R57, tâche 2.2e) qui n'est pas écoulée quand le ballon le touche | Le ballon vient d'être frappé ou dévié tout près de lui | **Sans source** |

  La technique du joueur (attribut `controle`) n'est pas une cause : elle multiplie la difficulté du geste. La course du joueur au contact (arrêté ou lancé) et l'orientation du corps ne sont **pas** retenues (quatre causes au plus ; l'orientation ne se voit pas dans la vue en pastilles).
- **La formule.** q est la chance de **rater**. Avec n(controle) = attribut `controle` / 100 :
  - H = `controle.facteur_aerien` si la hauteur du ballon dépasse `controle.hauteur_rebond`, sinon 1 ;
  - V = 1 + `controle.hausse_vitesse` × max(0, vitesse − `controle.vitesse_facile`) ;
  - P = 1 + `controle.hausse_pression` × pression ;
  - T = 1 + `controle.part_technique` × (1 − 2 × n(controle)) : 1,5 à 0, 1 à 50, 0,5 à 100 ;
  - **q_geste** = min(1 − `bornes.probabilite_min`, `controle.rate_base` × H × V × P × T) ;
  - **manque** (cause 4) = max(0, N − e) / N, où e = pas du contact − P0, P0 = le pas de la frappe ou du début de la trajectoire en cours (frappe, déviation, contrôle raté, contre : le même P0 que R57), et N = le nombre de pas de réaction du joueur (table de la tâche 2.2e : 7 à 50). manque = 0 pour le partenaire visé de la frappe en cours (il attend le ballon ; R58 : « jamais surpris ») ;
  - **S** = `controle.rate_surpris` × manque × min(1, vitesse / `controle.vitesse_facile`) (un ballon lent laisse le temps, même imprévu) ;
  - **q = min(1 − `bornes.probabilite_min`, 1 − (1 − q_geste) × (1 − S))**.
  
  Tirage U du flux `physique`, comme avant : **réussi si U < 1 − q**. q n'a pas de plancher : `bornerP` et `bornes.probabilite_max` ne s'appliquent plus au contrôle. Le gardien provisoire prend toujours le ballon sans tirage (R70).
- **Pourquoi cette forme.** Les taux Wyscout sont des rapports (« 5 à 8 fois plus ») : les causes 1 à 3 multiplient donc une base, au lieu de retirer des points. La cause 4 est d'une autre nature : sans le temps de réagir, le joueur ne fait pas de geste du tout, le ballon le frappe. Elle s'ajoute donc comme une seconde chance de rater, indépendante du geste. C'est elle qui remplace `controle.perte_interception` : le ballon « venu d'un adversaire » n'est plus pénalisé en soi ; l'adversaire touché dans les jambes dans les dixièmes qui suivent la frappe l'est (une fois sur deux au pas de la frappe), celui qui a eu le temps de partir et de se poser sur la ligne ne l'est pas.
- **Ballon à l'arrêt.** Proposition (point 46 d) : un ballon libre à l'arrêt (vitesse horizontale nulle, au sol ; la nature `ballon_libre` du journal) est pris **sans tirage**, toujours réussi. Raison : avec la chute physique ci-dessous, un ballon arrêté « raté » resterait sous le joueur, qui attendrait six pas au-dessus de lui ; cela ne se lit pas. Les flux de hasard en sont décalés (un tirage de moins par ballon arrêté).
- **Le raté physique.** Si le contrôle est raté :
  - le ballon reste libre, **au point du contact** (là où le code le pose déjà avant la tentative), au sol : hauteur 0, vitesse verticale 0, et il roule (R12 ; pour R14, ses rebonds sont finis), même s'il arrivait en l'air ;
  - sa vitesse horizontale est celle du contact, multipliée par `controle.vitesse_gardee`, et tournée de z × `controle.deviation` degrés, z étant un tirage du flux `physique` de même loi que z1 de R52 (loi normale, coupé à ±3). Angle positif : sens inverse des aiguilles d'une montre, repère du terrain (convention des Notations) ;
  - il parcourt son premier segment au pas suivant (au pas du raté, la trame le montre au point du contact) ;
  - c'est le début d'une nouvelle trajectoire : P0 de R57 = le pas du raté, comme aujourd'hui ; le dernier joueur à l'avoir touché est celui qui a raté ; `controle.delai_apres_echec` l'écarte, comme aujourd'hui ;
  - s'il franchit ensuite une ligne, c'est une sortie ordinaire (R63) : il n'y a plus de ballon « posé hors du terrain ».
  
  **Ordre des tirages** : U, puis z seulement si le contrôle est raté (à la place de U'). Avec `controle.deviation` à 30 degrés et z coupé à ±3, l'écart ne dépasse jamais 90 degrés : **un ballon raté ne repart jamais en arrière**.
- **Les valeurs de départ et leurs plages.** Hors de sa plage, une valeur fait refuser le match avant de jouer, en français.

  | Nom | Départ | Plage | D'où vient la valeur |
  |---|---|---|---|
  | `controle.rate_base` | 0,005 | 0 à 0,2 | **Wyscout, probable** : passe simple, 0,27 à 0,83 % ; milieu 0,55 %, arrondi. Limite : ce taux réel mêle receveurs libres et pressés ; notre base est celle d'un receveur libre |
  | `controle.facteur_aerien` | 5 | 1 à 20 | **Wyscout, probable** : passe haute contre passe simple, 5,3 fois (bornes hautes, 4,40 / 0,83) à 7,7 fois (bornes basses, 2,07 / 0,27). Un ballon lobé arrive à 15 m/s, donc V = 1,25 : en tout 6,25 fois, dans la fourchette |
  | `controle.hausse_vitesse` | 0,25 par m/s | 0 à 1 | **Sans source.** Wyscout ne mesure pas la vitesse. La longueur ne la remplace pas : nos passes au sol visent toutes 9 m/s à l'arrivée (R52), et Wyscout ne voit aucun effet de la longueur sous 30 m (0,36 à 1,29 %, puis 0,41 à 1,06 %, puis 0,44 à 1,03 %). 0,25 : un ballon à 18 m/s est deux fois plus dur qu'à 14 |
  | `controle.vitesse_facile` | 14 m/s | inchangée | Inchangée (sans source, déjà là) |
  | `controle.hausse_pression` | 2 | 0 à 10 | **Sans source.** Pression maximale : trois fois plus de ratés |
  | `controle.rate_surpris` | 0,5 | 0 à 1 | **Sans source.** Une fois sur deux quand le ballon le touche au pas même de la frappe : la valeur neutre quand on ne sait rien |
  | `controle.part_technique` | 0,5 | 0 à 1 | **Sans source.** Même forme que `execution.base_technique` (1,5 à 0, 0,5 à 100). Sans effet tant que tous les joueurs ont 50 |
  | `controle.vitesse_gardee` | 0,3 | 0 à 1 | **Sans source.** Tableau du programme (partie 3) : à lire avant de valider |
  | `controle.deviation` | 30 degrés | 0 à 30 | **Sans source.** Plafond 30 : au-delà, le ballon pourrait repartir en arrière |

  **Retirées** : `controle.reussite_base`, `controle.perte_vitesse`, `controle.perte_pression`, `controle.perte_interception`, `controle.perte_rebond`, `controle.gain_technique`, `controle.rebond`. Aucun réglage ne redonne l'ancienne règle : il n'y a pas de test de non-régression par réglage.
- **Ce que cela donne** (arithmétique à la main, contrôlée par le programme, partie 1 ; attributs à 50) :

  | Cas | q avant | q après |
  |---|---|---|
  | Passe au sol à 9 m/s, receveur visé, libre | 0,05 | **0,005** |
  | La même, un adversaire à 1 m (pression 0,75) | 0,1625 | **0,0125** |
  | Ballon lobé à 15 m/s pris à 0,63 m du sol, libre (S03 b) | 0,17 | **0,03125** (0,005 × 5 × 1,25) |
  | Le même, pression 0,5 | 0,245 | **0,0625** |
  | Défenseur posé sur la ligne après sa réaction, ballon à 14,87 m/s, libre | 0,317 | **0,0061** (0,005 × 1,2175) |
  | Presseur de face à 0,77 m, touché au pas de la frappe (R58), 14,87 m/s, pression 0,8075 | 0,438 | **0,508** (q_geste 0,0159 ; S = 0,5) |

  Ce ne sont pas des cibles. Les taux Wyscout des autres classes (centre 5,96 à 8,83 %, en profondeur 2,06 à 5,15 %) ne règlent rien : ils serviront de signal quand le match sera relu.
- **La définition commune (pour toute comparaison avec Wyscout).** Compte comme **réception ratée** : un événement `controle` d'issue `rate`, de nature `reception`, tenté par le **partenaire visé** d'une passe (au sol ou lobée) ou d'un centre, et qui est le premier contact après la frappe (la passe porte l'issue `recue` et `touche_par` = le visé). Dénominateur : les mêmes `controle`, toutes issues. Ne comptent **pas** : une passe coupée en route (premier contact par un adversaire : issues `interceptee`, `contree`), un contrôle de nature `interception` ou `ballon_libre`, un duel de la tête (R85), une prise du gardien. À compter à part, sans les additionner : le premier contact d'un partenaire **non visé** (Wyscout ne connaît pas le visé et le compte comme une passe arrivée). Les deux bornes de Wyscout se retrouvent ainsi : *borne basse*, la réception ratée ci-dessus ; *borne haute*, les réceptions (ratées ou non) dont le toucheur suivant est un adversaire. Le champ `vise` ci-dessous sert à ce compte.
- **Champs ajoutés à l'événement `controle`** (modèle de données, 6.4 ; ils servent au compteur par cause, au banc et à la visionneuse). Écrits pour toute tentative avec tirage ; pour un ballon à l'arrêt ou une prise du gardien, `chance_rate` vaut 0 et `cause` vaut `aucune`.

  | Champ | Type | Plage | Contenu |
  |---|---|---|---|
  | `vise` | booléen | | Vrai si le joueur est le partenaire visé de la frappe en cours |
  | `vitesse` | nombre, m/s | 0 et plus | Vitesse horizontale du ballon au contact |
  | `hauteur` | nombre, m | 0 à `ballon.hauteur_pied` | Hauteur du ballon au contact |
  | `pression` | nombre | 0 à 1 | Pression de R35 sur le joueur |
  | `surprise` | nombre | 0 à 1 | S |
  | `chance_rate` | nombre | 0 à 0,95 | q |
  | `cause` | texte | `aucune`, `hauteur`, `vitesse`, `pression`, `surprise` | `surprise` si S > q_geste ; sinon le plus grand de H, V, P s'il dépasse 1 (à égalité : `hauteur`, puis `vitesse`, puis `pression`) ; sinon `aucune` |

  La visionneuse lit `cause` en mots sur un raté : « contrôle raté du 10 : ballon haut », « ballon trop rapide », « sous pression », « surpris ». Le nombre de décimales suit la convention du journal (à la Technique).
- **Ce qui ne change pas, à dire tel quel.** R60 (un adversaire qui rate : `contree`). R75 et R76 (le joueur qui a raté tient lieu de porteur ; `defense.presser_ballon_libre`) : le ballon roule maintenant, le défenseur désigné presse un joueur qui court après. R57 : le ballon raté est un ballon au sol en mouvement, sans partenaire visé ; R57 le traite comme tout changement de trajectoire (cas (a) de la variante 2.1e). Je n'ai pas vérifié dans le code que la course au ballon couvre bien ce cas (jusqu'ici, un raté et un contre donnaient un ballon à l'arrêt) : **à préciser par `tech-moteur-physique`**.
- **Situations à reprendre.**
  - *S23 `controle-rate`* : avec la nouvelle règle, le raté n'y arrive plus qu'environ une fois sur vingt (partie 5 du programme ; l'ancien « 24,45 m/s » venait de l'ancien frottement). Elle devient une situation à **tirages imposés** : U = 0,99 (raté) et z = +1. Constat : `controle` issue `rate`, `cause` `vitesse` (si le programme, partie 4, donne bien plus de 20 m/s au contact ; sinon `pression`) ; le ballon continue vers l'avant, dévié de 30 degrés sur sa gauche, à 0,3 fois sa vitesse ; A10 ne le retouche pas avant six pas. Si les tirages imposés (demande 4) ne couvrent pas U et z d'un contrôle, le développeur le dit et propose l'extension. Les fourchettes « entre 3 et 12 sur 20 » et « entre 60 et 88 sur 200 » tombent.
  - *S22 `interception`* : « chance calculée 0,70 » tombe ; B6, posé après sa réaction, a q voisin de 0,006.
  - *S03 (b)* : « 0,83 » devient 1 − 0,03125 = 0,96875. *Exemple 1, point 11* : p = 0,995 ; U = 0,40, toujours réussi. *R58, « chance du contrôle 0,562 »* : devient 0,492.
  - *`calculs/ballon.py` (`reussite_controle`) et `calculs/defense.py`* lisent l'ancienne formule : à retoucher quand on les relancera.
- **Le banc d'essai : la même passe jouée 1 000 fois.** Cinq situations nouvelles, `S44` à `S48`, jouées chacune sur les graines 1 à 1 000, passe forcée **sans erreur**, tous attributs à 50, durée 40 pas. Une seule cause change à la fois.

  | Situation | Mise en place | Cause |
  |---|---|---|
  | S44 `banc-reference` | A7 en (40 ; 0), passe au sol vers A10 posté en (60 ; 0) | aucune |
  | S45 `banc-rapide` | A7 en (50 ; 0), vitesse de départ imposée 25 m/s, vers A10 posté en (60 ; 0) | vitesse |
  | S46 `banc-haut` | S03 (b) : A7 en (30 ; 0), passe lobée vers A10 posté en (60 ; 0) | hauteur |
  | S47 `banc-presse` | S44, plus B4 figé en (61 ; 0) | pression |
  | S48 `banc-surpris` | S44, plus B6 posté en (40,77 ; 0), face au passeur | préparation |

  La commande (nom à la Technique ; proposition : `./simu banc controle`) joue les cinq et écrit un tableau : par situation, le nombre de premiers contrôles, de ratés, la `cause` la plus fréquente des ratés, la vitesse moyenne du ballon au contact, et la distance moyenne parcourue par le ballon dans les six pas qui suivent un raté. **Ce que Raphaël doit voir** : la ligne de référence a le moins de ratés ; chacune des quatre autres en a davantage ; la cause affichée est celle du titre. Les nombres attendus (partie 5 du programme) sont des repères de lecture, pas des seuils.
- **Relevé de la Technique (2026-12-13, `tech-moteur-physique` ; parties 3 à 5 de `calculs/controle_rate-sortie.txt`, puis ce que le moteur donne). Repères de lecture, pas des cibles.**

  *Où va le ballon raté (partie 3, R12 pas par pas ; pour le point 46 a).* Règle d'avant : ballon posé à 2,00 m, à l'arrêt, dans une direction au hasard.

  | Vitesse au contact | Part gardée | Départ | À 6 pas (le fautif peut retenter) | Arrêt après | En |
  |---|---|---|---|---|---|
  | 9,00 m/s | 0,2 | 1,80 m/s | 0,95 m, encore 1,38 m/s | 2,64 m | 3,3 s |
  | 9,00 m/s | **0,3** | 2,70 m/s | 1,46 m, encore 2,17 m/s | 5,05 m | 4,4 s |
  | 9,00 m/s | 0,5 | 4,50 m/s | 2,47 m, encore 3,74 m/s | 10,69 m | 6,0 s |
  | 15,00 m/s | 0,2 | 3,00 m/s | 1,63 m, encore 2,44 m/s | 5,94 m | 4,7 s |
  | 15,00 m/s | **0,3** | 4,50 m/s | 2,47 m, encore 3,74 m/s | 10,69 m | 6,0 s |
  | 15,00 m/s | 0,5 | 7,50 m/s | 4,12 m, encore 6,28 m/s | 20,82 m | 7,7 s |
  | 24,45 m/s | 0,2 | 4,89 m/s | 2,68 m, encore 4,08 m/s | 11,99 m | 6,3 s |
  | 24,45 m/s | **0,3** | 7,33 m/s | 4,03 m, encore 6,15 m/s | 20,26 m | 7,6 s |
  | 24,45 m/s | 0,5 | 12,22 m/s | 6,69 m, encore 10,14 m/s | 36,30 m | 9,3 s |

  *Vitesse du ballon au contact (partie 4).* Banc A, passe au sol de 20 m : départ 15,38 m/s ; à 19 m (1 m du receveur) 9,30 m/s, après 1,58 s. Banc B et S23, départ imposé 25 m/s sur 10 m : à 9 m, 21,33 m/s, après 0,39 s. Banc E, presseur de face à 0,77 m : 15,26 m/s à 0,37 m du passeur (R58 écrivait 14,87) ; pression du passeur sur ce presseur : 1 − 0,77 / 4 = 0,8075.

  *Le banc, programme (partie 5) et moteur (`./simu banc controle`, graines 1 à 1 000, deux lancements identiques).*

  | Situation | Chance du programme | Ratés attendus sur 1 000 | Ratés du moteur | Vitesse au contact, moteur | Ballon 6 pas après un raté | Repris par le fautif au 6e pas |
  |---|---|---|---|---|---|---|
  | S44 référence | 0,0050 | 5,0 ; entre 1 et 10 | 6 | 9,76 m/s | 1,39 m | 5 sur 6 |
  | S45 plus rapide | 0,0142 | 14,2 ; entre 7 et 22 | 19 | 21,33 m/s | 3,52 m | 0 |
  | S46 plus haut | 0,0312 | 31,2 ; entre 20 et 43 | 26 | 15,00 m/s | 2,47 m | 0 |
  | S47 plus pressé | 0,0125 | 12,5 ; entre 6 et 20 | 18 | 9,76 m/s | 1,37 m | 16 sur 18 |
  | S48 imprévu | 0,5086 | 508,6 ; entre 476 et 541 | 525 | 15,24 m/s | 2,51 m | 0 |

  S23 (départ 25 m/s, pression 0,75) : chance 0,0354 ; sur 20 graines entre 0 et 3 ratés, sur 200 entre 2 et 13 : elle impose donc son raté. Avec U imposé à 0,99 : S44 réussi ; S45 à S48 ratés, cause du titre.

  *Écarts entre le moteur et ce texte, chiffrés (le code n'a pas été tordu).* (1) **S44 et S47 : contact à 9,76 m/s, pas 9,30** : le programme prend le ballon à 1 m d'un receveur immobile ; dans le moteur, A10 va au-devant du ballon (R57) et le touche 1,5 m plus tôt. La chance reste 0,0050 (sous 14 m/s, la vitesse ne pèse pas). (2) **S47 : B4 est figé en (59,5 ; 0), pas en (61 ; 0)** : A10 s'étant avancé de 1,5 m, B4 en (61 ; 0) ne pesait plus que 0,3757 de pression, soit une chance de 0,0088, et U = 0,99 donnait « réussi », contre le test 4. En (59,5 ; 0) : pression 0,7507, chance 0,0125, celle du programme. **Mise en place à confirmer par `design-technique`.** (3) **S48 : 15,24 m/s, pression 0,795, chance 0,5085** (programme : 15,26 ; 0,8075 ; 0,5086) : le contact se fait un pas de simulation plus loin. (4) **Un ballon lent raté repasse dans les pieds du fautif** : à 9,76 m/s, il repart à 2,93 m/s et n'a fait que 1,4 m quand `controle.delai_apres_echec` (6 pas) est écoulé ; le fautif, qui le suit, le reprend à ce pas-là 5 fois sur 6 en S44 et 16 fois sur 18 en S47. Un raté lent coûte donc 0,6 s et pas le ballon. À verser au point 46 (a), **à valider par Raphaël** (`controle.vitesse_gardee` : 0,3, sans source). (5) Champ `hauteur` : une prise du gardien (R70) peut l'écrire au-dessus de `ballon.hauteur_pied` ; la plage du tableau ne vaut que pour les joueurs de champ.

  *Ajouts de la Technique.* Clé facultative de situation `tirages_du_premier_controle` : [U, z] (S23 : [0,99 ; 1]) ; refusée hors de 0 à 1 pour U et de −3 à +3 pour z. Commande `./simu banc controle` (option `--graines`, 1 à 100 000 ; 1 000 par défaut). `controle.vitesse_facile` est maintenant refusée si elle n'est pas plus grande que zéro (la surprise divise par elle). Non-régression : `jeu/tests/references/empreintes-avant-controle.json` (65 situations et 4 matchs retrouvent l'empreinte d'avant avec le contrôle d'avant, branché pour les tests seulement).
- **Tests à écrire (développeur). Aucun test sur un total ni sur un taux de match.**
  1. *Sens, fonction seule* : q ne baisse jamais quand la vitesse monte (de 0 à 30 m/s), quand la hauteur passe de 0,2 m à plus, quand la pression monte (de 0 à 1), quand le manque monte (de 0 à 1), quand l'attribut `controle` baisse (de 100 à 0) ; et q monte strictement entre 14 et 25 m/s, entre le sol et 0,63 m, entre pression 0 et 1, entre manque 0 et 1 à 14,87 m/s. q reste entre 0 et 0,95.
  2. *Les six cas du tableau « Ce que cela donne »*, fonction seule, à 10⁻⁴ près.
  3. *Le manque* : anticipation 50, e = 0, 6, 7 : 1 ; 1/7 ; 0. Partenaire visé, e = 0 : 0.
  4. *Sens, moteur, même tirage* : S44 à S48 avec U imposé à 0,99 : S44 `reussi` ; S45, S46, S47, S48 `rate`, avec `cause` = `vitesse`, `hauteur`, `pression`, `surprise` (programme, partie 5).
  5. *Sens, moteur, sur les graines* : sur les graines 1 à 1 000, le nombre de ratés de S45, de S46, de S47 et de S48 est supérieur ou égal à celui de S44 (les passes étant sans erreur, le U du contrôle est le même tirage dans les cinq : l'inégalité est certaine, pas statistique ; si ce n'est pas le cas, le développeur le dit et garde le test 4).
  6. *Le ballon raté garde sa direction* : sur tous les ratés de S44 à S48 (graines 1 à 1 000), à la trame qui suit le raté, le produit scalaire entre la vitesse du ballon avant le contact et son déplacement est positif ou nul ; z imposé à 0 : même direction exactement, vitesse = 0,3 × la vitesse du contact au pas du raté ; z imposé à +1 : tourné de 30 degrés dans le sens inverse des aiguilles d'une montre.
  7. *Le ballon raté n'est plus posé* : après un raté, le ballon est à moins de `controle.rayon` du joueur à la trame du raté (avant : à 2 m).
  8. *Ballon à l'arrêt* : aucun tirage du flux `physique`, issue `reussi` (si le point 46 d est retenu).
  9. *Le défenseur posé n'est plus puni* : S22, B6 touchant après sa réaction : `chance_rate` inférieure à 0,05 et `surprise` = 0.
  10. *Réglages refusés* : chaque valeur hors de sa plage ; un nom retiré présent dans le fichier.
- **Empreintes.** Changent : l'empreinte des réglages ; toute situation et tout match où une ligne `controle` est écrite (champs ajoutés), donc presque tout. La tâche de code les liste dans `jeu/tests/references/empreintes-agents.json`, sans prévoir de résultat.
- **Compteurs à relire après le code (signal, pas cible).** Match 42 : réceptions ratées selon la définition commune (73 sur environ 900 avant), ventilées par `cause` ; reprises ratées de nature `interception` (43 % avant), séparées en « surpris » et « préparé ».
- **Ce que Raphaël vérifie.** (1) Le CEO lance `python3 specs/moteur-de-match/calculs/controle_rate.py` : la dernière ligne avant le bloc final dit « RÉSULTAT : aucun écart » ; le tableau de la partie 3 dit jusqu'où roule un ballon raté. (2) Dans `jeu/donnees/reglages/agents.json`, les huit noms nouveaux, dont six portent « SANS SOURCE ». (3) Après le code : la commande du banc, cinq lignes, la référence en bas du classement des ratés ; puis `./simu rejouer` sur un match : un contrôle raté laisse filer le ballon devant le joueur au lieu de le faire sauter à 2 m de côté.

R60. [É1] Issue d'une passe, d'un centre ou d'un dégagement. Elle est fixée par le premier joueur qui touche le ballon après la frappe (tentative de contrôle, ou tête à l'étape 2) : `recue` si c'est un partenaire ; `interceptee` si c'est un adversaire qui réussit son contrôle ; `contree` si c'est un adversaire qui rate son contrôle ou qui joue le ballon de la tête ; `hors_jeu` selon R62. Si le ballon sort avant tout contact : `sortie`. Si la période se termine avant : `sans_suite`. L'événement porte le lieu d'arrivée (`arrivee`) et le pas de l'issue (`pas_fin`). Si le premier joueur à retoucher le ballon est le passeur lui-même, une fois `controle.delai_passeur` écoulé (réponse à P15), il compte comme un partenaire : l'issue est `recue`, et `touche_par` porte son propre numéro, ce qui permet de reconnaître ce cas dans le journal. La prise du ballon par le gardien provisoire (R70) compte comme un contrôle réussi : `recue` si le passeur est de son équipe, `interceptee` sinon. (V : S11, S22, S24, S26.)

R61. [É1] Conduite et temporisation. En conduite, le porteur vise D (R44) à l'allure 1 ; sa vitesse maximale est multipliée par `conduite.part_vitesse` ; le ballon reste `tenu`. En temporisation, il reste sur place. Motifs du porteur (réponse à P9) : `conduite` quand il conduit, `temporisation` quand il temporise ou attend `controle.delai` (R31). Une conduite écrit un événement `conduite` quand elle se termine. Plusieurs décisions `CONDUIRE` de suite, même dans des directions différentes, font **une seule** conduite et un seul événement : `position` est le lieu de la première décision, `arrivee` le lieu de la fin. Une conduite se termine au pas où le porteur choisit une autre option, perd le ballon dans un duel (R84), commet ou subit un arrêt du jeu, ou à la fin de la période ; son issue est toujours `terminee`. Un porteur arrivé en D avant sa prochaine décision y attend sans que la conduite se termine. Un ballon `tenu` ne peut être pris au porteur que par un duel (R81) : à l'étape 1 seule, il ne peut donc pas l'être. (V : S20.)

### H. Hors-jeu, sorties et remises en jeu

R62. [É1] [AV] Hors-jeu. Un joueur est en position de hors-jeu si son u est strictement supérieur aux trois nombres de R26 : le u du ballon, le u de l'avant-dernier adversaire, 52,5. Au pas de la frappe d'une passe ou d'un centre, chaque partenaire en position de hors-jeu est signalé. Si un joueur signalé est le premier à toucher le ballon, le jeu s'arrête : événement `hors_jeu`, puis `ballon_mort`, et l'issue de la passe est `hors_jeu`. Les signalements tombent dès qu'un autre joueur touche le ballon. Il n'y a pas de hors-jeu sur une touche, un six mètres ou un dégagement. (V : S26.)

Précisions du 2026-12-10 (reprise avant 1.4c ; choix du code de 1.4a, acceptés par le CTO).
- **Sans tirage.** Au contact d'un joueur signalé, le jeu s'arrête aussitôt : aucune tentative de contrôle, aucun tirage, aucune ligne `controle`. Lignes écrites, dans cet ordre, au pas du contact : `hors_jeu`, `ballon_mort`, `passe` (issue `hors_jeu`, `arrivee` au point du contact, `touche_par` le joueur signalé), puis `possession` (issue `remise`).
- **La comparaison.** Elle se fait sur l'état du pas de la frappe, avec la même limite L que R26, strictement (« u > L »), sans marge de calcul : un joueur exactement à la hauteur de l'avant-dernier adversaire n'est pas hors-jeu. Le passeur n'est jamais signalé. Avec moins de deux adversaires sur le terrain, personne n'est signalé (« Cas limites »). Un coup franc et un coup d'envoi ne sont pas exemptés.
- **À préciser avant 1.4c, pour `design-tactique` :** R37 écarte « un partenaire en position de hors-jeu » des options de passe. Pour que le porteur ne s'interdise pas une passe que la Physique ne sifflerait pas, la Décision doit faire exactement le même test, sur le même état. Et sur une touche ou un six mètres, où il n'y a pas de hors-jeu, R37 ne devrait écarter personne : proposition, à confirmer d'un mot.
- La marge de `placement.marge_hors_jeu` ne joue pas ici : elle ne sert qu'au placement (R26, et point 25).

R63. [É1] [Q4] Sorties. Le ballon sort quand sa position au sol franchit une ligne de touche (`ballon_mort`, issue `touche`) ou une ligne de but hors du cadre (`ballon_mort`, issue `sortie_de_but`). Il n'y a pas de corner avant l'étape 6 : toute sortie de but, quel que soit le dernier joueur à avoir touché le ballon, donne un six mètres à l'équipe qui défend ce but. (V : S24, S25.) Précision du 2026-12-11 : le ballon mort est déclaré au franchissement de la ligne, comme avant (même pas, même `position` dans `ballon_mort`), mais le ballon ne s'y fige plus : il continue sa course hors du terrain (R91).

Précision du 2026-12-10 (choix du code de 1.4a, accepté). **Touche sans dernier joueur** : si personne n'a touché le ballon (ballon lancé par une situation de test ; impossible dans un match), la touche n'est à personne : `ballon_mort` porte `joueur`, `equipe` et `equipe_remise` vides, aucune ligne `possession`, personne ne va la tirer, et le ballon reste mort jusqu'à la fin de la situation.

R64. [É1] But. Un ballon qui franchit une ligne de but dans le cadre sans être arrêté (R69) écrit un événement `but`, puis `ballon_mort`, issue `but`. Le buteur est le dernier joueur à avoir touché le ballon. Aucune règle ne lit le nombre de buts. (V : S27.) Précision du 2026-12-11 : les lignes `but` et `ballon_mort` sont écrites au même pas qu'avant ; le ballon, lui, finit sa course dans le filet (R92).

R65. [É1] [Q4] Qui remet le ballon en jeu, et où :

| Cause du ballon mort | Remise | Équipe | Lieu | Tireur |
|---|---|---|---|---|
| `touche` | `touche`, jouée au pied | L'adversaire du dernier joueur à avoir touché le ballon | Le point de sortie, sur la ligne | Le joueur de champ de cette équipe le plus proche du lieu au pas du ballon mort |
| `sortie_de_but` | `six_metres` | Celle qui défend ce but | u = 5,5 ; v = 0 | Son gardien |
| `but` | `coup_d_envoi` | Celle qui a encaissé | Le centre du terrain | Son joueur de champ le plus proche du centre |
| `faute` [Q1] | `coup_franc` | Celle de la victime | Le lieu de la faute ; si ce lieu est dans la surface de réparation du fautif, le point le plus proche sur la limite de cette surface (pas de penalty avant l'étape 6) | La victime |
| `hors_jeu` | `coup_franc` | L'adversaire du joueur signalé | La position du joueur signalé au pas de la frappe | Le joueur de champ le plus proche du lieu |
| Début de période | `coup_d_envoi` | Selon R5 | Le centre du terrain | Comme pour un but |

(V : S24 à S27, S34 ; chaque ligne `remise_en_jeu` de la visionneuse porte sa `sorte`.)

R66. [É1] [Q4] Déroulement d'un ballon mort. Le compteur de ballon en jeu s'arrête. Le ballon est posé au lieu de la remise. La possession passe à l'équipe qui remet (événement `possession`, issue `remise`, si elle change ; toujours écrit au coup d'envoi d'une période). Le tireur marche vers le ballon, à l'allure `remise.allure` (motif `remise`). Les autres rejoignent leur position visée, calculée avec le ballon au lieu de la remise ; la cible d'un adversaire à moins de `remise.distance_adverse` du ballon est repoussée à cette distance. Sur un coup d'envoi, toute cible est ramenée dans son propre camp. Fin de période (réponse à P13 e) : au pas où R4 arrête la période, le moteur écrit, dans cet ordre, l'issue `sans_suite` des passes, centres, dégagements et tirs en cours et la fin des conduites en cours, puis `ballon_mort` (issue `fin_de_periode`), puis `fin_de_periode`. Aucune remise ne suit : la période suivante s'ouvre selon R5, et le match se termine après le `fin_de_periode` de la seconde. (V : S24, les pastilles se replacent pendant que l'horloge de jeu effectif est arrêtée.)

Précisions du 2026-12-10 (reprise avant 1.4c ; choix du code de 1.4a, acceptés par le CTO).
- **Partage du travail.** La Décision calcule la position visée de chacun avec le ballon au lieu de la remise ; la Physique choisit le tireur au pas du ballon mort (R65), lui donne sa cible (le ballon), son allure et le motif `remise`, ramène les cibles dans leur camp sur un coup d'envoi et repousse celles des adversaires (voir R87).
- **Allure du joueur repoussé.** Un joueur dont la cible est déplacée par cette règle garde l'allure de sa Décision ; si celle-ci ne demandait aucune allure (il était déjà à sa place), il rejoint sa nouvelle cible à `remise.allure`, comme le tireur. Si sa cible était posée exactement sur le ballon, il recule de `remise.distance_adverse` vers son propre but.
- **Sans tireur** (équipe sans joueur de champ, ou sans gardien pour un six mètres, dans une situation de test) : la remise attend, sans fin.

**Modifié le 2026-12-11 (ballon naturel) : plus de téléportation.** La phrase « Le ballon est posé au lieu de la remise » est retirée, ainsi que « Le tireur marche vers le ballon ». Le ballon reste où il est, ou continue sa course (R91, R92) ; le tireur va le chercher et le porte jusqu'au lieu de la remise (R93) ; après un but, le gardien le renvoie d'abord vers le centre (R94). Tout le reste de R66 tient, avec une lecture à changer partout, dans la Décision comme dans la Physique : **« le ballon au lieu de la remise » se lit « comme si le ballon était au lieu de la remise »**. Les positions visées et la distance `remise.distance_adverse` se calculent depuis le lieu de la remise (connu dès le pas du ballon mort, R65), jamais depuis l'endroit où le ballon se trouve réellement pendant qu'il roule ou qu'on le rapporte. Sur un coup d'envoi, la distance tenue par l'adversaire est `engagement.rayon_rond` et l'allure de replacement est fixée par R95.

R67. [É1] [Q4] **Récrite le 2026-12-11 (ballon naturel).** La remise est jouée au premier pas où ces conditions sont toutes vraies :
1. le ballon est porté par le tireur (R93) ;
2. le tireur est posé sur le lieu de la remise (R8 l'y pose exactement : sa position est celle du lieu) ;
3. `remise.delai` pas au moins se sont écoulés depuis le ballon mort ;
4. pour un coup d'envoi : les conditions de l'engagement (R95).

Ce pas écrit un événement `remise_en_jeu` (sa `position` est le lieu de la remise, où se trouve le ballon) ; le ballon devient `tenu` par le tireur, qui décide aussitôt selon R50 ; le compteur de ballon en jeu repart. La passe qui suit porte le champ `remise`. L'ancienne condition (« le tireur est à `controle.rayon` ou moins du ballon ») devient celle du ramassage (R93). Le coup d'envoi d'une période (R5) n'est pas concerné : chacun est posé d'office. (V : S24, la ligne `passe` qui suit la remise porte `remise` : `touche`, et le ballon n'a jamais sauté d'un endroit à un autre entre la sortie et cette passe.)

R91. [É1] [AV, point 32] **Nouvelle, 2026-12-11. Le ballon mort continue sa course.** Ce que le code doit faire au pas du ballon mort, selon sa cause :
- `touche`, `sortie_de_but`, `but` : le ballon garde sa position, sa hauteur et sa vitesse. À partir du pas suivant, il se déplace comme un ballon libre (R12, R13, R14), dans l'état `mort`, jusqu'à s'arrêter de lui-même. Un tir (R54), qui volait en ligne droite à vitesse constante, devient au pas qui suit le franchissement un ballon en l'air ordinaire : sa vitesse horizontale est la part horizontale de la vitesse du tir, sa vitesse verticale de départ en est la part verticale, sa hauteur est celle de la fin du pas du franchissement ; la gravité, les rebonds (R14) puis le roulement (R12) s'appliquent.
- `faute` : le ballon, qui était `tenu`, est laissé au sol, à l'arrêt, à la position de son porteur.
- `hors_jeu` : le joueur signalé l'arrête : le ballon est laissé au sol, à l'arrêt, au point du contact.
- `fin_de_periode` : rien, aucun pas ne suit (R5, R66).

**Un ballon `mort` ne touche personne.** Aucun contrôle (R58), contre (R55), prise du gardien (R70), duel aérien (R85), hors-jeu (R62), sortie (R63) ni but (R64) ne se calcule sur lui, et personne ne court après lui par R57. Les deux seuls gestes possibles sont le ramassage de R93 et le renvoi de R94.

**La limite.** Le ballon et les joueurs qui vont le chercher ne dépassent pas un rectangle : le terrain agrandi de `hors_terrain.marge` de chaque côté (les panneaux au bord du terrain). Si, après son déplacement du pas, la position au sol du ballon est au-delà, **le ballon est arrêté au point où sa course du pas touche la limite** : le point où le segment qui va de sa position d'avant le pas à sa position d'après le pas coupe le rectangle (texte aligné sur le code le 2026-12-11 ; l'ancien texte disait « chaque coordonnée qui dépasse est ramenée sur la limite », ce qui faisait glisser le ballon le long du bord). Sa vitesse horizontale devient nulle et il a « buté ». Un ballon qui a buté en l'air tombe droit, par la gravité ; arrivé au sol, il ne rebondit pas et ne roule pas.

**Journal : rien de nouveau.** Aucun événement ajouté ; `ballon_mort` garde son pas et sa `position` (le point de la ligne franchi). Seule nouveauté annoncée : dans les trames, la position et la hauteur d'un ballon `mort` changent d'un pas à l'autre, et peuvent sortir du terrain (x jusqu'à ±(52,5 + `hors_terrain.marge`), y jusqu'à ±(34 + `hors_terrain.marge`)). Le champ `porteur` reste vide tant que le ballon est `mort`, même porté. (V : `./simu situation S24 --graine 1` : après la ligne de touche, le ballon roule encore, ralentit et s'arrête contre la limite, six mètres plus loin ; `./simu situation S25 --graine 1` : le tir à côté retombe derrière le but.)

R92. [É1] [AV, point 32] **Nouvelle, 2026-12-11. Le filet.** Après un `but`, le ballon suit R91 à l'intérieur d'une boîte : en profondeur, de la ligne de but jusqu'à `hors_terrain.profondeur_filet` derrière elle ; en largeur, entre les poteaux (y entre −3,66 et +3,66) ; en hauteur, jusqu'à 2,44 m. Dès le pas du but, et à chaque pas ensuite, après le déplacement du ballon : chaque coordonnée qui sort de la boîte est ramenée sur son bord. Si c'est la profondeur ou la largeur, le ballon a « buté » comme en R91 (vitesse horizontale nulle, il tombe droit, sans rebond) ; si c'est la hauteur, sa vitesse verticale devient nulle. Le ballon reste dans le filet jusqu'à ce qu'on vienne le prendre. Limite connue : le filet n'arrête que le ballon d'un but ; un ballon sorti à côté du but traverse le dessin du filet sans s'y prendre. (V : `./simu situation S27 --graine 1` : le ballon entre, s'arrête au fond du filet, deux mètres derrière la ligne, et tombe au sol.)

R93. [É1] [AV, point 33] **Nouvelle, 2026-12-11. Le ballon est rapporté par le tireur.** Aucun tirage. Ce que le code doit faire, de la part de la Physique (comme R66) :
1. Le tireur est choisi au pas du ballon mort (R65, inchangée). Il porte le motif `remise`, se déplace selon R8 (avec freinage) à l'allure `remise.allure`, et peut sortir du terrain (exception de R9).
2. Tant qu'il ne porte pas le ballon, sa cible est la position au sol du ballon dans l'état du pas. Elle bouge tant que le ballon roule.
3. Ramassage : au premier pas où, après les opérations 4 et 5 de R1, le ballon est à `controle.rayon` ou moins du tireur (distance au sol) et à `ballon.hauteur_pied` ou moins de haut, le tireur le prend. Le ballon peut encore rouler. Il est alors « porté » : il prend la position du tireur, hauteur nulle, vitesse nulle, et la reprend à chaque pas (opération 4), en restant `mort`.
4. Dès qu'il porte le ballon, la cible du tireur est le lieu de la remise.
5. La remise est jouée selon R67.

Cela vaut pour toutes les remises. Après une faute ou un hors-jeu, le ballon est en général aux pieds du tireur ou tout près : le trajet est court. Sans tireur (situation de test, précision de R63) : le ballon finit sa course et personne ne vient. Le temps mis se lit dans `calculs/ballon.py` ; estimé à la main pour une touche où le ballon a roulé jusqu'à la limite : 8 à 10 secondes entre la sortie et la remise, au lieu de 5 à 6. (V : S24 : le 6 de B sort du terrain, prend le ballon, revient le poser sur la ligne, puis passe.)

R94. [É1] [AV, point 33] **Nouvelle, 2026-12-11. Après un but, le gardien renvoie le ballon vers le centre.** Raphaël a déjà jugé trop long le trajet du joueur vers le rond central (point 26) : faire courir le tireur jusqu'au filet puis jusqu'au centre prendrait plus de vingt secondes. Aucun tirage. Si l'équipe qui a encaissé a un gardien qui décide (R69, même sens) :
1. Dès le pas du ballon mort, ce gardien va au ballon : cible, le ballon dans l'état du pas ; allure `remise.allure` ; motif `remise` ; exception de R9. Il le ramasse comme en R93, point 3.
2. Au pas qui suit le ramassage, il le renvoie : le ballon part de sa position, au sol, vers le lieu de la remise (le centre), à la vitesse de frappe de R52 calculée pour cette distance, **sans erreur** (ni z1 ni z2). Il roule selon R12 et reste `mort`. Ce n'est pas une `passe` : rien n'est écrit au journal. Le gardien reprend ensuite son placement (R68).
3. Pendant ce temps, le tireur (R65) va au lieu de la remise et non au ballon. Il ramasse le ballon selon R93, point 3, dès que celui-ci passe à sa portée. Si le ballon s'arrête sans avoir été ramassé (le tireur n'était pas encore là), le tireur va le chercher (R93, point 2).

**Constaté sur le moteur le 2026-12-11** : le ballon renvoyé ne s'arrête pas au centre, il roule encore 17 m au-delà quand personne ne le prend au passage (la vitesse de R52 est calculée pour arriver à `passe.vitesse_arrivee`, pas pour s'arrêter) ; le tireur va alors le chercher (point 3). Accepté tel quel par le CTO, sans effet sur le jeu ; **à montrer à Raphaël**. Correction possible, non retenue pour l'instant : un renvoi calculé pour s'arrêter au centre.

Sans gardien qui décide (situation de test) : R93 seule, le tireur va chercher le ballon dans le filet. (V : S27 : le gardien de B prend le ballon au fond du filet et l'envoie au sol vers le rond central, où le 10 de B l'attend.)

R95. [É1] [AV, point 34] **Nouvelle, 2026-12-11. L'engagement** (demande de Raphaël : « l'équipe engage avant que l'équipe ayant marqué se soit replacée »). Pendant un ballon mort de cause `but` :
1. *Cibles.* Celles de R66 : position visée calculée comme si le ballon était au centre, ramenée dans son propre camp (u au plus 52,5). La cible d'un adversaire de l'équipe qui engage est repoussée à `engagement.rayon_rond` du centre du terrain, et non à `remise.distance_adverse`.
2. *Allure de replacement.* Tout joueur de champ autre que le tireur rejoint sa cible à l'allure `remise.allure` : la Physique remplace l'allure de sa Décision, quel que soit son curseur `rigueur_replacement`. C'est un trot (4,2 m/s pour un joueur moyen). Les gardiens suivent R68, sauf pendant le renvoi (R94).
3. *Condition du coup d'envoi* (quatrième condition de R67). Le coup d'envoi n'est joué que si, dans l'état du pas : chaque joueur qui décide est dans sa propre moitié (u au plus 52,5 + 10⁻⁶ dans le repère de son équipe ; la ligne médiane compte pour les deux camps) ; et chaque joueur qui décide de l'équipe qui n'engage pas est à `engagement.rayon_rond` − 10⁻⁶ ou plus du centre. Tant que ce n'est pas vrai, le tireur attend au centre, ballon aux pieds. Un joueur figé ou déplacé par une situation de test ne compte pas.
4. *Durée, chiffrée par `calculs/ballon.py`* (estimations à la main, le programme fait foi). Un joueur moyen qui part de la surface adverse repasse la médiane en 12 secondes environ ; le plus lent, parti de la ligne de but adverse, en 18 secondes environ. Le ballon, lui, est au centre 6 à 7 secondes après le but. Le coup d'envoi est donc joué **12 à 18 secondes après le but**, et c'est le replacement de l'équipe qui a marqué qui fixe ce temps (5 secondes aujourd'hui dans S27 : but au pas 4, coup d'envoi au pas 54). **Mesuré sur le moteur, 2026-12-11 (ces valeurs font foi)** : dans S27, coup d'envoi 11,5 s après le but (`calculs/ballon.py` annonçait 11,0) ; dans le match de graine 42, 13,2 s en moyenne, de 11,1 s à 22,6 s. La fourchette « 12 à 18 secondes » est donc un ordre de grandeur, pas une borne.

**Pourquoi 11,5 s et non 11,0 s (expliqué le 2026-12-11, reprise après la tâche 2.1b ; aucun code à changer). La valeur juste est 11,5 s : coup d'envoi au pas 119 dans `s27-engagement`, but au pas 4.** Le moteur applique la règle ; c'est le calcul de `ballon.py`, repris par `defense.py`, qui ne la suivait pas. L'écart ne vient pas du gardien (il est le même avant et après la tâche 2.1b), mais du trajet de A10, pour deux raisons :
- *La cible.* Le calcul faisait courir A10 tout droit de (97 ; 0) vers (40 ; 0) et comptait le pas où il **franchit** la médiane, lancé à 4,2 m/s : 44,5 m, 110 pas. Dans le moteur, sa cible suit le point 1 : sa position visée, ramenée **sur** la médiane (u = 52,5), puis repoussée hors du rond central, soit (52,5 ; 9,15). Le chemin fait racine(44,5² + 9,15²) = 45,43 m, 0,93 m de plus : environ 2 pas.
- *L'arrêt.* A10 ne traverse pas la médiane : il s'y **pose** (R8, avec freinage). Il freine sur le dernier mètre et demi, et il n'est « dans sa propre moitié » (point 3) qu'au pas où il est posé : environ 3 pas de plus.
- *Le compte, fait à la main sur les pas de R8* : 10 pas pour atteindre 4,2 m/s (2,51 m), 99 pas à 4,2 m/s (41,58 m), 6 pas de freinage (1,34 m) : **115 pas, soit 11,5 s**, et le coup d'envoi au pas 4 + 115 = 119, ce que le moteur mesure. `calculs/defense.py`, partie 8, refait ce compte pas par pas (ligne « s27-engagement : A10 posé sur la médiane » : attendu 115, à un pas près). **Ajout non lancé à l'écriture : à lancer par le CEO.**
- *Conséquence pour les ordres de grandeur du point 4* : « un joueur repasse la médiane en 12 secondes environ » comptait aussi un franchissement lancé. Un joueur qui doit se poser sur la médiane, ou hors du rond, met environ une demi-seconde de plus. Aucun seuil n'en dépend.

Le coup d'envoi d'une période (R5) remplit ces conditions d'office. (V : `./simu situation S27 --graine 1` puis `./simu rejouer --graine 42` : au moment de la passe d'engagement, aucune pastille n'est dans le camp adverse, et aucune pastille adverse n'est dans le rond central.)

R96. [É1] [AV, point 35] **Nouvelle, 2026-12-11. Ce que la visionneuse doit montrer.** Elle ne lit que le journal ; le moteur ne change pas pour elle.
1. *Les abords.* Le dessin s'étend à `hors_terrain.marge` au-delà des quatre lignes, avec les deux filets, profonds de `hors_terrain.profondeur_filet`. Ces deux valeurs sont lues dans les réglages écrits au journal, ou à défaut dans son en-tête (à fixer par `tech-architecte`).
2. *Le ballon mort* se dessine comme le ballon en jeu, à la position de chaque trame : on le voit rouler dehors, entrer dans le filet, revenir porté par la pastille du tireur.
3. *La mi-temps.* À la ligne `fin_de_periode` de la première période, la lecture s'arrête sur un panneau « Mi-temps » avec le score, pendant 3 secondes ou jusqu'à un clic (durée à régler dans la page, ce n'est pas un réglage du moteur). Elle reprend à la première trame de la seconde période. **Aucun glissement** n'est dessiné entre la dernière trame d'une période et la première de la suivante : ni les pastilles ni le ballon ne traversent le terrain. De même, un panneau « Fin du match » après le dernier `fin_de_periode`.
(V : `./simu rejouer --graine 42` : à la mi-temps, le panneau apparaît ; à la reprise, les équipes ont changé de côté sans qu'on ait vu personne se déplacer.)

### I. Gardien provisoire

R68. [É1] Placement. Le gardien provisoire vise le point situé à `gardien_provisoire.avancee` du centre de son but, sur le segment qui va de ce centre au ballon. Il se déplace selon R8, avec `gardien_provisoire.vitesse`, `gardien_provisoire.acceleration` et l'allure `gardien_provisoire.allure`. Motif : `gardien`. (V : S16, la pastille du gardien glisse devant son but en suivant le ballon.) **Codé à la tâche 2.1b (2026-12-11)** : le code lit `gardien_provisoire.vitesse` et `gardien_provisoire.acceleration` pour tous les déplacements du gardien provisoire ; il n'y a plus d'écart entre cette règle et le code.

Précision du 2026-12-11 (tâche 2.0a, par `design-technique`). Ce que le code doit faire à la tâche 2.1b : dans R8, pour le gardien provisoire, m = `gardien_provisoire.vitesse` et a = `gardien_provisoire.acceleration` ; son freinage est a × `deplacement.part_freinage`, comme pour tout joueur. Il ne lit ni son attribut `vitesse` ni son attribut `acceleration` (R73). Cela vaut pour **tous** ses déplacements : le placement ci-dessus (allure `gardien_provisoire.allure`), et quand il va chercher un ballon mort ou le rapporte (R93, R94 : allure `remise.allure`, soit 3 m/s avec les valeurs de départ, au lieu de 4,2 m/s aujourd'hui). Les valeurs de S25 et de S27 écrites dans « Ballon naturel : situations revues » étaient déjà calculées avec 5 m/s et 4 m/s² (`calculs/ballon.py`), gardien pris à l'arrêt : c'est le code qui les rejoindra. Recalcul avec le gardien qui suit le tir pendant le vol, aux deux vitesses : `python3 specs/moteur-de-match/calculs/defense.py`, partie 8 (voir « Étape 2 : situations forcées et situations revues »). Empreintes qui changent à la tâche 2.1b : toute situation où le gardien provisoire se déplace (S16, S25 et sa variante, S27, S28, S42 si le gardien y bouge) et tout match.

**Constaté à la tâche 2.1b (2026-12-11 ; 925 tests sur 925).** Le gardien courait bien à 7 m/s. Valeurs retrouvées au pas près, graine 1 : S25, sortie au pas 8, ballon ramassé 3,2 s après, posé 8,8 s après, remise au pas 96 ; S27, but au pas 4, ballon ramassé 1,5 s après, pris par B10 5,5 s après. Les deux noms ont quitté `reglages_moteur_non_lus` (51 noms, puis 49). 24 situations sur 56 ont changé d'empreinte, plus que la liste ci-dessus : s'y ajoutent S04 à S08, S14, S26 et S36, où le gardien se place aussi ; dans chacune, la première différence du journal est la position d'un gardien. **Tout ce qui lit la vitesse maximale ou l'accélération maximale du gardien provisoire prend ces deux réglages** : R8 et son freinage, le temps d'accès de R57, et la part de course de R51 (nommée sous R51). Reste hors de cette tâche : sa réaction dans R57 (valeur fixe écrite sous R57).

R69. [É1] Arrêt. Sur un tir `cadre` non contré, le gardien tente le geste `ARRETER` au point `franchit`. Sa portée = `gardien_provisoire.portee` + `gardien_provisoire.vitesse_plongeon` × max(0, durée du vol − `gardien_provisoire.reaction`), la durée du vol étant la longueur de la trajectoire jusqu'à la ligne divisée par la vitesse du tir. Si l'écart entre y et la position en largeur du gardien au pas de la frappe est au plus cette portée : événement `arret`, issue `capte`, le gardien tient le ballon (`possession`, issue `gardien`). Sinon : but (R64). Aucun tirage, aucun attribut. Après `capte` (réponse à P15) : l'arrêt est écrit au pas où le ballon atteint le plan de la ligne de but ; le ballon devient `tenu` par le gardien et prend sa position à ce pas ; le gardien ne s'est pas déplacé pour l'arrêt, son plongeon n'est pas dessiné. Il relance ensuite selon R71. (V : S16 ; S42.)

Précision du 2026-12-10 (reprise avant 1.4c ; choix du code de 1.4b). **Qui déclenche l'arrêt** : la Physique, au pas où le tir cadré atteint la ligne. Un gardien qui décide (motif non vide, autre que `impose`) reçoit d'elle le geste `ARRETER`, sans que la Décision ait à l'écrire ; un gardien figé ne tente rien, sauf si son intention porte ce geste, et tout tir cadré est alors un but (voir R87).

R70. [É1] Un ballon libre qui n'est pas un tir, à 2,44 mètres de haut ou moins, et qui passe à `gardien_provisoire.portee` ou moins du gardien, est pris par lui sans tirage (événement `controle`, issue `reussi`). Priorité avec le duel aérien (réponse à P7) : c'est le premier contact rencontré le long de la trajectoire qui a lieu (R1, opération 6). Le duel aérien se joue à 2,6 mètres de haut ou moins, à `duel_aerien.rayon` des joueurs ; la prise du gardien à 2,44 mètres ou moins, à `gardien_provisoire.portee` de lui. Si des joueurs de champ des deux équipes attendent le ballon devant le gardien, le duel a donc lieu avant que le ballon n'arrive à lui ; le gardien ne passe en premier que si les deux contacts tombent au même point. C'est une limite connue du gardien provisoire, qui ne sort pas : elle disparaît à l'étape 7. (V : S28 ; S35, troisième variante.)

Précision du 2026-12-10 (choix du code de 1.4b, accepté par le CTO). Comme tout joueur, le gardien provisoire ne prend le ballon que s'il décide, et il ne reprend pas un ballon qu'il vient de frapper avant la fin de `controle.delai_passeur` (R58) : sans cela, il reprendrait sa propre relance au pas où elle part.

R71. [É1] [AV, point 22] Relance. Ballon en main, le gardien provisoire ne subit aucune pression et ne peut pas être taclé. Il décide une seule fois, `gardien_provisoire.delai_relance` pas après avoir obtenu le ballon (ou selon R67 sur un six mètres) : il n'évalue que les passes (R37 à R39, R48, R49), avec le niveau `gardien_provisoire.niveau` / 100 pour tous ses attributs. S'il ne voit aucun partenaire, il dégage (R53) ; sur un six mètres, c'est R50 qui s'applique à la place : il passe au partenaire le plus proche. Ses curseurs et sa consigne (réponse à P8) : il ne lit pas son rôle, donc ses curseurs `risque_passe` et `longueur_passe` valent le cran 3 (s = 0) dans R36 et R39 ; en revanche la consigne collective `relance.type` s'applique à ses passes par R39, comme à celles de tout passeur en phase `relance`, parce que c'est une consigne d'équipe et non un réglage de son rôle. (V : S28 ; S14, où le six mètres change de destinataire avec `relance.type`.)

R72. [É1] Le gardien provisoire ne conduit pas, ne dribble pas, ne tire pas, ne centre pas et ne dispute aucun duel. Il compte comme un joueur pour le hors-jeu (R26, R62) et pour la fermeture d'une ligne de passe (R37). (V : S28, S35.)

R73. [É1] [AV, point 22] Il ne lit ni sa position dans les photos, ni son rôle, ni ses attributs. Ses règles et ses valeurs sont les mêmes pour les deux équipes. La seule chose qu'il lit de la tactique de son équipe est la consigne `relance.type` (R71). (V : S39, changer la position du gardien dans une photo ne change pas l'empreinte, et l'en-tête le signale.)

R74. [É1] Il sera remplacé à l'étape 7 par le gardien du chapitre 7 (placement sur un arc, sorties, arrêt selon les réflexes, relance selon la consigne). Hors des tests : seulement ce qui attend un vrai gardien, c'est-à-dire l'arrêt d'un tir cadré et sa conversion en but (événements `arret` et `but`, R64 et R69). Ses relances, elles, ne sont pas hors des tests : ce sont des événements `passe` (R71), comptés comme les passes de tout autre joueur (point 22). (V : bandeau « GARDIEN PROVISOIRE » dans la visionneuse, demandé à la Technique.)

### J. Défense et duels (étape 2)

R75. [É2] Défenseur désigné. C'est le « défenseur face au porteur » du chapitre 7. Parmi les joueurs de champ de l'équipe sans ballon, c'est celui qui a le plus petit temps d'accès au porteur (R57), à condition que le porteur soit dans son rayon de sortie : `defense.rayon_sortie` × (1 + s(effort_pressing) × `defense.part_sortie`). Si personne ne remplit la condition, il n'y a pas de défenseur désigné et le bloc reste en place. Il n'y en a jamais quand le porteur est le gardien provisoire. La désignation est revue tous les `defense.periode` pas. Lecture unique (réponse à P5) : on retient d'abord les joueurs de champ qui ont le porteur dans leur propre rayon de sortie ; parmi eux, le défenseur désigné est celui qui a le plus petit temps d'accès au porteur. Un joueur plus rapide mais dont le rayon ne couvre pas le porteur n'empêche donc pas un autre d'être désigné. Ballon non tenu : le seul cas où il existe un « porteur » pour R75 et R76 est celui d'un contrôle raté par un joueur de l'équipe en possession ; ce joueur tient lieu de porteur jusqu'à ce que quelqu'un touche le ballon. Dans tous les autres cas de ballon libre (passe en route, tête, tir contré), il n'y a pas de défenseur désigné. Dans tous les cas, R57 l'emporte : un joueur que R57 envoie vers le ballon (motif `interception` ou `ballon_libre`) n'est jamais désigné, et le défenseur désigné se choisit parmi les autres. (V : S29.)

Précisions du 2026-12-11 (tâche 2.0a, réponses à T1, T2 et T4 du plan technique, par `design-technique`). Ce qui est une lecture du texte est écrit tel quel ; ce que le doc ne tranche pas est une proposition, reprise au point 36 de « À VALIDER PAR RAPHAËL ».
- **T1, confirmé par le CTO.** « Un joueur que R57 envoie vers le ballon » se lit dans la photo de l'instant : la Décision écarte de la désignation tout joueur dont le motif, dans l'état du pas (celui de la fin du pas précédent), est `interception` ou `ballon_libre`. Elle ne refait pas le calcul de R57. Conséquence acceptée : au premier pas d'une course au ballon, le joueur peut encore être désigné ; la Physique remplace de toute façon son déplacement (R57), et il perd sa désignation au pas suivant.
- **Quand y a-t-il un « porteur » pour R75 et R76 (T4).** Deux cas seulement : le ballon est `tenu` par un joueur de champ de l'autre équipe ; ou le cas du contrôle raté écrit ci-dessus. Ballon `mort` : jamais de défenseur désigné, même quand le tireur porte le ballon vers le lieu de la remise (R93 : le ballon reste `mort`). Une fois la remise jouée (R67), le tireur est un porteur comme un autre. Personne ne peut donc tacler un tireur avant la remise.
- **Qui peut être désigné.** Un joueur de champ qui décide. Jamais un joueur figé, déplacé par la situation ou à cible imposée, ni un joueur éliminé (R84).
- **Quand la désignation est faite (T2).** Pour l'équipe sans ballon : (a) au premier pas où il y a un porteur ; (b) à tout pas où le porteur n'est plus le même joueur qu'à la désignation précédente ; (c) au premier pas où le défenseur désigné ne peut plus l'être (motif `interception` ou `ballon_libre`, éliminé) ; (d) sinon `defense.periode` pas après la précédente. Une désignation qui ne retient personne compte comme une désignation : on ne réessaie que `defense.periode` pas plus tard (S31 : rien au pas 1, B4 désigné au pas 6). Dès qu'il n'y a plus de porteur (passe, tir, ballon mort, ballon perdu), il n'y a plus de défenseur désigné, sans attendre.
- **Les mesures.** Le rayon de sortie se mesure entre la position du joueur et celle du porteur, dans l'état du pas, borne comprise. Le temps d'accès est celui de R57 vers la position du porteur, réaction comprise ; à égalité, le plus petit numéro.
- **Ce que la photo doit porter** (demandes à la Technique, tâche 2.1, en plus du défenseur désigné et du pas de sa désignation déjà prévus par le plan) : l'option retenue par le défenseur désigné et, pour une coupe, le partenaire X ; le porteur vu à la désignation ; « le joueur qui a raté le dernier contrôle, tant que personne n'a touché le ballon depuis ».

R76. [É2] Le défenseur désigné choisit, à chaque désignation, la plus haute de trois notes ; à égalité, dans cet ordre.
- Cadrer : `defense.cadrer_base` + `defense.cadrer_danger` × valeur du lieu du porteur, pour l'équipe du porteur (R34). Cible : le point à `defense.distance_cadrage` du porteur, sur le segment porteur – centre de son propre but. Motif `cadrage`.
- Couper une ligne de passe : `defense.couper_base` + `defense.couper_valeur` × max(0, valeur du lieu de X − valeur du lieu du porteur), valeurs pour l'équipe du porteur. X est le partenaire du porteur de plus haute valeur parmi ceux dont la ligne de passe [porteur, X] passe à `defense.portee_coupe` ou moins du défenseur ; sans X, pas de note. Cible : le point de ce segment le plus proche du défenseur, à `defense.distance_cadrage` au moins du porteur. Motif `coupe_ligne`.
- Presser : `defense.presser_base` + `defense.presser_curseur` × s(effort_pressing) − `defense.presser_par_metre` × distance au porteur, plus `defense.presser_ballon_libre` si le ballon n'est pas `tenu` (le cas du contrôle raté, R75). Cible : le porteur. Motif `pressing`.
L'allure vaut 1. Ce sont des déplacements, pas des gestes. Le plan de pressing collectif n'arrive qu'à l'étape 4. (V : S29, S30.)

Note du 2026-12-12 (graine 18). R76 n'est pas retouchée. Le défenseur qui coupe une ligne devant un porteur immobile ne bouge plus, et c'est voulu. Le calcul de B10 et la sortie du blocage, qui passe par le porteur, sont sous R45, « Usure de la temporisation » ; voir aussi S43.

Précisions du 2026-12-11 (tâche 2.0a, réponse à T2 ; propositions au point 36).
- **Entre deux désignations**, le défenseur désigné garde son option (et, pour une coupe, son partenaire X). Sa **cible**, elle, est recalculée à chaque pas sur l'état du pas : il suit le porteur. Si le porteur sort de son rayon de sortie entre deux désignations, il continue jusqu'à la désignation suivante, qui refait le test du rayon.
- **Les trois notes** se calculent au pas de la désignation, sur l'état du pas. « Le ballon n'est pas `tenu` » se lit dans la photo (état du ballon) : c'est la réponse à la contradiction (3) notée sous R87.
- **Cadrer.** « Son propre but » est celui du défenseur. Si le porteur est à moins de `defense.distance_cadrage` du centre de ce but, la cible est ce centre.
- **Couper.** Les partenaires du porteur sont ses coéquipiers de champ ; à valeur égale, X est le plus petit numéro. La ligne est le segment [porteur, X], positions de l'état du pas.
- **Motif.** Le défenseur désigné porte toujours le motif de son option, même quand sa cible est déjà l'endroit où il se trouve (S30 (a), cran 1) : sur ce point R75 passe avant la règle « dernière correction qui a déplacé la cible » de R29.
- **Ce qu'on voit quand la cible bouge** (R8, « cible qui bouge »). Le défenseur qui cadre un porteur en marche ne se tient pas à `defense.distance_cadrage` exactement : il suit son point de cadrage avec un retard. Dans S29 (porteur à 2 m/s), il vient d'abord jusqu’à 0,55 m du porteur (programme), puis se tient à 1,78 m de lui (calcul à la main, pas par pas ; `calculs/defense.py` fait foi).

R77. [É2] [AV] Alignement de la ligne. Le u visé de chaque membre de la ligne défensive (R22) devient celui du meneur, calculé après R23 et R24. Motif `alignement`. (V : S36 ; exemple 3.)

R78. [É2] [AV] Marquage. Pour un joueur de champ sans ballon qui n'est pas le défenseur désigné : soit X l'adversaire de champ, autre que le porteur, le plus proche de sa position visée T, s'il est à `marquage.rayon` ou moins de T. Soit M le point à `marquage.distance` de X, sur le segment X – centre de son propre but. T devient T + k × (M − T), avec k = `marquage.part_base` × (1 + s(serrage_marquage)). Pour un membre de la ligne, seule la composante v change. Motif `marquage`. (V : S37.)

Précisions du 2026-12-12. Ce sont des choix de la tâche 2.2b, tranchés par le CTO (`memoire/seances/2026-12-12-etape-2-tache-2-2b/chef-cto.md`, point 2) et écrits par `design-technique`. Le code de 2.2b les applique déjà.
- **À la mise en place, seule R77 joue.** Au pas 0 et à la mise en place d'une reprise, R78 ne s'applique pas : les adversaires ne sont pas encore posés, et le marquage lirait des positions provisoires. Cela ne se voit qu'au pas 0.
- **Le tireur d'une remise peut être marqué.** Il ne tient pas le ballon : ce n'est donc pas « le porteur » exclu ci-dessus. La distance de R66 s'impose ensuite à son marqueur, qui est repoussé comme tout adversaire.
- **X à moins de 2 m de son but.** Si X est à moins de 2 m du centre de son propre but, M est le centre du but. C'est le même choix que pour le cadrage. Le segment X – centre du but serait trop court pour y placer M à `marquage.distance`.

R79. [É2] [AV] Couverture. Quand un défenseur désigné existe, son partenaire de champ le plus proche de la position visée T0 qu'il a quittée déplace sa propre cible T vers T0 : T devient T + `defense.part_couverture` × (T0 − T). « Le plus proche » se mesure entre la position visée T du partenaire, avant couverture, et T0, pas depuis sa position réelle (réponse à P15) ; à égalité, le plus petit numéro. Motif `couverture`. (V : S38.)

Renvoi du 2026-12-13 (`design-tactique`, ligne 22 des principes, pas encore codé). Le choix du défenseur désigné (R75) reçoit un rang de plus : un joueur que le porteur a dépassé n'est désigné que si aucun partenaire placé côté but n'a le porteur dans son rayon, et une désignation est refaite au pas où le défenseur désigné est dépassé (**R106**, plus bas, après R105). Le défenseur de la ligne passé par le ballon revient en courant (**R107**). R75 et R79 ne sont pas récrites.

Précision (design-tactique, 2026-12-12, à coder dans une petite tâche avant 2.3a). Comme pour la désignation de R75, un joueur que R57 envoie vers le ballon (motif `interception` ou `ballon_libre` dans l'état du pas, lu comme en T1) ne peut pas être le partenaire qui couvre : on prend le plus proche de T0 parmi les autres, sinon la Physique remplacerait sa cible et personne ne couvrirait.

Précisions du 2026-12-11 pour R77, R78 et R79 (tâche 2.0a, réponse à T3 ; propositions au point 37).
- **Ordre sur un même joueur** : celui de R29 (R21, R23, R24, R77, R78, R79, puis R75). Chaque correction part du résultat de la précédente. Le motif est celui de la dernière qui a réellement déplacé la cible (R29) : un membre de la ligne que le marquage a décalé en largeur porte `marquage`, un membre aligné et rien d'autre porte `alignement`, le meneur (que R77 ne déplace pas) porte `placement`.
- **R77.** Le u du meneur est son u **visé** après R21, R23 et R24, pas sa position réelle, même quand le meneur est le défenseur désigné et a quitté la ligne.
- **R78.** Elle ne vaut que pour l'équipe sans ballon (R29). T est la cible après R77. La position de X est sa position réelle dans l'état du pas ; à distance égale, le plus petit numéro. « Son propre but » est celui du marqueur. Au cran 1, k = 0 : pas de marquage. **Deux joueurs peuvent marquer le même adversaire** : rien ne les répartit avant l'étape 4 (information pour l'Équilibreur).
- **R79.** T0 est la position visée du défenseur désigné après R21, R23, R24 et R77 (R78 ne le concerne pas). Le partenaire est un joueur de champ qui décide, autre que le défenseur désigné ; son T est sa cible après R78. Proposition : pour un membre de la ligne défensive, seule la composante v change, comme en R78, pour que la ligne reste alignée.
- **Pendant un ballon mort** (R66) : R77 et R78 s'appliquent aux cibles calculées « comme si le ballon était au lieu de la remise » ; R79 et R75 non, puisqu'il n'y a pas de défenseur désigné. Le repoussage de R66 et le retour dans son camp de R95 passent après.

R80. [É2] [Q5] Tenter un tacle. Le défenseur désigné tente le geste `TACLER` au pas où il est à `tacle.distance` ou moins du porteur, hors délai de R84, si la chance Pdef qu'il estime par R83 est au moins `tacle.seuil` − A × `tacle.part_agressivite`. A = borner(s(agressivite_duel) + s(bloc.agressivite_tacles), −1, 1). (V : S31, S32.)

Précisions du 2026-12-11 (tâche 2.0a, réponses à T6 et T7).
- **Le test est refait à chaque pas**, pas seulement aux désignations, et quelle que soit l'option du défenseur désigné (cadrer, couper, presser). La distance est lue sur l'état du pas, borne comprise.
- **Ce que le geste porte (T6, confirmé par le CTO).** L'adversaire visé et **l'agressivité**, parce que la Physique ne lit pas la tactique et que R82 en a besoin. Elle s'écrit en cran entier de 1 à 5 : cran = 3 + 2 × A (A ne prend que les valeurs −1 ; −0,5 ; 0 ; +0,5 ; +1). La Physique retrouve A = (cran − 3) / 2. Un cran hors de 1 à 5 est refusé et compté.
- **« Hors délai de R84 »** : ni le porteur ni le défenseur n'ont pris part à un duel au sol dans les `duel_sol.delai` derniers pas (précision sous R84), et le défenseur n'est pas éliminé.
- **Jamais de tacle** sur le gardien provisoire (R71), ni quand le ballon n'est pas `tenu` : dans le cas du contrôle raté (R75), le défenseur désigné peut presser, il ne tacle pas ; c'est la course au ballon (R57) qui règle ce ballon.
- **Une seule formule.** La chance estimée est celle de R83, calculée par la même fonction que celle de la Physique, sur l'état du pas (plan technique, tâche 2.3c).

Retouche du 2026-12-13 (`design-tactique`, ligne 20 des principes). Le texte de R80 ne change pas, mais il ne suffit plus : le geste n'est tenté que si, en plus, le défenseur est couvert par un partenaire ou s'il est le dernier défenseur. La condition est écrite en **R102** (plus bas, après R101), à coder avec R80 dans la tâche 2.3c.

R81. [É2] [Q2] Duel au sol. Un duel au sol naît d'un geste `TACLER` (R80) ou d'un geste `DRIBBLER` (R47) qui vise un adversaire à portée. Les deux gestes au même pas, l'un visant l'autre, font un seul duel. Un duel est résolu en une fois et écrit un seul événement `duel`. (V : S31, S33.)

Précisions du 2026-12-11 (tâche 2.0a, réponse à T5 ; proposition au point 38).
- **« À portée » : ce que la Physique contrôle**, sur l'état du pas, avec les mêmes bornes que la Décision. `TACLER` : le joueur visé tient le ballon (`tenu`, remise jouée), n'est pas le gardien provisoire, et le tacleur est à `tacle.distance` ou moins de lui (borne comprise). `DRIBBLER` : le geste vient du porteur et l'adversaire visé est un joueur de champ à moins de `dribble.distance` de lui (borne exclue, comme R47). Dans les deux cas, aucun des deux joueurs n'est dans le délai de R84, et le tacleur n'est pas éliminé. Un geste qui ne remplit pas ces conditions est refusé et compté (« anomalie technique »), jamais corrigé. L'angle « devant » de R47 est un critère de choix de la Décision : la Physique ne le recontrôle pas.
- **Le lieu du duel** (champ `position` de l'événement `duel`) : la position du porteur dans l'état du pas.
- **Un seul duel par porteur et par pas.** Il n'y a qu'un défenseur désigné par équipe : un porteur ne peut pas recevoir deux tacles au même pas. S'il dribble un adversaire X pendant qu'un autre adversaire Y le tacle, proposition : seul le tacle de Y fait un duel (déclencheur `tacle`) ; le dribble est sans objet, il n'est ni résolu ni compté comme anomalie, et il n'y a pas de conduite vers D.
- **`tacle_et_dribble`** : le `defenseur` de l'événement est le tacleur ; le tirage de faute a lieu (R82).

R82. [É2] [Q1] Faute. Le tirage de faute n'a lieu que si le duel contient un geste `TACLER` (déclencheur `tacle` ou `tacle_et_dribble`) : un duel né d'un dribble seul, face à un défenseur qui ne tacle pas, va droit à R83, sans tirage du flux `arbitre` (réponse à P6 ; c'est ce que dit Q1 : une faute ne naît que d'un tacle). Quand il y a tacle, avant de résoudre le duel : Pfaute = borner(`faute.base` + `faute.part_dos` (si le tacle vient de dos, R83) + `faute.part_agressivite` × A, `faute.min`, `faute.max`). Tirage U du flux `arbitre` : si U < Pfaute, le duel donne une faute du défenseur (événements `duel`, issue `faute`, puis `faute`, puis `ballon_mort`). L'arbitre est neutre : ni sévérité variable, ni avantage, ni carton à ces étapes. (V : S34.)

Précisions du 2026-12-11 (tâche 2.0a, réponse à T6).
- **A** arrive dans le geste `TACLER` (précision sous R80) : la Physique ne lit aucun réglage tactique. Dans un duel `tacle_et_dribble`, c'est le A du tacle.
- **« De dos »** : a = −1 dans R83, calculé sur l'état du pas.
- **Ordre des tirages.** D'abord U du flux `arbitre`. S'il y a faute, aucun tirage du flux `physique` n'est fait pour ce duel. Sinon, le U de R83 dans le flux `physique`.
- **Le lieu de la faute** (champ `position` des événements `faute` et `ballon_mort`, et lieu du coup franc de R65) : la position du porteur, qui est la victime, dans l'état du pas. Le ballon y est laissé (R91).
- **Dans la surface** (R65) : « la limite de cette surface » est faite de ses trois côtés tracés dans le terrain ; la ligne de but n'en fait pas partie. Le point le plus proche se cherche sur ces trois côtés.
- **Lignes écrites au pas de la faute, dans cet ordre** : `duel` (issue `faute`, `joueur` : le porteur, noté vainqueur), `faute`, la fin de la conduite en cours s'il y en a une (R61), `ballon_mort` (issue `faute`), `phase` ; pas de ligne `possession`, l'équipe de la victime l'a déjà.

R83. [É2] Résolution, s'il n'y a pas faute. Pdef = bornerP(`duel_sol.base` + `duel_sol.poids_attributs` × (n(tacle) du défenseur − n(dribble) du porteur) + `duel_sol.poids_angle` × a + `duel_sol.poids_vitesse` × e).
- a, l'angle : soit φ l'angle entre la direction de jeu du porteur (sa vitesse si elle dépasse `duel_sol.vitesse_direction`, sinon la direction du but adverse) et la direction du défenseur vu du porteur. a = +1 si φ ≤ `duel_sol.angle_face` degrés (de face), 0 jusqu'à `duel_sol.angle_dos` degrés (de côté), −1 au-delà (de dos).
- e, l'écart de vitesse : borner((vitesse du défenseur − vitesse du porteur) / `duel_sol.ecart_vitesse`, −1, 1).
Tirage U du flux `physique` : si U < Pdef, issue `ballon_gagne` ; sinon, issue `defenseur_elimine`. (V : S31 sur vingt graines : les trois issues apparaissent.)

Précisions du 2026-12-11 (tâche 2.0a ; lectures que suit `calculs/defense.py`). Tout se lit sur l'état du pas. Les deux « vitesses » de e sont des grandeurs (longueur du vecteur vitesse), sans signe. « La direction du défenseur vu du porteur » va de la position du porteur à celle du défenseur ; si les deux positions sont confondues, a = 0. Les bornes des angles sont comprises du côté écrit (« φ ≤ »). Le « porteur » est le joueur qui tient le ballon ; le « défenseur » est l'autre joueur du duel, qu'il tacle ou qu'il soit dribblé.

R84. [É2] Suites. `ballon_gagne` : le défenseur tient le ballon (`possession`, issue `tacle`). `defenseur_elimine` : le défenseur ne bouge plus et ne tente rien pendant `duel_sol.duree_elimination` pas (motif `elimine`) ; le porteur garde le ballon et, s'il dribblait, conduit vers D (R47). `faute` : R65. Un même porteur ne dispute pas deux duels au sol à moins de `duel_sol.delai` pas d'écart. (V : S31, S33.)

Précisions du 2026-12-11 (tâche 2.0a, réponses à T7 et T13 ; propositions au point 38). Soit p le pas du duel.
- **`ballon_gagne`.** Le ballon passe au défenseur et prend sa position (il saute de 1,5 m au plus, comme après un arrêt du gardien). Le défenseur est un porteur qui vient d'obtenir le ballon : il attend `controle.delai` (R31). La conduite en cours de l'ancien porteur se termine (R61).
- **Le délai, compté par joueur** (proposition ; le plan technique tient déjà « le pas du dernier duel au sol de chaque joueur »). Un joueur qui a pris part à un duel au sol au pas p, comme porteur ou comme défenseur, n'en dispute aucun autre avant le pas p + `duel_sol.delai` : jusque-là il ne tacle pas, ne dribble pas (R47 n'est pas évaluée), ne peut être ni taclé ni dribblé. Cela contient la règle écrite (« un même porteur ») et répond à la question du plan : l'ancien porteur ne reprend pas le ballon par un tacle au pas suivant.
- **`defenseur_elimine`.** Le défenseur est éliminé du pas p au pas p + `duel_sol.duree_elimination` − 1 ; il redécide au pas p + `duel_sol.duree_elimination`. Au pas p, la Physique annule son déplacement. Proposition : « ne bouge plus » veut dire allure 0 dans R8 : il freine au plus fort et s'arrête, il ne se fige pas net s'il était lancé. Il ne tente aucun geste, pas même un contrôle si le ballon lui arrive dessus ; il ne compte ni pour R57, ni pour R75, ni pour R79, ni pour R85. Il compte dans les calculs des autres (pression, lignes de passe, hors-jeu), comme un joueur figé. Son motif est `elimine` du pas p au dernier pas de l'élimination. La Décision le lit dans la photo (« éliminé jusqu'au pas … », plan technique, tâche 2.1). **Borne comprise (choix du code de la tâche 2.1, accepté par le CTO le 2026-12-11)** : le pas écrit dans « éliminé jusqu'au pas » est le **dernier** pas de l'élimination, p + `duel_sol.duree_elimination` − 1 ; le joueur est éliminé tant que le pas courant est inférieur ou égal à ce nombre. `calculs/defense.py` compte de la même façon (contrôlé à la lecture, partie 3, `s31-force` : duel au pas 1, durée 10, « il redécide au pas » 1 + 10 = 11, donc éliminé des pas 1 à 10, « éliminé jusqu'au pas » = 10).
- **Le porteur qui a gagné.** S'il dribblait : il conduit vers D comme après un geste `CONDUIRE` (R61 : allure 1, vitesse maximale multipliée par `conduite.part_vitesse`, motif `conduite`, poursuivie par la Physique), jusqu'à sa décision suivante, `decision.periode` pas après celle du dribble ; arrivé en D avant, il y attend. C'est une conduite de R61 : elle commence au pas p si aucune n'était en cours, et écrit sa ligne `conduite` quand elle se termine. S'il était seulement taclé : il continue ce qu'il faisait.
- **`faute`** : précisions sous R82 ; la remise suit R93 et R67.
- **Joueur « déplacé par la situation » (T13 ; demande à la Technique).** Sa vitesse, dans l'état, est celle de son déplacement (R83 en a besoin). Son déplacement imposé prend fin au pas où un duel au sol auquel il prend part est résolu, quelle que soit l'issue : à partir de l'opération 3 de ce pas il est un joueur ordinaire, qui décide, lancé à la vitesse qu'il avait. Sans cela, la victime de S34 ne pourrait pas tirer son coup franc (un joueur déplacé ne décide rien). En S29, où il n'y a pas de duel, le porteur reste déplacé jusqu'au bout.

Retouche du 2026-12-13 (`design-tactique`, ligne 21 des principes). L'élimination ne change pas. Ce que fait le défenseur battu quand il redécide est écrit en **R103** (plus bas, après R101) : il court et se replace derrière le ballon, au lieu de trottiner vers sa place.

R85. [É2] [Q2] Duel aérien. Au premier pas où un ballon lobé redescend à hauteur de tête (R15) avec, à `duel_aerien.rayon` ou moins de lui au sol, au moins un joueur de champ de chaque équipe, le plus proche de chaque équipe tente le geste `DISPUTER_DE_LA_TETE`. Portée d'un joueur : Rj = taille / 100 + `duel_aerien.detente` × n(detente) + `duel_aerien.timing` × (n(timing) − 0,5). Chance du joueur A : bornerP(`duel_aerien.base` + `duel_aerien.pente` × (RA − RB)). Tirage U du flux `physique`. Événement `duel`, sorte `aerien`. S'il n'y a des joueurs que d'une équipe, il n'y a pas de duel : le ballon continue de descendre et se contrôle du pied (R58). Précisions de la reprise (P3, P7). « Hauteur de tête » : au-dessus de `ballon.hauteur_pied` et au plus `ballon.hauteur_tete`. Comme tout contact, le duel se cherche le long du segment du pas (R1, R10) : il a lieu au premier point de la descente où les deux conditions sont réunies. Le gardien provisoire n'y prend jamais part (R72) ; la priorité avec sa prise de balle est dite en R70. Conséquence, calculée avec les valeurs de départ : si les joueurs attendent au point de chute, le ballon n'entre dans leur rayon de 1,5 mètre qu'un dixième de seconde avant de toucher le sol ; il n'est alors à hauteur de tête que si la passe lobée fait plus de 32 mètres environ. Un ballon lobé plus court leur arrive dans les pieds, sans duel. C'est une information pour l'Équilibreur (test `NSO-C8`), pas une règle. (V : S35.)

Précisions du 2026-12-11 (tâche 2.0a, réponse à T8 ; propositions au point 39).
- **Quel ballon.** Tout ballon libre en l'air qui n'est pas un tir, pendant qu'il descend (vitesse verticale négative au point du contact). Proposition : cela vaut aussi après un rebond (R57 traite déjà le ballon entre deux rebonds comme un ballon lobé). Le premier rebond d'une passe lobée monte à 1,23 m : il peut donc y avoir un duel de la tête entre 1,23 m et 1,0 m. Sans cela, ce ballon ne serait jouable par personne tant qu'il est au-dessus de `ballon.hauteur_pied` (R15).
- **Qui dispute.** Dans chaque équipe, le joueur de champ qui décide le plus proche du ballon au sol, au point du contact ; jamais un joueur éliminé (R84), figé, ni le gardien. Le geste `DISPUTER_DE_LA_TETE` est écrit par la Physique (confirmation de la ligne de R87).
- **Qui porte la chance.** « Le joueur A » est celui de l'équipe A : p = bornerP(`duel_aerien.base` + `duel_aerien.pente` × (portée du joueur de l'équipe A − portée du joueur de l'équipe B)). Si U < p, le joueur de l'équipe A gagne ; sinon celui de l'équipe B. Comme la base vaut 0,5, aucune équipe n'est avantagée.
- **L'événement `duel`** : `position` est la position au sol du ballon au point du duel ; `joueur` le vainqueur ; `declencheur` : `tete`. Les champs `porteur` et `defenseur` y sont écrits avec la valeur `null` : ils ne sont pas omis (choix du code de la tâche 2.1, accepté par le CTO le 2026-12-11). Raison : une ligne `duel` a toujours les mêmes champs, quelle que soit sa sorte ; un outil qui lit le journal n'a pas à tester leur présence.
- **La passe, le centre ou le dégagement en cours** (R60, qui le dit déjà) : issue `recue` si le vainqueur est un partenaire du frappeur, `contree` sinon ; `touche_par` : le vainqueur ; `arrivee` : le point du duel ; `pas_fin` : le pas du duel. Les signalements de hors-jeu tombent (R62).
- **Hors-jeu.** Proposition : si le joueur de l'équipe du frappeur qui disputerait le duel est signalé hors-jeu (R62), le jeu s'arrête avant le duel, comme pour un contrôle : aucun tirage, aucune ligne `duel` ; les lignes de R62.
- **Une égalité à connaître.** Un joueur posé exactement au point de chute voit le ballon entrer dans son rayon à une distance égale à `duel_aerien.rayon` au dernier point d'un pas (S35). « Ou moins » compte l'égalité ; selon l'arrondi, le moteur peut écrire le duel un pas plus tard, au même point.

R86. [É2] Le vainqueur d'un duel aérien joue le ballon de la tête : le ballon devient libre au sol, à la vitesse `duel_aerien.vitesse_tete`, vers son partenaire de champ le plus proche (ou vers le centre du but adverse s'il n'y en a aucun à moins de `duel_aerien.portee_tete`), direction tournée de z × `duel_aerien.erreur_angle` degrés. Ce n'est pas un événement `passe`. La possession ne change que si un joueur obtient ensuite le ballon `tenu` (R17). (V : S35.)

Précisions du 2026-12-11 (tâche 2.0a, réponse à T9). **Le tirage z** vient du flux `physique`, juste après le U du duel (R85). **« Son partenaire de champ le plus proche »** : le plus proche du vainqueur, lui-même exclu, distance mesurée depuis la position du vainqueur ; à égalité, le plus petit numéro. La portée `duel_aerien.portee_tete` se mesure de la même façon. **La direction** va de la position au sol du ballon au point du duel vers la position de ce partenaire (ou vers le centre du but adverse), dans l'état d'après l'opération 4 ; le ballon repart de ce point, à hauteur nulle. Le vainqueur devient le dernier joueur à avoir touché le ballon et ne peut pas le contrôler pendant `controle.delai_passeur` (R58). Pour R57, c'est un ballon au sol en mouvement **sans partenaire visé** : dans chaque équipe, le joueur au plus petit temps d'accès y court.

Relecture du 2026-12-13 contre la fiche de recherche 05 (`design-tactique`, lignes 23 à 25 des principes). Les textes de R85 et de R86 ne changent pas, mais ils ne suffisent plus : sur un ballon disputé les joueurs vont à sa rencontre au lieu de l'attendre au point de chute (**R108**) ; un joueur seul sous ce ballon le joue de la tête sans duel (**R109**) ; devant son propre but la tête est un dégagement haut, large et loin, et R86 ne vaut plus qu'ailleurs (**R110, R111**) ; un partenaire couvre celui qui va au duel (**R112**). Ces règles sont plus bas, après R107 ; à coder dans la tâche 2.4.

#### Protéger l'axe et le but (R97 à R101, 2026-12-13, par `design-tactique`)

```
RELECTURE TECHNIQUE — 2026-12-13 (design-technique ; rien n'a été lancé)
VERDICT : codable après retouches. Les retouches de lecture sont faites (« Précisions du 2026-12-13 », plus bas,
  et S50 au tableau des situations). Aucun champ nouveau dans l'état ni dans la photo : R97 à R101 se recalculent
  à chaque pas, sans mémoire ; au changement de possession elles cessent d'elles-mêmes (l'équipe n'est plus
  « sans ballon »). Tout se branche dans Cibles() de DecisionDesJoueurs.cs, la désignation étant déjà connue.
À PRÉCISER (problèmes de fond, renvoyés à design-tactique, non tranchés) :
  1. Frontière de la zone. Seule R99 monte « peu à peu » (g). R98, R100 et R101 jouent en entier dès dB = 25 m :
     pour 10 cm de ballon, la cible d'un fermeur saute de plusieurs mètres (environ 5,7 m dans le cas du
     programme, à confirmer), et elle oscille si le ballon reste près de 25 m. R18 a une marge pour cela ; ici, rien.
  2. Ballon sur le côté. F est le point le plus proche de la ligne de tir : un central visé en (8 ; 5), ballon en
     (10 ; 20), descend à environ 3,6 m derrière sa ligne (à confirmer). Le point 50 dit « la ligne n'est plus
     droite » mais pas de combien, ni l'effet sur le hors-jeu (R26, R62).
  3. Deux fermeurs du même côté reçoivent le même G* : ils se placent sur la même ligne de tir, l'un derrière
     l'autre. La phrase « pas l'un derrière l'autre » de R100 n'est vraie que s'ils viennent des deux côtés.
  4. Un fermeur qui rentre entre dans son rayon de sortie (S50 : 6,59 m du porteur, rayon 8 m) : à la désignation
     suivante il devient le défenseur désigné, l'autre devient couvreur, et ils finissent l'un derrière l'autre.
     C'est la lecture stricte de R75 ; à dire si c'est voulu. S50 est retouchée pour ne montrer que R100.
  5. Allure du couvreur et des fermeurs : la règle ne la donne pas. Lecture retenue : R28 (0,7 au cran 3),
     comme R79. Un joueur qui « ferme l'angle » en trottinant : à confirmer ou à changer.
  6. Ballon mort : R97 coupe tout pendant un ballon mort, donc aussi sur un coup franc ou une touche près du but ;
     tout s'allume d'un coup au pas de la remise.
CONTRADICTIONS : aucune avec R75 à R80 une fois les précisions lues. Avec le code : Couvrir() (R79) n'écarte pas
  encore le joueur que R57 envoie au ballon ni le joueur éliminé (précision du 2026-12-12 sous R79) ; R101 en a besoin.
AJOUTS AU MODÈLE DE DONNÉES : motif `fermeture_axe` (section des listes fermées). Sept valeurs `axe.*` : fichier de réglage.
NOMBRES : `python3 specs/moteur-de-match/calculs/proteger_axe.py` (jamais lancé ; le CEO le lance). On doit voir
  « RÉSULTAT : aucun écart » et, pour S49 à S51, « dans le triangle : oui ».
```

**Décisions du tour 2 (2026-12-13, `design-tactique`), en réponse aux six points « À PRÉCISER » ci-dessus.** Le programme a tourné depuis (`calculs/proteger_axe-sortie.txt` : « RÉSULTAT : aucun écart »). Source unique : `recherche/tactique/04-proteger-l-axe.md` ; aucune recherche nouvelle. Aucun nombre de S49 à S51 ne change. Deux valeurs nouvelles, toutes deux sans source (`axe.marge_entree`, `axe.recul_max`) ; quatre points nouveaux à valider (54 à 57).
1. *Frontière.* Entrée progressive, sans mémoire : une part h, nulle à 25 m et entière 3 m plus près, multiplie le déplacement de R98, R100 et R101 (texte dans R97). Le saut de 5,74 m pour 10 cm de ballon devient un glissement d'environ 19 cm ; plus d'oscillation. **Sans source** (aucune fiche ne dit comment un bloc entre dans cette défense) : point 54. *Limite connue, non traitée* : un saut de même nature reste quand l'écart d'un candidat franchit `axe.rayon_fermeture`, ou quand deux candidats échangent leur rang ; à regarder en match avant d'y toucher.
2. *Ballon sur le côté.* **Non voulu au-delà d'un petit recul.** Effet décrit : R26 et R62 lisent le u de l'avant-dernier défenseur ; un fermeur descendu 3,64 m sous sa ligne devient cet avant-dernier, les attaquants peuvent donc viser (R26) et recevoir sans être signalés (R62) 3,64 m plus près du but. Un seul joueur qui fait reculer la ligne contredit « the line must advance and drop as one » (G5). Décision : un fermeur ne descend pas de plus de `axe.recul_max` (1 m) sous son u visé (texte dans R100) ; la ligne de hors-jeu ne recule donc jamais de plus de 1 m du fait d'un fermeur. ~~Dans le cas du programme (ballon en (10 ; 20), central visé en (8 ; 5)), le central n'est plus fermeur : il reste dans sa ligne et garde son marquage.~~ **Phrase fausse, corrigée au tour 3 (plus bas)** : avec la limite écrite ici, le central restait fermeur et glissait de 6,59 m vers le côté du ballon ; la règle est retouchée pour qu'il reste près de sa place. Sens : G5 ; **la valeur est sans source** : point 55. *Le couvreur de R101 n'est pas borné* : se tenir derrière celui qui sort est son rôle même (G3, fiabilité bonne) ; il peut donc encore faire reculer la ligne de hors-jeu ; dit au point 55.
3. *Deux fermeurs du même côté.* R100 corrigée : quand les deux G* tombent dans la même moitié du but, le second fermeur prend la borne de l'autre moitié. Deux corps sur la même ligne de tir masquent la même part du but (G6 compte la part du but masquée) : déduction, **sans source directe**, déjà couverte par le point 50 (« chacun sur une moitié du but »).
4. *Fermeur qui devient désigné.* **Voulu.** Le porteur à portée, l'un sort et cadre (R98), l'autre couvre derrière lui (R101) : c'est le premier et le deuxième défenseur de G3 (fiabilité bonne), et « retarder jusqu'à l'arrivée du soutien ». Les deux restent dans le triangle ; les autres candidats, s'il y en a, deviennent fermeurs à leur tour. S50 garde le cran 1 pour ne montrer que R100 ; une variante `cran-3` montre l'enchaînement, avec les nombres du programme.
5. *Allure.* **Gardée : R28**, comme le partenaire de R79 (0,7 au cran 3 de `rigueur_replacement`, 1 si la cible est à plus de `placement.distance_sprint`, 15 m). **Sans source** : la fiche 04 ne dit rien de la vitesse à laquelle un défenseur vient fermer. Point 56, avec l'autre choix (allure 1).
6. *Ballon mort.* Pendant un ballon mort, R99 et R100 jouent avec B = le lieu de la remise (lecture de R66 : « comme si le ballon était au lieu de la remise ») ; R98 et R101 ne jouent pas (pas de porteur, R75). Le bloc est ainsi déjà entre le ballon et le but au pas de la remise, au lieu de s'y mettre à courir. En pratique, seul un coup franc pour faute à 25 m ou moins du but est concerné : une touche est toujours à 34 m ou plus du centre du but, un six mètres et un coup d'envoi sont loin du but de l'équipe sans ballon. Sens : G4 (« défendre le but »), G5 (coups de pied arrêtés : « the central spaces are prioritised »). Le mur n'existe pas : hors périmètre. Point 57.
- *Ligne 5 du rapport de relecture* : S50 au cran 1, confirmé. *Ligne 14* : dans S51, A5 n'est **pas** membre de la ligne défensive ; « sans la règle » vaut donc (13 ; 2,5).
- *Pour le programme* (`calculs/proteger_axe.py`, à mettre à jour par `design-technique`, à relancer par le CEO) : les deux valeurs nouvelles, puis les trois « cas à chiffrer » (frontière, ballon excentré, deux fermeurs du même côté). On doit lire : frontière, un saut de quelques centimètres à quelques dizaines de centimètres pour 10 cm de ballon ; ballon excentré, ~~le central garde le motif `placement` ou `marquage`~~ (tour 3 : le central vise (7,12 ; 6,43), à moins de 1 m de sa position visée, motif `fermeture_axe`) ; même côté, A5 n'est plus à 0,00 m de la ligne ballon – A4. Les lignes CONFORME de S49 à S51 ne doivent pas bouger.
- *Relecture technique du tour 2 (2026-12-13, `design-technique` ; programme mis à jour, pas encore relancé).* VERDICT : les textes du tour 2 sont codables. Une retouche de lecture : la première phrase de R97 renvoie au cas « Ballon mort ». **À PRÉCISER, renvoyé à `design-tactique` :** (a) *ballon excentré* : calcul à la main, à confirmer par le programme : après R99 le central vise (8 ; 6,02) ; le point permis de la ligne de tir est (7 ; 13,45), à 7,49 m, donc **sous** le rayon de 8 m : il **reste fermeur**, ne recule que de 1 m, mais glisse d'environ 6,6 m vers le côté du ballon (cible (7,12 ; 12,56) avec h = 0,88). La phrase « le central n'est plus fermeur : il reste dans sa ligne et garde son marquage » du point 2 ci-dessus, et le « on doit lire » correspondant, ne tiennent donc pas avec les valeurs de départ : à dire si ce glissement est voulu, ou si l'écart doit se mesurer autrement. (b) *Bande d'entrée, R101* : à h = 0 le joueur déplacé est le couvreur de R101 (le plus proche de K) avec la cible de R79, alors que juste hors zone c'est le partenaire de R79 (le plus proche de T0) : si ce ne sont pas les mêmes joueurs, un petit saut reste à 25 m (au plus la part `defense.part_couverture` du chemin). Limite à accepter ou à corriger.
- **Décision du tour 3 (2026-12-13, `design-tactique`), réponse au point (a) ci-dessus : le glissement de 6,59 m est un défaut, la règle R100 est retouchée.** *Pourquoi ce n'est pas le geste d'un vrai central.* (1) Le coulissement du bloc vers le ballon (G5 ; fiche 01, « when the ball moves, the team moves ») est déjà porté par les photos (R21) et par le resserrement (R99) : la position visée (8 ; 6,02) du central en tient déjà compte ; R100 ajoutait 6,6 m par-dessus. (2) Ballon sur le côté, quand un défenseur sort (R98) et qu'un autre le couvre (R101), les deux sont déjà sur la ligne ballon-but ; les sources donnent au suivant un autre rôle : il « équilibre et protège l'espace » (G3, fiabilité bonne), le joueur du côté opposé « tucks in centrally » (G1), « the central spaces are prioritised » (G5). Aucune source lue ne dit qu'un central quitte l'axe pour se poser sur la ligne de tir d'un ballon excentré ; de (10 ; 20), le tireur ne voit le but que sous 8,6 degrés. (3) Le point 55, tel qu'il est proposé à Raphaël, dit « au-delà, il reste dans sa ligne et garde son marquage » : la règle écrite au tour 2 ne faisait pas ce qu'elle annonçait. *Retouche (texte dans R100)* : F redevient le point de la ligne de tir le plus proche du défenseur (comme au premier tour) ; la limite de recul ne déplace plus ce point le long de la ligne, elle réduit le trajet : si aller en F demande de reculer de plus de `axe.recul_max`, le défenseur ne fait que la part q du chemin qui le fait reculer de `axe.recul_max`. Aucune valeur nouvelle ; pas de saut (q varie sans rupture). *Nombres changés, calculés à la main, à confirmer par le programme* : ballon excentré, F = (4,36 ; 7,69), écart 4,00 m (au lieu de 7,49), recul libre 3,64 m, q = 0,275, cible (7,12 ; 6,43) au lieu de (7,12 ; 12,56), déplacement 0,97 m au lieu de 6,59 m, recul 0,88 m inchangé ; le central n'est alors **pas** dans le triangle, et c'est voulu. S49 à S51 et la frontière : aucun nombre ne change (aucun recul n'y dépasse 1 m, donc q = 1). « Deux fermeurs du même côté » : à relancer ; ne change que si un recul y dépassait 1 m. *Pour le programme* (`calculs/proteger_axe.py`, à mettre à jour par `design-technique`) : F sans la limite, q, la cible T + h × q × (F − T), et la ligne « ATTENTION » du ballon excentré à retirer. *Limite dite telle quelle* : sans défenseur désigné, un ballon très excentré peut n'avoir aucun défenseur de champ dans le triangle ; le point (b) de la relecture (bande d'entrée, R101) reste ouvert.
- *Relecture technique du tour 3 (2026-12-13, `design-technique` ; programme mis à jour, pas encore relancé).* VERDICT : codable, rien à deviner. Lectures, sans règle changée : « uT − uF ≤ `axe.recul_max` » borne comprise ; F plus haut que T donne q = 1 ; `axe.recul_max` à 0 donne q = 0 dès qu'il faut reculer (pas de division par zéro, le joueur ne bouge pas et garde son motif) ; l'écart et le choix des fermeurs se lisent sur F, avant q. À la main je retrouve les nombres du ballon excentré (F (4,36 ; 7,69), écart 4,00, q 0,275, cible (7,12 ; 6,43), 0,97 m) ; « deux fermeurs du même côté » ne change pas (reculs de 0,47 m et moins, q = 1) : A5 en (9,53 ; −0,58), A4 en (8,73 ; 0,69), à 1,50 m l'un de l'autre, A5 à 1,16 m de la ligne ballon – A4. Le programme contrôle désormais ces nombres (CONFORME / ÉCART). **Signalé à `design-tactique`, non bloquant** : un fermeur retenu par q < 1 occupe quand même une des `axe.nombre_fermeurs` places, sans être dans le triangle.

Premier grand principe de défense ajouté par la méthode A (`memoire/decisions/2026-12-13-methode-etape-2.md`). **Spécification seulement : rien n'est codé, et `jeu/donnees/reglages/agents.json` n'est pas touché** (sa liste de noms est stricte : les valeurs `axe.*`, sept au premier tour et neuf après le tour 2, y entreront avec le code). Sources : `recherche/tactique/04-proteger-l-axe.md` (références G1 à G7), signal de départ dans `memoire/seances/2026-12-13-defense-de-l-axe/diagnostic-ceo.md` (match 42 : 155 tirs sur 155 sans défenseur de champ dans le triangle tireur-poteaux, alors que 4 ou 5 défenseurs sont plus près de leur but que le tireur). Aucun chiffre n'est visé : la fiche 04 ne publie ni la part de tirs « ouverts » ni le nombre de défenseurs dans le triangle.

**Ce qui existe déjà, et pourquoi cela ne suffit pas (lecture de la spec et du code, sans rien lancer).**
- R76 « cadrer » place déjà le défenseur désigné à 2 m du porteur, sur le segment porteur – centre de son but : le point 1 de la demande est donc à moitié écrit. Mais ce défenseur n'existe que s'il a le porteur dans son rayon de sortie (8 m), il n'est désigné qu'une fois le ballon `tenu`, et « couper » ou « presser » peuvent l'emporter sur « cadrer ».
- R78 (marquage) vise bien un point « côté but » du joueur marqué, mais n'en fait qu'une part (0,3 au cran 3) et ne regarde jamais le ballon ; R79 (couverture) vise la place quittée par le défenseur désigné, pas la ligne ballon-but ; dans les deux, un membre de la ligne défensive ne change que de v.
- Aucune règle ne fait venir un joueur sur la ligne ballon-but parce que le ballon est près du but. **Hypothèse à vérifier par la Technique, non démontrée** : c'est la partie R100 (les fermeurs, qui suivent le ballon même pendant le vol d'une passe) qui pèsera le plus sur le signal du match 42, plus que la retouche du défenseur désigné.

R97. [É2] [AV, point 47] **Zone de danger.** Une équipe sans ballon (R17) est « en zone de danger » à tout pas où le ballon est en jeu (pas `mort` ; le ballon mort suit le cas « Ballon mort (tour 2) » écrit plus bas, qui prime sur cette phrase) et où dB ≤ `axe.distance_danger`, dB étant la distance entre la position au sol du ballon, B, et le centre de son propre but. Son intensité est g = borner01((`axe.distance_danger` − dB) / (`axe.distance_danger` − 16,5)) : 0 à l'entrée de la zone, 1 quand le ballon est à 16,5 m ou moins du centre du but (16,5 est la profondeur de la surface, une constante du terrain, pas un réglage). Si `axe.distance_danger` ≤ 16,5, g vaut 1 dans la zone. R98 à R101 ne s'appliquent qu'en zone de danger ; hors de la zone, rien ne change. Elles ne s'appliquent ni au gardien, ni à la mise en place (pas 0, reprise). B se lit dans l'état du pas, que le ballon soit `tenu` ou libre (passe en route comprise). (V : S50, variante `sans-axe`.)
- **Entrée progressive (tour 2, [AV, point 54]).** h = borner01((`axe.distance_danger` − dB) / `axe.marge_entree`) : 0 à l'entrée de la zone, 1 quand le ballon est entré de `axe.marge_entree` (à 22 m ou moins, avec les valeurs de départ). Si `axe.marge_entree` vaut 0, h vaut 1 dans la zone. Dans R98, R100 et R101, la cible n'est pas remplacée d'un coup : elle vaut C0 + h × (C1 − C0), C0 étant la cible sans la règle et C1 le point de la règle (chacune dit les siens). R99 garde g. h se recalcule à chaque pas, sans mémoire. *Sans source* : ni la forme ni la marge.
- **Ballon mort (tour 2, [AV, point 57]).** Pendant un ballon mort (sauf la mise en place), la zone se teste avec B = le lieu de la remise (R65), comme toute position visée sous R66 ; dB, g et h se calculent depuis ce lieu. R99 et R100 jouent ; R98 et R101 ne jouent pas, faute de porteur (R75). La Physique repousse ensuite, comme aujourd'hui, toute cible à moins de `remise.distance_adverse` du lieu (R66). Au pas de la remise, B redevient la position du ballon, qui est ce même lieu : aucun saut.
- *Comportement réel* : quand l'adversaire atteint le dernier tiers, l'accent passe sur « marquer, couvrir et défendre le but » (G4). *Fiabilité* : moyenne pour le sens ; **la distance est sans source**.

R98. [É2] [AV, point 48] **Le défenseur désigné se place côté but et ferme l'intérieur.** En zone de danger, le défenseur désigné (R75, inchangée) ne compare pas les trois notes de R76 : son option est « cadrer ». Sa cible est le point à `defense.distance_cadrage` du porteur, sur le segment qui va du porteur au point Gi de sa propre ligne de but, Gi = (0 ; −borner(vp, −3,66, +3,66) × `axe.part_interieur`), vp étant le v du porteur dans le repère du défenseur. Face au but (vp = 0), Gi est le centre du but, comme en R76 ; porteur excentré, Gi glisse vers le poteau opposé, donc le défenseur se tient un peu à l'intérieur de la ligne porteur – centre du but et laisse le couloir. Par construction, ce point est toujours dans le triangle porteur-poteaux. Si le porteur est à moins de `defense.distance_cadrage` de Gi, la cible est Gi. Motif `cadrage`. **Entrée progressive (tour 2)** : ce point est C1 ; tant que h < 1, le défenseur désigné compare encore les trois notes de R76 et garde son option, C0 est la cible de cette option, et sa cible est C0 + h × (C1 − C0), motif `cadrage` dès qu'elle a bougé ; à h = 1, le texte ci-dessus vaut tel quel. R80 (tacle) n'est pas retouchée : le test du tacle reste fait à chaque pas. (V : S49.)
- *Comportement réel* : rester entre l'attaquant et le but, « goal-side » (G1) ; « force them wide, rather than allowing them to come inside », approche en angle, ne pas être battu à l'intérieur (G2). *Fiabilité* : moyenne (une ou deux sources de formation, aucune mesure). **Sans source** : l'ampleur du décalage vers l'intérieur ; et le fait d'imposer « cadrer » (l'ordre « fermer, retarder, puis presser » est une déduction de la fiche 04, écrite nulle part).

R99. [É2] [AV, point 49] **Le bloc se resserre autour de la ligne ballon-but.** En zone de danger, pour chaque joueur de champ de l'équipe sans ballon, après R24 : soit (u ; v) sa position visée et vL le v du point de la droite B – centre de son but qui a le même u (vL = vB × borner01(u / uB) ; si uB = 0, vL = vB : un joueur plus haut que le ballon se resserre autour du v du ballon). Son v devient vL + (v − vL) × (1 − `axe.part_resserrement` × g). Son u ne change pas. Comme R23 et R24, cela fait partie du placement : aucun motif propre. (V : S50, les deux centraux partent de v = ±7 et sont d'abord ramenés à ±4,9.)
- *Comportement réel* : ballon d'un côté, le joueur du côté opposé « tucks in centrally » (G1) ; « the central spaces are prioritised » (G5) ; les joueurs loin du ballon se resserrent vers le centre (fiche 01, F2). *Fiabilité* : bonne pour le sens. **Sans source** : l'ampleur (aucune mesure publiée) ; et le choix de resserrer autour de la ligne ballon-but plutôt qu'autour de l'axe du terrain (les sources disent « centre » ; les deux coïncident quand le ballon est dans l'axe).

R100. [É2] [AV, point 50] **Les fermeurs : les défenseurs proches de la ligne de tir s'y placent.** En zone de danger, sont candidats les joueurs de champ de l'équipe sans ballon qui décident, autres que le défenseur désigné et le couvreur de R101, que R57 n'envoie pas vers le ballon (lecture de T1 sous R75), non éliminés, et dont la position visée T (après R77 et R78) vérifie uT < uB (ils sont plus près de leur ligne de but que le ballon). Pour chacun :
- vT = vB + (vT_joueur − vB) × uB / (uB − uT) : l'endroit de sa ligne de but que le ballon viserait en passant par lui ;
- G* = (0 ; borner(vT, −3,66 × `axe.part_cone`, +3,66 × `axe.part_cone`)) ;
- F = le point du segment [B, G*] le plus proche de T ; son écart = distance de T à F (0 s'il est déjà sur une ligne de tir qui arrive dans cette part du but). (Tour 3 : la phrase du tour 2, « pris parmi les points dont le u est au moins uT − `axe.recul_max` », est retirée ; elle faisait glisser le défenseur le long de la ligne de tir, jusqu'à 6,6 m de côté.)
- **Part permise par le recul (tour 3, [AV, point 55]).** q = 1 si uT − uF ≤ `axe.recul_max` (aller en F ne fait pas reculer de plus que la limite, ou fait monter) ; sinon q = `axe.recul_max` / (uT − uF). Le défenseur ne fait donc que la part du trajet vers F qui le fait reculer de `axe.recul_max` au plus.
Les fermeurs sont les `axe.nombre_fermeurs` candidats de plus petit écart parmi ceux dont l'écart est au plus `axe.rayon_fermeture` ; à égalité, le plus petit numéro.
**Deux fermeurs, deux moitiés du but (tour 2, remplace la phrase « venus des deux côtés »).** Soit F1 le fermeur de plus petit écart et F2 le suivant. Si leurs G* sont dans la même moitié du but (vG*1 × vG*2 > 0, ou tous deux nuls), F2 reçoit à la place la borne de l'autre moitié : G*2 = (0 ; −3,66 × `axe.part_cone`) si vG*1 > 0, (0 ; +3,66 × `axe.part_cone`) si vG*1 < 0 ; si vG*1 = 0, la borne du côté d'où vient F2 (signe de son vT avant bornage ; s'il est nul, la borne négative). Son F est recalculé sur ce nouveau segment, et son q avec lui ; son écart n'est pas testé une seconde fois (les deux lignes de tir s'écartent de 3,66 m au plus). Au-delà de deux fermeurs (`axe.nombre_fermeurs` à 3 ou plus), les suivants gardent leur G* : limite connue.
La cible d'un fermeur devient T + h × q × (F − T) (R97 ; F en entier quand h = 1 et q = 1), **en u comme en v, même pour un membre de la ligne défensive** : en zone de danger, R77 cède, mais de `axe.recul_max` au plus vers le but. Un fermeur ne marque plus quand h = 1 et q = 1 (sa cible ne dépend plus de R78) ; quand q est petit, il reste près de T, donc près de son marquage. Motif `fermeture_axe` s'il a été déplacé. Par construction, F est dans le triangle ballon-poteaux, et deux fermeurs posés en F se tiennent sur deux lignes de tir différentes, d'où qu'ils viennent ; un fermeur retenu par q < 1 peut rester hors du triangle (ballon excentré : voulu, décision du tour 3). Le choix est refait à chaque pas ; aucun tirage. (V : S50.)
- *Hors-jeu (tour 2).* R26 et R62 lisent le u de l'avant-dernier défenseur. Un fermeur qui descend sous sa ligne devient cet avant-dernier : les attaquants peuvent viser et recevoir d'autant plus près du but. Avec `axe.recul_max`, ce recul est de 1 m au plus par le fait d'un fermeur. Sens : la ligne « must advance and drop as one » (G5).
- *Comportement réel* : « défendre le but » avec des corps entre le ballon et le but (G4, G1) ; si un partenaire est battu, « the nearest defender needs to get across and close down the space » (G1) ; les modèles de buts attendus traitent « personne entre le tireur et le but » comme un cas à part (G6). *Fiabilité* : **faible à moyenne** : « fermer l'angle de tir » n'est écrit dans aucune source lue, c'est une déduction de la fiche 04 (principe 2, repère 2). **Sans source** : le rayon, le nombre de fermeurs, la part du but visée, et l'arbitrage « fermer plutôt que marquer ».

R101. [É2] [AV, point 51] **Le couvreur se place derrière celui qui sort, sur la ligne ballon-but.** En zone de danger, R101 remplace R79. Quand un défenseur désigné existe, soit K le point du segment [B, centre de son but] à la distance dK de B, dK = le plus petit de `defense.distance_cadrage` + `axe.distance_couverture` et de (`defense.distance_cadrage` + dB) / 2. Le couvreur est le partenaire de champ qui décide dont la position visée (après R78) est la plus proche de K, avec les exclusions de R79 (ni le défenseur désigné, ni un joueur que R57 envoie vers le ballon, ni un joueur éliminé) ; à égalité, le plus petit numéro. Sa cible devient K, en entier, en u comme en v, même s'il est membre de la ligne. **Entrée progressive (tour 2)** : K est C1 ; C0 est la cible que R79 lui donnerait s'il en était le partenaire (R79 telle qu'elle est écrite, ligne défensive comprise) ; sa cible est C0 + h × (C1 − C0), donc K en entier quand h = 1. Le recul du couvreur n'est pas borné par `axe.recul_max` (point 55). Motif `couverture`. Sans défenseur désigné, il n'y a pas de couvreur (les fermeurs de R100 jouent seuls). (V : S51.)
- *Comportement réel* : le deuxième défenseur couvre « à bonne distance et sous un bon angle », le troisième équilibre (G3) ; concordant avec G1 et la fiche 02 (D1, D2, D4). *Fiabilité* : bonne pour le rôle. **Sans source** : la distance (« bonne distance » n'est chiffrée nulle part).
- **Compensation d'un partenaire éliminé : la part simple est posée, le reste est renvoyé.** *Posé, sans règle ni seuil nouveaux* : quand le défenseur désigné perd un duel (`defenseur_elimine`, R84), R75 (c) refait la désignation au même pas ; le couvreur, qui se tient à 6 m du porteur avec les valeurs de départ (donc dans le rayon de sortie de 8 m), est le mieux placé pour devenir le défenseur désigné, et R101 choisit aussitôt un nouveau couvreur. C'est « le plus proche vient fermer l'espace, un autre prend sa place » (G1, fiabilité moyenne). *Limite, dite telle quelle* : cela ne marche que si le nouveau défenseur a le porteur dans son rayon de sortie, et cela ne peut se vérifier qu'une fois les duels au sol codés (S52, décrite plus bas, à créer à ce moment-là). *Renvoyé à une tâche suivante* : le défenseur battu sans duel (pris de vitesse, éliminé par une passe, sorti de sa ligne), dont le seuil de déclenchement est sans source (fiche 04, repère 4).

**Ordre d'application en zone de danger (complète R29).** R21, R23, R24, R99, R77, R78, puis R101 (à la place de R79), R100, enfin R75 avec la cible de R98. Le motif suit la règle de R29 (dernière correction qui a réellement déplacé la cible).

Précisions du 2026-12-13 (relecture de `design-technique`). Ce sont des lectures du texte, écrites pour que le code n'ait rien à deviner ; elles ne changent aucune règle. Celles qui portent « à confirmer » sont reprises dans la note de relecture en tête du bloc.
- **La zone se teste à chaque pas, sans mémoire** (R97 : « à tout pas »). Rien n'est gardé d'un pas à l'autre : ni les fermeurs, ni le couvreur. Au changement de possession, l'équipe qui gagne le ballon n'est plus « sans ballon » : R98 à R101 cessent pour elle au même pas.
- **R98 et l'option gardée par R76.** R76 garde l'option entre deux désignations. Lecture : à tout pas en zone de danger, la cible du défenseur désigné est celle de R98 et son motif `cadrage`, quelle que soit l'option gardée ; à un pas hors zone, sa cible est celle de l'option gardée (R76). Une désignation faite en zone enregistre l'option `cadrage`, sans partenaire X, et ne calcule pas les trois notes. **Tour 2** : cette lecture vaut quand h = 1 ; tant que h < 1 (bande d'entrée, R97), la désignation calcule les trois notes et garde son option comme hors zone, et la cible est le mélange écrit dans R98. La désignation elle-même (qui, quand : R75) ne change pas.
- **R98, le porteur.** C'est le porteur de R75 (ballon `tenu`, ou contrôle raté) ; le segment part de sa position, pas de celle du ballon. R99, R100 et R101 partent de B, la position au sol du ballon.
- **R100 et R101, « position visée »** : la cible après R99, R77 et R78, dans cet ordre, pas la position réelle du joueur. Les exclusions se lisent comme sous R75 (T1) : joueur qui ne décide pas, motif `interception` ou `ballon_libre` dans l'état du pas, joueur éliminé.
- **R101, K près du but.** Si dK dépasse dB (ballon à moins de `defense.distance_cadrage` du centre du but), K est le centre du but.
- **Allure** (gardée au tour 2, **sans source**, point 56). Le défenseur désigné court à l'allure 1 (R76). Le couvreur et les fermeurs suivent R28, comme le partenaire de R79 aujourd'hui.
- **Bornes.** « Au plus `axe.rayon_fermeture` » et « dB ≤ `axe.distance_danger` » : borne comprise. « Dans le triangle » : bords compris, comme le calcul du cône de R40.

**Ce que R97 à R101 ne lisent pas.** Aucun réglage tactique du joueur, aucun attribut : c'est un comportement de base, le même pour les deux équipes, clubs adverses compris (symétrie). Rien n'est donc offert au joueur ici ; point 53.

**Le terme de cône du tireur (R40, `LePorteurDecide.cs`, vers la ligne 319) : ce qu'il fait, et ce qui va changer.**
- *Ce qu'il fait.* Au moment où le porteur note l'option « tir », le code compte les adversaires de champ (gardien exclu) placés dans le triangle ballon – deux poteaux, divise par `tir.cone_plein` (3), plafonne à 1, et retire `tir.perte_cone` (0,2) × ce nombre à la réussite que le tireur **croit** avoir : −0,067 pour un défenseur, −0,133 pour deux, −0,2 pour trois ou plus. Ce terme n'agit que sur la décision de tirer. Il ne dévie pas le ballon : le contre réel est R55 (un joueur à 0,5 m ou moins de la trajectoire).
- *Aujourd'hui* il vaut toujours 0, puisque personne n'est jamais dans le triangle : le tireur se croit toujours libre.
- *Avec R98, R100 et R101*, le triangle contiendra souvent deux à quatre défenseurs (désigné, couvreur, deux fermeurs). À 14 m dans l'axe, sans pression, la réussite estimée passe d'environ 0,32 à 0,19 avec deux défenseurs et à 0,12 avec trois ; la note du tir (R41) de 0,29 à 0,15 puis à 0,08. Trois effets à attendre, aucun n'est une cible : (1) le porteur tirera moins quand l'axe est fermé et choisira plus souvent la passe ou la conduite ; (2) les tirs encore pris passeront plus souvent par R55 (tirs contrés) ; (3) **biais de sélection** : comme le tireur évite de tirer quand le cône est plein, les tirs réellement pris resteront plus « ouverts » que la moyenne des instants. Le relevé au moment de la frappe sous-estimera donc l'effet de la règle : c'est pourquoi le critère « terminé » se regarde aussi une seconde avant le tir, ce que la case « Cône du tir » trace déjà.
- *Rien n'est retouché* dans `tir.perte_cone` ni `tir.cone_plein`. S'il faut les revoir une fois des défenseurs présents (un tireur qui ne tire plus jamais, par exemple), ce sera sur un comportement constaté et sourcé, pas sur un total de tirs. Le tireur ne vise pas non plus à côté des défenseurs (R42) : signalé, hors de cette tâche.

**Critère « terminé », sans seuil chiffré (ce que Raphaël regarde au point d'arrêt).** `./simu rejouer --graine 42`, case « Cône du tir » cochée : sur de nombreux tirs, une ou plusieurs pastilles de l'équipe qui défend se trouvent **dans** le triangle en pointillé, une seconde avant le tir et au tir ; près de la surface, le joueur qui sort sur le porteur est entre lui et le but, un second se tient derrière lui, et les défenseurs voisins rentrent vers la ligne ballon-but au lieu de rester sur le côté. Le relevé `./simu match` (bloc « Défense des tirs ») est un signal à lire, pas une cible : « tous les tirs ouverts » était le défaut ; aucune part « normale » n'existe dans les sources.

**Demandes à la Technique** : un motif nouveau, `fermeture_axe`, dans le journal et la visionneuse ; neuf valeurs `axe.*` (sept du premier tour, plus `axe.marge_entree` et `axe.recul_max` au tour 2) ; la mise à jour de `calculs/proteger_axe.py` (décisions du tour 2, en tête du bloc) ; la possibilité de poser un joueur « éliminé » dès le départ dans une situation, si elle n'existe pas (S52).

#### Retarder avant de tacler, revenir côté but (R102 et R103, 2026-12-13, par `design-tactique`)

Lignes 20 et 21 de `principes-etape-2.md`. **Spécification seulement : rien n'est codé, aucun nombre n'a été calculé par un programme** (ceux de S53 et S54 sont faits à la main ; le CEO fera tourner un calcul). Sources : `recherche/tactique/05-jeu-de-tete-tacle-compensation.md` (question 2 : T1, T2, T3 ; question 3 : C1), `recherche/tactique/04-proteger-l-axe.md` (G1, G2, G3). Aucun chiffre n'est visé : le nombre de tacles d'un match (fiche statistiques 03) reste un signal à lire, jamais une cible. R102 est à coder **dans** la tâche 2.3c, avec R80 ; R103 dans une tâche à part, après.

**RELECTURE TECHNIQUE — 2026-12-13 (R102 à R105)**, par `design-technique`, skill `revue-technique-de-spec`, consigne `memoire/seances/2026-12-13-principes-suivants/consigne-design-technique-2.md`. Écrite ici et non en tête du fichier, parce qu'un autre agent écrit dans le fichier au même moment. **Rien n'a été lancé.**
- VERDICT : R102 et R103 **codables** (avec R80 et R84, tâches 2.3a à 2.3c). R104 et R105 **codables**, sous réserve des deux points « à préciser » ci-dessous. Dans les deux cas : `python3 specs/moteur-de-match/calculs/retarder_anticiper.py` (nouveau, jamais lancé) doit finir par « RÉSULTAT : aucun écart », ou ses lignes ÉCART sont à rendre à `design-tactique`. Il remplace le `calculs/anticipation.py` demandé plus bas.
- CE QUE LE MOTEUR A DÉJÀ (lu dans `jeu/src/`) : `ElimineJusquAuPas` sur le joueur de la photo ; le pas d'obtention du ballon (`Obtention`), donc le prochain pas de décision du porteur ; les notes du porteur sans bruit ni tirage (`NotesDuPorteur`, flux absent) ; le retard d'un adversaire avec sa propre réaction (`LaLigneDePasse.FermetureDUnAdversaire`) ; le partenaire visé d'une frappe (`NumeroVise`) et son « reste de réaction nul » (2.2h). CE QUI MANQUE : les deux marques (« en retour », « en anticipation ») dans l'état et la photo ; le flux `decision` dans la préparation du pas (aujourd'hui seul le porteur tire, dans sa propre décision).
- À PRÉCISER, par `design-tactique` (non tranché ici) : (1) R104, « un seul par lecture » : une lecture a lieu tous les `decision.periode` pas (5) et une marque dure 6 à 8 pas ; deux joueurs d'une même équipe peuvent donc être marqués en même temps, alors que le point 68 dit « un seul à la fois ». (2) R105 : quelle issue porte l'événement `anticipation` quand la marque tombe par une « fin sans attendre » (changement de possession, ballon mort, élimination) avant d'avoir été jugée. (3) R102, S53 : « presser » a pour cible le porteur lui-même (R76) ; un presseur qui retarde finit donc **sur** le porteur, pastilles confondues (le programme dit à quel pas), ce qui n'est pas « rester à distance ».
- CONTRADICTIONS : aucune trouvée avec R57, R75 à R80, R84, R97 à R101. Non relu faute de pouvoir lancer : l'affirmation « S29 à S34 et S43 ne changent pas ».
- COÛT DE R104 : par pas de lecture (un sur cinq), une évaluation du porteur de plus, sans bruit ; les retards par défenseur et par receveur sont ceux que cette évaluation calcule déjà pour ses fermetures, à réemployer plutôt qu'à recalculer. À mesurer par `tech-performance`.
- AJOUTS AU MODÈLE DE DONNÉES (reportés dans `specs/modele-de-donnees.md` au tour 2 de la relecture, sections 4.6, 5.2, 6.4 et 7) : joueur, « en retour » (numéro du porteur vainqueur) et « en anticipation » (porteur, receveur, point C, cause, pas L) ; motifs `retour` et `anticipation` ; événement `anticipation` ; cinq valeurs (`retard.distance_couverture`, `retour.marge`, `lecture.ecart_evident`, `lecture.bruit`, `lecture.chance_intuition`).

**Précisions de lecture pour R102 et R103** (`design-technique`, 2026-12-13 ; aucune règle n'est changée).
- R102 : un partenaire au même u que le porteur n'est pas « côté but » (le texte dit uX < uP) : il ne couvre pas et n'empêche pas d'être « dernier ». Les partenaires se lisent dans l'état du pas, comme la distance de R80.
- R103, ordre : la désignation de R75 est connue avant les cibles (R79 en a besoin). « Enfin R75 » veut dire : si le joueur en retour est le défenseur désigné, la cible et le motif de R76 ou de R98 remplacent ceux de R103.
- R103 : uB et `retour.marge` se lisent dans le repère de l'équipe qui défend ; la cible est recalculée à chaque pas (le ballon bouge).
- S54, « éliminé dès le départ (pas 1 à 10) » : élimination jusqu'au pas 10 compris, première décision au pas 11.

Notation : comme en R100, u se lit dans le repère de l'équipe qui défend (son but en u = 0). uP est le u du porteur, uB celui du ballon. « Côté but » d'un point veut dire : un u plus petit.

R102. [É2] [AV, points 58 à 61] **Retarder avant de tacler.** R102 ajoute une condition à R80, sans rien lui retirer. Au pas où R80 ferait tenter `TACLER` au défenseur désigné (distance, délai de R84, chance estimée au moins égale au seuil), le geste n'est tenté que si l'une des deux conditions suivantes est vraie, lues sur les positions réelles de l'état du pas :
- **(a) un partenaire le couvre** : il existe un joueur de champ de son équipe, autre que lui, non éliminé (R84), avec uX < uP et à `retard.distance_couverture` ou moins du porteur (borne comprise) ;
- **(b) il est le dernier défenseur** : aucun joueur de champ de son équipe, autre que lui, non éliminé, n'a uX < uP. Le gardien ne compte pas.
Sinon il **retarde** : il ne tente aucun geste et garde son option ~~et sa cible~~ (R76 ; R98 en zone de danger). Le test est refait à chaque pas, sans mémoire, comme celui de R80. (V : S53.)
**Corrigé au tour 4 (2026-12-13, point de fond (c), point 81)** : tant que ni (a) ni (b) n'est vraie, lues à chaque pas et à toute distance du porteur, la cible du défenseur désigné est le **point de cadrage** (R76 « cadrer » ; R98 en zone de danger) et son motif `cadrage`, même si son option est « presser » : il se tient à `defense.distance_cadrage` du porteur, côté but, au lieu de finir sur lui. Dès que (a) ou (b) est vraie, il reprend la cible de son option.
- *Ce que R102 ne change pas.* La désignation (R75), les trois notes (R76), le seuil et l'agressivité (R80), le duel et la faute (R81 à R83). Un défenseur qui retarde défend toujours un dribble : si le porteur le vise (R47), le duel a lieu, sans tirage de faute (R82), et il peut gagner le ballon. C'est « rester en équilibre et réagir au premier geste » (G2).
- *Qui contrôle.* La Décision seule, comme l'angle « devant » de R47. La Physique ne recontrôle pas (a) ni (b) : la liste « à portée » de R81 ne change pas, et un `TACLER` forcé par une situation (`s31-force`, `s34-force`) passe tel quel.
- *Qui compte comme partenaire.* Tout joueur de champ non éliminé, par sa position réelle : aussi un joueur figé ou posté par une situation, aussi un joueur « en retour » (R103). Un joueur éliminé ne couvre pas et n'empêche pas d'être « dernier ».
- *La touche lourde n'est pas écrite, et pourquoi.* La fiche 05 donne trois déclencheurs : touche lourde, couverture, dernier défenseur. Dans le moteur, le ballon d'un porteur reste `tenu`, collé à lui, pendant toute une conduite (R61) : il n'existe aucun moment où « le ballon s'éloigne du pied », donc rien que la règle pourrait lire. Le seul ballon qui s'éloigne est celui d'un contrôle raté, et il est déjà traité : la course au ballon (R57) et la hausse `defense.presser_ballon_libre` de R76 y envoient le défenseur tout de suite, ce qui est bien « if the opponent has a heavy touch attempt to tackle them immediately » (T2). Point 58.
- *Comportement réel* : « if the opponent has a heavy touch attempt to tackle them immediately, if not bide your time » (T2) ; un partenaire qui annonce sa couverture donne « greater confidence to commit » (T1) ; sans soutien, le défenseur retarde jusqu'à l'arrivée du soutien (G3) ; le dernier défenseur « simply has to make a challenge » (T1). *Fiabilité* (celle de la fiche 05, recopiée) : moyenne pour la touche lourde, **faible pour la couverture et le dernier défenseur** (T1 est l'analyse d'une seule action). **Sans source** : la distance de couverture ; la définition « dernier » par le u ; « dos au but » et les zones ne sont pas trouvés, donc pas écrits.

R103. [É2] [AV, points 62 et 63] **Le défenseur battu revient côté but.** R103 complète la suite `defenseur_elimine` de R84, sans toucher à l'élimination elle-même (durée, immobilité, exclusions). Au pas p du duel, le défenseur battu est marqué « en retour », avec le porteur P qui l'a battu. À partir du pas où il redécide (p + `duel_sol.duree_elimination`), et tant qu'il est en retour :
- **il court** : son déplacement de placement se fait à l'allure 1, au lieu de celle de R28 ;
- **sa cible passe derrière le ballon** : soit C sa cible après toutes les corrections de son équipe (R29, et en zone de danger l'ordre de R97 à R101). Si uC > uB − `retour.marge`, uC devient uB − `retour.marge` (jamais moins de 0) ; son v ne change pas, même pour un membre de la ligne défensive (R77 cède). Si C lui vient de R101 (il est le couvreur) ou de R100 (il est fermeur), elle n'est pas touchée : ces points sont déjà côté but ;
- son motif est `retour`.
Le retour prend fin, sans attendre, au premier pas où P ne tient plus le ballon (passe, tir, ballon perdu, contrôle d'un autre joueur), où son équipe n'est plus « sans ballon », où le ballon est `mort`, ou s'il est de nouveau éliminé (un nouveau retour commence alors). Ensuite il est un joueur ordinaire. Si le retour prend fin pendant l'élimination, il n'a aucun effet. (V : S54.)
- *R75 et R57 passent avant.* Un joueur en retour peut être désigné comme n'importe qui (R75 n'est pas retouchée) : sa cible et son motif sont alors ceux de R76 ou de R98, et « cadrer » le ramène de toute façon entre le porteur et le but. Un joueur que R57 envoie vers le ballon suit R57. Dans les deux cas la marque « en retour » reste jusqu'à l'une des fins écrites ci-dessus. Ordre sur un même joueur : les corrections de R29 (ou de la zone de danger), puis R103, enfin R75.
- *Il peut couvrir ou fermer.* Dès la fin de l'élimination, il redevient candidat de R79, R100 et R101, comme le veut la précision sous R84 ; s'il est choisi, il y court (allure 1).
- *Hors-jeu.* Un membre de la ligne ramené derrière le ballon peut descendre sous sa ligne. Cela n'arrive que si la ligne est à moins de `retour.marge` sous le ballon ou plus haut que lui : il descend alors de `retour.marge` au plus sous le ballon. R26 et R62 lisent donc une ligne reculée d'autant, pas plus.
- *Ce que R103 ne fait pas.* Elle ne le met pas sur la ligne ballon-but : c'est le rôle du défenseur désigné, du couvreur et des fermeurs (R98, R100, R101), rôles qu'il peut reprendre. Elle ne dit rien du défenseur battu **sans** duel (passe, appel, pris de vitesse) : ligne 22, fiche 05 question 3, tâche suivante.
- *Comportement réel* : après une perte, l'équipe doit « get back goal-side » (G1) ; sur un ballon dans le dos, les joueurs « sprint back to mark, cover and defend their goal » et l'équipe « recover their shape » (C1). *Fiabilité* : moyenne pour « côté but » (G1), faible à moyenne pour la course (C1, source de formation, écrite pour un ballon dans le dos, pas pour un duel perdu). **Sans source** : la marge derrière le ballon, la fin du retour, et le fait de garder son couloir plutôt que de venir sur la ligne ballon-but.

**Interactions, règle par règle.**
- **R75.** Inchangée. Rappel : au pas p du duel perdu, R75 (c) refait la désignation ; le battu, éliminé, n'est pas candidat. À la fin de l'élimination il l'est de nouveau ; s'il a le plus petit temps d'accès, il reprend la désignation et poursuit le porteur en cadrant.
- **R76.** Inchangée. **(Périmé depuis le tour 4 : le presseur qui retarde se tient au point de cadrage, voir la correction sous R102 et le point 81.)** *Texte d'avant* : un défenseur qui a choisi « presser » et qui retarde (ni couvert ni dernier) court quand même jusqu'au porteur et reste contre lui sans tacler ; le porteur peut alors le dribbler (R47). C'est la conséquence de « presser sans soutien », pas une règle voulue pour elle-même : point 61.
- **R79 (hors zone de danger).** Le partenaire qui couvre fait la moitié du chemin vers la place quittée : selon les cas il arrive ou non à `retard.distance_couverture` du porteur. Quand il y arrive, le défenseur désigné peut s'engager : c'est « retarder jusqu'à l'arrivée du soutien » (G3), sans règle de plus.
- **R98.** La phrase « R80 n'est pas retouchée » de R98 reste vraie pour le test de R80 ; R102 s'y ajoute, en zone de danger comme ailleurs.
- **R99, R100.** Aucun effet direct. Un fermeur placé côté but à `retard.distance_couverture` ou moins du porteur compte comme couverture au sens de (a), au même titre que le couvreur.
- **R101.** Le couvreur se tient à 6 m du porteur avec les valeurs de départ (`defense.distance_cadrage` + `axe.distance_couverture`), donc sous les 8 m de `retard.distance_couverture` : près de la surface, le défenseur désigné cadre, retarde, et peut tacler dès que le couvreur est **réellement** arrivé derrière lui (positions réelles, pas visées). Si l'on règle un jour `axe.distance_couverture` au-delà de 6 m, le couvreur ne compterait plus : les deux valeurs se règlent ensemble.
- **R101, compensation (S52).** Avec R103, le battu sort de l'élimination en courant. Lecture stricte de R101, déjà vraie sans R103 : le couvreur est le partenaire dont la position **visée** est la plus proche de K ; dans S52, au pas 11, c'est de nouveau A4 (5,03 m contre 8,98 m pour A6). A4 reprend donc la couverture et A6 retourne à sa place. Le retour vers la couverture est le geste attendu d'un défenseur battu ; l'aller-retour de A6 en une seconde est à regarder quand S52 existera. Rien n'est changé ici.
- **R80 et les situations existantes.** S29 à S34, S43 et les situations forcées ne changent pas : dans S30 (a), S31, S32 et S34 le défenseur n'a aucun partenaire, il est donc « dernier » et tacle comme aujourd'hui ; S29 ne tacle pas (seuil) ; S33 est un dribble. Dans S50 variante `cran-3`, A4 est couvert par A5 (6 m) mais reste à 2 m d'un porteur figé : pas de tacle, comme écrit.

**Ce que R102 et R103 ne lisent pas.** Aucun réglage tactique, aucun attribut : comportement de base, le même pour les deux équipes, clubs adverses compris. L'agressivité continue d'agir par le seuil de R80 et par la faute (R82), pas sur la décision de retarder (point 61).

**Demandes à la Technique** : dans l'état et la photo, la marque « en retour » d'un joueur et le numéro du porteur P qui l'a battu (posée par la Physique au pas du duel, lue et levée par la Décision) ; un motif nouveau, `retour` ; deux valeurs, `retard.distance_couverture` et `retour.marge` ; dans une situation, pouvoir poser un joueur « éliminé dès le départ, en retour, battu par tel porteur » (S54 ; même besoin que S52) ; un programme de contrôle pour S53 et S54 (les nombres de S53 `couvert` et `dernier` doivent retomber sur ceux de S30 (a), cran 5, déjà calculés par `calculs/defense.py`).

#### Anticiper une passe (R104 et R105, 2026-12-13, par `design-tactique`)

Ligne 8 de `principes-etape-2.md`, changée par Raphaël le 2026-12-13 : « parfois, lorsque la passe est évidente, que le joueur avec le ballon donne toutes les infos qu'il va faire la passe, ou plus rarement sur une simple intuition, le défenseur peut tenter d'anticiper la passe pour l'intercepter, pas obligé d'attendre de la voir pour réagir ; les meilleurs défenseurs se trompent moins dans leur anticipation ». **Spécification seulement : rien n'est codé, aucun nombre n'a été calculé par un programme** (ceux de S55 et S56 sont faits à la main). Source : `recherche/tactique/07-anticiper-la-passe.md`. Aucun chiffre n'est visé : la part de passes anticipées n'a aucun repère réel (fiche 07, question 3) ; elle se regarde, elle ne se règle pas sur une cible.

**Ce que la source permet, et ce qu'elle ne permet pas** (fiabilité de la fiche 07, recopiée).
- *Établi* : les meilleurs se trompent moins (H1, H2, H6), dans le sens, pas dans l'ampleur.
- *Probable* : un défenseur lit la passe sur la tête qui se lève et le pied qui part en arrière (H3, un seul défenseur cité, déclaré, non mesuré) ; l'orientation du porteur aide à prévoir le receveur (H8) ; le contexte d'ensemble compte autant que le geste (H5).
- *Mesuré seulement jusqu'à 80 à 160 ms avant la frappe* : aucune étude ne va plus tôt. Un départ plus tôt n'a aucun appui.
- *Sans source* : ce qui rend une passe « évidente » (un seul partenaire libre : non trouvé comme indice mesuré) ; la fréquence des anticipations ; la part d'erreurs selon le niveau ; ce que coûte une erreur ; la feinte de passe.
- **Le délai de réaction de 0,7 s (tâche 2.2e) n'est pas touché** : il reste celui de tout joueur devant une passe qu'il n'a pas anticipée.

**Deux faits du moteur qui commandent la règle, à dire tels quels.**
- *Le porteur décide et frappe au même pas* (opérations 1 et 3 sous R1) : il n'existe aucun instant où « il a décidé de passer » sans que le ballon soit parti. Mais le pas où il **peut** frapper est connu d'avance : c'est son prochain pas de décision (R31 : `controle.delai` pas après avoir obtenu le ballon, puis tous les `decision.periode` pas). Le défenseur lit donc le jeu **un pas avant** ce pas-là, soit 0,1 s avant une frappe possible : dans la fenêtre de 80 à 160 ms de la fiche 07, pas plus tôt.
- *Le moteur n'a ni tête, ni pied d'appui, ni orientation du corps* (joueurs en pastilles ; rappel sous la tâche 2.2g). « Les signes du corps » ne peuvent pas être lus un à un. Ce que le moteur sait, c'est ce que ces signes annoncent : ce que le porteur s'apprête à choisir. La lecture du défenseur se fait donc sur les **notes du porteur** (R36 à R47), brouillées par un bruit qui dépend de l'attribut `anticipation` du défenseur. Le défenseur **ne lit pas** la décision du porteur : elle n'est pas encore prise quand il part, et le bruit propre du porteur (R48) reste inconnu de lui. Il parie, et la Physique dit ensuite s'il a eu raison.

R104. [É2] [AV, points 64 à 68] **Lire une passe et partir avant la frappe.**
- **Quand.** Au pas L, si, dans l'état du pas, le ballon est `tenu` par un joueur de champ P de l'autre équipe et si le pas L + 1 est le prochain pas de décision de P (R31). Jamais sur une remise en jeu (le pas de la remise n'est pas connu d'avance, R67), ni quand le porteur est le gardien provisoire.
- **Qui lit.** Tout joueur de champ J de l'équipe sans ballon qui décide, sauf : le défenseur désigné (R75) ; un joueur éliminé (R84) ; un joueur dont le motif dans l'état du pas est `interception` ou `ballon_libre` (R57) ; en zone de danger (R97), le couvreur (R101) et les fermeurs (R100), qui protègent le but d'abord ; un joueur déjà « en anticipation » (R105).
- **Pour quel receveur J est candidat.** Pour chaque partenaire de champ X de P vers qui P évalue une passe au sol (R33, R37 : vu, pas hors-jeu), on prend le retard e_J de J sur la ligne [ballon, D], calculé exactement comme le porteur le calcule (« La ligne lue au temps », tâche 2.2f : mêmes points Q_k et arrivée, même clause « à l'arrivée, le receveur », même réaction R_J de la tâche 2.2e). **J est candidat pour X si 0 < e_J ≤ R_J**, et s'il n'est pas « dans ses jambes » (dseg ≤ `controle.rayon_surpris`). Lecture : en réagissant à la frappe il arriverait trop tard (e_J > 0), en partant sans attendre il peut y être avant le ballon (e_J − R_J ≤ 0). Qui est déjà à l'heure n'a rien à parier : R57 l'enverra après la frappe. Qui est trop loin ne part pas. Le marqueur du receveur entre par la clause « à l'arrivée » ; le défenseur proche de la ligne par les points Q_k. Aucune distance nouvelle. Un joueur candidat pour aucun X ne lit pas et ne tire rien.
- **La lecture.** Soit N_o la note sans bruit de chaque option o que P évaluerait sur l'état du pas (R32, dans cet ordre ; même calcul partagé que la Décision du porteur, sans flux). J lit L_o = N_o + (2 × U_o − 1) × `lecture.bruit` × (1 − n(anticipation de J)), un tirage U_o par option, dans l'ordre de R32. Soit o* l'option de plus haute note lue (à égalité, la première de R32), et « l'avance lue » l'écart entre L_o* et la plus haute des autres notes lues.
  - **Passe évidente** : o* est la passe au sol vers un X pour lequel J est candidat, et l'avance lue est au moins `lecture.ecart_evident`. J anticipe.
  - **Intuition** : o* est la passe au sol vers un X pour lequel J est candidat, mais l'avance lue est sous le seuil. J tire U_i (après les U_o) et anticipe si U_i < `lecture.chance_intuition`.
  - **Sinon** (o* est une conduite, un tir, une passe lobée, une passe vers un autre) : J ne fait rien.
- **Un seul par lecture.** Si plusieurs joueurs d'une équipe anticipent au même pas, seul part celui qui a le plus petit e_J pour son X ; à égalité, le plus petit numéro. Les autres ne font rien. (Même esprit que `chasse.k_interception` = 1.) **Précisé au tour 4 (point de fond (a))** : un seul à la fois par équipe ; tant qu'un joueur de l'équipe porte la marque « en anticipation » (R105), aucun autre joueur de cette équipe ne lit ni ne tire.
- **Le départ.** Dès le pas L, J reçoit la marque « en anticipation », avec P, X, la cause (`evidente` ou `intuition`), le pas L, et son **point de coupe** C : sur la trajectoire prévue de la passe sans erreur du ballon vers D (celle de 2.2f), le premier point Q_k où la durée de course de J, départ arrêté, sans réaction, est au plus le temps du ballon ; à défaut, l'arrivée D. Sa cible est C, son allure 1, avec le freinage de R8 (C est un point fixe), son motif `anticipation`. Il quitte donc sa place **un pas avant** que le porteur décide.
- **Les tirages** sont pris dans le flux `decision` (c'est un bruit de lecture, de même nature que R48), dans l'ordre de R3 : équipe A puis B, numéros croissants ; pour un joueur, les U_o dans l'ordre de R32, puis U_i s'il y a lieu. Au pas L le porteur ne tire rien (il décide au pas L + 1).
- *Ce qui fait qu'une passe est « évidente », en mots.* Le porteur a une passe qui domine nettement tout le reste : une ligne ouverte (2.2f), rien d'aussi bon à côté (pas de conduite libre vers l'avant, pas d'autre partenaire aussi bien placé). « Un seul partenaire libre » en est le cas le plus net, sans règle à part. Un porteur qui a deux bonnes solutions n'est pas lisible.
- *Ce qui fait qu'un bon défenseur se trompe moins.* À 100 d'`anticipation`, il lit les notes exactes : il ne part que sur une avance réelle, que le bruit du porteur ne renverse presque jamais. À 50, il lit chaque note à ± 0,01 près, à 0 à ± 0,02 près : il voit parfois une passe évidente là où le porteur hésite, ou une passe là où le porteur va conduire. Il n'est jamais à l'abri : le porteur garde son propre bruit (R48), que personne ne lit.
- *Comportement réel* : « dès que je vois la tête se lever et le pied partir en arrière, il va jouer le ballon » (H3) ; les bons joueurs prévoient mieux l'action suivante et le receveur (H2 : 65,5 % contre 35,0 %, scène coupée environ 120 ms avant l'action). *Fiabilité* : probable pour les signes (un défenseur cité), établie pour « les meilleurs se trompent moins ». **Sans source** : lire l'avance d'une note, le seuil, le bruit, la chance d'intuition, le plafond d'un seul joueur.

**Précisions de lecture pour R104** (`design-technique`, 2026-12-13, relecture écrite en tête du bloc R102-R103 ; aucune règle n'est changée).
- *Quand.* P doit être un joueur qui décide : pas de lecture devant un porteur figé ou à geste imposé par une situation (il n'a pas de « prochain pas de décision »).
- *La lecture.* Tout se lit sur l'état du pas L, y compris l'âge de la possession (usure de la temporisation, R45) : rien n'est projeté au pas L + 1.
- *Le point de coupe.* « Durée de course de J, départ arrêté, sans réaction » : le temps d'accès de 2.2f avec une réaction nulle, donc sur la distance de J à Q_k moins `controle.rayon`. Le temps du ballon se compte depuis la frappe supposée au pas L + 1 ; le pas d'avance de J n'est pas compté. `calculs/retarder_anticiper.py` affiche aussi l'autre lecture (course jusqu'au point même).
- *Où se font les tirages.* Dans la préparation du pas L, avant la décision de tout joueur (là où se fait déjà la désignation), parce que « un seul par lecture » doit être connu avant les cibles. Les rôles lus (défenseur désigné, couvreur, fermeurs) sont ceux du pas L calculés sans la marque nouvelle ; les cibles du pas L sont ensuite calculées avec elle (un joueur marqué qui couvrait par R79 laisse la couverture au suivant dès ce pas).
- *Nombre de tirages.* Tout candidat tire ses U_o, même s'il ne part pas (« un seul par lecture »). **Proposition, à confirmer par `tech-architecte`** : U_i est tiré pour tout candidat, qu'il serve ou non, pour que le nombre de tirages ne dépende jamais des valeurs tirées (habitude du Noyau, voir `Hasard.cs`). La chance de partir ne change pas.

R105. [É2] [AV, points 69 et 70] **Anticipation juste, anticipation fausse.** Tant que J porte la marque :
- **Juste.** Si P frappe une passe au sol dont le partenaire visé est X (au pas L + 1 ou à un pas de décision suivant), alors, pour cette trajectoire et pour elle seule, J n'a **aucune réaction à attendre** : son reste de réaction (R57, tâche 2.2e) est nul dès la frappe, il n'est pas « surpris » (R58 : rayon `controle.rayon`), et son « manque » de préparation (tâche 2.2g, cause 4) vaut 0. C'est le traitement du partenaire visé (tâche 2.2h), donné à celui qui a lu la passe. Tout le reste est R57 sans retouche : recherche du point d'accès (temps lancé, variante 2.1e : sa vitesse acquise compte), filtre « avant le receveur », classement, attendre ou attaquer, motif `interception`. Le contact et le contrôle restent ceux de R58 et R59 : il **tente** l'interception, la Physique dit s'il l'a. La marque tombe quand cette trajectoire prend fin ou change.
- **Fausse.** Si, à la fin du pas L + N_J (N_J : le nombre de pas de réaction de J, table de la tâche 2.2e : 7 à 50, 8 sous 50, 6 à 100), P n'a frappé aucune passe au sol vers X, la marque tombe. Jusque-là, J **garde sa cible C**, allure 1, motif `anticipation` : il lui faut son temps de réaction pour voir qu'il s'est trompé, le même que pour voir partir une passe. Pendant ce temps il n'est candidat ni à la désignation (R75), ni à la couverture (R79, R101), ni à la fermeture (R100) ; le marquage (R78) et l'alignement (R77) ne déplacent pas sa cible ; il ne refait aucune lecture. Ensuite il redevient un joueur ordinaire et regagne sa place à l'allure de R28.
- **Fins sans attendre** : l'équipe de J n'est plus « sans ballon » ; le ballon est `mort` ; J est éliminé (R84). Si P perd ou donne le ballon autrement (passe vers un autre, tir, contrôle raté), la marque ne tombe pas plus tôt : elle tombe à la fin du pas L + N_J, comme écrit ci-dessus. **Précisé au tour 4 (point de fond (b))** : une marque qui tombe par une fin sans attendre, avant d'avoir été jugée, donne à l'événement `anticipation` l'issue `interrompue` (ni `juste` ni `fausse` ; hors des deux parts des compteurs).
- **R57 passe avant, comme toujours.** Si une autre frappe part (passe vers un autre, lobée, tir contré, contrôle raté), J la subit avec sa réaction ordinaire, comptée depuis cette frappe ; R57 ne peut donc l'envoyer vers ce ballon qu'après N_J pas, pendant lesquels il court encore vers C, dans la mauvaise direction, lancé. **C'est le coût** : sa place est vide, son adversaire direct est libre, et il doit freiner avant de revenir. Aucun malus n'est ajouté ; rien n'est tiré.
- *Comportement réel* : face à un geste trompeur, les joueurs de niveau inférieur passent sous le hasard : ils partent du mauvais côté (H1, feinte de dribble, transposée à la passe : probable). *Fiabilité* : **le coût d'une anticipation ratée n'a aucune source** (fiche 07, question 3) ; la durée « un temps de réaction » est un raisonnement, choisi pour ne créer aucune valeur nouvelle.

**Le passeur change-t-il sa passe en voyant le défenseur partir ? Non (proposition, point 70).** R37 et « La ligne lue au temps » (2.2f) ne sont **pas retouchées**. Au pas L + 1 le porteur décide sur un état où J a bougé de 5 cm (un pas d'accélération depuis l'arrêt ; programme, tour 4 : j'avais écrit 2 cm) ; 2.2f lit les positions, pas les intentions ni les vitesses ; et le porteur a lui aussi un temps de réaction que 0,1 s ne couvre pas. Il juge donc la ligne ouverte, avec la réaction ordinaire de J, et il passe : c'est précisément la passe « téléphonée » que le défenseur coupe. Ce qui change vient ensuite, par les règles existantes : si le porteur n'a pas passé, à sa décision suivante (5 pas plus tard) il lit J **à sa nouvelle position**, plus près de la ligne de X et plus loin de sa place ; la ligne vers X se ferme, celles que J a découvertes s'ouvrent. La feinte de passe (regarder un partenaire, jouer ailleurs) n'existe pas dans le moteur : hors périmètre, sans source (fiche 07, 2.2).

**Interactions, règle par règle.**
- **R31, R48, R49.** Inchangées. Le porteur ne sait pas qu'on le lit.
- **R37, 2.2f.** Inchangées ; R104 réemploie leur calcul (retard e_J, trajectoire prévue) : un seul exemplaire partagé, comme `DureeDeCourse` et `TempsDeReaction`. Conséquence à dire : le porteur sous-estime un défenseur qui anticipe ; sur une passe évidente, il sera plus souvent coupé qu'il ne le croit. C'est le principe voulu.
- **R57, 2.2e.** La formule et les 0,7 s ne changent pas. Seul ajout : « reste de réaction nul » pour J sur la trajectoire anticipée (R105), à côté de celui du partenaire visé (2.2h).
- **R58, 2.2g.** J anticipant juste n'est pas surpris et son manque vaut 0. La chance de rater son contrôle reste celle de 2.2g (vitesse, pression, technique).
- **2.2h.** Le receveur visé part aussi dès la frappe : la course entre lui et J se joue à armes égales, J ayant un pas d'avance.
- **« Au plus k adversaires ».** Inchangée. J, seul adversaire sans réaction, a en général le premier point d'accès ; les autres restent soumis à k.
- **R75, R76.** La désignation est faite avant la lecture, sur le même état ; le défenseur désigné ne lit pas (il a déjà l'option « couper une ligne », R76, qui n'est pas retouchée). Un joueur marqué n'est pas désigné.
- **R77, R78, R79.** Un joueur marqué sort de l'alignement, du marquage et de la couverture le temps de sa marque : la ligne se reforme sans lui (R77 lit le meneur). S'il est lui-même le meneur de la ligne, la ligne garde son u visé d'avant correction (il n'entraîne pas la ligne vers C).
- **R97 à R101.** En zone de danger, le couvreur et les fermeurs ne lisent pas ; les autres peuvent anticiper. Le resserrement (R99) ne déplace pas la cible d'un joueur marqué.
- **R102, R103.** Un joueur marqué compte comme partenaire par sa position réelle (R102 (a)). Un joueur « en retour » peut lire et anticiper ; la marque d'anticipation passe alors avant la cible de R103, qui reprend à sa chute.
- **Ordre sur un même joueur, au pas L** : désignation (R75) ; lecture (R104) ; s'il est marqué, sa cible est C et aucune correction de placement ne s'applique ; puis la Physique, où R57 l'emporte.

**Ce que R104 et R105 ne lisent pas.** Aucun réglage tactique : comportement de base, le même pour les deux équipes, clubs adverses compris. Seul l'attribut `anticipation` du défenseur fait la différence. Aucune consigne nouvelle n'est offerte au joueur (rien à régler, donc rien sans effet).

**Où cela se code dans l'ordre de travail (proposition).** Une tâche à part, « 2.2i », **après** la fiche de Raphaël sur 2.2g + 2.2h (elle réemploie le « reste de réaction nul » de 2.2h et le « manque » de 2.2g) et **après l'axe** (le board l'a mis en premier ; R104 lit le couvreur et les fermeurs), **avant** 2.3a-b. Deux commits : la lecture et le départ (Décision), puis l'anticipation juste (Physique, à côté de 2.2h). Avant le code : un programme de contrôle pour S55 et S56.

**Demandes à la Technique.** Dans l'état et la photo, la marque « en anticipation » (porteur P, receveur X, point C, cause, pas L), posée et levée par la Décision, lue par la Physique ; un motif nouveau, `anticipation` ; un événement de journal `anticipation` (pas, joueur, receveur lu, cause `evidente` ou `intuition`, issue `juste`, `fausse` ou `interrompue` (tour 4), écrite quand la marque tombe) ; trois valeurs `lecture.*` ; les notes du porteur sans bruit et le retard de 2.2f appelables par la Décision d'un adversaire ; un moyen hors du fichier de réglages d'éteindre la règle (aucun tirage, aucune marque) pour la non-régression ; un programme `calculs/anticipation.py` pour S55 et S56 (**écrit le 2026-12-13 sous le nom `calculs/retarder_anticiper.py`, avec S53 et S54 ; jamais lancé**). **Coût du calcul** : une note sans bruit par équipe et par pas de lecture (un pas sur cinq environ), un retard par défenseur et par receveur ; à mesurer par `tech-performance`.

**Tests de sens (développeur). Aucun test sur un nombre d'interceptions.**
1. *Règle éteinte* : même empreinte que avant la tâche, matchs de référence et situations.
2. *Pas de départ sans lecture* : S55 variante `sans-anticipation` : B5 n'a jamais le motif `anticipation`.
3. *Départ avant la frappe* : S55 : quand B5 part, son motif `anticipation` apparaît au pas 1 et la ligne `passe` au pas 2.
4. *Sens de l'attribut* : sur S56, même mise en place, le nombre de graines où B5 part ne monte jamais quand son `anticipation` monte (0, 50, 100, sur cent graines). **Corrigé au tour 4 (point de fond (d))** : B5 est placé, pour chaque niveau, là où son retard vaut 0,182 s (mêmes notes de A7) : (59,21 ; 3,08) à 0, (59,21 ; 3,98) à 100, position à 50 à donner par le programme ; le test porte sur la chance calculée, pas sur un compte de graines (2,2 départs attendus sur cent à 0).
5. *Juste* : S55 : B5 a le motif `interception` au pas 3 (et non au pas 9).
6. *Fausse* : S56, **tirages imposés pour que B5 parte (tour 4 : il ne part que 2,2 fois sur cent)** : il garde le motif `anticipation` jusqu'au pas 9 compris, sans ligne `passe` ; l'événement `anticipation` porte l'issue `fausse`.
7. *Déjà à l'heure, trop loin* : B5 à 2 m du receveur (e_J ≤ 0) ou à 8 m (e_J > R_J) : aucune lecture, aucun tirage.
8. *Réglages refusés* : `lecture.bruit` ou `lecture.ecart_evident` négatifs, `lecture.chance_intuition` hors de 0 à 1 : match refusé avant de jouer, en français.

**Compteurs à relire après le code** (signal, jamais cible) : par match, le nombre d'anticipations, la part `evidente` et `intuition`, la part `juste` et `fausse`, les interceptions qui suivent une anticipation juste. Sur un lot : la part `fausse` selon l'`anticipation` du défenseur doit baisser quand l'attribut monte (le sens, pas une valeur) ; sans effet tant que tous valent 50.

#### Compenser un partenaire dépassé (R106 et R107, 2026-12-13, par `design-tactique`)

Ligne 22 de `principes-etape-2.md`. **Spécification seulement : rien n'est codé, aucun nombre n'a été calculé par un programme** (ceux de S57 sont faits à la main). Sources : `recherche/tactique/05-jeu-de-tete-tacle-compensation.md`, question 3 (C1, C2, C3) ; `recherche/tactique/04-proteger-l-axe.md` (G1, G3, G5). Fiabilité recopiée : **faible à moyenne** (sources de formation, aucune mesure). La fiche 05 le dit : « qui prend la place exactement » et « une règle de reformation de la ligne » ne sont **pas trouvés** ; seuls deux principes ressortent, « le plus proche ferme » et « la ligne se reforme d'un seul tenant ». Aucun chiffre n'est visé.

**RELECTURE TECHNIQUE — 2026-12-13 (R106 à R113)**, par `design-technique`, skill `revue-technique-de-spec`, consigne `memoire/seances/2026-12-13-principes-suivants/consigne-design-technique-3.md`. Écrite ici et non en tête du fichier, comme celle de R102 à R105. **Rien n'a été lancé** : tout nombre ci-dessous est fait à la main et attend `python3 specs/moteur-de-match/calculs/compensation_tete_tir.py` (nouveau, jamais lancé ; à lancer par le CEO).
- VERDICT : R106, R107 et R113 **codables**. R108 à R112 **à préciser** (points 1, 4 et 5 ci-dessous). Les situations S57, S58 et S35 relue ont, d'après mon calcul à la main, **trois constats faux** (points 1 à 3) : le programme tranche.
- CE QUE LE MOTEUR A DÉJÀ (lu dans `jeu/src/`) : la désignation et ses exclusions (`LeDefenseurDesigne.cs`) ; le vol d'un ballon avec une hauteur et une vitesse verticale de départ quelconques, et le point de chute calculé depuis la hauteur du pas (`CourseAuBallon.cs`) ; les termes de R40 pour p0 (`LePorteurDecide.cs`). CE QUI MANQUE : **R85 et R86 ne sont pas codées** (la ligne `duel` aérienne existe dans `LignesDesDuels.cs`, mais la Physique ne lit aucune valeur `duel_aerien.*`) : la tâche 2.4 code donc R85, R86 et R108 à R112 d'un coup, et « règles éteintes : même empreinte qu'avant la tâche » demande un interrupteur qui éteint aussi R85 et R86 (ou deux interrupteurs).
- À PRÉCISER, par `design-tactique` (problèmes de fond, **non tranchés ici**) :
  1. **R108, S58 : R57 n'envoie pas le joueur placé sous la trajectoire.** R57 choisit sur le temps d'accès au **point de chute**. Dans S58, A5, posté en (6 ; 0), est à 3,00 m de Z et A4 à 3,50 m (1,70 s contre 1,82 s) : c'est A5 qui est envoyé, il n'a aucun point de tête, et A4, sous le ballon, n'est pas « envoyé » : aucune tête. Soit la mise en place change (A5 plus loin), soit le choix du joueur envoyé doit regarder qui a un point de tête. Le programme joue S58 des deux façons (« lecture stricte », « comme écrit »).
  2. **R106, S57 : le couvreur redevient le défenseur désigné.** En allant de (43 ; 1) vers (38,5 ; 1,5), A6 passe à 1,3 m du porteur. À la désignation du pas 11 il n'est plus dépassé (u vers 40,5) et il est le plus proche (1,4 m contre 3,9 m pour A4) : il serait désigné, et les rôles s'échangent de nouveau. Le test de sens 7 (« jamais A6 ») échouerait. C'est l'aller-retour déjà noté sous S52.
  3. **R110, S35 : B4 est en zone de danger.** Le duel a lieu en (82,2 ; 0), à 22,8 m du but de B : si B4 gagne (une fois sur cinq), il **dégage** (R111) au lieu de remettre. La phrase « hors zone de danger pour les deux joueurs » et le test de sens 5 ne valent que si A10 gagne. Variante 30 m : A10 a un point de tête (pas 17), B4 n'en a pas à 0,02 s près : tête sans duel de A10, et non plus « dans les pieds ». Variante « gardien » : duel vers (99,7 ; 0) à 2,6 m, B4 vainqueur dégage.
  4. **R111, hauteur de départ** (réponse à la question posée à la Technique) : **oui, un ballon lobé peut partir d'une hauteur non nulle.** L'état porte déjà la hauteur et la vitesse verticale du ballon ; seule la formule de départ de R13 suppose un départ au sol. Proposition écrite sous R111. Mais le chiffrage de R111 (« sommet vers 4,3 m », « au-dessus de la hauteur de tête pendant les 12 premiers mètres ») suppose un départ au sol, et il est alors faux au début : le ballon est **sous** la hauteur de tête pendant ses 2,8 premiers mètres et sous la hauteur du pied pendant le premier mètre, donc contrôlable du pied par un adversaire collé au duel. Départ à la hauteur du contact : sommet vers 5,5 à 5,7 m, et le défaut disparaît.
  5. **R112 : la Décision ne sait pas qui va au duel.** La couverture est calculée par la Décision, qui ne refait pas R57 (lecture T1) ; pendant sa réaction (0,7 s sur 1,8 s de vol dans S58), le joueur envoyé ne porte encore aucun motif de course. Il faut donc que la Physique écrive dans l'état, au pas où le ballon devient disputé, les deux joueurs choisis et leur point d'accès ; la Décision les lit au pas suivant (un pas de retard, comme T1). Ajout reporté dans `specs/modele-de-donnees.md`.
- PRÉCISIONS DE LECTURE (aucune règle changée), écrites sous R108, R109, R111 et R113 : quand le ballon est « disputé » ; quel geste et quelle issue de la frappe en cours pour une tête sans duel ; le tirage z seul ; la conduite écartée dans R113 (b).
- CONTRADICTIONS : aucune avec R57, R75 à R79, R97 à R105 dans le texte des règles ; les trois constats ci-dessus sont des écarts entre une règle et sa situation.
- AJOUTS AU MODÈLE DE DONNÉES (**faits** dans `specs/modele-de-donnees.md`, sections 5.2, 6.4 et 7) : événement `tete` ; champ `repli` de `tir` ; issue `interrompue` et événement `anticipation` ; marques « en retour », « en anticipation », « désigné dépassé à sa désignation », « ballon disputé » ; motifs `retour` et `anticipation` ; sept valeurs proposées.

Notation : comme en R102, u se lit dans le repère de l'équipe qui défend (son but en u = 0) ; uB est le u du ballon au sol, uP celui du porteur.

**Ce qui existe déjà, et le trou réel (lecture de la spec, sans rien lancer).**
- *Battu par une passe ou par un appel.* À la réception, le porteur change : R75 (b) refait la désignation au même pas, et R79 ou R101 choisissent un couvreur. « Le plus proche vient fermer, un autre prend sa place » (G1) est donc déjà écrit pour ce cas.
- *Pris de vitesse.* Le défenseur désigné que le porteur a passé garde le plus petit temps d'accès (il est juste derrière lui) : à chaque désignation il est repris, et il poursuit le porteur par derrière pendant que les partenaires placés côté but restent à leur place. **C'est le trou** : la règle ne regarde pas de quel côté du porteur se trouve celui qu'elle fait sortir.
- *Le retour.* Un défenseur de la ligne qui se retrouve plus haut que le ballon regagne sa place à l'allure de R28 (0,7 au cran 3) : il trottine, là où les sources disent « sprint back » (C1).
- *Une seule logique avec les lignes 15 et 21.* Un défenseur désigné peut cesser d'être le bon de trois façons : éliminé par un duel (R84, R75 (c), R103), envoyé au ballon (R57), ou **dépassé** (ci-dessous). Dans les trois cas la suite est la même : R75 désigne un autre joueur, R79 ou R101 lui donnent un couvreur, et le premier revient.

R106. [É2] [AV, points 71 et 72] **Joueur dépassé, et qui sort à sa place.**
- **Définition.** À un pas où il y a un porteur au sens de R75, un joueur de champ de l'équipe sans ballon est « dépassé » si son u réel dépasse uP + `compensation.marge` (positions de l'état du pas, borne exclue). Aucune mémoire, aucun tirage : peu importe qu'il ait été battu par une passe, un appel, une course ou un duel. « Côté but » garde le sens de R102 (uX < uP).
- **La désignation préfère un joueur qui n'est pas dépassé.** R75 n'est pas récrite ; son choix reçoit un rang de plus. Parmi les joueurs de champ qui ont le porteur dans leur rayon de sortie, on retient d'abord ceux qui ne sont pas dépassés : le défenseur désigné est celui d'entre eux qui a le plus petit temps d'accès. S'il n'y en a aucun, et seulement alors, le choix se fait parmi les dépassés, comme aujourd'hui (il poursuit le porteur : mieux que personne ; C3 : « un milieu peut revenir presser »).
- **Un cas de désignation de plus**, à la suite de (a) à (d) sous R75 : (e) au premier pas où le défenseur désigné est dépassé, s'il ne l'était pas au pas de sa désignation. La désignation de ce pas peut le reprendre (personne d'autre à portée) ; elle n'est alors pas refaite avant `defense.periode`.
- **« Un autre prend sa place » : rien de nouveau.** Au pas de la nouvelle désignation, R79 (hors zone de danger) ou R101 (en zone) choisissent le couvreur du nouveau défenseur désigné, avec leurs exclusions. Le joueur dépassé reste candidat à la couverture : s'il est choisi, il revient derrière celui qui est sorti (« sprint back to mark, cover », C1 ; les rôles s'échangent, fiche 02, D1).
- *Ce que R106 ne change pas.* Le rayon de sortie (il dépend d'`effort_pressing`, un réglage du joueur), les trois notes de R76, R98, R102. Si aucun joueur non dépassé n'a le porteur dans son rayon, personne ne « traverse » le terrain pour fermer : le bloc recule avec le ballon (R21) et, près du but, les fermeurs de R100 se posent sur la ligne de tir. Limite dite telle quelle, point 71.
- *Comportement réel* : « if a full-back is beaten, the nearest defender needs to get across and close down the space » (G1) ; quand un coéquipier est battu, un autre sort en couverture, ce qui libère de l'espace ailleurs (C2) ; le deuxième défenseur couvre, le troisième équilibre (G3). *Fiabilité* : moyenne pour « le plus proche ferme ». **Sans source** : la marge, et le fait de préférer un joueur côté but à un joueur plus proche mais dépassé (règle de conception ; la fiche 05 note « qui remplace » comme non trouvé).

R107. [É2] [AV, points 73 et 74] **Le défenseur de la ligne passé par le ballon revient en courant.** Pour un membre de la ligne défensive (R22) de l'équipe sans ballon, qui décide, à tout pas où le ballon est en jeu : si son u réel est plus grand que uB (le ballon est plus près de son but que lui) et si sa cible C, après toutes les corrections de son équipe (R29 ; en zone de danger l'ordre de R97 à R101), vérifie uC ≤ uB, alors son déplacement se fait à l'allure 1 au lieu de celle de R28, motif `retour`. **Sa cible n'est pas modifiée** : il regagne sa place dans la ligne, que R77 tient d'un seul tenant sur le u visé du meneur. Dès qu'il est repassé à hauteur du ballon (u réel ≤ uB), il finit à l'allure de R28 et reprend le motif de sa dernière correction. Aucune mémoire, aucun tirage. (V : S57, variante `ligne`.)
- *Qui n'est pas concerné.* Le défenseur désigné (il court déjà, R76) ; un joueur que R57 envoie au ballon ; un joueur éliminé (R84) ; un joueur « en anticipation » (R105). Les milieux et les attaquants : leur retour reste celui de R28, donc réglé par `rigueur_replacement`. C'est voulu : forcer tout le monde à courir retirerait son effet à ce réglage du joueur (chapitre 6). Pour un membre de la ligne, `rigueur_replacement` continue d'agir partout ailleurs que dans ce cas.
- *Avec R103.* R103 n'est pas retouchée. Un joueur « en retour » après un duel perdu garde la cible ramenée derrière le ballon de R103 ; l'allure et le motif sont les mêmes. R107 est le même geste, sans marque, pour le défenseur de la ligne battu sans duel.
- *« La ligne recule si le porteur a du temps » n'est pas écrit.* C1 dit que l'équipe « might drop to defend the space » quand le porteur a du temps et qu'un attaquant appelle dans le dos. La hauteur de la ligne vient aujourd'hui des photos (R21), qui suivent déjà le ballon, et de deux réglages du joueur (`bloc.hauteur`, `bloc.hauteur_ligne`, R23). Une ligne qui descendrait d'elle-même contredirait ces réglages, et l'ampleur n'a aucune source. Point 74.
- *Comportement réel* : « sprint back to mark, cover and defend their goal », « the team works as one and recover their shape » (C1) ; « get back goal-side » (G1) ; la ligne « must advance and drop as one » (G5). *Fiabilité* : faible à moyenne. **Sans source** : la limite aux seuls membres de la ligne ; la fin de la course à hauteur du ballon.

**Interactions, règle par règle.**
- **R75.** Texte inchangé ; un rang de plus dans le choix et le cas (e). Hors de ce cas, les désignations tombent aux mêmes pas qu'aujourd'hui.
- **R76, R98.** Inchangées. Un joueur dépassé désigné faute de mieux vise toujours son point de cadrage, de l'autre côté du porteur.
- **R79, R101.** Inchangées. Elles donnent « l'autre qui prend sa place ». Le couvreur se choisit toujours sur les positions **visées** : un joueur dépassé peut être choisi et arriver tard ; à regarder en match, comme l'aller-retour noté sous S52.
- **R100.** Inchangée : un fermeur se choisit sur uT < uB (position visée). Un membre de la ligne passé par le ballon et choisi comme fermeur y court (R107).
- **R102.** (a) et (b) se lisent toujours sur les positions réelles. Un joueur dépassé désigné faute de mieux arrive de dos : R80 le fait rarement tacler (a = −1 dans R83), et la faute est plus probable (R82). Rien n'est ajouté.
- **R103 (ligne 21), R75 (c) et S52 (ligne 15).** Même suite pour le battu en duel : pendant son élimination il ne peut pas être désigné ; ensuite, s'il est encore dépassé, R106 lui préfère un joueur côté but. La phrase de R103 « un joueur en retour peut être désigné comme n'importe qui » se lit désormais avec ce rang.
- **R104, R105.** Un joueur « en anticipation » n'est déjà ni désigné ni couvreur ; R107 ne le concerne pas.
- **Situations existantes.** S29 à S34, S38, S49 à S56 : aucun défenseur n'y est à la fois dépassé et en concurrence avec un partenaire à portée ; aucun constat ne change (S54 : A4, éliminé puis en retour, n'est pas à portée du porteur). À confirmer par la non-régression.

**Ce que R106 et R107 ne lisent pas.** Aucun réglage tactique nouveau, aucun attribut : comportement de base, le même pour les deux équipes, clubs adverses compris. Rien n'est offert au joueur ici.

**Demandes à la Technique** : relire R106 et R107 ; dans la photo, « le défenseur désigné était-il dépassé au pas de sa désignation » (pour le cas (e)) ; une valeur, `compensation.marge` ; le motif `retour` (déjà demandé pour R103) ; dans une situation, pouvoir dire qui est membre de la ligne et qui la mène (S57, variante `ligne`) ; un programme de contrôle pour S57. À coder avec R103, après 2.3c.

#### Jeu de tête : aller au ballon, dégager ou remettre, couvrir le duel (R108 à R112, 2026-12-13, par `design-tactique`)

Lignes 23 à 25 de `principes-etape-2.md` ; relecture de R85 et R86 contre `recherche/tactique/05-jeu-de-tete-tacle-compensation.md`, question 1 (H1 à H5). **Spécification seulement : rien n'est codé ; les nombres de S58 sont faits à la main.** Fiabilité recopiée : moyenne pour les principes (manuels de formation, sans mesure) ; le critère « tête ou pied » et les destinations des dégagements sont **non trouvés**. Aucun chiffre n'est visé : les têtes par défenseur et par match (H3) et les 48 à 52 % de duels gagnés par équipe (statistiques 03) sont des signaux à lire.

**R85 et R86 relues : ce qui tient, ce qui manque.**
- *Tient.* Un joueur par équipe va au ballon (R57) ; le duel dépend de la taille, de la détente et du timing, sans taux imposé (H5 : la taille compte).
- *Manque 1 : sur un centre, personne ne joue jamais de la tête.* R57 envoie les joueurs au **point de chute**. Là, le ballon n'entre dans leur rayon qu'un dixième de seconde avant le sol : il n'est à hauteur de tête que si le vol dépasse 32 m (note sous R85). Un centre fait 25 à 30 m : il arrive dans les pieds (S58 : 0,84 m). La fiche 05 dit l'inverse des vrais défenseurs (« players attacking the ball », H2 ; gagner « the first contact », H1) et nomme ce cas : « un match où aucun défenseur ne saute sur un centre est un défaut ».
- *Manque 2 : un joueur seul sous le ballon ne peut pas le jouer de la tête* (R85 : sans adversaire dans le rayon, pas de contact avant les pieds).
- *Manque 3 : la tête va toujours vers le partenaire le plus proche* (R86), même devant son propre but. H1 : un dégagement vise la hauteur, la largeur et la distance.
- *Manque 4 : personne ne couvre celui qui va au duel.* Pendant le vol il n'y a pas de défenseur désigné (R75), donc ni R79 ni R101.
- *Déjà porté, sans règle nouvelle.* « Le plus proche presse le centreur » (H1) : R75 et R76 ; sa pression augmente l'erreur du centre (R53), ce qui est « réduire la qualité du centre ». « Défendre le but » : R99 et R100 suivent le ballon pendant le vol (R97).

R108. [É2] [AV, point 75] **Ballon aérien disputé : on va à sa rencontre.** R57 n'est pas retouchée dans le choix des joueurs : pour un ballon lobé (ou entre deux rebonds), elle envoie toujours le partenaire visé (à défaut le partenaire au plus petit temps d'accès) et, s'il est dans les temps, l'adversaire au plus petit temps d'accès, ces temps restant mesurés vers le point de chute.
- **Ballon disputé** : à un pas où R57 envoie ainsi un joueur de chaque équipe.
- **Point de tête.** Tant que le ballon est disputé, chacun des deux joueurs envoyés prend pour point d'accès, à la place du point de chute, son point de tête : sur la trajectoire prévue découpée pas par pas, dans la descente seulement, le premier point situé dans le terrain où le ballon est à hauteur de tête (R15 : au-dessus de `ballon.hauteur_pied`, au plus `ballon.hauteur_tete`) et où son temps d'accès (formule de R57, réaction comprise, sans changement) est au plus le temps que le ballon met à y arriver. S'il n'en a aucun, son point d'accès reste le point de chute, comme aujourd'hui.
- **Gardé.** Le point de tête est pris une fois et gardé, dans les mêmes conditions que le choix « attendre ou attaquer » de la variante 2.1d (nouvelle trajectoire, rebond, joueur renvoyé) ; ce choix s'applique à ce point comme à un point de chute. Allure 1, motifs de R57 inchangés.
- **Ballon non disputé** (un seul joueur envoyé, ou une seule équipe) : rien ne change ; point de chute, contrôle du pied.
- *Conséquence.* Le mieux placé sous la trajectoire a un point de tête plus tôt : il a « le premier contact ». Deux joueurs côte à côte ont le même point : duel (R85).
- *Comportement réel* : gagner le premier contact en lisant la trajectoire (H1) ; « players attacking the ball » (H2). *Fiabilité* : moyenne. **Sans source** : rien de chiffré n'est ajouté (aucune valeur nouvelle) ; le fait de n'aller à la rencontre que d'un ballon disputé est le critère proposé par la fiche 05 (« tant que le ballon est haut et qu'un adversaire est proche »), ici lu en temps avec la marge que R57 emploie déjà (`chasse.marge_lobee`).

R109. [É2] [AV, point 76] **Tête sans duel** (complète R85, dont la formule ne change pas). Au premier point de la descente où le ballon est à hauteur de tête et à `duel_aerien.rayon` ou moins, au sol, d'un joueur que R57 envoie à ce ballon disputé :
- si un joueur de champ de l'autre équipe, qui décide, est lui aussi dans le rayon : duel aérien, R85 telle qu'elle est écrite (le plus proche de chaque équipe, même tirage, ligne `duel`) ;
- sinon ce joueur joue le ballon de la tête, **sans tirage de duel et sans ligne `duel`** : suite en R110.
Dans tout autre cas où une seule équipe est dans le rayon (ballon non disputé, joueur que R57 n'a pas envoyé), la phrase de R85 reste vraie : pas de contact, le ballon descend. Le gardien provisoire n'y prend jamais part (R72) ; la priorité avec sa prise de balle reste celle de R70. Hors-jeu : la précision de R85 vaut aussi pour une tête sans duel.
- *Comportement réel* : le premier contact (H1). *Fiabilité* : moyenne. **Sans source** : jouer de la tête plutôt qu'attendre le ballon au pied (point (a) de la fiche 05).

R110. [É2] [AV, point 77] **Dégager ou remettre.** Le joueur qui joue le ballon de la tête (vainqueur de R85 ou joueur seul de R109), au point de contact C :
- **dégage** (R111) si C est à `axe.distance_danger` ou moins du centre de son propre but (la zone de R97, même valeur, borne comprise) ;
- **remet** sinon : R86 telle qu'elle est écrite (au sol, vers le partenaire le plus proche).
Aucun tirage pour ce choix. Un attaquant qui gagne le ballon devant le but adverse « remet » donc toujours : la tête au but n'existe pas (hors périmètre, signalé).
- *Comportement réel* : devant son but, le dégagement cherche hauteur, largeur et distance (H1) ; ailleurs, les défenseurs font plus de têtes « passe » que de têtes « dégagement » (H3 : 3,28 à 4,48 contre 1,54 à 2,34 par joueur et par match ; regroupement des postes à relire à la source). *Fiabilité* : moyenne pour le but du dégagement. **Sans source** : le critère lui-même (la fiche 05 : « aucune source lue ne dit quand dégager de la tête plutôt que de remettre »).

R111. [É2] [AV, point 78] **Le dégagement de la tête : haut, large, loin.** Le ballon devient libre et **lobé** (R13), au départ de C, à la vitesse horizontale `duel_aerien.vitesse_tete`, vers le point de chute D = C + `duel_aerien.distance_degagement` × la direction d, tournée de z × `duel_aerien.erreur_angle` degrés (même tirage z que R86, au même rang).
- d est le vecteur unité de (d0 + w). d0 : vecteur unité qui va du centre de son propre but vers C (« loin du but ») ; si C est ce centre, d0 = (1 ; 0). w = (0 ; +1) si vC > 0, (0 ; −1) si vC < 0 (« large » : vers la touche la plus proche) ; si vC = 0, w va du côté d'où vient le ballon (signe opposé à la composante v de sa vitesse au contact ; nul : +1). Le mélange à parts égales est une constante de la règle, pas un réglage.
- « Haut » : avec les valeurs de départ le vol dure 1,875 s et culmine vers 4,3 m (R13), au-dessus de `ballon.hauteur_tete` pendant les 12 premiers mètres : personne ne le touche avant.
- Si D est hors du terrain, le ballon sort (R63) : dégager en touche est un dégagement.
- Comme en R86 : ce n'est pas un événement `passe` ni `degagement` ; le joueur devient le dernier à avoir touché le ballon et ne peut pas le contrôler pendant `controle.delai_passeur` ; la possession ne change que par R17. Pour R57 c'est un ballon lobé sans partenaire visé.
- *Comportement réel* : « height, width, distance » (H1) ; « clear back the way the ball came, or into space » (H2). *Fiabilité* : moyenne pour les trois buts. **Sans source** : la longueur, la direction exacte, la vitesse (aucune statistique de destination trouvée).

R112. [É2] [AV, point 79] **Couvrir celui qui va au duel, et le second ballon.** Tant qu'un ballon est disputé (R108), le joueur que R57 envoie au ballon pour l'équipe **sans ballon** (R17) tient lieu de défenseur désigné pour la couverture, et pour elle seule :
- hors zone de danger : R79 s'applique, T0 étant la position visée qu'il a quittée ;
- en zone de danger (R97, lue sur la position du ballon comme toujours) : R101 s'applique, B étant remplacé par son point d'accès A (point de tête ou point de chute) et `defense.distance_cadrage` par 0 : K est le point du segment [A, centre de son but] à la distance min(`axe.distance_couverture`, dA / 2) de A. L'entrée progressive h et C0 restent ceux de R101.
Exclusions de R79. Motif `couverture`. Ce couvreur est « le couvreur de R101 » que R100 écarte des fermeurs. La couverture cesse au pas où le ballon est joué, contrôlé ou n'est plus disputé.
- **Le second ballon : rien d'autre n'est ajouté.** Après la tête, R57 envoie un joueur de chaque équipe vers le nouveau ballon, avec sa réaction ordinaire ; le couvreur, posé derrière le duel côté but, est le mieux placé si la tête file vers le but ; R99 et R100 ont suivi le ballon pendant le vol ; à la réception, R75 désigne celui qui sort (« the full-back closes down as soon as the ball is spread wide », H2). L'équipe en possession ne reçoit aucune règle : ses joueurs gardent R27.
- *Comportement réel* : dans la surface, « mark, cover and defend the goal » (H1) ; le deuxième défenseur couvre (G3) ; l'équipe se réorganise vite et se prépare à un second ballon (H2). *Fiabilité* : moyenne pour « couvrir » ; **faible pour le second ballon** (H2 : un extrait gratuit). **Sans source** : la place du couvreur (les 4 m de R101 sont repris), l'absence de règle pour l'équipe qui attaque, la hauteur de la ligne au second ballon (non traitée par les sources).

**Précisions de lecture pour R108 à R112** (`design-technique`, 2026-12-13, relecture écrite en tête du bloc R106-R107 ; aucune règle n'est changée ; ce qui est une proposition est dit).
- *R108, « disputé ».* Le ballon est disputé dès le pas où R57 a **choisi** un joueur de chaque équipe, que leur réaction soit écoulée ou non (R57 ne les fait courir qu'ensuite). Chacun prend son point de tête à ce pas, depuis sa position de l'état du pas, avec la réaction qui lui reste (nulle pour le partenaire visé, tâche 2.2h) ; il le garde comme écrit. Le temps du ballon se compte, comme en R57, depuis l'état du pas.
- *R108, découpe.* Les points sont ceux de la trajectoire prévue à la fin de chaque pas (les Q_k de R57), pas le premier instant où le ballon passe sous `ballon.hauteur_tete` : un centre n'a qu'un ou deux points (S58, à la main : ceux des pas 15 et 16 ; S35 : celui du pas 29 seul).
- *R109, le geste.* **Proposition** : la tête sans duel porte le geste `DISPUTER_DE_LA_TETE`, écrit par la Physique, comme en R85. La frappe en cours (passe, centre, dégagement) reçoit la même issue qu'après un duel (précision sous R85) : `recue` si le joueur est un partenaire du frappeur, `contree` sinon ; `touche_par` : lui ; `arrivee` : le point de la tête.
- *R109, ordre.* À chaque point de la descente : d'abord R85 (un joueur de champ de chaque équipe dans le rayon, envoyés ou non) ; sinon, la tête sans duel si un joueur envoyé est dans le rayon.
- *R111, tirage.* Après un duel : z juste après le U du duel (R86). Sans duel : z est le seul tirage. Flux `physique` dans les deux cas.
- *R111, hauteur de départ.* **Proposition, à confirmer par `design-tactique`** : le ballon part de la hauteur h0 du contact (entre 1,0 et 2,6 m), avec la vitesse verticale `ballon.gravite` × T / 2 − h0 / T, T = `duel_aerien.distance_degagement` / `duel_aerien.vitesse_tete` : il retombe en D après la même durée (1,875 s). C'est R13 quand h0 = 0. Le sommet et la part du trajet au-dessus de `ballon.hauteur_tete` sont donnés par `calculs/compensation_tete_tir.py` pour les deux départs. R86 (remise) garde son départ à hauteur nulle.
- *R112, ce que la Décision lit.* « Le joueur que R57 envoie » et son point d'accès se lisent dans l'état du pas (écrits par la Physique au pas d'avant), pas dans son motif : voir le point 5 de la relecture.

**Interactions, règle par règle.**
- **R13, R15.** Inchangées. Le dégagement de la tête est un ballon lobé comme un autre. *À dire par la Technique* : R13 fait-elle partir un ballon lobé d'une hauteur non nulle (la tête est entre 1,0 et 2,6 m) ? Sinon, départ au sol comme R86, et le ballon « saute » d'un à deux mètres à l'écran.
- **R57.** Le choix des joueurs et la formule ne changent pas ; seul le point visé change, et seulement pour un ballon disputé. La variante 2.1d et le freinage de 2.1c s'appliquent au point de tête.
- **R58, R59.** Un ballon non disputé se contrôle du pied, comme aujourd'hui.
- **R70, R72.** Inchangées. Limite connue : le gardien provisoire ne sort pas ; « qui prend un centre, du gardien ou du central » est non trouvé dans la fiche 05 et attend l'étape du gardien.
- **R75, R76.** Inchangées : toujours pas de défenseur désigné pendant un ballon libre. R112 n'emprunte que la couverture.
- **R85.** Formule, tirage et événement inchangés. Deux ajouts : la tête sans duel (R109) et, en amont, le point de tête (R108), qui fait exister le duel sur un centre.
- **R86.** Inchangée hors de la zone de danger de celui qui joue ; dedans, R111 la remplace.
- **R97 à R101.** Pendant le vol, R99 et R100 jouent comme écrit (B = le ballon). Le joueur envoyé au ballon n'est jamais fermeur (R100 l'écarte déjà) ; le couvreur de R112 non plus.
- **R102, R103, R106, R107.** Aucun effet : pas de porteur pendant le vol. Un membre de la ligne plus haut que le ballon court (R107) pendant qu'un ballon long vole dans son dos : c'est le cas de C1.
- **R104, R105.** Une passe lobée n'est jamais anticipée (R104 ne lit que les passes au sol). Un joueur « en anticipation » ne couvre pas.
- **S35.** Passe de 45 m, A10 et B4 à 0,5 m l'un de l'autre : le ballon est disputé. Calcul à la main, à confirmer par le programme : le seul point de la découpe à hauteur de tête est celui du pas 29, à 1,5 m avant la chute, en (83,5 ; 0), ballon à 1,42 m (au pas 28 il est encore à 2,75 m) ; A10 (1,5 m à faire) et B4 (2 m) y sont bien avant le ballon, s'y posent et attendent. Le ballon descend à 2,6 m à 2,83 m de la chute, donc à 1,33 m d'eux : **le duel a toujours lieu, chance 0,80 inchangée, mais vers (82,2 ; 0) et à 2,6 m de haut, au lieu de (83,5 ; 0) et 1,42 m**. La ligne de S35 et son calcul détaillé sont à mettre à jour avec les nombres du programme. Hors zone de danger pour les deux joueurs : R86 comme aujourd'hui. Variante « passe de 30 m » : même raisonnement, à refaire par le programme (le ballon y devient jouable de la tête avant la chute : le constat « pas de duel » peut changer).

**Ce que R108 à R112 ne lisent pas.** Aucun réglage tactique, aucun attribut nouveau : comportement de base, identique pour les deux équipes, clubs adverses compris. Rien n'est offert au joueur ici (le chapitre 6 portera les consignes de jeu long et de centres, déjà lues par R38 et R43).

**Signalé, hors de cette tâche** (rien n'est écrit) : (1) *la tête au but* n'existe pas : un attaquant qui gagne un centre remet à un partenaire ou pousse le ballon au sol vers le but (R86) ; (2) *le centre contré* n'existe pas (R55 ne contre que les tirs) ; (3) `duel_aerien.pente` (1,5 par mètre, soit 0,015 par centimètre de taille) est **sans source**, et H5 donne environ 0,007 par centimètre (modèle d'un fournisseur, à relire à la source) : point 80 ; (4) « le mieux placé gagne plus souvent » ne passe que par le point de tête (R108), pas par la formule du duel.

**Demandes à la Technique** : relire R108 à R112, surtout le point de tête dans R57 (coût : une trajectoire découpée par joueur envoyé, déjà faite pour le ballon au sol) ; une ligne de journal pour toute tête, avec ou sans duel (proposition : événement `tete`, avec le joueur, le point, la hauteur, la sorte `degagement` ou `remise`, et `duel` : oui ou non), sans quoi une tête sans duel ne laisse aucune trace et le signal H3 ne peut pas se compter ; une valeur, `duel_aerien.distance_degagement` ; le départ d'un ballon lobé depuis une hauteur non nulle (ou dire que non) ; un moyen d'éteindre R108 à R112 pour la non-régression ; un programme de contrôle pour S58 et pour S35 relue. À coder dans la tâche 2.4.

**Tests de sens (développeur). Aucun test sur un nombre de têtes ou de duels.**
1. *Règles éteintes* : même empreinte qu'avant la tâche.
2. *Centre* : S58 : une tête de A4 avant que le ballon touche le sol ; variante `sans-regle` : aucune.
3. *Seul ou à deux* : S58 : aucune ligne `duel` ; variante `duel` : une ligne `duel`, sorte `aerien`.
4. *Dégager* : S58 : après la tête de A4, le ballon est en l'air, son point de chute est plus loin du but de A et plus loin de l'axe que C.
5. *Remettre* : S35 : la tête reste au sol, vers un partenaire.
6. *Couvrir* : S58 : A5 porte le motif `couverture` pendant le vol et se pose entre le point de tête et le but.
7. *Dépassé* : S57 : A4 est désigné, jamais A6 ; variante `sans-compensation` : A6.

**Compteurs à relire après le code** (signaux, jamais cibles) : têtes par match et par poste, part `degagement` et `remise`, part avec et sans duel, têtes après un centre et après un ballon long (ordre de grandeur de H3) ; un match sans aucune tête sur centre est un défaut.

#### Tour 4 : écarts du calcul et quatre points de fond sur R102 à R105 (2026-12-13, par `design-tactique`)

Consigne `memoire/seances/2026-12-13-principes-suivants/consigne-design-tactique-4.md`. Le programme `calculs/retarder_anticiper.py` a été lancé par le CEO (sortie : `calculs/retarder_anticiper-sortie.txt`, « 6 ÉCART(S) »). **Je n'ai trouvé aucune erreur de programme : ses six nombres remplacent les miens**, qui étaient faits à la main. Aucune valeur de réglage n'est changée.

**Les six écarts, reportés** (dans R105, dans les lignes S55 et S56 du tableau des situations, et au point 69) :
1. S55, départs de B5 sur vingt graines : **12,5 attendus (chance 0,623 ; fourchette 8 à 17)**, et non « environ 14 ». Mon compte ne regardait que deux options ; le programme les compte toutes.
2. S55, déplacement de B5 au pas 1, avant la décision de A7 : **5 cm**, et non 2 cm (R8 accélère plus fort au démarrage). La conclusion de « Le passeur change-t-il sa passe ? » ne change pas : 5 cm ne ferment pas la ligne.
3. S56, note de la passe vers A10 : **0,0382**, et non 0,0381 (fermeture 0,393). Arrondi à la main ; le choix de A7 ne change pas.
4. S56, départs à tort sur cent graines : **2,2 attendus (chance 0,0217, dont 0,0102 « évidente » et 0,0116 « intuition » ; fourchette 0 à 6)**, et non « 5 à 10 ».
5. S56, éloignement de B5 à la fin du pas 9 : **2,09 m, lancé à 4,02 m/s** ; il retrouve sa place au pas 30 : **place quittée pendant 3,0 s**, et non « 1,5 m » et « environ deux secondes ».
6. S56, variante `fort`, note de la passe : **0,0384**, et non 0,0381 (retard 0,183 s au lieu de 0,182 s en (59,21 ; 3,98)). Le choix de A7 ne change pas.

Valeurs calculées reportées en plus : S55, point de coupe de B5 **(57,95 ; 0)**, point Q_15 ; il est à portée du ballon au pas 16, à 1,26 m devant A10, qui l'aurait eu au pas 18 (ordre de grandeur, sans R57 ni erreur de frappe). S56, point de coupe (56,99 ; 0), à 3,79 m de sa place. S54 : A4 se pose en (48 ; 5) au pas 33 ; variante `sans-retour` : en (51 ; 5) au pas 30.

**S56 ne montre plus assez d'erreurs, dit tel quel.** Avec 2,2 départs attendus sur cent graines, **une série de cent graines sur neuf n'en montre aucun** ((1 − 0,0217)^100 = 0,11). La scène ne prouve donc pas, à coup sûr, « le défenseur faible se trompe parfois ». Je ne règle aucune valeur pour faire remonter ce nombre. Ce que je change, c'est la façon de regarder : (1) l'attendu de S56 devient « environ 2 départs sur cent, parfois aucun » ; (2) le test de sens 6 (« fausse ») se joue sur une graine où B5 part, **avec les tirages imposés** (demande 4 à la Technique), et non en espérant qu'une graine tombe bien ; (3) sur trois cents graines, 6,5 départs sont attendus et une série sans aucun départ n'arrive qu'une fois sur sept cents : c'est le nombre de graines à lancer si l'on veut le voir sans tirage imposé. Point 82.

**Les quatre points de fond de la relecture technique, tranchés** (une phrase chacun ; les textes de R102, R104, R105 et du test 4 sont corrigés à leur place).
- **(a) Un seul anticipateur à la fois, par équipe.** Tant qu'un joueur d'une équipe porte la marque « en anticipation », aucun autre joueur de cette équipe ne lit ni ne tire ; « un seul par lecture » reste la règle de départage quand plusieurs partiraient au même pas. C'est le point 68 tel qu'il est écrit (« un seul par équipe et par passe »).
- **(b) Troisième issue, `interrompue`.** Quand la marque tombe par une « fin sans attendre » (changement de possession, ballon mort, élimination) avant d'avoir été jugée, l'événement `anticipation` porte l'issue `interrompue` : ni `juste` ni `fausse`, et elle ne compte dans aucune des deux parts des compteurs.
- **(c) Le défenseur qui retarde reste à 2 m, il ne se colle pas.** Tant que le défenseur désigné n'est ni couvert ni dernier (conditions (a) et (b) de R102, lues à chaque pas, à toute distance), sa cible est le point de cadrage (R76 « cadrer » : à `defense.distance_cadrage` du porteur, côté but ; R98 en zone de danger) et son motif `cadrage`, même si sa note la plus haute est « presser » ; dès qu'il est couvert ou dernier, il reprend la cible de son option. Aucune valeur nouvelle. Source : « il freine, reste en équilibre » (fiche 05, T2 ; fiche 04, G2) ; la distance de 2 m est celle du cadrage, sans source propre : point 81. **S53 change** : A4, posté en (48 ; 0), est déjà au point de cadrage ; il n'en bouge pas pendant les 40 pas, à 2 m du porteur, motif `cadrage`, aucun `TACLER` ; les variantes `couvert` et `dernier` ne changent pas (cible : le porteur, `TACLER` au pas 6). Les nombres « 1,278 m au pas 6, chance 0,709 » ne valent plus que pour les deux variantes. `calculs/retarder_anticiper.py`, partie 1, est à mettre à jour par `design-technique` (la ligne « A4 retarde pendant 35 pas… à 0,000 m du porteur » doit disparaître).
- **(d) Le test de sens 4 se joue à retard égal.** Pour mesurer le bruit de lecture seul, B5 est placé, pour chaque niveau d'`anticipation`, à l'endroit qui lui donne le même retard (0,182 s), donc les mêmes notes de A7 : (59,21 ; 3,08) à 0, (59,21 ; 3,98) à 100 (retard 0,183 s, programme), et, à 50, la position que le programme doit donner (entre les deux). Attendu : la chance de partir ne monte jamais quand l'attribut monte ; 0,0217 à 0, 0 à 100, la valeur à 50 est à calculer. L'ancien test (même place pour les trois) reste vrai (0,0217 ; 0 ; 0) mais mesure aussi la réaction.

#### Tirer de loin, faute de mieux (R113, 2026-12-13, par `design-tactique`)

Ligne 26 de `principes-etape-2.md`. **Spécification seulement : rien n'est codé, aucun nombre n'a été calculé par un programme** (ceux de S59 sont faits à la main). Source : `recherche/tactique/06-dribbler-tirer-de-loin.md` (S1 à S5). Aucun chiffre n'est visé : 31,7 % de tirs hors surface et 4,2 % de réussite (S1) sont des signaux, jamais des cibles.

**Pourquoi le moteur ne tire jamais de loin : un défaut de logique, pas un chiffre.** R40 permet le tir jusqu'à 35 m, mais le tir n'est retenu que s'il a la plus haute note (R49), et de loin il ne peut jamais l'avoir. Porteur à 20 m, dans l'axe, libre, personne devant lui (cran 3, attributs 50, à la main) :
- tir : p = 0,60 − 0,40 − 0,093 = 0,107 ; note 1,0 × 0,107 − 0,05 × 0,893 = **0,063** ;
- temporisation (rester où il est) : V = 0,3 × 0,80² = 0,192 ; note **0,182** ;
- conduite de 5 m vers le but : V = 0,3 × 0,85² = 0,217 ; note **0,206** (c'est le nombre de S18).
La carte de valeur provisoire (R34) dit qu'avoir le ballon à 20 m du but « vaut » 0,19 but, **quelle que soit la défense** : elle ne lit que la distance. Le tir de 20 m, lui, vaut 0,06. Garder le ballon bat donc le tir à trois contre un, même sans bouger. Le tir ne passe devant la conduite libre que vers 15 m (0,238 contre 0,231) : c'est exactement la plage du match 42 (150 tirs sur 155 entre 11 et 16,5 m).

**Pourquoi l'axe fermé ne suffira pas, et aggrave.** Un défenseur dans le triangle retire 0,067 à la réussite estimée du tir (R40, `tir.perte_cone`), la pression jusqu'à 0,2 ; rien de cela ne baisse la valeur du lieu. Avec deux fermeurs sur la ligne de tir (R100), le tir de 20 m tombe au plancher (p = 0,107 − 0,133, borné à 0,05 ; note 0,0025), alors que temporiser reste à 0,18. L'axe fermé fera donc **moins de tirs dans la surface et toujours aucun tir de loin**. Aucun vrai joueur ne raisonne ainsi : devant un bloc fermé, garder le ballon à 20 m ne vaut pas trois tirs.

**Ce que je ne corrige pas ici.** La vraie cause est la carte R34, aveugle à la défense ; le chapitre 7 prévoit de la remplacer par une carte calculée par simulation « quand le moteur complet existera ». La refaire maintenant changerait toutes les passes et toutes les conduites près du but : hors de proportion, et contraire à la règle « on ne retouche rien avant l'étape 2 complète ». R113 est une règle locale, de même forme que le dégagement (R46 : une option ouverte par une condition), qui tombera d'elle-même le jour où la carte lira la défense.

R113. [É2] [AV, points 83 à 86] **Tirer de loin, faute de mieux.** À un pas de décision, si le tir est évalué (R40 : ballon à `tir.distance_max` ou moins du centre du but adverse) et si les quatre conditions suivantes sont vraies sur l'état du pas, **le porteur retient le tir**, quelle que soit la note des autres options (exception à R49, comme R50) :
- **(a) il a le temps** : sa pression (R35) vaut 0 (aucun adversaire de champ à moins de `pression.rayon`) ;
- **(b) il ne peut plus avancer** : la conduite vers le centre du but adverse (R44, première direction) a une fermeture fD strictement positive (un adversaire de champ à moins de `conduite.espace_libre` de ses `conduite.distance` prochains mètres) ;
- **(c) il n'a personne à servir devant** : aucune passe au sol évaluée (R33, R37 : partenaire vu, pas hors-jeu) dont le point visé D est plus près du centre du but adverse que le ballon n'a une ligne ouverte (f = 0, « La ligne lue au temps », 2.2f) ;
- **(d) il y croit** : p0 > `bornes.probabilite_min`, avec p0 = `tir.reussite_base` − k × dbut − `tir.perte_angle` × (1 − θ / `tir.angle_plein`) + `tir.gain_technique` × (n(tir) − 0,5), k et θ étant ceux de R40 et R41. C'est la réussite estimée de R40 **sans** les termes de pression (nulle par (a)) et de cône, et sans bornage.
Sinon R49 s'applique sans changement. Le tir lui-même est celui de R42, R54 à R56, sans retouche. (V : S59.)
- *Pourquoi sans le cône dans (d).* Avec l'axe fermé, les fermeurs sont par construction dans le triangle : le terme de cône dirait « jamais » au-delà de 17 m. Or le tir de R42 vise à 1 m du poteau et passe à côté d'eux (S59 : à 0,81 m du fermeur le plus proche, plus que `tir.rayon_contre`) ; c'est le gardien, ou l'erreur de frappe, qui décide. Le tireur de loin sait qu'il y a du monde devant lui et tire quand même : c'est le sens de « choix de repli ».
- *Jusqu'où, avec les valeurs de départ* (à la main, dans l'axe) : cran 3 de `dernier_tiers.tirs_de_loin`, attribut `tir` à 50 : jusqu'à **22 m** environ (p0 = 0,052 à 21,9 m, 0,049 à 22 m) ; cran 5 : **31 m** environ ; cran 1 : **17 m** environ, donc presque jamais hors de la surface ; cran 3 et `tir` à 100 : **25 m** environ. Excentré, l'angle fermé (θ) raccourcit ces distances. La consigne du joueur garde donc son effet, par R41, et l'attribut aussi.
- *Tirages.* Aucun tirage nouveau. Les notes et leur bruit (R48) sont calculés comme d'habitude, dans le même ordre, puis R113 passe devant : le nombre de tirages ne change pas.
- *Précisions de lecture* (`design-technique`, 2026-12-13 ; aucune règle changée). (a) : « vaut 0 » est une égalité exacte, la somme de R35 n'ayant aucun terme positif. (b) : **proposition** : si la conduite vers le but est écartée par R44 (son point D sort du terrain, à moins de 5 m de la ligne de but), (b) est fausse. (c) : « plus près » est strict ; les partenaires sont ceux que R33 retient à ce pas. (d) : borne exclue. Le porteur n'est jamais le gardien provisoire (R71 : il n'évalue que des passes). Contrôle : `calculs/compensation_tete_tir.py`, partie 4.
- *Ce que R113 ne lit pas.* Le score, le temps restant (R6), le poste. Le curseur de rôle `tir` n'agit que par la note de R41, pas sur R113 (point 85).
- *Comportement réel* : le tir hors surface est un choix de repli, plus rare et bien moins efficace que le tir dans la surface (S1 : 31,7 % des tirs, 4,2 % de buts contre 14,7 %) ; il vient « quand l'espace devant le tireur est libre et que la surface est encombrée », des défenseurs « qui ne ferment pas » (S4), d'un « bloc compact dans la surface » (S5). *Fiabilité* (celle de la fiche 06, recopiée) : **bonne pour les chiffres, faible pour les causes** : « aucune source ne chiffre l'effet d'un bloc bas, d'un axe fermé, d'un espace devant le tireur ou de l'absence de partenaire démarqué ». Les conditions (a) à (c) sont donc **des hypothèses d'analystes**, écrites comme telles. **Sans source** : « il tire à chaque fois », le seuil de (d), les deux distances de (a) et (b).

**Interactions, règle par règle.**
- **R34, R36 à R39, R43 à R47.** Inchangées. Leurs notes ne servent plus quand les quatre conditions sont vraies.
- **R40, R41, R42.** Inchangées. Un tir retenu par la note (dans la surface) reste retenu par la note.
- **R31, R45.** Pendant `controle.delai`, pas de décision, donc pas de tir de repli. L'usure de la temporisation n'est pas touchée.
- **R50.** Sur une remise en jeu, seules les passes sont évaluées : pas de R113.
- **R75, R76, R98.** Un défenseur qui sort et cadre à 2 m met la pression (0,5) : la condition (a) tombe. Le tir de repli part donc **avant** que le défenseur désigné arrive, dans la demi-seconde ou la seconde où le porteur est seul devant le bloc : c'est la « fenêtre » d'un vrai tireur de loin. Un pressing plus fort la ferme plus vite : un réglage défensif qui a un effet de plus, sans règle de plus.
- **R99, R100.** Les fermeurs ne mettent pas de pression (ils sont loin) et comptent pour (b) seulement s'ils sont à moins de 9 m devant le porteur.
- **R104.** La lecture d'un défenseur (notes sans bruit du porteur) ne connaît pas R113 : un défenseur peut lire une passe là où le porteur va tirer. C'est une anticipation fausse de plus, rare ; dit tel quel, non corrigé.
- **S18** ne change pas (aucun adversaire de champ : (b) est fausse). **Toute autre situation et tout match changent d'empreinte** dès qu'un porteur libre à moins de 22 m du but a un adversaire dans ses neuf prochains mètres : liste à dresser par la tâche de code.

**Demandes à la Technique.** Relire R113 ; dans la ligne `tir` du journal, un champ `repli` (`oui` ou `non`), sans quoi Raphaël ne peut pas distinguer un tir de repli d'un tir retenu par sa note ; un moyen hors du fichier de réglages d'éteindre la règle (non-régression, variante `sans-regle`) ; un programme de contrôle pour S59 (notes, p0, distance du tir aux trois défenseurs, issue sans erreur de frappe) ; le compteur « tirs hors de la surface » et « dont de repli » dans `./simu match`. Tâche de code : à placer **après l'axe** (R113 se juge avec les fermeurs en place), dans l'ordre que fixera le CEO.

**Tests de sens (développeur). Aucun test sur un nombre de tirs.**
1. *Règle éteinte* : même empreinte qu'avant la tâche.
2. *S59* : ligne `tir` au pas 2, `repli` : `oui`, sur toute graine.
3. *Chaque condition seule* : S59 en rendant fausse une condition à la fois : B6 rapproché à 3 m (pression) ; B6 retiré (variante `axe-ouvert`) ; un partenaire devant, à ligne ouverte ; consigne au cran 1 (variante `cran-1`) : aucun tir.
4. *Sens de la consigne* : la plus grande distance d'où le tir de repli part ne baisse jamais quand le cran de `tirs_de_loin` monte (crans 1, 3, 5).
5. *S18 inchangée*.

**Compteurs à relire après le code** (signaux, jamais cibles) : part des tirs hors de la surface, part de ces tirs qui marquent, part contrée, poste du tireur. Signal de défaut donné par la fiche 06 : plus de la moitié des tirs hors de la surface, ou une réussite très au-dessus de 3 à 5 % ; et, dans l'autre sens, un match sans aucun tir de loin.

### K. Contrat avec le plan technique

R87. [É1, É2] Chaque option de R32 devient un geste de la liste d'actions du plan technique ; la physique en fait ce que disent R51 à R61 et R81 à R86.

| Option ou action | Geste | Ce que la décision précise | Étape |
|---|---|---|---|
| Passe au sol, passe lobée | `PASSER` | Le point visé D, le partenaire visé, la trajectoire (`sol` ou `lobee`), la vitesse de départ voulue en m/s (R52) ou la vitesse horizontale (R53) | 1 |
| Tir | `TIRER` | Le point visé dans le but (y, h) ; la vitesse voulue en m/s (R54) | 1 |
| Conduite | `CONDUIRE` | La direction (R44) | 1 |
| Temporisation | `TEMPORISER` | Rien | 1 |
| Dégagement | `DEGAGER` | La direction | 1 |
| Centre | `CENTRER` | Le point Z (R43) | 1 |
| Contrôle, interception | `CONTROLER` | Rien à ces étapes | 1 |
| Arrêt du gardien provisoire | `ARRETER` | Le point `franchit` | 1 |
| Dribble | `DRIBBLER` | L'adversaire visé | 2 |
| Tacle | `TACLER` | L'adversaire visé ; l'agressivité, en cran entier de 1 à 5 (R80 : cran = 3 + 2 × A). Ajouté le 2026-12-11, confirmé par le CTO | 2 |
| Duel aérien | `DISPUTER_DE_LA_TETE` | Rien | 2 |

Les motifs de déplacement écrits par la décision : `placement`, `demarquage`, `reception`, `interception`, `ballon_libre`, `remise`, `gardien`, `conduite`, `temporisation` (les deux derniers ajoutés à la reprise, pour le porteur : R61), et à l'étape 2 `cadrage`, `coupe_ligne`, `pressing`, `alignement`, `marquage`, `couverture`, `elimine`. Un motif de plus, qui n'est pas écrit par la décision (ajouté le 2026-12-10, question de forme posée par le CTO) : `impose`. Il est porté par un joueur dont le mouvement est dicté par le fichier d'une situation de test et non par une règle : une cible et une allure imposées (S01), ou une position imposée à chaque pas (« déplacé par la situation » : S08, S29, S31, S32). Le moteur l'écrit jusqu'ici `placement`, ce qui laisse croire que R28 a joué. `impose` n'apparaît jamais dans un match. Un joueur « figé » ne se déplace pas : il ne porte aucun motif.

**Qui écrit quoi : ce que fait le code** (ajouté le 2026-12-10, reprise avant 1.4c, par `design-technique` ; le code de 1.4a et 1.4b suit le plan technique et fait foi ; la phrase « écrits par la décision » ci-dessus est donc fausse pour six motifs et deux gestes).

| Qui | Motifs | Gestes |
|---|---|---|
| La Décision | `placement`, `demarquage`, `gardien` ; à l'étape 2 `cadrage`, `coupe_ligne`, `pressing`, `alignement`, `marquage`, `couverture`, `elimine` | Ceux du porteur : `PASSER`, `TIRER`, `CONDUIRE`, `TEMPORISER`, `DEGAGER`, `CENTRER` ; à l'étape 2 `DRIBBLER`, `TACLER` |
| La Physique, qui remplace le déplacement rendu par la Décision | `reception`, `interception`, `ballon_libre` (R57) ; `remise` (tireur, R66) ; `conduite` et `temporisation` (porteur, R61 : après un geste `CONDUIRE` ou `TEMPORISER`, elle poursuit la conduite ou la temporisation entre deux décisions) | `CONTROLER` au contact (R58, R70) ; `ARRETER` sur un tir cadré (R69) ; à l'étape 2 `DISPUTER_DE_LA_TETE` (R85), à confirmer quand elle sera codée |
| La situation de test | `impose` | Le geste « forcé » |

- La Physique ne remplace que le déplacement d'un joueur **qui décide** : son intention porte un motif non vide, autre que `impose`. Pour la tâche 1.4c, la Décision doit donc rendre pour chaque joueur libre, gardien compris, un déplacement et un motif ; elle n'écrit jamais `reception`, `interception`, `ballon_libre` ni `remise`, et n'a pas à écrire `CONTROLER` ni `ARRETER` (une intention qui porte l'un de ces deux gestes reste acceptée : c'est ainsi qu'un joueur figé peut être forcé à le tenter).
- **Un trou pour la tâche 1.4c.** L'attente de `controle.delai` (R31 : le porteur temporise là où il a obtenu le ballon) n'est écrite nulle part dans la Physique, qui ne temporise qu'après un geste `TEMPORISER`. Proposition : la Décision rend `TEMPORISER` au pas où son joueur obtient le ballon, puis rien jusqu'à sa première vraie décision ; le motif `temporisation` vient alors de la Physique, comme pour toute temporisation. À confirmer par `tech-architecte`.
- La Décision ne produit toujours que des intentions ; tous les effets et tous les tirages de ces gestes restent dans la Physique, flux `physique`.
- **Contradictions restantes**, signalées et non corrigées. (1) R1, opération 1, dit que les joueurs décident « cible, allure, motif, geste » : pour ces six motifs et ces deux gestes, c'est la Physique, aux opérations 3, 4 et 6. (2) R75 (étape 2) écarte du rôle de défenseur désigné « un joueur que R57 envoie vers le ballon » : la Décision passe avant R57 dans le pas ; elle ne peut le savoir que par le motif écrit dans l'état du pas précédent, avec un pas de retard, ou en refaisant le calcul de R57. À trancher par `design-tactique` et `tech-architecte` avant l'étape 2. (3) R76, `presser_ballon_libre` : même question. (4) Le tableau ci-dessus, colonne « Ce que la décision précise », garde les lignes `CONTROLER`, `ARRETER` et `DISPUTER_DE_LA_TETE` : elles décrivent le geste, pas qui l'écrit.
- **Tranché le 2026-12-11 (tâche 2.0a, choix 2 confirmé par le CTO).** Contradictions (2) et (3) : la Décision ne refait pas R57. Elle lit, dans la photo, le motif que chaque joueur portait à la fin du pas précédent (`interception`, `ballon_libre`) et l'état du ballon. Un pas de retard, sans effet : la Physique remplace de toute façon le déplacement d'un joueur que R57 envoie au ballon. Le texte est sous R75 et R76.

(V : `./simu situation S01 --graine 1`, pastille désignée : « Motif : impose ». Et `./simu verifier`, tests du contrat ; « anomalies techniques » à 0 sous le tableau de `./simu lot --matchs 1000`.)

R88. [É1] Le moteur déclare dans l'en-tête du journal, champ `reglages_tactiques_non_lus`, chaque réglage présent dans l'entrée qu'il ne lit pas (liste dans « Données »). Changer un réglage non lu ne change pas l'empreinte du match ; changer un réglage lu la change. Forme du champ (réponse à P14) : une liste de textes, triée par ordre alphabétique, sans doublon. Chaque texte est le chemin du réglage à partir de `reglages`, avec des points : `liens`, `consignes.progression.tempo`, `photos.variantes`.
- Un réglage qui vaut `null` n'est pas fourni : il **ne figure pas** dans la liste.
- La position du gardien dans les photos est toujours fournie : `photos.positions.1` figure toujours.
- Un curseur de rôle s'écrit `roles.<rôle>.<curseur>`, sans numéro d'emplacement, une seule fois quel que soit le nombre d'emplacements qui le portent : `roles.attaque_placee.soutien`. Cela vaut pour les cinq curseurs lus par aucune règle, et pour un curseur présent dans un rôle où il n'est pas lu : `roles.defense.risque_passe`, `roles.relance.effort_pressing`. Les cinq curseurs lus par aucune règle (`decrochage_profondeur`, `interieur_largeur`, `entre_les_lignes`, `entree_surface`, `soutien`) figurent donc une fois par rôle où ils sont fournis, soit quinze lignes quand les trois rôles les portent : `roles.relance.soutien`, `roles.attaque_placee.soutien`, `roles.defense.soutien`, et de même pour les quatre autres (précision du 2026-12-10 ; le rôle où ils seront lus est dit dans « Données »).
- L'emplacement 1 (gardien) doit avoir ses trois rôles, comme les dix autres, pour que le fichier ait la même forme partout ; aucun n'est lu, et la liste porte `roles.1`.
(V : S39.)

R90. [É1] [AV, point 20] Ligne du milieu (réponse à T1). Elle se déduit par la même méthode que la ligne défensive (R22), au coup d'envoi, sur la photo `sans_ballon` de la zone (2, 3) : parmi les joueurs de champ qui ne sont pas membres de la ligne défensive, sont membres de la ligne du milieu ceux dont le u est au plus celui du plus bas d'entre eux + `ligne.tolerance`. Avec la tactique `base-442` : les emplacements 6, 7, 8 et 9. Aucune règle de ces étapes ne lit la ligne du milieu : elle n'existe que pour être écrite dans l'en-tête du journal (demande 12 à la Technique) et servir à la mesure des passes entre les lignes. Elle n'a pas de meneur. (V : aucun moyen avant la demande 12 ; ensuite, en-tête du match dans la visionneuse : « ligne du milieu : numéros 6, 7, 8, 9 ».)

R89. [É1] Tant que l'étape 2 n'est pas construite, les règles marquées [É2] n'existent pas : pas de défenseur désigné, pas de tacle ni de dribble, pas de duel aérien (un ballon lobé se contrôle du pied quand il redescend), pas d'alignement, de marquage ni de couverture. Les réglages lus seulement par ces règles sont alors déclarés non lus (R88). (V : en-tête du journal à la fin de l'étape 1.)

### Les cinq effets les plus solides : par quel réglage, par quelle règle

La fiche `recherche/tactique/01-effets-tactiques-etapes-1-2.md` (« Ce que ça implique pour le jeu », point 3) désigne cinq effets. Pour chacun : le réglage qui le provoque à ces étapes et la chaîne de règles par laquelle il doit se produire. Cette spécification dit par où l'effet passe ; elle ne garantit ni qu'il apparaîtra dans les mesures ni son ampleur : c'est ce que les tests jugeront.

| Effet | Réglage d'entrée | Chaîne de règles | Si Raphaël choisit l'autre option de Q5 (consignes non branchées) |
|---|---|---|---|
| C1. Bloc plus haut, ballons récupérés plus haut | Consigne `bloc.hauteur` (cran 1 contre cran 5) | R23 déplace tout le bloc sans ballon. Les interceptions (R57 à R59) et, à l'étape 2, les duels gagnés (R75, R83) ont lieu là où se trouvent les défenseurs. Le lieu des événements `possession` monte ou descend avec le bloc | Reste possible, par les photos `sans_ballon` dessinées plus haut ou plus bas (R21) |
| C4. Bloc compact, moins de passes entre les lignes | Consigne `bloc.compacite` (cran 1 contre cran 5) | R24 rapproche les lignes. Les lignes de passe vers l'espace entre défense et milieu sont plus fermées (f de R37), donc moins bien notées ; les passes tentées quand même sont plus souvent interceptées (R57) ; à l'étape 2, le receveur est marqué et cadré plus vite (R75, R78) | Reste possible, par des photos `sans_ballon` resserrées en longueur |
| C5. Bloc étroit, jeu adverse par les couloirs | Photos `sans_ballon` plus resserrées en largeur (ce n'est pas une consigne : chapitre 6, « Structures ») | R21 place les défenseurs vers l'axe. Les lignes de passe et les conduites dans l'axe sont fermées (R37, R44) ; les options vers les couloirs 1 et 5 sont mieux notées ; le porteur y arrive plus souvent dans la zone où le centre est évalué (R43) | Inchangé : Q5 ne le touche pas |
| C6. Jeu court ou long | Consigne `relance.type` (`courte` contre `longue`) ; curseurs `longueur_passe` et `risque_passe` des rôles | R39 ajoute ou retire de la note selon la longueur ; R36 pèse le risque. Les passes longues sont plus souvent lobées (R38), leur point de chute est plus dispersé (R53), leur réception plus disputée (R57, R59, R85) | Reste possible par les seuls curseurs de rôle, dans toutes les phases et non plus dans la seule relance |
| C9. Tirs de loin | Consigne `dernier_tiers.tirs_de_loin` (cran 1 contre cran 5) ; curseur `tir` des rôles | R41 change la perte de réussite estimée par mètre, donc la distance à partir de laquelle le tir bat les autres options (R49). La physique du tir ne change pas (R54) | Affaibli : il ne resterait que le curseur `tir`, qui pousse à tirer plus souvent sans viser la distance. L'effet sur la distance moyenne serait indirect et peut-être invisible |

Avec ma proposition sur Q5, aucun des cinq effets n'est impossible à provoquer. Avec l'autre option, C9 est le seul qui devient douteux.

### Situations de test

Une situation par comportement. Chaque situation est un petit fichier (terrain, joueurs, position de départ, réglages, durée) que joue `./simu situation <nom> --graine N` et qui s'ouvre en pastilles. **Cette commande n'existe pas encore**, et ces fichiers non plus. Quand une ligne compare deux réglages, la situation existe en deux variantes jouées avec la même graine. « Figé » : le joueur ne décide rien et ne bouge pas. « Forcé » : le premier geste est imposé par la situation. Ce que la situation doit pouvoir imposer est listé dans « Demandes à la Technique ».

**Reprise (réponse à P12).** Ce tableau garde ses numéros et dit ce qu'on doit voir. La mise en place exacte de chaque situation (terrain, coordonnées, attributs, réglages, durée, graines) et le calcul à la main qui justifie chaque choix ou chaque nombre annoncé sont dans la section suivante, « Mise en place détaillée des situations ». Quand le calcul ne donnait pas ce que la ligne annonçait, la mise en place ou la ligne a changé, jamais une règle ni une valeur de départ : les lignes changées sont marquées **[revue]**. S40 à S42 sont nouvelles.

| N° | Nom | Étape | Mise en place | Ce qu'on doit voir |
|---|---|---|---|---|
| S01 | `course` | 1 | Terrain de 40 × 30. Un joueur, pas de ballon, une cible à 30 mètres | **[revue le 2026-12-10]** La pastille démarre vivement, atteint 7 m/s au pas 18 (après 7,30 m), freine à partir du pas 46, est posée sur sa cible au pas 55 et n'en bouge plus ; elle ne la dépasse jamais. Variante avec `vitesse` à 90 : posée au pas 51, quatre pas plus tôt. Variante avec une cible hors du terrain : arrêtée sur la ligne, en (40 ; 0), au pas 58 |
| S02 | `ballon-au-sol` | 1 | Terrain de 60 × 30. Ballon lancé au sol à 12 m/s, aucun joueur | Le ballon ralentit et s'arrête à 48 mètres de son départ |
| S03 | `ballon-lobe` | 1 | **[revue]** Ballon lobé de 30 mètres, forcé, sans erreur. Variante (a) : un joueur figé sous le sommet de la trajectoire, personne au point de chute. Variante (b) : le même joueur, non figé et non visé, plus le partenaire visé au point de chute | (a) Le ballon passe à 4,9 mètres de haut au sommet (hauteur affichée). Deux rebonds, à 30 puis à 39 mètres du départ, hauts de 1,23 puis de 0,31 mètre (sommets lus sur les trames, précision du 2026-12-10 : 4,91 m au pas 10, 1,23 m au pas 25, et 0,29 m aux pas 32 et 33, parce que le sommet du second rebond tombe entre deux pas) ; à 41,7 mètres le ballon roule, et il s'arrête à 45,2 mètres. (b) Le joueur placé sous le sommet ne tente rien, le ballon est trop haut pour lui : aucune ligne `controle` à son numéro. Le joueur au point de chute tente le contrôle un mètre avant la chute : ligne `controle`, et aucun rebond si elle porte `reussi` (chance calculée : 0,83) |
| S04 | `photos` | 1 | Terrain entier. L'équipe A seule. Le ballon est déplacé par la situation d'un centre de zone au suivant | Le bloc entier glisse avec le ballon. Calque des vingt zones |
| S05 | `bloc-hauteur` | 1 | Équipe A sans ballon ; un porteur B figé au centre. Variantes `bloc.hauteur` cran 1 et cran 5 ; `bloc.hauteur_ligne` cran 1 et cran 5 | Entre les deux variantes, tout le bloc est décalé de 20 mètres ; pour la ligne seule, les quatre défenseurs de 12 mètres |
| S06 | `compacite` | 1 | Comme S05. Variantes `bloc.compacite` cran 1 et cran 5 | Distance entre le joueur de champ le plus haut et le plus bas : 36,4 mètres au cran 1, 19,6 au cran 5 (scénario de base, ballon au centre). À l'étape 2, une fois la ligne alignée (R77) : 32,5 et 17,5 |
| S07 | `largeur` | 1 | Équipe A en possession, porteur figé au centre. Variantes `progression.largeur` cran 1 et cran 5 | Écart entre les deux joueurs les plus excentrés : 44,8 mètres au cran 1, 67,2 au cran 5 |
| S08 | `hors-jeu-placement` | 1 | Équipe A en possession, porteur figé au centre. Quatre défenseurs B et leur gardien, que la situation fait monter | Les attaquants A reculent avec la ligne B et ne dépassent jamais l'avant-dernier adversaire |
| S09 | `demarquage` | 1 | **[revue : terrain entier]** Porteur A figé, un partenaire à 15 mètres, un adversaire figé sur la ligne entre eux. Variantes `rayon_liberte` cran 1 et cran 5 | Cran 1 : le partenaire ne bouge pas. Cran 5 : il s'écarte de 8 mètres sur sa droite, de (65 ; 0) à (65 ; 8), et la ligne de passe s'ouvre |
| S10 | `replacement` | 1 | Un joueur A sans ballon placé à 12 mètres de sa position visée. Variantes `rigueur_replacement` cran 1 et cran 5 | **[revue le 2026-12-10]** Il y revient plus vite au cran 5 (allure 1 : posé au pas 30) qu'au cran 1 (allure 0,4 : posé au pas 47). Dans les deux cas il s'arrête sur sa position sans la dépasser |
| S11 | `passe-libre` | 1 | **[revue : terrain entier]** Porteur A, un partenaire à 15 mètres devant lui, aucun adversaire | Passe au sol, contrôle. Lignes `passe` (issue `recue`) et `controle` (issue `reussi` 19 fois sur 20 en moyenne). Le receveur garde le ballon deux pas avant son premier geste |
| S12 | `ligne-fermee` | 1 | **[revue]** Porteur A, deux partenaires symétriques, un adversaire figé à 2,85 mètres d'une des deux lignes de passe (ligne fermée à 5 %). Curseur `conduite` du porteur au cran 1. Variantes `qualite_decision` à 10 et à 90, vingt graines | À 90 : la passe va au partenaire libre, le 10, sur les vingt graines. À 10 : quelques passes vont au 11, vers la ligne gênée (calcul : environ 6 sur 20). Avec un adversaire posé sur la ligne, comme dans la première version, l'écart des notes (0,077) vaut plus de quatre fois le plus grand écart de bruit possible (0,018) : aucune passe n'irait jamais vers la ligne fermée |
| S13 | `risque-passe` | 1 | **[revue]** Porteur A dans son camp, sans bruit de décision ; un partenaire avancé, ligne fermée à 40 %. Variantes `risque_passe` cran 1 et cran 5 | Cran 1 : pas de passe, le porteur garde le ballon sur place. Cran 5 : passe en avant vers le 10. La ligne d'origine annonçait une passe en retrait au cran 1 : avec les valeurs de départ, la passe en retrait ne bat jamais la temporisation (information pour l'Équilibreur) |
| S14 | `jeu-court-jeu-long` | 1 | Terrain entier, onze contre onze, une minute de jeu à partir d'un six mètres de A. Variantes `relance.type` : `courte` et `longue` | **[revue]** `courte` : le six mètres part au sol vers un défenseur central, à 11 mètres. `longue` **[revue le 2026-12-11, décision de Raphaël]** : il part vers un arrière latéral ou vers le milieu axial qui s'est démarqué pendant l'arrêt de jeu, jamais vers un défenseur central, et à plus de 20 mètres (mesuré sur 200 graines : 94 fois le latéral, 106 fois l'axial). La passe lobée n'est choisie que si la ligne au sol est fermée : « long » ne veut pas dire « lobé » avec les valeurs de départ (information pour l'Équilibreur). La ligne `phase` passe de `relance` à `attaque_placee` si le ballon dépasse 37 mètres |
| S15 | `vision` | 1 | Porteur A ; un partenaire à 10 mètres ; un partenaire à 35 mètres, libre et mieux placé. Variantes `vision` à 10 et à 90 | À 10 (portée 20 mètres), il ne joue jamais le partenaire lointain. À 90, il le joue |
| S16 | `tir-arret` | 1 | **[revue : terrain entier, tireur excentré]** Tireur A à 17 mètres du but, 6 mètres à gauche de l'axe, tir forcé ; gardien provisoire B | Lignes `tir` puis `arret` ou `but`, ou `ballon_mort` si le tir n'est pas cadré. Le tir part du côté opposé au gardien : `vise_but` vaut [−2,66 ; 1,00]. Le gardien glisse devant son but |
| S17 | `tir-contre` | 1 | Comme S16, tir forcé sans erreur, plus un défenseur B figé à 3 mètres du tireur sur la trajectoire | Ligne `tir`, issue `contre`, `contre_par` : le 4 de B. Le ballon s'arrête à 3 mètres du défenseur, du côté du tireur |
| S18 | `tirs-de-loin` | 1 | **[revue]** Porteur A à 20 mètres face au but, aucun partenaire, gardien provisoire B. Variantes `dernier_tiers.tirs_de_loin` cran 1 et cran 5 | Cran 5 : il tire dès sa première décision, de 20 mètres (ligne `tir`). Cran 1 : il ne tire pas de là, il conduit vers le but (ligne `conduite`). La ligne d'origine annonçait une passe au cran 1 : le calcul donne la conduite (0,206 contre 0,161) |
| S19 | `centre` | 1 | **[revue]** Porteur A sur l'aile, à 10 mètres de la ligne de fond ; trois partenaires dans la zone visée ; gardien provisoire ; aucun défenseur. Variantes du curseur `centre` cran 1 et cran 5 | Cran 5 : ligne `centre`, ballon lobé vers le point Z. Cran 1 : pas de centre, une passe au sol vers le 10. Avec deux partenaires seulement, comme dans la première version, la passe au sol bat le centre même au cran 5 (0,192 contre 0,177) |
| S20 | `conduite` | 1 | Porteur A au milieu, sans bruit de décision, 20 mètres libres devant lui, un partenaire en retrait | Il conduit vers le but (ligne `conduite`). **[revue]** Variante avec un adversaire figé à 1 mètre devant lui : ~~il conduit de côté, vers sa droite~~ depuis la tâche 2.2f, il remet en retrait à A4 (le presseur devant lui ne ferme plus la passe en retrait ; voir l. 1593), variante à récrire par `design-technique` |
| S21 | `degagement` | 1 | Porteur A dans sa zone de relance, deux adversaires figés à 1,5 mètre, aucun partenaire | Ligne `degagement` : ballon lobé d'environ 45 mètres, dans une direction qui peut s'écarter nettement de l'axe (écart type calculé : 30 degrés sous pression maximale). **[revue]** Variante avec un seul adversaire figé à 3 mètres : aucune ligne `degagement`, le porteur garde le ballon sur place |
| S22 | `interception` | 1 | Passe forcée de 20 mètres, sans erreur. Un adversaire B (`anticipation` 90) à 2 mètres de la trajectoire | B coupe la trajectoire vers 11,5 mètres du départ. Lignes `controle` (nature `interception`) et `passe` (issue `interceptee` ou `contree`) ; quand le contrôle réussit (~~chance calculée 0,70~~ ; tâche 2.2g : B6, posé après sa réaction, rate environ 6 fois sur 1 000), ligne `possession` (issue `interception`) |
| S23 | `controle-rate` | 1 | Passe forcée à 25 m/s, sans erreur, vers un partenaire à 10 mètres, un adversaire figé à 1 mètre de lui. Vingt graines | ~~Sur certaines graines (calcul : entre 3 et 12 sur 20, **[revue le 2026-12-10]**), `controle` issue `rate` : le ballon s'arrête à 2 mètres et le joueur le plus proche va le chercher.~~ **[reprise, tâche 2.2g, sous R59 ; codée le 2026-12-13]** : tirages imposés (U = 0,99, z = +1) ; le ballon raté continue vers l'avant, dévié de 30 degrés, à 0,3 fois sa vitesse |
| S24 | `touche` | 1 | Passe forcée vers la ligne de touche | `ballon_mort` (issue `touche`). L'horloge de jeu effectif s'arrête au moins 5 secondes ; les pastilles se replacent ; aucun adversaire à moins de 9 mètres du ballon. `remise_en_jeu` (sorte `touche`), puis `passe` avec `remise` : `touche` |
| S25 | `six-metres` | 1 | Tir forcé à côté du but. Variante : passe forcée d'un défenseur derrière sa propre ligne de but | Dans les deux cas : `ballon_mort` (issue `sortie_de_but`), puis six mètres tiré par le gardien provisoire. Pas de corner |
| S26 | `hors-jeu` | 1 | Passe forcée vers un attaquant figé derrière l'avant-dernier défenseur | Lignes `hors_jeu`, `ballon_mort` (issue `hors_jeu`), `passe` (issue `hors_jeu`), puis coup franc pour l'autre équipe |
| S27 | `but-engagement` | 1 | **[revue : le gardien n'est plus figé]** Tir forcé à 8 mètres, sans erreur ; le gardien provisoire, à sa place, est trop loin du point visé (2,66 mètres pour une portée de 1,28) | Lignes `tir` (issue `cadre`), `but`, `ballon_mort` (issue `but`). Coup d'envoi par l'équipe qui a encaissé, chacun dans son camp |
| S28 | `gardien-relance` | 1 | Passe forcée trop longue, qui arrive au gardien provisoire adverse ; un attaquant près de lui | Le gardien prend le ballon (`possession`, issue `gardien`), attend 3 secondes, relance par une passe. L'attaquant ne le tacle pas |
| S29 | `cadrage` | 2 | **[revue]** Porteur A que la situation fait avancer vers le but à 2 m/s, un défenseur B à 6 mètres, agressivité de B au cran 1. Variante : B à 15 mètres | B se place à 2 mètres environ, entre le porteur et son but, et recule avec lui (motif `cadrage`), sans tacler. Variante : B ne sort pas |
| S30 | `presser-couper` | 2 | (a) Porteur A figé au milieu, défenseur B à 2 mètres ; variantes `effort_pressing` cran 1 et cran 5. (b) Porteur A figé au milieu, un partenaire A à 25 mètres du but de B, un défenseur B à 3 mètres de la ligne qui les relie | (a) Cran 1 : B cadre, il reste à 2 mètres. Cran 5 : B court sur le porteur (motif `pressing`) et le tacle (ligne `duel`). (b) B se met sur la ligne de passe, en (62 ; 0) (motif `coupe_ligne`) |
| S31 | `tacle` | 2 | **[revue]** Porteur A que la situation fait avancer à 5 m/s droit sur un défenseur B, attributs égaux. Vingt graines | Ligne `duel`, sorte `sol`. Selon la graine : `ballon_gagne`, `defenseur_elimine` (B reste immobile une seconde), plus rarement `faute` (une fois sur dix) |
| S32 | `agressivite` | 2 | **[revue]** Défenseur B plus rapide (`vitesse` 90) qui rattrape par derrière le porteur A, que la situation fait avancer à 4 m/s. Variantes `bloc.agressivite_tacles` cran 1 et cran 5 | Cran 1 : aucun tacle. Cran 5 : B tacle de dos ; sur vingt graines, plus de fautes qu'en S31 (une fois sur trois, contre une sur dix) |
| S33 | `dribble` | 2 | Porteur A (`dribble` 80, curseur `dribble` cran 5) face à un défenseur B figé (`tacle` 30) à 1,5 mètre, aucun partenaire | Geste `DRIBBLER`, ligne `duel` (déclencheur `dribble`), jamais de faute, le plus souvent `defenseur_elimine` (calcul : 13 fois sur 20) : A passe |
| S34 | `faute` | 2 | Comme S32 au cran 5, sur la première des graines 1 à 20 dont la ligne `duel` porte l'issue `faute`. Variante dans la surface de réparation de B | Lignes `duel` (issue `faute`), `faute`, `ballon_mort`, puis coup franc tiré par la victime. Variante : coup franc sur la limite de la surface, en (88,5 ; 0), pas de penalty |
| S35 | `duel-aerien` | 2 | **[revue]** Passe lobée forcée de 45 mètres, sans erreur, vers un joueur A de 190 cm, marqué par un joueur B de 170 cm. Vingt graines. Variantes : sans B ; chute à 0,5 mètre devant le gardien provisoire, sans joueur de champ près de lui, puis avec A et B | Ligne `duel`, sorte `aerien`, gagné par A environ quatre fois sur cinq (chance calculée : 0,80), puis tête vers un partenaire. Sans B : pas de duel, contrôle du pied. Près du gardien, sans joueur de champ : il prend le ballon. Près du gardien, avec A et B au point de chute : le duel a lieu avant que le ballon n'arrive au gardien (R70). Avec une passe de 30 mètres, comme dans la première version, le ballon arrive dans les pieds et il n'y a pas de duel (R85) |
| S36 | `ligne-alignee` | 2 | Comme S05, crans 3 | Les quatre défenseurs sont à la même hauteur que le meneur de la ligne, le numéro 2 : u = 32,88 |
| S37 | `marquage` | 2 | Équipe A sans ballon ; un attaquant B figé à 5 mètres de la position visée d'un milieu A. Variantes `serrage_marquage` cran 1 et cran 5 | Cran 1 : le milieu reste à sa place, en (40 ; 0). Cran 5 : il fait 60 % du chemin vers le point situé à 2 mètres de l'attaquant, côté but, et s'arrête en (37,01 ; 2,27) |
| S38 | `couverture` | 2 | Un porteur B figé à 5 mètres d'un milieu A, qui sort sur lui | Le partenaire le plus proche de la place quittée glisse à mi-chemin vers elle, de (40 ; −10) à (40 ; −5) (motif `couverture`) |
| S40 | `temporisation` | 1 | **[nouvelle]** Porteur A au milieu, aucun partenaire, trois adversaires figés à 5 mètres, un au bout de chacune de ses trois conduites | Le porteur reste sur place avec le ballon pendant toute la situation, motif `temporisation` ; aucune ligne `conduite`, `passe` ni `tir` |
| S41 | `exemple-1` | 1 | **[nouvelle]** Les positions de l'exemple 1. Vingt graines | La première ligne de la liste des événements est une `passe` du 7 vers le 10, sur les vingt graines |
| S42 | `exemple-2` | 1 | **[nouvelle]** Les positions de l'exemple 2, tir forcé, tirages imposés. Trois variantes de tirage, plus une variante sous pression | Sans erreur : `franchit` [−2,66 ; 1,00], puis `but`. Tirages (+0,5 ; +1,0) : [−2,09 ; 1,85], puis `arret`. Tirages (+0,5 ; +1,7) : [−2,09 ; 2,45], issue `non_cadre`. Sous pression, tirages (+0,5 ; +1,0) : [−1,81 ; 2,27] |
| S43 | `blocage` | 2 | **[nouvelle, 2026-12-12, proposition (point 41)]** Le blocage de la graine 18 : A4 porteur devant son but, B10 sur sa seule ligne de passe à 3,7 m, le receveur marqué. Vingt graines. Variante `blocage-sans-usure` (`temporisation.usure` à 0) | A4 temporise, puis repart en conduite à 45° vers l'axe, entre les pas 52 et 77 selon la graine (pas 62 sans bruit). B10 en `coupe_ligne`, immobile tant que A4 ne bouge pas. Variante : A4 temporise jusqu'à la fin, aucune ligne `conduite` |
| S44 à S48 | `banc-reference`, `banc-rapide`, `banc-haut`, `banc-presse`, `banc-surpris` | 1 | **[nouvelles, 2026-12-13, tâche 2.2g, sous R59]** La même passe forcée, sans erreur, jouée sur les graines 1 à 1 000 ; une seule cause de raté change d'une situation à l'autre (vitesse, hauteur, pression, préparation) | Tableau du banc : la référence a le moins de contrôles ratés, chacune des quatre autres en a au moins autant ; un ballon raté continue vers l'avant. Aucun total attendu |
| S49 | `axe-cote-but` | 2 | **[à créer, 2026-12-13, R98, `design-tactique`]** Repère de A, qui défend le but en u = 0. B9, porteur figé, en (18 ; 10) ; A4 posté en (16 ; 16), sur le côté. Durée 40 | A4 est désigné (porteur à 6,32 m) et vient se poser en (16,33 ; 8,90), motif `cadrage` : entre le porteur et le but, un peu à l'intérieur de la ligne porteur – centre du but (qui passerait par (16,25 ; 9,03)). Case « Cône du tir » ou à l'œil : A4 est dans le triangle B9-poteaux. Confirmé par `calculs/proteger_axe.py` le 2026-12-13 |
| S50 | `axe-fermeture` | 2 | **[à créer, 2026-12-13, R97, R99, R100]** L'image du match 42. B9, porteur figé, en (14 ; 0), plein axe ; A4 posté en (8 ; −7) et A5 posté en (8 ; 7), deux centraux écartés ; personne n'a le porteur dans son rayon de sortie (9,22 m). **Retouche de `design-technique`, confirmée par `design-tactique` au tour 2 : A4 et A5 ont `effort_pressing` au cran 1 (rayon de sortie 4 m, comme S30 (a)), pour ne montrer que R100.** Durée 40. Variante `sans-axe` : `axe.distance_danger` à 0. Variante `cran-3` (tour 2) : `effort_pressing` au cran 3 (rayon 8 m) | Les deux centraux rentrent et se posent en (7,47 ; −0,85) et (7,47 ; 0,85), motif `fermeture_axe` : tous deux dans le triangle, côte à côte, pas l'un derrière l'autre. Variante `sans-axe` : ils restent en (8 ; −7) et (8 ; 7), triangle vide, comme aujourd'hui. Variante `cran-3` (comportement voulu, G3) : en rentrant, A4 a le porteur dans son rayon et est désigné au pas 11 ; il se pose en (12 ; 0), motif `cadrage`, et A5 derrière lui en (8 ; 0), motif `couverture`. Resserrement : v de ±7 à ±4,9 ; puis écart de 4,08 m à la ligne de tir. Confirmé par `calculs/proteger_axe.py` le 2026-12-13 (sortie : `calculs/proteger_axe-sortie.txt`) |
| S51 | `axe-couverture` | 2 | **[à créer, 2026-12-13, R98, R101]** B9, porteur figé, en (20 ; 6) ; A4 posté en (16 ; 9) ; A5 posté en (10 ; −4), **qui n'est pas membre de la ligne défensive (tour 2)**. Durée 50 | A4, désigné, se pose en (18,14 ; 5,27), motif `cadrage`. A5 vient derrière lui en (14,25 ; 4,28), motif `couverture` : les trois pastilles B9, A4, A5 sont presque alignées vers le but, A5 à 6 m du porteur. Sans la règle (R79), A5 s'arrêterait en (13 ; 2,5), à côté de la ligne. Confirmé par `calculs/proteger_axe.py` le 2026-12-13 |
| S52 | `axe-compensation` | 2 | **[à créer plus tard, quand les duels au sol sont codés ; R101, compensation]** Comme S51, A4 éliminé dès le départ (ou duel forcé perdu), A5 posté en (14,25 ; 4,28), A6 posté en (9 ; −3) | A5 devient le défenseur désigné et sort à 2 m du porteur ; A6 prend la place du couvreur. Si A5 ne sort pas, la compensation « simple » ne tient pas : le dire |
| S53 | `retarder` | 2 | **[à créer avec la tâche 2.3c, 2026-12-13, R102, `design-tactique`]** Repère de A, qui défend le but en u = 0 ; milieu de terrain, hors zone de danger. C'est S30 (a), cran 5, vue de l'autre équipe, plus un partenaire. B9, porteur figé, en (50 ; 0). A4 posté en (48 ; 0), `effort_pressing` au cran 5, le reste au cran 3, attributs 50. A5 **figé** en (40 ; 6) : côté but (40 < 50), mais à 11,66 m du porteur. Durée 40. Variante `couvert` : A5 figé en (45 ; 3), à 5,83 m du porteur. Variante `dernier` : pas de A5 | **[corrigé au tour 4, point de fond (c)]** A4 est désigné au pas 1 ; sa note la plus haute est « presser » (0,41 contre 0,325 pour cadrer), mais il n'est ni couvert (11,66 m > 8 m) ni dernier (A5 est côté but) : sa cible est le point de cadrage, (48 ; 0), où il est déjà, motif `cadrage`. **Il reste à 2 m du porteur pendant les 40 pas : aucun geste `TACLER`, aucune ligne `duel`**, et les deux pastilles ne se confondent jamais. (Sans R102, il courrait sur le porteur et taclerait au pas 6, à 1,278 m, chance estimée 0,709 pour un seuil de 0,50 : programme.) Variante `couvert` : A5 est à 5,83 m, côté but : `TACLER` au pas 6, ligne `duel` (faute 0,10 ; `ballon_gagne` 0,64 ; `defenseur_elimine` 0,26, comme S30 (a)). Variante `dernier` : personne côté but : `TACLER` au pas 6, mêmes nombres. Nombres repris de S30 (a) (`calculs/defense-sortie.txt`) ; distances faites à la main, à confirmer |
| S54 | `retour-cote-but` | 2 | **[à créer après 2.3c, 2026-12-13, R103, `design-tactique`]** Repère de A, milieu de terrain, hors zone de danger. B9, porteur figé, en (50 ; 0). A5 posté en (48 ; 0), curseurs au cran 3. A4 posté en (54 ; 10), **éliminé dès le départ** (pas 1 à 10), marqué « en retour », battu par B9. Ni A4 ni A5 n'est membre de la ligne défensive. Durée 40. Variante `sans-retour` : A4 éliminé dès le départ, sans la marque | A5 est désigné au pas 1 et cadre (0,325 contre 0,26 pour presser) ; il est déjà à son point, (48 ; 0), et ne tacle pas (2 m). A4 ne bouge pas des pas 1 à 10, motif `elimine`. Au pas 11 il redécide ; R79 lui donne la cible (51 ; 5), plus haut que le ballon ; R103 la ramène en **(48 ; 5)**, 2 m derrière le ballon. Il y court (allure 1, 7,81 m), motif `retour`, et s'y pose : à 5,39 m du porteur, côté but. A5 reste désigné (A4 est à 10,77 m au pas 11, hors de son rayon de 8 m). Variante `sans-retour` : A4 trottine (allure 0,7) jusqu'en (51 ; 5), motif `couverture`, et reste plus haut que le ballon. Nombres faits à la main, à confirmer par un programme |
| S55 | `anticipation-passe` | 2 | **[à créer avec la tâche « 2.2i », 2026-12-13, R104, R105, `design-tactique`]** Repère de A, qui attaque vers u = 105. A7, porteur qui décide, ballon aux pieds au pas 0, en (40 ; 0). A10 posté en (59,21 ; 0) : passe de 19,21 m (celle des ordres de grandeur de 2.2f : le ballon arrive après 1,638 s). B5 posté en (59,21 ; 5), à 5 m sur le côté du receveur. Attributs 50, curseurs au cran 3, personne d'autre. Durée 40, vingt graines. Variante `fort` : B5 à 90 d'`anticipation`. Variante `sans-anticipation` : règle éteinte | Notes sans bruit de A7 (à la main) : passe au sol vers A10 **0,0653** (p = 0,8347, ligne ouverte : B5 a 0,476 s de retard avec sa réaction, plus que la marge de 0,3 s) ; conduite dans l'axe 0,0402 ; conduites de côté 0,0367 ; temporisation 0,0295. Avance réelle de la passe : **0,0251**, au-dessus du seuil de 0,02 : la passe est évidente. B5 est candidat : 0 < 0,476 ≤ 0,7 ; sans attendre il serait au point d'arrivée 0,224 s avant le ballon (course 1,414 s contre 1,638 s). À 50, il lit à ± 0,01 par note : il part avec une chance de **0,623 : 12,5 départs attendus sur 20 graines, fourchette 8 à 17** (programme, tour 4 ; j'avais écrit « environ 14 ») ; variante `fort` (± 0,002) : **20 sur 20**. Quand il part : motif `anticipation` au pas 1, **avant** la ligne `passe` de A7 au pas 2 (A7 passe à A10 sur toute graine : son bruit, ± 0,005, ne renverse pas 0,0251) ; motif `interception` dès le pas 3 ; il coupe devant A10 (programme, ordre de grandeur sans R57 ni erreur de frappe : point de coupe (57,95 ; 0), à portée du ballon au pas 16, à 1,26 m devant A10, qui l'aurait eu au pas 18), ligne `controle` de B5, puis `possession`, issue `interception`, s'il réussit son contrôle (R59). Graines où il ne part pas, et variante `sans-anticipation` : B5 reste en place jusqu'au pas 8, n'a aucun point d'accès avant le receveur, et A10 reçoit. **Nombres confirmés ou corrigés par `calculs/retarder_anticiper.py` (tour 4)** |
| S56 | `anticipation-ratee` | 2 | **[à créer avec la tâche « 2.2i », 2026-12-13, R104, R105, `design-tactique`]** Comme S55, avec : A7 à 100 de `qualite_decision` (aucun bruit : son choix est le même sur toute graine) ; B5 à **0** d'`anticipation`, posté en (59,21 ; 3,08). Durée 40, **cent graines**. Variante `fort` : B5 à 100 d'`anticipation`, posté en (59,21 ; 3,98) (même fermeture de la ligne vue par A7, sa réaction étant plus courte) | Notes sans bruit de A7 : B5 n'a que 0,182 s de retard, la ligne est à moitié fermée (f = 0,393), la passe vers A10 tombe à **0,0382** (programme, tour 4), sous la conduite dans l'axe (**0,0402**). **A7 conduit vers le but au pas 2, sur toute graine ; il ne passe pas.** B5 est candidat (0 < 0,182 ≤ 0,8). À 0 d'`anticipation` il lit à ± 0,02 par note : avec une chance de **0,0217 (2,2 départs attendus sur cent graines, fourchette 0 à 6 ; programme, tour 4 : j'avais écrit « 5 à 10 »)**, il croit la passe évidente (0,0102) ou la joue à l'intuition (0,0116), et part au pas 1, motif `anticipation`, vers la ligne de A10. **Une série de cent graines sur neuf n'en montre aucun** : pour le voir à coup sûr, tirages imposés, ou trois cents graines (voir « Tour 4 »). Aucune passe ne vient : il court vers son point de coupe (56,99 ; 0) jusqu'au pas 9 compris (8 pas de réaction), s'éloigne de **2,09 m** de sa place, lancé à 4,02 m/s, puis revient en trottinant et s'y pose au pas 30 : **place quittée pendant 3,0 s** ; l'événement `anticipation` porte l'issue `fausse`. Pendant ce temps A7 avance balle au pied. Variante `fort` : B5 lit les notes exactes, voit la conduite devant la passe, **ne part sur aucune graine**. Dit tel quel : dans cette scène à trois joueurs le coût se voit peu (personne ne profite de la place quittée) ; il se juge en match. Variante `fort` : note de la passe 0,0384 (retard 0,183 s). **Nombres confirmés ou corrigés par `calculs/retarder_anticiper.py` (tour 4)** |
| S57 | `compensation-depasse` | 2 | **[à créer après 2.3c, avec R103 ; 2026-12-13, R106, R107, `design-tactique`]** Repère de A, qui défend le but en u = 0 ; milieu de terrain, hors zone de danger. B9, porteur figé, en (40 ; 0). A6 posté en (43 ; 1) : à 3,16 m du porteur, mais 3 m plus haut que lui, donc dépassé (marge 1 m). A4 posté en (34 ; 2) : à 6,32 m, côté but. Ni l'un ni l'autre n'est membre de la ligne. Crans 3, attributs 50. Durée 40. Variante `sans-compensation` : R106 éteinte. Variante `ligne` (R107) : B9 figé en (30 ; 0) ; A3, meneur de la ligne, posté en (27 ; −10) ; A4, membre de la ligne, posté en (33 ; 5) ; `effort_pressing` au cran 1 (rayon 4 m : personne ne sort) | Les deux ont le porteur dans leur rayon de 8 m. **A4 est désigné au pas 1**, bien que A6 soit deux fois plus près : A6 est dépassé. A4 cadre (0,25 + la valeur du lieu, contre 0,30 − 0,02 × 6,32 = 0,174 pour presser) et vient se poser en (38 ; 0), entre le porteur et le but, motif `cadrage` (4,47 m). A6 couvre (R79) : cible (43 ; 1) + 0,5 × ((34 ; 2) − (43 ; 1)) = **(38,5 ; 1,5)**, derrière le ballon ; il y va à l'allure de R28 (il n'est pas membre de la ligne), motif `couverture`. Les rôles se sont échangés. Variante `sans-compensation` : A6, le plus proche, est désigné ; il doit contourner le porteur pour atteindre (38 ; 0), et A4 ne fait que la moitié du chemin vers la place de A6, en (38,5 ; 1,5). Variante `ligne` : R77 donne à A4 la cible (27 ; 5), derrière le ballon alors qu'il est 3 m plus haut que lui : il **court** (allure 1), motif `retour`, jusqu'à hauteur du ballon (3 m), puis finit à l'allure 0,7, motif `alignement` ; sans R107 il trottine tout du long. Nombres faits à la main, à confirmer par un programme |
| S58 | `tete-centre` | 2 | **[à créer avec la tâche 2.4 ; 2026-12-13, R108 à R112, `design-tactique`]** Repère de A, qui défend le but en u = 0. B7 en (12 ; 27), forcé : centre sans erreur vers Z = (9 ; 0). A4 posté en (9,39 ; 3,48), sous la trajectoire, 3,5 m avant Z. A5 posté en (6 ; 0), pas membre de la ligne. B9 posté en (9 ; −6). Pas de gardien. Crans 3, attributs 50, tailles égales. Durée 60. Variante `duel` : B9 posté en (10,2 ; 4,6), à 1,38 m de A4. Variante `sans-regle` : R108 à R112 éteintes | Le centre fait 27,17 m, vole 1,81 s, culmine à 4,02 m. **Aujourd'hui** (variante `sans-regle`) : A4 et B9 courent vers Z ; à 1,5 m de Z le ballon est à 0,84 m, sous la hauteur de tête : aucune tête, aucune ligne `duel`, contrôle du pied. **Avec les règles** : le ballon est disputé (A4 serait en Z en 1,82 s, dans la marge de 1 s). Point de tête de A4 : le point du pas 15, (9,52 ; 4,64), ballon à 2,29 m (au pas 14 il est à 2,82 m, trop haut) ; A4 n'a que 1,17 m à faire. B9, à 9 m et plus, n'a aucun point de tête : il court vers Z. Le ballon descend à 2,6 m en (9,61 ; 5,48), à 1 m environ de A4, seul dans le rayon : **tête de A4 sans duel, pendant le pas 15, aucune ligne `duel`**. C est à 11,06 m de son but : il **dégage**. Sans erreur, d = (0,503 ; 0,865), point de chute D = **(17,15 ; 18,45)**, à 25,2 m du but au lieu de 11,1 m, et 13 m plus loin de l'axe ; vol de 1,875 s, sommet vers 4,3 m. Pendant le vol du centre, A5 porte le motif `couverture` : d'abord vers (7,70 ; 1,74) (R79, ballon à plus de 25 m du but), puis, le ballon entré dans la zone (pleinement après 0,54 s), vers K = **(5,92 ; 2,89)**, 4 m derrière le point de tête, sur la ligne point de tête – but. Variante `duel` : B9 a le même point de tête ; les deux sont dans le rayon : ligne `duel`, sorte `aerien`, une chance sur deux chacun ; A4 vainqueur dégage vers D ; B9 vainqueur remet (R86 : aucun partenaire à moins de 15 m, le ballon part au sol vers le but). Hypothèse du calcul : accélération de 4 m/s² à 50 (déduite de S35). **Nombres faits à la main, à confirmer par un programme** |
| S59 | `tir-de-repli` | 2 | **[à créer avec la tâche de R113, après l'axe ; 2026-12-13, `design-tactique`]** Repère de A, qui attaque vers u = 105. A8, porteur qui décide, ballon aux pieds au pas 0, en (85 ; 0), à 20 m du but, à 100 de `qualite_decision` (aucun bruit), autres attributs 50, crans 3. A6 posté en (80 ; 12), en retrait. B6 **figé** en (92 ; 0), 7 m devant lui. B4 et B5 **figés** en (97,53 ; −0,85) et (97,53 ; 0,85), les deux fermeurs de S50. Gardien provisoire B. Durée 30. Variante `sans-regle` : R113 éteinte. Variante `axe-ouvert` : sans B6. Variante `cran-1` : `dernier_tiers.tirs_de_loin` au cran 1 | Notes de A8 au pas 2 (à la main) : tir **0,0025** (trois défenseurs dans le triangle : p au plancher, 0,05) ; conduite vers le but 0,1497 (B6 à 2 m du bout du chemin : fD = 0,5) ; conduites de côté **0,1968** ; temporisation 0,1821 ; passe en retrait vers A6 0,1352. Les quatre conditions : pression 0 (B6 à 7 m) ; fD = 0,5 ; A6 est plus loin du but (27,7 m) ; p0 = 0,107, au-dessus de 0,05. **Ligne `tir` de A8 au pas 2, `repli` : `oui`**, `vise_but` [−2,66 ; 1,00]. Sans erreur de frappe, le ballon passe à 0,92 m de B6 et à 0,81 m de B5 (pas de contre : `tir.rayon_contre` 0,5 m), vole environ 0,88 s ; la portée du gardien (3,3 m) couvre l'écart de 2,66 m : **arrêt** ; avec l'erreur de frappe, selon la graine : arrêt, but, tir non cadré ou contre. Variante `sans-regle` : aucun tir ; A8 conduit sur le côté (vers les v positifs, première des deux à égalité), ligne `conduite` au pas 2 : c'est le moteur d'aujourd'hui. Variante `axe-ouvert` : la conduite vers le but est libre (0,2056) : il avance, aucun tir au pas 2. Variante `cran-1` : p0 = −0,053 : il n'y croit pas, aucun tir. **Nombres faits à la main, à confirmer par un programme** |
| S39 | `reglage-non-lu` | 1 | `./simu match --graine 42` avec le scénario de base, puis avec une tactique identique où l'on a ajouté un lien, un circuit et changé la position du gardien dans une photo | Même empreinte ; l'en-tête liste ces réglages dans `reglages_tactiques_non_lus`. Puis changer `bloc.hauteur` : l'empreinte change |

### Ballon naturel : situations revues (2026-12-11)

**Valeurs calculées par le programme** (`python3 specs/moteur-de-match/calculs/ballon.py`, lancé par le CEO le 2026-12-11 : « RÉSULTAT : aucun écart »). Elles font foi sur la colonne « Après (estimation) » du tableau ci-dessous.

  - S02 : lancé à 12 m/s, le ballon s'arrête à 35,59 m de son départ, en (40,59 ; 0), au pas 93 (avant : 48 m, pas 80)
  - Passe ratée lancée à 15 m/s (mesure du CEO) : 44,7 m de roulement au lieu de 75
  - S11 (15 m) : départ à 13,70 m/s, arrivée à 9,00 m/s après 1,35 s (pas 14)
  - Exemple 1 (17 m) : départ à 14,37 m/s, arrivée à 9,00 m/s après 1,49 s (pas 15)
  - S22 (20 m) : départ à 15,38 m/s, arrivée à 9,00 m/s après 1,69 s (pas 17)
  - S26 (25 m) : départ à 17,13 m/s, arrivée à 9,00 m/s après 2,00 s (pas 20)
  - Passe au sol : la vitesse maximale de 25 m/s est atteinte à partir de 46 m ; au-delà le ballon arrive à moins de 9 m/s
  - Passe au sol la plus longue possible : 71,1 m (arrêt d'un ballon lancé à 25 m/s)
  - S03 (a) : le ballon lobé s'arrête à 48,36 m du départ, au pas 84 (avant : 45,20 m) ; les hauteurs ne changent pas
  - S22, B6 en (62 ; 2) : point d'accès u = 61,97 au pas 9, ballon à 11,46 m/s, ~~chance du contrôle 0,70~~ (tâche 2.2g : chance de rater voisine de 0,006)
  - S22, B6 en (64 ; 2) : point d'accès u = 63,10 au pas 10, ballon à 11,11 m/s, ~~chance du contrôle 0,70~~ (tâche 2.2g : chance de rater voisine de 0,006)
  - S22, B6 en (66 ; 2) : point d'accès u = 64,19 au pas 11, ballon à 10,77 m/s, ~~chance du contrôle 0,70~~ (tâche 2.2g : chance de rater voisine de 0,006)
  - S23 : ballon à 21,33 m/s à 1 m du receveur ; ~~chance du contrôle 0,691 ; ratés attendus : entre 2 et 11 sur 20, entre 49 et 75 sur 200 (avant : 3 à 12, 60 à 88)~~ (tâche 2.2g : chance de rater 0,0354 ; le raté est imposé)
  - S24 : le ballon sort au pas 8 à 11,7 m/s (avant : pas 7), s'arrête au pas 14 en (50,0 ; 40,0), contre la limite ; B6 le ramasse 4,7 s après la sortie, est posé sur la ligne 7,4 s après ; remise jouée vers le pas 82 (avant : pas 57), à deux pas près
  - S25 : le tir franchit la ligne au pas 8 ; le ballon s'immobilise au pas 15 en (111,0 ; 8,2) ; le gardien le ramasse 3,8 s après la sortie et le pose au six mètres 9,3 s après ; remise jouée vers le pas 101
  - S25, variante : passe partie à 12,15 m/s, sortie au pas 5, ballon immobile au pas 11 en (111,0 ; 12,2) ; six mètres posé 10,7 s après la sortie
  - S27 : but au pas 4 ; le ballon s'immobilise dans le filet 9 pas plus tard, en (107,00 ; 3,33) ; le gardien le ramasse 1,7 s après le but ; renvoi de 53,9 m parti à 25,0 m/s ; B10 le prend 5,7 s après le but (ballon à 6,6 m/s) et il est posé au centre 5,7 s après le but
  - S27 : A10, parti de (97 ; 0) à l'allure 0,6, repasse la ligne médiane 11,0 s après le but ; coup d'envoi joué 11,0 s après le but, au pas 114 (avant : pas 54). **Mesuré sur le moteur le 2026-12-11 : 11,5 s après le but, au pas 119 ; c'est la valeur juste.** Les 11,0 s viennent d'un calcul qui faisait franchir la médiane à A10 en courant tout droit, alors qu'il va se poser en (52,5 ; 9,15) : explication sous R95, point 4
  - S27, l'autre option (pas de renvoi : B10 va chercher le ballon dans le filet et le porte au centre) : ramassé 9,0 s après le but, posé au centre 23,3 s après
  - Engagement : un joueur moyen (vitesse 50) qui part de la surface adverse (100 m de sa ligne) repasse la médiane en 11,8 s à l'allure 0,6 ; le plus lent (vitesse 20), parti de la ligne de but adverse, en 15,5 s

**À lire avant le tableau et la mise en place ci-dessous : ils n'ont pas été récrits.** Depuis R12, R52 et R91 à R95, les nombres qu'ils donnent pour les situations de cette liste sont dépassés ; c'est cette section qui fait foi. **Les nombres d'ici sont des estimations faites à la main : provisoires.** Le programme `python3 specs/moteur-de-match/calculs/ballon.py` les calcule pas par pas et affiche à la fin le bloc « VALEURS À REPORTER » : c'est lui qui fait foi, et cette section est à corriger d'après lui avant que le code soit jugé. Je n'avais aucun outil pour le lancer.

| Situation | Ce qui change | Avant | Après (estimation) |
|---|---|---|---|
| S02 `ballon-au-sol` | Distance et pas de l'arrêt ; durée de la situation à porter de 100 à 120 pas | Arrêt à 48 m, en (53 ; 0), au pas 80 | Arrêt vers 36 m, en (41 ; 0), vers le pas 93 |
| S03 `ballon-lobe` (a) | Seulement le roulement après les deux rebonds ; les hauteurs ne changent pas ; durée à porter de 80 à 120 pas. Le contrôle « 45,20 » de `calculs/course.py` décrit l'ancienne règle | Arrêt à 45,20 m | Arrêt vers 48,4 m, vers le pas 85 |
| S11 `passe-libre` | Vitesse de départ et durée de la passe ; les notes de décision ne changent pas | Départ 13,75 m/s, arrivée après 1,17 s à 12 m/s | Départ 13,6 m/s, arrivée après 1,3 s à 9 m/s |
| S22 `interception` | Vitesse de départ, point d'accès de B6, vitesse du ballon au contact, chance du contrôle. **À confirmer par le programme : B6, en (62 ; 2), a-t-il encore un point d'accès ?** Si non, proposition pour `design-tactique` : le poster en (64 ; 2) ou (66 ; 2), que le programme chiffre aussi | Départ 14,28 m/s ; coupe vers u = 61,3 ; ballon à 13 m/s ; chance 0,70 | Départ 15,3 m/s ; point d'accès et chance : lire le programme (chance 0,70 tant que le ballon est sous 14 m/s) |
| S23 `controle-rate` | Vitesse du ballon au contact, donc chance du contrôle et fourchette des ratés | 24,45 m/s ; chance 0,63 ; 3 à 12 ratés sur 20, 60 à 88 sur 200 | 21,3 m/s ; ~~chance 0,69 ; fourchettes : lire le programme (environ 2 à 11 sur 20)~~ ; tâche 2.2g : chance de rater 0,0354, raté imposé |
| S24 `touche` | Pas de la sortie ; le ballon roule jusqu'à la limite ; B6 sort le chercher et le rapporte ; pas de la remise | Sortie au pas 7 ; ballon figé en (50 ; 34) ; remise au pas 57 | Sortie au pas 8, à 11,7 m/s ; ballon arrêté en (50 ; 40) vers le pas 14 ; remise vers le pas 95 à 100 |
| S25 `six-metres` | Le tir à côté continue, bute contre la limite et tombe ; le gardien va le chercher et le porte au six mètres. Variante : la passe roule jusqu'à la limite | Ballon posé d'un coup en (99,5 ; 0) ; six mètres 5 s après la sortie | Ballon au sol vers (111 ; 8,3) ; six mètres 9 à 10 s après la sortie |
| S26 `hors-jeu` | Vitesse de la passe (25 m) ; le ballon reste au point du contact ; B4 vient le prendre et le porte au lieu du coup franc. L'issue ne change pas | Ballon posé d'un coup en (80 ; 0) | À lire dans le journal du moteur |
| S27 `but-engagement` | Le ballon finit dans le filet ; le gardien le renvoie au centre ; le coup d'envoi attend que A10 soit revenu dans son camp | But au pas 4 ; ballon posé d'un coup au centre ; coup d'envoi au pas 54 | But au pas 4 ; ballon au fond du filet en (107 ; 3,33) au pas 5 ; ramassé par B1 vers le pas 25 ; au centre vers le pas 65 ; coup d'envoi vers le pas 120 (A10 met 11,7 s à repasser la médiane). Mesuré le 2026-12-11 : coup d'envoi 11,5 s après le but |
| Exemple 1, étapes 9 à 11 | Vitesse de départ, durée, vitesse à l'arrivée. Les notes, le choix, l'écart de 0,59 m et le contrôle réussi (0,95) ne changent pas | Départ 13,96 m/s ; 17 m en 1,31 s, 14 pas ; arrivée à 12 m/s | Départ 14,3 m/s ; 17 m en 1,5 s, 15 pas ; arrivée à 9 m/s |

**Ne changent pas** : S16, S17, S42 et l'exemple 2 (le vol d'un tir jusqu'à la ligne de but, R54, n'est pas touché ; seul ce que fait le ballon après la ligne change, sans effet sur `franchit`, `vise_but`, la portée du gardien ni l'issue) ; S01, S10, S12, S13, S15, S18 à S20 et S41 (relues : course, placement ou choix du porteur, sans ballon qui roule). **Non relues une à une** : S04 à S09, S29 à S34, S36 à S40 ; elles portent sur le placement et les duels, mais toute situation où une passe au sol part voit sa vitesse et sa durée changer.

**À relire dans le journal une fois le code écrit**, sans valeur attendue nouvelle ici : S14 et S28 (vitesse des passes), S21 et S35 (roulement après un dégagement ou une tête), et tout match complet. **Toutes les empreintes changent**, celle de S02 et celle de tout match.

**Ce que le programme ne rejoue pas** : la course de B6 avant la sortie dans S24 (sa position au pas du ballon mort est reprise de l'ancien journal : les pas de remise sont justes à deux pas près) ; la course d'interception de S22 (seul le premier point d'accès est cherché) ; le placement du gardien pendant le tir dans S25 et S27. Sur ces trois points, le journal du moteur fera foi.

### Mise en place détaillée des situations

Ajoutée à la reprise (réponse à P12). Les calculs sont faits à la main, avec les valeurs de départ ; la Qualité les refera à la machine. **Depuis le 2026-12-11, les nombres de S02, S03, S11, S22 à S27 et de l'exemple 1 sont dépassés : voir « Ballon naturel : situations revues », juste au-dessus.**

**Conventions communes.**
- **Terrain.** Le terrain entier, 105 × 68, sauf S01 et S02. La première version annonçait des terrains réduits pour S09 et S11 : R18, R20, R21 et R26 sont écrites pour le terrain entier, et les photos d'une tactique aussi ; un terrain réduit obligerait à inventer leur adaptation.
- **Coordonnées.** (u ; v) dans le repère de l'équipe A, qui a le `sens` +1 (Notations). Les joueurs de B sont donnés dans ce même repère. A7 désigne le joueur de l'équipe A qui porte le numéro 7 et occupe l'emplacement 7.
- **Effectif.** Seuls les joueurs nommés sont sur le terrain. Attributs à 50, taille 180, tactique `base-442`, sauf écart écrit. Dans toute situation à effectif réduit, le curseur `rayon_liberte` des joueurs présents est au cran 1, pour qu'aucun démarquage (R27) ne déplace la mise en place ; S09 fait exception.
- **« Figé »** : le joueur ne décide rien, ne bouge pas et ne tente aucun geste, pas même un contrôle. Il compte dans les calculs des autres : pression, lignes de passe, hors-jeu, tir contré. Un porteur figé garde le ballon.
- **« Posté en P »** : sa position de photo (le résultat de R21) est remplacée par le point P, où il se trouve au pas 0. Toutes les autres règles s'appliquent à lui.
- **« Forcé »** : son premier geste est imposé au pas 0, sans attendre `controle.delai`. « Sans erreur » : les tirages d'exécution de ce geste valent 0. « Tirages imposés » : la situation donne z1 et z2.
- **« Déplacé par la situation »** : sa position est imposée à chaque pas ; il ne décide rien et garde le ballon s'il l'a.
- **« Cible imposée »** (ajoutée le 2026-12-11, d'après le code de la tâche 1.4c1, accepté par le CTO) : seul le déplacement du joueur est imposé (sa cible et son allure, motif `impose`). Pour tout le reste il est libre : s'il porte le ballon, il choisit son geste comme tout porteur (règles de la décision du porteur) ; la situation ne lui en impose aucun, sauf s'il est aussi dit « forcé ». Cette règle ne concerne que les situations : en match, aucun joueur n'a de cible imposée.
- **Porteur.** Le joueur dit « porteur » tient le ballon au pas 0 ; son équipe est en possession.
- **Durée et graines.** La durée est en pas. La graine est 1, sauf « vingt graines » : 1 à 20.
- **Fin d'une situation.** Au dernier pas de sa durée, une situation se ferme comme une période (R66) : les passes, centres, dégagements et tirs en cours reçoivent l'issue `sans_suite`, une conduite en cours se termine et écrit sa ligne `conduite` (c'est elle qu'on lit en S15, S18 et S20), puis viennent `ballon_mort` (issue `fin_de_periode`) et `fin_de_periode` ; si le ballon est déjà mort à ce pas, seule `fin_de_periode` est écrite.
- **Sans bruit.** « Sans bruit de décision » : `qualite_decision` et `sang_froid` du porteur à 100, ce qui annule le bruit de R48.
- **Valeurs utiles.** À 50 d'attribut : vitesse maximale 7 m/s, accélération 4 m/s² (5 au démarrage, 3 à pleine vitesse : R8), freinage 6 m/s², réaction 0,3 s, portée de vue 40 m, six partenaires vus. V(P) = 0,3 × (1 − d / 100)², d étant la distance au centre du but adverse.

Tout ce vocabulaire est demandé à la Technique (demande 4).

**S01 `course`.** **[revue le 2026-12-10, R8 récrite]** Terrain de 40 × 30 : u de 0 à 40, v de −15 à +15. A7 seul, en (5 ; 0), à l'arrêt ; cible imposée (35 ; 0), allure 1 ; pas de ballon ; motif `impose`. Durée 80.

*D'où viennent les nombres.* Ils ne viennent plus de la formule continue, qui avait donné « 6,1 m » et « 60 à 62 pas » là où le moteur a mesuré 6,82 m et un arrêt au pas 69. Ils sont calculés pas par pas de 0,1 s, dans l'ordre des opérations du moteur, par `specs/moteur-de-match/calculs/course.py`. Commande, depuis la racine du dépôt : `python3 specs/moteur-de-match/calculs/course.py`. Elle affiche les tableaux ci-dessous, puis une ligne CONFORME ou ÉCART pour chaque nombre de cette section, de S03, de S10 et de S32, et finit par « RÉSULTAT : aucun écart ».

**Avertissement, à lever par la Qualité avant que la Technique code.** Le concepteur technique n'avait aucun outil pour exécuter un programme dans sa séance : **le programme est écrit, il n'a pas encore été lancé**, et les nombres « après » ci-dessous ont été calculés à la main en suivant ses lignes. Ils sont provisoires jusqu'à son premier lancement. S'il affiche un écart, c'est lui qui fait foi et la ligne d'ici qui se corrige. Les nombres « avant » de l'accélération sont exacts (0,4 m/s de plus par pas) ; ceux du freinage « avant » sont les mesures de la Qualité sur le moteur.

Accélération (attributs à 50 : vitesse maximale 7 m/s, accélération 4 m/s²). Distance comptée depuis le départ.

| Pas | AVANT : vitesse (m/s) | AVANT : distance (m) | APRÈS : vitesse (m/s) | APRÈS : distance (m) |
|---|---|---|---|---|
| 1 | 0,400 | 0,040 | 0,500 | 0,050 |
| 2 | 0,800 | 0,120 | 0,986 | 0,149 |
| 3 | 1,200 | 0,240 | 1,458 | 0,294 |
| 4 | 1,600 | 0,400 | 1,916 | 0,486 |
| 5 | 2,000 | 0,600 | 2,361 | 0,722 |
| 6 | 2,400 | 0,840 | 2,794 | 1,001 |
| 7 | 2,800 | 1,120 | 3,214 | 1,323 |
| 8 | 3,200 | 1,440 | 3,622 | 1,685 |
| 9 | 3,600 | 1,800 | 4,019 | 2,087 |
| 10 | 4,000 | 2,200 | 4,404 | 2,527 |
| 11 | 4,400 | 2,640 | 4,778 | 3,005 |
| 12 | 4,800 | 3,120 | 5,141 | 3,519 |
| 13 | 5,200 | 3,640 | 5,495 | 4,069 |
| 14 | 5,600 | 4,200 | 5,838 | 4,652 |
| 15 | 6,000 | 4,800 | 6,171 | 5,269 |
| 16 | 6,400 | 5,440 | 6,494 | 5,919 |
| 17 | 6,800 | 6,120 | 6,809 | 6,600 |
| 18 | 7,000 | 6,820 | 7,000 | 7,300 |

Ce qu'on y lit : le premier pas gagne 0,5 m/s au lieu de 0,4 ; après une seconde le joueur va à 4,4 m/s au lieu de 4,0 ; les 7 m/s sont atteints au même pas 18, avec 48 cm d'avance. L'écart reste mesuré, comme Raphaël l'a demandé.

Freinage et arrêt, APRÈS (du pas 19 au pas 45, le joueur court à 7 m/s) :

| Pas | Vitesse (m/s) | Distance (m) | Reste à la cible (m) |
|---|---|---|---|
| 45 | 7,000 | 26,20 | 3,80 |
| 46 | 6,500 | 26,85 | 3,15 |
| 47 | 5,900 | 27,44 | 2,56 |
| 48 | 5,300 | 27,97 | 2,03 |
| 49 | 4,700 | 28,44 | 1,56 |
| 50 | 4,100 | 28,85 | 1,15 |
| 51 | 3,500 | 29,20 | 0,80 |
| 52 | 2,900 | 29,49 | 0,51 |
| 53 | 2,300 | 29,72 | 0,28 |
| 54 | 1,700 | 29,89 | 0,11 |
| 55 | 1,100 | 30,00 | 0,00 |
| 56 et suivants | 0,000 | 30,00 | 0,00 |

Ce qu'on y lit : il freine sur 3,8 m au lieu de 6 ; sa vitesse tombe de 1,1 m/s à zéro d'un coup, c'est l'arrêt net ; **il est posé sur sa cible au pas 55, sa vitesse est nulle au pas 56, il ne la dépasse pas et n'en repart pas.** AVANT (mesuré) : dépassement de 34 cm au pas 60, retour 6 cm en deçà, immobile au pas 69.

- Variante `vitesse` 90 (8,6 m/s) : 8,6 m/s au pas 22, après 10,80 m ; freinage à partir du pas 38 (8,4 m/s) ; 1,8 puis 1,2 m/s aux pas 49 et 50 ; un petit pas final de 5,8 cm au pas 51 (0,584 m/s), où il est posé ; vitesse nulle au pas 52. Aucun dépassement. Quatre pas plus tôt que la situation de base.
- Variante cible (45 ; 0), hors du terrain : il arrive lancé sur la ligne et y est arrêté, en (40 ; 0), au pas 58 (R9) ; il y reste.
- Départ lancé (contrôle du programme, pas une situation du moteur à ce jour) : A7 en (5 ; 0) à 7 m/s vers une cible à 12 m. Il garde 7 m/s jusqu'au pas 11, freine à partir du pas 12 (6,909 m/s), est posé au pas 22 (dernière vitesse 0,909 m/s), vitesse nulle au pas 23. Aucun dépassement.
- Cible trop proche (cas limite de R8, contrôle du programme) : à 7 m/s vers une cible à 3 m, il dépasse de 0,74 m (maximum au pas 11), revient et se pose au pas 18.

*Plausibilité, sans repère du football réel dans le dépôt.* Avec les attributs à 50, le joueur atteint sa vitesse maximale en 1,8 s et 7,3 m, et court 30 m départ arrêté en 5,5 s arrêt compris. **À vérifier par la Recherche football**, sans que cela bloque la Technique : (1) le temps et la distance qu'il faut à un footballeur pour atteindre sa vitesse maximale (mon doute : 1,8 s et 7 m paraissent courts ; cela tient aux valeurs `deplacement.acceleration_*`, que cette retouche ne change pas) ; (2) le rapport entre la décélération et l'accélération d'un joueur (ici 1,5) ; (3) la vitesse en dessous de laquelle un joueur s'arrête en un appui (ici 1,2 m/s, l'allure d'un marcheur).

**S02 `ballon-au-sol`.** Terrain de 60 × 30. Aucun joueur. Ballon libre en (5 ; 0), lancé vers les u croissants à 12 m/s. Durée 100. Calcul (R12) : la vitesse perd 0,15 m/s par pas, donc 80 pas ; distance = 12² / (2 × 1,5) = 48 m. Le ballon s'arrête en (53 ; 0) au pas 80.

**S03 `ballon-lobe`.** A7 en (30 ; 0), forcé puis figé : passe lobée sans erreur vers le point (60 ; 0). Durée 80.
- (a) A8 figé en (45 ; 0). Calcul (R13, R14) : vol de 30 / 15 = 2 s ; vitesse verticale de départ 9,81 m/s ; sommet 9,81² / (2 × 9,81) = 4,9 m, en (45 ; 0). Première retombée en (60 ; 0) : vitesse horizontale 15 × 0,6 = 9 m/s, verticale 4,905 m/s, vol de 1 s, sommet 1,23 m, retombée en (69 ; 0). Deuxième : 5,4 m/s, 2,45 m/s, vol de 0,5 s, sommet 0,31 m, retombée en (71,7 ; 0). Troisième retombée : il roule à 5,4 × 0,6 = 3,24 m/s et s'arrête après 3,24² / 3 = 3,5 m, en (75,2 ; 0). **Sommets lus sur les trames (précision du 2026-12-10).** Les hauteurs ci-dessus sont celles de la trajectoire ; la visionneuse et le journal ne montrent qu'une hauteur par pas. Le premier sommet tombe sur une trame (pas 10 : 4,905 m, affiché 4,91) ; celui du premier rebond aussi (pas 25 : 1,226 m, affiché 1,23) ; celui du second rebond tombe entre les pas 32 et 33, où la trame porte 0,294 m (affiché 0,29) et non 0,31. C'est donc 0,29 qu'un test ou Raphaël doit lire ; ce n'est pas un écart du moteur. Ces trois hauteurs et l'arrêt à 45,2 m du départ sont contrôlés par `specs/moteur-de-match/calculs/course.py` (voir S01, avec son avertissement ; le moteur, lui, a déjà mesuré 4,91, 1,23 et 0,29).
- (b) A8 posté en (45 ; 0), non visé ; A10 posté en (60 ; 0), visé. Le ballon passe à 4,9 m au-dessus de A8 : plus haut que `ballon.hauteur_tete`, il ne peut pas le jouer (R15). À 1 m de A10, soit 0,067 s avant la chute, le ballon est à 0,63 m du sol : A10 tente le contrôle (R58). Réussite (R59) : ~~0,95 − 0,02 × (15 − 14) − 0,10 (ballon à plus de 0,2 m) = 0,83.~~ **Tâche 2.2g : chance de rater 0,005 × 5 × 1,25 = 0,03125, soit 0,96875 de réussir ; mesuré : ballon à 15,00 m/s, à 0,63 m, `chance_rate` 0,0313, `cause` `hauteur`.**

**S04 `photos`.** Les onze joueurs de A, posés sur leur photo ; équipe B absente ; possession imposée : A est « sans ballon ». Ballon déplacé par la situation : en (39,375 ; 0) pendant 50 pas, glissé en 100 pas vers (65,625 ; 0), immobile 50 pas, glissé en 100 pas vers (65,625 ; 13,6), immobile 50 pas. Durée 350. À voir sur un joueur (R21, tactique `base-442`) : A7 est en (37 ; 7), puis en (52,75 ; 7), puis en (52,75 ; 13,8), et glisse en ligne droite de l'un à l'autre.

**S05 `bloc-hauteur`.** Les onze joueurs de A, sans ballon ; B7 porteur figé en (52,5 ; 0). Durée 100. Calcul (R21, ballon au centre : tu = 0,5) : sans consigne, les défenseurs centraux sont à u = 29,88, les latéraux à 32,88, les milieux à 44,88, les attaquants à 57,88. `bloc.hauteur` cran 1 : tous à −10 m ; cran 5 : tous à +10 m ; écart de 20 m. `bloc.hauteur_ligne` cran 1 contre cran 5 : les quatre défenseurs seuls, −6 m et +6 m, écart de 12 m. Une fois l'étape 2 construite, S05, S06 et S36 se jouent avec `effort_pressing` au cran 1 pour tous les joueurs de A (rayon de sortie de 4 m) : sinon R75 ferait sortir un joueur sur le porteur.

**S06 `compacite`.** Comme S05. Calcul (R24) : au cran 3, la distance entre le plus haut et le plus bas vaut 57,88 − 29,88 = 28 m ; cran 1 : 28 × 1,3 = 36,4 m ; cran 5 : 28 × 0,7 = 19,6 m. À l'étape 2, ligne alignée sur le numéro 2 : (57,88 − 32,88) × 1,3 = 32,5 m et × 0,7 = 17,5 m.

**S07 `largeur`.** Les onze joueurs de A, en possession ; A7 porteur figé en (52,5 ; 0), phase `attaque_placee`. Durée 100. Calcul (R25) : les plus excentrés sont les arrières latéraux, à v = +28 et −28, écart 56 m ; cran 1 : 56 × 0,8 = 44,8 m ; cran 5 : 56 × 1,2 = 67,2 m.

**S08 `hors-jeu-placement`.** Les onze joueurs de A, en possession ; A7 porteur figé en (52,5 ; 0). B1 gardien provisoire ; B2, B3, B4, B5 déplacés par la situation, alignés en v = 18, 6, −6, −18, de u = 80 à u = 60 à 2 m/s, puis immobiles. Durée 150. Calcul (R26) : les attaquants A10 et A11 visent u = 65 + 0,7 × 13,125 = 74,19 tant que la ligne B est à u = 74,19 ou plus *(corrigé le 2026-12-10 : l'exemple écrivait 7,875 et 70,51 ; R21 donne 13,125, recalculé par la Qualité et retrouvé par le moteur)* ; ensuite ils visent le u de la ligne − 0,5 ; à la fin, 59,5. Curseur `rayon_liberte` au cran 1 pour tous les joueurs de A, pour que R27 ne s'ajoute pas.

**S09 `demarquage`.** A7 porteur figé en (50 ; 0) ; A10 posté en (65 ; 0) ; B4 figé en (57,5 ; 0). Variantes `rayon_liberte` de A10, rôle `attaque_placee` : cran 1 et cran 5. Durée 50. Calcul (R27). Cran 1 : r = 0, il reste. Cran 5 : r = 8 m ; ouverture de P0 : 0 (B4 est sur la ligne) ; candidat 0, en (73 ; 0) : 0 ; candidat 1, en (70,66 ; 5,66) : 1,98 ; candidat 2, en (65 ; 8) : 7,5 × 8 / 17 = 3,53, plafonné à 3 ; candidats 3, 5 et 6 : 3 aussi ; candidat 4, en (57 ; 0) : 0,5 ; candidat 7 : 1,98. Le gain est de 3, au moins `placement.gain_min_demarquage` ; le premier dans l'ordre des angles est le candidat 2 : A10 va en (65 ; 8).

**S10 `replacement`.** B7 porteur figé en (52,5 ; 0) ; A6 seul joueur de A, posté en (40 ; 0) mais placé au pas 0 en (40 ; 12), à l'arrêt. Variantes `rigueur_replacement` de A6, rôle `defense` : cran 1 et cran 5. Durée 80. **[revue le 2026-12-10, R8 récrite]** Calcul pas par pas (R28, R8 ; programme et avertissement de S01). Cran 1 : allure 0,7 − 0,3 = 0,4, soit 2,8 m/s, atteints au pas 7 ; il freine à partir du pas 44 (2,496 m/s, puis 1,896 et 1,296) et il est posé sur sa position au pas 47, par un dernier pas à 0,696 m/s. Cran 5 : allure 1 ; il atteint 7 m/s au pas 18, les garde un pas, freine à partir du pas 20 (6,636 m/s) et il est posé au pas 30. Écart entre les deux variantes : 17 pas. Aucun dépassement dans les deux cas. A6 est à plus de 12 m du porteur : il n'est jamais défenseur désigné (R75).

**S11 `passe-libre`.** A7 porteur en (60 ; 0) ; A10 posté en (75 ; 0). Durée 40. Calcul des notes de A7 (R36, R37, R44, R45). Passe au sol vers A10 : d = 15, p = 0,95 − 0,09 = 0,86 ; V = 0,3 × 0,70² = 0,147 ; Vadv = 0,3 × 0,25² = 0,0188 ; note = 0,147 × 0,86 − 0,14 × 0,0188 = **0,1238**. Conduite vers le but : V(65 ; 0) = 0,108, p = 0,95 (plafond), Vadv(60 ; 0) = 0,048 ; note = 0,1026 − 0,0024 = **0,1002**. Conduites de côté : 0,0948. Temporisation : 0,0838. Tir : hors de portée (45 m). L'écart de 0,0236 dépasse deux fois le bruit maximal (0,005) : A7 passe sur toute graine. Exécution : départ à racine(144 + 45) = 13,75 m/s, arrivée après 1,17 s. Contrôle : p = 0,95.

**S12 `ligne-fermee`.** (**Tâche 2.2f : B4 recalé en (66,78 ; −6,90)**, f lue au temps : retard 0,287 s, f vers A11 = 0,0448, p = 0,8123, note **0,1084** ; écart entre les passes 0,0035 ; à 10 de qualité de décision, chance vers A11 0,32 ; sortie de `calculs/passeur_ligne.py`, section 2 ; voir sous R38. Le calcul ci-dessous est celui d'avant, avec B4 en (65,72 ; −8,23).) A7 porteur en (60 ; 0), curseur `conduite` au cran 1 (rôle `attaque_placee`) ; A10 posté en (75 ; 12) ; A11 posté en (75 ; −12) ; B4 figé en (66,78 ; −6,90). Variantes `qualite_decision` de A7 : 10 et 90. Vingt graines, durée 10 : on lit la première ligne `passe`. Calcul. Vers A10 : d = 19,21, p = 0,95 − 0,1153 = 0,8347 ; V = 0,1375 ; Vadv = 0,0174 ; note = **0,1119**. Vers A11 : B4 est à 2,85 m de la ligne, f = 1 − 2,85 / 3 = 0,05, p = 0,8097 ; note = **0,1080**. Conduite vers le but : 0,1002 − 0,01 = 0,0902 ; de côté : 0,0848 ; temporisation : 0,0838. Écart entre les deux passes : 0,0038. À 90, le bruit d'une note vaut au plus 0,001, donc l'écart de bruit au plus 0,002 : toujours A10. À 10, le bruit vaut au plus 0,009 par note : la passe va à A11 quand l'écart de bruit dépasse 0,0038, soit avec une chance de (0,018 − 0,0038)² / (2 × 0,018²) = 0,31, environ 6 graines sur 20. La moins bonne note possible de A10 (0,1029) reste au-dessus de la meilleure possible de la conduite (0,0992) : c'est toujours une passe.

**S13 `risque-passe`.** (**Tâche 2.2f : B4 recalé en (45,5 ; 1,01)**, f lue au temps : retard 0,172 s, f = 0,4270, p = 0,6465 ; notes cran 1 **0,0095**, cran 5 **0,0330** ; sortie de `calculs/passeur_ligne.py`, section 3 ; voir sous R38. B4, plus près de l'axe, gêne aussi la conduite vers le but (R44) : à 2,70 m de son segment, fD = 0,326, p = 0,804, note **0,0023** au lieu de 0,0114 (calcul à la main de la tâche de code, retrouvé par le moteur), toujours sous la temporisation. Le calcul ci-dessous est celui d'avant, avec B4 en (45,5 ; 1,8) ; les choix ne changent pas.) A7 porteur en (38 ; 0), sans bruit de décision, curseur `conduite` au cran 1 ; A10 posté en (53 ; 0) ; B4 figé en (45,5 ; 1,01). Variantes `risque_passe` de A7, rôle `attaque_placee` : cran 1 et cran 5. Durée 20. Calcul. Passe vers A10 : d = 15 ; f = 1 − 1,8 / 3 = 0,4 ; p = 0,95 − 0,09 − 0,20 = 0,66 ; V = 0,3 × 0,48² = 0,0691 ; Vadv = 0,3 × 0,47² = 0,0663. Cran 1, w = 1,5 : 0,0456 − 1,5 × 0,34 × 0,0663 = **0,0118**. Cran 5, w = 0,5 : 0,0456 − 0,5 × 0,34 × 0,0663 = **0,0344**. Temporisation : V(38 ; 0) = 0,3 × 0,33² = 0,0327, p = 0,95, Vadv = 0,3 × 0,62² = 0,1153 ; note = 0,0310 − 0,0058 = **0,0253**. Conduites de côté : 0,0221 ; vers le but : 0,0114. Cran 1 : la temporisation l'emporte. Cran 5 : la passe l'emporte. Avec un partenaire en retrait en (26 ; 0), comme dans la première version, la passe vers lui vaudrait −0,0184 au cran 1 et 0,0016 au cran 5 : jamais choisie.

**S14 `jeu-court-jeu-long`.** Scénario `base`, onze contre onze ; ballon mort au pas 0, six mètres pour A (ballon en (5,5 ; 0)). Variantes `relance.type` de A : `courte` et `longue`. Durée 600. Calcul de la première passe seulement, celle du gardien provisoire A1 (R71 : niveau 50, six partenaires vus, R39 lu avec `relance.type`). Photo `avec_ballon` de la zone (1, 3) : défenseurs centraux en (9,63 ; ±10), milieux axiaux en (26,63 ; ±8), arrières latéraux en (19,63 ; ±28). Les attaquants de B sont en (23,5 ; ±6) : ils ferment la ligne au sol vers les milieux axiaux (f = 0,75). Notes, bonus de longueur compris : vers un central (10,8 m), −0,0120 avec `courte`, −0,0304 avec `longue` ; vers un latéral (31,4 m), au sol, −0,0385 avec `courte`, −0,0157 avec `longue` ; vers un axial, au sol −0,08, lobée −0,05. `courte` : le central. ~~`longue` : le latéral, au sol. Écarts supérieurs à deux fois le bruit (0,005).~~ **[revue le 2026-12-11]** Pour `longue`, le calcul ci-dessus est faux sur un point : il compte fermée la ligne vers les milieux axiaux, alors que pendant l'arrêt de jeu un milieu axial se démarque (R27 joue en `phase_arretee`) et que sa ligne s'ouvre. Les notes « vers un axial » (−0,08 et −0,05) ne valent donc plus, et l'écart avec le latéral n'est plus supérieur au bruit. Ce qui est attendu, décidé par Raphaël le 2026-12-11 (`memoire/questions-tranchees.md`) : avec `longue`, le gardien vise **l'arrière latéral ou le milieu axial démarqué, environ une fois sur deux chacun, jamais un défenseur central**, et la passe fait plus de 20 m. Mesuré sur le moteur, 200 graines : 94 fois le latéral, 106 fois l'axial, 0 fois un central. Sur une seule graine, l'un ou l'autre est juste. Les notes de la variante `longue` ne sont pas recalculées ici (à faire par programme) ; `courte` ne change pas. Vérification : `./simu situation S14 --graine 1`, variante `longue` : la première ligne `passe` vise un latéral ou un milieu axial, jamais le 4 ni le 5 (numéros des centraux à lire dans la tactique).

**S15 `vision`.** A7 porteur en (50 ; 0) ; A8 posté en (50 ; 10) ; A10 posté en (85 ; 0). Variantes `vision` de A7 : 10 et 90. Durée 20. Calcul. À 90 (portée 60 m) : passe au sol vers A10, d = 35, p = 0,74, V = 0,192 ; note = **0,1403** ; conduite vers le but : 0,0675 : il passe à A10. À 10 (portée 15 + 5 = 20 m, deux partenaires vus) : A10 n'est pas vu ; passe vers A8 : 0,0440 ; conduite vers le but : **0,0675** : il conduit. En 20 pas il avance d'environ 6 m : A10 reste à plus de 20 m.

**S16 `tir-arret`.** A10 en (89 ; −6), forcé : `TIRER`, point visé selon R42. B1 gardien provisoire, à sa place. Vingt graines, durée 30. Calcul : le gardien est à 2 m du centre du but vers le ballon, en (103,13 ; −0,70) ; le poteau le plus éloigné de lui est celui de droite ; point visé v = +2,66, soit y = −2,66 dans le journal, h = 1,00.

**S17 `tir-contre`.** Comme S16, tir sans erreur, plus B4 figé en (91,64 ; −4,57) : à 3 m du tireur sur la droite qui va de (89 ; −6) à (105 ; 2,66). Durée 30. Calcul (R55) : à 3 m, le ballon est à 0,17 m du sol et passe sur B4 : `contre`.

**S18 `tirs-de-loin`.** A7 porteur en (85 ; 0) ; B1 gardien provisoire. Variantes `dernier_tiers.tirs_de_loin` de A : cran 1 et cran 5. Durée 10 : on lit le premier geste. Calcul (R40, R41). θ = 2 × arctan(3,66 / 20) = 20,74 degrés ; perte d'angle = 0,3 × (1 − 20,74 / 30) = 0,0926. Cran 5 : k = 0,012 ; p = 0,60 − 0,24 − 0,0926 = 0,2674 ; note du tir = 0,2674 − 0,05 × 0,7326 = **0,2308**. Cran 1 : k = 0,028 ; p tombe au plancher 0,05 ; note = 0,05 − 0,0475 = **0,0025**. Conduite vers le but : V(90 ; 0) = 0,2168 ; note = 0,2059 − 0,0003 = **0,2056**. Cran 5 : le tir l'emporte de 0,025, plus de deux fois le bruit. Cran 1 : la conduite.

**S19 `centre`.** A6 porteur en (95 ; 25) ; A9 posté en (90 ; 0), A10 posté en (94 ; 4), A11 posté en (94 ; −4) ; B1 gardien provisoire. Variantes du curseur `centre` de A6, rôle `attaque_placee` : cran 1 et cran 5. Durée 10. Calcul (R43) : Z = (96 ; 0) ; trois partenaires à moins de 8 m de Z, aucun adversaire de champ : p = 0,30 + 0,45 = 0,75 ; V(Z) = 0,3 × 0,91² = 0,2484 ; Vadv(Z) au plancher 0,005 ; note = 0,1863 − 0,0013 = 0,1851, plus le bonus : **0,2151** au cran 5, **0,1551** au cran 1. Passe au sol vers A10 : d = 21,02, p = 0,8239, V = 0,2339 ; note = **0,1918**. Conduite vers le but : 0,1735. Tir : angle de 5,9 degrés, note 0,0025. Cran 5 : le centre. Cran 1 : la passe vers A10.

**S20 `conduite`.** (**Tâche 2.2f : la variante change de choix**, A7 passe en retrait à A4 ; voir sous R38, « Constaté par la tâche de code ».) A7 porteur en (55 ; 0), sans bruit de décision ; A4 posté en (43 ; 0). Durée 30. Calcul. Conduite vers le but : V(60 ; 0) = 0,0908, p = 0,95, Vadv(55 ; 0) = 0,0608 ; note = **0,0832** ; de côté : 0,0783 ; temporisation : 0,0682 ; passe vers A4 : 0,0261. Variante, B4 figé en (56 ; 0) : pression 0,75. Conduite vers le but : p = 1 − 0,6 − 0,225 = 0,175, note −0,0342 ; de côté : fD = 1 − 0,707 / 4 = 0,823, p = 0,281, note **−0,0196** des deux côtés, la droite passe en premier (R49) ; temporisation : −0,0268 ; passe vers A4 : B4 est à 1 m du ballon, donc f = 0,667, p = 0,395, note −0,0419. Une fois l'étape 2 construite, le dribble entre dans le choix et l'emporte dans la variante (0,0074).

**S21 `degagement`.** A4 porteur en (20 ; 0), phase `relance` ; B10 figé en (21,5 ; 0) ; B11 figé en (20 ; 1,5). Vingt graines, durée 40. Calcul : pression = 0,625 + 0,625, plafonnée à 1 ; dégagement évalué, note 0,02 ; temporisation : p au plancher, note −0,18 ; conduites : −0,05 au mieux. Il dégage vers (65 ; 0). Erreur (R51, R53) : E = 2 × 1 × 1 = 2 ; écart type de direction = 10 × 1,5 × 2 = 30 degrés. Variante : B10 seul, figé en (23 ; 0) : pression 0,25, sous 0,5 : pas de dégagement ; temporisation −0,0429, conduite de côté −0,0620 : il temporise.

**S22 `interception`.** A7 en (50 ; 0), forcé : passe au sol sans erreur vers A10, posté en (70 ; 0). B6 posté en (62 ; 2), `anticipation` 90. Vingt graines, durée 40. Calcul (R57). Départ à racine(144 + 60) = 14,28 m/s. Réaction de B6 : 0,06 s. Point (61,5 ; 0) : B6 en est à 2,06 m, course sur 1,06 m en racine(2 × 1,06 / 4) = 0,73 s, temps d'accès 0,79 s ; le ballon y arrive à 0,84 s : c'est un point d'accès. Point (61 ; 0) : temps d'accès 0,85 s, ballon à 0,80 s : trop tard. B6 court vers le premier point d'accès, vers u = 61,3. ~~Contrôle (R59) : ballon à 13 m/s, p = 0,95 − 0,25 = 0,70.~~ **Tâche 2.2g : le malus de 0,25 est retiré ; B6, posé après sa réaction, a une surprise de 0 et une chance de rater voisine de 0,006 (sous R59).**

**S23 `controle-rate`.** A7 en (50 ; 0), forcé : passe au sol sans erreur, vitesse de départ imposée 25 m/s, vers A10 posté en (60 ; 0). B4 figé en (61 ; 0). Vingt graines, durée 40. ~~Calcul (R59) : à 1 m de A10, le ballon roule à racine(625 − 27) = 24,45 m/s ; pression sur A10 : 0,75 ; p = 0,95 − 0,02 × 10,45 − 0,15 × 0,75 = 0,63. Raté sur 37 % des graines. *(Revu le 2026-12-10, reprise avant 1.4c : « environ 7 sur 20 » est remplacé par une fourchette.)* Sur vingt graines, le nombre de ratés attendu est 7,4, avec un écart-type de 2,2 : **entre 3 et 12 ratés sur 20** (environ 98 tirages de vingt graines sur 100 tombent dans cette fourchette ; 3 ou moins arrive 3 fois sur 100). Sur deux cents graines : 74 attendus, écart-type 6,8, soit **entre 60 et 88 sur 200**. Mesuré à la tâche 1.4a : contact au pas 4 ; 3 ratés sur les graines 1 à 20, 78 sur les graines 1 à 200 : dans les deux fourchettes. Remarque du CTO : S03 (b), S22 et S23 lisent sans doute le même premier tirage de chaque graine ; leurs comptes ne sont donc pas trois mesures indépendantes.~~ **Tâche 2.2g (2026-12-13) : la situation impose son raté par `"tirages_du_premier_controle": [0.99, 1]`. Mesuré : contact au pas 4, ballon à 21,33 m/s, pression 0,75, `chance_rate` 0,0354, `cause` `vitesse`, issue `rate` sur toute graine ; le ballon repart à 6,40 m/s, tourné de 30 degrés sur sa gauche ; A10 repart au pas 11 (motif `ballon_libre`) et le reprend au pas 32. Les graines 1 et 2 donnent le même journal : rien d'autre n'y est tiré.**

**S24 `touche`.** A7 en (50 ; 24), forcé : passe au sol sans erreur, 15 m/s, vers le point (50 ; 40), hors du terrain. A8 posté en (45 ; 10) ; B6 posté en (55 ; 20) ; B7 posté en (60 ; 5). Durée 200. Calcul : le ballon sort en (50 ; 34) ; touche pour B ; tireur B6, le plus proche (14,9 m), qui marche à 0,3 × 7 = 2,1 m/s : il arrive après 7 s environ, plus que les 5 s de `remise.delai`. Il passe à B7 (R50). *(Mesuré à la tâche 1.4a, accepté : sortie au pas 7, remise au pas 71, soit 6,4 s. La passe vers B7 vient avec la tâche 1.4c. Ces nombres changent si `remise.allure` change : R50, point 26.)*

**S25 `six-metres`.** A10 en (89 ; 0), forcé : `TIRER`, sans erreur, point visé imposé v = +6, h = 1. B1 gardien provisoire ; B4 posté en (85 ; 10). Durée 200. Le tir franchit la ligne en y = −6 : `non_cadre`, `ballon_mort` (issue `sortie_de_but`), six mètres pour B, ballon en (99,5 ; 0), tiré par B1 vers B4. Variante : B4 en (100 ; 10), forcé : passe au sol sans erreur vers le point (110 ; 12) ; A10 posté en (89 ; 0). Même suite : six mètres pour B, bien que B ait touché le ballon en dernier.

**S26 `hors-jeu`.** A7 en (55 ; 0), forcé : passe au sol sans erreur vers A10, posté en (80 ; 0). B4 posté en (75 ; 8) ; B1 gardien provisoire. Durée 200. Calcul (R62) : l'avant-dernier adversaire est B4, u = 75 ; le ballon est à u = 55 ; A10, à u = 80, dépasse les trois nombres : signalé. B4 n'a pas de point d'accès (R57 : il lui faut 2,2 s pour atteindre le point le plus proche de la trajectoire, en (75 ; 0), où le ballon passe après 1,5 s ; les points suivants sont plus loin de lui). A10 touche le ballon en premier : `hors_jeu`. Coup franc pour B en (80 ; 0), tiré par B4 vers B1.

**S27 `but-engagement`.** A10 en (97 ; 0), forcé : `TIRER`, sans erreur. B1 gardien provisoire, à sa place en (103 ; 0) ; B10 posté en (70 ; 5) ; B11 posté en (70 ; −5) ; A7 posté en (40 ; 0). Durée 200. Calcul : point visé v = +2,66 (égalité, poteau de droite) ; vol de 8,49 m à 23 m/s, 0,37 s ; portée du gardien = 1,2 + 4 × 0,02 = 1,28 m ; écart de 2,66 m : but. Coup d'envoi pour B, tiré par B10 (égalité avec B11, plus petit numéro).

**S28 `gardien-relance`.** A7 en (70 ; 0), forcé : passe au sol sans erreur, 25 m/s, vers le point (103 ; 0), sans partenaire visé. A10 posté en (98 ; 6) ; B1 gardien provisoire en (103 ; 0) ; B4 posté en (85 ; 15). Durée 100. Calcul : A10 n'a pas de point d'accès (il lui faut 1,9 s pour atteindre la trajectoire, le ballon passe devant lui en 1,2 s). Le ballon arrive à 1,2 m du gardien : `controle` (issue `reussi`), `passe` (issue `interceptee`), `possession` (issue `gardien`). Trente pas plus tard, il relance vers B4.

**S29 `cadrage`.** A7 déplacé par la situation, de (60 ; 0) vers le but à 2 m/s, ballon tenu. B4 posté en (66 ; 0), **`tacle` 40** (décision du CTO, 2026-12-11), curseur `agressivite_duel` au cran 1 et consigne `bloc.agressivite_tacles` de B au cran 1. Durée 60. Calcul (R76) : cadrer = 0,25 + V du porteur (0,09 et plus) = 0,34 au moins ; presser = 0,30 − 0,02 × distance, **0,291 au plus** (désignation du pas 16, porteur vu à 0,46 m ; mesuré par le code à la tâche 2.2a2, contrôlé par `defense.py` ; retouche du 2026-12-11, l'ancien « 0,27 au plus » était faux) : il cadre. Tacle (R80) : seuil 0,50 + 0,20 = 0,70 ; chance estimée (R83) : 0,633 au plus, soit une marge de 0,067 sous le seuil : pas de tacle. Avec `tacle` 50, le programme donnait 0,693, à 0,007 du seuil : une marge qui aurait sauté au premier réglage ; dix points de `tacle` en moins retirent 0,6 × 0,10 = 0,06. Variante : B4 posté en (75 ; 0), durée 30 : le porteur reste à plus de 8 m, pas de défenseur désigné.

**S30 `presser-couper`.** Durée 40.
- (a) A7 porteur figé en (55 ; 0) ; B4 posté en (57 ; 0). Variantes `effort_pressing` de B4 : cran 1 et cran 5. Calcul : cadrer = 0,25 + 0,075 = 0,325. Presser au cran 1 : 0,30 − 0,15 − 0,04 = 0,11 : il cadre, et il est déjà au point de cadrage. Presser au cran 5 : 0,30 + 0,15 − 0,04 = 0,41 : il presse, arrive à 1,5 m, estime sa chance à 0,65 au moins (seuil 0,50) et tacle.
- (b) A7 porteur figé en (55 ; 0) ; A10 figé en (80 ; 0) ; B4 posté en (62 ; 3). Calcul : couper = 0,20 + 2 × (0,1688 − 0,075) = 0,3875 ; cadrer = 0,325 ; presser = 0,30 − 0,02 × 7,6 = 0,148. Il coupe : cible (62 ; 0).

**S31 `tacle`.** A7 déplacé par la situation, de (55 ; 0) vers le but à 5 m/s, ballon tenu. B4 posté en (65 ; 0). Vingt graines, durée 40. Calcul : B4 cadre (0,34 contre **0,224 au plus** pour presser : désignation du pas 11, porteur vu à 3,78 m ; retouche du 2026-12-11, à confirmer par `defense.py`), les deux se rejoignent, B4 tacle dès 1,5 m : chance estimée 0,5 + 0,15 + 0,10 × e, entre 0,55 et 0,75, au-dessus du seuil 0,50. Faute (R82) : 0,10. Sinon B4 gagne avec cette même chance. Chance qu'aucune faute n'apparaisse sur vingt graines : 0,9 puissance 20, soit 0,12.

**S32 `agressivite`.** A7 déplacé par la situation, de (55 ; 0) vers le but à 4 m/s, ballon tenu. B6 en (50 ; 0), à l'arrêt, `vitesse` 90. Variantes `bloc.agressivite_tacles` de B : cran 1 et cran 5. Vingt graines, durée 60. Calcul : B6 arrive par derrière, angle de 180 degrés, a = −1 ; chance estimée 0,5 − 0,15 + 0,10 × e, entre 0,35 et 0,45. Cran 5 : seuil 0,30, il tacle ; faute = 0,10 + 0,15 + 0,08 = 0,33. Cran 3 : seuil 0,50, pas de tacle de dos. Cran 1 : seuil 0,70 ; de dos jamais ; une fois passé devant, la chance estimée vaut 0,65 + 0,10 × e, et n'atteint 0,70 que si B6 va au moins 2 m/s plus vite que le porteur, donc à 6 m/s ou plus. **[revue le 2026-12-10, R8 récrite]** La poursuite, calculée pas par pas (programme et avertissement de S01), avec ces hypothèses : B6 est désigné dès le pas 1, cadre pendant toute la poursuite (cible : 2 m devant le porteur, R76) et lit la position du porteur dans l'état du pas précédent. B6 atteint 8,1 m/s au pas 21, puis la vitesse d'approche de R8 le fait ralentir à mesure qu'il se rapproche de son point de cadrage. Il est pour la première fois à 1,5 m ou moins du porteur dans la trame du pas 28 (écart 1,361 m, vitesse 6,290 m/s) : au cran 5, il tacle donc de dos au pas 29, soit après 2,9 s. Il passe devant le porteur au pas 39, à 4,682 m/s, et ne dépasse plus cette vitesse ensuite : au cran 1, la chance estimée plafonne à 0,65 + 0,10 × 0,17 = 0,667, sous le seuil : pas de tacle. L'ancienne justification (« il ne va pas plus vite que le porteur à moins de 2 m de son point de cadrage ») n'est plus vraie telle quelle : avec le freinage plus fort, c'est à moins de 1,5 m.

**S33 `dribble`.** A7 porteur en (55 ; 0), `dribble` 80, curseur `dribble` au cran 5. B4 figé en (56,5 ; 0), `tacle` 30. Vingt graines, durée 20. Calcul (R47) : pression 0,625 ; p = 0,45 + 0,6 × 0,5 = 0,75 ; D = (60,5 ; 0), V = 0,0924 ; note = 0,0693 − 0,0152 + 0,01 = **0,0641** ; conduite de côté −0,0064, temporisation −0,0098, conduite vers le but −0,0286 : il dribble. Duel (R83), sans tirage de faute (R82) : chance du défenseur = 0,5 + 0,6 × (0,3 − 0,8) + 0,15 = 0,35 ; `defenseur_elimine` 65 fois sur 100.

**S34 `faute`.** Comme S32 au cran 5, plus A8 posté en (45 ; 10). Variante : A7 part de (85 ; 0), B6 de (80 ; 0), A8 posté en (75 ; 10) ; B6 rejoint le porteur après 2,9 s environ (même poursuite qu'en S32, revue le 2026-12-10), vers u = 96, dans la surface de B (u de 88,5 à 105, v de −20,16 à +20,16) ; le point le plus proche sur sa limite est (88,5 ; 0).

**S35 `duel-aerien`.** A7 en (40 ; 0), forcé : passe lobée sans erreur vers A10. A10 (`taille` 190) posté en (85 ; 0) ; B4 (`taille` 170) posté en (85,5 ; 0) ; A11 posté en (90 ; 8) ; B5 posté en (80 ; −8). Vingt graines, durée 60. Calcul : vol de 45 / 15 = 3 s, vitesse verticale à la chute 14,7 m/s ; à 1,5 m du point de chute, 0,1 s avant le sol, le ballon est à 1,47 − 0,05 = 1,42 m : hauteur de tête, les deux joueurs à portée : duel. Portées (R85) : A10, 1,90 + 0,30 = 2,20 ; B4, 1,70 + 0,30 = 2,00 ; chance de A10 = 0,5 + 1,5 × 0,20 = 0,80.
- Sans B4 ni B5 : pas de duel ; à 1 m de A10, le ballon est à 0,96 m : contrôle du pied.
- Gardien seul : A7 en (57,5 ; 0), passe lobée sans erreur vers le point (102,5 ; 0) ; B1 gardien provisoire en (103 ; 0) ; personne d'autre. À 1,2 m du gardien, le ballon est à 0,68 m : il le prend (R70).
- Gardien, A10 et B4 : les mêmes, plus A10 posté en (100 ; 1), visé, et B4 posté en (100 ; −1). Ils courent au point de chute, freinent, s'y posent et y attendent (R57, précision du 2026-12-11) ; à 1,5 m de lui, en (101 ; 0), le ballon est à 1,42 m et le gardien à 2 m : le duel a lieu. Avec la variante proposée le 2026-12-11 (en attente de Raphaël), rien ne change dans S35 : chacun estime arriver avant le ballon (0,92 s de course pour 2,70 s de vol restant), donc freine.
- Passe de 30 m, comme dans la première version : à 1,5 m du point de chute, le ballon est à 0,98 − 0,05 = 0,93 m, sous `ballon.hauteur_pied` : pas de duel.

**S36 `ligne-alignee`.** Comme S05, toutes les consignes au cran 3, `effort_pressing` au cran 1. Calcul (R77) : le meneur est le numéro 2, à u = 32,875 ; les numéros 3, 4 et 5 visent le même u.

**S37 `marquage`.** B8 porteur figé en (70 ; 20). A7 posté en (40 ; 0) ; B10 figé en (37 ; 4), à 5 m de lui. Variantes `serrage_marquage` de A7 : cran 1 et cran 5. Durée 40. Calcul (R78) : M est à 2 m de B10 vers le centre du but de A : (35,01 ; 3,79). Cran 1 : k = 0, il reste. Cran 5 : k = 0,6, cible = (40 − 0,6 × 4,99 ; 0,6 × 3,79) = (37,01 ; 2,27).

**S38 `couverture`.** B9 porteur figé en (45 ; 0). A7 posté en (40 ; 0) ; A8 posté en (40 ; −10). Durée 40. Calcul : seul A7 a le porteur dans son rayon de 8 m ; il cadre (0,34 contre 0,20) et vise (43 ; 0). A8 couvre : (40 ; −10) + 0,5 × (0 ; 10) = (40 ; −5).

**S39 `reglage-non-lu`.** Scénario `base`, match complet : aucune coordonnée à donner.

**S40 `temporisation`.** A7 porteur en (55 ; 0), aucun partenaire. B3 figé en (60 ; 0), B4 figé en (58,54 ; 3,54), B5 figé en (58,54 ; −3,54). Durée 30. Calcul : les trois adversaires sont à 5 m, pression 0. Chaque conduite a son point d'arrivée occupé : fD = 1, p = 0,4 ; vers le but : 0,0363 − 0,0365 = −0,0002 ; de côté : −0,0022. Temporisation : 0,075 × 0,95 − 0,05 × 0,0608 = **0,0682**. Il temporise.

**S41 `exemple-1`.** A7 porteur en (50 ; 0) ; A10 posté en (65 ; 8) ; A6 posté en (55 ; 18) ; B6 figé en (52,4 ; −1,8). Vingt graines, durée 10. Calcul : celui de l'exemple 1.

**S42 `exemple-2`.** A10 en (89 ; 0), forcé : `TIRER`, tirages imposés. B1 gardien provisoire en (103 ; 0). Durée 30. Variantes : tirages (0 ; 0), (+0,5 ; +1,0), (+0,5 ; +1,7). Calcul : celui de l'exemple 2. Variante sous pression : B4 figé en (87 ; 0), derrière le tireur, pression 0,5, donc E = 1,5 ; tirages (+0,5 ; +1,0) : erreur de direction +3 degrés, angle 6,44 degrés à droite de l'axe, v = 16 × tan(6,44°) = 1,81 ; élévation 3,53 + 4,5 = 8,03 degrés, h = 16,10 × tan(8,03°) = 2,27.

### Étape 2 : situations forcées et situations revues (2026-12-11, tâche 2.0a)

Par `design-technique`. **Le programme `python3 specs/moteur-de-match/calculs/defense.py` recalcule tout ce qui suit pas par pas, avec les valeurs lues dans `jeu/donnees/reglages/agents.json`. Il a été lancé par le CEO le 2026-12-11 : « RÉSULTAT : aucun écart »** (je n'ai aucun outil pour le faire) : c'est le CEO qui le lance. Il doit finir par « RÉSULTAT : aucun écart », après un bloc « VALEURS À REPORTER » ; ces valeurs-là (marquées « à reporter » ci-dessous) ne pouvaient pas être calculées à la main et sont à recopier ici. Les nombres écrits ci-dessous viennent d'un calcul à la main, pas par pas : provisoires tant que le programme n'a pas tourné ; en cas d'écart, le programme fait foi.

**Valeurs calculées par le programme (lancé par le CEO le 2026-12-11 ; sortie complète dans `calculs/defense-sortie.txt`, dernière ligne « RÉSULTAT : aucun écart »).** Elles font foi sur les nombres provisoires et les « à reporter » de cette section. Recopiées telles quelles :

- S29 telle qu'écrite au lancement (B4 « tacle » 50) : aucun tacle (plus grande chance estimée à portée : 0,693 ; seuil : 0,70). **Retouche du 2026-12-11, après ce lancement : B4 a maintenant `tacle` 40.** Valeur déduite de la ligne ci-contre, à confirmer au prochain lancement : aucun tacle (plus grande chance estimée à portée : 0,633 ; seuil : 0,70). Les deux lignes S29 suivantes ne changent pas : l'attribut `tacle` ne joue pas sur la course de B4.
- S29 : B4 s'approche jusqu'à 0,55 m du porteur (pas 17), puis se tient à 1,78 m de lui dans les trames (pas 60) ; sa cible est à 2 m, il la suit avec un retard (R8, cible qui bouge)
- S29, variante : dans la trame du pas 30, le porteur est encore à 9,00 m de B4 (rayon de sortie : 8,0 m)
- S30 (a), cran 5 : TACLER au pas 6, vu à 1,278 m, défenseur à 2,361 m/s, de face, chance estimée 0,709 (seuil 0,50), chance de faute 0,10 ; premier duel : faute 0,10, ballon_gagne 0,64, defenseur_elimine 0,26 ; sur vingt graines : faute 0 à 5 fois, ballon_gagne 8 à 17, defenseur_elimine 2 à 9 ; aucune faute sur les vingt : 0,12
- S30 (b) : B4 est posé en (62 ; 0) au pas 14
- S31 : TACLER au pas 14, vu à 1,419 m, défenseur à 2,597 m/s, de face, chance estimée 0,590 (seuil 0,50), chance de faute 0,10
- S31, premier duel : faute 0,10, ballon_gagne 0,53, defenseur_elimine 0,37 ; sur vingt graines : faute 0 à 5 fois, ballon_gagne 6 à 15, defenseur_elimine 3 à 12 ; aucune faute sur les vingt : 0,12
- S32, cran 5 : TACLER au pas 30, vu à 1,342 m, défenseur à 6,269 m/s, de dos, chance estimée 0,407 (seuil 0,30), chance de faute 0,33
- S32, cran 5, premier duel : faute 0,33, ballon_gagne 0,27, defenseur_elimine 0,40 ; sur vingt graines : faute 3 à 11 fois, ballon_gagne 2 à 10, defenseur_elimine 4 à 12 ; aucune faute sur les vingt : 0,00
- S32, cran 1 : B6 passe devant le porteur au pas 35, à 5,217 m/s ; une fois devant, sa plus grande vitesse est 5,217 m/s (il lui faudrait 6 m/s pour atteindre le seuil) ; plus grande chance estimée à portée : 0,667
- S32, pour mémoire, cran 3 : TACLER au pas 41, vu à 0,055 m, défenseur à 4,674 m/s, de face, chance estimée 0,667 (seuil 0,50), chance de faute 0,10
- S34 : faute au pas 30 en (67,0 ; 0,0) ; A7, lancé à 4 m/s, freine, revient et est posé sur le lieu 15 pas plus tard ; remise_en_jeu (coup_franc) au pas 80
- S34, variante : faute au pas 30 en (97,0 ; 0,0) ; A7 porte le ballon en (88,5 ; 0), posé 36 pas plus tard ; remise_en_jeu au pas 80
- s34-force-surface : A7 est posé en (88,5 ; 0), ballon au pied, au pas 26 ; il attend la remise du pas 51
- S33 et s33-force : chance du défenseur 0,35 ; defenseur_elimine 0,65 ; sur vingt graines : entre 9 et 17 fois (13 en moyenne)
- s33-force, defenseur_elimine : A7 conduit vers (60,5 ; 0) ; dans la trame du pas 5 il est en (55,72 ; 0), à 2,33 m/s
- S35 : duel aérien au pas 29, ballon en (83,50 ; 0) à 1,42 m de haut, entre A10, B4 ; A10 gagne 0,80 fois sur 1, soit entre 12 et 19 fois sur vingt graines
- S35, tête de A10 : vers A11 (à 9,43 m de A10, 10,31 m du ballon) ; tête de B4 : vers B5 (à 9,43 m de B4) ; le ballon part à 8 m/s et, si personne ne le prend, s'arrête après 22,5 m, 79 pas plus tard
- S35, gardien, A10 et B4 : duel aérien au pas 29, ballon en (100,63 ; 0) à 1,76 m de haut, entre A10, B4 ; le gardien est alors à 2,37 m du ballon (écrit à la main : 1,42 m de haut et 2 m ; A10 et B4, qui courent 2,7 m sans freinage vers le point de chute (R57), peuvent ne pas y être encore posés). **Cette ligne est celle de l'ancienne règle (course sans freinage). Avec R57 précisée le 2026-12-11, valeur confirmée par `chute_lobee.py` et `defense.py`, lancés par le CEO le 2026-12-11 (aucun écart) : duel aérien au pas 29, ballon en (101,00 ; 0) à 1,42 m de haut, entre A10, B4 ; le gardien est alors à 2,00 m du ballon.**
- S35, pour mémoire : le duel de 45 m a lieu quand le ballon est exactement à 1,5 m des joueurs (égalité) ; avec une passe de 44 m (A10 en (84 ; 0), B4 en (84,5 ; 0)) : duel aérien au pas 29, ballon en (82,50 ; 0) à 1,39 m de haut, entre A10, B4
- S37, cran 5 : A7 est posé en (37,01 ; 2,27) au pas 16 (allure de placement 0,7)
- S38 : A7 est posé en (43 ; 0) au pas 14 ; A8 est posé en (40 ; −5) au pas 18 (allure de placement 0,7)
- S25, R68 appliquée (5 m/s), le gardien suit le tir pendant le vol : sortie au pas 8 ; ballon ramassé 3,2 s après ; posé au six mètres 8,8 s après ; remise jouée vers le pas 96
- S25, code d'aujourd'hui, supposé (7 m/s), le gardien suit le tir pendant le vol : sortie au pas 8 ; ballon ramassé 2,4 s après ; posé au six mètres 7,0 s après ; remise jouée vers le pas 78
- S27, R68 appliquée (5 m/s), le gardien suit le tir pendant le vol : but au pas 4 ; ballon ramassé 1,5 s après ; pris par B10 5,5 s après ; posé au centre 5,5 s après ; A10 repasse la médiane 11,0 s après ; coup d'envoi 11,0 s après le but (calcul ; le moteur a mesuré 11,5)
- S27, code d'aujourd'hui, supposé (7 m/s), le gardien suit le tir pendant le vol : but au pas 4 ; ballon ramassé 1,2 s après ; pris par B10 5,2 s après ; posé au centre 5,2 s après ; A10 repasse la médiane 11,0 s après ; coup d'envoi 11,0 s après le but (calcul ; le moteur a mesuré 11,5)
- **Les « 11,0 s » des deux lignes S27 ci-dessus sont fausses ; la valeur juste est 11,5 s** (2026-12-11). Elles sont laissées parce que le programme les affiche encore telles quelles ; l'explication est sous R95, point 4. Ligne ajoutée au programme, attendue à son prochain lancement (non lancé) : « s27-engagement : A10 franchirait la médiane 11,0 s après le but s'il courait tout droit vers (40 ; 0) (ancien calcul) ; sa vraie cible est (52,5 ; 9,15), à 45,43 m : il s'y pose 11,5 s après le but ; coup d'envoi 11,5 s après le but (moteur : 11,5) »


**Ce qui a changé dans le calcul.** Un joueur « déplacé par la situation » est déplacé au début du pas, avant la décision (plan technique, « Les situations de test » ; constaté sur S08). Le défenseur voit donc le porteur à sa place du pas même. Le calcul de S32 du 2026-12-10 supposait un pas de retard : ses nombres (pas 28, 29 et 39) sont dépassés. Le programme rejoue d'abord l'ancien calcul, pour prouver qu'il calcule comme `course.py`, puis le bon.

**Vocabulaire ajouté pour les gestes forcés de l'étape 2** (demande à la Technique, tâche 2.1).
- `TACLER` forcé : paramètres « adversaire visé » et « agressivité » (cran de 1 à 5, R80). Tirages imposés : deux nombres entre 0 et 1, dans l'ordre (U du flux `arbitre`, R82 ; U du flux `physique`, R83). Ce sont des tirages uniformes, pas des z comme en S42. La Physique emploie la valeur imposée au lieu de tirer, et ne tire rien dans le flux pour elle. Tant que la faute n'est pas codée (tâche 2.3a), le premier nombre est écrit et pas encore lu.
- `DRIBBLER` forcé : paramètre « adversaire visé ». Tirage imposé : un nombre (U du flux `physique`, R83).
- **« Sans erreur » est refusé sur un `TACLER` ou un `DRIBBLER` forcé** (choix du code de la tâche 2.1, accepté par le CTO le 2026-12-11). Dans un fichier de situation, le champ `erreur` d'un geste forcé vaut `sans_erreur` pour une frappe (passe, centre, dégagement, tir) : il annule les tirages z de R52 à R54. Un duel n'a pas d'erreur d'exécution : son seul hasard est le tirage U de R82 et de R83. Écrire `sans_erreur` sur un `TACLER` ou un `DRIBBLER` forcé arrête donc la lecture du fichier, avec un message qui dit quoi écrire à la place : rien (le duel est tiré dans les flux), ou les tirages imposés ci-dessus.

**`s31-force`** (R81, R83, R84 ; tâche 2.3a). A7 porteur figé en (55 ; 0). B4 en (56 ; 0), `tacle` 30, curseur `agressivite_duel` au cran 1 et consigne `bloc.agressivite_tacles` de B au cran 1 ; « forcé » : `TACLER` visant A7, agressivité du geste au cran 3, tirages imposés (0,99 ; 0,80). Durée 30. Pastille désignée : B4.
- Calcul. Chance du défenseur (R83) : 0,50 + 0,6 × (0,30 − 0,50) + 0,15 (de face) + 0 (tous deux à l'arrêt) = **0,53**. Chance de faute (R82) : 0,10. 0,99 ≥ 0,10 : pas de faute ; 0,80 ≥ 0,53 : `defenseur_elimine`.
- Ce qu'on doit voir. Au pas 1, une seule ligne `duel` : sorte `sol`, déclencheur `tacle`, issue `defenseur_elimine`, `joueur` 7 (équipe A), `perdant` 4, `porteur` 7, `defenseur` 4, lieu (55 ; 0). A7 garde le ballon. B4 reste immobile des pas 1 à 10, « Motif : elimine ». Au pas 11 il redécide : il cadre, recule en (57 ; 0), où il est posé au pas 17, « Motif : cadrage ». Il ne tacle plus : sa chance estimée vaut 0,63 au plus, sous son seuil de 0,70.
- Pourquoi `tacle` 30 et l'agressivité au cran 1 : pour que B4, une fois libre, ne retacle pas de lui-même quand la tâche 2.3c existera. L'agressivité du geste forcé est celle du fichier, pas celle du curseur.
- Variante `s31-force-gagne` : tirages (0,99 ; 0,20). 0,20 < 0,53 : `ballon_gagne`. Lignes du pas 1 : `duel` (`joueur` 4, équipe B, `perdant` 7), `possession` (issue `tacle`), `phase`. B4 tient le ballon. Ce qu'il en fait ensuite n'est pas attendu ici.

**`s33-force`** (R81, R83, R84 ; tâche 2.3a). A7 porteur en (55 ; 0), `dribble` 80 ; « forcé » : `DRIBBLER` visant B4, tirage imposé (0,50). B4 figé en (56,5 ; 0), `tacle` 30. Durée 5. Pastille désignée : A7.
- Calcul. Chance du défenseur : 0,50 + 0,6 × (0,30 − 0,80) + 0,15 = **0,35**. Aucun tirage de faute (R82). 0,50 ≥ 0,35 : `defenseur_elimine`. D = (60,5 ; 0).
- Ce qu'on doit voir. Au pas 1, une ligne `duel` : déclencheur `dribble`, issue `defenseur_elimine`, `joueur` 7 ; aucune ligne `faute`. A7 part vers (60,5 ; 0), « Motif : conduite » ; sa place dans la trame du pas 5 : voir le bloc « Valeurs calculées par le programme » ci-dessus. Au pas 5, la situation se ferme : ligne `conduite` (départ (55 ; 0)), puis `ballon_mort` (`fin_de_periode`).
- Pourquoi 5 pas : A7 redécide au pas 6 (`decision.periode`), et la suite dépendrait de son choix. La situation ne montre que la Physique.
- Variante `s33-force-perdu` : tirage (0,20). `ballon_gagne` : `duel` (`joueur` 4, équipe B), `possession` (issue `tacle`) ; le ballon saute dans les pieds de B4, qui est figé et le garde. A7 ne peut pas le tacler avant le pas 11 (délai de R84).

**`s34-force`** (R82, R65, R91, R93, R67 ; tâche 2.3b). A7 porteur en (55 ; 0), libre ; A8 posté en (45 ; 10). B6 en (54 ; 0), « forcé puis figé » : `TACLER` visant A7, agressivité du geste au cran 5, tirages imposés (0,20 ; 0,50). Durée 80. Pastille désignée : A7.
- Calcul. B6 est derrière le porteur : a = −1. Chance de faute : 0,10 + 0,15 + 0,08 × 1 = **0,33**. 0,20 < 0,33 : faute. Le second tirage n'est pas lu.
- Ce qu'on doit voir. Au pas 1 : `duel` (issue `faute`, `joueur` 7, `perdant` 6), `faute` (`joueur` 6, équipe B, `victime` 7, lieu (55 ; 0)), `ballon_mort` (issue `faute`, `equipe_remise` A), `phase`. Le ballon reste aux pieds de A7, qui est déjà sur le lieu du coup franc et attend. Au pas 51 (`remise.delai`) : `remise_en_jeu`, sorte `coup_franc`, en (55 ; 0) ; puis une `passe` de A7 vers A8 qui porte `remise` : `coup_franc`. B6, figé, ne recule pas à 9 mètres : un joueur figé ne se replace pas.

**`s34-force-surface`** (R65, ligne `faute`). Comme `s34-force`, avec A7 en (96 ; 0), B6 en (95 ; 0), A8 posté en (75 ; 10). La faute est en (96 ; 0), dans la surface de B ; le point le plus proche sur sa limite est (88,5 ; 0), à 7,5 m. Ce qu'on doit voir : les mêmes lignes au pas 1 ; A7 porte le ballon jusqu'en (88,5 ; 0), au trot (`remise.allure`), y est posé avant le pas 51 (pas exact : voir le bloc « Valeurs calculées par le programme » ci-dessus) ; au pas 51, `remise_en_jeu`, sorte `coup_franc`, en (88,5 ; 0), soit `position` [36.00, 0.00] dans le journal. Pas de penalty.

**`S43` « blocage »** (R31, R45 et son usure, R76 ; ajoutée le 2026-12-12, proposition, point 41 ; à coder avec la règle). La mise en place est **supposée**. Seuls la place de A4 et l'écart de B10 (3,7 m) viennent du constat de la graine 18 ; les positions exactes du pas 6 780 sont à extraire par le CEO, et la situation sera recalée sur elles si elles diffèrent. Tactique `base-442` pour les deux équipes : curseurs au cran 3, `relance.type` `mixte`. Tous les attributs à 50. Pas de gardien. Durée 100 pas, graines 1 à 20. Pastille désignée : A4.
- A4, porteur, libre, en (7,4 ; −7,25), à l'arrêt : (−45,1 ; 7,25) dans le journal. A9, figé, en (42,4 ; −7,25), à 35 m (dans la portée de vision, 40 m).
- B10, libre, en (11,1 ; −7,25), à l'arrêt, sur le segment [A4, A9]. B5, figé, en (43,4 ; −7,25), à 1 m derrière A9.
- Calcul. Notes de B10 et de A4 : sous R45, « Usure de la temporisation ». Programme : `calculs/defense.py`, partie 9.
- Note du 2026-12-12 (consigne du CTO). Les positions réelles du pas 6 780 diffèrent de cette mise en place (B10 à 4,33 m, A9 hors de la vision de A4). S43 est gardée telle quelle, comme test de mécanisme : `s43.json` s'écrit depuis ce bloc, pas depuis le fichier des positions. Les vraies positions sont jouées par `calculs/defense.py`, partie 10, et le pas attendu à la graine 18 rejouée est écrit sous R45.
- Ce qu'on doit voir, avec l'usure. B10 est désigné au pas 1, en `coupe_ligne`, et ne bouge pas. A4 reste sur place, motif `temporisation`, jusqu'à une décision comprise entre les pas 52 et 77 selon la graine (pas 62 sans bruit). Il part alors en conduite vers (10,66 ; −3,46), motif `conduite`. Au pas 100, la période se ferme sur une ligne `conduite` qui part de (7,4 ; −7,25), puis `ballon_mort` (`fin_de_periode`). Ce qui se passe entre son départ et le pas 100 (où va B10, tacle éventuel) n'est pas attendu.
- Variante `blocage-sans-usure` (`temporisation.usure` à 0, la règle d'aujourd'hui). Aucune ligne `conduite`, `passe` ni `duel` ; A4 et B10 immobiles du pas 1 au pas 100, sur les vingt graines. C'est le blocage de la graine 18.
- Pourquoi A9 est figé et marqué. Libre, A9 se démarquerait (R27) et rouvrirait une ligne. Sans B5, la passe lobée vers lui vaudrait 0,0410 × 0,61 − 0,39 × 0,0974 = −0,0130 (p = 0,61), juste au-dessus de la temporisation (−0,0135). L'écart serait plus petit que le bruit : selon la graine, A4 lancerait ou garderait le ballon, et il n'y aurait plus de blocage sûr à montrer (calcul à la main, non contrôlé par le programme).

**Les situations S29 à S38, revues.**
- **S29.** B4 est désigné au pas 1 et cadre jusqu'au bout. Il ne se tient pas à 2 m : il vient jusqu'à 0,55 m du porteur (pas 17, selon le programme), puis se tient à 1,78 m de lui. **Mise en place retouchée le 2026-12-11 (décision du CTO) : B4 a `tacle` 40.** Pendant qu'il se replace, sa chance estimée monte à 0,633 (pas 23), pour un seuil de 0,70 : marge de 0,067, il ne tacle pas. Avec `tacle` 50 elle montait à 0,693, à 0,007 du seuil : le constat aurait sauté au premier réglage de l'Équilibreur. Le programme joue `tacle` 40, contrôle 0,633 et une marge d'au moins 0,05, et rejoue `tacle` 50 pour mémoire (non relancé depuis cette retouche : à lancer par le CEO).
- **S30 (a), cran 5.** B4 presse et tente `TACLER` au pas 6 : il voit le porteur à 1,278 m, va à 2,361 m/s, chance estimée 0,709 (seuil 0,50), chance de faute 0,10. Cran 1 : inchangé. **(b)** : inchangé ; le pas où B4 est posé en (62 ; 0) : voir le bloc « Valeurs calculées par le programme » ci-dessus.
- **S31.** Au pas 1 le porteur est à 9,5 m : personne n'est désigné. B4 est désigné au pas 6 (7 m) et cadre. Il tente `TACLER` au pas 14 : porteur vu à 1,419 m, B4 à 2,597 m/s, donc moins vite que le porteur (e = −0,60), chance estimée 0,590. Premier duel : faute 0,10 ; `ballon_gagne` 0,53 ; `defenseur_elimine` 0,37. Fourchettes sur vingt graines : voir le bloc « Valeurs calculées par le programme » ci-dessus.
- **S32.** Recalculée par le programme (pas du tacle au cran 5, chance, pas où B6 passe devant, plus grande vitesse ensuite) : voir le bloc « Valeurs calculées par le programme » ci-dessus. Ce qui ne change pas : au cran 5, tacle de dos, seuil 0,30, chance de faute 0,33 ; au cran 1, aucun tacle. Si le programme affiche un tacle au cran 1, c'est le même défaut qu'en S29 (un défenseur qui se replace devant le porteur va un instant bien plus vite que lui).
- **S33.** Nombres inchangés : note du dribble 0,0641, chance du défenseur 0,35. A7 dribble à sa première décision, sur toute graine.
- **S34.** A7, déplacé par la situation, redevient un joueur ordinaire au pas du duel (précision sous R84) : il freine, revient sur le lieu de la faute et tire le coup franc. Pas de la faute, lieu, pas de la remise : voir le bloc « Valeurs calculées par le programme » ci-dessus. Variante : la faute tombe vers u = 96 et le coup franc est en (88,5 ; 0).
- **S35.** Duel au pas 29, ballon en (83,5 ; 0), à 1,42 m de haut, par une égalité exacte (précision sous R85) : le moteur peut l'écrire au pas 30. Chance de A10 : 0,80. La tête de A10 part vers A11, celle de B4 vers B5 ; distance de roulement : voir le bloc « Valeurs calculées par le programme » ci-dessus. Variante « gardien, A10 et B4 », **revue le 2026-12-11 avec R57 précisée (tâche 2.1c)** : A10 et B4 courent 2,7 m vers le point de chute, freinent, s'y posent bien avant le ballon et l'attendent. Le duel a lieu au pas 29 (ou 30, même égalité exacte que ci-dessus), ballon en (101 ; 0), à 1,42 m de haut, le gardien à 2,00 m du ballon, hors de sa portée : « 1,42 m et le gardien à 2 m », écrit à la main, redevient juste. Avec l'ancienne règle (sans freinage), ils dépassaient le point et y revenaient : le programme avait trouvé le duel en (100,63 ; 0), à 1,76 m de haut, gardien à 2,37 m. Ce que 2.1c doit montrer : dans les trames, A10 et B4 immobiles en (102,5 ; 0) plusieurs pas avant le duel ; chance de A10 inchangée, 0,80. Contrôle : `chute_lobee.py` (non lancé : à lancer par le CEO).
- **S36, S37, S38.** Cibles inchangées (u = 32,875 ; (37,01 ; 2,27) ; (43 ; 0) et (40 ; −5)). Les pas où les joueurs sont posés : voir le bloc « Valeurs calculées par le programme » ci-dessus. S06 à l'étape 2 : 32,5 m et 17,5 m, recalculés.

**Les situations de l'étape 1 une fois la défense construite** (réponse à T12). Toutes celles où un joueur de B ou de A décide changent d'empreinte ; ce tableau dit ce que devient le **constat**. Lu sur les mises en place, sans programme.

| Situations | Constat | Pourquoi |
|---|---|---|
| S04 | **Empreinte change, constat inchangé** *(corrigé le 2026-12-12, mesure de 2.2b)* | Les centraux sont alignés (R77). A7 passe toujours par les mêmes positions |
| S01 à S03, S07, S09, S11 à S13, S15 à S19, S40 à S42 | Inchangé | Aucun adversaire libre près d'un porteur, aucun adversaire à moins de 2 m devant le porteur (pas de dribble), ou seulement des joueurs figés et le gardien |
| S05, S06, S36 | Déjà traité | `effort_pressing` au cran 1 ; S06 : 32,5 m et 17,5 m |
| S08 | Inchangé | Les défenseurs de B sont déplacés par la situation : ils ne sont jamais désignés |
| S10 | Inchangé | A6 est à plus de 12 m du porteur, et il n'y a aucun adversaire à marquer |
| S20 | Inchangé pour la forme principale. **Variante : change**, comme annoncé | B4 figé à 1 m devant : le dribble (0,0074) bat la conduite de côté (−0,0196). A7 dribble au lieu de conduire vers sa droite |
| S21 | Inchangé | Le dribble est évalué (B10 à 1,5 m devant) mais sa note (−0,10) reste sous celle du dégagement (0,02) |
| S22 | Inchangé jusqu'à l'interception. La suite change | A10 est à 8,25 m de la place de B6 : pas de marquage. Une fois le ballon intercepté, A10 sort sur B6 et le cadre (pas 21). *(Retouche du 2026-12-11, mesure de 2.2a2 : seul A10 sort, pas A7 ; mêmes événements, seules les positions changent.)* |
| S23 | Compte des contrôles ratés inchangé. La suite change | Après un contrôle réussi, A10 a B4 figé à 1 m devant lui : il peut dribbler |
| S24 | Inchangé jusqu'à la sortie. La remise est plus tôt, et la suite change | B6 est à 6,4 m de A7 : désigné au pas 1, puis il marque A7 (R78, tâche 2.2b). Il n'est plus au même endroit quand le ballon sort. *(Retouche du 2026-12-11, mesure de 2.2a2, sans marquage : remise au même pas ; ensuite A8 sort et contre le tir de B7 au pas 160 ; « lignes inchangées » était faux.)* *(Mesure de 2.2b, 2026-12-12 : la touche est jouée au pas 78 au lieu de 81, parce que B6 marque d'abord A7.)* |
| S25 | Inchangé | Aucun joueur libre à 8 m ou moins d'un porteur de champ ni d'un adversaire à marquer ; le gardien porteur n'est jamais attaqué |
| S28 | **Empreinte change, constat inchangé** *(corrigé le 2026-12-12, mesure de 2.2b)* | A10 marque un moment B4 (R78) : « aucun adversaire à marquer » était faux. Les 11 événements sont les mêmes, et le gardien porteur n'est jamais attaqué |
| S22, S23 avec la variante 2.1e de R57 | S22 : **change**, constat inchangé. S23 : inchangé jusqu'au contact | S22 : B6 coupe la passe au même pas 9, en u = 61,97, mais en freinant pour s'y poser (il attend) au lieu d'y passer lancé ; ~~chance du contrôle 0,70~~ (tâche 2.2g : chance de rater voisine de 0,006). S23 : même course et contact au pas 4 ; après un contrôle raté, le joueur va au ballon arrêté avec freinage, et la suite peut glisser d'un pas. Voir sous R57, « Variante 2.1e » |
| S26 | Inchangé jusqu'au coup franc. La suite change | Hors-jeu, puis coup franc de B4 vers B1 : inchangés (personne à 8 m ou moins du porteur ; 9,43 m). Après le retour du gardien, A10 sort sur B4 : 20 événements au lieu de 16. *(Retouche du 2026-12-11 : mesuré en 2.2a2, accepté par le CTO.)* |
| S27 | Inchangé jusqu'au coup d'envoi. La suite change | Après l'engagement, A7 et A10 défendent. *(Mesure de 2.2a2 : A7 cadre B11 ; le tir de B passe du pas 188 au pas 193. `s27-engagement` : mêmes événements, A7 cadre après l'engagement.)* |
| S14, S39, tout match | **À remesurer** | Onze contre onze : alignement, marquage et sorties déplacent les joueurs de B avant le six mètres. Le constat de S14 (`longue` : latéral ou axial, jamais un central) est à recompter sur 200 graines. *(Mesure de 2.2a2, graine 1 : `s14-courte`, passe du six mètres identique, la suite change ; `s14-longue`, le contrôle du 10 au pas 231 n'a plus lieu. Le recomptage reste à faire.)* |

**Signalé à la tâche 2.0a, traité le 2026-12-11** (règle corrigée sous R57, précision du 2026-12-11 ; code : tâche 2.1c). R57 fait courir « sans freinage » vers le point de chute d'un ballon lobé, qui est une cible fixe : un joueur qui a plus d'un mètre à faire le dépasse et y revient (le plan technique dit que cette course est « faite pour rejoindre un ballon, jamais une cible fixe »). Pour `design-tactique` et `tech-moteur-physique`.

## Données

### Le terrain

Données fixes, pas des valeurs de réglage : longueur 105 mètres, largeur 68 (chapitre 7) ; ligne médiane à u = 52,5 ; but de 7,32 mètres sur 2,44 ; surface de réparation de 16,5 mètres sur 40,32 ; point du six mètres à u = 5,5. Ce sont les dimensions du terrain de jeu, pas des statistiques. Une situation de test peut déclarer un terrain plus petit.

### Entrée : un joueur

| Champ | Type | Plage | Lu aux étapes 1 et 2 par | Nommé par le chapitre 3 |
|---|---|---|---|---|
| `numero` | entier | 1 à 99, unique dans l'équipe | — | — |
| `gardien` | oui ou non | un seul « oui » par équipe | R68 à R74 | — |
| `vision` | entier | 0 à 100 | R33 | Oui |
| `qualite_decision` | entier | 0 à 100 | R48 | Oui |
| `sang_froid` | entier | 0 à 100 | R48 | Oui |
| `anticipation` | entier | 0 à 100 | R57 | Oui |
| `placement_defensif` | entier | 0 à 100 | R22 | Oui |
| `vitesse` | entier | 0 à 100 | R7 | Non [AV] |
| `acceleration` | entier | 0 à 100 | R7 | Non [AV] |
| `passe` | entier | 0 à 100 | R37, R38, R51 | Non [AV] |
| `tir` | entier | 0 à 100 | R40, R51, R54 | Non [AV] |
| `controle` | entier | 0 à 100 | R59 | Non [AV] |
| `dribble` | entier | 0 à 100 | R47, R83 | Non [AV] |
| `tacle` | entier | 0 à 100 | R47, R83 | Non [AV] |
| `taille` | entier, en centimètres | 150 à 210 | R85 | Non [AV] |
| `detente` | entier | 0 à 100 | R85 | Non [AV] |
| `timing` | entier | 0 à 100 | R85 | Non [AV] |

- Le chapitre 3 nomme aussi `placement_offensif`, `discipline`, `creativite`, `volume_de_course`, `intelligence_tactique`, et pour le gardien `jeu_au_pied` et `jeu_haut` : aucune règle de ces étapes ne les lit, ils ne figurent donc pas dans les fichiers d'équipe d'essai.
- Ne sont pas lus non plus : le pied faible, la carte d'aisance, la connaissance des rôles, la compréhension du plan, les automatismes, le caractère, l'état (forme, confiance, fatigue).
- L'échelle de 0 à 100 est une proposition [AV] : le doc ne donne pas d'échelle. Les règles n'utilisent que n(attribut), entre 0 et 1.
- Tous ces champs sont cachés au joueur du jeu final (chapitre 1, « aucune vérité affichée »).

### Entrée : une équipe

| Champ | Type | Contenu |
|---|---|---|
| `nom` | texte | Fictif : « équipe A », « équipe B » |
| `joueurs` | liste | Onze joueurs à ces étapes (pas de remplaçant : `interventions` est vide) |
| `composition` | table | Pour chaque emplacement de 1 à 11, le numéro du joueur qui l'occupe |

Les photos et les rôles de la tactique parlent d'emplacements, pas de joueurs : la même tactique peut ainsi être donnée à une autre équipe, exportée et importée (chapitre 6, « Partager une tactique »).

### Entrée : les réglages tactiques (le format que le plan technique me confie)

Un fichier par tactique, dans `jeu/donnees/tactiques/`, avec l'enveloppe du plan technique (`version_format`, `nom`, puis `reglages`). Forme :

```json
{
  "version_format": 1,
  "nom": "base-442",
  "reglages": {
    "photos": [
      { "etat": "sans_ballon", "hauteur": 2, "couloir": 3,
        "positions": { "1": [5.0, 0.0], "2": [25.0, 18.0], "3": [22.0, 6.0] },
        "variantes": null }
    ],
    "roles": {
      "2": {
        "relance":        { "rayon_liberte": 3, "risque_passe": 3, "longueur_passe": 3 },
        "attaque_placee": { "rayon_liberte": 3, "risque_passe": 3, "longueur_passe": 3 },
        "defense":        { "effort_pressing": 3, "serrage_marquage": 3 }
      }
    },
    "consignes": {
      "relance":       { "type": "mixte", "cible_gardien": null, "premiere_ligne": null },
      "progression":   { "tempo": null, "largeur": 3, "cote_prefere": null, "recherche": null },
      "dernier_tiers": { "centres": null, "tirs_de_loin": 3, "patience": null },
      "transition_offensive": null,
      "transition_defensive": null,
      "bloc": { "hauteur": 3, "hauteur_ligne": 3, "compacite": 3,
                "piege_hors_jeu": null, "agressivite_tacles": 3 }
    },
    "philosophie": null, "structure_de_securite": null, "occupation": null,
    "groupes_de_rotation": null, "liens": null, "circuits": null,
    "regles_sur_mesure": null, "plan_de_pressing": null, "consignes_ciblees": null,
    "gestion_du_match": null, "coups_de_pied_arretes": null, "plans_et_scenarios": null
  }
}
```

L'exemple est abrégé : un vrai fichier contient les quarante photos, les onze positions de chaque photo, et les seize curseurs de chacun des trois rôles de chaque emplacement.

| Élément | Type | Plage |
|---|---|---|
| `photos` | liste de 40 | Une photo par `etat` (`avec_ballon` ou `sans_ballon`), `hauteur` (1 à 4) et `couloir` (1 à 5). Le moteur reçoit les quarante photos complètes : la déduction « par coulissement et par symétrie » du chapitre 6 est le travail de l'éditeur, pas du moteur |
| `positions` | table, emplacement → [u, v] | Repère d'équipe : u de 0 à 105, v de −34 à +34, en mètres |
| `variantes` | — | `null` à ces étapes (variantes selon le comportement adverse : étape 5) |
| `roles` | table, emplacement → trois rôles | `relance`, `attaque_placee`, `defense` ; chacun porte les seize curseurs du chapitre 6. Les onze emplacements sont obligatoires, le 1 (gardien) compris : ses trois rôles sont reçus et déclarés non lus sous le nom `roles.1` (R88) |
| Un curseur | entier | 1 à 5, 3 neutre [AV] |
| `consignes.relance.type` | texte | `courte`, `mixte`, `longue` |
| Une autre consigne lue | entier | 1 à 5, 3 neutre [AV] |
| Un réglage non lu | — | `null` s'il n'est pas fourni. S'il est fourni, son format sera fixé par la spécification de son étape ; le moteur le déclare non lu (R88) |

Les seize curseurs d'un rôle : `rayon_liberte`, `decrochage_profondeur`, `interieur_largeur`, `entre_les_lignes`, `entree_surface`, `soutien` (sans le ballon, équipe en possession) ; `risque_passe`, `longueur_passe`, `conduite`, `dribble`, `tir`, `centre` (balle au pied) ; `effort_pressing`, `serrage_marquage`, `agressivite_duel`, `rigueur_replacement` (équipe sans ballon).

**Les réglages lus, et le mécanisme que chacun modifie.** Un réglage figure ici parce qu'une situation de test montre son effet ; sinon il serait retiré.

| Réglage | Étape | Mécanisme modifié | Règle | Situation |
|---|---|---|---|---|
| Les 40 photos (positions des dix joueurs de champ) | 1 | La position visée de chaque joueur selon la zone du ballon et la possession | R21 | S04 |
| Rôle, `rayon_liberte` | 1 | La distance dont un partenaire s'écarte pour ouvrir une ligne de passe | R27 | S09 |
| Rôle, `risque_passe` | 1 | Le poids de la perte possible dans la note d'une passe | R36 | S13 |
| Rôle, `longueur_passe` | 1 | Le bonus ou le malus d'une passe selon sa longueur | R39 | S14 |
| Rôle, `conduite` | 1 | Le bonus de l'option conduite | R44 | S20 |
| Rôle, `tir` | 1 | Le bonus de l'option tir | R41 | S18 |
| Rôle, `centre` | 1 | Le bonus de l'option centre | R43 | S19 |
| Rôle, `rigueur_replacement` | 1 | L'allure à laquelle un joueur sans ballon rejoint sa position visée | R28 | S10 |
| Consigne `relance.type` [Q5] | 1 | La préférence de longueur des passes en phase de relance | R39 | S14 |
| Consigne `progression.largeur` [Q5] | 1 | L'écartement des joueurs en attaque placée | R25 | S07 |
| Consigne `dernier_tiers.tirs_de_loin` [Q5] | 1 | La réussite que le tireur prête à un tir lointain | R41 | S18 |
| Consigne `bloc.hauteur` [Q5] | 1 | La hauteur de tout le bloc sans ballon | R23 | S05 |
| Consigne `bloc.hauteur_ligne` [Q5] | 1 | La hauteur de la seule ligne défensive | R23 | S05 |
| Consigne `bloc.compacite` [Q5] | 1 | La longueur du bloc sans ballon | R24 | S06 |
| Rôle, `dribble` | 2 | Le bonus de l'option dribble | R47 | S33 |
| Rôle, `effort_pressing` | 2 | Le rayon de sortie du défenseur désigné et son goût pour presser | R75, R76 | S30 |
| Rôle, `serrage_marquage` | 2 | La part du chemin faite vers l'adversaire proche | R78 | S37 |
| Rôle, `agressivite_duel` | 2 | Le seuil à partir duquel un défenseur tacle, et le risque de faute | R80, R82 | S32 |
| Consigne `bloc.agressivite_tacles` [Q5] | 2 | Idem, pour toute l'équipe | R80, R82 | S32 |

Un curseur n'est lu que dans le rôle où il a un sens : les curseurs « balle au pied » et `rayon_liberte` dans les rôles `relance` et `attaque_placee`, les curseurs « équipe sans ballon » dans le rôle `defense`. Présent dans un autre rôle, il est déclaré non lu (R88) : `roles.defense.risque_passe`, par exemple. **Les cinq autres curseurs « sans le ballon, équipe en possession »** (`decrochage_profondeur`, `interieur_largeur`, `entre_les_lignes`, `entree_surface`, `soutien` ; réponse du 2026-12-10 à la question de la Technique) appartiennent au même groupe que `rayon_liberte` : ils décrivent ce que fait un joueur dont l'équipe a le ballon, et les deux phases d'une équipe en possession sont `relance` et `attaque_placee` (R19). Quand l'étape 3 les lira, ce sera donc dans les rôles `relance` et `attaque_placee`, jamais dans le rôle `defense`. D'ici là, aucune règle ne les lit, dans aucun des trois rôles, et ils sont déclarés non lus dans les trois (R88). Le rangement choisi par la Technique à la tâche 1.0 (avec les rôles de possession) est donc le bon. Le gardien provisoire ne lit aucun curseur ; de la tactique, il ne lit que la consigne `relance.type` (R71, R73).

**Les réglages reçus et non lus**, que le moteur déclare dans l'en-tête (R88). La colonne « Arrive à » donne l'étape du chapitre 7 dont le réglage dépend ; « non rattaché » veut dire que le doc ne le range dans aucune étape.

| Réglage reçu, non lu | Arrive à |
|---|---|
| Position du gardien dans les photos (`photos.positions.1`) | Étape 7 (gardien) |
| Les trois rôles de l'emplacement 1 (`roles.1`) | Étape 7 (gardien) |
| Un curseur « balle au pied » ou `rayon_liberte` dans le rôle `defense` ; un curseur « équipe sans ballon » dans les rôles `relance` ou `attaque_placee` | Jamais lu à cet endroit : le curseur n'y a pas de sens |
| `variantes` des photos (face à un pressing haut, face à un bloc bas) | Étape 5 |
| Rôle : `decrochage_profondeur`, `interieur_largeur`, `entre_les_lignes`, `entree_surface`, `soutien` | Étape 3 (appels, règles d'occupation), dans les rôles `relance` et `attaque_placee` ; jamais dans le rôle `defense` |
| `consignes.relance` : `cible_gardien` | Étape 7 |
| `consignes.relance` : `premiere_ligne` | Étape 3 |
| `consignes.progression` : `tempo`, `cote_prefere` | Non rattaché [AV] |
| `consignes.progression` : `recherche` (intervalles ou dédoublements) | Étape 3 |
| `consignes.dernier_tiers` : `centres` (précoces, ligne de fond, en retrait) | Étape 3 |
| `consignes.dernier_tiers` : `patience` | Non rattaché [AV] |
| `consignes.transition_offensive`, `consignes.transition_defensive` | Étape 4 |
| `consignes.bloc` : `piege_hors_jeu` | Étape 3 |
| `philosophie` (les cinq axes) | Jamais lue par le moteur de match : elle agit par les couches qu'elle préremplit (chapitre 6) |
| `structure_de_securite` | Étape 4 |
| `occupation` (règles d'occupation, surcharge, présence dans la surface) | Étape 3 |
| `groupes_de_rotation`, `liens`, `circuits`, `regles_sur_mesure` | Étape 5 |
| `plan_de_pressing` (cibles, déclencheurs, type de marquage) | Étape 4 |
| `plan_de_pressing` : dispositif sur remises en jeu adverses | Étape 5 |
| `consignes_ciblees` (sur un adversaire) | Non rattaché [AV] |
| `gestion_du_match` (intensité par période, gain de temps) | Non rattaché [AV] |
| `coups_de_pied_arretes` | Étape 6 |
| `plans_et_scenarios` (trois plans, règles conditionnelles) | Étape 7 (propagation des changements) |

### Le scénario de base

Le plan technique attend un scénario de base, pris par défaut à partir de la livraison du premier match complet. Je désigne le scénario `base` : l'équipe A contre l'équipe B, toutes deux avec la tactique `base-442`. Les scénarios de comparaison des tests reviennent à l'Équilibreur.

- **Les deux équipes** (`equipe-a`, `equipe-b`) : onze joueurs numérotés de 1 à 11, le numéro 1 gardien, l'emplacement k occupé par le numéro k. Tous les attributs à 50, la taille à 180. Les deux équipes sont donc de force égale.
- **La tactique `base-442`** : tous les curseurs des trois rôles au cran 3 ; `relance.type` : `mixte` ; toutes les autres consignes lues au cran 3 ; tous les réglages non lus à `null`.
- **Ses quarante photos** sont fabriquées par la règle ci-dessous, puis écrites en entier dans le fichier. Cette règle sert à fabriquer le fichier d'essai ; ce n'est pas une règle du moteur.

Positions de référence [u, v], pour la zone (2, 3) :

| Emplacement | `sans_ballon` | `avec_ballon` |
|---|---|---|
| 1 (gardien, non lu) | [5, 0] | [8, 0] |
| 2 (arrière droit) | [25, 18] | [38, 28] |
| 3 (défenseur central droit) | [22, 6] | [28, 10] |
| 4 (défenseur central gauche) | [22, −6] | [28, −10] |
| 5 (arrière gauche) | [25, −18] | [38, −28] |
| 6 (milieu droit) | [37, 20] | [55, 26] |
| 7 (milieu axial droit) | [37, 7] | [45, 8] |
| 8 (milieu axial gauche) | [37, −7] | [45, −8] |
| 9 (milieu gauche) | [37, −20] | [55, −26] |
| 10 (attaquant droit) | [50, 6] | [65, 8] |
| 11 (attaquant gauche) | [50, −6] | [65, −8] |

Pour la zone (h, c), avec uc et vc les coordonnées de son centre (R20) :
- `sans_ballon` : u = u de référence + 0,6 × (uc − 39,375) ; v = v de référence + 0,5 × vc ;
- `avec_ballon` : u = u de référence + 0,7 × (uc − 39,375) ; v = v de référence + 0,3 × vc ;
- puis u est ramené entre 2 et 99, et v entre −33 et +33.

Avec cette tactique, R22 donne : ligne défensive = emplacements 2, 3, 4 et 5 ; meneur = le numéro 2 (attributs égaux, plus petit numéro).

### Les valeurs de réglage du moteur

Elles vont dans `jeu/donnees/reglages/`, fichier du moteur `agents`, au format du plan technique (valeur, unité, mécanisme). **Chaque nombre de la colonne « Départ » est une valeur de départ, à régler par l'Équilibreur.** Aucun n'est un seuil de test, aucun n'est un fait du football : ce sont des points de départ choisis pour que les règles tournent et que les exemples se refassent à la main. « Part » désigne un nombre sans unité, en général entre 0 et 1.

**Compte après la variante 2.1e de R57 (2026-12-12) : 192 valeurs.** Les 191 de la mission « ballon naturel », plus `chasse.marge_attente` ; le domaine `chasse` passe de 1 à 2 valeurs, aucune valeur de départ ne change. Le code de l'étape 2 rend 192 valeurs, empreinte des réglages `2cef.cd47.993b` : le CEO vérifie que le fichier correspond. (Corrigé le 2026-12-12 : le compte était resté à 191.) **Compte après la mission « ballon naturel » du 2026-12-11 : 191 valeurs.** Les 186 de la retouche, moins `ballon.frottement` (retirée), plus trois pour le roulement (`ballon.roulement_base`, `ballon.roulement_par_vitesse`, `ballon.air`), plus deux pour les abords du terrain (`hors_terrain.marge`, `hors_terrain.profondeur_filet`), plus `engagement.rayon_rond`. Deux valeurs de départ changent : `passe.vitesse_arrivee` (12 → 9, proposée) et, dans ce tableau seulement, `remise.allure` (0,3 → 0,6, déjà dans le fichier). **Compte après la retouche du 2026-12-10 : 186 valeurs.** Les 183 d'après la reprise, plus trois pour la course du joueur (R8) : `deplacement.part_demarrage`, `deplacement.part_freinage`, `deplacement.vitesse_arret_net` ; le domaine `deplacement` passe de quatre à sept valeurs, et aucune valeur existante ne change. **Compte après la reprise : 183 valeurs.** Les 179 de la première version, dont aucune valeur de départ n'a changé, plus quatre : `remise.allure`, `gardien_provisoire.allure`, `tir.eventail_contre`, `duel_aerien.base`. La marge de calcul 10⁻⁹ de R8 est une constante, comme la durée du pas. Deux nombres restent fixes et ne sont pas des valeurs de réglage : la coupure de z à 3 (Notations) et les huit candidats tous les 45 degrés de R27. Les nombres 0,1 s (durée d'un pas), 3,66 et 2,44 (dimensions du but) et 52,5 (ligne médiane) sont des données du terrain ou de la boucle, pas des réglages. Dans les fichiers, la virgule des nombres s'écrit avec un point (plan technique, « Données »).

| Nom | Départ | Unité | Mécanisme modifié |
|---|---|---|---|
| `match.jeu_effectif_par_periode` | 16 800 | pas | Durée de ballon en jeu d'une période (R4). Choisie à l'intérieur de la fourchette de jeu effectif de `recherche/statistiques/01-reperes-moteur-etapes-1-2.md`, section 1, « Le dénominateur » [Q6] |
| `bornes.probabilite_min` | 0,05 | part | Plancher de toute réussite estimée ou tirée (bornerP) |
| `bornes.probabilite_max` | 0,95 | part | Plafond de toute réussite estimée ou tirée (bornerP) |
| `deplacement.vitesse_plancher` | 5,0 | m/s | Vitesse maximale d'un joueur dont l'attribut `vitesse` vaut 0 |
| `deplacement.vitesse_etendue` | 4,0 | m/s | Ce que l'attribut `vitesse` ajoute de 0 à 100 |
| `deplacement.acceleration_plancher` | 2,0 | m/s² | Accélération d'un joueur dont l'attribut `acceleration` vaut 0 |
| `deplacement.acceleration_etendue` | 4,0 | m/s² | Ce que l'attribut `acceleration` ajoute de 0 à 100 |
| `deplacement.part_demarrage` | 0,25 | part | Surcroît d'accélération à l'arrêt, et baisse égale à la vitesse maximale ; à 0, l'accélération est constante (R8). Ajoutée le 2026-12-10 [AV, point 24] |
| `deplacement.part_freinage` | 1,5 | part | Freinage maximal d'un joueur, en part de son accélération maximale (R7, R8). Ajoutée le 2026-12-10 [AV, point 24] |
| `deplacement.vitesse_arret_net` | 1,2 | m/s | Vitesse à laquelle, ou en dessous de laquelle, un joueur s'arrête en un seul pas (R8). Ajoutée le 2026-12-10 [AV, point 24] |
| `ballon.roulement_base` | 0,4 | m/s² | Ralentissement du ballon qui roule, part fixe (R12). Remplace `ballon.frottement` (1,5), retiré le 2026-12-11. Repère : `recherche/statistiques/02-physique-du-ballon.md` [AV, point 30] |
| `ballon.roulement_par_vitesse` | 0,17 | m/s² par m/s | Ce que chaque m/s de vitesse ajoute au ralentissement du ballon qui roule (R12). Ajoutée le 2026-12-11 [AV, point 30] |
| `ballon.air` | 0,009 | m/s² par (m/s)² | Résistance de l'air sur le ballon qui roule, multipliée par le carré de sa vitesse (R12). Ajoutée le 2026-12-11 [AV, point 30] |
| `ballon.gravite` | 9,81 | m/s² | Chute du ballon lobé |
| `ballon.rebond` | 0,5 | part | Part de la vitesse verticale rendue à chaque rebond |
| `ballon.conservation_rebond` | 0,6 | part | Part de la vitesse horizontale gardée à chaque rebond |
| `ballon.rebonds_max` | 2 | nombre | Nombre de retombées avant que le ballon roule |
| `ballon.hauteur_pied` | 1,0 | m | Hauteur jusqu'à laquelle le ballon se joue du pied |
| `ballon.hauteur_tete` | 2,6 | m | Hauteur jusqu'à laquelle le ballon se joue de la tête |
| `phase.limite_relance` | 35 | m | Distance à son but en deçà de laquelle l'équipe en possession est en relance |
| `phase.hysteresis` | 2 | m | Marge qui évite les allers-retours entre relance et attaque placée |
| `ligne.tolerance` | 4 | m | Écart de hauteur toléré pour appartenir à la ligne défensive |
| `bloc.decalage_hauteur` | 10 | m | Déplacement du bloc sans ballon pour un cran extrême de `bloc.hauteur` |
| `bloc.decalage_ligne` | 6 | m | Déplacement de la ligne défensive pour un cran extrême de `bloc.hauteur_ligne` |
| `bloc.part_compacite` | 0,3 | part | Raccourcissement ou allongement du bloc pour un cran extrême de `bloc.compacite` |
| `progression.part_largeur` | 0,2 | part | Élargissement ou resserrement en attaque placée pour un cran extrême de `progression.largeur` |
| `placement.marge_hors_jeu` | 0,5 | m | Recul d'un attaquant par rapport à la limite du hors-jeu |
| `placement.rayon_liberte_max` | 8 | m | Rayon de liberté au cran 5 |
| `placement.gain_min_demarquage` | 1,0 | m | Gain d'ouverture en dessous duquel un joueur ne quitte pas sa position visée |
| `placement.allure_base` | 0,7 | part | Allure de placement ordinaire |
| `placement.allure_min` | 0,2 | part | Allure de replacement la plus lente |
| `placement.part_replacement` | 0,3 | part | Ce qu'un cran extrême de `rigueur_replacement` ajoute ou retire à l'allure |
| `placement.distance_sprint` | 15 | m | Distance à la cible au-delà de laquelle un joueur court à pleine allure |
| `controle.delai` | 2 | pas | Temps entre l'obtention du ballon et la première décision du porteur |
| `decision.periode` | 5 | pas | Intervalle entre deux décisions du porteur |
| `vision.portee_plancher` | 15 | m | Portée de vue d'un porteur dont l'attribut `vision` vaut 0 |
| `vision.portee_etendue` | 50 | m | Ce que l'attribut `vision` ajoute à la portée de 0 à 100 |
| `vision.options_plancher` | 2 | nombre | Nombre de partenaires vus quand `vision` vaut 0 |
| `vision.options_etendue` | 8 | nombre | Ce que l'attribut `vision` ajoute au nombre de partenaires vus |
| `valeur.max` | 0,3 | part | Valeur d'un lieu collé au but adverse (carte provisoire) |
| `valeur.portee` | 100 | m | Distance au but au-delà de laquelle un lieu ne vaut que le plancher |
| `valeur.plancher` | 0,005 | part | Valeur minimale d'un lieu |
| `pression.rayon` | 4 | m | Distance en deçà de laquelle un adversaire met la pression |
| `decision.poids_risque` | 1,0 | part | Poids de la perte possible dans la note d'une option |
| `decision.part_risque` | 0,5 | part | Ce qu'un cran extrême de `risque_passe` retire ou ajoute à ce poids |
| `decision.bonus_longueur` | 0,02 | note | Bonus maximal d'une passe selon sa longueur (jeu court ou long) |
| `decision.distance_pivot` | 20 | m | Longueur de passe pour laquelle ce bonus vaut zéro |
| `decision.bruit` | 0,01 | note | Bruit maximal des notes pour une `qualite_decision` de 0 |
| `decision.bruit_pression` | 0,02 | note | Bruit maximal ajouté sous pression pour un `sang_froid` de 0 |
| `passe.reussite_base` | 0,95 | part | Réussite estimée d'une passe au sol très courte, libre |
| `passe.perte_par_metre` | 0,006 | part par m | Baisse de la réussite estimée avec la longueur |
| `passe.perte_ligne` | 0,5 | part | Baisse quand un adversaire peut atteindre la ligne de passe à temps (f de R37, lue au temps depuis la tâche 2.2f) |
| `passe.perte_pression` | 0,2 | part | Baisse quand le passeur est sous pression maximale |
| `passe.gain_technique` | 0,2 | part | Écart de réussite estimée entre un attribut `passe` de 0 et de 100 |
| `passe.couloir_ouvert` | 3 | m | Distance d'un adversaire à la ligne au-delà de laquelle la ligne est ouverte. **Depuis la tâche 2.2f, lue seulement par R27 (placement)**, plus par R37 |
| `passe.marge_ligne` | 0,3 | s | **Ajoutée le 2026-12-13, tâche 2.2f, sous R38, à coder.** Retard sur le ballon au-delà duquel un adversaire ne ferme plus la ligne (f de R37). Plus de 0 et au plus 1 ; refusée hors de cette plage. Plage prudente 0,1 à 0,5. **Sans source, point 45** |
| `passe.vitesse_estimee` | 13 | m/s | Vitesse de ballon supposée pour viser devant un partenaire en mouvement |
| `passe.lobee_distance_min` | 20 | m | Longueur à partir de laquelle la passe lobée est une option |
| `passe.lobee_reussite_base` | 0,80 | part | Réussite estimée d'une passe lobée, avant les pertes |
| `passe.lobee_perte_par_metre` | 0,005 | part par m | Baisse de la réussite estimée d'une passe lobée avec la longueur |
| `passe.lobee_perte_reception` | 0,4 | part | Baisse quand un adversaire est au point de chute |
| `passe.rayon_reception` | 5 | m | Distance au point de chute en deçà de laquelle un adversaire gêne |
| `passe.erreur_angle` | 2,0 | degrés | Écart-type de l'erreur de direction d'une passe, pour un facteur E de 1 |
| `passe.erreur_vitesse` | 0,05 | part | Écart-type de l'erreur de force d'une passe au sol |
| `passe.vitesse_arrivee` | 9 | m/s | Vitesse voulue du ballon à l'arrivée d'une passe au sol (R52). **Proposée à 9 au lieu de 12 le 2026-12-11** [AV, point 31] |
| `passe.vitesse_max` | 25 | m/s | Vitesse de départ maximale d'une passe au sol |
| `passe.lobee_facteur_erreur` | 1,5 | part | Surcroît d'erreur de direction d'un ballon lobé |
| `passe.lobee_erreur_distance` | 0,08 | part | Écart-type de l'erreur de longueur d'un ballon lobé |
| `passe.lobee_vitesse` | 15 | m/s | Vitesse horizontale d'un ballon lobé |
| `execution.part_pression` | 1,0 | part | Surcroît d'erreur sous pression maximale |
| `execution.part_course` | 0,5 | part | Surcroît d'erreur à pleine vitesse de course |
| `execution.base_technique` | 1,5 | part | Facteur d'erreur d'un attribut technique de 0 (il vaut 0,5 pour un attribut de 100) |
| `tir.distance_max` | 35 | m | Distance au-delà de laquelle le tir n'est pas une option |
| `tir.reussite_base` | 0,60 | part | Réussite estimée d'un tir à bout portant, dans l'axe, libre |
| `tir.perte_par_metre` | 0,02 | part par m | Baisse de la réussite estimée avec la distance |
| `tir.part_tirs_de_loin` | 0,4 | part | Ce qu'un cran extrême de `tirs_de_loin` retire ou ajoute à cette baisse |
| `tir.perte_angle` | 0,3 | part | Baisse quand le but est vu sous un angle fermé |
| `tir.angle_plein` | 30 | degrés | Angle de vue du but à partir duquel il n'y a plus de perte |
| `tir.perte_pression` | 0,2 | part | Baisse quand le tireur est sous pression maximale |
| `tir.perte_cone` | 0,2 | part | Baisse quand le cône de tir est plein d'adversaires |
| `tir.cone_plein` | 3 | joueurs | Nombre d'adversaires dans le cône pour la perte maximale |
| `tir.gain_technique` | 0,2 | part | Écart de réussite estimée entre un attribut `tir` de 0 et de 100 |
| `tir.valeur` | 1,0 | note | Ce que vaut un tir réussi dans la note |
| `tir.cout_echec` | 0,05 | note | Ce que coûte un tir raté dans la note |
| `tir.bonus_role` | 0,05 | note | Bonus de l'option tir pour un cran extrême du curseur `tir` |
| `tir.marge_poteau` | 1,0 | m | Distance entre le point visé et le poteau |
| `tir.hauteur_visee` | 1,0 | m | Hauteur du point visé |
| `tir.vitesse_plancher` | 18 | m/s | Vitesse d'un tir pour un attribut `tir` de 0 |
| `tir.vitesse_etendue` | 10 | m/s | Ce que l'attribut `tir` ajoute à la vitesse du tir |
| `tir.erreur_angle` | 4 | degrés | Écart-type de l'erreur de direction d'un tir, pour un facteur E de 1 |
| `tir.erreur_hauteur` | 3 | degrés | Écart-type de l'erreur d'élévation d'un tir, pour un facteur E de 1 |
| `tir.rayon_contre` | 0,5 | m | Distance à la trajectoire en deçà de laquelle un joueur contre le tir |
| `tir.rebond_contre` | 3 | m | Distance à laquelle le ballon s'arrête après un contre |
| `tir.eventail_contre` | 180 | degrés | Ouverture de l'éventail, centré sur la direction du tireur, dans lequel le ballon contré repart (R55). Ajoutée à la reprise : c'était un nombre en dur |
| `centre.largeur_min` | 20 | m | Écart à l'axe à partir duquel le centre est une option |
| `centre.hauteur_min` | 80 | m | Distance à son but à partir de laquelle le centre est une option |
| `centre.distance_but` | 9 | m | Distance entre le but adverse et le point visé par le centre |
| `centre.reussite_base` | 0,30 | part | Réussite estimée d'un centre sans personne dans la zone |
| `centre.gain_partenaire` | 0,15 | part | Hausse par partenaire dans la zone visée |
| `centre.perte_adversaire` | 0,05 | part | Baisse par adversaire dans la zone visée |
| `centre.rayon_zone` | 8 | m | Rayon de la zone visée |
| `centre.bonus_role` | 0,03 | note | Bonus de l'option centre pour un cran extrême du curseur `centre` |
| `conduite.distance` | 5 | m | Distance évaluée devant le porteur |
| `conduite.angle_lateral` | 45 | degrés | Écart des deux directions de conduite de côté |
| `conduite.perte_fermeture` | 0,6 | part | Baisse quand un adversaire barre le chemin |
| `conduite.perte_pression` | 0,3 | part | Baisse quand le porteur est sous pression maximale |
| `conduite.espace_libre` | 4 | m | Distance d'un adversaire au chemin au-delà de laquelle le chemin est libre |
| `conduite.bonus_role` | 0,01 | note | Bonus de l'option conduite pour un cran extrême du curseur `conduite` |
| `conduite.part_vitesse` | 0,8 | part | Part de sa vitesse maximale qu'un joueur garde balle au pied |
| `temporisation.perte_pression` | 1,0 | part | Baisse de la réussite estimée de la temporisation sous pression maximale |
| `temporisation.usure` | 0,01 | note par seconde | **Proposée le 2026-12-12 (point 41), pas encore dans le fichier.** Ce que la note de la temporisation perd par seconde de possession au-delà du délai (sous R45). Plage de 0 à 0,05 ; 0 éteint la règle |
| `temporisation.delai_usure` | 30 | pas | **Proposée le 2026-12-12 (point 41), pas encore dans le fichier.** Possession sans usure (sous R45). Plage de 28 à 100 ; sous 28, S40 change |
| `degagement.pression_min` | 0,5 | part | Pression à partir de laquelle le dégagement est une option |
| `degagement.note` | 0,02 | note | Note fixe de l'option dégagement |
| `degagement.distance` | 45 | m | Longueur visée d'un dégagement |
| `degagement.erreur_angle` | 10 | degrés | Écart-type de l'erreur de direction d'un dégagement |
| `dribble.distance` | 2,0 | m | Distance à un adversaire en deçà de laquelle le dribble est une option |
| `dribble.angle_devant` | 90 | degrés | Angle dans lequel un adversaire est « devant » le porteur |
| `dribble.distance_gagnee` | 4 | m | Distance gagnée au-delà de l'adversaire si le dribble passe |
| `dribble.reussite_base` | 0,45 | part | Réussite estimée d'un dribble à attributs égaux |
| `dribble.poids_attributs` | 0,6 | part | Poids de l'écart entre `dribble` et `tacle` dans cette estimation |
| `dribble.bonus_role` | 0,01 | note | Bonus de l'option dribble pour un cran extrême du curseur `dribble` |
| `controle.rayon` | 1,0 | m | Distance à laquelle un joueur peut jouer le ballon |
| ~~`controle.reussite_base`~~ | ~~0,95~~ | part | **Retirée le 2026-12-13, tâche 2.2g (sous R59), à coder.** Remplacée par `controle.rate_base` |
| ~~`controle.perte_vitesse`~~ | ~~0,02~~ | part par m/s | **Retirée, tâche 2.2g.** Remplacée par `controle.hausse_vitesse` |
| `controle.vitesse_facile` | 14 | m/s | Vitesse de ballon jusqu'à laquelle le contrôle n'est pas plus dur. Depuis la tâche 2.2g, sert aussi à la surprise S (R59) |
| ~~`controle.perte_pression`~~ | ~~0,15~~ | part | **Retirée, tâche 2.2g.** Remplacée par `controle.hausse_pression` |
| ~~`controle.perte_interception`~~ | ~~0,25~~ | part | **Retirée, tâche 2.2g.** Remplacée par le manque de préparation et `controle.rate_surpris` |
| ~~`controle.perte_rebond`~~ | ~~0,10~~ | part | **Retirée, tâche 2.2g.** Remplacée par `controle.facteur_aerien` |
| `controle.hauteur_rebond` | 0,2 | m | Hauteur au-dessus de laquelle le ballon « n'est pas au sol » |
| ~~`controle.gain_technique`~~ | ~~0,2~~ | part | **Retirée, tâche 2.2g.** Remplacée par `controle.part_technique` |
| ~~`controle.rebond`~~ | ~~2~~ | m | **Retirée, tâche 2.2g.** Remplacée par `controle.vitesse_gardee` et `controle.deviation` |
| `controle.rate_base` | 0,005 | part | **Ajoutée le 2026-12-13, tâche 2.2g, sous R59, à coder.** Chance de rater un contrôle facile (ballon au sol, lent, joueur libre et prêt, `controle` 50). De 0 à 0,2 ; refusée hors de cette plage. Source « probable » : Wyscout, passe simple, 0,27 à 0,83 % |
| `controle.facteur_aerien` | 5 | part | **Ajoutée, tâche 2.2g.** Multiplie la chance de rater quand le ballon est à plus de `controle.hauteur_rebond` du sol. De 1 à 20. Source « probable » : Wyscout, passe haute contre passe simple, 5,3 à 7,7 fois |
| `controle.hausse_vitesse` | 0,25 | part par m/s | **Ajoutée, tâche 2.2g.** Ce que chaque m/s au-dessus de `controle.vitesse_facile` ajoute au multiplicateur de vitesse. De 0 à 1. **Sans source, point 46** |
| `controle.hausse_pression` | 2 | part | **Ajoutée, tâche 2.2g.** Ce que la pression maximale ajoute au multiplicateur de pression (2 : trois fois plus de ratés). De 0 à 10. **Sans source, point 46** |
| `controle.rate_surpris` | 0,5 | part | **Ajoutée, tâche 2.2g.** Chance de rater d'un joueur touché par un ballon rapide au pas même de la frappe, avant toute réaction. De 0 à 1. **Sans source, point 46** |
| `controle.part_technique` | 0,5 | part | **Ajoutée, tâche 2.2g.** Ce que l'attribut `controle` ajoute (à 0) ou retire (à 100) au multiplicateur de technique. De 0 à 1. **Sans source, point 46** |
| `controle.vitesse_gardee` | 0,3 | part | **Ajoutée, tâche 2.2g.** Part de sa vitesse horizontale que le ballon garde après un contrôle raté. De 0 à 1. **Sans source, point 46** |
| `controle.deviation` | 30 | degrés | **Ajoutée, tâche 2.2g.** Écart-type de la déviation du ballon après un contrôle raté. De 0 à 30. **Sans source, point 46** |
| `controle.delai_apres_echec` | 5 | pas | Temps pendant lequel un joueur ne peut pas retenter un contrôle |
| `controle.delai_passeur` | 5 | pas | Temps pendant lequel le dernier joueur à avoir touché le ballon ne peut pas le contrôler |
| `controle.rayon_surpris` | 0,4 | m | **Ajoutée le 2026-12-12 (sous R58, point 43), à coder à la tâche 2.2, étape 3.** Rayon de contact de R58 pour un joueur encore surpris par la frappe (ballon « dans les jambes »). Plage de 0 à `controle.rayon` ; refusée hors de cette plage. À `controle.rayon`, règle d'aujourd'hui |
| `anticipation.reaction_moyenne` | 0,7 | s | **Remplace `anticipation.reaction_max` (0,6) le 2026-12-13, tâche 2.2e, sous R57, à coder.** Réaction d'un joueur d'anticipation 50 : R = `reaction_moyenne` + `reaction_ecart` × (1 − 2 n(anticipation)). Plus de 0 et au plus 2 ; refusée hors de cette plage. Source « probable » : fiche `recherche/tactique/03-passes-coupees-en-route.md`, repère 1 |
| `anticipation.reaction_ecart` | 0,1 | s | **Ajoutée le 2026-12-13, tâche 2.2e.** Ce que l'anticipation retire (à 100) ou ajoute (à 0) : 0,6 à 0,8 s. De 0 à `reaction_moyenne` ; refusée hors de cette plage. À 0,3 avec une moyenne de 0,3 : règle d'avant (non-régression). **Sans source, point 44** |
| `chasse.marge_lobee` | 1,0 | s | Retard toléré pour qu'un adversaire aille disputer un ballon lobé |
| `chasse.marge_attente` | 0,1 | s | Avance minimale, en temps lancé avec freinage, pour qu'un joueur attende le ballon au lieu de l'attaquer (R57, variante 2.1e ; aussi le ballon en l'air de 2.1d si la recommandation est retenue). Plage de 0 à 1 ; une valeur négative est refusée. Proposée le 2026-12-12 par `calculs/course_sol.py` (à confirmer) |
| `chasse.k_interception` | 1 | joueurs | **Ajoutée le 2026-12-12 (sous R57, « Au plus k adversaires », point 42), à coder à la tâche 2.2, étape 3. Valeur de départ : 1, choisi par Raphaël le 2026-12-12 (« un seul, le plus rapide »).** Nombre maximal d'adversaires que R57 envoie vers une passe au sol. Entier de 1 à 10 ; refusé hors de ce domaine. À 10, filtre éteint, règle d'aujourd'hui |
| `remise.distance_adverse` | 9 | m | Distance tenue par les adversaires sur une remise en jeu [Q4] |
| `remise.delai` | 50 | pas | Temps minimal entre un ballon mort et sa remise en jeu [Q4] |
| `remise.allure` | 0,6 | part | Allure du joueur qui va chercher et rapporte le ballon mort (R93, R94), et allure de replacement de tous après un but (R95) [Q4]. Ajoutée à la reprise. Valeur mise à jour le 2026-12-11 : ce tableau portait encore 0,3, alors que le fichier de réglages porte 0,6 depuis l'avis de Raphaël (point 26) |
| `hors_terrain.marge` | 6 | m | Distance, derrière chaque ligne, de la limite où s'arrêtent le ballon sorti et le joueur qui va le chercher (R91, R9). Ajoutée le 2026-12-11 [AV, point 32] |
| `hors_terrain.profondeur_filet` | 2 | m | Profondeur du filet derrière la ligne de but (R92). Ajoutée le 2026-12-11 [AV, point 32] |
| `engagement.rayon_rond` | 9,15 | m | Rayon du rond central : distance tenue par l'équipe qui n'engage pas sur un coup d'envoi (R5, R95). Ajoutée le 2026-12-11 [AV, point 34] |
| `gardien_provisoire.avancee` | 2 | m | Distance entre le gardien provisoire et le centre de son but |
| `gardien_provisoire.vitesse` | 5 | m/s | Sa vitesse maximale, pour tous ses déplacements (R68), son temps d'accès (R57) et la part de course de ses gestes (R51). Lue par le code depuis la tâche 2.1b |
| `gardien_provisoire.acceleration` | 4 | m/s² | Son accélération |
| `gardien_provisoire.allure` | 1,0 | part | Allure à laquelle il suit sa cible devant le but (R68). Ajoutée à la reprise |
| `gardien_provisoire.portee` | 1,2 | m | Ce qu'il couvre sans bouger |
| `gardien_provisoire.vitesse_plongeon` | 4 | m/s | Ce qu'il couvre en plus par seconde de vol du tir |
| `gardien_provisoire.reaction` | 0,35 | s | Temps de vol pendant lequel il ne bouge pas encore |
| `gardien_provisoire.delai_relance` | 30 | pas | Temps pendant lequel il garde le ballon avant de relancer |
| `gardien_provisoire.niveau` | 50 | points d'attribut | Niveau de tous ses attributs pour ses passes ; plage de 0 à 100, comme un attribut de joueur |
| `defense.rayon_sortie` | 8 | m | Distance au porteur en deçà de laquelle un défenseur peut sortir sur lui |
| `defense.part_sortie` | 0,5 | part | Ce qu'un cran extrême de `effort_pressing` ajoute ou retire à ce rayon |
| `defense.periode` | 5 | pas | Intervalle entre deux désignations du défenseur |
| `defense.cadrer_base` | 0,25 | note | Note de base de l'option cadrer |
| `defense.cadrer_danger` | 1,0 | part | Poids de la valeur du lieu du porteur dans cette note |
| `defense.distance_cadrage` | 2,0 | m | Distance à laquelle le défenseur se tient du porteur |
| `defense.couper_base` | 0,20 | note | Note de base de l'option couper une ligne de passe |
| `defense.couper_valeur` | 2,0 | part | Poids du gain de valeur que la passe coupée offrirait à l'adversaire |
| `defense.portee_coupe` | 5 | m | Distance à une ligne de passe en deçà de laquelle le défenseur peut la couper |
| `defense.presser_base` | 0,30 | note | Note de base de l'option presser |
| `defense.presser_curseur` | 0,15 | note | Ce qu'un cran extrême de `effort_pressing` ajoute ou retire à cette note |
| `defense.presser_par_metre` | 0,02 | note par m | Baisse de cette note avec la distance au porteur |
| `defense.presser_ballon_libre` | 0,3 | note | Hausse quand l'adversaire ne tient pas le ballon (contrôle raté) |
| `defense.part_couverture` | 0,5 | part | Part du chemin faite par le joueur qui couvre |
| `marquage.rayon` | 8 | m | Distance en deçà de laquelle un adversaire est marqué |
| `marquage.distance` | 2 | m | Distance entre le marqueur et l'adversaire, côté but |
| `marquage.part_base` | 0,3 | part | Part du chemin faite vers le point de marquage au cran 3 de `serrage_marquage` |
| `axe.distance_danger` | 25 | m | **SANS SOURCE, point 47. Pas encore dans `agents.json`.** Distance du ballon au centre du but en deçà de laquelle l'équipe qui défend protège l'axe (R97) ; 0 coupe R98 à R101 |
| `axe.part_interieur` | 0,5 | part | **SANS SOURCE, point 48.** De combien le défenseur désigné se décale vers l'intérieur : 0, il vise le centre du but ; 1, le poteau opposé (R98) |
| `axe.part_resserrement` | 0,3 | part | **SANS SOURCE, point 49.** Part de l'écart en largeur à la ligne ballon-but que chaque joueur retire quand le ballon est à 16,5 m ou moins du but (R99) |
| `axe.rayon_fermeture` | 8 | m | **SANS SOURCE, point 50.** Écart à la ligne de tir en deçà duquel un défenseur vient s'y placer (R100) |
| `axe.nombre_fermeurs` | 2 | joueurs | **SANS SOURCE, point 50.** Nombre de défenseurs, en plus du désigné et du couvreur, qui viennent sur la ligne de tir (R100) |
| `axe.part_cone` | 0,5 | part | **SANS SOURCE, point 50.** Part de la demi-largeur du but, de chaque côté du centre, que les fermeurs ferment (R100) |
| `axe.distance_couverture` | 4 | m | **SANS SOURCE, point 51.** Distance entre le point de cadrage et le couvreur, sur la ligne ballon-but (R101) |
| `axe.marge_entree` | 3 | m | **SANS SOURCE, point 54 (tour 2). Pas encore dans `agents.json`.** Profondeur de la bande d'entrée : R98, R100 et R101 montent de 0 à leur plein effet entre `axe.distance_danger` et cette distance moins la marge (R97) ; 0 rend l'entrée brusque |
| `axe.recul_max` | 1 | m | **SANS SOURCE, point 55 (tour 2). Pas encore dans `agents.json`.** De combien un fermeur peut descendre vers son but sous sa position visée (R100) ; borne le recul de la ligne de hors-jeu. Tour 3 : au-delà, il ne fait que la part du trajet qui le fait reculer d'autant |
| `tacle.distance` | 1,5 | m | Distance au porteur en deçà de laquelle un tacle est possible |
| `tacle.seuil` | 0,50 | part | Chance estimée à partir de laquelle un défenseur tacle |
| `tacle.part_agressivite` | 0,20 | part | Ce que l'agressivité maximale retire à ce seuil |
| `retard.distance_couverture` | 8 | m | **SANS SOURCE, point 59. Pas encore dans `agents.json`.** Distance au porteur en deçà de laquelle un partenaire placé côté but « couvre » le défenseur désigné et lui permet de tacler (R102). Choisie au-dessus des 6 m du couvreur de R101 |
| `retour.marge` | 2 | m | **SANS SOURCE, point 63. Pas encore dans `agents.json`.** De combien, derrière le ballon, la cible d'un défenseur battu est ramenée tant qu'il est en retour (R103) |
| `lecture.ecart_evident` | 0,02 | note | **SANS SOURCE, point 64. Pas encore dans `agents.json`.** Avance lue, sur toute autre option du porteur, à partir de laquelle une passe au sol est « évidente » pour un défenseur (R104). Raisonnement : deux fois `decision.bruit`, l'écart que le bruit d'un porteur sans pression ne peut jamais renverser. 0 ou plus ; refusée si négative |
| `lecture.bruit` | 0,02 | note | **SANS SOURCE, point 66. Pas encore dans `agents.json`.** Erreur de lecture d'un défenseur à 0 d'`anticipation`, par note (± 0,01 à 50, 0 à 100) (R104). 0 : tout le monde lit juste. 0 ou plus ; refusée si négative |
| `lecture.chance_intuition` | 0,05 | part | **SANS SOURCE, point 67. Pas encore dans `agents.json`.** Chance qu'un défenseur candidat parte sur une passe qu'il lit comme la meilleure sans qu'elle soit évidente (R104). De 0 (jamais) à 1 ; refusée hors de cette plage |
| `faute.base` | 0,10 | part | Chance de faute d'un tacle de face, agressivité neutre [Q1] |
| `faute.part_dos` | 0,15 | part | Hausse pour un tacle de dos [Q1] |
| `faute.part_agressivite` | 0,08 | part | Hausse ou baisse pour une agressivité extrême [Q1] |
| `faute.min` | 0,01 | part | Plancher de la chance de faute [Q1] |
| `faute.max` | 0,6 | part | Plafond de la chance de faute [Q1] |
| `duel_sol.base` | 0,50 | part | Chance du défenseur à attributs, angle et vitesses neutres |
| `duel_sol.poids_attributs` | 0,6 | part | Poids de l'écart entre `tacle` et `dribble` |
| `duel_sol.poids_angle` | 0,15 | part | Poids de l'angle (de face, de côté, de dos) |
| `duel_sol.angle_face` | 60 | degrés | Angle jusqu'auquel le tacle est « de face » |
| `duel_sol.angle_dos` | 120 | degrés | Angle au-delà duquel le tacle est « de dos » |
| `duel_sol.poids_vitesse` | 0,10 | part | Poids de l'écart de vitesse |
| `duel_sol.ecart_vitesse` | 4 | m/s | Écart de vitesse qui donne le poids entier |
| `duel_sol.vitesse_direction` | 0,5 | m/s | Vitesse en dessous de laquelle la direction de jeu du porteur est celle du but adverse |
| `duel_sol.duree_elimination` | 10 | pas | Temps pendant lequel un défenseur éliminé ne joue plus |
| `duel_sol.delai` | 10 | pas | Temps minimal entre deux duels au sol du même porteur |
| `duel_aerien.rayon` | 1,5 | m | Distance au ballon en deçà de laquelle un joueur dispute le duel aérien |
| `duel_aerien.base` | 0,50 | part | Chance d'un joueur dans un duel aérien à portées égales (R85). Ajoutée à la reprise : c'était un nombre en dur |
| `duel_aerien.detente` | 0,6 | m | Ce que l'attribut `detente` ajoute à la portée de 0 à 100 |
| `duel_aerien.timing` | 0,2 | m | Ce que l'attribut `timing` ajoute ou retire à la portée |
| `duel_aerien.pente` | 1,5 | part par m | Chance gagnée par mètre de portée d'avance |
| `duel_aerien.vitesse_tete` | 8 | m/s | Vitesse du ballon joué de la tête |
| `duel_aerien.portee_tete` | 15 | m | Distance en deçà de laquelle la tête vise un partenaire |
| `duel_aerien.erreur_angle` | 20 | degrés | Écart-type de l'erreur de direction d'une tête |
| `duel_aerien.distance_degagement` | 15 | m | **SANS SOURCE, point 78. Pas encore dans `agents.json`.** Longueur visée d'un dégagement de la tête (R111). Supérieure à 0 ; refusée sinon |
| `compensation.marge` | 1 | m | **SANS SOURCE, point 72. Pas encore dans `agents.json`.** De combien un défenseur doit être plus haut que le porteur pour être « dépassé » (R106). 0 ou plus ; refusée si négative |

### Sortie : les événements du journal

Le journal suit l'enveloppe du plan technique. Chaque événement porte les champs communs du contrat : `pas`, `genre`, `joueur` (son numéro), `position`, `issue`. Cette spécification y ajoute `equipe` (« A », « B » ou vide), parce que les deux équipes peuvent avoir les mêmes numéros. Le plan technique laisse les champs propres à la Conception : `equipe` est donc écrit ci-dessous **parmi les champs propres de chacun des dix-sept événements** (réponse à T5), et la demande 1 à la Technique reste posée pour qu'il entre dans l'enveloppe.

**Formes communes (réponses à P13).**
- **`equipe`** : toujours l'équipe du `joueur` quand `joueur` est rempli. Quand `joueur` est vide, la colonne dit de quelle équipe il s'agit, ou « vide ».
- **L'équipe des autres joueurs nommés.** `vise` (passe) : la même équipe que `equipe`. `perdue_par` (possession), `perdant` (duel), `victime` (faute) : l'autre équipe. `porteur` et `defenseur` (duel au sol) : ils sont toujours d'équipes opposées ; le `porteur` est de l'équipe `equipe` quand l'issue est `defenseur_elimine` ou `faute`, de l'autre quand l'issue est `ballon_gagne` ; le `defenseur` est de l'équipe opposée à celle du `porteur` (réponse à T4).
- **Un joueur d'une équipe quelconque** (`touche_par`, `contre_par`) : un objet à deux champs, `{"equipe": "B", "numero": 4}`, ou vide.
- **`sens`** : un objet à deux champs, `{"A": 1, "B": -1}`.
- **Un nom, une forme.** `point_vise` est toujours un point `[x, y]` du terrain. Le point visé d'un tir s'appelle `vise_but` : `[y, h]`, comme `franchit` (Notations).
- **`sorte`** remplace le champ propre `type` de `duel` et de `remise_en_jeu`, qui heurtait le champ `type` des lignes du journal.
- **Vide** : la valeur `null`.

- **Positions.** `[x, y]` en mètres, au centimètre, dans le repère du terrain du plan technique : x de −52,5 à +52,5, y de −34 à +34.
- **Événements à issue différée.** Une passe, un centre, un dégagement, un tir ou une conduite porte le `pas` de son début et un champ `pas_fin` : il est écrit quand son issue est connue.
- **Ordre des lignes : le journal n'est pas trié par `pas`** (contrat précisé le 2026-12-10, reprise avant 1.4c ; choix du code de 1.4a et 1.4b, accepté par le CTO sur S28). Une ligne à issue différée est écrite **dans le journal au pas de son issue** (`pas_fin`), parmi les lignes de ce pas, mais elle est **datée du pas de son début** (`pas`). On peut donc lire une ligne `passe` de `pas` 1 après une trame ou un événement de `pas` 12. Ce qui est garanti : les trames sont dans l'ordre des pas ; les lignes écrites à un même pas gardent l'ordre voulu par les règles (par exemple `hors_jeu`, `ballon_mort`, `passe`, `possession` : R62) ; pour toute ligne à issue différée, `pas` ≤ `pas_fin`, et elle est écrite avec les lignes du pas `pas_fin`. Qui lit le journal dans l'ordre du temps (la visionneuse, les mesures) **trie** : par `pas`, et à `pas` égal dans l'ordre d'écriture. Ce contrat est à reporter dans `specs/modele-de-donnees.md` et au plan technique (`tech-architecte`).
- **Aucune statistique.** Le journal ne compte rien : il écrit les événements. Tout total se calcule à partir d'eux.
- **Colonne « Moteurs ».** « Commun » : l'événement existe aussi dans le moteur de repli par zones, où toute position est donnée à la zone près. « Agents seulement » : l'événement, ou le champ nommé, n'existe que dans le moteur à agents.

| `genre` | `joueur` | `position` | `issue` (valeurs possibles) | Champs propres : type et plage | Moteurs |
|---|---|---|---|---|---|
| `debut_de_periode` | vide | vide | `periode_1`, `periode_2` | `equipe` : vide ; `sens` : objet `{"A": …, "B": …}`, chaque valeur +1 (attaque vers les x croissants) ou −1 ; `engagement` : A ou B | Commun |
| `fin_de_periode` | vide | vide | `periode_1`, `periode_2` | `equipe` : vide. Écrit au pas où la période s'arrête, juste après `ballon_mort` (R66) | Commun |
| `phase` | vide | le ballon | `relance`, `attaque_placee`, `phase_arretee` : la phase de l'équipe en possession (l'autre est en `bloc_defensif`) | `equipe` : celle en possession | Commun |
| `possession` | celui qui obtient le ballon ; vide sur une remise | le ballon | La cause : `interception` (contrôle réussi d'une passe, d'un centre ou d'un dégagement adverse que personne n'avait touché), `tacle` (duel au sol gagné), `ballon_libre` (contrôle réussi d'un ballon déjà touché depuis sa frappe : contrôle raté, tête, tir contré), `gardien` (arrêt ou prise du gardien provisoire), `remise` (ballon mort rendu à l'autre équipe) | `equipe` : celle qui gagne le ballon (celle du `joueur` quand il est rempli) ; `perdue_par` : numéro du dernier porteur de l'autre équipe, vide au coup d'envoi d'une période | Commun |
| `passe` | le passeur | le départ | `recue`, `interceptee`, `contree`, `sortie`, `hors_jeu`, `sans_suite` (R60) | `equipe` : celle du passeur ; `vise` : numéro du partenaire visé, de la même équipe, vide si la passe vise un point ; `point_vise` : [x, y] ; `trajectoire` : `sol` ou `lobee` ; `remise` : `non`, `coup_d_envoi`, `touche`, `six_metres` ou `coup_franc` ; `arrivee` : [x, y], lieu du premier contact ou de la sortie ; `touche_par` : objet `{"equipe", "numero"}` du premier joueur à toucher le ballon, vide en cas de sortie ou de `sans_suite` ; `pas_fin` | Commun. `point_vise` : agents seulement |
| `centre` | le centreur | le départ | Comme `passe` | Comme `passe`, sans `vise` ; `remise` vaut toujours `non` | Commun. `point_vise` : agents seulement |
| `degagement` | le joueur | le départ | Comme `passe`, sauf `hors_jeu` | Comme `centre` | Commun. `point_vise` : agents seulement |
| `controle` | celui qui tente | le joueur | `reussi`, `rate` | `equipe` : celle du joueur ; `nature` : `reception` (le ballon vient d'un partenaire), `interception` (il vient d'un adversaire, en mouvement), `ballon_libre` (ballon à l'arrêt) | Agents seulement |
| `conduite` | le porteur | le départ | `terminee` | `equipe` : celle du porteur ; `arrivee` : [x, y] ; `pas_fin` (une seule ligne par conduite : R61) | Commun |
| `tir` | le tireur | le lieu du tir | `cadre`, `non_cadre`, `contre`, `sans_suite` (R55, R56) | `equipe` : celle du tireur ; `vise_but` : [y, h] en mètres, y écart au centre du but avec le signe des Notations, h hauteur ; `franchit` : [y, h], point où la trajectoire franchit ou aurait franchi la ligne de but (y sans limite, h à partir de 0), vide si elle ne la coupe jamais (R54) ; `contre_par` : objet `{"equipe", "numero"}` du contreur, vide sinon ; `pas_fin` | Commun. `vise_but` et `franchit` : agents seulement |
| `arret` | le gardien provisoire | le gardien | `capte` | `equipe` : celle du gardien | Commun |
| `but` | le dernier joueur à avoir touché le ballon | le point de la ligne franchi | `valide` | `equipe` : celle du `joueur`, comme partout ; `pour` : A ou B, l'équipe qui marque (ce n'est pas celle du `joueur` quand un défenseur a touché le ballon en dernier) | Commun |
| `duel` | le vainqueur | le lieu du duel | Au sol : `ballon_gagne` (le défenseur gagne), `defenseur_elimine` (le porteur gagne), `faute` (le porteur obtient le coup franc : il est noté vainqueur). Aérien : `tete_gagnee` | `equipe` : celle du vainqueur ; `sorte` : `sol` ou `aerien` ; `perdant` : numéro, de l'autre équipe ; `porteur` et `defenseur` : numéros dans un duel au sol, leur équipe se déduit de l'issue (voir « Formes communes ») ; `null` tous les deux dans un duel aérien, jamais omis ; `declencheur` : `tacle`, `dribble`, `tacle_et_dribble` ou `tete` | Commun |
| `faute` [Q1] | le fautif | le lieu | `coup_franc` | `equipe` : celle du fautif ; `victime` : numéro, de l'autre équipe | Commun |
| `hors_jeu` | le joueur signalé | sa position au pas de la frappe | `coup_franc` | `equipe` : celle du joueur signalé | Agents seulement |
| `ballon_mort` | le dernier joueur à avoir touché le ballon ; vide en fin de période | le lieu de la sortie ou de l'infraction | `touche`, `sortie_de_but`, `but`, `faute`, `hors_jeu`, `fin_de_periode` | `equipe` : celle du `joueur`, vide en fin de période ; `equipe_remise` : A ou B ; vide en fin de période | Commun |
| `remise_en_jeu` | le tireur | le ballon | `jouee` | `equipe` : celle du tireur ; `sorte` : `coup_d_envoi`, `touche`, `six_metres` ou `coup_franc` | Commun |

Les lignes `trame` (une par pas) sont « agents seulement ». Pour chaque joueur, cette spécification a besoin qu'elles portent sa position, son motif de déplacement et le geste qu'il tente ; pour le ballon, sa position, sa hauteur, son état (`tenu`, `libre`, `mort`) et le numéro du porteur (demande à la Technique). La `trame` porte les positions réelles, pas les positions visées.

L'en-tête du journal doit porter en plus, pour que la visionneuse et les mesures, qui ne lisent que le journal, puissent travailler (demandes 12 à 14 à la Technique) : pour chaque équipe, le numéro de son gardien, les numéros de sa ligne défensive et de son meneur (R22), les numéros de sa ligne du milieu (R90) ; et les trois valeurs `valeur.*`.

**Ce que le journal permet de calculer, sans rien d'autre** (besoins de la Recherche notés par le plan technique) :

| Besoin | D'où il se calcule | Moteurs |
|---|---|---|
| Longueur de chaque passe | `passe.position` et `passe.arrivee` ; longueur voulue : `passe.position` et `passe.point_vise` | Au mètre : agents seulement. À la zone : commun |
| Passe dans le jeu ou sur une remise | `passe.remise` | Commun |
| Issue de chaque passe | `passe.issue` | Commun |
| Lieu de chaque tir | `tir.position` | Au mètre : agents seulement |
| Endroit où le tir franchit ou aurait franchi la ligne | `tir.franchit` | Agents seulement |
| Tir cadré, non cadré, contré par un joueur de champ | `tir.issue`, `tir.contre_par` | Commun |
| Position des joueurs à chaque passe et à chaque tir | La `trame` du même `pas` (et celle de `pas_fin`) | Agents seulement |
| Type et vainqueur de chaque duel | `duel.sorte`, `duel.joueur`, `duel.equipe`, `duel.issue` | Commun |
| Lieu et cause de chaque changement de possession | `possession.position`, `possession.issue` | Lieu au mètre : agents seulement. Cause : commun |
| Temps pendant lequel le ballon est en jeu | La somme des intervalles entre chaque `remise_en_jeu` et le `ballon_mort` suivant | Commun |
| Possession de chaque équipe, en temps [Q3] | Pendant le ballon en jeu, le temps écoulé entre deux `possession` (ou depuis la `remise_en_jeu`), attribué à l'équipe en possession | Commun |
| Possession de chaque équipe, en passes (autre option de Q3) | Le compte des `passe` par `equipe` | Commun |
| Fautes [Q1] | Les événements `faute` | Commun |

### Ce qui est caché, ce qui est montré

- **Caché, toujours** : les attributs des joueurs, les notes des options, les réussites estimées, les tirages. Ni la visionneuse ni le tableau ne les affichent.
- **Montré à Raphaël, dans l'outil de diagnostic seulement** : les positions, les événements, les motifs de déplacement, les réglages tactiques des deux équipes, la liste des réglages non lus, l'empreinte.
- Rien de tout cela n'est un écran du jeu.

## Ce que le joueur voit

À ces étapes, il n'y a pas d'écran de jeu. Raphaël voit trois choses, toutes produites à partir du journal.

- **Dans le terminal**, après `./simu match --graine N` : le moteur, le scénario, la graine, le nombre de pas et d'événements, l'empreinte, et la liste des réglages tactiques non lus.
- **Dans la visionneuse en pastilles**, après `./simu rejouer --graine N` ou `./simu situation <nom> --graine N` : les vingt-deux pastilles et le ballon ; l'état du ballon ; l'horloge de jeu effectif, qui s'arrête pendant un ballon mort ; la phase de chaque équipe ; la liste des événements, où chaque ligne se lit en mots (« passe du 7 vers le 10, au sol, reçue ») ; le motif de déplacement d'un joueur quand on le désigne ; les calques des zones, de la ligne défensive et de la valeur du terrain ; le bandeau « GARDIEN PROVISOIRE ».
- **Dans le tableau**, après `./simu lot --matchs N` : les lignes VERT ou ROUGE de la liste des tests (écrite par l'Équilibreur), et sous le tableau la ligne « anomalies techniques », attendue à 0.

Ce que Raphaël ne voit pas : aucun attribut, aucune note d'option, aucune réussite estimée. Aucune estimation n'est affichée, donc personne dans le staff n'en signe : le retour d'après-match signé par l'adjoint (chapitre 6, « Comprendre ce qui s'est passé ») est hors de ces étapes.

## Ce que font les clubs adverses

Il n'y a pas d'« adversaire » dans le moteur : il y a deux équipes, et les mêmes règles pour les deux.

- Les règles R1 à R90 s'appliquent à l'équipe A et à l'équipe B, avec les mêmes valeurs de réglage. Aucune valeur n'est propre à une équipe.
- Les deux équipes reçoivent leurs réglages tactiques dans le même format et par la même porte. Le moteur ne sait pas laquelle est dirigée par un humain.
- Les vingt-deux joueurs décident sur le même état du terrain (R1) : l'ordre dans lequel on les interroge ne favorise personne. Les égalités entre deux équipes se tranchent par tirage (Notations).
- Les joueurs des deux équipes connaissent les positions avec la même exactitude et sont limités par la même règle de vision (R33).
- Les équipes changent de côté à la mi-temps et se partagent les coups d'envoi (R5). Le gardien provisoire est le même des deux côtés (R73).
- Comment un entraîneur adverse choisit sa tactique (chapitre 6, « Les adversaires ») n'est pas du ressort du moteur de match : c'est hors périmètre.

## Trois exemples chiffrés

Ils se refont à la main avec les valeurs de départ. Les positions sont données dans le repère de l'équipe A, qui attaque vers u = 105. Tous les attributs valent 50 (n = 0,5), tous les curseurs sont au cran 3.

### Exemple 1, cas courant : une passe au milieu du terrain

Le porteur A7 est en (50 ; 0), immobile, en attaque placée. Ses partenaires A10 en (65 ; 8) et A6 en (55 ; 18) sont immobiles. L'adversaire B6 est en (52,4 ; −1,8). Personne d'autre à portée.

1. Pression sur A7 (R35) : B6 est à 3,0 m ; 1 − 3,0 / 4 = 0,25.
2. Valeurs (R34). A7 : à 55 m du but adverse, V = 0,3 × 0,45² = 0,0608 ; à 50 m du sien, Vadv = 0,3 × 0,50² = 0,0750. A10 : à 40,79 m, V = 0,3 × 0,5921² = 0,1052 ; à 65,49 m du but de A, Vadv = 0,3 × 0,3451² = 0,0357. A6 : à 53,14 m, V = 0,3 × 0,4686² = 0,0659 ; à 57,87 m, Vadv = 0,3 × 0,4213² = 0,0532.
3. Passe au sol vers A10 (R37) : d = 17,0 m. B6 est à 2,72 m de la ligne de passe ; f = 1 − 2,72 / 3 = 0,094. p = 0,95 − 0,006 × 17,0 − 0,5 × 0,094 − 0,2 × 0,25 = 0,751. Note (R36, w = 1) = 0,1052 × 0,751 − 0,249 × 0,0357 = **0,0701**.
4. Passe au sol vers A6 : d = 18,68 m. Le point de la ligne le plus proche de B6 est le porteur lui-même, à 3,0 m : f = 0. p = 0,95 − 0,112 − 0 − 0,05 = 0,788. Note = 0,0659 × 0,788 − 0,212 × 0,0532 = **0,0406**.
5. Passes lobées : non évaluées (moins de 20 m). Bonus de longueur (R39) : Lg = 0, donc 0. Tir : non évalué (55 m > 35 m). Centre, dégagement : hors conditions.
6. Conduite (R44), V(A7) et Vadv(A7) comme ci-dessus.
   - Vers le but, D = (55 ; 0) : B6 est à 1,8 m du chemin ; fD = 1 − 1,8 / 4 = 0,55 ; p = 1 − 0,6 × 0,55 − 0,3 × 0,25 = 0,595 ; V(D) = 0,3 × 0,50² = 0,0750 ; note = 0,0750 × 0,595 − 0,405 × 0,0750 = **0,0143**.
   - À droite, D = (53,54 ; 3,54) : B6 est à 2,97 m du chemin ; fD = 0,258 ; p = 1 − 0,155 − 0,075 = 0,770 ; V(D) = 0,0703 ; note = 0,0703 × 0,770 − 0,230 × 0,0750 = **0,0370**.
   - À gauche, D = (53,54 ; −3,54) : B6 est à 0,42 m du chemin ; fD = 0,894 ; p = 1 − 0,536 − 0,075 = 0,389 ; note = 0,0703 × 0,389 − 0,611 × 0,0750 = **−0,0185**.
7. Temporisation (R45) : p = 1 − 1,0 × 0,25 = 0,75 ; note = 0,0608 × 0,75 − 0,25 × 0,0750 = **0,0268**.
8. Bruit (R48) : au plus 0,01 × 0,5 + 0,02 × 0,25 × 0,5 = 0,0075 par note. L'écart entre les deux meilleures notes est de 0,0295, plus du double : **A7 passe à A10 quel que soit le tirage** (R49).
9. Exécution (R51, R52) : E = (1 + 1,0 × 0,25) × (1 + 0) × (1,5 − 0,5) = 1,25. Avec z1 = +0,8 : erreur de direction = 0,8 × 2,0 × 1,25 = +2,0 degrés. Un angle positif tourne vers la gauche du passeur (Notations) : B6, en v = −1,8, est à gauche de la ligne de passe, donc l'erreur rapproche le ballon de lui. Avec z2 = 0 : vitesse de départ = racine(12² + 2 × 1,5 × 17,0) = racine(195) = 13,96 m/s.
10. Trajet (refait à la reprise, P1) : le ballon parcourt 17 m en (13,96 − 12) / 1,5 = 1,31 s, soit 14 pas (R12), et arrive à 12 m/s, à 17 × sin(2,0°) = 0,59 m de A10, à sa gauche : dans son rayon de contrôle, sans qu'il bouge. Distance de B6 à la trajectoire : B6 est à 3,0 m de A7, à un angle de arcsin(2,72 / 3,0) = 65,0 degrés de la ligne voulue ; la ligne réelle a tourné de 2,0 degrés vers lui, il reste 63,0 degrés, soit 3,0 × sin(63,0°) = 2,67 m (et non 2,76 m, valeur de la première version, qui tournait à l'envers). Le ballon passe au plus près de B6 dès son premier pas, quand B6 n'a pas encore réagi (réaction 0,3 s) : il ne peut pas le toucher. L'issue ne change pas.
11. Contrôle (R59) : ballon à 12 m/s (pas plus de 14), aucune pression sur A10 ; ~~p = 0,95~~ **p = 0,995 (tâche 2.2g : chance de rater 0,005)**. Avec U = 0,40 : réussi.
12. Journal : une ligne `passe` (joueur 7, équipe A, `vise` 10, `trajectoire` `sol`, `remise` `non`, issue `recue`, longueur d'environ 17 m entre `position` et `arrivee`), puis une ligne `controle` (joueur 10, nature `reception`, issue `reussi`).

### Exemple 2, cas limite : un tir à 16 mètres, à un centimètre de la barre et à trois centimètres du gardien

Le tireur A10 est en (89 ; 0), à 16 m du centre du but, immobile, sans pression, cône de tir vide. Le gardien provisoire B est sur l'axe, à 2 m de son but (R68).

1. Estimation (R40, R41) : θ = 2 × arctan(3,66 / 16) = 25,77 degrés. p = 0,60 − 0,02 × 16 − 0,3 × (1 − 25,77 / 30) = 0,60 − 0,32 − 0,042 = 0,238. Note = 1,0 × 0,238 − 0,05 × 0,762 = 0,200.
2. Point visé (R42) : le gardien est sur l'axe, égalité, donc poteau de droite : v = 3,66 − 1,0 = +2,66 m dans le repère du tireur, soit y = −2,66 dans le journal (A a le `sens` +1) ; h = 1,0 m. Vitesse du tir (R54) : 18 + 0,5 × 10 = 23 m/s. E = 1 × 1 × 1 = 1.
3. Direction sans erreur : arctan(2,66 / 16) = 9,44 degrés à droite de l'axe, c'est-à-dire un angle de −9,44 degrés dans la convention des Notations ; distance au sol jusqu'au point visé = 16,22 m ; élévation = arctan(1,0 / 16,22) = 3,53 degrés.
4. **Sans erreur** (z1 = 0, z2 = 0) : v = 2,66 et h = 1,00, donc `franchit` = [−2,66 ; 1,00], tir `cadre` (R56). Longueur du vol = racine(16,22² + 1,0²) = 16,25 m, durée 16,25 / 23 = 0,707 s. Portée du gardien (R69) = 1,2 + 4 × (0,707 − 0,35) = 2,626 m. L'écart est de 2,66 m, plus que 2,626 : **but, pour 3 centimètres**.
5. **Avec z1 = +0,5 et z2 = +1,0** (tirage changé à la reprise, P1 : la première version prenait z1 = −0,5 et le faisait tourner à l'envers ; avec la convention, z1 = −0,5 écarte le ballon du gardien, v = 16 × tan(11,44°) = 3,24 m, et c'est un but). Erreur de direction = +0,5 × 4 = +2,0 degrés, vers la gauche du tireur, donc vers l'axe et vers le gardien : angle = −9,44 + 2,0 = −7,44 degrés, donc v = 16 × tan(7,44°) = 2,09 m, soit y = −2,09 ; distance au sol jusqu'à la ligne = 16 / cos(7,44°) = 16,14 m ; élévation = 3,53 + 1,0 × 3 = 6,53 degrés, donc h = 16,14 × tan(6,53°) = 1,85 m. Tir `cadre`. Durée du vol = racine(16,14² + 1,85²) / 23 = 0,706 s ; portée = 1,2 + 4 × 0,3561 = 2,6245 m *(corrigé le 2026-12-10 : le texte écrivait 2,624, arrondi à la main ; valeur du programme `calculs/tir.py`, issue inchangée)* ; l'écart de 2,09 m est plus petit : **`arret`, issue `capte`**. `franchit` = [−2,09 ; 1,85]. L'exemple reste un cas limite : même tir, deux degrés d'écart, et le but devient un arrêt.
6. **Avec z1 = +0,5 et z2 = +1,7** : élévation = 3,53 + 5,1 = 8,63 degrés ; h = 16,14 × tan(8,63°) = 2,4484 m *(corrigé le 2026-12-10 : le texte écrivait 2,449, arrondi à la main ; valeur du programme `calculs/tir.py`, issue inchangée ; le journal écrit 2,45)*, au-dessus de 2,44 : tir **`non_cadre`, pour un centimètre** (8 millimètres). Le ballon sort : `ballon_mort`, issue `sortie_de_but`, puis six mètres (R63, R65).

### Exemple 3, le joueur se trompe : un bloc haut mais étiré

Un entraîneur veut récupérer le ballon haut. Il met `bloc.hauteur` au cran 5 et, croyant couvrir plus de terrain, `bloc.compacite` au cran 1. L'adversaire a le ballon au centre de la zone (3, 3), soit ub = 65,625 et vb = 0 dans le repère de l'équipe qui défend, la tactique `base-442`.

1. Photo (R21) : tu = 0 et tv = 0, donc la photo `sans_ballon` de la zone (3, 3) : u de référence + 0,6 × (65,625 − 39,375) = u de référence + 15,75. Défenseurs centraux 37,75 ; arrières latéraux 40,75 ; milieux 52,75 ; attaquants 65,75.
2. Hauteur du bloc au cran 5 (R23) : + 1 × 10. Centraux 47,75 ; latéraux 50,75 ; milieux 62,75 ; attaquants 75,75.
3. Compacité (R24) : ū = (2 × 47,75 + 2 × 50,75 + 4 × 62,75 + 2 × 75,75) / 10 = 59,95.
   - Au cran 1, facteur 1 + 0,3 = 1,3 : centraux 44,09 ; latéraux 47,99 ; milieux 63,59 ; attaquants 80,49.
   - Au cran 5, facteur 1 − 0,3 = 0,7 : centraux 51,41 ; latéraux 53,51 ; milieux 61,91 ; attaquants 71,01.
4. Alignement, à l'étape 2 (R77) : le meneur est le numéro 2, un arrière latéral. La ligne est à 47,99 au cran 1, à 53,51 au cran 5.
5. Ce que cela donne :

| | Compacité cran 1 (son choix) | Compacité cran 5 |
|---|---|---|
| Hauteur de la ligne défensive | 47,99 m | 53,51 m |
| Longueur du bloc (attaquants − ligne) | 32,50 m | 17,50 m |
| Espace entre la ligne et les milieux | 15,60 m | 8,40 m |
| Distance d'un adversaire placé au milieu de cet espace au défenseur le plus proche | 7,80 m | 4,20 m |

6. Conséquence pour une passe au sol de 15 m vers cet adversaire entre les lignes. Le ballon part à racine(144 + 45) = 13,75 m/s et met (13,75 − 12) / 1,5 = 1,17 s. Temps d'accès du défenseur le plus proche (R57, réaction 0,3 s, accélération 4 m/s², vitesse 7 m/s, seuil 7² / 8 = 6,125 m) :
   - cran 1 : x = 7,80 − 1,0 = 6,80 m ; durée = 7 / 4 + (6,80 − 6,125) / 7 = 1,85 s ; temps d'accès 2,15 s. Le receveur a **0,98 s** de liberté après l'arrivée du ballon.
   - cran 5 : x = 3,20 m ; durée = racine(2 × 3,20 / 4) = 1,26 s ; temps d'accès 1,56 s. Le receveur n'a que **0,40 s**.
7. Lecture : en étirant son bloc, l'entraîneur a aussi fait reculer sa ligne de 5,5 m et ouvert un espace de 15,6 m entre ses lignes, où l'adversaire reçoit le ballon avec une seconde d'avance. C'est l'effet C4, lu ici sur les positions. Il le verra dans la visionneuse (S06, calque de la ligne) ; les tests diront s'il se voit aussi dans les passes.

## Cas limites

- **Attribut à 0 ou à 100.** n vaut 0 ou 1 ; toutes les réussites restent entre `bornes.probabilite_min` et `bornes.probabilite_max`. `vision` à 0 : deux partenaires vus, à 15 m au plus. `anticipation` à 100 : réaction nulle.
- **Aucun partenaire vu.** Le porteur n'a pas d'option de passe. Sur une remise en jeu, il passe au partenaire le plus proche (R50). Le gardien provisoire dégage (R71).
- **Aucun adversaire sur le terrain** (situations de test). Pression nulle, lignes ouvertes (f = 0), pas de démarquage (R27 garde P0). S'il y a moins de deux adversaires, il n'y a pas de hors-jeu : la limite L de R26 vaut 105.
- **Notes égales.** L'ordre de R32 tranche (R49).
- **Ballon au-delà du centre des zones extrêmes** (u < 13,125 ou u > 91,875 ; |v| > 27,2). tu ou tv vaut 0 ou 1 : le moteur prend la photo de la zone extrême, sans extrapoler (R21).
- **Ballon exactement sur une ligne.** Il est en jeu ; il sort quand il la dépasse. Un tir qui passe exactement sur le poteau (|y| = 3,66) ou la barre (h = 2,44) est `non_cadre`.
- **Position visée hors du terrain** (bloc très haut, photo très large, marquage). Elle est ramenée sur la ligne (R29).
- **Passe de longueur nulle.** d = 0 : vitesse de départ = `passe.vitesse_arrivee`.
- **Gardien provisoire exactement dans l'axe du tireur.** Le tireur vise le poteau de droite (R42).
- **Tacle et dribble au même pas.** Un seul duel, déclencheur `tacle_et_dribble` (R81).
- **Défenseur désigné éliminé.** Il reste immobile ; un autre défenseur n'est désigné qu'à la prochaine désignation (R75).
- **Hors-jeu et interception.** Si un adversaire touche le ballon avant le joueur signalé, il n'y a pas de hors-jeu (R62).
- **Ballon lobé qui retombe hors du terrain.** Il sort au moment où sa position au sol franchit la ligne, même en l'air (R63).
- **Fin de période pendant une action.** La période s'arrête au pas exact (R4) : une passe, un centre, un dégagement ou un tir en cours reçoit l'issue `sans_suite` (R56, R60), une conduite en cours se termine (R61), puis `ballon_mort`, issue `fin_de_periode`, puis `fin_de_periode` (R66). Une période ne peut pas finir pendant un ballon mort.
- **Cas rares réglés à la reprise (P15), chacun dans sa règle.** Plusieurs adversaires à portée de dribble : R47. Tir dont la trajectoire ne coupe jamais le plan du but : R54. Deux joueurs au même pas sur un ballon à l'arrêt : R58. Contrôle raté qui renvoie le ballon hors du terrain : R59. Passeur qui retouche son propre ballon : R60. Ballon et gardien après un arrêt : R69. Partenaire « le plus proche » pour la couverture : R79. Tirage z au-delà de 3 : Notations. `perdue_par` au coup d'envoi d'une période : tableau des événements. Direction du but adverse : Notations et R27. `risque_passe` et centre : R36.
- **Pas de gardien sur le terrain** (situations de test). Le tireur vise le poteau de droite (R42) ; tout tir cadré est un but (R69).
- **Remise en jeu sans aucun partenaire sur le terrain** (situations de test). Le tireur garde le ballon : il décide comme un porteur ordinaire (R32) au lieu de R50.
- **Valeur de réglage à zéro.** `placement.rayon_liberte_max` à 0 : aucun démarquage. `remise.delai` à 0 : la remise est jouée dès que le tireur est au ballon. `ballon.roulement_base` à 0 : refusé avant le match (R12, modifié le 2026-12-11 : sans part fixe, le ballon ralentirait sans jamais s'arrêter). `decision.bruit` à 0 : le porteur choisit toujours la meilleure note.
- **Cran maximal partout.** `bloc.hauteur` et `bloc.hauteur_ligne` au cran 5 : la ligne monte de 16 m par rapport aux photos ; les cibles restent dans le terrain.
- **Fichier incomplet ou faux** (photo manquante, cran à 6, clé inconnue). Le match ne démarre pas : le module Données s'arrête avec un message qui nomme le fichier et la clé (plan technique, « Données »).
- **Réglage non lu fourni.** Le match se joue ; l'en-tête le signale (R88).

## Critères d'acceptation

Ce que Raphaël doit pouvoir constater lui-même. Rien de ceci n'est constatable aujourd'hui : aucun code n'existe.

1. `./simu match --graine 42`, lancé deux fois, affiche la même empreinte ; avec `--graine 43`, une autre.
2. `./simu rejouer --graine 42` ouvre un match en pastilles, onze contre onze, avec le bandeau « GARDIEN PROVISOIRE ». La liste des événements contient des lignes `passe`, `controle`, `tir`, `possession`, `ballon_mort`, `remise_en_jeu`, et après l'étape 2 des lignes `duel`.
3. À la fin de l'étape 1, chacune des situations S01 à S28 et S39 à S42, jouée avec la mise en place écrite dans « Mise en place détaillée des situations », montre ce que dit sa ligne du tableau. À la fin de l'étape 2, S29 à S38 aussi. Quand une ligne donne une chance (« environ 6 sur 20 »), Raphaël compte les graines : le nombre attendu est celui du calcul, et un écart de quelques unités sur vingt graines est normal.
4. Pour chacun des dix-neuf réglages lus : la situation indiquée, jouée dans ses deux variantes avec la même graine, affiche deux empreintes différentes, et la différence annoncée par sa ligne se lit sans juger à l'œil : une ligne présente dans une liste d'événements et absente de l'autre (S13, S14, S18, S19, S30, S32, S33), ou une position affichée d'une pastille désignée qui n'est pas la même (S05 à S07, S09, S10, S37). Pour les quarante photos : S04.
5. Changer un réglage non lu ne change pas l'empreinte, et l'en-tête le nomme (S39).
6. Dans tout match complet, le temps de ballon en jeu vaut exactement deux fois `match.jeu_effectif_par_periode`, et l'horloge de jeu effectif s'arrête à chaque ballon mort.
7. Les trois exemples se retrouvent dans des situations. Exemple 1 : S41, A7 passe à A10 sur les vingt graines. Exemple 2 : S42, où les lignes `tir` portent les `franchit` et les issues écrits dans le tableau, au centimètre ; ce moyen attend les « tirages imposés » de la demande 4. Exemple 3 : S05 et S06 jouées avec `bloc.hauteur` au cran 5 et le ballon déplacé en (65,625 ; 0) ; les pastilles étant immobiles au bout de quelques secondes, leur position réelle, lue dans la visionneuse en désignant une pastille, est la position visée de l'exemple, au centimètre. La `trame` ne porte que les positions réelles : il n'y a pas d'autre moyen de lire une position visée.
8. Sous le tableau de `./simu lot --matchs 1000`, « anomalies techniques » vaut 0.
9. Changer une valeur du fichier de réglages (par exemple `bloc.decalage_hauteur`) change ce qu'on voit en S05, sans toucher au code.
10. Aucun attribut, aucune note et aucune réussite estimée n'apparaît dans la visionneuse ni dans le tableau.

## Hors périmètre

| Ce qui n'est pas couvert | Où cela se trouve |
|---|---|
| Les appels (profondeur, décrochage, appui, dédoublement, poteaux), la passe dans la course d'un appel, les règles d'occupation, la surcharge, la présence dans la surface, le piège du hors-jeu | Étape 3 du chapitre 7 |
| Le plan de pressing, ses déclencheurs, le contre-pressing, la phase de transition et ses consignes, la structure de sécurité | Étape 4 |
| Les liens, les circuits, les groupes de rotation, les règles sur mesure, les variantes de photo selon le comportement adverse, le dispositif sur remises en jeu adverses | Étape 5 |
| Les coups de pied arrêtés : corners, coups francs travaillés, touches à la main, penalties, six mètres réglés | Étape 6 |
| Le vrai gardien, la propagation des changements tactiques, les interventions en cours de match, les remplacements, les finitions | Étape 7 |
| La fatigue, la confiance, les blessures, les cartons, l'avantage, la sévérité de l'arbitre, la météo, la pelouse, la courbure du ballon, la familiarité, le pied faible, l'orientation du joueur, le caractère et le score dans le poids du risque | Le chapitre 7 ne les range dans aucune étape : proposition dans « À VALIDER PAR RAPHAËL », point 8 |
| La carte de valeur précalculée par simulation | Quand le moteur complet existera (chapitre 7, « Décision du porteur ») |
| La liste des tests et leurs seuils | `specs/equilibrage/01-tests-decidables-etapes-1-2.md` (Équilibreur) |
| Le modèle de données et la relecture technique | `specs/modele-de-donnees.md` et la note en tête de ce fichier (`design-technique`) |
| Le moteur de repli par zones | Sa propre spécification, seulement si le repli est déclenché |
| Le calcul rapide des matchs non joués | Chapitre 7, après le verdict |
| L'éditeur tactique (déduction des photos, vingt rôles de départ, budget de complexité), la tactique des entraîneurs adverses | `specs/tactique/`, à venir |
| Le jour de match, les écrans, le retour d'après-match de l'adjoint | `design-match`, équipe Art et Audio, chapitres 6, 8 et 29 |

## Demandes à la Technique

Je ne touche pas à `technique/`. Voici mes réponses aux dix points « À CONFIRMER PAR LA SPÉCIFICATION » du plan technique (version 0.3), puis mes demandes.

**Réponses aux dix points.**

| Point du plan | Réponse | Détail |
|---|---|---|
| 1. Ce que chaque geste précise | Confirmé, avec deux retraits | Tableau de R87. La force est une vitesse en m/s. `CONTROLER` ne précise rien à ces étapes (pas de direction : l'orientation du joueur n'existe pas encore). `DRIBBLER` précise l'adversaire visé, pas le côté |
| 2. La colonne « Étape » | Confirmée | `CENTRER` et `DEGAGER` à l'étape 1 ; `DRIBBLER`, `TACLER`, `DISPUTER_DE_LA_TETE` à l'étape 2. À l'étape 1 seule, un ballon lobé se contrôle du pied (R89) |
| 3. `CONTROLER` et `ARRETER` | Confirmés | R58, R59, R69 |
| 4. Passe « dans la course » = point visé devant le partenaire | Confirmé | À ces étapes, le point visé tient seulement compte de la vitesse actuelle du partenaire (R37). La passe dans la course d'un appel arrive à l'étape 3, sans nouveau geste |
| 5. Un seul geste pour recevoir et pour intercepter | Confirmé | L'événement `controle` les distingue par son champ `nature` |
| 6. Cadrer, presser, couper sont des déplacements | Confirmé | Motifs `cadrage`, `pressing`, `coupe_ligne` (R76) |
| 7. Les vingt-deux décident sur le même état | Confirmé | R1. Conséquence : un tacle et un dribble au même pas font un seul duel (R81) |
| 8. Un joueur qui ne tente rien ne fait rien | Confirmé | Un tir contré par un joueur qui se trouve sur la trajectoire est un contact involontaire, donc de la physique (R55) |
| 9. Positions entre deux pas dessinées par la visionneuse | Confirmé, à faire confirmer par le CTO | R10. La physique calcule dix positions par seconde ; les contacts du ballon se calculent sur le segment du pas |
| 10. Le gardien provisoire, joueur comme les autres avec un geste réservé | Confirmé, avec trois précisions | Même physique de déplacement (R8), mais sa cible vient d'une règle à lui (R68), ses valeurs sont fixes et nommées (R73), et il ne peut pas être taclé (R71) |

**Demandes.**

1. Un champ `equipe` sur tout événement, en plus des champs communs.
2. Un champ `pas_fin` sur les événements à issue différée, et la règle d'écriture : l'événement est écrit quand son issue est connue, avec le `pas` de son début. À dire : dans quel ordre ces lignes apparaissent dans le fichier.
3. Dans chaque ligne `trame` : pour chaque joueur, sa position, son motif et le geste tenté ; pour le ballon, sa position, sa hauteur, son état et le numéro du porteur.
4. Les situations de test. L'entrée d'un match ne prévoit ni terrain réduit ni état de départ. Une situation doit pouvoir imposer : les dimensions du terrain ; une partie seulement des joueurs ; leurs positions et leurs vitesses de départ ; l'état du ballon et le porteur ; des joueurs « figés » ; un premier geste « forcé » ; un ballon ou des joueurs déplacés par la situation (S04, S08) ; une durée. Tout cela par l'entrée, sans règle cachée dans le code. Précisé à la reprise, selon les « Conventions communes » de la mise en place détaillée : un joueur « posté en P » (sa position de photo remplacée par un point) ; une cible et une allure imposées à un joueur (S01) ; une possession imposée sans porteur (S04) ; un geste forcé avec ses paramètres imposés (point visé, vitesse de départ, partenaire visé ou non), « sans erreur » ou avec des « tirages imposés » (z1, z2) ; un joueur « forcé puis figé » ; un ballon mort imposé au pas 0 avec sa remise (S14) ; un joueur « déplacé par la situation » qui garde le ballon ; la position affichée d'une pastille désignée et la hauteur du ballon dans la visionneuse.
5. La lecture stricte et les réglages non lus. Les clés des réglages non lus sont connues et obligatoires ; leur valeur peut être `null`. Une valeur non `null` est transmise au moteur sans contrôle de forme, tant que la spécification de son étape n'a pas fixé cette forme.
6. Trois flux de hasard nommés `decision`, `physique`, `arbitre`, et dans le Noyau un tirage de loi normale centrée réduite, coupé à −3 et +3.
7. Le champ `regard` d'un déplacement : écrit (vers le ballon), sans effet à ces étapes. À garder ou à repousser à l'étape 3, au choix de l'Architecte.
8. Dans la visionneuse, de quoi vérifier les règles (aucun soin graphique demandé) : l'état du ballon, l'horloge de jeu effectif, la phase, le motif d'un joueur désigné, les calques des zones, de la ligne défensive et de la valeur du terrain, la ligne « ligne défensive et meneur », le bandeau « GARDIEN PROVISOIRE ».
9. `jeu/donnees/par-defaut.json` : le scénario `base` à partir du premier match complet.
10. Les fichiers d'équipe d'essai ne portent que les dix-sept champs du tableau « Entrée : un joueur ».
11. Le fichier de réglages du moteur `agents` reçoit les 183 valeurs du tableau « Les valeurs de réglage du moteur » (179, plus les quatre ajoutées à la reprise), avec leurs unités et leurs mécanismes. Depuis la retouche du 2026-12-10 : 186, avec les trois de la demande 18.

Demandes ajoutées à la reprise (réponses à T2, T3, T6 et à P13). Toutes portent sur le journal, que la Visionneuse et les Mesures sont seules à lire.

12. **En-tête du journal, dans `equipes`, pour chaque équipe** : un champ `ligne_defensive` (liste des numéros de ses membres, R22), un champ `meneur_ligne` (un numéro, R22), un champ `ligne_du_milieu` (liste de numéros, R90). Sans eux : R22 et R90 n'ont aucun moyen de vérification, le calque de la ligne défensive n'existe pas, et le test `SOU-C4a` n'est pas calculable (T2).
13. **En-tête du journal, dans `equipes`, pour chaque équipe** : un champ `gardien` (le numéro de son gardien). Sans lui, les Mesures ne peuvent pas écarter le gardien des « joueurs de champ » : les quatre tests `EXE` ne sont pas calculables (T3).
14. **En-tête du journal** : un champ `carte_de_valeur` qui porte les trois valeurs `valeur.max`, `valeur.portee`, `valeur.plancher` utilisées par le match. Ses trois clés portent le nom de chaque valeur sans son domaine : `max`, `portee`, `plancher`. Sans lui, le calque « valeur du terrain » de la demande 8 ne peut pas être dessiné (T6). **Tranché le 2026-12-11 par `design-technique` (question laissée par le CTO) : oui, ce champ figure aussi dans l'en-tête d'un match, pas seulement d'une situation.** Raisons : le calque doit être dessiné avec les valeurs du match rejoué, que la visionneuse ne peut lire nulle part ailleurs (elle n'a que le journal) ; sans le champ, elle devrait porter une copie des trois valeurs, fausse dès que l'Équilibreur les règle ; et l'empreinte d'un match ne couvre pas l'en-tête (plan technique, « L'empreinte du match »), donc aucune empreinte ne bouge. Le plan dit aujourd'hui « l'en-tête d'un match est inchangé » : à mettre à jour par la Technique, qui choisit le moment.
15. **Noms de champs propres changés à la reprise** : `sorte` remplace `type` dans `duel` et dans `remise_en_jeu` (le plan réserve `type` aux lignes du journal) ; `vise_but` remplace `point_vise` dans `tir` ; `but` gagne le champ `pour`. Aucun journal n'existe encore : rien à convertir.
16. **Deux motifs de plus** dans la liste des motifs de déplacement : `conduite` et `temporisation` (R61, R87).
17. La demande 1 est maintenue : `equipe` est écrit parmi les champs propres de chaque événement en attendant d'entrer dans l'enveloppe.

Demande ajoutée à la retouche du 2026-12-10 (course du joueur et règles du placement). C'est la liste exacte de ce qui change pour la Technique.

18. **À faire après le premier lancement sans écart de `python3 specs/moteur-de-match/calculs/course.py`** (voir l'avertissement de S01).
    - *Réglages, `jeu/donnees/reglages/agents.json` : trois ajouts, aucune modification.* `deplacement.part_demarrage` : valeur 0.25, unité « part (nombre sans unité, en général entre 0 et 1) », mécanisme « Surcroît d'accélération à l'arrêt, et baisse égale à la vitesse maximale (R8) ». `deplacement.part_freinage` : valeur 1.5, même unité, mécanisme « Freinage maximal d'un joueur, en part de son accélération maximale (R7, R8) ». `deplacement.vitesse_arret_net` : valeur 1.2, unité « mètres par seconde », mécanisme « Vitesse à laquelle, ou en dessous de laquelle, un joueur s'arrête en un seul pas (R8) ». Le fichier passe de 183 à 186 valeurs ; la Physique en lit douze au lieu de neuf.
    - *Règles changées dans la Physique (`PhysiqueDuPas.cs`, `DeplacerLeJoueur`).* R7 : le freinage maximal. R8 : récrite en entier (limites, vitesse d'approche par boucle, arrêt net, limite d'accélération qui dépend de la vitesse, limite de freinage, pose exacte sur la cible, course sans freinage, trois réglages refusés s'ils sont impossibles). L'ancien plafond racine(2 × accélération × distance) disparaît. R9 ne change pas. Le programme `course.py`, fonctions `vitesse_d_approche` et `pas_nouveau`, donne l'ordre exact des opérations.
    - *Motif.* `impose` pour un joueur à cible imposée ou déplacé par la situation, à la place de `placement` (R87) ; aucun motif pour un joueur figé.
    - *Tests à écrire.* « Ne dépasse jamais la cible, n'en repart pas » sur S01, sa variante `vitesse` 90 et un départ lancé (7 m/s, cible à 12 m) : posé aux pas 55, 51 et 22. Le cas limite (7 m/s, cible à 3 m) : dépassement de 0,74 m, posé au pas 18. Les valeurs des tableaux de S01. Avec `deplacement.part_demarrage` à 0, l'accélération redevient de 0,4 m/s par pas à 50.
    - *Ce qui change de valeur attendue.* Les empreintes de S01 et de ses deux variantes ; S10, S32 et S34 (tâche 1.3 et étape 2) se lisent avec leurs nouveaux nombres. S02 et S03 ne changent pas ; pour S03, le test lit 0,29 m sur les trames.
    - *Règles précisées sans changement de calcul.* R1 (numérotation des pas), R4 (ce qui compte dans le jeu effectif : `tenu` ou `libre`), R18 (bornes de la marge), R88 et « Données » (les cinq curseurs « équipe en possession »).
    - *À dire dans le déplacement de la liste d'actions* (déjà demandé par le CTO à l'Architecte) : « sans freinage », pour R57.

## À VALIDER PAR RAPHAËL

Je ne tranche rien. Pour chaque question : ma proposition, l'autre option, ce que chacune change pour les tests, et les règles qui tomberaient avec l'autre option. Le reste de la spécification suit ma proposition.

### Les sept questions de la fiche de mission

**Q1. Les fautes existent-elles dès l'étape 2 ?**
- Ma proposition : oui, sous une forme minimale. Une faute ne peut naître que d'un tacle (R82). Arbitre neutre : pas de sévérité variable, pas d'avantage, pas de carton, pas de penalty. Raison : le chapitre 7 écrit que le duel « donne un ballon gagné, une faute ou un défenseur éliminé ».
- L'autre option : non. Le duel n'a que deux issues ; les fautes arrivent avec l'arbitre, plus tard.
- Pour les tests. Avec ma proposition, les fautes deviennent mesurables (événement `faute`) : l'indicateur 6 de la fiche statistiques peut être proposé comme test, et l'effet C10 peut compter les fautes. Mais le moteur ne connaît que les fautes de tacle : son total sera plus bas que le réel pour une raison connue, et l'Équilibreur devra dire si la comparaison garde un sens. Avec l'autre option, aucune mesure de fautes, et C10 se limite aux tacles et aux défenseurs éliminés.
- Tomberaient : R82, la ligne `faute` de R65, l'événement `faute`, l'issue `faute` de `duel` et de `ballon_mort`, les cinq valeurs `faute.*`, la situation S34.

**Q2. Qu'est-ce qu'un duel ?**
- Ma proposition : une confrontation directe entre deux adversaires pour le ballon, résolue en une fois, avec un vainqueur et un perdant. Deux types : au sol (un tacle ou un dribble, R81) et aérien (R85). Un seul événement par duel. Une interception, un contrôle sous pression, une course au ballon libre ou un tir contré ne sont pas des duels. C'est la définition que suggère la fiche statistiques (section 5, « Duels »).
- L'autre option : une définition large, où toute lutte pour le ballon compte (ballons libres, interceptions disputées), avec un événement par joueur.
- Pour les tests. Dans les deux cas, aucun total réel n'est comparable : la fiche statistiques dit que les fournisseurs ne comptent pas la même chose (section 1, « Les duels » ; section 6). Avec ma proposition, le type et le vainqueur sont sans ambiguïté, ce qui rend comptables les duels aériens (effet C8) et les tacles (effet C10), comme tests de sens seulement. Avec l'autre option, les totaux seraient deux à trois fois plus hauts, sans devenir comparables pour autant.
- Tomberaient ou changeraient : R81, R85, les champs de l'événement `duel`.

**Q3. La possession se compte-t-elle en temps ou en passes ?**
- Ma proposition : en temps. La possession d'une équipe est la part du temps de ballon en jeu pendant laquelle elle est « en possession » au sens de R17.
- L'autre option : en passes, la part des passes tentées.
- Pour les tests. Les définitions lues par la Recherche pour l'indicateur 5 sont en temps pour celles qui sont données (fiche statistiques, section 1, indicateur 5) : en temps, la dispersion de la possession est comparable à sa fourchette ; en passes, elle cesse de l'être. Le journal permet de calculer les deux (tableau « Ce que le journal permet de calculer ») : le choix ne coûte rien au journal.
- Tomberaient : aucune règle. R17 reste nécessaire au choix des photos. Seule la formule de la mesure change.

**Q4. Comment le ballon revient-il en jeu avant l'étape 6 ?**
- Ma proposition : des remises simplifiées (R63, R65 à R67). Touche jouée au pied ; six mètres pour toute sortie de but, donc pas de corner ; coup franc simple, donc pas de penalty ; coup d'envoi. Pendant le ballon mort, les joueurs se replacent, les adversaires se tiennent à distance, et l'horloge de jeu effectif est arrêtée.
- L'autre option : pas de ballon mort. Le ballon est donné aussitôt au joueur le plus proche de l'équipe qui y a droit, sans délai ni replacement.
- Pour les tests. Avec ma proposition, chaque passe porte le champ `remise` : les mesures de passes peuvent écarter les touches, comme le font les définitions lues par la Recherche (fiche statistiques, indicateur 1). L'absence de corners retire les tirs qui les suivent : écart connu, vers le bas, sur le volume de tirs (même fiche, section 5). Avec l'autre option, chaque sortie laisse une équipe désorganisée face au ballon : le volume de tirs et la réussite des passes seraient déformés dans un sens inconnu, et leur comparaison au réel perdrait son appui.
- Tomberaient : R50, R65, R66, R67, la partie « pas de corner » de R63, les valeurs `remise.*`, les situations S24 et S25 dans leur forme actuelle.

**Q5. Les consignes collectives sont-elles branchées à ces étapes ?**
- Ma proposition : sept le sont, chacune avec son mécanisme. À l'étape 1 : `relance.type`, `progression.largeur`, `dernier_tiers.tirs_de_loin`, `bloc.hauteur`, `bloc.hauteur_ligne`, `bloc.compacite`. À l'étape 2 : `bloc.agressivite_tacles`. Les autres sont reçues et déclarées non lues.
- L'autre option : aucune. Le moteur ne lit que les photos et les curseurs de rôle.
- Pour les tests. Avec ma proposition, deux scénarios de comparaison ne diffèrent que par une ligne du fichier de tactique, et le test prouve qu'une consigne se voit sur le terrain : c'est le cas pour C1, C4, C6, C9 et pour les effets de forme F1 à F3. Avec l'autre option : C1, C4, F1 et F2 se provoquent encore, mais en redessinant les photos, et le test prouve alors que les photos sont suivies, pas qu'une consigne marche ; C6 ne passe plus que par les curseurs de rôle ; C9 devient douteux (tableau des cinq effets) ; C5 ne change pas.
- Tomberaient : R23, R24, R25 ; dans R39 le terme r ; dans R41 le terme de la consigne ; dans R80 le terme `bloc.agressivite_tacles`.

**Q6. Quelle durée de jeu effectif pour un match ?**
- Ma proposition : une durée fixe de ballon en jeu. Chaque période s'arrête après `match.jeu_effectif_par_periode`, soit 28 minutes au départ et 56 par match ; cette valeur est prise à l'intérieur de la fourchette établie par la Recherche (fiche statistiques, section 1, « Le dénominateur »). Le temps de ballon mort ne compte pas. Cette règle fixe combien de temps on joue ; elle ne change aucun comportement et ne corrige rien.
- L'autre option : deux périodes de 45 minutes d'horloge, ballons morts compris. Le jeu effectif résulterait alors de `remise.delai`, qui est une durée arbitraire.
- Pour les tests. Avec ma proposition, les totaux par match (passes par match, tirs par match) sont mesurés sur une durée connue et constante : ils deviennent comparables aux fourchettes « par match » de la fiche, à la condition que Raphaël valide cette durée. Avec l'autre option, la durée de jeu effectif varierait d'un match à l'autre et dépendrait d'un délai sans fondement : les totaux par match cesseraient d'être comparables, et il ne resterait que les taux par minute, que la fiche classe « à vérifier ».
- Tomberaient : R4, la valeur `match.jeu_effectif_par_periode`.

**Q7. Les deux indicateurs fragiles comptent-ils ?**
- Ma proposition : oui, mais comptés à part, sous le nom « fragiles », avec le compte donné avec et sans eux. Raison : la spécification fournit ce qu'il faut pour les mesurer (le tir classé par sa seule géométrie, R54 à R56 ; la possession en temps, R17).
- L'autre option : ils ne comptent pas.
- Pour les tests. La fiche statistiques (section 2) compte cinq indicateurs établis avec eux, trois sans eux. Deux réserves viennent de cette spécification et doivent être connues avant de décider. La part de tirs cadrés dépend directement de deux valeurs de réglage (`tir.erreur_angle`, `tir.erreur_hauteur`) et de la façon dont le tireur vise (R42) : un test qu'une seule valeur suffit à faire passer au vert prouve peu. La dispersion de la possession, entre deux équipes égales aux réglages identiques, sera sans doute plus resserrée que dans le réel (raisonnement de la fiche statistiques, section 5, sans source) : un rouge y serait attendu et n'apprendrait rien.
- Tomberaient : aucune règle, aucun événement. Seul le compte de l'Équilibreur change.

### Les autres points que le doc ne tranche pas

**8. Les mécanismes que le chapitre 7 décrit sans dire à quelle étape ils arrivent.**

| Mécanisme | Ma proposition | Règle |
|---|---|---|
| Détection de la phase | Étape 1, forme minimale : relance, attaque placée, bloc défensif, phase arrêtée. La transition à l'étape 4 | R18 |
| Hors-jeu | Étape 1. Dès qu'il y a des passes, une ligne haute n'a de sens que si le hors-jeu existe | R26, R62 |
| Interception d'une passe : un adversaire court vers un ballon libre (ajouté à la reprise) | Étape 1. Sans elle, une passe ne pourrait être perdue que par une sortie, et la réussite des passes de l'étape 1 ne voudrait rien dire. L'autre option : étape 2, avec la défense ; à l'étape 1, seuls le partenaire visé et le joueur le plus proche d'un ballon arrêté courraient vers le ballon | R57 |
| Alignement de la ligne | Étape 2. La composition de la ligne se calcule dès l'étape 1 | R22, R77 |
| Marquage | Étape 2, forme minimale | R78 |
| Couverture | Étape 2, forme minimale | R79 |
| Fautes | Voir Q1 | R82 |
| Fatigue | Pas aux étapes 1 et 2. Proposée à l'étape 4 : « le pressing coûte de l'énergie » | R30, R51 |
| Familiarité | Pas aux étapes 1 et 2. Proposée à l'étape 7, avec la propagation des changements, qui dépend d'elle | R30 |
| Orientation du joueur, inertie de rotation | Proposées à l'étape 3 : « porteur face au jeu » y déclenche les appels | — |
| Confiance, blessures, cartons, avantage, sévérité de l'arbitre, météo, pelouse, courbure du ballon, pied faible, caractère et score dans le poids du risque | Proposés à l'étape 7, « finitions » | R6, R16 |

**9. Dix attributs que le chapitre 3 ne nomme pas.** Les règles ont besoin de `vitesse`, `acceleration`, `passe`, `tir`, `controle`, `dribble`, `tacle`, `taille`, `detente`, `timing`. Le chapitre 3 annonce « environ huit physiques, douze techniques » sans les nommer ; le chapitre 7 parle de vitesse maximale, d'accélération, d'« attribut technique », de taille, de détente et de sens du timing. Proposition : retenir ces dix noms. Et une échelle de 0 à 100 pour tous les attributs, que le doc ne fixe pas.

**10. L'échelle des curseurs et des consignes.** Le chapitre 6 donne cinq crans aux axes de la philosophie, mais rien pour les seize curseurs d'un rôle ni pour les consignes. Proposition : cinq crans, le troisième neutre, sauf `relance.type` (courte, mixte, longue).

**11. La carte de valeur.** Le chapitre 7 veut une carte « précalculée par simulation », ce qui suppose un moteur complet. Proposition : la formule provisoire de R34, qui ne dépend que de la distance au but.

**12. Ce que fait le rayon de liberté avant les appels.** Le chapitre 7 le cite dans le placement. Proposition : il fixe la distance dont un joueur s'écarte pour ouvrir une ligne de passe (R27). L'autre lecture : le recevoir sans le lire avant l'étape 3.

**13. Comment les consignes du bloc agissent sur les photos.** Le chapitre 7 dit que la position est « corrigée par la compacité demandée ». Proposition : `bloc.hauteur` et `bloc.hauteur_ligne` décalent les positions des photos, `bloc.compacite` resserre le bloc en longueur seulement, la largeur venant des photos (R23, R24). C'est aussi la lecture de la fiche tactique (effets F1 et F2).

**14. La géométrie des zones.** Le doc donne quatre hauteurs et cinq couloirs, sans leurs largeurs. Proposition : des bandes égales (R20). Et la relance jusqu'au premier tiers du terrain (`phase.limite_relance`).

**15. Qui forme la ligne défensive, et qui la mène.** Le chapitre 7 parle d'un « défenseur meneur » sans dire comment il est désigné. Proposition : la ligne se déduit des photos, le meneur est le membre au meilleur `placement_defensif` (R22). L'autre lecture : un réglage de plus dans l'éditeur.

**16. Les règles du gardien provisoire.** Décidé le 2026-12-10, mais ses règles n'étaient pas écrites. Proposition : R68 à R74. Il ne lit aucun attribut et ne tire rien au sort, pour ne rien préjuger du vrai gardien.

**17. Le ballon simplifié.** Le chapitre 7 décrit frottement, rebond et courbure. Proposition : frottement et rebond dès l'étape 1, pas de courbure avant l'étape 6 (R12 à R16).

**18. Cinq groupes de réglages sans étape.** `progression.tempo`, `progression.cote_prefere`, `dernier_tiers.patience`, les consignes ciblées sur l'adversaire et la gestion du match : le chapitre 7 ne dit pas quel mécanisme les exécute. Ils sont reçus et non lus ; leur étape reste à fixer.

**19. Les rôles et les photos parlent d'emplacements, pas de joueurs.** Proposition : la tactique numérote onze emplacements, et la composition dit quel joueur occupe lequel. Cela sert l'export et l'import de tactiques.

### Points ajoutés à la reprise

**20. Qui forme la ligne du milieu.** Le doc ne la définit pas ; la fiche tactique mesure l'effet C4 par les passes reçues entre la ligne défensive et la ligne du milieu. Proposition : la même méthode que pour la ligne défensive, appliquée aux joueurs de champ qui n'en sont pas membres (R90) ; avec `base-442`, les quatre milieux. L'autre option : ne pas la définir. Pour les tests : avec ma proposition, et si la Technique accepte la demande 12, le test `SOU-C4a` (passes entre les lignes) devient calculable ; sans elle, la première mesure de l'effet C4 reste hors des tests. Aucune règle du moteur ne lit cette ligne : rien d'autre ne tomberait.

**21. Le freinage d'un joueur.** Le chapitre 7 donne aux joueurs une vitesse maximale et une accélération, sans dire comment ils s'arrêtent. Telle qu'elle était écrite, R8 ne freinait pas : refaite à la main en S01, elle fait dépasser la cible de 5,7 mètres (calculé), puis revenir et la dépasser encore (estimé, non calculé). Proposition : la vitesse voulue ne dépasse pas racine(2 × accélération maximale × distance à la cible), sauf dans une course au ballon (R8, R57). L'autre option : garder R8 sans freinage ; alors aucune pastille ne se pose sur sa position, S01, S10 et S32 sont fausses, et toutes les mesures de forme du bloc (tests `EXE`) porteraient sur des joueurs qui oscillent. Ce point n'était pas dans la relecture technique : je l'ai trouvé en recalculant S01, et je le signale au lieu de le corriger en silence. **Tranché le 2026-12-10.** Raphaël a regardé S01 sur son Mac et a répondu à la carte de décision « Corriger la règle de freinage pour que le joueur s'arrête net ? » : « Oui, arrêt net sur la cible ». Le plafond racine(2 × accélération × distance) faisait dépasser la cible de 34 cm ; il est remplacé par la vitesse d'approche de R8, calculée en pas entiers. Le principe (un joueur freine et s'arrête sur sa cible) est donc validé ; la façon de le faire et ses valeurs sont au point 24.

**24. La course du joueur : démarrage plus vif, freinage plus fort, arrêt net** (ajouté le 2026-12-10 par `design-technique`, à la demande de Raphaël : « un tout petit peu plus soudaine à l'accélération, surtout au démarrage, et au freinage, surtout au moment de s'arrêter »). Le doc donne aux joueurs une vitesse maximale et une accélération, rien de plus. Proposition, écrite en R8 avec trois valeurs de départ :
- *Accélération* : un quart de plus au démarrage, un quart de moins en arrivant à la vitesse maximale (`deplacement.part_demarrage` : 0,25). Le joueur atteint sa vitesse maximale au même moment qu'avant, avec un demi-mètre d'avance.
- *Freinage* : une fois et demie plus fort que l'accélération (`deplacement.part_freinage` : 1,5). Dans S01, le joueur freine sur 3,8 m au lieu de 6.
- *Arrêt net* : en dessous de 1,2 m/s, l'allure d'un marcheur, le joueur s'arrête en un dixième de seconde (`deplacement.vitesse_arret_net`).
- L'autre option : garder l'accélération constante et le même freinage que l'accélération, avec seulement l'arrêt exact sur la cible (les trois valeurs à 0 ; 1 ; 0). La course reste alors « très régulière », ce que Raphaël a trouvé moins naturel.
- Pour les tests : aucun test de la liste ne lit la forme de la course. Les empreintes de S01 changent ; S10, S32 et S34 ont de nouveaux nombres.
- Ce que Raphaël regarde pour décider : `./simu situation S01 --graine 1` une fois la règle codée ; avant cela, les deux tableaux de S01 dans « Mise en place détaillée des situations ».

**22. Le gardien provisoire et la consigne `relance.type`.** Proposition (réponse à P8) : ses curseurs valent le cran 3, mais la consigne d'équipe `relance.type` s'applique à ses passes (R71, R73). L'autre option : il ne lit rien, et ses relances sont toujours « mixtes ». Pour les tests : avec ma proposition, les six mètres et les relances du gardien suivent la consigne, ce qui renforce l'écart mesuré par `SOU-C6a`, `SOU-C6b`, `SOU-C6c` et `NSO-C8` ; avec l'autre, ces passes, identiques dans les deux scénarios, diluent l'écart.

**23. La convention de repère et de signe des angles.** Choix de construction, écrit dans les Notations (réponse à P1) : v = −`sens` × y ; angle positif vers la gauche du joueur ; y du journal dans `vise_but` et `franchit`. Le doc ne dit rien ; l'autre convention (angle positif vers la droite) serait tout aussi valable, à condition d'être la seule.

### Points ajoutés à la reprise avant la tâche 1.4c (2026-12-10, par `design-technique`)

**25. La marge de la limite de hors-jeu** (R26, R62). Le doc dit qu'il y a un hors-jeu, pas de combien un attaquant se tient en retrait. Constat : la marge de 0,5 m ne protège que le joueur déjà reculé ; celui dont la place normale est juste derrière la ligne adverse attend que cette ligne arrive sur lui, part arrêté, et la dépasse (S08, mesuré à la tâche 1.3 : 0,30 m, sept pas, pour une ligne qui monte à 2 m/s). Depuis la tâche 1.4a, une passe frappée à ce moment est sifflée.
- *Proposition, première part : l'écriture.* « Un joueur dont la position visée dépasse L − `placement.marge_hors_jeu` vise L − `placement.marge_hors_jeu` », et un candidat de R27 est écarté au-delà de cette même limite. Le joueur commence à reculer avant que la ligne ne l'atteigne.
- *Proposition, seconde part : la valeur.* `placement.marge_hors_jeu` à **1,0 m** au lieu de 0,5. Pourquoi : un attaquant qui part arrêté prend du retard sur une ligne qui monte. Calculé à la main, pas par pas, attributs à 50, la ligne étant lue avec un pas de retard comme dans un match : retard de 0,31 m pour une ligne à 2 m/s, de 0,80 m à 3 m/s, de 1,52 m à 4 m/s. Avec la nouvelle écriture, 0,5 m tient donc jusqu'à 2,5 m/s environ, 1,0 m jusqu'à un peu plus de 3 m/s (un bloc qui suit un ballon conduit), 1,5 m jusqu'à 4 m/s. Aucune marge ne couvre une ligne qui sprinte : c'est le piège du hors-jeu, étape 3. Au-delà de 1,0 m, l'attaquant perd de la profondeur sur chaque appel.
- **Ces nombres n'ont pas été calculés par un programme lancé** (leçon de la tâche 1.2a). Le programme est écrit : `python3 specs/moteur-de-match/calculs/hors_jeu.py`. Il doit d'abord retrouver la mesure du moteur (0,30 m, sept pas), puis afficher le tableau des dépassements par vitesse de ligne et par marge, et finir par « RÉSULTAT : aucun écart ». En cas de désaccord avec les nombres ci-dessus, le programme fait foi.
- *L'autre option* : ne rien changer, et compter les hors-jeu du premier match complet avant de décider.
- *Ce qui change si c'est accepté* : deux lignes de la Décision (le recul de R26, le tri des candidats de R27), une valeur ; S08 finit à 59,0 au lieu de 59,5 ; les empreintes de S08 et de tout match changent. Pour les tests : aucun test de la liste ne lit cette marge ; elle pèse sur le nombre de hors-jeu, donc sur les passes `hors_jeu` de `ETA2`.

**26. L'allure du joueur qui va remettre le ballon en jeu** (R50, R66). Avis de Raphaël à l'œil, sur son Mac : après un but, le joueur met trop de temps à aller au rond central. Proposition : `remise.allure` à **0,6** au lieu de 0,3 (un trot à 4,2 m/s au lieu d'une marche à 2,1 m/s, attributs à 50). Estimation à la main : environ 8 secondes au lieu de 14 pour 30 mètres. L'autre option : 0,7, l'allure à laquelle ses partenaires se replacent (`placement.allure_base`). La valeur n'est pas changée tant que Raphaël n'a pas répondu. Ce qu'il regarde : `./simu situation s27 --graine 1` (but puis engagement) et `./simu situation s24 --graine 1` (touche), avant et après.

**27. Question ouverte, étape 2 : le temps mis à remettre en jeu doit-il dépendre de la physionomie du match ?** Demandé par Raphaël : une équipe qui mène en fin de match prend son temps, une équipe menée se presse (score, moment). Le doc range « le caractère et le score dans le poids du risque » parmi les finitions (point 8, étape 7), et R6 interdit aujourd'hui à toute décision de lire le score ou le temps restant. Ce que cela demanderait : une exception écrite à R6, limitée à l'allure du tireur et au délai de la remise ; les valeurs qui la règlent ; un moyen pour Raphaël de la constater (la même situation rejouée avec deux scores). À noter : cela ne touche pas la règle « le moteur produit le résultat », puisque c'est un comportement des joueurs et non une correction du score ; mais le temps de ballon mort ne compte pas dans le jeu effectif (R4), donc « gagner du temps » ne raccourcirait pas le match tant que Q6 reste en l'état. Rien n'est écrit dans les règles : à trancher avant la spécification de l'étape 2.

**28. Avis à l'œil de Raphaël : « des tirs un tout petit peu plus puissants ».** Noté, sans changement : `tir.vitesse_plancher` reste à 18 m/s et `tir.vitesse_etendue` à 10 m/s (23 m/s à 50 de tir). À reprendre par l'Équilibreur avec les premiers matchs complets ; toute hausse change la durée de vol, donc la portée du gardien provisoire (R69) et les exemples 2, S16, S27 et S42.

**29. Pendant un tir, personne ne court au ballon** (R57 ; choix du code de la tâche 1.4b, accepté à titre provisoire par le CTO). La spécification ne disait pas ce que font les joueurs pendant le vol d'un tir. Chacun garde la cible de sa Décision. L'autre option : les joueurs proches suivent le tir pour jouer le rebond. Raphaël jugera à l'œil au premier match complet.

### Points ajoutés par la mission « ballon naturel » (2026-12-11, par `design-technique`)

Le doc (chapitre 7) dit « gravité, rebond amorti, frottement selon la pelouse et la météo » ; il ne donne aucune valeur, ne dit rien du ballon sorti, du filet, ni de la façon dont le ballon revient en jeu. Tout ce qui suit est donc proposé. Les nombres cités sont des estimations à la main tant que `python3 specs/moteur-de-match/calculs/ballon.py` n'a pas été lancé.

**30. Le ralentissement du ballon qui roule** (R12). Proposition : les valeurs de l'essai de roulement lu par la Recherche (0,4 + 0,17 × vitesse) plus la résistance de l'air (0,009 × vitesse²). Ce que Raphaël verra : une passe ratée lancée à 15 m/s roule 45 m au lieu de 75 ; un ballon rapide freine nettement, un ballon lent finit doucement. Réserve dite par la Recherche : une seule source, mesurée sur pelouse synthétique ; sur herbe naturelle le ballon freinerait un peu plus (fourchette proposée par la fiche : 0,5 à 0,8 pour la part fixe). L'autre option : 0,6 au lieu de 0,4, soit des distances d'arrêt plus courtes de 2 à 3 m. Ce qu'il regarde : `./simu situation S02 --graine 1`, puis un match.
- *L'air sur le ballon en l'air : non, pour l'instant.* Les passes lobées (R13) et les tirs (R54) gardent leur vitesse en vol. Les freiner demanderait de recalculer la frappe pour que le ballon retombe encore au point visé, et changerait tous les tirs (S16, S27, S42, exemple 2) pour un écart qu'on ne voit guère sur un vol d'une seconde. À reprendre avec la courbure, étape 6 (point 17).

**31. La vitesse d'arrivée d'une passe au sol** (R52). Avec le nouveau ralentissement, garder 12 m/s à l'arrivée obligerait à frapper bien plus fort qu'aujourd'hui (16,9 m/s au lieu de 13,75 pour 15 m), et la passe irait en moyenne à 14,5 m/s, plus vite que les passes réelles mesurées (11 à 12,4 m/s en moyenne). Proposition : **9 m/s** à l'arrivée. Les frappes restent proches de celles d'aujourd'hui (13,6 m/s pour 15 m), la vitesse moyenne tombe dans la mesure réelle, et le ballon arrive plus doux au receveur. L'autre option : garder 12. Conséquence à suivre par `design-equilibrage` et `design-tactique`, non jugée ici : la fin de course étant plus lente, un adversaire proche du receveur a un peu plus de temps pour couper ; `passe.vitesse_estimee` (13 m/s, R37) reste à relire.

**32. Le ballon sorti et le filet** (R91, R92). Proposition : le ballon sorti roule jusqu'à s'arrêter, et au plus jusqu'à une limite placée à 6 m des lignes (les panneaux du bord du terrain) ; le filet est profond de 2 m. Les autres options : une limite à 4 m (terrain plus serré), ou aucune limite (le ballon peut rouler 30 m dehors et il faut aller le chercher). Ce qu'il regarde : `./simu situation S24 --graine 1` (touche), `S25` (tir à côté), `S27` (but).

**33. Comment le ballon revient** (R93, R94). Proposition : le joueur qui doit faire la remise va chercher le ballon et le rapporte, en trottinant (`remise.allure`) ; après un but, le gardien le sort du filet et l'envoie au sol vers le rond central. Aucun hasard nouveau. Coût, à dire franchement : une touche prend 8 à 10 secondes au lieu de 5 à 6 quand le ballon a roulé loin ; ce temps ne compte pas dans le temps de jeu (R4), mais il allonge le match à regarder. Les autres options : (a) après un but, pas de renvoi, le tireur va lui-même au filet et porte le ballon au centre, plus simple d'une règle mais plus de 20 secondes ; (b) un second ballon donné au bord du terrain, plus rapide, mais deux ballons à l'écran et un changement du contrat du journal ; (c) une allure plus vive pour aller chercher le ballon. Point voisin non traité, hors de la mission : après un arrêt du gardien, un contre ou un contrôle raté, le ballon fait encore un saut de 1 à 3 mètres en un pas (R55, R59, R69).

**34. L'engagement** (R95). Proposition, comme la loi du jeu : le coup d'envoi n'est joué que lorsque chacun est dans sa moitié et l'adversaire hors du rond central (9,15 m) ; après un but, tout le monde se replace au trot (`remise.allure`, 0,6), quel que soit le réglage tactique de replacement. Durée : 12 à 18 secondes entre le but et le coup d'envoi, contre 5 aujourd'hui. Les autres options : l'allure 0,7 de `placement.allure_base` (un peu plus vite) ; ou laisser chaque joueur à son allure tactique (un joueur au cran 1 de `rigueur_replacement` mettrait plus de 20 secondes). Rappel du point 27 : la demande « plus ou moins vite selon le score » reste ouverte et heurte R6.

**35. La mi-temps** (R96). Proposition : le moteur ne change pas (aucun pas entre les périodes) ; la page affiche un panneau « Mi-temps » avec le score, 3 secondes ou jusqu'à un clic, puis reprend avec les équipes déjà en place de l'autre côté. L'autre option : faire jouer au moteur la sortie et le retour des joueurs, ce qui ajoute des règles pour rien à ce stade.

### Points ajoutés par la tâche 2.0a (2026-12-11, par `design-technique`)

Le doc (chapitre 7) nomme le défenseur face au porteur, le marquage, la couverture, le tacle et le duel de la tête ; il ne dit pas comment ils s'enchaînent d'un dixième de seconde à l'autre. Les quatre points ci-dessous sont des propositions, écrites sous les règles pour que le code puisse commencer ; chacune se juge en regardant une situation, une fois la tâche citée construite.

**36. Le défenseur qui sort sur le porteur** (R75, R76). Proposition : l'équipe choisit ce défenseur dès qu'un adversaire tient le ballon, le rechoisit dès que le ballon change de pieds, et sinon toutes les demi-secondes ; entre deux choix, il garde son idée (cadrer, couper, presser) et suit le porteur pas à pas. Si personne n'est assez près, on ne regarde à nouveau qu'une demi-seconde plus tard. Pendant un arrêt de jeu, personne ne sort sur le joueur qui va faire la remise. L'autre option : rechoisir à chaque dixième de seconde, plus réactif, mais deux défenseurs peuvent alors se relayer sans cesse sur le porteur. Ce que Raphaël regarde : `./simu situation s29 --graine 1` et `./simu situation s31 --graine 1` (tâches 2.2a et 2.3c).

**37. Marquer et couvrir** (R78, R79). Propositions : (a) deux joueurs peuvent marquer le même adversaire, rien ne les répartit avant l'étape 4 ; (b) un défenseur de la ligne qui couvre un partenaire ne se décale qu'en largeur, pour que la ligne reste droite ; l'autre option le laisse aussi monter ou descendre, et la ligne se casse ; (c) on marque aussi pendant un arrêt de jeu. Ce qu'il regarde : `s37-serrage-5`, `s38`, puis un match (tâche 2.2b).

**38. Après un duel au sol** (R81, R84). Propositions : (a) un joueur qui vient de disputer un duel, comme porteur ou comme défenseur, n'en dispute pas d'autre pendant une seconde ; le doc ne parle que du porteur, et sans cela celui qui vient de perdre le ballon pourrait le reprendre par un tacle un dixième de seconde plus tard ; (b) le défenseur éliminé freine et s'arrête, il ne se fige pas d'un coup ; il laisse passer un ballon qui lui arrive dessus ; (c) si le porteur dribble un adversaire au moment où un autre le tacle, seul le tacle compte. Ce qu'il regarde : `s31-force`, `s33-force` (tâche 2.3a), puis `s31` sur plusieurs graines.

**39. Le duel de la tête** (R85). Propositions : (a) il y a aussi un duel sur un ballon qui redescend après un rebond, tant qu'il est au-dessus d'un mètre ; l'autre option : seulement avant le premier rebond, et ce ballon n'est alors jouable par personne pendant qu'il est en l'air ; (b) un attaquant signalé hors-jeu qui va disputer le ballon de la tête est sifflé avant le duel. Ce qu'il regarde : `s35` (tâche 2.4).

**40. La course vers un ballon au sol** (R57, variante 2.1e ; ajouté le 2026-12-12). Raphaël a choisi « même règle que le ballon long ». Ce qui reste à confirmer, c'est ce qu'il verra.
- *La proposition* : le joueur estime son arrivée en comptant sa course du moment. Il attend (il freine et se pose sur la trajectoire) s'il peut y être au moins un dixième de seconde avant le ballon (`chasse.marge_attente` = 0,1 s). Sinon, il attaque.
- *Ce que ça donne* (**corrigé le 2026-12-12**) : le point visé est le premier où il peut être quand le ballon arrive. J'avais prévu qu'il attaquerait le plus souvent : c'est faux. La première version du code l'a fait attendre 611 fois sur 840, surtout parce qu'un joueur déjà près du point mais lancé ailleurs comptait comme « arrivé ». La retouche compte son élan. Il attend s'il peut se poser sur la trajectoire avant le ballon et y rester, sinon il attaque. La proportion sera mesurée par la tâche de code ; je n'en prévois aucune.
- *L'autre option* : le receveur d'une passe va au point où la passe lui est adressée et l'y attend dès qu'il peut y être en avance. Il « viendrait » moins au-devant du ballon, et un adversaire couperait plus souvent devant lui. C'est une nouvelle règle de jeu, à demander à `design-tactique`.
- *Ce qu'il regarde* : `./simu rejouer --graine 42`, aux minutes que la tâche de code de la retouche indiquera. La minute 0:12 n'existe plus. Deux choses à voir : un défenseur qui presse près de la trajectoire ne s'arrête plus à côté du ballon, emporté par son élan ; et un receveur en avance se pose sur la trajectoire et attend.
- *Mesure de la première version, match 42* : 15 → 40 buts et 63 → 118 tirs, avec plus d'interceptions qu'avant (561 → 689) mais 37 % de temps en moins passé à courir pour couper. À revoir après la retouche, avant de juger.

**41. Le porteur qui garde le ballon sans fin** (R45, usure de la temporisation ; ajouté le 2026-12-12 par `design-technique`, sur la consigne du CTO). Sur la graine 18, un défenseur garde le ballon devant son but pendant 19 minutes. Le défenseur adverse reste planté sur sa ligne de passe, et personne ne bouge. Le doc ne dit pas combien de temps un joueur peut garder le ballon.
- *La proposition* : plus un joueur garde le ballon, moins « attendre » lui paraît bon. Pendant 3 secondes rien ne change ; ensuite, attendre perd un peu de valeur chaque seconde (0,01). Quand attendre devient pire que sa meilleure autre idée, il la joue. Le compteur part du moment où il a reçu le ballon. Il ne repart pas à zéro s'il fait quelques pas balle au pied.
- *Ce que ça donne* (calcul, à confirmer par le CEO) : dans la situation qui reproduit le blocage, le joueur garde le ballon de 5 à 8 secondes, puis repart balle au pied en biais. Sans la règle, il ne bouge pas jusqu'à la mi-temps.
- *L'autre option* : faire presser le défenseur quand le porteur ne bouge plus depuis un moment. C'est plus spectaculaire, mais ça ne marche que si un défenseur est assez près pour sortir. Elle peut s'ajouter plus tard, comme règle de jeu, par `design-tactique`.
- *Ce qu'il regarde* : `./simu situation s43 --graine 1`, une fois la règle codée. Le 4 de A attend, puis repart ; dans la variante `blocage-sans-usure`, il ne bouge jamais. Puis la graine 18 rejouée : le 4 ne reste plus figé.
- *Ce qui change ailleurs* : tous les matchs, car tout porteur qui garde le ballon plus de 3 secondes est concerné. Les empreintes changent, dont celle de la graine 42. S40 ne change pas.
- *À la graine 18 rejouée* (calcul sur les vraies positions, à confirmer par le CEO) : le 4 garde le ballon 4 à 6 secondes, puis passe ou repart balle au pied.

**42. Combien de défenseurs vont sur une passe ?** (R57, « Au plus k adversaires » ; ajouté le 2026-12-12 par `design-technique`, sur la consigne du CTO). Aujourd'hui, sur une passe au sol, presque tout le bloc adverse court vers le ballon.
- *La proposition* : **un** défenseur, le premier que le ballon peut atteindre. Les autres gardent leur place et leur marquage. Valeur de départ : **1, choisi par Raphaël le 2026-12-12 (« un seul, le plus rapide »)**.
- *L'autre choix* : deux. Le second suit en cas de raté. Avec un seul, une seconde vague existe déjà : si le premier se fait passer, le suivant part.
- *Pour information, sans choix à faire* : un défenseur ne court plus vers un point où le ballon n'arrivera qu'après le receveur. Dans la passe type, le receveur n'est pressé par personne au moment de la passe : le défenseur qui le marque le presse à la réception.
- *Ce qu'il regarde* : `./simu rejouer`, une fois la règle codée (tâche 2.2) : sur une passe, un seul joueur adverse (ou deux) se détache vers le ballon, et le bloc garde sa forme.

**43. Un joueur collé au passeur coupe-t-il toutes ses passes ?** (R58, « Contact d'un joueur surpris » ; ajouté le 2026-12-12 par `design-technique`, sur la consigne du CTO). Aujourd'hui, un défenseur à moins d'un mètre du porteur touche chaque passe, même jouée dans son dos : une passe sur cinq est coupée dès la frappe.
- *La proposition* : il ne coupe que la passe jouée dans ses jambes (à 40 cm), sauf s'il a une très bonne anticipation. Plus tard, le porteur pressé pourra aussi apprendre à jouer à l'opposé de son presseur (règle à venir, `design-tactique`).
- *L'autre choix* : une chance de contre tirée au hasard selon la distance.
- *Ce qu'il regarde* : `./simu rejouer`, une fois la règle codée : le presseur collé au porteur ne gagne plus le ballon à chaque passe ; les passes partent dans son dos ou à côté de lui.

**44. De combien l'anticipation raccourcit-elle la réaction ?** (R57, « Le temps de réaction », tâche 2.2e ; ajouté le 2026-12-13 par `design-technique`). Un joueur moyen part 0,7 s après avoir vu partir le ballon : c'est mesuré (fiche de la Recherche, « probable »). L'effet de l'anticipation, lui, n'a aucune source.
- *La proposition* : de 0,6 s (anticipation 100) à 0,8 s (anticipation 0), jamais moins de 0,6 s. 0,6 s est le bas de la fourchette de la fiche ; 0,8 s, à peine au-dessus de la réaction à choix mesurée (0,78 s).
- *Les autres choix* : l'anticipation ne change rien (0,7 s pour tous) ; ou un écart plus large, de 0,55 à 0,85 s.
- *Pour information* : avec des pas de 0,1 s, la proposition donne 8 pas sous 50 d'anticipation, 7 de 50 à 99, 6 à 100.
- *Ce qu'il regarde* : `jeu/donnees/reglages/agents.json`, `anticipation.reaction_ecart` (0,1) ; aujourd'hui tous les joueurs ont 50, l'écart ne joue donc pas encore dans les matchs.

**45. Le passeur qui lit la ligne au temps** (sous R38, « La ligne lue au temps », tâche 2.2f ; ajouté le 2026-12-13 par `design-technique`). Que le passeur compare le temps des défenseurs à celui du ballon est « probable » (fiche de la Recherche, repère 3). Deux choix n'ont pas de source.
- *(a) La marge* : de combien de temps un défenseur doit-il être en retard pour que le passeur juge la ligne tout à fait libre ? *Proposition* : 0,3 s (somme de trois incertitudes de 0,1 s que le passeur ne peut pas lire). *Autres choix* : 0,1 s (passeur audacieux, plus de passes coupées) ; 0,5 s (passeur prudent, plus de passes en retrait ou de conservation).
- *(b) Ce que le passeur sait des adversaires* : *proposition*, leurs vrais attributs (anticipation, vitesse, accélération), comme le défenseur désigné les lit chez ses partenaires (R75). *Autre choix* : un adversaire « moyen » (attributs à 50) pour tous, le passeur ne connaissant pas l'adversaire. Aujourd'hui tous les joueurs ont 50 : sans effet sur les matchs tant que ce n'est pas le cas.
- *Ce qu'il regarde* : `jeu/donnees/reglages/agents.json`, `passe.marge_ligne` (0,3).

**46. Le contrôle raté : six valeurs sans source et deux choix** (sous R59, « Le contrôle raté devient un geste », tâche 2.2g ; ajouté le 2026-12-13 par `design-technique`). Les données ouvertes (Wyscout) donnent la chance de rater un contrôle facile (0,5 %) et l'effet d'un ballon haut (5 fois plus). Elles ne mesurent ni la vitesse du ballon, ni la pression, ni la surprise. Le reste est donc proposé sans source.
- *(a) Jusqu'où file un ballon mal contrôlé ?* *Proposition* : il garde 0,3 fois sa vitesse et dévie de 30 degrés au plus souvent (jamais plus de 90). *Autres choix* : 0,2 (contrôle seulement « lourd », le ballon reste près) ; 0,5 (le ballon file loin). Le tableau de `calculs/controle_rate.py`, partie 3, donne les distances pour les trois.
- *(b) Vitesse et pression.* *Proposition* : un ballon à 18 m/s est deux fois plus dur qu'à 14 m/s ; un joueur serré de près rate trois fois plus qu'un joueur libre. *Autres choix* : la moitié ou le double de chacun.
- *(c) Le ballon imprévu.* *Proposition* : un joueur touché par le ballon au moment même de la frappe (dans ses jambes) le garde une fois sur deux ; ce risque fond à mesure que sa réaction s'écoule (0,7 s), et disparaît ensuite. Le défenseur qui a lu la passe et s'est placé n'est plus pénalisé. *Autres choix* : 0,8 (presque toujours un contre) ; 0,25.
- *(d) Le ballon arrêté.* *Proposition* : un joueur qui arrive sur un ballon arrêté le prend toujours. *Autre choix* : il peut le rater comme un autre ballon, mais le ballon resterait alors sous lui.
- *(e) La technique.* *Proposition* : un joueur à 0 de `controle` rate une fois et demie plus, un joueur à 100 deux fois moins qu'un joueur à 50. Sans effet aujourd'hui (tous à 50).
- *Ce qu'il regarde* : `jeu/donnees/reglages/agents.json`, les lignes `controle.*` marquées « SANS SOURCE » ; après le code, le banc d'essai (cinq lignes).

### Points ajoutés par « protéger l'axe et le but » (2026-12-13, par `design-tactique`)

Règles R97 à R101. Les comportements viennent de `recherche/tactique/04-proteger-l-axe.md` ; **aucune des neuf valeurs n'a de source** (sept au premier tour, deux au tour 2 ; la fiche ne publie aucune mesure). Chaque point se juge en regardant une situation ou la case « Cône du tir », jamais sur un total de tirs ou de buts.

**47. À partir de quelle distance du but l'équipe protège-t-elle l'axe ?** (R97) *Proposition* : quand le ballon est à 25 m ou moins du centre du but, avec un effet qui monte peu à peu et devient entier à 16,5 m (la surface). *Autres choix* : 20 m (les défenseurs réagissent plus tard, bloc plus large devant la surface) ; 30 m (ils se regroupent plus tôt, et laissent plus de place sur les côtés). *Ce qu'il regarde* : `./simu situation s50 --graine 1` et sa variante `sans-axe`.

**48. Le défenseur qui sort sur le porteur près de la surface** (R98). Deux choix. *(a)* Il se place toujours entre le porteur et le but, sans chercher à couper une passe ni à se jeter sur le porteur ; il tacle encore si le porteur vient à portée. L'ordre « fermer, retarder, puis presser » est une déduction de la Recherche, écrit dans aucune source. *Autre choix* : garder les trois options d'aujourd'hui (il peut alors quitter la ligne du but pour couper une passe). *(b)* Il se décale vers l'intérieur pour laisser le couloir : *proposition*, à mi-chemin entre le centre du but et le poteau opposé (à 2 m du porteur, cela fait 20 à 30 cm : peu visible à l'écran). *Autres choix* : 0 (plein axe du but) ; 1 (poteau opposé). *Ce qu'il regarde* : `./simu situation s49 --graine 1`.

**49. De combien le bloc se resserre** (R99). *Proposition* : chaque joueur retire 30 % de son écart en largeur à la ligne ballon-but quand le ballon est dans la surface. *Autres choix* : 15 % ou 50 % ; ou resserrer autour de l'axe du terrain plutôt qu'autour de la ligne ballon-but (plus proche des mots des sources, mais le latéral du côté du ballon s'éloignerait du ballon). *Ce qu'il regarde* : `s50`, puis un match : ballon devant la surface, les joueurs des côtés rentrent.

**50. Les défenseurs qui viennent sur la ligne de tir** (R100). *Proposition* : les deux défenseurs les plus proches de la ligne ballon-but, s'ils en sont à 8 m ou moins et plus près de leur but que le ballon, viennent s'y placer en entier, chacun sur une moitié du but. Conséquences à accepter ou non : *(a)* ils lâchent leur marquage (un attaquant peut se retrouver seul pour une passe en retrait) ; *(b)* la ligne défensive n'est plus droite près de son but (un fermeur qui recule remet des attaquants en jeu). *Autres choix* : un seul fermeur ; trois ; un rayon de 5 m ; ou des fermeurs qui ne bougent que de côté, la ligne restant droite (moins de corps près du tireur). « Fermer l'angle » est une déduction, pas une phrase des sources. *Ce qu'il regarde* : `s50` ; puis `./simu rejouer --graine 42`, case « Cône du tir ».

**51. Le couvreur** (R101). *Proposition* : il se tient 4 m derrière le point de cadrage, sur la ligne ballon-but, donc à 6 m du porteur ; près de la surface, cette règle remplace la couverture d'aujourd'hui (qui vise la place quittée, à mi-chemin). *Autres choix* : 3 m (plus serré, deux défenseurs battus d'un seul dribble) ; 6 m (plus loin, il arrive tard si le premier est battu). *Ce qu'il regarde* : `./simu situation s51 --graine 1`.

**52. Pas de temps de réaction sur ces placements.** Le bloc suit le ballon sans délai, comme tout le placement d'aujourd'hui (R21) ; le délai de 0,7 s ne vaut que pour « partir vers le ballon » (R57). *Proposition* : ne rien ajouter (un délai sur la fermeture de l'axe n'a aucune source, fiche 04, question 5). *Autre choix* : le même délai de 0,7 s avant qu'un fermeur ne parte.

**53. Aucun réglage du joueur ne pilote cette défense de l'axe.** R97 à R101 sont un comportement de base, identique pour toutes les équipes. *Proposition* : en rester là pour l'instant. *Autre choix, pour plus tard* : une consigne collective (par exemple « densité devant le but ») qui ferait varier le nombre de fermeurs ou le resserrement ; elle ne sera proposée que si le chapitre 6 la porte.

Points 54 à 57 : ajoutés au tour 2 (réponses à la relecture de `design-technique`). **Aucune de ces quatre réponses n'a de source chiffrée.**

**54. Comment l'équipe entre dans cette défense** (R97). Sans rien, un défenseur changeait de cible de près de 6 m pour 10 cm de ballon à 25 m du but, et hésitait si le ballon restait là. *Proposition* : l'effet monte peu à peu sur 3 m (nul à 25 m, entier à 22 m). *Autres choix* : monter sur toute la distance jusqu'à la surface (plus doux, mais à 20 m les défenseurs ne sont qu'à mi-chemin de la ligne de tir) ; une marge comme pour les phases de jeu (on entre à 25 m, on ne sort qu'à 27 m : plus de va-et-vient, mais le changement de cible reste brusque). *Ce qu'il regarde* : en match, un ballon qui circule vers 25 m du but : les défenseurs glissent, ils ne font pas d'allers-retours.

**55. Jusqu'où un défenseur peut reculer pour fermer la ligne de tir** (R100). Ballon sur le côté, un central descendait de 3,6 m derrière sa ligne, et remettait en jeu tous les attaquants sur cette profondeur. *Proposition* : 1 m au plus ; si la ligne de tir est plus loin derrière lui, il ne fait que le début du chemin (1 m de recul) et reste près de sa place et de son marquage (la ligne monte et descend d'un seul tenant, G5). *Autres choix* : 0 (seuls les défenseurs déjà à la bonne hauteur viennent sur la ligne de tir) ; 2 m ; pas de limite (texte du premier tour). *Retouche du tour 3, à valider aussi* : ballon sur le côté, un central ne glisse plus de 6,6 m vers le ballon pour se poser sur la ligne de tir (ce que faisait le texte du tour 2) : il bouge de moins de 1 m, et reste devant son but ; le tir d'un ballon excentré est fermé par celui qui sort et par celui qui le couvre. *Autre choix* : garder le glissement (plus de corps entre le ballon et le but, mais le centre de la surface se vide ; aucune source ne le décrit). *À savoir* : le couvreur (R101), lui, n'est pas limité : il se tient 4 m derrière celui qui sort, même si cela le met sous sa ligne et fait reculer le hors-jeu. *Autre choix* : lui donner la même limite. *Ce qu'il regarde* : en match, ballon sur un côté près de la surface, le tracé de la ligne défensive : pas de central isolé loin derrière les autres.

**56. À quelle allure les défenseurs viennent fermer** (R100, R101). *Proposition* : l'allure de replacement d'aujourd'hui (R28 : 70 % de leur vitesse au cran 3, pleine vitesse si la cible est à plus de 15 m), comme pour la couverture existante ; aucune source ne dit autre chose. *Autre choix* : pleine vitesse dès qu'ils ferment la ligne de tir ou couvrent près du but, comme le défenseur qui sort. *Ce qu'il regarde* : `./simu situation s50 --graine 1` : les deux centraux mettent environ 2 secondes à se poser ; à lui de dire s'ils « trottinent ».

**57. Coup franc près du but** (R97). *Proposition* : pendant que le ballon est arrêté, le bloc se resserre et les défenseurs viennent déjà sur la ligne ballon-but (sans s'approcher à moins de la distance réglementaire) ; personne ne sort ni ne couvre avant la remise. *Autre choix* : ne rien faire pendant l'arrêt (texte du premier tour) : les défenseurs partent au moment où le coup franc est joué, et le tireur peut tirer but ouvert. Il n'y a pas de mur : les coups de pied arrêtés viennent plus tard. Les touches ne sont jamais concernées (trop loin du but). *Ce qu'il regarde* : en match, un coup franc à 20 m : avant la remise, des pastilles de l'équipe qui défend sont entre le ballon et le but.

### Points ajoutés par « retarder avant de tacler, revenir côté but » (2026-12-13, par `design-tactique`)

Règles R102 et R103. Les comportements viennent de `recherche/tactique/05-jeu-de-tete-tacle-compensation.md` (questions 2 et 3) et de la fiche 04 ; **aucune des deux valeurs n'a de source**, et la fiche 05 juge elle-même « faible » ce qui touche à la couverture et au dernier défenseur. Chaque point se juge en regardant une situation, jamais sur un nombre de tacles.

**58. Quand un défenseur a-t-il le droit de tacler ?** (R102 ; c'est le point (c) de la fiche 05.) *Proposition* : seulement si un partenaire le couvre, ou s'il est le dernier défenseur ; sinon il reste devant le porteur et attend. Le troisième déclencheur des sources, la « touche lourde » (le ballon qui s'éloigne du pied), n'est pas écrit : dans le moteur le ballon d'un porteur ne quitte jamais son pied pendant une conduite ; le seul ballon qui s'échappe est le contrôle raté, et le défenseur y court déjà. *Autres choix* : garder le tacle d'aujourd'hui (dès 1,5 m) ; ou demander plus tard à la Technique un ballon qui s'éloigne du pied pendant la conduite, pour pouvoir écrire la touche lourde. *Ce qu'il regarde* : `./simu situation s53 --graine 1` et ses deux variantes.

**59. À quelle distance un partenaire « couvre »-t-il ?** (R102) *Proposition* : placé plus près de son but que le porteur, et à 8 m ou moins de lui (le couvreur près de la surface se tient à 6 m). *Autres choix* : 6 m (il faut un soutien très proche : moins de tacles) ; 10 m (un soutien lointain suffit : plus de tacles). *Ce qu'il regarde* : `s53`, variante `couvert`.

**60. Le dernier défenseur s'engage.** (R102) Une seule source le dit, à propos d'une seule action (« simply has to make a challenge »). *Proposition* : le suivre : sans personne derrière lui, il tacle dès qu'il est à portée et croit en sa chance, comme aujourd'hui. *Autre choix* : lui aussi retarde, et ne s'engage que lorsque le porteur arrive près de la surface (à 25 m du but). *Ce qu'il regarde* : `s53`, variante `dernier` ; puis en match, un attaquant parti seul face au dernier défenseur.

**61. L'agressivité ne fait pas sauter l'attente.** (R102) Le réglage d'agressivité continue d'abaisser le seuil du tacle et d'augmenter les fautes ; il ne permet pas de tacler sans couverture. *Proposition* : en rester là (aucune source ne lie les deux). *Autre choix* : au cran 5, le défenseur tacle même sans couverture (« s'engager » contre « rester debout ») ; à ne retenir que si le chapitre 6 le porte. *À savoir* : ~~un joueur qui presse sans soutien vient se coller au porteur sans tacler, et peut se faire dribbler~~ (corrigé au tour 4 : il s'arrête à 2 m, point 81). *Ce qu'il regarde* : en match, un pressing haut : le premier presseur gêne, il ne se jette pas.

**62. Où revient le défenseur battu ?** (R103) *Proposition* : après sa seconde d'arrêt, il court (pleine vitesse) et se replace derrière le ballon en gardant son couloir ; il peut aussi reprendre le rôle de couvreur ou venir fermer l'axe, par les règles existantes. *Autres choix* : venir sur la ligne ballon-but, 6 m derrière le ballon (plus de corps devant le but, mais il s'y retrouve au même point que le couvreur) ; ou seulement courir vers sa place habituelle, sans la ramener derrière le ballon. *Ce qu'il regarde* : `./simu situation s54 --graine 1` et sa variante `sans-retour`.

**63. De combien derrière le ballon, et jusqu'à quand ?** (R103) *Proposition* : 2 m derrière le ballon ; le retour s'arrête dès que l'adversaire qui l'a battu n'a plus le ballon (passe, tir, perte). *Autres choix* : 0 m (à hauteur du ballon) ou 4 m ; ou un retour qui dure tant que l'adversaire garde le ballon, même après une passe (il court plus longtemps ; c'est aussi le sujet de la ligne 22, le défenseur battu sans duel, pas encore écrite). *Ce qu'il regarde* : `s54` ; puis en match, après un dribble réussi : le défenseur passé repart en courant vers son but.

### Points ajoutés par « anticiper une passe » (2026-12-13, par `design-tactique`)

Règles R104 et R105, ligne 8 de `principes-etape-2.md`. Le comportement vient de `recherche/tactique/07-anticiper-la-passe.md`. **Aucune des trois valeurs n'a de source** ; la fiche dit elle-même que la fréquence, la part d'erreurs et le coût d'une erreur n'ont été trouvés nulle part. Chaque point se juge en regardant une situation ou un match, jamais sur un nombre d'interceptions.

**64. Qu'est-ce qu'une passe « évidente » ?** (R104) Le moteur n'a ni tête ni pied d'appui à montrer. *Proposition* : une passe est évidente quand, pour le porteur, elle domine nettement tout ce qu'il pourrait faire d'autre (ligne ouverte, rien d'aussi bon à côté ; « un seul partenaire libre » en est le cas le plus net). Le défenseur lit pour cela ce que le porteur s'apprête à choisir, consignes et qualités du porteur comprises, avec une erreur de lecture. *Autres choix* : une lecture qui ignore les consignes adverses (le défenseur suppose un adversaire « moyen ») ; ou une règle de géométrie seule (un seul partenaire à ligne ouverte), plus simple à expliquer mais qui redit en moins bien le choix du porteur ; ou demander à la Technique une orientation du corps, pour lire de vrais signes (gros chantier). Le seuil (0,02) est sans source. *Ce qu'il regarde* : `./simu situation s55 --graine 1`.

**65. Combien de temps avant la frappe ?** (R104) *Proposition* : un dixième de seconde, le pas juste avant celui où le porteur peut frapper ; c'est dans les 80 à 160 ms que mesurent les études, et le plus court que le moteur sache faire. Le vrai gain n'est pas ce dixième : c'est de ne pas attendre 0,7 s après la frappe. *Autre choix* : deux dixièmes (au-delà de ce que mesure toute étude lue). *Ce qu'il regarde* : `s55`, image par image : la pastille de B5 bouge une image avant le ballon.

**66. De combien un bon défenseur lit-il mieux ?** (R104) Le sens est établi, l'ampleur non. *Proposition* : un défenseur à 100 d'`anticipation` lit exactement ce que le porteur a devant lui ; à 50, il se trompe d'autant que le porteur le plus brouillon hésite lui-même ; à 0, du double. Sans effet visible tant que tous nos joueurs valent 50, sinon que tous peuvent se tromper. *Autres choix* : un écart plus fort ou plus faible ; même le meilleur garde une petite erreur. *Ce qu'il regarde* : `./simu situation s56` sur cent graines, et sa variante `fort`.

**67. L'intuition.** (R104) *Proposition* : quand la passe lui paraît la meilleure sans être évidente, le défenseur part quand même une fois sur vingt. *Autres choix* : jamais (0) ; une fois sur dix ; ou une intuition qui grandit avec l'`anticipation` (aucune source ne le dit). À l'inverse, sur une passe évidente il part **toujours** s'il peut y arriver : le « parfois » de Raphaël vient de ce que peu de passes sont évidentes et peu de défenseurs bien placés. *Autre choix* : une chance de partir même quand c'est évident (par exemple trois fois sur quatre). *Ce qu'il regarde* : en match, les lignes `anticipation` du journal : cause `intuition` bien plus rare que `evidente`.

**68. Qui a le droit d'anticiper ?** (R104) *Proposition* : seulement un défenseur qui arriverait trop tard en réagissant, mais à temps en partant tout de suite (le marqueur du receveur, le joueur proche de la ligne) ; un seul par équipe et par passe ; jamais celui qui est sorti sur le porteur, ni, près de la surface, ceux qui ferment le but. Le dernier défenseur peut anticiper comme les autres. *Autres choix* : deux joueurs à la fois ; interdire au dernier défenseur de parier (plus prudent, sans source) ; autoriser aussi les fermeurs. *Ce qu'il regarde* : en match, qui part : presque toujours le marqueur du receveur.

**69. Que coûte une anticipation ratée ?** (R105) **Aucune source.** *Proposition* : le défenseur continue vers l'endroit où il attendait le ballon pendant son temps de réaction (0,7 s), comme il lui faut 0,7 s pour voir partir une passe ; puis il freine et revient. Sa place est vide pendant environ trois secondes (3,0 s dans `s56`, où il s'éloigne de 2,09 m : programme, tour 4 ; j'avais écrit deux secondes), son adversaire direct est libre. Aucune valeur nouvelle. *Autres choix* : il se corrige tout de suite (erreur presque gratuite : à écarter si l'on veut un vrai risque) ; il va jusqu'au bout de sa course avant de comprendre ; ou il est « éliminé » une seconde, immobile, comme après un dribble (plus sévère, plus visible). *Ce qu'il regarde* : `s56`, une graine où B5 part ; puis en match, ce que fait l'attaquant qu'il marquait.

**70. Le passeur qui voit le défenseur partir change-t-il sa passe ?** (R105, R37, 2.2f) *Proposition* : non. Un dixième de seconde avant de frapper, il n'a plus le temps de voir ni de changer ; il ne le découvre qu'à sa décision suivante, si le ballon est encore dans ses pieds, et il joue alors dans l'espace laissé. *Autres choix* : il renonce s'il voit le départ (l'anticipation deviendrait presque toujours fausse) ; ou seuls les très bons passeurs le voient (il faudrait une source). La feinte de passe n'existe pas dans le moteur : à ouvrir plus tard, avec une recherche. *Ce qu'il regarde* : `s55` : A7 passe quand même, et se fait couper.

### Points ajoutés par « compenser un partenaire dépassé » et « jeu de tête » (2026-12-13, par `design-tactique`)

Règles R106 à R112, lignes 22 à 25 de `principes-etape-2.md`. Les comportements viennent de `recherche/tactique/05-jeu-de-tete-tacle-compensation.md` (questions 1 et 3) et de la fiche 04. **Aucune des deux valeurs nouvelles n'a de source** ; la fiche 05 dit elle-même que « qui remplace le défenseur battu » et « quand dégager de la tête » ne sont trouvés nulle part. Chaque point se juge en regardant une situation ou un match, jamais sur un nombre de têtes, de duels ou de buts.

**71. Qui sort quand un partenaire est dépassé ?** (R106 ; c'est le point (b) de la fiche 05.) Aujourd'hui, le défenseur le plus proche du porteur sort sur lui, même s'il est derrière lui : il le poursuit, et ses partenaires placés entre le ballon et le but ne bougent pas. *Proposition* : celui qui sort est le plus proche parmi ceux qui ne sont pas dépassés ; le joueur dépassé ne sort que si personne d'autre n'est à portée. Le rayon de sortie ne change pas (il dépend du réglage d'effort de pressing) : si personne n'est à portée, personne ne traverse le terrain, le bloc recule avec le ballon. *Autres choix* : garder la règle d'aujourd'hui ; ou, quand un partenaire est dépassé, laisser un défenseur sortir de plus loin (les sources disent « get across », sans distance). *Ce qu'il regarde* : `./simu situation s57 --graine 1` et sa variante `sans-compensation`.

**72. À partir de quand un défenseur est-il « dépassé » ?** (R106) *Proposition* : quand il est à plus de 1 m plus haut que le porteur. *Autres choix* : 0 m (dès que le porteur est à sa hauteur : il change de rôle plus vite, au risque d'hésiter quand ils sont côte à côte) ; 2 m. *Ce qu'il regarde* : en match, un attaquant qui prend un défenseur de vitesse : un autre défenseur sort, le premier ne reste pas seul à courir derrière.

**73. Le défenseur de la ligne passé par le ballon court.** (R107) *Proposition* : seuls les joueurs de la ligne défensive reviennent à pleine vitesse quand le ballon est dans leur dos, jusqu'à hauteur du ballon, vers leur place dans la ligne ; les milieux et les attaquants reviennent à l'allure que règle la consigne de rigueur de replacement. *Autres choix* : tous les joueurs passés par le ballon courent (la consigne de replacement perdrait alors presque tout son effet) ; ou ramener leur cible 2 m derrière le ballon, comme pour le défenseur battu en duel (point 62). *Ce qu'il regarde* : `s57`, variante `ligne` ; puis en match, une passe dans le dos de la défense : les défenseurs repartent en courant.

**74. La ligne recule-t-elle d'elle-même quand le porteur a du temps ?** Une source dit que l'équipe « peut reculer » quand le porteur adverse n'est pas pressé et qu'un attaquant appelle dans le dos. *Proposition* : ne pas l'écrire. La hauteur de la ligne vient des photos, qui suivent déjà le ballon, et de deux réglages du joueur ; une ligne qui descendrait seule irait contre ces réglages, et aucune source ne dit de combien. *Autre choix* : la ligne descend de quelques mètres quand le porteur n'a aucune pression et qu'un attaquant est à la limite du hors-jeu ; à ne retenir qu'avec une recherche sur l'ampleur.

**75. Sur un ballon aérien disputé, les joueurs vont à sa rencontre.** (R108) Aujourd'hui ils l'attendent là où il retombe, et un centre leur arrive dans les pieds : personne ne joue jamais un centre de la tête. *Proposition* : quand un joueur de chaque équipe peut y être, chacun vise le premier endroit de la trajectoire où il peut jouer le ballon de la tête ; le mieux placé a le premier contact. Un ballon que personne ne dispute s'attend au point de chute et se contrôle du pied, comme aujourd'hui. *Autres choix* : aller à la rencontre de tout ballon haut ; ou ne rien changer et agrandir le rayon du duel (un réglage de chiffre, sans geste réel derrière). *Ce qu'il regarde* : `./simu situation s58 --graine 1` et sa variante `sans-regle`.

**76. Un joueur seul sous un ballon disputé le joue de la tête.** (R109 ; c'est le point (a) de la fiche 05.) *Proposition* : arrivé le premier, il joue de la tête sans duel ; il n'attend pas que le ballon tombe pour le contrôler alors qu'un adversaire arrive. *Autre choix* : il le contrôle du pied s'il n'a personne à moins de 4 m. *Ce qu'il regarde* : `s58` : A4 saute seul ; variante `duel` : les deux sautent.

**77. Dégager ou remettre ?** (R110) Aucune source ne donne de critère. *Proposition* : à 25 m ou moins de son propre but (la même distance que la défense de l'axe, point 47), la tête est un dégagement ; ailleurs, une remise au partenaire le plus proche, comme aujourd'hui. *Autres choix* : dégager aussi ailleurs quand un adversaire est tout près ; ou remettre même devant son but si un partenaire est libre ; ou une autre distance (la surface seule, 16,5 m). *Ce qu'il regarde* : `s58` (dégagement) et `./simu situation s35 --graine 1` (remise).

**78. Où va le dégagement de la tête ?** (R111) Les sources donnent trois buts : plus haut que les adversaires, loin de l'axe, loin du but. *Proposition* : un ballon en cloche de 15 m, dans la direction à mi-chemin entre « droit devant, loin du but » et « vers la touche la plus proche ». *Autres choix* : 10 m ou 20 m ; renvoyer le ballon d'où il vient (une source le dit aussi) ; ou droit vers la touche. *Ce qu'il regarde* : `s58` : le ballon part haut et sur le côté, pas dans l'axe.

**79. Qui se place pour le second ballon ?** (R112) *Proposition* : dans l'équipe qui défend, un partenaire couvre celui qui va au duel : près du but il se pose 4 m derrière lui, entre le duel et le but ; ailleurs il glisse vers la place quittée, comme pour toute couverture. Rien de plus : après la tête, le plus rapide de chaque équipe court au ballon, avec le même temps de réaction que d'habitude. Rien n'est écrit pour l'équipe qui attaque (aucune source). *Autres choix* : faire aussi venir un joueur devant le duel, côté opposé au but ; donner aux joueurs proches une réaction plus courte après une tête (ils s'y attendent) ; mais ni l'un ni l'autre n'a de source. *Ce qu'il regarde* : `s58` : la pastille de A5 vient entre A4 et le but pendant que le centre vole.

**80. Le poids de la taille dans le duel aérien.** (R85, valeur `duel_aerien.pente`) Elle donne aujourd'hui 80 % de duels gagnés à un joueur de 190 cm contre un joueur de 170 cm, sans source. Une source (modèle d'un fournisseur, à relire) donne environ 0,7 point de pourcentage par centimètre, soit 64 % dans ce cas. *Proposition* : ne pas y toucher maintenant ; le noter pour l'étape 2.6, où les chiffres se règlent, et faire relire la source avant. *Autre choix* : baisser la valeur tout de suite. *À savoir aussi* : la tête au but et le centre contré par un défenseur n'existent pas dans le moteur ; à ouvrir plus tard, chacun avec une recherche.

### Points ajoutés au tour 4 : retarder à distance, S56, tirer de loin (2026-12-13, par `design-tactique`)

Règles R102 (corrigée), R104, R105 et R113. **Aucune valeur de réglage nouvelle** : les points ci-dessous portent sur des choix de comportement et sur l'emploi de valeurs existantes, tous sans source. Les causes du tir de loin sont, de l'aveu de la fiche `recherche/tactique/06-dribbler-tirer-de-loin.md`, des hypothèses d'analystes.

**81. Le défenseur qui attend son soutien se tient à 2 m du porteur.** (R102, tour 4) Le calcul a montré qu'un défenseur parti presser, et qui n'a pas le droit de tacler, finissait posé sur le porteur. *Proposition* : tant qu'il n'est ni couvert ni dernier, il se tient au point de cadrage, à 2 m, côté but, comme un défenseur qui cadre. *Autres choix* : une autre distance (1,5 m : à portée de tacle dès que le soutien arrive ; 3 m) ; ou le laisser venir au contact (ce que faisait le texte d'avant). *Ce qu'il regarde* : `./simu situation s53 --graine 1` : les deux pastilles ne se touchent pas.

**82. Un défenseur faible se trompe deux fois sur cent dans `s56`, pas cinq à dix.** (R104, valeurs des points 64, 66 et 67, non changées) Le calcul donne 2,2 départs à tort sur cent ; une série de cent graines sur neuf n'en montre aucun. *Proposition* : ne régler aucune valeur pour faire monter ce nombre ; regarder la scène avec les tirages imposés, ou sur trois cents graines ; juger la fréquence en match, quand la règle sera codée. *Autre choix* : s'il veut des erreurs plus fréquentes, c'est le point 66 (de combien un défenseur faible lit mal) ou le point 67 (l'intuition) qu'il faut rouvrir, sur un comportement, pas sur ce nombre.

**83. Quand un joueur tire-t-il de loin ?** (R113) Aujourd'hui, jamais : garder le ballon à 20 m du but « vaut » toujours plus qu'y tirer, quelle que soit la défense. *Proposition* : il tire quand quatre choses sont vraies ensemble : personne à moins de 4 m de lui ; un adversaire qui barre ses prochains mètres vers le but ; aucun partenaire libre plus près du but ; et il croit un peu à son tir. Ce sont les hypothèses des analystes (espace devant, surface encombrée, pas de solution), non mesurées. *Autres choix* : attendre une source avec des données de suivi et laisser le moteur sans tir de loin ; ou refaire tout de suite la carte de valeur du terrain pour qu'elle lise la défense (la vraie cause, mais cela change toute l'attaque près du but). *Ce qu'il regarde* : `./simu situation s59 --graine 1` et ses trois variantes.

**84. Tire-t-il à chaque fois ?** (R113) *Proposition* : oui, quand les quatre conditions sont vraies ; ce qui rend le tir de loin rare, c'est que ces conditions durent peu (un défenseur sort sur lui en une seconde). *Autres choix* : une fois sur deux, ou selon son rôle (aucune source ne donne de part) ; un bon passeur qui préfère écarter le jeu. *Ce qu'il regarde* : sur un match, le compteur « tirs hors de la surface, dont de repli » : s'il dépasse la moitié des tirs, ou s'il reste à zéro, le point est à rouvrir.

**85. De quelle distance y croit-il ?** (R113, condition (d)) *Proposition* : il tire si sa propre estimation, sans compter les défenseurs devant lui, dépasse le minimum du moteur (5 %) ; avec les valeurs d'aujourd'hui, cela donne environ 22 m pour un joueur moyen, 25 m pour un très bon tireur, 31 m avec la consigne « tirs de loin » au maximum, 17 m au minimum. Ces distances **découlent** de valeurs du tir déjà écrites (elles-mêmes sans source), elles ne sont pas choisies. *Autres choix* : un seuil à part ; faire jouer aussi le curseur de rôle `tir`. *Ce qu'il regarde* : `s59`, variante `cran-1` ; puis `s59` en reculant le porteur à 23 m : il ne tire plus.

**86. « Il a le temps » et « il ne peut plus avancer ».** (R113, conditions (a) et (b)) *Proposition* : réemployer deux distances existantes : 4 m sans adversaire autour de lui (celle de la pression), et un adversaire à moins de 4 m de ses 5 prochains mètres (celle de la conduite). *Autres choix* : exiger plus d'espace (6 m) ; exiger au moins deux défenseurs entre lui et le but. *Ce qu'il regarde* : `s59`, variante `axe-ouvert` : sans défenseur devant, il avance au lieu de tirer.

## Réponses à la relecture technique

Reprise unique du 2026-12-10, par `design-tactique`. La note « RELECTURE TECHNIQUE » en tête du fichier n'a pas été touchée : elle décrit l'état d'avant. Tous les points ont reçu une réponse ; la dernière partie du tableau dit ce qui reste fragile. Rien n'a été lancé : les calculs sont faits à la main et attendent le contrôle de la Qualité.

### P1 à P15

| Point | Réponse en une phrase | Règles et sections modifiées | Change quelque chose pour les tests ? |
|---|---|---|---|
| P1 | Une seule convention : v = −`sens` × y ; angle positif vers la gauche du joueur ; y du journal dans `vise_but` et `franchit` ; poteau de droite en v = +3,66 ; choix de construction (point 23) | Notations ; R27, R32, R42, R54 ; exemple 1 (étapes 9 et 10 : B6 à 2,67 m, issue inchangée) ; exemple 2 (étapes 2 à 6 : tirage z1 passé de −0,5 à +0,5, issue `arret` gardée) | Non pour les formules, qui lisent la valeur absolue de y. Oui pour qui lirait le signe de y : il est maintenant défini |
| P2 | Au pas 0 et à la reprise, les joueurs sont posés d'office sur leur cible de coup d'envoi ; `remise.delai` ne vaut pas pour le coup d'envoi d'une période | R5 | Non |
| P3 | Huit opérations ordonnées dans un pas ; le ballon avance avec la moyenne de sa vitesse avant et après la baisse ; S02 retombe à 48 m | R1, R12 ; S02 | Non |
| P4 | Le contre se cherche pendant le vol, pas à pas ; seul l'arrêt du gardien lit la position au pas de la frappe ; `sans_suite` entre dans les issues de `tir` | R55, R56 ; tableau des événements ; « Cas limites » | **Oui** : `ETA3`, `ETA4`, `FRA1`, `SOU-C9` (un tir peut porter `sans_suite`, deux par match au plus) |
| P5 | Parmi les joueurs qui ont le porteur dans leur rayon, le plus petit temps d'accès ; ballon libre : seul le joueur qui vient de rater son contrôle tient lieu de porteur ; R57 l'emporte toujours | R75, R76 | Non |
| P6 | Pas de tirage de faute sans geste `TACLER` : un dribble seul ne donne jamais de faute ; R82 et Q1 disent la même chose | R82 ; S33 | Non pour les formules. `ETA5` : confirme que toute faute vient d'un tacle |
| P7 | Le premier contact rencontré sur la trajectoire a lieu ; au même point, le gardien passe d'abord ; S35 dit ce que cela produit : devant le gardien, le duel a lieu avant lui | R1 (opération 6), R70, R85 ; S35 | Non pour les formules. `NSO-C8` : voir la dernière partie |
| P8 | Ses curseurs valent le cran 3 ; la consigne `relance.type` s'applique à ses passes ; sur un six mètres, R50 (point 22) | R71, R73 ; « Données » ; S14 | **Oui** : `SOU-C6a`, `SOU-C6b`, `SOU-C6c`, `NSO-C8` (les relances du gardien suivent la consigne) |
| P9 | Pendant `controle.delai` il temporise ; une conduite = un seul événement, du premier `CONDUIRE` au premier autre choix ; motifs `conduite` et `temporisation` | R31, R61, R87 ; tableau des événements | Non (aucun test ne compte les conduites) |
| P10 | Au début d'une possession, la marge ne joue pas : relance sous 35 m, attaque placée à 35 m ou plus ; `phase` écrit à chaque changement de possession, de nom, à chaque ballon mort et à chaque remise | R18 | Oui, à vérifier : `EXE-F3`, qui lit `phase` |
| P11 | Entre deux rebonds, le point d'accès est la prochaine retombée ; trajectoire qui sort : le point de sortie ; deux rebonds, puis le ballon roule à la troisième retombée | R14, R57 ; S03 | Non |
| P12 | Mise en place chiffrée des 39 situations, plus trois nouvelles ; calcul écrit pour chaque choix ou nombre annoncé ; lignes changées marquées **[revue]** | « Mise en place détaillée des situations » ; tableau des situations (S03, S09, S11 à S14, S16, S18 à S21, S27, S29, S31, S32, S35) ; S40 à S42 | Non pour les formules. Trois informations pour l'Équilibreur, dernière partie |
| P13 a | `sorte` remplace le champ propre `type` | Tableau des événements ; R65, R85 ; demande 15 | **Oui** : `NSO-C8`, `NSO-C10`, et le troisième contrôle de « Comment vérifier » |
| P13 b | `equipe` est toujours l'équipe du `joueur` ; l'équipe des autres joueurs nommés est écrite ; `but` gagne `pour` | « Formes communes » ; tableau des événements | **Oui** : `NSO-C10` (l'équipe du `defenseur` est `equipe` si l'issue est `ballon_gagne`, l'autre équipe si elle est `defenseur_elimine` ou `faute`) ; tous les tests par équipe lisent `equipe` dans ce sens |
| P13 c | `point_vise` reste [x, y] ; celui d'un tir devient `vise_but` | « Formes communes » ; tableau des événements ; demande 15 | Non (aucun test ne lit le point visé d'un tir) |
| P13 d | `sens` : objet `{"A": 1, "B": -1}` ; `touche_par`, `contre_par` : objet `{"equipe", "numero"}` | « Formes communes » | Oui pour l'écriture : tout test qui lit `sens` |
| P13 e | `fin_de_periode` est écrit au pas d'arrêt, après les `sans_suite` et le `ballon_mort` | R66 ; « Cas limites » | Non |
| P13 f | Le motif est celui de la dernière correction qui a déplacé la cible | R29 | Non |
| P14 | Liste triée de chemins à points ; un `null` n'y figure pas ; un curseur hors de son rôle y figure une fois ; l'emplacement 1 a ses trois rôles, déclarés `roles.1` | R88 ; « Données » | Non |
| P15 | Onze lignes : direction du but (R27, Notations) ; `risque_passe` hors centre (R36) ; adversaire le plus proche (R47) ; trajectoire sans plan de but (R54) ; ballon à l'arrêt, le plus proche (R58) ; contrôle raté vers l'extérieur (R59) ; passeur qui retouche : `recue` (R60) ; après `capte` (R69) ; couverture depuis la position visée (R79) ; z plafonné (Notations) ; `perdue_par` vide au coup d'envoi | Les règles citées ; « Cas limites » | Oui, à la marge : `ETA2`, `SOU-C6b` (le passeur qui retouche son ballon compte `recue` ; reconnaissable par `touche_par`) |

### T1 à T6, valeurs, périmètre, moyens de vérification

| Point | Réponse en une phrase | Règles et sections modifiées | Change quelque chose pour les tests ? |
|---|---|---|---|
| T1 | Ligne du milieu définie par la méthode de R22, sur les joueurs de champ hors ligne défensive ; `[AV]`, point 20 | R90 ; point 20 | **Oui** : `SOU-C4a` devient calculable, sous deux conditions (point 20 validé, demande 12 acceptée) |
| T2 | Demandé : `ligne_defensive`, `meneur_ligne`, `ligne_du_milieu` dans `equipes` de l'en-tête | Demande 12 ; R22, R90 | **Oui** : `SOU-C4a` |
| T3 | Demandé : `gardien` dans `equipes` de l'en-tête ; « joueur de champ » se lit là | Demande 13 ; Notations | **Oui** : les quatre `EXE`, et la définition « joueur de champ » de la liste |
| T4 | L'équipe d'un `duel` est celle du vainqueur ; celle du `defenseur` se déduit de l'issue | « Formes communes » | **Oui** : `NSO-C10` |
| T5 | `equipe` est écrit parmi les champs propres de chacun des dix-sept événements ; la demande 1 est gardée | Tableau des événements ; demande 17 | Oui : lève la dépendance des tests par équipe à la demande 1 |
| T6 | Demandé : `carte_de_valeur` dans l'en-tête | Demande 14 ; R34 | Non |
| Nom de `type` | `sorte`, ajouté aux demandes | Demande 15 | Voir P13 a |
| Valeurs | Quatre ajoutées : `remise.allure`, `gardien_provisoire.allure`, `tir.eventail_contre`, `duel_aerien.base` ; deux nombres déclarés fixes (coupure de z, huit candidats de R27) ; unité de `gardien_provisoire.niveau` corrigée ; compte : 183 ; aucune valeur de départ changée | Tableau des valeurs ; R55, R66, R68, R85 ; demande 11 | Non |
| R57 | Marquée `[AV]` ; ligne ajoutée au tableau du point 8 | R57 ; point 8 | Non, sauf si Raphaël choisit l'autre option : la réussite des passes de l'étape 1 perdrait son sens |
| R35 | Constatée par un seuil : S21 et sa variante | R35 ; S21 | Non |
| R49 | S41, qui rejoue l'exemple 1 | R49 ; S41 | Non |
| R51 | S42, variante sous pression ; **attend les « tirages imposés » de la demande 4** | R51 ; S42 | Non |
| R45 | S40, nouvelle, où les trois conduites sont barrées | R45 ; S40 | Non |
| R6 | Ajouté après le contrôle de la Qualité : **aucun moyen pour Raphaël** ; la règle interdit une lecture, rien ne s'en voit dans le journal ; relecture du code par la Qualité ; un moyen constatable attendrait une demande à la Technique qui n'est pas dans la liste | R6 | Non |
| R22 | **Aucun moyen avant la demande 12** ; d'ici là, S36 seulement | R22 | Non |
| Calque de R34 | **Aucun moyen avant la demande 14** ; d'ici là, S41 et S15 | R34 | Non |
| Critère 3 | Renvoie à la mise en place détaillée, et dit comment lire une chance sur vingt graines | Critères d'acceptation | Non |
| Critère 4 | « Visible à l'œil » remplacé par une ligne présente ou absente, ou une position affichée | Critères d'acceptation | Non |
| Critère 7 | Exemples 1 et 2 : S41 et S42 ; exemple 3 : positions réelles de pastilles immobiles, la `trame` ne portant pas de position visée | Critères d'acceptation | Non |

### Ce qui reste fragile, dit tel quel

| Sujet | Ce qu'il faut savoir | Pour qui |
|---|---|---|
| R8, le freinage | **Hors des quinze points, et contraire à la lettre de la consigne** (« jamais une règle »). En recalculant S01, j'ai trouvé que R8 ne freinait pas. J'ai ajouté un plafond de vitesse, marqué `[AV]`, point 21, sans valeur nouvelle. S'il est refusé : S01, S10, S32 et toute pastille « qui s'arrête » sont fausses | Chef, Raphaël, Technique |
| Duel aérien | Aux valeurs de départ, des joueurs qui attendent au point de chute ne disputent un duel aérien que si la passe lobée dépasse 32 m environ ; plus courte, elle leur arrive dans les pieds (R85). S35 passe de 30 à 45 m | Équilibreur : `NSO-C8` risque de compter très peu de duels |
| Jeu long | Aux valeurs de départ, `relance.type` : `longue` allonge la première passe (11 m, puis plus de 20 m, vers le latéral ou le milieu axial démarqué : revu le 2026-12-11), mais au sol : la passe lobée n'est choisie que si la ligne au sol est fermée (S14) | Équilibreur : `SOU-C6a` a son mécanisme, `NSO-C8` beaucoup moins |
| Passe en retrait | Dans son camp, la passe en retrait ne bat jamais la temporisation (S13) ; le curseur `risque_passe` fait passer de « garder le ballon » à « passer en avant » | Équilibreur : `ETA1`, déjà annoncé rouge par le bas |
| Bruit de décision | `decision.bruit` (0,01) ne renverse un choix que si deux notes sont à moins de 0,02 l'une de l'autre (S12) | Équilibreur |
| Ligne de passe | Un adversaire à moins de 3 m du porteur ferme toutes ses lignes de passe, même derrière lui, parce que le segment part du ballon (S20, variante) | Équilibreur, Technique |
| Calculs à la main | Aucun n'a été refait par un second lecteur. Les moins sûrs : S14 (onze contre onze, première passe seulement), S22 (point d'accès), S32 au cran 1 (dépend du freinage), les durées de S01 et S10 | Qualité |
| Situations non recalculées | S24 à S28 et S34 décrivent une suite d'événements imposée par les règles ; je n'ai pas calculé leurs durées au pas près | Qualité |
| Modèle de données | `specs/modele-de-donnees.md` n'est plus à jour : `sorte`, `vise_but`, `pour`, quatre valeurs (les comptes `tir.` : 22, `duel_aerien.` : 8, `remise.` : 3, `gardien_provisoire.` : 9), deux motifs, R90, les formes de P13. Je n'y ai pas touché | `design-technique` |





---

*La note du CEO du 2026-12-10 sur la numérotation des pas, qui se trouvait ici, a été reprise dans R1 (« Numérotation des pas ») à la retouche du même jour, puis retirée.*
