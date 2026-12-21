# Chantier 4 : la défense collective protège la zone dangereuse (R149 à R157)

> **RELECTURE TECHNIQUE — 2026-12-21** (`design-technique`)
> **VERDICT : codable**, avec les lectures ci-dessous (provisoires, appliquées dans le texte et dans `calculs/defense_collective.py`, **jamais lancé** : le CEO le lance ; on doit lire « RÉSULTAT : aucun écart »). Les nombres de la section 6 sont ceux que le programme contrôle ; il fait foi.
> **À PRÉCISER** (lecture retenue entre crochets) :
> - P1. **Ordre réel du code** : R99 (resserrement en v) passe AVANT R77 ; u_M est lu après, puis uL de R99 (retouche du 14). R151 se place entre u_M et uL [uL se calcule sur u_M']. Section « Ordre » récrite.
> - P2. **u_L de R119 et R123** (`SortirOuTenir.UDeLaLigne`, P3 du lot 2 : « le même calcul que les cibles ») [u_L = u_M' de R151, et R21 lue sur B\* de R150 dans ce même calcul]. À confirmer par `design-tactique`.
> - P3. R151, « cible baissée » [u_M' < u_M et position réelle du membre plus haute que u_M' ; même test que la ligne qui redescend de R97, qui lit désormais u_M'].
> - P4. **Renvoi à `design-tactique`** : « pressé : la ligne tient à u_M ». La pression de R35 n'a pas de sens : S95 `presse` (A7 2 m **derrière** B9) garde la ligne à 30 et B9 la traverse au pas 22. Et quand un défenseur arrive à 4 m d'un porteur qui a déjà fait reculer la ligne, sa cible remonte d'un coup à u_M, au-dessus du porteur (hors zone, rien ne borne la ligne au ballon). *Proposition, À VALIDER* : pressé, u_M' = min(u_M ; max(u_P ; 16,5)) (la ligne ne remonte jamais au-dessus du porteur, comme uL de R99 en zone). Compteur (b) : ajouter les bascules libre ↔ pressé.
> - P5. R149 : durée de course d'un **membre de la ligne** jusqu'à (u de T ; v de M_X), comme R122 [retenu]. R149 joue aussi ballon mort (comme les preneurs du 14) ; le preneur porte le numéro de X (`Garde`, lu par R104).
> - P6. **R152 et S96 `il-conduit`** : à 3 m/s, le freinage de R8 (cible qui fuit de 0,3 m par pas) laisse le cadreur à ≈ 1,2 m du porteur : il tacle **sans** R152 (calcul à la main : pas 6, Pdef ≈ 0,63). L'escorte à 2 m n'existe que pour une conduite lente (≤ 1,2 m/s, l'arrêt net de R8). Scène changée : `il-conduit` à 1 m/s, et `il-conduit-vite` à 3 m/s (deux tacles). La chaîne, point 2, devient « à vérifier » : si le compteur (a) montre des tacles tentés sur les tireurs de 6 à 12 m, la cause est le seuil (Pdef contre un dribble fort), pas la distance.
> - P7. R153 pendant un duel (R112) [R153 ne joue pas ; R101 avec duel inchangée, comme R121 (P10 du lot 2)].
> - P8. R154 en bande d'entrée [la chaîne se calcule sur les v pleins, puis chaque v est mélangé : v0 + h × (v1 − v0)].
> - P9. R155 : vitesse du porteur arrêté [0] ; « le rapproche » [|F − A| < |S − A|, F = S] ; porteur [ballon `tenu` seulement, pas le gardien ballon en main] ; taille du corps : **nom propre `corps.rayon`** (0,5 m, valeur de `tir.rayon_contre`), pour que régler le contre en 2.6 ne change pas les corps (un nom, un sens). À VALIDER.
> - P10. R156, 2 : le couvreur de Π doit sortir de **la même fonction** que la défense [R153 en zone ; hors zone R121, candidats de même classe ligne / hors ligne mesurés sur leur projection]. La formule écrite (tout joueur, durée jusqu'au point) diffère de R121 hors zone.
> - P11 à P15 (scènes) : S97 sans meneur ni fin d'élimination [meneur A2, A4 éliminé des pas 1 à 30] ; S98 à 0,6 m/pas ne tombe pas sur un pas entier [`au_pas` 33, 5,97 m/s, nombres refaits] ; S99 : 20 pas ne suffisent pas pour finir en (25 ; 0) [durée 40] ; S100 : B4 projeté est à 0,41 m de D (pas 2 m), avance 1,59 m, point de couverture = K de R101 (D en zone) ; S102 : constat posé sur les places de photo R21, « au bit près » → 10⁻⁹.
> **CONTRADICTIONS** : lot 2, P3 (u_L « avant R77 ») contre R151 (P2) ; S95 `presse` contre C1 (P4) ; R156, 2 contre R121 (P10). Aucune avec R126 à R148 : R150 et Φ de R144 ont le même horizon (0,5 s) ; R155 rend vrai ce que R44 et R142 estiment ; R157 ne touche ni R135 ni R138.
> **COÛT** : par pas et par équipe, R149 au plus 10 × 10 distances, R153 et R156 au plus 10 durées de course, R155 au plus 11 tests ; ChanceDuTir est appelé le même nombre de fois. Durée d'un match quasi inchangée (compteur (h)).
> **AJOUTS AU MODÈLE DE DONNÉES** : `ligne.ecart_recul` (m, 8, ≥ 0) ; `corps.rayon` (m, 0,5, > 0, proposée) ; motif `engagement` ; champ `bloquee_par` de `conduite` (entier, seulement R155 allumée) ; neuf clés `regles_allumees`.
> **RÉPONSES PROVISOIRES AUX POINTS A À G** (lecture la plus fidèle au vrai football, pour ne pas bloquer le code ; Raphaël tranche) : **A** garder « marquer avant de couvrir » (décision du 14 ; dans la surface à nombre égal, les coureurs sont pris : K1) ; **B** R155 ici (deux corps n'occupent pas la même place, fiabilité forte) ; **C** garder ; **D** garder 16,5 m et 8 m, à la Recherche ; **E** oui, allumés dans l'option seulement ; **F** garder R157 (« arc devant son but », chapitre 7) ; **G** garder, en ajoutant S96 `il-conduit` et S95 `presse` au regard de Raphaël.

SOURCE : audit du moteur du 2026-12-20 (`memoire/audit-moteur-2026-12-20.md` : partie 1, problème 4 ; cause C-C ; axe 2 ; axe 6, questions 4 à 7 ; matrice, problèmes 4, 7 et 13 ; chantier 4 : « une menace sans ballon est évaluée, deux défenseurs ne marquent pas le même joueur, la ligne se déplace avec la menace » ; fin : « la défense ferme le cône sans que le nombre de désignations ne monte ») ; fait mesuré communiqué par le CEO le 2026-12-21 (chantiers 1, 2 et 3 allumés, lot différencié, 20 graines) ; principes défensifs de Raphaël (`recherche/tactique/09-principes-de-raphael-defense.md` : collectifs 1 « protéger l'axe », 2 « coulisser selon la trajectoire probable du ballon », 3 « déclencher sur signal » ; individuels 1 « cadrer sans se jeter », 3 « ombre de couverture », 4 « anticiper la passe suivante ») ; `recherche/tactique/08-comportements-defense-attaque.md` (sujets 1 à 4, 8 : A1 à A5, A8 à A10, A13 à A15) ; `recherche/tactique/04-proteger-l-axe.md` (G1 à G5 ; repères 1 à 6) ; `recherche/tactique/05-jeu-de-tete-tacle-compensation.md` (T1, T2, C1, point 3 « recule si le porteur a du temps ») ; `recherche/tactique/10-tir-et-gardien.md` (§2 : zone fréquentée par le gardien) ; relecture du lot 2 par `chef-cto` (`memoire/seances/2026-12-20-verification-lot-2/chef-cto.md`, points 2 à 10) ; chapitre 7 du doc (« Placement sans ballon » : couverture, alignement, marquage « entre son adversaire et le but » ; « Duels et défense » ; « Gardien » : « placement sur un arc devant son but »). Règles voisines : `01-etapes-1-2.md` (R21 à R29, R35, R44, R61, R75 à R80, R83, R84, R97 à R103, R115), `02-…lot-1…` (R116 à R118), `03-…lot-2…` (R119 à R125), `04-chantier-1…` (R126 à R130), `05-chantier-2…` (R136 à R138), `06-chantier-3…` (R140 à R148, Π).

CE QUE LE JOUEUR CHERCHE À FAIRE : que son équipe ne laisse pas un porteur traverser le terrain balle au pied jusqu'à 8 m de son but. Quand le porteur a du temps, la ligne recule pour ne pas laisser d'espace dans son dos ; le bloc glisse vers où va le ballon ; près de la surface, celui qui sort est couvert et engage, le suivant prend le relais s'il est battu, chaque coureur dangereux est pris par un seul défenseur, et le gardien reste entre ses poteaux.

Écrit le 2026-12-21 par `design-tactique`. Spécification seulement, rien n'est codé. **Aucun chiffre n'est visé** : tirs, buts, distances de tir, arrêts et possession sont des signaux.

## En bref, pour Raphaël

| Ce qu'on voit aujourd'hui | Règle | En une phrase |
|---|---|---|
| Un coureur sans ballon n'est pris qu'une fois tout près, d'après l'endroit où il **est** | **R149** | Dans la zone de danger, on lit l'endroit où le coureur **va**, le plus dangereux d'abord, et il est pris par le défenseur qui arrive le premier. |
| Le bloc suit le ballon avec un temps de retard | **R150** | Le bloc se place pour l'endroit où le ballon sera dans une demi-seconde. |
| Le porteur passe la ligne, qui ne recule qu'une fois dépassée | **R151** | Porteur sans pression : la ligne recule devant lui jusqu'au bord de la surface. Porteur pressé : elle tient. |
| Le défenseur qui cadre accompagne le porteur jusqu'au but, à 2 m, hors de portée de tacle | **R152** | Dans la zone, s'il est couvert (ou dernier), il engage : il se met à portée de tacle. |
| Le couvreur de la zone est « le plus proche de la place prévue », même s'il est loin derrière l'action | **R153** | Le couvreur est celui qui arrive le premier derrière celui qui sort. |
| Quand un central sort ou couvre dans la zone, le latéral reste loin | **R154** | La ligne se resserre derrière lui (R125, portée dans la zone). |
| Le porteur traverse les défenseurs : rien ne l'arrête que le tacle | **R155** | Un porteur ne passe pas à travers un adversaire : il s'arrête à son contact et doit décider (dribble, passe, tir, autre direction). |
| Le porteur imagine un seul défenseur qui bouge (R141) | **R156** | Il prévoit la défense qui va vraiment jouer : le même presseur, son couvreur, la ligne qui recule. |
| Ballon sur un côté, le gardien se place à 4 ou 5 m hors de ses poteaux | **R157** | Il se place sur l'arc devant son but, entre ses poteaux. |

Toutes éteintes par défaut, une par interrupteur. Lots 1 et 2 : on les **allume** avec ce chantier, avec les retouches du CTO (section 3).

## 0. Le défaut et ce que le chantier change

**Le fait mesuré** (CEO, 2026-12-21 ; chantiers 1, 2 et 3 allumés, lot différencié, 20 graines) : le porteur de l'équipe forte avance jusqu'à 6 à 12 m du but sans être arrêté. 2 478 tirs sur 3 306 partent de cette distance, 111 buts par match, le gardien n'arrête que 7,8 % des tirs cadrés, possession 36 %, environ 25 % de cadreurs dépassés. **Ce sont des signaux, pas des cibles** : ils disent où chercher.

**La chaîne lue dans le code** (hypothèses, chacune à confirmer par les compteurs de la section 5, relevés **avant** d'allumer quoi que ce soit) :
1. **La conduite traverse les corps.** `LeBallonJoue.cs` (R61) déplace le porteur vers D sans regarder les adversaires ; aucune collision n'existe. Seul un tacle (R80) arrête une conduite. *Confirmé* (code).
2. **Le cadreur escorte.** En zone, R98 impose « cadrer » à `defense.distance_cadrage` (2 m) du porteur ; le tacle (R80) n'est possible qu'à `tacle.distance` (1,5 m). Un porteur qui conduit vers le but à vitesse constante garde son cadreur à environ 2 m devant lui : le cadreur recule avec lui jusqu'au tir. *À vérifier* (relecture, P6 : vrai pour une conduite lente, S96 `il-conduit` ; à 3 m/s, le freinage de R8 amène le cadreur à portée de tacle, S96 `il-conduit-vite` ; le compteur (a) tranche).
3. **La ligne ne recule qu'une fois dépassée.** Hors zone, rien ne la fait reculer ; en zone, R99 ne la fait descendre que si le ballon est déjà sous elle. *Confirmé* (code).
4. **Les rôles de la zone sont « le plus proche d'une place prévue ».** R101 : le couvreur et les preneurs sont choisis sur la **position visée** T, pas sur qui peut arriver. Un défenseur battu, loin derrière l'action mais dont T est près du point, est choisi. Les preneurs lisent la position du coureur, pas sa course. *Confirmé* (code ; `memoire/audit` axe 2).
5. **Le porteur juge un lieu avec un seul défenseur qui bouge** (R141, Π, point C du chantier 3 : « à revoir au chantier 4 »). La valeur d'une conduite vers le but est la chance de tir à son bout face à une défense figée. *Confirmé* (code).
6. **Le gardien sort de ses poteaux ballon excentré** (R136) : son avancée se mesure en profondeur (u = a), pas le long de la bissectrice. *Confirmé* (calcul, S101).

Ces six points sont lus dans le code et calculés à la main, **pas mesurés** dans un match. Le premier pas du code est donc de poser les compteurs de la section 5 sur l'état mesuré (E0), sans rien allumer.

**Hors chantier** : les fautes et les contacts autres que l'occupation du chemin (chantier 5) ; les appels des attaquants (chantier 6) ; le plan de pressing du joueur (étape 4) ; les centres et le jeu aérien ; la position du gardien au tir et sa réaction (le 7,8 % est un signal pour le chantier 2, section 10).

## 1. Comportements réels reproduits

| N° | Comportement réel | Source, fiabilité | Règle |
|---|---|---|---|
| K1 | Le défenseur lit **toutes** les menaces proches, y compris le coureur qui part dans son dos ; l'appel dans le canal vise l'espace « que la défense veut le plus défendre » ; dans le dernier tiers : « marquer, couvrir, défendre le but ». | Fiche 08, sujet 3 (A5, A8, A10, A14) et sujet 8 (A13) ; fiche 04 (G4) ; fiche 05 (H1) ; chapitre 7 (marquage « entre son adversaire et le but ») : **moyenne** | R149 |
| K2 | Le bloc se déplace latéralement de façon coordonnée selon la position **et la trajectoire probable** du ballon, « comme un groupe ». | Principe collectif 2 de Raphaël ; A4 ; G1 ; fiche 01 (F2) : **moyenne** pour le sens, ampleur sans source | R150 |
| K3 | Les défenseurs évaluent si le porteur **a du temps ou est sous pression** ; s'il a du temps, l'équipe « recule pour défendre l'espace » ; la ligne « avance et recule d'un seul tenant » ; le central tient sa place plutôt que de sortir sans soutien. | Fiche 05 (C1, FA, et point 3 « recule si le porteur a du temps ») ; fiche 04 (G5) ; fiche 08 (A9) : **moyenne**, aucune distance | R151 |
| K4 | On retarde, puis on **engage** quand un partenaire couvre ou quand on est le dernier ; l'objectif près du but est d'empêcher le tir. | Fiche 05 (T1, T2) ; fiche 04 (G2, G3, repère 5) ; principe individuel 1 (« retarder plutôt que tacler si le tacle n'est pas favorable ») : **moyenne** | R152 |
| K5 | Le deuxième défenseur couvre « à bonne distance et sous un bon angle » ; si un partenaire est battu, « le défenseur le plus proche vient fermer l'espace » ; le mieux placé prend le rôle, les rôles tournent. | Fiche 04 (G1, G3) ; fiche 08 (A1, A2) ; principe collectif 1 : **moyenne** ; « qui exactement » : non trouvé (fiche 05) | R153 |
| K6 | Les latéraux se tiennent très près de leurs centraux pour protéger l'intérieur ; le joueur loin du ballon rentre vers l'axe. | Fiche 08 (A15) ; fiche 04 (G1) ; P11 du lot 2 : **moyenne à forte** pour le sens | R154 |
| K7 | Un porteur face à un défenseur sur son chemin doit « dribbler, combiner ou attendre » ; le duel se résout par les attributs, l'angle et l'écart de vitesse. Deux corps n'occupent pas la même place. | Chapitre 7 (« Duels et défense ») ; fiche 08, sujet 5 (A19) ; fiche 04 (G2, « contain ») : **forte** pour le fait physique, aucune mesure | R155 |
| K8 | La qualité d'une occasion dépend de la pression et des corps sur le passage ; un tir près du but se prend devant une défense qui se referme. | Fiche 08, sujet 6 (A20, A21) ; V2 du chantier 3 : **moyenne** | R156 |
| K9 | Le gardien se place sur un arc devant son but ; sa zone la plus fréquentée est le centre de la surface près de la ligne, « presque rien sur les côtés ». | Chapitre 7 (« Gardien ») ; fiche 10, §2 (Ekstraklasa, 17 gardiens, **M**) | R157 |

**Comment je tranche deux lectures sur source** (pas renvoyées à toi) :
- « Recule si le porteur a du temps » (C1) se lit **avec** « la ligne avance et recule d'un seul tenant » (G5) : c'est la ligne entière qui recule, pas un défenseur. Et « presque rien sur les côtés » (fiche 10) se lit comme une borne de la **cible** du gardien, pas comme une interdiction de sortir (R138 garde ses sorties).
- « Le ballon avant les coureurs » (A10) contredit l'ordre « marquer avant de couvrir » de la retouche du 14. Cette retouche est **ta décision** : je ne la change pas (point A à valider).

## 2. Les règles

**Notations.** Celles de `01-etapes-1-2.md`, du lot 2 et du chantier 1. E est l'équipe qui défend, repère (u ; v), u vers son but, G = (0 ; 0) le centre de son but. P : position du porteur adverse (ballon `tenu`), B : position au sol du ballon. dB = |B|, g et h : les intensités de R97. dc = `defense.distance_cadrage`. « Durée de course » : la mesure partagée de R115 (départ arrêté, sans réaction, vitesse et accélération maximales de R7, depuis la position réelle). D_X, le **point visé** d'un adversaire X : D_X = X + v_X × |X − B| / `passe.vitesse_estimee` (la formule du lot 1, celle du passeur de R37). « Sans rôle » : ni désigné, ni preneur, ni couvreur, ni fermeur, ni envoyé au ballon (R57), ni « en anticipation » (R105), ni éliminé (R84).

R149. **La menace sans ballon se lit où elle va, et un seul la prend (zone de danger).** En zone de danger (R97), R149 remplace dans R101 la façon de choisir les attaquants à garder et leur preneur. Le reste de R101 (point de marquage, kz, composante v seule pour un membre de la ligne, allure de R97) ne change pas.
1. **Les menaces** : les adversaires de champ autres que le porteur dont le point visé D_X est à `axe.distance_danger` ou moins de G. Hors-jeu compris (la ligne qui bouge peut les remettre en jeu, comme R122).
2. **L'ordre** : |D_X| croissant, à égalité le plus petit numéro. C'est l'ordre de la carte de fond (B de R140, ou R34 si R140 est éteinte : toutes deux ne dépendent que de la distance au but). Le coureur qui fonce vers la surface passe devant l'attaquant arrêté plus près.
3. **Les candidats** pour X : les joueurs de champ de E sans rôle à ce stade, autres que le désigné, dont la position visée T (après R99 et R77) est à `marquage.rayon` ou moins de D_X.
4. **Le preneur** : le candidat qui a la plus petite durée de course jusqu'à **son** point de marquage M_X (un membre de la ligne : jusqu'à (u de T ; v de M_X), comme R122 ; relecture, P5). M_X est le point à `marquage.distance` de D_X sur le segment D_X – G (G si D_X en est plus près). À égalité, le plus petit numéro. Un défenseur prend au plus une menace, une menace a au plus un preneur.
5. Sa cible : celle de R101 avec ce M_X (T + kz × (M_X − T) ; v seul pour un membre de la ligne).
- Au pas où la vitesse d'un coureur apparaît dans la photo, son D_X avance : il est pris **avant** d'arriver (S98).
- *Comportement réel* : K1 ; « aucun rôle par une règle prédéfinie » (le temps d'accès dépend de la situation, lecture du point E du lot 1). **Sans source** : C4-1 (D_X comme lieu de la menace), C4-2 (le premier arrivé au point de marquage).

R150. **Le bloc glisse vers où va le ballon.** Équipe E sans ballon, ballon `tenu` par un adversaire, en jeu, hors mise en place : partout où le placement de E lit la position du ballon **pour se décaler** (l'interpolation des photos de R21, et le v de référence vL de R99), il lit **B\*** = B + V_P × τ au lieu de B. V_P est la vitesse du porteur dans la photo et τ = `decision.periode` × 0,1 s (0,5 s). B\* est borné au terrain.
- Ne lisent **pas** B\* : la zone et ses intensités (R97 : dB, g, h), la ligne qui ne reste pas plus haut que le ballon (R99), les fermeurs (R100), le cadrage, les marquages, R151. Ce qui décide d'un danger reste lu sur le vrai ballon.
- Ballon libre (passe en vol, ballon perdu) : B, comme aujourd'hui.
- *Comportement réel* : K2. **Sans source** : C4-3 (τ = 0,5 s, l'horizon de la photo avancée Φ de R144 : le porteur et la défense regardent aussi loin), C4-4 (seulement ballon tenu).

R151. **Porteur sans pression : la ligne recule jusqu'au bord de la surface.** Équipe E sans ballon, ballon `tenu` par un adversaire, en jeu, hors mise en place. Le porteur est **libre** si aucun joueur de champ de E n'est à `pression.rayon` ou moins de P (la pression de R35 est nulle). Alors, juste après R77 (et avant R99), le u visé du meneur, u_M, devient :

  **u_M' = min(u_M ; max(u_P − `ligne.ecart_recul` ; 16,5))**

  et tous les membres de la ligne prennent u_M' (R77). 16,5 est la profondeur de la surface : une constante du terrain, comme dans R97.
- La règle **ne fait jamais monter** la ligne. Porteur pressé : elle ne fait rien, la ligne tient à u_M (`bloc.hauteur_ligne` garde son effet).
- Un membre de la ligne dont la cible a été baissée par R151 (u_M' < u_M et sa position réelle plus haute que u_M') y va à l'allure 1 (« sprint back », C1 de la fiche 05 ; c'est l'allure de R99 quand la ligne descend avec le ballon). En zone, le test « la ligne redescend » de R97 lit u_M'.
- u_L de R119 et R123 (`SortirOuTenir`) est u_M' (relecture, P2, à confirmer) ; le même calcul lit B\* si R150 est allumée. **Renvoi (2026-12-21)** : P2 tranché dans `08-lot-de-corrections-du-diagnostic.md` : R119 garde u_M', R123 lit u_M (R161, 1). Le même lot arrête la remontée de la ligne au niveau d'un porteur pressé entre 16,5 et 24,5 m, et fait sortir un défenseur sur le porteur libre à 24,5 m (R160).
- *Point ouvert (relecture, P4)* : « pressé » ne regarde pas d'où vient la pression ; un porteur pressé de dos traverse la ligne qui tient (S95 `presse`).
- Ballon dans la surface et sous la ligne : R99 continue de faire descendre la ligne avec le ballon (jusqu'à 5,5 m), comme aujourd'hui.
- Avec R123 (lot 2) : un porteur libre qui avance sur une ligne qui recule « vient à elle » moins vite ; le central sort quand le point de rencontre entre dans sa profondeur de sortie, comme avant.
- *Comportement réel* : K3. **Sans source** : C4-5 (« libre » = pression nulle), C4-6 (`ligne.ecart_recul` = 8 m), C4-7 (le plancher au bord de la surface), C4-8 (allure 1).

R152. **Couvert, il engage (zone de danger).** En zone de danger, pour le défenseur désigné D dont l'option est « cadrer » (R98) : si **CouvertOuDernier(D)** est vrai à ce pas (le test de R102 sur les positions réelles : un partenaire de champ non éliminé plus près de son but que le porteur à `retard.distance_couverture` ou moins de lui, ou personne de E plus près de son but), son point devient **le point à `tacle.distance` du porteur** sur le segment porteur – Gi de R98, au lieu du point à dc. Motif `engagement` (nouveau). Sinon, R98 et R102 jouent comme aujourd'hui (il retarde à 2 m).
- Bande d'entrée (0 < h < 1) : ce point est le C1 de R98 ; le mélange C0 + h × (C1 − C0) ne change pas.
- Le tacle reste celui de R80, testé à chaque pas, avec son seuil et `agressivite_duel` : engager, c'est **se mettre à portée**, pas tacler à coup sûr. Si la chance estimée est sous le seuil, il reste à 1,5 m sans geste (« retarder si le tacle n'est pas favorable »).
- Allure : celle de R98 (1), R8 le freine sur son point. R124 ne joue pas en zone (inchangé).
- *Comportement réel* : K4. **Sans source** : C4-9 (le point d'engagement à `tacle.distance`).

R153. **Le couvreur de la zone : le premier arrivé derrière celui qui sort.** En zone de danger, le point K de R101 ne change pas. Le **couvreur** est, parmi les joueurs de champ de E sans rôle après R149 (exclusions de R101), celui qui a la plus petite durée de course jusqu'à K. À égalité, le plus petit numéro. Il remplace « la position visée la plus proche de K ». Sa cible (C0 + h × (C1 − C0), C1 = K) et son motif ne changent pas ; C0 est la cible de R121 si R121 est allumée, sinon celle de R79.
- Un défenseur battu, loin derrière le porteur mais dont la place prévue est près de K, n'est plus choisi : celui qui peut y être l'est (S97).
- Pendant un duel (R112), R153 ne joue pas : R101 avec le duel, inchangée (comme R121, P10 du lot 2 ; relecture, P7).
- *Comportement réel* : K5. **Sans source** : C4-10.

R154. **La ligne se resserre derrière celui qui sort (zone de danger).** En zone de danger, quand le désigné **ou** le couvreur (R153) est membre de la ligne : les membres de la ligne **sans rôle** sont rapprochés en v du point d'appui v_K (le v du point K de R101), par la chaîne de R125 (de chaque côté, dans l'ordre de |v − v_K| croissant, aucun écart de plus de `ligne.intervalle_max` avec le précédent, en v seulement, jamais écartés). Bande d'entrée : la chaîne se calcule sur les v pleins v1, puis v = v0 + h × (v1 − v0) (relecture, P8). Motif `resserrement`. Elle passe après R100 (les fermeurs gardent leur ligne de tir) et ne touche ni preneur ni fermeur.
- C'est R125 portée dans la zone, où R125 ne jouait pas, avec un point d'appui de plus : le central qui **couvre** laisse lui aussi un trou.
- *Comportement réel* : K6. **Sans source** : C4-11 (la condition « désigné ou couvreur », le point d'appui v_K).

R155. **On ne traverse pas un adversaire (Physique).** À chaque pas, une fois calculés les déplacements de tous les joueurs : pour le joueur qui tient le ballon (ballon `tenu`, des deux équipes ; pas le gardien ballon en main), soit [S, F] le segment de son déplacement du pas. Un **adversaire devant** est un adversaire (gardien compris), non éliminé (R84), dont la direction vue depuis S fait un angle d'au plus `dribble.angle_devant` avec la direction S → F. Si [S, F] passe à `corps.rayon` ou moins de la position de fin de pas d'un adversaire devant, le porteur s'arrête au **premier** point de [S, F] situé à `corps.rayon` de cet adversaire, **vitesse nulle**. Le ballon reste avec lui. (`corps.rayon` : 0,5 m, la valeur de `tir.rayon_contre`, sous un nom propre : relecture, P9, À VALIDER.)
- Si un adversaire devant est déjà à `corps.rayon` ou moins de S, tout déplacement qui l'en rapproche (|F − A| < |S − A|) est annulé : F = S (le porteur peut s'écarter).
- Une conduite ainsi arrêtée **se termine** (R61 : sa ligne est écrite, avec le champ nouveau `bloquee_par` = numéro de l'adversaire), et le porteur **décide au pas suivant** (comme après une réception, sans `controle.delai`). Il choisit alors parmi ses options : dribble (l'adversaire est à moins de `dribble.distance`, devant : R47), passe, tir, autre conduite, temporisation.
- Ni faute ni duel n'est créé par cette règle : le duel naît d'un geste (R81). Un dribble réussi (R84) laisse passer : le défenseur éliminé ne bloque pas.
- Ce que voit la Décision : rien de nouveau. R44 (fermeture du chemin) et R142 (course libre) lisent déjà un adversaire sur le chemin ; avec R155, ce qu'elles estiment devient ce qui arrive.
- *Comportement réel* : K7. **Sans source** : C4-12 (`corps.rayon`, valeur de `tir.rayon_contre`, comme taille d'un corps, par symétrie : le corps qui contre un tir arrête une course ; « devant » = `dribble.angle_devant` ; la décision au pas suivant).

R156. **Le porteur prévoit la défense qui va jouer (Π du chantier 3).** Allumée (sans effet sans R141), la défense projetée Π(P, t) du chantier 3 change en trois points ; le reste de Π ne change pas.
1. **Le presseur d'une passe** (cas « sinon » du point 2 de Π) : si R126 est allumée, c'est le candidat que R126 choisirait pour cette passe (filtres (i) à (iii), G1 le plus haut, puis G2), avec le receveur placé en P comme R\* ; s'il n'y en a aucun, le presseur d'aujourd'hui (le plus petit temps d'accès : c'est ce que fera R115 à la réception). Le porteur qui garde le ballon garde le désigné en place, comme aujourd'hui.
2. **Le couvreur** : celui que la défense choisirait (relecture, P10) : en zone, R153 (le joueur de champ de E, autre que le presseur, qui a la plus petite durée de course jusqu'à K de R101) ; hors zone, R121 (point C(K_P), candidats de la même classe ligne / hors ligne que le presseur, un membre de la ligne mesuré sur sa projection) ; si le porteur garde le ballon et qu'un couvreur est en place dans la photo (motif `couverture`), c'est lui. Il avance vers ce point de course(r, v0, a, v_max, t), sans le dépasser, r = 0 si le porteur garde le ballon, sinon sa réaction (2.2f), v0 sa vitesse projetée bornée à 0.
3. **La ligne qui recule** : si R151 est allumée et que P serait libre dans Π (π(P, t) = 0, calculée après le presseur), chaque membre de la ligne autre que le presseur et le couvreur descend en u vers min(u ; max(u(P) − `ligne.ecart_recul` ; 16,5)), de course(r, 0, a, v_max, t) au plus, u seulement.
- R142 (course libre) n'est pas retouchée : elle compte déjà chaque défenseur par son temps d'accès.
- **Comment les deux se rejoignent.** R141 projetait un seul défenseur et figeait les autres ; la défense du chantier 4 en engage deux (le presseur, puis son couvreur qui prend le relais s'il est battu) et fait reculer la ligne. R156 fait lire au porteur **les mêmes fonctions de choix** que la défense (R126 pour qui sort, R121 ou R153 pour qui couvre, R151 pour la ligne) : il prévoit ce que le moteur va jouer, ni mieux, ni moins bien. C'est la règle de symétrie du chantier 3 (point C), étendue.
- *Comportement réel* : K8. **Sans source** : C4-13 (deux défenseurs projetés et la ligne, le reste figé ; la connaissance des rôles de la photo).

R157. **Le gardien sur l'arc, entre ses poteaux (retouche de R136).** Allumée (sans effet sans R136), la cible « tenir » de R136 se calcule ainsi :
1. I est le pied de la bissectrice sur la ligne de but : v_I = −3,66 + 7,32 × n_g / (n_g + n_d), où n_g et n_d sont les distances du ballon aux poteaux (0 ; −3,66) et (0 ; +3,66) (théorème de la bissectrice).
2. La cible est I + min(a ; |B − I|) × (B − I) / |B − I|, a étant l'avancée de R136 (ou de R137). Si B = I, la cible est I.
3. Son v est borné à ±3,66 (entre ses poteaux), puis la cible est bornée à sa surface (loi 12), comme aujourd'hui.
- L'avancée se mesure désormais **le long de la bissectrice depuis le but** (un arc autour de I), plus en profondeur u = a. Ballon dans l'axe : rien ne change. Le cas particulier « ballon à a ou moins de la ligne » de R136 disparaît (il est compris dans le point 2).
- R138 (fermer, sortir) ne change pas : le gardien peut toujours quitter ses poteaux pour fermer un attaquant seul ou sortir sur un ballon.
- *Comportement réel* : K9. **Sans source** : C4-14 (l'arc de rayon a autour de I ; la borne à ±3,66).

**Ordre dans la Décision** (complète R29 et les ordres des lots 1 et 2). Équipe sans ballon, ballon en jeu, hors mise en place :
1. Désignation (R75, R115, R126 à R129, filtres R119, R123), inchangée.
2. R21 avec B\* (R150), R23, R24, R99 (resserrement en v, vL avec B\*), u_M, **R151** (u_M'), uL de R99 calculé sur u_M', R77, R78 (ordre du code, `DecisionDesJoueurs.Cibles` ; relecture, P1).
3. Hors zone : R121, R122, R125, puis R116 à R118, comme le lot 2.
4. En zone : désigné (R98 avec **R152**), preneurs (**R149**), couvreur (**R153**), fermeurs (R100), **R154**.
5. R75 pose la cible du désigné, avec l'allure de R124 hors zone.

Le gardien (R138, puis R136 avec **R157**) se calcule là où il se calcule aujourd'hui. **R155** est dans la Physique, après le calcul des déplacements du pas et avant le ballon. **R156** est dans `ValeurDuJeu` (Π).

## 3. Ce qu'on fait des lots 1 et 2 (R116 à R125) et des retouches du CTO

| Règle | Décision | Pourquoi (source, mesure) |
|---|---|---|
| R116, R117, R118 (lot 1, ombre et partage des lignes) | **Allumer** | Validé par toi (11 sur 11) ; l'audit mesure qu'il va dans le bon sens (interceptions 173 → 268, tirs 112 → 91). Hors zone seulement, rien à changer. |
| R119 (sortir seulement couvert) | **Allumer, seulement avec R128** | Point 4 du CTO : sans R128, la sortie change de main toutes les 0,5 s et R119 « se défait » ; R128 (chantier 1) ne teste la couverture qu'au moment de sortir. |
| R120 (angle de sortie) | **Allumer** | Sans effet mesuré contraire ; il ferme l'intérieur (principe individuel 2). |
| R121 (couvreur, premier arrivé) | **Allumer**, et **portée dans la zone par R153** | Même règle des deux côtés de la limite des 25 m : la cible de la bande d'entrée part de R121. |
| R122 (la ligne se partage les attaquants) | **Allumer** (hors zone) | La zone a désormais la même logique (R149). |
| R123 (profondeur de sortie) | **Allumer**, avec une mesure **sans** elle (ablation) | Point 6 du CTO : avec R119 sans R128, tirs 111 → 128 et dépassés 35,6 %. Cette mesure mêlait l'aller-retour de R119 ; on la refait avec R128. |
| R124 (approche freinée) | **Allumer, seulement avec R130** | Point 5 du CTO : sans R130, presque sans effet. |
| R125 (la ligne se resserre) | **Allumer**, et **portée dans la zone par R154** | |
| R101, choix des preneurs | **Remplacé** par R149 en zone | « Le plus proche de la position visée », position réelle du coureur. |
| R101, choix du couvreur | **Remplacé** par R153 | Idem. |
| R98, point de cadrage | **Complété** par R152 (couvert ou dernier) | L'escorte à 2 m. |
| R136, avancée du gardien | **Corrigée** par R157 | Gardien hors de ses poteaux. |
| R141, Π | **Complétée** par R156 | Point C du chantier 3. |

**Retouches du CTO à faire dans la même passe de code** (sans changer le comportement éteint) : point 2, **une seule** fonction de point de marquage (elle existe en trois copies ; R149 en serait la quatrième) et une seule durée de course aux capacités maximales ; point 8, les compteurs (a) et (f) du lot 2 comptent le désigné écarté à une désignation de période, et `CouvrirAuPoint` pose le motif `couverture` même si le couvreur est déjà au point ; point 9, mesurer le coût du chantier allumé (compteur (h)) ; point 10, la fiche Mac prévient que S76 `sans-regle`, S76 `il-avance` et S78 `conduite` montrent l'aller-retour de R119 sans R128.

## 4. Données

| Nom dans `agents.json` | Valeur | Unité | Justification de la valeur de départ | Contrôle |
|---|---|---|---|---|
| `ligne.ecart_recul` | 8 | mètres | Égale à `defense.rayon_sortie` au cran 3 : la ligne garde le porteur libre à la distance d'où un défenseur peut sortir sur lui. **Sans source** (C4-6). | ≥ 0 ; très grande : la ligne recule jusqu'au plancher |

| `corps.rayon` | 0,5 | mètres | **Proposée par la relecture (P9), À VALIDER.** La valeur de `tir.rayon_contre`, sous un nom propre : la taille d'un corps qui arrête une conduite (R155). Régler le contre en 2.6 ne doit pas changer les corps. **Sans source** (C4-12). | > 0 |

Valeurs réemployées, sans nom nouveau : `pression.rayon` (4 m), `tacle.distance` (1,5 m), `dribble.angle_devant` (90°), `dribble.distance` (2 m), `decision.periode` (5 pas), `passe.vitesse_estimee`, `marquage.*`, `axe.*`, `retard.distance_couverture` (8 m), `ligne.intervalle_max` (10 m), `gardien.*`. Constante du terrain : 16,5 m. **Aucun réglage tactique nouveau.** Tout est caché au joueur.

**Journal** (seulement règle allumée, sinon absent, pour garder l'empreinte éteinte) : motif `engagement` (R152) ; champ `bloquee_par` de la ligne `conduite` (R155). Pour la visionneuse : la ligne de la conduite arrêtée finit sur le rond de l'adversaire.

**Interrupteurs** (un par règle, éteints par défaut, clés `regles_allumees`) :

| Règle | Propriété | Clé | Éteinte | Exige |
|---|---|---|---|---|
| R149 | `AvecMenaceSansBallon` | `menace_sans_ballon` | Preneurs de R101 | — |
| R150 | `AvecBlocQuiGlisse` | `bloc_qui_glisse` | B partout | — |
| R151 | `AvecLigneQuiRecule` | `ligne_qui_recule` | u_M | — |
| R152 | `AvecEngagementCouvert` | `engagement_couvert` | Point à dc (R98) | — |
| R153 | `AvecCouvreurPremierArrive` | `couvreur_premier_arrive` | Couvreur de R101 | — |
| R154 | `AvecResserrementEnZone` | `resserrement_en_zone` | Pas de resserrement en zone | — |
| R155 | `AvecCorpsQuiBloque` | `corps_qui_bloque` | La conduite traverse | — |
| R156 | `AvecDefenseProjetee` | `defense_projetee` | Π du chantier 3 | sans effet sans R141 |
| R157 | `AvecGardienEntreSesPoteaux` | `gardien_entre_ses_poteaux` | R136 | sans effet sans R136 |

**Option de match** `--avec-defense-collective` : les neuf, **plus** les lots 1 et 2 (R116 à R125). Elle est refusée sans `--avec-pressing-sur-la-passe` (R128 et R130 en dépendent), avec un message qui donne la commande à écrire. `./simu rejouer` et `./simu lot --differencie` acceptent la même option, et un test le vérifie (règle du 20/12).

## 5. Compteurs (des signaux, jamais des cibles)

Hors journal, sous « Défense collective (R149 à R157) ». **Ils se codent en premier et se relèvent sur E0 avant toute règle** : ce sont eux qui confirment ou réfutent la chaîne de la section 0.
- (a) **Les tirs de 12 m ou moins** (bandes 0-6 et 6-12 du compteur (a) du chantier 2) : mètres conduits par le tireur dans les 3 dernières secondes de la possession ; un défenseur à 2 m ou moins du tireur au tir ; tacles tentés sur lui dans ces 3 s ; conduites arrêtées (R155) ; défenseurs de champ dans le triangle tireur-poteaux (P12).
- (b) **La ligne** : à l'entrée du porteur dans la zone (dB passe sous `axe.distance_danger`), l'écart u_P − u de la ligne ; part des pas où R151 baisse la ligne ; bascules libre ↔ pressé d'un même porteur (relecture, P4) ; porteurs qui passent la ligne balle au pied hors zone.
- (c) **La zone** : menaces vues, prises, restées sans preneur (par pas) ; changements de preneur d'une même menace d'un pas au suivant (va-et-vient, pas de marge sans source) ; pas où le désigné n'a pas de couvreur.
- (d) **Engagements** : pas en motif `engagement` ; tacles tentés et gagnés en zone.
- (e) **Corps qui bloquent** : conduites arrêtées, et ce que le porteur fait à la décision suivante (dribble, passe, tir, conduite, temporisation, perte).
- (f) **Stabilité** (critère de l'audit) : désignations par match, allers-retours (compteur (f) de R115), cadreurs dépassés.
- (g) **Gardien** : |v| de sa cible au pas de chaque tir ; part hors des poteaux.
- (h) Durée de calcul d'un match.

## 6. Validation : situations S95 à S102

Repère du lot 2 : A défend le but en u = 0, B attaque vers u = 0 ; positions en (u ; v). Attributs 50 (7 m/s, 4 m/s², freinage 6 m/s²), crans 3, gardien A1 figé en (1 ; 0) sauf S101. Le format des situations permet une position de départ, une place de poste et une vitesse initiale distinctes (comme `s76-il-avance`). Les nombres sont calculés à la main sur la photo indiquée. **Le programme `calculs/defense_collective.py` (écrit par `design-technique` le 2026-12-21, à lancer par le CEO) fait foi** ; il réutilise `course.py`, `proteger_axe.py` et, pour S100, `valeur_du_jeu.py` (avec `tir_et_gardien.py`). Si une scène ne montre pas ce qu'elle annonce, on change la scène, jamais le constat.

**S95 « la ligne recule devant le porteur libre » (R151 ; l'autre bouge).** B9 déplacé de (40 ; 0) à (14 ; 0) à 5 m/s (0,5 m par pas, `du_pas` 1, `au_pas` 53). Ligne A2 à A5, libres, postes (30 ; 20), (30 ; 7), (30 ; −7), (30 ; −20), meneur A3. Milieux A6 à A9 figés en u = 60. `effort_pressing` au cran 1 pour A (rayon de sortie 4 m : personne n'est désigné hors zone). Durée 60.
- Ce qu'on voit, hors zone (pas 1 à 30 ; B9 entre dans la zone au pas 31) : la cible u de la ligne vaut min(30 ; max(u_P − 8 ; 16,5)). Photo avec B9 en u_P = 38 (pas 5) : 30 ; 36 (pas 9) : 28 ; 32 (pas 17) : 24 ; 28 (pas 25) : 20 ; puis, en zone, 25 : 17 ; 24,5 et moins : 16,5. Les centraux restent à v = ±7, donc à plus de 4 m de B9 : il reste libre, personne n'est désigné. **Avec un départ arrêté**, la ligne prend du retard (accélération, puis freinage de R8 sur une cible qui fuit) : le programme donne l'écart u_P − u le plus petit ; constat : la ligne est **devant** B9 (u < u_P) à chaque pas jusqu'à l'entrée de la zone.
- `sans-regle` : la ligne reste en u = 30 ; B9 la traverse entre A3 et A4 (14 m d'intervalle) au pas 22 ; elle ne descend qu'en zone, derrière lui (R99).
- `presse` : A7 déplacé avec B9, 2 m derrière lui (de (42 ; 1) à (16 ; 1), mêmes pas) : B9 n'est jamais libre, la ligne tient en u = 30 jusqu'à la zone, **et B9 la traverse au pas 22** : la pression vient de dos (point P4 de la relecture, renvoyé à `design-tactique`).
- Dans la zone, la scène n'a plus de constat chiffré à la main (fermeurs de R100, R155 si allumée) : le programme décrit les pas, sans constat imposé.

**S96 « couvert, il engage » (R152).** B9 porteur figé en (20 ; 0), dB = 20, h = 1. A4 libre, position et poste (17 ; 0) ; A3 libre, (14 ; 0). Durée 30.
- Désigné : A4 (1 m de K = (18 ; 0), contre 4 m pour A3). Couvreur : A3 (K de R101 : dK = min(6 ; 11) = 6, soit (14 ; 0)). Couvert : A3 plus près du but, à 6 m ≤ 8 m.
- Ce qu'on voit : A4 vise (18,5 ; 0), motif `engagement`. Au premier pas où il est à 1,5 m ou moins de B9, R80 : de face (a = +1), écart de vitesse e ≥ 0, Pdef ≥ 0,5 + 0,15 = 0,65 ≥ seuil 0,5 : **il tacle**. Issue selon la graine.
- `sans-regle` : A4 en (18 ; 0), à 2 m : aucun tacle en 30 pas.
- `seul` : sans A3, A2 figé en (10 ; −25) (plus près du but, à 26,9 m) : ni couvert ni dernier ; A4 reste en (18 ; 0) et retarde.
- `dernier` : sans A3 ni A2 : A4 est le dernier, il engage (T1).
- **`il-conduit` (l'autre bouge, conduite lente)** : B9 déplacé de (22 ; 0) à (10 ; 0) à 1 m/s (0,1 m par pas, `du_pas` 1, `au_pas` 121) ; A4 position et poste (20 ; 0), A3 (16 ; 0), **vitesse initiale (−1 ; 0) pour les deux**. Durée 60. La photo a un pas de retard : B9 avance de 0,1 m pendant que A4 vise le point calculé sur sa position d'avant. Sans R152, A4 vise u_P − 2 et se pose sur sa cible à chaque pas (0,1 m par pas : l'arrêt net de R8) : il reste à environ 1,9 m de B9, **il l'escorte sans pouvoir tacler** (60 pas). Avec R152, il vise u_P − 1,5, se trouve à environ 1,4 m, et tacle (calcul à la main : pas 5, Pdef ≈ 0,65, de face). Le programme donne les écarts pas par pas avec R8.
- **`il-conduit-vite`** : la même scène à 3 m/s (0,3 m par pas, `au_pas` 41, vitesse initiale (−3 ; 0), durée 40). Une cible qui fuit de 0,3 m par pas fait freiner A4 (R8 veut pouvoir s'arrêter dessus) : il prend du retard sur sa cible et se retrouve à ≈ 1,2 m de B9 **même sans R152**. Constat (relecture, P6) : **A4 tacle dans les deux cas** ; le programme donne les pas.

**S97 « le battu, le relais, la ligne s'adapte » (R153, R154).** B9 porteur figé en (22 ; 0), h = 1. A4 **éliminé** des pas 1 à 30 (toute la scène) en (20,5 ; 0,5) (clé de S54). Ligne : A3 position et poste (16 ; 2), A2 (14 ; −6), A6 (14 ; −20), **meneur A2** (la ligne vise u = 14). Milieu A5 : **position (26 ; 3), poste (15 ; 3)** (il est derrière l'action, sa place prévue est près du but). Durée 30.
- Désigné : A3 (4,47 m de K = (20 ; 0) ; A5 6,71 m, A2 8,49 m).
- K du couvreur : (16 ; 0). **Sans R153** (R101) : la place visée (après R99, g = 0,353, facteur 0,894 en v) la plus proche de K est celle de A5, (15 ; 2,68), à 2,86 m, contre (14 ; −5,36) à 5,72 m pour A2 : **A5 couvre**, alors qu'il est à 10,44 m de K. **Avec R153** : course de A2 6,32 m contre 10,44 m : **A2 couvre**, cible K = (16 ; 0). A5 devient fermeur (le programme le dit).
- R154 (A2, membre de la ligne, couvre ; v_K = 0) : A6, seul membre sans rôle, est à 17,9 m de v_K, plus que 10 m : sa cible passe de v = −17,88 (R99, g = 0,353 : −20 × (1 − 0,3 × 0,353)) à **v = −10**, motif `resserrement`. `sans-regle` : A6 reste à −17,88.
- **`il-repart`** : B9 conduit, déplacé de (22 ; 0) à (13 ; 0) à 3 m/s (`du_pas` 1, `au_pas` 31) : K suit le ballon ; le programme dit, pas par pas, qui couvre, et compte les changements de couvreur (compteur (c)), avec et sans R153.

**S98 « le coureur qui entre dans la surface » (R149 ; l'autre bouge).** B8 porteur figé en (18 ; 12) (dB = 21,6, h = 1, g = 0,4 ; R99 : vL = 12 × u / 18, facteur 0,88). B10 déplacé de (27 ; −2) à (8 ; −4), `du_pas` 1, `au_pas` 33 ((−0,594 ; −0,0625) par pas, 5,97 m/s : 0,6 m par pas ne tombe pas sur un pas entier). B11 figé en (12 ; −14). A : A3 (ligne) position et poste (12 ; 6), A4 (ligne) (12 ; −3), A5 (ligne) (12 ; −12), meneur A4. Durée 40.
- A3 est désigné (le seul dont la course jusqu'au point de cadrage, 6,5 m, tient dans le rayon de sortie : rang 1 de R115).
- **Avec R149**, photo du pas 2 (B10 en (26,41 ; −2,06), vitesse 5,97 m/s) : |B10 − B8| = 16,38 m, durée estimée 1,260 s, **D = (18,92 ; −2,85)**, à 19,14 m du but (une menace). B11 : D = (12 ; −14), à 18,44 m : servi d'abord, pris par A5 (2 m). Places visées après R99 (g = 0,396) : A3 (12 ; 6,24), A4 (12 ; −1,69), A5 (12 ; −9,62) ; A5 est à 4,38 m de D(B11), A4 à 12,3 m de B11 et hors de portée. Puis B10 : A4 est à 7,02 m de D (≤ 8 ; A5 à 9,7 m), seul candidat : **A4 prend B10 dès le pas 2**, motif `marquage`. Son point de marquage est M = (16,95 ; −2,55), kz = 0,3 + 0,396 × 0,5 × 0,7 = 0,439, et sa cible (12 ; −2,07) (membre de la ligne : v seul). Au pas 1, la vitesse de B10 est nulle : D = (27 ; −2), à 27,07 m, pas encore une menace.
- **`sans-regle`** : B10 n'est un attaquant à garder qu'à 25 m du but (pas 5), et A4 n'a sa place visée à 8 m de lui qu'au pas 13 (à la main : B10 en (19,88 ; −2,75), Δu = 7,88 ; Δv = −1,06 ; 7,95 m). Jusque-là, A4 est le couvreur de A3 (R101 : la place la plus proche de K = (13,01 ; 8,67)) et **B10 entre libre** pendant 0,8 s.
- Le programme donne aussi, pas par pas, qui prend qui avec R149 (quand B10 passe devant B11 dans l'ordre, A5 peut le prendre et laisser B11) : changements de preneur et menaces sans preneur (compteur (c)).
- Avec R149, A3 n'a pas de couvreur (A4 et A5 ont chacun un coureur) : c'est l'ordre « marquer avant de couvrir » du 14 (point A).

**S99 « on ne traverse pas un adversaire » (R155 ; l'autre bouge).** B9 en (30 ; 0), geste CONDUIRE forcé au pas 1 vers (25 ; 0) (5,6 m/s au plus, départ arrêté). A6 figé en (27 ; 0,3). Durée 40 (20 pas ne suffisent pas pour finir en (25 ; 0) sans la règle).
- Ce qu'on voit : B9 s'arrête au premier point à 0,5 m de A6 : (u − 27)² + 0,09 = 0,25, soit **(27,40 ; 0)**, vitesse nulle (le programme donne le pas). La ligne `conduite` porte `bloquee_par` = 6. Au pas suivant, B9 décide (une ligne de décision dans les notes du porteur) ; A6 est devant lui à 0,50 m : le dribble est évalué (R47).
- `sans-regle` : B9 passe à 0,30 m de A6 et finit en (25 ; 0).
- `de-cote` : A6 en (27 ; 1,5) : le chemin passe à 1,5 m, B9 n'est pas arrêté.
- `elimine` : A6 éliminé des pas 1 à 20 : B9 passe.

**S100 « le porteur prévoit le couvreur » (R156).** Repère du chantier 3 : A attaque vers u = 105. A10 porteur en (82 ; 0), à sa première décision. B4 désigné en place (cadrage) en (85 ; 0), qui court vers A10 à 2 m/s. B3 en (90 ; 6), B5 en (90 ; −6), B6 en (84 ; −10). Gardien B sur sa cible R137. Chantiers 1 à 3 allumés.
- Conduite vers le but : D = (87 ; 0), t = 5 / 5,6 = 0,893 s. Presseur de Π : B4 (en place), vers K_D = (89 ; 0) ; sa vitesse (2 m/s vers A10) projetée vers K_D est négative, bornée à 0 : il avance de 1,59 m, en (86,59 ; 0), à 0,41 m de D. **Couvreur de Π** : D est dans la zone de B (18 m du but) : point K de R101, dK = min(6 ; 10) = 6, soit (93 ; 0) ; B3 et B5 sont à 6,71 m, égalité, plus petit numéro : **B3**. Il avance de 0,5 × 4 × 0,893² = 1,59 m, en (90,71 ; 4,57). Pas de recul de ligne : B4 projeté est à 0,41 m de D, D n'est pas libre.
- Ce qu'on voit (notes du porteur) : le numéro du couvreur de Π (3) ; la Q de la conduite vers le but, avec R156 et sans, données par le programme (`ChanceDuTir`).
- **Test de symétrie** (en test unitaire du code ; le programme ne rejoue pas R126) : pour une passe de A10 vers un partenaire, le presseur de Π est le défenseur que R126 désigne au pas qui suit la frappe.

**S101 « le gardien entre ses poteaux » (R157).** Le gardien A1 libre, B9 porteur figé à quatre places (quatre variantes) ; repère du but de A, poteaux en v = ±3,66 ; a = 2 m (R137 seulement pour la dernière).

| Ballon | Cible aujourd'hui (R136) | Cible avec R157 |
|---|---|---|
| (16 ; 0) | (2 ; 0) | (2 ; 0) |
| (15 ; 15) | (2 ; 2,38) | (1,44 ; 1,83) (1,435 ; 1,833) |
| (5 ; 20) | (2 ; **8,38**) : 4,7 m hors du poteau | (0,50 ; 2,57) |
| (30 ; 30), R137 : a = 6,71 | (6,71 ; **6,88**) | (4,76 ; 3,66) (non bornée : 4,95) |

- Calcul de (5 ; 20) : n_g = 24,183, n_d = 17,088, v_I = −3,66 + 7,32 × 0,58595 = 0,629 ; B − I = (5 ; 19,371), longueur 20,006 ; cible = I + 2 × (0,2499 ; 0,9683).
- `s84-entre-poteaux` : S84 rejouée avec R157 (le porteur glisse de v = −15 à +15) : la cible reste sur la bissectrice et |v| ≤ 3,66 à chaque pas. S84 sans R157 ne change pas.

**S102 « le bloc glisse vers où va le ballon » (R150 ; l'autre bouge).** B8 déplacé de (50 ; −15) à (50 ; 15) à 5 m/s (`du_pas` 1, `au_pas` 61). Les dix joueurs de champ de A sont placés par la table de photos de `base-442.json` (pas de poste imposé). Hors zone.
- Ce qu'on voit, au pas 31, où la photo montre B8 en v = 0 (vitesse +5 m/s en v) : B\* = (50 ; 2,5). Sans R150, si la table est symétrique (le programme le vérifie), le v moyen des **places de photo (R21)** des dix joueurs vaut 0 (le constat porte sur R21, ce que R150 change ; les cibles finales y ajoutent le désigné et le couvreur, les mêmes dans les deux variantes). **Avec R150**, il est **positif** (du côté où va le ballon) ; le programme donne sa valeur et celle de chaque joueur.
- `retour` : le même trajet en sens inverse donne le v moyen opposé, à 10⁻⁹ près (l'interpolation n'est pas exacte au bit).

**Tests de sens du développeur** :
1. Tout éteint : les empreintes en vigueur le jour du code, au bit près (au 21/12, `LISEZMOI` : graine 42 `6adb.4c65.52ef`, graine 18 `6902.564c.223a` ; `--avec-fermeture-des-lignes` `abde.a9d4.c182` ; lots 1 et 2 `5f2f.eb47.40a2` ; chantiers 1, 2 et 3 `04fc.677c.b452`). S01 à S94 et leurs variantes inchangées.
2. Chaque interrupteur seul ne change que ce qu'il nomme ; R156 sans R141 et R157 sans R136 : aucune différence.
3. R151 ne fait jamais monter la ligne ; elle ne fait rien si un défenseur est à `pression.rayon` ou moins du porteur.
4. R155 : aucun porteur ne finit un pas à moins de `corps.rayon` d'un adversaire devant non éliminé, sauf s'il y était déjà ; un adversaire derrière ne l'arrête pas.
5. R149 : une menace a au plus un preneur, un défenseur au plus une menace ; l'ordre est celui de |D_X|.
6. R152 : `engagement` seulement si `CouvertOuDernier` ; jamais hors zone.
7. R153 : le couvreur a la plus petite durée de course parmi les candidats.
8. R157 : |v| de la cible ≤ 3,66 à chaque pas.
9. R156 : symétrie de S100.
10. Deux photos identiques donnent la même décision ; les deux équipes, en miroir, font les mêmes choix.

## 7. Ordre de travail et critères de fin

1. **Programme** : `design-technique` écrit `calculs/defense_collective.py` (S95 à S102, les tests 3 à 9 sur leurs scènes) ; le CEO le lance ; on doit lire « RÉSULTAT : aucun écart ». Les scènes qui ne montrent pas leur constat sont reprises avant le code.
2. **Code** (`tech-moteur-ia` pour la Décision, `tech-moteur-physique` pour R155 et R157) : d'abord les compteurs de la section 5 (aucun effet sur l'empreinte), relevés sur E0 ; puis R149 à R157 avec leurs interrupteurs, et les retouches du CTO de la section 3.
3. **Mesure**, lot différencié de 20 graines, mêmes graines :
   - E0 : `--avec-pressing-sur-la-passe --avec-tir-et-gardien --avec-valeur-du-jeu` (l'état du fait mesuré) ;
   - E1 : E0 + `--avec-fermeture-des-lignes --avec-sortir-ou-tenir` ;
   - E2 : E0 + `--avec-defense-collective` ;
   - ablations de E2 : sans R155, sans R151, sans R123 (pour savoir ce qui fait bouger quoi).

**Fini quand** :
- interrupteurs éteints, empreintes d'avant (test 1) ; aucun fichier de test modifié pour masquer quoi que ce soit ;
- S95 à S102 montrent leurs constats aux nombres du programme ;
- sur E2 : les défenseurs dans le triangle au tir **augmentent** par rapport à E0, **sans** que les désignations par match ni les allers-retours ne montent (critère de l'audit). Les cadreurs dépassés sont relevés, sans seuil ;
- les compteurs (a) et (b) sont relevés sur E0 et E2. Ils disent si la chaîne de la section 0 était la bonne. **Aucun nombre de tirs, de buts, de distance de tir ni de possession n'est attendu.** Un écart restant se note pour 2.6 avec le point sans source qu'il met en cause.

## 8. Ce que le joueur voit

Rien de nouveau dans l'éditeur, aucune vérité affichée, aucun réglage nouveau. `bloc.hauteur_ligne` fixe toujours la hauteur de la ligne **quand le porteur est pressé** ; face à un porteur libre, la ligne recule quand même (texte d'aide du curseur à compléter dans ce sens, seulement R151 allumée). `effort_pressing`, `serrage_marquage` et `agressivite_duel` gardent leur effet (R123, kz de R101, seuil de R80). En visionneuse : la ligne qui recule devant un porteur libre, le rond en `engagement`, la conduite qui s'arrête sur un défenseur, le gardien qui reste entre ses poteaux. Aucune estimation n'est signée par le staff.

## 9. Ce que font les clubs adverses

Les mêmes règles, pour les deux équipes, sur la même photo, sans tirage nouveau. R155 arrête aussi les porteurs de l'équipe du joueur. R156 donne au porteur des deux équipes la même lecture de la défense.

## 10. Trois exemples chiffrés

1. **Cas courant, l'autre bouge (S95)** : un porteur libre conduit de 40 à 25 m du but. La ligne, postée à 30 m, recule devant lui : à 32 m, elle vise 24 m ; à 28 m, 20 m ; à 24,5 m, le bord de la surface. Sans R151, il la traverse à 30 m et elle le suit de dos.
2. **Cas limite (S99)** : une conduite de 5 m droit sur un défenseur posé à 0,3 m du chemin. Sans R155, le porteur passe à 0,3 m de lui ; avec, il s'arrête en (27,40 ; 0), à 0,5 m, et doit décider. À 0,5 m de côté ou plus (`de-cote`, 1,5 m), il passe.
3. **Le joueur se trompe** : il met `bloc.hauteur_ligne` au cran 5 pour « défendre haut ». Si sa ligne est à 38 m et qu'un porteur libre est à 40 m, elle vise min(38 ; max(32 ; 16,5)) = 32 m : elle recule de 6 m. La ligne haute ne tient que si un milieu presse le porteur (S95 `presse`). Le cran 5 sans pression devant ne crée pas de piège : il rapproche seulement le moment où la ligne recule.

## 11. Cas limites

- Pas de porteur (passe en vol, ballon libre) : R150 lit B, R151 ne joue pas ; R126 et R57 jouent comme aujourd'hui.
- Ligne déjà sous 16,5 m (bloc très bas) : R151 ne la relève pas (min).
- Deux adversaires sur le chemin (R155) : on s'arrête au premier point de contact le long du segment.
- Le porteur déjà au contact au début du pas : il ne peut que s'écarter.
- Le gardien adverse qui ferme (R138) est un corps : il arrête la conduite comme un défenseur.
- R149 : aucune menace dans la zone : pas de preneur, R153 et R100 jouent seuls. D_X hors du terrain : borné au terrain.
- R152 : désigné qui a choisi « couper » ou « presser » en bande d'entrée (h < 1) : R152 ne touche que le C1 de R98.
- R157 : ballon sur la ligne de but hors des poteaux : la formule donne I entre les poteaux et une cible sur la ligne de but, bornée à ±3,66. Ballon en I : cible I.
- `ligne.ecart_recul` = 0 : la ligne se met à la hauteur du porteur libre (jamais plus haut que u_M).

## 12. Hors périmètre

Les fautes et contacts autres que l'occupation du chemin, le pénalty, la protection de balle (chantier 5) ; les appels et courses dans le dos (chantier 6) ; le plan de pressing du joueur et la machine à états « pressing quelques secondes » (étape 4) ; le jeu aérien ; la position du gardien au moment d'un tir proche et son taux d'arrêt (chantier 2 : le 7,8 % est un signal, voir la question (v)) ; la carte de valeur « par simulation » (chantier 3, point B).

## 13. Points sans source et questions pour la Recherche

C4-1 D_X comme lieu de la menace (déjà « à chercher » au lot 1, C6) ; C4-2 le premier arrivé au point de marquage ; C4-3 τ = 0,5 s ; C4-4 B\* seulement ballon tenu ; C4-5 « libre » = pression nulle ; C4-6 `ligne.ecart_recul` 8 m ; C4-7 plancher au bord de la surface ; C4-8 allure 1 au recul ; C4-9 point d'engagement à `tacle.distance` ; C4-10 couvreur premier arrivé en zone ; C4-11 condition et point d'appui de R154 ; C4-12 taille du corps `corps.rayon` (0,5 m), « devant » à 90°, décision au pas suivant ; C4-13 Π à deux défenseurs et la ligne ; C4-14 l'arc autour de I et la borne aux poteaux.

**Pour `recherche-tactique`** :
- (i) À quelle distance de son but une ligne arrête-t-elle de reculer devant un porteur libre (bord de la surface, point de pénalty) ? (C4-7)
- (ii) Quel écart une ligne garde-t-elle avec un porteur sans pression ? (C4-6)
- (iii) Au bord de la surface, qui sort sur le porteur : un central couvert, ou le milieu qui le suit ? (C4-9, C4-10)
- (iv) Un coureur est-il pris d'après où il est ou d'après où il va (le canal de A13) ? (C4-1)
- (v) Position du gardien (distance à sa ligne, écart au poteau proche) au moment d'un tir de 6 à 12 m, et part des tirs cadrés arrêtés à cette distance (C2-20, C2-21 du chantier 2 ; signal 7,8 %).
- (vi) Données publiques : part des tirs précédés d'une conduite de plus de 10 m dans le dernier tiers (comparaison du compteur (a)).

## À VALIDER PAR RAPHAËL

A. **Marquer avant de couvrir, ou le ballon avant les coureurs ?** Ta retouche du 14 fait passer les preneurs avant le couvreur ; A10 dit « prioriser le ballon sur les coureurs » dans l'axe. S98 montre le coût : deux coureurs pris, le désigné sans couvreur, donc il retarde. *Proposition* : garder ta décision du 14 ; le compteur (c) « désigné sans couvreur » dira si c'est fréquent. *Autre choix* : ranger le couvreur dans la même liste que les coureurs, par la carte de fond.
B. **R155 dans ce chantier.** Elle est physique et touche au chantier 5 (contacts). *Proposition* : la faire ici. Sans elle, aucun placement collectif n'arrête un porteur, seul le tacle le peut ; elle ne crée ni faute ni duel nouveau. *Autre choix* : l'attendre au chantier 5 ; alors R152 reste le seul frein.
C. **Le porteur connaît les rôles de la défense (R156).** Il lit le désigné et le couvreur de la photo, et les fonctions de choix de la défense : c'est une information parfaite sur qui va sortir. *Proposition* : garder, comme pour le désigné au chantier 3 (point C) ; le brouillage de cette lecture irait avec la lecture du jeu (R104).
D. **La ligne recule jusqu'au bord de la surface, à 8 m du porteur libre (R151).** Valeurs sans source. *Proposition* : les garder et les envoyer à la Recherche (questions i et ii).
E. **L'allumage des lots 1 et 2 avec les retouches** (section 3) : R119 seulement avec R128, R124 seulement avec R130, R123 avec une mesure d'ablation. *Proposition* : les allumer dans `--avec-defense-collective` et les garder éteints dans le jeu jusqu'à ton regard sur S95 à S99 et un match en visionneuse.
F. **Le gardien entre ses poteaux (R157)**, avancée mesurée le long de la bissectrice. Ballon excentré, il se tient plus près de sa ligne qu'aujourd'hui (S101 : (1,44 ; 1,83) au lieu de (2 ; 2,38)). *Proposition* : garder, c'est « l'arc devant son but » du chapitre 7.
G. **Ordre de travail** (section 7) : programme, code (compteurs d'abord), mesure E0, E1, E2 et ablations, puis ton regard sur S95, S96 `il-conduit`, S98 et S99.
