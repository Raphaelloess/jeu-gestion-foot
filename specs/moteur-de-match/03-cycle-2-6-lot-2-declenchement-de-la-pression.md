# Cycle 2.6, lot 2 : déclenchement intelligent de la pression (R119 à R122)

SOURCE : priorité 2 de Raphaël du 2026-12-16 (« qui sort sur le porteur ? à quel moment ? selon quel angle ? qui compense son déplacement ? quelles autres menaces doivent être couvertes ? » ; idée à instruire : choisir le défenseur selon l'accès et l'angle, pas selon la proximité ; logique de fond : « lorsqu'un joueur intervient, ses partenaires adaptent leur comportement pour préserver l'équilibre collectif ») ; chapitre 7 du doc (« Duels et défense » : le défenseur face au porteur ; « Placement sans ballon » : couverture, alignement, marquage) ; chapitre 6 (curseurs `effort_pressing` et `serrage_marquage`) ; `recherche/tactique/08-comportements-defense-attaque.md` (sujet 1 : A1, A2, A3, A4, A8 ; sujet 3 : A7, A8, A10 ; sujet 4 : A3, A8, A9 ; points (a) à (c)) ; fiches 02 (D1, D4, D6) et 04 (G1 à G3) ; diagnostic du contrôleur de réalisme (`memoire/seances/2026-12-16-cycle-2-6-diagnostic/qualite-realisme.md`, signal 3 et exemples). Règles voisines : `01-etapes-1-2.md` (R22, R28, R29, R75 à R79, R97 à R102, R106, R107, R115) et `02-cycle-2-6-lot-1-fermeture-des-lignes.md` (R116 à R118).

CE QUE LE JOUEUR CHERCHE À FAIRE : quand un de ses joueurs sort sur le porteur, que ce soit le bon, au bon moment et du bon côté, et que les dix autres se réorganisent autour de lui : quelqu'un derrière lui, personne en double, aucun adversaire dangereux oublié.

Écrit le 2026-12-16 par `design-tactique`. **Spécification seulement.** Rien n'est codé, `agents.json` n'est pas touché. **Ce lot ne sera codé qu'après la validation à l'œil du lot 1 par Raphaël** (section 8). Aucun chiffre n'est visé : les nombres du diagnostic sont des signaux.

## En bref, pour Raphaël

Quatre règles, une par question, chacune avec son interrupteur, toutes éteintes par défaut :

| Ta question | Règle | En une phrase |
|---|---|---|
| À quel moment ? | **R119 Sortir ou tenir** | Un défenseur de la ligne ne sort sur le porteur que si un partenaire de la ligne peut prendre sa place derrière lui à temps ; sinon il tient la ligne. |
| Selon quel angle ? (et donc qui) | **R120 L'angle de sortie** | Le sortant ne se pose plus tout droit entre le porteur et le but, mais **sur la passe vers l'avant la plus dangereuse**, toujours côté but. Le choix du sortant (R115, « le premier arrivé ») se fait sur ce point : l'angle entre dans le choix. |
| Qui compense ? | **R121 Le couvreur au point de couverture** | Le couvreur n'est plus « le plus proche de la place quittée » : c'est le premier arrivé au point situé derrière le sortant, côté but, pris dans la même ligne que lui. |
| Quelles autres menaces ? | **R122 La ligne se partage les attaquants** | Les défenseurs de la ligne ne marquent plus chacun « le plus proche » : chaque attaquant de la zone est pris par un seul, le plus dangereux d'abord. Avec le lot 1, les milieux font de même sur les lignes de passe. |

**Qui sort ?** Il n'y a pas de nouvelle règle de choix : **R115** (codée, allumée depuis le 15) choisit déjà « le premier arrivé au point côté but », au temps et non en mètres, porteur prolongé. C'est déjà l'« accès » de ton idée. Le lot 2 lui ajoute l'angle (R120) et la condition de couverture (R119). **Attention au signal du diagnostic** (« le sortant n'est le mieux placé que dans 52 % des cas ») : il est mesuré en mètres, porteur immobile, alors que R115 mesure au temps, porteur prolongé. Une partie de l'écart est peut-être voulue. Il faut le voir à l'écran avant de coder (section 8).

## 0. Le défaut, et ce que le lot ne fait pas

**Ce qui se passe aujourd'hui** (code lu : `LeDefenseurDesigne.cs`, `SortirSurLePorteur.cs`, `CompenserUnPartenaireDepasse.cs`) :
- **Qui** : R115, le premier arrivé au point de cadrage K (à 2 m du porteur, vers le centre du but), en deux rangs. Rang 1 : sa course jusqu'au point de rencontre tient dans son rayon de sortie (8 m au cran 3). Rang 2, faute de mieux : il a le porteur dans son rayon.
- **Quand** : dès qu'il y a un porteur, aux cas (a) à (e). **Rien ne regarde s'il y a quelqu'un derrière** au moment de sortir. R102 ne joue qu'après : un sortant non couvert ne tacle pas et se tient à 2 m. Mais il est déjà sorti, et sa place est vide. Signal : 36 % (graine 42) et 34 % (graine 18) des sorties sans partenaire côté but à moins de 15 m.
- **Angle** : toujours tout droit vers le centre du but. Le point K ne regarde pas les passes.
- **Qui compense** : R79, le partenaire dont la place visée est la plus proche de la place quittée, qui fait la moitié du chemin vers elle. Il **bouche la place** au lieu de **couvrir le sortant**. Il peut aussi être un milieu qui lâche l'adversaire qu'il gênait : c'est ton exemple (scène S75).
- **Les autres menaces** : la ligne défensive marque par R78, « l'adversaire le plus proche de sa place ». Deux défenseurs peuvent prendre le même attaquant pendant qu'un autre reste seul (précision de R78 : « rien ne les répartit »). Le lot 1 corrige cela pour les milieux et les attaquants, pas pour la ligne.

**Ce que le lot ne fait pas, et pourquoi.**
- **La zone de danger** (ballon à 25 m ou moins du centre du but, R97) : rien ne change. R98 à R101 y jouent comme aujourd'hui. Les quatre règles jouent **seulement là où R79 joue aujourd'hui**, hors zone. L'exemple 4 du diagnostic (graine 42, pas 696, porteur à 12 m du but) n'est donc **pas** visé par ce lot.
- **Sortir pendant le vol du ballon** (A3, A9 : arriver « pendant que le ballon voyage » pour gêner le contrôle). Aujourd'hui, il n'y a pas de sortant tant que la passe vole (R75), et R104 et R105 (anticipation) sont la seule réponse. C'est un geste de plus, qui touche R57. Il est hors lot (point E).
- **La mesure de R115** (départ arrêté, retouche du va-et-vient éteinte par décision du 15) : inchangée.
- **Perdre le coureur côté aveugle** (fiche 08, point (c)) : hors lot.
- **Aucun rôle « le plus proche »** n'est ajouté. Deux sont retirés : R79 hors zone (par R121) et R78 pour la ligne (par R122).

## 1. Les comportements réels reproduits, et leur source

| N° | Comportement réel | Source et fiabilité | Règle |
|---|---|---|---|
| P1 | Le central sort sur un receveur entre les lignes **si sa position et le soutien derrière lui le permettent** ; sinon il « tient sa place dans la ligne ». L'hésitation entre les deux laisse l'attaquant recevoir | A9 (FA, analyse de l'Euro 2020) ; sujet 4 de la fiche 08 ; fiches 04 et 05 (« sans soutien, retarder ») : **moyenne à forte**, aucune mesure | R119 |
| P2 | Le presseur arrive **de biais**, pour fermer en même temps la passe verticale ou la passe en retour | A3 (analyse d'un système de pressing) ; A8 (FIFA : « corps de côté », reculer entre porteur et receveur) : **moyenne**, aucune mesure d'angle | R120 |
| P3 | Parmi ceux qui ont accès, sort celui dont l'arrivée ferme la passe dangereuse (accès **et** angle), pas le plus proche | Sujet 1 de la fiche 08 (A2, A3, A4) ; point (a) de la fiche : principe d'analystes, **pas de règle de fédération** (« ce qu'on n'a pas pu établir ») | R115 + R120 |
| P4 | Un joueur presse, **ses voisins couvrent** derrière lui ; les rôles tournent pendant l'action | A1 (FA) ; D1 ; G1 (second défenseur derrière, en angle) : **forte** pour les rôles, **aucune** distance ni règle de choix | R121 |
| P5 | Le bloc se déplace « comme un groupe » derrière celui qui sort ; « à plusieurs, on n'a pas à courir aussi loin » | A4, A2 : **moyenne** | R121, R122 |
| P6 | Lire **toutes** les menaces : chaque adversaire dangereux est pris par un seul, l'un prend le ballon, l'autre le coureur | A8, A10 (« prioriser le ballon, puis les coureurs ») ; A1 : **moyenne** ; aucune règle chiffrée de priorité | R122 (avec R117 du lot 1) |
| P7 | Les appels des partenaires du porteur dissuadent les défenseurs de sortir | A10 : **faible** (une source) ; repris seulement à travers P1 (le trou derrière le sortant doit être couvert) | R119 |

## 2. Comment le lot s'articule avec l'existant

| Règle existante | Ce que le lot en fait |
|---|---|
| R75, R76 (désignation, trois options) | **Gardées.** R119 retire un candidat (le défenseur de la ligne non couvert). R120 change la cible de l'option « cadrer » (K devient K_a). « Couper » et « presser » ne changent pas. |
| R115 (premier arrivé au point côté but) et sa retouche | **Gardées.** Le point qu'elles mesurent devient K_a(t) quand R120 est allumée. R119 se lit sur leur mesure (t_J, M_J). |
| R102 (retarder sans couverture) | **Gardée.** Son « point de cadrage » devient K_a (R120). Sa définition de « couvert » (8 m, côté but) ne change pas. |
| R106, R107 | Gardées (R106 est déjà remplacée par R115 pour le choix). |
| R79 (couverture hors zone) | **Remplacée** par R121 quand R121 est allumée. `defense.part_couverture` ne sert plus hors zone. |
| R78 (marquage) | **Remplacée pour les membres de la ligne** (hors sortant et couvreur) par R122. Gardée pour tous pendant un ballon mort et à la mise en place. Pour les milieux et les attaquants, c'est le lot 1 qui décide (R78 ou R116). |
| R97 à R101 (zone de danger) | **Inchangées.** |
| R116 à R118 (lot 1) | **Gardées.** Elles lisent ce que le lot 2 produit (section 7). |

**Ordre des corrections (complète R29 et l'ordre du lot 1).** Équipe sans ballon, ballon en jeu, hors mise en place, hors zone de danger :
1. Désignation (Designer) : R115, avec R119 sur les candidats et le point K_a de R120.
2. R21, R23, R24, R77, puis R78 pour tous, comme aujourd'hui.
3. La cible du sortant, calculée d'avance (R76 avec R120, R102), comme le lot 1 le fait déjà (relecture du lot 1, point 4).
4. **R121** (le couvreur, à la place de R79).
5. **R122** (la ligne, à la place de R78 pour ses membres autres que le sortant et le couvreur).
6. R116 à R118 (lot 1), puis R75 (la cible du sortant posée).

Le motif suit la règle de R29.

## 3. Les règles

Notations de `01-etapes-1-2.md` et du lot 1. Repère de l'équipe qui défend : u vers son propre but (u = 0 sur sa ligne de but), v en largeur. G = (0 ; 0), le centre de son but. P : position du porteur. dc = `defense.distance_cadrage` (2 m). « Durée de course » : la mesure de R115 en vigueur (départ arrêté, sans réaction, vitesse et accélération maximales de R7, depuis la position réelle ; la copie lancée si la retouche du va-et-vient est allumée). La **ligne** est celle de R22. Le **point de couverture** d'un point M est C(M) = M + `axe.distance_couverture` × (G − M) / |G − M|, ou G si M en est plus près. C'est la règle de R101, portée hors zone.

**Les candidats couvreurs d'un joueur J** (sert à R119 et R121) sont les joueurs de champ de son équipe autres que J, qui décident, ni éliminés (R84), ni envoyés au ballon (R57), ni « en anticipation » (R105) :
- si J est membre de la ligne : **les autres membres de la ligne**. Chacun est mesuré sur sa **projection** C_L = (u de sa cible après R77 ; v de C). Il reste dans la ligne et ne bouge qu'en largeur, comme R78 et R79 ;
- sinon : **les joueurs qui ne sont pas dans la ligne**, chacun mesuré sur C lui-même.

R119. [É2.6] [AV, points A et B] **Sortir ou tenir : un défenseur de la ligne ne sort que s'il est couvert (le moment).** À chaque désignation (cas (a), (b), (c), (e), (d) de R75 et R115), hors zone de danger, un candidat J **membre de la ligne** n'est retenu, au rang 1 comme au rang 2, que s'il est **couvert à la sortie** : un de ses candidats couvreurs Q atteint son point, soit C(M_J), soit sa projection, en une durée de course **au plus égale à t_J**. M_J est le point de rencontre de J et t_J = k_J × 0,1 s sa mesure par R115. Au rang 2, M_J est le point de K(t) atteint par la même mesure.
- Sinon, **J tient** : il n'est pas candidat à cette désignation, et il garde sa cible de placement (R77, R122). Les autres candidats sont choisis comme aujourd'hui. S'il n'en reste aucun, la désignation ne retient personne, comme R75 le prévoit déjà (« le bloc reste en place »).
- Le test n'est fait qu'aux désignations, sur la photo, sans mémoire. Un sortant déjà dehors n'est pas rappelé entre deux désignations : c'est l'« intention de revenir » de A9, sans va-et-vient de plus.
- Les milieux et les attaquants ne sont pas concernés. Leur sortie non couverte reste traitée par R102 (ils retardent à 2 m).
- *Comportement réel* : P1, P7. **Sans source** : la limite à la ligne, la comparaison « le couvreur arrive au plus tard quand le sortant arrive », le point de couverture à `axe.distance_couverture`.

R120. [É2.6] [AV, point C] **L'angle de sortie : se poser sur la passe la plus dangereuse (l'angle, et par lui le choix).** Hors zone de danger, pour l'équipe qui défend face au porteur P : les **menaces** sont celles du lot 1 (adversaire de champ autre que le porteur, pas hors jeu au sens de R62, point visé D_X par la formule de R37, gain g_X = V(D_X) − V(P) > 0). Pour chaque menace X, θ_X est l'angle entre (D_X − P) et (G − P). X* est la menace de plus grand g_X parmi celles où θ_X ≤ `sortie.angle_max` et |D_X − P| > dc. À égalité, le plus petit numéro. Alors :
- **K_a = P + dc × (D_X* − P) / |D_X* − P|** : à 2 m du porteur, sur la ligne de passe vers X*, et donc toujours côté but (u plus petit de dc × cos θ ≥ 1,41 m quand l'angle vaut 45°). Sans X*, K_a = K, le point d'aujourd'hui.
- K_a remplace K dans : la cible de l'option « cadrer » (R76) ; le point de cadrage de R102 ; le point mesuré par R115, soit K_a(t) calculé sur P(t) avec X* et D_X* lus sur la photo ; le point M_J de R119.
- Motif inchangé : `cadrage`. Aucun tirage, aucune mémoire. X* est relu à chaque pas : le sortant suit la passe la plus dangereuse.
- *Ce que cela donne.* Le sortant ferme par son corps la passe vers l'avant la plus dangereuse. R118 (lot 1) la lit alors « déjà fermée » (lecture du passeur), et le milieu qui l'aurait fermée prend la menace suivante. Comme R115 mesure sur K_a, **le candidat qui arrive du côté de cette passe est avantagé** : c'est « l'accès et l'angle » de ton idée, sans nouveau critère de choix.
- *Ce qu'il ne faut pas en attendre.* À 2 m du porteur, le décalage latéral ne dépasse pas 1,41 m au cran d'angle de 45°. L'effet passe par la lecture du passeur (R37) : 1 m de côté peut suffire à rouvrir ou fermer une passe (lot 1, S67 : une ligne à 0,07 m est fermée, une ligne à 1,25 m ne l'est pas).
- *Comportement réel* : P2, P3. **Sans source** : la valeur de `sortie.angle_max`, se poser exactement sur la ligne (et non entre la ligne et l'axe), le choix de la menace au plus grand gain.

R121. [É2.6] [AV, point D] **Le couvreur : le premier arrivé derrière le sortant (qui compense).** Hors zone de danger, quand un défenseur désigné D existe, avec sa cible du pas S_D (R76, R120, R102) : C = C(S_D). Parmi les candidats couvreurs de D, le **couvreur** est celui qui a la plus petite durée de course jusqu'à son point (C, ou sa projection C_L pour un membre de la ligne). À égalité, le plus petit numéro. Sa cible devient ce point, **en entier** (et non la moitié du chemin), motif `couverture`, allure de R28 comme R79. Sans candidat, pas de couvreur.
- R121 **remplace R79** hors zone. Le couvreur de R121 est celui que le lot 1 exclut de ses joueurs, et son corps compte pour R118.
- *Pourquoi la même ligne.* Le central qui sort est couvert par un central ou un latéral qui coulisse (A1 : « les voisins couvrent »). Le milieu qui sort est couvert par un milieu. Un défenseur de la ligne ne monte pas couvrir un milieu : il casserait la ligne et le hors-jeu (A9 : le central « tient sa place »). Sans source précise (point D).
- *Comportement réel* : P4, P5. **Sans source** : le point à `axe.distance_couverture` derrière la cible du sortant, le premier arrivé, la course entière, le choix dans la même ligne.

R122. [É2.6] [AV, point F] **La ligne se partage les attaquants (les autres menaces).** Hors zone de danger, ballon en jeu, hors mise en place : les **joueurs de la ligne concernés** sont les membres de la ligne qui décident, sauf le défenseur désigné, le couvreur (R121, ou R79 si R121 est éteinte), un joueur envoyé au ballon (R57), « en anticipation » (R105) ou éliminé (R84). Pour eux, au lieu de R78 :
1. Les **adversaires à prendre** sont les adversaires de champ autres que le porteur qui sont à `marquage.rayon` ou moins de la place visée T (après R77) d'au moins un joueur concerné. Hors-jeu compris : la ligne garde aussi celui qui attend derrière, comme R78 aujourd'hui.
2. Ils sont rangés par V(D_X) décroissant (carte de R34 pour l'équipe en possession, D_X comme R120). C'est le même ordre que le gain du lot 1. À égalité, le plus petit numéro.
3. Pour chaque adversaire X, dans cet ordre, les candidats sont les joueurs concernés encore libres qui ont X à `marquage.rayon` ou moins de leur T. X va à celui qui a la plus petite durée de course jusqu'à **son** point de marquage, (u de T ; v de M_X), M_X étant le point de R78 (à `marquage.distance` de X, vers le centre du but). À égalité, le plus petit numéro. Il n'est plus libre.
4. La cible de celui qui reçoit X est celle de R78 pour X : T + k × (M_X − T), en v seulement, avec k = `marquage.part_base` × (1 + s(serrage_marquage)). Motif `marquage`. Ceux qui restent libres visent T (motif de R29).
- Un joueur prend au plus un adversaire, un adversaire est pris par au plus un joueur de la ligne. La hauteur de la ligne et son alignement (R77) ne changent pas.
- *Comportement réel* : P6, P5. **Sans source** : l'ordre par la carte de valeur, le premier arrivé, la portée `marquage.rayon` gardée.

**Hors du lot, inchangé** : la zone de danger, le ballon mort, la mise en place, l'équipe en possession, le gardien.

## 4. Données

| Nom dans `agents.json` | Valeur de départ | Unité | Ce qu'il règle | Source |
|---|---|---|---|---|
| `sortie.angle_max` | 45 | degrés | Écart maximal entre la passe que ferme le sortant et la direction du but (R120). 0 : K_a = K, comme aujourd'hui | **Sans source** (point 1). 45° garde le sortant nettement côté but (au moins 1,41 m) |

Valeurs réemployées, sans nom nouveau : `defense.distance_cadrage` (2 m), `axe.distance_couverture` (4 m, point 3), `marquage.rayon` (8 m), `marquage.distance` (2 m), `marquage.part_base`, `passe.vitesse_estimee`, `valeur.*` (R34). Aucun attribut lu en plus de R7. Tout est caché au joueur. Aucun réglage tactique nouveau : `effort_pressing` garde son rayon de sortie (R75, R115) et `serrage_marquage` son effet sur la ligne (R122, point 4).

**Compteurs hors journal** (des signaux, jamais des cibles), affichés par `./simu match` sous le titre « Déclenchement de la pression (R119 à R122) » :
- (a) désignations où un défenseur de la ligne a été écarté faute de couverture, dont celles qui n'ont retenu personne ;
- (b) pas hors zone avec un porteur et **sans** défenseur désigné : le risque de R119, un porteur laissé libre ;
- (c) pas où le sortant cadre en angle (X* existe), et la menace X* ;
- (d) changements de couvreur pour un même sortant (le va-et-vient possible de R121) ;
- (e) pas où deux membres de la ligne marquent le même adversaire (R78) : il doit tomber à 0 avec R122.

## 5. Interrupteurs (un par règle)

Propriétés de test de `DecisionDesJoueurs` et de `MoteurAgents`, et clés de situation (`regles_allumees`). **Proposition : le lot est codé éteint par défaut**, comme le lot 1. Les noms définitifs sont donnés par la Technique.

| Règle | Propriété | Clé de situation | Éteinte, ce qui se passe |
|---|---|---|---|
| R119 | `AvecSortieCouverte` | `sortie_couverte` | Tout défenseur de la ligne peut sortir sans couverture, comme aujourd'hui |
| R120 | `AvecAngleDeSortie` | `angle_de_sortie` | K tout droit vers le centre du but, partout (R76, R102, R115, R119) |
| R121 | `AvecCouvreurAuPoint` | `couvreur_au_point` | R79 : le plus proche de la place quittée, la moitié du chemin |
| R122 | `AvecPartageDeLaLigne` | `partage_de_la_ligne` | R78 pour la ligne : chacun marque l'adversaire le plus proche de sa place |

Les quatre sont indépendantes. R119 se calcule même si R121 est éteinte : la couverture testée est celle que R121 donnerait.

**Empreintes qui ne doivent pas changer, lot 2 tout éteint :**
- lot 1 éteint : graine 42 `6adb.4c65.52ef`, graine 18 `6902.564c.223a`, graines 1, 43 et 2026 à leurs empreintes du `LISEZMOI`, et toutes les situations existantes (S01 à S70 et leurs variantes) ;
- lot 1 allumé (`--avec-fermeture-des-lignes`) : graine 42 `abde.a9d4.c182`, graine 18 `fdfb.dd82.ccba` (relevées par la Qualité le 16).

Lot 2 allumé, les empreintes changent : on les relève, on ne les vise pas.

## 6. Validation comportementale : cinq scènes, S71 à S75

Les numéros suivent S65 à S70 du lot 1. Repère de A, qui défend le but en u = 0 ; B attaque vers u = 0. Coordonnées (u ; v). Gardien A1 figé en (1 ; 0). Crans 3 (sauf S74), attributs 50, « tacle » 0 pour A. Seule la règle de la scène est allumée, sauf mention contraire. Les positions de départ sont celles du poste. Les nombres sont **calculés à la main sur le premier pas**. Un programme `calculs/declenchement_pression.py` (à écrire par `design-technique` avant le code) fait foi. Si une scène ne montre pas ce qu'elle annonce, on change la scène avant de coder, jamais le constat.

**S71 « le central tient la ligne » (R119).** B8 porteur figé en (35 ; 0), K = (33 ; 0). Ligne imposée : A2 (28 ; 20), A3 (28 ; 6), A4 (28 ; −6), A5 (28 ; −20). Milieu A6 en (42 ; 0), derrière le porteur. Durée 30 pas.
- Ce qu'on voit : A3 sort et cadre en (33 ; 0) (course de 7,81 m, rang 1 ; égalité de course avec A4, départagée par le numéro). Il est couvert : A4 atteint sa projection du point de couverture, (28 ; 0), en 6,00 m, avant lui. A6 (9 m de K, rang 2 seulement) ne sort pas.
- Variante `seul` (sans A4) : personne de la ligne ne peut atteindre (28 ; 0) à temps (A2 et A5 à 20 m). **A3 tient sa place en (28 ; 6)**, et c'est **A6, le milieu, qui sort** au rang 2 : il revient sur le porteur par-derrière. C'est A9 à l'image.
- Variante `seul-sans-regle` : A3 sort en (33 ; 0) et laisse un trou de 12 m entre A2 et A5, personne derrière lui. C'est l'image de l'exemple 1 du diagnostic (graine 18, pas 1540 : sortie sans couverture, deux attaquants autour).

**S72 « l'angle choisit le sortant » (R120).** B6 porteur figé en (55 ; 0), K = (53 ; 0). B10 figé en (38 ; 8), entre les lignes : θ = 25,2°, donc K_a = (53,19 ; 0,85). A6 posté en (50 ; 4,2), du côté de B10 ; A7 posté en (50 ; −4), de l'autre côté. A4 figé en (30 ; 0) (hors-jeu). Durée 30 pas.
- Ce qu'on voit : **A6 sort** (course de 4,63 m jusqu'à K_a, contre 5,81 m pour A7) et se pose en (53,19 ; 0,85), **sur le trait qui va du ballon au carré 10**, motif `cadrage`.
- Variante `sans-regle` : **A7 sort** (5,00 m jusqu'à K, contre 5,16 m pour A6), depuis le côté opposé à B10, et se pose en (53 ; 0), à 0,85 m de la ligne vers B10. Le programme dit si le passeur lit cette ligne ouverte.
- Variante `appel` (**l'autre joueur bouge**) : B10 se déplace de (38 ; 8) vers (38 ; 20) à 4 m/s (`du_pas` 1, `au_pas` 31). Tant que θ ≤ 45°, A6 glisse sur le cercle de 2 m en suivant la ligne vers B10. Sur la photo, B10 arrêté, la ligne sort de l'angle quand v dépasse 17 m (tan θ = v / 17). En course, D est en avance de 4 × |X − P| / `passe.vitesse_estimee` m en largeur, et elle sort plus tôt : le programme donne le pas. Alors A6 revient en (53 ; 0), un pas de 1,41 m au plus.
- Variante `deux-menaces` (lot 1 allumé aussi) : B11 figé en (40 ; −10), A8 posté en (45 ; −3). La ligne vers B10 est fermée par le corps de A6 (R118, à confirmer par le programme), donc **A8 ferme B11**. Lot 2 éteint : le programme dit qui ferme quoi.

**S73 « qui couvre le milieu qui sort » (R121).** A4 figé en (30 ; 0). B8 porteur figé en (45 ; 10). A7 posté en (40 ; 12) : il sort et cadre en K = (43,05 ; 9,57). Point de couverture C = (39,14 ; 8,70). A6 posté en (34 ; 5), dans l'axe, côté but ; A8 posté en (40 ; 20), sur le côté. Durée 30 pas.
- Ce qu'on voit : **A6 couvre** (6,34 m jusqu'à C, contre 11,33 m pour A8) et se pose **derrière A7, entre lui et le but**, en (39,14 ; 8,70), motif `couverture`.
- Variante `sans-regle` (R79) : **A8 couvre** (sa place est à 8,00 m de celle de A7, contre 9,22 m pour A6), et fait la moitié du chemin vers la place quittée : (40 ; 16), **à côté** de A7, pas derrière. Remarque : R102 le compte quand même comme couverture (côté but, à 7,81 m du porteur).
- Variante `conduite` (**l'autre joueur bouge**) : B8 conduit de (45 ; 10) à (45 ; 20) à 2 m/s (`du_pas` 1, `au_pas` 51), puis s'arrête. À la fin, K = (43,17 ; 19,19) et C = (39,52 ; 17,56). A8, s'il est resté à sa place, en est à 2,48 m. A6 suit C. Si A6 le perd, A8 reprend la couverture au pas où il arrive le premier. Le programme donne ce pas, ou dit qu'il n'existe pas. Le compteur (d) compte au plus un changement.

**S74 « personne en double dans la ligne » (R122).** B6 porteur figé en (60 ; 0) : personne n'est désigné. B9 figé en (32 ; 0), B10 figé en (33 ; −11). Ligne imposée : A2 (30 ; 20), A3 (30 ; 4), A4 (30 ; −4,5), A5 (30 ; −22). **`serrage_marquage` au cran 5** (k = 0,6), pour que l'écart se voie. Durée 30 pas.
- Ce qu'on voit : A3 prend B9, en (30 ; 1,6). **A4 prend B10**, en (30 ; −8,02). A5 et A2 restent à leur place.
- Variante `sans-regle` (R78) : A3 en (30 ; 1,6) **et** A4 en (30 ; −1,8), tous les deux sur B9, à 3,4 m l'un de l'autre. **B10 reste seul** (à 7,16 m de A4, qui lui préfère B9, à 4,92 m).
- Variante `appel` (**l'autre joueur bouge**) : B9 se déplace de (32 ; 0) vers (32 ; 10) à 2 m/s (`du_pas` 1, `au_pas` 51). Lot allumé : A4 garde B10 du premier au dernier pas, et A3 suit B9 jusqu'à (30 ; 7,24). Lot éteint : A4 double B9 tant que B9 est plus près de sa place que B10, soit jusqu'à v ≈ 2,37 m, vers le pas 13. B10 est seul pendant tout ce temps. À la fin, les deux règles donnent la même image.

**S75 « ton exemple : un défenseur sort, un partenaire couvre, un milieu reçoit entre les lignes » (R119 à R122 avec le lot 1).** B9, l'avant-centre, a décroché : porteur en (36 ; 2), **figé 40 pas puis libre** (`puis_libre`). B10, le milieu offensif, est entre les lignes en (33 ; 12). Ligne imposée : A2 (28 ; 16), A3 (28 ; 5), A4 (28 ; −4), A5 (28 ; −16). Milieux A6 (37 ; 9), A7 (40 ; −6), A8 (44 ; 20), A9 (44 ; −20). Attaquants A10 (55 ; 5), A11 (55 ; −5). Les positions sont à confirmer par le programme, comme pour S68.
- **Lot 1 et lot 2 allumés.** A3 sort sur B9 et cadre en K = (34,00 ; 1,89) (6,76 m, rang 1). Il est couvert : A4 atteint (28 ; 1,67) en 5,67 m. A4 couvre, en (28 ; 1,67). **A6 reste libre** et ferme la ligne vers B10 en (33,87 ; 9,12), motif `ombre`. A2 garde B10 côté but (R122). Au pas 41, B9 ne joue pas B10.
- **Variante `lot-1-seul`** (lot 2 éteint) : **c'est le défaut que tu décris.** R79 choisit **A6** comme couvreur : sa place après marquage, (35,24 ; 9,70), est à 8,63 m de celle qu'a quittée A3, contre 9,00 m pour A4. A6 descend vers (31,62 ; 7,35), dans la place de A3, et le lot 1 l'exclut. Personne d'autre n'a la ligne vers B10 dans sa zone (A7 à 10,9 m, A8 à 14,4 m). Elle reste ouverte, sauf si le passeur la lit fermée par A6 (à 2,66 m) ou A3 (à 1,95 m) : **le programme doit le dire**. Au pas 41, B9 joue B10, qui reçoit entre les lignes.
- Variante `sans-regle` (tout éteint) : même image que `lot-1-seul` pour le sortant et le couvreur ; les milieux marquent au corps (R78).
- **Constat à confirmer avant le code** : la décision de B9 au pas 41, dans les trois cas. Si `lot-1-seul` ne joue pas B10, la scène est revue (B10 déplacé), pas le constat.

**Tests de sens du développeur** (en plus des scènes) : (1) lot 2 éteint : empreintes de la section 5 ; (2) S71 à S75 et leurs variantes donnent les constats ci-dessus, aux nombres du programme ; (3) en zone de danger (h > 0), désignations, couvreur et marquage identiques au lot éteint (S49, S50, S51, S60 inchangées) ; (4) `sortie.angle_max` = 0 : mêmes cibles que R120 éteinte ; (5) R119 : aucun membre de la ligne n'est désigné hors zone sans couverture ; (6) R122 : jamais deux membres de la ligne sur le même adversaire (compteur e = 0) ; (7) deux photos identiques donnent la même décision ; (8) les deux équipes, sens échangés : mêmes choix en miroir.

**Les signaux à regarder**, avant (lot 2 éteint) puis après (allumé), graines 42 et 18, lot 1 allumé dans les deux cas, avec le script du diagnostic et les compteurs. **Aucun n'est une cible.**
1. Sorties sans partenaire côté but à moins de 15 m (36 % et 34 %) : sens attendu, en baisse.
2. Sortant « mieux placé » au sens du diagnostic (52 %, rang moyen 1,8) : **à remesurer d'abord avec la mesure de R115** (section 8). Il peut bouger dans les deux sens, puisque R119 écarte des centraux bien placés.
3. Compteur (b) : porteurs laissés sans sortant hors zone. C'est le coût de R119. S'il monte fort, on va voir à l'écran si le bloc recule ou si le porteur file.
4. Adversaires entre les lignes sans défenseur à 5 m (3,2), et ceux dont la ligne depuis le ballon est libre (script du lot 1).
5. Compteur (e), doublons dans la ligne : sens attendu, 0.
6. Bloc : longueur et largeur (26,1 m sur 42,4 m), garde-fou de la plage réelle (fiche 01, F2).
7. Buts et tirs : lus, jamais visés. Le passage de 31,9 à 2,7 buts n'est pas l'objet de ce lot.

## 7. Ce qui dépend du lot 1 (R116 à R118)

- **R120 utilise la définition des menaces du lot 1** (R62, D_X, g_X) : une seule fonction, déjà codée dans `FermerLesLignes.cs`. Si le lot 1 change cette définition, R120 la suit.
- **R118 lit les corps que le lot 2 place** : la cible du sortant (désormais K_a), le couvreur (désormais celui de R121) et la ligne (désormais R122). L'ordre de la section 2 doit être tenu : le lot 2 calcule avant le lot 1.
- **Les joueurs du lot 1 excluent « le couvreur »** : c'est celui de R121 quand R121 est allumée (aujourd'hui, le code lit R79). C'est la ligne 50 de `FermerLesLignes.cs`, à adapter.
- **Sans le lot 1**, R119, R121 et R122 jouent seules (S71, S73, S74 n'en ont pas besoin). R120 joue aussi, mais son effet principal (libérer un milieu pour la menace suivante, S72 `deux-menaces`) passe par R118. S75 n'a de sens qu'avec le lot 1.
- **Si Raphaël refuse ou change le lot 1 à l'œil**, S72 `deux-menaces` et S75 sont à refaire. R119, R121 et R122 ne bougent pas.

## 8. Ce qui doit être vu à l'écran avant de coder

1. **Le lot 1, à l'œil** : S65 à S70 (et S68 corrigée). C'est la condition posée par Raphaël.
2. **Les exemples 1 à 3 du diagnostic, rejoués** (`cd jeu && ./simu rejouer --graine 18`, pas 1540 ; `--graine 42`, pas 22733 et 14258). Pour chaque sortie « lointaine », regarder :
   (i) si le porteur **court vers** le sortant. R115 prolonge le porteur : celui vers qui il conduit arrive le premier au point côté but. C'est voulu (test 21 de R115) ;
   (ii) si le joueur proche est **derrière** le porteur (dépassé) : il ne peut pas atteindre le point côté but ;
   (iii) si c'est une désignation « faute de mieux » (rang 2), ou un désigné gardé entre deux désignations ;
   (iv) sinon, c'est un vrai défaut de R115, à signaler avant de coder ce lot.
   Le diagnostic mesure en mètres, porteur immobile, et appelle « mieux placé » ce que R115 ne choisit pas exprès. Je ne peux pas trancher sans voir.
3. **Une remesure du signal 3 par `qualite-realisme`**, avec la mesure de R115 (k, porteur prolongé) au lieu de la distance : quelle part des sorties n'est pas la première par R115 ? Le compteur (g) de R115 dit déjà 0 « pas illogique ». Si la remesure confirme, le défaut est dans **la mesure** (le point K, le rang 2), pas dans le choix. R120 y répond en partie, et le rang 2 « le plus proche » resterait à traiter.

## 9. Ce que le joueur voit

Rien de nouveau dans l'éditeur, aucune vérité affichée. `effort_pressing` dit toujours jusqu'où un joueur va au-devant du porteur ; `serrage_marquage` dit toujours, pour la ligne, à quelle distance elle marque. En visionneuse : le sortant posé sur une ligne de passe, le couvreur derrière lui (motif `couverture`), un seul défenseur de la ligne par attaquant.

## 10. Ce que font les clubs adverses

La même règle, pour les deux équipes, sur la même photo (positions, vitesses, hors-jeu, carte de valeur), sans tirage ni information de plus.

## 11. Trois exemples chiffrés

1. **Cas courant (S73)** : porteur en (45 ; 10), sortant A7 en K = (43,05 ; 9,57), C = (39,14 ; 8,70). A6 y arrive en 6,34 m, A8 en 11,33 m : A6 couvre, derrière. Aujourd'hui, A8 couvre, à côté.
2. **L'autre joueur bouge (S74 `appel`)** : B9 glisse de (32 ; 0) vers (32 ; 10). Aujourd'hui, A4 le double jusqu'au pas 13 environ et B10 est seul pendant 1,3 s. Avec R122, A4 garde B10 tout le temps, et A3 suit B9 jusqu'à (30 ; 7,24).
3. **Le joueur se trompe (S71 `seul`, effort_pressing au cran 5 sur A3)** : le rayon de sortie passe à 12 m (R75), mais A3 ne sort pas plus : sans couvreur, R119 le retient. Le joueur qui croyait « faire presser son central » voit le milieu A6 revenir presser à sa place. Pour que son central sorte, il lui faut un partenaire de ligne proche (une ligne plus serrée). Le réglage garde son effet dès qu'il y a une couverture.

## 12. Cas limites

- **Aucun candidat couvreur** (ligne de un, ou tous éliminés) : R119 empêche tout membre de la ligne de sortir hors zone. Le porteur peut avancer sans sortant jusqu'à la zone de danger, où R98 désigne comme aujourd'hui. Compteur (b).
- **M_J ou S_D à moins de `axe.distance_couverture` de G** : C = G. Hors zone, impossible (la zone commence à 25 m).
- **X* avec D_X* à moins de dc du porteur** : non retenu (point mal défini) ; on prend la menace suivante, ou K.
- **Porteur sur la ligne de touche, P(t) arrêté** : K_a(t) suit P(t) arrêté, comme K (cas limite 3 de R115).
- **Ballon en vol, ballon mort, gardien porteur** : pas de sortant, donc ni R119, ni R120, ni R121. R122 joue en vol (le ballon est en jeu), avec V(D_X) lu sur la photo. Ballon mort et mise en place : R78, comme aujourd'hui.
- **Passage de la frontière de zone (25 m)** : les cibles sautent de K_a à K (1,41 m au plus) et le couvreur peut changer (R121 → R101). On le voit dans les compteurs (c) et (d), et à l'écran. Pas de mélange dans la bande, sans source pour le faire.
- **Va-et-vient du couvreur** : sans mémoire, deux candidats presque à égalité peuvent s'échanger. Aucune marge sans source : compteur (d).
- **`sortie.angle_max` négatif** : refusé au chargement, avec un message en français ; supérieur à 90 : ramené à 90 (le sortant resterait côté but au sens large). À confirmer par la Technique.

## 13. Critères d'acceptation

Raphaël doit pouvoir constater lui-même :
- `./simu match --graine 42` et `--graine 18`, lot 2 éteint : `Empreinte : 6adb.4c65.52ef` et `6902.564c.223a` ;
- `./simu situation s71 --graine 1`, puis `s71-seul` et `s71-seul-sans-regle` : dans `seul`, le rond 3 reste dans la ligne et le rond 6 revient presser ; dans `seul-sans-regle`, le rond 3 sort et laisse le trou. Même démarche pour S72 à S75, avec les constats de la section 6 ;
- sur `./simu rejouer --graine 18` (pas 1540), lot 2 allumé : un défenseur de la ligne ne sort plus sans quelqu'un derrière lui, et un seul défenseur de la ligne marque chaque attaquant ;
- les signaux de la section 6, relevés avant et après, sans seuil.

## 14. Hors périmètre

- La zone de danger : R98 à R101, le couloir de tir (signal 4 du diagnostic).
- Sortir pendant le vol du ballon (A3, A9) : R57, R104, R105 (point E).
- Le rang 2 de R115 (« faute de mieux », le plus proche du porteur) : inchangé. À reprendre si la remesure de la section 8 le désigne.
- La perte du coureur côté aveugle (fiche 08, point (c)).
- La hauteur de la ligne et sa montée derrière le sortant (A2 : « la ligne entière suit ») : non traitée, à cause du hors-jeu, et faute de source sur l'ampleur.

## 15. Points sans source (pour 2.6)

1. `sortie.angle_max` = 45°.
2. Le sortant se pose exactement sur la ligne de passe (et non entre elle et l'axe).
3. Le point de couverture à `axe.distance_couverture` (4 m) derrière la cible du sortant, hors zone comme en zone.
4. R119 : « couvert » si le couvreur arrive au plus tard quand le sortant arrive.
5. R119 limitée aux membres de la ligne.
6. Le couvreur pris dans la même ligne que le sortant ; un membre de la ligne mesuré sur sa projection.
7. Le couvreur va au point en entier (`defense.part_couverture` abandonné hors zone).
8. Les quatre règles hors zone seulement, sans mélange dans la bande d'entrée.
9. R122 : l'ordre par V(D_X), le premier arrivé, la portée `marquage.rayon`, les hors-jeu gardés.
10. R119 testée aux seules désignations.

**Questions pour `recherche-tactique`** :
(i) Quand deux défenseurs ont accès au porteur, qui sort ? Une règle de fédération ou de formation (DFB, FFF), et pas seulement d'analystes (fiche 08, « ce qu'on n'a pas pu établir »).
(ii) À quelle distance derrière le presseur, et sous quel angle, se tient le couvreur ? Une mesure, ou au moins un ordre de grandeur de formation.
(iii) Qui couvre un milieu qui presse : un milieu voisin, ou un défenseur qui monte ? Et pour un latéral qui sort sur un ailier ?
(iv) L'angle du presseur : fermer la passe la plus dangereuse (A3), ou orienter le porteur vers la touche ou vers un partenaire (A7) ? Laquelle prime, et selon quoi ?
(v) Un central sans couverture : tenir dans la ligne (A9), ou sortir à distance pour retarder ? Avec quelle distance ?
(vi) La ligne défensive : partage des attaquants en zone (un par défenseur), ou marquage du plus proche, selon le système de jeu ?

## À VALIDER PAR RAPHAËL

A. **Le sortant de la ligne ne sort que couvert (R119).** *Proposition* : sinon il tient la ligne, et un autre sort (ou personne). *Autre choix* : il est désigné quand même, mais il « tient » à distance, sur la ligne porteur-but et à la hauteur de la ligne. C'est un geste de plus, et la distance est sans source.
B. **Le coût de R119.** Un porteur entre les lignes peut rester sans sortant plus longtemps (compteur b). C'est ce que décrit A9 (« tenir sa place »). Tu le regardes à l'écran avant de l'allumer pour le match.
C. **L'angle : la passe la plus dangereuse plutôt que l'orientation vers la touche** (R120, réponse au point (a) de la fiche 08). L'accès reste celui de R115 ; l'angle y entre par le point mesuré. *Autre choix* : orienter vers la touche (A7), sans source pour choisir entre les deux.
D. **Le couvreur pris dans la même ligne que le sortant (R121).** *Autre choix* : tout le monde candidat, au risque de voir un central monter couvrir un milieu et casser la ligne.
E. **Sortir pendant le vol du ballon** : hors lot. *Proposition* : un lot suivant, après la réponse aux questions (i) et (v).
F. **R122 retire « le plus proche » de la ligne** : un attaquant par défenseur, le plus dangereux d'abord. Ta règle « aucun rôle prédéfini le plus proche » est lue comme pour le lot 1 : le premier arrivé, au temps, est permis (à attributs égaux, cela revient au trajet le plus court jusqu'à **son** point).
G. **Le lot codé éteint par défaut**, allumé dans les scènes ; tu l'allumes pour le match après S71 à S75. *Autre choix* : allumé dès le code.
H. **Ordre de travail** : (1) ton regard sur le lot 1 ; (2) la remesure du signal 3 et les exemples revus (section 8) ; (3) le programme de S71 à S75 ; (4) le code. Si l'étape 2 montre que R115 fait déjà ce qu'il faut, R120 peut être retiré du lot.
