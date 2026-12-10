# Moteur de match : étapes 1 et 2 (placement, passes, tirs, duels, défense)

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

**Fin de la note de relecture. La spécification commence ci-dessous, inchangée.**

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
- Chaque règle porte son étape, `[É1]` ou `[É2]`, et son moyen de vérification, `(V : …)` : une situation de test (S01 à S39, tableau à la fin des règles), une commande, ou ce qu'on doit voir dans la visionneuse.
- Une règle marquée `[Q1]` à `[Q7]` dépend d'une des sept questions de la section « À VALIDER PAR RAPHAËL ». Elle suit ma proposition, et tombe ou change si Raphaël choisit l'autre option. Une règle marquée `[AV]` dépend d'un autre point à valider.
- Aucune règle ne lit un score, une statistique ou un seuil de test, et aucune ne corrige le jeu vers une cible. Les repères de la Recherche servent à juger le moteur après coup.
- Tous les nombres des règles sont des valeurs nommées (`domaine.nom`), listées dans « Données ». Ce sont des valeurs de départ, à régler par l'Équilibreur. Ce ne sont ni des seuils de test ni des faits du football.

## Règles

### Notations

- **Repère d'équipe.** Les règles sont écrites du point de vue d'une équipe : `u` est la distance à sa propre ligne de but, de 0 à 105 mètres ; `v` est la position en largeur, de −34 à +34 mètres, positive à droite quand on regarde le but adverse. Le journal, lui, est écrit dans le repère du terrain fixé par le plan technique (origine au centre) ; le sens d'attaque de chaque équipe y figure.
- **Niveau d'un attribut.** `n(attribut)` = valeur de l'attribut divisée par 100, donc entre 0 et 1.
- **Cran d'un curseur ou d'une consigne.** Un curseur a cinq crans, de 1 à 5 ; 3 est neutre. `s(curseur)` = (cran − 3) / 2, donc −1 ; −0,5 ; 0 ; +0,5 ; +1.
- **Borner.** `borner(x, a, b)` vaut x ramené entre a et b. `borner01(x)` = `borner(x, 0, 1)`. `bornerP(x)` = `borner(x, bornes.probabilite_min, bornes.probabilite_max)`.
- **Distance à un segment.** `dseg(J, [A, B])` est la distance du point J au point le plus proche du segment qui va de A à B.
- **Valeur d'un lieu.** `V(P)` est la valeur du point P pour l'équipe qui attaque (règle R34) ; `Vadv(P)` est la valeur du même point pour l'équipe adverse.
- **Tirages.** `U` est un tirage uniforme entre 0 et 1. `z` est un tirage de loi normale centrée réduite, coupé à −3 et +3. Les deux viennent du générateur du Noyau.
- **Angles d'erreur.** Dans le repère du terrain vu de dessus, un angle positif tourne dans le sens inverse des aiguilles d'une montre.
- **Égalités.** Quand deux joueurs de la même équipe sont à égalité, le plus petit numéro l'emporte. Quand deux joueurs d'équipes différentes sont à égalité stricte, un tirage U du flux `physique` les départage (moins de 0,5 : équipe A).
- **Joueur de champ** : tout joueur sauf le gardien.

### A. Boucle, temps et hasard

R1. [É1] Le match avance par pas d'un dixième de seconde. À chaque pas : les vingt-deux joueurs décident sur le même état du terrain ; la physique applique leurs intentions ; les événements sont écrits. (V : en-tête du journal de `./simu match --graine 42`, on lit `pas_par_seconde` : 10.)

R2. [É1] Même graine, mêmes équipes, mêmes tactiques, mêmes réglages : même journal et même empreinte. (V : `./simu match --graine 42` lancé deux fois affiche la même ligne « Empreinte ».)

R3. [É1] Trois flux de hasard, tirés de la graine : `decision` (bruit des notes, R48), `physique` (erreurs d'exécution, contrôles, duels, rebonds), `arbitre` (fautes, R82). Dans un même pas, les tirages se font dans l'ordre : équipe A puis équipe B, numéros croissants. (V : `./simu verifier`, test « flux séparés ».)

R4. [É1] [Q6] Un match a deux périodes. Une période se termine au pas où le temps de ballon en jeu de cette période atteint `match.jeu_effectif_par_periode`. Le temps passé ballon mort (R66) ne compte pas. (V : S24, et dans tout match complet : la somme des intervalles entre un événement `remise_en_jeu` et le `ballon_mort` suivant vaut deux fois `match.jeu_effectif_par_periode`.)

R5. [É1] Les équipes changent de côté à la mi-temps. L'équipe A donne le coup d'envoi de la première période, l'équipe B celui de la seconde. Un événement `debut_de_periode` écrit le sens d'attaque de chaque équipe. (V : `./simu rejouer --graine 42`, les ronds attaquent à droite en première période, à gauche en seconde.)

R6. [É1] Aucune décision d'un joueur ne lit le score, le temps restant ni une statistique du match en cours. (V : S27, après un but les deux équipes jouent avec les mêmes notes qu'avant ; relecture du code par la Qualité.)

### B. Déplacement des joueurs

R7. [É1] [AV] Vitesse maximale d'un joueur : `deplacement.vitesse_plancher` + n(vitesse) × `deplacement.vitesse_etendue`. Accélération maximale : `deplacement.acceleration_plancher` + n(acceleration) × `deplacement.acceleration_etendue`. (V : S01.)

R8. [É1] À chaque pas, un joueur a une cible, une allure entre 0 et 1 et un motif. Sa vitesse voulue pointe vers la cible et vaut allure × vitesse maximale, sans dépasser distance à la cible / 0,1 s. Sa vitesse réelle se rapproche de la vitesse voulue, sans changer de plus de accélération maximale × 0,1 s par pas. Sa position avance de vitesse × 0,1 s. (V : S01, un joueur seul met plus d'un pas à atteindre sa vitesse maximale et s'arrête sur sa cible.)

R9. [É1] Les joueurs ne se heurtent pas entre eux et ne sortent pas du terrain : une position hors des limites est ramenée sur la ligne. (V : S01 avec une cible hors du terrain.)

R10. [É1] La physique calcule une position par pas, pas davantage. Entre deux pas, la visionneuse relie les positions en ligne droite ; elle ne simule rien. Les contacts entre le ballon et un joueur se calculent sur le segment parcouru par le ballon pendant le pas, pas sur son seul point d'arrivée. (V : S17, un tir rapide ne « traverse » pas un défenseur placé sur sa trajectoire.)

### C. Ballon

R11. [É1] Le ballon a trois états : `tenu` (il suit son porteur), `libre` (il se déplace seul), `mort` (hors du jeu, en attente d'une remise). (V : visionneuse, l'état du ballon s'affiche à côté de l'horloge.)

R12. [É1] Ballon libre au sol : ligne droite ; sa vitesse baisse de `ballon.frottement` × 0,1 s à chaque pas, jusqu'à l'arrêt. (V : S02, lancé à 12 m/s il s'arrête après 48 mètres.)

R13. [É1] Ballon libre lobé : vitesse horizontale constante ; hauteur soumise à `ballon.gravite`. La vitesse verticale de départ est celle qui fait retomber le ballon au point d'arrivée fixé par l'exécution (R53) : `ballon.gravite` × durée du vol / 2. (V : S03.)

R14. [É1] À chaque retombée, la vitesse horizontale est multipliée par `ballon.conservation_rebond` et le ballon remonte avec `ballon.rebond` fois sa vitesse verticale d'arrivée. Après `ballon.rebonds_max` retombées, il roule au sol (R12). (V : S03, deux rebonds de plus en plus bas, puis le ballon roule.)

R15. [É1] Un ballon libre se joue du pied si sa hauteur est au plus `ballon.hauteur_pied`, de la tête si elle est au-dessus et au plus `ballon.hauteur_tete`. Plus haut, personne ne peut le toucher. (V : S03, un joueur placé sous le sommet de la trajectoire ne touche pas le ballon.)

R16. [É1] Pas de courbure, pas d'effet de la météo ni de la pelouse : les conditions sont neutres. (V : S02 et S03, trajectoires droites.)

### D. Possession et phases

R17. [É1] [Q3] L'équipe en possession est celle du dernier joueur à avoir eu le ballon `tenu`. Elle le reste pendant que le ballon est libre. Elle ne change que lorsqu'un adversaire obtient le ballon `tenu`, ou à une remise en jeu accordée à l'adversaire. Chaque changement écrit un événement `possession`, avec son lieu et sa cause. (V : S22, une interception écrit une ligne `possession`, issue `interception`.)

R18. [É1] [AV] Détection minimale de la phase. Ballon mort : `phase_arretee` pour les deux équipes. Sinon, l'équipe en possession est en `relance` tant que le ballon est à moins de `phase.limite_relance` de sa propre ligne de but, en `attaque_placee` au-delà ; l'autre équipe est en `bloc_defensif`. Pour éviter les allers-retours, le passage vers `attaque_placee` se fait à `phase.limite_relance` + `phase.hysteresis`, le retour vers `relance` à `phase.limite_relance` − `phase.hysteresis`. Chaque changement écrit un événement `phase`. La phase de transition n'existe pas avant l'étape 4. (V : S14, la ligne `phase` passe de `relance` à `attaque_placee` quand le ballon franchit la limite.)

R19. [É1] Chaque joueur a trois rôles (chapitre 6, « Un rôle par situation »). Le moteur lit le rôle `relance` en phase `relance`, le rôle `attaque_placee` en phase `attaque_placee`, le rôle `defense` en phase `bloc_defensif`. En `phase_arretee`, il lit le rôle de la phase qui suivra la remise. (V : S14, variante où seul le rôle `relance` demande un jeu long : les passes ne sont longues que dans la zone de relance.)

### E. Placement

R20. [É1] [AV] Le terrain est découpé en vingt zones de ballon : quatre hauteurs de 26,25 mètres (numérotées de 1, la plus proche de son but, à 4) et cinq couloirs de 13,6 mètres (de 1, l'aile gauche, à 5, l'aile droite). Centre de la zone (h, c) : u = 13,125 + 26,25 × (h − 1) ; v = −27,2 + 13,6 × (c − 1). (V : S04, calque des zones dans la visionneuse.)

R21. [É1] Photo utilisée : `avec_ballon` pour l'équipe en possession, `sans_ballon` pour l'autre (R17). La position de photo d'un joueur de champ est l'interpolation entre les quatre photos voisines, selon la position au sol du ballon (ub, vb) dans le repère de l'équipe :
- h0 = partie entière de ((ub − 13,125) / 26,25) + 1, ramené entre 1 et 3 ; tu = borner01((ub − u du centre de h0) / 26,25) ;
- c0 = partie entière de ((vb + 27,2) / 13,6) + 1, ramené entre 1 et 4 ; tv = borner01((vb − v du centre de c0) / 13,6) ;
- position = (1 − tu)(1 − tv) × photo(h0, c0) + tu (1 − tv) × photo(h0+1, c0) + (1 − tu) tv × photo(h0, c0+1) + tu tv × photo(h0+1, c0+1).
(V : S04, ballon déplacé d'un centre de zone au suivant : chaque pastille glisse en ligne droite d'une position de photo à l'autre. Exemple 3.)

R22. [É1] [AV] Ligne défensive. Au coup d'envoi, le moteur lit la photo `sans_ballon` de la zone (2, 3) : sont membres de la ligne les joueurs de champ dont le u est au plus celui du joueur de champ le plus bas + `ligne.tolerance`. Le meneur de la ligne est le membre qui a le plus haut attribut `placement_defensif` ; à égalité, le plus petit numéro. (V : en-tête du match dans la visionneuse : « ligne défensive : numéros … ; meneur : numéro … ».)

R23. [É1] [Q5] Équipe sans ballon, consigne `bloc.hauteur` : le u de chaque joueur de champ augmente de s(bloc.hauteur) × `bloc.decalage_hauteur`. Consigne `bloc.hauteur_ligne` : le u des membres de la ligne augmente en plus de s(bloc.hauteur_ligne) × `bloc.decalage_ligne`. (V : S05.)

R24. [É1] [Q5] Équipe sans ballon, consigne `bloc.compacite` : soit ū la moyenne des u des dix joueurs de champ après R23. Chaque u devient ū + (u − ū) × (1 − s(bloc.compacite) × `bloc.part_compacite`). La compacité agit sur la longueur du bloc ; sa largeur vient des photos. (V : S06. Exemple 3.)

R25. [É1] [Q5] Équipe en possession, phase `attaque_placee`, consigne `progression.largeur` : chaque v devient v × (1 + s(progression.largeur) × `progression.part_largeur`). (V : S07.)

R26. [É1] [AV] Hors-jeu, côté placement. Soit L le plus grand de trois nombres : le u du ballon, le u de l'avant-dernier joueur adverse (gardien compris), 52,5. Un joueur de l'équipe en possession dont la position visée dépasse L vise à la place u = L − `placement.marge_hors_jeu`. (V : S08, la ligne adverse monte et les attaquants reculent avec elle.)

R27. [É1] [AV] Rayon de liberté : se rendre disponible. Pour un joueur de champ de l'équipe en possession qui n'est pas le porteur, soit r = `placement.rayon_liberte_max` × (cran de `rayon_liberte` − 1) / 4. Les candidats sont sa position visée P0 et les huit points à la distance r de P0, tous les 45 degrés à partir de la direction du but adverse, en tournant vers la droite ; un candidat hors du terrain ou au-delà de L (R26) est écarté. L'ouverture d'un candidat C est la plus petite des distances dseg(adversaire de champ, [ballon, C]), sans dépasser `passe.couloir_ouvert`. Le joueur garde P0, sauf si le meilleur candidat a une ouverture supérieure d'au moins `placement.gain_min_demarquage` ; à égalité entre candidats, le premier dans l'ordre des angles. Motif : `demarquage`. (V : S09.)

R28. [É1] Allure de placement. Équipe en possession : `placement.allure_base`. Équipe sans ballon : borner(`placement.allure_base` + s(rigueur_replacement) × `placement.part_replacement`, `placement.allure_min`, 1). Dans les deux cas, l'allure vaut 1 si la cible est à plus de `placement.distance_sprint`. Motif : `placement`. (V : S10.)

R29. [É1] Ordre des corrections. Équipe sans ballon : R21, R23, R24, puis à l'étape 2 : R77 (alignement), R78 (marquage), R79 (couverture), R75 (défenseur désigné). Équipe en possession : R21, R25, R26, R27. Dans les deux équipes, un joueur qui va vers le ballon (R57) ou qui tire une remise (R66) ne suit plus ces corrections tant que dure ce motif. Enfin, toute cible est ramenée dans le terrain. (V : S05 à S10, une correction à la fois.)

R30. [É1] [AV] La familiarité, la fatigue et la confiance ne modifient pas le placement à ces étapes : aucun retard, aucune imprécision ajoutée. (V : S04, deux joueurs aux mêmes attributs suivent exactement la même trajectoire relative.)

### F. Décision du porteur

R31. [É1] Le porteur décide `controle.delai` pas après avoir obtenu le ballon, puis tous les `decision.periode` pas tant qu'il le tient. Entre deux décisions, il poursuit sa conduite ou sa temporisation. (V : S11, le joueur qui reçoit garde le ballon deux pas avant de le rejouer.)

R32. [É1] Les options évaluées, dans cet ordre : passe au sol vers chaque partenaire vu (numéros croissants) ; passe lobée vers chaque partenaire vu ; tir ; centre ; conduite vers le centre du but adverse, puis à `conduite.angle_lateral` degrés à droite de cette direction (vers les v positifs), puis autant à gauche ; dribble (étape 2) ; dégagement ; temporisation. La passe dans la course d'un appel n'existe pas avant l'étape 3. (V : S11 à S21, une situation par option.)

R33. [É1] Vision. Le porteur ne voit que les N partenaires les plus proches (gardien compris) situés à moins de sa portée. Portée = `vision.portee_plancher` + n(vision) × `vision.portee_etendue`. N = `vision.options_plancher` + partie entière de n(vision) × `vision.options_etendue`. (V : S15.)

R34. [É1] [AV] Carte de valeur provisoire. V(P) = `valeur.max` × (1 − d / `valeur.portee`)², où d est la distance de P au centre du but adverse ; si d dépasse `valeur.portee`, la parenthèse vaut 0 ; V(P) ne descend jamais sous `valeur.plancher`. Vadv(P) est la même formule avec la distance de P au centre de son propre but. La carte « précalculée par simulation » du chapitre 7 la remplacera quand le moteur complet existera. (V : calque « valeur du terrain » de la visionneuse, plus foncé près des buts ; exemple 1.)

R35. [É1] Pression subie par un joueur : la somme, sur les adversaires de champ, de (1 − distance / `pression.rayon`) quand ce nombre est positif ; plafonnée à 1. (V : exemple 1.)

R36. [É1] Note d'une option = V(D) × p − w × (1 − p) × Vadv(E) + bonus + bruit. D est le point où le ballon doit arriver ; p est la réussite estimée par le porteur ; E est le lieu de la perte en cas d'échec : D pour une passe ou un centre, la position du porteur pour une conduite, un dribble ou une temporisation. w = `decision.poids_risque` ; pour une passe, w = `decision.poids_risque` × (1 − s(risque_passe) × `decision.part_risque`). p est une estimation qui sert à choisir : elle ne décide jamais du résultat, que seule la physique produit (R51 à R60). (V : S13 ; exemple 1.)

R37. [É1] Passe au sol vers un partenaire vu. Point visé D = position du partenaire + sa vitesse × (distance au partenaire / `passe.vitesse_estimee`). p = bornerP(`passe.reussite_base` − `passe.perte_par_metre` × d − `passe.perte_ligne` × f − `passe.perte_pression` × pression du porteur + `passe.gain_technique` × (n(passe) − 0,5)), avec d la distance du ballon à D, et f la fermeture de la ligne : le plus grand, sur tous les adversaires, de borner01(1 − dseg(adversaire, [ballon, D]) / `passe.couloir_ouvert`). Un partenaire en position de hors-jeu (R62) n'est pas une option. (V : S11, S12 ; exemple 1.)

R38. [É1] Passe lobée vers un partenaire vu, évaluée seulement si d ≥ `passe.lobee_distance_min`. p = bornerP(`passe.lobee_reussite_base` − `passe.lobee_perte_par_metre` × d − `passe.lobee_perte_reception` × fr − `passe.perte_pression` × pression du porteur + `passe.gain_technique` × (n(passe) − 0,5)), avec fr = borner01(1 − distance de D à l'adversaire le plus proche / `passe.rayon_reception`). Les adversaires placés entre le porteur et D ne comptent pas. (V : S14.)

R39. [É1] [Q5] Jeu court ou long. Toute passe, au sol ou lobée, reçoit le bonus Lg × `decision.bonus_longueur` × borner((d − `decision.distance_pivot`) / `decision.distance_pivot`, −1, 1). Lg = borner(s(longueur_passe) + r, −1, 1). En phase `relance`, r vaut −1 si la consigne `relance.type` est `courte`, 0 si `mixte`, +1 si `longue` ; hors de la phase `relance`, r = 0. (V : S14.)

R40. [É1] Tir, évalué si la distance dbut du ballon au centre du but adverse est au plus `tir.distance_max`. p = bornerP(`tir.reussite_base` − k × dbut − `tir.perte_angle` × (1 − θ / `tir.angle_plein`) − `tir.perte_pression` × pression du porteur − `tir.perte_cone` × fc + `tir.gain_technique` × (n(tir) − 0,5)). θ est l'angle, en degrés, sous lequel le tireur voit l'ouverture du but entre les deux poteaux, sans dépasser `tir.angle_plein`. fc = nombre d'adversaires de champ dans le triangle formé par le ballon et les deux poteaux, divisé par `tir.cone_plein`, plafonné à 1. (V : S16 ; exemple 2.)

R41. [É1] [Q5] Dans R40, k = `tir.perte_par_metre` × (1 − s(dernier_tiers.tirs_de_loin) × `tir.part_tirs_de_loin`) : la consigne change ce que le tireur croit possible de loin, pas la physique du tir. Note du tir = `tir.valeur` × p − `tir.cout_echec` × (1 − p) + s(tir) × `tir.bonus_role` + bruit, où `tir` est le curseur du rôle. (V : S18.)

R42. [É1] Point visé d'un tir : sur la ligne de but, à `tir.marge_poteau` à l'intérieur du poteau le plus éloigné du gardien provisoire (à égalité, le poteau de droite) ; hauteur `tir.hauteur_visee`. (V : S16, le tir part du côté opposé au gardien.)

R43. [É1] Centre, évalué si le porteur est à |v| ≥ `centre.largeur_min` et u ≥ `centre.hauteur_min`. Zone visée Z : le point à `centre.distance_but` devant le centre du but adverse. p = bornerP(`centre.reussite_base` + `centre.gain_partenaire` × np − `centre.perte_adversaire` × na), avec np le nombre de partenaires et na le nombre d'adversaires de champ à moins de `centre.rayon_zone` de Z. Note selon R36 avec D = E = Z, plus le bonus s(centre) × `centre.bonus_role`. (V : S19.)

R44. [É1] Conduite, pour chacune des trois directions de R32. D = position du porteur + `conduite.distance` dans la direction ; une direction qui sort du terrain est écartée. p = bornerP(1 − `conduite.perte_fermeture` × fD − `conduite.perte_pression` × pression), avec fD = borner01(1 − dseg(adversaire de champ le plus proche du segment, [porteur, D]) / `conduite.espace_libre`). Bonus : s(conduite) × `conduite.bonus_role`. (V : S20 ; exemple 1.)

R45. [É1] Temporisation. D = E = position du porteur ; p = bornerP(1 − `temporisation.perte_pression` × pression). Aucun bonus. (V : S20 ; exemple 1.)

R46. [É1] Dégagement, évalué seulement en phase `relance` et si la pression du porteur est au moins `degagement.pression_min`. Sa note est `degagement.note` + bruit. (V : S21.)

R47. [É2] Dribble, évalué si un adversaire de champ X est à moins de `dribble.distance` et devant le porteur (angle entre la direction du but adverse et la direction de X : `dribble.angle_devant` degrés au plus). D = le point à `dribble.distance_gagnee` au-delà de X, sur la droite porteur–X. p = bornerP(`dribble.reussite_base` + `dribble.poids_attributs` × (n(dribble) − n(tacle) de X)). Bonus : s(dribble) × `dribble.bonus_role`. (V : S33.)

R48. [É1] Bruit ajouté à chaque note : Ua × `decision.bruit` × (1 − n(qualite_decision)) + Ub × `decision.bruit_pression` × pression × (1 − n(sang_froid)), où Ua et Ub valent 2U − 1, tirés du flux `decision` dans l'ordre des options. (V : S12 sur vingt graines : un porteur à faible qualité de décision choisit plus souvent la ligne fermée.)

R49. [É1] Le porteur retient l'option à la plus haute note. À égalité : la première dans l'ordre de R32. L'option retenue devient son geste (R87). (V : exemple 1.)

R50. [É1] [Q4] Sur une remise en jeu, le tireur n'évalue que les passes (R37, R38). S'il ne voit aucun partenaire, il passe au sol au partenaire le plus proche. (V : S24.)

### G. Exécution, contrôle et course au ballon

R51. [É1] Facteur d'erreur d'un geste : E = (1 + `execution.part_pression` × pression) × (1 + `execution.part_course` × vitesse du joueur / sa vitesse maximale) × (`execution.base_technique` − n(attribut du geste)). L'attribut est `passe` pour une passe, un centre ou un dégagement, `tir` pour un tir. La fatigue et le pied utilisé, cités par le chapitre 7, valent 1 à ces étapes. (V : exemples 1 et 2.)

R52. [É1] Passe au sol. Direction : celle de D, tournée de z1 × `passe.erreur_angle` × E degrés. Vitesse de départ : la plus petite de `passe.vitesse_max` et racine(`passe.vitesse_arrivee`² + 2 × `ballon.frottement` × d), multipliée par (1 + z2 × `passe.erreur_vitesse` × E). Tirages du flux `physique`. (V : S11 ; exemple 1.)

R53. [É1] Passe lobée, centre, dégagement. Point de chute : D, tourné autour du porteur de z1 × `passe.erreur_angle` × `passe.lobee_facteur_erreur` × E degrés, sa distance multipliée par (1 + z2 × `passe.lobee_erreur_distance` × E). Vitesse horizontale : `passe.lobee_vitesse`. Pour un centre, D = Z (R43). Pour un dégagement, D = le point à `degagement.distance` du porteur vers le centre du but adverse, et l'angle d'erreur de base est `degagement.erreur_angle`. (V : S14, S19, S21.)

R54. [É1] Tir. Trajectoire droite, à vitesse constante `tir.vitesse_plancher` + n(tir) × `tir.vitesse_etendue`, du ballon vers le point visé (R42), avec l'angle horizontal décalé de z1 × `tir.erreur_angle` × E degrés et l'angle d'élévation décalé de z2 × `tir.erreur_hauteur` × E degrés. Le point `franchit` est celui où cette trajectoire coupe le plan de la ligne de but : y (écart au centre du but, en mètres) et h (hauteur ; une hauteur négative est ramenée à 0). (V : S16 ; exemple 2.)

R55. [É1] Tir contré. Si un joueur de champ autre que le tireur se trouve à `tir.rayon_contre` ou moins de la trajectoire, en un point où le ballon est à `ballon.hauteur_tete` ou moins, le premier rencontré contre le tir : issue `contre`. Le ballon devient libre, à l'arrêt, à `tir.rebond_contre` du contreur, dans la direction du tireur tournée de (U − 0,5) × 180 degrés. Le point `franchit` reste celui que la trajectoire aurait atteint. (V : S17.)

R56. [É1] Tir non contré : issue `cadre` si |y| < 3,66 et h < 2,44 (demi-largeur et hauteur du but), sinon `non_cadre`. Le classement ne dépend d'aucun gardien. Un tir cadré va à R69 ; un tir non cadré sort (R63). (V : S16 ; exemple 2.)

R57. [É1] Course au ballon libre.
- Temps d'accès d'un joueur J à un point Q : sa réaction + sa durée de course sur la distance x = max(0, distance de J à Q − `controle.rayon`). Réaction = `anticipation.reaction_max` × (1 − n(anticipation)). Durée de course, avec a son accélération maximale et m sa vitesse maximale : racine(2x / a) si x ≤ m² / (2a) ; sinon m / a + (x − m² / (2a)) / m.
- Un joueur ne change de cible à cause d'une nouvelle trajectoire du ballon qu'une fois sa réaction écoulée depuis la frappe ou la déviation.
- Ballon au sol en mouvement : sa trajectoire prévue est découpée pas par pas, jusqu'à l'arrêt ou la sortie. Le point d'accès d'un joueur est le premier de ces points où son temps d'accès est au plus le temps que le ballon met à y arriver. Le partenaire visé y court (motif `reception`) ; sans point d'accès, il court vers le point d'arrêt. Tout adversaire de champ qui a un point d'accès y court (motif `interception`).
- Ballon lobé : le point d'accès est le point de chute. Y courent le partenaire visé, ou à défaut le partenaire au plus petit temps d'accès, et l'adversaire de champ au plus petit temps d'accès si ce temps est au plus la durée de vol restante + `chasse.marge_lobee`.
- Ballon libre à l'arrêt, ou en mouvement sans partenaire visé : dans chaque équipe, le joueur de champ au plus petit temps d'accès y court (motif `ballon_libre`).
- Dans tous ces cas, l'allure vaut 1.
(V : S22, S23 ; exemple 3.)

R58. [É1] Contrôle. Un joueur tente le geste `CONTROLER` au pas où un ballon libre, jouable du pied (R15), passe à `controle.rayon` ou moins de lui. Exceptions : le dernier joueur à avoir touché le ballon, pendant `controle.delai_passeur` pas ; un joueur qui vient de rater un contrôle, pendant `controle.delai_apres_echec` pas ; un tir ne se contrôle pas. Si plusieurs joueurs le peuvent au même pas, seul tente celui que le ballon rencontre en premier sur son segment. (V : S11, S22.)

R59. [É1] Réussite d'un contrôle : p = bornerP(`controle.reussite_base` − `controle.perte_vitesse` × max(0, vitesse du ballon − `controle.vitesse_facile`) − `controle.perte_pression` × pression du joueur − `controle.perte_interception` (si le ballon est en mouvement et que le dernier joueur à l'avoir touché est un adversaire) − `controle.perte_rebond` (si le ballon est à plus de `controle.hauteur_rebond` du sol) + `controle.gain_technique` × (n(controle) − 0,5)). Tirage U du flux `physique` : réussi si U < p, et le ballon devient `tenu`. Sinon le contrôle est raté : le ballon devient libre, à l'arrêt, à `controle.rebond` du joueur, dans la direction U' × 360 degrés. Chaque tentative écrit un événement `controle`. (V : S23.)

R60. [É1] Issue d'une passe, d'un centre ou d'un dégagement. Elle est fixée par le premier joueur qui touche le ballon après la frappe (tentative de contrôle, ou tête à l'étape 2) : `recue` si c'est un partenaire ; `interceptee` si c'est un adversaire qui réussit son contrôle ; `contree` si c'est un adversaire qui rate son contrôle ou qui joue le ballon de la tête ; `hors_jeu` selon R62. Si le ballon sort avant tout contact : `sortie`. Si la période se termine avant : `sans_suite`. L'événement porte le lieu d'arrivée (`arrivee`) et le pas de l'issue (`pas_fin`). (V : S11, S22, S24, S26.)

R61. [É1] Conduite et temporisation. En conduite, le porteur vise D (R44) à l'allure 1 ; sa vitesse maximale est multipliée par `conduite.part_vitesse` ; le ballon reste `tenu`. En temporisation, il reste sur place. Une conduite écrit un événement `conduite` quand elle se termine. Un ballon `tenu` ne peut être pris au porteur que par un duel (R81) : à l'étape 1 seule, il ne peut donc pas l'être. (V : S20.)

### H. Hors-jeu, sorties et remises en jeu

R62. [É1] [AV] Hors-jeu. Un joueur est en position de hors-jeu si son u est strictement supérieur aux trois nombres de R26 : le u du ballon, le u de l'avant-dernier adversaire, 52,5. Au pas de la frappe d'une passe ou d'un centre, chaque partenaire en position de hors-jeu est signalé. Si un joueur signalé est le premier à toucher le ballon, le jeu s'arrête : événement `hors_jeu`, puis `ballon_mort`, et l'issue de la passe est `hors_jeu`. Les signalements tombent dès qu'un autre joueur touche le ballon. Il n'y a pas de hors-jeu sur une touche, un six mètres ou un dégagement. (V : S26.)

R63. [É1] [Q4] Sorties. Le ballon sort quand sa position au sol franchit une ligne de touche (`ballon_mort`, issue `touche`) ou une ligne de but hors du cadre (`ballon_mort`, issue `sortie_de_but`). Il n'y a pas de corner avant l'étape 6 : toute sortie de but, quel que soit le dernier joueur à avoir touché le ballon, donne un six mètres à l'équipe qui défend ce but. (V : S24, S25.)

R64. [É1] But. Un ballon qui franchit une ligne de but dans le cadre sans être arrêté (R69) écrit un événement `but`, puis `ballon_mort`, issue `but`. Le buteur est le dernier joueur à avoir touché le ballon. Aucune règle ne lit le nombre de buts. (V : S27.)

R65. [É1] [Q4] Qui remet le ballon en jeu, et où :

| Cause du ballon mort | Remise | Équipe | Lieu | Tireur |
|---|---|---|---|---|
| `touche` | `touche`, jouée au pied | L'adversaire du dernier joueur à avoir touché le ballon | Le point de sortie, sur la ligne | Le joueur de champ de cette équipe le plus proche du lieu au pas du ballon mort |
| `sortie_de_but` | `six_metres` | Celle qui défend ce but | u = 5,5 ; v = 0 | Son gardien |
| `but` | `coup_d_envoi` | Celle qui a encaissé | Le centre du terrain | Son joueur de champ le plus proche du centre |
| `faute` [Q1] | `coup_franc` | Celle de la victime | Le lieu de la faute ; si ce lieu est dans la surface de réparation du fautif, le point le plus proche sur la limite de cette surface (pas de penalty avant l'étape 6) | La victime |
| `hors_jeu` | `coup_franc` | L'adversaire du joueur signalé | La position du joueur signalé au pas de la frappe | Le joueur de champ le plus proche du lieu |
| Début de période | `coup_d_envoi` | Selon R5 | Le centre du terrain | Comme pour un but |

(V : S24 à S27, S34 ; chaque ligne `remise_en_jeu` de la visionneuse porte son `type`.)

R66. [É1] [Q4] Déroulement d'un ballon mort. Le compteur de ballon en jeu s'arrête. Le ballon est posé au lieu de la remise. La possession passe à l'équipe qui remet (événement `possession`, issue `remise`, si elle change ; toujours écrit au coup d'envoi d'une période). Le tireur marche vers le ballon (motif `remise`). Les autres rejoignent leur position visée, calculée avec le ballon au lieu de la remise ; la cible d'un adversaire à moins de `remise.distance_adverse` du ballon est repoussée à cette distance. Sur un coup d'envoi, toute cible est ramenée dans son propre camp. (V : S24, les pastilles se replacent pendant que l'horloge de jeu effectif est arrêtée.)

R67. [É1] [Q4] La remise est jouée au premier pas où le tireur est à `controle.rayon` ou moins du ballon et où `remise.delai` pas au moins se sont écoulés depuis le ballon mort. Ce pas écrit un événement `remise_en_jeu` ; le ballon devient `tenu` par le tireur, qui décide aussitôt selon R50 ; le compteur de ballon en jeu repart. La passe qui suit porte le champ `remise`. (V : S24, la ligne `passe` qui suit la remise porte `remise` : `touche`.)

### I. Gardien provisoire

R68. [É1] Placement. Le gardien provisoire vise le point situé à `gardien_provisoire.avancee` du centre de son but, sur le segment qui va de ce centre au ballon. Il se déplace selon R8, avec `gardien_provisoire.vitesse` et `gardien_provisoire.acceleration`. Motif : `gardien`. (V : S16, la pastille du gardien glisse devant son but en suivant le ballon.)

R69. [É1] Arrêt. Sur un tir `cadre` non contré, le gardien tente le geste `ARRETER` au point `franchit`. Sa portée = `gardien_provisoire.portee` + `gardien_provisoire.vitesse_plongeon` × max(0, durée du vol − `gardien_provisoire.reaction`), la durée du vol étant la longueur de la trajectoire jusqu'à la ligne divisée par la vitesse du tir. Si l'écart entre y et la position en largeur du gardien au pas de la frappe est au plus cette portée : événement `arret`, issue `capte`, le gardien tient le ballon (`possession`, issue `gardien`). Sinon : but (R64). Aucun tirage, aucun attribut. (V : S16 ; exemple 2.)

R70. [É1] Un ballon libre qui n'est pas un tir, à 2,44 mètres de haut ou moins, et qui passe à `gardien_provisoire.portee` ou moins du gardien, est pris par lui sans tirage (événement `controle`, issue `reussi`). (V : S28.)

R71. [É1] Relance. Ballon en main, le gardien provisoire ne subit aucune pression et ne peut pas être taclé. Il décide une seule fois, `gardien_provisoire.delai_relance` pas après avoir obtenu le ballon (ou selon R67 sur un six mètres) : il n'évalue que les passes (R37 à R39, R48, R49), avec le niveau `gardien_provisoire.niveau` / 100 pour tous ses attributs. S'il ne voit aucun partenaire, il dégage (R53). (V : S28.)

R72. [É1] Le gardien provisoire ne conduit pas, ne dribble pas, ne tire pas, ne centre pas et ne dispute aucun duel. Il compte comme un joueur pour le hors-jeu (R26, R62) et pour la fermeture d'une ligne de passe (R37). (V : S28, S35.)

R73. [É1] Il ne lit ni sa position dans les photos, ni son rôle, ni ses attributs. Ses règles et ses valeurs sont les mêmes pour les deux équipes. (V : S39, changer la position du gardien dans une photo ne change pas l'empreinte, et l'en-tête le signale.)

R74. [É1] Il sera remplacé à l'étape 7 par le gardien du chapitre 7 (placement sur un arc, sorties, arrêt selon les réflexes, relance selon la consigne). Tout ce qui dépend de lui, buts compris, est hors des tests. (V : bandeau « GARDIEN PROVISOIRE » dans la visionneuse, demandé à la Technique.)

### J. Défense et duels (étape 2)

R75. [É2] Défenseur désigné. C'est le « défenseur face au porteur » du chapitre 7. Parmi les joueurs de champ de l'équipe sans ballon, c'est celui qui a le plus petit temps d'accès au porteur (R57), à condition que le porteur soit dans son rayon de sortie : `defense.rayon_sortie` × (1 + s(effort_pressing) × `defense.part_sortie`). Si personne ne remplit la condition, il n'y a pas de défenseur désigné et le bloc reste en place. Il n'y en a jamais quand le porteur est le gardien provisoire. La désignation est revue tous les `defense.periode` pas. (V : S29.)

R76. [É2] Le défenseur désigné choisit, à chaque désignation, la plus haute de trois notes ; à égalité, dans cet ordre.
- Cadrer : `defense.cadrer_base` + `defense.cadrer_danger` × valeur du lieu du porteur, pour l'équipe du porteur (R34). Cible : le point à `defense.distance_cadrage` du porteur, sur le segment porteur – centre de son propre but. Motif `cadrage`.
- Couper une ligne de passe : `defense.couper_base` + `defense.couper_valeur` × max(0, valeur du lieu de X − valeur du lieu du porteur), valeurs pour l'équipe du porteur. X est le partenaire du porteur de plus haute valeur parmi ceux dont la ligne de passe [porteur, X] passe à `defense.portee_coupe` ou moins du défenseur ; sans X, pas de note. Cible : le point de ce segment le plus proche du défenseur, à `defense.distance_cadrage` au moins du porteur. Motif `coupe_ligne`.
- Presser : `defense.presser_base` + `defense.presser_curseur` × s(effort_pressing) − `defense.presser_par_metre` × distance au porteur, plus `defense.presser_ballon_libre` si le ballon n'est pas `tenu`. Cible : le porteur. Motif `pressing`.
L'allure vaut 1. Ce sont des déplacements, pas des gestes. Le plan de pressing collectif n'arrive qu'à l'étape 4. (V : S29, S30.)

R77. [É2] [AV] Alignement de la ligne. Le u visé de chaque membre de la ligne défensive (R22) devient celui du meneur, calculé après R23 et R24. Motif `alignement`. (V : S36 ; exemple 3.)

R78. [É2] [AV] Marquage. Pour un joueur de champ sans ballon qui n'est pas le défenseur désigné : soit X l'adversaire de champ, autre que le porteur, le plus proche de sa position visée T, s'il est à `marquage.rayon` ou moins de T. Soit M le point à `marquage.distance` de X, sur le segment X – centre de son propre but. T devient T + k × (M − T), avec k = `marquage.part_base` × (1 + s(serrage_marquage)). Pour un membre de la ligne, seule la composante v change. Motif `marquage`. (V : S37.)

R79. [É2] [AV] Couverture. Quand un défenseur désigné existe, son partenaire de champ le plus proche de la position visée T0 qu'il a quittée déplace sa propre cible T vers T0 : T devient T + `defense.part_couverture` × (T0 − T). Motif `couverture`. (V : S38.)

R80. [É2] [Q5] Tenter un tacle. Le défenseur désigné tente le geste `TACLER` au pas où il est à `tacle.distance` ou moins du porteur, hors délai de R84, si la chance Pdef qu'il estime par R83 est au moins `tacle.seuil` − A × `tacle.part_agressivite`. A = borner(s(agressivite_duel) + s(bloc.agressivite_tacles), −1, 1). (V : S31, S32.)

R81. [É2] [Q2] Duel au sol. Un duel au sol naît d'un geste `TACLER` (R80) ou d'un geste `DRIBBLER` (R47) qui vise un adversaire à portée. Les deux gestes au même pas, l'un visant l'autre, font un seul duel. Un duel est résolu en une fois et écrit un seul événement `duel`. (V : S31, S33.)

R82. [É2] [Q1] Faute. Avant de résoudre le duel : Pfaute = borner(`faute.base` + `faute.part_dos` (si le tacle vient de dos, R83) + `faute.part_agressivite` × A, `faute.min`, `faute.max`). Tirage U du flux `arbitre` : si U < Pfaute, le duel donne une faute du défenseur (événements `duel`, issue `faute`, puis `faute`, puis `ballon_mort`). L'arbitre est neutre : ni sévérité variable, ni avantage, ni carton à ces étapes. (V : S34.)

R83. [É2] Résolution, s'il n'y a pas faute. Pdef = bornerP(`duel_sol.base` + `duel_sol.poids_attributs` × (n(tacle) du défenseur − n(dribble) du porteur) + `duel_sol.poids_angle` × a + `duel_sol.poids_vitesse` × e).
- a, l'angle : soit φ l'angle entre la direction de jeu du porteur (sa vitesse si elle dépasse `duel_sol.vitesse_direction`, sinon la direction du but adverse) et la direction du défenseur vu du porteur. a = +1 si φ ≤ `duel_sol.angle_face` degrés (de face), 0 jusqu'à `duel_sol.angle_dos` degrés (de côté), −1 au-delà (de dos).
- e, l'écart de vitesse : borner((vitesse du défenseur − vitesse du porteur) / `duel_sol.ecart_vitesse`, −1, 1).
Tirage U du flux `physique` : si U < Pdef, issue `ballon_gagne` ; sinon, issue `defenseur_elimine`. (V : S31 sur vingt graines : les trois issues apparaissent.)

R84. [É2] Suites. `ballon_gagne` : le défenseur tient le ballon (`possession`, issue `tacle`). `defenseur_elimine` : le défenseur ne bouge plus et ne tente rien pendant `duel_sol.duree_elimination` pas (motif `elimine`) ; le porteur garde le ballon et, s'il dribblait, conduit vers D (R47). `faute` : R65. Un même porteur ne dispute pas deux duels au sol à moins de `duel_sol.delai` pas d'écart. (V : S31, S33.)

R85. [É2] [Q2] Duel aérien. Au premier pas où un ballon lobé redescend à hauteur de tête (R15) avec, à `duel_aerien.rayon` ou moins de lui au sol, au moins un joueur de champ de chaque équipe, le plus proche de chaque équipe tente le geste `DISPUTER_DE_LA_TETE`. Portée d'un joueur : Rj = taille / 100 + `duel_aerien.detente` × n(detente) + `duel_aerien.timing` × (n(timing) − 0,5). Chance du joueur A : bornerP(0,5 + `duel_aerien.pente` × (RA − RB)). Tirage U du flux `physique`. Événement `duel`, type `aerien`. S'il n'y a des joueurs que d'une équipe, il n'y a pas de duel : le ballon continue de descendre et se contrôle du pied (R58). (V : S35.)

R86. [É2] Le vainqueur d'un duel aérien joue le ballon de la tête : le ballon devient libre au sol, à la vitesse `duel_aerien.vitesse_tete`, vers son partenaire de champ le plus proche (ou vers le centre du but adverse s'il n'y en a aucun à moins de `duel_aerien.portee_tete`), direction tournée de z × `duel_aerien.erreur_angle` degrés. Ce n'est pas un événement `passe`. La possession ne change que si un joueur obtient ensuite le ballon `tenu` (R17). (V : S35.)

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
| Tacle | `TACLER` | L'adversaire visé | 2 |
| Duel aérien | `DISPUTER_DE_LA_TETE` | Rien | 2 |

Les motifs de déplacement écrits par la décision : `placement`, `demarquage`, `reception`, `interception`, `ballon_libre`, `remise`, `gardien`, et à l'étape 2 `cadrage`, `coupe_ligne`, `pressing`, `alignement`, `marquage`, `couverture`, `elimine`. (V : `./simu verifier`, tests du contrat ; « anomalies techniques » à 0 sous le tableau de `./simu lot --matchs 1000`.)

R88. [É1] Le moteur déclare dans l'en-tête du journal, champ `reglages_tactiques_non_lus`, chaque réglage présent dans l'entrée qu'il ne lit pas (liste dans « Données »). Changer un réglage non lu ne change pas l'empreinte du match ; changer un réglage lu la change. (V : S39.)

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

| N° | Nom | Étape | Mise en place | Ce qu'on doit voir |
|---|---|---|---|---|
| S01 | `course` | 1 | Terrain de 40 × 30. Un joueur, pas de ballon, une cible à 30 mètres | La pastille accélère, atteint sa vitesse, s'arrête sur la cible. Variante avec `vitesse` à 90 : elle arrive plus tôt. Variante avec une cible hors du terrain : elle s'arrête sur la ligne |
| S02 | `ballon-au-sol` | 1 | Terrain de 60 × 30. Ballon lancé au sol à 12 m/s, aucun joueur | Le ballon ralentit et s'arrête à 48 mètres de son départ |
| S03 | `ballon-lobe` | 1 | Ballon lobé de 30 mètres. Un joueur figé sous le sommet de la trajectoire, un joueur au point de chute | Le premier ne touche pas le ballon. Deux rebonds, puis le ballon roule. Le second le contrôle |
| S04 | `photos` | 1 | Terrain entier. L'équipe A seule. Le ballon est déplacé par la situation d'un centre de zone au suivant | Le bloc entier glisse avec le ballon. Calque des vingt zones |
| S05 | `bloc-hauteur` | 1 | Équipe A sans ballon ; un porteur B figé au centre. Variantes `bloc.hauteur` cran 1 et cran 5 ; `bloc.hauteur_ligne` cran 1 et cran 5 | Entre les deux variantes, tout le bloc est décalé de 20 mètres ; pour la ligne seule, les quatre défenseurs de 12 mètres |
| S06 | `compacite` | 1 | Comme S05. Variantes `bloc.compacite` cran 1 et cran 5 | Distance entre le joueur de champ le plus haut et le plus bas : 36,4 mètres au cran 1, 19,6 au cran 5 (scénario de base, ballon au centre). À l'étape 2, une fois la ligne alignée (R77) : 32,5 et 17,5 |
| S07 | `largeur` | 1 | Équipe A en possession, porteur figé au centre. Variantes `progression.largeur` cran 1 et cran 5 | Écart entre les deux joueurs les plus excentrés : 44,8 mètres au cran 1, 67,2 au cran 5 |
| S08 | `hors-jeu-placement` | 1 | Équipe A en possession, porteur figé au centre. Quatre défenseurs B et leur gardien, que la situation fait monter | Les attaquants A reculent avec la ligne B et ne dépassent jamais l'avant-dernier adversaire |
| S09 | `demarquage` | 1 | Terrain de 40 × 30. Porteur A figé, un partenaire à 15 mètres, un adversaire figé sur la ligne entre eux. Variantes `rayon_liberte` cran 1 et cran 5 | Cran 1 : le partenaire ne bouge pas. Cran 5 : il s'écarte de 8 mètres et la ligne de passe s'ouvre |
| S10 | `replacement` | 1 | Un joueur A sans ballon placé à 12 mètres de sa position visée. Variantes `rigueur_replacement` cran 1 et cran 5 | Il y revient plus vite au cran 5 (allure 1) qu'au cran 1 (allure 0,4) |
| S11 | `passe-libre` | 1 | Terrain de 40 × 30. Porteur A, un partenaire à 15 mètres, aucun adversaire | Passe au sol, contrôle. Lignes `passe` (issue `recue`) et `controle` (issue `reussi`). Le receveur garde le ballon deux pas avant de rejouer |
| S12 | `ligne-fermee` | 1 | Porteur A, deux partenaires symétriques, un adversaire figé sur une des deux lignes de passe | La passe va au partenaire libre. Sur vingt graines, avec `qualite_decision` à 10, quelques passes vont vers la ligne fermée ; à 90, aucune |
| S13 | `risque-passe` | 1 | Porteur A au milieu ; un partenaire en retrait, ligne ouverte ; un partenaire avancé, ligne à moitié fermée. Variantes `risque_passe` cran 1 et cran 5 | Cran 1 : passe en retrait. Cran 5 : passe en avant |
| S14 | `jeu-court-jeu-long` | 1 | Terrain entier, onze contre onze, une minute de jeu à partir d'un six mètres de A. Variantes `relance.type` : `courte` et `longue` | `courte` : passes au sol vers les joueurs proches. `longue` : passes lobées de plus de 20 mètres. La ligne `phase` passe de `relance` à `attaque_placee` |
| S15 | `vision` | 1 | Porteur A ; un partenaire à 10 mètres ; un partenaire à 35 mètres, libre et mieux placé. Variantes `vision` à 10 et à 90 | À 10 (portée 20 mètres), il ne joue jamais le partenaire lointain. À 90, il le joue |
| S16 | `tir-arret` | 1 | Demi-terrain. Tireur A à 16 mètres face au but, gardien provisoire B | Lignes `tir` puis `arret` ou `but`. Le tir part du côté opposé au gardien. Le gardien glisse devant son but |
| S17 | `tir-contre` | 1 | Comme S16, plus un défenseur B figé à 3 mètres du tireur sur la trajectoire | Ligne `tir`, issue `contre`. Le ballon s'arrête à 3 mètres du défenseur, côté tireur |
| S18 | `tirs-de-loin` | 1 | Porteur A à 20 mètres face au but, un partenaire à 10 mètres sur le côté. Variantes `dernier_tiers.tirs_de_loin` cran 1 et cran 5 | Cran 1 : il passe. Cran 5 : il tire |
| S19 | `centre` | 1 | Porteur A sur l'aile, près de la ligne de fond ; deux partenaires près du point visé ; un défenseur B figé qui ferme la conduite vers le but ; gardien provisoire | Ligne `centre` : ballon lobé vers le point Z. Variantes du curseur `centre` cran 1 et cran 5, sans le défenseur : cran 1, il conduit ; cran 5, il centre |
| S20 | `conduite` | 1 | Porteur A au milieu, 20 mètres libres devant lui, un partenaire en retrait | Il conduit vers le but (ligne `conduite`). Variante avec un adversaire figé à 1 mètre devant lui : il passe ou change de direction |
| S21 | `degagement` | 1 | Porteur A dans sa zone de relance, deux adversaires figés à 1,5 mètre, aucun partenaire vu | Ligne `degagement` : ballon lobé d'environ 45 mètres |
| S22 | `interception` | 1 | Passe forcée de 20 mètres. Un adversaire B (`anticipation` 90) à 2 mètres de la trajectoire | B coupe la trajectoire. Lignes `controle` (nature `interception`), `passe` (issue `interceptee` ou `contree`), `possession` (issue `interception`) |
| S23 | `controle-rate` | 1 | Passe forcée à 25 m/s vers un partenaire à 10 mètres, un adversaire figé à 1 mètre de lui. Vingt graines | Sur certaines graines, `controle` issue `rate` : le ballon s'arrête à 2 mètres et le joueur le plus proche va le chercher |
| S24 | `touche` | 1 | Passe forcée vers la ligne de touche | `ballon_mort` (issue `touche`). L'horloge de jeu effectif s'arrête au moins 5 secondes ; les pastilles se replacent ; aucun adversaire à moins de 9 mètres du ballon. `remise_en_jeu` (type `touche`), puis `passe` avec `remise` : `touche` |
| S25 | `six-metres` | 1 | Tir forcé à côté du but. Variante : passe forcée d'un défenseur derrière sa propre ligne de but | Dans les deux cas : `ballon_mort` (issue `sortie_de_but`), puis six mètres tiré par le gardien provisoire. Pas de corner |
| S26 | `hors-jeu` | 1 | Passe forcée vers un attaquant figé derrière l'avant-dernier défenseur | Lignes `hors_jeu`, `ballon_mort` (issue `hors_jeu`), `passe` (issue `hors_jeu`), puis coup franc pour l'autre équipe |
| S27 | `but-engagement` | 1 | Tir forcé à 8 mètres, gardien provisoire figé au poteau opposé | Lignes `tir` (issue `cadre`), `but`, `ballon_mort` (issue `but`). Coup d'envoi par l'équipe qui a encaissé, chacun dans son camp |
| S28 | `gardien-relance` | 1 | Passe forcée trop longue, qui arrive au gardien provisoire adverse ; un attaquant près de lui | Le gardien prend le ballon (`possession`, issue `gardien`), attend 3 secondes, relance par une passe. L'attaquant ne le tacle pas |
| S29 | `cadrage` | 2 | Porteur A qui conduit vers le but, un défenseur B à 6 mètres. Variante : B à 15 mètres | B se place à 2 mètres, entre le porteur et son but, et recule avec lui (motif `cadrage`). Variante : B ne sort pas |
| S30 | `presser-couper` | 2 | (a) Porteur A figé au milieu, défenseur B à 2 mètres ; variantes `effort_pressing` cran 1 et cran 5. (b) Porteur A figé au milieu, un partenaire A à 25 mètres du but de B, un défenseur B entre les deux | (a) Cran 1 : B cadre. Cran 5 : B court sur le porteur (motif `pressing`). (b) B se met sur la ligne de passe (motif `coupe_ligne`) |
| S31 | `tacle` | 2 | Porteur A qui conduit droit sur un défenseur B, attributs égaux. Vingt graines | Ligne `duel`, type `sol`. Selon la graine : `ballon_gagne`, `defenseur_elimine` (B reste immobile une seconde), plus rarement `faute` |
| S32 | `agressivite` | 2 | Défenseur B plus rapide qui rattrape le porteur A par derrière. Variantes `bloc.agressivite_tacles` cran 1 et cran 5 | Cran 1 : aucun tacle. Cran 5 : B tacle de dos ; sur vingt graines, plus de fautes qu'en S31 |
| S33 | `dribble` | 2 | Porteur A (`dribble` 80, curseur `dribble` cran 5) face à un défenseur B figé (`tacle` 30) à 1,5 mètre, aucun partenaire | Geste `DRIBBLER`, ligne `duel` (déclencheur `dribble`), le plus souvent `defenseur_elimine` : A passe |
| S34 | `faute` | 2 | Comme S32 au cran 5, sur une graine qui donne une faute. Variante dans la surface de réparation de B | Lignes `duel` (issue `faute`), `faute`, `ballon_mort`, puis coup franc tiré par la victime. Variante : coup franc sur la limite de la surface, pas de penalty |
| S35 | `duel-aerien` | 2 | Passe lobée forcée de 30 mètres vers un joueur A de 190 cm, marqué par un joueur B de 170 cm. Vingt graines. Variantes : sans B ; chute à 1 mètre du gardien provisoire | Ligne `duel`, type `aerien`, gagné par A environ quatre fois sur cinq, puis tête vers un partenaire. Sans B : pas de duel, contrôle du pied. Près du gardien : il prend le ballon, pas de duel |
| S36 | `ligne-alignee` | 2 | Comme S05 | Les quatre défenseurs sont à la même hauteur que le meneur de la ligne |
| S37 | `marquage` | 2 | Équipe A sans ballon ; un attaquant B figé à 5 mètres de la position visée d'un milieu A. Variantes `serrage_marquage` cran 1 et cran 5 | Cran 1 : le milieu reste à sa place. Cran 5 : il fait 60 % du chemin vers le point situé à 2 mètres de l'attaquant, côté but |
| S38 | `couverture` | 2 | Un porteur B fait sortir un défenseur A de sa place | Le partenaire le plus proche de la place quittée glisse à mi-chemin vers elle (motif `couverture`) |
| S39 | `reglage-non-lu` | 1 | `./simu match --graine 42` avec le scénario de base, puis avec une tactique identique où l'on a ajouté un lien, un circuit et changé la position du gardien dans une photo | Même empreinte ; l'en-tête liste ces réglages dans `reglages_tactiques_non_lus`. Puis changer `bloc.hauteur` : l'empreinte change |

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
| `roles` | table, emplacement → trois rôles | `relance`, `attaque_placee`, `defense` ; chacun porte les seize curseurs du chapitre 6 |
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

Un curseur n'est lu que dans le rôle où il a un sens : les curseurs « balle au pied » et `rayon_liberte` dans les rôles `relance` et `attaque_placee`, les curseurs « équipe sans ballon » dans le rôle `defense`.

**Les réglages reçus et non lus**, que le moteur déclare dans l'en-tête (R88). La colonne « Arrive à » donne l'étape du chapitre 7 dont le réglage dépend ; « non rattaché » veut dire que le doc ne le range dans aucune étape.

| Réglage reçu, non lu | Arrive à |
|---|---|
| Position du gardien dans les photos | Étape 7 (gardien) |
| `variantes` des photos (face à un pressing haut, face à un bloc bas) | Étape 5 |
| Rôle : `decrochage_profondeur`, `interieur_largeur`, `entre_les_lignes`, `entree_surface`, `soutien` | Étape 3 (appels, règles d'occupation) |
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

| Nom | Départ | Unité | Mécanisme modifié |
|---|---|---|---|
| `match.jeu_effectif_par_periode` | 16 800 | pas | Durée de ballon en jeu d'une période (R4). Choisie à l'intérieur de la fourchette de jeu effectif de `recherche/statistiques/01-reperes-moteur-etapes-1-2.md`, section 1, « Le dénominateur » [Q6] |
| `bornes.probabilite_min` | 0,05 | part | Plancher de toute réussite estimée ou tirée (bornerP) |
| `bornes.probabilite_max` | 0,95 | part | Plafond de toute réussite estimée ou tirée (bornerP) |
| `deplacement.vitesse_plancher` | 5,0 | m/s | Vitesse maximale d'un joueur dont l'attribut `vitesse` vaut 0 |
| `deplacement.vitesse_etendue` | 4,0 | m/s | Ce que l'attribut `vitesse` ajoute de 0 à 100 |
| `deplacement.acceleration_plancher` | 2,0 | m/s² | Accélération d'un joueur dont l'attribut `acceleration` vaut 0 |
| `deplacement.acceleration_etendue` | 4,0 | m/s² | Ce que l'attribut `acceleration` ajoute de 0 à 100 |
| `ballon.frottement` | 1,5 | m/s² | Ralentissement du ballon qui roule |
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
| `passe.perte_ligne` | 0,5 | part | Baisse quand un adversaire est sur la ligne de passe |
| `passe.perte_pression` | 0,2 | part | Baisse quand le passeur est sous pression maximale |
| `passe.gain_technique` | 0,2 | part | Écart de réussite estimée entre un attribut `passe` de 0 et de 100 |
| `passe.couloir_ouvert` | 3 | m | Distance d'un adversaire à la ligne au-delà de laquelle la ligne est ouverte |
| `passe.vitesse_estimee` | 13 | m/s | Vitesse de ballon supposée pour viser devant un partenaire en mouvement |
| `passe.lobee_distance_min` | 20 | m | Longueur à partir de laquelle la passe lobée est une option |
| `passe.lobee_reussite_base` | 0,80 | part | Réussite estimée d'une passe lobée, avant les pertes |
| `passe.lobee_perte_par_metre` | 0,005 | part par m | Baisse de la réussite estimée d'une passe lobée avec la longueur |
| `passe.lobee_perte_reception` | 0,4 | part | Baisse quand un adversaire est au point de chute |
| `passe.rayon_reception` | 5 | m | Distance au point de chute en deçà de laquelle un adversaire gêne |
| `passe.erreur_angle` | 2,0 | degrés | Écart-type de l'erreur de direction d'une passe, pour un facteur E de 1 |
| `passe.erreur_vitesse` | 0,05 | part | Écart-type de l'erreur de force d'une passe au sol |
| `passe.vitesse_arrivee` | 12 | m/s | Vitesse voulue du ballon à l'arrivée d'une passe au sol |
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
| `controle.reussite_base` | 0,95 | part | Réussite d'un contrôle facile |
| `controle.perte_vitesse` | 0,02 | part par m/s | Baisse par m/s de vitesse du ballon au-dessus de la vitesse facile |
| `controle.vitesse_facile` | 14 | m/s | Vitesse de ballon jusqu'à laquelle le contrôle n'est pas plus dur |
| `controle.perte_pression` | 0,15 | part | Baisse quand le joueur est sous pression maximale |
| `controle.perte_interception` | 0,25 | part | Baisse quand le ballon vient d'un adversaire (interception) |
| `controle.perte_rebond` | 0,10 | part | Baisse quand le ballon n'est pas au sol |
| `controle.hauteur_rebond` | 0,2 | m | Hauteur au-dessus de laquelle le ballon « n'est pas au sol » |
| `controle.gain_technique` | 0,2 | part | Écart de réussite entre un attribut `controle` de 0 et de 100 |
| `controle.rebond` | 2 | m | Distance à laquelle s'arrête le ballon après un contrôle raté |
| `controle.delai_apres_echec` | 5 | pas | Temps pendant lequel un joueur ne peut pas retenter un contrôle |
| `controle.delai_passeur` | 5 | pas | Temps pendant lequel le dernier joueur à avoir touché le ballon ne peut pas le contrôler |
| `anticipation.reaction_max` | 0,6 | s | Délai de réaction d'un joueur dont l'attribut `anticipation` vaut 0 |
| `chasse.marge_lobee` | 1,0 | s | Retard toléré pour qu'un adversaire aille disputer un ballon lobé |
| `remise.distance_adverse` | 9 | m | Distance tenue par les adversaires sur une remise en jeu [Q4] |
| `remise.delai` | 50 | pas | Temps minimal entre un ballon mort et sa remise en jeu [Q4] |
| `gardien_provisoire.avancee` | 2 | m | Distance entre le gardien provisoire et le centre de son but |
| `gardien_provisoire.vitesse` | 5 | m/s | Sa vitesse maximale |
| `gardien_provisoire.acceleration` | 4 | m/s² | Son accélération |
| `gardien_provisoire.portee` | 1,2 | m | Ce qu'il couvre sans bouger |
| `gardien_provisoire.vitesse_plongeon` | 4 | m/s | Ce qu'il couvre en plus par seconde de vol du tir |
| `gardien_provisoire.reaction` | 0,35 | s | Temps de vol pendant lequel il ne bouge pas encore |
| `gardien_provisoire.delai_relance` | 30 | pas | Temps pendant lequel il garde le ballon avant de relancer |
| `gardien_provisoire.niveau` | 50 | 0 à 100 | Niveau de tous ses attributs pour ses passes |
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
| `tacle.distance` | 1,5 | m | Distance au porteur en deçà de laquelle un tacle est possible |
| `tacle.seuil` | 0,50 | part | Chance estimée à partir de laquelle un défenseur tacle |
| `tacle.part_agressivite` | 0,20 | part | Ce que l'agressivité maximale retire à ce seuil |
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
| `duel_aerien.detente` | 0,6 | m | Ce que l'attribut `detente` ajoute à la portée de 0 à 100 |
| `duel_aerien.timing` | 0,2 | m | Ce que l'attribut `timing` ajoute ou retire à la portée |
| `duel_aerien.pente` | 1,5 | part par m | Chance gagnée par mètre de portée d'avance |
| `duel_aerien.vitesse_tete` | 8 | m/s | Vitesse du ballon joué de la tête |
| `duel_aerien.portee_tete` | 15 | m | Distance en deçà de laquelle la tête vise un partenaire |
| `duel_aerien.erreur_angle` | 20 | degrés | Écart-type de l'erreur de direction d'une tête |

### Sortie : les événements du journal

Le journal suit l'enveloppe du plan technique. Chaque événement porte les champs communs du contrat : `pas`, `genre`, `joueur` (son numéro), `position`, `issue`. Cette spécification y ajoute `equipe` (« A », « B » ou vide) pour tous, parce que les deux équipes peuvent avoir les mêmes numéros (demande à la Technique).

- **Positions.** `[x, y]` en mètres, au centimètre, dans le repère du terrain du plan technique : x de −52,5 à +52,5, y de −34 à +34.
- **Événements à issue différée.** Une passe, un centre, un dégagement, un tir ou une conduite porte le `pas` de son début et un champ `pas_fin` : il est écrit quand son issue est connue.
- **Aucune statistique.** Le journal ne compte rien : il écrit les événements. Tout total se calcule à partir d'eux.
- **Colonne « Moteurs ».** « Commun » : l'événement existe aussi dans le moteur de repli par zones, où toute position est donnée à la zone près. « Agents seulement » : l'événement, ou le champ nommé, n'existe que dans le moteur à agents.

| `genre` | `joueur` | `position` | `issue` (valeurs possibles) | Champs propres : type et plage | Moteurs |
|---|---|---|---|---|---|
| `debut_de_periode` | vide | vide | `periode_1`, `periode_2` | `sens` : pour chaque équipe, +1 (attaque vers les x croissants) ou −1 ; `engagement` : A ou B | Commun |
| `fin_de_periode` | vide | vide | `periode_1`, `periode_2` | aucun | Commun |
| `phase` | vide | le ballon | `relance`, `attaque_placee`, `phase_arretee` : la phase de l'équipe en possession (l'autre est en `bloc_defensif`) | `equipe` : celle en possession | Commun |
| `possession` | celui qui obtient le ballon ; vide sur une remise | le ballon | La cause : `interception` (contrôle réussi d'une passe, d'un centre ou d'un dégagement adverse que personne n'avait touché), `tacle` (duel au sol gagné), `ballon_libre` (contrôle réussi d'un ballon déjà touché depuis sa frappe : contrôle raté, tête, tir contré), `gardien` (arrêt ou prise du gardien provisoire), `remise` (ballon mort rendu à l'autre équipe) | `equipe` : celle qui gagne le ballon ; `perdue_par` : numéro du dernier porteur de l'autre équipe | Commun |
| `passe` | le passeur | le départ | `recue`, `interceptee`, `contree`, `sortie`, `hors_jeu`, `sans_suite` (R60) | `vise` : numéro du partenaire visé ; `point_vise` : [x, y] ; `trajectoire` : `sol` ou `lobee` ; `remise` : `non`, `coup_d_envoi`, `touche`, `six_metres` ou `coup_franc` ; `arrivee` : [x, y], lieu du premier contact ou de la sortie ; `touche_par` : numéro et équipe du premier joueur à toucher le ballon, vide en cas de sortie ; `pas_fin` | Commun. `point_vise` : agents seulement |
| `centre` | le centreur | le départ | Comme `passe` | Comme `passe`, sans `vise` ; `remise` vaut toujours `non` | Commun. `point_vise` : agents seulement |
| `degagement` | le joueur | le départ | Comme `passe`, sauf `hors_jeu` | Comme `centre` | Commun. `point_vise` : agents seulement |
| `controle` | celui qui tente | le joueur | `reussi`, `rate` | `nature` : `reception` (le ballon vient d'un partenaire), `interception` (il vient d'un adversaire, en mouvement), `ballon_libre` (ballon à l'arrêt) | Agents seulement |
| `conduite` | le porteur | le départ | `terminee` | `arrivee` : [x, y] ; `pas_fin` | Commun |
| `tir` | le tireur | le lieu du tir | `cadre`, `non_cadre`, `contre` (R55, R56) | `point_vise` : [y, h] en mètres, y écart au centre du but, h hauteur ; `franchit` : [y, h], point où la trajectoire franchit ou aurait franchi la ligne de but (y sans limite, h à partir de 0) ; `contre_par` : numéro et équipe du contreur, vide sinon ; `pas_fin` | Commun. `point_vise` et `franchit` : agents seulement |
| `arret` | le gardien provisoire | le gardien | `capte` | aucun | Commun |
| `but` | le dernier joueur à avoir touché le ballon | le point de la ligne franchi | `valide` | `equipe` : celle qui marque | Commun |
| `duel` | le vainqueur | le lieu du duel | Au sol : `ballon_gagne` (le défenseur gagne), `defenseur_elimine` (le porteur gagne), `faute` (le porteur obtient le coup franc : il est noté vainqueur). Aérien : `tete_gagnee` | `type` : `sol` ou `aerien` ; `perdant` : numéro ; `porteur` et `defenseur` : numéros, duel au sol seulement ; `declencheur` : `tacle`, `dribble`, `tacle_et_dribble` ou `tete` | Commun |
| `faute` [Q1] | le fautif | le lieu | `coup_franc` | `victime` : numéro | Commun |
| `hors_jeu` | le joueur signalé | sa position au pas de la frappe | `coup_franc` | aucun | Agents seulement |
| `ballon_mort` | le dernier joueur à avoir touché le ballon ; vide en fin de période | le lieu de la sortie ou de l'infraction | `touche`, `sortie_de_but`, `but`, `faute`, `hors_jeu`, `fin_de_periode` | `equipe_remise` : A ou B ; vide en fin de période | Commun |
| `remise_en_jeu` | le tireur | le ballon | `jouee` | `type` : `coup_d_envoi`, `touche`, `six_metres` ou `coup_franc` | Commun |

Les lignes `trame` (une par pas) sont « agents seulement ». Pour chaque joueur, cette spécification a besoin qu'elles portent sa position, son motif de déplacement et le geste qu'il tente ; pour le ballon, sa position, sa hauteur, son état (`tenu`, `libre`, `mort`) et le numéro du porteur (demande à la Technique).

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
| Type et vainqueur de chaque duel | `duel.type`, `duel.joueur`, `duel.issue` | Commun |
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

- Les règles R1 à R89 s'appliquent à l'équipe A et à l'équipe B, avec les mêmes valeurs de réglage. Aucune valeur n'est propre à une équipe.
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
9. Exécution (R51, R52) : E = (1 + 1,0 × 0,25) × (1 + 0) × (1,5 − 0,5) = 1,25. Avec z1 = +0,8 : erreur de direction = 0,8 × 2,0 × 1,25 = 2,0 degrés, ici du côté opposé à B6. Avec z2 = 0 : vitesse de départ = racine(12² + 2 × 1,5 × 17,0) = racine(195) = 13,96 m/s.
10. Trajet : le ballon parcourt 17 m en (13,96 − 12) / 1,5 = 1,31 s, soit 14 pas, et arrive à 12 m/s, à 17 × sin(2,0°) = 0,59 m de A10 : dans son rayon de contrôle, sans qu'il bouge. B6 reste à 2,76 m de la trajectoire : il ne peut pas la toucher.
11. Contrôle (R59) : ballon à 12 m/s (pas plus de 14), aucune pression sur A10 ; p = 0,95. Avec U = 0,40 : réussi.
12. Journal : une ligne `passe` (joueur 7, équipe A, `vise` 10, `trajectoire` `sol`, `remise` `non`, issue `recue`, longueur d'environ 17 m entre `position` et `arrivee`), puis une ligne `controle` (joueur 10, nature `reception`, issue `reussi`).

### Exemple 2, cas limite : un tir à 16 mètres, à un centimètre de la barre et à trois centimètres du gardien

Le tireur A10 est en (89 ; 0), à 16 m du centre du but, immobile, sans pression, cône de tir vide. Le gardien provisoire B est sur l'axe, à 2 m de son but (R68).

1. Estimation (R40, R41) : θ = 2 × arctan(3,66 / 16) = 25,77 degrés. p = 0,60 − 0,02 × 16 − 0,3 × (1 − 25,77 / 30) = 0,60 − 0,32 − 0,042 = 0,238. Note = 1,0 × 0,238 − 0,05 × 0,762 = 0,200.
2. Point visé (R42) : le gardien est sur l'axe, égalité, donc poteau de droite : y = 3,66 − 1,0 = 2,66 m ; h = 1,0 m. Vitesse du tir (R54) : 18 + 0,5 × 10 = 23 m/s. E = 1 × 1 × 1 = 1.
3. Direction sans erreur : angle horizontal = arctan(2,66 / 16) = 9,44 degrés ; distance au sol jusqu'au point visé = 16,22 m ; élévation = arctan(1,0 / 16,22) = 3,53 degrés.
4. **Sans erreur** (z1 = 0, z2 = 0) : `franchit` = (2,66 ; 1,00), tir `cadre` (R56). Longueur du vol = racine(16,22² + 1,0²) = 16,25 m, durée 16,25 / 23 = 0,707 s. Portée du gardien (R69) = 1,2 + 4 × (0,707 − 0,35) = 2,626 m. L'écart est de 2,66 m, plus que 2,626 : **but, pour 3 centimètres**.
5. **Avec z1 = −0,5 et z2 = +1,0** : angle horizontal = 9,44 − 0,5 × 4 = 7,44 degrés, donc y = 16 × tan(7,44°) = 2,09 m ; distance au sol jusqu'à la ligne = 16 / cos(7,44°) = 16,14 m ; élévation = 3,53 + 1,0 × 3 = 6,53 degrés, donc h = 16,14 × tan(6,53°) = 1,85 m. Tir `cadre`. Durée du vol = racine(16,14² + 1,85²) / 23 = 0,706 s ; portée = 1,2 + 4 × 0,356 = 2,624 m ; l'écart de 2,09 m est plus petit : **`arret`, issue `capte`**.
6. **Avec z1 = −0,5 et z2 = +1,7** : élévation = 3,53 + 5,1 = 8,63 degrés ; h = 16,14 × tan(8,63°) = 2,449 m, au-dessus de 2,44 : tir **`non_cadre`, pour un centimètre**. Le ballon sort : `ballon_mort`, issue `sortie_de_but`, puis six mètres (R63, R65).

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
- **Fin de période pendant une action.** La période s'arrête au pas exact (R4) : `ballon_mort`, issue `fin_de_periode` ; une passe ou un tir en cours reçoit l'issue `sans_suite`. Une période ne peut pas finir pendant un ballon mort.
- **Valeur de réglage à zéro.** `placement.rayon_liberte_max` à 0 : aucun démarquage. `remise.delai` à 0 : la remise est jouée dès que le tireur est au ballon. `ballon.frottement` à 0 : un ballon au sol ne s'arrête plus et finit par sortir. `decision.bruit` à 0 : le porteur choisit toujours la meilleure note.
- **Cran maximal partout.** `bloc.hauteur` et `bloc.hauteur_ligne` au cran 5 : la ligne monte de 16 m par rapport aux photos ; les cibles restent dans le terrain.
- **Fichier incomplet ou faux** (photo manquante, cran à 6, clé inconnue). Le match ne démarre pas : le module Données s'arrête avec un message qui nomme le fichier et la clé (plan technique, « Données »).
- **Réglage non lu fourni.** Le match se joue ; l'en-tête le signale (R88).

## Critères d'acceptation

Ce que Raphaël doit pouvoir constater lui-même. Rien de ceci n'est constatable aujourd'hui : aucun code n'existe.

1. `./simu match --graine 42`, lancé deux fois, affiche la même empreinte ; avec `--graine 43`, une autre.
2. `./simu rejouer --graine 42` ouvre un match en pastilles, onze contre onze, avec le bandeau « GARDIEN PROVISOIRE ». La liste des événements contient des lignes `passe`, `controle`, `tir`, `possession`, `ballon_mort`, `remise_en_jeu`, et après l'étape 2 des lignes `duel`.
3. À la fin de l'étape 1, chacune des situations S01 à S28 et S39 montre ce que dit sa ligne du tableau. À la fin de l'étape 2, S29 à S38 aussi.
4. Pour chacun des dix-neuf réglages lus : la situation indiquée, jouée dans ses deux variantes avec la même graine, montre une différence visible à l'œil, et les deux empreintes diffèrent.
5. Changer un réglage non lu ne change pas l'empreinte, et l'en-tête le nomme (S39).
6. Dans tout match complet, le temps de ballon en jeu vaut exactement deux fois `match.jeu_effectif_par_periode`, et l'horloge de jeu effectif s'arrête à chaque ballon mort.
7. L'exemple 3 se retrouve au centimètre dans la visionneuse (positions visées), et l'exemple 1 dans une situation dédiée : A7 passe à A10 sur toutes les graines. Pour l'exemple 2, sur toute graine, la ligne `tir` et sa suite (`arret`, `but` ou `ballon_mort`) respectent R54, R56 et R69.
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
4. Les situations de test. L'entrée d'un match ne prévoit ni terrain réduit ni état de départ. Une situation doit pouvoir imposer : les dimensions du terrain ; une partie seulement des joueurs ; leurs positions et leurs vitesses de départ ; l'état du ballon et le porteur ; des joueurs « figés » ; un premier geste « forcé » ; un ballon ou des joueurs déplacés par la situation (S04, S08) ; une durée. Tout cela par l'entrée, sans règle cachée dans le code.
5. La lecture stricte et les réglages non lus. Les clés des réglages non lus sont connues et obligatoires ; leur valeur peut être `null`. Une valeur non `null` est transmise au moteur sans contrôle de forme, tant que la spécification de son étape n'a pas fixé cette forme.
6. Trois flux de hasard nommés `decision`, `physique`, `arbitre`, et dans le Noyau un tirage de loi normale centrée réduite, coupé à −3 et +3.
7. Le champ `regard` d'un déplacement : écrit (vers le ballon), sans effet à ces étapes. À garder ou à repousser à l'étape 3, au choix de l'Architecte.
8. Dans la visionneuse, de quoi vérifier les règles (aucun soin graphique demandé) : l'état du ballon, l'horloge de jeu effectif, la phase, le motif d'un joueur désigné, les calques des zones, de la ligne défensive et de la valeur du terrain, la ligne « ligne défensive et meneur », le bandeau « GARDIEN PROVISOIRE ».
9. `jeu/donnees/par-defaut.json` : le scénario `base` à partir du premier match complet.
10. Les fichiers d'équipe d'essai ne portent que les dix-sept champs du tableau « Entrée : un joueur ».
11. Le fichier de réglages du moteur `agents` reçoit les 179 valeurs du tableau « Les valeurs de réglage du moteur », avec leurs unités et leurs mécanismes.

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




