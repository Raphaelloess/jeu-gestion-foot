# Cycle 2.6, lot 1 : densité défensive et fermeture des lignes de passe (R116 à R118)

SOURCE : objectif de Raphaël du 2026-12-16 (« une défense collective capable de contrôler les espaces, de fermer les lignes de passe, de coordonner les interventions et de protéger la zone dangereuse, tout en permettant aux attaquants de créer des déséquilibres par leurs décisions individuelles » ; « corriger les comportements qui produisent les situations de jeu, pas les statistiques ») ; chapitre 7 du doc (« Placement sans ballon » : couverture, alignement, marquage ; « Duels et défense » : couper une ligne de passe) ; chapitre 6 (curseur « serrage du marquage » de l'équipe sans ballon) ; `recherche/tactique/08-comportements-defense-attaque.md` (A1 à A4, A8, A10, A15) ; fiche 02 (D5, D6) ; fiche 01 (F2) ; fiche 04 (G1, G3) ; diagnostic du contrôleur de réalisme (`memoire/seances/2026-12-16-cycle-2-6-diagnostic/qualite-realisme.md`). Règles voisines : `01-etapes-1-2.md` (R21 à R29, R34, R37, R38, R62, R75 à R79, R97 à R101, R104, R115).

CE QUE LE JOUEUR CHERCHE À FAIRE : que son équipe sans ballon ferme les passes qui mènent vers son but, et que ses milieux se placent **sur les lignes de passe**, pas collés à un adversaire, chacun selon ce que font ses partenaires autour du défenseur qui sort.

> **Note de relecture technique (2026-12-16, `design-technique`) : VERDICT à préciser.** Les règles R116 et R117 sont codables. R118 telle qu'écrite ne l'est pas utilement : le défenseur qui cadre à 2 m « ferme » toute ligne vers l'avant, ce qui vide le lot dès qu'un joueur sort (S67 et S68 ne montrent pas ce qu'elles annoncent). Une correction est proposée (point G). S70 est à restructurer. Les nombres corrigés sont marqués « [relecture] » dans le texte. Le détail est dans la section « RELECTURE TECHNIQUE 2026-12-16 », en fin de fichier. Le programme `calculs/fermeture_des_lignes.py` fait foi ; il n'a **jamais été lancé**.

> **Renvoi (2026-12-21)** : le chantier 4 (`07-chantier-4-defense-collective.md`) allume ce lot avec le lot 2 dans l'option `--avec-defense-collective`, et remplace dans la zone de danger le choix « le plus proche » des preneurs et du couvreur de R101 (R149, R153), listé ici dans « Ce qui reste ouvert ».

Écrit le 2026-12-16 par `design-tactique`. **Spécification seulement** : rien n'est codé, `jeu/donnees/reglages/agents.json` n'est pas touché (ses noms entrent avec le code). Aucun chiffre n'est visé : les nombres du diagnostic sont des signaux.

## 0. Le défaut, en une phrase, et ce que le lot ne fait pas

**Le défaut.** Hors de la zone de danger, chaque joueur sans ballon qui n'est ni désigné ni couvreur marque l'adversaire **le plus proche de sa place**, **côté but**, et n'en fait qu'une part (R78 : k = 0,3 au cran 3). Personne ne se place **entre le ballon et un receveur**. Personne ne regarde ce que ferment déjà ses partenaires. Deux joueurs peuvent prendre le même adversaire (précision de R78) et un troisième reste seul. Signaux : 4,8 partenaires sur 9 ont une ligne libre à chaque passe ; motif `marquage` 168 654 joueur-pas contre 1 069 pour `coupe_ligne` ; 3,2 adversaires entre les lignes sans défenseur à 5 m.

**Ce que le lot ne fait pas, et pourquoi.**
- **Aucune règle sur la taille du bloc.** Le diagnostic mesure un bloc de 26,1 m sur 42,4 m. La seule mesure réelle connue (fiche 01, F2, Coupe du monde 2022 : de 22,5 m sur 39,6 m pour l'équipe la plus compacte à 29,1 m de long ; UEFA : 44 m entre les deux latéraux sur un match) met ce bloc **dans la plage réelle**. Le défaut n'est pas la taille, c'est l'organisation à l'intérieur. Je tranche donc sur source : pas de resserrement général dans ce lot. La compacité autour du ballon vient ici de ce que les joueurs convergent vers les lignes de passe utiles (R116 à R118). Le coulissement du bloc avec le ballon existe déjà (R21, ligne 4 des principes, codée).
- **Qui sort, quand et sous quel angle** (R75, R76, R115, A3 « arriver de biais », A9 « sortir seulement si couvert ») : lot 2.
- **Le choix du couvreur** (R79 hors zone, R101 en zone) : inchangé. Il dépend du lot 2 (sortir seulement si quelqu'un couvre : A9). Le lot 1 **lit** ce que font le sortant et le couvreur et organise les autres autour d'eux.
- **La ligne défensive** garde son marquage côté but (R78, seule la composante v), sa hauteur et son alignement (R77). Elle protège la profondeur (A9 : le central « tient sa place dans la ligne »).
- **La zone de danger** (ballon à 22 m ou moins du centre du but, h = 1 dans R97) : rien ne change. R98 à R101 jouent comme aujourd'hui. Le signal 4 du diagnostic (couloir de tir vide) n'est pas visé par ce lot.

## 1. Les comportements réels reproduits, et leur source

| N° | Comportement réel | Source et fiabilité | Règle |
|---|---|---|---|
| C1 | Un défenseur ferme une passe en se plaçant **sur la ligne** qui va du porteur au receveur (ombre de couverture), plutôt qu'en courant au porteur ou en se collant au receveur ; cela pousse le porteur à jouer en retrait | A4 (« fermer les couloirs de passe par l'ombre de couverture »), D6 (« se placer entre le porteur et un receveur possible », « force des passes en retrait »), A3 ; fiche 08, sujet 2 : **forte pour le sens**, aucune mesure | R116 |
| C2 | Le défenseur de zone ferme les lignes qui passent **dans sa zone** ; il peut la quitter pour un adversaire précis, mais ne le suit pas partout | D5 (zone : responsables d'espaces), A4 (chaque défenseur prend une référence : ballon, espace, partenaires, adversaire) : **moyenne** | R116 (portée), R117 |
| C3 | Les joueurs **se partagent** les menaces : chacune est prise par un seul, la plus dangereuse d'abord ; les rôles changent pendant l'action | A1 (rôles qui tournent), A2 (« à plusieurs on n'a pas à courir aussi loin », un autre prend le relais quand le ballon entre dans sa zone), A8 et A10 (lire toutes les menaces, prioriser) : **moyenne** ; aucune règle chiffrée de priorité (fiche 08, « ce qu'on n'a pas pu établir ») | R117 |
| C4 | Une ligne déjà fermée par le corps d'un partenaire (le sortant qui arrive en angle, le couvreur, un autre milieu) n'a pas besoin d'un second joueur ; celui-ci prend la menace suivante. Un seul corps peut fermer deux lignes | A3 (le presseur ferme « en même temps la passe en retour ou la passe verticale » ; la seconde ligne « se place pour atteindre deux adversaires »), A2 : **moyenne** | R118 |
| C5 | Les passes vers l'arrière restent ouvertes : c'est voulu, on force le jeu en retrait | D6, A3 (la première ligne coupe les passes vers l'extérieur) : **moyenne** | R117 (seules les menaces vers l'avant comptent) |
| C6 | Le receveur qui court dans le dos se défend sur la passe **vers où il va**, pas vers où il est | **À chercher** : aucune source lue ne le dit pour l'ombre de couverture. Règle de **symétrie** du moteur : le défenseur lit le point que vise le passeur (R37), la même information | R116 (point D) |
| C7 | Une ombre trop près du passeur laisse le receveur libre pour un ballon par-dessus ; serrée sur le receveur, elle gêne aussi le ballon long | D6 (« un joueur qui s'intercale entre deux adversaires peut être exploité par un long ballon ») : **faible** (une source) ; l'effet passe par R38, déjà codée | R116 (curseur) |

## 2. Comment le lot s'articule avec l'existant

- **R78 (marquage)** : gardée telle quelle pour les **membres de la ligne défensive**, pour tous pendant un ballon mort et à la mise en place, et quand le lot est éteint. Pour les **autres joueurs de champ** (milieux, attaquants) qui reçoivent une tâche de R117, la cible de R116 **remplace** celle de R78. Ceux qui n'en reçoivent pas gardent leur place visée T (après R77), **sans** R78 : c'est « équilibrer » (A1).
- **R79 (couverture hors zone)** : inchangée, y compris son choix « le plus proche de T0 ». Le couvreur est choisi sur les cibles d'après R78, comme aujourd'hui, **avant** R116 à R118. Il n'entre pas dans le partage de R117 ; son corps compte pour R118.
- **R75, R76, R102, R115 (le défenseur désigné)** : inchangées. Sa cible du pas compte pour R118.
- **R97 à R101 (zone de danger)** : inchangées. Dans la bande d'entrée (h < 1), la cible de base d'un milieu ou d'un attaquant passe en douceur de celle du lot à celle d'aujourd'hui (R117, « En zone de danger »). À h = 1, tout est au bit près comme aujourd'hui.
- **R27 (se rendre disponible)** : inchangée. Elle est l'autre moitié du comportement voulu. Le partenaire du porteur cherche le point d'ouverture la plus grande (`passe.couloir_ouvert`). Le défenseur qui s'est posé sur sa ligne le fait bouger ; le défenseur suit, dans sa zone. Ce sont les décisions individuelles des attaquants qui créent les déséquilibres (objectif de Raphaël). S69 le montre.
- **R37 (passe lue au temps, tâche 2.2f), R38 (passe lobée), R57 et R104 (interception, anticipation)** : inchangées. Ce sont elles qui **exécutent** l'effet de l'ombre : un corps sur la ligne arrive avant le ballon (R37), et un défenseur près du receveur gêne le ballon long (R38, fr). Aucun nouveau calcul n'est ajouté du côté du porteur.

**Ordre des corrections (complète R29).** Équipe sans ballon, ballon en jeu, hors mise en place : R21, R23, R24, (R99 en zone), R77, R78 pour tous (comme aujourd'hui), R79 hors zone (comme aujourd'hui), **puis R116 à R118** pour les joueurs concernés, puis en zone le mélange de R117 suivi des preneurs, du couvreur de R101 et de R100, enfin R75 (cibles de R76, R98, R102). Le motif suit la règle de R29.

## 3. Les règles

Notations de `01-etapes-1-2.md`. Repère de l'équipe sans ballon : u vers son propre but (u = 0 sur sa ligne de but), v en largeur. B : position au sol du ballon dans l'état du pas. V(·) : la carte de valeur de R34, **pour l'équipe en possession**. dseg : distance d'un point à un segment.

**Qui est concerné (« les joueurs du lot »).** À un pas où l'équipe est sans ballon (R17), où le ballon est en jeu (ni `mort`, ni mise en place) : ses joueurs de champ qui décident, **non membres de la ligne défensive** (R22), qui ne sont ni le défenseur désigné, ni son couvreur (motif `couverture` donné par R79 à ce pas), ni envoyés au ballon par R57, ni « en anticipation » (R105), ni éliminés (R84). Dans un 4-4-2 : les quatre milieux et les deux attaquants, moins le sortant et le couvreur.

**Les menaces.** Tout adversaire de champ X, autre que le joueur qui tient le ballon, qui n'est pas hors-jeu au sens de R62 (le passeur ne le compte pas comme option, R37), et dont le point visé D_X a un gain g_X = V(D_X) − V(B) > 0. D_X est le point que viserait le passeur (R37) : D_X = X + vitesse de X × |X − B| / `passe.vitesse_estimee`. Pendant le vol d'une passe, B est la position au sol du ballon et le receveur visé est une menace comme une autre.

R116. [É2.6] [AV, points 1 à 5] **Fermer une ligne de passe par l'ombre de couverture (le geste).** Pour un joueur J du lot, de place visée T (après R77), et une menace X : soit le segment [B, D_X], de longueur L. Sa **partie tenable** est l'ensemble de ses points à `defense.distance_cadrage` ou plus de B **et** à `ombre.distance_receveur` ou plus de D_X.
- Si L < `defense.distance_cadrage` + `ombre.distance_receveur`, la ligne est trop courte pour s'y tenir : pas d'ombre sur X pour J.
- Sinon, S0 est le point de la partie tenable le plus proche de T, et S1 le point à `ombre.distance_receveur` de D_X sur le segment. La ligne **passe dans la zone de J** si |T − S0| ≤ `ombre.rayon`. Le **point d'ombre** vaut S = S0 + σ × (S1 − S0), avec σ = (1 + s(serrage_marquage)) / 2 : 0 au cran 1, 0,5 au cran 3, 1 au cran 5.
- Quand R117 donne X à J, la cible de J devient S, **en entier**, en u comme en v. Motif `ombre` (nouveau). Allure : R28, inchangée (`rigueur_replacement` garde son effet). Aucun tirage, aucune mémoire.
- *Ce que fait le curseur `serrage_marquage` pour ces joueurs.* Il ne règle plus la part faite vers un point côté but. Il dit **où, sur la ligne**, le joueur se tient : près de sa zone (cran 1, ombre « de zone ») ou près du receveur (cran 5, ombre « serrée »). Dans les deux cas, la passe au sol est fermée. Au cran 1, le receveur reste libre pour un ballon par-dessus (R38 : un adversaire à plus de `passe.rayon_reception` du point de chute ne gêne pas la réception). Au cran 5, le défenseur est à 2 m du receveur et la gêne (fr = 0,6). C'est le choix réel décrit par D6. Pour la ligne défensive, le curseur garde le sens de R78.
- *Comportement réel* : C1, C2, C6, C7. **Sans source** : `ombre.rayon`, `ombre.distance_receveur`, le réemploi de `defense.distance_cadrage`, la loi de σ, le point D_X.

R117. [É2.6] [AV, points 6 à 9] **Se partager les lignes à fermer (la coordination).** À chaque pas, sans mémoire :
1. Les menaces sont rangées par g_X décroissant (à égalité, le plus petit numéro).
2. Pour chaque menace X dans cet ordre : si R118 dit qu'elle est déjà fermée, on passe à la suivante. Sinon, les **candidats** sont les joueurs du lot encore libres pour qui la ligne vers X passe dans leur zone (R116). Le joueur qui reçoit X est **celui qui arrive le premier à son point d'ombre S** : durée de course départ arrêté depuis sa position réelle, avec ses vitesse et accélération maximales (R7), sans réaction (la mesure de R115, telle que codée le 15). À égalité, le plus petit numéro. Il n'est plus libre. Sans candidat, X reste ouverte.
3. Un joueur du lot reçoit au plus une menace ; une menace est prise par au plus un joueur du lot.
4. Les joueurs du lot restés libres visent T (leur place après R77), motif de R29 (`placement` ou `alignement`). Ils ne marquent pas : ils équilibrent (A1).
- *Pourquoi pas « le plus proche ».* Aucun rôle n'est donné par une règle fixe. La menace vient du danger qu'elle porte (carte R34, la même que lit le passeur). Le joueur vient de qui arrive le premier là où il faut être, dans la zone qu'il occupe, et de ce que les autres ferment déjà (R118). Si un partenaire sort ou couvre, les menaces qu'il laisse sont reprises au même pas par ceux qui le peuvent.
- **En zone de danger** (R97, h de 0 à 1 dans la bande d'entrée) : la cible de base d'un joueur du lot, avant les preneurs, le couvreur de R101 et les fermeurs de R100, vaut C = C117 + h × (C78 − C117). C117 est sa cible par R116 et R117 (S, ou T s'il est libre), C78 sa cible par R78. À h = 1, c'est la cible d'aujourd'hui, au bit près.
- *Comportement réel* : C3, C5. **Sans source** : l'ordre par la carte de valeur, le critère du premier arrivé, une seule ombre par menace, le mélange par h.

R118. [É2.6] [AV, point 10] **Une ligne déjà fermée n'est pas fermée deux fois (l'adaptation à l'intervention).** Au pas 2 de R117, une menace X est **déjà fermée** si un **corps déjà placé** de l'équipe a sa cible du pas à `passe.couloir_ouvert` ou moins du segment [B, D_X], au point de projection t (distance à B le long du segment) qui vérifie 0 < t ≤ L − `ombre.distance_receveur`. Les corps déjà placés sont :
- le défenseur désigné, avec la cible que R76, R98 ou R102 lui donnent à ce pas ;
- le couvreur, avec sa cible après R79 ;
- les membres de la ligne défensive qui décident, avec leur cible après R78 ;
- les joueurs du lot qui ont déjà reçu une menace à ce pas, avec leur point S.
Un joueur posé à côté du receveur (t > L − `ombre.distance_receveur`) ne ferme pas la ligne. C'est la lecture du passeur depuis la tâche 2.2f : un adversaire collé au receveur gêne la réception, il ne ferme pas la ligne.
- *Ce que cela donne.* Le sortant qui cadre à 2 m du porteur ferme les lignes qui passent derrière lui. Le milieu qui les aurait doublées prend la menace suivante. Un milieu posé sur une ligne peut en fermer une seconde, et libérer un partenaire.
- *Comportement réel* : C4. **Sans source** : le réemploi de `passe.couloir_ouvert` comme largeur d'une ligne fermée. Choisi par **symétrie** : c'est la mesure que R27 fait lire aux attaquants pour juger une ligne ouverte.

**Hors du lot, inchangé** : la mise en place, le ballon mort (R78 seule, comme aujourd'hui), l'équipe en possession, le gardien.

## 4. Données

| Nom dans `agents.json` | Valeur de départ | Unité | Ce qu'il règle | Source |
|---|---|---|---|---|
| `ombre.rayon` | 8 | mètres | Distance entre la place visée d'un joueur et la ligne de passe, en deçà de laquelle il peut la fermer (R116) ; 0 éteint l'ombre | **Sans source** (point 1), égale à `marquage.rayon` |
| `ombre.distance_receveur` | 2 | mètres | Distance au point visé par le passeur en deçà de laquelle un défenseur ne se pose pas et ne compte pas comme fermant la ligne (R116, R118) | **Sans source** (point 2), égale à `marquage.distance` ; cohérente avec la lecture du passeur (2.2f) |

Valeurs réemployées, sans nom nouveau : `defense.distance_cadrage` (2 m, point 3), `passe.couloir_ouvert` (3 m, point 4), `passe.vitesse_estimee`, `valeur.*` (R34). Aucun attribut n'est lu en plus de R7. Tout est caché au joueur, comme le reste du moteur.

**Journal.** Un motif nouveau, `ombre`. Pour la visionneuse (demande à la Technique) : sur la fiche d'un joueur en motif `ombre`, le numéro de l'adversaire dont il ferme la ligne. Rien d'autre.

**Compteurs hors journal** (comme ceux de R115 : signaux, jamais cibles), affichés par `./simu match` sous un titre « Fermeture des lignes (R116 à R118) » : (a) joueur-pas en motif `ombre`, `marquage` et `coupe_ligne` ; (b) menaces vues et menaces fermées par pas, en moyenne, dont fermées par R118 ; (c) menaces restées ouvertes faute de candidat ; (d) changements de menace d'un même joueur d'un pas au suivant (le va-et-vient possible, voir les cas limites).

## 5. Interrupteurs (un par règle)

Propriétés de test de `DecisionDesJoueurs` et de `MoteurAgents`, et clés de situation. **Proposition : le lot est codé éteint par défaut**, comme la retouche du va-et-vient de R115. Les situations l'allument par `regles_allumees`. Raphaël l'allume pour de bon après son regard (point B).

| Règle | Propriété | Clé de situation | Éteinte, ce qui se passe |
|---|---|---|---|
| R116 | `AvecOmbreDeCouverture` | `ombre_de_couverture` | R78 pour tous, comme aujourd'hui ; R117 et R118 n'ont rien à faire |
| R117 | `AvecRepartitionDesLignes` | `repartition_des_lignes` | Avec R116 allumée : **chacun pour soi**, chaque joueur du lot ferme la ligne de la menace au plus grand g_X qui passe dans sa zone, sans regarder ses partenaires ; R118 n'a plus d'objet |
| R118 | `AvecLignesDejaFermees` | `lignes_deja_fermees` | Le partage de R117 joue, mais une ligne fermée par le sortant, le couvreur, la ligne ou un partenaire est fermée une seconde fois |

**Empreintes qui ne doivent pas changer**, toutes règles du lot éteintes : graine 42 `6adb.4c65.52ef`, graine 18 `6902.564c.223a`, graines 1, 43 et 2026 à leurs empreintes du `LISEZMOI`, et toutes les situations existantes (S01 à S64 et leurs variantes) à leur empreinte d'aujourd'hui. Le lot allumé, les empreintes de match changent : on les relève, on ne les vise pas.

## 6. Validation comportementale : six situations, S65 à S70

La consigne disait « S60 et suivantes ». Mais S60 à S64 existent déjà (`jeu/donnees/situations/`), donc les nouvelles situations prennent les numéros **S65 à S70**. Repère de A, qui défend le but en u = 0 (comme S62) ; B attaque vers u = 0. Dans chaque scène : le gardien A1 et un défenseur A4 sont **figés** en (1 ; 0) et (30 ; 0), pour tenir le hors-jeu à u = 30 ; ils ne décident rien. Ligne défensive de A imposée vide, sauf dans S68. Crans 3, attributs 50, « tacle » 0 pour A (aucun duel). Les trois règles sont allumées (`regles_allumees`), sauf dans les variantes. Les positions de départ sont celles du poste. Les nombres ci-dessous sont **calculés à la main sur le premier pas**. Le programme `calculs/fermeture_des_lignes.py` (à écrire par `design-technique` avant le code) fait foi. Si une scène ne montre pas ce qu'elle doit montrer, on change la scène avant de coder, jamais le constat.

**S65 « ombre »** (R116). B6 porteur figé en (55 ; 0). B10 figé en (38 ; 8), entre les lignes. A8 posté en (44 ; 0) : à 11 m du porteur et à 9 m du point de cadrage, il n'est pas désigné. Durée 30.
- Ce qu'on voit : A8 part vers la droite et se pose **sur le trait qui va du ballon au carré 10**, en (42,90 ; 5,69), motif `ombre`. S0 = (45,99 ; 4,24), à 4,68 m de sa place.
- Variante `sans-regle` (lot éteint) : A8 reste en (44 ; 0), motif `placement`. B10 est à 10 m de lui, hors de `marquage.rayon`, et R78 ne fait rien.
- Variantes `serrage-1` et `serrage-5` : A8 se pose en (45,99 ; 4,24), près de sa place, puis en (39,81 ; 7,15), à 2 m de B10. Toujours sur le trait.
- Variante `appel` (**l'autre joueur bouge**) : B10 déplacé de (38 ; 8) vers (28 ; 8) à 5 m/s. ~~Au premier pas, D = (30,77 ; 8) et A8 vise (38,88 ; 5,32), 4 m plus près de son but qu'en S65.~~ **[relecture]** Déplacement `du_pas` 1, `au_pas` 21. Au pas 1, B10 est à l'arrêt (sa vitesse est son déplacement du pas d'avant, comme dans S63) : A8 vise (42,90 ; 5,69), comme en S65. Au pas 2, B10 est en (37,5 ; 8) à 5 m/s : D = (30,10 ; 8) et A8 vise (38,52 ; 5,30), 4,4 m plus près de son but qu'en S65. (Le calcul (30,77 ; 8) et (38,88 ; 5,32) est juste, mais pour un B10 lancé à 5 m/s **depuis** (38 ; 8), un état qui n'existe à aucun pas de la scène.) Il ferme la passe vers où B10 va.

**S66 « deux milieux, deux menaces »** (R117). B6 porteur figé en (55 ; 0). B10 figé en (36 ; 4), g = 0,061. B11 figé en (40 ; −10), g = 0,043. A8 posté en (44 ; 3), A7 en (44 ; −3).
- Ce qu'on voit : A8 ferme la ligne vers B10 en (40,91 ; 2,97) ; sa course est de 3,1 m, contre 6,35 m pour A7 **[relecture : 6,4 écrit]**. A7 ferme la ligne vers B11 en (43,83 ; −7,45) **[relecture : −7,44 écrit ; −7,4453]**. Deux ronds, deux traits fermés.
- Variante `chacun-pour-soi` (R117 éteinte) : A7 et A8 vont tous les deux sur la ligne vers B10, en (41,51 ; 2,84) et (40,91 ; 2,97), à 0,6 m l'un de l'autre. **B11 reste seul.**
- Variante `sans-regle` : A7 et A8 ne bougent pas (chacun est à 8,06 m ou plus de B10 et de B11).

**S67 « le sortant ferme déjà »** (R118 ; l'image du diagnostic, exemple 1). B6 porteur figé en (55 ; 0). B10 figé en (40 ; 0,5), juste derrière le sortant. B11 figé en (40 ; −12). A6 posté en (52 ; 0) : désigné, il cadre en (53 ; 0). Notes de R76 : cadrer 0,311, couper 0,294 **[relecture : 0,295 écrit ; 0,2945]**, presser 0,24. A7 posté en (50 ; 5) : couvreur par R79, il vise (51 ; 2,5). A8 posté en (44 ; −2).
- Ce qu'on voit : la ligne vers B10 passe à 0,07 m de A6, elle est déjà fermée. A8 ferme donc celle vers B11, en (44,44 ; −8,45), motif `ombre`. **[relecture]** Vrai seulement avec la lecture de R118 proposée au point G. Avec R118 telle qu'écrite, la ligne vers B11 passe à 1,25 m de A6 (moins de 3 m) : elle est « déjà fermée » elle aussi, et A8 reste à sa place (44 ; −2), motif `placement`.
- Variante `doublon` (R118 éteinte) : A8 se pose derrière A6, sur la même ligne, en (43,04 ; 0,40). B11 reste seul.
- Variante `sans-regle` : A8 marque B10 côté but, à 30 % du chemin, vers (42,20 ; −1,26), motif `marquage`. C'est le défaut d'aujourd'hui, à l'image : un sortant, un couvreur, un troisième qui double et une ligne ouverte.

**S68 « les dix autour de l'intervention »** (l'exemple de Raphaël). Onze contre onze sur une moitié de terrain. Ici, pas de A4 figé : la ligne de A est imposée (A2 à A5, libres, postés en u = 30) et tient elle-même le hors-jeu ; milieux A6 à A9, attaquants A10 et A11, tous postés. Ballon à B8, en (52 ; 12), qui **reste figé 20 pas puis devient libre** (`puis_libre`). B10 entre les lignes en (38 ; 2), B11 dans le demi-espace en (40 ; −12), B9 en pointe en (31 ; −3), B7 large en (45 ; 28), B6 en retrait en (64 ; 0). Positions exactes à fixer avec le programme. **[relecture]** (1) B9 en (31 ; −3) est **aligné** avec le ballon et B10 : la ligne vers B9 passe par B10. Proposé : B9 en (31 ; −6). (2) Positions proposées par le programme (`s68_scene`) : A1 figé (1 ; 0) ; ligne A2 (30 ; 20), A3 (30 ; 7, meneur), A4 (30 ; −7), A5 (30 ; −20) ; A6 (43 ; 5), A7 (43 ; −5), A8 (45 ; 17), A9 (44 ; −17), A10 (56 ; 6), A11 (56 ; −8) ; B2 à B5 en u = 85, B1 en (102 ; 0). A8 sort et cadre, A6 couvre. (3) **20 pas ne suffisent pas** : A10 doit faire environ 11 m pour fermer la ligne vers B10, soit plus de 2 s même à l'allure 1. Proposé : B8 figé 40 pas. Les constats sont contrôlés à 40 pas par le programme.
- **[reprise du 2026-12-16, après le code]** Les positions du (2) donnaient 2 ÉCART, dans le programme comme dans le moteur. Avec B9 en (31 ; −6), V(B9) = 0,140. La note « couper » du sortant vers B9 vaut donc 0,350, plus que « cadrer » (0,315), dès qu'il passe à 5 m de cette ligne. À la redésignation du pas 16, A8 passe à « couper » et ferme lui-même B9 et B10. Lot éteint, la ligne vers B10 est fermée elle aussi, et B8 joue vers B7. Par R76, « couper » bat « cadrer » exactement quand V(X) > 0,025 + 1,5 × V(B8) = 0,123, soit pour un partenaire à moins de 36,0 m du but. **Positions reprises** : B9 en (33 ; −20) (V = 0,113, couper 0,296) ; A7 (42 ; −8) ; A9 (46 ; −20) ; A11 (54 ; 0). Le reste du (2) ne change pas. Calculé à la main au pas 1 : A8 cadre en (50,05 ; 11,55) et cadre à chaque redésignation, où qu'il soit (couper vers B10 : 0,300). A6 couvre. A10 ferme B10 en (45 ; 7), le milieu du trait. A7 ferme B9 en (37,32 ; −12,73). A11 ferme B11 en (44,25 ; −3,51), avant le point où B11 recevrait le ballon. A9 n'a aucune ligne dans sa zone. B9 est marqué par **A5** (et non plus A4). B9 est le 7e partenaire le plus proche de B8 : il n'est pas une option du porteur. Lot éteint, la ligne vers B10 est libre (A8 à 0,77 m de la ligne, tout près du ballon) : note de la passe vers B10 ≈ 0,078, contre ≈ 0,041 pour B7. Lot allumé : B7 ≈ 0,041, lob vers B11 ≈ 0,018. Ce sont des calculs à la main. Le programme fait foi.
- Ce qu'on voit pendant les 20 pas : un milieu sort et cadre, un autre couvre ; les lignes vers B10 et B11 sont prises par deux autres milieux ou attaquants (motif `ombre`), et pas par deux joueurs à la fois. B9 est marqué côté but par la ligne (R78, inchangée). La passe vers B6, en retrait, reste ouverte. Au pas 21, B8 ne joue ni vers B10 ni vers B11.
- Variante `sans-regle` : au moins une des lignes vers B10 ou B11 est ouverte au pas 20, et B8 la joue. **Le programme doit le confirmer** avant le code ; sinon la scène est revue.

**S69 « l'attaquant bouge, la défense suit »** (R116 et R117 avec un attaquant qui crée le déséquilibre). B6 porteur figé en (55 ; 0). B10 déplacé de (38 ; 4) à (38 ; 20) entre les pas 1 et 40 (4 m/s), puis figé. A8 posté en (44 ; 0), A7 en (44 ; 14). **[relecture]** Pour 4 m/s : `du_pas` 1, `au_pas` 41 (0,4 m par pas ; « 1 à 40 » donne 4,10 m/s). Durée non écrite : 60 pas proposés. À la main, A7 pourrait reprendre la ligne dès le pas 2 : en course, D est en avance de 4 × |X − B| / 13 ≈ 5,4 m en largeur, et la ligne entre aussitôt dans sa zone (courses de 6,66 m contre 6,82 m pour A8). Le pas du relais est donné par le programme.
- Ce qu'on voit : A8 suit la ligne vers B10 tant qu'elle passe dans sa zone. Puis **A7 la reprend**, au pas où il arrive le premier à son point d'ombre, et A8 regagne sa place. Il n'y a jamais deux ronds sur la ligne, ni de pas sans personne tant que l'un des deux peut la fermer. Le pas du relais est donné par le programme. Le compteur (d) compte un seul changement.
- Variante `seul` (sans A7) : vers y ≈ 18 m, la ligne sort de la zone de A8 (à plus de 8 m de sa place). A8 la lâche et revient en (44 ; 0) : la passe est ouverte. C'est le déséquilibre créé par l'appel.

**S70 « on pousse le jeu en retrait »** (l'effet sur le porteur, C5). B6 porteur **libre** en (55 ; 0), à l'arrêt. B10 en (36 ; 4), B11 en (40 ; −10), comme S66. B4 en retrait en (68 ; 2). A7 et A8 postés comme S66, aucun défenseur près de B4. Les tirages du porteur sont ceux de la graine 1.
- Ce qu'on voit : à sa première décision, B6 ne passe ni à B10 ni à B11. Il passe à B4, ou il conduit. La page « notes du porteur » montre les deux passes vers l'avant avec une ligne fermée.
- Variante `sans-regle` : B6 passe à B10. **Le programme et les notes du porteur doivent le confirmer** avant le code.
- **[relecture] La scène ne peut pas montrer ce constat telle qu'elle est écrite.** B6 décide au pas 2 (R31 : `controle.delai`). A7 et A8 sont alors à moins de 0,2 m de leur poste : le lot n'a pas eu le temps d'agir, et le choix est le même, lot allumé ou éteint. C'est une règle « annoncée plus tard » qui n'a pas été chiffrée sur le pas où elle compte. **Proposé** : B6 figé 30 pas puis libre (`puis_libre`, comme S68), décision lue sur l'état du pas 31 (A7 et A8 posés). Le pas exact de la première décision après libération est à dire par la Technique. Deuxième point : lot éteint, A8 posté en (44 ; 3) est à 0,67 m de la ligne vers B10. Le passeur (2.2f) la lit déjà fermée (f = 1 attendu, à confirmer par le programme) : B6 jouerait alors **B11**, pas B10. Constat proposé, lot éteint : « B6 joue une passe vers l'avant (B10 ou B11) ». Lot allumé : « B6 conduit, ou passe à B4 ».

**Tests de sens du développeur** (en plus des situations) : (1) lot éteint : empreintes de la section 5 ; (2) S65 à S70 et leurs variantes donnent les constats ci-dessus, aux nombres du programme ; (3) une menace hors-jeu (R62) n'est jamais fermée ; (4) une menace avec g_X ≤ 0 n'est jamais fermée ; (5) une menace n'a jamais deux joueurs en motif `ombre` (R117 allumée) ; (6) le gardien, la ligne défensive, le désigné et le couvreur ne portent jamais le motif `ombre` ; (7) ballon mort et mise en place : cibles identiques au lot éteint ; (8) en zone avec h = 1 : cibles identiques au lot éteint (S49, S50, S51, S60 inchangées, même lot allumé) ; (9) deux photos identiques donnent la même décision (aucune mémoire) ; (10) les deux équipes, sens échangés : mêmes cibles en miroir.

**Les signaux à regarder**, avant (lot éteint) puis après (lot allumé), graines 42 et 18, avec le script du diagnostic et les compteurs de la section 4. **Aucun n'est une cible.** On regarde s'ils bougent dans le sens du comportement, et on va voir à l'écran tout ce qui bouge trop.
1. Partenaires de champ avec une ligne libre à chaque passe (aujourd'hui 4,8 sur 9), **devant** le porteur (1,5) et à moins de 25 m du but (0,3). Sens attendu : moins de lignes libres vers l'avant ; les lignes vers l'arrière peuvent rester libres, c'est voulu.
2. Joueur-pas `marquage`, `ombre`, `coupe_ligne` (aujourd'hui 168 654, 0, 1 069).
3. Adversaires entre les lignes sans défenseur à 5 m (3,2), et le signal compagnon : adversaires entre les lignes **dont la ligne depuis le ballon est libre** (à ajouter au script). Une ombre peut fermer une ligne en restant à plus de 5 m du receveur : c'est le second qui compte.
4. Bloc : longueur et largeur (26,1 m sur 42,4 m). **Garde-fou** : la plage réelle de F2 (de 22,5 à 29,1 m de long, environ 40 m de large). Un bloc qui sortirait nettement de cette plage montrerait que le lot écrase l'équipe sur le ballon : on irait voir.
5. Part des passes vers l'arrière et des passes vers l'avant ; interceptions et anticipations (R57, R104) ; ballons longs (R38) : l'ombre doit en appeler davantage (C7).
6. Compteur (d), changements de menace : un nombre élevé dit un va-et-vient à aller voir à l'écran.
7. Buts et tirs : lus, jamais visés. Le passage de 31,9 à 2,7 buts n'est pas l'objet de ce lot.
8. Signaux 3 et 4 du diagnostic (qui sort ; couloir de tir) : pas visés. S'ils bougent, on explique pourquoi avant d'aller plus loin.

## 7. Ce que le joueur voit

Rien de nouveau dans l'éditeur, aucune vérité affichée. Le texte d'aide du curseur « serrage du marquage » change pour les milieux et les attaquants : « où le joueur se tient sur la ligne de passe qu'il ferme : près de sa zone ou près de son adversaire ». Pour les défenseurs, il reste « à quelle distance il marque, côté but ». En visionneuse : le motif `ombre` et l'adversaire visé.

## 8. Ce que font les clubs adverses

La même règle, pour les deux équipes, sur la même photo : positions, vitesses, hors-jeu, carte de valeur. Aucun tirage, aucune information de plus. Le défenseur lit le point visé D_X avec la formule même du passeur (R37).

## 9. Trois exemples chiffrés

1. **Cas courant (S65)** : A8 en (44 ; 0), ballon en (55 ; 0), B10 en (38 ; 8). Segment de 18,79 m, partie tenable de 2 à 16,79 m. S0 = (45,99 ; 4,24), à 4,68 m ≤ 8 m : la ligne passe dans sa zone. Cran 3 : S = (42,90 ; 5,69). Aujourd'hui, R78 ne fait rien (B10 à 10 m) : A8 reste en (44 ; 0) et la passe est libre.
2. **L'autre joueur bouge (S65 `appel`)** : B10 court à 5 m/s vers le but. D = (38 − 5 × 18,79 / 13 ; 8) = (30,77 ; 8). A8 vise (38,88 ; 5,32), contre (42,90 ; 5,69) si B10 est arrêté. **[relecture]** Dans la scène, ce cas tombe au pas 2, B10 en (37,5 ; 8) : D = (30,10 ; 8), A8 vise (38,52 ; 5,30). À chaque pas, D avance, et S avec lui. Si B10 s'écarte (S69), la ligne finit par sortir de la zone de A8, à y ≈ 18 m : 11 y / √(289 + y²) = 8 (calcul fait pour B10 arrêté ; en course, D est en avance de 4 × |X − B| / 13 m en largeur, et la ligne sort plus tôt). A8 la lâche, la défense est déséquilibrée par l'appel.
3. **Le joueur se trompe (serrage au cran 1)** : B10 en (33 ; 8), à 23,4 m du porteur. La passe lobée est donc évaluée (R38, 20 m ou plus). Au cran 1, A8 se pose en (45,28 ; 3,53), à 13,1 m de B10 : la passe au sol est fermée, mais personne n'est à moins de 5 m du point de chute. Le ballon par-dessus vers B10 garde toute sa réussite. Au cran 5, A8 se pose à 2 m de B10 : fr = 1 − 2/5 = 0,6, la réussite estimée du lob baisse de 0,4 × 0,6 = 0,24. **[relecture]** C'est vrai pour le **code** (`LePorteurDecide.cs` compte tous les adversaires de champ). Ce n'est pas vrai pour le **texte** de R38 (« les adversaires placés entre le porteur et D ne comptent pas ») : l'ombre est sur le segment, avant D, donc fr = 0. Écart texte et code préexistant, à trancher (point H). Le joueur qui croyait « fermer sans courir » au cran 1 laisse le ballon long.

## 10. Cas limites

- Aucune menace (toutes en retrait, ou hors-jeu) : tous les joueurs du lot visent T.
- Ligne trop courte (L < 4 m avec les valeurs de départ) : pas d'ombre ; la menace ne peut être prise que par R118 (un corps déjà dessus) ou reste ouverte.
- `ombre.rayon` = 0 : personne n'a de ligne dans sa zone ; équivaut au lot éteint, sauf que les joueurs du lot ne marquent plus (ils visent T). Valeur négative refusée au chargement.
- `ombre.distance_receveur` = 0 : l'ombre au cran 5 se pose sur le receveur ; R118 compte alors un défenseur collé comme fermant la ligne (contraire à 2.2f) : valeur à éviter, signalée.
- Porteur gardien : B est à lui ; les menaces se lisent pareil (ce n'est pas un pressing : la hauteur du bloc reste celle des photos).
- Ballon en vol : B est sa position au sol ; quand il est capté, le receveur devient le porteur et sort des menaces.
- Va-et-vient : sans mémoire, deux joueurs presque à égalité de course peuvent s'échanger une menace d'un pas à l'autre. Il n'y a **pas de marge** sans source. On compte (compteur d) et on regarde à l'écran.
- Zone de danger, bande d'entrée : mélange par h (R117) ; à h = 1, rien ne change.

## 11. Critères d'acceptation

Raphaël doit pouvoir constater lui-même :
- `./simu match --graine 42` et `--graine 18`, lot éteint (par défaut, si le point B est retenu) : `Empreinte : 6adb.4c65.52ef` et `6902.564c.223a` ;
- `./simu situation s65 --graine 1` puis `s65-sans-regle` : dans la première, le rond 8 se pose sur le trait entre le ballon et le carré 10 ; dans la seconde, il ne bouge pas. Même chose pour S66 à S70 avec les constats de la section 6 ;
- sur `./simu rejouer --graine 42` avec le lot allumé, aux exemples du diagnostic (pas 22733, 14258, 1540) : les milieux qui ne sortent pas se tiennent entre le ballon et les receveurs vers l'avant, chacun le sien, et non plus collés au même adversaire ;
- les signaux de la section 6, relevés avant et après, sans seuil.

## 12. Hors périmètre

- Lot 2 (spécifié le 2026-12-16 dans `03-cycle-2-6-lot-2-declenchement-de-la-pression.md`, R119 à R125 depuis la révision du même jour, « sortir ou tenir », après ton regard sur ce lot) : qui sort sur le porteur, quand, sous quel angle (A3 : arriver de biais pour fermer une passe ; R116 donne la notion d'ombre qu'il pourra réutiliser) ; sortir seulement si couvert (A9) ; le choix du couvreur (R79, « le plus proche de T0 »).
- La zone de danger à h = 1 : preneurs, couvreur de R101 et fermeurs de R100, qui choisissent encore « le plus proche » ; le couloir de tir (signal 4).
- La ligne défensive : son marquage par R78 (« le plus proche », k), sa hauteur.
- Les appels des attaquants (fiche 08, sujet 8) : R27 reste la seule réponse au défenseur.

## 13. Points sans source (pour 2.6)

1. `ombre.rayon` = 8 m (repris de `marquage.rayon`).
2. `ombre.distance_receveur` = 2 m (repris de `marquage.distance`).
3. Ne pas se poser à moins de `defense.distance_cadrage` du ballon.
4. Largeur d'une ligne fermée = `passe.couloir_ouvert` (3 m), par symétrie avec R27.
5. σ = (1 + s(serrage_marquage)) / 2 : la place sur la ligne selon le curseur.
6. Les menaces rangées par le gain de la carte provisoire R34.
7. Le premier arrivé à son point d'ombre reçoit la menace (mesure de R115 au départ arrêté).
8. Une seule ombre par menace.
9. Le mélange par h dans la bande d'entrée de la zone de danger.
10. B = la position au sol du ballon pendant le vol d'une passe.

**À chercher** (Recherche football) : (i) où, sur la ligne, se tient un milieu qui ferme une passe (près du passeur, au milieu, près du receveur), selon la distance ; (ii) une mesure, même partielle, du nombre de lignes de passe ouvertes vers l'avant dans le vrai football (passes « à travers les lignes » par match) : elle seule pourrait dire si 4,8 partenaires libres sur 9 est loin du réel ; (iii) le comportement C6, défendre la passe vers où court le receveur.

## À VALIDER PAR RAPHAËL

A. **L'ombre pour les milieux et les attaquants, le marquage côté but pour la ligne.** Le chapitre 7 définit le marquage « entre son adversaire et le but » ; il ne parle de couper une ligne de passe que pour le défenseur face au porteur. *Proposition* : ajouter l'ombre de couverture au placement sans ballon des joueurs qui ne sont pas dans la ligne défensive. *Autre choix* : l'ombre pour tous, ligne comprise (au prix de la profondeur et du hors-jeu).
B. **Le lot codé éteint par défaut**, allumé par les situations. Tu l'allumes pour le match après avoir regardé S65 à S70. *Autre choix* : allumé dès le code.
C. **Le curseur « serrage du marquage » change de sens pour les milieux et les attaquants** : il dit où le joueur se tient sur la ligne (zone ou adversaire), il ne dit plus « combien il marque ». Au cran 1, ils ferment quand même la passe au sol. *Autre choix* : au cran 1, pas d'ombre du tout (le sens d'aujourd'hui, « pas de marquage »).
D. **Pas de règle sur la taille du bloc dans ce lot**, sur la mesure de la fiche 01 (F2), qui met le bloc d'aujourd'hui dans la plage réelle. *Autre choix* : un resserrement latéral hors zone, comme R99 ; l'ampleur serait sans source.
E. **Le « premier arrivé là où il faut être »** pour donner une ligne à un joueur, dans l'ordre du danger. C'est la logique de R115, appliquée aux autres. *Ta règle* : « aucun rôle par une règle prédéfinie du genre le plus proche ». Je la lis comme interdisant la distance fixe, pas le temps d'accès qui dépend de la situation. À confirmer.
F. **Les passes en retrait laissées ouvertes** (D6, A3 : on force le jeu en arrière).

## Ce qui reste ouvert

- R78 pour la ligne, R79, les preneurs de R101 et le rang 2 de R115 choisissent encore « le plus proche ». Ils sont listés pour les lots suivants, sans être touchés ici.
- Le va-et-vient possible de R117 (compteur d) : pas de marge tant qu'aucune source ne la donne.
- S68 et S70 dépendent de la décision du porteur. Leurs constats sont à confirmer par le programme avant le code.

## RELECTURE TECHNIQUE 2026-12-16

Relu par `design-technique`. Programme : `specs/moteur-de-match/calculs/fermeture_des_lignes.py`, **jamais lancé** (aucun outil pour cela). Il rejoue S65 à S70 pas par pas (R8 par `course.py`), avec la lecture du passeur codée aujourd'hui (`passeur_ligne.py`, 2.2f corrigée le 15). Il calcule deux lectures de R118 : celle qui est écrite (« largeur ») et celle proposée au point G (« passeur »). Il finit par « RÉSULTAT : aucun écart » si la relecture dit juste. Sinon, il rend les lignes ÉCART à `design-technique`.

**VERDICT : à préciser.** R116 et R117 sont codables avec les précisions 2 à 9. R118 est codable, mais telle qu'écrite elle vide le lot (point 1). Une correction sans valeur nouvelle est proposée (point G). S68 et S70 sont à revoir avant le code (section 6, marques « [relecture] »).

### À PRÉCISER

1. **R118 : le défenseur qui cadre « ferme » toutes les lignes vers l'avant.** Son point de cadrage est à 2 m du ballon. Pour une ligne qui fait un angle θ < 90° avec l'axe du but, on a t = 2 cos θ > 0 et une distance de 2 sin θ ≤ 2 m, moins que `passe.couloir_ouvert` (3 m). Toute menace vers l'avant est donc « déjà fermée » dès qu'un joueur cadre, et les joueurs du lot visent T. Le programme le montre de trois façons. Dans S67, la ligne vers B11 passe à 1,25 m de A6 : A8 reste en (44 ; −2). Dans S68, la règle écrite ferme les quatre menaces au pas 1. Sur des lignes de 20 m, de 0° à 80°, toutes sont « fermées ». Or le passeur (R37, 2.2f) ne lit pas ces lignes fermées : le ballon passe à côté du défenseur avant qu'il ait réagi. La « symétrie avec R27 » invoquée est celle d'avant 2.2f : depuis le 13, le passeur lit la ligne au temps, pas en mètres. → Renvoi à `design-tactique` ; proposition au point G.
2. **R117, « premier arrivé ».** Lu et codé ainsi : `DureeDeCourse(|position réelle de J − S|)` avec les vitesse et accélération maximales de J (R7). C'est la même fonction partagée que R75 et R115 tour 1 : sans réaction, sans retrait de `controle.rayon`, comparée telle quelle (non arrondie au pas). À égalité, le plus petit numéro. Ce n'est **pas** le « temps lancé » de la retouche du va-et-vient de R115, qui est éteinte par défaut. Quand tous les attributs valent 50, le critère revient au trajet le plus court jusqu'à **son propre** point d'ombre (voir E).
3. **« Le couvreur » exclu du lot** : c'est le partenaire choisi par R79 à ce pas, même si sa cible n'a pas bougé (son motif n'est alors pas `couverture`). Ne pas le lire sur le motif.
4. **La cible du désigné lue par R118** est sa cible finale du pas (R76, R98, R102, R103), calculée **avant** R116, avec la même valeur que celle que R75 posera ensuite. R29 met R75 en dernier : la Technique avance ce calcul sans le changer.
5. **Zone de danger, bande d'entrée (0 < h < 1).** R79 n'y joue pas : le couvreur de R101 est choisi **après** le mélange de R117. Donc (a) seuls le désigné et la ligne sont exclus du lot ; (b) les corps de R118 sont le désigné, la ligne et les joueurs du lot déjà servis ; (c) le couvreur de R101 est choisi sur les cibles d'après le mélange (au lieu de « après R78 ») ; (d) **à h = 1, on prend C78 tel quel** et à h = 0, C117 tel quel, sans la formule : C117 + 1 × (C78 − C117) n'est pas toujours égal à C78 au bit près. C'est le `melange` de `proteger_axe.py`.
6. **Qui est « l'équipe en possession » pour V.** Le lot joue quand R17 donne l'équipe « sans ballon ». V est alors la carte de l'autre équipe. Si aucune équipe n'a le ballon, le lot ne joue pas et les cibles sont celles d'aujourd'hui (proposition).
7. **Compteur (d).** Proposé : on compte un « relais » quand une menace prise au pas k−1 par J est prise au pas k par J' ≠ J. Lu « par joueur » (gain ou perte d'une menace), S69 compterait 2 et non 1. Les compteurs ne tirent aucun hasard et ne sont calculés que lot allumé.
8. **Journal.** Le champ « adversaire dont il ferme la ligne » (nom à choisir par la Technique, entier) est **absent** hors du motif `ombre`. Sinon, l'empreinte change lot éteint.
9. **Texte d'aide du curseur (section 7).** Il ne change que lot allumé. Tant que le lot est éteint par défaut (point B), l'ancien texte reste.
10. **R38, texte et code ne disent pas la même chose** (préexistant, hors du lot) : voir H. L'exemple 3 et C7 tiennent par le code, pas par le texte.
11. **Dribble à 2 m pile.** Dans S68, le désigné posé sur son point de cadrage est à 2,0 m du porteur. R47 évalue le dribble si un adversaire est à moins de `dribble.distance` (2 m) : le résultat dépend de l'arrondi. Le programme le signale sans le calculer. À lire dans le jeu.

### CONTRADICTIONS

- **R37 et 2.2f** : R118 mesure une ligne fermée en mètres (R27), alors que le passeur la lit au temps (point 1).
- **R38** : l'ombre au cran 5 gêne le lob d'après le code, pas d'après le texte (point H).
- **R29** : R75 vient en dernier, mais R118 lit la cible du désigné (point 4).
- **R79 et R101 en zone** : le couvreur exclu du lot n'existe pas encore au moment du mélange (point 5).
- Rien de contraire à R34, R57, R78 (ligne, ballon mort, mise en place inchangés), R97 à R100 à h = 1, R106, R107, R115, avec les précisions 2, 4 et 5. Le curseur « serrage du marquage » change de sens pour les joueurs hors de la ligne (point C). Il garde son sens dans R78 et dans le kz de R101.
- **Cas limite à regarder (pour `design-tactique`)** : un receveur déjà marqué par la ligne (B9 dans S68, marqué par A5 depuis la reprise du 16) reste une menace pour le lot. A7 descend alors fermer sa ligne, à mi-chemin entre sa zone et B9. R118 ne compte pas A5, posé « à côté du receveur ». Est-ce voulu ?

### Interrupteurs et garantie « tout éteint »

Il y a quatre états utiles : tout éteint ; R116 seule (chacun pour soi, R118 sans objet) ; R116 et R117 ; les trois. R117 ou R118 sans R116 n'ont aucun effet, et R118 sans R117 non plus : la Technique le teste. La garantie « tout éteint = empreintes d'aujourd'hui » tient à trois conditions : aucun calcul du lot ne touche l'état ni le hasard quand R116 est éteinte ; le champ de journal est absent (point 8) ; les compteurs restent hors journal. La retouche du va-et-vient de R115 est indépendante. R117 garde la course départ arrêté, que la retouche soit allumée ou non. **Aucun rôle « le plus proche » n'est introduit.** Le lot hérite seulement de R79 (« le plus proche de T0 »), pour savoir qui est exclu. C'est déjà listé dans « Ce qui reste ouvert ».

### AJOUTS AU MODÈLE DE DONNÉES

Le motif `ombre` (R116) et le champ de journal du point 8 sont ajoutés à `specs/modele-de-donnees.md`, section 7. Les deux réglages `ombre.rayon` et `ombre.distance_receveur` entrent avec le code dans `agents.json` : valeur ≥ 0, une valeur négative est refusée au chargement avec un message en français.

### CE QUE `tech-moteur-ia` DOIT CODER (après G et B)

1. Les deux réglages `ombre.*`, lus et vérifiés au chargement.
2. Trois propriétés (`AvecOmbreDeCouverture`, `AvecRepartitionDesLignes`, `AvecLignesDejaFermees`) et trois clés de situation, éteintes par défaut.
3. Dans la décision de l'équipe sans ballon, après R78 pour tous et R79 :
   - la cible du désigné calculée d'avance (point 4) ;
   - les joueurs du lot (point 3) ;
   - les menaces : R62, g par R34, D_X par la formule du point visé de R37, une seule fonction ;
   - la géométrie de R116 ;
   - la boucle de R117 (point 2) ;
   - R118 par la fonction partagée de la ligne lue au temps (`LaLigneDePasse`), corps immobile à sa cible du pas, si G est retenu ;
   - le motif `ombre`, et T pour les joueurs restés libres.
4. En bande d'entrée, le mélange par h (point 5).
5. Journal (point 8) ; visionneuse : numéro de l'adversaire sur la fiche.
6. Les compteurs (a) à (d) dans `./simu match`, sous le titre « Fermeture des lignes (R116 à R118) ».
7. Les situations S65 à S70 et leurs variantes, avec les corrections « [relecture] » : S65 `appel` au pas 2 ; S68 positions de `s68_scene` (reprises le 16 après le code : B9 (33 ; −20), A7 (42 ; −8), A9 (46 ; −20), A11 (54 ; 0)), 40 pas ; S69 `au_pas` 41, durée 60 ; S70 figé 30 pas puis libre. Les nombres sont ceux de la sortie du programme.
8. Les tests (1) à (10) de la section 6, plus : (11) les quatre états d'interrupteurs ; (12) si G est retenu, un corps ferme une ligne pour R118 exactement quand le passeur lit f = 1 sur cette ligne.

### Points à valider : relecture de A à F, et deux points nouveaux

A à D et F sont bien posés. **E est à compléter** : avec des attributs égaux, « le premier arrivé » revient à « le trajet le plus court jusqu'à **son** point d'ombre ». Ce n'est pas « le plus proche de l'adversaire », mais c'est une distance : Raphaël doit le savoir pour trancher.

**G. À VALIDER PAR RAPHAËL : quand une ligne est-elle « déjà fermée » (R118) ?** *Proposition* : quand le passeur lui-même la lirait fermée (f = 1 dans R37, lecture au temps), avec ce partenaire immobile à sa cible du pas. Aucune valeur nouvelle, et c'est la vraie symétrie avec le porteur. S67 montre alors ce qu'elle annonce. Coût : un calcul de la ligne par menace et par corps, à chaque pas. *Autre choix* : garder la largeur de 3 m mais ne pas compter le défenseur qui sort. Le sortant ne ferme alors plus rien, et S67 montre un doublon.

**H. À VALIDER PAR RAPHAËL : la passe lobée, qui gêne la réception ?** Le texte de R38 ne compte pas les adversaires placés entre le porteur et le point de chute ; le code les compte. *Proposition* : écrire le code dans le texte. Un défenseur à 2 m du receveur gêne sa réception même s'il est « avant » lui ; c'est ce que l'exemple 3 suppose. *Autre choix* : corriger le code. L'ombre serrée ne gênerait alors plus le lob, et C7 tomberait.
